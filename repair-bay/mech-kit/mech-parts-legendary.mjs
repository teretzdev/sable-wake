/* Legendary parts: each one carries a `skill` that gives the mech a special
   attack when the part is equipped (see assembleMech in mech-components.mjs).
   Same frames as every other kit part. `skill.slot` is the range muzzle key:
   hand, shoulder, arms, legs, shoulders, back, torso, shield, extra. */

import { bipedLegs } from './mech-part-helpers.mjs';

const P = 'mech_light', S = 'mech_steel', F = 'mech_frame', D = 'mech_dark', H = 'mech_hazard', R = 'mech_red', B = 'mech_blue';

// upward spike: stacked boxes that taper to a point
function spike(p, mat, x, y, z, w, d, h, steps = 4) {
  for (let i = 0; i < steps; i++) {
    const k = 1 - (i / steps) * 0.8;
    p.box(mat, x, y + (h * i) / steps, z, w * k, (h / steps) * 1.14, d * k);
  }
}

export const LEGENDARY_PARTS = {
  // ===== HAND WEAPONS =====
  lr_katana: {
    group: 'handWeapon', name: 'Kurogane katana', note: 'Long curved blade, wrapped grip, glowing edge', pair: false,
    rarity: 'legendary',
    skill: { id: 'slice_n_dice', name: 'Slice n Dice', desc: 'Four fast cuts in one swing.', kind: 'melee', slot: 'hand', strikes: 4, dmg: 8, interval: 0.9, lunge: 0.95, slash: '#ffe6a8' },
    build: (p) => {
      p.box('metal_dark', 1.78, -1.35, 0.25, 0.3, 0.32, 1.1);
      p.box(H, 1.78, -1.46, 0.85, 0.78, 0.14, 0.16);
      p.box(P, 1.78, -1.3, 2.05, 0.12, 0.62, 2.3);
      p.box(P, 1.78, -1.3, 3.55, 0.11, 0.56, 0.9, 0.12);
      p.box('screen', 1.78, -1.0, 2.6, 0.14, 0.07, 1.1);
      p.socket('grip', 1.78, -1.2, 0.25);
      p.muzzle(1.78, -1.04, 4.02);
    },
  },
  lr_glaive: {
    group: 'handWeapon', name: 'Twin Fang glaive', note: 'Polearm with twin curved blades', pair: false,
    rarity: 'legendary',
    skill: { id: 'twin_fang', name: 'Twin Fang', desc: 'Two heavy strikes in one attack.', kind: 'melee', slot: 'hand', strikes: 2, dmg: 22, interval: 1.0, lunge: 0.85, slash: '#a8e6ff' },
    build: (p) => {
      p.box('metal_dark', 1.78, -1.3, 1.6, 0.26, 0.26, 3.4);
      p.box(H, 1.78, -1.36, 0.3, 0.34, 0.34, 0.2);
      p.box(P, 1.78, -1.3, 3.5, 0.14, 0.42, 0.6);
      p.box(P, 1.78, -0.95, 3.85, 0.12, 0.75, 1.0);
      p.box(P, 1.78, -1.72, 3.8, 0.12, 0.6, 0.85);
      p.box('screen', 1.78, -0.95, 4.15, 0.15, 0.08, 0.4);
      p.socket('grip', 1.78, -1.2, 0.3);
      p.muzzle(1.78, -0.6, 4.35);
    },
  },
  lr_halberd: {
    group: 'handWeapon', name: 'Storm halberd', note: 'Axe blade, top spike and back hook', pair: false,
    rarity: 'legendary',
    skill: { id: 'gale_combo', name: 'Gale Combo', desc: 'Two wide strikes with a shock arc.', kind: 'melee', slot: 'hand', strikes: 2, dmg: 24, interval: 1.1, lunge: 0.8, slash: '#9fe9ff', arc: true },
    build: (p) => {
      p.box('metal_dark', 1.78, -1.3, 1.55, 0.26, 0.26, 3.3);
      p.box(H, 1.78, -1.36, 0.3, 0.34, 0.34, 0.2);
      p.box(P, 1.78, -0.85, 3.05, 0.14, 0.9, 1.3);
      p.box(H, 1.78, -0.5, 3.05, 0.16, 0.16, 1.0);
      p.box('metal', 1.78, -1.32, 3.4, 0.2, 0.2, 0.9);
      p.box(P, 1.78, -1.62, 3.0, 0.12, 0.5, 0.8);
      p.box('screen', 1.78, -0.42, 3.45, 0.18, 0.07, 0.5);
      p.socket('grip', 1.78, -1.2, 0.3);
      p.muzzle(1.78, -1.22, 3.85);
    },
  },
  lr_chain_scythe: {
    group: 'handWeapon', name: 'Reaper chain scythe', note: 'Long shaft, curved blade and saw teeth', pair: false,
    rarity: 'legendary',
    skill: { id: 'reap', name: 'Reap', desc: 'Three sweeping cuts.', kind: 'melee', slot: 'hand', strikes: 3, dmg: 14, interval: 0.95, lunge: 0.9, slash: '#ffc46b' },
    build: (p) => {
      p.box('metal_dark', 1.78, -1.3, 1.5, 0.24, 0.24, 3.4);
      p.box(H, 1.78, -1.36, 0.25, 0.32, 0.32, 0.2);
      p.box(S, 1.78, -0.75, 3.5, 0.16, 0.5, 1.5);
      p.box(S, 1.78, -0.35, 4.0, 0.14, 0.45, 1.0);
      p.box(D, 1.78, -0.52, 3.3, 0.18, 0.16, 1.1);
      for (const z of [3.0, 3.3, 3.6, 3.9]) p.box('metal', 1.78, -0.86, z, 0.12, 0.16, 0.16);
      p.box('screen', 1.78, -0.56, 3.7, 0.18, 0.06, 0.8);
      p.socket('grip', 1.78, -1.2, 0.3);
      p.muzzle(1.78, -0.14, 4.5);
    },
  },
  lr_plasma_cannon: {
    group: 'handWeapon', name: 'Nova plasma cannon', note: 'Coiled energy barrel with a hot lens', pair: false,
    rarity: 'legendary',
    skill: { id: 'nova_beam', name: 'Nova Beam', desc: 'A hot plasma beam burns the target.', kind: 'beam', slot: 'hand', dmg: 26, interval: 1.5, color: '#7fe8ff' },
    build: (p) => {
      p.box(D, 1.72, -1.55, 0.75, 0.55, 0.55, 1.2);
      p.box(S, 1.72, -1.5, 0.2, 0.42, 0.44, 0.5);
      p.box('metal_dark', 1.72, -1.32, 1.65, 0.22, 0.24, 1.6);
      for (const z of [1.4, 1.8, 2.2]) p.box(H, 1.72, -1.42, z, 0.42, 0.5, 0.14);
      p.box('screen', 1.72, -1.34, 2.46, 0.3, 0.3, 0.08);
      p.box('spark', 1.72, -1.26, 2.5, 0.14, 0.14, 0.04);
      p.socket('grip', 1.72, -1.25, 0.25);
      p.muzzle(1.72, -1.19, 2.52);
    },
  },
  lr_railgun: {
    group: 'handWeapon', name: 'Thunder railgun', note: 'Twin long rails with four coils', pair: false,
    rarity: 'legendary',
    skill: { id: 'rail_shot', name: 'Rail Shot', desc: 'A long rail slug punches a hole.', kind: 'beam', slot: 'hand', dmg: 34, interval: 1.85, color: '#c9a8ff' },
    build: (p) => {
      p.box(D, 1.72, -1.5, 0.7, 0.55, 0.6, 1.3);
      p.box(S, 1.72, -1.42, 0.2, 0.4, 0.44, 0.5);
      for (const s of [-1, 1]) p.box('metal_dark', 1.72 + s * 0.13, -1.4, 2.6, 0.12, 0.2, 3.4);
      for (const z of [1.4, 2.2, 3.0, 3.8]) p.box(H, 1.72, -1.32, z, 0.48, 0.36, 0.16);
      p.box('screen', 1.72, -1.38, 4.34, 0.14, 0.14, 0.08);
      p.socket('grip', 1.72, -1.25, 0.25);
      p.muzzle(1.72, -1.31, 4.38);
    },
  },
  lr_missile_launcher: {
    group: 'handWeapon', name: 'Swarm missile launcher', note: 'Six-tube box launcher, rippled fire', pair: false,
    rarity: 'legendary',
    skill: { id: 'swarm_volley', name: 'Swarm Volley', desc: 'Six missiles leave the tubes in a ripple.', kind: 'rocket', slot: 'hand', rockets: 6, dmg: 10, interval: 1.5 },
    build: (p) => {
      p.box(S, 1.72, -1.9, 0.85, 0.75, 0.75, 1.6);
      p.box(D, 1.72, -1.9, 1.69, 0.8, 0.8, 0.1);
      p.box(H, 1.72, -2.05, 0.4, 0.3, 0.3, 0.5);
      let k = 0;
      for (const ry of [-1.78, -1.32]) for (const dx of [-0.22, 0, 0.22]) {
        p.box(H, 1.72 + dx, ry, 1.8, 0.18, 0.18, 0.08);
        p.box(D, 1.72 + dx, ry + 0.04, 1.835, 0.1, 0.1, 0.06);
        p.muzzle(1.72 + dx, ry + 0.09, 1.87, k * 0.07);
        k++;
      }
      p.socket('grip', 1.72, -1.4, 0.3);
    },
  },
  lr_twin_rotary: {
    group: 'handWeapon', name: 'Twin rotary', note: 'Two stacked barrel clusters on a heavy body', pair: false,
    rarity: 'legendary',
    skill: { id: 'bullet_storm', name: 'Bullet Storm', desc: 'A long burst of rotary fire.', kind: 'gun', slot: 'hand', rounds: 10, dmg: 6, interval: 1.0 },
    build: (p) => {
      p.box(D, 1.72, -1.62, 0.7, 0.62, 0.7, 1.1);
      for (const ry of [-1.48, -1.18]) for (const dx of [-0.15, 0.15]) p.box('metal', 1.72 + dx, ry, 2.0, 0.12, 0.12, 1.6);
      p.box(H, 1.72, -1.52, 1.3, 0.66, 0.62, 0.16);
      p.box(H, 1.72, -1.52, 2.25, 0.6, 0.56, 0.12);
      p.box(D, 1.72, -1.4, 2.86, 0.5, 0.42, 0.12);
      p.box(S, 1.72, -2.05, 0.45, 0.4, 0.4, 0.5);
      p.box('screen', 1.72, -1.36, 2.925, 0.2, 0.12, 0.05);
      p.socket('grip', 1.72, -1.4, 0.25);
      p.muzzle(1.72, -1.3, 2.96);
    },
  },
  lr_inferno: {
    group: 'handWeapon', name: 'Inferno projector', note: 'Twin fuel tanks and a wide flame nozzle', pair: false,
    rarity: 'legendary',
    skill: { id: 'inferno', name: 'Inferno', desc: 'A wide cone of burning fuel.', kind: 'flame', slot: 'hand', flame: 2.2, dmg: 20, interval: 1.5 },
    build: (p) => {
      p.box(D, 1.72, -1.55, 0.65, 0.55, 0.6, 1.0);
      for (const s of [-1, 1]) {
        p.cyl(H, 1.72 + s * 0.32, 0.35, 0.16, -1.95, -1.25, 12);
        p.cyl(D, 1.72 + s * 0.32, 0.35, 0.17, -1.72, -1.6, 12);
      }
      p.box('metal_dark', 1.72, -1.42, 1.5, 0.26, 0.26, 1.1);
      p.box('metal', 1.72, -1.68, 2.18, 0.5, 0.5, 0.28);
      p.box('spark', 1.72, -1.48, 2.36, 0.16, 0.16, 0.08);
      p.socket('grip', 1.72, -1.25, 0.2);
      p.muzzle(1.72, -1.4, 2.41);
    },
  },
  lr_void_hammer: {
    group: 'handWeapon', name: 'Void hammer', note: 'Huge head with a glowing gravity core', pair: false,
    rarity: 'legendary',
    skill: { id: 'gravity_slam', name: 'Gravity Slam', desc: 'A shockwave that shakes the ground.', kind: 'nova', slot: 'hand', dmg: 38, interval: 1.9, color: '#b58cff' },
    build: (p) => {
      p.box('metal_dark', 1.9, -1.3, 0.9, 0.3, 0.3, 1.8);
      p.box(F, 1.9, -1.95, 2.35, 1.4, 1.5, 1.0);
      p.box(D, 1.9, -1.9, 2.86, 1.2, 1.3, 0.12);
      p.box('screen', 1.9, -1.45, 2.95, 0.6, 0.6, 0.1);
      p.box('spark', 1.9, -1.3, 3.02, 0.3, 0.3, 0.08);
      p.box(H, 1.9, -1.35, 1.85, 1.5, 0.14, 0.16);
      p.socket('grip', 1.9, -1.2, 0.3);
      p.muzzle(1.9, -1.2, 3.06);
    },
  },
  // ===== ARMS (pair) =====
  lr_arm_katana: {
    group: 'arms', name: 'Blade dancer arms', note: 'Forearm blades with glowing edges', pair: true,
    rarity: 'legendary',
    skill: { id: 'blade_dance', name: 'Blade Dance', desc: 'Both arm blades cut three times each.', kind: 'melee', slot: 'arms', both: true, strikes: 3, dmg: 10, interval: 0.9, lunge: 0.8, slash: '#ffe6a8' },
    build: (p) => {
      p.box(S, 1.72, 0.85, 0, 0.85, 0.8, 1.15);
      p.box(D, 1.72, 0.4, 0, 0.7, 0.45, 0.8);
      p.box(S, 1.72, -1.2, 0.05, 0.9, 1.0, 1.0);
      p.box(H, 1.72, -1.3, 0.05, 0.96, 0.14, 1.06);
      p.box(P, 1.72, -1.3, 1.45, 0.12, 0.55, 1.8);
      p.box('screen', 1.72, -0.98, 1.45, 0.14, 0.07, 1.5);
      p.box(P, 1.72, -1.2, 2.55, 0.1, 0.3, 0.5);
      p.socket('mount', 1.72, 0.9, 0);
      p.muzzle(1.72, -1.05, 2.8);
    },
  },
  lr_arm_rail: {
    group: 'arms', name: 'Siege arm cannon', note: 'Twin rail forearm with three coils', pair: true,
    rarity: 'legendary',
    skill: { id: 'twin_lance', name: 'Twin Lance', desc: 'Arm cannons fire a long beam.', kind: 'beam', slot: 'arms', dmg: 22, interval: 1.4, color: '#9fd9ff' },
    build: (p) => {
      p.box(S, 1.72, 0.85, 0, 0.9, 0.85, 1.2);
      p.box(D, 1.72, -1.2, 0.15, 1.0, 1.1, 1.2);
      for (const s of [-1, 1]) p.box('metal_dark', 1.72 + s * 0.2, -1.5, 1.5, 0.14, 0.2, 2.2);
      for (const z of [0.8, 1.3, 1.8]) p.box(H, 1.72, -1.42, z, 0.62, 0.42, 0.16);
      p.box('screen', 1.72, -1.42, 2.64, 0.44, 0.24, 0.08);
      p.socket('mount', 1.72, 0.9, 0);
      p.muzzle(1.72, -1.3, 2.68);
    },
  },
  lr_arm_pile: {
    group: 'arms', name: 'Pile bunker arms', note: 'Heavy forearm with a piston ram', pair: true,
    rarity: 'legendary',
    skill: { id: 'pile_breaker', name: 'Pile Breaker', desc: 'Both piston rams drive the target back.', kind: 'melee', slot: 'arms', both: true, strikes: 2, dmg: 20, interval: 1.25, lunge: 0.7, slash: '#ffd27a' },
    build: (p) => {
      p.box(S, 1.72, 0.85, 0, 0.9, 0.85, 1.2);
      p.box(S, 1.72, -1.25, 0.2, 1.0, 1.15, 1.3);
      p.box(H, 1.72, -1.35, 0.2, 1.06, 0.16, 1.36);
      p.box(D, 1.72, -1.62, 1.2, 0.52, 0.52, 0.9);
      p.box('metal', 1.72, -1.86, 1.85, 0.32, 0.32, 0.7);
      p.box(H, 1.72, -1.82, 2.35, 0.24, 0.24, 0.4);
      p.box('spark', 1.72, -1.74, 2.56, 0.14, 0.14, 0.06);
      p.socket('mount', 1.72, 0.9, 0);
      p.muzzle(1.72, -1.7, 2.59);
    },
  },

  // ===== BACKPACKS =====
  lr_back_forcefield: {
    group: 'back', name: 'Aegis forcefield generator', note: 'Glowing core inside a field emitter frame', pair: false,
    rarity: 'legendary',
    skill: { id: 'force_barrier', name: 'Force Barrier', desc: 'A dome blocks hits, then pulses outward.', kind: 'barrier', slot: 'back', dmg: 12, interval: 1.7, color: '#7fd8ff' },
    build: (p) => {
      p.box(F, 0, 1.0, -1.0, 1.7, 1.2, 0.5);
      p.box(D, 0, 1.2, -1.32, 0.8, 0.8, 0.2);
      p.box('screen', 0, 1.35, -1.44, 0.5, 0.5, 0.08);
      p.box('spark', 0, 1.52, -1.49, 0.2, 0.2, 0.06);
      p.box(H, 0, 2.1, -1.0, 1.4, 0.14, 0.5);
      p.box(H, 0, 0.95, -1.0, 1.4, 0.14, 0.5);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.82, 1.15, -1.05, 0.16, 1.0, 0.5);
        p.box('spark', s * 0.82, 1.6, -1.32, 0.2, 0.2, 0.08);
      }
      p.socket('exhaust', 0, 1.4, -1.0);
      p.muzzle(0, 1.5, -0.75);
    },
  },
  lr_back_swarm: {
    group: 'back', name: 'Hornet drone rack', note: 'Twin launch pods and a rack on the back', pair: false,
    rarity: 'legendary',
    skill: { id: 'hornet_swarm', name: 'Hornet Swarm', desc: 'Five micro-missiles fan out.', kind: 'rocket', slot: 'back', rockets: 5, dmg: 8, interval: 1.4 },
    build: (p) => {
      p.box(F, 0, 1.1, -1.0, 1.9, 1.0, 0.55);
      p.box(S, 0, 2.1, -1.05, 1.7, 0.25, 0.6);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.55, 1.35, -1.35, 0.65, 0.75, 0.6);
        p.box(H, s * 0.48, 1.38, -0.72, 0.2, 0.2, 0.06);
        p.box(D, s * 0.48, 1.43, -0.7, 0.11, 0.11, 0.05);
        p.box('spark', s * 0.55, 2.1, -1.36, 0.24, 0.08, 0.08);
        p.muzzle(s * 0.48, 1.485, -0.66, s < 0 ? 0.1 : 0);
      }
      p.socket('exhaust', 0, 1.5, -1.0);
    },
  },
  lr_back_reactor: {
    group: 'back', name: 'Overdrive reactor', note: 'Finned core with hot vent fins', pair: false,
    rarity: 'legendary',
    skill: { id: 'core_overload', name: 'Core Overload', desc: 'Vents the core in a hot shockwave.', kind: 'nova', slot: 'back', dmg: 30, interval: 2.0, color: '#ff8a3a' },
    build: (p) => {
      p.box(D, 0, 0.95, -1.02, 1.8, 1.5, 0.6);
      p.box(S, 0, 2.45, -1.02, 1.5, 0.2, 0.65);
      p.box('screen', 0, 1.35, -1.4, 0.9, 0.9, 0.12);
      p.box(H, 0, 1.72, -1.46, 1.1, 0.14, 0.08);
      for (let i = 0; i < 3; i++) p.box(F, 0, 1.0 + i * 0.45, -1.55, 1.2, 0.12, 0.2);
      p.box('spark', 0, 2.65, -1.05, 0.4, 0.2, 0.4);
      p.socket('exhaust', 0, 1.5, -1.0);
      p.muzzle(0, 1.5, -0.69);
    },
  },
  lr_back_wings: {
    group: 'back', name: 'Skyfire jump jets', note: 'Twin thruster cans with swept wing plates', pair: false,
    rarity: 'legendary',
    skill: { id: 'skyfire_salvo', name: 'Skyfire Salvo', desc: 'Four air-to-ground rockets.', kind: 'rocket', slot: 'back', rockets: 4, dmg: 13, interval: 1.5 },
    build: (p) => {
      p.box(D, 0, 1.0, -1.0, 1.6, 1.1, 0.5);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.62, 1.3, -1.35, 0.5, 1.1, 0.6);
        p.cyl(D, s * 0.62, -1.55, 0.28, 0.55, 1.05, 14);
        p.cyl('screen', s * 0.62, -1.55, 0.2, 0.47, 0.56, 14);
        p.box(S, s * 0.9, 1.9, -1.2, 0.16, 0.7, 1.3, -s * 0.35);
        p.box(P, s * 1.12, 2.55, -1.6, 0.12, 0.4, 0.7, -s * 0.45);
      }
      p.box(B, 0, 2.1, -1.0, 1.3, 0.16, 0.45);
      p.box(H, 0, 1.0, -1.22, 0.8, 0.16, 0.1);
      p.socket('exhaust', 0, 1.5, -1.0);
      p.muzzle(0, 2.35, -0.55);
    },
  },
  // ===== SHOULDERS (pair) =====
  lr_shoulder_launchers: {
    group: 'shoulders', name: 'Hydra shoulder launchers', note: 'Six-tube pod in place of the pauldron', pair: true,
    rarity: 'legendary',
    skill: { id: 'hydra_salvo', name: 'Hydra Salvo', desc: 'Six shoulder missiles ripple out.', kind: 'rocket', slot: 'shoulders', rockets: 6, dmg: 9, interval: 1.5 },
    build: (p) => {
      p.box(F, 1.85, 1.05, 0, 0.7, 0.7, 1.1);
      p.box(S, 2.05, 1.9, 0.1, 0.8, 0.65, 1.5);
      p.box(D, 2.05, 1.9, 0.88, 0.84, 0.7, 0.08);
      let k = 0;
      for (const ry of [2.08, 2.34]) for (const dx of [-0.24, 0, 0.24]) {
        p.box(H, 2.05 + dx, ry, 0.93, 0.16, 0.16, 0.06);
        p.box(D, 2.05 + dx, ry + 0.04, 0.96, 0.09, 0.09, 0.05);
        p.muzzle(2.05 + dx, ry + 0.085, 0.985, k * 0.05);
        k++;
      }
      p.box(H, 2.05, 2.6, 0.1, 0.5, 0.12, 0.9);
      p.socket('mount', 1.9, 1.2, 0);
    },
  },
  lr_shoulder_lances: {
    group: 'shoulders', name: 'Ion shoulder lances', note: 'Long coil barrel on a shoulder housing', pair: true,
    rarity: 'legendary',
    skill: { id: 'ion_lance', name: 'Ion Lance', desc: 'Twin ion beams from the shoulders.', kind: 'beam', slot: 'shoulders', dmg: 24, interval: 1.6, color: '#8fd0ff' },
    build: (p) => {
      p.box(F, 1.9, 1.1, 0, 0.7, 0.8, 1.2);
      p.box(D, 2.05, 2.15, 0.0, 0.75, 0.6, 1.2);
      p.box('metal_dark', 2.05, 2.3, 1.15, 0.2, 0.2, 1.3);
      for (const z of [0.8, 1.2, 1.6]) p.box(H, 2.05, 2.24, z, 0.42, 0.32, 0.14);
      p.box('screen', 2.05, 2.32, 1.83, 0.16, 0.16, 0.06);
      p.socket('mount', 1.9, 1.2, 0);
      p.muzzle(2.05, 2.4, 1.86);
    },
  },
  lr_shoulder_storm: {
    group: 'shoulders', name: 'Storm bolter shoulders', note: 'Twin-barrel shoulder gun with sight', pair: true,
    rarity: 'legendary',
    skill: { id: 'storm_bolter', name: 'Storm Bolter', desc: 'A hail of shoulder shells.', kind: 'gun', slot: 'shoulders', rounds: 8, dmg: 6, interval: 1.0 },
    build: (p) => {
      p.box(F, 1.9, 1.1, 0, 0.7, 0.7, 1.1);
      p.box(D, 2.05, 2.1, 0, 0.72, 0.62, 1.3);
      for (const s of [-1, 1]) p.box('metal', 2.05 + s * 0.16, 2.35, 1.45, 0.14, 0.14, 1.6);
      p.box(H, 2.05, 2.3, 0.85, 0.56, 0.36, 0.16);
      p.box('screen', 2.05, 2.44, 1.9, 0.2, 0.08, 0.3);
      p.socket('mount', 1.9, 1.2, 0);
      p.muzzle(1.89, 2.42, 2.25, 0);
      p.muzzle(2.21, 2.42, 2.25, 0.07);
    },
  },

  // ===== SHOULDER WEAPONS =====
  lr_sw_seeker: {
    group: 'shoulderWeapon', name: 'Seeker missile rack', note: 'Six-tube rack with a tall mount', pair: false,
    rarity: 'legendary',
    skill: { id: 'seeker_swarm', name: 'Seeker Swarm', desc: 'Six guided missiles that arc in.', kind: 'rocket', slot: 'shoulder', rockets: 6, dmg: 12, interval: 1.65 },
    build: (p) => {
      p.box(S, 2.05, 1.75, -0.1, 0.6, 0.6, 0.9);
      p.box(D, 2.05, 2.15, 0.1, 0.8, 0.75, 1.6);
      p.box(H, 2.05, 2.15, 0.93, 0.84, 0.8, 0.08);
      let k = 0;
      for (const ry of [2.02, 2.42]) for (const dx of [-0.24, 0, 0.24]) {
        p.box(H, 2.05 + dx, ry, 0.98, 0.16, 0.16, 0.05);
        p.box(D, 2.05 + dx, ry + 0.04, 1.01, 0.09, 0.09, 0.05);
        p.muzzle(2.05 + dx, ry + 0.085, 1.04, k * 0.07);
        k++;
      }
      p.box('screen', 2.05, 2.95, 0.55, 0.4, 0.08, 0.4);
      p.socket('mount', 2.05, 1.8, 0);
    },
  },
  lr_sw_annihilator: {
    group: 'shoulderWeapon', name: 'Annihilator beam', note: 'Heavy siege cannon with side fins and a hot lens', pair: false,
    rarity: 'legendary',
    skill: { id: 'annihilator_ray', name: 'Annihilator Ray', desc: 'A heavy siege beam.', kind: 'beam', slot: 'shoulder', dmg: 40, interval: 2.1, color: '#ffb86b' },
    build: (p) => {
      p.box(D, 2.05, 1.7, -0.2, 0.7, 0.65, 1.0);
      p.box(S, 2.05, 2.2, 0.2, 0.85, 0.7, 2.0);
      p.box('metal_dark', 2.05, 2.35, 2.05, 0.32, 0.32, 1.8);
      for (const s of [-1, 1]) p.box(H, 2.05 + s * 0.3, 2.2, 1.9, 0.12, 0.5, 1.0);
      p.box('screen', 2.05, 2.38, 3.0, 0.28, 0.28, 0.08);
      p.box('spark', 2.05, 2.47, 3.04, 0.12, 0.12, 0.04);
      p.socket('mount', 2.05, 1.8, -0.1);
      p.muzzle(2.05, 2.53, 3.06);
    },
  },
  lr_sw_cyclone: {
    group: 'shoulderWeapon', name: 'Cyclone cannon', note: 'Three-barrel rotary shoulder cannon', pair: false,
    rarity: 'legendary',
    skill: { id: 'cyclone_burst', name: 'Cyclone Burst', desc: 'Twelve rounds from three spinning barrels.', kind: 'gun', slot: 'shoulder', rounds: 12, dmg: 7, interval: 1.15 },
    build: (p) => {
      p.box(S, 2.05, 1.75, -0.1, 0.6, 0.55, 0.9);
      p.box(D, 2.05, 2.2, 0.1, 0.75, 0.7, 1.5);
      for (const a of [0, 2.1, 4.2]) p.box('metal', 2.05 + Math.cos(a) * 0.16, 2.42 + Math.sin(a) * 0.16, 1.95, 0.13, 0.13, 2.3);
      p.box(D, 2.05, 2.42, 3.15, 0.42, 0.36, 0.12);
      p.box(H, 2.05, 2.42, 1.0, 0.62, 0.56, 0.16);
      p.box('spark', 2.05, 2.5, 3.22, 0.14, 0.14, 0.06);
      p.socket('mount', 2.05, 1.8, -0.1);
      p.muzzle(2.05, 2.57, 3.25);
    },
  },
  // ===== TORSO / COCKPIT =====
  lr_torso_oracle: {
    group: 'torso', name: 'Oracle command cockpit', note: 'Halo ring behind a sensor helm, glass visor', pair: false,
    rarity: 'legendary',
    skill: { id: 'oracle_pulse', name: 'Oracle Pulse', desc: 'A scanner pulse staggers the target.', kind: 'nova', slot: 'torso', dmg: 15, interval: 2.2, color: '#7fd8ff' },
    build: (p) => {
      p.box(D, 0, 0, 0, 2.25, 0.55, 1.2);
      p.box(F, 0, 0.55, 0, 2.35, 0.12, 1.25);
      p.box(P, 0, 0.62, 0, 2.6, 1.4, 1.6);
      p.box(S, 0, 1.3, 0.8, 2.2, 0.4, 0.16);
      p.box('glass', 0, 1.45, 0.84, 1.6, 0.3, 0.1);
      p.box('screen', 0, 1.8, 0.86, 1.9, 0.12, 0.08);
      p.box(D, 0, 1.2, 0.9, 0.7, 0.2, 0.12);
      p.box(S, 0, 1.98, 0.3, 1.1, 0.2, 0.9);
      p.box(P, 0, 2.18, 0.35, 0.8, 0.34, 0.7);
      p.box('screen', 0, 2.34, 0.66, 0.5, 0.1, 0.06);
      p.box(H, 0, 2.55, -0.85, 1.3, 0.1, 0.12);
      for (const s of [-1, 1]) p.box(H, s * 0.68, 2.55, -0.85, 0.1, 0.9, 0.12);
      p.box(H, 0, 2.1, -0.85, 1.3, 0.1, 0.12);
      for (const s of [-1, 1]) {
        p.box('spark', s * 0.78, 1.6, 0.72, 0.2, 0.12, 0.08);
        p.box(H, s * 1.28, 0.8, 0.2, 0.14, 0.7, 1.0);
      }
      p.socket('exhaust', 0, 1.4, -0.9);
      p.muzzle(0, 1.3, 0.96);
    },
  },
  lr_torso_titan: {
    group: 'torso', name: 'Omega titan cockpit', note: 'Wide siege hull with a glowing chest core and brow visor', pair: false,
    rarity: 'legendary',
    skill: { id: 'titan_ward', name: 'Titan Ward', desc: 'A wide ward dome pushes enemies back.', kind: 'barrier', slot: 'torso', dmg: 14, interval: 2.0, color: '#ffd27a' },
    build: (p) => {
      p.box(D, 0, 0, 0, 2.25, 0.48, 1.25);
      p.box(F, 0, 0.48, 0, 2.5, 0.2, 1.45);
      p.box(P, 0, 0.68, 0, 3.0, 1.6, 1.75);
      p.box(S, 0, 2.28, 0, 2.6, 0.45, 1.6);
      p.box(D, 0, 2.73, -0.05, 2.1, 0.25, 1.2);
      p.box(F, 0, 1.0, 0.86, 1.6, 1.1, 0.2);
      p.box(R, 0, 1.1, 0.96, 1.3, 0.7, 0.1);
      p.box('spark', 0, 1.2, 1.0, 0.9, 0.5, 0.08);
      p.box(H, 0, 0.95, 1.0, 1.7, 0.12, 0.12);
      p.box(D, 0, 2.3, 0.8, 1.5, 0.14, 0.1);
      p.box('screen', 0, 2.34, 0.84, 1.2, 0.1, 0.08);
      for (const s of [-1, 1]) {
        p.box(S, s * 1.5, 1.4, 0.15, 0.26, 1.2, 1.3);
        p.box(H, s * 1.5, 2.6, 0.45, 0.28, 0.14, 0.3);
        spike(p, S, s * 0.85, 2.98, -0.2, 0.26, 0.26, 0.7, 4);
        p.box('spark', s * 0.55, 2.36, 0.9, 0.24, 0.1, 0.06);
      }
      p.box(R, 0, 2.9, -0.65, 0.9, 0.18, 0.5);
      p.socket('exhaust', 0, 1.5, -1.0);
      p.muzzle(0, 1.05, 1.06);
    },
  },
  lr_torso_berserk: {
    group: 'torso', name: 'Berserker cockpit', note: 'Furnace grille, heavy brow and twin horns', pair: false,
    rarity: 'legendary',
    skill: { id: 'overload_burst', name: 'Overload Burst', desc: 'A vented blast from the chest furnace.', kind: 'nova', slot: 'torso', dmg: 22, interval: 1.9, color: '#ff7a22' },
    build: (p) => {
      p.box(D, 0, 0, 0, 2.25, 0.55, 1.2);
      p.box(F, 0, 0.55, 0, 2.35, 0.12, 1.25);
      p.box(S, 0, 0.62, 0, 2.7, 1.5, 1.65);
      p.box(D, 0, 1.25, 0.85, 1.8, 0.6, 0.2);
      for (let i = 0; i < 3; i++) p.box('spark', 0, 1.34 + i * 0.18, 0.96, 1.4, 0.08, 0.06);
      p.box(P, 0, 1.86, 0.86, 2.2, 0.18, 0.18);
      p.box(S, 0, 0.95, 1.0, 1.0, 0.16, 0.08);
      p.box(D, 0, 2.04, 0.2, 1.0, 0.2, 0.9);
      p.box(P, 0, 2.24, 0.2, 0.8, 0.3, 0.75);
      p.box('screen', 0, 2.38, 0.56, 0.5, 0.1, 0.06);
      for (const s of [-1, 1]) {
        p.box(H, s * 0.5, 2.5, 0.1, 0.2, 0.5, 0.4, -s * 0.35);
        p.box('metal', s * 0.68, 2.82, 0.1, 0.14, 0.3, 0.24, -s * 0.5);
        p.box(R, s * 1.28, 0.8, 0.2, 0.14, 0.7, 1.0);
        spike(p, S, s * 1.2, 1.6, 0.1, 0.2, 0.24, 0.55, 3);
      }
      p.socket('exhaust', 0, 1.4, -0.9);
      p.muzzle(0, 1.0, 1.04);
    },
  },

  // ===== SHIELDS (single, left side) =====
  lr_shield_aegis: {
    group: 'shield', name: 'Aegis barrier shield', note: 'Emitter frame around a glowing field panel', pair: false, side: -1,
    rarity: 'legendary',
    skill: { id: 'aegis_dome', name: 'Aegis Dome', desc: 'The shield raises a dome and shocks the target.', kind: 'barrier', slot: 'shield', dmg: 16, interval: 1.8, color: '#8fd8ff' },
    build: (p) => {
      p.box(H, 2.25, 1.6, 0.45, 0.14, 0.18, 1.7);
      p.box(H, 2.25, -0.05, 0.45, 0.14, 0.18, 1.7);
      p.box(H, 2.25, 0.13, 1.25, 0.14, 1.4, 0.18);
      p.box(H, 2.25, 0.13, -0.35, 0.14, 1.4, 0.18);
      p.box('glass', 2.25, 0.13, 0.45, 0.08, 1.4, 1.4);
      for (const [y, z] of [[0.95, 0.15], [0.95, 0.75], [0.45, 0.45], [1.25, 0.45]]) p.box('screen', 2.29, y, z, 0.06, 0.32, 0.42);
      p.box(D, 2.25, 0.35, -0.62, 0.3, 0.7, 0.42);
      p.box('screen', 2.25, 0.55, 1.3, 0.12, 0.4, 0.12);
      p.socket('mount', 2.1, 0.8, 0);
      p.muzzle(2.25, 0.75, 1.36);
    },
  },
  lr_shield_mirror: {
    group: 'shield', name: 'Mirror energy shield', note: 'Glass mirror panel with glowing prism nodes', pair: false, side: -1,
    rarity: 'legendary',
    skill: { id: 'mirror_lance', name: 'Mirror Lance', desc: 'A focused beam from the mirror face.', kind: 'beam', slot: 'shield', dmg: 20, interval: 1.5, color: '#d0f0ff' },
    build: (p) => {
      p.box(D, 2.2, 0.15, 0.4, 0.3, 1.6, 1.4);
      p.box('glass', 2.23, 0.3, 0.4, 0.08, 1.3, 1.15);
      for (const [y, z] of [[0.5, 0.0], [1.25, 0.0], [0.85, 0.55], [0.85, -0.5]]) p.box('screen', 2.28, y, z, 0.06, 0.32, 0.34);
      p.box(H, 2.2, 1.75, 0.4, 0.34, 0.14, 1.45);
      p.box(H, 2.2, 0.0, 0.4, 0.34, 0.14, 1.45);
      p.box('metal_dark', 2.2, 0.85, 1.18, 0.22, 0.22, 0.16);
      p.box('screen', 2.2, 0.9, 1.28, 0.14, 0.12, 0.06);
      p.socket('mount', 2.1, 0.8, 0);
      p.muzzle(2.2, 0.96, 1.31);
    },
  },
  lr_shield_ram: {
    group: 'shield', name: 'Bulwark ram shield', note: 'Thick slab with a front ram block', pair: false, side: -1,
    rarity: 'legendary',
    skill: { id: 'shock_ram', name: 'Shock Ram', desc: 'A hard shield shove with a shock ring.', kind: 'nova', slot: 'shield', dmg: 24, interval: 1.6, color: '#ffd27a' },
    build: (p) => {
      p.box(S, 2.25, -0.1, 0.4, 0.4, 1.9, 1.7);
      p.box(P, 2.27, 0.25, 0.4, 0.3, 1.4, 1.4);
      p.box(H, 2.25, 0.3, 1.35, 0.5, 0.9, 0.3);
      p.box('metal', 2.25, 0.55, 1.55, 0.34, 0.4, 0.2);
      p.box('glass', 2.44, 1.35, 0.3, 0.05, 0.2, 0.6);
      p.box('screen', 2.25, 0.7, 1.66, 0.16, 0.14, 0.06);
      for (const z of [-0.3, 0.9]) p.box('spark', 2.42, 0.95, z, 0.06, 0.2, 0.2);
      p.socket('mount', 2.1, 0.8, 0);
      p.muzzle(2.25, 0.75, 1.7);
    },
  },
  // ===== LEGS =====
  lr_legs_stomp: {
    group: 'legs', name: 'Titan stomper legs', note: 'Very wide legs with heavy stomp pads', mountY: 3.3, gait: 'biped', pair: false,
    rarity: 'legendary',
    skill: { id: 'seismic_stomp', name: 'Seismic Stomp', desc: 'A ground pound sends out a shockwave.', kind: 'nova', slot: 'legs', dmg: 26, interval: 1.8, color: '#ffb347' },
    build: (p) => {
      bipedLegs(p, { stance: 1.42, bulk: 1.5, main: 'mech_steel', accent: 'mech_hazard', toeCap: true, pistons: true, kneePlate: true, skirt: true });
      for (const s of [-1, 1]) {
        p.box('metal', s * 1.42, 0.14, 2.2, 1.2, 0.2, 0.4);
        p.box('metal', s * 1.42, 0.16, 2.42, 0.9, 0.16, 0.1);
        p.box('spark', s * 1.42, 0.32, 1.95, 0.7, 0.08, 0.12);
        p.box(H, s * 1.42, 1.6, 0.62, 0.2, 0.5, 0.3);
        p.socket('feet', s * 1.42, 0, 0.2);
        p.muzzle(s * 1.42, 0.24, 2.47, s < 0 ? 0.08 : 0);
      }
    },
  },
  lr_legs_charge: {
    group: 'legs', name: 'Raptor sprint legs', note: 'Light legs with knee blades and toe spikes', mountY: 3.3, gait: 'biped', pair: false,
    rarity: 'legendary',
    skill: { id: 'ram_charge', name: 'Ram Charge', desc: 'Two fast kicks with a forward lunge.', kind: 'melee', slot: 'legs', strikes: 2, dmg: 16, interval: 0.8, lunge: 1.1, slash: '#a8e6ff' },
    build: (p) => {
      bipedLegs(p, { stance: 1.0, bulk: 1.0, main: 'mech_light', accent: 'mech_blue', toeCap: true, kneePlate: true, vents: true });
      for (const s of [-1, 1]) {
        p.box(H, s * 1.0, 1.6, 0.62, 0.2, 0.6, 0.5, s * 0.2);
        p.box(S, s * 1.0, 0.1, 1.55, 0.7, 0.2, 0.5);
        p.box('metal', s * 1.0, 0.12, 1.9, 0.4, 0.14, 0.2);
        p.box('spark', s * 1.0, 1.2, -0.56, 0.4, 0.1, 0.06);
        p.socket('feet', s * 1.0, 0, 0.2);
        p.muzzle(s * 1.0, 0.19, 2.0, s < 0 ? 0.06 : 0);
      }
    },
  },

  // ===== EXTRAS =====
  lr_extra_halo: {
    group: 'extra', name: 'Halo relay', note: 'Glowing ring on a short mast', pair: false,
    rarity: 'legendary',
    skill: { id: 'halo_shield', name: 'Halo Shield', desc: 'The halo flares a small ward dome.', kind: 'barrier', slot: 'extra', dmg: 10, interval: 2.0, color: '#ffe6a8' },
    build: (p) => {
      p.box(D, 0.55, 2.1, -0.45, 0.3, 0.2, 0.3);
      p.box(S, 0.55, 2.3, -0.45, 0.14, 0.5, 0.14);
      p.box(H, 0.55, 3.15, -0.45, 0.7, 0.1, 0.12);
      p.box(H, 0.55, 2.65, -0.45, 0.7, 0.1, 0.12);
      p.box(H, 0.23, 2.72, -0.45, 0.1, 0.52, 0.12);
      p.box(H, 0.87, 2.72, -0.45, 0.1, 0.52, 0.12);
      p.box('screen', 0.55, 2.95, -0.33, 0.24, 0.16, 0.06);
      p.box('spark', 0.55, 2.9, -0.29, 0.1, 0.1, 0.04);
      p.socket('mount', 0.55, 2.2, -0.45);
      p.muzzle(0.55, 3.03, -0.27);
    },
  },
  lr_extra_drone: {
    group: 'extra', name: 'Combat drone', note: 'Small shoulder drone with a chin gun', pair: false,
    rarity: 'legendary',
    skill: { id: 'drone_fire', name: 'Drone Fire', desc: 'The drone strafes the target.', kind: 'gun', slot: 'extra', rounds: 6, dmg: 6, interval: 1.1 },
    build: (p) => {
      p.box(D, 1.1, 2.3, -0.2, 0.5, 0.3, 0.7);
      p.box(P, 1.1, 2.6, -0.25, 0.36, 0.16, 0.5);
      p.box('screen', 1.1, 2.36, 0.18, 0.22, 0.14, 0.06);
      p.box('metal', 1.1, 2.2, 0.42, 0.12, 0.12, 0.6);
      p.box('metal', 0.78, 2.4, -0.2, 0.5, 0.06, 0.3);
      p.box('metal', 1.42, 2.4, -0.2, 0.5, 0.06, 0.3);
      p.box(H, 1.1, 2.35, 0.74, 0.2, 0.18, 0.08);
      p.box('spark', 0.78, 2.46, -0.2, 0.14, 0.06, 0.14);
      p.box('spark', 1.42, 2.46, -0.2, 0.14, 0.06, 0.14);
      p.socket('mount', 1.1, 2.1, -0.2);
      p.muzzle(1.1, 2.26, 0.78);
    },
  },
};
