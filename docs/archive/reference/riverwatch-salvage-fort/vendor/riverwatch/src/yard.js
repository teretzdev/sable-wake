import * as THREE from "three";
import { POLY, GATES, closestOnPath, outwardNormal, insidePoly, distToEdge } from "./mapWall.js";
import { box, addMerged } from "./parts.js";

// The yard plan. The circuit is a design, and so is what stands inside it: a
// ring road just inside the wall, a gate spur onto the ring from every opening,
// one street from the main gate to the muster yard, and stock in straight rows
// either side. Bales go north-east, stores north-west, the works south-west and
// scrap south-east, each in rows set out on the same grid, so the whole place
// reads as a yard laid out by someone, not a field of junk dropped from a lorry.
//
// Everything here is metres on the plan. Nothing depends on chance, so every
// rebuild puts the same rack in the same place.

/** Middle of the circuit, where the muster yard and its cairn stand. */
export const CENTRE = POLY.reduce((acc, p) => acc.add(p), new THREE.Vector2()).multiplyScalar(
  1 / POLY.length,
);

/* --------------------------------------------------------------- the roads */

/** The ring road hugs the wall: this is its width, measured in from the foot. */
const RING_NEAR = 11;
const RING_FAR = 15;
export const RING = { near: RING_NEAR, far: RING_FAR, width: RING_FAR - RING_NEAR };

/** The muster yard: a drill square with the cairn at its middle. */
const MUSTER_W = 22;
const MUSTER_D = 16;
export const MUSTER = {
  x0: CENTRE.x - MUSTER_W / 2,
  x1: CENTRE.x + MUSTER_W / 2,
  z0: CENTRE.y - MUSTER_D / 2,
  z1: CENTRE.y + MUSTER_D / 2,
};

/**
 * A spur runs from just inside each gate to the near edge of the ring road, so
 * a truck leaving any gate reaches the road that circles the yard.
 */
export const GATE_SPURS = GATES.map((g) => {
  const { point, dir } = closestOnPath(POLY, g.at);
  const inward = outwardNormal(point, dir).multiplyScalar(-1);
  // from just inside the opening to the near edge of the ring road
  const from = point.clone().addScaledVector(inward, 1.2);
  const to = point.clone().addScaledVector(inward, RING_NEAR + 0.6);
  return {
    gate: g.name,
    from,
    to,
    width: g.main ? 7.0 : 5.6,
    yaw: Math.atan2(-inward.y, inward.x),
  };
});

/**
 * The one street inside the wall: from the main gate to the north edge of the
 * muster yard, where the whole yard can form up. The other gates open onto the
 * ring road.
 */
const mainGate = GATES.find((g) => g.main);
const mainOn = closestOnPath(POLY, mainGate.at);
const mainInward = outwardNormal(mainOn.point, mainOn.dir).multiplyScalar(-1);
const avenueFrom = mainOn.point.clone().addScaledVector(mainInward, mainGate.radius + 1.2);
const avenueDir = CENTRE.clone().sub(avenueFrom).normalize();
let avenueRun = 0;
while (avenueRun < avenueFrom.distanceTo(CENTRE) + MUSTER_W) {
  const p = avenueFrom.clone().addScaledVector(avenueDir, avenueRun);
  if (p.x > MUSTER.x0 && p.x < MUSTER.x1 && p.y > MUSTER.z0 && p.y < MUSTER.z1) break;
  avenueRun += 0.25;
}
const avenueTo = avenueFrom.clone().addScaledVector(avenueDir, avenueRun);
export const AVENUE = {
  gate: mainGate.name,
  from: avenueFrom,
  to: avenueTo,
  width: 6.2,
  yaw: Math.atan2(-avenueDir.y, avenueDir.x),
};

/* ------------------------------------------------------------------ zones */

/**
 * What each quarter of the yard is for. The works takes the south-west, where
 * the cranes and the shed stand; scrap the south-east, by the South Gate; the
 * bale yard the north-east; the stores the north-west.
 */
