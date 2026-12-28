/**
 * The settlement plan: one ring (the fighting bowl) and six territories round
 * it, joined by a crooked covered midway. Everything here is plain numbers in
 * metres, so the builders, the level file and the tests all read the same plan.
 *
 * The site is the walled salvage yard from `mapWall.js`. The ring sits on the
 * roomiest ground inside it; each territory sits on a rectangle of its own,
 * clear of the wall, the ring and its neighbours.
 */
import * as THREE from "three";
import { POLY, GATES, distToEdge, insidePoly } from "./mapWall.js";

/** The bowl. `rTier` is the top of the seating, `rMid` the walkway round it. */
export const RING = {
  x: 7,
  z: -16,
  rPit: 6.4,
  rTier: 14.2,
  rFence: 15.4,
  rConcourse: 16.6,
  rMid: 18.2,
  halfMid: 1.5,
  rOuter: 20.0,
};

/**
 * The territories. `w` is the frontage, `d` the depth, and the front of every
 * plot looks at the ring. `kind` picks the builder that dresses it.
 */
export const SECTIONS = [
  {
    id: "bookmakers",
    name: "Bookmaker's Row",
    kind: "betting",
    x: 9,
    z: 10,
    w: 26,
    d: 8,
    blurb: "Six payout windows, a chalk odds wall and a cage behind bars.",
  },
  {
    id: "shops",
    name: "The Exchange",
    kind: "shop",
    x: -16,
    z: -9,
    w: 18,
    d: 8,
    blurb: "Water, parts, powder and hot food, all sold from welded stalls.",
  },
  {
    id: "fair",
    name: "The Thrill Yard",
    kind: "fair",
    x: 31,
    z: -3,
    w: 15,
    d: 13,
    blurb: "A rim-and-axle wheel, a shooting gallery, a dunk tank and a cage.",
  },
  {
    id: "funhouse",
    name: "The Crooked House",
    kind: "funhouse",
    x: -7,
    z: -38,
    w: 16,
    d: 9,
    blurb: "A leaning shack of tilted floors, mirrors and one long slide.",
  },
  {
    id: "camp",
    name: "The Camp",
    kind: "camp",
    x: 22,
    z: -36,
    w: 10,
    d: 9,
    blurb: "Tarps, cook fires and a water tower for the fighters and the crews.",
  },
  {
    id: "sump",
    name: "The Sump",
    kind: "sump",
    x: -31,
    z: 36,
    w: 9,
    d: 9,
    link: "alley",
    blurb: "The far pump house, reached by the long crooked alley.",
  },
];

/** The main approach: the North Gate road, straight to the ring's north door. */
export const AVENUE = {
  from: { x: 10.2, z: -63.4 },
  to: { x: RING.x, z: RING.z - RING.rOuter },
  width: 7,
};

/**
 * The showground: the big top, the sideshow tent and the run of the mirror
 * tunnel between them and Bookmaker's Row. The high bridge spans the gate road
 * up at the north end of the yard.
 */
export const SHOWGROUND = {
  bigTop: { x: 32, z: 25, r: 7 },
  sideshow: { x: 21, z: 31, r: 4 },
  tunnel: [
    { x: 23, z: 13.5 },
    { x: 27.4, z: 19.6 },
  ],
  bridge: [
    { x: -1.5, z: -40 },
    { x: 16, z: -37.5 },
  ],
};

/**
 * The Dark Carnival: big neon tents, a row of fake fronts and blacklight signs,
 * stood on the open ground between the territories. `r` is the ground the piece
 * needs, so the tests can check it against the bowl, the plots and the roads.
 */
