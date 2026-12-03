using System.Text.Json;
using GameProto.Core.Battle;
using GameProto.Core.Config;

namespace GameProto.Core.Tests;

public class BattleEngineTests
{
    // Custom skill ids used by the focused scenarios below.
    private const int Noop = 990001;      // normal, no damage
    private const int Hit = 990002;       // normal, 1.0x front_single

    /// <summary>Real tables + crit disabled + two generic skills, so each test controls everything that matters.</summary>
    private static Tables NewTables()
    {
        var t = TestConfigs.LoadTables();
        t.SetCrit(0, 15000);
        t.AddSkill(Noop, SkillTypes.Normal, 0.0);
        t.AddSkill(Hit, SkillTypes.Normal, 1.0);
        return t;
    }

    private static BattleReport Run(Tables t, int[] allies, int[] enemies, ulong seed = 1)
    {
        var setup = new BattleSetup { StageId = 0 };
        for (int i = 0; i < allies.Length; i++) setup.Allies.Add(new BattleUnitSpec { Slot = i + 1, HeroId = allies[i] });
        for (int i = 0; i < enemies.Length; i++) setup.Enemies.Add(new BattleUnitSpec { Slot = i + 1, HeroId = enemies[i] });
        return new BattleEngine(t.Build()).Run(setup, seed, "test");
    }

    private static IEnumerable<BattleEvent> Casts(BattleReport r, int uid) =>
        r.Events.Where(e => e.Type == BattleEventTypes.CastSkill && e.ActorUid == uid);

    [Fact]
    public void TurnOrder_IsSpdDescending_TiesGoToTeam1ThenLowerSlot()
    {
        var t = NewTables();
        t.AddHero(9001, 1_000_000, 10, 0, 100, Noop);
        t.AddHero(9002, 1_000_000, 10, 0, 120, Noop);
        t.AddHero(9003, 1_000_000, 10, 0, 120, Noop);
        t.AddHero(9004, 1_000_000, 10, 0, 120, Noop);
        var r = Run(t, [9001, 9002], [9003, 9004]);

        var round1 = r.Events.Where(e => e.Round == 1 && e.Type == BattleEventTypes.CastSkill).Select(e => e.ActorUid).ToList();
        Assert.Equal([2, 101, 102, 1], round1);
    }

    [Fact]
    public void Damage_FollowsDefFormula_AndTargetGainsRageOnHit()
    {
        var t = NewTables();
        t.AddHero(9001, 1_000_000, 1000, 0, 200, Hit);
        t.AddHero(9002, 1_000_000, 0, 100, 100, Noop);
        var r = Run(t, [9001], [9002]);

        var hit = Casts(r, 1).First().Targets!.Single();
        Assert.Equal(101, hit.TargetUid);
        Assert.Equal(769, hit.Damage); // 1000 * 1000 / (1000 + 100*3) = 769.2
        Assert.False(hit.IsCrit);
        Assert.False(hit.IsDodge);
        Assert.Equal(1_000_000 - 769, hit.HpAfter);
        Assert.Equal(10, hit.RageAfter);
    }

    [Fact]
    public void Crit_AlwaysAt100Percent_NeverAt0()
    {
        var t = NewTables();
        t.SetCrit(10000, 15000);
        t.AddHero(9001, 1_000_000, 1000, 0, 200, Hit);
        t.AddHero(9002, 1_000_000, 0, 100, 100, Noop);
        var r = Run(t, [9001], [9002]);
        Assert.All(Casts(r, 1), e => Assert.True(e.Targets![0].IsCrit));
        Assert.Equal(1153, Casts(r, 1).First().Targets![0].Damage); // 769 * 1.5

        var t0 = NewTables();
        t0.AddHero(9001, 1_000_000, 1000, 0, 200, Hit);
        t0.AddHero(9002, 1_000_000, 0, 100, 100, Noop);
        Assert.All(Casts(Run(t0, [9001], [9002]), 1), e => Assert.False(e.Targets![0].IsCrit));
    }

    [Fact]
    public void Damage_IsAtLeastOne()
    {
        var t = NewTables();
        t.AddHero(9001, 1_000_000, 1, 0, 200, Hit);
        t.AddHero(9002, 1_000_000, 0, 10_000, 100, Noop);
        Assert.Equal(1, Casts(Run(t, [9001], [9002]), 1).First().Targets![0].Damage);
    }

