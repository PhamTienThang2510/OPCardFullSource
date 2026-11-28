using System.Collections.Generic;
using System.Linq;
using Game.Client.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    internal sealed class ImportedUiLayout
    {
        private readonly RectTransform[] _nodes;

        public RectTransform Root { get; }

        public ImportedUiLayout(Transform parent, string prefabName)
        {
            var prefab = Resources.Load<GameObject>("Prefabs/" + prefabName);
            if (prefab == null)
            {
                Debug.LogError("Missing UI prefab: " + prefabName);
                Root = UIFactory.Rect(parent, prefabName, Vector2.zero, Vector2.one);
                _nodes = System.Array.Empty<RectTransform>();
                return;
            }

            var instance = Object.Instantiate(prefab, parent, false);
            Root = (RectTransform)instance.transform;
            UIFactory.Stretch(Root);
            _nodes = instance.GetComponentsInChildren<RectTransform>(true);
            var previewCanvas = instance.GetComponent<Canvas>();
            if (previewCanvas != null)
            {
                previewCanvas.enabled = false;
                Object.Destroy(previewCanvas);
            }
            foreach (var preview in instance.GetComponentsInChildren<Image>(true))
                preview.enabled = false;
        }

        public static Image BindImage(RectTransform node, Sprite fallback = null)
        {
            var image = node.GetComponent<Image>() ?? node.gameObject.AddComponent<Image>();
            if (image.sprite == null) image.sprite = fallback;
            image.enabled = true;
            image.preserveAspect = false;
            image.raycastTarget = true;
            return image;
        }

        public void BindBackground(string nodeName, string fallbackName, Sprite selectedSprite = null)
        {
            var node = Place(Root, nodeName, Vector2.zero, Vector2.one);
            var image = BindImage(node, UIAssets.LoadSprite("Bg/" + fallbackName));
            if (selectedSprite != null) image.sprite = selectedSprite;
            image.raycastTarget = false;
            if (image.sprite == null)
            {
                image.enabled = false;
                UIAssets.PlaceBg(node, fallbackName);
                return;
            }

            var fit = node.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
        }

        public RectTransform Place(Transform parent, string name, Vector2 min, Vector2 max)
        {
            var node = _nodes.FirstOrDefault(candidate => candidate.name == name);
            if (node == null) return UIFactory.Rect(parent, name, min, max);

            node.SetParent(parent, false);
            node.localRotation = Quaternion.identity;
            node.localScale = Vector3.one;
            node.pivot = new Vector2(0.5f, 0.5f);
            node.anchorMin = min;
            node.anchorMax = max;
            node.offsetMin = node.offsetMax = Vector2.zero;
            node.SetAsLastSibling();
            node.gameObject.SetActive(true);
            return node;
        }
    }

    /// <summary>
    /// Title screen: painted sky/sea background, game logo, notice and clear-cache buttons,
    /// server bar with a server picker, and "tap to play". A name is asked only on first login.
    /// </summary>
    public sealed class LoginScreen : UIScreen
    {
        public const string GameTitle = "OP CARD";
        public const string GameSubtitle = "AUTO BATTLE";
        public const string TapLabel = "Tap to play";
        private const string DefaultServerId = "S47";
        private const string DefaultServerName = "Alabasta S47";

        private const string WelcomeNotice =
            "<b>Chào mừng thuyền trưởng!</b>\n\n" +
            "• Chiến dịch: vượt ải để nhận vàng, EXP và trang bị.\n" +
            "• Triệu hồi: dùng kim cương để chiêu mộ tướng mới.\n" +
            "• Thể lực hồi dần theo thời gian.\n\n" +
            "Chúc bạn chơi vui vẻ!";

        private const string MaintenanceNotice =
            "Dear Captains,\n\n" +
            "To bring you a smoother gaming experience, the game will undergo scheduled maintenance and update. " +
            "Details are as follows:\n\n" +
            "Maintenance Time: Nov 25, 06:00 – 07:00\n\n" +
            "If you cannot update to the latest version 7.3560.58 after maintenance, click the Clear button " +
            "on the top right corner to reload the full game resources.\n\n" +
            "Update Contents:\n\n" +
            "1. Fixed the issue where the support lineup in Guild Battle is empty\n\n" +
            "2. Added Onigashima Nami to Divine Tree Mark";

        private static readonly Color Online = new Color(0.35f, 0.95f, 0.35f);
        private static readonly Color Offline = new Color(0.95f, 0.35f, 0.3f);
        private static readonly Color TapColor = new Color(1f, 0.92f, 0.68f);
        private static readonly Color ServerInk = new Color(0.44f, 0.23f, 0.19f);
        private static readonly Color ServerMutedInk = new Color(0.62f, 0.49f, 0.34f);

        private string _serverUrl;
        private bool _busy;
        private Graphic _tap;
        private Text _status, _serverId, _serverName;
        private Image _dot;
        private RectTransform _namePopup, _serverPopup, _noticePopup, _clearPopup;
        private RectTransform _serverAddressPopup;
        private ScrollRect _noticeScroll;
        private Text _noticeBody;
        private readonly Image[] _noticeTabs = new Image[5];
        private readonly Text[] _noticeTabLabels = new Text[5];
        private readonly GameObject[] _serverPages = new GameObject[3];
        private readonly Image[] _serverTabs = new Image[3];
        private readonly Text[] _serverTabLabels = new Text[3];
        private ScrollRect _serverListScroll;
        private InputField _nameInput, _urlInput;
        private Button _nameOk;

        protected override Color Background => Color.black;

        protected override void Build(RectTransform root)
        {
            _serverUrl = ClientSettings.ServerUrl;

            var layout = new ImportedUiLayout(root, "UILoginMain");
            root = layout.Root;
            layout.BindBackground("BG1", "login_beach");

            // Other controls are drawn above this full-screen start button.
            var tapNode = layout.Place(root, "Button_enter_game", Vector2.zero, Vector2.one);
            var tapTarget = ImportedUiLayout.BindImage(tapNode);
            tapTarget.color = Color.clear;
            var tapArea = tapNode.GetComponent<Button>() ?? tapNode.gameObject.AddComponent<Button>();
            tapArea.targetGraphic = tapTarget;
            tapArea.onClick.AddListener(OnPlay);
            UIFactory.Stretch((RectTransform)tapArea.transform);
            tapArea.transition = Selectable.Transition.None;
            var tapText = UIFactory.Label(tapNode, TapLabel, 38, TextAnchor.MiddleCenter);
            tapText.At(0.31f, 0.14f, 0.69f, 0.23f);
            tapText.fontSize = 38;
            tapText.fontStyle = FontStyle.Bold;
            tapText.color = TapColor;
            _tap = tapText;

            var tapArtwork = layout.Place(tapNode, "Panel_effect_button",
                new Vector2(0.305f, 0.135f), new Vector2(0.695f, 0.237f));
            var artwork = ImportedUiLayout.BindImage(tapArtwork, UIAssets.LoadSprite("Sprites/login_tap_to_play"));
            artwork.preserveAspect = true;
            artwork.raycastTarget = false;
            if (artwork.sprite != null)
            {
                tapText.enabled = false;
                _tap = artwork;
            }
            else
            {
                artwork.enabled = false;
            }

            BuildLogo(root, layout);
            CornerButton(root, layout, "Button_clean", UIAssets.LoadSprite("Sprites/btn_broom"), LoginArt.Broom, "Xóa", 0.94f,
                () => _clearPopup.gameObject.SetActive(true));
            CornerButton(root, layout, "Button_announcement", UIAssets.LoadSprite("Sprites/btn_megaphone"), LoginArt.Megaphone, "Thông Báo", 0.824f,
                OpenNotice);
            BuildServerBar(root, layout);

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

        private static void BuildLogo(RectTransform root, ImportedUiLayout layout)
        {
            var sprite = UIAssets.LoadSprite("Sprites/game_logo");
            if (sprite != null)
            {
                var image = ImportedUiLayout.BindImage(layout.Place(root, "Image_logo", new Vector2(0.017f, 0.766f),
                    new Vector2(0.313f, 0.984f)), sprite);
                image.raycastTarget = false;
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

        private static void CornerButton(RectTransform root, ImportedUiLayout layout, string nodeName, Sprite icon, Sprite fallback, string label, float y,
            UnityEngine.Events.UnityAction onClick)
        {
            var center = new Vector2(0.94f, y);
            var circle = layout.Place(root, nodeName, center, center);
            circle.sizeDelta = new Vector2(58, 58);
            var image = ImportedUiLayout.BindImage(circle, icon ?? LoginArt.Circle);

            image.color = icon != null ? Color.white : new Color(0.1f, 0.14f, 0.24f, 0.92f);
            var button = circle.GetComponent<Button>() ?? circle.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            if (icon == null)
            {
                var glyph = UIFactory.Rect(circle, "Icon", new Vector2(0.17f, 0.17f),
                    new Vector2(0.83f, 0.83f)).gameObject.AddComponent<Image>();
                glyph.sprite = fallback;
                glyph.raycastTarget = false;
            }

            var text = UIFactory.Label(circle, label, 22, TextAnchor.MiddleCenter);
            text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(0.5f, -0.09f);
            text.rectTransform.offsetMin = text.rectTransform.offsetMax = Vector2.zero;
            text.rectTransform.sizeDelta = new Vector2(200, 30);
            text.raycastTarget = true;
            text.fontStyle = FontStyle.Bold;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            var outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.02f, 0.06f, 0.2f, 1f);
            outline.effectDistance = new Vector2(2, -2);
        }

        private void BuildServerBar(RectTransform root, ImportedUiLayout layout)
        {
            var bar = layout.Place(root, "Image_change_server", new Vector2(0.245f, 0.230f),
                new Vector2(0.755f, 0.295f));
            var barImg = ImportedUiLayout.BindImage(bar, UIAssets.LoadSprite("Sprites/server_bar"));
            var change = bar.GetComponent<Button>() ?? bar.gameObject.AddComponent<Button>();
            change.targetGraphic = barImg;
            change.transition = Selectable.Transition.None;
            change.onClick.AddListener(OpenServerPicker);

            var dot = layout.Place(bar, "Image_server_icon", new Vector2(0.086f, 0.5f), new Vector2(0.086f, 0.5f));
            dot.sizeDelta = new Vector2(24, 24);
            _dot = ImportedUiLayout.BindImage(dot, UIAssets.LoadSprite("Sprites/dot_green") ?? LoginArt.Circle);
            _dot.raycastTarget = false;

            _serverId = UIFactory.Label(bar, "", 28).At(0.123f, 0f, 0.30f, 1f);
            _serverName = UIFactory.Label(bar, "", 28, TextAnchor.MiddleCenter).At(0.32f, 0f, 0.68f, 1f);
            _serverName.resizeTextForBestFit = true;
            _serverName.resizeTextMinSize = 14;
            _serverName.resizeTextMaxSize = 28;
            _serverName.verticalOverflow = VerticalWrapMode.Truncate;

            var linkColor = new Color(0.96f, 0.9f, 0.62f);
            var link = UIFactory.Rect(bar, "ChangeServerLabel", new Vector2(0.68f, 0f), Vector2.one);
            var ct = UIFactory.Label(link, "Chuyển Máy Chủ", 26, TextAnchor.MiddleCenter, linkColor)
                .At(0f, 0f, 1f, 1f);
            // Keep the action label first for navigation and the UI loop test.
            link.SetAsFirstSibling();
            ct.fontStyle = FontStyle.Bold;
            ct.resizeTextForBestFit = true;
            ct.resizeTextMinSize = 14;
            ct.resizeTextMaxSize = 26;
            ct.verticalOverflow = VerticalWrapMode.Truncate;
            var underline = UIFactory.Panel(link, "Underline", linkColor, new Vector2(0.06f, 0.12f), new Vector2(0.94f, 0.15f));
            underline.GetComponent<Image>().raycastTarget = false;
        }

        private void BuildPopups(RectTransform root)
        {
            // Character name (first login only).
            var card = Popup(root, "Tạo nhân vật", out _namePopup, 0.36f);
            UIFactory.Label(card, "Tên nhân vật", 22).At(0.08f, 0.56f, 0.92f, 0.7f);
            _nameInput = UIFactory.Input(card, "", "Nhập tên...").At(0.08f, 0.36f, 0.92f, 0.56f);
            _nameInput.characterLimit = 24;
            _nameOk = UIFactory.Button(card, "Đăng nhập", OnConfirmName).At(0.3f, 0.07f, 0.7f, 0.27f);

            BuildServerPicker(root);
            card = Popup(root, "Địa chỉ máy chủ", out _serverAddressPopup, 0.34f);
            _urlInput = UIFactory.Input(card, "", "ws://host:port/ws").At(0.06f, 0.38f, 0.94f, 0.60f);
            UIFactory.Button(card, "Xác nhận", () => SelectServer(_urlInput.text.Trim()))
                .At(0.30f, 0.10f, 0.70f, 0.31f);

            BuildNotice(root);

            // Clear local cache.
            card = Popup(root, "Xóa dữ liệu", out _clearPopup, 0.38f);
            UIFactory.Label(card, "Xóa máy chủ đã chọn và tên nhân vật lưu trên máy?\n<size=18>Tài khoản gắn với thiết bị vẫn được giữ.</size>",
                22, TextAnchor.MiddleCenter).At(0.06f, 0.34f, 0.94f, 0.76f);
            UIFactory.Button(card, "Xóa", OnClearCache, UIFactory.DangerColor).At(0.15f, 0.07f, 0.47f, 0.27f);
            UIFactory.Button(card, "Hủy", () => _clearPopup.gameObject.SetActive(false), UIFactory.CardColor).At(0.53f, 0.07f, 0.85f, 0.27f);
        }

        private void BuildServerPicker(RectTransform root)
        {
            var panel = IllustratedPopup(root, "UILoginServer", "Chọn Máy Chủ", out _serverPopup,
                new Vector2(0.107f, 0.117f), new Vector2(0.897f, 0.932f), 0.42f);

            var names = new[] { "Gợi ý", "Nhân vật", "Alabasta" };
            for (var index = 0; index < names.Length; index++)
            {
                int tabIndex = index;
                float top = 0.81f - index * 0.102f;
                var button = UIFactory.Button(panel, names[index], () => ShowServerTab(tabIndex), Color.clear, 23)
                    .At(-0.02f, top - 0.098f, 0.135f, top);
                button.transition = Selectable.Transition.None;
                _serverTabs[index] = ServerPickerArt(button.transform, "Highlight", "tab", Vector2.zero, Vector2.one);
                _serverTabs[index].transform.SetAsFirstSibling();
                _serverTabLabels[index] = button.GetComponentInChildren<Text>();
                _serverTabLabels[index].fontStyle = FontStyle.Bold;
                UIFactory.Panel(button.transform, "Divider", new Color(0.58f, 0.46f, 0.33f, 0.36f),
                    new Vector2(0.18f, 0f), new Vector2(0.87f, 0.027f)).GetComponent<Image>().raycastTarget = false;

                _serverPages[index] = UIFactory.Rect(panel, names[index] + " Servers",
                    new Vector2(0.163f, 0.123f), new Vector2(0.959f, 0.817f)).gameObject;
            }

            for (int index = 0; index < 2; index++)
                BuildServerCard(_serverPages[index].transform, 47, new Vector2(0f, 0.784f), new Vector2(0.49f, 0.982f));

            var list = UIFactory.ScrollList(_serverPages[2].transform, Vector2.zero, Vector2.one, 0f);
            var listRoot = list.parent.parent;
            _serverListScroll = listRoot.GetComponent<ScrollRect>();
            listRoot.GetComponent<Image>().color = Color.clear;
            list.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            for (int row = 0; row < 5; row++)
            {
                var line = UIFactory.Row(list, 91, Color.clear);
                BuildServerCard(line, 47 - row * 2, new Vector2(0f, 0.16f), new Vector2(0.49f, 0.98f));
                BuildServerCard(line, 46 - row * 2, new Vector2(0.51f, 0.16f), new Vector2(1f, 0.98f));
            }

            var statuses = new[] { "Đầy đủ", "HOT", "Mượt", "Bảo trì" };
            var icons = new[] { "full", "hot", "online", "maintenance" };
            for (int i = 0; i < statuses.Length; i++)
            {
                float x = 0.426f + i * 0.127f;
                var icon = ServerPickerArt(panel.transform, icons[i], icons[i],
                    new Vector2(x, 0.055f), new Vector2(x + 0.024f, 0.103f));
                icon.preserveAspect = true;
                UIFactory.Label(panel.transform, statuses[i], 24, TextAnchor.MiddleLeft, ServerInk)
                    .At(x + 0.031f, 0.048f, x + 0.125f, 0.11f);
            }

            var address = UIFactory.Button(panel.transform, "Địa chỉ máy chủ", OpenServerAddress, Color.clear, 15)
                .At(0.005f, 0.065f, 0.136f, 0.119f);
            address.GetComponentInChildren<Text>().color = ServerMutedInk;
            _serverPopup.gameObject.SetActive(false);
        }

        private void BuildNotice(RectTransform root)
        {
            var panel = IllustratedPopup(root, "UILoginNotice", "Thông Báo", out _noticePopup,
                new Vector2(0.113f, 0.12f), new Vector2(0.904f, 0.94f), 0.72f);
            var sections = new[] { "Thông Báo Chung", "Thông Báo Bảo Trì", "Khởi Động", "Phiếu Lưu Bút", "Quyết Định" };
            for (int i = 0; i < sections.Length; i++)
            {
                int section = i;
                float top = 0.813f - i * 0.101f;
                var button = UIFactory.Button(panel, sections[i], () => ShowNotice(section), Color.clear, 20)
                    .At(-0.02f, top - 0.089f, 0.134f, top);
                button.transition = Selectable.Transition.None;
                var highlight = ServerPickerArt(button.transform, "Highlight", "tab", Vector2.zero, Vector2.one);
                highlight.transform.SetAsFirstSibling();
                _noticeTabs[i] = highlight;
                var label = button.GetComponentInChildren<Text>();
                label.fontStyle = FontStyle.Bold;
                label.resizeTextForBestFit = true;
                label.resizeTextMinSize = 13;
                label.resizeTextMaxSize = 20;
                label.verticalOverflow = VerticalWrapMode.Truncate;
                _noticeTabLabels[i] = label;
            }

            var content = UIFactory.ScrollList(panel, new Vector2(0.156f, 0.057f),
                new Vector2(0.947f, 0.824f));
            var scrollRoot = content.parent.parent;
            scrollRoot.GetComponent<Image>().color = Color.clear;
            _noticeScroll = scrollRoot.GetComponent<ScrollRect>();
            _noticeBody = UIFactory.Label(content, "", 24, TextAnchor.UpperLeft, ServerMutedInk);
            _noticePopup.gameObject.SetActive(false);
        }

        private static RectTransform IllustratedPopup(RectTransform root, string prefabName, string heading, out RectTransform overlay,
            Vector2 min, Vector2 max, float dim)
        {
            var layout = new ImportedUiLayout(root, prefabName);
            overlay = layout.Root;
            var popup = overlay;
            var backdrop = UIFactory.Button(popup, "", () => popup.gameObject.SetActive(false),
                new Color(0.03f, 0.09f, 0.18f, dim));
            backdrop.transition = Selectable.Transition.None;
            UIFactory.Stretch((RectTransform)backdrop.transform);

            var panel = ImportedUiLayout.BindImage(layout.Place(popup, "Image_loginblack_bg", min, max), UIAssets.LoadSprite("ServerPicker/panel"));
            panel.raycastTarget = true;
            var title = UIFactory.Label(panel.transform, heading, 38, TextAnchor.MiddleLeft, ServerInk)
                .At(0.116f, 0.844f, 0.46f, 0.929f);
            title.fontStyle = FontStyle.Bold;
            var outline = title.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.white;
            outline.effectDistance = new Vector2(2f, -2f);
            return panel.rectTransform;
        }

        private void BuildServerCard(Transform parent, int number, Vector2 min, Vector2 max)
        {
            bool isDefault = number == 47;
            string serverId = "S" + number;
            var card = ServerPickerArt(parent, serverId, "server_card", min, max);
            if (isDefault)
            {
                card.raycastTarget = true;
                var button = card.gameObject.AddComponent<Button>();
                button.targetGraphic = card;
                button.onClick.AddListener(() => SelectServer(ClientSettings.DefaultServerUrl(Application.absoluteURL)));
            }

            string status = number >= 46 ? "online" : "full";
            var dot = ServerPickerArt(card.transform, "Status", status,
                new Vector2(0.026f, 0.31f), new Vector2(0.093f, 0.69f));
            dot.preserveAspect = true;
            UIFactory.Label(card.transform, serverId, 24, TextAnchor.MiddleLeft, ServerMutedInk)
                .At(0.098f, 0.51f, 0.56f, 0.93f);
            UIFactory.Label(card.transform, "Alabasta " + serverId, 24, TextAnchor.MiddleLeft, ServerInk)
                .At(0.098f, 0.11f, 0.67f, 0.54f);

            if (isDefault)
            {
                var avatar = UIFactory.Rect(card.transform, "Avatar",
                    new Vector2(0.61f, 0.14f), new Vector2(0.745f, 0.87f));
                var portraitMask = UIFactory.Rect(avatar, "PortraitMask", new Vector2(0.055f, 0.055f),
                    new Vector2(0.945f, 0.945f)).gameObject.AddComponent<Image>();
                portraitMask.sprite = LoginArt.Circle;
                portraitMask.raycastTarget = false;
                portraitMask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                ServerPickerArt(portraitMask.transform, "Portrait", "avatar", Vector2.zero, Vector2.one);
                ServerPickerArt(avatar, "Frame", "avatar_frame", new Vector2(-0.04f, -0.04f),
                    new Vector2(1.04f, 1.04f));

                var level = UIFactory.Rect(avatar, "LevelBadge", new Vector2(-0.13f, 0.61f), new Vector2(0.34f, 1.08f));
                var levelFill = level.gameObject.AddComponent<Image>();
                levelFill.sprite = LoginArt.Circle;
                levelFill.color = new Color(0.75f, 0.28f, 0.06f);
                levelFill.raycastTarget = false;
                var levelText = UIFactory.Label(level, (App.State.Player.Info?.Level ?? 20).ToString(),
                    17, TextAnchor.MiddleCenter);
                levelText.gameObject.AddComponent<Outline>().effectColor = new Color(0.48f, 0.14f, 0.03f);

                var badge = ServerPickerArt(card.transform, "Recommended", "recommended",
                    new Vector2(0.747f, 0.62f), new Vector2(1.02f, 1f));
                badge.preserveAspect = true;
            }
        }

        private static Image ServerPickerArt(Transform parent, string name, string asset, Vector2 min, Vector2 max)
        {
            var image = UIAssets.SpritePanel(parent, name, "ServerPicker/" + asset, min, max, Vector4.zero);
            image.raycastTarget = false;
            return image;
        }

        private void ShowServerTab(int activeTab)
        {
            for (int i = 0; i < _serverPages.Length; i++)
            {
                bool selected = i == activeTab;
                _serverPages[i].SetActive(selected);
                _serverTabs[i].enabled = selected;
                _serverTabLabels[i].color = selected ? Color.white : ServerMutedInk;
            }

            if (activeTab == 2)
            {
                Canvas.ForceUpdateCanvases();
                _serverListScroll.verticalNormalizedPosition = 1f;
            }
        }

        private void OpenNotice()
        {
            _noticePopup.gameObject.SetActive(true);
            ShowNotice(0);
        }

        private void ShowNotice(int activeTab)
        {
            for (int i = 0; i < _noticeTabs.Length; i++)
            {
                bool selected = i == activeTab;
                _noticeTabs[i].enabled = selected;
                _noticeTabLabels[i].color = selected ? Color.white : ServerMutedInk;
            }

            _noticeBody.text = activeTab switch
            {
                0 or 1 => MaintenanceNotice,
                2 => WelcomeNotice,
                _ => "Chưa có thông báo."
            };
            Canvas.ForceUpdateCanvases();
            _noticeScroll.verticalNormalizedPosition = 1f;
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
            var c = _tap is Image ? Color.white : TapColor;
            // Fade the prompt in and out once per second while waiting for a tap.
            c.a = _busy ? 0.4f : 0.55f + 0.45f * Mathf.Cos(Time.unscaledTime * 2f * Mathf.PI);
            _tap.color = c;
        }

        private void RefreshServer()
        {
            bool isDefault = _serverUrl == ClientSettings.DefaultServerUrl(Application.absoluteURL);
            _serverId.text = isDefault ? DefaultServerId : "--";
            _serverName.text = ServerName(_serverUrl);
            _dot.color = _dot.sprite == LoginArt.Circle ? Online : Color.white;
        }

        private static string ServerName(string url)
        {
            if (url == ClientSettings.DefaultServerUrl(Application.absoluteURL)) return DefaultServerName;
            return System.Uri.TryCreate(url, System.UriKind.Absolute, out var u) ? u.Authority : url;
        }

        private void OpenServerPicker()
        {
            if (_busy) return;
            _serverPopup.gameObject.SetActive(true);
            ShowServerTab(0);
        }

        private void OpenServerAddress()
        {
            _urlInput.text = _serverUrl;
            _serverAddressPopup.gameObject.SetActive(true);
        }

        private void SelectServer(string url)
        {
            if (string.IsNullOrEmpty(url)) return;
            _serverUrl = url;
            ClientSettings.ServerUrl = url;
            _serverPopup.gameObject.SetActive(false);
            _serverAddressPopup.gameObject.SetActive(false);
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
        private static readonly string[] Backgrounds = { "loading_hancock", "loading_nika", "loading_whitebeard" };
        private readonly System.Action _onComplete;
        private RectTransform _fill, _ship, _wheel;
        private Text _pct;
        private bool _done;
        private float _progress;

        public LoadingScreen(System.Action onComplete) { _onComplete = onComplete; }

        protected override Color Background => Color.black;

        protected override void Build(RectTransform root)
        {
            var layout = new ImportedUiLayout(root, "UILoading");
            root = layout.Root;
            string background = Backgrounds[Random.Range(0, Backgrounds.Length)];
            layout.BindBackground("Image_loading_Bg", background, UIAssets.LoadSprite("Bg/" + background));

            var shade = ImportedUiLayout.BindImage(layout.Place(root, "Image_bg", Vector2.zero, new Vector2(1f, 0.37f)));
            shade.sprite = LoginArt.BottomFade;
            shade.color = new Color(0f, 0f, 0f, 0.87f);
            shade.raycastTarget = false;

            var track = layout.Place(root, "Image_1", new Vector2(0.062f, 0.059f), new Vector2(0.897f, 0.075f));
            var edge = track.GetComponent<Image>()?.sprite ?? UIAssets.LoadSprite("Sprites/loading_track");
            for (int side = 0; side < 2; side++)
            for (int top = 0; top < 2; top++)
            {
                var half = UIFactory.Rect(track, "Border", new Vector2(side * 0.5f, top * 0.5f),
                    new Vector2((side + 1) * 0.5f, (top + 1) * 0.5f));
                var image = half.gameObject.AddComponent<Image>();
                image.sprite = edge;
                image.color = new Color(1f, 0.95f, 0.82f, 0.66f);
                image.raycastTarget = false;
                half.localScale = new Vector3(side == 0 ? -1f : 1f, top == 0 ? 1f : -1f, 1f);
            }

            var rail = UIFactory.Rect(track, "Rail", new Vector2(0.01f, 0.26f), new Vector2(0.99f, 0.75f));
            _fill = layout.Place(rail, "LoadingBar_p", Vector2.zero, Vector2.up);
            var fill = ImportedUiLayout.BindImage(_fill);
            fill.sprite = null;
            fill.color = new Color(0.49f, 0.96f, 0.32f);
            fill.raycastTarget = false;

            _ship = layout.Place(rail, "effect_node", Vector2.zero, Vector2.zero);
            _ship.pivot = new Vector2(0.5f, 0.1f);
            _ship.sizeDelta = new Vector2(43f, 43f);
            var ship = ImportedUiLayout.BindImage(_ship, UIAssets.LoadSprite("Sprites/loading_ship"));
            ship.color = new Color(1f, 0.98f, 0.76f);
            ship.preserveAspect = true;
            ship.raycastTarget = false;

            _wheel = layout.Place(root, "Image_2 (1)", new Vector2(0.947f, 0.079f), new Vector2(0.947f, 0.079f));
            _wheel.sizeDelta = new Vector2(53f, 53f);
            BuildHelm(_wheel);

            var percent = layout.Place(root, "Text_loading", new Vector2(0.915f, 0.001f), new Vector2(0.979f, 0.044f));
            _pct = UIFactory.Label(percent, "0%", 19, TextAnchor.MiddleCenter, Color.white)
                .At(0f, 0f, 1f, 1f);
            _pct.fontStyle = FontStyle.Bold;
            _pct.gameObject.AddComponent<Outline>().effectColor = Color.black;
        }

        private static void BuildHelm(RectTransform wheel)
        {
            var ivory = new Color(1f, 0.98f, 0.8f);
            for (int i = 0; i < 8; i++)
            {
                var spoke = UIFactory.Panel(wheel, "Spoke", ivory, Vector2.one * 0.5f, Vector2.one * 0.5f);
                spoke.pivot = new Vector2(0.5f, 0f);
                spoke.sizeDelta = new Vector2(i % 2 == 0 ? 3f : 2f, 27f);
                spoke.localRotation = Quaternion.Euler(0f, 0f, i * 45f);
                spoke.GetComponent<Image>().raycastTarget = false;
            }

            var outer = UIFactory.Rect(wheel, "Rim", new Vector2(0.13f, 0.13f), new Vector2(0.87f, 0.87f))
                .gameObject.AddComponent<Image>();
            outer.sprite = LoginArt.Ring;
            outer.color = ivory;
            outer.raycastTarget = false;
            var hub = UIFactory.Rect(wheel, "Hub", new Vector2(0.38f, 0.38f), new Vector2(0.62f, 0.62f))
                .gameObject.AddComponent<Image>();
            hub.sprite = LoginArt.Circle;
            hub.color = ivory;
            hub.raycastTarget = false;
        }

        public override void Tick()
        {
            if (_done) return;
            if (_progress >= 1f)
            {
                _done = true;
                _onComplete?.Invoke();
                return;
            }

            _progress = Mathf.Clamp01(_progress + Time.unscaledDeltaTime / 0.95f);
            _fill.anchorMax = new Vector2(_progress, 1f);
            _ship.anchorMin = _ship.anchorMax = new Vector2(_progress, 0f);
            _ship.anchoredPosition = Vector2.zero;
            _wheel.Rotate(0f, 0f, -125f * Time.unscaledDeltaTime);
            _pct.text = $"{Mathf.RoundToInt(_progress * 100)}%";
        }
    }

    /// <summary>05_Home: Main hub matching the One Piece city layout with real backgrounds, hero showcase, and full navigation.</summary>
    public sealed class MainHubScreen : UIScreen
    {
        private static readonly Color Glass = new Color(0.07f, 0.10f, 0.19f, 0.63f);
        private Text _playerLine, _level, _gold, _gem, _clock, _stamina, _stageSub, _teamPower;
        private GameObject _signInDot, _mailDot;
        private RectTransform _expFill;
        private RawImage _showcase;
        private GameObject _luffy;
        private int _showcaseIdx = -1;
        private float _nextTimerUpdate;

        protected override Color Background => Color.clear;

        protected override void Build(RectTransform root)
        {
            var world = root.gameObject.AddComponent<HubWorldVisibility>().Bind(App.HubPreviewWorld, App.transform);
            _luffy = world != null ? world.transform.Find("Luffy")?.gameObject : null;
            if (world == null) UIAssets.PlaceBg(root, "home_bg");
            _showcase = UIAssets.PlaceTexture(root, "HeroShowcase", UIAssets.HeroSplash(1001),
                new Vector2(0.24f, 0f), new Vector2(0.55f, 0.89f));
            _showcase.enabled = _luffy == null;
            ArtButton(root, "Đổi tướng", "cycle", CycleShowcase).At(.347f, .328f, .402f, .424f);

            var profile = UIFactory.Rect(root, "Profile", new Vector2(.042f, .875f), new Vector2(.257f, .974f));
            var profileStrip = UIAssets.LoadSprite("Home/profile_strip");
            if (profileStrip != null)
                UIAssets.PlaceSprite(profile, "NameStrip", profileStrip, new Vector2(0f, .42f), Vector2.one, false);
            var avatar = UIFactory.Button(root, "Hồ sơ", Route("Hồ sơ", () => App.UI.Push(new AvatarProfileScreen())), Color.clear, 14)
                .At(.008f, .862f, .078f, .989f);
            avatar.GetComponentInChildren<Text>().enabled = false;
            Art(avatar.transform, "avatar", new Vector2(.08f, .08f), new Vector2(.92f, .92f));
            Art(avatar.transform, "profile", Vector2.zero, Vector2.one);
            var levelBadge = UIFactory.Rect(root, "LevelBadge", new Vector2(.009f, .946f), new Vector2(.030f, .989f));
            Art(levelBadge, "level", Vector2.zero, Vector2.one);
            _level = HubLabel(levelBadge, "17", 14, TextAnchor.MiddleCenter);
            var defaultName = App.HubPreviewWorld != null ? "Thuyền trưởng  <color=#FFD95A>VIP 1</color>" : "Thuyền trưởng";
            _playerLine = HubLabel(profile, defaultName, 20, TextAnchor.MiddleLeft).At(.18f, .54f, .98f, 1f);
            var track = UIFactory.Panel(profile, "Experience", Glass, new Vector2(.19f, .46f), new Vector2(.90f, .54f));
            _expFill = UIFactory.Panel(track, "Progress", UIFactory.Gold, Vector2.zero, new Vector2(.73f, 1f));
            Art(profile, "power", new Vector2(.21f, .03f), new Vector2(.33f, .44f));
            _teamPower = HubLabel(profile, "39,306", 19, TextAnchor.MiddleLeft, new Color(1f, .74f, .45f))
                .At(.34f, 0f, .98f, .45f);
            Shortcut(root, "Ưu đãi đầu", "first", .299f, .93f, () => App.UI.Push(new TopUpScreen()));
            Shortcut(root, "Tiền đầu", "topup", .363f, .93f, () => App.UI.Push(new TopUpScreen()));

            _gold = Currency(root, "Beli", "beli", "2497.4K", .716f, .847f);
            _gem = Currency(root, "Kim cương", "gem", "2903", .856f, .991f);
            _clock = HubLabel(root, "", 16, TextAnchor.MiddleRight).At(.79f, .899f, .982f, .935f);

            _stamina = HubLabel(root, "", 14, TextAnchor.MiddleLeft).At(.72f, .899f, .84f, .935f);

            var quest = UIFactory.Panel(root, "QuestCard", Glass, new Vector2(0f, .745f), new Vector2(.26f, .852f));
            var expReward = UIFactory.Panel(quest, "ExperienceReward", new Color(.39f, .23f, .65f, .88f),
                new Vector2(.104f, .055f), new Vector2(.302f, .94f));
            HubLabel(expReward, "<i>EXP</i>", 24, TextAnchor.MiddleCenter, new Color(.91f, .58f, 1f)).At(0f, .23f, 1f, 1f);
            HubLabel(expReward, "50.0K", 13, TextAnchor.MiddleCenter).At(0f, 0f, 1f, .25f);
            HubLabel(quest, "Dùng thử người mới", 17, TextAnchor.MiddleLeft, UIFactory.Gold).At(.33f, .62f, .98f, .99f);
            HubLabel(quest, "Vượt ải Chiến dịch\nđể nhận thưởng", 15, TextAnchor.MiddleLeft).At(.33f, .08f, .85f, .62f);
            ArtButton(quest, "Go >>", "quest_go", Route("Chiến dịch", () => App.UI.Push(new CampaignMapScreen())))
                .At(.79f, .05f, .98f, .39f);

            Shortcut(root, "Mua sắm", "market", .049f, .676f, () => App.UI.Push(new ShopScreen()));
            Shortcut(root, "Thời gian", "time", .118f, .676f, () => App.UI.Push(new AvatarProfileScreen()));
            Shortcut(root, "Câu cá", "fish", .049f, .566f);
            Shortcut(root, "Vượt qua", "skip", .695f, .839f, () => App.UI.Push(new CampaignMapScreen()));
            Shortcut(root, "Quỹ", "fund", .763f, .839f, () => App.UI.Push(new TopUpScreen()));
            Shortcut(root, "Sự Kiện", "events", .831f, .839f, () => App.UI.Push(new TopUpScreen()), true);
            Shortcut(root, "Thưởng", "rewards", .899f, .839f);
            Shortcut(root, "Cửa Hàng", "shop", .967f, .839f, () => App.UI.Push(new ShopScreen()));
            Shortcut(root, "Ước mơ", "wish", .627f, .713f);
            Shortcut(root, "Nạp Tiền", "events", .695f, .713f, () => App.UI.Push(new TopUpScreen()));
            Shortcut(root, "Đăng nhập", "signin", .763f, .713f, () => App.UI.Push(new SignInScreen()));
            _signInDot = RedDot(root, .784f, .745f);
            Shortcut(root, "Máy Chủ", "crew", .831f, .713f);
            Shortcut(root, "1000 Vé", "thousand", .899f, .713f);

            ArtButton(root, "Arena", "arena", Route("Arena", () => App.UI.Push(new ArenaScreen())))
                .At(.634f, .435f, .778f, .632f);
            ArtButton(root, "Adventure", "adventure", Route("Adventure", () => App.UI.Push(new AdventureMapScreen())))
                .At(.579f, .198f, .760f, .398f);
            ArtButton(root, "Set Sail", "set_sail", Route("Set Sail", () => App.UI.Push(new CampaignMapScreen())))
                .At(.747f, .251f, .941f, .546f);
            _stageSub = HubLabel(root, "2-10", 19, TextAnchor.MiddleCenter).At(.787f, .207f, .850f, .252f);
            HubLabel(root, "Summit\nWar", 16, TextAnchor.MiddleCenter).At(.857f, .205f, .934f, .257f);
            var quickFight = UIFactory.Button(root, "Chiến đấu", Route("Chiến đấu", OnQuickFight), Glass, 16)
                .At(.802f, .143f, .907f, .183f);
            quickFight.GetComponentInChildren<Text>().color = UIFactory.Gold;

            ArtButton(root, "Thư", "mail", Route("Thư", () => App.UI.Push(new MailScreen()))).At(.022f, .266f, .065f, .334f);
            _mailDot = RedDot(root, .060f, .325f);
            ArtButton(root, "Bạn bè", "friends", Route("Bạn bè", null)).At(.075f, .266f, .118f, .334f);
            var banner = ArtButton(root, "3D2Y", "banner", Route("3D2Y", () => App.UI.Push(new TopUpScreen())))
                .At(.027f, .099f, .284f, .237f);
            banner.image.preserveAspect = false;
            if (App.HubPreviewWorld != null)
            {
                var bannerClock = UIFactory.Panel(root, "BannerCountdown", Glass, new Vector2(.135f, .105f), new Vector2(.283f, .135f));
                Art(bannerClock, "banner_time", new Vector2(.16f, .08f), new Vector2(.28f, .92f));
                HubLabel(bannerClock, "6d13h26m", 15, TextAnchor.MiddleLeft, new Color(.55f, .96f, .38f))
                    .At(.29f, 0f, 1f, 1f);
                Notice(root, .768f, .577f);
                Notice(root, .922f, .460f);
            }
            var chat = UIFactory.Panel(root, "ChatBar", Glass, new Vector2(.025f, .032f), new Vector2(.287f, .078f));
            Art(chat, "chat", new Vector2(0f, .05f), new Vector2(.24f, .95f));
            HubLabel(chat, "Thế giới", 15, TextAnchor.MiddleCenter).At(0f, 0f, .24f, 1f);
            HubLabel(chat, "Chào mừng Thuyền trưởng!", 15, TextAnchor.MiddleLeft).At(.25f, 0f, .99f, 1f);

            var nav = UIFactory.Panel(root, "BottomNav", Glass, new Vector2(.389f, .032f), new Vector2(.994f, .116f));
            NavButton(nav, "Guild", "guild", 0f, .152f, () => App.UI.Push(new GuildScreen()));
            NavButton(nav, "Đội hình", "formation", .152f, .321f, () => App.UI.Push(new FormationScreen()));
            NavButton(nav, "Cabin", "cabin", .321f, .487f, () => App.UI.Push(new CabinScreen()));
            NavButton(nav, "Túi đồ", "inventory", .487f, .654f, () => App.UI.Push(new InventoryScreen()));
            NavButton(nav, "Tướng", "hero", .654f, .816f, () => App.UI.Push(new HeroListScreen()));
            NavButton(nav, "Triệu hồi", "summon", .816f, 1f, () => App.UI.Push(new GachaScreen()));
            if (App.HubPreviewWorld != null)
                foreach (float x in new[] { .574f, .777f, .875f, .979f })
                    Notice(root, x, .113f);

            UpdateCurrencies();
        }

        private UnityEngine.Events.UnityAction Route(string label, UnityEngine.Events.UnityAction action)
        {
            if (App.HubPreviewWorld != null) return () => App.Toast(label);
            return action ?? (() => App.Toast("Tính năng hiện chưa mở"));
        }

        private Text Currency(Transform root, string label, string asset, string amount, float left, float right)
        {
            var panel = UIFactory.Panel(root, label, Glass, new Vector2(left, .936f), new Vector2(right, .979f));
            Art(panel, asset, new Vector2(0f, 0f), new Vector2(.23f, 1f));
            ArtButton(panel, "+", "plus", Route(label, () => App.UI.Push(new TopUpScreen())))
                .At(.80f, 0f, 1f, 1f);
            return HubLabel(panel, amount, 20, TextAnchor.MiddleCenter).At(.22f, 0f, .81f, 1f);
        }

        private void Shortcut(Transform root, string label, string asset, float x, float y,
            UnityEngine.Events.UnityAction action = null, bool notice = false)
        {
            var button = UIFactory.Button(root, label, Route(label, action), Color.clear, 15)
                .At(x - .031f, y - .055f, x + .031f, y + .046f);
            var text = button.GetComponentInChildren<Text>();
            text.fontStyle = FontStyle.Bold;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.At(0f, -.02f, 1f, .26f);
            text.gameObject.AddComponent<Outline>().effectColor = UIAssets.NavyBar;
            Art(button.transform, asset, new Vector2(.06f, .21f), new Vector2(.94f, 1f));
            text.transform.SetAsLastSibling();
            if (notice && App.HubPreviewWorld != null) Art(button.transform, "notice", new Vector2(.72f, .73f), Vector2.one);
        }

        private void NavButton(Transform nav, string label, string asset, float left, float right,
            UnityEngine.Events.UnityAction action)
        {
            ArtButton(nav, label, asset, Route(label, action)).At(left, -.12f, right, 1.12f);
        }

        private static Text HubLabel(Transform root, string value, int size, TextAnchor alignment, Color? color = null)
        {
            var text = UIFactory.Label(root, value, size, alignment, color);
            text.fontStyle = FontStyle.Bold;
            text.gameObject.AddComponent<Outline>().effectColor = UIAssets.NavyBar;
            return text;
        }

        private static void Notice(Transform root, float x, float y)
        {
            Art(root, "notice", new Vector2(x - .009f, y - .016f), new Vector2(x + .009f, y + .016f));
        }

        private static void Art(Transform root, string asset, Vector2 min, Vector2 max)
        {
            var sprite = UIAssets.LoadSprite("Home/" + asset);
            if (sprite != null) UIAssets.PlaceSprite(root, asset, sprite, min, max);
        }

        private static Button ArtButton(Transform parent, string label, string asset, UnityEngine.Events.UnityAction onClick)
        {
            var sprite = UIAssets.LoadSprite("Home/" + asset);
            var button = UIFactory.Button(parent, label, onClick, sprite != null ? Color.white : Glass, 18);
            if (sprite != null)
            {
                var image = button.GetComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                button.GetComponentInChildren<Text>().enabled = false;
            }
            return button;
        }

        private void CycleShowcase()
        {
            var heroes = App.State.Heroes.All.ToList();
            if (heroes.Count == 0) return;
            _showcaseIdx++;
            if (_showcaseIdx >= heroes.Count) _showcaseIdx = -1;
            UpdateShowcase();
        }

        private void UpdateShowcase()
        {
            var heroes = App.State.Heroes.All.ToList();
            var hasSelection = _showcaseIdx >= 0 && _showcaseIdx < heroes.Count;
            if (_luffy != null) _luffy.SetActive(!hasSelection);
            _showcase.enabled = hasSelection || _luffy == null;
            _showcase.texture = UIAssets.HeroSplash(hasSelection ? heroes[_showcaseIdx].HeroId : 1001);
        }

        /// <summary>Small red badge; shown by <see cref="Refresh"/> when something is waiting (sign-in, mail).</summary>
        private static GameObject RedDot(Transform root, float x, float y)
        {
            var dot = UIFactory.Panel(root, "RedDot", new Color(0.92f, 0.16f, 0.16f, 1f), new Vector2(x - .007f, y - .012f), new Vector2(x + .007f, y + .012f));
            dot.GetComponent<Image>().raycastTarget = false;
            dot.gameObject.SetActive(false);
            return dot.gameObject;
        }

        public override void Refresh()
        {
            var p = App.State.Player.Info;
            if (p == null) return;
            if (_signInDot != null) _signInDot.SetActive(App.State.SignIn != null && !App.State.SignIn.ClaimedToday);
            if (_mailDot != null) _mailDot.SetActive(App.State.UnclaimedMails > 0);
            _playerLine.text = p.Name;
            _level.text = p.Level.ToString();
            _expFill.anchorMax = new Vector2(p.ExpToNext > 0 ? Mathf.Clamp01((float)p.Exp / p.ExpToNext) : 1f, 1f);
            long power = App.State.Formation.Slots.Sum(s => App.State.Heroes.Get(s.HeroUid)?.Power ?? 0);
            _teamPower.text = $"{power:N0}";
            UpdateShowcase();

            var nextStage = App.Config.StageList.FirstOrDefault(s => App.State.Stages.IsUnlocked(App.Config, s.Id) && App.State.Stages.Stars(s.Id) == 0)
                            ?? App.Config.StageList.LastOrDefault();
            // The badge under "Set Sail" only fits a short "chapter-stage" code such as "1-2".
            _stageSub.text = nextStage == null ? "" :
                $"{nextStage.Chapter}-{App.Config.StageList.Where(s => s.Chapter == nextStage.Chapter).ToList().IndexOf(nextStage) + 1}";
            UpdateCurrencies();
        }

        private void UpdateCurrencies()
        {
            var p = App.State.Player.Info;
            if (p != null)
            {
                _gold.text = p.Gold >= 1000 ? $"{p.Gold / 1000.0:0.#}K" : p.Gold.ToString();
                _gem.text = $"{p.Gem:N0}";
                long wait = App.State.SecondsToNextStamina();
                string regen = wait > 0 ? $" (+1 {UIFactory.Countdown(wait)})" : "";
                _stamina.text = $"TL {p.Stamina}/{p.StaminaMax}{regen}";
            }
            _clock.text = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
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
