import * as THREE from "three";
import { seeded } from "./textures.js";
import { box, tube, strut, addMerged } from "./parts.js";
import { section, sectionYaw } from "./plan.js";

const TAU = Math.PI * 2;

/** Faded paint for the ride machinery: rust reds, dock greens, ochre, primer. */
const TINTS = ["#8a3f30", "#3f5a52", "#a3783a", "#4a5168", "#6b5a44", "#7d4a5a"];

/** A disc whose axis runs along local z, for rims, plates and cans. */
function discZ(r, thick, seg, x, y, z) {
  return tube(r, r, thick, seg, x, y, z, Math.PI / 2, 0, 0);
}

/** A paint material tinted from the faded palette, so no two rides match. */
function tint(mats, i) {
  const mat = mats.paint.clone();
  mat.color = new THREE.Color(TINTS[i % TINTS.length]);
  mat.roughness = 0.78;
  return mat;
}

/* ------------------------------------------------------------------ wheel */

/**
 * The fairground wheel. Steel A-frames carry a salvaged axle; the wheel itself
 * is two rings of car rims braced by cut spokes, with open car-body pods welded
 * between them. The whole disc turns about the axle, which runs front to back
 * once the mount is turned, so `motion.addWheel` on its z reads as a spin.
 */
function ferrisWheel(parent, mats, motion, { x = -3.6, z = 1.0, radius = 4.6, hub = 6.0 } = {}) {
  const rnd = seeded(4201);

  // --- the standing frame, in the plot frame
  const frameSteel = [];
  const framePaint = [];
  const axleSpan = 1.85;
  for (const sx of [-1, 1]) {
    const ax = x + sx * axleSpan;
    for (const sz of [-1, 1]) {
      frameSteel.push(
        strut(new THREE.Vector3(ax, 0.1, z + sz * 2.7), new THREE.Vector3(ax, hub, z), 0.26, 0.26),
      );
      framePaint.push(box(1.0, 0.16, 0.9, ax, 0.08, z + sz * 2.7, 0, 0.03, (rnd() - 0.5) * 0.1));
      // foot bolts
      for (const o of [-0.32, 0.32]) {
        frameSteel.push(box(0.1, 0.24, 0.1, ax + o, 0.2, z + sz * 2.7));
      }
    }
    // cross brace halfway up, and a diagonal so the frame does not read as a gate
    frameSteel.push(strut(new THREE.Vector3(ax, 2.35, z - 1.95), new THREE.Vector3(ax, 2.35, z + 1.95), 0.15, 0.15));
    frameSteel.push(
      strut(new THREE.Vector3(ax, 0.55, z - 2.45), new THREE.Vector3(ax, 2.9, z + 1.35), 0.1, 0.1),
    );
    frameSteel.push(box(0.2, 0.8, 0.8, ax, hub, z));
    framePaint.push(box(0.28, 0.3, 0.34, ax, hub - 0.62, z));
  }
  frameSteel.push(tube(0.16, 0.16, axleSpan * 2, 12, x, hub, z, 0, 0, Math.PI / 2));
  addMerged(parent, frameSteel, mats.steel, "wheel frame");
  addMerged(parent, framePaint, mats.scrap, "wheel feet");

  // --- the turning disc, mounted so its plane faces the front of the plot
  const mount = new THREE.Group();
  mount.position.set(x, hub, z);
  mount.rotation.y = Math.PI / 2;
  parent.add(mount);

  const wheel = new THREE.Group();
  wheel.name = "thrill-wheel";
  mount.add(wheel);

  const steel = [];
  const trim = [];
  const paint = [];
  const bulbs = [];

  // two rims, each a chain of car wheel rims bolted edge to edge
  for (const sz of [-0.64, 0.64]) {
    for (let i = 0; i < 16; i++) {
      const a = (i / 16) * TAU;
      steel.push(
        discZ(0.34, 0.17, 9, Math.cos(a) * radius, Math.sin(a) * radius, sz),
      );
      // hub of each rim, darker, so the ring reads as wheels not a tube
      trim.push(discZ(0.12, 0.19, 7, Math.cos(a) * radius, Math.sin(a) * radius, sz));
    }
    // a thin hoop tying the rims together
    steel.push(new THREE.TorusGeometry(radius, 0.075, 5, 72).translate(0, 0, sz));

    // spokes, with one broken out and one bent
    for (let i = 0; i < 10; i++) {
      const a = (i / 10) * TAU + 0.16;
      if (i === 4) continue;
      steel.push(
        strut(
          new THREE.Vector3(0, 0, sz),
          new THREE.Vector3(Math.cos(a) * radius, Math.sin(a) * radius, sz),
          0.1,
          0.15,
        ),
      );
    }
    const bent = 0.16 + (7 / 10) * TAU;
    steel.push(
      strut(
        new THREE.Vector3(0, 0, sz),
        new THREE.Vector3(Math.cos(bent) * radius * 0.7, Math.sin(bent) * radius * 0.7, sz + 0.5),
        0.08,
        0.11,
      ),
    );
  }

  // hub and its bullseye
  steel.push(discZ(0.62, 1.5, 16, 0, 0, 0));
  paint.push(discZ(0.5, 0.08, 18, 0, 0, 0.79));
  paint.push(discZ(0.26, 0.06, 16, 0, 0, 0.84));
  trim.push(discZ(0.12, 0.05, 12, 0, 0, 0.88));

  // Eight welded pods round the rim. Each pod is built with its floor facing
  // the hub, then stood on the rim: the shell turns with the wheel, so the
  // pods read as welded car bodies rather than swinging gondolas.
  const podRadius = radius - 0.62;
  const podPart = (into, w, h, d, ox, oy, oz, a) => {
    const g = new THREE.BoxGeometry(w, h, d);
    g.translate(ox, oy, oz);
    g.applyMatrix4(new THREE.Matrix4().makeRotationZ(a));
    g.translate(Math.cos(a) * podRadius, Math.sin(a) * podRadius, 0);
    into.push(g);
  };
  for (let i = 0; i < 8; i++) {
    const a = (i / 8) * TAU + 0.2;
    // floor plate, on the hub side of the pod
    podPart(paint, 0.1, 1.4, 1.3, -0.45, 0, 0, a);
    // back wall, outermost, and the two side walls
    podPart(steel, 0.08, 1.4, 1.3, 0.45, 0, 0, a);
    podPart(steel, 1.0, 0.08, 1.3, 0, -0.66, 0, a);
    podPart(steel, 1.0, 0.08, 1.3, 0, 0.66, 0, a);
    podPart(steel, 1.0, 1.4, 0.07, 0, 0, -0.63, a);
    podPart(steel, 1.0, 1.4, 0.07, 0, 0, 0.63, a);
    // bench across the pod, and a roll bar over the open side
    podPart(paint, 0.34, 1.05, 0.9, -0.22, 0, 0, a);
    podPart(steel, 0.07, 0.06, 1.2, -0.2, 0, 0.02, a);
    // a bulb strapped to every other pod, and chipped paint on a few
    if (i % 2 === 0) {
      const g = new THREE.SphereGeometry(0.075, 6, 5);
      g.translate(0.52, 0, 0.7);
      g.applyMatrix4(new THREE.Matrix4().makeRotationZ(a));
      g.translate(Math.cos(a) * podRadius, Math.sin(a) * podRadius, 0);
      bulbs.push(g);
    }
    if (i % 3 === 0) podPart(trim, 0.05, 0.22, 0.5, 0.5, 0.3, 0, a);
  }

  addMerged(wheel, steel, mats.steel, "wheel rim steel");
  addMerged(wheel, paint, mats.scrap, "wheel pod pans");
  addMerged(wheel, trim, mats.trim, "wheel rim hubs");
  addMerged(wheel, bulbs, mats.lamp, "wheel bulbs");

  motion?.addWheel(wheel, 0);
  return { wheel, mount, top: hub + radius };
}

