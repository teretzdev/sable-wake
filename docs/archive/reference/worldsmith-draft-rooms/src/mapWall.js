import * as THREE from "three";
import { randomPaint, BALE_L, BALE_H } from "./carBale.js";
import { seeded } from "./textures.js";
import { box, addMerged } from "./parts.js";

// The wall circuit traced off the Riverwatch map. The footprint is long and
// lean the way the map draws it: a narrow prow at the north point, a river
// face that bulges and steps down the east side, a headland thrust out at the
// south-east, a thin tail running away south-west, and the shoulder above the
// West Gate where the west face pinches back in. Vertices are map pixels.
const S = 0.2; // metres per map pixel
const CX = 341;
const CY = 389;

const world = (x, y) => new THREE.Vector2((x - CX) * S, (y - CY) * S);

/** Height of the raised yard the whole stronghold stands on. */
export const WALL_BASE = 1.6;

const RAW = [
  // the prow: two long flanks converging on a narrow point at the top
  [356, 52], [388, 72],
  // the north gate sits in the tooth, then the wall runs out along the river
  [414, 80], [452, 94], [506, 118], [556, 146], [596, 184],
  // river face: a bulge, a stair, then the long reach down to the cape
  [604, 232], [586, 282], [564, 332], [578, 384], [558, 430],
  // the south-east cape, thrust east and cut back under itself
  [594, 470], [598, 516], [558, 556], [514, 582], [464, 604],
  // south wall past the Old Bridge and the South Gate
  [406, 620], [346, 636], [288, 650], [232, 664], [186, 690], [148, 726],
  // the thin south-west tail, then the long westward bulge of the lower town
  [112, 696], [88, 654], [78, 606], [84, 558],
  // the pinch: above the wide lower town the west face sweeps back east
  [112, 524], [168, 494], [222, 464], [244, 428], [232, 390], [202, 366],
  [176, 346],
  // the north-west flank climbing back to the prow
  [162, 322], [150, 284], [160, 246], [178, 214], [200, 186],
  [230, 158], [262, 130], [296, 104], [322, 82], [340, 66],
];

export const POLY = RAW.map(([x, y]) => world(x, y));

// Gates sit on the map's corners: the prow point, the two river bridges, the
// south gate and the west gate at the mouth of the pinch.
export const GATES = [
  { name: "North Gate", at: world(392, 74), radius: 3.6, main: true },
  { name: "Mid Bridge", at: world(578, 384), radius: 5.2 },
  { name: "The Old Bridge", at: world(406, 620), radius: 5.2 },
  { name: "South Gate", at: world(246, 661), radius: 4.8 },
  { name: "West Gate", at: world(244, 428), radius: 4.6 },
];

// Wall towers, including the fat round one on the south-east cape.
export const TOWERS = [
  { at: world(596, 184), radius: 3.2 },
  { at: world(564, 332), radius: 3.2 },
  { at: world(598, 516), radius: 3.6 },
  { at: world(558, 556), radius: 4.8 },
  { at: world(288, 650), radius: 3.2 },
  { at: world(148, 726), radius: 3.0 },
  { at: world(78, 606), radius: 3.2 },
  { at: world(202, 366), radius: 3.1 },
  { at: world(230, 158), radius: 3.0 },
];

export function perimeter(poly) {
  let total = 0;
  for (let i = 0; i < poly.length; i++) {
    total += poly[i].distanceTo(poly[(i + 1) % poly.length]);
  }
  return total;
}

/** Point and unit tangent at distance s around the circuit. */
export function pathAt(poly, s) {
  let acc = 0;
  for (let i = 0; i < poly.length; i++) {
    const a = poly[i];
    const b = poly[(i + 1) % poly.length];
    const len = a.distanceTo(b);
    if (s <= acc + len || i === poly.length - 1) {
      const t = Math.max(0, Math.min(1, (s - acc) / Math.max(len, 1e-6)));
      return { p: a.clone().lerp(b, t), dir: b.clone().sub(a).normalize() };
    }
    acc += len;
  }
  const a = poly[0];
  return { p: a.clone(), dir: new THREE.Vector2(0, 1) };
}

export function closestOnPath(poly, p) {
  let best = { point: poly[0], dir: new THREE.Vector2(1, 0), dist: Infinity };
  for (let i = 0; i < poly.length; i++) {
    const a = poly[i];
    const b = poly[(i + 1) % poly.length];
    const ab = b.clone().sub(a);
    const len2 = ab.lengthSq() || 1e-6;
    const t = Math.max(0, Math.min(1, p.clone().sub(a).dot(ab) / len2));
    const point = a.clone().addScaledVector(ab, t);
    const dist = point.distanceTo(p);
    if (dist < best.dist) best = { point, dir: ab.normalize(), dist };
  }
  return best;
}

export function insidePoly(p, poly) {
  let inside = false;
  for (let i = 0, j = poly.length - 1; i < poly.length; j = i++) {
    const a = poly[i];
    const b = poly[j];
    if (a.y > p.y !== b.y > p.y && p.x < ((b.x - a.x) * (p.y - a.y)) / (b.y - a.y) + a.x) {
      inside = !inside;
    }
  }
  return inside;
}