export const ZONES = [
  { kind: "bales", area: "north-east", x: "east", z: "north" },
  { kind: "stores", area: "north-west", x: "west", z: "north" },
  { kind: "works", area: "south-west", x: "west", z: "south" },
  { kind: "scrap", area: "south-east", x: "east", z: "south" },
];

const faceCentre = (p) => Math.atan2(-(CENTRE.y - p.y), CENTRE.x - p.x);
const at = (x, z) => new THREE.Vector2(x, z);

/* --------------------------------------------------------------- fixtures */

/** Two yard cranes in the works, loading between the yards. */
export const CRANE_SPOTS = [
  { at: at(-10, 22), id: "yard-crane-0" },
  { at: at(-4, 26), id: "yard-crane-1" },
].map((spot) => ({ ...spot, yaw: faceCentre(spot.at) }));

/** Heavy cranes the war party brings in, on the works, the scrap yard and the bales. */
export const WAR_CRANE_SPOTS = [at(-28, 12), at(22, 4), at(12, -16)].map((spot, i) => ({
  at: spot,
  yaw: faceCentre(spot),
  id: `work-crane-${i}`,
}));

/** The war party's motor pool: four gun trucks on the works apron. */
export const LAAGER = { at: at(-20, 4), yaw: faceCentre(at(-20, 4)) };

/** The works shed: an open lean-to over the bench, where the yard is mended. */
export const WORKSHOP = { at: at(-20, 16), yaw: faceCentre(at(-20, 16)) };

/** Loose crate stacks on the works apron, between the shed and the cranes. */
export const CRATE_SPOTS = [at(-16, 20), at(-7, 18), at(-9, 9), at(-14, 10), at(-3, 21)].map(
  (spot) => ({
  at: spot,
  yaw: faceCentre(spot),
}));

/** Spare flamethrower trailers, under cover in the fuel compound. */
export const SPARE_FLAMERS = [at(-10, -10), at(-6, -14)];

/** A fenced fuel compound in the north-west stores, with one gate to the yard. */
export const FENCE = {
  x0: -14,
  x1: -4,
  z0: -16,
  z1: -7,
  height: 2.15,
  gate: { z: -11, width: 3.2 },
};

/**
 * Two concrete strongpoints with different jobs and shapes: a low store bunker
 * by the works, and a small pillbox watching the muster yard.
 */
export const BUNKERS = [
  { at: at(-6, 16), w: 6.0, d: 4.2, h: 2.4, kind: "bunker", name: "works bunker" },
  { at: at(15.2, 6), w: 3.8, d: 3.8, h: 1.8, kind: "pillbox", name: "muster pillbox" },
].map((b) => ({
  ...b,
  // the door faces the yard: the bunker's local +z points at the centre
  yaw: Math.atan2(CENTRE.x - b.at.x, CENTRE.y - b.at.y),
}));

/** Jersey barriers down both kerbs of the main street, near the muster yard. */
function barrierSide(side) {
  const off = new THREE.Vector2(Math.sin(AVENUE.yaw), Math.cos(AVENUE.yaw)).multiplyScalar(
    side * (AVENUE.width / 2 + 1.0),
  );
  // both lines run from the first clear bay to the mouth of the muster yard
  const run = AVENUE.to.clone().sub(AVENUE.from);
  return {
    from: AVENUE.from.clone().addScaledVector(run, 0.52).add(off),
    to: AVENUE.from.clone().addScaledVector(run, 0.95).add(off),
  };
}

export const BARRIER_LINES = [
  { name: "main street west", ...barrierSide(-1), count: 5 },
  { name: "main street east", ...barrierSide(1), count: 5 },
];

/** Standing water where the ground never dries, on the river side. */
export const PONDS = [at(30, -6), at(26, -14)];

/** Spoil mounds at the back of the works. */
export const MOUND_SPOTS = [at(-24, 20), at(-2, 28)];

