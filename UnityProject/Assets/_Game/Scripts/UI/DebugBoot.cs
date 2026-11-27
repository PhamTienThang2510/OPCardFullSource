using System.IO;
using UnityEngine;

namespace Game.Client.UI
{
    public class DebugBoot : MonoBehaviour
    {
        public GameObject login, loading, mainmenu;

        void Awake()
        {
            var p = Path.Combine(Application.persistentDataPath, "boot.txt");
            var s = File.Exists(p) ? File.ReadAllText(p).Trim() : "login";
            if (login != null) login.SetActive(s == "login");
            if (loading != null) loading.SetActive(s == "loading");
            if (mainmenu != null) mainmenu.SetActive(s == "mainmenu");
        }
    }
}
