import { describe, expect, it } from 'vitest';
import { PREGENS } from '../data/pregens';
import { ENCOUNTERS, buildEncounter } from '../data/npcs';
import { ROADS } from '../data/road';
import { newScene, type SceneState } from './scene';
import { applyRoad, dealRoad, roadAt, roadLabel } from './road';
import { loadTrip, planTrip, saveTrip } from './travel';

const soldier = () => PREGENS.find((p) => p.id === 'soldier')!;

const scene = (): SceneState => {
  const pregen = soldier();
  const encounter = ENCOUNTERS[0];
  const base = newScene(pregen, encounter.name, buildEncounter(encounter.id), 7);
  // Put the opposition out at Long, so a shift in either direction is visible.
  return { ...base, units: base.units.map((u) => (u.side === 'npc' ? { ...u, range: 'Long' } : u)) };
};

const npcBands = (state: SceneState) => state.units.filter((u) => u.side === 'npc').map((u) => u.range);
const me = (state: SceneState) => state.units.find((u) => u.id === state.playerId)!;

describe('the choice on the road', () => {
  it('deals the same dilemma for the same drive, and a real one for every seed', () => {
    const first = dealRoad(42, 'toll-road');
    expect(dealRoad(42, 'toll-road')).toBe(first);
    for (let seed = 0; seed < 40; seed++) {
      expect(ROADS).toContain(dealRoad(seed, 'dead-relay'));
    }
    const seen = new Set(Array.from({ length: 40 }, (_, seed) => dealRoad(seed, 'x').id));
    expect(seen.size).toBeGreaterThan(1);
  });

  it('offers two ways through, each with a named trade', () => {
    for (const road of ROADS) {
      expect(road.options).toHaveLength(2);
      expect(new Set(road.options.map((o) => o.id)).size).toBe(2);
      for (const option of road.options) {
        expect(option.effect.length).toBeGreaterThan(20);
      }
    }
  });

  it('shows the choice inside the drive, never after arrival', () => {
    for (const seconds of [24, 30, 44]) {
      const at = roadAt(seconds);
      expect(at).toBeGreaterThanOrEqual(4);
      expect(at).toBeLessThanOrEqual(9);
      expect(at).toBeLessThan(seconds);
    }
  });

  it('takes the flats: they start a band out, soft ground under the crew', () => {
    const after = applyRoad(scene(), 'cut-taken');
    expect(npcBands(after).every((band) => band === 'Far')).toBe(true);
    expect(npcBands(after)).not.toEqual(npcBands(scene()));
    expect(after.field?.hazards.some((h) => h.band === me(after).range)).toBe(true);
    expect(after.road).toBe('cut-taken');
  });

  it('pulls a live core: scrap on the deck, heat in the reactor', () => {
    const after = applyRoad(scene(), 'core-cut');
    expect(me(after).heat).toBe(me(scene()).heat + 3);
    expect(after.scrap.some((pile) => pile.source === 'Core off the wreck' && pile.tech === 2)).toBe(true);
  });

  it('rams the gate: they start closer, the gate is cover at the crew band', () => {
    const after = applyRoad(scene(), 'gate-rammed');
    expect(npcBands(after).every((band) => band === 'Medium')).toBe(true);
    expect(after.field?.covers.some((c) => c.side === 'union' && c.band === me(after).range && c.kind === 'wreck')).toBe(true);
  });

  it('loads Stress when the crew talks or winches', () => {
    expect(applyRoad(scene(), 'gate-talked').pilot.stress).toBe(1);
    expect(applyRoad(scene(), 'hauler-winched').pilot.stress).toBe(1);
  });

  it('applies one choice only, and refuses anything it cannot read', () => {
    const once = applyRoad(scene(), 'cut-taken');
    expect(applyRoad(once, 'gate-rammed')).toBe(once);
    expect(applyRoad(scene(), 'no-such-option')).toEqual(scene());
    expect(applyRoad(scene(), null)).toEqual(scene());
    const done: SceneState = { ...scene(), status: 'won', phase: 'aftermath' };
    expect(applyRoad(done, 'cut-taken')).toEqual(done);
  });

  it('saves the choice with the drive, so a reload keeps it', () => {
    const store = new Map<string, string>();
    const mem = {
      getItem: (k: string) => store.get(k) ?? null,
      setItem: (k: string, v: string) => void store.set(k, v),
      removeItem: (k: string) => void store.delete(k),
    };
    const trip = planTrip({
      encounterId: 'toll-road',
      seed: 5,
      from: 'exterior',
      to: 'The Rust Chapel',
      siteId: 'rust-chapel',
      week: 1,
      now: 1000,
    });
    saveTrip(trip, mem);
    expect(loadTrip(mem)?.roadOption ?? null).toBeNull();
    // The clock is untouched by the choice: same deadline, same seconds.
    saveTrip({ ...trip, roadOption: 'cut-taken' }, mem);
    const back = loadTrip(mem);
    expect(back?.roadOption).toBe('cut-taken');
    expect(back?.deadline).toBe(trip.deadline);
    expect(back?.seconds).toBe(trip.seconds);
  });

  it('reads the choice as a chip for the fight HUD', () => {
    expect(roadLabel('cut-taken')).toBe('TAKE THE FLATS');
    expect(roadLabel(undefined)).toBeNull();
  });
});
