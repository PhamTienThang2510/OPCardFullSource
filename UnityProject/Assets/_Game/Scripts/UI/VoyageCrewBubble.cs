using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// The original crew shout bubble (OP_guaji_tex018: Luffy or Chopper) that pops up above the voyage ship just
    /// before a chest hits it.
    /// </summary>
    internal sealed class VoyageCrewBubble : MonoBehaviour
    {
        private const float PopSeconds = 0.17f;
        /// <summary>Bubble width on the canvas; height follows the art.</summary>
        private const float Width = 150f;
        /// <summary>Pixel rects of the two bubbles in OP_guaji_tex018 (x, y from bottom, w, h).</summary>
        private static readonly Rect[] Cells = { new Rect(13, 312, 222, 164), new Rect(269, 312, 221, 161) };
        private static Sprite[] _sprites;

        private RectTransform _rect;
        private CanvasGroup _group;
        private Image _image;
        private Func<Vector2> _position;
        private float _age;

        public static VoyageCrewBubble Create(RectTransform parent, Func<Vector2> position)
        {
            var rect = UIFactory.Rect(parent, "Crew bubble", Vector2.zero, Vector2.zero);
            rect.pivot = new Vector2(0.06f, 0.04f); // the tail tip, bottom-left
            var bubble = rect.gameObject.AddComponent<VoyageCrewBubble>();
            bubble._position = position;
            bubble._rect = rect;
            bubble._image = rect.gameObject.AddComponent<Image>();
            bubble._image.raycastTarget = false;
            bubble._image.preserveAspect = true;
            bubble._group = rect.gameObject.AddComponent<CanvasGroup>();
            bubble._group.blocksRaycasts = false;
            rect.gameObject.SetActive(false);
            return bubble;
        }

        private static Sprite[] Sprites()
        {
            if (_sprites != null) return _sprites;
            var texture = UIAssets.LoadTexture("Voyage/crew_bubbles");
            if (texture == null) return _sprites = new Sprite[0];
            _sprites = new Sprite[Cells.Length];
            for (int i = 0; i < Cells.Length; i++)
                _sprites[i] = Sprite.Create(texture, Cells[i], new Vector2(0.5f, 0.5f), 100f);
            return _sprites;
        }

        public void Show()
        {
            var sprites = Sprites();
            if (sprites.Length == 0) return;
            var sprite = sprites[UnityEngine.Random.Range(0, sprites.Length)];
            _image.sprite = sprite;
            _rect.sizeDelta = new Vector2(Width, Width * sprite.rect.height / sprite.rect.width);
            _age = 0f;
            gameObject.SetActive(true);
            _rect.SetAsLastSibling();
            UpdatePose();
        }

        public void Hide() => gameObject.SetActive(false);

        private void LateUpdate()
        {
            _age += Time.unscaledDeltaTime;
            UpdatePose();
        }

        private void UpdatePose()
        {
            _rect.anchorMin = _rect.anchorMax = _position();
            _rect.anchoredPosition = Vector2.zero;
            float pop = Mathf.Clamp01(_age / PopSeconds);
            _rect.localScale = Vector3.one * (Mathf.SmoothStep(0f, 1f, pop) + Mathf.Sin(pop * Mathf.PI) * .18f);
        }
    }
}
