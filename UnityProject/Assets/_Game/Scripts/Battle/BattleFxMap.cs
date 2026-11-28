using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.Battle
{
    public sealed class BattleFxMap : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public int id;
            public GameObject cast;
            public GameObject castLeft;
            public GameObject castRight;
            public GameObject hit;
            public float hitTime;
            public bool castAtTarget;
            public float castLifetime;
            public float hitLifetime;
            public bool melee;
            public float approachOffset;
            public float facingOffset;
            public string hitAnchor;

            public GameObject CastFor(int team)
            {
                var variant = team == 1 ? castLeft : castRight;
                return variant != null ? variant : cast;
            }
        }

        [Serializable]
        private struct Link
        {
            public int sourceId;
            public int performanceId;
        }

        [SerializeField] private Entry[] entries;
        [SerializeField] private Link[] links;
        private Dictionary<int, Entry> _entries;
        private Dictionary<int, int> _links;

        public Entry Find(int? sourceId, string modelKey, string animKey)
        {
            if (_entries == null)
            {
                _entries = new Dictionary<int, Entry>();
                _links = new Dictionary<int, int>();
                foreach (var entry in entries) _entries[entry.id] = entry;
                foreach (var link in links) _links[link.sourceId] = link.performanceId;
            }

            if (sourceId.HasValue && _links.TryGetValue(sourceId.Value, out int id) &&
                _entries.TryGetValue(id, out var entryBySkill))
                return entryBySkill;

            if (!int.TryParse(modelKey, out int model)) return null;
            int suffix = animKey == "attack" ? 10 : animKey == "skill1" ? 110 : animKey == "skill3" ? 310 : 0;
            return suffix != 0 && _entries.TryGetValue(model * 1000 + suffix, out var entryByModel)
                ? entryByModel : null;
        }
    }
}