    [Fact]
    public void Active_FiresWhenRageFull_ThenSpendsIt()
    {
        var t = NewTables();
        t.AddSkill(990010, SkillTypes.Active, 0.0, rageCost: 100, cooldown: 2);
        t.AddHero(9001, 1_000_000, 10, 0, 200, Noop, 990010);
        t.AddHero(9002, 1_000_000, 10, 0, 100, Noop);
        var casts = Casts(Run(t, [9001], [9002]), 1).ToList();

        Assert.Equal(15, casts.Count);
        Assert.Equal(new int?[] { Noop, Noop, Noop, Noop, 990010, Noop, Noop, Noop, Noop, 990010 }, casts.Take(10).Select(c => c.SkillId));
        Assert.Equal(new int?[] { 25, 50, 75, 100, 0 }, casts.Take(5).Select(c => c.ActorRageAfter));
    }

    [Fact]
    public void Cooldown_BlocksActive_EvenWithFullRage()
    {
        var t = NewTables();
        t.Progression.Battle.RageOnAttack = 100;
        t.AddSkill(990010, SkillTypes.Active, 0.0, rageCost: 100, cooldown: 3);
        t.AddHero(9001, 1_000_000, 10, 0, 200, Noop, 990010);
        t.AddHero(9002, 1_000_000, 10, 0, 100, Noop);
        var casts = Casts(Run(t, [9001], [9002]), 1).ToList();

        var activeTurns = casts.Select((c, i) => (c, turn: i + 1)).Where(x => x.c.SkillId == 990010).Select(x => x.turn);
        Assert.Equal([2, 5, 8, 11, 14], activeTurns);
    }

    [Fact]
    public void DefenseUp_ReducesDamageTaken_ThenExpiresOnSchedule()
    {
        var t = NewTables();
        t.AddSkill(990020, SkillTypes.Active, 0.0, rageCost: 0, cooldown: 99, buffIds: 201); // cast once only
        t.AddHero(9001, 1_000_000, 10, 100, 200, Noop, 990020);
        t.AddHero(9002, 1_000_000, 1000, 0, 100, Hit);
        var r = Run(t, [9001], [9002]);

        var first = Casts(r, 1).First();
        Assert.Equal(990020, first.SkillId);
        Assert.Equal([201], first.SelfBuffs!);

        long DamageTakenInRound(int round) => Casts(r, 101).Single(e => e.Round == round).Targets![0].Damage;
        Assert.Equal(727, DamageTakenInRound(1)); // DEF 100 * 1.25 = 125 → 1000*1000/1375
        Assert.Equal(727, DamageTakenInRound(2));
        var expire = Assert.Single(r.Events, e => e.Type == BattleEventTypes.BuffExpire && e.BuffId == 201);
        Assert.Equal(1, expire.ActorUid);
        Assert.Equal(3, expire.Round);            // applied turn 1 (fresh), ticks at end of turns 2 and 3
        Assert.Equal(769, DamageTakenInRound(3)); // enemy acts after the expiry in round 3
    }

    [Fact]
    public void Burn_TicksOnBearersTurn_AndStacksUpToThree()
    {
        var t = NewTables();
        t.AddSkill(990030, SkillTypes.Active, 0.0, rageCost: 0, cooldown: 0, buffIds: 202);
        t.AddHero(9001, 1_000_000, 1000, 0, 200, Noop, 990030);
        t.AddHero(9002, 1_000_000, 10, 0, 100, Noop);
        var r = Run(t, [9001], [9002]);

        Assert.Equal([202], Casts(r, 1).First().Targets![0].AppliedBuffs);
        var ticks = r.Events.Where(e => e.Type == BattleEventTypes.BuffTick && e.ActorUid == 101).Select(e => e.Damage).Take(5);
        Assert.Equal(new long?[] { 300, 600, 900, 900, 900 }, ticks); // 1000 ATK * 30% per stack, max 3
    }

