/* Modular mech component kit for the IRONHOLD MECHA DEPOT levels.
   A series of parts to assemble mech variants from (legs, torso / cockpit,
   shoulders, arms, backpacks, shoulder weapons, hand weapons, shields, extras),
   in the style of the Mech Constructor packs.

   No three.js and no Node here on purpose: plain box and cylinder lists that
   either the GLB builder or a browser preview can wrap.

   Frames:
   - legs: origin on the ground under the mech, feet at y = 0, facing +z.
     `mountY` is the top of the leg mount collar (where the torso sits).
   - every other part: torso frame. Origin at the hip mount seam, +y up,
     +z front. The assembler lifts these parts by legs.mountY.
   - pair parts are built for the right side (+x); the assembler adds the
     mirrored left side. Single side parts take `side` (-1 shields, +1 weapons). */

import { PART_MUZZLES, PART_SOCKETS } from './mech-muzzles.mjs';
export { PART_MUZZLES, PART_SOCKETS };
import { bipedLegs } from './mech-part-helpers.mjs';
import { HEAVY_PARTS } from './mech-parts-heavy.mjs';
import { ST_PARTS as SPIDERS_TANKS_PARTS } from './mech-parts-spiders-tanks.mjs';
import { HU_PARTS as HUMANOID_PARTS } from './mech-parts-humanoid.mjs';
import { GLAD_PARTS } from './mech-parts-gladiator.mjs';
import { HERO_PARTS } from './mech-parts-heroes.mjs';
import { SIMIAN_PARTS } from './mech-parts-simian.mjs';
import { RUNNER_PARTS } from './mech-parts-runners.mjs';
import { SANDPIPER_PARTS } from './mech-parts-sandpiper.mjs';
import { HEXAPOD_PARTS } from './mech-parts-hexapod.mjs';
import { SPEEDWALKER_PARTS } from './mech-parts-speedwalkers.mjs';
import { LEGENDARY_PARTS } from './mech-parts-legendary.mjs';

export const MAT_COLORS = {
  mech_light: '#b7c2cc', mech_steel: '#717d89', mech_frame: '#49535e', mech_dark: '#252c33',
  mech_hazard: '#cfa12a', mech_red: '#8e3b3b', mech_blue: '#3f6f8f',
  metal: '#58636f', metal_dark: '#2c343c',
  screen: '#2ac7ff', spark: '#bfeaff', glass: '#9fd9e8',
};
// materials that glow (shown as emissive in the kit page)
export const EMISSIVE_MATS = { screen: '#2ac7ff', spark: '#bfeaff' };
export const GLASS_MATS = new Set(['glass']);
// attack kinds a legendary skill can use (melee, gun, rocket, flame, beam, nova, barrier)
export const SKILL_KINDS = new Set(['melee', 'gun', 'rocket', 'flame', 'beam', 'nova', 'barrier']);
// muzzle keys a skill can fire from
export const SKILL_SLOTS = new Set(['hand', 'shoulder', 'arms', 'legs', 'shoulders', 'back', 'torso', 'shield', 'extra']);

export const KIT_GROUPS = [
  { id: 'legs', label: 'Legs' },
  { id: 'torso', label: 'Torso / cockpit' },
  { id: 'shoulders', label: 'Shoulders' },
  { id: 'arms', label: 'Arms' },
  { id: 'back', label: 'Backpacks' },
  { id: 'shoulderWeapon', label: 'Shoulder weapons' },
  { id: 'handWeapon', label: 'Hand weapons' },
  { id: 'shield', label: 'Shields' },
  { id: 'extra', label: 'Extras' },
];

class PartBuilder {
  constructor(side = 1) { this.side = side; this.boxes = []; this.cyls = []; this.muzzles = []; this.sockets = []; this._spin = null; this._bone = null; }
  box(mat, x, y, z, w, h, d, yaw = 0) {
    this.boxes.push({ mat, x: x * this.side, y, z, w, h, d, yaw: yaw * this.side, spin: this._spin, bone: this._bone });
  }
  // explicit fire/swing point in build coordinates (x is mirrored by side, like box).
  // delay (seconds) staggers multi-muzzle weapons; the range reads it per point.
  muzzle(x, y, z, delay = 0) { this.muzzles.push({ x: x * this.side, y, z, delay }); }
  // named anchor point (grip, shield mount, exhaust, foot, ...) in build coordinates
  socket(name, x, y, z) { this.sockets.push({ name, x: x * this.side, y, z }); }
  cyl(mat, x, z, r, y0, y1, segs = 16) {
    this.cyls.push({ mat, x: x * this.side, z, r, y0, y1, segs, bone: this._bone });
  }
  // boxes and cylinders added after this call move with one rig bone (plain data, no three.js)
  bone(name) { this._bone = name; }
  // boxes added after this call turn around the pivot (build coordinates, before side mirror)
  spin(x, y, z, axis = 'z') { this._spin = { x: x * this.side, y, z, axis }; }
  unspin() { this._spin = null; }
}

