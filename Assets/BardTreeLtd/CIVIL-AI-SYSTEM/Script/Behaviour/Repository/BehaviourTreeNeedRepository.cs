using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Needs;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class BehaviourTreeNeedRepository : IBehaviourTreeRepository
    {
        private string _address;
        private bool _loaded;
        private IBehaviourNodeRepository needList;
        private IBehaviourNodeRepository methodList;
        private IBehaviourNodeRepository actionList;

        public IBehaviourNodeRepository GetNodeList(string type)
        {
            EnsureLoaded();
            type = type.ToLower();
            switch (type)
            {
                case "need":
                    return needList;
                case "method":
                    return methodList;
                case "action":
                    return actionList;
            }
            return null;
        }

        public BaseNode GetNodeById(string id, string type)
        {
            EnsureLoaded();
            type = type.ToLower();
            switch (type)
            {
                case "need":
                    return needList.Get(id);
                case "method":
                    return methodList.Get(id);
                case "action":
                    return actionList.Get(id);
            }
            return null;
        }

        public bool Load(string address)
        {
            _address = address ?? string.Empty;
            _loaded = false;
            return true;
        }

        private void EnsureLoaded()
        {
            if (_loaded)
            {
                return;
            }

            string location = $"{SettingsLoader.GetBehaviourTreeLocation()}/Need/{_address}";

            needList = Resources.Load<NeedList>($"{location}/NeedList");
            Debug.Log(needList.GetAll().Length.ToString() + " Need(s) loaded");

            methodList = Resources.Load<MethodList>($"{location}/MethodList");
            Debug.Log(methodList.GetAll().Length.ToString() + " Method(s) loaded");

            actionList = Resources.Load<ActionList>($"{location}/ActionList");
            Debug.Log(actionList.GetAll().Length.ToString() + " action(s) loaded");

            _loaded = true;
        }

        public string[] GetTreeTypeOrdered()
        {
            return new string[] {
                "need",
                "method",
                "action"
            };
        }
    }
}
