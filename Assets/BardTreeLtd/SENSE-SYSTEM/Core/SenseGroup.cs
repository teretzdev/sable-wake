using System.Collections.Generic;
using BardTreeLtd.SenseSystem.Debug;
using BardTreeLtd.Shared.Agent;
using UnityEngine;

namespace BardTreeLtd.SenseSystem
{
    [CreateAssetMenu(fileName = "SenseGroup", menuName = "BardTreeLtd/Sense/Group", order = 0)]
    public sealed class SenseGroup : SenseDefinition, ISenseDebugInfo
    {
        [SerializeField] SenseEvaluationMode mode = SenseEvaluationMode.Any;
        [SerializeField] SenseDefinition[] senses;

        public SenseEvaluationMode Mode => mode;
        public IReadOnlyList<SenseDefinition> Senses => senses;

        SenseDebugShape ISenseDebugInfo.Shape => SenseDebugShape.Sphere;
        float ISenseDebugInfo.DebugRange => MaxRange;
        float ISenseDebugInfo.DebugHalfAngle => 0f;
        Color ISenseDebugInfo.DebugColor => new Color(0.72f, 0.48f, 0.14f);

        public override float MaxRange
        {
            get
            {
                if (senses == null || senses.Length == 0)
                    return 0f;

                var max = 0f;
                for (var i = 0; i < senses.Length; i++)
                {
                    if (senses[i] != null && senses[i].MaxRange > max)
                        max = senses[i].MaxRange;
                }

                return max;
            }
        }

        public override bool CanPerceive(IAgentService observer, IAgentService target)
        {
            if (senses == null || senses.Length == 0)
                return false;

            if (mode == SenseEvaluationMode.Any)
            {
                for (var i = 0; i < senses.Length; i++)
                {
                    if (senses[i] != null && senses[i].CanPerceive(observer, target))
                        return true;
                }

                return false;
            }

            for (var i = 0; i < senses.Length; i++)
            {
                if (senses[i] != null && !senses[i].CanPerceive(observer, target))
                    return false;
            }

            return true;
        }
    }
}
