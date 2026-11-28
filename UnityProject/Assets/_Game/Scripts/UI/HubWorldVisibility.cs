using UnityEngine;

namespace Game.Client.UI
{
    // The UI stack disables a screen root when another screen covers it.
    internal sealed class HubWorldVisibility : MonoBehaviour
    {
        private GameObject _world;
        private bool _ownsWorld;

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

        private void OnEnable()
        {
            if (_world != null) _world.SetActive(true);
        }

        private void OnDisable()
        {
            if (_world != null) _world.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_ownsWorld && _world != null) Destroy(_world);
        }
    }
}
