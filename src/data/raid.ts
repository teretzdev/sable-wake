// Raid basis data (planning/23-raid-basis.md, planning/27-raid-slice-handoff.md).
// First-test values and the greybox depot map shapes live here. Engine-free.
// Map space: metres. x is east, z is south, centred on (0, 0). The map is 120 x 120 m.

export type MoveMode = 'foot' | 'mecha';

export const RAID_PROPS = {
  // Players and teams
  playersFirstTest: 4,
  playersLater: 8,
  humansPerSession: 6, // two teams of 3 (decision row 40)
  guestsMaxPerSession: 5, // owner + 5 others
  teamsPerSession: 2,
  teamSize: 3,
  friendlyFireOptional: true, // host sets it on or off for the session (decision row 41)
  friendlyFireInsideTeamDefault: false,
  friendlyFireBetweenTeamsDefault: true,
  mechLimitFirstTest: 1,
  mechLimitAt8Players: 2,
  spawnProtectionSeconds: 10,
  disconnectedGraceSeconds: 60,

  // Raid timing (seconds)
  raidSecondsFirstTest: 5 * 60,
  raidSecondsLater: [12 * 60, 15 * 60] as [number, number],
  heavyExitOpensAtSeconds: 2 * 60,
  stormClosesHeavyExitBeforeEndSeconds: 60,
  crawlerClosesAfterOwnerLeavesSeconds: 60,
  deathBodyStaysSeconds: 60,

  // Interactions (seconds)
  pickupSeconds: 1,
  wideGateSeconds: 3,
  startOldMechaSeconds: 30,
  boardMechaSeconds: 2,
  callSmallExitSeconds: 10,
  callHeavyExitSeconds: 25,
  revivePartnerSeconds: 15,

  // Bags
  bagSmallOnFoot: 10,
  bagHeavyInMecha: 4,

  // Map
  mapSizeMeters: 120,
  maxSightLineMeters: 40,
  spawnMinDistanceMeters: 15,
  commonLootBoxes: 60,
  rareLootBoxes: 12,
  heavyLootSpots: 8,
  fuelCells: 3,
  oldMechas: 1,
  enemyAi: 24,
  enemyAiActiveAtOnce: 12,
  smallExits: 2,
  heavyExits: 1,
  spawnPointsFoot: 6,
  spawnPointsMecha: 2,

  // Raid slice guess values (first test)
  footSpeed: 6.5, // m/s
  mechaSpeed: 3.2, // m/s
  footRadius: 0.45, // m
  mechaRadius: 1.5, // m
  lootPickupRadius: 2.4,
  boardMechaRadius: 4.2,
  oldMechaRadius: 4.6,
  smallExitCallRadius: 2.8,
  heavyExitCallRadius: 5.5,
} as const;

export type RaidProps = typeof RAID_PROPS;

export const RAID_HALF = RAID_PROPS.mapSizeMeters / 2;

// ----- Map shapes (plain data) -----

export interface RaidRect {
  x: number;
  z: number;
  w: number; // full extent along x
  d: number; // full extent along z
}

export interface RaidWall {
  x1: number;
  z1: number;
  x2: number;
  z2: number;
  h?: number; // default 5 for depot, 3.2 for rooms
  t?: number; // thickness, default 0.8 depot / 0.6 rooms
  tone?: 'depot' | 'room';
}

// A small doorway cut into a wall. Foot can pass; the mecha cannot.
export interface RaidDoor {
  x: number;
  z: number;
  along: 'x' | 'z'; // wall direction ('z' = wall runs north-south)
  width: number;
  h?: number;
  tone?: 'depot' | 'room';
}

// A wide gate: 2 pillars + top bar. Open to both modes (no blocker).
export interface RaidGate {
  x: number;
  z: number;
  along: 'x' | 'z';
  width: number;
  h?: number;
}

// A low vent tunnel along z at x. Foot only.
export interface RaidVent {
  x: number;
  z1: number;
  z2: number;
}

export type CoverKind = 'crates' | 'tank' | 'pipe' | 'brokenWall' | 'tower' | 'mechaDummy' | 'ramp' | 'catwalk';

export interface RaidCover {
  kind: CoverKind;
  x: number;
  z: number;
  rot?: number; // radians about y
  w?: number;
  d?: number;
  h?: number;
}

