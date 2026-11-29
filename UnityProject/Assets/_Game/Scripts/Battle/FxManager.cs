using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameProto.Core.Config;

namespace Game.Client.Battle
{
    /// <summary>
    /// Plays authored skill effects and uses pooled impact sparks for missing assets.
    /// </summary>
    public sealed class FxManager
    {
        public const string PrefabName = "FX_Burst";

        private struct FxStyle
        {
            public Color Color;
            public float Size;
            public short Count;
        }

        private static readonly Dictionary<string, FxStyle> Styles = new Dictionary<string, FxStyle>
        {
            ["fx_hit_basic"] = new FxStyle { Color = new Color(1f, 1f, 1f), Size = 0.18f, Count = 18 },
            ["fx_hit_fire"] = new FxStyle { Color = new Color(1f, 0.45f, 0.1f), Size = 0.22f, Count = 24 },
            ["fx_hit_water"] = new FxStyle { Color = new Color(0.3f, 0.75f, 1f), Size = 0.2f, Count = 22 },
            ["fx_shield_up"] = new FxStyle { Color = new Color(1f, 0.85f, 0.2f), Size = 0.3f, Count = 30 },
            ["fx_meteor_burst"] = new FxStyle { Color = new Color(1f, 0.2f, 0.05f), Size = 0.4f, Count = 45 },
            ["fx_heal_wave"] = new FxStyle { Color = new Color(0.3f, 1f, 0.45f), Size = 0.26f, Count = 26 },
            ["fx_buff_tick_dot"] = new FxStyle { Color = new Color(1f, 0.35f, 0f), Size = 0.15f, Count = 10 },
            ["fx_buff_tick_hot"] = new FxStyle { Color = new Color(0.4f, 1f, 0.5f), Size = 0.15f, Count = 10 },
            ["fx_frost_slam"] = new FxStyle { Color = new Color(0.6f, 0.9f, 1f), Size = 0.32f, Count = 34 },
            ["fx_thunder"] = new FxStyle { Color = new Color(0.95f, 0.95f, 0.35f), Size = 0.36f, Count = 40 },
            ["fx_haste"] = new FxStyle { Color = new Color(0.5f, 1f, 0.9f), Size = 0.22f, Count = 20 },
            ["fx_death"] = new FxStyle { Color = new Color(0.5f, 0.5f, 0.5f), Size = 0.3f, Count = 35 },
        };

        private static readonly FxStyle DefaultStyle = new FxStyle { Color = Color.white, Size = 0.2f, Count = 20 };

        private readonly PoolManager _pool;
        private readonly MonoBehaviour _runner;

        public FxManager(PoolManager pool, MonoBehaviour runner)
        {
            _pool = pool;
            _runner = runner;
        }

        public bool PlayPrefab(GameObject prefab, Vector3 position, Quaternion rotation, float lifetime, float speed)
        {
            if (prefab == null) return false;
            speed = Mathf.Max(0.1f, speed);
            bool visible = false;
            var effect = Object.Instantiate(prefab, position, rotation, _runner.transform);
            effect.SetActive(true); // procedural stand-ins are kept as inactive templates
            var minimum = prefab.GetComponent<FxLifetime>();
            if (minimum != null) lifetime = Mathf.Max(lifetime, minimum.Seconds);
            foreach (var camera in effect.GetComponentsInChildren<Camera>(true)) camera.enabled = false;
            foreach (var animator in effect.GetComponentsInChildren<Animator>(true))
            {
                animator.speed *= speed;
                // Authored clips carry AnimationEvents for the original game's scripts (some with no function name,
                // e.g. on the "Ani" child); nothing here receives them, so they would only log warnings.
                animator.fireEvents = false;
            }
            var restored = new Dictionary<Material, Material>();
            foreach (var renderer in effect.GetComponentsInChildren<Renderer>(true))
            {
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                    materials[i] = RestoreMaterial(materials[i], restored);
                renderer.sharedMaterials = materials;
                if (renderer is ParticleSystemRenderer particles)
                    particles.trailMaterial = RestoreMaterial(particles.trailMaterial, restored);
                if (materials.Length == 0 || System.Array.TrueForAll(materials, material => material == null))
                    renderer.enabled = false;
                visible |= renderer.enabled;
            }
            if (restored.Count > 0)
            {
                var owner = effect.AddComponent<BattleSparkMaterial>();
                foreach (var pair in restored)
                    if (pair.Value != null && pair.Value != pair.Key) owner.Own(pair.Value);
            }
            if (!visible)
            {
                Object.Destroy(effect);
                return false;
            }

            foreach (var system in effect.GetComponentsInChildren<ParticleSystem>())
            {
                var main = system.main;
                main.simulationSpeed *= speed;
                system.Play(false);
            }
            Object.Destroy(effect, Mathf.Clamp(lifetime, 0.35f, 8f) / speed);
            return true;
        }

