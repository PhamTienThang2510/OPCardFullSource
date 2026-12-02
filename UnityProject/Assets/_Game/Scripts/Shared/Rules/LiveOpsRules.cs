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

        /// <summary>Idle cap in seconds for <paramref name="vip"/> (TAB_Vip VIPType 30000; index clamped to the table).</summary>
        public static long IdleMaxSeconds(ProgressionConfig p, int vip)
        {
            var hours = p.Idle.VipMaxHours;
            int i = Math.Max(0, Math.Min(vip, hours.Count - 1));
            return (long)hours[i] * 3600;
        }

        public static IdleYield IdleYield(ProgressionConfig p, IdleRate rate, long since, long now, int vip)
        {
            long seconds = Math.Max(0, Math.Min(now - since, IdleMaxSeconds(p, vip)));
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

        /// <summary>Idle income of one Quick Battle use (idle.quickMinutes at <paramref name="rate"/>), uncapped and not touching the accruing pool.</summary>
        public static IdleYield QuickYield(ProgressionConfig p, IdleRate rate)
        {
            long seconds = (long)p.Idle.QuickMinutes * 60;
            return new IdleYield
            {
                Seconds = seconds,
                Gold = rate == null ? 0 : (long)rate.GoldPerHour * seconds / 3600,
                Exp = rate == null ? 0 : (long)rate.ExpPerHour * seconds / 3600,
                HeroExp = rate == null ? 0 : (long)rate.HeroExpPerHour * seconds / 3600,
                Rate = rate,
            };
        }

        /// <summary>Number of idle.timeRewards rows reached by <paramref name="totalSeconds"/> (rows are claimed in order).</summary>
        public static int IdleTimeReached(ProgressionConfig p, long totalSeconds)
        {
            int n = 0;
            foreach (var t in p.Idle.TimeRewards ?? new List<IdleTimeReward>())
            {
                if ((long)t.Time * 60 > totalSeconds) break;
                n++;
            }
            return n;
        }

        // ---- lucky wheel ----

        public static WheelDef Wheel(ProgressionConfig p, int type) =>
            p.Wheel?.Wheels?.FirstOrDefault(w => w.Type == type);

        /// <summary>Picks a slot by weight; <paramref name="nextInt"/>(n) returns a uniform int in [0, n).</summary>
        public static WheelSlot PickSlot(WheelDef w, Func<int, int> nextInt)
        {
            int total = w.Slots.Sum(s => s.Weight);
            int roll = nextInt(total);
            foreach (var s in w.Slots)
            {
                if (roll < s.Weight) return s;
                roll -= s.Weight;
            }
            return w.Slots[w.Slots.Count - 1];
        }

        /// <summary>Free spins left today given the stored day/usage.</summary>
        public static int WheelFreeLeft(WheelDef w, long storedDay, int used, long today) =>
            storedDay == today ? Math.Max(0, w.FreePerDay - used) : w.FreePerDay;

        /// <summary>[spins, itemId, cost] of the single (multi = false) or multi spin entry.</summary>
        public static (int Spins, int ItemId, long Cost) WheelCost(WheelDef w, bool multi)
        {
            var c = w.U_ItemNum[multi ? 1 : 0];
            return ((int)c[0], (int)c[1], c[2]);
        }

        /// <summary>
        /// Opens box <paramref name="index"/>: returns the new points and claimed list. Claiming the box with the highest score
        /// starts a new point round (points − that score, claimed list cleared). Caller checks index, claimed and points first.
        /// </summary>
        public static (int Points, List<int> Claimed) ClaimWheelBox(WheelDef w, int points, IEnumerable<int> claimed, int index)
        {
            var list = new List<int>(claimed ?? Enumerable.Empty<int>()) { index };
            list.Sort();
            if (index == w.Boxes.Count - 1) return (points - w.Boxes[index].Score, new List<int>());
            return (points, list);
        }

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
