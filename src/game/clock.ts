import type { GateDef, Zone } from '../data/town';

// Game clock: one day is 72 minutes of play at 1x. 36 light, then 36 dark (R29).
// At 1x, one real second is one game minute.
export const DAY_MINUTES = 72;
export const HALF_DAY = 36;
export const CHANNEL_SECONDS = 4; // rule R13
export const KEY_RECHARGE_MINUTES = 10; // rule R15
export const DOWNED_SECONDS = 30; // rule R19
export const MAX_HEALTH = 100;
export const HAZARD_DPS = 10; // health lost per second without the matching ward (R16) — guess
export const HAZARD_RADIUS = 5.5; // world units around an unstable gate in its hazard zone — guess
export const FALL_CURRENCY_LOSS = 0.1; // rule R20

export function dayNumber(elapsed: number): number {
  return Math.floor(elapsed / DAY_MINUTES) + 1;
}

export function timeOfDay(elapsed: number): number {
  return ((elapsed % DAY_MINUTES) + DAY_MINUTES) % DAY_MINUTES;
}

export function isDark(elapsed: number): boolean {
  return timeOfDay(elapsed) >= HALF_DAY;
}

// Mission-style clock: minutes:seconds since the start of the day, 00:00 to 72:00.
export function formatDayClock(elapsed: number): string {
  const t = timeOfDay(elapsed);
  const whole = Math.floor(t);
  const secs = Math.floor((t - whole) * 60);
  return `${String(whole).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
}

export function formatMMSS(minutes: number): string {
  const total = Math.max(0, Math.ceil(minutes * 60 - 1e-6));
  const m = Math.floor(total / 60);
  const s = total % 60;
  return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
}

export interface GateStatus {
  open: boolean;
  remaining: number; // game minutes left in the open window
  nextIn: number; // game minutes until the next window opens
}

export function gateStatus(gate: GateDef, elapsed: number): GateStatus {
  const period = gate.period ?? 0;
  const window = gate.window ?? 0;
  const first = gate.first ?? 0;
  if (period <= 0 || window <= 0) return { open: false, remaining: 0, nextIn: 0 };
  const k = Math.floor((elapsed - first) / period);
  for (let kk = Math.max(0, k - 1); kk <= k + 2; kk++) {
    const start = first + kk * period;
    if (elapsed >= start && elapsed < start + window) {
      return { open: true, remaining: start + window - elapsed, nextIn: 0 };
    }
  }
  const nextK = Math.max(0, Math.ceil((elapsed - first) / period));
  let next = first + nextK * period;
  if (next <= elapsed + 1e-9) next += period;
  return { open: false, remaining: 0, nextIn: Math.max(0, next - elapsed) };
}

// Rule R30: skip to the next dawn or dusk.
export function nextDawnOrDusk(elapsed: number): number {
  const t = timeOfDay(elapsed);
  const dayStart = elapsed - t;
  return t < HALF_DAY ? dayStart + HALF_DAY : dayStart + DAY_MINUTES;
}

// Storm windows (Fantasy 34:00, Sci-fi 40:00, Modern 46:00) within each day.
const STORM_WINDOW_STARTS = [34, 40, 46];

// Each layer has one storm window of 6 game minutes per day (13-evil-lab, 15-solo-tune-capers-1-3):
// Fantasy 34:00-40:00, Sci-fi 40:00-46:00, Modern 46:00-52:00. Windows do not overlap.
export const STORM_WINDOW_LENGTH = 6;
export const STORM_WINDOW_START: Record<Zone, number> = { fantasy: 34, scifi: 40, modern: 46 };

export function stormWindowAt(zone: Zone, elapsed: number): boolean {
  const t = timeOfDay(elapsed);
  const start = STORM_WINDOW_START[zone];
  return t >= start && t < start + STORM_WINDOW_LENGTH;
}

// The layer whose storm window is open at the given time, or null on a clear sky.
export function openStormWindowAt(elapsed: number): Zone | null {
  for (const z of ['fantasy', 'scifi', 'modern'] as Zone[]) if (stormWindowAt(z, elapsed)) return z;
  return null;
}

// Skip to the start of the next storm window at or after the given time.
export function nextStormWindow(elapsed: number): number {
  const t = timeOfDay(elapsed);
  const dayStart = elapsed - t;
  for (const s of STORM_WINDOW_STARTS) {
    if (s > t + 1e-9) return dayStart + s;
  }
  return dayStart + DAY_MINUTES + STORM_WINDOW_STARTS[0];
}

// Skip to the next dusk (HALF_DAY) at or after the given time.
export function nextDusk(elapsed: number): number {
  const t = timeOfDay(elapsed);
  const dayStart = elapsed - t;
  return t < HALF_DAY ? dayStart + HALF_DAY : dayStart + DAY_MINUTES + HALF_DAY;
}
