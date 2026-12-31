using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using GLTFast;

namespace Breachline.RefitBay
{
    /// <summary>
    /// Runtime loader for mech GLB assets.
    /// Uses Unity glTFast to load and swap mech models at runtime.
    /// GLBs must be placed in the StreamingAssets folder to work in builds.
    /// In the Unity Editor, GLBs are loaded from Assets/MechForgeCheck/Models/.
    /// </summary>
    public class MechLoader : MonoBehaviour
    {
        [Tooltip("GLB filename relative to StreamingAssets folder (e.g. \"MECH_VANGUARD_01.glb\").")]
        [SerializeField] private string glbFilename = "MECH_VANGUARD_01.glb";

        [SerializeField] private bool stripColliders = true;

        private GameObject _currentMech;

        public async Task<GameObject> LoadMechAsync(string filename)
        {
            if (string.IsNullOrEmpty(filename))
            {
                Debug.LogWarning("[MechLoader] No filename provided.");
                return null;
            }

            // Resolve full path: StreamingAssets in builds, Assets folder in editor
            string fullPath;
#if UNITY_EDITOR
            fullPath = Path.Combine("Assets", "MechForgeCheck", "Models", filename);
#else
            fullPath = Path.Combine(Application.streamingAssetsPath, filename);
#endif

            byte[] data = null;

            // Use UnityWebRequest for cross-platform support (works on Android, WebGL, etc.)
            using (var request = UnityWebRequest.Get(fullPath))
            {
                var operation = request.SendWebRequest();
                // Await the async operation
                while (!operation.isDone)
                {
                    await Task.Yield();
                }

                if (request.result != UnityWebRequest.Result.Success)
                {
                    string errorMsg = request.error ?? "unknown error";
                    Debug.LogWarning("[MechLoader] Could not load GLB from " + fullPath + ": " + errorMsg);

                    // Fallback: try direct File.ReadAllBytes in editor
#if UNITY_EDITOR
                    if (File.Exists(fullPath))
                    {
                        data = File.ReadAllBytes(fullPath);
                    }
                    else
                    {
                        Debug.LogError("[MechLoader] GLB not found at " + fullPath);
                        return null;
                    }
#else
                    return null;
#endif
                }
                else
                {
                    if (request.downloadHandler != null)
                    {
                        data = request.downloadHandler.data;
                    }
                    else
                    {
                        Debug.LogError("[MechLoader] No download handler available for " + fullPath);
                        return null;
                    }
                }
            }

            if (data == null || data.Length == 0)
            {
                Debug.LogError("[MechLoader] No data loaded for " + fullPath);
                return null;
            }

            return await LoadGlbFromBytes(data, fullPath);
        }

        private async Task<GameObject> LoadGlbFromBytes(byte[] data, string uri)
        {
            // Unload previous mech
            if (_currentMech != null)
            {
                Destroy(_currentMech);
                _currentMech = null;
            }

            var gltf = new GltfImport();
            var success = await gltf.Load(data, uri);
            if (!success)
            {
                Debug.LogError("[MechLoader] Failed to parse GLB data from " + uri);
                return null;
            }

            var go = new GameObject("Loaded Mech (GLB)");
            go.transform.SetParent(transform, false);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            try
            {
                var sceneResult = await gltf.InstantiateMainSceneAsync(go.transform);
                if (!sceneResult)
                {
                    Debug.LogError("[MechLoader] Failed to instantiate GLB scene from " + uri);
                    Destroy(go);
                    return null;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[MechLoader] Exception during scene instantiation: " + ex.Message);
                Destroy(go);
                return null;
            }

            if (stripColliders)
            {
                foreach (var col in go.GetComponentsInChildren<Collider>(true))
                    Destroy(col);
            }

            _currentMech = go;
            return go;
        }

        public void UnloadMech()
        {
            if (_currentMech != null)
            {
                Destroy(_currentMech);
                _currentMech = null;
            }
        }

        /// <summary>
        /// Load the default mech from the configured filename (relative to StreamingAssets).
        /// </summary>
        public async Task<GameObject> LoadDefaultAsync()
        {
            return await LoadMechAsync(glbFilename);
        }

        private void Reset()
        {
            if (string.IsNullOrEmpty(glbFilename))
                glbFilename = "MECH_VANGUARD_01.glb";
        }
    }
}