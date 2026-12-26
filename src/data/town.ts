export type Zone = 'modern' | 'scifi' | 'fantasy';

export interface Rect {
  x: number;
  y: number;
  w: number;
  h: number;
}

export interface DistrictDef {
  id: string;
  name: string;
  sub: string;
  rect: Rect;
  small?: boolean;
}

// Same shapes and coordinates as raw/output/01-town-map-base.svg (1600 x 1150 map).
export const DISTRICTS: DistrictDef[] = [
  { id: 'vault-quarter', name: 'VAULT QUARTER', sub: 'L4 · The Vault', rect: { x: 100, y: 150, w: 330, h: 372 } },
  { id: 'spire-heights', name: 'SPIRE HEIGHTS', sub: 'L2 · Grand Central Tower', rect: { x: 455, y: 128, w: 380, h: 394 } },
  { id: 'foundry-row', name: 'FOUNDRY ROW', sub: 'no landmark · no gate', rect: { x: 860, y: 150, w: 395, h: 372 } },
  { id: 'glasshouse-green', name: 'GLASSHOUSE GREEN', sub: 'L7 · The Glasshouse', rect: { x: 100, y: 678, w: 330, h: 304 } },
  { id: 'the-rows', name: 'THE ROWS', sub: 'homes · contacts · safehouses', rect: { x: 455, y: 678, w: 212, h: 304 } },
  { id: 'market-row', name: 'MARKET ROW', sub: 'L5 · Market · three breacher shops', rect: { x: 692, y: 678, w: 298, h: 304 } },
  { id: 'docklands', name: 'DOCKLANDS', sub: 'L3 · The Docks', rect: { x: 1015, y: 668, w: 248, h: 314 } },
  { id: 'harbor-light-point', name: 'HARBOR LIGHT POINT', sub: '', rect: { x: 1316, y: 778, w: 230, h: 96 }, small: true },
];

export const MAP_PANEL: Rect & { r: number } = { x: 40, y: 92, w: 1520, h: 943, r: 18 };

export const ROAD_PATHS: string[] = [
  'M 786 200 L 786 522',
  'M 786 660 L 786 884',
  'M 786 520 C 640 512, 486 462, 486 356 C 486 250, 620 196, 760 190 C 900 186, 1010 262, 1010 392 C 1010 470, 900 512, 786 520 Z',
  'M 786 656 C 930 660, 1042 704, 1042 806 C 1042 920, 900 958, 760 962 C 620 966, 486 930, 486 824 C 486 720, 620 664, 786 656 Z',
  'M 112 452 L 462 452',
  'M 1050 158 L 1050 522',
  'M 112 896 L 690 896',
  'M 600 486 L 760 486',
  'M 1018 840 L 1318 848',
  'M 1330 862 L 1540 862',
];

export const BAY_PATH =
  'M 1620 60 L 1420 60 C 1420 170, 1400 220, 1370 280 C 1340 340, 1330 420, 1308 500 C 1300 525, 1296 535, 1296 560 L 1296 620 C 1296 655, 1310 690, 1320 712 C 1330 735, 1310 752, 1290 762 L 1288 776 C 1330 762, 1400 764, 1548 768 L 1548 878 C 1400 882, 1330 886, 1298 902 C 1280 950, 1290 1000, 1280 1060 L 1280 1080 L 1620 1080 Z';

export const BAY_EDGE_PATHS: string[] = [
  'M 1420 60 C 1420 170, 1400 220, 1370 280 C 1340 340, 1330 420, 1308 500 C 1300 525, 1296 535, 1296 560',
  'M 1296 620 C 1296 655, 1310 690, 1320 712 C 1330 735, 1310 752, 1290 762 L 1288 776 C 1330 762, 1400 764, 1548 768 L 1548 878 C 1400 882, 1330 886, 1298 902 C 1280 950, 1290 1000, 1280 1060',
];

export const RIVER_PATH = 'M 40 536 C 320 528, 760 548, 1320 538 L 1320 648 C 760 656, 320 640, 40 648 Z';

export const RIVER_EDGE_PATHS: string[] = [
  'M 40 536 C 320 528, 760 548, 1320 538',
  'M 40 648 C 320 640, 760 656, 1320 648',
];

export const WATER_MARKS: string[] = [
  'M 1470 330 C 1484 322, 1500 338, 1516 330',
  'M 1350 470 C 1362 462, 1378 478, 1394 470',
  'M 1480 620 C 1494 612, 1510 628, 1526 620',
  'M 1420 960 C 1434 952, 1450 968, 1466 960',
  'M 240 580 C 262 572, 290 586, 318 578',
  'M 900 600 C 918 592, 940 606, 960 598',
];

// Used for walk checks. Matches the bay fill shape above.
export const BAY_POLY: Array<[number, number]> = [
  [1620, 60], [1420, 60], [1420, 170], [1400, 220], [1370, 280], [1340, 340], [1330, 420],
  [1308, 500], [1300, 525], [1296, 560], [1296, 620], [1296, 655], [1310, 690], [1320, 712],
  [1330, 735], [1310, 752], [1290, 762], [1288, 776], [1330, 762], [1400, 764], [1548, 768],
  [1548, 878], [1400, 882], [1330, 886], [1298, 902], [1280, 950], [1290, 1000], [1280, 1060],
  [1280, 1080], [1620, 1080],
];

