// Raid basis defaults (planning/23-raid-basis.md, from the Mecha Depot chat).
// First-test values live here, in one plain config object. Engine-free.
// Map shapes, zones, spawns, exits and loot for the first greybox depot map (planning/27-raid-slice-handoff.md).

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

  // Noise and enemy AI (step 3; first-test guesses)
  aiSmallRadius: 0.45,
  aiBigRadius: 1.2,
  aiSmallPatrolSpeed: 1.9,
  aiBigPatrolSpeed: 1.35,
  aiSmallChaseSpeed: 4.7,
  aiBigChaseSpeed: 3.45,
  aiSmallChaseSpeedMecha: 2.4, // guess: a scout cannot keep up with a 3.2 m/s mecha
  aiBigChaseSpeedMecha: 2.0, // guess
  aiSightFootMeters: 12,
  aiSightMechaMeters: 15,
  aiCatchRadiusFoot: 1.15,
  aiCatchRadiusMecha: 2.1,
  aiChaseLoseSeconds: 3.5,
  aiWaitSeconds: 2.4,
  aiBigWaitSeconds: 4.5,
  noisePickup: 5,
  noiseBoard: 5,
  noiseSmallExit: 6,
  noiseHeavyExit: 22,
  noiseStartOld: 34,
  noiseMechaMove: 14,
  noiseLifeSeconds: 1.5,
  noiseCallPulseSeconds: 4,
  smallExits: 2,
  heavyExits: 1,
  spawnPointsFoot: 6,
  spawnPointsMecha: 2,

  // Movement and reach (first-test guesses)
  footSpeed: 6.5,
  mechaSpeed: 3.2,
  footRadius: 0.45,
  mechaRadius: 1.5,
  lootPickupRadius: 2.4,
  boardMechaRadius: 4.2,
  oldMechaRadius: 4.6,
  smallExitCallRadius: 2.8,
  heavyExitCallRadius: 5.5,
} as const;

export type RaidProps = typeof RAID_PROPS;

// ----- Shapes -----

export interface Rect {
  x1: number;
  z1: number;
  x2: number;
  z2: number;
}

export type WallTone = 'depot' | 'room';

export interface RaidWallDef extends Rect {
  h: number;
  tone: WallTone;
}

export interface RaidDoorDef {
  x: number;
  z: number;
  along: 'x' | 'z'; // direction the wall runs
  width: number;
  tone: WallTone;
}

export interface RaidGateDef {
  x: number;
  z: number;
  along: 'x' | 'z';
  width: number;
}

export interface RaidVentDef {
  x: number; // centre line
  z1: number;
  z2: number;
}

export type CoverKind = 'crates' | 'tank' | 'pipe' | 'brokenwall' | 'dummy' | 'tower' | 'catwalk' | 'ramp';

export interface RaidCoverDef {
  kind: CoverKind;
  x: number;
  z: number;
  rot: number;
  w: number;
  d: number;
  h: number;
}

export type RaidZoneId = 'vent' | 'rooms' | 'reactor' | 'oldbay' | 'hangars' | 'yard' | 'outer';

export interface RaidZoneDef {
  id: RaidZoneId;
  name: string;
  rects: Rect[];
}

export interface RaidExitDef {
  id: 'small1' | 'small2' | 'heavy';
  kind: 'small' | 'heavy';
  name: string;
  x: number;
  z: number;
}

export interface RaidSpawnDef {
  x: number;
  z: number;
}

export type LootKind = 'common' | 'rare' | 'heavy' | 'fuel';
export type LootBag = 'small' | 'heavy';

export interface LootMeta {
  name: string;
  bag: LootBag;
  colour: string;
}

export interface RaidLootDef {
  id: string;
  kind: LootKind;
  x: number;
  z: number;
}

export type RaidAiSize = 'small' | 'big';
export type RaidAiState = 'patrol' | 'investigate' | 'chase' | 'wait' | 'return';

