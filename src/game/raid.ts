// Raid rules for the first greybox slice (planning/27-raid-slice-handoff.md, planning/23-raid-basis.md).
// Engine-free: no three import. Data and numbers come from ../data/raid.

import {
  LOOT_META,
  RAID_AI_SPAWNS,
  RAID_EXITS,
  RAID_GOALS,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_PROPS,
  raidBlocked,
  type LootKind,
  type MoveMode,
  type RaidAiSize,
  type RaidAiState,
  type RaidGoalId,
  type RaidLootDef,
  type RaidNoiseKind,
} from '../data/raid';
import { formatMMSS } from './clock';

export type RaidPhase = 'active' | 'escaped' | 'lost';
export type MechaKind = 'none' | 'brought' | 'old';
export type ParkedMechaKind = 'brought' | 'old';
export type HeavyExitState = 'closed' | 'open' | 'storm';

export interface RaidResult {
  keptSmall: LootKind[];
  keptHeavy: LootKind[];
  mecha: MechaKind;
}

export interface RaidAiUnit {
  id: string;
  size: RaidAiSize;
  x: number;
  z: number;
  home: { x: number; z: number };
  route: Array<{ x: number; z: number }>;
  wp: number;
  state: RaidAiState;
  targetX: number | null;
  targetZ: number | null;
  waitLeft: number;
  chaseLost: number;
  stuck: number;
  facing: number;
  active: boolean;
}

export interface RaidNoise {
  id: number;
  x: number;
  z: number;
  radius: number;
  ttl: number;
  maxTtl: number;
  kind: RaidNoiseKind;
}

export interface RaidTickContext {
  x: number;
  z: number;
  moving: boolean;
}

export interface RaidState {
  time: number; // seconds since the raid started
  phase: RaidPhase;
  startMode: MoveMode; // the mode the raid was entered with
  mode: MoveMode; // the player's mode now
  mechaKind: MechaKind; // mecha the player drives, or 'none'
  goal: RaidGoalId;
  small: LootKind[]; // small bag (on foot)
  heavy: LootKind[]; // heavy bag (in a mecha)
  taken: Record<string, true>; // loot ids already picked up
  oldMecha: { started: boolean; boarded: boolean };
  parked: { x: number; z: number; rot: number; kind: ParkedMechaKind } | null;
  call: { exitId: string; progress: number } | null;
  result: RaidResult | null;
  lostReason: 'timer' | 'caught' | null;
  caughtBy: RaidAiSize | null;
  catchWarning: { id: string; elapsed: number } | null;
  spawnProtection: number; // seconds left; moving ends it early (planning/23)
  ai: RaidAiUnit[];
  noises: RaidNoise[];
  noiseSeq: number;
  mechaNoiseClock: number;
  callNoiseClock: number;
}

export interface RaidAction {
  kind: 'pickup' | 'startOld' | 'boardOld' | 'boardParked' | 'leave' | 'smallExit' | 'heavyExit';
  key: string; // stable id for hold reset and exit calls
  label: string;
  seconds: number;
  targetId?: string;
  blocked?: string; // reason text when the action cannot start
}

export const HEAVY_EXIT_ID = 'heavy';
export const CATCH_WARNING_SECONDS = 1.5;

export function createRaidState(mode: MoveMode, goal: RaidGoalId = 'rare'): RaidState {
  return {
    time: 0,
    phase: 'active',
    startMode: mode,
    mode,
    mechaKind: mode === 'mecha' ? 'brought' : 'none',
    goal,
    small: [],
    heavy: [],
    taken: {},
    oldMecha: { started: false, boarded: false },
    parked: null,
    call: null,
    result: null,
    lostReason: null,
    caughtBy: null,
    catchWarning: null,
    spawnProtection: RAID_PROPS.spawnProtectionSeconds,
    ai: RAID_AI_SPAWNS.map((a) => ({
      id: a.id,
      size: a.size,
      x: a.x,
      z: a.z,
      home: { x: a.x, z: a.z },
      route: [{ x: a.x, z: a.z }, ...a.route.map((p) => ({ x: p.x, z: p.z }))],
      wp: 0,
      state: 'patrol',
      targetX: null,
      targetZ: null,
      waitLeft: 0,
      chaseLost: 0,
      stuck: 0,
      facing: 0,
      active: false,
    })),
    noises: [],
    noiseSeq: 0,
    mechaNoiseClock: 0,
    callNoiseClock: 0,
  };
}

