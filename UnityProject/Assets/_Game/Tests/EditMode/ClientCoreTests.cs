using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Client.Battle;
using Game.Client.Config;
using Game.Client.Core;
using Game.Client.Data;
using Game.Client.Network;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Game.Client.Tests
{
    public class ConfigLoaderTests
    {
        [Test]
        public void LoadsAllSevenTablesFromStreamingAssets()
        {
            foreach (var f in ConfigLoader.Files)
                Assert.IsTrue(File.Exists(Path.Combine(ConfigLoader.StreamingDirectory, f)), f);

            var cfg = TestUtil.Config();
            // Every row of each table is loaded (counts come from the files, so a new config drop does not break this).
            int Rows(string file) => JArray.Parse(File.ReadAllText(Path.Combine(ConfigLoader.StreamingDirectory, file))).Count;
            Assert.AreEqual(Rows("heroes.json"), cfg.HeroList.Count);
            Assert.AreEqual(Rows("skills.json"), cfg.SkillList.Count);
            Assert.AreEqual(Rows("buffs.json"), cfg.BuffList.Count);
            Assert.AreEqual(Rows("stages.json"), cfg.StageList.Count);
            Assert.AreEqual(Rows("gacha.json"), cfg.BannerList.Count);
            Assert.AreEqual(Rows("equips.json"), cfg.EquipList.Count);
            Assert.AreEqual(Rows("attributes.json"), cfg.Attributes.Count);
            Assert.Greater(cfg.HeroList.Count, 6, "the markdown/ hero roster is loaded");
            Assert.AreEqual(6, cfg.Battle.ElementMultipliers.Count);
            Assert.AreEqual("hp_below", cfg.Skills[100403].Trigger);
            Assert.AreEqual(4000, cfg.Buffs[204].Chance);
            Assert.AreEqual(10000, cfg.Buffs[201].Chance, "chance defaults to 100%");
            Assert.AreEqual(15, cfg.Battle.MaxRounds);
            Assert.AreEqual("Vanguard Knight", cfg.Heroes[1001].Name);
        }

        [Test]
        public void StreamingCopyMatchesRepoConfigs()
        {
            var src = Path.Combine(TestUtil.RepoRoot, "Configs");
            foreach (var f in ConfigLoader.Files)
                Assert.AreEqual(File.ReadAllText(Path.Combine(src, f)), File.ReadAllText(Path.Combine(ConfigLoader.StreamingDirectory, f)),
                    $"{f} is stale; run node tools/sync-client.mjs");
        }

        [Test]
        public void FileUrl_HandlesLocalPathsAndHttp()
        {
            Assert.AreEqual("http://host/StreamingAssets/Configs/heroes.json", ConfigLoader.FileUrl("http://host/StreamingAssets", "heroes.json"));
            StringAssert.StartsWith("file:///", ConfigLoader.FileUrl("C:/Game/Assets/StreamingAssets", "heroes.json"));
        }

        [Test]
        public void DefaultServerUrl_FollowsPageOrigin()
        {
            Assert.AreEqual("ws://example.com:8080/ws", ClientSettings.DefaultServerUrl("http://example.com:8080/index.html"));
            Assert.AreEqual("wss://game.example.com/ws", ClientSettings.DefaultServerUrl("https://game.example.com/play/"));
            Assert.AreEqual(ClientSettings.EditorDefaultServer, ClientSettings.DefaultServerUrl(""));
        }
    }

    public class NetworkClientTests
    {
        private FakeTransport _t;
        private float _now;
        private NetworkClient _net;

        [SetUp]
        public void SetUp()
        {
            _t = new FakeTransport();
            _now = 0f;
            _net = new NetworkClient(() => _t, () => _now) { TimeoutSeconds = 5f };
            _net.Connect("ws://test/ws");
            _t.Push(WsEventKind.Open);
            _net.Tick();
        }

        [Test]
        public void Request_SendsContractEnvelope_WithIncreasingSeq()
        {
            Assert.IsTrue(_net.IsConnected);
            _net.Request(MsgIds.HeroLevelUp, new HeroLevelUpReq { HeroUid = 7, Times = 2 }, null);
            _net.Request(MsgIds.HeroList, new HeroListReq(), null);

            var first = JObject.Parse(_t.Sent[0]);
            Assert.AreEqual(1102, (int)first["msgId"]);
            Assert.AreEqual(1, (int)first["seq"]);
            Assert.AreEqual(0, (int)first["code"]);
            Assert.AreEqual(7, (long)first["payload"]["heroUid"]);
            Assert.AreEqual(2, (int)first["payload"]["times"]);
            Assert.AreEqual(2, (int)JObject.Parse(_t.Sent[1])["seq"]);
        }

        [Test]
        public void Replies_AreMatchedBySeq_EvenOutOfOrder()
        {
            Response a = null, b = null;
            _net.Request(MsgIds.HeroList, null, r => a = r);
            _net.Request(MsgIds.HeroList, null, r => b = r);
            _t.Push(WsEventKind.Message, "{\"msgId\":1101,\"seq\":2,\"code\":0,\"payload\":{\"heroes\":[]}}");
            _t.Push(WsEventKind.Message, "{\"msgId\":1101,\"seq\":1,\"code\":2002,\"payload\":{\"message\":\"nope\"}}");
            _net.Tick();

            Assert.IsTrue(b.Ok);
            Assert.AreEqual(0, b.As<HeroListResp>().Heroes.Count);
            Assert.IsFalse(a.Ok);
            Assert.AreEqual(2002, a.Code);
            Assert.AreEqual("nope", a.Message);
            Assert.AreEqual(0, _net.PendingCount);
        }

        [Test]
        public void UnansweredRequest_TimesOut()
        {
            Response r = null;
            _net.Request(MsgIds.HeroList, null, x => r = x);
            _now = 4f; _net.Tick();
            Assert.IsNull(r);
            _now = 6f; _net.Tick();
            Assert.AreEqual(Response.Timeout, r.Code);
        }

        [Test]
        public void Disconnect_FailsPendingRequests_AndRaisesEvent()
        {
            Response r = null;
            string reason = null;
            _net.Disconnected += x => reason = x;
            _net.Request(MsgIds.HeroList, null, x => r = x);
            _t.Push(WsEventKind.Error, "boom");
            _t.Push(WsEventKind.Closed, "1006");
            _net.Tick();

            Assert.AreEqual(Response.Disconnected, r.Code);
            Assert.AreEqual("boom", reason);
            Assert.IsFalse(_net.IsConnected);
        }

        [Test]
        public void RequestWhileOffline_FailsImmediately()
        {
            _net.Close();
            Response r = null;
            _net.Request(MsgIds.HeroList, null, x => r = x);
            Assert.AreEqual(Response.Disconnected, r.Code);
        }

        [Test]
        public void GameApi_AppliesSuccessfulReplyToStateBeforeCallback()
        {
            var state = new StateCache();
            var api = new GameApi(_net, state);
            int heroesAtCallback = -1;
            api.HeroList(r => heroesAtCallback = state.Heroes.Count);
            _t.Push(WsEventKind.Message, "{\"msgId\":1101,\"seq\":1,\"code\":0,\"payload\":{\"heroes\":[{\"uid\":5,\"heroId\":1002,\"level\":3,\"star\":1,\"power\":999}]}}");
            api.Tick(0.016f);
            Assert.AreEqual(1, heroesAtCallback);
            Assert.AreEqual(1002, state.Heroes.Get(5).HeroId);
        }
    }

    public class StateCacheTests
    {
        private static HeroInfo Hero(long uid, int heroId, int level = 1, long power = 100) =>
            new HeroInfo { Uid = uid, HeroId = heroId, Level = level, Star = 1, Power = power, Stats = new HeroStatsDto() };

        private static StateCache LoggedIn()
        {
            var s = new StateCache();
            s.ApplyLogin(new LoginResp
            {
                Token = "tok",
                Player = new PlayerInfo { Id = 1, Name = "A", Gold = 1000, Gem = 500, Stamina = 60 },
                Heroes = { Hero(1, 1001), Hero(2, 1002) },
                Items = { new ItemStack(2001, 4) },
                Formation = { new FormationSlot { Slot = 2, HeroUid = 2 }, new FormationSlot { Slot = 1, HeroUid = 1 } },
            });
            return s;
        }

        [Test]
        public void Login_FillsEverySection()
        {
            int changes = 0;
            var s = new StateCache();
            s.Changed += () => changes++;
            s.ApplyLogin(new LoginResp { Token = "t", Player = new PlayerInfo { Name = "B" }, Heroes = { Hero(9, 1003) } });
            Assert.AreEqual(1, changes);
            Assert.IsTrue(s.Player.LoggedIn);
            Assert.AreEqual("t", s.Player.Token);
            Assert.AreEqual(1003, s.Heroes.Get(9).HeroId);

            var full = LoggedIn();
            Assert.AreEqual(new long[] { 1, 2 }, full.Formation.Slots.Select(x => x.HeroUid).ToArray()); // sorted by slot
            Assert.AreEqual(4, full.Items.Count(2001));
        }

        [Test]
        public void LevelUp_UpdatesHeroAndGold()
        {
            var s = LoggedIn();
            s.ApplyLevelUp(new HeroLevelUpResp { Hero = Hero(1, 1001, 5, 500), Gold = 0 });
            Assert.AreEqual(5, s.Heroes.Get(1).Level);
            Assert.AreEqual(0, s.Player.Info.Gold);
        }

        [Test]
        public void Liberate_UpdatesHeroGoldAndShards()
        {
            var s = LoggedIn();
            var hero = Hero(1, 1001, 1, 500);
            hero.LibStep = 1;
            s.ApplyLiberate(new HeroLiberateResp { Hero = hero, Gold = 2500, Items = { new ItemStack(2001, 15) } });
            Assert.AreEqual(1, s.Heroes.Get(1).LibStep);
            Assert.AreEqual(2500, s.Player.Info.Gold);
            Assert.AreEqual(15, s.Items.Count(2001));
        }

        [Test]
        public void StarUp_SetsAbsoluteShardCount()
        {
            var s = LoggedIn();
            s.ApplyStarUp(new HeroStarUpResp { Hero = Hero(1, 1001), Items = { new ItemStack(2001, 1) } });
            Assert.AreEqual(1, s.Items.Count(2001));
        }

        [Test]
        public void Gacha_AddsNewHeroes_ShardsGemPity()
        {
            var s = LoggedIn();
            s.ApplyGacha(new GachaPullResp { NewHeroes = { Hero(3, 1003) }, Items = { new ItemStack(2002, 10) }, Gem = 400, Pity = 7 });
            Assert.AreEqual(3, s.Heroes.Count);
            Assert.AreEqual(10, s.Items.Count(2002));
            Assert.AreEqual(400, s.Player.Info.Gem);
            Assert.AreEqual(7, s.GachaPity);
        }

        [Test]
        public void Battle_UpdatesPlayerStagesAndUnlocks()
        {
            var cfg = TestUtil.Config();
            var s = LoggedIn();
            Assert.IsTrue(s.Stages.IsUnlocked(cfg, 101));
            Assert.IsFalse(s.Stages.IsUnlocked(cfg, 102));

            var report = new BattleReport { Win = true, Stars = 3 };
            s.ApplyBattle(new BattleStartResp
            {
                Report = report,
                Player = new PlayerInfo { Name = "A", Gold = 1500, Gem = 800, Stamina = 54 },
                Stages = { new StageProgress { StageId = 101, Stars = 3 } },
            });
            Assert.AreSame(report, s.LastBattle);
            Assert.AreEqual(54, s.Player.Info.Stamina);
            Assert.AreEqual(3, s.Stages.Stars(101));
            Assert.IsTrue(s.Stages.IsUnlocked(cfg, 102));
        }

        [Test]
        public void StaminaCountdown_UsesServerClock_NotLocalClock()
        {
            var s = new StateCache { LocalNow = () => 1000 };              // local clock 500 s behind the server
            s.ApplyLogin(new LoginResp { Player = new PlayerInfo { Stamina = 54, StaminaMax = 60, NextStaminaAt = 1700, ServerTime = 1500 } });
            Assert.AreEqual(500, s.ServerClockOffset);
            Assert.AreEqual(200, s.SecondsToNextStamina());

            s.LocalNow = () => 1250;                                       // 250 s later locally
            Assert.AreEqual(0, s.SecondsToNextStamina());                  // clamps, never negative

            s.ApplyLogin(new LoginResp { Player = new PlayerInfo { Stamina = 60, StaminaMax = 60, NextStaminaAt = 0, ServerTime = 1750 } });
            Assert.AreEqual(-1, s.SecondsToNextStamina());                 // full: no countdown
        }

        [Test]
        public void Battle_RecordsExpGainedAndPreviousLevel()
        {
            var s = LoggedIn();
            s.Player.Info.Level = 1;
            s.ApplyBattle(new BattleStartResp { Report = new BattleReport { Win = true }, Player = new PlayerInfo { Level = 2, Exp = 20 }, ExpGained = 60 });
            Assert.AreEqual(60, s.LastExpGained);
            Assert.AreEqual(1, s.LevelBeforeLastBattle);
            Assert.AreEqual(2, s.Player.Info.Level);
        }

        [Test]
        public void Equipment_LoginPutOnTakeOffAndDrops()
        {
            var s = LoggedIn();
            s.ApplyLogin(new LoginResp
            {
                Player = new PlayerInfo { Gold = 1000 },
                Heroes = { Hero(1, 1001), Hero(2, 1002) },
                Equips = { new EquipInfo { Uid = 10, EquipId = 3001, Level = 1 } },
            });
            Assert.AreEqual(1, s.Equips.Count);
            Assert.IsEmpty(s.Equips.WornBy(2));

            s.ApplyEquipChange(new EquipChangeResp
            {
                Equips = { new EquipInfo { Uid = 10, EquipId = 3001, Level = 1, HeroUid = 2 } },
                Heroes = { Hero(2, 1002, 1, 999) },
            });
            Assert.AreEqual(10, s.Equips.WornBy(2).Single().Uid);
            Assert.AreEqual(999, s.Heroes.Get(2).Power);

            s.ApplyBattle(new BattleStartResp { Report = new BattleReport(), NewEquips = { new EquipInfo { Uid = 11, EquipId = 3101, Level = 1 } } });
            Assert.AreEqual(2, s.Equips.Count);

            s.ApplyBreak(new HeroBreakResp { Hero = Hero(1, 1001, 20, 5000), Gold = 0, Items = { new ItemStack(2001, 2) } });
            Assert.AreEqual(0, s.Player.Info.Gold);
            Assert.AreEqual(2, s.Items.Count(2001));
            Assert.AreEqual(5000, s.Heroes.Get(1).Power);
        }

        [Test]
        public void Countdown_Formats()
        {
            Assert.AreEqual("0:00", Game.Client.UI.UIFactory.Countdown(-5));
            Assert.AreEqual("4:05", Game.Client.UI.UIFactory.Countdown(245));
            Assert.AreEqual("1:00:01", Game.Client.UI.UIFactory.Countdown(3601));
        }

        [Test]
        public void Wire_Json_RoundTripsThroughServerNaming()
        {
            var json = "{\"report\":{\"battleId\":\"b_1\",\"stageId\":101,\"seed\":9007199254740991,\"win\":true,\"stars\":2,\"rounds\":4," +
                       "\"initialUnits\":[{\"uid\":1,\"team\":1,\"slot\":1,\"heroId\":1001,\"maxHp\":10}]," +
                       "\"events\":[{\"round\":1,\"actorUid\":1,\"type\":\"CAST_SKILL\",\"skillId\":100101,\"targets\":[{\"targetUid\":101,\"damage\":5,\"hpAfter\":3,\"appliedBuffs\":[202]}]}]," +
                       "\"rewards\":[{\"itemId\":1,\"count\":500}]},\"stages\":[]}";
            var resp = Json.Deserialize<BattleStartResp>(json);
            Assert.AreEqual(9007199254740991UL, resp.Report.Seed);
            Assert.AreEqual(100101, resp.Report.Events[0].SkillId);
            Assert.IsNull(resp.Report.Events[0].BuffId);
            Assert.AreEqual(new List<int> { 202 }, resp.Report.Events[0].Targets[0].AppliedBuffs);
            Assert.AreEqual(500, resp.Report.Rewards[0].Count);
        }
    }

    public class BattlePlaybackTests
    {
        [Test]
        public void Timeline_EndStateMatchesReport()
        {
            var cfg = TestUtil.Config();
            var report = TestUtil.RunStage(cfg, 101, 20, 424242);
            var tl = new BattleTimeline(report);
            tl.StepToEnd();

            var dead = new HashSet<int>(report.Events.Where(e => e.Type == BattleEventTypes.Death).Select(e => e.ActorUid));
            foreach (var u in report.InitialUnits)
            {
                var state = tl.Unit(u.Uid);
                Assert.AreEqual(!dead.Contains(u.Uid), state.Alive, $"uid {u.Uid}");
                long expectedHp = u.MaxHp;
                foreach (var e in report.Events)
                {
                    if (e.Type == BattleEventTypes.BuffTick && e.ActorUid == u.Uid) expectedHp = e.HpAfter.Value;
                    if (e.Targets != null) foreach (var t in e.Targets.Where(t => t.TargetUid == u.Uid)) expectedHp = t.HpAfter;
                    if (e.Type == BattleEventTypes.Death && e.ActorUid == u.Uid) expectedHp = 0;
                }
                Assert.AreEqual(expectedHp, state.Hp, $"uid {u.Uid}");
            }
            Assert.AreEqual(report.Win, tl.Team(2).All(u => !u.Alive));
            Assert.AreEqual(report.Rounds, tl.Round);
        }

        [Test]
        public void PlayInstant_SpawnsPlaceholderUnits_AndShowsFinalState()
        {
            var cfg = TestUtil.Config();
            var report = TestUtil.RunStage(cfg, 101, 20, 424242);
            var go = new GameObject("PlaybackTest");
            try
            {
                var controller = go.AddComponent<BattlePlaybackController>();
                BattleReport finished = null;
                controller.Finished += r => finished = r;
                controller.PlayInstant(report, cfg);

                Assert.AreSame(report, finished);
                Assert.IsFalse(controller.IsPlaying);
                Assert.AreEqual(report.InitialUnits.Count, controller.Views.Count);
                foreach (var u in report.InitialUnits)
                {
                    var view = controller.Views[u.Uid];
                    var state = controller.Timeline.Unit(u.Uid);
                    Assert.AreEqual(state.Hp, view.Hp);
                    Assert.AreEqual(!state.Alive, view.Dead);
                    Assert.IsNotNull(view.GetComponentInChildren<Renderer>(), "placeholder body");
                }
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void SlotPositions_AreDistinctAndSideBySide()
        {
            var all = new List<Vector3>();
            for (int team = 1; team <= 2; team++)
                for (int slot = 1; slot <= 5; slot++)
                {
                    var p = BattlePlaybackController.SlotPosition(team, slot);
                    Assert.AreEqual(team == 1, p.x < 0);
                    all.Add(p);
                }
            Assert.AreEqual(10, all.Distinct().Count());
        }
    }
}
