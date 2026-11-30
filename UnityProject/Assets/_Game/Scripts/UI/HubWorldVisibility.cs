using System.Collections;
using System.Collections.Generic;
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
        // The captain stands closer to the harbour camera and leans away from it on the hub: the
        // low, looking-up view of the original without moving the camera (and so the scenery).
        private const float HubStepForward = .5f;
        private const float HubDrop = -.06f;
        private const float HubLean = 12f;
        private Transform _posed;
        private Vector3 _basePosition, _hubHeroPosition;
        private Quaternion _baseRotation, _hubHeroRotation;
        private readonly List<Material> _heroMaterials = new List<Material>();

        internal GameObject Bind(GameObject previewWorld, Transform host, string resourcesPath = "UI/MainHubWorld")
        {
            _world = previewWorld;
            if (_world == null)
            {
                var prefab = Resources.Load<GameObject>(resourcesPath);
                if (prefab == null) return null;
                _world = Instantiate(prefab, host);
                _ownsWorld = true;
                if (resourcesPath == "UI/MainHubWorld") StageCaptain();
            }
            _world.SetActive(isActiveAndEnabled);
            return _world;
        }

        private void StageCaptain()
        {
            var hero = _world.transform.Find("Luffy");
            var camera = _world.GetComponentInChildren<Camera>(true);
            if (hero == null || camera == null) return;

            var shader = Resources.Load<Shader>("UI/HubHero");
            if (shader != null)
                foreach (var renderer in hero.GetComponentsInChildren<Renderer>(true))
                {
                    var material = new Material(shader) { mainTexture = renderer.sharedMaterial.mainTexture };
                    renderer.sharedMaterial = material;
                    _heroMaterials.Add(material);
                }

            _posed = hero;
            _basePosition = hero.position;
            _baseRotation = hero.rotation;
            var toCamera = Vector3.ProjectOnPlane(camera.transform.position - hero.position, Vector3.up).normalized;
            var side = Vector3.Cross(Vector3.up, toCamera);
            _hubHeroPosition = _basePosition + toCamera * HubStepForward + Vector3.up * HubDrop;
            _hubHeroRotation = Quaternion.AngleAxis(-HubLean, side) * _baseRotation;
            hero.SetPositionAndRotation(_hubHeroPosition, _hubHeroRotation);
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
            // The profile frames the captain standing upright.
            var head = (_posed != null ? _basePosition : hero.position) + Vector3.up * 1.73f;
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
            // restoreHero is the way back to the hub, so the captain returns to the hub pose.
            var heroPosition = restoreHero ? _hubHeroPosition : _basePosition;
            var heroRotation = restoreHero ? _hubHeroRotation : _baseRotation;
            var heroFrom = _posed != null ? _posed.position : default;
            var heroFromRotation = _posed != null ? _posed.rotation : Quaternion.identity;
            const float duration = .48f;
            for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
            {
                if (_camera == null) yield break;
                float blend = Mathf.SmoothStep(0f, 1f, time / duration);
                _camera.transform.SetPositionAndRotation(Vector3.Lerp(from, position, blend),
                    Quaternion.Slerp(fromRotation, rotation, blend));
                _camera.fieldOfView = Mathf.Lerp(fromFov, fov, blend);
                if (_posed != null)
                    _posed.SetPositionAndRotation(Vector3.Lerp(heroFrom, heroPosition, blend),
                        Quaternion.Slerp(heroFromRotation, heroRotation, blend));
                yield return null;
            }
            if (_camera != null)
            {
                _camera.transform.SetPositionAndRotation(position, rotation);
                _camera.fieldOfView = fov;
            }
            if (_posed != null) _posed.SetPositionAndRotation(heroPosition, heroRotation);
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
            foreach (var material in _heroMaterials) Destroy(material);
        }
    }
}