/* -------------------------------------------------------- shooting gallery */

function shootingGallery(parent, mats, rnd, { x = 2.15, z = 4.9, halfZ = 2.4 } = {}) {
  const steel = [];
  const wood = [];
  const paint = [];
  const canvas = [];
  const board = [];
  const bulbs = [];

  // corrugated back wall: alternating sheets, edges proud
  for (let i = 0; i < 9; i++) {
    const zz = z - halfZ + 0.4 + (i / 8) * (halfZ * 2 - 0.8);
    steel.push(box(0.12, 2.5 + (i % 2) * 0.12, halfZ * 0.3, x, 1.28, zz));
  }
  // posts and a top rail
  for (const zz of [z - halfZ, z, z + halfZ]) {
    wood.push(box(0.16, 2.7, 0.16, x - 0.1, 1.35, zz));
  }
  steel.push(box(0.14, 0.14, halfZ * 2 + 0.2, x - 0.08, 2.66, z));

  // target rail, and the row of cans on it
  steel.push(box(0.2, 0.1, halfZ * 2 - 0.1, x + 0.16, 1.32, z));
  for (let i = 0; i < 9; i++) {
    const zz = z - halfZ + 0.28 + i * ((halfZ * 2 - 0.56) / 8);
    const tipped = rnd() < 0.34;
    if (tipped) {
      paint.push(discZ(0.11, 0.32, 9, x + 0.42, 1.4, zz));
    } else {
      paint.push(tube(0.115, 0.115, 0.3, 9, x + 0.22, 1.52, zz));
      trimCan(paint, x + 0.22, 1.52, zz);
    }
  }
  // a couple of plates still standing further along the wall
  for (const zz of [z - halfZ + 0.55, z + halfZ - 0.75]) {
    paint.push(discZ(0.2, 0.045, 12, x + 0.3, 1.98, zz));
    steel.push(box(0.05, 0.5, 0.05, x + 0.2, 1.75, zz));
  }

  // counter: plank top on a scrap frame, with a rail in front
  const cx = x + 1.25;
  wood.push(box(0.9, 0.12, halfZ * 2, cx, 1.08, z));
  wood.push(box(0.1, 0.95, halfZ * 2, cx + 0.4, 0.5, z));
  for (const zz of [z - halfZ + 0.2, z, z + halfZ - 0.2]) {
    steel.push(box(0.1, 1.0, 0.1, cx - 0.35, 0.5, zz));
    steel.push(box(0.6, 0.08, 0.08, cx - 0.05, 0.08, zz));
  }
  steel.push(box(0.07, 0.07, halfZ * 2, cx - 0.35, 0.5, z));

  // the rifles: lengths of pipe racked upright on the counter
  for (let i = 0; i < 4; i++) {
    const zz = z - 1.5 + i * 0.85;
    steel.push(tube(0.045, 0.045, 1.1, 7, cx + 0.05, 1.66, zz, 0.18 * (i - 1.5), 0, 0.1));
    wood.push(box(0.09, 0.24, 0.16, cx + 0.06, 1.18, zz, 0.1 * i));
  }
  // tin cup of slugs and a chalk board of scores
  paint.push(tube(0.09, 0.1, 0.16, 8, cx + 0.2, 1.2, z + 2.0));
  board.push(box(0.06, 0.7, 0.9, cx - 0.2, 2.0, z + 1.7));
  board.push(box(0.05, 0.5, 0.7, cx - 0.22, 2.04, z + 1.7));

  // striped awning over the counter
  const roof = box(2.3, 0.06, halfZ * 2 + 0.3, cx + 0.25, 2.72, z, 0, 0, -0.05);
  canvas.push(roof);
  canvas.push(box(0.06, 0.55, halfZ * 2 + 0.3, cx + 1.35, 2.45, z));
  for (const zz of [z - halfZ, z + halfZ]) {
    steel.push(strut(new THREE.Vector3(cx + 1.3, 1.1, zz), new THREE.Vector3(cx + 1.3, 2.45, zz), 0.08, 0.08));
  }
  const bulb = new THREE.SphereGeometry(0.1, 6, 5).translate(cx + 1.2, 2.3, z + 1.4);
  bulbs.push(bulb);

  addMerged(parent, steel, mats.steel, "gallery steel");
  addMerged(parent, wood, mats.wood, "gallery wood");
  addMerged(parent, paint, tint(mats, 2), "gallery cans");
  addMerged(parent, board, mats.board, "gallery boards");
  addMerged(parent, canvas, mats.canvas, "gallery awning");
  addMerged(parent, bulbs, mats.lamp, "gallery bulb");
}

