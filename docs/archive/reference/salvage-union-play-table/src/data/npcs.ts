import type { Unit, Weapon } from '../engine/core';
import type { Objective } from '../engine/scene';
import { HEAVILY_ARMOURED, SHIELD_DOME } from '../engine/combat';

const weapon = (
  id: string,
  name: string,
  damage: number,
  damageType: 'SP' | 'HP',
  range: Weapon['range'],
  traits: string[] = [],
): Weapon => ({ id, name, damage, damageType, range, traits });

export interface NpcProfile {
  id: string;
  name: string;
  kind: 'mech' | 'pilot' | 'creature';
  maxSp: number;
  maxEp: number;
  heatCap: number;
  tech: number;
  salvage: number;
  traits: string[];
  weapons: Weapon[];
  note: string;
  critTable: 'standard' | 'reinforced';
  /** Hit Points for anything that is not a Mech. Defaults to 4. */
  hp?: number;
}

/** NPC profiles straight from the quickstart's Mediator section. */
export const NPC_PROFILES: NpcProfile[] = [
  {
    id: 'mule-hauler',
    name: '\u2018Hauler\u2019 Mule',
    kind: 'mech', maxSp: 12, maxEp: 6, heatCap: 6, tech: 1, salvage: 6,
    traits: [], critTable: 'standard',
    weapons: [weapon('mule-50cal', '.50 Cal Machine Gun', 2, 'SP', 'Close', ['Ballistic'])],
    note: 'Wastelander cargo Mech with rudimentary defences.',
  },
  {
    id: 'mule-leaky',
    name: '\u2018Leaky\u2019 Mule',
    kind: 'mech', maxSp: 9, maxEp: 9, heatCap: 9, tech: 1, salvage: 8,
    traits: ['Hazard Protected'], critTable: 'standard',
    weapons: [weapon('saw-arm', 'Cutting Saw Arm', 2, 'SP', 'Close', ['Melee'])],
    note: 'Protected chassis: ignores hazardous environmental effects.',
  },
  {
    id: 'thresher',
    name: '\u2018Butcher\u2019 Thresher',
    kind: 'mech', maxSp: 15, maxEp: 6, heatCap: 10, tech: 1, salvage: 8,
    traits: [HEAVILY_ARMOURED], critTable: 'standard',
    weapons: [weapon('red-laser', 'Red Laser', 3, 'SP', 'Medium', ['Energy'])],
    note: 'Heavily Armoured: a Nailed It against it counts as a normal hit and deals no bonus damage.',
  },
  {
    id: 'mirrorball',
    name: '\u2018Evantis Sentinel\u2019 Mirrorball',
    kind: 'mech', maxSp: 21, maxEp: 14, heatCap: 8, tech: 2, salvage: 10,
    traits: [SHIELD_DOME], critTable: 'standard',
    weapons: [weapon('missile-pod', 'Missile Pod', 6, 'SP', 'Long', ['Explosive', 'Area Effect (2)'])],
    note: 'Advanced Shield Dome: a Standard Action raises it. While up, damage to it or to anything at its range band burns EP instead, and only the overflow lands.',
  },
  {
    id: 'mazonas-buzzard',
    name: '\u2018Buzzard\u2019 Mazonas',
    kind: 'mech', maxSp: 6, maxEp: 10, heatCap: 6, tech: 1, salvage: 4,
    traits: ['Hover'], critTable: 'standard',
    weapons: [weapon('flamethrower', 'Flamethrower', 1, 'SP', 'Close', ['Overheat', 'Weapon Link (2x)'])],
    note: 'Hover chassis. Weapon-linked flamers: two attacks per action.',
  },
  {
    id: 'mazonas-gladiator',
    name: '\u2018Evantis Gladiator\u2019 Brawler',
    kind: 'mech', maxSp: 25, maxEp: 10, heatCap: 14, tech: 3, salvage: 4,
    traits: [], critTable: 'standard',
    weapons: [weapon('red-pulse', 'Red Pulse Laser', 5, 'SP', 'Close', ['Energy'])],
    note: 'Close Range Protocols: +1 SP at Close Range.',
  },
  {
    id: 'wastelander',
    name: 'Wastelander',
    kind: 'pilot', maxSp: 0, maxEp: 0, heatCap: 0, tech: 1, salvage: 0, hp: 2,
    traits: [], critTable: 'standard',
    weapons: [weapon('improvised', 'Improvised Weapons', 2, 'HP', 'Close')],
    note: 'HP 2. Common denizens of the wastes.',
  },
  {
    id: 'trooper',
    name: 'Trooper',
    kind: 'pilot', maxSp: 0, maxEp: 0, heatCap: 0, tech: 1, salvage: 0, hp: 4,
    traits: [], critTable: 'standard',
    weapons: [weapon('pistol', 'Pistol', 3, 'HP', 'Close', ['Ballistic'])],
    note: 'HP 4. Combat-trained wastelander.',
  },
  {
    id: 'waster-mob',
    name: 'Waster Mob',
    kind: 'pilot', maxSp: 0, maxEp: 0, heatCap: 0, tech: 1, salvage: 0, hp: 4,
    traits: [], critTable: 'standard',
    weapons: [weapon('mob-improvised', 'Improvised Weapons', 3, 'HP', 'Close')],
    note: 'HP 4. Half a dozen wasters treated as one squad.',
  },
  {
    id: 'missile-squad',
    name: 'Missile Squad',
    kind: 'pilot', maxSp: 0, maxEp: 0, heatCap: 0, tech: 1, salvage: 0, hp: 8,
    traits: [], critTable: 'standard',
    weapons: [weapon('spearhead', 'Spearhead AMGM', 3, 'SP', 'Long', ['Explosive', 'Area Effect (1)'])],
    note: 'HP 8. A squad with a mobile missile launcher.',
  },

  // ------------------------------------------------------------- raiders
  {
    id: 'scab-looter',
    name: '\u2018Scab\u2019 Looter',
    kind: 'mech', maxSp: 8, maxEp: 6, heatCap: 6, tech: 1, salvage: 5,
    traits: [], critTable: 'standard',
    weapons: [weapon('scrap-cannon', 'Scrap Cannon', 2, 'SP', 'Close', ['Ballistic'])],
    note: 'Light raider frame built out of other people\u2019s wrecks. Fast, thin, and cheap to field in numbers.',
  },
  {
    id: 'mule-ram',
    name: '\u2018Battering\u2019 Mule',
    kind: 'mech', maxSp: 14, maxEp: 4, heatCap: 6, tech: 1, salvage: 7,
    traits: [HEAVILY_ARMOURED], critTable: 'standard',
    weapons: [weapon('ram-prow', 'Ram Prow', 4, 'SP', 'Close', ['Melee', 'Deadly'])],
    note: 'A cargo frame with a plough welded to the front. Walks straight in and hits hard up close.',
  },
  {
    id: 'ironbreaker',
    name: '\u2018Foundry\u2019 Ironbreaker',
    kind: 'mech', maxSp: 18, maxEp: 8, heatCap: 10, tech: 2, salvage: 9,
    traits: [HEAVILY_ARMOURED], critTable: 'reinforced',
    weapons: [
      weapon('slag-mortar', 'Slag Mortar', 3, 'SP', 'Medium', ['Explosive', 'Area Effect (1)']),
      weapon('iron-fist', 'Iron Fist', 2, 'SP', 'Close', ['Melee']),
    ],
    note: 'Slag hauler with a mortar on the roof. Heavy armour and a second weapon for when the fight closes.',
  },

  // ------------------------------------------------------------- security
  {
    id: 'corp-marshal',
    name: '\u2018Evantis Marshal\u2019 Enforcer',
    kind: 'mech', maxSp: 20, maxEp: 12, heatCap: 8, tech: 3, salvage: 10,
    traits: [], critTable: 'standard',
    weapons: [weapon('suppression-array', 'Suppression Array', 3, 'SP', 'Medium', ['Ballistic', 'Jamming', 'Targeter'])],
    note: 'Corporate law on legs: its fire jams whatever it hits, and it tags the target it wants down.',
  },
  {
    id: 'reed-sniper',
    name: '\u2018Reed\u2019 Sniper Lance',
    kind: 'mech', maxSp: 10, maxEp: 8, heatCap: 6, tech: 2, salvage: 8,
    traits: [], critTable: 'standard',
    weapons: [weapon('long-rifle', 'Long Rifle', 4, 'SP', 'Long', ['Deadly', 'Snipe'])],
    note: 'Sits at Long Range and shoots over cover. Fragile if anything reaches it.',
  },
  {
    id: 'flak-team',
    name: 'Flak Team',
    kind: 'pilot', maxSp: 0, maxEp: 0, heatCap: 0, tech: 2, salvage: 0, hp: 6,
    traits: [], critTable: 'standard',
    weapons: [weapon('flak-battery', 'Flak Battery', 2, 'SP', 'Long', ['Explosive', 'Area Effect (2)'])],
    note: 'HP 6. A crew-served gun that arcs shells over cover at Long Range.',
  },

  // ------------------------------------------------------------- wasteland creatures
  {
    id: 'rust-wasps',
    name: 'Rust Wasp Swarm',
    kind: 'creature', maxSp: 0, maxEp: 0, heatCap: 0, tech: 1, salvage: 0, hp: 5,
    traits: ['Vulnerable'], critTable: 'standard',
    weapons: [weapon('wasp-sting', 'Sting', 1, 'HP', 'Close', ['Anti-Organic'])],
    note: 'HP 5. Vulnerable: any hit on the swarm deals double damage. They die fast and they come in numbers.',
  },
  {
    id: 'ash-hound',
    name: 'Ash Hound Pack',
    kind: 'creature', maxSp: 0, maxEp: 0, heatCap: 0, tech: 1, salvage: 0, hp: 4,
    traits: [], critTable: 'standard',
    weapons: [weapon('pack-bite', 'Pack Bite', 2, 'HP', 'Close', ['Melee'])],
    note: 'HP 4. Wild dogs of the ash flats. They close the distance and stay close.',
  },
];

