using System.Text.Json;
using GameProto.Core.Config;

namespace GameProto.Core.Tests;

/// <summary>Mutable copies of the config tables, so a test can tweak them before building a GameConfig.</summary>
public sealed class Tables
{
    public List<AttributeConfig> Attributes = [];
    public List<HeroConfig> Heroes = [];
    public List<SkillConfig> Skills = [];
    public List<BuffConfig> Buffs = [];
    public List<StageConfig> Stages = [];
    public List<GachaBannerConfig> Banners = [];
    public ProgressionConfig Progression = new();
    public List<EquipConfig> Equips = [];
    public AdventureConfig? Adventure;
    public List<MonsterConfig> Monsters = [];

    public GameConfig Build() => new(Attributes, Heroes, Skills, Buffs, Stages, Banners, Progression, Equips, Adventure, Monsters);

    public HeroConfig Hero(int id) => Heroes.Single(h => h.Id == id);
    public SkillConfig Skill(int id) => Skills.Single(s => s.Id == id);

    /// <summary>Adds a hero with flat stats (no growth) and the given skills.</summary>
    public HeroConfig AddHero(int id, int hp, int atk, int def, int spd, params int[] skillIds)
    {
        var h = new HeroConfig
        {
            Id = id, Name = $"Test{id}", Role = "DPS", Element = "Iron", Rarity = 4,
            BaseStats = new StatBlock { Hp = hp, Atk = atk, Def = def, Spd = spd },
            GrowthStats = new StatBlock(),
            SkillIds = skillIds.ToList(),
        };
        Heroes.Add(h);
        return h;
    }

    public SkillConfig AddSkill(int id, string type, double coeff, string rule = TargetRules.FrontSingle,
        int rageCost = 0, int cooldown = 0, params int[] buffIds)
    {
        var s = new SkillConfig
        {
            Id = id, Name = $"Skill{id}", Type = type, DmgCoeff = coeff, TargetRule = rule,
            RageCost = rageCost, Cooldown = cooldown, BuffIds = buffIds.ToList(), AnimKey = "attack", FxKey = "fx",
        };
        Skills.Add(s);
        return s;
    }

    public void SetCrit(int rateBp, int dmgBp)
    {
        Attributes.Single(a => a.Id == AttrIds.CritRate).StartValue = rateBp;
        Attributes.Single(a => a.Id == AttrIds.CritDmg).StartValue = dmgBp;
    }
}

public static class TestConfigs
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string ConfigDir { get; } = FindConfigDir();

    public static string RepoRoot => Path.GetDirectoryName(ConfigDir)!;

    /// <summary>Fresh copy of the real Configs/*.json tables.</summary>
    public static Tables LoadTables() => new()
    {
        Attributes = Read<List<AttributeConfig>>("attributes.json"),
        Heroes = Read<List<HeroConfig>>("heroes.json"),
        Skills = Read<List<SkillConfig>>("skills.json"),
        Buffs = Read<List<BuffConfig>>("buffs.json"),
        Stages = Read<List<StageConfig>>("stages.json"),
        Banners = Read<List<GachaBannerConfig>>("gacha.json"),
        Progression = Read<ProgressionConfig>("progression.json"),
        Equips = Read<List<EquipConfig>>("equips.json"),
        Adventure = Read<AdventureConfig>("adventure.json"),
        Monsters = Read<List<MonsterConfig>>("monsters.json"),
    };

    public static GameConfig Real() => LoadTables().Build();

    private static T Read<T>(string file) =>
        JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(ConfigDir, file)), Options)!;

    private static string FindConfigDir()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var c = Path.Combine(d.FullName, "Configs");
            if (File.Exists(Path.Combine(c, "heroes.json"))) return c;
        }
        throw new DirectoryNotFoundException("Configs/ not found above " + AppContext.BaseDirectory);
    }
}
