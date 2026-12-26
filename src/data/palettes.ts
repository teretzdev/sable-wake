import type { Zone } from './town';

export interface ZonePalette {
  id: Zone;
  title: string;
  subtitle: string;
  pageBg: string;
  panelBg: string;
  panelBorder: string;
  waterFill: string;
  waterEdge: string;
  waterMark: string;
  waterMarkAlpha: number;
  bayText: string;
  riverText: string;
  districtFills: string[];
  districtStroke: string;
  undercroftStroke: string;
  undercroftText: string;
  roadCasing: string;
  roadFill: string;
  roadGlow: boolean;
  streetText: string;
  labelText: string;
  subText: string;
  landmarkText: string;
  halo: string;
  accent: string;
  accent2: string;
  timedFill: string;
  timedStroke: string;
  gateText: string;
  shopFill: string;
  shopText: string;
  compassFill: string;
  compassStroke: string;
  rain: boolean;
  fixedNight: boolean;
  icons: {
    bridgeFill: string;
    bridgeStroke: string;
    bridgeDash: string;
    vaultFill: string;
    vaultStroke: string;
    towerRing: string;
    towerRingStroke: string;
    towerFill: string;
    towerStroke: string;
    towerWindow: string;
    towerTopFill: string;
    foundryFill: string;
    foundryStroke: string;
    foundryTop: string;
    glassFill: string;
    glassStroke: string;
    glassTree: string;
    glassTrunk: string;
    dockFill: string;
    dockStroke: string;
    harborBeam: string;
    harborTower: string;
    harborStroke: string;
    harborLamp: string;
    market: [string, string, string];
    marketStroke: [string, string, string];
    marketInner: string;
  };
}