export const CARNIVAL = {
  tents: [
    { id: "main", x: -7.4, z: 27.7, r: 8, eave: 4.8, peak: 14, paint: 0 },
    { id: "klown", x: 36.5, z: -25.6, r: 7, eave: 4.6, peak: 13, paint: 1 },
    { id: "blacklight", x: -24.4, z: -26, r: 6.4, eave: 4.2, peak: 11, paint: 2 },
  ],
  // fake fronts: flat painted walls on legs, the way a cheap show is dressed
  walls: [
    { id: "wall-a", x: -16, z: 25, yaw: 0.6, w: 8, h: 9 },
    { id: "wall-b", x: 1, z: 24, yaw: 0.4, w: 8, h: 9.5 },
    { id: "wall-c", x: -20, z: 31, yaw: 0.9, w: 7, h: 8.5 },
  ],
  // the klown mouth: a giant face the crowd walks into
  mouth: { id: "mouth", x: -19, z: -33, yaw: 1.2 },
  // blacklight signs on posts, over the roads and the carnival ground
  signs: [
    { id: "gate", x: 14.5, z: -50, yaw: 2.5, kind: "carnival", w: 6.4, h: 3.2 },
    { id: "funhouse", x: -17, z: -25, yaw: 2.2, kind: "funhouse", w: 3.6, h: 2.4 },
    { id: "freaks", x: 2, z: 19, yaw: 0.4, kind: "freaks", w: 3.6, h: 2.4 },
    { id: "hatchet", x: -14, z: 30, yaw: 0.7, kind: "hatchet", w: 3.2, h: 2.6 },
  ],
};

/**
 * The Grand Top: the one tent over the fighting bowl. Its roof is a vortex of
 * colour on eight masts stood on the fence round the tiers, so it reaches out
 * over the walkway and up far above every other tent and ride in the yard.
 * `r` is the eave radius, `eave` and `peak` the heights in metres, `mastR` the
 * ring the masts stand on and `orbY` the height of the mirrored orb hung in the
 * middle of the bowl.
 */
export const GRAND_TOP = {
  x: RING.x,
  z: RING.z,
  r: 20.6,
  eave: 19.6,
  peak: 40,
  mastR: 15.0,
  masts: 8,
  orbY: 24.5,
};

/**
 * The three big rides: a scrap big wheel, a helter-skelter and a wall of death.
 * They stand out past the midway where the ground is still free, tall enough to
 * be seen from the walkway over the plots. `r` is the ground each one needs.
 */
export const BIG_RIDES = [
  { id: "wheel", x: 37, z: -40, yaw: 0.9, r: 5.0 },
  { id: "helter", x: 11, z: 22, yaw: 0.4, r: 4.5 },
  { id: "wall", x: 23, z: -49, yaw: 0.2, r: 5.4 },
];

/**
 * The helter-skelter line. Out of the tower the chute drops onto the ring
 * walkway and runs a full lap of the bowl, calling at four stops like a local
 * service. `at` is a fraction of the lap, `from` the angle where it joins.
 */
export const HELTER_ROUTE = {
  radius: RING.rMid,
  laps: 1,
  from: Math.atan2(22 - RING.z, 11 - RING.x),
  top: 9.2,
  bottom: 3.2,
  stops: [
    { id: "carnival", at: 0.18 },
    { id: "fair", at: 0.43 },
    { id: "funhouse", at: 0.68 },
    { id: "gate", at: 0.93 },
  ],
  /**
   * The walkway is shut in four places: hoarding and wreck stand across the full
   * width of it between the stops, so the slide is the only way round. `at` is a
   * fraction of the lap, `kind` picks the dressing. `barrierSpan` is the width of
   * walkway each shut covers, inside edge to outside edge. Every shut keeps at
   * least `gateClear` metres of walkway between it and any gate in the bowl, so
   * no shut blocks a gate opening.
   */
  barriers: [
    { id: "gate-carnival", at: 0.061, kind: "fence" },
    { id: "carnival-fair", at: 0.32, kind: "wreck" },
    { id: "fair-funhouse", at: 0.574, kind: "fence" },
    { id: "funhouse-gate", at: 0.768, kind: "wreck" },
  ],
  gateClear: 5.0,
  barrierSpan: { inner: RING.rFence - 0.1, outer: RING.rOuter + 0.1 },
};

/**
 * The Klown Keep: a walled pen in the south-west of the yard with one locked
 * gate (it opens only when the riddle is answered while carrying the key that
 * lies under the big top), an open stage door on the east side and an open back
 * door on the south side. `w` and `d` are the outside sizes of the wall
 * rectangle, `gate` and `doors` are the openings.
 */
