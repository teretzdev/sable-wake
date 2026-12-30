using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Spawn
{
    [CreateAssetMenu(fileName = "Character Name Pool", menuName = "BardTreeLtd/Civil AI/Spawn/Character Name Pool", order = 3)]
    public class CharacterNamePool : ScriptableObject
    {
        [SerializeField] string[] firstNames;
        [SerializeField] string[] lastNames;

        public string GenerateName()
        {
            bool hasFirst = firstNames != null && firstNames.Length > 0;
            bool hasLast = lastNames != null && lastNames.Length > 0;

            if (!hasFirst && !hasLast)
                return null;

            if (hasFirst && hasLast)
                return $"{firstNames[Random.Range(0, firstNames.Length)]} {lastNames[Random.Range(0, lastNames.Length)]}";

            if (hasFirst)
                return firstNames[Random.Range(0, firstNames.Length)];

            return lastNames[Random.Range(0, lastNames.Length)];
        }

        public string[] GetFirstNames() => firstNames;
        public string[] GetLastNames() => lastNames;
        public bool IsValid() => (firstNames != null && firstNames.Length > 0) || (lastNames != null && lastNames.Length > 0);
    }
}
