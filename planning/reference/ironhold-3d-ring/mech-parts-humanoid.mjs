/* Mech Constructor: Humanoid Robots part set (Unity asset 80255).
   Pure data like mech-components.mjs: box and cylinder lists only.
   Names from the pack: walker legs (3 levels), humanoid bodies (3 levels),
   humanoid arms (3 levels), weapon mount arms (3 levels), 18 cockpits,
   6 shoulders, 2 front bumpers, 10 backpacks, antenna, shields (3 levels),
   energy shields (3 levels), shotguns (5 levels), shotgun with a handle,
   3 claws, 2 HandGuards, 2 saws, hand miniguns (3 levels), hand shotguns
   (3 levels) and 5 more hand weapons. The store does not list the names of
   those 5 hand weapons, so they have clear shape names here. */

import { bipedLegs, disc } from './mech-part-helpers.mjs';

function huBody(p, lvl) {
  const w = 1.9 + 0.2 * lvl, ch = 1.2 + 0.12 * lvl;
  const main = lvl === 1 ? 'mech_light' : 'mech_steel', acc = lvl === 1 ? 'mech_blue' : lvl === 2 ? 'mech_hazard' : 'mech_red';
  p.box('mech_dark', 0, 0, 0, w * 0.78, 0.5, 1.0);                 // waist
  p.box('mech_frame', 0, 0.5, 0, w * 0.9, 0.14, 1.1);
  p.box(main, 0, 0.64, 0, w, ch, 1.4);                             // chest
  p.box('mech_dark', 0, 0.9, 0.72, w * 0.6, 0.55, 0.12);
  p.box('glass', 0, 1.0, 0.79, w * 0.44, 0.3, 0.08);
  p.box(acc, 0, 0.74, 0.74, w * 0.76, 0.14, 0.06);
  const ty = 0.64 + ch;
  p.box('mech_frame', 0, ty, 0, w * 1.18, 0.24, 1.1);              // shoulder yoke
  for (const s of [-1, 1]) p.box('mech_dark', s * w * 0.56, ty - 0.02, 0, 0.3, 0.3, 0.7);
  p.box('mech_steel', 0, ty + 0.24, 0, 0.7, 0.3, 0.7);             // neck
  p.box('mech_dark', 0, ty + 0.54, 0.04, 0.86, 0.14, 0.78);        // neck ring
  p.box('mech_dark', 0, 0.64, -0.74, w * 0.86, ch * 0.86, 0.24);   // back plate
  if (lvl >= 2) p.box(acc, 0, 0.64 + ch * 0.72, 0.76, w * 0.6, 0.14, 0.1);
  if (lvl >= 3) {
    p.box('mech_light', 0, 0.64 + ch * 0.4, 0.78, w * 0.52, 0.36, 0.1);
    p.box('screen', 0, ty + 0.68, 0.3, 0.4, 0.1, 0.08);
    for (const s of [-1, 1]) p.box('mech_dark', s * w * 0.58, 0.64 + ch * 0.3, 0, 0.18, ch * 0.8, 1.0);
  }
}

function huCockpit(p, o) {
  const w = o.w, h = o.h, d = o.d, main = o.main, fy = 0.62 + h * 0.52, fz = d / 2;
  p.box('mech_dark', 0, 0, 0, w * 0.88, 0.5, d * 0.8);
  p.box('mech_frame', 0, 0.5, 0, w * 0.94, 0.12, d * 0.86);
  p.box(main, 0, 0.62, 0, w, h, d);
  p.box('mech_dark', 0, fy, fz + 0.02, w * 0.7, h * 0.44, 0.1);
  if (o.glass === 'wide') p.box('glass', 0, fy + h * 0.08, fz + 0.08, w * 0.58, h * 0.26, 0.08);
  if (o.glass === 'slit') p.box('glass', 0, fy + h * 0.1, fz + 0.08, w * 0.52, h * 0.12, 0.08);
  if (o.glass === 'visor') { p.box(main, 0, 0.62 + h, fz + 0.02, w * 1.02, h * 0.2, 0.24); p.box('glass', 0, fy + 0.02, fz + 0.1, w * 0.46, h * 0.18, 0.06); }
  if (o.glass === 'round') { p.box('mech_dark', 0, fy - h * 0.1, fz + 0.04, w * 0.56, h * 0.5, 0.12); p.box('screen', 0, fy - h * 0.04, fz + 0.1, w * 0.36, h * 0.26, 0.06); }
  p.box(o.acc, 0, 0.62 + h * 0.24, fz + 0.04, w * 0.84, 0.14, 0.08);
  p.box('mech_dark', 0, 0.7, -d / 2 - 0.04, w * 0.84, h * 0.78, 0.22);
  const ty = 0.62 + h;
  if (o.top === 'dome') { p.box('mech_steel', 0, ty, 0, w * 0.34, 0.3, w * 0.34); p.box('screen', 0, ty + 0.2, w * 0.17, w * 0.2, 0.1, 0.05); }
  if (o.top === 'mast') { p.box('mech_dark', w * 0.28, ty, -d * 0.24, 0.09, 0.9, 0.09); p.box('spark', w * 0.28, ty + 0.9, -d * 0.24, 0.12, 0.1, 0.12); }
  if (o.top === 'hatch') { p.box('mech_steel', 0, ty, -d * 0.08, w * 0.5, 0.18, d * 0.46); p.box('mech_hazard', 0, ty + 0.18, -d * 0.08, w * 0.38, 0.08, d * 0.3); }
  if (o.top === 'twin') for (const s of [-1, 1]) { p.box('mech_dark', s * w * 0.3, ty, -d * 0.2, 0.12, 0.7, 0.12); p.box('spark', s * w * 0.3, ty + 0.7, -d * 0.2, 0.13, 0.1, 0.13); }
  if (o.top === 'tower') { p.box('mech_steel', 0, ty, -d * 0.1, w * 0.56, 0.42, d * 0.52); p.box(main, 0, ty + 0.42, -d * 0.1, w * 0.44, 0.36, d * 0.42); p.box('glass', 0, ty + 0.54, d * 0.11, w * 0.3, 0.14, 0.06); }
  if (o.top === 'duck') p.box('mech_frame', 0, ty, -d * 0.06, w * 0.7, 0.2, d * 0.6);
}

