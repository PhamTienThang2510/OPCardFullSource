using System;
using GameProto.Core.Config;

namespace GameProto.Core.Rules
{
    public struct PlayerLevelState
    {
        public int Level;
        public long Exp;
        public int LevelsGained;
    }

    /// <summary>Player-account rules (docs/CONTRACT.md §2.3): player EXP.</summary>
    public static class PlayerRules
    {
        /// <summary>EXP needed from <paramref name="level"/> to the next level; 0 at max level.</summary>
        public static long ExpToNext(ProgressionConfig p, int level) =>
            level >= p.PlayerMaxLevel || level < 1 ? 0 : p.PlayerExpToNext[level - 1];

        public static PlayerLevelState AddExp(ProgressionConfig p, int level, long exp, long gained)
        {
            var s = new PlayerLevelState { Level = Math.Max(1, level), Exp = exp + Math.Max(0, gained) };
            while (s.Level < p.PlayerMaxLevel && s.Exp >= ExpToNext(p, s.Level))
            {
                s.Exp -= ExpToNext(p, s.Level);
                s.Level++;
                s.LevelsGained++;
            }
            if (s.Level >= p.PlayerMaxLevel) s.Exp = 0;
            return s;
        }
    }
}
