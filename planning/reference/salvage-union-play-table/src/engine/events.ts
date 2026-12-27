// Mid-fight events: the fight changes while it runs. Pure and seeded, so the
// same job always breaks the same way, and the HUD only has to read what came
// back from tickEvents.
import { RANGE_BANDS, distance, hashText, nextRandom, rangeIndex, type RangeBand, type Unit } from './core';
import { player, pushLine, type SceneState } from './scene';
import { makeNpcUnit } from '../data/npcs';
import { EVENTS, eventById } from '../data/events';
import type { Cover, Hazard } from './terrain';

/** Fight seconds at which the two queued events fire: one early, one when the
 * exchange has had time to develop. */
const EVENT_TIMES = [4, 12];
/** Fight seconds the crew has to answer an event before it stands. */
export const ANSWER_WINDOW = 5;
/** A squall takes this many points off every crew shot. */
const SQUALL_AIM = 2;
const SQUALL_SECONDS = 12;
/** How long a clamped hostile stays dark. */
const REBOOT_LOCK = 4;

/** Seeded Fisher-Yates that hands the next PRNG state back, so nothing leaks. */
function shuffle<T>(list: readonly T[], seed: number): { order: T[]; seed: number } {
  const order = [...list];
  let cursor = seed >>> 0;
  for (let i = order.length - 1; i > 0; i--) {
    const [value, next] = nextRandom(cursor);
    cursor = next;
    const j = Math.floor(value * (i + 1));
    [order[i], order[j]] = [order[j], order[i]];
  }
  return { order, seed: cursor };
}

/**
 * Deals the events for this fight: two, on fixed times, from the seed and title.
 * A job at one of the sites deals one of that site's own events first, so the
 * place always gets to speak; the second comes from everything that can happen
 * there. Without a site it is two from the shared deck.
 */
export function startEvents(state: SceneState): SceneState {
  if (state.phase !== 'scene' || state.status !== 'playing') return state;
  let seed = (state.seed ^ hashText(state.title)) >>> 0;
  const generic = EVENTS.filter((e) => !e.site);
  const local = state.site ? EVENTS.filter((e) => e.site === state.site) : [];
  let queued: string[];
  if (local.length) {
    const first = shuffle(local, seed);
    seed = first.seed;
    const rest = shuffle(
      [...local, ...generic].filter((e) => e.id !== first.order[0].id),
      seed,
    );
    seed = rest.seed;
    queued = [first.order[0].id, rest.order[0].id];
  } else {
    const order = shuffle(generic, seed);
    seed = order.seed;
    queued = order.order.slice(0, EVENT_TIMES.length).map((e) => e.id);
  }
  return {
    ...state,
    eventQueue: queued,
    eventTimes: EVENT_TIMES.slice(0, queued.length),
    eventCursor: 0,
    eventClock: 0,
    squallFor: 0,
    eventSeed: seed,
    eventOffer: null,
  };
}

/** The aim penalty the squall is putting on crew shots right now. */
export const squallAim = (state: SceneState): number => ((state.squallFor ?? 0) > 0 ? SQUALL_AIM : 0);

/** One seeded draw from the event deck. */
function draw(state: SceneState, size: number): { index: number; state: SceneState } {
  const [value, seed] = nextRandom(state.eventSeed ?? state.seed);
  return { index: Math.min(size - 1, Math.floor(value * size)), state: { ...state, eventSeed: seed } };
}

/** Adds one piece of cover or bad ground, creating the field if a job had none. */
const withCover = (state: SceneState, cover: Cover): SceneState => ({
  ...state,
  field: { covers: [...(state.field?.covers ?? []), cover], hazards: state.field?.hazards ?? [] },
});

const withHazard = (state: SceneState, hazard: Hazard): SceneState => ({
  ...state,
  field: { covers: state.field?.covers ?? [], hazards: [...(state.field?.hazards ?? []), hazard] },
});

/** The crew band, which is where a Pilot on foot actually stands. */
const crewBand = (state: SceneState): RangeBand => state.foot?.range ?? player(state).range;

/** The hostile closest to the crew, for an effect that picks one. */
function nearestHostile(state: SceneState): string | null {
  const me = player(state);
  const living = state.units.filter((u) => u.side === 'npc' && !u.destroyed && !u.inoperable);
  if (!living.length) return null;
  const here = state.foot?.range ?? me.range;
  return living.reduce((best, u) => (distance(u.range, here) < distance(best.range, here) ? u : best)).id;
}

