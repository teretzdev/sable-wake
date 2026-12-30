#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Civil.Building.Inspector;
using BardTreeLtd.CivilAiSystem.Common.Region;
using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.Common.Population.Inspector
{
    [CustomEditor(typeof(PopulationRegionService))]
    public class PopulationRegionInspector : Editor
    {
        VisualElement inspector;
        VisualElement body;

        public override VisualElement CreateInspectorGUI()
        {
            IPopulationRegionService service = (IPopulationRegionService)target;

            if (inspector == null)
            {
                inspector ??= new VisualElement();
                body ??= new VisualElement();
                inspector.Add(body);
            }

            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(service.gameObject);
                EditorSceneManager.MarkSceneDirty(service.gameObject.scene);
            }

            ApplySpecificType(service.GetPopulationRegionData() != null, service);

            return inspector;
        }

        void ApplySpecificType(bool isSetup, IPopulationRegionService service)
        {
            body.Clear();

            if (isSetup)
            {
                body.Add(PopulationRegionServiceInspector.Display(service, this));
                return;
            }
            
            ApplyDefault(service);
        }

        void ApplyDefault(IPopulationRegionService service)
        {
            var text = TextElements.CreateTextElement(PopulationRegionText.POPULATION_REGION_SERVICE_SETUP_DESC);

            string[] types = CreateTypes();
            int mode = 0;

            var applyButton = Element.CreateButton("Apply", () => CreateData(service));
            applyButton.AddStyleSheets("Inspector/stylesheet.uss");


            body.Add(text);
            body.Add(applyButton);
        }

        string[] CreateTypes()
        {
            List<string> types = new List<string>() { "None" };
            return types.ToArray();
        }

        void CreateData(IPopulationRegionService service)
        {
            IPopulationRegionData data = new PopulationRegionData(0, 0, 0);

            var regionService = CreateRegion(service);

            service.Setup(regionService, data);

            CreateInspectorGUI();
        }

        IRegionService CreateRegion(IPopulationRegionService service)
        {
            GameObject regionObject = new GameObject("Region Service");
            Undo.RegisterCreatedObjectUndo(regionObject, "Create Region Service");
            regionObject.transform.parent = service.transform;
            regionObject.transform.position = Vector3.zero;

            IRegionService regionService = regionObject.AddComponent<RegionService>();

            // TODO: allow setup of collider, get all from parent, get all from parent and child etc
            IRegionData regionData = new RegionData(null); 
            regionService.SetData(regionData);
            CivilAISaveSetupBridge.EnsureSaveSetup((Component)service);
            EditorUtility.SetDirty(service.gameObject);
            EditorUtility.SetDirty(regionObject);
            EditorSceneManager.MarkSceneDirty(service.gameObject.scene);

            return regionService;
        }

    }
}
#endif