export interface RaidAiSpawnDef {
  id: string;
  size: RaidAiSize;
  zone: RaidZoneId;
  x: number;
  z: number;
  route: RaidSpawnDef[];
}

export type RaidNoiseKind = 'pickup' | 'board' | 'smallExit' | 'heavyExit' | 'startOld' | 'mechaMove';

export interface RaidGoalDef {
  id: RaidGoalId;
  name: string;
  desc: string;
}

export type RaidGoalId = 'rare' | 'heavy' | 'fuel' | 'old' | 'extract';

export const RAID_GOALS: RaidGoalDef[] = [
  { id: 'rare', name: 'Find 2 rare parts', desc: 'Bring 2 rare parts out of the depot.' },
  { id: 'heavy', name: 'Haul 2 heavy items', desc: 'Bring 2 heavy parts or fuel cells out in a mecha.' },
  { id: 'fuel', name: 'Take 1 fuel cell', desc: 'Pull a fuel cell from the reactor and extract with it.' },
  { id: 'old', name: 'Take the old mecha', desc: 'Start the old mecha in the old bay, board it and extract.' },
  { id: 'extract', name: 'Extract with any loot', desc: 'Get out with at least one loot item.' },
];

// ----- Walls (metres, x east, z south, map −60..60; compound x −38..38, z −36..36) -----

const wall = (x1: number, z1: number, x2: number, z2: number, tone: WallTone = 'depot', h = tone === 'room' ? 3.2 : 5): RaidWallDef => ({
  x1,
  z1,
  x2,
  z2,
  h,
  tone,
});

export const RAID_WALLS: RaidWallDef[] = [
  // Outer compound walls (gaps: north vent x 24.9..27.3, south gate x −3.5..3.5, west gate z −9..−3)
  wall(-38, -36, 24.9, -36),
  wall(27.3, -36, 38, -36),
  wall(-38, 36, -3.5, 36),
  wall(3.5, 36, 38, 36),
  wall(-38, -36, -38, -9),
  wall(-38, -3, -38, 36),
  wall(38, -36, 38, 36),

  // Hangar row divider on x −18 (gates at z −26, −6, 12) and the hangar south wall
  wall(-18, -36, -18, -29),
  wall(-18, -23, -18, -9),
  wall(-18, -3, -18, 9),
  wall(-18, 15, -18, 22),
  wall(-38, 22, -18, 22),
  // Bays split at z −16 and z 4
  wall(-38, -16, -18, -16),
  wall(-38, 4, -18, 4),

  // Old mech bay: x 18..38, z −36..−8 (wide gate at z −22..? opening z −24..−20)
  wall(18, -36, 18, -24),
  wall(18, -20, 18, -8),
  wall(18, -8, 38, -8),

  // Reactor room: x 16..38, z 10..36 (wide gate opening z 21..25)
  wall(16, 10, 16, 21),
  wall(16, 25, 16, 36),
  wall(16, 10, 38, 10),

  // Small room A: x −36..−29, z 24..31 (doorway on x −29, z 26.5..28.5)
  wall(-36, 24, -29, 24, 'room'),
  wall(-36, 31, -29, 31, 'room'),
  wall(-36, 24, -36, 31, 'room'),
  wall(-29, 24, -29, 26.5, 'room'),
  wall(-29, 28.5, -29, 31, 'room'),

  // Small room B: x −26..−19, z 25..32 (doorway on x −19, z 27.5..29.5)
  wall(-26, 25, -19, 25, 'room'),
  wall(-26, 32, -19, 32, 'room'),
  wall(-26, 25, -26, 32, 'room'),
  wall(-19, 25, -19, 27.5, 'room'),
  wall(-19, 29.5, -19, 32, 'room'),
];

// Small doors (foot only).
export const RAID_DOORS: RaidDoorDef[] = [
  { x: -29, z: 27.5, along: 'z', width: 2, tone: 'room' },
  { x: -19, z: 28.5, along: 'z', width: 2, tone: 'room' },
];

