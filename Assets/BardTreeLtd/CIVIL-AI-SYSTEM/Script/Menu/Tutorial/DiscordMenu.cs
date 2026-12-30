#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Menu.Discord
{
    public class DiscordMenu 
    {
        [MenuItem("BardTreeLtd/Civil AI/Help/Discord", false, 121)]
        static void Init()
        {
            Application.OpenURL("https://discord.gg/cKrYXU8xh4");
        }
    }
}
#endif