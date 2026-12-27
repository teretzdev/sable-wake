// Small modal confirm panel in the SableUi style (T41 follow-up).
// It sits on its own canvas with sortingOrder 200, above the pause menu (100) and the nav bar (50),
// and dims the screen so a click cannot reach the screen behind it. Keyboard: focus starts on
// Cancel, Up / Down and Tab / Shift+Tab move between the two buttons, Enter (Submit) chooses, and
// Esc cancels. The opener passes two callbacks; the dialog hides itself before it calls them.

using System;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class SableConfirm : MonoBehaviour
    {
        public const string HintText = "Esc: cancel  ·  Arrows / Tab: move  ·  Enter: choose";
        public const string CancelLabel = "Cancel";
        public const int CanvasSortingOrder = 200;

        public static SableConfirm Instance { get; private set; }

        /// <summary>True while a confirm dialog is open on screen.</summary>
        public static bool IsOpen
        {
            get { return Instance != null && Instance.open; }
        }

        // UI references (public for the editor self-test).
        public Canvas canvas;
        public Text titleText;
        public Text bodyText;
        public Button cancelButton;
        public Button confirmButton;
        public SableMenu menu;

        bool built;
        bool open;
        Action onConfirm;
        Action onCancel;

        void Awake()
        {
            if (Instance == null) Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // ----- Build the dialog from code -----

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();

            canvas = SableUi.MakeCanvas(transform, "Confirm Canvas");
            canvas.sortingOrder = CanvasSortingOrder;
            Transform root = canvas.transform;

            // Full-screen dim that blocks clicks to the screen behind the dialog.
            Color dim = SablePalette.UiPanel;
            dim.a = 0.62f;
            GameObject backdrop = SableUi.Panel(root, "Dim", Vector2.zero, SableUi.RefResolution, dim);
            backdrop.GetComponent<Image>().raycastTarget = true;

            GameObject panel = SableUi.Panel(root, "ConfirmPanel", new Vector2(410f, -193f), new Vector2(460f, 334f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            Transform p = panel.transform;

            titleText = SableUi.Label(p, "Title", "", 28, TextAnchor.MiddleLeft,
                new Vector2(28f, -22f), new Vector2(404f, 40f), SablePalette.UiText, true);
            bodyText = SableUi.Label(p, "Body", "", 17, TextAnchor.UpperLeft,
                new Vector2(28f, -70f), new Vector2(404f, 108f), SablePalette.UiTextDim, false, true);

            cancelButton = SableUi.Button(p, "CancelButton", CancelLabel, new Vector2(28f, -196f), new Vector2(404f, 46f),
                OnCancelClick, out _, true);
            confirmButton = SableUi.Button(p, "ConfirmButton", "Confirm", new Vector2(28f, -250f), new Vector2(404f, 46f),
                OnConfirmClick, out _);
            SableUi.Label(p, "Hint", HintText, 14, TextAnchor.MiddleLeft,
                new Vector2(28f, -302f), new Vector2(404f, 22f), SablePalette.UiTextDim);

            menu = SableMenu.Wire(panel, new[] { cancelButton, confirmButton }, cancelButton);
            menu.modal = true; // the only menu that takes Tab while a confirm is open
            canvas.gameObject.SetActive(false);
        }

        // ----- Open, confirm, cancel -----

        /// <summary>Shows the dialog with the given texts. Cancel has the keyboard focus.</summary>
        public void Open(string title, string body, string confirmLabel, Action confirm, Action cancel)
        {
            if (!built) BuildUi();
            Instance = this;
            onConfirm = confirm;
            onCancel = cancel;
            open = true;
            titleText.text = title ?? "";
            bodyText.text = body ?? "";
            Text label = confirmButton.GetComponentInChildren<Text>();
            if (label != null) label.text = string.IsNullOrEmpty(confirmLabel) ? "Confirm" : confirmLabel;
            canvas.gameObject.SetActive(true);
            if (menu != null) menu.enabled = true;
            SableUi.Select(cancelButton.gameObject);
            if (menu != null) menu.Sync();
        }

        void Update()
        {
            if (!open) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Cancel();
        }

        public void OnConfirmClick()
        {
            Confirm();
        }

        public void OnCancelClick()
        {
            Cancel();
        }

        public void Confirm()
        {
            if (!open) return;
            Action action = onConfirm;
            Hide();
            if (action != null) action();
        }

        public void Cancel()
        {
            if (!open) return;
            Action action = onCancel;
            Hide();
            if (action != null) action();
        }

        /// <summary>Hides the dialog and clears the pending callbacks and the keyboard focus.</summary>
        public void Hide()
        {
            open = false;
            onConfirm = null;
            onCancel = null;
            if (canvas != null) canvas.gameObject.SetActive(false);
            SableUi.ClearSelection();
        }
    }
}
