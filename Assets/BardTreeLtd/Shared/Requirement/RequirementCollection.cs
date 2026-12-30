using BardTreeLtd.Shared.Agent;
using System.IO;
using System.Linq;
using UnityEngine;
using BardTreeLtd.Shared.Module;
#if UNITY_EDITOR
using BardTreeLtd.Shared.Utils.Editor;
using UnityEditor;
#endif

namespace BardTreeLtd.Shared.Requirements
{
    [CreateAssetMenu(fileName = "TriggerCollection", menuName = "BardTreeLtd/Requirement/Trigger Collection", order = 1)]
    public class RequirementCollection : ScriptableObject
    {
        public RequirementEvaluationMode mode = RequirementEvaluationMode.All;
        public Requirement[] requirements;
        [SerializeField] string displayName;

        public string DisplayName
        {
            get => displayName;
            set => displayName = value;
        }

        public static RequirementCollection Create(bool save = false, string name = null)
        {
            var instance = ScriptableObject.CreateInstance<RequirementCollection>();

#if UNITY_EDITOR
            if (save == true)
                instance.Save(name);
#endif

            return instance;
        }

#if UNITY_EDITOR
        public bool Save(string name = null)
        {
            try
            {
                string fileAddress = SharedPaths.GetSharedResourceAssetPath(SharedPaths.RequirementsFolder, SharedPaths.CollectionFolder) + "/";
                string directoryAddress = SharedPaths.GetSharedResourceAssetPath(SharedPaths.RequirementsFolder, SharedPaths.CollectionFolder);

                string currentPath = AssetDatabase.GetAssetPath(this);

                if (currentPath == string.Empty)
                {
                    EnsureAssetFolder(directoryAddress);
                    AssetDatabase.CreateAsset(this, $"{fileAddress}{(name ?? System.Guid.NewGuid().ToString())}.asset");
                }
                else
                    AssetDatabase.SaveAssets();
                return true;
            }
            catch {
                Debug.LogWarning($"Failed to create RequirementCollection {name}.");
                return false;
            }
        }

        private static void EnsureAssetFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
                return;

            var normalizedPath = assetPath.Replace('\\', '/');
            var parts = normalizedPath.Split('/');

            if (parts.Length < 2)
                return;

            var current = parts[0];

            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";

                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);

                current = next;
            }
        }
#endif

        public bool IsMet(IAgentService agent)
        {
            if (requirements == null || requirements.Length == 0)
                return true;

            return mode == RequirementEvaluationMode.Any
                ? requirements.Any(trigger => trigger != null && trigger.IsMet(agent))
                : requirements.All(trigger => trigger == null || trigger.IsMet(agent));
        }

        public bool IsMet(DialogueParticipants participants)
        {
            if (requirements == null || requirements.Length == 0)
                return true;

            return mode == RequirementEvaluationMode.Any
                ? requirements.Any(trigger => trigger != null && trigger.IsMet(participants))
                : requirements.All(trigger => trigger == null || trigger.IsMet(participants));
        }

        public void Add(Requirement requirement)
        {
            if (requirements == null)
            {
                requirements = new Requirement[1];
                requirements[0] = requirement;
                return;
            }

            requirements = requirements.Append(requirement).ToArray();
        }
    }
}
