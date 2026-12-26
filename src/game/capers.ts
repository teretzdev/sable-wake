// Caper progress rules (planning/14-capers.md). Engine-free.

import { CAPERS, type CaperDef, type CaperStage } from '../data/lab';
import type { Zone } from '../data/town';
import { countItem, type Stack } from './inventory';

export interface CaperProgress {
  caper: CaperStage;
  caperIndex: number;
  caperJobs: Record<Zone, boolean>;
  voucher: boolean; // Kestrel static voucher from Caper 1 (jammer part)
  jars: number; // filled storm jars
  bag: Stack[];
}

export function currentCaper(p: CaperProgress): CaperDef {
  return CAPERS[p.caperIndex] ?? CAPERS[0];
}

export function nextCaper(p: CaperProgress): CaperDef | null {
  return CAPERS[p.caperIndex + 1] ?? null;
}

export function jobsDoneCount(p: CaperProgress): number {
  return currentCaper(p).jobs.filter((j) => p.caperJobs[j.zone]).length;
}

export function caperAllDone(p: CaperProgress): boolean {
  return currentCaper(p).jobs.every((j) => p.caperJobs[j.zone]);
}

// What the next caper still needs before it can start (Caper 2: jammer parts and a filled Night Jar).
export function nextCaperBlockReason(p: CaperProgress): string | null {
  const next = nextCaper(p);
  if (!next) return null;
  if (next.id === 'family-recipe') {
    if (!p.voucher) return 'needs the Kestrel static voucher from Caper 1 (jammer part)';
    if (countItem(p.bag, 'copper-wire') < 1) return 'needs copper wire (Modern shop, $10) for the jammer';
    if (p.jars < 1) return 'needs 1 storm charge in a jar to fill the Night Jar';
  }
  return null;
}
