// Town data: port of src/data/town.ts and the main fields of src/data/palettes.ts.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public enum Zone { Modern, Scifi, Fantasy }

    public static class Zones
    {
        public static readonly Zone[] Order = { Zone.Modern, Zone.Scifi, Zone.Fantasy };
        public static string Key(Zone z) => z == Zone.Modern ? "modern" : z == Zone.Scifi ? "scifi" : "fantasy";
        public static string Title(Zone z) => z == Zone.Modern ? "GRAYHAVEN" : z == Zone.Scifi ? "NEON GRID" : "MARROWHOLD";
        public static bool TryParse(string key, out Zone zone)
        {
            zone = Zone.Modern;
            if (key == "modern") return true;
            if (key == "scifi") { zone = Zone.Scifi; return true; }
            if (key == "fantasy") { zone = Zone.Fantasy; return true; }
            return false;
        }
    }

    public struct PixelRect
    {
        public double X, Y, W, H;
        public PixelRect(double x, double y, double w, double h) { X = x; Y = y; W = w; H = h; }
    }

    public sealed class DistrictDef
    {
        public string Id, Name, Sub;
        public PixelRect Rect;
        public bool Small;
    }

    public sealed class StreetDef
    {
        public string Text;
        public double X, Y;
        public string Align;
        public double? Rotate;
    }

    public sealed class GateDef
    {
        public string Id, Name, Place;
        public Zone[] Link;
        public double[] Pos;
        public double[] Badge;
        public string Kind; // timed | keyed | unstable | crew
        public double? Period, Window, First;
        public string KeyItem, Ward, Hazard;
        public Zone? HazardZone;
    }

    public sealed class ZoneNotes
    {
        public string Foundry, Undercroft;
    }

    public static class TownData
    {
        public static readonly DistrictDef[] Districts =
        {
            new DistrictDef { Id = "vault-quarter", Name = "VAULT QUARTER", Sub = "L4 - The Vault", Rect = new PixelRect(100, 150, 330, 372) },
            new DistrictDef { Id = "spire-heights", Name = "SPIRE HEIGHTS", Sub = "L2 - Grand Central Tower", Rect = new PixelRect(455, 128, 380, 394) },
            new DistrictDef { Id = "foundry-row", Name = "FOUNDRY ROW", Sub = "no landmark - no gate", Rect = new PixelRect(860, 150, 395, 372) },
            new DistrictDef { Id = "glasshouse-green", Name = "GLASSHOUSE GREEN", Sub = "L7 - The Glasshouse", Rect = new PixelRect(100, 678, 330, 304) },
            new DistrictDef { Id = "the-rows", Name = "THE ROWS", Sub = "homes - contacts - safehouses", Rect = new PixelRect(455, 678, 212, 304) },
            new DistrictDef { Id = "market-row", Name = "MARKET ROW", Sub = "L5 - Market - three breacher shops", Rect = new PixelRect(692, 678, 298, 304) },
            new DistrictDef { Id = "docklands", Name = "DOCKLANDS", Sub = "L3 - The Docks", Rect = new PixelRect(1015, 668, 248, 314) },
            new DistrictDef { Id = "harbor-light-point", Name = "HARBOR LIGHT POINT", Sub = "", Rect = new PixelRect(1316, 778, 230, 96), Small = true },
        };

        public const double MapPanelX = 40, MapPanelY = 92, MapPanelW = 1520, MapPanelH = 943, MapPanelR = 18;

        public static readonly string[] RoadPaths =
        {
            "M 786 200 L 786 522",
            "M 786 660 L 786 884",
            "M 786 520 C 640 512, 486 462, 486 356 C 486 250, 620 196, 760 190 C 900 186, 1010 262, 1010 392 C 1010 470, 900 512, 786 520 Z",
            "M 786 656 C 930 660, 1042 704, 1042 806 C 1042 920, 900 958, 760 962 C 620 966, 486 930, 486 824 C 486 720, 620 664, 786 656 Z",
            "M 112 452 L 462 452",
            "M 1050 158 L 1050 522",
            "M 112 896 L 690 896",
            "M 600 486 L 760 486",
            "M 1018 840 L 1318 848",
            "M 1330 862 L 1540 862",
        };

        public const string BayPath = "M 1620 60 L 1420 60 C 1420 170, 1400 220, 1370 280 C 1340 340, 1330 420, 1308 500 C 1300 525, 1296 535, 1296 560 L 1296 620 C 1296 655, 1310 690, 1320 712 C 1330 735, 1310 752, 1290 762 L 1288 776 C 1330 762, 1400 764, 1548 768 L 1548 878 C 1400 882, 1330 886, 1298 902 C 1280 950, 1290 1000, 1280 1060 L 1280 1080 L 1620 1080 Z";

        public static readonly string[] BayEdgePaths =
        {
            "M 1420 60 C 1420 170, 1400 220, 1370 280 C 1340 340, 1330 420, 1308 500 C 1300 525, 1296 535, 1296 560",
            "M 1296 620 C 1296 655, 1310 690, 1320 712 C 1330 735, 1310 752, 1290 762 L 1288 776 C 1330 762, 1400 764, 1548 768 L 1548 878 C 1400 882, 1330 886, 1298 902 C 1280 950, 1290 1000, 1280 1060",
        };

        public const string RiverPath = "M 40 536 C 320 528, 760 548, 1320 538 L 1320 648 C 760 656, 320 640, 40 648 Z";

        public static readonly string[] RiverEdgePaths =
        {
            "M 40 536 C 320 528, 760 548, 1320 538",
            "M 40 648 C 320 640, 760 656, 1320 648",
        };

        public static readonly string[] WaterMarks =
        {
            "M 1470 330 C 1484 322, 1500 338, 1516 330",
            "M 1350 470 C 1362 462, 1378 478, 1394 470",
            "M 1480 620 C 1494 612, 1510 628, 1526 620",
            "M 1420 960 C 1434 952, 1450 968, 1466 960",
            "M 240 580 C 262 572, 290 586, 318 578",
            "M 900 600 C 918 592, 940 606, 960 598",
        };

        public static readonly double[][] BayPoly =
        {
            new double[] { 1620, 60 }, new double[] { 1420, 60 }, new double[] { 1420, 170 }, new double[] { 1400, 220 },
            new double[] { 1370, 280 }, new double[] { 1340, 340 }, new double[] { 1330, 420 }, new double[] { 1308, 500 },
            new double[] { 1300, 525 }, new double[] { 1296, 560 }, new double[] { 1296, 620 }, new double[] { 1296, 655 },
            new double[] { 1310, 690 }, new double[] { 1320, 712 }, new double[] { 1330, 735 }, new double[] { 1310, 752 },
            new double[] { 1290, 762 }, new double[] { 1288, 776 }, new double[] { 1330, 762 }, new double[] { 1400, 764 },
            new double[] { 1548, 768 }, new double[] { 1548, 878 }, new double[] { 1400, 882 }, new double[] { 1330, 886 },
            new double[] { 1298, 902 }, new double[] { 1280, 950 }, new double[] { 1290, 1000 }, new double[] { 1280, 1060 },
            new double[] { 1280, 1080 }, new double[] { 1620, 1080 },
        };

        public static readonly PixelRect Bridge = new PixelRect(764, 524, 44, 140);
        public static readonly double[] ShopPos = { 841, 868 };
        public static readonly double[] StartPos = { 786, 462 };

        public static readonly StreetDef[] Streets =
        {
            new StreetDef { Text = "Bridge Street", X = 798, Y = 238 },
            new StreetDef { Text = "Bridge Street", X = 798, Y = 754 },
            new StreetDef { Text = "Clockyard", X = 640, Y = 479 },
            new StreetDef { Text = "Ledger Lane", X = 120, Y = 444 },
            new StreetDef { Text = "Gear Street", X = 1062, Y = 232, Rotate = 90 },
            new StreetDef { Text = "Hearth Lane", X = 512, Y = 889 },
            new StreetDef { Text = "Salt Row", X = 1072, Y = 830 },
            new StreetDef { Text = "Beacon Walk", X = 1536, Y = 858, Align = "end" },
            new StreetDef { Text = "LANTERN RING", X = 598, Y = 203, Align = "middle", Rotate = -19 },
            new StreetDef { Text = "LANTERN RING", X = 900, Y = 986, Align = "middle" },
        };

        public static readonly GateDef[] Gates =
        {
            new GateDef { Id = "B01", Name = "Old Bridge", Place = "L1 - Old Bridge", Link = new[] { Zone.Modern, Zone.Scifi }, Pos = new double[] { 786, 594 }, Badge = new double[] { 836, 560 }, Kind = "timed", Period = 12, Window = 1.5, First = 0 },
            new GateDef { Id = "B03", Name = "The Docks", Place = "L3 - The Docks", Link = new[] { Zone.Modern, Zone.Fantasy }, Pos = new double[] { 1136, 742 }, Badge = new double[] { 1112, 715 }, Kind = "timed", Period = 20, Window = 2, First = 6 },
            new GateDef { Id = "B02", Name = "The Vault", Place = "L4 - The Vault", Link = new[] { Zone.Modern, Zone.Fantasy }, Pos = new double[] { 332, 324 }, Badge = new double[] { 332, 324 }, Kind = "keyed", KeyItem = "keycard" },
            new GateDef { Id = "B05", Name = "Undercroft server hall", Place = "L6 - The Undercroft", Link = new[] { Zone.Modern, Zone.Scifi }, Pos = new double[] { 1140, 996 }, Badge = new double[] { 1140, 996 }, Kind = "keyed", KeyItem = "cipher" },
            new GateDef { Id = "B06", Name = "Docks pier 4", Place = "L3 - The Docks", Link = new[] { Zone.Scifi, Zone.Fantasy }, Pos = new double[] { 1138, 770 }, Badge = new double[] { 1138, 770 }, Kind = "keyed", KeyItem = "rune" },
            new GateDef { Id = "B07", Name = "Market back alley", Place = "L5 - Market Row", Link = new[] { Zone.Modern, Zone.Scifi }, Pos = new double[] { 906, 786 }, Badge = new double[] { 906, 786 }, Kind = "unstable", Ward = "thermal-coat", Hazard = "cold static", HazardZone = Zone.Scifi },
            new GateDef { Id = "B08", Name = "The Glasshouse", Place = "L7 - Glasshouse Green", Link = new[] { Zone.Modern, Zone.Fantasy }, Pos = new double[] { 336, 806 }, Badge = new double[] { 336, 806 }, Kind = "unstable", Ward = "rune-ward", Hazard = "rune heat", HazardZone = Zone.Fantasy },
            new GateDef { Id = "B09", Name = "Undercroft old line", Place = "L6 - The Undercroft", Link = new[] { Zone.Modern, Zone.Fantasy }, Pos = new double[] { 1168, 996 }, Badge = new double[] { 1168, 996 }, Kind = "unstable", Ward = "filter-mask", Hazard = "glass dust", HazardZone = Zone.Modern },
            new GateDef { Id = "B10", Name = "Harbor Light", Place = "L8 - Harbor Light", Link = new[] { Zone.Scifi, Zone.Fantasy }, Pos = new double[] { 1322, 858 }, Badge = new double[] { 1334, 844 }, Kind = "timed", Period = 15, Window = 0.75, First = 9 },
        };

        public static readonly Dictionary<Zone, ZoneNotes> ZoneNotes = new Dictionary<Zone, ZoneNotes>
        {
            { Zone.Modern, new ZoneNotes { Foundry = "ironworks - machine shops", Undercroft = "L6 THE UNDERCROFT - under every district (subway - sewers - old line)" } },
            { Zone.Scifi, new ZoneNotes { Foundry = "reactor yards", Undercroft = "L6 THE UNDERCROFT - under every district (server tunnels - static conduits - dead stations)" } },
            { Zone.Fantasy, new ZoneNotes { Foundry = "forge row", Undercroft = "L6 THE UNDERCROFT - under every district (catacombs - flood drains - sealed vaultways)" } },
        };

        public static GateDef GateById(string id)
        {
            foreach (var g in Gates) if (g.Id == id) return g;
            return null;
        }
    }

    // Main colour fields of each layer palette (planning/10-town-plan.md). The 2D map icon colours stay in the web build.
    public sealed class ZonePalette
    {
        public string Title, Subtitle;
        public string PageBg, PanelBg, PanelBorder;
        public string WaterFill, WaterEdge, WaterMark;
        public double WaterMarkAlpha;
        public string[] DistrictFills;
        public string DistrictStroke, UndercroftStroke, UndercroftText;
        public string RoadCasing, RoadFill;
        public bool RoadGlow;
        public string StreetText, LabelText, SubText, LandmarkText, Halo;
        public string Accent, Accent2, TimedFill, TimedStroke, GateText, ShopFill, ShopText;
        public bool Rain, FixedNight;
        public string SkyTop, SkyBottom, Ground, Fog;
    }

    public static class Palettes
    {
        public static readonly Dictionary<Zone, ZonePalette> All = new Dictionary<Zone, ZonePalette>
        {
            { Zone.Modern, new ZonePalette
                {
                    Title = "GRAYHAVEN", Subtitle = "Modern layer - base map", PageBg = "#fbf8f1", PanelBg = "#f1ece2", PanelBorder = "#d3ccbd",
                    WaterFill = "#a9d0e2", WaterEdge = "#7fa9bd", WaterMark = "#cfe6ef", WaterMarkAlpha = 1,
                    DistrictFills = new[] { "#dcd3c3", "#d7dde3", "#dfcdc2", "#cfe2c4", "#e6dcc8", "#f0dfb4", "#d2dde2", "#e2d9c6" },
                    DistrictStroke = "#b3ab9b", UndercroftStroke = "#6f6a60", UndercroftText = "#4e4a42",
                    RoadCasing = "#c8c0b0", RoadFill = "#fbfaf5", RoadGlow = false,
                    StreetText = "#6b6457", LabelText = "#2b333a", SubText = "#5c6470", LandmarkText = "#232a30", Halo = "#ffffff",
                    Accent = "#2b4a5c", Accent2 = "#1f6f96", TimedFill = "#1f6f96", TimedStroke = "#ffffff", GateText = "#ffffff",
                    ShopFill = "#8a5a2b", ShopText = "#ffffff", Rain = false, FixedNight = false,
                    SkyTop = "#8fa8c2", SkyBottom = "#e9d8b8", Ground = "#7f8a76", Fog = "#cfc5b2",
                } },
            { Zone.Scifi, new ZonePalette
                {
                    Title = "NEON GRID", Subtitle = "Sci-fi layer - neon, rain, dark blue", PageBg = "#050a16", PanelBg = "#0a1528", PanelBorder = "#1c3558",
                    WaterFill = "#0b2a47", WaterEdge = "#1f8fd0", WaterMark = "#2fd0ff", WaterMarkAlpha = 0.55,
                    DistrictFills = new[] { "#11213c", "#12283f", "#1a1c3a", "#0c2a2c", "#16203a", "#1c2040", "#0e2740", "#15223c" },
                    DistrictStroke = "#2f5f8f", UndercroftStroke = "#4b7fae", UndercroftText = "#86bfe6",
                    RoadCasing = "#0a2c50", RoadFill = "#2a9fd4", RoadGlow = true,
                    StreetText = "#9fd8f5", LabelText = "#f2fbff", SubText = "#6fe0ff", LandmarkText = "#ffffff", Halo = "#040e1c",
                    Accent = "#5fe8ff", Accent2 = "#27b6ff", TimedFill = "#27b6ff", TimedStroke = "#eafaff", GateText = "#ffffff",
                    ShopFill = "#a56bff", ShopText = "#ffffff", Rain = true, FixedNight = true,
                    SkyTop = "#040918", SkyBottom = "#0c2b4a", Ground = "#182a44", Fog = "#071426",
                } },
            { Zone.Fantasy, new ZonePalette
                {
                    Title = "MARROWHOLD", Subtitle = "Fantasy layer - green-gold, torches, old stone", PageBg = "#0d120c", PanelBg = "#182015", PanelBorder = "#33412c",
                    WaterFill = "#163b3a", WaterEdge = "#3f7f6a", WaterMark = "#6fbfa0", WaterMarkAlpha = 0.6,
                    DistrictFills = new[] { "#2a2f1f", "#243326", "#332a1c", "#263a24", "#2f2a1e", "#37301c", "#1f3229", "#2c3320" },
                    DistrictStroke = "#5a6a44", UndercroftStroke = "#6b7a4a", UndercroftText = "#b8c48a",
                    RoadCasing = "#3a3320", RoadFill = "#b99b55", RoadGlow = false,
                    StreetText = "#d8c48c", LabelText = "#f7e9b0", SubText = "#c9d68f", LandmarkText = "#fff3cf", Halo = "#0c1109",
                    Accent = "#f0c96a", Accent2 = "#e0a83a", TimedFill = "#e0a83a", TimedStroke = "#fff6da", GateText = "#1a160e",
                    ShopFill = "#9fdf80", ShopText = "#10200c", Rain = false, FixedNight = false,
                    SkyTop = "#2b3a26", SkyBottom = "#b6a36a", Ground = "#4c5a3a", Fog = "#9aa27a",
                } },
        };
    }
}
