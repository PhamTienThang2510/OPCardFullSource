using System.Collections.Generic;
using GameProto.Core.Battle;
using GameProto.Core.Config;

namespace GameProto.Core.Protocol
{
    /// <summary>docs/CONTRACT.md §2. Request and response share the same msgId.</summary>
    public static class MsgIds
    {
        public const int Login = 1001;
        public const int HeroList = 1101;
        public const int HeroLevelUp = 1102;
        public const int HeroStarUp = 1103;
        public const int HeroBreak = 1104;
        public const int FormationSet = 1201;
        public const int GachaPull = 1301;
        public const int BattleStart = 1401;
        public const int HeroLiberate = 1105;
        public const int EquipList = 1501;
        public const int EquipPutOn = 1502;
        public const int EquipTakeOff = 1503;
        public const int SignInClaim = 1601;
        public const int IdleClaim = 1602;
        public const int IdleTimeClaim = 1603;
        public const int IdleQuickInfo = 1604;
        public const int IdleQuick = 1605;
        public const int MailList = 1701;
        public const int MailClaim = 1702;
        public const int ShopList = 1801;
        public const int ShopBuy = 1802;
        public const int ArenaInfo = 1901;
        public const int ArenaFight = 1902;
        public const int WheelInfo = 2101;
        public const int WheelSpin = 2102;
        public const int WheelBoxClaim = 2103;
        public const int GoldInfo = 2201;
        public const int GoldBuy = 2202;
        public const int BaratieInfo = 2301;
        public const int BaratieFight = 2302;
        public const int BaratieSweep = 2303;
        public const int BaratieSweepFree = 2304;
        public const int TowerInfo = 2401;
        public const int TowerFight = 2402;
        public const int TowerRaid = 2403;
        public const int TowerRank = 2404;
        /// <summary>QA/testing only: trial build has no top-up yet (docs/gdd/quyet-dinh.md).</summary>
        public const int AdminSetVip = 9001;
    }

    /// <summary>docs/CONTRACT.md §1.</summary>
    public static class ErrorCodes
    {
        public const int Ok = 0;
        public const int InvalidSession = 1001;
        public const int InvalidParams = 1002;
        public const int RateLimited = 1003;
        public const int InsufficientCurrency = 2001;
        public const int HeroNotFound = 2002;
        public const int MaxLevelReached = 2003;
        public const int BreakLevelRequired = 2004;
        public const int EquipNotFound = 2005;
        public const int AlreadyClaimed = 2006;
        public const int MailNotFound = 2007;
        public const int LimitReached = 2008;
        public const int StarRequired = 2009;
        public const int PointsRequired = 2010;
        public const int StageLocked = 3001;
        public const int OpponentNotFound = 3002;
        /// <summary>Feature not open yet at the player level.</summary>
        public const int FeatureLocked = 3003;
        public const int InternalError = 5000;
    }

    public class ErrorPayload
    {
        public string Message { get; set; }
    }

    // ---- Shared types (§2.1) ----

