using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

public class EquipAndBreakRulesTests
{
    private readonly GameConfig _cfg = TestConfigs.Real();

    [Fact]
    public void RealEquipsConfig_Loads()
    {
        Assert.Equal(8, _cfg.EquipList.Count);
        Assert.Equal(EquipSlots.Weapon, _cfg.Equips[3001].Slot);
        Assert.Empty(_cfg.Stages[101].EquipDrops);
    }

    [Fact]
    public void Equipment_AddsFlatAndPercentBonuses()
    {
        var bare = StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 1, 1, 0);
        var geared = StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 1, 1, 0, new[] { 3002, 3102, 3202 });
        Assert.Equal(bare.Atk + 140, geared.Atk);
        Assert.Equal(bare.Hp + 1400, geared.Hp);
        Assert.Equal(bare.Def + 70, geared.Def);
        Assert.Equal(bare.Spd + 10, geared.Spd);
        Assert.Equal(bare.CritRate + 300, geared.CritRate);
        Assert.Equal(bare.CritDmg + 2000, geared.CritDmg);
        Assert.True(StatCalculator.Power(_cfg, geared) > StatCalculator.Power(_cfg, bare));
    }

    [Fact]
    public void UnknownEquipIds_AreIgnored() =>
        Assert.Equal(StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 1, 1, 0).Atk,
            StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 1, 1, 0, new[] { 999999 }).Atk);

    [Fact]
    public void BreakMultiplier_ScalesGrowthStats()
    {
        var b0 = StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 20, 1, 0);
        var b1 = StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 20, 1, 1); // x1.15 on the growth portion only (CONTRACT.md §4.1)
        Assert.Equal(3200 + 180 * 19 * 11500L / 10000, b1.Hp);
        Assert.True(b1.Hp > b0.Hp);
    }

    [Fact]
    public void BreakMultiplier_DoesNotScaleDefOrSpd()
    {
        var hero = _cfg.Heroes[10320]; // breakId 1001: atkMultiple 4761 (breakLv 0) -> 5523 (breakLv 1)
        var b0 = StatCalculator.Compute(_cfg, hero, 20, 1, 0);
        var b1 = StatCalculator.Compute(_cfg, hero, 20, 1, 1);
        // CONTRACT.md §4.1: DEF/SPD have no break multiplier; only breakTables[1001][1].addAbility moves them.
        Assert.Equal(16, b1.Def - b0.Def); // addAbility [3, 16]
        Assert.Equal(10, b1.Spd - b0.Spd); // addAbility [4, 10]
    }

    private const int DevBreakId = 9001;

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 40)]
    [InlineData(2, 60)]
    [InlineData(3, 100)]
    public void LevelCap_FollowsBreakLevel(int breakLv, int cap) =>
        Assert.Equal(cap, ProgressionRules.LevelCap(_cfg.Progression, DevBreakId, breakLv));

    [Fact]
    public void LevelUp_StopsAtTheBreakCap()
    {
        var plan = ProgressionRules.PlanLevelUp(_cfg.Progression, 15, 10, DevBreakId, breakLv: 0);
        Assert.Equal(20, plan.NewLevel);
        Assert.Equal(377 + 447 + 525 + 613 + 709, plan.CostOf(ItemIds.HeroExpMaterial)); // hero_exp Level 15..19, Exp column
        Assert.Equal(1125 + 1310 + 1513 + 1735 + 1976, plan.CostOf(ItemIds.Gold)); // hero_exp Level 15..19, u_Consume column
        Assert.Equal(20, ProgressionRules.PlanLevelUp(_cfg.Progression, 20, 5, DevBreakId, breakLv: 0).NewLevel); // already capped: no-op
    }

    [Fact]
    public void BreakCost_ByLevel_NullAtMax()
    {
        Assert.Equal(10000, ProgressionRules.NextBreakCost(_cfg.Progression, DevBreakId, 0)!.Gold);
        Assert.Equal(200, ProgressionRules.NextBreakCost(_cfg.Progression, DevBreakId, 2)!.Crystal);
        Assert.Null(ProgressionRules.NextBreakCost(_cfg.Progression, DevBreakId, 3));
    }

    [Fact]
    public void BattleUnits_IncludeEquipment()
    {
        var spec = new BattleUnitSpec { Slot = 1, HeroId = 1002, Level = 5, EquipIds = [3002] };
        var r = new BattleEngine(_cfg).Run(BattleSetup.ForStage(_cfg.Stages[101], [spec]), 1, "eq");
        var unit = r.InitialUnits.Single(u => u.Uid == 1);
        Assert.Equal(StatCalculator.Compute(_cfg, _cfg.Heroes[1002], 5, 1, 0).Atk + 140, unit.Atk);
    }

    private static ConfigException Invalid(Action<Tables> mutate)
    {
        var t = TestConfigs.LoadTables();
        mutate(t);
        return Assert.Throws<ConfigException>(() => t.Build());
    }

    [Fact]
    public void BadEquipSlot_IsRejected() =>
        Assert.Contains(Invalid(t => t.Equips[0].Slot = "helmet").Errors, e => e.Contains("bad slot"));

    [Fact]
    public void UnknownEquipDrop_IsRejected() =>
        Assert.Contains(Invalid(t => t.Stages[0].EquipDrops.Add(new EquipDrop { EquipId = 4242, Chance = 100 })).Errors, e => e.Contains("unknown equip 4242"));

    [Fact]
    public void BreakTable_LevelCapsMustIncrease() =>
        Assert.Contains(Invalid(t => t.Progression.BreakTables[DevBreakId][1].LevelCap = 10).Errors, e => e.Contains("levelCap must increase"));

    [Fact]
    public void BreakTable_OnlyTheLastRowMayHaveNoCost() =>
        Assert.Contains(Invalid(t => t.Progression.BreakTables[DevBreakId][0].Cost = null).Errors, e => e.Contains("missing a cost"));

    [Fact]
    public void Hero_UnknownBreakId_IsRejected() =>
        Assert.Contains(Invalid(t => t.Heroes[0].BreakId = 424242).Errors, e => e.Contains("unknown breakId"));
}
