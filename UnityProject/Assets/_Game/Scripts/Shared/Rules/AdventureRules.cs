using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Battle;
using GameProto.Core.Config;

namespace GameProto.Core.Rules
{
    /// <summary>Attempts of one day: free ones first, then bought ones (Gem, price by how many were bought today).</summary>
    public struct DailyAttempts
    {
        public int FreeLeft;
        public int BuysLeft;
        /// <summary>Gem price of the next bought attempt; 0 when no buy is left.</summary>
        public long NextPrice;
        public int FreeUsed;
        public int Bought;
        public bool CanUse => FreeLeft > 0 || BuysLeft > 0;
    }

    /// <summary>
    /// Adventure screen rules (markdown/adventure.md, baratie.md, impel-down.md; CONTRACT §2.3 "Phiêu lưu").
    /// Pure functions over <see cref="AdventureTables"/>; the server keeps per-day counters (day, freeUsed, bought).
    /// </summary>
    public static class AdventureRules
    {
        /// <summary>Player level needed for an Adventure entry (TAB_AdventureOpen u_OpenLv[0]); int.MaxValue if unknown.</summary>
        public static int OpenLevel(AdventureTables t, int openId) =>
            t.Open.TryGetValue(openId, out var o) && o.U_OpenLv != null && o.U_OpenLv.Count > 0 ? o.U_OpenLv[0] : int.MaxValue;

        public static bool IsOpen(AdventureTables t, int openId, int playerLevel) => playerLevel >= OpenLevel(t, openId);

        /// <summary>A Baratie dish is open when Baratie is open and the player reaches the dish's NeedPlayerLv.</summary>
        public static bool DishOpen(AdventureTables t, BaratieDish dish, int playerLevel) =>
            IsOpen(t, AdventureIds.Baratie, playerLevel) && playerLevel >= dish.NeedPlayerLv;

        /// <summary>TAB_PurchaseTimes: price of the (bought+1)-th purchase = u_Price[bought], the last value repeats.</summary>
        public static long Price(IReadOnlyList<long> prices, int bought)
        {
            if (prices == null || prices.Count == 0) return 0;
            return prices[bought < prices.Count ? bought : prices.Count - 1];
        }

        /// <summary>
        /// Counters of <paramref name="rowDay"/> only count on that day; any other day starts fresh (daily reset).
        /// </summary>
        public static DailyAttempts Attempts(int freePerDay, int buyPerDay, IReadOnlyList<long> prices,
            long rowDay, int freeUsed, int bought, long today)
        {
            if (rowDay != today) { freeUsed = 0; bought = 0; }
            int buysLeft = System.Math.Max(0, buyPerDay - bought);
            return new DailyAttempts
            {
                FreeLeft = System.Math.Max(0, freePerDay - freeUsed),
                BuysLeft = buysLeft,
                NextPrice = buysLeft > 0 ? Price(prices, bought) : 0,
                FreeUsed = freeUsed,
                Bought = bought,
            };
        }

        /// <summary>
        /// Uses one attempt: a free one if any is left (price 0), else a bought one at <see cref="DailyAttempts.NextPrice"/>.
        /// Returns the counters after use and the Gem price; null when nothing is left.
        /// </summary>
        public static (DailyAttempts After, long Price)? Use(DailyAttempts a, int freePerDay, int buyPerDay, IReadOnlyList<long> prices)
        {
            if (a.FreeLeft > 0) a.FreeUsed++;
            else if (a.BuysLeft > 0) a.Bought++;
            else return null;
            long price = a.FreeLeft > 0 ? 0 : a.NextPrice;
            var after = Attempts(freePerDay, buyPerDay, prices, 0, a.FreeUsed, a.Bought, 0);
            return (after, price);
        }

        /// <summary>
        /// Rewards of a TAB_Drop id (fixed drops only), original item ids mapped through itemMap (0 = skipped),
        /// multiplied by <paramref name="times"/>, equal ids merged, in table order.
        /// </summary>
        public static List<ItemStack> Rewards(AdventureTables t, int dropId, long times = 1)
        {
            var result = new List<ItemStack>();
            if (times <= 0 || !t.Drops.TryGetValue(dropId, out var rows)) return result;
            foreach (var r in rows)
            {
                int id = t.MapItem(r.DropItemID);
                if (id == 0) continue;
                var same = result.FirstOrDefault(x => x.ItemId == id);
                if (same != null) same.Count += r.MinDropNum * times;
                else result.Add(new ItemStack(id, r.MinDropNum * times));
            }
            return result;
        }

        /// <summary>Concatenates reward lists, merging equal ids (first-seen order).</summary>
        public static List<ItemStack> Merge(IEnumerable<ItemStack> items)
        {
            var result = new List<ItemStack>();
            foreach (var it in items)
            {
                var same = result.FirstOrDefault(x => x.ItemId == it.ItemId);
                if (same != null) same.Count += it.Count;
                else result.Add(new ItemStack(it.ItemId, it.Count));
            }
            return result;
        }

        /// <summary>
        /// Enemy team of a u_Monster list: monsters ordered by their original slot (1..6) take OPCard slots 1..5 in that
        /// order; each fights as hero RoleShapesID at the monster's Level, star 1, break 0 (same as stage enemies).
        /// </summary>
        public static List<BattleUnitSpec> Enemies(AdventureTables t, List<List<int>> uMonster) =>
            uMonster.OrderBy(m => m[1]).Select((m, i) =>
            {
                var mon = t.Monsters[m[0]];
                return new BattleUnitSpec { Slot = i + 1, HeroId = mon.RoleShapesID, Level = mon.Level, Star = 1, BreakLv = 0 };
            }).ToList();

        // ---- Baratie ----

        /// <summary>The level row of <paramref name="difficulty"/> (1..9), or null.</summary>
        public static BaratieLevel Level(BaratieDish dish, int difficulty) =>
            dish.Levels.FirstOrDefault(l => l.Difficulty == difficulty);

        /// <summary>
        /// Rewards shown for a dish at <paramref name="level"/> (highest cleared, 0..9): the ResDrop of that level, or of
        /// level 1 when nothing is cleared yet (original UIAdventureDaily).
        /// </summary>
        public static List<ItemStack> DishRewards(AdventureTables t, BaratieDish dish, int level) =>
            Rewards(t, Level(dish, level < 1 ? 1 : level).ResDrop);

        // ---- Impel Down ----

        public static TowerFloor Floor(AdventureTables t, int floor) =>
            floor >= 1 && floor <= t.MaxFloor ? t.Tower.Floors[floor - 1] : null;

        /// <summary>Clearing a new floor gives its FirstDrop then its ResDrop.</summary>
        public static List<ItemStack> FirstClearRewards(AdventureTables t, TowerFloor f) =>
            Merge(Rewards(t, f.FirstDrop).Concat(Rewards(t, f.ResDrop)));

        /// <summary>A raid gives the ResDrop of the highest cleared floor.</summary>
        public static List<ItemStack> RaidRewards(AdventureTables t, int clearedFloor)
        {
            var f = Floor(t, clearedFloor);
            return f == null ? new List<ItemStack>() : Rewards(t, f.ResDrop);
        }

        /// <summary>Floor record "lowest power": a strictly lower team power replaces the holder.</summary>
        public static bool BeatsLowestPower(long power, long? recordPower) => recordPower == null || power < recordPower.Value;

        /// <summary>Floor record "fastest": strictly fewer battle rounds replaces the holder.</summary>
        public static bool BeatsFastest(int rounds, int? recordRounds) => recordRounds == null || rounds < recordRounds.Value;
    }
}
