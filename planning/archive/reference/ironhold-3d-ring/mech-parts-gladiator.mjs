/* Gladiator arsenal: arena fighting weapons for the mech component kit.
   Pure data like mech-components.mjs: box and cylinder lists only.
   Frames follow the kit: torso frame (origin at the hip seam, +y up, +z front).
   Arms are pair parts on the right side (+x), hand weapons are single parts on the
   right side, shields use side -1. */

import { disc } from './mech-part-helpers.mjs';

// ---------------------------------------------------------------- arms ---
function glFistArm(p, lvl) {
  const x = 1.95, b = 1.0 + 0.07 * (lvl - 1);
  const main = lvl === 1 ? 'mech_steel' : 'mech_frame', acc = lvl === 1 ? 'mech_hazard' : 'mech_red';
  p.box('mech_frame', x, 1.55, 0, 0.82 * b, 0.7 * b, 0.86 * b);            // shoulder joint
  p.box('mech_dark', x + 0.42 * b, 1.62, 0, 0.16, 0.42 * b, 0.52 * b);
  p.box(main, x, 0.84, 0.02, 0.68 * b, 0.84, 0.74 * b);                    // upper arm
  p.box('mech_frame', x, 0.46, 0.02, 0.58 * b, 0.38, 0.62 * b);            // elbow
  p.box(main, x, -0.22, 0.04, 0.84 * b, 0.8, 0.86 * b);                    // forearm
  p.box('mech_dark', x, -0.26, 0.04, 0.88 * b, 0.16, 0.9 * b);
  p.box('mech_dark', x, -1.38, 0.1, 1.02 * b, 1.1, 1.12);                  // enforced fist block
  p.box('mech_steel', x, -1.28, 0.52, 1.1 * b, 0.88, 0.56);                // knuckle plate
  p.box(acc, x, -1.12, 0.82, 0.92 * b, 0.2, 0.12);                         // knuckle band
  p.box('mech_dark', x - 0.56 * b, -1.12, 0.34, 0.24, 0.62, 0.52);         // thumb
  p.box(acc, x, -1.38, -0.44, 0.8 * b, 0.2, 0.1);                          // rear stripe
  p.box('mech_dark', x, -1.52, 0.12, 0.86 * b, 0.14, 0.9);                 // lower seam
  if (lvl >= 2) {
    for (const dx of [-0.36, 0.36]) p.box('metal', x + dx * b, -1.12, 0.84, 0.24, 0.38, 0.34);  // knuckle spikes
    p.box('metal', x, -1.12, 0.86, 0.26, 0.34, 0.3);
    p.box('mech_light', x, 0.86, 0.42, 0.72 * b, 0.36, 0.12);
  }
  if (lvl >= 3) {
    p.cyl('metal', x + 0.36 * b, -0.5, 0.11, -1.3, 0.42, 10);              // ram pistons
    p.cyl('metal', x - 0.36 * b, -0.5, 0.11, -1.3, 0.42, 10);
    p.box('mech_red', x, -0.68, 0.44, 0.86 * b, 0.2, 0.2);
    p.box('screen', x, 0.62, 0.44, 0.22, 0.1, 0.22);
    p.box('mech_hazard', x, -1.38, 0.84, 1.0 * b, 0.12, 0.1);
  }
}

function glArmBlade(p, lvl) {
  const x = 1.95, len = 2.0 + 0.45 * (lvl - 1);
  p.box('mech_frame', x, 1.55, 0, 0.78, 0.66, 0.82);
  p.box('mech_dark', x + 0.4, 1.62, 0, 0.16, 0.4, 0.5);
  p.box('mech_steel', x, 0.84, 0.02, 0.64, 0.84, 0.72);
  p.box('mech_frame', x, 0.46, 0.02, 0.54, 0.36, 0.6);
  p.box('mech_steel', x, -0.3, 0.04, 0.76, 0.82, 0.8);
  p.box('mech_dark', x, -0.34, 0.04, 0.8, 0.16, 0.84);
  p.box('mech_frame', x, -0.76, 0.06, 0.56, 0.44, 0.62);                  // fist
  p.box('mech_dark', x, -0.62, 0.5, 0.32, 0.56, 0.5);                     // blade mount
  p.box('mech_light', x, -0.58, 0.72 + len / 2, 0.14, 0.5, len);          // blade
  p.box('metal', x, -0.56, 0.72 + len + 0.16, 0.1, 0.32, 0.34);           // tip
  p.box('mech_hazard', x, -0.66, 0.9 + len * 0.3, 0.16, 0.1, len * 0.4);  // edge glow band
  if (lvl >= 2) {
    p.box('mech_red', x, -0.32, 0.76, 0.36, 0.24, 0.3);
    p.box('mech_steel', x, -0.66, 0.35, 0.6, 0.5, 0.3);                   // knuckle guard
    p.box('mech_light', x, -0.72, 0.98 + len * 0.62, 0.1, 0.24, len * 0.34); // second edge
    p.box('screen', x, 0.5, 0.44, 0.2, 0.1, 0.2);
  }
}

// ------------------------------------------------------------- flamers ---
function glFlamer(p, lvl) {
  const x = 1.7, y = -1.72, L = 0.86 + 0.12 * (lvl - 1), fz = 0.72 + L / 2;
  p.box('mech_dark', x, y, 0.72, 0.5, 0.5, L);                             // body
  p.box('mech_frame', x, y - 0.5, 0.46, 0.22, 0.5, 0.3);                   // grip
  p.box('mech_hazard', x, y - 0.08, 0.72, 0.54, 0.14, L * 0.7);
  p.box('mech_steel', x, y + 0.04, 0.72 - L / 2 - 0.14, 0.36, 0.42, 0.28); // rear block
  p.box('metal', x, -1.5, fz + 0.34, 0.26, 0.26, 0.68);                    // nozzle tube
  p.box('mech_steel', x, -1.6, fz + 0.76, 0.46, 0.46, 0.2);                // flame mouth
  p.box('spark', x, -1.48, fz + 0.92, 0.2, 0.2, 0.12);                     // pilot flame
  p.cyl('mech_red', x, 0.42, 0.24, y + 0.5, y + 1.08, 12);                 // top fuel tank
  if (lvl >= 2) {
    for (const dz of [-0.2, 0.2]) p.cyl('mech_hazard', x - 0.36, 0.66 + dz, 0.19, y + 0.1, y + 0.76, 12);  // side tanks
    p.box('screen', x, y + 0.5, 0.92, 0.2, 0.1, 0.24);                     // gauge
  }
  if (lvl >= 3) {
    p.box('mech_light', x, y + 0.5, 0.72, 0.36, 0.16, L * 0.8);
    p.box('mech_red', x, y - 0.06, 0.72, 0.52, 0.12, L * 0.8);
    p.box('metal_dark', x, -1.3, fz + 0.5, 0.34, 0.08, 0.5);
    p.box('spark', x, -1.22, fz + 0.76, 0.14, 0.12, 0.14);
  }
}

