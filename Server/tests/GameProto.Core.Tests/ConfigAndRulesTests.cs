using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

public class ConfigTests
{
    [Fact]
    public void RealConfigs_LoadAndValidate()
    {
        var cfg = TestConfigs.Real();
        Assert.Equal(97, cfg.HeroList.Count);
        Assert.Equal(2425, cfg.SkillList.Count);
        Assert.Equal(2018, cfg.BuffList.Count);
        Assert.Equal(395, cfg.StageList.Count);
        Assert.Single(cfg.BannerList);
        Assert.Equal(15, cfg.Battle.MaxRounds);
        Assert.Equal(3000, cfg.Buffs[202].Value);
    }

    [Fact]
    public void PreviousStage_FollowsIdOrder()
    {
        var cfg = TestConfigs.Real();
        Assert.Null(cfg.PreviousStage(1));
        Assert.Equal(1, cfg.PreviousStage(2)!.Id);
    }

    private static ConfigException Invalid(Action<Tables> mutate)
    {
        var t = TestConfigs.LoadTables();
        mutate(t);
        return Assert.Throws<ConfigException>(() => t.Build());
    }

    [Fact]
    public void UnknownSkillOnHero_IsRejected() =>
        Assert.Contains(Invalid(t => t.Hero(1001).SkillIds.Add(424242)).Errors, e => e.Contains("unknown skill 424242"));

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void InitialStarOutsideOneToMaxStar_IsRejected(int star) =>
        Assert.Contains(Invalid(t => t.Hero(10360).InitialStar = star).Errors, e => e.Contains("heroes 10360: InitialStar must be 1..maxStar"));

    [Fact]
    public void DuplicateHeroId_IsRejected() =>
        Assert.Contains(Invalid(t => t.AddHero(1001, 1, 1, 1, 1, 100101)).Errors, e => e.Contains("duplicate id 1001"));

    [Fact]
    public void UnknownBuffOnSkill_IsRejected() =>
        Assert.Contains(Invalid(t => t.Skill(100102).BuffIds.Add(999)).Errors, e => e.Contains("unknown buff 999"));

    [Fact]
    public void UnknownMonster_IsRejected() =>
        Assert.Contains(Invalid(t => t.Stages[0].Enemies[0].MonsterId = 5555).Errors, e => e.Contains("unknown monsterId 5555"));

    [Fact]
    public void GachaRatesMustSumTo10000() =>
        Assert.Contains(Invalid(t => t.Banners[0].RarityRates[0].Rate = 5).Errors, e => e.Contains("sum to 10000"));

    [Fact]
    public void BadTargetRule_IsRejected() =>
        Assert.Contains(Invalid(t => t.Skill(100101).TargetRule = "random").Errors, e => e.Contains("bad targetRule"));

    [Fact]
    public void HeroWithoutNormalSkill_IsRejected() =>
        Assert.Contains(Invalid(t => t.Hero(1001).SkillIds.Remove(100101)).Errors, e => e.Contains("normal skill"));

    [Fact]
    public void StarTablesMustMatchMaxStar() =>
        Assert.Contains(Invalid(t => t.Progression.StarUpShards.RemoveAt(0)).Errors, e => e.Contains("starUpShards"));
}

public class StatCalculatorTests
{
    private readonly GameConfig _cfg = TestConfigs.Real();

