#if UNITY_EDITOR
using System.Linq;
using BardTreeLtd.CivilAiSystem.Animation.Core;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.DialogueSystem.Staging;
using UnityEngine;
using CivilAgent = BardTreeLtd.CivilAiSystem.Agent.IAgentService;

namespace BardTreeLtd.DialogueSystem.Integration.CivilAI
{
    // A Civil agent previews on its core animation set. Core sets have no run clip, so a run falls back to the walk.
    internal sealed class CivilStagingPreviewAnimations : IStagingPreviewAnimationSource
    {
        public StagingAnimationSet AnimationsOf(GameObject actor)
        {
            if (actor == null || actor.GetComponentInParent<CivilAgent>(true) == null)
                return null;

            return SetOf((SettingsLoader.GetModuleSettings() as CivilAIModuleSettings)?.animation?.coreSelector);
        }

        // Requirements read a live agent, which edit mode has not got, so the preview takes the unconditional group.
        internal static StagingAnimationSet SetOf(CoreAnimationSelector selector)
        {
            var groups = selector != null ? selector.GetCollections().Where(group => group != null).ToArray() : new CoreAnimationGroup[0];
            var chosen = groups.FirstOrDefault(IsUnconditional) ?? groups.FirstOrDefault();
            if (chosen == null)
                return null;

            var set = chosen.GetAnimationSet();
            return new StagingAnimationSet(set.GetClip(ANIMATION_CLIP_TYPE.IDLE), set.GetClip(ANIMATION_CLIP_TYPE.MOVE), set.GetClip(ANIMATION_CLIP_TYPE.RUN), set.GetClip(ANIMATION_CLIP_TYPE.ROTATE));
        }

        static bool IsUnconditional(CoreAnimationGroup group)
        {
            var requirements = group.requirementCollection;
            return requirements == null || requirements.requirements == null || requirements.requirements.Length == 0;
        }
    }
}
#endif
