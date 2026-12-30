using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive.Serializer;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive
{
    [CreateAssetMenu(fileName = "StepList", menuName = "BardTreeLtd/Civil AI/Behaviour/Reactive/Step List", order = 2)]
    public class StepList : NodeList<Step, DictionaryStep>
    {
        protected override string NameOf(Step node) => node.name;
    }
}
