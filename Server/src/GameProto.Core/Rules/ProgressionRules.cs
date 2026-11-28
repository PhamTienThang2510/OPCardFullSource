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
        public static bool IsEquipItem(int itemId) => itemId > EquipBase;

        /// <summary>Hero EXP material (markdown/hero_exp.md u_Consume).</summary>
        public const int HeroExpMaterial = 8001;

        public static int ShardOf(int heroId) => ShardBase + heroId;
        public static bool IsCurrency(int itemId) => itemId == Gold || itemId == Gem || itemId == Stamina;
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
        /// <summary>Max hero level allowed at <paramref name="breakLv"/> (CONTRACT §2.3).</summary>
        public static int LevelCap(ProgressionConfig p, int breakLv)
        {
            if (p.BreakLevelCaps == null || p.BreakLevelCaps.Count == 0) return p.MaxLevel;
            return p.BreakLevelCaps[Math.Max(0, Math.Min(breakLv, p.BreakLevelCaps.Count - 1))];
        }

        public static int MaxBreak(ProgressionConfig p) => Math.Max(0, p.BreakMultipliers.Count - 1);

        /// <summary>Cost of the next break, or null at the last break level.</summary>
        public static BreakCost NextBreakCost(ProgressionConfig p, int breakLv) =>
            breakLv < 0 || breakLv >= MaxBreak(p) || p.BreakCosts == null || breakLv >= p.BreakCosts.Count ? null : p.BreakCosts[breakLv];

        /// <summary>Cost to go from <paramref name="level"/> up by <paramref name="times"/> levels, capped by the break level's cap.</summary>
        public static LevelUpPlan PlanLevelUp(ProgressionConfig p, int level, int times, int breakLv)
        {
            int target = Math.Max(level, Math.Min(LevelCap(p, breakLv), level + Math.Max(0, times)));
            var sum = new SortedDictionary<int, long>();
            for (int l = level; l < target; l++)
                foreach (var c in ExpRow(p, l).U_Consume)
                {
                    sum.TryGetValue((int)c[0], out var n);
                    sum[(int)c[0]] = n + c[1];
                }
            var costs = new List<ItemStack>();
            foreach (var kv in sum) costs.Add(new ItemStack(kv.Key, kv.Value));
            return new LevelUpPlan { NewLevel = target, Costs = costs };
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
