// The gear bolted to a walker: barrels, launchers, dishes, lamps and racks on
// the hardpoints a fit uses. Nothing here draws to a screen; buildWalker calls
// it, so the frame shows what the run carries, hull plate and all.
import * as THREE from 'three';
import { GEAR } from '../data/catalogue';
import type { WalkerMats } from './walkerModel';

type Fitting = 'gun' | 'launcher' | 'melee' | 'energy' | 'light' | 'sensor' | 'shield' | 'rack' | 'tool' | 'leg' | 'comms' | 'pod';

interface Anchor {
  x: number;
  y: number;
  z: number;
  /** Which way the fitting faces: 0 forward, PI aft. */
  yaw: number;
}

const box = (w: number, h: number, d: number, mat: THREE.Material) => new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);

function at<T extends THREE.Object3D>(o: T, x: number, y: number, z: number): T {
  o.position.set(x, y, z);
  return o;
}

/** A cylinder lying along +Z, its base at the origin. */
function tube(len: number, r: number, mat: THREE.Material, seg = 10) {
  const m = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 1.1, len, seg), mat);
  m.rotation.x = Math.PI / 2;
  m.position.z = len / 2;
  return m;
}

/** A flat disc facing +Z. */
function disc(r: number, mat: THREE.Material, seg = 12) {
  const m = new THREE.Mesh(new THREE.CylinderGeometry(r, r, 0.04, seg), mat);
  m.rotation.x = Math.PI / 2;
  return m;
}

/* ---------------- hardpoints ---------------- */

const BIPED_FRONT: Anchor[] = [
  { x: 0.8, y: 3.04, z: -0.05, yaw: 0 }, // right shoulder mantlet
  { x: 1.02, y: 2.02, z: 0.32, yaw: 0 }, // right forearm
  { x: -1.02, y: 2.02, z: 0.32, yaw: 0 }, // left forearm
  { x: -0.8, y: 3.04, z: -0.05, yaw: 0 }, // left shoulder
];

const BIPED_BACK: Anchor[] = [
  { x: 0.46, y: 2.7, z: -0.58, yaw: Math.PI },
  { x: -0.46, y: 2.7, z: -0.58, yaw: Math.PI },
  { x: 0.62, y: 2.24, z: 0.16, yaw: 0 },
  { x: -0.62, y: 2.24, z: 0.16, yaw: 0 },
  { x: 0, y: 3.46, z: 0, yaw: 0 },
];

const QUAD_FRONT: Anchor[] = [
  { x: 0, y: 2.46, z: 0.62, yaw: 0 }, // nose
  { x: 0.74, y: 2.94, z: 0.08, yaw: 0 },
  { x: -0.74, y: 2.94, z: 0.08, yaw: 0 },
];

const QUAD_BACK: Anchor[] = [
  { x: 0.42, y: 2.68, z: -0.6, yaw: Math.PI },
  { x: -0.42, y: 2.68, z: -0.6, yaw: Math.PI },
  { x: 0, y: 3.3, z: -0.02, yaw: 0 },
];

/* ---------------- what a name looks like ---------------- */

function fittingFor(name: string): Fitting {
  const n = name.toLowerCase();
  if (/floodlight|loudspeaker/.test(n)) return /loudspeaker/.test(n) ? 'comms' : 'light';
  if (/flame|torch/.test(n)) return 'energy';
  if (/laser/.test(n)) return 'energy';
  if (/missile|mortar|rocket|chaff|flare/.test(n)) return 'launcher';
  if (/saw|melee|mining rig|rigging arm|blade/.test(n)) return 'melee';
  if (/cannon|machine gun|rifle|slug/.test(n)) return 'gun';
  if (/locomotion|spider/.test(n)) return 'leg';
  if (/transport|cargo|hold|recreation/.test(n)) return 'rack';
  if (/shield/.test(n)) return 'shield';
  if (/speaker|comms|antenna|tapper|encrypted|ecm|relay/.test(n)) return 'comms';
  if (/scanner|assessor|targeter|hacking|survey|firewall|evasion|pinpoint|guidance|database/.test(n)) return 'sensor';
  return 'pod';
}

