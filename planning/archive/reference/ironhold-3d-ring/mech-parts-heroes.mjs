/* Hero parts for the seven mech classes: layered armour, fins, horns, spikes,
   visors, glowing vents and banners that break up the box silhouettes.
   Same frames as every other kit part: torso frame (+x right, +z front, y = 0
   at the leg mount); shoulder pair parts are built for the right side (+x) and
   the assembler adds the mirrored left side; backs sit behind the torso. */

const P = 'mech_light', S = 'mech_steel', F = 'mech_frame', D = 'mech_dark', H = 'mech_hazard', R = 'mech_red', B = 'mech_blue';

// upward spike: stacked boxes that taper to a point
function spike(p, mat, x, y, z, w, d, h, steps = 4) {
  for (let i = 0; i < steps; i++) {
    const k = 1 - (i / steps) * 0.8;
    p.box(mat, x, y + (h * i) / steps, z, w * k, (h / steps) * 1.14, d * k);
  }
}
export const HERO_PARTS = {
  // ===== SCOUT: Raptor, sleek recon frame =====
  hero_scout_torso: {
    group: 'torso', name: 'Raptor cockpit', note: 'Sleek recon frame, beak nose, glowing eye slits, swept crest', pair: false,
    build: (p) => {
      p.box(D, 0, 0, 0, 1.85, 0.45, 1.05);
      p.box(F, 0, 0.45, 0, 2.15, 0.18, 1.25);
      p.box(B, 0, 0.63, 0.68, 1.45, 0.3, 0.14);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.72, 0.38, 0.55, 0.5, 0.52, 0.14, -s * 0.3);       // front skirt
        p.box(B, s * 0.72, 0.9, 0.6, 0.36, 0.12, 0.1, -s * 0.3);
        p.box(D, s * 1.1, 0.36, 0, 0.16, 0.58, 1.0);                     // side skirt
        p.box(B, s * 1.1, 0.94, 0, 0.18, 0.1, 0.8);
      }
      // tapered chest stack
      p.box(P, 0, 0.63, -0.05, 2.3, 0.5, 1.42);
      p.box(S, 0, 1.13, -0.08, 2.02, 0.4, 1.32);
      p.box(P, 0, 1.53, -0.1, 1.68, 0.34, 1.18);
      p.box(D, 0, 1.87, -0.15, 1.5, 0.29, 1.0);                          // roof deck, top 2.16
      // forward beak nose
      p.box(F, 0, 0.98, 0.9, 1.3, 0.4, 0.5);
      p.box(D, 0, 1.05, 1.22, 0.92, 0.26, 0.4);
      p.box(S, 0, 1.11, 1.48, 0.5, 0.15, 0.28);                          // tip at z 1.62
      p.box(B, 0, 0.92, 1.05, 1.5, 0.1, 0.28);
      // visor band, brow plate and glowing eyes
      p.box(D, 0, 1.6, 0.56, 1.55, 0.32, 0.26);
      p.box(P, 0, 1.92, 0.32, 1.72, 0.13, 0.62);
      for (const s of [-1, 1]) {
        p.box('screen', s * 0.38, 1.68, 0.7, 0.5, 0.12, 0.06);
        p.box('spark', s * 0.74, 1.66, 0.63, 0.14, 0.14, 0.08);
        p.box(H, s * 0.84, 1.02, 1.02, 0.22, 0.34, 0.32, s * 0.25);      // cheek intakes
        p.box(S, s * 1.08, 1.3, -0.28, 0.14, 0.55, 1.0);                 // swept blade fins
        p.box(P, s * 1.14, 1.85, -0.5, 0.1, 0.78, 0.62);
        p.box(B, s * 1.14, 2.63, -0.7, 0.08, 0.34, 0.32);
      }
      // swept-back crest
      p.box(P, 0, 2.16, -0.58, 0.42, 0.2, 0.9);
      p.box(S, 0, 2.36, -0.86, 0.18, 0.28, 0.8);
      p.box(B, 0, 2.64, -1.14, 0.1, 0.22, 0.52);
      // rear cowl
      p.box(F, 0, 1.5, -0.78, 1.45, 0.7, 0.28);
      p.box(B, 0, 1.28, -0.94, 1.05, 0.14, 0.12);
    },
  },
  hero_scout_shoulders: {
    group: 'shoulders', name: 'Raptor wing shoulders', note: 'Swept wing blades and trim', pair: true,
    build: (p) => {
      p.box(F, 1.75, 1.1, -0.1, 0.6, 0.7, 1.05);
      p.box(P, 1.95, 1.72, -0.25, 0.85, 0.26, 1.35);
      p.box(S, 2.42, 1.9, -0.45, 0.16, 0.65, 1.1);
      p.box(B, 2.52, 2.5, -0.62, 0.12, 0.5, 0.7);
      p.box(H, 1.95, 1.52, 0.35, 0.5, 0.14, 0.3);
      spike(p, S, 1.95, 1.98, -0.2, 0.18, 0.22, 0.45, 3);
      p.box(B, 2.0, 0.95, 0.45, 0.2, 0.35, 0.14, 0.2);
    },
  },
  hero_scout_back: {
    group: 'back', name: 'Raptor thruster wings', note: 'Twin thruster cans and swept wing plates', pair: false,
    build: (p) => {
      p.box(F, 0, 1.1, -0.95, 1.5, 1.1, 0.45);
      p.box(P, 0, 1.7, -1.05, 1.1, 0.35, 0.5);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.72, 1.28, -1.35, 0.2, 0.8, 0.95, -s * 0.35);
        p.box(P, s * 0.88, 1.42, -1.85, 0.14, 0.55, 0.85, -s * 0.45);
        p.box(B, s * 0.98, 1.95, -2.25, 0.12, 0.42, 0.6, -s * 0.5);
        p.box(S, s * 0.42, 1.0, -1.32, 0.42, 1.1, 0.5);
        p.box(D, s * 0.42, 1.05, -1.72, 0.32, 0.5, 0.36);
        p.box('spark', s * 0.42, 1.16, -1.92, 0.22, 0.28, 0.06);
      }
      p.box('spark', 0, 1.85, -1.32, 0.5, 0.14, 0.12);
    },
  },

  // ===== BRAWLER: Brute gladiator =====
  hero_brawler_torso: {
    group: 'torso', name: 'Brute cockpit', note: 'Layered ribs, core furnace, horned helm, war skirt', pair: false,
    build: (p) => {
      p.box(D, 0, 0, 0, 2.0, 0.42, 1.1);
      p.box(F, 0, 0.42, 0, 2.3, 0.16, 1.3);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.55, 0.38, 0.6, 0.62, 0.58, 0.15, -s * 0.26);
        p.box(H, s * 0.55, 0.84, 0.62, 0.44, 0.12, 0.12, -s * 0.26);
        p.box(D, s * 1.12, 0.36, 0, 0.16, 0.58, 1.05);
        p.box(R, s * 1.12, 0.92, 0, 0.18, 0.1, 0.85);
      }
      // layered chest
      p.box(D, 0, 0.58, -0.02, 2.15, 0.5, 1.42);
      p.box(S, 0, 1.08, 0, 2.4, 0.55, 1.55);
      p.box(P, 0, 1.63, 0, 2.2, 0.42, 1.42);
      p.box(D, 0, 2.05, -0.05, 1.9, 0.2, 1.1);                           // roof deck, top 2.25
      // chest core
      p.box(F, 0, 1.05, 0.8, 1.05, 0.85, 0.14);
      p.box(R, 0, 1.25, 0.86, 0.7, 0.45, 0.1);
      p.box('spark', 0, 1.38, 0.9, 0.26, 0.22, 0.08);
      // helm
      p.box(D, 0, 2.25, 0, 0.9, 0.24, 0.85);
      p.box(D, 0, 2.49, 0.05, 0.95, 0.5, 0.9);
      p.box(F, 0, 2.62, 0.52, 0.8, 0.34, 0.12);
      p.box(H, 0, 2.98, 0.35, 1.0, 0.12, 0.35);
      for (const s of [-1, 1]) {
        p.box('spark', s * 0.26, 2.8, 0.6, 0.3, 0.09, 0.06);
        p.box(H, s * 0.2, 2.56, 0.6, 0.26, 0.16, 0.06);
        p.box(P, s * 0.52, 2.74, 0.05, 0.18, 0.4, 0.34);                 // bull horns
        p.box(S, s * 0.76, 2.96, 0.05, 0.34, 0.22, 0.24);
        p.box(S, s * 1.04, 3.12, 0.05, 0.26, 0.15, 0.16);
      }
      p.box(R, 0, 3.08, -0.42, 0.14, 0.42, 0.55);                        // crest
    },
  },
  hero_brawler_shoulders: {
    group: 'shoulders', name: 'Gladiator spiked shoulder', note: 'Rounded plate, twin spikes and red trim', pair: true,
    build: (p) => {
      p.box(F, 1.95, 1.0, 0, 0.85, 0.65, 1.15);
      p.box(P, 2.05, 1.62, 0, 1.0, 0.5, 1.35);
      p.box(S, 2.25, 2.08, 0, 0.75, 0.24, 1.0);
      p.box(H, 2.3, 1.72, 0.62, 0.55, 0.14, 0.12);
      spike(p, P, 2.2, 2.3, 0.28, 0.24, 0.24, 0.75, 4);
      spike(p, S, 2.45, 2.28, -0.35, 0.22, 0.22, 0.6, 4);
      p.box(R, 1.95, 1.75, 0.68, 0.36, 0.24, 0.1);
    },
  },
  hero_brawler_back: {
    group: 'back', name: 'Gladiator trophy rack', note: 'Packed back plate with spikes and red emblem', pair: false,
    build: (p) => {
      p.box(F, 0, 1.0, -0.92, 1.3, 1.0, 0.4);
      p.box(P, 0, 1.65, -1.0, 0.95, 0.4, 0.42);
      p.box(R, 0, 2.05, -1.0, 0.7, 0.22, 0.36);
      p.box(R, 0, 2.25, -1.05, 0.18, 0.62, 0.3);
      spike(p, P, 0, 2.3, -1.05, 0.24, 0.24, 0.55, 3);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.52, 1.3, -1.35, 0.14, 0.9, 0.6, -s * 0.3);
        spike(p, S, s * 0.58, 2.05, -1.05, 0.16, 0.18, 0.65, 3);
        p.box(H, s * 0.42, 1.72, -1.24, 0.34, 0.14, 0.12);
      }
    },
  },

  // ===== GUARDIAN: Aegis bastion =====
  hero_guardian_torso: {
    group: 'torso', name: 'Aegis bastion cockpit', note: 'Wide fortress hull, angled glacis plates, spiked cupola eye', pair: false,
    build: (p) => {
      p.box(D, 0, 0, 0, 2.1, 0.45, 1.15);
      p.box(F, 0, 0.45, 0, 2.35, 0.18, 1.35);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.62, 0.36, 0.66, 0.72, 0.68, 0.16, -s * 0.28);
        p.box(H, s * 0.62, 0.92, 0.68, 0.5, 0.12, 0.12, -s * 0.28);
        p.box(D, s * 1.22, 0.34, 0, 0.18, 0.66, 1.15);
      }
      // fortress hull
      p.box(P, 0, 0.6, 0, 3.0, 0.82, 1.8);
      p.box(S, 0, 1.42, 0, 2.72, 0.5, 1.62);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.85, 0.72, 1.0, 1.25, 0.8, 0.14, -s * 0.32);      // glacis plates
        p.box(H, s * 0.95, 1.3, 0.92, 0.7, 0.14, 0.1, -s * 0.32);
        p.box(D, s * 1.42, 0.8, 0.35, 0.22, 0.6, 1.1, s * 0.2);
      }
      // cupola with eye and spikes
      p.box(D, 0, 1.92, -0.05, 1.55, 0.24, 1.3);
      p.box(P, 0, 2.16, -0.05, 1.2, 0.24, 1.02);
      p.box(S, 0, 2.4, -0.05, 0.72, 0.18, 0.66);
      p.box('screen', 0, 2.28, 0.5, 0.85, 0.12, 0.08);
      p.box(P, 0, 2.16, 0.5, 1.25, 0.13, 0.34);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.78, 2.16, -0.3, 0.16, 0.42, 0.55);
        spike(p, P, s * 0.78, 2.58, -0.3, 0.16, 0.2, 0.5, 3);
        p.box(H, s * 0.5, 2.42, 0.36, 0.3, 0.12, 0.12);
      }
    },
  },
  hero_guardian_shoulders: {
    group: 'shoulders', name: 'Bastion pauldron', note: 'Tower slab, twin spikes, hazard bands', pair: true,
    build: (p) => {
      p.box(F, 2.15, 0.95, 0, 1.1, 0.85, 1.5);
      p.box(P, 2.3, 1.78, 0, 1.25, 0.5, 1.75);
      p.box(S, 2.45, 2.26, 0, 0.95, 0.25, 1.4);
      p.box(H, 2.55, 1.9, 0.82, 0.75, 0.16, 0.12);
      p.box(H, 2.55, 1.9, -0.82, 0.75, 0.16, 0.12);
      spike(p, S, 2.45, 2.5, 0.35, 0.28, 0.28, 0.7, 4);
      spike(p, S, 2.45, 2.5, -0.35, 0.28, 0.28, 0.7, 4);
      p.box(D, 2.95, 1.2, 0, 0.2, 0.5, 0.9);
    },
  },
  hero_guardian_back: {
    group: 'back', name: 'Bastion reactor pack', note: 'Twin vent stacks and a glowing power strip', pair: false,
    build: (p) => {
      p.box(F, 0, 0.95, -1.05, 2.1, 1.5, 0.6);
      p.box(P, 0, 1.7, -1.15, 1.8, 0.7, 0.7);
      p.box(S, 0, 2.4, -1.15, 1.3, 0.25, 0.6);
      p.box('screen', 0, 1.9, -1.5, 0.9, 0.5, 0.1);
      p.box(S, 0, 2.15, -1.52, 0.24, 0.85, 0.12);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.52, 2.65, -1.15, 0.4, 0.55, 0.4);
        p.box('spark', s * 0.52, 3.2, -1.15, 0.28, 0.08, 0.28);
        p.box(D, s * 0.86, 1.1, -1.15, 0.3, 1.0, 0.5);
        p.box(H, s * 0.86, 2.1, -1.15, 0.32, 0.14, 0.52);
      }
    },
  },

  // ===== SUPPORT: Longbow fire support =====
  hero_support_torso: {
    group: 'torso', name: 'Longbow cockpit', note: 'Tapered walker hull, wide sensor eye band, radar dish and mast', pair: false,
    build: (p) => {
      p.box(D, 0, 0, 0, 1.95, 0.42, 1.05);
      p.box(F, 0, 0.42, 0, 2.2, 0.16, 1.25);
      p.box(B, 0, 0.58, 0.68, 1.4, 0.28, 0.14);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.62, 0.36, 0.58, 0.56, 0.55, 0.14, -s * 0.28);
        p.box(H, s * 0.62, 0.86, 0.6, 0.38, 0.12, 0.1, -s * 0.28);
        p.box(D, s * 1.16, 0.36, 0, 0.16, 0.58, 1.05);
      }
      p.box(P, 0, 0.58, 0, 2.75, 0.62, 1.62);
      p.box(S, 0, 1.2, -0.05, 2.45, 0.5, 1.5);
      p.box(P, 0, 1.7, -0.08, 2.05, 0.34, 1.32);
      p.box(D, 0, 2.04, -0.1, 1.72, 0.22, 1.12);                         // roof deck, top 2.26
      // sensor face
      p.box(D, 0, 1.38, 0.72, 1.9, 0.5, 0.3);
      p.box('screen', 0, 1.56, 0.88, 1.35, 0.16, 0.08);
      p.box(P, 0, 1.9, 0.6, 2.0, 0.13, 0.48);
      p.box(H, 0, 1.72, 0.76, 1.9, 0.1, 0.2);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.98, 0.95, 0.8, 0.42, 0.55, 0.22, -s * 0.3);
        p.box('spark', s * 0.98, 1.16, 0.92, 0.16, 0.16, 0.06);
        p.box('spark', s * 0.98, 1.0, 0.92, 0.16, 0.1, 0.06);
      }
      // mast and radar dish on the left, antenna on the right rear
      p.box(F, -0.55, 2.26, -0.2, 0.24, 0.9, 0.24);
      p.box(S, -0.55, 3.16, -0.2, 0.4, 0.14, 0.4);
      p.box('spark', -0.55, 3.3, -0.2, 0.16, 0.16, 0.16);
      p.cyl(S, -0.5, 0.22, 0.5, 2.26, 2.36, 16);
      p.cyl(P, -0.5, 0.22, 0.34, 2.36, 2.44, 16);
      p.box('screen', -0.5, 2.44, 0.22, 0.2, 0.06, 0.1);
      p.box(S, 0.62, 2.26, -0.55, 0.1, 0.6, 0.24);
      p.box(R, 0.62, 2.86, -0.6, 0.08, 0.35, 0.2);
    },
  },
  hero_support_shoulders: {
    group: 'shoulders', name: 'Longbow pod shoulder', note: 'Armoured pod, vent slots and antenna', pair: true,
    build: (p) => {
      p.box(F, 1.95, 1.05, -0.05, 0.85, 0.7, 1.15);
      p.box(P, 2.05, 1.72, -0.1, 0.95, 0.4, 1.3);
      p.box(D, 2.35, 1.1, -0.1, 0.6, 0.55, 0.95);
      p.box(S, 2.35, 1.64, -0.1, 0.66, 0.2, 1.0);
      for (let i = 0; i < 3; i++) p.box(F, 2.55, 1.78, -0.42 + i * 0.32, 0.3, 0.14, 0.2);
      p.box('screen', 2.66, 1.86, -0.1, 0.06, 0.09, 0.6);
      p.box(S, 1.95, 2.12, -0.35, 0.12, 0.55, 0.55);
      p.box('spark', 1.95, 2.65, -0.48, 0.1, 0.1, 0.1);
    },
  },
  hero_support_back: {
    group: 'back', name: 'Longbow rocket pack', note: 'Twin launch racks, radar bar and red caps', pair: false,
    build: (p) => {
      p.box(F, 0, 1.0, -0.98, 1.6, 1.3, 0.5);
      p.box(P, 0, 1.6, -1.1, 1.3, 0.5, 0.55);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.65, 1.15, -1.3, 0.62, 0.95, 0.55);
        for (let i = 0; i < 3; i++) p.box(D, s * 0.65, 1.25 + i * 0.27, -1.6, 0.42, 0.13, 0.1);
        p.box(R, s * 0.65, 2.1, -1.3, 0.66, 0.14, 0.6);
        p.box(B, s * 0.92, 1.1, -1.1, 0.16, 0.85, 0.7, -s * 0.3);
      }
      p.box(S, -0.35, 2.1, -1.25, 0.12, 1.1, 0.12);
      p.box(P, -0.35, 3.2, -1.25, 0.9, 0.14, 0.45);
      p.box('spark', -0.35, 3.34, -1.25, 0.3, 0.12, 0.16);
      p.box(H, 0.35, 2.2, -1.25, 0.5, 0.16, 0.12);
    },
  },

  // ===== JUGGERNAUT: Warhulk assault =====
  hero_juggernaut_torso: {
    group: 'torso', name: 'Warhulk cockpit', note: 'Furnace jaw grille, heavy brow, roof spikes and smoke stacks', pair: false,
    build: (p) => {
      p.box(D, 0, 0, 0, 2.15, 0.45, 1.2);
      p.box(F, 0, 0.45, 0, 2.4, 0.18, 1.4);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.6, 0.38, 0.64, 0.66, 0.6, 0.16, -s * 0.26);
        p.box(H, s * 0.6, 0.9, 0.66, 0.46, 0.12, 0.12, -s * 0.26);
        p.box(D, s * 1.25, 0.36, 0, 0.18, 0.62, 1.15);
      }
      // wedge hull
      p.box(D, 0, 0.58, -0.02, 2.9, 0.55, 1.6);
      p.box(S, 0, 1.13, 0, 3.0, 0.6, 1.72);
      p.box(P, 0, 1.73, 0.02, 2.8, 0.5, 1.62);
      p.box(D, 0, 2.23, -0.08, 2.3, 0.28, 1.25);                         // roof deck, top 2.51
      // furnace jaw grille
      p.box(F, 0, 1.0, 0.84, 2.2, 0.95, 0.3);
      p.box(D, 0, 1.08, 0.94, 1.7, 0.6, 0.2);
      for (let i = 0; i < 3; i++) p.box('spark', 0, 1.16 + i * 0.24, 1.06, 1.45, 0.08, 0.05);
      p.box(H, 0, 2.0, 1.06, 1.8, 0.12, 0.08);
      // heavy brow and eyes
      p.box(P, 0, 1.98, 0.56, 2.5, 0.2, 0.62);
      for (const s of [-1, 1]) {
        p.box('spark', s * 0.62, 1.94, 0.86, 0.34, 0.12, 0.08);
        p.box(S, s * 1.38, 1.5, 0.2, 0.24, 1.0, 1.0);
        p.box(H, s * 1.38, 2.0, 0.58, 0.26, 0.14, 0.3);
        p.box(D, s * 1.05, 2.4, -0.3, 0.2, 1.1, 0.2);
        p.box(S, s * 1.05, 3.5, -0.3, 0.28, 0.18, 0.28);
        p.box('spark', s * 1.05, 3.68, -0.3, 0.2, 0.1, 0.2);
        spike(p, S, s * 0.82, 2.51, 0.1, 0.26, 0.26, 0.8, 4);
      }
    },
  },
  hero_juggernaut_shoulders: {
    group: 'shoulders', name: 'Warhulk pauldron', note: 'Heavy slab, hazard and red bands, twin spikes', pair: true,
    build: (p) => {
      p.box(F, 2.2, 0.95, 0, 1.15, 0.85, 1.55);
      p.box(P, 2.35, 1.8, 0, 1.3, 0.52, 1.85);
      p.box(S, 2.5, 2.3, 0, 1.0, 0.24, 1.5);
      p.box(H, 2.7, 1.92, 0.86, 0.8, 0.16, 0.12);
      p.box(R, 2.7, 1.92, -0.86, 0.8, 0.16, 0.12);
      spike(p, S, 2.35, 2.54, 0.42, 0.3, 0.3, 0.65, 4);
      spike(p, S, 2.7, 2.54, -0.15, 0.3, 0.3, 0.85, 4);
      p.box(D, 3.05, 1.25, 0, 0.22, 0.55, 1.0);
    },
  },
  hero_juggernaut_back: {
    group: 'back', name: 'Warhulk exhaust pack', note: 'Twin exhaust stacks with glowing tips', pair: false,
    build: (p) => {
      p.box(F, 0, 0.9, -1.05, 2.0, 1.35, 0.55);
      p.box(P, 0, 2.25, -1.1, 1.7, 0.4, 0.55);
      p.box('screen', 0, 1.9, -1.35, 0.7, 0.3, 0.08);
      p.box(D, 0, 1.05, -1.35, 0.9, 0.45, 0.15);
      for (const s of [-1, 1]) {
        p.cyl(S, s * 0.5, -1.25, 0.3, 1.2, 3.6, 16);
        p.cyl(D, s * 0.5, -1.25, 0.36, 3.0, 3.2, 16);
        p.cyl(S, s * 0.5, -1.25, 0.34, 3.6, 3.8, 16);
        p.box('spark', s * 0.5, 3.8, -1.25, 0.36, 0.12, 0.36);
        p.box(S, s * 0.86, 1.25, -1.12, 0.26, 1.1, 0.42);
        p.box(R, s * 0.86, 2.35, -1.12, 0.28, 0.15, 0.44);
      }
    },
  },

  // ===== COLOSSUS: Titan siege frame =====
  hero_colossus_torso: {
    group: 'torso', name: 'Titan cockpit', note: 'Layered siege armour, furnace heart, crown horns, glowing visor', pair: false,
    build: (p) => {
      p.box(D, 0, 0, 0, 2.25, 0.48, 1.25);
      p.box(F, 0, 0.48, 0, 2.5, 0.2, 1.45);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.64, 0.4, 0.68, 0.72, 0.66, 0.16, -s * 0.28);
        p.box(R, s * 0.64, 0.96, 0.7, 0.5, 0.14, 0.12, -s * 0.28);
        p.box(D, s * 1.3, 0.36, 0, 0.18, 0.66, 1.2);
      }
      // layered siege hull
      p.box(D, 0, 0.6, -0.02, 3.05, 0.6, 1.65);
      p.box(P, 0, 1.2, 0, 3.15, 0.72, 1.8);
      p.box(S, 0, 1.92, 0, 2.85, 0.5, 1.65);
      p.box(P, 0, 2.42, -0.02, 2.35, 0.32, 1.4);
      p.box(D, 0, 2.74, -0.1, 1.95, 0.26, 1.1);                          // roof deck, top 3.0
      // furnace heart
      p.box(F, 0, 0.95, 0.85, 1.7, 1.15, 0.28);
      p.box(R, 0, 1.15, 0.98, 1.35, 0.75, 0.14);
      p.box('spark', 0, 1.36, 1.05, 0.55, 0.34, 0.08);
      p.box(H, 0, 0.95, 1.0, 1.75, 0.12, 0.12);
      // visor band and brow
      p.box(D, 0, 2.2, 0.7, 1.9, 0.34, 0.3);
      p.box(P, 0, 2.54, 0.55, 2.4, 0.2, 0.62);
      for (const s of [-1, 1]) {
        p.box('spark', s * 0.3, 2.35, 0.87, 0.34, 0.12, 0.06);
        p.box('spark', s * 0.66, 2.35, 0.82, 0.2, 0.1, 0.06);
        // crown horns on the roof sides
        p.box(P, s * 0.8, 3.0, -0.45, 0.26, 0.3, 0.5);
        spike(p, S, s * 0.8, 3.3, -0.45, 0.24, 0.28, 0.75, 4);
        p.box(R, s * 0.8, 3.1, -0.45, 0.3, 0.12, 0.56);
        // cheek towers
        p.box(S, s * 1.52, 1.4, 0.15, 0.26, 1.2, 1.3);
        p.box(H, s * 1.52, 2.52, 0.55, 0.28, 0.14, 0.3);
      }
    },
  },
  hero_colossus_shoulders: {
    group: 'shoulders', name: 'Titan pauldron', note: 'Colossal slab, red trim and three spikes', pair: true,
    build: (p) => {
      p.box(F, 2.25, 0.95, 0, 1.2, 0.9, 1.65);
      p.box(P, 2.42, 1.85, 0, 1.4, 0.55, 1.95);
      p.box(S, 2.58, 2.38, 0, 1.1, 0.26, 1.6);
      p.box(H, 2.8, 2.02, 0.9, 0.9, 0.18, 0.12);
      p.box(R, 2.8, 2.02, -0.9, 0.9, 0.18, 0.12);
      p.box(R, 2.45, 2.62, 0, 0.8, 0.14, 1.2);
      spike(p, S, 2.45, 2.74, 0.5, 0.32, 0.32, 0.85, 4);
      spike(p, S, 2.45, 2.74, -0.5, 0.32, 0.32, 0.85, 4);
      spike(p, P, 2.95, 2.6, 0, 0.26, 0.4, 0.7, 4);
      p.box(D, 3.15, 1.25, 0, 0.24, 0.6, 1.1);
    },
  },
  hero_colossus_back: {
    group: 'back', name: 'Titan furnace and banners', note: 'Reactor stacks, glowing vents and twin red banners', pair: false,
    build: (p) => {
      p.box(F, 0, 0.85, -1.08, 2.2, 1.6, 0.65);
      p.box(P, 0, 1.75, -1.2, 1.9, 0.85, 0.7);
      p.box(S, 0, 2.6, -1.2, 1.6, 0.3, 0.62);
      p.box(R, 0, 2.9, -1.2, 1.2, 0.2, 0.5);
      p.box(D, 0, 1.1, -1.55, 1.2, 1.0, 0.18);
      p.box('spark', 0, 1.28, -1.64, 0.7, 0.24, 0.08);
      p.box('spark', 0, 1.62, -1.64, 0.7, 0.24, 0.08);
      for (const s of [-1, 1]) {
        p.cyl(S, s * 0.78, -1.3, 0.28, 1.4, 3.5, 16);
        p.box('spark', s * 0.78, 3.5, -1.3, 0.3, 0.12, 0.3);
        p.box(S, s * 1.35, 1.3, -1.05, 0.1, 2.6, 0.1);
        p.box(R, s * 1.42, 2.35, -1.05, 0.08, 1.25, 0.6);
        p.box(H, s * 1.42, 3.3, -1.05, 0.1, 0.16, 0.62);
        spike(p, P, s * 1.05, 2.9, -1.25, 0.2, 0.2, 0.55, 3);
      }
    },
  },

  // ===== DUELIST: Champion arena fighter =====
  hero_duelist_torso: {
    group: 'torso', name: 'Champion cockpit', note: 'Slim layered chest, crested helm, glowing visor slit, red trim', pair: false,
    build: (p) => {
      p.box(D, 0, 0, 0, 1.9, 0.4, 1.05);
      p.box(F, 0, 0.4, 0, 2.15, 0.16, 1.25);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.52, 0.36, 0.58, 0.56, 0.56, 0.14, -s * 0.28);
        p.box(R, s * 0.52, 0.84, 0.6, 0.4, 0.12, 0.1, -s * 0.28);
        p.box(D, s * 1.08, 0.34, 0, 0.16, 0.58, 1.0);
        p.box(R, s * 1.08, 0.88, 0, 0.18, 0.1, 0.8);
      }
      p.box(P, 0, 0.56, 0, 2.1, 0.5, 1.35);
      p.box(S, 0, 1.06, 0, 2.3, 0.5, 1.45);
      p.box(P, 0, 1.56, 0, 2.0, 0.4, 1.3);
      p.box(D, 0, 1.96, -0.1, 1.8, 0.22, 1.1);                          // roof deck, top 2.18
      p.box(R, 0, 0.72, 0.7, 1.5, 0.14, 0.12);
      // helm
      p.box(D, 0, 2.18, 0.05, 0.75, 0.22, 0.75);
      p.box(D, 0, 2.4, 0.08, 0.85, 0.52, 0.88);
      p.box(S, 0, 2.5, 0.54, 0.7, 0.32, 0.12);
      p.box('spark', 0, 2.68, 0.62, 0.56, 0.1, 0.06);
      p.box(H, 0, 2.86, 0.36, 0.95, 0.12, 0.34);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.44, 2.45, 0.2, 0.14, 0.4, 0.5);
        p.box(S, s * 1.1, 1.25, -0.15, 0.14, 0.65, 1.0);
        p.box(R, s * 1.16, 1.9, -0.35, 0.1, 0.55, 0.7);
        p.box(H, s * 0.72, 0.68, 0.66, 0.36, 0.16, 0.1, -s * 0.3);
      }
      // tall swept plume
      p.box(R, 0, 2.92, -0.1, 0.18, 0.35, 0.8);
      p.box(R, 0, 3.22, -0.35, 0.14, 0.4, 0.7);
      p.box(R, 0, 3.55, -0.6, 0.1, 0.35, 0.55);
      p.box(H, 0, 2.98, -0.12, 0.2, 0.1, 0.5);
    },
  },
  hero_duelist_shoulders: {
    group: 'shoulders', name: 'Champion pauldron', note: 'Layered blade plate with red fin and spike', pair: true,
    build: (p) => {
      p.box(F, 1.95, 1.0, 0, 0.8, 0.65, 1.15);
      p.box(P, 2.05, 1.62, 0, 0.95, 0.42, 1.3);
      p.box(S, 2.2, 2.02, 0, 0.75, 0.22, 1.0);
      p.box(R, 2.2, 1.7, 0.66, 0.5, 0.14, 0.1);
      p.box(H, 2.2, 1.5, 0.66, 0.4, 0.1, 0.1);
      spike(p, P, 2.15, 2.22, 0.3, 0.22, 0.22, 0.65, 4);
      p.box(S, 2.5, 1.9, -0.4, 0.14, 0.55, 0.75);
      p.box(R, 2.56, 2.45, -0.55, 0.1, 0.4, 0.45);
    },
  },
  hero_duelist_back: {
    group: 'back', name: 'Champion banner pack', note: 'Twin red arena banners, spikes and blue fins', pair: false,
    build: (p) => {
      p.box(F, 0, 1.0, -0.92, 1.3, 1.1, 0.45);
      p.box(P, 0, 1.75, -1.0, 1.0, 0.4, 0.45);
      p.box(R, 0, 2.15, -1.05, 0.3, 0.5, 0.24);
      p.box(H, 0, 2.05, -1.14, 0.34, 0.12, 0.1);
      for (const s of [-1, 1]) {
        p.box(S, s * 0.5, 1.2, -1.0, 0.12, 2.3, 0.12);
        p.box(R, s * 0.56, 2.25, -1.02, 0.08, 1.15, 0.5);
        p.box(H, s * 0.56, 3.15, -1.02, 0.1, 0.14, 0.52);
        spike(p, S, s * 0.42, 2.0, -1.15, 0.14, 0.16, 0.6, 3);
        p.box(B, s * 0.82, 1.35, -1.05, 0.16, 0.7, 0.6, -s * 0.3);
      }
    },
  },

  // ===== RIPPER: simian-frame grappler that rips arms off =====
  hero_ripper_legs: {
    group: 'legs', name: 'Ripper gorilla legs', note: 'Short, bent hind legs with clawed feet for the simian frame', pair: false,
    mountY: 2.35, gait: 'simian',
    build: (p) => {
      for (const s of [-1, 1]) {
        const x = s * 0.95;
        // thigh: hip block, thigh armour, red stripe, knee guard
        p.box(D, x, 1.62, -0.5, 0.95, 0.66, 0.95);
        p.box(P, x, 1.15, -0.35, 1.0, 0.62, 1.0);
        p.box(R, x, 1.22, 0.16, 0.72, 0.16, 0.12);
        p.box(S, x, 0.94, -0.05, 0.88, 0.36, 0.9);
        // lower leg: shin, red stripe, ankle, broad clawed foot, toe claws, heel
        p.box(S, x, 0.42, -0.16, 0.8, 0.62, 0.82);
        p.box(R, x, 0.55, 0.26, 0.66, 0.14, 0.08);
        p.box(D, x, 0.16, -0.34, 0.72, 0.26, 0.74);
        p.box(D, x, 0, -0.45, 1.12, 0.34, 1.6);
        p.box(P, x, 0, 0.18, 1.02, 0.22, 0.42);
        p.box(D, x, 0, -1.22, 0.9, 0.3, 0.36);
        for (const dx of [-0.34, 0, 0.34]) p.box(S, x + dx, 0, 0.32, 0.24, 0.22, 0.36);
        p.box('metal', x, 0.36, -0.15, 0.5, 0.1, 0.3);
      }
      // waist bridge and mount collar
      p.box(D, 0, 1.86, -0.45, 2.25, 0.55, 1.05);
      p.box(F, 0, 2.18, -0.25, 2.0, 0.17, 1.15);
      p.box(R, 0, 2.02, 0.28, 1.5, 0.14, 0.12);
    },
  },
  hero_ripper_torso: {
    group: 'torso', name: 'Ripper cockpit', note: 'Hunched grapple frame, toothed jaw cowl, four glowing eyes', pair: false,
    build: (p) => {
      p.box(D, 0, 0, 0, 2.0, 0.42, 1.1);
      p.box(F, 0, 0.42, 0, 2.25, 0.16, 1.3);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.56, 0.38, 0.62, 0.62, 0.56, 0.15, -s * 0.26);
        p.box(R, s * 0.56, 0.84, 0.64, 0.44, 0.12, 0.12, -s * 0.26);
        p.box(D, s * 1.14, 0.36, 0, 0.16, 0.58, 1.05);
        p.box(R, s * 1.14, 0.9, 0, 0.18, 0.1, 0.85);
      }
      // hunched chest, pushed forward
      p.box(D, 0, 0.58, 0.05, 2.25, 0.5, 1.5);
      p.box(S, 0, 1.08, 0.1, 2.4, 0.55, 1.6);
      p.box(P, 0, 1.63, 0.15, 2.1, 0.42, 1.45);
      p.box(D, 0, 2.05, -0.05, 1.7, 0.2, 1.05);                        // roof deck, top 2.25
      // toothed jaw cowl and glowing maw
      p.box('spark', 0, 1.2, 0.92, 1.2, 0.2, 0.08);
      p.box(S, 0, 0.9, 0.88, 1.6, 0.32, 0.44);
      p.box(P, 0, 1.45, 0.86, 1.9, 0.3, 0.5);
      for (const s of [-1, 1]) {
        p.box(H, s * 0.42, 1.3, 1.02, 0.2, 0.16, 0.22);
        p.box(H, s * 0.42, 1.1, 1.02, 0.2, 0.16, 0.22);
        p.box('spark', s * 0.75, 1.94, 0.92, 0.3, 0.1, 0.06);          // four eyes
        p.box('spark', s * 0.3, 1.94, 0.94, 0.3, 0.1, 0.06);
        p.box(S, s * 1.12, 1.25, -0.2, 0.14, 0.6, 1.0);                // swept side fins
        p.box(R, s * 1.18, 1.9, -0.4, 0.1, 0.5, 0.7);
        spike(p, S, s * 1.12, 2.3, -0.3, 0.16, 0.18, 0.45, 3);
      }
      p.box(D, 0, 1.86, 0.8, 2.0, 0.3, 0.2);                           // visor band
      p.box(P, 0, 2.15, 0.55, 2.2, 0.14, 0.55);                        // brow
      p.box(D, 0, 1.7, -0.72, 1.2, 0.5, 0.35);                         // hydraulic spine
      p.box('metal', 0, 2.2, -0.72, 0.7, 0.16, 0.25);
    },
  },
  hero_ripper_shoulders: {
    group: 'shoulders', name: 'Ripper shoulder hooks', note: 'Hooked pauldron with grab barbs, spikes and red trim', pair: true,
    build: (p) => {
      p.box(F, 2.0, 1.05, 0, 0.95, 0.75, 1.3);
      p.box(P, 2.12, 1.7, 0, 1.05, 0.45, 1.5);
      p.box(S, 2.28, 2.12, 0, 0.85, 0.24, 1.2);
      p.box(R, 2.35, 1.78, 0.74, 0.6, 0.14, 0.1);
      p.box(H, 2.35, 1.78, -0.74, 0.6, 0.14, 0.1);
      // forward grab hook
      p.box(S, 2.3, 1.25, 0.78, 0.3, 0.5, 0.4);
      p.box(S, 2.3, 1.62, 1.04, 0.24, 0.24, 0.36);
      p.box(S, 2.3, 1.36, 1.28, 0.18, 0.4, 0.2);
      spike(p, S, 2.25, 2.36, 0.32, 0.26, 0.26, 0.7, 4);
      spike(p, P, 2.3, 2.34, -0.4, 0.22, 0.22, 0.55, 3);
      p.box(D, 2.9, 1.25, 0, 0.2, 0.5, 0.95);
      p.cyl('metal', 2.55, 0.35, 0.09, 1.3, 2.2, 10);
    },
  },
  hero_ripper_back: {
    group: 'back', name: 'Ripper winch and boosters', note: 'Glowing radiator, red tanks, tow hooks and booster cans', pair: false,
    build: (p) => {
      p.box(F, 0, 1.0, -1.0, 1.9, 1.35, 0.6);
      p.box(P, 0, 1.75, -1.1, 1.6, 0.55, 0.65);
      p.box(D, 0, 2.3, -1.1, 1.2, 0.25, 0.55);
      p.box(D, 0, 1.2, -1.34, 0.9, 0.7, 0.16);
      for (let i = 0; i < 3; i++) p.box('spark', 0, 1.3 + i * 0.2, -1.44, 0.6, 0.1, 0.06);
      for (const s of [-1, 1]) {
        p.cyl(R, s * 0.58, -1.3, 0.32, 1.05, 2.6, 16);
        p.cyl(S, s * 0.58, -1.3, 0.36, 2.6, 2.74, 16);
        p.cyl(D, s * 0.58, -1.3, 0.36, 1.48, 1.64, 16);
        p.box(S, s * 1.15, 1.65, -1.05, 0.3, 0.3, 0.3);
        p.box(S, s * 1.32, 1.45, -1.05, 0.2, 0.5, 0.22);
        p.box(S, s * 1.32, 1.3, -0.9, 0.16, 0.3, 0.3);
        p.cyl(S, s * 0.7, -1.22, 0.2, 0.35, 1.0, 14);
        p.box('spark', s * 0.7, 0.27, -1.22, 0.24, 0.08, 0.24);
      }
    },
  },
  hero_ripper_arms: {
    group: 'arms', name: 'Ripper pincer arms', note: 'Gorilla-length arms with twin-jaw pincer fists; the lower jaws knuckle-walk, then lift to grab when rearing up', pair: true,
    build: (p) => {
      const x = 1.72;
      // shoulder ball and upper arm
      p.box(F, x, 0.35, 0.85, 1.02, 1.0, 1.06);
      p.box(S, 2.2, 0.45, 0.85, 0.14, 0.56, 0.72);
      p.box(P, x, 0.12, 0.74, 0.88, 0.74, 0.96);
      p.box(R, x, 0.3, 0.74, 0.92, 0.12, 1.0);
      p.box(H, x, 0.1, 1.24, 0.7, 0.14, 0.12);
      // elbow joint
      p.box(D, x, -0.62, 0.6, 1.0, 0.34, 1.05);
      p.box(S, 2.23, -0.55, 0.6, 0.16, 0.5, 0.62);
      p.box(S, 1.21, -0.55, 0.6, 0.16, 0.5, 0.62);
      // forearm gauntlet with ram pistons
      p.box(S, x, -1.74, 0.7, 1.26, 1.12, 1.44);
      p.box(P, x, -1.66, 0.7, 1.4, 0.84, 1.58);
      p.box(D, x, -1.94, 0.74, 1.18, 0.24, 1.34);
      p.box(H, x, -1.36, 1.44, 0.86, 0.14, 0.1);
      p.box(R, x, -1.58, 1.44, 0.56, 0.12, 0.1);
      p.cyl('metal', 2.16, 0.52, 0.1, -1.66, -0.6, 10);
      p.cyl('metal', 1.28, 0.52, 0.1, -1.66, -0.6, 10);
      // pincer wrist housing, sole of the claw rests on the ground
      p.box(F, x, -2.35, 0.9, 1.14, 0.7, 1.2);
      p.box(D, x, -2.35, 1.42, 0.96, 0.16, 0.4);
      p.cyl('metal', x, 1.02, 0.13, -2.0, -0.86, 12);
      // upper jaw and teeth pointing down
      p.box(S, x, -1.64, 1.36, 0.92, 0.34, 0.82);
      p.box(P, x, -1.3, 1.28, 0.74, 0.14, 0.6);
      p.box(H, x, -1.5, 1.74, 0.84, 0.14, 0.1);
      for (const zz of [1.18, 1.44, 1.7]) {
        p.box('metal', x, -1.8, zz, 0.52, 0.2, 0.14);
        p.box('metal', x, -1.92, zz + 0.05, 0.32, 0.14, 0.1);
      }
      p.box(S, x, -1.64, 1.88, 0.38, 0.3, 0.28);
      p.box('metal', x, -1.86, 1.97, 0.24, 0.26, 0.14);
      // lower jaw, rests flat on the ground in the all-fours stance
      p.box(S, x, -2.35, 1.38, 0.92, 0.34, 0.86);
      p.box(D, x, -2.35, 1.3, 0.76, 0.12, 0.6);
      p.box(H, x, -2.22, 1.74, 0.84, 0.14, 0.1);
      for (const zz of [1.18, 1.44, 1.7]) {
        p.box('metal', x, -2.03, zz, 0.52, 0.2, 0.14);
        p.box('metal', x, -1.91, zz + 0.05, 0.32, 0.14, 0.1);
      }
      p.box(S, x, -2.35, 1.9, 0.38, 0.3, 0.28);
      p.box('metal', x, -2.2, 1.99, 0.24, 0.26, 0.14);
      // side barbs for hooking limbs
      p.box('metal', 2.2, -1.15, 1.0, 0.14, 0.3, 0.45, -0.3);
      p.box('metal', 1.24, -1.15, 1.0, 0.14, 0.3, 0.45, 0.3);
      p.muzzle(1.72, -1.8725, 2.06);
    },
  },

  // ===== hover skiff chassis: drive type for the transit view =====
  hero_hover_legs: {
    group: 'legs', name: 'Hover skiff chassis', note: 'Skirt hull, twin rear fan thrusters, glowing underside', mountY: 1.35,
    build: (p) => {
      p.box(D, 0, 0.25, 0, 1.8, 0.35, 3.0);
      p.box(D, 0, 0.05, 0, 1.5, 0.22, 2.9);
      p.box('screen', 0, 0.02, 0, 1.2, 0.06, 2.6);
      p.box(P, 0, 0.6, -0.1, 1.6, 0.4, 2.5);
      p.box(S, 0, 0.6, 1.25, 1.2, 0.3, 0.5);
      p.box(H, 0, 0.55, 1.45, 0.9, 0.16, 0.1);
      p.box(F, 0, 0.32, 0, 1.9, 0.16, 3.1);
      for (const s of [-1, 1]) {
        p.box(S, s * 1.1, 0.35, -0.4, 0.4, 0.55, 1.6);
        p.cyl(D, s * 1.1, -1.25, 0.42, 0.35, 0.55, 14);
        p.cyl('screen', s * 1.1, -1.25, 0.3, 0.3, 0.36, 14);
        p.box(P, s * 0.95, 0.55, 0.85, 0.25, 0.2, 0.8);
        p.box(H, s * 1.15, 0.7, -0.9, 0.14, 0.5, 0.6);
      }
    },
  },
};
