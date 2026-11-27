using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>M7: element counters, dodge, buff chance / crowd control and passive skills (CONTRACT §3.1).</summary>
public class CombatDepthTests
{
    private const int Noop = 990001;   // normal, no damage
    private const int Hit = 990002;    // normal, 1.0x front_single

    private static Tables NewTables()
    {
        var t = TestConfigs.LoadTables();
        t.SetCrit(0, 15000);
        t.AddSkill(Noop, SkillTypes.Normal, 0.0);
        t.AddSkill(Hit, SkillTypes.Normal, 1.0);
        return t;
    }

    private static BattleReport Run(Tables t, int[] allies, int[] enemies, ulong seed = 1, List<int>? allyEquips = null, List<int>? enemyEquips = null)
    {
        var setup = new BattleSetup { StageId = 0 };
        for (int i = 0; i < allies.Length; i++) setup.Allies.Add(new BattleUnitSpec { Slot = i + 1, HeroId = allies[i], EquipIds = allyEquips ?? [] });
        for (int i = 0; i < enemies.Length; i++) setup.Enemies.Add(new BattleUnitSpec { Slot = i + 1, HeroId = enemies[i], EquipIds = enemyEquips ?? [] });
        return new BattleEngine(t.Build()).Run(setup, seed, "test");
    }

    private static IEnumerable<BattleEvent> Casts(BattleReport r, int uid) =>
        r.Events.Where(e => e.Type == BattleEventTypes.CastSkill && e.ActorUid == uid);

    private static void AddEquip(Tables t, int id, int attrId, int value) =>
        t.Equips.Add(new EquipConfig { Id = id, Name = $"Eq{id}", Slot = EquipSlots.Accessory, Rarity = 3, Stats = [new EquipStat { AttrId = attrId, Value = value }] });

    // ---------- Elements ----------

    [Theory]
    [InlineData("Water", "Flame", 961)]  // 769 * 1.25
    [InlineData("Flame", "Water", 615)]  // 769 * 0.80
    [InlineData("Iron", "Iron", 769)]    // no entry → neutral
    public void ElementMultiplier_ScalesDamage(string attacker, string defender, long expected)
    {
        var t = NewTables();
        t.AddHero(9001, 1_000_000, 1000, 0, 200, Hit).Element = attacker;
        t.AddHero(9002, 1_000_000, 0, 100, 100, Noop).Element = defender;
        Assert.Equal(expected, Casts(Run(t, [9001], [9002]), 1).First().Targets![0].Damage);
    }

    [Fact]
    public void ElementMultipliers_FormACycle_InRealConfig()
    {
        var cfg = TestConfigs.Real();
        var m = cfg.Battle.ElementMultipliers.ToDictionary(x => x.Attacker + ">" + x.Defender, x => x.Bp);
        Assert.True(m["Water>Flame"] > 10000 && m["Flame>Iron"] > 10000 && m["Iron>Water"] > 10000);
        Assert.True(m["Flame>Water"] < 10000 && m["Iron>Flame"] < 10000 && m["Water>Iron"] < 10000);
    }

    // ---------- Dodge ----------

    [Fact]
    public void Dodge_FullDodgeAvoidsDamageRageAndDebuffs()
    {
        var t = NewTables();
        t.Buffs.Add(new BuffConfig { Id = 990101, Name = "Slow", Type = BuffTypes.Debuff, Duration = 2, StackMax = 1, StatMods = [new StatMod { AttrId = AttrIds.Spd, Percent = -5000 }] });
        t.AddSkill(990003, SkillTypes.Normal, 1.0, TargetRules.FrontSingle, 0, 0, 990101);
        AddEquip(t, 990201, AttrIds.Dodge, 10000);
        t.AddHero(9001, 1_000_000, 1000, 0, 200, 990003);
        t.AddHero(9002, 1_000_000, 0, 100, 100, Noop);
        var r = Run(t, [9001], [9002], enemyEquips: [990201]);

        Assert.Equal(10000, r.InitialUnits.Single(u => u.Uid == 101).Dodge);
        Assert.All(Casts(r, 1), e =>
        {
            var hit = e.Targets![0];
            Assert.True(hit.IsDodge);
            Assert.Equal(0, hit.Damage);
            Assert.Equal(0, hit.RageAfter % 25); // only its own +25 per attack, never +10 from being hit
            Assert.Empty(hit.AppliedBuffs);
            Assert.Equal(1_000_000, hit.HpAfter);
        });
    }