export function raidSecondsLeft(rs: RaidState): number {
  return Math.max(0, RAID_PROPS.raidSecondsFirstTest - rs.time);
}

export function heavyExitState(rs: RaidState): HeavyExitState {
  if (rs.time < RAID_PROPS.heavyExitOpensAtSeconds) return 'closed';
  if (rs.time < RAID_PROPS.raidSecondsFirstTest - RAID_PROPS.stormClosesHeavyExitBeforeEndSeconds) return 'open';
  return 'storm';
}

// HUD phase word: RAID, STORM (last minute, heavy exit closed), OUT (escaped) or LOST (timer at 0).
export function raidPhaseLabel(rs: RaidState): 'RAID' | 'STORM' | 'OUT' | 'LOST' {
  if (rs.phase === 'escaped') return 'OUT';
  if (rs.phase === 'lost') return 'LOST';
  return heavyExitState(rs) === 'storm' ? 'STORM' : 'RAID';
}

export function raidModeLabel(rs: RaidState): string {
  if (rs.mode === 'foot') return 'On foot';
  return rs.mechaKind === 'old' ? 'In the old mecha' : 'In a mecha';
}

export function raidLootById(id: string): RaidLootDef | undefined {
  return RAID_LOOT.find((l) => l.id === id);
}

// ----- Goals -----

export function raidGoalById(id: RaidGoalId) {
  return RAID_GOALS.find((g) => g.id === id) ?? RAID_GOALS[0];
}

function bagCountOf(kind: LootKind, small: LootKind[], heavy: LootKind[]): number {
  return small.filter((k) => k === kind).length + heavy.filter((k) => k === kind).length;
}

// Goal progress uses the bag while active, and the kept result once the raid ends.
export function raidGoalState(rs: RaidState): { def: (typeof RAID_GOALS)[number]; done: boolean; progress: string } {
  const def = raidGoalById(rs.goal);
  const escaped = rs.phase === 'escaped' && rs.result;
  const small = escaped ? rs.result!.keptSmall : rs.small;
  const heavy = escaped ? rs.result!.keptHeavy : rs.heavy;
  const mecha = escaped ? rs.result!.mecha : rs.mechaKind;
  let have = 0;
  let need = 1;
  if (def.id === 'rare') {
    have = bagCountOf('rare', small, heavy);
    need = 2;
  } else if (def.id === 'heavy') {
    have = bagCountOf('heavy', small, heavy) + bagCountOf('fuel', small, heavy);
    need = 2;
  } else if (def.id === 'fuel') {
    have = bagCountOf('fuel', small, heavy);
    need = 1;
  } else if (def.id === 'old') {
    return {
      def,
      done: mecha === 'old',
      progress: mecha === 'old' ? 'done' : rs.oldMecha.started ? 'old mecha started — get it out' : 'not started',
    };
  } else {
    have = small.length + heavy.length;
    need = 1;
  }
  return { def, done: have >= need, progress: `${Math.min(have, need)} / ${need}` };
}

// ----- Noise -----

function noiseRadius(kind: RaidNoiseKind): number {
  switch (kind) {
    case 'pickup':
      return RAID_PROPS.noisePickup;
    case 'board':
      return RAID_PROPS.noiseBoard;
    case 'smallExit':
      return RAID_PROPS.noiseSmallExit;
    case 'heavyExit':
      return RAID_PROPS.noiseHeavyExit;
    case 'startOld':
      return RAID_PROPS.noiseStartOld;
    case 'mechaMove':
      return RAID_PROPS.noiseMechaMove;
  }
}

// A noise event is heard by every active AI inside its radius. Loud noises pull them to look.
export function raidEmitNoise(rs: RaidState, x: number, z: number, kind: RaidNoiseKind): void {
  if (rs.phase !== 'active') return;
  const radius = noiseRadius(kind);
  rs.noiseSeq++;
  rs.noises.push({
    id: rs.noiseSeq,
    x,
    z,
    radius,
    ttl: RAID_PROPS.noiseLifeSeconds,
    maxTtl: RAID_PROPS.noiseLifeSeconds,
    kind,
  });
  if (rs.noises.length > 24) rs.noises.shift();
  for (const u of rs.ai) {
    if (!u.active) continue;
    const dist = Math.hypot(u.x - x, u.z - z);
    if (dist > radius) continue;
    if (u.state === 'chase') continue;
    u.state = 'investigate';
    u.targetX = x;
    u.targetZ = z;
    u.waitLeft = 0;
    u.chaseLost = 0;
    u.stuck = 0;
  }
}

