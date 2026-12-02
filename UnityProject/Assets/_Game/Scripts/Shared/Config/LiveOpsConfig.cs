using System.Collections.Generic;

namespace GameProto.Core.Config
{
    // progression.json sections for daily activities and the arena (CONTRACT §4,
    // docs/CONTRACT.md).

    public class SignInConfig
    {
        /// <summary>Rewards of each day in the cycle (day 1 first).</summary>
        public List<List<ItemStack>> Rewards { get; set; } = new List<List<ItemStack>>();
    }

    public class IdleRate
    {
        /// <summary>Highest cleared stage this rate applies from; 0 = nothing cleared yet.</summary>
        public int StageId { get; set; }
        public int GoldPerHour { get; set; }
        public int ExpPerHour { get; set; }
        /// <summary>Hero EXP material (item 8001) per hour.</summary>
        public int HeroExpPerHour { get; set; }
    }

    /// <summary>One TAB_HangupTime row: reward once total idle time reaches <see cref="Time"/> minutes.</summary>
    public class IdleTimeReward
    {
        /// <summary>Minutes of total idle time (original field name).</summary>
        public int Time { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
    }

    public class IdleConfig
    {
        /// <summary>Idle cap in hours per VIP level (index 0 = VIP0 .. 22 = VIP22; TAB_Vip VIPType 30000).</summary>
        public List<int> VipMaxHours { get; set; } = new List<int>();
        public int MinClaimSeconds { get; set; }
        /// <summary>Client only: show the offline-rewards popup after login once this many seconds have accumulated.</summary>
        public int OfflinePopupSeconds { get; set; }
        public List<IdleRate> Rates { get; set; } = new List<IdleRate>();
        /// <summary>TAB_HangupTime milestones, ascending Time.</summary>
        public List<IdleTimeReward> TimeRewards { get; set; } = new List<IdleTimeReward>();
        /// <summary>Quick Battle (IDLE_QUICK, CONTRACT §4): free uses/day, VIPType 10011 (flat 1, no per-VIP table in the raw data).</summary>
        public int QuickFreePerDay { get; set; }
        /// <summary>Purchasable uses/day, VIPType 10012 (flat 3 for every VIP level in the raw data).</summary>
        public int QuickBuyPerDay { get; set; }
        /// <summary>Gem price of the n-th purchased use today (TAB_PurchaseTimes row 2); the last value repeats past the end.</summary>
        public List<long> QuickBuyPrices { get; set; } = new List<long>();
        /// <summary>Idle minutes granted instantly per Quick Battle use.</summary>
        public int QuickMinutes { get; set; }
        /// <summary>HangUpReward2/TAB_Drop rolls granted per Quick Battle use.</summary>
        public int QuickDropRolls { get; set; }
    }

    // ---- lucky wheel (TAB_Turnbox) ----

    public class WheelSlot
    {
        /// <summary>1..8, position on the wheel.</summary>
        public int Place { get; set; }
        public int ItemId { get; set; }
        public long Count { get; set; }
        public int Weight { get; set; }
    }

    public class WheelBox
    {
        /// <summary>Points needed to open this box.</summary>
        public int Score { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
    }

    public class WheelDef
    {
        public int Type { get; set; }
        public string Name { get; set; }
        /// <summary>Free single spins per day (reset with the daily reset).</summary>
        public int FreePerDay { get; set; }
        /// <summary>Points per spin (original field name).</summary>
        public int GetPoint { get; set; }
        /// <summary>Original slot refresh period in seconds. Not used yet.</summary>
        public int Refresh { get; set; }
        /// <summary>[[spins, itemId, cost]] — [0] single spin, [1] multi spin (original field name).</summary>
        public List<List<long>> U_ItemNum { get; set; } = new List<List<long>>();
        public List<WheelSlot> Slots { get; set; } = new List<WheelSlot>();
        /// <summary>Point boxes, ascending Score.</summary>
        public List<WheelBox> Boxes { get; set; } = new List<WheelBox>();
    }

    public class WheelConfig
    {
        public List<WheelDef> Wheels { get; set; } = new List<WheelDef>();
    }

    // ---- gold exchange (TAB_Gold, markdown/gold-exchange.md) ----

