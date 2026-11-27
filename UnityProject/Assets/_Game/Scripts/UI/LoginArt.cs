using UnityEngine;

namespace Game.Client.UI
{
    /// <summary>
    /// Procedural art for the title screen (no external assets): a tropical beach under a blue
    /// evening sky with a big cloud and palm trees, plus round/glow/icon sprites for buttons.
    /// Generated once and cached.
    /// </summary>
    public static class LoginArt
    {
        private static Texture2D _background;
        private static Sprite _circle, _ring, _glow, _broom, _megaphone, _fadeLine, _tapRing, _bottomFade;

        public static Texture2D Background => _background != null ? _background : (_background = PaintBackground(960, 540));
        public static Sprite Circle => _circle != null ? _circle : (_circle = RadialSprite(128, Disk));
        public static Sprite Ring => _ring != null ? _ring : (_ring = RadialSprite(128, RingShape));
        public static Sprite Glow => _glow != null ? _glow : (_glow = RadialSprite(128, r => Mathf.Pow(Mathf.Clamp01(1f - r), 2f)));
        internal static Sprite TapRing => _tapRing != null ? _tapRing : (_tapRing = RadialSprite(128,
            r => 0.42f * Mathf.Exp(-Mathf.Pow((r - 0.83f) / 0.065f, 2f)) +
                 0.58f * Mathf.Exp(-Mathf.Pow((r - 0.83f) / 0.019f, 2f))));

        internal static Sprite BottomFade => _bottomFade != null ? _bottomFade : (_bottomFade = ToSprite(1, 2,
            new[] { new Color32(255, 255, 255, 255), new Color32(255, 255, 255, 0) }));

        public static Sprite Broom => _broom != null ? _broom : (_broom = IconSprite(PaintBroom));
        public static Sprite Megaphone => _megaphone != null ? _megaphone : (_megaphone = IconSprite(PaintMegaphone));

        /// <summary>A horizontal line that is opaque on the right and fades out to the left.</summary>
        public static Sprite FadeLine => _fadeLine != null ? _fadeLine : (_fadeLine = PaintFadeLine());

        private static float Disk(float r) => Mathf.Clamp01((1f - r) * 64f);
        private static float RingShape(float r) => Mathf.Clamp01((1f - r) * 64f) * Mathf.Clamp01((r - 0.86f) * 64f);

