// Full-screen colour grade for the Built-in pipeline (Sable/Grade shader).
// The scene builders put this on the camera and assign SableGradeMat.

using UnityEngine;

namespace Breachline.World
{
    [RequireComponent(typeof(Camera))]
    public class SableGrade : MonoBehaviour
    {
        public Material material;

        void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (material == null)
            {
                Graphics.Blit(source, destination);
                return;
            }
            Graphics.Blit(source, destination, material);
        }
    }
}
