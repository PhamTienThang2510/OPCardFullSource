using System.Text.Json;
using GameProto.Core.Protocol;
using GameProto.Server.Infrastructure;
using Microsoft.Data.Sqlite;

namespace GameProto.Server.Tests;

/// <summary>CONTRACT §2.3 "Đổi Vàng" — 2201 GOLD_INFO / 2202 GOLD_BUY over a real WebSocket with a fake clock.</summary>
public class GoldExchangeTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private const long FreeGold = 377L * 60, Pack2Gold = 377L * 120, Pack3Gold = 377L * 300;

    /// <summary>A Vietnam (UTC+7) wall-clock time in December 2026.</summary>
    private static DateTimeOffset Vn(int day, int hour, int minute = 0) => new(2026, 12, day, hour, minute, 0, TimeSpan.FromHours(7));
    private static long Unix(DateTimeOffset t) => t.ToUnixTimeSeconds();

    private static int Left(JsonElement resp, int id) =>
        resp.GetProperty("packs").EnumerateArray().Single(p => p.GetProperty("id").GetInt32() == id).GetProperty("left").GetInt32();
    private static int[] Lefts(JsonElement resp) =>
        resp.GetProperty("packs").EnumerateArray().Select(p => p.GetProperty("left").GetInt32()).ToArray();

    [Fact]
    public async Task NewAccount_Has3_10_10_AndPackStatesMatchContract()
    {
        f.Time.Now = Vn(1, 10);
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var info = await c.CallOkAsync(MsgIds.GoldInfo);
        Assert.Equal([3, 10, 10], Lefts(info));
        var packs = info.GetProperty("packs").EnumerateArray().ToList();
        Assert.Equal([1, 2, 3], packs.Select(p => p.GetProperty("id").GetInt32()));
        Assert.Equal([3, 10, 10], packs.Select(p => p.GetProperty("max").GetInt32()));
        Assert.Equal([0, 2, 2], packs.Select(p => p.GetProperty("costItemId").GetInt32()));
        Assert.Equal([0L, 20L, 50L], packs.Select(p => p.L("cost")));
        Assert.Equal([FreeGold, Pack2Gold, Pack3Gold], packs.Select(p => p.L("gold")));
        Assert.Equal(Unix(Vn(1, 19)), info.L("nextFreeAt"));
        Assert.Equal(Unix(Vn(2, 0)), info.L("resetAt"));
    }

    [Fact]
    public async Task FreePack_ClaimsUntilEmpty_Then2008_AndStacksAtMost3()
    {
        f.Time.Now = Vn(1, 10);
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long gold = login.Gold(), gem = login.Gem();
        for (int i = 1; i <= 3; i++)
        {
            var r = await c.CallOkAsync(MsgIds.GoldBuy, new { id = 1 });
            Assert.Equal(FreeGold, r.L("gold"));
            Assert.Equal(gold + FreeGold * i, r.Gold());
            Assert.Equal(gem, r.Gem());
            Assert.Equal(3 - i, Left(r, 1));
            Assert.Equal(Unix(Vn(1, 19)), r.L("nextFreeAt"));
            Assert.Equal(Unix(Vn(2, 0)), r.L("resetAt"));
            Assert.Empty(r.GetProperty("items").EnumerateArray());
        }
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.GoldBuy, new { id = 1 }));

        f.Time.Now = Vn(1, 18, 59);
        Assert.Equal(0, Left(await c.CallOkAsync(MsgIds.GoldInfo), 1));
        f.Time.Now = Vn(1, 19);
        Assert.Equal(1, Left(await c.CallOkAsync(MsgIds.GoldInfo), 1));
        f.Time.Now = Vn(2, 0);
        Assert.Equal(2, Left(await c.CallOkAsync(MsgIds.GoldInfo), 1));

        // Away for 2 days: many marks passed, still capped at Time = 3.
        f.Time.Now = Vn(4, 0, 30);
        var info = await c.CallOkAsync(MsgIds.GoldInfo);
        Assert.Equal(3, Left(info, 1));
        Assert.Equal(Unix(Vn(4, 9)), info.L("nextFreeAt"));
        var after = await c.CallOkAsync(MsgIds.GoldBuy, new { id = 1 });
        Assert.Equal(2, Left(after, 1));
        Assert.Equal([2, 10, 10], Lefts(after));
    }

    [Fact]
    public async Task PaidPack_SpendsGem_NotEnoughGem2001ChangesNothing_ResetsNextDay()
    {
        f.Time.Now = Vn(1, 10);
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long pid = login.GetProperty("player").L("id");
        long gold = login.Gold(), gem = login.Gem();

        var r = await c.CallOkAsync(MsgIds.GoldBuy, new { id = 3 });
        Assert.Equal(Pack3Gold, r.L("gold"));
        Assert.Equal((gold + Pack3Gold, gem - 50), (r.Gold(), r.Gem()));
        Assert.Equal([3, 10, 9], Lefts(r));

        // Not enough Gem: 2001, nothing spent, no claim used, no gold.
        f.Sql("UPDATE players SET gem = 19 WHERE id = @p", ("@p", pid));
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.GoldBuy, new { id = 2 }));
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.GoldBuy, new { id = 3 }));
        var info = await c.CallOkAsync(MsgIds.GoldInfo);
        Assert.Equal([3, 10, 9], Lefts(info));
        var me = await c.CallOkAsync(MsgIds.GoldBuy, new { id = 1 }); // free pack still works and shows the untouched wallet
        Assert.Equal((gold + Pack3Gold + FreeGold, 19L), (me.Gold(), me.Gem()));

        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.GoldBuy, new { id = 9 }));

        // Use up pack 2 (10 × 20 gem), then 2008 before any gem check.
        f.Sql("UPDATE players SET gem = 200 WHERE id = @p", ("@p", pid));
        for (int i = 0; i < 10; i++) r = await c.CallOkAsync(MsgIds.GoldBuy, new { id = 2 });
        Assert.Equal(0, r.Gem());
        Assert.Equal(0, Left(r, 2));
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.GoldBuy, new { id = 2 }));

        // Same day 23:59: still 0; new reset day: back to 10 (no stacking).
        f.Time.Now = Vn(1, 23, 59);
        Assert.Equal(0, Left(await c.CallOkAsync(MsgIds.GoldInfo), 2));
        f.Time.Now = Vn(2, 0);
        info = await c.CallOkAsync(MsgIds.GoldInfo);
        Assert.Equal(10, Left(info, 2));
        Assert.Equal(10, Left(info, 3));
        Assert.Equal(Unix(Vn(3, 0)), info.L("resetAt"));
    }
}