// ------------------------------------------------------------- kit parts ---
export const KIT = {
  // ===== LEGS =====
  legs_scout: {
    group: 'legs', name: 'Scout legs', note: 'Light biped, 0.9 splay', mountY: 3.3, gait: 'biped',
    build: (p) => bipedLegs(p, { stance: 0.88, bulk: 0.9, main: 'mech_light', accent: 'mech_blue', vents: true }),
  },
  legs_assault: {
    group: 'legs', name: 'Assault legs', note: 'Medium biped with knee plates', mountY: 3.3, gait: 'biped',
    build: (p) => bipedLegs(p, { stance: 1.02, bulk: 1.06, main: 'mech_steel', accent: 'mech_hazard', toeCap: true, kneePlate: true, vents: true }),
  },
  legs_heavy: {
    group: 'legs', name: 'Heavy legs', note: 'Wide biped, pistons, hip skirts', mountY: 3.3, gait: 'biped',
    build: (p) => bipedLegs(p, { stance: 1.3, bulk: 1.28, main: 'mech_steel', accent: 'mech_hazard', toeCap: true, pistons: true, kneePlate: true, skirt: true }),
  },
  legs_spider: {
    group: 'legs', name: 'Spider chassis', note: 'Four splayed legs on a hub', mountY: 2.2,
    build: (p) => {
      for (const sx of [-1, 1]) for (const sz of [-1, 1]) {
        const yaw = Math.atan2(sz, sx);
        const ux = sx * 1.15, uz = sz * 1.0;
        p.box('mech_dark', ux, 1.2, uz, 2.1, 0.42, 0.5, yaw);
        p.box('mech_frame', sx * 1.9, 1.0, sz * 1.68, 0.72, 0.55, 0.72);
        p.box('mech_hazard', sx * 1.9, 1.42, sz * 1.68, 0.44, 0.14, 0.44);
        p.box('mech_steel', sx * 2.15, 0.35, sz * 1.9, 0.46, 1.05, 0.5);
        p.box('mech_dark', sx * 2.15, 0, sz * 1.9, 0.9, 0.35, 0.95, yaw);
        p.box('mech_hazard', sx * 2.45, 0.12, sz * 2.16, 0.3, 0.2, 0.3, yaw);
      }
      p.box('mech_dark', 0, 0.4, 0, 1.25, 0.85, 1.25);
      p.box('mech_steel', 0, 1.2, 0, 1.85, 0.72, 1.85);
      p.box('mech_frame', 0, 1.9, 0, 2.25, 0.3, 2.25);
    },
  },
  legs_tracked: {
    group: 'legs', name: 'Tracked chassis', note: 'Two track pods and a hull', mountY: 2.0,
    build: (p) => {
      for (const s of [-1, 1]) {
        const x = s * 1.15;
        p.box('mech_dark', x, 0, 0, 0.9, 1.15, 3.9);
        p.box('mech_steel', x, 1.15, 0, 1.0, 0.2, 3.3);
        p.box('mech_hazard', x, 1.0, 0, 0.94, 0.09, 3.95);
        p.box('mech_frame', x, 0, 1.98, 0.94, 0.9, 0.18);
        p.box('mech_frame', x, 0, -1.98, 0.94, 0.9, 0.18);
        for (const z of [-1.35, -0.45, 0.45, 1.35]) p.box('metal', s * 1.62, 0.16, z, 0.08, 0.82, 0.68);
      }
      p.box('mech_steel', 0, 0.5, 0, 1.85, 0.8, 2.7);
      p.box('mech_hazard', 0, 0.5, 1.36, 1.5, 0.5, 0.16);
      p.box('mech_dark', 0, 1.3, -1.0, 1.9, 0.45, 0.6);
      p.box('mech_frame', 0, 1.72, 0, 2.1, 0.28, 1.7);
    },
  },

  // ===== TORSO / COCKPIT =====
  body_vanguard: {
    group: 'torso', name: 'Vanguard body', note: 'Classic chest and sensor head', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.35, 0.12, 1.25);
      p.box('mech_steel', 0, 0.62, 0, 2.65, 1.55, 1.65);
      p.box('mech_dark', 0, 1.28, 0.86, 1.7, 0.5, 0.14);
      p.box('glass', 0, 1.36, 0.94, 0.95, 0.34, 0.1);
      p.box('mech_blue', 0, 1.74, 0.9, 0.72, 0.16, 0.12);
      for (const s of [-1, 1]) p.box('mech_dark', s * 0.78, 1.05, 0.9, 0.34, 0.55, 0.12);
      p.box('mech_steel', 0, 0.62, -0.95, 2.0, 1.35, 0.3);
      for (const s of [-1, 1]) p.box('mech_blue', s * 0.65, 1.95, -0.95, 0.28, 0.22, 0.34);
      // sensor head
      p.box('mech_dark', 0, 1.95, 0.02, 0.55, 0.22, 0.55);
      p.box('mech_steel', 0, 2.05, 0.05, 0.88, 0.55, 0.86);
      p.box('screen', 0, 2.3, 0.48, 0.55, 0.18, 0.08);
      p.box('mech_dark', 0.35, 2.1, -0.1, 0.14, 0.4, 0.5);
    },
  },
  body_bulwark: {
    group: 'torso', name: 'Bulwark body', note: 'Wide chest, armoured cupola', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.45, 0.12, 1.3);
      p.box('mech_light', 0, 0.62, 0, 3.05, 1.7, 1.75);
      p.box('mech_light', 0, 0.55, 0.88, 2.3, 1.15, 0.22);
      p.box('mech_hazard', 0, 0.78, 1.11, 1.3, 0.16, 0.06);
      for (const s of [-1, 1]) {
        p.box('mech_light', s * 1.52, 0.55, 0.1, 0.32, 1.5, 1.55);
        p.box('mech_dark', s * 1.7, 1.0, 0.1, 0.08, 0.3, 0.9);
      }
      p.box('glass', 0, 1.55, 0.98, 0.7, 0.16, 0.08);
      // cupola dome
      p.box('mech_dark', 0, 1.9, 0, 1.35, 0.22, 1.25);
      p.box('mech_steel', 0, 2.12, 0, 1.15, 0.2, 1.05);
      p.box('mech_light', 0, 2.32, 0, 0.85, 0.2, 0.8);
      p.box('screen', 0, 2.52, 0.3, 0.5, 0.08, 0.08);
      p.box('mech_steel', 0, 0.62, -0.98, 2.4, 1.5, 0.3);
    },
  },
  body_centurion: {
    group: 'torso', name: 'Centurion body', note: 'Samurai yoke plates and horned helm', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.35, 0.12, 1.25);
      p.box('mech_frame', 0, 0.62, 0, 2.6, 1.5, 1.6);
      p.box('mech_light', 0, 0.62, -0.98, 2.0, 1.4, 0.28);
      for (const s of [-1, 1]) {
        // angled yoke plates and skirt plates
        p.box('mech_light', s * 1.25, 1.55, 0.1, 1.5, 0.22, 1.4, -s * 0.28);
        p.box('mech_light', s * 0.68, 0.28, 0.94, 0.62, 0.95, 0.2, -s * 0.1);
        p.box('mech_red', s * 0.68, 0.33, 1.06, 0.5, 0.14, 0.06, -s * 0.1);
      }
      p.box('mech_red', 0, 0.7, 0.83, 1.9, 0.18, 0.1);
      // neck, helm, visor, horns
      p.box('mech_dark', 0, 1.92, 0.02, 0.55, 0.22, 0.55);
      p.box('mech_frame', 0, 2.02, 0.05, 0.95, 0.62, 0.9);
      p.box('mech_light', 0, 2.55, 0.0, 0.7, 0.12, 0.62);
      p.box('screen', 0, 2.22, 0.5, 0.6, 0.14, 0.08);
      for (const s of [-1, 1]) p.box('mech_hazard', s * 0.42, 2.42, 0.35, 0.14, 0.42, 0.42, -s * 0.35);
    },
  },
  body_turret: {
    group: 'torso', name: 'Turret body', note: 'Low drum cupola with glass band', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.45, 1.6);
      p.cyl('mech_dark', 0, 0, 1.46, 0.42, 0.62, 20);
      p.cyl('mech_steel', 0, 0, 1.35, 0.62, 1.52, 20);
      p.cyl('mech_frame', 0, 0, 1.38, 1.52, 1.6, 20);
      p.box('mech_dark', 0, 1.6, 0, 1.75, 0.35, 1.55);
      p.box('glass', 0, 1.12, 1.33, 1.3, 0.22, 0.12);
      for (const s of [-1, 1]) p.box('glass', s * 1.28, 1.12, 0, 0.12, 0.22, 0.9);
      p.box('mech_dark', 0, 1.55, 0.78, 0.8, 0.3, 0.4);
      p.box('mech_hazard', 0, 1.95, 0.2, 0.7, 0.14, 0.6);
      p.box('mech_steel', 0, 1.7, -0.85, 1.2, 0.3, 0.2);
    },
  },
  body_frame: {
    group: 'torso', name: 'Open frame', note: 'Prototype: ribs, exposed reactor', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.35, 0.12, 1.25);
      p.box('mech_dark', 0, 0.62, -0.35, 0.7, 1.5, 0.7);
      for (const y of [0.7, 1.15, 1.6]) for (const s of [-1, 1]) p.box('mech_frame', s * 0.95, y, -0.05, 0.22, 0.24, 1.5);
      p.box('mech_light', 1.25, 0.65, 0.55, 1.0, 1.35, 0.2);
      p.box('mech_frame', 1.25, 0.65, -0.55, 0.9, 1.3, 0.18);
      // exposed reactor core and loose cables on the open side
      p.box('mech_dark', 0, 0.75, 0.05, 1.0, 1.25, 0.9);
      p.box('screen', 0, 0.95, 0.4, 0.58, 0.58, 0.24);
      p.box('spark', 0, 1.13, 0.58, 0.22, 0.22, 0.12);
      for (const s of [-1, 1]) p.box('mech_dark', s * 0.78, 0.45, 0.35, 0.16, 0.95, 0.16, s * 0.2);
      p.box('mech_hazard', -1.2, 0.62, 0.62, 0.24, 0.2, 0.24);
      // incomplete head
      p.box('mech_dark', 0, 1.9, 0.0, 0.95, 0.3, 0.9);
      p.box('mech_light', 0.3, 2.18, 0.05, 0.48, 0.45, 0.85);
      p.box('screen', 0.3, 2.36, 0.46, 0.3, 0.14, 0.08);
      p.box('mech_frame', -0.3, 2.15, 0.0, 0.16, 0.3, 0.16);
    },
  },

  // ===== SHOULDERS (pair) =====
  shoulder_plate: {
    group: 'shoulders', name: 'Plate pauldron', note: 'Big box pauldron with top strip', pair: true,
    build: (p) => {
      p.box('mech_light', 1.95, 1.3, 0, 1.1, 0.8, 1.45);
      p.box('mech_steel', 1.95, 1.05, 0, 0.9, 0.25, 1.2);
      p.box('mech_hazard', 1.85, 2.02, 0, 0.8, 0.16, 1.2);
      p.box('mech_dark', 2.5, 1.5, 0.2, 0.12, 0.42, 0.62);
      p.box('mech_dark', 1.95, 1.5, 0.74, 0.5, 0.28, 0.08);
    },
  },
  shoulder_dome: {
    group: 'shoulders', name: 'Dome pauldron', note: 'Three stepped plates', pair: true,
    build: (p) => {
      p.box('mech_dark', 2.05, 1.08, 0, 1.05, 0.18, 1.4);
      p.box('mech_light', 2.0, 1.26, 0, 1.2, 0.5, 1.55);
      p.box('mech_light', 2.0, 1.76, 0, 0.95, 0.42, 1.3);
      p.box('mech_hazard', 2.0, 2.18, 0, 0.65, 0.24, 1.0);
      p.box('mech_dark', 2.62, 1.45, 0, 0.08, 0.3, 0.9);
    },
  },
  shoulder_rake: {
    group: 'shoulders', name: 'Rake pauldron', note: 'Swept fins and a forward spike', pair: true,
    build: (p) => {
      p.box('mech_frame', 1.95, 1.3, -0.1, 1.0, 0.5, 1.3);
      p.box('mech_light', 1.95, 1.8, 0.2, 0.85, 0.4, 0.9);
      p.box('mech_hazard', 1.95, 2.2, -0.05, 0.62, 0.25, 0.6);
      p.box('mech_hazard', 1.95, 2.45, -0.25, 0.4, 0.2, 0.35);
      p.box('mech_dark', 2.2, 1.45, 0.85, 0.22, 0.22, 0.7);
      p.box('mech_dark', 1.55, 1.42, -0.85, 0.3, 0.5, 0.35);
    },
  },
  shoulder_pod: {
    group: 'shoulders', name: 'Missile pod pauldron', note: 'Six-tube pod in place of armour', pair: true,
    build: (p) => {
      p.box('mech_dark', 2.05, 1.2, 0, 1.05, 1.05, 1.5);
      p.box('mech_steel', 2.05, 1.25, 0.76, 0.95, 0.95, 0.08);
      p.box('mech_hazard', 2.05, 2.25, 0, 0.9, 0.14, 1.2);
      for (const dx of [-0.3, 0, 0.3]) for (const y of [1.42, 1.88]) {
        p.box('mech_hazard', 2.05 + dx, y, 0.8, 0.24, 0.24, 0.06);
        p.box('mech_dark', 2.05 + dx, y + 0.05, 0.83, 0.13, 0.13, 0.06);
      }
      p.box('mech_dark', 2.05, 1.2, -0.8, 0.75, 0.6, 0.12);
    },
  },

  // ===== ARMS (pair) =====
  arm_basic: {
    group: 'arms', name: 'Basic arm', note: 'Standard arm and fist', pair: true,
    build: (p) => {
      p.box('mech_light', 1.7, 0.9, 0, 0.85, 0.75, 1.15);
      p.box('mech_dark', 1.7, 0.55, 0, 0.6, 0.4, 0.7);
      p.box('mech_light', 1.7, 0.15, 0, 0.7, 0.5, 0.85);
      p.box('mech_dark', 1.7, -0.2, 0, 0.68, 0.36, 0.78);
      p.box('mech_steel', 1.7, -1.3, 0.05, 0.68, 1.1, 0.85);
      p.box('mech_blue', 1.7, -1.45, 0.05, 0.74, 0.16, 0.9);
      p.box('mech_dark', 1.7, -1.9, 0.1, 0.6, 0.45, 0.72);
    },
  },
  arm_heavy: {
    group: 'arms', name: 'Heavy arm', note: 'Thick forearm, piston, knuckle bar', pair: true,
    build: (p) => {
      p.box('mech_steel', 1.75, 0.85, 0, 1.05, 0.85, 1.3);
      p.box('mech_dark', 1.75, 0.45, 0.1, 0.7, 0.45, 0.8);
      p.box('mech_dark', 1.75, -0.25, 0, 0.85, 0.42, 0.95);
      p.box('mech_hazard', 1.75, 0.28, 0.0, 0.9, 0.14, 1.0);
      p.box('mech_steel', 1.75, -1.4, 0.06, 0.92, 1.15, 1.05);
      p.box('mech_hazard', 1.75, -1.5, 0.55, 1.0, 0.35, 0.25);
      p.cyl('metal', 1.75, -0.5, 0.12, -1.2, 0.2, 10);
      p.box('mech_dark', 1.75, -2.05, 0.1, 0.8, 0.5, 0.9);
    },
  },
  arm_claw: {
    group: 'arms', name: 'Claw arm', note: 'Three-finger gripper', pair: true,
    build: (p) => {
      p.box('mech_frame', 1.7, 0.9, 0, 0.85, 0.75, 1.15);
      p.box('mech_dark', 1.7, 0.55, 0, 0.6, 0.4, 0.7);
      p.box('mech_frame', 1.7, 0.15, 0, 0.72, 0.5, 0.85);
      p.box('mech_dark', 1.7, -0.2, 0, 0.68, 0.36, 0.78);
      p.box('mech_steel', 1.7, -1.15, 0.0, 0.78, 0.95, 0.9);
      p.box('mech_dark', 1.7, -1.35, 0.0, 0.86, 0.25, 0.98);
      for (const s of [-1, 1]) {
        p.box('mech_hazard', 1.7 + s * 0.3, -1.45, 0.62, 0.2, 0.28, 1.05, s * 0.28);
        p.box('metal', 1.7 + s * 0.43, -1.5, 1.18, 0.16, 0.2, 0.3, s * 0.28);
      }
      p.box('mech_hazard', 1.7, -1.6, 0.95, 0.22, 0.3, 0.9);
      p.box('metal', 1.7, -1.65, 1.45, 0.16, 0.2, 0.26);
    },
  },
  arm_drill: {
    group: 'arms', name: 'Drill arm', note: 'Stepped cone drill', pair: true,
    build: (p) => {
      p.box('mech_steel', 1.7, 0.9, 0, 0.85, 0.75, 1.15);
      p.box('mech_dark', 1.7, 0.55, 0, 0.6, 0.4, 0.7);
      p.box('mech_dark', 1.7, -0.2, 0, 0.78, 0.42, 0.9);
      p.box('mech_dark', 1.7, -1.3, 0, 0.92, 0.72, 0.98);
      p.box('mech_hazard', 1.7, -0.98, 0, 0.96, 0.14, 1.0);
      const segs = [[0.64, 0.46], [0.48, 0.88], [0.32, 1.3], [0.18, 1.72]];
      for (let i = 0; i < segs.length; i++) {
        const [w, z] = segs[i];
        p.box('mech_steel', 1.7, -1.35 - w / 2, z, w, w, 0.42);
        if (i < segs.length - 1) p.box('mech_hazard', 1.7, -1.36 - (w + 0.06) / 2, z + 0.22, w + 0.08, w + 0.08, 0.08);
      }
      p.box('metal', 1.7, -1.42, 1.98, 0.12, 0.12, 0.22);
    },
  },

  // ===== BACKPACKS (single) =====
  back_vent: {
    group: 'back', name: 'Vent stacks', note: 'Twin exhaust stacks with hot tips', pair: false,
    build: (p) => {
      p.box('mech_steel', 0, 1.2, -0.98, 1.9, 0.75, 0.35);
      for (const s of [-1, 1]) {
        p.box('mech_dark', s * 0.62, 1.75, -1.05, 0.4, 0.75, 0.55);
        p.box('mech_hazard', s * 0.62, 2.5, -1.05, 0.46, 0.12, 0.6);
        p.box('spark', s * 0.62, 2.62, -1.05, 0.24, 0.06, 0.34);
      }
      for (const y of [1.35, 1.55, 1.75]) p.box('mech_hazard', 0, y, -1.18, 0.6, 0.1, 0.06);
    },
  },
  back_thruster: {
    group: 'back', name: 'Jet thruster', note: 'Jetpack with two nozzles', pair: false,
    build: (p) => {
      p.box('mech_steel', 0, 1.25, -1.05, 1.7, 1.1, 0.55);
      p.box('mech_blue', 0, 2.35, -1.05, 1.3, 0.18, 0.45);
      for (const s of [-1, 1]) {
        p.box('mech_dark', s * 0.5, 0.62, -1.15, 0.5, 0.65, 0.5);
        p.box('screen', s * 0.5, 0.56, -1.15, 0.34, 0.08, 0.34);
        p.box('mech_blue', s * 1.0, 1.5, -1.0, 0.14, 0.7, 0.5, s * 0.3);
      }
    },
  },
  back_reactor: {
    group: 'back', name: 'Reactor core', note: 'Glowing core in a finned housing', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 1.1, -1.0, 1.5, 1.3, 0.5);
      p.box('mech_frame', 0, 2.3, -1.0, 1.4, 0.16, 0.55);
      p.box('mech_frame', 0, 1.02, -1.0, 1.4, 0.16, 0.55);
      for (const s of [-1, 1]) p.box('mech_frame', s * 0.68, 1.15, -1.0, 0.16, 1.3, 0.55);
      p.box('screen', 0, 1.28, -1.28, 0.62, 0.62, 0.1);
      p.box('spark', 0, 1.5, -1.34, 0.22, 0.22, 0.08);
      for (const k of [-1, 0, 1]) p.box('mech_hazard', k * 0.4, 2.46, -1.05, 0.12, 0.22, 0.4);
    },
  },
  back_radar: {
    group: 'back', name: 'Radar mast', note: 'Dish and whip antenna', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 1.35, -1.0, 1.3, 0.5, 0.5);
      p.box('mech_steel', 0, 1.85, -1.0, 0.2, 0.55, 0.2);
      p.box('mech_light', 0, 1.95, -1.32, 0.95, 0.75, 0.1);
      p.box('mech_light', 0, 2.05, -1.42, 0.65, 0.55, 0.1);
      p.box('mech_hazard', 0, 2.15, -1.52, 0.35, 0.35, 0.1);
      p.box('spark', 0, 2.28, -1.58, 0.12, 0.12, 0.06);
      p.box('mech_dark', 0.45, 2.1, -0.95, 0.07, 0.62, 0.07);
      p.box('spark', 0.45, 2.72, -0.95, 0.09, 0.1, 0.09);
    },
  },
  back_ammo: {
    group: 'back', name: 'Ammo drums', note: 'Twin drums and feed chute', pair: false,
    build: (p) => {
      for (const s of [-1, 1]) {
        p.cyl('mech_dark', s * 0.48, -1.18, 0.36, 1.05, 1.75, 14);
        p.cyl('mech_hazard', s * 0.48, -1.18, 0.37, 1.36, 1.48, 14);
      }
      p.box('mech_steel', 0, 1.55, -1.02, 1.9, 0.3, 0.5);
      p.box('mech_dark', 1.1, 1.72, -0.85, 0.3, 0.22, 0.8);
      p.box('mech_dark', 1.45, 1.6, -0.45, 0.26, 0.22, 0.9, -0.2);
      p.box('mech_hazard', 0, 1.2, -1.32, 0.28, 0.14, 0.1);
    },
  },

  // ===== SHOULDER WEAPONS (single, right side) =====
  sw_cannon: {
    group: 'shoulderWeapon', name: 'Autocannon', note: 'Single long barrel cannon', pair: false,
    build: (p) => {
      p.box('mech_dark', 2.05, 2.2, 0.1, 0.5, 0.45, 1.6);
      p.box('metal', 2.05, 2.3, 1.35, 0.22, 0.22, 1.2);
      p.box('mech_dark', 2.05, 2.26, 2.05, 0.34, 0.3, 0.3);
      p.box('mech_hazard', 2.05, 2.2, 0.55, 0.56, 0.12, 0.22);
      p.box('mech_steel', 2.05, 1.7, 0.0, 0.55, 0.5, 0.8);
    },
  },
  sw_flak: {
    group: 'shoulderWeapon', name: 'Twin flak', note: 'Two-barrel flak with ammo box', pair: false,
    build: (p) => {
      p.box('mech_dark', 2.05, 2.2, 0, 0.7, 0.5, 1.3);
      for (const s of [-1, 1]) {
        p.box('metal', 2.05 + s * 0.17, 2.36, 1.35, 0.2, 0.2, 1.5);
        p.box('mech_dark', 2.05 + s * 0.17, 2.32, 2.2, 0.28, 0.28, 0.26);
      }
      p.box('mech_hazard', 2.05, 2.7, 0.0, 0.5, 0.14, 1.0);
      p.box('mech_steel', 2.05, 2.1, -0.85, 0.64, 0.55, 0.4);
    },
  },
  sw_rockets: {
    group: 'shoulderWeapon', name: 'Rocket pod', note: 'Six-tube launcher', pair: false,
    build: (p) => {
      p.box('mech_steel', 2.05, 2.15, 0.1, 0.72, 0.62, 1.5);
      p.box('mech_dark', 2.05, 2.15, 0.86, 0.68, 0.58, 0.1);
      for (const dx of [-0.18, 0, 0.18]) for (const y of [2.29, 2.55]) {
        p.box('mech_hazard', 2.05 + dx, y, 0.88, 0.16, 0.16, 0.06);
        p.box('mech_dark', 2.05 + dx, y + 0.03, 0.91, 0.1, 0.1, 0.06);
      }
      p.box('mech_dark', 2.05, 2.2, -0.75, 0.6, 0.46, 0.24);
    },
  },
  sw_lance: {
    group: 'shoulderWeapon', name: 'Rail lance', note: 'Long twin rail with coils', pair: false,
    build: (p) => {
      p.box('mech_dark', 2.05, 2.15, -0.35, 0.7, 0.6, 0.9);
      for (const s of [-1, 1]) p.box('metal_dark', 2.05 + s * 0.15, 2.3, 1.4, 0.16, 0.2, 3.6);
      for (const z of [0.3, 1.3, 2.3]) p.box('mech_hazard', 2.05, 2.24, z, 0.56, 0.32, 0.18);
      p.box('screen', 2.05, 2.36, 3.2, 0.14, 0.08, 0.3);
    },
  },

  // ===== HAND WEAPONS (single, right side) =====
  hw_gatling: {
    group: 'handWeapon', name: 'Hand gatling', note: 'Four-barrel rotary gun', pair: false,
    build: (p) => {
      p.box('mech_dark', 1.7, -1.5, 0.75, 0.6, 0.6, 1.0);
      for (const dx of [-0.14, 0.14]) for (const dy of [-0.14, 0.14]) p.box('metal', 1.7 + dx, -1.15 + dy, 1.6, 0.12, 0.12, 1.5);
      p.box('mech_hazard', 1.7, -1.5, 1.15, 0.66, 0.12, 0.18);
      p.box('mech_dark', 1.7, -1.62, 0.55, 0.5, 0.45, 0.5);
    },
  },
  hw_hammer: {
    group: 'handWeapon', name: 'Piledriver hammer', note: 'Long handle, heavy head', pair: false,
    build: (p) => {
      p.box('metal_dark', 1.9, -1.3, 0.6, 0.35, 0.35, 1.5);
      p.box('mech_hazard', 1.9, -1.6, 2.15, 1.05, 1.2, 0.8);
      p.box('mech_dark', 1.9, -1.45, 2.57, 0.8, 0.75, 0.1);
      p.box('mech_dark', 1.9, -0.95, 2.15, 0.4, 0.2, 0.5);
    },
  },
  hw_blade: {
    group: 'handWeapon', name: 'Melee blade', note: 'Long flat blade and guard', pair: false,
    build: (p) => {
      p.box('mech_dark', 1.78, -1.35, 0.7, 0.3, 0.3, 0.7);
      p.box('mech_hazard', 1.78, -1.42, 1.05, 0.9, 0.18, 0.16);
      p.box('mech_light', 1.78, -1.32, 2.65, 0.12, 0.7, 3.2);
      p.box('mech_hazard', 1.78, -1.2, 4.25, 0.14, 0.46, 0.18);
    },
  },
  hw_rifle: {
    group: 'handWeapon', name: 'Hand rifle', note: 'Rifle with scope and magazine', pair: false,
    build: (p) => {
      p.box('mech_dark', 1.75, -1.3, 0.9, 0.36, 0.36, 1.3);
      p.box('metal', 1.75, -1.24, 1.9, 0.16, 0.16, 1.0);
      p.box('mech_steel', 1.75, -1.35, 0.1, 0.4, 0.42, 0.7);
      p.box('screen', 1.75, -0.94, 0.9, 0.14, 0.12, 0.5);
      p.box('mech_hazard', 1.75, -1.62, 0.85, 0.24, 0.34, 0.3);
    },
  },

  // ===== SHIELDS (single, left side: side -1) =====
  shield_rect: {
    group: 'shield', name: 'Rect shield', note: 'Flat plate with boss', pair: false, side: -1,
    build: (p) => {
      p.box('mech_steel', 2.16, 0.1, 0.42, 0.3, 1.65, 1.4);
      p.box('mech_dark', 2.16, 0.1, 0.42, 0.36, 0.12, 1.5);
      p.box('mech_dark', 2.16, 1.63, 0.42, 0.36, 0.12, 1.5);
      p.box('mech_hazard', 2.33, 0.95, 0.42, 0.06, 0.22, 1.2);
      p.box('mech_dark', 2.34, 0.45, 0.42, 0.1, 0.55, 0.75);
    },
  },
  shield_tower: {
    group: 'shield', name: 'Tower shield', note: 'Tall plate with view slit', pair: false, side: -1,
    build: (p) => {
      p.box('mech_light', 2.25, -0.35, 0.45, 0.34, 2.0, 1.75);
      p.box('glass', 2.43, 1.25, 0.45, 0.05, 0.2, 0.6);
      p.box('mech_red', 2.43, -0.2, 0.45, 0.06, 0.3, 1.6);
      p.box('mech_dark', 2.25, 1.65, 1.15, 0.4, 0.2, 0.4);
      p.box('mech_dark', 2.25, 1.65, -0.25, 0.4, 0.2, 0.4);
      p.box('mech_dark', 2.44, 0.6, 1.05, 0.06, 0.16, 0.16);
      p.box('mech_dark', 2.44, 0.6, -0.15, 0.06, 0.16, 0.16);
    },
  },
  shield_energy: {
    group: 'shield', name: 'Energy shield', note: 'Emitter frame, glass and glow plates', pair: false, side: -1,
    build: (p) => {
      p.box('mech_hazard', 2.2, 1.55, 0.42, 0.12, 0.16, 1.5);
      p.box('mech_hazard', 2.2, -0.05, 0.42, 0.12, 0.16, 1.5);
      p.box('mech_hazard', 2.2, 0.11, 1.1, 0.12, 1.44, 0.16);
      p.box('mech_hazard', 2.2, 0.11, -0.26, 0.12, 1.44, 0.16);
      p.box('glass', 2.2, 0.11, 0.42, 0.06, 1.44, 1.3);
      for (const [y, z] of [[0.95, 0.15], [0.95, 0.7], [0.45, 0.42], [1.25, 0.42]]) p.box('screen', 2.24, y, z, 0.05, 0.32, 0.42);
      p.box('mech_dark', 2.2, 0.6, -0.4, 0.24, 0.5, 0.5);
    },
  },

  // ===== EXTRAS (single) =====
  extra_antenna: {
    group: 'extra', name: 'Antenna', note: 'Whip antenna on a base', pair: false,
    build: (p) => {
      p.box('mech_hazard', 0.55, 2.1, -0.45, 0.22, 0.14, 0.22);
      p.box('mech_dark', 0.55, 2.24, -0.45, 0.07, 0.5, 0.07);
      p.box('spark', 0.55, 2.74, -0.45, 0.09, 0.1, 0.09);
    },
  },
  extra_crest: {
    group: 'extra', name: 'Horn crest', note: 'Pair of swept top horns', pair: true,
    build: (p) => {
      p.box('mech_steel', 0.62, 2.05, 0.3, 0.18, 0.4, 0.6, -0.25);
      p.box('mech_hazard', 0.68, 2.4, 0.12, 0.14, 0.38, 0.42, -0.4);
      p.box('mech_hazard', 0.72, 2.72, -0.08, 0.1, 0.16, 0.26, -0.55);
    },
  },
  extra_sensor: {
    group: 'extra', name: 'Sensor pod', note: 'Side pod with a lens', pair: false,
    build: (p) => {
      p.box('mech_dark', 1.0, 2.15, 0.35, 0.45, 0.35, 0.55);
      p.box('screen', 1.0, 2.24, 0.63, 0.22, 0.18, 0.08);
      p.box('mech_hazard', 1.0, 2.5, 0.35, 0.25, 0.12, 0.3);
    },
  },
};

