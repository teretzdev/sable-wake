// Camp and crawler data (build order step 4: planning/23-raid-basis.md).
// Engine-free. Kits, goals, stash, garage cost and starter state for the solo camp.

export type KitId = 'scout' | 'bruiser' | 'hauler';

export interface CampKit {
  id: KitId;
  name: string;
  blurb: string;
  footHp: number;
  footSpeedBonus: number;
  bagSmallBonus: number;
}

export const CAMP_KITS: CampKit[] = [
  { id: 'scout', name: 'Scout Kit', blurb: 'The standard foot kit: 100 health, full speed, 10 small slots.', footHp: 100, footSpeedBonus: 0, bagSmallBonus: 0 },
  { id: 'bruiser', name: 'Bruiser Kit', blurb: 'Heavy pads: 120 health on foot, 0.5 m/s slower, 10 small slots.', footHp: 120, footSpeedBonus: -0.5, bagSmallBonus: 0 },
  { id: 'hauler', name: 'Hauler Kit', blurb: 'Deep pockets: 12 small slots, 90 health.', footHp: 90, footSpeedBonus: 0, bagSmallBonus: 2 },
];

export type GoalId = 'any' | 'rare2' | 'old';

export interface CampGoal {
  id: GoalId;
  name: string;
  blurb: string;
}

export const CAMP_GOALS: CampGoal[] = [
  { id: 'any', name: 'Get out with anything', blurb: 'Escape with at least one item.' },
  { id: 'rare2', name: 'Find 2 rare parts', blurb: 'Escape with 2 rare parts in the small bag.' },
  { id: 'old', name: 'Take the old mecha', blurb: 'Escape in the old mecha from the old bay.' },
];

export interface CampStash {
  common: number; // small common parts
  rare: number; // small rare parts
  heavy: number; // heavy parts (mecha bag)
  fuel: number; // fuel cells (mecha bag)
  mecha: number; // mechas parked in the crawler garage (brought into a raid, lost if you leave them)
}

// One mecha built in the Garage costs this much from the stash (first-test guess).
export const GARAGE_COST: Record<'heavy' | 'rare' | 'fuel', number> = { heavy: 2, rare: 2, fuel: 1 };

// You start with one old depot mecha in the crawler.
export const STARTER_STASH: CampStash = { common: 0, rare: 0, heavy: 0, fuel: 0, mecha: 1 };

export const STASH_LABEL: Record<keyof CampStash, string> = {
  common: 'Common parts',
  rare: 'Rare parts',
  heavy: 'Heavy parts',
  fuel: 'Fuel cells',
  mecha: 'Mechas',
};
