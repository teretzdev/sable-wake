using BardTreeLtd.Shared.Timing;
using TMPro;
using UnityEngine;


namespace BardTreeLtd.CivilAiSystem.Demo
{
    public class ClockDisplay : MonoBehaviour
    {
        ITimeService timeService;
        [SerializeField] private TextMeshPro text;

        void Awake()
        {
            timeService = BardTreeLtd.Shared.Module.ModuleInitializer.GetService<ITimeService>();
        }

        void Update()
        {
            if (timeService != null)
                text.text = timeService.GetTimeOfDay().ToString();
        }
    }
}
