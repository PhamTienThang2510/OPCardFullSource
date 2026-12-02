using System.Collections.Generic;
using System.Linq;

namespace GameProto.Core.Config
{
    /// <summary>
    /// Indexed, validated view of <see cref="AdventureConfig"/> (Configs/adventure.json). Built by <see cref="GameConfig"/>;
    /// an absent adventure.json gives empty tables (the features then report "locked"/unknown ids).
    /// </summary>
    public class AdventureTables
    {
        public AdventureConfig Config { get; }
        public IReadOnlyDictionary<int, AdventureOpen> Open { get; }
        public IReadOnlyDictionary<int, BaratieDish> Dishes { get; }
        public IReadOnlyDictionary<int, AdventureMonster> Monsters { get; }
        public IReadOnlyDictionary<int, IReadOnlyList<AdventureDropRow>> Drops { get; }
        /// <summary>Original item id → OPCard item id (0 = not granted). Ids not listed are kept as-is.</summary>
        public IReadOnlyDictionary<int, int> ItemMap { get; }
        public BaratieConfig Baratie => Config.Baratie;
        public TowerConfig Tower => Config.Tower;
        public int MaxFloor => Tower.Floors.Count;

        public AdventureTables(AdventureConfig config, IReadOnlyDictionary<int, HeroConfig> heroes, List<string> e)
        {
            Config = config ?? new AdventureConfig();
            Config.Open = Config.Open ?? new List<AdventureOpen>();
            Config.ItemMap = Config.ItemMap ?? new List<AdventureItemMap>();
            Config.Baratie = Config.Baratie ?? new BaratieConfig();
            Config.Baratie.Dishes = Config.Baratie.Dishes ?? new List<BaratieDish>();
            Config.Tower = Config.Tower ?? new TowerConfig();
            Config.Tower.Floors = Config.Tower.Floors ?? new List<TowerFloor>();
            Config.Tower.U_Price = Config.Tower.U_Price ?? new List<long>();
            Config.Monsters = Config.Monsters ?? new List<AdventureMonster>();
            Config.Drops = Config.Drops ?? new List<AdventureDropRow>();

            Open = Unique(Config.Open, o => o.ID, "adventure.open", e);
            Dishes = Unique(Config.Baratie.Dishes, d => d.Type, "adventure.baratie.dishes", e);
            Monsters = Unique(Config.Monsters, m => m.ID, "adventure.monsters", e);
            ItemMap = Unique(Config.ItemMap, m => m.From, "adventure.itemMap", e).ToDictionary(kv => kv.Key, kv => kv.Value.To);
            Drops = Config.Drops.GroupBy(d => d.DropID)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<AdventureDropRow>)g.ToList());

            if (Config.Open.Count == 0 && Dishes.Count == 0 && MaxFloor == 0) return; // no adventure.json: nothing to check

            foreach (var id in new[] { AdventureIds.Baratie, AdventureIds.ImpelDown })
                if (!Open.TryGetValue(id, out var o) || o.U_OpenLv == null || o.U_OpenLv.Count == 0 || o.U_OpenLv[0] < 1)
                    e.Add($"adventure.open: ID {id} needs u_OpenLv[0] >= 1");

            foreach (var d in Config.Drops)
                if (d.DropType != 2 || d.Weight != 10000 || d.MinDropNum != d.MaxDropNum || d.MinDropNum < 1)
                    e.Add($"adventure.drops {d.DropID}: only fixed drops are supported (DropType 2, Weight 10000, MinDropNum = MaxDropNum >= 1)");

            foreach (var m in Config.Monsters)
            {
                if (!heroes.ContainsKey(m.RoleShapesID)) e.Add($"adventure.monsters {m.ID}: RoleShapesID {m.RoleShapesID} is not a hero");
                if (m.Level < 1) e.Add($"adventure.monsters {m.ID}: Level must be >= 1");
            }

            var b = Config.Baratie;
            if (b.FreePerDay < 0 || b.BuyPerDay < 0) e.Add("adventure.baratie: freePerDay/buyPerDay must be >= 0");
            foreach (var d in b.Dishes)
            {
                string at = $"adventure.baratie dish {d.Type}";
                if (d.NeedPlayerLv < 1) e.Add($"{at}: NeedPlayerLv must be >= 1");
                if (d.U_Price == null || d.U_Price.Count == 0 || d.U_Price.Any(p => p < 0)) e.Add($"{at}: u_Price needs prices >= 0");
                var levels = d.Levels ?? new List<BaratieLevel>();
                if (!levels.Select(l => l.Difficulty).SequenceEqual(Enumerable.Range(1, AdventureIds.MaxDifficulty)))
                    e.Add($"{at}: levels must be Difficulty 1..{AdventureIds.MaxDifficulty} in order");
                foreach (var l in levels)
                {
                    CheckTeam(l.U_Monster, $"{at} level {l.Difficulty}", e);
                    CheckDrop(l.ResDrop, $"{at} level {l.Difficulty} ResDrop", e);
                }
            }

            var t = Config.Tower;
            if (t.FreeRaidsPerDay < 0 || t.BuyPerDay < 0) e.Add("adventure.tower: freeRaidsPerDay/buyPerDay must be >= 0");
            if (t.U_Price.Count == 0 || t.U_Price.Any(p => p < 0)) e.Add("adventure.tower: u_Price needs prices >= 0");
            for (int i = 0; i < t.Floors.Count; i++)
            {
                var f = t.Floors[i];
                string at = $"adventure.tower floor {f.Level}";
                if (f.Level != i + 1) e.Add($"adventure.tower: floors must be Level 1..N in order (index {i} has Level {f.Level})");
                CheckTeam(f.U_Monster, at, e);
                CheckDrop(f.FirstDrop, $"{at} FirstDrop", e);
                CheckDrop(f.ResDrop, $"{at} ResDrop", e);
            }
        }

        /// <summary>Every OPCard item id the drops can grant (for the shared reward validation).</summary>
        public IEnumerable<ItemStack> AllMappedRewards() =>
            Config.Drops.Select(d => new ItemStack(MapItem(d.DropItemID), d.MinDropNum)).Where(s => s.ItemId != 0);

        public int MapItem(int originalId) => ItemMap.TryGetValue(originalId, out var to) ? to : originalId;

        private void CheckTeam(List<List<int>> team, string at, List<string> e)
        {
            if (team == null || team.Count < 1 || team.Count > 5) { e.Add($"{at}: u_Monster needs 1..5 monsters"); return; }
            foreach (var m in team)
            {
                if (m == null || m.Count != 2) { e.Add($"{at}: u_Monster entries are [monsterId, slot]"); continue; }
                if (!Monsters.ContainsKey(m[0])) e.Add($"{at}: unknown monster {m[0]}");
            }
            if (team.Where(m => m != null && m.Count == 2).Select(m => m[1]).Distinct().Count() != team.Count)
                e.Add($"{at}: duplicate slot in u_Monster");
        }

        private void CheckDrop(int dropId, string at, List<string> e)
        {
            if (!Drops.ContainsKey(dropId)) e.Add($"{at}: unknown drop {dropId}");
        }

        private static Dictionary<int, T> Unique<T>(IEnumerable<T> items, System.Func<T, int> key, string where, List<string> e)
        {
            var map = new Dictionary<int, T>();
            foreach (var x in items)
            {
                int k = key(x);
                if (map.ContainsKey(k)) e.Add($"{where}: duplicate id {k}");
                else map[k] = x;
            }
            return map;
        }
    }
}