    /// <summary>One TAB_Gold row. Field names are the original ones.</summary>
    public class GoldPack
    {
        public int ID { get; set; }
        /// <summary>[] = free pack; [itemId, price] = paid pack (8002 = original Gem, spent as item 2).</summary>
        public List<long> U_Consume { get; set; } = new List<long>();
        /// <summary>Claims: free pack = cap of the stacked refreshes; paid pack = claims per day.</summary>
        public int Time { get; set; }
        /// <summary>Minutes of gold one claim gives (gold = goldPerMinute × Profit).</summary>
        public int Profit { get; set; }
        /// <summary>Not used yet.</summary>
        public int ActivityTime { get; set; }
    }

    public class GoldExchangeConfig
    {
        public int GoldPerMinute { get; set; }
        /// <summary>Local hours (dailyResetUtcOffsetMinutes) at which a free pack gains one claim, ascending.</summary>
        public List<int> RefreshHours { get; set; } = new List<int>();
        public List<GoldPack> Packs { get; set; } = new List<GoldPack>();
    }

    public class MailTemplate
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public List<ItemStack> Attachments { get; set; } = new List<ItemStack>();
    }

    public class MailConfig
    {
        public int KeepDays { get; set; }
        public MailTemplate Welcome { get; set; }
    }

    public class ShopGood
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public long Count { get; set; }
        /// <summary>Currency the price is paid in: 1 = Gold, 2 = Gem.</summary>
        public int CostItemId { get; set; }
        public long Cost { get; set; }
        public int DailyLimit { get; set; }
    }

    public class ShopConfig
    {
        public List<ShopGood> Goods { get; set; } = new List<ShopGood>();
    }

    public class ArenaRankReward
    {
        public int RankFrom { get; set; }
        /// <summary>Last rank of the band; 0 = no upper bound.</summary>
        public int RankTo { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
    }

    public class ArenaBotHero
    {
        public int HeroId { get; set; }
        public int Level { get; set; }
        public int Star { get; set; }
    }

    public class ArenaBot
    {
        /// <summary>Negative, so it never collides with a player id.</summary>
        public long Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public int Points { get; set; }
        public List<ArenaBotHero> Heroes { get; set; } = new List<ArenaBotHero>();
    }

    public class ArenaConfig
    {
        public int StartPoints { get; set; }
        public int TicketsPerDay { get; set; }
        public int OpponentCount { get; set; }
        public int WinPoints { get; set; }
        public int LosePoints { get; set; }
        public int DefenderLosePoints { get; set; }
        public List<ItemStack> WinRewards { get; set; } = new List<ItemStack>();
        public List<ItemStack> LoseRewards { get; set; } = new List<ItemStack>();
        public List<ArenaRankReward> DailyRankRewards { get; set; } = new List<ArenaRankReward>();
        public string RankMailTitle { get; set; }
        /// <summary>"{rank}" is replaced with the player's rank.</summary>
        public string RankMailBody { get; set; }
        public List<ArenaBot> Bots { get; set; } = new List<ArenaBot>();
        /// <summary>markdown/stages.md verbatim, ordered by ID = tier 1..N (CONTRACT §2.3).</summary>
        public List<ArenaTier> Tiers { get; set; } = new List<ArenaTier>();
    }

    /// <summary>One arena tier row of markdown/stages.md. Field names are the original ones.</summary>
    public class ArenaTier
    {
        public int ID { get; set; }
        public string S_StageName { get; set; }
        /// <summary>Tier EXP needed to move up from this tier.</summary>
        public int StageExp { get; set; }
        public int WinExp { get; set; }
        public int LoseExp { get; set; }
        // Kept for completeness; not used yet (meaning or reward tables not in markdown/).
        public int StageIcon { get; set; }
        public int CushionExp { get; set; }
        public int StageNum { get; set; }
        public int WinNum { get; set; }
        public int LoseNum { get; set; }
        public int WinReward { get; set; }
        public int LoseReward { get; set; }
        public int FirstReward { get; set; }
        public int StageReward { get; set; }
        public int InheritStage { get; set; }
        public int InheritScore { get; set; }
    }
}
