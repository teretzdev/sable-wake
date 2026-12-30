using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEngine;

namespace BardTreeLtd.Shared.Requirements
{
    [CreateAssetMenu(fileName = "ConditionTimeOfDay", menuName = "BardTreeLtd/Requirement/Condition/Time/Time of Day", order = 1)]
    public class ConditionTimeOfDay : ConditionStrategy
    {
        public NullableValueFloat startTime;
        public NullableValueFloat endTime;

        public override bool IsMet(IAgentService agent)
        {
            var timeService = ModuleInitializer.GetService<ITimeService>();
            if (timeService != null)
            {
                var currentTime = timeService.GetTimeOfDay();
                if (startTime.HasValue && currentTime < startTime.Value)
                    return false;
                if (endTime.HasValue && endTime.Value < currentTime)
                    return false;
                return true;
            }
            return true;
        }
    }
}
