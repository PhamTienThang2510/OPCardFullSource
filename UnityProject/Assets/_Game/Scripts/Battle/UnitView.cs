using Action = System.Action;
using System.Collections;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>
    /// One battle unit: the hero's 3D model from AssetResources/Heros/ (heroes.json modelKey, see
    /// <see cref="HeroModelLoader"/>) or, without one, a Cube (Tank) / Capsule (others) placeholder
    /// coloured by element. Adds a team-coloured base, HP/Rage bars and a name label. Models play
    /// their animator states by name; placeholders use simple tweens.
    /// </summary>
    public sealed class UnitView : MonoBehaviour
    {
        public int Uid { get; private set; }
        public HeroConfig Hero { get; private set; }
        public int Team { get; private set; }
        public bool Dead { get; private set; }
        public long MaxHp { get; private set; }
        public long Hp { get; private set; }
        public int Rage { get; private set; }
        public bool HasModel => _model != null;
        /// <summary>The hero model rig, or null for placeholder bodies (used by the skill preview tool).</summary>
        public HeroModelRig Model => _model;

        /// <summary>Playback speed (x1/x2); model clip lengths and dashes are divided by it.</summary>
        public float AnimSpeed
        {
            get => _animSpeed;
            set
            {
                _animSpeed = Mathf.Max(0.1f, value);
                if (_model != null) _model.Speed = _animSpeed;
            }
        }

        private Transform _body;
        private Renderer _bodyRenderer;
        private Animator _animator;
        private HeroModelRig _model;
        private Transform _hpFill, _rageFill;
        private TextMesh _levelLabel;
        private SpriteRenderer _raceBadge;
        private Vector3 _home;
        private Color _bodyColor;
        private int _maxRage = 100;
        private float _animSpeed = 1f;
        private float _hitHeight = DefaultHitHeight;
        private int _action;

        public const float BarWidth = 1.2f;
        public const float DefaultBarHeight = 2.5f;
        public const float DefaultHitHeight = 1.2f;
        public const float HeadBarOffset = 0.5f;
        public const float ModelDashSeconds = 0.15f;
        public const float ModelHitFlash = 0.6f;
        public const float ModelDeadBrightness = 0.45f;

        public static Color ElementColor(string element)
        {
            switch (element)
            {
                case "Flame": return new Color(0.95f, 0.4f, 0.15f);
                case "Water": return new Color(0.2f, 0.55f, 0.95f);
                case "Iron": return new Color(0.65f, 0.67f, 0.72f);
                default: return new Color(0.8f, 0.8f, 0.8f);
            }
        }

        public static string BodyPrefabFor(HeroConfig hero) => hero != null && hero.Role == "Tank" ? "Unit_Cube" : "Unit_Capsule";

        public void Init(BattleUnitInfo info, HeroConfig hero, int maxRage, Vector3 position, Font font, bool preview = false)
        {
            Uid = info.Uid;
            Team = info.Team;
            MaxHp = info.MaxHp;
            Hp = info.MaxHp;
            Rage = 0;
            Dead = false;
            _maxRage = Mathf.Max(1, maxRage);
            _home = position;
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, Team == 1 ? 90f : -90f, 0f);
            Hero = hero;
            name = $"Unit_{info.Uid}_{hero?.Name ?? info.HeroId.ToString()}";

            if (_body == null) BuildParts(hero, font, preview);
            _levelLabel.text = Mathf.Max(1, info.Level).ToString();
            var badge = Game.Client.UI.UIAssets.RaceSprite(hero?.HeroRace ?? 0, hero?.Element);
            _raceBadge.sprite = badge;
            if (badge != null)
                _raceBadge.transform.localScale = Vector3.one * (0.29f / Mathf.Max(badge.bounds.size.x, badge.bounds.size.y));
            _bodyColor = ElementColor(hero?.Element);
            _body.localScale = Vector3.one;
            _body.localRotation = Quaternion.identity;
            if (_model != null)
            {
                _body.localPosition = Vector3.zero; // model pivot is at the feet
                _model.Speed = _animSpeed;
                _model.UseBattleColorGrade = !preview;
                _model.SetLook(0f, 1f);
                _model.Play(HeroModelRig.Idle, 0f);
            }
            else
            {
                Paint(_bodyRenderer, _bodyColor);
                _body.localPosition = new Vector3(0f, 1f, 0f);
            }
            gameObject.SetActive(true);
            UpdateBars();
        }

        private void BuildParts(HeroConfig hero, Font font, bool preview)
        {
            _model = HeroModelLoader.Instantiate(hero?.ModelKey);
            GameObject body;
            if (_model != null)
            {
                body = _model.Root;
                if (_model.Body != null) _hitHeight = _model.Body.localPosition.y;
            }
            else
            {
                var prefab = BodyPrefabFor(hero);
                body = PoolManager.Instantiate(prefab, () => Game.Client.Core.GameAssets.Primitive(hero != null && hero.Role == "Tank" ? PrimitiveType.Cube : PrimitiveType.Capsule));
                _bodyRenderer = body.GetComponentInChildren<Renderer>();
                _animator = body.GetComponentInChildren<Animator>();
            }
            _body = body.transform;
            _body.SetParent(transform, false);

            var groundRing = new GameObject("Base").AddComponent<SpriteRenderer>();
            groundRing.sprite = Game.Client.UI.LoginArt.Ring;
            groundRing.color = Team == 1 ? new Color(.42f, .84f, .96f, .72f) : new Color(.96f, .40f, .42f, .72f);
            var ring = groundRing.transform;
            ring.SetParent(transform, false);
            ring.localPosition = Vector3.up * .025f;
            ring.localRotation = Quaternion.Euler(90f, 0f, 0f);
            ring.localScale = Vector3.one * 1.17f;

            var bars = new GameObject("Bars").transform;
            bars.SetParent(transform, false);
            float barHeight = _model != null && _model.Head != null ? _model.Head.localPosition.y + HeadBarOffset : DefaultBarHeight;
            bars.localPosition = new Vector3(0f, barHeight, 0f);
            bars.gameObject.AddComponent<Billboard>();
            MakeBar(bars, "HpBg", 0f, new Color(0.07f, 0.06f, 0.09f), 0.105f);
            _hpFill = MakeBar(bars, "HpFill", -0.01f, Team == 1 ? new Color(0.3f, 0.9f, 0.35f) : new Color(0.95f, 0.3f, 0.3f), 0.075f);
            var rageBg = MakeBar(bars, "RageBg", 0f, new Color(0.15f, 0.15f, 0.15f), 0.07f);
            rageBg.localPosition += new Vector3(0f, -0.16f, 0f);
            _rageFill = MakeBar(bars, "RageFill", -0.01f, new Color(1f, 0.8f, 0.2f), 0.05f);
            _rageFill.localPosition += new Vector3(0f, -0.16f, 0f);
            if (preview)
            {
                rageBg.gameObject.SetActive(false);
                _rageFill.gameObject.SetActive(false);
            }

            _raceBadge = new GameObject("Faction badge").AddComponent<SpriteRenderer>();
            _raceBadge.transform.SetParent(bars, false);
            _raceBadge.transform.localPosition = new Vector3(-0.79f, 0f, -0.015f);

            var label = new GameObject("Level");
            label.transform.SetParent(bars, false);
            label.transform.localPosition = new Vector3(-0.96f, 0f, -0.015f);
            _levelLabel = label.AddComponent<TextMesh>();
            _levelLabel.anchor = TextAnchor.MiddleRight;
            _levelLabel.characterSize = 0.048f;
            _levelLabel.fontSize = 48;
            _levelLabel.color = Color.white;
            if (font != null)
            {
                _levelLabel.font = font;
                label.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            }
        }

        private static Transform MakeBar(Transform parent, string name, float z, Color color, float height)
        {
            var q = Game.Client.Core.GameAssets.Primitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            q.transform.localPosition = new Vector3(0f, 0f, z);
            q.transform.localScale = new Vector3(BarWidth, height, 1f);
            Paint(q.GetComponent<Renderer>(), color);
            return q.transform;
        }

        public void SetHp(long hp)
        {
            Hp = System.Math.Max(0, System.Math.Min(hp, MaxHp));
            UpdateBars();
        }

        public void SetRage(int rage)
        {
            Rage = Mathf.Clamp(rage, 0, _maxRage);
            UpdateBars();
        }

        private void UpdateBars()
        {
            if (_hpFill == null) return;
            SetFill(_hpFill, MaxHp > 0 ? (float)Hp / MaxHp : 0f);
            SetFill(_rageFill, (float)Rage / _maxRage);
        }

        private static void SetFill(Transform fill, float ratio)
        {
            ratio = Mathf.Clamp01(ratio);
            var s = fill.localScale;
            fill.localScale = new Vector3(BarWidth * ratio, s.y, s.z);
            var p = fill.localPosition;
            fill.localPosition = new Vector3(-BarWidth * (1f - ratio) / 2f, p.y, p.z);
        }

        private bool Trigger(string key)
        {
            if (_animator == null || _animator.runtimeAnimatorController == null || string.IsNullOrEmpty(key)) return false;
            foreach (var p in _animator.parameters)
                if (p.name == key && p.type == AnimatorControllerParameterType.Trigger) { _animator.SetTrigger(key); return true; }
            return false;
        }

        /// <summary>Step toward <paramref name="target"/> and back (or a pulse in place when null).</summary>
        public IEnumerator PlayCast(string animKey, Vector3? target, float duration, Action onCast, Action onImpact,
            float impactTime = 0f, float maxAnimationSeconds = float.PositiveInfinity)
        {
            if (Dead) { onImpact?.Invoke(); yield break; }
            if (_model != null)
            {
                yield return ModelCast(animKey, target, onCast, onImpact, impactTime, maxAnimationSeconds);
                yield break;
            }
            Trigger(animKey);
            var to = target ?? _home;
            if (!target.HasValue) onCast?.Invoke();
            float half = duration / 2f;
            for (float t = 0f; t < half; t += Time.deltaTime)
            {
                float k = t / half;
                transform.position = Vector3.Lerp(_home, to, k);
                if (!target.HasValue) _body.localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(k * Mathf.PI));
                yield return null;
            }
            transform.position = to;
            if (target.HasValue) onCast?.Invoke();
            onImpact?.Invoke();
            for (float t = 0f; t < half; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(to, _home, t / half);
                yield return null;
            }
            transform.position = _home;
            _body.localScale = Vector3.one;
        }

        /// <summary>
        /// Model cast: approach the attack position, then play the skill's state phases one after another
        /// (each for its clip length), dash back, idle. Times are divided by <see cref="AnimSpeed"/>.
        /// </summary>
        private IEnumerator ModelCast(string animKey, Vector3? target, Action onCast, Action onImpact,
            float impactTime, float maxAnimationSeconds)
        {
            int action = ++_action;
            float dash = ModelDashSeconds / _animSpeed;
            Vector3 to = target ?? _home;
            to.y = _home.y;
            if (target.HasValue)
            {
                for (float t = 0f; t < dash; t += Time.deltaTime)
                {
                    transform.position = Vector3.Lerp(_home, to, t / dash);
                    yield return null;
                }
                transform.position = to;
            }
            var states = _model.Sequence(animKey);
            float elapsed = 0f;
            float total = 0f;
            foreach (var state in states) total += _model.Length(state) / _animSpeed;
            float playTime = Mathf.Min(total, maxAnimationSeconds / _animSpeed);
            float impact = impactTime > 0f ? Mathf.Min(impactTime / _animSpeed, playTime * 0.85f) : playTime * 0.42f;
            onCast?.Invoke();
            for (int i = 0; i < states.Count && elapsed < playTime; i++)
            {
                _model.Play(states[i]);
                float len = Mathf.Min(_model.Length(states[i]) / _animSpeed, playTime - elapsed);
                for (float t = 0f; t < len; t += Time.deltaTime)
                {
                    if (onImpact != null && elapsed + t >= impact)
                    {
                        onImpact();
                        onImpact = null;
                    }
                    yield return null;
                }
                elapsed += len;
            }
            onImpact?.Invoke();
            for (float t = 0f; t < dash && target.HasValue; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(to, _home, t / dash);
                yield return null;
            }
            transform.position = _home;
            if (action == _action && !Dead) _model.Play(HeroModelRig.Idle, playTime < total ? 0f : 0.06f);
        }

        /// <summary>Named action states of one authored cast (<see cref="BattleFxMap.Entry"/>).</summary>
        public sealed class CastPhases
        {
            public string Prep, Move, Attack, Back;
            public float MoveTime, BackTime;
        }

        /// <summary>
        /// Model cast in the original layout: preparation state at home, move state while travelling to
        /// <paramref name="destination"/> (MoveTime), attack state there, back state while returning (BackTime), idle.
        /// <paramref name="onAttack"/> fires as the attack state starts. Times are divided by <see cref="AnimSpeed"/>.
        /// Hits are scheduled by the caller, independently of this motion.
        /// </summary>
        public IEnumerator PerformCast(CastPhases phases, Vector3? destination, Action onAttack)
        {
            if (Dead || _model == null) { onAttack?.Invoke(); yield break; }
            int action = ++_action;
            Vector3 to = destination ?? _home;
            to.y = _home.y;

            if (_model.HasState(phases.Prep))
            {
                _model.Play(phases.Prep);
                float len = _model.Length(phases.Prep);
                for (float t = 0f; t < len / _animSpeed; t += Time.deltaTime) yield return null;
            }
            // The move state also plays for a cast in place: there it is the clip's own mid-air pose (Slave Arrows' hop).
            bool moveState = _model.HasState(phases.Move);
            if (moveState)
            {
                _model.Play(phases.Move);
            }
            if (destination.HasValue || moveState)
            {
                float move = Mathf.Max(0.05f, phases.MoveTime) / _animSpeed;
                for (float t = 0f; t < move && action == _action; t += Time.deltaTime)
                {
                    transform.position = Vector3.Lerp(_home, to, t / move);
                    yield return null;
                }
                transform.position = to;
            }

            onAttack?.Invoke();
            if (_model.HasState(phases.Attack))
            {
                _model.Play(phases.Attack);
                float len = _model.Length(phases.Attack);
                for (float t = 0f; t < len / _animSpeed && action == _action; t += Time.deltaTime) yield return null;
            }
            if (action != _action) yield break;

            if (destination.HasValue)
            {
                if (_model.HasState(phases.Back)) _model.Play(phases.Back);
                float back = Mathf.Max(0.05f, phases.BackTime) / _animSpeed;
                for (float t = 0f; t < back && action == _action; t += Time.deltaTime)
                {
                    transform.position = Vector3.Lerp(to, _home, t / back);
                    yield return null;
                }
            }
            if (action != _action) yield break;
            transform.position = _home;
            if (!Dead) _model.Play(HeroModelRig.Idle, 0.1f);
        }

        /// <summary>Launch speed (world units / s) per point of u_HitVelocityY, and the fall's gravity.</summary>
        public const float KnockUpSpeedPerLift = 0.6f;
        public const float KnockUpGravity = 20f;
        public const string HitFlyUp = "hitfly_1_1", HitFlyTop = "hitfly_1_2", HitFlyLand = "hitfly_1_3", HitFlyRise = "hitfly_1_4";

        /// <summary>
        /// Knocks the unit into the air (u_HitVelocityY <paramref name="lift"/>, 16 for Luffy's finishing punch):
        /// the body flies up and falls back with the model's hitfly states (up, top, land, get up). A second
        /// knock-up while airborne relaunches from the current height.
        /// </summary>
        public void KnockUp(float lift)
        {
            if (Dead || lift <= 0f) return;
            if (_knockUp != null) StopCoroutine(_knockUp);
            _knockUp = StartCoroutine(KnockUpRoutine(lift));
        }

        private Coroutine _knockUp;

        private IEnumerator KnockUpRoutine(float lift)
        {
            int action = ++_action;
            Vector3 rest = _model != null ? Vector3.zero : new Vector3(0f, 1f, 0f);
            float height = _body.localPosition.y - rest.y;
            float velocity = lift * KnockUpSpeedPerLift;
            bool top = false;
            if (_model != null) _model.Play(HitFlyUp, 0.04f);
            while (height > 0f || velocity > 0f)
            {
                float dt = Time.deltaTime * _animSpeed;
                velocity -= KnockUpGravity * dt;
                height = Mathf.Max(0f, height + velocity * dt);
                _body.localPosition = rest + Vector3.up * height;
                if (!top && velocity <= 0f)
                {
                    top = true;
                    if (_model != null && action == _action) _model.Play(HitFlyTop);
                }
                if (_model != null && action == _action) _model.SetLook(ModelHitFlash * Mathf.Clamp01(velocity / (lift * KnockUpSpeedPerLift)), 1f);
                yield return null;
            }
            _body.localPosition = rest;
            _knockUp = null;
            if (_model == null || action != _action || Dead) yield break;
            _model.SetLook(0f, 1f);
            foreach (var state in new[] { HitFlyLand, HitFlyRise })
            {
                if (!_model.HasState(state)) continue;
                _model.Play(state);
                for (float t = 0f; t < _model.Length(state) / _animSpeed; t += Time.deltaTime)
                {
                    if (action != _action || Dead) yield break;
                    yield return null;
                }
            }
            if (action == _action && !Dead) _model.Play(HeroModelRig.Idle);
        }

        public IEnumerator PlayHit(float duration)
        {
            if (Dead) yield break;
            if (_model != null)
            {
                int action = ++_action;
                _model.Play(HeroModelRig.Hit);
                for (float t = 0f; t < duration; t += Time.deltaTime)
                {
                    _model.SetLook(ModelHitFlash * (1f - t / duration), 1f);
                    yield return null;
                }
                _model.SetLook(0f, 1f);
                float rest = _model.Length(HeroModelRig.Hit) / _animSpeed - duration;
                for (float t = 0f; t < rest && action == _action; t += Time.deltaTime) yield return null;
                if (action == _action && !Dead) _model.Play(HeroModelRig.Idle);
                yield break;
            }
            Trigger("hit");
            Paint(_bodyRenderer, Color.white);
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                _body.localPosition = new Vector3(Mathf.Sin(t * 60f) * 0.06f, 1f, 0f);
                yield return null;
            }
            _body.localPosition = new Vector3(0f, 1f, 0f);
            Paint(_bodyRenderer, _bodyColor);
        }

        public IEnumerator PlayDie(float duration)
        {
            Dead = true;
            SetHp(0);
            if (_model != null)
            {
                // Playback continues after `duration`; the clip finishes on its own, then freezes.
                ++_action;
                _model.SetLook(0f, 1f);
                _model.Play(HeroModelRig.Die);
                for (float t = 0f; t < duration; t += Time.deltaTime) yield return null;
                StartCoroutine(FreezeDeadAfter(_model.Length(HeroModelRig.Die) / _animSpeed - duration));
                yield break;
            }
            Trigger("die");
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                _body.localRotation = Quaternion.Euler(0f, 0f, 90f * k);
                _body.localScale = Vector3.one * (1f - 0.6f * k);
                yield return null;
            }
            ShowDead();
        }

        private IEnumerator FreezeDeadAfter(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
            ShowDead();
        }

        /// <summary>Final dead pose without animation (used by Skip).</summary>
        public void ShowDead()
        {
            Dead = true;
            SetHp(0);
            transform.position = _home;
            if (_model != null)
            {
                ++_action;
                _model.FreezeDead();
                _model.SetLook(0f, ModelDeadBrightness);
                return;
            }
            _body.localRotation = Quaternion.Euler(0f, 0f, 90f);
            _body.localScale = Vector3.one * 0.4f;
            Paint(_bodyRenderer, new Color(0.25f, 0.25f, 0.25f));
        }

        public void ResetPose()
        {
            StopAllCoroutines();
            _knockUp = null;
            _model?.StopProps();
            transform.position = _home;
            _body.localScale = Vector3.one;
            if (_model != null)
            {
                ++_action;
                _body.localPosition = Vector3.zero; // back on the ground if a knock-up was cut short
                if (!Dead)
                {
                    _model.SetLook(0f, 1f);
                    _model.Play(HeroModelRig.Idle, 0.1f);
                }
                return;
            }
            _body.localPosition = new Vector3(0f, 1f, 0f);
            if (!Dead) Paint(_bodyRenderer, _bodyColor);
        }

        public Vector3 EffectPoint(string anchor)
        {
            if (!string.IsNullOrEmpty(anchor))
            {
                foreach (var child in GetComponentsInChildren<Transform>(true))
                    if (child.name == anchor) return child.position;
            }
            return anchor == "foot" ? transform.position : HitPoint;
        }

        public Vector3 HitPoint => transform.position + Vector3.up * _hitHeight;

        private static MaterialPropertyBlock _block;

        /// <summary>Per-renderer colour without instantiating materials (also safe in edit mode).</summary>
        public static void Paint(Renderer r, Color c)
        {
            if (r == null) return;
            _block ??= new MaterialPropertyBlock();
            r.GetPropertyBlock(_block);
            _block.SetColor("_Color", c);
            _block.SetColor("_BaseColor", c);
            r.SetPropertyBlock(_block);
        }

        public static void SafeDestroy(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o);
        }
    }

    /// <summary>Keeps a transform facing the active camera.</summary>
    public sealed class Billboard : MonoBehaviour
    {
        private void LateUpdate()
        {
            var cam = Camera.main;
            if (cam != null) transform.rotation = cam.transform.rotation;
        }
    }
}
