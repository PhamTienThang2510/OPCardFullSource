using System.Collections.Generic;
using System.Linq;
using Game.Client.UI;
using UnityEditor;
using UnityEngine;

namespace Game.Client.Editor
{
    /// <summary>
    /// Builds Resources/UI/SummonCine/*.prefab from the original cutscene scenes in AssetResources/Timeline.
    /// Those scenes come with empty shaders and timeline tracks without clips, so this swaps in the game's
    /// shaders and records which original clip drives which object.
    /// </summary>
    public static class SummonCinematicBuilder
    {
        private const string Source = "Assets/AssetResources/Timeline/";
        private const string Clips = "Assets/AssetResources/Common/Anim/";
        private const string Output = "Assets/_Game/Resources/UI/SummonCine/";
        private const string Materials = "Assets/_Game/Materials/SummonCine/";
        private const string SharedWorld = "Assets/_Game/Resources/UI/SummonWorld.prefab";

        private static readonly string[] Additive = { "par_01", "sun", "020", "021", "glow_01" };
        // Camera transition meshes and sea layers that only look right with the original shaders.
        private static readonly string[] Hidden =
            {
            "cloud_mask", "PlaneAdd", "sea_011", "sea_022", "Object001",
            // Outline shells: without their shader they render as black copies of the islands.
            "ChouKa_ShangNiHao_Mesh_03_01x", "ChouKa_ShangNiHao_Mesh_03_02x", "ChouKa_ShangNiHao_Mesh_03_02x (1)"
        };

        private static Dictionary<string, Material> _tuned;
        private static Dictionary<Material, Material> _converted;

        [MenuItem("Game/Build Summon Cutscenes")]
        public static void Build()
        {
            _tuned = new Dictionary<string, Material>();
            foreach (var renderer in AssetDatabase.LoadAssetAtPath<GameObject>(SharedWorld)
                         .GetComponentsInChildren<Renderer>(true))
                foreach (var material in renderer.sharedMaterials)
                    if (material != null && AssetDatabase.GetAssetPath(material).Contains("/_Game/")
                        && !material.name.StartsWith("skybox"))
                        _tuned[material.name] = material;
            _converted = new Dictionary<Material, Material>();
            EnsureFolder(Output);
            EnsureFolder(Materials);

            // Far Seas: Luffy stands up on the figurehead, News Coos and wanted posters fill the high sky.
            var far = new List<(string, string, float, float, float)>
            {
                ("Camera", "Recorded_6_1", 0f, 1f, 0f),
                ("20010_b", "recruitidle_B", 0f, 1f, 0f),
            };
            string[] farBirds = { "FLY_1_0", "FLY_2", "FLY_3_0", "FLY_4" };
            string[] farPosters = { "fly_00", "fly_01_0", "fly_02_0", "fly_03" };
            for (int i = 0; i < 4; i++)
            {
                far.Add(("PaiBaoOu" + (i + 1), farBirds[i], 0f, 1f, 0f));
                far.Add(("TongJiLing_recruitidle_B@fly_0" + i, farPosters[i], 0f, 1f, 0f));
            }
            BuildOne("Far", "recruitidle_B", far, new[] { "TJL_par_01", "haiou", "sun" }, 8.8f,
                new SummonCinematic.Shot[0]);

            // Near Sea: Luffy looks up and the camera tips back to watch the News Coos pass overhead.
            var near = new List<(string, string, float, float, float)>
            {
                ("Camera", "Recorded_32", 0f, 1f, 2.4f),
                ("20010", "idleA_show", 0f, 1f, 0f),
            };
            string[] nearBirds = { "FLY_1", "FLY_2_0", "FLY_3", "FLY_4_0", "FLY_5", "FLY_6" };
            for (int i = 0; i < nearBirds.Length; i++)
                near.Add(("PaiBaoOu" + (i + 1), nearBirds[i], 1.2f, .55f, 0f));
            string[] nearPosters = { "fly_01", "fly_02", "fly_03_0", "fly_04", "fly_05", "fly_06", "fly_07" };
            for (int i = 0; i < nearPosters.Length; i++)
                near.Add(("TongJiLing_recruitidle_A@fly_0" + (i + 1), nearPosters[i], 2f, .6f, 0f));
            BuildOne("Near", "recruitidle_A", near, new[] { "TJL_par_01", "sun" }, 5.6f, new[]
            {
                // Open on the whole sail, then settle into the camera clip's own framing.
                new SummonCinematic.Shot
                    { time = 0f, keepPosition = true, angles = new Vector3(-20f, 163f, 0f), fov = 59.5f },
                new SummonCinematic.Shot
                    { time = .75f, blend = .8f, keepPosition = true, angles = new Vector3(-8.7f, 155.4f, 0f), fov = 59f },
                new SummonCinematic.Shot
                    { time = 1.7f, blend = 1f, keepPosition = true, angles = new Vector3(-82f, 178f, 0f), fov = 66f }
            });

            // Faction: Luffy scans the horizon with his telescope and finds a treasure chest adrift.
            var faction = new List<(string, string, float, float, float)>
            {
                ("20010", "recruitidle_C_0", 0f, 1f, 0f),
                ("Treasure@recruitidle_C", "recruitidle_C", 2.2f, 1f, 0f),
            };
            BuildOne("Faction", "recruitidle_C", faction, new[] { "shuihua" }, 4.8f, new[]
            {
                // Beside Luffy while he uses the telescope, then out to sea.
                Look(0f, 0f, new Vector3(2.59f, 1.04f, 1.45f), new Vector3(8f, 248f, 0f), 40f),
                Look(.2f, 1.3f, new Vector3(1.95f, .99f, 1.25f), new Vector3(6f, 252f, 0f), 40f),
                Look(1.05f, .5f, new Vector3(1.53f, .97f, 1.11f), new Vector3(3f, 252f, 0f), 40f), // push in
                Look(1.6f, .4f, new Vector3(-.99f, 1.09f, .87f), new Vector3(10f, 292f, 5f), 40f),
                // The chest found through the telescope.
                Look(2f, 0f, new Vector3(14.59f, .26f, 28.27f), new Vector3(14f, 35f, 0f), 42f),
                Look(2f, 2.2f, new Vector3(14.92f, .1f, 28.73f), new Vector3(14f, 35f, 0f), 42f),
            });
            AssetDatabase.SaveAssets();
        }

