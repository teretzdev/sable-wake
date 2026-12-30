#if UNITY_EDITOR

using System.IO;

namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class IOFileHelper : IFileHelper
    {
        public bool CreateTextFile(string fileAddress, string[] lines)
        {
            var file = File.CreateText(fileAddress);

            if (file == null)
                return false;

            foreach (var line in lines)
            {
                file.Write(line);
            }

            file.Close();

            return true;
        }

        public bool CheckIfDirectoryExists(string fileAddress)
        {
            return Directory.Exists(fileAddress);
        }

        public bool CreateDirectory(string fileAddress)
        {
            Directory.CreateDirectory(fileAddress);
            return true;
        }

    }
}

#endif
