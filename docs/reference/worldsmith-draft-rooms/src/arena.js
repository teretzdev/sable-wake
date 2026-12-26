import * as THREE from "three";
import { RING, NORTH_DOOR, SECTIONS, portalOf } from "./plan.js";
import { seeded } from "./textures.js";
import { randomPaint } from "./carBale.js";
import { box, tube, strut, addMerged } from "./parts.js";

/**
 * The bowl: a sunken sand pit ringed by ten tiers of welded benches, a scrap
 * barrier, four floodlight masts and a chalk odds tower. Every block and frame
 * is merged by material, so the whole ring costs about a dozen draw calls.
 *
 * Local space has its origin at the middle of the pit at pad height; the caller
 * puts the group at (RING.x, baseY, RING.z).
 */

const TAU = Math.PI * 2;
const rad = (deg) => (deg * Math.PI) / 180;

const PIT_FLOOR = -3.1;
const TOP = 0.35;
const TIERS = 10;
const RISE = (TOP - PIT_FLOOR) / TIERS;
const TREAD = (RING.rTier - RING.rPit) / TIERS;

/** The four aisles break the seating into blocks. */
const AISLES = [rad(38), rad(128), rad(218), rad(308)];
const AISLE_HALF = rad(7.5);

/** Territory doors in the barrier, plus the gate avenue. */
const DOOR_ANGLES = SECTIONS.map((s) => portalOf(s).angle).concat([NORTH_DOOR.angle]);

function nearAisle(a) {
  return AISLES.some((b) => Math.abs(Math.atan2(Math.sin(a - b), Math.cos(a - b))) < AISLE_HALF);
}

function nearDoor(a, half) {
  return DOOR_ANGLES.some((b) => Math.abs(Math.atan2(Math.sin(a - b), Math.cos(a - b))) < half);
}

/** Seat a ring of boxes between two radii, at one height. */
function ringBoxes(geoms, r0, r1, y0, y1, { skip, step = 1.6, jitter = 0 } = {}) {
  const rMid = (r0 + r1) / 2;
  const n = Math.max(16, Math.round((TAU * rMid) / step));
  const a0 = TAU / n;
  const len = 2 * rMid * Math.sin(a0 / 2) * 1.02;
  for (let i = 0; i < n; i++) {
    const a = i * a0;
    if (skip && skip(a)) continue;
    const j = (Math.sin(i * 12.9898) * 43758.5453) % 1;
    geoms.push(
      box(len, y1 - y0, r1 - r0, Math.cos(a) * rMid, (y0 + y1) / 2, Math.sin(a) * rMid,
        -a + Math.PI / 2, 0, jitter * (j - 0.5)),
    );
  }
}

