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