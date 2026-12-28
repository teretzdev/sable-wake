import * as THREE from "three";
import { seeded } from "./textures.js";
import { box, strut, addMerged } from "./parts.js";
import { RING } from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The showground: the big top, a smaller sideshow tent, a mirror tunnel that
 * leads from Bookmaker's Row into the big top, a crooked high bridge from the
 * Crooked House over the gate road to the Camp, and blacklight murals on all of
 * it. This is the loud end of the settlement — striped canvas, mirrors, neon
 * tubes and UV paint on every flat board.
 *
 * Positions are metres on the pad; nothing here is square to anything else.
 */
/**
 * One striped tent of the showground (the big top or its sideshow), built round
 * a local origin so a new-level island can reuse the same model. `face` turns
 * the porch; by default it looks at the fighting bowl.
 */
export function buildShowTent(mats, { x = 0, z = 0, r, eave, peak, seed = 11, face: faceIn, motion } = {}) {
  const grp = new THREE.Group();
  grp.name = "show tent";
  const cream = mats.paint.clone();
  cream.color.set(0xd8c9a8);
  const patchMat = mats.paint.clone();
  patchMat.color.set(0x6b5a44);
  let store = new Map();
  const put = (mat, geo) => {
    if (!store.has(mat)) store.set(mat, []);
    store.get(mat).push(geo);
  };
  const flush = (label) => {
    for (const [mat, geoms] of store) addMerged(grp, geoms, mat, `${label} ${mat.name || "part"}`);
    store = new Map();
  };
    const r2 = seeded(seed);

    // roof in alternating slices: candy stripe against cream, so the big top
    // matches the Crooked House instead of reading as a faded white cone
    const slices = 16;
    for (let i = 0; i < slices; i++) {
      const g = new THREE.ConeGeometry(r, peak - eave, 1, 1, true, (i / slices) * TAU, TAU / slices);
      g.translate(x, eave + (peak - eave) / 2, z);
      put(i % 2 ? cream : mats.candy, g);
    }

    // walls, with a band of blacklight murals round the foot
    const skirt = new THREE.CylinderGeometry(r, r, eave, 20, 1, true);
    skirt.translate(x, eave / 2, z);
    put(mats.canvas, skirt);
    const mural = new THREE.CylinderGeometry(r + 0.03, r + 0.03, 2.1, 16, 1, true);
    mural.translate(x, 1.45, z);
    put(mats.blacklight, mural);

    // scalloped valance round the eave, and a second tier of scallops
    const tabs = Math.round((TAU * r) / 0.9);
    for (let i = 0; i < tabs; i++) {
      const a = (i / tabs) * TAU;
      put(
        i % 2 ? cream : mats.canvas,
        box(
          (TAU * r) / tabs * 0.98,
          0.62,
          0.06,
          x + Math.cos(a) * (r + 0.03),
          eave - 0.3,
          z + Math.sin(a) * (r + 0.03),
          -a + Math.PI / 2,
        ),
      );
    }

    // patches of scrap sheet bolted over old tears, so the canvas reads as
    // salvaged cloth rather than a new tent
    for (let i = 0; i < 6; i++) {
      const a = r2() * TAU;
      const h = 0.7 + r2() * 2.2;
      put(
        i % 2 ? mats.scrap : patchMat,
        box(1.4 + r2() * 1.6, 1.0 + r2() * 1.4, 0.06, x + Math.cos(a) * (r + 0.05), h, z + Math.sin(a) * (r + 0.05), -a + Math.PI / 2),
      );
    }

    // masts, centre pole and the guy ropes pegged out round it
    const masts = 8;
    for (let i = 0; i < masts; i++) {
      const a = (i / masts) * TAU + 0.2;
      put(mats.wood, strut(V(x + Math.cos(a) * (r - 0.25), 0, z + Math.sin(a) * (r - 0.25)), V(x + Math.cos(a) * (r - 0.25), eave, z + Math.sin(a) * (r - 0.25)), 0.16, 0.16));
      put(
        mats.steel,
        strut(
          V(x + Math.cos(a) * (r - 0.1), eave - 0.15, z + Math.sin(a) * (r - 0.1)),
          V(x + Math.cos(a) * (r + 2.6), 0.12, z + Math.sin(a) * (r + 2.6)),
          0.05,
          0.05,
        ),
      );
      if (i % 2 === 0) put(mats.steel, box(0.2, 0.4, 0.2, x + Math.cos(a) * (r + 2.6), 0.2, z + Math.sin(a) * (r + 2.6)));
    }
    put(mats.steel, box(0.22, peak + 2.4, 0.22, x, (peak + 2.4) / 2, z));
    // the pennant on the centre pole is its own pivot, so it flaps in the wind
    {
      const flag = new THREE.Group();
      flag.name = "big-top-pennant";
      flag.position.set(x, peak + 1.9, z);
      const cloth = new THREE.Mesh(new THREE.BoxGeometry(1.9, 1.0, 0.04).translate(0.95, 0, 0), mats.canvas);
      cloth.castShadow = true;
      cloth.receiveShadow = true;
      flag.add(cloth);
      grp.add(flag);
      motion?.addFlap(flag, { phase: 0.4, amp: 0.38, lift: 0.1, rate: 12 });
    }

    // the porch, turned towards the bowl, with a blacklight sign and neon
    const face = faceIn ?? Math.atan2(RING.z - z, RING.x - x);
    const px = x + Math.cos(face) * (r - 0.2);
    const pz = z + Math.sin(face) * (r - 0.2);
    const side = { x: -Math.sin(face), z: Math.cos(face) };
    for (const sd of [-1, 1]) {
      put(mats.wood, strut(V(px + side.x * sd * 2.2, 0, pz + side.z * sd * 2.2), V(px + side.x * sd * 2.2, eave - 0.4, pz + side.z * sd * 2.2), 0.18, 0.18));
    }
    put(
      mats.canvas,
      box(2.2, 0.08, 4.9, px + Math.cos(face) * 1.1, eave - 0.45, pz + Math.sin(face) * 1.1, -face + Math.PI / 2),
    );
    const sign = box(0.12, 1.5, 4.4, px + Math.cos(face) * 0.15, eave + 0.85, pz + Math.sin(face) * 0.15);
    sign.applyMatrix4(new THREE.Matrix4().makeRotationY(-face + Math.PI / 2));
    put(mats.blacklight, sign);
    for (const sd of [-1, 1]) {
      put(
        mats.neonPink,
        box(0.1, 0.12, 4.6, px + Math.cos(face) * 0.22, eave + 1.7, pz + Math.sin(face) * 0.22, -face + Math.PI / 2),
      );
      put(mats.neonCyan, box(0.12, 1.4, 0.12, px + side.x * sd * 2.3, eave - 1.1, pz + side.z * sd * 2.3));
    }
    // ticket table under the porch
    put(mats.wood, box(0.9, 0.9, 1.7, px + Math.cos(face) * 0.8, 0.45, pz + Math.sin(face) * 0.8, -face + Math.PI / 2));
    for (let i = 0; i < 3; i++) {
      put(mats.lamp, box(0.16, 0.16, 0.16, px + Math.cos(face) * 0.9, 1.05, pz + Math.sin(face) * 0.9 + (i - 1) * 0.4));
    }
    void r2;
  flush("tent");
  return grp;
}

