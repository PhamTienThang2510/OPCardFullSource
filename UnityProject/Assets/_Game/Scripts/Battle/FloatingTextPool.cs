using System.Collections;
using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>Damage / heal numbers that rise and fade above a unit (TextMesh, pooled).</summary>
    public sealed class FloatingTextPool
    {
        private const string Key = "FloatingText";
        private readonly PoolManager _pool;
        private readonly MonoBehaviour _runner;
        private readonly Font _font;

        public FloatingTextPool(PoolManager pool, MonoBehaviour runner, Font font)
        {
            _pool = pool;
            _runner = runner;
            _font = font;
        }

        public void Show(string text, Vector3 position, Color color, float scale = 1f)
        {
            var go = _pool.Get(Key, Create);
            var tm = go.GetComponent<TextMesh>();
            tm.text = text;
            tm.color = color;
            tm.characterSize = 0.1f * scale;
            go.transform.position = position;
            if (_runner != null && _runner.isActiveAndEnabled) _runner.StartCoroutine(Animate(go, tm, color));
            else _pool.Release(Key, go);
        }

        private GameObject Create()
        {
            var go = new GameObject(Key);
            var tm = go.AddComponent<TextMesh>();
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontSize = 64;
            tm.fontStyle = FontStyle.Bold;
            if (_font != null)
            {
                tm.font = _font;
                go.GetComponent<MeshRenderer>().sharedMaterial = _font.material;
            }
            go.AddComponent<Billboard>();
            return go;
        }

        private IEnumerator Animate(GameObject go, TextMesh tm, Color color)
        {
            var start = go.transform.position;
            const float duration = 0.9f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                go.transform.position = start + Vector3.up * (0.8f * k);
                tm.color = new Color(color.r, color.g, color.b, 1f - k * k);
                yield return null;
            }
            _pool.Release(Key, go);
        }
    }
}
