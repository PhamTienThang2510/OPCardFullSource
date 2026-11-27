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
            var tapTarget = tapNode.gameObject.AddComponent<Image>();
            tapTarget.color = Color.clear;
            var tapArea = tapNode.gameObject.AddComponent<Button>();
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
            var button = circle.gameObject.AddComponent<Button>();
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
            var change = bar.gameObject.AddComponent<Button>();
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

            var shade = layout.Place(root, "Image_bg", Vector2.zero, new Vector2(1f, 0.37f))
                .gameObject.AddComponent<Image>();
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
            var fill = _fill.gameObject.AddComponent<Image>();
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
        private Text _playerLine, _currencies, _clock, _questText, _stageSub, _teamPower;
        private RawImage _showcase;
        private Button _fightBtn;
        private int _showcaseIdx;
        private float _nextTimerUpdate;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "home_bg");

            // Center hero showcase (clickable to cycle owned heroes).
            _showcase = UIAssets.PlaceTexture(root, "HeroShowcase", UIAssets.HeroSplash(1002), new Vector2(0.06f, 0f), new Vector2(0.80f, 1f));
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
            var curBar = UIFactory.Panel(root, "CurrencyBar", UIAssets.NavyBar, new Vector2(0.71f, 0.93f), new Vector2(0.99f, 0.985f));
            _currencies = UIFactory.Label(curBar, "", 19, TextAnchor.MiddleRight, Color.white).At(0.02f, 0.05f, 0.98f, 0.95f);
            _clock = UIFactory.Label(root, "", 15, TextAnchor.MiddleRight, new Color(0.88f, 0.92f, 1f)).At(0.78f, 0.855f, 0.985f, 0.895f);

            // Left quest card + side icons + 3D2Y banner + chat bar.
            var quest = UIFactory.Panel(root, "QuestCard", new Color(0.10f, 0.14f, 0.24f, 0.88f), new Vector2(0f, 0.745f), new Vector2(0.26f, 0.85f));
            _questText = UIFactory.Label(quest, "<b>Dùng thử người mới</b>\n<size=15>Vượt ải Chiến dịch để nhận thưởng</size>", 16, TextAnchor.MiddleLeft, Color.white).At(0.05f, 0.1f, 0.75f, 0.9f);
            ArtButton(quest, "Go >>", "quest_go", () => App.UI.Push(new CampaignMapScreen())).At(0.79f, 0.05f, 0.97f, 0.38f);

            SideCircleBtn(root, "Mua sắm", new Vector2(0.015f, 0.62f), () => App.UI.Push(new ShopScreen()));
            SideCircleBtn(root, "Hồ sơ", new Vector2(0.085f, 0.62f), () => App.UI.Push(new AvatarProfileScreen()));
            SideCircleBtn(root, "Đăng xuất", new Vector2(0.015f, 0.51f), () => App.Logout());

            var banner = UIFactory.Panel(root, "Banner3D2Y", new Color(0.28f, 0.36f, 0.72f, 0.92f), new Vector2(0.027f, 0.10f), new Vector2(0.282f, 0.233f));
            UIFactory.Label(banner, "<b>3D2Y</b>  <size=16>Sự kiện đặc biệt</size>", 22, TextAnchor.MiddleCenter, UIFactory.Gold);
            var chat = UIFactory.Panel(root, "ChatBar", new Color(0.05f, 0.08f, 0.15f, 0.82f), new Vector2(0.025f, 0.03f), new Vector2(0.286f, 0.08f));
            UIFactory.Label(chat, "<color=#7FD4FF>[Thế giới]</color> Chào mừng Thuyền trưởng ra khơi!", 15, TextAnchor.MiddleLeft, Color.white).At(0.03f, 0f, 0.97f, 1f);

            // Right upper shortcut icons.
            TopIcon(root, "Cửa Hàng", new Vector2(0.925f, 0.74f), new Vector2(0.99f, 0.85f), new Color(0.88f, 0.45f, 0.25f), () => App.UI.Push(new ShopScreen()));
            TopIcon(root, "Sự Kiện", new Vector2(0.85f, 0.74f), new Vector2(0.915f, 0.85f), new Color(0.35f, 0.62f, 0.92f), () => App.UI.Push(new TopUpScreen()));
            TopIcon(root, "Thưởng", new Vector2(0.775f, 0.74f), new Vector2(0.84f, 0.85f), new Color(0.65f, 0.42f, 0.88f), () => App.Toast("Đã nhận thưởng điểm danh hôm nay!"));
            TopIcon(root, "Quỹ", new Vector2(0.70f, 0.74f), new Vector2(0.765f, 0.85f), new Color(0.92f, 0.72f, 0.22f), () => App.UI.Push(new TopUpScreen()));

            ArtButton(root, "Arena", "arena", () => App.UI.Push(new ArenaScreen()))
                .At(0.637f, 0.435f, 0.775f, 0.628f);
            ArtButton(root, "Adventure", "adventure", () => App.UI.Push(new AdventureMapScreen()))
                .At(0.581f, 0.199f, 0.752f, 0.393f);
            ArtButton(root, "Set Sail", "set_sail", () => App.UI.Push(new CampaignMapScreen()))
                .At(0.742f, 0.254f, 0.935f, 0.538f);
            _stageSub = UIFactory.Label(root, "", 18, TextAnchor.MiddleCenter, Color.white)
                .At(0.779f, 0.195f, 0.935f, 0.254f);
            _stageSub.gameObject.AddComponent<Outline>().effectColor = UIAssets.NavyBar;

            _fightBtn = UIAssets.SpriteButton(root, "Chiến đấu", OnQuickFight, "Sprites/btn_gold",
                    new Vector4(12, 8, 12, 8), UIAssets.GoldBtn, 18, UIAssets.InkDark)
                .At(0.804f, 0.139f, 0.91f, 0.181f);

            var nav = UIFactory.Panel(root, "BottomNav", new Color(0.12f, 0.1f, 0.18f, 0.68f),
                new Vector2(0.389f, 0.028f), new Vector2(1f, 0.116f));
            ArtButton(nav, "Guild", "guild", () => App.UI.Push(new GuildScreen())).At(0f, 0.03f, 0.147f, 0.97f);
            ArtButton(nav, "Đội hình", "formation", () => App.UI.Push(new FormationScreen())).At(0.147f, 0.03f, 0.319f, 0.97f);
            ArtButton(nav, "Cabin", "cabin", () => App.UI.Push(new CabinScreen())).At(0.319f, 0.03f, 0.481f, 0.97f);
            ArtButton(nav, "Túi đồ", "inventory", () => App.UI.Push(new InventoryScreen())).At(0.481f, 0.03f, 0.655f, 0.97f);
            ArtButton(nav, "Tướng", "hero", () => App.UI.Push(new HeroListScreen())).At(0.655f, 0.03f, 0.807f, 0.97f);
            ArtButton(nav, "Triệu hồi", "summon", () => App.UI.Push(new GachaScreen())).At(0.807f, 0f, 0.985f, 1.16f);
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

        private static Button ArtButton(Transform parent, string label, string asset, UnityEngine.Events.UnityAction onClick)
        {
            var sprite = UIAssets.LoadSprite("Home/" + asset);
            var button = UIFactory.Button(parent, label, onClick, sprite != null ? Color.white : UIAssets.NavyBar, 18);
            if (sprite != null)
            {
                var image = button.GetComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                // The localized artwork includes the visible label.
                button.GetComponentInChildren<Text>().enabled = false;
            }

            return button;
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
