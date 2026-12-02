using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>Builds uGUI elements in code (placeholder look, no hand-made prefabs).</summary>
    public static class UIFactory
    {
        public static readonly Color PanelColor = new Color(0.1f, 0.12f, 0.17f, 0.96f);
        public static readonly Color CardColor = new Color(0.17f, 0.2f, 0.27f, 1f);
        public static readonly Color ButtonColor = new Color(0.25f, 0.45f, 0.85f, 1f);
        public static readonly Color DangerColor = new Color(0.75f, 0.3f, 0.3f, 1f);
        public static readonly Color DisabledColor = new Color(0.3f, 0.3f, 0.33f, 1f);
        public static readonly Color Gold = new Color(1f, 0.85f, 0.35f);

        public static Font Font => Game.Client.Core.GameAssets.Font;

        public static Canvas CreateCanvas(string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null || UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
            UnityEngine.Object.DontDestroyOnLoad(go);
        }

        public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static RectTransform Panel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, float padding = 0f)
        {
            var rt = Rect(parent, name, anchorMin, anchorMax);
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = color.a > 0.01f;
            return rt;
        }

        public static Text Label(Transform parent, string text, int size = 24, TextAnchor align = TextAnchor.MiddleLeft, Color? color = null)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = Font;
            t.fontSize = size;
            t.alignment = align;
            t.color = color ?? Color.white;
            t.text = text;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            Stretch((RectTransform)go.transform);
            return t;
        }

        public static Button Button(Transform parent, string label, UnityAction onClick, Color? color = null, int fontSize = 24)
        {
            var go = new GameObject("Button_" + label, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color ?? ButtonColor;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            if (onClick != null) btn.onClick.AddListener(onClick);
            var text = Label(go.transform, label, fontSize, TextAnchor.MiddleCenter);
            text.rectTransform.offsetMin = new Vector2(8, 4);
            text.rectTransform.offsetMax = new Vector2(-8, -4);
            return btn;
        }

        public static void SetButton(Button b, string label, bool interactable)
        {
            b.interactable = interactable;
            var t = b.GetComponentInChildren<Text>();
            if (t != null && label != null) t.text = label;
        }

        public static InputField Input(Transform parent, string value, string placeholder)
        {
            var go = new GameObject("Input", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.92f, 0.93f, 0.96f);
            var input = go.AddComponent<InputField>();

            var text = Label(go.transform, "", 24, TextAnchor.MiddleLeft, Color.black);
            text.supportRichText = false;
            text.rectTransform.offsetMin = new Vector2(12, 4);
            text.rectTransform.offsetMax = new Vector2(-12, -4);
            var ph = Label(go.transform, placeholder, 24, TextAnchor.MiddleLeft, new Color(0.4f, 0.4f, 0.45f));
            ph.fontStyle = FontStyle.Italic;
            ph.rectTransform.offsetMin = new Vector2(12, 4);
            ph.rectTransform.offsetMax = new Vector2(-12, -4);

            input.textComponent = text;
            input.placeholder = ph;
            input.text = value ?? "";
            return input;
        }

        /// <summary>Vertical scroll list; returns the content transform to add rows to.</summary>
        public static RectTransform ScrollList(Transform parent, Vector2 anchorMin, Vector2 anchorMax, float spacing = 8f)
        {
            var root = Panel(parent, "Scroll", new Color(0, 0, 0, 0.15f), anchorMin, anchorMax);
            var scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30f;

            var viewport = Rect(root, "Viewport", Vector2.zero, Vector2.one);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = Rect(viewport, "Content", new Vector2(0, 1), new Vector2(1, 1));
            content.pivot = new Vector2(0.5f, 1f);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport;
            scroll.content = content;
            return content;
        }

        /// <summary>A fixed-height card for lists (child of a layout group).</summary>
        public static RectTransform Row(Transform list, float height, Color? color = null)
        {
            var rt = Panel(list, "Row", color ?? CardColor, Vector2.zero, Vector2.one);
            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            return rt;
        }

        /// <summary>Places <paramref name="rt"/> by normalized anchors inside its parent.</summary>
        public static T At<T>(this T c, float xMin, float yMin, float xMax, float yMax) where T : Component
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = new Vector2(xMin, yMin);
            rt.anchorMax = new Vector2(xMax, yMax);
            rt.offsetMin = new Vector2(4, 4);
            rt.offsetMax = new Vector2(-4, -4);
            return c;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static void ClearChildren(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var child = t.GetChild(i).gameObject;
                if (Application.isPlaying) UnityEngine.Object.Destroy(child); else UnityEngine.Object.DestroyImmediate(child);
            }
        }

        /// <summary>m:ss (or h:mm:ss) countdown text.</summary>
        public static string Countdown(long seconds)
        {
            if (seconds < 0) seconds = 0;
            long h = seconds / 3600, m = seconds / 60 % 60, s = seconds % 60;
            return h > 0 ? $"{h}:{m:00}:{s:00}" : $"{m}:{s:00}";
        }

        // ASCII only: the built-in font has no ★ glyph on WebGL.
        public static string Stars(int n) => n <= 0 ? "-" : new string('*', Math.Min(n, 6));

        /// <summary>K/M/B abbreviation for large numbers (period-decimal, matches the codebase's existing "K" convention).</summary>
        public static string Abbreviate(long n)
        {
            long abs = Math.Abs(n);
            if (abs < 1000) return n.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (abs < 1000000L) return (n / 1000.0).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "K";
            if (abs < 1000000000L) return (n / 1000000.0).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "M";
            return (n / 1000000000.0).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "B";
        }
    }
}