// ----- Tick -----

export function tickRaid(rs: RaidState, dt: number, player?: RaidTickContext): void {
  if (rs.phase !== 'active') return;
  rs.time += dt;
  // First-test grace: 10 s of spawn protection, then the AI can sense the player.
  rs.spawnProtection = Math.max(0, rs.spawnProtection - dt);

  // The storm closes the heavy exit: any heavy call in progress is dropped.
  if (heavyExitState(rs) === 'storm' && rs.call?.exitId === HEAVY_EXIT_ID) rs.call = null;
  if (rs.time >= RAID_PROPS.raidSecondsFirstTest) {
    rs.time = RAID_PROPS.raidSecondsFirstTest;
    rs.phase = 'lost';
    rs.lostReason = 'timer';
    rs.call = null;
    rs.result = { keptSmall: [], keptHeavy: [], mecha: 'none' };
    return;
  }

  // Noise circles fade over time.
  for (const n of rs.noises) n.ttl -= dt;
  rs.noises = rs.noises.filter((n) => n.ttl > 0);

  if (!player) return;

  // A moving mecha makes a noise circle every half-second. On foot is quiet.
  if (player.moving && rs.mode === 'mecha') {
    rs.mechaNoiseClock -= dt;
    if (rs.mechaNoiseClock <= 0) {
      raidEmitNoise(rs, player.x, player.z, 'mechaMove');
      rs.mechaNoiseClock = 0.55;
    }
  } else if (!player.moving) {
    rs.mechaNoiseClock = Math.min(rs.mechaNoiseClock, 0.15);
  }

  // Exit calls make noise: quiet on foot, loud in a mecha.
  if (rs.call) {
    rs.callNoiseClock -= dt;
    const exit = RAID_EXITS.find((e) => e.id === rs.call!.exitId);
    if (rs.callNoiseClock <= 0 && exit) {
      raidEmitNoise(rs, exit.x, exit.z, exit.kind === 'heavy' ? 'heavyExit' : 'smallExit');
      rs.callNoiseClock = RAID_PROPS.noiseCallPulseSeconds;
    }
  }

  // Active set: the 12 AI nearest the player are awake; the other 12 wait off-screen.
  const sorted = [...rs.ai].sort((a, b) => Math.hypot(a.x - player.x, a.z - player.z) - Math.hypot(b.x - player.x, b.z - player.z));
  const activeIds = new Set(sorted.slice(0, RAID_PROPS.enemyAiActiveAtOnce).map((a) => a.id));
  for (const u of rs.ai) u.active = activeIds.has(u.id);

  for (const u of rs.ai) {
    if (!u.active) continue;
    tickRaidAi(rs, u, dt, player);
    if (rs.phase !== 'active') return;
  }
  if (rs.catchWarning) {
    const w = rs.catchWarning;
    const owner = rs.ai.find((a) => a.id === w.id);
    const catchRadius = rs.mode === 'mecha' ? RAID_PROPS.aiCatchRadiusMecha : RAID_PROPS.aiCatchRadiusFoot;
    if (
      !owner ||
      !owner.active ||
      !canSeePlayer(rs, owner, player) ||
      Math.hypot(player.x - owner.x, player.z - owner.z) > catchRadius + 2
    ) {
      rs.catchWarning = null;
    }
  }
}

// ----- AI senses and movement -----

function aiRadius(u: RaidAiUnit): number {
  return u.size === 'big' ? RAID_PROPS.aiBigRadius : RAID_PROPS.aiSmallRadius;
}

function aiMoveMode(u: RaidAiUnit): MoveMode {
  // Big AI uses mecha collision, so the vent and small doorways stop it at the tunnel mouth.
  return u.size === 'big' ? 'mecha' : 'foot';
}

function aiBlocked(u: RaidAiUnit, x: number, z: number): boolean {
  return raidBlocked(x, z, aiRadius(u), aiMoveMode(u));
}

function sightRadius(rs: RaidState): number {
  return rs.mode === 'mecha' ? RAID_PROPS.aiSightMechaMeters : RAID_PROPS.aiSightFootMeters;
}