function glHeavyFlamer(p) {
  const x = 1.7, y = -1.82;
  p.box('mech_dark', x, y, 0.8, 0.62, 0.62, 1.15);
  p.box('mech_frame', x, y - 0.56, 0.5, 0.24, 0.56, 0.32);
  p.box('mech_steel', x, y + 0.04, 0.8 - 0.72, 0.44, 0.5, 0.32);
  p.box('metal', x, -1.56, 1.75, 0.34, 0.34, 0.9);
  p.box('mech_steel', x, -1.68, 2.3, 0.62, 0.62, 0.24);                    // wide flame mouth
  p.box('mech_hazard', x, -1.84, 2.24, 0.7, 0.14, 0.14);
  p.box('spark', x, -1.56, 2.5, 0.28, 0.26, 0.16);
  p.cyl('mech_red', x, 0.46, 0.28, y + 0.62, y + 1.32, 14);                // belly tank
  p.cyl('mech_hazard', x, 0.46, 0.29, y + 0.86, y + 0.98, 14);
  p.box('screen', x, y + 0.62, 0.95, 0.22, 0.1, 0.26);
  p.box('metal_dark', x, y - 0.04, 1.0, 0.1, 0.12, 0.8);                   // hose
  p.box('mech_hazard', x, y - 0.08, 0.8, 0.66, 0.14, 0.8);
}

// ------------------------------------------------------- melee weapons ---
function glSword(p, lvl) {
  const x = 1.76, len = lvl === 1 ? 2.0 : 3.0, bh = lvl === 1 ? 0.62 : 0.82;
  p.box('mech_dark', x, -1.52, 0.74, 0.3, 0.32, 0.6);                      // grip
  p.box('mech_hazard', x, -1.62, 1.04, lvl === 1 ? 0.82 : 1.08, 0.2, 0.18); // cross guard
  p.box('mech_light', x, -1.52, 1.16 + len / 2, 0.12, bh, len);            // blade
  p.box('mech_hazard', x, -1.52 + bh * 0.36, 1.16 + len / 2, 0.15, 0.14, len * 0.72);
  p.box('metal', x, -1.52 + bh * 0.2, 1.16 + len + 0.12, 0.1, bh * 0.62, 0.3); // tip
  if (lvl >= 2) {
    p.box('mech_red', x, -1.56, 0.4, 0.34, 0.34, 0.3);                     // pommel weight
    p.box('mech_steel', x, -1.46, 1.5, 0.2, 0.42, 0.36);
    p.box('screen', x, -1.2, 0.74, 0.2, 0.1, 0.22);
  }
}

function glTrident(p) {
  const x = 1.78, y = -1.44;
  p.box('metal_dark', x, y, 2.3, 0.2, 0.2, 3.6);                            // shaft
  p.box('mech_frame', x, y - 0.1, 0.62, 0.3, 0.4, 0.34);                   // grip block
  p.box('mech_hazard', x, y - 0.12, 1.12, 0.44, 0.4, 0.2);                 // guard
  p.box('mech_hazard', x, y - 0.08, 4.0, 1.1, 0.16, 0.2);                  // fork bar
  for (const dx of [-0.5, 0, 0.5]) {
    const long = dx === 0 ? 1.7 : 1.4;
    p.box('metal', x + dx, y, 4.0 + long / 2, 0.14, 0.16, long);
    p.box('mech_light', x + dx, y + 0.04, 4.0 + long + 0.1, 0.12, 0.1, 0.34);
  }
  p.box('mech_red', x, y - 0.06, 3.84, 0.5, 0.26, 0.2);
  p.box('screen', x, y + 0.2, 3.6, 0.2, 0.1, 0.2);
}

function glMaul(p, lvl) {
  const x = 1.86, y = -1.3;
  p.box('metal_dark', x, y, 1.7, 0.3, 0.3, 2.6);                            // haft
  p.box('mech_frame', x, y - 0.1, 0.56, 0.34, 0.44, 0.3);
  if (lvl === 1) {
    p.box('mech_hazard', x, -1.68, 3.0, 0.95, 1.0, 0.9);                   // studded head
    p.box('mech_dark', x, -1.28, 3.0, 1.0, 0.2, 0.96);                     // dark belt
    for (const s of [-1, 1]) for (const dz of [-0.32, 0, 0.32]) p.box('metal', x + s * 0.54, -1.5, 3.0 + dz, 0.16, 0.26, 0.2);
    for (const dz of [-0.52, 0.52]) p.box('metal', x, -1.42, 3.0 + dz, 0.22, 0.24, 0.16);
    p.box('metal', x, -0.72, 3.0, 0.24, 0.2, 0.24);
  } else {
    p.box('mech_steel', x, -1.92, 3.0, 1.0, 1.34, 1.0);                    // piledriver head
    p.box('mech_hazard', x, -1.2, 3.0, 1.08, 0.16, 1.08);
    p.box('mech_red', x, -2.12, 3.0, 1.1, 0.2, 1.1);
    p.box('mech_dark', x, -1.56, 3.56, 0.6, 0.6, 0.14);
    p.box('metal', x, -1.36, 3.7, 0.4, 0.4, 0.24);
    p.cyl('metal', x + 0.02, 2.28, 0.1, -1.0, -0.3, 10);                   // back piston
    p.box('screen', x, -0.9, 2.3, 0.2, 0.1, 0.24);
  }
}

