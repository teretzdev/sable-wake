/* Light runner mech parts: two legs with reverse-bent and/or extra joints,
   plus a Vulture/Buzzard-style pod body (hunched torso, shoulder weapon pods,
   rear pod array). Attacks use leg kicks. */
export const RUNNER_PARTS = {
  legs_runner_rev: {
    group: 'legs', name: 'Runner reverse-bent legs', note: 'Digitigrade two-segment legs, knee bent back', pair: false,
    mountY: 3.0, gait: 'biped',
    build: (p) => {
      for (const s of [-1, 1]) {
        const x = s * 0.9;
        p.box('mech_dark', x, 0, 0.32, 0.72, 0.24, 1.05);
        p.box('mech_hazard', x, 0.24, 0.72, 0.5, 0.14, 0.3);
        p.box('mech_frame', x, 0.32, 0.05, 0.48, 0.18, 0.58);
        p.box('mech_steel', x, 0.92, 0.16, 0.42, 1.15, 0.48);
        p.box('mech_frame', x, 1.72, -0.05, 0.52, 0.24, 0.62);
        p.box('mech_light', x, 2.28, -0.26, 0.48, 1.05, 0.52);
        p.box('mech_dark', x, 2.82, -0.08, 0.58, 0.22, 0.66);
      }
      p.box('mech_steel', 0, 2.96, 0.1, 1.75, 0.24, 0.58);
      p.box('mech_frame', 0, 3.06, 0, 1.95, 0.16, 0.95);
    },
  },
  legs_runner_extra: {
    group: 'legs', name: 'Runner extra-joint legs', note: 'Three-segment spring legs with an extra knee joint', pair: false,
    mountY: 3.0, gait: 'biped',
    build: (p) => {
      for (const s of [-1, 1]) {
        const x = s * 0.9;
        p.box('mech_dark', x, 0, 0.32, 0.72, 0.24, 1.05);
        p.box('mech_hazard', x, 0.24, 0.72, 0.5, 0.14, 0.3);
        p.box('mech_frame', x, 0.32, 0.05, 0.48, 0.18, 0.58);
        p.box('mech_steel', x, 0.62, 0.2, 0.4, 0.6, 0.44);
        p.box('mech_hazard', x, 1.08, 0.1, 0.48, 0.2, 0.52);
        p.box('mech_steel', x, 1.42, 0.05, 0.44, 0.68, 0.48);
        p.box('mech_frame', x, 1.72, -0.05, 0.52, 0.24, 0.62);
        p.box('mech_light', x, 2.28, -0.26, 0.48, 1.05, 0.52);
        p.box('mech_dark', x, 2.82, -0.08, 0.58, 0.22, 0.66);
      }
      p.box('mech_steel', 0, 2.96, 0.1, 1.75, 0.24, 0.58);
      p.box('mech_frame', 0, 3.06, 0, 1.95, 0.16, 0.95);
    },
  },
  legs_runner_both: {
    group: 'legs', name: 'Runner double-joint legs', note: 'Reverse-bent legs with an extra joint', pair: false,
    mountY: 3.0, gait: 'biped',
    build: (p) => {
      for (const s of [-1, 1]) {
        const x = s * 0.9;
        p.box('mech_dark', x, 0, 0.32, 0.72, 0.24, 1.05);
        p.box('mech_hazard', x, 0.24, 0.72, 0.5, 0.14, 0.3);
        p.box('mech_frame', x, 0.32, 0.05, 0.48, 0.18, 0.58);
        p.box('mech_steel', x, 0.62, 0.2, 0.4, 0.6, 0.44);
        p.box('mech_hazard', x, 1.08, 0.1, 0.48, 0.2, 0.52);
        p.box('mech_steel', x, 1.42, 0.05, 0.44, 0.68, 0.48);
        p.box('mech_frame', x, 1.72, -0.05, 0.52, 0.24, 0.62);
        p.box('mech_light', x, 2.28, -0.26, 0.48, 1.05, 0.52);
        p.box('mech_dark', x, 2.82, -0.08, 0.58, 0.22, 0.66);
      }
      p.box('mech_steel', 0, 2.96, 0.1, 1.75, 0.24, 0.58);
      p.box('mech_frame', 0, 3.06, 0, 1.95, 0.16, 0.95);
    },
  },

  // Vulture / Buzzard style pod body: hunched angular torso, raised cockpit head,
  // shoulder weapon pods (OmniPod style), rear pod array. No arms.
  runner_pod_torso: {
    group: 'torso', name: 'Vulture pod torso', note: 'Hunched angular body, raised cockpit head, slumping posture', pair: false,
    build: (p) => {
      // lower hull
      p.box('mech_dark', 0, 0, 0, 1.7, 0.45, 1.0);
      p.box('mech_frame', 0, 0.45, 0, 1.9, 0.18, 1.15);
      // mid chest, hunched forward
      p.box('mech_steel', 0, 0.63, -0.05, 2.0, 0.55, 1.25);
      p.box('mech_dark', 0, 1.18, -0.1, 1.75, 0.35, 1.05);
      // upper chest / neck
      p.box('mech_frame', 0, 1.53, 0.05, 1.35, 0.3, 0.85);
      // raised cockpit head at apex, protruding forward
      p.box('mech_light', 0, 1.83, 0.35, 1.15, 0.5, 0.8);
      p.box('mech_dark', 0, 1.88, 0.72, 0.85, 0.32, 0.45);
      p.box('mech_steel', 0, 2.0, 0.92, 0.55, 0.2, 0.28);
      // visor / glass
      p.box('glass', 0, 1.92, 0.82, 0.6, 0.12, 0.06);
      p.box('mech_hazard', 0, 1.76, 0.78, 0.7, 0.08, 0.06);
      // side intake fins
      for (const s of [-1, 1]) {
        p.box('mech_steel', s * 1.05, 0.85, 0, 0.16, 0.7, 1.1);
        p.box('mech_hazard', s * 1.05, 1.4, 0.1, 0.18, 0.12, 0.7);
        p.box('mech_dark', s * 0.95, 1.95, -0.3, 0.14, 0.45, 0.5);
      }
      // rear cowl
      p.box('mech_frame', 0, 1.35, -0.72, 1.5, 0.7, 0.28);
      p.box('mech_dark', 0, 1.05, -0.85, 1.1, 0.4, 0.16);
    },
  },
  runner_pod_shoulders: {
    group: 'shoulders', name: 'Vulture shoulder pods', note: 'Blocky weapon pods on each shoulder, missile-rack style', pair: true,
    build: (p) => {
      // pod housing
      p.box('mech_frame', 1.85, 0.95, -0.1, 0.75, 0.7, 1.35);
      p.box('mech_steel', 1.95, 1.65, -0.1, 0.6, 0.45, 1.15);
      p.box('mech_dark', 2.0, 2.1, -0.1, 0.45, 0.25, 0.9);
      // missile tubes front
      p.box('mech_hazard', 1.95, 1.25, 0.62, 0.55, 0.14, 0.75);
      p.box('mech_hazard', 1.95, 1.55, 0.62, 0.55, 0.14, 0.75);
      p.box('mech_hazard', 1.95, 1.85, 0.62, 0.55, 0.14, 0.75);
      // hazard band
      p.box('mech_hazard', 2.05, 1.0, 0.0, 0.12, 0.18, 1.2);
      // pod top cap
      p.box('mech_light', 1.95, 2.35, -0.1, 0.5, 0.14, 0.95);
      // side strut
      p.box('mech_dark', 2.35, 1.4, 0.1, 0.12, 0.9, 0.6);
      p.box('spark', 1.95, 1.95, 0.85, 0.18, 0.12, 0.12);
    },
  },
  runner_pod_back: {
    group: 'back', name: 'Vulture back pod', note: 'Rear pod array and exhaust cans', pair: false,
    build: (p) => {
      p.box('mech_frame', 0, 1.0, -0.9, 1.5, 0.9, 0.45);
      p.box('mech_steel', 0, 1.6, -1.0, 1.2, 0.4, 0.5);
      for (const s of [-1, 1]) {
        p.cyl('mech_dark', s * 0.5, -1.15, 0.42, 1.0, 1.9, 12);
        p.cyl('mech_hazard', s * 0.5, -1.15, 0.28, 1.25, 1.55, 12);
        p.box('spark', s * 0.5, 2.0, -1.25, 0.16, 0.16, 0.16);
      }
      p.box('mech_dark', 0, 2.0, -1.0, 0.8, 0.2, 0.4);
      p.box('mech_hazard', 0, 2.2, -1.05, 0.5, 0.12, 0.3);
    },
  },
};
