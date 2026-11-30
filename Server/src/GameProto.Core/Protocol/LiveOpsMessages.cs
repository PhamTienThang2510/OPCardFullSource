using System.Collections.Generic;
using GameProto.Core.Battle;
using GameProto.Core.Config;

namespace GameProto.Core.Protocol
{
    // docs/CONTRACT.md §2: 1601–1902 (daily activities, mail, shop, arena).

    public class SignInState
    {
        /// <summary>1-based cycle day: the one claimed today, or the next one to claim.</summary>
        public int Day { get; set; }
        public bool ClaimedToday { get; set; }
        public long NextResetAt { get; set; }
    }

    public class IdleState
    {
        public long Since { get; set; }
        public int GoldPerHour { get; set; }
        public int ExpPerHour { get; set; }
        public int HeroExpPerHour { get; set; }
        public int MaxSeconds { get; set; }
        /// <summary>Total idle seconds claimed so far.</summary>
        public long TotalSeconds { get; set; }
        /// <summary>idle.timeRewards rows claimed (in order).</summary>
        public int TimeClaimed { get; set; }
    }

    // ---- 1601 SIGNIN_CLAIM ----
    public class SignInClaimReq { }

    public class SignInClaimResp
    {
        public SignInState SignIn { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public List<EquipInfo> NewEquips { get; set; } = new List<EquipInfo>();
    }

    // ---- 1602 IDLE_CLAIM ----
    public class IdleClaimReq { }

    public class IdleClaimResp
    {
        public IdleState Idle { get; set; }
        public long Gold { get; set; }
        public long ExpGained { get; set; }
        /// <summary>Hero EXP material (item 8001) gained.</summary>
        public long HeroExp { get; set; }
        public long Seconds { get; set; }
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    // ---- 1603 IDLE_TIME_CLAIM ----
    public class IdleTimeClaimReq { }

    public class IdleTimeClaimResp
    {
        public IdleState Idle { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public List<EquipInfo> NewEquips { get; set; } = new List<EquipInfo>();
        public List<HeroInfo> NewHeroes { get; set; } = new List<HeroInfo>();
    }

    // ---- 2101 WHEEL_INFO / 2102 WHEEL_SPIN / 2103 WHEEL_BOX_CLAIM ----
    public class WheelState
    {
        public int Type { get; set; }
        public int Points { get; set; }
        /// <summary>0-based indexes of the boxes claimed in the current point round.</summary>
        public List<int> BoxesClaimed { get; set; } = new List<int>();
        public int FreeLeft { get; set; }
        public long NextFreeAt { get; set; }
    }

    public class WheelResult
    {
        public int Place { get; set; }
        public int ItemId { get; set; }
        public long Count { get; set; }
    }

    public class WheelInfoReq { }

    public class WheelInfoResp
    {
        public List<WheelState> Wheels { get; set; } = new List<WheelState>();
    }

    public class WheelSpinReq
    {
        public int Type { get; set; }
        public bool Multi { get; set; }
    }

    public class WheelSpinResp
    {
        public List<WheelResult> Results { get; set; } = new List<WheelResult>();
        /// <summary>Results merged by itemId.</summary>
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public bool Free { get; set; }
        public WheelState Wheel { get; set; }
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public List<EquipInfo> NewEquips { get; set; } = new List<EquipInfo>();
        public List<HeroInfo> NewHeroes { get; set; } = new List<HeroInfo>();
    }

    public class WheelBoxClaimReq
    {
        public int Type { get; set; }
        public int Index { get; set; }
    }

    public class WheelBoxClaimResp
    {
        public WheelState Wheel { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public List<EquipInfo> NewEquips { get; set; } = new List<EquipInfo>();
        public List<HeroInfo> NewHeroes { get; set; } = new List<HeroInfo>();
    }

