using System.Linq;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>10_shop: daily goods from progression.shop (SHOP_LIST / SHOP_BUY), limits reset at the daily reset.</summary>
    public sealed class ShopScreen : UIScreen
    {
        private RectTransform _list;
        private Text _reset;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "shop_bg");
            UIAssets.TopBar(root, "Cửa Hàng", App);

            var banner = UIFactory.Panel(root, "Banner", new Color(0.12f, 0.16f, 0.28f, 0.85f), new Vector2(0.03f, 0.75f), new Vector2(0.97f, 0.88f));
            UIAssets.PlaceTexture(banner, "ShopHero", UIAssets.DecorSplash(1003), new Vector2(0.01f, 0f), new Vector2(0.18f, 1f));
            UIFactory.Label(banner, "<b>Cửa Hàng Hằng Ngày</b>\n<size=17>Mỗi mặt hàng có giới hạn lượt mua, làm mới lúc 00:00.</size>", 24, TextAnchor.MiddleLeft, Color.white)
                .At(0.20f, 0.05f, 0.70f, 0.95f);
            _reset = UIFactory.Label(banner, "", 18, TextAnchor.MiddleRight, UIFactory.Gold).At(0.70f, 0.05f, 0.98f, 0.95f);

            var board = UIFactory.Panel(root, "Board", UIAssets.Parchment, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.74f));
            _list = UIFactory.ScrollList(board, new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.97f), 8f);
            App.Api.ShopList(r => { if (!r.Ok) App.Toast(r.Message); });
        }

        public override void Refresh()
        {
            if (_list == null) return;
            UIFactory.ClearChildren(_list);
            foreach (var g in App.Config.Progression.Shop.Goods)
            {
                int bought = App.State.ShopBought(g.Id);
                int left = g.DailyLimit - bought;
                var row = UIFactory.Row(_list, 84, UIAssets.ParchmentDark);
                row.name = "Good_" + g.Id;
                UIFactory.Label(row, $"<b>{App.ItemName(g.ItemId)} x{g.Count:N0}</b>\n<size=16>Còn {left}/{g.DailyLimit} lượt hôm nay</size>", 21, TextAnchor.MiddleLeft, UIAssets.InkDark)
                    .At(0.03f, 0.05f, 0.62f, 0.95f);
                UIFactory.Label(row, $"{g.Cost:N0} {App.ItemName(g.CostItemId)}", 20, TextAnchor.MiddleRight, UIAssets.InkDark).At(0.60f, 0.05f, 0.78f, 0.95f);
                int id = g.Id;
                var b = UIFactory.Button(row, left > 0 ? "Mua" : "Hết lượt", () => Buy(id), left > 0 ? UIAssets.GoldBtn : UIFactory.DisabledColor, 19)
                    .At(0.80f, 0.18f, 0.97f, 0.82f);
                b.name = "Buy_" + g.Id;
                b.interactable = left > 0;
                b.GetComponentInChildren<Text>().color = UIAssets.InkDark;
                b.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
            }
        }

        private void Buy(int shopId)
        {
            var g = App.Config.Progression.Shop.Goods.First(x => x.Id == shopId);
            App.Api.ShopBuy(shopId, 1, r => App.Toast(r.Ok ? $"Đã mua {App.ItemName(g.ItemId)} x{g.Count:N0}" : r.Message));
        }

        public override void Tick()
        {
            if (_reset != null && App.State.ShopResetAt > 0)
                _reset.text = "Làm mới sau " + UIFactory.Countdown(System.Math.Max(0, App.State.ShopResetAt - App.State.ServerNow));
        }
    }

    /// <summary>11_arena: ladder points/rank/tickets and the opponent list (ARENA_INFO); "Khiêu chiến" plays ARENA_FIGHT.</summary>
    public sealed class ArenaScreen : UIScreen
    {
        private Text _stats;
        private RectTransform _cards;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "arena_bg");
            UIAssets.TopBar(root, "Sân Đấu", App);

            var left = UIFactory.Panel(root, "Ladder", UIAssets.NavyBar, new Vector2(0.01f, 0.04f), new Vector2(0.25f, 0.88f));
            UIFactory.Label(left, "<b>Sân Đấu</b>", 28, TextAnchor.UpperCenter, UIFactory.Gold).At(0.05f, 0.86f, 0.95f, 0.98f);
            _stats = UIFactory.Label(left, "Đang tải...", 21, TextAnchor.UpperLeft, Color.white).At(0.08f, 0.30f, 0.95f, 0.84f);
            UIFactory.Label(left, "Thắng +20 điểm, thua −10.\nThưởng hạng gửi qua Thư mỗi ngày.", 15, TextAnchor.LowerLeft, new Color(0.85f, 0.85f, 0.9f))
                .At(0.08f, 0.04f, 0.95f, 0.28f);

            _cards = UIFactory.Rect(root, "Opponents", new Vector2(0.27f, 0.04f), new Vector2(0.99f, 0.88f));
            App.Api.ArenaInfo(r => { if (!r.Ok) App.Toast(r.Message); });
        }

        public override void Refresh()
        {
            var a = App.State.Arena;
            if (_cards == null || a == null) return;
            UIFactory.ClearChildren(_cards);
            int n = a.Opponents.Count;
            for (int i = 0; i < n; i++)
            {
                float w = 1f / System.Math.Max(3, n);
                OpponentCard(a.Opponents[i], new Vector2(i * w + 0.01f, 0f), new Vector2((i + 1) * w - 0.01f, 1f), a.Tickets > 0);
            }
        }

        public override void Tick()
        {
            var a = App.State.Arena;
            if (_stats == null || a == null) return;
            var arenaCfg = App.Config.Progression.Arena;
            string tierLine = "";
            if (arenaCfg.Tiers.Count > 0)
            {
                var tier = GameProto.Core.Rules.LiveOpsRules.TierRow(arenaCfg, a.Tier);
                tierLine = a.Tier < arenaCfg.Tiers.Count
                    ? $"Bậc {a.Tier}/{arenaCfg.Tiers.Count}: <b>{tier.S_StageName}</b> ({a.TierExp}/{tier.StageExp} EXP)\n"
                    : $"Bậc {a.Tier}/{arenaCfg.Tiers.Count}: <b>{tier.S_StageName}</b> ({a.TierExp:N0} EXP)\n";
            }
            _stats.text = tierLine + $"Điểm: <b>{a.Points:N0}</b>\nHạng: <b>#{a.Rank}</b>\nVé hôm nay: <b>{a.Tickets}/{App.Config.Progression.Arena.TicketsPerDay}</b>\n" +
                          $"Thắng / Thua: {a.Wins} / {a.Losses}\n\n<size=17>Làm mới sau {UIFactory.Countdown(System.Math.Max(0, a.ResetAt - App.State.ServerNow))}</size>";
        }

        private void OpponentCard(ArenaOpponent o, Vector2 min, Vector2 max, bool canFight)
        {
            var card = UIFactory.Panel(_cards, "Opponent_" + o.Id, UIAssets.Parchment, min, max);
            UIFactory.Label(card, $"<b>{o.Name}</b>\n<size=17>Lv.{o.Level} · {o.Points:N0} điểm</size>", 22, TextAnchor.UpperCenter, UIAssets.InkDark)
                .At(0.04f, 0.80f, 0.96f, 0.97f);
            int lead = o.Heroes.Count > 0 ? o.Heroes[0].HeroId : 1001;
            App.Config.Heroes.TryGetValue(lead, out var leadSpec);
            UIAssets.PlaceTexture(card, "Art", UIAssets.HeroArt(leadSpec, lead), new Vector2(0.06f, 0.36f), new Vector2(0.94f, 0.79f));
            var team = string.Join("\n", o.Heroes.Select(h => $"{App.HeroName(h.HeroId)}  Lv.{h.Level} {UIFactory.Stars(h.Star)}"));
            UIFactory.Label(card, $"Lực chiến {o.Power:N0}\n<size=15>{team}</size>", 17, TextAnchor.UpperCenter, UIAssets.InkDark).At(0.04f, 0.14f, 0.96f, 0.35f);
            long id = o.Id;
            string name = o.Name;
            var btn = UIFactory.Button(card, canFight ? "Khiêu chiến" : "Hết vé", () => App.StartArenaFight(id, name, err => App.Toast(err)),
                canFight ? UIAssets.GoldBtn : UIFactory.DisabledColor, 18).At(0.15f, 0.02f, 0.85f, 0.12f);
            btn.name = "Fight_" + o.Id;
            btn.interactable = canFight;
            btn.GetComponentInChildren<Text>().color = UIAssets.InkDark;
        }
    }

    /// <summary>
    /// 17_cabin: idle rewards (IDLE_CLAIM) accumulating from the highest cleared stage, capped at idle.maxSeconds,
    /// plus total-idle-time milestones (IDLE_TIME_CLAIM, TAB_HangupTime).
    /// </summary>
    public sealed class CabinScreen : UIScreen
    {
        private Text _rate, _pending, _total, _next;
        private RectTransform _fill, _timeFill, _list;
        private Button _claim, _timeClaim;
        private int _shownKey = -1;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "cabin_bg");
            UIAssets.TopBar(root, "Cabin Tàu", App);

            var panel = UIFactory.Panel(root, "CabinInfo", UIAssets.NavyBar, new Vector2(0.03f, 0.06f), new Vector2(0.45f, 0.86f));
            UIAssets.PlaceSprite(panel, "Hourglass", UIAssets.LoadSprite("Hook/hourglass"), new Vector2(0.03f, 0.86f), new Vector2(0.14f, 0.98f));
            UIFactory.Label(panel, "<b>Khoang Tàu Chính</b>", 24, TextAnchor.UpperCenter, UIFactory.Gold).At(0.05f, 0.86f, 0.95f, 0.97f);
            _rate = UIFactory.Label(panel, "", 19, TextAnchor.UpperLeft, Color.white).At(0.06f, 0.62f, 0.94f, 0.84f);
            _pending = UIFactory.Label(panel, "", 22, TextAnchor.UpperLeft, Color.white).At(0.06f, 0.33f, 0.94f, 0.60f);
            var track = UIFactory.Panel(panel, "Track", new Color(0f, 0f, 0f, 0.45f), new Vector2(0.06f, 0.24f), new Vector2(0.94f, 0.34f));
            _fill = UIFactory.Panel(track, "Fill", UIFactory.Gold, Vector2.zero, new Vector2(0f, 1f));
            _claim = UIFactory.Button(panel, "Nhận thưởng treo máy", Claim, UIAssets.GoldBtn, 20).At(0.15f, 0.12f, 0.85f, 0.23f);
            _claim.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            var quick = UIFactory.Button(panel, "Đánh nhanh", () => App.UI.Push(new QuickBattleScreen()), UIAssets.BlueBtn, 20).At(0.15f, 0.01f, 0.85f, 0.11f);
            quick.GetComponentInChildren<Text>().color = Color.white;

            var time = UIFactory.Panel(root, "IdleTime", UIAssets.NavyBar, new Vector2(0.47f, 0.06f), new Vector2(0.97f, 0.86f));
            UIAssets.PlaceSprite(time, "Compass", UIAssets.LoadSprite("Hook/compass"), new Vector2(0.02f, 0.85f), new Vector2(0.11f, 0.99f));
            UIFactory.Label(time, "<b>Mốc thời gian treo máy</b>", 24, TextAnchor.UpperCenter, UIFactory.Gold).At(0.10f, 0.88f, 0.90f, 0.98f);
            _total = UIFactory.Label(time, "", 18, TextAnchor.MiddleLeft, Color.white).At(0.04f, 0.80f, 0.96f, 0.88f);
            var tTrack = UIFactory.Panel(time, "Track", new Color(0f, 0f, 0f, 0.45f), new Vector2(0.04f, 0.765f), new Vector2(0.96f, 0.79f));
            _timeFill = UIFactory.Panel(tTrack, "Fill", new Color(0.45f, 0.85f, 1f), Vector2.zero, new Vector2(0f, 1f));
            _next = UIFactory.Label(time, "", 17, TextAnchor.MiddleLeft, new Color(0.8f, 0.9f, 1f)).At(0.04f, 0.69f, 0.96f, 0.765f);
            _list = UIFactory.ScrollList(time, new Vector2(0.03f, 0.17f), new Vector2(0.97f, 0.69f), 4f);
            _timeClaim = UIFactory.Button(time, "Nhận mốc thưởng", ClaimTime, UIAssets.BlueBtn, 20).At(0.25f, 0.03f, 0.75f, 0.15f);
        }

        private void Claim()
        {
            App.Api.IdleClaim(r =>
            {
                if (!r.Ok) { App.Toast(r.Message); return; }
                var resp = r.As<IdleClaimResp>();
                string drops = resp.Items != null && resp.Items.Count > 0
                    ? " + " + string.Join(", ", resp.Items.Select(x => $"{App.ItemName(x.ItemId)} x{x.Count:N0}"))
                    : "";
                App.Toast($"Nhận {resp.Gold:N0} Vàng, {resp.ExpGained:N0} EXP, {resp.HeroExp:N0} EXP tướng{drops} ({UIFactory.Countdown(resp.Seconds)} treo máy)");
            });
        }

        private void ClaimTime()
        {
            App.Api.IdleTimeClaim(r =>
            {
                if (!r.Ok) { App.Toast(r.Message); return; }
                var resp = r.As<IdleTimeClaimResp>();
                var parts = resp.Rewards.Select(x => $"{App.ItemName(x.ItemId)} x{x.Count:N0}").ToList();
                parts.AddRange(resp.NewHeroes.Select(h => $"tướng mới {App.HeroName(h.HeroId)}"));
                App.Toast("Mốc treo máy: " + string.Join(", ", parts));
            });
        }

        public override void Refresh()
        {
            var idle = App.State.Idle;
            if (_list == null || idle == null) return;
            var rows = App.Config.Progression.Idle.TimeRewards;
            int reached = LiveOpsRules.IdleTimeReached(App.Config.Progression, idle.TotalSeconds);
            _timeClaim.interactable = reached > idle.TimeClaimed;
            _timeClaim.GetComponentInChildren<Text>().text = reached > idle.TimeClaimed ? $"Nhận {reached - idle.TimeClaimed} mốc thưởng" : "Chưa đạt mốc mới";

            long minutes = idle.TotalSeconds / 60;
            _total.text = $"Tổng thời gian đã treo: <color=#FFD95A>{minutes / 60} giờ {minutes % 60} phút</color>";
            if (reached < rows.Count)
            {
                var nextRow = rows[reached];
                int prevTime = reached > 0 ? rows[reached - 1].Time : 0;
                _timeFill.anchorMax = new Vector2(Mathf.Clamp01((float)(minutes - prevTime) / Mathf.Max(1, nextRow.Time - prevTime)), 1f);
                _next.text = $"Mốc kế: {nextRow.Time / 60} giờ {nextRow.Time % 60} phút — còn {UIFactory.Countdown(nextRow.Time * 60L - idle.TotalSeconds)} (tính khi nhận thưởng treo máy)";
            }
            else
            {
                _timeFill.anchorMax = Vector2.one;
                _next.text = "Đã đạt mọi mốc thời gian treo máy";
            }

            int key = idle.TimeClaimed + reached * 1000;
            if (_shownKey == key) return;
            _shownKey = key;
            UIFactory.ClearChildren(_list);
            for (int i = 0; i < rows.Count; i++)
            {
                bool claimed = i < idle.TimeClaimed, ready = !claimed && i < reached;
                var row = UIFactory.Row(_list, 40, claimed ? new Color(0.2f, 0.22f, 0.26f, 0.9f) : ready ? new Color(0.25f, 0.45f, 0.3f, 0.95f) : UIFactory.CardColor);
                string what = string.Join(", ", rows[i].Rewards.Select(x => $"{App.ItemName(x.ItemId)} x{x.Count:N0}"));
                UIFactory.Label(row, $"{rows[i].Time / 60}h{rows[i].Time % 60:00}", 17, TextAnchor.MiddleLeft, UIFactory.Gold).At(0.02f, 0f, 0.18f, 1f);
                UIFactory.Label(row, what, 17, TextAnchor.MiddleLeft, Color.white).At(0.18f, 0f, 0.78f, 1f);
                UIFactory.Label(row, claimed ? "Đã nhận" : ready ? "Có thể nhận" : "Chưa đạt", 16, TextAnchor.MiddleRight,
                    claimed ? Color.gray : ready ? new Color(0.5f, 1f, 0.5f) : new Color(0.8f, 0.8f, 0.8f)).At(0.78f, 0f, 0.98f, 1f);
            }
        }

        public override void Tick()
        {
            var idle = App.State.Idle;
            if (_pending == null || idle == null) return;
            var p = App.Config.Progression;
            var rate = new IdleRate { GoldPerHour = idle.GoldPerHour, ExpPerHour = idle.ExpPerHour, HeroExpPerHour = idle.HeroExpPerHour };
            long now = App.State.ServerNow;
            int vip = App.State.Player.Info?.Vip ?? 0;
            var y = LiveOpsRules.IdleYield(p, rate, idle.Since, now, vip);
            _rate.text = $"Tốc độ theo ải cao nhất đã qua:\n• {idle.GoldPerHour:N0} Vàng / giờ\n• {idle.ExpPerHour:N0} EXP / giờ\n• {idle.HeroExpPerHour:N0} EXP tướng / giờ\nTối đa {idle.MaxSeconds / 3600} giờ (theo VIP)";
            _pending.text = $"Đang tích luỹ ({UIFactory.Countdown(y.Seconds)}):\n<b>{y.Gold:N0} Vàng   {y.Exp:N0} EXP   {y.HeroExp:N0} EXP tướng</b>";
            _fill.anchorMax = new Vector2(idle.MaxSeconds > 0 ? Mathf.Clamp01((float)y.Seconds / idle.MaxSeconds) : 0f, 1f);
            bool can = LiveOpsRules.CanClaimIdle(p, idle.Since, now);
            if (_claim.interactable != can) _claim.interactable = can;
        }
    }

    /// <summary>
    /// Đánh nhanh popup: instantly grants 120 minutes of idle income (Vàng + EXP tướng) without spending
    /// accumulated idle time. Free/paid uses per day come from VIPType 10011/10012, price from TAB_PurchaseTimes
    /// row 2 (50/50/50/100/100/100/200/200/200/200/200 KC); server tracks the daily counters and resets at
    /// 00:00 UTC+7. Shown VIP0 defaults until the live counters arrive from the server (CONTRACT pending).
    /// </summary>
    public sealed class QuickBattleScreen : UIScreen
    {
        private static readonly int[] PurchasePrices = { 50, 50, 50, 100, 100, 100, 200, 200, 200, 200, 200 };
        private const int FreeTotalVip0 = 1;
        private const int PaidTotalVip0 = 3;

        private Text _reward, _free, _paid, _price;
        private Button _confirm;
        private int _freeUsed, _paidUsed;

        protected override Color Background => new Color(0.02f, 0.04f, 0.10f, 0.88f);

        protected override void Build(RectTransform root)
        {
            var panel = UIFactory.Panel(root, "QuickBattlePanel", UIAssets.Parchment, new Vector2(0.28f, 0.28f), new Vector2(0.72f, 0.72f));
            UIFactory.Button(panel, "X", () => App.UI.Pop(), UIFactory.DangerColor, 18).At(0.90f, 0.90f, 0.99f, 0.99f);

            UIFactory.Label(panel, "<b>Đánh nhanh</b>", 26, TextAnchor.MiddleCenter, UIAssets.InkDark).At(0.05f, 0.84f, 0.95f, 0.98f);
            _reward = UIFactory.Label(panel, "", 20, TextAnchor.MiddleCenter, UIAssets.InkDark).At(0.08f, 0.64f, 0.92f, 0.84f);
            _free = UIFactory.Label(panel, "", 18, TextAnchor.MiddleLeft, UIAssets.InkDark).At(0.10f, 0.48f, 0.90f, 0.60f);
            _paid = UIFactory.Label(panel, "", 18, TextAnchor.MiddleLeft, UIAssets.InkDark).At(0.10f, 0.36f, 0.90f, 0.48f);
            _price = UIFactory.Label(panel, "", 18, TextAnchor.MiddleLeft, UIAssets.InkDark).At(0.10f, 0.24f, 0.90f, 0.36f);

            _confirm = UIFactory.Button(panel, "Xác nhận", Confirm, UIAssets.GoldBtn, 20).At(0.22f, 0.06f, 0.78f, 0.18f);
            _confirm.GetComponentInChildren<Text>().color = UIAssets.InkDark;
        }

        public override void Refresh()
        {
            var idle = App.State.Idle;
            long goldPreview = idle != null ? idle.GoldPerHour * 2 : 0;
            long heroExpPreview = idle != null ? idle.HeroExpPerHour * 2 : 0;
            // "4 lần quay" is static: 120 phút / 30 phút mỗi lần quay (dropRollSeconds), theo handoff kinh tế —
            // chưa có cấu hình/rơi đồ HangUpReward2 thật trong Shared/Config nên không tính được số liệu rơi.
            _reward.text = $"Nhận ngay 120 phút thu nhập + 4 lần quay\n<b>{goldPreview:N0} Vàng   {heroExpPreview:N0} EXP tướng</b>";

            int freeLeft = System.Math.Max(0, FreeTotalVip0 - _freeUsed);
            int paidLeft = System.Math.Max(0, PaidTotalVip0 - _paidUsed);
            _free.text = $"Lượt miễn phí còn lại: {freeLeft}/{FreeTotalVip0}";
            _paid.text = $"Lượt mua còn lại: {paidLeft}/{PaidTotalVip0}";
            _price.text = _paidUsed < PurchasePrices.Length
                ? $"Giá lượt mua kế tiếp: {PurchasePrices[_paidUsed]:N0} Kim cương"
                : "Đã hết lượt mua hôm nay";

            bool canUse = freeLeft > 0 || paidLeft > 0;
            _confirm.interactable = canUse;
            _confirm.GetComponentInChildren<Text>().text = canUse ? "Xác nhận" : "Hết lượt";
        }

        private void Confirm()
        {
            if (!_confirm.interactable) return;
            App.Toast("Đánh nhanh đang chờ gói tin server (CONTRACT chưa chốt) — chưa cộng thưởng thật.");
        }
    }

    /// <summary>
    /// Offline rewards popup opened from the ship in VoyageWorld.
    /// </summary>
    public sealed class OfflineRewardScreen : UIScreen
    {
        private readonly GameObject _voyageWorld;
        private readonly IdleClaimResp _reward;
        private Text _awayTime, _level, _expAmount, _expGain, _drops;
        private readonly Text[] _rates = new Text[3];
        private readonly Text[] _amounts = new Text[3];
        private readonly RectTransform[] _rewardCards = new RectTransform[3];
        private Image _expFill;
        private float _revealTime;

        private const float RewardPopDelay = .10f;
        private const float RewardPopIn = .17f;
        private const float RewardPopSettle = .10f;

        public OfflineRewardScreen(GameObject voyageWorld, IdleClaimResp reward)
        {
            _voyageWorld = voyageWorld;
            _reward = reward;
        }

        protected override Color Background => new Color(.025f, .045f, .12f, .84f);

        public override void Refresh()
        {
            if (_voyageWorld != null) _voyageWorld.SetActive(true);
            ShowReward();
        }

        public override void OnHide()
        {
            if (_voyageWorld != null) _voyageWorld.SetActive(false);
        }

        protected override void Build(RectTransform root)
        {
            var dismiss = root.gameObject.AddComponent<Button>();
            dismiss.targetGraphic = root.GetComponent<Image>();
            dismiss.transition = Selectable.Transition.None;
            dismiss.onClick.AddListener(() => App.UI.Pop());
            VoyageArt.RewardEffect(root, "Animated water", new Vector2(-.025f, -.035f), new Vector2(1.025f, 1.035f), true);
            UIAssets.PlaceSprite(root, "AFK Earnings", UIAssets.LoadSprite("Hook/earnings_title"),
                new Vector2(.335f, .863f), new Vector2(.745f, .981f));
            var portrait = UIAssets.PlaceSprite(root, "Player portrait frame", UIAssets.LoadSprite("Hook/earnings_portrait_frame"),
                new Vector2(.228f, .765f), new Vector2(.328f, .951f));
            UIAssets.PlaceSprite(portrait.rectTransform, "Player portrait", UIAssets.LoadSprite("Hook/earnings_portrait"),
                new Vector2(.13f, .13f), new Vector2(.87f, .87f));
            _level = VoyageArt.Label(root, "", 21, TextAnchor.MiddleLeft).At(.356f, .789f, .54f, .842f);
            _expGain = VoyageArt.Label(root, "", 21, TextAnchor.MiddleRight, new Color(.48f, 1f, .61f))
                .At(.60f, .789f, .81f, .842f);
            var meter = UIAssets.PlaceSprite(root, "EXP meter", UIAssets.LoadSprite("Hook/earnings_exp_background"),
                new Vector2(.356f, .755f), new Vector2(.812f, .788f), false);
            _expFill = UIAssets.PlaceSprite(meter.rectTransform, "EXP fill", UIAssets.LoadSprite("Hook/earnings_exp_fill"),
                Vector2.zero, Vector2.one, false);
            _expFill.type = Image.Type.Filled;
            _expFill.fillMethod = Image.FillMethod.Horizontal;
            _expAmount = VoyageArt.Label(meter.rectTransform, "", 17).At(0f, 0f, 1f, 1f);
            var time = UIAssets.PlaceSprite(root, "Idle time", UIAssets.LoadSprite("Hook/earnings_time"),
                new Vector2(.19f, .60f), new Vector2(.875f, .662f), false);
            time.color = new Color(.37f, .79f, .93f, .92f);
            _awayTime = UIFactory.Label(time.rectTransform, "", 22, TextAnchor.MiddleCenter).At(0f, 0f, 1f, 1f);

            BuildReward(root, 0, "Vàng", "gold");
            BuildReward(root, 1, "EXP", "exp");
            BuildReward(root, 2, "EXP tướng", "hero_exp");

            // Rơi ngẫu nhiên khi treo máy (HangUpReward2 group) — new per the economy handoff; shown as a
            // plain text line under the 3 reward cards since there is no dedicated art slot for it yet.
            _drops = UIFactory.Label(root, "", 17, TextAnchor.MiddleCenter, new Color(.95f, .88f, .55f)).At(.19f, .255f, .875f, .36f);
        }

        public override void Tick()
        {
            float duration = RewardPopIn + RewardPopSettle + (_rewardCards.Length - 1) * RewardPopDelay;
            if (_revealTime >= duration) return;
            _revealTime += Time.unscaledDeltaTime;
            for (int i = 0; i < _rewardCards.Length; i++)
            {
                float time = _revealTime - i * RewardPopDelay;
                float scale = time <= RewardPopIn
                    ? Mathf.SmoothStep(0f, 1.09f, Mathf.Clamp01(time / RewardPopIn))
                    : Mathf.SmoothStep(1.09f, 1f, Mathf.Clamp01((time - RewardPopIn) / RewardPopSettle));
                _rewardCards[i].localScale = Vector3.one * scale;
            }
        }

        private void BuildReward(Transform root, int index, string name, string iconKey)
        {
            var icon = UIAssets.LoadSprite("Hook/earnings_" + iconKey);
            float rateLeft = .245f + index * .154f;
            var rate = UIFactory.Panel(root, name + " rate", new Color(.04f, .32f, .51f, .7f),
                new Vector2(rateLeft, .674f), new Vector2(rateLeft + .123f, .728f));
            UIAssets.PlaceSprite(rate, "Icon", icon, new Vector2(-.06f, -.12f), new Vector2(.25f, 1.12f));
            _rates[index] = UIFactory.Label(rate, "", 20, TextAnchor.MiddleCenter).At(.23f, 0f, 1f, 1f);

            float left = .184f + index * .119f;
            var slot = UIFactory.Rect(root, name + " slot", new Vector2(left, .365f), new Vector2(left + .109f, .583f));
            var card = UIFactory.Panel(slot, name + " card", new Color(.83f, .73f, 1f), Vector2.zero, Vector2.one);
            card.GetComponent<Image>().raycastTarget = false;
            var fit = card.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = 1f;
            var artwork = UIAssets.LoadSprite("Hook/earnings_card");
            if (artwork != null)
            {
                var inner = UIAssets.PlaceTexture(card, "Card artwork", artwork.texture,
                    new Vector2(.012f, .012f), new Vector2(.988f, .988f), false);
                var uv = UnityEngine.Sprites.DataUtility.GetOuterUV(artwork);
                const float trim = .055f;
                inner.uvRect = new Rect(
                    Mathf.Lerp(uv.x, uv.z, trim), Mathf.Lerp(uv.y, uv.w, trim),
                    (uv.z - uv.x) * (1f - 2f * trim), (uv.w - uv.y) * (1f - 2f * trim));
            }
            UIAssets.PlaceSprite(card, "Icon", icon, new Vector2(.16f, .19f), new Vector2(.84f, .86f));
            var strip = UIFactory.Panel(card, "Quantity", new Color(.09f, .07f, .17f, .68f),
                new Vector2(.012f, .012f), new Vector2(.988f, .25f));
            _amounts[index] = UIFactory.Label(strip, "", 23, TextAnchor.MiddleCenter).At(0f, 0f, 1f, 1f);
            _rewardCards[index] = card;
            card.localScale = Vector3.zero;
        }

        private void ShowReward()
        {
            var idle = _reward.Idle;
            long seconds = _reward.Seconds;
            _awayTime.text = $"Thời gian vắng mặt: {seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
            if (idle != null)
            {
                if (idle.MaxSeconds > 0 && seconds >= idle.MaxSeconds) _awayTime.text += "   •   Max";
                _rates[0].text = $"{idle.GoldPerHour / 60d:0.##}/m";
                _rates[1].text = $"{idle.ExpPerHour / 60d:0.##}/m";
                _rates[2].text = $"{idle.HeroExpPerHour / 60d:0.##}/m";
            }
            _amounts[0].text = UIFactory.Abbreviate(_reward.Gold);
            _amounts[1].text = UIFactory.Abbreviate(_reward.ExpGained);
            _amounts[2].text = UIFactory.Abbreviate(_reward.HeroExp);
            _expGain.text = $"EXP +{UIFactory.Abbreviate(_reward.ExpGained)}";
            _drops.text = _reward.Items != null && _reward.Items.Count > 0
                ? "Rơi thêm: " + string.Join(", ", _reward.Items.Select(x => $"{App.ItemName(x.ItemId)} x{x.Count:N0}"))
                : "";
            var player = _reward.Player ?? App.State.Player.Info;
            if (player == null) return;
            _level.text = $"Cấp độ: {player.Level}";
            _expAmount.text = player.ExpToNext > 0 ? $"{UIFactory.Abbreviate(player.Exp)}/{UIFactory.Abbreviate(player.ExpToNext)}" : "Max";
            _expFill.fillAmount = player.ExpToNext > 0 ? Mathf.Clamp01((float)player.Exp / player.ExpToNext) : 1f;
        }
    }

    /// <summary>18_guild: Guild Hall with member info, Boss, War, and Treasure Hunt.</summary>
    public sealed class GuildScreen : UIScreen
    {
        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "guild_bg");
            UIAssets.TopBar(root, "Bang Hội", App);

            var info = UIFactory.Panel(root, "GuildInfo", UIAssets.NavyBar, new Vector2(0.03f, 0.08f), new Vector2(0.44f, 0.86f));
            UIFactory.Label(info, "<b>Hạm Đội Tự Do</b>\n<size=18>Cấp Bang: 5 · Thành viên: 24/30</size>", 24, TextAnchor.UpperLeft, UIFactory.Gold)
                .At(0.06f, 0.72f, 0.94f, 0.95f);
            UIFactory.Label(info, "• Thuyền trưởng: " + (App.State.Player.Info?.Name ?? "Captain") + "\n• Thông báo: Điểm danh & đánh Boss mỗi ngày!", 19, TextAnchor.UpperLeft, Color.white)
                .At(0.06f, 0.25f, 0.94f, 0.68f);
            var sign = UIFactory.Button(info, "Điểm danh Bang", () => App.Toast("Đã điểm danh Bang Hội hôm nay!"), UIAssets.GoldBtn, 20)
                .At(0.15f, 0.05f, 0.85f, 0.17f);
            sign.GetComponentInChildren<Text>().color = UIAssets.InkDark;

            UIFactory.Button(root, "Boss Bang Hội", () => App.Toast("Boss Bang Hội mở lúc 20:00"), UIAssets.BlueBtn, 22).At(0.48f, 0.56f, 0.72f, 0.82f);
            UIFactory.Button(root, "Chiến Tranh Bang", () => App.Toast("Đăng ký Bang Chiến vào Thứ 6"), new Color(0.82f, 0.36f, 0.26f), 22).At(0.74f, 0.56f, 0.97f, 0.82f);
            UIFactory.Button(root, "Kho Báu Bang", () => App.Toast("Chưa có rương kho báu mới"), new Color(0.32f, 0.66f, 0.45f), 22).At(0.48f, 0.22f, 0.72f, 0.48f);
            UIFactory.Button(root, "Kỹ Năng Bang", () => App.Toast("Tất cả kỹ năng Bang đã đồng bộ"), new Color(0.55f, 0.40f, 0.82f), 22).At(0.74f, 0.22f, 0.97f, 0.48f);
        }
    }

    /// <summary>04_NapTien: Top-up 980 Diamonds promo popup.</summary>
    public sealed class TopUpScreen : UIScreen
    {
        protected override Color Background => new Color(0.02f, 0.04f, 0.10f, 0.88f);

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceTexture(root, "FeaturedHero", UIAssets.DecorSplash(1004), new Vector2(0.02f, 0.02f), new Vector2(0.56f, 0.98f));
            UIFactory.Button(root, "X", () => App.UI.Pop(), UIFactory.DangerColor, 22).At(0.93f, 0.89f, 0.985f, 0.97f);

            var title = UIFactory.Label(root, "<b>Top up 980 Diamonds in total</b>\n<size=22>Claim SSR+ AoE Burst Hero Grand Admiral</size>", 32, TextAnchor.MiddleCenter, Color.white)
                .At(0.32f, 0.68f, 0.95f, 0.88f);
            title.fontStyle = FontStyle.Bold;

            for (int i = 0; i < 3; i++)
            {
                float x0 = 0.34f + i * 0.20f;
                var box = UIFactory.Panel(root, "Tier_" + i, UIAssets.Parchment, new Vector2(x0, 0.36f), new Vector2(x0 + 0.18f, 0.64f));
                var head = UIFactory.Panel(box, "Head", new Color(0.28f, 0.44f, 0.78f), new Vector2(0f, 0.72f), Vector2.one);
                UIFactory.Label(head, "Nhận miễn phí", 18, TextAnchor.MiddleCenter, Color.white);
                UIAssets.PlaceTexture(box, "Icon", UIAssets.DecorPortrait(1004 - i), new Vector2(0.18f, 0.16f), new Vector2(0.82f, 0.68f));
            }

            var pay = UIFactory.Button(root, "Nạp Tiền", () => App.Toast("Tính năng Nạp Tiền đang ở chế độ demo"), UIAssets.GoldBtn, 24)
                .At(0.49f, 0.18f, 0.69f, 0.29f);
            pay.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            pay.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
            UIFactory.Label(root, "Nạp Tiền Đã Thực Hiện: 0", 20, TextAnchor.MiddleLeft, Color.white).At(0.71f, 0.18f, 0.96f, 0.29f);
        }
    }
}
