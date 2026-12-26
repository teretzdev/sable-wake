import type { Zone } from './town';

// ----- The Hinge lab (planning/13-evil-lab.md, H1-H4 and Caper 1 in 14-capers.md) -----
// Rooms sit in their own spaces, far from the town and the Hall, so the town map stays as it is.
export type LabRoom = 'map' | 'theatre';
export type DialMark = Zone | LabRoom;

// The Room Dial turns through the three layer marks (outer ring) and the two room marks (inner ring).
export const DIAL_MARKS: DialMark[] = ['modern', 'scifi', 'fantasy', 'map', 'theatre'];
export const ROOM_NAMES: Record<LabRoom, string> = { map: 'Map Room', theatre: 'Theatre' };

export function isLabRoom(mark: DialMark): mark is LabRoom {
  return mark === 'map' || mark === 'theatre';
}

export const MAP_ORIGIN = { x: 60, z: -230 };
export const THEATRE_ORIGIN = { x: -60, z: -230 };
// Local room layout: the door to the Hall is on the south wall (local +z), the player starts just inside it.
export const ROOM_START = { x: 0, z: 5.8 };
export const ROOM_DOOR = { lx: 0, lz: 8.36 };
export const ROOM_DOOR_INSIDE = { lx: 0, lz: 6.4 };
export const ROOM_ORIGIN: Record<LabRoom, { x: number; z: number }> = { map: MAP_ORIGIN, theatre: THEATRE_ORIGIN };

export function roomWorld(room: LabRoom, lx: number, lz: number): { x: number; z: number } {
  const o = ROOM_ORIGIN[room];
  return { x: o.x + lx, z: o.z + lz };
}

// Map Room walk rules: round wall, and the town model table in the center.
export function mapRoomWalkable(x: number, z: number): boolean {
  const lx = x - MAP_ORIGIN.x;
  const lz = z - MAP_ORIGIN.z;
  const r = Math.hypot(lx, lz);
  if (r > 8.15) return false;
  if (r < 2.95) return false;
  return true;
}

// Theatre walk rules: walls, the dais edge, the Chorus vat row, and the lectern.
export function theatreWalkable(x: number, z: number): boolean {
  const lx = x - THEATRE_ORIGIN.x;
  const lz = z - THEATRE_ORIGIN.z;
  if (Math.abs(lx) > 7.3 || lz < -4.8 || lz > 7.7) return false;
  if (lx > 4.85 && lz > -3.9 && lz < 5.9) return false;
  if (Math.hypot(lx - 2.7, lz + 2.7) < 0.9) return false;
  return true;
}

// ----- Applause, storm jars, and capers (The Borrowed Thunder, The Family Recipe) -----
export const APPLAUSE_MAX = 5;
export const APPLAUSE_TITLES = ['', 'Chuckle', 'Cackle', 'Peal', 'Ovation', 'The Marrow Laugh'];
export const JAR_CAP = 3;
export const VAT_CHARGES = 2;
export const VAT_MINUTES = 12; // game minutes in Mother's vat for the Stitched Colossus

// Suspicion (the cover meter): one track per layer, 0-6. planning/13-evil-lab.md.
export const SUSPICION_MAX = 6;
export const CHARITY_COST = 60; // local money or 3 tonic bottles, lowers this layer by 1
const SUSPICION_TITLES = ['Saint', 'Saint', 'Whispers', 'Watched', 'Warrant talk', 'One step from a raid', 'Raid!'];

export function suspicionTitle(n: number): string {
  const i = Math.max(0, Math.min(SUSPICION_MAX, Math.round(n)));
  return SUSPICION_TITLES[i];
}

export function applauseTitle(n: number): string {
  const i = Math.max(0, Math.min(APPLAUSE_MAX, Math.round(n)));
  return APPLAUSE_TITLES[i];
}

export interface CaperJobDef {
  zone: Zone;
  place: string; // layer and district line for the caper board
  action: string; // what the Doctor does, and the E prompt in town
  where: string; // the spot in town
  x: number; // town world position of the job spot (same spot in all three skins)
  z: number;
  color: string;
  applause: number;
}

export interface CaperDef {
  id: string;
  title: string;
  story: string;
  tagline: string; // subtitle line on the Map Room caper board
  markerTag: string; // footer line on the town job markers
  doneLine: string; // board line when all three jobs are done
  rewardLine: string; // board footer with the rewards
  planApplause: number; // planning aloud in the Map Room
  finishApplause: number; // clean scapegoat beat when all three jobs are done
  charges: number; // storm charges that fill the jars
  jobs: CaperJobDef[];
}