export const WARD = {
  id: "klown-keep",
  name: "The Klown Keep",
  x: -18.5,
  z: 43,
  w: 10,
  d: 11,
  wallH: 3.2,
  wallT: 0.4,
  gate: { id: "klown-gate", x: -18.5, z: 37.5, w: 4.0, h: 4.4, locked: true },
  doors: [
    { id: "east-door", x: -13.5, z: 45.5, w: 2.4, h: 2.8, side: "east" },
    { id: "back-door", x: -16.5, z: 48.5, w: 2.2, h: 2.6, side: "south" },
  ],
  // the oversized key lies on a crate inside the big top, near the tunnel stop
  key: { id: "big-top-key", x: 34.1, z: 23.2, y: 1.05 },
};

/**
 * The Tilted Teacup Exchange from WorldSmith: a cracked 30 ft porcelain teacup
 * on its side on a chipped saucer, west of the keep. The mouth opens toward the
 * yard (`yaw`), with a chain-ladder up to the rim, a 12 ft (3.66 m) counter, a
 * 4 ft teaspoon door bar and narrow aisles outside. `groundR` is the ground the
 * piece needs; `cupLen`, `cupR` and `saucerR` are the main sizes in metres.
 */
export const TEACUP = {
  id: "teacup-exchange",
  name: "The Tilted Teacup Exchange",
  x: -42,
  z: 43,
  yaw: 2.45,
  cupLen: 6.4,
  cupR: 2.42,
  saucerR: 4.4,
  counterH: 3.66,
  spoonLen: 1.22,
  groundR: 5.0,
  owner: 'Mags "Teeth" Volgrin',
};

/**
 * The Junkyard Carnival Klown block from WorldSmith: six klowns, 14 to 17 ft
 * tall (4.27 to 5.18 m), gaunt with whiplike limbs, a UV-white face, black
 * sockets, cyan eye pins, a pink/orange/cyan/lime hat, a striped suit, and a
 * cleaver or a mallet. `modelHeight` is the unscaled height of the figure in
 * `src/expansion.js`, so scale = height / modelHeight. Warden Morale: if the
 * warden head is hit or broken, each klown that can see or hear it makes a
 * DC 13 Wisdom save (+1) or panics for 60 s, repeating the save each 6 s turn.
 */
export const KLOWN_SPEC = {
  name: "Junkyard Carnival Klown",
  count: 6,
  modelHeight: 3.74,
  feet: { min: 14, max: 17 },
  metres: { min: 14 * 0.3048, max: 17 * 0.3048 },
  hats: ["pink", "orange", "cyan", "lime"],
  weapons: ["cleaver", "mallet"],
  heights: [4.3, 4.5, 4.7, 4.9, 5.15, 4.4],
  moraleDC: 13,
  wisSaveBonus: 1,
  panicSeconds: 60,
  turnSeconds: 6,
  senseRange: 18,
};

/**
 * The warden head on its post at the back of the keep. It is an object, not a
 * creature: AC 12, 24 hp, and each hit deals 8 damage, so it breaks on the
 * third hit. Each click rolls a d20 attack against AC 12: a roll of 12 or more
 * hits (a natural 20 always hits, a natural 1 always misses). A miss deals no
 * damage and triggers no Warden Morale save. Every hit and the breaking hit
 * trigger Warden Morale.
 */
export const WARDEN_HEAD = { ac: 12, hp: 24, hitDamage: 8 };

/** Warden head attack roll: a d20 against AC 12. True when the attack hits. */
export function wardenAttackHits(d20, ac = WARDEN_HEAD.ac) {
  return d20 === 20 || (d20 !== 1 && d20 >= ac);
}

/** Warden Morale save: d20 + Wisdom bonus (+1) against DC 13. */
export function wardenSave(d20, bonus = KLOWN_SPEC.wisSaveBonus, dc = KLOWN_SPEC.moraleDC) {
  return d20 + bonus >= dc;
}