        private static SummonCinematic.Shot Look(float time, float blend, Vector3 position, Vector3 angles,
            float fov) =>
            new SummonCinematic.Shot { time = time, blend = blend, position = position, angles = angles, fov = fov };

        private static void BuildOne(string name, string source,
            List<(string target, string clip, float start, float speed, float hold)> plan,
            string[] particleNames, float length, SummonCinematic.Shot[] shots)
        {
            var root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Source + source + ".prefab"));
            root.name = name;
            try
            {
                var objects = root.GetComponentsInChildren<Transform>(true);
                foreach (var item in objects)
                {
                    GameObjectUtility.RemoveMonoBehavioursWithMissingScript(item.gameObject);
                    foreach (var script in item.GetComponents<MonoBehaviour>()) Object.DestroyImmediate(script);
                }
                foreach (var director in root.GetComponentsInChildren<UnityEngine.Playables.PlayableDirector>(true))
                    Object.DestroyImmediate(director);
                foreach (var listener in root.GetComponentsInChildren<AudioListener>(true))
                    Object.DestroyImmediate(listener);

                var particles = new List<ParticleSystem>();
                foreach (var system in root.GetComponentsInChildren<ParticleSystem>(true))
                {
                    bool root_ = particleNames.Contains(system.name);
                    bool child = system.transform.parent != null
                        && system.transform.parent.GetComponentInParent<ParticleSystem>(true) != null;
                    if (!root_ || child) continue;
                    foreach (var part in system.GetComponentsInChildren<ParticleSystem>(true))
                    {
                        part.useAutoRandomSeed = false;
                        part.randomSeed = 7;
                    }
                    particles.Add(system);
                }
                var kept = new HashSet<ParticleSystem>(
                    particles.SelectMany(system => system.GetComponentsInChildren<ParticleSystem>(true)));

                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    var system = renderer.GetComponent<ParticleSystem>();
                    bool empty = renderer.sharedMaterials.All(material => material == null);
                    // An emitter that only parents others has no material but must keep playing.
                    if (system != null && kept.Contains(system) && empty)
                    {
                        renderer.enabled = false;
                        continue;
                    }
                    if ((Hidden.Contains(renderer.name) && !(name == "Faction" && renderer.name == "PlaneAdd"))
                        || (system != null && !kept.Contains(system)) || empty)
                    {
                        Object.DestroyImmediate(renderer);
                        if (system != null) Object.DestroyImmediate(system);
                        continue;
                    }
                    // The chest scene has no other sea surface than this plane.
                    if (renderer.name == "Water" || (name == "Faction" && renderer.name == "PlaneAdd"))
                    {
                        renderer.sharedMaterial = _tuned["OP_ChouKa_Mat_05"];
                        continue;
                    }
                    renderer.sharedMaterials = renderer.sharedMaterials.Select(Convert).ToArray();
                    if (renderer is SkinnedMeshRenderer skinned) skinned.updateWhenOffscreen = true;
                }

