// Raid rules (planning/23-raid-basis.md, planning/27-raid-slice-handoff.md). Engine-free.
// Plain data in, plain data out. The view (src/scene/raid.ts) and input (src/main.ts) read this.

import {
  LOOT_META,
  RAID_EXITS,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_PROPS,
  type LootBag,
  type LootKind,
  type MoveMode,
  type RaidExitId,
  type RaidLootSpot,
} from '../data/raid';

export type { RaidExitId };
export type RaidPhase = 'active' | 'escaped' | 'lost';
export type RaidMechaKind = 'none' | 'brought' | 'old';
export type HeavyExitState = 'closed' | 'open' | 'storm';

export interface RaidParkedMecha {
  x: number;
  z: number;
  rot: number;
  kind: 'brought' | 'old';
}

export interface RaidState {
  time: number; // seconds since the raid started
  phase: RaidPhase;
  mode: MoveMode;
  mechaKind: RaidMechaKind;
  small: LootKind[]; // bag on foot, max RAID_PROPS.bagSmallOnFoot
  heavy: LootKind[]; // bag in a mecha, max RAID_PROPS.bagHeavyInMecha
  taken: Record<string, true>;
  oldMecha: { started: boolean; boarded: boolean };
  parked: RaidParkedMecha | null;
  call: { exitId: RaidExitId; progress: number } | null;
  result: { keptSmall: number; keptHeavy: number; mecha: RaidMechaKind } | null;
}

export function createRaidState(mode: MoveMode): RaidState {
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
  };
}

export function raidSecondsLeft(rs: RaidState): number {
  return Math.max(0, RAID_PROPS.raidSecondsFirstTest - rs.time);
}

// Heavy exit: closed before 2:00, open 2:00..4:00, closed by the storm in the last minute.
export function heavyExitState(rs: RaidState): HeavyExitState {
  if (rs.time < RAID_PROPS.heavyExitOpensAtSeconds) return 'closed';
  if (rs.time >= RAID_PROPS.raidSecondsFirstTest - RAID_PROPS.stormClosesHeavyExitBeforeEndSeconds) return 'storm';
  return 'open';
}

export function mmss(seconds: number): string {
  const t = Math.max(0, Math.ceil(seconds - 1e-6));
  const m = Math.floor(t / 60);
  const s = t % 60;
  return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
}

// Advance the raid clock. At 0 the raid ends and the loot is lost.
export function tickRaid(rs: RaidState, dt: number): void {
  if (rs.phase !== 'active') return;
  rs.time += dt;
  if (rs.time < RAID_PROPS.raidSecondsFirstTest) return;
  rs.time = RAID_PROPS.raidSecondsFirstTest;
  rs.phase = 'lost';
  rs.call = null;
  rs.result = { keptSmall: 0, keptHeavy: 0, mecha: 'none' };
}

// ----- Bags -----

export function bagLimit(bag: LootBag): number {
  return bag === 'small' ? RAID_PROPS.bagSmallOnFoot : RAID_PROPS.bagHeavyInMecha;
}

export function bagCount(rs: RaidState, bag: LootBag): number {
  return bag === 'small' ? rs.small.length : rs.heavy.length;
}

// Foot can pick small loot; the mecha can pick heavy loot and fuel.
export function bagForMode(mode: MoveMode): LootBag {
  return mode === 'foot' ? 'small' : 'heavy';
}

export function canCarry(rs: RaidState, kind: LootKind): boolean {
  const bag = LOOT_META[kind].bag;
  return bag === bagForMode(rs.mode) && bagCount(rs, bag) < bagLimit(bag);
}

// ----- Hold-E actions -----

export type RaidActionKind =
  | 'pickup'
  | 'start-old-mecha'
  | 'board-old'
  | 'board-parked'
  | 'leave-mecha'
  | 'call-small'
  | 'call-heavy';

export interface RaidAction {
  kind: RaidActionKind;
  key: string; // stable id for hold progress
  text: string;
  seconds: number;
  tone: 'ok' | 'warn'; // warn = blocked or a status hint; hold does nothing
  lootId?: string;
  exitId?: RaidExitId;
}

function dist(ax: number, az: number, bx: number, bz: number): number {
  return Math.hypot(ax - bx, az - bz);
}