function huArm(p, lvl) {
  const x0 = 1.95, b = 0.9 + 0.08 * (lvl - 1), main = lvl === 1 ? 'mech_light' : 'mech_steel', acc = lvl === 1 ? 'mech_blue' : 'mech_hazard';
  p.box('mech_frame', x0, 1.55, 0, 0.7 * b, 0.62 * b, 0.8 * b);     // shoulder joint
  p.box('mech_dark', x0 + 0.36 * b, 1.62, 0, 0.16, 0.4 * b, 0.5 * b);
  p.box(main, x0, 0.78, 0.02, 0.62 * b, 0.82, 0.7 * b);            // upper arm
  p.box('mech_frame', x0, 0.5, 0.02, 0.52 * b, 0.3, 0.58 * b);     // elbow
  p.box(main, x0, -0.3, 0.04, 0.7 * b, 0.82, 0.76 * b);            // forearm
  p.box('mech_dark', x0, -0.34, 0.04, 0.74 * b, 0.16, 0.8 * b);
  p.box('mech_frame', x0, -0.72, 0.06, 0.56 * b, 0.4, 0.62 * b);   // hand
  p.box('mech_dark', x0, -0.68, 0.42, 0.44 * b, 0.3, 0.18);        // fingers
  p.box(acc, x0, -0.18, 0.04, 0.72 * b, 0.14, 0.78 * b);           // wrist stripe
  if (lvl >= 2) { p.box('mech_light', x0, 1.3, 0.06, 0.78 * b, 0.34, 0.86 * b); p.box('mech_dark', x0, 0.44, 0.42, 0.46 * b, 0.3, 0.14); }
  if (lvl >= 3) {
    p.box('mech_light', x0, -0.3, 0.44, 0.6 * b, 0.8, 0.12);
    p.box(acc, x0, 0.0, 0.5, 0.5 * b, 0.14, 0.06);
    p.cyl('metal', x0 + 0.28 * b, -0.2, 0.09, -0.5, 0.45, 10);
    p.box('screen', x0, 1.86, 0.2, 0.24, 0.1, 0.2);
  }
}

function huWeaponArm(p, lvl) {
  const x0 = 1.95, b = 0.92 + 0.08 * (lvl - 1), bz = 0.72 + 0.52 * b, len = 0.9 + 0.25 * lvl;
  p.box('mech_frame', x0, 1.55, 0, 0.7 * b, 0.62 * b, 0.8 * b);
  p.box('mech_steel', x0, 0.82, 0.02, 0.6 * b, 0.76, 0.68 * b);
  p.box('mech_frame', x0, 0.52, 0.02, 0.56 * b, 0.34, 0.62 * b);
  p.box('mech_dark', x0, 0.02, 0.18, 0.78 * b, 0.68, 1.05 * b);    // gun housing
  p.box('mech_hazard', x0, -0.04, bz + 0.08, 0.5, 0.44, 0.1);
  p.box('metal', x0, -0.2, bz + len / 2, 0.2 + 0.03 * lvl, 0.2 + 0.03 * lvl, len);
  p.box('metal_dark', x0, -0.26, bz + len + 0.1, 0.3 + 0.03 * lvl, 0.3 + 0.03 * lvl, 0.22);
  p.box('mech_steel', x0, 0.14, 0.18, 0.64 * b, 0.2, 0.9 * b);
  if (lvl >= 2) p.box('mech_light', x0, 0.7, 0.18, 0.72 * b, 0.18, 0.9 * b);
  if (lvl >= 3) { p.box('mech_hazard', x0, 0.34, 0.74, 0.56, 0.12, 0.3); p.box('screen', x0, 0.48, 0.46, 0.2, 0.1, 0.2); p.box('mech_dark', x0, -0.52, 0.18, 0.4, 0.2, 0.5); p.box('screen', x0, 0.72, bz + len * 0.6, 0.16, 0.08, 0.3); }
}

// shields are built on the right (+x) like every single-side part; side -1 mirrors them left
function huShield(p, lvl) {
  const w = 1.25 + 0.3 * lvl, h = 1.7 + 0.3 * lvl, x = 2.0 + 0.12 * lvl;
  p.box('mech_steel', x, 2.05 - h / 2, 0, 0.22, h, w);
  p.box('mech_light', x + 0.14, 2.15 - h / 2, 0, 0.1, h - 0.2, w - 0.2);
  p.box('mech_hazard', x + 0.19, 2.35 - h / 2, 0, 0.06, 0.2, w * 0.7);
  p.box('mech_dark', x - 0.24, 1.85, 0, 0.3, 0.5, 0.6);
  if (lvl >= 2) p.box('mech_blue', x + 0.19, 2.05, 0, 0.06, 0.34, w * 0.36);
  if (lvl >= 3) { p.box('glass', x + 0.2, 2.5, 0, 0.05, 0.22, w * 0.5); p.box('mech_red', x + 0.2, 1.5, 0, 0.06, 0.22, w * 0.5); }
}

function huEnergyShield(p, lvl) {
  const w = 1.2 + 0.35 * lvl, h = 1.5 + 0.35 * lvl, x = 2.0 + 0.15 * lvl, y0 = 1.9 - h / 2;
  p.box('mech_dark', x - 0.12, y0, 0, 0.2, h, w);
  p.box('glass', x, y0 + 0.06, 0, 0.1, h - 0.12, w - 0.12);
  p.box('screen', x + 0.04, y0, 0, 0.06, 0.1, w);
  p.box('screen', x + 0.04, y0 + h - 0.1, 0, 0.06, 0.1, w);
  p.box('screen', x + 0.04, y0, w / 2 - 0.06, 0.06, h, 0.1);
  p.box('screen', x + 0.04, y0, -w / 2 + 0.06, 0.06, h, 0.1);
  if (lvl >= 2) p.box('mech_steel', x - 0.25, 1.7, 0, 0.2, 0.4, 0.5);
  if (lvl >= 3) { p.box('screen', x - 0.25, 2.12, 0, 0.22, 0.12, 0.36); p.box('spark', x - 0.25, 1.62, 0.2, 0.08, 0.08, 0.08); }
}

