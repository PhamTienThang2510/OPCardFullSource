using UnityEngine;

namespace Game.Client.Core
{
    /// <summary>
    /// Runtime access to shared visual assets. Fonts and primitive meshes come from Resources so
    /// they work in WebGL builds: the built-in font lacks Vietnamese glyphs there, and
    /// GameObject.CreatePrimitive needs the (stripped) physics module for its collider.
    /// </summary>
    public static class GameAssets
    {
        private static Font _font;

        /// <summary>Be Vietnam Pro (SIL OFL, see THIRD_PARTY_NOTICES.md); falls back to Unity's built-in font.</summary>
        public static Font Font
        {
            get
            {
                if (_font == null) _font = Resources.Load<Font>("Fonts/BeVietnamPro-Regular");
                if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _font;
            }
        }

        /// <summary>
        /// A collider-free primitive from the Prim_* prefabs made by ProjectSetup; in the Editor,
        /// falls back to CreatePrimitive (collider removed).
        /// </summary>
        public static GameObject Primitive(PrimitiveType type)
        {
            var prefab = Resources.Load<GameObject>("Prefabs/Prim_" + type);
            if (prefab != null)
            {
                var go = Object.Instantiate(prefab);
                go.name = type.ToString();
                return go;
            }
            var fallback = GameObject.CreatePrimitive(type);
            var col = fallback.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) Object.Destroy(col); else Object.DestroyImmediate(col);
            }
            return fallback;
        }
    }
}
