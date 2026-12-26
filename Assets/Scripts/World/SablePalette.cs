// Sable-Wake look palette (planning/32-decisions-log.md row 30).
// Style: grounded sci-fi scrapyard at dusk, worn painted plates, rust and scratched steel.
// Mood: low warm sun, cool blue sky fill, amber signal accents.
// Rule colours (part tiers, junkyard section colours) stay in their rule classes and come in
// through the builders; every new look colour reads from this file.
using UnityEngine;

namespace Breachline.World
{
    public static class SablePalette
    {
        // Environment: dark steel yard, rust and worn plates.
        public static readonly Color DeckFloor = Hex(0x1F242B);
        public static readonly Color HullPlate = Hex(0x474D52);
        public static readonly Color HullDark = Hex(0x23282F);
        public static readonly Color Rust = Hex(0x7A4A2A);

        // Signals: hazard orange and warm amber lamps.
        public static readonly Color SignalOrange = Hex(0xF2801A);
        public static readonly Color SignalAmber = Hex(0xFFC24D);
        public static readonly Color SignalRed = Hex(0xE0452B);

        // Light story: low warm sun, cool blue fill and shadow bounce.
        public static readonly Color KeyLight = Hex(0xFFE6C4);
        public static readonly Color FillLight = Hex(0x9FBFE6);
        public static readonly Color AmbientSky = Hex(0x66788F);
        public static readonly Color AmbientEquator = Hex(0x565452);
        public static readonly Color AmbientGround = Hex(0x2E241A);
        public static readonly Color SkyTop = Hex(0x18263D);
        public static readonly Color SkyHorizon = Hex(0xB9855C);
        public static readonly Color SkyGround = Hex(0x14171C);
        public static readonly Color SunDisc = Hex(0xFFD9A0);
        public static readonly Color Fog = Hex(0x5E6C80);

        // Surface detail and emission.
        public static readonly Color Grime = Hex(0x110F0D);
        public static readonly Color Rim = new Color(0.20f, 0.28f, 0.38f, 1f);
        public static readonly Color LampGlow = new Color(1.00f, 0.68f, 0.28f, 1f);
        public static readonly Color HazardGlow = new Color(0.35f, 0.12f, 0.01f, 1f);

        // Post grade: cool shadows, warm highlights.
        public static readonly Color ShadowTint = new Color(0.90f, 0.97f, 1.10f, 1f);
        public static readonly Color HighlightTint = new Color(1.08f, 1.00f, 0.90f, 1f);

        // UI (T41 style): dark steel panels, off-white text, amber signal accents.
        public static readonly Color UiPanel = new Color(0.055f, 0.070f, 0.090f, 0.93f);
        public static readonly Color UiBar = new Color(0.045f, 0.055f, 0.070f, 0.86f);
        public static readonly Color UiLine = Hex(0x3A4654);
        public static readonly Color UiText = Hex(0xEDE7D9);
        public static readonly Color UiTextDim = Hex(0x94A1AF);
        public static readonly Color UiButton = Hex(0x1B2632);
        public static readonly Color UiButtonPrimary = Hex(0x243345);
        public static readonly Color UiButtonHot = Hex(0x30465A);
        public static readonly Color UiButtonPressed = Hex(0x4A3618);
        public static readonly Color UiDisabled = Hex(0x121820);
        public static readonly Color UiGood = Hex(0x6FD08C);

        static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }
    }
}