                var tracks = new List<SummonCinematic.Track>();
                foreach (var step in plan)
                {
                    var target = objects.FirstOrDefault(item => item != null && item.name == step.target);
                    var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Clips + step.clip + ".anim");
                    if (target == null || clip == null)
                        throw new System.InvalidOperationException($"{name}: missing {step.target}/{step.clip}");
                    var animator = target.GetComponent<Animator>();
                    if (animator == null) animator = target.gameObject.AddComponent<Animator>();
                    animator.runtimeAnimatorController = null;
                    animator.applyRootMotion = false;
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    tracks.Add(new SummonCinematic.Track
                    {
                        target = animator, clip = clip, start = step.start, speed = step.speed, hold = step.hold
                    });
                }

                var camera = root.GetComponentInChildren<Camera>(true);
                camera.gameObject.SetActive(true);
                camera.enabled = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.2f, .52f, .88f);
                camera.farClipPlane = 3000f;
                camera.depth = 5f;

                var cinematic = root.AddComponent<SummonCinematic>();
                cinematic.view = camera;
                cinematic.tracks = tracks.ToArray();
                cinematic.particles = particles.ToArray();
                cinematic.length = length;
                cinematic.shots = shots;
                PrefabUtility.SaveAsPrefabAsset(root, Output + name + ".prefab");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static Material Convert(Material original)
        {
            if (original == null) return null;
            if (_tuned.TryGetValue(original.name, out var tuned)) return tuned;
            if (original.shader.name == "Skybox/Cubemap") return original;
            if (_converted.TryGetValue(original, out var done)) return done;

            var saved = new SerializedObject(original);
            var textures = saved.FindProperty("m_SavedProperties.m_TexEnvs");
            string shaderName = original.shader.name;
            bool effect = shaderName.StartsWith("Hym/") || shaderName == "Custom/Unlit_D_Transparent"
                || shaderName == "Effect/UVEffect";
            var material = new Material(Shader.Find(effect ? "Game/Summon Fx" : "Game/Main Hub Scenery"))
            {
                name = original.name
            };
            foreach (var key in new[] { "_MainTexture", "_BaseMap", "_MainTex" })
                if (CopyTexture(textures, key, material, "_MainTex")) break;
            if (effect)
            {
                CopyTexture(textures, "_MainMask", material, "_MainMask");
                if (shaderName.StartsWith("Hym/")) material.color = Tint(saved);
                material.renderQueue = Mathf.Max(2450, original.renderQueue);
                if (Additive.Contains(original.name)) material.SetFloat("_DstBlend", 1f);
                if (original.name.StartsWith("skybox"))
                {
                    // The cloud sheet is drawn dark underneath; the original shader brightened it.
                    material.SetFloat("_Lift", .5f);
                    material.color = new Color(.84f, .93f, 1f, .92f);
                }
            }
            else
            {
                material.SetFloat("_Cull", 0f);
                material.SetFloat("_Cutoff", .3f);
            }

            string path = Materials + original.name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing == null) AssetDatabase.CreateAsset(material, path);
            else
            {
                EditorUtility.CopySerialized(material, existing);
                Object.DestroyImmediate(material);
                material = existing;
            }
            _converted[original] = material;
            return material;
        }

        private static Color Tint(SerializedObject material)
        {
            var colors = material.FindProperty("m_SavedProperties.m_Colors");
            for (int i = 0; i < colors.arraySize; i++)
            {
                var entry = colors.GetArrayElementAtIndex(i);
                if (entry.FindPropertyRelative("first").stringValue == "_TintColor")
                    return entry.FindPropertyRelative("second").colorValue;
            }
            return Color.white;
        }

        private static bool CopyTexture(SerializedProperty textures, string from, Material target, string to)
        {
            for (int i = 0; i < textures.arraySize; i++)
            {
                var entry = textures.GetArrayElementAtIndex(i);
                if (entry.FindPropertyRelative("first").stringValue != from) continue;
                var texture = entry.FindPropertyRelative("second.m_Texture").objectReferenceValue as Texture;
                if (texture == null) return false;
                target.SetTexture(to, texture);
                target.SetTextureScale(to, entry.FindPropertyRelative("second.m_Scale").vector2Value);
                target.SetTextureOffset(to, entry.FindPropertyRelative("second.m_Offset").vector2Value);
                return true;
            }
            return false;
        }

        private static void EnsureFolder(string folder)
        {
            var parts = folder.TrimEnd('/').Split('/');
            string path = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                if (!AssetDatabase.IsValidFolder(path + "/" + parts[i])) AssetDatabase.CreateFolder(path, parts[i]);
                path += "/" + parts[i];
            }
        }
    }
}