// ================================================ light + medium set ===
// Names follow the Mech Constructor: Light and Medium Robots pack:
// walkers (legs), cockpits, shoulders, backpacks, top part raiser, flying
// units, machineguns, miniguns, cannons, lasers, flamethrowers, 1-row
// rockets, 2-row rockets, shoulder rockets, rocket missile, no-weapon spacer.
const LM = 'lightMedium';

function lmMachinegun(p, lvl) {
  const w = 0.36 + 0.035 * (lvl - 1), h = 0.42 + 0.03 * (lvl - 1), L = 0.9 + 0.13 * (lvl - 1);
  const y = -1.62, bz = 0.8 + L / 2;
  p.box('mech_dark', 1.7, y, 0.8, w, h, L);                                   // receiver
  p.box('metal', 1.7, y + h / 2 - 0.08, bz + 0.3 + 0.08 * lvl, 0.15, 0.16, 0.6 + 0.16 * lvl); // barrel
  p.box('mech_dark', 1.7, y + h / 2 - 0.12, bz + 0.64 + 0.16 * lvl, 0.26, 0.26, 0.2);          // muzzle brake
  p.box('mech_hazard', 1.7, y - 0.34, 0.72, 0.22, 0.38, 0.34);              // magazine
  p.box('mech_steel', 1.7, y + 0.05, 0.8 - L / 2 - 0.14, w * 0.72, h * 0.78, 0.28); // stock
  if (lvl >= 2) p.box('mech_steel', 1.7, y + h, 0.9, w * 0.62, 0.1, L * 0.55); // top rail
  if (lvl >= 3) p.box('metal_dark', 1.7, y + h / 2 - 0.1, bz + 0.18, 0.32, 0.3, 0.16); // heat shroud
  if (lvl >= 4) { p.box('mech_light', 1.7 + w / 2 + 0.06, y + 0.06, 0.8, 0.1, h * 0.62, L * 0.55); p.box('screen', 1.7, y + h + 0.16, 0.55, 0.2, 0.08, 0.24); }
  if (lvl >= 5) { p.box('mech_blue', 1.7 - w / 2 - 0.06, y + 0.06, 0.8, 0.1, h * 0.62, L * 0.55); p.box('metal', 1.7, y - 0.28, 0.8 - L * 0.25, 0.18, 0.3, 0.24); }
}

function lmMinigun(p, lvl) {
  const n = lvl <= 2 ? 4 : 6, R = 0.15 + 0.02 * lvl, len = 1.0 + 0.16 * (lvl - 1);
  const cy = -1.38;
  p.box('mech_dark', 1.7, cy - 0.3, 0.72, 0.56, 0.6, 0.95);                 // housing
  p.box('mech_hazard', 1.7, cy - 0.32, 1.22, 0.6, 0.64, 0.14);              // front collar
  for (let i = 0; i < n; i++) {
    const a = (i / n) * Math.PI * 2;
    p.box('metal', 1.7 + Math.cos(a) * R, cy + Math.sin(a) * R - 0.055, 1.28 + len / 2, 0.11, 0.11, len);
  }
  p.box('metal_dark', 1.7, cy - 0.09, 1.3 + len, 0.18, 0.18, 0.1);          // muzzle hub
  p.box('mech_steel', 1.7, cy - 0.22, 0.12, 0.42, 0.44, 0.3);               // rear block
  p.box('mech_dark', 1.7, cy - 0.62, 0.58, 0.3, 0.3, 0.44);                 // ammo box
  p.box('mech_hazard', 1.7, cy + 0.3, 0.72, 0.46, 0.1, 0.72);               // top strip
  if (lvl >= 3) for (const s of [-1, 1]) p.box('mech_dark', 1.7 + s * 0.32, cy - 0.2, 0.72, 0.08, 0.34, 0.62); // side guards
  if (lvl >= 4) p.box('mech_light', 1.7, cy + 0.4, 0.34, 0.34, 0.16, 0.36); // top armour
  if (lvl >= 5) { p.box('screen', 1.7, cy + 0.4, 0.8, 0.2, 0.08, 0.18); p.box('mech_hazard', 1.7, cy - 0.4, 1.02, 0.5, 0.1, 0.2); }
}

function lmCannon(p, lvl) {
  const w = 0.46 + 0.045 * (lvl - 1), bh = 0.58 + 0.04 * (lvl - 1), by = -1.7, len = 1.1 + 0.2 * (lvl - 1), cy = -1.42;
  const r = 0.15 + 0.018 * lvl;
  p.box('mech_dark', 1.7, by, 0.78, w, bh, 1.1);                             // breech
  p.box('mech_hazard', 1.7, by + 0.08, 1.36, w * 0.82, bh * 0.78, 0.16);
  p.box('metal', 1.7, cy - r, 0.95 + len / 2, r * 2, r * 2, len);            // barrel
  p.box('mech_dark', 1.7, cy - r - 0.06, 0.95 + len + 0.13, r * 2 + 0.28, r * 2 + 0.28, 0.26); // muzzle brake
  p.box('mech_dark', 1.7, cy - r - 0.28, 0.95 + len * 0.5, 0.18, 0.18, 0.9); // recoil cylinder
  p.box('mech_steel', 1.7, by + 0.08, 0.08, w * 0.72, bh * 0.72, 0.3);       // rear block
  if (lvl >= 2) p.box('mech_hazard', 1.7, by + bh + 0.04, 0.78, w * 0.62, 0.1, 0.8); // top rail
  if (lvl >= 3) p.box('metal_dark', 1.7, cy - r - 0.04, 0.95 + len * 0.78, r * 2 + 0.12, r * 2 + 0.12, 0.14); // barrel band
  if (lvl >= 4) p.box('screen', 1.7, by + bh * 0.8, 0.32, 0.22, 0.1, 0.3);  // sight
  if (lvl >= 5) p.box('mech_steel', 1.7, by - 0.2, 0.78, w * 0.7, 0.22, 0.7); // breech pad
}

