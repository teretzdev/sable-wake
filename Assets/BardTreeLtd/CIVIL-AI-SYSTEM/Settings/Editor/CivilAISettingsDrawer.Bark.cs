#if UNITY_EDITOR
using BardTreeLtd.Shared.Module;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        // Found by serialised path: this assembly must compile without the dialogue assembly.
        const string DialogueSettingsMenuItem = "BardTreeLtd/Dialogue/Module Settings";
        const string DialogueOverheadPath = "uiSettings.overheadText";

        SerializedObject dialogueSettings;

        void DrawBarkSection()
        {
            EditorGUILayout.LabelField("Barks", EditorStyles.boldLabel);

            if (barkProperty == null)
            {
                EditorGUILayout.HelpBox("Bark settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox(
                "Barks are one-shot lines agents say on their own: text above the head, audio, or both. "
                + "Author them in BardTreeLtd > Civil AI > Bark Editor. Barks always yield to a conversation.",
                MessageType.None);

            var enabled = barkProperty.FindPropertyRelative("enabled");
            EditorGUILayout.PropertyField(enabled, new GUIContent("Enabled", "Turn tick-driven barking on or off."));

            using (new EditorGUI.DisabledScope(!enabled.boolValue))
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField("Scheduling", EditorStyles.miniLabel);
                Field("tickRate", "Tick Rate", "Seconds between bark evaluations of the nearest band.");
                Field("tickJitter", "Tick Jitter", "Fraction of the tick rate to randomise by, so a crowd does not bark in lockstep.");
                Field("barkUpToBand", "Bark Up To Band", "Agents in this distance band and beyond never bark. 1 = only the nearest band.");
                Field("probabilityScale", "Probability Scale", "Multiplied into every collection's probability.");
                Field("agentCooldownSeconds", "Agent Cooldown", "Minimum seconds between any two barks from the same agent.");
                Field("postConversationHushSeconds", "Post-Conversation Hush", "Seconds an agent stays quiet after a conversation it took part in ends.");
            }

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Audio", EditorStyles.miniLabel);
            Field("maxConcurrentAudio", "Max Concurrent Audio", "At most this many bark clips play at once; barks beyond the budget still show text.");
            Field("audibleDistance", "Audible Distance", "Distance at which a bark becomes inaudible.");
            Field("audioMixerGroup", "Mixer Group", "Optional mixer group bark audio is routed to.");
            Field("pitchVariation", "Pitch Variation", "Each agent plays its barks at a stable pitch within 1 +/- this. 0 gives every agent the same voice.");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Text", EditorStyles.miniLabel);
            var showText = barkProperty.FindPropertyRelative("showText");
            EditorGUILayout.PropertyField(showText, new GUIContent("Show Text", "Show bark text above the agent's head."));

            using (new EditorGUI.DisabledScope(!showText.boolValue))
            {
                if (!DrawDialogueOverheadText())
                    DrawOwnTextStyle();

                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField("Pacing", EditorStyles.miniLabel);
                Field("charactersPerSecond", "Characters Per Second", "Reading speed used to size how long text stays up.");
                Field("minimumHoldSeconds", "Minimum Hold", "Text never stays up for less than this.");
                Field("maximumHoldSeconds", "Maximum Hold", "Text never stays up for longer than this.");
            }
        }

        void DrawOwnTextStyle()
        {
            Field("textHeadOffset", "Head Offset", "Where the text sits relative to the agent's origin.");
            Field("textMaxWidth", "Max Width", "Wrap width, in world units.");
            Field("textFontSize", "Font Size");
            Field("textColor", "Text Colour");
            Field("showBackground", "Show Background");
            Field("backgroundColor", "Background Colour");
            Field("backgroundPadding", "Background Padding");
            Field("fadeDuration", "Fade Duration");
        }

        bool DrawDialogueOverheadText()
        {
            var overhead = FindDialogueOverheadProperty();

            EditorGUILayout.Space(4);

            if (overhead == null)
            {
                if (dialogueSettings == null)
                    return false;

                EditorGUILayout.HelpBox(
                    "Bark text is shown in the dialogue system's overhead bubble, but its settings could not be "
                    + "read from here. Open the dialogue module settings to change how it looks.",
                    MessageType.Warning);
                DrawDialogueSettingsButton();
                return true;
            }

            EditorGUILayout.HelpBox(
                "Bark text shares the dialogue system's overhead bubble, so both read the settings below. "
                + "Editing them here changes the dialogue module settings asset.",
                MessageType.Info);

            dialogueSettings.Update();

            DialogueField(overhead, "worldTextPrefab", "Bubble Prefab", "Optional prefab used for the bubble instead of the built-in one.");
            DialogueField(overhead, "headOffset", "Head Offset", "Where the bubble sits relative to the speaker's origin.");
            DialogueField(overhead, "maxWidth", "Max Width", "Wrap width, in world units.");
            DialogueField(overhead, "fontAsset", "Font Asset");
            DialogueField(overhead, "fontSize", "Font Size");
            DialogueField(overhead, "textColor", "Text Colour");
            DialogueField(overhead, "showBackground", "Show Background");
            DialogueField(overhead, "backgroundColor", "Background Colour");
            DialogueField(overhead, "backgroundPadding", "Background Padding");
            DialogueField(overhead, "billboardToCamera", "Billboard To Camera");
            DialogueField(overhead, "fadeInOut", "Fade In/Out");
            DialogueField(overhead, "fadeDuration", "Fade Duration");

            dialogueSettings.ApplyModifiedProperties();

            DrawDialogueSettingsButton();
            return true;
        }

        void DrawDialogueSettingsButton()
        {
            if (GUILayout.Button("Open Dialogue Module Settings"))
                EditorApplication.ExecuteMenuItem(DialogueSettingsMenuItem);
        }

        static void DialogueField(SerializedProperty parent, string relativeName, string label, string tooltip = null)
        {
            var property = parent.FindPropertyRelative(relativeName);
            if (property == null)
                return;

            EditorGUILayout.PropertyField(property, new GUIContent(label, tooltip));
        }

        SerializedProperty FindDialogueOverheadProperty()
        {
            if (dialogueSettings == null || dialogueSettings.targetObject == null)
            {
                dialogueSettings = null;

                if (ModuleSettingsLoader.GetModuleSettings(ModuleIdentifier.Dialogue) is not UnityEngine.Object settingsAsset)
                    return null;

                dialogueSettings = new SerializedObject(settingsAsset);
            }

            return dialogueSettings.FindProperty(DialogueOverheadPath);
        }

        void Field(string relativeName, string label, string tooltip = null)
        {
            var property = barkProperty.FindPropertyRelative(relativeName);
            if (property == null)
                return;

            EditorGUILayout.PropertyField(property, new GUIContent(label, tooltip));
        }
    }
}
#endif