/** A dark band at the waist of a can, so the row reads as tins. */
function trimCan(into, x, y, z) {
  into.push(discZ(0.12, 0.035, 9, x, y + 0.06, z));
}

/* ---------------------------------------------------------------- dunk tank */

function dunkTank(parent, mats, { x = 2.4, z = -0.2 } = {}) {
  const steel = [];
  const water = [];
  const paint = [];
  const wood = [];
  const trim = [];

  // tank: a steel box on skids, water a hand's depth below the rim
  steel.push(box(2.1, 0.12, 1.5, x, 0.06, z));
  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      steel.push(box(0.14, 1.05, 0.14, x + sx * 0.98, 0.52, z + sz * 0.68));
    }
    steel.push(box(0.16, 0.18, 1.5, x + sx * 0.99, 1.06, z));
  }
  for (const sz of [-1, 1]) {
    steel.push(box(2.05, 0.18, 0.16, x, 1.06, z + sz * 0.68));
  }
  water.push(box(1.86, 0.06, 1.26, x, 0.86, z));
  // a ring of plating and some rivet heads
  steel.push(box(2.14, 0.22, 1.54, x, 0.28, z));
  for (let i = 0; i < 10; i++) {
    steel.push(discZ(0.04, 0.06, 5, x - 1.02, 0.5 + (i % 3) * 0.16, z - 0.6 + i * 0.13));
  }

  // riser post, hinged arm and the seat cage over the water
  steel.push(box(0.18, 3.0, 0.18, x - 1.1, 1.5, z));
  steel.push(strut(new THREE.Vector3(x - 1.1, 2.9, z), new THREE.Vector3(x + 0.5, 2.55, z), 0.12, 0.12));
  trim.push(box(0.1, 0.1, 0.6, x - 0.2, 2.7, z));
  // seat cage
  steel.push(box(0.9, 0.1, 0.9, x + 0.45, 2.15, z));
  wood.push(box(0.42, 0.1, 0.72, x + 0.45, 2.22, z));
  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      steel.push(box(0.07, 1.0, 0.07, x + 0.45 + sx * 0.42, 2.7, z + sz * 0.42));
    }
  }
  steel.push(box(0.95, 0.07, 0.95, x + 0.45, 3.2, z));
  steel.push(box(0.08, 1.3, 0.08, x + 0.45, 2.7, z - 0.45));
  // chain down from the arm to the release pin
  const chain = [];
  for (let i = 0; i < 7; i++) {
    chain.push(new THREE.TorusGeometry(0.055, 0.018, 4, 8).translate(x + 0.05, 2.62 - i * 0.11, z + 0.3));
  }
  addMerged(parent, chain, mats.steel, "dunk chain");

  // target plate on a post, out front where a thrower stands
  steel.push(box(0.12, 1.7, 0.12, x + 1.75, 0.85, z));
  paint.push(discZ(0.34, 0.06, 14, x + 1.75, 1.55, z));
  trim.push(discZ(0.14, 0.08, 10, x + 1.75, 1.55, z));
  wood.push(box(0.6, 0.1, 0.6, x + 1.75, 0.05, z));

  // a queue rail of bent tube
  for (let i = 0; i < 3; i++) {
    const zz = z - 1.6 + i * 1.6;
    steel.push(strut(new THREE.Vector3(x - 1.9, 0, zz), new THREE.Vector3(x - 1.9, 0.95, zz), 0.06, 0.06));
  }
  steel.push(strut(new THREE.Vector3(x - 1.9, 0.95, z - 1.6), new THREE.Vector3(x - 1.9, 0.95, z + 1.6), 0.05, 0.05));

  // a ladder on the tank side, and a towel on the rim
  for (let i = 0; i < 4; i++) {
    steel.push(box(0.5, 0.05, 0.05, x - 1.3, 0.3 + i * 0.32, z + 0.9));
  }
  steel.push(box(0.05, 1.4, 0.05, x - 1.52, 0.7, z + 0.9));
  steel.push(box(0.05, 1.4, 0.05, x - 1.08, 0.7, z + 0.9));
  paint.push(box(0.4, 0.03, 0.5, x + 0.9, 1.09, z - 0.5, 0.3));

  addMerged(parent, steel, mats.steel, "dunk steel");
  addMerged(parent, water, mats.water, "dunk water");
  addMerged(parent, paint, tint(mats, 1), "dunk paint");
  addMerged(parent, wood, mats.wood, "dunk wood");
  addMerged(parent, trim, mats.trim, "dunk trim");
}