/* ---------------- fittings ---------------- */

interface Ctx {
  m: WalkerMats;
  glow: THREE.Material;
  energy: THREE.Material;
}

function gun(c: Ctx, damage: number) {
  const g = new THREE.Group();
  g.add(box(0.36, 0.3, 0.34, c.m.chassis));
  g.add(at(box(0.42, 0.14, 0.46, c.m.accent), 0, 0.2, 0.02));
  g.add(at(box(0.2, 0.22, 0.3, c.m.trim), 0, 0, 0.2));
  const len = 0.5 + Math.min(1.1, damage * 0.16);
  const r = 0.042 + Math.min(0.05, damage * 0.008);
  g.add(tube(len, r, c.m.steel, 10));
  // muzzle brake and a cooling sleeve
  g.add(at(disc(r * 1.7, c.m.chassis), 0, 0, len));
  g.add(at(disc(r * 1.7, c.m.chassis), 0, 0, len - 0.12));
  g.add(at(tube(0.22, r * 1.7, c.m.chassis, 8), 0, 0, len * 0.45));
  // ammunition box slung under the receiver
  g.add(at(box(0.24, 0.18, 0.26, c.m.chassis), 0.02, -0.22, -0.02));
  return g;
}

function launcher(c: Ctx, damage: number) {
  const g = new THREE.Group();
  g.add(box(0.44, 0.36, 0.46, c.m.chassis));
  g.add(at(box(0.48, 0.1, 0.5, c.m.accent), 0, 0.2, 0.02));
  const tubes = damage >= 5 ? 4 : 2;
  for (let i = 0; i < tubes; i++) {
    const x = tubes === 4 ? (i % 2 ? 0.1 : -0.1) : 0;
    const y = tubes === 4 ? (i < 2 ? 0.06 : -0.08) : i ? 0.06 : -0.06;
    g.add(at(tube(0.5, 0.055, c.m.trim, 8), x, y, 0.18));
    g.add(at(disc(0.06, c.m.cockpit), x, y, 0.2));
  }
  // hinged lid, cracked open
  const lid = box(0.46, 0.04, 0.4, c.m.hull);
  lid.position.set(0, 0.24, -0.1);
  lid.rotation.x = -0.3;
  g.add(lid);
  return g;
}

function melee(c: Ctx) {
  const g = new THREE.Group();
  g.add(box(0.34, 0.32, 0.32, c.m.chassis));
  const arm = box(0.16, 0.16, 0.55, c.m.steel);
  g.add(at(arm, 0, 0, 0.4));
  // blade wedge on the end
  const blade = new THREE.Mesh(new THREE.CylinderGeometry(0.02, 0.16, 0.62, 4), c.m.hull);
  blade.rotation.x = Math.PI / 2;
  blade.position.set(0, 0, 0.98);
  g.add(blade);
  g.add(at(box(0.06, 0.24, 0.5, c.m.accent), 0, 0.1, 0.75));
  g.add(at(box(0.3, 0.1, 0.2, c.m.trim), 0, -0.1, 0.3));
  return g;
}

function energy(c: Ctx, damage: number) {
  const g = new THREE.Group();
  g.add(box(0.36, 0.32, 0.36, c.m.chassis));
  g.add(at(box(0.44, 0.12, 0.4, c.m.accent), 0, 0.18, 0.02));
  const len = 0.6 + Math.min(1, damage * 0.12);
  g.add(tube(len, 0.07, c.m.steel, 10));
  // focusing coils along the emitter
  for (let i = 0; i < 3; i++) {
    const ring = new THREE.Mesh(new THREE.TorusGeometry(0.1, 0.02, 6, 12), c.m.chassis);
    ring.position.z = 0.3 + i * (len / 4);
    g.add(ring);
  }
  const lens = disc(0.075, c.energy, 12);
  lens.position.z = len;
  g.add(lens);
  return g;
}

