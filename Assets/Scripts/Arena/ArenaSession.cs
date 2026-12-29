// Carries the arena entry choice from the Garage (or league screen) into the Arena scene (T13).
// Plain static fields: the scene loads next, so the values survive the scene switch.

namespace Breachline.Arena
{
    public static class ArenaSession
    {
        public const string SceneName = "Arena";

        public static int League = 0;        // index into ArenaRules.Leagues
        public static int RivalIndex = -1;   // index into RivalRoster.All; -1 rolls a rival of the league
        public static bool Overdrive = false;
        public static bool WagerOn = true;   // false = no wager: no stake was taken, so none is paid back
        public static bool HasEntry = false; // true after the Garage or league screen took the fuel (and the wager, if any)

        public static void Clear()
        {
            League = 0;
            RivalIndex = -1;
            Overdrive = false;
            WagerOn = true;
            HasEntry = false;
        }
    }
}