/* ------------------------------------------------------------ strength test */

function strengthTest(parent, mats, { x = 2.2, z = -5.6 } = {}) {
  const steel = [];
  const paint = [];
  const wood = [];
  const brass = [];

  // plinth and two guide rails
  paint.push(box(1.5, 0.18, 1.5, x, 0.09, z));
  for (const sz of [-1, 1]) {
    steel.push(box(0.09, 4.2, 0.09, x, 2.1, z + sz * 0.22));
  }
  wood.push(box(1.1, 0.5, 0.9, x, 0.4, z + 0.1));

  // the sliding weight and its chain
  paint.push(box(0.52, 0.7, 0.44, x, 2.55, z, 0, 0, 0.04));
  steel.push(box(0.6, 0.09, 0.5, x, 2.92, z));
  for (let i = 0; i < 9; i++) {
    steel.push(box(0.04, 0.1, 0.04, x + 0.34, 2.2 - i * 0.18, z));
  }

  // head frame, bell and its striker
  steel.push(box(0.14, 0.14, 0.9, x, 4.2, z));
  brass.push(tube(0.28, 0.16, 0.34, 12, x, 4.42, z));
  brass.push(box(0.06, 0.24, 0.06, x, 4.68, z));
  paint.push(box(0.34, 0.1, 0.34, x, 4.24, z));

  // the rules board on a post, and the mallet on its block
  wood.push(box(0.08, 1.6, 0.08, x + 0.62, 0.8, z - 0.5));
  const board = box(0.05, 0.7, 0.9, x + 0.64, 1.35, z - 0.5, 0.15);
  addMerged(parent, [board], mats.board, "strength board");
  wood.push(box(0.55, 0.4, 0.55, x - 0.9, 0.2, z + 0.5));
  wood.push(tube(0.07, 0.07, 1.1, 7, x - 0.9, 0.8, z + 0.5, 0, 0, 0.5));
  steel.push(box(0.34, 0.26, 0.34, x - 1.2, 1.28, z + 0.5, 0, 0, 0.5));

  addMerged(parent, steel, mats.steel, "strength steel");
  addMerged(parent, paint, tint(mats, 0), "strength weight");
  addMerged(parent, wood, mats.wood, "strength wood");
  addMerged(parent, brass, tint(mats, 2), "strength bell");
}

