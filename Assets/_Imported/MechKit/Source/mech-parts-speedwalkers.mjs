/* Speed walkers: light biped frames built for sprinting, with large glass
   canopies. Two cockpit bodies share one long-legged sprint chassis and one
   compact thruster pack. Biped builders follow the kit leg rules: feet below
   0.45 m, shins up to 1.75 m, thighs above; mountY 3.0. */

export const SPEEDWALKER_PARTS = {
  dart_legs: {
    group: 'legs', name: 'Dart sprint legs', note: 'Long light biped legs, spring shins, low feet and air fairings', pair: false,
    mountY: 3.0, gait: 'biped',
    build: (p) => {
      for (const s of [-1, 1]) {
        const x = s * 0.94;
        // foot: low sole, hazard toe, heel, ankle block
        p.box('mech_dark', x, 0, 0.34, 0.7, 0.24, 1.25);
        p.box('mech_hazard', x, 0.2, 0.95, 0.52, 0.14, 0.22);
        p.box('mech_dark', x, 0, -0.36, 0.5, 0.26, 0.3);
        p.box('mech_frame', x, 0.24, 0.03, 0.5, 0.16, 0.66);
        // spring shin: steel core, front fairing, hazard band, rear piston, knee block
        p.box('mech_steel', x, 0.4, 0.1, 0.4, 0.72, 0.46);
        p.box('mech_light', x, 0.7, 0.4, 0.46, 0.56, 0.16);
        p.box('mech_hazard', x, 1.0, 0.12, 0.44, 0.14, 0.5);
        p.cyl('metal', x, -0.26, 0.09, 0.55, 1.6, 10);
        p.box('mech_frame', x, 1.5, 0.02, 0.5, 0.24, 0.62);
        // long thigh, light plate, hazard stripe, front guard
        p.box('mech_light', x, 1.84, -0.02, 0.54, 0.96, 0.58);
        p.box('mech_dark', x, 2.76, 0, 0.62, 0.22, 0.68);
        p.box('mech_hazard', x, 2.24, -0.34, 0.5, 0.14, 0.08);
        p.box('mech_steel', x, 1.9, 0.32, 0.38, 0.5, 0.08);
      }
      p.box('mech_steel', 0, 2.96, 0.1, 1.8, 0.24, 0.6);
      p.box('mech_frame', 0, 3.06, 0, 2.0, 0.16, 0.95);
      p.socket('feet', -0.94, 0, 1.2);
      p.socket('feet', 0.94, 0, 1.2);
      p.muzzle(0, 0.22, 1.68);
    },
  },

  dart_canopy: {
    group: 'torso', name: 'Dart canopy cockpit', note: 'Needle nose, bubble glass canopy, dorsal fin and nose blaster', pair: false,
    build: (p) => {
      // lower hull and pointed nose
      p.box('mech_dark', 0, 0, 0, 1.5, 0.35, 1.5);
      p.box('mech_frame', 0, 0.35, 0.1, 1.8, 0.18, 1.9);
      p.box('mech_light', 0, 0.53, 0.2, 1.62, 0.55, 2.0);
      p.box('mech_dark', 0, 0.5, 0.98, 1.3, 0.36, 0.9);
      p.box('mech_light', 0, 0.86, 1.06, 1.5, 0.2, 0.8);
      p.box('mech_hazard', 0, 0.72, 1.48, 1.42, 0.12, 0.08);
      // canopy frame, big glass windshield, roof and side glass
      p.box('mech_frame', 0, 1.08, 0.15, 1.42, 0.1, 1.5);
      p.box('glass', 0, 1.18, 1.04, 1.05, 0.46, 0.08);
      p.box('glass', 0, 1.6, 0.3, 1.15, 0.08, 0.95);
      for (const s of [-1, 1]) {
        p.box('glass', s * 0.64, 1.24, 0.32, 0.06, 0.36, 1.0);
        p.box('mech_dark', s * 0.66, 1.08, 1.02, 0.12, 0.6, 0.14);
        p.box('mech_frame', s * 0.69, 1.1, -0.2, 0.1, 0.5, 0.14);
        p.box('mech_hazard', s * 0.75, 0.78, -0.25, 0.08, 0.18, 0.9);
        p.box('mech_dark', s * 0.83, 0.55, 0.25, 0.16, 0.36, 0.9);
        p.box('screen', s * 0.92, 0.62, 0.8, 0.06, 0.1, 0.2);
      }
      p.box('mech_frame', 0, 1.56, -0.42, 1.15, 0.14, 0.16);
      // rear cowl, dorsal fin and exhausts
      p.box('mech_dark', 0, 0.72, -0.95, 1.5, 0.6, 0.5);
      p.box('mech_light', 0, 1.08, -0.85, 0.12, 0.5, 0.6);
      p.box('mech_hazard', 0, 1.36, -0.85, 0.16, 0.12, 0.5);
      for (const s of [-1, 1]) p.box('spark', s * 0.5, 0.74, -1.22, 0.24, 0.12, 0.06);
      // nose blaster under the canopy
      p.box('mech_dark', 0, 0.42, 1.15, 0.46, 0.28, 0.62);
      p.box('metal', 0, 0.5, 1.8, 0.16, 0.16, 1.05);
      p.box('mech_hazard', 0, 0.47, 1.42, 0.24, 0.24, 0.14);
      p.box('spark', 0, 0.56, 2.33, 0.08, 0.08, 0.06);
      p.muzzle(0, 0.58, 2.45);
    },
  },

  kestrel_canopy: {
    group: 'torso', name: 'Kestrel canopy cockpit', note: 'Wide twin-seat glass canopy, swept side pods, twin tail fins and twin nose blasters', pair: false,
    build: (p) => {
      // lower hull and wide nose
      p.box('mech_dark', 0, 0, 0, 1.8, 0.36, 1.7);
      p.box('mech_frame', 0, 0.36, 0.1, 2.15, 0.18, 2.15);
      p.box('mech_light', 0, 0.54, 0.25, 1.95, 0.55, 2.3);
      p.box('mech_dark', 0, 0.54, 1.12, 1.6, 0.36, 1.0);
      p.box('mech_light', 0, 0.9, 1.25, 1.8, 0.2, 0.9);
      p.box('mech_hazard', 0, 0.76, 1.72, 1.72, 0.12, 0.08);
      // canopy frame and wide wrap glass
      p.box('mech_frame', 0, 1.1, 0.15, 1.75, 0.1, 1.75);
      p.box('glass', 0, 1.22, 1.24, 1.45, 0.5, 0.08);
      p.box('glass', 0, 1.72, 0.4, 1.6, 0.08, 1.15);
      for (const s of [-1, 1]) {
        p.box('glass', s * 0.82, 1.26, 0.42, 0.06, 0.42, 1.15);
        p.box('mech_dark', s * 0.86, 1.1, 1.22, 0.12, 0.66, 0.14);
        p.box('mech_frame', s * 0.88, 1.12, -0.2, 0.1, 0.56, 0.14);
        // swept side wing pod with hazard edge and lamp
        p.box('mech_light', s * 1.2, 0.78, -0.35, 0.42, 0.3, 1.3, s * 0.12);
        p.box('mech_hazard', s * 1.42, 0.88, -0.35, 0.08, 0.2, 1.0);
        p.box('screen', s * 1.02, 0.64, 0.7, 0.06, 0.1, 0.22);
        // twin tail fin
        p.box('mech_light', s * 0.62, 1.5, -0.95, 0.12, 0.72, 0.62, s * 0.16);
        p.box('mech_hazard', s * 0.62, 2.14, -0.95, 0.16, 0.14, 0.5, s * 0.16);
        // twin blaster housing, barrel and glowing tip
        p.box('mech_dark', s * 0.42, 0.45, 1.2, 0.38, 0.3, 0.85);
        p.box('metal', s * 0.42, 0.54, 2.05, 0.18, 0.18, 1.45);
        p.box('mech_hazard', s * 0.42, 0.5, 1.6, 0.26, 0.26, 0.16);
        p.box('spark', s * 0.42, 0.6, 2.79, 0.08, 0.08, 0.06);
      }
      p.box('mech_frame', 0, 1.66, -0.52, 1.6, 0.14, 0.16);
      p.box('mech_dark', 0, 0.74, -1.1, 1.8, 0.62, 0.55);
      for (const s of [-1, 1]) p.box('spark', s * 0.55, 0.78, -1.4, 0.26, 0.12, 0.06);
      p.muzzle(-0.42, 0.63, 2.9);
      p.muzzle(0.42, 0.63, 2.9);
    },
  },

  dart_thruster: {
    group: 'back', name: 'Dart thruster fin', note: 'Compact twin thrusters, dorsal fin and blue tail band', pair: false,
    build: (p) => {
      p.box('mech_dark', 0, 0.8, -0.95, 1.65, 0.95, 0.6);
      p.box('mech_steel', 0, 1.42, -1.0, 1.25, 0.3, 0.5);
      p.box('mech_frame', 0, 1.25, -1.3, 0.14, 1.25, 0.7);
      p.box('mech_hazard', 0, 2.36, -1.3, 0.18, 0.16, 0.74);
      p.box('mech_blue', 0, 1.65, -0.88, 1.1, 0.14, 0.08);
      for (const s of [-1, 1]) {
        p.box('mech_dark', s * 0.56, 0.62, -1.42, 0.62, 0.62, 0.55);
        p.box('mech_hazard', s * 0.56, 1.24, -1.42, 0.68, 0.14, 0.6);
        p.box('spark', s * 0.56, 0.76, -1.72, 0.36, 0.26, 0.06);
        p.box('mech_steel', s * 0.98, 1.05, -1.0, 0.18, 0.5, 0.8);
      }
      p.box('mech_dark', 0, 1.76, -1.0, 0.9, 0.12, 0.45);
      p.socket('exhaust', 0, 2.5, -1.72);
      p.muzzle(0, 1.2, -0.5);
    },
  },
};