// The 12-piece kit: wall, wall with door, wide gate, ramp, catwalk, pipe, tank,
// crate stack, broken wall, vent, mecha dummy, tower.

// ===== Zones =====
// Order matters for raidZoneAt: first match wins. Outer yard is the fallback.
export type RaidZoneId = 'outer' | 'yard' | 'hangars' | 'rooms' | 'reactor' | 'oldbay' | 'vent';

export interface RaidZoneDef {
  id: RaidZoneId;
  name: string;
  rect?: RaidRect;
  footOnly?: boolean;
}

export const RAID_ZONES: RaidZoneDef[] = [
  { id: 'vent', name: 'Vent tunnel', footOnly: true, rect: { x: 26.1, z: -37, w: 6, d: 16 } },
  { id: 'rooms', name: 'Small rooms', footOnly: true, rect: { x: -28, z: 29, w: 20, d: 14 } },
  { id: 'reactor', name: 'Reactor room', rect: { x: 27, z: 23, w: 22, d: 26 } },
  { id: 'oldbay', name: 'Old mech bay', rect: { x: 28, z: -22, w: 20, d: 28 } },
  { id: 'hangars', name: 'Hangar row', rect: { x: -28, z: -7, w: 20, d: 58 } },
  { id: 'yard', name: 'Central yard', rect: { x: 0, z: 0, w: 76, d: 72 } },
  { id: 'outer', name: 'Outer yard' },
];

// ===== Walls =====
// Compound: x -38..38, z -36..36. Gaps are where the wide gates and the vent sit.
const DEPOT_H = 5;
const ROOM_H = 3.2;

export const RAID_WALLS: RaidWall[] = [
  // North wall, with the vent gap at x 24.65..27.55
  { x1: -38, z1: -36, x2: 24.65, z2: -36 },
  { x1: 27.55, z1: -36, x2: 38, z2: -36 },
  // South wall, with the south gate gap at x -3.5..3.5
  { x1: -38, z1: 36, x2: -3.5, z2: 36 },
  { x1: 3.5, z1: 36, x2: 38, z2: 36 },
  // West wall, with the west gate gap at z -9..-3
  { x1: -38, z1: -36, x2: -38, z2: -9 },
  { x1: -38, z1: -3, x2: -38, z2: 36 },
  // East wall
  { x1: 38, z1: -36, x2: 38, z2: 36 },

  // Hangar dividers and south wall of hangar 3
  { x1: -38, z1: -16, x2: -18, z2: -16 },
  { x1: -38, z1: 4, x2: -18, z2: 4 },
  { x1: -38, z1: 22, x2: -18, z2: 22 },
  // Hangar row / yard divider at x = -18, gate gaps z -28..-24, -9..-3, 10..14
  { x1: -18, z1: -36, x2: -18, z2: -28 },
  { x1: -18, z1: -24, x2: -18, z2: -9 },
  { x1: -18, z1: -3, x2: -18, z2: 10 },
  { x1: -18, z1: 14, x2: -18, z2: 22 },

  // Old mech bay: west wall at x = 18 (gate gap z -24..-20) and south wall at z = -8
  { x1: 18, z1: -36, x2: 18, z2: -24 },
  { x1: 18, z1: -20, x2: 18, z2: -8 },
  { x1: 18, z1: -8, x2: 38, z2: -8 },

  // Reactor room: west wall at x = 16 (gate gap z 21..25) and north wall at z = 10
  { x1: 16, z1: 10, x2: 16, z2: 21 },
  { x1: 16, z1: 25, x2: 16, z2: 36 },
  { x1: 16, z1: 10, x2: 38, z2: 10 },

  // Small room A: x -36..-29, z 24..31. Door gap on the east wall at z 26.5..28.5.
  { x1: -36, z1: 24, x2: -29, z2: 24, tone: 'room' },
  { x1: -36, z1: 31, x2: -29, z2: 31, tone: 'room' },
  { x1: -36, z1: 24, x2: -36, z2: 31, tone: 'room' },
  { x1: -29, z1: 24, x2: -29, z2: 26.5, tone: 'room' },
  { x1: -29, z1: 28.5, x2: -29, z2: 31, tone: 'room' },
  // Small room B: x -26..-19, z 25..32. Door gap on the east wall at z 27..29.
  { x1: -26, z1: 25, x2: -19, z2: 25, tone: 'room' },
  { x1: -26, z1: 32, x2: -19, z2: 32, tone: 'room' },
  { x1: -26, z1: 25, x2: -26, z2: 32, tone: 'room' },
  { x1: -19, z1: 25, x2: -19, z2: 27, tone: 'room' },
  { x1: -19, z1: 29, x2: -19, z2: 32, tone: 'room' },
];

