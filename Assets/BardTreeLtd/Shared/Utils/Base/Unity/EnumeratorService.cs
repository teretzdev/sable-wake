using System.Collections;
using UnityEngine;

namespace BardTreeLtd.Shared.Utils.Base.Unity
{
    // This service is used to run Enumerators without requiring the main service to inherit from MonoBehaviour
    // It needs a gameObject to attach to, every service of this will use the same gameObject which should not be
    // deleted.
    public class EnumeratorService : MonoBehaviour
    {
        private IEnumerator process;
        public static GameObject GameObject { private get; set; }

        public static EnumeratorService Create(IEnumerator processToStart)
        {
            if (GameObject == null)
            {
                var host = new GameObject(nameof(EnumeratorService));

                // DontDestroyOnLoad throws outside play mode, and there are no scene loads
                // to survive there anyway.
                if (Application.isPlaying)
                    DontDestroyOnLoad(host);

                GameObject = host;
            }

            var candidate = GameObject.AddComponent<EnumeratorService>();
            candidate.process = processToStart;

            return candidate;
        }

        public void CleanUp()
        {
            StopProcess();

            // Destroy is deferred to the end of the frame and Unity refuses it outside play
            // mode, logging an error instead of removing anything. Editor-mode callers reach
            // here through TimerService.Stop, so the component would survive and the error
            // would surface far from its cause. Same reasoning as the isPlaying guard in
            // Create.
            if (Application.isPlaying)
                Destroy(this);
            else
                DestroyImmediate(this);
        }

        public bool StartProcess()
        {
            StartCoroutine(process);
            return true;
        }

        public bool StopProcess() {
            if(process == null)
                return true;

            StopCoroutine(process);
            process = null;
            return true;
        }

        public bool IsRunning()
        {
            return process != null;
        }
    }
}
