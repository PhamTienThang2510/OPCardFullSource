using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Game.Client.UI
{
    /// <summary>
    /// Replays one summon cutscene from the original clips. The original timeline lost its tracks, so
    /// the prefabs (built by SummonCinematicBuilder) store which clip drives which object and when.
    /// </summary>
    public sealed class SummonCinematic : MonoBehaviour
    {
        [Serializable]
        public struct Track
        {
            public Animator target;
            public AnimationClip clip;
            [Tooltip("Cutscene second at which the clip starts.")] public float start;
            public float speed;
            [Tooltip("Clip second at which playback freezes; 0 plays to the end.")] public float hold;
        }

        /// <summary>A camera move layered over the camera clip, for the paths the lost timeline held.</summary>
        [Serializable]
        public struct Shot
        {
            public float time;
            [Tooltip("Seconds to ease into the shot; 0 cuts.")] public float blend;
            public bool keepPosition;
            public Vector3 position;
            public Vector3 angles;
            public float fov;
        }

        public Camera view;
        public Track[] tracks;
        public Shot[] shots;
        public ParticleSystem[] particles;
        public float length;

        private PlayableGraph _graph;
        private AnimationClipPlayable[] _clips;
        private float _time = -1f;

        internal float Length => length;
        internal Camera View => view;

        /// <summary>Poses every object as it is at the given cutscene second. Time only moves forward.</summary>
        internal void Sample(float time)
        {
            if (!_graph.IsValid()) Build();
            for (int i = 0; i < tracks.Length; i++)
            {
                var track = tracks[i];
                float local = Mathf.Max(0f, time - track.start) * track.speed;
                float last = track.hold > 0f ? track.hold : track.clip.length - .001f;
                _clips[i].SetTime(Mathf.Min(local, last));
            }
            _graph.Evaluate(0f);

            var cameraTransform = view.transform;
            foreach (var shot in shots)
            {
                if (time < shot.time) continue;
                float blend = shot.blend > 0f
                    ? Mathf.SmoothStep(0f, 1f, (time - shot.time) / shot.blend) : 1f;
                if (!shot.keepPosition)
                    cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, shot.position, blend);
                cameraTransform.localRotation = Quaternion.Slerp(cameraTransform.localRotation,
                    Quaternion.Euler(shot.angles), blend);
                view.fieldOfView = Mathf.Lerp(view.fieldOfView, shot.fov, blend);
            }

            float step = _time < 0f ? time : time - _time;
            foreach (var system in particles)
                system.Simulate(Mathf.Max(0f, step), true, _time < 0f);
            _time = time;
        }

        private void Build()
        {
            _graph = PlayableGraph.Create("SummonCinematic");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            _clips = new AnimationClipPlayable[tracks.Length];
            for (int i = 0; i < tracks.Length; i++)
            {
                _clips[i] = AnimationClipPlayable.Create(_graph, tracks[i].clip);
                _clips[i].SetApplyFootIK(false);
                AnimationPlayableOutput.Create(_graph, "track" + i, tracks[i].target).SetSourcePlayable(_clips[i]);
            }
            _graph.Play();
        }

        private void OnDestroy()
        {
            if (_graph.IsValid()) _graph.Destroy();
        }
    }
}
