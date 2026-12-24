// Raid rules for the first greybox slice (planning/27-raid-slice-handoff.md, planning/23-raid-basis.md).
// Engine-free: no three import. Data and numbers come from ../data/raid.

import {
  LOOT_META,
  RAID_EXITS,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_PROPS,
  type LootKind,
  type MoveMode,
  type RaidLootDef,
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

// ----- Tick -----

export function tickRaid(rs: RaidState, dt: number): void {
  if (rs.phase !== 'active') return;
  rs.time += dt;
  // The storm closes the heavy exit: any heavy call in progress is dropped.
  if (heavyExitState(rs) === 'storm' && rs.call?.exitId === HEAVY_EXIT_ID) rs.call = null;
  if (rs.time >= RAID_PROPS.raidSecondsFirstTest) {
    rs.time = RAID_PROPS.raidSecondsFirstTest;
    rs.phase = 'lost';
    rs.call = null;
    rs.result = { keptSmall: [], keptHeavy: [], mecha: 'none' };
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
