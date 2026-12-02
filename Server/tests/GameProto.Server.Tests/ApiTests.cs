using System.Net;
using System.Text.Json;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using GameProto.Server.Game;
using Microsoft.Extensions.DependencyInjection;

namespace GameProto.Server.Tests;

internal static class J
{
    public static long L(this JsonElement e, string name) => e.GetProperty(name).GetInt64();
    public static int I(this JsonElement e, string name) => e.GetProperty(name).GetInt32();
    public static string S(this JsonElement e, string name) => e.GetProperty(name).GetString()!;
    public static List<JsonElement> A(this JsonElement e, string name) => e.GetProperty(name).EnumerateArray().ToList();
    public static T As<T>(this JsonElement e) => e.Deserialize<T>(GameService.Json)!;
}

public class ProtocolTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    [Theory]
    [InlineData(MsgIds.HeroList)]
    [InlineData(MsgIds.HeroLevelUp)]
    [InlineData(MsgIds.HeroStarUp)]
    [InlineData(MsgIds.FormationSet)]
    [InlineData(MsgIds.GachaPull)]
    [InlineData(MsgIds.BattleStart)]
    public async Task EveryRequestBeforeLogin_IsInvalidSession(int msgId)
    {
        using var c = await f.ConnectAsync();
        Assert.Equal(ErrorCodes.InvalidSession, await c.CallErrAsync(msgId));
    }

    [Fact]
    public async Task ResponseEchoesMsgIdAndSeq()
    {
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var r = await c.SendRawAsync("""{"msgId":1101,"seq":77,"code":0,"payload":{}}""");
        Assert.Equal(1101, r.MsgId);
        Assert.Equal(77, r.Seq);
        Assert.Equal(0, r.Code);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[1,2,3]")]
    [InlineData("""{"seq":1}""")]
    [InlineData("""{"msgId":"1001","seq":1}""")]
    public async Task BadEnvelope_IsInvalidParams(string raw)
    {
        using var c = await f.ConnectAsync();
        var r = await c.SendRawAsync(raw);
        Assert.Equal(ErrorCodes.InvalidParams, r.Code);
        // The connection survives a bad frame.
        Assert.Equal(0, (await c.CallAsync(MsgIds.Login, new { deviceId = "survivor" })).Code);
    }

    [Fact]
    public async Task UnknownMsgId_IsInvalidParams()
    {
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(9999));
    }

    [Fact]
    public async Task NonObjectPayload_IsInvalidParams()
    {
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var r = await c.SendRawAsync("""{"msgId":1102,"seq":1,"payload":[1]}""");
        Assert.Equal(ErrorCodes.InvalidParams, r.Code);
    }

    [Fact]
    public async Task WrongFieldType_IsInvalidParams()
    {
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = "abc", times = 1 }));
    }

    [Fact]
    public async Task Http_HealthIndexAndPlainWsRequest()
    {
        var http = f.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await http.GetAsync("/health")).StatusCode);
        var index = await http.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        // Either the WebGL build (when present in wwwroot) or the server placeholder page.
        Assert.Contains("<html", await index.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(HttpStatusCode.BadRequest, (await http.GetAsync("/ws")).StatusCode);
    }
}

public class StaticHostingTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    [Fact]
    public async Task Root_ServesWwwrootIndex_WhenPresent_ElsePlaceholder()
    {
        var wwwroot = Path.Combine(GameProto.Server.Infrastructure.ConfigLoader.FindConfigDirectory(AppContext.BaseDirectory)!,
            "..", "Server", "src", "GameProto.Server", "wwwroot");
        var indexPath = Path.Combine(wwwroot, "index.html");
        var body = await f.CreateClient().GetStringAsync("/");
        if (File.Exists(indexPath)) Assert.Equal(File.ReadAllText(indexPath), body);
        else Assert.Contains("No WebGL build", body);
    }

    [Fact]
    public async Task GzipBuildFiles_GetContentEncodingAndInnerType()
    {
        var wwwroot = Path.Combine(GameProto.Server.Infrastructure.ConfigLoader.FindConfigDirectory(AppContext.BaseDirectory)!,
            "..", "Server", "src", "GameProto.Server", "wwwroot");
        var wasm = Directory.Exists(Path.Combine(wwwroot, "Build"))
            ? Directory.GetFiles(Path.Combine(wwwroot, "Build"), "*.wasm.gz").FirstOrDefault() : null;
        if (wasm == null) return; // no WebGL build in this checkout
        var resp = await f.CreateClient().GetAsync("/Build/" + Path.GetFileName(wasm));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        Assert.Equal("gzip", Assert.Single(resp.Content.Headers.ContentEncoding));
        Assert.Equal("application/wasm", resp.Content.Headers.ContentType!.MediaType);
    }
}

