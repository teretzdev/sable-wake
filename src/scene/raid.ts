// Raid depot map view for the first raid slice (planning/27-raid-slice-handoff.md).
// Phase 1 material: Blender kit GLB from public/models/raid/raid-kit.glb (scripts/blender/raid_kit.py,
// built with OhMyGame: `omg blender script` + `omg blender export`). If the GLB cannot load,
// the scene falls back to the original box greybox. Data from ../data/raid; state from ../game/raid.

import * as THREE from 'three';
import { GLTFLoader } from 'three/examples/jsm/loaders/GLTFLoader.js';
import {
  LOOT_META,
  RAID_COVER,
  RAID_DOORS,
  RAID_ENEMY_SPAWNS,
  RAID_EXITS,
  RAID_GATES,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_REACTOR,
  RAID_VENTS,
  RAID_WALLS,
  type CoverKind,
  type MoveMode,
} from '../data/raid';
import { heavyExitState, type RaidPhase, type RaidState } from '../game/raid';

export interface RaidView {
  rs: RaidState;
  x: number;
  z: number;
  facing: number;
  moving: boolean;
  firstPerson: boolean;
}

// Another human in a shared raid session (build order step 5).
export interface RaidPeer {
  id: string;
  name: string;
  team: 0 | 1;
  x: number;
  z: number;
  facing: number;
  mode: MoveMode;
  phase: RaidPhase;
}

export interface RaidScene {
  group: THREE.Group;
  update(timeSec: number, dt: number, view: RaidView): void;
  /** True once the Blender kit is in the scene (false while loading or on fallback). */
  kitReady(): boolean;
  /** Draw the other humans of the session (up to 5). Team 0 is blue, team 1 is red. */
  setPeers(peers: RaidPeer[]): void;
}

const KIT_URL = `${import.meta.env.BASE_URL}models/raid/raid-kit.glb`;

const COLOURS = {
  ground: '#2b2d30',
  road: '#3b3e42',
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
};

