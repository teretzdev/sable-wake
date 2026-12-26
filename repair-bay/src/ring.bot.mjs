// Repair bay room, storage cabinets, ceiling ring robot and the refit job.
// Copied from mech-kit.html (the kit page, "Refit bay: storage racks and a ceiling ring robot")
// and adapted for this project: labels and page panels are gone, the bay works in one world group.

import * as THREE from 'three';
import { KIT, KIT_GROUPS, assembleMech, bakeComponent } from '../mech-kit/mech-components.mjs';
import { matFor, boxGeo, cylGeo, addBox, addBaked, twoBone } from './kit3d.mjs';

// ---- mech slots and their kit groups ----
export const MECH_SLOTS = [
  { key: 'legs', group: 'legs', label: 'Legs', required: true },
  { key: 'torso', group: 'torso', label: 'Torso / cockpit' },
  { key: 'shoulders', group: 'shoulders', label: 'Shoulders' },
  { key: 'arms', group: 'arms', label: 'Arms' },
  { key: 'back', group: 'back', label: 'Backpack' },
  { key: 'shoulderWeapon', group: 'shoulderWeapon', label: 'Shoulder weapon' },
  { key: 'handWeapon', group: 'handWeapon', label: 'Hand weapon' },
  { key: 'shield', group: 'shield', label: 'Shield' },
  { key: 'extra', group: 'extra', label: 'Extra' },
];
export const SLOT_BY_GROUP = Object.fromEntries(MECH_SLOTS.map((s) => [s.group, s.key]));

export const REFIT_DEFAULT_SPEC = {
  legs: 'hu_walker_02', torso: 'hero_guardian_torso', shoulders: 'hero_guardian_shoulders',
  arms: 'lr_arm_pile', back: 'lr_back_forcefield', shoulderWeapon: 'lr_sw_cyclone',
  handWeapon: 'lr_glaive', shield: 'lr_shield_aegis', extras: ['lr_extra_drone'],
};
export const REFIT_SANDPIPER_SPEC = {
  legs: 'sandpiper_legs', torso: 'sandpiper_pod', shoulderWeapon: 'sandpiper_rail', back: 'sandpiper_pack',
};

// ---- layout and robot numbers (metres, seconds) ----
export const REFIT = {
  rackX: 8.8, bayZ: 1.5, levels: [1.15, 3.35, 5.55], floors: [0.2, 2.4, 4.6],
  roof: 7.1, slab: 0.14, openX: 7.24, holdX: 7.2, edgeZ: 0.06, sideZ: 3.34, bayMinX: 6.3,
  fit: { x: 2.2, y: 1.9, z: 2.3 }, perPage: 12,
};
export const RING = {
  cx: 0, cz: 1.0, r: 4.9, y: 8.35, home: 0.4,
  shX: 0.46, shY: 0.52, restIn: 0.8, restDrop: 2.8, restEase: 3.0,
  armPad: 0.24, forePad: 0.18, headPad: 0.26, sawPad: 0.52, headLen: 0.47,
  zoneX: 6.5, zoneZ: 4.2, zoneY: 7.75, elbowEase: 1.8,
  turn: 1.5, handSpeed: 8.0, l1: 5.0, l2: 4.7, g: 12, floorY: 0.06,
};

let world = null;
let refit = null;
let changed = null; // called when the bay state or the job changes

const refitSparkGeo = new THREE.SphereGeometry(0.11, 6, 4);
const refitUp = new THREE.Vector3(0, 1, 0);
const _rvC = new THREE.Vector3();
const _bv1 = new THREE.Vector3(), _bv2 = new THREE.Vector3(), _bv3 = new THREE.Vector3();
const _ringC = { px: 0, py: 0, pz: 0, h: 0 };

// ---- spec slot helpers ----
export function refitLift(spec, key) {
  if (key === 'legs') return 0;
  return KIT[spec.legs]?.mountY ?? 3.3;
}
export function refitSlotId(spec, key) {
  return key === 'extra' ? (spec.extras && spec.extras[0]) || null : spec[key] || null;
}
export function refitSetSlot(spec, key, id) {
  if (key === 'extra') {
    if (id) spec.extras = [id]; else delete spec.extras;
  } else if (id) spec[key] = id;
  else delete spec[key];
}
export function refitGroupIds(group) {
  return Object.keys(KIT).filter((id) => KIT[id].group === group);
}
export function refitBayScale(size) {
  const f = REFIT.fit;
  return Math.min(1, f.x / Math.max(size.x, 1e-3), f.y / Math.max(size.y, 1e-3), f.z / Math.max(size.z, 1e-3));
}

// bake one part into a centered group: mesh centre sits at group origin
export function refitPartViz(id, lift = 0) {
  const baked = bakeComponent(KIT[id], id);
  let x0 = 1e9, x1 = -1e9, y0 = 1e9, y1 = -1e9, z0 = 1e9, z1 = -1e9;
  for (const b of baked.boxes) {
    x0 = Math.min(x0, b.x - b.w / 2); x1 = Math.max(x1, b.x + b.w / 2);
    y0 = Math.min(y0, b.y); y1 = Math.max(y1, b.y + b.h);
    z0 = Math.min(z0, b.z - b.d / 2); z1 = Math.max(z1, b.z + b.d / 2);
  }
  for (const c of baked.cyls) {
    x0 = Math.min(x0, c.x - c.r); x1 = Math.max(x1, c.x + c.r);
    y0 = Math.min(y0, c.y0); y1 = Math.max(y1, c.y1);
    z0 = Math.min(z0, c.z - c.r); z1 = Math.max(z1, c.z + c.r);
  }
  const group = new THREE.Group();
  addBaked(baked, 0, lift, 0, group);
  const center = new THREE.Vector3((x0 + x1) / 2, lift + (y0 + y1) / 2, (z0 + z1) / 2);
  return { id, group, center, size: new THREE.Vector3(x1 - x0, y1 - y0, z1 - z0) };
}

// the 12 rack bays: Cabinet A (left, x = -8.8) and Cabinet B (right, x = +8.8), 3 shelves x 2 bays
export function refitBays() {
  const out = [];
  for (const rx of [-REFIT.rackX, REFIT.rackX]) {
    for (let lv = 0; lv < 3; lv++) {
      for (const z of [-REFIT.bayZ, REFIT.bayZ]) {
        out.push({ index: out.length, x: rx, y: REFIT.levels[lv], z });
      }
    }
  }
  return out;
}

