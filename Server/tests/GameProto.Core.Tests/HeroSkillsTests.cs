using System.Text.Json;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>markdown/hero_skills.md → Configs/skills.json, and the engine rules they need (CONTRACT §3.1 rules 3, 5, 6b; §4.1).</summary>
public class HeroSkillsTests
{
    private readonly GameConfig _cfg = TestConfigs.Real();

    [Fact]
    public void EveryHeroSkill_MatchesTheDerivedFieldsOfHeroSkillsMd()
    {
        var spec = MarkdownSpecTests.SpecJson("hero_skills.md");
        int n = 0;
        foreach (var hero in spec.EnumerateObject())
            foreach (var e in hero.Value.EnumerateArray())
            {
                var d = e.GetProperty("derived");
                var s = _cfg.Skills[e.GetProperty("rowId").GetInt32()];
                Assert.Equal(d.GetProperty("type").GetString(), s.Type);
                Assert.Equal(d.GetProperty("targetRule").GetString(), s.TargetRule);
                Assert.Equal(d.GetProperty("targetCount").GetInt32(), s.TargetCount);
                Assert.Equal(d.GetProperty("dmgCoeff").GetDouble(), s.DmgCoeff, 6);
                Assert.Equal(d.GetProperty("healCoeff").GetDouble(), s.HealCoeff, 6);
                Assert.Equal(d.GetProperty("cooldown").GetInt32(), s.Cooldown);
                Assert.Equal(d.GetProperty("startRound").GetInt32(), s.StartRound);
                Assert.Equal(d.GetProperty("priority").GetInt32(), s.Priority);
                Assert.Equal(0, s.RageCost);
                var bonuses = d.GetProperty("statBonuses").EnumerateArray()
                    .Select(b => (b.GetProperty("attrId").GetInt32(), b.GetProperty("value").GetInt32(), b.GetProperty("percent").GetBoolean()));
                Assert.Equal(bonuses, s.StatBonuses.Select(b => (b.AttrId, b.Value, b.Percent)));
                if (s.Type == SkillTypes.Passive) Assert.Equal(SkillTriggers.Always, s.Trigger);
                n++;
            }
        Assert.Equal(409, n);
    }

    [Fact]
    public void DerivedFields_FollowTheRawRows_ForLuffy()
    {
        // markdown/hero_skills.md: Gum-Gum Gigant Axe = $17 (3 random enemies), effect 10010110 u_ParamVal1 [1,1,19,13800], CoolDown 3.
        var axe = _cfg.Skills[1001011];
        Assert.Equal(("active", "random_enemies", 3, 1.38, 3, 1, 1), (axe.Type, axe.TargetRule, axe.TargetCount, axe.DmgCoeff, axe.Cooldown, axe.StartRound, axe.Priority));
        var roc = _cfg.Skills[1001031]; // $19 all enemies 100%, StartRound 2, Priority 2
        Assert.Equal(("all_enemies", 1.0, 2, 2), (roc.TargetRule, roc.DmgCoeff, roc.StartRound, roc.Priority));
        var rubber = _cfg.Skills[1001021]; // u_Attribute [[11,2000],[10,500],[9,10]] = ATK +20%, HP +5%, SPD +10
        Assert.Equal(new[] { (AttrIds.Atk, 2000, true), (AttrIds.Hp, 500, true), (AttrIds.Spd, 10, false) },
            rubber.StatBonuses.Select(b => (b.AttrId, b.Value, b.Percent)));
        var chopper = _cfg.Skills[1035011]; // $37 heals all allies for 50% ATK
        Assert.Equal(("all_allies", 0.0, 0.5), (chopper.TargetRule, chopper.DmgCoeff, chopper.HealCoeff));
        Assert.Equal(new[] { 1001001, 1001011, 1001021, 1001031, 1001041 }, _cfg.Heroes[10010].SkillIds);
        Assert.Equal(new[] { 100101, 100102 }, _cfg.Heroes[1001].SkillIds); // old heroes keep their own skills
    }

    [Fact]
    public void AlwaysPassives_RaiseStatsShownAndUsedInBattle()
    {
        var luffy = _cfg.Heroes[10010];
        var t = TestConfigs.LoadTables();
        t.Skill(1001021).StatBonuses.Clear();
        t.Skill(1001021).Trigger = SkillTriggers.Always;
        var bare = StatCalculator.Compute(t.Build(), luffy, 10, 1, 0);
        var full = StatCalculator.Compute(_cfg, luffy, 10, 1, 0);
        Assert.Equal(bare.Atk + bare.Atk * 2000 / 10000, full.Atk);
        Assert.Equal(bare.Hp + bare.Hp * 500 / 10000, full.Hp);
        Assert.Equal(bare.Spd + 10, full.Spd);

        var setup = new BattleSetup();
        setup.Allies.Add(new BattleUnitSpec { Slot = 1, HeroId = 10010, Level = 10 });
        setup.Enemies.Add(new BattleUnitSpec { Slot = 1, HeroId = 1001, Level = 1 });
        var report = new BattleEngine(_cfg).Run(setup, 1, "t");
        Assert.Equal(full.Atk, report.InitialUnits[0].Atk);
    }

