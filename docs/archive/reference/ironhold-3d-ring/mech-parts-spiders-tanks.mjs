/* Mech Constructor: Spiders and Tanks part set (Unity asset 54074).
   Pure data like mech-components.mjs: box and cylinder lists only.
   Names from the pack: spider legs, transforming spider legs, chassis on
   tracks Lvl0-3, tank chassis (Carrier Lvl1-2, Tank Lvl1-3), buggy chassis
   Lvl1-3 and Trike, cockpits, gun mounts, shoulders, shoulder extender,
   back parts, back weapon mount, top 2-weapon turret, top part raiser,
   side shields, antennas, buggy spoilers, sci-fi rifle, sci-fi shocker,
   sniper rifle, 2-barrel gun, grenade launcher, bullet and grenade. */

function stSpider(p, o) {
  const r = o.reach, b = o.bulk, hi = o.hi, kx = 1.85 * r, kz = 1.62 * r, fx = 2.35 * r, fz = 2.02 * r;
  for (const sx of [-1, 1]) for (const sz of [-1, 1]) {
    const yaw = Math.atan2(sz, sx);
    const len = Math.hypot(kx - 0.95, kz - 0.9) + 0.5;
    p.box('mech_dark', sx * (0.95 + kx) / 2, 1.25 * hi, sz * (0.9 + kz) / 2, len, 0.42 * b, 0.5 * b, yaw); // upper leg
    p.box('mech_frame', sx * kx, 1.0 * hi, sz * kz, 0.78 * b, 0.6 * b, 0.78 * b); // knee
    p.box(o.accent, sx * kx, 1.0 * hi + 0.6 * b, sz * kz, 0.46 * b, 0.16, 0.46 * b);
    p.box(o.main, sx * fx, 0.35, sz * fz, 0.48 * b, 1.1 * hi, 0.52 * b);          // shin
    p.box('mech_dark', sx * fx, 0, sz * fz, 0.95 * b, 0.35, 1.0 * b, yaw);        // foot
    p.box(o.accent, sx * (fx + 0.3 * r), 0.12, sz * (fz + 0.26 * r), 0.32, 0.2, 0.32, yaw);
    if (o.transform) {
      p.box('metal', sx * (kx + 0.68 * b), 0.02, sz * kz, 0.44, 0.78, 1.25, yaw);  // roller drum
      p.box('mech_hazard', sx * (kx + 0.68 * b), 0.3, sz * kz, 0.48, 0.16, 1.3, yaw);
      p.box('mech_dark', sx * kx, 0.7 * hi, sz * kz, 0.3, 0.46, 0.3, yaw);         // hinge strut
    }
  }
  p.box('mech_dark', 0, 0.35, 0, 1.25 * b, 0.85 * b, 1.25 * b);
  p.box(o.main, 0, 0.35 + 0.85 * b, 0, 1.85 * b, 0.7 * b, 1.85 * b);
  p.box('mech_frame', 0, 0.35 + 1.55 * b, 0, 2.25 * b, 0.3, 2.25 * b);
}

function stHexapod(p, o) {
  const r = o.reach, b = o.bulk, hi = o.hi, main = o.main, accent = o.accent;
  const R = 1.9 * r;
  for (let i = 0; i < 6; i++) {
    const a = (i / 6) * Math.PI * 2 + Math.PI / 6;
    const cx = Math.cos(a), cz = Math.sin(a);
    const hx = cx * R * 0.75, hz = cz * R * 0.75;
    const kx = cx * R * 1.35, kz = cz * R * 1.35;
    const fx = cx * R * 1.85, fz = cz * R * 1.85;
    p.box('mech_dark', hx, 1.15 * hi, hz, 0.42 * b, 0.45 * b, 0.42 * b);
    p.box(main, kx, 0.62 * hi, kz, 0.46 * b, 1.25 * hi, 0.46 * b);
    p.box(accent, kx, 0.62 * hi + 0.68 * hi, kz, 0.34 * b, 0.16, 0.34 * b);
    p.box('mech_dark', fx, 0.18, fz, 0.9 * b, 0.32, 0.95 * b, a);
    p.box(accent, fx + cx * 0.28 * r, 0.12, fz + cz * 0.28 * r, 0.28, 0.18, 0.28, a);
  }
  // low tank hull
  p.box('mech_steel', 0, 0.45, 0, 3.4 * b, 0.95 * b, 3.0 * b);
  p.box('mech_dark', 0, 0.95, 0, 3.0 * b, 0.35 * b, 2.6 * b);
  p.box('mech_frame', 0, 1.15, 0, 2.4 * b, 0.22, 2.0 * b);
  // turret
  p.box('mech_steel', 0, 1.35, 0.2, 2.0 * b, 0.7 * b, 1.8 * b);
  p.box('mech_dark', 0, 1.7, 0.2, 1.5 * b, 0.25, 1.3 * b);
  p.box('mech_hazard', 0, 1.45, 1.15, 0.35, 0.2, 1.0);
  p.box('glass', 0, 1.55, 1.1, 0.55, 0.16, 0.08);
}

function stTracks(p, lvl) {
  const L = 3.3 + 0.5 * lvl, H = 1.0 + 0.08 * lvl, x = 1.15 + 0.1 * lvl;
  for (const s of [-1, 1]) {
    p.box('mech_dark', s * x, 0, 0, 0.9, H, L);
    p.box('mech_steel', s * x, H, 0, 1.0, 0.2, L * 0.86);
    p.box('mech_hazard', s * x, H - 0.18, 0, 0.94, 0.1, L + 0.04);
    p.box('mech_frame', s * x, 0, L / 2 + 0.04, 0.94, H - 0.18, 0.16);
    p.box('mech_frame', s * x, 0, -L / 2 - 0.04, 0.94, H - 0.18, 0.16);
    const n = 2 + lvl;
    for (let i = 0; i < n; i++) p.box('metal', s * (x + 0.46), 0.14, -L / 2 + 0.45 + (i * (L - 0.9)) / (n - 1), 0.08, H - 0.3, 0.5);
  }
  p.box('mech_steel', 0, H * 0.4, 0, 2 * x - 0.35, H * 0.8, L * 0.6);
  p.box('mech_hazard', 0, H * 0.42, L * 0.3 + 0.04, (2 * x - 0.7) * 0.8, H * 0.4, 0.12);
  p.box('mech_frame', 0, H * 1.2, 0, 2 * x + 0.2, 0.28, L * 0.42);
  if (lvl >= 1) p.box('mech_dark', 0, H * 0.4, -L * 0.3 - 0.08, (2 * x - 0.5) * 0.74, H * 0.42, 0.3);
  if (lvl >= 2) for (const s of [-1, 1]) p.box('mech_light', s * x * 0.62, H * 1.48, 0, 0.62, 0.16, L * 0.24);
  if (lvl >= 3) { p.box('screen', 0, H * 0.72, L * 0.3 + 0.1, 0.5, 0.12, 0.06); p.box('mech_hazard', 0, H * 1.48, 0, 1.0, 0.14, 0.3); }
}

