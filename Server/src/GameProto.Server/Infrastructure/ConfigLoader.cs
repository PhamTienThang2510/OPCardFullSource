using System.Text.Json;
using GameProto.Core.Config;

namespace GameProto.Server.Infrastructure;

/// <summary>Reads Configs/*.json into a validated <see cref="GameConfig"/>.</summary>
public static class ConfigLoader
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static GameConfig LoadFromDirectory(string dir)
    {
        if (!Directory.Exists(dir)) throw new DirectoryNotFoundException($"Config directory not found: {dir}");
        return new GameConfig(
            Read<List<AttributeConfig>>(dir, "attributes.json"),
            Read<List<HeroConfig>>(dir, "heroes.json"),
            Read<List<SkillConfig>>(dir, "skills.json"),
            Read<List<BuffConfig>>(dir, "buffs.json"),
            Read<List<StageConfig>>(dir, "stages.json"),
            Read<List<GachaBannerConfig>>(dir, "gacha.json"),
            Read<ProgressionConfig>(dir, "progression.json"),
            Read<List<EquipConfig>>(dir, "equips.json"),
            File.Exists(Path.Combine(dir, "adventure.json")) ? Read<AdventureConfig>(dir, "adventure.json") : null,
            Read<List<MonsterConfig>>(dir, "monsters.json"));
    }

    /// <summary>Finds the repo's Configs/ folder by walking up from <paramref name="start"/>.</summary>
    public static string? FindConfigDirectory(string start)
    {
        for (var d = new DirectoryInfo(start); d != null; d = d.Parent)
        {
            var candidate = Path.Combine(d.FullName, "Configs");
            if (File.Exists(Path.Combine(candidate, "heroes.json"))) return candidate;
        }
        return null;
    }

    private static T Read<T>(string dir, string file)
    {
        var path = Path.Combine(dir, file);
        if (!File.Exists(path)) throw new FileNotFoundException($"Missing config file {file}", path);
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options)
                   ?? throw new ConfigException(new[] { $"{file}: empty" });
        }
        catch (JsonException ex)
        {
            throw new ConfigException(new[] { $"{file}: {ex.Message}" });
        }
    }
}
