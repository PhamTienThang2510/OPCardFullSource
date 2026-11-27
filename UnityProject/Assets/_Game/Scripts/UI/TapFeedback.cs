using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>Plays the original particle prefab above the overlay UI.</summary>
    internal sealed class TapFeedback
    {
        private const int ParticleLayer = 30;
        private const float VisibleLifetime = 1f;
        private const float ReferenceOrthographicSize = 6.5f;
        private static readonly Vector3 Stage = new Vector3(0f, -10000f, 0f);

        private readonly GameObject _prefab;
        private readonly Camera _camera;
        private readonly RawImage _overlay;
        private readonly Material _composite;
        private readonly Material _ring, _star, _square, _flare;
        private readonly ParticleSystem[] _pool = new ParticleSystem[8];
        private readonly float[] _expires = new float[8];
        private RenderTexture _target;
        private int _next;
        private float _visibleUntil;

        public TapFeedback(Transform parent)
        {
            _prefab = Resources.Load<GameObject>("Prefabs/Effect_UI_OnPoint");
            var shader = Resources.Load<Shader>("UI/TapParticle");
            if (_prefab == null || shader == null)
            {
                Debug.LogError("Missing tap particle prefab or shader.");
                return;
            }

            var cameraHost = new GameObject("Tap Particle Camera");
            cameraHost.transform.SetParent(parent.parent, false);
            cameraHost.transform.position = Stage + Vector3.back * 10f;
            _camera = cameraHost.AddComponent<Camera>();
            _camera.enabled = false;
            _camera.orthographic = true;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = Color.clear;
            _camera.cullingMask = 1 << ParticleLayer;
            _camera.farClipPlane = 25f;
            _camera.allowHDR = false;
            _camera.allowMSAA = false;

            _composite = new Material(shader);
            _composite.SetFloat("_SourceBlend", (float)BlendMode.One);
            _overlay = UIFactory.Rect(parent, "TapFeedback", Vector2.zero, Vector2.one).gameObject.AddComponent<RawImage>();
            _overlay.material = _composite;
            _overlay.raycastTarget = false;
            _overlay.enabled = false;

            var gold = new Color(1f, 0.92f, 0.4f);
            _ring = ParticleMaterial(shader, LoginArt.TapRing.texture, Color.white);
            _star = ParticleMaterial(shader, UIAssets.LoadTexture("Sprites/tap_spark"), gold);
            _square = ParticleMaterial(shader, Texture2D.whiteTexture, gold);
            _flare = ParticleMaterial(shader, UIAssets.LoadTexture("Sprites/tap_flare"), gold);
        }

        public void Tick()
        {
            if (_camera == null) return;

            float now = Time.unscaledTime;
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Began) Play(touch.position, now);
                }
            }
            else if (Input.GetMouseButtonDown(0))
            {
                Play(Input.mousePosition, now);
            }

            for (int i = 0; i < _pool.Length; i++)
            {
                var effect = _pool[i];
                if (effect != null && effect.gameObject.activeSelf && now >= _expires[i])
                {
                    effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    effect.gameObject.SetActive(false);
                }
            }

            bool visible = now < _visibleUntil;
            if (visible) FitTarget();
            _camera.enabled = visible;
            _overlay.enabled = visible;
        }

        private void Play(Vector2 screenPoint, float now)
        {
            FitTarget();
            if (_target == null) return;

            int index = _next;
            _next = (_next + 1) % _pool.Length;
            var effect = _pool[index];
            if (effect == null)
                effect = _pool[index] = CreateEffect();

            effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            effect.transform.position = _camera.ViewportToWorldPoint(new Vector3(
                screenPoint.x / Screen.width, screenPoint.y / Screen.height, 10f));
            effect.gameObject.SetActive(true);
            effect.Play(true);
            _expires[index] = now + VisibleLifetime;
            _visibleUntil = _expires[index];
        }

        private ParticleSystem CreateEffect()
        {
            var instance = Object.Instantiate(_prefab, _camera.transform, false);
            var root = instance.GetComponent<ParticleSystem>();
            foreach (var particle in instance.GetComponentsInChildren<ParticleSystem>(true))
            {
                particle.gameObject.layer = ParticleLayer;
                var main = particle.main;
                main.useUnscaledTime = true;
                if (particle == root) continue;

                particle.GetComponent<ParticleSystemRenderer>().sharedMaterial = particle.name switch
                {
                    "lizi" => _ring,
                    "size03" => _square,
                    "size04" => _flare,
                    _ => _star
                };
            }

            return root;
        }

        private void FitTarget()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;

            float aspect = (float)Screen.width / Screen.height;
            float scale = Mathf.Min(1f, 1280f / Screen.width, 720f / Screen.height);
            int width = Mathf.Max(1, Mathf.RoundToInt(Screen.width * scale));
            int height = Mathf.Max(1, Mathf.RoundToInt(Screen.height * scale));
            if (_target != null && _target.width == width && _target.height == height) return;

            _camera.aspect = aspect;
            _camera.orthographicSize = ReferenceOrthographicSize * Mathf.Sqrt((16f / 9f) / aspect);
            ReleaseTarget();
            _target = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32) { name = "Tap Particles" };
            _target.Create();
            _camera.targetTexture = _target;
            _overlay.texture = _target;
        }

        private static Material ParticleMaterial(Shader shader, Texture texture, Color tint)
        {
            var material = new Material(shader);
            material.mainTexture = texture;
            material.SetColor("_Tint", tint);
            return material;
        }

        private void ReleaseTarget()
        {
            if (_target == null) return;
            _camera.targetTexture = null;
            _overlay.texture = null;
            _target.Release();
            Object.Destroy(_target);
            _target = null;
        }

        public void Dispose()
        {
            ReleaseTarget();
            Object.Destroy(_composite);
            Object.Destroy(_ring);
            Object.Destroy(_star);
            Object.Destroy(_square);
            Object.Destroy(_flare);
        }
    }
}