function stTank(p, kind, lvl) {
  const carrier = kind === 'carrier';
  const len = (carrier ? 4.0 : 3.4) + 0.35 * lvl, wid = (carrier ? 2.9 : 2.5) + 0.22 * lvl, H = (carrier ? 0.95 : 0.88) + 0.06 * lvl;
  const tx = wid / 2 - 0.3;
  for (const s of [-1, 1]) {
    p.box('mech_dark', s * tx, 0, 0, 0.78, H, len * 0.96);
    p.box('mech_hazard', s * tx, H * 0.52, 0, 0.8, 0.1, len * 0.98);
    p.box('metal', s * (tx + 0.4), 0.12, 0, 0.06, H - 0.24, len * 0.68);
    p.box('mech_frame', s * tx, 0, len * 0.48 + 0.03, 0.8, H - 0.14, 0.1);
    p.box('mech_frame', s * tx, 0, -len * 0.48 - 0.03, 0.8, H - 0.14, 0.1);
  }
  p.box('mech_steel', 0, H * 0.36, 0, wid * 0.76, H * 0.76, len * 0.8);
  p.box('mech_hazard', 0, H * 0.44, len * 0.4 + 0.04, wid * 0.56, H * 0.36, 0.12);
  p.box('mech_frame', 0, H * 1.12, 0, wid * 0.88, 0.26, len * 0.62);
  if (carrier) {
    p.box('mech_light', 0, H * 1.12 + 0.26, 0, wid * 0.56, 0.24, len * 0.36);
    p.box('mech_dark', 0, H * 1.12 + 0.26, len * 0.18, wid * 0.6, 0.3, 0.2);
    p.box('mech_blue', 0, H * 1.12, len * 0.31 + 0.08, wid * 0.44, 0.12, 0.08);
    if (lvl >= 2) for (const s of [-1, 1]) { p.box('mech_dark', s * wid * 0.36, H * 1.38, -0.1, 0.5, 0.26, len * 0.24); p.box('screen', s * wid * 0.36, H * 1.64, -0.1, 0.3, 0.08, 0.3); }
  } else {
    p.box('mech_dark', 0, H * 1.12 + 0.26, 0, wid * 0.52, 0.22, wid * 0.52 + 0.4);
    p.box('mech_steel', 0, H * 1.12 + 0.48, -0.1, wid * 0.44, 0.38 + 0.05 * lvl, wid * 0.48 + 0.34);
    p.box('glass', 0, H * 1.12 + 0.62, wid * 0.24 + 0.06, 0.8, 0.14, 0.06);
    p.box('mech_hazard', 0, H * 1.12 + 0.86 + 0.05 * lvl, -0.2, wid * 0.3, 0.12, wid * 0.3);
  }
  if (lvl >= 2) p.box('mech_light', 0, H * 0.5, -len * 0.4 - 0.12, wid * 0.6, H * 0.5, 0.24);
  if (lvl >= 3) { p.box('screen', 0, H * 0.9, len * 0.4 + 0.12, 0.6, 0.14, 0.08); p.box('mech_red', 0, H * 1.02, len * 0.4 + 0.08, wid * 0.4, 0.12, 0.1); }
}

function stBuggy(p, trike, lvl) {
  const len = 2.5 + 0.3 * lvl, wid = 1.2 + 0.14 * lvl, H = 0.55 + 0.05 * lvl, wx = wid / 2 + 0.12;
  const wheels = trike ? [[0, len * 0.42], [-wx, -len * 0.36], [wx, -len * 0.36]]
    : [[-wx, len * 0.34], [wx, len * 0.34], [-wx, -len * 0.36], [wx, -len * 0.36]];
  for (const [x, z] of wheels) {
    p.box('mech_dark', x, 0, z, 0.34, 0.8, 0.8);
    p.box('mech_frame', x, 0.42, z, 0.5, 0.12, 0.86);
    p.box('mech_hazard', x + (x === 0 ? 0.16 : Math.sign(x) * 0.16), 0.3, z, 0.08, 0.2, 0.2);
  }
  p.box('mech_steel', 0, 0.34, 0, wid * 0.72, H, len * 0.86);
  p.box('mech_dark', 0, 0.34, 0, wid * 0.5, 0.12, len * 0.9);
  p.box('mech_hazard', 0, 0.34 + H * 0.5, len * 0.43 + 0.04, wid * 0.5, H * 0.4, 0.1);
  p.box('mech_frame', 0, 0.34 + H, 0, wid * 0.82, 0.2, len * 0.5);
  for (const s of [-1, 1]) p.box('mech_dark', s * wid * 0.34, 0.54 + H, -0.2, 0.12, 0.75, 0.12);
  p.box('mech_dark', 0, 1.29 + H, -0.2, wid * 0.76, 0.12, 0.12);
  if (lvl >= 2) for (const s of [-1, 1]) p.box('mech_light', s * (wid * 0.38 + 0.04), 0.5, -0.1, 0.1, H * 0.7, len * 0.5);
  if (lvl >= 3) { p.box('screen', 0, 0.42 + H, len * 0.2, wid * 0.4, 0.12, 0.08); p.box('mech_red', 0, 1.41 + H, -0.2, wid * 0.6, 0.1, 0.16); }
}

