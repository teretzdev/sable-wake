using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Save
{
    [DisallowMultipleComponent]
    public sealed class SpawnedCivilAgent : MonoBehaviour
    {
        [SerializeField] GameObject sourcePrefab;
        [SerializeField] string sourcePrefabName;
        [SerializeField] string persistentIdOverride;
        [SerializeField] string displayName;

        public GameObject SourcePrefab => sourcePrefab;
        public string SourcePrefabName => sourcePrefabName;
        public string PersistentIdOverride => persistentIdOverride;
        public string DisplayName => displayName;

        public void Configure(GameObject prefab, string persistentIdOverride = null, string displayName = null)
        {
            sourcePrefab = prefab;
            sourcePrefabName = prefab != null ? prefab.name : null;
            this.persistentIdOverride = string.IsNullOrWhiteSpace(persistentIdOverride) ? null : persistentIdOverride.Trim();
            this.displayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();
        }

        public void ClearPersistentIdOverride()
        {
            persistentIdOverride = null;
        }
    }
}