public class LoginTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    [Fact]
    public async Task NewDevice_GetsStarterAccount()
    {
        var (c, r) = await f.LoginAsync();
        using var _c = c;

        Assert.Matches("^[0-9a-f]{32}$", r.S("token"));
        var p = r.GetProperty("player");
        Assert.Equal("Player", p.S("name"));
        Assert.Equal(1, p.I("level"));
        Assert.Equal(10000, p.L("gold"));
        Assert.Equal(1000, p.L("gem"));
        Assert.Equal(0, p.I("vip"));

        var heroes = r.A("heroes");
        Assert.Equal([1001, 1002, 1003], heroes.Select(h => h.I("heroId")));
        Assert.All(heroes, h => { Assert.Equal(1, h.I("level")); Assert.Equal(1, h.I("star")); Assert.True(h.L("power") > 0); });

        var formation = r.A("formation");
        Assert.Equal([1, 2, 3], formation.Select(s => s.I("slot")));
        Assert.Equal(heroes.Select(h => h.L("uid")), formation.Select(s => s.L("heroUid")));
        Assert.Equal([(1004, 10L), (1005, 2L), (8001, 5000L)], r.A("items").Select(x => (x.I("itemId"), x.L("count")))); // newAccount.items
        Assert.Empty(r.A("stages"));
    }

    [Fact]
    public async Task SameDevice_ReturnsSameAccount_WithFreshToken()
    {
        var (c1, r1) = await f.LoginAsync("same-device");
        var (c2, r2) = await f.LoginAsync("same-device");
        using var _1 = c1; using var _2 = c2;
        Assert.Equal(r1.GetProperty("player").L("id"), r2.GetProperty("player").L("id"));
        Assert.NotEqual(r1.S("token"), r2.S("token"));
    }

    [Fact]
    public async Task TokenLogin_Works_AndOldTokenIsRevoked()
    {
        var (c1, r1) = await f.LoginAsync("token-device");
        using var _1 = c1;
        using var c2 = await f.ConnectAsync();
        var r2 = await c2.CallOkAsync(MsgIds.Login, new { token = r1.S("token") });
        Assert.Equal(r1.GetProperty("player").L("id"), r2.GetProperty("player").L("id"));

        using var c3 = await f.ConnectAsync();
        Assert.Equal(ErrorCodes.InvalidSession, await c3.CallErrAsync(MsgIds.Login, new { token = r1.S("token") }));
        Assert.Equal(ErrorCodes.InvalidSession, await c3.CallErrAsync(MsgIds.Login, new { token = "nope" }));
    }

    [Fact]
    public async Task BadDeviceId_IsInvalidParams()
    {
        using var c = await f.ConnectAsync();
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.Login, new { deviceId = "" }));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.Login, new { deviceId = new string('x', 65) }));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.Login, new { }));
    }

    [Fact]
    public async Task Name_IsTrimmedAndCapped()
    {
        using var c = await f.ConnectAsync();
        var r = await c.CallOkAsync(MsgIds.Login, new { deviceId = "named-" + Guid.NewGuid(), name = "  " + new string('n', 40) + "  " });
        Assert.Equal(new string('n', 24), r.GetProperty("player").S("name"));
    }
}

public class PersistenceTests
{
    [Fact]
    public async Task State_SurvivesServerRestart()
    {
        var db = Path.Combine(Path.GetTempPath(), $"gameproto_restart_{Guid.NewGuid():N}.db");
        var schema = $"t_restart_{Guid.NewGuid():N}"; // used only in a PostgreSQL run
        try
        {
            long uid;
            using (var f1 = new GameServerFactory(db, schema))
            {
                var (c, r) = await f1.LoginAsync("restart-device");
                using var _c = c;
                uid = r.A("heroes")[0].L("uid");
                await c.CallOkAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 4 });
            }

