#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.EditorSystem;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        void DrawNavAgentSection()
        {
            EditorGUILayout.LabelField("Navigation", EditorStyles.boldLabel);

            if (navModeProperty == null)
            {
                EditorGUILayout.HelpBox("Navigation settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox(
                "Select NavMeshAgent version to use. To add your own, check out the wiki section 'Customizing The System'. Errors will be shown in the console.",
                MessageType.Info);

            var currentNavMode = (NAV_MODE)navModeProperty.enumValueIndex;
            var candidateNavMode = (NAV_MODE)EditorGUILayout.EnumPopup(
                new GUIContent("Nav Mode", "The navigation system used by agents."),
                currentNavMode);

            if (candidateNavMode != currentNavMode)
            {
                ChangeNavMode(currentNavMode, candidateNavMode);
            }

            EditorGUILayout.PropertyField(speedProperty,
                new GUIContent("Speed", "Agent movement speed."));
            EditorGUILayout.PropertyField(speedOffsetProperty,
                new GUIContent("Speed Offset", "Random offset applied to agent speed for variation."));
            EditorGUILayout.PropertyField(accelerationProperty,
                new GUIContent("Acceleration", "Agent acceleration rate."));
            EditorGUILayout.PropertyField(angularSpeedProperty,
                new GUIContent("Angular Speed", "Agent rotation speed in degrees per second."));
            EditorGUILayout.PropertyField(stoppingDistanceProperty,
                new GUIContent("Stopping Distance", "Distance from the target at which the agent stops."));

            // Read back rather than reusing candidateNavMode: ChangeNavMode refuses a mode whose
            // package is missing, and the property is what actually stuck.
            DrawContinueToExactDestination((NAV_MODE)navModeProperty.enumValueIndex);
        }

        void DrawContinueToExactDestination(NAV_MODE navMode)
        {
            if (continueToExactDestinationProperty == null)
                return;

            EditorGUILayout.PropertyField(continueToExactDestinationProperty,
                new GUIContent("Continue To Exact Destination",
                    "Keep moving to the exact goal position after reaching the end of the path, "
                    + "rather than stopping at the last point on the pathfinding graph. Honoured by "
                    + "backends that path to the graph rather than to the goal, such as A* Pathfinding "
                    + "Project; ignored by the others."));

            // Only A* stops short of the goal, so anywhere else the toggle is inert -- say so
            // rather than leaving someone to wonder why turning it off changed nothing.
            if (navMode != NAV_MODE.ASTAR)
            {
                EditorGUILayout.HelpBox(
                    $"Nav Mode {navMode} always moves to the goal it is given, so this setting has no effect on it.",
                    MessageType.None);
            }
        }

        #region Nav Mode

        void ChangeNavMode(NAV_MODE old, NAV_MODE candidate)
        {
            SymbolHandler symbolHandler = new SymbolHandler();
            bool cannotUpdate = false;

            if (old == NAV_MODE.ASTAR)
                symbolHandler.RemoveSymbol("CAS_ASTAR_EXISTS");

            if (old == NAV_MODE.AGENT_NAVIGATION)
                symbolHandler.RemoveSymbol("CAS_AGENTNAV_EXISTS");

            switch (candidate)
            {
                case NAV_MODE.ASTAR:
                    if (symbolHandler.CheckForDomain("AstarPathfindingProject"))
                        symbolHandler.AddSymbol("CAS_ASTAR_EXISTS");
                    else
                        cannotUpdate = true;
                    break;
                case NAV_MODE.AGENT_NAVIGATION:
                    if (symbolHandler.CheckForDomain("ProjectDawn.Navigation"))
                        symbolHandler.AddSymbol("CAS_AGENTNAV_EXISTS");
                    else
                        cannotUpdate = true;
                    break;
            }

            if (cannotUpdate)
            {
                Debug.LogWarning($"Nav Mode {candidate} not set to prevent error, have you imported the package?");
                return;
            }

            if (candidate != NAV_MODE.NONE)
            {
                navModeProperty.enumValueIndex = (int)candidate;
                serializedObject.ApplyModifiedProperties();
            }

            symbolHandler.UpdateSymbols();
        }

        #endregion
    }
}
#endif
