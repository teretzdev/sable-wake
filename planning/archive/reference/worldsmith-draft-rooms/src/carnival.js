import * as THREE from "three";
import { seeded } from "./textures.js";
import { box, strut, addMerged } from "./parts.js";
import { CARNIVAL, RING } from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The Dark Carnival: the loud fairground end of the yard.
 *
 * Three big tents in neon stripes, with neon rings round their eaves, blacklight
 * murals at their feet and a painted klown face over each door. Round them stand
 * fake fronts, flat painted walls on legs like a cheap show, and tall blacklight
 * signs on posts: words in paint that glow in the dark. One is a giant klown
 * mouth that the crowd walks into.
 *
 * All of it is scenery: the tents and walls take the sun, the paint and the signs
 * are unlit so they stay bright, and none of the paint casts a shadow.
 */
export function buildCarnival(root, mats, { baseY = 0, motion } = {}) {
  const rnd = seeded(9177);
  const grp = new THREE.Group();
  grp.position.y = baseY;
  grp.name = "dark carnival";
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

  const SIGNS = {
    carnival: mats.signCarnival,
    funhouse: mats.signFunhouse,
    freaks: mats.signFreaks,
    hatchet: mats.signHatchet,
  };

  /* ------------------------------------------------------------ big tents */

  function bigTent(t) {
    // each big tent gets its own group, so a click on it can switch its lamp on
    const tentGrp = new THREE.Group();
    tentGrp.name = `tent-${t.id}`;
    tentGrp.userData.click = "tent";
    grp.add(tentGrp);
    let tstore = new Map();
    const put = (mat, geo) => {
      if (!tstore.has(mat)) tstore.set(mat, []);
      tstore.get(mat).push(geo);
    };
    // the roof: neon stripes, every other slice dimmed
    const slices = 18;
    for (let i = 0; i < slices; i++) {
      const g = new THREE.ConeGeometry(t.r, t.peak - t.eave, 1, 1, true, (i / slices) * TAU, TAU / slices);
      g.translate(t.x, t.eave + (t.peak - t.eave) / 2, t.z);
      put(i % 2 ? mats.neonTent : mats.neonTentDim, g);
    }

    // the walls: dark canvas with a band of blacklight murals at the foot
    const skirt = new THREE.CylinderGeometry(t.r, t.r, t.eave, 24, 1, true);
    skirt.translate(t.x, t.eave / 2, t.z);
    put(mats.nightCanvas, skirt);
    const mural = new THREE.CylinderGeometry(t.r + 0.05, t.r + 0.05, 2.1, 18, 1, true);
    mural.translate(t.x, 1.45, t.z);
    put(mats.blacklight, mural);

    // a neon ring at the eave and another at the foot, so the tent is outlined
    for (const [y, mat] of [
      [t.eave, mats.uvPink],
      [2.6, mats.uvCyan],
    ]) {
      const ring = new THREE.TorusGeometry(t.r + 0.07, 0.1, 4, 26);
      ring.rotateX(Math.PI / 2);
      ring.translate(t.x, y, t.z);
      put(mat, ring);
    }

    // masts, guy ropes and pegs
    for (let i = 0; i < 8; i++) {
      const a = (i / 8) * TAU + 0.25;
      const mx = t.x + Math.cos(a) * (t.r - 0.3);
      const mz = t.z + Math.sin(a) * (t.r - 0.3);
      put(mats.steel, strut(V(mx, 0, mz), V(mx, t.eave, mz), 0.15, 0.15));
      put(
        mats.steel,
        strut(V(mx, t.eave - 0.15, mz), V(t.x + Math.cos(a) * (t.r + 3), 0.12, t.z + Math.sin(a) * (t.r + 3)), 0.05, 0.05),
      );
      put(mats.steel, box(0.2, 0.4, 0.2, t.x + Math.cos(a) * (t.r + 3), 0.2, t.z + Math.sin(a) * (t.r + 3)));
    }
    put(mats.steel, box(0.24, t.peak + 1.6, 0.24, t.x, (t.peak + 1.6) / 2, t.z));
    // a neon crown at the peak
    const crown = new THREE.TorusGeometry(0.7, 0.09, 4, 14);
    crown.rotateX(Math.PI / 2);
    crown.translate(t.x, t.peak + 0.6, t.z);
    put(mats.uvCyan, crown);

    // the porch, turned towards the bowl: two posts, an awning and a sign
    const face = Math.atan2(RING.z - t.z, RING.x - t.x);
    const px = t.x + Math.cos(face) * (t.r - 0.2);
    const pz = t.z + Math.sin(face) * (t.r - 0.2);
    const yaw = -face + Math.PI / 2;
    for (const sd of [-1, 1]) {
      put(mats.steel, strut(V(px + Math.sin(face) * sd * 2.6, 0, pz - Math.cos(face) * sd * 2.6), V(px + Math.sin(face) * sd * 2.6, t.eave - 0.5, pz - Math.cos(face) * sd * 2.6), 0.17, 0.17));
    }
    put(mats.neonTent, box(3.6, 0.1, 6.2, px + Math.cos(face) * 1.7, t.eave - 0.55, pz + Math.sin(face) * 1.7, yaw));
    // a klown face and a painted sign over the door
    const klown = box(4.4, 3.0, 0.1, px + Math.cos(face) * 0.3, t.eave + 1.5, pz + Math.sin(face) * 0.3);
    klown.applyMatrix4(new THREE.Matrix4().makeRotationY(yaw));
    put(mats.klownBoard, klown);
    const signMat = [mats.signCarnival, mats.signFreaks, mats.signFunhouse][t.paint % 3];
    const sign = box(4.0, 2.0, 0.12, px - Math.cos(face) * 0.5, 2.6, pz - Math.sin(face) * 0.5, yaw);
    put(signMat, sign);
    put(mats.uvLamp, box(3.8, 0.09, 0.07, px - Math.cos(face) * 0.56, 3.7, pz - Math.sin(face) * 0.56, yaw));
    // a doorway: a black opening, so the tent reads as open
    put(mats.uvDark, box(3.0, 2.5, 0.08, px + Math.cos(face) * 0.1, 1.3, pz + Math.sin(face) * 0.1, yaw));
    put(mats.uvPink, box(3.2, 0.12, 0.1, px + Math.cos(face) * 0.12, 2.62, pz + Math.sin(face) * 0.12, yaw));

    // a flag on the peak, cut like a hatchet blade, on its own pivot so it
    // flaps from the mast, and sawdust under the door
    const fy = t.peak + 1.4;
    const flag = new THREE.Group();
    flag.position.set(t.x, fy, t.z);
    flag.rotation.y = -(face + 1.6);
    flag.name = `carnival-flag-${CARNIVAL.tents.indexOf(t)}`;
    tentGrp.add(flag);
    addMerged(flag, [box(2.2, 1.5, 0.05, 1.2, 0, 0)], mats.rag, "tent flag");
    addMerged(flag, [box(0.9, 0.5, 0.06, 2.5, 0.2, 0.03)], mats.uvLime, "tent flag tip");
    motion?.addFlap(flag, { phase: t.x * 0.4 + t.z * 0.3, amp: 0.4, lift: 0.12 });
    const floor = new THREE.CircleGeometry(t.r + 2.0, 20);
    floor.rotateX(-Math.PI / 2);
    floor.translate(t.x, 0.045, t.z);
    put(mats.sawdust, floor);

    for (const [mat, geoms] of tstore) addMerged(tentGrp, geoms, mat, `tent ${mat.name || "part"}`);
    tstore = new Map();

    // a warm lamp inside, dark until the tent is clicked
    const lamp = new THREE.PointLight(0xffc37a, 0, t.r * 3.6, 2);
    lamp.position.set(t.x + Math.cos(face) * (t.r * 0.45), 3.2, t.z + Math.sin(face) * (t.r * 0.45));
    lamp.userData.power = 30 + t.r * 2;
    lamp.name = `tent-lamp-${t.id}`;
    tentGrp.add(lamp);
    tentGrp.userData.lamp = lamp;
  }

  for (const t of CARNIVAL.tents) bigTent(t);

  /* --------------------------------------------------------- the fake fronts */

  // flat painted walls on legs: a show is dressed with fronts, not buildings
  function fakeWall(w) {
    const m = new THREE.Matrix4().makeRotationY(w.yaw).setPosition(w.x, 0, w.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    // painted windows on one front, a wall of show bills on the next
    const skin = rnd() < 0.5 ? mats.facade : mats.poster;
    add(skin, box(w.w, w.h, 0.3, 0, w.h / 2, 0));
    // a jagged top, so the skyline is not flat
    for (let i = 0; i < 4; i++) {
      const bw = w.w / 4 - 0.2;
      add(skin, box(bw, 0.9 + rnd() * 1.6, 0.34, -w.w / 2 + bw / 2 + i * (w.w / 4), w.h + 0.45, 0));
    }
    // a neon tube along the top and a blacklight strip at the foot
    add(mats.uvCyan, box(w.w * 0.94, 0.1, 0.08, 0, w.h + 0.1, -0.2));
    add(mats.blacklight, box(w.w * 0.9, 0.8, 0.06, 0, 0.55, -0.2));
    // legs and braces at the back, so it reads as a set piece
    for (const sd of [-1, 1]) {
      add(mats.steel, box(0.18, w.h + 0.6, 0.18, sd * (w.w / 2 - 0.4), (w.h + 0.6) / 2, 0.5));
      add(mats.steel, strut(V(sd * (w.w / 2 - 0.4), w.h - 0.4, 0.4), V(sd * (w.w / 2 - 3.2), 0, 2.4), 0.12, 0.12));
    }
    add(mats.steel, box(0.16, 0.5, 0.16, 0, 0.25, 2.2));
  }

  for (const w of CARNIVAL.walls) fakeWall(w);
  flush("fake front");

  /* --------------------------------------------------------- the klown mouth */

  // a giant painted klown face over a doorway, so the crowd walks into the mouth
  {
    const k = CARNIVAL.mouth;
    const m = new THREE.Matrix4().makeRotationY(k.yaw).setPosition(k.x, 0, k.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));

    // the board behind the face, and a black throat in the doorway. The front
    // of the whole piece is local +z, so every part sits at a positive z.
    add(mats.darkHarlequin, box(8.4, 8.6, 0.4, 0, 4.3, 0));
    add(mats.uvDark, box(3.2, 3.4, 0.2, 0, 1.7, 0.12));

    // the face: a pale plate, two hollow sockets with a pin of light, a nose
    // and a tall klown hat
    add(mats.uvBone, box(6.6, 3.6, 0.22, 0, 7.0, 0.3));
    for (const sd of [-1, 1]) {
      add(mats.trim, box(1.1, 1.3, 0.14, sd * 1.6, 7.1, 0.42));
      add(mats.uvCyan, box(0.4, 0.4, 0.1, sd * 1.6, 7.1, 0.48));
      add(mats.uvPink, box(1.7, 0.24, 0.14, sd * 1.5, 8.0, 0.42, 0, 0, sd * 0.4));
    }
    const noseGeo = new THREE.SphereGeometry(0.6, 10, 8);
    noseGeo.translate(0, 6.5, 0.5);
    add(mats.uvOrange, noseGeo);
    const hat = new THREE.ConeGeometry(2.4, 3.2, 10);
    hat.translate(0, 9.9, 0.1);
    add(mats.neonTent, hat);

    // the mouth round the doorway: painted lips and big teeth across the top
    for (let i = 0; i <= 10; i++) {
      const t = -1 + (i / 10) * 2;
      add(mats.uvPink, box(0.5, 0.6, 0.26, t * 2.1, 3.35 + Math.abs(t) * 0.9, 0.42));
      if (i % 2 === 0) add(mats.uvBone, box(0.34, 0.75, 0.22, t * 2.1, 2.9 + Math.abs(t) * 0.9, 0.5));
    }
    // neon rim round the throat, so the mouth glows from inside
    add(mats.uvCyan, box(0.12, 3.4, 0.12, -1.6, 1.7, 0.4));
    add(mats.uvCyan, box(0.12, 3.4, 0.12, 1.6, 1.7, 0.4));
    add(mats.uvLime, box(3.3, 0.12, 0.12, 0, 3.4, 0.4));
    // a sign over the whole thing
    add(mats.signFunhouse, box(5.4, 1.7, 0.12, 0, 10.9, 0.3));
    // legs behind the board
    for (const sd of [-1, 1]) add(mats.steel, box(0.3, 4.2, 0.3, sd * 3.4, 2.1, -0.6));
  }
  flush("klown mouth");

  /* --------------------------------------------------------------- signs */

  function signPost(s) {
    const m = new THREE.Matrix4().makeRotationY(s.yaw).setPosition(s.x, 0, s.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    // two posts and a cross bar, so the sign stands over the road
    for (const sd of [-1, 1]) {
      add(mats.steel, box(0.16, s.h + 2.6, 0.16, sd * (s.w / 2 - 0.2), (s.h + 2.6) / 2, 0));
    }
    add(mats.steel, box(s.w, 0.16, 0.16, 0, s.h + 1.4, 0));
    add(SIGNS[s.kind], box(s.w, s.h, 0.12, 0, s.h / 2 + 1.4, 0));
    // a hood with a violet tube under it, and a neon edge above
    add(mats.steel, box(s.w * 0.9, 0.18, 0.5, 0, s.h + 1.5, 0.3));
    add(mats.uvLamp, box(s.w * 0.8, 0.08, 0.07, 0, s.h + 1.42, 0.34));
    add(mats.uvPink, box(s.w, 0.09, 0.07, 0, s.h + 1.3, -0.15));
  }

  for (const s of CARNIVAL.signs) signPost(s);
  flush("sign");

  return {
    tents: CARNIVAL.tents.length,
    walls: CARNIVAL.walls.length,
    signs: CARNIVAL.signs.length,
  };
}
