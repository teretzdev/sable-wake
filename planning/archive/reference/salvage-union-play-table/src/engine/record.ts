// What survives a crew: a small record kept across runs in this browser. It is
// not part of the run save, so starting a new crew never wipes it.
import type { Campaign } from './campaign';

export interface RunRecord {
  /** Crews that have come and gone. */
  runs: number;
  /** Jobs won across every run. */
  wins: number;
  /** Jobs lost across every run. */
  losses: number;
  /** Latest week any crew reached. */
  bestWeek: number;
  /** Most scrap hauled home by one crew. */
  bestHaul: number;
}

export const RECORD_KEY = 'salvage-union:record:v1';

export const emptyRecord = (): RunRecord => ({ runs: 0, wins: 0, losses: 0, bestWeek: 0, bestHaul: 0 });

/** Adds one finished crew to the record. */
export function recordOf(record: RunRecord, c: Campaign): RunRecord {
  const wins = c.scenes.filter((s) => s.outcome === 'won').length;
  const haul = c.scenes.reduce((n, s) => n + s.scrap, 0);
  return {
    runs: record.runs + 1,
    wins: record.wins + wins,
    losses: record.losses + (c.scenes.length - wins),
    bestWeek: Math.max(record.bestWeek, c.week),
    bestHaul: Math.max(record.bestHaul, haul),
  };
}

type ReadStore = Pick<Storage, 'getItem'>;
type WriteStore = Pick<Storage, 'setItem'>;

function localStore(): (ReadStore & WriteStore) | null {
  try {
    if (typeof localStorage === 'undefined') return null;
    return localStorage;
  } catch {
    return null;
  }
}

export function loadRecord(store: ReadStore | null = localStore()): RunRecord {
  if (!store) return emptyRecord();
  try {
    const raw = store.getItem(RECORD_KEY);
    if (!raw) return emptyRecord();
    const value = JSON.parse(raw) as Partial<RunRecord>;
    const n = (v: unknown) => (typeof v === 'number' && Number.isFinite(v) && v >= 0 ? Math.floor(v) : 0);
    return {
      runs: n(value.runs),
      wins: n(value.wins),
      losses: n(value.losses),
      bestWeek: n(value.bestWeek),
      bestHaul: n(value.bestHaul),
    };
  } catch {
    return emptyRecord();
  }
}

export function saveRecord(record: RunRecord, store: WriteStore | null = localStore()): boolean {
  if (!store) return false;
  try {
    store.setItem(RECORD_KEY, JSON.stringify(record));
    return true;
  } catch {
    return false;
  }
}