function lootById(id: string): RaidLootSpot | undefined {
  return RAID_LOOT.find((l) => l.id === id);
}

// The nearest hold-E action at (x, z), or the nearest blocked reason.
// Returns null when there is nothing to do or say here.
export function raidActionAt(rs: RaidState, x: number, z: number): RaidAction | null {
  if (rs.phase !== 'active') return null;
  const ok: Array<{ d: number; a: RaidAction }> = [];
  const blocked: Array<{ d: number; text: string }> = [];

  // Loot
  for (const loot of RAID_LOOT) {
    if (rs.taken[loot.id]) continue;
    const d = dist(x, z, loot.x, loot.z);
    if (d > RAID_PROPS.lootPickupRadius) continue;
    const meta = LOOT_META[loot.kind];
    if (meta.bag !== bagForMode(rs.mode)) {
      blocked.push({
        d,
        text:
          meta.bag === 'heavy'
            ? `${meta.name} is heavy — you need a mecha to carry it`
            : `${meta.name} is small — leave the mecha to pick it up`,
      });
      continue;
    }
    if (bagCount(rs, meta.bag) >= bagLimit(meta.bag)) {
      blocked.push({ d, text: `${meta.bag === 'small' ? 'Small' : 'Heavy'} bag is full (${bagLimit(meta.bag)} / ${bagLimit(meta.bag)})` });
      continue;
    }
    ok.push({
      d,
      a: {
        kind: 'pickup',
        key: `pickup:${loot.id}`,
        text: `Hold E — take ${meta.name} (${meta.bag === 'small' ? 'small' : 'heavy'} bag ${bagCount(rs, meta.bag) + 1} / ${bagLimit(meta.bag)})`,
        seconds: RAID_PROPS.pickupSeconds,
        tone: 'ok',
        lootId: loot.id,
      },
    });
  }

  // Old mecha (its dummy still stands in the bay until it is boarded)
  if (!rs.oldMecha.boarded) {
    const d = dist(x, z, RAID_OLD_MECHA.x, RAID_OLD_MECHA.z);
    if (d <= RAID_PROPS.oldMechaRadius) {
      if (rs.mode === 'mecha') {
        blocked.push({ d, text: 'You are already in a mecha.' });
      } else if (!rs.oldMecha.started) {
        ok.push({
          d,
          a: {
            kind: 'start-old-mecha',
            key: 'start-old-mecha',
            text: `Hold E — start the old mecha (${RAID_PROPS.startOldMechaSeconds} s, loud)`,
            seconds: RAID_PROPS.startOldMechaSeconds,
            tone: 'ok',
          },
        });
      } else {
        ok.push({
          d,
          a: {
            kind: 'board-old',
            key: 'board-old',
            text: `Hold E — board the old mecha (${RAID_PROPS.boardMechaSeconds} s)`,
            seconds: RAID_PROPS.boardMechaSeconds,
            tone: 'ok',
          },
        });
      }
    }
  }

  // A parked mecha (the player left it there)
  if (rs.parked && rs.mode === 'foot') {
    const d = dist(x, z, rs.parked.x, rs.parked.z);
    if (d <= RAID_PROPS.boardMechaRadius) {
      ok.push({
        d,
        a: {
          kind: 'board-parked',
          key: 'board-parked',
          text: `Hold E — board the ${rs.parked.kind === 'old' ? 'old ' : ''}mecha (${RAID_PROPS.boardMechaSeconds} s)`,
          seconds: RAID_PROPS.boardMechaSeconds,
          tone: 'ok',
        },
      });
    }
  }

  // Exits
  for (const ex of RAID_EXITS) {
    const d = dist(x, z, ex.x, ex.z);
    if (ex.kind === 'small') {
      if (d > RAID_PROPS.smallExitCallRadius) continue;
      if (rs.mode !== 'foot') {
        blocked.push({ d, text: `${ex.name} is for players on foot — use the heavy exit in a mecha` });
        continue;
      }
      ok.push({
        d,
        a: {
          kind: 'call-small',
          key: `call:${ex.id}`,
          text: `Hold E — call ${ex.name} (stay in the zone ${RAID_PROPS.callSmallExitSeconds} s)`,
          seconds: RAID_PROPS.callSmallExitSeconds,
          tone: 'ok',
          exitId: ex.id,
        },
      });
    } else {
      if (d > RAID_PROPS.heavyExitCallRadius) continue;
      const hs = heavyExitState(rs);
      if (hs === 'closed') {
        blocked.push({ d, text: `Heavy exit opens in ${mmss(RAID_PROPS.heavyExitOpensAtSeconds - rs.time)}` });
        continue;
      }
      if (hs === 'storm') {
        blocked.push({ d, text: 'The storm has closed the heavy exit' });
        continue;
      }
      if (rs.mode !== 'mecha') {
        blocked.push({ d, text: 'Heavy exit needs a mecha — extract on foot at a small exit' });
        continue;
      }
      ok.push({
        d,
        a: {
          kind: 'call-heavy',
          key: `call:${ex.id}`,
          text: `Hold E — call ${ex.name} (stay in the zone ${RAID_PROPS.callHeavyExitSeconds} s)`,
          seconds: RAID_PROPS.callHeavyExitSeconds,
          tone: 'ok',
          exitId: ex.id,
        },
      });
    }
  }

  if (ok.length > 0) {
    ok.sort((a, b) => a.d - b.d);
    return ok[0].a;
  }
  blocked.sort((a, b) => a.d - b.d);
  if (blocked.length > 0 && blocked[0].d < 6) {
    return { kind: 'leave-mecha', key: `blocked:${blocked[0].text}`, text: blocked[0].text, seconds: 0, tone: 'warn' };
  }
  if (rs.mode === 'mecha') {
    return {
      kind: 'leave-mecha',
      key: 'leave-mecha',
      text: `Hold E — leave the mecha (${RAID_PROPS.boardMechaSeconds} s)`,
      seconds: RAID_PROPS.boardMechaSeconds,
      tone: 'ok',
    };
  }
  if (blocked.length > 0) {
    return { kind: 'leave-mecha', key: `blocked:${blocked[0].text}`, text: blocked[0].text, seconds: 0, tone: 'warn' };
  }
  return null;
}

