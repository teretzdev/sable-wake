using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Localisation
{
    public class LocaleService : ILocaleService
    {
        readonly LocaleSettings settings;
        readonly ILocalisationService localisationService;
        readonly List<string> availableLocales;

        public LocaleService(LocaleSettings settings, ILocalisationService localisationService)
        {
            this.settings = settings;
            this.localisationService = localisationService;
            availableLocales = settings != null ? settings.GetLocaleIds() : new List<string>();
        }

        public string ActiveLocale => localisationService?.CurrentLocale ?? string.Empty;

        public IReadOnlyList<string> AvailableLocales => availableLocales;

        public event Action<string> LocaleChanged;

        public void SetLocale(string locale)
        {
            if (localisationService == null)
                return;

            if (string.Equals(localisationService.CurrentLocale, locale, StringComparison.Ordinal))
                return;

            localisationService.CurrentLocale = locale ?? string.Empty;
            LocaleChanged?.Invoke(localisationService.CurrentLocale);
        }
    }
}
