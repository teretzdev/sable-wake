/* SandPiper experimental mech parts.
   Two large walker legs with big ankle yokes carry a pod cockpit. A long focus
   rail sits on the pod roof. The legs use the standard biped segment heights
   (foot below 0.45 m, knee at 1.75 m) so the kit walker rig and IK can drive them. */

export const SANDPIPER_PARTS = {
  sandpiper_legs: {
    group: 'legs', name: 'SandPiper walker legs', note: 'Two wide legs, heavy ankle yokes and long shins', pair: false,
    mountY: 3.35, gait: 'biped',
    build: (p) => {
      for (const s of [-1, 1]) {
        const lx = s * 1.25;
        // foot: broad sole, toe bumper, heel pad (foot is below y = 0.45)
        p.box('mech_dark', lx, 0, 0.22, 1.42, 0.3, 2.3);
        p.box('mech_hazard', lx, 0.3, 1.25, 1.08, 0.15, 0.42);
        p.box('mech_dark', lx, 0, -0.92, 1.12, 0.28, 0.5);
        p.box('mech_frame', lx, 0.3, 0.05, 1.05, 0.16, 1.08);
        p.box('mech_steel', lx, 0.16, 1.06, 0.72, 0.16, 0.34);
        // ankle yoke: the wide joint that carries the pod's weight
        p.box('mech_steel', lx, 0.46, 0.02, 0.96, 0.58, 1.02);
        p.box('mech_frame', lx, 0.58, 0.58, 1.14, 0.34, 0.2);
        p.box('mech_hazard', lx, 0.76, 0.6, 0.62, 0.14, 0.12);
        p.box('mech_dark', s * 1.93, 0.42, 0.02, 0.3, 0.62, 0.82);
        p.box('mech_hazard', s * 2.09, 0.62, 0.02, 0.06, 0.22, 0.5);
        p.box('mech_dark', lx, 0.46, -0.56, 0.72, 0.5, 0.24);
        // shin: long strut, front guard, rear piston
        p.box('mech_light', lx, 1.02, 0.06, 0.86, 0.68, 0.94);
        p.box('mech_frame', lx, 1.16, 0.56, 0.66, 0.46, 0.14);
        p.box('mech_hazard', lx, 1.38, 0.64, 0.46, 0.12, 0.08);
        p.cyl('metal', lx, -0.52, 0.13, 0.52, 1.62, 12);
        p.box('mech_dark', lx, 1.5, -0.2, 0.74, 0.28, 0.86);
        // knee block and thigh
        p.box('mech_frame', lx, 1.66, -0.02, 0.9, 0.38, 0.94);
        p.box('mech_light', lx, 1.88, 0.04, 1.04, 0.94, 1.08);
        p.box('mech_steel', lx, 2.02, 0.62, 0.8, 0.56, 0.16);
        p.box('mech_hazard', lx, 2.74, 0.05, 0.86, 0.12, 0.98);
        p.box('mech_dark', lx, 2.8, -0.14, 0.74, 0.42, 0.84);
        p.box('mech_frame', lx, 0.92, -0.68, 0.4, 0.72, 0.14, s * 0.12);
      }
      // cross beam and mount collar (kept centred so the walker rig treats them as body)
      p.box('mech_dark', 0, 2.98, 0, 2.5, 0.28, 0.72);
      p.box('mech_steel', 0, 3.08, 0.05, 2.05, 0.24, 1.15);
      p.box('mech_frame', 0, 3.26, 0.02, 2.25, 0.1, 1.25);
      p.box('mech_hazard', 0, 3.12, 0.64, 1.15, 0.12, 0.08);
      p.socket('feet', -1.25, 0, 1.46);
      p.socket('feet', 1.25, 0, 1.46);
      p.muzzle(0, 0.22, 1.48);
    },
  },

  sandpiper_pod: {
    group: 'torso', name: 'SandPiper pod cockpit', note: 'Armoured cockpit pod with wrap glass and roof sensors', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0, 0.05, 1.9, 0.5, 1.5);
      p.box('mech_frame', 0, 0.5, 0.1, 2.3, 0.16, 2.1);
      p.box('mech_steel', 0, 0.66, 0.15, 2.5, 1.36, 2.55);
      // stepped nose with a wide front canopy
      p.box('mech_light', 0, 0.66, 1.36, 1.9, 0.5, 1.0);
      p.box('mech_light', 0, 1.16, 1.45, 1.62, 0.55, 0.8);
      p.box('mech_dark', 0, 1.28, 1.865, 1.06, 0.3, 0.09);
      p.box('glass', 0, 1.33, 1.94, 1.5, 0.42, 0.08);
      p.box('mech_dark', 0, 1.18, 1.875, 0.14, 0.5, 0.1);
      p.box('mech_hazard', 0, 0.78, 1.875, 1.72, 0.14, 0.08);
      // side glass, armour strip and skirt
      for (const s of [-1, 1]) {
        p.box('glass', s * 1.262, 1.08, 0.68, 0.06, 0.46, 0.95);
        p.box('mech_dark', s * 1.27, 1.58, 0.25, 0.1, 0.14, 1.55);
        p.box('mech_hazard', s * 1.278, 0.86, 0.15, 0.06, 0.2, 1.7);
        p.box('mech_frame', s * 1.32, 0.36, 0.45, 0.2, 0.5, 1.2);
        p.box('mech_dark', s * 1.42, 0.5, -0.55, 0.14, 0.36, 0.52);
      }
      // roof deck, hatch collar and sensors
      p.box('mech_steel', 0, 2.02, 0.1, 2.1, 0.2, 2.25);
      p.box('mech_hazard', 0, 2.22, 0.86, 1.35, 0.1, 0.34);
      p.box('mech_dark', -0.62, 2.22, -0.5, 0.62, 0.08, 0.86);
      p.box('mech_light', 0.66, 2.22, -0.55, 0.46, 0.18, 0.9);
      p.box('spark', 0.66, 2.4, -0.14, 0.22, 0.1, 0.18);
      p.box('screen', 0.66, 2.31, 0.02, 0.3, 0.08, 0.32);
      p.box('mech_dark', 0.86, 2.22, -0.98, 0.08, 0.52, 0.08);
      p.box('spark', 0.86, 2.74, -0.98, 0.1, 0.1, 0.1);
      // chin sensor and rear vent
      p.box('mech_dark', 0, 0.1, 1.02, 0.86, 0.4, 0.82);
      p.box('screen', 0, 0.24, 1.44, 0.52, 0.12, 0.08);
      p.box('mech_frame', 0, 1.12, -1.14, 1.5, 0.72, 0.18);
      p.box('mech_hazard', 0, 1.28, -1.24, 0.95, 0.12, 0.08);
      p.muzzle(0, 1.54, 2.04);
    },
  },

  sandpiper_rail: {
    group: 'shoulderWeapon', name: 'SandPiper focus rail', note: 'Long twin-rail cannon with scope and coil spacers', pair: false,
    build: (p) => {
      // cradle and counterweight
      p.box('mech_dark', 0, 2.22, -0.1, 1.08, 0.3, 1.7);
      p.box('mech_frame', 0, 2.34, -0.95, 0.92, 0.48, 0.82);
      p.box('mech_hazard', 0, 2.5, -1.4, 0.6, 0.18, 0.08);
      // receiver and scope
      p.box('mech_steel', 0, 2.36, 0.48, 1.06, 0.54, 2.1);
      p.box('mech_dark', 0, 2.86, 0.2, 0.5, 0.3, 1.0);
      p.box('glass', 0, 2.94, 0.72, 0.34, 0.16, 0.06);
      p.box('mech_hazard', 0, 2.56, 1.55, 1.12, 0.14, 0.24);
      // barrel shroud and twin rails
      p.box('mech_dark', 0, 2.4, 2.3, 0.6, 0.34, 1.7);
      for (const s of [-1, 1]) {
        p.box('metal_dark', s * 0.23, 2.45, 2.7, 0.14, 0.2, 3.5);
        p.box('mech_frame', s * 0.36, 2.36, 1.7, 0.1, 0.42, 0.55);
      }
      for (const z of [1.75, 2.45, 3.15, 3.85]) p.box('mech_hazard', 0, 2.33, z, 0.74, 0.44, 0.18);
      p.box('screen', 0, 2.49, 3.32, 0.1, 0.1, 0.55);
      p.box('metal', 0, 2.42, 4.45, 0.5, 0.3, 0.22);
      p.box('mech_dark', 0, 2.2, 3.0, 0.28, 0.18, 0.9);
      p.muzzle(0, 2.57, 4.6);
    },
  },

  sandpiper_pack: {
    group: 'back', name: 'SandPiper power pack', note: 'Twin power cells, radiator grille and rear exhausts', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0.82, -1.34, 2.0, 1.44, 0.62);
      p.box('mech_hazard', 0, 1.9, -1.04, 1.34, 0.16, 0.28);
      p.box('mech_frame', 0, 2.06, -1.32, 1.7, 0.14, 0.7);
      for (const s of [-1, 1]) {
        p.cyl('mech_dark', s * 0.5, -1.5, 0.34, 0.62, 2.02, 14);
        p.cyl('mech_hazard', s * 0.5, -1.5, 0.355, 1.26, 1.44, 14);
        p.cyl('spark', s * 0.5, -1.5, 0.25, 2.02, 2.1, 14);
        p.box('mech_steel', s * 0.92, 0.86, -1.38, 0.28, 1.28, 0.72);
      }
      for (const y of [1.12, 1.32, 1.52]) p.box('mech_hazard', 0, y, -1.68, 0.6, 0.1, 0.08);
      p.box('mech_dark', 0, 1.98, -1.68, 0.8, 0.2, 0.2);
      p.socket('exhaust', 0, 2.28, -1.72);
      p.muzzle(0, 2.22, -0.92);
    },
  },
};