            using var f2 = new GameServerFactory(db, schema);
            var (c2, r2) = await f2.LoginAsync("restart-device");
            using var _c2 = c2;
            var hero = r2.A("heroes").Single(h => h.L("uid") == uid);
            Assert.Equal(5, hero.I("level"));
            Assert.Equal(10000 - (53 + 60 + 74 + 96), r2.GetProperty("player").L("gold")); // levels 1..4 u_Consume (gold)
            Assert.Equal(5000 - (12 + 15 + 19 + 25), r2.A("items").Single(x => x.I("itemId") == 8001).L("count")); // levels 1..4 Exp (hero EXP material)
        }
        finally
        {
            GameServerFactory.DropPgSchema(schema);
        }
    }
}

public class HeroTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private GameConfig Cfg => f.Services.GetRequiredService<GameConfig>();

    [Fact]
    public async Task HeroList_StatsAndPowerMatchCalculator()
    {
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var heroes = (await c.CallOkAsync(MsgIds.HeroList)).A("heroes");
        Assert.Equal(3, heroes.Count);
        foreach (var h in heroes)
        {
            var info = h.As<HeroInfo>();
            var s = StatCalculator.Compute(Cfg, Cfg.Heroes[info.HeroId], info.Level, info.Star, info.BreakLv);
            Assert.Equal(s.Hp, info.Stats.Hp);
            Assert.Equal(s.Atk, info.Stats.Atk);
            Assert.Equal(s.Def, info.Stats.Def);
            Assert.Equal(s.Spd, info.Stats.Spd);
            Assert.Equal(s.CritRate, info.Stats.CritRate);
            Assert.Equal(s.CritDmg, info.Stats.CritDmg);
            Assert.Equal(StatCalculator.Power(Cfg, s), info.Power);
        }
    }

    [Fact]
    public async Task LevelUp_SpendsHeroExpMaterial_AndRecomputesPower()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var before = login.A("heroes")[1];
        var r = await c.CallOkAsync(MsgIds.HeroLevelUp, new { heroUid = before.L("uid"), times = 3 });

        var hero = r.GetProperty("hero");
        Assert.Equal(4, hero.I("level"));
        // markdown/hero_exp.md Level 1..3: Exp 12+15+19 of item 8001, u_Consume (gold) 53+60+74.
        Assert.Equal(10000 - (53 + 60 + 74), r.L("gold"));
        Assert.Equal([(1, 10000L - (53 + 60 + 74)), (8001, 5000L - (12 + 15 + 19))], r.A("items").Select(x => (x.I("itemId"), x.L("count"))));
        Assert.True(hero.L("power") > before.L("power"));
        Assert.Equal(2200 + 120 * 3, hero.GetProperty("stats").L("hp"));
    }

    [Fact]
    public async Task LevelUp_Errors()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long uid = login.A("heroes")[0].L("uid");

        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 0 }));
        Assert.Equal(ErrorCodes.HeroNotFound, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = 99_999_999, times = 1 }));

        // Not enough hero EXP material for the whole request: nothing changes.
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 50 }));
        var after = (await c.CallOkAsync(MsgIds.HeroList)).A("heroes").Single(h => h.L("uid") == uid);
        Assert.Equal(1, after.I("level"));

        f.Sql("UPDATE player_heroes SET level = 100 WHERE uid = @u", ("@u", uid));
        Assert.Equal(ErrorCodes.MaxLevelReached, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 1 }));
    }

    [Fact]
    public async Task LevelUp_ShortByEitherResourceAlone_ChargesNothing()
    {
        // Level 1 -> 2 costs 12 hero EXP material (item 8001) and 53 gold (markdown/hero_exp.md Level 1).
        var device = "levelup-atomic-" + Guid.NewGuid().ToString("N");
        var (c, login) = await f.LoginAsync(device);
        using var _c = c;
        long uid = login.A("heroes")[0].L("uid");
        long pid = login.GetProperty("player").L("id");

        f.Sql("UPDATE players SET gold = 52 WHERE id = @p", ("@p", pid)); // one short of 53
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 1 }));
        var (c2, relogin) = await f.LoginAsync(device);
        using var _c2 = c2;
        Assert.Equal(1, relogin.A("heroes").Single(h => h.L("uid") == uid).I("level"));
        Assert.Equal(52, relogin.GetProperty("player").L("gold"));
        Assert.Equal(5000, relogin.A("items").Single(x => x.I("itemId") == 8001).L("count"));

        f.Sql("UPDATE players SET gold = 10000 WHERE id = @p", ("@p", pid));
        f.Sql("UPDATE player_items SET count = 11 WHERE player_id = @p AND item_id = 8001", ("@p", pid)); // one short of 12
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 1 }));
        var (c3, relogin2) = await f.LoginAsync(device);
        using var _c3 = c3;
        Assert.Equal(1, relogin2.A("heroes").Single(h => h.L("uid") == uid).I("level"));
        Assert.Equal(10000, relogin2.GetProperty("player").L("gold"));
        Assert.Equal(11, relogin2.A("items").Single(x => x.I("itemId") == 8001).L("count"));
    }

    [Fact]
    public async Task LevelUp_CannotTouchAnotherPlayersHero()
    {
        var (other, otherLogin) = await f.LoginAsync();
        using var _o = other;
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        long foreignUid = otherLogin.A("heroes")[0].L("uid");
        Assert.Equal(ErrorCodes.HeroNotFound, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = foreignUid, times = 1 }));
    }

    [Fact]
    public async Task LevelUp_IsCappedAtMaxLevel()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long uid = login.A("heroes")[0].L("uid");
        long pid = login.GetProperty("player").L("id");
        f.Sql("UPDATE player_heroes SET level = 99, break_lv = 3 WHERE uid = @u", ("@u", uid)); // last break: cap = maxLevel
        f.Sql("UPDATE player_items SET count = 120000 WHERE player_id = @p AND item_id = 8001", ("@p", pid));
        f.Sql("UPDATE players SET gold = 200000 WHERE id = @p", ("@p", pid));
        var r = await c.CallOkAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 5 });
        Assert.Equal(100, r.GetProperty("hero").I("level"));
        // only the Level 99 row is charged: Exp 73263 (item 8001), u_Consume 117269 (gold)
        Assert.Equal(120000 - 73263, r.A("items").Single(x => x.I("itemId") == 8001).L("count"));
        Assert.Equal(200000 - 117269, r.L("gold"));
    }

    [Fact]
    public async Task StarUp_ConsumesShards()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var hero = login.A("heroes")[0];
        long uid = hero.L("uid");
        long pid = login.GetProperty("player").L("id");

        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.HeroStarUp, new { heroUid = uid }));

        f.Sql("INSERT INTO player_items (player_id, item_id, count) VALUES (@p, 2001, 15)", ("@p", pid));
        var r = await c.CallOkAsync(MsgIds.HeroStarUp, new { heroUid = uid });
        Assert.Equal(2, r.GetProperty("hero").I("star"));
        Assert.Equal(3520, r.GetProperty("hero").GetProperty("stats").L("hp")); // 3200 * 1.1
        var item = Assert.Single(r.A("items"));
        Assert.Equal(2001, item.I("itemId"));
        Assert.Equal(5, item.L("count"));

        Assert.Equal(ErrorCodes.HeroNotFound, await c.CallErrAsync(MsgIds.HeroStarUp, new { heroUid = 99_999_999 }));
        f.Sql("UPDATE player_heroes SET star = 6 WHERE uid = @u", ("@u", uid));
        Assert.Equal(ErrorCodes.MaxLevelReached, await c.CallErrAsync(MsgIds.HeroStarUp, new { heroUid = uid }));
    }
}

