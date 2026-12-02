using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.UI
{
    // The display models skin the bare arm to a second bone chain that their idle clip does not
    // animate; each of those bones has to ride on the animated bone it coincides with.
    public sealed class HubArmFollow : MonoBehaviour
    {
        // Baked on the bind pose, parents before children.
        public Transform[] followers;
        public Transform[] leaders;
        public Vector3[] offsets;
        public Quaternion[] rotations;
        public Transform head;
        // Degrees the chin is lowered on top of the clip, to face a camera that looks up.
        [System.NonSerialized] public float headNod;

        private void LateUpdate()
        {
            // The Animator rewrites the head every frame, so this does not accumulate.
            if (head != null) head.rotation = Quaternion.AngleAxis(headNod, transform.right) * head.rotation;
            Apply();
        }

        /// <summary>Pairs the loose arm bones of a fresh, bind-posed display model with the animated ones.</summary>
        public static void Bake(GameObject model)
        {
            var all = model.GetComponentsInChildren<Transform>(true);
            var loose = new List<Transform>();
            var ridden = new List<Transform>();
            foreach (var bone in all)
            {
                if (!bone.name.StartsWith("Bone_shou", System.StringComparison.Ordinal)) continue;
                Transform best = null;
                float near = .012f;
                foreach (var other in all)
                {
                    if (!other.name.StartsWith("Bip001", System.StringComparison.Ordinal) || other.name.Contains("Clavicle")) continue;
                    float distance = Vector3.Distance(bone.position, other.position);
                    if (distance < near) { near = distance; best = other; }
                }
                if (best == null) continue;
                loose.Add(bone);
                ridden.Add(best);
            }
            if (loose.Count == 0) return;
            var follow = model.AddComponent<HubArmFollow>();
            follow.followers = loose.ToArray();
            follow.leaders = ridden.ToArray();
            follow.offsets = new Vector3[loose.Count];
            follow.rotations = new Quaternion[loose.Count];
            for (int i = 0; i < loose.Count; i++)
            {
                follow.offsets[i] = ridden[i].InverseTransformPoint(loose[i].position);
                follow.rotations[i] = Quaternion.Inverse(ridden[i].rotation) * loose[i].rotation;
            }
        }

        public void Apply()
        {
            for (int i = 0; i < followers.Length; i++)
                followers[i].SetPositionAndRotation(leaders[i].TransformPoint(offsets[i]),
                    leaders[i].rotation * rotations[i]);
        }
    }
}
