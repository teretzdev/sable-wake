import fs from 'node:fs';
import path from 'node:path';
import sharp from 'sharp';
import { Bag } from './yard3d-geom.mjs';
import { writeSceneGlb } from './ring-glb.mjs';
import { makeTextures } from './ring-textures.mjs';
import { EMIS, atlasUV, buildTexAtlas, buildEmissiveAtlas, emissiveSwatch } from './ring-atlas.mjs';
import { MECH_ROSTER, assembleMech } from './mech-components.mjs';

/* Build the IRONHOLD MECHA DEPOT ring level from the floorplan map generated
   on worldsmith.io (raw/54_procgenMap_ironhold-mecha-depot-ring-floorplan-
   worldsmith-generated.json), in metres, Y-up. Every room, door, hall and the
   entrance stairs come from mapDefinition.objects of that WorldSmith map. */
const OUT_DIR = 'worldsmith/mecha-depot/3d-ring';
const ASSET_DIR = 'assets/ring';
const GLB_FILE = path.join(OUT_DIR, 'ironhold-mecha-depot-ring.glb');
const COLLISION_FILE = path.join(OUT_DIR, 'ring-collision.json');
const ATLAS_DIR = 'assets/ring/tex';
const ATLAS_FILES = {
  base: path.join(ATLAS_DIR, 'atlas_base.png'),
  normal: path.join(ATLAS_DIR, 'atlas_normal.png'),
  rough: path.join(ATLAS_DIR, 'atlas_rough.png'),
  emissive: path.join(ATLAS_DIR, 'atlas_emissive.png'),
};
fs.mkdirSync(OUT_DIR, { recursive: true });
fs.mkdirSync(ASSET_DIR, { recursive: true });

const H = 6.0;      // room wall height
const T = 0.45;     // wall thickness

const lin = (v) => (v <= 0.04045 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4);
const hexRgb = (h) => { const s = h.replace('#', ''); return [parseInt(s.slice(0, 2), 16), parseInt(s.slice(2, 4), 16), parseInt(s.slice(4, 6), 16)]; };
const col = (h) => [...hexRgb(h).map((v) => lin(v / 255)), 1];
const emis = (h, s = 1) => hexRgb(h).map((v) => Math.min(1, lin(v / 255) * s));
const mixHex = (a, b, t) => '#' + hexRgb(a).map((v, i) => Math.round(v * (1 - t) + hexRgb(b)[i] * t).toString(16).padStart(2, '0')).join('');

// key numbers and area names follow the floorplan key in the root README
const ZONES = {
  1: { name: 'THE PIT', lines: ['THE PIT'], sub: 'Central duel arena', color: '#ff9f1c' },
  2: { name: 'BAY RING & BELT', lines: ['BAY RING & BELT'], sub: 'Eight bays round THE PIT; belt transport', color: '#2dd4bf' },
  3: { name: 'ARENA DOORS', lines: ['ARENA DOORS'], sub: 'Two red blast doors, top and bottom', color: '#f43f5e' },
  4: { name: 'GALLERY & MECH DISPLAY', lines: ['GALLERY &', 'MECH DISPLAY'], sub: 'Left hall; mechs in glass display cases', color: '#38bdf8' },
  5: { name: 'CONSTRUCTION WORK AREA', lines: ['CONSTRUCTION', 'WORK AREA'], sub: 'Upper-left room; mechs on stands, parts', color: '#34d399' },
  6: { name: 'MAINTENANCE WORK AREA', lines: ['MAINTENANCE', 'WORK AREA'], sub: 'Lower-left room; repairs, gear, crates', color: '#fde047' },
  7: { name: 'STAGING HALL & CRANES', lines: ['STAGING HALL', '& CRANES'], sub: 'Upper right; crane bay and open hall', color: '#c084fc' },
  8: { name: 'PRACTICE LANE', lines: ['PRACTICE LANE'], sub: 'Striped lane from the ring to the armory', color: '#a3e635' },
  9: { name: 'ARMORY WORKSHOP & VAULT', lines: ['ARMORY WORKSHOP', '& VAULT'], sub: 'Lower right; benches, loader arm, racks', color: '#fb7185' },
  10: { name: 'WAREHOUSE', lines: ['WAREHOUSE'], sub: 'Bottom-right store room; stacked crates', color: '#cbd5e1' },
};
const SIGN_WORLD = { 1: 5.2, 2: 6.0, 3: 4.8, 4: 5.6, 5: 4.6, 6: 4.6, 7: 5.6, 8: 5.4, 9: 5.0, 10: 4.8 };

// --------------------------------------------------------------- materials ---
const MATS = {};
function mat(name, opts) { MATS[name] = { name, ...opts }; return name; }
mat('ground', { base: col('#1a1612'), roughness: 1.0 });
mat('concrete', { base: col('#252b31'), roughness: 0.95 });
mat('wall', { base: col('#3a434d'), metallic: 0.25, roughness: 0.78, doubleSided: true });
mat('wall_dark', { base: col('#262e36'), metallic: 0.2, roughness: 0.82, doubleSided: true });
mat('corridor_floor', { base: col('#252e36'), metallic: 0.25, roughness: 0.8 });
mat('metal', { base: col('#58636f'), metallic: 0.55, roughness: 0.55 });
mat('metal_dark', { base: col('#2c343c'), metallic: 0.45, roughness: 0.65 });
mat('hazard', { base: col('#e7b428'), metallic: 0.1, roughness: 0.7 });
mat('hazard_dark', { base: col('#1c2025'), roughness: 0.9 });
mat('crate', { base: col('#7d5d36'), roughness: 0.9 });
mat('crate_dark', { base: col('#4d3a24'), roughness: 0.92 });
mat('crate_metal', { base: col('#4b5b66'), metallic: 0.35, roughness: 0.7 });
mat('mech_light', { base: col('#b7c2cc'), metallic: 0.45, roughness: 0.42 });
mat('mech_steel', { base: col('#717d89'), metallic: 0.5, roughness: 0.5 });
mat('mech_frame', { base: col('#49535e'), metallic: 0.45, roughness: 0.6 });
mat('mech_dark', { base: col('#252c33'), metallic: 0.35, roughness: 0.65 });
mat('mech_hazard', { base: col('#cfa12a'), metallic: 0.2, roughness: 0.6 });
mat('screen', { base: col('#0b2632'), emissive: emis('#2ac7ff', 0.9), roughness: 0.3 });
mat('lamp', { base: col('#fff1cc'), emissive: emis('#fff1cc', 1.0), roughness: 0.4 });
mat('spark', { base: col('#eaf7ff'), emissive: emis('#bfeaff', 1.0), roughness: 0.2 });
mat('rock', { base: col('#3a3027'), roughness: 1.0 });
mat('panel', { base: col('#2e3740'), metallic: 0.3, roughness: 0.72 });
mat('pipe', { base: col('#4d5964'), metallic: 0.55, roughness: 0.5 });
mat('glass', { base: col('#9fd9e8'), alpha: 0.16, metallic: 0.0, roughness: 0.08, doubleSided: true });
mat('mech_red', { base: col('#8e3b3b'), metallic: 0.4, roughness: 0.55 });
mat('mech_blue', { base: col('#3f6f8f'), metallic: 0.45, roughness: 0.5 });
mat('belt', { base: col('#1d2228'), metallic: 0.2, roughness: 0.85 });
mat('door_red', { base: col('#a3271f'), metallic: 0.35, roughness: 0.5, emissive: emis('#6a120c', 0.5) });
mat('trim_2_glow', { base: col('#2dd4bf'), emissive: emis('#2dd4bf', 0.9), roughness: 0.35, doubleSided: true });

for (const n of Object.keys(ZONES)) {
  const c = ZONES[n].color;
  mat(`floor_${n}`, { base: col(mixHex('#1c232b', c, 0.22)), roughness: 0.88 });
  mat(`trim_${n}`, { base: col(c), emissive: emis(c, 0.85), roughness: 0.35, doubleSided: true });
}

// procedural textures, UVs tiled in world metres (see ring-glb.mjs)
const TEX = await makeTextures();
const brighten = (b, k) => [Math.min(1, b[0] * k), Math.min(1, b[1] * k), Math.min(1, b[2] * k), b[3]];
function texMat(name, tex, uvWorld, patch = {}) {
  const m = MATS[name];
  Object.assign(m, { texture: TEX.base[tex], texKey: tex, uvWorld, base: brighten(m.base, 1.12) }, patch);
}
for (const n of Object.keys(ZONES)) texMat(`floor_${n}`, 'floor_deck', 4.0);
texMat('corridor_floor', 'floor_deck', 4.0);
texMat('wall', 'wall_panel', 4.0);
texMat('wall_dark', 'wall_panel', 4.0);
texMat('crate', 'crate_wood', 1.5, { base: [1, 1, 1, 1] });
texMat('crate_dark', 'crate_wood', 1.5, { base: [0.6, 0.56, 0.52, 1] });
texMat('crate_metal', 'crate_metal', 1.5, { base: [1, 1, 1, 1] });
texMat('hazard', 'hazard_stripes', 1.15, { base: [1, 1, 1, 1], metallic: 0.05 });
for (const m of ['mech_light', 'mech_steel', 'mech_frame', 'mech_dark', 'mech_red', 'mech_blue', 'mech_hazard']) texMat(m, 'mech_armor', 1.7);

// ------------------------------------------------- gameplay colliders (pass 4) ---
const COL = { boxes: [], obbs: [], cyls: [], arcs: [], mechs: [] };
const COL_BAGS = new Set(['wall', 'wall_dark', 'metal_dark', 'metal', 'hazard', 'hazard_dark', 'crate', 'crate_dark', 'crate_metal',
  'mech_light', 'mech_steel', 'mech_frame', 'mech_dark', 'mech_red', 'mech_blue', 'mech_hazard', 'rock', 'belt', 'door_red', 'glass']);
const BAND_Y0 = 0.45, BAND_Y1 = 2.6; // vertical band a walking body hits; parts under 0.45 m (curbs, bay decks) are step-over height
const r2 = (v) => Math.round(v * 100) / 100;
const r3 = (v) => Math.round(v * 1000) / 1000;
const inBand = (a, b) => a < BAND_Y1 && b > BAND_Y0;
const rawBagBox = Bag.prototype.box;
Bag.prototype.box = function (x0, y0, z0, x1, y1, z1) {
  if (x1 > x0 && y1 > y0 && z1 > z0 && COL_BAGS.has(this._name) && inBand(y0, y1)) {
    COL.boxes.push({ min: [r2(x0), r2(y0), r2(z0)], max: [r2(x1), r2(y1), r2(z1)] });
  }
  return rawBagBox.call(this, x0, y0, z0, x1, y1, z1);
};

const bags = new Map();
const B = (name) => {
  if (!bags.has(name)) { const b = new Bag(); b._name = name; bags.set(name, b); }
  return bags.get(name);
};

// ------------------------------------------------------------- geometry helpers ---
const UV = [[0, 0], [1, 0], [1, 1], [0, 1]];
const rad = (deg) => (deg * Math.PI) / 180;

