using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Client.Editor
{
    /// <summary>
    /// Copies the original idle-voyage effects from AssetResources/Scene/OP_GuaJi_Scene.unity into our voyage prefabs:
    /// the ship's bow foam and wake (ships/shipsEffect01..04) under "Thousand Sunny" and the chest's foam card.
    /// (The original WaterHit splash keeps its data in the R channel and is authored around the 22-unit globe pivot, so
    /// VoyageMotion builds its splash from the same foam material instead.)
    /// The original "MS/effect_alpha_cut" shader is an empty stub, so the wake gets "Game/Voyage Wake" materials that keep
    /// the original textures and scroll settings. Re-runnable: earlier imports are replaced.
    /// </summary>
    public static class VoyageFxImport
    {
        private const string SourceScene = "Assets/AssetResources/Scene/OP_GuaJi_Scene.unity";
        private const string WorldPrefab = "Assets/_Game/Resources/UI/VoyageWorld.prefab";
        private const string ChestPrefab = "Assets/_Game/Resources/UI/VoyageChest.prefab";
        private const string MaterialDir = "Assets/_Game/Materials/VoyageWake";
        private const string Center = "HangupRoot/AllCenter_event/Center_event";
        private const string WakeNode = "Ship Wake";

        [MenuItem("GameProto/Import Voyage wake (OP_GuaJi_Scene)")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(SourceScene, OpenSceneMode.Additive);
            try
            {
                var center = Find(scene, Center);
                var ships = center.Find("ship_root/pos_offset/ships");
                var sangli = ships.Find("sangli");

                ImportWake(ships, sangli);
                ImportChestFoam();
                AssetDatabase.SaveAssets();
                Debug.Log("[VoyageFxImport] wake and chest foam imported");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static Transform Find(UnityEngine.SceneManagement.Scene scene, string path)
        {
            string rootName = path.Split('/')[0];
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == rootName)
                {
                    var found = root.transform.Find(path.Substring(rootName.Length + 1));
                    if (found != null) return found;
                }
            throw new IOException("Not found in " + SourceScene + ": " + path);
        }

        /// <summary>Material with the original properties on "Game/Voyage Wake", saved next to the other voyage materials.</summary>
        private static Material WakeMaterial(Material source)
        {
            Directory.CreateDirectory(MaterialDir);
            string path = $"{MaterialDir}/{source.name}.mat";
            var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_Game/Materials/VoyageWake.shader");
            var material = new Material(source) { shader = shader, name = source.name };
            material.renderQueue = 3000;
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(material, existing);
                return existing;
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void ImportWake(Transform ships, Transform sangli)
        {
            var root = PrefabUtility.LoadPrefabContents(WorldPrefab);
            try
            {
                var ship = root.transform.Find("Thousand Sunny");
                var old = ship.Find(WakeNode);
                if (old != null) Object.DestroyImmediate(old.gameObject);

                // "Thousand Sunny" stands where the original "sangli" stood, so the wake goes under it with the inverse
                // of sangli's local transform (= the original "ships" node).
                var wake = new GameObject(WakeNode).transform;
                wake.SetParent(ship, false);
                float scale = 1f / sangli.localScale.x;
                wake.localRotation = Quaternion.Inverse(sangli.localRotation);
                wake.localScale = Vector3.one * scale;
                wake.localPosition = wake.localRotation * (-sangli.localPosition * scale);
                for (int i = 1; i <= 4; i++)
                {
                    var source = ships.Find("shipsEffect0" + i);
                    if (source == null) continue;
                    var copy = Object.Instantiate(source.gameObject, wake, false);
                    copy.name = source.name;
                    copy.transform.localPosition = source.localPosition;
                    copy.transform.localRotation = source.localRotation;
                    copy.transform.localScale = source.localScale;
                    foreach (var collider in copy.GetComponents<Collider>()) Object.DestroyImmediate(collider);
                    var renderer = copy.GetComponent<MeshRenderer>();
                    renderer.sharedMaterial = WakeMaterial(source.GetComponent<MeshRenderer>().sharedMaterial);
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    renderer.receiveShadows = false;
                }
                SetLayer(wake, ship.gameObject.layer);
                PrefabUtility.SaveAsPrefabAsset(root, WorldPrefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ImportChestFoam()
        {
            var root = PrefabUtility.LoadPrefabContents(ChestPrefab);
            try
            {
                var foam = root.transform.Find("boxWater");
                var renderer = foam != null ? foam.GetComponent<MeshRenderer>() : null;
                var source = AssetDatabase.LoadAssetAtPath<Material>("Assets/AssetResources/Material/OP_Guaji_mat003.mat");
                if (renderer != null && source != null)
                {
                    renderer.sharedMaterial = WakeMaterial(source);
                    PrefabUtility.SaveAsPrefabAsset(root, ChestPrefab);
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void SetLayer(Transform t, int layer)
        {
            t.gameObject.layer = layer;
            foreach (Transform child in t) SetLayer(child, layer);
        }
    }
}
