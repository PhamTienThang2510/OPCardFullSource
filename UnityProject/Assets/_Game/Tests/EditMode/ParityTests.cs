using System.Collections.Generic;
using System.IO;
using Game.Client.Core;
using GameProto.Core.Battle;
using GameProto.Core.Rules;
using NUnit.Framework;

namespace Game.Client.Tests
{
    /// <summary>
    /// Runs the server's golden vectors (Server/tests/vectors/battle_vectors.json) through the
    /// client's copy of the engine: power, outcome and the event digest must match exactly
    /// (ARCHITECTURE §4 Deterministic Parity Test).
    /// </summary>
    public class ParityTests
    {
        public sealed class Vector
        {
            public string Name { get; set; }
            public int StageId { get; set; }
            public ulong Seed { get; set; }
            public List<BattleUnitSpec> Allies { get; set; }
            public Expected Expected { get; set; }
        }

        public sealed class Expected
        {
            public bool Win { get; set; }
            public int Stars { get; set; }
            public int Rounds { get; set; }
            public int EventCount { get; set; }
            public Dictionary<string, long> Power { get; set; }
            public string Digest { get; set; }
        }

        private static List<Vector> LoadVectors()
        {
            var path = Path.Combine(TestUtil.RepoRoot, "Server", "tests", "vectors", "battle_vectors.json");
            Assert.IsTrue(File.Exists(path), path);
            return Json.Deserialize<List<Vector>>(File.ReadAllText(path));
        }

        [Test]
        public void ClientEngine_MatchesServerVectors()
        {
            var cfg = TestUtil.Config();
            var vectors = LoadVectors();
            Assert.IsNotEmpty(vectors);
            foreach (var v in vectors)
            {
                var r = new BattleEngine(cfg).Run(BattleSetup.ForStage(cfg.Stages[v.StageId], v.Allies), v.Seed, "vector");
                Assert.AreEqual(v.Expected.Win, r.Win, v.Name);
                Assert.AreEqual(v.Expected.Stars, r.Stars, v.Name);
                Assert.AreEqual(v.Expected.Rounds, r.Rounds, v.Name);
                Assert.AreEqual(v.Expected.EventCount, r.Events.Count, v.Name);
                foreach (var u in r.InitialUnits)
                    Assert.AreEqual(v.Expected.Power[u.Uid.ToString()], u.Power, $"{v.Name} uid {u.Uid}");
                Assert.AreEqual(v.Expected.Digest, BattleDigest.Sha256(r), v.Name);
            }
        }

        [Test]
        public void ClientPowerFormula_MatchesVectors()
        {
            var cfg = TestUtil.Config();
            foreach (var v in LoadVectors())
                foreach (var a in v.Allies)
                {
                    long p = StatCalculator.Power(cfg, StatCalculator.Compute(cfg, cfg.Heroes[a.HeroId], a.Level, a.Star, a.BreakLv));
                    Assert.AreEqual(v.Expected.Power[a.Slot.ToString()], p, v.Name);
                }
        }
    }
}
