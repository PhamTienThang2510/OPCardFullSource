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
        public const int FormationSet = 1201;
        public const int GachaPull = 1301;
        public const int BattleStart = 1401;
    }

    /// <summary>docs/CONTRACT.md §1.</summary>
    public static class ErrorCodes
    {
        public const int Ok = 0;
        public const int InvalidSession = 1001;
        public const int InvalidParams = 1002;
        public const int InsufficientCurrency = 2001;
        public const int HeroNotFound = 2002;
        public const int MaxLevelReached = 2003;
        public const int StageLocked = 3001;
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
        public long Stamina { get; set; }
        public long StaminaMax { get; set; }
        /// <summary>Unix seconds of the next +1 stamina; 0 when full.</summary>
        public long NextStaminaAt { get; set; }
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
    }

    public class HeroInfo
    {
        public long Uid { get; set; }
        public int HeroId { get; set; }
        public int Level { get; set; }
        public int Star { get; set; }
        public int BreakLv { get; set; }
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
        public List<FormationSlot> Formation { get; set; } = new List<FormationSlot>();
        public List<StageProgress> Stages { get; set; } = new List<StageProgress>();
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
        public List<StageProgress> Stages { get; set; } = new List<StageProgress>();
        public long ExpGained { get; set; }
    }
}
