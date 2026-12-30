#if UNITY_EDITOR

using System.IO;
using UnityEditor;
using UnityEngine;
using BardTreeLtd.CivilAiSystem.Menu;
using BardTreeLtd.CivilAiSystem.EditorSystem;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.Shared.Module;
using System.Collections.Generic;
using System.Linq;
using BardTreeLtd.CivilAiSystem.Common.Spawn;
using BardTreeLtd.CivilAiSystem.Common.Inventory;

namespace BardTreeLtd.CivilAiSystem.Manager
{
    [System.Obsolete("Use CivilAIModuleSettingsWindow in Settings/Editor instead.")]
    public class SettingsMenu : EditorWindow
    {
        const string name = "Module Settings (Legacy)";

        Vector2 windowScrollPosition = Vector2.zero;

        ListMenuItem npcDistanceGrid = null;

        static CivilAIModuleSettings moduleSettings;
        static readonly string settingsFile = SettingsLoader.GetModuleSettingsLocation();

        static void Init()
        {
            // Get existing open window or if none, make a new one:
            SettingsMenu window = (SettingsMenu)EditorWindow.GetWindow(typeof(SettingsMenu), false, name);
            window.Show();
            window.currentSettings = null;
        }


        public void OnGUI()
        {
            moduleSettings = null;
            SetupBehaviourTreeOptions();
            SetupSpawnOptions();


            if (currentSettings == null)
            {
                if (!LoadSettings())
                {
                    CreateDefaultSettings();
                }
            }

            windowScrollPosition = EditorGUILayout.BeginScrollView(windowScrollPosition, GUILayout.Width(position.width), GUILayout.Height(position.height));
            Perform();
            EditorGUILayout.EndScrollView();



            if (npcDistanceGrid == null)
            {
                CreateNpcGroupingDistance();
            }

            EditorUtility.SetDirty(currentSettings);
        }

        #region Perform

        string helpboxNavAgent = "Select NavMeshAgent version to use. To add your own check out the wiki section 'Customizing The System'. Errors will be shown in the console";

        string[] civilJobGroups;
        string[] civilNeedGroups;
        int selectedJobGroup;
        int selectedNeedGroup;

        CivilAIModuleSettings currentSettings;

        CharacterPoolService characterPoolService;

        void Perform()
        {
            SettingSection();

            GroupingDistanceDisplay();
        }

