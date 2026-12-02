using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.UI
{
    /// <summary>
    /// Movement of the Baratie kitchen. Entrance and reward bubbles follow the original
    /// UIAdventureDaily_in / _Panel_in / _Panel_idle clips; Sanji's slow bob was measured from the
    /// reference video.
    /// </summary>
    internal sealed class BaratieMotion : MonoBehaviour
    {
        private const float MaxStep = .05f;
        private const float Entrance = .333f;
        private const float SanjiDelay = .13f;
        private const float SanjiPeriod = 3.12f;

        private readonly List<(RectTransform rt, CanvasGroup group, float slide)> _panels =
            new List<(RectTransform, CanvasGroup, float)>();
        private readonly List<(RectTransform rt, Vector2 at)> _bubbles = new List<(RectTransform, Vector2)>();
        private readonly List<CanvasGroup> _dishes = new List<CanvasGroup>();

        private RectTransform _sanji;
        private CanvasGroup _sanjiGroup;
        private Vector2 _sanjiAt;
        private float _time, _opened;
        private bool _entered;

        internal void Sanji(RectTransform sanji)
        {
            _sanji = sanji;
            _sanjiAt = sanji.anchoredPosition;
            _sanjiGroup = sanji.gameObject.AddComponent<CanvasGroup>();
            Apply();
        }

        /// <summary>Called before the screen redraws; the entrance starts with the first drawing.</summary>
        internal void Redraw()
        {
            _panels.Clear();
            _bubbles.Clear();
            _dishes.Clear();
            if (_entered) return;
            _entered = true;
            _opened = _time;
        }

        /// <summary>A full-stage layer that fades in while sliding from <paramref name="slide"/> pixels aside.</summary>
        internal void Panel(RectTransform layer, float slide)
        {
            _panels.Add((layer, layer.gameObject.AddComponent<CanvasGroup>(), slide));
            Apply();
        }

        internal void Dishes(RectTransform layer)
        {
            _dishes.Add(layer.gameObject.AddComponent<CanvasGroup>());
            Apply();
        }

        internal void Bubble(RectTransform bubble)
        {
            _bubbles.Add((bubble, bubble.anchoredPosition));
            Apply();
        }

        private void Update()
        {
            _time += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            Apply();
        }

        private void Apply()
        {
            float since = _entered ? _time - _opened : 0f;

            if (_sanji != null)
            {
                float turn = _time / SanjiPeriod * Mathf.PI * 2f;
                _sanji.anchoredPosition = _sanjiAt +
                    new Vector2(1.1f * Mathf.Sin(turn), 10.8f * (1f - Mathf.Cos(turn)) * .5f);
                _sanjiGroup.alpha = Mathf.InverseLerp(SanjiDelay, SanjiDelay + .07f, _time);
            }

            float t = Mathf.Clamp01(since / Entrance);
            float left = 1f - t;
            foreach (var panel in _panels)
            {
                panel.rt.anchoredPosition = new Vector2(panel.slide * left * left * left, 0f);
                panel.group.alpha = t;
            }

            foreach (var group in _dishes) group.alpha = Mathf.Clamp01(since / .5f);

            // Bubbles pop up from below, then breathe on a 1.333 s loop.
            float grow = Mathf.InverseLerp(.117f, .617f, since);
            float loop = Mathf.Repeat(since - .617f, 1.333f);
            float scale = 1f, lift = -18f * (1f - grow);
            if (since > .617f)
            {
                scale = loop < .333f ? Mathf.SmoothStep(1f, .95f, loop / .333f)
                    : loop < 1f ? Mathf.SmoothStep(.95f, 1.05f, (loop - .333f) / .667f)
                    : Mathf.SmoothStep(1.05f, 1f, (loop - 1f) / .333f);
                lift = (scale - 1f) * 60f;
            }
            else scale = grow;
            foreach (var bubble in _bubbles)
            {
                bubble.rt.anchoredPosition = bubble.at + new Vector2(0f, lift);
                bubble.rt.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }
}
