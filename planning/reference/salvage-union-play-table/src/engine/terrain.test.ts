import { describe, expect, it } from 'vitest';
import { RANGE_BANDS, type Unit, type Weapon } from './core';
import { COVER_SAVE, HAZARD_DAMAGE, HAZARD_EVERY, buildField, coverAt, coverSave, hazardAt } from './terrain';
import { beginAttack, newScene, npcActivation, player } from './scene';
import { hazards } from './realtime';
import { PREGENS } from '../data/pregens';

const gun = (traits: string[] = []): Weapon => ({
  id: 'gun',
  name: 'Autocannon',
  damage: 3,
  damageType: 'SP',
  range: 'Close',
  traits,
});

const npc = (over: Partial<Unit> = {}): Unit => ({
  id: 'npc-1',
  name: 'Raider',
  side: 'npc',
  kind: 'mech',
  range: 'Close',
  sp: 12,
  maxSp: 12,
  hp: 12,
  maxHp: 12,
  ep: 10,
  maxEp: 10,
  heat: 0,
  heatCap: 10,
  stress: 0,
  stressCap: 10,
  tech: 2,
  salvage: 2,
  cargo: 0,
  weapons: [gun()],
  traits: [],
  systems: [],
  modules: [],
  critTable: 'standard',
  shutdown: false,
  destroyed: false,
  aggression: 0,
  ...over,
});

/** The pilot's own band is always in reach of the pilot's own gun. */
const scene = (field?: ReturnType<typeof buildField>) => {
  const base = newScene(PREGENS[0], 'Test field', [npc()], 4242, { field });
  const band = player(base).range;
  return {
    ...base,
    units: base.units.map((u) => (u.id === 'npc-1' ? { ...u, range: band } : u)),
  };
};

const field = (band: Unit['range'], side: 'union' | 'npc', kind: 'wall' | 'rock' | 'fire', id = 'x') =>
  kind === 'fire'
    ? { covers: [], hazards: [{ id, band, kind: 'fire' as const }] }
    : { covers: [{ id, band, side, kind }], hazards: [] };

describe('the field a job is fought on', () => {
  it('lays out the same field for the same seed and job', () => {
    expect(buildField(99, 'toll-road')).toEqual(buildField(99, 'toll-road'));
    expect(buildField(99, 'toll-road')).not.toEqual(buildField(99, 'dead-relay'));
  });

  it('always gives both sides something to kneel behind', () => {
    for (let seed = 1; seed <= 40; seed++) {
      const laid = buildField(seed, `job-${seed}`);
      expect(laid.covers.some((c) => c.side === 'union')).toBe(true);
      expect(laid.covers.some((c) => c.side === 'npc')).toBe(true);
      for (const cover of laid.covers) expect(RANGE_BANDS).toContain(cover.band);
    }
  });

  it('finds the cover a side holds in a band', () => {
    const laid = field('Medium', 'union', 'wall');
    expect(coverAt(laid, 'Medium', 'union')?.kind).toBe('wall');
    expect(coverAt(laid, 'Medium', 'npc')).toBeNull();
    expect(coverAt(laid, 'Far', 'union')).toBeNull();
    expect(coverAt(undefined, 'Medium', 'union')).toBeNull();
  });

  it('takes points off a shot, and lets blast and snipe gear over the top', () => {
    const laid = field('Close', 'npc', 'wall');
    expect(coverSave(gun(), laid, 'Close', 'npc')?.amount).toBe(COVER_SAVE.wall);
    expect(coverSave(gun(['Area Effect (2)']), laid, 'Close', 'npc')?.amount).toBe(0);
    expect(coverSave(gun(['Snipe']), laid, 'Close', 'npc')?.ignored).toBe(true);
    expect(coverSave(gun(), laid, 'Long', 'npc')).toBeNull();
  });

  it('reads the bad ground, and what one tick of it costs', () => {
    const laid = field('Long', 'union', 'fire');
    const hazard = hazardAt(laid, 'Long');
    expect(hazard?.kind).toBe('fire');
    expect(HAZARD_DAMAGE[hazard!.kind]).toBe(2);
    expect(hazardAt(laid, 'Close')).toBeNull();
  });
});

describe('cover in the fight', () => {
  it('costs the crew points when the target is behind it', () => {
    const start = scene(field(player(scene()).range, 'npc', 'wall'));
    const target = start.units.find((u) => u.side === 'npc')!;
    const next = beginAttack(start, target.id, player(start).weapons[0].id);
    expect(next.log.some((l) => l.text.includes(`lost to cover`))).toBe(true);
    expect(next.pending).not.toBeNull();
  });

  it('costs the opposition points when the crew is behind it', () => {
    const start = scene(field(player(scene()).range, 'union', 'rock'));
    const fired = npcActivation({ ...start, turn: 'npc' });
    expect(fired.state.log.some((l) => l.text.includes('off the incoming shot'))).toBe(true);
  });

  it('does not change a clean field', () => {
    const start = scene({ covers: [], hazards: [] });
    const target = start.units.find((u) => u.side === 'npc')!;
    const next = beginAttack(start, target.id, player(start).weapons[0].id);
    expect(next.log.some((l) => l.text.includes('lost to cover'))).toBe(false);
  });
});

describe('bad ground in the fight', () => {
  it('bites when the clock comes round, and resets', () => {
    const start = scene(field(player(scene()).range, 'union', 'fire'));
    const before = player(start).sp;

    const half = hazards(start, HAZARD_EVERY / 2);
    expect(player(half).sp).toBe(before);

    const burned = hazards(half, HAZARD_EVERY / 2);
    expect(player(burned).sp).toBe(before - HAZARD_DAMAGE.fire);
    expect(burned.log.some((l) => l.text.includes('Burning ground'))).toBe(true);
    expect(player(burned).hazardFor).toBe(HAZARD_EVERY);

    const again = hazards(burned, HAZARD_EVERY);
    expect(player(again).sp).toBe(before - HAZARD_DAMAGE.fire * 2);
  });

  it('does nothing on clean ground', () => {
    const start = scene({ covers: [], hazards: [] });
    expect(hazards(start, 10)).toBe(start);
  });

  it('takes HP from a pilot or creature, not its empty SP', () => {
    const base = scene(field(player(scene()).range, 'union', 'fire'));
    const band = player(base).range;
    const template = base.units.find((u) => u.side === 'npc')!;
    const start = {
      ...base,
      units: [
        ...base.units.filter((u) => u.side !== 'npc'),
        { ...template, name: 'Wastelander', kind: 'pilot' as const, sp: 0, maxSp: 0, hp: 4, maxHp: 4, range: band },
        { ...template, id: 'npc-wasp', name: 'Wasp', kind: 'creature' as const, sp: 0, maxSp: 0, hp: 1, maxHp: 1, range: band },
      ],
    };

    const burned = hazards(start, HAZARD_EVERY);
    const pilot = burned.units.find((u) => u.name === 'Wastelander')!;
    const wasp = burned.units.find((u) => u.name === 'Wasp')!;
    expect(pilot.hp).toBe(4 - HAZARD_DAMAGE.fire);
    expect(pilot.destroyed).toBe(false);
    expect(wasp.hp).toBe(0);
    expect(wasp.destroyed).toBe(true);
  });
});
