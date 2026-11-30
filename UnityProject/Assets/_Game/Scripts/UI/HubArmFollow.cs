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

        public void Apply()
        {
            for (int i = 0; i < followers.Length; i++)
                followers[i].SetPositionAndRotation(leaders[i].TransformPoint(offsets[i]),
                    leaders[i].rotation * rotations[i]);
        }
    }
}