/**
 * The Klownlock Gate puzzle from WorldSmith. The padlock wears the riddle; the
 * answer is "The key" and the oversized key from the big top must be carried.
 * A wrong answer or a bad pick triggers the teeth trap and the gate sulks for a
 * minute. After it is open, a second click trips the hidden mechanism: the
 * leaves snap shut, teeth bar the gate and it stays sealed for 10 minutes.
 */
export const GATE_PUZZLE = {
  title: "The Klownlock Gate of the Showground Big Top",
  intro: "NO FREE ENTRY, NO FREE EXIT, NO FUN WITHOUT A KEY.",
  whisper: "Riddle me in, riddle me out, sugar.",
  riddle:
    "I laugh without lungs, bite without hunger, and open only for the one who carries me home.",
  answer: "The key",
  wrong: ["A klown", "A padlock"],
  lockoutMs: 60000,
  sealMs: 600000,
  teethDamage: "2d6",
  saveDC: 14,
  reward:
    "a neon-circus cache worth 300 gp: junk jewellery, bottled fuel and a sealed ticket tin",
};

/**
 * Spiked pits closing the gaps round the keep: the west and east corridors,
 * the flank east of the gate and the two approaches to the back door.
 */
export const PITS = [
  { id: "pit-west", x: -25.05, z: 43.0, r: 1.3 },
  { id: "pit-east", x: -9.6, z: 40.5, r: 1.7 },
  { id: "pit-gate", x: -15.8, z: 35.0, r: 1.6 },
  { id: "pit-south-east", x: -7.8, z: 45.5, r: 1.7 },
  { id: "pit-south-west", x: -20.0, z: 50.3, r: 1.4 },
];

/**
 * Two neon blacklight coasters on the grit outside the moat, on the east and
 * south-west sides. `span` is half the track width, `height` the tall point of
 * the loop above the grit, `turns` whole circuits each 24 s loop.
 */
export const COASTERS = [
  { id: "bone-rattler", name: "THE BONE RATTLER", x: 79, z: 22, rot: 0.55, span: 10.5, height: 13, turns: 2, paint: "pink-cyan" },
  { id: "violet-comet", name: "THE VIOLET COMET", x: -66, z: 80, rot: -0.4, span: 10.5, height: 15, turns: 2, paint: "lime-violet" },
];

/** Track point of a coaster loop at phase t (0..1), in world metres. */
export function coasterPoint(site, t) {
  const a = t * Math.PI * 2;
  // a figure-eight plan, so the track crosses itself at two different heights
  const lx = site.span * Math.sin(a);
  const lz = site.span * 0.52 * Math.sin(2 * a);
  const y =
    2.4 +
    site.height * 0.58 * (0.5 - 0.5 * Math.cos(a - 0.6)) +
    1.7 * Math.pow(Math.sin(3 * a + 1), 2);
  const c = Math.cos(site.rot);
  const s = Math.sin(site.rot);
  return { x: site.x + lx * c - lz * s, y, z: site.z + lx * s + lz * c };
}

/**
 * The cartoon corner, in the bright flat ink of Cool World: a painted city front
 * at the north gate, doodle cards on posts round the yard, and a checkerboard
 * patch of floor. `r` is the ground each piece needs.
 */
export const COOL = {
  wall: { id: "coolwall", x: -1, z: -53, yaw: 0.12, w: 6.4, h: 5.2, r: 4.6 },
  doodles: [
    { id: "doodle-a", x: -12, z: -46, yaw: -0.5, r: 2.2 },
    { id: "doodle-b", x: 29, z: -42, yaw: 2.1, r: 2.2 },
    { id: "doodle-c", x: -28, z: -15, yaw: 0.8, r: 2.2 },
  ],
  plaza: { x: -1, z: -53, w: 9, d: 9 },
};

/** The long crooked alley from the Exchange to the far pump house. */
export const SUMP_ALLEY = [
  { x: -22, z: -8 },
  { x: -17, z: -2 },
  { x: -11, z: 7 },
  { x: -13, z: 15 },
  { x: -22, z: 23 },
  { x: -28, z: 30.5 },
];

