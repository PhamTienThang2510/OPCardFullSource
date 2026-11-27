using System;
using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Battle
{
    /// <summary>
    /// Deterministic battle simulation (docs/CONTRACT.md §3.1). Integer math only, no clock,
    /// no unordered iteration that affects output: the same config + setup + seed always
    /// yields the same report.
    /// </summary>
    public sealed class BattleEngine
    {
        public const int AllyTeam = 1;
        public const int EnemyTeam = 2;

        private readonly GameConfig _cfg;
        private readonly BattleRules _rules;

        private List<BattleUnit> _units;
        private List<BattleEvent> _events;
        private DeterministicRng _rng;
        private BattleUnit _actor;
        private int _round;

        public BattleEngine(GameConfig cfg)
        {
            _cfg = cfg;
            _rules = cfg.Battle;
        }

        public BattleReport Run(BattleSetup setup, ulong seed, string battleId)
        {
            if (setup.Allies.Count == 0) throw new ArgumentException("Battle needs at least one ally.");
            if (setup.Enemies.Count == 0) throw new ArgumentException("Battle needs at least one enemy.");

            _rng = new DeterministicRng(seed);
            _events = new List<BattleEvent>();
            _units = new List<BattleUnit>();
            foreach (var s in setup.Allies.OrderBy(x => x.Slot)) _units.Add(CreateUnit(s, AllyTeam));
            foreach (var s in setup.Enemies.OrderBy(x => x.Slot)) _units.Add(CreateUnit(s, EnemyTeam));

            var report = new BattleReport { BattleId = battleId, StageId = setup.StageId, Seed = seed };
            foreach (var u in _units) report.InitialUnits.Add(u.Snapshot());

            int? winner = null;
            for (_round = 1; _round <= _rules.MaxRounds && winner == null; _round++)
            {
                // Order is fixed at round start; units killed mid-round are skipped.
                var order = _units.Where(u => u.Alive)
                    .OrderByDescending(u => u.Spd)
                    .ThenBy(u => u.Team)
                    .ThenBy(u => u.Slot)
                    .ToList();

                foreach (var u in order)
                {
                    if (!u.Alive) continue;
                    TakeTurn(u);
                    winner = Winner();
                    if (winner != null) break;
                }
                report.Rounds = _round;
            }

            report.Win = winner == AllyTeam;
            int alliesLost = _units.Count(u => u.Team == AllyTeam && !u.Alive);
            report.Stars = !report.Win ? 0 : alliesLost == 0 ? 3 : alliesLost == 1 ? 2 : 1;
            report.Events = _events;
            return report;
        }

        private BattleUnit CreateUnit(BattleUnitSpec spec, int team)
        {
            if (!_cfg.Heroes.TryGetValue(spec.HeroId, out var hero))
                throw new ArgumentException($"Unknown hero {spec.HeroId}");
            var stats = StatCalculator.Compute(_cfg, hero, spec.Level, spec.Star, spec.BreakLv);
            return new BattleUnit
            {
                Uid = team == AllyTeam ? spec.Slot : 100 + spec.Slot,
                Team = team,
                Slot = spec.Slot,
                Hero = hero,
                Level = spec.Level,
                Star = spec.Star,
                MaxHp = stats.Hp,
                Hp = stats.Hp,
                BaseAtk = stats.Atk,
                BaseDef = stats.Def,
                BaseSpd = stats.Spd,
                BaseCritRate = stats.CritRate,
                BaseCritDmg = stats.CritDmg,
                Power = StatCalculator.Power(_cfg, stats),
            };
        }

        private int? Winner()
        {
            bool alliesAlive = _units.Any(u => u.Team == AllyTeam && u.Alive);
            bool enemiesAlive = _units.Any(u => u.Team == EnemyTeam && u.Alive);
            if (!enemiesAlive) return AllyTeam;
            if (!alliesAlive) return EnemyTeam;
            return null;
        }

        private void TakeTurn(BattleUnit u)
        {
            _actor = u;

            // 1. TickStartBuffs: DoT / HoT
            foreach (var b in u.Buffs.ToList())
            {
                if (b.Config.Type == BuffTypes.Dot)
                {
                    long dmg = (long)b.SourceAtk * b.Config.Value / 10000 * b.Stacks;
                    u.Hp = Math.Max(0, u.Hp - dmg);
                    Emit(new BattleEvent { ActorUid = u.Uid, Type = BattleEventTypes.BuffTick, BuffId = b.Config.Id, Damage = dmg, Heal = 0, HpAfter = u.Hp });
                    if (!u.Alive) { Kill(u); return; }
                }
                else if (b.Config.Type == BuffTypes.Hot)
                {
                    long heal = Math.Min(u.MaxHp * b.Config.Value / 10000 * b.Stacks, u.MaxHp - u.Hp);
                    u.Hp += heal;
                    Emit(new BattleEvent { ActorUid = u.Uid, Type = BattleEventTypes.BuffTick, BuffId = b.Config.Id, Damage = 0, Heal = heal, HpAfter = u.Hp });
                }
            }

            // 2. Cooldowns tick down at the start of the owner's turn.
            foreach (var key in u.Cooldowns.Keys.ToList())
                if (u.Cooldowns[key] > 0) u.Cooldowns[key]--;

            // 3. CheckControl
            var cc = u.Buffs.FirstOrDefault(b => b.Config.Type == BuffTypes.Cc);
            if (cc != null)
            {
                Emit(new BattleEvent { ActorUid = u.Uid, Type = BattleEventTypes.Controlled, BuffId = cc.Config.Id });
                TickEndBuffs(u);
                return;
            }

            // 4. SelectSkill, 5. SelectTargets
            var skill = SelectSkill(u);
            var targets = SelectTargets(u, skill.TargetRule);
            bool targetsAllies = TargetRules.TargetsAllies(skill.TargetRule);

            // 6. CalcDamage
            long coeffBp = (long)Math.Round(skill.DmgCoeff * 10000, MidpointRounding.AwayFromZero);
            var entries = new List<BattleTarget>();
            var newlyDead = new List<BattleUnit>();
            foreach (var t in targets)
            {
                var entry = new BattleTarget { TargetUid = t.Uid };
                if (coeffBp > 0 && t.Team != u.Team)
                {
                    long def = t.Def;
                    long dmg = (long)u.Atk * coeffBp * _rules.DefBase / (10000L * (_rules.DefBase + def * _rules.DefFactor));
                    if (_rng.Next(10000) < u.CritRate)
                    {
                        entry.IsCrit = true;
                        dmg = dmg * u.CritDmg / 10000;
                    }
                    dmg = Math.Max(1, dmg);
                    dmg = AbsorbWithShields(t, dmg);
                    t.Hp = Math.Max(0, t.Hp - dmg);
                    entry.Damage = dmg;
                    if (t.Alive) t.Rage = Math.Min(_rules.MaxRage, t.Rage + _rules.RageOnHit);
                    else newlyDead.Add(t);
                }
                entries.Add(entry);
            }

            // 7. ApplyBuffs
            var selfBuffs = new List<int>();
            foreach (var buffId in skill.BuffIds)
            {
                var bc = _cfg.Buffs[buffId];
                if (BuffTypes.IsPositive(bc.Type))
                {
                    if (targetsAllies)
                    {
                        for (int i = 0; i < targets.Count; i++)
                            if (targets[i].Alive) { ApplyBuff(targets[i], bc, u); entries[i].AppliedBuffs.Add(buffId); }
                    }
                    else
                    {
                        ApplyBuff(u, bc, u);
                        selfBuffs.Add(buffId);
                    }
                }
                else
                {
                    for (int i = 0; i < targets.Count; i++)
                        if (targets[i].Alive && targets[i].Team != u.Team) { ApplyBuff(targets[i], bc, u); entries[i].AppliedBuffs.Add(buffId); }
                }
            }

            // Rage for the caster
            if (skill.Type == SkillTypes.Active)
            {
                u.Rage = Math.Max(0, u.Rage - skill.RageCost);
                u.Cooldowns[skill.Id] = skill.Cooldown;
            }
            else
            {
                u.Rage = Math.Min(_rules.MaxRage, u.Rage + _rules.RageOnAttack);
            }

            for (int i = 0; i < targets.Count; i++)
            {
                entries[i].HpAfter = targets[i].Hp;
                entries[i].RageAfter = targets[i].Rage;
            }

            Emit(new BattleEvent
            {
                ActorUid = u.Uid,
                Type = BattleEventTypes.CastSkill,
                SkillId = skill.Id,
                ActorRageAfter = u.Rage,
                SelfBuffs = selfBuffs,
                Targets = entries,
            });

            // 8. CheckDeath
            foreach (var d in newlyDead) Kill(d);

            // 9. TickEndBuffs
            if (u.Alive) TickEndBuffs(u);
        }

        private SkillConfig SelectSkill(BattleUnit u)
        {
            SkillConfig normal = null;
            foreach (var sid in u.Hero.SkillIds)
            {
                var s = _cfg.Skills[sid];
                if (s.Type == SkillTypes.Active)
                {
                    u.Cooldowns.TryGetValue(s.Id, out int cd);
                    if (cd == 0 && u.Rage >= s.RageCost) return s;
                }
                else if (s.Type == SkillTypes.Normal && normal == null)
                {
                    normal = s;
                }
            }
            return normal;
        }

        private List<BattleUnit> SelectTargets(BattleUnit u, string rule)
        {
            var enemies = _units.Where(x => x.Team != u.Team && x.Alive).OrderBy(x => x.Slot);
            switch (rule)
            {
                case TargetRules.FrontSingle: return enemies.Take(1).ToList();
                case TargetRules.AllEnemies: return enemies.ToList();
                case TargetRules.AllAllies: return _units.Where(x => x.Team == u.Team && x.Alive).OrderBy(x => x.Slot).ToList();
                case TargetRules.Self: return new List<BattleUnit> { u };
                default: throw new InvalidOperationException($"Unknown targetRule {rule}");
            }
        }

        private void ApplyBuff(BattleUnit target, BuffConfig bc, BattleUnit source)
        {
            var existing = target.Buffs.FirstOrDefault(b => b.Config.Id == bc.Id);
            if (existing == null)
            {
                existing = new ActiveBuff { Config = bc, Stacks = 1 };
                target.Buffs.Add(existing);
            }
            else
            {
                existing.Stacks = Math.Min(existing.Stacks + 1, bc.StackMax);
            }
            existing.Remaining = bc.Duration;
            existing.SourceAtk = source.Atk;
            existing.Fresh = target == _actor;
            if (bc.Type == BuffTypes.Shield) existing.ShieldLeft = (long)source.Atk * bc.Value / 10000;
        }

        private static long AbsorbWithShields(BattleUnit t, long dmg)
        {
            foreach (var s in t.Buffs)
            {
                if (dmg == 0) break;
                if (s.Config.Type != BuffTypes.Shield || s.ShieldLeft <= 0) continue;
                long absorbed = Math.Min(s.ShieldLeft, dmg);
                s.ShieldLeft -= absorbed;
                dmg -= absorbed;
            }
            return dmg;
        }

        private void TickEndBuffs(BattleUnit u)
        {
            foreach (var b in u.Buffs.ToList())
            {
                if (b.Fresh) { b.Fresh = false; continue; }
                b.Remaining--;
                if (b.Remaining <= 0)
                {
                    u.Buffs.Remove(b);
                    Emit(new BattleEvent { ActorUid = u.Uid, Type = BattleEventTypes.BuffExpire, BuffId = b.Config.Id });
                }
            }
        }

        private void Kill(BattleUnit u)
        {
            u.Hp = 0;
            u.Buffs.Clear();
            Emit(new BattleEvent { ActorUid = u.Uid, Type = BattleEventTypes.Death });
        }

        private void Emit(BattleEvent e)
        {
            e.Round = _round;
            _events.Add(e);
        }

        private sealed class ActiveBuff
        {
            public BuffConfig Config;
            public int Stacks;
            public int Remaining;
            public int SourceAtk;
            public bool Fresh;
            public long ShieldLeft;
        }

        private sealed class BattleUnit
        {
            public int Uid, Team, Slot, Level, Star;
            public HeroConfig Hero;
            public long MaxHp, Hp, Power;
            public int BaseAtk, BaseDef, BaseSpd, BaseCritRate, BaseCritDmg;
            public int Rage;
            public readonly Dictionary<int, int> Cooldowns = new Dictionary<int, int>();
            public readonly List<ActiveBuff> Buffs = new List<ActiveBuff>();

            public bool Alive => Hp > 0;
            public int Atk => Modded(BaseAtk, AttrIds.Atk);
            public int Def => Modded(BaseDef, AttrIds.Def);
            public int Spd => Modded(BaseSpd, AttrIds.Spd);
            public int CritRate => Modded(BaseCritRate, AttrIds.CritRate);
            public int CritDmg => Modded(BaseCritDmg, AttrIds.CritDmg);

            private int Modded(int baseValue, int attrId)
            {
                long bonus = 0;
                foreach (var b in Buffs)
                    foreach (var m in b.Config.StatMods)
                        if (m.AttrId == attrId) bonus += (long)baseValue * m.Percent * b.Stacks / 10000;
                return (int)Math.Max(0, baseValue + bonus);
            }

            public BattleUnitInfo Snapshot() => new BattleUnitInfo
            {
                Uid = Uid, Team = Team, Slot = Slot, HeroId = Hero.Id, Level = Level, Star = Star,
                MaxHp = MaxHp, Atk = BaseAtk, Def = BaseDef, Spd = BaseSpd,
                CritRate = BaseCritRate, CritDmg = BaseCritDmg, Power = Power,
            };
        }
    }
}
