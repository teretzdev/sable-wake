import { describe, expect, it } from 'vitest';
import { PREGENS } from '../data/pregens';
import { ENCOUNTERS, buildEncounter } from '../data/npcs';
import { newScene, type SceneState } from './scene';
import type { Shot } from './realtime';
import { BEAT_HOLD, beatFor, beatLabel } from './drama';

const soldier = () => PREGENS.find((p) => p.id === 'soldier')!;

const scene = (): SceneState => {
  const encounter = ENCOUNTERS[0];
  return newScene(soldier(), encounter.name, buildEncounter(encounter.id), 9);
};

/** A clean scene, plus the id of a hostile standing in it. */
const setup = () => {
  const base = scene();
  const npcId = base.units.find((u) => u.side === 'npc')!.id;
  const shot = (over: Partial<Shot> = {}): Shot => ({
    from: base.playerId,
    to: npcId,
    roll: 14,
    band: 'success',
    weapon: 'Autocannon',
    by: 'union',
    ...over,
  });
  return { base, npcId, shot };
};

describe('the beat a hit earns', () => {
  it('gives a critical its own beat, mid-fight', () => {
    const { base, npcId, shot } = setup();
    const beat = beatFor(base, base, shot({ band: 'nailed', roll: 20 }));
    expect(beat?.kind).toBe('critical');
    expect(beat?.holdMs).toBe(BEAT_HOLD.critical);
    expect(beat?.target).toBe(npcId);
  });

  it('gives the hit that ends the fight a longer beat', () => {
    const { base, shot } = setup();
    const after: SceneState = { ...base, phase: 'aftermath', status: 'won' };
    const beat = beatFor(base, after, shot());
    expect(beat?.kind).toBe('finish');
    expect(beat?.holdMs).toBeGreaterThan(BEAT_HOLD.critical);
  });

  it('keeps the beat on a miss, a dead target, or a fight already over', () => {
    const { base, npcId, shot } = setup();
    expect(beatFor(base, base, shot({ band: 'failure', roll: 4 }))).toBeNull();
    expect(beatFor(base, base, shot({ band: 'cascade', roll: 1 }))).toBeNull();
    expect(beatFor(base, base, null)).toBeNull();

    const dead: SceneState = {
      ...base,
      units: base.units.map((u) => (u.id === npcId ? { ...u, destroyed: true } : u)),
    };
    expect(beatFor(dead, dead, shot())).toBeNull();

    const over: SceneState = { ...base, phase: 'aftermath', status: 'won' };
    expect(beatFor(over, over, shot())).toBeNull();
  });

  it('reads as a label the HUD can print', () => {
    expect(beatLabel('critical', true)).toBe('CRITICAL HIT');
    expect(beatLabel('finish', true)).toBe('FIELD CLEAR');
    expect(beatLabel('finish', false)).toBe('DRIVEN OFF');
  });
});
