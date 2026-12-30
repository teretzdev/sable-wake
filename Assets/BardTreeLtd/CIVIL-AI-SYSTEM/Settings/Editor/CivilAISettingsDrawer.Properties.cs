#if UNITY_EDITOR
using UnityEditor;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        SerializedObject serializedObject;

        SerializedProperty startTimeProperty;
        SerializedProperty startDayProperty;
        SerializedProperty needSystemEnabledProperty;

        SerializedProperty workBehaviourRepositoryProperty;
        SerializedProperty needBehaviourRepositoryProperty;
        SerializedProperty reactiveBehaviourRepositoryProperty;
        SerializedProperty actionTypeCollectionRepositoryProperty;

        SerializedProperty navModeProperty;
        SerializedProperty speedProperty;
        SerializedProperty speedOffsetProperty;
        SerializedProperty accelerationProperty;
        SerializedProperty angularSpeedProperty;
        SerializedProperty stoppingDistanceProperty;
        SerializedProperty continueToExactDestinationProperty;

        SerializedProperty characterPoolServiceProperty;
        SerializedProperty characterNamePoolProperty;
        SerializedProperty defaultCharacterProperty;
        SerializedProperty defaultCharacterPoolDataProperty;

        SerializedProperty itemNameCollectionProperty;
        SerializedProperty itemTypeCollectionProperty;
        SerializedProperty itemSizeCollectionProperty;

        SerializedProperty poiTypeGroupRepositoryProperty;

        SerializedProperty maxBatchSizeProperty;
        SerializedProperty groupingTickRateProperty;
        SerializedProperty tickRateProperty;
        SerializedProperty cullingTickRateProperty;
        SerializedProperty needSystemTickRateProperty;
        SerializedProperty groupingMoveThresholdProperty;

        SerializedProperty npcGroupingDistanceProperty;
        SerializedProperty npcBandUpdateIntervalProperty;
        SerializedProperty npcCullFromBandProperty;

        SerializedProperty barkProperty;
        SerializedProperty animationProperty;
        SerializedProperty interruptSettingsProperty;

        public void Bind(SerializedObject so)
        {
            serializedObject = so;

            startTimeProperty = so.FindProperty("startTime");
            startDayProperty = so.FindProperty("startDay");
            needSystemEnabledProperty = so.FindProperty("needSystemEnabled");

            workBehaviourRepositoryProperty = so.FindProperty("workBehaviourRepository");
            needBehaviourRepositoryProperty = so.FindProperty("needBehaviourRepository");
            reactiveBehaviourRepositoryProperty = so.FindProperty("reactiveBehaviourRepository");
            actionTypeCollectionRepositoryProperty = so.FindProperty("actionTypeCollectionRepository");

            navModeProperty = so.FindProperty("navMode");
            speedProperty = so.FindProperty("speed");
            speedOffsetProperty = so.FindProperty("speedOffset");
            accelerationProperty = so.FindProperty("acceleration");
            angularSpeedProperty = so.FindProperty("angularSpeed");
            stoppingDistanceProperty = so.FindProperty("stoppingDistance");
            continueToExactDestinationProperty = so.FindProperty("continueToExactDestination");

            characterPoolServiceProperty = so.FindProperty("characterPoolService");
            characterNamePoolProperty = so.FindProperty("characterNamePool");
            defaultCharacterProperty = so.FindProperty("defaultCharacter");
            defaultCharacterPoolDataProperty = so.FindProperty("defaultCharacterPoolData");

            itemNameCollectionProperty = so.FindProperty("itemNameCollection");
            itemTypeCollectionProperty = so.FindProperty("itemTypeCollection");
            itemSizeCollectionProperty = so.FindProperty("itemSizeCollection");

            poiTypeGroupRepositoryProperty = so.FindProperty("poiTypeGroupRepository");

            maxBatchSizeProperty = so.FindProperty("maxBatchSize");
            groupingTickRateProperty = so.FindProperty("groupingTickRate");
            tickRateProperty = so.FindProperty("tickRate");
            cullingTickRateProperty = so.FindProperty("cullingTickRate");
            needSystemTickRateProperty = so.FindProperty("needSystemTickRate");
            groupingMoveThresholdProperty = so.FindProperty("groupingMoveThreshold");

            npcGroupingDistanceProperty = so.FindProperty("npcGroupingDistance");
            npcBandUpdateIntervalProperty = so.FindProperty("npcBandUpdateInterval");
            npcCullFromBandProperty = so.FindProperty("npcCullFromBand");

            barkProperty = so.FindProperty("bark");
            animationProperty = so.FindProperty("animation");
            interruptSettingsProperty = so.FindProperty("interruptSettings");

            RefreshBehaviourTreeOptions();
        }
    }
}
#endif
