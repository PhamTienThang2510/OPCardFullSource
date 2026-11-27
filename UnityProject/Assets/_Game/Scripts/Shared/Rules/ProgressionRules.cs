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
        /// <summary>Cost to go from <paramref name="level"/> up by <paramref name="times"/> levels, capped at maxLevel.</summary>
        public static LevelUpPlan PlanLevelUp(ProgressionConfig p, int level, int times)
        {
            int target = Math.Min(p.MaxLevel, level + Math.Max(0, times));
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