function upQuad(bag, x0, z0, x1, z1, y) {
  bag.quad([x0, y, z1], [x1, y, z1], [x1, y, z0], [x0, y, z0], [[0, 1], [1, 1], [1, 0], [0, 0]]);
}
function discUp(bag, cx, cz, r, y, segs = 56) { bag.disc(cx, cz, r, y, segs, true); }
function discDown(bag, cx, cz, r, y, segs = 56) { bag.disc(cx, cz, r, y, segs, false); }
function solidCyl(bag, cx, cz, r, y0, y1, segs = 28) {
  if (COL_BAGS.has(bag._name) && inBand(y0, y1)) COL.cyls.push({ x: r2(cx), z: r2(cz), r: r2(r), y0: r2(y0), y1: r2(y1) });
  bag.tube(cx, cz, r, y0, y1, segs);
  bag.disc(cx, cz, r, y1, segs, true);
  bag.disc(cx, cz, r, y0, segs, false);
}
function ringUp(bag, cx, cz, r0, r1, y, segs = 72) {
  for (let i = 0; i < segs; i++) {
    const a0 = (i / segs) * Math.PI * 2, a1 = ((i + 1) / segs) * Math.PI * 2;
    const o0 = [cx + r1 * Math.cos(a0), cz + r1 * Math.sin(a0)];
    const i0 = [cx + r0 * Math.cos(a0), cz + r0 * Math.sin(a0)];
    const i1 = [cx + r0 * Math.cos(a1), cz + r0 * Math.sin(a1)];
    const o1 = [cx + r1 * Math.cos(a1), cz + r1 * Math.sin(a1)];
    bag.quad([o0[0], y, o0[1]], [i0[0], y, i0[1]], [i1[0], y, i1[1]], [o1[0], y, o1[1]], UV);
  }
}
function arcWall(bag, cx, cz, r, a0, a1, thick, y0, y1, uvs = UV) {
  if (COL_BAGS.has(bag._name) && inBand(y0, y1)) COL.arcs.push({ cx: r2(cx), cz: r2(cz), r: r2(r), thick: r2(thick), a0: r3(a0), a1: r3(a1), y0: r2(y0), y1: r2(y1) });
  const steps = Math.max(2, Math.ceil((a1 - a0) / 0.04));
  const ro = r + thick / 2, ri = r - thick / 2;
  for (let i = 0; i < steps; i++) {
    const t0 = a0 + (a1 - a0) * (i / steps), t1 = a0 + (a1 - a0) * ((i + 1) / steps);
    const o0 = [cx + ro * Math.cos(t0), cz + ro * Math.sin(t0)];
    const o1 = [cx + ro * Math.cos(t1), cz + ro * Math.sin(t1)];
    const i0 = [cx + ri * Math.cos(t0), cz + ri * Math.sin(t0)];
    const i1 = [cx + ri * Math.cos(t1), cz + ri * Math.sin(t1)];
    bag.quad([o1[0], y0, o1[1]], [o0[0], y0, o0[1]], [o0[0], y1, o0[1]], [o1[0], y1, o1[1]], uvs);
    bag.quad([i0[0], y0, i0[1]], [i1[0], y0, i1[1]], [i1[0], y1, i1[1]], [i0[0], y1, i0[1]], uvs);
    bag.quad([o0[0], y1, o0[1]], [i0[0], y1, i0[1]], [i1[0], y1, i1[1]], [o1[0], y1, o1[1]], uvs);
    bag.quad([o1[0], y0, o1[1]], [i1[0], y0, i1[1]], [i0[0], y0, i0[1]], [o0[0], y0, o0[1]], uvs);
  }
}
const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const sub = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]];
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

// oriented box, y0 = bottom, rot turns local +x toward (cos rot, sin rot) in (x, z)
function obox(bag, cx, y0, cz, w, h, d, rot = 0) {
  if (COL_BAGS.has(bag._name) && inBand(y0, y0 + h)) COL.obbs.push({ x: r2(cx), z: r2(cz), w: r2(w), d: r2(d), rot: r3(rot), y0: r2(y0), y1: r2(y0 + h) });
  const c = Math.cos(rot), s = Math.sin(rot);
  const hx = w / 2, hz = d / 2;
  const local = [
    [-hx, 0, -hz], [hx, 0, -hz], [hx, 0, hz], [-hx, 0, hz],
    [-hx, h, -hz], [hx, h, -hz], [hx, h, hz], [-hx, h, hz],
  ];
  const pts = local.map(([lx, ly, lz]) => [cx + lx * c - lz * s, y0 + ly, cz + lx * s + lz * c]);
  const faces = [[0, 1, 2, 3], [4, 7, 6, 5], [3, 2, 6, 7], [1, 0, 4, 5], [2, 1, 5, 6], [0, 3, 7, 4]];
  const center = [cx, y0 + h / 2, cz];
  for (const f of faces) {
    let p = f.map((i) => pts[i]);
    const n = cross(sub(p[1], p[0]), sub(p[2], p[0]));
    const fc = [0, 1, 2].map((k) => (p[0][k] + p[1][k] + p[2][k] + p[3][k]) / 4);
    if (dot(n, sub(fc, center)) < 0) p = [p[0], p[3], p[2], p[1]];
    bag.quad(p[0], p[1], p[2], p[3], UV);
  }
}
function lineUp(bag, x0, z0, x1, z1, w, y) {
  const dx = x1 - x0, dz = z1 - z0, L = Math.hypot(dx, dz) || 1;
  const px = (-dz / L) * w / 2, pz = (dx / L) * w / 2;
  bag.quad([x0 + px, y, z0 + pz], [x1 + px, y, z1 + pz], [x1 - px, y, z1 - pz], [x0 - px, y, z0 - pz], UV);
}
function arcFloorStrip(bag, cx, cz, r0, r1, a0, a1, y, segs = 24) {
  for (let i = 0; i < segs; i++) {
    const t0 = a0 + (a1 - a0) * (i / segs), t1 = a0 + (a1 - a0) * ((i + 1) / segs);
    const o0 = [cx + r1 * Math.cos(t0), cz + r1 * Math.sin(t0)];
    const i0 = [cx + r0 * Math.cos(t0), cz + r0 * Math.sin(t0)];
    const i1 = [cx + r0 * Math.cos(t1), cz + r0 * Math.sin(t1)];
    const o1 = [cx + r1 * Math.cos(t1), cz + r1 * Math.sin(t1)];
    bag.quad([o0[0], y, o0[1]], [i0[0], y, i0[1]], [i1[0], y, i1[1]], [o1[0], y, o1[1]], UV);
  }
}
function addDecal(key, texPath, cx, cz, w, h, y = 0.045) {
  const x0 = cx - w / 2, x1 = cx + w / 2, z0 = cz - h / 2, z1 = cz + h / 2;
  const bag = new Bag();
  bag.quad([x0, y, z1], [x1, y, z1], [x1, y, z0], [x0, y, z0], [[0, 1], [1, 1], [1, 0], [0, 0]]);
  MATS[key] = { name: key, base: [0, 0, 0, 1], roughness: 1, emissive: [1, 1, 1], emissiveTexture: texPath, doubleSided: true };
  bags.set(key, bag);
}

function closedIntervals(a, b, holes) {
  let segs = [[a, b]];
  for (const [h0, h1] of holes.slice().sort((p, q) => p[0] - q[0])) {
    const next = [];
    for (const [s0, s1] of segs) {
      if (h1 <= s0 || h0 >= s1) { next.push([s0, s1]); continue; }
      if (h0 > s0) next.push([s0, Math.min(s1, h0)]);
      if (h1 < s1) next.push([Math.max(s0, h1), s1]);
    }
    segs = next;
  }
  return segs.filter(([s0, s1]) => s1 - s0 > 0.02);
}

// straight wall along x at z = coord (axis 'x') or along z at x = coord (axis 'z')
function axisWall(axis, coord, lo, hi, holes, num, opts = {}) {
  const h = opts.h ?? H, y0 = opts.y0 ?? 0;
  const pTop = opts.plainTop ? 0 : 0.14;
  const runs = closedIntervals(lo, hi, holes);
  for (const [a, b] of runs) {
    if (axis === 'x') {
      B('wall').box(a, y0, coord - T / 2, b, y0 + h, coord + T / 2);
      if (pTop) B(`trim_${num}`).box(a, y0 + h, coord - (T + 0.12) / 2, b, y0 + h + pTop, coord + (T + 0.12) / 2);
      B(`trim_${num}`).box(a, 0.18, coord - (T + 0.14) / 2, b, 0.42, coord + (T + 0.14) / 2);
      const n = Math.max(1, Math.floor((b - a) / 3.7));
      for (let k = 1; k < n; k++) {
        const c = a + ((b - a) * k) / n;
        B('panel').box(c - 0.12, 0.15, coord - (T + 0.16) / 2, c + 0.12, y0 + h - 0.5, coord + (T + 0.16) / 2);
        if (k % 2 === 0) B('lamp').box(c - 0.16, 3.9, coord - (T + 0.2) / 2, c + 0.16, 4.06, coord + (T + 0.2) / 2);
      }
      if (b - a > 1.4) {
        B('pipe').box(a + 0.25, 4.52, coord - (T + 0.16) / 2, b - 0.25, 4.68, coord + (T + 0.16) / 2);
        B('metal_dark').box(a + 0.25, 4.84, coord - (T + 0.15) / 2, b - 0.25, 4.96, coord + (T + 0.15) / 2);
      }
    } else {
      B('wall').box(coord - T / 2, y0, a, coord + T / 2, y0 + h, b);
      if (pTop) B(`trim_${num}`).box(coord - (T + 0.12) / 2, y0 + h, a, coord + (T + 0.12) / 2, y0 + h + pTop, b);
      B(`trim_${num}`).box(coord - (T + 0.14) / 2, 0.18, a, coord + (T + 0.14) / 2, 0.42, b);
      const n = Math.max(1, Math.floor((b - a) / 3.7));
      for (let k = 1; k < n; k++) {
        const c = a + ((b - a) * k) / n;
        B('panel').box(coord - (T + 0.16) / 2, 0.15, c - 0.12, coord + (T + 0.16) / 2, y0 + h - 0.5, c + 0.12);
        if (k % 2 === 0) B('lamp').box(coord - (T + 0.2) / 2, 3.9, c - 0.16, coord + (T + 0.2) / 2, 4.06, c + 0.16);
      }
      if (b - a > 1.4) {
        B('pipe').box(coord - (T + 0.16) / 2, 4.52, a + 0.25, coord + (T + 0.16) / 2, 4.68, b - 0.25);
        B('metal_dark').box(coord - (T + 0.15) / 2, 4.84, a + 0.25, coord + (T + 0.15) / 2, 4.96, b - 0.25);
      }
    }
  }
  for (const [a, b] of holes) addPortal(axis, coord, a, b, num, h);
}

function addPortal(axis, coord, a, b, num, h = H) {
  const postD = T + 0.26, headY = 5.3, headH = 0.5;
  if (axis === 'x') {
    for (const x of [a - 0.16, b + 0.16]) {
      B('metal_dark').box(x - 0.18, 0, coord - postD / 2, x + 0.18, h, coord + postD / 2);
      B('hazard').box(x - 0.21, 0.35, coord - postD / 2 - 0.03, x + 0.21, 1.05, coord + postD / 2 + 0.03);
    }
    B('metal_dark').box(a - 0.34, headY, coord - postD / 2, b + 0.34, headY + headH, coord + postD / 2);
    B('hazard').box(a - 0.34, headY + 0.06, coord - postD / 2 - 0.03, b + 0.34, headY + 0.2, coord + postD / 2 + 0.03);
    B(`trim_${num}`).box((a + b) / 2 - 0.7, headY + 0.22, coord - postD / 2 - 0.04, (a + b) / 2 + 0.7, headY + 0.36, coord + postD / 2 + 0.04);
    upQuad(B('hazard'), a, coord - 0.32, b, coord + 0.32, 0.036);
  } else {
    for (const z of [a - 0.16, b + 0.16]) {
      B('metal_dark').box(coord - postD / 2, 0, z - 0.18, coord + postD / 2, h, z + 0.18);
      B('hazard').box(coord - postD / 2 - 0.03, 0.35, z - 0.21, coord + postD / 2 + 0.03, 1.05, z + 0.21);
    }
    B('metal_dark').box(coord - postD / 2, headY, a - 0.34, coord + postD / 2, headY + headH, b + 0.34);
    B('hazard').box(coord - postD / 2 - 0.03, headY + 0.06, a - 0.34, coord + postD / 2 + 0.03, headY + 0.2, b + 0.34);
    B(`trim_${num}`).box(coord - postD / 2 - 0.04, headY + 0.22, (a + b) / 2 - 0.7, coord + postD / 2 + 0.04, headY + 0.36, (a + b) / 2 + 0.7);
    upQuad(B('hazard'), coord - 0.32, a, coord + 0.32, b, 0.036);
  }
}