/* --------------------------------------------------------------- cage pit */

function cagePit(parent, mats, rnd, { x = -3.8, z = -5.1, r = 1.95 } = {}) {
  const steel = [];
  const paint = [];
  const cloth = [];
  const ground = [];
  const posts = 8;

  ground.push(new THREE.CylinderGeometry(r + 0.25, r + 0.33, 0.12, 24).translate(x, 0.06, z));
  // sand floor inside, a shade paler than the yard
  ground.push(new THREE.CylinderGeometry(r - 0.1, r - 0.1, 0.06, 22).translate(x, 0.14, z));

  const ring = [];
  for (let i = 0; i < posts; i++) {
    const a = (i / posts) * TAU;
    const px = x + Math.cos(a) * r;
    const pz = z + Math.sin(a) * r;
    ring.push(new THREE.Vector3(px, 0, pz));
    steel.push(box(0.16, 2.5, 0.16, px, 1.25, pz, -a));
    steel.push(box(0.3, 0.12, 0.3, px, 0.06, pz));
    paint.push(box(0.2, 0.2, 0.2, px, 2.56, pz, -a));
  }
  // rails and mesh bars between the posts
  for (let i = 0; i < posts; i++) {
    const a0 = ring[i];
    const a1 = ring[(i + 1) % posts];
    for (const y of [0.55, 1.35, 2.3]) {
      steel.push(strut(new THREE.Vector3(a0.x, y, a0.z), new THREE.Vector3(a1.x, y, a1.z), 0.09, 0.09));
    }
    const bars = Math.max(2, Math.round(a0.distanceTo(a1) / 0.75));
    for (let k = 1; k < bars; k++) {
      const t = k / bars;
      const bx = a0.x + (a1.x - a0.x) * t;
      const bz = a0.z + (a1.z - a0.z) * t;
      steel.push(box(0.045, 1.9, 0.045, bx, 1.3, bz));
    }
  }
  // gate gap on the front side, marked with a chain across it
  steel.push(
    strut(
      new THREE.Vector3(x + Math.cos(-0.4) * r, 1.2, z + Math.sin(-0.4) * r),
      new THREE.Vector3(x + Math.cos(0.4) * r, 0.85, z + Math.sin(0.4) * r),
      0.05,
      0.05,
    ),
  );

  // two banners on poles, and a hanging bulb inside
  for (const side of [-1, 1]) {
    const bx = x + side * (r + 0.55);
    const bz = z + 0.2;
    paint.push(box(0.1, 3.2, 0.1, bx, 1.6, bz));
    cloth.push(box(0.05, 1.2, 0.72, bx + 0.06, 2.55, bz, 0.12));
    cloth.push(box(0.03, 0.22, 0.72, bx + 0.09, 2.05, bz));
  }
  const bulb = new THREE.SphereGeometry(0.1, 6, 5).translate(x, 2.5, z);
  addMerged(parent, [bulb], mats.lamp, "pit bulb");

  // a few dropped weapons at the gate
  for (let i = 0; i < 3; i++) {
    steel.push(tube(0.035, 0.035, 0.9, 6, x + 0.6 + rnd() * 0.5, 0.18, z + 0.4 + i * 0.28, Math.PI / 2, 0, rnd()));
  }

  addMerged(parent, steel, mats.steel, "pit steel");
  addMerged(parent, paint, tint(mats, 5), "pit posts");
  addMerged(parent, cloth, mats.cloth, "pit banners");
  addMerged(parent, ground, mats.dirt, "pit floor");
}

