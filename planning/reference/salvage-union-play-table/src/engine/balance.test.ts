// Crew balance: all six frames must get a fair chance. The sim is a plain
// player: hold the range the frame's longest gun reaches, fire on the mark
// first, otherwise take whatever is in reach. No abilities, no gear and no
// event answers, so the result shows the frame itself and not a clever pilot.
import { describe, expect, it } from 'vitest';
import { PREGENS, type Pregen } from '../data/pregens';
import { ENCOUNTERS, buildEncounter, encounterById } from '../data/npcs';
import { distance, type RangeBand } from './core';
import { newScene, player } from './scene';
import { applyIntro } from './framing';
import { startEvents, tickEvents } from './events';
import { fireNow, hazards, moveNow, npcVolley, reboot, vent } from './realtime';
import { buildField } from './terrain';
import { NPC_EVERY, canFire, rearmVolley } from './pacing';

const SEEDS = [3, 11, 23, 41, 57, 77, 101, 131, 211];
const BANDS: RangeBand[] = ['Close', 'Medium', 'Long', 'Far'];
const band = (r: RangeBand): number => BANDS.indexOf(r);

/** One fight, stepped at the same 100 ms the stage uses. */
function playFight(pregen: Pregen, encounterId: string, seed: number): 'won' | 'lost' {
  const enc = encounterById(encounterId);
  let state = newScene(pregen, enc.name, buildEncounter(encounterId), seed, {
    objective: enc.objective,
    field: buildField(seed, encounterId),
  });
  state = applyIntro(state, 'quiet');
  state = startEvents(state);

  const wanted = enc.objective.kind === 'target' ? enc.objective.profileId : null;
  const cool: Record<string, number> = {};
  let moveReady = 0;
  let npcClock = 0;
  const dt = 0.1;
  let t = 0;

  while (state.status === 'playing' && t < 240) {
    state = vent(state, dt);
    state = reboot(state, dt);
    state = hazards(state, dt);
    state = tickEvents(state, dt).state;

    npcClock += dt;
    if (npcClock >= NPC_EVERY) {
      npcClock -= NPC_EVERY;
      state = npcVolley(state).state;
    }

    const me = player(state);
    if (!me.shutdown && !state.pilot.frozenFor && !state.pilot.flightFor && !state.foot) {
      const live = state.units.filter((u) => u.side === 'npc' && !u.destroyed && !u.inoperable);
      const marked = wanted ? live.find((u) => u.id.includes(wanted)) : undefined;
      const near = [...live].sort((a, b) => distance(a.range, me.range) - distance(b.range, me.range));
      const foe = marked ?? near[0];
      if (foe) {
        // Hold the furthest band from which the longest gun still reaches.
        const reach = Math.max(...me.weapons.map((w) => band(w.range)));
        const hold = Math.min(BANDS.length - 1, band(foe.range) + reach);
        if (t * 1000 >= moveReady && band(me.range) !== hold) {
          const moved = moveNow(state, hold < band(me.range) ? 'closer' : 'further');
          if (moved !== state) {
            state = moved;
            moveReady = t * 1000 + 1400;
          }
        }
        const weapon = me.weapons.find((w) => canFire(w, me, foe, cool[w.id] ?? 0, t * 1000));
        if (weapon) {
          const nextMe = player(state);
          const result = fireNow(state, foe.id, weapon.id, false, 0, 0);
          state = result.state;
          if (result.shot) Object.assign(cool, rearmVolley(nextMe.weapons, cool, t * 1000, weapon.id));
        }
      }
    }
    t += dt;
  }
  return state.status === 'won' ? 'won' : 'lost';
}

interface FrameRow {
  id: string;
  name: string;
  wins: number;
  total: number;
  byEncounter: Record<string, number>;
}

const rows: FrameRow[] = PREGENS.map((pregen) => {
  const row: FrameRow = {
    id: pregen.id,
    name: pregen.mech.name,
    wins: 0,
    total: 0,
    byEncounter: {},
  };
  for (const enc of ENCOUNTERS) {
    for (const seed of SEEDS) {
      row.total += 1;
      if (playFight(pregen, enc.id, seed) === 'won') {
        row.wins += 1;
        row.byEncounter[enc.id] = (row.byEncounter[enc.id] ?? 0) + 1;
      }
    }
  }
  return row;
});

const summary = () => rows.map((r) => `${r.id} ${r.wins}/${r.total}`).join(', ');

describe('crew balance across the six frames', () => {
  it('lets every frame win most of its jobs', () => {
    for (const row of rows) {
      const rate = row.wins / row.total;
      expect(rate, `${row.name}: ${summary()}`).toBeGreaterThanOrEqual(0.6);
    }
  });

  it('keeps every frame within twenty points of the best frame', () => {
    const rates = rows.map((r) => r.wins / r.total);
    const spread = Math.max(...rates) - Math.min(...rates);
    expect(spread, `spread ${(spread * 100).toFixed(0)} points: ${summary()}`).toBeLessThanOrEqual(0.2);
  });

  it('gives every frame at least one win in each kind of job', () => {
    for (const row of rows) {
      for (const enc of ENCOUNTERS) {
        expect(
          row.byEncounter[enc.id] ?? 0,
          `${row.name} never beat ${enc.name}: ${summary()}`,
        ).toBeGreaterThan(0);
      }
    }
  });
});