/** Direction from the ring centre to a point, in radians. */
export function angleTo(x, z) {
  return Math.atan2(z - RING.z, x - RING.x);
}

/** Yaw that turns a group's local +x to face the ring from a territory. */
export function sectionYaw(s) {
  return Math.atan2(-(RING.z - s.z), RING.x - s.x);
}

/**
 * A point in a territory's own frame. `u` runs across the frontage, `v` runs
 * from the back (negative) to the front (positive, at `d / 2`).
 */
export function sectionPoint(s, u, v) {
  const yaw = sectionYaw(s);
  const c = Math.cos(yaw);
  const sn = Math.sin(yaw);
  return { x: s.x + c * v + sn * u, z: s.z - sn * v + c * u };
}

/** The four corners of a territory, in world metres. */
export function sectionCorners(s) {
  const out = [];
  for (const u of [-s.w / 2, s.w / 2]) {
    for (const v of [-s.d / 2, s.d / 2]) out.push(sectionPoint(s, u, v));
  }
  return out;
}

/** The middle of a territory's front, where its door opens on the midway. */
export function frontPoint(s) {
  return sectionPoint(s, 0, s.d / 2);
}

/** A point on the ring's midway walkway, at an angle. */
export function ringPoint(angle, r = RING.rMid) {
  return { x: RING.x + Math.cos(angle) * r, z: RING.z + Math.sin(angle) * r };
}

/** Where a territory meets the midway, and how far the two are apart. */
export function portalOf(s) {
  const angle = angleTo(s.x, s.z);
  const p = ringPoint(angle);
  const f = frontPoint(s);
  return {
    id: s.id,
    angle,
    at: p,
    door: f,
    gap: Math.hypot(f.x - p.x, f.z - p.z),
  };
}

/**
 * The six plot doors are shut on the ring side. Each territory opens onto the
 * ring by a crooked door run, and a shut stands at the plot front where that run
 * ends, so no plot gives a way round the walkway. `ry` turns the shut across the
 * frontage, `len` is the width of doorway it closes and `kind` picks the
 * dressing. The gate avenue is not shut: it is the way into the yard.
 */
export const PORTAL_SHUTS = SECTIONS.map((s, i) => {
  const p = portalOf(s);
  const yaw = sectionYaw(s);
  return {
    id: s.id,
    // a little in front of the plot frontage, on the walkway side
    x: p.door.x - Math.cos(yaw) * 0.25,
    z: p.door.z + Math.sin(yaw) * 0.25,
    ry: yaw - Math.PI / 2,
    len: 3.2,
    kind: i % 2 ? "wreck" : "fence",
  };
});

/** The ring's north door, where the gate avenue comes in. */
export const NORTH_DOOR = {
  angle: angleTo(AVENUE.from.x, AVENUE.from.z),
  ...ringPoint(angleTo(AVENUE.from.x, AVENUE.from.z)),
};

/** The gate that the avenue starts from. */
export const MAIN_GATE = GATES.find((g) => g.main);

/**
 * Every gate opening on the bowl: the six plot portals and the north gate where
 * the avenue comes in. A shut on the walkway keeps clear of all of them.
 */
export const BOWL_GATES = SECTIONS.map((s) => ({ id: s.id, angle: portalOf(s).angle })).concat([
  { id: "north-gate", angle: NORTH_DOOR.angle },
]);

/** Section lookup by id. */
export function section(id) {
  const found = SECTIONS.find((s) => s.id === id);
  if (!found) throw new Error(`no section called ${id}`);
  return found;
}

/**
 * The bowl, the roads, the showground and the bridge as `{ x, z, r }` circles.
 * The plots are left out: they are rectangles, and `plotGap` measures them.
 */