/* ------------------------------------------------------------ ticket kiosk */

function ticketKiosk(parent, mats, { x = 4.9, z = -3.4 } = {}) {
  const wood = [];
  const paint = [];
  const canvas = [];
  const steel = [];
  const board = [];
  const bulbs = [];

  // a box hut with a serving window and a tin roof
  wood.push(box(1.4, 2.0, 0.9, x, 1.0, z));
  wood.push(box(0.1, 0.6, 0.9, x - 0.72, 1.5, z));
  paint.push(box(1.5, 0.1, 1.0, x, 2.05, z));
  canvas.push(box(1.9, 0.06, 1.5, x + 0.1, 2.3, z, 0, 0, 0.06));
  for (const sz of [-1, 1]) {
    steel.push(box(0.07, 2.25, 0.07, x + 0.85, 1.12, z + sz * 0.6));
  }
  steel.push(box(0.6, 0.06, 0.08, x - 0.5, 1.16, z + 0.46));
  // tickets pinned to a board on the front
  board.push(box(0.05, 0.72, 0.66, x - 0.72, 1.72, z));
  for (let i = 0; i < 6; i++) {
    paint.push(box(0.02, 0.08, 0.2, x - 0.76, 1.94 - Math.floor(i / 3) * 0.22, z - 0.2 + (i % 3) * 0.2, 0.05));
  }
  // a lamp over the window and a stool
  const bulb = new THREE.SphereGeometry(0.09, 6, 5).translate(x - 0.9, 1.98, z + 0.3);
  bulbs.push(bulb);
  wood.push(tube(0.2, 0.2, 0.08, 10, x - 1.0, 0.5, z - 0.1));
  steel.push(tube(0.04, 0.04, 0.5, 6, x - 1.0, 0.25, z - 0.1));

  addMerged(parent, wood, mats.wood, "kiosk wood");
  addMerged(parent, paint, tint(mats, 3), "kiosk roof");
  addMerged(parent, canvas, mats.canvas, "kiosk canopy");
  addMerged(parent, steel, mats.steel, "kiosk frame");
  addMerged(parent, board, mats.board, "kiosk board");
  addMerged(parent, bulbs, mats.lamp, "kiosk bulb");
}

