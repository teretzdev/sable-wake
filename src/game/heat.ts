import type { Zone } from '../data/town';

// Rule R8 — local heat and cross-zone warrant (planning/02-zone-rules.md, planning/10-town-plan.md).
// Heat is tracked per zone (0..5). It is local: a chase in one zone stays there.
// A warrant (8 game hours) makes the law hunt you in all three zones.
// Values marked "guess" are build choices; tune them in playtest.

export const HEAT_MAX = 5; // Crackdown
export const HEAT_CHASE_AT = 3; // Wanted: a chase starts when the law sees you
export const HEAT_WARRANT_AT = 5; // Crackdown: the law posts a cross-zone warrant

export const WARRANT_GAME_HOURS = 8; // rule R8
export const CLOCK_HOURS_PER_DAY = 24;
export const CLOCK_MINUTES_PER_HOUR = 72 / CLOCK_HOURS_PER_DAY; // one game day is 72 real minutes at 1x (R29) -> 3 minutes per game hour
export const WARRANT_MINUTES = WARRANT_GAME_HOURS * CLOCK_MINUTES_PER_HOUR; // 24 minutes of play at 1x — rule R8 says about 24 minutes

export const HEAT_COOL_MINUTES = 4; // 1 heat level cools per 4 minutes of play (1x) when not chased and not in a shop — guess
export const HEAT_STEAL_KEY = 2; // taking a zone key from its landmark is theft — guess
export const HEAT_UNSTABLE_CROSS = 1; // an unstable-gate crossing is loud and public — guess
export const HEAT_TIMED_CROSS = 1; // crossing a timed gate inside its public window (R14) — guess
export const HEAT_HANDOFF = 1; // a hand-off through a timed gate is a public trade in that gate's zone (R12) — guess

export const GUARD_CATCH_RADIUS = 1.8; // world units — guess
export const SHOP_SAFE_RADIUS = 3.0; // a breacher shop and its doorstep are safe (R22); guards wait outside — guess
export const GUARD_SPEED = 5.2; // world units per second; the player walks at 7 — guess
export const GUARD_PATROL_SPEED = 2.6; // world units per second — guess
export const GUARD_LINGER_SECONDS = 8; // a chase gives up after 8 seconds at a safe shop (R22) — guess
export const HEAT_FINE_RATE = 0.2; // share of the zone's money lost when caught — guess

export const HEAT_TITLES = ['Calm', 'Noticed', 'Watched', 'Wanted', 'Hunted', 'Crackdown'];

// R9: one law slot per layer, same job, three names (10-town-plan "Who lives here").
export const LAW_NAMES: Record<Zone, string> = {
  modern: 'City Police',
  scifi: 'Grid Security',
  fantasy: 'Town Watch',
};

export function heatTitle(level: number): string {
  return HEAT_TITLES[Math.max(0, Math.min(HEAT_MAX, Math.floor(level)))];
}

export function clampHeat(level: number): number {
  return Math.max(0, Math.min(HEAT_MAX, Math.floor(level)));
}

// R29: fewer patrols in the dark half.
export function patrolCount(dark: boolean): number {
  return dark ? 1 : 2;
}
