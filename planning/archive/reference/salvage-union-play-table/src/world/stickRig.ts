// Stick-figure rig and pose table for the humanoid figures (pilots on foot)
// that stand on the 3D battlefield. The mechs stay full 3D walkers.
//
// Proportions, angle convention, joint solver and poses are ported from
// Stickman Shorts (github.com/himanshuxoox/stickman-shorts: stick/rig.py and
// the POSES table in stick/fight.py), cut down to the poses the battlefield
// uses. Kept free of React and the DOM.
//
// Angles are degrees in screen space with y growing down:
//   0 = limb points straight down, 90 = right, -90 = left, 180 = up.
// Arms and legs use a1 = upper limb absolute angle, a2 = lower limb angle
// relative to the upper limb. "t" leans the torso, "h" tilts the head.

const L_TORSO = 230;
const L_NECK = 18;
export const R_HEAD = 54;
const L_UPPER = 120;
const L_FORE = 112;
const L_THIGH = 145;
const L_SHIN = 140;

/** Distance from the ground to the hip for an upright figure at scale 1. */
const HIP = L_THIGH + L_SHIN - 6;

export type Direction = 1 | -1;

export interface Pose {
  t: number;
  h: number;
  la1: number;
  la2: number;
  ra1: number;
  ra2: number;
  ll1: number;
  ll2: number;
  rl1: number;
  rl2: number;
  y: number;
}

const P = (kw: Partial<Pose> = {}): Pose => ({
  t: 0,
  h: 0,
  la1: -10,
  la2: -4,
  ra1: 10,
  ra2: 4,
  ll1: -7,
  ll2: 0,
  rl1: 7,
  rl2: 0,
  y: 0,
  ...kw,
});

export const POSES = {
  /** Guard stance: the resting pose an idle figure breathes around. */
  stance: P({ t: 8, h: -4, la1: 30, la2: 125, ra1: 55, ra2: 105, ll1: -24, ll2: 14, rl1: 24, rl2: -8, y: 14 }),
  /** Braced, weapon up, for the moment a shot leaves. */
  fire: P({ t: 14, h: -6, la1: 88, la2: 2, ra1: 92, ra2: -2, ll1: -38, ll2: 20, rl1: 30, rl2: -12, y: 26 }),
  /** Knocked back by a hit. */
  hurt: P({ t: -26, h: -24, la1: -70, la2: -40, ra1: -30, ra2: -30, ll1: -20, ll2: 10, rl1: 30, rl2: -30, y: 10 }),
  /** Down on the ground, drawn flat by rotating the rig a quarter turn. */
  down: P({ t: 0, h: 10, la1: -160, la2: -10, ra1: 160, ra2: 10, ll1: -6, ll2: 0, rl1: 6, rl2: 0, y: 0 }),
  /** Reactor down: the frame sags on bent knees. */
  slump: P({ t: 18, h: 22, la1: -8, la2: -4, ra1: 8, ra2: 4, ll1: -34, ll2: 62, rl1: 34, rl2: -62, y: 52 }),
};

/** Mirrors a pose left to right, for a figure facing the other way. */
export function mirror(p: Pose): Pose {
  return {
    t: -p.t,
    h: -p.h,
    la1: -p.ra1,
    la2: -p.ra2,
    ra1: -p.la1,
    ra2: -p.la2,
    ll1: -p.rl1,
    ll2: -p.rl2,
    rl1: -p.ll1,
    rl2: -p.ll2,
    y: p.y,
  };
}

/** Guard stance with breathing, so an idle figure never freezes. */
export function idlePose(t: number): Pose {
  const p = { ...POSES.stance };
  p.y += 4.5 * Math.sin(t * Math.PI * 2 * 1.3);
  p.t += 1.4 * Math.sin(t * Math.PI * 2 * 0.62 + 0.5);
  p.ra2 += 2.4 * Math.sin(t * Math.PI * 2 * 0.9);
  p.la2 -= 2.4 * Math.sin(t * Math.PI * 2 * 0.9 + 0.6);
  return p;
}

export interface Joints {
  hip: [number, number];
  sh: [number, number];
  head: [number, number];
  l_elbow: [number, number];
  l_hand: [number, number];
  r_elbow: [number, number];
  r_hand: [number, number];
  l_knee: [number, number];
  l_foot: [number, number];
  r_knee: [number, number];
  r_foot: [number, number];
}

type Vec = [number, number];

function limb(angle: number, length: number, up = false): Vec {
  const r = (angle * Math.PI) / 180;
  return [length * Math.sin(r), (up ? -1 : 1) * length * Math.cos(r)];
}

/** Forward kinematics: every joint for `pose`, with the feet near `ground`. */
export function joints(p: Pose, x: number, ground: number, s: number): Joints {
  const hip: Vec = [x, ground - HIP * s + p.y * s];
  const [tdx, tdy] = limb(p.t, L_TORSO * s, true);
  const sh: Vec = [hip[0] + tdx, hip[1] + tdy];
  const [hx, hy] = limb(p.t + p.h, (L_NECK + R_HEAD) * s, true);
  const head: Vec = [sh[0] + hx, sh[1] + hy];

  const arm = (side: 'l' | 'r') => {
    const a1 = side === 'l' ? p.la1 : p.ra1;
    const a2 = side === 'l' ? p.la2 : p.ra2;
    const [ex, ey] = limb(a1, L_UPPER * s);
    const elbow: Vec = [sh[0] + ex, sh[1] + ey];
    const [fx, fy] = limb(a1 + a2, L_FORE * s);
    return { elbow, hand: [elbow[0] + fx, elbow[1] + fy] as Vec };
  };
  const leg = (side: 'l' | 'r') => {
    const b1 = side === 'l' ? p.ll1 : p.rl1;
    const b2 = side === 'l' ? p.ll2 : p.rl2;
    const [kx, ky] = limb(b1, L_THIGH * s);
    const knee: Vec = [hip[0] + kx, hip[1] + ky];
    const [sx, sy] = limb(b1 + b2, L_SHIN * s);
    return { knee, foot: [knee[0] + sx, knee[1] + sy] as Vec };
  };

  const la = arm('l');
  const ra = arm('r');
  const ll = leg('l');
  const rl = leg('r');

  return {
    hip,
    sh,
    head,
    l_elbow: la.elbow,
    l_hand: la.hand,
    r_elbow: ra.elbow,
    r_hand: ra.hand,
    l_knee: ll.knee,
    l_foot: ll.foot,
    r_knee: rl.knee,
    r_foot: rl.foot,
  };
}
