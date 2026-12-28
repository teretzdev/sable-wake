// What the crawler meets on the dead road. One dilemma per drive, two ways
// through it, and no time cost: the clock keeps running while the crew decides.
// Text and knobs only, so engine/road can apply them and tests can read them.
import type { CoverKind, HazardKind } from '../engine/terrain';

export interface RoadOption {
  id: string;
  /** What the crew does, in two or three words. */
  name: string;
  /** The scene, in one line. */
  line: string;
  /** The trade, in one short line for the card. */
  effect: string;
  /** Bands the opposition shifts: positive is further away. */
  shift?: number;
  /** Heat the crew starts the fight with. */
  heat?: number;
  /** Stress the crew carries in. */
  stress?: number;
  /** Cover the crew gets at the band it stands in. */
  cover?: CoverKind;
  /** Bad ground laid for one side. */
  hazard?: HazardKind;
  hazardSide?: 'union' | 'npc';
  /** Salvage loaded on the deck, paid on a win. */
  loot?: { tech: number; amount: number; source: string };
}

export interface RoadEncounter {
  id: string;
  name: string;
  line: string;
  options: [RoadOption, RoadOption];
}

export const ROADS: RoadEncounter[] = [
  {
    id: 'road-hauler',
    name: 'A hauler off the shoulder',
    line: 'A cargo hauler is nose-down in the ditch, wheels still turning. The driver waves you down.',
    options: [
      {
        id: 'hauler-winched',
        name: 'Winch it out',
        line: 'You hitch the crane to the trailer and drag it back onto the hard pan.',
        effect: '+3 scrap from the load. The crew works the winch in the dust: 1 Stress.',
        stress: 1,
        loot: { tech: 1, amount: 3, source: 'Towed off the road' },
      },
      {
        id: 'hauler-passed',
        name: 'Keep rolling',
        line: 'You give the driver a wave and hold your line.',
        effect: 'Nothing changes. The job starts on the field as planned.',
      },
    ],
  },
  {
    id: 'road-cut',
    name: 'A turn onto the flats',
    line: 'A track leaves the road and cuts straight across the salt flats. No cover, no patrols, no witnesses.',
    options: [
      {
        id: 'cut-taken',
        name: 'Take the flats',
        line: 'You drop off the road and run the flats at speed, well off their line.',
        effect: 'They start one band further out. Soft ground at your band is bad ground.',
        shift: 1,
        hazard: 'unstable',
        hazardSide: 'union',
      },
      {
        id: 'cut-passed',
        name: 'Stay on the road',
        line: 'You stay where the maps are good and the ground is hard.',
        effect: 'Nothing changes. The job starts on the field as planned.',
      },
    ],
  },
  {
    id: 'road-core',
    name: 'A wreck with a live core',
    line: 'A burned-out frame lies open at the verge, reactor still ticking and warm.',
    options: [
      {
        id: 'core-cut',
        name: 'Cut the core loose',
        line: 'The crew pulls the core and walks it up the ramp by hand.',
        effect: '+2 scrap (tech 2). The core bleeds heat into your rig: +3 Heat at the start.',
        heat: 3,
        loot: { tech: 2, amount: 2, source: 'Core off the wreck' },
      },
      {
        id: 'core-left',
        name: 'Leave it',
        line: 'A live core on an open road is someone else\u2019s problem.',
        effect: 'Nothing changes. The job starts on the field as planned.',
      },
    ],
  },
  {
    id: 'road-gate',
    name: 'A gate across the road',
    line: 'A bar and two gun hands. They want a toll for a road nobody maintains.',
    options: [
      {
        id: 'gate-talked',
        name: 'Talk them down',
        line: 'You lean on the horn and talk until they lift the bar and wave you through.',
        effect: 'They start one band further out while they argue about you. The bluff leaves 1 Stress.',
        shift: 1,
        stress: 1,
      },
      {
        id: 'gate-rammed',
        name: 'Ram the gate',
        line: 'You take the bar on the front bumper at speed and keep going.',
        effect: 'They start one band closer. The gate lands at your band as cover.',
        shift: -1,
        cover: 'wreck',
      },
    ],
  },
  {
    id: 'road-ford',
    name: 'A washed-out ford',
    line: 'The creek is up and the bridge is gone. The banks are steep and soft.',
    options: [
      {
        id: 'ford-climbed',
        name: 'Ford it here',
        line: 'You drop into the water and climb the far bank under full burn.',
        effect: 'The bank is cover at your band. The climb costs heat: +2 Heat at the start.',
        heat: 2,
        cover: 'crest',
      },
      {
        id: 'ford-detoured',
        name: 'Back up and go round',
        line: 'You reverse out and take the long grade round the water.',
        effect: 'Nothing changes. The job starts on the field as planned.',
      },
    ],
  },
];

export const roadById = (id: string): RoadEncounter | undefined => ROADS.find((r) => r.id === id);

/** One option, looked up by its own id, with the road it belongs to. */
export function roadOption(id?: string): { road: RoadEncounter; option: RoadOption } | null {
  if (!id) return null;
  for (const road of ROADS) {
    const option = road.options.find((o) => o.id === id);
    if (option) return { road, option };
  }
  return null;
}
