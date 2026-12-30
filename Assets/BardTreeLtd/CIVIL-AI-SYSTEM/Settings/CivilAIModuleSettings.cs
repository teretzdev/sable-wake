using System;
using System.Reflection;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Animation;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Timing;
using BardTreeLtd.CivilAiSystem.Common.Inventory;
using BardTreeLtd.CivilAiSystem.Common.Actions;
using BardTreeLtd.CivilAiSystem.Common.POISystem;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.Interrupt;
using BardTreeLtd.CivilAiSystem.Module;
using BardTreeLtd.CivilAiSystem.Bark;

public class CivilAIModuleSettings : ScriptableObject, IModuleSettings
{
    public string ModuleId { get; } = ModuleIdentifier.CivilAI;
    public int SettingsVersion { get; } = 1;
    public IModuleLoaderSettings LoaderSettings { get; private set; }

    public string workBehaviourRepository = string.Empty;
    public string needBehaviourRepository = string.Empty;
    public string reactiveBehaviourRepository = string.Empty;
    public string actionTypeCollectionRepository = string.Empty;
    // Taken from the clock's own defaults rather than repeated, so an asset authored in the
    // Inspector opens the world at the same time as one built by CreateDefault. These used to
    // disagree: the field said midnight, CreateDefault said 08:00.
    public float startTime = TimeService.DefaultStartTime;
    public int startDay = TimeService.DefaultStartDay;
    public CharacterPoolService characterPoolService;
    public CharacterNamePool characterNamePool;
    public GameObject defaultCharacter;
    public CharacterPoolData defaultCharacterPoolData;
    public ItemNameCollection itemNameCollection;
    public ItemTypeCollection itemTypeCollection;
    public ItemSizeCollection itemSizeCollection;
    public POITypeGroupRepository poiTypeGroupRepository;
    public NAV_MODE navMode;
    public float speed;
    public float speedOffset;
    public float acceleration;
    public float angularSpeed;
    public float stoppingDistance;
    // Defaults on rather than matching the backend default: the arrival check measures the real
    // distance to the goal, so an agent that stops at the end of its path instead of at the goal
    // stalls the action outright. Absent from older assets, which deserialise to this default.
    public bool continueToExactDestination = true;
    public bool needSystemEnabled = true;
    public int maxBatchSize = 1;
    public float groupingTickRate = 1f;
    public float tickRate = 1f;
    public float cullingTickRate = 1f;
    public float needSystemTickRate = 1f;
    public float[] npcGroupingDistance = Array.Empty<float>();
    public int[] npcBandUpdateInterval = Array.Empty<int>();
    public float groupingMoveThreshold = 2f;
    public int npcCullFromBand = 2;
    public BarkModuleSettings bark = new BarkModuleSettings();
    public AnimationModuleSettings animation = new AnimationModuleSettings();
    public InterruptSettings interruptSettings = new InterruptSettings();

    public void Validate()
    {
        if (string.IsNullOrEmpty(workBehaviourRepository))
        {
            Debug.LogError("workBehaviourRepository is required");
        }
        if (string.IsNullOrEmpty(needBehaviourRepository))
        {
            Debug.LogError("needBehaviourRepository is required");
        }
    }

    public T GetProperty<T>(string propertyName)
    {
        try
        {
            var property = GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (property != null)
            {
                return (T)property.GetValue(this, null);
            }

            var field = GetType().GetField(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null)
            {
                return (T)field.GetValue(this);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error getting property {propertyName}: {ex.Message}");
        }
        return default(T);
    }

    public void SetProperty(string propertyName, object value)
    {
        try
        {
            var property = GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (property != null)
            {
                property.SetValue(this, value, null);
                return;
            }

            var field = GetType().GetField(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(this, value);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error setting property {propertyName}: {ex.Message}");
        }
    }

    public static CivilAIModuleSettings CreateDefault()
    {
        var settings = ScriptableObject.CreateInstance<CivilAIModuleSettings>();
        settings.workBehaviourRepository = "Trailer";
        settings.needBehaviourRepository = "Basic";
        settings.actionTypeCollectionRepository = CivilAIPaths.DefaultActionTypeCollectionRepository;
        // startTime/startDay intentionally not set here -- the field initialisers already
        // carry the clock's defaults, and assigning them again is how the two drifted apart.
        return settings;
    }

    public ItemNameCollection GetItemNameCollection() => itemNameCollection;

    public ItemTypeCollection GetItemTypeCollection() => itemTypeCollection;

    public ItemSizeCollection GetItemSizeCollection() => itemSizeCollection;

    public string GetWorkBehaviourRepository() => workBehaviourRepository;

    public string GetNeedBehaviourRepository() => needBehaviourRepository;

    public string GetReactiveBehaviourRepository() => reactiveBehaviourRepository;

    public CharacterPoolService GetCharacterPoolService() => characterPoolService;

    public CharacterNamePool GetCharacterNamePool() => characterNamePool;

    public GameObject GetDefaultCharacter() => defaultCharacter;

    public CharacterPoolData GetDefaultCharacterPoolData() => defaultCharacterPoolData != null ? defaultCharacterPoolData : ScriptableObject.CreateInstance<CharacterPoolData>();

    public string GetActionTypeCollectionRepository()
    {
        var repository = GetProperty<string>("actionTypeCollectionRepository");

        if (string.IsNullOrWhiteSpace(repository))
            return string.Empty;

        if (string.Equals(repository, CivilAIPaths.LegacyActionTypeCollectionRepository, StringComparison.Ordinal))
            return CivilAIPaths.GetResourcesPath(CivilAIPaths.DefaultActionTypeCollectionRepository);

        return repository.StartsWith(CivilAIPaths.ResourcesRoot + "/", StringComparison.Ordinal)
            ? repository
            : CivilAIPaths.GetResourcesPath(repository);
    }

    public POITypeGroupRepository GetPOITypeGroupRepository() => GetProperty<POITypeGroupRepository>("poiTypeGroupRepository");

    public InterruptSettings GetInterruptSettings() => interruptSettings ??= new InterruptSettings();
}

[System.Obsolete("Legacy settings type retained for migration compatibility. Use CivilAIModuleSettings instead.")]
public class Settings : ScriptableObject
{
    public NAV_MODE navMode;
    public float speed;
    public float speedOffset;
    public float acceleration;
    public float angularSpeed;
    public float stoppingDistance;
    public bool needSystemEnabled = true;
    public int maxBatchSize = 1;
    public float groupingTickRate = 1f;
    public float tickRate = 1f;
    public float cullingTickRate = 1f;
    public float needSystemTickRate = 1f;
    public string version = "0.0.0";
    public float[] npcGroupingDistance = Array.Empty<float>();
    public int[] npcBandUpdateInterval = Array.Empty<int>();
    public float groupingMoveThreshold = 2f;
    public int npcCullFromBand = 2;
}
