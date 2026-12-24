// Raid rules for the first greybox slice (planning/27-raid-slice-handoff.md, planning/23-raid-basis.md).
// Engine-free: no three import. Data and numbers come from ../data/raid.

import {
  LOOT_META,
  RAID_AI,
  RAID_ENEMY_SPAWNS,
  RAID_EXITS,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_PROPS,
  WEAPON,
  raidBlocked,
  type EnemyAlertState,
  type LootKind,
  type MoveMode,
  type RaidEnemy,
  type RaidLootDef,
  type RaidNoise,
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

// One shot for the view: a tracer line from the shooter to the hit point or wall.
export interface RaidShot {
  x1: number;
  z1: number;
  x2: number;
  z2: number;
  ttl: number;
  max: number;
  kind: 'shot' | 'hit' | 'block'; // miss, hit a human, or blocked by friendly fire
  by: string;
}

export interface RaidState {
  time: number; // seconds since the raid started
  phase: RaidPhase;
  mode: MoveMode; // the player's mode now
  mechaKind: MechaKind; // mecha the player drives, or 'none'
  small: LootKind[]; // small bag (on foot)
  heavy: LootKind[]; // heavy bag (in a mecha)
  taken: Record<string, true>; // loot ids already picked up
  oldMecha: { started: boolean; boarded: boolean };
  parked: { x: number; z: number; rot: number; kind: ParkedMechaKind } | null;
  call: { exitId: string; progress: number } | null;
  result: RaidResult | null;
  // Step 3: health, noise circles and enemy AI
  bagSmallMax: number; // foot bag slots (kit may add slots)
  health: number;
  maxHealth: number;
  lossReason: 'time' | 'downed' | null;
  enemies: RaidEnemy[];
  noises: RaidNoise[];
  shots: RaidShot[];
  stepTimer: number; // movement noise timer
  // Host only: true while a shared session raid still has an active human, even after the host's
  // own character has escaped or is downed. Keeps noise, the old mecha and other shared rules alive.
  sharedRunning: boolean;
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

export function createRaidState(mode: MoveMode): RaidState {
  const maxHealth = mode === 'mecha' ? RAID_AI.mechaHp : RAID_AI.footHp;
  return {
    time: 0,
    phase: 'active',
    mode,
    mechaKind: mode === 'mecha' ? 'brought' : 'none',
    small: [],
    heavy: [],
    taken: {},
    oldMecha: { started: false, boarded: false },
    parked: null,
    call: null,
    result: null,
    bagSmallMax: RAID_PROPS.bagSmallOnFoot,
    health: maxHealth,
    maxHealth,
    lossReason: null,
    enemies: RAID_ENEMY_SPAWNS.map((s, i) => ({
      id: s.id,
      x: s.x,
      z: s.z,
      hx: s.x,
      hz: s.z,
      yaw: (i * 1.7) % (Math.PI * 2),
      state: 'patrol' as EnemyAlertState,
      stateTime: 0,
      lastSeenX: s.x,
      lastSeenZ: s.z,
      phase: i * 1.3,
      active: false,
      seen: false,
    })),
    noises: [],
    shots: [],
    stepTimer: 0,
    sharedRunning: false,
  };
}

// Add a shot tracer (max 16 live).
export function raidAddShot(rs: RaidState, by: string, x1: number, z1: number, x2: number, z2: number, kind: RaidShot['kind']): void {
  rs.shots.push({ x1, z1, x2, z2, ttl: WEAPON.ttlSeconds, max: WEAPON.ttlSeconds, kind, by });
  if (rs.shots.length > 16) rs.shots.splice(0, rs.shots.length - 16);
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

// ----- Noise and enemy AI (step 3) -----

// Line of sight: sample the straight line and stop at any wall or high cover.
function clearLine(x1: number, z1: number, x2: number, z2: number): boolean {
  const dx = x2 - x1;
  const dz = z2 - z1;
  const len = Math.hypot(dx, dz);
  if (len < 0.01) return true;
  const steps = Math.ceil(len / 1.2);
  for (let i = 1; i < steps; i++) {
    const t = i / steps;
    if (raidBlocked(x1 + dx * t, z1 + dz * t, 0.3, 'foot')) return false;
  }
  return true;
}

// Make a noise at (x, z). Every enemy inside the radius hears it.
export function raidMakeNoise(rs: RaidState, x: number, z: number, radius: number, kind: RaidNoise['kind']): void {
  if (rs.phase !== 'active' && !rs.sharedRunning) return;
  const ttl = kind === 'mecha' || kind === 'foot' ? 0.55 : RAID_AI.noiseCircleSeconds;
  rs.noises.push({ x, z, radius, ttl, max: ttl, kind });
  if (rs.noises.length > 24) rs.noises.splice(0, rs.noises.length - 24);
  for (const e of rs.enemies) {
    if (!e.active) continue;
    const d = Math.hypot(x - e.x, z - e.z);
    if (d > radius) continue;
    const close = d <= RAID_AI.closeAlertRadius;
    if (e.state === 'chase') {
      if (close) {
        e.lastSeenX = x;
        e.lastSeenZ = z;
      }
      continue;
    }
    if (close) {
      e.state = 'chase';
      e.stateTime = 0;
      e.lastSeenX = x;
      e.lastSeenZ = z;
    } else if (e.state !== 'investigate' || Math.hypot(x - e.lastSeenX, z - e.lastSeenZ) > 1) {
      e.state = 'investigate';
      e.stateTime = 0;
      e.lastSeenX = x;
      e.lastSeenZ = z;
    }
  }
}

function moveEnemy(e: RaidEnemy, tx: number, tz: number, speed: number, dt: number): number {
  const dx = tx - e.x;
  const dz = tz - e.z;
  const d = Math.hypot(dx, dz);
  if (d < 0.05) return 0;
  e.yaw = Math.atan2(dx, dz);
  const step = Math.min(d, speed * dt);
  const nx = e.x + (dx / d) * step;
  const nz = e.z + (dz / d) * step;
  if (!raidBlocked(nx, nz, RAID_AI.enemyRadius, 'foot')) {
    e.x = nx;
    e.z = nz;
  } else if (!raidBlocked(nx, e.z, RAID_AI.enemyRadius, 'foot')) {
    e.x = nx;
  } else if (!raidBlocked(e.x, nz, RAID_AI.enemyRadius, 'foot')) {
    e.z = nz;
  }
  return d;
}

// One human the guards can react to (solo, the host's own character, or a guest).
export interface RaidHuman {
  id: string;
  x: number;
  z: number;
  mode: MoveMode;
}

// Multi-human guard tick (a shared session has up to 6 humans). Guards wake for any human, see and
// chase the nearest human they have a clear line to, keep chasing the last spot they saw, and attack
// the human in contact range. Returns, per human id, how many chasing guards are in attack range this tick.
export function tickGuardsMulti(rs: RaidState, dt: number, humans: RaidHuman[]): Record<string, number> {
  const hits: Record<string, number> = {};
  for (const e of rs.enemies) e.active = false;
  if (humans.length === 0) return hits;

  // Active set: for each human, the closest RAID_AI.maxActive guards inside activeRadius.
  for (const h of humans) {
    const sorted = [...rs.enemies].sort((a, b) => Math.hypot(a.x - h.x, a.z - h.z) - Math.hypot(b.x - h.x, b.z - h.z));
    for (let i = 0; i < sorted.length && i < RAID_AI.maxActive; i++) {
      const e = sorted[i];
      if (Math.hypot(e.x - h.x, e.z - h.z) > RAID_AI.activeRadius) break;
      e.active = true;
    }
  }

  for (const e of rs.enemies) {
    if (!e.active) {
      e.seen = false;
      if (e.state !== 'patrol') {
        e.state = 'patrol';
        e.stateTime = 0;
      }
      continue;
    }
    e.stateTime += dt;

    // Senses: the nearest human within vision range, in the sight cone (all round at close range),
    // with a clear line (no wall or high cover in the way). Vision range depends on that human's mode.
    let target: RaidHuman | null = null;
    let targetDist = Infinity;
    for (const h of humans) {
      const dx = h.x - e.x;
      const dz = h.z - e.z;
      const dist = Math.hypot(dx, dz);
      const vision = h.mode === 'mecha' ? RAID_AI.visionRangeMecha : RAID_AI.visionRangeFoot;
      if (dist > vision || dist >= targetDist) continue;
      const inCone = dist <= 2.6 || e.state !== 'patrol' || (dx * Math.sin(e.yaw) + dz * Math.cos(e.yaw)) / Math.max(dist, 0.001) >= RAID_AI.viewHalfAngleCos;
      if (inCone && clearLine(e.x, e.z, h.x, h.z)) {
        target = h;
        targetDist = dist;
      }
    }
    e.seen = !!target;
    if (target) {
      if (e.state !== 'chase') {
        e.state = 'chase';
        e.stateTime = 0;
      }
      e.lastSeenX = target.x;
      e.lastSeenZ = target.z;
    }

    if (e.state === 'patrol') {
      e.phase += dt * 0.3;
      const tx = e.hx + Math.cos(e.phase) * RAID_AI.patrolRadius;
      const tz = e.hz + Math.sin(e.phase) * RAID_AI.patrolRadius;
      moveEnemy(e, tx, tz, RAID_AI.patrolSpeed, dt);
    } else if (e.state === 'investigate') {
      const left = moveEnemy(e, e.lastSeenX, e.lastSeenZ, RAID_AI.investigateSpeed, dt);
      if (left < 1.2 && e.stateTime > RAID_AI.searchSeconds) {
        e.state = 'patrol';
        e.stateTime = 0;
      }
    } else {
      if (!target && e.stateTime > RAID_AI.loseSightSeconds) {
        e.state = 'investigate';
        e.stateTime = 0;
      } else if (target && targetDist <= RAID_AI.attackRange) {
        hits[target.id] = (hits[target.id] ?? 0) + 1;
      } else {
        moveEnemy(e, e.lastSeenX, e.lastSeenZ, RAID_AI.chaseSpeed, dt);
      }
    }
  }
  return hits;
}

// Solo guard tick: movement noise for the one player, then guards, then contact damage to rs.health.
function tickEnemies(rs: RaidState, dt: number, px: number, pz: number, moving: boolean): void {
  // Movement noise: quiet on foot, loud in a mecha.
  if (moving) {
    rs.stepTimer += dt;
    const interval = rs.mode === 'mecha' ? RAID_AI.mechaStepIntervalSeconds : 0.45;
    if (rs.stepTimer >= interval) {
      rs.stepTimer = 0;
      if (rs.mode === 'mecha') raidMakeNoise(rs, px, pz, RAID_AI.mechaStepRadius, 'mecha');
      else raidMakeNoise(rs, px, pz, RAID_AI.footStepRadius, 'foot');
    }
  } else {
    rs.stepTimer = 0;
  }
  const hits = tickGuardsMulti(rs, dt, [{ id: 'me', x: px, z: pz, mode: rs.mode }]);
  const n = hits['me'] ?? 0;
  if (n > 0) {
    const dps = rs.mode === 'mecha' ? RAID_AI.attackDpsMecha : RAID_AI.attackDpsFoot;
    rs.health = Math.max(0, rs.health - dps * dt * n);
  }
}

// Enemies chasing the player right now (for the HUD).
export function raidChasers(rs: RaidState): number {
  let n = 0;
  for (const e of rs.enemies) if (e.active && e.state === 'chase') n++;
  return n;
}

// ----- Tick -----
export function tickRaid(rs: RaidState, dt: number, player?: { x: number; z: number; moving?: boolean }): void {
  if (rs.phase !== 'active') return;
  rs.time += dt;
  // Noise circles fade.
  for (const n of rs.noises) n.ttl -= dt;
  if (rs.noises.length && rs.noises[0].ttl <= 0) rs.noises = rs.noises.filter((n) => n.ttl > 0);
  // Shot tracers fade.
  for (const s of rs.shots) s.ttl -= dt;
  if (rs.shots.length && rs.shots[0].ttl <= 0) rs.shots = rs.shots.filter((s) => s.ttl > 0);
  // The storm closes the heavy exit: any heavy call in progress is dropped.
  if (heavyExitState(rs) === 'storm' && rs.call?.exitId === HEAVY_EXIT_ID) rs.call = null;
  if (rs.time >= RAID_PROPS.raidSecondsFirstTest) {
    rs.time = RAID_PROPS.raidSecondsFirstTest;
    rs.phase = 'lost';
    rs.lossReason = 'time';
    rs.call = null;
    rs.noises = [];
    rs.shots = [];
    rs.result = { keptSmall: [], keptHeavy: [], mecha: 'none' };
    return;
  }
  if (player) {
    tickEnemies(rs, dt, player.x, player.z, !!player.moving);
    if (rs.health <= 0 && rs.phase === 'active') {
      rs.health = 0;
      rs.phase = 'lost';
      rs.lossReason = 'downed';
      rs.call = null;
      rs.noises = [];
      rs.result = { keptSmall: [], keptHeavy: [], mecha: 'none' };
    }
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
      const full = rs.small.length >= rs.bagSmallMax;
      add(d, {
        kind: 'pickup',
        key: `loot:${l.id}`,
        targetId: l.id,
        seconds: RAID_PROPS.pickupSeconds,
        label: `Hold E — Pick up ${meta.name} (${RAID_PROPS.pickupSeconds} s)`,
        blocked: full ? `Small bag is full (${rs.small.length} / ${rs.bagSmallMax})` : undefined,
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
          blocked: `${e.name} opens in ${formatMMSS(RAID_PROPS.heavyExitOpensAtSeconds - rs.time)}`,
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
    if (meta.bag !== 'small' || rs.small.length >= rs.bagSmallMax) return false;
    rs.small.push(loot.kind);
  }
  rs.taken[lootId] = true;
  return true;
}

export function raidStartOld(rs: RaidState): boolean {
  if ((rs.phase !== 'active' && !rs.sharedRunning) || rs.oldMecha.started) return false;
  rs.oldMecha.started = true;
  return true;
}

export function raidBoardOld(rs: RaidState): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'foot' || !rs.oldMecha.started) return false;
  rs.parked = null;
  rs.mode = 'mecha';
  rs.mechaKind = 'old';
  rs.oldMecha.boarded = true;
  rs.maxHealth = RAID_AI.mechaHp;
  rs.health = Math.min(rs.health, rs.maxHealth);
  return true;
}

export function raidBoardParked(rs: RaidState): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'foot' || !rs.parked) return false;
  const kind = rs.parked.kind;
  rs.parked = null;
  rs.mode = 'mecha';
  rs.mechaKind = kind;
  if (kind === 'old') rs.oldMecha.boarded = true;
  rs.maxHealth = RAID_AI.mechaHp;
  rs.health = Math.min(rs.health, rs.maxHealth);
  return true;
}

export function raidLeaveMecha(rs: RaidState, x: number, z: number, rot: number): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'mecha' || rs.mechaKind === 'none') return false;
  const kind: ParkedMechaKind = rs.mechaKind === 'old' ? 'old' : 'brought';
  rs.parked = { x, z, rot, kind };
  if (kind === 'old') rs.oldMecha.boarded = false;
  rs.mode = 'foot';
  rs.mechaKind = 'none';
  rs.maxHealth = RAID_AI.footHp;
  rs.health = Math.min(rs.health, rs.maxHealth);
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
  rs.noises = [];
  rs.shots = [];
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
