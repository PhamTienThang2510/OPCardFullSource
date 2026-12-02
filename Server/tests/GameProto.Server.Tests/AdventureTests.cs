using System.Text.Json;
using GameProto.Core.Protocol;
using GameProto.Server.Infrastructure;
using Microsoft.Data.Sqlite;

namespace GameProto.Server.Tests;

/// <summary>
/// CONTRACT §2.3 "Phiêu lưu" — 2301.. Baratie, 2401.. Impel Down over a real WebSocket with a fake clock and the real
/// Configs/adventure.json (markdown/baratie.md, impel-down.md).
/// </summary>
public class AdventureTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private const int Belly = 1, Crystal = 1001, HeroExp = 8001;

    private static DateTimeOffset Vn(int day, int hour, int minute = 0) => new(2026, 12, day, hour, minute, 0, TimeSpan.FromHours(7));
    private static long Pid(JsonElement login) => login.GetProperty("player").L("id");
    private static long Count(JsonElement list, int itemId) =>
        list.EnumerateArray().Where(x => x.I("itemId") == itemId).Sum(x => x.L("count"));
    private static long Reward(JsonElement resp, int itemId) => Count(resp.GetProperty("rewards"), itemId);
    private static long Item(JsonElement resp, int itemId) => Count(resp.GetProperty("items"), itemId);
    private static JsonElement Dish(JsonElement resp, int type) => resp.A("dishes").Single(d => d.I("type") == type);
    private static JsonElement Attempts(JsonElement dish) => dish.GetProperty("attempts");

    private async Task<(WsClient c, JsonElement login, long pid)> Player(int level, bool strong = true, long gem = 1000)
    {
        f.Time.Now = Vn(1, 10);
        var (c, login) = await f.LoginAsync();
        long pid = Pid(login);
        f.Sql("UPDATE players SET level = @l, gem = @g WHERE id = @p", ("@l", level), ("@g", gem), ("@p", pid));
        if (strong) f.Sql("UPDATE player_heroes SET level = 100, star = 6, break_lv = 3 WHERE player_id = @p", ("@p", pid));
        return (c, login, pid);
    }

    private void SetDish(long pid, int type, int level) =>
        f.Sql("INSERT INTO player_baratie (player_id, dish_type, level, day, free_used, bought) VALUES (@p, @t, @l, -1, 0, 0)",
            ("@p", pid), ("@t", type), ("@l", level));

    // ---------------------------------------------------------------- unlock by level

    [Fact]
    public async Task BelowLevel15_EverythingLocked_3003()
    {
        var (c, _, _) = await Player(14);
        using var _c = c;
        var info = await c.CallOkAsync(MsgIds.BaratieInfo);
        Assert.False(info.GetProperty("open").GetBoolean());
        Assert.Equal(15, info.I("openLevel"));
        Assert.All(info.A("dishes"), d => Assert.False(d.GetProperty("open").GetBoolean()));
        Assert.Equal(ErrorCodes.FeatureLocked, await c.CallErrAsync(MsgIds.BaratieFight, new { type = 1 }));
        Assert.Equal(ErrorCodes.FeatureLocked, await c.CallErrAsync(MsgIds.BaratieSweep, new { type = 1 }));
        Assert.Equal(ErrorCodes.FeatureLocked, await c.CallErrAsync(MsgIds.BaratieSweepFree));

        var tower = (await c.CallOkAsync(MsgIds.TowerInfo)).GetProperty("tower");
        Assert.False(tower.GetProperty("open").GetBoolean());
        Assert.Equal(15, tower.I("openLevel"));
        Assert.Equal(ErrorCodes.FeatureLocked, await c.CallErrAsync(MsgIds.TowerFight));
        Assert.Equal(ErrorCodes.FeatureLocked, await c.CallErrAsync(MsgIds.TowerRaid));
    }

    [Fact]
    public async Task Dishes_OpenByNeedPlayerLv_SortedBySort()
    {
        var (c, _, pid) = await Player(15);
        using var _c = c;
        var info = await c.CallOkAsync(MsgIds.BaratieInfo);
        Assert.True(info.GetProperty("open").GetBoolean());
        // Sort order: Sukiyaki, Smoothie, Lotus, Pasta, Snow Bunny, Black Tea.
        Assert.Equal([1, 2, 6, 3, 4, 5], info.A("dishes").Select(d => d.I("type")));
        Assert.Equal([15, 17, 20, 22, 25, 70], info.A("dishes").Select(d => d.I("needPlayerLv")));
        Assert.Equal([true, false, false, false, false, false], info.A("dishes").Select(d => d.GetProperty("open").GetBoolean()));
        Assert.Equal(ErrorCodes.FeatureLocked, await c.CallErrAsync(MsgIds.BaratieFight, new { type = 2 }));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.BaratieFight, new { type = 7 }));

        f.Sql("UPDATE players SET level = 17 WHERE id = @p", ("@p", pid));
        info = await c.CallOkAsync(MsgIds.BaratieInfo);
        Assert.True(Dish(info, 2).GetProperty("open").GetBoolean());
        Assert.False(Dish(info, 6).GetProperty("open").GetBoolean());
    }

    // ---------------------------------------------------------------- Baratie fight / attempts / buy

    [Fact]
    public async Task Fight_Win_RaisesLevel_GivesThatLevelsDrop_UsesFreeThenBuys()
    {
        var (c, login, _) = await Player(15, gem: 1000);
        using var _c = c;
        var info = await c.CallOkAsync(MsgIds.BaratieInfo);
        var d1 = Dish(info, 1);
        Assert.Equal(0, d1.I("level"));
        Assert.Equal(9, d1.I("maxLevel"));
        Assert.Equal(new[] { 2, 2, 1, 1 }, new[] { Attempts(d1).I("freeLeft"), Attempts(d1).I("freeMax"), Attempts(d1).I("buysLeft"), Attempts(d1).I("buyMax") });
        Assert.Equal(50, Attempts(d1).L("nextPrice"));
        Assert.Equal(100000, Reward(d1, Belly)); // level 0 shows level 1's dinner
        Assert.Equal(1, d1.L("nextFightValue"));

        long gold = login.Gold();
        var r = await c.CallOkAsync(MsgIds.BaratieFight, new { type = 1 });
        Assert.True(r.GetProperty("report").GetProperty("win").GetBoolean());
        Assert.Equal(0, r.GetProperty("report").I("stageId"));
        Assert.StartsWith("r_", r.GetProperty("report").GetProperty("battleId").GetString());
        Assert.Equal(1, r.GetProperty("dish").I("level"));
        Assert.Equal(100000, Reward(r, Belly));
        Assert.Equal(10, Reward(r, Crystal));
        Assert.Equal(100000, Count(r.GetProperty("report").GetProperty("rewards"), Belly));
        Assert.Equal(gold + 100000, r.Gold());
        Assert.Equal(10, Item(r, Crystal));
        Assert.Equal(0, r.L("gemSpent"));
        Assert.Equal(1, Attempts(r.GetProperty("dish")).I("freeLeft"));
        Assert.Equal(40000, r.GetProperty("dish").L("nextFightValue"));

        r = await c.CallOkAsync(MsgIds.BaratieFight, new { type = 1 });
        Assert.Equal(2, r.GetProperty("dish").I("level"));
        Assert.Equal(150000, Reward(r, Belly));
        Assert.Equal(20, Reward(r, Crystal));
        Assert.Equal(30, Item(r, Crystal));
        Assert.Equal(0, Attempts(r.GetProperty("dish")).I("freeLeft"));

        // Free attempts used: the next one is bought for u_Price[0] = 50 Gem.
        r = await c.CallOkAsync(MsgIds.BaratieFight, new { type = 1 });
        Assert.Equal(3, r.GetProperty("dish").I("level"));
        Assert.Equal(50, r.L("gemSpent"));
        Assert.Equal(950, r.Gem());
        Assert.Equal(0, Attempts(r.GetProperty("dish")).I("buysLeft"));
        Assert.Equal(0, Attempts(r.GetProperty("dish")).L("nextPrice"));

        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.BaratieFight, new { type = 1 }));
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.BaratieSweep, new { type = 1 }));
    }

    [Fact]
    public async Task Fight_Loss_UsesNoAttempt_KeepsLevel()
    {
        var (c, _, pid) = await Player(15, strong: false);
        using var _c = c;
        SetDish(pid, 1, 8); // level 9 recommends 760k power; the starter team loses
        var r = await c.CallOkAsync(MsgIds.BaratieFight, new { type = 1 });
        Assert.False(r.GetProperty("report").GetProperty("win").GetBoolean());
        Assert.Equal(8, r.GetProperty("dish").I("level"));
        Assert.Equal(2, Attempts(r.GetProperty("dish")).I("freeLeft"));
        Assert.Empty(r.A("rewards"));
        Assert.Empty(r.GetProperty("report").A("rewards"));
    }

    [Fact]
    public async Task Fight_AtLevel9_2003_NoFreeAndNoGem_2001()
    {
        var (c, _, pid) = await Player(15, gem: 49);
        using var _c = c;
        SetDish(pid, 1, 9);
        Assert.Equal(ErrorCodes.MaxLevelReached, await c.CallErrAsync(MsgIds.BaratieFight, new { type = 1 }));

        f.Sql("UPDATE player_baratie SET level = 3, day = @d, free_used = 2 WHERE player_id = @p",
            ("@d", Day(Vn(1, 10))), ("@p", pid));
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.BaratieFight, new { type = 1 }));
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.BaratieSweep, new { type = 1 }));
    }

    // ---------------------------------------------------------------- dinner (sweep)

    [Fact]
    public async Task Sweep_GivesCurrentLevelsDrop_FreeThenBought_ThenLimit()
    {
        var (c, login, pid) = await Player(17, gem: 1000);
        using var _c = c;
        Assert.Equal(ErrorCodes.StageLocked, await c.CallErrAsync(MsgIds.BaratieSweep, new { type = 1 }));
        SetDish(pid, 1, 5);
        SetDish(pid, 2, 9);

        long gold = login.Gold();
        var r = await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 1 });
        Assert.Equal(300000, Reward(r, Belly)); // Sukiyaki level 5
        Assert.Equal(50, Reward(r, Crystal));
        Assert.Equal(gold + 300000, r.Gold());
        Assert.Equal(5, r.GetProperty("dish").I("level"));
        Assert.Equal(300000, Reward(r.GetProperty("dish"), Belly));

        r = await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 2 });
        Assert.Equal(300000, Reward(r, HeroExp)); // Smoothie level 9: Hero EXP 8005 → OPCard 8001
        Assert.Equal(Item(login, HeroExp) + 300000, Item(r, HeroExp)); // stack total (new accounts start with some)

        await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 1 });
        r = await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 1 });
        Assert.Equal(50, r.L("gemSpent"));
        Assert.Equal(950, r.Gem());
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.BaratieSweep, new { type = 1 }));
    }

    [Fact]
    public async Task SweepFree_UsesEveryFreeAttempt_OfClearedOpenDishes()
    {
        var (c, login, pid) = await Player(17);
        using var _c = c;
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.BaratieSweepFree));
        SetDish(pid, 1, 2);
        SetDish(pid, 2, 1);
        SetDish(pid, 4, 9); // Snow Bunny opens at 25: skipped
        await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 1 }); // one free Sukiyaki already used

        long gold = (await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 2 })).Gold(); // Smoothie: 1 free left
        var r = await c.CallOkAsync(MsgIds.BaratieSweepFree);
        Assert.Equal(150000, Reward(r, Belly));     // Sukiyaki lv2 × 1 left
        Assert.Equal(20, Reward(r, Crystal));
        Assert.Equal(50000, Reward(r, HeroExp));    // Smoothie lv1 × 1 left
        Assert.Equal(gold + 150000, r.Gold());
        Assert.Equal(0, Reward(r, 1012));
        Assert.All(r.A("dishes").Where(d => d.I("level") > 0 && d.GetProperty("open").GetBoolean()),
            d => Assert.Equal(0, Attempts(d).I("freeLeft")));
        Assert.Equal(1, Attempts(Dish(r, 1)).I("buysLeft")); // bought attempts untouched
        Assert.Equal(2, Attempts(Dish(r, 4)).I("freeLeft"));
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.BaratieSweepFree));
    }

    [Fact]
    public async Task Attempts_ResetAtVietnamMidnight()
    {
        var (c, _, pid) = await Player(15, gem: 1000);
        using var _c = c;
        SetDish(pid, 1, 1);
        await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 1 });
        await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 1 });
        var r = await c.CallOkAsync(MsgIds.BaratieSweep, new { type = 1 });
        Assert.Equal(50, r.L("gemSpent"));

        f.Time.Now = Vn(1, 23, 59);
        var info = await c.CallOkAsync(MsgIds.BaratieInfo);
        Assert.Equal(0, Attempts(Dish(info, 1)).I("freeLeft"));
        Assert.Equal(Vn(2, 0).ToUnixTimeSeconds(), info.L("resetAt"));

        f.Time.Now = Vn(2, 0);
        info = await c.CallOkAsync(MsgIds.BaratieInfo);
        Assert.Equal(2, Attempts(Dish(info, 1)).I("freeLeft"));
        Assert.Equal(1, Attempts(Dish(info, 1)).I("buysLeft"));
        Assert.Equal(1, Dish(info, 1).I("level")); // levels stay
    }

    // ---------------------------------------------------------------- Impel Down

    [Fact]
    public async Task Tower_ClearFloor_FirstClearPlusDrop_ThenRaids()
    {
        var (c, login, _) = await Player(15, gem: 1000);
        using var _c = c;
        var t = (await c.CallOkAsync(MsgIds.TowerInfo)).GetProperty("tower");
        Assert.True(t.GetProperty("open").GetBoolean());
        Assert.Equal(0, t.I("floor"));
        Assert.Equal(300, t.I("maxFloor"));
        Assert.Equal(1, t.GetProperty("next").I("floor"));
        Assert.Equal(11000, t.GetProperty("next").L("fightValueRecommend"));
        Assert.Equal(10, Count(t.GetProperty("next").GetProperty("firstRewards"), Crystal));
        Assert.Empty(t.A("raidRewards"));
        Assert.Equal(ErrorCodes.StageLocked, await c.CallErrAsync(MsgIds.TowerRaid));

        long gold = login.Gold();
        var r = await c.CallOkAsync(MsgIds.TowerFight);
        Assert.True(r.GetProperty("report").GetProperty("win").GetBoolean());
        Assert.StartsWith("t_", r.GetProperty("report").GetProperty("battleId").GetString());
        Assert.Equal(1, r.GetProperty("tower").I("floor"));
        Assert.Equal(10, Reward(r, Crystal));
        Assert.Equal(5000, Reward(r, Belly));
        Assert.Equal(2000, Reward(r, HeroExp));
        Assert.Equal(gold + 5000, r.Gold());
        Assert.Equal(2, r.GetProperty("tower").GetProperty("next").I("floor"));

        // Raid = ResDrop of the highest cleared floor (floor 1: 5000 Belly + 2000 Hero EXP), 2 free, then 3 bought.
        var raids = r.GetProperty("tower").GetProperty("raids");
        Assert.Equal(new[] { 2, 3 }, new[] { raids.I("freeLeft"), raids.I("buysLeft") });
        long gem = 1000;
        foreach (var price in new long[] { 0, 0, 20, 30, 30 })
        {
            r = await c.CallOkAsync(MsgIds.TowerRaid);
            Assert.Equal(5000, Reward(r, Belly));
            Assert.Equal(2000, Reward(r, HeroExp));
            Assert.Equal(price, r.L("gemSpent"));
            gem -= price;
            Assert.Equal(gem, r.Gem());
        }
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.TowerRaid));

        f.Time.Now = Vn(2, 0);
        Assert.Equal(2, (await c.CallOkAsync(MsgIds.TowerInfo)).GetProperty("tower").GetProperty("raids").I("freeLeft"));
    }

    [Fact]
    public async Task Tower_SecondFloor_FirstDrop_AndMaxFloor2003()
    {
        var (c, _, pid) = await Player(15);
        using var _c = c;
        await c.CallOkAsync(MsgIds.TowerFight);
        var r = await c.CallOkAsync(MsgIds.TowerFight);
        Assert.Equal(2, r.GetProperty("tower").I("floor"));
        Assert.Equal(5, Reward(r, Crystal));
        Assert.Equal(2500, Reward(r, Belly));
        Assert.Equal(2500, Count(r.GetProperty("tower").GetProperty("raidRewards"), Belly)); // raid now = floor 2's ResDrop

        f.Sql("UPDATE player_tower SET floor = 300 WHERE player_id = @p", ("@p", pid));
        var t = (await c.CallOkAsync(MsgIds.TowerInfo)).GetProperty("tower");
        Assert.False(t.TryGetProperty("next", out _));
        Assert.Equal(77000, Count(t.GetProperty("raidRewards"), Belly));
        Assert.Equal(ErrorCodes.MaxLevelReached, await c.CallErrAsync(MsgIds.TowerFight));
    }

    [Fact]
    public async Task Tower_Loss_KeepsFloor_NoReward()
    {
        var (c, _, pid) = await Player(15, strong: false);
        using var _c = c;
        f.Sql("INSERT INTO player_tower (player_id, floor, day, free_used, bought) VALUES (@p, 250, -1, 0, 0)", ("@p", pid));
        var r = await c.CallOkAsync(MsgIds.TowerFight);
        Assert.False(r.GetProperty("report").GetProperty("win").GetBoolean());
        Assert.Equal(250, r.GetProperty("tower").I("floor"));
        Assert.Empty(r.A("rewards"));
    }

    [Fact]
    public async Task TowerRank_KeepsLowestPowerAndFastest()
    {
        using var fresh = new GameServerFactory();
        fresh.Time.Now = Vn(1, 10);
        Assert.Equal(ErrorCodes.InvalidParams, await CallErr(fresh, MsgIds.TowerRank, new { floor = 0 }));
        Assert.Equal(ErrorCodes.InvalidParams, await CallErr(fresh, MsgIds.TowerRank, new { floor = 301 }));

        var (a, la) = await fresh.LoginAsync();
        using var _a = a;
        fresh.Sql("UPDATE players SET level = 15 WHERE id = @p", ("@p", Pid(la)));
        fresh.Sql("UPDATE player_heroes SET level = 100, star = 6, break_lv = 3 WHERE player_id = @p", ("@p", Pid(la)));
        var ra = await a.CallOkAsync(MsgIds.TowerFight);
        Assert.True(ra.GetProperty("report").GetProperty("win").GetBoolean());

        var rank = await a.CallOkAsync(MsgIds.TowerRank, new { floor = 1 });
        Assert.Equal(1, rank.I("floor"));
        long powerA = rank.GetProperty("lowestPower").L("power");
        Assert.Equal(Pid(la), rank.GetProperty("lowestPower").L("playerId"));
        Assert.Equal(Pid(la), rank.GetProperty("fastest").L("playerId"));
        Assert.Equal(ra.GetProperty("report").I("rounds"), rank.GetProperty("fastest").I("rounds"));
        Assert.Equal(ra.GetProperty("report").A("initialUnits").Where(u => u.I("team") == 1).Sum(u => u.L("power")), powerA);
        Assert.False((await a.CallOkAsync(MsgIds.TowerRank, new { floor = 2 })).TryGetProperty("lowestPower", out _));

        // A weaker (but still winning) team takes "lowest power"; equal rounds keep the earlier "fastest" holder.
        var (b, lb) = await fresh.LoginAsync();
        using var _b = b;
        fresh.Sql("UPDATE players SET level = 15 WHERE id = @p", ("@p", Pid(lb)));
        fresh.Sql("UPDATE player_heroes SET level = 90, star = 6, break_lv = 3 WHERE player_id = @p", ("@p", Pid(lb)));
        var rb = await b.CallOkAsync(MsgIds.TowerFight);
        Assert.True(rb.GetProperty("report").GetProperty("win").GetBoolean());
        rank = await b.CallOkAsync(MsgIds.TowerRank, new { floor = 1 });
        Assert.Equal(Pid(lb), rank.GetProperty("lowestPower").L("playerId"));
        Assert.True(rank.GetProperty("lowestPower").L("power") < powerA);
        int roundsA = ra.GetProperty("report").I("rounds"), roundsB = rb.GetProperty("report").I("rounds");
        Assert.Equal(roundsB < roundsA ? Pid(lb) : Pid(la), rank.GetProperty("fastest").L("playerId"));
    }

    private static async Task<int> CallErr(GameServerFactory host, int msgId, object payload)
    {
        var (c, _) = await host.LoginAsync();
        using var _c = c;
        return await c.CallErrAsync(msgId, payload);
    }

    private static long Day(DateTimeOffset t) => GameProto.Core.Rules.LiveOpsRules.Day(TestConfig.Real.Progression, t.ToUnixTimeSeconds());
}