    [Fact]
    public void Regeneration_HealsOnlyMissingHp_AndAppliesToAllAllies()
    {
        var t = NewTables();
        t.AddSkill(990040, SkillTypes.Active, 0.0, TargetRules.AllAllies, rageCost: 0, cooldown: 0, buffIds: 203);
        t.AddHero(9001, 10_000, 10, 0, 200, Noop, 990040);
        t.AddHero(9003, 10_000, 10, 0, 150, Noop);
        t.AddHero(9002, 1_000_000, 100, 0, 100, Hit);
        var r = Run(t, [9001, 9003], [9002]);

        var cast = Casts(r, 1).First();
        Assert.Equal([1, 2], cast.Targets!.Select(x => x.TargetUid));
        Assert.All(cast.Targets!, x => { Assert.Equal(0, x.Damage); Assert.Equal([203], x.AppliedBuffs); });

        // Round 1: enemy hits slot 1 for 100. Round 2: slot 1 regen heals 100 (not 800), back to max.
        var tick = r.Events.First(e => e.Type == BattleEventTypes.BuffTick && e.ActorUid == 1);
        Assert.Equal(2, tick.Round);
        Assert.Equal(100, tick.Heal);
        Assert.Equal(10_000, tick.HpAfter);
        Assert.All(r.Events.Where(e => e.Type == BattleEventTypes.BuffTick), e => Assert.True(e.HpAfter <= 10_000));
    }

    [Fact]
    public void Shield_AbsorbsDamageBeforeHp()
    {
        var t = NewTables();
        t.Buffs.Add(new BuffConfig { Id = 298, Name = "Barrier", Type = BuffTypes.Shield, Duration = 2, StackMax = 1, Value = 5000 });
        t.AddSkill(990050, SkillTypes.Active, 0.0, TargetRules.Self, rageCost: 0, cooldown: 9, buffIds: 298);
        t.AddHero(9001, 1_000_000, 1000, 0, 200, Noop, 990050);
        t.AddHero(9002, 1_000_000, 1000, 0, 100, Hit);
        var r = Run(t, [9001], [9002]);

        var hits = Casts(r, 101).Select(e => e.Targets![0].Damage).Take(2).ToList();
        Assert.Equal(500, hits[0]);  // 1000 damage, 500 absorbed by a 50%-ATK shield
        Assert.Equal(1000, hits[1]); // shield used up
    }

    [Fact]
    public void Control_SkipsTheTurn()
    {
        var t = NewTables();
        t.Buffs.Add(new BuffConfig { Id = 299, Name = "Stun", Type = BuffTypes.Cc, Duration = 1, StackMax = 1 });
        t.AddSkill(990060, SkillTypes.Active, 0.0, rageCost: 0, cooldown: 0, buffIds: 299);
        t.AddHero(9001, 1_000_000, 10, 0, 200, Noop, 990060);
        t.AddHero(9002, 1_000_000, 10, 0, 100, Noop);
        var r = Run(t, [9001], [9002]);

        Assert.Contains(r.Events, e => e.Round == 1 && e.ActorUid == 101 && e.Type == BattleEventTypes.Controlled && e.BuffId == 299);
        Assert.Empty(Casts(r, 101));
    }

    [Fact]
    public void DeadUnits_NeverAct()
    {
        var t = NewTables();
        t.AddHero(9001, 1_000_000, 100_000, 0, 200, Hit);
        t.AddHero(9002, 100, 10, 0, 150, Hit);
        t.AddHero(9003, 1_000_000, 10, 0, 100, Noop);
        var r = Run(t, [9001], [9002, 9003]);

        var death = Assert.Single(r.Events, e => e.Type == BattleEventTypes.Death && e.ActorUid == 101);
        Assert.Equal(1, death.Round);
        Assert.Empty(Casts(r, 101));
        Assert.Equal(0, Casts(r, 1).First().Targets![0].HpAfter);
        Assert.Equal(102, Casts(r, 1).Skip(1).First().Targets![0].TargetUid); // next swing goes to the new front
    }

    [Fact]
    public void Stalemate_EndsAtMaxRounds_AsLoss()
    {
        var t = NewTables();
        t.AddHero(9001, 1_000_000, 10, 0, 200, Noop);
        t.AddHero(9002, 1_000_000, 10, 0, 100, Noop);
        var r = Run(t, [9001], [9002]);

        Assert.False(r.Win);
        Assert.Equal(0, r.Stars);
        Assert.Equal(15, r.Rounds);
        Assert.Equal(15, r.Events.Max(e => e.Round));
    }

    [Fact]
    public void Stars_DropByOneForEachAllyLost()
    {
        var t = NewTables();
        t.AddHero(9001, 1_000_000, 100_000, 0, 200, Hit);
        t.AddHero(9002, 1, 10, 0, 50, Noop);
        t.AddHero(9003, 1000, 1000, 0, 100, Hit);

        var clean = Run(t, [9001], [9003]);
        Assert.True(clean.Win);
        Assert.Equal(3, clean.Stars);

        // Slot 1 is a 1-HP decoy that dies before the striker in slot 2 finishes the enemy.
        var t2 = NewTables();
        t2.AddHero(9001, 1_000_000, 100_000, 0, 10, Hit);
        t2.AddHero(9002, 1, 10, 0, 50, Noop);
        t2.AddHero(9003, 1000, 1000, 0, 100, Hit);
        var costly = Run(t2, [9002, 9001], [9003]);
        Assert.True(costly.Win);
        Assert.Equal(2, costly.Stars);
    }

