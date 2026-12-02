using System.Collections.Generic;
using GameProto.Core.Config;

namespace GameProto.Core.Battle
{
    /// <summary>docs/CONTRACT.md §3.</summary>
    public class BattleReport
    {
        public string BattleId { get; set; }
        public int StageId { get; set; }
        public ulong Seed { get; set; }
        public bool Win { get; set; }
        public int Stars { get; set; }
        public int Rounds { get; set; }
        public List<BattleUnitInfo> InitialUnits { get; set; } = new List<BattleUnitInfo>();
        public List<BattleEvent> Events { get; set; } = new List<BattleEvent>();
        public List<ItemStack> Rewards { get; set; } = new List<ItemStack>();
    }

    public class BattleUnitInfo
    {
        public int Uid { get; set; }
        public int Team { get; set; }
        public int Slot { get; set; }
        public int HeroId { get; set; }
        public int Level { get; set; }
        public int Star { get; set; }
        public long MaxHp { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int Spd { get; set; }
        public int CritRate { get; set; }
        public int CritDmg { get; set; }
        public int Dodge { get; set; }
        public long Power { get; set; }
    }

    public static class BattleEventTypes
    {
        public const string CastSkill = "CAST_SKILL";
        public const string BuffTick = "BUFF_TICK";
        public const string BuffExpire = "BUFF_EXPIRE";
        public const string Passive = "PASSIVE";
        public const string Controlled = "CONTROLLED";
        public const string Death = "DEATH";
    }

    /// <summary>One flat event type; fields that do not apply to a given <see cref="Type"/> are null.</summary>
    public class BattleEvent
    {
        public int Round { get; set; }
        public int ActorUid { get; set; }
        public string Type { get; set; }
        public int? SkillId { get; set; }
        public int? ActorRageAfter { get; set; }
        public List<int> SelfBuffs { get; set; }
        public List<BattleTarget> Targets { get; set; }
        public int? BuffId { get; set; }
        public long? Damage { get; set; }
        public long? Heal { get; set; }
        public long? HpAfter { get; set; }
    }

    public class BattleTarget
    {
        public int TargetUid { get; set; }
        public long Damage { get; set; }
        public long Heal { get; set; }
        public bool IsCrit { get; set; }
        public bool IsDodge { get; set; }
        public long HpAfter { get; set; }
        public int RageAfter { get; set; }
        public List<int> AppliedBuffs { get; set; } = new List<int>();
    }

    /// <summary>One combatant going into a battle.</summary>
    public class BattleUnitSpec
    {
        public int Slot { get; set; }
        public int HeroId { get; set; }
        public int Level { get; set; } = 1;
        public int Star { get; set; } = 1;
        public int BreakLv { get; set; }
        /// <summary>Liberation steps done (CONTRACT §4.1).</summary>
        public int LibStep { get; set; }
        /// <summary>Config ids of worn equipment (flat stat bonuses).</summary>
        public List<int> EquipIds { get; set; } = new List<int>();
        /// <summary>When set, this unit is a TAB_Monster enemy: stats come fixed from GameConfig.Monsters
        /// (u_InitialAttribute), not the hero level-growth formula, via that monster's own HeroId
        /// (skills/appearance only); HeroId/Level/Star/BreakLv/EquipIds/LibStep on this spec are ignored.</summary>
        public int? MonsterId { get; set; }
    }

    public class BattleSetup
    {
        public int StageId { get; set; }
        public List<BattleUnitSpec> Allies { get; set; } = new List<BattleUnitSpec>();
        public List<BattleUnitSpec> Enemies { get; set; } = new List<BattleUnitSpec>();

        /// <summary>Enemies come from the stage: monsterId refers to heroes.json, star 1, break 0 (CONTRACT §3.1.12).
        /// NOTE: stages.json's current 395 rows still store a HeroId here (pre-gói-9 scheme), not a TAB_Monster id
        /// from Configs/monsters.json — switching this to BattleUnitSpec.MonsterId must wait for gói A to
        /// regenerate stages.json with real monster ids; doing it now breaks every campaign stage's config load.</summary>
        public static BattleSetup ForStage(StageConfig stage, IEnumerable<BattleUnitSpec> allies)
        {
            var setup = new BattleSetup { StageId = stage.Id };
            setup.Allies.AddRange(allies);
            foreach (var e in stage.Enemies)
                setup.Enemies.Add(new BattleUnitSpec { Slot = e.Slot, HeroId = e.MonsterId, Level = e.Level, Star = 1, BreakLv = 0 });
            return setup;
        }
    }
}
