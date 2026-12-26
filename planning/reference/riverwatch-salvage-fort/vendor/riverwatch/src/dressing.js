import * as THREE from "three";
import { box, tube, addMerged } from "./parts.js";
import { seeded } from "./textures.js";
import { BUNKERS, FENCE, BARRIER_LINES } from "./yard.js";

/**
 * The yard's fixed furniture: a chain-link fuel compound, Jersey barriers down
 * the main street and two concrete strongpoints. These are plan elements, so
 * their positions live in `yard.js`; this module only builds them.
 */

const TAU = Math.PI * 2;

/* ---------------------------------------------------------------- the fence */

function fencePanel(length, height, mats) {
  const geo = new THREE.PlaneGeometry(length, height);
  // keep the mesh squares the same size on every run, whatever its length
  const uv = geo.attributes.uv;
  for (let i = 0; i < uv.count; i++) {
    uv.setXY(i, uv.getX(i) * (length / 1.6), uv.getY(i) * (height / 1.6));
  }
  const mesh = new THREE.Mesh(geo, mats.chainlink);
  mesh.name = "chain-link panel";
  return mesh;
}

/** One straight run of fence, with posts, a top rail and a concrete kerb. */
function fenceRun(parent, mats, p0, p1, baseY) {
  const run = p1.clone().sub(p0);
  const len = run.length();
  const yaw = Math.atan2(-run.y, run.x);
  const mid = p0.clone().add(p1).multiplyScalar(0.5);
  const H = FENCE.height;

  const steel = [];
  const concrete = [];
  const posts = Math.max(1, Math.round(len / 2.4));
  for (let i = 0; i <= posts; i++) {
    const p = p0.clone().lerp(p1, i / posts);
    steel.push(box(0.08, H + 0.15, 0.08, p.x, baseY + (H + 0.15) / 2, p.y));
  }
  steel.push(box(len, 0.06, 0.06, mid.x, baseY + H - 0.02, mid.y, yaw));
  // a concrete kerb grounds the mesh and keeps the line readable on the plan
  concrete.push(box(len + 0.2, 0.18, 0.34, mid.x, baseY + 0.09, mid.y, yaw));
  addMerged(parent, steel, mats.steel, "fence frame");
  addMerged(parent, concrete, mats.concrete, "fence kerb");

  const panel = fencePanel(len, H - 0.1, mats);
  panel.position.set(mid.x, baseY + H / 2 + 0.02, mid.y);
  panel.rotation.y = yaw;
  parent.add(panel);
}

/** A gate leaf hung on the south post and swung open, plus the gate posts. */
function fenceGate(parent, mats, at, baseY) {
  const H = FENCE.height;
  const W = FENCE.gate.width - 0.25;
  const leaf = fencePanel(W, H - 0.15, mats);
  const frame = [];
  frame.push(box(0.08, H, 0.08, 0, baseY + H / 2, 0));
  frame.push(box(0.08, H, 0.08, W, baseY + H / 2, 0));
  frame.push(box(W, 0.06, 0.06, W / 2, baseY + H - 0.05, 0));

  const group = new THREE.Group();
  // hinge on the south post, with the leaf running north until it is swung in
  group.position.set(at.x, 0, at.y - FENCE.gate.width / 2);
  group.rotation.y = -Math.PI / 2 + 0.5;
  group.name = "compound gate";
  leaf.position.set(W / 2, H / 2, 0);
  group.add(leaf);
  addMerged(group, frame, mats.steel, "gate frame");
  parent.add(group);

  // gate posts, a little heavier than the line posts
  addMerged(
    parent,
    [
      box(0.12, H + 0.4, 0.12, at.x, baseY + (H + 0.4) / 2, at.y - FENCE.gate.width / 2),
      box(0.12, H + 0.4, 0.12, at.x, baseY + (H + 0.4) / 2, at.y + FENCE.gate.width / 2),
    ],
    mats.steel,
    "gate posts",
  );
}

/** Fuel drums on a concrete pad in the north-west corner of the compound. */
function buildCompoundStore(parent, mats, baseY) {
  addMerged(
    parent,
    [box(2.9, 0.12, 2.0, -12.15, baseY + 0.06, -14.55)],
    mats.concrete,
    "drum pad",
  );
  const drums = [];
  for (const x of [-13.0, -12.1, -11.2]) {
    for (const z of [-15.0, -14.1]) {
      drums.push(tube(0.29, 0.29, 0.88, 14, x, baseY + 0.56, z));
    }
  }
  addMerged(parent, drums, mats.drum, "fuel drums");
}

export function buildFence(scene, mats, baseY) {
  const group = new THREE.Group();
  group.name = "fuel compound fence";
  const { x0, x1, z0, z1, gate } = FENCE;
  const P = (x, z) => new THREE.Vector2(x, z);

  // south and north sides run the full width
  fenceRun(group, mats, P(x0, z0), P(x1, z0), baseY);
  fenceRun(group, mats, P(x0, z1), P(x1, z1), baseY);
  // west side is closed; the east side is split by the gate
  fenceRun(group, mats, P(x0, z0), P(x0, z1), baseY);
  fenceRun(group, mats, P(x1, z0), P(x1, gate.z - gate.width / 2), baseY);
  fenceRun(group, mats, P(x1, gate.z + gate.width / 2), P(x1, z1), baseY);
  fenceGate(group, mats, P(x1, gate.z), baseY);
  buildCompoundStore(group, mats, baseY);

  scene.add(group);
}