export const RAID_DOORS: RaidDoor[] = [
  { x: -29, z: 27.5, along: 'z', width: 2.0, h: ROOM_H, tone: 'room' },
  { x: -19, z: 28, along: 'z', width: 2.0, h: ROOM_H, tone: 'room' },
];

export const RAID_GATES: RaidGate[] = [
  { x: 0, z: 36, along: 'x', width: 7, h: DEPOT_H }, // south gate: open yard route
  { x: -38, z: -6, along: 'z', width: 6, h: DEPOT_H }, // west gate: into hangar bay 2
  { x: -18, z: -26, along: 'z', width: 4, h: DEPOT_H }, // hangar bay 1
  { x: -18, z: -6, along: 'z', width: 6, h: DEPOT_H }, // hangar bay 2
  { x: -18, z: 12, along: 'z', width: 4, h: DEPOT_H }, // hangar bay 3
  { x: 18, z: -22, along: 'z', width: 4, h: DEPOT_H }, // old mech bay
  { x: 16, z: 23, along: 'z', width: 4, h: DEPOT_H }, // reactor room
];

export const RAID_VENTS: RaidVent[] = [{ x: 26.1, z1: -45, z2: -29 }];

export const RAID_REACTOR = { x: 27, z: 23 };

// The old mecha faces west, toward the bay gate at x = 18.
export const RAID_OLD_MECHA = { x: 29, z: -22, rot: -Math.PI / 2 };

export const RAID_COVER: RaidCover[] = [
  // ===== Outer yard: landmarks (towers), cover near spawns, tanks, broken walls, pipes =====
  { kind: 'tower', x: -54, z: -52 },
  { kind: 'tower', x: 54, z: -52 },
  { kind: 'tower', x: -54, z: 46 },
  { kind: 'tower', x: 54, z: 46 },
  { kind: 'crates', x: 14, z: -48, rot: 0.2 },
  { kind: 'crates', x: 18.5, z: -47.5, rot: -0.3 },
  { kind: 'crates', x: -48, z: -44, rot: 0.15 },
  { kind: 'crates', x: -14, z: -48, rot: -0.2 },
  { kind: 'crates', x: 47.5, z: -44, rot: 0.25 },
  { kind: 'crates', x: 48, z: 24, rot: -0.15 },
  { kind: 'crates', x: -48, z: 24, rot: 0.3 },
  { kind: 'crates', x: 12, z: -52, rot: 0.1 },
  { kind: 'brokenWall', x: -34, z: -48, rot: 0.3 },
  { kind: 'brokenWall', x: 30, z: -42, rot: -0.4 },
  { kind: 'brokenWall', x: -36, z: 40, rot: 0.25 },
  { kind: 'brokenWall', x: 36, z: 44, rot: 0.2 },
  { kind: 'tank', x: -44, z: -30 },
  { kind: 'tank', x: 44, z: -28 },
  { kind: 'tank', x: -24, z: -44 },
  { kind: 'tank', x: 21, z: -42 },
  { kind: 'tank', x: 43, z: 8 },
  { kind: 'tank', x: -44, z: 16 },
  { kind: 'pipe', x: 44, z: -12, w: 8 },
  { kind: 'pipe', x: -44, z: -16, w: 8 },
  { kind: 'pipe', x: 10, z: 44, w: 8 },

  // ===== Central yard =====
  { kind: 'tank', x: -10, z: 20 },
  { kind: 'tank', x: 8, z: -6, rot: Math.PI / 2 },
  { kind: 'crates', x: -10, z: 4, rot: 0.2 },
  { kind: 'crates', x: 6, z: 26, rot: -0.25 },
  { kind: 'crates', x: -13, z: -18, rot: 0.1 },
  { kind: 'crates', x: 10, z: 14, rot: 0.3 },
  { kind: 'crates', x: -4, z: -32, rot: -0.15 },
  { kind: 'brokenWall', x: 12, z: -14, rot: 0.4 },
  { kind: 'brokenWall', x: -12, z: 28, rot: -0.3 },
  { kind: 'brokenWall', x: 3, z: -24, rot: 0.1 },
  { kind: 'pipe', x: -7, z: 17, w: 7 },
  { kind: 'catwalk', x: 27, z: -6.6, w: 12, d: 2.4, h: 3.6 }, // visual only (no vertical movement)
  { kind: 'ramp', x: 20.5, z: -5.2, w: 4.4, d: 2.4 },

  // ===== Hangar row =====
  { kind: 'mechaDummy', x: -31, z: -31, rot: 0.3 },
  { kind: 'mechaDummy', x: -33, z: -12, rot: -0.2 },
  { kind: 'mechaDummy', x: -32, z: 18, rot: 0.15 },
  { kind: 'crates', x: -27, z: -19, rot: 0.2 },
  { kind: 'crates', x: -25, z: 0, rot: -0.1 },
  { kind: 'crates', x: -24, z: 19, rot: 0.25 },
  { kind: 'tank', x: -34, z: -24 },
  { kind: 'tank', x: -33, z: -1 },
  { kind: 'tank', x: -34, z: 7 },

  // ===== Old mech bay =====
  { kind: 'crates', x: 22, z: -32, rot: 0.2 },
  { kind: 'crates', x: 35, z: -30, rot: -0.2 },
  { kind: 'tank', x: 33, z: -14 },

  // ===== Reactor room =====
  { kind: 'tank', x: 34, z: 13.5 },
  { kind: 'crates', x: 20, z: 12.5, rot: 0.15 },
  { kind: 'crates', x: 35, z: 31, rot: -0.2 },
  { kind: 'pipe', x: 26, z: 33.5, w: 7 },

  // ===== Small rooms =====
  { kind: 'crates', x: -33, z: 26, rot: 0.2 },
  { kind: 'crates', x: -23, z: 30.5, rot: -0.15 },
];

