/* Light runner mech parts: two legs with reverse-bent and/or extra joints,
   plus a Vulture/Buzzard-style pod body (hunched torso, shoulder weapon pods,
   rear pod array). Attacks use leg kicks. No arms.

   Pod parts come in light, medium and heavy mass tiers. One builder per pod
   group scales the hull and sets the pod count, so new tiers stay easy to add. */
function runnerPodTorso(p, k, o = {}) {
  const c = (v) => v * k;
  // lower hull
  p.box('mech_dark', 0, 0, 0, c(1.7), c(0.45), c(1.0));
  p.box('mech_frame', 0, c(0.45), 0, c(1.9), c(0.18), c(1.15));
  // mid chest, hunched forward
  p.box('mech_steel', 0, c(0.63), -0.05, c(2.0), c(0.55), c(1.25));
  p.box('mech_dark', 0, c(1.18), -0.1, c(1.75), c(0.35), c(1.05));
  // upper chest / neck
  p.box('mech_frame', 0, c(1.53), 0.05, c(1.35), c(0.3), c(0.85));
  // raised cockpit head at apex, protruding forward
  p.box('mech_light', 0, c(1.83), c(0.35), c(1.15), c(0.5), c(0.8));
  p.box('mech_dark', 0, c(1.88), c(0.72), c(0.85), c(0.32), c(0.45));
  p.box('mech_steel', 0, c(2.0), c(0.92), c(0.55), c(0.2), c(0.28));
  // visor / glass
  p.box('glass', 0, c(1.92), c(0.82), c(0.6), c(0.12), c(0.06));
  p.box('mech_hazard', 0, c(1.76), c(0.78), c(0.7), c(0.08), c(0.06));
  // side intake fins
  for (const s of [-1, 1]) {
    p.box('mech_steel', s * c(1.05), c(0.85), 0, c(0.16), c(0.7), c(1.1));
    p.box('mech_hazard', s * c(1.05), c(1.4), 0.1, c(0.18), c(0.12), c(0.7));
    p.box('mech_dark', s * c(0.95), c(1.95), -0.3, c(0.14), c(0.45), c(0.5));
    // heavy tier: side armour plates
    if (o.sidePlates) p.box('mech_frame', s * c(1.5), c(1.1), c(0.2), c(0.18), c(1.0), c(0.9));
  }
  // rear cowl
  p.box('mech_frame', 0, c(1.35), -c(0.72), c(1.5), c(0.7), c(0.28));
  p.box('mech_dark', 0, c(1.05), -c(0.85), c(1.1), c(0.4), c(0.16));
  // heavy tier: top pod hump
  if (o.topPod) p.box('mech_light', 0, c(2.55), -c(0.95), c(0.9), c(0.16), c(0.5));
}

function runnerPodShoulders(p, k, tubes, o = {}) {
  const c = (v) => v * k;
  // pod housing
  p.box('mech_frame', c(1.85), c(0.95), -0.1, c(0.75), c(0.7), c(1.35));
  p.box('mech_steel', c(1.95), c(1.65), -0.1, c(0.6), c(0.45), c(1.15));
  p.box('mech_dark', c(2.0), c(2.1), -0.1, c(0.45), c(0.25), c(0.9));
  // missile tubes front, stacked around the pod centre
  const gap = tubes > 3 ? c(0.2) : c(0.3);
  const y0 = c(1.55) - ((tubes - 1) * gap) / 2;
  for (let i = 0; i < tubes; i++) p.box('mech_hazard', c(1.95), y0 + i * gap, c(0.62), c(0.55), c(0.14), c(0.75));
  // hazard band
  p.box('mech_hazard', c(2.05), c(1.0), 0.0, c(0.12), c(0.18), c(1.2));
  // pod top cap
  p.box('mech_light', c(1.95), c(2.35), -0.1, c(0.5), c(0.14), c(0.95));
  // side strut
  p.box('mech_dark', c(2.35), c(1.4), 0.1, c(0.12), c(0.9), c(0.6));
  // heavy tier: extra side armour
  if (o.sideArmour) p.box('mech_frame', c(2.5), c(1.2), 0.0, c(0.14), c(1.1), c(1.0));
  p.box('spark', c(1.95), c(1.95), c(0.85), 0.18, 0.12, 0.12);
}

// left-side gun pod for the asymmetric shoulder loadout (negative x, pair part off)
function runnerPodGunLeft(p) {
  p.box('mech_frame', -1.85, 0.95, -0.1, 0.7, 0.62, 1.2);
  p.box('mech_steel', -1.95, 1.45, 0.1, 0.5, 0.35, 1.55);
  p.box('mech_dark', -1.95, 1.2, 0.9, 0.34, 0.26, 1.1);
  p.box('metal', -1.95, 1.2, 1.6, 0.22, 0.22, 0.95);
  p.box('mech_hazard', -1.95, 1.4, 0.75, 0.4, 0.1, 0.5);
  p.box('mech_light', -1.95, 1.66, -0.1, 0.42, 0.14, 0.9);
  p.box('spark', -1.95, 1.5, 2.12, 0.12, 0.1, 0.1);
}

