using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Reactive;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface IReactiveTreeRepository : IBehaviourTreeRepository
    {
        bool TryFindReaction(InterruptKind kind, out string reactionId);
    }

    public class BehaviourTreeReactiveRepository : IReactiveTreeRepository
    {
        public const string ReactionLevel = "reaction";
        public const string StepLevel = "step";
        public const string ActionLevel = "action";

        string _address;
        bool _loaded;
        IBehaviourNodeRepository reactionList;
        IBehaviourNodeRepository stepList;
        IBehaviourNodeRepository actionList;
        Dictionary<InterruptKind, string> reactionByKind;

        public IBehaviourNodeRepository GetNodeList(string type)
        {
            EnsureLoaded();

            switch (type.ToLower())
            {
                case ReactionLevel:
                    return reactionList;
                case StepLevel:
                    return stepList;
                case ActionLevel:
                    return actionList;
            }

            return null;
        }

        public BaseNode GetNodeById(string id, string type)
        {
            return GetNodeList(type)?.Get(id);
        }

        public bool Load(string address)
        {
            _address = address ?? string.Empty;
            _loaded = false;
            reactionByKind = null;
            return true;
        }

        public bool TryFindReaction(InterruptKind kind, out string reactionId)
        {
            reactionId = null;

            if (kind == null)
                return false;

            EnsureLoaded();

            if (reactionByKind == null)
            {
                reactionByKind = new Dictionary<InterruptKind, string>();

                var all = reactionList?.GetAll();

                if (all != null)
                {
                    foreach (var node in all)
                    {
                        if (node is Reaction reaction && reaction.kind != null && !reactionByKind.ContainsKey(reaction.kind))
                            reactionByKind.Add(reaction.kind, reaction.id);
                    }
                }
            }

            return reactionByKind.TryGetValue(kind, out reactionId);
        }

        public string[] GetTreeTypeOrdered()
        {
            return new[] { ReactionLevel, StepLevel, ActionLevel };
        }

        void EnsureLoaded()
        {
            if (_loaded)
                return;

            string location = $"{SettingsLoader.GetBehaviourTreeLocation()}/Reactive/{_address}";

            reactionList = Resources.Load<ReactionList>($"{location}/ReactionList");
            stepList = Resources.Load<StepList>($"{location}/StepList");
            actionList = Resources.Load<ActionList>($"{location}/ActionList");

            if (reactionList == null || stepList == null || actionList == null)
                Debug.LogWarning($"Reactive behaviour tree at '{location}' is incomplete; no reactions will run.");
            else
                Debug.Log($"{reactionList.GetAll().Length} Reaction(s) loaded");

            _loaded = true;
        }
    }
}