        void SettingSection()
        {
            EditorGUILayout.LabelField("Nav Agent", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(helpboxNavAgent, MessageType.Info);

            EditorGUI.indentLevel++;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Nav Mode:");
            NAV_MODE candidateNavMode = (NAV_MODE)EditorGUILayout.EnumPopup(currentSettings.navMode);
            if(candidateNavMode != currentSettings.navMode)
            {
                ChangeNavMode(currentSettings.navMode, candidateNavMode);
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Speed:");
            currentSettings.speed = EditorGUILayout.FloatField(currentSettings.speed);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Speed Offset:");
            currentSettings.speedOffset = EditorGUILayout.FloatField(currentSettings.speedOffset);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Acceleration:");
            currentSettings.acceleration = EditorGUILayout.FloatField(currentSettings.acceleration);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Angular Speed:");
            currentSettings.angularSpeed = EditorGUILayout.FloatField(currentSettings.angularSpeed);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Stopping Distance:");
            currentSettings.stoppingDistance = EditorGUILayout.FloatField(currentSettings.stoppingDistance);
            EditorGUILayout.EndHorizontal();
            EditorGUI.indentLevel--;


            EditorGUILayout.LabelField("Systems", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Start Time:");
            moduleSettings.startTime = EditorGUILayout.FloatField(moduleSettings.startTime);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Start Day:");
            moduleSettings.startDay = EditorGUILayout.IntField(moduleSettings.startDay);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Need System Enabled:");
            currentSettings.needSystemEnabled = EditorGUILayout.Toggle(currentSettings.needSystemEnabled);
            EditorGUILayout.EndHorizontal();
            EditorGUI.indentLevel--;

            EditorGUILayout.LabelField("Behaviour Trees", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Work:");
            var changedGroupWork = EditorGUILayout.Popup(selectedJobGroup, civilJobGroups);
            HandleChangeWork(changedGroupWork);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Need:");
            var changedGroupNeed = EditorGUILayout.Popup(selectedNeedGroup, civilNeedGroups);
            HandleChangeNeed(changedGroupNeed);
            EditorGUILayout.EndHorizontal();

            EditorGUI.indentLevel--;

            EditorGUILayout.LabelField("Character Pool", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Service:");
            moduleSettings.characterPoolService = (CharacterPoolService)EditorGUILayout.ObjectField(moduleSettings.characterPoolService, typeof(CharacterPoolService), false);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Space((EditorGUI.indentLevel + 16) * 15);
            if (GUILayout.Button("Create new pool"))
            {
                var newCharacterPool = CreateInstance<CharacterPoolData>();

                AssetDatabase.CreateAsset(newCharacterPool, SettingsLoader.GetAssetPath(SettingsLoader.GetSpawnFolderName(), $"{System.Guid.NewGuid()}.asset"));

                if (moduleSettings.characterPoolService)
                {
                    moduleSettings.characterPoolService.Add(newCharacterPool);
                    EditorUtility.SetDirty(moduleSettings.characterPoolService);
                }

                Selection.activeObject = newCharacterPool;

                EditorWindow[] allWindows = Resources.FindObjectsOfTypeAll<EditorWindow>();

                EditorWindow inspector = allWindows.Where(x => {
                    return x.titleContent != null && x.titleContent.text == "Inspector";
                }).First();

                inspector.Focus();

            }
            EditorGUILayout.EndHorizontal();

            EditorGUI.indentLevel--;

            ItemSection();

            EditorGUILayout.LabelField("Performance", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            EditorGUILayout.LabelField("NPC", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Max Batch:");
            currentSettings.maxBatchSize = EditorGUILayout.IntField(currentSettings.maxBatchSize);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Distance Batching Tick Rate:"); // How often they are grouped into distance groups
            currentSettings.groupingTickRate = EditorGUILayout.FloatField(currentSettings.groupingTickRate);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Tick Rate:"); // How often the main loops runs
            currentSettings.tickRate = EditorGUILayout.FloatField(currentSettings.tickRate);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Culling Tick Rate:"); // How often culling is updated
            currentSettings.cullingTickRate = EditorGUILayout.FloatField(currentSettings.cullingTickRate);
            EditorGUILayout.EndHorizontal();
            if (currentSettings.needSystemEnabled)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Need Tick Rate:"); // How often the need update is run
                currentSettings.needSystemTickRate = EditorGUILayout.FloatField(currentSettings.needSystemTickRate);
                EditorGUILayout.EndHorizontal();
            }

            EditorGUI.indentLevel--;

            EditorGUI.indentLevel--;
            EditorGUI.indentLevel--;

        }

        #endregion

        #region Item Section

        void ItemSection()
        {
            EditorGUILayout.LabelField("Item Setup", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Name Collection:");
            moduleSettings.itemNameCollection = (ItemNameCollection)EditorGUILayout.ObjectField(moduleSettings.itemNameCollection, typeof(ItemNameCollection), false);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Type Collection:");
            moduleSettings.itemTypeCollection = (ItemTypeCollection)EditorGUILayout.ObjectField(moduleSettings.itemTypeCollection, typeof(ItemTypeCollection), false);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Size Collection:");
            moduleSettings.itemSizeCollection = (ItemSizeCollection)EditorGUILayout.ObjectField(moduleSettings.itemSizeCollection, typeof(ItemSizeCollection), false);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Space((EditorGUI.indentLevel + 16) * 15);
            EditorGUILayout.EndHorizontal();

            EditorGUI.indentLevel--;
        }

        #endregion

        #region List

        void GroupingDistanceDisplay()
        {
            EditorGUI.indentLevel++;
            EditorGUI.indentLevel++;
            EditorGUILayout.LabelField("NPC Grouping Distance", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;
            if (npcDistanceGrid != null)
            {
                Vector2 npcDistanceZone = new Vector2(position.width, 250);
                npcDistanceGrid.UpdateRendering(npcDistanceZone);
                npcDistanceGrid.Render();
                currentSettings.npcGroupingDistance = npcDistanceGrid.GetValues();
            }
            EditorGUI.indentLevel--;
            EditorGUI.indentLevel--;
            EditorGUI.indentLevel--;
        }

        void CreateNpcGroupingDistance()
        {
            Vector2 npcDistanceZone = new Vector2(position.width, 250);
            string[] columnHeaders = { "Group Id", "Distance < X", "" };
            npcDistanceGrid = new ListMenuItem(npcDistanceZone, 25, columnHeaders, currentSettings.npcGroupingDistance);
        }

        #endregion

        #region Spawning

        void SetupSpawnOptions()
        {
            if(moduleSettings == null)
                moduleSettings = Resources.Load<CivilAIModuleSettings>(settingsFile);

            characterPoolService = moduleSettings.GetCharacterPoolService();
        }

        #endregion

        #region Node Group Control

        void SetupBehaviourTreeOptions()
        {
            moduleSettings = Resources.Load<CivilAIModuleSettings>(settingsFile);

            civilJobGroups = CreateNodeGroups("Work");
            selectedJobGroup = CurrentBehaviourTree(moduleSettings.workBehaviourRepository, civilJobGroups);

            civilNeedGroups = CreateNodeGroups("Need");
            selectedNeedGroup = CurrentBehaviourTree(moduleSettings.needBehaviourRepository, civilNeedGroups);
        }

        void HandleChangeWork(int changed)
        {
            if (changed == selectedJobGroup)
                return;

            moduleSettings.workBehaviourRepository = civilJobGroups[changed];
            EditorUtility.SetDirty(moduleSettings);

            selectedJobGroup = changed;

        }

        void HandleChangeNeed(int changed)
        {
            if (changed == selectedNeedGroup)
                return;

            moduleSettings.needBehaviourRepository = civilNeedGroups[changed];
            EditorUtility.SetDirty(moduleSettings);

            selectedNeedGroup = changed;

        }

        string[] CreateNodeGroups(string file)
        {
            List<string> nodeGroups = new List<string>();
            string fullPath = SettingsLoader.GetAbsolutePath(SettingsLoader.GetBehaviourTreeFolderName(), file);

            if (!Directory.Exists(fullPath))
                return nodeGroups.ToArray();

            string[] groups = Directory.GetDirectories(fullPath);

            foreach (string group in groups)
            {
                nodeGroups.Add(Path.GetFileName(group));
            }

            return nodeGroups.ToArray();
        }

        int CurrentBehaviourTree(string candidate, string[] list)
        {
            for(int i = 0; i < list.Length; i++)
            {
                if(candidate == list[i]) return i;
            }

            if (list.Length > 0)
            {
                Debug.LogWarning($"Missing {candidate} in behavior tree list, defaulting to first found");
                return 0;
            }

            throw new System.Exception($"Missing {candidate} in behavior tree list");
        }

        #endregion

        #region Setting Object Creation

        bool LoadSettings()
        {
            currentSettings = Resources.Load<CivilAIModuleSettings>(settingsFile);

            if(currentSettings == null)
            {
                return false;
            }
            
            CreateNpcGroupingDistance();

            return true;
        }

        void CreateDefaultSettings()
        {
            CivilAIModuleSettings newSettings = CivilAIModuleSettings.CreateDefault();

            AssetDatabase.CreateAsset(newSettings, SettingsLoader.GetModuleSettingsAssetPath());
            AssetDatabase.SaveAssets();

            currentSettings = newSettings;
        }

        #endregion

        #region Nav Mode Change

        void ChangeNavMode(NAV_MODE old, NAV_MODE candidate)
        {
            SymbolHandler symbolHandler = new SymbolHandler();
            bool cannotUpdate = false;


            if (old == NAV_MODE.ASTAR)
            {
                symbolHandler.RemoveSymbol("CAS_ASTAR_EXISTS");
            }

            if(old == NAV_MODE.AGENT_NAVIGATION)
            {
                symbolHandler.RemoveSymbol("CAS_AGENTNAV_EXISTS");
            }

            switch (candidate)
            {
                case NAV_MODE.ASTAR:
                    if (symbolHandler.CheckForDomain("AstarPathfindingProject"))
                    {
                        symbolHandler.AddSymbol("CAS_ASTAR_EXISTS");
                    }
                    else
                    {
                        cannotUpdate = true;
                    }
                    break;
                case NAV_MODE.AGENT_NAVIGATION:
                    if (symbolHandler.CheckForDomain("ProjectDawn.Navigation"))
                    {
                        symbolHandler.AddSymbol("CAS_AGENTNAV_EXISTS");
                    }
                    else
                    {
                        cannotUpdate = true;
                    }
                    break;
            }

            symbolHandler.UpdateSymbols();

            if(cannotUpdate)
            {
                var errorboxNavAgent = "Nav Mode " + candidate.ToString() + " not set to prevent error, have you imported the package?";
                Debug.LogWarning(errorboxNavAgent);
                return;
            }

            if (candidate == NAV_MODE.NONE)
            {
                return;
            }

            currentSettings.navMode = candidate;
        }

        #endregion

        
    }
}

#endif