// ===== Exits, spawns =====

export type RaidExitId = 'small1' | 'small2' | 'heavy';

export interface RaidExitDef {
  id: RaidExitId;
  kind: 'small' | 'heavy';
  name: string;
  x: number;
  z: number;
  rot?: number; // radians about y (look only)
}

export const RAID_EXITS: RaidExitDef[] = [
  { id: 'small1', kind: 'small', name: 'Small exit west', x: -46, z: 52 },
  { id: 'small2', kind: 'small', name: 'Small exit east', x: 46, z: 52 },
  { id: 'heavy', kind: 'heavy', name: 'Heavy exit (crane)', x: 0, z: 50 },
];

export interface RaidPoint {
  x: number;
  z: number;
}

// Foot spawns: [0] is the default test start.
export const RAID_SPAWNS_FOOT: RaidPoint[] = [
  { x: 16, z: -50 },
  { x: -50, z: -46 },
  { x: -16, z: -50 },
  { x: 50, z: -46 },
  { x: 50, z: 26 },
  { x: -50, z: 26 },
];

// Mecha spawns: [0] is the default test start.
export const RAID_SPAWNS_MECHA: RaidPoint[] = [
  { x: 34, z: 48 },
  { x: -34, z: 48 },
];

// ===== Collision =====

function wallRect(w: RaidWall): RaidRect {
  const t = w.t ?? (w.tone === 'room' ? 0.6 : 0.8);
  const horizontal = w.z1 === w.z2;
  return {
    x: (w.x1 + w.x2) / 2,
    z: (w.z1 + w.z2) / 2,
    w: horizontal ? Math.abs(w.x2 - w.x1) : t,
    d: horizontal ? t : Math.abs(w.z2 - w.z1),
  };
}

const COVER_SIZE: Record<Exclude<CoverKind, 'catwalk'>, { w: number; d: number }> = {
  crates: { w: 2.0, d: 1.8 },
  tank: { w: 4.2, d: 2.4 },
  pipe: { w: 6.0, d: 1.0 },
  brokenWall: { w: 3.0, d: 1.2 },
  tower: { w: 3.4, d: 3.4 },
  mechaDummy: { w: 3.4, d: 3.4 },
  ramp: { w: 4.4, d: 2.4 },
};

function coverRect(c: RaidCover): RaidRect | null {
  if (c.kind === 'catwalk') return null; // elevated deck: walk under it
  const base = COVER_SIZE[c.kind];
  const w = c.w ?? base.w;
  const d = c.d ?? base.d;
  const rot = c.rot ?? 0;
  const cos = Math.abs(Math.cos(rot));
  const sin = Math.abs(Math.sin(rot));
  return { x: c.x, z: c.z, w: w * cos + d * sin, d: w * sin + d * cos };
}

