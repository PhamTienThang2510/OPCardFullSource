using System.Collections.Generic;
using System.Linq;
using Game.Client.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// Title screen: painted sky/sea background, game logo, notice and clear-cache buttons,
    /// server bar with a server picker, and "tap to play". A name is asked only on first login.
    /// </summary>
    public sealed class LoginScreen : UIScreen
    {
        public const string GameTitle = "OP CARD";
        public const string GameSubtitle = "AUTO BATTLE";
        public const string TapLabel = "Tap to play";

        private const string Notice =
            "<b>Chào mừng thuyền trưởng!</b>\n\n" +
            "• Chiến dịch: vượt ải để nhận vàng, EXP và trang bị.\n" +
            "• Triệu hồi: dùng kim cương để chiêu mộ tướng mới.\n" +
            "• Thể lực hồi dần theo thời gian.\n\n" +
            "Chúc bạn chơi vui vẻ!";

        private static readonly Color Online = new Color(0.35f, 0.95f, 0.35f);
        private static readonly Color Offline = new Color(0.95f, 0.35f, 0.3f);
        private static readonly Color TapColor = new Color(1f, 0.92f, 0.68f);

        private string _serverUrl;
        private bool _busy;
        private Text _tap, _status, _serverId, _serverName;
        private Image _dot;
        private RectTransform _namePopup, _serverPopup, _noticePopup, _clearPopup;
        private InputField _nameInput, _urlInput;
        private Button _nameOk;

        protected override Color Background => Color.black;

        protected override void Build(RectTransform root)
        {
            _serverUrl = ClientSettings.ServerUrl;

            // Background (uses extracted login_bg if available, falling back to LoginArt).
            UIAssets.PlaceBg(root, "login_bg");

            // Tapping anywhere that is not another control starts the game.
            var tapArea = UIFactory.Button(root, TapLabel, OnPlay, new Color(0, 0, 0, 0));
            UIFactory.Stretch((RectTransform)tapArea.transform);
            tapArea.transition = Selectable.Transition.None;
            _tap = tapArea.GetComponentInChildren<Text>();
            _tap.fontSize = 38;
            _tap.fontStyle = FontStyle.Bold;
            _tap.color = TapColor;
            _tap.horizontalOverflow = HorizontalWrapMode.Overflow;
            _tap.rectTransform.anchorMin = new Vector2(0.38f, 0.14f);
            _tap.rectTransform.anchorMax = new Vector2(0.62f, 0.23f);
            _tap.rectTransform.offsetMin = _tap.rectTransform.offsetMax = Vector2.zero;
            Glow(_tap, new Color(1f, 0.55f, 0.25f, 0.4f));
            Arrow(root, 0.31f, 0.40f, 0.185f, false);
            Arrow(root, 0.60f, 0.69f, 0.185f, true);

            BuildLogo(root);
            CornerButton(root, UIAssets.LoadSprite("Sprites/btn_broom") ?? LoginArt.Broom, "Xóa", 0.94f, () => _clearPopup.gameObject.SetActive(true));
            CornerButton(root, UIAssets.LoadSprite("Sprites/btn_megaphone") ?? LoginArt.Megaphone, "Thông Báo", 0.824f, () => _noticePopup.gameObject.SetActive(true));
            BuildServerBar(root);

            var version = UIFactory.Label(root, Application.version, 24, TextAnchor.MiddleLeft).At(0.022f, 0.06f, 0.3f, 0.125f);
            version.fontStyle = FontStyle.Bold;
            var vo = version.gameObject.AddComponent<Outline>();
            vo.effectColor = new Color(0.05f, 0.1f, 0.25f, 1f);
            vo.effectDistance = new Vector2(2, -2);
            _status = UIFactory.Label(root, "", 22, TextAnchor.MiddleCenter, Offline).At(0.2f, 0.03f, 0.8f, 0.1f);
            _status.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.8f);

            BuildPopups(root);
            RefreshServer();
        }

        // ------------------------------------------------------------------ layout

        private static void BuildLogo(RectTransform root)
        {
            var logoTex = UIAssets.LoadTexture("Sprites/game_logo");
            if (logoTex != null)
            {
                UIAssets.PlaceTexture(root, "Logo", logoTex, new Vector2(0.015f, 0.77f), new Vector2(0.33f, 0.98f));
                return;
            }
            var logo = UIFactory.Rect(root, "Logo", new Vector2(0.02f, 0.78f), new Vector2(0.32f, 0.975f));
            var glow = UIFactory.Rect(logo, "Glow", new Vector2(-0.1f, -0.25f), new Vector2(1.1f, 1.25f));
            var gi = glow.gameObject.AddComponent<Image>();
            gi.sprite = LoginArt.Glow;
            gi.color = new Color(0.45f, 0.75f, 1f, 0.4f);
            gi.raycastTarget = false;

            var title = UIFactory.Label(logo, GameTitle, 66, TextAnchor.MiddleCenter, Color.white);
            title.fontStyle = FontStyle.Bold;
            title.horizontalOverflow = HorizontalWrapMode.Overflow;
            title.rectTransform.anchorMin = new Vector2(0f, 0.32f);
            var tOutline = title.gameObject.AddComponent<Outline>();
            tOutline.effectColor = new Color(0.1f, 0.35f, 0.8f, 1f);
            tOutline.effectDistance = new Vector2(3, -3);
            title.gameObject.AddComponent<Shadow>().effectColor = new Color(0.55f, 0.85f, 1f, 0.9f);

            var ribbon = UIFactory.Panel(logo, "Ribbon", new Color(0.04f, 0.12f, 0.36f, 0.6f), new Vector2(0.14f, 0.06f), new Vector2(0.86f, 0.3f));
            ribbon.GetComponent<Image>().raycastTarget = false;
            UIFactory.Panel(ribbon, "LineTop", Color.white, new Vector2(0, 0.93f), Vector2.one).GetComponent<Image>().raycastTarget = false;
            UIFactory.Panel(ribbon, "LineBottom", Color.white, Vector2.zero, new Vector2(1, 0.07f)).GetComponent<Image>().raycastTarget = false;
            var sub = UIFactory.Label(ribbon, GameSubtitle, 22, TextAnchor.MiddleCenter, Color.white);
            sub.fontStyle = FontStyle.Bold;
            sub.horizontalOverflow = HorizontalWrapMode.Overflow;
            sub.gameObject.AddComponent<Outline>().effectColor = new Color(0.1f, 0.35f, 0.8f, 0.9f);
        }

        /// <summary>A round dark icon button with a caption under it, centred at (0.94, <paramref name="y"/>).</summary>
        private static void CornerButton(RectTransform root, Sprite icon, string label, float y, UnityEngine.Events.UnityAction onClick)
        {
            var circle = UIFactory.Rect(root, "Corner_" + label, new Vector2(0.94f, y), new Vector2(0.94f, y));
            circle.sizeDelta = new Vector2(58, 58);
            var halo = UIFactory.Rect(circle, "Halo", new Vector2(-0.25f, -0.25f), new Vector2(1.25f, 1.25f)).gameObject.AddComponent<Image>();
            halo.sprite = LoginArt.Glow;
            halo.color = new Color(0f, 0.05f, 0.2f, 0.5f);
            halo.raycastTarget = false;
            var img = circle.gameObject.AddComponent<Image>();
            img.sprite = LoginArt.Circle;
            img.color = new Color(0.1f, 0.14f, 0.24f, 0.92f);
            var btn = circle.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);
            var ring = UIFactory.Rect(circle, "Ring", Vector2.zero, Vector2.one).gameObject.AddComponent<Image>();
            ring.sprite = LoginArt.Ring;
            ring.color = new Color(0.55f, 0.62f, 0.75f, 0.7f);
            ring.raycastTarget = false;
            var glyph = UIFactory.Rect(circle, "Icon", new Vector2(0.17f, 0.17f), new Vector2(0.83f, 0.83f)).gameObject.AddComponent<Image>();
            glyph.sprite = icon;
            glyph.color = new Color(0.93f, 0.95f, 1f);
            glyph.raycastTarget = false;

            var text = UIFactory.Label(root, label, 22, TextAnchor.MiddleCenter);
            text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(0.94f, y - 0.048f);
            text.rectTransform.sizeDelta = new Vector2(200, 30);
            text.fontStyle = FontStyle.Bold;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            var o = text.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.02f, 0.06f, 0.2f, 1f);
            o.effectDistance = new Vector2(2, -2);
        }

        private void BuildServerBar(RectTransform root)
        {
            var barImg = UIAssets.SpritePanel(root, "ServerBar", "Sprites/server_bar", new Vector2(0.245f, 0.236f), new Vector2(0.755f, 0.298f), new Vector4(24, 10, 24, 10));
            var bar = barImg.rectTransform;

            var dot = UIFactory.Rect(bar, "Dot", new Vector2(0.086f, 0.5f), new Vector2(0.086f, 0.5f));
            dot.sizeDelta = new Vector2(22, 22);
            _dot = dot.gameObject.AddComponent<Image>();
            _dot.sprite = UIAssets.LoadSprite("Sprites/dot_green") ?? LoginArt.Circle;
            _dot.raycastTarget = false;

            _serverId = UIFactory.Label(bar, "", 28).At(0.11f, 0f, 0.3f, 1f);
            _serverName = UIFactory.Label(bar, "", 28, TextAnchor.MiddleCenter).At(0.3f, 0f, 0.7f, 1f);
            _serverName.horizontalOverflow = HorizontalWrapMode.Overflow;

            var linkColor = new Color(0.96f, 0.9f, 0.62f);
            var change = UIFactory.Button(bar, "Chuyển Máy Chủ", OpenServerPicker, new Color(0, 0, 0, 0), 26).At(0.68f, 0f, 1f, 1f);
            var ct = change.GetComponentInChildren<Text>();
            ct.color = linkColor;
            ct.fontStyle = FontStyle.Bold;
            ct.horizontalOverflow = HorizontalWrapMode.Overflow;
            var underline = UIFactory.Panel(change.transform, "Underline", linkColor, new Vector2(0.06f, 0.12f), new Vector2(0.94f, 0.15f));
            underline.GetComponent<Image>().raycastTarget = false;
        }

        private static void Glow(Text t, Color color)
        {
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = color;
            o.effectDistance = new Vector2(3, -3);
            var o2 = t.gameObject.AddComponent<Outline>();
            o2.effectColor = new Color(color.r, color.g, color.b, color.a * 0.5f);
            o2.effectDistance = new Vector2(5, -5);
            t.gameObject.AddComponent<Shadow>().effectColor = new Color(0.5f, 0.2f, 0f, 0.4f);
        }

        /// <summary>
        /// A line fading in toward the tap label between <paramref name="xMin"/> and <paramref name="xMax"/>,
        /// with a small fletched arrow head at the inner end.
        /// </summary>
        private static void Arrow(RectTransform root, float xMin, float xMax, float y, bool pointsLeft)
        {
            var color = new Color(1f, 0.93f, 0.7f, 0.95f);
            var holder = UIFactory.Rect(root, "Arrow", new Vector2(xMin, y), new Vector2(xMax, y));
            holder.sizeDelta = new Vector2(0, 26);
            if (pointsLeft) holder.localScale = new Vector3(-1, 1, 1);

            var line = UIFactory.Rect(holder, "Line", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f));
            line.sizeDelta = new Vector2(-4, 2.5f);
            line.anchoredPosition = new Vector2(-2, 0);
            AddImage(line, color).sprite = LoginArt.FadeLine;

            // Fletching: two short slanted ticks a little back from the head.
            for (int i = 0; i < 2; i++)
            {
                var f = UIFactory.Rect(holder, "Fletch", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f));
                f.sizeDelta = new Vector2(2.5f, 16);
                f.anchoredPosition = new Vector2(-34 + i * 7, 0);
                f.localRotation = Quaternion.Euler(0, 0, 30);
                AddImage(f, color);
            }
            // Head: a chevron made of two bars.
            foreach (var sign in new[] { 1, -1 })
            {
                var bar = UIFactory.Rect(holder, "Head", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f));
                bar.pivot = new Vector2(1f, 0.5f);
                bar.sizeDelta = new Vector2(14, 3);
                bar.anchoredPosition = Vector2.zero;
                bar.localRotation = Quaternion.Euler(0, 0, 40 * sign);
                AddImage(bar, color);
            }
        }

        private static Image AddImage(RectTransform rt, Color color)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        // ------------------------------------------------------------------ popups

        private void BuildPopups(RectTransform root)
        {
            // Character name (first login only).
            var card = Popup(root, "Tạo nhân vật", out _namePopup, 0.36f);
            UIFactory.Label(card, "Tên nhân vật", 22).At(0.08f, 0.56f, 0.92f, 0.7f);
            _nameInput = UIFactory.Input(card, "", "Nhập tên...").At(0.08f, 0.36f, 0.92f, 0.56f);
            _nameInput.characterLimit = 24;
            _nameOk = UIFactory.Button(card, "Đăng nhập", OnConfirmName).At(0.3f, 0.07f, 0.7f, 0.27f);

            // Server picker.
            card = Popup(root, "Chọn máy chủ", out _serverPopup, 0.5f);
            var def = ClientSettings.DefaultServerUrl(Application.absoluteURL);
            UIFactory.Button(card, "S1   " + ServerName(def), () => SelectServer(def), UIFactory.CardColor).At(0.06f, 0.6f, 0.94f, 0.76f);
            UIFactory.Label(card, "Hoặc nhập địa chỉ máy chủ", 20).At(0.06f, 0.46f, 0.94f, 0.58f);
            _urlInput = UIFactory.Input(card, "", "ws://host:port/ws").At(0.06f, 0.31f, 0.94f, 0.46f);
            UIFactory.Button(card, "Xác nhận", () => SelectServer(_urlInput.text.Trim())).At(0.3f, 0.06f, 0.7f, 0.22f);

            // Notice board.
            card = Popup(root, "Thông Báo", out _noticePopup, 0.6f);
            UIFactory.Label(card, Notice, 22, TextAnchor.UpperLeft).At(0.06f, 0.06f, 0.94f, 0.8f);

            // Clear local cache.
            card = Popup(root, "Xóa dữ liệu", out _clearPopup, 0.38f);
            UIFactory.Label(card, "Xóa máy chủ đã chọn và tên nhân vật lưu trên máy?\n<size=18>Tài khoản gắn với thiết bị vẫn được giữ.</size>",
                22, TextAnchor.MiddleCenter).At(0.06f, 0.34f, 0.94f, 0.76f);
            UIFactory.Button(card, "Xóa", OnClearCache, UIFactory.DangerColor).At(0.15f, 0.07f, 0.47f, 0.27f);
            UIFactory.Button(card, "Hủy", () => _clearPopup.gameObject.SetActive(false), UIFactory.CardColor).At(0.53f, 0.07f, 0.85f, 0.27f);
        }

        /// <summary>A dimmed modal with a titled card; starts hidden. Returns the card to fill.</summary>
        private static RectTransform Popup(RectTransform root, string title, out RectTransform overlay, float height)
        {
            var o = UIFactory.Panel(root, "Popup_" + title, new Color(0, 0, 0, 0.6f), Vector2.zero, Vector2.one);
            var card = UIFactory.Panel(o, "Card", UIFactory.PanelColor, new Vector2(0.3f, 0.5f - height / 2), new Vector2(0.7f, 0.5f + height / 2));
            var head = UIFactory.Panel(card, "Head", new Color(0.06f, 0.07f, 0.1f, 1f), new Vector2(0, 1f - 0.08f / height), Vector2.one);
            UIFactory.Label(head, title, 28, TextAnchor.MiddleCenter, UIFactory.Gold);
            UIFactory.Button(head, "X", () => o.gameObject.SetActive(false), UIFactory.DangerColor).At(0.88f, 0.1f, 0.99f, 0.9f);
            o.gameObject.SetActive(false);
            overlay = o;
            return card;
        }

        // ------------------------------------------------------------------ behaviour

        public override void Tick()
        {
            var c = TapColor;
            c.a = _busy ? 0.4f : 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * 3f);
            _tap.color = c;
        }

        private void RefreshServer()
        {
            bool isDefault = _serverUrl == ClientSettings.DefaultServerUrl(Application.absoluteURL);
            _serverId.text = isDefault ? "S1" : "--";
            _serverName.text = ServerName(_serverUrl);
            _dot.color = Online;
        }

        private static string ServerName(string url)
        {
            if (url == ClientSettings.DefaultServerUrl(Application.absoluteURL)) return "Máy chủ chính";
            return System.Uri.TryCreate(url, System.UriKind.Absolute, out var u) ? u.Authority : url;
        }

        private void OpenServerPicker()
        {
            if (_busy) return;
            _urlInput.text = _serverUrl;
            _serverPopup.gameObject.SetActive(true);
        }

        private void SelectServer(string url)
        {
            if (string.IsNullOrEmpty(url)) return;
            _serverUrl = url;
            ClientSettings.ServerUrl = url;
            _serverPopup.gameObject.SetActive(false);
            _status.text = "";
            RefreshServer();
        }

        private void OnClearCache()
        {
            ClientSettings.ClearCache();
            _serverUrl = ClientSettings.ServerUrl;
            _clearPopup.gameObject.SetActive(false);
            _status.text = "";
            RefreshServer();
            App.Toast("Đã xóa dữ liệu lưu trên máy");
        }

        private void OnPlay()
        {
            if (_busy) return;
            var name = ClientSettings.PlayerName;
            if (string.IsNullOrEmpty(name))
            {
                _nameInput.text = "";
                _namePopup.gameObject.SetActive(true);
                return;
            }
            Login(name);
        }

        private void OnConfirmName()
        {
            if (_busy) return;
            var name = _nameInput.text.Trim();
            if (name.Length == 0) { _status.text = "Nhập tên nhân vật"; return; }
            Login(name);
        }

        private void Login(string playerName)
        {
            _busy = true;
            _status.color = Color.white;
            _status.text = "Đang kết nối...";
            UIFactory.SetButton(_nameOk, null, false);
            App.ConnectAndLogin(_serverUrl, playerName, r =>
            {
                if (Root == null) return;
                _busy = false;
                UIFactory.SetButton(_nameOk, null, true);
                if (r.Ok)
                {
                    App.UI.Replace(new LoadingScreen(() => App.UI.Replace(new MainHubScreen())));
                    return;
                }
                _dot.color = Offline;
                _status.color = Offline;
                _status.text = "Không đăng nhập được: " + r.Message;
            });
        }
    }

    /// <summary>03_Loading: SSR+ splash with green progress bar and percentage.</summary>
    public sealed class LoadingScreen : UIScreen
    {
        private readonly System.Action _onComplete;
        private RectTransform _fill;
        private Text _pct;
        private float _progress;
        private bool _done;

        public LoadingScreen(System.Action onComplete) { _onComplete = onComplete; }

        protected override Color Background => Color.black;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "loading_bg");
            UIAssets.PlaceTexture(root, "HeroSplash", UIAssets.HeroSplash(1004), new Vector2(0.18f, 0.05f), new Vector2(0.95f, 0.98f));

            var tag = UIFactory.Label(root, "SSR+  * * * * *", 28, TextAnchor.MiddleLeft, new Color(1f, 0.42f, 0.25f)).At(0.03f, 0.56f, 0.45f, 0.63f);
            tag.fontStyle = FontStyle.Bold;
            var name = UIFactory.Label(root, "TITAN CAPTAIN", 44, TextAnchor.MiddleLeft, Color.white).At(0.03f, 0.47f, 0.55f, 0.57f);
            name.fontStyle = FontStyle.BoldAndItalic;
            var roleBar = UIFactory.Panel(root, "Role", new Color(0.85f, 0.28f, 0.16f, 0.9f), new Vector2(0.03f, 0.41f), new Vector2(0.32f, 0.46f));
            UIFactory.Label(roleBar, "DMG Boost / Imprison / Shield", 18, TextAnchor.MiddleCenter, Color.white);

            var track = UIFactory.Panel(root, "Track", new Color(0.08f, 0.1f, 0.14f, 0.9f), new Vector2(0.05f, 0.06f), new Vector2(0.88f, 0.085f));
            _fill = UIFactory.Panel(track, "Fill", new Color(0.38f, 0.92f, 0.28f, 1f), Vector2.zero, new Vector2(0.02f, 1f));
            _pct = UIFactory.Label(root, "0%", 24, TextAnchor.MiddleCenter, Color.white).At(0.89f, 0.03f, 0.98f, 0.11f);
            _pct.fontStyle = FontStyle.Bold;
        }

        public override void Tick()
        {
            if (_done) return;
            _progress = Mathf.Clamp01(_progress + Time.unscaledDeltaTime * 2.4f);
            if (_fill != null) _fill.anchorMax = new Vector2(Mathf.Max(0.02f, _progress), 1f);
            if (_pct != null) _pct.text = $"{Mathf.RoundToInt(_progress * 100)}%";
            if (_progress >= 1f)
            {
                _done = true;
                _onComplete?.Invoke();
            }
        }
    }

    /// <summary>05_Home: Main hub matching the One Piece city layout with real backgrounds, hero showcase, and full navigation.</summary>
    public sealed class MainHubScreen : UIScreen
    {
        private Text _playerLine, _currencies, _clock, _questText, _stageSub, _teamPower;
        private RawImage _showcase;
        private Button _fightBtn;
        private int _showcaseIdx;
        private float _nextTimerUpdate;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "home_bg");

            // Center hero showcase (clickable to cycle owned heroes).
            _showcase = UIAssets.PlaceTexture(root, "HeroShowcase", UIAssets.HeroSplash(1002), new Vector2(0.20f, 0.06f), new Vector2(0.70f, 0.94f));
            var cycleBtn = UIFactory.Button(root, "<>", CycleShowcase, new Color(0, 0, 0, 0.35f), 18).At(0.36f, 0.38f, 0.41f, 0.44f);
            cycleBtn.GetComponentInChildren<Text>().color = Color.white;

            // Top-left player profile bar (click avatar to open Profile).
            var profPanel = UIFactory.Panel(root, "ProfilePanel", UIAssets.NavyBar, new Vector2(0.01f, 0.85f), new Vector2(0.25f, 0.98f));
            var avaBtn = UIFactory.Button(profPanel, "", () => App.UI.Push(new AvatarProfileScreen()), new Color(0.18f, 0.25f, 0.4f, 1f), 14).At(0.03f, 0.08f, 0.28f, 0.92f);
            UIAssets.PlaceTexture(avaBtn.transform, "AvaTex", UIAssets.HeroPortrait(1001), new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));
            _playerLine = UIFactory.Label(profPanel, "", 19, TextAnchor.UpperLeft, Color.white).At(0.31f, 0.38f, 0.97f, 0.92f);
            _teamPower = UIFactory.Label(profPanel, "", 18, TextAnchor.LowerLeft, new Color(1f, 0.48f, 0.3f)).At(0.31f, 0.08f, 0.97f, 0.42f);

            // Top-left quick promo icons: Tiền Đầu, Nạp Tiền.
            TopIcon(root, "Tiền Đầu", new Vector2(0.26f, 0.87f), new Vector2(0.325f, 0.98f), new Color(0.75f, 0.35f, 0.7f), () => App.UI.Push(new TopUpScreen()));
            TopIcon(root, "Nạp Tiền", new Vector2(0.33f, 0.87f), new Vector2(0.395f, 0.98f), new Color(0.9f, 0.55f, 0.2f), () => App.UI.Push(new TopUpScreen()));

            // Top-right currencies & clock.
            var curBar = UIFactory.Panel(root, "CurrencyBar", UIAssets.NavyBar, new Vector2(0.60f, 0.90f), new Vector2(0.99f, 0.98f));
            _currencies = UIFactory.Label(curBar, "", 19, TextAnchor.MiddleRight, Color.white).At(0.02f, 0.05f, 0.98f, 0.95f);
            _clock = UIFactory.Label(root, "", 15, TextAnchor.MiddleRight, new Color(0.88f, 0.92f, 1f)).At(0.78f, 0.855f, 0.985f, 0.895f);

            // Left quest card + side icons + 3D2Y banner + chat bar.
            var quest = UIFactory.Panel(root, "QuestCard", new Color(0.10f, 0.14f, 0.24f, 0.88f), new Vector2(0.01f, 0.73f), new Vector2(0.23f, 0.835f));
            _questText = UIFactory.Label(quest, "<b>Dùng thử người mới</b>\n<size=15>Vượt ải Chiến dịch để nhận thưởng</size>", 16, TextAnchor.MiddleLeft, Color.white).At(0.05f, 0.1f, 0.75f, 0.9f);
            UIFactory.Button(quest, "Go >>", () => App.UI.Push(new CampaignMapScreen()), UIAssets.GoldBtn, 16).At(0.76f, 0.15f, 0.97f, 0.85f);

            SideCircleBtn(root, "Mua sắm", new Vector2(0.015f, 0.62f), () => App.UI.Push(new ShopScreen()));
            SideCircleBtn(root, "Hồ sơ", new Vector2(0.085f, 0.62f), () => App.UI.Push(new AvatarProfileScreen()));
            SideCircleBtn(root, "Đăng xuất", new Vector2(0.015f, 0.51f), () => App.Logout());

            var banner = UIFactory.Panel(root, "Banner3D2Y", new Color(0.28f, 0.36f, 0.72f, 0.92f), new Vector2(0.01f, 0.18f), new Vector2(0.25f, 0.29f));
            UIFactory.Label(banner, "<b>3D2Y</b>  <size=16>Sự kiện đặc biệt</size>", 22, TextAnchor.MiddleCenter, UIFactory.Gold);
            var chat = UIFactory.Panel(root, "ChatBar", new Color(0.05f, 0.08f, 0.15f, 0.82f), new Vector2(0.01f, 0.12f), new Vector2(0.32f, 0.17f));
            UIFactory.Label(chat, "<color=#7FD4FF>[Thế giới]</color> Chào mừng Thuyền trưởng ra khơi!", 15, TextAnchor.MiddleLeft, Color.white).At(0.03f, 0f, 0.97f, 1f);

            // Right upper shortcut icons.
            TopIcon(root, "Cửa Hàng", new Vector2(0.925f, 0.74f), new Vector2(0.99f, 0.85f), new Color(0.88f, 0.45f, 0.25f), () => App.UI.Push(new ShopScreen()));
            TopIcon(root, "Sự Kiện", new Vector2(0.85f, 0.74f), new Vector2(0.915f, 0.85f), new Color(0.35f, 0.62f, 0.92f), () => App.UI.Push(new TopUpScreen()));
            TopIcon(root, "Thưởng", new Vector2(0.775f, 0.74f), new Vector2(0.84f, 0.85f), new Color(0.65f, 0.42f, 0.88f), () => App.Toast("Đã nhận thưởng điểm danh hôm nay!"));
            TopIcon(root, "Quỹ", new Vector2(0.70f, 0.74f), new Vector2(0.765f, 0.85f), new Color(0.92f, 0.72f, 0.22f), () => App.UI.Push(new TopUpScreen()));

            // Right big mode cards: Arena, Adventure, Set Sail (Campaign) + direct Fight button for UiLoopTests.
            SpriteModeButton(root, "Sprites/icon_arena", "Arena", new Vector2(0.60f, 0.43f), new Vector2(0.77f, 0.65f), () => App.UI.Push(new ArenaScreen()));
            SpriteModeButton(root, "Sprites/icon_adventure", "Adventure", new Vector2(0.55f, 0.20f), new Vector2(0.74f, 0.43f), () => App.UI.Push(new AdventureMapScreen()));

            var sailBtn = UIFactory.Button(root, "", () => App.UI.Push(new CampaignMapScreen()), new Color(0.16f, 0.42f, 0.68f, 0.94f), 22).At(0.77f, 0.25f, 0.98f, 0.56f);
            UIFactory.Label(sailBtn.transform, "<b>Set Sail</b>\n<size=18>Chiến dịch</size>", 30, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.05f, 0.35f, 0.95f, 0.92f);
            _stageSub = UIFactory.Label(sailBtn.transform, "", 17, TextAnchor.MiddleCenter, Color.white).At(0.05f, 0.06f, 0.95f, 0.34f);

            // Direct "Chiến đấu" quick launch button right below Set Sail (also satisfies UiLoopTests).
            _fightBtn = UIAssets.SpriteButton(root, "Chiến đấu", OnQuickFight, "Sprites/btn_gold", new Vector4(12, 8, 12, 8), UIAssets.GoldBtn, 20, UIAssets.InkDark)
                .At(0.77f, 0.16f, 0.98f, 0.24f);

            // Bottom Navigation Bar (0.00 - 0.11).
            var nav = UIFactory.Panel(root, "BottomNav", UIAssets.NavyBar, new Vector2(0.32f, 0f), new Vector2(0.995f, 0.11f));
            NavBtn(nav, "Guild", 0.01f, 0.145f, () => App.UI.Push(new GuildScreen()));
            NavBtn(nav, "Đội hình", 0.15f, 0.285f, () => App.UI.Push(new FormationScreen()));
            NavBtn(nav, "Cabin", 0.29f, 0.425f, () => App.UI.Push(new CabinScreen()));
            NavBtn(nav, "Túi đồ", 0.43f, 0.565f, () => App.UI.Push(new InventoryScreen()));
            NavBtn(nav, "Tướng", 0.57f, 0.705f, () => App.UI.Push(new HeroListScreen()));
            NavBtn(nav, "Triệu hồi", 0.71f, 0.99f, () => App.UI.Push(new GachaScreen()), UIAssets.GoldBtn, UIAssets.InkDark);
        }

        private static void TopIcon(Transform parent, string label, Vector2 min, Vector2 max, Color c, UnityEngine.Events.UnityAction onClick)
        {
            var b = UIFactory.Button(parent, label, onClick, c, 14).At(min.x, min.y, max.x, max.y);
            b.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
        }

        private static void SideCircleBtn(Transform parent, string label, Vector2 min, UnityEngine.Events.UnityAction onClick)
        {
            UIFactory.Button(parent, label, onClick, UIAssets.NavyBar, 14).At(min.x, min.y, min.x + 0.065f, min.y + 0.095f);
        }

        private static void SpriteModeButton(Transform parent, string spritePath, string label, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction onClick)
        {
            var tex = UIAssets.LoadTexture(spritePath);
            if (tex == null)
            {
                ModeButton(parent, label, "", min, max, UIAssets.NavyBar, onClick);
                return;
            }
            var b = UIFactory.Button(parent, "", onClick, new Color(0, 0, 0, 0), 18).At(min.x, min.y, max.x, max.y);
            b.transition = Selectable.Transition.None;
            UIAssets.PlaceTexture(b.transform, "Icon", tex, new Vector2(0.04f, 0.15f), new Vector2(0.96f, 0.98f));
            var t = UIFactory.Label(b.transform, $"<b>{label}</b>", 24, TextAnchor.LowerCenter, Color.white).At(0f, 0f, 1f, 0.30f);
            t.gameObject.AddComponent<Outline>().effectColor = new Color(0.05f, 0.08f, 0.15f, 1f);
        }

        private static void ModeButton(Transform parent, string title, string sub, Vector2 min, Vector2 max, Color c, UnityEngine.Events.UnityAction onClick)
        {
            var b = UIFactory.Button(parent, "", onClick, c, 20).At(min.x, min.y, max.x, max.y);
            UIFactory.Label(b.transform, $"<b>{title}</b>\n<size=15>{sub}</size>", 24, TextAnchor.MiddleCenter, Color.white);
        }

        private static void NavBtn(Transform nav, string label, float xMin, float xMax, UnityEngine.Events.UnityAction onClick, Color? bg = null, Color? fg = null)
        {
            var b = UIFactory.Button(nav, label, onClick, bg ?? new Color(0.14f, 0.21f, 0.35f, 0.95f), 18).At(xMin, 0.08f, xMax, 0.92f);
            var t = b.GetComponentInChildren<Text>();
            t.fontStyle = FontStyle.Bold;
            if (fg.HasValue) t.color = fg.Value;
        }

        private void CycleShowcase()
        {
            var heroes = App.State.Heroes.All.ToList();
            if (heroes.Count == 0) return;
            _showcaseIdx = (_showcaseIdx + 1) % heroes.Count;
            _showcase.texture = UIAssets.HeroSplash(heroes[_showcaseIdx].HeroId);
        }

        public override void Refresh()
        {
            var p = App.State.Player.Info;
            if (p == null) return;
            _playerLine.text = $"<b>{p.Name}</b>  <color=#FFD95A>Lv.{p.Level}</color>";
            long power = App.State.Formation.Slots.Sum(s => App.State.Heroes.Get(s.HeroUid)?.Power ?? 0);
            _teamPower.text = $"Lực chiến: {power:N0}";

            var heroes = App.State.Heroes.All.ToList();
            if (heroes.Count > 0)
            {
                var h = heroes[_showcaseIdx % heroes.Count];
                _showcase.texture = UIAssets.HeroSplash(h.HeroId);
            }

            var nextStage = App.Config.StageList.FirstOrDefault(s => App.State.Stages.IsUnlocked(App.Config, s.Id) && App.State.Stages.Stars(s.Id) == 0)
                            ?? App.Config.StageList.LastOrDefault();
            if (nextStage != null) _stageSub.text = nextStage.Name;

            UpdateCurrencies();
        }

        private void UpdateCurrencies()
        {
            var p = App.State.Player.Info;
            if (p == null) return;
            long wait = App.State.SecondsToNextStamina();
            string regen = wait <= 0 ? "" : $" (+1 {UIFactory.Countdown(wait)})";
            _currencies.text = $"Beli <color=#FFD95A>{p.Gold:N0}</color>   KC <color=#7FD4FF>{p.Gem:N0}</color>   TL {p.Stamina}/{p.StaminaMax}{regen}";
            if (_clock != null) _clock.text = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        public override void Tick()
        {
            if (Time.unscaledTime < _nextTimerUpdate) return;
            _nextTimerUpdate = Time.unscaledTime + 0.5f;
            UpdateCurrencies();
        }

        private void OnQuickFight()
        {
            var stage = App.Config.StageList.FirstOrDefault(s => App.State.Stages.IsUnlocked(App.Config, s.Id) && App.State.Stages.Stars(s.Id) == 0)
                        ?? App.Config.StageList.FirstOrDefault();
            if (stage == null) return;
            App.StartBattle(stage.Id, err => App.Toast(err));
        }
    }

    /// <summary>08_avatar: Player profile, displayed heroes, gift code redeem, and settings.</summary>
    public sealed class AvatarProfileScreen : UIScreen
    {
        private Text _info;
        private RectTransform _heroGrid;
        private RawImage _splash;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "profile_bg");
            UIAssets.TopBar(root, "Thông tin cá nhân", App);

            var left = UIFactory.Panel(root, "InfoPanel", UIAssets.NavyBar, new Vector2(0.02f, 0.05f), new Vector2(0.45f, 0.87f));
            UIAssets.PlaceTexture(left, "Ava", UIAssets.HeroPortrait(1001), new Vector2(0.04f, 0.74f), new Vector2(0.24f, 0.96f));
            _info = UIFactory.Label(left, "", 20, TextAnchor.UpperLeft, Color.white).At(0.27f, 0.62f, 0.96f, 0.96f);

            UIFactory.Label(left, "Hiển thị Anh hùng", 22, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.04f, 0.52f, 0.96f, 0.60f);
            _heroGrid = UIFactory.Panel(left, "HeroDisplay", new Color(0, 0, 0, 0.25f), new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.51f));

            _splash = UIAssets.PlaceTexture(root, "Splash", UIAssets.HeroSplash(1001), new Vector2(0.46f, 0.04f), new Vector2(0.88f, 0.88f));

            UIFactory.Button(root, "Trao đổi gói", () => App.Toast("Nhập mã quà tặng tại máy chủ sự kiện"), UIAssets.NavyBar, 18).At(0.87f, 0.16f, 0.98f, 0.27f);
            UIFactory.Button(root, "Cài đặt", () => App.Logout(), UIFactory.DangerColor, 18).At(0.87f, 0.04f, 0.98f, 0.14f);
        }

        public override void Refresh()
        {
            var p = App.State.Player.Info;
            if (p == null) return;
            long power = App.State.Formation.Slots.Sum(s => App.State.Heroes.Get(s.HeroUid)?.Power ?? 0);
            _info.text = $"<b>{p.Name}</b>\nLv.{p.Level}   Lực chiến: <color=#FFD95A>{power:N0}</color>\nBang Hội: Hạm Đội Tự Do\nMã ID: {p.Id}\nMáy chủ: Sea Server S1";

            UIFactory.ClearChildren(_heroGrid);
            var list = App.State.Heroes.All.OrderByDescending(h => h.Power).Take(6).ToList();
            if (list.Count > 0) _splash.texture = UIAssets.HeroSplash(list[0].HeroId);
            for (int i = 0; i < list.Count; i++)
            {
                var h = list[i];
                int col = i % 3, row = i / 3;
                float x0 = 0.02f + col * 0.325f, y1 = 0.97f - row * 0.49f;
                var card = UIFactory.Panel(_heroGrid, "Card_" + h.Uid, UIAssets.RarityColor(App.Config.Heroes.TryGetValue(h.HeroId, out var c) ? c.Rarity : 4),
                    new Vector2(x0, y1 - 0.46f), new Vector2(x0 + 0.305f, y1));
                UIAssets.PlaceTexture(card, "Port", UIAssets.HeroPortrait(h.HeroId), new Vector2(0.05f, 0.18f), new Vector2(0.95f, 0.95f));
                UIFactory.Label(card, $"Lv.{h.Level}", 16, TextAnchor.LowerRight, Color.white).At(0.06f, 0.02f, 0.94f, 0.22f);
            }
        }
    }
}