    [Fact]
    public void Level1Star1_EqualsBaseStatsPlusAttributeStartValues()
    {
        var s = StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 1, 1, 0);
        Assert.Equal(3200, s.Hp);
        Assert.Equal(280, s.Atk);
        Assert.Equal(160, s.Def);
        Assert.Equal(95, s.Spd);
        Assert.Equal(0, s.CritRate); // markdown/attributes.md 102 "Crit": StartValue 0 (reset from the old custom 500 when gói 8 remapped attrIds)
        Assert.Equal(15000, s.CritDmg);
    }

    [Fact]
    public void Growth_AppliesPerLevelAboveOne()
    {
        var s = StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 10, 1, 0);
        Assert.Equal(3200 + 180 * 9, s.Hp);
        Assert.Equal(280 + 16 * 9, s.Atk);
        Assert.Equal(160 + 10 * 9, s.Def);
        Assert.Equal(95 + 2 * 9, s.Spd);
    }

    [Fact]
    public void StarMultiplier_ScalesAndFloors()
    {
        var s = StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 10, 2, 0); // x1.1
        Assert.Equal(5302, s.Hp);   // 4820 * 1.1
        Assert.Equal(466, s.Atk);   // 424 * 1.1 = 466.4
        Assert.Equal(275, s.Def);   // 250 * 1.1
        Assert.Equal(124, s.Spd);   // 113 * 1.1 = 124.3
    }

    [Fact]
    public void Power_IsWeightedSum_WithPercentStatsInPercentUnits()
    {
        // 3200*0.4 + 280*2 + 160*2.66 + 95*6.4 + 0*2.1 + 150*2.0 = 3173.6 (CritRate StartValue is 0, markdown/attributes.md 102)
        var s = StatCalculator.Compute(_cfg, _cfg.Heroes[1001], 1, 1, 0);
        Assert.Equal(3173, StatCalculator.Power(_cfg, s));
    }

    [Fact]
    public void Power_GrowsWithLevelAndStar()
    {
        long P(int lv, int star) => StatCalculator.Power(_cfg, StatCalculator.Compute(_cfg, _cfg.Heroes[1002], lv, star, 0));
        Assert.True(P(2, 1) > P(1, 1));
        Assert.True(P(1, 2) > P(1, 1));
    }
}

public class ProgressionRulesTests
{
    private readonly ProgressionConfig _p = TestConfigs.Real().Progression;

    [Fact]
    public void LevelUpCost_IsSumOfHeroExpRows()
    {
        // markdown/hero_exp.md Level 1, 2, 3: Exp [12,15,19] (hero EXP material), u_Consume [53,60,74] (gold).
        var plan = ProgressionRules.PlanLevelUp(_p, 1, 3, breakId: 9001, breakLv: 0);
        Assert.Equal(4, plan.NewLevel);
        Assert.Equal(12 + 15 + 19, plan.CostOf(ItemIds.HeroExpMaterial));
        Assert.Equal(53 + 60 + 74, plan.CostOf(ItemIds.Gold));
        Assert.Equal(2, plan.Costs.Count);
    }

    [Fact]
    public void LevelUp_CapsAtMaxLevel()
    {
        var plan = ProgressionRules.PlanLevelUp(_p, 99, 5, breakId: 9001, breakLv: 3);
        Assert.Equal(100, plan.NewLevel);
        Assert.Equal(73263, plan.CostOf(ItemIds.HeroExpMaterial)); // Level 99 row only, Exp column
        Assert.Equal(117269, plan.CostOf(ItemIds.Gold)); // Level 99 row only, u_Consume column
    }