/* --------------------------------------------------------- lights + clutter */

/** Poles and sagging bulb strings across the yard. */
function stringLights(parent, mats, rnd) {
  const poles = [];
  const steel = [];
  const bulbs = [];
  const spans = [
    [new THREE.Vector3(5.9, 0, -6.6), new THREE.Vector3(5.9, 0, 6.6)],
    [new THREE.Vector3(5.9, 0, -6.6), new THREE.Vector3(-0.4, 0, -6.8)],
    [new THREE.Vector3(-0.4, 0, -6.8), new THREE.Vector3(-5.9, 0, -1.2)],
    [new THREE.Vector3(5.9, 0, 6.6), new THREE.Vector3(-0.4, 0, 6.8)],
  ];
  const TOP = 3.6;
  for (const [a, b] of spans) {
    for (const p of [a, b]) {
      const key = `${p.x.toFixed(1)},${p.z.toFixed(1)}`;
      if (poles.includes(key)) continue;
      poles.push(key);
      steel.push(box(0.11, TOP + 0.3, 0.11, p.x, (TOP + 0.3) / 2, p.z));
      steel.push(box(0.28, 0.08, 0.28, p.x, 0.04, p.z));
      steel.push(box(0.22, 0.12, 0.12, p.x, TOP, p.z));
    }
    const n = Math.max(4, Math.round(a.distanceTo(b) / 0.62));
    for (let i = 1; i < n; i++) {
      const t = i / n;
      const x = a.x + (b.x - a.x) * t;
      const z = a.z + (b.z - a.z) * t;
      const sag = Math.sin(t * Math.PI) * 0.55;
      bulbs.push(new THREE.SphereGeometry(0.07, 6, 5).translate(x, TOP + 0.14 - sag, z));
    }
    // the wire, as thin segments so it reads as a line from far off
    const segs = 6;
    for (let i = 0; i < segs; i++) {
      const t0 = i / segs;
      const t1 = (i + 1) / segs;
      const p0 = new THREE.Vector3(
        a.x + (b.x - a.x) * t0,
        TOP + 0.14 - Math.sin(t0 * Math.PI) * 0.55,
        a.z + (b.z - a.z) * t0,
      );
      const p1 = new THREE.Vector3(
        a.x + (b.x - a.x) * t1,
        TOP + 0.14 - Math.sin(t1 * Math.PI) * 0.55,
        a.z + (b.z - a.z) * t1,
      );
      steel.push(strut(p0, p1, 0.02, 0.02));
    }
  }
  addMerged(parent, steel, mats.steel, "yard light poles");
  addMerged(parent, bulbs, mats.lamp, "yard bulbs");

  // a hanging sign on the entry post, on its own pivot so it can sway
  const signPost = new THREE.Group();
  signPost.name = "thrill-sign";
  signPost.position.set(5.9, 3.3, -3.0);
  parent.add(signPost);
  const post = [];
  post.push(box(0.09, 0.1, 0.09, 0, 0.28, 0));
  addMerged(signPost, post, mats.steel, "sign hook");
  const plate = [];
  plate.push(box(0.07, 0.85, 1.5, 0, -0.25, 0.55));
  addMerged(signPost, plate, mats.board, "sign plate");
  const mark = [];
  for (let i = 0; i < 3; i++) {
    mark.push(box(0.02, 0.1, 1.1, 0.05, -0.05 - i * 0.24, 0.55));
  }
  addMerged(signPost, mark, tint(mats, 4), "sign marks");
  return signPost;
}

