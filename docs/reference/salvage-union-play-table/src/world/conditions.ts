// The sky over the wastes. The week decides the light and the weather, so the
// same run always walks into the same sky, and the hub, the rooms and the field
// all agree about it. Pure: no three.js, no React.

export type TimeOfDay = 'day' | 'dusk' | 'night';
export type Weather = 'clear' | 'dust';

export interface Conditions {
  time: TimeOfDay;
  weather: Weather;
}

/** Week one is the graded dusk the imported art was painted for. */
const TIMES: TimeOfDay[] = ['dusk', 'night', 'day'];

export function conditionsFor(week: number): Conditions {
  const w = Math.max(1, Math.floor(week));
  return {
    time: TIMES[(w - 1) % TIMES.length],
    // Every fourth week the wind gets up and the dust comes across.
    weather: w % 4 === 0 ? 'dust' : 'clear',
  };
}

/** Dark enough that a shot needs lamps, or a scanner, to be sure of it. */
export const isDark = (c: Conditions): boolean => c.time === 'night' || c.weather === 'dust';

export const conditionLabel = (c: Conditions): string => {
  const time = c.time === 'day' ? 'Day' : c.time === 'dusk' ? 'Dusk' : 'Night';
  return c.weather === 'dust' ? `${time} · dust storm` : time;
};

/** The System that lights the field. */
export const LAMPS = 'Floodlights';
/** Modules that read the field instead of lighting it. */
const SCANNERS = ['Survey Scanner', 'Damage Assessor', 'Comms Tapper'];

/**
 * How much harder a shot is in this light: 2 when it is dark and nothing lights
 * the field, 0 when the Floodlights are mounted or a Scanner has read it.
 */
export function darkPenalty(c: Conditions, gear: string[], usedGear: string[] = []): number {
  if (!isDark(c)) return 0;
  if (gear.includes(LAMPS)) return 0;
  if (usedGear.some((name) => SCANNERS.includes(name))) return 0;
  return 2;
}

/** The word the HUD uses for the dark. */
export const darkWord = (c: Conditions): string => (c.weather === 'dust' ? 'dust' : 'night');
