using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>markdown/adventure.md, baratie.md, impel-down.md over the real Configs/adventure.json.</summary>
public class AdventureRulesTests
{
    private static readonly Lazy<GameConfig> Cfg = new(TestConfigs.Real);
    private static AdventureTables T => Cfg.Value.Adventure;

    [Fact]
    public void RealConfig_LoadsWithoutErrors_AndHasTheOriginalShape()
    {
        Assert.Equal(6, T.Open.Count);
        Assert.Equal(6, T.Dishes.Count);
        Assert.Equal(300, T.MaxFloor);
        Assert.Equal(2, T.Baratie.FreePerDay);
        Assert.Equal(1, T.Baratie.BuyPerDay);
        Assert.Equal(2, T.Tower.FreeRaidsPerDay);
        Assert.Equal(3, T.Tower.BuyPerDay);
        Assert.Equal([20L, 30, 30, 40, 40, 50], T.Tower.U_Price);
        Assert.All(T.Dishes.Values, d => Assert.Equal(9, d.Levels.Count));
        Assert.Equal([100L], T.Dishes[5].U_Price);
        Assert.Equal("Sukiyaki", T.Dishes[1].S_TypeName);
    }

    [Theory]
    [InlineData(AdventureIds.Baratie, 15)]
    [InlineData(AdventureIds.ImpelDown, 15)]
    [InlineData(6, 25)] // Water 7 (not built yet)
    public void OpenLevel_IsUOpenLv0(int id, int level)
    {
        Assert.Equal(level, AdventureRules.OpenLevel(T, id));
        Assert.False(AdventureRules.IsOpen(T, id, level - 1));
        Assert.True(AdventureRules.IsOpen(T, id, level));
        Assert.Equal(int.MaxValue, AdventureRules.OpenLevel(T, 99));
    }

    [Theory]
    [InlineData(1, 15)]
    [InlineData(2, 17)]
    [InlineData(6, 20)]
    [InlineData(3, 22)]
    [InlineData(4, 25)]
    [InlineData(5, 70)]
    public void Dish_OpensAtNeedPlayerLv(int type, int level)
    {
        var dish = T.Dishes[type];
        Assert.Equal(level, dish.NeedPlayerLv);
        Assert.False(AdventureRules.DishOpen(T, dish, level - 1));
        Assert.True(AdventureRules.DishOpen(T, dish, level));
    }

    [Fact]
    public void Price_LastValueRepeats_EmptyIsFree()
    {
        long[] p = [20, 30, 30, 40, 40, 50];
        Assert.Equal([20L, 30, 30, 40, 40, 50, 50, 50], Enumerable.Range(0, 8).Select(i => AdventureRules.Price(p, i)));
        Assert.Equal(0, AdventureRules.Price([], 3));
    }

    [Fact]
    public void Attempts_FreeThenBought_ResetOnAnotherDay()
    {
        long[] p = [20, 30];
        var a = AdventureRules.Attempts(2, 3, p, rowDay: 10, freeUsed: 0, bought: 0, today: 10);
        var prices = new List<long>();
        while (AdventureRules.Use(a, 2, 3, p) is { } used)
        {
            prices.Add(used.Price);
            a = used.After;
        }
        Assert.Equal([0L, 0, 20, 30, 30], prices);
        Assert.False(a.CanUse);
        Assert.Equal((2, 3, 0L), (a.FreeUsed, a.Bought, a.NextPrice));

        var stale = AdventureRules.Attempts(2, 3, p, rowDay: 9, freeUsed: 2, bought: 3, today: 10);
        Assert.Equal((2, 3, 20L), (stale.FreeLeft, stale.BuysLeft, stale.NextPrice));
        var none = AdventureRules.Attempts(0, 0, p, -1, 0, 0, 10);
        Assert.Null(AdventureRules.Use(none, 0, 0, p));
    }

    [Fact]
    public void Rewards_MapOriginalItems_SkipUnmapped_Multiply()
    {
        // Sukiyaki 1: Belly 8001 → Gold 1, Ascension Crystal 1001 kept.
        var r = AdventureRules.Rewards(T, T.Dishes[1].Levels[0].ResDrop);
        Assert.Equal([(1, 100000L), (1001, 10L)], r.Select(x => (x.ItemId, x.Count)));
        // Smoothie 9: Hero EXP 8005 → OPCard hero EXP material 8001, × 2.
        r = AdventureRules.Rewards(T, T.Dishes[2].Levels[8].ResDrop, 2);
        Assert.Equal([(8001, 600000L)], r.Select(x => (x.ItemId, x.Count)));
        // Lotus 1: Mariner Hat (not granted) dropped, the rest kept.
        r = AdventureRules.Rewards(T, T.Dishes[6].Levels[0].ResDrop);
        Assert.DoesNotContain(r, x => x.ItemId == 1400108 || x.ItemId == 0);
        // Pasta 1: only random shards (not granted) → nothing.
        Assert.Empty(AdventureRules.Rewards(T, T.Dishes[3].Levels[0].ResDrop));
        Assert.Empty(AdventureRules.Rewards(T, 999999));
        Assert.Empty(AdventureRules.Rewards(T, T.Dishes[1].Levels[0].ResDrop, 0));
    }