// ---- garage room: shell, mech bay and component cabinets ----
// one component cabinet (side s = -1 left, +1 right): every solid box as [mat, x, y, z, w, h, d].
// The cabinet meshes and the arm guard boxes REFIT_RACK_BOXES both come from this list.
export function refitCabinetParts(s) {
  const rx = s * REFIT.rackX;
  const inner = rx - s * 1.45;
  const outer = rx + s * 1.45;
  const p = [];
  const add = (mat, x, y, z, w, h, d) => p.push([mat, x, y, z, w, h, d]);
  add('metal', rx, 0, 0, 3.5, 0.09, 7.6);                        // base slab
  add('mech_hazard', rx, 0.07, 3.72, 3.3, 0.025, 0.12);          // floor hazard strip
  add('mech_dark', rx, 0, 0, 3.1, 0.22, 6.9);                    // plinth
  add('mech_dark', outer, 0.2, 0, 0.16, 6.9, 6.9);               // back panel
  add('mech_frame', rx, 0.2, -3.42, 3.0, 6.9, 0.16);             // side frames
  add('mech_frame', rx, 0.2, 3.42, 3.0, 6.9, 0.16);
  add('mech_dark', rx, 0.2, 0, 2.6, 6.8, 0.12);                  // divider
  add('mech_steel', rx, 7.1, 0, 3.16, 0.28, 7.0);                // top box
  add('mech_hazard', inner + s * 0.05, 7.16, 0, 0.08, 0.16, 7.0); // top hazard strip
  for (const fl of REFIT.floors) {
    add('mech_steel', rx, fl - 0.14, 0, 2.7, 0.14, 6.5);         // shelf floor
    add('mech_hazard', inner, fl - 0.16, 0, 0.1, 0.18, 6.6);     // shelf hazard lip
  }
  for (let lv = 0; lv < 3; lv++) for (const z of [-REFIT.bayZ, REFIT.bayZ]) {
    add('metal_dark', inner, REFIT.floors[lv] + 0.05, z, 0.04, 0.16, 0.62); // bay brackets
  }
  return p;
}

export function buildRefitRoom() {
  // bay floor slab with a front apron, hazard edges and a threshold at the door
  addBox(world, 'metal_dark', 0, 0, 1.15, 21.4, 0.02, 12.5);
  addBox(world, 'mech_frame', 0, 0.02, 6.3, 20.6, 0.012, 2.0);
  for (const s of [-1, 1]) addBox(world, 'mech_hazard', s * 10.52, 0.02, 1.15, 0.16, 0.025, 12.4);
  addBox(world, 'mech_frame', 0, 0.02, 7.24, 20.6, 0.05, 0.32);
  addBox(world, 'mech_hazard', 0, 0.02, 7.42, 20.6, 0.055, 0.08);
  // back wall with a closed roller door behind the mech bay
  addBox(world, 'mech_dark', 0, 0, -4.95, 21.4, 9.8, 0.3);
  addBox(world, 'mech_frame', 0, 9.5, -4.95, 21.6, 0.3, 0.5);
  addBox(world, 'mech_hazard', 0, 1.0, -4.78, 21.0, 0.22, 0.06);
  addBox(world, 'metal', 0, 0.05, -4.78, 6.6, 6.4, 0.12);
  for (let i = 1; i < 8; i++) addBox(world, 'metal_dark', 0, i * 0.8 - 0.04, -4.7, 6.6, 0.08, 0.06);
  for (const s of [-1, 1]) addBox(world, 'mech_frame', s * 3.35, 0.05, -4.72, 0.24, 6.5, 0.22);
  addBox(world, 'mech_frame', 0, 6.45, -4.72, 6.94, 0.3, 0.24);
  addBox(world, 'mech_hazard', 0, 0.05, -4.66, 6.6, 0.3, 0.1);
  // two wall lamps over the bay
  for (const s of [-1, 1]) {
    addBox(world, 'mech_dark', s * 4.6, 7.7, -4.86, 1.5, 0.3, 0.24);
    addBox(world, 'screen', s * 4.6, 7.66, -4.72, 1.3, 0.18, 0.06);
  }
  // side walls
  for (const s of [-1, 1]) {
    addBox(world, 'mech_dark', s * 10.75, 0, 1.1, 0.3, 9.8, 12.4);
    addBox(world, 'mech_hazard', s * 10.58, 1.0, 1.1, 0.06, 0.22, 12.2);
    addBox(world, 'mech_frame', s * 10.6, 9.5, 1.1, 0.5, 0.3, 12.6);
  }
  // front roll-up door: open, with the shutter rolled up under the header
  for (const s of [-1, 1]) {
    addBox(world, 'mech_dark', s * 10.45, 0.02, 7.3, 0.6, 9.78, 0.55);
    addBox(world, 'mech_hazard', s * 10.45, 1.0, 7.585, 0.62, 0.24, 0.05);
    addBox(world, 'mech_steel', s * 10.08, 0.02, 7.16, 0.14, 9.28, 0.3);
  }
  addBox(world, 'mech_frame', 0, 9.3, 7.3, 21.5, 0.5, 0.55);
  addBox(world, 'mech_hazard', 0, 9.34, 7.585, 21.4, 0.1, 0.04);
  const roll = new THREE.Mesh(new THREE.CylinderGeometry(0.32, 0.32, 19.9, 18), matFor('mech_steel'));
  roll.rotation.z = Math.PI / 2; roll.position.set(0, 9.12, 7.02); roll.castShadow = true; world.add(roll);
  addBox(world, 'mech_dark', 0, 8.76, 7.02, 19.9, 0.1, 0.16);
  // painted bay outline on the floor
  for (const s of [-1, 1]) {
    addBox(world, 'mech_hazard', s * 4.5, 0.02, 0.4, 0.16, 0.025, 7.6);
    addBox(world, 'mech_hazard', 0, 0.02, 0.4 + s * 3.8, 9.16, 0.025, 0.16);
  }
  // mech bay: round service pad with a hazard ring and corner blocks
  const pad = new THREE.Mesh(new THREE.CylinderGeometry(3.3, 3.4, 0.05, 40), matFor('mech_dark'));
  pad.position.set(0, 0.025, 0); pad.receiveShadow = true; world.add(pad);
  const ring = new THREE.Mesh(new THREE.TorusGeometry(3.36, 0.06, 6, 40), matFor('mech_hazard'));
  ring.rotation.x = Math.PI / 2; ring.position.y = 0.06; world.add(ring);
  for (const sx of [-1, 1]) for (const sz of [-1, 1]) addBox(world, 'mech_dark', sx * 4.0, 0, 0.4 + sz * 3.3, 0.5, 0.16, 0.5);
  // component cabinets: Cabinet A left, Cabinet B right (3 shelves x 2 bays each)
  for (const s of [-1, 1]) for (const p of refitCabinetParts(s)) addBox(world, ...p);
  // salvage pallets in front of the bay corners
  for (const s of [-1, 1]) {
    addBox(world, 'mech_frame', s * 5.4, 0, 4.6, 1.7, 0.12, 1.7);
    addBox(world, 'mech_hazard', s * 5.4, 0.12, 4.6, 1.74, 0.03, 1.74);
  }
}

