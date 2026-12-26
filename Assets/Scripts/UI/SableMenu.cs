// Keyboard focus helper for a SableUi menu panel (T41).
// It keeps the amber SelectMark bar on the button the EventSystem has selected, so arrow-key and
// Tab movement is easy to see. Arrow keys are handled by the EventSystem (see SableUi.WireVerticalMenu);
// this script adds Tab / Shift+Tab, which uGUI does not do by default.
// Put it on the menu panel object inside the canvas, so it only runs while the menu is visible.

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class SableMenu : MonoBehaviour
    {
        public Button[] buttons = new Button[0];

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                bool back = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                MoveSelection(back ? -1 : 1);
            }
            Sync();
        }

        /// <summary>Wires vertical keyboard navigation, selects the first button and shows its mark.</summary>
        public static SableMenu Wire(GameObject host, Button[] buttons, Button initial)
        {
            SableMenu menu = host.GetComponent<SableMenu>();
            if (menu == null) menu = host.AddComponent<SableMenu>();
            menu.buttons = buttons;
            SableUi.WireVerticalMenu(buttons, initial);
            menu.Sync();
            return menu;
        }

        /// <summary>Moves the keyboard focus by step buttons through the list, wrapping at both ends.</summary>
        public void MoveSelection(int step)
        {
            if (buttons == null || buttons.Length == 0) return;
            EventSystem es = SableUi.ActiveEventSystem();
            if (es == null) return;
            int current = -1;
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] != null && buttons[i].gameObject == es.currentSelectedGameObject) { current = i; break; }
            int next = current < 0 ? 0 : ((current + step) % buttons.Length + buttons.Length) % buttons.Length;
            if (buttons[next] != null) es.SetSelectedGameObject(buttons[next].gameObject);
        }

        /// <summary>Shows the amber mark on the selected button only and clears it from the rest.</summary>
        public void Sync()
        {
            EventSystem es = SableUi.ActiveEventSystem();
            GameObject selected = es != null ? es.currentSelectedGameObject : null;
            for (int i = 0; i < buttons.Length; i++)
            {
                Button b = buttons[i];
                if (b == null) continue;
                SableUi.MarkSelected(b, b.gameObject == selected);
            }
        }
    }
}
