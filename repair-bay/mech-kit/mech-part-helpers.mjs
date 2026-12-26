/* Builders shared by several mech part sets.
   Pure data helpers: they only write boxes and cylinders into a PartBuilder. */

// Biped legs for the core, light/medium, heavy and humanoid sets.
// Options: stance, bulk, main, joint, accent, and the add-ons
// toeCap, pistons, vents, kneePlate, skirt.
export function bipedLegs(p, o) {
  const b = o.bulk, st = o.stance;
  const main = o.main || 'mech_steel', dark = 'mech_dark', joint = o.joint || 'mech_frame', accent = o.accent || 'mech_hazard';
  for (const s of [-1, 1]) {
    const lx = s * st;
    // foot: sole, toe plate, heel, stripe
    p.box(dark, lx, 0, 0.22, 1.3 * b, 0.32, 2.0 * b);
    p.box(main, lx, 0, 1.02 * b, 1.15 * b, 0.16, 0.55);
    p.box(dark, lx, 0, -0.85 * b, 1.05 * b, 0.3, 0.5);
    p.box(accent, lx, 0.32, 0.62 * b, 0.5 * b, 0.1, 0.3);
    if (o.toeCap) p.box(joint, lx, 0.16, 1.28 * b, 1.0 * b, 0.22, 0.24);
    // ankle, shin, knee, thigh
    p.box(joint, lx, 0.32, 0.02, 0.82 * b, 1.0, 0.95);
    p.box(main, lx, 0.9, 0.04, 0.9 * b, 0.55, 1.0);
    p.box(accent, lx, 1.45, 0.05, 0.8 * b, 0.24, 0.92);
    p.box(joint, lx, 1.69, -0.03, 0.72 * b, 0.2, 0.86);
    p.box(main, lx, 1.89, -0.04, 0.98 * b, 1.04, 1.05);
    p.box(dark, lx, 2.6, 0.04, 0.7 * b, 0.42, 0.86);
    if (o.pistons) p.cyl('metal', lx, -0.62 * b, 0.1, 0.45, 1.5, 10);
    if (o.vents) for (const k of [-0.2, 0.05, 0.3]) p.box(accent, lx, 0.98 + k, -0.52 * b, 0.42 * b, 0.1, 0.08);
    if (o.kneePlate) p.box(main, lx, 1.75, 0.52 * b, 0.86 * b, 0.62, 0.14);
    if (o.skirt) p.box(main, lx * 1.28, 2.0, 0.02, 0.3 * b, 0.95, 1.2);
  }
  // waist bar and mount collar
  p.box(main, 0, 2.98, 0.18, 2.1 * b, 0.3, 0.7);
  p.box(dark, 0, 3.0, -0.45, 1.8 * b, 0.28, 0.55);
  p.box(joint, 0, 3.08, 0, 2.25 * b, 0.22, 1.25);
}

// Stacked-slab disc: plane 'z' faces forward (saw blades), plane 'x' faces the side (shields).
export function disc(p, o) {
  const bars = o.bars ?? 11, { x, cy, r, mat } = o, mat2 = o.mat2 ?? mat, th = o.th ?? 0.16;
  for (let i = 0; i < bars; i++) {
    const t = ((i + 0.5) / bars) * 2 - 1, w = 2 * r * Math.sqrt(Math.max(0.05, 1 - t * t));
    const by = cy + t * r - r / bars, h = (2 * r / bars) * 1.05, m = i % 2 ? mat2 : mat;
    if (o.plane === 'x') p.box(m, x, by, o.z ?? 0, th, h, w);
    else p.box(m, x, by, o.z, w, h, th);
  }
}
