#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.ItemSystem;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEditor.SceneManagement;
using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Save;

namespace BardTreeLtd.CivilAiSystem.Manager
{
    public class TemplatesAndActionsMernu : EditorWindow
    {
        Vector2 windowScrollPosition = Vector2.zero;

        [MenuItem("BardTreeLtd/Civil AI/Setup/Templates and Actions", false, 40)]
        static void Init()
        {
            // Get existing open window or if none, make a new one:
            TemplatesAndActionsMernu window = (TemplatesAndActionsMernu)EditorWindow.GetWindow(typeof(TemplatesAndActionsMernu), false, "Templates and Actions");
            window.Show();
        }


        // Start is called before the first frame update
        public void OnGUI()
        {
            windowScrollPosition = EditorGUILayout.BeginScrollView(windowScrollPosition, GUILayout.Width(position.width), GUILayout.Height(position.height));
            Perform();
            EditorGUILayout.EndScrollView();
        }

        #region Action Text

        string templateTooltip = "Select a scene object and all settings and components required to setup the type will be added to it";
        string generatePrePopTooltip = "Run the population code and setup within the editor, this can lower start up resource usage and allow for more consistency between runs";
        string removePrePopTooltip = "Removes all NPCs from the scene and reset buildings and areas to be repopulated";