export const npcById = (id: string): NpcProfile | undefined => NPC_PROFILES.find((n) => n.id === id);

/**
 * How much punishment a hostile takes on the live stage. The quickstart stat
 * lines are written for a skirmish round; a scene here runs in real time, so a
 * straight copy folds in the first exchange and the events never land. The
 * scale keeps the same rules and the same weapons, and gives a job room to be
 * a job.
 */
const GRIT: Record<NpcProfile['kind'], number> = { mech: 2.2, pilot: 2, creature: 2 };

export const makeNpcUnit = (id: string, suffix: string, range: Unit['range']): Unit => {
  const p = npcById(id);
  if (!p) throw new Error(`Unknown NPC profile: ${id}`);
  // Mechs are tracked by Structure Points; everything else by Hit Points.
  const sp = Math.ceil(p.maxSp * GRIT[p.kind]);
  const hp = Math.ceil((p.kind === 'mech' ? 10 : p.hp ?? 4) * GRIT[p.kind]);
  return {
    id: `npc-${id}-${suffix}`,
    name: suffix ? `${p.name} ${suffix}` : p.name,
    side: 'npc',
    kind: p.kind,
    range,
    sp,
    maxSp: sp,
    hp,
    maxHp: hp,
    ep: p.maxEp,
    maxEp: p.maxEp,
    heat: 0,
    heatCap: p.heatCap || 0,
    stress: 0,
    stressCap: 0,
    tech: p.tech,
    salvage: p.salvage,
    cargo: 0,
    weapons: p.weapons,
    traits: p.traits,
    systems: [],
    modules: [],
    critTable: p.critTable,
    shieldActive: false,
    shutdown: false,
    destroyed: false,
    // Crews with a Mech press an advantage; creatures close fast; people on foot take the miss.
    aggression: p.kind === 'mech' ? 0.7 : p.kind === 'creature' ? 0.6 : 0.45,
  };
};

