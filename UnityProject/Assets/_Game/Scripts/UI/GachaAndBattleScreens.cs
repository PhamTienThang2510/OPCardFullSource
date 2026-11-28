using System;
using System.Collections.Generic;
using System.Linq;
using Game.Client.Battle;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>16_summon: Left 4 summon ticket tabs, center Sunny/Luffy banner, bottom x1/x10 + results list.</summary>
    public sealed class GachaScreen : UIScreen
    {
        private Text _info, _bannerTitle, _status;
        private RectTransform _results;
        private Button _x1, _x10;
        private GachaBannerConfig _banner;
        private int _tabIndex = 1; // 0: Near Seas, 1: Far Seas, 2: Friendship, 3: Faction

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "summon_bg");
            _banner = App.Config.BannerList.FirstOrDefault();
            UIAssets.TopBar(root, "Triệu Hồi", App);

            // Left 4 ticket tabs
            string[] tickets = { "NEAR SEAS\nSUMMONING", "FAR SEAS\nSUMMONING", "FRIENDSHIP\nSUMMONING", "FACTION\nSUMMONING" };
            Color[] tabColors = { new Color(0.18f, 0.45f, 0.65f, 0.94f), new Color(0.92f, 0.72f, 0.25f, 0.96f), new Color(0.45f, 0.35f, 0.65f, 0.94f), new Color(0.75f, 0.30f, 0.26f, 0.94f) };
            for (int i = 0; i < tickets.Length; i++)
            {
                int idx = i;
                float y1 = 0.85f - i * 0.16f;
                var b = UIFactory.Button(root, tickets[i], () => { _tabIndex = idx; Refresh(); }, tabColors[i], 15)
                    .At(0.015f, y1 - 0.135f, 0.20f, y1);
                var t = b.GetComponentInChildren<Text>();
                t.fontStyle = FontStyle.Bold;
                if (i == 1) t.color = UIAssets.InkDark;
            }

            // Center hero splash + banner info
            UIAssets.PlaceTexture(root, "SummonHero", UIAssets.HeroSplash(1001), new Vector2(0.24f, 0.24f), new Vector2(0.68f, 0.88f));
            var bannerBox = UIFactory.Panel(root, "BannerBox", new Color(0.06f, 0.09f, 0.16f, 0.82f), new Vector2(0.26f, 0.18f), new Vector2(0.86f, 0.36f));
            _bannerTitle = UIFactory.Label(bannerBox, "", 24, TextAnchor.UpperCenter, UIFactory.Gold).At(0.03f, 0.52f, 0.97f, 0.95f);
            _bannerTitle.fontStyle = FontStyle.Bold;
            _info = UIFactory.Label(bannerBox, "", 19, TextAnchor.LowerCenter, Color.white).At(0.03f, 0.05f, 0.97f, 0.52f);

            // Results panel (right side, appears cleanly when pulling)
            var resPanel = UIFactory.Panel(root, "ResultsPanel", new Color(0.06f, 0.09f, 0.16f, 0.82f), new Vector2(0.65f, 0.38f), new Vector2(0.985f, 0.88f));
            UIFactory.Label(resPanel, "Kết quả triệu hồi", 20, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.03f, 0.88f, 0.97f, 0.99f);
            _results = UIFactory.ScrollList(resPanel, new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.87f), 4f);

            // Bottom x1 and x10 buttons (prefixes kept for UiLoopTests)
            _x1 = UIFactory.Button(root, "Triệu hồi x1", () => Pull(1), new Color(0.75f, 0.88f, 0.98f), 20).At(0.26f, 0.04f, 0.49f, 0.15f);
            _x1.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            _x1.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;

            _x10 = UIFactory.Button(root, "Triệu hồi x10", () => Pull(10), UIAssets.GoldBtn, 20).At(0.54f, 0.04f, 0.77f, 0.15f);
            _x10.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            _x10.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;

            UIFactory.Button(root, "Dàn xếp đề xuất", () => App.UI.Push(new FormationScreen()), UIAssets.NavyBar, 15).At(0.015f, 0.04f, 0.17f, 0.13f);
            _status = UIFactory.Label(root, "", 18, TextAnchor.MiddleCenter, new Color(1f, 0.55f, 0.55f)).At(0.78f, 0.04f, 0.99f, 0.15f);
        }

        public override void Refresh()
        {
            if (_banner == null) { _info.text = "Không có banner"; return; }
            string[] names = { "Near Seas", "Far Seas", "Friendship", "Faction" };
            _bannerTitle.text = $"{names[_tabIndex]} — Đảm bảo Anh hùng 5-sao trong {_banner.PityPulls} lần";
            var gem = App.State.Player.Info?.Gem ?? 0;
            string rates = string.Join("   ", _banner.RarityRates.Select(r => $"{r.Rarity}*: {r.Rate / 100f:0.#}%"));
            _info.text = $"Kim cương: <color=#7FD4FF>{gem:N0}</color>    Bảo hiểm: {App.State.GachaPity}/{_banner.PityPulls}    ({rates})";
            UIFactory.SetButton(_x1, $"Triệu hồi x1 ({_banner.CostGem1})", gem >= _banner.CostGem1);
            UIFactory.SetButton(_x10, $"Triệu hồi x10 ({_banner.CostGem10})", gem >= _banner.CostGem10);
        }

        private void Pull(int count)
        {
            _status.text = "";
            App.Api.GachaPull(_banner.Id, count, r =>
            {
                if (Root == null) return;
                if (!r.Ok) { _status.text = r.Message; return; }
                UIFactory.ClearChildren(_results);
                foreach (var g in r.As<GachaPullResp>().Rewards)
                {
                    var row = UIFactory.Row(_results, 46, g.Rarity >= 5 ? new Color(0.55f, 0.36f, 0.10f) : UIAssets.NavyBar);
                    string what = g.IsNew ? "<color=#7CFF8A>MỚI!</color>" : $"nhận {g.ShardCount} {App.ItemName(g.ShardItemId)}";
                    UIFactory.Label(row, $"{g.Rarity}*  {App.HeroName(g.HeroId)}   {what}", 18).At(0.03f, 0f, 0.97f, 1f);
                }
            });
        }
    }

    /// <summary>15_combat: Overlay during playback: round counter, x1/x2 speed, skip. Transparent so the 3D battle shows.</summary>
    public sealed class BattleHudScreen : UIScreen
    {
        private readonly StageConfig _stage;
        private Text _round;
        private Button _speed;
        private BattlePlaybackController _controller;

        public BattleHudScreen(StageConfig stage) { _stage = stage; }

        protected override Color Background => new Color(0, 0, 0, 0);

        protected override void Build(RectTransform root)
        {
            var bar = UIFactory.Panel(root, "Bar", UIAssets.NavyBar, new Vector2(0, 0.90f), Vector2.one);
            _round = UIFactory.Label(bar, "", 26, TextAnchor.MiddleLeft, UIFactory.Gold).At(0.02f, 0f, 0.60f, 1f);
            _round.fontStyle = FontStyle.Bold;
            _speed = UIFactory.Button(bar, "Tốc độ x1", ToggleSpeed, UIAssets.BlueBtn, 18).At(0.66f, 0.12f, 0.82f, 0.88f);
            UIFactory.Button(bar, "Bỏ qua", () => _controller?.Skip(), UIFactory.DangerColor, 18).At(0.83f, 0.12f, 0.98f, 0.88f);
            SetRound(0);
        }

        public void Bind(BattlePlaybackController controller) => _controller = controller;

        public void SetRound(int round)
        {
            if (_round == null) return;
            int max = App.Config.Battle.MaxRounds;
            _round.text = round <= 0 ? _stage.Name : $"{_stage.Name}   —   Vòng {round}/{max}";
        }

        private void ToggleSpeed()
        {
            if (_controller == null) return;
            _controller.Speed = _controller.Speed > 1.5f ? 1f : 2f;
            UIFactory.SetButton(_speed, $"Tốc độ x{_controller.Speed:0}", true);
        }
    }

    /// <summary>16_victory: Battle result card with Victory/Defeat banner, EXP, rewards, and Return to Hub.</summary>
    public sealed class BattleResultScreen : UIScreen
    {
        private readonly BattleReport _report;
        private readonly StageConfig _stage;

        private readonly string _backLabel;
        public event Action BackRequested;

        public BattleResultScreen(BattleReport report, StageConfig stage, string backLabel = "Về sảnh")
        {
            _report = report;
            _stage = stage;
            _backLabel = backLabel;
        }

        protected override Color Background => new Color(0, 0, 0, 0.65f);

        protected override void Build(RectTransform root)
        {
            var card = UIFactory.Panel(root, "Card", UIAssets.NavyBar, new Vector2(0.25f, 0.12f), new Vector2(0.75f, 0.88f));
            bool win = _report.Win;
            UIFactory.Label(card, win ? "CHIẾN THẮNG" : "THẤT BẠI", 50, TextAnchor.MiddleCenter,
                win ? UIFactory.Gold : new Color(1f, 0.45f, 0.45f)).At(0.05f, 0.78f, 0.95f, 0.96f);
            UIFactory.Label(card, $"{_stage.Name}\nĐánh giá: {UIFactory.Stars(_report.Stars)}    Số vòng: {_report.Rounds}", 24,
                TextAnchor.MiddleCenter).At(0.05f, 0.60f, 0.95f, 0.78f);

            var state = App.State;
            string exp = state.LastExpGained > 0 ? $"<color=#7FD4FF>+{state.LastExpGained} EXP</color>" : "";
            int lvNow = state.Player.Info?.Level ?? 0;
            if (state.LevelBeforeLastBattle > 0 && lvNow > state.LevelBeforeLastBattle)
                exp += $"   <color=#FFD95A>LÊN CẤP! Lv {lvNow}</color>";
            if (exp.Length > 0) UIFactory.Label(card, exp, 24, TextAnchor.MiddleCenter).At(0.05f, 0.50f, 0.95f, 0.60f);

            string rewards = _report.Rewards.Count == 0
                ? "<color=#888888>Không có phần thưởng</color>"
                : string.Join("\n", _report.Rewards.Select(r => $"{App.ItemName(r.ItemId)}  x{r.Count:N0}"));
            UIFactory.Label(card, "Phần thưởng:\n" + rewards, 24, TextAnchor.UpperCenter).At(0.05f, 0.20f, 0.95f, 0.50f);
            var back = UIFactory.Button(card, _backLabel, () => BackRequested?.Invoke(), UIAssets.GoldBtn, 24).At(0.26f, 0.05f, 0.74f, 0.17f);
            back.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            back.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
        }
    }
}