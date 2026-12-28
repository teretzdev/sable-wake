// Depot raid view for the first raid slice (planning/27-raid-slice-handoff.md).
// Shapes come from ../data/raid; state from ../game/raid. The look is built in code:
// PBR canvas textures, sky dome, lamps, ground markings, puddles, ash dust and storm rain.

import * as THREE from 'three';
import {
  LOOT_META,
  RAID_AI_SPAWNS,
  RAID_COVER,
  RAID_DOORS,
  RAID_EXITS,
  RAID_GATES,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_REACTOR,
  RAID_VENTS,
  RAID_WALLS,
  RAID_ZONES,
  type CoverKind,
} from '../data/raid';
import { heavyExitState, type RaidState } from '../game/raid';
import {
  makeConcreteSet,
  makeCrateSet,
  makeEnvTexture,
  makeGlowTexture,
  makeGrateSet,
  makeHazardTexture,
  makeMetalPanelSet,
  makePuddleMaterial,
  makePuddleTexture,
  makeRaidMarkingsTexture,
  makeSkyDome,
  makeTankSet,
  type PbrSet,
  type PuddleUniforms,
  type SkyLook,
  type SkyUniforms,
} from './textures';

export interface RaidView {
  rs: RaidState;
  x: number;
  z: number;
  facing: number;
  moving: boolean;
  firstPerson: boolean;
}

export interface RaidScene {
  group: THREE.Group;
  envDay: THREE.Texture;
  envStorm: THREE.Texture;
  update(timeSec: number, dt: number, view: RaidView): void;
  setStorm(storm: boolean): void;
}

const COLOURS = {
  ground: '#6a6c70',
  road: '#55595e',
  wall: '#a4a9af',
  depot: '#838a90',
  room: '#9c7c5a',
  gate: '#b6bdc4',
  vent: '#8a6240',
  cratesA: '#c8b18a',
  cratesB: '#a8906a',
  tank: '#a9b6bf',
  pipe: '#9aa4ac',
  tower: '#8b939a',
  catwalk: '#c2c8ce',
  dummy: '#a8adb2',
  oldMecha: '#a59e8e',
  broughtMecha: '#98a6b8',
  avatar: '#3f7fe0',
  foot: '#3f7fe0',
  exitGreen: '#35d07a',
  exitDim: '#9a7b4a',
  exitRed: '#d0452f',
  aiSmall: '#b9533f',
  aiBig: '#7c3230',
  aiChase: '#ff4a2a',
  noiseLow: '#ffe08a',
  noiseLoud: '#ff9a3a',
};

const ZONE_FLOOR_COLOURS: Record<string, string> = {
  yard: '#66686c',
  hangars: '#5c5e63',
  reactor: '#42565e',
  oldbay: '#6d5642',
  rooms: '#70563f',
  vent: '#77604a',
  outer: '#56585c',
};

const SUN_DIR: [number, number, number] = [36, 62, 24];

const SKY_DAY: SkyLook = {
  top: '#3f4b5c',
  horizon: '#cdb592',
  glowColor: '#ffd08a',
  glow: 0.42,
  diskColor: '#ffe6bd',
  diskGlow: 0.65,
  cloudColor: '#ddd2c2',
  cloud: 0.7,
  stars: 0,
};

const SKY_STORM: SkyLook = {
  top: '#160707',
  horizon: '#6b2a1f',
  glowColor: '#ff5a2a',
  glow: 0.55,
  diskColor: '#ff8a5a',
  diskGlow: 0.18,
  cloudColor: '#3d1518',
  cloud: 0.9,
  stars: 0,
};

const PUDDLES: Array<[number, number, number, number]> = [
  [2, -41, 2.6, 1.5],
  [-12, 39, 2.2, 1.3],
  [11, 41, 3.1, 1.6],
  [-44, 16, 2.4, 1.4],
  [44, 35, 2.8, 1.5],
  [-4, 9, 1.8, 1.1],
  [26, 5, 2.2, 1.3],
  [30, 30, 2.0, 1.1],
  [-26, -39, 2.5, 1.4],
];

// Small local RNG so the look is the same on every load.
function raidRng(seed: number): () => number {
  let a = seed >>> 0;
  return () => {
    a = (a * 1664525 + 1013904223) >>> 0;
    return a / 4294967296;
  };
}

function pbrMat(
  set: PbrSet,
  color: string,
  opts: THREE.MeshStandardMaterialParameters = {},
  bumpScale = 0.04,
): THREE.MeshStandardMaterial {
  return new THREE.MeshStandardMaterial({
    color,
    map: set.map,
    bumpMap: set.bump,
    bumpScale,
    roughness: 0.85,
    metalness: 0.05,
    ...opts,
  });
}

function scaleUV(geo: THREE.BufferGeometry, su: number, sv: number): THREE.BufferGeometry {
  const uv = geo.getAttribute('uv') as THREE.BufferAttribute | null;
  if (uv) {
    for (let i = 0; i < uv.count; i++) uv.setXY(i, uv.getX(i) * su, uv.getY(i) * sv);
    uv.needsUpdate = true;
  }
  return geo;
}

// Box faces in order: +x, -x, +y, -y, +z, -z; 4 vertices per face.
function boxUV(geo: THREE.BufferGeometry, w: number, h: number, d: number, tile: number): void {
  const uv = geo.getAttribute('uv') as THREE.BufferAttribute | null;
  if (!uv) return;
  const dims: Array<[number, number]> = [
    [d, h],
    [d, h],
    [w, d],
    [w, d],
    [w, h],
    [w, h],
  ];
  for (let f = 0; f < 6; f++) {
    const [du, dv] = dims[f];
    for (let v = 0; v < 4; v++) {
      const i = f * 4 + v;
      uv.setXY(i, uv.getX(i) * (du / tile), uv.getY(i) * (dv / tile));
    }
  }
  uv.needsUpdate = true;
}

function lightBeam(color: string, x: number, y: number, z: number, radius = 0.26, height = 26): THREE.Mesh {
  const mat = new THREE.MeshBasicMaterial({
    color,
    transparent: true,
    opacity: 0.25,
    depthWrite: false,
    side: THREE.DoubleSide,
  });
  const beam = new THREE.Mesh(new THREE.CylinderGeometry(radius, radius, height, 12, 1, true), mat);
  beam.position.set(x, y, z);
  return beam;
}

// tile = metres covered by one texture square (0 = leave UVs as they are).
function box(
  parent: THREE.Object3D,
  w: number,
  h: number,
  d: number,
  material: THREE.Material,
  x: number,
  y: number,
  z: number,
  rotY = 0,
  tile = 4,
): THREE.Mesh {
  const geo = new THREE.BoxGeometry(w, h, d);
  if (tile > 0) boxUV(geo, w, h, d, tile);
  const mesh = new THREE.Mesh(geo, material);
  mesh.position.set(x, y, z);
  mesh.rotation.y = rotY;
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}

function cyl(
  parent: THREE.Object3D,
  rTop: number,
  rBot: number,
  h: number,
  material: THREE.Material,
  x: number,
  y: number,
  z: number,
  seg = 16,
  tile = 3,
): THREE.Mesh {
  const geo = new THREE.CylinderGeometry(rTop, rBot, h, seg);
  if (tile > 0) scaleUV(geo, (Math.PI * (rTop + rBot)) / tile, h / tile);
  const mesh = new THREE.Mesh(geo, material);
  mesh.position.set(x, y, z);
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}

// Blocky mecha with layered armour: hips, chest, cockpit visor, head crest, backpack,
// pauldrons, arms and feet. Returns leg/arm pivots for the walk swing.
interface MechaRig {
  group: THREE.Group;
  legL: THREE.Group;
  legR: THREE.Group;
  armL: THREE.Group;
  armR: THREE.Group;
}