    public class PlayerInfo
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public long Exp { get; set; }
        /// <summary>EXP needed for the next level; 0 at max level.</summary>
        public long ExpToNext { get; set; }
        public long Gold { get; set; }
        public long Gem { get; set; }
        /// <summary>0..22 (TAB_Vip VIPType 30000); the trial build has no top-up, set via ADMIN_SET_VIP for testing.</summary>
        public int Vip { get; set; }
        /// <summary>Server clock (unix seconds) when this was sent, so clients can correct for clock skew.</summary>
        public long ServerTime { get; set; }
    }

    public class HeroStatsDto
    {
        public long Hp { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int Spd { get; set; }
        public int CritRate { get; set; }
        public int CritDmg { get; set; }
        public int Dodge { get; set; }
    }

    public class HeroInfo
    {
        public long Uid { get; set; }
        public int HeroId { get; set; }
        public int Level { get; set; }
        public int Star { get; set; }
        public int BreakLv { get; set; }
        /// <summary>Liberation steps done, 0..steps.Count - 1.</summary>
        public int LibStep { get; set; }
        public long Exp { get; set; }
        public HeroStatsDto Stats { get; set; }
        public long Power { get; set; }
    }

    public class FormationSlot
    {
        public int Slot { get; set; }
        public long HeroUid { get; set; }
    }

    public class StageProgress
    {
        public int StageId { get; set; }
        public int Stars { get; set; }
    }

    public class EquipInfo
    {
        public long Uid { get; set; }
        public int EquipId { get; set; }
        public int Level { get; set; }
        /// <summary>Hero wearing it, 0 when in the bag.</summary>
        public long HeroUid { get; set; }
    }

    // ---- 1001 LOGIN ----
    public class LoginReq
    {
        public string DeviceId { get; set; }
        public string Name { get; set; }
        public string Token { get; set; }
    }

    public class LoginResp
    {
        public string Token { get; set; }
        public PlayerInfo Player { get; set; }
        public List<HeroInfo> Heroes { get; set; } = new List<HeroInfo>();
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public List<EquipInfo> Equips { get; set; } = new List<EquipInfo>();
        public List<FormationSlot> Formation { get; set; } = new List<FormationSlot>();
        public List<StageProgress> Stages { get; set; } = new List<StageProgress>();
        public SignInState SignIn { get; set; }
        public IdleState Idle { get; set; }
        public int UnclaimedMails { get; set; }
    }

    // ---- 1101 HERO_LIST ----
    public class HeroListReq { }

    public class HeroListResp
    {
        public List<HeroInfo> Heroes { get; set; } = new List<HeroInfo>();
    }

    // ---- 1102 HERO_LEVEL_UP ----
    public class HeroLevelUpReq
    {
        public long HeroUid { get; set; }
        public int Times { get; set; }
    }

    public class HeroLevelUpResp
    {
        public HeroInfo Hero { get; set; }
        public long Gold { get; set; }
        /// <summary>Remaining count of every material spent.</summary>
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    // ---- 1105 HERO_LIBERATE ----
    public class HeroLiberateReq
    {
        public long HeroUid { get; set; }
    }

    public class HeroLiberateResp
    {
        public HeroInfo Hero { get; set; }
        public long Gold { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    // ---- 1103 HERO_STAR_UP ----
    public class HeroStarUpReq
    {
        public long HeroUid { get; set; }
    }

    public class HeroStarUpResp
    {
        public HeroInfo Hero { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    // ---- 1104 HERO_BREAK ----
    public class HeroBreakReq
    {
        public long HeroUid { get; set; }
    }

    public class HeroBreakResp
    {
        public HeroInfo Hero { get; set; }
        public long Gold { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    // ---- 1201 FORMATION_SET ----
    public class FormationSetReq
    {
        public List<FormationSlot> Slots { get; set; } = new List<FormationSlot>();
    }

    public class FormationSetResp
    {
        public List<FormationSlot> Formation { get; set; } = new List<FormationSlot>();
    }

    // ---- 1301 GACHA_PULL ----
    public class GachaPullReq
    {
        public int BannerId { get; set; }
        public int Count { get; set; }
    }

    public class GachaReward
    {
        public int HeroId { get; set; }
        public int Rarity { get; set; }
        public bool IsNew { get; set; }
        public long HeroUid { get; set; }
        public int ShardItemId { get; set; }
        public int ShardCount { get; set; }
    }

    public class GachaPullResp
    {
        public List<GachaReward> Rewards { get; set; } = new List<GachaReward>();
        public List<HeroInfo> NewHeroes { get; set; } = new List<HeroInfo>();
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public long Gem { get; set; }
        public int Pity { get; set; }
    }

    // ---- 1401 BATTLE_START ----
    public class BattleStartReq
    {
        public int StageId { get; set; }
    }

    public class BattleStartResp
    {
        public BattleReport Report { get; set; }
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public List<EquipInfo> NewEquips { get; set; } = new List<EquipInfo>();
        public List<StageProgress> Stages { get; set; } = new List<StageProgress>();
        public long ExpGained { get; set; }
    }

    // ---- 1501 EQUIP_LIST / 1502 EQUIP_PUT_ON / 1503 EQUIP_TAKE_OFF ----
    public class EquipListReq { }

    public class EquipListResp
    {
        public List<EquipInfo> Equips { get; set; } = new List<EquipInfo>();
    }

    public class EquipPutOnReq
    {
        public long EquipUid { get; set; }
        public long HeroUid { get; set; }
    }

    public class EquipTakeOffReq
    {
        public long EquipUid { get; set; }
    }

    /// <summary>Response of 1502 and 1503: the changed equipment and the heroes whose stats changed.</summary>
    public class EquipChangeResp
    {
        public List<EquipInfo> Equips { get; set; } = new List<EquipInfo>();
        public List<HeroInfo> Heroes { get; set; } = new List<HeroInfo>();
    }

    // ---- 1604 IDLE_QUICK_INFO / 1605 IDLE_QUICK ----
    public class IdleQuickInfoReq { }

    public class IdleQuickInfoResp
    {
        public int FreeLeft { get; set; }
        public int BuysLeft { get; set; }
        /// <summary>Gem price of the next purchased use; 0 when no purchase is left.</summary>
        public long NextPrice { get; set; }
    }

    public class IdleQuickReq { }

    public class IdleQuickResp
    {
        public IdleQuickInfoResp Attempts { get; set; }
        public long GemSpent { get; set; }
        public long Gold { get; set; }
        public long HeroExp { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
    }

    // ---- 9001 ADMIN_SET_VIP ----
    public class AdminSetVipReq
    {
        public int Vip { get; set; }
    }

    public class AdminSetVipResp
    {
        public PlayerInfo Player { get; set; }
    }
}
