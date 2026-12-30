using UnityEngine;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    public sealed class BarkOverheadTextDriver : MonoBehaviour
    {
        public DialogueBarkPresentationService Presentation { get; set; }

        void LateUpdate()
        {
            Presentation?.Tick();
        }
    }
}
