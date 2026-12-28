import { describe, expect, it } from 'vitest';
import { PREGENS } from '../data/pregens';
import { makeNpcUnit } from '../data/npcs';
import { acceptRoll, beginAttack, newScene, player } from './scene';

const pregen = () => PREGENS.find((p) => p.id === 'soldier')!;

/**
 * A Pilot or creature has HP, not Structure. Reading Structure for them made the
 * first hit a critical hit whatever their HP said, so they died in one shot.
 */
describe('damage to a Pilot', () => {
  it('takes HP off before the unit is destroyed', () => {
    const gun = pregen().toUnit('mech').weapons.find((w) => w.range === 'Close')!;
    // A tough Pilot, so one hit cannot empty the pool and the assertion is about
    // which pool was read, not about how hard the gun hits.
    const trooper = { ...makeNpcUnit('trooper', 'A', gun.range), hp: 40, maxHp: 40 };
    let state = newScene(pregen(), 'Toll Road', [trooper], 3);
    const me = player(state);
    // A lined-up shot resolves at 11, so the hit is not a dice accident.
    state = { ...state, units: state.units.map((u) => (u.id === me.id ? { ...u, autoHit: true } : u)) };

    state = acceptRoll(beginAttack(state, trooper.id, gun.id));
    const after = state.units.find((u) => u.id === trooper.id)!;

    expect(after.hp).toBeLessThan(trooper.maxHp);
    expect(after.hp).toBeGreaterThan(0);
    expect(after.destroyed).toBe(false);
  });
});
