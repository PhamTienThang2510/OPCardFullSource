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
        public const int CritRate = 102;
        public const int CritDmg = 106;
        public const int Dodge = 104;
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
        /// <summary>Kept for display only; no longer affects battle (faction counters use <see cref="HeroRace"/>).</summary>
        public string Element { get; set; }
        public int Rarity { get; set; }
        /// <summary>Faction, original field name of markdown/heroes.md: 1 Freedom, 2 Enthusiasm, 3 Order, 4 Creation, 5 Doom,
        /// 7 Roger/Shiki/Rayleigh; 0 (default) = no faction, counters nobody. Looked up in progression.battle.raceRestraint.</summary>
        public int HeroRace { get; set; }
        /// <summary>Star a player's hero starts at when first obtained (new account, gacha, hero gift); 1..maxStar, default 1.
        /// Keeps the original field name of markdown/heroes.md (CONTRACT §4). Monsters and arena bots do not use it.</summary>
        public int InitialStar { get; set; } = 1;
        public StatBlock BaseStats { get; set; }
        public StatBlock GrowthStats { get; set; }
        public List<int> SkillIds { get; set; } = new List<int>();
        /// <summary>Client-only: folder name of the battle model under AssetResources/Heros/ (CONTRACT §4). Ignored by the server.</summary>
        public string ModelKey { get; set; }
        /// <summary>markdown/breakthrough.md TAB_BreakThrough id; looks up progression.breakTables. Null = no break ladder (e.g. a hero not yet assigned one).</summary>
        public int? BreakId { get; set; }
    }

    public static class SkillTypes
    {
        public const string Normal = "normal";
        public const string Active = "active";
        public const string Passive = "passive";
    }

    public static class SkillTriggers
    {
        public const string BattleStart = "battle_start";
        public const string HpBelow = "hp_below";
        /// <summary>Permanent statBonuses added when the unit is created; no event.</summary>
        public const string Always = "always";

        public static bool IsValid(string t) => t == BattleStart || t == HpBelow || t == Always;
    }

    public static class TargetRules
    {
        public const string FrontSingle = "front_single";
        public const string AllEnemies = "all_enemies";
        public const string AllAllies = "all_allies";
        public const string Self = "self";
        public const string FrontRow = "front_row";
        public const string BackRow = "back_row";
        public const string LargestRow = "largest_row";
        public const string RandomEnemies = "random_enemies";
        public const string HighestAtk = "highest_atk";
        public const string LowestHp = "lowest_hp";
        public const string LowestDef = "lowest_def";
        public const string AllyLowestHp = "ally_lowest_hp";
        public const string AllyHighestAtk = "ally_highest_atk";

        /// <summary>Slots 1..FrontRowMaxSlot are the front row (same as the client battle layout).</summary>
        public const int FrontRowMaxSlot = 2;

        public static bool IsValid(string rule) =>
            rule == FrontSingle || rule == AllEnemies || rule == AllAllies || rule == Self ||
            rule == FrontRow || rule == BackRow || rule == LargestRow || rule == RandomEnemies ||
            rule == HighestAtk || rule == LowestHp || rule == LowestDef || rule == AllyLowestHp || rule == AllyHighestAtk;

        public static bool TargetsAllies(string rule) => rule == AllAllies || rule == Self || rule == AllyLowestHp || rule == AllyHighestAtk;

        /// <summary>Rules that pick targetCount units (0 = 1).</summary>
        public static bool UsesCount(string rule) =>
            rule == RandomEnemies || rule == HighestAtk || rule == LowestHp || rule == LowestDef || rule == AllyLowestHp || rule == AllyHighestAtk;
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
        /// <summary>Passive skills only: "battle_start" | "hp_below".</summary>
        public string Trigger { get; set; }
        /// <summary>hp_below: fires when HP drops under this share of MaxHP (bp).</summary>
        public int TriggerValue { get; set; }
        /// <summary>Number of targets for random_enemies / highest_atk / lowest_hp / ... (0 = 1).</summary>
        public int TargetCount { get; set; }
        /// <summary>Heal on ally targets: ATK × healCoeff.</summary>
        public double HealCoeff { get; set; }
        /// <summary>Active skills: first round the skill may be used (0 = any).</summary>
        public int StartRound { get; set; }
        /// <summary>Active skills: the ready skill with the highest priority is used (ties: skillIds order).</summary>
        public int Priority { get; set; }
        /// <summary>Buffs put on the caster after the cast, whatever their type (e.g. self stun, self shield).</summary>
        public List<int> SelfBuffIds { get; set; } = new List<int>();
        /// <summary>trigger "always": permanent stat bonuses (engine attrIds).</summary>
        public List<StatBonus> StatBonuses { get; set; } = new List<StatBonus>();
        /// <summary>Client display text (s_Describe).</summary>
        public string Desc { get; set; }
        /// <summary>TAB_Skill row this skill was generated from (markdown/hero_skills.md).</summary>
        public int SourceId { get; set; }
    }

    public class StatBonus
    {
        public int AttrId { get; set; }
        public int Value { get; set; }
        /// <summary>true: value is bp of the stat; false: flat (bp for crit/critDmg/dodge).</summary>
        public bool Percent { get; set; }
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
        /// <summary>Chance (bp) that a debuff / dot / cc lands on each enemy target.</summary>
        public int Chance { get; set; } = 10000;
        public List<StatMod> StatMods { get; set; } = new List<StatMod>();
        /// <summary>shield only: what value (bp) is taken from — "atk" (default), "max_hp", "damage" (damage of the cast).</summary>
        public string ValueBase { get; set; }
    }

    public static class ShieldBases
    {
        public const string Atk = "atk";
        public const string MaxHp = "max_hp";
        public const string Damage = "damage";

        public static bool IsValid(string b) => b == null || b == Atk || b == MaxHp || b == Damage;
    }

    public class ItemStack
    {
        public int ItemId { get; set; }
        public long Count { get; set; }

        public ItemStack() { }
        public ItemStack(int itemId, long count) { ItemId = itemId; Count = count; }
    }

    public static class EquipSlots
    {
        public const string Weapon = "weapon";
        public const string Armor = "armor";
        public const string Accessory = "accessory";
        public static readonly string[] All = { Weapon, Armor, Accessory };

        public static bool IsValid(string slot) => slot == Weapon || slot == Armor || slot == Accessory;
    }

    public class EquipStat
    {
        public int AttrId { get; set; }
        /// <summary>Flat amount for flat attributes, bp for percent attributes.</summary>
        public int Value { get; set; }
    }

    public class EquipConfig
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slot { get; set; }
        public int Rarity { get; set; }
        public List<EquipStat> Stats { get; set; } = new List<EquipStat>();
    }

    public class EquipDrop
    {
        public int EquipId { get; set; }
        public int Chance { get; set; } // bp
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
        public int OpenLevel { get; set; } = 1;
        public int PlayerExp { get; set; }
        /// <summary>Player EXP granted only the first time this stage is won (markdown/campaign.md: TAB_Drop DropItemID 8004 of the firstClear group), on top of PlayerExp.</summary>
        public int FirstClearPlayerExp { get; set; }
        public List<StageEnemy> Enemies { get; set; } = new List<StageEnemy>();
        public List<ItemStack> FirstRewards { get; set; } = new List<ItemStack>();
        public List<ItemStack> DropRewards { get; set; } = new List<ItemStack>();
        public List<EquipDrop> EquipDrops { get; set; } = new List<EquipDrop>();
    }

    /// <summary>One TAB_Monster row (markdown/monsters.md), used by stages to build PvE enemies with fixed stats
    /// (u_InitialAttribute) instead of the hero level-growth formula. HeroId only supplies skills/appearance.</summary>
    public class MonsterConfig
    {
        public int Id { get; set; }
        /// <summary>Display only; does not affect stats.</summary>
        public int Level { get; set; }
        public int HeroId { get; set; }
        public long FightValue { get; set; }
        public MonsterStats Stats { get; set; } = new MonsterStats();
        public long Hp => Stats.Hp;
        public int Atk => Stats.Atk;
        public int Def => Stats.Def;
        public int Spd => Stats.Spd;
    }

    /// <summary>u_InitialAttribute codes 2/3/4/5; CritRate/CritDmg/Dodge are not modeled separately by the battle
    /// engine yet (BattleEngine.CreateMonsterUnit uses the engine's default baselines instead).</summary>
    public class MonsterStats
    {
        public long Hp { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int Spd { get; set; }
        public int CritRate { get; set; }
        public int CritDmg { get; set; }
        public int Dodge { get; set; }
    }

    public class NewAccountConfig
    {
        public string Name { get; set; }
        public long Gold { get; set; }
        public long Gem { get; set; }
        public List<int> HeroIds { get; set; } = new List<int>();
        public List<int> Formation { get; set; } = new List<int>();
        public List<int> EquipIds { get; set; } = new List<int>();
        /// <summary>Items granted on account creation (e.g. hero EXP material 8001).</summary>
        public List<ItemStack> Items { get; set; } = new List<ItemStack>();
    }

    public class LiberationConfig
    {
        /// <summary>u_Consume2 item paid as Ascension Crystal (original id 1001, not player.Gold despite the old field name).</summary>
        public int CrystalItemId { get; set; }
        /// <summary>u_Consume2 item paid as the fixed liberation material (id 1032); not hero-specific, unlike ItemIds.ShardOf.</summary>
        public int ShardItemId { get; set; }
        /// <summary>Growth bonus per step (bp) for each stat whose Racial*Multiple is above 0 (s_Explain: "Wachstum: 10%").</summary>
        public int GrowthBonusBp { get; set; }
        /// <summary>StarLevel/StarStep 13/1 ... 15/1; libStep = k stands on steps[k]; the last row is the end.</summary>
        public List<LiberationStep> Steps { get; set; } = new List<LiberationStep>();
    }

    /// <summary>One row of markdown/hero_liberation.md (shared by every StarID). Original field names.</summary>
    public class LiberationStep
    {
        public int StarLevel { get; set; }
        public int StarStep { get; set; }
        public string S_StepDesc { get; set; }
        public int RacialLifeMultiple { get; set; }
        public int RacialAttMultiple { get; set; }
        /// <summary>[[attrId (attributes.md: 2 HP, 3 ATK, 4 DEF, 5 SPD), value]] gained by doing this step.</summary>
        public List<List<int>> U_Attribute { get; set; } = new List<List<int>>();
        /// <summary>[[itemId, count]] paid by doing this step; [[]] on the last row.</summary>
        public List<List<int>> U_Consume2 { get; set; } = new List<List<int>>();
        public List<List<int>> U_NeedStar { get; set; } = new List<List<int>>();
        public string S_Explain { get; set; }
    }

    /// <summary>One row of markdown/hero_exp.md. Field names are the original ones (JSON: Level, Exp, u_Consume).</summary>
    public class HeroExpRow
    {
        public int Level { get; set; }
        /// <summary>Hero EXP material (ItemIds.HeroExpMaterial) spent to go from Level to Level + 1.</summary>
        public long Exp { get; set; }
        /// <summary>[[itemId, count], ...] spent to go from Level to Level + 1 (itemId already remapped to OPCard space, e.g. Gold = 1).</summary>
        public List<List<long>> U_Consume { get; set; } = new List<List<long>>();
    }

    public class BreakCost
    {
        public long Gold { get; set; }
        /// <summary>Ascension Crystal (ItemIds.AscensionCrystal), markdown/breakthrough.md u_NeedItem id 1001.</summary>
        public int Crystal { get; set; }
    }

    /// <summary>One markdown/breakthrough.md TAB_BreakThrough row for a given breakId.</summary>
    public class BreakTableRow
    {
        public int BreakLv { get; set; }
        public int LevelCap { get; set; }
        public long LifeMultiple { get; set; }
        public long AtkMultiple { get; set; }
        /// <summary>[[attrId, value], ...] flat bonus gained on reaching this break level (attributes.md ids 1..4); empty at breakLv 0.</summary>
        public List<List<int>> AddAbility { get; set; } = new List<List<int>>();
        /// <summary>Cost to reach this break level from the previous one; null on the last row (nothing further to break into).</summary>
        public BreakCost Cost { get; set; }
    }

    /// <summary>One TAB_RaceRestraint row (markdown/race-restraint.md), original field names.</summary>
    public class RaceRestraint
    {
        public int Race { get; set; }
        public int Restraint { get; set; }
        /// <summary>Bonus damage in bp when a <see cref="Race"/> attacker hits a <see cref="Restraint"/> target.</summary>
        public int Hurt { get; set; }
        /// <summary>Kept from the source table; not used yet (meaning unconfirmed).</summary>
        public int Hit { get; set; }
    }

    public class BattleRules
    {
        public int MaxRounds { get; set; }
        public int MaxRage { get; set; }
        public int RageOnAttack { get; set; }
        public int RageOnHit { get; set; }
        public int DefBase { get; set; }
        public int DefFactor { get; set; }
        /// <summary>Faction counters (TAB_RaceRestraint): base damage * (10000 + Hurt) / 10000; no row = unchanged.</summary>
        public List<RaceRestraint> RaceRestraint { get; set; } = new List<RaceRestraint>();
    }

    public class ProgressionConfig
    {
        public int MaxLevel { get; set; }
        public int MaxStar { get; set; }
        /// <summary>markdown/hero_exp.md verbatim: row Level = L holds the cost of going from L to L + 1 (CONTRACT §2.3).</summary>
        public List<HeroExpRow> HeroExp { get; set; } = new List<HeroExpRow>();
        /// <summary>Hero liberation ladder (markdown/hero_liberation.md, CONTRACT §2.3 HERO_LIBERATE).</summary>
        public LiberationConfig Liberation { get; set; }
        public List<int> StarMultipliers { get; set; } = new List<int>();
        /// <summary>markdown/breakthrough.md ladders, one per breakId (CONTRACT §4 breakTables).</summary>
        public Dictionary<int, List<BreakTableRow>> BreakTables { get; set; } = new Dictionary<int, List<BreakTableRow>>();
        public List<int> StarUpShards { get; set; } = new List<int>();
        public int PlayerMaxLevel { get; set; } = 1;
        public List<int> PlayerExpToNext { get; set; } = new List<int>();
        public NewAccountConfig NewAccount { get; set; }
        public BattleRules Battle { get; set; }
        /// <summary>Time zone of the daily reset, in minutes east of UTC (420 = 00:00 in Vietnam).</summary>
        public int DailyResetUtcOffsetMinutes { get; set; }
        public SignInConfig SignIn { get; set; }
        public IdleConfig Idle { get; set; }
        public MailConfig Mail { get; set; }
        public ShopConfig Shop { get; set; }
        public ArenaConfig Arena { get; set; }
        /// <summary>Shards (1000 + heroId) given instead of a hero reward the player already owns.</summary>
        public int HeroDuplicateShards { get; set; }
        public WheelConfig Wheel { get; set; }
        public GoldExchangeConfig GoldExchange { get; set; }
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
