using Microsoft.Data.Sqlite;

namespace GameProto.Server.Infrastructure;

/// <summary>SQLite connection factory + schema (ARCHITECTURE.md §3, CONTRACT.md §5).</summary>
public sealed class Database
{
    private readonly string _connectionString;

    public string Path { get; }

    public Database(string path)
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

    public SqliteConnection Open()
    {
        var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON;";
        cmd.ExecuteNonQuery();
        return conn;
    }

    /// <summary>Round-trips a trivial query; throws if the database is unreachable or broken.</summary>
    public void Ping()
    {
        using var conn = Open();
        if (Scalar(conn, "SELECT 1;") != 1) throw new InvalidOperationException("SELECT 1 returned an unexpected value");
    }

    /// <summary>Current schema version, stored in PRAGMA user_version.</summary>
    public const int SchemaVersion = 2;

    public void Migrate()
    {
        using var conn = Open();
        int version = Scalar(conn, "PRAGMA user_version;");
        if (version < 1) Exec(conn, V1);
        if (version < 2 && !HasColumn(conn, "players", "stamina_updated_at"))
            Exec(conn, "ALTER TABLE players ADD COLUMN stamina_updated_at INTEGER NOT NULL DEFAULT 0;");
        Exec(conn, $"PRAGMA user_version = {SchemaVersion};");
    }

    private static int Scalar(SqliteConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static void Exec(SqliteConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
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
}
