using GameProto.Core.Protocol;
using GameProto.Server.Infrastructure;
using Microsoft.Data.Sqlite;

namespace GameProto.Server.Tests;

/// <summary>CONTRACT §2.3: player EXP and VIP, with a fake clock.</summary>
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
        Assert.Equal(0, p.I("vip"));
        Assert.Equal(100, p.L("expToNext"));
        Assert.Equal(f.Time.Unix, p.L("serverTime"));
    }

    [Fact]
    public async Task AdminSetVip_RaisesIdleCap_AndIsRejectedOutOfRange()
    {
        var device = "vip-" + Guid.NewGuid();
        var (c, r) = await f.LoginAsync(device);
        using var _c = c;
        Assert.Equal(12 * 3600, r.GetProperty("idle").L("maxSeconds")); // VIP0

        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.AdminSetVip, new { vip = 23 }));

        var set = await c.CallOkAsync(MsgIds.AdminSetVip, new { vip = 5 });
        Assert.Equal(5, set.GetProperty("player").I("vip"));

        var (c2, login2) = await f.LoginAsync(device);
        c2.Dispose();
        Assert.Equal(5, login2.GetProperty("player").I("vip"));
        Assert.Equal(18 * 3600, login2.GetProperty("idle").L("maxSeconds")); // VIP5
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
