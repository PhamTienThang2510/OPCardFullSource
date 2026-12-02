using System;
using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>7-day sign-in (SIGNIN_CLAIM 1601): one card per day of progression.signIn, today's highlighted.</summary>
    public sealed class SignInScreen : UIScreen
    {
        private RectTransform _days;
        private Button _claim;
        private Text _reset;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "home_bg");
            UIAssets.TopBar(root, "Điểm Danh 7 Ngày", App);

            var board = UIFactory.Panel(root, "Board", UIAssets.NavyBar, new Vector2(0.04f, 0.06f), new Vector2(0.96f, 0.86f));
            UIFactory.Label(board, "Đăng nhập mỗi ngày để nhận quà. Bỏ lỡ ngày nào cũng không mất chuỗi.", 20, TextAnchor.MiddleCenter, Color.white)
                .At(0.02f, 0.86f, 0.98f, 0.97f);
            _days = UIFactory.Rect(board, "Days", new Vector2(0.02f, 0.26f), new Vector2(0.98f, 0.84f));
            _reset = UIFactory.Label(board, "", 18, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.02f, 0.17f, 0.98f, 0.25f);
            _claim = UIFactory.Button(board, "Nhận", Claim, UIAssets.GoldBtn, 24).At(0.38f, 0.03f, 0.62f, 0.15f);
            _claim.name = "SignInClaim";
            _claim.GetComponentInChildren<Text>().color = UIAssets.InkDark;
        }

        private void Claim()
        {
            App.Api.SignInClaim(r =>
            {
                if (!r.Ok) { App.Toast(r.Message); return; }
                var resp = r.As<SignInClaimResp>();
                App.Toast("Đã nhận: " + string.Join(", ", resp.Rewards.Select(x => $"{App.ItemName(x.ItemId)} x{x.Count:N0}")));
            });
        }

        public override void Refresh()
        {
            var s = App.State.SignIn;
            var days = App.Config.Progression.SignIn.Rewards;
            if (_days == null || s == null) return;
            UIFactory.ClearChildren(_days);
            float w = 1f / days.Count;
            for (int i = 0; i < days.Count; i++)
            {
                int day = i + 1;
                bool today = day == s.Day;
                bool done = day < s.Day || (today && s.ClaimedToday);
                var color = today ? UIAssets.GoldBtn : done ? new Color(0.35f, 0.38f, 0.42f, 1f) : UIAssets.Parchment;
                var card = UIFactory.Panel(_days, "Day_" + day, color, new Vector2(i * w + 0.005f, 0f), new Vector2((i + 1) * w - 0.005f, 1f));
                UIFactory.Label(card, $"<b>Ngày {day}</b>", 22, TextAnchor.UpperCenter, UIAssets.InkDark).At(0.02f, 0.80f, 0.98f, 0.97f);
                UIFactory.Label(card, string.Join("\n", days[i].Select(x => $"{App.ItemName(x.ItemId)}\nx{x.Count:N0}")), 17, TextAnchor.MiddleCenter, UIAssets.InkDark)
                    .At(0.02f, 0.18f, 0.98f, 0.78f);
                if (done) UIFactory.Label(card, "Đã nhận", 16, TextAnchor.LowerCenter, Color.white).At(0f, 0.02f, 1f, 0.16f);
            }
            _claim.interactable = !s.ClaimedToday;
            _claim.GetComponentInChildren<Text>().text = s.ClaimedToday ? "Đã nhận hôm nay" : $"Nhận quà Ngày {s.Day}";
        }

        public override void Tick()
        {
            var s = App.State.SignIn;
            if (_reset != null && s != null)
                _reset.text = "Ngày mới sau " + UIFactory.Countdown(Math.Max(0, s.NextResetAt - App.State.ServerNow));
        }
    }

    /// <summary>Mailbox (MAIL_LIST 1701 / MAIL_CLAIM 1702): list on the left, selected mail with attachments on the right.</summary>
    public sealed class MailScreen : UIScreen
    {
        private RectTransform _list, _detail;
        private long _selected;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "inventory_bg");
            UIAssets.TopBar(root, "Hộp Thư", App);

            var left = UIFactory.Panel(root, "MailList", UIAssets.NavyBar, new Vector2(0.02f, 0.04f), new Vector2(0.40f, 0.88f));
            _list = UIFactory.ScrollList(left, new Vector2(0.03f, 0.13f), new Vector2(0.97f, 0.98f), 6f);
            var all = UIFactory.Button(left, "Nhận tất cả", () => Claim(0), UIAssets.GoldBtn, 20).At(0.2f, 0.02f, 0.8f, 0.11f);
            all.name = "MailClaimAll";
            all.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            _detail = UIFactory.Panel(root, "MailDetail", UIAssets.Parchment, new Vector2(0.42f, 0.04f), new Vector2(0.98f, 0.88f));
            App.Api.MailList(r => { if (!r.Ok) App.Toast(r.Message); });
        }

        private void Claim(long mailId)
        {
            App.Api.MailClaim(mailId, r =>
            {
                if (!r.Ok) { App.Toast(r.Message); return; }
                var resp = r.As<MailClaimResp>();
                App.Toast(resp.Rewards.Count == 0 ? "Đã đọc thư" : "Đã nhận: " + string.Join(", ", resp.Rewards.Select(x => $"{App.ItemName(x.ItemId)} x{x.Count:N0}")));
            });
        }

        public override void Refresh()
        {
            if (_list == null) return;
            var mails = App.State.Mails;
            if (_selected == 0 || mails.All(m => m.Id != _selected)) _selected = mails.FirstOrDefault()?.Id ?? 0;

            UIFactory.ClearChildren(_list);
            foreach (var m in mails)
            {
                var row = UIFactory.Row(_list, 70, m.Id == _selected ? UIAssets.GoldBtn : m.Claimed ? UIFactory.CardColor : UIAssets.BlueBtn);
                var date = DateTimeOffset.FromUnixTimeSeconds(m.CreatedAt).ToOffset(TimeSpan.FromMinutes(App.Config.Progression.DailyResetUtcOffsetMinutes));
                UIFactory.Label(row, $"<b>{m.Title}</b>\n<size=15>{date:dd/MM HH:mm}{(m.Claimed ? " · đã nhận" : m.Attachments.Count > 0 ? " · có quà" : "")}</size>", 18,
                    TextAnchor.MiddleLeft, m.Id == _selected ? UIAssets.InkDark : Color.white).At(0.04f, 0f, 0.98f, 1f);
                long id = m.Id;
                var select = UIFactory.Button(row, "", () => { _selected = id; Refresh(); }, new Color(0, 0, 0, 0), 12);
                select.name = "Mail_" + m.Id;
                UIFactory.Stretch((RectTransform)select.transform);
            }

            UIFactory.ClearChildren(_detail);
            var mail = mails.FirstOrDefault(m => m.Id == _selected);
            if (mail == null)
            {
                UIFactory.Label(_detail, "Hộp thư trống", 24, TextAnchor.MiddleCenter, UIAssets.InkDark);
                return;
            }
            UIFactory.Label(_detail, $"<b>{mail.Title}</b>", 28, TextAnchor.UpperLeft, UIAssets.InkDark).At(0.04f, 0.84f, 0.96f, 0.97f);
            UIFactory.Label(_detail, mail.Body, 20, TextAnchor.UpperLeft, UIAssets.InkDark).At(0.04f, 0.45f, 0.96f, 0.83f);
            if (mail.Attachments.Count > 0)
                UIFactory.Label(_detail, "Quà đính kèm:\n" + string.Join("\n", mail.Attachments.Select(x => $"• {App.ItemName(x.ItemId)} x{x.Count:N0}")), 20,
                    TextAnchor.UpperLeft, UIAssets.InkDark).At(0.04f, 0.16f, 0.96f, 0.44f);
            var claim = UIFactory.Button(_detail, mail.Claimed ? "Đã nhận" : mail.Attachments.Count > 0 ? "Nhận quà" : "Đánh dấu đã đọc",
                () => Claim(mail.Id), mail.Claimed ? UIFactory.DisabledColor : UIAssets.GoldBtn, 20).At(0.35f, 0.03f, 0.65f, 0.13f);
            claim.name = "MailClaim";
            claim.interactable = !mail.Claimed;
            claim.GetComponentInChildren<Text>().color = UIAssets.InkDark;
        }
    }

    /// <summary>
    /// Nhiệm vụ ngày + điểm năng động (handoff 2026-12-02-nhiem-vu-ngay.md mục 4). CONTRACT (danh sách/nhận
    /// nhiệm vụ/mở rương) và các sự kiện đếm (login, gacha_pull, arena_fight…) chưa chốt, nên tiến độ/điểm/rương
    /// ở đây là state cục bộ trên máy (<see cref="DailyMissionData"/>), không gọi App.Api — demo đúng luật hiển
    /// thị/thứ tự/3-trạng-thái nút, chờ Kiến trúc sư+Server nối dây thật rồi thay state này bằng App.State.
    /// </summary>
    public sealed class DailyMissionScreen : UIScreen
    {
        private RectTransform _fill, _chests, _list;
        private Text _points, _reset;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "inventory_bg");
            UIAssets.TopBar(root, "Nhiệm Vụ Ngày", App);

            var board = UIFactory.Panel(root, "Board", UIAssets.NavyBar, new Vector2(0.03f, 0.05f), new Vector2(0.97f, 0.87f));
            UIFactory.Label(board, "Điểm năng động", 18, TextAnchor.MiddleLeft, Color.white).At(0.03f, 0.89f, 0.40f, 0.97f);
            _reset = UIFactory.Label(board, "", 16, TextAnchor.MiddleRight, UIFactory.Gold).At(0.40f, 0.89f, 0.97f, 0.97f);

            var track = UIFactory.Panel(board, "ScoreTrack", new Color(0f, 0f, 0f, 0.35f), new Vector2(0.03f, 0.80f), new Vector2(0.97f, 0.87f));
            _fill = UIFactory.Panel(track, "Fill", UIFactory.Gold, Vector2.zero, new Vector2(0f, 1f));
            _points = UIFactory.Label(board, "", 15, TextAnchor.MiddleCenter, UIAssets.InkDark).At(0.03f, 0.80f, 0.97f, 0.87f);
            _chests = UIFactory.Rect(board, "Chests", new Vector2(0.03f, 0.785f), new Vector2(0.97f, 0.885f));

            _list = UIFactory.ScrollList(board, new Vector2(0.015f, 0.02f), new Vector2(0.985f, 0.76f), 6f);
        }

        private void ClaimMission(int id)
        {
            var m = DailyMissionData.Missions.First(x => x.Id == id);
            if (DailyMissionData.Claimed.Contains(id) || m.Progress < m.Need) return;
            DailyMissionData.Claimed.Add(id);
            App.Toast("Đã nhận: " + m.Reward);
            Refresh();
        }

        private void OpenChest(int index)
        {
            int threshold = DailyMissionData.ChestThresholds[index];
            if (DailyMissionData.ChestOpened[index]) { App.Toast("Đã mở rương này."); return; }
            if (DailyMissionData.TotalPoints() < threshold) { App.Toast("Chưa đủ điểm."); return; }
            DailyMissionData.ChestOpened[index] = true;
            App.Toast($"Đã mở rương {threshold}: {DailyMissionData.ChestRewards[index]}");
            Refresh();
        }

        private void GoTo(DailyMissionData.Mission m)
        {
            if (m.OpenScreen != null) App.UI.Push(m.OpenScreen());
        }

        public override void Refresh()
        {
            if (_list == null) return;
            int level = App.State.Player.Info?.Level ?? 1;
            int points = DailyMissionData.TotalPoints();
            _fill.anchorMax = new Vector2(Mathf.Clamp01(points / 100f), 1f);
            _points.text = $"{points}/135 điểm";

            UIFactory.ClearChildren(_chests);
            for (int i = 0; i < DailyMissionData.ChestThresholds.Length; i++)
            {
                int threshold = DailyMissionData.ChestThresholds[i];
                bool opened = DailyMissionData.ChestOpened[i];
                bool reached = points >= threshold;
                float cx = 0.1f + 0.8f * (threshold / 100f);
                int index = i;
                var chest = UIFactory.Button(_chests, opened ? "<b>✓</b>" : threshold.ToString(), () => OpenChest(index),
                    opened ? UIFactory.DisabledColor : reached ? UIAssets.GoldBtn : UIAssets.NavyBar, 16)
                    .At(cx - 0.05f, 0f, cx + 0.05f, 1f);
                chest.interactable = reached && !opened;
            }

            UIFactory.ClearChildren(_list);
            var ordered = DailyMissionData.Missions
                .Where(m => m.OpenLevel <= level)
                .OrderBy(m => DailyMissionData.Claimed.Contains(m.Id) ? 2 : m.Progress >= m.Need ? 0 : 1);
            foreach (var m in ordered)
            {
                var row = UIFactory.Row(_list, 78, UIFactory.CardColor);
                bool claimed = DailyMissionData.Claimed.Contains(m.Id);
                bool ready = !claimed && m.Progress >= m.Need;
                UIFactory.Label(row, $"<b>{m.Name}</b>\n<size=15><color=#CFCFCF>{Math.Min(m.Progress, m.Need)}/{m.Need} · +{m.Points} điểm</color></size>",
                    18, TextAnchor.MiddleLeft, Color.white).At(0.03f, 0f, 0.56f, 1f);
                UIFactory.Label(row, m.Reward, 15, TextAnchor.MiddleLeft, UIFactory.Gold).At(0.57f, 0f, 0.79f, 1f);
                var def = m;
                string label = claimed ? "Đã nhận" : ready ? "Nhận" : "Đi tới";
                Color color = claimed ? UIFactory.DisabledColor : ready ? UIAssets.GoldBtn : UIAssets.BlueBtn;
                UnityEngine.Events.UnityAction onClick = claimed ? null : ready ? (UnityEngine.Events.UnityAction)(() => ClaimMission(def.Id)) : () => GoTo(def);
                var btn = UIFactory.Button(row, label, onClick, color, 15).At(0.81f, 0.16f, 0.97f, 0.84f);
                btn.interactable = !claimed;
            }
        }

        public override void Tick()
        {
            if (_reset == null) return;
            long now = App.State.ServerNow;
            long next = LiveOpsRules.NextResetAt(App.Config.Progression, now);
            _reset.text = "Reset sau " + UIFactory.Countdown(Math.Max(0, next - now));
        }
    }

    /// <summary>
    /// Mock local state cho nhiệm vụ ngày — chờ CONTRACT (list/claim/open-chest) và các sự kiện đếm
    /// (login, gacha_pull, arena_fight…) từ Kiến trúc sư+Server. Dữ liệu 13 nhiệm vụ/5 rương lấy đúng theo
    /// handoff mục 1 (Q24 B: #4 cần 1 lần). <see cref="Mission.Progress"/> không tự tăng (không có sự kiện
    /// thật để nghe) trừ #1 "Đăng nhập", coi như đã xảy ra vì người chơi đang ở trong phiên đăng nhập này.
    /// </summary>
    internal static class DailyMissionData
    {
        public static readonly int[] ChestThresholds = { 20, 40, 60, 80, 100 };

        public static readonly string[] ChestRewards =
        {
            "20 Kim cương + 10.000 Vàng",
            "30 Kim cương + 2 Log Pose",
            "50 Kim cương + 1 Mồi câu",
            "100 Kim cương + 30.000 Vàng",
            "100 Kim cương + 30.000 Vàng",
        };

        public static readonly bool[] ChestOpened = new bool[5];

        public sealed class Mission
        {
            public int Id, OpenLevel, Need, Points, Progress;
            public string Name, Reward;
            public Func<UIScreen> OpenScreen;
        }

        public static readonly List<Mission> Missions = new List<Mission>
        {
            new Mission { Id = 1, Name = "Đăng nhập", OpenLevel = 6, Need = 1, Points = 5, Reward = "20 Kim cương", Progress = 1 },
            new Mission { Id = 2, Name = "Triệu hồi 3 lần", OpenLevel = 6, Need = 3, Points = 10, Reward = "20 Kim cương", OpenScreen = () => new GachaScreen() },
            new Mission { Id = 3, Name = "Đánh Sân đấu 3 trận", OpenLevel = 8, Need = 3, Points = 15, Reward = "2 Vé Sân đấu", OpenScreen = () => new ArenaScreen() },
            new Mission { Id = 4, Name = "Đánh nhanh 1 lần", OpenLevel = 6, Need = 1, Points = 15, Reward = "30 Kim cương", OpenScreen = () => new QuickBattleScreen() },
            new Mission { Id = 5, Name = "Câu cá 3 lần", OpenLevel = 16, Need = 3, Points = 15, Reward = "30 Pha lê thăng cấp", OpenScreen = () => new WheelScreen() },
            new Mission { Id = 6, Name = "Impel Down: thắng hoặc quét 3 lần", OpenLevel = 18, Need = 3, Points = 15, Reward = "30.000 Vàng", OpenScreen = () => new ImpelDownScreen() },
            new Mission { Id = 7, Name = "Đổi Vàng 1 lần", OpenLevel = 18, Need = 1, Points = 10, Reward = "1 Log Pose", OpenScreen = () => new GoldExchangeScreen() },
            new Mission { Id = 8, Name = "Nâng cấp tướng 1 lần", OpenLevel = 25, Need = 1, Points = 10, Reward = "1 Mồi câu", OpenScreen = () => new HeroListScreen() },
            new Mission { Id = 9, Name = "Đánh ải cốt truyện 1 lần", OpenLevel = 12, Need = 1, Points = 10, Reward = "30.000 Vàng", OpenScreen = () => new CampaignMapScreen() },
            new Mission { Id = 10, Name = "Baratie 2 lần", OpenLevel = 15, Need = 2, Points = 10, Reward = "1 Mồi câu", OpenScreen = () => new BaratieScreen() },
            new Mission { Id = 11, Name = "Ghép trang bị 1 lần", OpenLevel = 6, Need = 1, Points = 10, Reward = "30.000 Vàng", OpenScreen = () => new InventoryScreen() },
            new Mission { Id = 12, Name = "Nhận thưởng treo máy 2 lần", OpenLevel = 6, Need = 2, Points = 5, Reward = "30.000 Vàng", OpenScreen = () => new CabinScreen() },
            new Mission { Id = 13, Name = "Mua 1 món ở Cửa hàng", OpenLevel = 6, Need = 1, Points = 5, Reward = "30.000 Vàng", OpenScreen = () => new ShopScreen() },
        };

        public static readonly HashSet<int> Claimed = new HashSet<int>();

        public static int TotalPoints() => Missions.Where(m => Claimed.Contains(m.Id)).Sum(m => m.Points);

        /// <summary>True when the hub red dot should show: a done-unclaimed mission, or a reachable-unopened chest.</summary>
        public static bool HasPending(int level)
        {
            if (Missions.Any(m => m.OpenLevel <= level && !Claimed.Contains(m.Id) && m.Progress >= m.Need)) return true;
            int points = TotalPoints();
            for (int i = 0; i < ChestThresholds.Length; i++)
                if (!ChestOpened[i] && points >= ChestThresholds[i]) return true;
            return false;
        }
    }
}
