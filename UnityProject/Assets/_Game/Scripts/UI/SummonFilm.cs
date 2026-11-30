using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// Plays one summon cutscene: the original 3D scene plus the screen effects the video lays over it
    /// (white flashes, the glowing wanted poster, the chest burst). Presentation only: the rewards are
    /// already decided by the server.
    /// </summary>
    internal sealed class SummonFilm : MonoBehaviour
    {
        // Cutscene seconds, measured against the reference video.
        private const float FarFlash = 3.75f, FarPoster = 6.9f, NearPoster = 3.5f;
        private const float ChestCut = 2f, ChestBurst = 2.55f;
        private static readonly Vector2 ChestOnScreen = new Vector2(.5f, .45f);

        private static readonly Dictionary<int, Texture2D> Posters = new Dictionary<int, Texture2D>();
        private static Texture2D _soft, _rays, _ring, _star, _streak, _vignette;

        private SummonCinematic _scene;
        private GameObject _bannerWorld;
        private RectTransform _layer;

        /// <summary>Runs the whole film; stepped by the caller so that stopping its coroutine stops this too.</summary>
        internal IEnumerator Play(int tab, int rarity, Color tint, Transform worldHost, GameObject bannerWorld)
        {
            Stop();
            string key = tab switch { 1 => "Far", 3 => "Faction", _ => "Near" };
            var prefab = Resources.Load<GameObject>("UI/SummonCine/" + key);
            if (prefab == null) yield break;

            _layer = (RectTransform)transform;
            _bannerWorld = bannerWorld;
            if (_bannerWorld != null) _bannerWorld.SetActive(false);
            _scene = Instantiate(prefab, worldHost).GetComponent<SummonCinematic>();
            gameObject.SetActive(true);

            // Far Seas: layers that belong under the big poster.
            var sky = tab == 1 ? FarSkyEffects() : null;
            var overlay = tab == 3 ? ChestEffects() : PosterEffects(rarity, tint, tab == 1);
            var flash = Layer("White flash", Texture2D.whiteTexture, Color.clear);
            Stretch(flash.rectTransform);
            var streaks = tab == 1 ? FlashStreaks() : null;
            float length = _scene.Length;
            float time = 0f;
            while (_scene != null)
            {
                _scene.Sample(time);
                sky?.Invoke(time);
                overlay(time);
                flash.color = FlashAt(tab, time, length);
                streaks?.Invoke(time);
                if (time >= length) break;
                yield return null;
                // A slow first frame must not jump over the opening shot.
                time = Mathf.Min(length, time + Mathf.Min(Time.unscaledDeltaTime, .05f));
            }
            Stop();
        }

        /// <summary>Removes the cutscene and brings the banner scene back.</summary>
        internal void Stop()
        {
            if (_scene != null)
            {
                // Off immediately: Destroy only happens at the end of the frame.
                _scene.gameObject.SetActive(false);
                Destroy(_scene.gameObject);
                _scene = null;
            }
            if (_bannerWorld != null) _bannerWorld.SetActive(true);
            _bannerWorld = null;
            if (_layer != null) UIFactory.ClearChildren(_layer);
        }

        private void OnDisable() => Stop();

        private static Color FlashAt(int tab, float time, float length)
        {
            if (tab == 3)
            {
                float burst = Window(time, ChestBurst - .08f, ChestBurst + .02f, ChestBurst + .04f, ChestBurst + .4f);
                float end = Mathf.InverseLerp(length - .2f, length, time);
                return Color.Lerp(new Color(1f, .93f, .62f, burst * .72f), new Color(1f, 1f, 1f, end), end);
            }
            float alpha = Mathf.InverseLerp(length - .45f, length - .08f, time);
            if (tab == 1)
                alpha = Mathf.Max(alpha,
                    Window(time, FarFlash - .25f, FarFlash, FarFlash + .35f, FarFlash + .8f));
            return new Color(.98f, .99f, .97f, alpha);
        }

        /// <summary>0 before a, rising to 1 at b, held until c, back to 0 at d.</summary>
        private static float Window(float time, float a, float b, float c, float d) =>
            Mathf.Min(Mathf.InverseLerp(a, b, time), 1f - Mathf.InverseLerp(c, d, time));

        private System.Action<float> PosterEffects(int rarity, Color tint, bool farSeas)
        {
            float arrive = farSeas ? FarPoster : NearPoster;
            var bright = Color.Lerp(tint, Color.white, .45f);

            var dim = Layer("Dim", Texture2D.whiteTexture, Color.clear);
            Stretch(dim.rectTransform);
            var rays = Layer("Rays", Rays(), Color.clear);
            var glow = Layer("Poster glow", Soft(), Color.clear);
            var poster = Layer("Poster", PosterTexture(rarity, tint), Color.white);
            poster.uvRect = new Rect(0f, 0f, .835f, 1f); // the texture's right side is empty
            var shine = Layer("Poster shine", Texture2D.whiteTexture, Color.clear);
            var burst = Layer("Burst", Soft(), Color.clear);
            var spikes = Layer("Burst rays", Rays(), Color.clear);
            var ring = Layer("Rainbow", Ring(), Color.clear);
            var sparkles = new RawImage[22];
            for (int i = 0; i < sparkles.Length; i++) sparkles[i] = Layer("Sparkle", Star(), Color.clear);

            return time =>
            {
                var size = _layer.rect.size;
                float h = size.y;
                float since = time - arrive;
                bool shown = since >= 0f;
                float entry = Mathf.SmoothStep(0f, 1f, since / .5f);
                float charge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.55f, .95f, since));
                float finale = Mathf.InverseLerp(1.1f, 1.55f, since);

                dim.color = Color.Lerp(new Color(.03f, .05f, .1f), tint * .25f, .5f).WithAlpha(charge * .55f);
                rays.color = bright.WithAlpha(charge * .9f);
                Place(rays, Vector2.zero, Vector2.one * h * Mathf.Lerp(2.1f, 2.7f, finale), since * 11f);
                glow.color = tint.WithAlpha(charge * .85f);
                Place(glow, Vector2.zero, new Vector2(h * 1.25f, h * 1.55f), 0f);

                // Flies in from the lower right, edge on, and settles tilted in the middle.
                poster.gameObject.SetActive(shown);
                var at = Vector2.Lerp(new Vector2(size.x * .36f, -h * .22f), new Vector2(size.x * .02f, 0f), entry);
                float tall = h * Mathf.Lerp(.16f, 1.02f, entry) * (1f + .05f * Mathf.Max(0f, since - .5f));
                float turn = Mathf.Lerp(.25f, 1f, entry);
                float tilt = Mathf.Lerp(48f, -16f, entry);
                var posterSize = new Vector2(tall * .69f * turn, tall);
                Place(poster, at, posterSize, tilt);
                shine.color = bright.WithAlpha(Window(since, .55f, .75f, .85f, 1.15f) * .7f);
                Place(shine, at, posterSize * .96f, tilt);

                burst.color = Color.white.WithAlpha(Mathf.InverseLerp(.7f, 1.15f, since));
                Place(burst, at, Vector2.one * h * Mathf.Lerp(.3f, 2.3f, Mathf.InverseLerp(.7f, 1.75f, since)), 0f);
                spikes.color = Color.white.WithAlpha(Mathf.InverseLerp(.8f, 1.2f, since) * .85f);
                Place(spikes, at, Vector2.one * h * Mathf.Lerp(1.4f, 2.8f, finale), -since * 17f);
                ring.color = Color.white.WithAlpha(finale * .5f);
                Place(ring, Vector2.zero, Vector2.one * h * Mathf.Lerp(1.2f, 1.95f, finale), 0f);

                for (int i = 0; i < sparkles.Length; i++)
                {
                    float angle = i * 2.39996f;
                    float reach = (.18f + .027f * ((i * 7) % 22)) * h * (1f + .25f * Mathf.Max(0f, since - .6f));
                    float twinkle = Mathf.Max(0f, Mathf.Sin(since * 7f + i * 1.7f));
                    sparkles[i].color = Color.white.WithAlpha(Mathf.InverseLerp(.35f, .7f, since) * twinkle);
                    Place(sparkles[i], new Vector2(Mathf.Cos(angle) * 1.35f, Mathf.Sin(angle)) * reach,
                        Vector2.one * h * (.025f + .012f * (i % 4)), 0f);
                }
            };
        }

        /// <summary>The sheet that drifts past Luffy out to sea, then the bright haze over the water.</summary>
        private System.Action<float> FarSkyEffects()
        {
            var haze = Layer("Sea haze", Soft(), Color.clear);
            var sheet = Layer("Drifting poster", UIAssets.LoadTexture("Summon/wanted"), Color.white);
            sheet.uvRect = new Rect(0f, 0f, .835f, 1f);
            // Cutscene second, position across and down the screen, height as a share of the screen.
            var path = new[]
            {
                new Vector4(2.75f, 1.08f, .3f, 1.15f), new Vector4(3f, .75f, .47f, .66f),
                new Vector4(3.25f, .71f, .53f, .33f), new Vector4(3.65f, .57f, .5f, .15f)
            };
            return time =>
            {
                var size = _layer.rect.size;
                float h = size.y;
                haze.color = new Color(.9f, .98f, 1f,
                    Window(time, FarFlash + .4f, FarFlash + .9f, FarPoster, FarPoster + .6f) * .42f);
                Place(haze, new Vector2(0f, -h * .3f), new Vector2(size.x * 1.9f, h * .9f), 0f);

                bool flying = time >= path[0].x && time < FarFlash;
                sheet.gameObject.SetActive(flying);
                if (!flying) return;
                int next = 1;
                while (next < path.Length - 1 && time > path[next].x) next++;
                var from = path[next - 1];
                var to = path[next];
                var key = Vector4.Lerp(from, to, Mathf.InverseLerp(from.x, to.x, time));
                float tall = h * key.w;
                float flutter = .72f + .22f * Mathf.Sin(time * 13f);
                Place(sheet, new Vector2((key.y - .5f) * size.x, (.5f - key.z) * h),
                    new Vector2(tall * .69f * flutter, tall), -18f + 9f * Mathf.Sin(time * 8f));
            };
        }

        /// <summary>Speed lines crossing the white screen while Far Seas climbs into the sky.</summary>
        private System.Action<float> FlashStreaks()
        {
            var streaks = new RawImage[4];
            for (int i = 0; i < streaks.Length; i++) streaks[i] = Layer("Streak", Streak(), Color.clear);
            return time =>
            {
                var size = _layer.rect.size;
                float h = size.y;
                float alpha = Window(time, FarFlash - .1f, FarFlash + .1f, FarFlash + .5f, FarFlash + .9f);
                for (int i = 0; i < streaks.Length; i++)
                {
                    float run = Mathf.Repeat((time - FarFlash) * (.7f + .13f * i) + i * .31f, 1f);
                    Place(streaks[i], new Vector2((run - .5f) * size.x * 1.3f, (.34f - .22f * i) * h + run * h * .3f),
                        new Vector2(size.x * .62f, h * (.025f + .012f * (i % 2))), 17f);
                    streaks[i].color = new Color(.62f, .8f, 1f, alpha * .75f);
                }
            };
        }

        private System.Action<float> ChestEffects()
        {
            var shade = Layer("Spyglass shade", Vignette(), Color.clear);
            Stretch(shade.rectTransform);
            var gold = Layer("Gold glow", Soft(), Color.clear);
            var flare = Layer("Flare", Streak(), Color.clear);
            var core = Layer("Burst core", Soft(), Color.clear);
            var beams = new RawImage[9];
            for (int i = 0; i < beams.Length; i++)
            {
                beams[i] = Layer("Beam", Streak(), Color.clear);
                beams[i].rectTransform.pivot = new Vector2(0f, .5f);
                beams[i].uvRect = new Rect(.5f, 0f, .5f, 1f); // brightest at the chest, fading outward
            }

            return time =>
            {
                var size = _layer.rect.size;
                float h = size.y;
                var chest = Vector2.Scale(ChestOnScreen - new Vector2(.5f, .5f), size);
                float since = time - ChestBurst;
                // The edge turns from black to warm brown while the chest bursts.
                float warm = Window(time, ChestBurst - .05f, ChestBurst + .05f, ChestBurst + .9f, ChestBurst + 1.5f);
                shade.color = Color.Lerp(Color.black, new Color(.34f, .12f, 0f), warm)
                    .WithAlpha(time >= ChestCut ? 1f : 0f);

                float open = Mathf.InverseLerp(-.2f, 0f, since);
                float settle = 1f - Mathf.InverseLerp(.1f, 1.3f, since);
                gold.color = new Color(1f, .76f, .2f, open * Mathf.Lerp(.42f, .95f, settle));
                Place(gold, chest, new Vector2(h * Mathf.Lerp(.55f, 1.5f, settle), h * Mathf.Lerp(.42f, 1.05f, settle)), 0f);
                flare.color = new Color(1f, .95f, .72f, open * settle);
                Place(flare, chest, new Vector2(size.x * 1.15f, h * .07f), 0f);

                core.color = new Color(1f, .97f, .75f, Window(since, -.06f, .03f, .18f, .6f));
                Place(core, chest, new Vector2(h * 1.05f, h * .8f), 0f);

                for (int i = 0; i < beams.Length; i++)
                {
                    float angle = 42f + i * 12f + 4f * Mathf.Sin(i * 2.3f);
                    float grow = Mathf.SmoothStep(0f, 1f, since / .18f);
                    beams[i].color = new Color(1f, .93f, .6f,
                        Window(since, -.02f, .08f, .35f, .85f + .06f * (i % 3)));
                    Place(beams[i], chest, new Vector2(h * (.8f + .17f * (i % 3)) * grow,
                        h * (.07f + .05f * ((i + 1) % 3))), angle + since * 5f);
                }
            };
        }

        private RawImage Layer(string name, Texture texture, Color color)
        {
            var rect = UIFactory.Rect(_layer, name, new Vector2(.5f, .5f), new Vector2(.5f, .5f));
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void Place(Graphic image, Vector2 position, Vector2 size, float degrees)
        {
            var rect = image.rectTransform;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            rect.localRotation = Quaternion.Euler(0f, 0f, degrees);
        }

        /// <summary>The WANTED sheet re-inked in the rarity colour: dark print on a pale sheet.</summary>
        private static Texture2D PosterTexture(int rarity, Color tint)
        {
            if (Posters.TryGetValue(rarity, out var cached) && cached != null) return cached;
            var source = UIAssets.LoadTexture("Summon/wanted");
            if (source == null) return Texture2D.whiteTexture;
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                return (Texture2D)source;

            // The imported texture is not readable, so copy it through a render target.
            var target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            Graphics.Blit(source, target);
            RenderTexture.active = target;
            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false)
                { wrapMode = TextureWrapMode.Clamp };
            copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);

            Color ink = Color.Lerp(tint, Color.black, .78f);
            Color paper = Color.Lerp(tint, Color.white, .66f);
            var pixels = copy.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
            {
                var pixel = pixels[i];
                float light = (pixel.r * .3f + pixel.g * .59f + pixel.b * .11f) / 255f;
                Color32 inked = Color.Lerp(ink, paper, Mathf.InverseLerp(.08f, .78f, light));
                inked.a = pixel.a;
                pixels[i] = inked;
            }
            copy.SetPixels32(pixels);
            copy.Apply();
            Posters[rarity] = copy;
            return copy;
        }

        private static Texture2D Soft() => _soft != null ? _soft : _soft = Paint(64, 64, (x, y) =>
        {
            float reach = Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y));
            return new Color(1f, 1f, 1f, reach * Mathf.Sqrt(reach));
        });

        private static Texture2D Rays() => _rays != null ? _rays : _rays = Paint(256, 256, (x, y) =>
        {
            float radius = Mathf.Sqrt(x * x + y * y);
            float angle = Mathf.Atan2(y, x);
            float beam = .5f * Mathf.Sin(angle * 23f) + .3f * Mathf.Sin(angle * 41f + 1.3f)
                         + .2f * Mathf.Sin(angle * 67f + 4.1f);
            beam = Mathf.Pow(Mathf.Clamp01(beam), 1.4f);
            float fade = Mathf.InverseLerp(.1f, .45f, radius) * (1f - Mathf.InverseLerp(.65f, 1f, radius));
            return new Color(1f, 1f, 1f, beam * fade);
        });

        private static Texture2D Ring() => _ring != null ? _ring : _ring = Paint(256, 256, (x, y) =>
        {
            float radius = Mathf.Sqrt(x * x + y * y);
            float band = Mathf.InverseLerp(.62f, .96f, radius);
            var color = Color.HSVToRGB(Mathf.Lerp(.78f, 0f, band), .65f, 1f);
            color.a = Mathf.Sin(band * Mathf.PI);
            return color;
        });

        private static Texture2D Star() => _star != null ? _star : _star = Paint(64, 64, (x, y) =>
        {
            float spikes = Mathf.Clamp01(1f - (Mathf.Sqrt(Mathf.Abs(x)) + Mathf.Sqrt(Mathf.Abs(y))));
            float core = Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y) * 3.2f);
            return new Color(1f, 1f, 1f, Mathf.Clamp01(spikes * 2.6f + core));
        });

        private static Texture2D Streak() => _streak != null ? _streak : _streak = Paint(128, 32, (x, y) =>
        {
            float across = Mathf.Clamp01(1f - Mathf.Abs(y));
            float along = Mathf.Clamp01(1f - Mathf.Abs(x));
            return new Color(1f, 1f, 1f, across * across * Mathf.Sqrt(along));
        });

        // Clear oval in the middle; stretched to the screen it reads as the view through the spyglass.
        private static Texture2D Vignette() => _vignette != null ? _vignette : _vignette = Paint(128, 128, (x, y) =>
            new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f,
                Mathf.InverseLerp(.7f, 1.16f, Mathf.Sqrt(x * x + y * y)))));

        /// <summary>Fills a texture from a function of coordinates running -1..1.</summary>
        private static Texture2D Paint(int width, int height, System.Func<float, float, Color> colorAt)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[width * height];
            for (int j = 0; j < height; j++)
                for (int i = 0; i < width; i++)
                    pixels[j * width + i] = colorAt((i + .5f) / width * 2f - 1f, (j + .5f) / height * 2f - 1f);
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }
    }

    internal static class SummonColor
    {
        internal static Color WithAlpha(this Color color, float alpha) =>
            new Color(color.r, color.g, color.b, alpha);
    }
}
