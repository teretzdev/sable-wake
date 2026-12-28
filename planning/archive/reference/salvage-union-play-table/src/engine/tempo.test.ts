// Fights have to last long enough for the systems around them to be seen: the
// brief before the first shot, the mid-fight events at 4 and 12 seconds, and
// the outro after. This drives the real rules with a player who fires every
// weapon as soon as it recycles, and checks the clock on every encounter.
import { describe, expect, it } from 'vitest';
import { PREGENS } from '../data/pregens';
import { ENCOUNTERS, buildEncounter, encounterById } from '../data/npcs';
import { newScene, player, type SceneState } from './scene';
import { startEvents, tickEvents } from './events';
import { applyIntro } from './framing';
import { fireNow, hazards, moveNow, npcVolley, reboot, vent } from './realtime';
import { buildField } from './terrain';
import { canFire, rearmVolley, NPC_EVERY } from './pacing';

const soldier = () => PREGENS.find((p) => p.id === 'soldier')!;

interface FightResult {
  seconds: number;
  status: SceneState['status'];
  events: number;
  shots: number;
}

/**
 * One fight, stepped at the same 100 ms the stage uses. The crew fires the
 * first weapon that is ready at the chosen target, and the opposition acts on
 * its own clock, exactly as the live loop does.
 */
function playFight(encounterId: string, seed = 11): FightResult {
  const pregen = soldier();
  const enc = encounterById(encounterId);
  let state = newScene(pregen, enc.name, buildEncounter(encounterId), seed, {
    objective: enc.objective,
    field: buildField(seed, encounterId),
  });
  state = applyIntro(state, 'quiet');
  state = startEvents(state);

  const wanted = enc.objective.kind === 'target' ? enc.objective.profileId : null;
  const first = state.units.find((u) => u.side === 'npc' && (!wanted || u.id.includes(wanted)));
  let target = first?.id ?? state.units.find((u) => u.side === 'npc')?.id ?? null;
  let moveReady = 0;
  const cool: Record<string, number> = {};
  let npcClock = 0;
  let shots = 0;
  let events = 0;
  const dt = 0.1;
  let t = 0;

  while (state.status === 'playing' && t < 240) {
    state = vent(state, dt);
    state = reboot(state, dt);
    state = hazards(state, dt);
    const evented = tickEvents(state, dt);
    state = evented.state;
    if (evented.fired) events += 1;

    npcClock += dt;
    if (npcClock >= NPC_EVERY) {
      npcClock = 0;
      const volley = npcVolley(state);
      state = volley.state;
    }

    const me = player(state);
    if (!me.shutdown && !state.pilot.frozenFor && !state.pilot.flightFor && !state.foot) {
      const live = state.units.filter((u) => u.side === 'npc' && !u.destroyed && !u.inoperable);
      const marked = wanted ? live.find((u) => u.id.includes(wanted)) : undefined;
      const readyFor = (u: (typeof live)[number]) =>
        me.weapons.some((w) => canFire(w, me, u, cool[w.id] ?? 0, t * 1000));
      // A player shoots what is in reach, and walks toward the mark if nothing is.
      const foe = (marked && readyFor(marked) ? marked : undefined) ?? live.find(readyFor) ?? marked ?? live[0];
      target = foe?.id ?? null;
      const weapon = foe ? me.weapons.find((w) => canFire(w, me, foe, cool[w.id] ?? 0, t * 1000)) : undefined;
      // Nothing in reach: a player would walk the frame in, so the sim does too.
      if (!weapon && t * 1000 >= moveReady) {
        const moved = moveNow(state, 'closer');
        if (moved !== state) {
          state = moved;
          moveReady = t * 1000 + 1400;
        }
      }
      if (weapon && foe) {
        // Fire through the same entry point the stage uses.
        const result = fireNow(state, foe.id, weapon.id, false, 0, 0);
        state = result.state;
        if (result.shot) {
          shots += 1;
          Object.assign(cool, rearmVolley(me.weapons, cool, t * 1000, weapon.id));
        }
      }
    }

    t += dt;
  }

  return { seconds: Math.round(t), status: state.status, events, shots };
}

describe('how long a fight lasts', () => {
  it('runs every encounter long enough for the events to land', () => {
    const rows = ENCOUNTERS.map((enc) => ({ id: enc.id, ...playFight(enc.id) }));
    for (const row of rows) {
      // Both queued events fire at 4 s and 12 s; a job has to get past both.
      expect(row.seconds, `${row.id} ended at ${row.seconds}s`).toBeGreaterThanOrEqual(12);
      expect(row.seconds, `${row.id} ran past a job`).toBeLessThanOrEqual(75);
      expect(row.status, `${row.id} was lost by the auto-firing crew`).toBe('won');
      expect(row.events, `${row.id} only saw ${row.events} event(s)`).toBe(2);
      expect(row.shots, `${row.id} only took ${row.shots} shots`).toBeGreaterThanOrEqual(5);
    }
  });

  it('is never decided by the opening volley, whatever the seed', () => {
    for (const enc of ENCOUNTERS) {
      for (const seed of [3, 23, 77]) {
        const row = playFight(enc.id, seed);
        expect(row.seconds, `${enc.id} seed ${seed} ended in ${row.seconds}s`).toBeGreaterThan(8);
        expect(row.shots, `${enc.id} seed ${seed} never fired`).toBeGreaterThan(0);
      }
    }
  });

  it('keeps a plain fire-and-advance crew alive through most of the longer fights', () => {
    let wins = 0;
    let total = 0;
    for (const enc of ENCOUNTERS) {
      for (const seed of [3, 11, 23, 77, 101]) {
        total += 1;
        if (playFight(enc.id, seed).status === 'won') wins += 1;
      }
    }
    // Crew Structure is scaled with the opposition, so a crew that only fires
    // and walks forward wins most jobs, and still loses a few.
    expect(wins, `the plain crew won ${wins}/${total}`).toBeGreaterThanOrEqual(30);
    expect(wins).toBeLessThan(total);
  });
});
