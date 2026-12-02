using System;
using System.Collections;
using System.Linq;
using Game.Client.Battle;
using Game.Client.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Client.Tests
{
    /// <summary>
    /// Plays the main loop through the real UI against the real server, by clicking buttons:
    /// Login → Heroes (level up) → Gacha → Formation → Battle (watch, skip) → Result → Hub.
    /// Any LogError / exception during the run fails the test.
    /// </summary>
    [Category("Integration")]
    public class UiLoopTests
    {
        private ServerHarness _server;
        private string _savedServerUrl, _savedName;

        [OneTimeSetUp]
        public void StartServer()
        {
            _server = new ServerHarness();
            if (!_server.TryStart(out var error)) Assert.Ignore(error);
            _savedServerUrl = PlayerPrefs.GetString("gp.serverUrl", "");
            _savedName = PlayerPrefs.GetString("gp.name", "");
        }

        [OneTimeTearDown]
        public void StopServer()
        {
            _server?.Dispose();
            PlayerPrefs.SetString("gp.serverUrl", _savedServerUrl ?? "");
            PlayerPrefs.SetString("gp.name", _savedName ?? "");
            PlayerPrefs.Save();
        }

        private static IEnumerator WaitUntil(Func<bool> condition, float seconds, string what)
        {
            float until = Time.realtimeSinceStartup + seconds;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > until) Assert.Fail("Timed out waiting for " + what);
                yield return null;
            }
        }

        private static Button FindButton(GameApp app, string labelPrefix)
        {
            var root = app.UI.Top.Root;
            var button = root.GetComponentsInChildren<Button>()
                .FirstOrDefault(b => b.GetComponentInChildren<Text>()?.text.StartsWith(labelPrefix, StringComparison.Ordinal) == true);
            Assert.IsNotNull(button, $"button '{labelPrefix}' on {app.UI.Top.GetType().Name}");
            return button;
        }

        private static void Click(GameApp app, string labelPrefix)
        {
            var b = FindButton(app, labelPrefix);
            Assert.IsTrue(b.interactable, $"button '{labelPrefix}' is disabled");
            b.onClick.Invoke();
        }

        [UnityTest]
        public IEnumerator MainLoop_ThroughUiButtons()
        {
            SceneManager.LoadScene("Boot");
            GameApp app = null;
            yield return WaitUntil(() => (app = UnityEngine.Object.FindFirstObjectByType<GameApp>()) != null && app.UI?.Top is LoginScreen, 20, "login screen");
            yield return WaitUntil(_server.IsListening, 60, "server");

            // Login: pick the server, tap to play, enter a name on first login.
            Game.Client.Core.ClientSettings.PlayerName = "";
            Click(app, "Chuyển Máy Chủ");
            Click(app, "Nhân vật");
            Click(app, "Alabasta");
            Click(app, "Gợi ý");
            Click(app, "Địa chỉ máy chủ");
            var inputs = app.UI.Top.Root.GetComponentsInChildren<InputField>();
            Assert.AreEqual(1, inputs.Length, "server url input");
            inputs[0].text = _server.WsUrl;
            Click(app, "Xác nhận");
            Click(app, LoginScreen.TapLabel);
            inputs = app.UI.Top.Root.GetComponentsInChildren<InputField>();
            Assert.AreEqual(1, inputs.Length, "name input");
            inputs[0].text = "UiTester";
            Click(app, "Đăng nhập");
            yield return WaitUntil(() => app.UI.Top is MainHubScreen, 20, "hub after login");
            Assert.AreEqual("UiTester", app.State.Player.Info.Name);

            // Heroes → detail → level up 10
            var harborCamera = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
                .Single(camera => camera.name == "Harbor Camera");
            var hubPosition = harborCamera.transform.position;
            int sceneCount = SceneManager.sceneCount;
            Click(app, "Hồ sơ");
            Assert.IsInstanceOf<AvatarProfileScreen>(app.UI.Top);
            yield return WaitUntil(() => Vector3.Distance(hubPosition, harborCamera.transform.position) > .15f, 5, "profile camera moved");
            Assert.IsTrue(harborCamera.isActiveAndEnabled, "profile shares the hub camera");
            Assert.AreEqual(sceneCount, SceneManager.sceneCount);
            Click(app, "‹  Thông tin cá nhân");
            Assert.IsInstanceOf<MainHubScreen>(app.UI.Top);
            yield return WaitUntil(() => Vector3.Distance(hubPosition, harborCamera.transform.position) < .005f, 5, "hub camera returned");

            Click(app, "Tướng");
            Assert.IsInstanceOf<HeroListScreen>(app.UI.Top);
            Assert.AreEqual(3, app.UI.Top.Root.GetComponentsInChildren<Button>().Count(b => b.name.StartsWith("Card_", StringComparison.Ordinal)), "one card per owned hero");
            Click(app, "Phát");
            Assert.IsInstanceOf<HeroDetailScreen>(app.UI.Top);
            long heroExp = app.State.Items.Count(GameProto.Core.Rules.ItemIds.HeroExpMaterial);
            Click(app, "Lên 10 cấp");
            yield return WaitUntil(() => app.State.Items.Count(GameProto.Core.Rules.ItemIds.HeroExpMaterial) < heroExp, 10, "level up");
            // Equip the starter weapon from the bag through the hero's gear panel.
            var heroUid = app.State.Heroes.All.OrderByDescending(h => h.Power).First().Uid; // first row = highest power
            Click(app, "Đổi");
            yield return WaitUntil(() => app.State.Equips.WornBy(heroUid).Any(), 10, "equip put on");
            Click(app, "< Quay lại");
            Click(app, "< Quay lại");
            Assert.IsInstanceOf<MainHubScreen>(app.UI.Top);

            Click(app, "Túi đồ");
            Assert.IsInstanceOf<InventoryScreen>(app.UI.Top);
            Click(app, "Trang bị");
            Assert.IsTrue(app.UI.Top.Root.GetComponentsInChildren<Text>().Any(t => t.text.Contains("đang mặc")), "worn item listed");
            Click(app, "< Quay lại");

            // Gacha x1
            Click(app, "Triệu hồi");
            Assert.IsInstanceOf<GachaScreen>(app.UI.Top);
            int summonScenes = SceneManager.sceneCount;
            var summonCamera = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
                .Single(camera => camera.name == "Camera");
            var far = summonCamera.transform.localPosition;
            app.UI.Top.Root.GetComponentsInChildren<Button>().Single(button => button.GetComponentInChildren<Text>().text == "near").onClick.Invoke();
            yield return WaitUntil(() => Vector3.Distance(far, summonCamera.transform.localPosition) > .25f, 5, "summon camera moved");
            Assert.AreEqual(summonScenes, SceneManager.sceneCount, "summon tabs share one scene");
            Assert.IsTrue(summonCamera.isActiveAndEnabled);
            app.UI.Top.Root.GetComponentsInChildren<Button>().Single(button => button.GetComponentInChildren<Text>().text == "far").onClick.Invoke();
            Click(app, "Triệu hồi x1");
            yield return WaitUntil(() => app.State.Player.Info.Gem == 900, 10, "gacha");
            yield return WaitUntil(() => app.UI.Top.Root.GetComponentsInChildren<Text>()
                .Any(t => t.text.Contains("Mảnh") || t.text.Contains("MỚI")), 15, "gacha result row");
            // Results can still be animating: their back button unlocks when the reveal ends.
            yield return WaitUntil(() => FindButton(app, "< Quay lại").interactable, 15, "gacha reveal finished");
            Click(app, "< Quay lại"); // results → banner
            Click(app, "< Quay lại"); // banner → hub
            Assert.IsInstanceOf<MainHubScreen>(app.UI.Top);

            // Formation: save the current team
            Click(app, "Đội hình");
            Assert.IsInstanceOf<FormationScreen>(app.UI.Top);
            Click(app, "Lưu đội hình");
            yield return new WaitForSecondsRealtime(0.5f);
            Click(app, "< Quay lại");

            // Sail to stage 101, confirm at the harbor, then watch and skip the deck battle.
            Click(app, "Set Sail");
            Assert.IsInstanceOf<CampaignMapScreen>(app.UI.Top);
            Click(app, "Bắt đầu");
            Assert.IsInstanceOf<FormationScreen>(app.UI.Top);
            yield return WaitUntil(() => SceneManager.GetSceneByPath(GameApp.FormationScenePath).isLoaded, 10, "formation deck");
            Assert.IsFalse(SceneManager.GetSceneByName(GameApp.BattleSceneName).isLoaded);
            yield return WaitUntil(() => GameObject.Find("Formation Models") != null, 10, "3D formation");
            Click(app, "Vào trận");
            yield return WaitUntil(() => app.UI.Top is BattleHudScreen, 10, "battle HUD");
            BattlePlaybackController controller = null;
            yield return WaitUntil(() => (controller = UnityEngine.Object.FindFirstObjectByType<BattlePlaybackController>()) != null && controller.IsPlaying, 10, "playback");
            Assert.IsTrue(SceneManager.GetSceneByName(GameApp.BattleSceneName).isLoaded, "Battle scene loaded additively");
            Assert.IsFalse(SceneManager.GetSceneByPath(GameApp.FormationScenePath).isLoaded);
            Assert.AreEqual(app.State.LastBattle.InitialUnits.Count, controller.Views.Count);
            yield return new WaitForSeconds(2f);
            Assert.Greater(controller.Timeline.Index, 0, "playback advanced");
            Click(app, "Bỏ qua");
            yield return WaitUntil(() => app.UI.Top is BattleResultScreen, 15, "result screen");

            var texts = app.UI.Top.Root.GetComponentsInChildren<Text>().Select(t => t.text).ToList();
            Assert.IsTrue(texts.Contains(app.State.LastBattle.Win ? "CHIẾN THẮNG" : "THẤT BẠI"));
            Assert.AreEqual(54, app.State.Player.Info.Stamina);

            Click(app, "Về bản đồ");
            yield return WaitUntil(() => app.UI.Top is CampaignMapScreen, 10, "campaign after battle");
            Assert.IsFalse(SceneManager.GetSceneByName(GameApp.BattleSceneName).isLoaded, "Battle scene unloaded");
            Click(app, "‹   Cất cánh");
            Assert.IsInstanceOf<MainHubScreen>(app.UI.Top);

            app.Api.Net.Close();
        }
    }
}
