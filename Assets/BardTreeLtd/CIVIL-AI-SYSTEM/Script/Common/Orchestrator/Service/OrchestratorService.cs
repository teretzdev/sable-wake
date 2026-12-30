using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.Common.Orchestrator
{
    public class OrchestratorService<T> : IOrchestratorService<T> where T : class
    {
        readonly IOrchestratorData<T> data;
        private EnumeratorService enumeratorServiceProcess;

        public OrchestratorService(IOrchestratorData<T> data)
        {
            this.data = data;
        }

        public float GetRateTicker()
        {
            return data.GetTickRate();
        }

        public bool IsRunning()
        {
            return enumeratorServiceProcess != null && enumeratorServiceProcess.IsRunning();
        }

        public bool Start()
        {
            if (enumeratorServiceProcess != null)
                enumeratorServiceProcess.CleanUp();

            enumeratorServiceProcess = EnumeratorService.Create(data.Process());

            enumeratorServiceProcess.StartProcess();
            return true;
        }

        public bool Stop()
        {
            if (enumeratorServiceProcess != null)
                return enumeratorServiceProcess.StopProcess();

            return false;
        }
    }
}