// Wall/cover check along a line, with a small margin so AI do not see through solid walls.
function lineClear(x1: number, z1: number, x2: number, z2: number): boolean {
  const dist = Math.hypot(x2 - x1, z2 - z1);
  const steps = Math.max(1, Math.ceil(dist / 1.2));
  for (let i = 1; i < steps; i++) {
    const t = i / steps;
    if (raidBlocked(x1 + (x2 - x1) * t, z1 + (z2 - z1) * t, 0.15, 'foot')) return false;
  }
  return true;
}

function canSeePlayer(rs: RaidState, u: RaidAiUnit, player: RaidTickContext): boolean {
  if (rs.spawnProtection > 0) return false;
  const dist = Math.hypot(player.x - u.x, player.z - u.z);
  if (dist > sightRadius(rs)) return false;
  return lineClear(u.x, u.z, player.x, player.z);
}

// Move the agent toward a point with simple steering around blockers.
// Returns true if it moved this step. A big AI that cannot follow into a tunnel stops and waits.
function moveAiToward(u: RaidAiUnit, tx: number, tz: number, speed: number, dt: number): boolean {
  const dx = tx - u.x;
  const dz = tz - u.z;
  const dist = Math.hypot(dx, dz);
  if (dist < 0.05) return false;
  const step = Math.min(dist, speed * dt);
  const base = Math.atan2(dx, dz);
  const offsets = [0, 0.35, -0.35, 0.7, -0.7, 1.05, -1.05, 1.4, -1.4, 1.75, -1.75, 2.2, -2.2, Math.PI];
  let best: { x: number; z: number; dist: number; angle: number } | null = null;
  for (const off of offsets) {
    const a = base + off;
    const nx = u.x + Math.sin(a) * step;
    const nz = u.z + Math.cos(a) * step;
    if (aiBlocked(u, nx, nz)) continue;
    const nd = Math.hypot(tx - nx, tz - nz);
    if (!best || nd < best.dist) best = { x: nx, z: nz, dist: nd, angle: a };
  }
  if (!best) return false;
  // Do not drift away from the target when there is no useful path.
  if (best.dist >= dist - 0.001 && dist > 1.5) return false;
  u.x = best.x;
  u.z = best.z;
  u.facing = best.angle;
  return true;
}

function setInvestigate(u: RaidAiUnit, x: number, z: number): void {
  u.state = 'investigate';
  u.targetX = x;
  u.targetZ = z;
  u.waitLeft = 0;
  u.chaseLost = 0;
  u.stuck = 0;
}

function setWait(u: RaidAiUnit, kind: 'small' | 'big'): void {
  u.state = 'wait';
  u.waitLeft = kind === 'big' ? RAID_PROPS.aiBigWaitSeconds : RAID_PROPS.aiWaitSeconds;
  u.stuck = 0;
}

function aiCatch(rs: RaidState, u: RaidAiUnit): void {
  rs.phase = 'lost';
  rs.lostReason = 'caught';
  rs.caughtBy = u.size;
  rs.catchWarning = null;
  rs.call = null;
  rs.result = { keptSmall: [], keptHeavy: [], mecha: 'none' };
}

