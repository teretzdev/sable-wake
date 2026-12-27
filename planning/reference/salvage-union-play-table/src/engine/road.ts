// The one choice on the road. The drive keeps its own clock, so this is a
// decision, not a delay: the crawler arrives on time whatever the crew does,
// and the choice lands on the next fight before the first shot.
import { RANGE_BANDS, hashText, rangeIndex, type RangeBand } from './core';
import { pushLine, type ScrapPile, type SceneState } from './scene';
import { ROADS, roadOption, type RoadEncounter } from '../data/road';

/** One band step, kept inside the four bands. */
const shiftBand = (band: RangeBand, steps: number): RangeBand =>
  RANGE_BANDS[Math.max(0, Math.min(RANGE_BANDS.length - 1, rangeIndex(band) + steps))];

/** The dilemma this drive offers. Dealt from the job, so a reload shows the same one. */
export function dealRoad(seed: number, key: string): RoadEncounter {
  const index = hashText(`road:${seed}:${key}`) % ROADS.length;
  return ROADS[index];
}

/**
 * Fight seconds at which the choice shows. Late enough that the drive has
 * started, early enough that a short run still sees it. Never after arrival.
 */
export const roadAt = (seconds: number): number => Math.max(4, Math.min(9, Math.round(seconds * 0.35)));

/** The road choice, as a chip the fight HUD can show. */
export function roadLabel(optionId?: string): string | null {
  const found = roadOption(optionId);
  return found ? found.option.name.toUpperCase() : null;
}

/**
 * Applies the crew's decision to the scene. Once only, before the first shot,
 * and refused once the fight is over, so a saved choice cannot stack.
 */
export function applyRoad(state: SceneState, optionId?: string | null): SceneState {
  if (state.phase !== 'scene' || state.status !== 'playing' || state.road) return state;
  const found = roadOption(optionId ?? undefined);
  if (!found) return state;
  const { option } = found;

  const base = state.units.map((u) => (u.side === 'npc' ? { ...u, range: shiftBand(u.range, option.shift ?? 0) } : u));
  const me = base.find((u) => u.id === state.playerId);
  const ahead = base.find((u) => u.side === 'npc' && !u.destroyed);

  const units =
    option.heat && me
      ? base.map((u) => (u.id === me.id ? { ...u, heat: Math.min(u.heatCap, u.heat + (option.heat ?? 0)) } : u))
      : base;

  const pilot = option.stress
    ? { ...state.pilot, stress: Math.min(state.pilot.stressCap, state.pilot.stress + option.stress) }
    : state.pilot;

  let field = state.field;
  if (option.cover && me) {
    field = {
      covers: [...(field?.covers ?? []), { id: 'road-cover', band: me.range, side: 'union' as const, kind: option.cover }],
      hazards: field?.hazards ?? [],
    };
  }
  if (option.hazard) {
    const band = option.hazardSide === 'npc' ? ahead?.range ?? 'Medium' : me?.range ?? 'Medium';
    field = {
      covers: field?.covers ?? [],
      hazards: [...(field?.hazards ?? []), { id: `road-hazard-${band}`, band, kind: option.hazard }],
    };
  }

  const scrap: ScrapPile[] = option.loot
    ? [
        ...state.scrap,
        { tech: option.loot.tech, amount: option.loot.amount, source: option.loot.source },
      ]
    : state.scrap;

  return {
    ...state,
    road: option.id,
    units,
    pilot,
    field,
    scrap,
    log: pushLine(state.log, 'system', `On the road: ${option.name}. ${option.line} ${option.effect}`),
  };
}
