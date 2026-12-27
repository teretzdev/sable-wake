// METADATA file_path: `Assets/Junkyard/JunkyardHUD.cs`
// Junkyard HUD: HP bar, timer, bag/slots, messages. Minimal immediate-mode UI.
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace LLMController.Junkyard
{
    public class JunkyardHUD : MonoBehaviour
    {
        [Header("HP")]
        public TextMeshProUGUI hpText;
        public Image hpFill;

        [Header("Timer — 10:00 run")]
        public TextMeshProUGUI timerText;

        [Header("Bag / slots — 8 base slots; junk node = 2 slots, wreck = 4 slots")]
        public TextMeshProUGUI bagText;

        [Header("Messages")]
        public TextMeshProUGUI messageText;

        float messageTimer;

        public void SetHP(int current, int max)
        {
            if (hpText != null) hpText.text = $"HP {current}/{max}";
            if (hpFill != null) hpFill.fillAmount = Mathf.Clamp01((float)current / max);
        }

        public void SetTimer(float secondsRemaining)
        {
            if (timerText == null) return;
            int m = Mathf.FloorToInt(secondsRemaining / 60f);
            int s = Mathf.FloorToInt(secondsRemaining % 60f);
            timerText.text = $"{m:D2}:{s:D2}";
            timerText.color = secondsRemaining <= 60f ? Color.red : Color.white;
        }

        public void SetBag(int used, int total)
        {
            if (bagText == null) return;
            bagText.text = $"BAG {used}/{total} slots";
        }

        public void ShowMessage(string msg, float seconds = 4f)
        {
            if (messageText == null) return;
            messageText.text = msg;
            messageText.color = Color.white;
            messageTimer = seconds;
        }

        void Update()
        {
            if (messageTimer > 0f)
            {
                messageTimer -= Time.deltaTime;
                if (messageTimer <= 0f && messageText != null)
                    messageText.text = "";
            }
        }
    }
}
