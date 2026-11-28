using System;
using System.Collections.Generic;
using GameProto.Core.Config;

namespace GameProto.Core.Rules
{
    public class HeroStats
    {
        public long Hp { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int Spd { get; set; }
        public int CritRate { get; set; } // bp
        public int CritDmg { get; set; }  // bp
        public int Dodge { get; set; }    // bp

        public long Get(int attrId)
        {
            switch (attrId)
            {
                case AttrIds.Hp: return Hp;
                case AttrIds.Atk: return Atk;
                case AttrIds.Def: return Def;
                case AttrIds.Spd: return Spd;
                case AttrIds.CritRate: return CritRate;
                case AttrIds.CritDmg: return CritDmg;
                case AttrIds.Dodge: return Dodge;
                default: return 0;
            }
        }
    }

    /// <summary>CONTRACT.md §4.1 — integer-only so server and client agree exactly.</summary>
    public static class StatCalculator
    {
        /// <param name="equipIds">Config ids of the equipment worn (flat bonuses), or null.</param>
        /// <param name="libStep">Liberation steps done (CONTRACT §4.1).</param>
        public static HeroStats Compute(GameConfig cfg, HeroConfig hero, int level, int star, int breakLv, IEnumerable<int> equipIds = null, int libStep = 0)
        {
            var p = cfg.Progression;
            long starBp = p.StarMultipliers[Clamp(star - 1, p.StarMultipliers.Count)];
            long breakBp = p.BreakMultipliers[Clamp(breakLv, p.BreakMultipliers.Count)];
            int lv = Math.Max(1, level);
            var lib = ProgressionRules.LiberationBonus(p, libStep);

            // (Base x 10000 + Growth x GrowthBp x (Level - 1)) x Star x Break / 10000^3: equals the old formula when GrowthBp = 10000.
            long Final(int baseStat, int growth, long growthBp, int attrId, int libFlat) =>
                ((long)baseStat * 10000 + growth * growthBp * (lv - 1)) * starBp * breakBp / 1_000_000_000_000L + cfg.StartValue(attrId) + libFlat;

            var s = new HeroStats
            {
                Hp = Final(hero.BaseStats.Hp, hero.GrowthStats.Hp, lib.HpGrowthBp, AttrIds.Hp, lib.Hp),
                Atk = (int)Final(hero.BaseStats.Atk, hero.GrowthStats.Atk, lib.AtkGrowthBp, AttrIds.Atk, lib.Atk),
                Def = (int)Final(hero.BaseStats.Def, hero.GrowthStats.Def, 10000, AttrIds.Def, lib.Def),
                Spd = (int)Final(hero.BaseStats.Spd, hero.GrowthStats.Spd, 10000, AttrIds.Spd, lib.Spd),
                CritRate = cfg.StartValue(AttrIds.CritRate),
                CritDmg = cfg.StartValue(AttrIds.CritDmg),
                Dodge = cfg.StartValue(AttrIds.Dodge),
            };
            if (equipIds != null) AddEquipment(cfg, s, equipIds);
            ApplyAlwaysPassives(cfg, hero, s);
            return s;
        }

        private static void AddEquipment(GameConfig cfg, HeroStats s, IEnumerable<int> equipIds)
        {
            foreach (var id in equipIds)
            {
                if (!cfg.Equips.TryGetValue(id, out var eq)) continue;
                foreach (var st in eq.Stats)
                {
                    switch (st.AttrId)
                    {
                        case AttrIds.Hp: s.Hp += st.Value; break;
                        case AttrIds.Atk: s.Atk += st.Value; break;
                        case AttrIds.Def: s.Def += st.Value; break;
                        case AttrIds.Spd: s.Spd += st.Value; break;
                        case AttrIds.CritRate: s.CritRate += st.Value; break;
                        case AttrIds.CritDmg: s.CritDmg += st.Value; break;
                        case AttrIds.Dodge: s.Dodge += st.Value; break;
                    }
                }
            }
        }

        /// <summary>CONTRACT §4.1: passive "always" statBonuses of the hero, percent ones taken from the value before any of them.</summary>
        private static void ApplyAlwaysPassives(GameConfig cfg, HeroConfig hero, HeroStats stats)
        {
            var calc = new HeroStats
            {
                Hp = stats.Hp, Atk = stats.Atk, Def = stats.Def, Spd = stats.Spd,
                CritRate = stats.CritRate, CritDmg = stats.CritDmg, Dodge = stats.Dodge,
            };
            foreach (var sid in hero.SkillIds)
            {
                if (!cfg.Skills.TryGetValue(sid, out var sk)) continue;
                if (sk.Type != SkillTypes.Passive || sk.Trigger != SkillTriggers.Always) continue;
                foreach (var b in sk.StatBonuses)
                {
                    long add = b.Percent ? calc.Get(b.AttrId) * b.Value / 10000 : b.Value;
                    switch (b.AttrId)
                    {
                        case AttrIds.Hp: stats.Hp += add; break;
                        case AttrIds.Atk: stats.Atk += (int)add; break;
                        case AttrIds.Def: stats.Def += (int)add; break;
                        case AttrIds.Spd: stats.Spd += (int)add; break;
                        case AttrIds.CritRate: stats.CritRate += (int)add; break;
                        case AttrIds.CritDmg: stats.CritDmg += (int)add; break;
                        case AttrIds.Dodge: stats.Dodge += (int)add; break;
                    }
                }
            }
        }

        /// <summary>Power = floor(Σ flat × weight + Σ (percent / 100) × weight); weights taken to 2 decimals.</summary>
        public static long Power(GameConfig cfg, HeroStats stats)
        {
            long total = 0; // in units of 1/10000 power
            foreach (var a in cfg.Attributes)
            {
                long w100 = (long)Math.Round(a.PowerWeight * 100, MidpointRounding.AwayFromZero);
                long v = stats.Get(a.Id);
                total += a.IsPercent ? v * w100 : v * w100 * 100;
            }
            return total / 10000;
        }

        private static int Clamp(int idx, int count) => idx < 0 ? 0 : (idx >= count ? count - 1 : idx);
    }
}