/** Tyre stacks, drums and a dropped bumper between the rides. */
function clutter(parent, mats, rnd) {
  const tyres = [];
  const drums = [];
  const scrap = [];
  const spots = [
    [-1.0, -2.6],
    [0.2, 6.6],
    [-5.8, 1.4],
  ];
  for (const [x, z] of spots) {
    const n = 2 + Math.floor(rnd() * 3);
    for (let i = 0; i < n; i++) {
      tyres.push(
        new THREE.TorusGeometry(0.44, 0.16, 6, 16)
          .rotateX(Math.PI / 2)
          .translate(x + (rnd() - 0.5) * 0.18, 0.17 + i * 0.3, z + (rnd() - 0.5) * 0.18),
      );
    }
  }
  for (const [x, z] of [[-6.0, -0.3], [1.2, 2.0]]) {
    drums.push(tube(0.3, 0.3, 0.9, 12, x, 0.45, z));
  }
  // a bumper and a broken wheel leaning on the frame
  scrap.push(box(1.5, 0.16, 0.22, -5.6, 0.2, 2.0, 0.4, 0, 0.1));
  scrap.push(new THREE.TorusGeometry(0.4, 0.14, 5, 14).translate(-5.9, 0.4, -3.0));
  addMerged(parent, tyres, mats.tire, "yard tyres");
  addMerged(parent, drums, mats.drum, "yard drums");
  addMerged(parent, scrap, mats.scrap, "yard scrap");
}

/* ------------------------------------------------------------------ build */

/**
 * The Thrill Yard: the fair plot from `plan.js`, dressed as a salvage funfair.
 * Everything is built in the plot's own frame, +x facing the bowl, then stood
 * on the yard pad at `baseY`.
 */
export function buildFair(root, mats, { field, motion, baseY = 0 } = {}) {
  void field;
  const s = section("fair");
  const rnd = seeded(9021);

  const group = new THREE.Group();
  group.name = "thrill-yard";
  group.position.set(s.x, baseY, s.z);
  group.rotation.y = sectionYaw(s);
  root.add(group);

  // worn sawdust patch under the rides, so the plot reads as trodden ground
  const floor = [];
  floor.push(new THREE.CylinderGeometry(5.8, 6.0, 0.06, 40).scale(1, 1, 1.02).translate(-0.4, 0.03, 0.3));
  floor.push(new THREE.CylinderGeometry(2.6, 2.7, 0.05, 26).translate(0.6, 0.05, -0.4));
  addMerged(group, floor, mats.dirt, "fair floor");

  const wheel = ferrisWheel(group, mats, motion);
  shootingGallery(group, mats, rnd);
  dunkTank(group, mats);
  strengthTest(group, mats);
  cagePit(group, mats, rnd);
  ticketKiosk(group, mats);
  const sign = stringLights(group, mats, rnd);
  clutter(group, mats, rnd);
  motion?.addBob(sign, 1.4);

  return {
    group,
    wheel: wheel.wheel,
    sign,
    anchors: { wheelTop: wheel.top },
  };
}