function huShotgun(p, lvl, handle) {
  const x = 1.7, y = -1.64, L = 0.95 + 0.13 * (lvl - 1), cy = -1.4;
  p.box('mech_dark', x, y, 0.72, 0.44, 0.46, L);
  p.box('metal', x, cy - 0.09, 0.72 + L / 2 + 0.5 + 0.1 * lvl, 0.22, 0.22, 0.95 + 0.2 * lvl);
  p.box('metal', x, cy - 0.27, 0.72 + L / 2 + 0.42 + 0.1 * lvl, 0.18, 0.18, 0.8 + 0.2 * lvl);
  p.box('mech_hazard', x, cy - 0.27, 0.72 + L / 2 + 0.55 + 0.1 * lvl, 0.26, 0.26, 0.22);
  p.box('mech_steel', x, y + 0.06, 0.72 - L / 2 - 0.14, 0.36, 0.4, 0.3);
  p.box('mech_dark', x, y + 0.46, 0.72, 0.2, 0.1, L * 0.6);
  if (handle) { for (const dz of [-0.3, 0.3]) p.box('mech_frame', x, y + 0.46, 0.72 + dz, 0.12, 0.3, 0.1); p.box('mech_steel', x, y + 0.76, 0.72, 0.16, 0.1, 0.8); }
  if (lvl >= 2) p.box('mech_light', x, y + 0.04, 0.72, 0.5, 0.22, L * 0.6);
  if (lvl >= 3) for (const dz of [-0.3, 0.3]) p.box('mech_dark', x, cy - 0.09, 0.72 + L / 2 + 0.4 + dz, 0.28, 0.28, 0.12);
  if (lvl >= 4) { p.box('screen', x, y + 0.56, 0.5, 0.2, 0.1, 0.24); p.box('mech_dark', x, y + 0.46, 0.5, 0.12, 0.1, 0.34); }
  if (lvl >= 5) { p.box('mech_red', x, y - 0.06, 0.72, 0.46, 0.12, L * 0.8); p.box('mech_hazard', x, cy - 0.09, 0.72 + L / 2 + 0.95 + 0.2 * lvl, 0.26, 0.26, 0.16); }
}

function huHandShotgun(p, lvl) {
  const x = 1.7, y = -1.6, L = 0.7 + 0.1 * (lvl - 1), cy = -1.4;
  p.box('mech_dark', x, y, 0.68, 0.46, 0.5, L);
  p.box('metal', x, cy - 0.08, 0.68 + L / 2 + 0.3 + 0.08 * lvl, 0.24, 0.24, 0.55 + 0.15 * lvl);
  p.box('metal', x, cy - 0.28, 0.68 + L / 2 + 0.25 + 0.08 * lvl, 0.18, 0.18, 0.45 + 0.15 * lvl);
  p.box('mech_steel', x, y + 0.04, 0.68 - L / 2 - 0.16, 0.3, 0.36, 0.2);
  p.box('mech_hazard', x, y - 0.1, 0.68, 0.5, 0.12, L * 0.7);
  if (lvl >= 2) p.box('mech_hazard', x, cy - 0.26, 0.68 + L / 2 + 0.4 + 0.1 * lvl, 0.28, 0.28, 0.2);
  if (lvl >= 3) { p.box('mech_light', x, y + 0.5, 0.68, 0.5, 0.14, L * 0.8); p.box('screen', x, y + 0.64, 0.5, 0.2, 0.08, 0.2); }
}

function huClaws(p, lvl) {
  const x = 1.7, y = -1.62, n = lvl === 1 ? 2 : 3, len = 0.6 + 0.2 * lvl;
  p.box('mech_steel', x, y, 0.3, 0.56, 0.5, 0.6);
  p.box('mech_dark', x, y + 0.08, 0.62, 0.42, 0.34, 0.2);
  for (let i = 0; i < n; i++) {
    const cx = x + (i - (n - 1) / 2) * 0.26, sz = i === 1 && n === 3 ? 1.2 : 1;
    p.box('metal', cx, y + 0.02, 0.7 + len * 0.5 * sz, 0.16, 0.28, len * sz);
    p.box('mech_light', cx, y + 0.1, 0.7 + len * 0.84 * sz, 0.14, 0.2, len * 0.34 * sz);
    p.box('mech_hazard', cx, y - 0.06, 0.7 + len * 0.4 * sz, 0.18, 0.12, 0.18);
  }
  if (lvl >= 2) p.box('mech_dark', x, y + 0.36, 0.3, 0.46, 0.12, 0.5);
  if (lvl >= 3) { p.box('mech_hazard', x, y - 0.1, 0.3, 0.58, 0.14, 0.4); p.box('screen', x, y + 0.2, 0.62, 0.14, 0.08, 0.08); }
}

function huSaw(p, lvl) {
  const x = 1.7, y = -1.62, r = 0.42 + 0.14 * lvl, cy = -1.42, zc = 0.72 + r + 0.12;
  p.box('mech_dark', x, y, 0.62, 0.52, 0.5, 0.85);
  p.box('mech_hazard', x, y + 0.06, 0.4, 0.44, 0.36, 0.2);
  p.box('metal', x, cy - 0.1, zc - 0.14, 0.22, 0.22, 0.4);
  p.spin(x, cy, zc);
  disc(p, { x, cy, r, z: zc, mat: 'mech_steel', mat2: 'metal', th: 0.12, bars: 9 });
  p.box('mech_hazard', x, cy - 0.12, zc, 0.3, 0.24, 0.16);
  p.unspin();
  p.box('mech_dark', x, cy + r * 0.78, zc - 0.28, 0.3, 0.16, 0.5);
  if (lvl >= 2) { p.box('mech_light', x, cy + r + 0.06, zc, 0.42, 0.14, r * 1.2); p.box('mech_dark', x, cy + r + 0.2, zc - r * 0.4, 0.3, 0.2, 0.16); }
  if (lvl >= 3) { p.box('screen', x, y + 0.56, 0.46, 0.2, 0.1, 0.24); p.box('mech_red', x, y - 0.06, 0.62, 0.54, 0.12, 0.6); p.box('spark', x, cy + r + 0.12, zc + r * 0.9, 0.12, 0.08, 0.08); }
}