/** A watchtower beside four of the gates, set back behind the ring road. */
export const WATCH_SPOTS = ["North Gate", "The Old Bridge", "South Gate", "West Gate"].map((name) => {
  const g = GATES.find((q) => q.name === name);
  const { point, dir } = closestOnPath(POLY, g.at);
  const out = outwardNormal(point, dir);
  const spot = point
    .clone()
    .addScaledVector(out, -17)
    .addScaledVector(dir, g.radius + 4.2);
  return { gate: name, at: spot, yaw: Math.atan2(-out.y, out.x) };
});

/* ------------------------------------------------------------------ stock */

const GRID_X = 6.8;
const GRID_Z = 6.0;
const WALL_CLEAR = 16.8;
const MUSTER_CLEAR = 2.5;

function distToSegment(p, a, b) {
  const ab = b.clone().sub(a);
  const t = Math.max(0, Math.min(1, p.clone().sub(a).dot(ab) / Math.max(ab.lengthSq(), 1e-6)));
  return a.clone().addScaledVector(ab, t).distanceTo(p);
}

// every fixed fixture keeps the stock off it, with room to work round it
const RESERVED = [
  ...CRANE_SPOTS.map((c) => ({ at: c.at, r: 4.3 })),
  ...WAR_CRANE_SPOTS.map((c) => ({ at: c.at, r: 4.3 })),
  ...CRATE_SPOTS.map((c) => ({ at: c.at, r: 3 })),
  ...WATCH_SPOTS.map((c) => ({ at: c.at, r: 4 })),
  ...MOUND_SPOTS.map((c) => ({ at: c, r: 5 })),
  ...PONDS.map((c) => ({ at: c, r: 4 })),
  ...BUNKERS.map((b) => ({ at: b.at, r: Math.hypot(b.w / 2, b.d / 2) + 1.6 })),
  { at: LAAGER.at, r: 7.5 },
  { at: WORKSHOP.at, r: 5.8 },
];

/** A cell's block reaches a little further than its centre, so keep a margin. */
const RESERVE_PAD = 3.6;

function cellFits(p) {
  if (!insidePoly(p, POLY)) return false;
  if (distToEdge(p, POLY) < WALL_CLEAR) return false;
  if (
    p.x > MUSTER.x0 - MUSTER_CLEAR &&
    p.x < MUSTER.x1 + MUSTER_CLEAR &&
    p.y > MUSTER.z0 - MUSTER_CLEAR &&
    p.y < MUSTER.z1 + MUSTER_CLEAR
  ) {
    return false;
  }
  for (const spur of GATE_SPURS) {
    if (distToSegment(p, spur.from, spur.to) < spur.width / 2 + 2) return false;
  }
  if (distToSegment(p, AVENUE.from, AVENUE.to) < AVENUE.width / 2 + RESERVE_PAD) return false;
  // the fuel compound needs a working strip round the fence, not just a line
  const fdx = Math.max(FENCE.x0 - p.x, 0, p.x - FENCE.x1);
  const fdz = Math.max(FENCE.z0 - p.y, 0, p.y - FENCE.z1);
  if (Math.hypot(fdx, fdz) < RESERVE_PAD) return false;
  return !RESERVED.some((spot) => spot.at.distanceTo(p) < spot.r + RESERVE_PAD);
}

function zoneOf(p) {
  if (p.y < CENTRE.y) return p.x >= CENTRE.x ? "bales" : "stores";
  return p.x >= CENTRE.x - 4 ? "scrap" : "works";
}

export const CELLS = [];
for (let i = -9; i <= 9; i++) {
  for (let j = -9; j <= 9; j++) {
    const p = new THREE.Vector2(CENTRE.x + i * GRID_X, CENTRE.y + j * GRID_Z);
    if (!cellFits(p)) continue;
    const kind = zoneOf(p);
    CELLS.push({ at: p, kind, yaw: 0 });
  }
}

