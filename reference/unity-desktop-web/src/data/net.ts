// Modes, the location directory and the network layer values (build order step 5: planning/23-raid-basis.md).
// Engine-free. Shared by the rules in ../game/net and the browser link in ../net/session.

export type GameMode = 'solo' | 'join' | 'pvpve';

export interface ModeDef {
  id: GameMode;
  name: string;
  blurb: string;
  maxHumans: number;
  isPrivate: boolean;
}

export const MODES: ModeDef[] = [
  {
    id: 'solo',
    name: 'Solo',
    blurb: 'You only (your team of 1). Private depot, AI only, no voice.',
    maxHumans: 1,
    isPrivate: true,
  },
  {
    id: 'join',
    name: 'Join a friend',
    blurb: 'You and friends on that friend\'s crawler. Up to 6 humans (owner + 5), two teams of 3.',
    maxHumans: 6,
    isPrivate: true,
  },
  {
    id: 'pvpve',
    name: 'PvPvE',
    blurb: 'Strangers matched into one public depot. Up to 6 humans, two teams of 3, players and AI.',
    maxHumans: 6,
    isPrivate: false,
  },
];

export function modeById(id: GameMode): ModeDef {
  return MODES.find((m) => m.id === id) ?? MODES[0];
}

export const TEAM_SIZE = 3;
export const TEAM_COUNT = 2;
export const MAX_HUMANS = TEAM_SIZE * TEAM_COUNT;

// Friendly fire defaults (decision row 41): off inside a team, on between teams, none in solo.
// The host can turn inside-team friendly fire on for the session.
export const FRIENDLY_FIRE = {
  insideTeam: false,
  betweenTeams: true,
  solo: false,
};

// Each location is its own session on its own server.
export type LocationId = 'crawler' | 'depot' | 'town';

export interface LocationDef {
  id: LocationId;
  name: string;
  server: string; // server name suffix for this location
  scene: string;
  blurb: string;
  modes: GameMode[];
}

export const LOCATIONS: LocationDef[] = [
  {
    id: 'crawler',
    name: 'Crawler camp',
    server: 'crawler',
    scene: 'Camp screen (safe hub)',
    blurb: 'Safe hub: stash, Garage, kit and goal. No guards, no raid clock.',
    modes: ['solo', 'join', 'pvpve'],
  },
  {
    id: 'depot',
    name: 'Depot raid',
    server: 'depot',
    scene: '120 x 120 m depot map',
    blurb: 'Loot, guards, the old mecha and the exits. One shared raid clock.',
    modes: ['solo', 'join', 'pvpve'],
  },
  {
    id: 'town',
    name: 'Grayhaven town',
    server: 'town',
    scene: 'Town zone (Modern layer)',
    blurb: 'The walkable hub town: shops and heat. No raid clock here.',
    modes: ['solo', 'join', 'pvpve'],
  },
];

export function locationById(id: LocationId): LocationDef {
  return LOCATIONS.find((l) => l.id === id) ?? LOCATIONS[0];
}

// Free browser network option: PeerJS with its free public broker (0.peerjs.com, no key).
// One peer id per room code and location: blw-<CODE>-<location>.
export const NET = {
  prefix: 'blw-',
  codeLen: 4,
  codeChars: 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789',
  // Public depots for PvPvE. The first free one hosts, the next guest joins the first taken one.
  publicSlots: ['pvp-1', 'pvp-2', 'pvp-3', 'pvp-4', 'pvp-5', 'pvp-6'],
  syncMs: 100, // guest sends its position this often
  snapshotMs: 150, // host sends the shared state this often
  maxName: 14,
};
