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

        /// <summary>True for the confirm dialog's own menu: it is the only menu that takes Tab while a confirm is open.</summary>
        public bool modal;

        void Update()
        {
            if (SableConfirm.IsOpen && !modal) return; // the confirm dialog owns the keyboard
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

        /// <summary>
        /// Replaces the button list and its arrow-key links. The focus stays on the selected button
        /// when it is still in the list; otherwise the first button gets the focus.
        /// </summary>
        public void SetButtons(Button[] list, bool keepFocus = true)
        {
            buttons = list ?? new Button[0];
            if (buttons.Length == 0) return;
            for (int i = 0; i < buttons.Length; i++)
            {
                Button b = buttons[i];
                if (b == null) continue;
                var nav = new Navigation { mode = Navigation.Mode.Explicit };
                nav.selectOnUp = buttons[(i - 1 + buttons.Length) % buttons.Length];
                nav.selectOnDown = buttons[(i + 1) % buttons.Length];
                b.navigation = nav;
            }
            EventSystem es = SableUi.ActiveEventSystem();
            GameObject selected = es != null ? es.currentSelectedGameObject : null;
            bool inList = false;
            if (keepFocus && selected != null)
                for (int i = 0; i < buttons.Length; i++)
                    if (buttons[i] != null && buttons[i].gameObject == selected) inList = true;
            if (!inList) SableUi.Select(buttons[0].gameObject);
            Sync();
        }

        /// <summary>Moves the keyboard focus by step buttons through the list, wrapping at both ends.</summary>
        public void MoveSelection(int step)
        {
            EventSystem es = SableUi.ActiveEventSystem();
            if (es == null || buttons.Length == 0) return;
            int current = -1;
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i].gameObject == es.currentSelectedGameObject) { current = i; break; }
            int next = current < 0 ? 0 : ((current + step) % buttons.Length + buttons.Length) % buttons.Length;
            es.SetSelectedGameObject(buttons[next].gameObject);
        }

        /// <summary>Shows the amber mark on the selected button only and clears it from the rest.</summary>
        public void Sync()
        {
            EventSystem es = SableUi.ActiveEventSystem();
            GameObject selected = es != null ? es.currentSelectedGameObject : null;
            for (int i = 0; i < buttons.Length; i++)
                SableUi.MarkSelected(buttons[i], buttons[i].gameObject == selected);
        }
    }
}