    // ---- 2201 GOLD_INFO / 2202 GOLD_BUY ----
    public class GoldPackState
    {
        /// <summary>TAB_Gold ID.</summary>
        public int Id { get; set; }
        public int Left { get; set; }
        /// <summary>= Time.</summary>
        public int Max { get; set; }
        /// <summary>Item paid per claim (8002 mapped to 2 = Gem); 0 for the free pack.</summary>
        public int CostItemId { get; set; }
        public long Cost { get; set; }
        /// <summary>Gold one claim gives now (goldPerMinute × Profit).</summary>
        public long Gold { get; set; }
    }

    public class GoldInfoReq { }

    public class GoldInfoResp
    {
        public List<GoldPackState> Packs { get; set; } = new List<GoldPackState>();
        public long NextFreeAt { get; set; }
        public long ResetAt { get; set; }
    }

    public class GoldBuyReq
    {
        public int Id { get; set; }
    }

    public class GoldBuyResp
    {
        public List<GoldPackState> Packs { get; set; } = new List<GoldPackState>();
        /// <summary>Gold just received.</summary>
        public long Gold { get; set; }
        public long NextFreeAt { get; set; }
        public long ResetAt { get; set; }
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    // ---- 1701 MAIL_LIST / 1702 MAIL_CLAIM ----
    public class MailInfo
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public List<ItemStack> Attachments { get; set; } = new List<ItemStack>();
        public long CreatedAt { get; set; }
        public bool Claimed { get; set; }
    }

    public class MailListReq { }

    public class MailListResp
    {
        public List<MailInfo> Mails { get; set; } = new List<MailInfo>();
    }

    public class MailClaimReq
    {
        /// <summary>0 = every unclaimed mail.</summary>
        public long MailId { get; set; }
    }

    public class MailClaimResp
    {
        public List<MailInfo> Mails { get; set; } = new List<MailInfo>();
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public List<EquipInfo> NewEquips { get; set; } = new List<EquipInfo>();
    }

    // ---- 1801 SHOP_LIST / 1802 SHOP_BUY ----
    public class ShopGoodState
    {
        public int ShopId { get; set; }
        public int Bought { get; set; }
    }

    public class ShopListReq { }

    public class ShopListResp
    {
        public List<ShopGoodState> Goods { get; set; } = new List<ShopGoodState>();
        public long ResetAt { get; set; }
    }

    public class ShopBuyReq
    {
        public int ShopId { get; set; }
        public int Count { get; set; }
    }

    public class ShopBuyResp
    {
        public List<ShopGoodState> Goods { get; set; } = new List<ShopGoodState>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    // ---- 1901 ARENA_INFO / 1902 ARENA_FIGHT ----
    public class ArenaHero
    {
        public int HeroId { get; set; }
        public int Level { get; set; }
        public int Star { get; set; }
    }

    public class ArenaOpponent
    {
        /// <summary>Player id, or negative for a bot team.</summary>
        public long Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public int Points { get; set; }
        public long Power { get; set; }
        public List<ArenaHero> Heroes { get; set; } = new List<ArenaHero>();
    }

    public class ArenaInfoReq { }

    public class ArenaInfoResp
    {
        public int Points { get; set; }
        public int Rank { get; set; }
        public int Tickets { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public long ResetAt { get; set; }
        /// <summary>Arena tier 1..N (markdown/stages.md) and EXP inside it.</summary>
        public int Tier { get; set; }
        public int TierExp { get; set; }
        public List<ArenaOpponent> Opponents { get; set; } = new List<ArenaOpponent>();
    }

    public class ArenaFightReq
    {
        public long OpponentId { get; set; }
    }

    public class ArenaFightResp
    {
        public BattleReport Report { get; set; }
        public int PointsDelta { get; set; }
        public int Points { get; set; }
        public int Rank { get; set; }
        public int Tickets { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Tier { get; set; }
        public int TierExp { get; set; }
        public int TierExpGained { get; set; }
        public bool TierUp { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ArenaOpponent> Opponents { get; set; } = new List<ArenaOpponent>();
    }
}