// ---------------------------------------------------------------- sign textures ---
async function makeSigns() {
  const signs = {};
  for (const [numStr, z] of Object.entries(ZONES)) {
    const num = Number(numStr);
    const nLines = z.lines.length;
    const W = 1024, Hh = 512;
    const titleLH = 68, titleSize = 56, subSize = 26;
    const titleBlock = nLines * titleLH;
    const subGap = 12, subH = 34;
    const blockH = titleBlock + subGap + subH;
    const top = (Hh - blockH) / 2;
    const firstBase = top + 54;
    const linesSvg = z.lines.map((ln, i) =>
      `<text x="190" y="${firstBase + i * titleLH}" font-family="Segoe UI, Arial, sans-serif" font-size="${titleSize}" font-weight="700" fill="#eef6fa">${ln.replace(/&/g, '&amp;')}</text>`).join('\n');
    const subY = top + titleBlock + subGap + 24;
    const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${Hh}">
<rect x="6" y="6" width="${W - 12}" height="${Hh - 12}" rx="26" fill="#0a1218" fill-opacity="0.94" stroke="${z.color}" stroke-width="12"/>
<rect x="22" y="22" width="${W - 44}" height="${Hh - 44}" rx="16" fill="none" stroke="${mixHex(z.color, '#0a1218', 0.55)}" stroke-width="2.5"/>
<circle cx="98" cy="${Hh / 2}" r="58" fill="${z.color}"/>
<text x="98" y="${Hh / 2 + 23}" font-family="Segoe UI, Arial, sans-serif" font-size="66" font-weight="700" text-anchor="middle" fill="#081016">${num}</text>
${linesSvg}
<text x="190" y="${subY}" font-family="Segoe UI, Arial, sans-serif" font-size="${subSize}" font-weight="400" fill="${mixHex(z.color, '#ffffff', 0.35)}">${z.sub.replace(/&/g, '&amp;')}</text>
</svg>`;
    const p = path.join(ASSET_DIR, `sign_${num}.png`);
    await sharp(Buffer.from(svg)).png({ compressionLevel: 9 }).toFile(p);
    signs[num] = { path: p, aspect: W / Hh, hWorld: SIGN_WORLD[num] / (W / Hh) };
  }
  return signs;
}

// ------------------------------------------------------------- nameplate textures ---
let PLATE_TEX = {};
async function makeNameplates() {
  const defs = {
    vanguard: ['VANGUARD-7', '#38bdf8'],
    specter: ['SPECTER RECON SCOUT', '#38bdf8'],
    bulwark: ['BULWARK DEFENSE FRAME', '#38bdf8'],
    ironclad: ['IRONCLAD HEAVY ASSAULT', '#38bdf8'],
    chimera: ['PROJECT CHIMERA', '#2dd4bf'],
    colossus: ['COLOSSUS FRAME', '#2dd4bf'],
    phantom: ['PHANTOM STEALTH UNIT', '#2dd4bf'],
    hammermill: ['HAMMERMILL', '#fde047'],
    champion: ['IRONHOLD CHAMPION', '#ff9f1c'],
    challenger: ['CHALLENGER FRAME', '#f43f5e'],
    training: ['TRAINING FRAME', '#34d399'],
    stripped: ['STRIPPED HULL', '#cbd5e1'],
    tx9: ['TX-9 TWIN RAIL LANCE', '#ff9f1c'],
  };
  const out = {};
  for (const [key, [text, color]] of Object.entries(defs)) {
    const W = 512, Hh = 256;
    const size = Math.min(46, Math.floor(430 / (text.length * 0.58)));
    const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${Hh}">
<rect x="4" y="4" width="${W - 8}" height="${Hh - 8}" rx="18" fill="#0a1218" fill-opacity="0.94" stroke="${color}" stroke-width="7"/>
<rect x="15" y="15" width="${W - 30}" height="${Hh - 30}" rx="10" fill="none" stroke="${mixHex(color, '#0a1218', 0.5)}" stroke-width="2"/>
<circle cx="42" cy="${Hh / 2}" r="11" fill="${color}"/>
<text x="66" y="${Hh / 2 + size * 0.34}" font-family="Segoe UI, Arial, sans-serif" font-size="${size}" font-weight="700" fill="#eef6fa">${text}</text>
</svg>`;
    const p = path.join(ASSET_DIR, `name_${key}.png`);
    await sharp(Buffer.from(svg)).png({ compressionLevel: 9 }).toFile(p);
    out[key] = { path: p, aspect: W / Hh };
  }
  PLATE_TEX = out;
  return out;
}
function placeNameplate(key, cx, cz, w = 2.8, y = 0.048) {
  const t = PLATE_TEX[key];
  if (!t) throw new Error(`no nameplate texture for ${key}`);
  addDecal(`name_${key}`, t.path, cx, cz, w, w / t.aspect, y);
}
function floorSign(num, cx, cz, signs, y = 0.045) {
  const s = signs[num];
  const w = SIGN_WORLD[num], h = s.hWorld;
  addDecal(`sign_${num}`, s.path, cx, cz, w, h, y);
}

// ------------------------------------------------------------------ props ---
function faceRot(px, pz, tx, tz) { return Math.atan2(px - tx, -(pz - tz)); }
const DOOR_HEADER_Y = 5.3; // underside of every door header in the level
const MECH_DOOR_MARGIN = 0.25; // keep the tallest mech this far under a door header

// Component-kit mech: assembleMech gives box and cylinder parts in the kit
// frame (legs on the ground, +z front). The level draws them into its material
// bags, and the requested height is reduced if needed to fit under maxTop
// (the arena door header, or a display case lid).
function mech(x, z, rot, height, opts = {}) {
  const spec = typeof opts.spec === 'string' ? MECH_ROSTER[opts.spec] : (opts.spec || MECH_ROSTER[opts.key]);
  if (!spec) throw new Error(`no kit spec for mech key ${opts.key || opts.spec}`);
  const kit = assembleMech(spec);
  const baseY = opts.baseY || 0;
  const maxTop = opts.maxTop ?? DOOR_HEADER_Y - MECH_DOOR_MARGIN;
  const scale = Math.min(height, Math.max(0.1, maxTop - baseY)) / kit.height;
  const c = Math.cos(rot), s = Math.sin(rot);
  let maxR = 0, maxY = 0;
  for (const b of kit.boxes) {
    const wx = x + (b.x * c - b.z * s) * scale;
    const wz = z + (b.x * s + b.z * c) * scale;
    obox(B(b.mat), wx, b.y * scale + baseY, wz, b.w * scale, b.h * scale, b.d * scale, rot + b.yaw);
    // turning radius to the far box corners
    const bc = Math.cos(b.yaw), bs = Math.sin(b.yaw);
    for (const lx of [-b.w / 2, b.w / 2]) for (const lz of [-b.d / 2, b.d / 2]) {
      const rr = Math.hypot((b.x + lx * bc - lz * bs) * scale, (b.z + lx * bs + lz * bc) * scale);
      if (rr > maxR) maxR = rr;
    }
    if ((b.y + b.h) * scale + baseY > maxY) maxY = (b.y + b.h) * scale + baseY;
  }
  for (const k of kit.cyls) {
    const wx = x + (k.x * c - k.z * s) * scale;
    const wz = z + (k.x * s + k.z * c) * scale;
    solidCyl(B(k.mat), wx, wz, k.r * scale, k.y0 * scale + baseY, k.y1 * scale + baseY, k.segs || 16);
    const rr = (Math.hypot(k.x, k.z) + k.r) * scale;
    if (rr > maxR) maxR = rr;
    if (k.y1 * scale + baseY > maxY) maxY = k.y1 * scale + baseY;
  }
  COL.mechs.push({ key: opts.key || 'mech', x: r2(x), z: r2(z), height: r2(maxY), radius: r2(maxR), parts: kit.parts.length });
}


function targetDummy(x, z, rot = 0, accent = 'hazard') {
  solidCyl(B('metal_dark'), x, z, 0.55, 0, 0.16, 14);
  obox(B('metal_dark'), x, 0.16, z, 0.24, 1.7, 0.24, rot);
  obox(B(accent), x, 1.1, z, 1.25, 1.05, 0.38, rot);
  obox(B('crate_dark'), x, 2.1, z, 0.55, 0.52, 0.45, rot);
  for (const s of [-1, 1]) {
    const c = Math.cos(rot), sn = Math.sin(rot);
    const lx = s * 0.82, lz = 0.16;
    obox(B('metal_dark'), x + lx * c - lz * sn, 1.45, z + lx * sn + lz * c, 0.9, 0.22, 0.22, rot);
  }
  ringUp(B(accent), x, z, 0.8, 0.95, 0.03, 18);
}

function crateStack(x, z, rot = 0, rows = 2, cols = 2, layers = 2, baseSize = 1.25) {
  B('metal_dark').box(x - cols * baseSize * 0.55, 0, z - rows * baseSize * 0.55, x + cols * baseSize * 0.55, 0.14, z + rows * baseSize * 0.55);
  for (let l = 0; l < layers; l++) {
    for (let i = 0; i < cols; i++) for (let j = 0; j < rows; j++) {
      if (l > 0 && ((i + j + l) % 3 === 2)) continue;
      const s = baseSize * (0.9 - l * 0.05);
      const lx = (i - (cols - 1) / 2) * baseSize * 1.02;
      const lz = (j - (rows - 1) / 2) * baseSize * 1.02;
      const c = Math.cos(rot), sn = Math.sin(rot);
      const wx = x + lx * c - lz * sn, wz = z + lx * sn + lz * c;
      const b = ((i + j + l) % 3 === 0) ? 'crate' : 'crate_dark';
      obox(B(b), wx, 0.15 + l * baseSize * 0.86, wz, s, baseSize * 0.82, s, rot + ((i + j) % 2 ? 0.05 : -0.04));
      obox(B('metal_dark'), wx, 0.15 + l * baseSize * 0.86 + baseSize * 0.38, wz, s * 1.02, 0.12, s * 1.02, rot);
    }
  }
}

function shelfUnit(x, z, rot, w = 5.5, d = 1.4, h = 4.5, levels = 3, crateBag = 'crate') {
  const c = Math.cos(rot), s = Math.sin(rot);
  for (const ix of [-1, 1]) for (const iz of [-1, 1]) {
    const lx = ix * (w / 2 - 0.15), lz = iz * (d / 2 - 0.12);
    obox(B('metal_dark'), x + lx * c - lz * s, 0, z + lx * s + lz * c, 0.16, h, 0.16, rot);
  }
  for (let l = 0; l < levels; l++) {
    const y = 0.22 + l * (h - 0.4) / levels;
    obox(B('metal_dark'), x, y, z, w, 0.13, d, rot);
    const n = Math.max(2, Math.floor(w / 1.6));
    for (let i = 0; i < n; i++) {
      if ((i + l) % 4 === 3) continue;
      const lx = (i - (n - 1) / 2) * (w / n) * 0.9;
      const lz = ((i + l) % 2 ? 0.14 : -0.1);
      const bw = (w / n) * 0.72, bh = 0.85 + ((i + l) % 3) * 0.12;
      obox(B((i + l) % 3 === 0 ? crateBag : 'crate_dark'), x + lx * c - lz * s, y + 0.15, z + lx * s + lz * c, bw, bh, d * 0.62, rot + ((i % 2) ? 0.04 : -0.03));
    }
  }
  obox(B('hazard'), x, h, z, w, 0.12, 0.14, rot);
}

function gantry(cx, cz, spanX = 8.5, spanZ = 8.5, h = 5.6, accent = 'hazard') {
  for (const sx of [-1, 1]) for (const sz of [-1, 1]) {
    const px = cx + sx * spanX / 2, pz = cz + sz * spanZ / 2;
    obox(B('metal_dark'), px, 0, pz, 0.55, h, 0.55);
    obox(B(accent), px, 0.35, pz, 0.63, 0.45, 0.63);
    obox(B('metal_dark'), px, 0, pz, 0.9, 0.28, 0.9);
  }
  for (const sz of [-1, 1]) {
    const z = cz + sz * spanZ / 2;
    B('metal').box(cx - spanX / 2 - 0.35, h, z - 0.3, cx + spanX / 2 + 0.35, h + 0.42, z + 0.3);
    B(accent).box(cx - spanX / 2 - 0.35, h + 0.2, z - 0.32, cx + spanX / 2 + 0.35, h + 0.3, z + 0.32);
  }
  for (const sx of [-1, 1]) {
    const px = cx + sx * spanX / 2;
    B('metal').box(px - 0.3, h + 0.42, cz - spanZ / 2 - 0.35, px + 0.3, h + 0.72, cz + spanZ / 2 + 0.35);
  }
  const hx = cx + spanX * 0.3;
  obox(B('metal_dark'), hx, h + 0.12, cz, 1.45, 0.55, 1.15);
  B('metal').box(hx - 0.09, 3.2, cz - 0.09, hx + 0.09, h + 0.2, cz + 0.09);
  obox(B('mech_hazard'), hx, 2.75, cz, 0.55, 0.5, 0.55);
  obox(B('lamp'), cx - spanX * 0.18, h - 0.55, cz, 0.55, 0.3, 0.55);
  obox(B('lamp'), cx + spanX * 0.18, h - 0.55, cz, 0.55, 0.3, 0.55);
}