// Blockers for both modes: walls, cover, reactor core, old mecha dummy, vent sides.
export const RAID_BLOCKERS: RaidRect[] = [
  ...RAID_WALLS.map(wallRect),
  ...RAID_COVER.map(coverRect).filter((r): r is RaidRect => r !== null),
  { x: RAID_REACTOR.x, z: RAID_REACTOR.z, w: 3.4, d: 3.4 },
  { x: RAID_OLD_MECHA.x, z: RAID_OLD_MECHA.z, w: 3.4, d: 3.4 },
  ...RAID_VENTS.flatMap((v): RaidRect[] => {
    const len = Math.abs(v.z2 - v.z1);
    const zc = (v.z1 + v.z2) / 2;
    return [
      { x: v.x - 1.2, z: zc, w: 0.5, d: len },
      { x: v.x + 1.2, z: zc, w: 0.5, d: len },
    ];
  }),
];

// Blockers for the mecha only: small doorways and the vent tunnel.
export const RAID_MECHA_ONLY: RaidRect[] = [
  ...RAID_DOORS.map(
    (d): RaidRect =>
      d.along === 'x' ? { x: d.x, z: d.z, w: d.width, d: 2.0 } : { x: d.x, z: d.z, w: 2.0, d: d.width },
  ),
  ...RAID_VENTS.map((v): RaidRect => ({
    x: v.x,
    z: (v.z1 + v.z2) / 2,
    w: 4.4,
    d: Math.abs(v.z2 - v.z1) + 1.0,
  })),
];

function hitsRect(x: number, z: number, r: number, b: RaidRect): boolean {
  return x > b.x - b.w / 2 - r && x < b.x + b.w / 2 + r && z > b.z - b.d / 2 - r && z < b.z + b.d / 2 + r;
}

// True when a body of radius r at (x, z) is inside a wall, cover or the map edge.
export function raidBlocked(x: number, z: number, r: number, mode: MoveMode): boolean {
  if (Math.abs(x) > RAID_HALF - 0.5 - r || Math.abs(z) > RAID_HALF - 0.5 - r) return true;
  for (const b of RAID_BLOCKERS) if (hitsRect(x, z, r, b)) return true;
  if (mode === 'mecha') for (const b of RAID_MECHA_ONLY) if (hitsRect(x, z, r, b)) return true;
  return false;
}

export function raidZoneAt(x: number, z: number): RaidZoneDef {
  for (const zn of RAID_ZONES) {
    const rc = zn.rect;
    if (!rc) continue;
    if (x >= rc.x - rc.w / 2 && x <= rc.x + rc.w / 2 && z >= rc.z - rc.d / 2 && z <= rc.z + rc.d / 2) return zn;
  }
  return RAID_ZONES[RAID_ZONES.length - 1];
}

// ===== Loot =====

export type LootKind = 'common' | 'rare' | 'heavy' | 'fuel';
export type LootBag = 'small' | 'heavy';

export const LOOT_META: Record<LootKind, { name: string; bag: LootBag; color: string }> = {
  common: { name: 'Common part', bag: 'small', color: '#ffd23f' },
  rare: { name: 'Rare part', bag: 'small', color: '#ff8a2a' },
  heavy: { name: 'Heavy part', bag: 'heavy', color: '#c96a1e' },
  fuel: { name: 'Fuel cell', bag: 'heavy', color: '#ffffff' },
};

export interface RaidLootSpot {
  id: string;
  kind: LootKind;
  x: number;
  z: number;
}