public class FormationTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    [Fact]
    public async Task Set_ReplacesFormation_AndPersists()
    {
        var (c, login) = await f.LoginAsync("formation-device");
        using var _c = c;
        var uids = login.A("heroes").Select(h => h.L("uid")).ToList();

        var r = await c.CallOkAsync(MsgIds.FormationSet, new { slots = new[] { new { slot = 5, heroUid = uids[0] }, new { slot = 2, heroUid = uids[2] } } });
        Assert.Equal([2, 5], r.A("formation").Select(s => s.I("slot")));

        var again = (await f.LoginAsync("formation-device")).login;
        Assert.Equal([uids[2], uids[0]], again.A("formation").Select(s => s.L("heroUid")));
    }

    [Fact]
    public async Task Set_Errors()
    {
        var (other, otherLogin) = await f.LoginAsync();
        using var _o = other;
        var device = "formation-err-" + Guid.NewGuid();
        var (c, login) = await f.LoginAsync(device);
        using var _c = c;
        var u = login.A("heroes").Select(h => h.L("uid")).ToList();

        object Slots(params (int slot, long uid)[] s) => new { slots = s.Select(x => new { slot = x.slot, heroUid = x.uid }) };

        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.FormationSet, Slots()));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.FormationSet, Slots((1, u[0]), (1, u[1]))));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.FormationSet, Slots((1, u[0]), (2, u[0]))));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.FormationSet, Slots((0, u[0]))));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.FormationSet, Slots((6, u[0]))));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.FormationSet,
            Slots((1, u[0]), (2, u[1]), (3, u[2]), (4, 1), (5, 2), (5, 3))));
        Assert.Equal(ErrorCodes.HeroNotFound, await c.CallErrAsync(MsgIds.FormationSet,
            Slots((1, otherLogin.A("heroes")[0].L("uid")))));

        // Rejected requests leave the formation as it was.
        var still = (await f.LoginAsync(device)).login.A("formation");
        Assert.Equal(u, still.Select(s => s.L("heroUid")));
    }
}