/* ------------------------------------------------------------------ floor */

/** The ring road as a ribbon that follows the wall, sampled every 1.6 m. */
function ringRoadGeometry(y) {
  const near = [];
  const far = [];
  const step = 1.6;
  for (let i = 0; i < POLY.length; i++) {
    const a = POLY[i];
    const b = POLY[(i + 1) % POLY.length];
    const dir = b.clone().sub(a).normalize();
    const len = a.distanceTo(b);
    for (let s = 0; s < len; s += step) {
      const p = a.clone().addScaledVector(dir, s);
      const out = outwardNormal(p, dir);
      near.push(new THREE.Vector2(p.x - out.x * RING_NEAR, p.y - out.y * RING_NEAR));
      far.push(new THREE.Vector2(p.x - out.x * RING_FAR, p.y - out.y * RING_FAR));
    }
  }
  const pos = [];
  for (let i = 0; i < near.length; i++) {
    const j = (i + 1) % near.length;
    const a = near[i];
    const b = near[j];
    const c = far[j];
    const d = far[i];
    pos.push(a.x, y, a.y, b.x, y, b.y, c.x, y, c.y);
    pos.push(a.x, y, a.y, c.x, y, c.y, d.x, y, d.y);
  }
  const geo = new THREE.BufferGeometry();
  geo.setAttribute("position", new THREE.Float32BufferAttribute(pos, 3));
  geo.computeVertexNormals();
  return geo;
}

/** The yard floor: the ring road, the gate spurs and the muster yard. */
export function buildYardFloor(scene, mats, baseY) {
  const track = mats.track.clone();
  track.side = THREE.DoubleSide;

  const ring = new THREE.Mesh(ringRoadGeometry(baseY + 0.035), track);
  ring.name = "ring road";
  ring.receiveShadow = true;
  scene.add(ring);

  const roads = [];
  for (const spur of GATE_SPURS) {
    const mid = spur.from.clone().add(spur.to).multiplyScalar(0.5);
    const len = spur.from.distanceTo(spur.to);
    roads.push(box(len, 0.07, spur.width, mid.x, baseY + 0.02, mid.y, spur.yaw));
  }
  const avenueMid = AVENUE.from.clone().add(AVENUE.to).multiplyScalar(0.5);
  roads.push(
    box(
      AVENUE.from.distanceTo(AVENUE.to),
      0.07,
      AVENUE.width,
      avenueMid.x,
      baseY + 0.025,
      avenueMid.y,
      AVENUE.yaw,
    ),
  );
  addMerged(scene, roads, track, "gate spurs and main street");

  const muster = new THREE.Mesh(new THREE.BoxGeometry(MUSTER_W, 0.08, MUSTER_D), track);
  muster.name = "muster yard";
  muster.position.set(CENTRE.x, baseY + 0.04, CENTRE.y);
  muster.receiveShadow = true;
  scene.add(muster);

  // the road edges: a low kerb of crushed scrap so the roads read on the plan
  const kerbs = [];
  const kerbPair = (yaw, width, from, to, shorten = 0) => {
    const off = new THREE.Vector2(Math.sin(yaw), Math.cos(yaw));
    for (const side of [-1, 1]) {
      const a = from.clone().addScaledVector(off, (width / 2) * side);
      const b = to
        .clone()
        .addScaledVector(off, (width / 2) * side)
        .addScaledVector(to.clone().sub(from).normalize(), -shorten);
      const mid = a.clone().add(b).multiplyScalar(0.5);
      kerbs.push(box(a.distanceTo(b), 0.16, 0.34, mid.x, baseY + 0.1, mid.y, yaw));
    }
  };
  for (const spur of GATE_SPURS) kerbPair(spur.yaw, spur.width, spur.from, spur.to);
  kerbPair(AVENUE.yaw, AVENUE.width, AVENUE.from, AVENUE.to, 1.4);
  addMerged(scene, kerbs, mats.scrap, "road kerbs");
}