/** Applies one event's effect. The feed line is added by the caller. */
function applyEvent(state: SceneState, id: string): SceneState {
  const event = eventById(id);
  if (!event) return state;
  const me = player(state);

  switch (event.kind) {
    case 'reinforcements': {
      const suffix = String.fromCharCode(65 + ((state.eventCursor ?? 0) % 26));
      const trooper = makeNpcUnit('trooper', suffix, 'Far');
      return { ...state, units: [...state.units, trooper] };
    }
    case 'fire': {
      const rolled = draw(state, RANGE_BANDS.length);
      const band = RANGE_BANDS[rolled.index];
      return withHazard(rolled.state, { id: `ev-fire-${band}`, band, kind: 'fire' });
    }
    case 'collapse': {
      const band = crewBand(state);
      return withHazard(state, { id: `ev-unstable-${band}`, band, kind: 'unstable' });
    }
    case 'salvage':
      return { ...state, scrap: [...state.scrap, { tech: 1, amount: 3, source: 'Salvage on the field' }] };
    case 'spike':
      return {
        ...state,
        units: state.units.map((u) =>
          u.id === me.id && !u.destroyed ? { ...u, heat: Math.min(u.heatCap, u.heat + 3) } : u,
        ),
      };
    case 'squall':
      return { ...state, squallFor: SQUALL_SECONDS };
    case 'wreck':
      return withCover(state, { id: `ev-wreck-${crewBand(state)}`, band: crewBand(state), side: 'union', kind: 'wreck' });
    case 'shift': {
      // Only a hostile that still has ground to give counts: a shift has to show.
      const canClose = state.units.filter(
        (u) => u.side === 'npc' && !u.destroyed && !u.inoperable && rangeIndex(u.range) > 0,
      );
      if (!canClose.length) return state;
      const rolled = draw(state, canClose.length);
      const id = canClose[rolled.index].id;
      return {
        ...rolled.state,
        units: rolled.state.units.map((u) => {
          if (u.id !== id) return u;
          const step = Math.max(0, rangeIndex(u.range) - 1);
          return { ...u, range: RANGE_BANDS[step] };
        }),
      };
    }
    case 'jolt':
      return {
        ...state,
        units: state.units.map((u) =>
          u.id === me.id && !u.destroyed ? { ...u, sp: Math.min(u.maxSp, u.sp + 2) } : u,
        ),
      };
    case 'clamp': {
      const id = nearestHostile(state);
      if (!id) return state;
      return {
        ...state,
        units: state.units.map((u) => (u.id === id ? { ...u, shutdown: true, rebootFor: REBOOT_LOCK } : u)),
      };
    }
    default:
      return state;
  }
}

/**
 * Advances the event clock and fires the next queued event when its time comes.
 * The squall runs down here too, because its timer is the fight clock. A fired
 * event that has an answer opens a short offer window; no answer lets it stand.
 */
export function tickEvents(
  state: SceneState,
  dtSeconds: number,
): { state: SceneState; fired?: { id: string; name: string; line: string } } {
  if (state.phase !== 'scene' || state.status !== 'playing' || !state.eventQueue?.length) return { state };

  const dt = Math.max(0, dtSeconds);
  const clock = (state.eventClock ?? 0) + dt;
  const squallFor = Math.max(0, (state.squallFor ?? 0) - dt);
  const offer = state.eventOffer && state.eventOffer.left - dt > 0
    ? { ...state.eventOffer, left: state.eventOffer.left - dt }
    : null;
  let next: SceneState = { ...state, eventClock: clock, squallFor, eventOffer: offer };

  const queue = next.eventQueue ?? [];
  const cursor = next.eventCursor ?? 0;
  const due = next.eventTimes?.[cursor];
  if (due === undefined || cursor >= queue.length || clock < due) return { state: next };

  const id = queue[cursor];
  const event = eventById(id);
  if (!event) return { state: { ...next, eventCursor: cursor + 1 } };

  next = applyEvent(next, id);
  const opened = event.answer
    ? { id: event.id, kind: event.kind, label: event.answer.label, note: event.answer.note, left: ANSWER_WINDOW }
    : null;
  next = {
    ...next,
    eventCursor: cursor + 1,
    eventOffer: opened,
    log: pushLine(next.log, 'system', `${event.name}: ${event.line}`),
  };
  return { state: next, fired: { id: event.id, name: event.name, line: event.line } };
}

/**
 * Answers the event on screen, if its window is still open. Each answer is a
 * costed counter-move; the event's own effect has already landed, so refusing
 * to answer, or answering late, simply leaves it standing.
 */