function stCockpit(p, k) {
  const o = [
    { w: 2.3, h: 1.25, d: 1.5, main: 'mech_steel', acc: 'mech_hazard', glass: 'wide', head: 'low' },
    { w: 2.0, h: 1.15, d: 1.35, main: 'mech_light', acc: 'mech_blue', glass: 'slit', head: 'dome' },
    { w: 2.5, h: 1.4, d: 1.65, main: 'mech_steel', acc: 'mech_red', glass: 'bubble', head: 'cupola' },
    { w: 2.15, h: 1.2, d: 1.6, main: 'mech_frame', acc: 'mech_hazard', glass: 'twin', head: 'none' },
    { w: 2.4, h: 1.35, d: 1.45, main: 'mech_dark', acc: 'mech_blue', glass: 'wide', head: 'mast' },
    { w: 2.2, h: 1.3, d: 1.55, main: 'mech_steel', acc: 'mech_hazard', glass: 'slit', head: 'cupola' },
  ][k - 1];
  p.box('mech_dark', 0, 0, 0, o.w * 0.9, 0.5, o.d * 0.8);
  p.box('mech_frame', 0, 0.5, 0, o.w * 0.95, 0.12, o.d * 0.85);
  p.box(o.main, 0, 0.62, 0, o.w, o.h, o.d);
  const fy = 0.62 + o.h * 0.52, fz = o.d / 2;
  p.box('mech_dark', 0, fy, fz + 0.02, o.w * 0.68, o.h * 0.4, 0.1);
  if (o.glass === 'wide') p.box('glass', 0, fy + o.h * 0.04, fz + 0.08, o.w * 0.56, o.h * 0.28, 0.08);
  else if (o.glass === 'slit') p.box('glass', 0, fy + o.h * 0.08, fz + 0.08, o.w * 0.46, o.h * 0.14, 0.08);
  else if (o.glass === 'twin') for (const s of [-1, 1]) p.box('glass', s * o.w * 0.16, fy + o.h * 0.04, fz + 0.08, o.w * 0.24, o.h * 0.26, 0.08);
  else { p.box('mech_dark', 0, 0.62 + o.h * 0.7, fz + 0.08, o.w * 0.5, o.h * 0.3, 0.1); p.box('glass', 0, 0.62 + o.h * 0.72, fz + 0.13, o.w * 0.38, o.h * 0.16, 0.04); }
  p.box(o.acc, 0, 0.62 + o.h * 0.24, fz + 0.04, o.w * 0.8, 0.14, 0.08);
  p.box('mech_dark', 0, 0.62 + o.h * 0.1, -fz - 0.04, o.w * 0.86, o.h * 0.82, 0.22);
  const top = 0.62 + o.h;
  if (o.head === 'low') { p.box('mech_dark', 0, top, 0, o.w * 0.5, 0.2, o.d * 0.55); p.box('screen', 0, top + 0.12, o.d * 0.24, o.w * 0.26, 0.1, 0.06); }
  if (o.head === 'dome') { p.box('mech_dark', 0, top, 0, o.w * 0.36, 0.16, o.w * 0.36); p.box('mech_steel', 0, top + 0.16, 0, o.w * 0.26, 0.24, o.w * 0.26); p.box('screen', 0, top + 0.28, o.w * 0.13, o.w * 0.14, 0.08, 0.05); }
  if (o.head === 'cupola') { p.box('mech_steel', 0, top, -0.1, o.w * 0.46, 0.34, o.w * 0.46 + 0.2); p.box('glass', 0, top + 0.14, o.w * 0.23 - 0.1, o.w * 0.34, 0.12, 0.06); p.box(o.acc, 0, top + 0.34, -0.1, o.w * 0.36, 0.12, o.w * 0.36); }
  if (o.head === 'mast') { p.box('mech_dark', 0.35, top, -0.3, 0.1, 0.9, 0.1); p.box('spark', 0.35, top + 0.9, -0.3, 0.14, 0.12, 0.14); p.box('mech_steel', -0.3, top, 0, 0.5, 0.2, 0.5); }
}

// shields are built on the right (+x) like every single-side part; side -1 mirrors them left
function stShield(p, lvl) {
  const w = 1.4 + 0.25 * lvl, h = 1.4 + 0.22 * lvl, x = 2.05 + 0.1 * lvl;
  p.box('mech_steel', x, 1.9 - h / 2, 0, 0.22, h, w);
  p.box('mech_light', x + 0.14, 2.0 - h / 2, 0, 0.1, h - 0.2, w - 0.2);
  p.box('mech_hazard', x + 0.2, 2.1 - h / 2, 0, 0.06, 0.18, w * 0.72);
  p.box('mech_dark', x - 0.2, 1.8, 0, 0.26, 0.46, 0.6);
  if (lvl >= 2) p.box('mech_blue', x + 0.2, 1.9 + h * 0.2, 0, 0.06, 0.3, w * 0.36);
  if (lvl >= 3) for (const z of [-w * 0.28, w * 0.28]) p.box('metal', x + 0.24, 1.9 - 0.16, z, 0.1, 0.32, 0.12);
}

