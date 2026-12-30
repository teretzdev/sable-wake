#if UNITY_EDITOR
// An EditorWindow living inside the all-platforms BardTreeLtd.CivilAI assembly.
// Unity's "Editor folder" convention does not apply inside an asmdef's scope, so
// without this guard the type is compiled into player builds.
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Common.POISystem.Editor;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BardTreeLtd.CivilAiSystem.Common.Inventory.Menu
{
    public class ItemMenu : EditorWindow
    {
        ItemList itemList;
        List<Item> items;
        SerializedObject propertySerializedObject;
        ITEM_SOURCE source;
        bool isInitialized;

        [MenuItem("BardTreeLtd/Civil AI/Item Menu", false, 2)]
        public static void Open()
        {
            GetWindow<ItemMenu>("Item Menu");
        }

        public void CreateGUI()
        {
            if (isInitialized)
                return;

            IModuleSettings moduleSettings = SettingsLoader.GetModuleSettings(ModuleIdentifier.CivilAI);

            items = new List<Item>();
            itemList = new ItemList(moduleSettings);
            source = ITEM_SOURCE.PROJECT;
            ApplyDefault();
            isInitialized = true;
            RefreshItems();
        }


        void OnDisable()
        {
            
        }

        private void ApplyDefault()
        {
            rootVisualElement.Clear();
            rootVisualElement.Add(new ToolbarWidget(this).GetToolbar());
            rootVisualElement.Add(itemList.Create(items, source));
        }

        public void RefreshItems()
        {
            switch (source)
            {
                case ITEM_SOURCE.PROJECT:
                    items = LoadProject();
                    break;
                case ITEM_SOURCE.ACTIVE_SCENE:
                    items = FindItemsWithinScene();
                    break;
            }

            itemList.Refresh(items, source);
        }

        public void SetSource(ITEM_SOURCE source)
        {
            this.source = source;
            RefreshItems();
        }

        public ITEM_SOURCE GetSource()
        {
            return source; 
        }

        private List<Item> LoadProject()
        {
            string[] itemGuids = AssetDatabase.FindAssets("t:gameObject");
            List<Item> loadedItems = new List<Item>();

            foreach (string guid in itemGuids)
            {
                var address = AssetDatabase.GUIDToAssetPath(guid);
                var candidate = AssetDatabase.LoadAssetAtPath<GameObject>(address);

                if (candidate == null)
                    continue;

                propertySerializedObject ??= new SerializedObject(candidate);

                var item = candidate.GetComponentInChildren<Item>();

                if (item != null)
                    loadedItems.Add(item);
            }

            return loadedItems;
        }

        private List<Item> FindItemsWithinScene()
        {
            return FindAllObjectsOfType<Item>().ToList();
        }

       private IEnumerable<GameObject> GetAllRootGameObjectsInAllScenes()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                GameObject[] rootSceneObjects = SceneManager.GetSceneAt(i).GetRootGameObjects();
                foreach (GameObject obj in rootSceneObjects)
                    yield return obj;
            }
        }

        private IEnumerable<T> FindAllObjectsOfType<T>()
            where T : MonoBehaviour
        {
            foreach (GameObject obj in GetAllRootGameObjectsInAllScenes())
            {
                foreach (T child in obj.GetComponentsInChildren<T>(true))
                    yield return child;
            }
        }
    }

    public enum ITEM_SOURCE
    {
        PROJECT,
        ACTIVE_SCENE
    }
}
#endif
