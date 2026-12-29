// Shows one Ironhold roster mech in the Garage bay (decision row 82). The scene builder adds this
// to the "Ironhold Mech" object and points GarageUI.mechView at it; GarageUI calls ShowRoster for
// the picked roster index. The mesh is built at run time from the component kit (no saved mesh or
// art). Editor and desktop read the kit files with File.ReadAllText; WebGL fetches them with
// UnityWebRequest (StreamingAssets lives on the web server there).

using System.Collections;
using UnityEngine;

namespace Breachline.Garage
{
    public class IronholdMechView : MonoBehaviour
    {
        public float baseScale = 0.85f;       // model scale for a mech of referenceHeight (guess)
        public float referenceHeight = 3.6f;  // roster height in metres that uses baseScale (guess)
        public int shownIndex;

        GameObject model;
        bool loading;

        public GameObject Model => model;
        public int ShownIndex => shownIndex;
        public RosterMech ShownMech { get; private set; }
        public KitSpec ShownSpec { get; private set; }
        public string ShownMechId => ShownMech != null ? ShownMech.Id : "";
        /// <summary>Geometry scale used for the shown model: baseScale * (roster height / referenceHeight).</summary>
        public float ShownScale { get; private set; }

        void Start()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!IronholdKit.Loaded && isActiveAndEnabled)
            {
                StartCoroutine(LoadThenBuild());
                return;
            }
#endif
            IronholdKit.EnsureLoaded();
            BuildShown();
        }

        /// <summary>Show roster mech by index (wraps through all roster mechs).</summary>
        public void ShowRoster(int index)
        {
            shownIndex = index;
            if (IronholdKit.Loaded)
            {
                BuildShown();
                return;
            }
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!loading && isActiveAndEnabled) StartCoroutine(LoadThenBuild());
#else
            IronholdKit.EnsureLoaded();
            BuildShown();
#endif
        }

        IEnumerator LoadThenBuild()
        {
            loading = true;
            yield return IronholdKit.LoadRoutine();
            loading = false;
            BuildShown();
        }

        /// <summary>Rebuild the model for shownIndex from the loaded kit. Keeps one child object.</summary>
        public void BuildShown()
        {
            Clear();
            IronholdKit kit = IronholdKit.Instance;
            if (kit == null || !kit.IsLoaded || kit.Roster.Count == 0) return;
            shownIndex = ((shownIndex % kit.Roster.Count) + kit.Roster.Count) % kit.Roster.Count;
            ShownMech = kit.Roster[shownIndex];
            ShownSpec = kit.SpecForRoster(shownIndex);
            float scale = baseScale * (ShownMech.Height / referenceHeight);
            ShownScale = scale;
            model = kit.Build(ShownSpec, scale, transform, "Roster_" + ShownMech.Id);
            if (model != null)
            {
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
            }
        }

        /// <summary>Remove the model and its mesh (the view root stays in place).</summary>
        public void Clear()
        {
            if (model != null)
            {
                MeshFilter mf = model.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    if (Application.isPlaying) Destroy(mf.sharedMesh);
                    else DestroyImmediate(mf.sharedMesh);
                }
                if (Application.isPlaying) Destroy(model);
                else DestroyImmediate(model);
                model = null;
            }
            ShownMech = null;
            ShownSpec = null;
            ShownScale = 0f;
        }
    }
}