function tickRaidAi(rs: RaidState, u: RaidAiUnit, dt: number, player: RaidTickContext): void {
  const sees = canSeePlayer(rs, u, player);
  const catchRadius = rs.mode === 'mecha' ? RAID_PROPS.aiCatchRadiusMecha : RAID_PROPS.aiCatchRadiusFoot;
  const dangerRadius = catchRadius + 2;

  if (sees) {
    if (u.state !== 'chase') {
      u.state = 'chase';
      u.chaseLost = 0;
      u.stuck = 0;
    }
    u.targetX = player.x;
    u.targetZ = player.z;
    u.chaseLost = 0;
  } else {
    if (rs.catchWarning?.id === u.id) rs.catchWarning = null;
    if (u.state === 'chase') {
      u.chaseLost += dt;
      if (u.chaseLost > RAID_PROPS.aiChaseLoseSeconds) {
        setInvestigate(u, u.targetX ?? player.x, u.targetZ ?? player.z);
      }
    }
  }

  if (u.state === 'chase') {
    // Balance: guards chase a mecha slower than it drives (3.2 m/s), so a mecha is not caught in a chase.
    const speed =
      rs.mode === 'mecha'
        ? u.size === 'big'
          ? RAID_PROPS.aiBigChaseSpeedMecha
          : RAID_PROPS.aiSmallChaseSpeedMecha
        : u.size === 'big'
          ? RAID_PROPS.aiBigChaseSpeed
          : RAID_PROPS.aiSmallChaseSpeed;
    const tx = u.targetX ?? player.x;
    const tz = u.targetZ ?? player.z;
    const moved = moveAiToward(u, tx, tz, speed, dt);
    if (!moved) {
      u.stuck += dt;
      if (u.stuck > 0.55) {
        // Big AI hold at the tunnel mouth; small AI get a fresh noise target and try again.
        setWait(u, u.size);
        if (u.size === 'big') {
          u.targetX = tx;
          u.targetZ = tz;
        }
      }
    } else {
      u.stuck = 0;
    }
    const afterDist = Math.hypot(player.x - u.x, player.z - u.z);
    // Balance: guards catch only a player on foot. A mecha is too strong to stop without combat yet.
    if (sees && afterDist <= dangerRadius && rs.mode === 'foot') {
      if (!rs.catchWarning) rs.catchWarning = { id: u.id, elapsed: 0 };
      if (rs.catchWarning.id === u.id) {
        rs.catchWarning.elapsed += dt;
        if (rs.catchWarning.elapsed >= CATCH_WARNING_SECONDS) {
          aiCatch(rs, u);
          return;
        }
      }
    } else if (rs.catchWarning?.id === u.id) {
      rs.catchWarning = null;
    }
    return;
  }

  if (u.state === 'investigate') {
    const tx = u.targetX ?? u.home.x;
    const tz = u.targetZ ?? u.home.z;
    if (Math.hypot(tx - u.x, tz - u.z) <= 1.1) {
      setWait(u, u.size);
      u.targetX = tx;
      u.targetZ = tz;
      return;
    }
    const speed = u.size === 'big' ? RAID_PROPS.aiBigPatrolSpeed * 1.25 : RAID_PROPS.aiSmallPatrolSpeed * 1.35;
    const moved = moveAiToward(u, tx, tz, speed, dt);
    if (!moved) {
      u.stuck += dt;
      if (u.stuck > 0.6) setWait(u, u.size);
    } else {
      u.stuck = 0;
    }
    return;
  }

  if (u.state === 'wait') {
    u.waitLeft -= dt;
    if (sees) {
      u.state = 'chase';
      return;
    }
    if (u.waitLeft <= 0) {
      u.state = 'return';
      u.targetX = null;
      u.targetZ = null;
    }
    return;
  }

  // Patrol / return: walk the fixed route. A short wait on arrival gives a readable beat.
  const wp = u.route[u.wp % u.route.length];
  const tx = wp.x;
  const tz = wp.z;
  if (Math.hypot(tx - u.x, tz - u.z) <= 1.0) {
    if (u.state === 'return') {
      u.state = 'patrol';
    } else {
      u.wp = (u.wp + 1) % u.route.length;
    }
    return;
  }
  const speed = u.size === 'big' ? RAID_PROPS.aiBigPatrolSpeed : RAID_PROPS.aiSmallPatrolSpeed;
  const moved = moveAiToward(u, tx, tz, speed, dt);
  if (!moved) {
    u.stuck += dt;
    if (u.stuck > 1.2) {
      u.wp = (u.wp + 1) % u.route.length;
      u.stuck = 0;
    }
  } else {
    u.stuck = 0;
  }
}

// ----- Hold-E action at a point -----

