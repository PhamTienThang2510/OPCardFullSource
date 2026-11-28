using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Battle
{
    internal sealed class BattleSparkMaterial : MonoBehaviour
    {
        private readonly List<Material> _materials = new();

        public void Own(Material material) => _materials.Add(material);

        private void OnDestroy()
        {
            foreach (var material in _materials) Destroy(material);
        }
    }
}
