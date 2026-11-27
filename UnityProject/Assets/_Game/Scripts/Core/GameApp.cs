using System;
using System.Collections;
using System.Linq;
using Game.Client.Battle;
using Game.Client.Config;
using Game.Client.Core;
using Game.Client.Data;
using Game.Client.Network;
using Game.Client.UI;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Client
{
    /// <summary>
    /// Bootstrap (lives in the Boot scene): loads config, wires services, owns the UI stack and
    /// runs the battle flow: BATTLE_START → load Battle scene → replay report → result screen.
    /// </summary>
    public sealed class GameApp : MonoBehaviour
    {
        public const string BattleSceneName = "Battle";

        public GameConfig Config { get; private set; }
        public StateCache State { get; private set; }
        public GameApi Api { get; private set; }
        public UIStack UI { get; private set; }
        public EventBus Bus { get; private set; }

        private TapFeedback _tapFeedback;
        private Text _toast;
        private float _toastUntil;
        private Text _boot;
        private bool _battleRunning;

        private void Awake()
        {
            Application.runInBackground = true;
            Application.targetFrameRate = 60;
            Bus = new EventBus();
            State = new StateCache();
            var net = new NetworkClient(WsTransportFactory.Create, () => Time.realtimeSinceStartup);
            Api = new GameApi(net, State);
            ServiceLocator.Register(this);
            ServiceLocator.Register(Bus);
            ServiceLocator.Register(State);
            ServiceLocator.Register(Api);

            UIFactory.EnsureEventSystem();
            var canvas = UIFactory.CreateCanvas("UI", 0);
            canvas.transform.SetParent(transform, false);
            UI = new UIStack(this, canvas.transform);

            var toastCanvas = UIFactory.CreateCanvas("Toast", 100);
            toastCanvas.transform.SetParent(transform, false);
            var toastBg = UIFactory.Panel(toastCanvas.transform, "ToastBg", new Color(0, 0, 0, 0), new Vector2(0.2f, 0.02f), new Vector2(0.8f, 0.09f));
            _toast = UIFactory.Label(toastBg, "", 24, TextAnchor.MiddleCenter, Color.white);
            _tapFeedback = new TapFeedback(toastCanvas.transform);
            _boot = UIFactory.Label(canvas.transform, "Đang tải cấu hình...", 30, TextAnchor.MiddleCenter);

            State.Changed += () =>
            {
                Bus.Publish(new StateChanged());
                if (!_battleRunning) UI.RefreshTop();
            };
            Api.ConnectionLost += reason => Toast("Mất kết nối server, đang kết nối lại...");
            Api.Reconnected += () => Toast("Đã kết nối lại");
        }

        private void Start()
        {
            StartCoroutine(ConfigLoader.LoadFromStreamingAssets(cfg =>
            {
                Config = cfg;
                ServiceLocator.Register(cfg);
                Destroy(_boot.gameObject);
                UI.Replace(new LoginScreen());
            }, err =>
            {
                _boot.text = "Lỗi tải cấu hình:\n" + err;
                _boot.color = new Color(1f, 0.5f, 0.5f);
                Debug.LogError("[Boot] " + err);
            }));
        }

        private void Update()
        {
            Api.Tick(Time.unscaledDeltaTime);
            UI?.Top?.Tick();
            _tapFeedback.Tick();
            if (_toast != null && _toast.text.Length > 0 && Time.unscaledTime > _toastUntil) _toast.text = "";
        }

        private void OnDestroy()
        {
            _tapFeedback?.Dispose();
            Api?.Net.Close();
        }

        public void Toast(string message, float seconds = 3f)
        {
            if (_toast == null) return;
            _toast.text = message;
            _toastUntil = Time.unscaledTime + seconds;
        }

        // ------------------------------------------------------------------ session

        public void ConnectAndLogin(string url, string playerName, Action<Response> done)
        {
            ClientSettings.ServerUrl = url;
            ClientSettings.PlayerName = playerName;
            Api.Connect(url, r =>
            {
                if (!r.Ok) { done(r); return; }
                Api.Login(new LoginReq { DeviceId = ClientSettings.DeviceId, Name = playerName }, done);
            });
        }

        public void Logout()
        {
            Api.Logout();
            UI.Replace(new LoginScreen());
        }

        // ------------------------------------------------------------------ battle flow

        public void StartBattle(int stageId, Action<string> onError)
        {
            if (_battleRunning) return;
            Api.StartBattle(stageId, r =>
            {
                if (!r.Ok) { onError?.Invoke(r.Message); return; }
                StartCoroutine(BattleFlow(Config.Stages[stageId]));
            });
        }

        private IEnumerator BattleFlow(StageConfig stage)
        {
            _battleRunning = true;
            var report = State.LastBattle;
            var hud = UI.Push(new BattleHudScreen(stage));

            BattlePlaybackController controller = null;
            bool sceneLoaded = false;
            if (Application.CanStreamedLevelBeLoaded(BattleSceneName))
            {
                var op = SceneManager.LoadSceneAsync(BattleSceneName, LoadSceneMode.Additive);
                while (!op.isDone) yield return null;
                sceneLoaded = true;
                controller = FindFirstObjectByType<BattlePlaybackController>();
            }
            if (controller == null)
                controller = new GameObject("BattlePlayback").AddComponent<BattlePlaybackController>();

            bool finished = false;
            controller.RoundChanged += hud.SetRound;
            controller.Finished += _ => finished = true;
            hud.Bind(controller);
            controller.Play(report, Config);
            while (!finished) yield return null;
            yield return new WaitForSeconds(0.8f);

            UI.Pop(); // HUD
            var result = UI.Push(new BattleResultScreen(report, stage));
            bool back = false;
            result.BackRequested += () => back = true;
            while (!back) yield return null;

            if (sceneLoaded)
            {
                var unload = SceneManager.UnloadSceneAsync(BattleSceneName);
                while (unload != null && !unload.isDone) yield return null;
            }
            else if (controller != null)
            {
                Destroy(controller.gameObject);
            }
            _battleRunning = false;
            UI.Replace(new MainHubScreen());
        }

        // ------------------------------------------------------------------ display helpers

        public string HeroName(int heroId) => Config != null && Config.Heroes.TryGetValue(heroId, out var h) ? h.Name : "Tướng " + heroId;

        public string EquipName(int equipId) => Config != null && Config.Equips.TryGetValue(equipId, out var e) ? e.Name : "Trang bị " + equipId;

        public static string SlotName(string slot)
        {
            switch (slot)
            {
                case EquipSlots.Weapon: return "Vũ khí";
                case EquipSlots.Armor: return "Giáp";
                case EquipSlots.Accessory: return "Phụ kiện";
                default: return slot;
            }
        }

        /// <summary>"+60 ATK, +3% Chí mạng" style summary of an equipment's stats.</summary>
        public string EquipStatsText(int equipId)
        {
            if (Config == null || !Config.Equips.TryGetValue(equipId, out var e)) return "";
            return string.Join(", ", e.Stats.Select(s =>
            {
                var a = Config.AttributeById.TryGetValue(s.AttrId, out var attr) ? attr : null;
                return a != null && a.IsPercent ? $"+{s.Value / 100f:0.#}% {a.Name}" : $"+{s.Value} {a?.Name ?? s.AttrId.ToString()}";
            }));
        }

        public string ItemName(int itemId)
        {
            switch (itemId)
            {
                case ItemIds.Gold: return "Vàng";
                case ItemIds.Gem: return "Kim cương";
                case ItemIds.Stamina: return "Thể lực";
                default:
                    if (ItemIds.IsEquipItem(itemId)) return EquipName(itemId - ItemIds.EquipBase);
                    return itemId > ItemIds.ShardBase ? "Mảnh " + HeroName(itemId - ItemIds.ShardBase) : "Vật phẩm " + itemId;
            }
        }
    }
}