function glFlail(p, lvl) {
  const x = 1.84, y0 = -1.32;
  p.box('metal_dark', x, y0 - 0.15, 1.55, 0.26, 0.26, 2.3);                // shaft
  p.box('mech_frame', x, y0 - 0.24, 0.56, 0.34, 0.42, 0.3);
  p.box('mech_hazard', x, y0 - 0.2, 2.52, 0.52, 0.16, 0.2);
  const balls = lvl === 2 ? [-0.44, 0.44] : [0];
  balls.forEach((dx, i) => {
    const bz = 3.15, by = y0 - 1.05;
    for (let k = 1; k <= 4; k++) p.box('metal', x + dx * k / 4, y0 - 0.3 - k * 0.11, 2.62 + k * 0.11, 0.1, 0.1, 0.16);
    p.box('mech_dark', x + dx, by - 0.34, bz, 0.6, 0.68, 0.6);             // ball core
    p.box('metal_dark', x + dx, by - 0.48, bz, 0.72, 0.44, 0.72);          // ball band
    for (const [sx, sz] of [[-1, 0], [1, 0], [0, -1], [0, 1], [-1, -1], [1, 1], [-1, 1], [1, -1]]) {
      p.box('metal', x + dx + sx * 0.42, by - 0.16, bz + sz * 0.42, 0.14, 0.14, 0.14);
    }
    p.box('metal', x + dx, by - 0.5, bz, 0.18, 0.16, 0.18);
    if (i === 0 && lvl === 2) p.box('mech_red', x + dx, by - 0.06, bz, 0.3, 0.2, 0.3);
  });
}

function glChainBlade(p) {
  const x = 1.78;
  p.box('mech_dark', x, -1.72, 0.74, 0.44, 0.48, 0.85);                    // motor body
  p.box('mech_frame', x, -2.1, 0.46, 0.22, 0.42, 0.3);
  p.box('mech_hazard', x, -1.8, 0.74, 0.48, 0.12, 0.6);
  p.box('screen', x, -1.24, 0.74, 0.2, 0.08, 0.24);
  p.box('mech_steel', x, -1.56, 1.75, 0.16, 0.42, 1.9);                    // blade bar
  for (let i = 0; i < 9; i++) p.box(i % 2 ? 'metal' : 'mech_light', x, -1.14, 0.94 + i * 0.2, 0.12, 0.16, 0.16);
  p.box('mech_red', x, -1.42, 2.68, 0.2, 0.18, 0.24);                      // nose roller
}

function glShockProd(p, lvl) {
  const x = 1.74, y = -1.6;
  p.box('mech_dark', x, y, 0.64, 0.34, 0.36, lvl === 1 ? 0.7 : 1.0);       // grip body
  p.box('mech_frame', x, y - 0.42, 0.5, 0.2, 0.44, 0.26);
  if (lvl === 1) {
    p.box('metal', x, y + 0.02, 1.35, 0.14, 0.18, 1.0);
    p.box('spark', x, y + 0.02, 1.88, 0.18, 0.18, 0.14);
    p.box('mech_hazard', x, y - 0.04, 0.9, 0.4, 0.12, 0.16);
  } else {
    p.box('metal_dark', x, y + 0.02, 1.7, 0.18, 0.2, 1.8);                 // shaft
    p.box('mech_hazard', x, y - 0.04, 2.62, 0.8, 0.18, 0.18);              // fork bar
    for (const s of [-1, 1]) {
      p.box('metal', x + s * 0.34, y + 0.02, 3.4, 0.14, 0.16, 1.48);
      p.box('mech_light', x + s * 0.34, y + 0.06, 4.14, 0.12, 0.1, 0.2);
    }
    p.box('spark', x, y + 0.04, 4.05, 0.7, 0.08, 0.12);                    // arc between the prongs
    for (const z of [1.2, 1.6]) p.box('screen', x, y + 0.06, z, 0.22, 0.12, 0.14);
  }
}

function glPlasmaCutter(p) {
  const x = 1.76;
  p.box('mech_dark', x, -1.64, 0.74, 0.42, 0.44, 0.86);
  p.box('mech_frame', x, -2.0, 0.46, 0.22, 0.4, 0.3);
  p.box('mech_hazard', x, -1.7, 0.74, 0.46, 0.14, 0.56);
  p.box('screen', x, -1.2, 0.74, 0.26, 0.14, 0.4);
  p.box('metal_dark', x, -1.66, 0.8, 0.5, 0.08, 0.9);
  p.box('glass', x, -1.52, 1.65, 0.08, 0.42, 1.3);                         // hot blade halo
  p.box('spark', x, -1.46, 1.55, 0.12, 0.3, 1.1);                          // hot blade
  p.box('spark', x, -1.44, 2.36, 0.1, 0.12, 0.32);
}

function glDrillLance(p) {
  const x = 1.8, y = -1.34;
  p.box('metal_dark', x, y, 1.9, 0.24, 0.24, 2.9);                         // pole
  p.box('mech_frame', x, y - 0.1, 0.6, 0.34, 0.44, 0.3);
  p.box('mech_hazard', x, y - 0.08, 3.1, 0.5, 0.36, 0.22);
  p.box('mech_steel', x, -1.62, 3.45, 0.62, 0.62, 0.4);                    // drill housing
  p.box('screen', x, -1.1, 3.12, 0.2, 0.1, 0.24);
  const steps = [[0.56, 0.5], [0.44, 0.42], [0.34, 0.36], [0.24, 0.3], [0.15, 0.26]];
  let z = 3.65;
  for (const [w, d] of steps) {
    p.box('metal', x, -1.62 + (0.62 - w) / 2, z + d / 2, w, w, d);         // cone drill
    z += d;
  }
  p.box('spark', x, -1.42, z + 0.08, 0.1, 0.1, 0.18);
}

function glHookBlade(p) {
  const x = 1.76, y = -1.56;
  p.box('mech_dark', x, -1.62, 0.72, 0.4, 0.42, 0.8);
  p.box('mech_frame', x, -2.0, 0.44, 0.22, 0.4, 0.3);
  p.box('mech_hazard', x, -1.66, 1.16, 0.4, 0.14, 0.2);
  p.box('mech_red', x, -1.68, 1.34, 0.44, 0.12, 0.2);
  p.box('metal', x, y, 2.0, 0.16, 0.34, 1.7);                              // blade shaft
  p.box('metal', x + 0.14, y, 2.92, 0.16, 0.3, 0.42, 0.45);               // bend starts
  p.box('metal', x + 0.5, y, 3.2, 0.16, 0.3, 0.56, 0.95);
  p.box('metal', x + 0.96, y, 3.16, 0.16, 0.3, 0.56, 1.5);
  p.box('mech_light', x + 1.3, y + 0.04, 2.84, 0.14, 0.22, 0.5, 1.95);    // hook tip
}