function lmLaser(p, lvl) {
  const len = 1.25 + 0.22 * (lvl - 1), cy = -1.4, coil = 2 + (lvl >= 2 ? 1 : 0) + (lvl >= 4 ? 1 : 0) + (lvl >= 5 ? 1 : 0);
  p.box('mech_dark', 1.7, cy - 0.26, 0.62, 0.46, 0.52, 1.0);                 // body
  p.box('mech_steel', 1.7, cy - 0.22, 1.18, 0.38, 0.44, 0.16);               // front collar
  p.box('metal_dark', 1.7, cy - 0.1, 1.3 + len / 2, 0.2, 0.2, len);          // emitter tube
  const c0 = 1.48, c1 = 1.3 + len - 0.12;
  for (let i = 0; i < coil; i++) p.box('mech_hazard', 1.7, cy - 0.19, c0 + (c1 - c0) * i / Math.max(1, coil - 1), 0.36, 0.38, 0.12); // coils
  p.box('screen', 1.7, cy - 0.08, 1.3 + len - 0.02, 0.16, 0.16, 0.08);       // lens
  p.box('mech_dark', 1.7, cy - 0.62, 0.5, 0.28, 0.36, 0.5);                  // power cell
  p.box('glass', 1.7, cy - 0.54, 0.72, 0.2, 0.2, 0.1);                       // cell window
  p.box('mech_steel', 1.7, cy - 0.2, 0.1, 0.36, 0.4, 0.3);                   // rear block
  if (lvl >= 2) p.box('mech_hazard', 1.7, cy - 0.2, 0.62, 0.48, 0.12, 0.7);  // top stripe
  if (lvl >= 3) p.box('mech_dark', 1.7, cy + 0.26, 0.5, 0.24, 0.16, 0.4);    // sight
  if (lvl >= 4) { p.box('screen', 1.7, cy + 0.3, 0.74, 0.18, 0.08, 0.16); p.box('metal', 1.7, cy - 0.3, 1.3 + len * 0.4, 0.3, 0.5, 0.1); }
  if (lvl >= 5) for (const s of [-1, 1]) p.box('mech_hazard', 1.7 + s * 0.22, cy - 0.15, 1.3 + len * 0.72, 0.08, 0.3, 0.6); // side fins
}

function lmFlame(p, lvl) {
  const len = 0.7 + 0.14 * (lvl - 1), cy = -1.4;
  p.box('mech_dark', 1.7, cy - 0.28, 0.66, 0.52, 0.56, 0.9);                 // body
  p.cyl('mech_hazard', 1.7, 0.32, 0.2 + 0.015 * lvl, -2.05, -1.25, 12);      // fuel tank
  p.cyl('mech_dark', 1.7, 0.32, 0.215 + 0.015 * lvl, -1.72, -1.6, 12);       // tank band
  p.box('metal_dark', 1.7, cy - 0.1, 1.14 + len / 2, 0.24, 0.24, len);       // nozzle pipe
  p.box('metal', 1.7, cy - 0.22, 1.14 + len + 0.08, 0.38, 0.46, 0.22);       // nozzle mouth
  p.box('spark', 1.7, cy - 0.09, 1.14 + len + 0.22, 0.14, 0.14, 0.08);       // pilot flame
  p.box('mech_steel', 1.7, cy - 0.2, 0.1, 0.38, 0.42, 0.28);                 // rear block
  if (lvl >= 2) p.box('metal_dark', 1.7, cy + 0.2, 0.5, 0.14, 0.14, 0.9);    // feed hose
  if (lvl >= 3) for (const s of [-1, 1]) {
    p.cyl('mech_hazard', 1.7 + s * 0.34, 0.32, 0.14, -1.95, -1.3, 12);       // side tanks
    p.cyl('mech_dark', 1.7 + s * 0.34, 0.32, 0.15, -1.7, -1.6, 12);
  }
  if (lvl >= 4) p.box('mech_light', 1.7, cy - 0.34, 0.98, 0.6, 0.16, 0.5);  // under shield
  if (lvl >= 5) { p.box('mech_hazard', 1.7, cy + 0.3, 0.66, 0.56, 0.1, 0.5); p.box('screen', 1.7, cy + 0.3, 0.44, 0.2, 0.08, 0.14); }
}

function lmRocketPod(p, lvl, rows) {
  const cols = rows === 1 ? 2 + Math.ceil(lvl / 2) : 2 + Math.ceil(lvl / 3);
  const step = 0.25, tw = 0.2, len = 0.9 + 0.16 * (lvl - 1), cy = -1.42;
  const cw = cols * step + 0.12, ch = rows * step + 0.12;
  p.box('mech_steel', 1.7, cy - ch / 2, 0.55, cw, ch, len);                 // pod shell
  p.box('mech_dark', 1.7, cy - ch / 2 - 0.04, 0.55 + len / 2 + 0.03, cw + 0.06, ch + 0.08, 0.1); // face plate
  for (let r = 0; r < rows; r++) for (let c = 0; c < cols; c++) {
    const x = 1.7 + (c - (cols - 1) / 2) * step, y = cy + (r - (rows - 1) / 2) * step - tw / 2;
    p.box('mech_hazard', x, y, 0.55 + len / 2 + 0.08, tw, tw, 0.05);
    p.box('mech_dark', x, y + 0.05, 0.55 + len / 2 + 0.1, tw * 0.55, tw * 0.55, 0.05);
  }
  p.box('mech_dark', 1.7, cy - ch * 0.35, 0.55 - len / 2 - 0.12, cw * 0.7, ch * 0.7, 0.24); // rear mount
  if (lvl >= 3) p.box('mech_hazard', 1.7, cy + ch / 2 + 0.02, 0.55, cw * 0.72, 0.1, len * 0.6);
  if (lvl >= 4) p.box('mech_light', 1.7 + cw / 2 + 0.04, cy - ch * 0.3, 0.55, 0.08, ch * 0.6, len * 0.5);
  if (lvl >= 5) p.box('mech_blue', 1.7 - cw / 2 - 0.04, cy - ch * 0.3, 0.55, 0.08, ch * 0.6, len * 0.9);
  if (rows === 2) p.box('mech_dark', 1.7, cy - ch / 2, 0.55 + len / 2 + 0.07, 0.05, ch, 0.04); // row divider
}

function lmShoulderRockets(p, lvl) {
  const cols = lvl + 1, rows = lvl >= 3 ? 2 : 1, step = 0.23, tw = 0.18, len = 1.15 + 0.14 * (lvl - 1);
  const cy = 2.2, cw = cols * step + 0.12, ch = rows * step + 0.12;
  p.box('mech_steel', 2.05, cy - ch / 2, 0.3, cw, ch, len);                 // pod shell
  p.box('mech_dark', 2.05, cy - ch / 2 - 0.04, 0.3 + len / 2 + 0.03, cw + 0.06, ch + 0.08, 0.1);
  for (let r = 0; r < rows; r++) for (let c = 0; c < cols; c++) {
    const x = 2.05 + (c - (cols - 1) / 2) * step, y = cy + (r - (rows - 1) / 2) * step - tw / 2;
    p.box('mech_hazard', x, y, 0.3 + len / 2 + 0.08, tw, tw, 0.05);
    p.box('mech_dark', x, y + 0.05, 0.3 + len / 2 + 0.1, tw * 0.55, tw * 0.55, 0.05);
  }
  p.box('mech_dark', 2.05, cy - ch * 0.35, 0.3 - len / 2 - 0.1, cw * 0.65, ch * 0.7, 0.22); // rear mount
  p.box('mech_steel', 2.05, 1.5, 0.05, cw * 0.7, 0.55, 0.9);                // bracket down to the shoulder
  p.box('mech_hazard', 2.05, cy + ch / 2 + 0.02, 0.3, cw * 0.72, 0.1, len * 0.6);
}

function lmFlyer(p, lvl) {
  const w = 1.5 + 0.34 * (lvl - 1), d = 2.4 + 0.5 * (lvl - 1), h = 0.5 + 0.07 * (lvl - 1);
  for (const s of [-1, 1]) p.box('mech_dark', s * w * 0.36, 0, 0, 0.22, 0.26, d * 0.8); // skids
  p.box('mech_light', 0, 0.26, 0, w, h, d);                                 // hull
  const hy = 0.26 + h;
  p.box('mech_dark', 0, 0.26 + h * 0.28, d * 0.5 - 0.02, w * 0.62, h * 0.34, 0.12); // nose frame
  p.box('glass', 0, 0.26 + h * 0.38, d * 0.5 + 0.02, w * 0.48, h * 0.42, 0.1); // canopy
  p.box('mech_blue', 0, hy, 0, w * 0.7, 0.14, d * 0.5);                     // spine
  p.box('mech_hazard', 0, hy + 0.14, -d * 0.32, 0.5, 0.22, d * 0.3);        // tail
  for (const s of [-1, 1]) {
    const ex = s * (w / 2 + 0.28);
    p.box('mech_steel', ex, 0.44, -d * 0.12, 0.6, 0.6 + 0.05 * lvl, d * 0.55); // engine pod
    p.cyl('mech_dark', ex, -d * 0.12, 0.24 + 0.02 * lvl, 0.24, 0.4, 12);    // nozzle
    p.cyl('screen', ex, -d * 0.12, 0.16 + 0.02 * lvl, 0.17, 0.24, 12);      // glow
  }
  if (lvl >= 2) p.box('mech_hazard', 0, 0.26 + h * 0.5, 0, w + 0.2, 0.12, 0.5);       // wing bar
  if (lvl >= 3) for (const s of [-1, 1]) p.box('metal', s * w * 0.28, 0.34, d * 0.5 + 0.25, 0.14, 0.14, 0.55); // guns
  if (lvl >= 4) p.box('mech_dark', 0, hy + 0.14, d * 0.2, w * 0.5, 0.16, d * 0.22);  // roof armour
  if (lvl >= 5) p.box('screen', 0, 0.3, -d * 0.5 - 0.02, w * 0.42, 0.12, 0.06);      // rear vent
}

