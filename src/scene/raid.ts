// Greybox depot map view for the first raid slice (planning/27-raid-slice-handoff.md).
// Shapes and flat colours only. All data comes from ../data/raid; state from ../game/raid.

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
  update(timeSec: number, dt: number, view: RaidView): void;
  setStorm(storm: boolean): void;
}

const COLOURS = {
  ground: '#2b2c2f',
  road: '#3b3e42',
  wall: '#8a8d92',
  depot: '#6b7075',
  room: '#7a5a3a',
  gate: '#8d949a',
  vent: '#6b4a2e',
  cratesA: '#7d6a4f',
  cratesB: '#8a7658',
  tank: '#5d6770',
  pipe: '#6f7880',
  tower: '#5f666c',
  catwalk: '#7b838a',
  dummy: '#8b9095',
  oldMecha: '#8f8a7c',
  broughtMecha: '#7f8ea0',
  avatar: '#3f7fe0',
  foot: '#3f8cff',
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
  yard: '#2b2c2f',
  hangars: '#33343a',
  reactor: '#23323a',
  oldbay: '#3a2f24',
  rooms: '#3a2c22',
  vent: '#4a3828',
  outer: '#26272a',
};

function std(color: string, opts: THREE.MeshStandardMaterialParameters = {}): THREE.MeshStandardMaterial {
  return new THREE.MeshStandardMaterial({ color, roughness: 0.85, metalness: 0.05, ...opts });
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
): THREE.Mesh {
  const mesh = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), material);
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
): THREE.Mesh {
  const mesh = new THREE.Mesh(new THREE.CylinderGeometry(rTop, rBot, h, seg), material);
  mesh.position.set(x, y, z);
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}

// Blocky mecha: body + 2 legs + 2 arms + head. Returns the group with leg/arm pivots for a simple walk swing.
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
  legL.position.set(-0.62, 1.3, 0);
  legR.position.set(0.62, 1.3, 0);
  box(legL, 0.62, 1.25, 0.75, trimMat, 0, -0.62, 0);
  box(legR, 0.62, 1.25, 0.75, trimMat, 0, -0.62, 0);
  box(legL, 0.8, 0.25, 1.0, trimMat, 0, -1.17, 0.14);
  box(legR, 0.8, 0.25, 1.0, trimMat, 0, -1.17, 0.14);
  const armL = new THREE.Group();
  const armR = new THREE.Group();
  armL.position.set(-1.35, 2.65, 0);
  armR.position.set(1.35, 2.65, 0);
  box(armL, 0.5, 1.45, 0.6, trimMat, 0, -0.72, 0);
  box(armR, 0.5, 1.45, 0.6, trimMat, 0, -0.72, 0);
  box(group, 2.1, 1.7, 1.45, bodyMat, 0, 2.15, 0);
  box(group, 1.5, 0.35, 1.6, trimMat, 0, 1.33, 0);
  box(group, 0.8, 0.55, 0.75, bodyMat, 0, 3.27, 0.05);
  box(group, 0.5, 0.3, 0.14, lightMat, 0, 2.35, 0.76);
  group.add(legL, legR, armL, armR);
  return { group, legL, legR, armL, armR };
}

