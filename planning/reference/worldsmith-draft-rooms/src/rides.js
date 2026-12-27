import * as THREE from "three";
import { seeded } from "./textures.js";
import { box, strut, addMerged } from "./parts.js";
import { RING, isFree, openGround, AVENUE, SUMP_ALLEY } from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The rest of the carnival: the small tents, fronts, signs, klown poles and
 * arches that fill the ground round the three big tents.
 *
 * `rideLayout` puts it all down as plain data, so the tests can check it against
 * the bowl, the plots, the roads and the wall before anything is built. The
 * builders are deliberately cheap: a tent is a cone of stripes and a neon ring,
 * a front is a board on legs, a sign is a board on two posts.
 */
export function rideLayout(seed = 20261, extra = []) {
  const rnd = seeded(seed);
  const placed = [];

  const fill = (kind, count, room, from = 21, to = 36) => {
    let made = 0;
    for (let tries = 0; tries < 24000 && made < count; tries++) {
      const a = rnd() * TAU;
      const r = from + rnd() * (to - from);
      const x = RING.x + Math.cos(a) * r;
      const z = RING.z + Math.sin(a) * r;
      if (!openGround(x, z, room)) continue;
      // the big rides are already down when this is set out
      if (extra.length && !isFree(x, z, extra, room)) continue;
      if (!isFree(x, z, placed, 0.3)) continue;
      placed.push({
        kind,
        x: +x.toFixed(2),
        z: +z.toFixed(2),
        yaw: +(rnd() * TAU).toFixed(3),
        r: room,
        seed: Math.floor(rnd() * 1e6),
      });
      made += 1;
    }
  };

  fill("tent", 12, 3.2, 22, 38);
  fill("wall", 12, 2.2, 21, 38);
  fill("sign", 16, 1.2, 20, 40);
  fill("pole", 8, 1.0, 20, 36);
  fill("booth", 3, 1.8, 22, 36);

  // three arches over the roads, where the crowd comes in
  const onRoad = (points, t, width) => {
    const i = Math.min(Math.floor(t * (points.length - 1)), points.length - 2);
    const frac = t * (points.length - 1) - i;
    const a = points[i];
    const b = points[i + 1];
    const x = a.x + (b.x - a.x) * frac;
    const z = a.z + (b.z - a.z) * frac;
    return { x, z, yaw: Math.atan2(-(b.z - a.z), b.x - a.x) + Math.PI / 2, width };
  };
  return placed.concat([
    { kind: "arch", ...onRoad([AVENUE.from, AVENUE.to], 0.3, 8.6), r: 1 },
    { kind: "arch", ...onRoad([AVENUE.from, AVENUE.to], 0.7, 8.6), r: 1 },
    { kind: "arch", ...onRoad(SUMP_ALLEY, 0.55, 5.2), r: 1 },
  ]);
}

