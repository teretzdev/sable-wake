// Data shapes for town life (agents, buildings, regions, service points).
// These match the ideas of the Unity town-life tool (CIVIL-AI-SYSTEM):
// a population region fills houses and workplaces with agents; agents follow a routine and needs.
// Engine-free, plain data. Not wired to the game yet: they are the target shape for milestone 3.
// Note: `planning/22-data-shapes.md` has the short human-readable copy.

import type { Zone } from '../data/town';

export interface TownPos {
  x: number;
  z: number;
}

// An agent is one town NPC with a home, a job, needs and a daily routine.
export interface TownAgentDef {
  id: string; // stable text id, e.g. 'grayhaven-baker-01'
  name: string;
  zone: Zone;
  characterPoolId: string;
  homeId: string; // TownBuildingDef.id (kind 'house')
  workplaceId: string; // TownBuildingDef.id (kind 'workplace' | 'shop' | 'service')
  role: string; // work role at the workplace, e.g. 'baker'
  needs: TownNeeds;
  routine: TownRoutineEntry[];
}

// Needs run 0..100. A high need can pull an agent off work (or out of sleep).
export interface TownNeeds {
  sleep: number;
  food: number;
  social: number;
}

// Routine times are game minutes in the day (0 = dawn, 36 = dusk, 72 = next dawn).
export type TownActivity = 'sleep' | 'work' | 'eat' | 'social' | 'free';

export interface TownRoutineEntry {
  from: number; // game minutes, inclusive
  activity: TownActivity;
  buildingId: string;
  useSpotId?: string; // where in the building the agent stands or sits
}

export interface TownUseSpotDef {
  id: string;
  kind: 'bed' | 'desk' | 'stove' | 'counter' | 'stand' | 'seat';
  pos: TownPos;
  facing?: number; // radians
}

export interface TownBuildingDef {
  id: string;
  zone: Zone;
  name: string;
  kind: 'house' | 'workplace' | 'shop' | 'service' | 'landmark';
  useSpots: TownUseSpotDef[];
  workRoles: string[]; // roles the building can give to agents; empty for houses
}

// A region decides which agents may live where: pools, houses, workplaces, count.
export interface TownRegionDef {
  id: string;
  zone: Zone;
  name: string;
  characterPoolId: string;
  houseIds: string[];
  workplaceIds: string[];
  maxAgents: number;
}

export interface TownServicePointDef {
  id: string;
  zone: Zone;
  kind: 'shop' | 'clinic' | 'guard-post';
  buildingId: string;
  open?: { from: number; to: number }; // game minutes
}
