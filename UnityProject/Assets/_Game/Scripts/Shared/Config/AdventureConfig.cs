using System.Collections.Generic;

namespace GameProto.Core.Config
{
    // Configs/adventure.json: Adventure screen, Baratie (TAB_Instance) and Impel Down (TAB_ClimbTower).
    // Field names with s_/u_ prefixes or PascalCase are the original ones (markdown/adventure.md, baratie.md, impel-down.md).

    /// <summary>One TAB_AdventureOpen row (an entry of the Adventure screen).</summary>
    public class AdventureOpen
    {
        public int ID { get; set; }
        public string S_BtnName { get; set; }
        public string S_Name { get; set; }
        public string S_OpenUI { get; set; }
        /// <summary>[0] = player level needed. Wano's [105,110,110] extra values (world level) are not used.</summary>
        public List<int> U_OpenLv { get; set; } = new List<int>();
        public int WorldDay { get; set; }
    }

    /// <summary>Original item id → OPCard item id. <see cref="To"/> = 0: not granted (no OPCard equivalent yet).</summary>
    public class AdventureItemMap
    {
        public int From { get; set; }
        public int To { get; set; }
        public string Name { get; set; }
    }

    /// <summary>One TAB_Drop row.</summary>
    public class AdventureDropRow
    {
        public int DropID { get; set; }
        public int DropGroupID { get; set; }
        public int DropType { get; set; }
        public int DropItemID { get; set; }
        public long MinDropNum { get; set; }
        public long MaxDropNum { get; set; }
        public int Weight { get; set; }
    }

    /// <summary>The TAB_Monster columns the server needs. RoleShapesID is the hero (heroes.json id) the monster looks and fights as.</summary>
    public class AdventureMonster
    {
        public int ID { get; set; }
        public int Level { get; set; }
        public int RoleShapesID { get; set; }
        public long MonsterFightValue { get; set; }
    }

    /// <summary>One TAB_Instance row = one level (Difficulty 1..9) of a Baratie dish.</summary>
    public class BaratieLevel
    {
        public int ID { get; set; }
        public string S_Name { get; set; }
        public int Difficulty { get; set; }
        public int Formationid { get; set; }
        /// <summary>[[monsterId, originalSlot]...], originalSlot in 1..6.</summary>
        public List<List<int>> U_Monster { get; set; } = new List<List<int>>();
        public long FightValueRecommend { get; set; }
        public int ResDrop { get; set; }
    }

    public class BaratieDish
    {
        /// <summary>TAB_Instance Type 1..6.</summary>
        public int Type { get; set; }
        public string S_TypeName { get; set; }
        public int Sort { get; set; }
        /// <summary>TAB_Source NeedPlayerLv of the dish.</summary>
        public int NeedPlayerLv { get; set; }
        /// <summary>TAB_PurchaseTimes u_Price: Gem price of the (n+1)-th bought attempt of the day, last value repeats.</summary>
        public List<long> U_Price { get; set; } = new List<long>();
        /// <summary>Difficulty 1..9, ascending.</summary>
        public List<BaratieLevel> Levels { get; set; } = new List<BaratieLevel>();
    }

    public class BaratieConfig
    {
        /// <summary>Free attempts per dish per day (TAB_Vip 10031).</summary>
        public int FreePerDay { get; set; }
        /// <summary>Bought attempts per dish per day (TAB_Vip 10032 is per VIP level; OPCard has no VIP — assumption).</summary>
        public int BuyPerDay { get; set; }
        public List<BaratieDish> Dishes { get; set; } = new List<BaratieDish>();
    }

    /// <summary>One TAB_ClimbTower row (Type 1 = Impel Down) = floor <see cref="Level"/>.</summary>
    public class TowerFloor
    {
        public int ID { get; set; }
        public int Level { get; set; }
        public int Formationid { get; set; }
        public List<List<int>> U_Monster { get; set; } = new List<List<int>>();
        public long FightValueRecommend { get; set; }
        public int FirstDrop { get; set; }
        public int ResDrop { get; set; }
    }

    public class TowerConfig
    {
        /// <summary>Free raids per day (TAB_Vip 10021).</summary>
        public int FreeRaidsPerDay { get; set; }
        /// <summary>Bought raids per day (TAB_Vip 10022).</summary>
        public int BuyPerDay { get; set; }
        /// <summary>TAB_PurchaseTimes ID 1 u_Price: Gem price of the (n+1)-th bought raid, last value repeats.</summary>
        public List<long> U_Price { get; set; } = new List<long>();
        /// <summary>Floors 1..N, ascending.</summary>
        public List<TowerFloor> Floors { get; set; } = new List<TowerFloor>();
    }

    public class AdventureConfig
    {
        public List<AdventureOpen> Open { get; set; } = new List<AdventureOpen>();
        public List<AdventureItemMap> ItemMap { get; set; } = new List<AdventureItemMap>();
        public BaratieConfig Baratie { get; set; } = new BaratieConfig();
        public TowerConfig Tower { get; set; } = new TowerConfig();
        public List<AdventureMonster> Monsters { get; set; } = new List<AdventureMonster>();
        public List<AdventureDropRow> Drops { get; set; } = new List<AdventureDropRow>();
    }

    /// <summary>TAB_AdventureOpen IDs used by the server.</summary>
    public static class AdventureIds
    {
        public const int Baratie = 1;
        public const int ImpelDown = 2;
        public const int MaxDifficulty = 9;
    }
}