    [Fact]
    public void Dodge_IsPartial_AndSurfacesInStatsAndPower()
    {
        var t = NewTables();
        AddEquip(t, 990201, AttrIds.Dodge, 5000);
        t.AddHero(9001, 1_000_000, 1000, 0, 200, Hit);
        t.AddHero(9002, 1_000_000, 0, 100, 100, Noop);
        var cfg = t.Build();
        var plain = StatCalculator.Compute(cfg, cfg.Heroes[9002], 1, 1, 0);
        var dodgy = StatCalculator.Compute(cfg, cfg.Heroes[9002], 1, 1, 0, [990201]);
        Assert.Equal(0, plain.Dodge);
        Assert.Equal(5000, dodgy.Dodge);
        Assert.True(StatCalculator.Power(cfg, dodgy) > StatCalculator.Power(cfg, plain));

        var hits = Casts(Run(t, [9001], [9002], 7, enemyEquips: [990201]), 1).Select(e => e.Targets![0]).ToList();
        Assert.Contains(hits, h => h.IsDodge);
        Assert.Contains(hits, h => !h.IsDodge && h.Damage > 0);
    }

    [Fact]
    public void NoDodgeAndNoChance_ConsumeNoRng_SoOldBattlesStayIdentical()
    {
        // Same battle with the Dodge attribute removed from the table must give a byte-identical report.
        var t1 = NewTables();
        t1.SetCrit(3000, 15000);
        t1.AddHero(9001, 50_000, 1000, 0, 200, Hit);
        t1.AddHero(9002, 50_000, 900, 100, 100, Hit);
        var t2 = NewTables();
        t2.SetCrit(3000, 15000);
        t2.Attributes.RemoveAll(a => a.Id == AttrIds.Dodge);
        t2.Equips.RemoveAll(e => e.Stats.Any(x => x.AttrId == AttrIds.Dodge));
        foreach (var st in t2.Stages) st.EquipDrops.RemoveAll(d => t2.Equips.All(e => e.Id != d.EquipId));
        t2.AddHero(9001, 50_000, 1000, 0, 200, Hit);
        t2.AddHero(9002, 50_000, 900, 100, 100, Hit);
        var a = Run(t1, [9001], [9002], 99);
        var b = Run(t2, [9001], [9002], 99);
        Assert.Equal(BattleDigest.Sha256(a), BattleDigest.Sha256(b));
    }

    // ---------- Buff chance / crowd control ----------

    [Fact]
    public void Stun_WithFullChance_SkipsExactlyOneTurn()
    {
        var t = NewTables();
        t.Buffs.Add(new BuffConfig { Id = 990102, Name = "Stun", Type = BuffTypes.Cc, Duration = 1, StackMax = 1 });
        t.AddSkill(990004, SkillTypes.Active, 0.5, TargetRules.FrontSingle, 0, 3, 990102); // free stun, cd 3
        t.AddHero(9001, 1_000_000, 100, 0, 200, Noop, 990004);
        t.AddHero(9002, 1_000_000, 100, 0, 100, Noop);
        var r = Run(t, [9001], [9002]);

        // Round 1: ally stuns, enemy is controlled. Round 2: stun expired, enemy acts.
        var enemyR1 = r.Events.Where(e => e.Round == 1 && e.ActorUid == 101).Select(e => e.Type).ToList();
        Assert.Equal([BattleEventTypes.Controlled, BattleEventTypes.BuffExpire], enemyR1);
        Assert.Contains(r.Events, e => e.Round == 2 && e.ActorUid == 101 && e.Type == BattleEventTypes.CastSkill);
    }

