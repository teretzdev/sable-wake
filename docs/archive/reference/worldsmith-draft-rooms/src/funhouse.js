import * as THREE from "three";
import { seeded } from "./textures.js";
import { box, strut, addMerged } from "./parts.js";
import {
  RING,
  SECTIONS,
  section,
  sectionYaw,
  portalOf,
  ringPoint,
  angleTo,
  SUMP_ALLEY,
  NORTH_DOOR,
} from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The funhouse territory: the crooked house on its own plot, and the crooked
 * midway that ties every other territory together.
 *
 * The midway is one covered walkway all the way round the bowl, at
 * `RING.rMid`. Nothing on it is square: the posts lean, the roofs pitch at
 * different angles, the lintels hang out of level, mirrors face the crowd and
 * bare bulbs sag on slack wire. Every territory opens onto it through a bent
 * frame, and the long crooked alley runs off it to the far pump house, so the
 * whole settlement is joined by fairground trickery rather than by streets.
 */
export function buildFunhouse(root, mats, { motion, baseY = 0 } = {}) {
  const rnd = seeded(8123);

  const paints = ["#6b5a44", "#5a4a3f", "#7a6a4c", "#4d4a44"].map((hex) => {
    const m = mats.paint.clone();
    m.color.set(hex);
    return m;
  });
  const paint = () => paints[Math.floor(rnd() * paints.length)];

  // fairground paint: gloss colours for the posts, the trim and the slide, so
  // the funhouse territory reads as painted board and not as bare timber
  const CANDY = ["#ff4fa3", "#31d6ff", "#ffd23f", "#7bff6a", "#ff7a3d", "#b46bff"];
  const candyMats = CANDY.map((hex) => {
    const m = mats.satin.clone();
    m.color.set(hex);
    m.name = "paint";
    return m;
  });
  const candy = (i = 0) => candyMats[Math.abs(Math.round(i)) % candyMats.length];
  const cream = mats.satin.clone();
  cream.color.set(0xf6ecd4);
  cream.name = "cream";

  /** Parts collected per material, then merged into one mesh each. */
  let store = new Map();
  const put = (mat, geo) => {
    if (!store.has(mat)) store.set(mat, []);
    store.get(mat).push(geo);
  };
  const flush = (parent, label) => {
    for (const [mat, geoms] of store) addMerged(parent, geoms, mat, `${label} ${mat.name || "part"}`);
    store = new Map();
  };

  // the midway and the alley are laid out in world metres on the pad
  const midway = new THREE.Group();
  midway.position.y = baseY;
  midway.name = "crooked midway";
  root.add(midway);

  /** A leaning post between two points. */
  const post = (a, b, w = 0.15) => strut(a, b, w, w);

  const bulb = (x, y, z, r = 0.11) => {
    const g = new THREE.SphereGeometry(r, 8, 6);
    g.translate(x, y, z);
    put(mats.lamp, g);
  };

  /* ------------------------------------------------------------ the midway */

  const portals = SECTIONS.map((s) => portalOf(s)).concat([
    { id: "avenue", angle: NORTH_DOOR.angle, at: ringPoint(NORTH_DOOR.angle) },
  ]);
  // the bays over the funhouse run are the blacklight corridor: they take dark
  // board and a dark roof, so the paint on them is the only bright thing there
  const nightAngle = portalOf(section("funhouse")).angle;
  const isNight = (a) => Math.abs(((a - nightAngle + Math.PI * 3) % TAU) - Math.PI) > Math.PI - 0.46;
  const nearPortal = (a, degrees) =>
    portals.some((p) => {
      let d = Math.abs(((a - p.angle + Math.PI * 3) % TAU) - Math.PI);
      return d < (degrees * Math.PI) / 180;
    });

  // one bay per opening only: the frames sit in the gap, so the covered run
  // stays unbroken all the way round the bowl
  const SEGMENTS = 44;
  const da = TAU / SEGMENTS;
  for (let i = 0; i < SEGMENTS; i++) {
    const a = i * da;
    const b = a + da;
    if (nearPortal((a + b) / 2, 4.6)) continue;

    const rIn = RING.rMid - RING.halfMid + 0.15;
    const rOut = RING.rMid + RING.halfMid - 0.15;
    const inner = ringPoint(a, rIn);
    const outer = ringPoint(a, rOut);
    const inner2 = ringPoint(b, rIn);
    const outer2 = ringPoint(b, rOut);

    // posts of unequal height, leaning inwards or outwards as the mood takes
    const hIn = 2.35 + rnd() * 0.5;
    const hOut = 2.75 + rnd() * 0.55;
    const lean = (rnd() - 0.5) * 0.5;
    const night = isNight(a);
    put(night ? mats.steel : candy(i), post(V(inner.x, 0, inner.z), V(inner.x + lean * 0.3, hIn, inner.z + lean * 0.1), 0.17));
    put(
      mats.steel,
      post(V(outer.x, 0, outer.z), V(outer.x - lean * 0.45, hOut, outer.z - lean * 0.2), 0.14),
    );

    // the roof: one wide sheet pitched from the high outer post to the low inner
    const roof = night
      ? i % 2
        ? mats.nightStripe
        : mats.nightStripePale
      : rnd() < 0.55
        ? mats.candy
        : rnd() < 0.45
          ? mats.canvas
          : candy(i + 1);
    put(roof, strut(V(inner.x, hIn, inner.z), V(outer.x, hOut, outer.z), Math.max(2.6, b * 0 + 3.05), 0.08));

    // a collar of canvas hanging off the outer edge
    const val = box(0.06, 0.55 + rnd() * 0.3, 3.0, outer.x, hOut - 0.42, outer.z);
    val.applyMatrix4(new THREE.Matrix4().makeRotationY(-(a + Math.PI / 2)));
    put(night ? mats.nightCanvas : candy(i + 2), val);

    // bulbs under the eaves, and a mirror now and then
    bulb(outer.x * 0.5 + inner.x * 0.5, Math.min(hIn, hOut) - 0.18, outer.z * 0.5 + inner.z * 0.5);
    if (i % 3 === 0) {
      const m = box(0.07, 1.4, 1.05, outer.x, 1.35, outer.z);
      m.applyMatrix4(new THREE.Matrix4().makeRotationY(-(a + Math.PI / 2) + (rnd() - 0.5) * 0.3));
      put(mats.mirror, m);
    }
    if (i % 4 === 1) {
      // a string of bunting sagging between the posts
      put(mats.cloth, strut(V(inner.x, hIn - 0.12, inner.z), V(inner2.x, hIn - 0.1, inner2.z), 0.04, 0.04));
      for (let k = 1; k < 4; k++) {
        const t = k / 4;
        const px = inner.x + (inner2.x - inner.x) * t;
        const pz = inner.z + (inner2.z - inner.z) * t;
        const flag = box(0.02, 0.34, 0.3, px, hIn - 0.34, pz, -(a + Math.PI / 2));
        put(k % 2 ? mats.canvas : mats.cloth, flag);
      }
    }
    void outer2;
  }
  flush(midway, "midway");

  /* -------------------------------------------------------- the bent frames */

  const frames = new THREE.Group();
  frames.position.y = baseY;
  frames.name = "crooked portals";
  root.add(frames);

  const frameSigns = [];
  for (const portal of portals) {
    const a = portal.angle;
    const base = ringPoint(a, RING.rMid);
    const tang = { x: -Math.sin(a), z: Math.cos(a) };
    const span = 2.0;

    for (const side of [-1, 1]) {
      const x = base.x + tang.x * side * span;
      const z = base.z + tang.z * side * span;
      put(
        mats.steel,
        post(V(x, 0, z), V(x + tang.x * side * 0.55, 3.4 + side * 0.16, z + tang.z * side * 0.55), 0.2),
      );
      // a kick board at the foot of each post
      put(mats.board, box(0.5, 0.7, 0.5, x, 0.35, z));
    }

    // the lintel hangs out of level, and a second beam braces it
    const lx = base.x;
    const lz = base.z;
    const beam = box(0.22, 0.3, span * 2.2, lx, 3.45, lz);
    beam.applyMatrix4(new THREE.Matrix4().makeRotationY(-(a + Math.PI / 2)));
    beam.applyMatrix4(new THREE.Matrix4().makeRotationX(0.11));
    put(mats.steel, beam);
    const brace = box(0.13, 2.2, 0.13, base.x - Math.cos(a) * 0.4, 1.9, base.z - Math.sin(a) * 0.4);
    brace.applyMatrix4(new THREE.Matrix4().makeRotationZ(-0.32));
    put(mats.steel, brace);

    // a board over the frame with pale chalk marks
    const board = box(0.1, 0.85, 2.6, lx, 3.95, lz);
    board.applyMatrix4(new THREE.Matrix4().makeRotationY(-(a + Math.PI / 2)));
    put(mats.board, board);
    for (let k = 0; k < 4; k++) {
      const mark = box(0.03, 0.12, 0.3 + rnd() * 0.7, lx + Math.cos(a) * 0.08, 3.72 + k * 0.16, lz + Math.sin(a) * 0.08);
      mark.applyMatrix4(new THREE.Matrix4().makeRotationY(-(a + Math.PI / 2)));
      put(mats.trim, mark);
    }
    bulb(lx + Math.cos(a) * 0.55, 3.3, lz + Math.sin(a) * 0.55);

    // a swinging sign on two of the frames
    if (frameSigns.length < 2) {
      const sign = new THREE.Group();
      sign.name = `crooked-sign-${frameSigns.length}`;
      sign.position.set(lx, 3.1, lz);
      const boardGeo = box(0.09, 0.62, 1.5, 0, -0.55, 0);
      addMerged(sign, [boardGeo], mats.board, "hanging board");
      addMerged(
        sign,
        [box(0.03, 0.1, 0.9, 0.06, -0.55, 0), box(0.03, 0.1, 0.55, 0.06, -0.55, 0.34)],
        mats.trim,
        "hanging chalk",
      );
      frames.add(sign);
      frameSigns.push(sign);
      motion?.addBob(sign, frameSigns.length * 1.7, 0.12);
    }
  }
  flush(frames, "portal");

  /* ------------------------------------------------ crooked doors to a plot */

  // each territory reaches the midway over a short covered run of the same
  // leaning frames, so no territory is entered on the square
  const doors = new THREE.Group();
  doors.position.y = baseY;
  doors.name = "crooked doors";
  root.add(doors);
  for (const s of SECTIONS) {
    if (s.link === "alley") continue;
    const portal = portalOf(s);
    // the funhouse run is the blacklight corridor, so its frames and roofs are
    // dark board: only the paint on them is bright
    const night = s.id === "funhouse";
    const to = portal.door;
    const from = portal.at;
    const len = Math.hypot(to.x - from.x, to.z - from.z);
    if (len < 0.6) continue;
    const dir = { x: (to.x - from.x) / len, z: (to.z - from.z) / len };
    const side = { x: -dir.z, z: dir.x };
    const steps = Math.max(1, Math.round(len / 2.4));
    for (let i = 0; i < steps; i++) {
      const t0 = i / steps;
      const t1 = (i + 1) / steps;
      const p0 = { x: from.x + (to.x - from.x) * t0, z: from.z + (to.z - from.z) * t0 };
      const p1 = { x: from.x + (to.x - from.x) * t1, z: from.z + (to.z - from.z) * t1 };
      const h = 2.3 + rnd() * 0.35;
      for (const k of [-1, 1]) {
        put(
          night ? mats.steel : candy(i + 2),
          post(
            V(p0.x + side.x * k * 1.35, 0, p0.z + side.z * k * 1.35),
            V(p0.x + side.x * k * 1.15, h + (k > 0 ? 0.2 : 0), p0.z + side.z * k * 1.15),
            0.14,
          ),
        );
      }
      put(
        night ? (i % 2 ? mats.nightStripe : mats.nightStripePale) : rnd() < 0.5 ? mats.candy : candy(i + 3),
        strut(
          V(p0.x + side.x * 1.35, h, p0.z + side.z * 1.35),
          V(p1.x + side.x * 1.15, h - 0.25, p1.z + side.z * 1.15),
          2.9,
          0.07,
        ),
      );
      if (i % 2 === 0) bulb(p0.x, h - 0.2, p0.z);
    }
  }
  flush(doors, "door canopy");

  /* ------------------------------------------------------------ the alley */

  const alley = new THREE.Group();
  alley.position.y = baseY;
  alley.name = "crooked alley";
  root.add(alley);

  for (let i = 0; i < SUMP_ALLEY.length - 1; i++) {
    const a = SUMP_ALLEY[i];
    const b = SUMP_ALLEY[i + 1];
    const len = Math.hypot(b.x - a.x, b.z - a.z);
    const dir = { x: (b.x - a.x) / len, z: (b.z - a.z) / len };
    const side = { x: -dir.z, z: dir.x };
    const steps = Math.max(1, Math.round(len / 2.8));
    for (let k = 0; k < steps; k++) {
      const t0 = k / steps;
      const p0 = { x: a.x + dir.x * len * t0, z: a.z + dir.z * len * t0 };
      const h1 = 2.5 + rnd() * 0.4;
      const h2 = 2.5 + rnd() * 0.4;
      for (const sd of [-1, 1]) {
        const w = sd > 0 ? h1 : h2;
        put(
          mats.steel,
          post(
            V(p0.x + side.x * sd * 1.7, 0, p0.z + side.z * sd * 1.7),
            V(p0.x + side.x * sd * 1.45, w, p0.z + side.z * sd * 1.45),
            0.16,
          ),
        );
      }
      const p1 = { x: p0.x + dir.x * (len / steps), z: p0.z + dir.z * (len / steps) };
      put(
        k % 3 === 0 ? paint() : mats.canvas,
        strut(V(p0.x + side.x * 1.6, h1, p0.z + side.z * 1.6), V(p1.x - side.x * 1.6, h2, p1.z - side.z * 1.6), 3.6, 0.07),
      );
      if (k % 2 === 0) bulb(p0.x, Math.min(h1, h2) - 0.2, p0.z, 0.1);
      if (k % 5 === 2) {
        const pane = box(0.07, 1.5, 1.2, p0.x + side.x * 1.62, 1.2, p0.z + side.z * 1.62);
        pane.applyMatrix4(new THREE.Matrix4().makeRotationY(Math.atan2(-dir.x, dir.z) + (rnd() - 0.5) * 0.4));
        put(mats.mirror, pane);
      }
      if (k % 7 === 3) {
        const rag = box(0.03, 0.9 + rnd() * 0.5, 0.4, p0.x + side.x * 1.5, h1 - 0.6, p0.z + side.z * 1.5);
        put(mats.cloth, rag);
      }
    }
  }
  flush(alley, "alley");

  /* ------------------------------------------------------ the gate theatre */

  // the arch where the gate road meets the midway: two scrap stacks, a bent
  // beam and a board, so the main entrance passes under the funhouse too
  const arch = new THREE.Group();
  arch.position.y = baseY;
  arch.name = "gate arch";
  root.add(arch);

  {
    const door = ringPoint(NORTH_DOOR.angle, RING.rOuter - 0.4);
    const tang = { x: -Math.sin(NORTH_DOOR.angle), z: Math.cos(NORTH_DOOR.angle) };
    for (const side of [-1, 1]) {
      const x = door.x + tang.x * side * 4.4;
      const z = door.z + tang.z * side * 4.4;
      for (let c = 0; c < 3; c++) {
        put(
          candy(c),
          box(2.2 - c * 0.2, 1.15, 2.0 - c * 0.15, x + (rnd() - 0.5) * 0.2, 0.6 + c * 1.05, z, side * 0.05 + (rnd() - 0.5) * 0.1),
        );
      }
      put(mats.steel, post(V(x, 3.4, z), V(x, 5.5, z), 0.22));
    }
    const beam = box(0.4, 0.55, 10.2, door.x, 5.55, door.z);
    beam.applyMatrix4(new THREE.Matrix4().makeRotationY(-(NORTH_DOOR.angle + Math.PI / 2)));
    beam.applyMatrix4(new THREE.Matrix4().makeRotationX(0.07));
    put(mats.steel, beam);

    const sign = box(0.14, 1.5, 7.2, door.x, 6.55, door.z);
    sign.applyMatrix4(new THREE.Matrix4().makeRotationY(-(NORTH_DOOR.angle + Math.PI / 2)));
    put(mats.board, sign);
    for (let k = 0; k < 5; k++) {
      const mark = box(0.03, 0.16, 1.1 - k * 0.1, door.x + Math.cos(NORTH_DOOR.angle) * 0.1, 6.1 + k * 0.2, door.z + Math.sin(NORTH_DOOR.angle) * 0.1);
      mark.applyMatrix4(new THREE.Matrix4().makeRotationY(-(NORTH_DOOR.angle + Math.PI / 2)));
      put(mats.trim, mark);
    }
    for (let k = -2; k <= 2; k++) {
      bulb(door.x + tang.x * k * 1.5, 5.3, door.z + tang.z * k * 1.5, 0.13);
    }
  }
  flush(arch, "arch");

  const s = section("funhouse");
  const yaw = sectionYaw(s);
  const house = buildCrookedHouse(mats, { motion });
  house.position.set(s.x, baseY, s.z);
  house.rotation.y = yaw;
  root.add(house);

  return { portals: portals.length, segments: SEGMENTS, signs: frameSigns.length + 1 };
}

