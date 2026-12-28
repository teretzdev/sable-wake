// One seeded job a day. The date decides the encounter and the dice seed, so
// everyone who plays on the same day gets the same fight. No server: the day is
// read from the UTC date and hashed into the same seed everywhere.
import { hashText } from './core';
import { ENCOUNTERS } from '../data/npcs';

export interface DailyJob {
  /** UTC date the job belongs to, YYYY-MM-DD. */
  date: string;
  encounterId: string;
  name: string;
  seed: number;
}

export const dailyDate = (now = Date.now()): string => new Date(now).toISOString().slice(0, 10);

export function dailyJob(now = Date.now()): DailyJob {
  const date = dailyDate(now);
  const encounter = ENCOUNTERS[hashText(`daily-job:${date}`) % ENCOUNTERS.length];
  return {
    date,
    encounterId: encounter.id,
    name: encounter.name,
    seed: 10000 + (hashText(`daily-seed:${date}`) % 90000),
  };
}
