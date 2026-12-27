import * as THREE from "three";
import { seeded } from "./textures.js";
import { box, strut, addMerged } from "./parts.js";
import { RING, isFree, openGround } from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The wreck belt: the Mad Max end of the yard.
 *
 * Out past the settlement, on the open grit between the plots and the wall,
 * rusted cars and buggies stand where they stopped, half sunk in the dust, with
 * spikes on the noses, cages of scaffold and pennants of rag. Tankers rust on
 * their rims, walls of tyres and welded spikes cross the ground, drums burn, and
 * scrap lookouts watch the wall.
 *
 * `wreckLayout` decides where every piece stands, as plain data, so the tests can
 * check the belt against the bowl, the plots, the roads and the wall before any
 * of it is built.
 */
export function wreckLayout(seed = 31337, extra = []) {
  const rnd = seeded(seed);
  const placed = [];

  /**
   * Fills `count` spots in a ring band, clear of everything already standing.
   * `room` is the ground the piece needs.
   */
  const fill = (kind, count, room, from = 20, to = 48) => {
    let made = 0;
    for (let tries = 0; tries < 40000 && made < count; tries++) {
      const a = rnd() * TAU;
      const r = from + rnd() * (to - from);
      const x = RING.x + Math.cos(a) * r;
      const z = RING.z + Math.sin(a) * r;
      if (!openGround(x, z, room)) continue;
      // the rides are already down when the belt is set out, so they are ground
      // that is taken
      if (extra.length && !isFree(x, z, extra, room)) continue;
      if (!isFree(x, z, placed, 0.3)) continue;
      placed.push({
        kind,
        x: +x.toFixed(2),
        z: +z.toFixed(2),
        yaw: +(rnd() * TAU).toFixed(3),
        r: room,
        scale: +(0.85 + rnd() * 0.35).toFixed(3),
        seed: Math.floor(rnd() * 1e6),
      });
      made += 1;
    }
  };

  fill("wreck", 26, 2.8);
  fill("buggy", 12, 2.4);
  fill("tanker", 3, 5.5, 24, 46);
  fill("spikes", 10, 2.0);
  fill("tyres", 14, 1.7);
  fill("drum", 22, 1.2);
  fill("tower", 6, 2.6, 24, 46);

  return placed;
}

