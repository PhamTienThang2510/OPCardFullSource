using System;
using Game.Client.Battle;
using UnityEngine;

namespace Game.Client.UI
{
    /// <summary>
    /// Voyage scene after the original idle-voyage screen (OP_GuaJi_Scene): the ship sails to the right, seen side-on,
    /// with its bow foam and wake (shipsEffect01..04, "Game/Voyage Wake") while the sea streams past it to the left.
    /// The ship drifts forward and back on an 8 s loop like the original ship_root animation. A gift chest rides the
    /// current in from the right, tumbling, and crashes into the bow in a splash made from the original foam material.
    /// The cargo on deck (level01..04) follows <see cref="CargoFill"/> (idle rewards waiting to be claimed).
    /// </summary>
    internal sealed class VoyageMotion : MonoBehaviour
    {
        private const float CrossingDuration = 7.6f;
        /// <summary>Water speed toward the left of the screen (world units / s).</summary>
        private const float FlowSpeed = 1.1f;
        /// <summary>How far the stream runs away from the camera (0 = straight across the screen).</summary>
        private const float StreamDepth = 0.35f;
        /// <summary>Seconds before the hit when the crew's face pops up (<see cref="ChestNear"/>).</summary>
        private const float NearSeconds = 0.42f;
        /// <summary>Gold flash on the ship and golden arcs around the bow after a hit.</summary>
        private const float GlowSeconds = 1.1f;
        private static readonly Color Gold = new Color(2.3f, 1.75f, 0.55f, 1f);
        /// <summary>How much the bow turns toward the camera from straight screen-right (0 = pure side view).</summary>
        private const float BowTowardCamera = 0.18f;
        /// <summary>Orange halo ring around the hull after a hit: half-width across the screen, flattened on the water.</summary>
        private const float HaloRadius = 1.15f, HaloFlatten = 0.42f;
        /// <summary>Contact point beside the ship's pivot (upstream, toward screen right), and where the chest enters the stream.</summary>
        private const float BowOffset = 0.55f, ChestStart = 3.6f;
        /// <summary>Splash on impact: a foam ring spreading on the water and a spray column, both fading out.</summary>
        private const float SplashSeconds = 0.9f;
        private const float ChestSpeed = 1.2f, ChestScale = 1.0f, ChestGrowSeconds = 0.4f, ChestHitSeconds = 0.15f;
        /// <summary>Forward/back drift of the ship over the original 8 s loop (OP_guaji_AllNodeMove0: ±0.25 → our scale).</summary>
        private const float DriftAmplitude = 0.38f, DriftPeriod = 8f;

        private static readonly int WaterFlowId = Shader.PropertyToID("_WaterFlow");

        /// <summary>0..1 share of the idle reward cap that has accumulated; drives the cargo level on deck.</summary>
        public Func<float> CargoFill;
        /// <summary>The chest is about to hit the ship (UI shows a crew face bubble above the ship).</summary>
        public event Action ChestNear;
        /// <summary>The chest hit the ship.</summary>
        public event Action ChestHit;

        private Transform _ship, _chest, _box;
        private Transform[] _cargo;
        private Camera _camera;
        private RectTransform _clock, _caption;
        private Vector2 _clockMin, _clockMax, _captionMin, _captionMax;
        private Vector3 _home, _across, _forward, _stream;
        private Quaternion _heading, _boxRest;
        private float _time, _arrival = 2.2f, _impactAge = 2f, _hitAge = -1f, _kick, _cargoCheck;
        private bool _collected, _nearRaised;
        private Renderer[] _shipRenderers;
        private Color[] _shipColors;
        private LineRenderer[] _arcs;
        private Material _arcMaterial, _coinMaterial;
        private ParticleSystem _coins;
        private float _glowAge = -1f;
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private int _cargoLevel = -1;
        private LineRenderer _ring;
        private Material _ringMaterial, _chestMaterial;
        private Transform _foam, _spray;
        private Material _foamMaterial, _sprayMaterial;
        private float _splashAge = -1f;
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
            _across = transform.InverseTransformDirection(_camera.transform.right);
            _across.y = 0f;
            _across.Normalize();

