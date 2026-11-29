using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>
    /// Stand-ins for original skill effects that are missing from the asset pack (BattleFxMap.Entry castName / hitName
    /// with no prefab), built from particle systems and generated textures. They are templates kept inactive; the
    /// battle instantiates them like authored prefabs (<see cref="FxManager.PlayPrefab"/>).
    /// Built to match the original game's footage: Buggy's Muggy bomb blast (OP_xczwbaji_skill1_2).
    /// </summary>
    public static class ProceduralBattleFx
    {
        private static readonly Dictionary<string, Func<GameObject>> Builders = new Dictionary<string, Func<GameObject>>
        {
            // Buggy (10270): Buggy's Circus — fuse flash as the bomb leaves his hands, then the blast on the target.
            ["OP_xczwbaji_skill1_1"] = () => FuseFlash("OP_xczwbaji_skill1_1"),
            ["OP_xczwbaji_skill1_2"] = () => BombBlast("OP_xczwbaji_skill1_2", 1f),
            // Buggy Shot (cannon): no footage of the original hit; the same blast, a little bigger.
            ["OP_xczwbaji_skill3_2"] = () => BombBlast("OP_xczwbaji_skill3_2", 1.25f),
        };

        private static readonly Dictionary<string, GameObject> Templates = new Dictionary<string, GameObject>();
        private static Transform _root;

        public static bool Has(string effectName) => !string.IsNullOrEmpty(effectName) && Builders.ContainsKey(effectName);

        /// <summary>The inactive template for <paramref name="effectName"/>, or null when there is no stand-in.</summary>
        public static GameObject Template(string effectName)
        {
            if (!Has(effectName)) return null;
            if (Templates.TryGetValue(effectName, out var template) && template != null) return template;
            if (_root == null)
            {
                var holder = new GameObject("ProceduralBattleFx");
                holder.SetActive(false);
                holder.hideFlags = HideFlags.HideInHierarchy;
                if (Application.isPlaying) UnityEngine.Object.DontDestroyOnLoad(holder);
                _root = holder.transform;
            }
            template = Builders[effectName]();
            template.transform.SetParent(_root, false);
            template.SetActive(false);
            Templates[effectName] = template;
            return template;
        }

        // ------------------------------------------------------------------ effects

        /// <summary>
        /// Muggy bomb blast (footage: original game, Buggy vs Brook): white flash, cream dome turning orange, fireball
        /// with flying rock debris and a shock ring, then a glowing cracked crater with flames, black smoke and embers
        /// burning out over ~1.8 s. Sits on the ground under the hit point.
        /// </summary>
        private static GameObject BombBlast(string name, float scale)
        {
            var root = new GameObject(name);
            root.SetActive(false); // particle systems must not start while they are being set up
            root.AddComponent<GroundSnap>();
            root.AddComponent<FxLifetime>().Seconds = 2.1f;
            root.transform.localScale = Vector3.one * scale;

            // Dark scorch under everything (alpha), then the glowing cracks (additive).
            var scorch = Layer(root, "Scorch", Textures.Soft, false, 0f, 1);
            Main(scorch, 1.9f, 0f, 4.6f);
            Flat(scorch, 0.02f);
            Fade(scorch, new Color(0.06f, 0.02f, 0.01f), (0f, 0f), (0.06f, 0.75f), (0.7f, 0.6f), (1f, 0f));

            var cracks = Layer(root, "Cracks", Textures.Cracks, true, 0.05f, 1);
            Main(cracks, 1.7f, 0f, 4.4f);
            Flat(cracks, 0.04f);
            Gradient(cracks, (0f, new Color(1f, 0.85f, 0.5f)), (0.25f, new Color(1f, 0.42f, 0.1f)), (1f, new Color(0.7f, 0.08f, 0.02f)),
                (0f, 0f), (0.05f, 1f), (0.55f, 0.85f), (1f, 0f));

            var flash = Layer(root, "Flash", Textures.Soft, true, 0f, 1);
            Main(flash, 0.2f, 0f, 5.5f);
            flash.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            Gradient(flash, (0f, Color.white), (1f, new Color(1f, 0.6f, 0.2f)), (0f, 1f), (1f, 0f));
            Grow(flash, 0.6f, 1.25f);

            var dome = Layer(root, "Dome", Textures.Puff, true, 0.02f, 3);
            Main(dome, 0.5f, 0f, 3.6f);
            dome.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            RandomRotation(dome);
            Gradient(dome, (0f, new Color(1f, 0.97f, 0.88f)), (0.35f, new Color(1f, 0.72f, 0.38f)), (1f, new Color(0.85f, 0.25f, 0.06f)),
                (0f, 1f), (0.4f, 0.85f), (1f, 0f));
            Grow(dome, 0.55f, 1.45f);

            var ring = Layer(root, "Shock ring", Textures.Ring, true, 0f, 1);
            Main(ring, 0.38f, 0f, 1f);
            Flat(ring, 0.06f);
            Gradient(ring, (0f, new Color(1f, 0.95f, 0.8f)), (1f, new Color(1f, 0.5f, 0.15f)), (0f, 0.9f), (1f, 0f));
            Grow(ring, 1f, 6.2f);

            var fire = Layer(root, "Fireball", Textures.Puff, true, 0.03f, 30);
            Main(fire, 0.45f, 0.9f, 0.9f, 1.8f, 2.5f, 5.5f);
            Hemisphere(fire, 0.6f);
            fire.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            Gravity(fire, -0.25f);
            Drag(fire, 0.35f);
            RandomRotation(fire);
            Gradient(fire, (0f, new Color(1f, 0.95f, 0.7f)), (0.3f, new Color(1f, 0.55f, 0.12f)), (0.7f, new Color(0.75f, 0.12f, 0.04f)),
                (1f, new Color(0.2f, 0.04f, 0.02f)), (0f, 1f), (0.6f, 0.75f), (1f, 0f));
            Grow(fire, 0.6f, 1.4f);

            var rocks = Layer(root, "Debris", Textures.Rock, false, 0.02f, 14);
            Main(rocks, 0.9f, 1.3f, 0.18f, 0.4f, 6f, 10f);
            Cone(rocks, 40f, 0.5f);
            Gravity(rocks, 2.2f);
            RandomRotation(rocks);
            Spin(rocks, 360f);
            Fade(rocks, new Color(0.28f, 0.19f, 0.13f), (0f, 1f), (0.85f, 1f), (1f, 0f));

            var smoke = Layer(root, "Smoke", Textures.Puff, false, 0.12f, 14);
            Main(smoke, 1.0f, 1.6f, 1.4f, 2.6f, 0.6f, 1.6f);
            Hemisphere(smoke, 1f);
            smoke.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            Gravity(smoke, -0.06f);
            RandomRotation(smoke);
            Spin(smoke, 25f);
            Fade(smoke, new Color(0.16f, 0.12f, 0.11f), (0f, 0f), (0.2f, 0.6f), (1f, 0f));
            Grow(smoke, 0.7f, 1.5f);

            var flames = Layer(root, "Ground flames", Textures.Puff, true, 0.1f, 0);
            Main(flames, 0.4f, 0.75f, 0.5f, 1.1f, 0f, 0f);
            var flameMain = flames.main;
            flameMain.duration = 1.05f;
            var flameEmission = flames.emission;
            flameEmission.rateOverTime = 48f;
            Disc(flames, 1.7f);
            Rise(flames, 1.2f, 2.4f);
            RandomRotation(flames);
            Gradient(flames, (0f, new Color(1f, 0.9f, 0.55f)), (0.35f, new Color(1f, 0.45f, 0.08f)), (1f, new Color(0.6f, 0.06f, 0.02f)),
                (0f, 0f), (0.15f, 1f), (0.7f, 0.7f), (1f, 0f));
            Grow(flames, 1f, 0.45f);

            var embers = Layer(root, "Embers", Textures.Soft, true, 0.15f, 26);
            Main(embers, 0.8f, 1.4f, 0.05f, 0.11f, 0.5f, 1.5f);
            Disc(embers, 1.5f);
            Rise(embers, 1.5f, 3.5f);
            Gradient(embers, (0f, new Color(1f, 0.8f, 0.4f)), (1f, new Color(1f, 0.3f, 0.05f)), (0f, 1f), (0.8f, 1f), (1f, 0f));
            return root;
        }

        /// <summary>Fuse flash at Buggy's hands as the bomb is thrown (original footage): a short burst of sparks.</summary>
        private static GameObject FuseFlash(string name)
        {
            var root = new GameObject(name);
            root.SetActive(false);
            root.AddComponent<FxLifetime>().Seconds = 0.6f;
            var at = new Vector3(0f, 1.05f, 0.7f);

            var flash = Layer(root, "Flash", Textures.Soft, true, 0f, 1);
            Main(flash, 0.16f, 0f, 1.6f);
            flash.transform.localPosition = at;
            Gradient(flash, (0f, Color.white), (1f, new Color(1f, 0.55f, 0.15f)), (0f, 1f), (1f, 0f));
            Grow(flash, 0.6f, 1.3f);

            var sparks = Layer(root, "Sparks", Textures.Soft, true, 0f, 22);
            Main(sparks, 0.18f, 0.35f, 0.06f, 0.14f, 3f, 7f);
            sparks.transform.localPosition = at;
            Hemisphere(sparks, 0.1f);
            Gravity(sparks, 1.2f);
            Gradient(sparks, (0f, new Color(1f, 0.95f, 0.7f)), (1f, new Color(1f, 0.4f, 0.08f)), (0f, 1f), (1f, 0f));
            var renderer = sparks.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.05f;
            renderer.lengthScale = 1.5f;
            return root;
        }

        // ------------------------------------------------------------------ particle helpers

        /// <summary>A child particle system with the battle particle material; <paramref name="burst"/> 0 = rate driven.</summary>
        private static ParticleSystem Layer(GameObject root, string name, Texture2D texture, bool additive, float delay, int burst)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.1f;
            main.startDelay = delay;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startSpeed = 0f;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            if (burst > 0) emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst) });
            var shape = ps.shape;
            shape.enabled = false;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = Materials.For(texture, additive);
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingFudge = additive ? 0f : 2f;
            return ps;
        }

        private static void Main(ParticleSystem ps, float life, float lifeMax, float size, float sizeMax = 0f, float speed = 0f, float speedMax = 0f)
        {
            var main = ps.main;
            main.startLifetime = lifeMax > life ? new ParticleSystem.MinMaxCurve(life, lifeMax) : new ParticleSystem.MinMaxCurve(life);
            main.startSize = sizeMax > size ? new ParticleSystem.MinMaxCurve(size, sizeMax) : new ParticleSystem.MinMaxCurve(size);
            if (speedMax > 0f) main.startSpeed = new ParticleSystem.MinMaxCurve(speed, speedMax);
        }

        /// <summary>Lies flat on the ground (horizontal billboard) at <paramref name="height"/>.</summary>
        private static void Flat(ParticleSystem ps, float height)
        {
            ps.GetComponent<ParticleSystemRenderer>().renderMode = ParticleSystemRenderMode.HorizontalBillboard;
            ps.transform.localPosition = new Vector3(0f, height, 0f);
            var main = ps.main;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        }

        private static void Hemisphere(ParticleSystem ps, float radius)
        {
            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = radius;
            shape.rotation = new Vector3(-90f, 0f, 0f); // dome opens upward
        }

        private static void Cone(ParticleSystem ps, float angle, float radius)
        {
            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = angle;
            shape.radius = radius;
            shape.rotation = new Vector3(-90f, 0f, 0f);
        }

        /// <summary>Spawns on a flat disc around the centre (circle in the ground plane).</summary>
        private static void Disc(ParticleSystem ps, float radius)
        {
            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = radius;
            shape.radiusThickness = 1f;
            shape.rotation = new Vector3(90f, 0f, 0f);
            ps.transform.localPosition = new Vector3(0f, 0.15f, 0f);
        }

        private static void Rise(ParticleSystem ps, float min, float max)
        {
            var velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            velocity.y = new ParticleSystem.MinMaxCurve(min, max);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        }

        private static void Gravity(ParticleSystem ps, float gravity)
        {
            var main = ps.main;
            main.gravityModifier = gravity;
        }

        private static void Drag(ParticleSystem ps, float dampen)
        {
            var limit = ps.limitVelocityOverLifetime;
            limit.enabled = true;
            limit.limit = 0.5f;
            limit.dampen = dampen;
        }

        private static void RandomRotation(ParticleSystem ps)
        {
            var main = ps.main;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        }

        private static void Spin(ParticleSystem ps, float degreesPerSecond)
        {
            var rotation = ps.rotationOverLifetime;
            rotation.enabled = true;
            rotation.z = new ParticleSystem.MinMaxCurve(-degreesPerSecond * Mathf.Deg2Rad, degreesPerSecond * Mathf.Deg2Rad);
        }

        private static void Grow(ParticleSystem ps, float from, float to)
        {
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, from, 1f, to));
        }

        /// <summary>One colour, alpha keys (time, alpha).</summary>
        private static void Fade(ParticleSystem ps, Color color, params (float time, float alpha)[] alpha)
        {
            Gradient(ps, new[] { (0f, color), (1f, color) }, alpha);
        }

        private static void Gradient(ParticleSystem ps, (float, Color) c0, (float, Color) c1, (float, float) a0, (float, float) a1) =>
            Gradient(ps, new[] { c0, c1 }, new[] { a0, a1 });

        private static void Gradient(ParticleSystem ps, (float, Color) c0, (float, Color) c1, (float, Color) c2,
            (float, float) a0, (float, float) a1, (float, float) a2) =>
            Gradient(ps, new[] { c0, c1, c2 }, new[] { a0, a1, a2 });

        private static void Gradient(ParticleSystem ps, (float, Color) c0, (float, Color) c1, (float, Color) c2,
            (float, float) a0, (float, float) a1, (float, float) a2, (float, float) a3) =>
            Gradient(ps, new[] { c0, c1, c2 }, new[] { a0, a1, a2, a3 });

        private static void Gradient(ParticleSystem ps, (float, Color) c0, (float, Color) c1, (float, Color) c2, (float, Color) c3,
            (float, float) a0, (float, float) a1, (float, float) a2) =>
            Gradient(ps, new[] { c0, c1, c2, c3 }, new[] { a0, a1, a2 });

        private static void Gradient(ParticleSystem ps, (float, Color) c0, (float, Color) c1,
            (float, float) a0, (float, float) a1, (float, float) a2) =>
            Gradient(ps, new[] { c0, c1 }, new[] { a0, a1, a2 });

        private static void Gradient(ParticleSystem ps, (float time, Color color)[] colors, (float time, float alpha)[] alphas)
        {
            var gradient = new Gradient();
            var colorKeys = new GradientColorKey[colors.Length];
            for (int i = 0; i < colors.Length; i++) colorKeys[i] = new GradientColorKey(colors[i].color, colors[i].time);
            var alphaKeys = new GradientAlphaKey[alphas.Length];
            for (int i = 0; i < alphas.Length; i++) alphaKeys[i] = new GradientAlphaKey(alphas[i].alpha, alphas[i].time);
            gradient.SetKeys(colorKeys, alphaKeys);
            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = new ParticleSystem.MinMaxGradient(gradient);
            var main = ps.main;
            main.startColor = Color.white;
        }

        // ------------------------------------------------------------------ materials and textures

        private static class Materials
        {
            private static readonly Dictionary<(Texture2D, bool), Material> Cache = new Dictionary<(Texture2D, bool), Material>();

            public static Material For(Texture2D texture, bool additive)
            {
                if (Cache.TryGetValue((texture, additive), out var material) && material != null) return material;
                var shader = Resources.Load<Shader>("Battle/BattleAuthoredParticle");
                material = new Material(shader) { name = "ProceduralFx " + texture.name + (additive ? " add" : " blend") };
                material.SetTexture("_MainTex", texture);
                material.SetColor("_TintColor", Color.white);
                material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", additive ? (float)UnityEngine.Rendering.BlendMode.One : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.renderQueue = additive ? 3100 : 3050;
                Cache[(texture, additive)] = material;
                return material;
            }
        }

        /// <summary>Textures generated once: soft dot, billowy puff, shock ring, rock chunk and radial ground cracks.</summary>
        private static class Textures
        {
            private static Texture2D _soft, _puff, _ring, _rock, _cracks;

            public static Texture2D Soft => _soft != null ? _soft : (_soft = Make("Soft", 64, (x, y) =>
            {
                float r = Mathf.Clamp01(Radius(x, y));
                return new Color(1f, 1f, 1f, (1f - r) * (1f - r));
            }));

            public static Texture2D Puff => _puff != null ? _puff : (_puff = Make("Puff", 128, (x, y) =>
            {
                float r = Radius(x, y);
                float n = Noise(x * 5f, y * 5f) * 0.6f + Noise(x * 11f + 7f, y * 11f + 3f) * 0.4f;
                float a = Mathf.Clamp01((1f - r) * 1.6f - 0.1f) * Mathf.Lerp(0.55f, 1f, n);
                return new Color(1f, 1f, 1f, Mathf.Clamp01(a * a * 1.4f));
            }));

            public static Texture2D Ring => _ring != null ? _ring : (_ring = Make("Ring", 128, (x, y) =>
            {
                float r = Radius(x, y);
                float band = Mathf.Clamp01(1f - Mathf.Abs(r - 0.82f) / 0.14f);
                return new Color(1f, 1f, 1f, band * band);
            }));

            public static Texture2D Rock => _rock != null ? _rock : (_rock = Make("Rock", 32, (x, y) =>
            {
                float angle = Mathf.Atan2(y, x);
                float edge = 0.72f + 0.18f * Mathf.Sin(angle * 3f + 1.3f) + 0.1f * Mathf.Sin(angle * 5f);
                float r = Radius(x, y);
                float shade = 0.7f + 0.3f * Mathf.Clamp01(0.5f - x * 0.5f + y * 0.5f);
                return new Color(shade, shade, shade, Mathf.Clamp01((edge - r) * 12f));
            }));

            public static Texture2D Cracks => _cracks != null ? _cracks : (_cracks = BuildCracks());

            private static Texture2D BuildCracks()
            {
                const int size = 256;
                var alpha = new float[size * size];
                var rng = new System.Random(10270);
                // Jagged cracks running out from the centre, with a few branches.
                for (int i = 0; i < 16; i++)
                {
                    float angle = i / 16f * Mathf.PI * 2f + (float)rng.NextDouble() * 0.35f;
                    Crack(alpha, size, rng, new Vector2(0.5f, 0.5f), angle, 0.36f + (float)rng.NextDouble() * 0.12f, 2.6f, 2);
                }
                var pixels = new Color[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float u = x / (size - 1f) * 2f - 1f, v = y / (size - 1f) * 2f - 1f;
                        float r = Mathf.Sqrt(u * u + v * v);
                        float glow = Mathf.Clamp01(1f - r / 0.55f);
                        float a = Mathf.Clamp01(alpha[y * size + x] * (1f - Mathf.Clamp01((r - 0.75f) / 0.25f)) + glow * glow * 0.55f);
                        pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                    }
                return Finish("Cracks", size, pixels);
            }

            private static void Crack(float[] alpha, int size, System.Random rng, Vector2 from, float angle, float length, float width, int branches)
            {
                const float step = 0.012f;
                var p = from;
                for (float travelled = 0f; travelled < length; travelled += step)
                {
                    angle += ((float)rng.NextDouble() - 0.5f) * 0.6f;
                    p += new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * step;
                    float w = width * (1f - travelled / length * 0.7f);
                    Stamp(alpha, size, p, w);
                    if (branches > 0 && rng.NextDouble() < 0.04)
                    {
                        branches--;
                        float side = rng.NextDouble() < 0.5 ? -1f : 1f;
                        Crack(alpha, size, rng, p, angle + side * (0.5f + (float)rng.NextDouble() * 0.5f), (length - travelled) * 0.55f, w * 0.7f, 0);
                    }
                }
            }

            private static void Stamp(float[] alpha, int size, Vector2 p, float width)
            {
                int cx = Mathf.RoundToInt(p.x * (size - 1)), cy = Mathf.RoundToInt(p.y * (size - 1));
                int r = Mathf.CeilToInt(width) + 1;
                for (int y = cy - r; y <= cy + r; y++)
                    for (int x = cx - r; x <= cx + r; x++)
                    {
                        if (x < 0 || y < 0 || x >= size || y >= size) continue;
                        float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                        float a = Mathf.Clamp01(1f - d / (width + 0.5f));
                        int i = y * size + x;
                        if (a > alpha[i]) alpha[i] = a;
                    }
            }

            /// <summary>x, y in -1..1.</summary>
            private static Texture2D Make(string name, int size, Func<float, float, Color> pixel)
            {
                var pixels = new Color[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                        pixels[y * size + x] = pixel(x / (size - 1f) * 2f - 1f, y / (size - 1f) * 2f - 1f);
                return Finish(name, size, pixels);
            }

            private static Texture2D Finish(string name, int size, Color[] pixels)
            {
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, true)
                {
                    name = "ProceduralFx " + name,
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                };
                texture.SetPixels(pixels);
                texture.Apply(true, true);
                return texture;
            }

            private static float Radius(float x, float y) => Mathf.Sqrt(x * x + y * y);

            private static float Noise(float x, float y) => Mathf.PerlinNoise(x + 13.7f, y + 41.3f);
        }
    }

    /// <summary>Puts a procedural ground effect on the ground (y = 0, where battle units stand) under its spawn point.</summary>
    public sealed class GroundSnap : MonoBehaviour
    {
        private void OnEnable()
        {
            var p = transform.position;
            transform.position = new Vector3(p.x, 0f, p.z);
        }
    }

    /// <summary>How long a procedural effect needs before it may be destroyed (it can outlast the original's lifetime).</summary>
    public sealed class FxLifetime : MonoBehaviour
    {
        public float Seconds = 1f;
    }
}