export const ST_PARTS = {
  // spider legs (3 non-transforming, 3 transforming)
  st_spider_lt: { group: 'legs', name: 'Spider legs Lt', note: 'Four splayed legs, light hub', mountY: 1.94, build: (p) => stSpider(p, { reach: 0.92, bulk: 0.86, hi: 0.9, main: 'mech_light', accent: 'mech_blue' }) },
  st_spider_med: { group: 'legs', name: 'Spider legs Med', note: 'Four splayed legs, medium hub', mountY: 2.2, build: (p) => stSpider(p, { reach: 1.0, bulk: 1.0, hi: 1.0, main: 'mech_steel', accent: 'mech_hazard' }) },
  st_spider_hvy: { group: 'legs', name: 'Spider legs Hvy', note: 'Four splayed legs, heavy hub', mountY: 2.53, build: (p) => stSpider(p, { reach: 1.1, bulk: 1.18, hi: 1.12, main: 'mech_steel', accent: 'mech_red' }) },
  st_hex_tank_hvy: { group: 'legs', name: 'Hex tank legs Hvy', note: 'Six splayed legs, heavy tank hub', mountY: 2.53, build: (p) => stHexapod(p, { reach: 1.1, bulk: 1.18, hi: 1.12, main: 'mech_steel', accent: 'mech_red' }) },
  st_transformer_lt: { group: 'legs', name: 'Transforming spider legs Lt', note: 'Light spider legs with roller drums', mountY: 1.94, build: (p) => stSpider(p, { reach: 0.92, bulk: 0.86, hi: 0.9, main: 'mech_light', accent: 'mech_blue', transform: true }) },
  st_transformer_med: { group: 'legs', name: 'Transforming spider legs Med', note: 'Medium spider legs with roller drums', mountY: 2.2, build: (p) => stSpider(p, { reach: 1.0, bulk: 1.0, hi: 1.0, main: 'mech_steel', accent: 'mech_hazard', transform: true }) },
  st_transformer_hvy: { group: 'legs', name: 'Transforming spider legs Hvy', note: 'Heavy spider legs with roller drums', mountY: 2.53, build: (p) => stSpider(p, { reach: 1.1, bulk: 1.18, hi: 1.12, main: 'mech_steel', accent: 'mech_red', transform: true }) },

  // cockpits
  st_cockpit_01: { group: 'torso', name: 'Cockpit 01', note: 'Wide glass, low sensor block', pair: false, build: (p) => stCockpit(p, 1) },
  st_cockpit_02: { group: 'torso', name: 'Cockpit 02', note: 'Slit glass, blue sensor dome', pair: false, build: (p) => stCockpit(p, 2) },
  st_cockpit_03: { group: 'torso', name: 'Cockpit 03', note: 'Bubble glass, red cupola', pair: false, build: (p) => stCockpit(p, 3) },
  st_cockpit_04: { group: 'torso', name: 'Cockpit 04', note: 'Twin glass, flat roof', pair: false, build: (p) => stCockpit(p, 4) },
  st_cockpit_05: { group: 'torso', name: 'Cockpit 05', note: 'Dark hull, wide glass, radio mast', pair: false, build: (p) => stCockpit(p, 5) },
  st_cockpit_06: { group: 'torso', name: 'Cockpit 06', note: 'Slit glass, hazard cupola', pair: false, build: (p) => stCockpit(p, 6) },

  // shoulders (pair)
  st_shoulder_01: { group: 'shoulders', name: 'Shoulder 01', note: 'Flat plate shoulder', pair: true, build: (p) => {
    p.box('mech_light', 1.95, 1.15, 0, 1.05, 0.8, 1.4);
    p.box('mech_steel', 1.95, 1.95, 0, 0.86, 0.18, 1.15);
    p.box('mech_blue', 1.95, 0.98, 0.72, 0.56, 0.18, 0.1);
    p.box('mech_dark', 2.5, 1.35, 0.2, 0.1, 0.38, 0.6);
  } },
  st_shoulder_02: { group: 'shoulders', name: 'Shoulder 02', note: 'Layered curved shoulder', pair: true, build: (p) => {
    p.box('mech_dark', 1.98, 1.0, 0, 1.1, 0.2, 1.45);
    p.box('mech_steel', 1.98, 1.2, 0, 1.2, 0.46, 1.55);
    p.box('mech_light', 1.98, 1.66, 0, 0.96, 0.4, 1.3);
    p.box('mech_hazard', 1.98, 2.06, 0, 0.64, 0.22, 0.92);
    p.box('mech_dark', 2.6, 1.36, 0, 0.08, 0.3, 0.9);
  } },
  st_shoulder_03: { group: 'shoulders', name: 'Shoulder 03', note: 'Shoulder with rear exhaust pipe', pair: true, build: (p) => {
    p.box('mech_steel', 1.98, 1.1, 0, 1.0, 0.8, 1.4);
    p.box('mech_dark', 1.98, 1.9, 0.05, 0.8, 0.34, 1.0);
    p.box('mech_hazard', 1.98, 2.24, 0.05, 0.56, 0.14, 0.76);
    p.cyl('metal_dark', 2.1, -0.72, 0.15, 1.5, 2.6, 12);
    p.cyl('mech_frame', 2.1, -0.72, 0.18, 2.6, 2.74, 12);
    p.box('spark', 2.1, 2.74, -0.72, 0.16, 0.08, 0.16);
  } },

  // back parts 1 to 11 and back weapon mount
  st_back_01: { group: 'back', name: 'Back part 01', note: 'Vent pack with three slots', pair: false, build: (p) => {
    p.box('mech_light', 0, 1.15, -0.96, 1.8, 0.85, 0.42);
    p.box('mech_dark', 0, 1.35, -1.2, 1.1, 0.5, 0.08);
    for (const y of [1.42, 1.56, 1.7]) p.box('mech_hazard', 0, y, -1.25, 0.9, 0.08, 0.05);
    p.box('mech_dark', 0, 1.6, -0.86, 1.2, 0.3, 0.2);
  } },
  st_back_02: { group: 'back', name: 'Back part 02', note: 'Jetpack, twin nozzles', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.1, -1.0, 1.7, 1.1, 0.55);
    p.box('mech_blue', 0, 2.2, -1.0, 1.2, 0.18, 0.5);
    for (const s of [-1, 1]) { p.cyl('mech_dark', s * 0.5, -1.18, 0.26, 0.4, 1.0, 14); p.cyl('screen', s * 0.5, -1.18, 0.2, 0.33, 0.4, 14); }
    p.box('mech_dark', 0, 1.55, -1.3, 0.8, 0.3, 0.1);
  } },
  st_back_03: { group: 'back', name: 'Back part 03', note: 'Two fuel tanks with hazard bands', pair: false, build: (p) => {
    for (const s of [-1, 1]) {
      p.cyl('mech_steel', s * 0.45, -1.2, 0.32, 0.7, 1.9, 14);
      p.cyl('mech_hazard', s * 0.45, -1.2, 0.33, 1.2, 1.34, 14);
      p.box('mech_dark', s * 0.45, 1.86, -1.2, 0.2, 0.14, 0.2);
    }
    p.box('mech_dark', 0, 1.2, -0.94, 1.8, 0.32, 0.4);
    p.box('mech_light', 0, 1.56, -0.92, 0.6, 0.24, 0.3);
    p.box('metal_dark', 0.96, 1.82, -1.0, 0.2, 0.2, 0.3, -0.5);
  } },
  st_back_04: { group: 'back', name: 'Back part 04', note: 'Cargo box with straps', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.1, -0.95, 1.9, 0.9, 0.5);
    p.box('mech_light', 0, 1.2, -1.32, 1.6, 1.1, 0.5);
    p.box('mech_hazard', 0, 1.3, -1.58, 0.4, 0.4, 0.06);
    for (const s of [-1, 1]) p.box('mech_dark', s * 0.55, 1.05, -1.58, 0.12, 1.2, 0.04);
    p.box('mech_dark', 0, 2.3, -1.32, 1.7, 0.14, 0.56);
  } },
  st_back_05: { group: 'back', name: 'Back part 05', note: 'Radar dish on a mast', pair: false, build: (p) => {
    p.box('mech_dark', 0, 1.2, -0.95, 1.2, 0.4, 0.4);
    p.box('mech_steel', 0.3, 1.6, -1.05, 0.18, 0.7, 0.18);
    p.box('mech_light', 0.3, 2.3, -1.05, 1.1, 0.14, 0.9);
    p.box('mech_light', 0.3, 2.44, -1.05, 0.7, 0.1, 0.6);
    p.box('screen', 0.3, 2.2, -0.72, 0.3, 0.1, 0.08);
    p.box('mech_hazard', -0.4, 1.6, -0.95, 0.3, 0.5, 0.3);
  } },
  st_back_06: { group: 'back', name: 'Back part 06', note: 'Twin exhaust stacks', pair: false, build: (p) => {
    for (const s of [-1, 1]) {
      p.cyl('metal_dark', s * 0.55, -1.05, 0.2, 1.0, 2.5, 12);
      p.cyl('mech_hazard', s * 0.55, -1.05, 0.22, 1.36, 1.52, 12);
      p.cyl('spark', s * 0.55, -1.05, 0.14, 2.5, 2.58, 12);
    }
    p.box('mech_dark', 0, 1.2, -0.92, 1.7, 0.5, 0.42);
    p.box('mech_steel', 0, 1.7, -0.98, 1.5, 0.3, 0.34);
  } },
  st_back_07: { group: 'back', name: 'Back part 07', note: 'Ammo drum and feed chute', pair: false, build: (p) => {
    p.box('mech_dark', 0, 1.2, -0.95, 1.7, 0.4, 0.44);
    p.cyl('mech_hazard', 0, -1.32, 0.52, 0.95, 1.95, 16);
    p.cyl('mech_dark', 0, -1.32, 0.54, 1.36, 1.54, 16);
    p.box('metal_dark', 0.62, 1.4, -1.1, 0.3, 0.24, 0.4, 0.5);
    p.box('mech_steel', 0, 1.95, -1.32, 0.3, 0.12, 0.3);
  } },
  st_back_08: { group: 'back', name: 'Back part 08', note: 'Sensor pack with mast and screen', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.2, -0.96, 1.4, 0.7, 0.45);
    p.box('mech_dark', 0.4, 1.9, -1.0, 0.12, 1.2, 0.12);
    p.box('spark', 0.4, 3.1, -1.0, 0.16, 0.12, 0.16);
    p.box('screen', -0.3, 1.6, -1.2, 0.5, 0.22, 0.08);
    p.box('mech_hazard', -0.3, 1.9, -1.0, 0.4, 0.14, 0.34);
  } },
  st_back_09: { group: 'back', name: 'Back part 09', note: 'Radiator fin block', pair: false, build: (p) => {
    p.box('mech_dark', 0, 1.15, -0.95, 1.8, 0.5, 0.4);
    for (const x of [-0.6, -0.3, 0, 0.3, 0.6]) p.box('mech_steel', x, 1.4, -1.28, 0.12, 0.95, 0.5);
    p.box('mech_hazard', 0, 2.35, -1.28, 1.6, 0.14, 0.56);
  } },
  st_back_10: { group: 'back', name: 'Back part 10', note: 'Toolbox with lid handle', pair: false, build: (p) => {
    p.box('mech_steel', 0, 1.15, -0.95, 1.7, 0.4, 0.42);
    p.box('mech_dark', 0, 1.5, -1.25, 1.3, 0.7, 0.5);
    p.box('mech_hazard', 0, 1.82, -1.52, 0.4, 0.2, 0.06);
    p.box('mech_light', 0, 2.2, -1.25, 1.4, 0.14, 0.56);
    p.box('metal', 0.4, 2.34, -1.25, 0.2, 0.12, 0.12);
  } },
  st_back_11: { group: 'back', name: 'Back part 11', note: 'Micro-missile box, six rounds', pair: false, build: (p) => {
    p.box('mech_dark', 0, 1.2, -1.0, 1.7, 0.9, 0.6);
    p.box('mech_hazard', 0, 2.1, -1.0, 1.5, 0.14, 0.5);
    for (const x of [-0.45, 0, 0.45]) for (const y of [1.42, 1.82]) { p.box('mech_red', x, y, -1.33, 0.26, 0.26, 0.08); p.box('metal', x, y + 0.08, -1.38, 0.14, 0.14, 0.06); }
    p.box('mech_steel', 0, 1.2, -0.68, 1.2, 0.4, 0.2);
  } },
  st_back_mount: { group: 'back', name: 'Back weapon mount', note: 'Hinged arm that folds a gun over the back', pair: false, build: (p) => {
    p.box('mech_dark', 0, 1.2, -0.95, 1.5, 0.9, 0.42);
    p.box('mech_hazard', 0, 1.5, -1.18, 1.0, 0.14, 0.06);
    p.box('mech_steel', 0.5, 1.95, -1.2, 0.34, 0.5, 0.34);
    p.box('mech_frame', 0.5, 2.35, -1.1, 0.24, 0.24, 1.0);
    p.box('mech_dark', 0.5, 2.55, -0.4, 0.44, 0.4, 1.1);
    p.box('metal', 0.5, 2.68, 0.55, 0.18, 0.18, 0.9);
    p.box('mech_hazard', 0.5, 2.6, 0.18, 0.5, 0.3, 0.14);
    p.box('screen', -0.35, 1.9, -1.16, 0.4, 0.2, 0.08);
  } },

  // side shields (left side)
  st_shield_01: { group: 'shield', name: 'Side shield 01', note: 'Plain side plate', pair: false, side: -1, build: (p) => stShield(p, 1) },
  st_shield_02: { group: 'shield', name: 'Side shield 02', note: 'Blue band side plate', pair: false, side: -1, build: (p) => stShield(p, 2) },
  st_shield_03: { group: 'shield', name: 'Side shield 03', note: 'Side plate with bolted strips', pair: false, side: -1, build: (p) => stShield(p, 3) },

  // outrigger / top parts
  st_extender: { group: 'extra', name: 'Shoulder extender', note: 'Arm that pushes the shoulder outward', pair: false, build: (p) => {
    p.box('mech_dark', 1.5, 1.5, 0, 0.9, 0.5, 0.8);
    p.box('mech_steel', 2.0, 1.5, 0, 1.0, 0.36, 0.56);
    p.box('mech_hazard', 2.3, 1.76, 0.2, 0.4, 0.16, 0.26);
    p.box('mech_frame', 2.5, 1.34, 0, 0.7, 0.6, 1.1);
    p.box('mech_light', 2.5, 1.94, 0, 0.86, 0.22, 1.24);
    p.box('mech_hazard', 2.86, 1.5, 0.2, 0.08, 0.5, 0.6);
  } },
  st_top_turret: { group: 'shoulderWeapon', name: 'Top 2-weapon turret', note: 'Two guns on one top ring', pair: false, build: (p) => {
    p.box('mech_dark', 0, 0, 0, 1.9, 0.36, 1.9);
    p.box('mech_steel', 0, 0.36, 0, 1.5, 0.3, 1.5);
    p.box('mech_hazard', 0, 0.5, 0.78, 1.2, 0.12, 0.06);
    for (const s of [-1, 1]) {
      p.box('mech_dark', s * 0.45, 0.66, 0.2, 0.5, 0.44, 1.2);
      p.box('metal', s * 0.45, 0.76, 1.3, 0.18, 0.18, 1.0);
      p.box('mech_dark', s * 0.45, 0.7, 1.86, 0.28, 0.28, 0.18);
      p.box('glass', s * 0.45, 0.94, 0.3, 0.3, 0.12, 0.4);
    }
    p.box('mech_light', 0, 1.1, 0, 1.2, 0.16, 0.9);
    p.box('screen', 0, 1.26, 0.3, 0.4, 0.1, 0.3);
  } },
  st_raiser: { group: 'extra', name: 'Top part raiser', note: 'Spacer block that lifts the top part', pair: false, build: (p) => {
    p.box('mech_dark', 0, 0, 0, 2.0, 0.4, 1.2);
    p.box('mech_frame', 0, 0.4, 0, 1.7, 0.24, 1.05);
    p.box('mech_hazard', 0, 0.15, 0.62, 0.7, 0.14, 0.06);
  } },
  st_gunmount_01: { group: 'extra', name: 'Gun mount 01', note: 'Small side gun on a bracket', pair: true, build: (p) => {
    p.box('mech_dark', 2.0, 1.5, 0.2, 0.5, 0.3, 0.7);
    p.box('mech_steel', 2.0, 1.75, 0.2, 0.36, 0.2, 0.52);
    p.box('metal', 2.0, 1.86, 0.92, 0.14, 0.14, 0.8);
    p.box('mech_hazard', 2.0, 1.78, 0.56, 0.34, 0.34, 0.12);
    p.box('mech_dark', 2.0, 1.72, 1.35, 0.22, 0.22, 0.14);
  } },
  st_gunmount_02: { group: 'extra', name: 'Gun mount 02', note: 'Twin-barrel side gun with sight', pair: true, build: (p) => {
    p.box('mech_dark', 2.05, 1.45, 0.15, 0.56, 0.34, 0.8);
    p.box('mech_steel', 2.05, 1.75, 0.15, 0.42, 0.22, 0.62);
    for (const dz of [-0.12, 0.12]) p.box('metal', 2.05 + dz, 1.6, 1.0, 0.12, 0.12, 0.85);
    p.box('mech_hazard', 2.05, 1.52, 0.58, 0.4, 0.36, 0.12);
    p.box('screen', 2.05, 1.97, 0.34, 0.24, 0.08, 0.22);
    p.box('mech_dark', 2.05, 1.5, 1.46, 0.44, 0.3, 0.12);
  } },
  st_antenna_01: { group: 'extra', name: 'Antenna 01', note: 'Short whip antenna on a base', pair: false, build: (p) => {
    p.box('mech_dark', 0.9, 2.3, -0.3, 0.3, 0.26, 0.3);
    p.box('mech_steel', 0.9, 2.56, -0.3, 0.07, 1.0, 0.07);
    p.box('spark', 0.9, 3.56, -0.3, 0.11, 0.1, 0.11);
  } },
  st_antenna_02: { group: 'extra', name: 'Antenna 02', note: 'Twin forked antenna', pair: false, build: (p) => {
    p.box('mech_dark', 0.9, 2.3, -0.3, 0.42, 0.26, 0.3);
    for (const s of [-1, 1]) { p.box('mech_steel', 0.9 + s * 0.1, 2.56, -0.3, 0.06, 0.95, 0.06, s * 0.22); p.box('spark', 0.9 + s * 0.2, 3.5, -0.3, 0.1, 0.09, 0.1); }
    p.box('mech_hazard', 0.9, 2.52, -0.3, 0.3, 0.08, 0.3);
  } },
  st_spoiler_01: { group: 'extra', name: 'Spoiler 01', note: 'Rear wing on two posts', pair: false, build: (p) => {
    for (const s of [-1, 1]) p.box('mech_dark', s * 0.6, 1.8, -0.85, 0.1, 0.6, 0.14);
    p.box('mech_light', 0, 2.4, -0.88, 1.8, 0.12, 0.5);
    p.box('mech_hazard', 0, 2.52, -0.88, 1.34, 0.06, 0.34);
  } },
  st_spoiler_02: { group: 'extra', name: 'Spoiler 02', note: 'Tall twin wing, blue', pair: false, build: (p) => {
    for (const s of [-1, 1]) p.box('mech_dark', s * 0.66, 1.7, -0.86, 0.1, 1.0, 0.14);
    p.box('mech_blue', 0, 2.7, -0.9, 1.9, 0.12, 0.5);
    p.box('mech_blue', 0, 2.4, -0.86, 1.5, 0.1, 0.34);
    p.box('mech_steel', 0, 2.2, -0.86, 0.5, 0.2, 0.14);
  } },
  st_spoiler_03: { group: 'extra', name: 'Spoiler 03', note: 'Wing with end plates and hazard stripe', pair: false, build: (p) => {
    for (const s of [-1, 1]) { p.box('mech_dark', s * 0.62, 1.85, -0.85, 0.1, 0.55, 0.14); p.box('mech_steel', s * 0.95, 2.4, -0.88, 0.08, 0.4, 0.56); }
    p.box('mech_steel', 0, 2.4, -0.88, 1.9, 0.12, 0.5);
    p.box('mech_hazard', 0, 2.52, -0.88, 1.6, 0.06, 0.2);
  } },
  st_bullet: { group: 'extra', name: 'Bullet', note: 'Rifle round, brass case and copper tip', pair: false, build: (p) => {
    p.box('mech_hazard', 0.8, 0.16, 0, 0.3, 0.3, 0.7);
    p.box('mech_red', 0.8, 0.22, 0.5, 0.22, 0.22, 0.3);
    p.box('metal', 0.8, 0.2, -0.36, 0.34, 0.34, 0.08);
  } },
  st_grenade_proj: { group: 'extra', name: 'Grenade', note: 'Round grenade with spoon and pin', pair: false, build: (p) => {
    p.cyl('mech_frame', 0.8, 0, 0.34, 0.05, 0.7, 14);
    p.cyl('mech_hazard', 0.8, 0, 0.35, 0.3, 0.44, 14);
    p.box('mech_dark', 0.8, 0.7, 0, 0.16, 0.16, 0.16);
    p.box('metal', 0.92, 0.7, 0.06, 0.12, 0.34, 0.06, 0.3);
    p.box('mech_steel', 0.64, 0.74, 0, 0.18, 0.06, 0.06);
  } },
};

