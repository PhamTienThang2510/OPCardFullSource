using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using Game.Client.Data;
using Game.Client.Network;
using GameProto.Core.Battle;
using GameProto.Core.Protocol;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Game.Client.Tests
{
    /// <summary>
    /// End-to-end at the API layer: the real GameProto.Server (see <see cref="ServerHarness"/>),
    /// driven through NetworkClient → GameApi → StateCache with the Editor WebSocket transport:
    /// LOGIN → HERO_LIST → HERO_LEVEL_UP → FORMATION_SET → GACHA_PULL → BATTLE_START.
    /// Skipped when `dotnet` is unavailable.
    /// </summary>
    [Category("Integration")]
    public class ClientServerIntegrationTests
    {
        private ServerHarness _server;
        private readonly Stopwatch _clock = Stopwatch.StartNew();

        [OneTimeSetUp]
        public void StartServer()
        {
            _server = new ServerHarness();
            if (!_server.TryStart(out var error)) Assert.Ignore(error);
        }

        [OneTimeTearDown]
        public void StopServer() => _server?.Dispose();

        [UnityTest]
        public IEnumerator MainLoop_AgainstRealServer()
        {
            var deadline = _clock.Elapsed.TotalSeconds + 60;
            while (!_server.IsListening())
            {
                if (_server.HasExited || _clock.Elapsed.TotalSeconds > deadline) Assert.Fail("Server did not start:\n" + _server.Log);
                yield return null;
            }

            var state = new StateCache();
            var net = new NetworkClient(() => new ClientWsTransport(), () => (float)_clock.Elapsed.TotalSeconds) { TimeoutSeconds = 15f };
            var api = new GameApi(net, state);
            Response last = null;

            IEnumerator Await(Action<Action<Response>> call)
            {
                last = null;
                call(r => last = r);
                var until = _clock.Elapsed.TotalSeconds + 20;
                while (last == null && _clock.Elapsed.TotalSeconds < until)
                {
                    api.Tick(0.016f);
                    yield return null;
                }
                Assert.IsNotNull(last, "no reply");
                Assert.IsTrue(last.Ok, $"msgId {last.MsgId} failed: {last.Code} {last.Message}");
            }

            yield return Await(cb => api.Connect(_server.WsUrl, cb));
            yield return Await(cb => api.Login(new LoginReq { DeviceId = "unity-it-" + Guid.NewGuid().ToString("N"), Name = "Unity" }, cb));
            Assert.IsTrue(state.Player.LoggedIn);
            Assert.AreEqual(3, state.Heroes.Count);
            Assert.AreEqual(10000, state.Player.Info.Gold);

            yield return Await(cb => api.HeroList(cb));
            var striker = state.Heroes.All.Single(h => h.HeroId == 1002);

            yield return Await(cb => api.LevelUp(striker.Uid, 10, cb));
            Assert.AreEqual(11, state.Heroes.Get(striker.Uid).Level);
            Assert.AreEqual(8113, state.Player.Info.Gold); // CONTRACT.md HERO_LEVEL_UP: spends both gold (u_Consume) and hero EXP material 8001 (Exp); progression.json heroExp Level 1..10 gold sum 1887
            Assert.AreEqual(5000 - 537, state.Items.Count(GameProto.Core.Rules.ItemIds.HeroExpMaterial)); // progression.json heroExp Level 1..10 Exp sum 537

            var slots = state.Heroes.All.Select((h, i) => new FormationSlot { Slot = i + 1, HeroUid = h.Uid }).ToList();
            yield return Await(cb => api.SetFormation(slots, cb));
            Assert.AreEqual(3, state.Formation.Slots.Count);

            yield return Await(cb => api.GachaPull(1, 1, cb));
            Assert.AreEqual(900, state.Player.Info.Gem);

            var cfg = TestUtil.Config();
            var firstStageId = cfg.StageList[0].Id; // a fresh account only has the first stage unlocked
            yield return Await(cb => api.StartBattle(firstStageId, cb));
            var report = state.LastBattle;
            Assert.IsNotNull(report);
            Assert.IsNotEmpty(report.Events);
            Assert.AreEqual(report.Win, state.Stages.Stars(firstStageId) > 0);

            // The server-authoritative result is reproducible on the client from the same inputs + seed.
            var allies = state.Formation.Slots.Select(s =>
            {
                var h = state.Heroes.Get(s.HeroUid);
                return new BattleUnitSpec { Slot = s.Slot, HeroId = h.HeroId, Level = h.Level, Star = h.Star, BreakLv = h.BreakLv };
            });
            var local = new BattleEngine(cfg).Run(BattleSetup.ForStage(cfg.Stages[firstStageId], allies), report.Seed, report.BattleId);
            Assert.AreEqual(BattleDigest.Sha256(local), BattleDigest.Sha256(report));

            net.Close();
        }
    }
}
