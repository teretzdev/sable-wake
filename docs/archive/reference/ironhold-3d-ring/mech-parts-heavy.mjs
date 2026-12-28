/* Mech Constructor: Heavy Robot part set (Unity asset 44129).
   Pure data like mech-components.mjs: box and cylinder lists only.
   Names from the pack: 3 levels of legs, 5 shoulder variations, cockpit,
   1-barrel Flak (5 levels), 2-barrel Flak (5 levels), guided rocket
   launchers (5 levels), guided rocket missile. */

import { bipedLegs } from './mech-part-helpers.mjs';

// heavy legs use the shared biped shape with all armour add-ons
function heavyBiped(p, o) {
  bipedLegs(p, { toeCap: true, pistons: true, kneePlate: true, skirt: true, ...o });
}

export const HEAVY_PARTS = {
  // 3 levels of legs
  hv_legs_01: {
    group: 'legs', name: 'Heavy legs 01', note: 'Wide biped, pistons and hip skirts', mountY: 3.3, gait: 'biped',
    build: (p) => heavyBiped(p, { stance: 1.3, bulk: 1.32, main: 'mech_steel', accent: 'mech_hazard' }),
  },
  hv_legs_02: {
    group: 'legs', name: 'Heavy legs 02', note: 'Wider, outer shin guards', mountY: 3.3, gait: 'biped',
    build: (p) => {
      const o = { stance: 1.4, bulk: 1.44, main: 'mech_frame', accent: 'mech_hazard' };
      heavyBiped(p, o);
      for (const s of [-1, 1]) {
        p.box('mech_light', s * (o.stance + 0.72 * o.bulk), 0.95, 0.05, 0.26, 0.95, 1.05);
        p.box('mech_dark', s * (o.stance + 0.86 * o.bulk), 1.2, 0.1, 0.1, 0.5, 0.6);
      }
    },
  },
  hv_legs_03: {
    group: 'legs', name: 'Heavy legs 03', note: 'Widest, rear stacks and knee lamps', mountY: 3.3, gait: 'biped',
    build: (p) => {
      const o = { stance: 1.5, bulk: 1.56, main: 'mech_steel', accent: 'mech_red' };
      heavyBiped(p, o);
      for (const s of [-1, 1]) {
        const lx = s * o.stance;
        p.box('mech_light', lx * 1.44, 0.95, 0.05, 0.26, 1.0, 1.1);
        p.cyl('metal_dark', lx, -0.95 * o.bulk, 0.14, 1.0, 2.3, 12);
        p.box('mech_hazard', lx, 2.3, -0.95 * o.bulk, 0.34, 0.12, 0.34);
        p.box('screen', lx, 2.02, 0.62 * o.bulk, 0.24, 0.1, 0.08);
        p.box('mech_red', lx, 2.6, -0.6 * o.bulk, 0.7 * o.bulk, 0.16, 0.2);
      }
    },
  },

  // cockpit
  hv_cockpit: {
    group: 'torso', name: 'Heavy cockpit', note: 'Tall armoured cockpit, brow visor and vents', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.9, 0.55, 1.5);
      p.box('mech_frame', 0, 0.55, 0, 3.05, 0.14, 1.6);
      p.box('mech_steel', 0, 0.69, 0, 3.2, 1.85, 2.0);
      p.box('mech_light', 0, 0.69, 1.0, 2.6, 0.75, 0.16);
      p.box('mech_dark', 0, 1.5, 1.02, 2.5, 0.6, 0.16);
      p.box('glass', 0, 1.58, 1.1, 2.0, 0.3, 0.1);
      p.box('mech_light', 0, 2.16, 1.02, 2.9, 0.4, 0.26);
      p.box('mech_hazard', 0, 2.56, 0.6, 1.8, 0.16, 1.0);
      for (const s of [-1, 1]) {
        p.box('mech_dark', s * 1.05, 0.95, 1.09, 0.62, 0.42, 0.06);
        for (const y of [1.0, 1.14, 1.28]) p.box('mech_hazard', s * 1.05, y, 1.12, 0.5, 0.06, 0.04);
        p.box('mech_steel', s * 1.68, 0.75, 0, 0.26, 1.6, 1.7);
        p.box('mech_dark', s * 1.06, 2.72, -0.3, 0.14, 0.8, 0.14);
        p.box('spark', s * 1.06, 3.52, -0.3, 0.16, 0.12, 0.16);
      }
      p.box('mech_dark', 0, 2.54, -0.1, 1.4, 0.25, 1.4);
      p.box('mech_steel', 0, 2.79, -0.15, 1.0, 0.28, 1.0);
      p.box('screen', 0, 2.92, 0.32, 0.6, 0.12, 0.06);
      p.box('mech_dark', 0, 0.69, -1.06, 2.7, 1.7, 0.3);
    },
  },

  // 5 shoulder variations
  hv_shoulder_01: {
    group: 'shoulders', name: 'Heavy shoulder 01', note: 'Slab pauldron with hazard bands', pair: true,
    build: (p) => {
      p.box('mech_steel', 2.25, 1.05, 0, 1.4, 1.15, 1.9);
      p.box('mech_light', 2.25, 2.2, 0, 1.55, 0.32, 2.05);
      p.box('mech_hazard', 2.25, 2.0, 0.96, 1.1, 0.2, 0.1);
      p.box('mech_hazard', 2.25, 2.0, -0.96, 1.1, 0.2, 0.1);
      p.box('mech_dark', 2.98, 1.35, 0.4, 0.12, 0.55, 0.9);
      p.box('mech_blue', 2.25, 1.15, 0.96, 0.7, 0.24, 0.08);
    },
  },
  hv_shoulder_02: {
    group: 'shoulders', name: 'Heavy shoulder 02', note: 'Domed shoulder with vent slots', pair: true,
    build: (p) => {
      p.box('mech_dark', 2.2, 1.0, 0, 1.35, 0.24, 1.8);
      p.box('mech_steel', 2.2, 1.24, 0, 1.45, 0.6, 1.9);
      p.box('mech_light', 2.2, 1.84, 0, 1.15, 0.5, 1.55);
      p.box('mech_hazard', 2.2, 2.34, 0, 0.8, 0.22, 1.1);
      for (const y of [1.36, 1.54, 1.72]) p.box('mech_hazard', 2.2, y, 0.93, 0.9, 0.08, 0.06);
      p.box('mech_dark', 2.94, 1.44, -0.3, 0.1, 0.5, 0.9);
    },
  },
  hv_shoulder_03: {
    group: 'shoulders', name: 'Heavy shoulder 03', note: 'Twin-fin shoulder with red crest', pair: true,
    build: (p) => {
      p.box('mech_frame', 2.2, 1.1, 0, 1.25, 0.7, 1.7);
      p.box('mech_steel', 2.2, 1.8, 0.1, 1.1, 0.48, 1.35);
      p.box('mech_red', 2.2, 2.28, -0.1, 0.8, 0.3, 0.9);
      for (const dz of [-0.5, 0.5]) p.box('mech_steel', 2.2, 2.58, dz - 0.1, 0.3, 0.62, 0.44);
      p.box('mech_dark', 2.86, 1.4, 0.5, 0.12, 0.45, 0.7);
      p.box('mech_hazard', 2.2, 1.34, 0.87, 0.8, 0.18, 0.08);
    },
  },
  hv_shoulder_04: {
    group: 'shoulders', name: 'Heavy shoulder 04', note: 'Missile-box shoulder, six tubes', pair: true,
    build: (p) => {
      p.box('mech_dark', 2.35, 1.1, 0, 1.2, 1.35, 1.75);
      p.box('mech_steel', 2.35, 1.2, 0.88, 1.1, 1.15, 0.08);
      p.box('mech_hazard', 2.35, 2.45, 0, 1.1, 0.16, 1.5);
      for (const dx of [-0.34, 0, 0.34]) for (const y of [1.34, 1.66, 1.98]) {
        p.box('mech_hazard', 2.35 + dx, y, 0.92, 0.26, 0.26, 0.06);
        p.box('mech_dark', 2.35 + dx, y + 0.06, 0.95, 0.14, 0.14, 0.06);
      }
      p.box('mech_dark', 2.35, 1.1, -0.92, 0.85, 0.7, 0.14);
      p.box('mech_red', 2.35, 1.16, 0.9, 0.5, 0.14, 0.06);
    },
  },
  hv_shoulder_05: {
    group: 'shoulders', name: 'Heavy shoulder 05', note: 'Spiked shoulder with guard rail', pair: true,
    build: (p) => {
      p.box('mech_steel', 2.2, 1.05, 0, 1.3, 0.95, 1.8);
      p.box('mech_dark', 2.28, 2.0, 0, 1.1, 0.55, 1.45);
      p.box('mech_hazard', 2.2, 2.55, 0, 0.7, 0.2, 0.95);
      p.box('metal_dark', 1.62, 2.4, 0, 0.1, 0.14, 1.6);
      for (const dz of [-0.6, 0, 0.6]) p.box('metal_dark', 1.62, 2.0, dz, 0.1, 0.46, 0.1);
      for (const [dx, dz] of [[0.62, 0.4], [0.5, -0.45], [0.1, 0.55]]) {
        p.box('mech_hazard', 2.2 + dx, 2.3, dz, 0.34, 0.3, 0.3);
        p.box('metal', 2.2 + dx + 0.12, 2.46, dz, 0.22, 0.26, 0.22);
      }
    },
  },

  // guided rocket missile
  hv_missile: {
    group: 'shoulderWeapon', name: 'Guided rocket missile', note: 'Big guided missile on a shoulder rail', pair: false,
    build: (p) => {
      p.box('mech_dark', 2.3, 1.55, 0.3, 0.7, 0.4, 1.2);
      p.box('mech_steel', 2.3, 1.9, 0.0, 0.55, 0.4, 0.9);
      p.box('metal', 2.3, 2.3, 0.9, 0.5, 0.5, 2.5);
      p.box('mech_light', 2.3, 2.26, 1.8, 0.56, 0.56, 0.2);
      p.box('mech_red', 2.3, 2.34, 2.28, 0.44, 0.44, 0.4);
      p.box('mech_dark', 2.3, 2.38, 2.58, 0.28, 0.28, 0.18);
      p.box('screen', 2.3, 2.42, 2.68, 0.12, 0.12, 0.06);
      for (const s of [-1, 1]) p.box('mech_hazard', 2.3 + s * 0.36, 2.44, 0.2, 0.08, 0.4, 0.7);
      p.box('mech_hazard', 2.3, 2.8, 0.2, 0.86, 0.08, 0.7);
      p.box('mech_hazard', 2.3, 2.22, 0.2, 0.86, 0.08, 0.7);
      p.box('metal_dark', 2.3, 2.34, -0.4, 0.18, 0.18, 0.26);
      p.box('spark', 2.3, 2.38, -0.56, 0.1, 0.1, 0.08);
    },
  },
};

