using System.Collections.Generic;
using Game.Client.Battle;
using GameProto.Core.Config;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// The right-hand side of the hero list: the selected hero's 3D model on the beach, preceded by a
    /// short intro (dark stage, three close shots, entrance, colour flash) that a tap skips.
    /// The model is filmed by its own camera into a render texture, between the backdrop and the UI.
    /// </summary>
    internal sealed class HeroShowcaseStage : MonoBehaviour
    {
        private const int StageLayer = 29;
        private const float Fov = 20f;
        // The battle idle stands side-on; this yaw turns it to face the stage camera.
        private const float ModelYaw = 115f;
        private static readonly Vector3 StageOrigin = new Vector3(0f, -600f, 0f);

        // Intro timeline, in seconds.
        private const float ShotLow = .25f, ShotFace = 1.45f, ShotChest = 2.55f, ShotEnter = 3.55f, FlashAt = 4.75f, IntroEnd = 5.45f;

        private enum Style { Plain, Hearts, Concert, Shadow }

        private sealed class Palette
        {
            public Style Style;
            public Color Dark, Glow, Spark, Flash;
        }

        private sealed class Mote
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Start;
            public float Phase, Speed, Size;
        }

        private GameObject _world;
        private Camera _camera;
        private RenderTexture _texture;
        private Material _material;
        private RawImage _view, _flat;
        private CanvasGroup _dark, _front;
        private Image _backdrop, _glow, _flash, _black, _heart, _pool;
        private readonly List<Image> _beams = new List<Image>();
        private readonly List<Image> _rings = new List<Image>();
        private readonly List<Image> _bolts = new List<Image>();
        private readonly List<Mote> _motes = new List<Mote>();
        private Button _skip;
        private HeroModelRig _rig;
        private Transform _headBone;
        private Palette _palette;
        private float _height = 2f, _width = 1f, _time;
        private Vector3 _center;
        private bool _intro, _measure;
        private int _measureFrames;

        internal bool IntroPlaying => _intro;
        internal bool HasModel => _rig != null;

        internal static HeroShowcaseStage Create(RectTransform root)
        {
            var holder = UIFactory.Rect(root, "HeroStage", Vector2.zero, Vector2.one);
            var stage = holder.gameObject.AddComponent<HeroShowcaseStage>();
            stage.Setup(holder);
            return stage;
        }

        private void Setup(RectTransform holder)
        {
            var beach = UIFactory.Rect(holder, "Beach", Vector2.zero, Vector2.one).gameObject.AddComponent<RawImage>();
            beach.texture = Resources.Load<Texture2D>("UI/HeroList/beach");
            beach.color = beach.texture != null ? Color.white : new Color(.27f, .55f, .80f);
            beach.raycastTarget = false;

            var dark = UIFactory.Rect(holder, "IntroBackdrop", Vector2.zero, Vector2.one);
            _dark = dark.gameObject.AddComponent<CanvasGroup>();
            _backdrop = Fill(dark, "Dark", null);
            _glow = Fx(dark, "Glow", HeroListShapes.Glow, new Vector2(150f, 20f), new Vector2(1300f, 900f));
            for (int i = 0; i < 6; i++)
                _beams.Add(Fx(dark, "Beam", HeroListShapes.Beam, new Vector2(-180f + i * 135f, 90f), new Vector2(90f, 820f)));
            for (int i = 0; i < 3; i++)
                _rings.Add(Fx(dark, "Ring", HeroListShapes.Ring, new Vector2(170f, 20f), new Vector2(620f, 620f)));
            _pool = Fx(dark, "ShadowPool", HeroListShapes.Glow, new Vector2(170f, -285f), new Vector2(760f, 190f));

            var view = UIFactory.Rect(holder, "Model", Vector2.zero, Vector2.one);
            _view = view.gameObject.AddComponent<RawImage>();
            _view.raycastTarget = false;
            var shader = Resources.Load<Shader>("UI/HeroList/HeroStage");
            if (shader != null) _view.material = _material = new Material(shader);

            // 2D art for heroes that have no 3D model.
            var flat = UIFactory.Rect(holder, "FlatArt", new Vector2(.38f, .02f), new Vector2(.90f, .96f));
            _flat = flat.gameObject.AddComponent<RawImage>();
            _flat.raycastTarget = false;
            var fit = flat.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = 1f;

            var front = UIFactory.Rect(holder, "IntroFront", Vector2.zero, Vector2.one);
            _front = front.gameObject.AddComponent<CanvasGroup>();
            _front.blocksRaycasts = false;
            for (int i = 0; i < 14; i++)
                _bolts.Add(Fx(front, "Bolt", HeroListShapes.Glow, Vector2.zero, new Vector2(120f, 8f)));
            var random = new System.Random(7);
            for (int i = 0; i < 34; i++)
            {
                var start = new Vector2(-260f + (float)random.NextDouble() * 880f, -340f + (float)random.NextDouble() * 680f);
                float size = 8f + (float)random.NextDouble() * (i % 7 == 0 ? 90f : 30f);
                var image = Fx(front, "Spark", HeroListShapes.Sparkle, start, new Vector2(size, size));
                _motes.Add(new Mote
                {
                    Rect = image.rectTransform, Image = image, Start = start, Size = size,
                    Phase = (float)random.NextDouble() * 6.28f, Speed = 15f + (float)random.NextDouble() * 60f
                });
            }
            _heart = Fx(front, "Heart", HeroListShapes.Heart, new Vector2(170f, 40f), new Vector2(120f, 120f));
            _flash = Fill(holder, "Flash", null);
            _black = Fill(holder, "Black", null);

            var skip = UIFactory.Button(holder, "", EndIntro, Color.clear, 10);
            skip.name = "SkipIntro";
            skip.transition = Selectable.Transition.None;
            skip.image.raycastTarget = true;
            var skipRect = (RectTransform)skip.transform;
            skipRect.anchorMin = new Vector2(.38f, 0f);
            skipRect.anchorMax = Vector2.one;
            skipRect.offsetMin = skipRect.offsetMax = Vector2.zero;
            _skip = skip;

            BuildWorld();
            ResetEffects();
        }

        private void BuildWorld()
        {
            _world = new GameObject("Hero Stage World");
            _world.transform.position = StageOrigin;
            var cameraObject = new GameObject("Hero Stage Camera");
            cameraObject.transform.SetParent(_world.transform, false);
            _camera = cameraObject.AddComponent<Camera>();
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = Color.clear;
            _camera.cullingMask = 1 << StageLayer;
            _camera.fieldOfView = Fov;
            _camera.nearClipPlane = .1f;
            _camera.farClipPlane = 80f;
            _camera.allowHDR = false;
            _camera.depth = -20f;
            ResizeTexture();
        }

        private void ResizeTexture()
        {
            int width = Mathf.Clamp(Screen.width, 640, 2560), height = Mathf.Clamp(Screen.height, 360, 1440);
            if (_texture != null && _texture.width == width && _texture.height == height) return;
            ReleaseTexture();
            _texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = "HeroStage", antiAliasing = 4 };
            _camera.targetTexture = _texture;
            _view.texture = _texture;
        }

        private void ReleaseTexture()
        {
            if (_texture == null) return;
            if (_camera != null) _camera.targetTexture = null;
            _texture.Release();
            Destroy(_texture);
            _texture = null;
        }

        /// <summary>Swaps in another hero and plays its intro.</summary>
        internal void Show(HeroConfig hero, int heroId, int race)
        {
            if (_rig != null)
            {
                _rig.Root.SetActive(false);
                Destroy(_rig.Root);
                _rig = null;
            }
            _palette = PaletteFor(hero?.ModelKey, race);
            _rig = string.IsNullOrEmpty(hero?.ModelKey) ? null : HeroModelLoader.Instantiate(hero.ModelKey);
            _headBone = null;
            if (_rig == null)
            {
                _view.enabled = false;
                _flat.texture = UIAssets.HeroArt(hero, heroId);
                _flat.enabled = _flat.texture != null;
                _measure = false;
                _intro = _flat.enabled;
                _time = ShotEnter - .4f; // 2D art skips the close-up shots: dark stage, slide in, flash
                ResetEffects();
                if (_intro) _black.color = Color.black;
                return;
            }

            _flat.enabled = false;
            _view.enabled = true;
            var model = _rig.Root.transform;
            model.SetParent(_world.transform, false);
            model.localPosition = Vector3.zero;
            model.localRotation = Quaternion.Euler(0f, ModelYaw, 0f);
            _rig.SetLook(0f, 1f);
            _rig.Play(HeroModelRig.Idle, 0f);
            SetLayer(model);
            foreach (var bone in _rig.Root.GetComponentsInChildren<Transform>(true))
                if (bone.name.EndsWith("Head", System.StringComparison.OrdinalIgnoreCase) && bone.name != "head") { _headBone = bone; break; }

            // Skinned bounds are only right after the animator has posed the mesh: measure two frames later.
            _measure = true;
            _measureFrames = 2;
            _intro = true;
            _time = 0f;
            ResetEffects();
            _black.color = Color.black;
            _skip.gameObject.SetActive(true);
        }

        internal void EndIntro()
        {
            if (!_intro) return;
            _intro = false;
            ResetEffects();
            _flat.rectTransform.anchoredPosition = Vector2.zero;
            if (!_measure && _rig != null) Idle();
        }

        private void ResetEffects()
        {
            _dark.alpha = 0f;
            _front.alpha = 0f;
            _flash.color = Color.clear;
            _black.color = Color.clear;
            _heart.enabled = false;
            if (_material != null) _material.SetFloat("_Split", 0f);
            if (_skip != null) _skip.gameObject.SetActive(_intro);
        }

        private void Measure()
        {
            var bounds = new Bounds();
            bool first = true;
            foreach (var renderer in _rig.Root.GetComponentsInChildren<Renderer>())
            {
                if (!(renderer is SkinnedMeshRenderer) && !(renderer is MeshRenderer)) continue;
                if (first) { bounds = renderer.bounds; first = false; }
                else bounds.Encapsulate(renderer.bounds);
            }
            if (first) bounds = new Bounds(_world.transform.position + Vector3.up, new Vector3(1f, 2f, 1f));
            _height = Mathf.Max(.5f, bounds.max.y - _world.transform.position.y);
            _width = Mathf.Max(.3f, bounds.size.x);
            _center = new Vector3(bounds.center.x, _world.transform.position.y, _world.transform.position.z);
            // Frame on the head, not on whatever sticks out furthest (raised weapons, capes, long hair).
            if (_headBone != null)
            {
                var head = _headBone.position - _world.transform.position;
                if (head.y > _height * .45f)
                {
                    _center.x = _headBone.position.x;
                    _height = Mathf.Min(_height, head.y + _height * .2f);
                }
            }
            _measure = false;
        }

        private void LateUpdate()
        {
            if (_rig == null)
            {
                if (!_intro) return;
                _time += Mathf.Min(Time.unscaledDeltaTime, .05f);
                if (_time >= IntroEnd) { EndIntro(); return; }
                float k = Smooth((_time - ShotEnter + .4f) / (FlashAt - ShotEnter + .15f));
                _flat.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(260f, 0f, k), 0f);
                Animate(_time);
                return;
            }
            ResizeTexture();
            SetLayer(_rig.Root.transform); // animation props are spawned after the model
            if (_measure)
            {
                if (--_measureFrames > 0) { _view.enabled = false; return; }
                Measure();
                _view.enabled = true;
                if (!_intro) Idle();
            }
            if (!_intro) { Idle(); return; }
            _time += Mathf.Min(Time.unscaledDeltaTime, .05f);
            if (_time >= IntroEnd) { EndIntro(); return; }
            Animate(_time);
        }

        /// <summary>Resting framing: head near the top edge, feet just below the screen, right of the card grid.</summary>
        private void Idle() => Shot(Point(.995f), RestHeight(), .635f, .905f, 0f, 0f);

        private float RestHeight() => Mathf.Max(_height * .6f, Mathf.Min(_width, _height * 1.2f) * .75f);

        private Vector3 Point(float heightFraction) => _center + Vector3.up * (_height * heightFraction);

        private Vector3 Face()
        {
            var fallback = Point(.86f);
            if (_headBone == null) return fallback;
            var head = _headBone.position;
            // Some rigs keep an unrelated "Head" node near the floor.
            return head.y - _center.y > _height * .45f ? head : fallback;
        }

        /// <summary>Points the camera so <paramref name="focus"/> lands on viewport (u,v) with <paramref name="visible"/> world units of height.</summary>
        private void Shot(Vector3 focus, float visible, float u, float v, float pitch, float roll)
        {
            float distance = visible / (2f * Mathf.Tan(Fov * .5f * Mathf.Deg2Rad));
            var rotation = Quaternion.Euler(pitch, 0f, roll);
            var offset = new Vector3((u - .5f) * visible * _camera.aspect, (v - .5f) * visible, distance);
            _camera.transform.SetPositionAndRotation(focus - rotation * offset, rotation);
        }

        private void Animate(float t)
        {
            float rest = RestHeight();
            float cut = 0f;
            if (t < ShotFace)
            {
                // Low angle, travelling up the body.
                float k = Smooth((t - ShotLow) / (ShotFace - ShotLow));
                Shot(Point(Mathf.Lerp(.36f, .68f, k)), _height * .56f, .64f, .5f, Mathf.Lerp(-16f, -9f, k), Mathf.Lerp(7f, 3f, k));
                cut = ShotLow;
            }
            else if (t < ShotChest)
            {
                float k = Smooth((t - ShotFace) / (ShotChest - ShotFace));
                Shot(Face() + Vector3.up * (_height * .03f), _height * Mathf.Lerp(.30f, .24f, k), Mathf.Lerp(.66f, .62f, k), .56f, 0f, Mathf.Lerp(-7f, -3f, k));
                cut = ShotFace;
            }
            else if (t < ShotEnter)
            {
                float k = Smooth((t - ShotChest) / (ShotEnter - ShotChest));
                Shot(Point(.72f), _height * Mathf.Lerp(.50f, .60f, k), Mathf.Lerp(.56f, .66f, k), .5f, Mathf.Lerp(7f, 3f, k), Mathf.Lerp(9f, 5f, k));
                cut = ShotChest;
            }
            else
            {
                float k = Smooth((t - ShotEnter) / (FlashAt - ShotEnter - .25f));
                if (t >= FlashAt + .3f) Idle();
                else if (_palette.Style == Style.Shadow) // rises out of the pool
                    Shot(Point(.995f), rest * 1.06f, .635f, Mathf.Lerp(.12f, .90f, k), 0f, 0f);
                else                                     // walks in from the right
                    Shot(Point(.995f), rest * Mathf.Lerp(1.22f, 1f, k), Mathf.Lerp(1.02f, .635f, k), .905f, 0f, 0f);
                cut = ShotEnter;
            }

            _black.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01((t - ShotLow * .4f) / .35f));
            float after = Mathf.Clamp01((t - (FlashAt + .3f)) / (IntroEnd - FlashAt - .3f));
            float flash = t < FlashAt ? 0f : t < FlashAt + .3f ? (t - FlashAt) / .3f : 1f - after;
            _flash.color = WithAlpha(_palette.Flash, Mathf.Clamp01(flash));
            float stage = t < FlashAt + .3f ? 1f : 0f;
            _dark.alpha = stage;
            _front.alpha = stage;
            if (_material != null)
            {
                float split = t < FlashAt + .3f ? .0015f + .016f * Mathf.Exp(-Mathf.Max(0f, t - cut) * 6.5f) : 0f;
                _material.SetFloat("_Split", split);
            }

            _backdrop.color = _palette.Dark;
            _glow.color = WithAlpha(_palette.Glow, .50f + .15f * Mathf.Sin(t * 5f));
            _glow.rectTransform.localScale = Vector3.one * (1f + .08f * Mathf.Sin(t * 2.3f));
            AnimateStageLights(t);
            AnimateMotes(t);

            bool heart = _palette.Style == Style.Hearts && t >= ShotEnter + .55f && t < FlashAt + .3f;
            _heart.enabled = heart;
            if (heart)
            {
                float k = Mathf.Clamp01((t - ShotEnter - .55f) / (FlashAt + .3f - ShotEnter - .55f));
                _heart.rectTransform.localScale = Vector3.one * Mathf.Lerp(.3f, 13f, k * k * k);
                _heart.color = new Color(1f, .38f, .66f, .92f);
            }
        }

        private void AnimateStageLights(float t)
        {
            bool shadow = _palette.Style == Style.Shadow, concert = _palette.Style == Style.Concert;
            for (int i = 0; i < _beams.Count; i++)
            {
                var beam = _beams[i];
                beam.enabled = shadow || concert;
                beam.color = WithAlpha(_palette.Spark, (shadow ? .20f : .28f) * (.6f + .4f * Mathf.Sin(t * 3f + i * 1.7f)));
                float sway = shadow ? -18f + i * 7f : Mathf.Sin(t * 1.6f + i * 1.3f) * 20f;
                beam.rectTransform.localRotation = Quaternion.Euler(0f, 0f, sway);
            }
            for (int i = 0; i < _rings.Count; i++)
            {
                var ring = _rings[i];
                ring.enabled = concert;
                float k = Mathf.Repeat(t * .55f + i / 3f, 1f);
                ring.rectTransform.localScale = new Vector3(.35f + k * 1.5f, (.35f + k * 1.5f) * .62f, 1f);
                ring.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -12f + i * 12f);
                ring.color = new Color(1f, .80f, .28f, (1f - k) * .8f);
            }
            _pool.enabled = shadow;
            float grow = Smooth(t / 1.2f);
            _pool.rectTransform.localScale = new Vector3(grow * (1f + .05f * Mathf.Sin(t * 7f)), grow, 1f);
            _pool.color = new Color(0f, 0f, 0f, .95f);

            // Lightning: a jagged chain of glowing segments that jumps a few times a second.
            bool strike = shadow && Mathf.Repeat(t * 2.2f, 1f) < .42f;
            int seed = Mathf.FloorToInt(t * 2.2f);
            var random = new System.Random(seed * 31 + 5);
            var point = new Vector2(-170f + (float)random.NextDouble() * 650f, 330f);
            for (int i = 0; i < _bolts.Count; i++)
            {
                var bolt = _bolts[i];
                bolt.enabled = strike;
                if (!strike) continue;
                var next = point + new Vector2(-55f + (float)random.NextDouble() * 110f, -34f - (float)random.NextDouble() * 30f);
                var segment = next - point;
                var rect = bolt.rectTransform;
                rect.anchoredPosition = (point + next) * .5f;
                rect.sizeDelta = new Vector2(segment.magnitude * 1.5f, 10f);
                rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(segment.y, segment.x) * Mathf.Rad2Deg);
                bolt.color = new Color(.82f, .62f, 1f, .95f);
                point = next;
            }
        }

        private void AnimateMotes(float t)
        {
            foreach (var mote in _motes)
            {
                float y = Mathf.Repeat(mote.Start.y + 360f + t * mote.Speed, 720f) - 360f;
                mote.Rect.anchoredPosition = new Vector2(mote.Start.x + Mathf.Sin(t * 1.4f + mote.Phase) * 14f, y);
                float twinkle = Mathf.Max(0f, Mathf.Sin(t * 4f + mote.Phase));
                mote.Rect.localScale = Vector3.one * (.4f + .6f * twinkle);
                mote.Image.color = WithAlpha(_palette.Spark, .25f + .75f * twinkle);
            }
        }

        private static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        private static Palette PaletteFor(string modelKey, int race)
        {
            switch (modelKey)
            {
                case "10290": return Colors(Style.Hearts, "2A0524", "C2247E", "FFC4EC", "FF9CCB");
                case "10410": return Colors(Style.Concert, "23071F", "8A1F4A", "FFD66B", "FFF1B8");
                case "10710": return Colors(Style.Shadow, "0E0620", "4B1E8C", "B98CFF", "6F46B8");
            }
            switch (race)
            {
                case 1: return Colors(Style.Plain, "07200F", "1F8A4C", "C9FFD4", "D5FFE0");
                case 2: return Colors(Style.Plain, "260606", "A82A22", "FFC9A8", "FFD9C2");
                case 3: return Colors(Style.Plain, "061428", "1E5FB4", "BFE4FF", "D2ECFF");
                case 4: return Colors(Style.Plain, "241806", "B0791A", "FFE9A6", "FFF0C0");
                case 5: return Colors(Style.Plain, "140824", "5B26A0", "DCC2FF", "C9A8FF");
                default: return Colors(Style.Plain, "04201F", "158C86", "BFFFF6", "D4FFF8");
            }
        }

        private static Palette Colors(Style style, string dark, string glow, string spark, string flash) => new Palette
        {
            Style = style, Dark = Hex(dark), Glow = Hex(glow), Spark = Hex(spark), Flash = Hex(flash)
        };

        private static Color Hex(string value) =>
            ColorUtility.TryParseHtmlString("#" + value, out var color) ? color : Color.black;

        private static Image Fill(Transform parent, string name, Sprite sprite)
        {
            var image = UIFactory.Rect(parent, name, Vector2.zero, Vector2.one).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = Color.clear;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>A free-moving effect sprite, positioned in 1280x720 units from the screen centre.</summary>
        private static Image Fx(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
        {
            var middle = new Vector2(.5f, .5f);
            var rect = UIFactory.Rect(parent, name, middle, middle);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private static void SetLayer(Transform node)
        {
            node.gameObject.layer = StageLayer;
            for (int i = 0; i < node.childCount; i++) SetLayer(node.GetChild(i));
        }

        private void OnEnable()
        {
            if (_world == null) return;
            _world.SetActive(true);
            _rig?.Play(HeroModelRig.Idle, 0f);
        }

        private void OnDisable()
        {
            EndIntro(); // coming back from another screen shows the hero at rest
            if (_world != null) _world.SetActive(false);
        }

        private void OnDestroy()
        {
            ReleaseTexture();
            if (_world != null) Destroy(_world);
            if (_material != null) Destroy(_material);
        }
    }
}