export function answerEvent(state: SceneState): { state: SceneState; line: string | null } {
  const offer = state.eventOffer;
  if (state.phase !== 'scene' || state.status !== 'playing' || !offer || offer.left <= 0) {
    return { state, line: null };
  }
  const me = player(state);
  const cleared: SceneState = { ...state, eventOffer: null };
  const withMachine = (patch: Partial<Unit>): SceneState => ({
    ...cleared,
    units: cleared.units.map((u) => (u.id === me.id ? { ...u, ...patch } : u)),
  });
  const addHeat = (u: Unit, amount: number) => Math.min(u.heatCap, u.heat + amount);
  let next: SceneState = cleared;
  let line = '';

  switch (offer.kind) {
    case 'reinforcements': {
      const last = cleared.units[cleared.units.length - 1];
      if (last && last.side === 'npc' && !last.destroyed) {
        next = {
          ...cleared,
          units: cleared.units.map((u) => (u.id === last.id ? { ...u, shutdown: true, rebootFor: REBOOT_LOCK } : u)),
        };
        line = `${last.name} arrives pinned down and loses its first activation.`;
      } else {
        line = 'There is no one left to pin.';
      }
      break;
    }
    case 'fire': {
      const id = nearestHostile(cleared);
      const band = cleared.units.find((u) => u.id === id)?.range;
      if (!band) {
        line = 'No hostile is close enough to steer the fire onto.';
        break;
      }
      next = {
        ...cleared,
        field: {
          covers: cleared.field?.covers ?? [],
          hazards: (cleared.field?.hazards ?? []).map((h) =>
            h.id.startsWith('ev-fire-') ? { ...h, id: `ev-fire-${band}`, band } : h,
          ),
        },
      };
      line = `The burning ground is kicked onto the ${band} band, under the nearest hostile.`;
      break;
    }
    case 'collapse':
      next = {
        ...withMachine({ heat: addHeat(me, 2) }),
        field: {
          covers: cleared.field?.covers ?? [],
          hazards: (cleared.field?.hazards ?? []).filter((h) => !h.id.startsWith('ev-unstable-')),
        },
      };
      line = 'The frame braces through it: unstable ground cleared, +2 Heat.';
      break;
    case 'salvage':
      next = {
        ...withMachine({ heat: addHeat(me, 2) }),
        scrap: [...cleared.scrap, { tech: 1, amount: 3, source: 'Salvage stripped in a hurry' }],
      };
      line = 'The crate is stripped to the frame: 3 more scrap, +2 Heat.';
      break;
    case 'spike':
      next = withMachine({ heat: Math.max(0, me.heat - 3), ep: Math.max(0, me.ep - 2) });
      line = 'The spike is dumped into the capacitors: no extra Heat, \u22122 Energy.';
      break;
    case 'squall':
      next = { ...cleared, squallFor: Math.min(cleared.squallFor ?? 0, 4) };
      line = 'The crew finds lee: the squall lasts 4 seconds, not 12.';
      break;
    case 'wreck':
      next = withMachine({ sp: Math.min(me.maxSp, me.sp + 2), heat: addHeat(me, 2) });
      line = 'A plate comes off the wreck: +2 Structure, +2 Heat.';
      break;
    case 'shift': {
      const index = rangeIndex(me.range);
      if (index >= RANGE_BANDS.length - 1) {
        line = 'There is no ground left to give at Far Range.';
        break;
      }
      const band = RANGE_BANDS[index + 1];
      next = withMachine({ range: band });
      line = `The crew gives ground and falls back to ${band} Range.`;
      break;
    }
    case 'jolt':
      next = withMachine({ sp: Math.min(me.maxSp, me.sp + 2), heat: addHeat(me, 2) });
      line = 'A second plate goes on in a hurry: +2 more Structure, +2 Heat.';
      break;
    case 'clamp': {
      const id = nearestHostile(cleared);
      const target = id ? cleared.units.find((u) => u.id === id) : null;
      if (!target) {
        line = 'Nothing live is left to hit.';
        break;
      }
      next = {
        ...cleared,
        units: cleared.units.map((u) =>
          u.id === target.id
            ? target.kind === 'mech'
              ? { ...u, sp: Math.max(0, u.sp - 3) }
              : { ...u, hp: Math.max(0, u.hp - 3) }
            : u,
        ),
      };
      line = `A follow-up shot hits the seized ${target.name} for 3.`;
      break;
    }
    default:
      line = '';
  }

  if (!line) return { state, line: null };
  return { state: { ...next, log: pushLine(next.log, 'system', line) }, line };
}