export const HU_PARTS = {
  // walker legs (3 levels)
  hu_walker_01: { group: 'legs', name: 'Walker legs 01', note: 'Light biped with knee plates', mountY: 3.3, gait: 'biped', build: (p) => bipedLegs(p, { stance: 0.95, bulk: 0.95, main: 'mech_light', accent: 'mech_blue', kneePlate: true }) },
  hu_walker_02: { group: 'legs', name: 'Walker legs 02', note: 'Medium biped with toe caps and vents', mountY: 3.3, gait: 'biped', build: (p) => bipedLegs(p, { stance: 1.05, bulk: 1.06, main: 'mech_steel', accent: 'mech_blue', toeCap: true, vents: true }) },
  hu_walker_03: { group: 'legs', name: 'Walker legs 03', note: 'Wide biped, pistons and hip skirts', mountY: 3.3, gait: 'biped', build: (p) => bipedLegs(p, { stance: 1.15, bulk: 1.18, main: 'mech_steel', accent: 'mech_hazard', toeCap: true, pistons: true, kneePlate: true, skirt: true }) },

  // humanoid bodies (3 levels)
  hu_body_01: { group: 'torso', name: 'Humanoid body 01', note: 'Light chest, blue waist stripe', pair: false, build: (p) => huBody(p, 1) },
  hu_body_02: { group: 'torso', name: 'Humanoid body 02', note: 'Steel chest, top hazard brow', pair: false, build: (p) => huBody(p, 2) },
  hu_body_03: { group: 'torso', name: 'Humanoid body 03', note: 'Big chest, chest plate and red brow', pair: false, build: (p) => huBody(p, 3) },

  // shoulders (pair)
  hu_shoulder_01: { group: 'shoulders', name: 'Shoulder 01', note: 'Plain plate pauldron', pair: true, build: (p) => {
    p.box('mech_light', 1.95, 1.2, 0, 1.05, 0.85, 1.4);
    p.box('mech_steel', 1.95, 2.05, 0, 0.86, 0.16, 1.15);
    p.box('mech_blue', 1.95, 1.0, 0.72, 0.56, 0.18, 0.1);
  } },
  hu_shoulder_02: { group: 'shoulders', name: 'Shoulder 02', note: 'Round pauldron with rim', pair: true, build: (p) => {
    p.box('mech_dark', 2.0, 1.05, 0, 1.15, 0.22, 1.45);
    p.box('mech_steel', 2.0, 1.27, 0, 1.25, 0.5, 1.55);
    p.box('mech_light', 2.0, 1.77, 0, 1.0, 0.4, 1.3);
    p.box('mech_blue', 2.0, 2.17, 0, 0.72, 0.2, 1.0);
    p.box('mech_dark', 2.63, 1.45, 0, 0.08, 0.32, 0.9);
  } },
  hu_shoulder_03: { group: 'shoulders', name: 'Shoulder 03', note: 'Angular pauldron with fin', pair: true, build: (p) => {
    p.box('mech_frame', 1.95, 1.15, -0.05, 1.05, 0.62, 1.35);
    p.box('mech_light', 1.95, 1.77, 0.1, 0.9, 0.42, 1.05);
    p.box('mech_hazard', 1.95, 2.19, -0.1, 0.6, 0.26, 0.72);
    p.box('mech_steel', 1.95, 2.45, -0.28, 0.3, 0.34, 0.5);
    p.box('mech_dark', 2.28, 1.4, 0.78, 0.2, 0.22, 0.66);
  } },
  hu_shoulder_04: { group: 'shoulders', name: 'Shoulder 04', note: 'Heavy layered pauldron', pair: true, build: (p) => {
    p.box('mech_steel', 2.05, 1.05, 0, 1.25, 0.5, 1.6);
    p.box('mech_dark', 2.05, 1.55, 0, 1.1, 0.42, 1.45);
    p.box('mech_light', 2.05, 1.97, 0, 0.9, 0.38, 1.2);
    p.box('mech_hazard', 2.05, 2.35, 0, 0.6, 0.18, 0.85);
    p.box('mech_dark', 2.7, 1.3, 0.2, 0.1, 0.55, 0.8);
    p.box('mech_blue', 2.05, 1.28, 0.81, 0.7, 0.18, 0.08);
  } },
  hu_shoulder_05: { group: 'shoulders', name: 'Shoulder 05', note: 'Sensor pauldron with screen and whip', pair: true, build: (p) => {
    p.box('mech_steel', 2.0, 1.15, 0, 1.0, 0.6, 1.35);
    p.box('mech_dark', 2.0, 1.75, 0.05, 0.82, 0.52, 1.0);
    p.box('screen', 2.0, 2.0, 0.57, 0.5, 0.2, 0.08);
    p.box('mech_hazard', 2.0, 2.27, 0, 0.6, 0.14, 0.8);
    p.box('mech_dark', 2.34, 2.27, -0.32, 0.07, 0.85, 0.07);
    p.box('spark', 2.34, 3.12, -0.32, 0.09, 0.1, 0.09);
  } },
  hu_shoulder_06: { group: 'shoulders', name: 'Shoulder 06', note: 'Spiked pauldron with guard rail', pair: true, build: (p) => {
    p.box('mech_steel', 2.0, 1.08, 0, 1.1, 0.95, 1.5);
    p.box('mech_dark', 2.05, 2.03, 0, 0.95, 0.5, 1.25);
    p.box('mech_hazard', 2.0, 2.53, 0, 0.6, 0.18, 0.85);
    p.box('metal_dark', 1.5, 2.4, 0, 0.09, 0.12, 1.4);
    for (const dz of [-0.5, 0, 0.5]) p.box('metal_dark', 1.5, 2.05, dz, 0.09, 0.4, 0.09);
    for (const [dx, dz] of [[0.54, 0.34], [0.44, -0.36]]) { p.box('mech_hazard', 2.0 + dx, 2.3, dz, 0.3, 0.26, 0.3); p.box('metal', 2.0 + dx + 0.1, 2.44, dz, 0.2, 0.22, 0.2); }
  } },

  // humanoid arms and weapon mount arms (pair)
  hu_arm_01: { group: 'arms', name: 'Humanoid arm 01', note: 'Light arm, blue wrist stripe', pair: true, build: (p) => huArm(p, 1) },
  hu_arm_02: { group: 'arms', name: 'Humanoid arm 02', note: 'Steel arm, shoulder plate and elbow pad', pair: true, build: (p) => { huArm(p, 2); p.muzzle(1.95, 0.44438, 0.51); } },
  hu_arm_03: { group: 'arms', name: 'Humanoid arm 03', note: 'Heavy arm with forearm plate, tube and lamp', pair: true, build: (p) => huArm(p, 3) },
  hu_weaponarm_01: { group: 'arms', name: 'Weapon mount arm 01', note: 'Arm ending in one short gun', pair: true, build: (p) => huWeaponArm(p, 1) },
  hu_weaponarm_02: { group: 'arms', name: 'Weapon mount arm 02', note: 'Longer gun with top armour', pair: true, build: (p) => huWeaponArm(p, 2) },
  hu_weaponarm_03: { group: 'arms', name: 'Weapon mount arm 03', note: 'Heavy gun with sight and under box', pair: true, build: (p) => huWeaponArm(p, 3) },

  // shields and hand guards (left side)
  hu_shield_01: { group: 'shield', name: 'Shield 01', note: 'Small plate shield', pair: false, side: -1, build: (p) => huShield(p, 1) },
  hu_shield_02: { group: 'shield', name: 'Shield 02', note: 'Plate shield with blue band', pair: false, side: -1, build: (p) => huShield(p, 2) },
  hu_shield_03: { group: 'shield', name: 'Shield 03', note: 'Tall shield with view window and red band', pair: false, side: -1, build: (p) => huShield(p, 3) },
  hu_eshield_01: { group: 'shield', name: 'Energy shield 01', note: 'Small glass field in a screen frame', pair: false, side: -1, build: (p) => huEnergyShield(p, 1) },
  hu_eshield_02: { group: 'shield', name: 'Energy shield 02', note: 'Bigger field with generator box', pair: false, side: -1, build: (p) => huEnergyShield(p, 2) },
  hu_eshield_03: { group: 'shield', name: 'Energy shield 03', note: 'Tall field with glowing generator', pair: false, side: -1, build: (p) => huEnergyShield(p, 3) },
  hu_handguard_01: { group: 'shield', name: 'HandGuard 01', note: 'Plain forearm guard plate', pair: false, side: -1, build: (p) => {
    p.box('mech_steel', 1.95, -1.05, 0.04, 0.2, 1.0, 1.0);
    p.box('mech_light', 2.08, -0.95, 0.04, 0.08, 0.8, 0.84);
    p.box('mech_dark', 1.8, -0.15, 0.04, 0.16, 0.24, 0.76);
  } },
  hu_handguard_02: { group: 'shield', name: 'HandGuard 02', note: 'Guard plate with hazard stripe and studs', pair: false, side: -1, build: (p) => {
    p.box('mech_steel', 1.95, -1.1, 0.04, 0.22, 1.2, 1.1);
    p.box('mech_light', 2.1, -1.0, 0.04, 0.08, 0.95, 0.94);
    p.box('mech_hazard', 2.15, -0.4, 0.04, 0.05, 0.18, 0.9);
    for (const dz of [-0.4, 0.4]) p.box('metal', 1.8, -0.9, 0.04 + dz, 0.12, 0.5, 0.12);
    p.box('mech_dark', 1.8, -0.15, 0.04, 0.16, 0.24, 0.8);
  } },

  // backpacks (10)
  hu_backpack_01: { group: 'back', name: 'Backpack 01', note: 'Vent pack with light housing', pair: false, build: (p) => {
    p.box('mech_light', 0, 1.15, -0.96, 1.8, 0.75, 0.42);
    p.box('mech_blue', 0, 1.02, -1.19, 0.86, 0.18, 0.06);
    for (const y of [1.28, 1.48, 1.68]) p.box('mech_dark', 0, y, -1.2, 1.0, 0.08, 0.06);
    p.box('mech_hazard', 0, 1.9, -1.02, 1.2, 0.12, 0.44);
  } },
  hu_backpack_02: { group: 'back', name: 'Backpack 02', note: 'Jetpack, twin nozzles and fins', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.15, -1.02, 1.7, 1.1, 0.55);
    p.box('mech_blue', 0, 2.25, -1.02, 1.25, 0.18, 0.5);
    for (const s of [-1, 1]) {
      p.cyl('mech_dark', s * 0.5, -1.2, 0.25, 0.42, 1.0, 14);
      p.cyl('screen', s * 0.5, -1.2, 0.19, 0.35, 0.42, 14);
      p.box('mech_light', s * 0.5, 1.2, -1.48, 0.1, 0.9, 0.28);
      p.box('mech_blue', s * 0.98, 1.55, -1.0, 0.14, 0.6, 0.45, s * 0.3);
    }
  } },
  hu_backpack_03: { group: 'back', name: 'Backpack 03', note: 'Fuel tanks with hose', pair: false, build: (p) => {
    for (const s of [-1, 1]) {
      p.cyl('mech_steel', s * 0.44, -1.22, 0.32, 0.7, 1.9, 14);
      p.cyl('mech_hazard', s * 0.44, -1.22, 0.33, 1.22, 1.36, 14);
      p.box('mech_dark', s * 0.44, 1.9, -1.22, 0.2, 0.14, 0.2);
    }
    p.box('mech_dark', 0, 1.25, -0.94, 1.8, 0.3, 0.42);
    p.box('mech_light', 0, 1.86, -0.86, 0.6, 0.24, 0.3);
    p.box('metal_dark', 0.95, 1.82, -1.0, 0.2, 0.2, 0.3, -0.5);
    p.box('metal_dark', 1.1, 1.62, -1.06, 0.2, 0.2, 0.3, -0.9);
  } },
  hu_backpack_04: { group: 'back', name: 'Backpack 04', note: 'Cargo pack, side bags and radio', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.08, -0.95, 1.9, 1.05, 0.55);
    p.box('mech_light', 0, 1.3, -1.3, 1.45, 1.2, 0.5);
    p.box('mech_hazard', 0, 1.35, -1.57, 0.42, 0.5, 0.06);
    p.box('mech_dark', 0, 1.98, -1.3, 1.55, 0.14, 0.58);
    for (const s of [-1, 1]) p.box('mech_steel', s * 1.0, 0.85, -1.05, 0.32, 0.6, 0.55);
    p.box('mech_dark', 0.52, 2.02, -1.2, 0.18, 0.14, 0.18);
    p.box('mech_dark', 0.52, 2.16, -1.2, 0.06, 0.55, 0.06);
    p.box('spark', 0.52, 2.71, -1.2, 0.09, 0.1, 0.09);
  } },
  hu_backpack_05: { group: 'back', name: 'Backpack 05', note: 'Radar pack, dish and screen', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.1, -0.95, 1.7, 0.9, 0.5);
    p.box('mech_dark', 0, 2.0, -1.0, 0.24, 0.5, 0.24);
    p.box('mech_light', 0, 2.5, -1.0, 1.3, 0.14, 1.0);
    p.box('mech_light', 0, 2.64, -1.0, 0.8, 0.1, 0.66);
    p.box('screen', 0.5, 1.55, -1.22, 0.5, 0.24, 0.08);
    p.box('mech_hazard', 0, 1.3, -1.22, 1.1, 0.14, 0.06);
  } },
  hu_backpack_06: { group: 'back', name: 'Backpack 06', note: 'Twin exhaust stacks', pair: false, build: (p) => {
    for (const s of [-1, 1]) {
      p.cyl('metal_dark', s * 0.52, -1.05, 0.19, 1.0, 2.4, 12);
      p.cyl('mech_hazard', s * 0.52, -1.05, 0.21, 1.34, 1.5, 12);
      p.cyl('spark', s * 0.52, -1.05, 0.13, 2.4, 2.48, 12);
    }
    p.box('mech_dark', 0, 1.2, -0.92, 1.6, 0.46, 0.42);
    p.box('mech_steel', 0, 1.66, -0.98, 1.4, 0.3, 0.34);
  } },
  hu_backpack_07: { group: 'back', name: 'Backpack 07', note: 'Ammo drum and feed chute', pair: false, build: (p) => {
    p.box('mech_dark', 0, 1.2, -0.95, 1.6, 0.4, 0.44);
    p.cyl('mech_hazard', 0, -1.3, 0.5, 0.95, 1.9, 16);
    p.cyl('mech_dark', 0, -1.3, 0.52, 1.34, 1.5, 16);
    p.box('metal_dark', 0.6, 1.4, -1.1, 0.28, 0.24, 0.38, 0.5);
    p.box('mech_steel', 0, 1.9, -1.3, 0.3, 0.12, 0.3);
  } },
  hu_backpack_08: { group: 'back', name: 'Backpack 08', note: 'Sensor pack with twin screens', pair: false, build: (p) => {
    p.box('mech_dark', 0, 1.2, -0.96, 1.6, 1.0, 0.48);
    for (const s of [-1, 1]) p.box('screen', s * 0.38, 1.62, -1.22, 0.5, 0.26, 0.06);
    p.box('mech_hazard', 0, 1.32, -1.22, 1.2, 0.14, 0.06);
    for (const s of [-1, 1]) { p.box('mech_steel', s * 0.5, 2.2, -1.0, 0.06, 0.6, 0.06); p.box('spark', s * 0.5, 2.8, -1.0, 0.09, 0.1, 0.09); }
  } },
  hu_backpack_09: { group: 'back', name: 'Backpack 09', note: 'Radiator fin block', pair: false, build: (p) => {
    p.box('mech_dark', 0, 1.15, -0.95, 1.7, 0.5, 0.4);
    for (const x of [-0.56, -0.28, 0, 0.28, 0.56]) p.box('mech_steel', x, 1.4, -1.28, 0.12, 0.9, 0.48);
    p.box('mech_hazard', 0, 2.3, -1.28, 1.5, 0.14, 0.54);
  } },
  hu_backpack_10: { group: 'back', name: 'Backpack 10', note: 'Command pack with tower, mast and red crest', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.1, -0.98, 1.7, 0.95, 0.55);
    p.box('mech_dark', 0, 2.05, -1.0, 1.1, 0.7, 0.8);
    p.box('mech_red', 0, 2.75, -1.0, 0.9, 0.16, 0.36);
    p.box('glass', 0, 2.3, -0.58, 0.6, 0.24, 0.06);
    p.box('mech_dark', 0.4, 2.91, -1.2, 0.08, 1.0, 0.08);
    p.box('spark', 0.4, 3.91, -1.2, 0.11, 0.1, 0.11);
    p.box('mech_hazard', 0, 1.4, -1.28, 1.2, 0.14, 0.06);
  } },

  // extras
  hu_antenna: { group: 'extra', name: 'Antenna', note: 'Mast radio antenna with hazard ring', pair: false, build: (p) => {
    p.box('mech_dark', 0.9, 2.4, -0.3, 0.3, 0.26, 0.3);
    p.box('mech_steel', 0.9, 2.66, -0.3, 0.08, 1.2, 0.08);
    p.box('mech_hazard', 0.9, 3.2, -0.3, 0.14, 0.1, 0.14);
    p.box('spark', 0.9, 3.86, -0.3, 0.12, 0.1, 0.12);
  } },
  hu_bumper_01: { group: 'extra', name: 'Front bumper 01', note: 'Front bar with hazard stripe', pair: false, build: (p) => {
    p.box('mech_dark', 0, 0.98, 1.05, 2.1, 0.32, 0.26);
    p.box('mech_hazard', 0, 1.04, 1.2, 1.6, 0.14, 0.08);
    for (const s of [-1, 1]) p.box('mech_steel', s * 0.85, 0.98, 0.9, 0.2, 0.3, 0.3);
  } },
  hu_bumper_02: { group: 'extra', name: 'Front bumper 02', note: 'Rammed bumper with two lamps', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.0, 1.08, 2.3, 0.42, 0.3);
    p.box('mech_dark', 0, 1.42, 1.05, 1.9, 0.16, 0.34);
    for (const s of [-1, 1]) { p.box('screen', s * 0.72, 1.1, 1.24, 0.34, 0.16, 0.06); p.box('mech_steel', s * 0.94, 1.0, 0.92, 0.22, 0.34, 0.32); }
    p.box('mech_hazard', 0, 1.0, 1.24, 0.5, 0.2, 0.06);
  } },
};

