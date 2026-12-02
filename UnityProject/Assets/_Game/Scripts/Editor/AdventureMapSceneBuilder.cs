using System.Collections.Generic;
using System.Linq;
using Game.Client.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Client.Editor
{
    /// <summary>
    /// Builds Resources/UI/AdventureMapScene.prefab, the animated map table, from the original
    /// OP_MaoXianUI scene. Most of its shaders were exported without code, so they are swapped for the
    /// game's stand-ins here.
    /// </summary>
    public static class AdventureMapSceneBuilder
    {
        private const string Source = "Assets/AssetResources/Scene/OP_MaoXianUI.unity";
        private const string Clip = "Assets/AssetResources/Common/Anim/OP_MaoXian_ANI.anim";
        private const string Textures = "Assets/AssetResources/Texture/";
        private const string EffectTextures = "Assets/AssetResources/UI/";
        private const string Output = "Assets/_Game/Resources/UI/AdventureMapScene.prefab";
        private const string Materials = "Assets/_Game/Materials/AdventureMap/";

        // Particle emitters kept: Baratie's chimney smoke, the sparkles and the sun rays.
        private static readonly string[] Particles =
            { "OP_MaoXian_mat22", "OP_MaoXian_mat23", "OP_MaoXian_mat12" };

        [MenuItem("Game/Build Adventure Map")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Materials.TrimEnd('/')))
                AssetDatabase.CreateFolder("Assets/_Game/Materials", "AdventureMap");

            var open = SceneManager.GetSceneByPath(Source);
            bool wasOpen = open.isLoaded;
            if (!wasOpen) open = EditorSceneManager.OpenScene(Source, OpenSceneMode.Additive);
            GameObject root;
            try
            {
                root = Object.Instantiate(open.GetRootGameObjects().First(item => item.name == "Root"));
            }
            finally
            {
                if (!wasOpen) EditorSceneManager.CloseScene(open, true);
            }

            root.name = "AdventureMapScene";
            try
            {
                Prepare(root);
                PrefabUtility.SaveAsPrefabAsset(root, Output);
                AssetDatabase.SaveAssets();
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static void Prepare(GameObject root)
        {
            var objects = root.GetComponentsInChildren<Transform>(true);
            foreach (var item in objects)
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(item.gameObject);
                foreach (var script in item.GetComponents<MonoBehaviour>()) Object.DestroyImmediate(script);
            }
            foreach (var listener in root.GetComponentsInChildren<AudioListener>(true))
                Object.DestroyImmediate(listener);

            var made = Replacements();
            var particles = new List<ParticleSystem>();
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                var system = renderer.GetComponent<ParticleSystem>();
                string first = renderer.sharedMaterial != null ? renderer.sharedMaterial.name : "";
                // SceneEffect only darkens the edges; the screen draws its own vignette.
                if (renderer.name == "SceneEffect" || (system != null && !Particles.Contains(first)))
                {
                    Object.DestroyImmediate(renderer);
                    if (system != null) Object.DestroyImmediate(system);
                    continue;
                }
                renderer.sharedMaterials = renderer.sharedMaterials
                    .Select(material => material == null || !made.TryGetValue(material.name, out var swap)
                        ? material
                        : swap.name == "OP_MaoXian_mat08" ? Folding(renderer, swap, material.name) : swap)
                    .ToArray();
                if (renderer is SkinnedMeshRenderer skinned) skinned.updateWhenOffscreen = true;
                if (system == null) continue;
                system.useAutoRandomSeed = false;
                system.randomSeed = 7;
                particles.Add(system);
            }

            var plan = objects.First(item => item != null && item.name == "plan");
            var animator = plan.GetComponent<Animator>();
            if (animator == null) animator = plan.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = null;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Clip);

            var camera = root.GetComponentInChildren<Camera>(true);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.16f, .09f, .05f);
            camera.allowHDR = false;

            var cinematic = root.AddComponent<SummonCinematic>();
            cinematic.view = camera;
            cinematic.tracks = new[]
            {
                new SummonCinematic.Track { target = animator, clip = clip, speed = 1f }
            };
            cinematic.shots = new SummonCinematic.Shot[0];
            cinematic.particles = particles.ToArray();
            cinematic.length = clip.length;
        }

        private static Dictionary<string, Material> Replacements()
        {
            var atlas = Texture("OP_MaoXian_tex07");
            var made = new Dictionary<string, Material>();
            // Island cards, trees and clouds are cut-outs of the map atlas, each faded by its own property.
            Add(made, "04", Card(atlas, Color.white, Fade.BaseColor));
            foreach (var name in new[] { "06", "14", "20" }) Add(made, name, Card(atlas, Color.white, Fade.Cloud));
            foreach (var name in new[] { "24", "27" }) Add(made, name, Card(atlas, Color.white, Fade.Alpha));
            // The island itself pops open; Prepare gives each card its own fold line.
            Add(made, "08", Card(atlas, Color.white, Fade.Island));

            Add(made, "22", Plain(Effect("hym_hyh_smoke_003"), new Color(1f, 1f, 1f, .56f), false));
            Add(made, "23", Plain(Effect("hym_hyh_glow_005"), Color.white, true));
            Add(made, "12", Plain(Texture("OP_MaoXian_tex04"), new Color(1f, .93f, .75f, .6f), true));
            // Rainbow over the sky island.
            // The clip only raises its alpha to 0.16; the original tint was 3.2 times bright.
            Add(made, "18", Card(Texture("OP_MaoXian_tex09"), new Color(1f, 1f, 1f, 3.2f), Fade.Alpha));

            // Waves along the sea.
            var waves = Flow(Texture("OP_MaoXian_tex02"), Texture("OP_MaoXian_tex01"), null, Color.white,
                new Vector2(-.35f, 0f), Vector2.zero);
            waves.SetTextureOffset("_MaskTex", new Vector2(.75f, 0f));
            Add(made, "01", waves);

            // The two discs of the whirlpool.
            var caustic = Effect("hym_wjy_turbulance_006");
            var band = Texture("OP_MaoXian_tex08");
            var foam = Flow(null, caustic, band, new Color(.62f, .96f, 1f, 2.4f), Vector2.zero,
                new Vector2(.1f, -.1f));
            foam.SetTextureScale("_MaskTex", new Vector2(3f, 1f));
            Add(made, "15", foam);
            var deep = Flow(null, caustic, band, new Color(.10f, .30f, .50f, 1.3f), Vector2.zero,
                new Vector2(.1f, -.06f));
            deep.SetTextureScale("_MaskTex", new Vector2(3f, .1f));
            Add(made, "16", deep);

            // Water glints around the island bases.
            var lines = Effect("hym_wjy_wenli_005_002");
            var ripple = Flow(null, lines, Texture("OP_MaoXian_tex10"), new Color(.6f, .93f, 1f, .6f),
                Vector2.zero, new Vector2(0f, .2f));
            ripple.SetTextureScale("_MaskTex", new Vector2(4f, 2f));
            Add(made, "19", ripple);
            Add(made, "21", Flow(null, lines, null, new Color(.55f, .95f, 1f, .2f), Vector2.zero,
                new Vector2(0f, 1f)));
            return made;
        }

        private static Material Plain(Texture texture, Color tint, bool additive)
        {
            var material = new Material(Shader.Find("Game/Summon Fx")) { mainTexture = texture, color = tint };
            material.renderQueue = 3000;
            if (additive) material.SetFloat("_DstBlend", 1f);
            return material;
        }

        private enum Fade { BaseColor, Cloud, Island, Alpha }

        private static Material Card(Texture texture, Color tint, Fade fade)
        {
            var material = new Material(Shader.Find("Game/Map Card")) { mainTexture = texture, color = tint };
            material.SetFloat("_Mode", (float)fade);
            material.renderQueue = 3000;
            return material;
        }

        // An island card is two quads sharing a middle line; uv2.x (0, 0.5, 1) marks the three edges.
        private static Material Folding(Renderer renderer, Material shared, string original)
        {
            var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
            int part = System.Array.FindIndex(renderer.sharedMaterials,
                material => material != null && material.name == original);
            var points = mesh.vertices;
            var marks = mesh.uv2;
            var used = mesh.GetTriangles(part).Distinct().ToArray();
            float middle = points[used.First(i => Mathf.Abs(marks[i].x - .5f) < .1f)].x;
            float edge = points[used.First(i => marks[i].x < .1f)].x;

            var material = new Material(shared);
            material.SetFloat("_Spine", middle);
            material.SetFloat("_Half", edge - middle);
            return Save(material, shared.name + "_" + renderer.name);
        }

        private static Material Flow(Texture main, Texture mask, Texture fade, Color tint, Vector2 mainSpeed,
            Vector2 maskSpeed)
        {
            var material = new Material(Shader.Find("Game/Map Flow")) { color = tint, renderQueue = 3000 };
            if (main != null) material.SetTexture("_MainTex", main);
            if (mask != null) material.SetTexture("_MaskTex", mask);
            if (fade != null) material.SetTexture("_FadeTex", fade);
            material.SetVector("_MainSpeed", mainSpeed);
            material.SetVector("_MaskSpeed", maskSpeed);
            return material;
        }

        private static void Add(Dictionary<string, Material> made, string number, Material material)
        {
            string name = "OP_MaoXian_mat" + number;
            made[name] = Save(material, name);
        }

        private static Material Save(Material material, string name)
        {
            material.name = name;
            string path = Materials + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing == null) AssetDatabase.CreateAsset(material, path);
            else
            {
                EditorUtility.CopySerialized(material, existing);
                Object.DestroyImmediate(material);
                material = existing;
            }
            return material;
        }

        private static Texture Texture(string name) => Load(Textures + name + ".png");

        private static Texture Effect(string name) => Load(EffectTextures + name + ".png");

        private static Texture Load(string path)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture>(path);
            if (texture == null) throw new System.InvalidOperationException("Missing " + path);
            return texture;
        }
    }
}