            // Side-on and level like the original: the bow points to the right of the screen, turned only slightly
            // toward the camera so the skull sail still shows.
            var bowWorld = _camera.transform.right - _camera.transform.forward * BowTowardCamera;
            bowWorld.y = 0f;
            _forward = transform.InverseTransformDirection(bowWorld);
            _forward.y = 0f;
            _forward.Normalize();
            _heading = Quaternion.LookRotation(_forward, Vector3.up);

            // The stream runs from screen right (ahead of the bow) to screen left, past the ship.
            var streamWorld = _camera.transform.right + _camera.transform.forward * StreamDepth;
            streamWorld.y = 0f;
            streamWorld.Normalize();
            _stream = transform.InverseTransformDirection(streamWorld);
            _stream.y = 0f;
            _stream.Normalize();
            SetWater(new Vector2(-streamWorld.x, -streamWorld.z) * FlowSpeed);

            var bone = _ship.Find("bone");
            if (bone != null)
                _cargo = new[] { bone.Find("level01"), bone.Find("level02"), bone.Find("level03"), bone.Find("level04") };

            var prefab = Resources.Load<GameObject>("UI/VoyageChest");
            if (prefab == null) return;
            _chest = Instantiate(prefab, transform, false).transform;
            _box = _chest.Find("BOX");
            if (_box != null) _boxRest = _box.localRotation;
            _chestMaterial = RestoreSurface(_box, Shader.Find("Game/Main Hub Scenery"));
            _chest.gameObject.SetActive(false);
            _fx = new FxManager(new PoolManager(transform), this);
            MakeRing();
            var foam = _chest.Find("boxWater");
            var foamSource = foam != null ? foam.GetComponent<MeshRenderer>().sharedMaterial : null;
            _foam = MakeSplashCard("Voyage splash foam", foamSource, out _foamMaterial);
            _spray = MakeSplashCard("Voyage splash spray", foamSource, out _sprayMaterial);
            MakeArcs();
            MakeCoins();
            CollectShipColors();
            MatchSceneryLayer();
        }

        /// <summary>Ship renderers (not the wake) and their base colours, for the gold flash.</summary>
        private void CollectShipColors()
        {
            var list = new System.Collections.Generic.List<Renderer>();
            foreach (var r in _ship.GetComponentsInChildren<Renderer>(true))
                if (r.sharedMaterial != null && r.sharedMaterial.HasProperty(ColorId) && !UnderWake(r.transform))
                    list.Add(r);
            _shipRenderers = list.ToArray();
            _shipColors = new Color[_shipRenderers.Length];
            for (int i = 0; i < _shipRenderers.Length; i++) _shipColors[i] = _shipRenderers[i].sharedMaterial.GetColor(ColorId);
        }

        private bool UnderWake(Transform t)
        {
            for (; t != null && t != _ship; t = t.parent)
                if (t.name == "Ship Wake") return true;
            return false;
        }

        private void MakeArcs()
        {
            var shader = Resources.Load<Shader>("Battle/BattleAuthoredParticle");
            if (shader == null) return;
            // Alpha blended (the shader's default blend) so the orange stays orange over the blue sea.
            _arcMaterial = new Material(shader) { mainTexture = Texture2D.whiteTexture };
            _arcs = new LineRenderer[3];
            for (int i = 0; i < _arcs.Length; i++)
            {
                var go = new GameObject("Voyage gold arc " + i);
                go.transform.SetParent(transform, false);
                var line = go.AddComponent<LineRenderer>();
                line.sharedMaterial = _arcMaterial;
                line.useWorldSpace = false;
                line.alignment = LineAlignment.View;
                line.positionCount = 32;
                line.numCapVertices = 4;
                line.enabled = false;
                _arcs[i] = line;
            }
        }

