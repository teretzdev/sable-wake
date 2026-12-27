import { describe, expect, it } from 'vitest';
import { PREGENS } from '../data/pregens';
import { ENCOUNTERS, buildEncounter } from '../data/npcs';
import { newScene, type SceneState } from './scene';
import { applyIntro, introsFor, outroById, outroFlat, outroRepair, outroSalvage, outroStress, shiftBand } from './framing';
import { INTROS, OUTROS } from '../data/frames';

const soldier = () => PREGENS.find((p) => p.id === 'soldier')!;

const scene = (): SceneState => {
  const pregen = soldier();
  const encounter = ENCOUNTERS[0];
  const base = newScene(pregen, encounter.name, buildEncounter(encounter.id), 7);
  // Put the opposition out at Long, so a shift in either direction is visible.
  return { ...base, units: base.units.map((u) => (u.side === 'npc' ? { ...u, range: 'Long' } : u)) };
};

const npcBands = (state: SceneState) => state.units.filter((u) => u.side === 'npc').map((u) => u.range);

describe('how a job opens', () => {
  it('leaves the field alone when the crew rolls in quiet', () => {
    const before = scene();
    const after = applyIntro(before, 'quiet');
    expect(npcBands(after)).toEqual(npcBands(before));
    expect(after.intro).toBe('quiet');
    expect(after.log[after.log.length - 1]?.text).toContain('Roll in quiet');
  });

  it('pushes the opposition out when the ground was scouted', () => {
    const after = applyIntro(scene(), 'scouted');
    expect(npcBands(after).every((band) => band === 'Far')).toBe(true);
  });

  it('pulls the opposition in on an ambush', () => {
    const after = applyIntro(scene(), 'ambush');
    expect(npcBands(after).every((band) => band === 'Medium')).toBe(true);
  });

  it('moves from the starting bands when the choice changes, not from the last choice', () => {
    const ambushed = applyIntro(scene(), 'ambush');
    const scouted = applyIntro(ambushed, 'scouted');
    expect(npcBands(scouted).every((band) => band === 'Far')).toBe(true);
  });

  it('keeps the four bands at their ends', () => {
    expect(shiftBand('Close', -2)).toBe('Close');
    expect(shiftBand('Far', 3)).toBe('Far');
  });

  it('changes nothing once the fight is over', () => {
    const done: SceneState = { ...scene(), status: 'won', phase: 'aftermath' };
    expect(applyIntro(done, 'ambush')).toEqual(done);
  });

  it('offers twelve shared intros, and applies each one only once', () => {
    expect(INTROS.filter((i) => !i.site)).toHaveLength(12);
    expect(introsFor()).toHaveLength(12);
    const once = applyIntro(scene(), 'hammer-gate');
    expect(applyIntro(once, 'hammer-gate')).toBe(once);
  });

  it('offers a site its own intros and no other site\u2019s', () => {
    const relay = introsFor('dead-relay').map((i) => i.id);
    expect(relay).toHaveLength(14);
    expect(relay).toContain('relay-listen');
    expect(relay).not.toContain('yard-paper');
    expect(introsFor('crawler')).toHaveLength(12);
  });

  it('starts the reactor hot when the gate is hammered', () => {
    const after = applyIntro(scene(), 'hammer-gate');
    const me = after.units.find((u) => u.id === after.playerId)!;
    expect(me.heat).toBe(4);
  });

  it('puts cover at the crew band when it comes in behind cover', () => {
    const after = applyIntro(scene(), 'dust-cover');
    const me = after.units.find((u) => u.id === after.playerId)!;
    expect(after.field?.covers.some((c) => c.side === 'union' && c.band === me.range)).toBe(true);
  });

  it('lays bad ground for the side the intro names', () => {
    const mine = applyIntro(scene(), 'shell-ground');
    const theirs = applyIntro(scene(), 'barrage');
    const me = mine.units.find((u) => u.id === mine.playerId)!;
    const ahead = theirs.units.find((u) => u.side === 'npc')!;
    expect(mine.field?.hazards.some((h) => h.band === me.range)).toBe(true);
    expect(theirs.field?.hazards.some((h) => h.band === ahead.range)).toBe(true);
  });

  it('marks loot on the field and loads the crew with Stress where the intro says so', () => {
    const loaded = applyIntro(scene(), 'salvage-first');
    const cold = applyIntro(scene(), 'no-quarter');
    expect(loaded.scrap.some((pile) => pile.source === 'Found on the way in')).toBe(true);
    expect(cold.pilot.stress).toBe(2);
  });
});

describe('what the field pays', () => {
  const piles = [
    { tech: 1, amount: 2, source: 'Wreck' },
    { tech: 3, amount: 3, source: 'Patron' },
  ];

  it('pays the piles as they stand when the crew holds the field', () => {
    expect(outroSalvage(piles, 'field')).toEqual(piles);
    expect(outroSalvage(piles)).toEqual(piles);
    expect(outroStress('field')).toBe(0);
  });

  it('pays more, and costs Stress, when the field is stripped', () => {
    expect(outroSalvage(piles, 'strip').map((p) => p.amount)).toEqual([3, 5]);
    expect(outroStress('strip')).toBe(1);
    expect(outroById('strip').standing).toBe(-1);
  });

  it('pays less, and settles the crew, when the site is handed over', () => {
    expect(outroSalvage(piles, 'handover').map((p) => p.amount)).toEqual([1, 2]);
    expect(outroStress('handover')).toBe(-1);
    expect(outroById('handover').standing).toBe(1);
  });

  it('offers twelve outros, each with its own trade', () => {
    expect(OUTROS).toHaveLength(12);
    expect(outroFlat('tow')).toEqual({ tech: 1, amount: 3 });
    expect(outroFlat('parts')).toEqual({ tech: 3, amount: 2 });
    expect(outroFlat('field')).toBeNull();
    expect(outroRepair('patch')).toBe(3);
    expect(outroRepair('strip')).toBe(0);
  });

  it('falls back to the default choice for an unknown id', () => {
    expect(outroById(undefined).id).toBe('field');
  });
});