// 1-barrel Flak and 2-barrel Flak, levels 1 to 5
function heavyFlak(p, lvl, barrels) {
  const x = 1.75, y = -1.86, w = 0.66 + 0.06 * (lvl - 1), h = 0.64 + 0.05 * (lvl - 1), L = 1.05 + 0.14 * (lvl - 1);
  const r = 0.15 + 0.014 * lvl, cy = -1.46, bz0 = 0.8 + L / 2, len = 0.95 + 0.16 * lvl;
  const bw = w + (barrels - 1) * 0.3;
  p.box('mech_dark', x, y, 0.8, bw, h, L);                                  // breech
  p.box('mech_steel', x, y + 0.08, 0.8 - L / 2 - 0.16, bw * 0.78, h * 0.78, 0.32); // rear block
  p.box('mech_hazard', x, y + 0.09, bz0 + 0.05, bw * 0.88, h * 0.72, 0.1);  // front plate
  const offs = barrels === 1 ? [0] : [-0.16, 0.16];
  for (const o of offs) {
    p.box('metal', x + o, cy - r, bz0 + len / 2, r * 2, r * 2, len);        // barrel
    p.box('mech_dark', x + o, cy - r - 0.05, bz0 + len + 0.1, r * 2 + 0.16, r * 2 + 0.16, 0.22); // muzzle
    p.box('mech_dark', x + o, cy - r - 0.16, bz0 + len * 0.55, 0.14, 0.14, len * 0.7); // recoil slide
  }
  if (barrels === 2) p.box('mech_dark', x, cy - 0.06, bz0 + len * 0.42, 0.2, 0.2, 0.16);
  if (lvl >= 2) { p.box('mech_steel', x, y + h, 0.8, bw * 0.7, 0.14, L * 0.7); p.box('mech_hazard', x, y + h, 0.8 + L * 0.4, bw * 0.74, 0.12, 0.14); }
  if (lvl >= 3) for (const s of [-1, 1]) p.box('mech_light', x + s * (bw / 2 + 0.05), y + 0.06, 0.8, 0.1, h * 0.62, L * 0.6);
  if (lvl >= 4) { p.box('screen', x, y + h + 0.24, 0.42, 0.26, 0.1, 0.3); p.cyl('metal', x, -0.12, 0.24, -1.95, -1.2, 12); }
  if (lvl >= 5) { p.box('mech_red', x, y + h + 0.14, 0.8 - L * 0.3, bw * 0.8, 0.12, 0.4); p.box('mech_hazard', x, y - 0.16, 0.8, bw * 0.8, 0.16, L * 0.8); }
}