export function raidActionAt(rs: RaidState, x: number, z: number): RaidAction | null {
  if (rs.phase !== 'active') return null;
  type Cand = { dist: number; action: RaidAction };
  const cands: Cand[] = [];
  const add = (dist: number, action: RaidAction): void => {
    cands.push({ dist, action });
  };

  // Loot
  for (const l of RAID_LOOT) {
    if (rs.taken[l.id]) continue;
    const d = Math.hypot(x - l.x, z - l.z);
    if (d > RAID_PROPS.lootPickupRadius) continue;
    const meta = LOOT_META[l.kind];
    if (rs.mode === 'mecha') {
      if (meta.bag === 'heavy') {
        const full = rs.heavy.length >= RAID_PROPS.bagHeavyInMecha;
        add(d, {
          kind: 'pickup',
          key: `loot:${l.id}`,
          targetId: l.id,
          seconds: RAID_PROPS.pickupSeconds,
          label: `Hold E — Pick up ${meta.name} (${RAID_PROPS.pickupSeconds} s)`,
          blocked: full ? `Heavy bag is full (${rs.heavy.length} / ${RAID_PROPS.bagHeavyInMecha})` : undefined,
        });
      }
      // Small loot cannot be taken from a mecha: skip it, so the leave-mecha action stays available.
    } else if (meta.bag === 'small') {
      const full = rs.small.length >= RAID_PROPS.bagSmallOnFoot;
      add(d, {
        kind: 'pickup',
        key: `loot:${l.id}`,
        targetId: l.id,
        seconds: RAID_PROPS.pickupSeconds,
        label: `Hold E — Pick up ${meta.name} (${RAID_PROPS.pickupSeconds} s)`,
        blocked: full ? `Small bag is full (${rs.small.length} / ${RAID_PROPS.bagSmallOnFoot})` : undefined,
      });
    } else {
      add(d, {
        kind: 'pickup',
        key: `loot:${l.id}`,
        targetId: l.id,
        seconds: RAID_PROPS.pickupSeconds,
        label: `Hold E — Pick up ${meta.name}`,
        blocked: `${meta.name} is too heavy to carry on foot — use a mecha`,
      });
    }
  }

  // Exits
  for (const e of RAID_EXITS) {
    const d = Math.hypot(x - e.x, z - e.z);
    if (e.kind === 'small') {
      if (rs.mode !== 'foot' || d > RAID_PROPS.smallExitCallRadius) continue;
      add(d, {
        kind: 'smallExit',
        key: e.id,
        targetId: e.id,
        seconds: RAID_PROPS.callSmallExitSeconds,
        label: `Hold E — Call ${e.name} (${RAID_PROPS.callSmallExitSeconds} s)`,
      });
    } else if (d <= RAID_PROPS.heavyExitCallRadius) {
      if (rs.mode !== 'mecha') {
        add(d, {
          kind: 'heavyExit',
          key: e.id,
          targetId: e.id,
          seconds: RAID_PROPS.callHeavyExitSeconds,
          label: `Call ${e.name}`,
          blocked: `${e.name} needs a mecha — extract on foot at a small exit`,
        });
        continue;
      }
      const st = heavyExitState(rs);
      if (st === 'closed') {
        add(d, {
          kind: 'heavyExit',
          key: e.id,
          targetId: e.id,
          seconds: RAID_PROPS.callHeavyExitSeconds,
          label: `Call ${e.name}`,
          blocked: `${e.name} opens in ${formatMMSS((RAID_PROPS.heavyExitOpensAtSeconds - rs.time) / 60)}`,
        });
      } else if (st === 'storm') {
        add(d, {
          kind: 'heavyExit',
          key: e.id,
          targetId: e.id,
          seconds: RAID_PROPS.callHeavyExitSeconds,
          label: `Call ${e.name}`,
          blocked: `${e.name} is closed by the storm`,
        });
      } else {
        add(d, {
          kind: 'heavyExit',
          key: e.id,
          targetId: e.id,
          seconds: RAID_PROPS.callHeavyExitSeconds,
          label: `Hold E — Call ${e.name} (${RAID_PROPS.callHeavyExitSeconds} s)`,
        });
      }
    }
  }

  // Old mecha and parked mecha (on foot only)
  if (rs.mode === 'foot') {
    const oldParked = rs.parked?.kind === 'old' ? rs.parked : null;
    if (oldParked) {
      const d = Math.hypot(x - oldParked.x, z - oldParked.z);
      if (d <= RAID_PROPS.boardMechaRadius) {
        add(d, {
          kind: 'boardOld',
          key: 'board:old',
          seconds: RAID_PROPS.boardMechaSeconds,
          label: `Hold E — Board the old mecha (${RAID_PROPS.boardMechaSeconds} s)`,
        });
      }
    } else if (!rs.oldMecha.started) {
      const d = Math.hypot(x - RAID_OLD_MECHA.x, z - RAID_OLD_MECHA.z);
      if (d <= RAID_PROPS.oldMechaRadius) {
        add(d, {
          kind: 'startOld',
          key: 'old:start',
          seconds: RAID_PROPS.startOldMechaSeconds,
          label: `Hold E — Start the old mecha (${RAID_PROPS.startOldMechaSeconds} s, loud)`,
        });
      }
    } else if (!rs.oldMecha.boarded) {
      const d = Math.hypot(x - RAID_OLD_MECHA.x, z - RAID_OLD_MECHA.z);
      if (d <= RAID_PROPS.boardMechaRadius) {
        add(d, {
          kind: 'boardOld',
          key: 'board:old',
          seconds: RAID_PROPS.boardMechaSeconds,
          label: `Hold E — Board the old mecha (${RAID_PROPS.boardMechaSeconds} s)`,
        });
      }
    }
    if (rs.parked?.kind === 'brought') {
      const d = Math.hypot(x - rs.parked.x, z - rs.parked.z);
      if (d <= RAID_PROPS.boardMechaRadius) {
        add(d, {
          kind: 'boardParked',
          key: 'board:brought',
          seconds: RAID_PROPS.boardMechaSeconds,
          label: `Hold E — Board the mecha (${RAID_PROPS.boardMechaSeconds} s)`,
        });
      }
    }
  }

  if (cands.length === 0) {
    if (rs.mode !== 'mecha') return null;
    return {
      kind: 'leave',
      key: 'leave',
      seconds: RAID_PROPS.boardMechaSeconds,
      label: `Hold E — Leave the mecha (${RAID_PROPS.boardMechaSeconds} s)`,
    };
  }
  cands.sort((a, b) => a.dist - b.dist);
  return cands[0].action;
}