const LM_PARTS = {
  // walkers (legs)
  lm_walker_01: {
    group: 'legs', name: 'Walker 01', note: 'Light biped, blue accents', mountY: 3.3, gait: 'biped',
    build: (p) => bipedLegs(p, { stance: 0.84, bulk: 0.84, main: 'mech_light', accent: 'mech_blue' }),
  },
  lm_walker_02: {
    group: 'legs', name: 'Walker 02', note: 'Medium biped, knee plates', mountY: 3.3, gait: 'biped',
    build: (p) => bipedLegs(p, { stance: 1.0, bulk: 1.04, main: 'mech_steel', accent: 'mech_hazard', toeCap: true, kneePlate: true, vents: true }),
  },
  lm_walker_03: {
    group: 'legs', name: 'Walker 03', note: 'Medium biped, pistons and vents', mountY: 3.3, gait: 'biped',
    build: (p) => bipedLegs(p, { stance: 1.14, bulk: 1.16, main: 'mech_light', accent: 'mech_hazard', toeCap: true, pistons: true, kneePlate: true, vents: true }),
  },

  // cockpits
  lm_cockpit_01: {
    group: 'torso', name: 'Cockpit 01', note: 'Bubble canopy, sensor dome', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.35, 0.12, 1.25);
      p.box('mech_light', 0, 0.62, 0, 2.45, 1.42, 1.65);
      p.box('mech_dark', 0, 1.2, 0.84, 1.5, 0.66, 0.12);
      p.box('glass', 0, 1.28, 0.92, 1.2, 0.5, 0.1);
      p.box('mech_blue', 0, 0.82, 0.86, 1.9, 0.2, 0.08);
      p.box('mech_light', 0, 0.72, -0.95, 2.0, 1.22, 0.28);
      p.box('mech_dark', 0, 2.04, 0.0, 0.9, 0.16, 0.9);
      p.box('mech_steel', 0, 2.2, 0.05, 0.6, 0.34, 0.66);
      p.box('screen', 0, 2.34, 0.38, 0.34, 0.12, 0.06);
    },
  },
  lm_cockpit_02: {
    group: 'torso', name: 'Cockpit 02', note: 'Twin-seat canopy, hazard brow', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.45, 0.12, 1.3);
      p.box('mech_steel', 0, 0.62, 0, 2.9, 1.58, 1.75);
      p.box('mech_dark', 0, 1.22, 0.86, 2.2, 0.62, 0.14);
      for (const s of [-1, 1]) p.box('glass', s * 0.52, 1.3, 0.95, 0.86, 0.46, 0.1);
      p.box('mech_hazard', 0, 1.88, 0.88, 1.6, 0.14, 0.1);
      p.box('mech_dark', 0, 1.05, -0.98, 2.2, 1.3, 0.3);
      p.box('mech_light', 0, 0.72, 0.82, 2.4, 0.4, 0.12);
      p.box('mech_dark', 0, 2.0, 0, 1.1, 0.2, 1.0);
      p.box('mech_steel', 0, 2.2, 0.02, 0.8, 0.3, 0.78);
      p.box('screen', 0, 2.32, 0.42, 0.46, 0.12, 0.06);
    },
  },
  lm_cockpit_03: {
    group: 'torso', name: 'Cockpit 03', note: 'Wedge nose, tucked glass slit', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.35, 0.12, 1.25);
      p.box('mech_steel', 0, 0.62, -0.05, 2.6, 1.3, 1.5);
      p.box('mech_light', 0, 0.62, 0.85, 2.2, 0.8, 0.5);
      p.box('mech_light', 0, 0.62, 1.22, 1.6, 0.5, 0.4);
      p.box('mech_blue', 0, 0.86, 1.09, 2.0, 0.2, 0.06);
      p.box('glass', 0, 1.42, 0.68, 1.1, 0.26, 0.14);
      p.box('mech_dark', 0, 1.76, 0.66, 1.3, 0.14, 0.2);
      p.box('mech_hazard', 0, 1.92, 0.0, 1.3, 0.18, 1.2);
      p.box('mech_dark', 0.7, 2.1, -0.3, 0.08, 0.6, 0.08);
      p.box('spark', 0.7, 2.7, -0.3, 0.1, 0.1, 0.1);
      p.box('mech_steel', 0, 0.62, -0.9, 2.0, 1.3, 0.28);
      p.box('mech_dark', 0, 0.8, 1.44, 0.7, 0.2, 0.08);
    },
  },
  lm_cockpit_04: {
    group: 'torso', name: 'Cockpit 04', note: 'Armoured visor, heavy brow', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.45, 0.12, 1.3);
      p.box('mech_light', 0, 0.62, 0, 2.8, 1.62, 1.8);
      p.box('mech_dark', 0, 1.34, 0.88, 2.0, 0.5, 0.14);
      p.box('glass', 0, 1.44, 0.95, 1.5, 0.2, 0.12);
      p.box('mech_light', 0, 1.88, 0.92, 2.4, 0.3, 0.22);
      p.box('mech_red', 0, 1.12, 0.9, 1.9, 0.16, 0.08);
      for (const s of [-1, 1]) p.box('mech_hazard', s * 1.46, 0.95, 0.1, 0.14, 0.75, 1.3);
      p.box('mech_dark', 0, 2.24, 0.0, 1.1, 0.2, 1.0);
      p.box('mech_steel', 0, 2.44, 0.0, 0.8, 0.26, 0.78);
      p.box('screen', 0, 2.56, 0.34, 0.5, 0.1, 0.08);
      p.box('mech_dark', 0, 0.62, -0.98, 2.2, 1.42, 0.3);
    },
  },
  lm_cockpit_05: {
    group: 'torso', name: 'Cockpit 05', note: 'Command tower, whips and dish', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.25, 0.55, 1.2);
      p.box('mech_frame', 0, 0.55, 0, 2.45, 0.12, 1.3);
      p.box('mech_frame', 0, 0.62, 0, 2.5, 1.45, 1.6);
      p.box('mech_light', 0, 0.62, 0.82, 2.1, 0.75, 0.16);
      p.box('mech_dark', 0, 1.4, 0.82, 1.8, 0.44, 0.14);
      p.box('glass', 0, 1.48, 0.9, 1.4, 0.24, 0.1);
      p.box('mech_blue', 0, 0.82, 0.9, 1.5, 0.16, 0.06);
      p.box('mech_steel', 0, 2.07, 0, 1.4, 0.22, 1.3);
      p.box('mech_light', 0, 2.29, 0.05, 1.1, 0.75, 1.05);
      p.box('glass', 0, 2.62, 0.58, 0.8, 0.26, 0.1);
      p.box('mech_dark', 0, 3.04, 0.0, 1.2, 0.16, 1.1);
      p.box('mech_hazard', 0.32, 3.2, -0.2, 0.09, 0.8, 0.09);
      p.box('spark', 0.32, 4.0, -0.2, 0.11, 0.1, 0.11);
      p.box('mech_dark', -0.32, 3.2, 0.0, 0.32, 0.22, 0.32);
      p.box('mech_steel', 0, 0.62, -0.95, 2.1, 1.4, 0.28);
      for (const s of [-1, 1]) p.box('mech_dark', s * 1.28, 1.6, 0.1, 0.2, 0.4, 0.9);
    },
  },

  // shoulders (pair)
  lm_shoulder_01: {
    group: 'shoulders', name: 'Shoulder 01', note: 'Flat plate pauldron', pair: true,
    build: (p) => {
      p.box('mech_light', 1.95, 1.2, 0, 1.15, 0.85, 1.5);
      p.box('mech_steel', 1.95, 2.05, 0, 0.9, 0.18, 1.2);
      p.box('mech_blue', 1.95, 1.0, 0.78, 0.6, 0.2, 0.1);
      p.box('mech_dark', 1.95, 1.4, 0.77, 0.5, 0.28, 0.08);
      p.box('mech_dark', 2.53, 1.4, 0.2, 0.1, 0.4, 0.6);
    },
  },
  lm_shoulder_02: {
    group: 'shoulders', name: 'Shoulder 02', note: 'Stepped dome pauldron', pair: true,
    build: (p) => {
      p.box('mech_dark', 2.0, 1.0, 0, 1.15, 0.2, 1.45);
      p.box('mech_steel', 2.0, 1.2, 0, 1.25, 0.48, 1.55);
      p.box('mech_light', 2.0, 1.68, 0, 1.0, 0.42, 1.3);
      p.box('mech_hazard', 2.0, 2.1, 0, 0.68, 0.24, 0.95);
      p.box('mech_dark', 2.64, 1.38, 0, 0.08, 0.3, 0.9);
    },
  },
  lm_shoulder_03: {
    group: 'shoulders', name: 'Shoulder 03', note: 'Swept fin and spike', pair: true,
    build: (p) => {
      p.box('mech_frame', 1.95, 1.15, -0.1, 1.05, 0.55, 1.3);
      p.box('mech_light', 1.95, 1.7, 0.15, 0.9, 0.42, 1.0);
      p.box('mech_blue', 1.95, 2.12, -0.05, 0.66, 0.24, 0.66);
      p.box('mech_blue', 1.95, 2.36, -0.3, 0.42, 0.2, 0.4);
      p.box('mech_dark', 2.25, 1.38, 0.8, 0.2, 0.2, 0.7);
      p.box('mech_dark', 1.6, 1.35, -0.82, 0.28, 0.46, 0.32);
    },
  },
  lm_shoulder_04: {
    group: 'shoulders', name: 'Shoulder 04', note: 'Six-tube missile pod', pair: true,
    build: (p) => {
      p.box('mech_dark', 2.05, 1.12, 0, 1.05, 1.05, 1.5);
      p.box('mech_steel', 2.05, 1.18, 0.76, 0.95, 0.92, 0.08);
      p.box('mech_hazard', 2.05, 2.17, 0, 0.9, 0.14, 1.2);
      for (const dx of [-0.3, 0, 0.3]) for (const y of [1.3, 1.76]) {
        p.box('mech_hazard', 2.05 + dx, y, 0.8, 0.24, 0.24, 0.06);
        p.box('mech_dark', 2.05 + dx, y + 0.05, 0.83, 0.13, 0.13, 0.06);
      }
      p.box('mech_dark', 2.05, 1.12, -0.8, 0.75, 0.6, 0.12);
    },
  },
  lm_shoulder_05: {
    group: 'shoulders', name: 'Shoulder 05', note: 'Spiked round guard', pair: true,
    build: (p) => {
      p.box('mech_steel', 1.98, 1.15, 0, 1.0, 0.6, 1.4);
      p.box('mech_dark', 2.05, 1.75, 0, 0.9, 0.55, 1.2);
      p.box('mech_hazard', 1.98, 2.3, 0, 0.6, 0.2, 0.8);
      p.box('mech_hazard', 2.55, 1.9, 0.3, 0.34, 0.3, 0.3);
      p.box('metal', 2.74, 1.95, 0.38, 0.22, 0.2, 0.22);
      p.box('mech_hazard', 2.1, 2.5, -0.3, 0.26, 0.34, 0.3);
      p.box('metal', 2.1, 2.78, -0.34, 0.18, 0.2, 0.2);
    },
  },
  lm_shoulder_06: {
    group: 'shoulders', name: 'Shoulder 06', note: 'Twin layered plates, blue band', pair: true,
    build: (p) => {
      p.box('mech_light', 1.95, 1.1, 0, 1.2, 0.45, 1.5);
      p.box('mech_steel', 1.95, 1.55, 0, 1.0, 0.42, 1.35);
      p.box('mech_light', 1.95, 1.97, 0, 0.8, 0.38, 1.1);
      p.box('mech_blue', 1.95, 1.76, 0.68, 1.15, 0.14, 0.1);
      p.box('mech_dark', 2.6, 1.3, 0.3, 0.1, 0.5, 0.7);
      p.box('mech_hazard', 1.95, 2.35, -0.1, 0.5, 0.16, 0.7);
    },
  },
  lm_shoulder_07: {
    group: 'shoulders', name: 'Shoulder 07', note: 'Shield plate with view slit', pair: true,
    build: (p) => {
      p.box('mech_dark', 2.1, 1.05, 0, 0.85, 1.5, 1.7);
      p.box('mech_steel', 2.56, 0.95, 0.05, 0.24, 1.65, 1.85);
      p.box('glass', 2.69, 1.5, 0.5, 0.06, 0.14, 0.7);
      p.box('mech_hazard', 2.69, 1.02, 0.05, 0.06, 0.16, 1.5);
      p.box('mech_dark', 2.02, 1.25, 0.86, 0.4, 0.4, 0.12);
    },
  },
  lm_shoulder_08: {
    group: 'shoulders', name: 'Shoulder 08', note: 'Sensor pod, screen and whip', pair: true,
    build: (p) => {
      p.box('mech_steel', 2.0, 1.15, 0, 1.05, 0.6, 1.35);
      p.box('mech_dark', 2.0, 1.75, 0.05, 0.85, 0.55, 1.0);
      p.box('screen', 2.0, 2.0, 0.58, 0.5, 0.2, 0.08);
      p.box('mech_hazard', 2.0, 2.3, 0, 0.6, 0.14, 0.8);
      p.box('mech_dark', 2.35, 2.3, -0.35, 0.07, 0.85, 0.07);
      p.box('spark', 2.35, 3.15, -0.35, 0.09, 0.1, 0.09);
      p.box('mech_dark', 1.65, 2.44, -0.3, 0.32, 0.2, 0.32);
    },
  },
  lm_shoulder_09: {
    group: 'shoulders', name: 'Shoulder 09', note: 'Heavy vent shoulder, top handle', pair: true,
    build: (p) => {
      p.box('mech_steel', 2.0, 1.08, 0, 1.1, 1.0, 1.5);
      p.box('mech_dark', 2.0, 1.3, 0.76, 0.8, 0.6, 0.1);
      for (const y of [1.38, 1.56, 1.74]) p.box('mech_hazard', 2.0, y, 0.82, 0.66, 0.09, 0.06);
      p.box('mech_light', 2.0, 2.08, 0, 1.2, 0.28, 1.55);
      p.box('mech_hazard', 2.0, 2.36, 0, 0.8, 0.18, 1.0);
      p.box('metal_dark', 1.7, 2.54, 0, 0.12, 0.16, 0.9);
      p.box('metal_dark', 2.3, 2.54, 0, 0.12, 0.16, 0.9);
    },
  },

  // backpacks
  lm_backpack_01: {
    group: 'back', name: 'Backpack 01', note: 'Vent stacks, light housing', pair: false,
    build: (p) => {
      p.box('mech_light', 0, 1.15, -0.96, 1.85, 0.7, 0.42);
      p.box('mech_blue', 0, 1.0, -1.19, 0.9, 0.18, 0.06);
      for (const s of [-1, 1]) {
        p.box('mech_dark', s * 0.55, 1.45, -1.06, 0.42, 0.78, 0.55);
        p.box('mech_hazard', s * 0.55, 2.23, -1.06, 0.48, 0.12, 0.6);
        p.box('spark', s * 0.55, 2.35, -1.06, 0.24, 0.06, 0.34);
      }
      for (const y of [1.3, 1.5, 1.7]) p.box('mech_dark', 0, y, -1.18, 0.5, 0.08, 0.06);
    },
  },
  lm_backpack_02: {
    group: 'back', name: 'Backpack 02', note: 'Jetpack, twin nozzles and fins', pair: false,
    build: (p) => {
      p.box('mech_steel', 0, 1.15, -1.02, 1.7, 1.15, 0.55);
      p.box('mech_blue', 0, 2.3, -1.02, 1.25, 0.18, 0.5);
      p.box('mech_dark', 0, 1.55, -1.32, 0.9, 0.35, 0.1);
      for (const s of [-1, 1]) {
        p.cyl('mech_dark', s * 0.55, -1.2, 0.26, 0.45, 1.05, 14);
        p.cyl('screen', s * 0.55, -1.2, 0.2, 0.38, 0.45, 14);
        p.box('mech_light', s * 0.55, 1.2, -1.48, 0.1, 0.95, 0.3);
        p.box('mech_blue', s * 1.0, 1.55, -1.0, 0.14, 0.6, 0.45, s * 0.3);
      }
    },
  },
  lm_backpack_03: {
    group: 'back', name: 'Backpack 03', note: 'Fuel tanks with hose', pair: false,
    build: (p) => {
      for (const s of [-1, 1]) {
        p.cyl('mech_steel', s * 0.46, -1.22, 0.34, 0.7, 1.95, 14);
        p.cyl('mech_hazard', s * 0.46, -1.22, 0.35, 1.26, 1.38, 14);
        p.box('mech_dark', s * 0.46, 1.94, -1.22, 0.2, 0.14, 0.2);
      }
      p.box('mech_dark', 0, 1.25, -0.94, 1.8, 0.3, 0.42);
      p.box('mech_dark', 0, 1.62, -0.9, 1.7, 0.22, 0.36);
      p.box('mech_light', 0, 1.9, -0.86, 0.6, 0.24, 0.3);
      p.box('metal_dark', 0.98, 1.86, -1.0, 0.2, 0.2, 0.3, -0.5);
      p.box('metal_dark', 1.12, 1.66, -1.06, 0.2, 0.2, 0.3, -0.9);
    },
  },
  lm_backpack_04: {
    group: 'back', name: 'Backpack 04', note: 'Cargo pack, saddlebags and radio', pair: false,
    build: (p) => {
      p.box('mech_steel', 0, 1.08, -0.95, 1.9, 1.05, 0.55);
      p.box('mech_light', 0, 1.3, -1.3, 1.45, 1.25, 0.5);
      p.box('mech_hazard', 0, 1.35, -1.57, 0.42, 0.5, 0.06);
      p.box('mech_dark', 0, 2.0, -1.3, 1.55, 0.14, 0.58);
      for (const s of [-1, 1]) p.box('mech_steel', s * 1.0, 0.85, -1.05, 0.32, 0.6, 0.55);
      p.box('mech_dark', 0.55, 2.05, -1.2, 0.18, 0.14, 0.18);
      p.box('mech_dark', 0.55, 2.19, -1.2, 0.06, 0.55, 0.06);
      p.box('spark', 0.55, 2.74, -1.2, 0.09, 0.1, 0.09);
      p.box('mech_hazard', -0.55, 2.2, -1.3, 0.3, 0.24, 0.3);
    },
  },

  // top part raiser and no-weapon spacer
  lm_raiser: {
    group: 'extra', name: 'Top part raiser', note: 'Spacer block that lifts the top part', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0, 2.3, 0.42, 1.25);
      p.box('mech_frame', 0, 0.42, 0, 2.0, 0.26, 1.1);
      p.box('mech_hazard', 0, 0.16, 0.63, 0.8, 0.14, 0.06);
    },
  },
  lm_no_weapon: {
    group: 'handWeapon', name: 'No-weapon spacer', note: 'Blank mount cap for empty weapon slots', pair: false,
    build: (p) => {
      p.box('mech_steel', 1.7, -1.7, 0.12, 0.56, 0.44, 0.56);
      p.box('mech_dark', 1.7, -1.6, 0.42, 0.36, 0.3, 0.1);
      p.box('mech_hazard', 1.7, -1.46, 0.44, 0.2, 0.12, 0.06);
    },
  },
  // rocket missile
  lm_missile: {
    group: 'shoulderWeapon', name: 'Rocket missile', note: 'Single missile on a shoulder rail', pair: false,
    build: (p) => {
      p.box('mech_dark', 2.05, 1.6, 0.3, 0.54, 0.34, 1.0);
      p.box('mech_steel', 2.05, 1.81, 0.0, 0.4, 0.3, 0.7);
      p.box('metal', 2.05, 2.03, 0.95, 0.38, 0.38, 2.1);
      p.box('mech_light', 2.05, 2.0, 1.75, 0.42, 0.42, 0.16);
      p.box('mech_red', 2.05, 2.06, 2.16, 0.32, 0.32, 0.34);
      p.box('mech_hazard', 2.05, 2.1, 2.42, 0.2, 0.2, 0.14);
      p.box('screen', 2.05, 2.12, 2.5, 0.1, 0.1, 0.06);
      p.box('mech_hazard', 2.05, 2.41, 0.15, 0.06, 0.42, 0.46);
      p.box('mech_hazard', 2.05, 1.61, 0.15, 0.06, 0.42, 0.46);
      p.box('mech_hazard', 2.44, 2.05, 0.15, 0.42, 0.06, 0.46);
      p.box('mech_hazard', 1.66, 2.05, 0.15, 0.42, 0.06, 0.46);
      p.box('metal_dark', 2.05, 2.08, -0.12, 0.24, 0.24, 0.2);
    },
  },
};
Object.assign(KIT, RUNNER_PARTS);

