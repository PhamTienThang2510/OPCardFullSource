using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.UI
{
    /// <summary>Small procedural sprites used by the hero list (glows, rings, sparkles, gradients).</summary>
    internal static class HeroListShapes
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        /// <summary>Round soft glow, solid in the middle.</summary>
        internal static Sprite Glow => Make("glow", 128, 128, (x, y) =>
        {
            float a = Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y));
            return a * a;
        });

        internal static Sprite Disc => Make("disc", 128, 128, (x, y) => Edge(.97f - Mathf.Sqrt(x * x + y * y), 64));

        internal static Sprite Ring => Make("ring", 256, 256, (x, y) =>
        {
            float d = Mathf.Abs(Mathf.Sqrt(x * x + y * y) - .9f);
            return Mathf.Max(Edge(.045f - d, 128), Mathf.Clamp01(1f - d / .1f) * .45f);
        });

        /// <summary>Thin four-point twinkle.</summary>
        internal static Sprite Sparkle => Make("sparkle", 128, 128, (x, y) =>
        {
            float ax = Mathf.Abs(x), ay = Mathf.Abs(y);
            float cross = Mathf.Clamp01(1f - (Mathf.Sqrt(ax) + Mathf.Sqrt(ay)));
            float core = Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y) * 3.2f);
            return Mathf.Clamp01(cross * 2.6f + core * core);
        });

        /// <summary>Eight-point compass star behind the rarity letters.</summary>
        internal static Sprite Burst => Make("burst", 160, 160, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y), angle = Mathf.Atan2(y, x);
            float tip = Mathf.Pow(Mathf.Abs(Mathf.Cos(angle * 4f)), 5f);
            float main = Mathf.Pow(Mathf.Abs(Mathf.Cos(angle * 2f)), 12f);
            return Edge(.64f + tip * .18f + main * .16f - r, 80);
        });

        internal static Sprite Heart => Make("heart", 160, 160, (x, y) =>
        {
            float u = x * 1.25f, v = y * 1.25f + .1f;
            float a = u * u + v * v - 1f;
            return Edge(-(a * a * a - u * u * v * v * v), 40);
        });

        /// <summary>Opaque on the left, fading out to the right.</summary>
        internal static Sprite FadeRight => Make("fade", 128, 4, (x, y) =>
        {
            float t = Mathf.Clamp01((1f - x) * .5f);
            return t * t * (3f - 2f * t);
        });

        /// <summary>Soft vertical light shaft: bright along the middle, fading toward the bottom.</summary>
        internal static Sprite Beam => Make("beam", 64, 128, (x, y) =>
        {
            float side = Mathf.Clamp01(1f - Mathf.Abs(x));
            return side * side * Mathf.Lerp(.15f, 1f, (y + 1f) * .5f);
        });

        private static float Edge(float signedDistance, float pixels) => Mathf.Clamp01(signedDistance * pixels + .5f);

        private static Sprite Make(string key, int width, int height, Func<float, float, float> alpha)
        {
            if (Cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "HeroList_" + key,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var pixels = new Color32[width * height];
            for (int j = 0; j < height; j++)
                for (int i = 0; i < width; i++)
                {
                    float x = (i + .5f) / width * 2f - 1f, y = (j + .5f) / height * 2f - 1f;
                    pixels[j * width + i] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(alpha(x, y)) * 255f));
                }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.hideFlags = HideFlags.HideAndDontSave;
            Cache[key] = sprite;
            return sprite;
        }
    }
}
