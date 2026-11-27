using System.Collections.Generic;

namespace GameProto.Core.Config
{
    // Plain models mirroring Configs/*.json (docs/CONTRACT.md §4).
    // Property names are PascalCase; both serializers (System.Text.Json on the server,
    // Newtonsoft on the client) map them from camelCase JSON.

    public static class AttrIds
    {
        public const int Hp = 1;
        public const int Atk = 2;
        public const int Def = 3;
        public const int Spd = 4;
        public const int CritRate = 101;
        public const int CritDmg = 102;
    }

    public class AttributeConfig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ValueType { get; set; } // "flat" | "percent"
        public int StartValue { get; set; }
        public double PowerWeight { get; set; }

        public bool IsPercent => ValueType == "percent";
    }

    public class StatBlock
    {
        public int Hp { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int Spd { get; set; }
    }

    public class HeroConfig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Element { get; set; }
        public int Rarity { get; set; }
        public StatBlock BaseStats { get; set; }
        public StatBlock GrowthStats { get; set; }
        public List<int> SkillIds { get; set; } = new List<int>();
    }

    public static class SkillTypes
    {
        public const string Normal = "normal";
        public const string Active = "active";
        public const string Passive = "passive";
    }

    public static class TargetRules
    {
        public const string FrontSingle = "front_single";
        public const string AllEnemies = "all_enemies";
        public const string AllAllies = "all_allies";
        public const string Self = "self";

        public static bool IsValid(string rule) =>
            rule == FrontSingle || rule == AllEnemies || rule == AllAllies || rule == Self;

        public static bool TargetsAllies(string rule) => rule == AllAllies || rule == Self;
    }

    public class SkillConfig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Cooldown { get; set; }
        public int RageCost { get; set; }
        public double DmgCoeff { get; set; }
        public string TargetRule { get; set; }
        public List<int> BuffIds { get; set; } = new List<int>();
        public string AnimKey { get; set; }
        public string FxKey { get; set; }
    }

    public static class BuffTypes
    {
        public const string Buff = "buff";
        public const string Debuff = "debuff";
        public const string Dot = "dot";
        public const string Hot = "hot";
        public const string Shield = "shield";
        public const string Cc = "cc";

        public static bool IsValid(string t) =>
            t == Buff || t == Debuff || t == Dot || t == Hot || t == Shield || t == Cc;

        /// <summary>buff / hot / shield go on allies; debuff / dot / cc go on enemies.</summary>
        public static bool IsPositive(string t) => t == Buff || t == Hot || t == Shield;
    }

    public class StatMod
    {
        public int AttrId { get; set; }
        public int Percent { get; set; } // bp
    }

    public class BuffConfig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Duration { get; set; }
        public int StackMax { get; set; }
        public int Value { get; set; } // bp, used by dot / hot / shield
        public List<StatMod> StatMods { get; set; } = new List<StatMod>();
    }

    public class ItemStack
    {
        public int ItemId { get; set; }
        public long Count { get; set; }

        public ItemStack() { }
        public ItemStack(int itemId, long count) { ItemId = itemId; Count = count; }
    }

    public class StageEnemy
    {
        public int Slot { get; set; }
        public int MonsterId { get; set; }
        public int Level { get; set; }
    }

    public class StageConfig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Chapter { get; set; }
        public int PlayerExp { get; set; }
        public List<StageEnemy> Enemies { get; set; } = new List<StageEnemy>();
        public List<ItemStack> FirstRewards { get; set; } = new List<ItemStack>();
        public List<ItemStack> DropRewards { get; set; } = new List<ItemStack>();
    }

    public class NewAccountConfig
    {
        public string Name { get; set; }
        public long Gold { get; set; }
        public long Gem { get; set; }
        public long Stamina { get; set; }
        public List<int> HeroIds { get; set; } = new List<int>();
        public List<int> Formation { get; set; } = new List<int>();
    }

    public class BattleRules
    {
        public int MaxRounds { get; set; }
        public int MaxRage { get; set; }
        public int RageOnAttack { get; set; }
        public int RageOnHit { get; set; }
        public int DefBase { get; set; }
        public int DefFactor { get; set; }
        public int StaminaCost { get; set; }
    }

    public class ProgressionConfig
    {
        public int MaxLevel { get; set; }
        public int MaxStar { get; set; }
        public int LevelUpGoldPerLevel { get; set; }
        public List<int> StarMultipliers { get; set; } = new List<int>();
        public List<int> BreakMultipliers { get; set; } = new List<int>();
        public List<int> StarUpShards { get; set; } = new List<int>();
        public int PlayerMaxLevel { get; set; } = 1;
        public List<int> PlayerExpToNext { get; set; } = new List<int>();
        public int StaminaMax { get; set; }
        public int StaminaRegenSeconds { get; set; }
        public NewAccountConfig NewAccount { get; set; }
        public BattleRules Battle { get; set; }
    }

    public class RarityRate
    {
        public int Rarity { get; set; }
        public int Rate { get; set; } // bp
    }

    public class GachaBannerConfig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CostGem1 { get; set; }
        public int CostGem10 { get; set; }
        public int PityPulls { get; set; }
        public int DuplicateShards { get; set; }
        public List<RarityRate> RarityRates { get; set; } = new List<RarityRate>();
        public List<int> HeroIds { get; set; } = new List<int>();
    }
}
