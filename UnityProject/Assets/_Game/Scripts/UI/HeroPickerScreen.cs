using System.Collections.Generic;
using System.Linq;
using Game.Client.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>"Đổi tướng": picks which owned hero's model stands on the hub. Tap outside to close.</summary>
    public sealed class HeroPickerScreen : UIScreen
    {
        public const string DefaultKey = "10360";
        private static readonly Color Ink = new Color(.29f, .18f, .13f);

        private readonly UnityAction _changed;
        private readonly Dictionary<string, GameObject> _marks = new Dictionary<string, GameObject>();
        private HubHeroMap _map;
        private RectTransform _content;
        private GameObject _tick;
        private string _selected;

        public HeroPickerScreen(UnityAction changed = null) => _changed = changed;

        internal override bool ShowsPreviousScreen => true;
        protected override Color Background => Color.clear;

        protected override void Build(RectTransform root)
        {
            _map = HubHeroMap.Load();
            var shade = UIFactory.Button(root, "Đóng bảng tướng", () => App.UI.Pop(), new Color(.03f, .05f, .13f, .8f));
            Stretch((RectTransform)shade.transform);
            shade.transition = Selectable.Transition.None;
            shade.GetComponentInChildren<Text>().enabled = false;
            if (_map == null) return;

            // Laid out in the 1280x720 pixels of the original; x and y are from the top left.
            var stage = UIFactory.Rect(root, "Stage", new Vector2(.5f, .5f), new Vector2(.5f, .5f));
            stage.sizeDelta = new Vector2(1280f, 720f);
            Picture(stage, "Frame", _map.frame, 149, 37, 984, 584).preserveAspect = false;
            // Taps on the board must not reach the shade behind it.
            Box(stage, "Blocker", 160, 76, 973, 545).gameObject.AddComponent<Image>().color = Color.clear;

            var title = Label(stage, "Đổi tướng", 34, Ink, 268, 82, 330, 50, TextAnchor.MiddleLeft);
            var rim = title.gameObject.AddComponent<Outline>();
            rim.effectColor = Color.white;
            rim.effectDistance = new Vector2(2f, 2f);

            var grid = Box(stage, "Grid", 188, 146, 920, 365);
            grid.gameObject.AddComponent<Image>().color = new Color(.915f, .887f, .855f);
            var viewport = Box(grid, "Viewport", 0, 1, 920, 356);
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<Image>().color = Color.clear;
            _content = UIFactory.Rect(viewport, "Content", new Vector2(0f, 1f), Vector2.one);
            _content.pivot = new Vector2(.5f, 1f);
            var layout = _content.gameObject.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(130f, 188f);
            layout.spacing = new Vector2(22.6f, 22f);
            layout.padding = new RectOffset(14, 0, 7, 8);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 6;
            _content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.scrollSensitivity = 40f;
            scroll.viewport = viewport;
            scroll.content = _content;

            var swap = UIFactory.Button(stage, "Hoán đổi", Swap, Color.white, 23);
            Place((RectTransform)swap.transform, 546, 527, 198, 59);
            swap.image.sprite = _map.swapButton;
            swap.image.type = Image.Type.Simple;
            var swapText = swap.GetComponentInChildren<Text>();
            swapText.color = new Color(.4f, .24f, .08f);
            swapText.fontStyle = FontStyle.Bold;

            var quick = UIFactory.Button(stage, "Bật Chọn Nhanh", ToggleQuick, Color.clear, 23);
            Place((RectTransform)quick.transform, 778, 538, 232, 38);
            var quickText = quick.GetComponentInChildren<Text>();
            quickText.color = new Color(.6f, .5f, .41f);
            quickText.alignment = TextAnchor.MiddleLeft;
            quickText.horizontalOverflow = HorizontalWrapMode.Overflow;
            quickText.rectTransform.offsetMin = new Vector2(42f, 0f);
            Picture(quick.transform, "CheckBack", _map.checkBack, 4, 5, 29, 29);
            _tick = Picture(quick.transform, "Check", _map.check, 4, -2, 36, 36).gameObject;
            _tick.SetActive(ClientSettings.QuickSelect);

            AddCards();
        }

        // Only the heroes the player owns, one card per model.
        private void AddCards()
        {
            var current = ClientSettings.HubHeroKey;
            if (string.IsNullOrEmpty(current)) current = DefaultKey;
            var heroes = App.Config.Heroes.Values
                .Where(h => !string.IsNullOrEmpty(h.ModelKey) && App.State.Heroes.OwnsHero(h.Id)
                            && UIAssets.HeroBust(h, h.Id) != null)
                .GroupBy(h => h.ModelKey)
                .Select(g => new { Key = g.Key, Hero = g.First(), Rarity = g.Max(h => h.Rarity) })
                // The hero on the hub comes first.
                .OrderByDescending(c => c.Key == current).ThenByDescending(c => c.Rarity).ThenBy(c => c.Key)
                .ToList();

            foreach (var card in heroes)
            {
                var key = card.Key;
                var button = UIFactory.Button(_content, "Pick_" + key, () => Tap(key), Color.white);
                button.image.sprite = _map.card;
                button.image.type = Image.Type.Simple;
                button.transition = Selectable.Transition.None;
                button.GetComponentInChildren<Text>().enabled = false;
                var portrait = Picture(button.transform, "Portrait", UIAssets.HeroBust(card.Hero, card.Hero.Id), 6, 6, 118, 172);
                FitPortrait(portrait);
                var mark = Picture(button.transform, "Selected", _map.highlight, -9, -9, 148, 206);
                mark.type = Image.Type.Sliced;
                mark.preserveAspect = false;
                _marks[key] = mark.gameObject;
            }
            Select(heroes.Any(c => c.Key == current) ? current : null);
        }

        // Portraits stand on the bottom of the card and keep their own proportions.
        private static void FitPortrait(Image portrait)
        {
            var size = portrait.sprite.rect.size;
            float height = Mathf.Min(176f, 118f * size.y / size.x);
            float width = height * size.x / size.y;
            Place(portrait.rectTransform, 6f + (118f - width) * .5f, 182f - height, width, height);
        }

        private void Tap(string key)
        {
            Select(key);
            if (ClientSettings.QuickSelect) Apply();
        }

        private void Select(string key)
        {
            _selected = key;
            foreach (var mark in _marks) mark.Value.SetActive(mark.Key == key);
        }

        private void Swap()
        {
            if (_selected == null) return;
            var onHub = ClientSettings.HubHeroKey;
            if (string.IsNullOrEmpty(onHub)) onHub = DefaultKey;
            if (onHub == _selected) Notice("Tướng này đang được sử dụng");
            else Apply();
        }

        private void Apply()
        {
            if (!HubHeroModel.Has(_selected))
            {
                Notice("Tướng này chưa có model 3D");
                return;
            }
            ClientSettings.HubHeroKey = _selected;
            _changed?.Invoke();
        }

        private void ToggleQuick()
        {
            ClientSettings.QuickSelect = !ClientSettings.QuickSelect;
            _tick.SetActive(ClientSettings.QuickSelect);
        }

        // The dark strip of the original; it outlives the board when the player closes it right away.
        private void Notice(string message)
        {
            var parent = Root.parent;
            var old = parent.Find("PickerNotice");
            if (old != null)
            {
                old.name = "PickerNoticeOld";
                Object.Destroy(old.gameObject);
            }
            var strip = UIFactory.Panel(parent, "PickerNotice", new Color(.05f, .05f, .06f, .82f),
                new Vector2(.28f, .505f), new Vector2(.72f, .565f));
            strip.GetComponent<Image>().raycastTarget = false;
            UIFactory.Label(strip, message, 21, TextAnchor.MiddleCenter, Color.white);
            Object.Destroy(strip.gameObject, 2f);
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private static RectTransform Box(Transform parent, string name, float x, float y, float width, float height)
        {
            var rt = UIFactory.Rect(parent, name, Vector2.up, Vector2.up);
            Place(rt, x, y, width, height);
            return rt;
        }

        private static void Place(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = rt.anchorMax = Vector2.up;
            rt.pivot = Vector2.up;
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(width, height);
        }

        private static Image Picture(Transform parent, string name, Sprite sprite, float x, float y, float width, float height)
        {
            var image = Box(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private static Text Label(Transform parent, string value, int size, Color color,
            float x, float y, float width, float height, TextAnchor anchor)
        {
            var text = UIFactory.Label(parent, value, size, anchor, color);
            text.fontStyle = FontStyle.Bold;
            Place(text.rectTransform, x, y, width, height);
            return text;
        }
    }
}
