using System.IO;
using System.Linq;
using Game.Client.Battle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Client.Editor
{
    /// <summary>
    /// Generates the placeholder content (prefabs, scenes, build settings) so the project can be
    /// rebuilt from scripts alone. Batch use:
    ///   Unity.exe -batchmode -quit -nographics -projectPath UnityProject -executeMethod Game.Client.Editor.ProjectSetup.Run
    ///   Unity.exe -batchmode -quit -nographics -projectPath UnityProject -executeMethod Game.Client.Editor.ProjectSetup.BuildWebGL
    /// </summary>
    public static class ProjectSetup
    {
        public const string PrefabDir = "Assets/_Game/Resources/Prefabs";
        public const string SceneDir = "Assets/_Game/Scenes";
        public const string BootScene = SceneDir + "/Boot.unity";
        public const string BattleScene = SceneDir + "/Battle.unity";

        /// <summary>WebGL output goes straight into the server's static folder (served with /ws on one origin).</summary>
        public static string WebGLOutput => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "Server", "src", "GameProto.Server", "wwwroot"));

        [MenuItem("GameProto/Setup Project (prefabs, scenes, settings)")]
        public static void Run()
        {
            CreatePrefabs();
            CreateBootScene();
            CreateBattleScene();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootScene, true),
                new EditorBuildSettingsScene(BattleScene, true),
                new EditorBuildSettingsScene(GameApp.FormationScenePath, true),
                new EditorBuildSettingsScene(GameApp.BattleScenePath, true),
            };
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ProjectSetup] Done: prefabs, Boot/Battle scenes, build settings, WebGL player settings.");
        }

        [MenuItem("GameProto/Build WebGL into Server wwwroot")]
        public static void BuildWebGL()
        {
            Run();
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                Debug.LogError("[ProjectSetup] WebGL Build Support is not installed for this editor (Unity Hub → Installs → Add modules).");
                if (Application.isBatchMode) EditorApplication.Exit(2);
                return;
            }

            var output = WebGLOutput;
            var options = new BuildPlayerOptions
            {
                scenes = new[] { BootScene, BattleScene, GameApp.FormationScenePath, GameApp.BattleScenePath },
                locationPathName = output,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            bool ok = report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
            Debug.Log($"[ProjectSetup] WebGL build {report.summary.result} → {output} ({report.summary.totalSize / (1024 * 1024)} MB)");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        // ------------------------------------------------------------------ prefabs

        private static void CreatePrefabs()
        {
            Directory.CreateDirectory(PrefabDir);
            SavePrimitive("Unit_Cube", PrimitiveType.Cube);
            SavePrimitive("Unit_Capsule", PrimitiveType.Capsule);
            // Collider-free primitives for runtime use (GameAssets.Primitive): CreatePrimitive
            // in a WebGL player logs errors because the physics module is stripped.
            foreach (var t in new[] { PrimitiveType.Cube, PrimitiveType.Capsule, PrimitiveType.Cylinder, PrimitiveType.Quad, PrimitiveType.Plane })
                SavePrimitive("Prim_" + t, t);

            var fx = new GameObject(FxManager.PrefabName);
            var ps = fx.AddComponent<ParticleSystem>();
            FxManager.ConfigureBurst(ps);
            var renderer = fx.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat")
                                      ?? AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");
            PrefabUtility.SaveAsPrefabAsset(fx, $"{PrefabDir}/{FxManager.PrefabName}.prefab");
            Object.DestroyImmediate(fx);
        }

        private static void SavePrimitive(string name, PrimitiveType type)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
            Object.DestroyImmediate(go);
        }

        // ------------------------------------------------------------------ scenes

        private static void CreateBootScene()
        {
            Directory.CreateDirectory(SceneDir);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("UICamera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.09f);
            cam.cullingMask = 0; // UI is Screen Space Overlay; this camera only clears the screen
            cam.depth = -10;

            new GameObject("GameApp").AddComponent<GameApp>();
            EditorSceneManager.SaveScene(scene, BootScene);
        }

        private static void CreateBattleScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var root = new GameObject("BattleArena");
            root.AddComponent<BattleArenaMarker>();

            var camGo = new GameObject("BattleCamera");
            camGo.transform.SetParent(root.transform, false);
            BattlePlaybackController.ConfigureCamera(camGo.AddComponent<Camera>());

            var lightGo = new GameObject("Directional Light");
            lightGo.transform.SetParent(root.transform, false);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            Object.DestroyImmediate(ground.GetComponent<Collider>());
            ground.transform.SetParent(root.transform, false);
            ground.transform.localScale = new Vector3(2f, 1f, 1.2f);
            var matPath = $"{SceneDir}/Ground.mat";
            var groundMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (groundMat == null)
            {
                groundMat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(groundMat, matPath);
            }
            groundMat.color = new Color(0.22f, 0.3f, 0.26f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMat;

            new GameObject("BattlePlayback").AddComponent<BattlePlaybackController>();
            EditorSceneManager.SaveScene(scene, BattleScene);
        }

        // ------------------------------------------------------------------ player

        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "OPCard";
            PlayerSettings.productName = "OP Card Auto Battle";
            PlayerSettings.runInBackground = true;
            // Gzip: served by GameProto.Server with Content-Encoding; Brotli would need HTTPS in browsers.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.dataCaching = true;
        }

        /// <summary>Scenes currently in the build, for diagnostics.</summary>
        public static string[] BuildScenes() => EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
    }
}