    [Fact]
    public void BuffChance_LandsSometimes()
    {
        var t = NewTables();
        t.Buffs.Add(new BuffConfig { Id = 990102, Name = "Stun", Type = BuffTypes.Cc, Duration = 1, StackMax = 1, Chance = 5000 });
        t.AddSkill(990005, SkillTypes.Normal, 0.1, TargetRules.FrontSingle, 0, 0, 990102);
        t.AddHero(9001, 1_000_000, 100, 0, 200, 990005);
        t.AddHero(9002, 1_000_000, 100, 0, 100, Noop);
        var hits = Casts(Run(t, [9001], [9002], 3), 1).Select(e => e.Targets![0]).ToList();
        Assert.Contains(hits, h => h.AppliedBuffs.Count == 1);
        Assert.Contains(hits, h => h.AppliedBuffs.Count == 0);
    }

    [Fact]
    public void Freeze_InRealConfig_IsCrowdControlThatLowersDef()
    {
        var cfg = TestConfigs.Real();
        var freeze = cfg.Buffs[205];
        Assert.Equal(BuffTypes.Cc, freeze.Type);
        Assert.Contains(freeze.StatMods, m => m.AttrId == AttrIds.Def && m.Percent < 0);
        Assert.Equal(BuffTypes.Cc, cfg.Buffs[204].Type);
    }

    // ---------- Passives ----------

    [Fact]
    public void BattleStartPassive_FiresBeforeAnyTurn_WithoutCostingRage()
    {
        var t = NewTables();
        t.AddSkill(990006, SkillTypes.Passive, 0.0, TargetRules.AllAllies, 0, 0, 201).Trigger = SkillTriggers.BattleStart;
        t.AddHero(9001, 1_000_000, 100, 100, 100, Hit, 990006);
        t.AddHero(9002, 1_000_000, 100, 0, 100, Noop);
        t.AddHero(9003, 1_000_000, 1000, 0, 200, Hit);
        var r = Run(t, [9001, 9002], [9003]);

        var first = r.Events[0];
        Assert.Equal(BattleEventTypes.Passive, first.Type);
        Assert.Equal(1, first.ActorUid);
        Assert.Equal(990006, first.SkillId);
        Assert.Equal(0, first.ActorRageAfter);
        Assert.Equal([1, 2], first.Targets!.Select(x => x.TargetUid));
        Assert.All(first.Targets!, x => Assert.Equal([201], x.AppliedBuffs));
        Assert.Single(r.Events, e => e.Type == BattleEventTypes.Passive);

        // Defense Up from the passive reduces the enemy's first hit on slot 1.
        var enemyHit = Casts(r, 101).First().Targets![0];
        Assert.Equal(727, enemyHit.Damage); // DEF 100 +25% = 125 → 1000 * 1000 / (1000 + 125*3); plain would be 769
    }

    [Fact]
    public void HpBelowPassive_FiresOnceWhenThresholdCrossed()
    {
        var t = NewTables();
        var shieldSkill = t.AddSkill(990007, SkillTypes.Passive, 0.0, TargetRules.Self, 0, 0, 206);
        shieldSkill.Trigger = SkillTriggers.HpBelow;
        shieldSkill.TriggerValue = 5000;
        t.AddHero(9001, 10_000, 1000, 0, 200, Hit);              // ally hits 1000 per turn
        t.AddHero(9002, 10_000, 1000, 0, 100, Noop, 990007);     // enemy drops under 50% after 6 hits
        var r = Run(t, [9001], [9002]);

        var passives = r.Events.Where(e => e.Type == BattleEventTypes.Passive).ToList();
        var p = Assert.Single(passives);
        Assert.Equal(101, p.ActorUid);
        Assert.Equal([206], p.Targets!.Single().AppliedBuffs);

        // It fires right after the hit that crossed the threshold.
        int idx = r.Events.IndexOf(p);
        var trigger = r.Events[idx - 1];
        Assert.Equal(BattleEventTypes.CastSkill, trigger.Type);
        Assert.True(trigger.Targets![0].HpAfter * 10000 < 10_000L * 5000);
        Assert.True(r.Events.Take(idx - 1).Where(e => e.Type == BattleEventTypes.CastSkill && e.ActorUid == 1)
            .All(e => e.Targets![0].HpAfter * 10000 >= 10_000L * 5000));

        // The shield (200% of the enemy's 1000 ATK) absorbs the next hit completely (it expires at the end of the enemy's next turn).
        var after = r.Events.Skip(idx + 1).Where(e => e.Type == BattleEventTypes.CastSkill && e.ActorUid == 1).Take(1).ToList();
        Assert.Single(after);
        Assert.All(after, e => Assert.Equal(0, e.Targets![0].Damage));
    }