function runnerPodBack(p, k, cans) {
  const c = (v) => v * k;
  p.box('mech_frame', 0, c(1.0), -c(0.9), c(1.5), c(0.9), c(0.45));
  p.box('mech_steel', 0, c(1.6), -c(1.0), c(1.2), c(0.4), c(0.5));
  const perSide = Math.max(1, cans / 2);
  for (const s of [-1, 1]) for (let j = 0; j < perSide; j++) {
    const x = s * c(0.5 + j * 0.35);
    p.cyl('mech_dark', x, -c(1.15), c(0.42), c(1.0), c(1.9), 12);
    p.cyl('mech_hazard', x, -c(1.15), c(0.28), c(1.25), c(1.55), 12);
    p.box('spark', x, c(2.0), -c(1.25), 0.16, 0.16, 0.16);
  }
  p.box('mech_dark', 0, c(2.0), -c(1.0), c(0.8), c(0.2), c(0.4));
  p.box('mech_hazard', 0, c(2.2), -c(1.05), c(0.5), c(0.12), c(0.3));
  if (cans > 4) p.box('mech_light', 0, c(2.45), -c(1.0), c(0.85), c(0.14), c(0.45));
}

// call builders stand in for named build functions so the export stays plain data
const buildTorso = (k, o) => (p) => runnerPodTorso(p, k, o);
const buildShoulders = (k, tubes, o) => (p) => runnerPodShoulders(p, k, tubes, o);
const buildBack = (k, cans) => (p) => runnerPodBack(p, k, cans);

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

  // ---- light tier: slim hull, single-tube shoulder pod, 2 exhaust cans ----
  runner_pod_torso_light: {
    group: 'torso', mass: 'light', name: 'Vulture pod torso (light)', note: 'Slim hunched body, single raised cockpit', pair: false,
    build: buildTorso(0.82),
  },
  runner_pod_shoulders_light: {
    group: 'shoulders', mass: 'light', name: 'Vulture shoulder pod (light)', note: 'Single small weapon pod per shoulder', pair: true,
    build: buildShoulders(0.82, 1),
  },
  runner_pod_back_light: {
    group: 'back', mass: 'light', name: 'Vulture back pod (light)', note: 'Small rear pod, 2 exhaust cans', pair: false,
    build: buildBack(0.82, 2),
  },

  // ---- medium tier: the base Vulture pod body ----
  runner_pod_torso: {
    group: 'torso', mass: 'medium', name: 'Vulture pod torso', note: 'Hunched angular body, raised cockpit head', pair: false,
    build: buildTorso(1.0),
  },
  runner_pod_shoulders: {
    group: 'shoulders', mass: 'medium', name: 'Vulture shoulder pods', note: 'Blocky weapon pods on each shoulder, 3 missile tubes', pair: true,
    build: buildShoulders(1.0, 3),
  },
  runner_pod_shoulders_asym: {
    group: 'shoulders', mass: 'medium', name: 'Vulture shoulder pods (asymmetric)', note: 'Rocket pod on the right, gun pod on the left', pair: false,
    build: (p) => { runnerPodShoulders(p, 1.0, 3); runnerPodGunLeft(p); },
  },
  runner_pod_back: {
    group: 'back', mass: 'medium', name: 'Vulture back pod', note: 'Rear pod array, 4 exhaust cans', pair: false,
    build: buildBack(1.0, 4),
  },

  // ---- heavy tier: bulky hull, 5-tube shoulder pods, 6 exhaust cans ----
  runner_pod_torso_heavy: {
    group: 'torso', mass: 'heavy', name: 'Vulture pod torso (heavy)', note: 'Bulky hunched body, side plates, top pod', pair: false,
    build: buildTorso(1.18, { sidePlates: true, topPod: true }),
  },
  runner_pod_shoulders_heavy: {
    group: 'shoulders', mass: 'heavy', name: 'Vulture shoulder pod (heavy)', note: 'Large weapon pods, 5 missile tubes, side armour', pair: true,
    build: buildShoulders(1.18, 5, { sideArmour: true }),
  },
  runner_pod_back_heavy: {
    group: 'back', mass: 'heavy', name: 'Vulture back pod (heavy)', note: 'Big rear pod array, 6 exhaust cans', pair: false,
    build: buildBack(1.18, 6),
  },
};
