using System.Collections.Generic;
using System.Linq;
using Game.Client.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    public sealed class LoginScreen : UIScreen
    {
        private InputField _server, _name;
        private Button _login;
        private Text _status;

        protected override void Build(RectTransform root)
        {
            UIFactory.Label(root, "OP CARD — AUTO BATTLE", 54, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.1f, 0.72f, 0.9f, 0.9f);
            var card = UIFactory.Panel(root, "Card", UIFactory.CardColor, new Vector2(0.3f, 0.2f), new Vector2(0.7f, 0.68f));

            UIFactory.Label(card, "Máy chủ", 22).At(0.05f, 0.82f, 0.95f, 0.96f);
            _server = UIFactory.Input(card, ClientSettings.ServerUrl, "ws://host:port/ws").At(0.05f, 0.66f, 0.95f, 0.82f);
            UIFactory.Label(card, "Tên nhân vật", 22).At(0.05f, 0.5f, 0.95f, 0.64f);
            _name = UIFactory.Input(card, ClientSettings.PlayerName, "Player").At(0.05f, 0.34f, 0.95f, 0.5f);
            _name.characterLimit = 24;
            _login = UIFactory.Button(card, "Đăng nhập", OnLogin).At(0.25f, 0.14f, 0.75f, 0.3f);
            _status = UIFactory.Label(card, "", 20, TextAnchor.MiddleCenter, new Color(1f, 0.6f, 0.6f)).At(0.02f, 0.01f, 0.98f, 0.13f);
        }

        private void OnLogin()
        {
            var url = _server.text.Trim();
            if (url.Length == 0) { _status.text = "Nhập địa chỉ máy chủ"; return; }
            _status.color = Color.white;
            _status.text = "Đang kết nối...";
            UIFactory.SetButton(_login, null, false);
            App.ConnectAndLogin(url, _name.text.Trim(), r =>
            {
                if (Root == null) return;
                UIFactory.SetButton(_login, null, true);
                if (r.Ok)
                {
                    App.UI.Replace(new MainHubScreen());
                    return;
                }
                _status.color = new Color(1f, 0.6f, 0.6f);
                _status.text = "Không đăng nhập được: " + r.Message;
            });
        }
    }

    public sealed class MainHubScreen : UIScreen
    {
        private Text _playerLine, _currencies, _status, _teamPower;
        private RectTransform _stageList;
        private readonly Dictionary<int, Button> _stageButtons = new Dictionary<int, Button>();
        private float _nextTimerUpdate;

        protected override void Build(RectTransform root)
        {
            var top = UIFactory.Panel(root, "TopBar", new Color(0.06f, 0.07f, 0.1f, 1f), new Vector2(0, 0.88f), Vector2.one);
            _playerLine = UIFactory.Label(top, "", 30, TextAnchor.MiddleLeft, UIFactory.Gold).At(0.02f, 0f, 0.4f, 1f);
            _currencies = UIFactory.Label(top, "", 26, TextAnchor.MiddleRight).At(0.4f, 0f, 0.98f, 1f);

            var menu = UIFactory.Panel(root, "Menu", UIFactory.CardColor, new Vector2(0.02f, 0.1f), new Vector2(0.3f, 0.86f));
            UIFactory.Label(menu, "Sảnh chính", 28, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.05f, 0.86f, 0.95f, 0.98f);
            UIFactory.Button(menu, "Tướng", () => App.UI.Push(new HeroListScreen())).At(0.08f, 0.68f, 0.92f, 0.82f);
            UIFactory.Button(menu, "Đội hình", () => App.UI.Push(new FormationScreen())).At(0.08f, 0.52f, 0.92f, 0.66f);
            UIFactory.Button(menu, "Triệu hồi", () => App.UI.Push(new GachaScreen())).At(0.08f, 0.36f, 0.92f, 0.5f);
            _teamPower = UIFactory.Label(menu, "", 22, TextAnchor.MiddleCenter).At(0.05f, 0.18f, 0.95f, 0.32f);
            UIFactory.Button(menu, "Đăng xuất", () => App.Logout(), UIFactory.DangerColor).At(0.2f, 0.03f, 0.8f, 0.14f);

            var stages = UIFactory.Panel(root, "Stages", UIFactory.CardColor, new Vector2(0.32f, 0.1f), new Vector2(0.98f, 0.86f));
            UIFactory.Label(stages, "Chiến dịch", 28, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.02f, 0.88f, 0.98f, 0.99f);
            _stageList = UIFactory.ScrollList(stages, new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.87f));
            foreach (var stage in App.Config.StageList)
            {
                var row = UIFactory.Row(_stageList, 90);
                int id = stage.Id;
                var enemies = string.Join(", ", stage.Enemies.Select(e => $"{App.HeroName(e.MonsterId)} Lv{e.Level}"));
                UIFactory.Label(row, $"{stage.Name}\n<size=18>Địch: {enemies}</size>", 24).At(0.02f, 0f, 0.62f, 1f);
                _stageButtons[id] = UIFactory.Button(row, "Chiến đấu", () => OnFight(id)).At(0.68f, 0.15f, 0.98f, 0.85f);
            }

            _status = UIFactory.Label(root, "", 22, TextAnchor.MiddleCenter, new Color(1f, 0.6f, 0.6f)).At(0.3f, 0.01f, 0.98f, 0.09f);
        }

        public override void Refresh()
        {
            var p = App.State.Player.Info;
            if (p == null) return;
            _playerLine.text = p.ExpToNext > 0
                ? $"{p.Name}  <size=22>Lv {p.Level} · {p.Exp}/{p.ExpToNext} EXP</size>"
                : $"{p.Name}  <size=22>Lv {p.Level} (tối đa)</size>";
            UpdateCurrencies();
            long power = App.State.Formation.Slots.Sum(s => App.State.Heroes.Get(s.HeroUid)?.Power ?? 0);
            _teamPower.text = $"Lực chiến đội\n<color=#FFD95A>{power:N0}</color>";

            foreach (var kv in _stageButtons)
            {
                bool open = App.State.Stages.IsUnlocked(App.Config, kv.Key);
                int stars = App.State.Stages.Stars(kv.Key);
                UIFactory.SetButton(kv.Value, open ? $"Chiến đấu  {UIFactory.Stars(stars)}" : "Khoá", open);
            }
        }

        private void UpdateCurrencies()
        {
            var p = App.State.Player.Info;
            if (p == null) return;
            long wait = App.State.SecondsToNextStamina();
            string regen = wait < 0 ? "" : wait == 0 ? " <size=18>(đang hồi)</size>" : $" <size=18>(+1 sau {UIFactory.Countdown(wait)})</size>";
            _currencies.text = $"Vàng {p.Gold:N0}    Kim cương {p.Gem:N0}    Thể lực {p.Stamina}/{p.StaminaMax}{regen}";
        }

        public override void Tick()
        {
            if (Time.unscaledTime < _nextTimerUpdate) return;
            _nextTimerUpdate = Time.unscaledTime + 0.5f;
            UpdateCurrencies();
        }

        private void OnFight(int stageId)
        {
            _status.text = "";
            App.StartBattle(stageId, err => { if (Root != null) _status.text = err; });
        }
    }
}
