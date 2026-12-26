// Small three.js helpers shared by the repair bay: tuned materials, shared box and cylinder
// geometry, baked part meshes, a box helper and the two-bone IK solver.
// Adapted from mech-kit.html (the kit page) for this standalone project.

import * as THREE from 'three';
import { RoundedBoxGeometry } from 'three/addons/geometries/RoundedBoxGeometry.js';
import { MAT_COLORS, EMISSIVE_MATS, GLASS_MATS } from '../mech-kit/mech-components.mjs';

// ---- materials: one tuned finish per kit material ----
const MAT_FINISH = {
  mech_light: { roughness: 0.42, metalness: 0.32, envMapIntensity: 0.95 },
  mech_steel: { roughness: 0.36, metalness: 0.72, envMapIntensity: 1.05 },
  mech_frame: { roughness: 0.52, metalness: 0.6, envMapIntensity: 0.9 },
  mech_dark: { roughness: 0.6, metalness: 0.45, envMapIntensity: 0.85 },
  mech_hazard: { roughness: 0.46, metalness: 0.25, envMapIntensity: 0.9 },
  mech_red: { roughness: 0.44, metalness: 0.3, envMapIntensity: 0.9 },
  mech_blue: { roughness: 0.44, metalness: 0.3, envMapIntensity: 0.9 },
  metal: { roughness: 0.26, metalness: 0.92, envMapIntensity: 1.15 },
  metal_dark: { roughness: 0.4, metalness: 0.82, envMapIntensity: 1.0 },
};

const matCache = new Map();

export function matFor(key) {
  if (matCache.has(key)) return matCache.get(key);
  const color = MAT_COLORS[key] || '#888888';
  const finish = MAT_FINISH[key] || { roughness: 0.5, metalness: 0.45, envMapIntensity: 0.9 };
  let m;
  if (EMISSIVE_MATS[key]) {
    m = new THREE.MeshStandardMaterial({
      color, roughness: 0.25, metalness: 0.1, envMapIntensity: 0.6,
      emissive: new THREE.Color(EMISSIVE_MATS[key]), emissiveIntensity: key === 'spark' ? 2.2 : 1.7,
    });
  } else if (GLASS_MATS.has(key)) {
    m = new THREE.MeshPhysicalMaterial({
      color, roughness: 0.06, metalness: 0, transparent: true, opacity: 0.32, depthWrite: false,
      clearcoat: 1, clearcoatRoughness: 0.08, ior: 1.45, reflectivity: 0.6, envMapIntensity: 1.3,
    });
  } else {
    m = new THREE.MeshStandardMaterial({ color, ...finish });
  }
  matCache.set(key, m);
  return m;
}

// ---- shared bevelled geometry: every box keeps a small edge radius for highlights ----
const geoCache = new Map();

export function boxGeo(w, h, d) {
  const key = `b|${w.toFixed(3)}|${h.toFixed(3)}|${d.toFixed(3)}`;
  let g = geoCache.get(key);
  if (!g) {
    const r = Math.min(0.045, 0.2 * Math.min(w, h, d));
    g = r > 0.004 ? new RoundedBoxGeometry(w, h, d, 2, r) : new THREE.BoxGeometry(w, h, d);
    geoCache.set(key, g);
  }
  return g;
}

export function cylGeo(r, h, segs) {
  const key = `c|${r.toFixed(3)}|${h.toFixed(3)}|${segs}`;
  let g = geoCache.get(key);
  if (!g) {
    g = new THREE.CylinderGeometry(r, r, h, segs, 1);
    geoCache.set(key, g);
  }
  return g;
}

// box with (x, z) at its centre and y at its bottom
export function addBox(parent, mat, x, y, z, w, h, d) {
  const m = new THREE.Mesh(boxGeo(w, h, d), matFor(mat));
  m.position.set(x, y + h / 2, z);
  m.castShadow = true;
  m.receiveShadow = true;
  parent.add(m);
  return m;
}

// ---- baked part meshes: box and cylinder lists from the kit into three.js meshes ----
export const spinGroups = [];

export function addBaked(baked, ox, oy, oz, mount, skip = null) {
  const rigs = new Map();
  for (const b of baked.boxes) {
    if (skip && skip.boxes.has(b)) continue;
    let parent = mount, gx = 0, gy = 0, gz = 0;
    if (b.spin) {
      const s = b.spin, key = `${s.x.toFixed(3)}|${s.y.toFixed(3)}|${s.z.toFixed(3)}|${s.axis}`;
      let g = rigs.get(key);
      if (!g) {
        g = new THREE.Group();
        g.position.set(ox + s.x, oy + s.y, oz + s.z);
        g.userData.axis = s.axis;
        mount.add(g);
        rigs.set(key, g);
        spinGroups.push(g);
      }
      parent = g; gx = s.x; gy = s.y; gz = s.z;
    }
    const m = new THREE.Mesh(boxGeo(b.w, b.h, b.d), matFor(b.mat));
    m.position.set(ox + b.x - gx, oy + b.y + b.h / 2 - gy, oz + b.z - gz);
    m.rotation.y = -b.yaw;
    m.castShadow = true; m.receiveShadow = true;
    parent.add(m);
  }
  for (const c of baked.cyls) {
    if (skip && skip.cyls.has(c)) continue;
    const m = new THREE.Mesh(cylGeo(c.r, c.y1 - c.y0, c.segs || 20), matFor(c.mat));
    m.position.set(ox + c.x, oy + (c.y0 + c.y1) / 2, oz + c.z);
    m.castShadow = true; m.receiveShadow = true;
    mount.add(m);
  }
}

// ---- two-bone IK: pivot -> elbow/knee -> end, with a hint for the bend direction ----
// Fills out = { ex,ey,ez, ux,uy,uz, vx,vy,vz }: elbow point and unit directions of both bones.
export function twoBone(px, py, pz, tx0, ty0, tz0, L1, L2, hx, hy, hz, out) {
  let tx = tx0 - px, ty = ty0 - py, tz = tz0 - pz;
  let d = Math.hypot(tx, ty, tz);
  const dMax = L1 + L2 - 0.004, dMin = Math.abs(L1 - L2) + 0.004;
  const k = d > dMax ? dMax / d : d < dMin ? dMin / Math.max(d, 1e-4) : 1;
  tx *= k; ty *= k; tz *= k; d *= k;
  const inv = 1 / d, ux0 = tx * inv, uy0 = ty * inv, uz0 = tz * inv;
  const cosA = (L1 * L1 + d * d - L2 * L2) / (2 * L1 * d);
  const sinA = Math.sqrt(Math.max(0, 1 - cosA * cosA));
  const hd = hx * ux0 + hy * uy0 + hz * uz0;
  let bx = hx - hd * ux0, by = hy - hd * uy0, bz = hz - hd * uz0;
  const bl = Math.hypot(bx, by, bz);
  if (bl < 1e-4) { bx = 0; by = 0; bz = 1; } else { bx /= bl; by /= bl; bz /= bl; }
  const ux = ux0 * cosA + bx * sinA, uy = uy0 * cosA + by * sinA, uz = uz0 * cosA + bz * sinA;
  out.ex = px + ux * L1; out.ey = py + uy * L1; out.ez = pz + uz * L1;
  let vx = px + tx - out.ex, vy = py + ty - out.ey, vz = pz + tz - out.ez;
  const vl = Math.hypot(vx, vy, vz) || 1;
  out.ux = ux; out.uy = uy; out.uz = uz; out.vx = vx / vl; out.vy = vy / vl; out.vz = vz / vl;
  return out;
}
