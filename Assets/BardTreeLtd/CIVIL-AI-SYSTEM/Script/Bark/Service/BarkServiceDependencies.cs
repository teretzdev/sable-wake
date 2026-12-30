using System;
using System.Collections.Generic;
using BardTreeLtd.Shared.Localisation;
using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    // Lookups, not instances: the registry empties on leaving Play Mode, and an integration can replace a default after construction.
    public sealed class BarkServiceDependencies
    {
        public Func<IBarkPresentationService> Presentation { get; set; }
        public Func<IBarkAudioPlayer> AudioPlayer { get; set; }
        public Func<IBarkAudioResolver> AudioResolver { get; set; }
        public Func<IConversationService> Conversation { get; set; }
        public Func<ILocalisationService> Localisation { get; set; }

        public Func<IReadOnlyList<IBarkAvailabilityCheck>> AvailabilityChecks { get; set; }

        public Func<float> Clock { get; set; }

        public Func<float> Random { get; set; }
    }
}
