using System;
using System.Collections.Generic;
using GameProto.Core.Config;

namespace GameProto.Core.Rules
{
    public static class ItemIds
    {
        public const int Gold = 1;
        public const int Gem = 2;
        public const int Stamina = 3;
        public const int ShardBase = 1000;
        /// <summary>Equipment reward ids start here, above every shard id (CONTRACT §4: heroId &lt; 999000).</summary>
        public const int EquipBase = 1000000;

        /// <summary>Reward item id that stands for one piece of equipment.</summary>
        public static int EquipItem(int equipId) => EquipBase + equipId;
        public static bool IsEquipItem(int itemId) => itemId > EquipBase && itemId < HeroBase;

        /// <summary>Reward item id that stands for one hero (CONTRACT §2.4).</summary>
        public const int HeroBase = 2000000;
        public static int HeroItem(int heroId) => HeroBase + heroId;
        public static bool IsHeroItem(int itemId) => itemId > HeroBase;

        /// <summary>Hero EXP material (markdown/hero_exp.md Exp column, after the original Hero EXP id 8005 -&gt; 8001 remap).</summary>
        public const int HeroExpMaterial = 8001;

        /// <summary>Ascension Crystal (markdown/breakthrough.md, hero_liberation.md: original id 1001, used as-is).</summary>
        public const int AscensionCrystal = 1001;

        public static int ShardOf(int heroId) => ShardBase + heroId;
        public static bool IsCurrency(int itemId) => itemId == Gold || itemId == Gem || itemId == Stamina;
    }

    /// <summary>Total effect of the liberation steps done (CONTRACT §4.1).</summary>
    public struct LiberationBonus
    {
        public int Hp, Atk, Def, Spd;
        public long HpGrowthBp, AtkGrowthBp;
    }

    public struct LevelUpPlan
    {
        public int NewLevel;
        /// <summary>Total materials for every level gained, by itemId ascending.</summary>
        public List<ItemStack> Costs;

        public long CostOf(int itemId)
        {
            long n = 0;
            if (Costs != null) foreach (var c in Costs) if (c.ItemId == itemId) n += c.Count;
            return n;
        }
    }

    public static class ProgressionRules
    {
        /// <summary>The breakId's ladder (markdown/breakthrough.md), or null when breakId has no table.</summary>
        public static List<BreakTableRow> BreakTable(ProgressionConfig p, int breakId) =>
            p.BreakTables != null && p.BreakTables.TryGetValue(breakId, out var rows) ? rows : null;

        /// <summary>The row <paramref name="breakLv"/> stands on in <paramref name="breakId"/>'s ladder, clamped to the last row.</summary>
        public static BreakTableRow BreakRow(ProgressionConfig p, int breakId, int breakLv)
        {
            var table = BreakTable(p, breakId);
            return table == null || table.Count == 0 ? null : table[Math.Max(0, Math.Min(breakLv, table.Count - 1))];
        }

        /// <summary>Max hero level allowed at <paramref name="breakLv"/> of <paramref name="breakId"/> (CONTRACT §2.3).</summary>
        public static int LevelCap(ProgressionConfig p, int breakId, int breakLv) =>
            BreakRow(p, breakId, breakLv)?.LevelCap ?? p.MaxLevel;

        public static int MaxBreak(ProgressionConfig p, int breakId) => Math.Max(0, (BreakTable(p, breakId)?.Count ?? 1) - 1);

        /// <summary>Cost of the next break, or null at the last break level.</summary>
        public static BreakCost NextBreakCost(ProgressionConfig p, int breakId, int breakLv)
        {
            var table = BreakTable(p, breakId);
            return table == null || breakLv < 0 || breakLv >= table.Count ? null : table[breakLv].Cost;
        }