// Wide gates (passable; 2 pillars + top bar drawn in the scene).
export const RAID_GATES: RaidGateDef[] = [
  { x: 0, z: 36, along: 'x', width: 7 }, // south wide gate
  { x: -38, z: -6, along: 'z', width: 6 }, // west wide gate into hangar bay 2
  { x: -18, z: -26, along: 'z', width: 6 }, // hangar bay 1 gate
  { x: -18, z: -6, along: 'z', width: 6 }, // hangar bay 2 gate
  { x: -18, z: 12, along: 'z', width: 6 }, // hangar bay 3 gate
  { x: 18, z: -22, along: 'z', width: 4 }, // old mech bay gate
  { x: 16, z: 23, along: 'z', width: 4 }, // reactor room gate
];

// Low vent tunnel (foot only): through the north wall gap x 24.9..27.3, from the outer yard to the old bay.
export const RAID_VENTS: RaidVentDef[] = [{ x: 26.1, z1: -45, z2: -29 }];

// Reactor core, old mecha, parked mecha dummies.
export const RAID_REACTOR = { x: 27, z: 23 };
export const RAID_OLD_MECHA = { x: 29, z: -22, rot: 0 };

export const RAID_EXITS: RaidExitDef[] = [
  { id: 'small1', kind: 'small', name: 'Small Exit West', x: -46, z: 52 },
  { id: 'small2', kind: 'small', name: 'Small Exit East', x: 46, z: 52 },
  { id: 'heavy', kind: 'heavy', name: 'Heavy Exit', x: 0, z: 50 },
];

export const RAID_SPAWNS_FOOT: RaidSpawnDef[] = [
  { x: 16, z: -50 },
  { x: -50, z: -46 },
  { x: -16, z: -50 },
  { x: 50, z: -46 },
  { x: 50, z: 26 },
  { x: -50, z: 26 },
];

export const RAID_SPAWNS_MECHA: RaidSpawnDef[] = [
  { x: 34, z: 48 },
  { x: -34, z: 48 },
];