// weapon families, levels 1 to 5
const LM_FAMILIES = [
  ['lm_machinegun', 'Machinegun', lmMachinegun, ['Short barrel', 'Top rail', 'Heat shroud', 'Side plate and sight', 'Long barrel, twin plates']],
  ['lm_minigun', 'Minigun', lmMinigun, ['Four barrels', 'Four barrels, longer', 'Six barrels, side guards', 'Six barrels, top armour', 'Six barrels, long']],
  ['lm_cannon', 'Cannon', lmCannon, ['Short barrel', 'Top rail', 'Barrel band', 'Sight', 'Heavy breech pad']],
  ['lm_laser', 'Laser', lmLaser, ['Two coils', 'Top stripe', 'Sight', 'Three coils', 'Four coils, side fins']],
  ['lm_flamethrower', 'Flamethrower', lmFlame, ['One tank', 'Feed hose', 'Side tanks', 'Under shield', 'Top guard and gauge']],
];
for (const [id, name, fn, notes] of LM_FAMILIES) for (let lvl = 1; lvl <= 5; lvl++) {
  LM_PARTS[`${id}_0${lvl}`] = { group: 'handWeapon', name: `${name} 0${lvl}`, note: notes[lvl - 1], pair: false, build: (p) => fn(p, lvl) };
}
const LM_ROCKET1_NOTES = ['Three tubes', 'Three tubes, long pod', 'Four tubes', 'Four tubes, side armour', 'Five tubes'];
const LM_ROCKET2_NOTES = ['Two rows of three', 'Two rows of three, long pod', 'Two rows of three, top stripe', 'Two rows of four, side armour', 'Two rows of four, long pod'];
for (let lvl = 1; lvl <= 5; lvl++) {
  LM_PARTS[`lm_rockets1_0${lvl}`] = { group: 'handWeapon', name: `1-row Rockets 0${lvl}`, note: LM_ROCKET1_NOTES[lvl - 1], pair: false, build: (p) => lmRocketPod(p, lvl, 1) };
  LM_PARTS[`lm_rockets2_0${lvl}`] = { group: 'handWeapon', name: `2-row Rockets 0${lvl}`, note: LM_ROCKET2_NOTES[lvl - 1], pair: false, build: (p) => lmRocketPod(p, lvl, 2) };
}
const LM_SROCKET_NOTES = ['Two tubes, one row', 'Three tubes, one row', 'Two rows of three', 'Two rows of four'];
for (let lvl = 1; lvl <= 4; lvl++) {
  LM_PARTS[`lm_shoulder_rockets_0${lvl}`] = { group: 'shoulderWeapon', name: `Shoulder Rockets 0${lvl}`, note: LM_SROCKET_NOTES[lvl - 1], pair: false, build: (p) => lmShoulderRockets(p, lvl) };
}
const LM_FLYER_NOTES = ['Hover scout, small', 'Hover scout, wing bar', 'Bigger hull, twin guns', 'Roof armour, twin guns', 'Heavy hover, long hull'];
for (let lvl = 1; lvl <= 5; lvl++) {
  LM_PARTS[`lm_flyer_0${lvl}`] = { group: 'extra', name: `Flying unit 0${lvl}`, note: LM_FLYER_NOTES[lvl - 1], pair: false, build: (p) => lmFlyer(p, lvl) };
}
for (const [id, comp] of Object.entries(LM_PARTS)) KIT[id] = { ...comp, set: LM };
for (const [setId, parts] of [['heavy', HEAVY_PARTS], ['spidersTanks', SPIDERS_TANKS_PARTS], ['humanoid', HUMANOID_PARTS], ['gladiator', GLAD_PARTS], ['hero', HERO_PARTS], ['simian', SIMIAN_PARTS], ['legendary', LEGENDARY_PARTS], ['sandpiper', SANDPIPER_PARTS], ['hexapod', HEXAPOD_PARTS], ['speedwalkers', SPEEDWALKER_PARTS]])
  for (const [id, comp] of Object.entries(parts)) KIT[id] = { ...comp, set: setId };

export const KIT_SAMPLES = [
  {
    name: 'Hex Tank', legs: 'hex_legs', torso: 'hex_tank_body',
  },
  {
    name: 'Hex Carrier', legs: 'hex_legs', torso: 'hex_carrier_body',
  },
  {
    name: 'Dart', legs: 'dart_legs', torso: 'dart_canopy', back: 'dart_thruster',
  },
  {
    name: 'Kestrel', legs: 'dart_legs', torso: 'kestrel_canopy', back: 'dart_thruster',
  },
  {
    name: 'SandPiper',
    legs: 'sandpiper_legs', torso: 'sandpiper_pod', back: 'sandpiper_pack', shoulderWeapon: 'sandpiper_rail',
  },
  {
    name: 'Simian',
    legs: 'sim_legs', torso: 'sim_torso', shoulders: 'sim_shoulders', arms: 'sim_arms',
  },
  {
    name: 'Vanguard-7',
    legs: 'legs_assault', torso: 'body_vanguard', shoulders: 'shoulder_plate', arms: 'arm_basic',
    back: 'back_vent', shoulderWeapon: 'sw_cannon', extras: ['extra_antenna'],
  },
  {
    name: 'Bulwark Bastion',
    legs: 'legs_heavy', torso: 'body_bulwark', shoulders: 'shoulder_dome', arms: 'arm_heavy',
    back: 'back_ammo', shield: 'shield_tower', extras: ['extra_sensor'],
  },
  {
    name: 'Chimera Frame',
    legs: 'legs_spider', torso: 'body_frame', shoulders: 'shoulder_rake', arms: 'arm_claw',
    back: 'back_reactor', shoulderWeapon: 'sw_lance', handWeapon: 'hw_gatling',
  },
  {
    name: 'Warlord Prime',
    legs: 'hv_legs_03', torso: 'hv_cockpit', shoulders: 'hv_shoulder_03',
    back: 'back_ammo', shoulderWeapon: 'hv_rockets_03', handWeapon: 'hv_flak2_05',
    extras: ['extra_sensor'],
  },
  {
    name: 'Venom Crawler',
    legs: 'st_spider_hvy', torso: 'st_cockpit_06', shoulders: 'st_shoulder_02',
    back: 'st_back_mount', handWeapon: 'st_twingun_04',
    extras: ['st_antenna_01'],
  },
  {
    name: 'Reaper Frame',
    legs: 'hu_walker_02', torso: 'hu_body_03', shoulders: 'hu_shoulder_05', arms: 'hu_arm_03',
    back: 'hu_backpack_07', handWeapon: 'hu_saw_01', shield: 'hu_eshield_02',
    extras: ['hu_antenna'],
  },
  {
    name: 'Razor Duelist',
    legs: 'hu_walker_03', torso: 'hu_body_02', shoulders: 'hu_shoulder_04', arms: 'hu_arm_02',
    back: 'hu_backpack_03', handWeapon: 'hu_shotgun_05', shield: 'hu_shield_03',
    extras: ['hu_bumper_01'],
  },
  {
    name: 'Scorpion Trike',
    legs: 'st_trike', torso: 'st_cockpit_04', back: 'st_back_09',
    handWeapon: 'st_grenade_03', extras: ['st_spoiler_03', 'st_antenna_02'],
  },
  {
    name: 'Iron Ronin',
    legs: 'legs_heavy', torso: 'body_centurion', shoulders: 'shoulder_rake', arms: 'arm_drill',
    back: 'back_radar', handWeapon: 'hw_blade', extras: ['extra_crest'],
  },
  {
    name: 'Saw Fiend',
    legs: 'hu_walker_03', torso: 'hu_body_02', shoulders: 'hu_shoulder_06', arms: 'hu_arm_02',
    back: 'hu_backpack_06', handWeapon: 'gl_buzzsaw_03', shield: 'gl_sawshield',
    extras: ['gl_trophy'],
  },
  {
    name: 'Arena Duelist',
    legs: 'hu_walker_02', torso: 'hu_body_02', shoulders: 'hu_shoulder_04', arms: 'hu_arm_03',
    back: 'hu_backpack_01', handWeapon: 'gl_gladius_02', shield: 'gl_spikeshield_03',
    extras: ['gl_trophy'],
  },
  {
    name: 'Fist Brawler',
    legs: 'hu_walker_03', torso: 'hu_body_03', shoulders: 'hu_shoulder_06', arms: 'gl_fist_03',
    back: 'hu_backpack_06', extras: ['hu_bumper_01'],
  },
  {
    name: 'Firestorm Prime',
    legs: 'hv_legs_02', torso: 'hv_cockpit', shoulders: 'hv_shoulder_03',
    back: 'hu_backpack_03', shoulderWeapon: 'gl_rocket_03', handWeapon: 'gl_flamer_03',
    extras: ['extra_sensor'],
  },
];

