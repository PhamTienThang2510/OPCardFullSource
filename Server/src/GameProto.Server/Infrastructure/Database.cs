using System.Data;
using System.Data.Common;
using Microsoft.Data.Sqlite;
using Npgsql;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Server.Infrastructure;

/// <summary>
/// Connection factory + schema (ARCHITECTURE.md §3, CONTRACT.md §5). Two providers share table/column names and
/// the portable SQL in <see cref="Game.PlayerRepository"/>; only transactions, locking and DDL differ.
/// </summary>
public abstract class Database
{
    /// <summary>Current schema version (SQLite: PRAGMA user_version, PostgreSQL: schema_info.version).</summary>
    public const int SchemaVersion = 10;

    public const string SqliteProvider = "sqlite";
    public const string PostgresProvider = "postgres";

    public abstract string Provider { get; }

    /// <summary>Human-readable location for logs (file path, or host/database without credentials).</summary>
    public abstract string Describe { get; }

    public bool IsPostgres => Provider == PostgresProvider;

    public abstract DbConnection Open();

    /// <summary>Starts the per-request write transaction.</summary>
    public abstract DbTransaction BeginWrite(DbConnection conn);

    /// <summary>Brings the schema to <see cref="SchemaVersion"/>. Version 7 needs the config (heroes' InitialStar).</summary>
    public abstract void Migrate(GameConfig cfg);

    /// <summary>Round-trips a trivial query; throws if the database is unreachable or broken.</summary>
    public void Ping()
    {
        using var conn = Open();
        if (Convert.ToInt32(Scalar(conn, "SELECT 1")) != 1) throw new InvalidOperationException("SELECT 1 returned an unexpected value");
    }

    /// <summary>Game:Db:Provider = sqlite (Game:DbPath) | postgres (Game:Db:ConnectionString).</summary>
    public static Database FromConfiguration(IConfiguration config, string contentRoot)
    {
        var provider = (config["Game:Db:Provider"] ?? SqliteProvider).Trim().ToLowerInvariant();
        switch (provider)
        {
            case SqliteProvider:
                return new SqliteDatabase(config["Game:DbPath"] ?? Path.Combine(contentRoot, "data", "game.db"));
            case PostgresProvider:
            case "postgresql":
                var cs = config["Game:Db:ConnectionString"] ?? config.GetConnectionString("Game");
                if (string.IsNullOrWhiteSpace(cs)) throw new InvalidOperationException("Game:Db:Provider=postgres needs Game:Db:ConnectionString");
                return new PostgresDatabase(cs);
            default:
                throw new InvalidOperationException($"Unknown Game:Db:Provider '{provider}' (use sqlite or postgres)");
        }
    }

    /// <summary>
    /// Version 7 (CONTRACT "Sao khi nhận tướng"): owned heroes below their InitialStar are raised to it, no shard refund;
    /// stored power is recomputed at the new star (equipment and liberation included).
    /// </summary>
    protected static int RaiseHeroesToInitialStar(DbConnection conn, DbTransaction? tx, GameConfig cfg)
    {
        int raised = 0;
        foreach (var hero in cfg.HeroList.Where(h => h.InitialStar > 1))
        {
            var rows = new List<(long Uid, int Level, int BreakLv, int LibStep)>();
            using (var q = Command(conn, tx, "SELECT uid, level, break_lv, lib_step FROM player_heroes WHERE hero_id = @h AND star < @s",
                       ("@h", hero.Id), ("@s", hero.InitialStar)))
            using (var rd = q.ExecuteReader())
                while (rd.Read()) rows.Add((Convert.ToInt64(rd.GetValue(0)), Convert.ToInt32(rd.GetValue(1)), Convert.ToInt32(rd.GetValue(2)), Convert.ToInt32(rd.GetValue(3))));
            foreach (var row in rows)
            {
                var equipIds = new List<int>();
                using (var q = Command(conn, tx, "SELECT equip_id FROM player_equips WHERE equipped_hero_uid = @u", ("@u", row.Uid)))
                using (var rd = q.ExecuteReader())
                    while (rd.Read()) equipIds.Add(Convert.ToInt32(rd.GetValue(0)));
                var stats = StatCalculator.Compute(cfg, hero, row.Level, hero.InitialStar, row.BreakLv, equipIds, row.LibStep);
                using var u = Command(conn, tx, "UPDATE player_heroes SET star = @s, power = @pw WHERE uid = @u",
                    ("@s", hero.InitialStar), ("@pw", StatCalculator.Power(cfg, stats)), ("@u", row.Uid));
                raised += u.ExecuteNonQuery();
            }
        }
        return raised;
    }

