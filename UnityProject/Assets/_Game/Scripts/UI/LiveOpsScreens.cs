using System;
using System.Linq;
using GameProto.Core.Protocol;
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
}