const HU_COCKPITS = [
  ['Cockpit 01', 'Rounded head cockpit, dome top', { w: 2.1, h: 1.3, d: 1.5, main: 'mech_light', acc: 'mech_blue', glass: 'round', top: 'dome' }],
  ['Cockpit 02', 'Wide glass, hatch on top', { w: 2.3, h: 1.4, d: 1.6, main: 'mech_steel', acc: 'mech_hazard', glass: 'wide', top: 'hatch' }],
  ['Cockpit 03', 'Brow visor, radio mast', { w: 2.0, h: 1.2, d: 1.45, main: 'mech_frame', acc: 'mech_blue', glass: 'visor', top: 'mast' }],
  ['Cockpit 04', 'Slit glass, red command tower', { w: 2.4, h: 1.45, d: 1.65, main: 'mech_steel', acc: 'mech_red', glass: 'slit', top: 'tower' }],
  ['Cockpit 05', 'Wide glass, twin whips', { w: 2.2, h: 1.25, d: 1.5, main: 'mech_light', acc: 'mech_hazard', glass: 'wide', top: 'twin' }],
  ['Cockpit 06', 'Round window, blue dome', { w: 1.9, h: 1.15, d: 1.4, main: 'mech_dark', acc: 'mech_blue', glass: 'round', top: 'dome' }],
  ['Cockpit 07', 'Long body, slit glass, hatch', { w: 2.5, h: 1.5, d: 1.7, main: 'mech_steel', acc: 'mech_hazard', glass: 'slit', top: 'hatch' }],
  ['Cockpit 08', 'Brow visor, flat duck roof', { w: 2.15, h: 1.3, d: 1.55, main: 'mech_light', acc: 'mech_blue', glass: 'visor', top: 'duck' }],
  ['Cockpit 09', 'Wide glass, mast and screen', { w: 2.35, h: 1.35, d: 1.6, main: 'mech_frame', acc: 'mech_hazard', glass: 'wide', top: 'mast' }],
  ['Cockpit 10', 'Round window, plain hatch', { w: 2.0, h: 1.2, d: 1.45, main: 'mech_steel', acc: 'mech_blue', glass: 'round', top: 'hatch' }],
  ['Cockpit 11', 'Dark hull, slit glass, dome', { w: 2.25, h: 1.4, d: 1.55, main: 'mech_dark', acc: 'mech_hazard', glass: 'slit', top: 'dome' }],
  ['Cockpit 12', 'Red stripes, wide glass, tower', { w: 2.45, h: 1.45, d: 1.7, main: 'mech_steel', acc: 'mech_red', glass: 'wide', top: 'tower' }],
  ['Cockpit 13', 'Brow visor, twin whips', { w: 2.05, h: 1.22, d: 1.5, main: 'mech_light', acc: 'mech_hazard', glass: 'visor', top: 'twin' }],
  ['Cockpit 14', 'Round window, frame body, mast', { w: 2.3, h: 1.35, d: 1.6, main: 'mech_frame', acc: 'mech_blue', glass: 'round', top: 'mast' }],
  ['Cockpit 15', 'Slit glass, light body, flat roof', { w: 1.95, h: 1.15, d: 1.4, main: 'mech_light', acc: 'mech_blue', glass: 'slit', top: 'duck' }],
  ['Cockpit 16', 'Wide glass, red brow, hatch', { w: 2.4, h: 1.42, d: 1.65, main: 'mech_frame', acc: 'mech_red', glass: 'wide', top: 'hatch' }],
  ['Cockpit 17', 'Brow visor, steel body, dome', { w: 2.2, h: 1.28, d: 1.5, main: 'mech_steel', acc: 'mech_blue', glass: 'visor', top: 'dome' }],
  ['Cockpit 18', 'Big wide glass, red tower', { w: 2.5, h: 1.5, d: 1.72, main: 'mech_light', acc: 'mech_red', glass: 'wide', top: 'tower' }],
];
HU_COCKPITS.forEach(([name, note, o], i) => {
  HU_PARTS[`hu_cockpit_${String(i + 1).padStart(2, '0')}`] = { group: 'torso', name, note, pair: false, build: (p) => huCockpit(p, o) };
});

