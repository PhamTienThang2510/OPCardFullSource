using System.Collections;
using Game.Client.Battle;
using GameProto.Core.Battle;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Client.Tests
{
    public class BattleFxTests
    {
        [Test]
        public void VisualCatalogResolvesDifferentPrefabsForNormalAndActiveSkills()
        {
            var map = Resources.Load<BattleFxMap>("Battle/BattleFxMap");
            Assert.That(map, Is.Not.Null);
            var normal = map.Find(null, "10030", "attack");
            var active = map.Find(1003011, "10030", "skill1");
            Assert.That(normal.CastFor(1), Is.Not.Null);
            Assert.That(active.CastFor(1), Is.Not.Null);
            Assert.That(active.CastFor(1), Is.Not.EqualTo(normal.CastFor(1)));
            Assert.That(active.hitTime, Is.GreaterThan(0f));
            var kalifaNormal = map.Find(null, "10470", "attack");
            var kalifaActive = map.Find(null, "10470", "skill1");
            Assert.That(kalifaNormal.hitAnchor, Is.EqualTo("foot"));
            Assert.That(kalifaActive.hitAnchor, Is.EqualTo("body"));
            Assert.That(kalifaActive.approachOffset, Is.EqualTo(1.2f));
        }

        [UnityTest]
        public IEnumerator KalifaEffectKeepsOriginalTexturesAndParticleSettings()
        {
            var root = new GameObject("Authored FX test");
            try
            {
                var runner = root.AddComponent<BattlePlaybackController>();
                var fx = new FxManager(new PoolManager(root.transform), runner);
                var map = Resources.Load<BattleFxMap>("Battle/BattleFxMap");
                var entry = map.Find(null, "10470", "attack");
                Assert.That(fx.PlayPrefab(entry.CastFor(1), Vector3.zero, Quaternion.identity, 2f, 1f), Is.True);

                var systems = root.GetComponentsInChildren<ParticleSystem>();
                Assert.That(systems, Is.Not.Empty);
                yield return null;
                var authored = entry.CastFor(1).GetComponentsInChildren<ParticleSystemRenderer>(true);
                var spawned = root.GetComponentsInChildren<ParticleSystemRenderer>(true);
                Assert.That(spawned.Length, Is.EqualTo(authored.Length));
                int texturesRestored = 0;
                for (int i = 0; i < spawned.Length; i++)
                {
                    var original = authored[i];
                    var actual = spawned[i];
                    Assert.That(actual.renderMode, Is.EqualTo(original.renderMode));
                    Assert.That(actual.GetComponent<ParticleSystem>().textureSheetAnimation.enabled,
                        Is.EqualTo(original.GetComponent<ParticleSystem>().textureSheetAnimation.enabled));
                    Assert.That(actual.GetComponent<ParticleSystem>().trails.enabled,
                        Is.EqualTo(original.GetComponent<ParticleSystem>().trails.enabled));
                    if (actual.sharedMaterial == null || actual.sharedMaterial.shader.name != "Game/Battle Authored Particle")
                        continue;
                    Assert.That(actual.sharedMaterial.shader.isSupported, Is.True);
                    Assert.That(actual.sharedMaterial.mainTexture, Is.SameAs(original.sharedMaterial.mainTexture));
                    Assert.That(actual.sharedMaterial.GetFloat("_DstBlend"),
                        Is.EqualTo(original.sharedMaterial.GetFloat("_DstBlend")));
                    texturesRestored++;
                }
                Assert.That(texturesRestored, Is.GreaterThan(0));
            }
            finally
            {
                Object.Destroy(root);
            }
        }

        [UnityTest]
        public IEnumerator HitSparksPlayDuringBattlePlayback()
        {
            var root = new GameObject("Battle FX test");
            try
            {
                var playback = root.AddComponent<BattlePlaybackController>();
                var report = new BattleReport();
                report.InitialUnits.Add(new BattleUnitInfo { Uid = 1, Team = 1, Slot = 1, MaxHp = 100 });
                report.InitialUnits.Add(new BattleUnitInfo { Uid = 2, Team = 2, Slot = 1, MaxHp = 100 });
                report.Events.Add(new BattleEvent
                {
                    ActorUid = 1, Type = BattleEventTypes.CastSkill, Round = 1,
                    Targets = new() { new BattleTarget { TargetUid = 2, Damage = 23, HpAfter = 77 } }
                });

                playback.Play(report, null);
                float deadline = Time.realtimeSinceStartup + 4f;
                while (playback.Views[2].Hp == 100 && Time.realtimeSinceStartup < deadline) yield return null;

                Assert.That(playback.IsPlaying, Is.True);
                Assert.That(playback.Views[2].Hp, Is.EqualTo(77));
                // Every skill on enemies steps in to just in front of the target (FrontGap away) before it lands.
                var attacker = playback.Views[1].transform;
                var targetHome = BattlePlaybackController.SlotPosition(2, 1);
                Assert.That(Vector3.Distance(attacker.position, targetHome - attacker.forward * BattlePlaybackController.FrontGap),
                    Is.LessThan(0.001f));
                var sparks = root.GetComponentInChildren<ParticleSystem>();
                Assert.That(sparks, Is.Not.Null);
                Assert.That(sparks.particleCount, Is.GreaterThan(0));
                var shader = sparks.GetComponent<ParticleSystemRenderer>().sharedMaterial.shader;
                Assert.That(shader.name, Is.EqualTo("Game/Battle Spark"));
                Assert.That(shader.isSupported, Is.True);
            }
            finally
            {
                Object.Destroy(root);
            }
        }
    }
}