function buildMecha(bodyMat: THREE.Material, trimMat: THREE.Material, lightMat: THREE.Material): MechaRig {
  const group = new THREE.Group();
  const legL = new THREE.Group();
  const legR = new THREE.Group();
  legL.position.set(-0.66, 1.32, 0);
  legR.position.set(0.66, 1.32, 0);
  for (const leg of [legL, legR]) {
    box(leg, 0.56, 0.72, 0.66, trimMat, 0, -0.34, 0, 0, 1.5);
    box(leg, 0.5, 0.62, 0.58, bodyMat, 0, -0.9, 0.03, 0, 1.5);
    box(leg, 0.62, 0.26, 0.3, trimMat, 0, -0.58, 0.34, 0, 1.5);
    box(leg, 0.78, 0.22, 1.08, trimMat, 0, -1.21, 0.14, 0, 1.5);
    box(leg, 0.84, 0.14, 0.36, bodyMat, 0, -1.25, 0.66, 0, 1.5);
  }
  // Hips and side skirt plates.
  box(group, 2.3, 0.42, 1.5, trimMat, 0, 1.38, 0, 0, 2);
  for (const sx of [-1, 1]) {
    const skirt = box(group, 0.16, 0.58, 1.1, trimMat, sx * 1.18, 1.1, 0, 0, 1.5);
    skirt.rotation.z = sx * 0.16;
  }
  // Torso, upper chest armour and waist ring.
  box(group, 1.9, 1.45, 1.4, bodyMat, 0, 2.12, 0, 0, 2.2);
  box(group, 2.16, 0.52, 1.5, bodyMat, 0, 2.8, 0, 0, 2.2);
  box(group, 1.74, 0.3, 1.56, trimMat, 0, 1.5, 0, 0, 2);
  // Cockpit hatch and visor light.
  box(group, 0.94, 0.58, 0.14, trimMat, 0, 2.22, 0.73, 0, 0.8);
  box(group, 0.62, 0.3, 0.08, lightMat, 0, 2.28, 0.8, 0, 0);
  // Side intakes.
  for (const sx of [-1, 1]) box(group, 0.26, 0.42, 0.1, trimMat, sx * 0.7, 2.15, 0.72, 0, 0.8);
  // Head, crest, visor and antenna.
  box(group, 0.72, 0.52, 0.72, bodyMat, 0, 3.22, 0.05, 0, 1.4);
  box(group, 0.22, 0.2, 0.82, trimMat, 0, 3.54, 0.05, 0, 1);
  box(group, 0.5, 0.14, 0.1, lightMat, 0, 3.22, 0.42, 0, 0);
  const antenna = box(group, 0.06, 0.72, 0.06, trimMat, 0.38, 3.62, -0.1, 0, 0.5);
  antenna.rotation.z = -0.18;
  // Backpack and thrusters.
  box(group, 1.2, 0.9, 0.42, trimMat, 0, 2.45, -0.84, 0, 2);
  for (const sx of [-1, 1]) box(group, 0.24, 0.16, 0.12, lightMat, sx * 0.38, 1.98, -1.05, 0, 0);
  // Pauldrons stay on the torso so they do not swing with the arms.
  for (const sx of [-1, 1]) box(group, 0.74, 0.46, 1.02, bodyMat, sx * 1.38, 2.9, 0, 0, 2);
  // Arms.
  const armL = new THREE.Group();
  const armR = new THREE.Group();
  armL.position.set(-1.38, 2.72, 0);
  armR.position.set(1.38, 2.72, 0);
  for (const arm of [armL, armR]) {
    box(arm, 0.44, 0.78, 0.52, trimMat, 0, -0.32, 0, 0, 1.5);
    box(arm, 0.5, 0.72, 0.56, bodyMat, 0, -1.0, 0.02, 0, 1.5);
    box(arm, 0.56, 0.2, 0.62, trimMat, 0, -1.32, 0.02, 0, 1.2);
    box(arm, 0.42, 0.28, 0.46, trimMat, 0, -1.5, 0.04, 0, 1.2);
  }
  group.add(legL, legR, armL, armR);
  return { group, legL, legR, armL, armR };
}

// Enemy agent: small light scout or bulky depot guard.
function buildAiRig(
  size: 'small' | 'big',
  metal: PbrSet,
): {
  group: THREE.Group;
  bodyMat: THREE.MeshStandardMaterial;
  trimMat: THREE.MeshStandardMaterial;
  eyeMat: THREE.MeshStandardMaterial;
} {
  const group = new THREE.Group();
  const bodyMat = pbrMat(
    metal,
    COLOURS.aiSmall,
    { roughness: 0.62, metalness: 0.25, emissive: '#3a120a', emissiveIntensity: 0.25 },
    0.03,
  );
  const trimMat = pbrMat(metal, '#6a3029', { roughness: 0.72, metalness: 0.3 }, 0.03);
  const eyeMat = new THREE.MeshStandardMaterial({ color: '#ffd58a', emissive: '#ffb040', emissiveIntensity: 1.4, roughness: 0.3 });
  if (size === 'big') {
    bodyMat.color.set(COLOURS.aiBig);
    trimMat.color.set('#542522');
    eyeMat.emissive.set('#ff6a35');
  }
  const s = size === 'big' ? 1.0 : 0.58;
  const t = 1.4;
  box(group, 1.3 * s, 1.6 * s, 1.0 * s, bodyMat, 0, 1.55 * s, 0, 0, t);
  box(group, 0.95 * s, 0.75 * s, 0.75 * s, trimMat, 0, 2.75 * s, 0.05, 0, t);
  box(group, 0.55 * s, 0.28 * s, 0.16 * s, eyeMat, 0, 2.85 * s, 0.45 * s, 0, 0);
  box(group, 0.2 * s, 0.7 * s, 0.2 * s, trimMat, 0.55 * s, 3.2 * s, 0.05, 0, t);
  for (const sx of [-1, 1]) {
    box(group, 0.35 * s, 1.4 * s, 0.4 * s, trimMat, sx * 0.42 * s, 0.7 * s, 0, 0, t);
    box(group, 0.3 * s, 1.15 * s, 0.32 * s, trimMat, sx * 0.83 * s, 1.55 * s, 0, 0, t);
    box(group, 0.5 * s, 0.26 * s, 0.62 * s, bodyMat, sx * 0.83 * s, 2.18 * s, 0, 0, t);
  }
  return { group, bodyMat, trimMat, eyeMat };
}

// Small on-foot raider: padded suit, backpack, shoulder pads and a glowing visor.
function buildFootAvatar(metal: PbrSet): THREE.Group {
  const group = new THREE.Group();
  const body = pbrMat(metal, COLOURS.foot, { roughness: 0.46, metalness: 0.4, emissive: '#1b4f9e', emissiveIntensity: 0.5 }, 0.03);
  const pad = pbrMat(metal, '#4a8fe8', { roughness: 0.46, metalness: 0.4 }, 0.03);
  const dark = pbrMat(metal, '#2c3d55', { roughness: 0.66, metalness: 0.3 }, 0.03);
  const visor = new THREE.MeshStandardMaterial({ color: '#bfe4ff', emissive: '#4fa8ff', emissiveIntensity: 0.8, roughness: 0.25 });
  const t = 1;
  const torso = new THREE.Mesh(new THREE.CapsuleGeometry(0.31, 0.6, 6, 12), body);
  torso.position.y = 1.05;
  torso.castShadow = true;
  torso.receiveShadow = true;
  group.add(torso);
  box(group, 0.46, 0.34, 0.16, pad, 0, 1.22, 0.25, 0, t);
  box(group, 0.42, 0.52, 0.24, dark, 0, 1.14, -0.32, 0, t);
  box(group, 0.2, 0.16, 0.14, pad, 0.16, 1.5, -0.41, 0, 0);
  const head = new THREE.Mesh(new THREE.SphereGeometry(0.24, 14, 10), dark);
  head.position.y = 1.66;
  head.castShadow = true;
  group.add(head);
  box(group, 0.3, 0.09, 0.1, visor, 0, 1.68, 0.2, 0, 0);
  box(group, 0.36, 0.14, 0.38, pad, 0, 1.88, 0, 0, t);
  for (const sx of [-1, 1]) {
    box(group, 0.22, 0.16, 0.32, pad, sx * 0.43, 1.36, 0, 0, t);
    box(group, 0.16, 0.55, 0.2, body, sx * 0.45, 1.02, 0, 0, t);
    box(group, 0.15, 0.3, 0.18, dark, sx * 0.45, 0.62, 0.02, 0, t);
    box(group, 0.19, 0.52, 0.23, dark, sx * 0.16, 0.46, 0, 0, t);
    box(group, 0.21, 0.15, 0.35, pad, sx * 0.16, 0.1, 0.06, 0, t);
  }
  return group;
}

