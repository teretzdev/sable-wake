// How a job opens and how the crew closes it. Each option is a real choice with
// a cost, not a caption: an intro moves the ground the fight starts on, an outro
// changes what comes home. The rules that apply them live in engine/framing.
import type { IntroId, OutroId } from '../engine/framing';
import type { CoverKind, HazardKind } from '../engine/terrain';

export interface Intro {
  id: IntroId;
  name: string;
  kicker: string;
  line: string;
  /** Only jobs at this site offer the intro. Absent means it is offered everywhere. */
  site?: string;
  /** The trade, in one short line for the card. */
  effect: string;
  /** Bands the opposition shifts: positive is further away. */
  shift: number;
  /** Added to every shot the crew takes this scene. */
  aim: number;
  /** Part of the opposition's first activation already spent, 0 to 1. */
  headStart: number;
  /** Heat the crew starts the fight with. */
  heat?: number;
  /** Cover the crew gets at the band it stands in. */
  cover?: CoverKind;
  /** Bad ground laid for one side. */
  hazard?: HazardKind;
  hazardSide?: 'union' | 'npc';
  /** Salvage already marked on the field, paid on a win. */
  loot?: { tech: number; amount: number };
  /** Stress the crew starts the fight with. */
  stress?: number;
}

export const INTROS: Intro[] = [
  {
    id: 'quiet',
    name: 'Roll in quiet',
    kicker: 'Steady',
    line: 'Lights off and engine low. Nobody fires until you choose to.',
    effect: 'Nothing changes. The field is the field.',
    shift: 0, aim: 0, headStart: 0,
  },
  {
    id: 'scouted',
    name: 'Scout the ground',
    kicker: 'Patient',
    line: 'The drone goes first and marks the ground. They are still getting set when you arrive.',
    effect: '+1 to hit. They start one band further out.',
    shift: 1, aim: 1, headStart: 0,
  },
  {
    id: 'ambush',
    name: 'Walk into it',
    kicker: 'Reckless',
    line: 'Straight down the middle, no scout, no warning. They see you coming and they are close.',
    effect: 'They start one band closer and open fire almost at once.',
    shift: -1, aim: 0, headStart: 0.65,
  },
  {
    id: 'dust-cover',
    name: 'Come in behind cover',
    kicker: 'Careful',
    line: 'You roll in behind a dead hauler and fight from its shadow.',
    effect: 'Cover at your band. Dust costs you 1 on every shot.',
    shift: 0, aim: -1, headStart: 0, cover: 'wreck',
  },
  {
    id: 'night-run',
    name: 'Run dark',
    kicker: 'Quiet',
    line: 'No lamps, no beacon, no radio. They hear you too late to aim.',
    effect: 'They start one band out, +1 to hit, but the crew carries 1 Stress in.',
    shift: 1, aim: 1, headStart: 0, stress: 1,
  },
  {
    id: 'hammer-gate',
    name: 'Hammer the gate',
    kicker: 'Loud',
    line: 'You hit the gate at full burn with the reactor already hot.',
    effect: '+2 to hit, but the reactor starts at 4 Heat.',
    shift: 0, aim: 2, headStart: 0.2, heat: 4,
  },
  {
    id: 'salvage-first',
    name: 'Salvage first',
    kicker: 'Greedy',
    line: 'You stop for a loose crate on the way in, and lose the angle.',
    effect: '2 extra scrap, but they start one band further in.',
    shift: -1, aim: 0, headStart: 0, loot: { tech: 1, amount: 2 },
  },
  {
    id: 'shell-ground',
    name: 'Shell the ground',
    kicker: 'Heavy',
    line: 'A mortar pass walks in ahead of you. The ground burns where you will stand.',
    effect: '+1 to hit, but burning ground sits at your band.',
    shift: 0, aim: 1, headStart: 0, hazard: 'fire', hazardSide: 'union',
  },
  {
    id: 'bluff',
    name: 'Run the bluff',
    kicker: 'Loud',
    line: 'You call the crawler in on the radio and pretend it is close. They wait and look.',
    effect: 'They start one band out and hesitate (late first volley).',
    shift: 1, aim: 0, headStart: 0.3,
  },
  {
    id: 'flank',
    name: 'Flank them',
    kicker: 'Patient',
    line: 'You take the long way round and come up on their blind side.',
    effect: 'Cover at your band. Their first volley comes late.',
    shift: 0, aim: 0, headStart: 0.2, cover: 'crest',
  },
  {
    id: 'barrage',
    name: 'Call the barrage',
    kicker: 'Heavy',
    line: 'The crawler guns fire over your head and land on their line.',
    effect: 'Burning ground under them. Their first volley comes late.',
    shift: 0, aim: 0, headStart: 0.4, hazard: 'fire', hazardSide: 'npc',
  },
  {
    id: 'no-quarter',
    name: 'No quarter',
    kicker: 'Cold',
    line: 'No warning, no prisoners, no talking. The crew goes in angry.',
    effect: '+2 to hit, but the crew starts with 2 Stress.',
    shift: 0, aim: 2, headStart: 0, stress: 2,
  },

  // ------------------------------------------------------- site intros
  {
    id: 'barrow-market',
    name: 'Walk the stalls',
    kicker: 'Quiet',
    site: 'barrowtown',
    line: 'You come in through the market crowd with the engine low and lose yourself in the noise.',
    effect: '+1 to hit. Cover at your band.',
    shift: 0, aim: 1, headStart: 0, cover: 'wreck',
  },
  {
    id: 'barrow-crates',
    name: 'Cut through the crates',
    kicker: 'Reckless',
    site: 'barrowtown',
    line: 'You take the straight line over the stacked stalls. They hear the splintering and turn.',
    effect: 'They start one band closer. +1 to hit while they scramble.',
    shift: -1, aim: 1, headStart: 0.2,
  },
  {
    id: 'salt-run',
    name: 'Run the white line',
    kicker: 'Fast',
    site: 'salt-flats',
    line: 'You hold the lakebed line at full speed and throw salt the whole way.',
    effect: '+1 to hit. They start one band further out.',
    shift: 1, aim: 1, headStart: 0,
  },
  {
    id: 'salt-barge',
    name: 'Park behind the ore barge',
    kicker: 'Patient',
    site: 'salt-flats',
    line: 'You tuck the frame behind a dead ore barge and wait for their first move.',
    effect: 'Cover at your band. Their first volley comes late.',
    shift: 0, aim: 0, headStart: 0.3, cover: 'wreck',
  },
  {
    id: 'chapel-bell',
    name: 'Ring the bell first',
    kicker: 'Loud',
    site: 'rust-chapel',
    line: 'The keepers ring the great bell as you walk in. The noise hides you, and your aim.',
    effect: 'They hesitate (late first volley), but dust costs you 1 on every shot.',
    shift: 0, aim: -1, headStart: 0.5,
  },
  {
    id: 'chapel-plate',
    name: 'Take a relic plate',
    kicker: 'Practical',
    site: 'rust-chapel',
    line: 'The keepers bolt a dead plate to your shoulder and wave you on.',
    effect: 'Cover at your band. The plate is heavy: +2 Heat.',
    shift: 0, aim: 0, headStart: 0, cover: 'crest', heat: 2,
  },
  {
    id: 'relay-listen',
    name: 'Listen on the dead band',
    kicker: 'Quiet',
    site: 'dead-relay',
    line: 'You sit on the dead frequency and learn which way they are looking before they see you.',
    effect: '+2 to hit. They start one band further out.',
    shift: 1, aim: 2, headStart: 0,
  },
  {
    id: 'relay-blind',
    name: 'Cut the tower feed',
    kicker: 'Cold',
    site: 'dead-relay',
    line: 'You put a round through the relay feed. Everything in the bunker wakes up blind.',
    effect: 'They start one band out and hesitate. The crew carries 1 Stress in.',
    shift: 1, aim: 0, headStart: 0.5, stress: 1,
  },
  {
    id: 'yard-paper',
    name: 'Show the paperwork',
    kicker: 'Paperwork',
    site: 'evantis-yard',
    line: 'You wave a forged work order at the gate. The clerks argue about it while you roll in.',
    effect: 'They hesitate (late first volley). The bluff leaves 1 Stress.',
    shift: 0, aim: 0, headStart: 0.6, stress: 1,
  },
  {
    id: 'yard-gate',
    name: 'Hit the gate first',
    kicker: 'Loud',
    site: 'evantis-yard',
    line: 'You put the frame through the depot gate before the alarm can sound.',
    effect: 'They start one band closer. +2 to hit while they scramble.',
    shift: -1, aim: 2, headStart: 0.4,
  },
];