/// <summary>Schema version 8: player_gold table, added idempotently to a version 7 database.</summary>
public class GoldExchangeMigrationTests
{
    [Fact]
    public void Version7Database_GetsPlayerGold_Idempotent()
    {
        var cfg = TestConfig.Real;
        var path = Path.Combine(Path.GetTempPath(), $"gp_migrate8_{Guid.NewGuid():N}.db");
        try
        {
            var db = new SqliteDatabase(path);
            db.Migrate(cfg);
            using (var conn = db.Open())
            {
                Exec(conn, "INSERT INTO players (device_id, name, updated_at, gold) VALUES ('old', 'Old', 'x', 123)");
                Exec(conn, "DROP TABLE player_gold");
                Exec(conn, "PRAGMA user_version = 7");
            }

            db.Migrate(cfg);
            db.Migrate(cfg); // idempotent

            using var c2 = db.Open();
            Assert.True(Database.SchemaVersion >= 8);
            Assert.Equal(Database.SchemaVersion, Convert.ToInt32(Scalar(c2, "PRAGMA user_version")));
            Assert.Equal(0, Convert.ToInt32(Scalar(c2, "SELECT COUNT(*) FROM player_gold"))); // no row = full Time
            Assert.Equal(123, Convert.ToInt64(Scalar(c2, "SELECT gold FROM players WHERE device_id = 'old'")));
            Exec(c2, "INSERT INTO player_gold (player_id, pack_id, \"left\", mark) VALUES (1, 1, 2, 1764522000)");
            Assert.Equal(2, Convert.ToInt32(Scalar(c2, "SELECT \"left\" FROM player_gold WHERE player_id = 1 AND pack_id = 1")));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            foreach (var suffix in new[] { "", "-wal", "-shm" }) File.Delete(path + suffix);
        }
    }

    private static void Exec(System.Data.Common.DbConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    private static object? Scalar(System.Data.Common.DbConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return cmd.ExecuteScalar();
    }
}
