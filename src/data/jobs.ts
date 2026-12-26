import { GATES, type Zone } from './town';

export type JobKind = 'timed' | 'keyed' | 'unstable';

export interface JobDef {
  id: string;
  zone: Zone;
  day: number;
  kind: JobKind;
  gateId: string;
  gateName: string;
  title: string;
  desc: string;
  reward: number;
}

export const JOB_KIND_LABEL: Record<JobKind, string> = {
  timed: 'Timed',
  keyed: 'Keyed',
  unstable: 'Unstable',
};

// Build guess: job pay per gate type, in the shop's local money.
export const JOB_REWARD: Record<JobKind, number> = { timed: 30, keyed: 40, unstable: 50 };

// Reputation ranks from planning/04-breacher-shops.md.
export const RANK2_JOBS = 3; // Regular: key copies, hints
export const RANK3_JOBS = 8; // Trusted: anchors, ward, key recharge (or one crew-gate job)
export const RANK_TITLES: Record<1 | 2 | 3, string> = { 1: 'Known face', 2: 'Regular', 3: 'Trusted' };

export function rankForJobs(done: number): 1 | 2 | 3 {
  if (done >= RANK3_JOBS) return 3;
  if (done >= RANK2_JOBS) return 2;
  return 1;
}

interface JobSeed {
  gateId: string;
  title: string;
  desc: string;
}

const TIMED_SEEDS: Record<Zone, JobSeed[]> = {
  modern: [
    { gateId: 'B01', title: 'Bridge courier', desc: 'Cross B01 Old Bridge while its timed window is open.' },
    { gateId: 'B03', title: 'Dock delivery', desc: 'Cross B03 The Docks while its timed window is open.' },
  ],
  scifi: [
    { gateId: 'B01', title: 'Skybridge relay', desc: 'Cross B01 Old Bridge while its timed window is open.' },
    { gateId: 'B10', title: 'Beacon sync', desc: 'Cross B10 Harbor Light while its timed window is open.' },
  ],
  fantasy: [
    { gateId: 'B03', title: 'Wharf errand', desc: 'Cross B03 The Docks while its timed window is open.' },
    { gateId: 'B10', title: 'Watchtower message', desc: 'Cross B10 Harbor Light while its timed window is open.' },
  ],
};

const KEYED_SEEDS: Record<Zone, JobSeed> = {
  modern: { gateId: 'B02', title: 'Vault clearance', desc: 'Cross B02 The Vault with the Modern key card or a copy.' },
  scifi: { gateId: 'B05', title: 'Server hall errand', desc: 'Cross B05 Undercroft server hall with the Sci-fi cipher or a copy.' },
  fantasy: { gateId: 'B06', title: 'Pier 4 run', desc: 'Cross B06 Docks pier 4 with the Fantasy rune or a copy.' },
};

const UNSTABLE_SEEDS: Record<Zone, JobSeed> = {
  modern: { gateId: 'B09', title: 'Old line sample', desc: 'Cross B09 Undercroft old line into Grayhaven. Hazard: glass dust on arrival.' },
  scifi: { gateId: 'B07', title: 'Alley static run', desc: 'Cross B07 Market back alley into Neon Grid. Hazard: cold static on arrival.' },
  fantasy: { gateId: 'B08', title: 'Glasshouse test', desc: 'Cross B08 The Glasshouse into Marrowhold. Hazard: rune heat on arrival.' },
};

function makeJob(zone: Zone, day: number, kind: JobKind, seed: JobSeed): JobDef {
  const g = GATES.find((x) => x.id === seed.gateId);
  return {
    id: `${zone}-d${day}-${kind}`,
    zone,
    day,
    kind,
    gateId: seed.gateId,
    gateName: g ? `${g.id} ${g.name}` : seed.gateId,
    title: seed.title,
    desc: seed.desc,
    reward: JOB_REWARD[kind],
  };
}

// Three jobs at a time: one timed, one keyed, one unstable. The board turns over each game day.
export function getJobs(zone: Zone, day: number): JobDef[] {
  const d = Math.max(1, day);
  const timed = TIMED_SEEDS[zone][(d - 1) % TIMED_SEEDS[zone].length];
  return [
    makeJob(zone, d, 'timed', timed),
    makeJob(zone, d, 'keyed', KEYED_SEEDS[zone]),
    makeJob(zone, d, 'unstable', UNSTABLE_SEEDS[zone]),
  ];
}

// Rank 2 hints. S4: a hint gives one step, never the full answer.
export const KEY_HINTS: Record<Zone, string[]> = {
  modern: [
    'North bank first: the Modern key card is in Vault Quarter.',
    'Look at the Vault (L4). The key card waits in the security office.',
    'Stand at the crystal in the Vault security office and press E to take the key card.',
  ],
  scifi: [
    'North of the river: the Sci-fi cipher is in Spire Heights.',
    'Look at Grand Central Tower (L2). The cipher waits at the data core.',
    'Stand at the crystal at the Tower data core and press E to take the cipher.',
  ],
  fantasy: [
    'South bank: the Fantasy rune is in Market Row.',
    'Look at the Market (L5). The rune waits at the Guild ledger.',
    'Stand at the crystal at the Guild ledger by the Market and press E to take the rune.',
  ],
};