function crane(x, z, rot, reach = 9.5, accent = 'hazard') {
  const c = Math.cos(rot), s = Math.sin(rot);
  const P = (lx, lz) => [x + lx * c - lz * s, z + lx * s + lz * c];
  solidCyl(B('metal_dark'), x, z, 1.15, 0, 0.5, 20);
  solidCyl(B(accent), x, z, 0.98, 0.5, 0.68, 20);
  obox(B('metal_dark'), x, 0.68, z, 0.78, 3.9, 0.78, rot);
  obox(B('metal'), x, 3.0, z, 0.86, 0.18, 0.86, rot);
  obox(B('hazard'), x, 1.2, z, 0.82, 0.34, 0.82, rot);
  const [jx, jz] = P(0.9, 0);
  obox(B('metal_dark'), jx, 4.45, jz, 1.85, 1.15, 1.7, rot);
  obox(B('screen'), jx, 4.95, jz, 0.06, 0.5, 0.9, rot);
  obox(B('lamp'), jx, 5.62, jz, 0.5, 0.14, 0.5, rot);
  // jib arm, counterweight and cable
  const [bx, bz] = P(1.6 + reach / 2 - 1.3, 0);
  obox(B('metal_dark'), bx, 4.95, bz, reach + 2.6, 0.42, 0.46, rot);
  const [tx, tz] = P(1.4, 0);
  obox(B('hazard'), tx, 5.0, tz, reach + 1.8, 0.18, 0.5, rot);
  const [kx, kz] = P(-1.1, 0);
  obox(B('metal_dark'), kx, 4.55, kz, 2.0, 0.85, 1.1, rot);
  const [cwx, cwz] = P(-1.75, 0);
  obox(B('hazard'), cwx, 4.62, cwz, 0.5, 0.7, 1.18, rot);
  const [hx, hz] = P(1.6 + reach * 0.72, 0);
  obox(B('metal_dark'), hx, 4.72, hz, 0.72, 0.42, 0.6, rot);
  B('metal').box(hx - 0.05, 2.5, hz - 0.05, hx + 0.05, 4.9, hz + 0.05);
  obox(B('mech_hazard'), hx, 1.85, hz, 0.6, 0.68, 0.6, rot);
  obox(B('lamp'), hx, 1.7, hz, 0.26, 0.2, 0.26, rot);
}

function hoverDrone(x, z, y = 3.2, rot = 0, accent = 'trim_3') {
  obox(B('metal_dark'), x, y, z, 0.95, 0.34, 0.72, rot);
  obox(B(accent), x, y + 0.17, z, 0.5, 0.13, 0.4, rot);
  const c = Math.cos(rot), s = Math.sin(rot);
  for (const [lx, lz] of [[-0.78, -0.5], [0.78, -0.5], [-0.78, 0.5], [0.78, 0.5]]) {
    obox(B('metal'), x + lx * c - lz * s, y + 0.16, z + lx * s + lz * c, 0.72, 0.06, 0.13, rot);
  }
  obox(B('spark'), x, y - 0.24, z, 0.2, 0.14, 0.2, rot);
}

function weaponRack(x, z, rot, accent = 'trim_9') {
  const c = Math.cos(rot), s = Math.sin(rot);
  const P = (lx, lz) => [x + lx * c - lz * s, z + lx * s + lz * c];
  for (const sx of [-1, 1]) {
    const [px, pz] = P(sx * 1.4, 0);
    obox(B('metal_dark'), px, 0, pz, 0.14, 2.6, 0.45, rot);
    obox(B('hazard'), px, 2.6, pz, 0.18, 0.12, 0.5, rot);
  }
  obox(B('metal_dark'), x, 0.35, z, 2.95, 0.12, 0.42, rot);
  obox(B('metal_dark'), x, 1.45, z, 2.95, 0.1, 0.38, rot);
  for (let i = 0; i < 5; i++) {
    const [px, pz] = P((i - 2) * 0.5, 0.06);
    obox(B('metal_dark'), px, 0.47, pz, 0.14, 1.85, 0.16, rot);
    obox(B('mech_dark'), px, 1.35, pz, 0.42, 0.24, 0.2, rot);
    obox(B(accent), px, 2.25, pz, 0.2, 0.35, 0.18, rot);
  }
}

function warehouseLoader(x, z, rot) {
  const c = Math.cos(rot), s = Math.sin(rot);
  const P = (lx, lz) => [x + lx * c - lz * s, z + lx * s + lz * c];
  obox(B('metal_dark'), x, 0.18, z, 1.15, 0.55, 2.2, rot);
  obox(B('hazard'), x, 0.73, z, 1.2, 0.18, 2.25, rot);
  const [mx, mz] = P(0, 1.12);
  obox(B('metal_dark'), mx, 0.2, mz, 0.14, 3.35, 0.14, rot);
  obox(B('metal'), mx, 0.28, mz, 0.9, 0.12, 0.12, rot);
  for (const lx of [-0.48, 0.48]) {
    const [px, pz] = P(lx, 0.95);
    obox(B('crate_dark'), px, 0.15, pz, 0.32, 0.4, 0.62, rot);
    obox(B('metal_dark'), px, 0.35, pz, 0.34, 0.08, 0.64, rot);
  }
  const [cbx, cbz] = P(0, -0.35);
  obox(B('metal_dark'), cbx, 0.76, cbz, 0.82, 0.65, 0.95, rot);
  obox(B('glass'), cbx, 1.41, cbz, 0.72, 0.55, 0.82, rot);
  obox(B('metal_dark'), cbx, 1.98, cbz, 0.85, 0.1, 0.95, rot);
  obox(B('lamp'), cbx, 2.1, cbz, 0.4, 0.1, 0.2, rot);
  const [fx, fz] = P(0, 1.72);
  obox(B('metal'), fx, 0.22, fz, 1.05, 0.08, 0.95, rot);
  obox(B('crate_metal'), fx, 0.3, fz, 0.9, 0.7, 0.75, rot);
}

function officeChair(x, z, rot, accent = 'trim_7') {
  const c = Math.cos(rot), s = Math.sin(rot);
  const P = (lx, lz) => [x + lx * c - lz * s, z + lx * s + lz * c];
  obox(B('metal_dark'), x, 0, z, 0.95, 0.14, 0.95, rot);
  const [bx, bz] = P(0, -0.02); obox(B('metal_dark'), bx, 0.14, bz, 0.22, 0.55, 0.22, rot);
  obox(B('mech_dark'), x, 0.66, z, 0.95, 0.18, 0.9, rot);
  const [px, pz] = P(0, 0.05); obox(B('mech_dark'), px, 0.84, pz, 0.88, 0.16, 0.82, rot);
  const [kx, kz] = P(0, 0.42); obox(B(accent), kx, 0.86, kz, 0.76, 0.13, 0.16, rot);
  const [rx, rz] = P(0, -0.45);
  obox(B('mech_dark'), rx, 0.84, rz, 0.95, 0.9, 0.18, rot);
  obox(B(accent), rx, 1.72, rz, 0.82, 0.16, 0.22, rot);
}

// ----------------------------------------------------------------- trusses ---
function trussX(x0, x1, z, num, lamps = [0.28, 0.72]) {
  B('metal_dark').box(x0, 5.65, z - 0.13, x1, 5.97, z + 0.13);
  B(`trim_${num}`).box(x0, 5.71, z - 0.15, x1, 5.77, z + 0.15);
  for (const t of lamps) {
    const lx = x0 + (x1 - x0) * t;
    obox(B('metal_dark'), lx, 5.42, z, 0.6, 0.16, 0.6);
    obox(B('lamp'), lx, 5.28, z, 0.36, 0.14, 0.36);
  }
}
function trussZ(z0, z1, x, num, lamps = [0.3, 0.7]) {
  B('metal_dark').box(x - 0.13, 5.65, z0, x + 0.13, 5.97, z1);
  B(`trim_${num}`).box(x - 0.15, 5.71, z0, x + 0.15, 5.77, z1);
  for (const t of lamps) {
    const lz = z0 + (z1 - z0) * t;
    obox(B('metal_dark'), x, 5.42, lz, 0.6, 0.16, 0.6);
    obox(B('lamp'), x, 5.28, lz, 0.36, 0.14, 0.36);
  }
}

// ------------------------------------------------------------ WorldSmith map ---
// The layout of this 3D level comes from the map generated on worldsmith.io:
//   worldsmith/mecha-depot/raw/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.json
// Rooms, doors, hall and stairs are read from mapDefinition.objects. Grid units
// become metres with S; the centre of room 1 is the world origin.
const MAP_FILE = 'worldsmith/mecha-depot/raw/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.json';
const MAP_RAW = JSON.parse(fs.readFileSync(MAP_FILE, 'utf8'));
const MAP_DEF = Object.values(MAP_RAW.data.items).find((it) => it.type === 'procgenPreview').content.mapDefinition;
const S = 5.0;                 // metres per WorldSmith map grid unit (1 unit door = 4.8 m)
const ORG = { x: 23, y: 16 };  // centre of room 1 in map units
const mx = (gx) => (gx - ORG.x) * S;
const mz = (gy) => (gy - ORG.y) * S;
const MAP_LABEL = {};
for (const o of MAP_DEF.objects) if (o.kind === 'text' && o.meta?.generatedLabel && o.meta.roomId != null) MAP_LABEL[o.meta.roomId] = Number(o.text);
const ROOMS = [];
const CONNS = [];
for (const o of MAP_DEF.objects) {
  if (o.kind !== 'shape') continue;
  if (/^room-\d+$/.test(o.id)) {
    const idx = Number(o.id.slice(5));
    const x0 = mx(o.x), x1 = mx(o.x + o.w), z0 = mz(o.y), z1 = mz(o.y + o.h);
    ROOMS.push({ idx, num: MAP_LABEL[idx] ?? idx + 1, circle: o.shapeType === 'polygon', x0, x1, z0, z1, cx: (x0 + x1) / 2, cz: (z0 + z1) / 2, halfW: (x1 - x0) / 2, halfD: (z1 - z0) / 2 });
  } else {
    const c = { id: o.id, x0: mx(o.x), x1: mx(o.x + o.w), z0: mz(o.y), z1: mz(o.y + o.h) };
    if (o.id === 'dungeon-entrance-stairs') c.kind = 'stairs';
    else if (/^door-/.test(o.id)) { c.kind = 'door'; c.type = o.meta?.doorType || 'open'; }
    else if (/^hall-/.test(o.id)) c.kind = 'hall';
    else continue;
    CONNS.push(c);
  }
}
ROOMS.sort((a, b) => a.num - b.num);
const ROOM = Object.fromEntries(ROOMS.map((r) => [r.num, r]));
const mapX0 = Math.min(...ROOMS.map((r) => r.x0), ...CONNS.map((c) => c.x0));
const mapX1 = Math.max(...ROOMS.map((r) => r.x1), ...CONNS.map((c) => c.x1));
const mapZ0 = Math.min(...ROOMS.map((r) => r.z0), ...CONNS.map((c) => c.z0));
const mapZ1 = Math.max(...ROOMS.map((r) => r.z1), ...CONNS.map((c) => c.z1));
const FOOT = { x0: Math.floor(mapX0 - 2), x1: Math.ceil(mapX1 + 2), z0: Math.floor(mapZ0 - 2), z1: Math.ceil(mapZ1 + 2), ch: 8 };

// --------------------------------------------------------------- ground & slabs ---
function buildBase() {
  upQuad(B('ground'), -260, -220, 280, 190, -0.55);
  B('concrete').box(FOOT.x0 - 0.6, -0.55, FOOT.z0 - 0.6, FOOT.x1 + 0.6, -0.02, FOOT.z1 + 0.6);
  for (const r of ROOMS) {
    if (r.circle) discUp(B(`floor_${r.num}`), r.cx, r.cz, r.halfW + 0.06, 0.006, 96);
    else upQuad(B(`floor_${r.num}`), r.x0, r.z0, r.x1, r.z1, 0.006);
  }
  for (const c of CONNS) if (c.kind !== 'stairs') upQuad(B('corridor_floor'), c.x0, c.z0, c.x1, c.z1, 0.010);
}