        private void DrawGlow()
        {
            if (_glowAge < 0f) return;
            _glowAge += Time.deltaTime;
            float t = _glowAge / GlowSeconds;
            bool on = t < 1f;
            float flash = on ? Mathf.Pow(1f - t, 1.6f) : 0f;

            var block = new MaterialPropertyBlock();
            for (int i = 0; i < _shipRenderers.Length; i++)
            {
                var r = _shipRenderers[i];
                if (r == null) continue;
                r.GetPropertyBlock(block);
                if (on) block.SetColor(ColorId, Color.LerpUnclamped(_shipColors[i], Gold, flash));
                else block.Clear();
                r.SetPropertyBlock(block);
            }

            if (_arcs != null)
            {
                // Orange halo swirling around the hull (two long arcs) plus a short arc flaring at the bow.
                var across = transform.InverseTransformDirection(_camera.transform.right);
                across.y = 0f;
                across.Normalize();
                var depth = Vector3.Cross(across, Vector3.up);
                var hull = _ship.localPosition;
                hull.y = 0.16f;
                for (int i = 0; i < _arcs.Length; i++)
                {
                    var line = _arcs[i];
                    line.enabled = on;
                    if (!on) continue;
                    bool bowArc = i == 2;
                    var center = bowArc ? _impactPoint + Vector3.up * 0.12f : hull + Vector3.up * (0.05f * i);
                    float grow = Mathf.Sqrt(t);
                    float radius = bowArc ? Mathf.Lerp(0.25f, 0.8f, grow) : HaloRadius * Mathf.Lerp(0.8f, 1.15f + 0.08f * i, grow);
                    float span = bowArc ? Mathf.PI * 0.9f : Mathf.PI * 1.25f;
                    float phase = _glowAge * (bowArc ? -6f : 4.2f + i) + i * Mathf.PI;
                    line.transform.localPosition = Vector3.zero;
                    line.transform.localRotation = Quaternion.identity;
                    line.startWidth = Mathf.Lerp(0.16f, 0.04f, t) * (bowArc ? 0.7f : 1f);
                    line.endWidth = line.startWidth * 0.15f;
                    var glow = new Color(1f, 0.55f + 0.12f * i, 0.08f, 0.95f * (1f - t * t));
                    line.startColor = glow;
                    line.endColor = new Color(1f, 0.85f, 0.4f, 0f);
                    for (int k = 0; k < line.positionCount; k++)
                    {
                        float angle = phase - (k / (float)(line.positionCount - 1)) * span;
                        line.SetPosition(k, center + across * (Mathf.Cos(angle) * radius) + depth * (Mathf.Sin(angle) * radius * HaloFlatten));
                    }
                }
            }
            if (!on) _glowAge = -1f;
        }