export function distToEdge(p, poly) {
  let best = Infinity;
  for (let i = 0; i < poly.length; i++) {
    const a = poly[i];
    const b = poly[(i + 1) % poly.length];
    const ab = b.clone().sub(a);
    const len2 = ab.lengthSq() || 1e-6;
    const t = Math.max(0, Math.min(1, p.clone().sub(a).dot(ab) / len2));
    best = Math.min(best, a.clone().addScaledVector(ab, t).distanceTo(p));
  }
  return best;
}

/** Outward normal of the wall at a point, from the walk direction alone. */
export function outwardNormal(p, dir) {
  return new THREE.Vector2(dir.y, -dir.x);
}

/**
 * Offset a closed polygon outward by d metres, mitring the corners. Used for
 * the moat and its banks.
 */
export function offsetPoly(poly, d) {
  const n = poly.length;
  const out = [];
  const edgeNormal = (a, b) => {
    const e = b.clone().sub(a).normalize();
    return new THREE.Vector2(e.y, -e.x);
  };
  for (let i = 0; i < n; i++) {
    const prev = poly[(i - 1 + n) % n];
    const cur = poly[i];
    const next = poly[(i + 1) % n];
    const n1 = edgeNormal(prev, cur);
    const n2 = edgeNormal(cur, next);
    const m = n1.clone().add(n2);
    if (m.lengthSq() < 1e-4) m.copy(n1);
    m.normalize();
    const cos = Math.max(0.4, m.dot(n1));
    out.push(new THREE.Vector2(cur.x + m.x * (d / cos), cur.y + m.y * (d / cos)));
  }
  return out;
}

/** Sections of differing height, so the rampart rises and falls along its run. */
function heightSections(total, seed = 23) {
  const rnd = seeded(seed);
  const steps = [];
  let s = 0;
  while (s < total) {
    const len = 9 + rnd() * 15;
    const tall = rnd() < 0.32;
    const courses = tall ? 7 + Math.floor(rnd() * 2) : 4 + Math.floor(rnd() * 2);
    steps.push({ from: s, to: Math.min(total, s + len), courses });
    s += len;
  }
  return steps;
}

/**
 * Lays the rampart out of baled cars, course by course, with the height
 * stepping between sections, buttress columns at every step, steel catwalks on
 * the high lengths, gaps at every gate and a scrap bastion at every tower.
 */
