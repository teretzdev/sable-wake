using System.IO;
using UnityEngine;

namespace BardTreeLtd.SaveSystem
{
    public sealed class DiskSaveFileStore : ISaveFileStore
    {
        readonly string rootDirectory;

        public DiskSaveFileStore(string rootDirectory = null)
        {
            this.rootDirectory = string.IsNullOrWhiteSpace(rootDirectory)
                ? Path.Combine(Application.persistentDataPath, "Saves")
                : rootDirectory;
        }

        public bool Exists(string slotId)
        {
            return File.Exists(GetPath(slotId));
        }

        public string Load(string slotId)
        {
            var path = GetPath(slotId);
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }

        public void Save(string slotId, string contents)
        {
            Directory.CreateDirectory(rootDirectory);
            File.WriteAllText(GetPath(slotId), contents ?? string.Empty);
        }

        public string GetPath(string slotId)
        {
            return Path.Combine(rootDirectory, $"{NormalizeSlotId(slotId)}.json");
        }

        static string NormalizeSlotId(string slotId)
        {
            if (string.IsNullOrWhiteSpace(slotId))
                return "autosave";

            var invalidCharacters = Path.GetInvalidFileNameChars();
            var sanitized = slotId.Trim();

            for (var i = 0; i < invalidCharacters.Length; i++)
                sanitized = sanitized.Replace(invalidCharacters[i], '_');

            return string.IsNullOrWhiteSpace(sanitized) ? "autosave" : sanitized;
        }
    }
}
