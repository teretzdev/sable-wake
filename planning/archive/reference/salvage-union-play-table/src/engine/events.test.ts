import { describe, expect, it } from 'vitest';
import { PREGENS } from '../data/pregens';
import { buildEncounter } from '../data/npcs';
import { EVENTS, type EventKind } from '../data/events';
import { newScene, type SceneState } from './scene';
import { ANSWER_WINDOW, answerEvent, squallAim, startEvents, tickEvents } from './events';
import { player } from './scene';

const scene = (): SceneState => {
  const pregen = PREGENS.find((p) => p.id === 'soldier')!;
  return newScene(pregen, 'Raider Sweep', buildEncounter('raider-sweep'), 11);
};

/** Puts one chosen event at the head of the queue, so its effect can be read alone. */
const forced = (kind: EventKind): SceneState => {
  const event = EVENTS.find((e) => e.kind === kind)!;
  return { ...startEvents(scene()), eventQueue: [event.id], eventTimes: [1] };
};

describe('the event deck', () => {
  it('deals two events on fixed times', () => {
    const state = startEvents(scene());
    expect(state.eventQueue).toHaveLength(2);
    expect(state.eventTimes).toEqual([4, 12]);
    expect(state.eventCursor).toBe(0);
    expect(state.eventClock).toBe(0);
  });

  it('deals the same two events for the same job and seed', () => {
    expect(startEvents(scene()).eventQueue).toEqual(startEvents(scene()).eventQueue);
  });
});

describe('tickEvents', () => {
  it('waits for the trigger time, then fires and logs the event', () => {
    const start = startEvents(scene());
    const event = EVENTS.find((e) => e.id === start.eventQueue![0])!;

    const early = tickEvents(start, 3);
    expect(early.fired).toBeUndefined();
    expect(early.state.eventCursor).toBe(0);

    const due = tickEvents(early.state, 1);
    expect(due.fired?.name).toBe(event.name);
    expect(due.state.eventCursor).toBe(1);
    expect(due.state.log[due.state.log.length - 1].text).toContain(event.name);
  });

  it('does nothing once the fight is over', () => {
    const done: SceneState = { ...startEvents(scene()), status: 'won', phase: 'aftermath' };
    const after = tickEvents(done, 100);
    expect(after.fired).toBeUndefined();
    expect(after.state).toEqual(done);
  });

  it('drops a hostile onto the field', () => {
    const before = forced('reinforcements');
    const after = tickEvents(before, 1).state;
    expect(after.units).toHaveLength(before.units.length + 1);
    const joined = after.units[after.units.length - 1];
    expect(joined.side).toBe('npc');
    expect(joined.range).toBe('Far');
  });

  it('clamps the nearest hostile for its next activation', () => {
    const after = tickEvents(forced('clamp'), 1).state;
    expect(after.units.some((u) => u.side === 'npc' && u.shutdown && (u.rebootFor ?? 0) > 0)).toBe(true);
  });

  it('moves one hostile closer', () => {
    const before = forced('shift');
    const after = tickEvents(before, 1).state;
    const moved = after.units.filter(
      (u, i) => u.side === 'npc' && before.units[i].range !== u.range,
    );
    expect(moved).toHaveLength(1);
    expect(moved[0].range).not.toBe(before.units.find((u) => u.id === moved[0].id)?.range);
  });
});

describe('site events', () => {
  const atSite = (site: string): SceneState => ({ ...scene(), site });

  it('deals a site one of its own events first, and never another site\u2019s', () => {
    for (const site of ['barrowtown', 'salt-flats', 'rust-chapel', 'dead-relay', 'evantis-yard']) {
      const state = startEvents(atSite(site));
      for (const id of state.eventQueue!) {
        const event = EVENTS.find((e) => e.id === id)!;
        expect(!event.site || event.site === site, `${id} at ${site}`).toBe(true);
      }
      expect(EVENTS.find((e) => e.id === state.eventQueue![0])?.site).toBe(site);
    }
  });

  it('leaves free-roam jobs on the shared deck', () => {
    const state = startEvents(scene());
    expect(state.eventQueue!.every((id) => !EVENTS.find((e) => e.id === id)?.site)).toBe(true);
  });
});

