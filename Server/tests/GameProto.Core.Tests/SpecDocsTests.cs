using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>
/// Locks Configs/*.json and the engine to the gameplay spec in docs/game-config-export/ (CLAUDE.md, "Thông số gameplay chuẩn").
/// If one of these fails, fix whichever side disagrees with the markdown — never the test.
/// </summary>
public class SpecDocsTests
{
    private static string DocsDir => Path.Combine(TestConfigs.RepoRoot, "docs", "game-config-export");

    private static readonly Dictionary<string, string[]> TableColumns = new()
    {
        ["heroes"] = ["id", "name", "role", "element", "rarity", "baseStats", "growthStats", "skillIds"],
        ["skills"] = ["id", "name", "type", "cooldown", "rageCost", "dmgCoeff", "targetRule", "buffIds", "animKey", "fxKey", "trigger", "triggerValue"],
        ["buffs"] = ["id", "name", "type", "duration", "stackMax", "value", "statMods", "chance"],
        ["attributes"] = ["id", "name", "valueType", "startValue", "powerWeight"],
        ["equips"] = ["id", "name", "slot", "rarity", "stats"],
        ["gacha"] = ["id", "name", "costGem1", "costGem10", "pityPulls", "duplicateShards", "rarityRates", "heroIds"],
        ["stages"] = ["id", "name", "chapter", "playerExp", "enemies", "firstRewards", "dropRewards", "equipDrops"],
    };

    public static TheoryData<string> Tables() => new(TableColumns.Keys);

    [Theory]
    [MemberData(nameof(Tables))]
    public void MarkdownTable_MatchesConfigJson(string table)
    {
        var json = (JsonArray)JsonNode.Parse(File.ReadAllText(Path.Combine(TestConfigs.ConfigDir, table + ".json")))!;
        var byId = json.ToDictionary(n => n!["id"]!.ToJsonString(), n => n!.AsObject());
        var rows = File.ReadLines(Path.Combine(DocsDir, table + ".md"))
            .Where(l => l.StartsWith("| `"))
            .Select(l => l.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray())
            .ToList();

        Assert.Equal(byId.Count, rows.Count);
        foreach (var r in rows)
        {
            var id = r[0].Trim('`');
            Assert.True(byId.TryGetValue(id, out var obj), $"{table}.md id {id} missing in Configs/{table}.json");
            var cols = TableColumns[table];
            for (int i = 0; i < cols.Length; i++)
            {
                var doc = r[i] == "—" ? null : JsonNode.Parse(r[i].Trim('`'));
                obj!.TryGetPropertyValue(cols[i], out var actual);
                Assert.True(JsonNode.DeepEquals(Normalize(doc), Normalize(actual)),
                    $"{table} {id}.{cols[i]}: docs={doc?.ToJsonString()} json={actual?.ToJsonString()}");
            }
        }
    }

    [Fact]
    public void ProgressionSections_MatchConfigJson()
    {
        var json = JsonNode.Parse(File.ReadAllText(Path.Combine(TestConfigs.ConfigDir, "progression.json")))!.AsObject();
        var md = File.ReadAllText(Path.Combine(DocsDir, "progression.md"));
        var sections = Regex.Matches(md, @"### `(\w+)`\s*```json\s*(.*?)```", RegexOptions.Singleline)
            .ToDictionary(m => m.Groups[1].Value, m => JsonNode.Parse(m.Groups[2].Value));

        Assert.Equal(json.Select(p => p.Key).OrderBy(k => k), sections.Keys.OrderBy(k => k));
        foreach (var (key, value) in json)
            Assert.True(JsonNode.DeepEquals(Normalize(sections[key]), Normalize(value)), $"progression.{key} differs from progression.md");
    }

    [Fact]
    public void StreamingAssetsCopies_MatchConfigs()
    {
        var client = Path.Combine(TestConfigs.RepoRoot, "UnityProject", "Assets", "StreamingAssets", "Configs");
        foreach (var f in Directory.GetFiles(TestConfigs.ConfigDir, "*.json"))
            Assert.True(File.ReadAllText(f) == File.ReadAllText(Path.Combine(client, Path.GetFileName(f))), $"StreamingAssets copy of {Path.GetFileName(f)} is stale");
    }

    // ---------- cong-thuc-chi-so.md worked examples ----------

    [Fact]
    public void VanguardKnight_Level10_StatsAndPower()
    {
        var cfg = TestConfigs.Real();
        var s = StatCalculator.Compute(cfg, cfg.Heroes[1001], 10, 1, 0);
        Assert.Equal((4820L, 424, 250, 113), (s.Hp, s.Atk, s.Def, s.Spd));
        Assert.Equal((500, 15000, 0), (s.CritRate, s.CritDmg, s.Dodge));
        Assert.Equal(4474, StatCalculator.Power(cfg, s));
    }

    [Fact]
    public void Progression_DocumentedNumbers()
    {
        var p = TestConfigs.Real().Progression;
        Assert.Equal(600, ProgressionRules.PlanLevelUp(p, 1, 3, 0).GoldCost);
        Assert.Equal(new[] { 20, 40, 60, 100 }, Enumerable.Range(0, 4).Select(b => ProgressionRules.LevelCap(p, b)));
        Assert.Equal(20, ProgressionRules.PlanLevelUp(p, 1, 50, 0).NewLevel); // stops at the break cap
    }

