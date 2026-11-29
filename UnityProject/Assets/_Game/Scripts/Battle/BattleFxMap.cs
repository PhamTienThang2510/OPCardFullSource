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
            /// <summary>Original effect names (EffectName), also when the prefab is missing from the asset pack.</summary>
            public string castName;
            public string hitName;

            // Original action layout (EffectPerfor, tools/gen-battle-fx-map.py): the preparation state plays at home,
            // the move state while travelling (moveTime), the attack state at the destination, the back state on the
            // way home (backTime). Hit / scene times are seconds from the start of the action.
            /// <summary>WhetherMove: 0 stay, 1 melee (gap 1 + approachOffset), 3 into the targets, 4 mid-field pulled back by approachOffset.</summary>
            public int moveType;
            public float moveTime;
            public float backTime;
            public string prepAction;
            public string moveAction;
            public string attackAction;
            public string backAction;
            public float[] hitTimes;
            /// <summary>Knock-up strength per hit (u_HitVelocityY, aligned with hitTimes; empty / 0 = plain hit).</summary>
            public float[] hitLifts;
            /// <summary>When the hit prefab spawns (u_EffectTime); empty = on every hit.</summary>
            public float[] effectTimes;
            public GameObject scene;
            /// <summary>SceneEffectType; only 5 (centred on the targets, e.g. Hancock's Slave Arrows) is placed so far.</summary>
            public int sceneType;
            public float sceneDelay;
            public float sceneLifetime;
            /// <summary>SkillShowType 1: the skill opens with the hero's cut-in banner.</summary>
            public bool cutIn;

            public bool HasActions => !string.IsNullOrEmpty(attackAction);

            /// <summary>Cast prefab for a side; a <see cref="ProceduralBattleFx"/> stand-in when the original is missing.</summary>
            public GameObject CastFor(int team)
            {
                var variant = team == 1 ? castLeft : castRight;
                if (variant != null) return variant;
                return cast != null ? cast : ProceduralBattleFx.Template(castName);
            }

            /// <summary>Hit prefab; a <see cref="ProceduralBattleFx"/> stand-in when the original is missing.</summary>
            public GameObject Hit => hit != null ? hit : ProceduralBattleFx.Template(hitName);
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