    private static DbCommand Command(DbConnection conn, DbTransaction? tx, string sql, params (string Name, object Value)[] args)
    {
        var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var (name, value) in args)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value;
            cmd.Parameters.Add(p);
        }
        return cmd;
    }

    protected static object? Scalar(DbConnection conn, string sql, DbTransaction? tx = null)
    {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        return cmd.ExecuteScalar();
    }

    protected static void Exec(DbConnection conn, string sql, DbTransaction? tx = null)
    {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }
}

public sealed class SqliteDatabase : Database
{
    private readonly string _connectionString;

    public string Path { get; }

    public SqliteDatabase(string path)
    {
        Path = path;
        var dir = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWriteCreate,
            DefaultTimeout = 30,
        }.ToString();
    }

    public override string Provider => SqliteProvider;
    public override string Describe => "sqlite:" + Path;

    public override DbConnection Open()
    {
        var conn = new SqliteConnection(_connectionString);
        conn.Open();
        Exec(conn, "PRAGMA foreign_keys = ON;");
        return conn;
    }

    // BEGIN IMMEDIATE: one writer at a time, so read-modify-write in a request never interleaves.
    public override DbTransaction BeginWrite(DbConnection conn) => ((SqliteConnection)conn).BeginTransaction(deferred: false);

    public override void Migrate(GameConfig cfg)
    {
        using var conn = (SqliteConnection)Open();
        int version = Convert.ToInt32(Scalar(conn, "PRAGMA user_version;"));
        if (version < 1) Exec(conn, V1);
        if (version < 2 && !HasColumn(conn, "players", "stamina_updated_at"))
            Exec(conn, "ALTER TABLE players ADD COLUMN stamina_updated_at INTEGER NOT NULL DEFAULT 0;");
        if (version < 3) Exec(conn, V3);
        // Version 4: arena tiers (markdown/stages.md).
        if (version < 4 && !HasColumn(conn, "player_arena", "tier"))
            Exec(conn, "ALTER TABLE player_arena ADD COLUMN tier INTEGER NOT NULL DEFAULT 1; ALTER TABLE player_arena ADD COLUMN tier_exp INTEGER NOT NULL DEFAULT 0;");
        // Version 5: hero liberation (markdown/hero_liberation.md).
        if (version < 5 && !HasColumn(conn, "player_heroes", "lib_step"))
            Exec(conn, "ALTER TABLE player_heroes ADD COLUMN lib_step INTEGER NOT NULL DEFAULT 0;");
        // Version 6: idle time milestones + lucky wheel.
        if (version < 6 && !HasColumn(conn, "player_activity", "idle_total_seconds"))
            Exec(conn, """
                ALTER TABLE player_activity ADD COLUMN idle_total_seconds INTEGER NOT NULL DEFAULT 0;
                ALTER TABLE player_activity ADD COLUMN idle_time_claimed INTEGER NOT NULL DEFAULT 0;
                """);
        if (version < 6)
            Exec(conn, """
                CREATE TABLE IF NOT EXISTS player_wheel (
                    player_id     INTEGER NOT NULL REFERENCES players(id),
                    wheel_type    INTEGER NOT NULL,
                    points        INTEGER NOT NULL DEFAULT 0,
                    boxes_claimed TEXT    NOT NULL DEFAULT '[]',
                    free_day      INTEGER NOT NULL DEFAULT -1,
                    free_used     INTEGER NOT NULL DEFAULT 0,
                    PRIMARY KEY (player_id, wheel_type)
                );
                """);
        // Version 8: gold exchange claims (CONTRACT §5).
        if (version < 8)
            Exec(conn, """
                CREATE TABLE IF NOT EXISTS player_gold (
                    player_id INTEGER NOT NULL REFERENCES players(id),
                    pack_id   INTEGER NOT NULL,
                    "left"    INTEGER NOT NULL,
                    mark      INTEGER NOT NULL,
                    PRIMARY KEY (player_id, pack_id)
                );
                """);
        if (version < 9)
            Exec(conn, """
                CREATE TABLE IF NOT EXISTS player_baratie (
                    player_id  INTEGER NOT NULL REFERENCES players(id),
                    dish_type  INTEGER NOT NULL,
                    level      INTEGER NOT NULL,
                    day        INTEGER NOT NULL,
                    free_used  INTEGER NOT NULL,
                    bought     INTEGER NOT NULL,
                    PRIMARY KEY (player_id, dish_type)
                );
                CREATE TABLE IF NOT EXISTS player_tower (
                    player_id  INTEGER NOT NULL PRIMARY KEY REFERENCES players(id),
                    floor      INTEGER NOT NULL,
                    day        INTEGER NOT NULL,
                    free_used  INTEGER NOT NULL,
                    bought     INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS tower_records (
                    floor      INTEGER NOT NULL,
                    kind       INTEGER NOT NULL,
                    player_id  INTEGER NOT NULL REFERENCES players(id),
                    name       TEXT    NOT NULL,
                    power      INTEGER NOT NULL,
                    rounds     INTEGER NOT NULL,
                    at         INTEGER NOT NULL,
                    PRIMARY KEY (floor, kind)
                );
                """);
        // Version 10: VIP (Bỏ Thể lực + VIP + Đánh nhanh) and Quick Battle daily counters.
        if (version < 10 && !HasColumn(conn, "players", "vip"))
            Exec(conn, """
                ALTER TABLE players ADD COLUMN vip INTEGER NOT NULL DEFAULT 0;
                ALTER TABLE player_activity ADD COLUMN quick_day INTEGER NOT NULL DEFAULT -1;
                ALTER TABLE player_activity ADD COLUMN quick_free_used INTEGER NOT NULL DEFAULT 0;
                ALTER TABLE player_activity ADD COLUMN quick_bought INTEGER NOT NULL DEFAULT 0;
                """);
        // Version 7: heroes start at InitialStar; the star raise and the version bump commit together.
        using var tx = conn.BeginTransaction();
        if (version < 7) RaiseHeroesToInitialStar(conn, tx, cfg);
        Exec(conn, $"PRAGMA user_version = {SchemaVersion};", tx);
        tx.Commit();
    }

    private static bool HasColumn(SqliteConnection conn, string table, string column)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"PRAGMA table_info({table});";
        using var r = cmd.ExecuteReader();
        while (r.Read()) if (r.GetString(1) == column) return true;
        return false;
    }

    // Version 1: ARCHITECTURE §3 tables (CREATE IF NOT EXISTS also adopts pre-versioning databases).
    private const string V1 = """
            PRAGMA journal_mode = WAL;

            CREATE TABLE IF NOT EXISTS players (
                id            INTEGER PRIMARY KEY AUTOINCREMENT,
                device_id     TEXT    NOT NULL UNIQUE,
                session_token TEXT    UNIQUE,
                name          TEXT    NOT NULL,
                level         INTEGER NOT NULL DEFAULT 1,
                exp           INTEGER NOT NULL DEFAULT 0,
                gold          INTEGER NOT NULL DEFAULT 0,
                gem           INTEGER NOT NULL DEFAULT 0,
                stamina       INTEGER NOT NULL DEFAULT 0,
                updated_at    TEXT    NOT NULL
            );

            CREATE TABLE IF NOT EXISTS player_heroes (
                uid       INTEGER PRIMARY KEY AUTOINCREMENT,
                player_id INTEGER NOT NULL REFERENCES players(id),
                hero_id   INTEGER NOT NULL,
                level     INTEGER NOT NULL DEFAULT 1,
                star      INTEGER NOT NULL DEFAULT 1,
                break_lv  INTEGER NOT NULL DEFAULT 0,
                exp       INTEGER NOT NULL DEFAULT 0,
                power     INTEGER NOT NULL DEFAULT 0
            );
            CREATE INDEX IF NOT EXISTS ix_player_heroes_player ON player_heroes(player_id);

            CREATE TABLE IF NOT EXISTS player_items (
                player_id INTEGER NOT NULL REFERENCES players(id),
                item_id   INTEGER NOT NULL,
                count     INTEGER NOT NULL DEFAULT 0,
                PRIMARY KEY (player_id, item_id)
            );

            CREATE TABLE IF NOT EXISTS player_equips (
                uid               INTEGER PRIMARY KEY AUTOINCREMENT,
                player_id         INTEGER NOT NULL REFERENCES players(id),
                equip_id          INTEGER NOT NULL,
                level             INTEGER NOT NULL DEFAULT 1,
                equipped_hero_uid INTEGER
            );

            CREATE TABLE IF NOT EXISTS player_formations (
                player_id  INTEGER NOT NULL REFERENCES players(id),
                slot_index INTEGER NOT NULL,
                hero_uid   INTEGER NOT NULL REFERENCES player_heroes(uid),
                PRIMARY KEY (player_id, slot_index)
            );

            CREATE TABLE IF NOT EXISTS player_stages (
                player_id  INTEGER NOT NULL REFERENCES players(id),
                stage_id   INTEGER NOT NULL,
                stars      INTEGER NOT NULL DEFAULT 0,
                cleared_at TEXT,
                PRIMARY KEY (player_id, stage_id)
            );

            CREATE TABLE IF NOT EXISTS gacha_pity (
                player_id  INTEGER NOT NULL REFERENCES players(id),
                banner_id  INTEGER NOT NULL,
                pull_count INTEGER NOT NULL DEFAULT 0,
                PRIMARY KEY (player_id, banner_id)
            );
            """;

    // Version 3: daily activities, mail, shop and arena (CONTRACT §5, Giai đoạn 3).
    private const string V3 = """
            CREATE TABLE IF NOT EXISTS player_activity (
                player_id       INTEGER PRIMARY KEY REFERENCES players(id),
                signin_count    INTEGER NOT NULL DEFAULT 0,
                signin_last_day INTEGER NOT NULL DEFAULT -1,
                idle_since      INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS player_mails (
                id          INTEGER PRIMARY KEY AUTOINCREMENT,
                player_id   INTEGER NOT NULL REFERENCES players(id),
                title       TEXT    NOT NULL,
                body        TEXT    NOT NULL,
                attachments TEXT    NOT NULL,
                created_at  INTEGER NOT NULL,
                claimed     INTEGER NOT NULL DEFAULT 0
            );
            CREATE INDEX IF NOT EXISTS ix_player_mails_player ON player_mails(player_id);

            CREATE TABLE IF NOT EXISTS player_shop (
                player_id INTEGER NOT NULL REFERENCES players(id),
                shop_id   INTEGER NOT NULL,
                day       INTEGER NOT NULL,
                bought    INTEGER NOT NULL DEFAULT 0,
                PRIMARY KEY (player_id, shop_id)
            );

            CREATE TABLE IF NOT EXISTS player_arena (
                player_id    INTEGER PRIMARY KEY REFERENCES players(id),
                points       INTEGER NOT NULL,
                wins         INTEGER NOT NULL DEFAULT 0,
                losses       INTEGER NOT NULL DEFAULT 0,
                tickets_day  INTEGER NOT NULL DEFAULT -1,
                tickets_used INTEGER NOT NULL DEFAULT 0
            );
            CREATE INDEX IF NOT EXISTS ix_player_arena_points ON player_arena(points);

            CREATE TABLE IF NOT EXISTS arena_settlements (
                day        INTEGER PRIMARY KEY,
                settled_at INTEGER NOT NULL
            );
            """;
}

