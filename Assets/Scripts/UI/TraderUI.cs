// Trader stall panel (T33). Opens from a Goblin Town trader stall.
// Shows carried scrap and bag space, one Buy button per item, and the messages «Bag full»
// and «Need [price] scrap». Sold-out items grey out.

using System;
using Breachline.Raid;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class TraderUI : MonoBehaviour
    {
        public TraderStall stall;
        public Haul haul;
        public Bag bag;
        public Action onChanged;

        public Text topText;
        public Text messageText;
        public Button[] buyButtons = new Button[0];
        public Text[] rowTexts = new Text[0];
        public Button closeButton;

        bool built;

        void Awake()
        {
            if (stall == null) stall = new TraderStall();
            if (haul == null) haul = new Haul();
            if (bag == null) bag = new Bag();
            BuildUi();
            Refresh();
        }

        public void BuildUi()
        {
            if (built) return;
            built = true;
            SableUi.EnsureEventSystem();
            Transform root = SableUi.MakeCanvas(transform, "Trader Canvas").transform;

            GameObject top = SableUi.Panel(root, "TopBar", new Vector2(0f, -SableNav.BarHeight), new Vector2(1280f, 56f), SablePalette.UiBar);
            SableUi.Panel(top.transform, "Line", new Vector2(0f, -54f), new Vector2(1280f, 2f), SablePalette.SignalAmber);
            SableUi.Label(top.transform, "Title", "TRADER // CARRIED SCRAP ONLY", 24, TextAnchor.MiddleLeft,
                new Vector2(24f, -6f), new Vector2(560f, 42f), SablePalette.SignalAmber, true);
            topText = SableUi.Label(top.transform, "Stats", "", 20, TextAnchor.MiddleRight,
                new Vector2(760f, -8f), new Vector2(496f, 38f), SablePalette.UiText);

            GameObject panel = SableUi.Panel(root, "Stall", new Vector2(250f, -72f - SableNav.BarHeight), new Vector2(780f, 520f),
                SablePalette.UiPanel, SablePalette.SignalAmber);
            int count = stall.items.Count;
            buyButtons = new Button[count];
            rowTexts = new Text[count];
            for (int i = 0; i < count; i++)
            {
                int index = i;
                TraderItem item = stall.items[i];
                rowTexts[i] = SableUi.Label(panel.transform, "Row" + i, item.name + "   " + item.price + " scrap", 18, TextAnchor.MiddleLeft,
                    new Vector2(18f, -14f - i * 38f), new Vector2(520f, 34f), SablePalette.UiText);
                buyButtons[i] = SableUi.Button(panel.transform, "Buy" + i, "BUY", new Vector2(580f, -12f - i * 38f), new Vector2(180f, 32f),
                    () => Buy(index), out Text buyText);
            }

            GameObject bottom = SableUi.Panel(root, "MessageBar", new Vector2(16f, -640f), new Vector2(1248f, 44f), SablePalette.UiBar);
            messageText = SableUi.Label(bottom.transform, "Message", "", 18, TextAnchor.MiddleLeft,
                new Vector2(14f, -4f), new Vector2(920f, 36f), SablePalette.UiText);
            closeButton = SableUi.Button(bottom.transform, "Close", "Close", new Vector2(1010f, -3f), new Vector2(220f, 38f),
                Close, out _);
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        public void Buy(int index)
        {
            if (stall == null || index < 0 || index >= stall.items.Count) return;
            TraderItem item = stall.items[index];
            string result = stall.Buy(item, haul, bag);
            if (result.Length > 0)
                messageText.text = result;
            else if (item.SoldOut)
                messageText.text = "Bought " + item.name + " — sold out";
            else
                messageText.text = "Bought " + item.name;
            Refresh();
            if (onChanged != null) onChanged();
        }

        public void Refresh()
        {
            if (!built) return;
            if (stall == null) stall = new TraderStall();
            if (haul == null) haul = new Haul();
            if (bag == null) bag = new Bag();
            topText.text = "SCRAP " + haul.scrap + "   BAG " + bag.used + "/" + bag.capacity;

            for (int i = 0; i < buyButtons.Length && i < stall.items.Count; i++)
            {
                TraderItem item = stall.items[i];
                bool soldOut = item.SoldOut;
                rowTexts[i].text = item.name + "   " + item.price + " scrap" + (soldOut ? "   SOLD OUT" : "   x" + item.Left);
                rowTexts[i].color = soldOut ? SablePalette.UiTextDim : SablePalette.UiText;
                buyButtons[i].interactable = !soldOut;
                buyButtons[i].GetComponentInChildren<Text>().color = soldOut ? SablePalette.UiTextDim : SablePalette.UiText;
            }
        }
    }
}