        void AddInTemplateAI()
        {
            EditorGUILayout.LabelField("Agent Template", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Used for creating new characters prefabs. These must be added to the character pools.", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button(new GUIContent("Add in Agent Template", templateTooltip)))
            {
                AddInAgentTemplate();
            }
            EditorGUILayout.EndHorizontal();
            EditorGUI.indentLevel--;
        }

        void AddInTemplateItem()
        {
            EditorGUILayout.LabelField("Item Template", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Used for creating new Item", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button(new GUIContent("Add in Item Template", templateTooltip)))
            {
                AddInItemTemplate();
            }
            EditorGUILayout.EndHorizontal();
            EditorGUI.indentLevel--;
        }

        void PrepopWorld()
        {
            EditorGUILayout.LabelField("Prepopulate World", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Generated in Editor instead of on start", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button(new GUIContent("Generate", generatePrePopTooltip)))
            {
                PrePopulateWorld();
            }
            if (GUILayout.Button(new GUIContent("Remove", removePrePopTooltip)))
            {
                ResetWorld();
            }
            EditorGUILayout.EndHorizontal();
            EditorGUI.indentLevel--;
        }

        #endregion

        #region Perform

        string newRegionName;
        Vector2 RegionScrollPosition = Vector2.zero;

        void Perform()
        {
            EditorGUILayout.LabelField("Templates", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            AddInTemplateAI();
            AddInTemplateBuilding();
            AddInTemplateItem();
            //PrepopWorld();
            EditorGUI.indentLevel--;
            RegionSection();
        }

        void AddInTemplateBuilding()
        {
            EditorGUILayout.LabelField("Building Template", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Used for creating new buildings", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button(new GUIContent("Add in Building Template", templateTooltip)))
            {
                CreateBuildingOnObject();
            }
            EditorGUILayout.EndHorizontal();
            EditorGUI.indentLevel--;
        }

        void CreateBuildingOnObject()
        {
            GameObject selected = Selection.activeGameObject;

            if (selected != null)
            {
                selected.AddComponent<BuildingService>();
                CreateCollision(selected);
                CreateEntranceObj(selected.transform);
            }
            else
            {
                Debug.LogWarning("No active Game Object");
            }
        }

        void RegionSection()
        {
            var regions = GetRegions();

            EditorGUILayout.LabelField("Region Management", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            if (regions != null)
            {
                RegionScrollPosition = EditorGUILayout.BeginScrollView(RegionScrollPosition, GUILayout.Width(position.width), GUILayout.Height(Mathf.Min(86 * regions.Count(), 340)));
                foreach (var region in regions)
                {
                    DisplayRegion(region);
                }
                EditorGUILayout.EndScrollView();
            }
            DisplayCreateRegion();


            EditorGUI.indentLevel--;
        }


        #endregion

        #region Region
        void CreateRegion()
        {
            GameObject region = new();
            region.name = newRegionName + " Civil Manager";
            var regionService = region.AddComponent<PopulationRegionService>();
            CivilAISaveSetupBridge.EnsureSaveSetup(regionService);
            Undo.RegisterCreatedObjectUndo(region, "Create Region");
            EditorUtility.SetDirty(region);
            EditorSceneManager.MarkSceneDirty(region.scene);
            var sceneView = new SceneView();
            sceneView.MoveToView(region.transform);
            Selection.activeGameObject = region;
        }

        void DisplayCreateRegion()
        {
            EditorGUILayout.BeginHorizontal();

            newRegionName = EditorGUILayout.TextField(newRegionName);
            if (GUILayout.Button("Create Region"))
            {
                newRegionName = newRegionName.Replace(" Civil Manager", "");
                CreateRegion();
            }
            EditorGUILayout.EndHorizontal();
        }

        void DisplayRegion(IPopulationRegionService populationRegionService)
        {
            GameObject civilManagerObject = populationRegionService.gameObject;

            EditorGUILayout.LabelField(civilManagerObject.name, EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            civilManagerObject.transform.transform.position = EditorGUILayout.Vector3Field("Location", civilManagerObject.transform.transform.position);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Area:");
            // TODO: Show area
            if (GUILayout.Button("focus"))
            {
                Selection.activeGameObject = civilManagerObject;
                SceneView.FrameLastActiveSceneView();
            }
            EditorGUILayout.EndHorizontal();
            EditorGUI.indentLevel--;
        }

        List<IPopulationRegionService> GetRegions()
        {
            return FindObjectsByType<PopulationRegionService>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Select(x => (IPopulationRegionService)x).ToList();
        }

        #endregion

        #region Auto Setup Scene

        void AutoSetupScene()
        {
            // TODO: Create Items for scene
        }

        bool HasCollision(GameObject candiate)
        {
            var value = candiate.GetComponent<Collider>();

            if(value == null)
            {
                return false;
            }

            return true;
        }

        void CreateCollision(GameObject candiate)
        {
            if (!HasCollision(candiate))
            {
                candiate.AddComponent<BoxCollider>().isTrigger = true;
            }
        }

        void AddInAgentTemplate()
        {
            GameObject selected = Selection.activeGameObject;

            if (selected != null)
            {
                selected.AddComponent<Animator>();
            }
            else
            {
                Debug.LogWarning("No active Game Object");
            }
        }

        void AddInItemTemplate()
        {
            GameObject selected = Selection.activeGameObject;

            if (selected != null)
            {
                selected.AddComponent<Item>();
                CreateCollision(selected);
            }
            else
            {
                Debug.LogWarning("No active Game Object");
            }
        }

void PrePopulateWorld()
          {
             // Modules are now automatically initialized by ModuleInitializer
             // No need for manual setup - modules will be ready when needed

              ResetWorld();

            /*foreach (CivilManager region in regions)
            {
                if (!region.HasCharacterPool())
                {
                    Debug.LogWarning("No Characters in character pool so was skipped", region);
                }
                else
                {
                    region.CreateRegion(true);
                }
            }*/

            EditorSceneManager.SaveOpenScenes();
        }

        public void ResetWorld()
        {
            // Clear Civil Managers & remove agents
            //GetModuleService().GetPopulationRegionOrchestrator().Reset();

            // TODO: Get all buildings and reset

            /*foreach (IRegionService manager in regionService)
            {
                foreach(var value in manager.GetBuildings())
                {
                    value.ResetBuilding();
                }
            }*/
        }

        void CreateEntranceObj(Transform selectedObj)
        {
            GameObject entranceObj = new GameObject();
            entranceObj.name = "entrance";
            entranceObj.transform.position = selectedObj.position;
            entranceObj.transform.SetParent(selectedObj);
        }

        #endregion

        private BardTreeLtd.Shared.Module.ModuleManager GetModuleManager()
        {
            return BardTreeLtd.Shared.Module.ModuleInitializer.Instance.GetModuleManager();
        }
    }
}

#endif