// ------------------------------------------------------------------- walls ---
function rectHoles(room, axis, coord) {
  const holes = [];
  for (const c of CONNS) {
    const eps = 0.06;
    if (axis === 'x') {
      if (c.z0 - eps > coord || c.z1 + eps < coord) continue;
      const a = Math.max(c.x0, room.x0), b = Math.min(c.x1, room.x1);
      if (b - a > 0.2) holes.push([a, b]);
    } else {
      if (c.x0 - eps > coord || c.x1 + eps < coord) continue;
      const a = Math.max(c.z0, room.z0), b = Math.min(c.z1, room.z1);
      if (b - a > 0.2) holes.push([a, b]);
    }
  }
  return holes;
}
function circleOpenings(room, r) {
  const N = 1440, step = (2 * Math.PI) / N;
  const flags = [];
  for (let i = 0; i < N; i++) {
    const a = -Math.PI + (i + 0.5) * step;
    const px = room.cx + Math.cos(a) * r, pz = room.cz + Math.sin(a) * r;
    flags.push(CONNS.some((c) => px >= c.x0 - 0.03 && px <= c.x1 + 0.03 && pz >= c.z0 - 0.03 && pz <= c.z1 + 0.03));
  }
  const start = flags.indexOf(false);
  if (start < 0) return [{ a0: 0, a1: 2 * Math.PI }];
  const runs = [];
  let cur = null;
  for (let k = 0; k < N; k++) {
    const i = (start + k) % N;
    if (!flags[i]) { if (cur) { runs.push(cur); cur = null; } continue; }
    let a = -Math.PI + (i + 0.5) * step;
    if (!cur) cur = { a0: a, a1: a };
    else { while (a < cur.a0) a += 2 * Math.PI; cur.a1 = a; }
  }
  if (cur) runs.push(cur);
  return runs.map((o) => ({ a0: o.a0 - step * 0.5, a1: o.a1 + step * 0.5 }));
}
function arcRuns(open) {
  const os = open.slice().sort((p, q) => p.a0 - q.a0);
  const out = [];
  for (let i = 0; i < os.length; i++) {
    const a0 = os[i].a1, a1 = i + 1 < os.length ? os[i + 1].a0 : os[0].a0 + 2 * Math.PI;
    if (a1 - a0 > 0.02) out.push([a0, a1]);
  }
  return out;
}
function circleWalls(room, n) {
  const r = room.halfW;
  const open = circleOpenings(room, r);
  for (const [a0, a1] of arcRuns(open)) {
    arcWall(B('wall'), room.cx, room.cz, r, a0, a1, T, 0, H);
    arcWall(B('metal_dark'), room.cx, room.cz, r, a0, a1, T + 0.12, H, H + 0.14);
    arcWall(B(`trim_${n}`), room.cx, room.cz, r, a0, a1, T + 0.16, 0.18, 0.42);
    arcWall(B('pipe'), room.cx, room.cz, r - T / 2 - 0.06, a0 + 0.01, a1 - 0.01, 0.12, 4.52, 4.68);
    arcWall(B('pipe'), room.cx, room.cz, r + T / 2 + 0.06, a0 + 0.01, a1 - 0.01, 0.12, 4.52, 4.68);
    const count = Math.max(1, Math.floor(((a1 - a0) * r) / 3.7));
    for (let k = 1; k < count; k++) {
      const a = a0 + ((a1 - a0) * k) / count;
      const ca = Math.cos(a), sa = Math.sin(a);
      obox(B('panel'), room.cx + r * ca, 0.15, room.cz + r * sa, T + 0.18, H - 0.5, 0.24, a);
      if (k % 2 === 0) {
        obox(B('lamp'), room.cx + (r - T / 2 - 0.16) * ca, 3.9, room.cz + (r - T / 2 - 0.16) * sa, 0.12, 0.16, 0.34, a);
        obox(B('lamp'), room.cx + (r + T / 2 + 0.16) * ca, 3.9, room.cz + (r + T / 2 + 0.16) * sa, 0.12, 0.16, 0.34, a);
      }
    }
  }
  for (const o of open) {
    for (const a of [o.a0, o.a1]) {
      const ca = Math.cos(a), sa = Math.sin(a);
      obox(B('metal_dark'), room.cx + r * ca, 0, room.cz + r * sa, T + 0.34, H, 0.42, a);
      obox(B('hazard'), room.cx + r * ca, 0.35, room.cz + r * sa, T + 0.4, 0.7, 0.5, a);
    }
    arcWall(B('metal_dark'), room.cx, room.cz, r, o.a0, o.a1, T + 0.26, 5.4, 5.9);
    arcWall(B('hazard'), room.cx, room.cz, r, o.a0 + 0.006, o.a1 - 0.006, T + 0.3, 5.46, 5.58);
    arcWall(B(`trim_${n}`), room.cx, room.cz, r, o.a0 + 0.012, o.a1 - 0.012, T + 0.3, 5.62, 5.76);
  }
}
function buildWalls() {
  for (const r of ROOMS) {
    if (r.circle) { circleWalls(r, r.num); continue; }
    const top = rectHoles(r, 'x', r.z0), bottom = rectHoles(r, 'x', r.z1);
    const left = rectHoles(r, 'z', r.x0), right = rectHoles(r, 'z', r.x1);
    axisWall('x', r.z0, r.x0 - T / 2, r.x1 + T / 2, top, r.num);
    axisWall('x', r.z1, r.x0 - T / 2, r.x1 + T / 2, bottom, r.num);
    axisWall('z', r.x0, r.z0 - T / 2, r.z1 + T / 2, left, r.num);
    axisWall('z', r.x1, r.z0 - T / 2, r.z1 + T / 2, right, r.num);
  }
  // short passage walls beside every door and hall, so each link is a doorway tunnel
  for (const c of CONNS) {
    if (c.kind === 'stairs') continue;
    const alongX = (c.x1 - c.x0) >= (c.z1 - c.z0);
    const accent = c.type === 'locked' ? 'trim_3' : 'trim_2';
    const yTop = 5.3;
    const jamb = (x0, z0, x1, z1) => {
      B('wall_dark').box(x0, 0, z0, x1, yTop, z1);
      B('metal_dark').box(x0 - 0.05, yTop, z0 - 0.05, x1 + 0.05, yTop + 0.16, z1 + 0.05);
      B(accent).box(x0 - 0.04, 2.2, z0 - 0.04, x1 + 0.04, 2.32, z1 + 0.04);
    };
    if (alongX) { jamb(c.x0, c.z0 - T, c.x1, c.z0); jamb(c.x0, c.z1, c.x1, c.z1 + T); }
    else { jamb(c.x0 - T, c.z0, c.x0, c.z1); jamb(c.x1, c.z0, c.x1 + T, c.z1); }
  }
}
function buildStairs() {
  const s = CONNS.find((c) => c.kind === 'stairs');
  if (!s) return;
  const steps = 5;
  for (let i = 0; i < steps; i++) {
    const z0 = s.z0 + ((s.z1 - s.z0) * i) / steps, z1 = s.z0 + ((s.z1 - s.z0) * (i + 1)) / steps;
    const y = -((i + 1) * 0.55) / steps;
    B('concrete').box(s.x0, y - 0.3, z0, s.x1, y, z1);
    upQuad(B('hazard'), s.x0 + 0.5, z0 + 0.08, s.x1 - 0.5, z1 - 0.18, y + 0.012);
  }
  for (const x of [s.x0 - 0.2, s.x1 + 0.2]) {
    B('wall_dark').box(x - 0.22, -0.55, s.z0, x + 0.22, 0.9, s.z1);
    B('metal_dark').box(x - 0.27, 0.9, s.z0, x + 0.27, 1.04, s.z1);
  }
}

// ------------------------------------------------------------------ props ---
function displayCase(x, z, spec, height, key) {
  solidCyl(B('metal_dark'), x, z, 2.5, 0, 0.32, 28);
  solidCyl(B('trim_4'), x, z, 2.3, 0.32, 0.4, 28);
  ringUp(B('trim_4'), x, z, 2.72, 2.95, 0.022, 36);
  mech(x, z, -Math.PI / 2, height, { key: spec, spec, baseY: 0.4, maxTop: 4.92 });
  B('glass').box(x - 2.25, 0.4, z - 2.25, x - 2.12, 5.0, z + 2.25);
  B('glass').box(x - 2.12, 0.4, z - 2.25, x + 1.9, 5.0, z - 2.12);
  B('glass').box(x - 2.12, 0.4, z + 2.12, x + 1.9, 5.0, z + 2.25);
  for (const [px, pz] of [[-2.25, -2.25], [2.25, -2.25], [2.25, 2.25], [-2.25, 2.25]]) {
    B('metal_dark').box(x + px - 0.09, 0.4, z + pz - 0.09, x + px + 0.09, 5.2, z + pz + 0.09);
    B('trim_4').box(x + px - 0.11, 5.0, z + pz - 0.11, x + px + 0.11, 5.1, z + pz + 0.11);
  }
  B('metal_dark').box(x - 2.25, 5.0, z - 2.25, x + 2.25, 5.15, z - 2.12);
  B('metal_dark').box(x - 2.25, 5.0, z + 2.12, x + 2.25, 5.15, z + 2.25);
  B('metal_dark').box(x - 2.25, 5.0, z - 2.12, x - 2.12, 5.15, z + 2.12);
  B('lamp').box(x - 1.9, 4.92, z - 0.12, x + 1.9, 5.0, z + 0.12);
  if (key) placeNameplate(key, x + 3.1, z + 1.5, 2.5);
}

// ------------------------------------------------------------- the ten areas ---
function buildPit() {
  const r = ROOM[1], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  ringUp(B('trim_1'), cx, cz, 10.0, 10.6, 0.028, 84);
  ringUp(B('hazard'), cx, cz, 8.6, 8.85, 0.03, 84);
  const c = [cx - 6.4, cz + 0.4], x = [cx + 6.4, cz - 0.4];
  mech(c[0], c[1], faceRot(c[0], c[1], cx, cz), 4.6, { key: 'champion', spec: 'champion' });
  mech(x[0], x[1], faceRot(x[0], x[1], cx, cz), 4.5, { key: 'challenger', spec: 'challenger' });
  placeNameplate('champion', c[0], c[1] + 3.2, 2.6);
  placeNameplate('challenger', x[0], x[1] + 3.2, 2.6);
  crateStack(cx - hw + 3.2, cz - hd + 3.4, 0.2, 2, 2, 2, 1.3);
  crateStack(cx + hw - 3.2, cz - hd + 3.4, -0.2, 2, 2, 2, 1.3);
  crateStack(cx + hw - 3.4, cz + hd - 3.6, 0.1, 1, 2, 2, 1.25);
  hoverDrone(cx, cz - hd + 6.5, 4.4, 0, 'trim_1');
  floorSign(1, cx, cz + hd - 5.6, signs);
  for (const z of [-13.5, -4.5, 4.5, 13.5]) trussX(cx - hw + 0.8, cx + hw - 0.8, cz + z, 1, [0.25, 0.75]);
}

