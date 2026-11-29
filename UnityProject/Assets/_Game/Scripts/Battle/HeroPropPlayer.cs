using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>
    /// Plays one prop rig's clip (HeroModelMap.Prop, e.g. Buggy's cannon or bomb) by sampling it every frame, then
    /// hides the prop when the clip ends. The original prop rigs carry no usable controller, so the clip is sampled
    /// directly; <see cref="Speed"/> follows the hero's animation speed.
    /// </summary>
    public sealed class HeroPropPlayer : MonoBehaviour
    {
        public float Speed { get; set; } = 1f;

        private AnimationClip _clip;
        private float _time;

        public void Play(AnimationClip clip)
        {
            _clip = clip;
            _time = 0f;
            gameObject.SetActive(true);
            Sample();
        }

        public void Stop()
        {
            _clip = null;
            gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_clip == null) return;
            _time += Time.deltaTime * Speed;
            if (_time >= _clip.length)
            {
                Stop();
                return;
            }
            Sample();
        }

        private void Sample() => _clip.SampleAnimation(gameObject, _time);
    }
}