export interface Outro {
  id: OutroId;
  name: string;
  kicker: string;
  line: string;
  effect: string;
  /** Multiplier on the salvage piles the field gives up. */
  salvage: number;
  /** Scrap taken on top of the wrecks, whatever the piles say. */
  flat?: { tech: number; amount: number };
  /** Stress carried home on top of the fight. */
  stress: number;
  /** Standing with the patron, on top of the job result. */
  standing: number;
  /** Structure patched from the wrecks, on a win. */
  repair?: number;
}

export const OUTROS: Outro[] = [
  {
    id: 'field',
    name: 'Hold the field',
    kicker: 'Careful',
    line: 'You take the wrecks that are yours and leave the rest where it fell.',
    effect: 'Normal salvage. Stress and standing as usual.',
    salvage: 1, stress: 0, standing: 0,
  },
  {
    id: 'strip',
    name: 'Strip it bare',
    kicker: 'Greedy',
    line: 'Cranes out. Everything that moves goes in the hold, the patron\u2019s share too.',
    effect: '+50% salvage, +1 Stress, the patron drops a step.',
    salvage: 1.5, stress: 1, standing: -1,
  },
  {
    id: 'handover',
    name: 'Hand the site over',
    kicker: 'Clean',
    line: 'You leave the wrecks for the patron and take only what the contract pays.',
    effect: 'Half salvage, \u22121 Stress, the patron gains a step.',
    salvage: 0.5, stress: -1, standing: 1,
  },
  {
    id: 'tow',
    name: 'Tow the wrecks home',
    kicker: 'Slow',
    line: 'You hook the wrecks to the crawler and drag them home. It takes all night.',
    effect: 'Half salvage + 3 Tech 1 scrap, +1 Stress.',
    salvage: 0.5, flat: { tech: 1, amount: 3 }, stress: 1, standing: 0,
  },
  {
    id: 'patch',
    name: 'Patch from the wrecks',
    kicker: 'Practical',
    line: 'You cut plate off the dead and weld it onto your own frame before you leave.',
    effect: 'Half salvage, 3 Structure patched on a win.',
    salvage: 0.5, stress: 0, standing: 0, repair: 3,
  },
  {
    id: 'bury',
    name: 'Bury the dead',
    kicker: 'Decent',
    line: 'You spend the afternoon on the graves and leave the wreck field alone.',
    effect: '\u22121 Stress, the patron gains a step, three quarters salvage.',
    salvage: 0.75, stress: -1, standing: 1,
  },
  {
    id: 'prisoners',
    name: 'Take prisoners',
    kicker: 'Human',
    line: 'You pull the crews out of the wrecks and haul them back to the crawler.',
    effect: 'Half salvage, \u22122 Stress, the patron gains a step.',
    salvage: 0.5, stress: -2, standing: 1,
  },
  {
    id: 'sell-site',
    name: 'Sell the site',
    kicker: 'Corporate',
    line: 'You sell the coordinates of the wreck field and leave it untouched.',
    effect: 'Three quarters salvage + 4 Tech 2 scrap, the patron drops a step.',
    salvage: 0.75, flat: { tech: 2, amount: 4 }, stress: 0, standing: -1,
  },
  {
    id: 'vanished',
    name: 'Strip and vanish',
    kicker: 'Ruthless',
    line: 'You strip the field to the frame and are gone before anyone comes to look.',
    effect: 'Double salvage, +2 Stress, the patron drops two steps.',
    salvage: 2, stress: 2, standing: -2,
  },
  {
    id: 'crew-share',
    name: 'Cut the crew in',
    kicker: 'Generous',
    line: 'You leave most of the salvage for the crew and take your share last.',
    effect: 'Half salvage, \u22122 Stress. No change with the patron.',
    salvage: 0.5, stress: -2, standing: 0,
  },
  {
    id: 'parts',
    name: 'Cut for parts',
    kicker: 'Engineer',
    line: 'You take only the parts that fit your own frame and leave the scrap.',
    effect: 'Half salvage + 2 Tech 3 scrap.',
    salvage: 0.5, flat: { tech: 3, amount: 2 }, stress: 0, standing: 0,
  },
  {
    id: 'mediator',
    name: 'Call the Mediator',
    kicker: 'Paperwork',
    line: 'You file the field with the Mediator before you touch a single bolt.',
    effect: '2 Tech 1 scrap, +1 Stress, the patron gains a step.',
    salvage: 1, flat: { tech: 1, amount: 2 }, stress: 1, standing: 1,
  },
];