// Blocky enemy agent: small is a light scout, big is a bulky depot guard.
function buildAiRig(size: 'small' | 'big'): {
  group: THREE.Group;
  bodyMat: THREE.MeshStandardMaterial;
  trimMat: THREE.MeshStandardMaterial;
  eyeMat: THREE.MeshStandardMaterial;
} {
  const group = new THREE.Group();
  const bodyMat = std(COLOURS.aiSmall, { roughness: 0.7, emissive: '#3a120a', emissiveIntensity: 0.2 });
  const trimMat = std('#5e2a24', { roughness: 0.8 });
  const eyeMat = std('#ffd58a', { emissive: '#ffb040', emissiveIntensity: 1.3, roughness: 0.3 });
  if (size === 'big') {
    bodyMat.color.set(COLOURS.aiBig);
    trimMat.color.set('#47201e');
    eyeMat.emissive.set('#ff6a35');
  }
  const s = size === 'big' ? 1.0 : 0.58;
  const body = box(group, 1.3 * s, 1.6 * s, 1.0 * s, bodyMat, 0, 1.55 * s, 0);
  body.castShadow = true;
  box(group, 0.95 * s, 0.75 * s, 0.75 * s, trimMat, 0, 2.75 * s, 0.05);
  box(group, 0.55 * s, 0.28 * s, 0.16 * s, eyeMat, 0, 2.85 * s, 0.45 * s);
  box(group, 0.35 * s, 1.4 * s, 0.4 * s, trimMat, -0.42 * s, 0.7 * s, 0);
  box(group, 0.35 * s, 1.4 * s, 0.4 * s, trimMat, 0.42 * s, 0.7 * s, 0);
  box(group, 0.3 * s, 1.15 * s, 0.32 * s, trimMat, -0.83 * s, 1.55 * s, 0);
  box(group, 0.3 * s, 1.15 * s, 0.32 * s, trimMat, 0.83 * s, 1.55 * s, 0);
  return { group, bodyMat, trimMat, eyeMat };
}

function buildFootAvatar(): THREE.Group {
  const group = new THREE.Group();
  const body = std(COLOURS.foot, { roughness: 0.5, emissive: '#1b4f9e', emissiveIntensity: 0.5 });
  const dark = std('#22324a', { roughness: 0.7 });
  const capsule = new THREE.Mesh(new THREE.CapsuleGeometry(0.33, 0.85, 6, 12), body);
  capsule.position.y = 0.85;
  capsule.castShadow = true;
  group.add(capsule);
  const head = new THREE.Mesh(new THREE.SphereGeometry(0.24, 14, 10), dark);
  head.position.y = 1.6;
  head.castShadow = true;
  group.add(head);
  box(group, 0.5, 0.55, 0.26, dark, 0, 0.95, -0.3);
  return group;
}

function buildCover(kind: CoverKind, material: Record<string, THREE.Material>, dummyMecha: () => MechaRig): THREE.Group {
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
        box(g, s[3], s[4], s[5], mats[i % 2], s[0], s[1], s[2], (i * 0.37) % 0.6 - 0.3);
      });
      break;
    }
    case 'tank': {
      const barrel = new THREE.Mesh(new THREE.CylinderGeometry(0.95, 0.95, 4.6, 18), material.tank);
      barrel.rotation.z = Math.PI / 2;
      barrel.position.y = 1.2;
      barrel.castShadow = true;
      barrel.receiveShadow = true;
      g.add(barrel);
      box(g, 0.4, 0.75, 1.9, material.tower, -1.4, 0.37, 0);
      box(g, 0.4, 0.75, 1.9, material.tower, 1.4, 0.37, 0);
      break;
    }
    case 'pipe': {
      const pipe = new THREE.Mesh(new THREE.CylinderGeometry(0.48, 0.48, 6.8, 14), material.pipe);
      pipe.rotation.z = Math.PI / 2;
      pipe.position.y = 0.75;
      pipe.castShadow = true;
      g.add(pipe);
      box(g, 0.35, 0.5, 1.1, material.tower, -2.2, 0.25, 0);
      box(g, 0.35, 0.5, 1.1, material.tower, 2.2, 0.25, 0);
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
        const m = box(g, c[3], c[4], c[5], material.depot, c[0], c[1], c[2]);
        m.rotation.set(c[6], c[7], c[8]);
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
      cyl(g, 2.1, 2.4, 7.4, material.tower, 0, 3.7, 0, 18);
      box(g, 2.6, 1.4, 2.6, material.depot, 0, 7.6, 0);
      box(g, 3.0, 0.3, 3.0, material.tower, 0, 6.9, 0);
      break;
    }
    case 'catwalk': {
      box(g, 7, 0.25, 2.2, material.catwalk, 0, 3, 0);
      for (const lx of [-3.25, -1.1, 1.1, 3.25]) {
        for (const lz of [-0.95, 0.95]) box(g, 0.22, 3, 0.22, material.tower, lx, 1.5, lz);
      }
      for (const lz of [-1.05, 1.05]) {
        box(g, 7, 0.12, 0.12, material.catwalk, 0, 3.95, lz);
        for (const lx of [-3.3, -1.1, 1.1, 3.3]) box(g, 0.1, 0.85, 0.1, material.catwalk, lx, 3.55, lz);
      }
      break;
    }
    case 'ramp': {
      const ramp = box(g, 3.5, 0.18, 2.2, material.catwalk, 0, 0.75, 0);
      ramp.rotation.z = Math.atan2(1.5, 3.5);
      break;
    }
  }
  return g;
}