export const CAPERS: CaperDef[] = [
  {
    id: 'borrowed-thunder',
    title: 'The Borrowed Thunder',
    story: 'Borrow Sci-fi static on a clear Modern night and fire it into the Hinge storm-crown.',
    tagline: 'Caper 1 · three layer jobs, one borrowed storm',
    markerTag: 'THE BORROWED THUNDER · THE HINGE',
    doneLine: 'DONE — the storm is caught. Wake the Colossus in the Theatre.',
    rewardLine: 'Plan aloud +1 Applause · Bolt +2 storm charges · All 3 jobs +1 Applause',
    planApplause: 1,
    finishApplause: 1,
    charges: 2,
    jobs: [
      {
        zone: 'modern',
        place: 'Modern · Foundry Row',
        action: 'Throw the substation feed',
        where: 'City substation behind the clinic',
        x: 18.5,
        z: -13.6,
        color: '#4fb3e8',
        applause: 0,
      },
      {
        zone: 'scifi',
        place: 'Sci-fi · Docklands',
        action: 'Sign for the static draw',
        where: 'Docklands static yard',
        x: 38.6,
        z: 25.2,
        color: '#3fe6ff',
        applause: 0,
      },
      {
        zone: 'fantasy',
        place: 'Fantasy · Foundry Row',
        action: 'Bless the copper rod',
        where: 'Old forge on Foundry Row',
        x: 13.8,
        z: -9.4,
        color: '#f0c96a',
        applause: 1,
      },
    ],
  },
  {
    id: 'family-recipe',
    title: 'The Family Recipe',
    story:
      'Price gap: each layer buys its cheap resource at 10. Steal Kestrel\'s three-part patent at Glasshouse Green and sell one Marrow Tonic in all three layers for 20.',
    tagline: 'Caper 2 · three layer jobs, one recipe sold in all three',
    markerTag: 'THE FAMILY RECIPE · THE HINGE',
    doneLine: 'DONE — the tonic recipe and patent are yours. Sell Marrow Tonic at any shop.',
    rewardLine: 'Plan aloud +1 Applause · Garden speech +1 Applause · All 3 jobs: tonic, patent, 2 back doors',
    planApplause: 1,
    finishApplause: 0,
    charges: 0,
    jobs: [
      {
        zone: 'modern',
        place: 'Modern · Glasshouse Green',
        action: 'Pour the Night Jar and cut Marrow Bloom',
        where: 'City greenhouse and garden pavilion',
        x: -53.5,
        z: 31.4,
        color: '#4fb3e8',
        applause: 1,
      },
      {
        zone: 'scifi',
        place: 'Sci-fi · Glasshouse Green',
        action: 'Start the jammer and turn the bio-core crank',
        where: 'The bio dome',
        x: -49.2,
        z: 25.7,
        color: '#3fe6ff',
        applause: 0,
      },
      {
        zone: 'fantasy',
        place: 'Fantasy · Glasshouse Green',
        action: 'Swap the relic vial and collect alms',
        where: 'The enchanted grove',
        x: -57.2,
        z: 24.7,
        color: '#f0c96a',
        applause: 0,
      },
    ],
  },
];

export type CaperStage = 'idle' | 'active' | 'done';

// ----- Back doors (H5) and the Room Dial Lock (prompt 12, planning/13) -----
// Each back door has a brass tag and one town spot. Set the Room Dial to a layer, then walk out the back door in the Hall.
export interface BackDoorDef {
  id: string;
  tag: string;
  place: string; // district and landmark line
  x: number; // town world position (same spot in all three skins)
  z: number;
}

export const BACK_DOORS: BackDoorDef[] = [
  { id: 'docks', tag: 'Docks', place: 'Docklands (L3)', x: 38.6, z: 25.2 },
  { id: 'glasshouse-shed', tag: 'Glasshouse Shed', place: 'Glasshouse Green (L7)', x: -53.5, z: 31.4 },
  { id: 'market-cellar', tag: 'Market Cellar', place: 'Market Row (L5)', x: 4.1, z: 27.0 },
  { id: 'vault-tunnel', tag: 'Vault Tunnel', place: 'Vault Quarter (L4)', x: -49.5, z: -18.0 },
  { id: 'tower-lift', tag: 'Tower Lift', place: 'Spire Heights (L2)', x: -10.5, z: -22.5 },
  { id: 'harbor-lamp', tag: 'Harbor Lamp Room', place: 'Harbor Light Point (L8)', x: 50.0, z: 30.0 },
  { id: 'undercroft-chapel', tag: 'Undercroft Chapel', place: 'The Undercroft (L6)', x: 2.5, z: -6.5 },
  { id: 'old-bridge-alcove', tag: 'Old Bridge Alcove', place: 'Old Bridge (L1)', x: -2.5, z: 7.5 },
];

export function backDoorById(id: string): BackDoorDef | undefined {
  return BACK_DOORS.find((b) => b.id === id);
}

// The Room Dial Lock: three sockets (one resource each) and three phase keys turned in 30 s real time.
export const LOCK_WINDOW_SECONDS = 30;
export const LOCK_COOLDOWN_MINUTES = 2; // game minutes after a late key
export const LOCK_SOCKETS: Array<{ zone: Zone; item: string; label: string; color: string }> = [
  { zone: 'modern', item: 'copper-wire', label: 'Copper wire socket', color: '#ffb347' },
  { zone: 'scifi', item: 'coolant-cell', label: 'Coolant cell socket', color: '#3fe6ff' },
  { zone: 'fantasy', item: 'mana-dust', label: 'Mana dust socket', color: '#f0c96a' },
];
export const LOCK_PLAQUE = 'No one gets downstairs until all three agree on the same moment.';