        private static Material RestoreMaterial(Material source, Dictionary<Material, Material> restored)
        {
            if (source == null || source.shader == null || !source.shader.isSupported ||
                source.shader.name == "Hidden/InternalErrorShader") return null;
            if (restored.TryGetValue(source, out var material)) return material;

            string name = source.shader.name;
            bool fireOutline = name == "ASE/FireOutline";
            if (!fireOutline && name != "Hym/Particles/hym_Dissolution_Nois_04") return source;

            string textureProperty = fireOutline ? "_MainTexture" : "_MainTex";
            var texture = source.GetTexture(textureProperty);
            var shader = Resources.Load<Shader>("Battle/BattleAuthoredParticle");
            if (texture == null || shader == null)
            {
                restored.Add(source, null);
                return null;
            }

            material = new Material(source) { shader = shader };
            material.SetTexture("_MainTex", texture);
            material.SetTextureScale("_MainTex", source.GetTextureScale(textureProperty));
            material.SetTextureOffset("_MainTex", source.GetTextureOffset(textureProperty));
            if (fireOutline)
            {
                var tint = source.GetColor("_Color_MainTexture");
                tint.a *= source.GetFloat("_alpha");
                material.SetColor("_TintColor", tint);
                material.SetFloat("_SrcBlend", source.GetFloat("_BlendRGB"));
                material.SetFloat("_DstBlend", source.GetFloat("_BlendAlpha"));
            }
            material.renderQueue = Mathf.Max(3000, source.renderQueue);
            restored.Add(source, material);
            return material;
        }

        public void Play(string fxKey, Vector3 position, HeroConfig hero = null, bool strong = false, bool cast = false)
        {
            string poolKey = PrefabName;
            var style = fxKey != null && Styles.TryGetValue(fxKey, out var configured) ? configured : DefaultStyle;
            if (hero != null && (string.IsNullOrEmpty(fxKey) || fxKey == "fx_hit_basic"))
                style.Color = HeroColor(hero);

            var go = _pool.Get(poolKey, CreateFallback);
            go.transform.position = position;

            var ps = go.GetComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.startColor = style.Color;
            float size = style.Size * (strong ? 1.35f : 1f);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.35f, size);
            main.startSpeed = new ParticleSystem.MinMaxCurve(cast ? 0.4f : 1.2f, cast ? 1.6f : 3.2f);
            main.gravityModifier = cast ? -0.12f : 0.2f;
            var shape = ps.shape;
            shape.radius = cast ? 0.55f : 0.16f;
            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)(style.Count + (strong ? 8 : 0))) });
            ps.Play(true);
            if (!cast)
            {
                var flash = new ParticleSystem.EmitParams
                {
                    position = position,
                    velocity = Vector3.zero,
                    startColor = style.Color,
                    startSize = size * 3.2f,
                    startLifetime = 0.12f
                };
                ps.Emit(flash, 1);
            }

            _runner.StartCoroutine(ReleaseLater(go, main.duration + main.startLifetime.constantMax));
        }

        private static Color HeroColor(HeroConfig hero)
        {
            Color faction;
            switch (hero.Element)
            {
                case "Flame": faction = new Color(1f, 0.38f, 0.16f); break;
                case "Water": faction = new Color(0.25f, 0.72f, 1f); break;
                case "Iron": faction = new Color(0.95f, 0.78f, 0.47f); break;
                case "Wind": faction = new Color(0.42f, 1f, 0.64f); break;
                default: faction = Color.HSVToRGB(Mathf.Repeat(hero.Id * 0.618034f, 1f), 0.58f, 1f); break;
            }
            return Color.Lerp(faction, Color.white, (Mathf.Abs(hero.Id % 7) + 1) * 0.06f);
        }

        private IEnumerator ReleaseLater(GameObject go, float seconds)
        {
            yield return new WaitForSeconds(seconds);
            _pool.Release(PrefabName, go);
        }

        /// <summary>Same particle setup as the editor-built prefab, used if Resources has none.</summary>
        public static GameObject CreateFallback()
        {
            var go = new GameObject(PrefabName);
            var ps = go.AddComponent<ParticleSystem>();
            ConfigureBurst(ps);
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = AttachSparkMaterial(go);
            return go;
        }

        private static Material AttachSparkMaterial(GameObject go)
        {
            var shader = Resources.Load<Shader>("Battle/BattleSpark");
            if (shader == null) return null;
            var material = new Material(shader);
            go.AddComponent<BattleSparkMaterial>().Own(material);
            return material;
        }

        public static void ConfigureBurst(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 0.4f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.24f, 0.52f);
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.85f, 0.25f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;
            main.startSpeed = 3f;
            main.startSize = 0.2f;
            main.gravityModifier = 0.3f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 20) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.3f;
        }
    }
}
