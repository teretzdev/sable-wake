using BardTreeLtd.Shared.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace BardTreeLtd.SaveSystem
{
    public sealed class SaveCoordinator : MonoBehaviour
    {
        [SerializeField] string defaultSlotId = "autosave";
        [SerializeField] int saveFormatVersion = 1;
        [SerializeField] bool prettyPrint = true;

        ISaveSerializer serializer;
        ISaveFileStore fileStore;
        IServiceRegistry services;
        ISaveReferenceResolver referenceResolver;

        public void Configure(
            ISaveSerializer serializer = null,
            ISaveFileStore fileStore = null,
            IServiceRegistry services = null,
            ISaveReferenceResolver referenceResolver = null)
        {
            this.serializer = serializer;
            this.fileStore = fileStore;
            this.services = services;
            this.referenceResolver = referenceResolver;
        }

        public IReadOnlyList<ISaveParticipant> DiscoverParticipants()
        {
            return FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .OfType<ISaveParticipant>()
                .OrderBy(entry => entry.SaveKey, StringComparer.Ordinal)
                .ToArray();
        }

        public SaveGameData Capture(string slotId = null)
        {
            var resolvedSlotId = NormalizeSlotId(slotId);
            var existingCreatedAt = TryGetExistingCreatedAtUtc(resolvedSlotId);
            var context = new SaveContext(ResolveSerializer(), ResolveReferenceResolver(), ResolveServices());
            var sections = new List<SaveSectionData>();
            var seenKeys = new HashSet<string>(StringComparer.Ordinal);

            foreach (var participant in DiscoverParticipants())
            {
                var saveKey = participant?.SaveKey;
                if (string.IsNullOrWhiteSpace(saveKey))
                {
                    Debug.LogWarning($"Skipping save participant '{participant?.GetType().Name}' because it does not provide a SaveKey.", this);
                    continue;
                }

                if (!seenKeys.Add(saveKey))
                {
                    Debug.LogWarning($"Skipping duplicate save key '{saveKey}'. Save keys must be unique.", this);
                    continue;
                }

                try
                {
                    var state = participant.CaptureState(context);
                    if (state == null)
                        continue;

                    sections.Add(new SaveSectionData
                    {
                        key = saveKey,
                        version = participant.Version,
                        payloadJson = context.Serializer.Serialize(state, participant.StateType),
                    });
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to capture save section '{saveKey}': {ex.Message}", this);
                }
            }

            return new SaveGameData
            {
                metadata = new SaveMetadata
                {
                    slotId = resolvedSlotId,
                    sceneId = ResolveSceneId(),
                    createdAtUtc = string.IsNullOrWhiteSpace(existingCreatedAt) ? DateTime.UtcNow.ToString("O") : existingCreatedAt,
                    updatedAtUtc = DateTime.UtcNow.ToString("O"),
                    saveFormatVersion = saveFormatVersion,
                },
                sections = sections.OrderBy(entry => entry.key, StringComparer.Ordinal).ToList(),
            };
        }

        public void Restore(SaveGameData saveGameData)
        {
            if (saveGameData == null)
                return;

            var context = new SaveContext(ResolveSerializer(), ResolveReferenceResolver(), ResolveServices());
            var sectionsByKey = (saveGameData.sections ?? new List<SaveSectionData>())
                .Where(entry => entry != null && !string.IsNullOrWhiteSpace(entry.key))
                .GroupBy(entry => entry.key, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
            RepairLegacyPopulationRegionIds(sectionsByKey.Keys);
            var restoredKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var phase in Enum.GetValues(typeof(SaveRestorePhase)).Cast<SaveRestorePhase>().OrderBy(entry => (int)entry))
            {
                var attemptedKeys = new HashSet<string>(StringComparer.Ordinal);
                while (TryGetNextParticipant(phase, sectionsByKey, attemptedKeys, out var participant, out var section))
                {
                    attemptedKeys.Add(section.key);

                    try
                    {
                        if (section.version != participant.Version)
                        {
                            Debug.LogWarning(
                                $"Restoring save section '{section.key}' with version {section.version} into participant version {participant.Version}.",
                                this);
                        }

                        var state = context.Serializer.Deserialize(section.payloadJson, participant.StateType);
                        participant.RestoreState(state, context);
                        restoredKeys.Add(section.key);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"Failed to restore save section '{section.key}': {ex.Message}", this);
                    }
                }
            }

            LogMissingParticipants(sectionsByKey, restoredKeys);
        }

        public void SaveToSlot(string slotId = null)
        {
            var data = Capture(slotId);
            ResolveFileStore().Save(data.metadata.slotId, ResolveSerializer().Serialize(data, typeof(SaveGameData), prettyPrint));
        }

        public SaveGameData LoadFromSlot(string slotId = null)
        {
            var resolvedSlotId = NormalizeSlotId(slotId);
            var json = ResolveFileStore().Load(resolvedSlotId);
            return ResolveSerializer().Deserialize<SaveGameData>(json);
        }

        public bool TryLoadAndRestore(string slotId = null)
        {
            var saveGameData = LoadFromSlot(slotId);
            if (saveGameData == null)
                return false;

            Restore(saveGameData);
            return true;
        }

        string TryGetExistingCreatedAtUtc(string slotId)
        {
            var resolvedStore = ResolveFileStore();
            if (!resolvedStore.Exists(slotId))
                return null;

            var existingSave = ResolveSerializer().Deserialize<SaveGameData>(resolvedStore.Load(slotId));
            return existingSave?.metadata?.createdAtUtc;
        }

        ISaveSerializer ResolveSerializer()
        {
            return serializer ??= new JsonSaveSerializer();
        }

        ISaveFileStore ResolveFileStore()
        {
            if (fileStore != null)
                return fileStore;

            var settings = ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.Save) as SaveModuleSettings;
            fileStore = new DiskSaveFileStore(settings?.GetSaveDirectory());
            return fileStore;
        }

        IServiceRegistry ResolveServices()
        {
            if (services != null)
                return services;

            var bootstrap = BardTreeModuleBootstrap.Instance;
            return bootstrap != null && bootstrap.IsInitialized ? bootstrap.ServiceRegistry : null;
        }

        ISaveReferenceResolver ResolveReferenceResolver()
        {
            return referenceResolver ?? PersistentObjectRegistry.Shared;
        }

        string NormalizeSlotId(string slotId)
        {
            return string.IsNullOrWhiteSpace(slotId) ? defaultSlotId : slotId.Trim();
        }

        ISaveParticipant[] DiscoverParticipantsForPhase(SaveRestorePhase phase)
        {
            return DiscoverParticipants()
                .Where(entry => entry.RestorePhase == phase)
                .Where(entry => entry != null && !string.IsNullOrWhiteSpace(entry.SaveKey))
                .GroupBy(entry => entry.SaveKey, StringComparer.Ordinal)
                .Select(group => group.First())
                .OrderBy(entry => entry.SaveKey, StringComparer.Ordinal)
                .ToArray();
        }

        bool TryGetNextParticipant(
            SaveRestorePhase phase,
            IReadOnlyDictionary<string, SaveSectionData> sectionsByKey,
            ISet<string> attemptedKeys,
            out ISaveParticipant participant,
            out SaveSectionData section)
        {
            foreach (var discoveredParticipant in DiscoverParticipantsForPhase(phase))
            {
                if (!sectionsByKey.TryGetValue(discoveredParticipant.SaveKey, out var discoveredSection))
                    continue;

                if (attemptedKeys.Contains(discoveredSection.key))
                    continue;

                participant = discoveredParticipant;
                section = discoveredSection;
                return true;
            }

            participant = null;
            section = null;
            return false;
        }

        static string ResolveSceneId()
        {
            var scene = SceneManager.GetActiveScene();
            return string.IsNullOrWhiteSpace(scene.path) ? scene.name : scene.path;
        }

        void RepairLegacyPopulationRegionIds(IEnumerable<string> savedKeys)
        {
#if UNITY_EDITOR
            if (Application.isPlaying || savedKeys == null)
                return;

            const string regionPrefix = "civil.population-region:";
            var savedRegionIds = savedKeys
                .Where(entry => !string.IsNullOrWhiteSpace(entry) && entry.StartsWith(regionPrefix, StringComparison.Ordinal))
                .Select(entry => entry.Substring(regionPrefix.Length))
                .Where(entry => !string.IsNullOrWhiteSpace(entry))
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            if (savedRegionIds.Length == 0)
                return;

            var regionCandidates = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(entry => entry != null && entry.GetType().FullName == "BardTreeLtd.CivilAiSystem.Common.Population.PopulationRegionService")
                .Select(entry => new
                {
                    component = entry,
                    persistentId = entry.GetComponent<PersistentId>(),
                })
                .Where(entry => entry.persistentId != null)
                .ToArray();
            if (regionCandidates.Length != 1 || savedRegionIds.Length != 1)
                return;

            var candidate = regionCandidates[0];
            var savedRegionId = savedRegionIds[0];
            if (string.Equals(candidate.persistentId.Id, savedRegionId, StringComparison.Ordinal))
                return;

            var previousId = candidate.persistentId.Id;
            if (!candidate.persistentId.TrySetPersistentId(savedRegionId))
                return;

            EditorUtility.SetDirty(candidate.persistentId);
            EditorUtility.SetDirty(candidate.component.gameObject);
            if (candidate.component.gameObject.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(candidate.component.gameObject.scene);

            Debug.LogWarning(
                $"Repaired legacy population region save id on '{candidate.component.name}' from '{previousId}' to '{savedRegionId}' before restore.",
                candidate.component);
#endif
        }

        void LogMissingParticipants(IReadOnlyDictionary<string, SaveSectionData> sectionsByKey, ISet<string> restoredKeys)
        {
            var missingKeys = sectionsByKey.Values
                .Where(entry => entry != null && !string.IsNullOrWhiteSpace(entry.key) && !restoredKeys.Contains(entry.key))
                .Select(entry => entry.key)
                .OrderBy(entry => entry, StringComparer.Ordinal)
                .ToArray();
            if (missingKeys.Length == 0)
                return;

            var groupedKeys = missingKeys
                .GroupBy(GetSaveKeyPrefix, StringComparer.Ordinal)
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key, StringComparer.Ordinal)
                .ToArray();

            var summary = string.Join(", ",
                groupedKeys.Select(group => $"{group.Key}({group.Count()})"));
            var missingRegionRoots = groupedKeys
                .FirstOrDefault(group => string.Equals(group.Key, "civil.population-region", StringComparison.Ordinal))
                ?.Take(5)
                .ToArray();

            if (missingRegionRoots != null && missingRegionRoots.Length > 0)
            {
                Debug.LogWarning(
                    $"Save restore could not find {missingKeys.Length} live save participants. Missing root population regions are likely blocking downstream restores. Summary: {summary}. Missing region keys: {string.Join(", ", missingRegionRoots)}",
                    this);

                for (var i = 0; i < missingRegionRoots.Length; i++)
                    Debug.LogWarning($"No live save participant was found for save section '{missingRegionRoots[i]}'.", this);

                return;
            }

            Debug.LogWarning(
                $"Save restore could not find {missingKeys.Length} live save participants. Summary: {summary}",
                this);

            for (var i = 0; i < missingKeys.Length; i++)
                Debug.LogWarning($"No live save participant was found for save section '{missingKeys[i]}'.", this);
        }

        static string GetSaveKeyPrefix(string saveKey)
        {
            if (string.IsNullOrWhiteSpace(saveKey))
                return string.Empty;

            var separatorIndex = saveKey.IndexOf(':');
            return separatorIndex <= 0 ? saveKey : saveKey.Substring(0, separatorIndex);
        }
    
        sealed class SaveContext : ISaveContext
        {
            public SaveContext(ISaveSerializer serializer, ISaveReferenceResolver referenceResolver, IServiceRegistry services)
            {
                Serializer = serializer;
                ReferenceResolver = referenceResolver;
                Services = services;
            }

            public ISaveSerializer Serializer { get; }
            public ISaveReferenceResolver ReferenceResolver { get; }
            public IServiceRegistry Services { get; }

            public T GetService<T>() where T : class
            {
                return Services?.TryGet<T>() ?? ModuleInitializer.GetService<T>();
            }

            public T Resolve<T>(string persistentId) where T : class
            {
                return ReferenceResolver?.Resolve<T>(persistentId);
            }
        }
    }
}
