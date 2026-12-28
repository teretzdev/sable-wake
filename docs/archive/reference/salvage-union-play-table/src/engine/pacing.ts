// Pacing rules for the live stage: how long a weapon takes to recycle, what the
// charge bar shows, and which foe the crosshair falls onto next. Pure and
// clockless — each function is handed the instant it should reason about — so
// the HUD is testable without timers, like the rest of the engine.
import { canReach } from './combat';
import type { Unit, Weapon } from './core';

/** Simulation step in milliseconds: the fight clock and the render both ride it. */
export const TICK_MS = 100;

/**
 * Seconds between opposition activations. A fight has to last long enough for
 * the brief, the mid-fight events and the outro to be read, so the opposition
 * acts on a slow clock instead of piling shots onto the crew.
 */
export const NPC_EVERY = 6;

/**
 * After any shot the whole frame has to settle before the next trigger: one
 * trigger pull at a time, so a fight is an exchange and not a burst.
 */
export const FRAME_RECYCLE = 2200;

/** Recycle time for a weapon, longer for the ones that run hot. */
export const cooldownFor = (heat = 0): number => 4400 + heat * 600;

/** How long until a weapon is ready again, never negative. */
export const cooldownLeft = (readyAt = 0, now = 0): number => Math.max(0, readyAt - now);

/** The instant a weapon becomes ready after firing at `now`. */
export const rearm = (weapon: Pick<Weapon, 'heat'> | undefined, now: number): number =>
  now + cooldownFor(weapon?.heat);

/**
 * The ready times after one shot: the weapon that fired takes its own recycle,
 * and every other weapon waits out the frame settle, so three barrels cannot
 * empty into the same target on the same breath.
 */
export function rearmVolley(
  weapons: readonly Weapon[],
  cool: Record<string, number>,
  now: number,
  firedId: string,
): Record<string, number> {
  const next: Record<string, number> = { ...cool };
  for (const weapon of weapons) {
    const own = weapon.id === firedId ? rearm(weapon, now) : now + FRAME_RECYCLE;
    next[weapon.id] = Math.max(next[weapon.id] ?? 0, own);
  }
  return next;
}

/** 0–100 for the charge bar: empty the moment it fires, full when it is ready. */
export const weaponCharge = (
  weapon: Pick<Weapon, 'heat'> | undefined,
  readyAt = 0,
  now = 0,
): number => {
  const left = cooldownLeft(readyAt, now);
  if (left === 0) return 100;
  return Math.max(0, 100 - (left / cooldownFor(weapon?.heat)) * 100);
};

/**
 * Whether pulling the trigger does anything: the reactor is up, the weapon is
 * recycled (or the Overdrive surge is burning), the target is live and in reach.
 */
export const canFire = (
  weapon: Weapon,
  me: Unit,
  target: Unit | null | undefined,
  readyAt = 0,
  now = 0,
): boolean => {
  if (me.shutdown) return false;
  // A Reactor Overdrive banks one action: the next shot skips its recycle.
  const ready = me.extraAction === true || cooldownLeft(readyAt, now) === 0;
  return ready && !!target && !target.destroyed && !target.inoperable && canReach(weapon, me, target);
};

/**
 * Advances the opposition clock by real elapsed seconds and reports how many
 * activations are due. The remainder is kept, so a slow frame does not push the
 * 6 s cadence out of step with the wall clock.
 */
export function npcTick(clock: number, dtSeconds: number, every = NPC_EVERY): { clock: number; volleys: number } {
  if (dtSeconds <= 0) return { clock, volleys: 0 };
  const total = clock + dtSeconds;
  const volleys = Math.floor(total / every);
  return { clock: total - volleys * every, volleys };
}

/** The crosshair after a kill: the same foe while it stands, else the next live one. */
export const retarget = (units: readonly Unit[], targetId: string | null): string | null => {
  const current = targetId ? units.find((u) => u.id === targetId) : undefined;
  if (current && !current.destroyed && !current.inoperable) return current.id;
  const next = units.find((u) => u.side === 'npc' && !u.destroyed && !u.inoperable);
  return next?.id ?? null;
};