public class GachaTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private static long Pid(JsonElement login) => login.GetProperty("player").L("id");

    [Fact]
    public async Task SinglePull_Duplicate_GivesShards()
    {
        f.Random.IntFn = n => n == 10000 ? 9999 : 1; // 4★ roll, 2nd hero of each pool → 1003 (owned) / 1005
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var r = await c.CallOkAsync(MsgIds.GachaPull, new { bannerId = 1, count = 1 });

        var reward = Assert.Single(r.A("rewards"));
        Assert.Equal(1003, reward.I("heroId"));
        Assert.Equal(4, reward.I("rarity"));
        Assert.False(reward.GetProperty("isNew").GetBoolean());
        Assert.Equal(2003, reward.I("shardItemId"));
        Assert.Equal(10, reward.I("shardCount"));
        Assert.Equal(900, r.L("gem"));
        Assert.Equal(1, r.I("pity"));
        Assert.Empty(r.A("newHeroes"));
        var item = Assert.Single(r.A("items"));
        Assert.Equal(10, item.L("count"));
    }

    [Fact]
    public async Task TenPull_CostsDiscountedPrice_AndStacksShards()
    {
        f.Random.IntFn = n => n == 10000 ? 9999 : 1; // 4★ roll, 2nd hero of each pool → 1003 (owned) / 1005
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var r = await c.CallOkAsync(MsgIds.GachaPull, new { bannerId = 1, count = 10 });
        Assert.Equal(10, r.A("rewards").Count);
        Assert.Equal(100, r.L("gem"));
        Assert.Equal(10, r.I("pity"));
        Assert.Equal(100, Assert.Single(r.A("items")).L("count"));

        await c.CallOkAsync(MsgIds.GachaPull, new { bannerId = 1, count = 1 }); // gem 0
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.GachaPull, new { bannerId = 1, count = 1 }));
    }

    [Fact]
    public async Task BadRequests_AreInvalidParams()
    {
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.GachaPull, new { bannerId = 2, count = 1 }));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.GachaPull, new { bannerId = 1, count = 5 }));
    }

    [Fact]
    public async Task Pity_GuaranteesTopRarity_OnFiftiethPull_AndPersists()
    {
        f.Random.IntFn = n => n == 10000 ? 9999 : 1; // 4★ roll, 2nd hero of each pool → 1003 (owned) / 1005
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        f.Sql("INSERT INTO gacha_pity (player_id, banner_id, pull_count) VALUES (@p, 1, 48)", ("@p", Pid(login)));

        var r49 = await c.CallOkAsync(MsgIds.GachaPull, new { bannerId = 1, count = 1 });
        Assert.Equal(4, r49.A("rewards")[0].I("rarity"));
        Assert.Equal(49, r49.I("pity"));

        var r50 = await c.CallOkAsync(MsgIds.GachaPull, new { bannerId = 1, count = 1 });
        Assert.Equal(5, r50.A("rewards")[0].I("rarity"));
        Assert.Equal(1005, r50.A("rewards")[0].I("heroId"));
        Assert.Equal(0, r50.I("pity"));
    }

    [Fact]
    public async Task UnownedHero_IsCreated_ThenLaterCopiesBecomeShards()
    {
        f.Random.IntFn = _ => 0; // 5★ → 1002
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long pid = Pid(login);
        f.Sql("DELETE FROM player_formations WHERE player_id = @p", ("@p", pid));
        f.Sql("DELETE FROM player_heroes WHERE player_id = @p AND hero_id = 1002", ("@p", pid));

        var r = await c.CallOkAsync(MsgIds.GachaPull, new { bannerId = 1, count = 10 });
        var rewards = r.A("rewards");
        Assert.True(rewards[0].GetProperty("isNew").GetBoolean());
        Assert.True(rewards[0].L("heroUid") > 0);
        Assert.All(rewards.Skip(1), x => Assert.False(x.GetProperty("isNew").GetBoolean()));
        Assert.Equal(1002, Assert.Single(r.A("newHeroes")).I("heroId"));
        Assert.Equal(90, Assert.Single(r.A("items")).L("count"));

        var heroes = (await c.CallOkAsync(MsgIds.HeroList)).A("heroes");
        Assert.Single(heroes, h => h.I("heroId") == 1002);
    }
}

