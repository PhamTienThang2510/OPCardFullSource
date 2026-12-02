using System;
using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>Shared 1280×720 stage of the Adventure screens: placement by centre point (y down), header, popups.</summary>
    public abstract class AdventureBaseScreen : UIScreen
    {
        protected static readonly Color Cream = new Color(.97f, .92f, .80f);
        protected static readonly Color Brown = new Color(.30f, .19f, .12f);
        protected static readonly Color Orange = new Color(1f, .70f, .22f);
        protected static readonly Color Green = new Color(.45f, .90f, .35f);

        protected RectTransform Stage;
        private Text _gold, _gem;
        private RectTransform _popup;

        protected override Color Background => Color.black;

        protected void BuildStage(RectTransform root)
        {
            Stage = UIFactory.Rect(root, "Stage", new Vector2(.5f, .5f), new Vector2(.5f, .5f));
            Stage.sizeDelta = new Vector2(1280, 720);
            FitStage();
        }

        public override void Tick() => FitStage();

        private void FitStage()
        {
            if (Stage == null || Root == null || Root.rect.width <= 0f) return;
            float scale = Mathf.Min(Root.rect.width / 1280f, Root.rect.height / 720f);
            Stage.localScale = new Vector3(scale, scale, 1f);
        }

        // ---- placement ----

        internal static RectTransform Place(Transform parent, string name, float cx, float cy, float w, float h)
        {
            var rt = UIFactory.Rect(parent, name, new Vector2(0f, 1f), new Vector2(0f, 1f));
            rt.anchoredPosition = new Vector2(cx, -cy);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        internal static void Move(RectTransform rt, float cx, float cy, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition = new Vector2(cx, -cy);
            rt.sizeDelta = new Vector2(w, h);
        }

        protected static Image Pic(Transform parent, string key, float cx, float cy, float w, float h, bool keepAspect = false)
        {
            var image = Place(parent, key, cx, cy, w, h).gameObject.AddComponent<Image>();
            image.sprite = UIAssets.LoadSprite(key);
            image.preserveAspect = keepAspect;
            image.raycastTarget = false;
            if (image.sprite == null) image.color = Color.clear;
            return image;
        }

        protected static Image Sliced(Transform parent, string key, Vector4 border, float cx, float cy, float w, float h)
        {
            var image = Place(parent, key, cx, cy, w, h).gameObject.AddComponent<Image>();
            image.sprite = UIAssets.LoadSlicedSprite(key, border);
            image.type = Image.Type.Sliced;
            image.raycastTarget = false;
            if (image.sprite == null) image.color = Color.clear;
            return image;
        }

        protected static Image Block(Transform parent, string name, Color color, float cx, float cy, float w, float h)
        {
            var image = Place(parent, name, cx, cy, w, h).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        protected static Text Write(Transform parent, string value, float cx, float cy, float w, float h, int size,
            Color? color = null, TextAnchor align = TextAnchor.MiddleCenter, bool bold = true, bool outline = false)
        {
            var box = Place(parent, "Text", cx, cy, w, h);
            var text = UIFactory.Label(box, value, size, align, color ?? Color.white);
            if (bold) text.fontStyle = FontStyle.Bold;
            if (outline)
            {
                var line = text.gameObject.AddComponent<Outline>();
                line.effectColor = new Color(0f, 0f, 0f, .85f);
                line.effectDistance = new Vector2(1.4f, -1.4f);
            }
            return text;
        }

        /// <summary>Invisible click area named "Button_&lt;name&gt;".</summary>
        protected static Button Hit(Transform parent, string name, float cx, float cy, float w, float h, Action onClick)
        {
            var button = UIFactory.Button(parent, name, () => onClick(), Color.white, 14);
            Move((RectTransform)button.transform, cx, cy, w, h);
            button.image.color = Color.clear;
            button.transition = Selectable.Transition.None;
            button.GetComponentInChildren<Text>().text = "";
            return button;
        }

        protected static Button ArtButton(Transform parent, string name, string key, float cx, float cy, float w, float h, Action onClick)
        {
            var button = UIFactory.Button(parent, name, () => onClick(), Color.white, 14);
            Move((RectTransform)button.transform, cx, cy, w, h);
            button.image.sprite = UIAssets.LoadSprite(key);
            button.GetComponentInChildren<Text>().text = "";
            return button;
        }

        /// <summary>Wide yellow / blue / grey action button with its caption.</summary>
        protected static Button Wide(Transform parent, string name, string caption, bool gold, float cx, float cy, float w, float h, Action onClick, int size = 28)
        {
            var button = ArtButton(parent, name, gold ? "Bag/wide_gold" : "Bag/wide_blue", cx, cy, w, h, onClick);
            var text = button.GetComponentInChildren<Text>();
            text.text = caption;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.lineSpacing = .8f;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            var line = text.gameObject.AddComponent<Outline>();
            line.effectColor = new Color(.35f, .22f, .08f, .9f);
            line.effectDistance = new Vector2(1.5f, -1.5f);
            return button;
        }

        // ---- header ----

        protected void HeaderBar(string title, float titleWidth = 290f, int titleSize = 32)
        {
            var plate = Pic(Stage, "Bag/title", titleWidth / 2f, 42f, titleWidth, 56f);
            plate.name = "TitlePlate";
            Write(Stage, title, 93f + titleWidth / 2f, 43f, titleWidth, 46f, titleSize, Color.white, TextAnchor.MiddleLeft, true, true);
            var back = ArtButton(Stage, "< Quay lại", "Bag/back", 45f, 43f, 72f, 72f, () => App.UI.Pop());
            back.name = "Button_< Quay lại";
        }

        protected void CurrencyPills()
        {
            _gold = Pill(913f, "Bag/coin", "Gold+", () => App.UI.Push(new GoldExchangeScreen()));
            _gem = Pill(1095f, "Bag/diamond", "Gem+", () => App.Toast("Chưa hỗ trợ nạp Kim cương."));
            Pic(Stage, "Home/notice", 1265f, 14f, 22f, 22f);
        }

        private Text Pill(float x, string icon, string name, Action plus)
        {
            Block(Stage, "Pill", new Color(.05f, .09f, .22f, .45f), x + 90f, 32f, 152f, 30f);
            Pic(Stage, icon, x + 32f, 32f, 40f, 40f, true);
            var value = Write(Stage, "", x + 94f, 32f, 82f, 28f, 22, Color.white, TextAnchor.MiddleCenter, false, true);
            value.resizeTextForBestFit = true;
            value.resizeTextMinSize = 11;
            value.resizeTextMaxSize = 22;
            value.verticalOverflow = VerticalWrapMode.Truncate;
            Pic(Stage, "Home/plus", x + 152f, 32f, 32f, 32f, true);
            Hit(Stage, name, x + 152f, 32f, 44f, 44f, plus);
            return value;
        }

        protected void RefreshCurrency()
        {
            var info = App.State.Player.Info;
            if (_gold != null) _gold.text = Short(info?.Gold ?? 0);
            if (_gem != null) _gem.text = Short(info?.Gem ?? 0);
        }

        protected static string Short(long v) => v < 100000 ? v.ToString() : (v / 1000.0).ToString("0.#") + "K";

        /// <summary>"Loading", or what went wrong with a retry button instead of waiting forever.</summary>
        protected void LoadState(Transform parent, string error, Action retry)
        {
            if (error == null)
            {
                Write(parent, "Đang tải...", 640, 360, 400, 40, 26, Color.white, TextAnchor.MiddleCenter, true, true);
                return;
            }
            Block(parent, "LoadBack", new Color(0f, 0f, 0f, .75f), 640, 360, 640, 210);
            Write(parent, "Không tải được dữ liệu.\n" + error, 640, 325, 600, 100, 22, Color.white,
                TextAnchor.MiddleCenter, true, true);
            Wide(parent, "Thử lại", "Thử lại", true, 640, 420, 188, 56, retry);
        }

        protected int PlayerLevel => App.State.Player.Info?.Level ?? 1;

        // ---- rewards ----

        private static string IconKey(int itemId)
        {
            if (itemId == 1) return "Bag/coin";
            if (itemId == 2) return "Bag/diamond";
            return "Bag/item_" + itemId;
        }

        // Frame colour = Quality column of the original TAB_Item (gold, gem and hero EXP use our ids).
        private static int Quality(int itemId)
        {
            switch (itemId)
            {
                case 1050: return 5;
                case 2:
                case 1001:
                case 8028: return 4;
                case 1201:
                case 1202: return 2;
                default: return 3;
            }
        }

        /// <summary>Item card: quality frame, icon and the count band.</summary>
        protected static RectTransform RewardCell(Transform parent, ItemStack stack, float cx, float cy, float size, bool count = true)
        {
            var cell = Place(parent, "Reward_" + stack.ItemId, cx, cy, size, size);
            var frame = cell.gameObject.AddComponent<Image>();
            frame.sprite = UIAssets.LoadSprite("Bag/quality_" + Quality(stack.ItemId));
            frame.raycastTarget = false;
            var icon = Pic(cell, IconKey(stack.ItemId), size / 2f, size * .48f, size - 16f, size - 18f, true);
            if (icon.sprite == null) Write(cell, "#" + stack.ItemId, size / 2f, size / 2f, size, 24f, 14, Color.white);
            if (!count) return cell;
            var band = Pic(cell, "Sprites/bag_num_bg", size / 2f, size - 16f, size - 10f, size * .28f);
            if (band.sprite == null) band.color = new Color(0f, 0f, 0f, .55f);
            Write(cell, Short(stack.Count), size / 2f, size - 16f, size, 24f, size < 80f ? 14 : 18, Color.white, TextAnchor.MiddleCenter, false, true);
            return cell;
        }

        // ---- popups ----

        private RectTransform OpenPopup(float dim)
        {
            ClosePopup();
            _popup = UIFactory.Panel(Root, "Popup", new Color(0f, 0f, 0f, dim), Vector2.zero, Vector2.one);
            var stage = UIFactory.Rect(_popup, "Stage", new Vector2(.5f, .5f), new Vector2(.5f, .5f));
            stage.sizeDelta = new Vector2(1280, 720);
            stage.localScale = Stage.localScale;
            return stage;
        }

        protected void ClosePopup()
        {
            if (_popup != null) UnityEngine.Object.Destroy(_popup.gameObject);
            _popup = null;
        }

        protected void ShowRules(string body)
        {
            var stage = OpenPopup(.7f);
            Hit(stage, "CloseRules", 640f, 360f, 1280f, 720f, ClosePopup);
            Sliced(stage, "Bag/parchment", new Vector4(49, 48, 47, 42), 640f, 360f, 720f, 440f);
            Write(stage, "Quy tắc", 640f, 180f, 600f, 50f, 32, Brown);
            Write(stage, body, 640f, 385f, 610f, 330f, 21, Brown, TextAnchor.UpperLeft, false);
            Write(stage, "Chạm vào bất cứ đâu để đóng", 640f, 610f, 600f, 36f, 20, Cream, TextAnchor.MiddleCenter, false, true);
        }

        protected void ShowRecords(string title, string body)
        {
            var stage = OpenPopup(.7f);
            Hit(stage, "CloseRules", 640f, 360f, 1280f, 720f, ClosePopup);
            Sliced(stage, "Bag/parchment", new Vector4(49, 48, 47, 42), 640f, 360f, 620f, 320f);
            Write(stage, title, 640f, 245f, 560f, 46f, 28, Brown);
            Write(stage, body, 640f, 380f, 520f, 180f, 22, Brown, TextAnchor.UpperLeft, false);
            Write(stage, "Chạm vào bất cứ đâu để đóng", 640f, 550f, 600f, 36f, 20, Cream, TextAnchor.MiddleCenter, false, true);
        }

        protected void ShowRewards(List<ItemStack> rewards)
        {
            if (rewards == null || rewards.Count == 0)
            {
                App.Toast("Lần này không có vật phẩm nào.");
                return;
            }
            var stage = OpenPopup(.72f);
            Block(stage, "BandGlow", new Color(1f, .86f, .50f, .30f), 640f, 360f, 1900f, 270f);
            Block(stage, "Band", new Color(.99f, .93f, .78f, .96f), 640f, 360f, 1900f, 210f);
            Write(stage, "Your Reward", 640f, 215f, 600f, 70f, 48, new Color(1f, .86f, .35f), TextAnchor.MiddleCenter, true, true);
            float step = 126f, first = 640f - step * (rewards.Count - 1) / 2f;
            for (int i = 0; i < rewards.Count; i++)
            {
                RewardCell(stage, rewards[i], first + step * i, 345f, 108f);
                Write(stage, App.ItemName(rewards[i].ItemId), first + step * i, 428f, 124f, 30f, 16, Brown);
            }
            Write(stage, "Tap anywhere to close", 640f, 560f, 600f, 40f, 24, Color.white, TextAnchor.MiddleCenter, false, true);
            Hit(stage, "CloseReward", 640f, 360f, 1280f, 720f, ClosePopup);
        }

        public override void OnHide() => ClosePopup();

        /// <summary>Formation screen against the config enemy team; the confirm button starts the server fight.</summary>
        protected void PushFormation(string name, List<List<int>> monsters, Action<StageConfig, Action<string>> fight)
        {
            var stage = new StageConfig
            {
                Id = 0,
                Name = name,
                Enemies = AdventureRules.Enemies(App.Config.Adventure, monsters)
                    .Select(u => new StageEnemy { Slot = u.Slot, MonsterId = u.HeroId, Level = u.Level }).ToList(),
            };
            App.UI.Push(new FormationScreen(stage, error => fight(stage, error)));
        }
    }

    /// <summary>World map with the six islands (original UIAdventureMap).</summary>
    public sealed class AdventureMapScreen : AdventureBaseScreen
    {
        private GameObject _baratieMark;

        protected override void Build(RectTransform root)
        {
            var behind = UIFactory.Rect(root, "Behind", new Vector2(.5f, .5f), new Vector2(.5f, .5f));
            var behindImage = behind.gameObject.AddComponent<RawImage>();
            behindImage.color = new Color(.55f, .55f, .55f);
            behindImage.raycastTarget = false;
            var cover = behind.gameObject.AddComponent<AspectRatioFitter>();
            cover.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            cover.aspectRatio = 16f / 9f;

            BuildStage(root);
            var map = Place(Stage, "MapTable", 640, 360, 1280, 720).gameObject.AddComponent<RawImage>();
            map.raycastTarget = false;
            var view = AdventureMapView.Open(map);
            behindImage.texture = view.Picture;
            var shade = Place(Stage, "Vignette", 640, 360, 1280, 720).gameObject.AddComponent<RawImage>();
            shade.texture = Vignette();
            shade.raycastTarget = false;

            // Name plates fade in one after another (times from the original UIAdventureMap animation).
            var t = App.Config.Adventure;
            var sky = Island(view, 1.25f, "SkyIsland", "Đảo Trên Trời", 283, 265, 307, 155, 235, 187, PlayerLevel >= 30,
                () => Locked("Đảo Trên Trời", 30));
            var impel = Island(view, 1.333f, "ImpelDown", "Ngục Impel\nDown", 631, 308, 621, 210, 215, 160,
                AdventureRules.IsOpen(t, AdventureIds.ImpelDown, PlayerLevel), OpenImpel);
            var wano = Island(view, 1.5f, "Wano", "Hoa Quốc", 1062, 262, 1036, 151, 217, 178, false,
                () => App.Toast("Yêu cầu mở khóa: Cấp 105 và Cấp Thế giới 110"));
            var water = Island(view, 1.167f, "Water7", "Water 7", 206, 598, 200, 478, 205, 200, PlayerLevel >= 25,
                () => Locked("Water 7", 25));
            var baratie = Island(view, 1.417f, "Baratie", "Baratie", 677, 602, 682, 455, 272, 240,
                AdventureRules.IsOpen(t, AdventureIds.Baratie, PlayerLevel), OpenBaratie);
            var egghead = Island(view, 1f, "Egghead", "Egghead", 1086, 574, 1080, 455, 215, 215, PlayerLevel >= 78,
                () => Locked("Egghead", 78));

            Unlock(sky, "Mở khóa ở Lv.30", 283, 317, PlayerLevel >= 30);
            Write(wano, "Yêu cầu mở khóa: Cấp 105\nvà Cấp Thế giới 110", 1068, 314, 290, 52, 18,
                new Color(1f, .88f, .45f), TextAnchor.MiddleCenter, false, true);
            Unlock(water, "Mở khóa ở Lv.25", 206, 649, PlayerLevel >= 25);
            Unlock(baratie, "Mở khóa ở Lv." + AdventureRules.OpenLevel(t, AdventureIds.Baratie), 677, 649,
                AdventureRules.IsOpen(t, AdventureIds.Baratie, PlayerLevel));
            Unlock(impel, "Mở khóa ở Lv." + AdventureRules.OpenLevel(t, AdventureIds.ImpelDown), 631, 355,
                AdventureRules.IsOpen(t, AdventureIds.ImpelDown, PlayerLevel));
            Unlock(egghead, "Mở khóa ở Lv.78", 1086, 624, PlayerLevel >= 78);

            _baratieMark = Pic(baratie, "Home/notice", 777, 577, 26, 26).gameObject;
            _baratieMark.SetActive(false);
            HeaderBar("Phiêu lưu");

            if (AdventureRules.IsOpen(t, AdventureIds.Baratie, PlayerLevel))
                App.Api.BaratieInfo(r => { if (!r.Ok) App.Toast(r.Message); });
        }

        public override void Refresh()
        {
            if (_baratieMark == null) return;
            var info = App.State.Baratie;
            _baratieMark.SetActive(info != null && info.Dishes.Any(d => d.Open && d.Attempts != null && d.Attempts.FreeLeft > 0));
        }

        private static Texture2D _vignette;

        // Darkened screen edges, standing in for the original edge effect.
        private static Texture2D Vignette()
        {
            if (_vignette != null) return _vignette;
            const int width = 64, height = 36;
            _vignette = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var from = new Vector2(x / (width - 1f) * 2f - 1f, y / (height - 1f) * 2f - 1f);
                    float edge = Mathf.InverseLerp(.75f, 1.35f, from.magnitude);
                    _vignette.SetPixel(x, y, new Color(0f, 0f, 0f, edge * .6f));
                }
            _vignette.Apply();
            return _vignette;
        }

        /// <summary>Click areas and name plate of one island; returns the layer that fades in with the plate.</summary>
        private Transform Island(AdventureMapView view, float shownAt, string id, string label, float px, float py,
            float ax, float ay, float aw, float ah, bool open, Action go)
        {
            Hit(Stage, "Island_" + id, ax, ay, aw, ah, go);
            var layer = UIFactory.Rect(Stage, "Label_" + id, Vector2.zero, Vector2.one);
            layer.offsetMin = layer.offsetMax = Vector2.zero;
            view.Reveal(layer.gameObject.AddComponent<CanvasGroup>(), shownAt, shownAt + .333f);
            var plate = Pic(layer, "Sprites/island_plate", px, py, 218, 56);
            if (!open) plate.color = new Color(.66f, .68f, .68f, .92f);
            var text = Write(layer, label, px, py, 210, 70, 24, open ? Color.white : new Color(.80f, .80f, .80f),
                TextAnchor.MiddleCenter, true, true);
            text.lineSpacing = .82f;
            Hit(layer, "Plate_" + id, px, py, 218, 56, go);
            return layer;
        }

        private static void Unlock(Transform layer, string value, float cx, float cy, bool open)
        {
            if (!open) Write(layer, value, cx, cy, 240, 24, 14, new Color(1f, .93f, .70f), TextAnchor.MiddleCenter, false, true);
        }

        private void Locked(string name, int level)
        {
            App.Toast(PlayerLevel < level ? $"{name}: Mở khóa ở Lv.{level}" : $"{name} chưa có trong bản này.");
        }

        private void OpenBaratie()
        {
            int need = AdventureRules.OpenLevel(App.Config.Adventure, AdventureIds.Baratie);
            if (PlayerLevel < need) App.Toast($"Baratie: Mở khóa ở Lv.{need}");
            else App.UI.Push(new BaratieScreen());
        }

        private void OpenImpel()
        {
            int need = AdventureRules.OpenLevel(App.Config.Adventure, AdventureIds.ImpelDown);
            if (PlayerLevel < need) App.Toast($"Ngục Impel Down: Mở khóa ở Lv.{need}");
            else App.UI.Push(new ImpelDownScreen());
        }
    }

    /// <summary>Daily dishes in Sanji's kitchen (original UIAdventureDaily).</summary>
    public sealed class BaratieScreen : AdventureBaseScreen
    {
        private static readonly string[] Names = { "", "Sukiyaki", "Smoothie việt quất", "Mì Ý", "Thỏ Tuyết", "Trà đen đóng hộp", "Bánh hạt sen" };
        private static readonly float[] CardY = { 152f, 245f, 338f, 430f, 523f, 616f };
        private static readonly Vector2[] Slots =
        {
            new Vector2(344, 484), new Vector2(499, 484), new Vector2(657, 488),
            new Vector2(311, 541), new Vector2(457, 548), new Vector2(607, 553),
            new Vector2(270, 611), new Vector2(423, 618), new Vector2(579, 627),
        };

        private RectTransform _dynamic, _menu, _counter, _detail;
        private BaratieMotion _motion;
        private string _error;
        private int _selected;
        private bool _busy;

        private static string Name(int type) => type > 0 && type < Names.Length ? Names[type] : "Món " + type;

        protected override void Build(RectTransform root)
        {
            BuildStage(root);
            Pic(Stage, "Baratie/kitchen", 640, 360, 1920, 750);
            var sanji = Pic(Stage, "Baratie/sanji", 485, 348, 430, 606, true);
            _motion = Stage.gameObject.AddComponent<BaratieMotion>();
            _motion.Sanji(sanji.rectTransform);
            Pic(Stage, "Baratie/counter", 640, 606, 1920, 262);
            _dynamic = UIFactory.Rect(Stage, "Dynamic", Vector2.zero, Vector2.one);
            HeaderBar("Baratie", 260);
            ArtButton(Stage, "BaratieRules", "Home/notice", 236, 43, 24, 24, () => ShowRules(
                "1. Mỗi ngục luyện cung cấp 2 lần thử thách miễn phí mỗi ngày.\n\n" +
                "2. Các lần thử bổ sung có sẵn để mua bằng cách nâng cấp cấp độ VIP của bạn."));
            CurrencyPills();
            Load();
        }

        private void Load()
        {
            _error = null;
            App.Api.BaratieInfo(r =>
            {
                if (r.Ok) return;
                _error = r.Message;
                if (Root == null) return;
                App.Toast(r.Message);
                Refresh();
            });
        }

        private RectTransform Layer(string name)
        {
            var layer = UIFactory.Rect(_dynamic, name, Vector2.zero, Vector2.one);
            layer.offsetMin = layer.offsetMax = Vector2.zero;
            return layer;
        }

        public override void Refresh()
        {
            RefreshCurrency();
            if (_dynamic == null) return;
            UIFactory.ClearChildren(_dynamic);
            var info = App.State.Baratie;
            if (info == null || info.Dishes.Count == 0)
            {
                LoadState(_dynamic, _error, () => { Load(); Refresh(); });
                return;
            }

            var table = App.Config.Adventure;
            var dishes = info.Dishes.OrderBy(d => table.Dishes.TryGetValue(d.Type, out var spec) ? spec.Sort : d.Type).ToList();
            var dish = dishes.FirstOrDefault(d => d.Type == _selected) ?? dishes[0];
            _selected = dish.Type;

            _motion.Redraw();
            _counter = Layer("Counter");
            _menu = Layer("Menu");
            _detail = Layer("Detail");
            Counter(dish);
            Menu(dishes);
            Detail(dish);
            _motion.Dishes(_counter);
            _motion.Panel(_menu, -286f);
            _motion.Panel(_detail, 265f);

            if (dishes.Any(d => d.Open && d.Level >= 1 && d.Attempts.FreeLeft > 0))
            {
                ArtButton(_dynamic, "Đột kích Nhanh", "Baratie/cup", 710, 525, 86, 86, SweepFree);
                Write(_dynamic, "Đột kích\nNhanh", 710, 566, 150, 56, 20, Color.white, TextAnchor.MiddleCenter, true, true).lineSpacing = .8f;
            }
        }

        private void Menu(List<BaratieDishState> dishes)
        {
            Sliced(_menu, "Baratie/list", Vector4.zero, 162, 380, 236, 570);
            for (int i = 0; i < dishes.Count && i < CardY.Length; i++)
            {
                var dish = dishes[i];
                bool selected = dish.Type == _selected;
                float x = 162, y = CardY[i];
                if (selected) Pic(_menu, "Baratie/card_selected", x + 9, y - 11, 270, 120);
                else Pic(_menu, "Baratie/card", x, y, 226, 88);
                var food = Pic(_menu, "Baratie/food_" + dish.Type, x - 57, y - 12, 80, 66, true);
                if (!dish.Open) food.color = new Color(.45f, .45f, .45f, 1f);
                var name = Write(_menu, Name(dish.Type), x + 42, y - 22, 134, 30, 20, selected ? Orange : Brown,
                    TextAnchor.MiddleCenter, true, selected);
                name.resizeTextForBestFit = true;
                name.resizeTextMinSize = 13;
                name.resizeTextMaxSize = 20;
                name.verticalOverflow = VerticalWrapMode.Truncate;
                if (dish.Open) Write(_menu, "Lv." + dish.Level, x - 57, y + 23, 90, 26, 19, Brown);
                var rewards = dish.Rewards ?? new List<ItemStack>();
                for (int k = 0; k < rewards.Count && k < 2; k++)
                    RewardCell(_menu, rewards[k], x + 18 + 43 * k, y + 15, 40, false);
                if (!dish.Open)
                    Write(_menu, "Mở khóa ở Lv." + dish.NeedPlayerLv, x - 42, y + 25, 140, 22, 13, new Color(.92f, .25f, .22f), TextAnchor.MiddleLeft);
                else if (dish.Attempts.FreeLeft > 0)
                    Pic(_menu, "Home/notice", x + 93, y - 38, 20, 20);
                var captured = dish;
                Hit(_menu, "Dish_" + dish.Type, x, y, 226, 88, () => Select(captured));
            }
        }

        private void Select(BaratieDishState dish)
        {
            if (!dish.Open)
            {
                App.Toast("Mở khóa ở Lv." + dish.NeedPlayerLv);
                return;
            }
            _selected = dish.Type;
            Refresh();
        }

        private static bool CanUpgrade(BaratieDishState d) =>
            d.Open && d.Level < d.MaxLevel && (d.Attempts.FreeLeft > 0 || d.Attempts.BuysLeft > 0);

        private void Counter(BaratieDishState dish)
        {
            var table = App.Config.Adventure;
            table.Dishes.TryGetValue(dish.Type, out var spec);
            for (int i = 0; i < Slots.Length; i++)
            {
                var p = Slots[i];
                if (i < dish.Level)
                {
                    Pic(_counter, "Baratie/food_" + dish.Type, p.x, p.y, 96, 80, true);
                    var row = spec == null ? null : AdventureRules.Level(spec, i + 1);
                    var first = row == null ? null : AdventureRules.Rewards(table, row.ResDrop).FirstOrDefault();
                    if (first == null) continue;
                    var bubble = Place(_counter, "Bubble", p.x + 53, p.y - 28, 70, 70);
                    Pic(bubble, "Baratie/bubble", 35, 35, 70, 70, true);
                    var icon = Pic(bubble, first.ItemId == 1 ? "Bag/coin" : first.ItemId == 2 ? "Bag/diamond" : "Bag/item_" + first.ItemId,
                        34, 34, 40, 40, true);
                    icon.name = "BubbleIcon";
                    _motion.Bubble(bubble);
                }
                else if (i == dish.Level)
                {
                    Pic(_counter, "Baratie/cloche", p.x, p.y, 104, 92, true);
                    if (!CanUpgrade(dish)) Pic(_counter, "Baratie/lock", p.x, p.y - 80, 96, 109, true);
                    Hit(_counter, "Cloche", p.x, p.y, 104, 92, () => Upgrade(dish));
                }
            }
        }

        private void Detail(BaratieDishState dish)
        {
            var table = App.Config.Adventure;
            table.Dishes.TryGetValue(dish.Type, out var spec);
            Sliced(_detail, "Baratie/panel", new Vector4(0, 115, 0, 292), 1014, 354, 505, 690);
            Write(_detail, "Thông tin\nmón ăn", 1023, 86, 300, 80, 28, Cream, TextAnchor.MiddleCenter, true, true).lineSpacing = .85f;

            Pic(_detail, "Baratie/food_" + dish.Type, 905, 192, 125, 104, true);
            Write(_detail, Name(dish.Type), 1055, 155, 140, 52, 22, Color.white, TextAnchor.MiddleLeft, true, true).lineSpacing = .8f;
            Write(_detail, "Lv." + dish.Level, 1180, 155, 70, 34, 24, Color.white, TextAnchor.MiddleRight, true, true);
            Write(_detail, dish.Level > 0 ? $"Lv.{dish.Level} {Name(dish.Type)}" : "Nâng cấp nguyên liệu để mở khóa phần thưởng",
                1096, 214, 226, 62, 18, new Color(.82f, .82f, .86f), TextAnchor.UpperLeft, false);

            if (dish.NextFightValue > 0)
                Write(_detail, $"Bấm <color=#FFC83C>{dish.NextFightValue}</color> sức mạnh để thu thập nguyên liệu tốt hơn",
                    1022, 315, 440, 56, 19, Cream, TextAnchor.MiddleCenter, false);

            Pic(_detail, "Baratie/divider", 1023, 370, 420, 20);
            Block(_detail, "TitleBack", new Color(.27f, .26f, .33f, 1f), 1023, 370, 190, 28);
            Write(_detail, "Ưu đãi ẩm thực", 1023, 370, 260, 32, 23, Cream);

            var rewards = dish.Rewards ?? new List<ItemStack>();
            if (rewards.Count == 0) Write(_detail, "Chưa có vật phẩm", 1023, 441, 300, 30, 18, new Color(.8f, .8f, .82f), TextAnchor.MiddleCenter, false);
            float first = 1023 - 50f * (rewards.Count - 1);
            for (int i = 0; i < rewards.Count; i++) RewardCell(_detail, rewards[i], first + 100f * i, 441, 86);

            var a = dish.Attempts;
            Write(_detail, $"Số lần còn lại hôm nay:<color=#73E659>{a.FreeLeft + a.BuysLeft}</color>", 972, 535, 300, 30, 19,
                Color.white, TextAnchor.MiddleLeft, false);

            bool canUpgrade = CanUpgrade(dish), canSweep = dish.Level >= 1;
            float upgradeX = canSweep ? 920 : 1022;
            string caption = dish.Level >= dish.MaxLevel ? "Đã tối đa" : canUpgrade ? "Nâng cấp\nNguyên liệu" : "Chưa khả\ndụng";
            var upgrade = Wide(_detail, "Nâng cấp", caption, true, upgradeX, 587, 188, 56, () => Upgrade(dish), 23);
            if (!canUpgrade)
            {
                upgrade.image.sprite = null;
                upgrade.image.color = new Color(.62f, .63f, .65f);
            }
            if (a.FreeLeft == 0 && a.BuysLeft > 0 && canUpgrade) Price(a.NextPrice, upgradeX, 630);
            if (!canSweep) return;
            Wide(_detail, "Ăn tối", "Ăn tối", true, 1127, 587, 188, 56, () => Sweep(dish), 28);
            if (a.FreeLeft == 0 && a.BuysLeft > 0) Price(a.NextPrice, 1127, 630);
        }

        private void Price(long price, float cx, float cy)
        {
            Pic(_detail, "Bag/diamond", cx - 22, cy, 28, 28, true);
            Write(_detail, price.ToString(), cx + 24, cy, 60, 28, 20, Color.white, TextAnchor.MiddleLeft, true, true);
        }

        private bool Check(BaratieDishState dish)
        {
            if (_busy) return false;
            if (!dish.Open) App.Toast("Mở khóa ở Lv." + dish.NeedPlayerLv);
            else if (dish.Attempts.FreeLeft <= 0 && dish.Attempts.BuysLeft <= 0) App.Toast("Hôm nay đã hết lượt.");
            else if (dish.Attempts.FreeLeft <= 0 && (App.State.Player.Info?.Gem ?? 0) < dish.Attempts.NextPrice) App.Toast("Không đủ Kim cương.");
            else return true;
            return false;
        }

        private void Upgrade(BaratieDishState dish)
        {
            if (dish.Level >= dish.MaxLevel)
            {
                App.Toast("Món ăn đã đạt cấp tối đa.");
                return;
            }
            if (!Check(dish)) return;
            var spec = App.Config.Adventure.Dishes[dish.Type];
            var row = AdventureRules.Level(spec, dish.Level + 1);
            if (row == null) return;
            int type = dish.Type;
            PushFormation($"{Name(type)} Lv.{row.Difficulty}", row.U_Monster, (stage, error) =>
                App.StartAdventureFight(done => App.Api.BaratieFight(type, done), stage,
                    () => App.UI.PopTo<BaratieScreen>(), error));
        }

        private void Sweep(BaratieDishState dish)
        {
            if (!Check(dish)) return;
            _busy = true;
            App.Api.BaratieSweep(dish.Type, r =>
            {
                _busy = false;
                if (Root == null) return;
                if (!r.Ok) App.Toast(r.Message);
                else ShowRewards(r.As<BaratieSweepResp>().Rewards);
            });
        }

        private void SweepFree()
        {
            if (_busy) return;
            _busy = true;
            App.Api.BaratieSweepFree(r =>
            {
                _busy = false;
                if (Root == null) return;
                if (!r.Ok) App.Toast(r.Message);
                else ShowRewards(r.As<BaratieSweepFreeResp>().Rewards);
            });
        }
    }

    /// <summary>Impel Down tower: current floor and its enemies, records, rewards, raid and challenge (original UITower).</summary>
    public sealed class ImpelDownScreen : AdventureBaseScreen
    {
        private RectTransform _floors, _side;
        private AdventureLineup _lineup;
        private int _lineupFloor = -1, _rankFloor = -1;
        private TowerRankResp _rank;
        private bool _busy;
        private string _error;

        protected override void Build(RectTransform root)
        {
            BuildStage(root);
            Block(Stage, "Dark", new Color(.05f, .06f, .09f), 640, 360, 1920, 1080);
            _floors = UIFactory.Rect(Stage, "Floors", Vector2.zero, Vector2.one);
            _lineup = AdventureLineup.Create(Stage);
            _side = UIFactory.Rect(Stage, "Side", Vector2.zero, Vector2.one);

            HeaderBar("Địa Ngục Quái Vật Hoang Dã", 520, 26);
            CurrencyPills();
            ArtButton(Stage, "TowerRules", "Home/notice", 478, 43, 24, 24, () => ShowRules(
                "1. Dọn sạch Ngục Impel Down lần đầu tiên để nhận Đá Nâng Cấp. Cứ mỗi 10 tầng, bạn sẽ nhận thêm phần thưởng hoàn thành 1.\n\n" +
                "2. Thử thách đầu tiên trên mỗi tầng sẽ không tốn bất kỳ lần thử nào. Hoàn thành một tầng để mở khóa Raid, nhận 2 lần thử Raid miễn phí mỗi ngày.\n\n" +
                "3. Số lần tham gia raid miễn phí được làm mới mỗi ngày lúc 00:00.\n\n" +
                "4. Bạn cũng có thể mua thêm lượt thử bằng kim cương, tối đa 3 lần mỗi ngày."));
            ArtButton(Stage, "TowerVersion", "Tower/war", 82, 130, 89, 89, () => App.Toast("Chưa có phiên bản thử thách trong bản này."));
            Write(Stage, "Phiên bản thử thách\nNgục Impel Down", 105, 188, 210, 46, 17, Color.white, TextAnchor.MiddleCenter, true, true);
            Load();
        }

        private void Load()
        {
            _error = null;
            App.Api.TowerInfo(r =>
            {
                if (r.Ok) return;
                _error = r.Message;
                if (Root == null) return;
                App.Toast(r.Message);
                Refresh();
            });
        }

        public override void Refresh()
        {
            if (_floors == null) return;
            RefreshCurrency();
            if (_lineup != null) _lineup.SetVisible(true);
            UIFactory.ClearChildren(_floors);
            UIFactory.ClearChildren(_side);
            var tower = App.State.Tower;
            if (tower == null)
            {
                LoadState(_side, _error, () => { Load(); Refresh(); });
                return;
            }

            var table = App.Config.Adventure;
            int floor = tower.Next?.Floor ?? tower.Floor;
            FloorRows(floor, tower);
            var spec = AdventureRules.Floor(table, floor);
            if (_lineupFloor != floor && spec != null)
            {
                _lineupFloor = floor;
                _lineup.Show(App, AdventureRules.Enemies(table, spec.U_Monster));
            }
            _lineup.DrawTags(_side);
            Side(tower, floor);
            RequestRank(floor);
        }

        private void FloorRows(int floor, TowerState tower)
        {
            // Three stacked cells: the previous floor above, the current one, the next one below.
            Row(floor + 1, 713, floor, tower, .45f);
            Row(floor - 1, 85, floor, tower, .55f);
            Row(floor, 399, floor, tower, 1f);
        }

        private void Row(int number, float cy, int current, TowerState tower, float light)
        {
            if (number > tower.MaxFloor) return;
            var image = Pic(_floors, "Tower/floor_bg", 640, cy, 1920, 314);
            image.color = new Color(light, light, light, 1f);
            if (number < 1) return; // empty cell above floor 1
            float plateY = number == current ? 272 : number > current ? 573 : 40;
            Pic(_floors, "Tower/floor_plate", 473, plateY, 149, 33);
            Write(_floors, "F" + number, 473, plateY, 150, 34, 22, Color.white, TextAnchor.MiddleCenter, true, true);
            if (number > current) Pic(_floors, "Tower/chains", 473, 650, 518, 99);
        }

        private void Side(TowerState tower, int floor)
        {
            Block(_side, "Shade1", new Color(0f, 0f, 0f, .38f), 1273, 360, 847, 1080);
            Block(_side, "Shade2", new Color(0f, 0f, 0f, .45f), 1355, 360, 590, 1080);

            Write(_side, "F" + floor, 925, 80, 200, 70, 52, new Color(.45f, .80f, 1f), TextAnchor.MiddleCenter, true, true);
            Write(_side, "<color=#8FD4FF>Xóa bản ghi lại</color>", 1190, 95, 170, 30, 19, Color.white, TextAnchor.MiddleRight, false, true);
            Hit(_side, "Records", 1190, 95, 170, 36, () => ShowRank(floor));

            Write(_side, "Công suất khuyến nghị", 1002, 140, 300, 30, 20, Cream, TextAnchor.MiddleLeft);
            long recommend = tower.Next?.FightValueRecommend ?? 0;
            Write(_side, tower.Next == null ? "Đã vượt hết các tầng" : recommend.ToString(), 1002, 180, 300, 40, 28, Orange, TextAnchor.MiddleLeft, true, true);

            Write(_side, "Clearance Info", 1002, 229, 300, 30, 20, Cream, TextAnchor.MiddleLeft);
            var rank = _rank != null && _rank.Floor == floor ? _rank : null;
            Write(_side, "Thanh lý nhanh nhất <color=#FFA032>" + (rank?.Fastest?.Name ?? "—") + "</color>", 1052, 269, 400, 28, 18,
                Color.white, TextAnchor.MiddleLeft, false);
            Write(_side, "Công suất Tối thiểu <color=#FFA032>" + (rank?.LowestPower?.Name ?? "—") + "</color>", 1052, 306, 400, 28, 18,
                Color.white, TextAnchor.MiddleLeft, false);

            Write(_side, "Phần thưởng thách thức", 1002, 372, 300, 30, 20, Cream, TextAnchor.MiddleLeft);
            // The first clear pays the first-clear drop and the normal drop together.
            int firstCount = tower.Next != null ? tower.Next.FirstRewards.Count : 0;
            var rewards = tower.Next != null ? tower.Next.FirstRewards.Concat(tower.Next.RaidRewards).ToList() : tower.RaidRewards;
            float step = Mathf.Min(96f, 384f / Mathf.Max(1, rewards.Count));
            for (int i = 0; i < rewards.Count; i++)
            {
                float x = 853 + step / 2f + step * i - 4f;
                RewardCell(_side, rewards[i], x, 443, step - 8f);
                if (i >= firstCount) continue;
                Block(_side, "FirstTag", new Color(.22f, .65f, .25f, .95f), x - 6, 443 - step / 2f + 11f, step - 18f, 20);
                Write(_side, "First Clear", x - 6, 443 - step / 2f + 11f, step - 6f, 20, 13, Color.white);
            }

            var raids = tower.Raids;
            if (raids != null)
                Write(_side, $"Số lần thử miễn phí : <color=#73E659>{raids.FreeLeft}</color>", 875, 600, 280, 28, 18, Color.white,
                    TextAnchor.MiddleCenter, false, true);
            if (tower.Floor == 0)
                Write(_side, "Thử thách thành công để mở khóa raid", 1115, 605, 270, 48, 16, new Color(1f, .75f, .55f), TextAnchor.MiddleCenter, false, true);

            var raid = ArtButton(_side, "Raid", "Tower/clean", 875, 660, 86, 86, Raid);
            if (tower.Floor == 0) raid.image.color = new Color(.55f, .55f, .55f);
            bool paid = raids != null && raids.FreeLeft == 0 && raids.BuysLeft > 0;
            if (paid)
            {
                Pic(_side, "Bag/diamond", 852, 698, 28, 28, true);
                Write(_side, raids.NextPrice.ToString(), 899, 698, 60, 28, 20, Color.white, TextAnchor.MiddleLeft, true, true);
            }
            else Write(_side, "Raid Miễn Phí", 875, 698, 170, 28, 19, Color.white, TextAnchor.MiddleCenter, true, true);

            var challenge = Wide(_side, "Challenge", "Challenge", true, 1078, 662, 198, 58, Challenge, 28);
            if (tower.Next == null) challenge.image.color = new Color(.55f, .55f, .55f);
        }

        private void RequestRank(int floor)
        {
            if (_rankFloor == floor) return;
            _rankFloor = floor;
            App.Api.TowerRank(floor, r =>
            {
                if (Root == null || !r.Ok) return;
                _rank = r.As<TowerRankResp>();
                if (Root.gameObject.activeInHierarchy) Refresh();
            });
        }

        private void ShowRank(int floor)
        {
            var rank = _rank != null && _rank.Floor == floor ? _rank : null;
            string Line(string title, TowerRecord record) => record == null
                ? $"{title}: chưa có ai vượt qua"
                : $"{title}: {record.Name}\n    Công suất {record.Power}, {record.Rounds} vòng";
            ShowRecords("Bản ghi tầng F" + floor, Line("Thanh lý nhanh nhất", rank?.Fastest) + "\n\n" + Line("Công suất tối thiểu", rank?.LowestPower));
        }

        private void Challenge()
        {
            var tower = App.State.Tower;
            if (tower == null || _busy) return;
            if (tower.Next == null)
            {
                App.Toast("Bạn đã vượt hết các tầng.");
                return;
            }
            var spec = AdventureRules.Floor(App.Config.Adventure, tower.Next.Floor);
            if (spec == null) return;
            _lineup.SetVisible(false);
            PushFormation("Impel Down F" + spec.Level, spec.U_Monster, (stage, error) =>
                App.StartAdventureFight(done => App.Api.TowerFight(done), stage, () => App.UI.PopTo<ImpelDownScreen>(), error));
        }

        private void Raid()
        {
            var tower = App.State.Tower;
            if (tower == null || _busy) return;
            var raids = tower.Raids;
            if (tower.Floor == 0) App.Toast("Thử thách thành công để mở khóa raid");
            else if (raids.FreeLeft <= 0 && raids.BuysLeft <= 0) App.Toast("Hôm nay đã hết lượt raid.");
            else if (raids.FreeLeft <= 0 && (App.State.Player.Info?.Gem ?? 0) < raids.NextPrice) App.Toast("Không đủ Kim cương.");
            else
            {
                _busy = true;
                App.Api.TowerRaid(r =>
                {
                    _busy = false;
                    if (Root == null) return;
                    if (!r.Ok) App.Toast(r.Message);
                    else ShowRewards(r.As<TowerRaidResp>().Rewards);
                });
            }
        }

        public override void Tick()
        {
            base.Tick();
            if (_lineup != null) _lineup.SetVisible(true);
        }

        public override void OnHide()
        {
            base.OnHide();
            if (_lineup != null) _lineup.SetVisible(false);
        }
    }

    /// <summary>The floor's enemy team as 3D models filmed into a transparent texture (2D art when a hero has no model).</summary>
    internal sealed class AdventureLineup : MonoBehaviour
    {
        private const int StageLayer = 29;
        private const float ModelYaw = 115f;
        private static readonly Vector3 Origin = new Vector3(0f, -900f, 0f);
        private static readonly float[] SlotX = { 140f, 300f, 465f, 630f, 790f };

        // The picture on the stage: x 40..890, y 170..545 (stage pixels, y down).
        private const float Left = 40f, Top = 170f, Width = 850f, Height = 375f, FeetY = 515f;
        private const float PixelsPerUnit = 118f;

        private GameObject _world;
        private Camera _camera;
        private RenderTexture _texture;
        private Material _material;
        private RectTransform _flat;
        private readonly List<HeroModelRigHandle> _rigs = new List<HeroModelRigHandle>();
        private readonly List<(float x, int level, int race, string element)> _tags = new List<(float, int, int, string)>();

        private struct HeroModelRigHandle
        {
            public GameObject Root;
        }

        public static AdventureLineup Create(RectTransform stage)
        {
            var rect = AdventureBaseScreen.Place(stage, "Lineup", Left + Width / 2f, Top + Height / 2f, Width, Height);
            var lineup = rect.gameObject.AddComponent<AdventureLineup>();
            lineup.Setup(rect);
            return lineup;
        }

        private void Setup(RectTransform rect)
        {
            var view = rect.gameObject.AddComponent<RawImage>();
            view.raycastTarget = false;
            var shader = Resources.Load<Shader>("UI/HeroList/HeroStage");
            if (shader != null)
            {
                view.material = _material = new Material(shader);
                _material.SetFloat("_Split", 0f);
            }
            _flat = UIFactory.Rect(rect, "FlatArt", Vector2.zero, Vector2.one);

            _world = new GameObject("Adventure Lineup World");
            _world.transform.position = Origin;
            var cameraObject = new GameObject("Adventure Lineup Camera");
            cameraObject.transform.SetParent(_world.transform, false);
            _camera = cameraObject.AddComponent<Camera>();
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = Color.clear;
            _camera.cullingMask = 1 << StageLayer;
            _camera.orthographic = true;
            _camera.orthographicSize = Height / PixelsPerUnit / 2f;
            _camera.nearClipPlane = .1f;
            _camera.farClipPlane = 80f;
            _camera.allowHDR = false;
            _camera.depth = -20f;
            // Feet (world y 0) sit at stage y FeetY.
            float feetFromCentre = (FeetY - (Top + Height / 2f)) / PixelsPerUnit;
            cameraObject.transform.localPosition = new Vector3(0f, feetFromCentre, -20f);
            _texture = new RenderTexture((int)Width * 2, (int)Height * 2, 24, RenderTextureFormat.ARGB32) { name = "AdventureLineup", antiAliasing = 4 };
            _camera.targetTexture = _texture;
            view.texture = _texture;
        }

        public void Show(GameApp app, List<GameProto.Core.Battle.BattleUnitSpec> units)
        {
            foreach (var rig in _rigs)
                if (rig.Root != null)
                {
                    rig.Root.SetActive(false);
                    Destroy(rig.Root);
                }
            _rigs.Clear();
            _tags.Clear();
            UIFactory.ClearChildren(_flat);

            // Centre smaller teams on the five places.
            int count = Mathf.Min(units.Count, SlotX.Length);
            float shift = (SlotX.Length - count) * 81f;
            for (int i = 0; i < count; i++)
            {
                var unit = units[i];
                float x = SlotX[i] + shift;
                app.Config.Heroes.TryGetValue(unit.HeroId, out var hero);
                _tags.Add((x, unit.Level, hero?.HeroRace ?? 0, hero?.Element));
                var rig = string.IsNullOrEmpty(hero?.ModelKey) ? null : Game.Client.Battle.HeroModelLoader.Instantiate(hero.ModelKey);
                if (rig == null)
                {
                    var art = AdventureBaseScreen.Place(_flat, "Art", x - Left, FeetY - Top - 115f, 160f, 230f).gameObject.AddComponent<RawImage>();
                    art.texture = UIAssets.HeroArt(hero, unit.HeroId);
                    art.raycastTarget = false;
                    if (art.texture == null) art.color = Color.clear;
                    continue;
                }
                var model = rig.Root.transform;
                model.SetParent(_world.transform, false);
                model.localPosition = new Vector3((x - (Left + Width / 2f)) / PixelsPerUnit, 0f, 0f);
                model.localRotation = Quaternion.Euler(0f, ModelYaw, 0f);
                rig.SetLook(0f, 1f);
                rig.Play(Game.Client.Battle.HeroModelRig.Idle, 0f);
                foreach (var child in model.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = StageLayer;
                _rigs.Add(new HeroModelRigHandle { Root = rig.Root });
            }
        }

        /// <summary>"Lv N" and faction icon under every enemy.</summary>
        public void DrawTags(RectTransform parent)
        {
            foreach (var tag in _tags)
            {
                var icon = AdventureBaseScreen.Place(parent, "Race", tag.x - 34f, FeetY - 8f, 36f, 36f).gameObject.AddComponent<Image>();
                icon.sprite = UIAssets.RaceSprite(tag.race, tag.element);
                icon.preserveAspect = true;
                icon.raycastTarget = false;
                if (icon.sprite == null) icon.color = Color.clear;
                var box = AdventureBaseScreen.Place(parent, "Level", tag.x + 18f, FeetY - 8f, 70f, 28f);
                var text = UIFactory.Label(box, "Lv " + tag.level, 20, TextAnchor.MiddleCenter, Color.white);
                text.fontStyle = FontStyle.Bold;
                text.gameObject.AddComponent<Outline>().effectColor = Color.black;
            }
        }

        public void SetVisible(bool visible)
        {
            if (_world != null && _world.activeSelf != visible) _world.SetActive(visible);
        }

        private void LateUpdate()
        {
            // Props spawned by animation states must also be on the stage layer.
            foreach (var rig in _rigs)
                if (rig.Root != null)
                    foreach (var child in rig.Root.GetComponentsInChildren<Transform>(true))
                        child.gameObject.layer = StageLayer;
        }

        private void OnDestroy()
        {
            if (_world != null) Destroy(_world);
            if (_camera != null) _camera.targetTexture = null;
            if (_texture != null)
            {
                _texture.Release();
                Destroy(_texture);
            }
            if (_material != null) Destroy(_material);
        }
    }
}