// ----- Small state changes (called when a hold finishes) -----

export function takeLoot(rs: RaidState, lootId: string): RaidLootSpot | null {
  if (rs.phase !== 'active') return null;
  const loot = lootById(lootId);
  if (!loot || rs.taken[loot.id]) return null;
  if (!canCarry(rs, loot.kind)) return null;
  if (LOOT_META[loot.kind].bag === 'small') rs.small.push(loot.kind);
  else rs.heavy.push(loot.kind);
  rs.taken[loot.id] = true;
  return loot;
}

export function finishStartOldMecha(rs: RaidState): boolean {
  if (rs.phase !== 'active' || rs.oldMecha.started) return false;
  rs.oldMecha.started = true;
  return true;
}

export function boardOldMecha(rs: RaidState): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'foot' || !rs.oldMecha.started || rs.oldMecha.boarded) return false;
  rs.mode = 'mecha';
  rs.mechaKind = 'old';
  rs.oldMecha.boarded = true;
  rs.parked = null;
  return true;
}

export function boardParkedMecha(rs: RaidState): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'foot' || !rs.parked) return false;
  rs.mode = 'mecha';
  rs.mechaKind = rs.parked.kind;
  rs.parked = null;
  return true;
}

export function leaveMecha(rs: RaidState, x: number, z: number, rot: number): boolean {
  if (rs.phase !== 'active' || rs.mode !== 'mecha') return false;
  rs.mode = 'foot';
  rs.parked = { x, z, rot, kind: rs.mechaKind === 'old' ? 'old' : 'brought' };
  return true;
}

export function completeExitCall(rs: RaidState, exitId: RaidExitId): boolean {
  if (rs.phase !== 'active') return false;
  const ex = RAID_EXITS.find((e) => e.id === exitId);
  if (!ex) return false;
  if (ex.kind === 'small' && rs.mode !== 'foot') return false;
  if (ex.kind === 'heavy' && (rs.mode !== 'mecha' || heavyExitState(rs) !== 'open')) return false;
  rs.phase = 'escaped';
  rs.call = null;
  rs.result = { keptSmall: rs.small.length, keptHeavy: rs.heavy.length, mecha: rs.mechaKind };
  return true;
}
