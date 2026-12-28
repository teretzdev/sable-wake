// Mid-fight events: the things that happen while the fight is already running.
// Text only; the rules that apply each kind live in engine/events so the data
// stays readable and the engine stays testable. A site event only appears at
// its own site; the rest can break out anywhere.
export type EventKind =
  | 'reinforcements'
  | 'fire'
  | 'collapse'
  | 'salvage'
  | 'spike'
  | 'squall'
  | 'wreck'
  | 'shift'
  | 'jolt'
  | 'clamp';

export interface FightEvent {
  id: string;
  name: string;
  line: string;
  kind: EventKind;
  /** Only this site deals the event. Absent means it can happen anywhere. */
  site?: string;
  /** The one counter-move the crew can make during the short window. */
  answer?: { label: string; note: string };
}

export const EVENTS: FightEvent[] = [
  {
    id: 'event-reinforcements',
    name: 'Reinforcements',
    line: 'A trooper squad comes over the ridge and joins the fight at Far Range.',
    kind: 'reinforcements',
    answer: { label: 'Intercept them', note: 'The squad arrives pinned down and loses its first activation.' },
  },
  {
    id: 'event-fire',
    name: 'Fire breaks out',
    line: 'A fuel line lets go: burning ground spreads across a band.',
    kind: 'fire',
    answer: { label: 'Kick it onto them', note: 'The burning ground moves to the nearest hostile\u2019s band.' },
  },
  {
    id: 'event-collapse',
    name: 'The ground gives way',
    line: 'Unstable ground opens under the crew.',
    kind: 'collapse',
    answer: { label: 'Brace the frame', note: 'The unstable ground is cleared. +2 Heat.' },
  },
  {
    id: 'event-salvage',
    name: 'Salvage spotted',
    line: 'A crate of scrap is loose on the field.',
    kind: 'salvage',
    answer: { label: 'Strip the crate', note: '3 more scrap. +2 Heat.' },
  },
  {
    id: 'event-spike',
    name: 'Reactor spike',
    line: 'The crew\u2019s reactor jumps: +3 Heat.',
    kind: 'spike',
    answer: { label: 'Dump the spike', note: 'No extra Heat. \u22122 Energy.' },
  },
  {
    id: 'event-squall',
    name: 'Dust squall',
    line: 'Dust cuts the light: every crew shot loses 2 for 12 seconds.',
    kind: 'squall',
    answer: { label: 'Duck the squall', note: 'The squall lasts 4 seconds instead of 12.' },
  },
  {
    id: 'event-wreck',
    name: 'A wreck rolls in',
    line: 'A burnt-out hull slides into the crew\u2019s band: cover, until it moves.',
    kind: 'wreck',
    answer: { label: 'Cut a plate off', note: '+2 Structure. +2 Heat.' },
  },
  {
    id: 'event-shift',
    name: 'They close in',
    line: 'One hostile pushes a band closer.',
    kind: 'shift',
    answer: { label: 'Give ground', note: 'The crew falls back one band.' },
  },
  {
    id: 'event-jolt',
    name: 'Field patch',
    line: 'The crew welds a plate on mid-fight: 2 SP back.',
    kind: 'jolt',
    answer: { label: 'Rush the weld', note: '+2 more Structure. +2 Heat.' },
  },
  {
    id: 'event-clamp',
    name: 'Engine kill',
    line: 'The nearest hostile seizes up and loses its next activation.',
    kind: 'clamp',
    answer: { label: 'Follow up', note: 'The seized hostile takes 3 more damage.' },
  },

  // ------------------------------------------------------- site events
  {
    id: 'event-barrow-stalls',
    name: 'A market stall tips over',
    line: 'A stall spills its crate as the crowd scatters at Barrowtown: 3 scrap loose on the field.',
    kind: 'salvage',
    site: 'barrowtown',
    answer: { label: 'Take the crate', note: '3 more scrap. +2 Heat.' },
  },
  {
    id: 'event-barrow-tank',
    name: 'The water tank splits',
    line: 'A water tank cracks and the reservoir floor gives way: unstable ground under the crew.',
    kind: 'collapse',
    site: 'barrowtown',
    answer: { label: 'Brace the frame', note: 'The unstable ground is cleared. +2 Heat.' },
  },
  {
    id: 'event-salt-convoy',
    name: 'A freight gunhand joins',
    line: 'A yard gunhand hears the shooting at the freight depot and comes in at Far Range.',
    kind: 'reinforcements',
    site: 'salt-flats',
    answer: { label: 'Intercept them', note: 'The gunhand arrives pinned down and loses its first activation.' },
  },
  {
    id: 'event-salt-haze',
    name: 'Salt haze',
    line: 'Wind lifts salt off the lakebed: every crew shot loses 2 for 12 seconds.',
    kind: 'squall',
    site: 'salt-flats',
    answer: { label: 'Duck the haze', note: 'The haze lasts 4 seconds instead of 12.' },
  },
  {
    id: 'event-chapel-plate',
    name: 'A relic plate holds',
    line: 'The keepers drag an old armour plate into the crew\u2019s band: cover, until it moves.',
    kind: 'wreck',
    site: 'rust-chapel',
    answer: { label: 'Cut a plate off', note: '+2 Structure. +2 Heat.' },
  },
  {
    id: 'event-chapel-bell',
    name: 'The bell rings',
    line: 'The keepers haul a patch plate to the line: 2 SP back.',
    kind: 'jolt',
    site: 'rust-chapel',
    answer: { label: 'Rush the weld', note: '+2 more Structure. +2 Heat.' },
  },
  {
    id: 'event-relay-spur',
    name: 'The relay answers',
    line: 'A dormant dish swings onto the crew and the comms surge: +3 Heat.',
    kind: 'spike',
    site: 'dead-relay',
    answer: { label: 'Dump the spike', note: 'No extra Heat. \u22122 Energy.' },
  },
  {
    id: 'event-relay-turret',
    name: 'A turret wakes',
    line: 'A buried defence gun wakes and locks the nearest hostile for its next activation.',
    kind: 'clamp',
    site: 'dead-relay',
    answer: { label: 'Follow up', note: 'The seized hostile takes 3 more damage.' },
  },
  {
    id: 'event-yard-shift',
    name: 'A clerk sounds the alarm',
    line: 'A depot enforcer answers the Evantis alarm and pushes a band closer.',
    kind: 'shift',
    site: 'evantis-yard',
    answer: { label: 'Give ground', note: 'The crew falls back one band.' },
  },
  {
    id: 'event-yard-crate',
    name: 'A crate is written off',
    line: 'A clerk writes off a crate to save the paperwork: 3 scrap loose on the field.',
    kind: 'salvage',
    site: 'evantis-yard',
    answer: { label: 'Strip the crate', note: '3 more scrap. +2 Heat.' },
  },
];

export const eventById = (id: string): FightEvent | undefined => EVENTS.find((e) => e.id === id);
