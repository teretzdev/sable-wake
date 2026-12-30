using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.Shared.Utils.Editor
{
    public interface ISettingsLoader
    {
        public string GetVersion();

        public string GetModuleSettingsLocation();

        public IModuleSettings GetModuleSettings();
    }
}
