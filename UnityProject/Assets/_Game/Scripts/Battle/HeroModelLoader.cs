using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>
    /// Instantiates battle models from Assets/AssetResources/Heros/ through <see cref="HeroModelMap"/>
    /// (tools/gen-hero-model-map.py). The bundled material uses a
    /// stub shader, so every renderer gets the Game/Hero Toon shader with the model's own texture.
    /// </summary>
    public static class HeroModelLoader
    {
        public const string MapPath = "Battle/HeroModelMap";

        private static HeroModelMap _map;
        private static bool _mapLoaded;
        private static readonly Dictionary<Material, Material> Converted = new Dictionary<Material, Material>();

        public static HeroModelMap Map
        {
            get
            {
                if (!_mapLoaded)
                {
                    _map = Resources.Load<HeroModelMap>(MapPath);
                    _mapLoaded = true;
                    if (_map == null) Debug.LogWarning("Missing Resources/" + MapPath + " (run tools/gen-hero-model-map.py); heroes use placeholders");
                }
                return _map;
            }
        }

        /// <summary>A rigged instance for <paramref name="modelKey"/>, or null when the key has no model.</summary>
        public static HeroModelRig Instantiate(string modelKey)
        {
            var map = Map;
            var prefab = map != null ? map.Find(modelKey) : null;
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab);
            go.name = "Model_" + modelKey;
            ApplyToon(go, map.toonShader);
            return new HeroModelRig(go, map.PropsFor(modelKey), map.toonShader);
        }

        internal static void ApplyToon(GameObject go, Shader shader)
        {
            if (shader == null) shader = Shader.Find("Game/Hero Toon");
            if (shader == null) return;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var src = mats[i];
                    if (src == null) continue;
                    if (!Converted.TryGetValue(src, out var toon) || toon == null)
                    {
                        toon = new Material(shader) { name = src.name + " (Toon)" };
                        var tex = src.HasProperty("_MainTexture") ? src.GetTexture("_MainTexture") : null;
                        if (tex == null && src.HasProperty("_MainTex")) tex = src.mainTexture;
                        if (tex != null) toon.mainTexture = tex;
                        Converted[src] = toon;
                    }
                    mats[i] = toon;
                }
                r.sharedMaterials = mats;
                if (r is SkinnedMeshRenderer smr) smr.updateWhenOffscreen = true;
            }
        }
    }

    /// <summary>
    /// One model instance: anchors, renderers and state-name animation. The original controllers
    /// have no parameters or chained transitions, so phases (attack_1_1 → _1_2 → _1_3) are played
    /// one after another by name, each for its clip length.
    /// </summary>
    public sealed class HeroModelRig
    {
        public const string Idle = "idle";
        public const string Hit = "strike_1";
        public const string Die = "die";

        public readonly GameObject Root;
        public readonly Animator Animator;
        public readonly Transform Head;
        public readonly Transform Body;

        private readonly Renderer[] _renderers;
        private readonly Dictionary<string, float> _clipLengths = new Dictionary<string, float>();
        private static MaterialPropertyBlock _block;
        public bool UseBattleColorGrade { private get; set; }

        private readonly Dictionary<string, List<HeroModelMap.Prop>> _props = new Dictionary<string, List<HeroModelMap.Prop>>();
        private readonly Dictionary<AnimationClip, HeroPropPlayer> _propInstances = new Dictionary<AnimationClip, HeroPropPlayer>();
        private readonly Shader _toon;
        private float _speed = 1f;

        public HeroModelRig(GameObject root, List<HeroModelMap.Prop> props = null, Shader toon = null)
        {
            Root = root;
            _toon = toon;
            if (props != null)
                foreach (var prop in props)
                {
                    if (!_props.TryGetValue(prop.state, out var list)) _props[prop.state] = list = new List<HeroModelMap.Prop>();
                    list.Add(prop);
                }
            Animator = root.GetComponentInChildren<Animator>();
            Head = root.transform.Find("head");
            Body = root.transform.Find("body");
            _renderers = root.GetComponentsInChildren<Renderer>(true);
            if (Animator != null)
            {
                Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                Animator.applyRootMotion = false;
                Animator.fireEvents = false; // original clips' AnimationEvents target scripts this project does not have
                if (Animator.runtimeAnimatorController != null)
                    foreach (var clip in Animator.runtimeAnimatorController.animationClips)
                        if (clip != null) _clipLengths[clip.name] = clip.length;
            }
        }

        public bool HasState(string state) =>
            !string.IsNullOrEmpty(state) && Animator != null && Animator.runtimeAnimatorController != null && Animator.HasState(0, Animator.StringToHash(state));

        /// <summary>Names of the controller's clips that are also playable states, sorted (skill preview tool).</summary>
        public List<string> PlayableStates()
        {
            var names = new List<string>();
            foreach (var name in _clipLengths.Keys)
                if (HasState(name)) names.Add(name);
            names.Sort(System.StringComparer.Ordinal);
            return names;
        }

        public float Length(string state) => _clipLengths.TryGetValue(state, out var len) && len > 0f ? len : 0.5f;

        public void Play(string state, float crossFade = 0.06f)
        {
            if (!HasState(state)) return;
            Animator.enabled = true;
            if (crossFade > 0f) Animator.CrossFadeInFixedTime(state, crossFade, 0, 0f);
            else Animator.Play(state, 0, 0f);
            PlayProps(state);
        }

        public float Speed
        {
            set
            {
                _speed = Mathf.Max(0.01f, value);
                if (Animator != null) Animator.speed = _speed;
                foreach (var player in _propInstances.Values)
                    if (player != null) player.Speed = _speed;
            }
        }

        /// <summary>Starts the prop rigs that belong to <paramref name="state"/> (from frame 0, under the Animator's node).</summary>
        private void PlayProps(string state)
        {
            if (!_props.TryGetValue(state, out var props)) return;
            foreach (var prop in props)
            {
                if (!_propInstances.TryGetValue(prop.clip, out var player) || player == null)
                {
                    var go = Object.Instantiate(prop.prefab, Animator.transform, false);
                    go.name = "Prop_" + prop.clip.name;
                    foreach (var animator in go.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
                    HeroModelLoader.ApplyToon(go, _toon);
                    player = go.AddComponent<HeroPropPlayer>();
                    _propInstances[prop.clip] = player;
                }
                player.Speed = _speed;
                player.Play(prop.clip);
            }
        }

        /// <summary>Hides every prop (death, reset).</summary>
        public void StopProps()
        {
            foreach (var player in _propInstances.Values)
                if (player != null) player.Stop();
        }

        /// <summary>
        /// States for a skill animKey: "attack" → attack_1_1.., "skill3" → skill_3_1.. (or skill_3),
        /// falling back to skill_1 then attack_1 when the model lacks the group.
        /// </summary>
        public List<string> Sequence(string animKey)
        {
            foreach (var group in new[] { GroupFor(animKey), "skill_1", "attack_1" })
            {
                if (group == null) continue;
                var states = new List<string>();
                for (int i = 1; HasState(group + "_" + i); i++) states.Add(group + "_" + i);
                if (states.Count == 0 && HasState(group)) states.Add(group);
                if (states.Count > 0) return states;
            }
            return new List<string>();
        }

        public static string GroupFor(string animKey)
        {
            if (string.IsNullOrEmpty(animKey)) return null;
            int split = animKey.Length;
            while (split > 0 && char.IsDigit(animKey[split - 1])) split--;
            if (split == 0) return null;
            string name = animKey.Substring(0, split);
            string number = split < animKey.Length ? animKey.Substring(split) : "1";
            return name + "_" + number;
        }

        /// <summary>Holds the last frame of the death clip (some die clips are set to loop).</summary>
        public void FreezeDead()
        {
            StopProps();
            if (Animator == null) return;
            if (HasState(Die))
            {
                Animator.enabled = true;
                Animator.Play(Die, 0, 0.999f);
                Animator.Update(0f);
            }
            Animator.enabled = false;
        }

        /// <summary>Hit flash (0..1) and darkening (1 = normal colour) through a property block.</summary>
        public void SetLook(float flash, float brightness)
        {
            _block ??= new MaterialPropertyBlock();
            var tint = new Color(brightness, brightness, brightness, 1f);
            foreach (var r in _renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_block);
                _block.SetFloat("_FlashAmount", flash);
                _block.SetColor("_Color", tint);
                _block.SetFloat("_BattleGrade", UseBattleColorGrade ? 1f : 0f);
                r.SetPropertyBlock(_block);
            }
        }
    }
}