// ---- ring robot: ceiling ring track, trolley, gripper arm and saw arm ----
export function makeRingBot() {
  const root = new THREE.Group(); world.add(root);
  // roof beams and four hanger rods hold the ring track over the bay
  for (const z of [RING.cz - RING.r, RING.cz + RING.r]) addBox(root, 'mech_frame', 0, 9.56, z, 20.8, 0.24, 0.36);
  for (const a of [0, Math.PI / 2, Math.PI, Math.PI * 1.5]) {
    const x = RING.cx + Math.cos(a) * RING.r, z = RING.cz + Math.sin(a) * RING.r;
    const rod = new THREE.Mesh(boxGeo(0.14, 1, 0.14), matFor('mech_steel'));
    rod.position.set(x, (RING.y + 0.1 + 9.56) / 2, z);
    rod.scale.y = 9.56 - RING.y - 0.1;
    rod.castShadow = true;
    root.add(rod);
  }
  // ring track: dark rail with a bright guide strip on top
  const track = new THREE.Mesh(new THREE.TorusGeometry(RING.r, 0.17, 10, 80), matFor('metal_dark'));
  track.rotation.x = Math.PI / 2; track.position.set(RING.cx, RING.y, RING.cz); root.add(track);
  const guide = new THREE.Mesh(new THREE.TorusGeometry(RING.r, 0.055, 8, 80), matFor('screen'));
  guide.rotation.x = Math.PI / 2; guide.position.set(RING.cx, RING.y + 0.18, RING.cz); root.add(guide);
  // trolley: body on the rail, two hanger legs down to the arm shoulders
  const trolley = new THREE.Group(); root.add(trolley);
  addBox(trolley, 'mech_light', 0, 0.36, 0, 1.0, 0.42, 0.9);
  addBox(trolley, 'mech_hazard', 0, 0.47, 0.455, 0.72, 0.16, 0.04);
  addBox(trolley, 'mech_frame', 0, 0.78, 0, 0.54, 0.24, 0.58);
  addBox(trolley, 'screen', 0, 0.52, -0.455, 0.4, 0.12, 0.03);
  for (const s of [-1, 1]) {
    const wheel = new THREE.Mesh(cylGeo(0.12, 0.1, 14), matFor('mech_dark'));
    wheel.rotation.x = Math.PI / 2;
    wheel.position.set(s * 0.34, 0.27, 0);
    trolley.add(wheel);
    addBox(trolley, 'mech_frame', s * RING.shX, -RING.shY, 0, 0.16, RING.shY + 0.34, 0.28);
    addBox(trolley, 'mech_hazard', s * RING.shX, -RING.shY - 0.1, 0, 0.34, 0.26, 0.42);
  }
  const botA = RING.home, c0 = Math.cos(botA), s0 = Math.sin(botA);
  const arms = [-1, 1].map((side) => {
    const upper = new THREE.Mesh(boxGeo(0.2, RING.l1, 0.2), matFor('mech_steel'));
    const fore = new THREE.Mesh(boxGeo(0.15, RING.l2, 0.15), matFor('mech_light'));
    const elbow = new THREE.Mesh(new THREE.SphereGeometry(0.18, 10, 8), matFor('mech_hazard'));
    for (const m of [upper, fore, elbow]) { m.castShadow = true; world.add(m); }
    const head = new THREE.Group(); world.add(head);
    let spin = null;
    if (side < 0) {
      // left arm: gripper claw
      addBox(head, 'mech_dark', 0, -0.14, 0, 0.26, 0.3, 0.26);
      addBox(head, 'mech_steel', -0.16, -0.42, 0, 0.08, 0.32, 0.14);
      addBox(head, 'mech_steel', 0.16, -0.42, 0, 0.08, 0.32, 0.14);
    } else {
      // right arm: saw head with a spinning disc
      addBox(head, 'mech_dark', 0, -0.16, 0, 0.26, 0.32, 0.26);
      spin = new THREE.Group();
      spin.position.set(0, -0.42, 0);
      head.add(spin);
      const disc = new THREE.Mesh(new THREE.CylinderGeometry(0.42, 0.42, 0.07, 20), matFor('metal'));
      disc.rotation.x = Math.PI / 2;
      spin.add(disc);
      addBox(head, 'mech_hazard', 0, -0.2, -0.2, 0.5, 0.08, 0.12);
    }
    return {
      side, upper, fore, elbow, head, spin,
      pos: new THREE.Vector3(RING.cx + c0 * (RING.r - RING.restIn), RING.y - RING.shY - RING.restDrop, RING.cz + s0 * (RING.r - RING.restIn)),
      tip: new THREE.Vector3(), target: null, goal: new THREE.Vector3(),
      hold: null, holdScale: 1, cutting: 0, rest: 1,
      ge: null,
      ik: { ex: 0, ey: 0, ez: 0, ux: 0, uy: 0, uz: 0, vx: 0, vy: 0, vz: 0 },
    };
  });
  return { a: botA, aWant: botA, root, trolley, arms, atSpot: true };
}

