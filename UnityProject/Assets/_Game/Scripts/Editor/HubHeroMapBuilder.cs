using System.IO;
using Game.Client.UI;
using UnityEditor;
using UnityEngine;

namespace Game.Client.Editor
{
    public static class HubHeroMapBuilder
    {
        private const string Output = "Assets/_Game/Resources/UI/HubHeroMap.asset";
        private const string Art = "Assets/AssetResources/UI/";

        [MenuItem("Game/Build Hub Hero Map")]
        public static void Build()
        {
            var map = AssetDatabase.LoadAssetAtPath<HubHeroMap>(Output);
            if (map == null)
            {
                map = ScriptableObject.CreateInstance<HubHeroMap>();
                AssetDatabase.CreateAsset(map, Output);
            }
            map.frame = Load(Art + "common_bg/common_bg_4.asset");
            map.card = Load(Art + "heroquality/quality_5.asset");
            map.check = Load(Art + "common/common_42.asset");
            map.checkBack = Load(Art + "common/common_43.asset");
            map.swapButton = Load(Art + "common/common_9.asset");
            map.highlight = Load(Art + "common/common_49.asset");

            map.entries.Clear();
            foreach (var file in Directory.GetFiles(Art + "headcircle", "headcircle_1????.asset"))
            {
                var key = Path.GetFileNameWithoutExtension(file).Substring("headcircle_".Length);
                var entry = new HubHeroMap.Entry { key = key };
                var display = "2" + key.Substring(1);
                var anim = $"Assets/AssetResources/Heros/{display}/Anim/";
                if (!File.Exists(anim + "stand.anim")) continue;

                entry.display = AssetDatabase.LoadAssetAtPath<GameObject>(
                    $"Assets/AssetResources/_Config/Data/models/heros/{display}/{display}.prefab");
                entry.stand = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(anim + display + "_animator.controller");
                map.entries.Add(entry);
            }
            EditorUtility.SetDirty(map);
            AssetDatabase.SaveAssets();
        }

        private static Sprite Load(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) Debug.LogWarning("Missing sprite " + path);
            return sprite;
        }
    }
}