/// <summary>Schema version 9: Adventure tables, added idempotently to a version 8 database.</summary>
public class AdventureMigrationTests
{
    [Fact]
    public void Version8Database_GetsAdventureTables_Idempotent()
    {
        var cfg = TestConfig.Real;
        var path = Path.Combine(Path.GetTempPath(), $"gp_migrate9_{Guid.NewGuid():N}.db");
        try
        {
            var db = new SqliteDatabase(path);
            db.Migrate(cfg);
            using (var conn = db.Open())
            {
                Exec(conn, "INSERT INTO players (device_id, name, updated_at, gold) VALUES ('old', 'Old', 'x', 123)");
                Exec(conn, "DROP TABLE player_baratie; DROP TABLE player_tower; DROP TABLE tower_records;");
                Exec(conn, "PRAGMA user_version = 8");
            }

            db.Migrate(cfg);
            db.Migrate(cfg); // idempotent

            using var c2 = db.Open();
            Assert.Equal(10, Database.SchemaVersion);
            Assert.Equal(Database.SchemaVersion, Convert.ToInt32(Scalar(c2, "PRAGMA user_version")));
            foreach (var t in new[] { "player_baratie", "player_tower", "tower_records" })
                Assert.Equal(0, Convert.ToInt32(Scalar(c2, $"SELECT COUNT(*) FROM {t}")));
            Assert.Equal(123, Convert.ToInt64(Scalar(c2, "SELECT gold FROM players WHERE device_id = 'old'")));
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
