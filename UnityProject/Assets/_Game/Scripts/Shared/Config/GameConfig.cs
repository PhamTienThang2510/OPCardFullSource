using System;
using System.Collections.Generic;
using System.Linq;

namespace GameProto.Core.Config
{
    public class ConfigException : Exception
    {
        public IReadOnlyList<string> Errors { get; }

        public ConfigException(IReadOnlyList<string> errors)
            : base("Invalid config:\n - " + string.Join("\n - ", errors))
        {
            Errors = errors;
        }
    }

    /// <summary>
    /// All config tables, indexed by id. Built from already-deserialized lists so this class
    /// stays independent of any JSON library (the server and Unity each parse with their own).
    /// </summary>
    public class GameConfig
    {
        public IReadOnlyList<AttributeConfig> Attributes { get; }
        public IReadOnlyList<HeroConfig> HeroList { get; }
        public IReadOnlyList<SkillConfig> SkillList { get; }
        public IReadOnlyList<BuffConfig> BuffList { get; }
        public IReadOnlyList<StageConfig> StageList { get; } // sorted by id
        public IReadOnlyList<GachaBannerConfig> BannerList { get; }
        public ProgressionConfig Progression { get; }

        public IReadOnlyDictionary<int, AttributeConfig> AttributeById { get; }
        public IReadOnlyDictionary<int, HeroConfig> Heroes { get; }
        public IReadOnlyDictionary<int, SkillConfig> Skills { get; }
        public IReadOnlyDictionary<int, BuffConfig> Buffs { get; }
        public IReadOnlyDictionary<int, StageConfig> Stages { get; }
        public IReadOnlyDictionary<int, GachaBannerConfig> Banners { get; }

        public BattleRules Battle => Progression.Battle;

        public GameConfig(
            IEnumerable<AttributeConfig> attributes,
            IEnumerable<HeroConfig> heroes,
            IEnumerable<SkillConfig> skills,
            IEnumerable<BuffConfig> buffs,
            IEnumerable<StageConfig> stages,
            IEnumerable<GachaBannerConfig> banners,
            ProgressionConfig progression)
        {
            var errors = new List<string>();
            Attributes = Nn(attributes).ToList();
            HeroList = Nn(heroes).ToList();
            SkillList = Nn(skills).ToList();
            BuffList = Nn(buffs).ToList();
            StageList = Nn(stages).OrderBy(s => s.Id).ToList();
            BannerList = Nn(banners).ToList();
            Progression = progression;

            AttributeById = Index(Attributes, a => a.Id, "attributes", errors);
            Heroes = Index(HeroList, h => h.Id, "heroes", errors);
            Skills = Index(SkillList, s => s.Id, "skills", errors);
            Buffs = Index(BuffList, b => b.Id, "buffs", errors);
            Stages = Index(StageList, s => s.Id, "stages", errors);
            Banners = Index(BannerList, b => b.Id, "gacha", errors);

            Validate(errors);
            if (errors.Count > 0) throw new ConfigException(errors);
        }

        public int StartValue(int attrId) =>
            AttributeById.TryGetValue(attrId, out var a) ? a.StartValue : 0;

        /// <summary>The stage that must be cleared before <paramref name="stageId"/> unlocks, or null for the first stage.</summary>
        public StageConfig PreviousStage(int stageId)
        {
            StageConfig prev = null;
            foreach (var s in StageList)
            {
                if (s.Id == stageId) return prev;
                prev = s;
            }
            return null;
        }

        private static IEnumerable<T> Nn<T>(IEnumerable<T> src) => src ?? Enumerable.Empty<T>();

        private static Dictionary<int, T> Index<T>(IEnumerable<T> items, Func<T, int> key, string table, List<string> errors)
        {
            var map = new Dictionary<int, T>();
            foreach (var item in items)
            {
                var id = key(item);
                if (map.ContainsKey(id)) errors.Add($"{table}: duplicate id {id}");
                else map[id] = item;
            }
            return map;
        }

