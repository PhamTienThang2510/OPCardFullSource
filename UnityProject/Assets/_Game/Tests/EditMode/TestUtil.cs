using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Client.Config;
using Game.Client.Network;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using UnityEngine;

namespace Game.Client.Tests
{
    public static class TestUtil
    {
        public static string RepoRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));

        public static GameConfig Config() => ConfigLoader.LoadFromDirectory(ConfigLoader.StreamingDirectory);

        public static BattleReport RunStage(GameConfig cfg, int stageId, int level, ulong seed)
        {
            var allies = new[] { 1001, 1002, 1003 }.Select((h, i) => new BattleUnitSpec { Slot = i + 1, HeroId = h, Level = level, Star = 1 });
            return new BattleEngine(cfg).Run(BattleSetup.ForStage(cfg.Stages[stageId], allies), seed, "test");
        }
    }

    /// <summary>In-memory transport: records what was sent, lets the test inject server events.</summary>
    public sealed class FakeTransport : IWsTransport
    {
        private readonly Queue<WsEvent> _events = new Queue<WsEvent>();
        public readonly List<string> Sent = new List<string>();
        public string Url;
        public bool Closed;

        public void Connect(string url) { Url = url; }
        public void Send(string text) => Sent.Add(text);
        public void Close() => Closed = true;
        public void Dispose() => Closed = true;
        public bool TryPoll(out WsEvent evt)
        {
            if (_events.Count > 0) { evt = _events.Dequeue(); return true; }
            evt = default;
            return false;
        }

        public void Push(WsEventKind kind, string data = null) => _events.Enqueue(new WsEvent(kind, data));
    }
}