export function buildRampart(scene, field, poly, gates, towers, mats, { baseY = 0 } = {}) {
  const rnd = seeded(101);
  const total = perimeter(poly);
  const courseH = BALE_H * 0.94;
  const carL = BALE_L;
  const sections = heightSections(total);
  const maxCourses = 8;

  const coursesAt = (s) => {
    for (const st of sections) if (s >= st.from && s < st.to) return st.courses;
    return sections[sections.length - 1].courses;
  };

  for (let c = 0; c < maxCourses; c++) {
    const start = c % 2 ? carL * 0.5 : 0.02;
    for (let s = start; s < total - 0.4; s += carL + 0.08) {
      if (c >= coursesAt(s)) continue;
      const { p, dir } = pathAt(poly, s);
      if (gates.some((g) => p.distanceTo(g.at) < g.radius)) continue;
      if (towers.some((t) => p.distanceTo(t.at) < t.radius + 0.7)) continue;
      if (c === coursesAt(s) - 1 && rnd() < 0.07) continue; // ragged crest

      const n = outwardNormal(p, dir);
      // battered face: each course steps back a little from the one below
      const batter = c * 0.055;
      const off = (rnd() - 0.5) * 0.16;
      field.add({
        x: p.x + n.x * (off - batter),
        y: baseY + c * courseH + 0.02,
        z: p.y + n.y * (off - batter),
        yaw: Math.atan2(-dir.y, dir.x) + (rnd() - 0.5) * 0.09,
        lean: (rnd() - 0.5) * 0.04,
        roll: (rnd() - 0.5) * 0.07,
        scale: 0.95 + rnd() * 0.08,
        color: randomPaint(),
      });
      field.wallBales += 1;

      // occasional bale shoved out of the inner face into the yard
      if (rnd() < 0.035 && c > 0) {
        field.add({
          x: p.x - n.x * (1.2 + rnd() * 0.6),
          y: baseY + c * courseH - 0.1,
          z: p.y - n.y * (1.2 + rnd() * 0.6),
          yaw: Math.atan2(-dir.y, dir.x) + (rnd() - 0.5) * 0.6,
          lean: (rnd() - 0.5) * 0.2,
          roll: (rnd() - 0.5) * 0.2,
          scale: 0.92 + rnd() * 0.08,
          color: randomPaint(),
        });
      }
    }
  }

  // buttress columns where the rampart steps up or down
  for (let i = 1; i < sections.length; i++) {
    const step = sections[i];
    const { p, dir } = pathAt(poly, step.from);
    if (gates.some((g) => p.distanceTo(g.at) < g.radius + 2)) continue;
    if (towers.some((t) => p.distanceTo(t.at) < t.radius + 2)) continue;
    const high = Math.max(sections[i - 1].courses, step.courses);
    const yaw = Math.atan2(-dir.y, dir.x) + Math.PI / 2;
    for (let c = 0; c < high; c++) {
      for (const side of [-0.62, 0.62]) {
        const n = outwardNormal(p, dir);
        field.add({
          x: p.x + dir.x * side + n.x * 0.25,
          y: baseY + c * courseH + 0.02,
          z: p.y + dir.y * side + n.y * 0.25,
          yaw: yaw + (rnd() - 0.5) * 0.06,
          roll: (rnd() - 0.5) * 0.05,
          scale: 0.96 + rnd() * 0.06,
          color: randomPaint(),
        });
        field.wallBales += 1;
      }
    }
  }

  // spilled bales at the foot of the wall, on the pad side
  for (let i = 0; i < 30; i++) {
    const s = rnd() * total;
    const { p, dir } = pathAt(poly, s);
    if (gates.some((g) => p.distanceTo(g.at) < g.radius + 2)) continue;
    const n = outwardNormal(p, dir);
    field.add({
      x: p.x - n.x * (1.7 + rnd() * 2.2),
      y: baseY + 0.02,
      z: p.y - n.y * (1.7 + rnd() * 2.2),
      yaw: rnd() * Math.PI,
      roll: (rnd() - 0.5) * 0.16,
      scale: 0.93 + rnd() * 0.08,
      color: randomPaint(),
    });
  }

  // bastions: a dark scrap core wrapped in tangential rings of baled cars
  for (const t of towers) {
    const rings = t.radius > 4 ? 7 : 6;
    const coreH = rings * courseH;
    const core = new THREE.Mesh(
      new THREE.CylinderGeometry(t.radius * 0.6, t.radius * 0.72, coreH, 18),
      mats.scrap,
    );
    core.position.set(t.at.x, baseY + coreH / 2 - 0.1, t.at.y);
    core.castShadow = true;
    core.receiveShadow = true;
    scene.add(core);

    for (let c = 0; c < rings; c++) {
      const perRing = Math.max(6, Math.round((Math.PI * 2 * t.radius * 0.78) / (carL * 1.02)));
      for (let i = 0; i < perRing; i++) {
        const a = (i / perRing) * Math.PI * 2 + c * 0.42;
        const r = t.radius * 0.78;
        const tang = new THREE.Vector2(-Math.sin(a), Math.cos(a));
        field.add({
          x: t.at.x + Math.cos(a) * r,
          y: baseY + c * courseH + 0.02,
          z: t.at.y + Math.sin(a) * r,
          yaw: Math.atan2(-tang.y, tang.x) + (rnd() - 0.5) * 0.08,
          lean: (rnd() - 0.5) * 0.04,
          roll: (rnd() - 0.5) * 0.08,
          scale: 0.94 + rnd() * 0.06,
          color: randomPaint(),
        });
      }
    }
    // a couple of bales dropped on the crown
    for (let i = 0; i < 3; i++) {
      const a = rnd() * Math.PI * 2;
      field.add({
        x: t.at.x + Math.cos(a) * t.radius * 0.3,
        y: baseY + coreH + 0.02,
        z: t.at.y + Math.sin(a) * t.radius * 0.3,
        yaw: rnd() * Math.PI,
        roll: (rnd() - 0.5) * 0.12,
        scale: 0.93 + rnd() * 0.06,
        color: randomPaint(),
      });
    }
  }

  // floodlight masts standing on the crest of the high lengths
  const steel = [];
  for (let i = 0; i < 6; i++) {
    const s = (i / 6) * total + 5;
    const { p, dir } = pathAt(poly, s);
    const n = outwardNormal(p, dir);
    const y = baseY + coursesAt(s) * courseH;
    steel.push(box(0.16, 4.6, 0.16, p.x + n.x * 1.1, y + 2.3, p.y + n.y * 1.1));
    steel.push(box(0.7, 0.32, 0.5, p.x + n.x * 1.1, y + 4.5, p.y + n.y * 1.1, Math.atan2(-dir.y, dir.x)));
  }
  addMerged(scene, steel, mats.steel, "wall catwalks");

  // gate lintels: a steel beam across each opening, hung with chains
  const lintels = [];
  for (const g of gates) {
    const { dir } = closestOnPath(poly, g.at);
    const span = g.radius * 2 + 2.6;
    const yaw = Math.atan2(-dir.y, dir.x) + Math.PI / 2;
    lintels.push(box(0.5, 0.62, span, g.at.x, baseY + 4.5, g.at.y, yaw));
    for (const side of [-0.32, 0.32]) {
      lintels.push(
        box(0.12, 0.9, 0.12, g.at.x + dir.x * side * span, baseY + 3.9, g.at.y + dir.y * side * span),
      );
    }
  }
  addMerged(scene, lintels, mats.steel, "gate lintels");
}
