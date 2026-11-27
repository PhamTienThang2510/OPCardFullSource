using System;
using System.Linq;
using Game.Client.Battle;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    public sealed class GachaScreen : UIScreen
    {
        private Text _info, _status;
        private RectTransform _results;
        private Button _x1, _x10;
        private GachaBannerConfig _banner;

        protected override void Build(RectTransform root)
        {
            _banner = App.Config.BannerList.FirstOrDefault();
            Header(root, _banner?.Name ?? "Triệu hồi");
            _info = UIFactory.Label(root, "", 24, TextAnchor.MiddleCenter).At(0.05f, 0.78f, 0.95f, 0.88f);
            _x1 = UIFactory.Button(root, "", () => Pull(1)).At(0.2f, 0.66f, 0.49f, 0.77f);
            _x10 = UIFactory.Button(root, "", () => Pull(10)).At(0.51f, 0.66f, 0.8f, 0.77f);
            _results = UIFactory.ScrollList(root, new Vector2(0.15f, 0.1f), new Vector2(0.85f, 0.64f), 4f);
            _status = UIFactory.Label(root, "", 22, TextAnchor.MiddleCenter, new Color(1f, 0.6f, 0.6f)).At(0.1f, 0.01f, 0.9f, 0.09f);
        }

        public override void Refresh()
        {
            if (_banner == null) { _info.text = "Không có banner"; return; }
            var gem = App.State.Player.Info?.Gem ?? 0;
            string rates = string.Join("   ", _banner.RarityRates.Select(r => $"{r.Rarity}*: {r.Rate / 100f:0.#}%"));
            _info.text = $"Kim cương: <color=#7FD4FF>{gem:N0}</color>    Bảo hiểm: {App.State.GachaPity}/{_banner.PityPulls}\n<size=18>{rates}</size>";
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
                    var row = UIFactory.Row(_results, 46, g.Rarity >= 5 ? new Color(0.45f, 0.32f, 0.1f) : UIFactory.CardColor);
                    string what = g.IsNew ? "<color=#7CFF8A>MỚI!</color>" : $"nhận {g.ShardCount} {App.ItemName(g.ShardItemId)}";
                    UIFactory.Label(row, $"{g.Rarity}*  {App.HeroName(g.HeroId)}   {what}", 24).At(0.03f, 0f, 0.97f, 1f);
                }
            });
        }
    }

    /// <summary>Overlay during playback: round counter, x1/x2 speed, skip. Transparent so the 3D battle shows.</summary>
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
            var bar = UIFactory.Panel(root, "Bar", new Color(0, 0, 0, 0.55f), new Vector2(0, 0.9f), Vector2.one);
            _round = UIFactory.Label(bar, "", 28, TextAnchor.MiddleLeft, UIFactory.Gold).At(0.02f, 0f, 0.6f, 1f);
            _speed = UIFactory.Button(bar, "Tốc độ x1", ToggleSpeed, UIFactory.CardColor).At(0.66f, 0.12f, 0.82f, 0.88f);
            UIFactory.Button(bar, "Bỏ qua", () => _controller?.Skip(), UIFactory.DangerColor).At(0.83f, 0.12f, 0.98f, 0.88f);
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

    public sealed class BattleResultScreen : UIScreen
    {
        private readonly BattleReport _report;
        private readonly StageConfig _stage;

        public event Action BackRequested;

        public BattleResultScreen(BattleReport report, StageConfig stage)
        {
            _report = report;
            _stage = stage;
        }

        protected override Color Background => new Color(0, 0, 0, 0.6f);

        protected override void Build(RectTransform root)
        {
            var card = UIFactory.Panel(root, "Card", UIFactory.PanelColor, new Vector2(0.28f, 0.15f), new Vector2(0.72f, 0.85f));
            bool win = _report.Win;
            UIFactory.Label(card, win ? "CHIẾN THẮNG" : "THẤT BẠI", 54, TextAnchor.MiddleCenter,
                win ? UIFactory.Gold : new Color(1f, 0.45f, 0.45f)).At(0.05f, 0.8f, 0.95f, 0.97f);
            UIFactory.Label(card, $"{_stage.Name}\nĐánh giá: {UIFactory.Stars(_report.Stars)}    Số vòng: {_report.Rounds}", 26,
                TextAnchor.MiddleCenter).At(0.05f, 0.62f, 0.95f, 0.8f);

            var state = App.State;
            string exp = state.LastExpGained > 0 ? $"<color=#7FD4FF>+{state.LastExpGained} EXP</color>" : "";
            int lvNow = state.Player.Info?.Level ?? 0;
            if (state.LevelBeforeLastBattle > 0 && lvNow > state.LevelBeforeLastBattle)
                exp += $"   <color=#FFD95A>LÊN CẤP! Lv {lvNow}</color>";
            if (exp.Length > 0) UIFactory.Label(card, exp, 26, TextAnchor.MiddleCenter).At(0.05f, 0.52f, 0.95f, 0.62f);

            string rewards = _report.Rewards.Count == 0
                ? "<color=#888888>Không có phần thưởng</color>"
                : string.Join("\n", _report.Rewards.Select(r => $"{App.ItemName(r.ItemId)}  x{r.Count:N0}"));
            UIFactory.Label(card, "Phần thưởng:\n" + rewards, 26, TextAnchor.UpperCenter).At(0.05f, 0.2f, 0.95f, 0.51f);
            UIFactory.Button(card, "Về sảnh", () => BackRequested?.Invoke()).At(0.25f, 0.05f, 0.75f, 0.18f);
        }
    }
}
