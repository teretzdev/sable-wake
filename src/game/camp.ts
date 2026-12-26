// Camp, stash and Garage rules (planning/23-raid-basis.md step 4). Engine-free.
// The crawler is the safe hub between raids: prepare a kit or mecha, pick a goal, build a mecha.

import { RAID_PROPS, type LootKind, type MoveMode, type RaidGoalId } from '../data/raid';
import { raidGoalState, type RaidState } from './raid';

export const CAMP_BUILD_COST: Record<'common' | 'rare', number> = { common: 4, rare: 2 };
export const CAMP_LOOT_KINDS: LootKind[] = ['common', 'rare', 'heavy', 'fuel'];
export type CrawlerMode = 'solo' | 'friend';

export interface CampState {
  stash: Record<LootKind, number>;
  mechas: number; // ready brought mechas in the Garage
  oldMechas: number; // old mechas taken out of the depot
  goal: RaidGoalId;
  loadout: MoveMode;
  crawlerMode: CrawlerMode;
  raids: number;
  escapes: number;
}

export interface CampCommitReport {
  outcome: 'escaped' | 'lost';
  added: Record<LootKind, number>;
  oldMechasGained: boolean;
  lostMecha: boolean;
  goalDone: boolean;
  goalName: string;
}

export function createCampState(): CampState {
  return {
    stash: { common: 0, rare: 0, heavy: 0, fuel: 0 },
    mechas: 1, // one ready mecha at the start of the draft
    oldMechas: 0,
    goal: 'rare',
    loadout: 'foot',
    crawlerMode: 'solo',
    raids: 0,
    escapes: 0,
  };
}

export function campCanBuild(camp: CampState): boolean {
  return camp.stash.common >= CAMP_BUILD_COST.common && camp.stash.rare >= CAMP_BUILD_COST.rare;
}

export function campBuildMecha(camp: CampState): boolean {
  if (!campCanBuild(camp)) return false;
  camp.stash.common -= CAMP_BUILD_COST.common;
  camp.stash.rare -= CAMP_BUILD_COST.rare;
  camp.mechas += 1;
  return true;
}

export function campCanStart(camp: CampState, mode: MoveMode): boolean {
  return mode === 'foot' || camp.mechas + camp.oldMechas > 0;
}

// A lost mecha must not leave the camp stuck on an unavailable mecha loadout.
export function campNormalizeLoadout(camp: CampState): void {
  if (camp.mechas + camp.oldMechas <= 0 && camp.loadout === 'mecha') camp.loadout = 'foot';
}

export function campCrewMax(): number {
  return RAID_PROPS.humansPerSession;
}

// Commit one finished raid once: add kept loot to the stash, keep or lose mechas, count the raid.
export function campCommitRaid(camp: CampState, rs: RaidState): CampCommitReport {
  const added: Record<LootKind, number> = { common: 0, rare: 0, heavy: 0, fuel: 0 };
  let oldMechasGained = false;
  let lostMecha = false;
  const goal = raidGoalState(rs);
  if (rs.phase === 'escaped' && rs.result) {
    for (const k of [...rs.result.keptSmall, ...rs.result.keptHeavy]) {
      added[k] += 1;
      camp.stash[k] += 1;
    }
    if (rs.result.mecha === 'old') oldMechasGained = true;
    if (rs.startMode === 'mecha' && rs.result.mecha !== 'brought') lostMecha = true;
    camp.escapes += 1;
  } else {
    // Death/timer: lose the kit and the brought mecha. Old mecha is not kept unless extracted.
    if (rs.startMode === 'mecha') lostMecha = true;
  }
  if (oldMechasGained) camp.oldMechas += 1;
  if (lostMecha) camp.mechas = Math.max(0, camp.mechas - 1);
  camp.raids += 1;
  return {
    outcome: rs.phase === 'escaped' ? 'escaped' : 'lost',
    added,
    oldMechasGained,
    lostMecha,
    goalDone: rs.phase === 'escaped' && goal.done,
    goalName: goal.def.name,
  };
}

// Validate a loaded camp blob from an older or broken save. Unknown fields are ignored.
export function parseCampState(value: unknown): CampState | null {
  if (!value || typeof value !== 'object' || Array.isArray(value)) return null;
  const v = value as Record<string, unknown>;
  const camp = createCampState();
  const stash = v.stash;
  if (stash && typeof stash === 'object' && !Array.isArray(stash)) {
    for (const k of CAMP_LOOT_KINDS) {
      const n = Number((stash as Record<string, unknown>)[k]);
      if (Number.isFinite(n) && n >= 0) camp.stash[k] = Math.floor(n);
    }
  }
  const mechas = Number(v.mechas);
  const oldMechas = Number(v.oldMechas);
  const raids = Number(v.raids);
  const escapes = Number(v.escapes);
  if (Number.isFinite(mechas) && mechas >= 0) camp.mechas = Math.floor(mechas);
  if (Number.isFinite(oldMechas) && oldMechas >= 0) camp.oldMechas = Math.floor(oldMechas);
  if (Number.isFinite(raids) && raids >= 0) camp.raids = Math.floor(raids);
  if (Number.isFinite(escapes) && escapes >= 0) camp.escapes = Math.floor(escapes);
  if (typeof v.goal === 'string' && ['rare', 'heavy', 'fuel', 'old', 'extract'].includes(v.goal)) {
    camp.goal = v.goal as RaidGoalId;
  }
  if (v.loadout === 'foot' || v.loadout === 'mecha') camp.loadout = v.loadout;
  if (v.crawlerMode === 'solo' || v.crawlerMode === 'friend') camp.crawlerMode = v.crawlerMode;
  return camp;
}