const FLAK1_NOTES = ['One barrel, short', 'Top shield', 'Side plates', 'Sight and ammo drum', 'Red top block, belly rail'];
const FLAK2_NOTES = ['Two barrels, short', 'Top shield', 'Side plates', 'Sight and ammo drum', 'Red top block, belly rail'];
for (let lvl = 1; lvl <= 5; lvl++) {
  HEAVY_PARTS[`hv_flak1_0${lvl}`] = { group: 'handWeapon', name: `1-barrel Flak 0${lvl}`, note: FLAK1_NOTES[lvl - 1], pair: false, build: (p) => heavyFlak(p, lvl, 1) };
  HEAVY_PARTS[`hv_flak2_0${lvl}`] = { group: 'handWeapon', name: `2-barrel Flak 0${lvl}`, note: FLAK2_NOTES[lvl - 1], pair: false, build: (p) => { heavyFlak(p, lvl, 2); if (lvl === 5) p.muzzle(1.75, -1.445, 3.565); } };
}

// guided rocket launchers, levels 1 to 5, on the shoulder mount
function heavyRockets(p, lvl) {
  const cols = lvl === 1 ? 2 : lvl === 3 ? 2 : 3, rows = lvl >= 3 ? 2 : 1;
  const step = 0.32, tw = 0.25, len = 1.35 + 0.16 * (lvl - 1), cy = 2.45, cx = 2.4, cz = 0.3;
  const cw = cols * step + 0.14, ch = rows * step + 0.14;
  p.box('mech_steel', cx, cy - ch / 2, cz, cw, ch, len);                 // pod shell
  p.box('mech_dark', cx, cy - ch / 2 - 0.05, cz + len / 2 + 0.03, cw + 0.08, ch + 0.1, 0.1);
  for (let r = 0; r < rows; r++) for (let c = 0; c < cols; c++) {
    const x = cx + (c - (cols - 1) / 2) * step, y = cy + (r - (rows - 1) / 2) * step - tw / 2;
    p.box('mech_hazard', x, y, cz + len / 2 + 0.09, tw, tw, 0.05);
    p.box('mech_dark', x, y + tw * 0.22, cz + len / 2 + 0.12, tw * 0.56, tw * 0.56, 0.05);
    p.box('mech_red', x, y + tw * 0.36, cz + len / 2 + 0.15, tw * 0.28, tw * 0.28, 0.05);
  }
  p.box('mech_dark', cx, cy - ch * 0.4, cz - len / 2 - 0.12, cw * 0.7, ch * 0.62, 0.24); // rear mount
  p.box('mech_steel', cx, 1.7, cz - 0.1, cw * 0.66, 0.8, 0.9);           // bracket down to shoulder
  p.box('mech_dark', cx, 1.5, cz - 0.1, cw * 0.5, 0.3, 1.0);
  if (lvl >= 2) p.box('mech_hazard', cx, cy + ch / 2 + 0.03, cz, cw * 0.76, 0.12, len * 0.7);
  if (lvl >= 3) p.box('screen', cx - cw / 2 - 0.12, cy + ch / 2 + 0.16, cz + len * 0.2, 0.3, 0.14, 0.4);
  if (lvl >= 4) p.box('mech_light', cx + cw / 2 + 0.05, cy - ch * 0.32, cz, 0.1, ch * 0.7, len * 0.72);
  if (lvl >= 5) { p.box('mech_light', cx - cw / 2 - 0.05, cy - ch * 0.32, cz, 0.1, ch * 0.7, len * 0.72); p.box('mech_red', cx, cy + ch / 2 + 0.15, cz - len * 0.3, cw * 0.6, 0.14, 0.34); }
}
const HROCKET_NOTES = ['Two tubes, one row', 'Three tubes, one row', 'Two rows of two, sight', 'Two rows of three, side armour', 'Two rows of three, both sides, red top'];
for (let lvl = 1; lvl <= 5; lvl++) {
  HEAVY_PARTS[`hv_rockets_0${lvl}`] = { group: 'shoulderWeapon', name: `Guided rocket launcher 0${lvl}`, note: HROCKET_NOTES[lvl - 1], pair: false, build: (p) => { heavyRockets(p, lvl); if (lvl === 3) p.muzzle(2.4, 2.45, 1.31); } };
}