// Cover and props. Kinds crates, tank, pipe, brokenwall, dummy and tower block movement;
// catwalk and ramp are visual only in this slice (no vertical movement).
export const RAID_COVER: RaidCoverDef[] = [
  // Outer yard: towers at the corners (landmarks by shape), crate stacks near foot spawns, tanks, broken walls, pipes
  { kind: 'tower', x: -52, z: -52, rot: 0, w: 4.8, d: 4.8, h: 8 },
  { kind: 'tower', x: 52, z: -52, rot: 0, w: 4.8, d: 4.8, h: 8 },
  { kind: 'tower', x: -52, z: 52, rot: 0, w: 4.8, d: 4.8, h: 8 },
  { kind: 'tower', x: 52, z: 52, rot: 0, w: 4.8, d: 4.8, h: 8 },
  { kind: 'crates', x: 20, z: -48, rot: 0.3, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -20, z: -48, rot: -0.2, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -48, z: -40, rot: 0.4, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 48, z: -40, rot: -0.35, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 48, z: 22, rot: 0.2, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -48, z: 22, rot: -0.25, w: 3, d: 3, h: 3 },
  { kind: 'tank', x: 16, z: 44, rot: 0, w: 5, d: 2.2, h: 2.4 },
  { kind: 'tank', x: -16, z: 44, rot: 0, w: 5, d: 2.2, h: 2.4 },
  { kind: 'tank', x: 46, z: -16, rot: Math.PI / 2, w: 5, d: 2.2, h: 2.4 },
  { kind: 'tank', x: -46, z: -16, rot: Math.PI / 2, w: 5, d: 2.2, h: 2.4 },
  { kind: 'brokenwall', x: 8, z: 44, rot: 0.15, w: 4, d: 0.8, h: 2.6 },
  { kind: 'brokenwall', x: -8, z: 44, rot: -0.15, w: 4, d: 0.8, h: 2.6 },
  { kind: 'brokenwall', x: 4, z: -47, rot: 0.3, w: 4, d: 0.8, h: 2.6 },
  { kind: 'pipe', x: 40, z: 30, rot: 0.3, w: 7, d: 1.2, h: 1.1 },
  { kind: 'pipe', x: -40, z: 30, rot: -0.3, w: 7, d: 1.2, h: 1.1 },

  // Central yard and the east pocket
  { kind: 'crates', x: 7, z: 28, rot: 0.3, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -8, z: 30, rot: -0.2, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 8, z: 8, rot: 0.4, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -7, z: 2, rot: -0.3, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 9, z: -12, rot: 0.25, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -8, z: -18, rot: -0.15, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 5, z: -28, rot: 0.35, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -9, z: -32, rot: -0.4, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 30, z: -1, rot: 0.3, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 31, z: 5, rot: -0.25, w: 3, d: 3, h: 3 },
  { kind: 'tank', x: -12, z: 16, rot: 0, w: 5, d: 2.2, h: 2.4 },
  { kind: 'tank', x: 12, z: -2, rot: Math.PI / 2, w: 5, d: 2.2, h: 2.4 },
  { kind: 'tank', x: 22, z: -5, rot: 0, w: 5, d: 2.2, h: 2.4 },
  { kind: 'brokenwall', x: 4, z: 16, rot: 0.4, w: 4, d: 0.8, h: 2.6 },
  { kind: 'brokenwall', x: -6, z: -8, rot: -0.3, w: 4, d: 0.8, h: 2.6 },
  { kind: 'brokenwall', x: -10, z: 22, rot: 0.2, w: 4, d: 0.8, h: 2.6 },
  { kind: 'pipe', x: 6, z: -20, rot: 0.2, w: 7, d: 1.2, h: 1.1 },
  { kind: 'pipe', x: 24, z: 6, rot: Math.PI / 2, w: 7, d: 1.2, h: 1.1 },
  { kind: 'catwalk', x: 13, z: 12, rot: 0, w: 7, d: 2.2, h: 3 },
  { kind: 'ramp', x: 8.6, z: 12, rot: 0, w: 3.2, d: 2.2, h: 1.6 },

  // Hangar row: one parked mecha dummy in each bay, crates, tanks, pipes
  { kind: 'dummy', x: -29, z: -31, rot: 0.2, w: 2.4, d: 2.4, h: 0 },
  { kind: 'dummy', x: -29, z: -12, rot: -0.3, w: 2.4, d: 2.4, h: 0 },
  { kind: 'dummy', x: -29, z: 17, rot: 0.15, w: 2.4, d: 2.4, h: 0 },
  { kind: 'crates', x: -24, z: -33, rot: 0.3, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -33, z: -23, rot: -0.25, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -24, z: -13, rot: 0.2, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -33, z: 1, rot: 0.3, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -24, z: 8, rot: 0.25, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: -33, z: 19.5, rot: -0.3, w: 3, d: 3, h: 3 },
  { kind: 'tank', x: -23, z: 2, rot: 0, w: 5, d: 2.2, h: 2.4 },
  { kind: 'tank', x: -22, z: 18.5, rot: Math.PI / 2, w: 5, d: 2.2, h: 2.4 },
  { kind: 'brokenwall', x: -23, z: -22, rot: 0.3, w: 4, d: 0.8, h: 2.6 },
  { kind: 'pipe', x: -25, z: -18, rot: 0, w: 7, d: 1.2, h: 1.1 },

  // Reactor room
  { kind: 'crates', x: 19, z: 14, rot: 0.3, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 35, z: 34, rot: -0.25, w: 3, d: 3, h: 3 },
  { kind: 'tank', x: 34, z: 13, rot: 0, w: 5, d: 2.2, h: 2.4 },
  { kind: 'pipe', x: 20, z: 31, rot: 1.2, w: 7, d: 1.2, h: 1.1 },

  // Old mech bay
  { kind: 'crates', x: 34, z: -11, rot: 0.3, w: 3, d: 3, h: 3 },
  { kind: 'crates', x: 21, z: -33, rot: -0.2, w: 3, d: 3, h: 3 },
  { kind: 'tank', x: 35, z: -31, rot: 0, w: 5, d: 2.2, h: 2.4 },
  { kind: 'brokenwall', x: 33, z: -16, rot: 0.5, w: 4, d: 0.8, h: 2.6 },
  { kind: 'pipe', x: 21, z: -15, rot: Math.PI / 2, w: 7, d: 1.2, h: 1.1 },
];

