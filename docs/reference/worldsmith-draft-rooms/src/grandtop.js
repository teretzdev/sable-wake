import * as THREE from "three";
import { box, strut, addMerged } from "./parts.js";
import { GRAND_TOP, RING, AVENUE } from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The Grand Top: the one tent over the fighting bowl.
 *
 * A single great cone of vortex cloth, wider and higher than every other tent
 * in the yard, stood on eight masts on the fence round the tiers so it roofs the
 * bowl and the ring walkway. Under it a blacklit lining glows with spirals and
 * a ringed eye at the peak, so from the bowl the ceiling is a vortex. Rings of
 * neon, ribbons of rag and a mirrored orb hung on a cable fill the air under it.
 *
 * Only the masts and ribs take the sun and cast shadow. The cloth does not cast
 * shadow, so the bowl, the tiers and the walkway keep their light under the roof.
 *
 * The roof turns slowly about its mast ring. The ribbon rings under it turn as
 * two slow carousels, the little ring carries a string of bulbs, and the tilted
 * hoops round the orb turn like a gyroscope.
 */
export function buildGrandTop(root, mats, { baseY = 0, motion, x = null, z = null, scale = 1 } = {}) {
  const G = GRAND_TOP;
  const grp = new THREE.Group();
  grp.position.set(x ?? G.x, baseY, z ?? G.z);
  if (scale !== 1) grp.scale.setScalar(scale);
  grp.name = "the grand top";
  root.add(grp);

  /** A bag of parts that merges into one mesh per material on flush. */
  const bin = (parent, { cast = false } = {}) => {
    const store = new Map();
    return {
      put(mat, geo) {
        if (!store.has(mat)) store.set(mat, []);
        store.get(mat).push(geo);
      },
      flush(label) {
        for (const [mat, geoms] of store) {
          const mesh = addMerged(parent, geoms, mat, `${label} ${mat.name || "part"}`);
          if (mesh) {
            mesh.castShadow = cast;
            mesh.receiveShadow = cast;
          }
        }
      },
    };
  };

  const roofH = G.peak - G.eave;
  /** Height of the roof cloth at a horizontal radius from the middle. */
  const roofY = (rho) => G.eave + (1 - rho / G.r) * roofH;

  /* ------------------------------------------------------------------ roof */

  // the roof turns slowly on the masts: the vortex cloth, the blacklit lining,
  // the fringe, its two neon rims and a string of bulbs at the eave. All of it
  // is built round the vertical axis, so a turn about y spins the lot in place.
  const roof = new THREE.Group();
  roof.name = "grand-top-roof";
  grp.add(roof);
  const roofBin = bin(roof);
  {
    const cloth = new THREE.ConeGeometry(G.r, roofH, 64, 1, true);
    cloth.translate(0, G.eave + roofH / 2, 0);
    roofBin.put(mats.grandRoof, cloth);
    const lining = new THREE.ConeGeometry(G.r - 0.5, roofH - 0.3, 64, 1, true);
    lining.translate(0, G.eave - 0.25 + (roofH - 0.3) / 2, 0);
    roofBin.put(mats.psyche, lining);
  }
  {
    const fringe = new THREE.CylinderGeometry(G.r, G.r + 0.3, 2.8, 64, 1, true);
    fringe.translate(0, G.eave - 1.4, 0);
    roofBin.put(mats.grandRoof, fringe);
    for (const [rho, y, mat, tube] of [
      [G.r + 0.04, G.eave, mats.uvCyan, 0.18],
      [G.r + 0.32, G.eave - 2.8, mats.uvPink, 0.15],
    ]) {
      const ring = new THREE.TorusGeometry(rho, tube, 5, 72);
      ring.rotateX(Math.PI / 2);
      ring.translate(0, y, 0);
      roofBin.put(mat, ring);
    }
    // a bulb every few metres round the fringe, so the turn shows from below
    for (let i = 0; i < 28; i++) {
      const a = (i / 28) * TAU;
      const bulb = new THREE.SphereGeometry(0.17, 7, 5);
      bulb.translate(Math.cos(a) * (G.r + 0.44), G.eave - 1.4, Math.sin(a) * (G.r + 0.44));
      roofBin.put(mats.lamp, bulb);
    }
  }
  roofBin.flush("grand top roof cloth");
  const roofTurn = motion?.addSpin(roof, { turns: 1 });

  // the name, over the north gate side of the rim, fixed to the masts
  const signBin = bin(grp);
  {
    const nd = Math.atan2(AVENUE.from.z - RING.z, AVENUE.from.x - RING.x);
    signBin.put(mats.signGrand, box(9.4, 3.0, 0.2, Math.cos(nd) * (G.r + 0.35), G.eave - 1.35, Math.sin(nd) * (G.r + 0.35), Math.PI / 2 - nd));
    signBin.put(mats.uvLamp, box(9.0, 0.1, 0.08, Math.cos(nd) * (G.r + 0.5), G.eave - 2.95, Math.sin(nd) * (G.r + 0.5), Math.PI / 2 - nd));
  }
  signBin.flush("grand top cloth");

  /* ------------------------------------------------------- masts and ribs */

  const frameBin = bin(grp, { cast: true });
  const topY = roofY(G.mastR) + 0.2;
  for (let i = 0; i < G.masts; i++) {
    const a = (i / G.masts) * TAU + 0.4;
    const mx = Math.cos(a) * G.mastR;
    const mz = Math.sin(a) * G.mastR;
    // a stepped mast: a heavy foot, a slimmer shaft and a striped sleeve up top
    frameBin.put(mats.steel, box(0.62, 3.2, 0.62, mx, 1.6, mz, -a));
    frameBin.put(mats.steel, box(0.4, topY - 3.0, 0.4, mx, 3.0 + (topY - 3.0) / 2, mz, -a));
    const sleeve = new THREE.CylinderGeometry(0.32, 0.32, 3.4, 10);
    sleeve.translate(mx, topY - 2.2, mz);
    frameBin.put(mats.candy, sleeve);
    // four braces off the foot, and a collar where the roof meets the mast
    for (let k = 0; k < 4; k++) {
      const b = a + Math.PI / 4 + (k / 4) * TAU;
      frameBin.put(mats.steel, strut(V(mx + Math.cos(b) * 0.9, 0.15, mz + Math.sin(b) * 0.9), V(mx, 3.0, mz), 0.14, 0.14));
    }
    frameBin.put(mats.steel, box(0.8, 0.3, 0.8, mx, topY - 0.2, mz, -a));
  }
  // sixteen ribs down the cloth from the peak to the eave
  for (let i = 0; i < 16; i++) {
    const a = (i / 16) * TAU + 0.14;
    const p0 = V(Math.cos(a) * (G.r - 0.15), roofY(G.r - 0.15) + 0.16, Math.sin(a) * (G.r - 0.15));
    const p1 = V(Math.cos(a) * 0.7, roofY(0.7) + 0.16, Math.sin(a) * 0.7);
    frameBin.put(mats.steel, strut(p0, p1, 0.16, 0.12));
  }
  // the king pole over the peak, with a bone finial and two halos
  {
    frameBin.put(mats.steel, strut(V(0, G.peak - 0.6, 0), V(0, G.peak + 5.2, 0), 0.36, 0.36));
    const finial = new THREE.SphereGeometry(1.1, 18, 12);
    finial.translate(0, G.peak + 5.4, 0);
    frameBin.put(mats.uvBone, finial);
    for (const [rad, y, mat, tube] of [
      [2.0, G.peak + 5.4, mats.uvPink, 0.17],
      [3.0, G.peak + 6.0, mats.uvCyan, 0.12],
    ]) {
      const halo = new THREE.TorusGeometry(rad, tube, 6, 36);
      halo.rotateX(Math.PI / 2);
      halo.translate(0, y, 0);
      frameBin.put(mat, halo);
    }
    // a spray of rays off the finial, so the peak reads as a burning star
    for (let k = 0; k < 10; k++) {
      const a = (k / 10) * TAU;
      frameBin.put(k % 2 ? mats.uvCyan : mats.uvPink, box(2.6, 0.26, 0.06, Math.cos(a) * 2.8, G.peak + 4.5, Math.sin(a) * 2.8, -a));
    }
  }
  frameBin.flush("grand top frame");

  /* ---------------------------------------------------- all under the roof */

  // The rings hung inside the cone, each on its own slow axle: the outer ring
  // with its falling ribbons, the inner ring the other way, and the small ring
  // with a string of bulbs. A bare hoop turning would not show, so each ring
  // carries ribbons or lamps that ride round with it.
  const outerRing = new THREE.Group();
  outerRing.name = "grand-top-ring-outer";
  grp.add(outerRing);
  const outerBin = bin(outerRing);
  const innerRing = new THREE.Group();
  innerRing.name = "grand-top-ring-inner";
  grp.add(innerRing);
  const innerBin = bin(innerRing);
  const smallRing = new THREE.Group();
  smallRing.name = "grand-top-ring-small";
  grp.add(smallRing);
  const smallBin = bin(smallRing);

  for (const [rho, drop, mat, tube, target] of [
    [13.0, 1.8, mats.uvPink, 0.18, outerBin],
    [9.0, 1.5, mats.uvCyan, 0.15, innerBin],
    [5.0, 1.2, mats.uvLime, 0.13, smallBin],
  ]) {
    const ring = new THREE.TorusGeometry(rho, tube, 6, 64);
    ring.rotateX(Math.PI / 2);
    ring.translate(0, roofY(rho) - drop, 0);
    target.put(mat, ring);
  }
  {
    const y = roofY(5.0) - 1.2;
    for (let i = 0; i < 16; i++) {
      const a = (i / 16) * TAU;
      const bulb = new THREE.SphereGeometry(0.2, 7, 5);
      bulb.translate(Math.cos(a) * 5.0, y, Math.sin(a) * 5.0);
      smallBin.put(mats.uvLamp, bulb);
    }
  }

  // spiralling ribbons hung off the two big rings, so the air is full of
  // colour and the rings carry it round
  for (let k = 0; k < 18; k++) {
    const a = (k / 18) * TAU + 0.2;
    const low = k % 2 === 0;
    const rho = low ? 13.0 : 9.0;
    const yTop = roofY(rho) - (low ? 1.8 : 1.5) - 0.15;
    const drop = 5.4 + (k % 3) * 1.3;
    const segs = 12;
    const target = low ? outerBin : innerBin;
    for (let s = 0; s < segs; s++) {
      const t0 = s / segs;
      const t1 = (s + 1) / segs;
      const a0 = a + t0 * 0.85;
      const a1 = a + t1 * 0.85;
      const p0 = V(Math.cos(a0) * rho, yTop - t0 * drop, Math.sin(a0) * rho);
      const p1 = V(Math.cos(a1) * rho, yTop - t1 * drop, Math.sin(a1) * rho);
      target.put((s + k) % 2 ? mats.uvPink : mats.uvCyan, strut(p0, p1, 0.46, 0.05));
    }
  }
  outerBin.flush("grand top outer ring");
  innerBin.flush("grand top inner ring");
  smallBin.flush("grand top small ring");
  const outerTurn = motion?.addSpin(outerRing, { turns: 1 });
  const innerTurn = motion?.addSpin(innerRing, { turns: -1 });
  const smallTurn = motion?.addSpin(smallRing, { turns: 1, phase: 1.2 });

  // the mirrored orb on its cable in the middle of the bowl, with three tilted
  // neon hoops on their own axles, turning slowly round it like a gyroscope
  const hangBin = bin(grp);
  {
    hangBin.put(mats.steel, strut(V(0, G.peak - 1.4, 0), V(0, G.orbY + 2.3, 0), 0.14, 0.14));
    const orb = new THREE.SphereGeometry(2.4, 26, 18);
    orb.translate(0, G.orbY, 0);
    hangBin.put(mats.mirror, orb);
    hangBin.put(mats.steel, box(0.5, 0.5, 0.5, 0, G.orbY + 2.5, 0));
  }
  hangBin.flush("grand top hangings");
  const hoopTurns = [];
  for (const [i, [rad, tilt, mat, tube, turns, phase]] of [
    [3.2, 0.4, mats.uvPink, 0.15, 1, 0],
    [3.7, -0.7, mats.uvCyan, 0.13, -1, 2.1],
    [4.3, 1.0, mats.uvLime, 0.11, 1, 4.2],
  ].entries()) {
    const hoopGrp = new THREE.Group();
    hoopGrp.name = `grand-top-hoop-${i}`;
    hoopGrp.position.set(0, G.orbY, 0);
    grp.add(hoopGrp);
    const hoopBin = bin(hoopGrp);
    const hoop = new THREE.TorusGeometry(rad, tube, 6, 48);
    hoop.rotateX(Math.PI / 2 + tilt);
    hoop.rotateY(tilt * 1.6);
    hoopBin.put(mat, hoop);
    hoopBin.flush(`grand top hoop ${i}`);
    const hoopTurn = motion?.addSpin(hoopGrp, { turns, phase });
    if (hoopTurn) hoopTurns.push(hoopTurn);
  }

  // a click on the big top sets the roof, rings and hoops turning fast
  grp.userData.click = "grandtop";
  grp.userData.kicks = [roofTurn, outerTurn, innerTurn, smallTurn, ...hoopTurns].filter(Boolean);

  return { group: grp, r: G.r, peak: G.peak };
}