export function poseSeg(mesh, ax, ay, az, bx, by, bz) {
  const dx = bx - ax, dy = by - ay, dz = bz - az, len = Math.hypot(dx, dy, dz) || 1;
  mesh.position.set((ax + bx) / 2, (ay + by) / 2, (az + bz) / 2);
  mesh.quaternion.setFromUnitVectors(refitUp, _rvC.set(dx / len, dy / len, dz / len));
}
// send the trolley to the ring angle that points at (x, z)
export function ringAim(b, x, z) { b.aWant = Math.atan2(z - RING.cz, x - RING.cx); }
// set one arm target (side -1 gripper, side +1 saw); null lets the arm hang down
export function ringArm(b, side, target) {
  for (const h of b.arms) if (h.side === side) { h.target = target; if (!target) h.cutting = 0; }
}
// true when the hand point sits inside a cabinet (past its opening line)
export function refitInRack(p) {
  return Math.abs(p.x) > REFIT.holdX && Math.abs(p.z) < REFIT.sideZ + 0.05 &&
    p.y > REFIT.floors[0] - 0.1 && p.y < REFIT.roof + 0.05;
}

// rack solid boxes (both cabinets) for the arm clearance test, built from the same
// part list that builds the cabinet meshes
const REFIT_RACK_BOXES = [];
for (const s of [-1, 1]) {
  for (const [, x, y, z, w, h, d] of refitCabinetParts(s)) {
    REFIT_RACK_BOXES.push({
      x0: x - w / 2, x1: x + w / 2, y0: y, y1: y + h, z0: z - d / 2, z1: z + d / 2,
    });
  }
}
// squared distance from a point to a rack box
function refitBoxD2(x, y, z, b) {
  const ux = x < b.x0 ? b.x0 - x : x > b.x1 ? x - b.x1 : 0;
  const uy = y < b.y0 ? b.y0 - y : y > b.y1 ? y - b.y1 : 0;
  const uz = z < b.z0 ? b.z0 - z : z > b.z1 ? z - b.z1 : 0;
  return ux * ux + uy * uy + uz * uz;
}
// true when the segment a-b comes closer than pad to a rack box (exact distance)
function refitRackHit(ax, ay, az, bx, by, bz, pad) {
  const pad2 = pad * pad, dx = bx - ax, dy = by - ay, dz = bz - az;
  const x0 = Math.min(ax, bx), x1 = Math.max(ax, bx);
  const y0 = Math.min(ay, by), y1 = Math.max(ay, by);
  const z0 = Math.min(az, bz), z1 = Math.max(az, bz);
  for (const b of REFIT_RACK_BOXES) {
    if (b.x0 - pad > x1 || b.x1 + pad < x0 || b.y0 - pad > y1 || b.y1 + pad < y0 ||
        b.z0 - pad > z1 || b.z1 + pad < z0) continue;
    // nearest point on the segment to the box: the distance is convex in t
    let lo = 0, hi = 1;
    for (let i = 0; i < 20; i++) {
      const t1 = lo + (hi - lo) / 3, t2 = hi - (hi - lo) / 3;
      const f1 = refitBoxD2(ax + dx * t1, ay + dy * t1, az + dz * t1, b);
      const f2 = refitBoxD2(ax + dx * t2, ay + dy * t2, az + dz * t2, b);
      if (f1 < f2) hi = t2; else lo = t1;
    }
    const t = (lo + hi) / 2;
    if (refitBoxD2(ax + dx * t, ay + dy * t, az + dz * t, b) <= pad2) return true;
  }
  return false;
}
// Elbow guard: an elbow that would enter a cabinet or leave the room is turned round its
// IK circle (a circle round the shoulder-hand line) to the nearest clear angle, so the
// upper arm, forearm and hand head stay clear of the rack solids (RING.armPad, forePad,
// headPad, sawPad) and the elbow stays in front of or above the racks. The elbow holds
// its last clear angle and eases back to the natural IK pose when that pose is clear.
function ringElbow(sh, ik, headPad, prev, dt) {
  const tx = ik.ex + ik.vx * RING.l2, ty = ik.ey + ik.vy * RING.l2, tz = ik.ez + ik.vz * RING.l2;
  const c = _ringC;
  const dx = tx - sh.x, dy = ty - sh.y, dz = tz - sh.z, d = Math.hypot(dx, dy, dz) || 1;
  const a = (RING.l1 * RING.l1 + d * d - RING.l2 * RING.l2) / (2 * d);
  c.px = sh.x + dx / d * a; c.py = sh.y + dy / d * a; c.pz = sh.z + dz / d * a;
  c.h = Math.max(1e-3, Math.sqrt(Math.max(0, RING.l1 * RING.l1 - a * a)));
  // e1: from the circle centre to the elbow now; e2: a quarter turn round the circle
  const e1x = (ik.ex - c.px) / c.h, e1y = (ik.ey - c.py) / c.h, e1z = (ik.ez - c.pz) / c.h;
  const e2x = dy / d * e1z - dz / d * e1y, e2y = dz / d * e1x - dx / d * e1z, e2z = dx / d * e1y - dy / d * e1x;
  const at = (t) => {
    const co = Math.cos(t) * c.h, si = Math.sin(t) * c.h;
    return [c.px + co * e1x + si * e2x, c.py + co * e1y + si * e2y, c.pz + co * e1z + si * e2z];
  };
  const ok = (t) => {
    const e = at(t);
    // the elbow stays in the room and out of the rack footprint (in front or above is fine)
    if (Math.abs(e[0]) > 10 || e[2] < -4.5 || e[2] > 6.9 || e[1] > 9.2) return false;
    if (Math.abs(e[0]) > RING.zoneX && e[2] > -RING.zoneZ && e[2] < RING.zoneZ && e[1] < RING.zoneY) return false;
    if (refitRackHit(sh.x, sh.y, sh.z, e[0], e[1], e[2], RING.armPad)) return false;
    if (refitRackHit(e[0], e[1], e[2], tx, ty, tz, RING.forePad)) return false;
    // the hand head: the last RING.headLen of the arm, from the tip back
    const vx = (tx - e[0]) / RING.l2, vy = (ty - e[1]) / RING.l2, vz = (tz - e[2]) / RING.l2;
    return !refitRackHit(tx - vx * RING.headLen, ty - vy * RING.headLen, tz - vz * RING.headLen, tx, ty, tz, headPad);
  };
  const set = (t) => {
    const e = at(t);
    ik.ex = e[0]; ik.ey = e[1]; ik.ez = e[2];
    const vx = tx - e[0], vy = ty - e[1], vz = tz - e[2], vl = Math.hypot(vx, vy, vz) || 1;
    ik.vx = vx / vl; ik.vy = vy / vl; ik.vz = vz / vl;
  };
  // held angle: the last guarded elbow, seen from this frame's circle
  let t0 = 0;
  if (prev) {
    const px = prev.x - c.px, py = prev.y - c.py, pz = prev.z - c.pz;
    t0 = Math.atan2(px * e2x + py * e2y + pz * e2z, px * e1x + py * e1y + pz * e1z);
  }
  // natural pose clear: ease back to it from the held angle
  if (ok(0)) {
    const step = RING.elbowEase * dt;
    if (Math.abs(t0) <= step) { set(0); return; }
    const g = t0 - Math.sign(t0) * step;
    if (ok(g)) { set(g); return; }
  }
  // hold the previous angle while it is clear
  if (ok(t0)) { set(t0); return; }
  // turn from the held angle to the nearest clear angle, either way
  let best = null, mn = 1e9, md = 0;
  for (const dd of [1, -1]) {
    let lo = t0;
    for (let k = 1; k <= 128; k++) {
      const t = t0 + dd * k * Math.PI / 128;
      const e = at(t), r = Math.hypot(e[0] - RING.cx, e[2] - RING.cz);
      if (r < mn) { mn = r; md = t; }
      if (ok(t)) {
        let hi = t;
        for (let q = 0; q < 6; q++) { const m = (lo + hi) / 2; if (ok(m)) hi = m; else lo = m; }
        if (best === null || Math.abs(hi - t0) < Math.abs(best - t0)) best = hi;
        break;
      }
      lo = t;
    }
  }
  // no clear angle: sit at the point nearest the ring centre
  set(best === null ? md : best);
}

