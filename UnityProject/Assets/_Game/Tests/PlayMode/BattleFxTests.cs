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

        [Test]
        public void HancockSkillsFollowTheOriginalPerformance()
        {
            var map = Resources.Load<BattleFxMap>("Battle/BattleFxMap");
            // Perfume Femur Magna: leap at home, spin inside the targets, 7 hits, one hit burst.
            var spin = map.Find(1029011, "10290", "skill1");
            Assert.That(spin.HasActions, Is.True);
            Assert.That(spin.moveType, Is.EqualTo(3));
            Assert.That(spin.prepAction, Is.EqualTo("skill_1_1"));
            Assert.That(spin.attackAction, Is.EqualTo("skill_1_3"));
            Assert.That(spin.hitTimes, Is.EqualTo(new[] { 0.85f, 1.3f, 1.5f, 1.85f, 2f, 2.3f, 2.5f }));
            Assert.That(spin.effectTimes, Is.EqualTo(new[] { 0.85f }));
            // Slave Arrows: cut-in, small hop forward, shoot the heart, land back; heart burst on the targets, 4 hits.
            var arrows = map.Find(1029031, "10290", "skill3");
            Assert.That(arrows.cutIn, Is.True);
            Assert.That(arrows.moveType, Is.EqualTo(4));
            Assert.That(arrows.approachOffset, Is.EqualTo(2.3f));
            Assert.That(arrows.hitTimes, Is.EqualTo(new[] { 2.6f, 2.7f, 2.75f, 2.85f }));
            Assert.That(arrows.scene, Is.Not.Null);
            Assert.That(arrows.sceneType, Is.EqualTo(5));
            Assert.That(Game.Client.UI.UIAssets.LoadSprite("Heroes/cutin_10290"), Is.Not.Null);
            var caster = new GameObject("Hancock").AddComponent<UnitView>();
            var target = new GameObject("Target").AddComponent<UnitView>();
            try
            {
                caster.transform.SetPositionAndRotation(BattlePlaybackController.SlotPosition(1, 1), Quaternion.Euler(0f, 90f, 0f));
                target.transform.position = BattlePlaybackController.SlotPosition(2, 1);
                // Mid-field pulled back by SkillOffset 2.3: Hancock only hops 0.8 forward.
                Assert.That(Vector3.Distance(BattlePlaybackController.Destination(arrows, caster, new[] { target }).Value,
                    new Vector3(-2.3f, 0f, 1.6f)), Is.LessThan(0.001f));
                // Luffy's Gatling (SkillOffset 0) punches from mid-field; the 8th hit is the finishing punch that knocks up.
                var gatling = map.Find(1036011, "10360", "skill1");
                Assert.That(Vector3.Distance(BattlePlaybackController.Destination(gatling, caster, new[] { target }).Value,
                    new Vector3(0f, 0f, 1.6f)), Is.LessThan(0.001f));
                Assert.That(gatling.hitTimes, Has.Length.EqualTo(8));
                Assert.That(gatling.hitTimes[7], Is.EqualTo(2.85f));
                Assert.That(gatling.hitLifts, Is.EqualTo(new[] { 0f, 0f, 0f, 0f, 0f, 0f, 0f, 16f }));
                Assert.That(BattlePlaybackController.Destination(spin, caster, new[] { target }), Is.EqualTo(target.transform.position));
            }
            finally
            {
                Object.DestroyImmediate(caster.gameObject);
                Object.DestroyImmediate(target.gameObject);
            }

            long total = 0;
            for (int i = 0; i < 7; i++) total += BattlePlaybackController.Share(1091, i, 7);
            Assert.That(total, Is.EqualTo(1091));
            Assert.That(BattlePlaybackController.Share(1091, 0, 1), Is.EqualTo(1091));
        }

        [Test]
        public void BuggyPlaysItsPropRigs()
        {
            // Knives with the normal attack, the Muggy bomb with skill1, the cannon with skill3.
            var props = HeroModelLoader.Map.PropsFor("10270");
            Assert.That(props.ConvertAll(p => p.state), Is.EquivalentTo(new[] { "attack_1_3", "skill_1_3", "skill_3_3" }));
            Assert.That(props.TrueForAll(p => p.prefab != null && p.clip != null), Is.True);
            // The bomb rolls 3.85 forward in its clip: skill1 (WhetherMove 4, SkillOffset 0.7) stands 3.8 from the target.
            var map = Resources.Load<BattleFxMap>("Battle/BattleFxMap");
            var circus = map.Find(1027011, "10270", "skill1");
            // The original blast prefab (OP_xczwbaji_skill1_2) is not in the asset pack: a procedural stand-in plays.
            Assert.That(circus.hit, Is.Null);
            Assert.That(circus.hitName, Is.EqualTo("OP_xczwbaji_skill1_2"));
            Assert.That(circus.Hit, Is.Not.Null);
            Assert.That(circus.Hit.GetComponentsInChildren<ParticleSystem>(true).Length, Is.GreaterThanOrEqualTo(8));
            Assert.That(circus.CastFor(2), Is.Not.Null);
            var caster = new GameObject("Buggy").AddComponent<UnitView>();
            var target = new GameObject("Target").AddComponent<UnitView>();
            try
            {
                caster.transform.SetPositionAndRotation(BattlePlaybackController.SlotPosition(2, 1), Quaternion.Euler(0f, -90f, 0f));
                target.transform.position = BattlePlaybackController.SlotPosition(1, 1);
                var stand = BattlePlaybackController.Destination(circus, caster, new[] { target }).Value;
                Assert.That(Vector3.Distance(stand, target.transform.position), Is.EqualTo(3.8f).Within(0.001f));
            }
            finally
            {
                Object.DestroyImmediate(caster.gameObject);
                Object.DestroyImmediate(target.gameObject);
            }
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