function buildCover(
  kind: CoverKind,
  material: Record<string, THREE.Material>,
  dummyMecha: () => MechaRig,
): THREE.Group {
  const g = new THREE.Group();
  switch (kind) {
    case 'crates': {
      const mats = [material.cratesA, material.cratesB];
      const spots: Array<[number, number, number, number, number, number]> = [
        [-0.6, 0.7, -0.5, 1.4, 1.4, 1.4],
        [0.65, 0.6, -0.45, 1.25, 1.2, 1.3],
        [-0.5, 0.55, 0.65, 1.3, 1.1, 1.2],
        [0.55, 0.95, 0.5, 1.2, 1.9, 1.15],
        [-0.1, 1.75, -0.1, 1.1, 1.2, 1.1],
      ];
      spots.forEach((s, i) => {
        box(g, s[3], s[4], s[5], mats[i % 2], s[0], s[1], s[2], (i * 0.37) % 0.6 - 0.3, 1.7);
      });
      break;
    }
    case 'tank': {
      const barrel = cyl(g, 0.95, 0.95, 4.6, material.tank, 0, 1.2, 0, 18, 2.6);
      barrel.rotation.z = Math.PI / 2;
      for (const ox of [-1.5, 1.5]) {
        const ring = new THREE.Mesh(new THREE.TorusGeometry(0.98, 0.07, 8, 22), material.tower);
        ring.position.set(ox, 1.2, 0);
        ring.rotation.y = Math.PI / 2;
        ring.castShadow = true;
        g.add(ring);
      }
      box(g, 0.4, 0.75, 1.9, material.tower, -1.4, 0.37, 0, 0, 2);
      box(g, 0.4, 0.75, 1.9, material.tower, 1.4, 0.37, 0, 0, 2);
      break;
    }
    case 'pipe': {
      const pipe = cyl(g, 0.48, 0.48, 6.8, material.pipe, 0, 0.75, 0, 14, 2.2);
      pipe.rotation.z = Math.PI / 2;
      for (const ox of [-2.5, -0.85, 0.85, 2.5]) {
        const flange = new THREE.Mesh(new THREE.TorusGeometry(0.55, 0.07, 8, 18), material.tower);
        flange.position.set(ox, 0.75, 0);
        flange.rotation.y = Math.PI / 2;
        flange.castShadow = true;
        g.add(flange);
      }
      box(g, 0.35, 0.5, 1.1, material.tower, -2.2, 0.25, 0, 0, 2);
      box(g, 0.35, 0.5, 1.1, material.tower, 2.2, 0.25, 0, 0, 2);
      break;
    }
    case 'brokenwall': {
      const chunks: Array<[number, number, number, number, number, number, number, number, number]> = [
        [-1.5, 0.85, 0, 1.1, 1.7, 0.7, 0.08, 0, 0.1],
        [-0.45, 0.7, 0.05, 1.0, 1.4, 0.75, -0.06, 0.25, -0.08],
        [0.55, 0.95, -0.05, 1.05, 1.9, 0.7, 0.1, -0.15, 0.12],
        [1.5, 0.55, 0.1, 0.95, 1.1, 0.7, -0.12, 0.4, -0.18],
      ];
      for (const c of chunks) {
        const m = box(g, c[3], c[4], c[5], material.depot, c[0], c[1], c[2], 0, 1.8);
        m.rotation.set(c[6], c[7], c[8]);
      }
      // Bent rebar sticking out of the rubble.
      for (const [rx, rz, tilt] of [
        [-0.5, 0.1, 0.25],
        [0.6, -0.12, -0.3],
      ] as Array<[number, number, number]>) {
        const rod = cyl(g, 0.03, 0.03, 1.2, material.tower, rx, 1.5, rz, 6, 0.6);
        rod.rotation.z = tilt;
        rod.rotation.x = 0.15;
      }
      break;
    }
    case 'dummy': {
      const rig = dummyMecha();
      rig.group.rotation.y = 0;
      g.add(rig.group);
      break;
    }
    case 'tower': {
      cyl(g, 2.1, 2.4, 7.4, material.tower, 0, 3.7, 0, 18, 4);
      box(g, 2.6, 1.4, 2.6, material.depot, 0, 7.6, 0, 0, 3);
      box(g, 3.0, 0.3, 3.0, material.tower, 0, 6.9, 0, 0, 3);
      const beaconMat = new THREE.MeshStandardMaterial({ color: '#ff9a7a', emissive: '#ff3a1a', emissiveIntensity: 2.2, roughness: 0.4 });
      const beacon = new THREE.Mesh(new THREE.SphereGeometry(0.24, 12, 10), beaconMat);
      beacon.position.y = 8.5;
      g.add(beacon);
      break;
    }
    case 'catwalk': {
      box(g, 7, 0.25, 2.2, material.catwalk, 0, 3, 0, 0, 1.4);
      for (const lx of [-3.25, -1.1, 1.1, 3.25]) {
        for (const lz of [-0.95, 0.95]) box(g, 0.22, 3, 0.22, material.tower, lx, 1.5, lz, 0, 1.4);
      }
      for (const lz of [-1.05, 1.05]) {
        box(g, 7, 0.12, 0.12, material.catwalk, 0, 3.95, lz, 0, 1.4);
        for (const lx of [-3.3, -1.1, 1.1, 3.3]) box(g, 0.1, 0.85, 0.1, material.catwalk, lx, 3.55, lz, 0, 1.4);
      }
      // Lit strip under the deck edge.
      box(g, 6.4, 0.06, 0.08, material.chestLight, 0, 2.84, 1.14, 0, 0);
      break;
    }
    case 'ramp': {
      const ramp = box(g, 3.5, 0.18, 2.2, material.catwalk, 0, 0.75, 0, 0, 1.4);
      ramp.rotation.z = Math.atan2(1.5, 3.5);
      break;
    }
  }
  return g;
}

