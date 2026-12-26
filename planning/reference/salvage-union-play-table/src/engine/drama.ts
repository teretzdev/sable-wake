// The two hits worth slowing down for: a critical, and the hit that ends the
// fight. Pure, so the rule is testable and the view only has to play it.
import type { SceneState } from './scene';
import type { Shot } from './realtime';

export type BeatKind = 'critical' | 'finish';

export interface Beat {
  kind: BeatKind;
  /** The unit that took the hit, so the camera can find it. */
  target: string;
  /** Who fired the shot. */
  by: 'union' | 'npc';
  weapon: string;
  /** How long the beat holds, in milliseconds. The fight clock slows for it. */
  holdMs: number;
}

/** A finish holds longer than a critical: it is the end of the job. */
export const BEAT_HOLD: Record<BeatKind, number> = { critical: 1200, finish: 1700 };

/** Shots that did not land earn no beat. */
const LANDED: Shot['band'][] = ['tough', 'success', 'nailed'];

/** The label the HUD prints over the beat. */
export const beatLabel = (kind: BeatKind, won: boolean): string =>
  kind === 'finish' ? (won ? 'FIELD CLEAR' : 'DRIVEN OFF') : 'CRITICAL HIT';

/**
 * Whether a shot earns a beat. A critical is a natural 20 on a living target;
 * a finish is the shot after which the fight is no longer playing.
 */
export function beatFor(before: SceneState, after: SceneState, shot: Shot | null): Beat | null {
  if (!shot || !LANDED.includes(shot.band)) return null;
  // A shot after the fight is over is not the shot that ended it.
  if (before.phase !== 'scene' || before.status !== 'playing') return null;
  const hit = before.units.find((u) => u.id === shot.to);
  if (!hit || hit.destroyed || hit.inoperable) return null;

  const ended = after.phase !== 'scene' || after.status !== 'playing';
  const kind: BeatKind | null = ended ? 'finish' : shot.band === 'nailed' ? 'critical' : null;
  if (!kind) return null;

  return { kind, target: shot.to, by: shot.by, weapon: shot.weapon, holdMs: BEAT_HOLD[kind] };
}