function glNetCaster(p) {
  const x = 1.72, y = -1.68;
  p.box('mech_dark', x, y, 0.72, 0.56, 0.56, 0.9);
  p.box('mech_frame', x, y - 0.5, 0.44, 0.24, 0.5, 0.32);
  p.box('mech_hazard', x, y - 0.06, 0.72, 0.6, 0.14, 0.5);
  p.box('mech_steel', x, y - 0.04, 1.24, 0.72, 0.72, 0.22);                // wide mouth
  p.box('mech_dark', x, y + 0.04, 1.38, 0.5, 0.5, 0.1);
  for (const dx of [-0.16, 0.16]) for (const dy of [0.12, 0.44]) p.box('metal_dark', x + dx, y + 0.04 + dy, 1.44, 0.24, 0.24, 0.08);
  p.cyl('mech_hazard', x - 0.28, 0.6, 0.16, y + 0.56, y + 1.1, 12);        // net canister
  p.box('screen', x, y + 0.56, 0.44, 0.2, 0.1, 0.24);
  p.box('mech_red', x, y + 0.68, 1.24, 0.6, 0.1, 0.16);
}

function glHarpoon(p) {
  const x = 1.72, y = -1.66;
  p.box('mech_dark', x, y, 0.74, 0.44, 0.46, 1.0);
  p.box('mech_frame', x, y - 0.46, 0.46, 0.22, 0.46, 0.3);
  p.box('mech_steel', x, y - 0.06, 1.24, 0.5, 0.5, 0.14);
  p.box('metal', x, y + 0.06, 1.7, 0.18, 0.18, 1.1);                       // barrel
  p.box('metal_dark', x, y + 0.06, 2.62, 0.12, 0.12, 0.9);                 // harpoon shaft
  p.box('mech_light', x, y - 0.02, 3.16, 0.1, 0.28, 0.36);                 // broad tip
  for (const s of [-1, 1]) p.box('metal', x + s * 0.16, y - 0.02, 2.86, 0.12, 0.2, 0.34, s * 0.5);  // barbs
  p.cyl('mech_hazard', x - 0.32, 0.62, 0.2, y + 0.06, y + 0.5, 12);        // cable spool
  p.box('screen', x, y + 0.46, 0.5, 0.2, 0.1, 0.24);
}

function glScattergun(p, lvl) {
  const x = 1.7, y = -1.66, L = 0.9 + 0.14 * (lvl - 1), fz = 0.74 + L / 2;
  p.box('mech_dark', x, y, 0.74, 0.5, 0.5, L);
  p.box('mech_frame', x, y - 0.5, 0.5, 0.24, 0.5, 0.32);
  p.box('mech_steel', x, y + 0.04, 0.74 - L / 2 - 0.14, 0.4, 0.42, 0.3);
  if (lvl === 1) {
    p.box('metal', x, y + 0.06, fz + 0.46, 0.3, 0.3, 0.95);
    p.box('mech_hazard', x, y - 0.04, fz + 0.92, 0.4, 0.4, 0.2);
  } else {
    for (const s of [-1, 1]) {
      p.box('metal', x + s * 0.16, y + 0.06, fz + 0.5, 0.26, 0.26, 1.05);
      p.box('mech_hazard', x + s * 0.16, y - 0.04, fz + 1.02, 0.34, 0.34, 0.2);
    }
    p.box('mech_dark', x, y + 0.5, 0.74, 0.22, 0.16, L * 0.8);
    p.box('screen', x, y + 0.66, 0.52, 0.2, 0.1, 0.22);
  }
  p.box('mech_hazard', x, y - 0.08, 0.74, 0.54, 0.14, L * 0.6);
}

function glBoltThrower(p) {
  const x = 1.74, y = -1.58;
  p.box('mech_dark', x, y, 0.8, 0.36, 0.4, 1.9);                           // stock
  p.box('mech_frame', x, y - 0.42, 0.44, 0.22, 0.42, 0.3);
  p.box('mech_steel', x, y + 0.08, 1.55, 0.3, 0.44, 0.24);                 // bolt head block
  for (const s of [-1, 1]) {
    p.box('metal', x + s * 0.6, y + 0.1, 1.7, 0.96, 0.14, 0.2, s * 0.28);  // bow arms
    p.box('mech_hazard', x + s * 1.06, y + 0.04, 1.86, 0.2, 0.2, 0.24);
  }
  p.box('metal_dark', x, y + 0.36, 1.6, 0.1, 0.1, 1.6);                    // bolt rail
  p.box('mech_light', x, y + 0.46, 2.44, 0.14, 0.18, 0.3);                 // bolt tip
  p.box('screen', x, y + 0.4, 0.6, 0.2, 0.08, 0.28);
  p.box('mech_hazard', x, y - 0.04, 0.74, 0.4, 0.12, 0.7);
}

// buzz saws of four sizes: small, medium, large and huge
function glBuzzSaw(p, lvl) {
  const x = 1.7, r = [0.42, 0.62, 0.86, 1.12][lvl - 1];
  const y = -1.62 - (r - 0.42) * 0.4, cy = y + 0.56, zc = 0.9 + r;
  p.box('mech_dark', x, y, 0.66, 0.54, 0.58, 0.9);                        // motor
  p.box('mech_frame', x, y - 0.48, 0.46, 0.24, 0.48, 0.3);                // grip
  p.box('mech_hazard', x, y + 0.08, 0.44, 0.52, 0.34, 0.2);
  p.box('metal', x, cy - 0.12, (1.11 + zc) / 2, 0.24, 0.24, zc - 1.11);   // drive shaft
  if (lvl >= 2) { p.box('mech_steel', x, y + 0.58, 0.66, 0.46, 0.2, 0.66); p.box('screen', x, y + 0.78, 0.52, 0.22, 0.08, 0.22); }
  if (lvl >= 3) for (const s of [-1, 1]) p.box('mech_light', x + s * 0.32, y + 0.04, 0.7, 0.1, 0.9, 0.6);  // guard plates
  if (lvl >= 4) {
    p.box('mech_red', x, y - 0.08, 0.66, 0.58, 0.14, 0.8);
    for (const s of [-1, 1]) {
      p.cyl('metal_dark', x + s * 0.24, 0.45, 0.07, y + 0.58, y + 1.06, 10); // motor stacks
      p.box('spark', x + s * 0.24, y + 1.06, 0.45, 0.12, 0.08, 0.12);
    }
  }
  p.spin(x, cy, zc);
  disc(p, { x, cy, r, z: zc, mat: 'mech_steel', mat2: 'metal', th: 0.12 });
  const hw = 0.34 + 0.06 * lvl, hh = 0.28 + 0.05 * lvl;
  p.box('mech_hazard', x, cy - hh / 2, zc, hw, hh, 0.16);                // hub
  p.box('mech_dark', x, cy - 0.05, zc + 0.08, 0.14, 0.1, 0.08);
  p.unspin();
}

