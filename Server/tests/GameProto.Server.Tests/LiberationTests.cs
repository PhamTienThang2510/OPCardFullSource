using System.Text.Json;
using GameProto.Core.Protocol;

namespace GameProto.Server.Tests;

/// <summary>CONTRACT §2.3 — 1105 HERO_LIBERATE (markdown/hero_liberation.md).</summary>
public class LiberationTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    [Fact]
    public async Task Liberate_NeedsMaxStar_PaysGoldAndShards_RaisesStats_StopsAtTheEnd()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long pid = login.GetProperty("player").L("id");
        var knight = login.A("heroes").Single(h => h.I("heroId") == 1001);
        long uid = knight.L("uid");
        Assert.Equal(0, knight.I("libStep"));

        Assert.Equal(ErrorCodes.HeroNotFound, await c.CallErrAsync(MsgIds.HeroLiberate, new { heroUid = 99_999_999 }));
        Assert.Equal(ErrorCodes.StarRequired, await c.CallErrAsync(MsgIds.HeroLiberate, new { heroUid = uid })); // 1 star

        f.Sql("UPDATE player_heroes SET star = 6 WHERE uid = @u", ("@u", uid));
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.HeroLiberate, new { heroUid = uid })); // no crystal/material
        f.Sql("INSERT INTO player_items (player_id, item_id, count) VALUES (@p, 1001, 10000)", ("@p", pid)); // Ascension Crystal
        f.Sql("INSERT INTO player_items (player_id, item_id, count) VALUES (@p, 1032, 1000)", ("@p", pid)); // liberation material

        var before = (await c.CallOkAsync(MsgIds.HeroList)).A("heroes").Single(h => h.L("uid") == uid);
        var r = await c.CallOkAsync(MsgIds.HeroLiberate, new { heroUid = uid });
        var hero = r.GetProperty("hero");
        Assert.Equal(1, hero.I("libStep"));
        Assert.Equal(10000, r.L("gold"));                                              // liberation no longer touches player.Gold
        Assert.Equal([(1001, 2500L), (1032, 990L)], r.A("items").Select(x => (x.I("itemId"), x.L("count")))); // 13/1: [[1001,7500],[1032,10]]
        // 13/1 at level 1: growth does not count yet, so only u_Attribute [[2,50]] → +50 HP.
        Assert.Equal(before.GetProperty("stats").L("hp") + 50, hero.GetProperty("stats").L("hp"));
        Assert.Equal(before.GetProperty("stats").L("atk"), hero.GetProperty("stats").L("atk"));
        Assert.True(hero.L("power") > before.L("power"));

        // Second step costs 7 500 crystal again: only 2 500 left → nothing changes.
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.HeroLiberate, new { heroUid = uid }));

        f.Sql("UPDATE player_heroes SET lib_step = 8 WHERE uid = @u", ("@u", uid));
        Assert.Equal(ErrorCodes.MaxLevelReached, await c.CallErrAsync(MsgIds.HeroLiberate, new { heroUid = uid }));
        var full = (await c.CallOkAsync(MsgIds.HeroList)).A("heroes").Single(h => h.L("uid") == uid);
        Assert.Equal(8, full.I("libStep"));
        Assert.Equal(before.GetProperty("stats").L("hp") + 200, full.GetProperty("stats").L("hp")); // level 1: flat only
        Assert.Equal(before.GetProperty("stats").L("atk") + 80, full.GetProperty("stats").L("atk"));
    }
}