export function buildShowground(root, mats, { baseY = 0 } = {}) {
  const rnd = seeded(6077);
  const grp = new THREE.Group();
  grp.position.y = baseY;
  grp.name = "showground";
  root.add(grp);

  let store = new Map();
  const put = (mat, geo) => {
    if (!store.has(mat)) store.set(mat, []);
    store.get(mat).push(geo);
  };
  const flush = (label) => {
    for (const [mat, geoms] of store) addMerged(grp, geoms, mat, `${label} ${mat.name || "part"}`);
    store = new Map();
  };

  const cream = mats.paint.clone();
  cream.color.set(0xd8c9a8);
  const patchMat = mats.paint.clone();
  patchMat.color.set(0x6b5a44);

  /* ---------------------------------------------------------- the big top */

  grp.add(buildShowTent(mats, { x: 32, z: 25, r: 7, eave: 4.2, peak: 11, seed: 11 }));
  grp.add(buildShowTent(mats, { x: 21, z: 31, r: 4, eave: 3.1, peak: 6.4, seed: 12 }));

  /* ------------------------------------------------------- mirror tunnel */

  // a bent tube of mirror panels between Bookmaker's Row and the big top: the
  // way into the showground, and the only straight line the funhouse allows
  {
    // the tunnel gets its own group, so a click on it can start the tunnel ride
    const tunnelGrp = new THREE.Group();
    tunnelGrp.name = "mirror-tunnel";
    tunnelGrp.userData.click = "tunnel";
    grp.add(tunnelGrp);
    let mstore = new Map();
    const put = (mat, geo) => {
      if (!mstore.has(mat)) mstore.set(mat, []);
      mstore.get(mat).push(geo);
    };
    const from = { x: 23, z: 13.5 };
    const to = { x: 27.4, z: 19.6 };
    const bays = 4;
    const span = Math.hypot(to.x - from.x, to.z - from.z);
    const dir = { x: (to.x - from.x) / span, z: (to.z - from.z) / span };
    const side = { x: -dir.z, z: dir.x };
    const bend = 1.8;

    const path = [];
    for (let i = 0; i <= bays; i++) {
      const t = i / bays;
      const wobble = Math.sin(t * Math.PI) * bend;
      path.push({
        x: from.x + (to.x - from.x) * t + side.x * wobble,
        z: from.z + (to.z - from.z) * t + side.z * wobble,
      });
    }

    for (let i = 0; i < bays; i++) {
      const a = path[i];
      const b = path[i + 1];
      const len = Math.hypot(b.x - a.x, b.z - a.z);
      const yaw = Math.atan2(-(b.z - a.z), b.x - a.x);
      const mx = (a.x + b.x) / 2;
      const mz = (a.z + b.z) / 2;
      const lean = (rnd() - 0.5) * 0.1;

      put(mats.wood, box(len, 0.1, 2.9, mx, 0.05, mz, yaw));
      for (const sd of [-1, 1]) {
        const wx = mx + side.x * sd * 1.42;
        const wz = mz + side.z * sd * 1.42;
        put(mats.mirror, box(len, 2.45, 0.07, wx, 1.25, wz, yaw, 0, lean * sd));
        // steel frame round each pane, so a mirror reads as a mirror
        put(mats.steel, box(len, 0.1, 0.12, wx, 2.5, wz, yaw));
        put(mats.steel, box(len, 0.1, 0.12, wx, 0.06, wz, yaw));
        for (const t of [a, b]) {
          put(mats.steel, box(0.12, 2.5, 0.12, t.x + side.x * sd * 1.42, 1.25, t.z + side.z * sd * 1.42));
        }
        // a strip of UV paint straight on the glass
        put(mats.neonPink, box(len * 0.8, 0.07, 0.03, wx, 1.9, wz, yaw));
      }
      put(mats.canvas, box(len, 0.07, 3.0, mx, 2.5, mz, yaw, 0, lean * 0.5));
      put(mats.blacklight, box(len, 0.9, 0.05, mx - side.x * 1.4, 2.0, mz - side.z * 1.4, yaw));
      // a neon ring at every joint
      for (const sd of [-1, 1]) {
        put(mats.neonCyan, box(0.1, 2.5, 0.1, a.x + side.x * sd * 1.42, 1.3, a.z + side.z * sd * 1.42));
      }
      put(mats.neonPink, box(0.1, 0.1, 3.0, a.x, 2.56, a.z, yaw));
      put(mats.lamp, box(0.14, 0.14, 0.14, mx, 2.3, mz));
    }

    // an arch at each end, painted with UV swirls
    for (const end of [path[0], path[path.length - 1]]) {
      for (const sd of [-1, 1]) {
        put(mats.steel, strut(V(end.x + side.x * sd * 1.7, 0, end.z + side.z * sd * 1.7), V(end.x + side.x * sd * 1.7, 3.1, end.z + side.z * sd * 1.7), 0.16, 0.16));
      }
      put(mats.blacklight, box(0.12, 1.1, 4.0, end.x, 3.6, end.z, yawOf(end, to)));
      put(mats.neonPink, box(0.1, 0.1, 4.2, end.x, 4.2, end.z, yawOf(end, to)));
    }
    for (const [mat, geoms] of mstore) addMerged(tunnelGrp, geoms, mat, `tunnel ${mat.name || "part"}`);
    mstore = new Map();
  }

  /* ------------------------------------------------------ the high bridge */

  // a crooked plank bridge from the Crooked House over the gate road to the
  // Camp, so the two territories can be reached without going round
  {
    const a = { x: -1.5, z: -40 };
    const b = { x: 16, z: -37.5 };
    const deckY = 5.4;
    const span = Math.hypot(b.x - a.x, b.z - a.z);
    const dir = { x: (b.x - a.x) / span, z: (b.z - a.z) / span };
    const side = { x: -dir.z, z: dir.x };
    const yaw = Math.atan2(-dir.z, dir.x);
    const bays = 6;

    const path = [];
    for (let i = 0; i <= bays; i++) {
      const t = i / bays;
      const hump = Math.sin(t * Math.PI) * 0.9;
      const kink = Math.sin(t * Math.PI * 2) * 0.5;
      path.push({
        x: a.x + (b.x - a.x) * t + side.x * kink,
        z: a.z + (b.z - a.z) * t + side.z * kink,
        y: deckY + hump,
      });
    }

    for (let i = 0; i < bays; i++) {
      const p0 = path[i];
      const p1 = path[i + 1];
      const len = Math.hypot(p1.x - p0.x, p1.z - p0.z);
      const mx = (p0.x + p1.x) / 2;
      const mz = (p0.z + p1.z) / 2;
      const my = (p0.y + p1.y) / 2;
      const pitch = Math.atan2(p1.y - p0.y, len);
      put(mats.wood, box(len + 0.1, 0.16, 2.0, mx, my, mz, yaw, 0, 0));
      // planks across the deck
      for (let k = 0; k < 3; k++) {
        const t = (k + 0.5) / 3;
        put(
          mats.wood,
          box(0.55, 0.09, 2.15, p0.x + (p1.x - p0.x) * t, p0.y + (p1.y - p0.y) * t + 0.1, p0.z + (p1.z - p0.z) * t, yaw),
        );
      }
      // open railings: two rails on posts, so the span reads as a bridge and
      // not as a wall of steel
      for (const sd of [-1, 1]) {
        for (const h of [0.5, 1.02]) {
          put(mats.steel, box(len, 0.07, 0.07, mx + side.x * sd * 0.98, my + h, mz + side.z * sd * 0.98, yaw));
        }
        put(mats.wood, box(0.09, 1.05, 0.09, p0.x + side.x * sd * 0.98, p0.y + 0.5, p0.z + side.z * sd * 0.98));
      }
      put(mats.neonCyan, box(len, 0.08, 0.08, mx, my - 0.14, mz, yaw));
      void pitch;
    }

    // towers at each end, with a platform and a ladder
    for (const end of [a, b]) {
      for (const sx of [-1, 1]) {
        for (const sz of [-1, 1]) {
          put(
            mats.steel,
            strut(V(end.x + sx * 1.2, 0, end.z + sz * 1.2), V(end.x + sx * 0.9, deckY + 0.3, end.z + sz * 0.9), 0.16, 0.16),
          );
        }
      }
      put(mats.wood, box(2.6, 0.18, 2.6, end.x, deckY, end.z));
      put(mats.steel, box(2.8, 0.1, 0.1, end.x, deckY + 1.1, end.z - 1.2, 0));
      for (let k = 0; k < 8; k++) {
        put(mats.wood, box(0.5, 0.08, 0.9, end.x - 1.4, 0.4 + k * 0.65, end.z + 0.9));
      }
      put(mats.neonPink, box(0.12, 0.12, 2.6, end.x, deckY + 1.3, end.z, 0));
    }

    // a blacklight board hung under the middle of the span
    const mid = path[Math.floor(bays / 2)];
    put(mats.blacklight, box(0.1, 1.4, 3.2, mid.x, mid.y - 1.1, mid.z, yaw));
    put(mats.neonPink, box(0.1, 0.1, 3.4, mid.x, mid.y - 0.36, mid.z, yaw));
    void span;
  }
  flush("bridge");

  /* ------------------------------------------- one neon arrow at the gate */

  // the midway already carries bulbs and striped frames, so the only extra
  // tube is the tall arrow that points a walker down the gate road
  {
    const gx = 16.5;
    const gz = -44;
    put(mats.steel, box(0.2, 6.2, 0.2, gx, 3.1, gz));
    put(mats.blacklight, box(0.12, 1.6, 3.2, gx, 5.4, gz, 0.35));
    put(mats.neonPink, box(0.12, 0.12, 2.6, gx + 0.1, 6.3, gz, 0.35));
    put(mats.neonCyan, box(0.12, 1.2, 0.12, gx + 0.1, 5.5, gz - 1.3));
  }
  flush("neon");

  return { tents: 2, tunnelBays: 4, bridgeSpan: 17.5 };
}

/** Yaw from a point towards another, for the arch boards. */
function yawOf(from, to) {
  return Math.atan2(-(to.z - from.z), to.x - from.x) + Math.PI / 2;
}
