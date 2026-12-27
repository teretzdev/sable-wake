// Shared raid types. Port of src/data/raid.ts and src/game/raid.ts shapes. Engine-free.

using System.Collections.Generic;

namespace Breachline.Core
{
    public enum MoveMode { Foot, Mecha }
    public enum RaidPhase { Active, Escaped, Lost }
    public enum MechaKind { None, Brought, Old }
    public enum ParkedMechaKind { Brought, Old }
    public enum HeavyExitState { Closed, Open, Storm }
    public enum LootKind { Common, Rare, Heavy, Fuel }
    public enum RaidGoalId { Rare, Heavy, Fuel, Old, Extract }
    public enum RaidAiSize { Small, Big }
    public enum RaidAiState { Patrol, Investigate, Chase, Wait, Return }
    public enum RaidNoiseKind { Pickup, Board, SmallExit, HeavyExit, StartOld, MechaMove }
    public enum RaidActionKind { Pickup, StartOld, BoardOld, BoardParked, Leave, SmallExit, HeavyExit }
    public enum RaidZoneId { Vent, Rooms, Reactor, OldBay, Hangars, Yard, Outer }
    public enum WallTone { Depot, Room }
    public enum CoverKind { Crates, Tank, Pipe, BrokenWall, Dummy, Tower, Catwalk, Ramp }
    public enum RaidExitKind { Small, Heavy }
    public enum RaidLostReason { None, Timer, Caught }

    public struct Vec2
    {
        public double X;
        public double Z;
        public Vec2(double x, double z) { X = x; Z = z; }
    }

    public struct Rect
    {
        public double X1, Z1, X2, Z2;
        public Rect(double x1, double z1, double x2, double z2) { X1 = x1; Z1 = z1; X2 = x2; Z2 = z2; }
    }

    public sealed class RaidWallDef
    {
        public double X1, Z1, X2, Z2, H;
        public WallTone Tone;
    }

    public sealed class RaidDoorDef
    {
        public double X, Z, Width;
        public string Along; // "x" or "z"
        public WallTone Tone;
    }

    public sealed class RaidGateDef
    {
        public double X, Z, Width;
        public string Along; // "x" or "z"
    }

    public sealed class RaidVentDef
    {
        public double X, Z1, Z2;
    }

    public sealed class RaidCoverDef
    {
        public CoverKind Kind;
        public double X, Z, Rot, W, D, H;
    }

    public sealed class RaidZoneDef
    {
        public RaidZoneId Id;
        public string Name;
        public Rect[] Rects;
    }

    public sealed class RaidExitDef
    {
        public string Id; // small1 | small2 | heavy
        public RaidExitKind Kind;
        public string Name;
        public double X, Z;
    }

    public sealed class RaidSpawnDef
    {
        public double X, Z;
    }

    public sealed class LootMeta
    {
        public string Name;
        public bool HeavyBag;
        public string Colour;
    }

    public sealed class RaidLootDef
    {
        public string Id;
        public LootKind Kind;
        public double X, Z;
    }

    public sealed class RaidAiSpawnDef
    {
        public string Id;
        public RaidAiSize Size;
        public RaidZoneId Zone;
        public double X, Z;
        public Vec2[] Route;
    }

    public sealed class RaidGoalDef
    {
        public RaidGoalId Id;
        public string Key;
        public string Name;
        public string Desc;
    }

    public sealed class RaidBlocker
    {
        public double X, Z, Hw, Hd, Rot;
        public double H; // top height in meters (for the camera test)
        public bool MechaOnly;
        public string Id;
    }

    public sealed class RaidAiUnit
    {
        public string Id;
        public RaidAiSize Size;
        public double X, Z;
        public Vec2 Home;
        public Vec2[] Route;
        public int Wp;
        public RaidAiState State;
        public double? TargetX, TargetZ;
        public double WaitLeft;
        public double ChaseLost;
        public double Stuck;
        public double Facing;
        public bool Active;
    }

    public sealed class RaidNoise
    {
        public int Id;
        public double X, Z, Radius, Ttl, MaxTtl;
        public RaidNoiseKind Kind;
    }

    public sealed class ParkedMecha
    {
        public double X, Z, Rot;
        public ParkedMechaKind Kind;
    }

    public sealed class RaidResult
    {
        public List<LootKind> KeptSmall = new List<LootKind>();
        public List<LootKind> KeptHeavy = new List<LootKind>();
        public MechaKind Mecha;
    }

    public sealed class RaidState
    {
        public double Time;
        public RaidPhase Phase = RaidPhase.Active;
        public MoveMode StartMode;
        public MoveMode Mode;
        public MechaKind MechaKind;
        public RaidGoalId Goal;
        public List<LootKind> Small = new List<LootKind>();
        public List<LootKind> Heavy = new List<LootKind>();
        public HashSet<string> Taken = new HashSet<string>();
        public bool OldStarted;
        public bool OldBoarded;
        public ParkedMecha Parked;
        public string CallExitId;
        public double CallProgress;
        public RaidResult Result;
        public RaidLostReason LostReason;
        public RaidAiSize? CaughtBy;
        public string CatchWarningId;
        public double CatchWarningElapsed;
        public double SpawnProtection;
        public List<RaidAiUnit> Ai = new List<RaidAiUnit>();
        public List<RaidNoise> Noises = new List<RaidNoise>();
        public int NoiseSeq;
        public double MechaNoiseClock;
        public double CallNoiseClock;
    }

    public sealed class RaidTickContext
    {
        public double X, Z;
        public bool Moving;
    }

    public sealed class RaidAction
    {
        public RaidActionKind Kind;
        public string Key;
        public string Label;
        public double Seconds;
        public string TargetId;
        public string Blocked;
    }
}