// ----- Zones (order matters for lookup) -----

export const RAID_ZONES: RaidZoneDef[] = [
  {
    id: 'vent',
    name: 'Vent',
    rects: [{ x1: 24.9, z1: -45, x2: 27.3, z2: -29 }],
  },
  {
    id: 'rooms',
    name: 'Small Rooms',
    rects: [
      { x1: -36, z1: 24, x2: -29, z2: 31 },
      { x1: -26, z1: 25, x2: -19, z2: 32 },
    ],
  },
  { id: 'reactor', name: 'Reactor Room', rects: [{ x1: 16, z1: 10, x2: 38, z2: 36 }] },
  { id: 'oldbay', name: 'Old Mech Bay', rects: [{ x1: 18, z1: -36, x2: 38, z2: -8 }] },
  { id: 'hangars', name: 'Hangar Row', rects: [{ x1: -38, z1: -36, x2: -18, z2: 22 }] },
  // Central yard covers x −18..18, z −36..36 plus the east pocket x 18..38, z −8..10.
  { id: 'yard', name: 'Central Yard', rects: [{ x1: -18, z1: -36, x2: 38, z2: 36 }] },
  { id: 'outer', name: 'Outer Yard', rects: [{ x1: -60, z1: -60, x2: 60, z2: 60 }] },
];

// ----- Blockers and collision -----

export interface RaidBlocker {
  x: number;
  z: number;
  hw: number; // half width along local x
  hd: number; // half depth along local z
  rot: number;
  h?: number; // top height in meters (for the camera test)
  mechaOnly?: boolean;
  id?: string;
}

const COVER_BLOCKS: Record<CoverKind, boolean> = {
  crates: true,
  tank: true,
  pipe: true,
  brokenwall: true,
  dummy: true,
  tower: true,
  catwalk: false, // visual only in this slice
  ramp: false, // visual only in this slice
};

function wallBlocker(w: RaidWallDef): RaidBlocker {
  const t = w.tone === 'room' ? 0.4 : 0.8;
  if (w.z1 === w.z2) {
    return { x: (w.x1 + w.x2) / 2, z: w.z1, hw: Math.abs(w.x2 - w.x1) / 2, hd: t / 2, rot: 0, h: w.h };
  }
  return { x: w.x1, z: (w.z1 + w.z2) / 2, hw: t / 2, hd: Math.abs(w.z2 - w.z1) / 2, rot: 0, h: w.h };
}

function rectBlocker(x1: number, z1: number, x2: number, z2: number, extra: Partial<RaidBlocker> = {}): RaidBlocker {
  return { x: (x1 + x2) / 2, z: (z1 + z2) / 2, hw: Math.abs(x2 - x1) / 2, hd: Math.abs(z2 - z1) / 2, rot: 0, ...extra };
}

