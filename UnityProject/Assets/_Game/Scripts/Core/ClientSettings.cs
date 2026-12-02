using System;
using UnityEngine;

namespace Game.Client.Core
{
    /// <summary>Device identity and server address, persisted in PlayerPrefs (IndexedDB on WebGL).</summary>
    public static class ClientSettings
    {
        private const string DeviceKey = "gp.deviceId";
        private const string NameKey = "gp.name";
        private const string ServerKey = "gp.serverUrl";
        public const string EditorDefaultServer = "ws://localhost:5015/ws";

        public static string DeviceId
        {
            get
            {
                var id = PlayerPrefs.GetString(DeviceKey, "");
                if (string.IsNullOrEmpty(id))
                {
                    id = Guid.NewGuid().ToString("N");
                    PlayerPrefs.SetString(DeviceKey, id);
                    PlayerPrefs.Save();
                }
                return id;
            }
        }

        public static string PlayerName
        {
            get => PlayerPrefs.GetString(NameKey, "");
            set { PlayerPrefs.SetString(NameKey, value ?? ""); PlayerPrefs.Save(); }
        }

        /// <summary>modelKey of the hero standing on the hub; empty = default captain. Kept on this device only.</summary>
        public static string HubHeroKey
        {
            get => PlayerPrefs.GetString("gp.hubHeroKey", "");
            set { PlayerPrefs.SetString("gp.hubHeroKey", value ?? ""); PlayerPrefs.Save(); }
        }

        /// <summary>Hero picker: tapping an owned portrait swaps at once.</summary>
        public static bool QuickSelect
        {
            get => PlayerPrefs.GetInt("gp.quickSelect", 1) == 1;
            set { PlayerPrefs.SetInt("gp.quickSelect", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static string ServerUrl
        {
            get
            {
                var saved = PlayerPrefs.GetString(ServerKey, "");
                return string.IsNullOrEmpty(saved) ? DefaultServerUrl(Application.absoluteURL) : saved;
            }
            set { PlayerPrefs.SetString(ServerKey, value ?? ""); PlayerPrefs.Save(); }
        }

        /// <summary>Forgets the saved server and character name. The device id (= the account) is kept.</summary>
        public static void ClearCache()
        {
            PlayerPrefs.DeleteKey(NameKey);
            PlayerPrefs.DeleteKey(ServerKey);
            PlayerPrefs.Save();
        }

        /// <summary>On WebGL the page is served by the game server, so /ws lives on the same origin.</summary>
        public static string DefaultServerUrl(string pageUrl)
        {
            if (string.IsNullOrEmpty(pageUrl) || !Uri.TryCreate(pageUrl, UriKind.Absolute, out var page) ||
                (page.Scheme != "http" && page.Scheme != "https"))
                return EditorDefaultServer;
            var scheme = page.Scheme == "https" ? "wss" : "ws";
            return $"{scheme}://{page.Authority}/ws";
        }
    }
}