function buildBays() {
  const r = ROOM[2], cx = r.cx, cz = r.cz, R = r.halfW;
  ringUp(B('metal_dark'), cx, cz, 7.0, 10.6, 0.05, 108);
  ringUp(B('belt'), cx, cz, 7.5, 10.1, 0.09, 108);
  ringUp(B('hazard'), cx, cz, 7.2, 7.45, 0.10, 108);
  ringUp(B('hazard'), cx, cz, 10.15, 10.4, 0.10, 108);
  for (let i = 0; i < 12; i++) {
    const a = (i / 12) * Math.PI * 2;
    obox(B('metal_dark'), cx + 8.8 * Math.cos(a), 0.10, cz + 8.8 * Math.sin(a), 0.5, 0.1, 2.4, a);
  }
  const A = (deg) => (deg * Math.PI) / 180;
  const P = (aDeg, rr) => [cx + rr * Math.cos(A(aDeg)), cz + rr * Math.sin(A(aDeg))];
  const bay = (aDeg, spec, height, key) => {
    const br = 15.6;
    const [px, pz] = P(aDeg, br);
    solidCyl(B('metal_dark'), px, pz, 3.0, 0, 0.24, 24);
    solidCyl(B('metal'), px, pz, 2.8, 0.24, 0.3, 24);
    ringUp(B('trim_2'), px, pz, 3.2, 3.45, 0.022, 36);
    if (spec) {
      mech(px, pz, faceRot(px, pz, cx, cz), height, { key, spec });
      const [nx, nz] = P(aDeg, br - 4.1);
      placeNameplate(key, nx, nz, 2.6);
    }
  };
  bay(0, 'vanguard', 4.3, 'vanguard');
  bay(45, 'bulwark', 4.2, 'bulwark');
  bay(90, null);
  bay(135, 'ironclad', 4.35, 'ironclad');
  bay(180, null);
  bay(225, 'specter', 4.1, 'specter');
  bay(270, null);
  {
    const [dx, dz] = P(315, 15.8), a = A(315);
    solidCyl(B('metal_dark'), dx, dz, 2.5, 0, 0.3, 28);
    solidCyl(B('trim_2'), dx, dz, 2.3, 0.3, 0.37, 28);
    ringUp(B('trim_2'), dx, dz, 2.9, 3.1, 0.022, 36);
    const px = -Math.sin(a), pz = Math.cos(a);
    for (const off of [-0.8, 0.8]) {
      const lx = dx + off * px, lz = dz + off * pz;
      obox(B('metal_dark'), lx, 1.18, lz, 6.2, 0.3, 0.5, a);
      obox(B('mech_steel'), lx, 1.3, lz, 4.8, 0.16, 0.28, a);
      obox(B('screen'), lx, 1.48, lz, 4.2, 0.07, 0.1, a);
      obox(B('mech_hazard'), lx, 1.14, lz, 1.2, 0.42, 0.62, a);
      for (const t of [-2.4, 2.4]) {
        obox(B('metal_dark'), lx + t * Math.cos(a), 0.37, lz + t * Math.sin(a), 0.32, 0.86, 0.5, a);
        obox(B('hazard'), lx + t * Math.cos(a), 1.0, lz + t * Math.sin(a), 0.36, 0.14, 0.56, a);
      }
    }
    const [nx, nz] = P(315, 11.3);
    placeNameplate('tx9', nx, nz, 2.8);
  }
  {
    const bx = cx - R + 3.4, bz = cz + 0.9;
    obox(B('metal_dark'), bx, 0, bz, 1.8, 1.15, 0.9, 0.25);
    obox(B('trim_2'), bx, 1.15, bz, 1.86, 0.1, 0.95, 0.25);
    obox(B('screen'), bx, 1.26, bz, 0.8, 0.06, 0.5, 0.25);
  }
  crateStack(cx - R + 4.2, cz - 6.2, 0.1, 1, 2, 2, 1.2);
  crateStack(cx + R - 4.2, cz + 6.4, -0.15, 1, 2, 2, 1.2);
  floorSign(2, cx, cz + 17.2, signs);
  for (const dz of [-13, 0, 13]) trussX(cx - R + 2.2, cx + R - 2.2, cz + dz, 2, [0.25, 0.75]);
  for (const dx of [-12, 12]) trussZ(cz - R + 2.2, cz + R - 2.2, cx + dx, 2, [0.25, 0.75]);
}

function buildArenaDoors() {
  const r = ROOM[3], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  for (const sx of [-1, 1]) {
    const x = sx < 0 ? r.x0 : r.x1;
    const fx = sx < 0 ? x - 0.3 : x - 0.02;
    B('door_red').box(fx, 3.5, cz - 2.3, fx + 0.24, 5.32, cz + 2.3);
    B('hazard').box(fx - 0.02, 3.5, cz - 2.3, fx + 0.26, 4.02, cz - 1.95);
    B('hazard').box(fx - 0.02, 3.5, cz + 1.95, fx + 0.26, 4.02, cz + 2.3);
    B('hazard').box(fx - 0.02, 4.8, cz - 2.3, fx + 0.26, 5.05, cz + 2.3);
    for (const sz of [-1, 1]) obox(B('lamp'), x, 5.0, cz + sz * 3.0, 0.3, 0.22, 0.3);
  }
  for (let k = 0; k < 5; k++) {
    const xc = cx + 9 - k * 3.6;
    for (const sz of [-1, 1]) obox(B('hazard'), xc, 0.03, cz + sz * 1.15, 1.8, 0.012, 0.3, 0);
  }
  lineUp(B('trim_3'), cx - hw + 3.0, cz - 1.9, cx + hw - 3.0, cz - 1.9, 0.12, 0.024);
  lineUp(B('trim_3'), cx - hw + 3.0, cz + 1.9, cx + hw - 3.0, cz + 1.9, 0.12, 0.024);
  crateStack(cx + 14, cz - 9.5, 0.2, 1, 2, 2, 1.25);
  crateStack(cx + 16.5, cz + 9.6, -0.2, 1, 2, 2, 1.25);
  crateStack(cx - 15, cz + 9.8, 0.1, 1, 1, 2, 1.15);
  floorSign(3, cx - 5.5, cz - 9.4, signs);
  for (const x of [cx - 12, cx, cx + 12]) trussZ(cz - hd + 0.8, cz + hd - 0.8, x, 3, [0.3, 0.7]);
}

function buildGallery() {
  const r = ROOM[4], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  // door-3 (east) and door-7 (west) share the z = 0..5 line, so keep that strip clear:
  // display cases line the south wall and shelves line the north wall.
  const gz = cz - hd + 4.2;
  displayCase(cx - 10.5, gz, 'vanguard', 4.2, 'vanguard');
  displayCase(cx - 3.5, gz, 'specter', 4.1, 'specter');
  displayCase(cx + 3.5, gz, 'bulwark', 4.3, 'bulwark');
  displayCase(cx + 10.5, gz, 'ironclad', 4.35, 'ironclad');
  shelfUnit(cx - 6.5, cz + hd - 1.4, 0, 7.0, 1.4, 4.4, 3, 'crate');
  shelfUnit(cx + 2.5, cz + hd - 1.4, 0, 7.0, 1.4, 4.4, 3, 'crate_metal');
  crateStack(cx + hw - 3.0, cz + hd - 3.2, 0.1, 2, 1, 2, 1.2);
  for (const z of [cz + 4.2, cz + 7.6]) {
    const kx = cx + hw - 3.2;
    solidCyl(B('metal_dark'), kx, z, 0.45, 0, 0.35, 14);
    solidCyl(B('metal'), kx, z, 0.24, 0.35, 1.35, 10);
    obox(B('screen'), kx, 1.2, z, 0.08, 0.42, 0.72, Math.PI / 2);
    obox(B('trim_4'), kx, 1.62, z, 0.3, 0.1, 0.8, Math.PI / 2);
  }
  floorSign(4, cx + 3.0, cz, signs);
  for (const x of [cx - 8, cx, cx + 8]) trussZ(cz - hd + 0.8, cz + hd - 0.8, x, 4, [0.3, 0.7]);
}

function buildConstruction() {
  const r = ROOM[5], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  const base = (x, z, rad, key, col) => {
    solidCyl(B('metal_dark'), x, z, rad, 0, 0.28, 24);
    solidCyl(B('metal'), x, z, rad - 0.12, 0.28, 0.34, 24);
    ringUp(B(`trim_${col}`), x, z, rad - 0.6, rad - 0.4, 0.348, 36);
    if (key) placeNameplate(key, x, z + rad + 0.8, 2.6);
  };
  const gx = cx - hw + 9.8, gz = cz - 5.6;
  gantry(gx, gz, 9.0, 9.0, 4.9, 'hazard');
  base(gx, gz, 2.4, 'chimera', 5);
  mech(gx, gz, faceRot(gx, gz, cx - hw + 14, cz + 4), 4.45, { key: 'chimera', spec: 'chimera', baseY: 0.36 });
  const col = [cx - 3.5, cz - 2.4], ph = [cx + 8.0, cz - 4.0];
  base(col[0], col[1], 2.7, 'colossus', 5);
  mech(col[0], col[1], faceRot(col[0], col[1], cx - 8, cz + 5), 4.6, { key: 'colossus', spec: 'colossus', baseY: 0.36 });
  base(ph[0], ph[1], 2.3, 'phantom', 5);
  mech(ph[0], ph[1], faceRot(ph[0], ph[1], cx - 8, cz + 5), 4.2, { key: 'phantom', spec: 'phantom', baseY: 0.36 });
  shelfUnit(cx - 15.5, cz + hd - 1.5, 0, 8.0, 1.4, 3.8, 3, 'crate_metal');
  shelfUnit(cx - 2.5, cz + hd - 1.5, 0, 7.0, 1.4, 3.8, 3, 'crate');
  crateStack(cx + 13.5, cz + hd - 3.2, 0.2, 2, 1, 2, 1.25);
  crateStack(cx - hw + 8.0, cz + hd - 3.4, 0.1, 1, 2, 2, 1.15);
  obox(B('metal_dark'), cx - 10.4, 0, cz + 6.8, 2.0, 1.05, 1.1, 0.25);
  obox(B('trim_5'), cx - 10.4, 1.05, cz + 6.8, 2.06, 0.1, 1.15, 0.25);
  obox(B('screen'), cx - 10.3, 1.15, cz + 6.9, 0.6, 0.06, 0.45, 0.25);
  obox(B('spark'), gx + 1.9, 1.7, gz + 1.7, 0.3, 0.3, 0.3);
  obox(B('spark'), gx + 2.3, 1.2, gz + 1.4, 0.22, 0.22, 0.22);
  floorSign(5, cx + 9.5, cz + 10.2, signs);
  for (const z of [-14.5, -5.0, 4.5, 14.0]) trussX(cx - hw + 1.0, cx + hw - 1.0, cz + z, 5, [0.25, 0.75]);
}

function buildMaintenance() {
  const r = ROOM[6], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  const gx = cx - 3.0, gz = cz - 11.0;
  gantry(gx, gz, 9.0, 9.0, 4.9, 'hazard');
  mech(gx, gz, faceRot(gx, gz, cx + 8, cz), 4.4, { key: 'hammermill', spec: 'hammermill' });
  placeNameplate('hammermill', gx, gz + 4.4, 2.6);
  const sx = cx + 6.2, sz = cz - 4.4;
  solidCyl(B('metal_dark'), sx, sz, 2.2, 0, 0.28, 24);
  solidCyl(B('trim_6'), sx, sz, 2.02, 0.28, 0.35, 24);
  mech(sx, sz, 0.5, 3.5, { key: 'stripped', spec: 'stripped', baseY: 0.28 });
  placeNameplate('stripped', sx, sz + 2.9, 2.3);
  for (const [ox, oz] of [[0, 0], [1.25, 0.25], [0.45, 1.25]]) {
    const dx = cx - hw + 3.2 + ox, dz = cz - hd + 5.2 + oz;
    solidCyl(B('metal_dark'), dx, dz, 0.5, 0, 1.3, 16);
    solidCyl(B('trim_6'), dx, dz, 0.52, 0.55, 0.67, 16);
    solidCyl(B('metal'), dx, dz, 0.42, 1.3, 1.37, 16);
  }
  shelfUnit(cx - hw + 1.5, cz + 2.0, Math.PI / 2, 7.5, 1.4, 4.3, 3, 'crate_metal');
  crateStack(cx + hw - 2.8, cz + hd - 3.4, 0.15, 1, 2, 2, 1.2);
  crateStack(cx - hw + 3.4, cz + hd - 3.6, -0.2, 2, 1, 2, 1.2);
  obox(B('metal_dark'), cx + hw - 2.6, 0, cz + 3.6, 1.7, 1.05, 1.0, 0.3);
  obox(B('trim_6'), cx + hw - 2.6, 1.05, cz + 3.6, 1.75, 0.1, 1.05, 0.3);
  obox(B('screen'), cx + hw - 2.5, 1.15, cz + 3.7, 0.55, 0.06, 0.42, 0.3);
  obox(B('spark'), gx + 1.9, 1.75, gz + 1.6, 0.3, 0.3, 0.3);
  obox(B('spark'), gx + 2.3, 1.25, gz + 1.3, 0.22, 0.22, 0.22);
  floorSign(6, cx + 2.8, cz + 15.5, signs);
  for (const z of [-14.5, -5.0, 4.5, 14.0]) trussX(cx - hw + 1.0, cx + hw - 1.0, cz + z, 6, [0.25, 0.75]);
}