/** Builds the layout: tents, fronts, signs, poles, booths and arches. */
export function buildRides(root, mats, { baseY = 0, layout = rideLayout(), motion } = {}) {
  const grp = new THREE.Group();
  grp.position.y = baseY;
  grp.name = "carnival rides";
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

  const SIGNS = [mats.signCarnival, mats.signFunhouse, mats.signFreaks, mats.signHatchet];
  const faceTo = (x, z) => -Math.atan2(RING.z - z, RING.x - x);

  /* --------------------------------------------------------------- a tent */

  function tent(t) {
    const r = 2.8 + (t.seed % 5) * 0.45;
    const eave = 2.5 + (t.seed % 4) * 0.3;
    const peak = eave + 3.2 + (t.seed % 3) * 0.7;
    // the roof, in neon stripes, with a neon ring at the eave
    for (let i = 0; i < 12; i++) {
      const g = new THREE.ConeGeometry(r, peak - eave, 1, 1, true, (i / 12) * TAU, TAU / 12);
      g.translate(t.x, eave + (peak - eave) / 2, t.z);
      put(i % 2 ? mats.neonTent : mats.neonTentDim, g);
    }
    const skirt = new THREE.CylinderGeometry(r, r, eave, 14, 1, true);
    skirt.translate(t.x, eave / 2, t.z);
    put(mats.nightCanvas, skirt);
    const ring = new THREE.TorusGeometry(r + 0.06, 0.08, 4, 18);
    ring.rotateX(Math.PI / 2);
    ring.translate(t.x, eave, t.z);
    put(mats.uvPink, ring);
    // a blacklight mural band, and a klown face over the door
    const mural = new THREE.CylinderGeometry(r + 0.04, r + 0.04, 1.4, 12, 1, true);
    mural.translate(t.x, 1.0, t.z);
    put(mats.blacklight, mural);
    const face = faceTo(t.x, t.z);
    const px = t.x + Math.cos(face) * (r - 0.1);
    const pz = t.z + Math.sin(face) * (r - 0.1);
    const yaw = -face + Math.PI / 2;
    put(mats.klownBoard, box(2.6, 1.8, 0.1, px + Math.cos(face) * 0.2, eave + 0.9, pz + Math.sin(face) * 0.2, yaw));
    put(SIGNS[t.seed % SIGNS.length], box(2.2, 1.2, 0.1, px - Math.cos(face) * 0.4, 1.7, pz - Math.sin(face) * 0.4, yaw));
    put(mats.steel, box(0.12, peak + 0.6, 0.12, t.x, (peak + 0.6) / 2, t.z));
    // the peak flag on its own pivot, so it flaps in the wind off the mast
    const flag = new THREE.Group();
    flag.position.set(t.x, peak + 0.2, t.z);
    flag.rotation.y = -(face + 1.6);
    flag.name = `ride-flag-${t.seed}`;
    grp.add(flag);
    addMerged(flag, [box(0.9, 0.5, 0.04, 0.45, 0, 0)], mats.rag, "tent flag");
    motion?.addFlap(flag, { phase: t.seed * 0.01, amp: 0.45, lift: 0.14, rate: 14 });
    // sawdust floor and confetti under the tent, trodden in
    const floor = new THREE.CircleGeometry(r + 1.6, 16);
    floor.rotateX(-Math.PI / 2);
    floor.translate(t.x, 0.045, t.z);
    put(mats.sawdust, floor);
  }

  /* -------------------------------------------------------------- a front */

  function front(w) {
    const m = new THREE.Matrix4().makeRotationY(w.yaw).setPosition(w.x, 0, w.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const wide = 4.5 + (w.seed % 4) * 1.1;
    const high = 5.5 + (w.seed % 5) * 0.9;
    // half the fronts are painted windows, half are a wall of pasted show bills
    const skin = w.seed % 2 ? mats.facade : mats.poster;
    add(skin, box(wide, high, 0.26, 0, high / 2, 0));
    for (let i = 0; i < 3; i++) {
      add(skin, box(wide / 3 - 0.15, 0.7 + ((w.seed + i) % 4) * 0.4, 0.3, -wide / 2 + wide / 6 + i * (wide / 3), high + 0.35, 0));
    }
    add(mats.uvCyan, box(wide * 0.9, 0.09, 0.07, 0, high + 0.06, -0.18));
    add(mats.blacklight, box(wide * 0.86, 0.7, 0.05, 0, 0.5, -0.18));
    for (const sd of [-1, 1]) {
      add(mats.steel, box(0.15, high + 0.4, 0.15, sd * (wide / 2 - 0.35), (high + 0.4) / 2, 0.45));
      add(mats.steel, strut(V(sd * (wide / 2 - 0.35), high - 0.5, 0.35), V(sd * (wide / 2 - 2.8), 0, 2.0), 0.1, 0.1));
    }
  }

  /* --------------------------------------------------------------- a sign */

  function sign(s) {
    const m = new THREE.Matrix4().makeRotationY(s.yaw).setPosition(s.x, 0, s.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const wide = 2.6 + (s.seed % 3) * 0.6;
    const high = 1.6 + (s.seed % 3) * 0.4;
    const base = 2.2 + (s.seed % 4) * 0.5;
    for (const sd of [-1, 1]) add(mats.steel, box(0.13, base + high, 0.13, sd * (wide / 2 - 0.15), (base + high) / 2, 0));
    add(SIGNS[s.seed % SIGNS.length], box(wide, high, 0.1, 0, base + high / 2, 0));
    add(mats.uvLamp, box(wide * 0.85, 0.07, 0.06, 0, base + high + 0.12, 0.16));
    add(mats.uvPink, box(wide, 0.08, 0.06, 0, base + high - 0.1, -0.12));
  }

  /* ---------------------------------------------------------- a klown pole */

  function pole(p) {
    const m = new THREE.Matrix4().makeRotationY(p.yaw).setPosition(p.x, 0, p.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const h = 5.4 + (p.seed % 5) * 0.4;
    add(mats.steel, box(0.18, h, 0.18, 0, h / 2, 0));
    // the head: a bone ball, hollow sockets, a grin and a hat
    const head = new THREE.SphereGeometry(0.62, 8, 6);
    head.scale(1, 1.1, 0.95);
    head.translate(0, h + 0.6, 0);
    add(mats.uvBone, head);
    for (const sd of [-1, 1]) {
      add(mats.trim, box(0.34, 0.36, 0.16, sd * 0.26, h + 0.72, 0.55));
      add(mats.uvCyan, box(0.14, 0.14, 0.08, sd * 0.26, h + 0.72, 0.64));
      add(mats.uvPink, box(0.34, 0.08, 0.12, sd * 0.26, h + 0.98, 0.58, 0, 0, sd * 0.4));
    }
    for (let i = 0; i < 5; i++) {
      add(i % 2 ? mats.uvPink : mats.uvBone, box(0.14, 0.2, 0.12, -0.32 + i * 0.16, h + 0.3 + Math.abs(i - 2) * 0.05, 0.58));
    }
    const hat = new THREE.ConeGeometry(0.42, 1.1, 8);
    hat.translate(0, h + 1.6, 0);
    add(mats.neonTent, hat);
    const pom = new THREE.SphereGeometry(0.14, 6, 5);
    pom.translate(0.05, h + 2.2, 0);
    add(mats.uvLime, pom);
    // a lantern at the foot
    const lamp = new THREE.BoxGeometry(0.24, 0.3, 0.24);
    lamp.translate(0, 2.2, 0.2);
    add(mats.uvLamp, lamp);
  }

  /* -------------------------------------------------------------- a booth */

  function booth(b) {
    const m = new THREE.Matrix4().makeRotationY(b.yaw).setPosition(b.x, 0, b.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    add(mats.nightCanvas, box(2.4, 2.2, 1.8, 0, 1.1, 0));
    add(mats.neonTent, box(2.8, 0.16, 2.2, 0, 2.3, 0));
    add(mats.poster, box(2.4, 0.9, 0.1, 0, 1.6, 0.92));
    add(mats.uvDark, box(1.4, 0.5, 0.1, 0, 1.55, 0.95));
    add(SIGNS[(b.seed + 1) % SIGNS.length], box(2.0, 1.0, 0.1, 0, 3.0, 0));
    add(mats.uvLamp, box(1.9, 0.07, 0.06, 0, 2.42, 1.0));
    add(mats.uvPink, box(2.6, 0.09, 0.07, 0, 2.18, -0.9));
  }

  /* -------------------------------------------------------------- an arch */

  function arch(a) {
    const m = new THREE.Matrix4().makeRotationY(a.yaw).setPosition(a.x, 0, a.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const half = a.width / 2;
    for (const sd of [-1, 1]) {
      add(mats.steel, box(0.34, 7.4, 0.34, sd * half, 3.7, 0));
      add(mats.steel, box(0.9, 0.6, 0.9, sd * half, 0.3, 0));
    }
    add(mats.steel, box(a.width + 0.8, 0.4, 0.4, 0, 7.4, 0));
    add(mats.signCarnival, box(a.width, a.width * 0.32, 0.12, 0, 6.2, 0));
    add(mats.uvPink, box(a.width, 0.12, 0.1, 0, 7.8, -0.2));
    add(mats.uvCyan, box(a.width, 0.1, 0.1, 0, 5.1, -0.2));
    // bunting across the road
    for (let i = 0; i < 7; i++) {
      add(i % 2 ? mats.uvCyan : mats.uvPink, box(0.5, 0.4, 0.04, -half + 0.6 + i * (a.width - 1.2) / 6, 6.7, 0.2));
    }
  }

  const poles = [];
  const BUILD = {
    tent,
    wall: front,
    sign,
    booth,
    arch,
    pole: (p) => {
      pole(p);
      poles.push(p);
    },
  };

  // the whole field merges into one mesh per material, not one per piece
  for (const item of layout) {
    const build = BUILD[item.kind];
    if (build) build(item);
  }
  flush("rides");

  // strings of bulbs between the klown poles, sagging over the ground
  for (let i = 0; i < poles.length - 1; i++) {
    const a = poles[i];
    const b = poles[i + 1];
    const len = Math.hypot(b.x - a.x, b.z - a.z);
    if (len > 16) continue;
    const h = 4.6;
    put(mats.steel, strut(V(a.x, h, a.z), V((a.x + b.x) / 2, h - 0.7, (a.z + b.z) / 2), 0.03, 0.03));
    put(mats.steel, strut(V((a.x + b.x) / 2, h - 0.7, (a.z + b.z) / 2), V(b.x, h, b.z), 0.03, 0.03));
    for (let k = 1; k < 5; k++) {
      const t = k / 5;
      const x = a.x + (b.x - a.x) * t;
      const z = a.z + (b.z - a.z) * t;
      const y = h - 0.7 * Math.sin(t * Math.PI);
      const bulb = new THREE.SphereGeometry(0.12, 6, 5);
      bulb.translate(x, y - 0.2, z);
      put(k % 2 ? mats.uvLamp : mats.lamp, bulb);
    }
  }
  flush("lights");

  return {
    tents: layout.filter((i) => i.kind === "tent").length,
    walls: layout.filter((i) => i.kind === "wall").length,
    signs: layout.filter((i) => i.kind === "sign").length,
    poles: poles.length,
    arches: layout.filter((i) => i.kind === "arch").length,
  };
}
