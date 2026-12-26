// The two ends of a job, as rules: an intro moves the ground and the crew before
// the first shot, an outro decides what comes home. Pure, so the same choice
// always reads the same way.
import { RANGE_BANDS, rangeIndex, type RangeBand } from './core';
import { pushLine, type ScrapPile, type SceneState } from './scene';
import { INTROS, OUTROS, type Intro, type Outro } from '../data/frames';

export type IntroId =
  | 'quiet'
  | 'scouted'
  | 'ambush'
  | 'dust-cover'
  | 'night-run'
  | 'hammer-gate'
  | 'salvage-first'
  | 'shell-ground'
  | 'bluff'
  | 'flank'
  | 'barrage'
  | 'no-quarter'
  | 'barrow-market'
  | 'barrow-crates'
  | 'salt-run'
  | 'salt-barge'
  | 'chapel-bell'
  | 'chapel-plate'
  | 'relay-listen'
  | 'relay-blind'
  | 'yard-paper'
  | 'yard-gate';

export type OutroId =
  | 'field'
  | 'strip'
  | 'handover'
  | 'tow'
  | 'patch'
  | 'bury'
  | 'prisoners'
  | 'sell-site'
  | 'vanished'
  | 'crew-share'
  | 'parts'
  | 'mediator';

export const introById = (id?: IntroId): Intro => INTROS.find((i) => i.id === id) ?? INTROS[0];

/** The intros a job offers: the shared ones, plus the ones only this site knows. */
export const introsFor = (site?: string): Intro[] =>
  INTROS.filter((intro) => !intro.site || intro.site === site);

export const outroById = (id?: OutroId): Outro => OUTROS.find((o) => o.id === id) ?? OUTROS[0];

/** One band step, kept inside the four bands. */
export const shiftBand = (band: RangeBand, steps: number): RangeBand =>
  RANGE_BANDS[Math.max(0, Math.min(RANGE_BANDS.length - 1, rangeIndex(band) + steps))];

/**
 * Sets how the crew goes in: the opposition moves, the crew carries its gear
 * and its nerves, and the ground changes to match. Refused once the fight is
 * over, and applied once, so a double press cannot stack the trade.
 */
export function applyIntro(state: SceneState, id: IntroId): SceneState {
  if (state.phase !== 'scene' || state.status !== 'playing') return state;
  const intro = introById(id);
  if (state.intro === intro.id) return state;

  const base = state.introBase ?? Object.fromEntries(state.units.map((u) => [u.id, u.range]));
  let units = state.units.map((u) =>
    u.side === 'npc' && base[u.id] ? { ...u, range: shiftBand(base[u.id], intro.shift) } : u,
  );
  const me = units.find((u) => u.id === state.playerId);
  const ahead = units.find((u) => u.side === 'npc' && !u.destroyed);

  if (intro.heat && me) {
    units = units.map((u) =>
      u.id === me.id ? { ...u, heat: Math.min(u.heatCap, u.heat + (intro.heat ?? 0)) } : u,
    );
  }

  const pilot = intro.stress
    ? { ...state.pilot, stress: Math.min(state.pilot.stressCap, state.pilot.stress + intro.stress) }
    : state.pilot;

  let field = state.field;
  if (intro.cover && me) {
    field = {
      covers: [...(field?.covers ?? []), { id: 'intro-cover', band: me.range, side: 'union' as const, kind: intro.cover }],
      hazards: field?.hazards ?? [],
    };
  }
  if (intro.hazard) {
    const band = intro.hazardSide === 'npc' ? ahead?.range ?? 'Medium' : me?.range ?? 'Medium';
    field = {
      covers: field?.covers ?? [],
      hazards: [...(field?.hazards ?? []), { id: `intro-hazard-${band}`, band, kind: intro.hazard }],
    };
  }

  const scrap: ScrapPile[] = intro.loot
    ? [...state.scrap, { tech: intro.loot.tech, amount: intro.loot.amount, source: 'Found on the way in' }]
    : state.scrap;

  return {
    ...state,
    intro: intro.id,
    introBase: base,
    units,
    pilot,
    field,
    scrap,
    log: pushLine(state.log, 'system', `Going in: ${intro.name}. ${intro.line}`),
  };
}

/** What the field gives up, after the outro the crew chose. */
export function outroSalvage(piles: ScrapPile[], id?: OutroId): ScrapPile[] {
  const outro = outroById(id);
  if (outro.salvage === 1) return piles;
  return piles.map((pile) => ({ ...pile, amount: Math.max(0, Math.round(pile.amount * outro.salvage)) }));
}

/** Scrap taken on top of the wrecks, if the outro says so. */
export const outroFlat = (id?: OutroId): { tech: number; amount: number } | null => outroById(id).flat ?? null;

/** Structure the crew welded on from the wrecks. */
export const outroRepair = (id?: OutroId): number => outroById(id).repair ?? 0;

export const outroStress = (id?: OutroId): number => outroById(id).stress;

export const outroStanding = (id?: OutroId): number => outroById(id).standing;
