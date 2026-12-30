namespace BardTreeLtd.Shared.Module
{
    public class ModuleDiscoveryConfig
    {
        public string ModuleRootPath { get; set; } = SharedPaths.BardTreeLtdAssetRoot;
        public string ModuleExtensionPattern { get; set; } = "*.json";
        public bool ScanResources { get; set; } = false;
        public bool ScanScriptableObjects { get; set; } = false;
        public bool ScanAssemblies { get; set; } = false;
    }
}