export function buildArena(root, mats, { field, motion, baseY = 0 } = {}) {
  const rnd = seeded(9041);
  const grp = new THREE.Group();
  grp.name = "scrapring";
  grp.position.set(RING.x, baseY, RING.z);
  root.add(grp);

  const steel = [];
  const scrap = [];
  const wood = [];
  const board = [];
  const cloth = [];
  const canvas = [];
  const lamp = [];
  const tire = [];
  const drum = [];
  const dirt = [];
  const paint = [];

  /* ----------------------------------------------------------- pit floor */
  const pit = new THREE.CylinderGeometry(RING.rPit - 0.02, RING.rPit - 0.02, 0.3, 64);
  pit.translate(0, PIT_FLOOR - 0.15, 0);
  dirt.push(pit);

  // a chalked ring, the centre mark and old scars in the sand
  const chalk = new THREE.TorusGeometry(2.35, 0.055, 6, 64);
  chalk.rotateX(-Math.PI / 2);
  chalk.translate(0, PIT_FLOOR + 0.05, 0);
  board.push(chalk);
  for (const r of [4.6, 5.6]) {
    const ring = new THREE.TorusGeometry(r, 0.035, 5, 72);
    ring.rotateX(-Math.PI / 2);
    ring.translate(0, PIT_FLOOR + 0.045, 0);
    board.push(ring);
  }
  board.push(box(1.5, 0.02, 0.16, 0, PIT_FLOOR + 0.05, -0.8, rad(12)));
  board.push(box(1.1, 0.02, 0.16, -0.3, PIT_FLOOR + 0.05, 0.9, rad(-24)));
  for (let i = 0; i < 14; i++) {
    const a = rnd() * TAU;
    const r = 0.6 + rnd() * 4.6;
    board.push(
      box(0.4 + rnd() * 1.6, 0.015, 0.09 + rnd() * 0.1,
        Math.cos(a) * r, PIT_FLOOR + 0.04, Math.sin(a) * r, a, 0, 0),
    );
  }
  // drain grate
  for (let i = -2; i <= 2; i++) {
    steel.push(box(1.5, 0.09, 0.1, i * 0.3, PIT_FLOOR + 0.05, 5.2, 0));
  }
  steel.push(box(1.8, 0.12, 1.6, 0, PIT_FLOOR + 0.02, 5.2));

  /* --------------------------------------------------------- the tiers */
  for (let i = 0; i < TIERS; i++) {
    const r0 = RING.rPit + i * TREAD + 0.01;
    const r1 = r0 + TREAD;
    const yTop = PIT_FLOOR + (i + 1) * RISE;
    const isBottom = i === 0;

    // welded substructure block, solid to the ground so no gap shows
    ringBoxes(i < 3 ? scrap : steel, r0, r1, PIT_FLOOR - 0.4, yTop - 0.02, {
      step: 1.35,
      skip: (a) => nearAisle(a) || (i < 4 && nearDoor(a, rad(11))),
      jitter: isBottom ? 0.5 : 2.2,
    });

    // bench planks on the tread, facing the pit
    const rSeat = r0 + TREAD * 0.58;
    const n = Math.max(18, Math.round((TAU * rSeat) / 1.55));
    const step = TAU / n;
    const plank = 2 * rSeat * Math.sin(step / 2) * 0.94;
    for (let k = 0; k < n; k++) {
      const a = k * step;
      if (nearAisle(a)) continue;
      if (i < 4 && nearDoor(a, rad(11))) continue;
      wood.push(box(plank, 0.07, 0.44, Math.cos(a) * rSeat, yTop + 0.05, Math.sin(a) * rSeat,
        -a + Math.PI / 2, 0, (rnd() - 0.5) * 0.02));
      // front lip of the bench
      wood.push(box(plank, 0.16, 0.05, Math.cos(a) * (rSeat - 0.2), yTop - 0.03, Math.sin(a) * (rSeat - 0.2),
        -a + Math.PI / 2));
      if (k % 3 === 0) {
        steel.push(box(0.09, 0.42, 0.09, Math.cos(a) * (rSeat - 0.16), yTop - 0.21,
          Math.sin(a) * (rSeat - 0.16)));
        steel.push(box(0.07, 0.5, 0.07, Math.cos(a) * (rSeat + 0.14), yTop - 0.26,
          Math.sin(a) * (rSeat + 0.14), 0, 0, rad(12)));
      }
    }

    // handrails down each aisle, one bay at a time
    for (const a of AISLES) {
      const half = AISLE_HALF;
      for (const side of [-1, 1]) {
        const aa = a + side * half;
        steel.push(box(0.06, RISE + 0.9, 0.06, Math.cos(aa) * (r0 + 0.05), yTop + 0.5,
          Math.sin(aa) * (r0 + 0.05)));
      }
    }
  }

  // rim coping and a rail on the top edge
  ringBoxes(steel, RING.rTier, RING.rTier + 0.34, TOP + 0.02, TOP + 0.12, { step: 1.2 });
  ringBoxes(steel, RING.rTier + 0.26, RING.rTier + 0.3, TOP + 0.12, TOP + 1.02, { step: 2.4 });
  ringBoxes(steel, RING.rTier + 0.04, RING.rTier + 0.5, TOP + 1.0, TOP + 1.08, { step: 1.2 });

  // pit wall skin: corrugated plates behind the bottom tier
  ringBoxes(scrap, RING.rPit - 0.06, RING.rPit + 0.04, PIT_FLOOR - 0.2, PIT_FLOOR + 0.38, {
    step: 1.0,
    skip: (a) => nearDoor(a, rad(13)),
    jitter: 1.4,
  });

  /* ------------------------------------------------------ champion gate */
  const ga = NORTH_DOOR.angle;
  const gx = Math.cos(ga) * (RING.rPit - 0.12);
  const gz = Math.sin(ga) * (RING.rPit - 0.12);
  const gyaw = -ga + Math.PI / 2;
  const gw = 3.3;
  const gh = 2.4;

  // frame round the mouth
  for (const side of [-1, 1]) {
    steel.push(box(0.26, gh + 0.2, 0.3, gx - Math.sin(ga) * side * (gw / 2), PIT_FLOOR + gh / 2, gz + Math.cos(ga) * side * (gw / 2), gyaw));
  }
  steel.push(box(0.3, gh + 0.1, gw + 0.3, gx, PIT_FLOOR + gh, gz, gyaw));
  // dark passage behind the gate
  const recess = box(0.5, gh, gw, gx + Math.cos(ga) * 0.45, PIT_FLOOR + gh / 2, gz + Math.sin(ga) * 0.45, gyaw);
  scrap.push(recess);

  // portcullis: upright bars, a cross beam and teeth along the bottom
  for (let i = -3; i <= 3; i++) {
    const off = (i / 3.4) * gw;
    steel.push(box(0.09, gh - 0.25, 0.09, gx - Math.sin(ga) * off, PIT_FLOOR + (gh - 0.25) / 2, gz + Math.cos(ga) * off, gyaw));
    if (i % 2 === 0) {
      steel.push(box(0.05, 0.30, 0.09, gx - Math.sin(ga) * off, PIT_FLOOR + 0.1, gz + Math.cos(ga) * off, gyaw, rad(45)));
    }
  }
  for (const y of [0.55, 1.25, 1.95]) {
    steel.push(box(0.07, 0.12, gw, gx, PIT_FLOOR + y, gz, gyaw));
  }
  // lift chains and a counterweight block above the gate
  for (const side of [-1, 1]) {
    steel.push(box(0.05, 0.85, 0.05, gx - Math.sin(ga) * side * (gw / 2 - 0.1), PIT_FLOOR + gh + 0.4, gz + Math.cos(ga) * side * (gw / 2 - 0.1)));
  }
  scrap.push(box(0.5, 0.4, 0.7, gx + Math.cos(ga) * 0.3, PIT_FLOOR + gh + 0.55, gz + Math.sin(ga) * 0.3, gyaw));

  // banners either side of the mouth
  for (const side of [-1, 1]) {
    const ang = ga - side * rad(16);
    const r = RING.rPit - 0.05;
    const bx = Math.cos(ang) * r;
    const bz = Math.sin(ang) * r;
    canvas.push(box(0.04, 1.55, 0.85, bx, PIT_FLOOR + 1.55, bz, -ang + Math.PI / 2, 0, (rnd() - 0.5) * 0.05));
    cloth.push(box(0.05, 0.2, 0.95, bx, PIT_FLOOR + 2.36, bz, -ang + Math.PI / 2));
  }
  // gate lamp
  lamp.push(box(0.16, 0.16, 0.16, gx - Math.cos(ga) * 0.35, PIT_FLOOR + gh + 0.05, gz - Math.sin(ga) * 0.35));
  steel.push(box(0.06, 0.5, 0.06, gx - Math.cos(ga) * 0.35, PIT_FLOOR + gh + 0.32, gz - Math.sin(ga) * 0.35));

  /* ------------------------------------------------------ barrier fence */
  const RF = RING.rFence;
  const posts = Math.round((TAU * RF) / 2.1);
  for (let i = 0; i < posts; i++) {
    const a = (i / posts) * TAU;
    if (nearDoor(a, rad(4.2))) continue;
    const x = Math.cos(a) * RF;
    const z = Math.sin(a) * RF;
    steel.push(box(0.12, 1.5, 0.12, x, TOP + 0.75, z, -a));
    if (i % 5 === 0) {
      const t = new THREE.TorusGeometry(0.4, 0.13, 6, 14);
      t.rotateX(Math.PI / 2);
      t.translate(x, TOP + 0.95, z);
      tire.push(t);
    }
  }
  // rails, broken at every doorway
  const railN = posts * 2;
  for (let i = 0; i < railN; i++) {
    const a = (i / railN) * TAU;
    if (nearDoor(a, rad(4.6))) continue;
    const half = Math.PI / railN;
    const len = 2 * RF * Math.sin(half) * 1.02;
    for (const y of [0.82, 1.34]) {
      steel.push(box(len, 0.08, 0.08, Math.cos(a) * RF, TOP + y, Math.sin(a) * RF, -a + Math.PI / 2));
    }
  }
  // gate frames where each territory walks in
  for (const a of DOOR_ANGLES) {
    for (const side of [-1, 1]) {
      const aa = a + side * rad(4.2);
      steel.push(box(0.18, 2.3, 0.18, Math.cos(aa) * RF, TOP + 1.15, Math.sin(aa) * RF, -aa));
    }
    steel.push(box(0.16, 0.22, 2.6, Math.cos(a) * RF, TOP + 2.34, Math.sin(a) * RF, -a + Math.PI / 2));
    lamp.push(box(0.22, 0.12, 0.22, Math.cos(a) * (RF - 0.2), TOP + 2.12, Math.sin(a) * (RF - 0.2)));
  }

  /* ------------------------------------------------------- floodlight masts */
  const masts = [rad(42), rad(132), rad(222), rad(312)];
  for (const a of masts) {
    const r = 12.9;
    const x = Math.cos(a) * r;
    const z = Math.sin(a) * r;
    const H = 8.4;
    for (const [sx, sz] of [[-1, -1], [1, -1], [-1, 1], [1, 1]]) {
      const foot = new THREE.Vector3(
        x + Math.cos(a + Math.PI / 4) * sx * 0.55 + Math.cos(a - Math.PI / 4) * sz * 0.55,
        TOP,
        z + Math.sin(a + Math.PI / 4) * sx * 0.55 + Math.sin(a - Math.PI / 4) * sz * 0.55,
      );
      const top = new THREE.Vector3(x + Math.cos(a) * 0.36, TOP + H, z + Math.sin(a) * 0.36);
      steel.push(strut(foot, top, 0.13, 0.13));
    }
    for (let y = 1.4; y < H; y += 1.7) {
      const w = 1.1 - (y / H) * 0.6;
      steel.push(box(w * 2, 0.08, 0.08, x, TOP + y, z - w, -a + Math.PI / 2));
      steel.push(box(w * 2, 0.08, 0.08, x, TOP + y, z + w, -a + Math.PI / 2));
      steel.push(box(0.08, 0.08, w * 2, x - w, TOP + y, z, -a + Math.PI / 2));
      steel.push(box(0.08, 0.08, w * 2, x + w, TOP + y, z, -a + Math.PI / 2));
    }
    // head: four lamps on a tray aimed at the sand
    steel.push(box(2.0, 0.12, 0.9, x, TOP + H + 0.1, z, -a + Math.PI / 2));
    steel.push(box(2.1, 0.1, 1.0, x, TOP + H + 0.62, z, -a + Math.PI / 2, rad(18)));
    for (const off of [-0.72, -0.24, 0.24, 0.72]) {
      const lx = x + Math.cos(a + Math.PI / 2) * off;
      const lz = z + Math.sin(a + Math.PI / 2) * off;
      lamp.push(box(0.34, 0.3, 0.34, lx, TOP + H + 0.34, lz, -a + Math.PI / 2));
      steel.push(box(0.42, 0.42, 0.06, lx + Math.cos(a + Math.PI / 2) * 0.0, TOP + H + 0.62, lz, -a + Math.PI / 2, rad(18)));
    }
    // ladder up the mast and a cable run
    for (let y = 1.0; y < H; y += 1.2) {
      steel.push(box(0.34, 0.045, 0.045, x + Math.cos(a + Math.PI / 2) * 0.5, TOP + y, z + Math.sin(a + Math.PI / 2) * 0.5, -a + Math.PI / 2));
    }
    steel.push(box(0.15, H, 0.15, x - Math.cos(a) * 0.55, TOP + H / 2, z - Math.sin(a) * 0.55, -a));
  }

  /* --------------------------------------------------- chalk odds tower */
  {
    const a = rad(96);
    const r = 13.4;
    const x = Math.cos(a) * r;
    const z = Math.sin(a) * r;
    for (const off of [-2.1, 2.1]) {
      const px = x + Math.cos(a + Math.PI / 2) * off;
      const pz = z + Math.sin(a + Math.PI / 2) * off;
      steel.push(box(0.2, 6.2, 0.2, px, TOP + 3.1, pz, -a));
      steel.push(box(0.45, 0.18, 0.45, px, TOP + 0.09, pz, -a));
    }
    // the board itself, with a canopy above it
    board.push(box(0.14, 2.4, 4.5, x, TOP + 4.4, z, -a + Math.PI / 2));
    steel.push(box(0.2, 0.16, 4.7, x - Math.cos(a) * 0.06, TOP + 5.66, z, -a + Math.PI / 2));
    steel.push(box(0.2, 0.16, 4.7, x - Math.cos(a) * 0.06, TOP + 3.14, z, -a + Math.PI / 2));
    canvas.push(box(1.5, 0.08, 5.2, x - Math.cos(a) * 0.7, TOP + 6.0, z, -a + Math.PI / 2, rad(-12)));
    // chalked rows and two columns of names
    for (let row = 0; row < 5; row++) {
      for (let col = 0; col < 4; col++) {
        const off = -1.55 + col * 1.05;
        board.push(box(0.03, 0.16, 0.72, x - Math.cos(a) * 0.09, TOP + 5.24 - row * 0.42,
          z - Math.sin(a) * 0.09 + Math.cos(a + Math.PI / 2) * off, -a + Math.PI / 2));
      }
    }
    // ladder and a lamp on a bracket
    for (let y = 0.4; y < 5.2; y += 0.45) {
      steel.push(box(0.5, 0.05, 0.05, x + Math.cos(a + Math.PI / 2) * 2.35, TOP + y, z + Math.sin(a + Math.PI / 2) * 2.35, -a + Math.PI / 2));
    }
    steel.push(box(0.07, 5.2, 0.07, x + Math.cos(a + Math.PI / 2) * 2.55, TOP + 2.6, z + Math.sin(a + Math.PI / 2) * 2.55, -a));
    steel.push(box(0.07, 5.2, 0.07, x + Math.cos(a + Math.PI / 2) * 2.14, TOP + 2.6, z + Math.sin(a + Math.PI / 2) * 2.14, -a));
    lamp.push(box(0.26, 0.18, 0.26, x - Math.cos(a) * 0.35, TOP + 5.9, z - Math.sin(a) * 0.35));
    steel.push(box(0.5, 0.06, 0.06, x - Math.cos(a) * 0.2, TOP + 5.9, z - Math.sin(a) * 0.2));
  }

  /* ------------------------------------------------------ bunting + banners */
  const mastRing = masts.map((a) => a + rad(45));
  for (let i = 0; i < mastRing.length; i++) {
    const a0 = mastRing[i];
    const a1 = mastRing[(i + 1) % mastRing.length];
    for (let k = 0; k < 14; k++) {
      const t = k / 14;
      const a = a0 + (a1 - a0) * t;
      const r = RING.rOuter - 1.0;
      const sag = Math.sin(t * Math.PI) * 0.55;
      const y = TOP + 3.0 - sag;
      const flag = box(0.02, 0.34, 0.26, Math.cos(a) * r, y, Math.sin(a) * r, -a + Math.PI / 2, 0, rad(4));
      if (k % 3 === 0) cloth.push(flag);
      else canvas.push(flag);
    }
    // the cable between the two masts
    const pts = 8;
    for (let k = 0; k < pts; k++) {
      const t0 = k / pts;
      const t1 = (k + 1) / pts;
      const p0 = new THREE.Vector3(
        Math.cos(a0 + (a1 - a0) * t0) * (RING.rOuter - 1.0),
        TOP + 3.0 - Math.sin(t0 * Math.PI) * 0.55,
        Math.sin(a0 + (a1 - a0) * t0) * (RING.rOuter - 1.0),
      );
      const p1 = new THREE.Vector3(
        Math.cos(a0 + (a1 - a0) * t1) * (RING.rOuter - 1.0),
        TOP + 3.0 - Math.sin(t1 * Math.PI) * 0.55,
        Math.sin(a0 + (a1 - a0) * t1) * (RING.rOuter - 1.0),
      );
      steel.push(strut(p0, p1, 0.035, 0.035));
    }
  }

  // long banners on four posts round the rim, each on its own pivot so it flaps
  let rimBanner = 0;
  for (const a of [rad(12), rad(102), rad(192), rad(282)]) {
    const r = RING.rOuter - 0.55;
    const x = Math.cos(a) * r;
    const z = Math.sin(a) * r;
    steel.push(box(0.14, 4.0, 0.14, x, TOP + 2.0, z, -a));
    const pivot = new THREE.Group();
    pivot.name = `rim-banner-${rimBanner}`;
    pivot.position.set(x, TOP + 2.6, z);
    grp.add(pivot);
    addMerged(
      pivot,
      [box(0.05, 2.2, 0.7, Math.cos(a) * 0.12, 0, Math.sin(a) * 0.12, -a + Math.PI / 2, 0, rad(3))],
      mats.canvas,
      "ring banner",
    );
    motion?.addFlap(pivot, { phase: rimBanner * 1.4 + 0.5, amp: 0.3, lift: 0.04, rate: 11 });
    rimBanner += 1;
  }

  /* ------------------------------------------------------ braziers + clutter */
  for (const a of [rad(60), rad(168), rad(255)]) {
    const r = 14.9;
    const x = Math.cos(a) * r;
    const z = Math.sin(a) * r;
    const d = new THREE.CylinderGeometry(0.32, 0.3, 0.82, 14);
    d.translate(x, TOP + 0.41, z);
    drum.push(d);
    for (const [dx, dz] of [[-0.2, 0.1], [0.15, -0.12], [0.02, 0.18]]) {
      const coal = new THREE.SphereGeometry(0.1, 6, 5);
      coal.translate(x + dx, TOP + 0.86, z + dz);
      lamp.push(coal);
    }
    const ring = new THREE.TorusGeometry(0.46, 0.05, 5, 12);
    ring.rotateX(Math.PI / 2);
    ring.translate(x, TOP + 0.78, z);
    steel.push(ring);
  }

  // tyre stacks at the foot of the pit wall
  for (let i = 0; i < 5; i++) {
    const a = rnd() * TAU;
    if (nearDoor(a, rad(15))) continue;
    const r = RING.rPit - 0.75;
    const x = Math.cos(a) * r;
    const z = Math.sin(a) * r;
    const n = 2 + Math.floor(rnd() * 3);
    for (let k = 0; k < n; k++) {
      const t = new THREE.TorusGeometry(0.4, 0.14, 6, 14);
      t.rotateX(Math.PI / 2);
      t.translate(x + (rnd() - 0.5) * 0.12, PIT_FLOOR + 0.15 + k * 0.25, z + (rnd() - 0.5) * 0.12);
      tire.push(t);
    }
  }
  // drums and a bench press frame on the sand
  for (let i = 0; i < 7; i++) {
    const a = rnd() * TAU;
    const r = 4.2 + rnd() * 1.5;
    const d = new THREE.CylinderGeometry(0.27, 0.27, 0.84, 12);
    d.translate(Math.cos(a) * r, PIT_FLOOR + 0.42, Math.sin(a) * r);
    drum.push(d);
  }
  {
    const x = -3.6;
    const z = -3.0;
    for (const off of [-0.85, 0.85]) {
      steel.push(box(0.11, 1.1, 0.11, x + off, PIT_FLOOR + 0.55, z));
    }
    steel.push(box(1.9, 0.1, 0.1, x, PIT_FLOOR + 1.08, z));
    for (const off of [-0.85, 0.85]) {
      const plate = new THREE.CylinderGeometry(0.34, 0.34, 0.07, 12);
      plate.rotateZ(Math.PI / 2);
      plate.translate(x + off, PIT_FLOOR + 0.72, z);
      tire.push(plate);
    }
    steel.push(box(1.9, 0.08, 0.3, x, PIT_FLOOR + 0.06, z + 0.6));
  }

  /* ------------------------------------------------------ reserved blocks */
  if (field) {
    // baled cars parked on a few tiers, and a couple of stacks on the rim
    for (let i = 0; i < 12; i++) {
      const tier = 2 + Math.floor(rnd() * 7);
      const a = rnd() * TAU;
      if (nearAisle(a) || nearDoor(a, rad(10))) continue;
      const r = RING.rPit + (tier + 0.45) * TREAD;
      const yTop = PIT_FLOOR + (tier + 1) * RISE;
      field.add({
        x: RING.x + Math.cos(a) * r,
        y: baseY + yTop + 0.06,
        z: RING.z + Math.sin(a) * r,
        yaw: -a + (rnd() - 0.5) * 0.3,
        lean: (rnd() - 0.5) * 0.05,
        roll: (rnd() - 0.5) * 0.05,
        scale: 0.8 + rnd() * 0.1,
        color: randomPaint(),
      });
    }
    for (let i = 0; i < 3; i++) {
      const a = rnd() * TAU;
      const r = RING.rTier + 1.4;
      field.add({
        x: RING.x + Math.cos(a) * r,
        y: baseY + TOP + 0.07,
        z: RING.z + Math.sin(a) * r,
        yaw: rnd() * Math.PI,
        scale: 0.94,
        color: randomPaint(),
      });
    }
  }

  /* ------------------------------------------------------------- merge */
  addMerged(grp, dirt, mats.dirt, "pit sand");
  addMerged(grp, scrap, mats.scrap, "pit wall scrap");
  addMerged(grp, steel, mats.steel, "ring steel");
  addMerged(grp, wood, mats.wood, "bench planks");
  addMerged(grp, board, mats.board, "chalk boards");
  addMerged(grp, cloth, mats.cloth, "ring cloth");
  addMerged(grp, canvas, mats.canvas, "ring canvas");
  addMerged(grp, lamp, mats.lamp, "ring lamps");
  addMerged(grp, tire, mats.tire, "ring tyres");
  addMerged(grp, drum, mats.drum, "ring drums");
  if (paint.length) addMerged(grp, paint, mats.paint, "ring paint");

  // a warm lamp over the champion gate: a pool of light at the mouth, not a
  // hot spot in the middle of the sand
  const glow = new THREE.PointLight(0xffa860, 11, 17, 2);
  const glowAngle = NORTH_DOOR.angle;
  glow.position.set(
    Math.cos(glowAngle) * (RING.rPit - 0.6),
    1.9,
    Math.sin(glowAngle) * (RING.rPit - 0.6),
  );
  glow.name = "gate glow";
  grp.add(glow);

  return { group: grp, tiers: TIERS, masts: masts.length, doors: DOOR_ANGLES.length };
}