export const RAID_BLOCKERS: RaidBlocker[] = [
  ...RAID_WALLS.map(wallBlocker),
  // Vent side walls (x 24.9..25.2 and 27.0..27.3)
  rectBlocker(24.9, -45, 25.2, -29, { h: 2.2 }),
  rectBlocker(27.0, -45, 27.3, -29, { h: 2.2 }),
  // Reactor core
  { x: RAID_REACTOR.x, z: RAID_REACTOR.z, hw: 1.3, hd: 1.3, rot: 0, h: 5 },
  // Old mecha dummy (toggled off while the old mecha is driven)
  { x: RAID_OLD_MECHA.x, z: RAID_OLD_MECHA.z, hw: 1.2, hd: 1.2, rot: 0, h: 3.6, id: 'oldmecha' },
  // Blocking cover
  ...RAID_COVER.filter((c) => COVER_BLOCKS[c.kind]).map(
    (c): RaidBlocker => ({ x: c.x, z: c.z, hw: c.w / 2, hd: c.d / 2, rot: c.rot, h: c.h }),
  ),
  // Foot-only blockers: the vent tunnel and the two small doorways
  rectBlocker(24.9, -45, 27.3, -29, { mechaOnly: true, h: 2.2 }),
  rectBlocker(-29.6, 26.5, -28.4, 28.5, { mechaOnly: true, h: 3.2 }),
  rectBlocker(-19.6, 27.5, -18.4, 29.5, { mechaOnly: true, h: 3.2 }),
];

let oldMechaBlockerOn = true;

// True while the old mecha stands at its start spot (off once it is boarded or parked elsewhere).
export function setOldMechaBlocker(on: boolean): void {
  oldMechaBlockerOn = on;
}

export function raidBlocked(x: number, z: number, r: number, mode: MoveMode): boolean {
  const limit = RAID_PROPS.mapSizeMeters / 2 - 0.5 - r;
  if (Math.abs(x) > limit || Math.abs(z) > limit) return true;
  for (const b of RAID_BLOCKERS) {
    if (b.mechaOnly && mode !== 'mecha') continue;
    if (b.id === 'oldmecha' && !oldMechaBlockerOn) continue;
    const dx = x - b.x;
    const dz = z - b.z;
    const c = Math.cos(b.rot);
    const s = Math.sin(b.rot);
    const lx = dx * c - dz * s;
    const lz = dx * s + dz * c;
    const qx = Math.max(Math.abs(lx) - b.hw, 0);
    const qz = Math.max(Math.abs(lz) - b.hd, 0);
    if (qx * qx + qz * qz < r * r) return true;
  }
  return false;
}

// Camera test: keep the camera in front of a wall or a tall prop, but let it look over a
// low crate, tank or pipe when the camera ray is above its top. The camera uses the foot line.
export function raidCameraBlocked(x: number, z: number, y: number, r = 0.45): boolean {
  for (const b of RAID_BLOCKERS) {
    if (b.mechaOnly) continue;
    if (b.id === 'oldmecha' && !oldMechaBlockerOn) continue;
    if (y > (b.h ?? 99)) continue;
    const dx = x - b.x;
    const dz = z - b.z;
    const c = Math.cos(b.rot);
    const s = Math.sin(b.rot);
    const lx = dx * c - dz * s;
    const lz = dx * s + dz * c;
    const qx = Math.max(Math.abs(lx) - b.hw, 0);
    const qz = Math.max(Math.abs(lz) - b.hd, 0);
    if (qx * qx + qz * qz < r * r) return true;
  }
  return false;
}

export function raidZoneAt(x: number, z: number): RaidZoneId {
  for (const zn of RAID_ZONES) {
    for (const r of zn.rects) {
      if (x >= r.x1 && x <= r.x2 && z >= r.z1 && z <= r.z2) return zn.id;
    }
  }
  return 'outer';
}

export function raidZoneName(id: RaidZoneId): string {
  return RAID_ZONES.find((z) => z.id === id)?.name ?? 'Outer Yard';
}

// ----- Loot -----

export const LOOT_META: Record<LootKind, LootMeta> = {
  common: { name: 'Common Part', bag: 'small', colour: '#e8c547' },
  rare: { name: 'Rare Part', bag: 'small', colour: '#f08a2a' },
  heavy: { name: 'Heavy Part', bag: 'heavy', colour: '#e05a2a' },
  fuel: { name: 'Fuel Cell', bag: 'heavy', colour: '#ffffff' },
};

