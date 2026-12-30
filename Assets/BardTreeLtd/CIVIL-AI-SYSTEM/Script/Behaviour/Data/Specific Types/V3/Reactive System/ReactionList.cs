using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive.Serializer;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive
{
    [CreateAssetMenu(fileName = "ReactionList", menuName = "BardTreeLtd/Civil AI/Behaviour/Reactive/Reaction List", order = 1)]
    public class ReactionList : NodeList<Reaction, DictionaryReaction>
    {
        protected override string NameOf(Reaction node) => node.name;
    }
}