export function roadCircles() {
  const circles = [];
  // the gate road and the alley are walked ground, so nothing is parked on them
  const along = (points, step, r) => {
    for (let i = 0; i < points.length - 1; i++) {
      const a = points[i];
      const b = points[i + 1];
      const len = Math.hypot(b.x - a.x, b.z - a.z);
      const steps = Math.max(1, Math.round(len / step));
      for (let k = 0; k <= steps; k++) {
        const t = k / steps;
        circles.push({ x: a.x + (b.x - a.x) * t, z: a.z + (b.z - a.z) * t, r });
      }
    }
  };
  along([AVENUE.from, AVENUE.to], 6, AVENUE.width * 0.62);
  along(SUMP_ALLEY, 6, 2.4);
  // the showground and the high bridge
  circles.push({ x: SHOWGROUND.bigTop.x, z: SHOWGROUND.bigTop.z, r: SHOWGROUND.bigTop.r + 3.2 });
  circles.push({ x: SHOWGROUND.sideshow.x, z: SHOWGROUND.sideshow.z, r: SHOWGROUND.sideshow.r + 2.6 });
  along(SHOWGROUND.tunnel, 4, 4.2);
  along(SHOWGROUND.bridge, 4, 4);
  return circles;
}

/**
 * Everything a builder must keep clear of when it scatters loose scrap, as
 * circles of `{ x, z, r }`: the bowl, every territory and the roads.
 */
export function reservedCircles() {
  const circles = [{ x: RING.x, z: RING.z, r: RING.rOuter + 1.2 }];
  for (const s of SECTIONS) {
    circles.push({ x: s.x, z: s.z, r: Math.hypot(s.w, s.d) / 2 + 1.5 });
  }
  return circles.concat(roadCircles());
}

/** How close a point comes to a territory's plot, in metres. 0 when on it. */
export function plotGap(x, z) {
  let best = Infinity;
  for (const s of SECTIONS) {
    const yaw = sectionYaw(s);
    const c = Math.cos(yaw);
    const sn = Math.sin(yaw);
    const dx = x - s.x;
    const dz = z - s.z;
    const u = sn * dx + c * dz;
    const v = c * dx - sn * dz;
    const du = Math.max(0, Math.abs(u) - s.w / 2);
    const dv = Math.max(0, Math.abs(v) - s.d / 2);
    best = Math.min(best, Math.hypot(du, dv));
  }
  return best;
}

/**
 * True when a piece needing `room` metres of ground can stand at (x, z): on the
 * pad, off the wall, off every plot measured as a rectangle, off the bowl and off
 * the roads. Loose ground is checked by shape, not by a circle drawn round a plot.
 */
export function openGround(x, z, room = 0) {
  const p = flat({ x, z });
  if (!insidePoly(p, POLY)) return false;
  if (distToEdge(p, POLY) < room + 3) return false;
  if (plotGap(x, z) < room + 1) return false;
  return isFree(x, z, [{ x: RING.x, z: RING.z, r: RING.rOuter + 1.2 }].concat(roadCircles()), room);
}

/** True when a point keeps `margin` metres clear of every reserved circle. */
export function isFree(x, z, circles, margin = 0) {
  for (const c of circles) {
    if (Math.hypot(x - c.x, z - c.z) < c.r + margin) return false;
  }
  return true;
}

/** Map points are 2D, so the yard geometry reads z as y. */
const flat = (p) => new THREE.Vector2(p.x, p.z);

/** How much room a territory has to the wall at its tightest corner. */
export function sectionClearance(s) {
  let min = Infinity;
  for (const p of sectionCorners(s)) {
    min = Math.min(min, distToEdge(flat(p), POLY));
  }
  return min;
}

/** True when a point is inside the walled yard. */
export function onPad(x, z) {
  return insidePoly(flat({ x, z }), POLY);
}

/** The settlement as one line, for the HUD and the level file. */
export function planSummary() {
  return {
    ring: { x: RING.x, z: RING.z, rTier: RING.rTier },
    sections: SECTIONS.map((s) => ({
      id: s.id,
      name: s.name,
      kind: s.kind,
      x: s.x,
      z: s.z,
      w: s.w,
      d: s.d,
      yaw: sectionYaw(s),
      clearance: sectionClearance(s),
      portal: portalOf(s),
    })),
    avenue: AVENUE,
    sumpAlley: SUMP_ALLEY,
  };
}
