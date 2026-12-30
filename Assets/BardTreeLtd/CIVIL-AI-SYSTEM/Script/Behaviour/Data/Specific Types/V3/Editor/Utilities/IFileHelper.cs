#if UNITY_EDITOR

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public interface IFileHelper
    {
        bool CreateTextFile(string fileAddress, string[] lines);

        bool CheckIfDirectoryExists(string fileAddress);

        bool CreateDirectory(string fileAddress);

    }
}

#endif