using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3.Shared;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class BehaviourTreeWorkRepository : IBehaviourTreeRepository
    {
        private string _address;
        private bool _loaded;
        private IBehaviourNodeRepository jobList;
        private IBehaviourNodeRepository dutyList;
        private IBehaviourNodeRepository dutyTaskList;
        private IBehaviourNodeRepository taskMethodList;
        private IBehaviourNodeRepository actionList;

        public IBehaviourNodeRepository GetNodeList(string type)
        {
            EnsureLoaded();
            type = type.ToLower();

            switch (type)
            {
                case "job":
                    return jobList;
                case "duty":
                    return dutyList;
                case "dutytask":
                    return dutyTaskList;
                case "taskmethod":
                    return taskMethodList;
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
                case "duty":
                    return dutyList.Get(id);
                case "dutytask":
                    return dutyTaskList.Get(id);
                case "taskmethod":
                    return taskMethodList.Get(id);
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

            string location = $"{SettingsLoader.GetBehaviourTreeLocation()}/Work/{_address}";

            jobList = Resources.Load<JobList>($"{location}/JobList");
            Debug.Log(jobList.GetAll().Length.ToString() + " Job(s) loaded");

            dutyList = Resources.Load<DutyList>($"{location}/DutyList");
            Debug.Log(dutyList.GetAll().Length.ToString() + " Duties loaded");

            dutyTaskList = Resources.Load<DutyTaskList>($"{location}/DutyTaskList");
            Debug.Log(dutyTaskList.GetAll().Length.ToString() + " task(s) loaded");

            taskMethodList = Resources.Load<TaskMethodList>($"{location}/TaskMethodList");
            Debug.Log(taskMethodList.GetAll().Length.ToString() + " method(s) loaded");

            actionList = Resources.Load<ActionList>($"{location}/ActionList");
            Debug.Log(actionList.GetAll().Length.ToString() + " action(s) loaded");

            _loaded = true;
        }

        public string[] GetTreeTypeOrdered()
        {
            return new string[] {
                "job",
                "duty",
                "dutytask",
                "taskmethod",
                "action"
            };
        }
    }
}