// aim the trolley at a point and send the gripper arm to it
export function ringGrip(b, pt) {
  ringAim(b, pt.x, pt.z);
  ringArm(b, -1, new THREE.Vector3(pt.x, pt.y, pt.z));
}
export function ringHome(b) {
  b.aWant = RING.home;
  ringArm(b, -1, null);
  ringArm(b, 1, null);
}
export function stepRing(b, dt) {
  // swing the trolley around the ring track
  let da = b.aWant - b.a;
  while (da > Math.PI) da -= Math.PI * 2;
  while (da < -Math.PI) da += Math.PI * 2;
  b.a += Math.max(-RING.turn * dt, Math.min(RING.turn * dt, da));
  b.atSpot = Math.abs(da) < 0.02;
  const ca = Math.cos(b.a), sa = Math.sin(b.a);
  const cxp = RING.cx + ca * RING.r, czp = RING.cz + sa * RING.r;
  b.trolley.position.set(cxp, RING.y, czp);
  b.trolley.rotation.y = Math.PI / 2 - b.a;
  const tgx = -sa, tgz = ca;
  for (const h of b.arms) {
    const s = h.side;
    _bv1.set(cxp + tgx * RING.shX * s, RING.y - RING.shY, czp + tgz * RING.shX * s);
    // rest pose: the hand tucks in and up, the elbow swings along the ring track
    const rw = (h.target ? 0 : 1) - h.rest;
    h.rest += Math.abs(rw) <= dt * RING.restEase ? rw : Math.sign(rw) * dt * RING.restEase;
    // hand goal: a rack bay is entered and left in line with its opening
    const t = h.target, p = h.pos;
    if (t && Math.abs(t.x) > REFIT.bayMinX && Math.abs(t.z) < REFIT.sideZ + 0.6) {
      const line = Math.abs(p.x) >= REFIT.holdX - 0.01 && Math.abs(p.y - t.y) < 0.12 && Math.abs(p.z - t.z) < 0.12;
      _bv2.set(line ? t.x : Math.sign(t.x) * REFIT.holdX, t.y, t.z);
    } else if (refitInRack(p)) _bv2.set(Math.sign(p.x) * REFIT.holdX, p.y, p.z);
    else if (t) _bv2.copy(t);
    else _bv2.set(_bv1.x - ca * RING.restIn, _bv1.y - RING.restDrop, _bv1.z - sa * RING.restIn);
    // keep the reach inside the arm length
    const rx = _bv2.x - _bv1.x, ry = _bv2.y - _bv1.y, rz = _bv2.z - _bv1.z;
    const rd = Math.hypot(rx, ry, rz), rMax = (RING.l1 + RING.l2) * 0.985;
    if (rd > rMax) _bv2.set(_bv1.x + rx / rd * rMax, _bv1.y + ry / rd * rMax, _bv1.z + rz / rd * rMax);
    h.goal.copy(_bv2);
    const hx = _bv2.x - h.pos.x, hy = _bv2.y - h.pos.y, hz = _bv2.z - h.pos.z;
    const hd = Math.hypot(hx, hy, hz), hs = RING.handSpeed * dt;
    if (hd <= hs || hd < 1e-6) h.pos.copy(_bv2);
    else h.pos.set(h.pos.x + hx / hd * hs, h.pos.y + hy / hd * hs, h.pos.z + hz / hd * hs);
    const rr = h.rest;
    twoBone(_bv1.x, _bv1.y, _bv1.z, h.pos.x, h.pos.y, h.pos.z, RING.l1, RING.l2,
      ca * 0.9 * (1 - rr) + tgx * s * rr, 0.5 * (1 - rr) + 0.3 * rr, sa * 0.9 * (1 - rr) + tgz * s * rr, h.ik);
    ringElbow(_bv1, h.ik, s > 0 ? RING.sawPad : RING.headPad, h.ge, dt);
    if (h.ge) h.ge.set(h.ik.ex, h.ik.ey, h.ik.ez);
    else h.ge = new THREE.Vector3(h.ik.ex, h.ik.ey, h.ik.ez);
    const ik = h.ik, ex = ik.ex, ey = ik.ey, ez = ik.ez;
    const tx = ex + ik.vx * RING.l2, ty = ey + ik.vy * RING.l2, tz = ez + ik.vz * RING.l2;
    h.tip.set(tx, ty, tz);
    poseSeg(h.upper, _bv1.x, _bv1.y, _bv1.z, ex, ey, ez);
    poseSeg(h.fore, ex, ey, ez, tx, ty, tz);
    h.elbow.position.set(ex, ey, ez);
    h.head.position.set(tx, ty, tz);
    h.head.quaternion.setFromUnitVectors(refitUp, _bv3.set(ik.vx, ik.vy, ik.vz));
    if (h.spin) h.spin.rotation.z += h.cutting > 0 ? dt * 30 : 0;
    if (h.hold) {
      const dd = 1 - h.holdScale;
      h.holdScale += Math.abs(dd) <= dt * 2.4 ? dd : Math.sign(dd) * dt * 2.4;
      h.hold.group.scale.setScalar(h.holdScale);
      h.hold.group.position.set(
        tx - h.hold.center.x * h.holdScale,
        ty - h.hold.center.y * h.holdScale,
        tz - h.hold.center.z * h.holdScale,
      );
    }
  }
}
// the arm has arrived when the tip sits on the point, or the point is out of reach
// and the trolley is in place with the tip at the closest point it can reach
export function handAt(h, x, y, z, b) {
  if (!h.target) return false;
  if (Math.abs(h.tip.x - x) + Math.abs(h.tip.y - y) + Math.abs(h.tip.z - z) < 0.16) return true;
  if (!b || !b.atSpot) return false;
  return Math.abs(h.goal.x - x) + Math.abs(h.goal.y - y) + Math.abs(h.goal.z - z) > 0.15 &&
    Math.abs(h.tip.x - h.goal.x) + Math.abs(h.tip.y - h.goal.y) + Math.abs(h.tip.z - h.goal.z) < 0.16;
}