describe('answering an event', () => {
  const opened = (kind: EventKind): SceneState => tickEvents(forced(kind), 1).state;

  it('opens a short offer when the event fires, and lets it run out', () => {
    const fired = opened('collapse');
    expect(fired.eventOffer?.label).toBe('Brace the frame');
    expect(fired.eventOffer?.left).toBe(ANSWER_WINDOW);

    const later = tickEvents(fired, ANSWER_WINDOW + 0.1).state;
    expect(later.eventOffer).toBeNull();
    expect(answerEvent(later).state).toBe(later);
  });

  it('braces the collapse: the unstable ground goes, 2 Heat comes in', () => {
    const fired = opened('collapse');
    expect(fired.field?.hazards.some((h) => h.kind === 'unstable')).toBe(true);
    const me = player(fired);
    const { state, line } = answerEvent(fired);
    expect(line).toContain('unstable ground cleared');
    expect(state.field?.hazards.some((h) => h.id.startsWith('ev-unstable-'))).toBe(false);
    expect(player(state).heat).toBeCloseTo(Math.min(me.heatCap, me.heat + 2), 5);
    expect(state.eventOffer).toBeNull();
    expect(state.log[state.log.length - 1].text).toBe(line);
  });

  it('ducks the squall: it lasts 4 seconds instead of 12', () => {
    const fired = opened('squall');
    const { state } = answerEvent(fired);
    expect(state.squallFor).toBe(4);
    expect(squallAim(state)).toBe(2);
    expect(squallAim(tickEvents(state, 4.1).state)).toBe(0);
  });

  it('rushes the salvage: 3 more scrap for 2 Heat', () => {
    const fired = opened('salvage');
    const before = fired.scrap.reduce((n, s) => n + s.amount, 0);
    const { state } = answerEvent(fired);
    expect(state.scrap.reduce((n, s) => n + s.amount, 0)).toBe(before + 3);
  });

  it('dumps the reactor spike: no extra Heat, 2 Energy gone', () => {
    const fired = opened('spike');
    expect(player(fired).heat).toBeGreaterThan(0);
    const { state } = answerEvent(fired);
    expect(player(state).heat).toBe(0);
    expect(player(state).ep).toBeCloseTo(player(fired).ep - 2, 5);
  });

  it('steers the fire onto the nearest hostile\u2019s band', () => {
    const fired = opened('fire');
    const nearest = fired.units.find((u) => u.side === 'npc')!;
    const { state } = answerEvent(fired);
    const fire = state.field?.hazards.find((h) => h.id.startsWith('ev-fire-'));
    expect(fire?.band).toBe(nearest.range);
  });

  it('intercepts the reinforcements: the new squad loses its first activation', () => {
    const fired = opened('reinforcements');
    const last = fired.units[fired.units.length - 1];
    const { state } = answerEvent(fired);
    const pinned = state.units.find((u) => u.id === last.id)!;
    expect(pinned.shutdown).toBe(true);
    expect(pinned.rebootFor).toBeGreaterThan(0);
  });

  it('does nothing once the fight is over', () => {
    const fired = opened('collapse');
    const done: SceneState = { ...fired, phase: 'aftermath', status: 'won' };
    expect(answerEvent(done).state).toBe(done);
  });
});

describe('a dust squall', () => {
  it('costs crew shots two points, then expires', () => {
    const start = forced('squall');
    expect(squallAim(start)).toBe(0);

    const fired = tickEvents(start, 1).state;
    expect(squallAim(fired)).toBe(2);

    const still = tickEvents(fired, 11).state;
    expect(squallAim(still)).toBe(2);

    const clear = tickEvents(still, 1.1).state;
    expect(squallAim(clear)).toBe(0);
  });
});