export interface Encounter {
  id: string;
  name: string;
  blurb: string;
  roster: { npc: string; range: Unit['range'] }[];
  /** What counts as a win; not every job is a body count. */
  objective: Objective;
}

export const ENCOUNTERS: Encounter[] = [
  {
    id: 'raider-sweep',
    name: 'Raider Sweep',
    blurb: 'A Buzzard running hit-and-run with two frames covering it, hunting scrap.',
    roster: [
      { npc: 'mazonas-buzzard', range: 'Close' },
      { npc: 'mule-leaky', range: 'Medium' },
      { npc: 'scab-looter', range: 'Medium' },
    ],
    objective: { kind: 'destroy' },
  },
  {
    id: 'corpo-lance',
    name: 'Corpo Lance',
    blurb: 'An Evantis Gladiator with a Thresher in support. Break the Gladiator and the lance folds.',
    roster: [
      { npc: 'mazonas-gladiator', range: 'Close' },
      { npc: 'thresher', range: 'Medium' },
      { npc: 'trooper', range: 'Close' },
    ],
    objective: { kind: 'target', profileId: 'mazonas-gladiator', label: 'Evantis Gladiator' },
  },
  {
    id: 'wreckers',
    name: 'Wreckers',
    blurb: 'A shielded missile platform and its scavenger escort. Hold the line while the crawler hauls the wreck clear.',
    roster: [
      { npc: 'mirrorball', range: 'Long' },
      { npc: 'wastelander', range: 'Close' },
      { npc: 'trooper', range: 'Close' },
    ],
    objective: { kind: 'survive', volleys: 6 },
  },
  {
    id: 'toll-road',
    name: 'Toll Road',
    blurb: 'A cargo Mule and a squad with a rifle. Someone has decided the road belongs to them.',
    roster: [
      { npc: 'mule-hauler', range: 'Medium' },
      { npc: 'trooper', range: 'Close' },
      { npc: 'trooper', range: 'Medium' },
    ],
    objective: { kind: 'destroy' },
  },
  {
    id: 'wasp-nest',
    name: 'Wasp Nest',
    blurb: 'A nest of rust wasp swarms boiling out of the dunes. They die fast, and they keep coming.',
    roster: [
      { npc: 'rust-wasps', range: 'Close' },
      { npc: 'rust-wasps', range: 'Close' },
      { npc: 'rust-wasps', range: 'Medium' },
      { npc: 'rust-wasps', range: 'Medium' },
      { npc: 'rust-wasps', range: 'Long' },
      { npc: 'rust-wasps', range: 'Medium' },
      { npc: 'rust-wasps', range: 'Close' },
      { npc: 'rust-wasps', range: 'Long' },
    ],
    objective: { kind: 'destroy' },
  },
  {
    id: 'long-shot',
    name: 'Long Shot',
    blurb: 'A sniper lance on the ridge with a flak team under it. Break the sniper and the ridge goes quiet.',
    roster: [
      { npc: 'reed-sniper', range: 'Far' },
      { npc: 'flak-team', range: 'Long' },
      { npc: 'trooper', range: 'Close' },
    ],
    objective: { kind: 'target', profileId: 'reed-sniper', label: 'Reed Sniper Lance' },
  },
  {
    id: 'convoy-run',
    name: 'Convoy Run',
    blurb: 'A looter pack, a cargo Mule and a corporate Enforcer on the same road. Keep the convoy alive until it clears.',
    roster: [
      { npc: 'scab-looter', range: 'Close' },
      { npc: 'mule-hauler', range: 'Medium' },
      { npc: 'trooper', range: 'Medium' },
      { npc: 'corp-marshal', range: 'Long' },
    ],
    objective: { kind: 'survive', volleys: 7 },
  },
  {
    id: 'salt-ambush',
    name: 'Salt Ambush',
    blurb: 'An Ironbreaker dug in behind the salt crust, its mortar walking shells across the flats. Hold the ground until it runs dry.',
    roster: [
      { npc: 'ironbreaker', range: 'Medium' },
      { npc: 'ash-hound', range: 'Close' },
    ],
    objective: { kind: 'survive', volleys: 5 },
  },
  {
    id: 'breaker-yard',
    name: 'Breaker Yard',
    blurb: 'A ram Mule and its looter escort, working the breaker yard. Nothing subtle about either of them.',
    roster: [
      { npc: 'mule-ram', range: 'Close' },
      { npc: 'scab-looter', range: 'Medium' },
      { npc: 'scab-looter', range: 'Long' },
    ],
    objective: { kind: 'destroy' },
  },
];

export const encounterById = (encounterId: string): Encounter =>
  ENCOUNTERS.find((e) => e.id === encounterId) ?? ENCOUNTERS[0];

export const buildEncounter = (encounterId: string): Unit[] => {
  const enc = ENCOUNTERS.find((e) => e.id === encounterId) ?? ENCOUNTERS[0];
  return enc.roster.map((entry, i) => makeNpcUnit(entry.npc, enc.roster.length > 1 ? `${String.fromCharCode(65 + i)}` : '', entry.range));
};
