/* Hexapod tank class parts: six Moveen-style powered walking legs and tank bodies.
   The legs part is authored on the ground at origin, facing +z, like every legs
   part. Each leg is tagged with p.bone() so the kit page can build a live six-leg
   IK rig: upper (hip to knee), lower (knee to ankle) and foot (flat sole).
   The tank hulls are torso parts in the torso frame; the assembler lifts them by
   the leg mountY. Both tank bodies carry their own guns and explicit muzzles. */

const HX = { hipR: 1.32, hipY: 2.05, kneeR: 2.18, kneeY: 2.6, footR: 3.16, footY: 0.34, mountY: 2.35 };
const HX_ANGLES = [0, 1, 2, 3, 4, 5].map((i) => Math.PI / 6 + (i * Math.PI) / 3);
function hxJoints() {
  return HX_ANGLES.map((a) => {
    const cx = Math.cos(a), cz = Math.sin(a);
    return {
      a,
      hip: [cx * HX.hipR, HX.hipY, cz * HX.hipR],
      knee: [cx * HX.kneeR, HX.kneeY, cz * HX.kneeR],
      ankle: [cx * HX.footR, HX.footY, cz * HX.footR],
    };
  });
}

export const HEXAPOD_PARTS = {
  hex_legs: {
    group: 'legs', name: 'Hex Moveen legs', note: 'Six powered splayed legs with knee lifts, piston shins and flat pads', pair: false,
    mountY: HX.mountY, gait: 'hexapod', hexJoints: hxJoints(),
    build: (p) => {
      for (let i = 0; i < HX_ANGLES.length; i++) {
        const a = HX_ANGLES[i], cx = Math.cos(a), cz = Math.sin(a);
        const at = (t) => ({ r: HX.hipR + (HX.kneeR - HX.hipR) * t, y: HX.hipY + (HX.kneeY - HX.hipY) * t });
        // upper segment: hip block, three beam steps, raised knee block
        p.bone(`hex${i}_upper`);
        p.box('mech_frame', cx * HX.hipR, HX.hipY - 0.4, cz * HX.hipR, 0.78, 0.8, 0.78, a);
        p.box('mech_hazard', cx * HX.hipR, HX.hipY + 0.4, cz * HX.hipR, 0.5, 0.14, 0.5, a);
        for (const [t, mat, w, h, d] of [[0.22, 'mech_steel', 0.64, 0.52, 0.54], [0.5, 'mech_light', 0.72, 0.52, 0.6], [0.8, 'mech_steel', 0.66, 0.5, 0.56]]) {
          const q = at(t);
          p.box(mat, cx * q.r, q.y - h / 2, cz * q.r, w, h, d, a);
        }
        p.box('mech_frame', cx * HX.kneeR, HX.kneeY - 0.36, cz * HX.kneeR, 0.82, 0.72, 0.82, a);
        p.box('mech_hazard', cx * HX.kneeR, HX.kneeY + 0.36, cz * HX.kneeR, 0.5, 0.14, 0.5, a);
        // lower segment: shin steps down from knee to ankle
        p.bone(`hex${i}_lower`);
        for (const [t, mat, w, h, d] of [[0.2, 'mech_steel', 0.58, 0.62, 0.52], [0.5, 'mech_light', 0.54, 0.62, 0.5], [0.8, 'mech_frame', 0.56, 0.6, 0.5]]) {
          const q = { r: HX.kneeR + (HX.footR - HX.kneeR) * t, y: HX.kneeY + (HX.footY - HX.kneeY) * t };
          p.box(mat, cx * q.r, q.y - h / 2, cz * q.r, w, h, d, a);
        }
        p.box('mech_dark', cx * HX.footR, HX.footY - 0.12, cz * HX.footR, 0.64, 0.36, 0.64, a);
        // foot: broad flat pad, toe cap and top plate
        p.bone(`hex${i}_foot`);
        p.box('mech_dark', cx * (HX.footR + 0.02), 0, cz * (HX.footR + 0.02), 0.95, 0.32, 1.08, a);
        p.box('mech_hazard', cx * (HX.footR + 0.42), 0.04, cz * (HX.footR + 0.42), 0.32, 0.18, 0.42, a);
        p.box('mech_steel', cx * (HX.footR + 0.05), 0.32, cz * (HX.footR + 0.05), 0.56, 0.12, 0.62, a);
        p.socket('feet', cx * HX.footR, 0, cz * HX.footR);
      }
      // central hub and mount ring (stays with the hull)
      p.bone('hub');
      p.box('mech_dark', 0, 1.82, 0, 2.6, 0.46, 2.6);
      p.box('mech_steel', 0, 2.16, 0, 2.9, 0.19, 2.9);
      p.box('mech_frame', 0, 2.28, 0, 2.2, 0.09, 2.2);
      p.box('mech_hazard', 0, 2.02, 1.32, 0.9, 0.12, 0.08);
      p.box('mech_hazard', 0, 2.02, -1.32, 0.9, 0.12, 0.08);
      p.muzzle(0, 0.44, 3.95);
    },
  },

  hex_tank_body: {
    group: 'torso', name: 'Hex tank body', note: 'Low slab-side tank hull, turret with main cannon, glass driver canopy and cupola', pair: false,
    build: (p) => {
      // hull, deck and side skirts
      p.box('mech_dark', 0, 0, 0, 2.9, 0.42, 3.7);
      p.box('mech_steel', 0, 0.36, 0, 3.5, 0.72, 3.95);
      p.box('mech_frame', 0, 0.9, 1.55, 2.9, 0.28, 1.05);
      p.box('mech_hazard', 0, 0.72, 2.03, 2.3, 0.16, 0.12);
      for (const s of [-1, 1]) {
        p.box('mech_dark', s * 1.82, 0.16, 0, 0.38, 0.78, 3.55);
        p.box('mech_hazard', s * 2.0, 0.56, 0.3, 0.08, 0.18, 2.3);
        p.box('mech_light', s * 1.78, 0.94, -0.85, 0.32, 0.34, 1.35);
        p.box('screen', s * 1.15, 0.96, 2.02, 0.34, 0.14, 0.06);
      }
      // rear engine deck, exhaust stacks and hazard band
      p.box('mech_dark', 0, 0.92, -1.5, 2.9, 0.32, 0.9);
      p.box('mech_hazard', 0, 1.1, -1.94, 1.5, 0.14, 0.08);
      for (const s of [-1, 1]) {
        p.cyl('mech_frame', s * 1.05, -1.5, 0.32, 1.08, 1.55, 12);
        p.box('spark', s * 1.05, 1.55, -1.52, 0.34, 0.08, 0.34);
      }
      // turret ring, turret, bustle and main gun
      p.box('mech_frame', 0, 1.18, -0.15, 2.15, 0.2, 2.15);
      p.box('mech_steel', 0, 1.38, -0.2, 2.4, 0.62, 2.2);
      p.box('mech_light', 0, 1.86, 0.55, 2.0, 0.34, 1.2);
      p.box('mech_frame', 0, 1.92, -1.05, 2.15, 0.4, 0.38);
      p.box('mech_hazard', 0, 2.04, -1.26, 1.2, 0.12, 0.08);
      p.box('mech_dark', 0, 1.48, 1.0, 1.45, 0.56, 0.7);
      p.box('metal', 0, 1.58, 2.35, 0.34, 0.34, 2.5);
      p.box('metal_dark', 0, 1.55, 3.55, 0.52, 0.42, 0.42);
      p.box('mech_hazard', 0, 1.51, 2.08, 0.42, 0.5, 0.2);
      // glass driver canopy on the glacis
      p.box('mech_light', 0.65, 0.98, 0.95, 1.1, 0.32, 0.85);
      p.box('glass', 0.65, 1.28, 1.24, 0.92, 0.26, 0.1);
      p.box('glass', 0.16, 1.22, 0.95, 0.06, 0.24, 0.6);
      p.box('mech_hazard', 0.65, 1.18, 1.38, 0.98, 0.1, 0.08);
      p.box('mech_dark', 0.65, 0.94, 0.6, 1.15, 0.12, 0.3);
      // commander cupola and antenna
      p.cyl('mech_steel', -0.62, -0.5, 0.42, 2.12, 2.52, 14);
      p.box('mech_dark', -0.62, 2.5, -0.5, 0.78, 0.12, 0.78);
      p.box('glass', -0.62, 2.56, -0.1, 0.46, 0.14, 0.06);
      p.box('mech_frame', -0.52, 2.6, -0.75, 0.1, 0.9, 0.1);
      p.box('spark', -0.52, 3.5, -0.75, 0.12, 0.12, 0.12);
      p.muzzle(0, 1.75, 3.84);
    },
  },

  hex_carrier_body: {
    group: 'torso', name: 'Hex carrier body', note: 'Flat carrier hull with glass wrap cab, twin cab guns and rear cargo bay', pair: false,
    build: (p) => {
      // hull and flat cargo deck
      p.box('mech_dark', 0, 0, 0, 2.9, 0.42, 3.8);
      p.box('mech_steel', 0, 0.36, 0, 3.55, 0.62, 4.0);
      p.box('mech_frame', 0, 0.98, -0.95, 3.1, 0.16, 2.1);
      p.box('mech_hazard', 0, 0.94, 0.1, 3.1, 0.2, 0.12);
      // cab with wrap glass canopy
      p.box('mech_light', 0, 0.74, 1.15, 2.4, 0.72, 1.5);
      p.box('mech_steel', 0, 1.44, 1.0, 2.25, 0.2, 1.2);
      p.box('glass', 0, 1.46, 1.62, 1.85, 0.56, 0.1);
      for (const s of [-1, 1]) p.box('glass', s * 1.16, 1.44, 1.15, 0.06, 0.44, 0.95);
      for (const s of [-1, 1]) p.box('mech_dark', s * 0.94, 1.4, 1.62, 0.16, 0.62, 0.16);
      p.box('mech_hazard', 0, 1.36, 1.7, 1.94, 0.1, 0.08);
      // twin cab guns on the roof
      for (const s of [-1, 1]) {
        p.box('mech_dark', s * 0.42, 1.64, 0.95, 0.34, 0.3, 0.62);
        p.box('metal', s * 0.42, 1.72, 1.86, 0.2, 0.2, 1.55);
        p.box('mech_hazard', s * 0.42, 1.69, 1.36, 0.26, 0.26, 0.16);
      }
      // front bumper and lamps
      p.box('mech_dark', 0, 0.4, 2.08, 3.1, 0.34, 0.3);
      for (const s of [-1, 1]) p.box('screen', s * 0.95, 0.64, 2.12, 0.4, 0.16, 0.08);
      // rear cargo bay rails and cargo pods
      for (const s of [-1, 1]) {
        p.box('mech_frame', s * 1.42, 1.1, -0.95, 0.18, 0.5, 2.15);
        p.box('mech_hazard', s * 1.42, 1.52, -0.95, 0.2, 0.12, 1.9);
      }
      p.box('mech_dark', 0, 1.1, -1.88, 2.75, 0.55, 0.2);
      p.box('mech_dark', 0, 1.1, 0.0, 2.75, 0.55, 0.2);
      for (const x of [-0.72, 0.72]) {
        p.box('mech_light', x, 1.12, -0.95, 1.2, 0.85, 1.5);
        p.box('mech_hazard', x, 1.6, -0.95, 0.55, 0.18, 1.1);
        p.box('mech_frame', x, 1.95, -0.95, 0.8, 0.12, 1.2);
      }
      // side skirts, hazard bands and exhaust stacks
      for (const s of [-1, 1]) {
        p.box('mech_dark', s * 1.82, 0.14, 0, 0.36, 0.7, 3.5);
        p.box('mech_hazard', s * 2.0, 0.52, 0, 0.08, 0.16, 2.2);
        p.cyl('mech_frame', s * 1.05, -1.78, 0.3, 1.14, 1.7, 12);
        p.box('spark', s * 1.05, 1.7, -1.8, 0.32, 0.08, 0.32);
      }
      p.muzzle(-0.42, 1.82, 2.72);
      p.muzzle(0.42, 1.82, 2.72);
    },
  },
};