// shotguns (5 levels), shotgun with a handle, hand shotguns (3 levels), hand miniguns (3 levels)
for (let lvl = 1; lvl <= 5; lvl++) {
  const notes = ['Short barrel, pump', 'Side armour', 'Barrel clamps', 'Sight and rail', 'Red body band and long muzzle'];
  HU_PARTS[`hu_shotgun_0${lvl}`] = { group: 'handWeapon', name: `Shotgun 0${lvl}`, note: notes[lvl - 1], pair: false, build: (p) => huShotgun(p, lvl, false) };
}
HU_PARTS.hu_shotgun_handle = { group: 'handWeapon', name: 'Shotgun with a handle', note: 'Basic shotgun with a carry handle on top', pair: false, build: (p) => huShotgun(p, 1, true) };
for (let lvl = 1; lvl <= 3; lvl++) {
  const notes = ['Short one-hand barrel', 'Bigger pump', 'Top armour and sight'];
  HU_PARTS[`hu_handshotgun_0${lvl}`] = { group: 'handWeapon', name: `Hand shotgun 0${lvl}`, note: notes[lvl - 1], pair: false, build: (p) => huHandShotgun(p, lvl) };
}
function huHandMinigun(p, lvl) {
  const x = 1.7, cy = -1.4, n = lvl === 1 ? 3 : lvl === 2 ? 4 : 6, R = 0.12 + 0.015 * lvl, len = 0.8 + 0.18 * (lvl - 1);
  p.box('mech_dark', x, cy - 0.28, 0.7, 0.56, 0.56, 0.9);
  p.box('mech_hazard', x, cy - 0.3, 1.16, 0.6, 0.6, 0.12);
  for (let i = 0; i < n; i++) { const a = (i / n) * Math.PI * 2; p.box('metal', x + Math.cos(a) * R, cy + Math.sin(a) * R - 0.05, 1.22 + len / 2, 0.1, 0.1, len); }
  p.box('metal_dark', x, cy - 0.08, 1.22 + len, 0.16, 0.16, 0.1);
  p.box('mech_steel', x, cy - 0.2, 0.12, 0.4, 0.42, 0.28);
  p.box('mech_dark', x, cy - 0.62, 0.56, 0.3, 0.3, 0.44);
  if (lvl >= 2) for (const s of [-1, 1]) p.box('mech_dark', x + s * 0.32, cy - 0.2, 0.7, 0.08, 0.32, 0.6);
  if (lvl >= 3) { p.box('mech_light', x, cy + 0.34, 0.34, 0.34, 0.16, 0.36); p.box('screen', x, cy + 0.34, 0.8, 0.2, 0.08, 0.18); }
}
for (let lvl = 1; lvl <= 3; lvl++) {
  const notes = ['Three barrels', 'Four barrels, side guards', 'Six barrels, top armour and sight'];
  HU_PARTS[`hu_handminigun_0${lvl}`] = { group: 'handWeapon', name: `Hand minigun 0${lvl}`, note: notes[lvl - 1], pair: false, build: (p) => huHandMinigun(p, lvl) };
}
for (let lvl = 1; lvl <= 3; lvl++) {
  const notes = ['Two prongs', 'Three prongs, top guard', 'Three long prongs, hazard band and lamp'];
  HU_PARTS[`hu_claws_0${lvl}`] = { group: 'handWeapon', name: `Claws 0${lvl}`, note: notes[lvl - 1], pair: false, build: (p) => huClaws(p, lvl) };
}
for (let lvl = 1; lvl <= 2; lvl++) {
  const notes = ['Small saw disc, guard arm', 'Big saw disc, top guard and lamp'];
  HU_PARTS[`hu_saw_0${lvl}`] = { group: 'handWeapon', name: `Saw 0${lvl}`, note: notes[lvl - 1], pair: false, build: (p) => huSaw(p, lvl) };
}