// ---- sparks for cut and weld ----
export function refitSparks(x, y, z, dt, rate) {
  const r = refit; if (!r) return;
  const n = Math.max(1, Math.min(6, Math.round(rate * dt * 2.5)));
  for (let i = 0; i < n; i++) {
    const mesh = new THREE.Mesh(refitSparkGeo, new THREE.MeshBasicMaterial({
      color: '#ffd27a', transparent: true, opacity: 1, blending: THREE.AdditiveBlending, depthWrite: false,
    }));
    mesh.position.set(x + (Math.random() - 0.5) * 0.6, y + (Math.random() - 0.5) * 0.6, z + (Math.random() - 0.5) * 0.6);
    mesh.scale.setScalar(0.7 + Math.random());
    world.add(mesh);
    r.sparks.push({ mesh, t: 0, vx: (Math.random() - 0.5) * 5, vy: Math.random() * 4 + 0.5, vz: (Math.random() - 0.5) * 5 });
  }
}
export function updateRefitSparks(dt) {
  const r = refit; if (!r) return;
  r.sparks = r.sparks.filter((sp) => {
    sp.t += dt;
    if (sp.t > 0.6) { world.remove(sp.mesh); sp.mesh.material.dispose(); return false; }
    sp.mesh.position.x += sp.vx * dt; sp.mesh.position.y += sp.vy * dt; sp.mesh.position.z += sp.vz * dt;
    sp.vy -= 9 * dt;
    sp.mesh.material.opacity = 1 - sp.t / 0.6;
    return true;
  });
}

// ---- mech and rack contents ----
function refitBuildMech() {
  const r = refit;
  for (const c of [...r.root.children]) r.root.remove(c);
  r.slots = {};
  r.clickRoots = [];
  for (const s of MECH_SLOTS) {
    const id = refitSlotId(r.spec, s.key);
    if (!id || !KIT[id]) continue;
    const viz = refitPartViz(id, refitLift(r.spec, s.key));
    viz.group.userData.refit = { kind: 'slot', slotKey: s.key };
    r.root.add(viz.group);
    refitPrepGlow(viz.group);
    r.slots[s.key] = { id, viz, slotKey: s.key };
  }
  for (const s of Object.values(r.slots)) r.clickRoots.push(s.viz.group);
  for (const it of r.shelfItems.values()) r.clickRoots.push(it.viz.group);
  r.dirty = true;
  if (changed) changed('mech');
}

function refitPlaceOnBay(viz, bay, scale) {
  viz.group.scale.setScalar(scale);
  viz.group.position.set(bay.x - viz.center.x * scale, bay.y - viz.center.y * scale, bay.z - viz.center.z * scale);
  world.add(viz.group);
}

// glowing marks on the shelf bays that hold the parts of the current rack page
function refitBayHighlight(r, ids) {
  for (const m of r.hiEls) r.hiGroup.remove(m);
  r.hiEls = [];
  if (!r.hiMat) return;
  const add = (x, y, z, w, h, d) => {
    const m = new THREE.Mesh(boxGeo(w, h, d), r.hiMat);
    m.position.set(x, y + h / 2, z);
    r.hiGroup.add(m); r.hiEls.push(m);
  };
  ids.forEach((id, i) => {
    const bay = r.bays[i]; if (!bay) return;
    const dir = Math.sign(bay.x), fl = bay.y, zc = bay.z;
    add(dir * 8.84, fl + 0.006, zc, 2.56, 0.012, 2.84);    // plate on the shelf floor
    add(dir * 7.285, fl - 0.15, zc, 0.03, 0.17, 2.84);     // bar on the front hazard lip
    add(dir * 10.125, fl + 0.04, zc, 0.02, 1.92, 2.84);    // glow on the back panel
  });
}

export function refitClearShelf() {
  const r = refit;
  refitBayHighlight(r, []);
  for (const it of r.shelfItems.values()) {
    if (it.viz.group.parent) it.viz.group.parent.remove(it.viz.group);
  }
  r.shelfItems = new Map();
  r.bayItems = {};
  r.clickRoots = Object.values(r.slots).map((s) => s.viz.group);
}

export function refitSetShelf(group, page = 0) {
  const r = refit;
  if (!r || r.job) return;
  refitClearShelf();
  const ids = refitGroupIds(group);
  const pages = Math.max(1, Math.ceil(ids.length / REFIT.perPage));
  const pageN = ((page % pages) + pages) % pages;
  r.group = group;
  r.page = pageN;
  r.pages = pages;
  r.dirty = true;
  const slice = ids.slice(r.page * REFIT.perPage, r.page * REFIT.perPage + REFIT.perPage);
  slice.forEach((id, i) => {
    const bay = r.bays[i];
    const viz = refitPartViz(id, 0);
    viz.group.userData.refit = { kind: 'shelf', id, group: KIT[id].group };
    const s = refitBayScale(viz.size);
    refitPlaceOnBay(viz, bay, s);
    const entry = { id, viz, bayIndex: i, scale: s };
    r.shelfItems.set(id, entry);
    r.bayItems[i] = entry;
  });
  refitBayHighlight(r, slice);
  r.clickRoots = [...Object.values(r.slots).map((s) => s.viz.group), ...[...r.shelfItems.values()].map((it) => it.viz.group)];
  r.dirty = true;
  if (changed) changed('shelf');
}

