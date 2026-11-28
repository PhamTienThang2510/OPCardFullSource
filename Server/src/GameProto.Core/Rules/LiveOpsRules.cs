using System;
using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Config;

namespace GameProto.Core.Rules
{
    public struct IdleYield
    {
        public long Seconds;
        public long Gold;
        public long Exp;
        public long HeroExp;
        public IdleRate Rate;
    }

    /// <summary>A candidate in the arena opponent list (a real player or a bot).</summary>
    public sealed class ArenaCandidate
    {
        public long Id;
        public int Points;
    }

    /// <summary>
    /// Pure rules for daily activities and the arena (CONTRACT §2.3).
    /// Integer math only; no clock — callers pass unix seconds.
    /// </summary>
    public static class LiveOpsRules
    {
        public const long SecondsPerDay = 86400;

        /// <summary>Day number of <paramref name="unix"/> in the reset time zone.</summary>
        public static long Day(ProgressionConfig p, long unix)
        {
            long shifted = unix + (long)p.DailyResetUtcOffsetMinutes * 60;
            return shifted >= 0 ? shifted / SecondsPerDay : (shifted - SecondsPerDay + 1) / SecondsPerDay;
        }

        /// <summary>Unix seconds of the first reset after <paramref name="unix"/>.</summary>
        public static long NextResetAt(ProgressionConfig p, long unix) =>
            (Day(p, unix) + 1) * SecondsPerDay - (long)p.DailyResetUtcOffsetMinutes * 60;

        // ---- sign-in ----

        /// <summary>1-based day of the cycle the next claim gives.</summary>
        public static int NextSignInDay(ProgressionConfig p, int claimedCount) =>
            (int)(Math.Max(0, claimedCount) % p.SignIn.Rewards.Count) + 1;

        /// <summary>Day shown to the client: the one claimed today, or the next one to claim.</summary>
        public static int ShownSignInDay(ProgressionConfig p, int claimedCount, bool claimedToday) =>
            claimedToday ? NextSignInDay(p, claimedCount - 1) : NextSignInDay(p, claimedCount);

        // ---- idle ----

        /// <summary>The rate row for the highest cleared stage (stageId 0 when none applies).</summary>
        public static IdleRate IdleRateFor(ProgressionConfig p, IEnumerable<int> clearedStageIds)
        {
            var cleared = new HashSet<int>(clearedStageIds ?? Enumerable.Empty<int>());
            IdleRate best = null;
            foreach (var r in p.Idle.Rates)
                if ((r.StageId == 0 || cleared.Contains(r.StageId)) && (best == null || r.StageId > best.StageId))
                    best = r;
            return best;
        }

        public static IdleYield IdleYield(ProgressionConfig p, IdleRate rate, long since, long now)
        {
            long seconds = Math.Max(0, Math.Min(now - since, p.Idle.MaxSeconds));
            return new IdleYield
            {
                Seconds = seconds,
                Gold = rate == null ? 0 : (long)rate.GoldPerHour * seconds / 3600,
                Exp = rate == null ? 0 : (long)rate.ExpPerHour * seconds / 3600,
                HeroExp = rate == null ? 0 : (long)rate.HeroExpPerHour * seconds / 3600,
                Rate = rate,
            };
        }

        public static bool CanClaimIdle(ProgressionConfig p, long since, long now) => now - since >= p.Idle.MinClaimSeconds;

        // ---- arena ----

        /// <summary>Tier row for <paramref name="tier"/> (1-based), clamped to the table.</summary>
        public static ArenaTier TierRow(ArenaConfig a, int tier) => a.Tiers[Math.Max(1, Math.Min(tier, a.Tiers.Count)) - 1];

        /// <summary>CONTRACT §2.3 "Hạng Sân đấu": adds WinExp/LoseExp of the current tier, then moves up while EXP reaches StageExp.</summary>
        public static (int Tier, int Exp, int Gained) AddTierExp(ArenaConfig a, int tier, int exp, bool win)
        {
            if (a.Tiers == null || a.Tiers.Count == 0) return (tier, exp, 0);
            var row = TierRow(a, tier);
            int gained = win ? row.WinExp : row.LoseExp;
            tier = row.ID;
            exp += gained;
            while (tier < a.Tiers.Count && exp >= TierRow(a, tier).StageExp)
            {
                exp -= TierRow(a, tier).StageExp;
                tier++;
            }
            return (tier, exp, gained);
        }

        public static int PointsAfterWin(ArenaConfig a, int points) => points + a.WinPoints;
        public static int PointsAfterLoss(ArenaConfig a, int points) => Math.Max(0, points - a.LosePoints);
        public static int DefenderPointsAfterLoss(ArenaConfig a, int points) => Math.Max(0, points - a.DefenderLosePoints);

        /// <summary>Tickets left today given the stored day/usage (a new day starts with a full set).</summary>
        public static int TicketsLeft(ArenaConfig a, long storedDay, int used, long today) =>
            storedDay == today ? Math.Max(0, a.TicketsPerDay - used) : a.TicketsPerDay;

        /// <summary>The <c>opponentCount</c> candidates closest in points (ties → smaller id), excluding <paramref name="selfId"/>.</summary>
        public static List<ArenaCandidate> PickOpponents(ArenaConfig a, long selfId, int selfPoints, IEnumerable<ArenaCandidate> candidates) =>
            candidates
                .Where(c => c.Id != selfId)
                .OrderBy(c => Math.Abs((long)c.Points - selfPoints))
                .ThenBy(c => c.Id)
                .Take(a.OpponentCount)
                .ToList();

        /// <summary>Daily reward band for <paramref name="rank"/> (1-based), or null.</summary>
        public static ArenaRankReward RankReward(ArenaConfig a, int rank)
        {
            foreach (var b in a.DailyRankRewards)
                if (rank >= b.RankFrom && (b.RankTo == 0 || rank <= b.RankTo)) return b;
            return null;
        }

        /// <summary>Competition ranks (1, 2, 2, 4 …) for points sorted any way; rank = players with more points + 1.</summary>
        public static Dictionary<long, int> Ranks(IEnumerable<ArenaCandidate> players)
        {
            var list = players.OrderByDescending(x => x.Points).ToList();
            var ranks = new Dictionary<long, int>();
            for (int i = 0; i < list.Count; i++)
                ranks[list[i].Id] = i > 0 && list[i].Points == list[i - 1].Points ? ranks[list[i - 1].Id] : i + 1;
            return ranks;
        }
    }
}
