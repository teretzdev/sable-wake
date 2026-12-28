// The ground the fight stands on: cover in the range bands, and bad ground that
// bites. Pure and seeded, so a job always lays out the same field, and the
// rules for using it live here rather than in the view.
import { RANGE_BANDS, hashText, nextRandom, type RangeBand, type Weapon } from './core';

export type CoverKind = 'wreck' | 'wall' | 'rock' | 'crest';
export type HazardKind = 'fire' | 'unstable';

/** A piece of cover one side can kneel behind, in one range band. */
export interface Cover {
  id: string;
  band: RangeBand;
  side: 'union' | 'npc';
  kind: CoverKind;
}

/** Ground that hurts whoever stands in it. It does not pick a side. */
export interface Hazard {
  id: string;
  band: RangeBand;
  kind: HazardKind;
}

export interface Field {
  covers: Cover[];
  hazards: Hazard[];
}

/** What a piece of cover takes off an incoming shot. */
export const COVER_SAVE: Record<CoverKind, number> = { wreck: 2, wall: 2, rock: 1, crest: 1 };

/** How the cover reads in the feed. */
export const COVER_WORD: Record<CoverKind, string> = {
  wreck: 'The wreck',
  wall: 'The wall',
  rock: 'The rocks',
  crest: 'The crest',
};

/** Weapons that go over or around cover. */
const IGNORES_COVER = ['Area Effect', 'Snipe'];

/** What one hazard tick costs, in SP for a Mech or HP for a Pilot or creature. */
export const HAZARD_DAMAGE: Record<HazardKind, number> = { fire: 2, unstable: 1 };

/** How the bad ground reads in the feed. */
export const HAZARD_WORD: Record<HazardKind, string> = {
  fire: 'Burning ground',
  unstable: 'Unstable ground',
};

/** Seconds between hazard ticks. */
export const HAZARD_EVERY = 4;

const pick = <T,>(list: T[], r: number): T => list[Math.min(list.length - 1, Math.floor(r * list.length))];

/**
 * Lays out a field for one job. Each band can hold cover for the opposition
 * (the far side, where they dig in) and for the Union (the near side, which the
 * crew reaches by closing). Both sides always get at least one piece, or the
 * fight is a shooting gallery.
 */
export function buildField(seed: number, id: string): Field {
  let state = (seed ^ hashText(id)) >>> 0;
  const roll = (): number => {
    const [value, next] = nextRandom(state);
    state = next;
    return value;
  };

  const covers: Cover[] = [];
  const hazards: Hazard[] = [];
  let n = 0;

  for (const band of RANGE_BANDS) {
    if (roll() < 0.6) {
      covers.push({ id: `c${n++}`, band, side: 'npc', kind: pick<CoverKind>(['rock', 'rock', 'wall', 'wreck'], roll()) });
    }
    if (roll() < 0.45) {
      covers.push({ id: `c${n++}`, band, side: 'union', kind: pick<CoverKind>(['crest', 'rock', 'wreck'], roll()) });
    }
    if (roll() < 0.4) {
      hazards.push({ id: `h${n++}`, band, kind: roll() < 0.6 ? 'fire' : 'unstable' });
    }
  }

  if (!covers.some((c) => c.side === 'union')) {
    covers.push({ id: 'c-near', band: pick(RANGE_BANDS, roll()), side: 'union', kind: 'rock' });
  }
  if (!covers.some((c) => c.side === 'npc')) {
    covers.push({ id: 'c-far', band: pick(RANGE_BANDS, roll()), side: 'npc', kind: 'wall' });
  }

  return { covers, hazards };
}

/** The best cover a side holds in a band, if any. */
export function coverAt(field: Field | undefined, band: RangeBand, side: 'union' | 'npc'): Cover | null {
  if (!field) return null;
  const here = field.covers.filter((c) => c.band === band && c.side === side);
  if (!here.length) return null;
  return here.reduce((best, c) => (COVER_SAVE[c.kind] > COVER_SAVE[best.kind] ? c : best));
}

export interface CoverSave {
  amount: number;
  cover: Cover;
  /** True when the weapon's traits go straight past it. */
  ignored: boolean;
}

/** Points a target's cover takes off a shot from the other side. */
export function coverSave(weapon: Weapon, field: Field | undefined, band: RangeBand, side: 'union' | 'npc'): CoverSave | null {
  const cover = coverAt(field, band, side);
  if (!cover) return null;
  const ignored = weapon.traits.some((t) => IGNORES_COVER.some((i) => t.startsWith(i)));
  return { amount: ignored ? 0 : COVER_SAVE[cover.kind], cover, ignored };
}

/** The bad ground in a band, if any. */
export function hazardAt(field: Field | undefined, band: RangeBand): Hazard | null {
  if (!field) return null;
  return field.hazards.find((h) => h.band === band) ?? null;
}

/** What standing in this hazard costs when the clock comes round. */
export const hazardDamage = (hazard: Hazard): number => HAZARD_DAMAGE[hazard.kind];
