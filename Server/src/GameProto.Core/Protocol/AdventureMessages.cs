using System.Collections.Generic;
using GameProto.Core.Battle;
using GameProto.Core.Config;

namespace GameProto.Core.Protocol
{
    // docs/CONTRACT.md §2.3 "Phiêu lưu": 2301.. Baratie (daily dishes), 2401.. Impel Down (tower).

    /// <summary>Today's attempt counters (free first, then Gem-bought).</summary>
    public class AttemptState
    {
        public int FreeLeft { get; set; }
        public int FreeMax { get; set; }
        public int BuysLeft { get; set; }
        public int BuyMax { get; set; }
        /// <summary>Gem price of the next bought attempt; 0 when no buy is left.</summary>
        public long NextPrice { get; set; }
    }

    // ---- 2301 BARATIE_INFO / 2302 BARATIE_FIGHT / 2303 BARATIE_SWEEP / 2304 BARATIE_SWEEP_FREE ----
    public class BaratieDishState
    {
        /// <summary>TAB_Instance Type 1..6.</summary>
        public int Type { get; set; }
        public bool Open { get; set; }
        public int NeedPlayerLv { get; set; }
        /// <summary>Highest cleared level 0..9.</summary>
        public int Level { get; set; }
        public int MaxLevel { get; set; }
        public AttemptState Attempts { get; set; }
        /// <summary>What one dinner gives now (ResDrop of Level; of level 1 while Level = 0).</summary>
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        /// <summary>Recommended power of the next level (Level+1); 0 at max level.</summary>
        public long NextFightValue { get; set; }
    }

    public class BaratieInfoReq { }

    public class BaratieInfoResp
    {
        public bool Open { get; set; }
        public int OpenLevel { get; set; }
        public List<BaratieDishState> Dishes { get; set; } = new List<BaratieDishState>();
        public long ResetAt { get; set; }
    }

    public class BaratieFightReq
    {
        public int Type { get; set; }
    }

    public class BaratieFightResp
    {
        public BattleReport Report { get; set; }
        public BaratieDishState Dish { get; set; }
        /// <summary>Gem paid (only on a win that used a bought attempt).</summary>
        public long GemSpent { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    public class BaratieSweepReq
    {
        public int Type { get; set; }
    }

    public class BaratieSweepResp
    {
        public BaratieDishState Dish { get; set; }
        public long GemSpent { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    public class BaratieSweepFreeReq { }

    public class BaratieSweepFreeResp
    {
        public List<BaratieDishState> Dishes { get; set; } = new List<BaratieDishState>();
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    // ---- 2401 TOWER_INFO / 2402 TOWER_FIGHT / 2403 TOWER_RAID / 2404 TOWER_RANK ----
    public class TowerFloorInfo
    {
        public int Floor { get; set; }
        public long FightValueRecommend { get; set; }
        public List<ItemStack> FirstRewards { get; set; } = new List<ItemStack>();
        public List<ItemStack> RaidRewards { get; set; } = new List<ItemStack>();
    }

    public class TowerState
    {
        public bool Open { get; set; }
        public int OpenLevel { get; set; }
        /// <summary>Highest cleared floor (0 = none).</summary>
        public int Floor { get; set; }
        public int MaxFloor { get; set; }
        /// <summary>Next floor to fight; null when every floor is cleared.</summary>
        public TowerFloorInfo Next { get; set; }
        public AttemptState Raids { get; set; }
        /// <summary>What one raid gives now (ResDrop of the highest cleared floor).</summary>
        public List<ItemStack> RaidRewards { get; set; } = new List<ItemStack>();
        public long ResetAt { get; set; }
    }

    public class TowerInfoReq { }

    public class TowerInfoResp
    {
        public TowerState Tower { get; set; }
    }

    public class TowerFightReq { }

    public class TowerFightResp
    {
        public BattleReport Report { get; set; }
        public TowerState Tower { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    public class TowerRaidReq { }

    public class TowerRaidResp
    {
        public TowerState Tower { get; set; }
        public long GemSpent { get; set; }
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
        public PlayerInfo Player { get; set; }
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    public class TowerRecord
    {
        public long PlayerId { get; set; }
        public string Name { get; set; }
        public long Power { get; set; }
        public int Rounds { get; set; }
        public long At { get; set; }
    }

    public class TowerRankReq
    {
        public int Floor { get; set; }
    }

    public class TowerRankResp
    {
        public int Floor { get; set; }
        /// <summary>Cleared with the lowest team power; null if nobody cleared it.</summary>
        public TowerRecord LowestPower { get; set; }
        /// <summary>Cleared in the fewest rounds; null if nobody cleared it.</summary>
        public TowerRecord Fastest { get; set; }
    }
}
