using System;
using System.IO;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace Breachline.RefitBay
{
    public class MechLoader : MonoBehaviour
    {
        [SerializeField] private string glbPath = "Assets/MechForgeCheck/Models/MECH_VANGUARD_01.glb";
        [SerializeField] private bool stripColliders = true;

        private GameObject _currentMech;

        public async Task<GameObject> LoadMechAsync(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogWarning("[MechLoader] No path provided.");
                return null;
            }

            if (!File.Exists(path))
            {
                Debug.LogWarning("[MechLoader] GLB not found at " + path);
                return null;
            }

            if (_currentMech != null)
            {
                Destroy(_currentMech);
                _currentMech = null;
            }

            var gltf = new GltfImport();
            var success = await gltf.Load(path);
            if (!success)
            {
                Debug.LogError("[MechLoader] Failed to load GLB at " + path);
                return null;
            }

            var go = new GameObject("Loaded Mech (GLB)");
            go.transform.SetParent(transform, false);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            await gltf.InstantiateMainSceneAsync(go.transform);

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

        public async Task<GameObject> LoadDefaultAsync()
        {
            return await LoadMechAsync(glbPath);
        }
    }
}
