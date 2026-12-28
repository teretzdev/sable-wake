// The drive out: the crawler needs real time to reach a site, so the job waits.
// Pure, and the trip is saved, so a player can close the page and come back to
// find the crawler already there.
import { hashText } from './core';
import type { CrawlerView } from '../world/crawler';

export const TRAVEL_KEY = 'salvage-union:travel:v1';

/** The shortest drive, in seconds, and the spread on top of it. */
export const TRAVEL_MIN = 24;
export const TRAVEL_SPAN = 21;

export interface Trip {
  encounterId: string;
  seed: number;
  /** The board offer this drive answers, when it was not a free-roam drop. */
  missionId: string | null;
  from: CrawlerView;
  /** The site the crawler is driving to, in plain words. */
  to: string;
  /** Wall-clock time, in ms, at which the crawler gets there. */
  deadline: number;
  /** Whole seconds the drive takes, for the progress bar. */
  seconds: number;
  /** The road choice this drive answered, by data/road option id. */
  roadOption?: string | null;
}

/** Seconds of real time the crawler needs for this site this week. */
export const travelSeconds = (siteId: string, week: number): number =>
  TRAVEL_MIN + (hashText(`${siteId}:${week}`) % TRAVEL_SPAN);

/** Dead-road distance, shown on the travel screen. Three seconds to the kilometre. */
export const distanceKm = (seconds: number): number => Math.max(1, Math.round(seconds / 3));

/** A clock the HUD can print: 0:42, 1:05. */
export function formatClock(seconds: number): string {
  const whole = Math.max(0, Math.ceil(seconds));
  return `${Math.floor(whole / 60)}:${String(whole % 60).padStart(2, '0')}`;
}

/** Lays out one drive. The clock starts now. */
export function planTrip(args: {
  encounterId: string;
  seed: number;
  missionId?: string | null;
  from: CrawlerView;
  to: string;
  siteId: string;
  week: number;
  now?: number;
}): Trip {
  const seconds = travelSeconds(args.siteId, args.week);
  const now = args.now ?? Date.now();
  return {
    encounterId: args.encounterId,
    seed: args.seed,
    missionId: args.missionId ?? null,
    from: args.from,
    to: args.to,
    deadline: now + seconds * 1000,
    seconds,
  };
}

/** Whole seconds left on the drive, never below zero. */
export const tripRemaining = (trip: Trip, now = Date.now()): number =>
  Math.max(0, Math.ceil((trip.deadline - now) / 1000));

/** True once the clock has run out and the job can start. */
export const tripArrived = (trip: Trip, now = Date.now()): boolean => trip.deadline <= now;

// ------------------------------------------------------------------ storage

type ReadStore = Pick<Storage, 'getItem'>;
type WriteStore = Pick<Storage, 'setItem' | 'removeItem'>;

function localStore(): (ReadStore & WriteStore) | null {
  try {
    if (typeof localStorage === 'undefined') return null;
    return localStorage;
  } catch {
    return null;
  }
}

const isTrip = (value: unknown): value is Trip => {
  if (!value || typeof value !== 'object') return false;
  const t = value as Partial<Trip>;
  return (
    typeof t.encounterId === 'string' &&
    typeof t.seed === 'number' &&
    Number.isFinite(t.seed) &&
    typeof t.to === 'string' &&
    typeof t.deadline === 'number' &&
    Number.isFinite(t.deadline) &&
    typeof t.seconds === 'number' &&
    Number.isFinite(t.seconds) &&
    (t.missionId === null || typeof t.missionId === 'string') &&
    (t.roadOption === undefined || t.roadOption === null || typeof t.roadOption === 'string') &&
    typeof t.from === 'string'
  );
};

export function saveTrip(trip: Trip, store: WriteStore | null = localStore()): boolean {
  if (!store) return false;
  try {
    store.setItem(TRAVEL_KEY, JSON.stringify(trip));
    return true;
  } catch {
    return false;
  }
}

export function loadTrip(store: ReadStore | null = localStore()): Trip | null {
  if (!store) return null;
  try {
    const raw = store.getItem(TRAVEL_KEY);
    if (!raw) return null;
    const parsed: unknown = JSON.parse(raw);
    return isTrip(parsed) ? parsed : null;
  } catch {
    return null;
  }
}

export function clearTrip(store: WriteStore | null = localStore()): void {
  if (!store) return;
  try {
    store.removeItem(TRAVEL_KEY);
  } catch {
    // A browser that refuses storage simply keeps the trip in memory.
  }
}