function mulberry32(seed: number): () => number {
  let a = seed >>> 0;
  return () => {
    a = (a + 0x6d2b79f5) >>> 0;
    let t = a;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

const LOOT_PLAN: Array<{ area: RaidZoneId; kind: LootKind; count: number }> = [
  { area: 'outer', kind: 'common', count: 20 },
  { area: 'yard', kind: 'common', count: 14 },
  { area: 'hangars', kind: 'common', count: 9 },
  { area: 'rooms', kind: 'common', count: 6 },
  { area: 'oldbay', kind: 'common', count: 6 },
  { area: 'reactor', kind: 'common', count: 3 },
  { area: 'vent', kind: 'common', count: 2 },
  { area: 'hangars', kind: 'rare', count: 6 },
  { area: 'oldbay', kind: 'rare', count: 2 },
  { area: 'reactor', kind: 'rare', count: 3 },
  { area: 'rooms', kind: 'rare', count: 1 },
  { area: 'yard', kind: 'heavy', count: 2 },
  { area: 'hangars', kind: 'heavy', count: 3 },
  { area: 'reactor', kind: 'heavy', count: 3 },
  { area: 'reactor', kind: 'fuel', count: 3 },
];

function generateLoot(): RaidLootDef[] {
  const rnd = mulberry32(20261224);
  const out: RaidLootDef[] = [];
  const counters: Record<LootKind, number> = { common: 0, rare: 0, heavy: 0, fuel: 0 };
  const spawns = [...RAID_SPAWNS_FOOT, ...RAID_SPAWNS_MECHA];
  const spotOk = (x: number, z: number): boolean => {
    if (Math.abs(x) > 57 || Math.abs(z) > 57) return false;
    if (raidBlocked(x, z, 0.6, 'foot')) return false;
    if (Math.hypot(x - RAID_OLD_MECHA.x, z - RAID_OLD_MECHA.z) < 3.6) return false;
    for (const e of RAID_EXITS) if (Math.hypot(x - e.x, z - e.z) < 6) return false;
    for (const s of spawns) if (Math.hypot(x - s.x, z - s.z) < 4) return false;
    for (const l of out) if (Math.hypot(x - l.x, z - l.z) < 2.6) return false;
    return true;
  };
  for (const plan of LOOT_PLAN) {
    let placed = 0;
    for (let tries = 0; tries < 20000 && placed < plan.count; tries++) {
      let x: number;
      let z: number;
      if (plan.area === 'vent') {
        x = 25.8 + rnd() * 0.6;
        z = -44 + rnd() * 14;
      } else if (plan.kind === 'fuel') {
        const a = rnd() * Math.PI * 2;
        const r = 4.8 + rnd() * 2.8;
        x = RAID_REACTOR.x + Math.cos(a) * r;
        z = RAID_REACTOR.z + Math.sin(a) * r;
        if (raidZoneAt(x, z) !== 'reactor') continue;
      } else {
        const rects = RAID_ZONES.find((zn) => zn.id === plan.area)!.rects;
        const r = rects[Math.floor(rnd() * rects.length)];
        const inset = plan.area === 'outer' ? 2 : 0.9;
        x = r.x1 + inset + rnd() * Math.max(0.1, r.x2 - r.x1 - inset * 2);
        z = r.z1 + inset + rnd() * Math.max(0.1, r.z2 - r.z1 - inset * 2);
        if (raidZoneAt(x, z) !== plan.area) continue;
      }
      if (!spotOk(x, z)) continue;
      counters[plan.kind]++;
      out.push({
        id: `${plan.kind}-${String(counters[plan.kind]).padStart(2, '0')}`,
        kind: plan.kind,
        x: Math.round(x * 100) / 100,
        z: Math.round(z * 100) / 100,
      });
      placed++;
    }
  }
  return out;
}

export const RAID_LOOT: RaidLootDef[] = generateLoot();

// ----- Enemy AI (24 agents, 12 active at once; planning/23 step 3) -----
// Small AI can follow through vents and small doors. Big AI stops at tunnel mouths.
const ai = (
  id: string,
  size: RaidAiSize,
  zone: RaidZoneId,
  x: number,
  z: number,
  route: Array<[number, number]>,
): RaidAiSpawnDef => ({
  id,
  size,
  zone,
  x,
  z,
  route: route.map(([rx, rz]) => ({ x: rx, z: rz })),
});

export const RAID_AI_SPAWNS: RaidAiSpawnDef[] = [
  // Outer yard (7) — kept at least 25 m from every spawn point
  ai('ai-25', 'small', 'rooms', -32.5, 27.5, [[-32.5, 27.5], [-30.5, 26], [-33.5, 29.5]]),  // small room A
  ai('ai-02', 'big', 'outer', 50, -20, [[50, -20], [50, -10], [54, -16]]),
  ai('ai-03', 'small', 'outer', -4, 53, [[-4, 53], [6, 53], [0, 56]]),
  ai('ai-26', 'small', 'rooms', -22.5, 28.5, [[-22.5, 28.5], [-20.5, 27], [-23.5, 30.5]]),  // small room B
  ai('ai-05', 'small', 'outer', 8, 48, [[8, 48], [-6, 48]]),
  ai('ai-06', 'big', 'outer', 46, -6, [[46, -6], [42, -2], [44, -10]]),
  ai('ai-24', 'small', 'outer', 0, 44, [[0, 44], [4, 54], [-4, 50]]),

  // Central yard and east pocket (9)
  ai('ai-07', 'small', 'yard', 0, -30, [[0, -30], [0, -24], [-10, -24]]),
  ai('ai-08', 'big', 'yard', -10, 12, [[-10, 12], [-4, 10], [-10, 6]]),
  ai('ai-09', 'small', 'yard', 13, -10, [[13, -10], [4, -8], [14, -16]]),
  ai('ai-10', 'big', 'yard', 22, 0, [[22, 0], [26, 4], [20, 6]]),
  ai('ai-11', 'big', 'yard', -4, 24, [[-4, 24], [2, 22], [2, 28]]),
  ai('ai-12', 'big', 'yard', -2, -18, [[-2, -18], [4, -14], [-4, -12]]),
  ai('ai-21', 'small', 'yard', 14, 28, [[14, 28], [10, 30], [16, 26]]),
  ai('ai-22', 'small', 'yard', 8, 4, [[8, 4], [14, 2], [4, 6]]),
  ai('ai-23', 'small', 'yard', -12, -4, [[-12, -4], [-8, -2], [-14, 2]]),

  // Hangar row (4)
  ai('ai-13', 'small', 'hangars', -27, -27, [[-27, -27], [-32, -28], [-34, -18]]),
  ai('ai-14', 'big', 'hangars', -27, -8, [[-27, -8], [-34, -8], [-27, -4]]),
  ai('ai-15', 'big', 'hangars', -28, 13, [[-28, 13], [-26, 13], [-26, 16]]),
  ai('ai-16', 'small', 'hangars', -24, 13, [[-24, 13], [-20, 13], [-24, 18]]),

  // Reactor room (3)
  ai('ai-17', 'big', 'reactor', 22, 18, [[22, 18], [26, 18], [22, 23]]),
  ai('ai-18', 'big', 'reactor', 20, 22, [[20, 22], [22, 18], [20, 26]]),
  ai('ai-19', 'small', 'reactor', 25, 15, [[25, 15], [26, 15], [25, 19]]),

  // Old mech bay (1) — behind the tank in the south-east corner, so the old mecha start stays safe
  ai('ai-20', 'big', 'oldbay', 34, -34, [[34, -34], [35.5, -33.5], [36, -34]]),
];