function glFirebomb(p) {
  const x = 1.72, y = -1.7;
  p.box('mech_dark', x, y, 0.72, 0.62, 0.62, 0.95);                        // fat body
  p.box('mech_frame', x, y - 0.5, 0.46, 0.24, 0.5, 0.32);
  p.box('mech_hazard', x, y - 0.06, 0.72, 0.66, 0.14, 0.6);
  p.box('metal', x, y + 0.06, 1.42, 0.5, 0.5, 0.5);                        // short fat tube
  p.box('mech_hazard', x, y - 0.02, 1.66, 0.62, 0.62, 0.16);
  p.box('mech_red', x, y + 0.1, 1.78, 0.4, 0.4, 0.12);                     // lit pot
  p.box('spark', x, y + 0.22, 1.9, 0.18, 0.18, 0.12);
  p.box('mech_steel', x, y + 0.62, 0.72, 0.5, 0.16, 0.7);
  for (const dz of [-0.16, 0.16]) p.cyl('mech_red', x - 0.3, 0.62 + dz, 0.15, y + 0.62, y + 1.0, 12);
  p.box('screen', x, y + 0.78, 0.72, 0.2, 0.1, 0.24);
}

// --------------------------------------------------- shoulder weapons ---
// rear mount and bracket that carry a shoulder pod
function podMount(p, cx, cy, cz, cw, ch, len) {
  p.box('mech_dark', cx, cy - ch * 0.4, cz - len / 2 - 0.12, cw * 0.7, ch * 0.62, 0.24);
  p.box('mech_steel', cx, 1.7, cz - 0.1, cw * 0.66, 0.8, 0.9);
  p.box('mech_dark', cx, 1.5, cz - 0.1, cw * 0.5, 0.3, 1.0);
}

function glRocketPod(p, lvl) {
  const cx = 2.4, cy = 2.45, cz = 0.3;
  const cfg = [
    { cols: 3, rows: 1, len: 1.3, step: 0.32, tw: 0.25 },
    { cols: 3, rows: 2, len: 1.55, step: 0.32, tw: 0.25 },
    { cols: 4, rows: 2, len: 1.8, step: 0.3, tw: 0.24 },
    { cols: 4, rows: 3, len: 1.6, step: 0.24, tw: 0.17 },
    { cols: 4, rows: 3, len: 2.0, step: 0.32, tw: 0.24 },
  ][lvl - 1];
  const { cols, rows, len, step, tw } = cfg;
  const cw = cols * step + 0.14, ch = rows * step + 0.14;
  p.box('mech_steel', cx, cy - ch / 2, cz, cw, ch, len);                   // pod shell
  p.box('mech_dark', cx, cy - ch / 2 - 0.05, cz + len / 2 + 0.03, cw + 0.08, ch + 0.1, 0.1);
  for (let r = 0; r < rows; r++) for (let c = 0; c < cols; c++) {
    const x = cx + (c - (cols - 1) / 2) * step, y = cy + (r - (rows - 1) / 2) * step - tw / 2;
    p.box('mech_hazard', x, y, cz + len / 2 + 0.09, tw, tw, 0.05);
    p.box('mech_dark', x, y + tw * 0.22, cz + len / 2 + 0.12, tw * 0.56, tw * 0.56, 0.05);
    if (lvl >= 2) p.box('mech_red', x, y + tw * 0.36, cz + len / 2 + 0.15, tw * 0.28, tw * 0.28, 0.05);
  }
  podMount(p, cx, cy, cz, cw, ch, len);
  if (lvl === 1) p.box('mech_hazard', cx, cy + ch / 2 + 0.03, cz, cw * 0.7, 0.12, len * 0.6);
  if (lvl === 2) {
    p.box('mech_hazard', cx, cy + ch / 2 + 0.03, cz, cw * 0.76, 0.12, len * 0.7);
    p.box('screen', cx - cw / 2 - 0.05, cy, cz + len * 0.2, 0.1, 0.26, 0.36);
  }
  if (lvl === 3) {
    for (const s of [-1, 1]) p.box('mech_light', cx + s * (cw / 2 + 0.05), cy - ch * 0.3, cz, 0.1, ch * 0.7, len * 0.75);
    p.box('mech_hazard', cx, cy + ch / 2 + 0.03, cz, cw * 0.8, 0.12, len * 0.7);
    p.box('screen', cx, cy + ch / 2 + 0.15, cz + len * 0.2, 0.3, 0.1, 0.3);
  }
  if (lvl === 4) {
    p.box('mech_dark', cx, cy + ch / 2, cz, cw * 0.8, 0.12, len * 0.8);
    p.box('mech_red', cx, cy - ch / 2 - 0.12, cz, cw * 0.6, 0.1, len * 0.6);
    p.box('screen', cx - cw / 2 - 0.05, cy + ch * 0.1, cz, 0.1, 0.22, 0.3);
  }
  if (lvl === 5) {
    for (const s of [-1, 1]) p.box('mech_light', cx + s * (cw / 2 + 0.05), cy - ch * 0.3, cz, 0.1, ch * 0.7, len * 0.8);
    p.box('mech_red', cx, cy + ch / 2 + 0.05, cz - len * 0.2, cw * 0.62, 0.14, 0.36);
    p.box('mech_hazard', cx, cy + ch / 2 + 0.03, cz + len * 0.24, cw * 0.8, 0.12, len * 0.42);
    p.box('screen', cx + cw / 2 + 0.15, cy, cz + len * 0.2, 0.1, 0.28, 0.36);
  }
}

function glFireRocket(p) {
  const cx = 2.4, cy = 2.45, cz = 0.3, step = 0.34, tw = 0.26, len = 1.55;
  const cw = 2 * step + 0.16, ch = 2 * step + 0.16;
  p.box('mech_steel', cx, cy - ch / 2, cz, cw, ch, len);
  p.box('mech_red', cx, cy + ch / 2, cz + len / 2 - 0.1, cw + 0.06, 0.14, 0.34);
  p.box('mech_hazard', cx, cy + ch / 2 + 0.04, cz - len * 0.24, cw * 0.8, 0.12, len * 0.46);
  p.box('mech_dark', cx, cy - ch / 2 - 0.05, cz + len / 2 + 0.03, cw + 0.08, ch + 0.1, 0.1);
  for (let r = 0; r < 2; r++) for (let c = 0; c < 2; c++) {
    const x = cx + (c - 0.5) * step, y = cy + (r - 0.5) * step - tw / 2;
    p.box('mech_dark', x, y, cz + len / 2 + 0.09, tw, tw, 0.06);
    p.box('mech_red', x, y + tw * 0.28, cz + len / 2 + 0.13, tw * 0.44, tw * 0.44, 0.06);
  }
  podMount(p, cx, cy, cz, cw, ch, len);
  p.cyl('mech_red', cx, cz - 0.98, 0.28, 1.8, 2.6, 14);                    // warhead fuel drum
  p.box('screen', cx + cw / 2 + 0.05, cy, cz + len * 0.14, 0.1, 0.26, 0.36);
  p.box('spark', cx - cw / 2 - 0.02, cy + ch * 0.2, cz + len / 2 + 0.02, 0.14, 0.12, 0.1);
}

