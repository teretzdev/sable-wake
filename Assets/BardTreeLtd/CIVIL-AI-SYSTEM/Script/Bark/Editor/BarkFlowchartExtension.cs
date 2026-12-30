#if UNITY_EDITOR
using System.Collections.Generic;
using BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor;
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

using BarkMenu = BardTreeLtd.CivilAiSystem.Menu.Bark.BarkMenu;

namespace BardTreeLtd.CivilAiSystem.Bark.Editor
{
    public class BarkFlowchartExtension : IFlowchartNodeExtension
    {
        const string JobNodeType = "Job";

        static readonly HashSet<string> BlockableNodeTypes = new HashSet<string>
        {
            "Job", "Duty", "Task", "Method", "Action", "Need",
        };

        readonly Dictionary<string, BarkNodeSettings> nodeSettings = new Dictionary<string, BarkNodeSettings>();

        string repositoryName;

        public VisualElement CreateNodeSection(string nodeId, string nodeType)
        {
            if (!BlockableNodeTypes.Contains(nodeType))
                return null;

            var foldout = Element.CreateFoldout("Barks", collapsed: true);
            foldout.Add(CreateBlockToggle(nodeId, nodeType));

            if (nodeType == JobNodeType)
            {
                var collections = new VisualElement();
                collections.style.marginTop = 4;
                foldout.Add(collections);
                RebuildCollections(collections, nodeId);
            }

            return foldout;
        }

        public void OnExport(string fileAddress, IFlowchartEditorGraph flowchart)
        {
            repositoryName = RepositoryNameFrom(fileAddress);
            WriteMapping(fileAddress + BarkNodeMapping.AssetFileName);
        }

        public void OnImport(string fileAddress, IFlowchartEditorGraph flowchart)
        {
            repositoryName = RepositoryNameFrom(fileAddress);
            nodeSettings.Clear();

            var mapping = Resources.Load<BarkNodeMapping>(fileAddress + BarkNodeMapping.ResourceName);
            if (mapping == null)
                return;

            foreach (var entry in mapping.Entries)
            {
                if (entry?.settings != null && !string.IsNullOrEmpty(entry.nodeId))
                    nodeSettings[entry.nodeId] = entry.settings;
            }
        }

        public void OnClear()
        {
            nodeSettings.Clear();
            repositoryName = null;
        }

        VisualElement CreateBlockToggle(string nodeId, string nodeType)
        {
            if (!nodeSettings.TryGetValue(nodeId, out var settings))
            {
                settings = new BarkNodeSettings();
                nodeSettings[nodeId] = settings;
            }

            return Element.CreateToggle(settings.blockBarks, "Block Barks", callback =>
            {
                settings.blockBarks = callback.newValue;
            }, $"No bark starts while an agent is in this {nodeType.ToLowerInvariant()}, or anything beneath it.");
        }

        // Overwritten in place: the tree exports to a temp folder on every edit, and recreating the asset churns its GUID.
        void WriteMapping(string assetPath)
        {
            var existing = AssetDatabase.LoadAssetAtPath<BarkNodeMapping>(assetPath);
            var hasEntries = false;

            foreach (var kvp in nodeSettings)
            {
                if (kvp.Value != null && kvp.Value.HasAnyOverride())
                {
                    hasEntries = true;
                    break;
                }
            }

            if (!hasEntries)
            {
                if (existing != null)
                    AssetDatabase.DeleteAsset(assetPath);
                return;
            }

            var mapping = existing != null ? existing : ScriptableObject.CreateInstance<BarkNodeMapping>();
            mapping.Clear();

            foreach (var kvp in nodeSettings)
            {
                if (kvp.Value != null && kvp.Value.HasAnyOverride())
                    mapping.SetSettings(kvp.Key, new BarkNodeSettings { blockBarks = kvp.Value.blockBarks });
            }

            if (existing == null)
                AssetDatabase.CreateAsset(mapping, assetPath);
            else
                EditorUtility.SetDirty(mapping);
        }

        void RebuildCollections(VisualElement content, string nodeId)
        {
            content.Clear();

            var linked = BarkEditorAssets.FindCollectionsForJob(nodeId);

            if (linked.Count == 0)
            {
                content.Add(TextElements.CreateTextElement("No bark collections for this job."));
            }
            else
            {
                foreach (var collection in linked)
                    content.Add(CreateLinkedRow(collection));
            }

            content.Add(Element.CreateButton("Add Bark Collection", () =>
            {
                var created = BarkEditorAssets.CreateCollectionForJob(nodeId, ResolveJobName(nodeId));
                RebuildCollections(content, nodeId);
                BarkMenu.OpenAt(created);
            }, "Creates a bark collection that only this job's agents use, and opens the Bark Editor on it."));
        }

        static VisualElement CreateLinkedRow(BarkCollection collection)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginBottom = 2;

            var label = TextElements.CreateTextElement(collection.collectionName);
            label.style.flexGrow = 1;

            row.Add(label);
            row.Add(Element.CreateButton("Edit", () => BarkMenu.OpenAt(collection)));

            return row;
        }

        string ResolveJobName(string nodeId)
        {
            var resolution = JobRoleResolver.ResolveInWorkRepository(nodeId, -1, repositoryName);
            return resolution.IsResolved ? resolution.Name : null;
        }

        static string RepositoryNameFrom(string fileAddress)
        {
            if (string.IsNullOrWhiteSpace(fileAddress))
                return null;

            var parts = fileAddress.Replace('\\', '/').Split('/');

            for (var i = parts.Length - 1; i >= 0; i--)
            {
                if (!string.IsNullOrWhiteSpace(parts[i]))
                    return parts[i];
            }

            return null;
        }
    }
}
#endif
