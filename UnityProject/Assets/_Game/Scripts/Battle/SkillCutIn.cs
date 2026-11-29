using System.Collections;
using GameProto.Core.Config;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.Battle
{
    /// <summary>
    /// Cut-in banner for skills whose performance has SkillShowType 1 (BattleFxMap.Entry.cutIn), as in the original:
    /// the hero's cut-in art (UI/herocutsee, UIAssetMap key "Heroes/cutin_{modelKey}") on a diagonal band at the top
    /// left with the skill name, sliding in while the caster starts the skill. The action is not paused.
    /// </summary>
    public sealed class SkillCutIn : MonoBehaviour
    {
        public const float SlideSeconds = 0.18f;
        public const float HoldSeconds = 1.0f;
        public const float FadeSeconds = 0.25f;

        private RectTransform _band;
        private CanvasGroup _group;
        private Image _art;
        private Text _name;
        private Coroutine _routine;

        public static SkillCutIn Create(Transform parent)
        {
            var go = new GameObject("SkillCutIn");
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1f;
            var view = go.AddComponent<SkillCutIn>();
            view.Build(go.transform);
            go.SetActive(false);
            return view;
        }

        private void Build(Transform root)
        {
            _band = new GameObject("Band", typeof(RectTransform)).GetComponent<RectTransform>();
            _band.SetParent(root, false);
            _band.anchorMin = _band.anchorMax = new Vector2(0f, 1f);
            _band.pivot = new Vector2(0f, 1f);
            _band.sizeDelta = new Vector2(760f, 330f);
            _band.anchoredPosition = new Vector2(0f, -60f);
            _group = _band.gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;

            var stripe = new GameObject("Stripe", typeof(RectTransform)).GetComponent<RectTransform>();
            stripe.SetParent(_band, false);
            stripe.anchorMin = new Vector2(-0.1f, 0.22f);
            stripe.anchorMax = new Vector2(1.05f, 0.62f);
            stripe.offsetMin = stripe.offsetMax = Vector2.zero;
            stripe.localRotation = Quaternion.Euler(0f, 0f, 12f);
            stripe.gameObject.AddComponent<Image>().color = new Color(0.16f, 0.78f, 0.42f, 0.92f);

            _art = new GameObject("Art", typeof(RectTransform)).AddComponent<Image>();
            var art = _art.rectTransform;
            art.SetParent(_band, false);
            art.anchorMin = new Vector2(0.02f, 0f);
            art.anchorMax = new Vector2(0.52f, 1f);
            art.offsetMin = art.offsetMax = Vector2.zero;
            _art.preserveAspect = true;
            _art.raycastTarget = false;

            _name = new GameObject("Name", typeof(RectTransform)).AddComponent<Text>();
            var name = _name.rectTransform;
            name.SetParent(_band, false);
            name.anchorMin = new Vector2(0.36f, 0.12f);
            name.anchorMax = new Vector2(1f, 0.42f);
            name.offsetMin = name.offsetMax = Vector2.zero;
            name.localRotation = Quaternion.Euler(0f, 0f, 12f);
            _name.font = Game.Client.Core.GameAssets.Font;
            _name.fontSize = 46;
            _name.fontStyle = FontStyle.BoldAndItalic;
            _name.alignment = TextAnchor.MiddleCenter;
            _name.color = Color.white;
            _name.raycastTarget = false;
            var outline = _name.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.05f, 0.25f, 0.1f, 0.9f);
            outline.effectDistance = new Vector2(2f, -2f);
        }

        /// <summary>Shows the banner for <paramref name="hero"/>; <paramref name="speed"/> is the playback speed.</summary>
        public void Show(HeroConfig hero, string skillName, float speed)
        {
            var art = hero != null ? Game.Client.UI.UIAssets.LoadSprite("Heroes/cutin_" + hero.ModelKey) : null;
            _art.sprite = art;
            _art.enabled = art != null;
            _name.text = skillName ?? "";
            gameObject.SetActive(true);
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(Play(Mathf.Max(0.1f, speed)));
        }

        public void Hide()
        {
            if (_routine != null) StopCoroutine(_routine);
            _routine = null;
            gameObject.SetActive(false);
        }

        private IEnumerator Play(float speed)
        {
            float width = _band.sizeDelta.x;
            for (float t = 0f; t < SlideSeconds; t += Time.deltaTime * speed)
            {
                float k = 1f - (1f - t / SlideSeconds) * (1f - t / SlideSeconds);
                _band.anchoredPosition = new Vector2(-width * (1f - k), _band.anchoredPosition.y);
                _group.alpha = k;
                yield return null;
            }
            _band.anchoredPosition = new Vector2(0f, _band.anchoredPosition.y);
            _group.alpha = 1f;
            for (float t = 0f; t < HoldSeconds; t += Time.deltaTime * speed) yield return null;
            for (float t = 0f; t < FadeSeconds; t += Time.deltaTime * speed)
            {
                _group.alpha = 1f - t / FadeSeconds;
                yield return null;
            }
            _routine = null;
            gameObject.SetActive(false);
        }
    }
}