// ----- State changes -----

export function raidTakeLoot(rs: RaidState, lootId: string): boolean {
  if (rs.phase !== 'active' || rs.taken[lootId]) return false;
  const loot = raidLootById(lootId);
  if (!loot) return false;
  const meta = LOOT_META[loot.kind];
  if (rs.mode === 'mecha') {
    if (meta.bag !== 'heavy' || rs.heavy.length >= RAID_PROPS.bagHeavyInMecha) return false;
    rs.heavy.push(loot.kind);
  } else {
    if (meta.bag !== 'small' || rs.small.length >= RAID_PROPS.bagSmallOnFoot) return false;
    rs.small.push(loot.kind);
  }
  rs.taken[lootId] = true;
  return true;
}

export function raidStartOld(rs: RaidState): boolean {
  if (rs.phase !== 'active' || rs.oldMecha.started) return false;
  rs.oldMecha.started = true;
  return true;
}

export function raidBoardOld(rs: RaidState): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'foot' || !rs.oldMecha.started) return false;
  rs.parked = null;
  rs.mode = 'mecha';
  rs.mechaKind = 'old';
  rs.oldMecha.boarded = true;
  return true;
}

export function raidBoardParked(rs: RaidState): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'foot' || !rs.parked) return false;
  const kind = rs.parked.kind;
  rs.parked = null;
  rs.mode = 'mecha';
  rs.mechaKind = kind;
  if (kind === 'old') rs.oldMecha.boarded = true;
  return true;
}

export function raidLeaveMecha(rs: RaidState, x: number, z: number, rot: number): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'mecha' || rs.mechaKind === 'none') return false;
  const kind: ParkedMechaKind = rs.mechaKind === 'old' ? 'old' : 'brought';
  rs.parked = { x, z, rot, kind };
  if (kind === 'old') rs.oldMecha.boarded = false;
  rs.mode = 'foot';
  rs.mechaKind = 'none';
  return true;
}

export function raidEscape(rs: RaidState, exitId: string): boolean {
  if (rs.phase !== 'active') return false;
  const exit = RAID_EXITS.find((e) => e.id === exitId);
  if (!exit) return false;
  if (exit.kind === 'small' && rs.mode !== 'foot') return false;
  if (exit.kind === 'heavy' && rs.mode !== 'mecha') return false;
  rs.phase = 'escaped';
  rs.call = null;
  const inMecha = rs.mode === 'mecha';
  rs.result = {
    keptSmall: [...rs.small],
    keptHeavy: inMecha ? [...rs.heavy] : [],
    mecha: inMecha ? rs.mechaKind : 'none',
  };
  return true;
}

export function raidResultLine(rs: RaidState): string {
  const r = rs.result;
  if (!r) return '';
  const parts: string[] = [];
  parts.push(`${r.keptSmall.length} small item${r.keptSmall.length === 1 ? '' : 's'}`);
  if (r.keptHeavy.length > 0 || r.mecha !== 'none') {
    parts.push(`${r.keptHeavy.length} heavy item${r.keptHeavy.length === 1 ? '' : 's'}`);
  }
  if (r.mecha !== 'none') parts.push(r.mecha === 'old' ? 'the old mecha' : 'a mecha');
  return parts.join(' · ');
}