        private void Validate(List<string> e)
        {
            foreach (var id in new[] { AttrIds.Hp, AttrIds.Atk, AttrIds.Def, AttrIds.Spd, AttrIds.CritRate, AttrIds.CritDmg })
                if (!AttributeById.ContainsKey(id)) e.Add($"attributes: missing required attribute {id}");
            foreach (var a in Attributes)
                if (a.ValueType != "flat" && a.ValueType != "percent") e.Add($"attributes {a.Id}: bad valueType '{a.ValueType}'");

            foreach (var h in HeroList)
            {
                if (h.BaseStats == null || h.GrowthStats == null) e.Add($"heroes {h.Id}: missing baseStats/growthStats");
                if (h.SkillIds == null || h.SkillIds.Count == 0) { e.Add($"heroes {h.Id}: no skills"); continue; }
                foreach (var sid in h.SkillIds)
                    if (!Skills.ContainsKey(sid)) e.Add($"heroes {h.Id}: unknown skill {sid}");
                if (!h.SkillIds.Any(sid => Skills.TryGetValue(sid, out var s) && s.Type == SkillTypes.Normal))
                    e.Add($"heroes {h.Id}: needs at least one normal skill");
            }

            foreach (var s in SkillList)
            {
                if (s.Type != SkillTypes.Normal && s.Type != SkillTypes.Active && s.Type != SkillTypes.Passive)
                    e.Add($"skills {s.Id}: bad type '{s.Type}'");
                if (!TargetRules.IsValid(s.TargetRule)) e.Add($"skills {s.Id}: bad targetRule '{s.TargetRule}'");
                if (s.Cooldown < 0 || s.RageCost < 0 || s.DmgCoeff < 0) e.Add($"skills {s.Id}: negative cooldown/rageCost/dmgCoeff");
                foreach (var bid in s.BuffIds ?? new List<int>())
                    if (!Buffs.ContainsKey(bid)) e.Add($"skills {s.Id}: unknown buff {bid}");
            }

            foreach (var b in BuffList)
            {
                if (!BuffTypes.IsValid(b.Type)) e.Add($"buffs {b.Id}: bad type '{b.Type}'");
                if (b.Duration < 1) e.Add($"buffs {b.Id}: duration must be >= 1");
                if (b.StackMax < 1) e.Add($"buffs {b.Id}: stackMax must be >= 1");
                foreach (var m in b.StatMods ?? new List<StatMod>())
                    if (!AttributeById.ContainsKey(m.AttrId)) e.Add($"buffs {b.Id}: unknown attrId {m.AttrId}");
            }

            foreach (var st in StageList)
            {
                if (st.Enemies == null || st.Enemies.Count == 0) { e.Add($"stages {st.Id}: no enemies"); continue; }
                foreach (var en in st.Enemies)
                {
                    if (!Heroes.ContainsKey(en.MonsterId)) e.Add($"stages {st.Id}: unknown monsterId {en.MonsterId}");
                    if (en.Slot < 1 || en.Slot > 5) e.Add($"stages {st.Id}: slot {en.Slot} out of 1..5");
                    if (en.Level < 1) e.Add($"stages {st.Id}: level must be >= 1");
                }
                if (st.Enemies.Select(x => x.Slot).Distinct().Count() != st.Enemies.Count) e.Add($"stages {st.Id}: duplicate slot");
                if (st.PlayerExp < 0) e.Add($"stages {st.Id}: playerExp must be >= 0");
            }

            var p = Progression;
            if (p == null) { e.Add("progression: missing"); return; }
            if (p.MaxLevel < 1) e.Add("progression: maxLevel must be >= 1");
            if (p.MaxStar < 1 || p.StarMultipliers == null || p.StarMultipliers.Count != p.MaxStar)
                e.Add("progression: starMultipliers must have maxStar entries");
            if (p.StarUpShards == null || p.StarUpShards.Count != p.MaxStar - 1)
                e.Add("progression: starUpShards must have maxStar - 1 entries");
            if (p.BreakMultipliers == null || p.BreakMultipliers.Count == 0) e.Add("progression: breakMultipliers empty");
            if (p.PlayerMaxLevel < 1) e.Add("progression: playerMaxLevel must be >= 1");
            if (p.PlayerExpToNext == null || p.PlayerExpToNext.Count != p.PlayerMaxLevel - 1 || p.PlayerExpToNext.Any(x => x <= 0))
                e.Add("progression: playerExpToNext must have playerMaxLevel - 1 positive entries");
            if (p.StaminaMax < 1) e.Add("progression: staminaMax must be >= 1");
            if (p.StaminaRegenSeconds < 1) e.Add("progression: staminaRegenSeconds must be >= 1");
            if (p.Battle == null) e.Add("progression: battle rules missing");
            else
            {
                if (p.Battle.MaxRounds < 1) e.Add("progression.battle: maxRounds must be >= 1");
                if (p.Battle.DefBase < 1) e.Add("progression.battle: defBase must be >= 1");
            }
            if (p.NewAccount == null) e.Add("progression: newAccount missing");
            else
            {
                foreach (var hid in p.NewAccount.HeroIds)
                    if (!Heroes.ContainsKey(hid)) e.Add($"progression.newAccount: unknown hero {hid}");
                foreach (var hid in p.NewAccount.Formation)
                    if (!p.NewAccount.HeroIds.Contains(hid)) e.Add($"progression.newAccount: formation hero {hid} not in heroIds");
                if (p.NewAccount.Formation.Count > 5) e.Add("progression.newAccount: formation has more than 5 slots");
            }

            foreach (var g in BannerList)
            {
                if (g.RarityRates == null || g.RarityRates.Count == 0) { e.Add($"gacha {g.Id}: no rarityRates"); continue; }
                if (g.RarityRates.Sum(r => r.Rate) != 10000) e.Add($"gacha {g.Id}: rarityRates must sum to 10000");
                foreach (var hid in g.HeroIds)
                    if (!Heroes.ContainsKey(hid)) e.Add($"gacha {g.Id}: unknown hero {hid}");
                foreach (var r in g.RarityRates)
                    if (!g.HeroIds.Any(hid => Heroes.TryGetValue(hid, out var h) && h.Rarity == r.Rarity))
                        e.Add($"gacha {g.Id}: no hero of rarity {r.Rarity}");
                if (g.PityPulls < 1) e.Add($"gacha {g.Id}: pityPulls must be >= 1");
            }
        }
    }
}