// mech classes: parts and walk settings. Walk values are multipliers on the
// base Moveen-style step (speed, turn, stride, lift, drop, bob, roll), so
// heavy classes step slower, deeper and wider than light ones.
// `hatch` is the cockpit hatch on the torso roof, in torso-frame metres:
// opening centre (x, z), size (w, d), roof height (deck) and torso front (front).
// The kit page uses it for dismount mode: the mech squats, the chest opens, and the pilot hops in.
export const MECH_CLASSES = [
  {
    id: 'scout', name: 'Scout', role: 'Recon',
    note: 'Light recon frame, quick short steps',
    hatch: { x: 0.50, z: -0.10, w: 0.42, d: 0.58, deck: 2.16, front: 1.62 },
    board: 'squat',
    walk: { speed: 1.15, turn: 1.15, stride: 0.95, lift: 1.05, drop: 0.95, bob: 1.15, roll: 1.2 },
    spec: {
      legs: 'lm_walker_01', torso: 'hero_scout_torso', shoulders: 'hero_scout_shoulders', back: 'hero_scout_back',
      handWeapon: 'hw_gatling',
    },
  },
  {
    id: 'brawler', name: 'Brawler', role: 'Melee',
    note: 'Close fighter with sword and buckler',
    hatch: { x: 0.68, z: -0.10, w: 0.42, d: 0.56, deck: 2.25, front: 0.92 },
    board: 'squat',
    walk: { speed: 1.1, turn: 1.25, stride: 1.0, lift: 1.05, drop: 1.05, bob: 1.1, roll: 1.15 },
    spec: {
      legs: 'hu_walker_02', torso: 'hero_brawler_torso', shoulders: 'hero_brawler_shoulders', arms: 'hu_arm_02',
      back: 'hero_brawler_back', handWeapon: 'gl_gladius_02', shield: 'gl_buckler',
    },
  },
  {
    id: 'guardian', name: 'Guardian', role: 'Shield wall',
    note: 'Tower shield and shock prod, steady heavy steps',
    hatch: { x: 1.08, z: 0.02, w: 0.46, d: 0.80, deck: 1.92, front: 1.28 },
    board: 'lift',
    walk: { speed: 0.8, turn: 0.8, stride: 0.95, lift: 0.85, drop: 1.05, bob: 0.85, roll: 0.75 },
    spec: {
      legs: 'hv_legs_01', torso: 'hero_guardian_torso', shoulders: 'hero_guardian_shoulders', arms: 'arm_heavy',
      back: 'hero_guardian_back', shield: 'shield_tower', handWeapon: 'gl_shockprod_02',
    },
  },
  {
    id: 'support', name: 'Support', role: 'Fire support',
    note: 'Rocket pod and flamer on a light walker',
    hatch: { x: 0.46, z: -0.08, w: 0.50, d: 0.64, deck: 2.26, front: 0.98 },
    board: 'zip',
    walk: { speed: 0.9, turn: 0.95, stride: 1.0, lift: 0.95, drop: 1.0, bob: 1.0, roll: 0.9 },
    spec: {
      legs: 'lm_walker_02', torso: 'hero_support_torso', shoulders: 'hero_support_shoulders', back: 'hero_support_back',
      shoulderWeapon: 'gl_rocket_04', handWeapon: 'gl_flamer_02',
    },
  },
  {
    id: 'juggernaut', name: 'Juggernaut', role: 'Assault',
    note: 'Heavy rockets and twin flak, slow deep stride',
    hatch: { x: 0.55, z: -0.35, w: 0.50, d: 0.50, deck: 2.51, front: 1.10 },
    board: 'squat',
    walk: { speed: 0.78, turn: 0.72, stride: 1.05, lift: 0.8, drop: 1.2, bob: 0.95, roll: 0.8 },
    spec: {
      legs: 'hv_legs_02', torso: 'hero_juggernaut_torso', shoulders: 'hero_juggernaut_shoulders', back: 'hero_juggernaut_back',
      shoulderWeapon: 'hv_rockets_03', handWeapon: 'hv_flak2_05',
    },
  },
  {
    id: 'colossus', name: 'Colossus', role: 'Siege',
    note: 'Siege frame with heavy flamer, spikeshield and rocket pod',
    hatch: { x: 0.34, z: -0.15, w: 0.46, d: 0.60, deck: 3.00, front: 1.10 },
    board: 'winch',
    walk: { speed: 0.65, turn: 0.6, stride: 1.1, lift: 0.75, drop: 1.3, bob: 1.0, roll: 0.7 },
    spec: {
      legs: 'hv_legs_03', torso: 'hero_colossus_torso', shoulders: 'hero_colossus_shoulders', back: 'hero_colossus_back',
      shoulderWeapon: 'gl_rocket_05', handWeapon: 'gl_heavy_flamer', shield: 'gl_spikeshield_03',
    },
  },
  {
    id: 'duelist', name: 'Duelist', role: 'Arena',
    note: 'Arena fighter with arm blades, chain blade and saw shield',
    hatch: { x: 0.68, z: -0.25, w: 0.34, d: 0.50, deck: 2.18, front: 0.85 },
    board: 'squat',
    walk: { speed: 1.05, turn: 1.2, stride: 1.05, lift: 1.15, drop: 0.9, bob: 1.05, roll: 1.25 },
    spec: {
      legs: 'hu_walker_03', torso: 'hero_duelist_torso', shoulders: 'hero_duelist_shoulders', arms: 'gl_armblade_02',
      back: 'hero_duelist_back', handWeapon: 'gl_chainblade', shield: 'gl_sawshield',
    },
  },
  {
    id: 'ripper', name: 'Ripper', role: 'Grappler',
    note: 'Simian frame grappler: lumbers on all fours, rears up to rip arms off with twin pincer claws',
    hatch: { x: 0.46, z: -0.12, w: 0.46, d: 0.56, deck: 2.25, front: 1.18 },
    board: 'squat',
    walk: { speed: 1.2, turn: 1.35, stride: 1.0, lift: 1.15, drop: 0.95, bob: 1.25, roll: 1.3 },
    sim: { range: 1.6, speed: 1.1, lean: 0.16 },
    spec: {
      legs: 'hero_ripper_legs', torso: 'hero_ripper_torso', shoulders: 'hero_ripper_shoulders', arms: 'hero_ripper_arms',
      back: 'hero_ripper_back',
    },
  },
  {
    id: 'sandpiper', name: 'SandPiper', role: 'Experimental',
    note: 'Fast two-legged pod walker. Press B to deploy: legs slow down, the pod extends, aim turns quick and the scope zooms in',
    hatch: { x: 0, z: -0.2, w: 0.58, d: 0.82, deck: 2.26, front: 1.98 },
    board: 'lift',
    walk: { speed: 2.6, turn: 1.6, stride: 1.2, lift: 1.1, drop: 1.0, bob: 1.1, roll: 1.1 },
    transform: {
      deployTime: 1.15, deployedSpeed: 0.36, deployedTurn: 0.42,
      compactAim: 1.6, deployedAim: 14, zoomFov: 24, focusFov: 7.5,
    },
    spec: {
      legs: 'sandpiper_legs', torso: 'sandpiper_pod', back: 'sandpiper_pack', shoulderWeapon: 'sandpiper_rail',
    },
  },
  {
    id: 'hex_tank', name: 'Hex Tank', role: 'Six-leg tank',
    note: 'Six Moveen-powered walking legs carry a low tank hull with a turret cannon and glass driver canopy',
    hatch: { x: 0.3, z: -0.45, w: 0.6, d: 0.8, deck: 2.2, front: 2.06 },
    board: 'lift',
    walk: { speed: 0.95, turn: 0.95, stride: 1.0, lift: 0.9, drop: 0.95, bob: 0.9, roll: 0.8 },
    spec: { legs: 'hex_legs', torso: 'hex_tank_body' },
  },
  {
    id: 'hex_carrier', name: 'Hex Carrier', role: 'Six-leg carrier',
    note: 'Six Moveen-powered walking legs carry a flat carrier hull with a glass wrap cab, twin cab guns and cargo bay',
    hatch: { x: 0, z: 0.45, w: 0.62, d: 0.78, deck: 1.65, front: 2.0 },
    board: 'lift',
    walk: { speed: 1.1, turn: 1.1, stride: 1.02, lift: 0.95, drop: 0.9, bob: 0.95, roll: 0.9 },
    spec: { legs: 'hex_legs', torso: 'hex_carrier_body' },
  },
  {
    id: 'dart', name: 'Dart', role: 'Speed walker',
    note: 'Long-legged sprint walker with a bubble glass canopy, dorsal fin and nose blaster',
    hatch: { x: 0, z: 0.25, w: 0.55, d: 0.72, deck: 1.68, front: 1.7 },
    board: 'lift',
    walk: { speed: 1.9, turn: 1.6, stride: 1.22, lift: 1.05, drop: 0.85, bob: 1.15, roll: 1.2 },
    spec: { legs: 'dart_legs', torso: 'dart_canopy', back: 'dart_thruster' },
  },
  {
    id: 'kestrel', name: 'Kestrel', role: 'Speed interceptor',
    note: 'Fast wide-body walker with a twin-seat glass canopy, swept wing pods, twin tail fins and twin nose blasters',
    hatch: { x: 0, z: 0.4, w: 0.64, d: 0.82, deck: 1.8, front: 1.78 },
    board: 'lift',
    walk: { speed: 1.7, turn: 1.4, stride: 1.25, lift: 1.0, drop: 0.9, bob: 1.15, roll: 1.25 },
    spec: { legs: 'dart_legs', torso: 'kestrel_canopy', back: 'dart_thruster' },
  },
];
const CLASS_BY_ID = Object.fromEntries(MECH_CLASSES.map((c) => [c.id, c]));

// Legendary armory: demo frames for the training range. Each spec equips legendary
// parts, so the mech fires the attached skills instead of CLASS_RANGE weapons.
export const LEGENDARY_CLASSES = [
  {
    id: 'lg_ronin', name: 'Kurogane Ronin', role: 'Legendary duelist', note: 'Katana and arm blades: Slice n Dice and Blade Dance',
    walk: { ...CLASS_BY_ID.duelist.walk },
    spec: { legs: 'lr_legs_charge', torso: 'body_centurion', shoulders: 'hero_duelist_shoulders', arms: 'lr_arm_katana', handWeapon: 'lr_katana' },
  },
  {
    id: 'lg_templar', name: 'Aegis Templar', role: 'Legendary guardian', note: 'Forcefield generator, Aegis shield and Twin Fang glaive',
    walk: { ...CLASS_BY_ID.guardian.walk },
    spec: { legs: 'hu_walker_02', torso: 'hero_guardian_torso', shoulders: 'hero_guardian_shoulders', back: 'lr_back_forcefield', shield: 'lr_shield_aegis', handWeapon: 'lr_glaive' },
  },
  {
    id: 'lg_titan', name: 'Omega Titan', role: 'Legendary siege', note: 'Stomper legs, void hammer, titan ward and Annihilator Ray',
    walk: { ...CLASS_BY_ID.colossus.walk },
    spec: { legs: 'lr_legs_stomp', torso: 'lr_torso_titan', shoulders: 'hero_colossus_shoulders', back: 'lr_back_reactor', handWeapon: 'lr_void_hammer', shoulderWeapon: 'lr_sw_annihilator' },
  },
  {
    id: 'lg_artillery', name: 'Hydra Artillery', role: 'Legendary fire support', note: 'Swarm launcher, Hydra shoulders, seeker rack and Hornet rack',
    walk: { ...CLASS_BY_ID.support.walk },
    spec: { legs: 'hv_legs_02', torso: 'hero_support_torso', shoulders: 'lr_shoulder_launchers', back: 'lr_back_swarm', handWeapon: 'lr_missile_launcher', shoulderWeapon: 'lr_sw_seeker' },
  },
  {
    id: 'lg_gunner', name: 'Storm Gunner', role: 'Legendary gunner', note: 'Twin rotary, storm shoulders, cyclone cannon, rail arm and drone',
    walk: { ...CLASS_BY_ID.scout.walk },
    spec: { legs: 'lm_walker_02', torso: 'hero_scout_torso', shoulders: 'lr_shoulder_storm', arms: 'lr_arm_rail', handWeapon: 'lr_twin_rotary', shoulderWeapon: 'lr_sw_cyclone', extras: ['lr_extra_drone'] },
  },
  {
    id: 'lg_pyre', name: 'Pyre Warden', role: 'Legendary flamer', note: 'Inferno projector, skyfire jets, furnace cockpit and ram shield',
    walk: { ...CLASS_BY_ID.brawler.walk },
    spec: { legs: 'hu_walker_02', torso: 'lr_torso_berserk', shoulders: 'hero_support_shoulders', back: 'lr_back_wings', handWeapon: 'lr_inferno', shield: 'lr_shield_ram' },
  },
  {
    id: 'lg_warden', name: 'Halo Warden', role: 'Legendary bulwark', note: 'Oracle cockpit, ion shoulders, forcefield, Aegis shield, halo and chain scythe',
    walk: { ...CLASS_BY_ID.juggernaut.walk },
    spec: { legs: 'legs_heavy', torso: 'lr_torso_oracle', shoulders: 'lr_shoulder_lances', back: 'lr_back_forcefield', shield: 'lr_shield_aegis', handWeapon: 'lr_chain_scythe', extras: ['lr_extra_halo'] },
  },
  {
    id: 'lg_halberdier', name: 'Storm Halberdier', role: 'Legendary shock troop', note: 'Gale halberd, pile arms and mirror shield',
    walk: { ...CLASS_BY_ID.brawler.walk },
    spec: { legs: 'legs_assault', torso: 'hero_brawler_torso', shoulders: 'hero_brawler_shoulders', arms: 'lr_arm_pile', handWeapon: 'lr_halberd', shield: 'lr_shield_mirror' },
  },
  {
    id: 'lg_nova', name: 'Nova Herald', role: 'Legendary plasma gunner', note: 'Nova plasma cannon with support shoulders',
    walk: { ...CLASS_BY_ID.support.walk },
    spec: { legs: 'legs_assault', torso: 'hero_support_torso', shoulders: 'hero_support_shoulders', handWeapon: 'lr_plasma_cannon' },
  },
  {
    id: 'lg_thunder', name: 'Thunder Bolt', role: 'Legendary sniper', note: 'Thunder railgun with scout shoulders',
    walk: { ...CLASS_BY_ID.scout.walk },
    spec: { legs: 'lm_walker_02', torso: 'hero_scout_torso', shoulders: 'hero_scout_shoulders', handWeapon: 'lr_railgun' },
  },
];

// slot order for spec parts; an equipped part with a skill uses the slot as its range muzzle key
const SPEC_KEYS = ['legs', 'torso', 'shoulders', 'arms', 'back', 'shoulderWeapon', 'handWeapon', 'shield'];
// skill record for an equipped part, or null
function partSkill(slot, id) {
  const comp = id && KIT[id];
  return comp && comp.skill ? { slot, partId: id, partName: comp.name, rarity: comp.rarity || null, ...comp.skill } : null;
}
// Skills granted by the parts in a spec, in slot order. Pure data, no baking.
export function specSkills(spec) {
  const out = [];
  for (const key of SPEC_KEYS) { const s = partSkill(key, spec[key]); if (s) out.push(s); }
  for (const id of spec.extras || []) { const s = partSkill('extra', id); if (s) out.push(s); }
  return out;
}

// Range config built from the equipped skills: every skill fires in turn.
export function skillRangeConfig(spec) {
  const skills = specSkills(spec);
  if (!skills.length) return null;
  const meleeOnly = skills.every((s) => s.kind === 'melee');
  return {
    prop: meleeOnly ? 'dummy' : 'target',
    kinds: skills.map((s) => s.kind),
    label: skills.map((s) => s.name).join(' + '),
    interval: skills.reduce((a, s) => a + (s.interval || 1), 0) / skills.length,
    skills,
  };
}

// ready-made mech specs for the level builders (ring and hub levels).
// main roles use the mech classes; special frames reuse kit parts or samples.
const kitSample = (name) => KIT_SAMPLES.find((s) => s.name === name);
const classSpec = (id) => CLASS_BY_ID[id].spec;
export const MECH_ROSTER = {
  champion: classSpec('colossus'),
  challenger: classSpec('duelist'),
  vanguard: classSpec('scout'),
  bulwark: classSpec('guardian'),
  ironclad: classSpec('juggernaut'),
  specter: classSpec('brawler'),
  display: classSpec('support'),
  stripped: { legs: 'legs_assault', torso: 'body_frame' },
  chimera: kitSample('Chimera Frame'),
  colossus: classSpec('colossus'),
  phantom: kitSample('Razor Duelist'),
  hammermill: {
    legs: 'hu_walker_03', torso: 'hu_body_03', shoulders: 'hu_shoulder_06', arms: 'gl_fist_03',
    back: 'hu_backpack_06', handWeapon: 'gl_maul_02', extras: ['hu_bumper_01'],
  },
  sawfiend: kitSample('Saw Fiend'),
  arena: classSpec('duelist'),
  firestorm: classSpec('support'),
  training: kitSample('Iron Ronin'),
  simian: kitSample('Simian'),
  sandpiper: classSpec('sandpiper'),
  hexTank: classSpec('hex_tank'),
  hexCarrier: classSpec('hex_carrier'),
  dart: classSpec('dart'),
  kestrel: classSpec('kestrel'),
};

// ---------------------------------------------------------------- baking ---
// one component -> { boxes, cyls, muzzles, sockets } in its own frame (pair parts give both sides)
export function bakeComponent(comp, id = null) {
  const sides = comp.pair ? [1, -1] : [comp.side ?? 1];
  const boxes = [], cyls = [], muzzles = [], sockets = [];
  for (const side of sides) {
    const p = new PartBuilder(side);
    comp.build(p);
    boxes.push(...p.boxes); cyls.push(...p.cyls);
    muzzles.push(...p.muzzles);
    sockets.push(...p.sockets);
  }
  // frozen explicit points from mech-muzzles.mjs when the build did not call p.muzzle/p.socket
  if (!muzzles.length && id && PART_MUZZLES[id]) {
    for (const m of PART_MUZZLES[id]) muzzles.push({ x: m.x, y: m.y, z: m.z, delay: m.delay || 0 });
  }
  if (!sockets.length && id && PART_SOCKETS[id]) {
    for (const [name, list] of Object.entries(PART_SOCKETS[id])) for (const s of list) sockets.push({ name, x: s.x, y: s.y, z: s.z });
  }
  return { boxes, cyls, muzzles, sockets };
}

