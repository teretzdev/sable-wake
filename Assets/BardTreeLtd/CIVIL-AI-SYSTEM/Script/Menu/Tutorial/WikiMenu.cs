#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Menu.Discord
{
    public class WikiMenu
    {
        [MenuItem("BardTreeLtd/Civil AI/Help/Wiki", false, 120)]
        static void Init()
        {
            Application.OpenURL("https://bardtreelimited.com/");
        }
    }
}
#endif