public class BattleTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private static long Pid(JsonElement login) => login.GetProperty("player").L("id");

    private static string VectorDigest(string name)
    {
        var path = Path.Combine(GameProto.Server.Infrastructure.ConfigLoader.FindConfigDirectory(AppContext.BaseDirectory)!, "..", "Server", "tests", "vectors", "battle_vectors.json");
        var vectors = JsonDocument.Parse(File.ReadAllText(path)).RootElement.EnumerateArray();
        return vectors.Single(v => v.S("name") == name).GetProperty("expected").S("digest");
    }

    [Fact]
    public async Task StarterTeam_ClearsStage1_AsInTheGoldenVector()
    {
        f.Random.Seed = 1;
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var r = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 1 });

        var report = r.GetProperty("report");
        Assert.True(report.GetProperty("win").GetBoolean());
        Assert.Equal(200, r.L("expGained"));
        // Same simulation as the golden vector, end to end through the wire format.
        Assert.Equal(VectorDigest("starter_team_stage1"), BattleDigest.Sha256(report.As<BattleReport>()));
    }

    [Fact]
    public async Task Loss_GivesNoRewardsNoExp_RecordsNoStage()
    {
        f.Random.Seed = 1;
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var mystic = login.A("heroes").Single(h => h.I("heroId") == 1003).L("uid");
        await c.CallOkAsync(MsgIds.FormationSet, new { slots = new[] { new { slot = 1, heroUid = mystic } } });

        var r = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 1 });
        var report = r.GetProperty("report");
        Assert.False(report.GetProperty("win").GetBoolean());
        Assert.Equal(0, report.I("stars"));
        Assert.Empty(report.A("rewards"));
        Assert.Equal(0, r.L("expGained"));
        Assert.Equal(0, r.GetProperty("player").L("exp"));
        Assert.Empty(r.A("stages"));
    }

    [Fact]
    public async Task Win_GrantsFirstRewards_OnlyOnceForFirst_AndUnlocksNextStage()
    {
        f.Random.Seed = 424242;
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        f.Sql("UPDATE player_heroes SET level = 20 WHERE player_id = @p", ("@p", Pid(login)));

        Assert.Equal(ErrorCodes.StageLocked, await c.CallErrAsync(MsgIds.BattleStart, new { stageId = 2 }));

        var first = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 1 });
        var report = first.GetProperty("report");
        Assert.True(report.GetProperty("win").GetBoolean());
        Assert.Equal(3, report.I("stars"));
        Assert.Equal(VectorDigest("lv20_stage1"), BattleDigest.Sha256(report.As<BattleReport>()));
        Assert.Equal([(1, 200000L), (1001, 1L), (8001, 500L)], report.A("rewards").Select(x => (x.I("itemId"), x.L("count"))));
        var p = first.GetProperty("player");
        Assert.Equal(210000, p.L("gold"));
        Assert.Equal(1000, p.L("gem"));
        var stage = Assert.Single(first.A("stages"));
        Assert.Equal((1, 3), (stage.I("stageId"), stage.I("stars")));

        // stages.json has no repeat-clear (dropRewards) data yet for the 395-stage campaign (gói 3): a replay grants nothing.
        var second = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 1 });
        Assert.Empty(second.GetProperty("report").A("rewards"));
        Assert.Equal(1000, second.GetProperty("player").L("gem"));

        // Stage 2 is now open.
        Assert.Equal(0, (await c.CallAsync(MsgIds.BattleStart, new { stageId = 2 })).Code);
    }

    [Fact]
    public async Task BattleStart_RejectsStageBelowOpenLevel_UntilPlayerLevelsUp()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var pid = Pid(login);
        f.Sql("INSERT INTO player_stages (player_id, stage_id, stars, cleared_at) VALUES (@p, 205, 3, 0)", ("@p", pid));

        // stage 206 requires player level 65; a fresh account starts at level 1.
        Assert.Equal(ErrorCodes.StageLocked, await c.CallErrAsync(MsgIds.BattleStart, new { stageId = 206 }));

        f.Sql("UPDATE players SET level = 65 WHERE id = @p", ("@p", pid));
        var r = await c.CallAsync(MsgIds.BattleStart, new { stageId = 206 });
        Assert.NotEqual(ErrorCodes.StageLocked, r.Code);
    }

    [Fact(Skip = "Gói 3: 395 ải cốt truyện regenerated chưa có ải nào phát mảnh tướng trong firstRewards (chưa xác nhận, hỏi GD/PM trước khi sinh dữ liệu này)")]
    public async Task Stage102FirstClear_GrantsHeroShards()
    {
        f.Random.Seed = 5;
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long pid = Pid(login);
        f.Sql("UPDATE player_heroes SET level = 60 WHERE player_id = @p", ("@p", pid));
        f.Sql("INSERT INTO player_stages (player_id, stage_id, stars) VALUES (@p, 101, 3)", ("@p", pid));

        var r = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 102 });
        Assert.True(r.GetProperty("report").GetProperty("win").GetBoolean());
        var shard = Assert.Single(r.A("items"), x => x.I("itemId") != 8001);
        Assert.Equal((2002, 10L), (shard.I("itemId"), shard.L("count")));
    }

    [Fact]
    public async Task Errors_UnknownStage_EmptyFormation()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long pid = Pid(login);

        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.BattleStart, new { stageId = 999 }));

        f.Sql("DELETE FROM player_formations WHERE player_id = @p", ("@p", pid));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.BattleStart, new { stageId = 1 }));
    }

    [Fact]
    public async Task Report_WireShape_FollowsContract()
    {
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var report = (await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 1 })).GetProperty("report");

        Assert.StartsWith("b_", report.S("battleId"));
        Assert.Equal(1, report.I("stageId"));
        Assert.True(report.GetProperty("seed").ValueKind == JsonValueKind.Number);
        var units = report.A("initialUnits");
        Assert.Equal([1, 2, 3, 101, 102, 103], units.Select(u => u.I("uid")));
        Assert.All(units, u => Assert.True(u.L("maxHp") > 0 && u.L("power") > 0));

        var cast = report.A("events").First(e => e.S("type") == "CAST_SKILL");
        Assert.True(cast.TryGetProperty("skillId", out _));
        Assert.False(cast.TryGetProperty("buffId", out _)); // unused fields are omitted
        var target = cast.A("targets")[0];
        foreach (var field in new[] { "targetUid", "damage", "heal", "isCrit", "isDodge", "hpAfter", "rageAfter", "appliedBuffs" })
            Assert.True(target.TryGetProperty(field, out _), $"target is missing {field}");
    }
}