export function buildRaid(): RaidScene {
  const group = new THREE.Group();
  const mat = {
    ground: std(COLOURS.ground, { roughness: 0.95 }),
    road: std(COLOURS.road, { roughness: 0.95 }),
    wall: std(COLOURS.wall, { roughness: 0.9 }),
    depot: std(COLOURS.depot, { roughness: 0.9 }),
    room: std(COLOURS.room, { roughness: 0.95 }),
    gate: std(COLOURS.gate, { roughness: 0.5, metalness: 0.35 }),
    vent: std(COLOURS.vent, { roughness: 0.95 }),
    cratesA: std(COLOURS.cratesA, { roughness: 0.9 }),
    cratesB: std(COLOURS.cratesB, { roughness: 0.9 }),
    tank: std(COLOURS.tank, { roughness: 0.55, metalness: 0.35 }),
    pipe: std(COLOURS.pipe, { roughness: 0.5, metalness: 0.4 }),
    tower: std(COLOURS.tower, { roughness: 0.8 }),
    catwalk: std(COLOURS.catwalk, { roughness: 0.6, metalness: 0.25 }),
    dummy: std(COLOURS.dummy, { roughness: 0.7, metalness: 0.2 }),
    dummyTrim: std('#6e747a', { roughness: 0.7, metalness: 0.2 }),
    oldMecha: std(COLOURS.oldMecha, { roughness: 0.8, metalness: 0.2 }),
    oldTrim: std('#6f6a5d', { roughness: 0.8, metalness: 0.2 }),
    brought: std(COLOURS.broughtMecha, { roughness: 0.65, metalness: 0.25 }),
    broughtTrim: std('#5f6875', { roughness: 0.65, metalness: 0.25 }),
    avatar: std(COLOURS.avatar, { roughness: 0.5, metalness: 0.25, emissive: '#16356b', emissiveIntensity: 0.4 }),
    avatarTrim: std('#2a5aa8', { roughness: 0.55, metalness: 0.25 }),
    chestLight: std('#9fd8ff', { emissive: '#4fa8ff', emissiveIntensity: 1.2, roughness: 0.3 }),
    warmLight: std('#ffd27a', { emissive: '#ff9a3a', emissiveIntensity: 0.8, roughness: 0.3 }),
  };

  // Lights: warm grey ash look, low sun with shadows, hemisphere fill.
  const hemi = new THREE.HemisphereLight(0xfff0dd, 0x4a453e, 2.2);
  group.add(hemi);
  const sun = new THREE.DirectionalLight(0xffe0b0, 3.6);
  sun.position.set(36, 62, 24);
  sun.castShadow = true;
  sun.shadow.mapSize.set(2048, 2048);
  sun.shadow.camera.left = -70;
  sun.shadow.camera.right = 70;
  sun.shadow.camera.top = 70;
  sun.shadow.camera.bottom = -70;
  sun.shadow.camera.near = 1;
  sun.shadow.camera.far = 180;
  sun.shadow.bias = -0.0006;
  group.add(sun);
  sun.target.position.set(0, 0, 0);
  group.add(sun.target);

  // Storm look: drop the fill and sun and shift to red so the dark red fog reads clearly.
  function setStorm(storm: boolean): void {
    hemi.intensity = storm ? 1.2 : 2.2;
    hemi.color.setHex(storm ? 0xffb89e : 0xfff0dd);
    sun.intensity = storm ? 1.6 : 3.6;
    sun.color.setHex(storm ? 0xff9b73 : 0xffe0b0);
  }

  // Ground and ring road
  const ground = new THREE.Mesh(new THREE.PlaneGeometry(120, 120), mat.ground);
  ground.rotation.x = -Math.PI / 2;
  ground.receiveShadow = true;
  group.add(ground);
  const road = new THREE.Mesh(new THREE.RingGeometry(44, 48, 64), mat.road);
  road.rotation.x = -Math.PI / 2;
  road.position.y = 0.03;
  road.receiveShadow = true;
  group.add(road);

  // Coloured floor patches per zone (nested zones draw on top of the outer yard).
  const zoneFloorOrder = ['outer', 'yard', 'hangars', 'rooms', 'reactor', 'oldbay', 'vent'];
  zoneFloorOrder.forEach((id, layer) => {
    const zone = RAID_ZONES.find((z) => z.id === id);
    if (!zone) return;
    const floorMat = std(ZONE_FLOOR_COLOURS[id] ?? COLOURS.ground, { roughness: 0.96 });
    for (const r of zone.rects) {
      const patch = new THREE.Mesh(new THREE.PlaneGeometry(Math.abs(r.x2 - r.x1), Math.abs(r.z2 - r.z1)), floorMat);
      patch.rotation.x = -Math.PI / 2;
      patch.position.set((r.x1 + r.x2) / 2, 0.02 + layer * 0.0006, (r.z1 + r.z2) / 2);
      patch.receiveShadow = true;
      group.add(patch);
    }
  });

  // Walls
  for (const w of RAID_WALLS) {
    const m = mat.wall;
    if (w.z1 === w.z2) {
      const len = Math.abs(w.x2 - w.x1);
      box(group, len, w.h, w.tone === 'room' ? 0.4 : 0.8, m, (w.x1 + w.x2) / 2, w.h / 2, w.z1);
    } else {
      const len = Math.abs(w.z2 - w.z1);
      box(group, w.tone === 'room' ? 0.4 : 0.8, w.h, len, m, w.x1, w.h / 2, (w.z1 + w.z2) / 2);
    }
  }

  // Wide gates: 2 pillars + top bar
  for (const g of RAID_GATES) {
    const half = g.width / 2 + 0.4;
    if (g.along === 'x') {
      box(group, 0.8, 5, 1.2, mat.gate, g.x - half, 2.5, g.z);
      box(group, 0.8, 5, 1.2, mat.gate, g.x + half, 2.5, g.z);
      box(group, g.width + 1.6, 0.6, 1.0, mat.gate, g.x, 4.7, g.z);
    } else {
      box(group, 1.2, 5, 0.8, mat.gate, g.x, 2.5, g.z - half);
      box(group, 1.2, 5, 0.8, mat.gate, g.x, 2.5, g.z + half);
      box(group, 1.0, 0.6, g.width + 1.6, mat.gate, g.x, 4.7, g.z);
    }
  }

  // Small doors (foot only): brown frame over the gap, posts at the edges
  for (const d of RAID_DOORS) {
    if (d.along === 'z') {
      box(group, 0.5, 0.9, d.width, mat.room, d.x, 2.75, d.z);
      box(group, 0.24, 2.3, 0.2, mat.room, d.x, 1.15, d.z - d.width / 2 - 0.1);
      box(group, 0.24, 2.3, 0.2, mat.room, d.x, 1.15, d.z + d.width / 2 + 0.1);
    } else {
      box(group, d.width, 0.9, 0.5, mat.room, d.x, 2.75, d.z);
      box(group, 0.2, 2.3, 0.24, mat.room, d.x - d.width / 2 - 0.1, 1.15, d.z);
      box(group, 0.2, 2.3, 0.24, mat.room, d.x + d.width / 2 + 0.1, 1.15, d.z);
    }
  }

  // Vents: two side cubes + top cube
  for (const v of RAID_VENTS) {
    const len = v.z2 - v.z1;
    const zc = (v.z1 + v.z2) / 2;
    box(group, 0.3, 2.2, len, mat.vent, v.x - 1.05, 1.1, zc);
    box(group, 0.3, 2.2, len, mat.vent, v.x + 1.05, 1.1, zc);
    box(group, 2.4, 0.3, len, mat.vent, v.x, 2.35, zc);
  }

  // Reactor core (soft blue glow; must not blow out to a white blob)
  const reactor = new THREE.Group();
  reactor.position.set(RAID_REACTOR.x, 0, RAID_REACTOR.z);
  cyl(reactor, 1.7, 1.9, 0.35, mat.depot, 0, 0.17, 0, 20);
  const coreMat = std('#5f8fa6', { emissive: '#3fa8d8', emissiveIntensity: 0.5, roughness: 0.35, metalness: 0.2 });
  cyl(reactor, 1.0, 1.15, 3.0, coreMat, 0, 1.85, 0, 20);
  const cap = new THREE.Mesh(new THREE.SphereGeometry(1.0, 20, 12), coreMat);
  cap.position.y = 3.35;
  reactor.add(cap);
  group.add(reactor);

  // Cover and props
  const dummyMecha = (): MechaRig => buildMecha(mat.dummy, mat.dummyTrim, mat.warmLight);
  for (const c of RAID_COVER) {
    const g = buildCover(c.kind, mat, dummyMecha);
    g.position.set(c.x, 0, c.z);
    g.rotation.y = c.rot;
    group.add(g);
  }

  // Exits: pad + frame (small) or crane (heavy); colours follow the exit state in update.
  interface ExitVisual {
    id: string;
    kind: 'small' | 'heavy';
    frameMat: THREE.MeshStandardMaterial;
    beam: THREE.Mesh;
    beamMat: THREE.MeshBasicMaterial;
  }
  const exits: ExitVisual[] = [];
  for (const e of RAID_EXITS) {
    const eg = new THREE.Group();
    eg.position.set(e.x, 0, e.z);
    const frameMat = std(COLOURS.exitDim, { emissive: COLOURS.exitDim, emissiveIntensity: 0.25, roughness: 0.5 });
    if (e.kind === 'small') {
      box(eg, 3.4, 0.25, 3.4, mat.road, 0, 0.12, 0);
      box(eg, 0.35, 3.2, 0.35, frameMat, -1.3, 1.6, 0);
      box(eg, 0.35, 3.2, 0.35, frameMat, 1.3, 1.6, 0);
      box(eg, 3.0, 0.35, 0.35, frameMat, 0, 3.3, 0);
    } else {
      box(eg, 9, 0.3, 6, mat.road, 0, 0.15, 0);
      box(eg, 0.7, 8, 0.7, mat.gate, -3.6, 4, 0);
      box(eg, 0.7, 8, 0.7, mat.gate, 3.6, 4, 0);
      box(eg, 8.2, 0.7, 0.7, frameMat, 0, 8.2, 0);
      box(eg, 0.5, 2.0, 0.5, frameMat, 0, 6.8, 0);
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
    exits.push({ id: e.id, kind: e.kind, frameMat, beam, beamMat });
  }

  // Loot boxes
  interface LootVisual {
    id: string;
    mesh: THREE.Mesh;
    baseY: number;
    phase: number;
  }
  const lootMats: Record<string, THREE.MeshStandardMaterial> = {
    common: std(LOOT_META.common.colour, { emissive: '#6b5a10', emissiveIntensity: 0.45, roughness: 0.55 }),
    rare: std(LOOT_META.rare.colour, { emissive: '#7a3d0a', emissiveIntensity: 0.6, roughness: 0.5 }),
    heavy: std(LOOT_META.heavy.colour, { emissive: '#5a2008', emissiveIntensity: 0.45, roughness: 0.55 }),
    fuel: std('#8fbfd8', { emissive: '#5fa8cc', emissiveIntensity: 0.4, roughness: 0.45 }),
  };
  const lootGeos: Record<string, THREE.BufferGeometry> = {
    common: new THREE.BoxGeometry(0.55, 0.55, 0.55),
    rare: new THREE.BoxGeometry(0.62, 0.62, 0.62),
    heavy: new THREE.BoxGeometry(0.95, 0.95, 0.95),
    fuel: new THREE.CylinderGeometry(0.34, 0.34, 0.9, 14),
  };
  const lootVisuals: LootVisual[] = RAID_LOOT.map((l, i) => {
    const mesh = new THREE.Mesh(lootGeos[l.kind], lootMats[l.kind]);
    const baseY = l.kind === 'fuel' ? 0.75 : l.kind === 'heavy' ? 0.75 : 0.65;
    mesh.position.set(l.x, baseY, l.z);
    mesh.castShadow = true;
    group.add(mesh);
    return { id: l.id, mesh, baseY, phase: i * 1.7 };
  });

  // Old mecha (at its bay spot until boarded; at the parked spot after leaving it)
  const oldRig = buildMecha(mat.oldMecha, mat.oldTrim, mat.warmLight);
  const alarmMat = std('#ff5522', { emissive: '#ff3a10', emissiveIntensity: 0.08, roughness: 0.4 });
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
    const v = buildAiRig(s.size);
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

  // Avatar: blue mecha + blue foot capsule (replaces Doctor Marrow in a raid)
  const avatarRig = buildMecha(mat.avatar, mat.avatarTrim, mat.chestLight);
  avatarRig.group.visible = false;
  group.add(avatarRig.group);
  const footAvatar = buildFootAvatar();
  footAvatar.visible = false;
  group.add(footAvatar);

  let walk = 0;

  function update(timeSec: number, dt: number, view: RaidView): void {
    const rs = view.rs;
    const active = rs.phase === 'active';

    // Avatar
    const showFoot = active && rs.mode === 'foot' && !view.firstPerson;
    const showMecha = active && rs.mode === 'mecha' && !view.firstPerson;
    footAvatar.visible = showFoot;
    avatarRig.group.visible = showMecha;
    if (showFoot) {
      footAvatar.position.set(view.x, 0, view.z);
      footAvatar.rotation.y = view.facing;
    }
    if (showMecha) {
      avatarRig.group.position.set(view.x, 0, view.z);
      avatarRig.group.rotation.y = view.facing;
    }
    if (view.moving) walk += dt * 6;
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
      vis.bodyMat.emissiveIntensity = chasing ? 0.55 + 0.25 * Math.sin(timeSec * 10) : 0.2;
      vis.eyeMat.emissiveIntensity = chasing ? 2.2 : 1.2;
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

    // Loot bob, spin and hide when taken
    for (const lv of lootVisuals) {
      const on = !rs.taken[lv.id];
      lv.mesh.visible = on;
      if (!on) continue;
      lv.mesh.position.y = lv.baseY + Math.sin(timeSec * 2.2 + lv.phase) * 0.09;
      lv.mesh.rotation.y = timeSec * 0.8 + lv.phase;
    }

    // Reactor pulse
    coreMat.emissiveIntensity = 0.45 + Math.sin(timeSec * 2.4) * 0.15;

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
      ev.beam.visible = calling && active;
      ev.beamMat.opacity = 0.32 + 0.14 * Math.sin(timeSec * 4);
    }
  }

  return { group, update, setStorm };
}