    [Fact]
    public void EveryStage_And_EveryMarkdownHero_SimulateWithoutErrors()
    {
        var heroes = MarkdownSpecTests.SpecJson("heroes.md").EnumerateObject().Select(h => int.Parse(h.Name)).ToList();
        var engine = new BattleEngine(_cfg);
        int battles = 0;
        for (int i = 0; i < heroes.Count; i += 5)
            foreach (var stage in _cfg.StageList)
            {
                var setup = BattleSetup.ForStage(stage, heroes.Skip(i).Take(5)
                    .Select((id, k) => new BattleUnitSpec { Slot = k + 1, HeroId = id, Level = 30, Star = 3 }).ToList());
                var r = engine.Run(setup, (ulong)(i * 1000 + stage.Id), "smoke");
                Assert.InRange(r.Rounds, 1, _cfg.Battle.MaxRounds);
                Assert.All(r.Events.SelectMany(e => e.Targets ?? new List<BattleTarget>()), x => Assert.True(x.HpAfter >= 0));
                battles++;
            }
        Assert.True(battles > 400);
    }

    // ---- engine rules on small custom tables ----

    private const int Normal = 990101, Active = 990102, Late = 990103, Heal = 990104;

    private static Tables Custom(string rule, int count = 0, double coeff = 1.0)
    {
        var t = TestConfigs.LoadTables();
        t.SetCrit(0, 15000);
        t.AddSkill(Normal, SkillTypes.Normal, 0.0);
        var a = t.AddSkill(Active, SkillTypes.Active, coeff, rule);
        a.TargetCount = count;
        return t;
    }

    private static BattleReport Run(Tables t, int attacker, int[] enemies, int[]? allies = null, ulong seed = 7)
    {
        var setup = new BattleSetup();
        setup.Allies.Add(new BattleUnitSpec { Slot = 1, HeroId = attacker });
        for (int i = 0; i < (allies?.Length ?? 0); i++) setup.Allies.Add(new BattleUnitSpec { Slot = i + 2, HeroId = allies![i] });
        for (int i = 0; i < enemies.Length; i++) setup.Enemies.Add(new BattleUnitSpec { Slot = i + 1, HeroId = enemies[i] });
        return new BattleEngine(t.Build()).Run(setup, seed, "t");
    }

    private static BattleEvent FirstCast(BattleReport r, int skillId) =>
        r.Events.First(e => e.Type == BattleEventTypes.CastSkill && e.SkillId == skillId);

    private static int[] Dummies(Tables t, int count, int firstId = 991000, Func<int, (int hp, int atk, int def)>? stats = null)
    {
        var ids = new int[count];
        for (int i = 0; i < count; i++)
        {
            var (hp, atk, def) = stats?.Invoke(i) ?? (100000, 10, 0);
            t.AddHero(firstId + i, hp, atk, def, 1, Normal);
            ids[i] = firstId + i;
        }
        return ids;
    }

    [Fact]
    public void RandomEnemies_PicksDistinctTargets_Deterministically()
    {
        var t = Custom(TargetRules.RandomEnemies, 3);
        t.AddHero(990900, 100000, 100, 0, 100, Normal, Active);
        var enemies = Dummies(t, 5);
        var a = FirstCast(Run(t, 990900, enemies), Active).Targets.Select(x => x.TargetUid).ToList();
        var b = FirstCast(Run(t, 990900, enemies), Active).Targets.Select(x => x.TargetUid).ToList();
        Assert.Equal(3, a.Count);
        Assert.Equal(3, a.Distinct().Count());
        Assert.Equal(a, b);
        Assert.All(a, uid => Assert.InRange(uid, 101, 105));
    }

