using System;
using System.Collections.Generic;
using GameProto.Core.Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    public sealed class GoldExchangeScreen : UIScreen
    {
        private sealed class PackCard
        {
            public GoldPackState Pack;
            public Text Reward, Remaining, Action;
            public Button Button;
            public Image CurrencyIcon;
        }

        private readonly PackCard[] _cards = new PackCard[3];
        private Text _countdown, _status;
        private Button _close, _retry;
        private long _nextFreeAt, _resetAt;
        private bool _loading, _buying, _needsInfo;

        internal override bool ShowsPreviousScreen => true;
        protected override Color Background => new Color(.02f, .03f, .09f, .84f);

        protected override void Build(RectTransform root)
        {
            UIAssets.TopBar(root, "Đổi Vàng", App, showBack: false);
            var board = UIFactory.Rect(root, "GoldBoard", new Vector2(.07f, .055f), new Vector2(.88f, .89f));
            var boardArt = Art(board, "board", 0, 0, 1, 1);
            if (boardArt == null)
                UIFactory.Panel(board, "Parchment", UIAssets.Parchment, new Vector2(.14f, .04f), new Vector2(.96f, .90f));

            Label(board, "Straw Hat Work Crew", 30, new Color(1f, .88f, .56f), .16f, .837f, .49f, .905f, TextAnchor.MiddleLeft);
            _countdown = Label(board, "", 23, Color.white, .60f, .839f, .91f, .895f, TextAnchor.MiddleRight);
            _close = UIFactory.Button(board, "×", () => { if (!_buying) App.UI.Pop(); }, UIAssets.NavyBar, 28)
                .At(.961f, .825f, .999f, .885f);
            _close.name = "GoldExchangeClose";

            BuildCard(board, 1, "Sanji", "Giờ ăn tối", "sanji", .164f);
            BuildCard(board, 2, "Brook", "Buổi hòa nhạc", "brook", .421f);
            BuildCard(board, 3, "Nami", "Sòng bạc", "nami", .678f);
            Art(board, "chopper", .012f, .045f, .218f, .48f);

            _status = Label(board, "", 18, UIAssets.InkDark, .23f, .044f, .914f, .092f);
            _retry = UIFactory.Button(board, "Thử lại", LoadInfo, UIAssets.NavyBar, 18)
                .At(.78f, .045f, .91f, .092f);
            _retry.gameObject.SetActive(false);
            LoadInfo();
        }

        private void BuildCard(RectTransform board, int id, string name, string title, string sprite, float left)
        {
            var card = UIFactory.Rect(board, "GoldPack_" + id, new Vector2(left, .222f), new Vector2(left + .247f, .816f));
            if (Art(card, sprite, 0, 0, 1, 1) == null)
                UIFactory.Panel(card, "PortraitPlaceholder", new Color(.31f, .22f, .18f), Vector2.zero, Vector2.one);

            Label(card, $"{name} · {title}", 23, Color.white, .035f, .198f, .965f, .29f);
            var view = new PackCard();
            view.Reward = Label(card, "—", 25, Color.white, .26f, .105f, .88f, .198f, TextAnchor.MiddleLeft);
            UIAssets.PlaceSprite(card, "Vàng", UIAssets.LoadSprite("Home/beli"), new Vector2(.125f, .115f), new Vector2(.245f, .19f));
            view.Remaining = Label(card, "Còn — lượt", 21, UIAssets.InkDark, .035f, .012f, .965f, .097f);
            view.Button = UIFactory.Button(board, "—", () => Buy(view), UIAssets.GoldBtn, 25)
                .At(left + .032f, .103f, left + .215f, .202f);
            view.Button.name = "GoldBuy_" + id;
            view.Action = view.Button.GetComponentInChildren<Text>();
            view.Action.color = UIAssets.InkDark;
            view.CurrencyIcon = UIAssets.PlaceSprite(view.Button.transform, "Kim cương", UIAssets.LoadSprite("Home/gem"),
                new Vector2(.16f, .12f), new Vector2(.40f, .88f));
            _cards[id - 1] = view;
        }

        private static Image Art(Transform parent, string key, float x, float y, float right, float top)
        {
            var sprite = UIAssets.LoadSprite("GoldExchange/" + key);
            return sprite == null ? null : UIAssets.PlaceSprite(parent, key, sprite,
                new Vector2(x, y), new Vector2(right, top), preserveAspect: false);
        }

        private static Text Label(Transform parent, string value, int size, Color color,
            float x, float y, float right, float top, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var label = UIFactory.Label(parent, value, size, anchor, color).At(x, y, right, top);
            label.fontStyle = FontStyle.Bold;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 12;
            label.resizeTextMaxSize = size;
            return label;
        }

        public override void Tick()
        {
            long now = App.State.ServerNow;
            long seconds = Math.Max(0, _nextFreeAt - now);
            string timer = _nextFreeAt > 0 ? $"Làm mới: <color=#B4FF91>{seconds / 60}m{seconds % 60:00}s</color>" : "Làm mới: —";
            if (_countdown.text != timer) _countdown.text = timer;
            if (!_loading && !_buying && !_needsInfo &&
                ((_nextFreeAt > 0 && now >= _nextFreeAt) || (_resetAt > 0 && now >= _resetAt)))
                LoadInfo();
        }

        private void LoadInfo()
        {
            if (_loading || _buying) return;
            _loading = true;
            _retry.gameObject.SetActive(false);
            if (_nextFreeAt == 0) _status.text = "Đang tải gói Đổi Vàng…";
            Refresh();

            App.Api.GoldInfo(response =>
            {
                if (Root == null) return;
                _loading = false;
                _needsInfo = !response.Ok;
                _retry.gameObject.SetActive(_needsInfo);
                if (response.Ok)
                {
                    var info = response.As<GoldInfoResp>();
                    SetPacks(info.Packs, info.NextFreeAt, info.ResetAt);
                    _status.text = "";
                }
                else
                {
                    _status.text = "Không tải được gói Đổi Vàng.";
                    App.Toast(response.Message);
                }
                Refresh();
            });
        }

        private void Buy(PackCard card)
        {
            if (!card.Button.interactable || card.Pack == null) return;
            _buying = true;
            Refresh();
            App.Api.GoldBuy(card.Pack.Id, response =>
            {
                if (Root == null) return;
                _buying = false;
                if (response.Ok)
                {
                    var result = response.As<GoldBuyResp>();
                    SetPacks(result.Packs, result.NextFreeAt, result.ResetAt);
                    _status.text = $"Đã nhận {result.Gold:N0} Vàng";
                    App.Toast(_status.text);
                }
                else
                {
                    _status.text = response.Code switch
                    {
                        ErrorCodes.InsufficientCurrency => "Không đủ Kim cương.",
                        ErrorCodes.LimitReached => "Gói này đã hết lượt.",
                        _ => response.Message
                    };
                    App.Toast(_status.text);
                    if (response.Code != ErrorCodes.InsufficientCurrency)
                    {
                        LoadInfo();
                        return;
                    }
                }
                Refresh();
            });
        }

        private void SetPacks(List<GoldPackState> packs, long nextFreeAt, long resetAt)
        {
            foreach (var card in _cards) card.Pack = null;
            foreach (var pack in packs)
            {
                if (pack.Id >= 1 && pack.Id <= _cards.Length) _cards[pack.Id - 1].Pack = pack;
            }
            _nextFreeAt = nextFreeAt;
            _resetAt = resetAt;
        }

        public override void Refresh()
        {
            _close.interactable = !_buying;
            foreach (var card in _cards)
            {
                var pack = card.Pack;
                bool paid = pack != null && pack.Cost > 0;
                bool canBuy = !_loading && !_buying && !_needsInfo && pack != null && pack.Left > 0;
                card.Reward.text = pack == null ? "—" : $"+{pack.Gold:N0}";
                card.Remaining.text = pack == null ? "Còn — lượt" : $"Còn {pack.Left} lượt";
                card.Button.interactable = canBuy;
                card.Button.image.color = canBuy ? UIAssets.GoldBtn : Color.gray;
                card.Action.text = pack == null ? "—" : paid ? $"{pack.Cost:N0}" : pack.Left > 0 ? "Nhận miễn phí" : "Đã nhận";
                card.Action.rectTransform.offsetMin = new Vector2(paid ? 42 : 4, 4);
                if (card.CurrencyIcon != null) card.CurrencyIcon.enabled = paid;
            }
        }
    }
}
