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
        public IReadOnlyList<EquipConfig> EquipList { get; }
        public ProgressionConfig Progression { get; }
        /// <summary>Configs/adventure.json (Baratie, Impel Down). Empty tables when not given.</summary>
        public AdventureTables Adventure { get; }
        /// <summary>Configs/monsters.json (TAB_Monster, markdown/monsters.md): fixed PvE stats by monster id.</summary>
        public IReadOnlyList<MonsterConfig> MonsterList { get; }

        public IReadOnlyDictionary<int, AttributeConfig> AttributeById { get; }
        public IReadOnlyDictionary<int, HeroConfig> Heroes { get; }
        public IReadOnlyDictionary<int, SkillConfig> Skills { get; }
        public IReadOnlyDictionary<int, BuffConfig> Buffs { get; }
        public IReadOnlyDictionary<int, StageConfig> Stages { get; }
        public IReadOnlyDictionary<int, GachaBannerConfig> Banners { get; }
        public IReadOnlyDictionary<int, EquipConfig> Equips { get; }
        public IReadOnlyDictionary<int, MonsterConfig> Monsters { get; }

        public BattleRules Battle => Progression.Battle;

        public GameConfig(
            IEnumerable<AttributeConfig> attributes,
            IEnumerable<HeroConfig> heroes,
            IEnumerable<SkillConfig> skills,
            IEnumerable<BuffConfig> buffs,
            IEnumerable<StageConfig> stages,
            IEnumerable<GachaBannerConfig> banners,
            ProgressionConfig progression,
            IEnumerable<EquipConfig> equips,
            AdventureConfig adventure = null,
            IEnumerable<MonsterConfig> monsters = null)
        {
            var errors = new List<string>();
            Attributes = Nn(attributes).ToList();
            HeroList = Nn(heroes).ToList();
            SkillList = Nn(skills).ToList();
            BuffList = Nn(buffs).ToList();
            StageList = Nn(stages).OrderBy(s => s.Id).ToList();
            BannerList = Nn(banners).ToList();
            EquipList = Nn(equips).ToList();
            MonsterList = Nn(monsters).ToList();
            Progression = progression;

            AttributeById = Index(Attributes, a => a.Id, "attributes", errors);
            Heroes = Index(HeroList, h => h.Id, "heroes", errors);
            Skills = Index(SkillList, s => s.Id, "skills", errors);
            Buffs = Index(BuffList, b => b.Id, "buffs", errors);
            Stages = Index(StageList, s => s.Id, "stages", errors);
            Banners = Index(BannerList, b => b.Id, "gacha", errors);
            Equips = Index(EquipList, x => x.Id, "equips", errors);
            Monsters = Index(MonsterList, m => m.Id, "monsters", errors);
            Adventure = new AdventureTables(adventure, Heroes, errors);
            _adventureItems = new HashSet<int>(Adventure.AllMappedRewards().Select(r => r.ItemId)
                .Where(id => id > Rules.ItemIds.Stamina && id < Rules.ItemIds.EquipBase));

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
                if (h.Id < 1 || Rules.ItemIds.ShardOf(h.Id) >= Rules.ItemIds.EquipBase)
                    e.Add($"heroes {h.Id}: id must be 1..{Rules.ItemIds.EquipBase - Rules.ItemIds.ShardBase - 1} so its shard id stays below the equipment range");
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
                if (s.TargetCount < 0 || s.HealCoeff < 0 || s.StartRound < 0) e.Add($"skills {s.Id}: negative targetCount/healCoeff/startRound");
                if (s.TargetCount > 0 && !TargetRules.UsesCount(s.TargetRule)) e.Add($"skills {s.Id}: targetCount needs a counted targetRule");
                foreach (var b in s.StatBonuses ?? new List<StatBonus>())
                    if (b.AttrId != AttrIds.Hp && b.AttrId != AttrIds.Atk && b.AttrId != AttrIds.Def && b.AttrId != AttrIds.Spd &&
                        b.AttrId != AttrIds.CritRate && b.AttrId != AttrIds.CritDmg && b.AttrId != AttrIds.Dodge)
                        e.Add($"skills {s.Id}: statBonuses attrId {b.AttrId} is not an engine attribute");
                if ((s.StatBonuses?.Count ?? 0) > 0 && s.Trigger != SkillTriggers.Always) e.Add($"skills {s.Id}: statBonuses need trigger 'always'");
                foreach (var bid in s.SelfBuffIds ?? new List<int>())
                    if (!Buffs.ContainsKey(bid)) e.Add($"skills {s.Id}: unknown self buff {bid}");
                foreach (var bid in s.BuffIds ?? new List<int>())
                    if (!Buffs.ContainsKey(bid)) e.Add($"skills {s.Id}: unknown buff {bid}");
                if (s.Type == SkillTypes.Passive)
                {
                    if (!SkillTriggers.IsValid(s.Trigger)) e.Add($"skills {s.Id}: passive needs trigger battle_start|hp_below|always, got '{s.Trigger}'");
                    else if (s.Trigger == SkillTriggers.HpBelow && (s.TriggerValue < 1 || s.TriggerValue > 9999))
                        e.Add($"skills {s.Id}: hp_below triggerValue must be 1..9999");
                }
                else if (s.Trigger != null) e.Add($"skills {s.Id}: only passive skills have a trigger");
            }

            foreach (var b in BuffList)
            {
                if (!BuffTypes.IsValid(b.Type)) e.Add($"buffs {b.Id}: bad type '{b.Type}'");
                if (b.Duration < 1) e.Add($"buffs {b.Id}: duration must be >= 1");
                if (b.StackMax < 1) e.Add($"buffs {b.Id}: stackMax must be >= 1");
                if (b.Chance < 1 || b.Chance > 10000) e.Add($"buffs {b.Id}: chance must be 1..10000");
                if (!ShieldBases.IsValid(b.ValueBase) || (b.ValueBase != null && b.Type != BuffTypes.Shield))
                    e.Add($"buffs {b.Id}: valueBase must be atk|max_hp|damage and only on shield buffs");
                foreach (var m in b.StatMods ?? new List<StatMod>())
                    if (!AttributeById.ContainsKey(m.AttrId)) e.Add($"buffs {b.Id}: unknown attrId {m.AttrId}");
            }

            foreach (var st in StageList)
            {
                if (st.Enemies == null || st.Enemies.Count == 0) { e.Add($"stages {st.Id}: no enemies"); continue; }
                foreach (var en in st.Enemies)
                {
                    if (!Monsters.ContainsKey(en.MonsterId)) e.Add($"stages {st.Id}: unknown monsterId {en.MonsterId}");
                    if (en.Slot < 1 || en.Slot > 5) e.Add($"stages {st.Id}: slot {en.Slot} out of 1..5");
                    if (en.Level < 1) e.Add($"stages {st.Id}: level must be >= 1");
                }
                if (st.Enemies.Select(x => x.Slot).Distinct().Count() != st.Enemies.Count) e.Add($"stages {st.Id}: duplicate slot");
                if (st.PlayerExp < 0) e.Add($"stages {st.Id}: playerExp must be >= 0");
                if (st.FirstClearPlayerExp < 0) e.Add($"stages {st.Id}: firstClearPlayerExp must be >= 0");
                if (st.OpenLevel < 1) e.Add($"stages {st.Id}: openLevel must be >= 1");
                ValidateRewards(st.FirstRewards, $"stages {st.Id} firstRewards", e, allowEmpty: true);
                ValidateRewards(st.DropRewards, $"stages {st.Id} dropRewards", e, allowEmpty: true);
                foreach (var d in st.EquipDrops ?? new List<EquipDrop>())
                {
                    if (!Equips.ContainsKey(d.EquipId)) e.Add($"stages {st.Id}: unknown equip {d.EquipId}");
                    if (d.Chance < 0 || d.Chance > 10000) e.Add($"stages {st.Id}: equip drop chance must be 0..10000");
                }
            }

            foreach (var m in MonsterList)
            {
                if (!Heroes.ContainsKey(m.HeroId)) e.Add($"monsters {m.Id}: HeroId {m.HeroId} is not a hero");
                if (m.Level < 1) e.Add($"monsters {m.Id}: level must be >= 1");
                if (m.Hp < 1 || m.Atk < 0 || m.Def < 0 || m.Spd < 0) e.Add($"monsters {m.Id}: hp must be >= 1, atk/def/spd must be >= 0");
            }
            foreach (var kv in Adventure.Monsters)
            {
                var (id, am) = (kv.Key, kv.Value);
                if (!Monsters.TryGetValue(id, out var mon)) { e.Add($"adventure.monsters {id}: no matching monsters.json entry (fixed PvE stats, goi 9)"); continue; }
                if (am.RoleShapesID != mon.HeroId) e.Add($"adventure.monsters {id}: RoleShapesID {am.RoleShapesID} does not match monsters.json HeroId {mon.HeroId}");
                if (am.Level != mon.Level) e.Add($"adventure.monsters {id}: Level {am.Level} does not match monsters.json Level {mon.Level}");
            }

            var p = Progression;
            if (p == null) { e.Add("progression: missing"); return; }
            if (p.MaxLevel < 1) e.Add("progression: maxLevel must be >= 1");
            if (p.MaxStar < 1 || p.StarMultipliers == null || p.StarMultipliers.Count != p.MaxStar)
                e.Add("progression: starMultipliers must have maxStar entries");
            if (p.StarUpShards == null || p.StarUpShards.Count != p.MaxStar - 1)
                e.Add("progression: starUpShards must have maxStar - 1 entries");
            foreach (var h in HeroList.Where(h => h.InitialStar < 1 || h.InitialStar > p.MaxStar))
                e.Add($"heroes {h.Id}: InitialStar must be 1..maxStar ({p.MaxStar})");
            foreach (var h in HeroList.Where(h => h.HeroRace < 0))
                e.Add($"heroes {h.Id}: HeroRace must be >= 0");
            if (p.BreakTables == null || p.BreakTables.Count == 0) e.Add("progression: breakTables empty");
            else
                foreach (var kv in p.BreakTables)
                {
                    var (breakId, rows) = (kv.Key, kv.Value);
                    if (rows == null || rows.Count == 0) { e.Add($"progression.breakTables[{breakId}]: no rows"); continue; }
                    for (int i = 0; i < rows.Count; i++)
                    {
                        bool last = i == rows.Count - 1;
                        if (rows[i].BreakLv != i) e.Add($"progression.breakTables[{breakId}]: breakLv must increase continuously from 0");
                        if (i > 0 && rows[i].LevelCap <= rows[i - 1].LevelCap) e.Add($"progression.breakTables[{breakId}]: levelCap must increase");
                        if (last && rows[i].Cost != null) e.Add($"progression.breakTables[{breakId}]: the last row must not have a cost");
                        if (!last && rows[i].Cost == null) e.Add($"progression.breakTables[{breakId}]: row {i} is missing a cost");
                    }
                }
            foreach (var h in HeroList.Where(h => h.BreakId.HasValue && (p.BreakTables == null || !p.BreakTables.ContainsKey(h.BreakId.Value))))
                e.Add($"heroes {h.Id}: unknown breakId {h.BreakId}");
            if (p.PlayerMaxLevel < 1) e.Add("progression: playerMaxLevel must be >= 1");
            if (p.PlayerExpToNext == null || p.PlayerExpToNext.Count != p.PlayerMaxLevel - 1 || p.PlayerExpToNext.Any(x => x <= 0))
                e.Add("progression: playerExpToNext must have playerMaxLevel - 1 positive entries");
            if (p.Battle == null) e.Add("progression: battle rules missing");
            else
            {
                if (p.Battle.MaxRounds < 1) e.Add("progression.battle: maxRounds must be >= 1");
                if (p.Battle.DefBase < 1) e.Add("progression.battle: defBase must be >= 1");
                var pairs = new HashSet<(int, int)>();
                foreach (var r in p.Battle.RaceRestraint ?? new List<RaceRestraint>())
                {
                    if (r.Race < 0 || r.Restraint < 0) e.Add($"progression.battle: raceRestraint {r.Race}>{r.Restraint}: race must be >= 0");
                    if (!pairs.Add((r.Race, r.Restraint))) e.Add($"progression.battle: duplicate raceRestraint pair {r.Race}>{r.Restraint}");
                    if (r.Hurt < 0) e.Add($"progression.battle: raceRestraint {r.Race}>{r.Restraint}: Hurt must be >= 0");
                }
            }
            if (p.NewAccount == null) e.Add("progression: newAccount missing");
            else
            {
                foreach (var hid in p.NewAccount.HeroIds)
                    if (!Heroes.ContainsKey(hid)) e.Add($"progression.newAccount: unknown hero {hid}");
                foreach (var hid in p.NewAccount.Formation)
                    if (!p.NewAccount.HeroIds.Contains(hid)) e.Add($"progression.newAccount: formation hero {hid} not in heroIds");
                if (p.NewAccount.Formation.Count > 5) e.Add("progression.newAccount: formation has more than 5 slots");
                foreach (var id in p.NewAccount.EquipIds ?? new List<int>())
                    if (!Equips.ContainsKey(id)) e.Add($"progression.newAccount: unknown equip {id}");
            }

            ValidateHeroExp(p, e);
            ValidateLiberation(p, e);
            ValidateRewards(p.NewAccount?.Items, "progression.newAccount.items", e, allowEmpty: true);
            ValidateLiveOps(p, e);
            ValidateRewards(Adventure.AllMappedRewards(), "adventure.drops", e, allowEmpty: true);

            foreach (var q in EquipList)
            {
                if (!EquipSlots.IsValid(q.Slot)) e.Add($"equips {q.Id}: bad slot '{q.Slot}'");
                foreach (var st in q.Stats ?? new List<EquipStat>())
                    if (!AttributeById.ContainsKey(st.AttrId)) e.Add($"equips {q.Id}: unknown attrId {st.AttrId}");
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

        /// <summary>Items spent by a lucky wheel (wheel.wheels[].u_ItemNum), e.g. bait 1004/1005.</summary>
        public bool IsWheelTicket(int itemId)
        {
            foreach (var w in Progression?.Wheel?.Wheels ?? new List<WheelDef>())
                foreach (var c in w.U_ItemNum ?? new List<List<long>>())
                    if (c != null && c.Count == 3 && c[1] == itemId) return true;
            return false;
        }

        public bool IsMaterial(int itemId)
        {
            if (itemId == Rules.ItemIds.HeroExpMaterial || itemId == Rules.ItemIds.AscensionCrystal) return true;
            foreach (var r in Progression?.HeroExp ?? new List<HeroExpRow>())
                foreach (var c in r.U_Consume ?? new List<List<long>>())
                    if (c != null && c.Count == 2 && c[0] == itemId) return true;
            return false;
        }

        private readonly HashSet<int> _adventureItems;

        /// <summary>True for Gold/Gem/Stamina, a level-up material, an Adventure drop material (adventure.json), a shard of a known hero or one piece of a known equipment.</summary>
        public bool IsValidItem(int itemId)
        {
            if (Rules.ItemIds.IsCurrency(itemId) || IsMaterial(itemId) || IsWheelTicket(itemId) || _adventureItems.Contains(itemId)) return true;
            if (Rules.ItemIds.IsHeroItem(itemId)) return Heroes.ContainsKey(itemId - Rules.ItemIds.HeroBase);
            if (Rules.ItemIds.IsEquipItem(itemId)) return Equips.ContainsKey(itemId - Rules.ItemIds.EquipBase);
            return itemId > Rules.ItemIds.ShardBase && Heroes.ContainsKey(itemId - Rules.ItemIds.ShardBase);
        }

        private void ValidateRewards(IEnumerable<ItemStack> rewards, string where, List<string> e, bool allowEmpty = false)
        {
            var list = rewards?.ToList() ?? new List<ItemStack>();
            if (list.Count == 0 && !allowEmpty) e.Add($"{where}: no rewards");
            foreach (var r in list)
            {
                if (!IsValidItem(r.ItemId)) e.Add($"{where}: unknown itemId {r.ItemId}");
                if (r.Count < 1) e.Add($"{where}: count must be >= 1");
            }
        }

        private static void ValidateLiberation(ProgressionConfig p, List<string> e)
        {
            var l = p.Liberation;
            if (l == null || l.Steps == null || l.Steps.Count < 2) { e.Add("progression.liberation: needs at least 2 steps"); return; }
            if (l.GrowthBonusBp < 0) e.Add("progression.liberation: growthBonusBp must be >= 0");
            for (int i = 0; i < l.Steps.Count; i++)
            {
                var row = l.Steps[i];
                bool last = i == l.Steps.Count - 1;
                var cost = (row.U_Consume2 ?? new List<List<int>>()).Where(c => c != null && c.Count > 0).ToList();
                if (last && cost.Count > 0) e.Add("progression.liberation: the last step is the end and must not cost anything");
                if (!last && cost.Count == 0) e.Add($"progression.liberation step {i + 1}: u_Consume2 missing");
                foreach (var c in cost)
                    if (c.Count != 2 || c[1] < 1 || (c[0] != l.CrystalItemId && c[0] != l.ShardItemId))
                        e.Add($"progression.liberation step {i + 1}: u_Consume2 entries must be [crystalItemId|shardItemId, count >= 1]");
                foreach (var a in row.U_Attribute ?? new List<List<int>>())
                    if (a == null || a.Count != 2 || a[0] < 2 || a[0] > 5) e.Add($"progression.liberation step {i + 1}: u_Attribute ids must be 2..5 (attributes.md HP/ATK/DEF/SPD)");
            }
        }

        private void ValidateHeroExp(ProgressionConfig p, List<string> e)
        {
            var levels = new HashSet<int>();
            foreach (var r in p.HeroExp ?? new List<HeroExpRow>())
            {
                if (!levels.Add(r.Level)) e.Add($"progression.heroExp: duplicate Level {r.Level}");
                if (r.U_Consume == null || r.U_Consume.Count == 0) { e.Add($"progression.heroExp level {r.Level}: u_Consume missing"); continue; }
                foreach (var c in r.U_Consume)
                    if (c == null || c.Count != 2 || c[1] < 1) e.Add($"progression.heroExp level {r.Level}: u_Consume entries must be [itemId, count >= 1]");
            }
            for (int l = 1; l < p.MaxLevel; l++)
                if (!levels.Contains(l)) { e.Add($"progression.heroExp: no row for Level {l} (needed up to maxLevel - 1)"); break; }
        }

        private void ValidateWheel(ProgressionConfig p, List<string> e)
        {
            if (p.Wheel == null || p.Wheel.Wheels == null || p.Wheel.Wheels.Count == 0) { e.Add("progression.wheel: wheels missing"); return; }
            var types = new HashSet<int>();
            foreach (var w in p.Wheel.Wheels)
            {
                string at = $"progression.wheel type {w.Type}";
                if (!types.Add(w.Type)) e.Add($"{at}: duplicate type");
                if (w.FreePerDay < 0 || w.GetPoint < 0) e.Add($"{at}: freePerDay and GetPoint must be >= 0");
                var cost = w.U_ItemNum ?? new List<List<long>>();
                if (cost.Count != 2) e.Add($"{at}: u_ItemNum needs 2 entries (single, multi)");
                foreach (var c in cost)
                {
                    if (c == null || c.Count != 3 || c[0] < 1 || c[2] < 1) { e.Add($"{at}: u_ItemNum entries must be [spins >= 1, itemId, cost >= 1]"); continue; }
                    int id = (int)c[1];
                    if (Rules.ItemIds.IsCurrency(id) || Rules.ItemIds.IsEquipItem(id) || Rules.ItemIds.IsHeroItem(id) || Heroes.ContainsKey(id - Rules.ItemIds.ShardBase))
                        e.Add($"{at}: ticket {id} clashes with a currency, shard, hero or equipment id");
                }
                var slots = w.Slots ?? new List<WheelSlot>();
                if (slots.Count < 1) e.Add($"{at}: slots missing");
                var places = new HashSet<int>();
                foreach (var sl in slots)
                {
                    if (!places.Add(sl.Place)) e.Add($"{at}: duplicate place {sl.Place}");
                    if (sl.Weight < 1) e.Add($"{at} place {sl.Place}: weight must be >= 1");
                    ValidateRewards(new[] { new ItemStack(sl.ItemId, sl.Count) }, $"{at} place {sl.Place}", e);
                }
                int lastScore = 0;
                foreach (var b in w.Boxes ?? new List<WheelBox>())
                {
                    if (b.Score <= lastScore) e.Add($"{at}: box score {b.Score} must be > 0 and ascending");
                    lastScore = b.Score;
                    ValidateRewards(b.Rewards, $"{at} box {b.Score}", e);
                }
            }
        }

        private static void ValidateGoldExchange(ProgressionConfig p, List<string> e)
        {
            var g = p.GoldExchange;
            if (g == null || g.Packs == null || g.Packs.Count == 0) { e.Add("progression.goldExchange: packs missing"); return; }
            if (g.GoldPerMinute < 0) e.Add("progression.goldExchange: goldPerMinute must be >= 0");
            var hours = g.RefreshHours ?? new List<int>();
            if (hours.Count == 0) e.Add("progression.goldExchange: refreshHours missing");
            for (int i = 0; i < hours.Count; i++)
            {
                if (hours[i] < 0 || hours[i] > 23) e.Add($"progression.goldExchange: refreshHours {hours[i]} must be within 0..23");
                if (i > 0 && hours[i] <= hours[i - 1]) e.Add("progression.goldExchange: refreshHours must be strictly ascending");
            }
            var ids = new HashSet<int>();
            foreach (var pack in g.Packs)
            {
                string at = $"progression.goldExchange pack {pack.ID}";
                if (!ids.Add(pack.ID)) e.Add($"{at}: duplicate ID");
                if (pack.Time < 1) e.Add($"{at}: Time must be >= 1");
                if (pack.Profit < 0) e.Add($"{at}: Profit must be >= 0");
                var c = pack.U_Consume ?? new List<long>();
                if (c.Count != 0 && c.Count != 2) e.Add($"{at}: u_Consume must be [] or [itemId, price]");
                else if (c.Count == 2 && c[1] < 1) e.Add($"{at}: u_Consume price must be >= 1");
            }
        }

        private void ValidateLiveOps(ProgressionConfig p, List<string> e)
        {
            if (p.DailyResetUtcOffsetMinutes <= -1440 || p.DailyResetUtcOffsetMinutes >= 1440)
                e.Add("progression: dailyResetUtcOffsetMinutes must be within (-1440, 1440)");

            if (p.SignIn == null || p.SignIn.Rewards == null || p.SignIn.Rewards.Count == 0) e.Add("progression.signIn: rewards missing");
            else
                for (int i = 0; i < p.SignIn.Rewards.Count; i++) ValidateRewards(p.SignIn.Rewards[i], $"progression.signIn day {i + 1}", e);

            var idle = p.Idle;
            if (idle == null) e.Add("progression.idle: missing");
            else
            {
                if (idle.VipMaxHours == null || idle.VipMaxHours.Count != 23 || idle.VipMaxHours.Any(h => h < 1))
                    e.Add("progression.idle: vipMaxHours must have 23 positive entries (VIP0..22)");
                if (idle.MinClaimSeconds < 0) e.Add("progression.idle: minClaimSeconds must be >= 0");
                if (idle.QuickFreePerDay < 0) e.Add("progression.idle: quickFreePerDay must be >= 0");
                if (idle.QuickBuyPerDay < 0) e.Add("progression.idle: quickBuyPerDay must be >= 0");
                if (idle.QuickBuyPrices == null || idle.QuickBuyPrices.Count == 0 || idle.QuickBuyPrices.Any(x => x < 0))
                    e.Add("progression.idle: quickBuyPrices must have at least one non-negative entry");
                if (idle.QuickMinutes < 1) e.Add("progression.idle: quickMinutes must be >= 1");
                var stageIds = new HashSet<int>();
                foreach (var r in idle.Rates ?? new List<IdleRate>())
                {
                    if (!stageIds.Add(r.StageId)) e.Add($"progression.idle: duplicate stageId {r.StageId}");
                    if (r.StageId != 0 && !Stages.ContainsKey(r.StageId)) e.Add($"progression.idle: unknown stageId {r.StageId}");
                    if (r.GoldPerHour < 0 || r.ExpPerHour < 0 || r.HeroExpPerHour < 0) e.Add($"progression.idle: negative rate for stage {r.StageId}");
                }
                if (!stageIds.Contains(0)) e.Add("progression.idle: rates need a stageId 0 row");
                if (idle.OfflinePopupSeconds < 0) e.Add("progression.idle: offlinePopupSeconds must be >= 0");
                int lastTime = 0;
                foreach (var t in idle.TimeRewards ?? new List<IdleTimeReward>())
                {
                    if (t.Time <= lastTime) e.Add($"progression.idle.timeRewards: Time {t.Time} must be > 0 and ascending");
                    lastTime = t.Time;
                    ValidateRewards(t.Rewards, $"progression.idle.timeRewards Time {t.Time}", e);
                }
            }

            if (p.HeroDuplicateShards < 0) e.Add("progression: heroDuplicateShards must be >= 0");
            ValidateWheel(p, e);
            ValidateGoldExchange(p, e);

            var mail = p.Mail;
            if (mail == null || mail.Welcome == null) e.Add("progression.mail: welcome mail missing");
            else
            {
                if (mail.KeepDays < 1) e.Add("progression.mail: keepDays must be >= 1");
                if (string.IsNullOrEmpty(mail.Welcome.Title)) e.Add("progression.mail.welcome: title missing");
                ValidateRewards(mail.Welcome.Attachments, "progression.mail.welcome", e, allowEmpty: true);
            }

            if (p.Shop == null || p.Shop.Goods == null) e.Add("progression.shop: goods missing");
            else
            {
                var ids = new HashSet<int>();
                foreach (var g in p.Shop.Goods)
                {
                    if (!ids.Add(g.Id)) e.Add($"progression.shop: duplicate id {g.Id}");
                    if (!IsValidItem(g.ItemId)) e.Add($"progression.shop {g.Id}: unknown itemId {g.ItemId}");
                    if (g.CostItemId != Rules.ItemIds.Gold && g.CostItemId != Rules.ItemIds.Gem) e.Add($"progression.shop {g.Id}: costItemId must be 1 (Gold) or 2 (Gem)");
                    if (g.Count < 1 || g.Cost < 1 || g.DailyLimit < 1) e.Add($"progression.shop {g.Id}: count, cost and dailyLimit must be >= 1");
                }
            }

            var a = p.Arena;
            if (a == null) { e.Add("progression.arena: missing"); return; }
            if (a.StartPoints < 0 || a.WinPoints < 0 || a.LosePoints < 0 || a.DefenderLosePoints < 0) e.Add("progression.arena: points must be >= 0");
            if (a.TicketsPerDay < 1) e.Add("progression.arena: ticketsPerDay must be >= 1");
            if (a.OpponentCount < 1) e.Add("progression.arena: opponentCount must be >= 1");
            ValidateRewards(a.WinRewards, "progression.arena.winRewards", e, allowEmpty: true);
            ValidateRewards(a.LoseRewards, "progression.arena.loseRewards", e, allowEmpty: true);
            int nextRank = 1;
            var bands = a.DailyRankRewards ?? new List<ArenaRankReward>();
            for (int i = 0; i < bands.Count; i++)
            {
                var b = bands[i];
                if (b.RankFrom != nextRank) e.Add($"progression.arena.dailyRankRewards: band {i + 1} must start at rank {nextRank}");
                bool last = i == bands.Count - 1;
                if (last ? b.RankTo != 0 : b.RankTo < b.RankFrom) e.Add($"progression.arena.dailyRankRewards: band {i + 1} has a bad rankTo (only the last band uses 0)");
                ValidateRewards(b.Rewards, $"progression.arena.dailyRankRewards band {i + 1}", e);
                nextRank = b.RankTo + 1;
            }
            if (bands.Count > 0 && string.IsNullOrEmpty(a.RankMailTitle)) e.Add("progression.arena: rankMailTitle missing");
            var tiers = a.Tiers ?? new List<ArenaTier>();
            if (tiers.Count == 0) e.Add("progression.arena.tiers: missing (markdown/stages.md)");
            for (int i = 0; i < tiers.Count; i++)
            {
                var t = tiers[i];
                if (t.ID != i + 1) e.Add($"progression.arena.tiers: row {i + 1} must have ID {i + 1}");
                if (t.StageExp < 1 || t.WinExp < 0 || t.LoseExp < 0) e.Add($"progression.arena.tiers {t.ID}: StageExp must be >= 1, WinExp/LoseExp >= 0");
            }
            var botIds = new HashSet<long>();
            foreach (var bot in a.Bots ?? new List<ArenaBot>())
            {
                if (bot.Id >= 0 || !botIds.Add(bot.Id)) e.Add($"progression.arena.bots: id {bot.Id} must be negative and unique");
                if (bot.Heroes == null || bot.Heroes.Count < 1 || bot.Heroes.Count > 5) e.Add($"progression.arena.bots {bot.Id}: needs 1..5 heroes");
                foreach (var h in bot.Heroes ?? new List<ArenaBotHero>())
                {
                    if (!Heroes.ContainsKey(h.HeroId)) e.Add($"progression.arena.bots {bot.Id}: unknown hero {h.HeroId}");
                    if (h.Level < 1 || h.Level > p.MaxLevel || h.Star < 1 || h.Star > p.MaxStar) e.Add($"progression.arena.bots {bot.Id}: hero {h.HeroId} level/star out of range");
                }
            }
        }
    }
}