function light(c: Ctx) {
  const g = new THREE.Group();
  g.add(at(box(0.44, 0.1, 0.16, c.m.chassis), 0, 0, 0.04));
  for (const x of [-0.16, 0.16]) {
    const h = new THREE.Mesh(new THREE.CylinderGeometry(0.1, 0.13, 0.14, 10, 1, true), c.m.trim);
    h.rotation.x = Math.PI / 2;
    h.position.set(x, -0.04, 0.16);
    g.add(h);
    g.add(at(disc(0.095, c.glow), x, -0.04, 0.22));
  }
  return g;
}

function sensor(c: Ctx) {
  const g = new THREE.Group();
  g.add(box(0.26, 0.2, 0.24, c.m.chassis));
  const ball = new THREE.Mesh(new THREE.SphereGeometry(0.1, 10, 8), c.m.steel);
  ball.position.set(0, 0.02, 0.16);
  g.add(ball);
  const dish = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.06, 0.12, 12, 1, true), c.m.hull);
  dish.rotation.x = -Math.PI / 2;
  dish.position.set(0, 0.06, 0.26);
  g.add(dish);
  g.add(at(disc(0.05, c.energy), 0, 0.06, 0.3));
  g.add(at(box(0.08, 0.14, 0.08, c.m.trim), 0, -0.14, 0));
  return g;
}

function shield(c: Ctx) {
  const g = new THREE.Group();
  g.add(box(0.28, 0.26, 0.26, c.m.chassis));
  const ring = new THREE.Mesh(new THREE.TorusGeometry(0.2, 0.035, 8, 18), c.energy);
  ring.position.z = 0.22;
  g.add(ring);
  g.add(at(disc(0.09, c.m.steel), 0, 0, 0.14));
  for (let i = 0; i < 3; i++) {
    const stay = box(0.03, 0.03, 0.2, c.m.steel);
    stay.position.set(Math.cos((i / 3) * Math.PI * 2) * 0.12, Math.sin((i / 3) * Math.PI * 2) * 0.12, 0.14);
    g.add(stay);
  }
  return g;
}

function rack(c: Ctx) {
  const g = new THREE.Group();
  g.add(at(box(0.5, 0.08, 0.5, c.m.trim), 0, -0.08, 0.1));
  for (const [x, z] of [[-0.22, -0.1], [0.22, -0.1], [-0.22, 0.3], [0.22, 0.3]]) {
    g.add(at(box(0.06, 0.42, 0.06, c.m.chassis), x, 0.1, z));
  }
  for (const z of [-0.02, 0.22]) {
    g.add(at(box(0.38, 0.26, 0.2, c.m.hull), 0, 0.16, z));
    g.add(at(box(0.4, 0.04, 0.22, c.m.accent), 0, 0.3, z));
  }
  return g;
}

function tool(c: Ctx) {
  const g = new THREE.Group();
  g.add(box(0.28, 0.26, 0.26, c.m.chassis));
  g.add(at(tube(0.3, 0.07, c.m.steel, 8), 0, 0, 0.1));
  const hinge = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.08, 0.2, 10), c.m.steel);
  hinge.rotation.z = Math.PI / 2;
  hinge.position.set(0, 0, 0.44);
  g.add(hinge);
  g.add(at(tube(0.26, 0.06, c.m.steel, 8), 0, 0.02, 0.46));
  for (const s of [-1, 1]) {
    const claw = box(0.05, 0.06, 0.22, c.m.accent);
    claw.position.set(0.08 * s, 0.02, 0.82);
    claw.rotation.y = 0.28 * s;
    g.add(claw);
  }
  return g;
}

function comms(c: Ctx) {
  const g = new THREE.Group();
  g.add(box(0.24, 0.2, 0.2, c.m.chassis));
  const horn = new THREE.Mesh(new THREE.CylinderGeometry(0.13, 0.05, 0.24, 12, 1, true), c.m.hull);
  horn.rotation.x = Math.PI / 2;
  horn.position.z = 0.2;
  g.add(horn);
  g.add(at(disc(0.05, c.m.trim), 0, 0, 0.12));
  const mast = new THREE.Mesh(new THREE.CylinderGeometry(0.012, 0.02, 0.7, 6), c.m.steel);
  mast.position.set(0.1, 0.4, 0);
  g.add(mast);
  g.add(at(box(0.04, 0.04, 0.04, c.glow), 0.1, 0.76, 0));
  return g;
}