function buildStaging() {
  const r = ROOM[7], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  crane(cx - 10.5, cz - hd + 5.0, 1.25, 10.5, 'hazard');
  crane(cx, cz - hd + 4.2, 1.48, 10.5, 'hazard');
  crane(cx + 10.5, cz - hd + 5.2, 1.92, 10.5, 'hazard');
  mech(cx - 7.5, cz + 3.6, 0.05, 4.6, { key: 'stagedA', spec: 'sawfiend' });
  mech(cx + 6.0, cz + 3.4, -0.05, 4.5, { key: 'stagedB', spec: 'firestorm' });
  obox(B('crate_metal'), cx + hw - 4.0, 0, cz - hd + 3.0, 5.6, 2.6, 2.6, 0);
  obox(B('hazard'), cx + hw - 4.0, 2.6, cz - hd + 3.0, 5.64, 0.15, 2.64, 0);
  crateStack(cx - hw + 3.6, cz - hd + 3.2, 0.2, 1, 2, 2, 1.3);
  crateStack(cx + hw - 3.2, cz + hd - 3.4, -0.25, 2, 2, 2, 1.3);
  crateStack(cx - hw + 3.4, cz + hd - 3.6, 0.1, 1, 2, 2, 1.2);
  obox(B('metal_dark'), cx - hw + 5.0, 0, cz + 0.4, 2.4, 0.6, 1.4, 0.1);
  obox(B('hazard'), cx - hw + 5.0, 0.6, cz + 0.4, 2.44, 0.14, 1.44, 0.1);
  obox(B('crate_metal'), cx - hw + 5.0, 0.74, cz + 0.4, 1.6, 0.9, 1.0, 0.1);
  floorSign(7, cx, cz + hd - 4.6, signs);
  for (const z of [-11.5, -4.0, 3.5, 11.0]) trussX(cx - hw + 1.0, cx + hw - 1.0, cz + z, 7, [0.25, 0.75]);
}

function buildPracticeLane() {
  const r = ROOM[8], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  const lanes = [-7.2, 0, 7.2];
  for (const dz of lanes) {
    for (const e of [-1.55, 1.55]) lineUp(B('hazard'), cx - hw + 3.4, cz + dz + e, cx + hw - 3.0, cz + dz + e, 0.12, 0.022);
    for (const x of [cx - 14, cx - 4, cx + 6, cx + 14]) obox(B('trim_8'), x, 0.02, cz + dz, 0.18, 0.012, 2.6, 0);
  }
  lineUp(B('trim_8'), cx - hw + 3.2, cz - 9.6, cx - hw + 3.2, cz + 9.6, 0.12, 0.024);
  for (const dz of lanes) targetDummy(cx - hw + 5.6, cz + dz, Math.PI / 2, 'trim_8');
  const tx = cx - 5.6, tz = cz;
  mech(tx, tz, Math.PI / 2, 4.3, { key: 'training', spec: 'training' });
  placeNameplate('training', tx, tz + 2.9, 2.4);
  crateStack(cx + hw - 3.0, cz - hd + 3.2, 0.15, 1, 2, 2, 1.15);
  crateStack(cx + hw - 3.2, cz + hd - 3.4, -0.15, 1, 1, 2, 1.15);
  crateStack(cx - 12.0, cz - hd + 2.8, 0.1, 1, 2, 2, 1.1);
  floorSign(8, cx + 8.5, cz + hd - 4.2, signs);
  for (const x of [cx - hw + 4.0, cx - 7.0, cx + 3.0, cx + hw - 4.0]) trussZ(cz - hd + 0.9, cz + hd - 0.9, x, 8, [0.28, 0.72]);
}

function buildArmory() {
  const r = ROOM[9], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  for (const x of [cx - 13.5, cx - 7.5, cx - 1.5, cx + 4.5]) weaponRack(x, cz - hd + 2.4, 0, 'trim_9');
  for (const bx of [cx - 13.0, cx - 6.0, cx + 1.0]) {
    const bz = cz + 3.2;
    B('metal_dark').box(bx - 2.3, 0, bz - 0.75, bx + 2.3, 1.0, bz + 0.75);
    B('metal').box(bx - 2.4, 1.0, bz - 0.82, bx + 2.4, 1.1, bz + 0.82);
    obox(B('screen'), bx - 1.3, 1.12, bz, 0.85, 0.07, 0.55);
    obox(B('crate_dark'), bx + 0.7, 1.12, bz, 0.95, 0.2, 0.5);
    obox(B('trim_9'), bx + 1.9, 1.12, bz - 0.1, 0.36, 0.3, 0.65);
  }
  shelfUnit(cx - hw + 1.6, cz - 4.2, Math.PI / 2, 6.0, 1.35, 4.2, 3, 'crate_metal');
  shelfUnit(cx - hw + 1.6, cz + 5.2, Math.PI / 2, 6.0, 1.35, 4.2, 3, 'crate_metal');
  shelfUnit(cx + hw - 1.7, cz + 4.6, -Math.PI / 2, 6.0, 1.4, 4.3, 3, 'crate_metal');
  const vgx = cx + hw - 6.4, vgz = cz - 5.6, ch = 3.6, hwv = 2.5;
  crateStack(vgx, vgz, 0.05, 2, 2, 2, 1.3);
  for (const [px, pz] of [[vgx - hwv, vgz - hwv], [vgx + hwv, vgz - hwv], [vgx + hwv, vgz + hwv], [vgx - hwv, vgz + hwv]]) {
    B('metal_dark').box(px - 0.11, 0, pz - 0.11, px + 0.11, ch, pz + 0.11);
    B('hazard').box(px - 0.13, ch, pz - 0.11, px + 0.13, ch + 0.14, pz + 0.13);
  }
  for (const y of [0.55, 1.3, 2.05, 2.8, ch - 0.05]) {
    B('metal').box(vgx - hwv, y, vgz - hwv - 0.05, vgx + hwv, y + 0.08, vgz - hwv + 0.05);
    B('metal').box(vgx - hwv, y, vgz + hwv - 0.05, vgx + hwv, y + 0.08, vgz + hwv + 0.05);
    B('metal').box(vgx - hwv - 0.05, y, vgz - hwv, vgx - hwv + 0.05, y + 0.08, vgz + hwv);
    B('metal').box(vgx + hwv - 0.05, y, vgz - hwv, vgx + hwv + 0.05, y + 0.08, vgz + hwv);
  }
  for (let k = 1; k < 5; k++) {
    const z = vgz - hwv + (2 * hwv * k) / 5;
    B('metal_dark').box(vgx - hwv - 0.04, 0, z - 0.035, vgx - hwv + 0.04, ch, z + 0.035);
    B('metal_dark').box(vgx + hwv - 0.04, 0, z - 0.035, vgx + hwv + 0.04, ch, z + 0.035);
  }
  floorSign(9, cx + 6.5, cz - hd + 4.4, signs);
  for (const x of [cx - hw + 5.0, cx - 2.0, cx + 5.0, cx + hw - 5.0]) trussZ(cz - hd + 0.9, cz + hd - 0.9, x, 9, [0.3, 0.7]);
}

function buildWarehouse() {
  const r = ROOM[10], cx = r.cx, cz = r.cz, hw = r.halfW, hd = r.halfD;
  shelfUnit(cx - hw + 1.7, cz - 8.0, Math.PI / 2, 9.5, 1.5, 4.6, 3, 'crate');
  shelfUnit(cx - hw + 1.7, cz + 9.5, Math.PI / 2, 8.0, 1.5, 4.6, 3, 'crate');
  shelfUnit(cx + hw - 1.8, cz - 5.5, -Math.PI / 2, 8.5, 1.5, 4.6, 3, 'crate');
  shelfUnit(cx + hw - 1.8, cz + 10.5, -Math.PI / 2, 6.5, 1.5, 4.6, 3, 'crate_metal');
  crateStack(cx - 4.2, cz - 6.5, 0.1, 2, 2, 2, 1.6);
  crateStack(cx + 5.4, cz - 12.0, -0.1, 2, 2, 2, 1.5);
  crateStack(cx + 3.8, cz + 3.0, 0.2, 2, 2, 2, 1.4);
  crateStack(cx - 6.8, cz + 9.0, 0.15, 1, 2, 2, 1.4);
  warehouseLoader(cx + 7.4, cz - 2.0, 0.6);
  floorSign(10, cx, cz + 14.2, signs);
  for (const z of [-14.0, -5.0, 4.0, 13.0]) trussX(cx - hw + 1.0, cx + hw - 1.0, cz + z, 10, [0.25, 0.75]);
}

// --------------------------------------------------------------- exterior ---
function buildExterior() {
  const rocks = [
    [FOOT.x0 - 9, FOOT.z0 + 4, 8.2, 4.4, 5.6, 0.3], [FOOT.x0 - 4, FOOT.z0 - 9, 5.0, 2.7, 3.9, -0.2], [FOOT.x0 - 12, FOOT.z0 - 6, 4.2, 2.4, 3.4, 0.7],
    [FOOT.x1 + 8, FOOT.z0 + 6, 8.6, 4.6, 5.6, -0.25], [FOOT.x1 + 2, FOOT.z0 - 8, 4.6, 2.6, 3.6, 0.5], [FOOT.x1 + 11, FOOT.z0 - 5, 4.0, 2.2, 3.2, 0.1],
    [FOOT.x0 - 8, FOOT.z1 + 8, 8.0, 4.3, 5.2, 0.2], [FOOT.x0 - 3, FOOT.z1 + 13, 4.8, 2.7, 3.7, -0.5], [FOOT.x0 - 12, FOOT.z1 + 2, 4.2, 2.3, 3.3, 0.8],
    [FOOT.x1 + 8, FOOT.z1 + 8, 8.4, 4.5, 5.4, -0.15], [FOOT.x1 + 2, FOOT.z1 + 12, 4.8, 2.6, 3.8, 0.4], [FOOT.x1 + 12, FOOT.z1 + 3, 4.0, 2.2, 3.2, -0.4],
    [-40, FOOT.z0 - 10, 7.0, 3.8, 4.6, 0.2], [-30, FOOT.z0 - 11, 4.0, 2.3, 3.2, -0.5], [35, FOOT.z0 - 10, 7.2, 3.9, 4.8, 0.35],
    [45, FOOT.z0 - 11, 3.8, 2.2, 3.1, -0.2], [-45, FOOT.z1 + 10, 6.8, 3.6, 4.4, -0.25], [-35, FOOT.z1 + 11, 4.0, 2.3, 3.2, 0.5],
    [40, FOOT.z1 + 10, 6.9, 3.7, 4.5, 0.2], [50, FOOT.z1 + 11, 3.8, 2.2, 3.1, -0.5], [0, FOOT.z1 + 12, 6.0, 3.2, 4.0, 0.1],
    [-8, FOOT.z1 + 13, 3.4, 2.0, 2.8, -0.4], [8, FOOT.z1 + 13, 3.5, 2.0, 2.9, 0.6],
  ];
  for (const [x, z, w, h, d, rot] of rocks) obox(B('rock'), x, -0.55, z, w, h, d, rot);
  for (const [x, z] of [[FOOT.x0 - 5, FOOT.z0 - 5], [FOOT.x1 + 5, FOOT.z0 - 5], [FOOT.x0 - 5, FOOT.z1 + 5], [FOOT.x1 + 5, FOOT.z1 + 5]]) {
    B('metal_dark').box(x - 0.45, -0.55, z - 0.45, x + 0.45, 0.2, z + 0.45);
    B('metal_dark').box(x - 0.18, 0.2, z - 0.18, x + 0.18, 9.4, z + 0.23);
    const yaw = x < (FOOT.x0 + FOOT.x1) / 2 ? 0.55 : -0.55;
    obox(B('metal_dark'), x, 9.35, z, 1.5, 0.3, 0.85, yaw);
    obox(B('lamp'), x + (x < (FOOT.x0 + FOOT.x1) / 2 ? -0.4 : 0.4), 9.18, z, 0.85, 0.12, 0.5, yaw);
  }
}

// ------------------------------------------------------------------------ build ---
const signs = await makeSigns();
await makeNameplates();

