using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Examples
{
    public sealed class ExampleLabel : MonoBehaviour
    {
        Camera viewer;

        void LateUpdate()
        {
            if (viewer == null)
                viewer = Camera.main;

            if (viewer == null)
                return;

            var away = transform.position - viewer.transform.position;
            away.y = 0f;

            if (away.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(away);
        }
    }
}