/* ------------------------------------------------------------- the barriers */

/** Jersey barrier blocks in one merged mesh: base, sloping body and top. */
export function buildBarriers(scene, mats, baseY) {
  const blocks = [];
  for (const line of BARRIER_LINES) {
    const run = line.to.clone().sub(line.from);
    const yaw = Math.atan2(-run.y, run.x);
    for (let i = 0; i < line.count; i++) {
      const p = line.from.clone().addScaledVector(run, (i + 0.5) / line.count);
      blocks.push(box(2.4, 0.3, 0.62, p.x, baseY + 0.15, p.y, yaw));
      blocks.push(box(2.3, 0.45, 0.44, p.x, baseY + 0.52, p.y, yaw));
      blocks.push(box(2.2, 0.45, 0.3, p.x, baseY + 0.92, p.y, yaw));
    }
  }
  addMerged(scene, blocks, mats.concrete, "jersey barriers");
}

/* -------------------------------------------------------------- the bunkers */

/**
 * A concrete strongpoint: slab, thick walls, a steel door and an earth roof.
 * The pillbox is the same build, lower, with a firing slit instead of a door.
 */
function buildBunker(scene, mats, spec, baseY, index) {
  const rnd = seeded(1200 + index);
  const { w, d, h } = spec;
  const T = 0.34;
  const group = new THREE.Group();
  group.position.set(spec.at.x, baseY, spec.at.y);
  group.rotation.y = spec.yaw;
  group.name = spec.name;

  const concrete = [];
  const steel = [];
  const dirt = [];

  // slab and walls
  concrete.push(box(w + 0.6, 0.28, d + 0.6, 0, 0.14, 0));
  concrete.push(box(w, h, T, 0, h / 2 + 0.28, -d / 2 + T / 2));
  concrete.push(box(T, h, d, -w / 2 + T / 2, h / 2 + 0.28, 0));
  concrete.push(box(T, h, d, w / 2 - T / 2, h / 2 + 0.28, 0));

  if (spec.kind === "pillbox") {
    // front wall with a firing slit, and a flat roof
    concrete.push(box(w, 0.7, T, 0, 0.63, d / 2 - T / 2));
    concrete.push(box(w, 0.55, T, 0, h + 0.01, d / 2 - T / 2));
    steel.push(box(w - 0.9, 0.26, 0.12, 0, 1.32, d / 2 - 0.02)); // dark slit
    steel.push(box(0.9, 1.4, 0.1, 0, 0.98, -d / 2 - 0.04)); // rear door
    concrete.push(box(w + 0.4, 0.22, d + 0.4, 0, h + 0.39, 0));
  } else {
    // front wall with a door opening, and a roof slab under the earth
    const door = 1.2;
    const seg = (w - door) / 2;
    for (const s of [-1, 1]) {
      concrete.push(box(seg, h, T, s * (door / 2 + seg / 2), h / 2 + 0.28, d / 2 - T / 2));
    }
    concrete.push(box(door + 0.3, 0.45, T, 0, h + 0.06, d / 2 - T / 2));
    concrete.push(box(w + 0.8, 0.22, d + 0.8, 0, h + 0.39, 0));
    // a steel door, shut, on a concrete apron
    steel.push(box(1.15, 1.85, 0.12, 0, 1.2, d / 2 - 0.02));
    concrete.push(box(3.2, 0.12, 2.2, 0, 0.06, d / 2 + 1.1));
    concrete.push(box(1.5, 0.16, 0.55, 0, 0.08, d / 2 + 0.28)); // threshold step
    // a low earth lid, inset from the roof edge so the concrete rim still reads
    const earth = new THREE.Mesh(new THREE.SphereGeometry(1, 18, 9, 0, TAU, 0, Math.PI / 2), mats.dirt);
    earth.scale.set(w * 0.4, 0.36, d * 0.42);
    earth.position.set(0, h + 0.5, 0);
    earth.name = "bunker earth roof";
    earth.castShadow = true;
    earth.receiveShadow = true;
    group.add(earth);
    steel.push(tube(0.1, 0.1, 1.3, 8, w * 0.3, h + 1.2, -d * 0.2));
  }

  // sandbags stacked on the apron corners, clear of the doorway
  const bags = [];
  for (const side of [-1, 1]) {
    for (let i = 0; i < 6; i++) {
      const x = side * (1.5 + (i % 2) * 0.55);
      const y = 0.36 + Math.floor(i / 2) * 0.24;
      bags.push(box(0.55, 0.22, 0.36, x, y, d / 2 + 1.0 + (i % 3) * 0.12, side * -0.12 + (rnd() - 0.5) * 0.25));
    }
  }
  addMerged(group, concrete, mats.concrete, "bunker concrete");
  addMerged(group, steel, mats.steel, "bunker steel");
  addMerged(group, bags, mats.dirt, "sandbags");
  scene.add(group);
}

export function buildBunkers(scene, mats, baseY) {
  BUNKERS.forEach((spec, i) => buildBunker(scene, mats, spec, baseY, i));
}

/** One call for the whole dressing pass. */
export function buildDressing(scene, mats, baseY) {
  buildFence(scene, mats, baseY);
  buildBarriers(scene, mats, baseY);
  buildBunkers(scene, mats, baseY);
}
