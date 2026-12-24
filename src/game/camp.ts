// Camp and crawler rules (build order step 4: planning/23-raid-basis.md).
// Engine-free: plain state changes over ../data/camp and ../game/raid.

import {
  CAMP_GOALS,
  CAMP_KITS,
  GARAGE_COST,
  STARTER_STASH,
  type CampKit,
  type CampStash,
  type GoalId,
  type KitId,
} from '../data/camp';
import { LOOT_META, type LootKind } from '../data/raid';
import type { RaidResult } from './raid';

export interface CampState {
  kit: KitId;
  goal: GoalId;
  stash: CampStash;
  raids: number;
  escaped: number;
  goalDone: number;
}

export function createCampState(): CampState {
  return {
    kit: 'scout',
    goal: 'any',
    stash: { ...STARTER_STASH },
    raids: 0,
    escaped: 0,
    goalDone: 0,
  };
}

// Read a saved camp back; anything missing or wrong falls back to a fresh camp.
export function parseCampState(raw: unknown): CampState {
  const fresh = createCampState();
  if (!raw || typeof raw !== 'object') return fresh;
  const o = raw as Record<string, unknown>;
  const out = fresh;
  if (typeof o.kit === 'string' && CAMP_KITS.some((k) => k.id === o.kit)) out.kit = o.kit as KitId;
  if (typeof o.goal === 'string' && CAMP_GOALS.some((g) => g.id === o.goal)) out.goal = o.goal as GoalId;
  if (o.stash && typeof o.stash === 'object') {
    const st = o.stash as Record<string, unknown>;
    for (const k of ['common', 'rare', 'heavy', 'fuel', 'mecha'] as const) {
      const v = Number(st[k]);
      if (Number.isFinite(v) && v >= 0) out.stash[k] = Math.floor(v);
    }
  }
  for (const k of ['raids', 'escaped', 'goalDone'] as const) {
    const v = Number(o[k]);
    if (Number.isFinite(v) && v >= 0) out[k] = Math.floor(v);
  }
  return out;
}

export function kitById(id: KitId): CampKit {
  return CAMP_KITS.find((k) => k.id === id) ?? CAMP_KITS[0];
}

export function goalById(id: GoalId): (typeof CAMP_GOALS)[number] {
  return CAMP_GOALS.find((g) => g.id === id) ?? CAMP_GOALS[0];
}

// Can the Garage build one mecha from the stash?
export function canBuildMecha(camp: CampState): boolean {
  return (
    camp.stash.heavy >= GARAGE_COST.heavy && camp.stash.rare >= GARAGE_COST.rare && camp.stash.fuel >= GARAGE_COST.fuel
  );
}

// Build one mecha: spend the parts, add one mecha to the Garage.
export function buildMecha(camp: CampState): boolean {
  if (!canBuildMecha(camp)) return false;
  camp.stash.heavy -= GARAGE_COST.heavy;
  camp.stash.rare -= GARAGE_COST.rare;
  camp.stash.fuel -= GARAGE_COST.fuel;
  camp.stash.mecha += 1;
  return true;
}

// Take one mecha out of the Garage to bring into a raid. Returns false when the Garage is empty.
export function takeMecha(camp: CampState): boolean {
  if (camp.stash.mecha <= 0) return false;
  camp.stash.mecha -= 1;
  return true;
}

export function stashAddLoot(stash: CampStash, kinds: LootKind[]): void {
  for (const k of kinds) {
    const bag = LOOT_META[k].bag;
    if (bag === 'small') {
      if (k === 'rare') stash.rare += 1;
      else stash.common += 1;
    } else if (k === 'fuel') {
      stash.fuel += 1;
    } else {
      stash.heavy += 1;
    }
  }
}

// The raid goal is met by this result?
export function goalMet(goal: GoalId, result: RaidResult | null, escaped: boolean): boolean {
  if (!result || !escaped) return false;
  if (goal === 'any') return result.keptSmall.length + result.keptHeavy.length > 0 || result.mecha !== 'none';
  if (goal === 'rare2') return result.keptSmall.filter((k) => k === 'rare').length >= 2;
  return result.mecha === 'old';
}

// Apply a finished raid to the camp: keep the loot on escape, return the mecha when you ride out.
// Returns log lines for the result and the goal.
export function applyRaidResult(
  camp: CampState,
  escaped: boolean,
  result: RaidResult | null,
  goal: GoalId,
): { goalOk: boolean; lines: string[] } {
  const lines: string[] = [];
  camp.raids += 1;
  if (escaped && result) {
    camp.escaped += 1;
    const count = result.keptSmall.length + result.keptHeavy.length;
    stashAddLoot(camp.stash, [...result.keptSmall, ...result.keptHeavy]);
    if (result.mecha !== 'none') {
      camp.stash.mecha += 1;
      lines.push(`Crawler stash: +${count} items, mecha back in the Garage (${camp.stash.mecha}).`);
    } else if (count > 0) {
      lines.push(`Crawler stash: +${count} items. Any mecha you left in the depot is lost.`);
    } else {
      lines.push('Crawler stash: nothing kept. Any mecha you left in the depot is lost.');
    }
  } else {
    lines.push('Crawler stash: raid lost. Bag, mecha and kit are gone.');
  }
  const ok = goalMet(goal, result, escaped);
  if (ok) {
    camp.goalDone += 1;
    lines.push(`Goal done: ${goalById(goal).name}.`);
  } else {
    lines.push(`Goal not done: ${goalById(goal).name}.`);
  }
  return { goalOk: ok, lines };
}