        private static Sprite RadialSprite(int size, System.Func<float, float> alpha)
        {
            var px = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - half) / half, dy = (y + 0.5f - half) / half;
                float a = alpha(Mathf.Sqrt(dx * dx + dy * dy));
                px[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255));
            }
            return ToSprite(size, size, px);
        }

        private static Sprite ToSprite(int w, int h, Color32[] px)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite PaintFadeLine()
        {
            const int w = 128, h = 8;
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float a = Mathf.Pow(x / (w - 1f), 0.7f) * Mathf.Clamp01(1f - Mathf.Abs(y + 0.5f - h * 0.5f) / (h * 0.5f) * 1.2f + 0.2f);
                px[y * w + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255));
            }
            return ToSprite(w, h, px);
        }

        // ------------------------------------------------------------------ icons

        private static Sprite IconSprite(System.Action<Coverage> paint)
        {
            const int size = 128;
            var cov = new Coverage(size, size);
            paint(cov);
            var px = new Color32[size * size];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(cov.A[i]) * 255));
            return ToSprite(size, size, px);
        }

        private static void PaintBroom(Coverage c)
        {
            // Handle (top right) going down-left into a fan of bristles.
            c.Capsule(new Vector2(98, 112), new Vector2(66, 72), 6.5f, 6f);
            c.FillQuad(new Vector2(50, 70), new Vector2(76, 56), new Vector2(58, 14), new Vector2(14, 36));
            c.Capsule(new Vector2(48, 70), new Vector2(78, 54), 5f, 5f, erase: false);
            // Cuts between the bristles.
            for (int i = 1; i <= 4; i++)
            {
                float t = i / 5f;
                var top = Vector2.Lerp(new Vector2(54, 60), new Vector2(72, 50), t);
                var bottom = Vector2.Lerp(new Vector2(14, 34), new Vector2(58, 12), t);
                c.Capsule(Vector2.Lerp(top, bottom, 0.3f), bottom - (top - bottom).normalized * 4f, 1.6f, 2.2f, erase: true);
            }
        }

        private static void PaintMegaphone(Coverage c)
        {
            // Mouthpiece, cone opening to the right, handle, and two sound waves.
            c.FillQuad(new Vector2(16, 58), new Vector2(30, 58), new Vector2(30, 82), new Vector2(16, 82));
            c.FillQuad(new Vector2(30, 60), new Vector2(80, 38), new Vector2(80, 102), new Vector2(30, 80));
            c.Capsule(new Vector2(78, 38), new Vector2(78, 102), 4f, 4f);
            c.Capsule(new Vector2(46, 56), new Vector2(52, 30), 6f, 5f);
            c.Arc(new Vector2(82, 70), 22f, -45f, 45f, 3.6f);
            c.Arc(new Vector2(82, 70), 36f, -40f, 40f, 3.6f);
        }

        // ------------------------------------------------------------------ background

        private static Texture2D PaintBackground(int w, int h)
        {
            const float horizon = 0.30f;
            var skyTop = new Color(0.03f, 0.10f, 0.36f);
            var skyMid = new Color(0.10f, 0.34f, 0.74f);
            var skyLow = new Color(0.62f, 0.84f, 0.97f);
            var seaFar = new Color(0.30f, 0.62f, 0.82f);
            var seaNear = new Color(0.45f, 0.86f, 0.92f);
            var sand = new Color(0.93f, 0.94f, 0.88f);
            var island = new Color(0.36f, 0.60f, 0.72f);
            float aspect = (float)w / h;

            var rng = new System.Random(7);
            var stars = new float[w * h];
            for (int i = 0; i < 320; i++)
            {
                int sx = rng.Next(w), sy = rng.Next((int)(h * 0.45f), h);
                stars[sy * w + sx] = (float)rng.NextDouble() * (rng.NextDouble() < 0.1 ? 0.9f : 0.4f);
            }

            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float u = (float)x / (w - 1);
                    Color c;
                    if (v >= horizon)
                    {
                        float t = (v - horizon) / (1f - horizon);
                        c = t < 0.4f ? Color.Lerp(skyLow, skyMid, t / 0.4f) : Color.Lerp(skyMid, skyTop, (t - 0.4f) / 0.6f);

                        // Sun rays fanning down from the top-left corner.
                        float ang = Mathf.Atan2(v - 1.15f, (u - 0.18f) * aspect);
                        float dist = Mathf.Sqrt((u - 0.18f) * (u - 0.18f) * aspect * aspect + (v - 1.15f) * (v - 1.15f));
                        float ray = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(ang * 22f + Mathf.PerlinNoise(ang * 3f, 1.7f) * 4f), 6f);
                        c += new Color(0.6f, 0.75f, 1f) * ray * Mathf.Exp(-dist * 1.8f) * 0.13f;

                        float star = stars[y * w + x] * Mathf.Clamp01((t - 0.3f) * 2f);
                        c += new Color(0.7f, 0.85f, 1f) * star;

                        // A wispy trail across the upper sky.
                        float trail = Mathf.Exp(-Mathf.Pow((v - (0.80f + (u - 0.55f) * 0.45f)) / 0.025f, 2f))
                                      * Mathf.Clamp01((u - 0.55f) * 5f) * Mathf.Clamp01((0.95f - u) * 5f)
                                      * Fbm(u * 8f, v * 3f);
                        c = Color.Lerp(c, new Color(0.75f, 0.85f, 1f), trail * 0.45f);

                        // The big cumulus in the middle plus a low cloud bank over the horizon.
                        float mask = Blob(u, v, 0.56f, 0.56f, 0.17f, 0.20f) + Blob(u, v, 0.43f, 0.46f, 0.11f, 0.11f) * 0.8f
                                     + Blob(u, v, 0.70f, 0.47f, 0.10f, 0.10f) * 0.8f + Blob(u, v, 0.60f, 0.36f, 0.30f, 0.06f) * 0.9f
                                     + Blob(u, v, 0.15f, 0.38f, 0.18f, 0.05f) * 0.6f;
                        float n = Fbm(u * 6f * aspect / 1.78f, v * 6f);
                        float cloud = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n * 0.9f + mask * 0.75f - 0.72f) * 3f));
                        float lit = Mathf.Clamp01(0.4f + (Fbm(u * 6f, (v + 0.02f) * 6f) - n) * 6f + (v - 0.4f));
                        var cloudColor = Color.Lerp(new Color(0.55f, 0.70f, 0.90f), new Color(0.88f, 0.94f, 1f), lit);
                        c = Color.Lerp(c, cloudColor, cloud * 0.62f);

                        // Far islands on the horizon.
                        float hill = (Mathf.PerlinNoise(u * 9f, 3.3f) * 0.6f + 0.4f) * 0.05f
                                     * (Mathf.Exp(-Mathf.Pow((u - 0.25f) / 0.12f, 2f)) + Mathf.Exp(-Mathf.Pow((u - 0.76f) / 0.10f, 2f)));
                        if (v - horizon < hill) c = Color.Lerp(c, island, 0.6f);

                        // Haze just above the horizon.
                        c = Color.Lerp(c, new Color(0.85f, 0.94f, 1f), Mathf.Exp(-(v - horizon) / 0.05f) * 0.6f);
                    }
                    else
                    {
                        // Sea: gradient, wave glints, beach bottom-left, foam bottom-right.
                        float t = v / horizon; // 1 at horizon, 0 at bottom
                        c = Color.Lerp(seaNear, seaFar, Mathf.Pow(t, 0.8f));
                        float wave = Mathf.Sin(v * h * 0.9f / (0.25f + t) + Mathf.PerlinNoise(u * 12f, v * 30f) * 6f);
                        float glint = Mathf.Clamp01((wave - 0.8f) * 6f) * Mathf.PerlinNoise(u * Mathf.Lerp(3f, 25f, t), v * 40f);
                        c += Color.white * glint * Mathf.Lerp(0.4f, 0.2f, t);
                        c = Color.Lerp(c, new Color(0.85f, 0.95f, 1f), Mathf.Exp(-(horizon - v) / 0.03f) * 0.5f);

                        float shore = 0.20f - u * 0.34f + 0.015f * Mathf.Sin(u * 18f);
                        float beach = Mathf.Clamp01((shore - v) * 60f);
                        float edge = Mathf.Exp(-Mathf.Pow((v - shore - 0.01f) / 0.014f, 2f));
                        float splash = Mathf.Clamp01((Fbm(u * 14f, v * 22f) - 0.5f) * 4f) * Mathf.Clamp01((0.13f - v) * 10f) * Mathf.Clamp01((u - 0.45f) * 3f);
                        c = Color.Lerp(c, sand, beach);
                        c = Color.Lerp(c, Color.white, Mathf.Max(edge * 0.85f, splash * 0.8f));
                    }
                    px[y * w + x] = c;
                }
            }

            // Palm trees: far ones are pale with haze, near ones dark and soft (out of focus).
            var near = new Color(0.04f, 0.20f, 0.27f);
            var mid = new Color(0.10f, 0.34f, 0.42f);
            var far = new Color(0.30f, 0.56f, 0.66f);
            Palm(px, w, h, far, 0.55f, 0, 0.20f, 0.29f, 0.205f, 0.37f, 0.035f, 11);
            Palm(px, w, h, far, 0.55f, 0, 0.72f, 0.29f, 0.705f, 0.39f, 0.04f, 12);
            Palm(px, w, h, far, 0.45f, 0, 0.79f, 0.29f, 0.80f, 0.35f, 0.028f, 13);
            Palm(px, w, h, mid, 0.85f, 1, 0.03f, 0.05f, 0.15f, 0.56f, 0.15f, 21);
            Palm(px, w, h, mid, 0.85f, 1, 0.99f, 0.00f, 0.90f, 0.60f, 0.17f, 22);
            Palm(px, w, h, near, 0.95f, 3, -0.08f, 0.30f, 0.05f, 0.86f, 0.26f, 31);
            Palm(px, w, h, near, 0.95f, 3, 1.12f, 0.55f, 1.01f, 1.00f, 0.22f, 32);

            // Soft vignette.
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (float)x / (w - 1), v = (float)y / (h - 1);
                px[y * w + x] *= 1f - 0.3f * Mathf.Pow(Mathf.Abs(u - 0.5f) * 2f, 3f) - 0.15f * Mathf.Pow(v, 4f);
            }

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        private static float Blob(float u, float v, float cx, float cy, float rx, float ry) =>
            Mathf.Exp(-Mathf.Pow((u - cx) / rx, 2f) - Mathf.Pow((v - cy) / ry, 2f));

        /// <summary>
        /// Draws one palm (curved trunk, drooping feathered fronds) over the image.
        /// Positions are normalized; <paramref name="size"/> is the frond length as a fraction of the width.
        /// </summary>
        private static void Palm(Color[] px, int w, int h, Color color, float opacity, int blur,
                                 float baseU, float baseV, float crownU, float crownV, float size, int seed)
        {
            var rng = new System.Random(seed);
            var cov = new Coverage(w, h);
            var b = new Vector2(baseU * w, baseV * h);
            var top = new Vector2(crownU * w, crownV * h);
            float len = size * w;

            // Trunk: bowed away from the crown's lean, tapering upward.
            var lean = top - b;
            var ctrl = (b + top) * 0.5f + new Vector2(-lean.y, lean.x).normalized * lean.magnitude * 0.12f * (lean.x >= 0 ? -1f : 1f);
            float trunkR = Mathf.Max(1.2f, len * 0.045f);
            cov.Bezier(b, ctrl, top, trunkR, trunkR * 0.65f, 24);

            int fronds = 9;
            for (int i = 0; i < fronds; i++)
            {
                float ang = Mathf.Lerp(15f, 165f, i / (fronds - 1f)) + (float)(rng.NextDouble() - 0.5) * 18f;
                if (rng.NextDouble() < 0.3) ang = -ang * 0.25f + (ang > 90f ? 180f : 0f); // a few hang low
                float l = len * (0.75f + (float)rng.NextDouble() * 0.35f);
                var dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
                float droop = 0.45f + 0.35f * dir.y;
                var end = top + new Vector2(dir.x * l, dir.y * l * 0.35f - l * droop);
                var mid = top + new Vector2(dir.x * l * 0.55f, dir.y * l * 0.55f + l * 0.12f);
                float rachis = Mathf.Max(0.8f, len * 0.012f);
                cov.Bezier(top, mid, end, rachis, rachis * 0.3f, 16);

                // Leaflets on both sides, longest mid-frond, hanging downward.
                int leaves = 18;
                for (int k = 2; k < leaves; k++)
                {
                    float t = k / (float)leaves;
                    var p = Coverage.Eval(top, mid, end, t);
                    var tan = (Coverage.Eval(top, mid, end, Mathf.Min(1f, t + 0.02f)) - p).normalized;
                    var nrm = new Vector2(-tan.y, tan.x);
                    float ll = l * 0.24f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.15f, 1f, t));
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var d = (nrm * side * 0.8f + tan * 0.6f + Vector2.down * 0.9f).normalized;
                        cov.Capsule(p, p + d * ll, rachis * 0.9f, rachis * 0.25f);
                    }
                }
            }
            cov.Blur(blur);

            for (int i = 0; i < px.Length; i++)
            {
                float a = cov.A[i];
                if (a <= 0f) continue;
                float y = (i / w) / (float)h;
                var tone = color * (0.85f + 0.3f * y); // a little lighter toward the sky
                tone.a = 1f;
                px[i] = Color.Lerp(px[i], tone, Mathf.Clamp01(a) * opacity);
            }
        }

        private static float Fbm(float x, float y)
        {
            float sum = 0f, amp = 0.5f;
            for (int i = 0; i < 4; i++)
            {
                sum += Mathf.PerlinNoise(x, y) * amp;
                x *= 2.03f; y *= 2.03f; amp *= 0.5f;
            }
            return sum / 0.9375f;
        }

        /// <summary>An anti-aliased alpha mask drawn with tapered strokes (pixel coordinates, y up).</summary>
        private sealed class Coverage
        {
            public readonly float[] A;
            private readonly int _w, _h;

            public Coverage(int w, int h) { _w = w; _h = h; A = new float[w * h]; }

            public static Vector2 Eval(Vector2 a, Vector2 b, Vector2 c, float t) =>
                (1 - t) * (1 - t) * a + 2 * (1 - t) * t * b + t * t * c;

            public void Bezier(Vector2 a, Vector2 b, Vector2 c, float r0, float r1, int segments)
            {
                var prev = a;
                for (int i = 1; i <= segments; i++)
                {
                    float t = i / (float)segments;
                    var p = Eval(a, b, c, t);
                    Capsule(prev, p, Mathf.Lerp(r0, r1, (i - 1f) / segments), Mathf.Lerp(r0, r1, t));
                    prev = p;
                }
            }

            public void Arc(Vector2 center, float radius, float fromDeg, float toDeg, float r)
            {
                const int segments = 12;
                Vector2 At(float t)
                {
                    float a = Mathf.Lerp(fromDeg, toDeg, t) * Mathf.Deg2Rad;
                    return center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
                }
                for (int i = 0; i < segments; i++) Capsule(At(i / (float)segments), At((i + 1f) / segments), r, r);
            }

            public void Capsule(Vector2 p0, Vector2 p1, float r0, float r1, bool erase = false)
            {
                float rMax = Mathf.Max(r0, r1) + 1f;
                int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(p0.x, p1.x) - rMax));
                int x1 = Mathf.Min(_w - 1, Mathf.CeilToInt(Mathf.Max(p0.x, p1.x) + rMax));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(p0.y, p1.y) - rMax));
                int y1 = Mathf.Min(_h - 1, Mathf.CeilToInt(Mathf.Max(p0.y, p1.y) + rMax));
                var seg = p1 - p0;
                float segLen2 = Mathf.Max(1e-5f, seg.sqrMagnitude);
                for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    float t = Mathf.Clamp01(Vector2.Dot(p - p0, seg) / segLen2);
                    float d = Vector2.Distance(p, p0 + seg * t) - Mathf.Lerp(r0, r1, t);
                    float a = Mathf.Clamp01(0.5f - d);
                    int i = y * _w + x;
                    A[i] = erase ? Mathf.Min(A[i], 1f - a) : Mathf.Max(A[i], a);
                }
            }

            /// <summary>Fills a convex quad given counter-clockwise (4x supersampled).</summary>
            public void FillQuad(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
            {
                var pts = new[] { a, b, c, d };
                float sign = Cross(b - a, c - b) >= 0 ? 1f : -1f;
                int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(Mathf.Min(a.x, b.x), Mathf.Min(c.x, d.x))));
                int x1 = Mathf.Min(_w - 1, Mathf.CeilToInt(Mathf.Max(Mathf.Max(a.x, b.x), Mathf.Max(c.x, d.x))));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(Mathf.Min(a.y, b.y), Mathf.Min(c.y, d.y))));
                int y1 = Mathf.Min(_h - 1, Mathf.CeilToInt(Mathf.Max(Mathf.Max(a.y, b.y), Mathf.Max(c.y, d.y))));
                for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < 4; sy++)
                    for (int sx = 0; sx < 4; sx++)
                    {
                        var p = new Vector2(x + (sx + 0.5f) / 4f, y + (sy + 0.5f) / 4f);
                        bool inside = true;
                        for (int k = 0; k < 4 && inside; k++)
                            inside = Cross(pts[(k + 1) % 4] - pts[k], p - pts[k]) * sign >= 0;
                        if (inside) hits++;
                    }
                    int i = y * _w + x;
                    A[i] = Mathf.Max(A[i], hits / 16f);
                }
            }

            private static float Cross(Vector2 u, Vector2 v) => u.x * v.y - u.y * v.x;

            /// <summary>Box blur, repeated <paramref name="passes"/> times (radius 1).</summary>
            public void Blur(int passes)
            {
                var tmp = new float[A.Length];
                for (int n = 0; n < passes; n++)
                {
                    for (int y = 0; y < _h; y++)
                    for (int x = 0; x < _w; x++)
                        tmp[y * _w + x] = (A[y * _w + Mathf.Max(0, x - 1)] + A[y * _w + x] + A[y * _w + Mathf.Min(_w - 1, x + 1)]) / 3f;
                    for (int y = 0; y < _h; y++)
                    for (int x = 0; x < _w; x++)
                        A[y * _w + x] = (tmp[Mathf.Max(0, y - 1) * _w + x] + tmp[y * _w + x] + tmp[Mathf.Min(_h - 1, y + 1) * _w + x]) / 3f;
                }
            }
        }
    }
}
