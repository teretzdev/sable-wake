#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Animation.Dynamic;
using BardTreeLtd.CivilAiSystem.Common.Endpoint;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public static class V0110ActionUpdater
    {
        private static DynamicAnimationGroup UpdateAnimationGroup(BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor.AnimationGroup animationGroup)
        {
            return new DynamicAnimationGroup();
        }

        private static ActionList LoadActionList(string name, string fileAddress)
        {
           return Resources.Load<ActionList>(SettingsLoader.GetResourcesAddress($"{fileAddress}/{name}/ActionList"));
        }

        public static bool ProcessActionsForTree(string name, string fileAddress)
        {
            var actions = LoadActionList(name, fileAddress);

            foreach(var node in actions.nodes)
            {
                if (node.Value.endpointBehaviour.animationGroup != null)
                {
                    node.Value.endpointBehaviour.dynamicAnimationGroup = UpdateAnimationGroup(
                        node.Value.endpointBehaviour.animationGroup
                    );
                }
            }

            EditorUtility.SetDirty(actions);
            AssetDatabase.SaveAssets();

            return true;
        }
    }
}
#endif
