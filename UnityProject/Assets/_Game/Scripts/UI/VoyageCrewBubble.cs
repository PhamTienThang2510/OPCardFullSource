using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// The original crew shout bubble (OP_guaji_tex018: Luffy or Chopper) that pops up above the voyage ship just
    /// before a chest hits it: overshoot pop, short hold, fade.
    /// </summary>
    internal sealed class VoyageCrewBubble : MonoBehaviour
    {
        private const float PopSeconds = 0.28f, HoldSeconds = 1.6f, FadeSeconds = 0.3f;
        /// <summary>Bubble width on the canvas; height follows the art.</summary>
        private const float Width = 150f;
        /// <summary>Pixel rects of the two bubbles in OP_guaji_tex018 (x, y from bottom, w, h).</summary>
        private static readonly Rect[] Cells = { new Rect(13, 312, 222, 164), new Rect(269, 312, 221, 161) };
        private static Sprite[] _sprites;

        private RectTransform _rect;
        private CanvasGroup _group;
        private Image _image;
        private float _age = -1f;

        public static VoyageCrewBubble Create(RectTransform parent)
        {
            var rect = UIFactory.Rect(parent, "Crew bubble", Vector2.zero, Vector2.zero);
            rect.pivot = new Vector2(0.06f, 0.04f); // the tail tip, bottom-left
            var bubble = rect.gameObject.AddComponent<VoyageCrewBubble>();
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

        /// <summary>Pops a random crew bubble up with its tail tip at <paramref name="viewport"/> (0..1 screen coordinates).</summary>
        public void Show(Vector2 viewport)
        {
            var sprites = Sprites();
            if (sprites.Length == 0) return;
            var sprite = sprites[Random.Range(0, sprites.Length)];
            _image.sprite = sprite;
            _rect.sizeDelta = new Vector2(Width, Width * sprite.rect.height / sprite.rect.width);
            _rect.anchorMin = _rect.anchorMax = viewport;
            _rect.anchoredPosition = Vector2.zero;
            _age = 0f;
            gameObject.SetActive(true);
            _rect.SetAsLastSibling();
            Update();
        }

        private void Update()
        {
            if (_age < 0f) return;
            _age += Time.unscaledDeltaTime;
            float pop = Mathf.Clamp01(_age / PopSeconds);
            // Overshoot to 1.15 then settle at 1.
            float scale = pop < 1f ? Mathf.Sin(pop * Mathf.PI * 0.75f) / Mathf.Sin(Mathf.PI * 0.75f) * 1.15f
                                   : 1f + 0.15f * Mathf.Max(0f, 1f - (_age - PopSeconds) / 0.15f);
            _rect.localScale = Vector3.one * Mathf.Max(0.01f, scale);
            float fadeStart = PopSeconds + HoldSeconds;
            _group.alpha = _age < fadeStart ? 1f : 1f - (_age - fadeStart) / FadeSeconds;
            if (_age >= fadeStart + FadeSeconds)
            {
                _age = -1f;
                gameObject.SetActive(false);
            }
        }
    }
}
