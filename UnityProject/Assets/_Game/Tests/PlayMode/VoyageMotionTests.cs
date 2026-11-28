using System.Collections;
using System.Reflection;
using Game.Client.Battle;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Client.Tests
{
    public class VoyageMotionTests
    {
        [UnityTest]
        public IEnumerator ShipMeetsChestAndPlaysPickupRipple()
        {
            var world = Object.Instantiate(Resources.Load<GameObject>("UI/VoyageWorld"));
            var clock = new GameObject("Clock", typeof(RectTransform));
            try
            {
                var motionType = typeof(FxManager).Assembly.GetType("Game.Client.UI.VoyageMotion");
                var motion = world.AddComponent(motionType);
                var clockRect = clock.GetComponent<RectTransform>();
                motionType.GetMethod("Bind", BindingFlags.Instance | BindingFlags.Public)
                    .Invoke(motion, new object[] { clockRect, clockRect });
                var ship = world.transform.Find("Thousand Sunny");
                var home = ship.localPosition;
                var chest = world.transform.Find("VoyageChest(Clone)");
                Assert.That(chest, Is.Not.Null);
                Assert.That(chest.Find("BOX").GetComponent<MeshFilter>().sharedMesh, Is.Not.Null);
                yield return new WaitForSeconds(2.9f);
                Assert.That(Vector3.Distance(ship.localPosition, home), Is.GreaterThan(0.1f));
                Assert.That(chest.gameObject.activeSelf, Is.True);
                float deadline = Time.time + 3f;
                while (chest.gameObject.activeSelf && Time.time < deadline) yield return null;
                Assert.That(chest.gameObject.activeSelf, Is.False);
                Assert.That(world.GetComponentInChildren<LineRenderer>().enabled, Is.True);
            }
            finally
            {
                Object.Destroy(clock);
                Object.Destroy(world);
            }
        }
    }
}
