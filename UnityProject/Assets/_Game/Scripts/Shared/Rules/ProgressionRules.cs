using System;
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

        public static int ShardOf(int heroId) => ShardBase + heroId;
        public static bool IsCurrency(int itemId) => itemId == Gold || itemId == Gem || itemId == Stamina;
    }

    public struct LevelUpPlan
    {
        public int NewLevel;
        public long GoldCost;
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
            long cost = 0;
            for (int l = level; l < target; l++) cost += (long)p.LevelUpGoldPerLevel * l;
            return new LevelUpPlan { NewLevel = target, GoldCost = cost };
        }

        /// <summary>Shards needed to go from <paramref name="star"/> to star + 1; -1 when already at max star.</summary>
        public static int StarUpShardCost(ProgressionConfig p, int star)
        {
            if (star >= p.MaxStar) return -1;
            return p.StarUpShards[Math.Max(0, star - 1)];
        }
    }
}
