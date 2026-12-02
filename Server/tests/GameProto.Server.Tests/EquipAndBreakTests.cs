using System.Text.Json;
using GameProto.Core.Protocol;

namespace GameProto.Server.Tests;

/// <summary>CONTRACT §2.3: HERO_BREAK, EQUIP_LIST / PUT_ON / TAKE_OFF, level caps, equipment drops.</summary>
public class EquipAndBreakTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private static long Pid(JsonElement login) => login.GetProperty("player").L("id");
    private static JsonElement Hero(JsonElement login, int heroId) => login.A("heroes").Single(h => h.I("heroId") == heroId);

    [Fact]
    public async Task NewAccount_GetsStarterWeaponInTheBag()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var eq = Assert.Single(login.A("equips"));
        Assert.Equal(3001, eq.I("equipId"));
        Assert.Equal(0, eq.L("heroUid"));
        Assert.Single((await c.CallOkAsync(MsgIds.EquipList)).A("equips"));
    }

    [Fact]
    public async Task PutOn_RaisesStats_TakeOff_RestoresThem()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var striker = Hero(login, 1002);
        long equipUid = login.A("equips")[0].L("uid");

        var on = await c.CallOkAsync(MsgIds.EquipPutOn, new { equipUid, heroUid = striker.L("uid") });
        var hero = Assert.Single(on.A("heroes"));
        Assert.Equal(striker.GetProperty("stats").I("atk") + 60, hero.GetProperty("stats").I("atk"));
        Assert.True(hero.L("power") > striker.L("power"));
        Assert.Equal(striker.L("uid"), Assert.Single(on.A("equips")).L("heroUid"));

        // HERO_LIST reflects the stored power and stats.
        var listed = (await c.CallOkAsync(MsgIds.HeroList)).A("heroes").Single(h => h.L("uid") == striker.L("uid"));
        Assert.Equal(hero.L("power"), listed.L("power"));

        var off = await c.CallOkAsync(MsgIds.EquipTakeOff, new { equipUid });
        Assert.Equal(0, Assert.Single(off.A("equips")).L("heroUid"));
        Assert.Equal(striker.L("power"), Assert.Single(off.A("heroes")).L("power"));
    }

    [Fact]
    public async Task SameSlot_ReplacesWornItem_AndMovingBetweenHeroesUpdatesBoth()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long pid = Pid(login);
        long knight = Hero(login, 1001).L("uid"), striker = Hero(login, 1002).L("uid");
        long cutlass = login.A("equips")[0].L("uid");
        f.Sql("INSERT INTO player_equips (player_id, equip_id, level) VALUES (@p, 3002, 1)", ("@p", pid));
        long saber = (await c.CallOkAsync(MsgIds.EquipList)).A("equips").Single(e => e.I("equipId") == 3002).L("uid");

        await c.CallOkAsync(MsgIds.EquipPutOn, new { equipUid = cutlass, heroUid = striker });
        var swap = await c.CallOkAsync(MsgIds.EquipPutOn, new { equipUid = saber, heroUid = striker });
        Assert.Equal(0, swap.A("equips").Single(e => e.L("uid") == cutlass).L("heroUid"));   // old weapon back to the bag
        Assert.Equal(striker, swap.A("equips").Single(e => e.L("uid") == saber).L("heroUid"));

        var move = await c.CallOkAsync(MsgIds.EquipPutOn, new { equipUid = saber, heroUid = knight });
        Assert.Equal(new[] { knight, striker }.Order(), move.A("heroes").Select(h => h.L("uid")).Order());
        var equips = (await c.CallOkAsync(MsgIds.EquipList)).A("equips");
        Assert.Equal(knight, equips.Single(e => e.L("uid") == saber).L("heroUid"));
        Assert.Equal(0, equips.Single(e => e.L("uid") == cutlass).L("heroUid"));
    }

    [Fact]
    public async Task Equip_Errors()
    {
        var (other, otherLogin) = await f.LoginAsync();
        using var _o = other;
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long hero = Hero(login, 1001).L("uid");
        long foreignEquip = otherLogin.A("equips")[0].L("uid");

        Assert.Equal(ErrorCodes.EquipNotFound, await c.CallErrAsync(MsgIds.EquipPutOn, new { equipUid = 99_999_999, heroUid = hero }));
        Assert.Equal(ErrorCodes.EquipNotFound, await c.CallErrAsync(MsgIds.EquipPutOn, new { equipUid = foreignEquip, heroUid = hero }));
        Assert.Equal(ErrorCodes.HeroNotFound, await c.CallErrAsync(MsgIds.EquipPutOn, new { equipUid = login.A("equips")[0].L("uid"), heroUid = 99_999_999 }));
        Assert.Equal(ErrorCodes.EquipNotFound, await c.CallErrAsync(MsgIds.EquipTakeOff, new { equipUid = foreignEquip }));
    }

    [Fact]
    public async Task Battle_UsesWornEquipment()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var striker = Hero(login, 1002); // formation slot 2
        await c.CallOkAsync(MsgIds.EquipPutOn, new { equipUid = login.A("equips")[0].L("uid"), heroUid = striker.L("uid") });
        var report = (await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 1 })).GetProperty("report");
        Assert.Equal(striker.GetProperty("stats").I("atk") + 60, report.A("initialUnits").Single(u => u.I("uid") == 2).I("atk"));
    }

    [Fact(Skip = "Gói 3: 395 ải cốt truyện regenerated chưa có equipDrops (Package D/Q5 chưa chốt, hỏi PM trước khi sinh dữ liệu này)")]
    public async Task Win_RollsEquipmentDrops()
    {
        var (c, _) = await f.LoginAsync();
        using var _c = c;
        f.Random.IntFn = _ => 0; // every drop roll succeeds
        try
        {
            var r = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 101 });
            Assert.True(r.GetProperty("report").GetProperty("win").GetBoolean());
            Assert.Equal([3001, 3101, 3201], r.A("newEquips").Select(e => e.I("equipId")));
            var rewardIds = r.GetProperty("report").A("rewards").Select(x => x.I("itemId")).ToList();
            Assert.Contains(1003001, rewardIds);
            Assert.Contains(1003101, rewardIds);
            Assert.Contains(1003201, rewardIds);
            Assert.Equal(4, (await c.CallOkAsync(MsgIds.EquipList)).A("equips").Count); // + starter weapon
        }
        finally
        {
            f.Random.IntFn = n => n - 1;
        }
    }

    [Fact]
    public async Task Break_NeedsLevelCap_AndMaterials_ThenRaisesCap()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long pid = Pid(login);
        long uid = Hero(login, 1001).L("uid");

        Assert.Equal(ErrorCodes.BreakLevelRequired, await c.CallErrAsync(MsgIds.HeroBreak, new { heroUid = uid }));

        f.Sql("UPDATE player_heroes SET level = 20 WHERE uid = @u", ("@u", uid));
        Assert.Equal(ErrorCodes.MaxLevelReached, await c.CallErrAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 1 })); // capped at 20
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.HeroBreak, new { heroUid = uid }));   // no crystal

        f.Sql("INSERT INTO player_items (player_id, item_id, count) VALUES (@p, 1001, 60)", ("@p", pid)); // Ascension Crystal
        var r = await c.CallOkAsync(MsgIds.HeroBreak, new { heroUid = uid });
        Assert.Equal(1, r.GetProperty("hero").I("breakLv"));
        Assert.Equal(10000 - 10000, r.L("gold"));
        Assert.Equal(10, Assert.Single(r.A("items")).L("count"));
        Assert.Equal((3200 + 180 * 19) * 11500L / 10000, r.GetProperty("hero").GetProperty("stats").L("hp"));

        f.Sql("UPDATE players SET gold = 2236 WHERE id = @p", ("@p", pid)); // break drained all starting gold; level 20->21 needs 2236
        var lv = await c.CallOkAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 1 }); // cap is now 40
        Assert.Equal(21, lv.GetProperty("hero").I("level"));
        Assert.Equal(0, lv.L("gold"));

        f.Sql("UPDATE player_heroes SET break_lv = 3, level = 100 WHERE uid = @u", ("@u", uid));
        Assert.Equal(ErrorCodes.MaxLevelReached, await c.CallErrAsync(MsgIds.HeroBreak, new { heroUid = uid }));
        Assert.Equal(ErrorCodes.HeroNotFound, await c.CallErrAsync(MsgIds.HeroBreak, new { heroUid = 99_999_999 }));
    }
}
