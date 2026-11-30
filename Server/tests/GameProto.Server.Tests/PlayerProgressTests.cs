using GameProto.Core.Protocol;
using GameProto.Server.Infrastructure;
using Microsoft.Data.Sqlite;

namespace GameProto.Server.Tests;

/// <summary>CONTRACT §2.3: lazy stamina regen and player EXP, with a fake clock.</summary>
public class PlayerProgressTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private async Task<System.Text.Json.JsonElement> Relogin(string device)
    {
        var (c, r) = await f.LoginAsync(device);
        c.Dispose();
        return r.GetProperty("player");
    }

    [Fact]
    public async Task NewAccount_ReportsCapsAndNextLevel()
    {
        var (c, r) = await f.LoginAsync();
        using var _c = c;
        var p = r.GetProperty("player");
        Assert.Equal(60, p.L("staminaMax"));
        Assert.Equal(0, p.L("nextStaminaAt"));
        Assert.Equal(100, p.L("expToNext"));
        Assert.Equal(f.Time.Unix, p.L("serverTime"));
    }

    [Fact]
    public async Task Stamina_RegeneratesOnePer5Minutes_UpToMax()
    {
        var device = "regen-" + Guid.NewGuid();
        var (c, _) = await f.LoginAsync(device);
        using var _c = c;
        long start = f.Time.Unix;

        var battle = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 101 });
        var p = battle.GetProperty("player");
        Assert.Equal(54, p.L("stamina"));
        Assert.Equal(start + 300, p.L("nextStaminaAt"));

        f.Time.Advance(TimeSpan.FromSeconds(299));
        Assert.Equal(54, (await Relogin(device)).L("stamina"));

        f.Time.Advance(TimeSpan.FromSeconds(1 + 2 * 300 + 30)); // 3 ticks total, 30 s into the 4th
        p = await Relogin(device);
        Assert.Equal(57, p.L("stamina"));
        Assert.Equal(start + 4 * 300, p.L("nextStaminaAt"));

        f.Time.Advance(TimeSpan.FromHours(5));
        p = await Relogin(device);
        Assert.Equal(60, p.L("stamina"));
        Assert.Equal(0, p.L("nextStaminaAt"));
    }

    [Fact]
    public async Task StaminaAboveMax_IsKept()
    {
        var device = "overcap-" + Guid.NewGuid();
        var (c, r) = await f.LoginAsync(device);
        c.Dispose();
        f.Sql("UPDATE players SET stamina = 75 WHERE id = @p", ("@p", r.GetProperty("player").L("id")));
        f.Time.Advance(TimeSpan.FromHours(2));
        var p = await Relogin(device);
        Assert.Equal(75, p.L("stamina"));
        Assert.Equal(0, p.L("nextStaminaAt"));
    }

    [Fact]
    public async Task Wins_GrantPlayerExp_AndLevelUp()
    {
        f.Random.Seed = 1;
        var (c, _) = await f.LoginAsync();
        using var _c = c;

        var first = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 101 });
        Assert.Equal(60, first.L("expGained"));
        Assert.Equal((1, 60L), (first.GetProperty("player").I("level"), first.GetProperty("player").L("exp")));

        var second = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 101 });
        var p = second.GetProperty("player");
        Assert.Equal(2, p.I("level"));
        Assert.Equal(20, p.L("exp"));          // 120 - 100
        Assert.Equal(150, p.L("expToNext"));
    }
}

public class MigrationTests
{
    [Fact]
    public void PreVersioningDatabase_GainsStaminaColumn_AndKeepsRows()
    {
        var path = Path.Combine(Path.GetTempPath(), $"gp_migrate_{Guid.NewGuid():N}.db");
        try
        {
            using (var conn = new SqliteConnection($"Data Source={path}"))
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = """
                    CREATE TABLE players (id INTEGER PRIMARY KEY AUTOINCREMENT, device_id TEXT NOT NULL UNIQUE, session_token TEXT UNIQUE,
                        name TEXT NOT NULL, level INTEGER NOT NULL DEFAULT 1, exp INTEGER NOT NULL DEFAULT 0, gold INTEGER NOT NULL DEFAULT 0,
                        gem INTEGER NOT NULL DEFAULT 0, stamina INTEGER NOT NULL DEFAULT 0, updated_at TEXT NOT NULL);
                    INSERT INTO players (device_id, name, gold, updated_at) VALUES ('old', 'Old', 123, 'x');
                    """;
                cmd.ExecuteNonQuery();
            }

            var db = new SqliteDatabase(path);
            db.Migrate(TestConfig.Real);
            db.Migrate(TestConfig.Real); // idempotent

            using var c2 = db.Open();
            using var q = c2.CreateCommand();
            q.CommandText = "SELECT gold, stamina_updated_at, (SELECT user_version FROM pragma_user_version) FROM players WHERE device_id = 'old'";
            using var r = q.ExecuteReader();
            Assert.True(r.Read());
            Assert.Equal(123, r.GetInt64(0));
            Assert.Equal(0, r.GetInt64(1));
            Assert.Equal(Database.SchemaVersion, r.GetInt32(2));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            foreach (var suffix in new[] { "", "-wal", "-shm" }) File.Delete(path + suffix);
        }
    }
}