export const PALETTES: Record<Zone, ZonePalette> = {
  modern: {
    id: 'modern',
    title: 'GRAYHAVEN',
    subtitle: 'Modern layer · base map',
    pageBg: '#fbf8f1',
    panelBg: '#f1ece2',
    panelBorder: '#d3ccbd',
    waterFill: '#a9d0e2',
    waterEdge: '#7fa9bd',
    waterMark: '#cfe6ef',
    waterMarkAlpha: 1,
    bayText: '#4f7d95',
    riverText: '#3f6e85',
    districtFills: ['#dcd3c3', '#d7dde3', '#dfcdc2', '#cfe2c4', '#e6dcc8', '#f0dfb4', '#d2dde2', '#e2d9c6'],
    districtStroke: '#b3ab9b',
    undercroftStroke: '#6f6a60',
    undercroftText: '#4e4a42',
    roadCasing: '#c8c0b0',
    roadFill: '#fbfaf5',
    roadGlow: false,
    streetText: '#6b6457',
    labelText: '#2b333a',
    subText: '#5c6470',
    landmarkText: '#232a30',
    halo: '#ffffff',
    accent: '#2b4a5c',
    accent2: '#1f6f96',
    timedFill: '#1f6f96',
    timedStroke: '#ffffff',
    gateText: '#ffffff',
    shopFill: '#8a5a2b',
    shopText: '#ffffff',
    compassFill: '#fbf8f1',
    compassStroke: '#6a7f8c',
    rain: false,
    fixedNight: false,
    icons: {
      bridgeFill: '#dccaa8',
      bridgeStroke: '#7c6b52',
      bridgeDash: '#b8a582',
      vaultFill: '#f8f4ea',
      vaultStroke: '#5a5246',
      towerRing: '#ece7db',
      towerRingStroke: '#a39b8a',
      towerFill: '#93a9bb',
      towerStroke: '#3e566b',
      towerWindow: '#dce9f2',
      towerTopFill: '#6f8ea6',
      foundryFill: '#b07a6e',
      foundryStroke: '#6b5049',
      foundryTop: '#8a5d55',
      glassFill: '#c3e4d4',
      glassStroke: '#4f7a63',
      glassTree: '#7fb27a',
      glassTrunk: '#6b533f',
      dockFill: '#c2a07a',
      dockStroke: '#7a6a52',
      harborBeam: '#ffe28a',
      harborTower: '#f6f1e6',
      harborStroke: '#4a463d',
      harborLamp: '#ffd35a',
      market: ['#cf7a55', '#dba64b', '#7fa88a'],
      marketStroke: ['#7a4a36', '#7a5a2a', '#47614f'],
      marketInner: '#f6eedd',
    },
  },
  scifi: {
    id: 'scifi',
    title: 'NEON GRID',
    subtitle: 'Sci-fi layer · neon, rain, dark blue',
    pageBg: '#050a16',
    panelBg: '#0a1528',
    panelBorder: '#1c3558',
    waterFill: '#0b2a47',
    waterEdge: '#1f8fd0',
    waterMark: '#2fd0ff',
    waterMarkAlpha: 0.55,
    bayText: '#4fc3ff',
    riverText: '#5fd0ff',
    districtFills: ['#11213c', '#12283f', '#1a1c3a', '#0c2a2c', '#16203a', '#1c2040', '#0e2740', '#15223c'],
    districtStroke: '#2f5f8f',
    undercroftStroke: '#4b7fae',
    undercroftText: '#86bfe6',
    roadCasing: '#0a2c50',
    roadFill: '#2a9fd4',
    roadGlow: true,
    streetText: '#9fd8f5',
    labelText: '#f2fbff',
    subText: '#6fe0ff',
    landmarkText: '#ffffff',
    halo: '#040e1c',
    accent: '#5fe8ff',
    accent2: '#27b6ff',
    timedFill: '#27b6ff',
    timedStroke: '#eafaff',
    gateText: '#ffffff',
    shopFill: '#a56bff',
    shopText: '#ffffff',
    compassFill: '#060e1c',
    compassStroke: '#3aa7d6',
    rain: true,
    fixedNight: true,
    icons: {
      bridgeFill: '#10263f',
      bridgeStroke: '#4fd8ff',
      bridgeDash: '#2a7fae',
      vaultFill: '#0d2038',
      vaultStroke: '#5fe0ff',
      towerRing: '#0c1b31',
      towerRingStroke: '#2b6d9e',
      towerFill: '#17406a',
      towerStroke: '#6fe6ff',
      towerWindow: '#bff4ff',
      towerTopFill: '#1f5a8a',
      foundryFill: '#2a4f7a',
      foundryStroke: '#79c8ff',
      foundryTop: '#3a6ea3',
      glassFill: '#0f3d44',
      glassStroke: '#37f0c0',
      glassTree: '#1fae86',
      glassTrunk: '#4fbfa0',
      dockFill: '#123252',
      dockStroke: '#4fc8ff',
      harborBeam: '#ffe970',
      harborTower: '#0f223c',
      harborStroke: '#6fdcff',
      harborLamp: '#ffe45e',
      market: ['#ff4f9a', '#ffb347', '#36e6c4'],
      marketStroke: ['#ffb3d1', '#ffe0a3', '#b6fff0'],
      marketInner: '#050c18',
    },
  },
  fantasy: {
    id: 'fantasy',
    title: 'MARROWHOLD',
    subtitle: 'Fantasy layer · green-gold, torches, old stone',
    pageBg: '#0d120c',
    panelBg: '#182015',
    panelBorder: '#33412c',
    waterFill: '#163b3a',
    waterEdge: '#3f7f6a',
    waterMark: '#6fbfa0',
    waterMarkAlpha: 0.6,
    bayText: '#7fd0b0',
    riverText: '#8fd8b8',
    districtFills: ['#2a2f1f', '#243326', '#332a1c', '#263a24', '#2f2a1e', '#37301c', '#1f3229', '#2c3320'],
    districtStroke: '#5a6a44',
    undercroftStroke: '#6b7a4a',
    undercroftText: '#b8c48a',
    roadCasing: '#3a3320',
    roadFill: '#b99b55',
    roadGlow: false,
    streetText: '#d8c48c',
    labelText: '#f7e9b0',
    subText: '#c9d68f',
    landmarkText: '#fff3cf',
    halo: '#0c1109',
    accent: '#f0c96a',
    accent2: '#e0a83a',
    timedFill: '#e0a83a',
    timedStroke: '#fff6da',
    gateText: '#1a160e',
    shopFill: '#9fdf80',
    shopText: '#10200c',
    compassFill: '#10160e',
    compassStroke: '#8a9a55',
    rain: false,
    fixedNight: false,
    icons: {
      bridgeFill: '#5a4a32',
      bridgeStroke: '#d8b56a',
      bridgeDash: '#8a7346',
      vaultFill: '#2c2a1c',
      vaultStroke: '#f0c96a',
      towerRing: '#1c2416',
      towerRingStroke: '#8a9a55',
      towerFill: '#3a3a22',
      towerStroke: '#f0d27a',
      towerWindow: '#fff0b0',
      towerTopFill: '#5a4a2a',
      foundryFill: '#4a3a2a',
      foundryStroke: '#e0a85a',
      foundryTop: '#6a4a2a',
      glassFill: '#213a26',
      glassStroke: '#8fd070',
      glassTree: '#4faa5a',
      glassTrunk: '#8a6a3a',
      dockFill: '#3a3222',
      dockStroke: '#c9a860',
      harborBeam: '#ffe9a0',
      harborTower: '#2a261a',
      harborStroke: '#f0d27a',
      harborLamp: '#ffd35a',
      market: ['#c25a4a', '#d8a04a', '#7fae6a'],
      marketStroke: ['#f0b090', '#f0d090', '#b0e0a0'],
      marketInner: '#1a160e',
    },
  },
};
