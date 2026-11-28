using System.Linq;
using UnityEngine;

namespace Game.Client.UI
{
    internal sealed class SummonShowcase : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private Animator actor;
        [SerializeField] private Transform actorOffset;
        private Vector3 _fromPosition, _toPosition, _fromActor, _toActor;
        private Quaternion _fromRotation, _toRotation;
        private float _fromFov, _toFov, _time;
        private const float MoveDuration = .52f;

        internal void Select(int index, bool instant = false)
        {
            var cameraTransform = view.transform;
            _fromPosition = cameraTransform.localPosition;
            _fromRotation = cameraTransform.localRotation;
            _fromFov = view.fieldOfView;
            _fromActor = actorOffset.localPosition;
            switch (index)
            {
                case 1:
                    _toPosition = new Vector3(-.82f, 1.02f, 3.29f);
                    _toRotation = Quaternion.Euler(6.05f, 164.81f, -1.11f);
                    _toFov = 58f;
                    _toActor = new Vector3(0f, .04f, 0f);
                    break;
                case 3:
                    _toPosition = new Vector3(-2.99f, 1.18f, 3.85f);
                    _toRotation = Quaternion.Euler(4.5f, 164.81f, -1f);
                    _toFov = 57f;
                    _toActor = Vector3.zero;
                    break;
                default:
                    _toPosition = new Vector3(.07f, index == 0 ? 1.81f : 1.88f, 3.22f);
                    _toRotation = Quaternion.Euler(-14.06f, 178.15f, 0f);
                    _toFov = 60f;
                    _toActor = new Vector3(0f, index == 0 ? .04f : -.03f, 0f);
                    break;
            }
            _time = instant ? MoveDuration : 0f;
            AnimateActor(index switch { 1 => "Far", 3 => "Faction", _ => "Near" }, instant);
            if (instant) Apply(1f);
        }

        internal float Reveal(int index)
        {
            string state = index switch { 1 => "RevealFar", 3 => "RevealFaction", _ => "RevealNear" };
            if (!AnimateActor(state, false)) return 0f;
            return 2.4f;
        }

        private bool AnimateActor(string state, bool instant)
        {
            int hash = Animator.StringToHash(state);
            if (!actor.HasState(0, hash)) return false;
            if (instant) actor.Play(hash, 0, 0f);
            else actor.CrossFadeInFixedTime(hash, .25f, 0, 0f);
            return true;
        }

        private void LateUpdate()
        {
            if (_time >= MoveDuration) return;
            _time = Mathf.Min(_time + Time.unscaledDeltaTime, MoveDuration);
            Apply(Mathf.SmoothStep(0f, 1f, _time / MoveDuration));
        }

        private void Apply(float blend)
        {
            view.transform.localPosition = Vector3.Lerp(_fromPosition, _toPosition, blend);
            view.transform.localRotation = Quaternion.Slerp(_fromRotation, _toRotation, blend);
            view.fieldOfView = Mathf.Lerp(_fromFov, _toFov, blend);
            actorOffset.localPosition = Vector3.Lerp(_fromActor, _toActor, blend);
        }
    }
}
