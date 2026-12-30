using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Localisation
{
    public interface ILocaleService
    {
        string ActiveLocale { get; }
        IReadOnlyList<string> AvailableLocales { get; }

        void SetLocale(string locale);

        event Action<string> LocaleChanged;
    }
}
