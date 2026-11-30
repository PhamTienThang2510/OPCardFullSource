using System.Collections.Generic;
using GameProto.Core.Config;

namespace GameProto.Core.Rules
{
    /// <summary>Claims left in a gold pack and the refresh mark they were counted at (stored as player_gold.left / mark).</summary>
    public struct GoldPackCount
    {
        public int Left;
        public long Mark;
    }

    /// <summary>
    /// Pure rules of the gold exchange (CONTRACT §2.3 "Đổi Vàng", TAB_Gold). Integer math only; callers pass unix seconds.
    /// Free pack (u_Consume empty): +1 claim at every goldExchange.refreshHours mark (local time of
    /// dailyResetUtcOffsetMinutes), stacking up to Time. Paid pack (u_Consume = [itemId, price]): Time claims per reset day.
    /// </summary>
    public static class GoldExchangeRules
    {
        /// <summary>Original Gem item id in u_Consume; spent as <see cref="ItemIds.Gem"/>.</summary>
        public const int OriginalGemItemId = 8002;

        public static bool IsFree(GoldPack pack) => pack.U_Consume == null || pack.U_Consume.Count == 0;

        /// <summary>Item spent per claim (8002 mapped to Gem) and its price; (0, 0) for a free pack.</summary>
        public static (int ItemId, long Price) Cost(GoldPack pack)
        {
            if (IsFree(pack)) return (0, 0);
            int itemId = (int)pack.U_Consume[0];
            return (itemId == OriginalGemItemId ? ItemIds.Gem : itemId, pack.U_Consume[1]);
        }

        /// <summary>Gold one claim gives: goldPerMinute × Profit.</summary>
        public static long Gold(GoldExchangeConfig g, GoldPack pack) => (long)g.GoldPerMinute * pack.Profit;

        public static GoldPack Pack(ProgressionConfig p, int id)
        {
            foreach (var pack in p.GoldExchange.Packs)
                if (pack.ID == id) return pack;
            return null;
        }

        private static long FloorDiv(long a, long b) => a >= 0 ? a / b : (a - b + 1) / b;

        private static void Local(ProgressionConfig p, long unix, out long day, out long secOfDay)
        {
            long local = unix + (long)p.DailyResetUtcOffsetMinutes * 60;
            day = FloorDiv(local, LiveOpsRules.SecondsPerDay);
            secOfDay = local - day * LiveOpsRules.SecondsPerDay;
        }

        private static long ToUnix(ProgressionConfig p, long day, int hour) =>
            day * LiveOpsRules.SecondsPerDay + hour * 3600L - (long)p.DailyResetUtcOffsetMinutes * 60;

        /// <summary>Number of refresh marks at or before <paramref name="unix"/>, counted from the epoch (differences give marks passed).</summary>
        public static long FreeMarkIndex(ProgressionConfig p, long unix)
        {
            var hours = p.GoldExchange.RefreshHours;
            Local(p, unix, out long day, out long sec);
            long n = day * hours.Count;
            foreach (int h in hours) if (h * 3600L <= sec) n++;
            return n;
        }

        /// <summary>Unix seconds of the latest refresh mark at or before <paramref name="unix"/>.</summary>
        public static long LastFreeMark(ProgressionConfig p, long unix)
        {
            var hours = p.GoldExchange.RefreshHours;
            Local(p, unix, out long day, out long sec);
            for (int i = hours.Count - 1; i >= 0; i--)
                if (hours[i] * 3600L <= sec) return ToUnix(p, day, hours[i]);
            return ToUnix(p, day - 1, hours[hours.Count - 1]);
        }

        /// <summary>nextFreeAt: unix seconds of the first refresh mark after <paramref name="unix"/>.</summary>
        public static long NextFreeAt(ProgressionConfig p, long unix)
        {
            var hours = p.GoldExchange.RefreshHours;
            Local(p, unix, out long day, out long sec);
            foreach (int h in hours)
                if (h * 3600L > sec) return ToUnix(p, day, h);
            return ToUnix(p, day + 1, hours[0]);
        }

        /// <summary>
        /// Claims left at <paramref name="now"/>. <paramref name="hasRow"/> = false (no player_gold row) means Time claims.
        /// Free pack: min(Time, left + marks passed since mark). Paid pack: Time again once a new reset day starts.
        /// The returned Mark is the current refresh mark to store with the new left.
        /// </summary>
        public static GoldPackCount Left(ProgressionConfig p, GoldPack pack, bool hasRow, int left, long mark, long now)
        {
            if (IsFree(pack))
            {
                long current = LastFreeMark(p, now);
                if (!hasRow) return new GoldPackCount { Left = pack.Time, Mark = current };
                long passed = FreeMarkIndex(p, now) - FreeMarkIndex(p, mark);
                long n = left + (passed > 0 ? passed : 0);
                return new GoldPackCount { Left = (int)(n < pack.Time ? n : pack.Time), Mark = current };
            }
            long dayStart = LiveOpsRules.NextResetAt(p, now) - LiveOpsRules.SecondsPerDay;
            if (!hasRow || LiveOpsRules.Day(p, mark) != LiveOpsRules.Day(p, now))
                return new GoldPackCount { Left = pack.Time, Mark = dayStart };
            return new GoldPackCount { Left = left, Mark = dayStart };
        }
    }
}
