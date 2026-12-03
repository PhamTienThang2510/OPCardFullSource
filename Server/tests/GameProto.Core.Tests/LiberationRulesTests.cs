using System.Text.Json;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>CONTRACT §2.3 HERO_LIBERATE and §4.1 (markdown/hero_liberation.md).</summary>
public class LiberationRulesTests
{
    private readonly GameConfig _cfg = TestConfigs.Real();
    private ProgressionConfig P => _cfg.Progression;

    [Fact]
    public void Ladder_Is13_1To15_1_With8PaidSteps()
    {
        var steps = P.Liberation.Steps;
        Assert.Equal(new[] { (13, 1), (13, 2), (13, 3), (13, 4), (14, 1), (14, 2), (14, 3), (14, 4), (15, 1) },
            steps.Select(s => (s.StarLevel, s.StarStep)));
        Assert.Equal(8, ProgressionRules.MaxLibStep(P));
        Assert.Same(steps[0], ProgressionRules.NextLiberation(P, 0));
        Assert.Null(ProgressionRules.NextLiberation(P, 8)); // 15/1 is the end
    }

    [Fact]
    public void Costs_MapItem1001ToCrystal_And1032ToLiberationMaterial()
    {
        Assert.Equal((7500L, 10L), ProgressionRules.LiberationCost(P, ProgressionRules.NextLiberation(P, 0)!)); // 13/1
        Assert.Equal((10000L, 15L), ProgressionRules.LiberationCost(P, ProgressionRules.NextLiberation(P, 4)!)); // 14/1
        Assert.Equal((8000L, 10L), ProgressionRules.LiberationCost(P, ProgressionRules.NextLiberation(P, 7)!)); // 14/4
        long totalCrystal = Enumerable.Range(0, 8).Sum(k => ProgressionRules.LiberationCost(P, ProgressionRules.NextLiberation(P, k)!).Crystal);
        Assert.Equal(4 * 7500 + 2 * 10000 + 2 * 8000, totalCrystal);
    }

    [Fact]
    public void Bonus_AddsUAttributeAndTenPercentGrowthPerStep()
    {
        var none = ProgressionRules.LiberationBonus(P, 0);
        Assert.Equal((0, 0, 10000L, 10000L), (none.Hp, none.Atk, none.HpGrowthBp, none.AtkGrowthBp));

        var one = ProgressionRules.LiberationBonus(P, 1); // 13/1: [[2,50]], RacialLifeMultiple > 0 only
        Assert.Equal((50, 0, 11000L, 10000L), (one.Hp, one.Atk, one.HpGrowthBp, one.AtkGrowthBp));

        var two = ProgressionRules.LiberationBonus(P, 2); // 13/2: [[3,20]], both multiples > 0
        Assert.Equal((50, 20, 12000L, 11000L), (two.Hp, two.Atk, two.HpGrowthBp, two.AtkGrowthBp));

        // All 8: HP +50 ×4, ATK +20 ×4; HP growth on 6 steps, ATK growth on 4 steps.
        var all = ProgressionRules.LiberationBonus(P, 8);
        Assert.Equal((200, 80, 0, 0, 16000L, 14000L), (all.Hp, all.Atk, all.Def, all.Spd, all.HpGrowthBp, all.AtkGrowthBp));
        Assert.Equal(all.Hp, ProgressionRules.LiberationBonus(P, 99).Hp); // clamped
    }

    [Fact]
    public void Stats_ApplyGrowthBonusThenFlat_AndAreUnchangedWithoutLiberation()
    {
        var hero = _cfg.Heroes[1001]; // base 3200/280/160/95, growth 180/16/10/2
        var plain = StatCalculator.Compute(_cfg, hero, 100, 6, 3);
        var zero = StatCalculator.Compute(_cfg, hero, 100, 6, 3, null, 0);
        Assert.Equal((plain.Hp, plain.Atk, plain.Def, plain.Spd), (zero.Hp, zero.Atk, zero.Def, zero.Spd));
        // star 6 ×2.0 on base+growth, break 3 ×1.5 on the growth portion only (CONTRACT.md §4.1)
        Assert.Equal((3200L * 10000 * 10000 + 180L * 10000 * 15000 * 99) * 20000 / 1_000_000_000_000L, plain.Hp);

        var lib = StatCalculator.Compute(_cfg, hero, 100, 6, 3, null, 8);
        // (3200×10000² + 180×16000×15000×99) × 20000 / 10000³ + 200
        Assert.Equal((3200L * 10000 * 10000 + 180L * 16000 * 15000 * 99) * 20000 / 1_000_000_000_000L + 200, lib.Hp);
        Assert.Equal((280L * 10000 * 10000 + 16L * 14000 * 15000 * 99) * 20000 / 1_000_000_000_000L + 80, lib.Atk);
        Assert.Equal(plain.Def, lib.Def);
        Assert.Equal(plain.Spd, lib.Spd);
        Assert.True(StatCalculator.Power(_cfg, lib) > StatCalculator.Power(_cfg, plain));
    }

    [Fact]
    public void Ladder_MatchesEveryStarIdTrackOfTheSpec()
    {
        var spec = MarkdownSpecTests.SpecJson("hero_liberation.md").EnumerateObject().Select(r => r.Value)
            .GroupBy(v => v.GetProperty("StarID").GetInt32()).ToList();
        Assert.Equal(50, spec.Count);
        var steps = P.Liberation.Steps;
        static string J(JsonElement e) => e.GetRawText().Replace(" ", "").Replace("\n", "").Replace("\r", "");
        static string C(object o) => JsonSerializer.Serialize(o);
        foreach (var track in spec)
        {
            var rows = track.OrderBy(v => v.GetProperty("StarLevel").GetInt32()).ThenBy(v => v.GetProperty("StarStep").GetInt32()).ToList();
            Assert.Equal(steps.Count, rows.Count);
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                var s = steps[i];
                Assert.Equal(r.GetProperty("StarLevel").GetInt32(), s.StarLevel);
                Assert.Equal(r.GetProperty("StarStep").GetInt32(), s.StarStep);
                Assert.Equal(r.GetProperty("s_StepDesc").GetString(), s.S_StepDesc);
                Assert.Equal(r.GetProperty("RacialLifeMultiple").GetInt32(), s.RacialLifeMultiple);
                Assert.Equal(r.GetProperty("RacialAttMultiple").GetInt32(), s.RacialAttMultiple);
                Assert.Equal(r.GetProperty("s_Explain").GetString(), s.S_Explain);
                Assert.Equal(J(r.GetProperty("u_Attribute")), C(s.U_Attribute));
                Assert.Equal(J(r.GetProperty("u_Consume2")), C(s.U_Consume2));
                Assert.Equal(J(r.GetProperty("u_NeedStar")), C(s.U_NeedStar));
            }
        }
    }
}
