using System.Text.Json;
using GameProto.Core.Battle;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>
/// Golden vectors in Server/tests/vectors/battle_vectors.json: input team + seed → expected
/// power, outcome and event digest. The Unity client runs the same vectors (ARCHITECTURE §4,
/// "Deterministic Parity Test"). Regenerate after an intended rule change with
///   GEN_VECTORS=1 dotnet test --filter ParityVectorTests
/// and review the diff.
/// </summary>
public class ParityVectorTests
{
    public sealed class Vector
    {
        public string Name { get; set; } = "";
        public int StageId { get; set; }
        public ulong Seed { get; set; }
        public List<BattleUnitSpec> Allies { get; set; } = [];
        public Expected Expected { get; set; } = new();
    }

    public sealed class Expected
    {
        public bool Win { get; set; }
        public int Stars { get; set; }
        public int Rounds { get; set; }
        public int EventCount { get; set; }
        public Dictionary<string, long> Power { get; set; } = [];
        public string Digest { get; set; } = "";
    }

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private static string VectorPath => Path.Combine(TestConfigs.RepoRoot, "Server", "tests", "vectors", "battle_vectors.json");

    private static Expected Compute(Vector v)
    {
        var cfg = TestConfigs.Real();
        var r = new BattleEngine(cfg).Run(BattleSetup.ForStage(cfg.Stages[v.StageId], v.Allies), v.Seed, "vector");
        return new Expected
        {
            Win = r.Win,
            Stars = r.Stars,
            Rounds = r.Rounds,
            EventCount = r.Events.Count,
            Power = r.InitialUnits.ToDictionary(u => u.Uid.ToString(), u => u.Power),
            Digest = BattleDigest.Sha256(r),
        };
    }

    private static List<Vector> Inputs()
    {
        BattleUnitSpec U(int slot, int hero, int lv, int star) => new() { Slot = slot, HeroId = hero, Level = lv, Star = star };
        BattleUnitSpec Eq(BattleUnitSpec u, params int[] equipIds) { u.EquipIds = equipIds.ToList(); return u; }
        return
        [
            new() { Name = "starter_team_stage1", StageId = 1, Seed = 1, Allies = [U(1, 1001, 1, 1), U(2, 1002, 1, 1), U(3, 1003, 1, 1)] },
            new() { Name = "starter_team_stage101", StageId = 101, Seed = 1, Allies = [U(1, 1001, 1, 1), U(2, 1002, 1, 1), U(3, 1003, 1, 1)] },
            new() { Name = "lv20_stage1", StageId = 1, Seed = 424242, Allies = [U(1, 1001, 20, 1), U(2, 1002, 20, 1), U(3, 1003, 20, 1)] },
            new() { Name = "lv20_stage101", StageId = 101, Seed = 424242, Allies = [U(1, 1001, 20, 1), U(2, 1002, 20, 1), U(3, 1003, 20, 1)] },
            new() { Name = "mixed_stars_stage102", StageId = 102, Seed = 9007199254740991, Allies = [U(1, 1001, 30, 3), U(2, 1002, 25, 2), U(3, 1003, 28, 1)] },
            new() { Name = "solo_striker_stage102", StageId = 102, Seed = 77, Allies = [U(2, 1002, 50, 6)] },
            // M7: element counters, passives (battle_start + hp_below), stun/freeze chance, dodge from equipment.
            new() { Name = "new_heroes_stage104", StageId = 104, Seed = 20261127, Allies = [U(1, 1004, 25, 2), U(2, 1005, 25, 2), U(3, 1006, 25, 2)] },
            new() { Name = "full_team_dodge_stage105", StageId = 105, Seed = 5150, Allies = [Eq(U(1, 1004, 32, 3), 3203, 3102), Eq(U(2, 1001, 30, 2), 3101), Eq(U(3, 1005, 32, 3), 3003, 3203), U(4, 1002, 30, 2), Eq(U(5, 1006, 30, 2), 3203)] },
        ];
    }

    [Fact]
    public void Vectors_MatchEngine()
    {
        if (Environment.GetEnvironmentVariable("GEN_VECTORS") == "1")
        {
            var generated = Inputs();
            foreach (var v in generated) v.Expected = Compute(v);
            Directory.CreateDirectory(Path.GetDirectoryName(VectorPath)!);
            File.WriteAllText(VectorPath, JsonSerializer.Serialize(generated, Json) + "\n");
        }

        Assert.True(File.Exists(VectorPath), $"Missing {VectorPath}; run with GEN_VECTORS=1 once.");
        var vectors = JsonSerializer.Deserialize<List<Vector>>(File.ReadAllText(VectorPath), Json)!;
        Assert.NotEmpty(vectors);
        foreach (var v in vectors)
        {
            var actual = Compute(v);
            Assert.True(JsonSerializer.Serialize(v.Expected) == JsonSerializer.Serialize(actual),
                $"Vector '{v.Name}' drifted.\nexpected: {JsonSerializer.Serialize(v.Expected)}\nactual:   {JsonSerializer.Serialize(actual)}");
        }
    }

    [Fact]
    public void VectorPowers_MatchStatCalculator()
    {
        var cfg = TestConfigs.Real();
        var vectors = JsonSerializer.Deserialize<List<Vector>>(File.ReadAllText(VectorPath), Json)!;
        foreach (var v in vectors)
            foreach (var a in v.Allies)
            {
                long expected = StatCalculator.Power(cfg, StatCalculator.Compute(cfg, cfg.Heroes[a.HeroId], a.Level, a.Star, a.BreakLv, a.EquipIds));
                Assert.Equal(expected, v.Expected.Power[a.Slot.ToString()]);
            }
    }

    [Fact]
    public void Vectors_CoverCombatDepthMechanics()
    {
        var cfg = TestConfigs.Real();
        var vectors = JsonSerializer.Deserialize<List<Vector>>(File.ReadAllText(VectorPath), Json)!;
        var events = vectors.SelectMany(v => new BattleEngine(cfg).Run(BattleSetup.ForStage(cfg.Stages[v.StageId], v.Allies), v.Seed, "vector").Events).ToList();
        Assert.True(events.Any(e => e.Type == BattleEventTypes.Passive && cfg.Skills[e.SkillId!.Value].Trigger == "battle_start"), "vectors never show a battle_start passive");
        Assert.True(events.Any(e => e.Type == BattleEventTypes.Passive && cfg.Skills[e.SkillId!.Value].Trigger == "hp_below"), "vectors never show a hp_below passive");
        Assert.True(events.Any(e => e.Type == BattleEventTypes.Controlled), "vectors never show a crowd control");
        Assert.True(events.Any(e => e.Targets != null && e.Targets.Any(t => t.IsDodge)), "vectors never show a dodge");
    }
}