function glShoulderFlamer(p) {
  const cx = 2.35, cz = 0.2;
  p.box('mech_dark', cx, 2.05, cz, 0.8, 0.72, 1.5);                        // housing
  p.box('mech_hazard', cx, 2.25, cz + 0.78, 0.7, 0.3, 0.1);
  p.box('mech_steel', cx, 1.65, cz - 0.1, 0.56, 0.5, 0.8);                 // bracket
  p.box('screen', cx, 2.78, cz + 0.2, 0.32, 0.1, 0.3);
  for (const s of [-1, 1]) {
    p.box('metal', cx + s * 0.2, 2.24, cz + 1.35, 0.22, 0.22, 1.0);        // nozzle tubes
    p.box('mech_steel', cx + s * 0.2, 2.14, cz + 1.92, 0.38, 0.38, 0.2);   // flame mouths
    p.box('spark', cx + s * 0.2, 2.24, cz + 2.06, 0.16, 0.16, 0.12);
  }
  p.cyl('mech_red', cx - 0.16, cz - 0.9, 0.26, 1.75, 2.75, 14);            // fuel drum
  p.cyl('mech_hazard', cx - 0.16, cz - 0.9, 0.27, 2.15, 2.3, 14);
  p.box('metal_dark', cx - 0.16, 2.76, cz - 0.62, 0.12, 0.1, 0.62);        // hose to drum
}

function glHarpoonRack(p) {
  const cx = 2.35, cz = 0.3;
  p.box('mech_steel', cx, 2.1, cz, 1.1, 0.62, 1.4);                        // rail box
  p.box('mech_dark', cx, 2.02, cz - 0.78, 0.8, 0.46, 0.22);
  p.box('mech_steel', cx, 1.68, cz - 0.1, 0.56, 0.5, 0.8);
  p.box('mech_hazard', cx, 2.72, cz + 0.2, 0.8, 0.12, 0.9);
  p.box('screen', cx - 0.58, 2.42, cz + 0.2, 0.1, 0.2, 0.4);
  for (const dx of [-0.36, 0, 0.36]) {
    p.box('mech_red', cx + dx, 2.5, cz + 0.72, 0.2, 0.18, 0.16);
    p.box('metal_dark', cx + dx, 2.44, cz + 1.1, 0.12, 0.12, 1.4);         // shafts
    p.box('mech_light', cx + dx, 2.4, cz + 1.96, 0.16, 0.2, 0.32);         // barbed heads
    for (const s of [-1, 1]) p.box('metal', cx + dx + s * 0.07, 2.42, cz + 1.86, 0.12, 0.12, 0.2);
  }
}

// -------------------------------------------------------------- shields ---
// shields are built on the right (+x) like every single-side part; side -1 mirrors them left
function glSpikedShield(p, lvl) {
  const w = 1.35 + 0.25 * lvl, h = 1.8 + 0.3 * lvl, x = 2.0 + 0.1 * lvl, y0 = 2.1 - h / 2;
  p.box('mech_steel', x, y0, 0, 0.24, h, w);
  p.box('mech_light', x + 0.15, y0 + 0.1, 0, 0.1, h - 0.2, w - 0.2);
  p.box('mech_hazard', x + 0.21, y0 + h * 0.32, 0, 0.06, 0.2, w * 0.72);
  p.box('mech_red', x + 0.21, y0 + h * 0.62, 0, 0.06, 0.2, w * 0.72);
  p.box('mech_dark', x - 0.24, 1.85, 0, 0.3, 0.5, 0.6);                    // arm strap
  for (const dz of [-w * 0.4, 0, w * 0.4]) {
    p.box('metal', x + 0.2, y0 + h - 0.04, dz, 0.34, 0.28, 0.34);          // rim spikes
    p.box('metal_dark', x + 0.32, y0 + h + 0.2, dz, 0.2, 0.26, 0.2);
  }
  for (const dz of [-w * 0.3, w * 0.3]) p.box('metal', x + 0.2, y0 - 0.22, dz, 0.3, 0.24, 0.4);
  p.box('mech_dark', x + 0.2, y0 + 0.3, 0, 0.1, 0.5, w * 0.36);             // centre boss
  if (lvl >= 2) p.box('glass', x + 0.22, y0 + h - 0.72, 0, 0.06, 0.22, w * 0.44);
  if (lvl >= 3) {
    p.box('spark', x + 0.24, y0 + 0.34, 0, 0.06, 0.16, w * 0.2);
    for (const s of [-1, 1]) p.box('metal', x + 0.12, y0 + 0.4, s * (w / 2 + 0.06), 0.22, h * 0.5, 0.16);
  }
}

function glBuckler(p) {
  const x = 2.1, cy = 1.75, r = 0.8;
  disc(p, { x, cy, r, mat: 'mech_steel', plane: 'x' });
  disc(p, { x: x + 0.12, cy, r: r * 0.72, mat: 'mech_light', th: 0.12, plane: 'x' });
  p.box('mech_dark', x - 0.18, cy - 0.22, 0, 0.28, 0.44, 0.5);             // arm boss
  p.box('mech_hazard', x + 0.2, cy - 0.1, 0, 0.08, 0.2, r * 0.9);
  for (const dz of [-r * 0.55, r * 0.55]) p.box('metal', x + 0.14, cy + r * 0.52, dz, 0.22, 0.24, 0.22);
  p.box('metal', x + 0.14, cy - 0.14, 0, 0.24, 0.3, 0.3);
}

function glEnergyBuckler(p) {
  const x = 2.15, cy = 1.8, r = 0.82;
  disc(p, { x: x - 0.1, cy, r, mat: 'mech_dark', th: 0.2, plane: 'x' });
  disc(p, { x, cy, r: r * 0.86, mat: 'glass', th: 0.1, plane: 'x' });
  p.box('screen', x + 0.06, cy + r * 0.82, 0, 0.06, 0.12, r * 0.86);
  p.box('screen', x + 0.06, cy - r * 0.94, 0, 0.06, 0.12, r * 0.86);
  p.box('screen', x + 0.06, cy - r * 0.8, r * 0.7, 0.06, r * 1.6, 0.12);
  p.box('screen', x + 0.06, cy - r * 0.8, -r * 0.7, 0.06, r * 1.6, 0.12);
  p.box('mech_steel', x - 0.24, cy - 0.25, 0, 0.22, 0.5, 0.44);
  p.box('spark', x - 0.24, cy + 0.2, 0, 0.14, 0.14, 0.2);
}