    [Fact]
    public void DishRewards_LevelZeroShowsLevelOne()
    {
        var d = T.Dishes[1];
        Assert.Equal(100000, AdventureRules.DishRewards(T, d, 0).Single(x => x.ItemId == 1).Count);
        Assert.Equal(300000, AdventureRules.DishRewards(T, d, 5).Single(x => x.ItemId == 1).Count);
        Assert.Equal(500000, AdventureRules.DishRewards(T, d, 9).Single(x => x.ItemId == 1).Count);
    }

    [Fact]
    public void Enemies_OriginalSlotsInOrderTakeSlots1To5_WithFixedMonsterStats()
    {
        var team = new List<List<int>> { new() { 20015, 6 }, new() { 20011, 1 }, new() { 20014, 5 }, new() { 20012, 2 }, new() { 20013, 3 } };
        var e = AdventureRules.Enemies(T, team);
        Assert.Equal([1, 2, 3, 4, 5], e.Select(x => x.Slot));
        Assert.Equal(new int?[] { 20011, 20012, 20013, 20014, 20015 }, e.Select(x => x.MonsterId));
    }

    [Fact]
    public void BaratieMonster_EntersBattleWithFixedStats()
    {
        var cfg = Cfg.Value;
        var ally = new BattleUnitSpec { Slot = 1, HeroId = 1001, Level = 1 };
        var setup = new BattleSetup { StageId = 0 };
        setup.Allies.Add(ally);
        setup.Enemies.AddRange(AdventureRules.Enemies(T, new List<List<int>> { new() { 20011, 1 } }));
        var report = new BattleEngine(cfg).Run(setup, seed: 1, battleId: "baratie_monster_test");
        var unit = report.InitialUnits.Single(u => u.Team == BattleEngine.EnemyTeam);
        Assert.Equal(1267, unit.MaxHp);
        Assert.Equal(254, unit.Atk);
        Assert.Equal(81, unit.Def);
        Assert.Equal(136, unit.Spd);
    }

    [Fact]
    public void ImpelDownMonster_EntersBattleWithFixedStats()
    {
        var cfg = Cfg.Value;
        var ally = new BattleUnitSpec { Slot = 1, HeroId = 1001, Level = 1 };
        var setup = new BattleSetup { StageId = 0 };
        setup.Allies.Add(ally);
        setup.Enemies.AddRange(AdventureRules.Enemies(T, new List<List<int>> { new() { 33011, 1 } }));
        var report = new BattleEngine(cfg).Run(setup, seed: 1, battleId: "impel_down_monster_test");
        var unit = report.InitialUnits.Single(u => u.Team == BattleEngine.EnemyTeam);
        Assert.Equal(1622, unit.MaxHp);
        Assert.Equal(314, unit.Atk);
        Assert.Equal(125, unit.Def);
        Assert.Equal(166, unit.Spd);
    }

    [Fact]
    public void Tower_FirstClearIsFirstDropPlusResDrop_RaidIsResDropOfHighestFloor()
    {
        var f1 = AdventureRules.Floor(T, 1);
        Assert.Equal([(1001, 10L), (1, 5000L), (8001, 2000L)], AdventureRules.FirstClearRewards(T, f1).Select(x => (x.ItemId, x.Count)));
        Assert.Equal([(1, 5000L), (8001, 2000L)], AdventureRules.RaidRewards(T, 1).Select(x => (x.ItemId, x.Count)));
        Assert.Equal([(1, 77000L), (8001, 30800L)], AdventureRules.RaidRewards(T, 300).Select(x => (x.ItemId, x.Count)));
        Assert.Empty(AdventureRules.RaidRewards(T, 0));
        Assert.Null(AdventureRules.Floor(T, 0));
        Assert.Null(AdventureRules.Floor(T, 301));
        Assert.Equal(11000, f1.FightValueRecommend);
    }

    [Fact]
    public void Records_StrictlyBetterReplaces_TiesKeepHolder()
    {
        Assert.True(AdventureRules.BeatsLowestPower(100, null));
        Assert.True(AdventureRules.BeatsLowestPower(99, 100));
        Assert.False(AdventureRules.BeatsLowestPower(100, 100));
        Assert.True(AdventureRules.BeatsFastest(3, null));
        Assert.True(AdventureRules.BeatsFastest(2, 3));
        Assert.False(AdventureRules.BeatsFastest(3, 3));
    }

    [Fact]
    public void Validation_RejectsBrokenTables()
    {
        var t = TestConfigs.LoadTables();
        t.Adventure!.Baratie.Dishes[0].Levels.RemoveAt(8);
        t.Adventure.Tower.Floors[1].Level = 5;
        t.Adventure.Tower.Floors[2].U_Monster[0][0] = 424242;
        t.Adventure.Drops[0].Weight = 5000;
        t.Adventure.Monsters[0].RoleShapesID = 1;
        var ex = Assert.Throws<ConfigException>(() => t.Build());
        var all = string.Join("\n", ex.Errors);
        Assert.Contains("Difficulty 1..9", all);
        Assert.Contains("Level 1..N", all);
        Assert.Contains("unknown monster 424242", all);
        Assert.Contains("only fixed drops", all);
        Assert.Contains("is not a hero", all);
    }

    [Fact]
    public void NoAdventureJson_GivesEmptyTables_EverythingLocked()
    {
        var t = TestConfigs.LoadTables();
        t.Adventure = null;
        var cfg = t.Build();
        Assert.Equal(0, cfg.Adventure.MaxFloor);
        Assert.Empty(cfg.Adventure.Dishes);
        Assert.False(AdventureRules.IsOpen(cfg.Adventure, AdventureIds.Baratie, 999));
    }
}