    // ---------- chien-dau.md worked example: ATK 450, coeff 1.0, DEF 160 → 304 / 380 / 570 ----------

    [Theory]
    [InlineData("Iron", "Iron", 0, 304)]      // base
    [InlineData("Flame", "Iron", 0, 380)]     // counter element ×1.25
    [InlineData("Flame", "Iron", 10000, 570)] // + crit 150%
    [InlineData("Flame", "Water", 0, 243)]    // countered ×0.8
    public void DamageFormula_DocumentedExample(string atkElem, string defElem, int critRate, long expected)
    {
        var t = TestConfigs.LoadTables();
        t.SetCrit(critRate, 15000);
        t.AddSkill(990002, SkillTypes.Normal, 1.0);
        t.AddSkill(990001, SkillTypes.Normal, 0.0);
        t.AddHero(9001, 1_000_000, 450, 0, 200, 990002).Element = atkElem;
        t.AddHero(9002, 1_000_000, 0, 160, 100, 990001).Element = defElem;
        var setup = new BattleSetup { StageId = 0 };
        setup.Allies.Add(new BattleUnitSpec { Slot = 1, HeroId = 9001 });
        setup.Enemies.Add(new BattleUnitSpec { Slot = 1, HeroId = 9002 });
        var r = new BattleEngine(t.Build()).Run(setup, 1, "spec");
        var hit = r.Events.First(e => e.Type == BattleEventTypes.CastSkill && e.ActorUid == 1).Targets![0];
        Assert.Equal(expected, hit.Damage);
    }

    // ---------- gacha.md: 5★ 5% each, 4★ 22.5% each; pity at pull 50 ----------

    [Fact]
    public void Gacha_DocumentedRates()
    {
        var cfg = TestConfigs.Real();
        var banner = cfg.Banners[1];
        // Exact probability: walk every rarity roll (0..9999) and every pool pick, each weighted by 1/(10000 × poolSize).
        var prob = new Dictionary<int, double>();
        for (int rarityRoll = 0; rarityRoll < 10000; rarityRoll++)
        {
            int poolSize = 0;
            GachaRoller.Roll(cfg, banner, 0, max => { if (max != 10000) poolSize = max; return max == 10000 ? rarityRoll : 0; });
            for (int pick = 0; pick < poolSize; pick++)
            {
                var roll = GachaRoller.Roll(cfg, banner, 0, max => max == 10000 ? rarityRoll : pick);
                prob[roll.HeroId] = prob.GetValueOrDefault(roll.HeroId) + 1.0 / (10000 * poolSize);
            }
        }
        foreach (var id in banner.HeroIds)
            Assert.Equal(cfg.Heroes[id].Rarity == 5 ? 0.05 : 0.225, prob[id], 9);

        // Pull #50 since the last 5★ is guaranteed 5★ (50% each), and a 5★ resets pity.
        var pity = GachaRoller.Roll(cfg, banner, banner.PityPulls - 1, max => max - 1);
        Assert.Equal((5, 0), (pity.Rarity, pity.PityAfter));
        Assert.Equal(49, GachaRoller.Roll(cfg, banner, 48, max => max - 1).PityAfter); // pull 49 not forced
    }

    // ---------- hieu-ung-hien-thi.md: FxManager colors / sizes / counts ----------

    [Fact]
    public void FxManager_MatchesDocumentedTable()
    {
        var src = File.ReadAllText(Path.Combine(TestConfigs.RepoRoot, "UnityProject", "Assets", "_Game", "Scripts", "Battle", "FxManager.cs"));
        var code = Regex.Matches(src, @"\[""(fx_\w+)""\]\s*=\s*new FxStyle\s*\{\s*Color\s*=\s*new Color\(([^)]*)\),\s*Size\s*=\s*([\d.]+)f,\s*Count\s*=\s*(\d+)")
            .ToDictionary(m => m.Groups[1].Value, m => (Rgb(m.Groups[2].Value), m.Groups[3].Value, m.Groups[4].Value));
        var doc = File.ReadLines(Path.Combine(DocsDir, "hieu-ung-hien-thi.md"))
            .Where(l => l.StartsWith("| `fx_"))
            .Select(l => l.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray())
            .ToDictionary(c => c[0].Trim('`'), c => (Rgb(c[1]), c[2], c[3]));

        Assert.Equal(doc.Keys.OrderBy(k => k), code.Keys.OrderBy(k => k));
        foreach (var (k, v) in doc) Assert.True(v == code[k], $"{k}: docs={v} code={code[k]}");

        // every fxKey used by a skill has a documented style
        foreach (var s in TestConfigs.Real().Skills.Values) Assert.Contains(s.FxKey, doc.Keys);
    }

    private static string Rgb(string s) =>
        string.Join(",", s.Split(',').Select(x => double.Parse(x.Trim().TrimEnd('f'), CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)));

    /// <summary>Numbers compare by value (1 == 1.0) so the docs may write either form.</summary>
    private static JsonNode? Normalize(JsonNode? n) => n switch
    {
        null => null,
        JsonObject o => new JsonObject(o.Select(p => KeyValuePair.Create(p.Key, Normalize(p.Value)))),
        JsonArray a => new JsonArray(a.Select(Normalize).ToArray()),
        JsonValue v when v.TryGetValue<double>(out var d) => JsonValue.Create(d),
        JsonValue v => JsonNode.Parse(v.ToJsonString()),
    };
}