// pass 4: texture atlases (surface maps + emissive decals and glow swatches)
await buildTexAtlas(TEX, 'base', ATLAS_FILES.base);
await buildTexAtlas(TEX, 'normal', ATLAS_FILES.normal);
await buildTexAtlas(TEX, 'rough', ATLAS_FILES.rough);
const emisItems = [];
for (const [num, s] of Object.entries(signs)) emisItems.push({ key: `sign_${num}`, kind: 'image', file: s.path, w: 1024, h: 512 });
for (const [key, t] of Object.entries(PLATE_TEX)) emisItems.push({ key: `name_${key}`, kind: 'image', file: t.path, w: 512, h: 256 });
const GLOW = { screen: MATS.screen.emissive, lamp: MATS.lamp.emissive, spark: MATS.spark.emissive, trim_2_glow: MATS.trim_2_glow.emissive, door_red: MATS.door_red.emissive };
for (const n of Object.keys(ZONES)) GLOW[`trim_${n}`] = MATS[`trim_${n}`].emissive;
for (const [key, e] of Object.entries(GLOW)) emisItems.push({ key: `glow_${key}`, kind: 'color', rgb: emissiveSwatch(e) });
const EMIS_ATLAS = await buildEmissiveAtlas(emisItems, ATLAS_FILES.emissive);

buildBase();
buildWalls();
buildStairs();
buildExterior();
buildPit();
buildBays();
buildArenaDoors();
buildGallery();
buildConstruction();
buildMaintenance();
buildStaging();
buildPracticeLane();
buildArmory();
buildWarehouse();

floorSign(1, 0, 4.5, signs, -0.875);
floorSign(2, -15.4, 0, signs);
floorSign(3, 0, 22.2, signs);
floorSign(3, 0, -22.2, signs);
floorSign(4, -40.4, 0, signs);
floorSign(5, -25.2, -8.4, signs);
floorSign(6, -25.2, 8.4, signs);
floorSign(7, 41.2, -8.4, signs);
floorSign(8, 30.2, 0, signs);
floorSign(9, 29.6, 7.6, signs);
floorSign(10, 45.0, 24.4, signs);
// every emissive material (zone trim, glow lamps, arena doors, signs, nameplates) gets its atlas cell
for (const [key, c] of Object.entries(EMIS_ATLAS.cells)) {
  const name = key.startsWith('glow_') ? key.slice(5) : key;
  if (!MATS[name]) throw new Error(`emissive atlas cell ${key} has no material`);
  MATS[name].atlasRect = c;
}

// --------------------------------------------- pass 4: merge to 4 draw calls ---
// 71 source materials collapse into four groups:
//   world    - floors, walls, crates, hazard, mech armour (surface atlas)
//   emissive - room signs, mech nameplates, zone trim and glow lamps, arena doors (emissive atlas)
//   solids   - plain painted parts (no texture)
//   glass    - display-case glass, kept separate because it is translucent (alpha blend)
const WORLD_MEMBERS = [
  ...Object.keys(ZONES).map((n) => `floor_${n}`), 'corridor_floor', 'wall', 'wall_dark',
  'crate', 'crate_dark', 'crate_metal', 'hazard',
  'mech_light', 'mech_steel', 'mech_frame', 'mech_dark', 'mech_red', 'mech_blue', 'mech_hazard',
];
const SOLID_MEMBERS = ['ground', 'concrete', 'metal', 'metal_dark', 'hazard_dark', 'rock', 'panel', 'pipe', 'belt'];
const EMISSIVE_MEMBERS = [
  ...Object.keys(ZONES).map((n) => `trim_${n}`), 'trim_2_glow', 'screen', 'lamp', 'spark', 'door_red',
  ...Object.keys(signs).map((n) => `sign_${n}`), ...Object.keys(PLATE_TEX).map((k) => `name_${k}`),
];
{
  const assigned = new Set([...WORLD_MEMBERS, ...SOLID_MEMBERS, ...EMISSIVE_MEMBERS, 'glass']);
  const missing = [...bags.keys()].filter((k) => bags.get(k).vertices && !assigned.has(k));
  if (missing.length) throw new Error(`materials not in a merge group: ${missing.join(', ')}`);
  const noBag = [...assigned].filter((k) => !MATS[k]);
  if (noBag.length) throw new Error(`merge group members with no material: ${noBag.join(', ')}`);
}
const MATS_COUNT = [...bags.keys()].filter((k) => bags.get(k).vertices && MATS[k]).length;

function mergeGroup(kind, members, mat) {
  const m = { pos: [], nrm: [], uv: [], col: [], idx: [], vertices: 0 };
  let verts = 0;
  for (const name of members) {
    const src = bags.get(name);
    if (!src || !src.vertices) continue;
    const def = MATS[name];
    const base = verts;
    const color = def.base;
    for (let i = 0; i < src.vertices; i++) {
      const p = i * 3;
      const x = src.pos[p], y = src.pos[p + 1], z = src.pos[p + 2];
      m.pos.push(x, y, z);
      m.nrm.push(src.nrm[p], src.nrm[p + 1], src.nrm[p + 2]);
      m.col.push(color[0], color[1], color[2], color[3] ?? 1);
      if (kind === 'world') {
        const nx = Math.abs(src.nrm[p]), ny = Math.abs(src.nrm[p + 1]), nz = Math.abs(src.nrm[p + 2]);
        const s = 1 / def.uvWorld;
        let u, v;
        if (ny >= nx && ny >= nz) { u = x * s; v = z * s; }
        else if (nx >= nz) { u = z * s; v = y * s; }
        else { u = x * s; v = y * s; }
        const [au, av] = atlasUV(def.texKey, u, v);
        m.uv.push(au, av);
      } else if (kind === 'emissive') {
        const c = def.atlasRect;
        if (!c) throw new Error(`no emissive atlas cell for ${name}`);
        const u = src.uv[i * 2], v = src.uv[i * 2 + 1];
        m.uv.push((c.x + u * c.w) / EMIS.W, (c.y + v * c.h) / EMIS.H);
      }
    }
    for (const j of src.idx) m.idx.push(j + base);
    verts += src.vertices;
  }
  m.vertices = verts;
  if (kind === 'world') m.tan = computeTangents(m, verts, m.idx);
  return { bag: m, mat };
}

// per-vertex tangents (xyz + handedness w) so the normal map needs no runtime tangent space
function computeTangents(m, verts, idx) {
  const Tn = new Float32Array(verts * 3), Bn = new Float32Array(verts * 3);
  for (let i = 0; i < idx.length; i += 3) {
    const i0 = idx[i], i1 = idx[i + 1], i2 = idx[i + 2];
    const p0 = i0 * 3, p1 = i1 * 3, p2 = i2 * 3;
    const e1x = m.pos[p1] - m.pos[p0], e1y = m.pos[p1 + 1] - m.pos[p0 + 1], e1z = m.pos[p1 + 2] - m.pos[p0 + 2];
    const e2x = m.pos[p2] - m.pos[p0], e2y = m.pos[p2 + 1] - m.pos[p0 + 1], e2z = m.pos[p2 + 2] - m.pos[p0 + 2];
    const du1 = m.uv[i1 * 2] - m.uv[i0 * 2], dv1 = m.uv[i1 * 2 + 1] - m.uv[i0 * 2 + 1];
    const du2 = m.uv[i2 * 2] - m.uv[i0 * 2], dv2 = m.uv[i2 * 2 + 1] - m.uv[i0 * 2 + 1];
    const det = du1 * dv2 - du2 * dv1;
    if (Math.abs(det) < 1e-14) continue;
    const r = 1 / det;
    const tx = (e1x * dv2 - e2x * dv1) * r, ty = (e1y * dv2 - e2y * dv1) * r, tz = (e1z * dv2 - e2z * dv1) * r;
    const bx = (e2x * du1 - e1x * du2) * r, by = (e2y * du1 - e1y * du2) * r, bz = (e2z * du1 - e1z * du2) * r;
    for (const k of [i0, i1, i2]) {
      Tn[k * 3] += tx; Tn[k * 3 + 1] += ty; Tn[k * 3 + 2] += tz;
      Bn[k * 3] += bx; Bn[k * 3 + 1] += by; Bn[k * 3 + 2] += bz;
    }
  }
  const out = new Float32Array(verts * 4);
  for (let i = 0; i < verts; i++) {
    const nx = m.nrm[i * 3], ny = m.nrm[i * 3 + 1], nz = m.nrm[i * 3 + 2];
    let tx = Tn[i * 3], ty = Tn[i * 3 + 1], tz = Tn[i * 3 + 2];
    const d = nx * tx + ny * ty + nz * tz;
    tx -= nx * d; ty -= ny * d; tz -= nz * d;
    let l = Math.hypot(tx, ty, tz);
    if (l < 1e-8) {
      const ax = Math.abs(nx) < 0.9 ? 1 : 0;
      tx = ax ? 1 - nx * nx : -ny * nx; ty = ax ? -nx * ny : 1 - ny * ny; tz = ax ? -nx * nz : -ny * nz;
      l = Math.hypot(tx, ty, tz) || 1;
    }
    tx /= l; ty /= l; tz /= l;
    const cx = ny * tz - nz * ty, cy = nz * tx - nx * tz, cz = nx * ty - ny * tx;
    const w = (cx * Bn[i * 3] + cy * Bn[i * 3 + 1] + cz * Bn[i * 3 + 2]) < 0 ? -1 : 1;
    out[i * 4] = tx; out[i * 4 + 1] = ty; out[i * 4 + 2] = tz; out[i * 4 + 3] = w;
  }
  return out;
}

// ---------------------------------------------------- collision export (pass 4) ---
function writeCollision() {
  const DOOR_HEADER_Y = 5.3; // addPortal headY
  const mechs = COL.mechs;
  const mechMaxHeight = Math.max(...mechs.map((m) => m.height));
  const mechMaxWidth = Math.max(...mechs.map((m) => 2 * m.radius));
  const data = {
    level: 'ironhold-mecha-depot-ring',
    generatedBy: 'build-ring3d.mjs',
    units: 'metres',
    axes: 'right-handed, +Y up, floor at y = 0',
    doorHeaderY: DOOR_HEADER_Y,
    clearance: {
      mechMaxHeight: r2(mechMaxHeight), mechMaxWidth: r2(mechMaxWidth),
      heightMargin: r2(DOOR_HEADER_Y - mechMaxHeight),
      mechsPassDoorHeaders: mechMaxHeight <= DOOR_HEADER_Y,
      note: 'Mech width is the full turning circle (2 x max radius). Door clear widths are not exported; check the portal posts in the collision boxes.',
    },
    mechs: mechs.map((m) => ({ ...m, width: r2(2 * m.radius) })),
    collision: {
      note: 'Axis-aligned boxes, oriented boxes (OBBs), cylinders and round-wall arcs that cross the walking band y = 0.45..2.6 m. Low floor trim under 0.45 m (step-over height) and overhead parts (headers, trusses, lights) are not included.',
      bandY: [BAND_Y0, BAND_Y1],
      counts: { boxes: COL.boxes.length, obbs: COL.obbs.length, cylinders: COL.cyls.length, arcs: COL.arcs.length },
      boxes: COL.boxes,
      obbs: COL.obbs,
      cylinders: COL.cyls,
      arcs: COL.arcs,
    },
  };
  fs.writeFileSync(COLLISION_FILE, JSON.stringify(data, null, 1) + '\n');
  return { file: COLLISION_FILE, counts: data.collision.counts, clearance: data.clearance };
}

const merged = [
  mergeGroup('world', WORLD_MEMBERS, {
    name: 'ring_world', base: [1, 1, 1, 1], metallic: 0.3, roughness: 1.0, doubleSided: true, vertexColor: true, tangent: true,
    texture: ATLAS_FILES.base, normalTexture: ATLAS_FILES.normal, normalScale: 0.8, roughnessTexture: ATLAS_FILES.rough,
  }),
  mergeGroup('emissive', EMISSIVE_MEMBERS, {
    name: 'ring_emissive', base: [1, 1, 1, 1], metallic: 0, roughness: 1.0, emissive: [1, 1, 1],
    emissiveTexture: ATLAS_FILES.emissive, doubleSided: true, vertexColor: true,
  }),
  mergeGroup('solids', SOLID_MEMBERS, {
    name: 'ring_solids', base: [1, 1, 1, 1], metallic: 0.3, roughness: 0.75, vertexColor: true,
  }),
  { bag: bags.get('glass'), mat: MATS.glass },
];
const info = await writeSceneGlb(GLB_FILE, merged, { generator: 'build-ring3d.mjs', name: 'ironhold-mecha-depot-ring' });
const colOut = writeCollision();
console.log(JSON.stringify({
  glb: GLB_FILE, ...info, boundsMetres: { x: [FOOT.x0, FOOT.x1], z: [FOOT.z0, FOOT.z1] },
  merged: { sourceMaterials: MATS_COUNT, materials: merged.length },
  collision: colOut,
}, null, 1));
