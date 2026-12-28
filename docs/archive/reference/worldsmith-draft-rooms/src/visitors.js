import * as THREE from "three";
import { box, addMerged } from "./parts.js";
import { RING, HELTER_ROUTE, ringPoint } from "./plan.js";

const TAU = Math.PI * 2;

/**
 * The visitors: a crowd of simple low-poly figures in dusty carnival cloth.
 *
 * Twelve walkers pace the open stretches of the ring walkway between the shuts,
 * three queues wait beside the four slide stops, and small groups stand on the
 * concourse watching the bowl. The walkers bob and turn round on the 24 s loop
 * as live motion, so the park is not empty; queues and groups are static merged
 * meshes so they cost almost nothing.
 */
export function buildVisitors(root, mats, { baseY = 0, motion } = {}) {
  const grp = new THREE.Group();
  grp.position.y = baseY;
  grp.name = "visitors";
  root.add(grp);

  // shared cloth and skin tones, so the crowd reads in faded carnival colour
  const clothColours = [0x7a3a4a, 0x3a5560, 0x6a5a34, 0x55376b, 0x8a4a2a, 0x3f5a45];
  const cloths = clothColours.map((hex, i) => {
    const m = mats.cloth.clone();
    m.color.setHex(hex);
    m.name = `cloth-${i}`;
    return m;
  });
  const skin = mats.cloth.clone();
  skin.color.setHex(0x9a6f52);
  skin.name = "skin";
  const accents = [mats.uvPink, mats.uvCyan, mats.uvLime, mats.uvOrange];

  /** One standing figure in a local frame that faces +x. */
  function person(put, look) {
    const cloth = cloths[look % cloths.length];
    const accent = accents[look % accents.length];
    for (const sd of [-1, 1]) {
      put(cloth, box(0.16, 0.72, 0.17, 0, 0.36, sd * 0.11));
      put(cloth, box(0.15, 0.5, 0.15, 0.02, 1.06, sd * 0.28));
    }
    put(accent, box(0.34, 0.09, 0.44, 0, 0.79, 0));
    put(cloth, box(0.26, 0.62, 0.42, 0, 1.07, 0));
    put(skin, box(0.23, 0.24, 0.23, 0.02, 1.5, 0));
    put(accent, box(0.32, 0.1, 0.34, 0, 1.65, 0));
    // a scarf or mask band across the face, picked out in UV paint
    put(accent, box(0.05, 0.08, 0.25, 0.14, 1.46, 0));
  }

  const makeBin = () => {
    let store = new Map();
    return {
      put(mat, geo) {
        if (!store.has(mat)) store.set(mat, []);
        store.get(mat).push(geo);
      },
      flush(label) {
        for (const [mat, geoms] of store) addMerged(grp, geoms, mat, `${label} ${mat.name || "part"}`);
        store = new Map();
      },
    };
  };

  /* ------------------------------------------------ queues at the slide stops */

  for (const [i, stop] of HELTER_ROUTE.stops.entries()) {
    const a = HELTER_ROUTE.from + stop.at * HELTER_ROUTE.laps * TAU;
    const bin = makeBin();
    for (let k = 0; k < 3; k++) {
      const p = ringPoint(a + 0.032 * (k - 1), RING.rMid + 1.35 + (k === 1 ? 0.4 : 0));
      const to = ringPoint(a, RING.rMid);
      const yaw = Math.atan2(-(to.z - p.z), to.x - p.x);
      const m = new THREE.Matrix4().makeRotationY(yaw).setPosition(p.x, 0, p.z);
      const add = (mat, geo) => bin.put(mat, geo.applyMatrix4(m));
      person(add, i * 3 + k);
    }
    bin.flush("queue");
  }

  /* ------------------------------------------------ groups watching the bowl */

  const bowlAngles = [0.65, 2.2, 3.65, 5.15];
  for (const [i, a] of bowlAngles.entries()) {
    const bin = makeBin();
    for (let k = 0; k < 4; k++) {
      const t = a + (k - 1.5) * 0.034;
      const p = ringPoint(t, RING.rConcourse - 0.55 + (k % 2) * 0.25);
      const yaw = Math.atan2(-(RING.z - p.z), RING.x - p.x);
      const m = new THREE.Matrix4().makeRotationY(yaw).setPosition(p.x, 0, p.z);
      const add = (mat, geo) => bin.put(mat, geo.applyMatrix4(m));
      person(add, i * 4 + k + 2);
    }
    bin.flush("bowl group");
  }

  /* ------------------------------------------------- walkers on the midway */

  const walkers = [];
  const barriers = HELTER_ROUTE.barriers;
  for (let s = 0; s < barriers.length; s++) {
    const b0 = barriers[s].at;
    const b1 = s === barriers.length - 1 ? 1 + barriers[0].at : barriers[s + 1].at;
    for (let k = 0; k < 3; k++) {
      const rel = [0.2, 0.7, 0.86][k];
      // stay clear of the slide stops, which sit near the middle of each stretch
      const ang = HELTER_ROUTE.from + (b0 + rel * (b1 - b0)) * HELTER_ROUTE.laps * TAU;
      const amp = 0.1 * (b1 - b0) * TAU;
      const radius = RING.rMid + (k === 0 ? 0.85 : k === 1 ? -0.35 : 0.35);
      const node = new THREE.Group();
      node.name = `visitor-${s}-${k}`;
      grp.add(node);
      const store = new Map();
      const put = (mat, geo) => {
        if (!store.has(mat)) store.set(mat, []);
        store.get(mat).push(geo);
      };
      person(put, s * 3 + k + 1);
      for (const [mat, geoms] of store) addMerged(node, geoms, mat, `visitor ${mat.name || "part"}`);
      walkers.push({ node, ang, amp, r: radius, phase: s * 1.3 + k * 2.1 });
    }
  }

  motion?.addLive((t, u) => {
    for (const w of walkers) {
      const wv = TAU * u + w.phase;
      const sway = Math.sin(wv);
      const a = w.ang + w.amp * sway;
      const p = ringPoint(a, w.r);
      const dir = Math.cos(wv) >= 0 ? 1 : -1;
      const tx = -Math.sin(a) * dir;
      const tz = Math.cos(a) * dir;
      w.node.position.set(p.x, 0.045 * Math.abs(Math.sin(TAU * 2 * u + w.phase * 1.7)), p.z);
      w.node.rotation.y = Math.atan2(-tz, tx);
      w.node.rotation.z = 0.04 * sway;
    }
  });

  // visitors are small and move (the walkers), so leave them out of the baked
  // shadow map
  grp.traverse((o) => {
    if (o.isMesh) o.castShadow = false;
  });

  return {
    walkers: walkers.length,
    queues: HELTER_ROUTE.stops.length * 3,
    groups: bowlAngles.length * 4,
  };
}
