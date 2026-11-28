using System.Collections;
using UnityEngine;

namespace Game.Client.UI
{
    // The UI stack disables a screen root when another screen covers it.
    internal sealed class HubWorldVisibility : MonoBehaviour
    {
        private GameObject _world;
        private bool _ownsWorld, _profileOpen;
        private GameApp _app;
        private Camera _camera;
        private Transform _hero;
        private Vector3 _hubPosition;
        private Quaternion _hubRotation;
        private float _hubFov;
        private Coroutine _move;
        private bool _heroWasActive;

        internal GameObject Bind(GameObject previewWorld, Transform host, string resourcesPath = "UI/MainHubWorld")
        {
            _world = previewWorld;
            if (_world == null)
            {
                var prefab = Resources.Load<GameObject>(resourcesPath);
                if (prefab == null) return null;
                _world = Instantiate(prefab, host);
                _ownsWorld = true;
            }
            _world.SetActive(isActiveAndEnabled);
            return _world;
        }

        internal bool OpenProfile(GameApp app)
        {
            if (_world == null) return false;
            var camera = _world.GetComponentInChildren<Camera>();
            var hero = _world.transform.Find("Luffy");
            if (camera == null || hero == null) return false;
            _app = app;
            if (_camera == null)
            {
                _camera = camera;
                _hero = hero;
                _hubPosition = camera.transform.position;
                _hubRotation = camera.transform.rotation;
                _hubFov = camera.fieldOfView;
            }

            _profileOpen = true;
            _heroWasActive = hero.gameObject.activeSelf;
            hero.gameObject.SetActive(true);
            const float depth = 1.62f;
            const float fov = 43f;
            float halfHeight = depth * Mathf.Tan(fov * .5f * Mathf.Deg2Rad);
            var head = hero.position + Vector3.up * 1.73f;
            var offset = new Vector3(.34f * halfHeight * camera.aspect, .60f * halfHeight, depth);
            MoveCamera(head - _hubRotation * offset, _hubRotation, fov);
            return true;
        }

        internal void CloseProfile()
        {
            if (!_profileOpen) return;
            _profileOpen = false;
            MoveCamera(_hubPosition, _hubRotation, _hubFov, restoreHero: true);
        }

        private void MoveCamera(Vector3 position, Quaternion rotation, float fov, bool restoreHero = false)
        {
            if (_move != null) _app.StopCoroutine(_move);
            _move = _app.StartCoroutine(AnimateCamera(position, rotation, fov, restoreHero));
        }

        private IEnumerator AnimateCamera(Vector3 position, Quaternion rotation, float fov, bool restoreHero)
        {
            var from = _camera.transform.position;
            var fromRotation = _camera.transform.rotation;
            float fromFov = _camera.fieldOfView;
            const float duration = .48f;
            for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
            {
                if (_camera == null) yield break;
                float blend = Mathf.SmoothStep(0f, 1f, time / duration);
                _camera.transform.SetPositionAndRotation(Vector3.Lerp(from, position, blend),
                    Quaternion.Slerp(fromRotation, rotation, blend));
                _camera.fieldOfView = Mathf.Lerp(fromFov, fov, blend);
                yield return null;
            }
            if (_camera != null)
            {
                _camera.transform.SetPositionAndRotation(position, rotation);
                _camera.fieldOfView = fov;
            }
            if (restoreHero && _hero != null) _hero.gameObject.SetActive(_heroWasActive);
            _move = null;
        }

        private void OnEnable()
        {
            if (_world != null) _world.SetActive(true);
        }

        private void OnDisable()
        {
            if (_world != null && !_profileOpen) _world.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_move != null && _app != null) _app.StopCoroutine(_move);
            if (_camera != null && !_ownsWorld)
            {
                _camera.transform.SetPositionAndRotation(_hubPosition, _hubRotation);
                _camera.fieldOfView = _hubFov;
                if (_hero != null) _hero.gameObject.SetActive(_heroWasActive);
            }
            if (_ownsWorld && _world != null) Destroy(_world);
        }
    }
}