function glSawShield(p) {
  const x = 2.2, cy = 1.8, r = 0.95;
  disc(p, { x: x - 0.08, cy, r: r * 0.82, mat: 'mech_steel', th: 0.22, plane: 'x' });
  p.spin(x, cy, 0, 'x');
  disc(p, { x, cy, r, mat: 'mech_hazard', mat2: 'metal', th: 0.12, plane: 'x' }); // saw edge only
  p.unspin();
  disc(p, { x: x + 0.12, cy, r: r * 0.42, mat: 'mech_dark', th: 0.16, plane: 'x' }); // fixed hub
  p.box('mech_red', x + 0.2, cy - 0.1, 0, 0.06, 0.2, 0.2);
  p.box('spark', x + 0.2, cy + r * 0.9, 0, 0.06, 0.1, 0.16);
  p.box('mech_dark', x - 0.24, cy - 0.26, 0, 0.3, 0.52, 0.6);              // arm boss
}

// ---------------------------------------------------------------- extras ---
function glFuelTank(p) {
  const x = 1.2, z = -1.15;
  p.cyl('mech_steel', x, z, 0.3, 0.85, 2.45, 14);
  p.cyl('mech_hazard', x, z, 0.31, 1.35, 1.5, 14);
  p.cyl('mech_hazard', x, z, 0.31, 2.05, 2.2, 14);
  p.box('mech_dark', x, 2.45, z, 0.26, 0.16, 0.26);
  p.box('mech_frame', x, 1.2, -0.92, 0.6, 0.3, 0.24);
  p.box('metal_dark', x - 0.18, 1.72, -0.8, 0.12, 0.12, 0.48, 0.5);
  p.box('mech_red', x, 1.0, z + 0.3, 0.2, 0.2, 0.2);
}

function glTrophy(p) {
  const x = 2.0;
  p.box('mech_dark', x, 2.5, -0.2, 0.9, 0.24, 0.5);
  for (const [dx, h] of [[-0.3, 0.7], [0, 1.0], [0.3, 0.7]]) {
    p.box('metal_dark', x + dx, 2.74, -0.2, 0.14, h, 0.14);
    p.box('mech_light', x + dx, 2.74 + h, -0.2, 0.16, 0.2, 0.16);
  }
  p.box('mech_red', x, 2.56, 0.06, 0.7, 0.12, 0.06);
}

function glBanner(p) {
  const x = -0.85, z = -1.2;
  p.box('metal_dark', x, 1.0, z, 0.1, 3.2, 0.1);                           // pole
  p.box('mech_dark', x, 1.62, -1.06, 0.34, 0.3, 0.56);                     // joint to back
  p.box('mech_hazard', x, 4.1, z, 0.2, 0.2, 0.2);
  p.box('mech_red', x + 0.52, 3.35, z, 0.95, 1.05, 0.06);                  // cloth
  p.box('mech_red', x + 0.42, 3.15, z, 0.75, 0.25, 0.06);
  p.box('mech_hazard', x + 0.52, 3.7, z + 0.02, 0.7, 0.14, 0.08);
  p.box('mech_light', x + 0.83, 3.9, z, 0.3, 0.3, 0.08);
}