        /// <summary>Cost to go from <paramref name="level"/> up by <paramref name="times"/> levels, capped by the break level's cap.</summary>
        public static LevelUpPlan PlanLevelUp(ProgressionConfig p, int level, int times, int breakId, int breakLv)
        {
            int target = Math.Max(level, Math.Min(LevelCap(p, breakId, breakLv), level + Math.Max(0, times)));
            var sum = new SortedDictionary<int, long>();
            for (int l = level; l < target; l++)
            {
                var row = ExpRow(p, l);
                sum.TryGetValue(ItemIds.HeroExpMaterial, out var exp);
                sum[ItemIds.HeroExpMaterial] = exp + row.Exp;
                foreach (var c in row.U_Consume)
                {
                    sum.TryGetValue((int)c[0], out var n);
                    sum[(int)c[0]] = n + c[1];
                }
            }
            var costs = new List<ItemStack>();
            foreach (var kv in sum) costs.Add(new ItemStack(kv.Key, kv.Value));
            return new LevelUpPlan { NewLevel = target, Costs = costs };
        }

        /// <summary>Number of paid liberation steps (the last row is the end).</summary>
        public static int MaxLibStep(ProgressionConfig p) =>
            p.Liberation == null || p.Liberation.Steps.Count == 0 ? 0 : p.Liberation.Steps.Count - 1;

        /// <summary>The row the hero stands on at <paramref name="libStep"/> (its cost is the next step), or null at the end.</summary>
        public static LiberationStep NextLiberation(ProgressionConfig p, int libStep) =>
            libStep < 0 || libStep >= MaxLibStep(p) ? null : p.Liberation.Steps[libStep];

        /// <summary>Flat bonuses (attributes.md ids 2..5) and growth bp after <paramref name="libStep"/> steps.</summary>
        public static LiberationBonus LiberationBonus(ProgressionConfig p, int libStep)
        {
            var b = new LiberationBonus { HpGrowthBp = 10000, AtkGrowthBp = 10000 };
            int n = Math.Min(libStep, MaxLibStep(p));
            for (int i = 0; i < n; i++)
            {
                var row = p.Liberation.Steps[i];
                if (row.RacialLifeMultiple > 0) b.HpGrowthBp += p.Liberation.GrowthBonusBp;
                if (row.RacialAttMultiple > 0) b.AtkGrowthBp += p.Liberation.GrowthBonusBp;
                foreach (var a in row.U_Attribute)
                {
                    if (a == null || a.Count != 2) continue;
                    switch (a[0])
                    {
                        case 2: b.Hp += a[1]; break;   // attributes.md: 2 HP, 3 ATK, 4 DEF, 5 SPD
                        case 3: b.Atk += a[1]; break;
                        case 4: b.Def += a[1]; break;
                        case 5: b.Spd += a[1]; break;
                    }
                }
            }
            return b;
        }

        /// <summary>Ascension Crystal and liberation-material cost of the step done from <paramref name="row"/> (u_Consume2 mapped by crystalItemId / shardItemId).</summary>
        public static (long Crystal, long Shards) LiberationCost(ProgressionConfig p, LiberationStep row)
        {
            long crystal = 0, shards = 0;
            foreach (var c in row.U_Consume2)
            {
                if (c == null || c.Count != 2) continue;
                if (c[0] == p.Liberation.CrystalItemId) crystal += c[1];
                else if (c[0] == p.Liberation.ShardItemId) shards += c[1];
            }
            return (crystal, shards);
        }

        /// <summary>The hero_exp row for <paramref name="level"/> (cost of level → level + 1).</summary>
        public static HeroExpRow ExpRow(ProgressionConfig p, int level)
        {
            foreach (var r in p.HeroExp) if (r.Level == level) return r;
            throw new InvalidOperationException($"progression.heroExp has no row for level {level}");
        }

        /// <summary>Shards needed to go from <paramref name="star"/> to star + 1; -1 when already at max star.</summary>
        public static int StarUpShardCost(ProgressionConfig p, int star)
        {
            if (star >= p.MaxStar) return -1;
            return p.StarUpShards[Math.Max(0, star - 1)];
        }
    }
}