// full mech from a spec: { legs, torso, shoulders, arms, back, shoulderWeapon, handWeapon, shield, extras[] }
export function assembleMech(spec) {
  const boxes = [], cyls = [], parts = [];
  const mechMuzzles = {}, mechSockets = {}, skills = [];
  const add = (key, id, lift = 0) => {
    const comp = KIT[id];
    if (!comp) throw new Error(`unknown kit part: ${id}`);
    const baked = bakeComponent(comp, id);
    for (const b of baked.boxes) boxes.push({ ...b, y: b.y + lift, part: id, spin: b.spin ? { ...b.spin, y: b.spin.y + lift } : null });
    for (const c of baked.cyls) cyls.push({ ...c, y0: c.y0 + lift, y1: c.y1 + lift, part: id });
    if (baked.muzzles.length) {
      const ms = baked.muzzles.map((m) => ({ x: m.x, y: m.y + lift, z: m.z, delay: m.delay || 0 }));
      mechMuzzles[id] = (mechMuzzles[id] || []).concat(ms);
    }
    if (baked.sockets.length) {
      const ss = baked.sockets.map((s) => ({ name: s.name, x: s.x, y: s.y + lift, z: s.z }));
      mechSockets[id] = (mechSockets[id] || []).concat(ss);
    }
    const skill = partSkill(key, id);
    if (skill) skills.push(skill);
    parts.push({ slot: key, id, name: comp.name, group: comp.group });
  };
  const legs = spec.legs ? KIT[spec.legs] : null;
  if (spec.legs && !legs) throw new Error(`unknown kit part: ${spec.legs}`);
  const mountY = legs ? (legs.mountY ?? 3.3) : 3.3;
  for (const slot of SPEC_KEYS) if (spec[slot]) add(slot, spec[slot], slot === 'legs' ? 0 : mountY);
  for (const id of spec.extras || []) add('extra', id, mountY);

  let height = 0, radius = 0;
  const r2 = (v) => Math.round(v * 100) / 100;
  for (const b of boxes) {
    if (b.y + b.h > height) height = b.y + b.h;
    const c = Math.cos(b.yaw), s = Math.sin(b.yaw);
    for (const lx of [-b.w / 2, b.w / 2]) for (const lz of [-b.d / 2, b.d / 2]) {
      const rr = Math.hypot(b.x + lx * c - lz * s, b.z + lx * s + lz * c);
      if (rr > radius) radius = rr;
    }
  }
  for (const c of cyls) {
    if (c.y1 > height) height = c.y1;
    const rr = Math.hypot(c.x, c.z) + c.r;
    if (rr > radius) radius = rr;
  }
  return { boxes, cyls, parts, height: r2(height), radius: r2(radius), mountY, muzzles: mechMuzzles, sockets: mechSockets, skills };
}

// Light runners: mech classes and range attack settings.
export const RUNNER_CLASSES = [
  { id: 'skitter', name: 'Skitter', role: 'Runner', note: 'Light Vulture pod, reverse-bent legs', walk: { speed: 1.35, turn: 1.3, stride: 0.9, lift: 1.1, drop: 0.9, bob: 1.2, roll: 1.25 }, spec: { legs: 'legs_runner_rev', torso: 'runner_pod_torso_light', shoulders: 'runner_pod_shoulders_light', back: 'runner_pod_back_light' } },
  { id: 'springhare', name: 'Springhare', role: 'Runner', note: 'Medium Vulture pod, extra-joint spring legs', walk: { speed: 1.3, turn: 1.2, stride: 0.95, lift: 1.15, drop: 0.85, bob: 1.15, roll: 1.2 }, spec: { legs: 'legs_runner_extra', torso: 'runner_pod_torso', shoulders: 'runner_pod_shoulders', back: 'runner_pod_back' } },
  { id: 'scissorstep', name: 'Scissorstep', role: 'Runner', note: 'Heavy Vulture pod, double-joint scissor legs', walk: { speed: 1.24, turn: 1.15, stride: 1.0, lift: 1.05, drop: 0.9, bob: 1.1, roll: 1.15 }, spec: { legs: 'legs_runner_both', torso: 'runner_pod_torso_heavy', shoulders: 'runner_pod_shoulders_heavy', back: 'runner_pod_back_heavy' } },
  { id: 'pistonjack', name: 'Pistonjack', role: 'Runner', note: 'Medium torso, asymmetric shoulder pods, extra-joint piston legs', walk: { speed: 1.2, turn: 1.1, stride: 1.0, lift: 1.0, drop: 0.95, bob: 1.05, roll: 1.1 }, spec: { legs: 'legs_runner_extra', torso: 'runner_pod_torso', shoulders: 'runner_pod_shoulders_asym', back: 'runner_pod_back' } },
  { id: 'needlefoot', name: 'Needlefoot', role: 'Runner', note: 'Light torso, asymmetric shoulder pods, reverse-bent needle legs', walk: { speed: 1.4, turn: 1.35, stride: 0.85, lift: 1.15, drop: 0.85, bob: 1.25, roll: 1.3 }, spec: { legs: 'legs_runner_rev', torso: 'runner_pod_torso_light', shoulders: 'runner_pod_shoulders_asym', back: 'runner_pod_back_light' } },
  { id: 'blinkstep', name: 'Blinkstep', role: 'Runner', note: 'Heavy torso, medium shoulder pod, double-joint hopper legs', walk: { speed: 1.32, turn: 1.25, stride: 0.9, lift: 1.1, drop: 0.9, bob: 1.2, roll: 1.25 }, spec: { legs: 'legs_runner_both', torso: 'runner_pod_torso_heavy', shoulders: 'runner_pod_shoulders', back: 'runner_pod_back_heavy' } },
];

// Runner range tuning: fast/light, hard/slow, double-hit and long-reach kicks.
export const RUNNER_RANGE = {
  skitter: { prop: 'dummy', kinds: ['melee'], label: 'Leg kick', interval: 0.7, dmg: 16, lunge: 0.75, strikes: 1, slash: '#ffe6a8' },
  springhare: { prop: 'dummy', kinds: ['melee'], label: 'Spring kick', interval: 0.95, dmg: 24, lunge: 0.8, strikes: 1, slash: '#ffd27a' },
  scissorstep: { prop: 'dummy', kinds: ['melee'], label: 'Scissor kick', interval: 1.0, dmg: 15, lunge: 0.85, strikes: 2, slash: '#ffc46b' },
  pistonjack: { prop: 'dummy', kinds: ['melee'], label: 'Piston kick', interval: 0.9, dmg: 28, lunge: 0.7, strikes: 1, slash: '#ff9f1c' },
  needlefoot: { prop: 'dummy', kinds: ['melee'], label: 'Needle kick', interval: 0.62, dmg: 12, lunge: 0.9, strikes: 1, slash: '#a8e6ff' },
  blinkstep: { prop: 'dummy', kinds: ['melee'], label: 'Double-joint kick', interval: 0.85, dmg: 12, lunge: 0.95, strikes: 2, slash: '#c9a8ff' },
};

// Training range attack settings for the 8 base classes (single source of truth).
export const CLASS_RANGE = {
  scout:      { prop: 'target', kinds: ['gun'], label: 'Gatling gun', interval: 0.7, rounds: 5, dmg: 7 },
  brawler:    { prop: 'dummy', kinds: ['melee'], label: 'Gladius sword', interval: 0.95, dmg: 22, lunge: 0.62, strikes: 1, slash: '#ffe6a8' },
  guardian:   { prop: 'dummy', kinds: ['melee'], label: 'Shock prod', interval: 1.2, dmg: 24, lunge: 0.5, strikes: 1, slash: '#9fe9ff', arc: true },
  support:    { prop: 'target', kinds: ['rocket', 'flame'], label: 'Rocket pod + flamer', interval: 1.3, rockets: 2, flame: 1.7 },
  juggernaut: { prop: 'target', kinds: ['rocket', 'gun'], label: 'Rocket pod + twin flak', interval: 1.35, rockets: 3, rounds: 4, dmg: 8 },
  colossus:   { prop: 'target', kinds: ['rocket', 'flame'], label: 'Heavy rockets + flamer', interval: 1.55, rockets: 2, flame: 2.1 },
  duelist:    { prop: 'dummy', kinds: ['melee'], label: 'Chain blade + arm blade', interval: 0.9, dmg: 12, lunge: 0.95, strikes: 2, slash: '#ffd27a' },
  ripper:     { prop: 'dummy', kinds: ['melee'], label: 'Pincer claws', interval: 1.05, dmg: 28, lunge: 0.55, strikes: 1, slash: '#ffc46b', both: true },
  sandpiper:  { prop: 'target', kinds: ['gun'], label: 'Focus rail', interval: 1.15, rounds: 1, dmg: 38, slot: 'shoulder' },
  hex_tank:   { prop: 'target', kinds: ['gun'], label: 'Turret cannon', interval: 1.15, rounds: 3, dmg: 12, slot: 'torso' },
  hex_carrier:{ prop: 'target', kinds: ['gun'], label: 'Twin cab guns', interval: 0.8, rounds: 4, dmg: 7, slot: 'torso' },
  dart:       { prop: 'target', kinds: ['gun'], label: 'Nose blaster', interval: 0.58, rounds: 3, dmg: 6, slot: 'torso' },
  kestrel:    { prop: 'target', kinds: ['gun'], label: 'Twin nose blasters', interval: 0.68, rounds: 4, dmg: 6, slot: 'torso' },
};

// Check every kit part: valid materials, finite numbers, sane sizes, a muzzle, and
// every class/runner slot points at a real part. Returns { ok, errors }.
export function validateKit() {
  const errors = [];
  const knownMats = new Set([...Object.keys(MAT_COLORS), ...GLASS_MATS]);
  const knownGroups = new Set(KIT_GROUPS.map((g) => g.id));
  const fin = (n) => typeof n === 'number' && Number.isFinite(n);
  const seenMats = new Set();
  for (const [id, comp] of Object.entries(KIT)) {
    if (!comp || typeof comp.build !== 'function') { errors.push(`${id}: missing build function`); continue; }
    if (!knownGroups.has(comp.group)) errors.push(`${id}: unknown group ${comp.group}`);
    let baked;
    try { baked = bakeComponent(comp, id); } catch (e) { errors.push(`${id}: build threw: ${e.message}`); continue; }
    for (const b of baked.boxes) {
      if (!knownMats.has(b.mat)) errors.push(`${id}: unknown material ${b.mat}`);
      seenMats.add(b.mat);
      if (![b.x, b.y, b.z, b.w, b.h, b.d, b.yaw].every(fin)) errors.push(`${id}: non-finite box value`);
      if (!(b.w > 0 && b.h > 0 && b.d > 0)) errors.push(`${id}: box size must be positive`);
    }
    for (const c of baked.cyls) {
      if (!knownMats.has(c.mat)) errors.push(`${id}: unknown material ${c.mat}`);
      seenMats.add(c.mat);
      if (![c.x, c.z, c.r, c.y0, c.y1].every(fin)) errors.push(`${id}: non-finite cylinder value`);
      if (!(c.r > 0) || !(c.y1 > c.y0)) errors.push(`${id}: bad cylinder size/range`);
    }
    if (!baked.boxes.length && !baked.cyls.length) errors.push(`${id}: empty geometry`);
    if (!baked.muzzles.length) errors.push(`${id}: missing muzzle point`);
    for (const m of baked.muzzles) if (![m.x, m.y, m.z].every(fin)) errors.push(`${id}: non-finite muzzle`);
    if (comp.rarity === 'legendary' && !comp.skill) errors.push(`${id}: legendary part without a skill`);
    if (comp.skill) {
      const s = comp.skill;
      if (!s.id || !s.name || !s.desc) errors.push(`${id}: skill needs id, name and desc`);
      if (!SKILL_KINDS.has(s.kind)) errors.push(`${id}: unknown skill kind ${s.kind}`);
      for (const k of ['dmg', 'strikes', 'rounds', 'rockets', 'flame', 'interval', 'lunge']) if (s[k] !== undefined && !fin(s[k])) errors.push(`${id}: non-finite skill ${k}`);
      if (!SKILL_SLOTS.has(s.slot)) errors.push(`${id}: unknown skill slot ${s.slot}`);
    }
  }
  const checkSpec = (kind, cls) => {
    if (!cls || !cls.spec) { errors.push(`${kind} ${cls?.id}: missing spec`); return; }
    if (kind !== 'legendary' && !CLASS_RANGE[cls.id] && !RUNNER_RANGE[cls.id]) errors.push(`${kind} ${cls.id}: missing range config`);
    for (const [slot, id] of Object.entries(cls.spec)) {
      if (slot === 'extras') { for (const e of id) if (!KIT[e]) errors.push(`${kind} ${cls.id}: unknown extra ${e}`); continue; }
      if (!KIT[id]) errors.push(`${kind} ${cls.id}: unknown ${slot} part ${id}`);
    }
  };
  for (const c of MECH_CLASSES) checkSpec('class', c);
  for (const c of RUNNER_CLASSES) checkSpec('runner', c);
  for (const c of LEGENDARY_CLASSES) {
    checkSpec('legendary', c);
    if (!specSkills(c.spec).length) errors.push(`legendary ${c.id}: no skills`);
    if (!skillRangeConfig(c.spec)) errors.push(`legendary ${c.id}: no range config`);
  }
  return { ok: errors.length === 0, errors, parts: Object.keys(KIT).length, materials: seenMats.size };
}

// Check every runner class uses real kit parts and a unique pod silhouette.
export function validateRunnerKit() {
  const errors = [];
  const seen = new Map();
  for (const cls of RUNNER_CLASSES) {
    for (const slot of ['legs', 'torso', 'shoulders', 'back']) {
      const id = cls.spec[slot];
      if (!id || !KIT[id]) errors.push(`${cls.id}: unknown ${slot} part ${id}`);
    }
    const key = ['torso', 'shoulders', 'back'].map((s) => cls.spec[s]).join('|');
    if (seen.has(key)) errors.push(`${cls.id}: same pod silhouette as ${seen.get(key)}`);
    seen.set(key, cls.id);
  }
  return { ok: errors.length === 0, errors };
}
