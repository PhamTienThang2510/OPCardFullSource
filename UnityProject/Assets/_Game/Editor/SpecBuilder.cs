using System.Collections.Generic;
using System.Linq;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class SpecBuilder : EditorWindow
{
    string screen = "login";

    [MenuItem("Tools/Build Screen From Spec")]
    static void Open() => GetWindow<SpecBuilder>("Spec Builder");

    void OnGUI()
    {
        screen = EditorGUILayout.TextField("Screen", screen);
        if (GUILayout.Button("Build")) Build(screen);
    }

    [System.Serializable]
    class Node
    {
        public string id, type, asset, text, color, align, anchor;
        public float[] bbox;
        public float font_size;
        public float slice;
    }

    [System.Serializable]
    class Doc
    {
        public string screen;
        public int[] viewport;
        public List<Node> nodes;
    }

    public static void Build(string s)
    {
        var path = $"Assets/_Game/Specs/{s}.json";
        if (!File.Exists(path)) { Debug.LogError("thiếu spec: " + path); return; }
        var doc = JsonUtility.FromJson<Doc>(File.ReadAllText(path));
        var root = new GameObject(s + "_Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var cs = root.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;

        TMP_FontAsset tmpFont = null;
        var fontGuids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/_Game" });
        if (fontGuids.Length > 0)
            tmpFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(fontGuids[0]));

        foreach (var n in doc.nodes)
        {
            var go = new GameObject(n.id, typeof(RectTransform));
            go.transform.SetParent(root.transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(n.bbox[0], -n.bbox[1]);
            rt.sizeDelta = new Vector2(n.bbox[2], n.bbox[3]);

            if (n.type == "image" || n.type == "button" || n.type == "backdrop")
            {
                var img = go.AddComponent<Image>();
                img.raycastTarget = n.type == "button";
                if (!string.IsNullOrEmpty(n.asset))
                {
                    string assetPath = n.asset.StartsWith("Assets/") ? n.asset : "Assets/AssetResources/" + n.asset;
                    var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath)
                             ?? AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Sprite>().FirstOrDefault();
                    if (sp == null) Debug.LogError($"{n.id}: thiếu asset {assetPath}");
                    else
                    {
                        img.sprite = sp;
                        if (n.slice > 0) { img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1f; }
                        else if (n.type != "backdrop") { img.preserveAspect = true; }
                    }
                }
                else if (!string.IsNullOrEmpty(n.color) && ColorUtility.TryParseHtmlString(n.color, out var bgCol))
                {
                    img.color = bgCol;
                }
                if (n.type == "button") go.AddComponent<Button>();
            }
            if (n.type == "text")
            {
                var t = go.AddComponent<TextMeshProUGUI>();
                if (tmpFont != null) t.font = tmpFont;
                t.text = n.text ?? "";
                t.fontSize = n.font_size;
                t.overflowMode = TextOverflowModes.Overflow;
                t.alignment = n.align == "center" ? TextAlignmentOptions.Center
                              : n.align == "right" ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
                if (!string.IsNullOrEmpty(n.color) && ColorUtility.TryParseHtmlString(n.color, out var c)) t.color = c;
            }
        }
        Directory.CreateDirectory("Assets/_Game/Prefabs/UI");
        PrefabUtility.SaveAsPrefabAsset(root, $"Assets/_Game/Prefabs/UI/{s}.prefab");
        Object.DestroyImmediate(root);
        Debug.Log("built " + s);
    }
}