    [Fact]
    public void Passives_NeverPickedAsTurnSkill()
    {
        var t = NewTables();
        var big = t.AddSkill(990008, SkillTypes.Passive, 9.0, TargetRules.AllEnemies);
        big.Trigger = SkillTriggers.HpBelow;
        big.TriggerValue = 1;
        t.AddHero(9001, 1_000_000, 100, 0, 200, 990008, Noop);
        t.AddHero(9002, 1_000_000, 100, 0, 100, Noop);
        var r = Run(t, [9001], [9002]);
        Assert.All(Casts(r, 1), e => Assert.Equal(Noop, e.SkillId));
        Assert.DoesNotContain(r.Events, e => e.Type == BattleEventTypes.Passive);
    }

    // ---------- Validation ----------

    [Fact]
    public void Validation_RejectsBadTriggersChancesAndElementPairs()
    {
        var t = TestConfigs.LoadTables();
        t.Skills.Add(new SkillConfig { Id = 990010, Name = "x", Type = SkillTypes.Passive, TargetRule = TargetRules.Self });
        t.Skills.Add(new SkillConfig { Id = 990011, Name = "y", Type = SkillTypes.Passive, TargetRule = TargetRules.Self, Trigger = SkillTriggers.HpBelow, TriggerValue = 0 });
        t.Skills.Add(new SkillConfig { Id = 990012, Name = "z", Type = SkillTypes.Normal, TargetRule = TargetRules.Self, Trigger = SkillTriggers.BattleStart });
        t.Buffs.Add(new BuffConfig { Id = 990103, Name = "b", Type = BuffTypes.Cc, Duration = 1, StackMax = 1, Chance = 0 });
        t.Progression.Battle.ElementMultipliers.Add(new ElementMultiplier { Attacker = "Water", Defender = "Flame", Bp = 0 });

        var ex = Assert.Throws<ConfigException>(() => t.Build());
        Assert.Contains(ex.Errors, e => e.Contains("990010") && e.Contains("trigger"));
        Assert.Contains(ex.Errors, e => e.Contains("990011") && e.Contains("triggerValue"));
        Assert.Contains(ex.Errors, e => e.Contains("990012") && e.Contains("only passive"));
        Assert.Contains(ex.Errors, e => e.Contains("990103") && e.Contains("chance"));
        Assert.Contains(ex.Errors, e => e.Contains("duplicate element pair Water>Flame"));
        Assert.Contains(ex.Errors, e => e.Contains("Water>Flame must be >= 1"));
    }

    // ---------- Real chapter 1 ----------

    [Theory]
    [InlineData(1004)]
    [InlineData(1005)]
    [InlineData(1006)]
    public void NewHeroes_HaveAPassive(int heroId)
    {
        var cfg = TestConfigs.Real();
        Assert.Contains(cfg.Heroes[heroId].SkillIds, id => cfg.Skills[id].Type == SkillTypes.Passive);
    }

    [Fact]
    public void Chapter1_HasFiveStages_WithRisingDifficulty()
    {
        var cfg = TestConfigs.Real();
        var ch1 = cfg.StageList.Where(s => s.Chapter == 1).ToList();
        Assert.Equal(5, ch1.Count);
        var levels = ch1.Select(s => s.Enemies.Max(e => e.Level)).ToList();
        Assert.Equal(levels.OrderBy(x => x), levels);
    }
}
