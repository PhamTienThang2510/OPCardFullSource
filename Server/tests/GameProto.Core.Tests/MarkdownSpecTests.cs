using System.Text.Json;
using System.Text.RegularExpressions;
using GameProto.Core.Config;

namespace GameProto.Core.Tests;

/// <summary>
/// Configs/*.json against the gameplay spec in markdown/ (CLAUDE.md, "Thông số gameplay chuẩn").
/// Each markdown table file ends with a "JSON đầy đủ" block that holds the raw rows; the tests read that block.
/// </summary>
public class MarkdownSpecTests
{
    private readonly GameConfig _cfg = TestConfigs.Real();

    /// <summary>Attribute ids the battle engine owns (HP/ATK/DEF/SPD = 1..4, CritRate/CritDmg/Dodge = 101..103).
    /// They predate markdown/ and keep the engine meaning; see docs/MILESTONES.md.</summary>
    private static readonly HashSet<int> EngineAttrIds = new() { 1, 2, 3, 4, 101, 102, 103 };

    internal static JsonElement SpecJson(string file)
    {
        var text = File.ReadAllText(Path.Combine(TestConfigs.RepoRoot, "markdown", file));
        var m = Regex.Match(text, @"~~~json\r?\n(.*?)\r?\n~~~", RegexOptions.Singleline);
        Assert.True(m.Success, $"markdown/{file} has no ~~~json block");
        return JsonDocument.Parse(m.Groups[1].Value).RootElement.Clone();
    }

    private static readonly JsonElement HeroSkills = SpecJson("hero_skills.md");

    private static Dictionary<int, int> Pairs(JsonElement arr) =>
        arr.EnumerateArray().ToDictionary(p => p[0].GetInt32(), p => p[1].GetInt32());

    [Fact]
    public void EverySpecHero_IsInConfig_WithItsNameStarsSkillsAndStats()
    {
        var spec = SpecJson("heroes.md");
        Assert.Equal(91, spec.EnumerateObject().Count());
        foreach (var row in spec.EnumerateObject())
        {
            int id = int.Parse(row.Name);
            var v = row.Value;
            Assert.True(_cfg.Heroes.TryGetValue(id, out var h), $"hero {id} missing from Configs/heroes.json");
            Assert.Equal(v.GetProperty("s_Name").GetString(), h!.Name);
            Assert.Equal(v.GetProperty("InitialStar").GetInt32(), h.Rarity);
            Assert.Equal(row.Name, h.ModelKey);

            // NormalAttID first, then u_SkillID in order; each GroupID maps to its Level-1 TAB_Skill row (hero_skills.md).
            var groups = new List<int> { v.GetProperty("NormalAttID").GetInt32() };
            groups.AddRange(v.GetProperty("u_SkillID").EnumerateArray().Select(s => s.GetInt32()));
            var rows = HeroSkills.GetProperty(row.Name).EnumerateArray().ToList();
            Assert.Equal(groups, rows.Select(r => r.GetProperty("GroupID").GetInt32()));
            Assert.Equal(rows.Select(r => r.GetProperty("rowId").GetInt32()), h.SkillIds);
            Assert.All(rows, r => Assert.Contains(r.GetProperty("rowId").GetInt32(),
                new[] { r.GetProperty("GroupID").GetInt32() * 10 + 1, r.GetProperty("GroupID").GetInt32() }));

            // u_InitialAttribute: 2 = HP, 3 = ATK, 4 = DEF, 5 = SPD (attributes.md).
            var init = Pairs(v.GetProperty("u_InitialAttribute"));
            Assert.Equal(init[2], h.BaseStats.Hp);
            Assert.Equal(init[3], h.BaseStats.Atk);
            Assert.Equal(init[4], h.BaseStats.Def);
            Assert.Equal(init[5], h.BaseStats.Spd);

            // Per-level growth = Racial* / 10000, rounded to the nearest integer.
            static int G(JsonElement e, string f) => (int)Math.Round(e.GetProperty(f).GetInt64() / 10000.0, MidpointRounding.ToEven);
            Assert.Equal(G(v, "RacialLife"), h.GrowthStats.Hp);
            Assert.Equal(G(v, "RacialAtt"), h.GrowthStats.Atk);
            Assert.Equal(G(v, "RacialDef"), h.GrowthStats.Def);
            Assert.Equal(G(v, "RacialSpeed"), h.GrowthStats.Spd);
        }
    }

