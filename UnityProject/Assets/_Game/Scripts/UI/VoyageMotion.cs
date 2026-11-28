using Game.Client.Battle;
using UnityEngine;

namespace Game.Client.UI
{
    internal sealed class VoyageMotion : MonoBehaviour
    {
        private const float CrossingDuration = 7.6f;
        private const float ImpactDistance = 0.55f;
        private Transform _ship, _chest;
        private Camera _camera;
        private RectTransform _clock, _caption;
        private Vector2 _clockMin, _clockMax, _captionMin, _captionMax;
        private Vector3 _home, _across;
        private Quaternion _heading;
        private float _time, _arrival = 2.2f, _impactAge = 2f;
        private bool _collected;
        private LineRenderer _ring;
        private Material _ringMaterial, _chestMaterial, _wakeMaterial;
        private FxManager _fx;
        private Vector3 _impactPoint;

        public void Bind(RectTransform clock, RectTransform caption)
        {
            _ship = transform.Find("Thousand Sunny");
            _camera = GetComponentInChildren<Camera>();
            if (_ship == null || _camera == null) { enabled = false; return; }

            _clock = clock;
            _caption = caption;
            _clockMin = clock.anchorMin;
            _clockMax = clock.anchorMax;
            _captionMin = caption.anchorMin;
            _captionMax = caption.anchorMax;
            _home = _ship.localPosition;
            _heading = _ship.localRotation;
            _across = transform.InverseTransformDirection(_camera.transform.right);
            _across.y = 0f;
            _across.Normalize();

            var prefab = Resources.Load<GameObject>("UI/VoyageChest");
            if (prefab == null) return;
            _chest = Instantiate(prefab, transform, false).transform;
            _chest.localRotation = Quaternion.Euler(0f, -55f, 0f);
            _chest.localScale = Vector3.one * 1.3f;
            var scenery = Shader.Find("Game/Main Hub Scenery");
            _chestMaterial = RestoreSurface(_chest.Find("BOX"), scenery);
            _wakeMaterial = RestoreSurface(_chest.Find("boxWater"), scenery);
            _chest.gameObject.SetActive(false);
            _fx = new FxManager(new PoolManager(transform), this);
            MakeRing();
        }

        private static Material RestoreSurface(Transform part, Shader shader)
        {
            var renderer = part != null ? part.GetComponent<MeshRenderer>() : null;
            var source = renderer != null ? renderer.sharedMaterial : null;
            if (source == null || shader == null) return null;
            var material = new Material(shader);
            material.mainTexture = source.GetTexture("_MainTex");
            material.SetFloat("_Cull", 0f);
            material.SetFloat("_Cutoff", 0.15f);
            renderer.sharedMaterial = material;
            return material;
        }

        private void MakeRing()
        {
            var shader = Resources.Load<Shader>("Battle/BattleAuthoredParticle");
            if (shader == null) return;
            _ringMaterial = new Material(shader);
            _ringMaterial.mainTexture = Texture2D.whiteTexture;
            _ringMaterial.SetFloat("_DstBlend", 1f);
            var ring = new GameObject("Voyage pickup ripple");
            ring.transform.SetParent(transform, false);
            _ring = ring.AddComponent<LineRenderer>();
            _ring.sharedMaterial = _ringMaterial;
            _ring.loop = true;
            _ring.useWorldSpace = false;
            _ring.alignment = LineAlignment.TransformZ;
            ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            _ring.positionCount = 48;
            _ring.enabled = false;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            float sway = _time * 0.76f;
            _ship.localPosition = _home + _across * (Mathf.Sin(sway) * 0.37f)
                + Vector3.up * (Mathf.Sin(_time * 2.8f) * 0.05f);
            _ship.localRotation = _heading * Quaternion.Euler(Mathf.Sin(_time * 2.8f) * 3f,
                Mathf.Cos(sway) * 7f, Mathf.Sin(_time * 2.3f) * 5f);
            float shift = _camera.WorldToViewportPoint(_ship.position).x -
                _camera.WorldToViewportPoint(transform.TransformPoint(_home)).x;
            Follow(_clock, _clockMin, _clockMax, shift);
            Follow(_caption, _captionMin, _captionMax, shift);
            if (_chest == null) return;

            // The chest drifts against the ship from starboard and disappears when its bow reaches it.
            float distance = 3f - (_time - _arrival) * 1.35f;
            if (!_collected && distance < 3f)
            {
                var along = Vector3.Dot(_ship.localPosition - _home, _across);
                _chest.localPosition = _home + _across * distance;
                _chest.localPosition += Vector3.up * (0.10f - _home.y + Mathf.Sin(_time * 4f) * 0.045f);
                _chest.gameObject.SetActive(true);
                if (distance - along <= ImpactDistance)
                {
                    _collected = true;
                    _chest.gameObject.SetActive(false);
                    _impactPoint = _chest.localPosition;
                    _impactAge = 0f;
                    _fx.Play("fx_shield_up", transform.TransformPoint(_impactPoint + Vector3.up * 0.20f), strong: true);
                }
            }
            if (_time - _arrival >= CrossingDuration)
            {
                _arrival += CrossingDuration;
                _collected = false;
            }
            DrawRipple();
        }

        private void DrawRipple()
        {
            _impactAge += Time.deltaTime;
            if (_ring == null) return;
            _ring.enabled = _impactAge < 0.75f;
            if (!_ring.enabled) return;
            float progress = _impactAge / 0.75f;
            _ring.transform.localPosition = _impactPoint + Vector3.up * 0.035f;
            _ring.startWidth = _ring.endWidth = Mathf.Lerp(0.05f, 0.01f, progress);
            _ring.startColor = _ring.endColor = new Color(1f, 0.66f, 0.16f, 1f - progress);
            float radius = Mathf.Lerp(0.22f, 0.98f, progress);
            for (int i = 0; i < _ring.positionCount; i++)
            {
                float angle = i * (2f * Mathf.PI / _ring.positionCount);
                _ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
        }

        private static void Follow(RectTransform rect, Vector2 min, Vector2 max, float shift)
        {
            var offset = Vector2.right * shift;
            rect.anchorMin = min + offset;
            rect.anchorMax = max + offset;
        }

        private void OnDestroy()
        {
            if (_ringMaterial != null) Destroy(_ringMaterial);
            if (_chestMaterial != null) Destroy(_chestMaterial);
            if (_wakeMaterial != null) Destroy(_wakeMaterial);
        }
    }
}