export function buildRaid(): RaidScene {
  const group = new THREE.Group();

  // Procedural PBR sheets shared by the materials.
  const concrete = makeConcreteSet(101);
  const metal = makeMetalPanelSet(202, 4);
  const wood = makeCrateSet(303);
  const tankSet = makeTankSet(404);
  const grate = makeGrateSet(505);
  const hazardTex = makeHazardTexture();
  hazardTex.repeat.set(5, 1);

  const mat = {
    ground: pbrMat(concrete, COLOURS.ground, { roughness: 0.93, metalness: 0.02 }, 0.05),
    road: pbrMat(concrete, COLOURS.road, { roughness: 0.9, metalness: 0.03 }, 0.05),
    wall: pbrMat(metal, COLOURS.wall, { roughness: 0.66, metalness: 0.34 }, 0.05),
    depot: pbrMat(metal, COLOURS.depot, { roughness: 0.7, metalness: 0.3 }, 0.05),
    room: pbrMat(metal, COLOURS.room, { roughness: 0.82, metalness: 0.14 }, 0.05),
    gate: pbrMat(metal, COLOURS.gate, { roughness: 0.4, metalness: 0.7 }, 0.04),
    hazard: new THREE.MeshStandardMaterial({ map: hazardTex, color: '#ffffff', roughness: 0.55, metalness: 0.3 }),
    vent: pbrMat(metal, COLOURS.vent, { roughness: 0.8, metalness: 0.2 }, 0.04),
    cratesA: pbrMat(wood, COLOURS.cratesA, { roughness: 0.86, metalness: 0.02 }, 0.06),
    cratesB: pbrMat(wood, COLOURS.cratesB, { roughness: 0.86, metalness: 0.02 }, 0.06),
    tank: pbrMat(tankSet, COLOURS.tank, { roughness: 0.46, metalness: 0.56 }, 0.045),
    pipe: pbrMat(metal, COLOURS.pipe, { roughness: 0.4, metalness: 0.66 }, 0.04),
    tower: pbrMat(metal, COLOURS.tower, { roughness: 0.72, metalness: 0.28 }, 0.04),
    catwalk: pbrMat(grate, COLOURS.catwalk, { roughness: 0.5, metalness: 0.55 }, 0.06),
    dummy: pbrMat(metal, COLOURS.dummy, { roughness: 0.62, metalness: 0.34 }, 0.03),
    dummyTrim: pbrMat(metal, '#868d93', { roughness: 0.62, metalness: 0.34 }, 0.03),
    oldMecha: pbrMat(metal, COLOURS.oldMecha, { roughness: 0.68, metalness: 0.3 }, 0.03),
    oldTrim: pbrMat(metal, '#807a6c', { roughness: 0.68, metalness: 0.3 }, 0.03),
    brought: pbrMat(metal, COLOURS.broughtMecha, { roughness: 0.58, metalness: 0.36 }, 0.03),
    broughtTrim: pbrMat(metal, '#77828f', { roughness: 0.6, metalness: 0.36 }, 0.03),
    avatar: pbrMat(metal, COLOURS.avatar, { roughness: 0.42, metalness: 0.42, emissive: '#16356b', emissiveIntensity: 0.4 }, 0.03),
    avatarTrim: pbrMat(metal, '#2a5aa8', { roughness: 0.46, metalness: 0.42 }, 0.03),
    chestLight: new THREE.MeshStandardMaterial({ color: '#bfe4ff', emissive: '#4fa8ff', emissiveIntensity: 0.62, roughness: 0.25 }),
    warmLight: new THREE.MeshStandardMaterial({ color: '#ffe0a8', emissive: '#ff9a3a', emissiveIntensity: 0.8, roughness: 0.3 }),
    amberLamp: new THREE.MeshStandardMaterial({ color: '#ffd2a0', emissive: '#ff9b3a', emissiveIntensity: 1.0, roughness: 0.4 }),
    steel: pbrMat(metal, '#666d74', { roughness: 0.55, metalness: 0.6 }, 0.03),
  };

  // Glow sprites and shared glow textures.
  const glowWarm = makeGlowTexture('rgba(255,238,196,1)', 'rgba(255,176,86,0.35)');
  const glowCool = makeGlowTexture('rgba(190,240,255,1)', 'rgba(80,190,235,0.3)');
  function addGlow(x: number, y: number, z: number, size: number, map: THREE.Texture, color = '#ffffff', opacity = 0.7): THREE.Sprite {
    const material = new THREE.SpriteMaterial({
      map,
      color,
      transparent: true,
      opacity,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
    });
    const sprite = new THREE.Sprite(material);
    sprite.position.set(x, y, z);
    sprite.scale.setScalar(size);
    group.add(sprite);
    return sprite;
  }
  const lamps: Array<{ light: THREE.PointLight; base: number }> = [];
  function addPointLamp(x: number, y: number, z: number, color: number, intensity: number, distance: number): THREE.PointLight {
    const light = new THREE.PointLight(color, intensity, distance, 1.8);
    light.position.set(x, y, z);
    group.add(light);
    lamps.push({ light, base: intensity });
    return light;
  }

  // Sky dome: ash haze on a low sun by day, a red-brown storm wall at storm time.
  const skyDome = makeSkyDome(SKY_DAY.top, SKY_DAY.horizon, SUN_DIR);
  const skyU = (skyDome.material as THREE.ShaderMaterial).uniforms as unknown as SkyUniforms;
  const applySkyLook = (look: SkyLook): void => {
    skyU.uTop.value.set(look.top);
    skyU.uHorizon.value.set(look.horizon);
    skyU.uGlowColor.value.set(look.glowColor);
    skyU.uGlow.value = look.glow;
    skyU.uDiskColor.value.set(look.diskColor);
    skyU.uDiskGlow.value = look.diskGlow;
    skyU.uCloudColor.value.set(look.cloudColor);
    skyU.uCloud.value = look.cloud;
    skyU.uStars.value = look.stars;
  };
  applySkyLook(SKY_DAY);
  group.add(skyDome);

  // Reflection maps for metals and puddles.
  const envDay = makeEnvTexture(SKY_DAY, SUN_DIR, '#3a3531');
  const envStorm = makeEnvTexture(SKY_STORM, SUN_DIR, '#1d0d0b');

  // Lights: warm grey ash look, low sun with shadows, hemisphere fill.
  const hemi = new THREE.HemisphereLight(0xfff0dd, 0x4a453e, 2.0);
  group.add(hemi);
  const sun = new THREE.DirectionalLight(0xffe0b0, 3.4);
  sun.position.set(SUN_DIR[0], SUN_DIR[1], SUN_DIR[2]);
  sun.castShadow = true;
  sun.shadow.mapSize.set(2048, 2048);
  sun.shadow.camera.left = -85;
  sun.shadow.camera.right = 85;
  sun.shadow.camera.top = 85;
  sun.shadow.camera.bottom = -85;
  sun.shadow.camera.near = 1;
  sun.shadow.camera.far = 200;
  sun.shadow.bias = -0.0005;
  sun.shadow.normalBias = 0.03;
  group.add(sun);
  sun.target.position.set(0, 0, 0);
  group.add(sun.target);

  let stormNow = false;

  // Storm look: drop the fill and sun and shift to red so the dark red fog reads clearly.
  function setStorm(storm: boolean): void {
    stormNow = storm;
    hemi.intensity = storm ? 1.1 : 2.0;
    hemi.color.setHex(storm ? 0xffb89e : 0xfff0dd);
    sun.intensity = storm ? 1.5 : 3.4;
    sun.color.setHex(storm ? 0xff9b73 : 0xffe0b0);
    applySkyLook(storm ? SKY_STORM : SKY_DAY);
    for (const lamp of lamps) lamp.light.intensity = lamp.base * (storm ? 1.3 : 1);
    rain.visible = storm;
  }

  // Ground and ring road.
  const groundGeo = new THREE.PlaneGeometry(120, 120);
  scaleUV(groundGeo, 120 / 5, 120 / 5);
  const ground = new THREE.Mesh(groundGeo, mat.ground);
  ground.rotation.x = -Math.PI / 2;
  ground.receiveShadow = true;
  group.add(ground);
  const roadGeo = new THREE.RingGeometry(44, 48, 64);
  scaleUV(roadGeo, 96 / 5, 96 / 5);
  const road = new THREE.Mesh(roadGeo, mat.road);
  road.rotation.x = -Math.PI / 2;
  road.position.y = 0.03;
  road.receiveShadow = true;
  group.add(road);

  // Coloured floor patches per zone (nested zones draw on top of the outer yard).
  const zoneFloorOrder = ['outer', 'yard', 'hangars', 'rooms', 'reactor', 'oldbay', 'vent'];
  zoneFloorOrder.forEach((id, layer) => {
    const zone = RAID_ZONES.find((z) => z.id === id);
    if (!zone) return;
    const floorMat = pbrMat(concrete, ZONE_FLOOR_COLOURS[id] ?? COLOURS.ground, { roughness: 0.94, metalness: 0.02 }, 0.045);
    for (const r of zone.rects) {
      const w = Math.abs(r.x2 - r.x1);
      const d = Math.abs(r.z2 - r.z1);
      const geo = new THREE.PlaneGeometry(w, d);
      scaleUV(geo, w / 5, d / 5);
      const patch = new THREE.Mesh(geo, floorMat);
      patch.rotation.x = -Math.PI / 2;
      patch.position.set((r.x1 + r.x2) / 2, 0.02 + layer * 0.0006, (r.z1 + r.z2) / 2);
      patch.receiveShadow = true;
      group.add(patch);
    }
  });

  // Painted markings: lane lines, stencil labels, gate hazard bands, reactor ring, exit chevrons.
  const markingsTex = makeRaidMarkingsTexture();
  const decalGeo = new THREE.PlaneGeometry(120, 120);
  decalGeo.rotateX(-Math.PI / 2);
  const decals = new THREE.Mesh(
    decalGeo,
    new THREE.MeshStandardMaterial({
      map: markingsTex,
      transparent: true,
      roughness: 0.9,
      metalness: 0,
      depthWrite: false,
      polygonOffset: true,
      polygonOffsetFactor: -1,
      polygonOffsetUnits: -1,
    }),
  );
  decals.position.y = 0.045;
  decals.renderOrder = 2;
  group.add(decals);

  // Wet puddles that mirror the sky look and the work-light heads.
  const puddleTint = '#2a3b42';
  const puddleMat = makePuddleMaterial(makePuddleTexture(733), puddleTint);
  const puddleU = puddleMat.uniforms as PuddleUniforms;
  puddleU.uLampColor.value.set('#ffcf9a');
  const puddleBase = new THREE.Color(puddleTint);
  const puddleGeo = new THREE.CircleGeometry(1, 22);
  puddleGeo.rotateX(-Math.PI / 2);
  for (const [px, pz, rx, rz] of PUDDLES) {
    const puddle = new THREE.Mesh(puddleGeo, puddleMat);
    puddle.position.set(px, 0.058, pz);
    puddle.scale.set(rx, 1, rz);
    puddle.renderOrder = 3;
    group.add(puddle);
  }

  // Walls: textured panels with a dark plinth and a light coping on top.
  for (const w of RAID_WALLS) {
    const m = w.tone === 'room' ? mat.room : mat.wall;
    const t = w.tone === 'room' ? 0.4 : 0.8;
    const tile = w.tone === 'room' ? 3 : 4.5;
    if (w.z1 === w.z2) {
      const len = Math.abs(w.x2 - w.x1);
      const cx = (w.x1 + w.x2) / 2;
      box(group, len, w.h, t, m, cx, w.h / 2, w.z1, 0, tile);
      box(group, len + 0.06, 0.22, t + 0.18, mat.depot, cx, w.h + 0.06, w.z1, 0, tile);
      box(group, len + 0.04, 0.45, t + 0.14, mat.depot, cx, 0.225, w.z1, 0, tile);
    } else {
      const len = Math.abs(w.z2 - w.z1);
      const cz = (w.z1 + w.z2) / 2;
      box(group, t, w.h, len, m, w.x1, w.h / 2, cz, 0, tile);
      box(group, t + 0.18, 0.22, len + 0.06, mat.depot, w.x1, w.h + 0.06, cz, 0, tile);
      box(group, t + 0.14, 0.45, len + 0.04, mat.depot, w.x1, 0.225, cz, 0, tile);
    }
  }

  // Wide gates: 2 pillars + hazard top bar with warning lamps.
  for (const g of RAID_GATES) {
    const half = g.width / 2 + 0.4;
    if (g.along === 'x') {
      box(group, 0.8, 5, 1.2, mat.gate, g.x - half, 2.5, g.z, 0, 2.4);
      box(group, 0.8, 5, 1.2, mat.gate, g.x + half, 2.5, g.z, 0, 2.4);
      box(group, g.width + 1.6, 0.5, 1.0, mat.gate, g.x, 4.75, g.z, 0, 2.4);
      box(group, g.width + 1.6, 0.16, 1.06, mat.hazard, g.x, 4.44, g.z, 0, 0);
      for (const sx of [-1, 1]) {
        const lamp = new THREE.Mesh(new THREE.SphereGeometry(0.13, 10, 8), mat.amberLamp);
        lamp.position.set(g.x + sx * (half - 0.1), 5.12, g.z);
        group.add(lamp);
      }
    } else {
      box(group, 1.2, 5, 0.8, mat.gate, g.x, 2.5, g.z - half, 0, 2.4);
      box(group, 1.2, 5, 0.8, mat.gate, g.x, 2.5, g.z + half, 0, 2.4);
      box(group, 1.0, 0.5, g.width + 1.6, mat.gate, g.x, 4.75, g.z, 0, 2.4);
      box(group, 1.06, 0.16, g.width + 1.6, mat.hazard, g.x, 4.44, g.z, 0, 0);
      for (const sz of [-1, 1]) {
        const lamp = new THREE.Mesh(new THREE.SphereGeometry(0.13, 10, 8), mat.amberLamp);
        lamp.position.set(g.x, 5.12, g.z + sz * (half - 0.1));
        group.add(lamp);
      }
    }
  }

  // Small doors (foot only): brown frame over the gap, posts at the edges.
  for (const d of RAID_DOORS) {
    if (d.along === 'z') {
      box(group, 0.5, 0.9, d.width, mat.room, d.x, 2.75, d.z, 0, 2);
      box(group, 0.24, 2.3, 0.2, mat.room, d.x, 1.15, d.z - d.width / 2 - 0.1, 0, 2);
      box(group, 0.24, 2.3, 0.2, mat.room, d.x, 1.15, d.z + d.width / 2 + 0.1, 0, 2);
    } else {
      box(group, d.width, 0.9, 0.5, mat.room, d.x, 2.75, d.z, 0, 2);
      box(group, 0.2, 2.3, 0.24, mat.room, d.x - d.width / 2 - 0.1, 1.15, d.z, 0, 2);
      box(group, 0.2, 2.3, 0.24, mat.room, d.x + d.width / 2 + 0.1, 1.15, d.z, 0, 2);
    }
  }

  // Vents: two side cubes + top cube.
  for (const v of RAID_VENTS) {
    const len = v.z2 - v.z1;
    const zc = (v.z1 + v.z2) / 2;
    box(group, 0.3, 2.2, len, mat.vent, v.x - 1.05, 1.1, zc, 0, 2.5);
    box(group, 0.3, 2.2, len, mat.vent, v.x + 1.05, 1.1, zc, 0, 2.5);
    box(group, 2.4, 0.3, len, mat.vent, v.x, 2.35, zc, 0, 2.5);
  }

  // Reactor core: banded base, glowing core with coil rings, fins and a cold glow.
  const reactor = new THREE.Group();
  reactor.position.set(RAID_REACTOR.x, 0, RAID_REACTOR.z);
  cyl(reactor, 2.2, 2.5, 0.3, mat.depot, 0, 0.15, 0, 24, 3);
  cyl(reactor, 1.75, 1.95, 0.4, mat.gate, 0, 0.5, 0, 24, 3);
  const coreMat = pbrMat(metal, '#6aa4bc', { emissive: '#3fa8d8', emissiveIntensity: 0.55, roughness: 0.3, metalness: 0.35 }, 0.03);
  cyl(reactor, 1.0, 1.15, 3.0, coreMat, 0, 2.2, 0, 24, 2.5);
  const cap = new THREE.Mesh(new THREE.SphereGeometry(1.0, 20, 12), coreMat);
  cap.position.y = 3.7;
  cap.castShadow = true;
  reactor.add(cap);
  for (const ry of [1.1, 2.2, 3.3]) {
    const ring = new THREE.Mesh(new THREE.TorusGeometry(1.24, 0.09, 8, 28), mat.gate);
    ring.position.y = ry;
    ring.rotation.x = Math.PI / 2;
    ring.castShadow = true;
    ring.receiveShadow = true;
    reactor.add(ring);
  }
  for (let i = 0; i < 4; i++) {
    const a = (i / 4) * Math.PI * 2 + 0.4;
    const fin = box(reactor, 0.24, 3.1, 0.55, mat.depot, Math.cos(a) * 1.62, 2.1, Math.sin(a) * 1.62, -a, 2);
    fin.rotation.y = -a;
  }
  group.add(reactor);
  const reactorGlowMat = addGlow(RAID_REACTOR.x, 3.4, RAID_REACTOR.z, 7, glowCool, '#7fd8ff', 0.34).material as THREE.SpriteMaterial;
  const reactorLight = addPointLamp(RAID_REACTOR.x, 2.8, RAID_REACTOR.z, 0x5fd0ff, 48, 22);

  // Cover and props.
  const dummyMecha = (): MechaRig => buildMecha(mat.dummy, mat.dummyTrim, mat.warmLight);
  for (const c of RAID_COVER) {
    const g = buildCover(c.kind, mat, dummyMecha);
    g.position.set(c.x, 0, c.z);
    g.rotation.y = c.rot;
    group.add(g);
  }

  // Work-light poles and wall fixtures.
  function addPoleLamp(x: number, z: number, yaw: number, withLight: boolean): void {
    const g = new THREE.Group();
    g.position.set(x, 0, z);
    g.rotation.y = yaw;
    box(g, 0.36, 0.5, 0.36, mat.steel, 0, 0.25, 0, 0, 1.5);
    cyl(g, 0.09, 0.13, 6.4, mat.steel, 0, 3.2, 0, 10, 1.5);
    box(g, 0.16, 0.16, 1.5, mat.steel, 0, 6.36, 0.6, 0, 1.5);
    box(g, 0.5, 0.14, 0.8, mat.amberLamp, 0, 6.26, 1.2, 0, 0);
    box(g, 0.42, 0.1, 0.62, mat.amberLamp, 0, 6.17, 1.2, 0, 0);
    group.add(g);
    const ax = x + Math.sin(yaw) * 1.2;
    const az = z + Math.cos(yaw) * 1.2;
    addGlow(ax, 6.0, az, 4.2, glowWarm, '#ffd9a0', 0.68);
    if (withLight) addPointLamp(ax, 5.9, az, 0xffb066, 95, 32);
  }
  addPoleLamp(-15.2, -13.5, Math.PI / 2, true);
  addPoleLamp(14.8, -28, -Math.PI / 2, true);
  addPoleLamp(-15, 28, Math.PI / 2, true);
  addPoleLamp(15, 6, -Math.PI / 2, true);
  // Unlit wall strip lights in the hangar bays.
  for (const z of [-26, -6, 14]) {
    box(group, 0.14, 0.32, 3.2, mat.amberLamp, -37.5, 4.4, z, 0, 0);
    addGlow(-37.1, 4.4, z, 3.4, glowWarm, '#ffd2a0', 0.5);
  }
  // Small room fixtures and the old bay flood light.
  for (const [lx, lz] of [
    [-32.5, 27.5],
    [-22.5, 28.5],
  ] as Array<[number, number]>) {
    box(group, 0.7, 0.12, 0.7, mat.amberLamp, lx, 2.95, lz, 0, 0);
    addGlow(lx, 2.8, lz, 2.4, glowWarm, '#ffd2a0', 0.5);
  }
  box(group, 0.22, 0.5, 1.6, mat.amberLamp, 18.5, 4.4, -22, 0, 0);
  addGlow(19.0, 4.3, -22, 4.6, glowWarm, '#ffd2a0', 0.6);
  addPointLamp(20.5, 4.2, -22, 0xffb570, 75, 26);

  // Old mecha service pad with corner lamps.
  box(group, 5.6, 0.08, 5.6, mat.road, RAID_OLD_MECHA.x, 0.04, RAID_OLD_MECHA.z, 0, 3);
  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      box(group, 0.3, 0.4, 0.3, mat.amberLamp, RAID_OLD_MECHA.x + sx * 2.55, 0.3, RAID_OLD_MECHA.z + sz * 2.55, 0, 0);
    }
  }

  // Exits: pad + frame (small) or crane (heavy); colours follow the exit state in update.
  interface ExitVisual {
    id: string;
    kind: 'small' | 'heavy';
    frameMat: THREE.MeshStandardMaterial;
    beam: THREE.Mesh;
    beamMat: THREE.MeshBasicMaterial;
    glowMat: THREE.SpriteMaterial;
  }
  const exits: ExitVisual[] = [];
  for (const e of RAID_EXITS) {
    const eg = new THREE.Group();
    eg.position.set(e.x, 0, e.z);
    const frameMat = pbrMat(metal, COLOURS.exitDim, { emissive: COLOURS.exitDim, emissiveIntensity: 0.25, roughness: 0.5, metalness: 0.3 }, 0.03);
    if (e.kind === 'small') {
      box(eg, 3.4, 0.25, 3.4, mat.road, 0, 0.12, 0, 0, 3);
      box(eg, 0.35, 3.2, 0.35, frameMat, -1.3, 1.6, 0, 0, 2);
      box(eg, 0.35, 3.2, 0.35, frameMat, 1.3, 1.6, 0, 0, 2);
      box(eg, 3.0, 0.35, 0.35, frameMat, 0, 3.3, 0, 0, 2);
    } else {
      box(eg, 9, 0.3, 6, mat.road, 0, 0.15, 0, 0, 3);
      box(eg, 0.7, 8, 0.7, mat.gate, -3.6, 4, 0, 0, 3);
      box(eg, 0.7, 8, 0.7, mat.gate, 3.6, 4, 0, 0, 3);
      box(eg, 8.2, 0.6, 0.7, mat.gate, 0, 8.2, 0, 0, 3);
      box(eg, 8.2, 0.16, 0.76, mat.hazard, 0, 7.86, 0, 0, 0);
      box(eg, 0.5, 2.0, 0.5, frameMat, 0, 6.8, 0, 0, 2);
    }
    const beamMat = new THREE.MeshBasicMaterial({
      color: e.kind === 'small' ? '#4dff9a' : '#ffb347',
      transparent: true,
      opacity: 0.4,
      depthWrite: false,
      side: THREE.DoubleSide,
    });
    const beam = new THREE.Mesh(new THREE.CylinderGeometry(0.35, 0.5, 26, 12, 1, true), beamMat);
    beam.position.set(e.x, 13, e.z);
    beam.visible = false;
    const markerBeam = lightBeam('#4dff9a', e.x, 13, e.z);
    const exiting = new THREE.Group();
    exiting.add(eg);
    group.add(exiting, beam, markerBeam);
    const glow = addGlow(e.x, e.kind === 'small' ? 3.9 : 8.9, e.z, e.kind === 'small' ? 3.2 : 4.8, glowWarm, '#4dff9a', 0.5);
    exits.push({ id: e.id, kind: e.kind, frameMat, beam, beamMat, glowMat: glow.material as THREE.SpriteMaterial });
  }

  // Loot boxes with rarity rings on the ground.
  interface LootVisual {
    id: string;
    mesh: THREE.Mesh;
    ring: THREE.Mesh;
    ringMat: THREE.MeshBasicMaterial;
    ringScale: number;
    baseY: number;
    phase: number;
  }
  const lootMats: Record<string, THREE.MeshStandardMaterial> = {
    common: pbrMat(metal, LOOT_META.common.colour, { emissive: '#6b5a10', emissiveIntensity: 0.45, roughness: 0.5, metalness: 0.4 }, 0.025),
    rare: pbrMat(metal, LOOT_META.rare.colour, { emissive: '#7a3d0a', emissiveIntensity: 0.65, roughness: 0.45, metalness: 0.45 }, 0.025),
    heavy: pbrMat(metal, LOOT_META.heavy.colour, { emissive: '#5a2008', emissiveIntensity: 0.5, roughness: 0.5, metalness: 0.45 }, 0.025),
    fuel: pbrMat(metal, '#8fbfd8', { emissive: '#5fa8cc', emissiveIntensity: 0.45, roughness: 0.4, metalness: 0.5 }, 0.025),
  };
  const lootGeos: Record<string, THREE.BufferGeometry> = {};
  const commonGeo = new THREE.BoxGeometry(0.55, 0.55, 0.55);
  boxUV(commonGeo, 0.55, 0.55, 0.55, 1.2);
  const rareGeo = new THREE.BoxGeometry(0.62, 0.62, 0.62);
  boxUV(rareGeo, 0.62, 0.62, 0.62, 1.2);
  const heavyGeo = new THREE.BoxGeometry(0.95, 0.95, 0.95);
  boxUV(heavyGeo, 0.95, 0.95, 0.95, 1.5);
  const fuelGeo = new THREE.CylinderGeometry(0.34, 0.34, 0.9, 14);
  scaleUV(fuelGeo, (Math.PI * 0.68) / 1.2, 0.9 / 1.2);
  lootGeos.common = commonGeo;
  lootGeos.rare = rareGeo;
  lootGeos.heavy = heavyGeo;
  lootGeos.fuel = fuelGeo;
  const ringGeo = new THREE.RingGeometry(0.62, 0.82, 28);
  ringGeo.rotateX(-Math.PI / 2);
  const lootVisuals: LootVisual[] = RAID_LOOT.map((l, i) => {
    const mesh = new THREE.Mesh(lootGeos[l.kind], lootMats[l.kind]);
    const baseY = l.kind === 'fuel' ? 0.75 : l.kind === 'heavy' ? 0.75 : 0.65;
    mesh.position.set(l.x, baseY, l.z);
    mesh.castShadow = true;
    group.add(mesh);
    const ringMat = new THREE.MeshBasicMaterial({
      color: LOOT_META[l.kind].colour,
      transparent: true,
      opacity: 0.55,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
      side: THREE.DoubleSide,
    });
    const ring = new THREE.Mesh(ringGeo, ringMat);
    ring.position.set(l.x, 0.07, l.z);
    const ringScale = l.kind === 'heavy' ? 1.35 : l.kind === 'fuel' ? 1.15 : l.kind === 'rare' ? 1.1 : 1.0;
    ring.scale.setScalar(ringScale);
    ring.renderOrder = 4;
    group.add(ring);
    return { id: l.id, mesh, ring, ringMat, ringScale, baseY, phase: i * 1.7 };
  });

  // Old mecha (at its bay spot until boarded; at the parked spot after leaving it)
  const oldRig = buildMecha(mat.oldMecha, mat.oldTrim, mat.warmLight);
  const alarmMat = new THREE.MeshStandardMaterial({ color: '#ffb199', emissive: '#ff3a10', emissiveIntensity: 0.08, roughness: 0.4 });
  const alarm = new THREE.Mesh(new THREE.SphereGeometry(0.26, 12, 10), alarmMat);
  alarm.position.set(0, 3.72, 0.05);
  oldRig.group.add(alarm);
  const alarmLight = new THREE.PointLight(0xff5a22, 0, 26, 1.6);
  alarmLight.position.set(0, 4.2, 0);
  oldRig.group.add(alarmLight);
  group.add(oldRig.group);
  const oldMechaBeam = lightBeam('#ff8a33', RAID_OLD_MECHA.x, 11, RAID_OLD_MECHA.z, 0.3, 22);
  group.add(oldMechaBeam);

  // Parked brought mecha
  const broughtRig = buildMecha(mat.brought, mat.broughtTrim, mat.chestLight);
  broughtRig.group.visible = false;
  group.add(broughtRig.group);

  // Enemy AI agents (24 in data; only the 12 active ones are drawn) and noise circles.
  const aiVisuals = RAID_AI_SPAWNS.map((s) => {
    const v = buildAiRig(s.size, metal);
    v.group.visible = false;
    group.add(v.group);
    return v;
  });
  const noiseMatBase = {
    transparent: true,
    opacity: 0.6,
    depthWrite: false,
    side: THREE.DoubleSide,
  } as const;
  const noiseVisuals = Array.from({ length: 24 }, () => {
    const m = new THREE.MeshBasicMaterial({ color: COLOURS.noiseLow, ...noiseMatBase });
    const mesh = new THREE.Mesh(new THREE.RingGeometry(0.84, 1.0, 48), m);
    mesh.rotation.x = -Math.PI / 2;
    mesh.position.y = 0.16;
    mesh.visible = false;
    group.add(mesh);
    return { mesh, mat: m };
  });

  // Avatar: blue mecha + blue foot raider (replaces Doctor Marrow in a raid)
  const avatarRig = buildMecha(mat.avatar, mat.avatarTrim, mat.chestLight);
  avatarRig.group.visible = false;
  group.add(avatarRig.group);
  const footAvatar = buildFootAvatar(metal);
  footAvatar.visible = false;
  group.add(footAvatar);

  // Slow ash dust that drifts through the depot air.
  const dustCount = 260;
  const dustBase = new Float32Array(dustCount * 3);
  const dustPos = new Float32Array(dustCount * 3);
  const dustRnd = raidRng(4471);
  for (let i = 0; i < dustCount; i++) {
    dustBase[i * 3] = (dustRnd() * 2 - 1) * 58;
    dustBase[i * 3 + 1] = 0.4 + dustRnd() * 7.5;
    dustBase[i * 3 + 2] = (dustRnd() * 2 - 1) * 58;
    dustPos[i * 3] = dustBase[i * 3];
    dustPos[i * 3 + 1] = dustBase[i * 3 + 1];
    dustPos[i * 3 + 2] = dustBase[i * 3 + 2];
  }
  const dustGeo = new THREE.BufferGeometry();
  dustGeo.setAttribute('position', new THREE.BufferAttribute(dustPos, 3));
  const dustMat = new THREE.PointsMaterial({
    map: glowWarm,
    color: 0xffe1b8,
    size: 0.22,
    sizeAttenuation: true,
    transparent: true,
    opacity: 0.42,
    depthWrite: false,
    blending: THREE.AdditiveBlending,
  });
  const dust = new THREE.Points(dustGeo, dustMat);
  dust.frustumCulled = false;
  group.add(dust);

  // Storm rain: slanted streaks in a box that follows the player, so it covers the whole map.
  const rainCount = 620;
  const rainHalf = 24;
  const rainDrops = new Float32Array(rainCount * 3);
  const rainSpeeds = new Float32Array(rainCount);
  const rainPos = new Float32Array(rainCount * 6);
  const rainRnd = raidRng(9923);
  for (let i = 0; i < rainCount; i++) {
    rainDrops[i * 3] = (rainRnd() * 2 - 1) * rainHalf;
    rainDrops[i * 3 + 1] = rainRnd() * 14;
    rainDrops[i * 3 + 2] = (rainRnd() * 2 - 1) * rainHalf;
    rainSpeeds[i] = 22 + rainRnd() * 12;
  }
  const rainGeo = new THREE.BufferGeometry();
  rainGeo.setAttribute('position', new THREE.BufferAttribute(rainPos, 3));
  const rainMat = new THREE.LineBasicMaterial({ color: 0xc2cfe0, transparent: true, opacity: 0.5, depthWrite: false });
  const rain = new THREE.LineSegments(rainGeo, rainMat);
  rain.frustumCulled = false;
  rain.visible = false;
  group.add(rain);

  let walk = 0;

  // Work lights and the reactor for the puddle mirrors.
  {
    const lampVecs = puddleU.uLamps.value;
    let li = 0;
    for (const lp of lamps) {
      if (li >= lampVecs.length) break;
      lampVecs[li++].copy(lp.light.position);
    }
    puddleU.uLampCount.value = li;
    puddleU.uSunDir.value.set(SUN_DIR[0], SUN_DIR[1], SUN_DIR[2]).normalize();
  }

  function update(timeSec: number, dt: number, view: RaidView): void {
    const rs = view.rs;
    const active = rs.phase === 'active';
    skyU.uTime.value = timeSec;
    const rainLook = stormNow ? SKY_STORM : SKY_DAY;
    puddleU.uTime.value = timeSec;
    puddleU.uSkyTop.value.set(rainLook.top);
    puddleU.uSkyHorizon.value.set(rainLook.horizon);
    puddleU.uGlowColor.value.set(rainLook.glowColor);
    puddleU.uGlow.value = rainLook.glow;
    puddleU.uDiskColor.value.set(rainLook.diskColor);
    puddleU.uDiskGlow.value = rainLook.diskGlow;
    puddleU.uStars.value = rainLook.stars;
    puddleU.uFogColor.value.setHex(stormNow ? 0x7a3b2c : 0xb3a48f);
    puddleU.uFogDensity.value = stormNow ? 0.022 : 0.007;
    puddleU.uTint.value.copy(puddleBase).multiplyScalar(stormNow ? 0.6 : 1);
    puddleU.uLampLevel.value = stormNow ? 1.3 : 1;
    puddleU.uRain.value = stormNow ? 0.8 : 0;

    // Avatar
    const showFoot = active && rs.mode === 'foot' && !view.firstPerson;
    const showMecha = active && rs.mode === 'mecha' && !view.firstPerson;
    footAvatar.visible = showFoot;
    avatarRig.group.visible = showMecha;
    if (view.moving) walk += dt * 6;
    if (showFoot) {
      footAvatar.position.set(view.x, view.moving ? Math.abs(Math.sin(walk)) * 0.05 : 0, view.z);
      footAvatar.rotation.y = view.facing;
    }
    if (showMecha) {
      avatarRig.group.position.set(view.x, 0, view.z);
      avatarRig.group.rotation.y = view.facing;
    }
    const swing = view.moving ? Math.sin(walk) * 0.4 : 0;
    for (const rig of [avatarRig, oldRig, broughtRig]) {
      rig.legL.rotation.x = swing;
      rig.legR.rotation.x = -swing;
      rig.armL.rotation.x = -swing * 0.6;
      rig.armR.rotation.x = swing * 0.6;
    }

    // Old mecha position and bay alarm
    const oldParked = rs.parked?.kind === 'old' ? rs.parked : null;
    const oldOnMap = !rs.oldMecha.boarded || (rs.oldMecha.boarded && rs.parked?.kind === 'old');
    oldRig.group.visible = !!oldOnMap && (oldParked !== null || !rs.oldMecha.boarded);
    if (oldParked) {
      oldRig.group.position.set(oldParked.x, 0, oldParked.z);
      oldRig.group.rotation.y = oldParked.rot;
    } else {
      oldRig.group.position.set(RAID_OLD_MECHA.x, 0, RAID_OLD_MECHA.z);
      oldRig.group.rotation.y = RAID_OLD_MECHA.rot;
    }
    oldMechaBeam.visible = oldRig.group.visible;
    oldMechaBeam.position.set(oldRig.group.position.x, 11, oldRig.group.position.z);
    const alarmOn = rs.oldMecha.started && !rs.oldMecha.boarded;
    const blink = alarmOn ? 0.55 + 0.45 * Math.sin(timeSec * 9) : 0;
    alarmMat.emissiveIntensity = alarmOn ? 0.4 + blink * 1.6 : 0.08;
    alarmLight.intensity = alarmOn ? 8 + blink * 26 : 0;

    // Parked brought mecha
    broughtRig.group.visible = !!rs.parked && rs.parked.kind === 'brought';
    if (rs.parked && rs.parked.kind === 'brought') {
      broughtRig.group.position.set(rs.parked.x, 0, rs.parked.z);
      broughtRig.group.rotation.y = rs.parked.rot;
    }

    // Enemy AI: active agents move, face their heading and glow when chasing.
    const aiUnits = rs.ai;
    for (let i = 0; i < aiVisuals.length; i++) {
      const vis = aiVisuals[i];
      const u = aiUnits[i];
      if (!u || !u.active || !active) {
        vis.group.visible = false;
        continue;
      }
      vis.group.visible = true;
      vis.group.position.set(u.x, 0, u.z);
      vis.group.rotation.y = u.facing;
      const chasing = u.state === 'chase';
      vis.bodyMat.emissive.set(chasing ? COLOURS.aiChase : '#3a120a');
      vis.bodyMat.emissiveIntensity = chasing ? 0.55 + 0.25 * Math.sin(timeSec * 10) : 0.25;
      vis.eyeMat.emissiveIntensity = chasing ? 2.2 : 1.4;
    }

    // Noise circles: expand from the source to the full heard radius, then fade.
    for (let i = 0; i < noiseVisuals.length; i++) {
      const nv = noiseVisuals[i];
      const n = rs.noises[i];
      if (!n || !active) {
        nv.mesh.visible = false;
        continue;
      }
      const t = 1 - n.ttl / n.maxTtl;
      const loud = n.radius >= 10;
      nv.mesh.visible = true;
      nv.mesh.position.set(n.x, 0.16, n.z);
      nv.mesh.scale.setScalar(Math.max(0.2, n.radius * (0.15 + 0.85 * t)));
      nv.mat.color.set(loud ? COLOURS.noiseLoud : COLOURS.noiseLow);
      nv.mat.opacity = Math.max(0, 0.62 * (1 - t * 0.8));
    }

    // Loot bob, spin, ring pulse and hide when taken
    for (const lv of lootVisuals) {
      const on = !rs.taken[lv.id];
      lv.mesh.visible = on;
      lv.ring.visible = on && active;
      if (!on) continue;
      lv.mesh.position.y = lv.baseY + Math.sin(timeSec * 2.2 + lv.phase) * 0.09;
      lv.mesh.rotation.y = timeSec * 0.8 + lv.phase;
      const pulse = 1 + 0.07 * Math.sin(timeSec * 3 + lv.phase);
      lv.ring.scale.setScalar(lv.ringScale * pulse);
      lv.ringMat.opacity = active ? 0.4 + 0.2 * Math.sin(timeSec * 3 + lv.phase) : 0.15;
    }

    // Reactor pulse
    coreMat.emissiveIntensity = 0.5 + Math.sin(timeSec * 2.4) * 0.16;
    reactorGlowMat.opacity = 0.32 + 0.1 * Math.sin(timeSec * 2.4);
    reactorLight.intensity = (stormNow ? 52 : 44) + Math.sin(timeSec * 2.4) * 9;

    // Ash dust drift
    const dp = dustGeo.getAttribute('position') as THREE.BufferAttribute;
    for (let i = 0; i < dustCount; i++) {
      const bx = dustBase[i * 3];
      const by = dustBase[i * 3 + 1];
      const bz = dustBase[i * 3 + 2];
      dp.setXYZ(
        i,
        bx + Math.sin(timeSec * 0.22 + bz * 0.3) * 0.9,
        by + Math.sin(timeSec * 0.4 + bx * 0.35) * 0.35,
        bz + Math.cos(timeSec * 0.19 + bx * 0.25) * 0.9,
      );
    }
    dp.needsUpdate = true;

    // Storm rain follows the player so no corner of the map is dry.
    rain.position.set(view.x, 0, view.z);
    if (stormNow) {
      const rp = rainGeo.getAttribute('position') as THREE.BufferAttribute;
      for (let i = 0; i < rainCount; i++) {
        let y = rainDrops[i * 3 + 1] - rainSpeeds[i] * dt;
        if (y < 0.05) y += 14;
        rainDrops[i * 3 + 1] = y;
        const x = rainDrops[i * 3];
        const z = rainDrops[i * 3 + 2];
        rp.setXYZ(i * 2, x, y + 1.1, z);
        rp.setXYZ(i * 2 + 1, x - 0.18, y, z);
      }
      rp.needsUpdate = true;
    }

    // Exit colours and call beam
    const hst = heavyExitState(rs);
    for (const ev of exits) {
      const calling = rs.call?.exitId === ev.id;
      let colour = COLOURS.exitGreen;
      let glow = 0.75;
      if (ev.kind === 'heavy') {
        if (hst === 'closed') {
          colour = COLOURS.exitDim;
          glow = 0.18;
        } else if (hst === 'storm') {
          colour = COLOURS.exitRed;
          glow = 0.7;
        }
      }
      if (calling) glow = 1.0 + 0.5 * Math.sin(timeSec * 5);
      ev.frameMat.color.set(colour);
      ev.frameMat.emissive.set(colour);
      ev.frameMat.emissiveIntensity = glow;
      ev.glowMat.color.set(colour);
      ev.glowMat.opacity = 0.18 + 0.4 * Math.min(1, Math.max(0.2, glow));
      ev.beam.visible = calling && active;
      ev.beamMat.opacity = 0.32 + 0.14 * Math.sin(timeSec * 4);
    }
  }

  return { group, envDay, envStorm, update, setStorm };
}
