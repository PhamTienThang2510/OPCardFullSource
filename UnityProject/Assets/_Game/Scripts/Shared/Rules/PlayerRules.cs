using System;
using GameProto.Core.Config;

namespace GameProto.Core.Rules
{
    public struct StaminaState
    {
        public long Stamina;
        /// <summary>Unix seconds the next regen tick counts from.</summary>
        public long UpdatedAt;
    }

    public struct PlayerLevelState
    {
        public int Level;
        public long Exp;
        public int LevelsGained;
    }

    /// <summary>Player-account rules (docs/CONTRACT.md §2.3): lazy stamina regen and player EXP.</summary>
    public static class PlayerRules
    {
        /// <summary>Applies the regen ticks elapsed up to <paramref name="now"/> (unix seconds).</summary>
        public static StaminaState Regen(ProgressionConfig p, StaminaState s, long now)
        {
            if (s.Stamina >= p.StaminaMax)
                return new StaminaState { Stamina = s.Stamina, UpdatedAt = now }; // full: the clock does not run
            if (now <= s.UpdatedAt) return s;

            long ticks = (now - s.UpdatedAt) / p.StaminaRegenSeconds;
            if (ticks <= 0) return s;
            long stamina = s.Stamina + ticks;
            if (stamina >= p.StaminaMax) return new StaminaState { Stamina = p.StaminaMax, UpdatedAt = now };
            return new StaminaState { Stamina = stamina, UpdatedAt = s.UpdatedAt + ticks * p.StaminaRegenSeconds };
        }

        /// <summary>Spends stamina (caller checked it is enough). Leaving the full state starts the regen clock now.</summary>
        public static StaminaState Spend(ProgressionConfig p, StaminaState s, long amount, long now)
        {
            bool wasFull = s.Stamina >= p.StaminaMax;
            var after = new StaminaState { Stamina = s.Stamina - amount, UpdatedAt = s.UpdatedAt };
            if (wasFull && after.Stamina < p.StaminaMax) after.UpdatedAt = now;
            return after;
        }

        /// <summary>Unix seconds of the next +1, or 0 when full.</summary>
        public static long NextStaminaAt(ProgressionConfig p, StaminaState s) =>
            s.Stamina >= p.StaminaMax ? 0 : s.UpdatedAt + p.StaminaRegenSeconds;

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