    [Fact]
    public void EverySpecAttribute_IsInConfig_WithNameStartValueAndFightValue()
    {
        var spec = SpecJson("attributes.md");
        Assert.Equal(52, spec.EnumerateObject().Count());
        var byId = _cfg.Attributes.ToDictionary(a => a.Id);
        foreach (var row in spec.EnumerateObject())
        {
            int id = int.Parse(row.Name);
            Assert.True(byId.TryGetValue(id, out var a), $"attribute {id} missing from Configs/attributes.json");
            if (EngineAttrIds.Contains(id)) continue;
            var v = row.Value;
            Assert.Equal(v.GetProperty("s_Describe").GetString(), a!.Name);
            Assert.Equal(v.GetProperty("StartValue").GetInt32(), a.StartValue);
            // mechanics.md: lực chiến = floor(Σ(giá trị × f_FightValue)).
            Assert.Equal(v.GetProperty("f_FightValue").GetDouble(), a.PowerWeight, 6);
            Assert.Equal(v.GetProperty("Percent").GetInt32() == 1 ? "flat" : "percent", a.ValueType);
        }
    }

    [Fact]
    public void HeroExpTable_IsCopiedVerbatimIntoProgression()
    {
        var spec = SpecJson("hero_exp.md").EnumerateObject().Select(r => r.Value).ToList();
        var rows = _cfg.Progression.HeroExp;
        Assert.Equal(spec.Count, rows.Count);
        for (int i = 0; i < spec.Count; i++)
        {
            Assert.Equal(spec[i].GetProperty("Level").GetInt32(), rows[i].Level);
            Assert.Equal(spec[i].GetProperty("Exp").GetInt64(), rows[i].Exp);
            var consume = spec[i].GetProperty("u_Consume").EnumerateArray()
                .Select(c => c.EnumerateArray().Select(x => x.GetInt64()).ToList()).ToList();
            Assert.Equal(consume, rows[i].U_Consume);
        }
    }

    [Fact]
    public void ArenaTiers_AreCopiedVerbatimFromStagesMd()
    {
        var tiers = _cfg.Progression.Arena.Tiers;
        var spec = SpecJson("stages.md").EnumerateObject().ToList();
        Assert.Equal(spec.Count, tiers.Count);
        var props = typeof(GameProto.Core.Config.ArenaTier).GetProperties();
        for (int i = 0; i < spec.Count; i++)
        {
            Assert.Equal(int.Parse(spec[i].Name), tiers[i].ID);
            foreach (var f in spec[i].Value.EnumerateObject())
            {
                var prop = props.Single(p => string.Equals(p.Name, f.Name, StringComparison.OrdinalIgnoreCase));
                var actual = prop.GetValue(tiers[i]);
                if (f.Value.ValueKind == JsonValueKind.String) Assert.Equal(f.Value.GetString(), actual);
                else Assert.Equal(f.Value.GetInt32(), actual);
            }
        }
    }

    [Fact]
    public void SpecTables_HaveTheRowCountsListedInTheReadme()
    {
        var readme = File.ReadAllText(Path.Combine(TestConfigs.RepoRoot, "markdown", "README.md"));
        var rows = Regex.Matches(readme, @"\]\((\w+\.md)\) \| (\d+) \|");
        Assert.Equal(8, rows.Count);
        foreach (Match m in rows)
        {
            var file = m.Groups[1].Value;
            int expected = int.Parse(m.Groups[2].Value);
            Assert.Equal(expected, SpecJson(file).EnumerateObject().Count());
        }
    }
}
