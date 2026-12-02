using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// Plays the Adventure map's opening: renders the original 3D map table into a texture and fades the
    /// island name plates in afterwards. The 3D scene sleeps while another screen covers the map.
    /// </summary>
    internal sealed class AdventureMapView : MonoBehaviour
    {
        // A slow first frame (scene load) must not swallow the start of the animation.
        private const float MaxStep = .05f;
        private static readonly Vector3 Away = new Vector3(0f, -2000f, 0f);
        private static readonly int Clock = Shader.PropertyToID("_MapClock");

        private readonly List<(CanvasGroup group, float from, float to)> _reveals =
            new List<(CanvasGroup, float, float)>();
        private SummonCinematic _world;
        private RenderTexture _texture;
        private float _time;

        internal Texture Picture => _texture;
        internal float Seconds => _time;

        /// <summary>Starts the map into the given image.</summary>
        internal static AdventureMapView Open(RawImage image)
        {
            var view = image.gameObject.AddComponent<AdventureMapView>();
            var prefab = Resources.Load<GameObject>("UI/AdventureMapScene");
            if (prefab == null)
            {
                image.color = Color.black;
                return view;
            }
            view._texture = new RenderTexture(1920, 1080, 24) { antiAliasing = 4, name = "AdventureMap" };
            view._world = Instantiate(prefab, Away, Quaternion.identity).GetComponent<SummonCinematic>();
            view._world.View.targetTexture = view._texture;
            image.texture = view._texture;
            view.Apply();
            return view;
        }

        /// <summary>Fades the group in between the two moments of the opening.</summary>
        internal void Reveal(CanvasGroup group, float from, float to)
        {
            _reveals.Add((group, from, to));
            group.alpha = Mathf.InverseLerp(from, to, _time);
        }

        private void Update()
        {
            _time += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            Apply();
        }

        private void Apply()
        {
            Shader.SetGlobalFloat(Clock, _time);
            if (_world != null) _world.Sample(_time);
            foreach (var reveal in _reveals)
                reveal.group.alpha = Mathf.InverseLerp(reveal.from, reveal.to, _time);
        }

        private void OnEnable()
        {
            if (_world != null) _world.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            if (_world != null) _world.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_world != null)
            {
                _world.View.targetTexture = null;
                Destroy(_world.gameObject);
            }
            if (_texture != null)
            {
                _texture.Release();
                Destroy(_texture);
            }
        }
    }
}
