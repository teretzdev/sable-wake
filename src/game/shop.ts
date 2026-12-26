// Shop rank, key gate and job lookup. Engine-free.

import { getJobs, rankForJobs, type JobDef } from '../data/jobs';
import { GATES, type GateDef, type Zone } from '../data/town';

export const ZONE_KEY_GATE: Record<Zone, string> = { modern: 'B02', scifi: 'B05', fantasy: 'B06' };

export function shopRankFor(jobsDone: number): 1 | 2 | 3 {
  return rankForJobs(jobsDone);
}

export function zoneKeyGateFor(zone: Zone): GateDef | undefined {
  return GATES.find((g) => g.id === ZONE_KEY_GATE[zone]);
}

export function jobForDay(zone: Zone, id: string, day: number): JobDef | undefined {
  return getJobs(zone, day).find((j) => j.id === id);
}
