import { describe, expect, it } from 'vitest';
import { emptyRecord, loadRecord, recordOf, saveRecord, RECORD_KEY } from './record';
import { applyScene, campaignUnit, deployable, newCampaign, restCrew, type Campaign } from './campaign';
import { newScene } from './scene';
import { buildEncounter } from '../data/npcs';
import { PREGENS } from '../data/pregens';

const soldier = () => PREGENS.find((p) => p.id === 'soldier')!;

const store = () => {
  const map = new Map<string, string>();
  return {
    map,
    getItem: (key: string) => map.get(key) ?? null,
    setItem: (key: string, value: string) => void map.set(key, value),
  };
};

describe('the record across runs', () => {
  it('counts a finished crew: runs, jobs won and lost, best week and best haul', () => {
    const c: Campaign = {
      ...newCampaign(soldier()),
      week: 5,
      scenes: [
        { name: 'A', outcome: 'won', scrap: 7 },
        { name: 'B', outcome: 'lost', scrap: 0 },
      ],
    };
    const r = recordOf(emptyRecord(), c);
    expect(r).toEqual({ runs: 1, wins: 1, losses: 1, bestWeek: 5, bestHaul: 7 });
  });

  it('keeps the best run when a later crew does worse', () => {
    const first = recordOf(emptyRecord(), { ...newCampaign(soldier()), week: 6, scenes: [{ name: 'A', outcome: 'won', scrap: 12 }] });
    const second = recordOf(first, { ...newCampaign(soldier()), week: 2, scenes: [] });
    expect(second.runs).toBe(2);
    expect(second.wins).toBe(1);
    expect(second.bestWeek).toBe(6);
    expect(second.bestHaul).toBe(12);
  });

  it('round-trips through its own storage slot and ignores junk', () => {
    const s = store();
    const r = { runs: 2, wins: 3, losses: 1, bestWeek: 4, bestHaul: 9 };
    expect(saveRecord(r, s)).toBe(true);
    expect(loadRecord(s)).toEqual(r);
    s.map.set(RECORD_KEY, 'not json');
    expect(loadRecord(s)).toEqual(emptyRecord());
  });
});

describe('a finished run', () => {
  it('ends the run when the Pilot dies, and the Medbay cannot bring them back', () => {
    const pregen = soldier();
    const base = newCampaign(pregen);
    const scene = {
      ...newScene(pregen, 'Corpo Lance', buildEncounter('corpo-lance'), 5, { unit: campaignUnit(base, pregen) }),
      status: 'lost' as const,
      phase: 'aftermath' as const,
      scrap: [],
      injury: 'death' as const,
      pilot: { ...newScene(pregen, 'Corpo Lance', buildEncounter('corpo-lance'), 5).pilot, hp: 0 },
    };
    const after = applyScene(base, pregen, scene);
    expect(after.dead).toBe(true);
    expect(deployable(after)).toBe(false);
    expect(restCrew(after, pregen)).toBe(after);
    expect(after.log.some((line) => line.text.includes('run is over'))).toBe(true);
  });

  it('keeps a living Pilot in the run after an ordinary loss', () => {
    const pregen = soldier();
    const base = newCampaign(pregen);
    const scene = {
      ...newScene(pregen, 'Corpo Lance', buildEncounter('corpo-lance'), 5, { unit: campaignUnit(base, pregen) }),
      status: 'lost' as const,
      phase: 'aftermath' as const,
      scrap: [],
      pilot: { ...newScene(pregen, 'Corpo Lance', buildEncounter('corpo-lance'), 5).pilot, hp: 4 },
    };
    expect(applyScene(base, pregen, scene).dead).toBe(false);
  });
});