function std(color: string, opts: THREE.MeshStandardMaterialParameters = {}): THREE.MeshStandardMaterial {
  return new THREE.MeshStandardMaterial({ color, roughness: 0.85, metalness: 0.05, ...opts });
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

// ----- Blender kit -----

interface RaidKit {
  templates: Map<string, THREE.Object3D>;
  mats: Record<string, THREE.MeshStandardMaterial>;
}

const KIT_ROOTS = [
  'kit_crates',
  'kit_tank',
  'kit_pipe',
  'kit_brokenwall',
  'kit_tower',
  'kit_catwalk',
  'kit_ramp',
  'kit_vent',
  'kit_gate_pillar_x',
  'kit_gate_pillar_z',
  'kit_gate_bar',
  'kit_reactor',
  'kit_exit_small',
  'kit_exit_heavy',
  'kit_loot_common',
  'kit_loot_rare',
  'kit_loot_heavy',
  'kit_loot_fuel',
  'kit_foot',
  'mecha',
];

function collectKit(root: THREE.Object3D): RaidKit {
  const templates = new Map<string, THREE.Object3D>();
  for (const name of KIT_ROOTS) {
    const t = root.getObjectByName(name);
    if (t) templates.set(name, t);
  }
  const mats: Record<string, THREE.MeshStandardMaterial> = {};
  root.traverse((o) => {
    const mesh = o as THREE.Mesh;
    if (mesh.isMesh) {
      const list = Array.isArray(mesh.material) ? mesh.material : [mesh.material];
      for (const m of list) {
        const mm = m as THREE.MeshStandardMaterial;
        if (mm && mm.name && !mats[mm.name]) mats[mm.name] = mm;
      }
    }
  });
  return { templates, mats };
}

// Clone a template and swap materials by Blender material name.
function inst(kit: RaidKit, name: string, overrides: Record<string, THREE.Material> = {}): THREE.Object3D {
  const tpl = kit.templates.get(name);
  if (!tpl) return new THREE.Group();
  const o = tpl.clone(true);
  o.traverse((c) => {
    const mesh = c as THREE.Mesh;
    if (mesh.isMesh) {
      mesh.castShadow = true;
      mesh.receiveShadow = true;
      const list = Array.isArray(mesh.material) ? mesh.material : [mesh.material];
      const mapped = list.map((m) => {
        const nm = m?.name ?? '';
        return (nm && overrides[nm]) || (nm && kit.mats[nm]) || m;
      });
      mesh.material = Array.isArray(mesh.material) ? mapped : mapped[0];
    }
  });
  return o;
}

const KIT_SCALE: Record<CoverKind, [number, number, number]> = {
  // [base width, base height, base depth] of the Blender template, matched to data w/d/h.
  crates: [3.0, 3.0, 3.0],
  tank: [5.0, 2.7, 2.0],
  pipe: [7.0, 1.3, 1.3],
  brokenwall: [4.2, 1.9, 0.8],
  tower: [4.8, 8.6, 4.8],
  catwalk: [7.0, 4.0, 2.2],
  ramp: [3.5, 1.6, 2.2],
  dummy: [1.0, 1.0, 1.0],
};

// ----- Blocky mecha fallback -----

interface MechaRig {
  group: THREE.Object3D;
  legL: THREE.Object3D;
  legR: THREE.Object3D;
  armL: THREE.Object3D;
  armR: THREE.Object3D;
}

function buildMechaBoxes(bodyMat: THREE.Material, trimMat: THREE.Material, lightMat: THREE.Material): MechaRig {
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

function buildMechaRig(
  kit: RaidKit | null,
  bodyMat: THREE.Material,
  trimMat: THREE.Material,
  lightMat: THREE.Material,
): MechaRig {
  if (!kit || !kit.templates.has('mecha')) return buildMechaBoxes(bodyMat, trimMat, lightMat);
  const group = inst(kit, 'mecha', {
    mecha_body: bodyMat,
    mecha_trim: trimMat,
    mecha_dark: trimMat,
    mecha_light: lightMat,
  });
  const legL = group.getObjectByName('legL') ?? new THREE.Group();
  const legR = group.getObjectByName('legR') ?? new THREE.Group();
  const armL = group.getObjectByName('armL') ?? new THREE.Group();
  const armR = group.getObjectByName('armR') ?? new THREE.Group();
  return { group, legL, legR, armL, armR };
}

function buildFootAvatar(kit: RaidKit | null, lightMat: THREE.Material): THREE.Object3D {
  if (kit && kit.templates.has('kit_foot')) {
    return inst(kit, 'kit_foot', { mecha_light: lightMat });
  }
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

function buildCoverFallback(kind: CoverKind, material: Record<string, THREE.Material>, dummyMecha: () => MechaRig): THREE.Group {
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

// ----- Build -----

export function buildRaid(): RaidScene {
  const group = new THREE.Group();
  let peerList: RaidPeer[] = [];

  const mat = {
    ground: std(COLOURS.ground, { roughness: 0.95 }),
    road: std(COLOURS.road, { roughness: 0.95 }),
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
    footLight: std('#9fd8ff', { emissive: '#4fa8ff', emissiveIntensity: 1.2, roughness: 0.3 }),
  };

  // Lights: warm grey ash look, low sun with shadows, hemisphere fill.
  const hemi = new THREE.HemisphereLight(0xfff0dd, 0x4a453e, 1.5);
  group.add(hemi);
  const sun = new THREE.DirectionalLight(0xffe0b0, 2.7);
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

  // Ground and ring road
  const ground = new THREE.Mesh(new THREE.PlaneGeometry(120, 120), mat.ground);
  ground.rotation.x = -Math.PI / 2;
  ground.receiveShadow = true;
  group.add(ground);
  const road = new THREE.Mesh(new THREE.RingGeometry(44, 48, 64), mat.road);
  road.rotation.x = -Math.PI / 2;
  road.position.y = 0.02;
  road.receiveShadow = true;
  group.add(road);

  let updateFn: RaidScene['update'] = () => undefined;
  let kitInScene = false;

  // Everything that uses the kit (or the box fallback) is built once the GLB has loaded.
  function buildWorld(kit: RaidKit | null): void {
    const wallDepot = kit?.mats.wall_depot ?? mat.depot;
    const wallRoom = kit?.mats.wall_room ?? mat.room;
    const gateMetal = kit?.mats.gate_metal ?? mat.gate;
    const ventMetal = kit?.mats.vent_metal ?? mat.vent;

    // Walls
    for (const w of RAID_WALLS) {
      const m = w.tone === 'room' ? wallRoom : wallDepot;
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
      if (kit) {
        if (g.along === 'x') {
          for (const sx of [-half, half]) {
            const p = inst(kit, 'kit_gate_pillar_x');
            p.position.set(g.x + sx, 0, g.z);
            group.add(p);
          }
          const bar = inst(kit, 'kit_gate_bar');
          bar.position.set(g.x, 4.7, g.z);
          bar.scale.set(g.width + 1.6, 0.6, 1.0);
          group.add(bar);
        } else {
          for (const sz of [-half, half]) {
            const p = inst(kit, 'kit_gate_pillar_z');
            p.position.set(g.x, 0, g.z + sz);
            group.add(p);
          }
          const bar = inst(kit, 'kit_gate_bar');
          bar.position.set(g.x, 4.7, g.z);
          bar.scale.set(1.0, 0.6, g.width + 1.6);
          group.add(bar);
        }
      } else if (g.along === 'x') {
        box(group, 0.8, 5, 1.2, gateMetal, g.x - half, 2.5, g.z);
        box(group, 0.8, 5, 1.2, gateMetal, g.x + half, 2.5, g.z);
        box(group, g.width + 1.6, 0.6, 1.0, gateMetal, g.x, 4.7, g.z);
      } else {
        box(group, 1.2, 5, 0.8, gateMetal, g.x, 2.5, g.z - half);
        box(group, 1.2, 5, 0.8, gateMetal, g.x, 2.5, g.z + half);
        box(group, 1.0, 0.6, g.width + 1.6, gateMetal, g.x, 4.7, g.z);
      }
    }

    // Small doors (foot only): brown frame over the gap, posts at the edges
    for (const d of RAID_DOORS) {
      if (d.along === 'z') {
        box(group, 0.5, 0.9, d.width, wallRoom, d.x, 2.75, d.z);
        box(group, 0.24, 2.3, 0.2, mat.room, d.x, 1.15, d.z - d.width / 2 - 0.1);
        box(group, 0.24, 2.3, 0.2, mat.room, d.x, 1.15, d.z + d.width / 2 + 0.1);
      } else {
        box(group, d.width, 0.9, 0.5, wallRoom, d.x, 2.75, d.z);
        box(group, 0.2, 2.3, 0.24, mat.room, d.x - d.width / 2 - 0.1, 1.15, d.z);
        box(group, 0.2, 2.3, 0.24, mat.room, d.x + d.width / 2 + 0.1, 1.15, d.z);
      }
    }

    // Vents: Blender vent tunnel template scaled to length, else two side cubes + top cube
    for (const v of RAID_VENTS) {
      const len = v.z2 - v.z1;
      const zc = (v.z1 + v.z2) / 2;
      if (kit) {
        const vent = inst(kit, 'kit_vent');
        vent.position.set(v.x, 0, zc);
        vent.scale.set(1, 1, len / 16);
        group.add(vent);
      } else {
        box(group, 0.3, 2.2, len, ventMetal, v.x - 1.05, 1.1, zc);
        box(group, 0.3, 2.2, len, ventMetal, v.x + 1.05, 1.1, zc);
        box(group, 2.4, 0.3, len, ventMetal, v.x, 2.35, zc);
      }
    }

    // Reactor core (white glow)
    const reactor = new THREE.Group();
    reactor.position.set(RAID_REACTOR.x, 0, RAID_REACTOR.z);
    let coreMat: THREE.MeshStandardMaterial = std('#eef8ff', { emissive: '#cfe9ff', emissiveIntensity: 1.4, roughness: 0.25 });
    if (kit) {
      reactor.add(inst(kit, 'kit_reactor'));
      coreMat = kit.mats.reactor_core ?? coreMat;
    } else {
      cyl(reactor, 1.7, 1.9, 0.35, mat.depot, 0, 0.17, 0, 20);
      cyl(reactor, 1.15, 1.3, 3.2, coreMat, 0, 1.9, 0, 20);
      const cap = new THREE.Mesh(new THREE.SphereGeometry(1.15, 20, 12), coreMat);
      cap.position.y = 3.5;
      reactor.add(cap);
    }
    group.add(reactor);

    // Cover and props
    const dummyMecha = (): MechaRig => buildMechaRig(kit, mat.dummy, mat.dummyTrim, mat.warmLight);
    for (const c of RAID_COVER) {
      let g: THREE.Object3D;
      const base = KIT_SCALE[c.kind];
      if (kit && c.kind !== 'dummy' && kit.templates.has(`kit_${c.kind}`)) {
        g = inst(kit, `kit_${c.kind}`);
        if (c.kind === 'tower') {
          g.scale.set(c.w / base[0], c.h / base[1], c.d / base[2]);
        } else {
          g.scale.set(c.w / base[0], Math.max(0.2, c.h) / base[1], c.d / base[2]);
        }
      } else {
        g = buildCoverFallback(c.kind, mat, dummyMecha);
      }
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
      if (kit) {
        const model = inst(kit, e.kind === 'small' ? 'kit_exit_small' : 'kit_exit_heavy', { exit_frame: frameMat });
        eg.add(model);
      } else if (e.kind === 'small') {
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
      group.add(eg, beam);
      exits.push({ id: e.id, kind: e.kind, frameMat, beam, beamMat });
    }

    // Loot boxes
    interface LootVisual {
      id: string;
      mesh: THREE.Object3D;
      baseY: number;
      phase: number;
    }
    const lootMats: Record<string, THREE.MeshStandardMaterial> = {
      common: std(LOOT_META.common.colour, { emissive: '#6b5a10', emissiveIntensity: 0.45, roughness: 0.55 }),
      rare: std(LOOT_META.rare.colour, { emissive: '#7a3d0a', emissiveIntensity: 0.6, roughness: 0.5 }),
      heavy: std(LOOT_META.heavy.colour, { emissive: '#5a2008', emissiveIntensity: 0.45, roughness: 0.55 }),
      fuel: std(LOOT_META.fuel.colour, { emissive: '#ffffff', emissiveIntensity: 1.5, roughness: 0.25 }),
    };
    const lootGeos: Record<string, THREE.BufferGeometry> = {
      common: new THREE.BoxGeometry(0.55, 0.55, 0.55),
      rare: new THREE.BoxGeometry(0.62, 0.62, 0.62),
      heavy: new THREE.BoxGeometry(0.95, 0.95, 0.95),
      fuel: new THREE.CylinderGeometry(0.34, 0.34, 0.9, 14),
    };
    const lootVisuals: LootVisual[] = RAID_LOOT.map((l, i) => {
      let mesh: THREE.Object3D;
      if (kit) {
        mesh = inst(kit, `kit_loot_${l.kind}`, {
          [`loot_${l.kind}`]: lootMats[l.kind],
          loot_dark: kit.mats.loot_dark ?? lootMats.heavy,
        });
      } else {
        const m = new THREE.Mesh(lootGeos[l.kind], lootMats[l.kind]);
        m.castShadow = true;
        mesh = m;
      }
      const baseY = l.kind === 'fuel' ? 0.75 : l.kind === 'heavy' ? 0.75 : 0.65;
      mesh.position.set(l.x, baseY, l.z);
      group.add(mesh);
      return { id: l.id, mesh, baseY, phase: i * 1.7 };
    });

    // Old mecha (at its bay spot until boarded; at the parked spot after leaving it)
    const oldRig = buildMechaRig(kit, mat.oldMecha, mat.oldTrim, mat.warmLight);
    const alarmMat = std('#ff5522', { emissive: '#ff3a10', emissiveIntensity: 0.08, roughness: 0.4 });
    const alarm = new THREE.Mesh(new THREE.SphereGeometry(0.26, 12, 10), alarmMat);
    alarm.position.set(0, 3.92, 0.05);
    oldRig.group.add(alarm);
    const alarmLight = new THREE.PointLight(0xff5a22, 0, 26, 1.6);
    alarmLight.position.set(0, 4.4, 0);
    oldRig.group.add(alarmLight);
    group.add(oldRig.group);

    // Parked brought mecha
    const broughtRig = buildMechaRig(kit, mat.brought, mat.broughtTrim, mat.chestLight);
    broughtRig.group.visible = false;
    group.add(broughtRig.group);

    // Avatar: blue mecha + blue foot trooper (replaces Doctor Marrow in a raid)
    const avatarRig = buildMechaRig(kit, mat.avatar, mat.avatarTrim, mat.chestLight);
    avatarRig.group.visible = false;
    group.add(avatarRig.group);
    const footAvatar = buildFootAvatar(kit, mat.footLight);
    footAvatar.visible = false;
    group.add(footAvatar);

    // Other humans in a shared session: up to 5 slots, one foot figure and one mecha each.
    interface PeerRig {
      group: THREE.Group;
      foot: THREE.Object3D;
      mecha: ReturnType<typeof buildMechaRig>;
      bodyMat: THREE.MeshStandardMaterial;
      trimMat: THREE.MeshStandardMaterial;
      lightMat: THREE.MeshStandardMaterial;
    }
    const peerRigs: PeerRig[] = [];
    for (let i = 0; i < 5; i++) {
      const g = new THREE.Group();
      const bodyMat = std('#3f7fe0', { roughness: 0.5, metalness: 0.25, emissive: '#16356b', emissiveIntensity: 0.4 });
      const trimMat = std('#2a5aa8', { roughness: 0.55, metalness: 0.25 });
      const lightMat = std('#9fd8ff', { emissive: '#4fa8ff', emissiveIntensity: 1.2, roughness: 0.3 });
      const foot = buildFootAvatar(kit, lightMat);
      g.add(foot);
      const mecha = buildMechaRig(kit, bodyMat, trimMat, lightMat);
      g.add(mecha.group);
      g.visible = false;
      group.add(g);
      peerRigs.push({ group: g, foot, mecha, bodyMat, trimMat, lightMat });
    }
    const PEER_TEAM_COLOURS = {
      0: { body: '#3f7fe0', trim: '#2a5aa8', light: '#9fd8ff', glow: '#1b4f9e' },
      1: { body: '#d0573f', trim: '#a83e2e', light: '#ffb09f', glow: '#6e2416' },
    };

    // Depot guards (enemy AI): one small figure per spawn post, colour shows the alert state.
    interface EnemyVisual {
      id: string;
      group: THREE.Group;
      body: THREE.MeshStandardMaterial;
    }
    const ENEMY_COLOURS = { patrol: '#9aa3ab', investigate: '#ffd24a', chase: '#ff4d3d' };
    const enemyVisuals: EnemyVisual[] = RAID_ENEMY_SPAWNS.map((e) => {
      const eg = new THREE.Group();
      const body = std(ENEMY_COLOURS.patrol, { roughness: 0.6, metalness: 0.2, emissive: '#000000', emissiveIntensity: 0 });
      const dark = std('#33383e', { roughness: 0.7, metalness: 0.25 });
      box(eg, 0.5, 0.72, 0.34, body, 0, 1.05, 0);
      box(eg, 0.56, 0.2, 0.4, dark, 0, 1.42, 0);
      box(eg, 0.2, 0.62, 0.24, dark, -0.15, 0.34, 0);
      box(eg, 0.2, 0.62, 0.24, dark, 0.15, 0.34, 0);
      box(eg, 0.14, 0.62, 0.18, dark, -0.34, 1.0, 0);
      box(eg, 0.14, 0.62, 0.18, dark, 0.34, 1.0, 0);
      const head = new THREE.Mesh(new THREE.SphereGeometry(0.2, 12, 8), dark);
      head.position.set(0, 1.68, 0);
      head.castShadow = true;
      eg.add(head);
      const visor = new THREE.Mesh(new THREE.BoxGeometry(0.26, 0.08, 0.08), body);
      visor.position.set(0, 1.7, 0.19);
      eg.add(visor);
      eg.position.set(e.x, 0, e.z);
      eg.visible = false;
      group.add(eg);
      return { id: e.id, group: eg, body };
    });

    // Noise circles: one ring per live noise event (mecha steps, pickups, the old mecha start, exit calls).
    interface NoiseVisual {
      mesh: THREE.Mesh;
      mat: THREE.MeshBasicMaterial;
    }
    const NOISE_COLOURS: Record<string, string> = {
      foot: '#7fa6c9',
      mecha: '#ff8a3d',
      pickup: '#e8c547',
      gate: '#ffb347',
      old: '#ff4d3d',
      exit: '#35d07a',
      shot: '#ffe066',
    };
    const noiseVisuals: NoiseVisual[] = [];
    for (let i = 0; i < 24; i++) {
      const mat = new THREE.MeshBasicMaterial({ color: '#ffffff', transparent: true, opacity: 0, depthWrite: false, side: THREE.DoubleSide });
      const ring = new THREE.Mesh(new THREE.RingGeometry(0.9, 1.0, 40), mat);
      ring.rotation.x = -Math.PI / 2;
      ring.position.y = 0.06;
      ring.visible = false;
      group.add(ring);
      noiseVisuals.push({ mesh: ring, mat });
    }

    // Shot tracers: thin glowing lines from the shooter to the hit point or wall.
    interface ShotVisual {
      mesh: THREE.Mesh;
      mat: THREE.MeshBasicMaterial;
    }
    const SHOT_COLOURS: Record<string, string> = { shot: '#ffe066', hit: '#ff5a3c', block: '#9aa0a6' };
    const shotVisuals: ShotVisual[] = [];
    for (let i = 0; i < 16; i++) {
      const mat = new THREE.MeshBasicMaterial({ color: '#ffffff', transparent: true, opacity: 0, depthWrite: false });
      const mesh = new THREE.Mesh(new THREE.BoxGeometry(1, 1, 1), mat);
      mesh.visible = false;
      group.add(mesh);
      shotVisuals.push({ mesh, mat });
    }

    let walk = 0;

    updateFn = (timeSec: number, dt: number, view: RaidView): void => {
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

      // Other humans in the session
      for (let i = 0; i < peerRigs.length; i++) {
        const pv = peerRigs[i];
        const p = peerList[i];
        const on = !!p && p.phase === 'active' && active;
        pv.group.visible = on;
        if (!on) continue;
        pv.group.position.set(p.x, 0, p.z);
        pv.group.rotation.y = p.facing;
        const isMecha = p.mode === 'mecha';
        pv.foot.visible = !isMecha;
        pv.mecha.group.visible = isMecha;
        const c = PEER_TEAM_COLOURS[p.team];
        pv.bodyMat.color.set(c.body);
        pv.bodyMat.emissive.set(c.glow);
        pv.trimMat.color.set(c.trim);
        pv.lightMat.color.set(c.light);
        pv.lightMat.emissive.set(c.glow);
        if (isMecha) {
          const ps = Math.sin(walk + i * 1.3) * 0.3;
          pv.mecha.legL.rotation.x = ps;
          pv.mecha.legR.rotation.x = -ps;
          pv.mecha.armL.rotation.x = -ps * 0.6;
          pv.mecha.armR.rotation.x = ps * 0.6;
        }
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

      // Loot bob, spin and hide when taken
      for (const lv of lootVisuals) {
        const on = !rs.taken[lv.id];
        lv.mesh.visible = on;
        if (!on) continue;
        lv.mesh.position.y = lv.baseY + Math.sin(timeSec * 2.2 + lv.phase) * 0.09;
        lv.mesh.rotation.y = timeSec * 0.8 + lv.phase;
      }

      // Enemies: position, facing, alert colour
      const enemiesById = new Map(rs.enemies.map((e) => [e.id, e]));
      for (const ev of enemyVisuals) {
        const e = enemiesById.get(ev.id);
        if (!e) continue;
        ev.group.visible = active;
        if (!active) continue;
        ev.group.position.set(e.x, 0, e.z);
        ev.group.rotation.y = e.yaw;
        const colour = ENEMY_COLOURS[e.state];
        ev.body.color.set(colour);
        ev.body.emissive.set(colour);
        ev.body.emissiveIntensity = e.state === 'chase' ? 0.4 + 0.2 * Math.sin(timeSec * 10) : e.state === 'investigate' ? 0.15 : 0;
      }

      // Noise circles expand and fade
      const noises = active ? rs.noises : [];
      for (let i = 0; i < noiseVisuals.length; i++) {
        const nv = noiseVisuals[i];
        const n = noises[i];
        if (!n) {
          nv.mesh.visible = false;
          continue;
        }
        const k = Math.max(0, Math.min(1, 1 - n.ttl / n.max));
        nv.mesh.visible = true;
        nv.mesh.position.set(n.x, 0.06, n.z);
        const s = Math.max(0.1, n.radius * (0.3 + 0.7 * k));
        nv.mesh.scale.set(s, s, 1);
        nv.mat.color.set(NOISE_COLOURS[n.kind] ?? '#ffffff');
        nv.mat.opacity = 0.65 * Math.max(0, n.ttl / n.max);
      }

      // Shot tracers fade with their ttl
      const shots = active ? rs.shots : [];
      for (let i = 0; i < shotVisuals.length; i++) {
        const sv = shotVisuals[i];
        const s = shots[i];
        if (!s) {
          sv.mesh.visible = false;
          continue;
        }
        const sdx = s.x2 - s.x1;
        const sdz = s.z2 - s.z1;
        const slen = Math.max(0.1, Math.hypot(sdx, sdz));
        sv.mesh.visible = true;
        sv.mesh.position.set((s.x1 + s.x2) / 2, 1.25, (s.z1 + s.z2) / 2);
        sv.mesh.rotation.set(0, Math.atan2(sdx, sdz), 0);
        sv.mesh.scale.set(0.09, 0.09, slen);
        sv.mat.color.set(SHOT_COLOURS[s.kind] ?? '#ffe066');
        sv.mat.opacity = Math.max(0, Math.min(1, s.ttl / s.max));
      }

      // Reactor pulse
      coreMat.emissiveIntensity = 1.25 + Math.sin(timeSec * 2.4) * 0.35;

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
    };
  }

  new GLTFLoader().load(
    KIT_URL,
    (gltf) => {
      kitInScene = true;
      buildWorld(collectKit(gltf.scene));
    },
    undefined,
    (err) => {
      console.warn('[raid] Blender kit did not load, using box greybox fallback.', err);
      buildWorld(null);
    },
  );

  return {
    group,
    update(timeSec: number, dt: number, view: RaidView): void {
      updateFn(timeSec, dt, view);
    },
    kitReady(): boolean {
      return kitInScene;
    },
    setPeers(peers: RaidPeer[]): void {
      peerList = peers;
    },
  };
}