    // markdown/hero_exp.md: Level L's row charges Exp (hero EXP material) and u_Consume (gold) to reach L+1.
    [Theory]
    [InlineData(1, 1, 12, 53)]      // 1 -> 2
    [InlineData(1, 9, 401, 1438)]   // 1 -> 10 (times = 9)
    [InlineData(10, 1, 136, 449)]   // 10 -> 11
    public void LevelUpCost_MatchesHeroExpRows(int fromLevel, int times, long expCost, long goldCost)
    {
        var plan = ProgressionRules.PlanLevelUp(_p, fromLevel, times, breakId: 9001, breakLv: 0);
        Assert.Equal(fromLevel + times, plan.NewLevel);
        Assert.Equal(expCost, plan.CostOf(ItemIds.HeroExpMaterial));
        Assert.Equal(goldCost, plan.CostOf(ItemIds.Gold));
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 20)]
    [InlineData(5, 120)]
    [InlineData(6, -1)]
    public void StarUpShardCost(int star, int expected) =>
        Assert.Equal(expected, ProgressionRules.StarUpShardCost(_p, star));

    [Fact]
    public void ShardItemId_Is1000PlusHeroId() => Assert.Equal(2001, ItemIds.ShardOf(1001));

    [Fact]
    public void StandardBanner_OffersEveryHeroOfARolledRarity()
    {
        var cfg = TestConfigs.Real();
        var banner = cfg.BannerList.Single(b => b.Id == 1);
        var rolled = banner.RarityRates.Select(r => r.Rarity).ToHashSet();
        var expected = cfg.HeroList.Where(h => rolled.Contains(h.Rarity)).Select(h => h.Id).OrderBy(i => i);
        Assert.Equal(expected, banner.HeroIds.OrderBy(i => i));
        Assert.Equal(new[] { 1001, 1002, 1003, 1004, 1005, 1006 }, banner.HeroIds.Take(6)); // old heroes keep their pool slots
        Assert.Equal(banner.HeroIds.Count, banner.HeroIds.Distinct().Count());
    }

    [Fact]
    public void ShardAndEquipItemIds_NeverOverlap_ForEveryConfiguredHero()
    {
        var cfg = TestConfigs.Real();
        foreach (var h in cfg.HeroList)
        {
            int shard = ItemIds.ShardOf(h.Id);
            Assert.False(ItemIds.IsEquipItem(shard), $"shard {shard} of hero {h.Id} is read as equipment");
            Assert.True(cfg.IsValidItem(shard));
        }
        Assert.Equal(1003001, ItemIds.EquipItem(3001));
        Assert.True(ItemIds.IsEquipItem(ItemIds.EquipItem(3001)));
    }
}

public class GachaRollerTests
{
    private readonly GameConfig _cfg = TestConfigs.Real();
    private GachaBannerConfig Banner => _cfg.Banners[1];

    [Fact]
    public void LowRoll_GivesTopRarity_AndResetsPity()
    {
        var r = GachaRoller.Roll(_cfg, Banner, 10, _ => 0);
        Assert.Equal(5, r.Rarity);
        Assert.Equal(1002, r.HeroId);
        Assert.Equal(0, r.PityAfter);
    }

    [Fact]
    public void HighRoll_GivesLowerRarity_AndIncrementsPity()
    {
        var r = GachaRoller.Roll(_cfg, Banner, 10, n => n - 1);
        Assert.Equal(4, r.Rarity);
        var last4Star = Banner.HeroIds.Last(id => _cfg.Heroes[id].Rarity == 4);
        Assert.Equal(last4Star, r.HeroId); // n - 1 picks the last 4* hero of the pool
        Assert.Equal(11, r.PityAfter);
    }

    [Fact]
    public void PityPull_IsGuaranteedTopRarity()
    {
        Assert.Equal(49, GachaRoller.Roll(_cfg, Banner, 48, n => n - 1).PityAfter); // 49th pull: still normal odds
        var forced = GachaRoller.Roll(_cfg, Banner, 49, n => n - 1);                // 50th pull
        Assert.Equal(5, forced.Rarity);
        Assert.Equal(0, forced.PityAfter);
    }

    [Fact]
    public void Distribution_MatchesRates()
    {
        var rng = new Random(42);
        int top = 0;
        const int pulls = 100_000;
        for (int i = 0; i < pulls; i++)
            if (GachaRoller.Roll(_cfg, Banner, 0, rng.Next).Rarity == 5) top++; // pity held at 0: raw rates
        double share = top / (double)pulls;
        Assert.InRange(share, 0.09, 0.11);
    }
}

public class DeterministicRngTests
{
    [Fact]
    public void SplitMix64_MatchesReferenceSequence()
    {
        var rng = new DeterministicRng(0);
        Assert.Equal(0xE220A8397B1DCDAFUL, rng.NextUInt64());
        Assert.Equal(0x6E789E6AA1B965F4UL, rng.NextUInt64());
        Assert.Equal(0x06C45D188009454FUL, rng.NextUInt64());
    }

    [Fact]
    public void Next_StaysInRange()
    {
        var rng = new DeterministicRng(99);
        for (int i = 0; i < 10_000; i++) Assert.InRange(rng.Next(7), 0, 6);
    }
}
