/* Simian: a frontier hybrid gorilla mech, built for the kit page.
   It lumbers on all fours (two short hind legs and two massive knuckle arms)
   and rears up on its hind legs when it needs to turn or guard.
   Frames follow the kit rules: legs origin on the ground, mountY 2.35 at the
   waist; torso, shoulders and arms are authored in the torso frame (+x right,
   +z front). Arm and shoulder parts are pairs, built for the right side (+x).
   Huge forearm gauntlets carry grafted shield slabs on their front faces.
   Rig data lives with the parts: `joints` holds the pivots in the part frame and
   `p.bone()` tags each limb piece with the bone it moves with. The kit page rig
   reads both, so the parts and the rig cannot drift apart. */

const P = 'mech_light', S = 'mech_steel', F = 'mech_frame', D = 'mech_dark', H = 'mech_hazard', R = 'mech_red';

export const SIMIAN_PARTS = {
  // ===== SHORT HIND LEGS =====
  sim_legs: {
    group: 'legs', name: 'Simian hind legs', note: 'Short, bent hind legs with broad feet, knuckle-walk base', pair: false,
    mountY: 2.35, gait: 'simian',
    // rig joints in the legs frame (origin on the ground, +z front)
    joints: { hip: [0.95, 1.95, -0.55], knee: [0.95, 1.05, -0.05], sole: [0.95, 0, -0.45] },
    build: (p) => {
      for (const s of [-1, 1]) {
        const x = s * 0.95;
        // thigh: hip block, thigh armour, front stripe, knee cap
        p.bone('thigh');
        p.box(D, x, 1.62, -0.50, 0.95, 0.66, 0.95);
        p.box(P, x, 1.15, -0.35, 1.0, 0.62, 1.0);
        p.box(H, x, 1.22, 0.16, 0.72, 0.16, 0.12);
        p.box(F, x, 0.94, -0.05, 0.88, 0.36, 0.9);
        // lower leg: shin, guard stripe, ankle, broad foot, toe plate, heel, top pad
        p.bone('lower');
        p.box(S, x, 0.42, -0.16, 0.8, 0.62, 0.82);
        p.box(H, x, 0.55, 0.26, 0.66, 0.14, 0.08);
        p.box(D, x, 0.16, -0.34, 0.72, 0.26, 0.74);
        p.box(D, x, 0, -0.45, 1.15, 0.34, 1.7);
        p.box(P, x, 0, 0.20, 1.05, 0.22, 0.42);
        p.box(D, x, 0, -1.22, 0.92, 0.30, 0.36);
        p.box(H, x, 0.34, -0.15, 0.55, 0.10, 0.34);
      }
      // waist bridge and mount collar (stay with the body, not the swinging limbs)
      p.bone('waist');
      p.box(D, 0, 1.86, -0.45, 2.25, 0.55, 1.05);
      p.box(F, 0, 2.18, -0.25, 2.0, 0.17, 1.15);
      p.box(H, 0, 2.02, 0.28, 1.5, 0.14, 0.12);
    },
  },

  // ===== SILVERBACK TORSO =====
  sim_torso: {
    group: 'torso', name: 'Silverback torso', note: 'Barrel chest, high shoulder hump, low gorilla head with brow and muzzle', pair: false,
    // rig pivot in the torso frame (origin at the mount seam): 0.30 m below the seam, 0.35 m back
    joints: { pivot: [0, -0.30, -0.35] },
    build: (p) => {
      // waist and belly
      p.box(D, 0, 0, 0, 2.15, 0.55, 1.35);
      p.box(S, 0, 0.30, 0.55, 2.55, 0.75, 1.9);
      // barrel chest and upper back
      p.box(P, 0, 0.55, 0.6, 2.85, 1.0, 2.05);
      p.box(S, 0, 1.40, 0.25, 2.95, 0.72, 2.2);
      // shoulder hump and silverback ridge
      p.box(D, 0, 2.05, -0.12, 2.35, 0.42, 1.65);
      p.box(P, 0, 2.42, -0.2, 1.45, 0.22, 1.2);
      p.box(H, 0, 2.64, -0.3, 0.5, 0.14, 0.9);
      // back plate and vents
      p.box(D, 0, 0.45, -0.72, 2.4, 1.35, 0.34);
      for (const x of [-0.7, 0, 0.7]) {
        p.box(F, x, 1.25, -0.92, 0.42, 0.34, 0.12);
        p.box('spark', x, 1.35, -0.97, 0.26, 0.14, 0.06);
      }
      // chest front armour, pecs, core
      p.box(S, 0, 0.5, 1.62, 2.35, 0.95, 0.24);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.62, 0.62, 1.78, 0.95, 0.72, 0.14, -s * 0.08);
        p.box(H, s * 0.62, 0.52, 1.84, 0.7, 0.12, 0.08, -s * 0.08);
      }
      p.box(F, 0, 0.82, 1.76, 0.5, 0.42, 0.12);
      p.box(R, 0, 0.9, 1.82, 0.28, 0.24, 0.08);
      p.box('spark', 0, 0.98, 1.86, 0.12, 0.1, 0.05);
      p.box(D, 0, 0.32, 1.32, 2.2, 0.32, 0.5);
      // neck and low head
      p.box(D, 0, 1.0, 1.68, 1.45, 0.72, 0.85);
      p.box(D, 0, 0.98, 2.35, 1.12, 0.95, 1.0);
      for (const s of [-1, 1]) {
        p.box(P, s * 0.64, 0.85, 2.3, 0.24, 0.72, 0.85);        // cheek plates
        p.box(H, s * 0.68, 1.05, 2.78, 0.14, 0.3, 0.14);        // cheek trim
        p.box(S, s * 0.68, 1.35, 2.2, 0.2, 0.34, 0.42);         // ear sensor pods
        p.box(F, s * 0.7, 1.69, 2.2, 0.12, 0.14, 0.26);
        p.box('spark', s * 0.34, 1.47, 2.9, 0.22, 0.1, 0.05);   // eyes
        p.box(H, s * 0.58, 0.72, 2.86, 0.12, 0.32, 0.4);        // muzzle vents
        p.box(F, s * 0.56, 0.62, 2.86, 0.08, 0.08, 0.28);
        p.box(P, s * 0.36, 0.44, 3.08, 0.14, 0.34, 0.14);       // tusks
      }
      // brow ridge, crest and eye visor
      p.box(S, 0, 1.62, 2.5, 1.55, 0.3, 0.85);
      p.box(P, 0, 1.92, 2.55, 1.3, 0.16, 0.55);
      p.box('glass', 0, 1.46, 2.86, 1.05, 0.16, 0.06);
      // muzzle and jaw
      p.box(S, 0, 0.62, 2.82, 1.02, 0.62, 0.56);
      p.box(D, 0, 1.02, 3.08, 0.42, 0.24, 0.1);
      p.box(D, 0, 0.42, 2.78, 1.16, 0.28, 0.68);
    },
  },

  // ===== GORILLA PAULDRONS =====
  sim_shoulders: {
    group: 'shoulders', name: 'Simian pauldrons', note: 'Layered deltoid slabs that widen the silverback hump', pair: true,
    build: (p) => {
      p.box(F, 1.55, 0.72, 0.85, 0.95, 0.95, 1.25);            // mount
      p.box(P, 1.95, 1.15, 0.85, 1.25, 1.0, 1.75);             // main pauldron
      p.box(S, 1.95, 2.12, 0.78, 1.45, 0.28, 1.95);            // top slab
      p.box(P, 1.85, 2.35, 0.55, 0.95, 0.22, 1.3);             // ridge cap
      p.box(H, 2.2, 1.55, 0.85, 0.14, 0.26, 1.5);              // side stripe
      p.box(H, 1.95, 1.4, 1.72, 0.95, 0.22, 0.1);              // front stripe
      p.box(S, 2.56, 0.7, 0.85, 0.26, 1.5, 1.55);              // outer drop plate
      p.box(P, 2.7, 1.05, 0.85, 0.14, 0.75, 1.1);              // outer panel
      p.box(H, 2.72, 1.35, 0.85, 0.08, 0.2, 0.9);              // outer hazard band
      p.box(D, 1.95, 0.62, 1.6, 0.95, 0.5, 0.22);              // front guard
      p.box(S, 2.62, 1.55, 1.35, 0.12, 0.3, 0.4);              // bolts
      p.box(S, 2.62, 1.55, 0.35, 0.12, 0.3, 0.4);
    },
  },

  // ===== MASSIVE FOREARMS WITH GRAFTED FRONT SHIELDS =====
  sim_arms: {
    group: 'arms', name: 'Simian shield arms', note: 'Huge gauntlet forearms, heavy knuckles and shield slabs grafted on the front', pair: true,
    // rig joints in the torso frame: shoulder ball, elbow joint and knuckle sole
    joints: { shoulder: [1.72, 0.85, 0.85], elbow: [1.72, -0.40, 0.60], knuckle: [1.72, -2.35, 0.90] },
    build: (p) => {
      const x = 1.72;
      // shoulder and upper arm (above the elbow joint)
      p.bone('upper');
      p.box(F, x, 0.35, 0.85, 1.05, 1.0, 1.05);                // shoulder ball
      p.box(S, x, 0.02, 0.76, 0.9, 0.72, 0.95);                // upper arm
      p.box(P, x, 0.16, 1.26, 0.72, 0.5, 0.14);                // upper arm plate
      p.box(H, x, 0.10, 0.76, 0.94, 0.12, 0.99);
      p.box(D, x, -0.62, 0.60, 1.0, 0.34, 1.05);               // elbow joint
      p.box(S, 2.23, -0.55, 0.60, 0.16, 0.5, 0.62);            // elbow caps
      p.box(S, 1.21, -0.55, 0.60, 0.16, 0.5, 0.62);
      // forearm gauntlet, cuff, wrist, knuckle fist and grafted shield (all move with the elbow)
      p.bone('fore');
      p.box(S, x, -1.68, 0.72, 1.38, 1.2, 1.5);
      p.box(P, x, -1.6, 0.70, 1.52, 0.9, 1.62);
      p.box(D, x, -1.98, 0.78, 1.2, 0.3, 1.36);
      p.box(F, x, -2.18, 0.82, 0.98, 0.22, 1.14);
      p.box(D, x, -2.35, 0.9, 1.16, 0.44, 1.2);                // knuckle block, sole at y 0
      p.box(P, x, -2.22, 1.52, 1.06, 0.5, 0.18);
      for (const dx of [-0.4, -0.13, 0.13, 0.4]) p.box(S, x + dx, -2.35, 1.58, 0.22, 0.36, 0.16);
      p.box(H, x, -1.98, 1.5, 0.8, 0.1, 0.08);
      // grafted front shield: brackets, main slab, raised layers, boss, rims and studs
      p.box(D, x, -0.75, 1.44, 0.72, 0.3, 0.3);
      p.box(D, x, -1.65, 1.46, 0.72, 0.3, 0.28);
      p.box(S, x, -1.9, 1.66, 1.66, 1.9, 0.22);                // main slab, local y -1.9..0.0
      p.box(P, x, -0.5, 1.82, 1.34, 0.72, 0.18);               // upper raised layer
      p.box(P, x, -1.44, 1.82, 1.34, 0.72, 0.18);              // lower raised layer
      p.box(H, x, -0.94, 1.86, 1.4, 0.22, 0.14);               // hazard band
      p.box(F, x, -1.06, 1.9, 0.72, 0.72, 0.16);               // boss frame
      p.box(R, x, -0.96, 1.94, 0.6, 0.6, 0.14);                // red boss
      p.box('spark', x, -0.79, 2.0, 0.26, 0.12, 0.05);         // boss lamp
      p.box(D, x, -0.06, 1.72, 1.74, 0.2, 0.36);               // top rim
      p.box(D, x, -2.02, 1.72, 1.74, 0.2, 0.36);               // bottom rim
      p.box(D, 0.93, -1.9, 1.72, 0.2, 1.84, 0.36);             // inner rim
      p.box(D, 2.51, -1.9, 1.72, 0.2, 1.84, 0.36);             // outer rim
      for (const dx of [-0.52, 0.52]) p.box(H, x + dx, -0.36, 1.92, 0.2, 0.2, 0.1);
      for (const dx of [-0.52, 0.52]) p.box(H, x + dx, -1.56, 1.92, 0.2, 0.2, 0.1);
    },
  },
};