public sealed class PostgresDatabase : Database
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly string _describe;

    // Arbitrary constant key for the session-level advisory lock held while migrating.
    private const long MigrationLockKey = 0x47505F4D49475254; // "GP_MIGRT"

    public PostgresDatabase(string connectionString)
    {
        var b = new NpgsqlConnectionStringBuilder(connectionString);
        _describe = $"postgres:{b.Host}:{b.Port}/{b.Database}" + (string.IsNullOrEmpty(b.SearchPath) ? "" : $" (schema {b.SearchPath})");
        _dataSource = NpgsqlDataSource.Create(b);
    }

    public override string Provider => PostgresProvider;
    public override string Describe => _describe;

    public override DbConnection Open() => _dataSource.OpenConnection();

    // READ COMMITTED + row lock on the player (PlayerRepository.LockPlayer) — safe across several server instances.
    public override DbTransaction BeginWrite(DbConnection conn) => conn.BeginTransaction(IsolationLevel.ReadCommitted);

    public override void Migrate(GameConfig cfg)
    {
        using var conn = Open();
        Exec(conn, $"SELECT pg_advisory_lock({MigrationLockKey})");
        try
        {
            using var tx = conn.BeginTransaction();
            Exec(conn, "CREATE TABLE IF NOT EXISTS schema_info (version INTEGER NOT NULL)", tx);
            int version = Convert.ToInt32(Scalar(conn, "SELECT COALESCE(MAX(version), 0) FROM schema_info", tx));
            // V1 already has every column up to SchemaVersion 2, so a fresh database jumps straight to the current version.
            if (version < 1) Exec(conn, V1, tx);
            if (version < 3) Exec(conn, V3, tx);
            if (version < 4)
                Exec(conn, "ALTER TABLE player_arena ADD COLUMN IF NOT EXISTS tier INTEGER NOT NULL DEFAULT 1; ALTER TABLE player_arena ADD COLUMN IF NOT EXISTS tier_exp INTEGER NOT NULL DEFAULT 0;", tx);
            if (version < 5)
                Exec(conn, "ALTER TABLE player_heroes ADD COLUMN IF NOT EXISTS lib_step INTEGER NOT NULL DEFAULT 0;", tx);
            if (version < 6)
                Exec(conn, """
                    ALTER TABLE player_activity ADD COLUMN IF NOT EXISTS idle_total_seconds BIGINT NOT NULL DEFAULT 0;
                    ALTER TABLE player_activity ADD COLUMN IF NOT EXISTS idle_time_claimed INTEGER NOT NULL DEFAULT 0;
                    CREATE TABLE IF NOT EXISTS player_wheel (
                        player_id     BIGINT  NOT NULL REFERENCES players(id),
                        wheel_type    INTEGER NOT NULL,
                        points        INTEGER NOT NULL DEFAULT 0,
                        boxes_claimed TEXT    NOT NULL DEFAULT '[]',
                        free_day      BIGINT  NOT NULL DEFAULT -1,
                        free_used     INTEGER NOT NULL DEFAULT 0,
                        PRIMARY KEY (player_id, wheel_type)
                    );
                    """, tx);
            if (version < 8)
                Exec(conn, """
                    CREATE TABLE IF NOT EXISTS player_gold (
                        player_id BIGINT  NOT NULL REFERENCES players(id),
                        pack_id   INTEGER NOT NULL,
                        "left"    INTEGER NOT NULL,
                        mark      BIGINT  NOT NULL,
                        PRIMARY KEY (player_id, pack_id)
                    );
                    """, tx);
            if (version < 9)
                Exec(conn, """
                    CREATE TABLE IF NOT EXISTS player_baratie (
                        player_id  BIGINT  NOT NULL REFERENCES players(id),
                        dish_type  INTEGER NOT NULL,
                        level      INTEGER NOT NULL,
                        day        BIGINT  NOT NULL,
                        free_used  INTEGER NOT NULL,
                        bought     INTEGER NOT NULL,
                        PRIMARY KEY (player_id, dish_type)
                    );
                    CREATE TABLE IF NOT EXISTS player_tower (
                        player_id  BIGINT  NOT NULL PRIMARY KEY REFERENCES players(id),
                        floor      INTEGER NOT NULL,
                        day        BIGINT  NOT NULL,
                        free_used  INTEGER NOT NULL,
                        bought     INTEGER NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS tower_records (
                        floor      INTEGER NOT NULL,
                        kind       INTEGER NOT NULL,
                        player_id  BIGINT  NOT NULL REFERENCES players(id),
                        name       TEXT    NOT NULL,
                        power      BIGINT  NOT NULL,
                        rounds     INTEGER NOT NULL,
                        at         BIGINT  NOT NULL,
                        PRIMARY KEY (floor, kind)
                    );
                    """, tx);
            if (version < 10)
                Exec(conn, """
                    ALTER TABLE players ADD COLUMN IF NOT EXISTS vip INTEGER NOT NULL DEFAULT 0;
                    ALTER TABLE player_activity ADD COLUMN IF NOT EXISTS quick_day BIGINT NOT NULL DEFAULT -1;
                    ALTER TABLE player_activity ADD COLUMN IF NOT EXISTS quick_free_used INTEGER NOT NULL DEFAULT 0;
                    ALTER TABLE player_activity ADD COLUMN IF NOT EXISTS quick_bought INTEGER NOT NULL DEFAULT 0;
                    """, tx);
            if (version < 7) RaiseHeroesToInitialStar(conn, tx, cfg);
            Exec(conn, "DELETE FROM schema_info", tx);
            Exec(conn, $"INSERT INTO schema_info (version) VALUES ({SchemaVersion})", tx);
            tx.Commit();
        }
        finally
        {
            Exec(conn, $"SELECT pg_advisory_unlock({MigrationLockKey})");
        }
    }

    private const string V1 = """
            CREATE TABLE IF NOT EXISTS players (
                id                 BIGINT  GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                device_id          TEXT    NOT NULL UNIQUE,
                session_token      TEXT    UNIQUE,
                name               TEXT    NOT NULL,
                level              INTEGER NOT NULL DEFAULT 1,
                exp                BIGINT  NOT NULL DEFAULT 0,
                gold               BIGINT  NOT NULL DEFAULT 0,
                gem                BIGINT  NOT NULL DEFAULT 0,
                stamina            BIGINT  NOT NULL DEFAULT 0,
                updated_at         TEXT    NOT NULL,
                stamina_updated_at BIGINT  NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS player_heroes (
                uid       BIGINT  GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                player_id BIGINT  NOT NULL REFERENCES players(id),
                hero_id   INTEGER NOT NULL,
                level     INTEGER NOT NULL DEFAULT 1,
                star      INTEGER NOT NULL DEFAULT 1,
                break_lv  INTEGER NOT NULL DEFAULT 0,
                exp       BIGINT  NOT NULL DEFAULT 0,
                power     BIGINT  NOT NULL DEFAULT 0
            );
            CREATE INDEX IF NOT EXISTS ix_player_heroes_player ON player_heroes(player_id);

            CREATE TABLE IF NOT EXISTS player_items (
                player_id BIGINT  NOT NULL REFERENCES players(id),
                item_id   INTEGER NOT NULL,
                count     BIGINT  NOT NULL DEFAULT 0,
                PRIMARY KEY (player_id, item_id)
            );

            CREATE TABLE IF NOT EXISTS player_equips (
                uid               BIGINT  GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                player_id         BIGINT  NOT NULL REFERENCES players(id),
                equip_id          INTEGER NOT NULL,
                level             INTEGER NOT NULL DEFAULT 1,
                equipped_hero_uid BIGINT
            );
            CREATE INDEX IF NOT EXISTS ix_player_equips_player ON player_equips(player_id);

            CREATE TABLE IF NOT EXISTS player_formations (
                player_id  BIGINT  NOT NULL REFERENCES players(id),
                slot_index INTEGER NOT NULL,
                hero_uid   BIGINT  NOT NULL REFERENCES player_heroes(uid),
                PRIMARY KEY (player_id, slot_index)
            );

            CREATE TABLE IF NOT EXISTS player_stages (
                player_id  BIGINT  NOT NULL REFERENCES players(id),
                stage_id   INTEGER NOT NULL,
                stars      INTEGER NOT NULL DEFAULT 0,
                cleared_at TEXT,
                PRIMARY KEY (player_id, stage_id)
            );

            CREATE TABLE IF NOT EXISTS gacha_pity (
                player_id  BIGINT  NOT NULL REFERENCES players(id),
                banner_id  INTEGER NOT NULL,
                pull_count INTEGER NOT NULL DEFAULT 0,
                PRIMARY KEY (player_id, banner_id)
            );
            """;

    private const string V3 = """
            CREATE TABLE IF NOT EXISTS player_activity (
                player_id       BIGINT  PRIMARY KEY REFERENCES players(id),
                signin_count    INTEGER NOT NULL DEFAULT 0,
                signin_last_day BIGINT  NOT NULL DEFAULT -1,
                idle_since      BIGINT  NOT NULL
            );

            CREATE TABLE IF NOT EXISTS player_mails (
                id          BIGINT  GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                player_id   BIGINT  NOT NULL REFERENCES players(id),
                title       TEXT    NOT NULL,
                body        TEXT    NOT NULL,
                attachments TEXT    NOT NULL,
                created_at  BIGINT  NOT NULL,
                claimed     INTEGER NOT NULL DEFAULT 0
            );
            CREATE INDEX IF NOT EXISTS ix_player_mails_player ON player_mails(player_id);

            CREATE TABLE IF NOT EXISTS player_shop (
                player_id BIGINT  NOT NULL REFERENCES players(id),
                shop_id   INTEGER NOT NULL,
                day       BIGINT  NOT NULL,
                bought    INTEGER NOT NULL DEFAULT 0,
                PRIMARY KEY (player_id, shop_id)
            );

            CREATE TABLE IF NOT EXISTS player_arena (
                player_id    BIGINT  PRIMARY KEY REFERENCES players(id),
                points       INTEGER NOT NULL,
                wins         INTEGER NOT NULL DEFAULT 0,
                losses       INTEGER NOT NULL DEFAULT 0,
                tickets_day  BIGINT  NOT NULL DEFAULT -1,
                tickets_used INTEGER NOT NULL DEFAULT 0
            );
            CREATE INDEX IF NOT EXISTS ix_player_arena_points ON player_arena(points);

            CREATE TABLE IF NOT EXISTS arena_settlements (
                day        BIGINT PRIMARY KEY,
                settled_at BIGINT NOT NULL
            );
            """;
}