// 5 more hand weapons (the pack store page does not list their names; shapes described)
HU_PARTS.hu_hand_pistol = { group: 'handWeapon', name: 'Hand pistol', note: 'Short hand gun with top rail', pair: false, build: (p) => {
  const x = 1.7, y = -1.6, cy = -1.4;
  p.box('mech_dark', x, y, 0.55, 0.42, 0.44, 0.72);
  p.box('metal', x, cy - 0.08, 1.16, 0.2, 0.2, 0.55);
  p.box('mech_hazard', x, y + 0.44, 0.6, 0.18, 0.1, 0.5);
  p.box('mech_steel', x, y + 0.06, 0.06, 0.3, 0.36, 0.24);
  p.box('screen', x, y + 0.56, 0.4, 0.16, 0.08, 0.18);
} };
HU_PARTS.hu_hand_blaster = { group: 'handWeapon', name: 'Hand blaster', note: 'Short gun with a blue lens emitter', pair: false, build: (p) => {
  const x = 1.7, y = -1.6, cy = -1.4;
  p.box('mech_dark', x, y, 0.55, 0.46, 0.48, 0.8);
  p.box('mech_blue', x, y + 0.06, 0.98, 0.36, 0.36, 0.14);
  p.box('metal_dark', x, cy - 0.09, 1.24, 0.24, 0.24, 0.4);
  p.box('screen', x, cy - 0.06, 1.46, 0.16, 0.16, 0.06);
  p.cyl('mech_steel', x, 0.1, 0.15, -1.95, -1.25, 12);
  p.box('mech_steel', x, y + 0.06, 0.02, 0.3, 0.34, 0.22);
} };
HU_PARTS.hu_hand_flamer = { group: 'handWeapon', name: 'Hand flamer', note: 'Small fuel gun with a pilot flame', pair: false, build: (p) => {
  const x = 1.7, y = -1.6, cy = -1.4;
  p.box('mech_dark', x, y, 0.55, 0.44, 0.46, 0.8);
  p.cyl('mech_hazard', x, 0.2, 0.19, -2.02, -1.24, 12);
  p.cyl('mech_dark', x, 0.2, 0.2, -1.68, -1.56, 12);
  p.box('metal_dark', x, cy - 0.09, 1.2, 0.2, 0.2, 0.46);
  p.box('metal', x, cy - 0.18, 1.44, 0.32, 0.38, 0.14);
  p.box('spark', x, cy - 0.06, 1.54, 0.14, 0.14, 0.06);
  p.box('mech_steel', x, y + 0.06, 0.04, 0.3, 0.34, 0.22);
} };
HU_PARTS.hu_hand_railgun = { group: 'handWeapon', name: 'Hand railgun', note: 'Long twin rails with a glow gap', pair: false, build: (p) => {
  const x = 1.7, y = -1.6, cy = -1.4;
  p.box('mech_dark', x, y, 0.62, 0.46, 0.48, 0.95);
  p.box('mech_blue', x, y + 0.08, 1.14, 0.34, 0.32, 0.14);
  for (const s of [-1, 1]) p.box('metal', x + s * 0.14, cy - 0.07, 1.9, 0.1, 0.14, 1.4);
  p.box('screen', x, cy - 0.05, 1.9, 0.12, 0.1, 1.1);
  p.box('mech_dark', x, cy - 0.1, 2.62, 0.34, 0.3, 0.16);
  p.box('mech_steel', x, y + 0.06, 0.08, 0.32, 0.36, 0.24);
  p.cyl('metal', x, 0.0, 0.16, -1.95, -1.26, 12);
} };
HU_PARTS.hu_hand_rocket = { group: 'handWeapon', name: 'Hand rocket', note: 'Single rocket tube with a red nose', pair: false, build: (p) => {
  const x = 1.7, y = -1.6, cy = -1.4;
  p.box('mech_dark', x, y, 0.7, 0.46, 0.46, 0.95);
  p.box('mech_steel', x, cy - 0.1, 1.7, 0.32, 0.32, 1.0);
  p.box('mech_red', x, cy - 0.06, 2.35, 0.3, 0.3, 0.3);
  p.box('mech_hazard', x, cy - 0.02, 2.54, 0.18, 0.18, 0.1);
  p.box('screen', x, cy + 0.2, 0.62, 0.2, 0.08, 0.2);
  p.box('mech_steel', x, y + 0.06, 0.14, 0.3, 0.34, 0.24);
} };