// ---- swap job: saw the old part off (it falls), fetch the new part, weld it on, then pick the old part up ----
// target point of a new part on the mech: its build centre lifted to mount height
function refitMount(r, slotKey, viz) {
  const c = viz.center, lift = refitLift(r.spec, slotKey);
  return new THREE.Vector3(c.x, c.y + lift, c.z);
}
// point where the gripper takes a part that fell to the floor
function refitFloorPick(viz) {
  return new THREE.Vector3(viz.center.x, RING.floorY + viz.size.y / 2 + 0.12, viz.center.z);
}

export function startRefit(slotKey, newId) {
  const r = refit;
  if (!r || r.job) return false;
  const old = r.slots[slotKey] || null;
  const oldId = old ? old.id : null;
  if (newId && newId === oldId) return false;
  if (!old && !newId) return false;
  const item = newId ? r.shelfItems.get(newId) : null;
  if (newId && !item) return false;
  const b = r.bot, bay = item ? r.bays[item.bayIndex] : null;
  const job = {
    slotKey, newId: newId || null, oldId, bay, salvage: null,
    oldViz: old ? old.viz : null, newViz: item ? item.viz : null,
    phase: 'cut', t: 0, weld: 0, fall: null,
  };
  if (!newId) {
    // cut off only: park the part on the pallet on its side of the bay
    job.salvage = { x: old.viz.center.x >= 0 ? 5.4 : -5.4, y: 1.0, z: 4.6 };
  }
  ringArm(b, -1, null);
  ringArm(b, 1, null);
  if (old) {
    // saw the old part off first; it falls to the floor
    const c = old.viz.center;
    ringAim(b, c.x, c.z);
    ringArm(b, 1, c.clone());
  } else {
    // the mount is empty: take the new part from its bay and weld it on
    job.phase = 'fetch';
    ringGrip(b, bay);
  }
  r.job = job;
  r.dirty = true;
  if (changed) changed('job');
  return true;
}

export function stepRefitJob(dt) {
  const r = refit; if (!r || !r.job) return;
  const j = r.job, b = r.bot;
  const [hl, hr] = b.arms;
  const oldV = j.oldViz, newV = j.newViz;
  const finish = () => { ringHome(b); r.job = null; if (changed) changed('done'); };
  const phaseBefore = j.phase;

  if (j.phase === 'fetch') {
    const bay = j.bay;
    if (!handAt(hl, bay.x, bay.y, bay.z, b)) return;
    const item = r.shelfItems.get(j.newId);
    if (item) r.shelfItems.delete(j.newId);
    hl.hold = newV; hl.holdScale = item ? item.scale : 1;
    delete r.bayItems[bay.index];
    r.clickRoots = Object.values(r.slots).map((s) => s.viz.group);
    // carry the new part to its mount and weld it on
    ringGrip(b, refitMount(r, j.slotKey, newV));
    j.phase = 'install'; j.weld = 0;
    r.dirty = true;
  } else if (j.phase === 'cut') {
    const c = oldV.center;
    if (!handAt(hr, c.x, c.y, c.z, b)) return;
    j.t += dt;
    hr.cutting = 1;
    refitSparks(c.x, c.y, c.z, dt, 30);
    if (j.t < 0.8) return;
    j.t = 0;
    ringArm(b, 1, null);
    // the part is loose: it drops to the floor
    r.root.remove(oldV.group);
    world.add(oldV.group);
    j.fall = { y: 0, vy: 0, rest: RING.floorY - (c.y - oldV.size.y / 2) };
    refitSetSlot(r.spec, j.slotKey, null);
    delete r.slots[j.slotKey];
    refitSparks(c.x, c.y, c.z, dt, 70);
    j.phase = 'fall';
    r.dirty = true;
  } else if (j.phase === 'fall') {
    const f = j.fall;
    f.vy -= RING.g * dt;
    f.y = Math.max(f.rest, f.y + f.vy * dt);
    oldV.group.position.y = f.y;
    if (f.y > f.rest) return;
    refitSparks(oldV.center.x, RING.floorY + 0.25, oldV.center.z, dt, 34);
    if (j.newId) ringGrip(b, j.bay); else ringGrip(b, refitFloorPick(oldV));
    j.phase = j.newId ? 'fetch' : 'pick';
    r.dirty = true;
  } else if (j.phase === 'install') {
    const t = refitMount(r, j.slotKey, newV);
    if (!handAt(hl, t.x, t.y, t.z, b)) return;
    j.weld += dt;
    refitSparks(t.x, t.y, t.z, dt, 36);
    if (j.weld < 0.6) return;
    hl.hold = null;
    if (newV.group.parent) newV.group.parent.remove(newV.group);
    refitSetSlot(r.spec, j.slotKey, j.newId);
    refitBuildMech();
    if (!j.oldViz) { finish(); return; }
    // go back for the fallen old part
    ringGrip(b, refitFloorPick(j.oldViz));
    j.phase = 'pick';
  } else if (j.phase === 'pick') {
    const fp = refitFloorPick(oldV);
    if (!handAt(hl, fp.x, fp.y, fp.z, b)) return;
    hl.hold = oldV; hl.holdScale = 1;
    ringGrip(b, j.bay || j.salvage);
    j.phase = 'park';
    r.dirty = true;
  } else if (j.phase === 'park') {
    const pt = j.bay || j.salvage;
    if (!handAt(hl, pt.x, pt.y, pt.z, b)) return;
    const sc = j.bay ? refitBayScale(oldV.size) : 0.8;
    refitPlaceOnBay(oldV, pt, sc);
    if (j.bay) r.bayItems[pt.index] = { id: j.oldId, viz: oldV, scale: sc };
    hl.hold = null;
    finish();
  }
  if (j.phase !== phaseBefore && changed) changed('phase');
}

