using System.Linq;
using Game.Client.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Client.UI
{
    public sealed class AvatarProfileScreen : UIScreen
    {
        private static readonly Color Glass = new Color(.09f, .11f, .21f, .58f);
        private readonly HubWorldVisibility _harbor;
        private Text _name, _level, _power, _identity, _gold, _gem;
        private RectTransform _cards;
        private RawImage _fallbackHero;
        private GameObject _settings;
        private CanvasGroup _fade;
        private float _openedAt;

        internal AvatarProfileScreen(HubWorldVisibility harbor) => _harbor = harbor;

        protected override Color Background => Color.clear;

        public override void OnHide()
        {
            if (_harbor != null) _harbor.CloseProfile();
        }

        protected override void Build(RectTransform root)
        {
            _openedAt = Time.unscaledTime;
            _fade = root.gameObject.AddComponent<CanvasGroup>();
            _fade.alpha = .08f;
            if (_harbor == null)
            {
                UIAssets.PlaceBg(root, "profile_bg");
                _fallbackHero = UIAssets.PlaceTexture(root, "Showcase", UIAssets.DecorSplash(1001),
                    new Vector2(.49f, -.10f), new Vector2(.89f, .87f));
            }

            UIFactory.Panel(root, "ProfileShade", Glass, Vector2.zero, new Vector2(.325f, 1f));
            var title = VoyageArt.Button(root, "‹  Thông tin cá nhân", "title", () => App.UI.Pop(), 30)
                .At(0f, .891f, .304f, .984f);
            title.image.preserveAspect = false;
            _gold = Currency(root, "Beli", .712f, .85f);
            _gem = Currency(root, "Kim cương", .86f, .993f);

            var avatar = UIFactory.Panel(root, "Avatar", Glass, new Vector2(.009f, .607f), new Vector2(.115f, .877f));
            Art(avatar, "Home/avatar", .10f, .36f, .90f, .96f);
            Art(avatar, "Home/profile", .10f, .36f, .90f, .96f);
            Art(avatar, "Home/level", .13f, .73f, .36f, .94f);
            _level = VoyageArt.Label(avatar, "1", 13).At(.13f, .73f, .36f, .94f);
            Art(avatar, "Home/power", .15f, .18f, .35f, .34f);
            _power = VoyageArt.Label(avatar, "0", 20, TextAnchor.MiddleLeft, UIFactory.Gold).At(.36f, .17f, .91f, .34f);

            _name = VoyageArt.Label(root, "Thuyền trưởng", 25, TextAnchor.MiddleLeft).At(.122f, .837f, .312f, .894f);
            VoyageArt.Label(root, "Không có tiêu đề", 17, TextAnchor.MiddleLeft).At(.134f, .769f, .31f, .812f);
            VoyageArt.Label(root, "Bang hội   —", 18, TextAnchor.MiddleLeft).At(.122f, .701f, .308f, .752f);
            _identity = VoyageArt.Label(root, "Mã   —", 18, TextAnchor.MiddleLeft).At(.122f, .654f, .281f, .705f);
            IconButton(root, "Sao chép mã", "Profile/copy", CopyId, showLabel: false).At(.283f, .652f, .316f, .704f);
            VoyageArt.Label(root, "Máy chủ", 18, TextAnchor.MiddleLeft).At(.122f, .604f, .202f, .657f);
            var host = System.Uri.TryCreate(ClientSettings.ServerUrl, System.UriKind.Absolute, out var server) ? server.Host : "—";
            VoyageArt.Label(root, host, 17, TextAnchor.MiddleLeft).At(.204f, .604f, .316f, .657f);

            VoyageArt.Label(root, "Hiển thị Anh hùng", 23).At(.012f, .522f, .312f, .588f);
            _cards = UIFactory.Rect(root, "FeaturedHeroes", new Vector2(.012f, .021f), new Vector2(.313f, .508f));
            PlaceShortcut(root, "Trao đổi gói", "Home/rewards", .175f,
                () => App.Toast("Nhập mã quà tặng tại máy chủ sự kiện"));
            PlaceShortcut(root, "Cài đặt", "Profile/settings", .052f, () => _settings.SetActive(true));

            var settings = UIFactory.Panel(root, "Settings", new Color(.05f, .07f, .13f, .94f),
                new Vector2(.34f, .32f), new Vector2(.66f, .68f));
            VoyageArt.Label(settings, "Cài đặt", 27).At(.05f, .67f, .95f, .95f);
            UIFactory.Button(settings, "Đăng xuất", App.Logout, UIFactory.DangerColor, 19).At(.12f, .35f, .88f, .59f);
            UIFactory.Button(settings, "Đóng", () => settings.gameObject.SetActive(false), UIAssets.NavyBar, 18)
                .At(.12f, .10f, .88f, .31f);
            _settings = settings.gameObject;
            _settings.SetActive(false);
        }

        public override void Tick()
        {
            if (_fade.alpha < 1f)
                _fade.alpha = Mathf.SmoothStep(.08f, 1f, Mathf.Clamp01((Time.unscaledTime - _openedAt) / .37f));
        }

        public override void Refresh()
        {
            var player = App.State.Player.Info;
            if (player != null)
            {
                _name.text = player.Name;
                _level.text = player.Level.ToString();
                _identity.text = $"Mã   {player.Id}";
                _power.text = App.State.Formation.Slots.Sum(s => App.State.Heroes.Get(s.HeroUid)?.Power ?? 0).ToString("N0");
                _gold.text = player.Gold >= 1000 ? $"{player.Gold / 1000.0:0.#}K" : player.Gold.ToString();
                _gem.text = $"{player.Gem:N0}";
            }

            UIFactory.ClearChildren(_cards);
            var owned = App.State.Heroes.All.OrderByDescending(hero => hero.Power).Take(6).ToList();
            for (int i = 0; i < owned.Count; i++)
            {
                var hero = owned[i];
                App.Config.Heroes.TryGetValue(hero.HeroId, out var spec);
                AddCard(i, hero.HeroId, hero.Level, hero.Star, spec?.Rarity ?? 4, spec?.HeroRace ?? 0, spec?.Element);
            }
            if (_fallbackHero != null && owned.Count > 0)
            {
                App.Config.Heroes.TryGetValue(owned[0].HeroId, out var lead);
                _fallbackHero.texture = UIAssets.HeroArt(lead, owned[0].HeroId);
                _fallbackHero.enabled = _fallbackHero.texture != null;
            }
            if (App.HubPreviewWorld != null)
                for (int i = 0; i < 5; i++)
                    AddCard(i, 1001 + i % 4, 1, 1, i == 0 ? 5 : 4, 0, "Iron");
        }

        private void AddCard(int index, int heroId, int level, int stars, int rarity, int heroRace, string element)
        {
            float left = index % 3 * .348f;
            float top = 1f - index / 3 * .515f;
            var card = UIAssets.SpritePanel(_cards, $"Featured {index + 1}", UIAssets.CardFramePath(rarity),
                new Vector2(left, top - .48f), new Vector2(left + .305f, top), Vector4.zero);
            App.Config.Heroes.TryGetValue(heroId, out var spec);
            UIAssets.PlaceSprite(card.transform, "Portrait", UIAssets.HeroBust(spec, heroId),
                new Vector2(.045f, .055f), new Vector2(.955f, .96f));
            UIAssets.PlaceSprite(card.transform, "Faction", UIAssets.RaceSprite(heroRace, element),
                new Vector2(.05f, .79f), new Vector2(.31f, .98f));
            Art(card.transform, UIAssets.RarityBadgePath(rarity), .46f, .80f, .96f, .98f);
            VoyageArt.Label(card.transform, level.ToString(), 17, TextAnchor.LowerRight).At(.51f, .19f, .95f, .40f);
            VoyageArt.Label(card.transform, UIFactory.Stars(stars), 16, color: UIFactory.Gold).At(.04f, .035f, .965f, .21f);
        }

        private Text Currency(Transform root, string label, float min, float max)
        {
            var bar = UIFactory.Panel(root, label, Glass, new Vector2(min, .939f), new Vector2(max, .986f));
            Art(bar, label == "Beli" ? "Home/beli" : "Home/gem", 0f, 0f, .21f, 1f);
            IconButton(bar, "+", "Home/plus", () =>
            {
                if (App.HubPreviewWorld != null) return;
                if (label == "Beli") App.UI.Push(new GoldExchangeScreen());
                else App.UI.Push(new TopUpScreen());
            }, showLabel: false).At(.80f, 0f, 1f, 1f);
            return VoyageArt.Label(bar, "—", 20).At(.20f, 0f, .81f, 1f);
        }

        private void CopyId()
        {
            if (App.State.Player.Info == null) return;
            GUIUtility.systemCopyBuffer = App.State.Player.Info.Id.ToString();
            App.Toast("Đã sao chép mã người chơi");
        }

        private static void PlaceShortcut(Transform root, string title, string key, float y, UnityAction click)
            => IconButton(root, title, key, click, showLabel: true).At(.924f, y, .991f, y + .112f);

        private static Button IconButton(Transform parent, string title, string key, UnityAction click, bool showLabel)
        {
            var button = UIFactory.Button(parent, title, click, Color.clear, 16);
            var label = button.GetComponentInChildren<Text>();
            label.enabled = showLabel;
            label.fontStyle = FontStyle.Bold;
            label.gameObject.AddComponent<Outline>().effectColor = Glass;
            label.At(-.05f, 0f, 1.05f, .36f);
            Art(button.transform, key, .12f, showLabel ? .30f : 0f, .88f, 1f);
            label.transform.SetAsLastSibling();
            return button;
        }

        private static void Art(Transform root, string key, float x0, float y0, float x1, float y1)
        {
            var sprite = UIAssets.LoadSprite(key);
            if (sprite != null) UIAssets.PlaceSprite(root, key, sprite, new Vector2(x0, y0), new Vector2(x1, y1));
        }
    }
}