        /// <summary>Gold Beli coins bursting up from the bow on a hit (the original used coin meshes with a gold matcap).</summary>
        private void MakeCoins()
        {
            var sprite = UIAssets.LoadSprite("Home/beli");
            var shader = Resources.Load<Shader>("Battle/BattleAuthoredParticle");
            if (sprite == null || shader == null) return;
            var go = new GameObject("Voyage coins");
            go.transform.SetParent(transform, false);
            _coins = go.AddComponent<ParticleSystem>();
            _coins.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = _coins.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.2f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.3f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.6f, 4.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.12f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 0.9f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 32;
            var emission = _coins.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 14) });
            var shape = _coins.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 38f;
            shape.radius = 0.15f;
            go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f); // cone points up
            var spin = _coins.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-6f, 6f);
            var fade = _coins.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;
            var sheet = _coins.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Sprites;
            sheet.AddSprite(sprite);
            _coinMaterial = new Material(shader) { mainTexture = sprite.texture };
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = _coinMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingFudge = -10f;
        }

        /// <summary>Viewport position (0..1) just above the ship's sails, for UI that pops up over the ship.</summary>
        public Vector2 ShipViewportTop()
        {
            if (_camera == null || _ship == null) return new Vector2(0.3f, 0.5f);
            return _camera.WorldToViewportPoint(_ship.position + Vector3.up * 1.6f);
        }

        /// <summary>Sets the sea's flow (and calmer foam) through a property block, so the shared material is untouched.</summary>
        private void SetWater(Vector2 flow)
        {
            var block = new MaterialPropertyBlock();
            foreach (var renderer in GetComponentsInChildren<Renderer>(true))
            {
                var material = renderer.sharedMaterial;
                if (material == null || !material.HasProperty(WaterFlowId) || !material.HasProperty("_Water") || material.GetFloat("_Water") < 0.5f) continue;
                renderer.GetPropertyBlock(block);
                block.SetVector(WaterFlowId, new Vector4(flow.x, flow.y, 0f, 0f));
                renderer.SetPropertyBlock(block);
            }
        }

        /// <summary>
        /// The scenery camera only renders the voyage layer; the chest prefab, the ripple and spawned FX are created on
        /// Default, so move every child onto the ship's layer (again after each FX spawn).
        /// </summary>
        private void MatchSceneryLayer()
        {
            int layer = _ship.gameObject.layer;
            foreach (var child in GetComponentsInChildren<Transform>(true))
                if (child.gameObject.layer != layer && child.GetComponent<Camera>() == null) child.gameObject.layer = layer;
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

        /// <summary>A hidden quad with its own copy of the chest's foam material (original blob × cell-noise textures).</summary>
        private Transform MakeSplashCard(string name, Material source, out Material material)
        {
            material = null;
            if (source == null) return null;
            var card = GameObject.CreatePrimitive(PrimitiveType.Quad);
            card.name = name;
            Destroy(card.GetComponent<Collider>());
            card.transform.SetParent(transform, false);
            material = new Material(source);
            var renderer = card.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            card.SetActive(false);
            return card.transform;
        }

        private void DrawSplash()
        {
            if (_splashAge < 0f || _foam == null) return;
            _splashAge += Time.deltaTime;
            float t = _splashAge / SplashSeconds;
            bool on = t < 1f;
            _foam.gameObject.SetActive(on);
            _spray.gameObject.SetActive(on);
            if (!on) { _splashAge = -1f; return; }
            float fade = 1f - t * t;

            // Foam spreading flat on the water.
            _foam.localPosition = _impactPoint + Vector3.up * 0.02f;
            _foam.localRotation = Quaternion.Euler(90f, _impactAge * 40f, 0f);
            _foam.localScale = Vector3.one * Mathf.Lerp(0.6f, 2.2f, Mathf.Sqrt(t));
            _foamMaterial.SetFloat("_Alpha", 0.95f * fade);

            // Spray column: shoots up fast, then sinks and thins while it fades; always faces the camera.
            float rise = Mathf.Sin(Mathf.Min(1f, t * 1.6f) * Mathf.PI * 0.5f);
            float height = Mathf.Lerp(0.2f, 1.5f, rise) * (1f - 0.35f * t);
            var toCamera = transform.InverseTransformDirection(_camera.transform.forward);
            toCamera.y = 0f;
            _spray.localRotation = Quaternion.LookRotation(toCamera.normalized);
            _spray.localScale = new Vector3(Mathf.Lerp(0.5f, 1.1f, t), height, 1f);
            _spray.localPosition = _impactPoint + Vector3.up * (height * 0.5f - 0.05f);
            _sprayMaterial.SetFloat("_Alpha", fade);
        }

        /// <summary>Shows deck cargo level 1..4 (level01 = plain deck … level04 = piled with treasure).</summary>
        public void SetCargo(int level)
        {
            if (_cargo == null || level == _cargoLevel) return;
            _cargoLevel = level;
            for (int i = 0; i < _cargo.Length; i++)
                if (_cargo[i] != null) _cargo[i].gameObject.SetActive(i == level - 1);
        }

        private void Update()
        {
            _time += Time.deltaTime;
            _kick = Mathf.Max(0f, _kick - Time.deltaTime * 2.5f);
            _cargoCheck -= Time.deltaTime;
            if (CargoFill != null && _cargoCheck <= 0f)
            {
                _cargoCheck = 1f;
                SetCargo(1 + Mathf.Clamp(Mathf.FloorToInt(CargoFill() * 4f), 0, 3));
            }

            // Ship: drifts forward and back on the original 8 s loop, bobs, and rocks back when the chest hits.
            float drift = Mathf.Sin(_time * 2f * Mathf.PI / DriftPeriod) * DriftAmplitude - _kick * 0.12f;
            _ship.localPosition = _home + _across * drift + Vector3.up * (Mathf.Sin(_time * 2.4f) * 0.025f);
            _ship.localRotation = _heading * Quaternion.Euler(Mathf.Sin(_time * 2.4f + 0.6f) * 0.5f - _kick * 5f,
                0f, Mathf.Sin(_time * 1.9f) * 0.6f + _kick * 2f);
            Vector2 shift = _camera.WorldToViewportPoint(_ship.position) -
                _camera.WorldToViewportPoint(transform.TransformPoint(_home));
            Follow(_clock, _clockMin, _clockMax, shift);
            Follow(_caption, _captionMin, _captionMax, shift);
            if (_chest == null) return;

            // Chest: surfaces ahead of the bow, rides the current in tumbling, hits the bow, shrinks away in the splash.
            float age = _time - _arrival;
            var bow = _ship.localPosition + _forward * BowOffset;
            bow.y = 0.10f;
            if (!_collected && age >= 0f)
            {
                float distance = Mathf.Max(0f, ChestStart - age * ChestSpeed);
                if (!_nearRaised && distance > 0f && distance <= NearSeconds * ChestSpeed)
                {
                    _nearRaised = true;
                    ChestNear?.Invoke();
                }
                // Begin on the current's fixed line, then converge on the moving bow.
                var restingBow = _home + _forward * BowOffset;
                float approach = 1f - distance / ChestStart;
                var point = Vector3.Lerp(restingBow, bow, Mathf.SmoothStep(0f, 1f, approach)) + _stream * distance;
                point.y = bow.y + Mathf.Sin(_time * 4.2f) * 0.03f * (1f - approach);
                _chest.localPosition = point;
                _chest.localRotation = Quaternion.LookRotation(-_stream) * Quaternion.Euler(0f, 0f, Mathf.Sin(_time * 3.1f) * 6f);
                _chest.localScale = Vector3.one * ChestScale * Mathf.SmoothStep(0f, 1f, age / ChestGrowSeconds);
                if (_box != null) _box.localRotation = Quaternion.Euler(0f, age * 150f, Mathf.Sin(_time * 5f) * 10f) * _boxRest;
                _chest.gameObject.SetActive(true);
                if (distance <= 0f) Hit(point);
            }
            if (_hitAge >= 0f)
            {
                _hitAge += Time.deltaTime;
                float shrink = 1f - _hitAge / ChestHitSeconds;
                if (shrink <= 0f)
                {
                    _chest.gameObject.SetActive(false);
                    _hitAge = -1f;
                }
                else _chest.localScale = Vector3.one * ChestScale * shrink;
            }
            if (age >= CrossingDuration)
            {
                _arrival += CrossingDuration;
                _collected = false;
                _nearRaised = false;
            }
            DrawRipple();
            DrawSplash();
            DrawGlow();
        }

        private void Hit(Vector3 point)
        {
            _collected = true;
            _kick = 1f;
            _hitAge = 0f;
            _impactPoint = new Vector3(point.x, 0.10f, point.z);
            _impactAge = 0f;
            _splashAge = _foam != null ? 0f : -1f;
            _glowAge = 0f;
            if (_coins != null)
            {
                _coins.transform.localPosition = _impactPoint + Vector3.up * 0.2f;
                _coins.Play(true);
            }
            ChestHit?.Invoke();
            if (_foam == null) _fx.Play("fx_shield_up", transform.TransformPoint(_impactPoint) + Vector3.up * 0.2f, strong: true);
            MatchSceneryLayer();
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
            _ring.startColor = _ring.endColor = new Color(1f, 1f, 1f, 0.8f * (1f - progress));
            float radius = Mathf.Lerp(0.22f, 0.98f, progress);
            for (int i = 0; i < _ring.positionCount; i++)
            {
                float angle = i * (2f * Mathf.PI / _ring.positionCount);
                _ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
        }

        private static void Follow(RectTransform rect, Vector2 min, Vector2 max, Vector2 shift)
        {
            rect.anchorMin = min + shift;
            rect.anchorMax = max + shift;
        }

        private void OnDestroy()
        {
            if (_ringMaterial != null) Destroy(_ringMaterial);
            if (_chestMaterial != null) Destroy(_chestMaterial);
            if (_arcMaterial != null) Destroy(_arcMaterial);
            if (_coinMaterial != null) Destroy(_coinMaterial);
            if (_foamMaterial != null) Destroy(_foamMaterial);
            if (_sprayMaterial != null) Destroy(_sprayMaterial);
        }
    }
}