function mulberry32(seed: number): () => number {
  let a = seed >>> 0;
  return () => {
    a |= 0;
    a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

const LOOT_RECTS: Record<string, RaidRect> = {
  outer: { x: 0, z: 0, w: 116, d: 116 },
  yard: { x: 0, z: 0, w: 35, d: 70 },
  hangar1: { x: -28, z: -26, w: 17, d: 18 },
  hangar2: { x: -28, z: -6, w: 17, d: 19 },
  hangar3: { x: -28, z: 13, w: 17, d: 16 },
  rooms: { x: -27, z: 28.5, w: 16, d: 9 },
  oldbay: { x: 28, z: -22, w: 17, d: 25 },
  reactor: { x: 27, z: 23, w: 19, d: 24 },
  vent: { x: 26.1, z: -37, w: 1.0, d: 13 },
};

interface LootPlanEntry {
  area: string;
  kind: LootKind;
  count: number;
  r?: number; // sampling clearance radius (default 0.9)
  ring?: { x: number; z: number; rMin: number; rMax: number };
}

// Totals: common 60, rare 12, heavy 8, fuel 3.
export const LOOT_PLAN: LootPlanEntry[] = [
  { area: 'outer', kind: 'common', count: 20 },
  { area: 'yard', kind: 'common', count: 14 },
  { area: 'yard', kind: 'heavy', count: 2 },
  { area: 'hangar1', kind: 'common', count: 3 },
  { area: 'hangar1', kind: 'rare', count: 2 },
  { area: 'hangar1', kind: 'heavy', count: 1 },
  { area: 'hangar2', kind: 'common', count: 3 },
  { area: 'hangar2', kind: 'rare', count: 2 },
  { area: 'hangar2', kind: 'heavy', count: 1 },
  { area: 'hangar3', kind: 'common', count: 3 },
  { area: 'hangar3', kind: 'rare', count: 2 },
  { area: 'hangar3', kind: 'heavy', count: 1 },
  { area: 'rooms', kind: 'common', count: 6 },
  { area: 'rooms', kind: 'rare', count: 1 },
  { area: 'oldbay', kind: 'common', count: 6 },
  { area: 'oldbay', kind: 'rare', count: 2 },
  { area: 'reactor', kind: 'common', count: 3 },
  { area: 'reactor', kind: 'rare', count: 3 },
  { area: 'reactor', kind: 'heavy', count: 3 },
  {
    area: 'reactor',
    kind: 'fuel',
    count: 3,
    ring: { x: RAID_REACTOR.x, z: RAID_REACTOR.z, rMin: 4.8, rMax: 8 },
  },
  { area: 'vent', kind: 'common', count: 2, r: 0.5 },
];

const LOOT_SPACING = 2.4;

function lootSpotOk(area: string, x: number, z: number, r: number, placed: RaidLootSpot[]): boolean {
  if (Math.abs(x) > 57 || Math.abs(z) > 57) return false;
  if (area === 'outer') {
    if (Math.abs(x) < 39.8 && Math.abs(z) < 37.8) return false; // inside the compound
    if (RAID_SPAWNS_FOOT.some((s) => Math.hypot(s.x - x, s.z - z) < 6)) return false;
    if (RAID_SPAWNS_MECHA.some((s) => Math.hypot(s.x - x, s.z - z) < 8)) return false;
    if (RAID_EXITS.some((e) => Math.hypot(e.x - x, e.z - z) < 5.5)) return false;
  }
  if (raidBlocked(x, z, r, 'foot')) return false;
  if (Math.hypot(x - RAID_OLD_MECHA.x, z - RAID_OLD_MECHA.z) < 3.6) return false;
  if (placed.some((o) => Math.hypot(o.x - x, o.z - z) < LOOT_SPACING)) return false;
  return true;
}

function generateLoot(): RaidLootSpot[] {
  const rnd = mulberry32(20261224);
  const out: RaidLootSpot[] = [];
  let n = 0;
  for (const plan of LOOT_PLAN) {
    const rect = LOOT_RECTS[plan.area];
    const r = plan.r ?? 0.9;
    let placed = 0;
    for (let guard = 0; guard < 8000 && placed < plan.count; guard++) {
      let x: number;
      let z: number;
      if (plan.ring) {
        const a = rnd() * Math.PI * 2;
        const rr = plan.ring.rMin + rnd() * (plan.ring.rMax - plan.ring.rMin);
        x = plan.ring.x + Math.cos(a) * rr;
        z = plan.ring.z + Math.sin(a) * rr;
      } else {
        x = rect.x - rect.w / 2 + rnd() * rect.w;
        z = rect.z - rect.d / 2 + rnd() * rect.d;
      }
      if (!lootSpotOk(plan.area, x, z, r, out)) continue;
      out.push({
        id: `loot-${++n}`,
        kind: plan.kind,
        x: Math.round(x * 100) / 100,
        z: Math.round(z * 100) / 100,
      });
      placed++;
    }
  }
  return out;
}

export const RAID_LOOT: RaidLootSpot[] = generateLoot();