    [Theory]
    [InlineData(TargetRules.FrontRow, 5, new[] { 101, 102 })]
    [InlineData(TargetRules.BackRow, 5, new[] { 103, 104, 105 })]
    [InlineData(TargetRules.BackRow, 2, new[] { 101, 102 })]   // empty back row → front row
    [InlineData(TargetRules.LargestRow, 5, new[] { 103, 104, 105 })]
    [InlineData(TargetRules.LargestRow, 4, new[] { 101, 102 })] // 2 vs 2 → front
    public void Rows_UseSlots1To2AsFront(string rule, int enemyCount, int[] expected)
    {
        var t = Custom(rule);
        t.AddHero(990900, 100000, 100, 0, 100, Normal, Active);
        var r = Run(t, 990900, Dummies(t, enemyCount));
        Assert.Equal(expected, FirstCast(r, Active).Targets.Select(x => x.TargetUid));
    }

    [Fact]
    public void HighestAtk_LowestHp_LowestDef_SortByCurrentStats()
    {
        var t = Custom(TargetRules.HighestAtk, 2);
        t.AddHero(990900, 100000, 100, 0, 100, Normal, Active);
        var enemies = Dummies(t, 4, stats: i => (new[] { 5000, 3000, 9000, 4000 }[i], new[] { 10, 40, 20, 40 }[i], new[] { 30, 10, 20, 5 }[i]));
        Assert.Equal(new[] { 102, 104 }, FirstCast(Run(t, 990900, enemies), Active).Targets.Select(x => x.TargetUid)); // ATK 40, 40 (slot order)

        t.Skill(Active).TargetRule = TargetRules.LowestHp;
        Assert.Equal(new[] { 102, 104 }, FirstCast(Run(t, 990900, enemies), Active).Targets.Select(x => x.TargetUid)); // HP 3000, 4000

        t.Skill(Active).TargetRule = TargetRules.LowestDef;
        t.Skill(Active).TargetCount = 1;
        Assert.Equal(new[] { 104 }, FirstCast(Run(t, 990900, enemies), Active).Targets.Select(x => x.TargetUid)); // DEF 5
    }

    [Fact]
    public void Heal_OnLowestHpAllies_IsAtkTimesCoeff_CappedAtMissingHp()
    {
        const int Splash = 990105;
        foreach (var (healerAtk, expectedHeal) in new[] { (1000, 500L), (10000, 3000L) })
        {
            var t = Custom(TargetRules.AllyLowestHp, 2, coeff: 0.0);
            t.Skill(Active).HealCoeff = 0.5;
            t.AddSkill(Splash, SkillTypes.Normal, 1.0, TargetRules.AllEnemies);
            t.AddHero(990900, 100000, healerAtk, 0, 50, Normal, Active);
            t.AddHero(990901, 10000, 0, 0, 1, Normal);
            t.AddHero(990902, 10000, 0, 0, 1, Normal);
            t.AddHero(990950, 1000000, 3000, 0, 999, Splash);     // acts first: 3000 to every ally (DEF 0)
            var r = Run(t, 990900, new[] { 990950 }, allies: new[] { 990901, 990902 });
            var cast = FirstCast(r, Active);
            // Allies at 7000 HP (slots 2, 3) are the two lowest; heal = min(ATK × 0.5, missing 3000).
            Assert.Equal(new[] { 2, 3 }, cast.Targets.Select(x => x.TargetUid));
            Assert.All(cast.Targets, x => Assert.Equal(expectedHeal, x.Heal));
            Assert.All(cast.Targets, x => Assert.Equal(7000 + expectedHeal, x.HpAfter));
            Assert.Equal(0, cast.Targets.Sum(x => x.Damage));
        }
    }

    [Fact]
    public void SelectSkill_UsesStartRound_ThenHighestPriority()
    {
        var t = Custom(TargetRules.FrontSingle);
        t.Skill(Active).Cooldown = 9;
        t.Skill(Active).Priority = 1;
        var late = t.AddSkill(Late, SkillTypes.Active, 1.0);
        late.StartRound = 2;
        late.Priority = 5;
        late.Cooldown = 9;
        t.AddHero(990900, 100000, 10, 0, 100, Normal, Active, Late);
        var r = Run(t, 990900, Dummies(t, 1));
        var mine = r.Events.Where(e => e.Type == BattleEventTypes.CastSkill && e.ActorUid == 1).ToList();
        Assert.Equal(Active, mine[0].SkillId); // round 1: Late not allowed yet
        Assert.Equal(Late, mine[1].SkillId);   // round 2: both ready? Active is on cooldown, Late (priority 5) fires
        Assert.Equal(Normal, mine[2].SkillId);

        // Both ready in the same round → the higher priority wins.
        t.Skill(Late).StartRound = 0;
        var r2 = Run(t, 990900, Dummies(t, 1, firstId: 992000));
        Assert.Equal(Late, r2.Events.First(e => e.Type == BattleEventTypes.CastSkill && e.ActorUid == 1).SkillId);
    }
}
