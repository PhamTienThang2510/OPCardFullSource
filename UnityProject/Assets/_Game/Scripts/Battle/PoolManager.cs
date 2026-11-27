using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>Pools GameObjects by key (prefab name / fx key). Released objects are deactivated.</summary>
    public sealed class PoolManager
    {
        private readonly Dictionary<string, Stack<GameObject>> _free = new Dictionary<string, Stack<GameObject>>();
        private readonly Transform _root;

        public PoolManager(Transform root) { _root = root; }

        public GameObject Get(string key, Func<GameObject> create, Transform parent = null)
        {
            GameObject go = null;
            if (_free.TryGetValue(key, out var stack))
                while (stack.Count > 0 && go == null) go = stack.Pop(); // skip destroyed entries
            if (go == null) go = create();
            go.transform.SetParent(parent ? parent : _root, false);
            go.SetActive(true);
            return go;
        }

        public void Release(string key, GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            go.transform.SetParent(_root, false);
            if (!_free.TryGetValue(key, out var stack)) _free[key] = stack = new Stack<GameObject>();
            stack.Push(go);
        }

        /// <summary>Loads a prefab from Resources/Prefabs, or builds a placeholder when it is missing.</summary>
        public static GameObject Instantiate(string prefabName, Func<GameObject> fallback)
        {
            var prefab = Resources.Load<GameObject>("Prefabs/" + prefabName);
            var go = prefab != null ? UnityEngine.Object.Instantiate(prefab) : fallback();
            go.name = prefabName;
            return go;
        }
    }
}