// ---- glow on the hovered mech part ----
const REFIT_GLOW = new THREE.Color('#ff8a1c');
// give each mech part its own material copies so a hover glow does not touch other parts
function refitPrepGlow(group) {
  group.traverse((o) => {
    if (!o.isMesh || !o.material || !o.material.emissive || !o.material.emissive.isColor) return;
    const m = o.material.clone();
    m.userData.glowBase = { emissive: o.material.emissive.clone(), intensity: o.material.emissiveIntensity ?? 1 };
    o.userData.glowMat = m;
    o.material = m;
  });
}
// orange flashes that fade in and out on the hovered part
function updateRefitGlow(dt) {
  const r = refit; if (!r) return;
  const now = performance.now() / 1000;
  for (const s of Object.values(r.slots)) {
    const want = !r.job && r.hover === s.slotKey ? 1 : 0;
    const t0 = s.glowT || 0;
    if (t0 === 0 && want === 0) continue;
    const t = t0 + Math.max(-dt * 7, Math.min(dt * 7, want - t0));
    s.glowT = t;
    let i = 0;
    s.viz.group.traverse((o) => {
      const m = o.isMesh && o.userData.glowMat;
      const b = m && m.userData.glowBase;
      if (!b) return;
      if (t <= 0) {
        m.emissive.copy(b.emissive);
        m.emissiveIntensity = b.intensity;
      } else {
        const pulse = 0.45 + 0.55 * (0.5 + 0.5 * Math.sin(now * 5.6 + i * 0.9));
        const shimmer = 0.8 + 0.2 * Math.sin(now * 29 + i * 2.3);
        m.emissive.copy(b.emissive).lerp(REFIT_GLOW, Math.min(1, t * 1.15));
        m.emissiveIntensity = b.intensity + t * 1.7 * pulse * shimmer;
      }
      i++;
    });
  }
}

// ---- 3D picking (shelf parts and mech parts) ----
const pickRay = new THREE.Raycaster();
function refitInfoOf(object) {
  let o = object, info = null;
  while (o && !info) { info = o.userData && o.userData.refit; o = o.parent; }
  return info;
}
// hover over the mech: returns the slot key of the part under the cursor (or null)
export function hoverAt(ndc, camera) {
  const r = refit; if (!r) return null;
  let key = null;
  if (!r.job) {
    pickRay.setFromCamera(ndc, camera);
    const roots = Object.values(r.slots).map((s) => s.viz.group);
    for (const h of pickRay.intersectObjects(roots, true)) {
      const info = refitInfoOf(h.object);
      if (info && info.kind === 'slot') { key = info.slotKey; break; }
    }
  }
  r.hover = key;
  return key;
}
export function clearHover() { if (refit) refit.hover = null; }
// click in the bay: a shelf part starts a swap into its slot group, a mech part is cut off
export function clickAt(ndc, camera) {
  const r = refit; if (!r || r.job) return false;
  pickRay.setFromCamera(ndc, camera);
  for (const h of pickRay.intersectObjects(r.clickRoots, true)) {
    const info = refitInfoOf(h.object);
    if (!info) continue;
    if (info.kind === 'shelf') {
      const key = SLOT_BY_GROUP[info.group];
      if (key) startRefit(key, info.id);
    } else if (info.kind === 'slot') {
      startRefit(info.slotKey, null);
    }
    return true;
  }
  return false;
}

// ---- bay setup / reset ----
// Create (or rebuild) the whole bay in `worldGroup` for a spec. `onChange(kind)` is called
// on state changes ('mech', 'shelf', 'job', 'phase', 'done').
export function initBay(worldGroup, spec, onChange = null) {
  changed = onChange;
  world = worldGroup;
  for (const c of [...world.children]) world.remove(c);
  refit = {
    spec: JSON.parse(JSON.stringify(spec)),
    root: new THREE.Group(), bays: refitBays(),
    shelfItems: new Map(), bayItems: {}, slots: {}, clickRoots: [],
    bot: null, sparks: [], job: null, hover: null, dirty: true,
    group: 'handWeapon', page: 0, pages: 1, flash: null,
    hiGroup: new THREE.Group(), hiEls: [], hiT: 0,
    hiMat: new THREE.MeshBasicMaterial({ color: '#ffb347', transparent: true, opacity: 0.4, depthWrite: false }),
  };
  world.add(refit.root);
  world.add(refit.hiGroup);
  buildRefitRoom();
  refit.bot = makeRingBot();
  refitBuildMech();
  refitSetShelf('handWeapon', 0);
  return refit;
}

export function getRefit() { return refit; }

// load a new spec on the mech (no job running)
export function loadSpec(spec) {
  const r = refit; if (!r || r.job) return false;
  r.spec = JSON.parse(JSON.stringify(spec));
  refitBuildMech();
  refitSetShelf(r.group, r.page);
  return true;
}

// cut the mech part of the current rack group off to the salvage pallet
export function cutCurrentGroup() {
  const r = refit; if (!r || r.job) return false;
  const key = SLOT_BY_GROUP[r.group];
  if (!key || !refitSlotId(r.spec, key)) return false;
  return startRefit(key, null);
}

// per-frame update: ring robot, job, sparks, glow, bay highlight pulse
export function updateBay(dt) {
  const r = refit; if (!r) return;
  stepRing(r.bot, dt);
  stepRefitJob(dt);
  updateRefitSparks(dt);
  updateRefitGlow(dt);
  if (r.hiMat) { r.hiT += dt; r.hiMat.opacity = 0.3 + 0.16 * (0.5 + 0.5 * Math.sin(r.hiT * 3.4)); }
}

// debug readout (same shape as the kit page hook)
export function refitState() {
  const r = refit; if (!r) return null;
  return {
    group: r.group, page: r.page, pages: r.pages,
    spec: JSON.parse(JSON.stringify(r.spec)),
    slots: Object.fromEntries(Object.entries(r.slots).map(([k, v]) => [k, v.id])),
    shelf: [...r.shelfItems.keys()],
    job: r.job && { phase: r.job.phase, t: r.job.t, weld: r.job.weld, newId: r.job.newId, oldId: r.job.oldId },
    hover: r.hover,
    bot: { a: +r.bot.a.toFixed(3), aWant: +r.bot.aWant.toFixed(3), atSpot: r.bot.atSpot,
      trolley: [r.bot.trolley.position.x, r.bot.trolley.position.y, r.bot.trolley.position.z] },
    arms: r.bot.arms.map((h) => ({ side: h.side, tip: [h.tip.x, h.tip.y, h.tip.z], elbow: [h.ik.ex, h.ik.ey, h.ik.ez],
      target: h.target ? [h.target.x, h.target.y, h.target.z] : null, hold: h.hold ? h.hold.id : null, cutting: h.cutting, rest: +h.rest.toFixed(2) })),
    sparks: r.sparks.length,
    hi: r.hiEls ? r.hiEls.length : 0,
  };
}

export { KIT, KIT_GROUPS, assembleMech };