    [Fact]
    public void Loss_WhenAllAlliesDie()
    {
        var t = NewTables();
        t.AddHero(9001, 100, 10, 0, 50, Noop);
        t.AddHero(9002, 1_000_000, 100_000, 0, 100, Hit);
        var r = Run(t, [9001], [9002]);
        Assert.False(r.Win);
        Assert.Equal(0, r.Stars);
        Assert.Equal(1, r.Rounds);
    }

    private static BattleReport RealStage(int stageId, int level, ulong seed)
    {
        var cfg = TestConfigs.Real();
        var allies = new[] { 1001, 1002, 1003 }.Select((h, i) => new BattleUnitSpec { Slot = i + 1, HeroId = h, Level = level, Star = 1 });
        return new BattleEngine(cfg).Run(BattleSetup.ForStage(cfg.Stages[stageId], allies), seed, "b_test");
    }

    [Fact]
    public void SameSeed_GivesIdenticalReport()
    {
        var a = JsonSerializer.Serialize(RealStage(101, 20, 12345));
        var b = JsonSerializer.Serialize(RealStage(101, 20, 12345));
        Assert.Equal(a, b);
    }

    [Fact]
    public void DifferentSeeds_CanChangeTheOutcome()
    {
        // attributes.json startValue of Crit/Dodge (102/104) is 0 (markdown chuẩn), nên tướng trần không mặc
        // đồ không còn nguồn ngẫu nhiên nào ở ải 101/lv5 -> gắn 2 món dev mang Crit (3003) và Dodge (3203) để
        // có nhánh né/chí mạng thật, đúng tinh thần test này (kết quả trận đổi theo seed).
        BattleReport RealStageWithCritAndDodge(ulong seed)
        {
            var cfg = TestConfigs.Real();
            var allies = new[] { 1001, 1002, 1003 }.Select((h, i) => new BattleUnitSpec
            {
                Slot = i + 1, HeroId = h, Level = 5, Star = 1, EquipIds = new List<int> { 3003, 3203 }
            });
            return new BattleEngine(cfg).Run(BattleSetup.ForStage(cfg.Stages[101], allies), seed, "b_test");
        }

        var reports = Enumerable.Range(1, 20).Select(s => RealStageWithCritAndDodge((ulong)s)).ToList();
        Assert.True(reports.Select(r => BattleDigest.Sha256(r)).Distinct().Count() > 1);
        Assert.Contains(reports, r => r.Events.Any(e => e.Targets != null && e.Targets.Any(t => t.IsCrit)));
    }

    [Theory]
    [InlineData(101, 1)]
    [InlineData(101, 20)]
    [InlineData(102, 10)]
    [InlineData(102, 40)]
    public void RealStages_ProduceWellFormedReports(int stageId, int level)
    {
        for (ulong seed = 1; seed <= 30; seed++)
        {
            var r = RealStage(stageId, level, seed);
            Assert.InRange(r.Rounds, 1, 15);
            if (r.Win) Assert.InRange(r.Stars, 1, 3); else Assert.Equal(0, r.Stars);
            Assert.Equal(3 + r.InitialUnits.Count(u => u.Team == 2), r.InitialUnits.Count);

            var dead = new HashSet<int>();
            foreach (var e in r.Events)
            {
                Assert.DoesNotContain(e.ActorUid, dead);
                if (e.Type == BattleEventTypes.Death) dead.Add(e.ActorUid);
                if (e.Targets != null) Assert.All(e.Targets, x => Assert.True(x.HpAfter >= 0));
            }
            bool enemiesWiped = r.InitialUnits.Where(u => u.Team == 2).All(u => dead.Contains(u.Uid));
            Assert.Equal(r.Win, enemiesWiped);
        }
    }

    [Fact]
    public void StrongTeam_ClearsStage101WithThreeStars()
    {
        var r = RealStage(101, 200, 7);
        Assert.True(r.Win);
        Assert.Equal(3, r.Stars);
    }
}
