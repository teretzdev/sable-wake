import * as THREE from "three";
import { box, strut, addMerged } from "./parts.js";
import { COOL } from "./plan.js";

const TAU = Math.PI * 2;

/**
 * The cartoon corner, after the flat ink of Cool World.
 *
 * A painted city front stands at the north gate, drawn like a movie backlot
 * flat: wobbly buildings in flat neon paint, a big moon, a road, and a heavy
 * black outline round everything. Three doodle cards on posts stand round the
 * yard, the painted girl on a black card. A checkerboard patch of floor runs
 * under the front, with a neon border.
 *
 * The paint boards take the sun, the doodle cards and the sign are unlit so
 * they stay bright, and none of it casts a shadow.
 */
export function buildCoolWorld(root, mats, { baseY = 0 } = {}) {
  const grp = new THREE.Group();
  grp.position.y = baseY;
  grp.name = "cool world";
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

  /* ------------------------------------------------- the painted city front */

  const w = COOL.wall;
  {
    const m = new THREE.Matrix4().makeRotationY(w.yaw).setPosition(w.x, 0, w.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));

    // the board itself, with a black frame of painted timber round it
    add(mats.cartoonCity, box(w.w, w.h, 0.28, 0, w.h / 2, 0));
    add(mats.cartoonPanel, box(w.w + 0.5, 0.34, 0.4, 0, 0.17, 0));
    add(mats.cartoonPanel, box(w.w + 0.5, 0.34, 0.4, 0, w.h + 0.17, 0));
    for (const sd of [-1, 1]) {
      add(mats.cartoonPanel, box(0.34, w.h + 0.6, 0.42, sd * (w.w / 2 + 0.2), (w.h + 0.6) / 2, 0));
      // legs at the back, so the flat stands up like a show front
      add(mats.steel, strut(new THREE.Vector3(sd * (w.w / 2 - 0.4), 0, -1.2), new THREE.Vector3(sd * (w.w / 2 - 0.4), w.h * 0.8, -0.2), 0.14, 0.14));
      add(mats.steel, strut(new THREE.Vector3(sd * (w.w / 2 - 1.8), 0, -1.5), new THREE.Vector3(sd * (w.w / 2 - 0.4), w.h * 0.7, -0.2), 0.12, 0.12));
    }
    // a wobbly parapet: three tilted blocks, so the skyline is not flat
    for (let i = 0; i < 3; i++) {
      add(
        mats.cartoonPanel,
        box(1.7, 0.9 + i * 0.35, 0.5, -w.w / 2 + 1.1 + i * (w.w / 3), w.h + 0.6 + (0.9 + i * 0.35) / 2 + i * 0.1, 0, 0, 0, (i - 1) * 0.08),
      );
    }

    // the name, in paint on black, over the middle of the board
    add(mats.signCool, box(w.w * 0.8, 1.9, 0.14, 0, w.h * 0.62, 0.24));
    // neon rim: a tube along the top and down each side
    add(mats.uvPink, box(w.w + 0.55, 0.1, 0.08, 0, w.h + 0.36, 0.22));
    for (const sd of [-1, 1]) {
      add(mats.uvCyan, box(0.1, w.h + 0.2, 0.08, sd * (w.w / 2 + 0.35), (w.h + 0.2) / 2, 0.22));
    }
    // two bulbs on the frame, and a small door painted on at the foot
    for (const sd of [-1, 1]) {
      const bulb = new THREE.SphereGeometry(0.14, 8, 6);
      bulb.translate(sd * (w.w / 2 + 0.2), w.h + 0.5, 0.3);
      add(mats.uvLamp, bulb);
    }
    add(mats.uvDark, box(1.3, 2.2, 0.05, w.w * 0.22, 1.1, 0.17));
    add(mats.uvLime, box(1.5, 0.12, 0.05, w.w * 0.22, 2.28, 0.18));

    // tyres holding the feet down
    for (const sd of [-1, 1]) {
      const t = new THREE.TorusGeometry(0.5, 0.18, 6, 12);
      t.rotateX(Math.PI / 2);
      t.translate(sd * (w.w / 2 - 0.6), 0.22, 0.4);
      add(mats.tire, t);
    }
  }

  /* ------------------------------------------------------ the checkerboard */

  {
    const p = COOL.plaza;
    // the checker repeats every 4 m, so the squares stay square on a big patch
    const tiled = mats.checker.clone();
    tiled.map = mats.checker.map.clone();
    tiled.map.wrapS = tiled.map.wrapT = THREE.RepeatWrapping;
    tiled.map.repeat.set(p.w / 4, p.d / 4);
    tiled.map.needsUpdate = true;
    const floor = new THREE.PlaneGeometry(p.w, p.d);
    floor.rotateX(-Math.PI / 2);
    floor.translate(p.x, 0.05, p.z);
    put(tiled, floor);
    // a neon border round the patch, in the flat ink
    const rim = (len, x, z, rot) => {
      put(mats.uvCyan, box(len, 0.12, 0.16, x, 0.1, z, rot));
    };
    rim(p.w + 0.4, p.x, p.z - p.d / 2, 0);
    rim(p.w + 0.4, p.x, p.z + p.d / 2, 0);
    rim(p.d + 0.4, p.x - p.w / 2, p.z, Math.PI / 2);
    rim(p.d + 0.4, p.x + p.w / 2, p.z, Math.PI / 2);
  }

  /* --------------------------------------------------- the doodle cards */

  const faces = [mats.doodle, mats.doodleB, mats.doodleC];
  COOL.doodles.forEach((d, i) => {
    const m = new THREE.Matrix4().makeRotationY(d.yaw).setPosition(d.x, 0, d.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const bw = 2.6;
    const bh = 3.3;
    // the faces stand over head height, clear of the boards and booths about
    // them, so the way in from the walkway reads one doodle at a time
    const cy = 4.1;
    const postH = cy - bh / 2 + 0.9;
    // the card, tipped a little, with a heavy painted frame and a neon rim
    add(faces[i % faces.length], box(bw, bh, 0.12, 0, cy, 0, 0, 0, 0.05));
    add(mats.cartoonPanel, box(bw + 0.24, 0.18, 0.2, 0, cy + bh / 2 + 0.06, 0));
    add(mats.cartoonPanel, box(bw + 0.24, 0.18, 0.2, 0, cy - bh / 2 - 0.06, 0));
    for (const sd of [-1, 1]) {
      const px = sd * (bw / 2 - 0.35);
      add(mats.cartoonPanel, box(0.18, bh + 0.3, 0.2, sd * (bw / 2 + 0.06), cy, 0));
      add(mats.steel, box(0.16, postH, 0.16, px, postH / 2, -0.3));
      // a back stay, so the tall post reads as standing
      add(mats.steel, strut(new THREE.Vector3(px, cy + 0.4, -0.3), new THREE.Vector3(px, 0.2, -1.5), 0.1, 0.1));
    }
    add(mats.uvPink, box(bw + 0.3, 0.1, 0.08, 0, cy + bh / 2 + 0.16, 0.12));
    // a little sign over the card, and tyres at the feet
    if (i === 0) add(mats.signCool, box(bw, 0.8, 0.1, 0, cy + bh / 2 + 0.7, 0.1));
    for (const sd of [-1, 1]) {
      const t = new THREE.TorusGeometry(0.42, 0.15, 6, 12);
      t.rotateX(Math.PI / 2);
      t.translate(sd * (bw / 2 - 0.3), 0.2, 0.2);
      add(mats.tire, t);
    }
  });

  flush("cool");

  return { wall: true, doodles: COOL.doodles.length };
}
