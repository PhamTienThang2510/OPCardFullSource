using System.Collections;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>
    /// Placeholder unit: a Cube (Tank) or Capsule (others) coloured by element, a team-coloured
    /// base, HP/Rage bars and a name label. Plays Animator triggers (idle, attack, skill1..3, hit,
    /// die) when the body has a controller, otherwise simple tweens.
    /// </summary>
    public sealed class UnitView : MonoBehaviour
    {
        public int Uid { get; private set; }
        public int Team { get; private set; }
        public bool Dead { get; private set; }
        public long MaxHp { get; private set; }
        public long Hp { get; private set; }
        public int Rage { get; private set; }

        private Transform _body;
        private Renderer _bodyRenderer;
        private Animator _animator;
        private Transform _hpFill, _rageFill;
        private Vector3 _home;
        private Color _bodyColor;
        private int _maxRage = 100;

        public const float BarWidth = 1.2f;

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

        public void Init(BattleUnitInfo info, HeroConfig hero, int maxRage, Vector3 position, Font font)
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
            name = $"Unit_{info.Uid}_{hero?.Name ?? info.HeroId.ToString()}";

            if (_body == null) BuildParts(hero, font);
            _bodyColor = ElementColor(hero?.Element);
            Paint(_bodyRenderer, _bodyColor);
            _body.localScale = Vector3.one;
            _body.localPosition = new Vector3(0f, 1f, 0f);
            _body.localRotation = Quaternion.identity;
            gameObject.SetActive(true);
            UpdateBars();
        }

        private void BuildParts(HeroConfig hero, Font font)
        {
            var prefab = BodyPrefabFor(hero);
            var body = PoolManager.Instantiate(prefab, () => GameObject.CreatePrimitive(hero != null && hero.Role == "Tank" ? PrimitiveType.Cube : PrimitiveType.Capsule));
            foreach (var c in body.GetComponentsInChildren<Collider>()) SafeDestroy(c);
            _body = body.transform;
            _body.SetParent(transform, false);
            _bodyRenderer = body.GetComponentInChildren<Renderer>();
            _animator = body.GetComponentInChildren<Animator>();

            var baseDisc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            SafeDestroy(baseDisc.GetComponent<Collider>());
            baseDisc.name = "Base";
            baseDisc.transform.SetParent(transform, false);
            baseDisc.transform.localScale = new Vector3(1.3f, 0.03f, 1.3f);
            Paint(baseDisc.GetComponent<Renderer>(), Team == 1 ? new Color(0.2f, 0.8f, 0.3f) : new Color(0.85f, 0.2f, 0.2f));

            var bars = new GameObject("Bars").transform;
            bars.SetParent(transform, false);
            bars.localPosition = new Vector3(0f, 2.5f, 0f);
            bars.gameObject.AddComponent<Billboard>();
            MakeBar(bars, "HpBg", 0f, new Color(0.15f, 0.15f, 0.15f), 0.16f);
            _hpFill = MakeBar(bars, "HpFill", -0.01f, Team == 1 ? new Color(0.3f, 0.9f, 0.35f) : new Color(0.95f, 0.3f, 0.3f), 0.12f);
            var rageBg = MakeBar(bars, "RageBg", 0f, new Color(0.15f, 0.15f, 0.15f), 0.07f);
            rageBg.localPosition += new Vector3(0f, -0.16f, 0f);
            _rageFill = MakeBar(bars, "RageFill", -0.01f, new Color(1f, 0.8f, 0.2f), 0.05f);
            _rageFill.localPosition += new Vector3(0f, -0.16f, 0f);

            var label = new GameObject("Label");
            label.transform.SetParent(bars, false);
            label.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            var tm = label.AddComponent<TextMesh>();
            tm.text = hero?.Name ?? "?";
            tm.anchor = TextAnchor.MiddleCenter;
            tm.characterSize = 0.08f;
            tm.fontSize = 48;
            tm.color = Color.white;
            if (font != null)
            {
                tm.font = font;
                label.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            }
        }

        private static Transform MakeBar(Transform parent, string name, float z, Color color, float height)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            SafeDestroy(q.GetComponent<Collider>());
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
        public IEnumerator PlayCast(string animKey, Vector3? target, float duration)
        {
            if (Dead) yield break;
            Trigger(animKey);
            var to = target.HasValue ? Vector3.Lerp(_home, target.Value, 0.45f) : _home;
            float half = duration / 2f;
            for (float t = 0f; t < half; t += Time.deltaTime)
            {
                float k = t / half;
                transform.position = Vector3.Lerp(_home, to, k);
                if (!target.HasValue) _body.localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(k * Mathf.PI));
                yield return null;
            }
            for (float t = 0f; t < half; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(to, _home, t / half);
                yield return null;
            }
            transform.position = _home;
            _body.localScale = Vector3.one;
        }

        public IEnumerator PlayHit(float duration)
        {
            if (Dead) yield break;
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

        /// <summary>Final dead pose without animation (used by Skip).</summary>
        public void ShowDead()
        {
            Dead = true;
            SetHp(0);
            transform.position = _home;
            _body.localRotation = Quaternion.Euler(0f, 0f, 90f);
            _body.localScale = Vector3.one * 0.4f;
            Paint(_bodyRenderer, new Color(0.25f, 0.25f, 0.25f));
        }

        public void ResetPose()
        {
            StopAllCoroutines();
            transform.position = _home;
            _body.localScale = Vector3.one;
            _body.localPosition = new Vector3(0f, 1f, 0f);
            if (!Dead) Paint(_bodyRenderer, _bodyColor);
        }

        public Vector3 HitPoint => _home + Vector3.up * 1.2f;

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
