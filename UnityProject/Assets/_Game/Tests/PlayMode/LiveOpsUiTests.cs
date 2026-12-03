using System;
using System.Collections;
using System.Linq;
using Game.Client.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Client.Tests
{
    /// <summary>
    /// Giai đoạn 3 screens through the real UI against the real server: Hub → Sign-in → Mail → Shop → Cabin → Arena fight
    /// (playback, skip, result) → back to the arena. Any LogError / exception during the run fails the test.
    /// </summary>
    [Category("Integration")]
    public class LiveOpsUiTests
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

        private static Button Find(GameApp app, string nameOrLabel)
        {
            var buttons = app.UI.Top.Root.GetComponentsInChildren<Button>();
            var b = buttons.FirstOrDefault(x => x.name == nameOrLabel || x.name == "Button_" + nameOrLabel)
                    ?? buttons.FirstOrDefault(x => x.GetComponentInChildren<Text>()?.text.StartsWith(nameOrLabel, StringComparison.Ordinal) == true);
            Assert.IsNotNull(b, $"button '{nameOrLabel}' on {app.UI.Top.GetType().Name}");
            return b;
        }

        private static void Click(GameApp app, string nameOrLabel)
        {
            var b = Find(app, nameOrLabel);
            Assert.IsTrue(b.interactable, $"button '{nameOrLabel}' is disabled");
            b.onClick.Invoke();
        }

        private IEnumerator Login(GameApp app)
        {
            Game.Client.Core.ClientSettings.PlayerName = "";
            Click(app, "Chuyển Máy Chủ");
            Click(app, "Nhân vật");
            Click(app, "Alabasta");
            Click(app, "Gợi ý");
            Click(app, "Địa chỉ máy chủ");
            app.UI.Top.Root.GetComponentsInChildren<InputField>().Single().text = _server.WsUrl;
            Click(app, "Xác nhận");
            Click(app, LoginScreen.TapLabel);
            app.UI.Top.Root.GetComponentsInChildren<InputField>().Single().text = "LiveOpsTester";
            Click(app, "Đăng nhập");
            yield return WaitUntil(() => app.UI.Top is MainHubScreen, 20, "hub after login");
        }

        [UnityTest]
        public IEnumerator DailyActivities_Mail_Shop_Arena_ThroughUiButtons()
        {
            SceneManager.LoadScene("Boot");
            GameApp app = null;
            yield return WaitUntil(() => (app = UnityEngine.Object.FindFirstObjectByType<GameApp>()) != null && app.UI?.Top is LoginScreen, 20, "login screen");
            yield return WaitUntil(_server.IsListening, 60, "server");
            yield return Login(app);
            var state = app.State;
            Assert.IsNotNull(state.SignIn, "LOGIN carries signIn");
            Assert.IsFalse(state.SignIn.ClaimedToday);
            Assert.AreEqual(1, state.UnclaimedMails, "welcome mail");

            // Sign-in: day 1 = 5 000 gold.
            Click(app, "Đăng nhập");
            Assert.IsInstanceOf<SignInScreen>(app.UI.Top);
            long gold = state.Player.Info.Gold;
            Click(app, "SignInClaim");
            yield return WaitUntil(() => state.SignIn.ClaimedToday, 10, "sign-in claim");
            Assert.AreEqual(gold + 5000, state.Player.Info.Gold);
            Assert.IsFalse(Find(app, "SignInClaim").interactable, "claim disabled after claiming");
            Click(app, "< Quay lại");

            // Mail: claim everything → +200 gem, +10 000 gold.
            Click(app, "Thư");
            Assert.IsInstanceOf<MailScreen>(app.UI.Top);
            yield return WaitUntil(() => state.Mails.Count == 1, 10, "mail list");
            long gem = state.Player.Info.Gem;
            Click(app, "MailClaimAll");
            yield return WaitUntil(() => state.UnclaimedMails == 0, 10, "mail claim");
            Assert.AreEqual(gem + 200, state.Player.Info.Gem);
            Click(app, "< Quay lại");

            // Shop: buy good #2 (20 000 Beli for 100 Gem) and check the currencies actually moved.
            Click(app, "Cửa Hàng");
            Assert.IsInstanceOf<ShopScreen>(app.UI.Top);
            int goods = app.Config.Progression.Shop.Goods.Count;
            yield return WaitUntil(() => state.ShopGoods.Count == goods, 10, "shop list");
            var good = app.Config.Progression.Shop.Goods.Single(g => g.Id == 2);
            Assert.AreEqual(GameProto.Core.Rules.ItemIds.Gold, good.ItemId, "good #2 pays out Beli");
            Assert.AreEqual(GameProto.Core.Rules.ItemIds.Gem, good.CostItemId, "good #2 costs Gem");
            long goldBeforeBuy = state.Player.Info.Gold;
            long gemBeforeBuy = state.Player.Info.Gem;
            Click(app, "Buy_2");
            yield return WaitUntil(() => state.ShopBought(2) == 1, 10, "shop buy");
            Assert.AreEqual(goldBeforeBuy + good.Count, state.Player.Info.Gold, "Beli credited after buying good #2");
            Assert.AreEqual(gemBeforeBuy - good.Cost, state.Player.Info.Gem, "Gem spent after buying good #2");
            Click(app, "< Quay lại");

            // Lucky wheel ("Câu cá"): free spin, then a paid spin with bait 1004; the light lands and shows the reward card.
            Click(app, "Câu cá");
            Assert.IsInstanceOf<WheelScreen>(app.UI.Top);
            yield return WaitUntil(() => state.Wheels.Count == 2, 10, "wheel info");
            Assert.AreEqual(1, state.Wheels[1].FreeLeft);
            Assert.AreEqual(10, state.Items.Count(1004), "starter bait");
            Click(app, "Quay x1 (Miễn phí)");
            yield return WaitUntil(() => state.Wheels[1].Points == 10, 10, "free spin");
            yield return WaitUntil(() => app.UI.Top.Root.GetComponentsInChildren<Button>().Any(b => b.GetComponentInChildren<Text>()?.text == "Nhận"), 15, "spin reward card");
            Click(app, "Nhận");
            Assert.AreEqual(10, state.Items.Count(1004), "free spin costs no bait");
            yield return null; // the top bar follows StateCache on the next frame
            var currency = app.UI.Top.Root.GetComponentsInChildren<Text>().Single(t => t.text.StartsWith("Beli:", StringComparison.Ordinal)).text;
            StringAssert.Contains($"{state.Player.Info.Gold:N0}", currency, "top bar shows the gold after the spin");
            StringAssert.Contains($"{state.Player.Info.Gem:N0}", currency, "top bar shows the gems after the spin");
            yield return WaitUntil(() => Find(app, "Quay x1").interactable, 5, "spin button enabled");
            Click(app, "Quay x1");
            yield return WaitUntil(() => state.Wheels[1].Points == 20, 10, "paid spin");
            Assert.AreEqual(9, state.Items.Count(1004));
            yield return WaitUntil(() => app.UI.Top.Root.GetComponentsInChildren<Button>().Any(b => b.GetComponentInChildren<Text>()?.text == "Nhận"), 15, "paid spin reward card");
            Click(app, "Nhận");
            Click(app, "< Quay lại");

            // Cabin: idle state is shown; claiming needs 60 s of real time, so the button is still disabled.
            Click(app, "Cabin");
            Assert.IsInstanceOf<CabinScreen>(app.UI.Top);
            yield return null;
            Assert.IsNotNull(state.Idle);
            Assert.AreEqual(300, state.Idle.GoldPerHour);
            Assert.IsFalse(Find(app, "Nhận thưởng treo máy").interactable);
            Assert.AreEqual(0, state.Idle.TotalSeconds);
            Assert.IsFalse(Find(app, "Chưa đạt mốc mới").interactable, "no idle time milestone yet");
            Click(app, "< Quay lại");

            // Voyage: the timer under the ship is the offline idle counter (HH:MM:SS, not claimable before 60 s).
            Click(app, "Set Sail");
            Assert.IsInstanceOf<CampaignMapScreen>(app.UI.Top);
            yield return null;
            var texts = app.UI.Top.Root.GetComponentsInChildren<Text>().Select(t => t.text).ToList();
            Assert.IsTrue(texts.Any(t => System.Text.RegularExpressions.Regex.IsMatch(t, @"^\d\d:\d\d:\d\d$")), "idle timer under the ship");
            Assert.Contains("Đang treo máy", texts);
            long voyageGold = state.Player.Info.Gold;
            Click(app, "IdleClaim");
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreEqual(voyageGold, state.Player.Info.Gold, "nothing to claim yet");
            Assert.IsInstanceOf<CampaignMapScreen>(app.UI.Top);
            app.UI.Pop();

            // Arena: three bots, fight the weakest one (-1), skip, back to the arena with one ticket used.
            Click(app, "Arena");
            Assert.IsInstanceOf<ArenaScreen>(app.UI.Top);
            yield return WaitUntil(() => state.Arena != null && state.Arena.Opponents.Count == 3, 10, "arena info");
            Assert.AreEqual(5, state.Arena.Tickets);
            Click(app, "Fight_-1");
            yield return WaitUntil(() => app.UI.Top is BattleHudScreen, 10, "arena battle HUD");
            Game.Client.Battle.BattlePlaybackController controller = null;
            yield return WaitUntil(() => (controller = UnityEngine.Object.FindFirstObjectByType<Game.Client.Battle.BattlePlaybackController>()) != null && controller.IsPlaying,
                20, "arena playback");
            Assert.AreEqual(state.LastBattle.InitialUnits.Count, controller.Views.Count);
            Click(app, "Bỏ qua");
            yield return WaitUntil(() => app.UI.Top is BattleResultScreen, 20, "arena result");
            Assert.AreEqual(0, state.LastBattle.StageId);
            Click(app, "Về Sân Đấu");
            yield return WaitUntil(() => app.UI.Top is ArenaScreen, 20, "back to arena");
            Assert.AreEqual(4, state.Arena.Tickets);
            Assert.AreEqual(1, state.Arena.Wins + state.Arena.Losses);
        }
    }
}