/**
 * The Crooked House funhouse on its own plot, built round a local origin so a
 * new-level island can reuse the same model. Its door and clown face look
 * toward local +x.
 */
export function buildCrookedHouse(mats, { motion } = {}) {
  const rnd = seeded(8123);

  const CANDY = ["#ff4fa3", "#31d6ff", "#ffd23f", "#7bff6a", "#ff7a3d", "#b46bff"];
  const candyMats = CANDY.map((hex) => {
    const m = mats.satin.clone();
    m.color.set(hex);
    m.name = "paint";
    return m;
  });
  const candy = (i = 0) => candyMats[Math.abs(Math.round(i)) % candyMats.length];
  const cream = mats.satin.clone();
  cream.color.set(0xf6ecd4);
  cream.name = "cream";

  let store = new Map();
  const put = (mat, geo) => {
    if (!store.has(mat)) store.set(mat, []);
    store.get(mat).push(geo);
  };
  const flush = (parent, label) => {
    for (const [mat, geoms] of store) addMerged(parent, geoms, mat, `${label} ${mat.name || "part"}`);
    store = new Map();
  };
  const post = (a, b, w = 0.15) => strut(a, b, w, w);
  const bulb = (x, y, z, r = 0.11) => {
    const g = new THREE.SphereGeometry(r, 8, 6);
    g.translate(x, y, z);
    put(mats.lamp, g);
  };

  const house = new THREE.Group();
  house.name = "crooked house";
  // deck, laid out in black harlequin with neon checks and a candy edge
  put(mats.darkHarlequin, box(8.8, 0.28, 14.4, 0, 0.14, 0));
  for (let i = 0; i < 12; i++) {
    const z = -6.6 + i * 1.2;
    put(candy(i), box(0.5, 0.12, 1.1, 4.35, 0.3 + (rnd() - 0.5) * 0.06, z, (rnd() - 0.5) * 0.14));
  }

  // the shell: black board with neon checks, and every wall leans its own way,
  // so the house reads as a blacklit shack and not as bright candy in the sun
  put(mats.darkHarlequin, box(0.3, 5.3, 14.0, -4.2, 2.65, 0, 0, 0, 0.07));
  put(mats.darkHarlequin, box(8.4, 5.0, 0.3, 0, 2.5, -6.9, 0, 0, -0.09));
  put(mats.darkHarlequin, box(8.4, 5.05, 0.3, 0, 2.55, 6.9, 0, 0, 0.11));
  // the front is a taller fairground board in harlequin checks, split either
  // side of the door, so the clown face has somewhere to sit
  put(mats.darkHarlequin, box(0.3, 6.3, 4.6, 4.15, 3.15, -4.5, 0, 0, -0.05));
  put(mats.darkHarlequin, box(0.3, 6.4, 4.6, 4.15, 3.2, 4.5, 0, 0, 0.06));
  put(cream, box(0.34, 0.4, 4.9, 4.2, 5.05, 0, 0, 0, 0.03));
  // wonky doorframe, kicked out of square
  put(candy(1), box(0.2, 4.6, 0.22, 4.3, 2.3, -2.2, 0, 0, 0.09));
  put(candy(4), box(0.2, 4.4, 0.22, 4.3, 2.2, 2.2, 0, 0, -0.07));
  put(candy(2), box(0.22, 0.3, 4.8, 4.3, 4.55, 0, 0, 0.05, 0.04));

  // the roof: a circus cone of twelve slices, stripe and cream, sitting on the
  // walls and overhanging them like a real tent top
  for (let i = 0; i < 12; i++) {
    const g = new THREE.ConeGeometry(5.2, 2.5, 1, 1, true, (i / 12) * TAU, TAU / 12);
    g.translate(-0.4, 6.45, 0);
    put(i % 2 ? mats.nightStripe : mats.nightStripePale, g);
  }
  // a sagging tarp over the back corner, and a scrap patch on the stripe
  put(mats.cloth, box(0.05, 1.2, 2.4, -4.15, 3.6, -5.2, 0, 0.1, 0.12));
  put(mats.scrap, box(2.2, 0.06, 1.6, 1.2, 6.6, 3.6, 0.12, 0, 0));

  // the clown face over the door, painted for blacklight: a bone plate, hollow
  // sockets with one pin of cyan light in each, angry paint brows, drips down
  // the cheeks and a wide grin with fangs hanging over the doorway
  put(mats.uvBone, box(0.18, 1.7, 5.6, 4.34, 5.45, 0));
  for (const sd of [-1, 1]) {
    const socket = new THREE.CircleGeometry(0.74, 20);
    socket.rotateY(Math.PI / 2);
    socket.translate(4.47, 5.62, sd * 1.6);
    put(mats.trim, socket);
    // a broken ring of UV paint round each socket, so it reads as paint and
    // not as a pair of round glasses
    const rim = new THREE.TorusGeometry(0.78, 0.07, 5, 16, Math.PI * 1.45);
    rim.rotateZ(sd * 1.1);
    rim.rotateY(Math.PI / 2);
    rim.translate(4.47, 5.62, sd * 1.6);
    put(mats.uvViolet, rim);
    // the pin of light deep in the socket
    put(mats.uvCyan, box(0.07, 0.14, 0.14, 4.5, 5.6, sd * 1.6 + 0.12));
    // the brow, dragged down towards the nose
    put(mats.uvPink, box(0.1, 0.14, 1.15, 4.46, 6.14, sd * 1.5, 0, sd * 0.34, 0));
    // paint running out of the socket, down the cheek
    put(mats.uvPink, box(0.09, 0.95, 0.1, 4.46, 4.88, sd * 1.72));
    put(mats.uvPink, box(0.09, 0.5, 0.09, 4.46, 4.66, sd * 1.72 - sd * 0.18));
  }
  const nose = new THREE.SphereGeometry(0.4, 10, 8);
  nose.translate(4.55, 5.2, 0);
  put(candy(0), nose);
  // the grin: a dark mouth, a line of paint for the lips and fangs in front
  put(mats.trim, box(0.07, 0.72, 4.1, 4.4, 4.28, 0));
  for (let i = 0; i <= 14; i++) {
    const t = -1.05 + (i / 14) * 2.1;
    const z = Math.sin(t) * 2.05;
    const y = 4.7 - Math.cos(t) * 0.6;
    put(candy(0), box(0.11, 0.3, 0.32, 4.47, y, z));
    if (i === 2 || i === 5 || i === 9 || i === 12) {
      const fang = new THREE.ConeGeometry(0.16, 0.5, 4);
      fang.rotateX(Math.PI);
      fang.translate(4.52, y - 0.3, z);
      put(mats.uvBone, fang);
    }
  }
  // a blacklight hood under each end of the plate, so the face burns at night
  for (const sd of [-1, 1]) {
    put(mats.steel, box(0.5, 0.16, 0.3, 4.7, 5.9, sd * 2.5));
    put(mats.uvLamp, box(0.4, 0.07, 0.07, 4.7, 5.8, sd * 2.5));
  }

  // the tower, three wonky storeys and a striped cap
  const towerX = 1.9;
  const towerZ = -5.4;
  put(mats.darkHarlequin, box(3.2, 3.0, 3.0, towerX, 1.5, towerZ, 0.05, 0, 0.05));
  put(candy(1), box(2.8, 2.6, 2.6, towerX + 0.15, 4.3, towerZ + 0.1, -0.07, 0, -0.09));
  put(mats.darkHarlequin, box(2.4, 2.2, 2.2, towerX - 0.1, 6.7, towerZ - 0.05, 0.09, 0, 0.12));
  for (let i = 0; i < 8; i++) {
    const cap = new THREE.ConeGeometry(2.0, 1.5, 1, 1, true, (i / 8) * TAU, TAU / 8);
    cap.translate(towerX - 0.05, 8.55, towerZ);
    put(i % 2 ? mats.nightStripe : mats.nightStripePale, cap);
  }
  put(mats.steel, box(0.09, 2.6, 0.09, towerX - 0.05, 9.9, towerZ));
  // the candy flag on the tower mast, on its own pivot so it flaps
  const flag = new THREE.Group();
  flag.name = "tower-flag";
  flag.position.set(towerX - 0.05, 10.7, towerZ);
  house.add(flag);
  addMerged(flag, [box(1.7, 0.9, 0.03, 0.85, 0, 0)], mats.candy, "tower flag");
  motion?.addFlap(flag, { phase: 0.6, amp: 0.42, lift: 0.1, rate: 13 });

  // the slide out of the tower, down to a sand pit at the front corner
  const slidePath = [
    [3.4, 2.4, -3.2],
    [4.0, 1.7, -1.0],
    [4.2, 1.0, 1.4],
    [3.9, 0.45, 3.8],
    [3.2, 0.24, 5.6],
  ];
  for (let i = 0; i < slidePath.length - 1; i++) {
    const [x0, y0, z0] = slidePath[i];
    const [x1, y1, z1] = slidePath[i + 1];
    put(mats.candy, strut(V(x0, y0, z0), V(x1, y1, z1), 1.5, 0.1));
    for (const sd of [-0.78, 0.78]) {
      put(cream, strut(V(x0, y0 + 0.32, z0 + sd), V(x1, y1 + 0.32, z1 + sd), 0.08, 0.3));
    }
    if (i % 2 === 0) {
      put(mats.steel, post(V(x0 - 0.2, 0, z0 + 0.9), V(x0, y0, z0 + 0.9), 0.12));
    }
  }
  const sand = new THREE.CircleGeometry(2.6, 20);
  sand.rotateX(-Math.PI / 2);
  sand.translate(2.9, 0.03, 6.4);
  put(mats.dirt, sand);

  // mirrors on the front, tilted so the bowl swims in them
  for (const [mz, my, tilt] of [
    [-5.4, 2.2, 0.12],
    [-3.0, 3.3, -0.16],
    [3.1, 2.4, 0.2],
    [5.3, 3.2, -0.1],
    [0.4, 4.0, 0.04],
  ]) {
    put(mats.mirror, box(0.08, 1.9, 1.3, 4.34, my, mz, 0, tilt, tilt * 0.5));
  }
  // two free-standing mirrors on posts, at the mouth of the door
  for (const sd of [-1, 1]) {
    put(mats.steel, post(V(5.3, 0, sd * 2.9), V(5.3, 2.6, sd * 2.9), 0.1));
    put(mats.mirror, box(0.07, 1.7, 1.1, 5.35, 1.7, sd * 2.9, sd * 0.3, 0.06, 0));
  }

  // ticket booth beside the door, painted to match the house
  put(mats.candy, box(2.2, 2.1, 1.9, 5.1, 1.05, -6.0));
  put(candy(1), box(2.5, 0.14, 2.2, 5.1, 2.2, -6.0, 0, 0.04, 0));
  put(mats.board, box(0.1, 0.8, 1.4, 6.2, 1.5, -6.0));
  put(mats.trim, box(0.04, 0.5, 1.0, 6.26, 1.55, -6.0));
  bulb(6.0, 2.0, -6.0, 0.14);

  // the clown face is the sign: no board and no chalk over it

  // bulbs round the eaves and up the tower
  for (let k = 0; k < 12; k++) {
    const z = -6.4 + k * 1.16;
    bulb(4.45, 4.75 + (rnd() - 0.5) * 0.12, z, 0.1);
  }
  for (let k = 0; k < 3; k++) {
    bulb(towerX + 1.7, 2.2 + k * 2.3, towerZ + 1.6, 0.1);
  }
  // bunting off the tower to a post in the sand
  put(mats.steel, post(V(3.6, 0, 6.6), V(3.4, 3.4, 6.6), 0.1));
  put(mats.cloth, strut(V(towerX + 1.4, 7.8, towerZ + 1.2), V(3.4, 3.4, 6.6), 0.04, 0.04));
  for (let k = 1; k < 6; k++) {
    const t = k / 6;
    const x = towerX + 1.4 + (3.4 - towerX - 1.4) * t;
    const y = 7.8 + (3.4 - 7.8) * t;
    const z = towerZ + 1.2 + (6.6 - towerZ - 1.2) * t;
    put(k % 2 ? mats.canvas : mats.cloth, box(0.03, 0.4, 0.34, x, y - 0.2, z));
  }

  // a bunch of balloons tied to the ticket booth, standing proud of the door
  {
    const bx = 6.5;
    const bz = -3.6;
    put(mats.steel, post(V(bx, 0, bz), V(bx + 0.25, 2.7, bz), 0.06));
    for (let i = 0; i < 6; i++) {
      const a = (i / 6) * TAU;
      const px = bx + 0.25 + Math.cos(a) * (0.45 + (i % 3) * 0.22);
      const py = 3.0 + (i % 4) * 0.42;
      const pz = bz + Math.sin(a) * (0.4 + (i % 2) * 0.28);
      put(mats.trim, strut(V(bx + 0.25, 2.7, bz), V(px, py, pz), 0.02, 0.02));
      const b = new THREE.SphereGeometry(0.23, 8, 6);
      b.scale(1, 1.25, 1);
      b.translate(px, py + 0.26, pz);
      put(candy(i + 1), b);
    }
  }

  flush(house, "crooked house");
  return house;
}