/** Builds the belt from its layout. */
export function buildWrecks(root, mats, { baseY = 0, layout = wreckLayout() } = {}) {
  const grp = new THREE.Group();
  grp.position.y = baseY;
  grp.name = "wrecks and raiders";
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

  // rust and faded paint, one tin per hull, over the rust map
  const paints = ["#ffffff", "#b9a68c", "#8f8f8a", "#a08060", "#8c6a5a", "#7f8090", "#b09060"].map((hex) => {
    const m = mats.rustPlate.clone();
    m.color.set(hex);
    m.name = "hull";
    return m;
  });
  const paintOf = (i) => paints[Math.abs(Math.round(i)) % paints.length];

  const wheel = (r, w, x, y, z, spin = 0) => {
    const g = new THREE.CylinderGeometry(r, r, w, 8);
    g.rotateX(Math.PI / 2);
    if (spin) g.rotateZ(spin);
    g.translate(x, y, z);
    return g;
  };

  const spike = (len, r, x, y, z, dirY = 0) => {
    const c = new THREE.ConeGeometry(r, len, 4);
    if (dirY) c.rotateX(dirY);
    else c.rotateZ(-Math.PI / 2);
    c.translate(x, y, z);
    return c;
  };

  /* ------------------------------------------------------------- the pieces */

  function wreck(v) {
    const m = new THREE.Matrix4().makeRotationY(v.yaw).setPosition(v.x, 0, v.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const p = paintOf(v.x + v.z);
    const sunk = 0.18;
    // body, roof and a bent bonnet, sitting low in the grit
    add(p, box(4.6, 0.9, 2.1, 0, 0.55 - sunk, 0));
    add(p, box(2.2, 0.75, 1.9, -0.5, 1.25 - sunk, 0, 0, 0.06, 0));
    add(mats.scrap, box(1.5, 0.35, 2.0, 1.9, 0.85 - sunk, 0, 0, -0.22, 0));
    // one wheel left on, one lying beside it
    add(mats.tire, wheel(0.5, 0.32, 1.5, 0.5, 1.05));
    add(mats.tire, wheel(0.5, 0.32, -3.1, 0.16, 1.9, 0.3));
    // torn panels and a welded spike bar
    add(mats.scrap, box(1.2, 1.0, 0.08, -1.4, 1.0, 1.05, 0, 0.2, 0));
    for (let i = 0; i < 4; i++) add(mats.steel, spike(0.9, 0.1, 2.6, 1.05, -0.75 + i * 0.45));
    // a cage over the cab, and a rag pennant
    add(mats.steel, strut(V(0.4, 1.5, -0.85), V(-1.6, 2.4, -0.85), 0.09, 0.09));
    add(mats.steel, strut(V(0.4, 1.5, 0.85), V(-1.6, 2.4, 0.85), 0.09, 0.09));
    add(mats.steel, strut(V(-1.6, 2.4, -0.85), V(-1.6, 2.4, 0.85), 0.09, 0.09));
    add(mats.rag, box(0.9, 0.5, 0.04, -2.0, 2.7, 0.4));
    // a scatter of plates and a chain
    add(mats.scrap, box(0.8, 0.12, 0.6, 1.1, 0.15, -1.8, 0.4));
    add(mats.steel, strut(V(-2.4, 0.6, -1.0), V(-3.6, 0.1, -1.4), 0.06, 0.06));
  }

  function buggy(v) {
    const m = new THREE.Matrix4().makeRotationY(v.yaw).setPosition(v.x, 0, v.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    // open frame of bolted plate, engine on the nose, roll cage, four wheels
    add(mats.armourPlate, box(3.8, 0.4, 1.7, 0, 0.72, 0));
    add(mats.armourPlate, box(0.9, 0.5, 1.5, -1.6, 1.0, 0));
    add(mats.scrap, box(1.1, 0.7, 1.6, 1.9, 0.95, 0));
    add(mats.steel, box(0.5, 0.6, 0.5, 2.3, 1.4, 0));
    for (const sd of [-1, 1]) {
      add(mats.steel, strut(V(-0.3, 1.05, sd * 0.75), V(-1.5, 2.25, sd * 0.75), 0.1, 0.1));
      add(mats.steel, strut(V(0.7, 2.1, sd * 0.75), V(0.7, 1.1, sd * 0.75), 0.09, 0.09));
    }
    add(mats.steel, strut(V(-1.5, 2.25, -0.75), V(-1.5, 2.25, 0.75), 0.1, 0.1));
    add(mats.steel, strut(V(0.7, 2.1, -0.75), V(0.7, 2.1, 0.75), 0.09, 0.09));
    add(mats.cloth, box(0.55, 0.6, 0.55, -0.8, 1.35, 0));
    for (const [wx, wz] of [
      [1.3, 0.95],
      [-1.3, 0.95],
      [1.3, -0.95],
      [-1.3, -0.95],
    ]) {
      add(mats.tire, wheel(0.55, 0.4, wx, 0.55, wz));
    }
    for (let i = 0; i < 5; i++) add(mats.steel, spike(0.8, 0.11, 2.9, 0.95, -0.7 + i * 0.35));
    for (const sd of [-1, 1]) {
      const t = new THREE.CylinderGeometry(0.08, 0.08, 1.3, 6);
      t.translate(-2.0, 1.7, sd * 0.45);
      add(mats.steel, t);
    }
    add(mats.rag, box(1.0, 0.45, 0.03, -2.3, 2.8, 0.5));
  }

  function tanker(v) {
    const m = new THREE.Matrix4().makeRotationY(v.yaw).setPosition(v.x, 0, v.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    // cab, long tank, six wheels, a ladder and a spike bumper
    add(mats.armourPlate, box(2.6, 2.2, 2.6, 3.4, 1.5, 0));
    add(mats.trim, box(1.4, 0.8, 2.4, 3.6, 2.2, 0));
    const tank = new THREE.CylinderGeometry(1.25, 1.25, 7.4, 12);
    tank.rotateZ(Math.PI / 2);
    tank.translate(-1.6, 1.9, 0);
    add(mats.drum, tank);
    add(mats.armourPlate, box(7.6, 0.5, 2.4, -1.6, 0.85, 0));
    for (const [wx, wz] of [
      [3.4, 1.2],
      [3.4, -1.2],
      [-2.4, 1.3],
      [-2.4, -1.3],
      [-4.2, 1.3],
      [-4.2, -1.3],
    ]) {
      add(mats.tire, wheel(0.72, 0.45, wx, 0.72, wz));
    }
    for (const sd of [-1, 1]) add(mats.steel, strut(V(-5.0, 0.9, sd * 1.1), V(-5.0, 3.0, sd * 1.0), 0.1, 0.1));
    for (let i = 0; i < 3; i++) add(mats.steel, box(0.1, 0.1, 2.4, -5.0 + i * 0.01, 1.4 + i * 0.55, 0));
    for (let i = 0; i < 6; i++) add(mats.steel, spike(1.1, 0.13, 5.0, 1.2, -1.2 + i * 0.48));
    // a bone emblem on the tank
    const skull = new THREE.SphereGeometry(0.32, 8, 6);
    skull.translate(1.4, 3.1, 0);
    add(mats.uvBone, skull);
    add(mats.rag, box(1.4, 0.7, 0.04, -3.0, 3.4, 0.8));
  }

  function spikeWall(v) {
    const m = new THREE.Matrix4().makeRotationY(v.yaw).setPosition(v.x, 0, v.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    add(mats.scrap, box(4.4, 0.9, 0.5, 0, 0.45, 0));
    for (let i = 0; i < 7; i++) add(mats.steel, spike(1.5, 0.13, -1.8 + i * 0.6, 1.5, 0, -0.25));
    for (const sd of [-1, 1]) add(mats.steel, strut(V(sd * 2.2, 0, 0), V(sd * 2.8, 0, 1.2), 0.12, 0.12));
    add(mats.steel, strut(V(-2.0, 0.7, 0.2), V(2.0, 0.7, 0.2), 0.06, 0.06));
  }

  function tyreWall(v) {
    const m = new THREE.Matrix4().makeRotationY(v.yaw).setPosition(v.x, 0, v.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const row = 3 + Math.floor((v.seed % 100) / 34);
    for (let i = 0; i < row; i++) {
      for (let k = 0; k < 2 + (i % 2); k++) {
        const t = new THREE.TorusGeometry(0.5, 0.18, 6, 12);
        t.rotateX(Math.PI / 2);
        t.translate(-row * 0.5 + i * 1.05, 0.2 + k * 0.34, (k % 2 ? 0.1 : -0.1));
        add(mats.tire, t);
      }
    }
    add(mats.scrap, box(1.4, 0.7, 0.1, -row * 0.5 + 0.4, 0.9, 0.5, 0.3));
  }

  function fireDrum(v) {
    const m = new THREE.Matrix4().makeRotationY(v.yaw).setPosition(v.x, 0, v.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const d = new THREE.CylinderGeometry(0.32, 0.32, 1.0, 10);
    d.translate(0, 0.5, 0);
    add(mats.drum, d);
    if (v.seed % 2) {
      const d2 = new THREE.CylinderGeometry(0.3, 0.3, 0.9, 10);
      d2.rotateZ(Math.PI / 2);
      d2.translate(0.95, 0.3, 0.4);
      add(mats.drum, d2);
    }
    // a fire in the drum, unlit so it glows in any light
    const flame = new THREE.ConeGeometry(0.34, 1.3, 7, 1, true);
    flame.translate(0, 1.5, 0);
    add(mats.flameHot, flame);
    const flame2 = new THREE.ConeGeometry(0.2, 0.9, 6, 1, true);
    flame2.translate(0.05, 1.2, 0.08);
    add(mats.flame, flame2);
    // a scrap shield against the wind
    add(mats.scrap, box(1.6, 1.1, 0.08, -0.9, 0.55, 0.5, 0.5));
  }

  function tower(v) {
    const m = new THREE.Matrix4().makeRotationY(v.yaw).setPosition(v.x, 0, v.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const h = 5.5 + (v.seed % 7) * 0.4;
    for (const sx of [-1, 1]) {
      for (const sz of [-1, 1]) add(mats.steel, strut(V(sx * 1.5, 0, sz * 1.5), V(sx * 0.9, h, sz * 0.9), 0.16, 0.16));
    }
    // laced sides, so the legs read as a scaffold
    for (let k = 0; k < 4; k++) {
      const y = 0.9 + k * (h / 5);
      add(mats.steel, box(2.4, 0.07, 0.07, 0, y, 1.4));
      add(mats.steel, box(0.07, 0.07, 2.4, 1.4, y, 0));
    }
    add(mats.wood, box(3.0, 0.18, 3.0, 0, h, 0));
    add(mats.steel, box(3.2, 0.1, 0.1, 0, h + 1.0, 1.5));
    add(mats.steel, box(3.2, 0.1, 0.1, 0, h + 1.0, -1.5));
    // a burnt pennant, and a spike on the mast
    add(mats.rag, box(1.3, 0.7, 0.04, 0.9, h + 2.0, 0.2));
    add(mats.steel, box(0.12, 2.6, 0.12, 0, h + 1.3, 0));
    const horn = new THREE.ConeGeometry(0.22, 0.9, 5);
    horn.translate(0, h + 2.9, 0);
    add(mats.steel, horn);
  }

  const BUILD = {
    wreck,
    buggy,
    tanker,
    spikes: spikeWall,
    tyres: tyreWall,
    drum: fireDrum,
    tower,
  };

  // every piece merges into one mesh per material at the end, so the whole belt
  // costs a handful of draw calls and not one per wreck
  for (const v of layout) {
    const build = BUILD[v.kind];
    if (build) build(v);
  }
  flush("belt");

  return {
    pieces: layout.length,
    wrecks: layout.filter((v) => v.kind === "wreck").length,
    buggies: layout.filter((v) => v.kind === "buggy").length,
  };
}