// sci-fi rifle, sci-fi shocker, sniper rifle, 2-barrel gun, grenade launcher
function stRifle(p, lvl) {
  const x = 1.7, y = -1.65, L = 1.0 + 0.16 * (lvl - 1), cy = -1.4;
  p.box('mech_dark', x, y, 0.75, 0.4 + 0.03 * lvl, 0.44 + 0.03 * lvl, L);
  p.box('mech_blue', x, y + 0.1, 0.75 + L / 2, 0.3, 0.2, 0.12);
  p.box('metal', x, cy - 0.07, 0.75 + L / 2 + 0.4 + 0.1 * lvl, 0.16, 0.16, 0.8 + 0.2 * lvl);
  p.box('mech_dark', x, cy - 0.12, 0.75 + L / 2 + 0.84 + 0.3 * lvl, 0.26, 0.26, 0.18);
  p.box('mech_steel', x, y + 0.06, 0.75 - L / 2 - 0.14, 0.3, 0.34, 0.3);
  p.box('mech_hazard', x, y - 0.28, 0.65, 0.2, 0.32, 0.3);
  if (lvl >= 2) p.box('mech_steel', x, y + 0.44 + 0.03 * lvl, 0.7, 0.24, 0.1, L * 0.6);
  if (lvl >= 3) { p.box('screen', x, y + 0.62 + 0.03 * lvl, 0.55, 0.18, 0.1, 0.22); p.box('mech_dark', x, y + 0.53, 0.55, 0.12, 0.12, 0.3); }
  if (lvl >= 4) p.box('mech_light', x, y + 0.05, 0.75, 0.5, 0.3, L * 0.6);
  if (lvl >= 5) { p.box('mech_hazard', x, cy - 0.07, 0.75 + L / 2 + 0.6, 0.24, 0.24, 0.2); p.box('mech_red', x, y + 0.02, 0.75 - L * 0.2, 0.44, 0.12, 0.3); }
}
function stShocker(p, lvl) {
  const x = 1.7, cy = -1.42, len = 0.9 + 0.15 * (lvl - 1);
  p.box('mech_dark', x, cy - 0.3, 0.62, 0.5, 0.58, 0.95);
  p.box('mech_blue', x, cy - 0.24, 1.12, 0.42, 0.46, 0.14);
  for (const s of [-1, 1]) {
    p.box('metal', x + s * (0.16 + 0.02 * lvl), cy - 0.12, 1.2 + len / 2, 0.1, 0.14, len);
    p.box('mech_hazard', x + s * (0.16 + 0.02 * lvl), cy - 0.1, 1.2 + len * 0.5, 0.14, 0.18, 0.12);
  }
  p.box('spark', x, cy - 0.06, 1.24 + len, 0.3, 0.08, 0.1);
  p.box('mech_steel', x, cy - 0.22, 0.08, 0.4, 0.44, 0.3);
  p.box('mech_dark', x, cy - 0.66, 0.5, 0.3, 0.36, 0.5);
  p.box('screen', x, cy - 0.58, 0.74, 0.2, 0.18, 0.06);
  if (lvl >= 2) p.box('mech_hazard', x, cy - 0.3, 0.62, 0.52, 0.12, 0.7);
  if (lvl >= 3) p.box('mech_steel', x, cy + 0.28, 0.62, 0.4, 0.1, 0.8);
  if (lvl >= 4) for (const s of [-1, 1]) p.box('mech_light', x + s * 0.3, cy - 0.18, 0.62, 0.1, 0.4, 0.7);
  if (lvl >= 5) { p.box('mech_hazard', x, cy + 0.38, 0.62, 0.5, 0.1, 0.4); p.box('screen', x, cy + 0.44, 0.62, 0.2, 0.06, 0.2); p.cyl('metal', x, 0.28, 0.18, -2.05, -1.25, 12); }
}
function stSniper(p, lvl) {
  const x = 1.7, cy = -1.36, len = 1.7 + 0.26 * (lvl - 1);
  p.box('mech_dark', x, cy - 0.28, 0.7, 0.42, 0.46, 1.15);
  p.box('mech_steel', x, cy - 0.24, 0.05, 0.36, 0.38, 0.3);
  p.box('metal', x, cy - 0.08, 1.25 + len / 2, 0.14, 0.14, len);
  p.box('mech_dark', x, cy - 0.12, 1.25 + len + 0.06, 0.24, 0.24, 0.22);
  p.box('mech_dark', x, cy + 0.18, 0.72, 0.2, 0.16, 0.9 + 0.1 * lvl);
  p.box('glass', x, cy + 0.24, 0.72 + 0.45 + 0.05 * lvl, 0.16, 0.14, 0.08);
  p.box('screen', x, cy + 0.24, 0.72 - 0.45 - 0.05 * lvl, 0.12, 0.12, 0.06);
  p.box('mech_hazard', x, cy - 0.3, 0.95, 0.2, 0.34, 0.3);
  for (const s of [-1, 1]) p.box('mech_dark', x + s * 0.2, cy - 0.62, 1.0 + 0.1 * lvl, 0.06, 0.42, 0.06);
  p.box('mech_dark', x, cy - 0.8, 1.0 + 0.1 * lvl, 0.46, 0.06, 0.08);
  p.box('metal', x, cy - 0.14, 1.25 + len * 0.35, 0.18, 0.18, 0.2);
  if (lvl >= 2) p.box('mech_light', x, cy - 0.26, 0.7, 0.48, 0.2, 0.9);
  if (lvl >= 3) p.box('mech_hazard', x, cy + 0.36, 0.72, 0.22, 0.08, 0.5);
  if (lvl >= 4) { p.box('mech_blue', x, cy - 0.2, 0.7, 0.5, 0.26, 0.6); p.box('screen', x, cy + 0.24, 0.72 - 0.25, 0.18, 0.1, 0.08); }
  if (lvl >= 5) { p.box('mech_dark', x, cy - 0.1, 1.25 + len * 0.8, 0.26, 0.26, 0.3); p.box('spark', x, cy - 0.03, 1.25 + len + 0.2, 0.1, 0.1, 0.06); }
}
function stTwinGun(p, lvl) {
  const x = 1.7, y = -1.68, L = 0.95 + 0.13 * (lvl - 1), r = 0.13 + 0.012 * lvl, cy = -1.42;
  p.box('mech_dark', x, y, 0.72, 0.86, 0.52 + 0.04 * lvl, L);
  p.box('mech_steel', x, y + 0.06, 0.72 - L / 2 - 0.14, 0.6, 0.42, 0.28);
  p.box('mech_hazard', x, y + 0.08, 0.72 + L / 2 + 0.02, 0.8, 0.36, 0.1);
  for (const s of [-1, 1]) {
    p.box('metal', x + s * 0.22, cy - r, 0.72 + L / 2 + 0.45 + 0.12 * lvl, r * 2, r * 2, 0.8 + 0.24 * lvl);
    p.box('mech_dark', x + s * 0.22, cy - r - 0.04, 0.72 + L / 2 + 0.86 + 0.3 * lvl, r * 2 + 0.14, r * 2 + 0.14, 0.2);
  }
  p.box('mech_dark', x, cy - 0.06, 0.72 + L / 2 + 0.5 + 0.1 * lvl, 0.62, 0.12, 0.14);
  if (lvl >= 2) p.box('mech_steel', x, y + 0.52 + 0.04 * lvl, 0.72, 0.6, 0.1, L * 0.7);
  if (lvl >= 3) { p.box('screen', x, y + 0.64 + 0.04 * lvl, 0.46, 0.22, 0.1, 0.26); p.cyl('metal', x, 0.02, 0.2, -1.98, -1.25, 12); }
  if (lvl >= 4) for (const s of [-1, 1]) p.box('mech_light', x + s * 0.47, y + 0.06, 0.72, 0.1, 0.4, L * 0.62);
  if (lvl >= 5) { p.box('mech_red', x, y - 0.06, 0.72, 0.8, 0.12, L * 0.8); p.box('mech_hazard', x, y + 0.52, 0.72 + L * 0.3, 0.5, 0.1, 0.2); }
}
function stGrenade(p, lvl) {
  const x = 1.7, cy = -1.4, y = -1.7, R = 0.22 + 0.03 * lvl;
  p.box('mech_dark', x, y, 0.7, 0.6, 0.56, 0.95);
  p.box('mech_hazard', x, y + 0.06, 1.2, 0.5, 0.4, 0.1);
  p.cyl('metal', x, 0.62, R, cy - R - 0.1, cy + R - 0.1, 12);
  for (let i = 0; i < 3; i++) { const a = i * 2.094; p.box('mech_hazard', x + Math.cos(a) * R * 0.55, cy + R - 0.22, 0.62 + Math.sin(a) * R * 0.55, 0.14, 0.1, 0.14); }
  p.box('metal', x, cy - 0.1, 1.65 + 0.1 * lvl + 0.36, 0.34, 0.34, 0.72 + 0.2 * lvl);
  p.box('mech_dark', x, cy - 0.14, 2.05 + 0.2 * lvl, 0.44, 0.44, 0.2);
  p.box('mech_steel', x, y + 0.06, 0.1, 0.34, 0.38, 0.28);
  if (lvl >= 2) { p.box('screen', x, y + 0.64, 0.5, 0.22, 0.1, 0.24); p.box('mech_steel', x, y + 0.56, 0.7, 0.5, 0.1, 0.7); }
  if (lvl >= 3) { p.box('mech_light', x, y + 0.04, 0.7, 0.66, 0.34, 0.8); p.box('mech_hazard', x, y - 0.14, 0.7, 0.56, 0.14, 0.6); p.box('spark', x, y + 0.7, 0.5, 0.16, 0.08, 0.16); }
}
const ST_FAMILIES = [
  ['st_rifle', 'Sci-fi rifle', stRifle, ['Short barrel, blue collar', 'Top rail', 'Sight', 'Side armour', 'Long barrel, red band'], 5],
  ['st_shocker', 'Sci-fi shocker', stShocker, ['Twin prongs, short', 'Hazard stripe', 'Top rail', 'Side plates', 'Long prongs, tank pack'], 5],
  ['st_sniper', 'Sniper rifle', stSniper, ['Short barrel, bipod', 'Side armour', 'Top stripe', 'Blue body, rear lens', 'Long barrel, muzzle block'], 5],
  ['st_twingun', '2-barrel gun', stTwinGun, ['Two short barrels', 'Top rail', 'Sight and ammo drum', 'Side plates', 'Long red band'], 5],
  ['st_grenade', 'Grenade launcher', stGrenade, ['Short barrel, three-round drum', 'Sight and rail', 'Armour plates, spark'], 3],
];
for (const [id, name, fn, notes, max] of ST_FAMILIES) for (let lvl = 1; lvl <= max; lvl++) {
  ST_PARTS[`${id}_0${lvl}`] = { group: 'handWeapon', name: `${name} 0${lvl}`, note: notes[lvl - 1], pair: false, build: (p) => fn(p, lvl) };
}
// chassis on tracks Lvl0-3, tank chassis, buggy chassis
const TRACK_NOTES = ['Short tracks, level 0', 'Longer tracks, rear block', 'Top side plates', 'Longest tracks, screen and hazard bar'];
for (let lvl = 0; lvl <= 3; lvl++) ST_PARTS[`st_tracks_${lvl}`] = { group: 'legs', name: `Chassis on tracks Lvl${lvl}`, note: TRACK_NOTES[lvl], mountY: 1.6, build: (p) => stTracks(p, lvl) };
const TANK_DEFS = [
  ['st_carrier_01', 'Tank chassis Carrier Lvl1', 'carrier', 1, 'Carrier hull, light pod', 1.65],
  ['st_carrier_02', 'Tank chassis Carrier Lvl2', 'carrier', 2, 'Carrier hull, twin side screens', 1.65],
  ['st_tank_01', 'Tank chassis Tank Lvl1', 'tank', 1, 'Tank hull with small turret ring', 1.75],
  ['st_tank_02', 'Tank chassis Tank Lvl2', 'tank', 2, 'Taller turret, rear stowage', 1.8],
  ['st_tank_03', 'Tank chassis Tank Lvl3', 'tank', 3, 'Big turret, front lamp and red strip', 1.85],
];
for (const [id, name, kind, lvl, note, mountY] of TANK_DEFS) ST_PARTS[id] = { group: 'legs', name, note, mountY, build: (p) => stTank(p, kind, lvl) };
const BUGGY_DEFS = [
  ['st_buggy_01', 'Buggy chassis Lvl1', false, 1, 'Four wheels, roll bar', 1.55],
  ['st_buggy_02', 'Buggy chassis Lvl2', false, 2, 'Four wheels, side pods', 1.55],
  ['st_buggy_03', 'Buggy chassis Lvl3', false, 3, 'Four wheels, lamp and red strip', 1.55],
  ['st_trike', 'Buggy chassis Trike', true, 1, 'One front wheel, two rear wheels', 1.55],
];
for (const [id, name, trike, lvl, note, mountY] of BUGGY_DEFS) ST_PARTS[id] = { group: 'legs', name, note, mountY, build: (p) => stBuggy(p, trike, lvl) };