export const GLAD_PARTS = {
  // power fists and arm blades (pair)
  gl_fist_01: { group: 'arms', name: 'Power fist 01', note: 'Enforced power fist, slab knuckles', pair: true, build: (p) => glFistArm(p, 1) },
  gl_fist_02: { group: 'arms', name: 'Power fist 02', note: 'Power fist with three knuckle spikes', pair: true, build: (p) => glFistArm(p, 2) },
  gl_fist_03: { group: 'arms', name: 'Power fist 03', note: 'Power fist with twin ram pistons', pair: true, build: (p) => glFistArm(p, 3) },
  gl_armblade_01: { group: 'arms', name: 'Arm blades 01', note: 'Forearm blade on each arm', pair: true, build: (p) => glArmBlade(p, 1) },
  gl_armblade_02: { group: 'arms', name: 'Arm blades 02', note: 'Long forearm blades with knuckle guard', pair: true, build: (p) => { glArmBlade(p, 2); p.muzzle(1.95, -0.4, 3.5); } },

  // flamers
  gl_flamer_01: { group: 'handWeapon', name: 'Arena flamer 01', note: 'Small tank, short nozzle', pair: false, build: (p) => glFlamer(p, 1) },
  gl_flamer_02: { group: 'handWeapon', name: 'Arena flamer 02', note: 'Side tanks and gauge, wide mouth', pair: false, build: (p) => { glFlamer(p, 2); p.muzzle(1.7, -1.375, 2.19); } },
  gl_flamer_03: { group: 'handWeapon', name: 'Arena flamer 03', note: 'Top plate, long nozzle and lit tip', pair: false, build: (p) => glFlamer(p, 3) },
  gl_heavy_flamer: { group: 'handWeapon', name: 'Heavy flamer', note: 'Big belly tank and wide flame mouth', pair: false, build: (p) => { glHeavyFlamer(p); p.muzzle(1.7, -1.4, 2.58); } },

  // melee hand weapons
  gl_gladius_01: { group: 'handWeapon', name: 'Gladius short sword', note: 'Short blade and cross guard', pair: false, build: (p) => glSword(p, 1) },
  gl_gladius_02: { group: 'handWeapon', name: 'Gladius long sword', note: 'Long blade, wide guard and pommel weight', pair: false, build: (p) => { glSword(p, 2); p.muzzle(1.76, -1.1018, 4.43); } },
  gl_trident: { group: 'handWeapon', name: 'Arena trident', note: 'Three-prong fork on a long shaft', pair: false, build: glTrident },
  gl_maul_01: { group: 'handWeapon', name: 'Studded maul', note: 'Club head with steel studs', pair: false, build: (p) => glMaul(p, 1) },
  gl_maul_02: { group: 'handWeapon', name: 'Piledriver maul', note: 'Piston ram head with hazard band', pair: false, build: (p) => glMaul(p, 2) },
  gl_flail_01: { group: 'handWeapon', name: 'Flail 01', note: 'Single spiked ball on a chain', pair: false, build: (p) => glFlail(p, 1) },
  gl_flail_02: { group: 'handWeapon', name: 'Flail 02', note: 'Twin spiked balls', pair: false, build: (p) => glFlail(p, 2) },
  gl_chainblade: { group: 'handWeapon', name: 'Chain blade', note: 'Long bar with saw teeth and motor box', pair: false, build: (p) => { glChainBlade(p); p.muzzle(1.78, -1.2466666666666668, 2.8); } },
  gl_shockprod_01: { group: 'handWeapon', name: 'Shock prod 01', note: 'Short live baton', pair: false, build: (p) => glShockProd(p, 1) },
  gl_shockprod_02: { group: 'handWeapon', name: 'Shock lance', note: 'Twin-prong shock lance with arc', pair: false, build: (p) => { glShockProd(p, 2); p.muzzle(1.74, -1.5, 4.24); } },
  gl_plasma: { group: 'handWeapon', name: 'Plasma cutter', note: 'Short glowing molten blade', pair: false, build: glPlasmaCutter },
  gl_drilllance: { group: 'handWeapon', name: 'Drill lance', note: 'Long pole with a cone drill', pair: false, build: glDrillLance },
  gl_hookblade: { group: 'handWeapon', name: 'Hook blade', note: 'Curved hook blade for pulling', pair: false, build: glHookBlade },
  gl_buzzsaw_01: { group: 'handWeapon', name: 'Buzz saw 01', note: 'Small blade, short motor', pair: false, build: (p) => glBuzzSaw(p, 1) },
  gl_buzzsaw_02: { group: 'handWeapon', name: 'Buzz saw 02', note: 'Medium blade with top housing and gauge', pair: false, build: (p) => glBuzzSaw(p, 2) },
  gl_buzzsaw_03: { group: 'handWeapon', name: 'Buzz saw 03', note: 'Large blade with side guard plates', pair: false, build: (p) => glBuzzSaw(p, 3) },
  gl_buzzsaw_04: { group: 'handWeapon', name: 'Buzz saw 04', note: 'Huge blade with red base and twin stacks', pair: false, build: (p) => glBuzzSaw(p, 4) },

  // ranged hand weapons
  gl_netcaster: { group: 'handWeapon', name: 'Net caster', note: 'Wide mouth that fires an arena net', pair: false, build: glNetCaster },
  gl_harpoon: { group: 'handWeapon', name: 'Harpoon gun', note: 'Barbed harpoon on a cable spool', pair: false, build: glHarpoon },
  gl_scattergun_01: { group: 'handWeapon', name: 'Scattergun 01', note: 'Short arena shotgun', pair: false, build: (p) => glScattergun(p, 1) },
  gl_scattergun_02: { group: 'handWeapon', name: 'Scattergun 02', note: 'Twin-barrel scattergun with sight', pair: false, build: (p) => glScattergun(p, 2) },
  gl_boltthrower: { group: 'handWeapon', name: 'Bolt thrower', note: 'Heavy crossbow frame with steel bow arms', pair: false, build: glBoltThrower },
  gl_firebomb: { group: 'handWeapon', name: 'Firebomb launcher', note: 'Short fat launcher with lit pots', pair: false, build: glFirebomb },

  // shoulder weapons
  gl_rocket_01: { group: 'shoulderWeapon', name: 'Rocket pod 01', note: 'Three tubes, compact pod', pair: false, build: (p) => glRocketPod(p, 1) },
  gl_rocket_02: { group: 'shoulderWeapon', name: 'Rocket pod 02', note: 'Two rows of three, red tips', pair: false, build: (p) => glRocketPod(p, 2) },
  gl_rocket_03: { group: 'shoulderWeapon', name: 'Rocket pod 03', note: 'Two rows of four, side plates', pair: false, build: (p) => glRocketPod(p, 3) },
  gl_rocket_04: { group: 'shoulderWeapon', name: 'Rocket pod 04', note: 'Swarm pod, twelve small tubes', pair: false, build: (p) => { glRocketPod(p, 4); p.muzzle(2.4, 2.45, 1.275); } },
  gl_rocket_05: { group: 'shoulderWeapon', name: 'Rocket pod 05', note: 'Heavy salvo, three rows of four, side armour', pair: false, build: (p) => { glRocketPod(p, 5); p.muzzle(2.4, 2.45, 1.475); } },
  gl_firerocket: { group: 'shoulderWeapon', name: 'Fire rocket pod', note: 'Four tubes with red warheads and fuel drum', pair: false, build: glFireRocket },
  gl_shflamer: { group: 'shoulderWeapon', name: 'Shoulder flamer', note: 'Twin nozzle flamer with rear fuel drum', pair: false, build: glShoulderFlamer },
  gl_harpoonrack: { group: 'shoulderWeapon', name: 'Harpoon rack', note: 'Three barbed harpoons in a row', pair: false, build: glHarpoonRack },

  // shields (left side)
  gl_spikeshield_01: { group: 'shield', name: 'Spiked arena shield 01', note: 'Arena tower shield with rim spikes', pair: false, side: -1, build: (p) => glSpikedShield(p, 1) },
  gl_spikeshield_02: { group: 'shield', name: 'Spiked arena shield 02', note: 'Bigger shield with view window', pair: false, side: -1, build: (p) => glSpikedShield(p, 2) },
  gl_spikeshield_03: { group: 'shield', name: 'Spiked arena shield 03', note: 'Tall shield with side blades and glowing boss', pair: false, side: -1, build: (p) => glSpikedShield(p, 3) },
  gl_buckler: { group: 'shield', name: 'Arena buckler', note: 'Small round buckler with steel boss', pair: false, side: -1, build: glBuckler },
  gl_ebuckler: { group: 'shield', name: 'Energy buckler', note: 'Small round glowing field in a frame', pair: false, side: -1, build: glEnergyBuckler },
  gl_sawshield: { group: 'shield', name: 'Buzzsaw shield', note: 'Round shield with a spinning saw edge', pair: false, side: -1, build: glSawShield },

  // extras
  gl_fueltank: { group: 'extra', name: 'Back fuel tanks', note: 'Twin fuel tanks with hazard bands and hose', pair: true, build: glFuelTank },
  gl_trophy: { group: 'extra', name: 'Trophy spikes', note: 'Row of three spikes on a shoulder bar', pair: true, build: glTrophy },
  gl_banner: { group: 'extra', name: 'Arena banner', note: 'Tall pole with a red cloth banner', pair: false, build: glBanner },
};
