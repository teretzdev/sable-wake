#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.EditorSystem;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        void DrawCharacterPoolSection()
        {
            EditorGUILayout.LabelField("Character Pool", EditorStyles.boldLabel);

            if (characterPoolServiceProperty == null)
            {
                EditorGUILayout.HelpBox("Character pool settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.PropertyField(characterPoolServiceProperty,
                new GUIContent("Service", "The character pool service managing NPC spawning."));
            EditorGUILayout.PropertyField(defaultCharacterProperty,
                new GUIContent("Default Character", "Fallback character prefab used when no pool data specifies one."));
            EditorGUILayout.PropertyField(defaultCharacterPoolDataProperty,
                new GUIContent("Default Pool Data", "Fallback pool data used when no specific pool is assigned."));

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Naming", EditorStyles.miniLabel);

            if (characterNamePoolProperty != null)
            {
                EditorGUILayout.PropertyField(characterNamePoolProperty,
                    new GUIContent("Name Pool", "Pool of first and last names assigned to spawned agents."));

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Create Name Pool"))
                        CreateCharacterNamePool();

                    using (new EditorGUI.DisabledScope(characterNamePoolProperty.objectReferenceValue == null))
                    {
                        if (GUILayout.Button("Select Name Pool"))
                            Selection.activeObject = characterNamePoolProperty.objectReferenceValue;
                    }
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Create Pool"))
                    CreateCharacterPool();

                using (new EditorGUI.DisabledScope(characterPoolServiceProperty.objectReferenceValue == null))
                {
                    if (GUILayout.Button("Select Service"))
                        Selection.activeObject = characterPoolServiceProperty.objectReferenceValue;

                    if (GUILayout.Button("Ping Service"))
                        EditorGUIUtility.PingObject(characterPoolServiceProperty.objectReferenceValue);
                }
            }
        }

        #region Character Pool

        void CreateCharacterPool()
        {
            var newCharacterPool = ScriptableObject.CreateInstance<CharacterPoolData>();
            var assetPath = SettingsLoader.GetAssetPath(
                SettingsLoader.GetSpawnFolderName(),
                $"{System.Guid.NewGuid()}.asset");

            AssetDatabase.CreateAsset(newCharacterPool, assetPath);
            AssetDatabase.SaveAssets();

            var service = characterPoolServiceProperty.objectReferenceValue as CharacterPoolService;
            if (service != null)
            {
                service.Add(newCharacterPool);
                EditorUtility.SetDirty(service);
            }

            Selection.activeObject = newCharacterPool;
            EditorGUIUtility.PingObject(newCharacterPool);
        }

        void CreateCharacterNamePool()
        {
            var namePool = ScriptableObject.CreateInstance<CharacterNamePool>();
            var assetPath = SettingsLoader.GetAssetPath(
                SettingsLoader.GetSpawnFolderName(),
                "CharacterNamePool.asset");

            AssetDatabase.CreateAsset(namePool, assetPath);
            AssetDatabase.SaveAssets();

            characterNamePoolProperty.objectReferenceValue = namePool;
            serializedObject.ApplyModifiedProperties();

            Selection.activeObject = namePool;
            EditorGUIUtility.PingObject(namePool);
        }

        #endregion
    }
}
#endif
