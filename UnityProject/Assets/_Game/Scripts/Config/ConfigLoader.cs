using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Game.Client.Core;
using GameProto.Core.Config;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.Client.Config
{
    /// <summary>
    /// Loads Configs/*.json (copied to StreamingAssets/Configs by tools/sync-client.mjs) into the
    /// shared <see cref="GameConfig"/>. Uses UnityWebRequest because on WebGL StreamingAssets is an HTTP URL.
    /// </summary>
    public static class ConfigLoader
    {
        public static readonly string[] Files =
        {
            "attributes.json", "heroes.json", "skills.json", "buffs.json", "stages.json", "gacha.json", "progression.json", "equips.json", "adventure.json", "monsters.json",
        };

        public static string StreamingDirectory => Path.Combine(Application.streamingAssetsPath, "Configs");

        /// <summary>Builds and validates the config from file contents (file name → JSON text).</summary>
        public static GameConfig Build(Func<string, string> read)
        {
            return new GameConfig(
                Json.Deserialize<List<AttributeConfig>>(read("attributes.json")),
                Json.Deserialize<List<HeroConfig>>(read("heroes.json")),
                Json.Deserialize<List<SkillConfig>>(read("skills.json")),
                Json.Deserialize<List<BuffConfig>>(read("buffs.json")),
                Json.Deserialize<List<StageConfig>>(read("stages.json")),
                Json.Deserialize<List<GachaBannerConfig>>(read("gacha.json")),
                Json.Deserialize<ProgressionConfig>(read("progression.json")),
                Json.Deserialize<List<EquipConfig>>(read("equips.json")),
                Json.Deserialize<AdventureConfig>(read("adventure.json")),
                Json.Deserialize<List<MonsterConfig>>(read("monsters.json")));
        }

        /// <summary>Synchronous load from a folder on disk (Editor tools and tests).</summary>
        public static GameConfig LoadFromDirectory(string dir) => Build(f => File.ReadAllText(Path.Combine(dir, f)));

        /// <summary>URL for a StreamingAssets config file, valid for UnityWebRequest on every platform.</summary>
        public static string FileUrl(string streamingAssetsPath, string file)
        {
            var path = streamingAssetsPath.TrimEnd('/') + "/Configs/" + file;
            return path.Contains("://") ? path : new Uri(path).AbsoluteUri;
        }

        public static IEnumerator LoadFromStreamingAssets(Action<GameConfig> onLoaded, Action<string> onError)
        {
            var texts = new Dictionary<string, string>();
            foreach (var file in Files)
            {
                using (var req = UnityWebRequest.Get(FileUrl(Application.streamingAssetsPath, file)))
                {
                    yield return req.SendWebRequest();
                    if (req.result != UnityWebRequest.Result.Success)
                    {
                        onError?.Invoke($"Cannot load {file}: {req.error}");
                        yield break;
                    }
                    texts[file] = req.downloadHandler.text;
                }
            }

            GameConfig cfg;
            try
            {
                cfg = Build(f => texts[f]);
            }
            catch (Exception ex)
            {
                onError?.Invoke(ex.Message);
                yield break;
            }
            onLoaded?.Invoke(cfg);
        }
    }
}
