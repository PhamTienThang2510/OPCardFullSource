using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.UI
{
    /// <summary>
    /// Art of the hub hero picker: popup sprites, and per modelKey the original
    /// display model (AssetResources/_Config/Data/models/heros/2xxxx). Lives at Resources/UI/HubHeroMap;
    /// rebuilt by the menu Game/Build Hub Hero Map.
    /// </summary>
    public sealed class HubHeroMap : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string key;
            public GameObject display;
            public RuntimeAnimatorController stand;
        }

        public Sprite frame, card, check, checkBack, swapButton, highlight;
        public List<Entry> entries = new List<Entry>();

        private static HubHeroMap _instance;

        public static HubHeroMap Load()
        {
            if (_instance == null) _instance = Resources.Load<HubHeroMap>("UI/HubHeroMap");
            return _instance;
        }

        public Entry Find(string key)
        {
            foreach (var entry in entries)
                if (entry.key == key) return entry;
            return default;
        }
    }
}
