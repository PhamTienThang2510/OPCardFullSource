using System.Collections.Generic;
using GameProto.Core.Config;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// Loads curated UI backgrounds and hero portraits from Resources/UI/ with caching,
    /// plus shared visual styling helpers (rarity badges, element colors, parchment/navy panels).
    /// </summary>
    public static class UIAssets
    {
        public static readonly Color NavyBar = new Color(0.08f, 0.12f, 0.22f, 0.92f);
        public static readonly Color Parchment = new Color(0.95f, 0.92f, 0.84f, 0.96f);
        public static readonly Color ParchmentDark = new Color(0.84f, 0.78f, 0.65f, 1f);
        public static readonly Color GoldBtn = new Color(0.95f, 0.76f, 0.24f, 1f);
        public static readonly Color BlueBtn = new Color(0.22f, 0.56f, 0.90f, 1f);
        public static readonly Color InkDark = new Color(0.18f, 0.14f, 0.10f, 1f);

        private static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        private static readonly int[] AvailableHeroKeys = { 1001, 1002, 1003, 1004, 1011, 1020 };

        private static UIAssetMap _map;
        private static bool _mapLoaded;

        private static UIAssetMap Map
        {
            get
            {
                if (!_mapLoaded)
                {
                    _map = Resources.Load<UIAssetMap>("UI/UIAssetMap");
                    _mapLoaded = true;
                    if (_map == null) Debug.LogError("Missing Resources/UI/UIAssetMap (run tools/gen-ui-asset-map.py)");
                }
                return _map;
            }
        }

        private static bool IsWholeTexture(Sprite sp) =>
            sp.packed == false && sp.textureRect.width >= sp.texture.width && sp.textureRect.height >= sp.texture.height;

        /// <summary>
        /// Loads a full image (backgrounds, portraits, effect textures). Atlas cut-outs return null:
        /// use LoadSprite / PlaceSprite for those.
        /// </summary>
        public static Texture2D LoadTexture(string path)
        {
            if (Textures.TryGetValue(path, out var tex)) return tex;
            tex = null;
            if (Map != null && Map.TryGet(path, out var e))
            {
                if (e.texture != null) tex = e.texture;
                else if (e.sprite != null && IsWholeTexture(e.sprite)) tex = e.sprite.texture;
            }
            Textures[path] = tex;
            return tex;
        }

        public static Sprite LoadSprite(string path)
        {
            return LoadSlicedSprite(path, Vector4.zero);
        }

        public static Sprite LoadSlicedSprite(string path, Vector4 border)
        {
            string key = $"{path}|{border}";
            if (Sprites.TryGetValue(key, out var sp)) return sp;
            sp = null;
            if (Map != null && Map.TryGet(path, out var e))
            {
                if (e.sprite != null)
                {
                    sp = e.sprite;
                    if (border != Vector4.zero && sp.border == Vector4.zero)
                        sp = Sprite.Create(sp.texture, sp.textureRect, new Vector2(0.5f, 0.5f), sp.pixelsPerUnit, 0, SpriteMeshType.FullRect, border);
                }
                else if (e.texture != null)
                {
                    var tex = e.texture;
                    sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
                }
            }
            Sprites[key] = sp;
            return sp;
        }

        /// <summary>Places a (possibly atlas-packed) sprite as a non-interactive Image.</summary>
        public static Image PlaceSprite(Transform parent, string name, Sprite sprite, Vector2 aMin, Vector2 aMax, bool preserveAspect = true)
        {
            var rt = UIFactory.Rect(parent, name, aMin, aMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = preserveAspect;
            img.color = sprite != null ? Color.white : new Color(0.2f, 0.25f, 0.35f, 0.8f);
            img.raycastTarget = false;
            return img;
        }

        public static Image SpritePanel(Transform parent, string name, string spritePath, Vector2 aMin, Vector2 aMax, Vector4 border, Color? tint = null)
        {
            var rt = UIFactory.Rect(parent, name, aMin, aMax);
            var img = rt.gameObject.AddComponent<Image>();
            var sp = LoadSlicedSprite(spritePath, border);
            if (sp != null)
            {
                img.sprite = sp;
                img.type = border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
                img.color = tint ?? Color.white;
            }
            else
            {
                img.color = tint ?? NavyBar;
            }
            return img;
        }

        public static Button SpriteButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick, string spritePath, Vector4 border, Color? fallbackColor = null, int fontSize = 20, Color? textColor = null)
        {
            var sp = LoadSlicedSprite(spritePath, border);
            var btn = UIFactory.Button(parent, label, onClick, sp != null ? Color.white : (fallbackColor ?? GoldBtn), fontSize);
            if (sp != null)
            {
                var img = btn.GetComponent<Image>();
                img.sprite = sp;
                img.type = border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
            }
            var t = btn.GetComponentInChildren<Text>();
            if (t != null && textColor.HasValue) t.color = textColor.Value;
            return btn;
        }

        public static Sprite ElementSprite(string element)
        {
            switch (element)
            {
                case "Flame": return LoadSprite("Sprites/elem_flame");
                case "Water": return LoadSprite("Sprites/elem_water");
                case "Iron": return LoadSprite("Sprites/elem_iron");
                default: return LoadSprite("Sprites/elem_flame");
            }
        }

        public static Sprite RaceSprite(int heroRace) =>
            heroRace > 0 ? LoadSprite($"Sprites/race_{heroRace}") : null;

        public static Sprite RaceSprite(int heroRace, string element) =>
            RaceSprite(heroRace) ?? ElementSprite(element);

        public static string CardFramePath(int rarity) =>
            rarity >= 5 ? "Sprites/card_wanted_red" : rarity == 4 ? "Sprites/card_gold" : "Sprites/card_purple";

        public static string RarityBadgePath(int rarity) =>
            rarity >= 5 ? "Sprites/badge_ssr_plus" : rarity == 4 ? "Sprites/badge_ssr" : "Sprites/badge_sr";

        public static Texture2D Bg(string name) => LoadTexture("Bg/" + name);

        public static Texture2D HeroPortrait(int heroId)
        {
            var tex = LoadTexture("Heroes/portrait_" + heroId);
            if (tex != null) return tex;
            int fallback = AvailableHeroKeys[Mathf.Abs(heroId) % AvailableHeroKeys.Length];
            return LoadTexture("Heroes/portrait_" + fallback);
        }

        public static Texture2D HeroSplash(int heroId)
        {
            var tex = LoadTexture("Heroes/splash_" + heroId);
            if (tex != null) return tex;
            int fallback = AvailableHeroKeys[Mathf.Abs(heroId) % AvailableHeroKeys.Length];
            return LoadTexture("Heroes/splash_" + fallback);
        }

        /// <summary>Key of a hero's original art: heroes.json modelKey (the battle model), else the id.</summary>
        private static string ArtKey(HeroConfig hero, int heroId) =>
            !string.IsNullOrEmpty(hero?.ModelKey) ? hero.ModelKey : heroId.ToString();

        /// <summary>Large hero art; null when the hero has none (never another hero's picture).</summary>
        public static Texture2D HeroArt(HeroConfig hero, int heroId) => LoadTexture("Heroes/art_" + ArtKey(hero, heroId));

        /// <summary>
        /// Original hero card: quality frame (rarity - 1), bust and faction icon, kept at the frame's ratio
        /// inside aMin..aMax. Returns the card so callers can add labels on it.
        /// </summary>
        public static RectTransform HeroCard(Transform parent, HeroConfig hero, int heroId, int rarity, Vector2 aMin, Vector2 aMax)
        {
            var slot = UIFactory.Rect(parent, "CardSlot", aMin, aMax);
            var card = UIFactory.Rect(slot, "HeroCard", Vector2.zero, Vector2.one);
            var fit = card.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = 172f / 262f;
            PlaceSprite(card, "Frame", LoadSprite("Card/frame_" + Mathf.Clamp(rarity - 1, 0, 4)),
                Vector2.zero, Vector2.one, false);
            var bust = LoadSprite("Heroes/card_" + ArtKey(hero, heroId));
            if (bust != null)
                PlaceSprite(card, "Bust", bust, new Vector2(.05f, .17f), new Vector2(.95f, .96f));
            else
                UIFactory.Label(card, hero?.Name ?? heroId.ToString(), 16, TextAnchor.MiddleCenter, InkDark)
                    .At(.05f, .35f, .95f, .75f);
            var raceIcon = RaceSprite(hero?.HeroRace ?? 0);
            if (raceIcon != null || !string.IsNullOrEmpty(hero?.Element))
                PlaceSprite(card, "Faction", raceIcon ?? ElementSprite(hero.Element), new Vector2(.05f, .80f), new Vector2(.30f, .97f));
            return card;
        }

        /// <summary>Places a full-bleed background texture (falling back to LoginArt if missing).</summary>
        public static RawImage PlaceBg(Transform parent, string bgName, Color? tint = null)
        {
            var holder = UIFactory.Rect(parent, "Bg_" + bgName, Vector2.zero, Vector2.one);
            holder.gameObject.AddComponent<RectMask2D>();
            var imgRect = UIFactory.Rect(holder, "Tex", Vector2.zero, Vector2.one);
            var raw = imgRect.gameObject.AddComponent<RawImage>();
            var tex = Bg(bgName) ?? LoginArt.Background;
            raw.texture = tex;
            raw.color = tint ?? Color.white;
            raw.raycastTarget = false;
            var fit = imgRect.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = tex != null && tex.height > 0 ? (float)tex.width / tex.height : 16f / 9f;
            return raw;
        }

        public static RawImage PlaceTexture(Transform parent, string name, Texture2D tex, Vector2 aMin, Vector2 aMax, bool preserveAspect = true)
        {
            var rt = UIFactory.Rect(parent, name, aMin, aMax);
            var raw = rt.gameObject.AddComponent<RawImage>();
            raw.texture = tex;
            raw.color = tex != null ? Color.white : new Color(0.2f, 0.25f, 0.35f, 0.8f);
            raw.raycastTarget = false;
            if (preserveAspect && tex != null && tex.height > 0)
            {
                var fit = rt.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fit.aspectRatio = (float)tex.width / tex.height;
            }
            return raw;
        }

        public static Color ElementColor(string element)
        {
            switch (element)
            {
                case "Flame": return new Color(0.92f, 0.32f, 0.24f);
                case "Water": return new Color(0.22f, 0.65f, 0.95f);
                case "Iron": return new Color(0.42f, 0.78f, 0.45f);
                default: return new Color(0.70f, 0.50f, 0.90f);
            }
        }

        public static string RarityTag(int rarity) => rarity >= 5 ? "SSR+" : rarity == 4 ? "SSR" : "SR";

        public static Color RarityColor(int rarity) =>
            rarity >= 5 ? new Color(1f, 0.42f, 0.22f) : rarity == 4 ? new Color(1f, 0.80f, 0.25f) : new Color(0.68f, 0.46f, 0.95f);

        /// <summary>Creates a standard top bar with Back button, title, and Gold/Gem display.</summary>
        public static RectTransform TopBar(RectTransform root, string title, GameApp app, bool showBack = true)
        {
            var bar = UIFactory.Panel(root, "TopBar", NavyBar, new Vector2(0f, 0.90f), Vector2.one);
            if (showBack)
            {
                UIFactory.Button(bar, "< Quay lại", () => app.UI.Pop(), new Color(0.18f, 0.24f, 0.38f, 0.95f), 20)
                    .At(0.01f, 0.14f, 0.14f, 0.86f);
            }
            var titleLabel = UIFactory.Label(bar, title, 28, TextAnchor.MiddleLeft, UIFactory.Gold)
                .At(showBack ? 0.155f : 0.02f, 0.05f, 0.55f, 0.95f);
            titleLabel.fontStyle = FontStyle.Bold;

            var label = UIFactory.Label(bar, CurrencyText(app), 20, TextAnchor.MiddleRight, Color.white).At(0.54f, 0.05f, 0.985f, 0.95f);
            var live = label.gameObject.AddComponent<CurrencyLine>();
            live.App = app;
            live.Label = label;
            return bar;
        }

        private static string CurrencyText(GameApp app)
        {
            var p = app.State.Player.Info;
            return p != null ? $"Beli: <color=#FFD95A>{p.Gold:N0}</color>    Kim cương: <color=#7FD4FF>{p.Gem:N0}</color>    TL: {p.Stamina}/{p.StaminaMax}" : "";
        }

        /// <summary>Keeps the top bar's Beli / Gem / Stamina line in sync with StateCache after every server response.</summary>
        private sealed class CurrencyLine : MonoBehaviour
        {
            public GameApp App;
            public Text Label;
            private long _gold = -1, _gem = -1, _stamina = -1, _staminaMax = -1;

            private void Update()
            {
                var p = App != null ? App.State.Player.Info : null;
                if (p == null || Label == null) return;
                if (p.Gold == _gold && p.Gem == _gem && p.Stamina == _stamina && p.StaminaMax == _staminaMax) return;
                (_gold, _gem, _stamina, _staminaMax) = (p.Gold, p.Gem, p.Stamina, p.StaminaMax);
                Label.text = CurrencyText(App);
            }
        }
    }
}
