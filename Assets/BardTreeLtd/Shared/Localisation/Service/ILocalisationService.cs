using UnityEngine;

namespace BardTreeLtd.Shared.Localisation
{
    public interface ILocalisationService
    {
        string CurrentLocale { get; set; }

        string Resolve(string key, string fallback);

        AudioClip ResolveAudio(string key);
    }
}
