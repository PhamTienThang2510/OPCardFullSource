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
    public void SideEffects_MatchHeroSkillsMd_AsBuffsOnTheSkill()
    {
        var spec = MarkdownSpecTests.SpecJson("hero_skills.md");
        int n = 0;
        foreach (var hero in spec.EnumerateObject())
            foreach (var e in hero.Value.EnumerateArray())
            {
                if (!e.GetProperty("derived").TryGetProperty("sideEffects", out var sides)) continue;
                var s = _cfg.Skills[e.GetProperty("rowId").GetInt32()];
                var hit = new List<int>();
                var self = new List<int>();
                foreach (var x in sides.EnumerateArray())
                {
                    int id = x.GetProperty("buffId").GetInt32();
                    (x.GetProperty("target").GetString() == "self" ? self : hit).Add(id);
                    var b = _cfg.Buffs[id];
                    Assert.Equal(x.GetProperty("type").GetString(), b.Type);
                    Assert.Equal(x.GetProperty("duration").GetInt32(), b.Duration);
                    Assert.Equal(x.GetProperty("chance").GetInt32(), b.Chance);
                    if (b.Type == BuffTypes.Shield)
                    {
                        Assert.Equal(x.GetProperty("value").GetInt32(), b.Value);
                        Assert.Equal(x.GetProperty("valueBase").GetString(), b.ValueBase);
                    }
                    Assert.Equal(x.GetProperty("statMods").EnumerateArray().Select(m => (m.GetProperty("attrId").GetInt32(), m.GetProperty("percent").GetInt32())),
                        b.StatMods.Select(m => (m.AttrId, m.Percent)));
                    n++;
                }
                Assert.Equal(hit, s.BuffIds);
                Assert.Equal(self, s.SelfBuffIds);
            }
        Assert.Equal(19, n);
    }

    [Fact]
    public void SideEffects_FollowTheRawTriggerChain()
    {
        // Luffy 1001011: &10010110 → TAB_Trigger Odds 55 → TAB_Buffer 10010110 "Slow" LastTime 2 → TAB_Effect 10010111 [2,1,5,1000].
        var slow = _cfg.Buffs[10010110];
        Assert.Equal(("debuff", 2, 5500), (slow.Type, slow.Duration, slow.Chance));
        Assert.Equal(new[] { (AttrIds.Spd, -1000) }, slow.StatMods.Select(m => (m.AttrId, m.Percent)));
        Assert.Equal(new[] { 10010110 }, _cfg.Skills[1001011].BuffIds);

        var stun = _cfg.Buffs[10460110]; // Arlong: 20% Stun for 2 turns
        Assert.Equal(("cc", 2, 2000), (stun.Type, stun.Duration, stun.Chance));

        var selfStun = _cfg.Buffs[10170311]; // "After attacking, the caster is Stunned for 1 turn" (LastTime 2 − 1)
        Assert.Equal(("cc", 1), (selfStun.Type, selfStun.Duration));
        Assert.Equal(new[] { 10170311 }, _cfg.Skills[1017031].SelfBuffIds);

        Assert.Equal(("shield", 15000, "atk"), (_cfg.Buffs[10140110].Type, _cfg.Buffs[10140110].Value, _cfg.Buffs[10140110].ValueBase));
        Assert.Equal(("shield", 3000, "damage"), (_cfg.Buffs[10580110].Type, _cfg.Buffs[10580110].Value, _cfg.Buffs[10580110].ValueBase));
        Assert.Equal(("shield", 500, "max_hp"), (_cfg.Buffs[10420310].Type, _cfg.Buffs[10420310].Value, _cfg.Buffs[10420310].ValueBase));
    }

    [Theory]
    [InlineData(ShieldBases.Atk, 300)]       // 1000 ATK × 30%
    [InlineData(ShieldBases.MaxHp, 15000)]   // 50 000 Max HP × 30%
    [InlineData(ShieldBases.Damage, 300)]    // 1000 damage dealt × 30%
    public void SelfShield_ValueComesFromItsBase(string basis, long expected)
    {
        var t = TestConfigs.LoadTables();
        t.SetCrit(0, 15000);
        t.AddSkill(Normal, SkillTypes.Normal, 0.0);
        var a = t.AddSkill(Active, SkillTypes.Active, 1.0);
        a.Cooldown = 9;
        t.Buffs.Add(new BuffConfig { Id = 990801, Name = "S", Type = BuffTypes.Shield, Duration = 1, StackMax = 1, Value = 3000, ValueBase = basis });
        a.SelfBuffIds.Add(990801);
        t.AddHero(990900, 50000, 1000, 0, 100, Normal, Active);
        // Attacker hits (DEF 0) for exactly ATK = 1000; the enemy then hits the shielded attacker for 2000.
        var e = t.AddSkill(990106, SkillTypes.Normal, 2.0);
        t.AddHero(990960, 1000000, 1000, 0, 1, 990106);
        var r = Run(t, 990900, new[] { 990960 });
        var cast = FirstCast(r, Active);
        Assert.Equal(new[] { 990801 }, cast.SelfBuffs);
        Assert.Equal(1000, cast.Targets[0].Damage);
        var hitBack = r.Events.First(x => x.Type == BattleEventTypes.CastSkill && x.ActorUid == 101);
        Assert.Equal(2000 - Math.Min(2000, expected), hitBack.Targets[0].Damage);
    }

    [Fact]
    public void SelfStun_SkipsTheCastersNextTurnOnly()
    {
        var t = TestConfigs.LoadTables();
        t.SetCrit(0, 15000);
        t.AddSkill(Normal, SkillTypes.Normal, 0.0);
        var a = t.AddSkill(Active, SkillTypes.Active, 1.0);
        a.Cooldown = 9;
        t.Buffs.Add(new BuffConfig { Id = 990802, Name = "Stun", Type = BuffTypes.Cc, Duration = 1, StackMax = 1 });
        a.SelfBuffIds.Add(990802);
        t.AddHero(990900, 100000, 10, 0, 100, Normal, Active);
        var r = Run(t, 990900, Dummies(t, 1));
        var mine = r.Events.Where(x => x.ActorUid == 1 && (x.Type == BattleEventTypes.CastSkill || x.Type == BattleEventTypes.Controlled))
            .Select(x => (x.Round, x.Type)).Take(3).ToList();
        Assert.Equal(new[] { (1, BattleEventTypes.CastSkill), (2, BattleEventTypes.Controlled), (3, BattleEventTypes.CastSkill) }, mine);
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