function pod(c: Ctx) {
  const g = new THREE.Group();
  g.add(box(0.32, 0.26, 0.3, c.m.chassis));
  g.add(at(box(0.34, 0.06, 0.32, c.m.accent), 0, 0.14, 0));
  g.add(at(box(0.06, 0.2, 0.02, c.glow), 0.1, 0.02, 0.16));
  for (const x of [-0.12, 0.12]) for (const y of [-0.08, 0.08]) {
    g.add(at(new THREE.Mesh(new THREE.SphereGeometry(0.02, 6, 5), c.m.steel), x, y, 0.16));
  }
  return g;
}

/** Armour over the shins: the plate a locomotion System or a spare frame carries. */
function legPlates(body: THREE.Group, c: Ctx, quad: boolean, heavy: boolean) {
  const spots: [number, number, number][] = quad
    ? [[0.8, 1.24, 0.2], [-0.8, 1.24, 0.2], [0.74, 1.2, -0.72], [-0.74, 1.2, -0.72]]
    : [[0.6, 1.18, 0.3], [-0.6, 1.18, 0.3]];
  for (const [x, y, z] of spots) {
    const plate = box(0.34, heavy ? 0.5 : 0.4, 0.1, c.m.hull);
    plate.position.set(x, y, z);
    plate.rotation.x = 0.14;
    body.add(plate);
    body.add(at(box(0.36, 0.06, 0.12, c.m.accent), x, y + 0.24, z));
    body.add(at(box(0.1, 0.1, 0.12, c.m.steel), x, y - 0.06, z + 0.02));
  }
}

/* ---------------- the fit ---------------- */

export interface GearOptions {
  quad?: boolean;
  light?: boolean;
}

/**
 * Bolts one fitting per mounted item onto the frame, in the order it was
 * mounted. A fit that runs out of hardpoints stacks up and aft.
 */
export function mountGear(body: THREE.Group, m: WalkerMats, names: string[], opts: GearOptions = {}) {
  const quad = !!opts.quad;
  const front = (quad ? QUAD_FRONT : BIPED_FRONT).filter((a) => !opts.light || a.x >= 0);
  const back = quad ? QUAD_BACK : BIPED_BACK;
  const ctx: Ctx = {
    m,
    glow: new THREE.MeshStandardMaterial({ color: 0x2a2410, emissive: 0xffd9a0, emissiveIntensity: 2.4, roughness: 0.5 }),
    energy: new THREE.MeshStandardMaterial({ color: 0x0a1d18, emissive: 0x63e0b4, emissiveIntensity: 2.2, roughness: 0.35 }),
  };

  let frontUsed = 0;
  let backUsed = 0;

  for (const name of names) {
    const fitting = fittingFor(name);
    if (fitting === 'leg') {
      legPlates(body, ctx, quad, !opts.light);
      continue;
    }
    const gear = GEAR[name];
    const damage = gear?.weapon?.damage ?? 0;
    const pieces =
      fitting === 'gun' ? gun(ctx, damage)
        : fitting === 'launcher' ? launcher(ctx, damage)
        : fitting === 'melee' ? melee(ctx)
        : fitting === 'energy' ? energy(ctx, damage)
        : fitting === 'light' ? light(ctx)
        : fitting === 'sensor' ? sensor(ctx)
        : fitting === 'shield' ? shield(ctx)
        : fitting === 'rack' ? rack(ctx)
        : fitting === 'tool' ? tool(ctx)
        : fitting === 'comms' ? comms(ctx)
        : pod(ctx);

    const onFront = fitting === 'gun' || fitting === 'launcher' || fitting === 'melee' || fitting === 'energy';
    const pool = onFront ? front : back;
    const used = onFront ? frontUsed++ : backUsed++;
    const anchor = pool[used % pool.length];
    const stack = Math.floor(used / pool.length);
    pieces.position.set(anchor.x, anchor.y + stack * 0.3, anchor.z - stack * 0.06);
    pieces.rotation.y = anchor.yaw;
    body.add(pieces);
  }
}
