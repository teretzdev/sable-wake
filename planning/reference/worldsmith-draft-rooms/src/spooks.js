import * as THREE from "three";
import { seeded } from "./textures.js";
import { box, strut, addMerged } from "./parts.js";
import { RING, section, sectionPoint, ringPoint, portalOf, SUMP_ALLEY } from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The blacklight end of the settlement: spooky clowns and UV paint.
 *
 * A crew of standing clowns in bright UV paint stands round the bowl, in front
 * of the Crooked House and along the alley. Above the midway hang boards with a
 * blacklit clown face on them, and scrap hoods hold violet tubes that light the
 * walkway. Splashes of UV paint lie on the boards under each one, so the whole
 * funhouse territory reads as a dark fairground lit by blacklight.
 *
 * Everything unlit is UV paint: it keeps its colour in shade and at distance,
 * and it costs no shadow pass. Positions are metres on the pad; the group sits
 * at `baseY`, so local heights start at zero.
 */
export function buildSpooks(root, mats, { baseY = 0 } = {}) {
  const rnd = seeded(3371);
  const grp = new THREE.Group();
  grp.position.y = baseY;
  grp.name = "blacklight spooks";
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

  /** A placement: yaw, then scale, then a move to (px, pz). */
  const place = (px, pz, yaw, scale = 1, lift = 0) => {
    const m = new THREE.Matrix4().makeRotationY(yaw);
    if (scale !== 1) m.multiply(new THREE.Matrix4().makeScale(scale, scale, scale));
    m.setPosition(px, lift, pz);
    return m;
  };

  /** The yaw that turns a part built facing +x towards a point. */
  const faceTo = (px, pz, tx, tz) => -Math.atan2(tz - pz, tx - px);

  // one tin of UV paint per clown, for the hat, the brows and the mouth
  const PAINT = [mats.uvPink, mats.uvCyan, mats.uvOrange, mats.uvViolet, mats.uvLime];

  /* -------------------------------------------------------- the clown head */

  // Built in a frame that faces +x, at a head height of about 2.5 m, so the
  // same head serves a standing clown and a mask hung off a beam.
  function head(add, pal) {
    const skull = new THREE.SphereGeometry(0.44, 8, 6);
    skull.scale(0.98, 1.06, 0.94);
    skull.translate(0, 2.48, 0);
    add(mats.uvBone, skull);

    for (const sd of [-1, 1]) {
      // a hollow socket, and one pin of cyan light deep inside it
      add(mats.trim, box(0.12, 0.24, 0.24, 0.36, 2.56, sd * 0.19));
      add(mats.uvCyan, box(0.07, 0.1, 0.1, 0.4, 2.55, sd * 0.19));
      // the brow dragged down towards the nose
      add(pal, box(0.07, 0.09, 0.3, 0.38, 2.72, sd * 0.19, 0, sd * 0.4, 0));
      // paint running out of the socket
      add(pal, box(0.05, 0.32, 0.05, 0.4, 2.34, sd * 0.21));
    }

    const nose = new THREE.SphereGeometry(0.13, 6, 5);
    nose.translate(0.42, 2.4, 0);
    add(mats.uvOrange, nose);

    // the grin: blocks that curve up at the corners, with two fangs
    for (let i = 0; i <= 6; i++) {
      const t = -0.85 + (i / 6) * 1.7;
      const z = Math.sin(t) * 0.29;
      const y = 2.3 + (1 - Math.cos(t)) * 0.26;
      add(pal, box(0.08, 0.12, 0.14, 0.39, y, z));
      if (i === 1 || i === 5) {
        const fang = new THREE.ConeGeometry(0.05, 0.16, 4);
        fang.rotateX(Math.PI);
        fang.translate(0.41, y - 0.12, z);
        add(mats.uvBone, fang);
      }
    }

    // a pointed hat with a brim and a pompom
    const brim = new THREE.CylinderGeometry(0.34, 0.34, 0.05, 10);
    brim.translate(0, 2.88, 0);
    add(pal, brim);
    const hat = new THREE.ConeGeometry(0.3, 0.82, 8);
    hat.rotateZ(0.16);
    hat.translate(-0.06, 3.28, 0);
    add(pal, hat);
    const pom = new THREE.SphereGeometry(0.1, 6, 5);
    pom.translate(-0.2, 3.74, 0);
    add(mats.uvPink, pom);

    // tufts of hair out of the sides
    for (const sd of [-1, 1]) {
      const tuft = new THREE.ConeGeometry(0.09, 0.3, 5);
      tuft.rotateZ(sd * 1.15);
      tuft.translate(-0.06, 2.6, sd * 0.42);
      add(pal, tuft);
    }
  }

  /* ------------------------------------------------------ a standing clown */

  function clown(px, pz, yaw, suitMat, scale = 1) {
    const m = place(px, pz, yaw, scale);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));

    for (const sd of [-1, 1]) {
      // striped klown hose with a band of paint at the ankle, then a boot
      add(mats.klownSuit, box(0.3, 0.7, 0.3, 0, 0.36, sd * 0.24));
      add(suitMat, box(0.32, 0.1, 0.32, 0, 0.5, sd * 0.24));
      add(mats.uvBone, box(0.46, 0.14, 0.34, 0.08, 0.07, sd * 0.24));
    }

    // baggy striped trousers and a fat belly, dark under the UV
    add(mats.klownSuit, box(0.66, 0.5, 0.9, 0, 0.88, 0));
    const belly = new THREE.SphereGeometry(0.5, 8, 6);
    belly.scale(0.92, 1.06, 1);
    belly.translate(0, 1.5, 0);
    add(mats.klownSuit, belly);
    // a slash of paint across the chest
    add(suitMat, box(0.1, 0.16, 0.7, 0.46, 1.42, 0, 0, 0, 0.3));

    // the ruff, and two long arms hanging out to the sides
    const ruff = new THREE.TorusGeometry(0.46, 0.15, 5, 12);
    ruff.rotateX(-Math.PI / 2);
    ruff.translate(0, 1.98, 0);
    add(mats.uvBone, ruff);
    for (const sd of [-1, 1]) {
      add(mats.klownSuit, strut(V(0, 1.78, sd * 0.38), V(0.16, 1.22, sd * 0.8), 0.15, 0.15));
      const hand = new THREE.SphereGeometry(0.13, 6, 5);
      hand.translate(0.18, 1.18, sd * 0.82);
      add(mats.uvBone, hand);
    }

    head(add, suitMat);
  }

  /* ------------------------------------------------- a mask hung off a beam */

  function mask(px, pz, yaw, pal, hangAt) {
    const scale = 0.9;
    const m = place(px, pz, yaw, scale, hangAt - 2.5 * scale);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    head(add, pal);
    // a wire and a hook, so the mask hangs and is not floating
    put(mats.steel, box(0.04, 1.1, 0.04, px, hangAt + 1.35, pz));
    put(mats.uvLamp, box(0.16, 0.16, 0.16, px, hangAt + 0.9, pz));
  }

  /* ------------------------------------------------------- UV face boards */

  function faceBoard(px, pz, yaw, w = 2.4, h = 2.0, y = 3.0) {
    const m = new THREE.Matrix4().makeRotationY(yaw).setPosition(px, 0, pz);
    put(mats.uvFace, box(w, h, 0.1, 0, y, 0).applyMatrix4(m));
    // a dark timber frame, and a violet tube along the top edge
    put(mats.steel, box(w + 0.18, 0.1, 0.18, 0, y + h / 2, 0).applyMatrix4(m));
    put(mats.steel, box(w + 0.18, 0.1, 0.18, 0, y - h / 2, 0).applyMatrix4(m));
    put(mats.uvLamp, box(w * 0.86, 0.1, 0.07, 0, y + h / 2 + 0.12, 0.1).applyMatrix4(m));
  }

  /* --------------------------------------------------- a blacklight hood */

  function blacklight(px, pz, yaw, y = 2.55, r = 1.6) {
    const m = new THREE.Matrix4().makeRotationY(yaw).setPosition(px, 0, pz);
    put(mats.steel, box(0.9, 0.22, 0.36, 0, y + 0.12, 0).applyMatrix4(m));
    put(mats.uvLamp, box(0.74, 0.08, 0.08, 0, y - 0.02, 0).applyMatrix4(m));
    // the haze under the hood: a cone that adds light and writes no depth
    const h = Math.max(y - 0.12, 0.2);
    const cone = new THREE.ConeGeometry(r, h, 14, 1, true);
    cone.translate(0, h / 2, 0);
    put(mats.uvGlow, cone.applyMatrix4(m));
  }

  /* ------------------------------------------------------- UV paint splashes */

  function splash(px, pz, r = 1.1, spin = 0) {
    const pool = new THREE.CircleGeometry(r, 14);
    pool.rotateX(-Math.PI / 2);
    pool.scale(1, 1, 0.62 + rnd() * 0.5);
    pool.rotateY(spin);
    pool.translate(px, 0.05, pz);
    put(mats.uvGlow, pool);
  }

  /* ------------------------------------------- clowns round the bowl and yard */

  // three clowns at the mouth of the Crooked House, facing the walkway
  const fh = section("funhouse");
  for (const [u, v, scale, suit] of [
    [-3.4, 5.6, 1.12, 0],
    [-0.6, 6.1, 1.25, 1],
    [2.6, 5.7, 1.08, 2],
    [4.6, 4.2, 1.0, 3],
  ]) {
    const p = sectionPoint(fh, u, v);
    clown(p.x, p.z, faceTo(p.x, p.z, RING.x, RING.z), PAINT[suit], scale);
    splash(p.x, p.z, 1.15, rnd() * Math.PI);
    blacklight(p.x, p.z + 0.5, rnd() * TAU, 2.5, 1.3);
  }

  // four more on the midway, stood in the aisle between the portals
  for (const [a, scale, suit] of [
    [1.0, 0.84, 1],
    [3.5, 0.88, 4],
    [5.9, 0.82, 2],
    [6.5, 0.86, 3],
  ]) {
    const p = ringPoint(a, RING.rMid - 0.1);
    clown(p.x, p.z, Math.PI - a, PAINT[suit], scale);
    splash(p.x, p.z, 0.9, a);
  }

  // one at the gate arch, on the way in
  clown(13.4, -45.5, faceTo(13.4, -45.5, 10, -56), PAINT[0], 1.05);

  /* ------------------------------------------------- face boards overhead */

  // the big blacklit faces hang over the midway, turned in to the bowl
  for (const [a, w, h, y] of [
    [1.0, 2.6, 2.2, 3.05],
    [3.5, 2.4, 2.0, 2.95],
    [5.9, 2.7, 2.3, 3.1],
    [6.5, 2.2, 1.9, 2.9],
  ]) {
    const p = ringPoint(a, RING.rMid - 1.05);
    faceBoard(p.x, p.z, -(a + Math.PI / 2), w, h, y);
    blacklight(p.x, p.z, -(a + Math.PI / 2), 2.4, 1.4);
  }

  // one face on the gate arch, facing the road in from the north gate
  faceBoard(11.2, -45.2, Math.PI, 3.0, 2.4, 3.4);

  // and one on the showground porch, where the big top meets the yard
  {
    const bx = 32;
    const bz = 25;
    const face = Math.atan2(RING.z - bz, RING.x - bx);
    const px = bx + Math.cos(face) * 9.4;
    const pz = bz + Math.sin(face) * 9.4;
    clown(px, pz, -face, PAINT[1], 1.15);
    faceBoard(px + Math.cos(face) * 1.2, pz + Math.sin(face) * 1.2, -face, 2.8, 2.2, 3.2);
    blacklight(px, pz, -face, 2.5, 1.5);
  }

  /* ------------------------------------------- masks hung along the alley */

  for (const [i, at] of SUMP_ALLEY.entries()) {
    if (i === 0 || i === SUMP_ALLEY.length - 1) continue;
    const next = SUMP_ALLEY[Math.min(i + 1, SUMP_ALLEY.length - 1)];
    const prev = SUMP_ALLEY[i - 1];
    const dx = next.x - prev.x;
    const dz = next.z - prev.z;
    const len = Math.hypot(dx, dz);
    const px = at.x + (-dz / len) * 1.2;
    const pz = at.z + (dx / len) * 1.2;
    if (i % 2 === 0) {
      mask(px, pz, Math.atan2(dx, dz), PAINT[i % PAINT.length], 3.1);
    } else {
      clown(px, pz, -Math.atan2(dz, dx), PAINT[i % PAINT.length], 0.72);
      splash(px, pz, 0.85, i);
    }
    blacklight(px, pz, Math.atan2(dx, dz), 2.35, 1.2);
  }

  /* --------------------------------------- the blacklight canopy and floor */

  // A dark canopy over the funhouse stretch of the midway, with a near-black
  // floor under it. The sun is shut out and every board in the shade is dark,
  // so the UV paint is the only bright thing there: the clowns and the faces
  // read as blacklight, not as paint in daylight.
  {
    const a = portalOf(section("funhouse")).angle;
    const arc = 0.44;
    const rIn = RING.rFence + 0.3;
    const rOut = RING.rOuter + 1.8;
    const bays = 7;

    for (let i = 0; i < bays; i++) {
      const t0 = a - arc + (i / bays) * arc * 2;
      const t1 = a - arc + ((i + 1) / bays) * arc * 2;
      const mid = (t0 + t1) / 2;
      const p0 = ringPoint(t0, (rIn + rOut) / 2);
      const p1 = ringPoint(t1, (rIn + rOut) / 2);
      const len = Math.hypot(p1.x - p0.x, p1.z - p0.z) * 1.08;
      const yaw = Math.atan2(-(p1.z - p0.z), p1.x - p0.x);
      const y = 4.05 + (i % 2 ? 0.16 : -0.08);

      // the roof sheet, and a dark fascia hanging off its outer edge
      put(mats.nightCanvas, box(len, 0.12, rOut - rIn, (p0.x + p1.x) / 2, y, (p0.z + p1.z) / 2, yaw, 0, (i % 2 ? 1 : -1) * 0.02));
      const outer = ringPoint(mid, rOut);
      put(mats.nightCanvas, box(len, 0.8, 0.1, outer.x, y - 0.46, outer.z, yaw));

      // the floor: dark board over the packed walkway
      put(mats.nightFloor, box(len, 0.06, rOut - rIn, (p0.x + p1.x) / 2, 0.07, (p0.z + p1.z) / 2, yaw));

      // a post at the outer edge of every other bay
      if (i % 2 === 0) {
        const foot = ringPoint(t0, rOut - 0.15);
        put(mats.steel, box(0.16, y, 0.16, foot.x, y / 2, foot.z));
      }
    }

    // a klown poster at each end of the run, facing along the walk
    for (const [t, flip] of [
      [a - arc + 0.03, 0],
      [a + arc - 0.03, Math.PI],
    ]) {
      const p = ringPoint(t, RING.rMid);
      const yaw = -t + flip;
      const m = new THREE.Matrix4().makeRotationY(yaw).setPosition(p.x, 0, p.z);
      put(mats.klownBoard, box(2.2, 2.7, 0.1, 0, 2.9, 0).applyMatrix4(m));
      put(mats.steel, box(2.4, 0.12, 0.16, 0, 4.3, 0).applyMatrix4(m));
      put(mats.steel, box(0.12, 1.3, 0.12, 0.9, 4.9, 0).applyMatrix4(m));
      put(mats.steel, box(0.12, 1.3, 0.12, -0.9, 4.9, 0).applyMatrix4(m));
      put(mats.uvLamp, box(1.9, 0.1, 0.07, 0, 4.32, 0.1).applyMatrix4(m));
    }

    // two big klown heads hung off the roof, and cocoons in the sugar
    for (const [t, r, scale] of [
      [a - 0.16, RING.rMid + 0.4, 1.6],
      [a + 0.19, RING.rMid - 0.6, 1.45],
    ]) {
      const p = ringPoint(t, r);
      const yaw = Math.PI - t;
      const m = place(p.x, p.z, yaw, scale, 3.5 - 2.48 * scale);
      head((mat, geo) => put(mat, geo.applyMatrix4(m)), PAINT[Math.round(r * 10) % PAINT.length]);
      put(mats.steel, box(0.05, 0.9, 0.05, p.x, 3.9, p.z));
    }

    for (let i = 0; i < 5; i++) {
      const t = a - arc + 0.1 + rnd() * (arc * 2 - 0.2);
      const r = RING.rMid - 1.0 + rnd() * 2.2;
      const p = ringPoint(t, r);
      const y = 3.35 + rnd() * 0.45;
      const blob = new THREE.SphereGeometry(0.3, 8, 6);
      blob.scale(1, 1.5 + rnd() * 0.4, 1);
      blob.translate(p.x, y, p.z);
      put(mats.cocoon, blob);
      // strands of sugar hanging off it
      for (let k = 0; k < 3; k++) {
        const wisp = new THREE.ConeGeometry(0.07, 0.4 + rnd() * 0.3, 5);
        wisp.rotateX(Math.PI);
        wisp.translate(p.x + (rnd() - 0.5) * 0.36, y - 0.5, p.z + (rnd() - 0.5) * 0.36);
        put(mats.cocoon, wisp);
      }
      put(mats.steel, box(0.04, 0.7, 0.04, p.x, y + 0.7, p.z));
    }
  }

  /* ------------------------------------------- skull boards at the far end */

  // two bone boards where the alley meets the sump, painted in UV white
  for (const [i, yaw] of [
    [2, 0.6],
    [4, 2.4],
  ]) {
    const at = SUMP_ALLEY[i];
    const m = new THREE.Matrix4().makeRotationY(yaw).setPosition(at.x, 0, at.z);
    put(mats.uvSpook, box(1.7, 2.2, 0.09, 0, 2.0, 0).applyMatrix4(m));
    put(mats.uvLamp, box(1.4, 0.09, 0.06, 0, 3.15, 0.08).applyMatrix4(m));
    put(mats.steel, box(0.09, 3.2, 0.09, at.x + 0.9, 1.6, at.z));
    put(mats.steel, box(0.09, 3.2, 0.09, at.x - 0.9, 1.6, at.z));
  }

  flush("spooks");

  return { clowns: 9, faces: 6, lamps: 12 };
}
