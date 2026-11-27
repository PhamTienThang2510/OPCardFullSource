using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>
    /// Plays a placeholder particle burst per <c>fxKey</c> (skills.json). All keys share the
    /// FX_Burst prefab (a simple ParticleSystem made by the editor setup) and differ by colour/size.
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

        public void Play(string fxKey, Vector3 position)
        {
            var style = fxKey != null && Styles.TryGetValue(fxKey, out var s) ? s : DefaultStyle;
            var go = _pool.Get(PrefabName, () => PoolManager.Instantiate(PrefabName, CreateFallback));
            go.transform.position = position;

            var ps = go.GetComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = style.Color;
            main.startSize = style.Size;
            var emission = ps.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, style.Count) });
            ps.Clear(true);
            ps.Play(true);

            if (_runner != null && _runner.isActiveAndEnabled) _runner.StartCoroutine(ReleaseLater(go, main.duration + main.startLifetime.constantMax));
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
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            var shader = Shader.Find("Sprites/Default");
            if (shader != null) renderer.sharedMaterial = new Material(shader);
            return go;
        }

        public static void ConfigureBurst(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 0.4f;
            main.startLifetime = 0.5f;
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