export const BRIDGE = { x: 764, y: 524, w: 44, h: 140 };
export const SHOP_POS = { x: 841, y: 868 };
export const START_POS = { x: 786, y: 462 };

export interface StreetDef {
  text: string;
  x: number;
  y: number;
  align?: 'start' | 'middle' | 'end';
  rotate?: number;
}

export const STREETS: StreetDef[] = [
  { text: 'Bridge Street', x: 798, y: 238 },
  { text: 'Bridge Street', x: 798, y: 754 },
  { text: 'Clockyard', x: 640, y: 479 },
  { text: 'Ledger Lane', x: 120, y: 444 },
  { text: 'Gear Street', x: 1062, y: 232, rotate: 90 },
  { text: 'Hearth Lane', x: 512, y: 889 },
  { text: 'Salt Row', x: 1072, y: 830 },
  { text: 'Beacon Walk', x: 1536, y: 858, align: 'end' },
  { text: 'LANTERN RING', x: 598, y: 203, align: 'middle', rotate: -19 },
  { text: 'LANTERN RING', x: 900, y: 986, align: 'middle' },
];

export type GateKind = 'timed' | 'keyed' | 'unstable' | 'crew';

export interface GateDef {
  id: string;
  name: string;
  place: string;
  link: [Zone, Zone];
  pos: [number, number];
  badge: [number, number];
  kind: GateKind;
  period?: number; // timed only: game minutes
  window?: number; // timed only: game minutes
  first?: number; // timed only: first window, game minutes after start
  keyItem?: string; // keyed only: item id that opens this gate
  ward?: string; // unstable only: item kind that blocks the hazard
  hazard?: string; // unstable only: local hazard name
  hazardZone?: Zone; // unstable only: zone whose local hazard sits at this gate
}

export const GATES: GateDef[] = [
  {
    id: 'B01',
    name: 'Old Bridge',
    place: 'L1 · Old Bridge',
    link: ['modern', 'scifi'],
    pos: [786, 594],
    badge: [836, 560],
    kind: 'timed',
    period: 12,
    window: 1.5, // 90 seconds
    first: 0,
  },
  {
    id: 'B03',
    name: 'The Docks',
    place: 'L3 · The Docks',
    link: ['modern', 'fantasy'],
    pos: [1136, 742],
    badge: [1112, 715],
    kind: 'timed',
    period: 20,
    window: 2, // 2 minutes
    first: 6,
  },
  {
    id: 'B02',
    name: 'The Vault',
    place: 'L4 · The Vault',
    link: ['modern', 'fantasy'],
    pos: [332, 324],
    badge: [332, 324],
    kind: 'keyed',
    keyItem: 'keycard',
  },
  {
    id: 'B05',
    name: 'Undercroft server hall',
    place: 'L6 · The Undercroft',
    link: ['modern', 'scifi'],
    pos: [1140, 996],
    badge: [1140, 996],
    kind: 'keyed',
    keyItem: 'cipher',
  },
  {
    id: 'B06',
    name: 'Docks pier 4',
    place: 'L3 · The Docks',
    link: ['scifi', 'fantasy'],
    pos: [1138, 770],
    badge: [1138, 770],
    kind: 'keyed',
    keyItem: 'rune',
  },
  {
    id: 'B07',
    name: 'Market back alley',
    place: 'L5 · Market Row',
    link: ['modern', 'scifi'],
    pos: [906, 786],
    badge: [906, 786],
    kind: 'unstable',
    ward: 'thermal-coat',
    hazard: 'cold static',
    hazardZone: 'scifi',
  },
  {
    id: 'B08',
    name: 'The Glasshouse',
    place: 'L7 · Glasshouse Green',
    link: ['modern', 'fantasy'],
    pos: [336, 806],
    badge: [336, 806],
    kind: 'unstable',
    ward: 'rune-ward',
    hazard: 'rune heat',
    hazardZone: 'fantasy',
  },
  {
    id: 'B09',
    name: 'Undercroft old line',
    place: 'L6 · The Undercroft',
    link: ['modern', 'fantasy'],
    pos: [1168, 996],
    badge: [1168, 996],
    kind: 'unstable',
    ward: 'filter-mask',
    hazard: 'glass dust',
    hazardZone: 'modern',
  },
  {
    id: 'B10',
    name: 'Harbor Light',
    place: 'L8 · Harbor Light',
    link: ['scifi', 'fantasy'],
    pos: [1322, 858],
    badge: [1334, 844],
    kind: 'timed',
    period: 15,
    window: 0.75, // 45 seconds
    first: 9,
  },
];

export const ZONE_NOTES: Record<Zone, { foundry: string; undercroft: string }> = {
  modern: {
    foundry: 'ironworks · machine shops',
    undercroft: 'L6 THE UNDERCROFT — under every district (subway · sewers · old line)',
  },
  scifi: {
    foundry: 'reactor yards',
    undercroft: 'L6 THE UNDERCROFT — under every district (server tunnels · static conduits · dead stations)',
  },
  fantasy: {
    foundry: 'forge row',
    undercroft: 'L6 THE UNDERCROFT — under every district (catacombs · flood drains · sealed vaultways)',
  },
};
