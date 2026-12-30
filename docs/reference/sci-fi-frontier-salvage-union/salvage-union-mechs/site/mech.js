import * as THREE from 'three';
import { RoundedBoxGeometry } from 'three/addons/geometries/RoundedBoxGeometry.js';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';

/* ------------------------------------------------------------------ *
 * Salvage Union chassis -> 3D model
 *
 * Every chassis in here is built to match its official illustration:
 * body archetype, stance, leg arrangement, head and weapon layout are
 * taken from the art, not guessed from keywords. The colour scheme
 * comes from the manufacturer, and each manufacturer has its own design
 * language (rounded cowls, slab armour, fins, hydraulics...).
 * ------------------------------------------------------------------ */

/* ------------------------- geometry cache ------------------------ */

const G = new Map();
const keep = (k, make) => { let g = G.get(k); if (!g) { g = make(); G.set(k, g); } return g; };

function rb(w, h, d, r = 0.03) {
  w = Math.max(w, 0.004); h = Math.max(h, 0.004); d = Math.max(d, 0.004);
  r = Math.max(0.003, Math.min(r, Math.min(w, h, d) * 0.32));
  const k = 'r' + w.toFixed(3) + ',' + h.toFixed(3) + ',' + d.toFixed(3) + ',' + r.toFixed(3);
  return keep(k, () => new RoundedBoxGeometry(w, h, d, 1, r));
}
function cy(rt, rbv, h, seg = 14) {
  const k = 'c' + [rt, rbv, h, seg].map(n => n.toFixed(3)).join(',');
  return keep(k, () => new THREE.CylinderGeometry(rt, rbv, h, seg));
}
function spgeo(r, seg = 14) {
  const k = 's' + r.toFixed(3) + seg;
  return keep(k, () => new THREE.SphereGeometry(r, seg, Math.max(7, seg - 3)));
}
function cone(r, h, seg = 12) {
  const k = 'k' + r.toFixed(3) + h.toFixed(3) + seg;
  return keep(k, () => new THREE.ConeGeometry(r, h, seg));
}
function torgeo(r, tube, tub = 20, rad = 8) {
  const k = 't' + [r, tube, tub, rad].map(n => n.toFixed(3)).join(',');
  return keep(k, () => new THREE.TorusGeometry(r, tube, rad, tub));
}
function caps(r, len, seg = 12) {
  const k = 'p' + r.toFixed(3) + len.toFixed(3) + seg;
  return keep(k, () => new THREE.CapsuleGeometry(r, len, 4, seg));
}

/* tapered prism: wide bottom, narrow top (or the reverse) */
function taper(wb, wt, h, db, dt) {
  const k = 'q' + [wb, wt, h, db, dt].map(n => n.toFixed(3)).join(',');
  return keep(k, () => {
    const b = [[-wb / 2, -h / 2, db / 2], [wb / 2, -h / 2, db / 2], [wb / 2, -h / 2, -db / 2], [-wb / 2, -h / 2, -db / 2]];
    const t = [[-wt / 2, h / 2, dt / 2], [wt / 2, h / 2, dt / 2], [wt / 2, h / 2, -dt / 2], [-wt / 2, h / 2, -dt / 2]];
    const quads = [
      [b[0], b[1], t[1], t[0]], [b[1], b[2], t[2], t[1]],
      [b[2], b[3], t[3], t[2]], [b[3], b[0], t[0], t[3]],
      [t[0], t[1], t[2], t[3]], [b[3], b[2], b[1], b[0]],
    ];
    const pos = [], idx = [];
    for (const q of quads) {
      const base = pos.length / 3;
      for (const p of q) pos.push(...p);
      idx.push(base, base + 1, base + 2, base, base + 2, base + 3);
    }
    const geo = new THREE.BufferGeometry();
    geo.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3));
    geo.setIndex(idx);
    geo.computeVertexNormals();
    return geo;
  });
}

/* --------------------------- materials --------------------------- */

const M_CACHE = new Map();
function shade(color, metal, rough, emissive, ei) {
  const key = [color, metal, rough, emissive, ei].join('|');
  let m = M_CACHE.get(key);
  if (!m) {
    m = new THREE.MeshStandardMaterial({
      color, metalness: metal, roughness: rough,
      emissive: emissive || 0x000000, emissiveIntensity: ei || 0,
    });
    M_CACHE.set(key, m);
  }
  return m;
}
function mats(pal, bio) {
  const metal = bio ? 0.18 : 0.62, rough = bio ? 0.82 : 0.44;
  return {
    main: shade(pal[0], metal, rough),
    plate: shade(pal[1], metal * 0.9, rough * 1.12),
    trim: shade(pal[1], metal + 0.06, rough * 0.82),
    dark: shade(pal[2], 0.72, 0.46),
    accent: shade(pal[3], 0.42, 0.38),
    glow: shade(pal[4], 0.12, 0.3, pal[4], 2.1),
    rubber: shade('#16181a', 0.2, 0.9),
    steel: shade('#b6bcc2', 0.85, 0.32),
  };
}

/* ---------------------------- helpers ---------------------------- */

const V = (x, y, z) => new THREE.Vector3(x, y, z);
const lerpV = (a, b, t) => a.clone().lerp(b, t);
const lenV = (a, b) => a.distanceTo(b);

function add(parent, geo, m, x = 0, y = 0, z = 0, rx = 0, ry = 0, rz = 0) {
  const mesh = new THREE.Mesh(geo, m);
  mesh.position.set(x, y, z);
  mesh.rotation.set(rx, ry, rz);
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}

function rod(parent, m, a, b, r, seg = 10) {
  const d = b.clone().sub(a);
  const len = d.length();
  if (len < 1e-5) return null;
  const mesh = new THREE.Mesh(cy(r, r, len, seg), m);
  mesh.position.copy(a).addScaledVector(d, 0.5);
  mesh.quaternion.setFromUnitVectors(V(0, 1, 0), d.clone().normalize());
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}

/* layered armour plate: shell + inset panel line */
function plate(parent, m, w, h, d, x, y, z, o = {}) {
  const mat = o.mat || m.main;
  const r = o.r == null ? Math.min(w, h, d) * 0.2 : o.r;
  const p = add(parent, rb(w, h, d, r), mat, x, y, z, o.rx || 0, o.ry || 0, o.rz || 0);
  const fz = o.back ? -1 : 1;
  if (o.panel !== false && w > 0.03 && h > 0.03) {
    add(parent, rb(w * 0.66, h * 0.58, 0.008, 0.003), m.dark,
      x + (o.px || 0), y + (o.py || 0), z + fz * (d / 2 + 0.002), o.rx || 0, o.ry || 0, o.rz || 0);
  }
  if (o.edge) {
    add(parent, rb(w * 1.01, h * 0.09, d * 1.01, 0.006), m.accent,
      x, y + h * 0.44, z, o.rx || 0, o.ry || 0, o.rz || 0);
  }
  return p;
}

function bolts(parent, m, n, x, y, z, dx, r = 0.006, dz = 0) {
  for (let i = 0; i < n; i++) {
    add(parent, cy(r, r, 0.008, 6), m, x + i * dx, y, z + i * dz, Math.PI / 2, 0, 0);
  }
}

function vents(parent, m, w, h, x, y, z, n = 4, rx = 0) {
  const step = h / n;
  for (let i = 0; i < n; i++) {
    add(parent, rb(w, step * 0.44, 0.012, 0.003), m,
      x, y - h / 2 + step * (i + 0.5), z, rx, 0, 0);
  }
}

function hazard(parent, m, w, h, x, y, z, ry = 0) {
  add(parent, rb(w, h, 0.01, 0.002), m.dark, x, y, z, 0, ry, 0);
  const n = 5, sw = w / n;
  for (let i = 0; i < n; i += 2) {
    add(parent, rb(sw * 0.9, h * 0.78, 0.012, 0.002), m.accent,
      x - w / 2 + sw * (i + 0.5), y, z, 0, ry, 0.32);
  }
}

function hose(parent, m, a, b, sag = 0.06, r = 0.008) {
  const mid = lerpV(a, b, 0.5).add(V(0, -sag, 0));
  rod(parent, m, a, mid, r, 6);
  rod(parent, m, mid, b, r, 6);
}

/* recessed panel seam: a thin dark strip that sits just proud of a plate */
function seam(parent, m, w, h, d, x, y, z, o = {}) {
  return add(parent, rb(w, h, d, o.r == null ? 0.003 : o.r), o.mat || m.dark,
    x, y, z, o.rx || 0, o.ry || 0, o.rz || 0);
}

/* hydraulic ram: dark body, bright steel sleeve and a collar at the base */
function piston(parent, m, a, b, r = 0.01) {
  rod(parent, m.dark, a, b, r * 1.3, 8);
  rod(parent, m.steel, a, lerpV(a, b, 0.58), r, 8);
  rod(parent, m.trim, lerpV(a, b, 0.04), lerpV(a, b, 0.17), r * 1.55, 8);
  add(parent, spgeo(r * 1.35, 8), m.dark, a.x, a.y, a.z);
}

/* layered applique armour for a flat, forward-facing panel:
 * base plate, raised inner plate, recessed seam, edge band and four bolts. */
function applique(parent, m, w, h, d, x, y, z, o = {}) {
  const mat = o.mat || m.plate;
  const r = o.r == null ? Math.min(w, h) * 0.14 : o.r;
  add(parent, rb(w, h, d, r), mat, x, y, z, 0, o.ry || 0, o.rz || 0);
  if (o.inner !== false) {
    add(parent, rb(w * 0.68, h * 0.56, d * 0.55, r * 0.6), o.innerMat || m.trim,
      x, y + (o.iy || 0), z + d * 0.36);
    seam(parent, m, w * 0.64, Math.max(0.008, h * 0.055), d * 0.22, x, y - h * 0.2, z + d * 0.63);
    seam(parent, m, Math.max(0.008, w * 0.03), h * 0.42, d * 0.22, x, y, z + d * 0.63);
  }
  if (o.edge !== false) {
    add(parent, rb(w * 0.94, Math.max(0.012, h * 0.1), d * 0.26, 0.004), o.edgeMat || m.accent,
      x, y + h * 0.43, z + d * 0.5);
  }
  if (o.bolts !== false) {
    const br = Math.min(w, h) * 0.04 + 0.007;
    for (const sx of [-1, 1]) {
      for (const sy of [-1, 1]) {
        add(parent, cy(br, br, d * 0.24, 6), m.dark,
          x + sx * w * 0.4, y + sy * h * 0.35, z + d * 0.55, Math.PI / 2, 0, 0);
      }
    }
  }
}

/* side-mounted layered plate with two seams, an accent band and bolts */
function sidePlate(parent, m, H, b, side, y, hh, dd, z = 0, mat) {
  const x = side * (b.W * 0.5 + H * 0.008);
  add(parent, rb(H * 0.032, hh, dd, H * 0.01), mat || m.plate, x, y, z, 0, 0, side * 0.025);
  add(parent, rb(H * 0.04, hh * 0.18, dd * 1.02, H * 0.006), m.trim, x + side * H * 0.006, y + hh * 0.34, z);
  add(parent, rb(H * 0.04, hh * 0.08, dd * 0.94, H * 0.004), m.accent, x + side * H * 0.008, y - hh * 0.3, z);
  for (const sz of [-1, 1]) {
    seam(parent, m, H * 0.036, hh * 0.72, H * 0.01, x + side * H * 0.012, y, z + sz * dd * 0.22);
    add(parent, cy(H * 0.011, H * 0.011, H * 0.018, 6), m.dark,
      x + side * H * 0.018, y + hh * 0.24, z + sz * dd * 0.36, 0, 0, Math.PI / 2);
    add(parent, cy(H * 0.011, H * 0.011, H * 0.018, 6), m.dark,
      x + side * H * 0.018, y - hh * 0.2, z + sz * dd * 0.36, 0, 0, Math.PI / 2);
  }
}

/* ------------------------- design languages ---------------------- */

const FACTIONS = [
  ['#b8472c', '#e0b39c', '#3a1d15', '#ffb04d', /evantis/i, 'round'],
  ['#5d6b3a', '#9aa46e', '#252b19', '#e0e85e', /drontek/i, 'industrial'],
  ['#4b7fa6', '#d3e1ea', '#1d2f3c', '#6fe3ff', /contour/i, 'sleek'],
  ['#e6e1d8', '#c2bcae', '#3b3a38', '#ff5f6d', /sakura/i, 'elegant'],
  ['#6f767c', '#a9b0b4', '#282c30', '#ffc21a', /thatcher/i, 'slab'],
  ['#e0d9c4', '#b0a487', '#3d382c', '#ffd76a', /stefanus/i, 'gothic'],
  ['#2f7f79', '#84c0b8', '#15302e', '#66ffe0', /aegean/i, 'aquatic'],
  ['#5b4b9e', '#a79cd6', '#211b3a', '#b8a4ff', /aeon/i, 'crystal'],
  ['#c8a13a', '#e6d195', '#3a3423', '#ffd75e', /opus/i, 'utility'],
  ['#c2a878', '#e6d6b3', '#443a2a', '#ffe1a0', /osiris/i, 'utility'],
  ['#4c8a4a', '#94c58b', '#1e2f1c', '#a6ff7a', /kombu/i, 'agri'],
  ['#8c2c2c', '#c4766a', '#2b1313', '#ff7a4d', /herrsch/i, 'heavy'],
  ['#cf6a1f', '#e8ab72', '#38220f', '#ffb347', /bolza/i, 'industrial'],
  ['#6a4b8c', '#ae93ca', '#211630', '#e0a3ff', /tjg/i, 'asymmetric'],
  ['#9e2b3f', '#d68e9c', '#290d13', '#ff5470', /ascension/i, 'blade'],
];

const BIO_PAL = ['#744438', '#b07e6b', '#2a1815', '#a8e04a', '#d2ff62'];
const MELD_PAL = ['#4a5f6b', '#89a6b2', '#141c21', '#8ff5ff', '#c6feff'];
const SCRAP_PAL = ['#8a6a45', '#bb9a70', '#33261a', '#ffb04d', '#ffd08a'];
const STEEL_PAL = ['#9aa0a6', '#c9ced2', '#33383c', '#e0a33a', '#ffcc6b'];

/* ------------------------------ specs --------------------------- *
 * One row per chassis, read off its official illustration.
 * rig   : biped | reverse | thin | knuckle | quad | spider | hover |
 *         track | wheel | serpent | carrier | saucer
 * body  : box | tower | slab | wedge | brute | egg | beetle | beast | turret
 * head  : visor | dome | horn | turret | beast | mantis | cab | sensor | triple | none
 * arms  : standard | heavy | utility | claw | cannon | blade | tendril | none | pod | rifle
 * gear  : see GEAR
 * ------------------------------------------------------------------ */

const SPEC = {
  /* --- Tech 1 workhorses --- */
  mule:        { rig: 'biped', body: 'tower', head: 'cab', arms: 'utility', bulk: 1.2, legLen: 0.38, feet: 'block', gear: ['crane', 'crate', 'antenna'], lang: 'utility' },
  mazona:      { rig: 'hover', body: 'wedge', head: 'none', arms: 'none', bulk: 1.0, gear: ['wing', 'turbine', 'antenna'], lang: 'sleek' },
  scrapper:    { rig: 'knuckle', body: 'beetle', head: 'jaw', arms: 'heavy', bulk: 1.25, gear: ['crane', 'drum'], lang: 'industrial' },
  spectrum:    { rig: 'thin', body: 'slab', head: 'sensor', arms: 'none', bulk: 1.1, legLen: 0.4, gear: ['panel', 'radar', 'antenna'], lang: 'utility' },
  thresher:    { rig: 'reverse', body: 'box', head: 'visor', arms: 'crane', bulk: 1.1, legLen: 0.46, gear: ['hook', 'drum'], lang: 'agri' },
  forge:       { rig: 'biped', body: 'egg', head: 'dome', arms: 'utility', bulk: 1.15, legLen: 0.3, feet: 'block', gear: ['vents', 'crate'], lang: 'industrial' },
  gopher:      { rig: 'thin', body: 'box', head: 'sensor', arms: 'none', bulk: 0.8, legLen: 0.5, gear: ['antenna', 'radar'], lang: 'utility' },
  hussar:      { rig: 'biped', body: 'box', head: 'horn', arms: 'standard', bulk: 0.92, legLen: 0.5, gear: ['lance', 'antenna'], lang: 'elegant' },
  jackhammer:  { rig: 'track', body: 'tower', head: 'cab', arms: 'none', bulk: 1.1, gear: ['crane', 'drill'], lang: 'industrial' },
  goliath:     { rig: 'quad', body: 'slab', head: 'turret', arms: 'none', bulk: 1.3, gear: ['cannon', 'missiles'], lang: 'heavy' },
  kraken:      { rig: 'spider', body: 'egg', head: 'dome', arms: 'utility', bulk: 1.2, gear: ['hook'], lang: 'aquatic' },
  magpie:      { rig: 'reverse', body: 'beetle', head: 'mantis', arms: 'claw', bulk: 1.15, legLen: 0.34, gear: ['crate'], lang: 'scrap' },

  /* --- Tech 2 --- */
  mirrorball:  { rig: 'saucer', body: 'egg', head: 'none', arms: 'none', bulk: 1.0, gear: ['disc', 'antenna'], lang: 'elegant' },
  atlas:       { rig: 'quad', body: 'slab', head: 'sensor', arms: 'utility', bulk: 1.25, gear: ['crate', 'crane', 'pod'], lang: 'utility' },
  brawler:     { rig: 'biped', body: 'brute', head: 'visor', arms: 'cannon', bulk: 1.2, legLen: 0.46, gear: ['fist'], lang: 'heavy' },
  'little-sestra': { rig: 'thin', body: 'box', head: 'sensor', arms: 'none', bulk: 0.8, legLen: 0.52, gear: ['antenna', 'dronePod', 'rifle'], lang: 'sleek' },
  mantis:      { rig: 'reverse', body: 'slab', head: 'mantis', arms: 'blade', bulk: 0.95, legLen: 0.5, gear: ['drum', 'antenna'], lang: 'sleek' },
  photon:      { rig: 'reverse', body: 'wedge', head: 'none', arms: 'none', bulk: 0.95, legLen: 0.46, gear: ['wing', 'jet', 'fin'], lang: 'sleek' },
  solo:        { rig: 'reverse', body: 'wedge', head: 'turret', arms: 'none', bulk: 1.0, legLen: 0.44, gear: ['cannon', 'missiles'], lang: 'utility' },
  terra:       { rig: 'quad', body: 'brute', head: 'visor', arms: 'standard', bulk: 1.35, gear: ['pod', 'farmTool'], lang: 'agri' },
  aegis:       { rig: 'biped', body: 'box', head: 'visor', arms: 'standard', bulk: 1.05, legLen: 0.46, gear: ['shieldDisc', 'antenna'], lang: 'elegant' },
  colossus:    { rig: 'biped', body: 'brute', head: 'dome', arms: 'heavy', bulk: 1.4, legLen: 0.42, feet: 'block', gear: ['fist', 'vents'], lang: 'heavy' },
  consul:      { rig: 'biped', body: 'box', head: 'visor', arms: 'rifle', bulk: 0.95, legLen: 0.52, gear: ['rifle', 'antenna'], lang: 'elegant' },
  'drop-bear': { rig: 'hover', body: 'wedge', head: 'cab', arms: 'none', bulk: 1.1, gear: ['turbine', 'wing', 'jet'], lang: 'industrial' },

  /* --- Tech 3 --- */
  vorpal:      { rig: 'biped', body: 'box', head: 'sensor', arms: 'standard', bulk: 1.05, legLen: 0.48, gear: ['railgun'], lang: 'utility' },
  carrier:     { rig: 'carrier', body: 'slab', head: 'turret', arms: 'none', bulk: 1.35, gear: ['crane', 'crate'], lang: 'utility' },
  eidolon:     { rig: 'reverse', body: 'slab', head: 'visor', arms: 'pod', bulk: 0.95, legLen: 0.5, gear: ['pod', 'fin'], lang: 'sleek' },
  'neura-phage': { rig: 'biped', body: 'dome', head: 'dome', arms: 'cannon', bulk: 1.1, legLen: 0.45, gear: ['rifle'], lang: 'crystal' },
  'iron-wyrm': { rig: 'serpent', body: 'slab', head: 'none', arms: 'none', bulk: 1.3, gear: ['drillBig'], lang: 'industrial' },
  leviathan:   { rig: 'quad', body: 'slab', head: 'turret', arms: 'none', bulk: 1.4, gear: ['missiles', 'pod'], lang: 'heavy' },
  shaitan:     { rig: 'reverse', body: 'wedge', head: 'none', arms: 'none', bulk: 1.05, legLen: 0.44, gear: ['wing', 'jet', 'fin'], lang: 'sleek' },
  impaler:     { rig: 'biped', body: 'beetle', head: 'visor', arms: 'heavy', bulk: 1.3, legLen: 0.42, gear: ['cannon', 'pod'], lang: 'heavy' },

  /* --- Tech 4 --- */
  fleshripper: { rig: 'knuckle', body: 'beast', head: 'jaw', arms: 'claw', bulk: 1.3, gear: ['spines'], lang: 'bio' },
  stormterror: { rig: 'reverse', body: 'beast', head: 'mantis', arms: 'tendril', bulk: 1.15, legLen: 0.46, gear: ['wing', 'spines'], lang: 'bio' },
  'cranium-bio-mech': { rig: 'biped', body: 'dome', head: 'dome', arms: 'tendril', bulk: 1.2, legLen: 0.4, gear: ['tentacle'], lang: 'bio' },
  scuttler:    { rig: 'spider', body: 'beetle', head: 'mantis', arms: 'claw', bulk: 1.2, gear: ['spines'], lang: 'bio' },
  kelpie:      { rig: 'saucer', body: 'egg', head: 'none', arms: 'none', bulk: 1.05, gear: ['disc', 'antenna'], lang: 'aquatic' },
  trooper:     { rig: 'biped', body: 'box', head: 'visor', arms: 'rifle', bulk: 1.1, legLen: 0.46, gear: ['rifle'], lang: 'utility' },
  pioneer:     { rig: 'wheel', body: 'slab', head: 'turret', arms: 'none', bulk: 1.25, gear: ['rifle', 'antenna'], lang: 'agri' },
  parasite:    { rig: 'reverse', body: 'slab', head: 'sensor', arms: 'none', bulk: 0.85, legLen: 0.54, gear: ['spines', 'antenna'], lang: 'bio' },
  'big-brother': { rig: 'knuckle', body: 'brute', head: 'dome', arms: 'heavy', bulk: 1.45, gear: ['drum', 'cannon'], lang: 'heavy' },

  /* --- Meld / Tech N --- */
  x0315:       { rig: 'biped', body: 'beast', head: 'dome', arms: 'tendril', bulk: 1.3, legLen: 0.42, gear: ['tentacle'], lang: 'crystal' },

  /* --- Misc tech 5/6 --- */
  wader:       { rig: 'thin', body: 'box', head: 'sensor', arms: 'utility', bulk: 0.9, legLen: 0.62, gear: ['antenna', 'crate'], lang: 'aquatic' },
  stolas:      { rig: 'biped', body: 'box', head: 'horn', arms: 'standard', bulk: 0.9, legLen: 0.54, gear: ['rifle', 'antenna'], lang: 'elegant' },
  paladin:     { rig: 'biped', body: 'brute', head: 'visor', arms: 'heavy', bulk: 1.3, legLen: 0.46, gear: ['cannon', 'shieldDisc'], lang: 'gothic' },
  ravager:     { rig: 'quad', body: 'turret', head: 'turret', arms: 'none', bulk: 1.15, gear: ['cannon', 'rifle'], lang: 'industrial' },
  agares:      { rig: 'quad', body: 'brute', head: 'dome', arms: 'heavy', bulk: 1.35, gear: ['pod', 'fist'], lang: 'heavy' },
  'black-dragon': { rig: 'quad', body: 'beetle', head: 'jaw', arms: 'claw', bulk: 1.3, gear: ['spines', 'cannon'], lang: 'heavy' },
  cerberus:    { rig: 'quad', body: 'beetle', head: 'triple', arms: 'claw', bulk: 1.25, gear: ['pod'], lang: 'heavy' },
  bobcat:      { rig: 'reverse', body: 'slab', head: 'visor', arms: 'standard', bulk: 1.1, legLen: 0.48, gear: ['cannon', 'drum'], lang: 'industrial' },
  gatecrasher: { rig: 'quad', body: 'brute', head: 'turret', arms: 'heavy', bulk: 1.3, gear: ['drill', 'pod'], lang: 'industrial' },
};

export function traits(c) {
  const d = (c.full + ' ' + c.name + ' ' + (c.ability || '')).toLowerCase();
  const has = re => re.test(d);

  let pal = STEEL_PAL, lang = 'utility';
  for (const [a, b, cc, ac, re, lg] of FACTIONS) {
    if (re.test(d)) { pal = [a, b, cc, ac, '#' + new THREE.Color(ac).lerp(new THREE.Color('#ffffff'), 0.4).getHexString()]; lang = lg; break; }
  }
  const bio = has(/bio-|flesh|carapace|chitin|organic|grown|thorax|regenerat|symbiosis|titan/);
  const meld = c.tech === 'N';
  if (bio) { pal = BIO_PAL; lang = 'bio'; }
  else if (meld) { pal = MELD_PAL; lang = 'crystal'; }
  else if (has(/scrap|junk|hodgepodge|makeshift/) && pal === STEEL_PAL) { pal = SCRAP_PAL; lang = 'industrial'; }

  const spec = SPEC[c.slug] || {};
  if (spec.lang === 'bio') { pal = BIO_PAL; lang = 'bio'; }
  if (spec.lang) lang = spec.lang;

  const techN = c.techNum || (c.tech === 'B' ? 3 : 5);
  const sp = Math.min(c.sp || 10, 80);
  const H = 2.55 + techN * 0.17 + sp * 0.010;
  const bulk = spec.bulk || (0.9 + Math.min(sp, 80) / 180);

  return { spec, pal, lang, H, bulk, techN, bio };
}

/* --------------------------- leg rigs ---------------------------- */

function leg(g, H, M, hip, knee, ankle, o = {}) {
  const k = (o.thick || 1) * (o.scale || 1);
  const r = H * 0.026 * k;
  const side = Math.sign(hip.x) || 1;
  const rev = o.reverse;

  /* inner frame */
  rod(g, M.dark, hip, knee, r * 0.62, 10);
  rod(g, M.dark, knee, ankle, r * 0.55, 10);

  /* thigh: armour shell over the frame */
  const thighTop = lerpV(hip, knee, 0.12);
  const thighBot = lerpV(hip, knee, 0.88);
  rod(g, M.main, thighTop, thighBot, r * 1.28, 12);
  const thighMid = lerpV(hip, knee, 0.46);
  add(g, rb(r * 1.9, lenV(hip, knee) * 0.50, r * 1.5, r * 0.5), M.trim,
    thighMid.x + side * r * 0.62, thighMid.y, thighMid.z + r * 0.42);
  /* raised thigh plate with seam, accent band and edge bolts */
  add(g, rb(r * 1.1, lenV(hip, knee) * 0.34, r * 0.55, r * 0.2), M.plate,
    thighMid.x + side * r * 0.95, thighMid.y + r * 0.1, thighMid.z + r * 1.02);
  seam(g, M, r * 0.16, lenV(hip, knee) * 0.26, r * 0.12, thighMid.x + side * r * 0.82, thighMid.y + r * 0.1, thighMid.z + r * 1.3);
  add(g, rb(r * 0.9, r * 0.22, r * 0.2, r * 0.06), M.accent,
    thighMid.x + side * r * 0.95, thighMid.y - lenV(hip, knee) * 0.16, thighMid.z + r * 1.25);
  for (const yy of [-0.12, 0.13]) {
    add(g, cy(r * 0.16, r * 0.16, r * 0.18, 6), M.dark,
      thighMid.x + side * r * 1.2, thighMid.y + lenV(hip, knee) * yy, thighMid.z + r * 1.32, Math.PI / 2, 0, 0);
  }
  if (o.detail !== false) {
    bolts(g, M.dark, 2, thighMid.x + side * r * 0.55, thighMid.y + r * 0.9, thighMid.z + r * 1.32, r * 1.0, r * 0.13);
    /* thigh ram along the back of the limb */
    piston(g, M, V(hip.x - side * r * 0.9, hip.y - r * 0.3, hip.z - r * 0.9), V(knee.x - side * r * 0.9, knee.y + r * 0.8, knee.z - r * 0.9), r * 0.26);
  }

  /* knee */
  add(g, spgeo(r * 1.2, 12), M.dark, knee.x, knee.y, knee.z);
  add(g, cy(r * 0.92, r * 0.92, r * 1.9, 12), M.trim, knee.x, knee.y, knee.z, 0, 0, Math.PI / 2);
  add(g, rb(r * 2.3, r * 2.2, r * 1.45, r * 0.5), M.main,
    knee.x, knee.y + r * 0.12, knee.z + r * (rev ? 0.85 : 1.15));
  add(g, rb(r * 1.5, r * 0.7, r * 0.5, r * 0.18), M.accent,
    knee.x, knee.y - r * 0.9, knee.z + r * (rev ? 1.0 : 1.3));

  /* shin */
  const shinTop = lerpV(knee, ankle, 0.12);
  const shinBot = lerpV(knee, ankle, 0.86);
  rod(g, M.main, shinTop, shinBot, r * 1.05, 12);
  const shinMid = lerpV(knee, ankle, 0.55);
  const shinF = rev ? -1 : 1;
  add(g, rb(r * 1.55, lenV(knee, ankle) * 0.58, r * 0.9, r * 0.34), M.trim,
    shinMid.x, shinMid.y, shinMid.z + r * (rev ? -0.75 : 0.8));
  /* layered shin plate with a centre seam and bolts */
  add(g, rb(r * 1.0, lenV(knee, ankle) * 0.42, r * 0.55, r * 0.18), M.plate,
    shinMid.x, shinMid.y + lenV(knee, ankle) * 0.02, shinMid.z + shinF * r * 1.04);
  seam(g, M, r * 0.14, lenV(knee, ankle) * 0.32, r * 0.12,
    shinMid.x, shinMid.y + lenV(knee, ankle) * 0.02, shinMid.z + shinF * r * 1.33);
  add(g, rb(r * 1.15, lenV(knee, ankle) * 0.22, r * 0.5, r * 0.16), M.accent,
    shinMid.x, shinMid.y - lenV(knee, ankle) * 0.2, shinMid.z + shinF * r * 1.14);
  for (const sx of [-1, 1]) {
    for (const yy of [-0.13, 0.15]) {
      add(g, cy(r * 0.15, r * 0.15, r * 0.18, 6), M.dark,
        shinMid.x + sx * r * 0.34, shinMid.y + lenV(knee, ankle) * yy, shinMid.z + shinF * r * 1.32, Math.PI / 2, 0, 0);
    }
  }
  vents(g, M.dark, r * 0.9, lenV(knee, ankle) * 0.22, shinMid.x + side * r * 0.9, shinMid.y + lenV(knee, ankle) * 0.16, shinMid.z, 3);
  /* calf piston */
  rod(g, M.trim, V(knee.x - side * r * 1.05, knee.y - r * 0.4, knee.z - r * 1.0),
    V(ankle.x - side * r * 1.05, ankle.y + r * 2.0, ankle.z - r * 0.5), r * 0.3, 8);
  rod(g, M.steel, V(knee.x - side * r * 1.05, knee.y - r * 0.4, knee.z - r * 1.0),
    V(lerpV(knee, ankle, 0.5).x - side * r * 1.05, lerpV(knee, ankle, 0.5).y, lerpV(knee, ankle, 0.5).z - r * 0.75), r * 0.22, 8);

  /* ankle */
  add(g, spgeo(r * 0.95, 10), M.dark, ankle.x, ankle.y, ankle.z);
  add(g, rb(r * 1.9, r * 1.7, r * 1.7, r * 0.3), M.plate, ankle.x, ankle.y + r * 0.2, ankle.z + r * 0.35);

  /* foot */
  const fw = r * 4.4, fd = r * (o.feet === 'pad' ? 4.4 : 5.8), fh = H * 0.042 * (o.footH || 1);
  add(g, rb(fw, fh, fd, r * 0.5), M.dark, ankle.x, fh * 0.55, ankle.z + r * 0.9);
  add(g, rb(fw * 0.9, fh * 0.55, fd * 0.62, r * 0.3), M.main, ankle.x, fh * 0.9, ankle.z + r * 1.6);
  add(g, rb(fw * 1.04, fh * 0.36, r * 1.3, r * 0.2), M.trim, ankle.x, fh * 0.42, ankle.z - r * 1.5);
  for (const sx of [-1, 1]) {
    add(g, rb(r * 0.55, fh * 0.7, fd * 0.8, r * 0.14), M.plate, ankle.x + sx * fw * 0.5, fh * 0.5, ankle.z + r * 1.1);
  }
  if (o.feet === 'claw') {
    for (const s of [-1, 0, 1]) {
      add(g, cone(r * 0.28, r * 1.7, 7), M.accent,
        ankle.x + s * r * 0.9, fh * 0.36, ankle.z + r * 3.0, Math.PI / 2, 0, 0);
    }
  } else if (o.feet === 'spike') {
    add(g, cone(r * 0.42, r * 1.9, 8), M.trim, ankle.x, fh * 0.2, ankle.z + r * 2.9, Math.PI / 2.2, 0, 0);
  } else {
    bolts(g, M.dark, 3, ankle.x - fw * 0.28, fh * 0.95, ankle.z + fd * 0.42, fw * 0.28, r * 0.14);
  }
  return ankle.y;
}

function hipBlock(g, H, M, y, w, d) {
  add(g, taper(w, w * 0.86, H * 0.075, d, d * 0.9), M.dark, 0, y, 0);
  plate(g, M, w * 0.92, H * 0.045, d * 1.08, 0, y + H * 0.028, 0, { mat: M.main, panel: false });
  for (const s of [-1, 1]) {
    add(g, cy(H * 0.022, H * 0.022, H * 0.03, 12), M.trim, s * w * 0.52, y - H * 0.005, 0, 0, 0, Math.PI / 2);
  }
}

function bipedRig(g, H, M, s) {
  const legLen = (s.legLen || 0.46) * H * 1.1;
  const footH = H * 0.034;
  const hipY = legLen + footH * 0.4;
  const w = H * 0.11 * (s.stance || 1) * (s.bulk > 1.2 ? 1.1 : 1);
  hipBlock(g, H, M, hipY, w * 2.6, H * 0.15);
  const spinners = [];
  for (const side of [-1, 1]) {
    const hip = V(side * w, hipY, 0);
    const knee = V(side * w * 1.06, hipY - legLen * 0.44, H * 0.018);
    const ankle = V(side * w * 1.06, footH * 0.95, -H * 0.004);
    leg(g, H, M, hip, knee, ankle, { thick: 1.0 * (s.bulk > 1.25 ? 1.15 : 1), feet: s.feet });
  }
  return { hipY, spinners, arms: 'side' };
}

function reverseRig(g, H, M, s) {
  const legLen = (s.legLen || 0.46) * H * 1.1;
  const footH = H * 0.034;
  const hipY = legLen + footH * 0.4;
  const w = H * 0.105 * (s.bulk || 1);
  hipBlock(g, H, M, hipY, w * 2.5, H * 0.16);
  for (const side of [-1, 1]) {
    const hip = V(side * w, hipY, -H * 0.02);
    const knee = V(side * w * 1.08, hipY - legLen * 0.30, -H * 0.17);
    const ankle = V(side * w * 1.05, footH * 0.95, H * 0.13);
    /* reverse joint: thigh back, shin forward */
    leg(g, H, M, hip, knee, ankle, { thick: 1.02, reverse: true, feet: s.feet || 'claw' });
    add(g, rb(H * 0.055, H * 0.11, H * 0.05, H * 0.02), M.trim,
      knee.x, knee.y + H * 0.01, knee.z - H * 0.06);
  }
  return { hipY, spinners: [], arms: 'side', reverse: true };
}

function thinRig(g, H, M, s) {
  const legLen = (s.legLen || 0.52) * H;
  const footH = H * 0.028;
  const hipY = legLen + footH * 0.4;
  const w = H * 0.085 * (s.bulk || 1);
  hipBlock(g, H, M, hipY, w * 2.2, H * 0.10);
  for (const side of [-1, 1]) {
    const hip = V(side * w, hipY, 0);
    const knee = V(side * w * 1.1, hipY - legLen * 0.48, H * 0.02);
    const ankle = V(side * w * 1.05, footH * 0.95, 0);
    leg(g, H, M, hip, knee, ankle, { thick: 0.72, feet: s.feet || 'spike', footH: 0.75 });
    add(g, cy(H * 0.014, H * 0.014, H * 0.05, 8), M.trim, hip.x, hip.y, hip.z, 0, 0, Math.PI / 2);
  }
  return { hipY, spinners: [], arms: 'side', thin: true };
}

function knuckleRig(g, H, M, s) {
  const legLen = (s.legLen || 0.34) * H;
  const footH = H * 0.03;
  const hipY = legLen + footH * 0.4;
  const w = H * 0.115 * (s.bulk || 1);
  hipBlock(g, H, M, hipY, w * 2.8, H * 0.18);
  for (const side of [-1, 1]) {
    const hip = V(side * w, hipY, -H * 0.01);
    const knee = V(side * w * 1.15, hipY - legLen * 0.4, -H * 0.09);
    const ankle = V(side * w * 1.1, footH * 0.95, H * 0.04);
    leg(g, H, M, hip, knee, ankle, { thick: 1.25, reverse: true, feet: s.feet || 'pad' });
  }
  return { hipY, spinners: [], arms: 'knuckle' };
}

function quadRig(g, H, M, s) {
  const legLen = (s.legLen || 0.36) * H;
  const footH = H * 0.032;
  const hipY = legLen + footH * 0.4;
  const w = H * 0.10 * (s.bulk || 1);
  const zf = H * 0.13, zb = -H * 0.14;
  add(g, taper(w * 3.2, w * 2.9, H * 0.07, H * 0.42, H * 0.36), M.dark, 0, hipY - H * 0.01, -H * 0.01);
  const pairs = s.gear && s.gear.includes('legs6')
    ? [[-1, zf], [1, zf], [-1, 0], [1, 0], [-1, zb], [1, zb]]
    : [[-1, zf], [1, zf], [-1, zb], [1, zb]];
  for (const [side, z] of pairs) {
    const hip = V(side * w * 1.15, hipY, z);
    const knee = V(side * w * 1.95, hipY + H * 0.05, z * 1.12);
    const ankle = V(side * w * 2.25, footH * 0.95, z * 1.25);
    leg(g, H, M, hip, knee, ankle, { thick: 0.95, feet: 'claw', footH: 0.85 });
    add(g, spgeo(H * 0.028, 10), M.trim, knee.x, knee.y, knee.z);
  }
  return { hipY, spinners: [], arms: 'none', quad: true };
}

function spiderRig(g, H, M, s) {
  const hipY = H * 0.4;
  add(g, taper(H * 0.3, H * 0.24, H * 0.09, H * 0.26, H * 0.2), M.dark, 0, hipY - H * 0.02, 0);
  for (let i = 0; i < 3; i++) {
    for (const side of [-1, 1]) {
      const z = (i - 1) * H * 0.14;
      const hip = V(side * H * 0.13, hipY, z);
      const knee = V(side * H * 0.30, hipY + H * 0.10, z * 1.5);
      const ankle = V(side * H * 0.34, H * 0.03, z * 1.75);
      leg(g, H, M, hip, knee, ankle, { thick: 0.62, feet: 'spike', footH: 0.6 });
      add(g, spgeo(H * 0.02, 10), M.trim, hip.x, hip.y, hip.z);
    }
  }
  return { hipY: hipY + H * 0.02, spinners: [], arms: 'none', spider: true };
}

function hoverRig(g, H, M, s) {
  const hipY = H * 0.3;
  const spin = [];
  add(g, taper(H * 0.30, H * 0.34, H * 0.09, H * 0.30, H * 0.34), M.dark, 0, H * 0.19, 0);
  for (const side of [-1, 1]) {
    add(g, rb(H * 0.10, H * 0.055, H * 0.26, H * 0.02), M.trim, side * H * 0.14, H * 0.13, 0);
    for (let i = 0; i < 2; i++) {
      const nz = (i - 0.5) * H * 0.13;
      add(g, cy(H * 0.05, H * 0.058, H * 0.055, 14), M.main, side * H * 0.135, H * 0.09, nz);
      const g2 = add(g, cy(H * 0.043, H * 0.043, H * 0.012, 14), M.glow, side * H * 0.135, H * 0.06, nz);
      spin.push(g2);
    }
  }
  return { hipY, spinners: spin, arms: 'none', hover: true, float: H * 0.03 };
}

function saucerRig(g, H, M, s) {
  const hipY = H * 0.34;
  const spin = [];
  for (let i = 0; i < 4; i++) {
    const a = (i / 4) * Math.PI * 2 + Math.PI / 4;
    const hip = V(Math.cos(a) * H * 0.12, hipY, Math.sin(a) * H * 0.12);
    const knee = V(Math.cos(a) * H * 0.20, hipY - H * 0.14, Math.sin(a) * H * 0.20);
    const ankle = V(Math.cos(a) * H * 0.21, H * 0.03, Math.sin(a) * H * 0.21);
    leg(g, H, M, hip, knee, ankle, { thick: 0.55, feet: 'pad', footH: 0.6 });
  }
  return { hipY, spinners: spin, arms: 'none', saucer: true, float: H * 0.01 };
}

function trackRig(g, H, M, s) {
  const hipY = H * 0.3;
  const spin = [];
  const zl = H * 0.30;
  add(g, taper(H * 0.30, H * 0.26, H * 0.07, H * 0.6, H * 0.52), M.dark, 0, H * 0.17, 0);
  for (const side of [-1, 1]) {
    const x = side * H * 0.17;
    add(g, rb(H * 0.09, H * 0.13, H * 0.62, H * 0.035), M.rubber, x, H * 0.10, -H * 0.02);
    add(g, rb(H * 0.05, H * 0.10, H * 0.54, H * 0.02), M.trim, x, H * 0.10, -H * 0.02);
    for (let i = 0; i < 4; i++) {
      const z = (i / 3 - 0.5) * zl * 1.7 - H * 0.02;
      add(g, cy(H * 0.038, H * 0.038, H * 0.055, 14), M.steel, x, H * 0.10, z, 0, 0, Math.PI / 2);
    }
    for (let i = 0; i < 7; i++) {
      const z = (i / 6 - 0.5) * zl * 1.9 - H * 0.02;
      add(g, rb(H * 0.055, H * 0.012, H * 0.03, 0.004), M.main, x, H * 0.038, z);
    }
  }
  add(g, rb(H * 0.14, H * 0.06, H * 0.2, 0.02), M.trim, 0, H * 0.24, H * 0.06);
  return { hipY, spinners: spin, arms: 'none', track: true };
}

function wheelRig(g, H, M, s) {
  const hipY = H * 0.3;
  add(g, taper(H * 0.3, H * 0.27, H * 0.08, H * 0.66, H * 0.58), M.dark, 0, H * 0.19, 0);
  for (const side of [-1, 1]) {
    for (const z of [-H * 0.28, 0, H * 0.28]) {
      add(g, cy(H * 0.10, H * 0.10, H * 0.075, 16), M.rubber, side * H * 0.21, H * 0.105, z, 0, 0, Math.PI / 2);
      add(g, cy(H * 0.055, H * 0.055, H * 0.082, 12), M.steel, side * H * 0.21, H * 0.105, z, 0, 0, Math.PI / 2);
      add(g, rb(H * 0.05, H * 0.03, H * 0.10, 0.01), M.trim, side * H * 0.16, H * 0.155, z);
    }
  }
  return { hipY, spinners: [], arms: 'none', wheel: true };
}

function serpentRig(g, H, M, s) {
  let prev = V(0, H * 0.42, -H * 0.1);
  for (let i = 0; i < 4; i++) {
    const r = H * (0.115 - i * 0.014);
    const p = V(0, H * (0.40 - i * 0.045), -H * 0.1 - i * H * 0.16);
    const seg = add(g, cy(r * 0.86, r, H * 0.155, 14), i % 2 ? M.trim : M.main, p.x, p.y, p.z, Math.PI / 2, 0, 0);
    add(g, rb(r * 0.9, r * 0.3, H * 0.05, r * 0.12), M.dark, p.x, p.y + r * 0.86, p.z);
    for (const side of [-1, 1]) {
      add(g, cy(r * 0.16, r * 0.16, H * 0.02, 8), M.glow, p.x + side * r * 0.7, p.y, p.z + H * 0.02, 0, 0, Math.PI / 2);
    }
    prev = p;
  }
  for (const side of [-1, 1]) {
    add(g, rb(H * 0.05, H * 0.05, H * 0.42, 0.015), M.dark, side * H * 0.11, H * 0.10, -H * 0.2);
    for (let i = 0; i < 3; i++) {
      add(g, cy(H * 0.045, H * 0.045, H * 0.06, 12), M.rubber, side * H * 0.115, H * 0.06, -H * 0.06 - i * H * 0.13, 0, 0, Math.PI / 2);
    }
  }
  return { hipY: H * 0.40, spinners: [], arms: 'none', serpent: true };
}

function carrierRig(g, H, M, s) {
  const hipY = H * 0.3;
  add(g, taper(H * 0.34, H * 0.30, H * 0.08, H * 0.95, H * 0.86), M.dark, 0, H * 0.19, -H * 0.02);
  for (let i = 0; i < 5; i++) {
    const z = (i / 4 - 0.5) * H * 0.78;
    for (const side of [-1, 1]) {
      const hip = V(side * H * 0.16, hipY, z);
      const knee = V(side * H * 0.24, hipY - H * 0.13, z);
      const ankle = V(side * H * 0.26, H * 0.03, z);
      leg(g, H, M, hip, knee, ankle, { thick: 0.55, feet: 'pad', footH: 0.6 });
    }
  }
  return { hipY, spinners: [], arms: 'none', carrier: true };
}

/* ----------------------------- torso ----------------------------- */

function coreAndCollar(g, H, M, y, W, D, TH) {
  add(g, cy(H * 0.03, H * 0.03, H * 0.014, 16), M.glow, 0, y, D * 0.52, Math.PI / 2, 0, 0);
  add(g, cy(H * 0.042, H * 0.042, H * 0.024, 16), M.dark, 0, y, D * 0.46, Math.PI / 2, 0, 0);
  add(g, cylRing(H * 0.046, H * 0.006), M.trim, 0, y, D * 0.55, Math.PI / 2);
  add(g, rb(W * 0.5, TH * 0.14, D * 0.34, H * 0.012), M.dark, 0, y + TH * 0.64, -D * 0.18);
}

/* thin ring, cached separately (torus is small) */
function cylRing(r, t) {
  return torgeo(r, t, 18, 6);
}

function torsoBox(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.25 * bulk, D = H * 0.165 * bulk, TH = H * 0.27;
  const y0 = hipY + H * 0.01;

  add(g, taper(W * 0.5, W * 0.4, H * 0.05, D * 0.62, D * 0.52), M.dark, 0, y0 + H * 0.025, 0);
  const lower = add(g, taper(W * 0.78, W, TH * 0.72, D * 0.8, D), M.main, 0, y0 + TH * 0.42, 0);
  lower.rotation.z = 0;
  plate(g, M, W * 0.80, TH * 0.34, D * 0.30, 0, y0 + TH * 0.56, D * 0.44, { mat: M.plate, r: H * 0.012 });
  plate(g, M, W * 0.30, TH * 0.30, D * 0.16, W * 0.28, y0 + TH * 0.50, D * 0.50, { mat: M.trim, r: H * 0.01, panel: false });
  plate(g, M, W * 0.30, TH * 0.30, D * 0.16, -W * 0.28, y0 + TH * 0.50, D * 0.50, { mat: M.trim, r: H * 0.01, panel: false });
  coreAndCollar(g, H, M, y0 + TH * 0.60, W, D, TH);
  vents(g, M.dark, W * 0.22, TH * 0.22, W * 0.36, y0 + TH * 0.36, D * 0.50, 3);
  vents(g, M.dark, W * 0.22, TH * 0.22, -W * 0.36, y0 + TH * 0.36, D * 0.50, 3);

  const shoulderY = y0 + TH * 0.92;
  add(g, taper(W * 1.06, W * 0.9, TH * 0.22, D * 0.92, D * 0.8), M.main, 0, shoulderY, 0);
  add(g, rb(W * 0.9, TH * 0.05, D * 0.9, H * 0.012), M.accent, 0, shoulderY + TH * 0.12, 0);
  /* hip skirt plates */
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.32, TH * 0.22, D * 0.18, H * 0.012), M.plate,
      side * W * 0.4, y0 + TH * 0.04, D * 0.32, 0, side * 0.4, 0);
    add(g, rb(W * 0.1, TH * 0.1, D * 0.02, H * 0.004), M.accent,
      side * W * 0.4, y0 + TH * 0.09, D * 0.42, 0, side * 0.4, 0);
  }
  /* chest grille */
  vents(g, M.dark, W * 0.16, TH * 0.14, 0, y0 + TH * 0.78, D * 0.53, 4);

  /* layered clavicle plates above the chest slab */
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.34, TH * 0.11, D * 0.12, H * 0.012), M.plate,
      side * W * 0.24, y0 + TH * 0.87, D * 0.42, 0, side * 0.1, side * -0.08);
    add(g, rb(W * 0.26, TH * 0.028, D * 0.035, H * 0.005), M.accent,
      side * W * 0.24, y0 + TH * 0.84, D * 0.48, 0, side * 0.1, side * -0.08);
    seam(g, M, W * 0.02, TH * 0.24, D * 0.03, side * W * 0.125, y0 + TH * 0.62, D * 0.596);
    for (const yy of [0.44, 0.67]) {
      add(g, cy(H * 0.009, H * 0.009, H * 0.018, 6), M.dark,
        side * W * 0.34, y0 + TH * yy, D * 0.6, Math.PI / 2, 0, 0);
    }
  }
  /* stacked belly lames under the chest */
  for (let i = 0; i < 3; i++) {
    add(g, rb(W * 0.34, TH * 0.06, D * 0.14, H * 0.008), i === 1 ? M.trim : M.plate,
      0, y0 + TH * (0.26 + i * 0.08), D * 0.47);
    seam(g, M, W * 0.3, H * 0.008, H * 0.012, 0, y0 + TH * (0.22 + i * 0.08), D * 0.545);
  }
  /* side rib plates, rear ram and engine plate */
  for (const side of [-1, 1]) {
    sidePlate(g, M, H, { W, D, TH }, side, y0 + TH * 0.48, TH * 0.38, D * 0.58, 0);
    piston(g, M, V(side * W * 0.34, y0 + TH * 0.16, -D * 0.4), V(side * W * 0.44, shoulderY - H * 0.035, -D * 0.36), H * 0.0075);
  }
  add(g, rb(W * 0.56, TH * 0.44, H * 0.035, H * 0.01), M.plate, 0, y0 + TH * 0.5, -D * 0.5);
  add(g, rb(W * 0.4, TH * 0.26, H * 0.018, H * 0.006), M.trim, 0, y0 + TH * 0.52, -D * 0.5 - H * 0.022);
  for (let i = 0; i < 2; i++) {
    add(g, rb(W * 0.045, TH * 0.24, H * 0.012, 0.004), M.dark, (i ? 1 : -1) * W * 0.12, y0 + TH * 0.52, -D * 0.5 - H * 0.035);
  }
  for (const side of [-1, 1]) {
    for (const yy of [-0.34, 0.34]) {
      add(g, cy(H * 0.009, H * 0.009, H * 0.02, 6), M.dark, side * W * 0.32, y0 + TH * (0.5 + yy), -D * 0.5 - H * 0.018, Math.PI / 2, 0, 0);
    }
  }
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 1.05, bulk };
}

function torsoTower(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.30 * bulk, D = H * 0.21 * bulk, TH = H * 0.33;
  const y0 = hipY + H * 0.02;

  add(g, taper(W * 0.52, W * 0.44, H * 0.05, D * 0.55, D * 0.5), M.dark, 0, y0, 0);
  add(g, rb(W * 0.92, TH * 0.62, D * 0.94, H * 0.03), M.main, 0, y0 + TH * 0.42, -D * 0.02);
  add(g, rb(W * 0.86, TH * 0.26, D * 0.98, H * 0.02), M.plate, 0, y0 + TH * 0.78, 0);
  /* cabin windows */
  add(g, rb(W * 0.62, TH * 0.13, D * 0.04, H * 0.012), M.glow, 0, y0 + TH * 0.80, D * 0.48);
  add(g, rb(W * 0.62, TH * 0.13, D * 0.05, H * 0.014), M.dark, 0, y0 + TH * 0.80, D * 0.44);
  add(g, rb(W * 0.4, TH * 0.09, D * 0.02, H * 0.008), M.dark, 0, y0 + TH * 0.64, D * 0.46);
  /* panel seams across the cab front and back */
  for (let i = 0; i < 3; i++) {
    seam(g, M, W * 0.8, H * 0.008, H * 0.014, 0, y0 + TH * (0.3 + i * 0.13), D * 0.475);
    seam(g, M, W * 0.8, H * 0.008, H * 0.014, 0, y0 + TH * (0.3 + i * 0.13), -D * 0.495);
  }
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.06, TH * 0.5, D * 0.86, H * 0.015), M.trim, side * W * 0.48, y0 + TH * 0.45, -D * 0.02);
    add(g, cy(H * 0.018, H * 0.018, TH * 0.2, 10), M.steel, side * W * 0.5, y0 + TH * 0.3, D * 0.2);
    /* raised side door with a window, handle and bolts */
    add(g, rb(H * 0.032, TH * 0.36, D * 0.5, H * 0.01), M.plate, side * (W * 0.5 + H * 0.004), y0 + TH * 0.45, 0);
    add(g, rb(H * 0.018, TH * 0.12, D * 0.24, H * 0.008), M.dark, side * (W * 0.5 + H * 0.02), y0 + TH * 0.56, D * 0.06);
    add(g, rb(H * 0.024, TH * 0.03, D * 0.2, H * 0.006), M.accent, side * (W * 0.5 + H * 0.022), y0 + TH * 0.36, D * 0.04);
    seam(g, M, H * 0.03, TH * 0.016, D * 0.44, side * (W * 0.5 + H * 0.022), y0 + TH * 0.26, 0);
    for (const dz of [-0.18, 0.18]) {
      add(g, cy(H * 0.011, H * 0.011, H * 0.018, 6), M.dark, side * (W * 0.5 + H * 0.02), y0 + TH * 0.6, D * dz, 0, 0, Math.PI / 2);
    }
  }
  /* layered lower cab plate, corner guards and brow */
  applique(g, M, W * 0.68, TH * 0.2, D * 0.1, 0, y0 + TH * 0.42, D * 0.465, { mat: M.plate });
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.035, TH * 0.3, D * 0.08, H * 0.008), M.plate, side * W * 0.435, y0 + TH * 0.5, D * 0.46);
    add(g, rb(W * 0.022, TH * 0.2, D * 0.03, H * 0.004), M.accent, side * W * 0.435, y0 + TH * 0.5, D * 0.5);
    add(g, cy(H * 0.011, H * 0.011, H * 0.018, 6), M.dark, side * W * 0.435, y0 + TH * 0.68, D * 0.5, Math.PI / 2, 0, 0);
    add(g, cy(H * 0.011, H * 0.011, H * 0.018, 6), M.dark, side * W * 0.435, y0 + TH * 0.32, D * 0.5, Math.PI / 2, 0, 0);
  }
  add(g, rb(W * 0.72, TH * 0.032, D * 0.06, H * 0.008), M.accent, 0, y0 + TH * 0.89, D * 0.465);
  /* roof rack, hatch and vent housing */
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.05, TH * 0.04, D * 0.74, H * 0.008), M.dark, side * W * 0.3, y0 + TH * 0.965, -D * 0.06);
    add(g, rb(W * 0.35, TH * 0.025, H * 0.05, H * 0.006), M.trim, side * W * 0.18, y0 + TH * 0.985, -D * 0.3);
  }
  add(g, cy(H * 0.05, H * 0.055, H * 0.025, 16), M.trim, 0, y0 + TH * 0.975, -D * 0.18);
  add(g, cy(H * 0.03, H * 0.03, H * 0.03, 12), M.accent, 0, y0 + TH * 0.99, -D * 0.18);
  add(g, rb(W * 0.34, TH * 0.05, D * 0.28, H * 0.01), M.plate, 0, y0 + TH * 0.975, D * 0.14);
  for (let i = 0; i < 3; i++) {
    add(g, rb(W * 0.28, TH * 0.018, H * 0.018, 0.004), M.dark, 0, y0 + TH * 0.955, D * (0.05 + i * 0.085));
  }
  /* rear radiator and hydraulic lines */
  add(g, rb(W * 0.5, TH * 0.3, H * 0.03, H * 0.01), M.dark, 0, y0 + TH * 0.45, -D * 0.49);
  for (let i = 0; i < 4; i++) {
    add(g, rb(W * 0.42, TH * 0.024, H * 0.018, 0.004), M.trim, 0, y0 + TH * (0.34 + i * 0.07), -D * 0.49 - H * 0.02);
  }
  vents(g, M.dark, W * 0.3, TH * 0.18, 0, y0 + TH * 0.24, D * 0.48, 3);
  const shoulderY = y0 + TH * 0.86;
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 0.94, bulk };
}

function torsoSlab(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.26 * bulk, D = H * 0.15 * bulk, TH = H * 0.24;
  const y0 = hipY + H * 0.01;

  add(g, taper(W * 0.5, W * 0.42, H * 0.045, D * 0.6, D * 0.5), M.dark, 0, y0 + H * 0.02, 0);
  add(g, taper(W * 0.7, W * 0.92, TH * 0.9, D * 0.86, D), M.main, 0, y0 + TH * 0.5, 0);
  /* angled chest slabs */
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.52, TH * 0.44, D * 0.16, H * 0.014), M.plate,
      side * W * 0.22, y0 + TH * 0.66, D * 0.44, 0, side * 0.12, side * -0.14);
    add(g, rb(W * 0.42, TH * 0.06, D * 0.06, H * 0.006), M.accent,
      side * W * 0.24, y0 + TH * 0.46, D * 0.50, 0, side * 0.12, side * -0.14);
  }
  add(g, rb(W * 0.1, TH * 0.34, D * 0.12, H * 0.01), M.dark, 0, y0 + TH * 0.62, D * 0.46);
  coreAndCollar(g, H, M, y0 + TH * 0.56, W, D, TH);
  /* raised inner slabs on the angled chest plates */
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.3, TH * 0.2, D * 0.06, H * 0.012), M.trim,
      side * W * 0.22, y0 + TH * 0.66, D * 0.545, 0, side * 0.12, side * -0.14);
    add(g, rb(W * 0.24, TH * 0.03, D * 0.02, H * 0.005), M.accent,
      side * W * 0.22, y0 + TH * 0.585, D * 0.58, 0, side * 0.12, side * -0.14);
    seam(g, M, W * 0.22, H * 0.01, D * 0.024, side * W * 0.22, y0 + TH * 0.71, D * 0.58, { ry: side * 0.12, rz: side * -0.14 });
    /* upper clavicle plates */
    add(g, rb(W * 0.36, TH * 0.11, D * 0.14, H * 0.012), M.plate,
      side * W * 0.21, y0 + TH * 0.855, D * 0.42, 0, side * 0.09, side * -0.06);
    add(g, rb(W * 0.28, TH * 0.026, D * 0.04, H * 0.005), M.accent,
      side * W * 0.21, y0 + TH * 0.895, D * 0.49, 0, side * 0.09, side * -0.06);
    /* lower rib plates */
    add(g, rb(W * 0.3, TH * 0.14, D * 0.11, H * 0.012), M.plate,
      side * W * 0.2, y0 + TH * 0.32, D * 0.445, 0, side * 0.08, side * 0.06);
    add(g, rb(W * 0.24, TH * 0.022, D * 0.04, H * 0.005), M.accent,
      side * W * 0.2, y0 + TH * 0.28, D * 0.5, 0, side * 0.08, side * 0.06);
    add(g, cy(H * 0.01, H * 0.01, H * 0.018, 6), M.dark, side * W * 0.32, y0 + TH * 0.33, D * 0.5, Math.PI / 2, 0, 0);
    /* side rib plate, rear ram and hip tasset */
    sidePlate(g, M, H, { W, D, TH }, side, y0 + TH * 0.48, TH * 0.36, D * 0.58, 0);
    piston(g, M, V(side * W * 0.36, y0 + TH * 0.14, -D * 0.42), V(side * W * 0.44, y0 + TH * 0.98 - H * 0.04, -D * 0.34), H * 0.0075);
    add(g, rb(W * 0.24, TH * 0.14, D * 0.09, H * 0.008), M.plate, side * W * 0.38, y0 + TH * 0.01, D * 0.27, 0, side * 0.38, 0);
    add(g, rb(W * 0.18, TH * 0.026, D * 0.03, H * 0.005), M.accent, side * W * 0.4, y0 + TH * 0.04, D * 0.33, 0, side * 0.38, 0);
  }
  /* stacked abdominal lames */
  for (let i = 0; i < 3; i++) {
    add(g, rb(W * 0.24, TH * 0.06, D * 0.13, H * 0.008), i === 1 ? M.trim : M.plate,
      0, y0 + TH * (0.25 + i * 0.085), D * 0.45);
    seam(g, M, W * 0.2, H * 0.008, H * 0.012, 0, y0 + TH * (0.21 + i * 0.085), D * 0.52);
  }
  /* rear hull plate */
  add(g, rb(W * 0.6, TH * 0.42, H * 0.035, H * 0.01), M.plate, 0, y0 + TH * 0.5, -D * 0.5);
  add(g, rb(W * 0.44, TH * 0.24, H * 0.018, H * 0.006), M.trim, 0, y0 + TH * 0.51, -D * 0.5 - H * 0.022);
  for (const side of [-1, 1]) {
    for (let i = 0; i < 3; i++) {
      add(g, rb(W * 0.06, TH * 0.04, H * 0.012, 0.004), M.dark, side * W * 0.14, y0 + TH * (0.4 + i * 0.1), -D * 0.5 - H * 0.035);
    }
    add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.34, y0 + TH * 0.7, -D * 0.5 - H * 0.018, Math.PI / 2, 0, 0);
    add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.34, y0 + TH * 0.3, -D * 0.5 - H * 0.018, Math.PI / 2, 0, 0);
  }
  const shoulderY = y0 + TH * 0.98;
  add(g, rb(W * 0.98, TH * 0.12, D * 0.9, H * 0.012), M.main, 0, shoulderY, 0);
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 1.04, bulk };
}

function torsoWedge(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.28 * bulk, D = H * 0.34 * bulk, TH = H * 0.2;
  const y0 = hipY + H * 0.01;
  /* the nose slopes forward: front z is 0.47D at the waist and 0.795D at the top */
  const nose = t => D * (0.47 + 0.325 * t);
  const halfW = t => W * 0.5 * (0.7 + 0.3 * t);

  /* low, pointed nose body with a rear engine hump */
  add(g, taper(W * 0.7, W, TH, D * 0.7, D * 1.35), M.main, 0, y0 + TH * 0.5, D * 0.12);
  add(g, taper(W * 0.62, W * 0.5, TH * 0.5, D * 0.5, D * 0.35), M.plate, 0, y0 + TH * 0.86, -D * 0.1);
  add(g, cone(W * 0.2, D * 0.5, 4), M.main, 0, y0 + TH * 0.5, D * 0.72, Math.PI / 2, 0, Math.PI / 4);

  /* cockpit canopy sits on the sloping nose, not inside it */
  add(g, rb(W * 0.46, TH * 0.42, D * 0.15, H * 0.02), M.dark, 0, y0 + TH * 0.78, nose(0.78) + D * 0.012);
  add(g, rb(W * 0.38, TH * 0.27, D * 0.06, H * 0.016), M.glow, 0, y0 + TH * 0.8, nose(0.8) + D * 0.08);
  add(g, rb(W * 0.44, TH * 0.028, D * 0.05, H * 0.007), M.accent, 0, y0 + TH * 0.665, nose(0.665) + D * 0.07);
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.028, TH * 0.34, D * 0.035, H * 0.006), M.trim,
      side * W * 0.2, y0 + TH * 0.79, nose(0.79) + D * 0.095);
    /* accent stripes on the flanks */
    add(g, rb(W * 0.12, TH * 0.055, D * 0.07, H * 0.008), M.accent,
      side * W * 0.33, y0 + TH * 0.5, nose(0.5) - D * 0.005);
  }

  /* layered chin plate under the cockpit */
  applique(g, M, W * 0.46, TH * 0.15, D * 0.1, 0, y0 + TH * 0.13, nose(0.13) + D * 0.02, { mat: M.plate });

  /* layered cheek plates, seams and bolts on the sloping nose */
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.22, TH * 0.2, D * 0.08, H * 0.014), M.plate, side * W * 0.3, y0 + TH * 0.36, nose(0.36) + D * 0.012);
    add(g, rb(W * 0.17, TH * 0.03, D * 0.035, H * 0.006), M.accent, side * W * 0.3, y0 + TH * 0.3, nose(0.3) + D * 0.075);
    seam(g, M, W * 0.16, H * 0.01, D * 0.028, side * W * 0.3, y0 + TH * 0.4, nose(0.4) + D * 0.062);
    add(g, cy(H * 0.01, H * 0.01, H * 0.018, 6), M.dark, side * W * 0.36, y0 + TH * 0.42, nose(0.42) + D * 0.062, Math.PI / 2, 0, 0);
    add(g, cy(H * 0.01, H * 0.01, H * 0.018, 6), M.dark, side * W * 0.23, y0 + TH * 0.28, nose(0.28) + D * 0.062, Math.PI / 2, 0, 0);

    /* side intake pods with three louvres, mounted on the real flank */
    const px = side * (halfW(0.44) + H * 0.018);
    add(g, rb(H * 0.05, TH * 0.24, D * 0.42, H * 0.014), M.plate, px, y0 + TH * 0.44, D * 0.18, 0, 0, side * 0.12);
    for (let i = 0; i < 3; i++) {
      add(g, rb(H * 0.058, TH * 0.035, D * 0.3, 0.004), M.dark, px + side * H * 0.005, y0 + TH * (0.355 + i * 0.075), D * 0.19, 0, 0, side * 0.12);
    }
    add(g, rb(H * 0.058, TH * 0.026, D * 0.38, 0.006), M.accent, px + side * H * 0.005, y0 + TH * 0.55, D * 0.18, 0, 0, side * 0.12);

    /* lower side skirt plates with seam and bolts */
    const sx = side * (halfW(0.17) + H * 0.006);
    add(g, rb(H * 0.028, TH * 0.17, D * 0.5, H * 0.008), M.plate, sx, y0 + TH * 0.17, D * 0.06, 0, 0, side * 0.24);
    add(g, rb(H * 0.034, TH * 0.028, D * 0.42, H * 0.005), M.accent, sx + side * H * 0.005, y0 + TH * 0.21, D * 0.06, 0, 0, side * 0.24);
    seam(g, M, H * 0.03, TH * 0.11, H * 0.014, sx + side * H * 0.012, y0 + TH * 0.15, D * 0.06, { rz: side * 0.24 });
    for (const dz of [-0.15, 0.15]) {
      add(g, cy(H * 0.01, H * 0.01, H * 0.018, 6), M.dark, sx + side * H * 0.018, y0 + TH * 0.17, D * (0.06 + dz), 0, 0, Math.PI / 2);
    }
  }

  /* dorsal spine on the rear deck behind the engine hump */
  add(g, rb(W * 0.3, TH * 0.05, D * 0.3, H * 0.012), M.plate, 0, y0 + TH, -D * 0.42);
  add(g, rb(W * 0.24, TH * 0.018, D * 0.24, H * 0.005), M.accent, 0, y0 + TH * 1.03, -D * 0.42);
  for (let i = 0; i < 3; i++) {
    add(g, rb(W * 0.2, TH * 0.022, H * 0.026, 0.004), M.dark, 0, y0 + TH * 1.025, -D * (0.32 + i * 0.08));
  }

  /* rear engine plate, seated on the back of the wedge */
  add(g, rb(W * 0.56, TH * 0.3, H * 0.035, H * 0.01), M.plate, 0, y0 + TH * 0.5, -D * 0.39);
  add(g, rb(W * 0.44, TH * 0.05, H * 0.018, H * 0.006), M.accent, 0, y0 + TH * 0.61, -D * 0.39 - H * 0.022);
  for (let i = 0; i < 3; i++) {
    add(g, rb(W * 0.42, TH * 0.03, H * 0.016, 0.004), M.dark, 0, y0 + TH * (0.4 + i * 0.06), -D * 0.39 - H * 0.022);
  }
  for (const side of [-1, 1]) {
    add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.32, y0 + TH * 0.6, -D * 0.39 - H * 0.02, Math.PI / 2, 0, 0);
    add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.32, y0 + TH * 0.4, -D * 0.39 - H * 0.02, Math.PI / 2, 0, 0);
  }
  const shoulderY = y0 + TH * 0.72;
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 1.0, bulk, wedge: true };
}

function torsoBrute(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.285 * bulk, D = H * 0.195 * bulk, TH = H * 0.30;
  const y0 = hipY + H * 0.01;

  add(g, taper(W * 0.6, W * 0.5, H * 0.05, D * 0.7, D * 0.6), M.dark, 0, y0 + H * 0.02, 0);
  /* barrel chest */
  add(g, taper(W * 0.84, W, TH * 0.92, D * 0.88, D), M.main, 0, y0 + TH * 0.5, 0);
  for (const sd of [-1, 1]) {
    add(g, rb(W * 0.4, TH * 0.48, D * 0.2, H * 0.045), M.plate,
      sd * W * 0.23, y0 + TH * 0.56, D * 0.42, 0, sd * 0.1, sd * -0.09);
    add(g, rb(W * 0.18, TH * 0.06, D * 0.06, H * 0.008), M.accent,
      sd * W * 0.26, y0 + TH * 0.36, D * 0.48, 0, sd * 0.1, sd * -0.09);
  }
  add(g, taper(W * 0.56, W * 0.8, TH * 0.2, D * 0.6, D * 0.86), M.main, 0, y0 + TH * 0.1, 0);
  /* round cockpit */
  add(g, cy(H * 0.055, H * 0.06, D * 0.2, 18), M.dark, 0, y0 + TH * 0.74, D * 0.46, Math.PI / 2, 0, 0);
  add(g, cy(H * 0.046, H * 0.046, D * 0.04, 18), M.glow, 0, y0 + TH * 0.74, D * 0.56, Math.PI / 2, 0, 0);
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.14, TH * 0.5, D * 0.7, H * 0.02), M.trim, side * W * 0.44, y0 + TH * 0.5, 0);
    vents(g, M.dark, W * 0.1, TH * 0.26, side * W * 0.3, y0 + TH * 0.34, D * 0.48, 3);
  }
  const shoulderY = y0 + TH * 0.94;
  /* third armour layer on the chest slabs, plus seams and edge bolts */
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.29, TH * 0.3, D * 0.075, H * 0.03), M.trim,
      side * W * 0.23, y0 + TH * 0.59, D * 0.545, 0, side * 0.1, side * -0.09);
    for (const yy of [0.52, 0.66]) {
      seam(g, M, W * 0.23, H * 0.012, D * 0.028, side * W * 0.23, y0 + TH * yy, D * 0.585, { ry: side * 0.1, rz: side * -0.09 });
    }
    for (const yy of [0.48, 0.7]) {
      add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.36, y0 + TH * yy, D * 0.555, Math.PI / 2, 0, 0);
    }
    /* gorget plates wrapping the neck and shoulder root */
    add(g, rb(W * 0.24, TH * 0.085, D * 0.34, H * 0.02), M.plate, side * W * 0.2, y0 + TH * 0.965, -D * 0.02, 0, side * 0.14, side * 0.1);
    add(g, rb(W * 0.2, TH * 0.026, D * 0.06, H * 0.008), M.accent, side * W * 0.2, y0 + TH * 0.998, D * 0.13, 0, side * 0.14, side * 0.1);
    sidePlate(g, M, H, { W, D, TH }, side, y0 + TH * 0.42, TH * 0.34, D * 0.6, -D * 0.02);
  }
  /* front gorget, sternum block and raised sternum seam */
  add(g, rb(W * 0.3, TH * 0.075, D * 0.12, H * 0.018), M.plate, 0, y0 + TH * 0.985, D * 0.4);
  add(g, rb(W * 0.24, TH * 0.024, D * 0.04, H * 0.008), M.accent, 0, y0 + TH * 1.0, D * 0.46);
  add(g, rb(W * 0.2, TH * 0.12, D * 0.1, H * 0.018), M.plate, 0, y0 + TH * 0.9, D * 0.45);
  seam(g, M, W * 0.16, H * 0.01, D * 0.03, 0, y0 + TH * 0.9, D * 0.505);
  /* segmented belly lames */
  for (let i = 0; i < 3; i++) {
    add(g, rb(W * 0.32, TH * 0.06, D * 0.16, H * 0.01), i === 1 ? M.trim : M.plate, 0, y0 + TH * (0.1 + i * 0.075), D * 0.39);
    seam(g, M, W * 0.28, H * 0.01, H * 0.012, 0, y0 + TH * (0.065 + i * 0.075), D * 0.475);
  }
  /* rear engine plate with vents, accent bar and bolts */
  add(g, rb(W * 0.62, TH * 0.46, H * 0.04, H * 0.012), M.plate, 0, y0 + TH * 0.5, -D * 0.49);
  add(g, rb(W * 0.46, TH * 0.28, H * 0.02, H * 0.006), M.trim, 0, y0 + TH * 0.5, -D * 0.49 - H * 0.024);
  for (let i = 0; i < 4; i++) {
    add(g, rb(W * 0.08, TH * 0.035, H * 0.014, 0.004), M.dark, (i - 1.5) * W * 0.1, y0 + TH * 0.5, -D * 0.49 - H * 0.036);
  }
  add(g, rb(W * 0.4, TH * 0.04, H * 0.02, H * 0.006), M.accent, 0, y0 + TH * 0.69, -D * 0.49 - H * 0.02);
  for (const side of [-1, 1]) {
    add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.34, y0 + TH * 0.72, -D * 0.49 - H * 0.02, Math.PI / 2, 0, 0);
    add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.34, y0 + TH * 0.28, -D * 0.49 - H * 0.02, Math.PI / 2, 0, 0);
    piston(g, M, V(side * W * 0.36, y0 + TH * 0.2, -D * 0.42), V(side * W * 0.46, shoulderY - H * 0.035, -D * 0.34), H * 0.008);
  }
  add(g, rb(W * 1.02, TH * 0.16, D * 0.82, H * 0.02), M.main, 0, shoulderY, 0);
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 1.02, bulk, brute: true };
}

function torsoEgg(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.34 * bulk, D = H * 0.30 * bulk, TH = H * 0.42;
  const y0 = hipY - H * 0.04;

  /* bell / egg shell */
  const prof = [
    [0.0, 0.0], [0.52, 0.0], [0.66, 0.05], [0.82, 0.16],
    [0.95, 0.36], [1.0, 0.58], [0.94, 0.78], [0.78, 0.92], [0.5, 1.0], [0.0, 1.0],
  ];
  const pts = prof.map(([x, y]) => new THREE.Vector2(x * W * 0.5, y * TH));
  const geo = new THREE.LatheGeometry(pts, 26);
  const shell = add(g, geo, M.main, 0, y0, 0);
  shell.receiveShadow = true;

  /* rim + rivets */
  add(g, torgeo(W * 0.33, H * 0.012, 26, 6), M.trim, 0, y0 + H * 0.01, 0, Math.PI / 2, 0, 0);
  for (let i = 0; i < 10; i++) {
    const a = (i / 10) * Math.PI * 2;
    add(g, spgeo(H * 0.009, 6), M.dark, Math.cos(a) * W * 0.495, y0 + TH * 0.62, Math.sin(a) * W * 0.495);
  }
  /* hatch + porthole */
  add(g, cy(H * 0.055, H * 0.06, H * 0.02, 18), M.trim, 0, y0 + TH * 0.5, D * 0.42, Math.PI / 2, 0, 0);
  add(g, cy(H * 0.038, H * 0.038, H * 0.024, 18), M.glow, 0, y0 + TH * 0.5, D * 0.47, Math.PI / 2, 0, 0);
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.02, TH * 0.3, D * 0.24, H * 0.008), M.dark, side * W * 0.4, y0 + TH * 0.35, -D * 0.1);
  }
  /* belt of eight overlapping plates around the lower shell */
  for (let i = 0; i < 8; i++) {
    const a = (i / 8) * Math.PI * 2 + Math.PI / 8;
    const r = W * 0.43;
    add(g, rb(W * 0.3, TH * 0.15, H * 0.022, H * 0.007), i % 2 ? M.plate : M.trim,
      Math.sin(a) * r, y0 + TH * 0.2, Math.cos(a) * r, 0, a, 0);
    add(g, rb(W * 0.24, TH * 0.03, H * 0.028, H * 0.005), M.accent,
      Math.sin(a) * (r + H * 0.004), y0 + TH * 0.25, Math.cos(a) * (r + H * 0.004), 0, a, 0);
    add(g, cy(H * 0.01, H * 0.01, H * 0.018, 6), M.dark,
      Math.sin(a) * (r + H * 0.018), y0 + TH * 0.16, Math.cos(a) * (r + H * 0.018), Math.PI / 2, a, 0);
  }
  /* panel seam rings around the shell */
  add(g, torgeo(W * 0.41, H * 0.008, 30, 6), M.dark, 0, y0 + TH * 0.36, 0, Math.PI / 2, 0, 0);
  add(g, torgeo(W * 0.47, H * 0.008, 30, 6), M.dark, 0, y0 + TH * 0.78, 0, Math.PI / 2, 0, 0);
  /* layered cheek plates, seams and bolts flanking the porthole */
  for (const side of [-1, 1]) {
    const a = side * 0.64, r = D * 0.54;
    add(g, rb(W * 0.3, TH * 0.26, H * 0.022, H * 0.007), M.plate,
      Math.sin(a) * r, y0 + TH * 0.52, Math.cos(a) * r, 0, a, 0);
    add(g, rb(W * 0.24, TH * 0.035, H * 0.028, H * 0.006), M.accent,
      Math.sin(a) * (r + H * 0.005), y0 + TH * 0.6, Math.cos(a) * (r + H * 0.005), 0, a, 0);
    seam(g, M, W * 0.024, TH * 0.2, H * 0.028, Math.sin(a) * (r + H * 0.005), y0 + TH * 0.52, Math.cos(a) * (r + H * 0.005), { ry: a });
    for (const yy of [0.42, 0.62]) {
      for (const da of [-0.13, 0.13]) {
        const b = a + da;
        add(g, cy(H * 0.01, H * 0.01, H * 0.02, 6), M.dark,
          Math.sin(b) * (r + H * 0.02), y0 + TH * yy, Math.cos(b) * (r + H * 0.02), Math.PI / 2, b, 0);
      }
    }
  }
  /* bolts around the hatch and a vented engine plate on the back */
  for (let i = 0; i < 6; i++) {
    const a = (i / 6) * Math.PI * 2 + Math.PI / 6;
    add(g, cy(H * 0.009, H * 0.009, H * 0.02, 6), M.dark,
      Math.cos(a) * H * 0.078, y0 + TH * 0.5 + Math.sin(a) * H * 0.078, D * 0.455, Math.PI / 2, 0, 0);
  }
  add(g, rb(W * 0.3, TH * 0.24, H * 0.028, H * 0.008), M.plate, 0, y0 + TH * 0.47, -D * 0.55);
  for (let i = 0; i < 3; i++) {
    add(g, rb(W * 0.22, TH * 0.03, H * 0.016, 0.004), M.dark, 0, y0 + TH * (0.4 + i * 0.07), -D * 0.55 - H * 0.018);
  }
  const shoulderY = y0 + TH * 0.42;
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 1.0, bulk, egg: true };
}

function torsoBeetle(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.32 * bulk, D = H * 0.25 * bulk, TH = H * 0.29;
  const y0 = hipY + H * 0.01;

  add(g, taper(W * 0.72, W * 0.9, TH * 0.8, D * 0.9, D * 1.05), M.main, 0, y0 + TH * 0.42, -D * 0.02);
  /* carapace */
  const shell = add(g, spgeo(1, 18), M.plate, 0, y0 + TH * 0.72, -D * 0.06);
  shell.scale.set(W * 0.52, TH * 0.34, D * 0.46);
  add(g, rb(W * 0.06, TH * 0.16, D * 0.86, H * 0.012), M.dark, 0, y0 + TH * 0.92, -D * 0.04);
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.16, TH * 0.3, D * 0.6, H * 0.02), M.accent, side * W * 0.36, y0 + TH * 0.58, D * 0.22, 0, side * 0.3, side * 0.12);
    add(g, rb(W * 0.24, TH * 0.34, D * 0.12, H * 0.014), M.trim, side * W * 0.2, y0 + TH * 0.5, D * 0.52, 0, side * 0.18, 0);
  }
  coreAndCollar(g, H, M, y0 + TH * 0.44, W, D, TH);
  /* layered front trim plates over the dark cheek plates */
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.16, TH * 0.22, D * 0.08, H * 0.012), M.plate,
      side * W * 0.2, y0 + TH * 0.5, D * 0.555, 0, side * 0.18, 0);
    add(g, rb(W * 0.12, TH * 0.03, D * 0.03, H * 0.006), M.accent,
      side * W * 0.2, y0 + TH * 0.42, D * 0.6, 0, side * 0.18, 0);
    seam(g, M, W * 0.1, H * 0.01, D * 0.024, side * W * 0.2, y0 + TH * 0.55, D * 0.598, { ry: side * 0.18 });
    for (const yy of [0.44, 0.59]) {
      add(g, cy(H * 0.01, H * 0.01, H * 0.018, 6), M.dark, side * W * 0.24, y0 + TH * yy, D * 0.605, Math.PI / 2, 0, 0);
    }
    /* layered side fender with seam and bolts */
    add(g, rb(H * 0.045, TH * 0.36, D * 0.5, H * 0.02), M.plate,
      side * W * 0.47, y0 + TH * 0.48, D * 0.1, 0, side * 0.25, side * 0.08);
    add(g, rb(H * 0.052, TH * 0.036, D * 0.42, H * 0.006), M.accent,
      side * W * 0.495, y0 + TH * 0.35, D * 0.1, 0, side * 0.25, side * 0.08);
    add(g, rb(H * 0.052, TH * 0.018, D * 0.46, H * 0.004), M.dark,
      side * W * 0.493, y0 + TH * 0.57, D * 0.1, 0, side * 0.25, side * 0.08);
    for (const dz of [-0.16, 0.16]) {
      add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * (W * 0.492), y0 + TH * 0.48, D * (0.1 + dz * 0.9), 0, 0, Math.PI / 2);
    }
    /* carapace hinge bosses */
    add(g, cy(H * 0.03, H * 0.03, H * 0.028, 12), M.steel, side * W * 0.38, y0 + TH * 0.68, D * 0.3, 0, 0, Math.PI / 2);
    add(g, cy(H * 0.016, H * 0.016, H * 0.036, 8), M.dark, side * W * 0.38, y0 + TH * 0.68, D * 0.3, 0, 0, Math.PI / 2);
  }
  /* rear carapace vents and lower hull plate */
  for (const side of [-1, 1]) {
    for (let i = 0; i < 3; i++) {
      add(g, rb(W * 0.18, TH * 0.03, D * 0.04, H * 0.006), M.dark, side * W * 0.18, y0 + TH * (0.56 + i * 0.065), -D * 0.5);
    }
  }
  add(g, rb(W * 0.6, TH * 0.24, H * 0.035, H * 0.01), M.plate, 0, y0 + TH * 0.34, -D * 0.48);
  add(g, rb(W * 0.46, TH * 0.04, H * 0.02, H * 0.006), M.accent, 0, y0 + TH * 0.43, -D * 0.48 - H * 0.02);
  for (const side of [-1, 1]) {
    add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.34, y0 + TH * 0.34, -D * 0.48 - H * 0.018, Math.PI / 2, 0, 0);
  }
  const shoulderY = y0 + TH * 0.78;
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 0.96, bulk, beetle: true };
}

function torsoBeast(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.28 * bulk, D = H * 0.22 * bulk, TH = H * 0.26;
  const y0 = hipY + H * 0.005;

  /* ribcage: stacked tori + spine */
  for (let i = 0; i < 4; i++) {
    const k = 1 - i * 0.1;
    add(g, torgeo(W * 0.3 * k, H * 0.012, 20, 8), i % 2 ? M.plate : M.main,
      0, y0 + TH * (0.3 + i * 0.16), 0, Math.PI / 2, 0, 0);
  }
  add(g, rb(W * 0.14, TH * 0.9, D * 0.3, H * 0.03), M.dark, 0, y0 + TH * 0.55, -D * 0.26);
  for (let i = 0; i < 5; i++) {
    add(g, cone(H * 0.012, H * 0.05, 6), M.accent, 0, y0 + TH * (0.4 + i * 0.13), -D * 0.36, -0.8, 0, 0);
  }
  add(g, rb(W * 0.5, TH * 0.4, D * 0.6, H * 0.06), M.main, 0, y0 + TH * 0.5, D * 0.18);
  const core = add(g, spgeo(H * 0.035, 12), M.glow, 0, y0 + TH * 0.58, D * 0.34);
  core.scale.set(1.2, 1, 0.7);
  const shoulderY = y0 + TH * 0.88;
  /* layered sternum and clavicle plates above the glowing core */
  add(g, rb(W * 0.2, TH * 0.1, D * 0.14, H * 0.025), M.plate, 0, y0 + TH * 0.82, D * 0.34);
  add(g, rb(W * 0.16, TH * 0.035, D * 0.05, H * 0.01), M.accent, 0, y0 + TH * 0.86, D * 0.42);
  seam(g, M, W * 0.14, H * 0.01, D * 0.03, 0, y0 + TH * 0.8, D * 0.42);
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.2, TH * 0.12, D * 0.16, H * 0.03), M.plate, side * W * 0.26, y0 + TH * 0.76, D * 0.3, 0, side * 0.3, side * -0.12);
    add(g, rb(W * 0.14, TH * 0.03, D * 0.06, H * 0.01), M.accent, side * W * 0.27, y0 + TH * 0.8, D * 0.385, 0, side * 0.3, side * -0.12);
    /* overlapping rib lames with a bolt and a spur on each */
    for (let i = 0; i < 4; i++) {
      add(g, rb(W * 0.1, TH * 0.075, D * 0.34, H * 0.02), i % 2 ? M.trim : M.plate,
        side * W * (0.34 - i * 0.022), y0 + TH * (0.3 + i * 0.15), -D * 0.03, 0, 0, side * 0.22);
      add(g, cy(H * 0.011, H * 0.011, H * 0.018, 6), M.dark, side * W * (0.4 - i * 0.022), y0 + TH * (0.3 + i * 0.15), -D * 0.03, 0, 0, Math.PI / 2);
      add(g, cone(H * 0.016, H * 0.075, 6), M.accent, side * W * (0.46 - i * 0.035), y0 + TH * (0.3 + i * 0.15), -D * 0.1, -0.4, 0, side * 0.85);
    }
    /* rear tendon rods running from shoulder to flank */
    rod(g, M.dark, V(side * W * 0.46, shoulderY - H * 0.01, -D * 0.16), V(side * W * 0.34, y0 + TH * 0.32, -D * 0.2), H * 0.011, 8);
    rod(g, M.trim, V(side * W * 0.44, shoulderY - H * 0.02, -D * 0.18), V(side * W * 0.36, y0 + TH * 0.48, -D * 0.22), H * 0.007, 8);
  }
  /* segmented spine plates down the back */
  add(g, rb(W * 0.3, TH * 0.5, D * 0.1, H * 0.025), M.plate, 0, y0 + TH * 0.52, -D * 0.34);
  for (let i = 0; i < 4; i++) {
    add(g, rb(W * 0.24, TH * 0.06, D * 0.06, H * 0.014), i % 2 ? M.trim : M.plate, 0, y0 + TH * (0.34 + i * 0.12), -D * 0.4);
    seam(g, M, W * 0.2, H * 0.01, H * 0.014, 0, y0 + TH * (0.28 + i * 0.12), -D * 0.43);
  }
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 0.96, bulk, beast: true };
}

function torsoTurret(g, H, M, s, o) {
  const bulk = o.bulk, hipY = o.hipY;
  const W = H * 0.26 * bulk, D = H * 0.24 * bulk, TH = H * 0.18;
  const y0 = hipY - H * 0.02;

  add(g, taper(W * 0.9, W * 0.72, TH * 0.55, D * 0.9, D * 0.76), M.main, 0, y0 + TH * 0.3, 0);
  add(g, cy(W * 0.34, W * 0.36, TH * 0.4, 18), M.plate, 0, y0 + TH * 0.66, 0);
  add(g, torgeo(W * 0.36, H * 0.01, 20, 6), M.dark, 0, y0 + TH * 0.62, 0, Math.PI / 2, 0, 0);
  add(g, rb(W * 0.34, TH * 0.16, D * 0.1, H * 0.01), M.glow, 0, y0 + TH * 0.7, D * 0.3);
  for (const side of [-1, 1]) {
    add(g, rb(W * 0.16, TH * 0.3, D * 0.5, H * 0.02), M.trim, side * W * 0.4, y0 + TH * 0.35, 0);
  }
  const shoulderY = y0 + TH * 0.6;
  /* layered front plate and lower belt */
  applique(g, M, W * 0.52, TH * 0.26, D * 0.12, 0, y0 + TH * 0.34, D * 0.43, { mat: M.plate });
  add(g, rb(W * 0.62, TH * 0.05, D * 0.16, H * 0.01), M.trim, 0, y0 + TH * 0.15, D * 0.36);
  for (const side of [-1, 1]) {
    sidePlate(g, M, H, { W, D, TH }, side, y0 + TH * 0.32, TH * 0.36, D * 0.62, 0);
    /* smoke-grenade tubes on the turret cheeks */
    for (let i = 0; i < 3; i++) {
      add(g, cy(H * 0.02, H * 0.02, H * 0.085, 10), M.dark,
        side * W * 0.34 + (i - 1) * H * 0.028, y0 + TH * 0.54, D * 0.24, 0.9, 0, 0);
      add(g, cy(H * 0.012, H * 0.012, H * 0.016, 8), M.accent,
        side * W * 0.34 + (i - 1) * H * 0.028, y0 + TH * 0.575, D * 0.28, 0.9, 0, 0);
    }
  }
  /* rear deck plate with louvres and bolts */
  add(g, rb(W * 0.56, TH * 0.3, H * 0.035, H * 0.01), M.plate, 0, y0 + TH * 0.32, -D * 0.45);
  for (let i = 0; i < 3; i++) {
    add(g, rb(W * 0.42, TH * 0.028, H * 0.016, 0.004), M.dark, 0, y0 + TH * (0.25 + i * 0.07), -D * 0.45 - H * 0.02);
  }
  add(g, rb(W * 0.44, TH * 0.035, H * 0.018, H * 0.006), M.accent, 0, y0 + TH * 0.45, -D * 0.45 - H * 0.016);
  for (const side of [-1, 1]) {
    add(g, cy(H * 0.011, H * 0.011, H * 0.02, 6), M.dark, side * W * 0.3, y0 + TH * 0.18, -D * 0.45 - H * 0.016, Math.PI / 2, 0, 0);
    for (let i = 0; i < 4; i++) {
      const a = Math.PI + Math.PI * (i + 0.5) / 4;
      add(g, cy(H * 0.009, H * 0.009, H * 0.016, 6), M.dark, Math.cos(a) * W * 0.36, y0 + TH * 0.62, Math.sin(a) * W * 0.36, Math.PI / 2, 0, 0);
    }
  }
  return { W, D, TH, y0, shoulderY, topY: y0 + TH * 0.86, bulk, turret: true };
}

function buildTorso(g, H, M, s, o) {
  switch (s.body) {
    case 'tower': return torsoTower(g, H, M, s, o);
    case 'slab': return torsoSlab(g, H, M, s, o);
    case 'wedge': return torsoWedge(g, H, M, s, o);
    case 'brute': return torsoBrute(g, H, M, s, o);
    case 'egg': return torsoEgg(g, H, M, s, o);
    case 'beetle': return torsoBeetle(g, H, M, s, o);
    case 'beast': return torsoBeast(g, H, M, s, o);
    case 'turret': return torsoTurret(g, H, M, s, o);
    default: return torsoBox(g, H, M, s, o);
  }
}

/* ----------------------------- heads ----------------------------- */

function headVisor(g, H, M, o) {
  const x = o.x || 0, y = o.y, z = o.z || 0, k = o.scale || 1;
  const w = H * 0.082 * k, h = H * 0.072 * k, d = H * 0.082 * k;
  add(g, cy(H * 0.022 * k, H * 0.028 * k, H * 0.03 * k, 12), M.dark, x, y - h * 0.15, z);
  add(g, rb(w, h, d, h * 0.28), M.main, x, y + h * 0.25, z);
  add(g, rb(w * 0.82, h * 0.2, d * 0.12, h * 0.06), M.glow, x, y + h * 0.32, z + d * 0.48);
  add(g, rb(w * 1.06, h * 0.12, d * 0.75, h * 0.06), M.trim, x, y + h * 0.58, z - d * 0.06);
  add(g, rb(w * 0.62, h * 0.16, d * 0.1, h * 0.04), M.dark, x, y + h * 0.12, z + d * 0.46);
  for (const side of [-1, 1]) {
    add(g, rb(w * 0.14, h * 0.34, d * 0.4, h * 0.05), M.accent, x + side * w * 0.48, y + h * 0.28, z + d * 0.1);
  }
}

function headDome(g, H, M, o) {
  const x = o.x || 0, y = o.y, z = o.z || 0, k = o.scale || 1;
  const r = H * 0.052 * k;
  add(g, cy(r * 0.9, r * 0.95, H * 0.03 * k, 14), M.dark, x, y - r * 0.2, z);
  const dome = add(g, new THREE.SphereGeometry(r, 18, 10, 0, Math.PI * 2, 0, Math.PI * 0.62), M.main, x, y + r * 0.15, z);
  add(g, cylRing(r * 0.98, H * 0.006), M.trim, x, y + r * 0.16, z, Math.PI / 2);
  add(g, rb(r * 1.3, r * 0.18, r * 0.2, r * 0.05), M.glow, x, y + r * 0.24, z + r * 0.8);
  add(g, cy(r * 0.12, r * 0.12, H * 0.06 * k, 6), M.trim, x, y + r * 1.1, z);
  add(g, spgeo(r * 0.14, 8), M.glow, x, y + r * 1.32, z);
  if (dome) dome.receiveShadow = true;
}

function headHorn(g, H, M, o) {
  const x = o.x || 0, y = o.y, z = o.z || 0, k = (o.scale || 1) * 0.92;
  const w = H * 0.058 * k, h = H * 0.078 * k, d = H * 0.066 * k;
  add(g, taper(w * 0.9, w * 0.7, h, d * 0.9, d * 0.8), M.main, x, y + h * 0.4, z);
  add(g, rb(w * 0.6, h * 0.16, d * 0.14, h * 0.05), M.glow, x, y + h * 0.42, z + d * 0.44);
  add(g, cone(w * 0.16, h * 0.9, 8), M.trim, x, y + h * 1.15, z, 0.1, 0, 0);
  for (const side of [-1, 1]) {
    add(g, cone(w * 0.22, h * 0.7, 7), M.trim, x + side * w * 0.42, y + h * 0.75, z - d * 0.1, 0, 0, side * 0.35);
    add(g, rb(w * 0.14, h * 0.42, d * 0.5, h * 0.04), M.plate, x + side * w * 0.5, y + h * 0.34, z);
  }
}

function headMantis(g, H, M, o) {
  const x = o.x || 0, y = o.y, z = o.z || 0, k = o.scale || 1;
  const w = H * 0.06 * k, h = H * 0.05 * k;
  add(g, taper(w * 0.4, w, h * 1.6, w * 0.4, w * 0.9), M.main, x, y + h * 0.7, z + h * 0.2, 0.25);
  add(g, rb(w * 0.9, h * 0.24, w * 0.3, h * 0.06), M.glow, x, y + h * 0.7, z + h * 0.75, 0.25);
  for (const side of [-1, 1]) {
    add(g, cylRing(w * 0.3, H * 0.004), M.trim, x + side * w * 0.5, y + h * 0.8, z + h * 0.4, 0, 0.3, 0);
    add(g, cone(w * 0.12, h * 1.4, 6), M.accent, x + side * w * 0.55, y + h * 1.5, z - h * 0.1, -0.4, 0, side * 0.25);
  }
}

function headBeast(g, H, M, o) {
  const x = o.x || 0, y = o.y, z = o.z || 0, k = o.scale || 1;
  const w = H * 0.07 * k, h = H * 0.055 * k;
  add(g, taper(w * 0.7, w, h * 1.3, h * 1.1, h * 1.6), M.main, x, y + h * 0.4, z + h * 0.4, 0.35);
  add(g, rb(w * 0.7, h * 0.3, h * 0.3, h * 0.1), M.dark, x, y + h * 0.32, z + h * 1.0);
  add(g, rb(w * 0.5, h * 0.2, h * 0.12, h * 0.05), M.glow, x, y + h * 0.5, z + h * 1.12);
  for (const side of [-1, 1]) {
    add(g, cone(w * 0.1, h * 0.6, 6), M.accent, x + side * w * 0.28, y + h * 0.2, z + h * 1.05, Math.PI * 0.95, 0, 0);
    add(g, cone(w * 0.12, h * 0.9, 6), M.trim, x + side * w * 0.42, y + h * 0.85, z + h * 0.1, -0.4, 0, side * 0.2);
  }
  for (let i = 0; i < 3; i++) {
    add(g, cone(H * 0.008, H * 0.03, 5), M.accent, x, y + h * 0.9 + i * H * 0.016, z - h * 0.1 - i * H * 0.01, -0.9, 0, 0);
  }
}

function headCab(g, H, M, o) {
  const x = o.x || 0, y = o.y, z = o.z || 0, k = o.scale || 1;
  const w = H * 0.11 * k, h = H * 0.085 * k, d = H * 0.1 * k;
  add(g, rb(w, h, d, h * 0.16), M.plate, x, y + h * 0.4, z);
  add(g, rb(w * 0.84, h * 0.42, d * 0.1, h * 0.08), M.glow, x, y + h * 0.52, z + d * 0.5);
  add(g, rb(w * 0.88, h * 0.1, d * 0.14, h * 0.03), M.dark, x, y + h * 0.72, z + d * 0.46);
  bolts(g, M.dark, 3, x - w * 0.3, y + h * 0.2, z + d * 0.5, w * 0.3, H * 0.004);
  add(g, cy(H * 0.008, H * 0.008, h * 0.7, 6), M.trim, x + w * 0.4, y + h * 0.95, z);
}

function headSensor(g, H, M, o) {
  const x = o.x || 0, y = o.y, z = o.z || 0, k = o.scale || 1;
  const w = H * 0.05 * k;
  add(g, rb(w, w * 0.8, w, w * 0.25), M.main, x, y + w * 0.5, z);
  add(g, cy(w * 0.28, w * 0.28, w * 1.05, 12), M.dark, x, y + w * 0.55, z + w * 0.6, Math.PI / 2);
  add(g, cy(w * 0.2, w * 0.2, w * 1.1, 12), M.glow, x, y + w * 0.55, z + w * 0.62, Math.PI / 2);
  add(g, cy(w * 0.07, w * 0.07, w * 2.4, 6), M.trim, x + w * 0.4, y + w * 1.5, z - w * 0.2);
  add(g, spgeo(w * 0.1, 8), M.accent, x + w * 0.4, y + w * 2.7, z - w * 0.2);
}

function headTriple(g, H, M, o) {
  headBeast(g, H, M, o);
  for (const side of [-1, 1]) {
    headBeast(g, H, M, {
      x: (o.x || 0) + side * H * 0.11, y: (o.y || 0) - H * 0.02,
      z: (o.z || 0) - H * 0.02, scale: (o.scale || 1) * 0.66,
    });
  }
}

function buildHead(g, H, M, s, body) {
  const o = { y: body.topY + H * 0.012 };
  switch (s.head) {
    case 'none': return;
    case 'dome': headDome(g, H, M, { ...o, scale: s.headScale }); break;
    case 'horn': headHorn(g, H, M, o); break;
    case 'mantis': headMantis(g, H, M, o); break;
    case 'jaw': headBeast(g, H, M, { ...o, scale: s.headScale }); break;
    case 'cab': headCab(g, H, M, o); break;
    case 'sensor': headSensor(g, H, M, o); break;
    case 'turret':
      add(g, cy(H * 0.035, H * 0.04, H * 0.03, 14), M.dark, 0, body.topY + H * 0.01, 0);
      add(g, rb(H * 0.07, H * 0.04, H * 0.09, H * 0.015), M.main, 0, body.topY + H * 0.04, 0);
      add(g, cy(H * 0.014, H * 0.014, H * 0.12, 10), M.trim, 0, body.topY + H * 0.04, H * 0.08, Math.PI / 2);
      break;
    case 'triple': headTriple(g, H, M, o); break;
    default: headVisor(g, H, M, { ...o });
  }
}

/* ----------------------------- arms ------------------------------ */

function hand(g, H, M, at, side, k = 1) {
  const r = H * 0.03 * k;
  add(g, rb(r * 2.2, r * 1.7, r * 2.4, r * 0.5), M.dark, at.x, at.y, at.z);
  for (let i = 0; i < 3; i++) {
    add(g, rb(r * 0.55, r * 1.7, r * 0.6, r * 0.15), M.trim,
      at.x + (i - 1) * r * 0.62, at.y - r * 1.5, at.z + r * 0.7);
  }
  add(g, rb(r * 0.55, r * 1.3, r * 0.6, r * 0.15), M.trim, at.x - side * r * 1.1, at.y - r * 0.5, at.z + r * 0.5, 0, 0, side * 0.4);
}

function armChain(g, H, M, body, side, o = {}) {
  const k = o.k || 1;
  const W = body.W, shoulderY = body.shoulderY;
  const shoulder = V(side * W * 0.62, shoulderY - H * 0.01, o.z || 0);
  const elbow = V(side * (W * 0.62 + H * 0.03 * k), shoulderY - H * 0.155, (o.z || 0) + H * 0.02);
  const wrist = V(side * (W * 0.62 + H * 0.045 * k), shoulderY - H * 0.30, (o.z || 0) + H * 0.05);

  add(g, spgeo(H * 0.042 * k, 12), M.dark, shoulder.x, shoulder.y, shoulder.z);
  rod(g, M.dark, shoulder, elbow, H * 0.03 * k);
  rod(g, M.main, lerpV(shoulder, elbow, 0.18), lerpV(shoulder, elbow, 0.84), H * 0.046 * k);
  const upperMid = lerpV(shoulder, elbow, 0.6);
  add(g, rb(H * 0.06 * k, H * 0.06 * k, H * 0.06 * k, H * 0.018), M.trim, upperMid.x, upperMid.y, upperMid.z + H * 0.02);
  /* layered upper-arm plate with seam and bolts */
  add(g, rb(H * 0.028 * k, H * 0.095 * k, H * 0.06 * k, H * 0.008), M.plate,
    upperMid.x + side * H * 0.035 * k, upperMid.y - H * 0.015, upperMid.z + H * 0.022, 0, 0, side * 0.18);
  seam(g, M, H * 0.01, H * 0.07 * k, H * 0.014, upperMid.x + side * H * 0.052 * k, upperMid.y - H * 0.015, upperMid.z + H * 0.026, { rz: side * 0.18 });
  for (const yy of [-0.04, 0.025]) {
    add(g, cy(H * 0.007, H * 0.007, H * 0.016, 6), M.dark, upperMid.x + side * H * 0.038 * k, upperMid.y + H * yy, upperMid.z + H * 0.053, Math.PI / 2, 0, 0);
  }
  add(g, spgeo(H * 0.036 * k, 12), M.dark, elbow.x, elbow.y, elbow.z);
  add(g, cy(H * 0.034 * k, H * 0.034 * k, H * 0.05 * k, 12), M.trim, elbow.x, elbow.y, elbow.z, 0, 0, Math.PI / 2);
  add(g, rb(H * 0.06 * k, H * 0.05 * k, H * 0.04 * k, H * 0.015), M.accent,
    elbow.x + side * H * 0.012, elbow.y + H * 0.006, elbow.z + H * 0.022, 0, 0, side * 0.3);
  rod(g, M.dark, elbow, wrist, H * 0.026 * k);
  rod(g, M.main, lerpV(elbow, wrist, 0.16), lerpV(elbow, wrist, 0.9), H * 0.04 * k);
  const fore = lerpV(elbow, wrist, 0.58);
  add(g, rb(H * 0.055 * k, H * 0.07 * k, H * 0.055 * k, H * 0.014), M.trim, fore.x, fore.y, fore.z + H * 0.015);
  add(g, rb(H * 0.045 * k, H * 0.02 * k, H * 0.03 * k, H * 0.006), M.accent, fore.x, fore.y - H * 0.02, fore.z + H * 0.035);
  /* outer bracer plate, seam and rivets */
  add(g, rb(H * 0.042 * k, H * 0.085 * k, H * 0.026 * k, H * 0.008), M.plate,
    fore.x + side * H * 0.034 * k, fore.y + H * 0.004, fore.z + H * 0.03, 0, 0, side * 0.1);
  seam(g, M, H * 0.012, H * 0.058 * k, H * 0.014, fore.x + side * H * 0.048 * k, fore.y + H * 0.004, fore.z + H * 0.034, { rz: side * 0.1 });
  for (const yy of [-0.028, 0.028]) {
    add(g, cy(H * 0.006, H * 0.006, H * 0.016, 6), M.dark, fore.x + side * H * 0.034 * k, fore.y + H * yy, fore.z + H * 0.044, Math.PI / 2, 0, 0);
  }
  /* ram running behind the elbow */
  piston(g, M, V(lerpV(shoulder, elbow, 0.3).x - side * H * 0.03 * k, lerpV(shoulder, elbow, 0.3).y, lerpV(shoulder, elbow, 0.3).z - H * 0.02 * k),
    V(lerpV(elbow, wrist, 0.7).x - side * H * 0.03 * k, lerpV(elbow, wrist, 0.7).y, lerpV(elbow, wrist, 0.7).z - H * 0.02 * k), H * 0.006 * k);
  if (o.hand !== false) hand(g, H, M, wrist, side, k);
  return { shoulder, elbow, wrist };
}

/* exposed shoulder mechanism: socket ring, reinforcement strap, ram and cable */
function shoulderHarness(g, H, M, body, side, o = {}) {
  const k = o.k || 1;
  const W = body.W, sy = body.shoulderY;
  const sx = side * W * 0.62;
  /* joint socket with a bright retaining ring */
  add(g, cy(H * 0.041 * k, H * 0.041 * k, H * 0.034 * k, 14), M.dark, sx, sy - H * 0.006, 0, 0, 0, Math.PI / 2);
  add(g, torgeo(H * 0.043 * k, H * 0.007, 16, 6), M.trim, sx - side * H * 0.014, sy - H * 0.006, 0, 0, Math.PI / 2, 0);
  /* bolted strap that ties the shoulder into the hull */
  add(g, rb(W * 0.17, H * 0.062, H * 0.115, H * 0.014), M.plate,
    side * W * 0.455, sy + H * 0.018, -H * 0.008, 0, side * 0.16, side * 0.07);
  add(g, rb(W * 0.14, H * 0.012, H * 0.028, 0.004), M.accent,
    side * W * 0.462, sy + H * 0.034, H * 0.038, 0, side * 0.16, side * 0.07);
  add(g, rb(W * 0.07, H * 0.018, H * 0.09, 0.005), M.dark,
    side * W * 0.48, sy + H * 0.004, -H * 0.008, 0, side * 0.16, side * 0.07);
  for (const dx of [0.42, 0.48]) {
    add(g, cy(H * 0.007, H * 0.007, H * 0.016, 6), M.dark, side * W * dx, sy + H * 0.032, H * 0.046, Math.PI / 2, 0, 0);
  }
  /* hydraulic ram and cable running behind the shoulder */
  piston(g, M, V(side * W * 0.34, sy - H * 0.085, -H * 0.042), V(sx - side * H * 0.008, sy - H * 0.024, -H * 0.048), H * 0.0075 * k);
  hose(g, M.dark, V(side * W * 0.37, sy - H * 0.135, -H * 0.03), V(sx - side * H * 0.012, sy - H * 0.072, -H * 0.055), H * 0.02, H * 0.0055 * k);
  add(g, cy(H * 0.013, H * 0.013, H * 0.024, 8), M.steel, side * W * 0.335, sy - H * 0.09, -H * 0.042, 0, 0, Math.PI / 2);
}

/* layered pauldron: shell, raised cap plate, edge bands, hinge boss and bolts.
 * Each manufacturer style keeps its own silhouette. */
function pauldron(g, H, M, body, side, o = {}) {
  const k = o.k || 1;
  const W = body.W, y = body.shoulderY + H * 0.002;
  const x = side * W * 0.7;
  const s = H * k;
  const st = o.style;

  if (st === 'round') {
    const shell = add(g, spgeo(H * 0.078 * k, 16), M.main, x, y, 0);
    shell.scale.set(1.14, 0.86, 1.08);
    add(g, rb(H * 0.15 * k, H * 0.034 * k, H * 0.155 * k, H * 0.014), M.plate,
      x - side * H * 0.008, y + H * 0.032 * k, 0, 0, 0, side * 0.08);
    add(g, rb(H * 0.122 * k, H * 0.014 * k, H * 0.04 * k, 0.006), M.accent,
      x - side * H * 0.008, y + H * 0.04 * k, H * 0.062 * k);
    seam(g, M, H * 0.1 * k, H * 0.02 * k, H * 0.018 * k, x, y - H * 0.004, H * 0.082 * k);
    add(g, rb(H * 0.12 * k, H * 0.026 * k, H * 0.125 * k, H * 0.008), M.dark, x, y - H * 0.058 * k, 0);
    add(g, cy(H * 0.034 * k, H * 0.034 * k, H * 0.024 * k, 14), M.trim, x + side * H * 0.078 * k, y, 0, 0, 0, Math.PI / 2);
    add(g, cy(H * 0.018 * k, H * 0.018 * k, H * 0.03 * k, 10), M.accent, x + side * H * 0.082 * k, y, 0, 0, 0, Math.PI / 2);
    for (const bx of [-1, 1]) {
      add(g, cy(H * 0.008, H * 0.008, H * 0.018, 6), M.dark, x + bx * H * 0.042 * k, y + H * 0.016 * k, H * 0.085 * k, Math.PI / 2, 0, 0);
    }
  } else if (st === 'fin') {
    add(g, taper(H * 0.085 * k, H * 0.025 * k, H * 0.17 * k, H * 0.11, H * 0.055), M.main,
      x, y + H * 0.03 * k, -H * 0.005, 0, 0, side * 0.35);
    add(g, rb(H * 0.075 * k, H * 0.028 * k, H * 0.10 * k, H * 0.008), M.plate,
      x - side * H * 0.018 * k, y + H * 0.024 * k, H * 0.012, 0, 0, side * 0.25);
    add(g, rb(H * 0.02, H * 0.14 * k, H * 0.085, H * 0.008), M.accent,
      x + side * H * 0.03, y + H * 0.02, -H * 0.02, 0, 0, side * 0.35);
    add(g, rb(H * 0.095 * k, H * 0.026 * k, H * 0.11 * k, H * 0.008), M.dark, x, y - H * 0.052 * k, 0);
    add(g, rb(H * 0.055 * k, H * 0.012 * k, H * 0.012 * k, 0.004), M.trim,
      x - side * H * 0.024 * k, y + H * 0.012 * k, H * 0.048, 0, 0, side * 0.25);
    add(g, cy(H * 0.028 * k, H * 0.028 * k, H * 0.022 * k, 12), M.trim, x + side * H * 0.036 * k, y - H * 0.026 * k, H * 0.018, 0, 0, Math.PI / 2);
    add(g, cy(H * 0.014 * k, H * 0.014 * k, H * 0.028 * k, 8), M.dark, x + side * H * 0.038 * k, y - H * 0.026 * k, H * 0.018, 0, 0, Math.PI / 2);
  } else if (st === 'spike') {
    add(g, rb(H * 0.105 * k, H * 0.082 * k, H * 0.118 * k, H * 0.026), M.main, x, y, 0);
    add(g, rb(H * 0.034 * k, H * 0.066 * k, H * 0.104 * k, H * 0.01), M.plate,
      x + side * H * 0.052 * k, y - H * 0.004, 0, 0, 0, side * 0.06);
    add(g, rb(H * 0.092 * k, H * 0.024 * k, H * 0.10 * k, H * 0.007), M.trim,
      x - side * H * 0.006, y + H * 0.046 * k, 0, 0, 0, side * 0.06);
    add(g, rb(H * 0.06 * k, H * 0.015 * k, H * 0.072 * k, H * 0.005), M.accent,
      x - side * H * 0.008, y + H * 0.06 * k, 0, 0, 0, side * 0.06);
    add(g, cone(H * 0.022 * k, H * 0.078 * k, 8), M.trim, x + side * H * 0.015, y + H * 0.08 * k, -H * 0.01, 0, 0, side * 0.3);
    add(g, rb(H * 0.112 * k, H * 0.026 * k, H * 0.125 * k, H * 0.008), M.dark, x, y - H * 0.052 * k, 0);
    add(g, rb(H * 0.058 * k, H * 0.034 * k, H * 0.018 * k, H * 0.006), M.accent, x, y + H * 0.006, H * 0.062 * k);
    seam(g, M, H * 0.07 * k, H * 0.012 * k, H * 0.01, x, y - H * 0.022, H * 0.066 * k);
    add(g, cy(H * 0.029 * k, H * 0.029 * k, H * 0.022 * k, 12), M.trim, x + side * H * 0.047 * k, y - H * 0.032, H * 0.02, 0, 0, Math.PI / 2);
    add(g, cy(H * 0.014 * k, H * 0.014 * k, H * 0.03 * k, 8), M.dark, x + side * H * 0.05 * k, y - H * 0.032, H * 0.02, 0, 0, Math.PI / 2);
    for (const bx of [-1, 1]) add(g, cy(H * 0.008, H * 0.008, H * 0.018, 6), M.dark, x + bx * H * 0.028 * k, y + H * 0.052 * k, H * 0.05, Math.PI / 2, 0, 0);
  } else if (st === 'slab') {
    add(g, rb(H * 0.115 * k, H * 0.088 * k, H * 0.135 * k, H * 0.012), M.main, x, y, 0, 0, 0, side * 0.12);
    add(g, rb(H * 0.108 * k, H * 0.034 * k, H * 0.122 * k, H * 0.008), M.plate,
      x + side * H * 0.006 * k, y + H * 0.032 * k, 0, 0, 0, side * 0.12);
    add(g, rb(H * 0.112 * k, H * 0.016 * k, H * 0.128 * k, H * 0.006), M.accent,
      x + side * H * 0.006 * k, y + H * 0.044 * k, 0, 0, 0, side * 0.12);
    add(g, rb(H * 0.10 * k, H * 0.026 * k, H * 0.118 * k, H * 0.008), M.trim,
      x - side * H * 0.004 * k, y - H * 0.052 * k, 0, 0, 0, side * 0.12);
    add(g, rb(H * 0.048 * k, H * 0.052 * k, H * 0.018 * k, H * 0.006), M.plate,
      x - side * H * 0.018 * k, y - H * 0.004, H * 0.07 * k, 0, 0, side * 0.12);
    seam(g, M, H * 0.014 * k, H * 0.06 * k, H * 0.02 * k, x + side * H * 0.026 * k, y, H * 0.072 * k, { rz: side * 0.12 });
    hazard(g, M, H * 0.054 * k, H * 0.021 * k, x + side * H * 0.012, y - H * 0.024, H * 0.076 * k);
    add(g, cy(H * 0.03 * k, H * 0.03 * k, H * 0.024 * k, 12), M.trim, x + side * H * 0.054 * k, y - H * 0.028, H * 0.012, 0, 0, Math.PI / 2);
    add(g, cy(H * 0.015 * k, H * 0.015 * k, H * 0.03 * k, 8), M.dark, x + side * H * 0.056 * k, y - H * 0.028, H * 0.012, 0, 0, Math.PI / 2);
    for (let i = -1; i <= 1; i++) add(g, cy(H * 0.008, H * 0.008, H * 0.018, 6), M.dark, x + i * H * 0.032 * k, y + H * 0.032 * k, H * 0.065 * k, Math.PI / 2, 0, 0);
  } else {
    add(g, rb(H * 0.09 * k, H * 0.076 * k, H * 0.112 * k, H * 0.024), M.main, x, y, 0);
    add(g, rb(H * 0.086 * k, H * 0.022 * k, H * 0.102 * k, H * 0.006), M.plate,
      x - side * H * 0.004 * k, y + H * 0.04 * k, 0);
    add(g, rb(H * 0.09 * k, H * 0.014 * k, H * 0.112 * k, H * 0.006), M.accent, x, y + H * 0.038 * k, 0);
    add(g, rb(H * 0.058 * k, H * 0.048 * k, H * 0.02 * k, H * 0.008), M.trim, x, y - H * 0.004, H * 0.062 * k);
    seam(g, M, H * 0.046 * k, H * 0.008 * k, H * 0.008, x, y + H * 0.006, H * 0.074 * k);
    seam(g, M, H * 0.01 * k, H * 0.036 * k, H * 0.008, x, y - H * 0.006, H * 0.075 * k);
    add(g, rb(H * 0.092 * k, H * 0.026 * k, H * 0.112 * k, H * 0.008), M.dark, x, y - H * 0.052 * k, 0);
    add(g, cy(H * 0.03 * k, H * 0.03 * k, H * 0.022 * k, 12), M.trim, x + side * H * 0.044 * k, y - H * 0.028, H * 0.018, 0, 0, Math.PI / 2);
    add(g, cy(H * 0.015 * k, H * 0.015 * k, H * 0.028 * k, 8), M.dark, x + side * H * 0.046 * k, y - H * 0.028, H * 0.018, 0, 0, Math.PI / 2);
    bolts(g, M.dark, 2, x - H * 0.022, y + H * 0.036, H * 0.061 * k, H * 0.04, H * 0.007);
  }
}

function buildArms(g, H, M, s, body) {
  const lang = s.lang;
  const style = lang === 'round' || lang === 'elegant' ? 'round'
    : lang === 'sleek' ? 'fin'
    : lang === 'heavy' || lang === 'gothic' ? 'spike'
    : lang === 'slab' || lang === 'industrial' ? 'slab'
    : 'utility';

  const spin = [];
  if (s.arms === 'none') return spin;

  const heavy = s.arms === 'heavy';
  const k = heavy ? 1.35 : (s.arms === 'utility' || s.arms === 'claw') ? 1.12 : 1;

  for (const side of [-1, 1]) {
    shoulderHarness(g, H, M, body, side, { k: heavy ? 1.12 : 1 });
    pauldron(g, H, M, body, side, { k: heavy ? 1.12 : 1, style });
    armChain(g, H, M, body, side, { k });
  }

  /* forearm / weapon fit */
  const W = body.W, shoulderY = body.shoulderY;
  const side = 1;
  const wristX = W * 0.62 + H * 0.045;
  const wristY = shoulderY - H * 0.30;

  if (s.arms === 'rifle') {
    for (const sd of [-1, 1]) {
      const x = sd * wristX, y = wristY - H * 0.01;
      add(g, rb(H * 0.05, H * 0.05, H * 0.17, H * 0.014), M.dark, x, y, H * 0.05);
      add(g, cy(H * 0.014, H * 0.014, H * 0.2, 10), M.trim, x, y + H * 0.008, H * 0.16, Math.PI / 2);
      add(g, rb(H * 0.06, H * 0.03, H * 0.09, H * 0.012), M.main, x, y + H * 0.045, H * 0.02);
      add(g, rb(H * 0.04, H * 0.02, H * 0.05, H * 0.008), M.accent, x, y - H * 0.03, -H * 0.02);
    }
  }
  if (s.arms === 'cannon') {
    const x = wristX, y = wristY - H * 0.015;
    add(g, rb(H * 0.11, H * 0.095, H * 0.1, H * 0.02), M.dark, x, y, 0);
    add(g, rb(H * 0.09, H * 0.075, H * 0.12, H * 0.02), M.main, x, y, H * 0.02);
    for (let i = 0; i < 3; i++) {
      add(g, cy(H * 0.012, H * 0.012, H * 0.16, 8), M.trim, x + (i - 1) * H * 0.026, y - H * 0.005, H * 0.13, Math.PI / 2);
    }
    add(g, rb(H * 0.1, H * 0.02, H * 0.04, H * 0.008), M.accent, x, y + H * 0.05, H * 0.02);
  }
  if (s.arms === 'blade') {
    for (const sd of [-1, 1]) {
      add(g, rb(H * 0.014, H * 0.26, H * 0.05, H * 0.006), M.accent,
        sd * wristX, wristY - H * 0.14, H * 0.05, 0.35, 0, 0);
      add(g, rb(H * 0.03, H * 0.06, H * 0.045, H * 0.008), M.trim, sd * wristX, wristY - H * 0.02, H * 0.02);
    }
  }
  if (s.arms === 'claw') {
    for (const sd of [-1, 1]) {
      const x = sd * wristX;
      add(g, rb(H * 0.07, H * 0.06, H * 0.075, H * 0.015), M.dark, x, wristY, H * 0.02);
      for (const c of [-1, 1]) {
        add(g, rb(H * 0.022, H * 0.13, H * 0.05, H * 0.007), M.trim,
          x + c * H * 0.03, wristY - H * 0.08, H * 0.06, 0.45, 0, -c * 0.16);
        add(g, cone(H * 0.016, H * 0.05, 6), M.accent,
          x + c * H * 0.042, wristY - H * 0.15, H * 0.085, 0.45 + Math.PI, 0, -c * 0.16);
      }
    }
  }
  if (s.arms === 'utility') {
    for (const sd of [-1, 1]) {
      const x = sd * wristX;
      add(g, rb(H * 0.05, H * 0.05, H * 0.06, H * 0.012), M.trim, x, wristY, H * 0.02);
      rod(g, M.dark, V(x, wristY, H * 0.03), V(x, wristY - H * 0.09, H * 0.09), H * 0.008);
      add(g, rb(H * 0.03, H * 0.03, H * 0.04, H * 0.008), M.steel, x, wristY - H * 0.10, H * 0.09, 0.4);
      add(g, rb(H * 0.05, H * 0.02, H * 0.05, H * 0.006), M.accent, x, wristY + H * 0.03, H * 0.02);
    }
  }
  if (s.arms === 'pod') {
    for (const sd of [-1, 1]) {
      add(g, rb(H * 0.09, H * 0.11, H * 0.12, H * 0.02), M.main, sd * wristX, wristY, H * 0.02);
      add(g, rb(H * 0.07, H * 0.07, H * 0.02, H * 0.006), M.dark, sd * wristX, wristY, H * 0.085);
      add(g, cy(H * 0.012, H * 0.012, H * 0.02, 8), M.glow, sd * wristX, wristY, H * 0.1, Math.PI / 2);
    }
  }
  if (s.arms === 'tendril') {
    for (const sd of [-1, 1]) {
      for (let i = 0; i < 3; i++) {
        const a = (i / 3) * Math.PI - Math.PI / 2;
        const start = V(sd * wristX, wristY, H * 0.01);
        const mid = start.clone().add(V(sd * Math.sin(a) * H * 0.06, -H * 0.09, H * 0.05 + Math.cos(a) * H * 0.04));
        const end = mid.clone().add(V(sd * H * 0.03, -H * 0.09, H * 0.06));
        rod(g, M.main, start, mid, H * 0.011, 7);
        rod(g, M.plate, mid, end, H * 0.008, 7);
        add(g, spgeo(H * 0.009, 7), M.glow, end.x, end.y, end.z);
      }
    }
  }
  if (s.arms === 'crane') {
    for (const sd of [-1, 1]) {
      const base = V(sd * (W * 0.62 + H * 0.03), shoulderY - H * 0.22, H * 0.04);
      rod(g, M.main, base, base.clone().add(V(sd * H * 0.02, -H * 0.13, H * 0.12)), H * 0.013);
      const tip = base.clone().add(V(sd * H * 0.02, -H * 0.13, H * 0.12));
      add(g, cy(H * 0.018, H * 0.018, H * 0.05, 10), M.trim, tip.x, tip.y, tip.z, Math.PI / 2);
      add(g, cone(H * 0.012, H * 0.06, 6), M.steel, tip.x, tip.y - H * 0.05, tip.z + H * 0.02, Math.PI);
    }
  }
  return spin;
}

/* ------------------------------ gear ----------------------------- */

const GEAR = {
  crane(g, H, M, b, s) {
    const y = b.shoulderY + H * 0.06;
    add(g, cy(H * 0.03, H * 0.035, H * 0.04, 10), M.dark, 0, y, -b.D * 0.42);
    rod(g, M.trim, V(0, y, -b.D * 0.42), V(H * 0.02, y + H * 0.16, b.D * 0.05), H * 0.016, 8);
    rod(g, M.accent, V(H * 0.02, y + H * 0.16, b.D * 0.05), V(H * 0.02, y + H * 0.24, b.D * 0.42), H * 0.011, 7);
    for (let i = 0; i < 4; i++) {
      add(g, rb(H * 0.05, H * 0.006, H * 0.006, 0.002), M.dark,
        H * 0.02, y + H * (0.17 + i * 0.018), b.D * (0.1 + i * 0.08));
    }
    add(g, cy(H * 0.006, H * 0.006, H * 0.09, 6), M.steel, H * 0.02, y + H * 0.19, b.D * 0.42);
    add(g, torgeo(H * 0.024, H * 0.007, 12, 5), M.accent, H * 0.02, y + H * 0.13, b.D * 0.42);
    add(g, rb(H * 0.04, H * 0.03, H * 0.05, H * 0.01), M.dark, H * 0.02, y + H * 0.09, b.D * 0.42);
  },
  hook(g, H, M, b) {
    for (const sd of [-1, 1]) {
      const y = b.shoulderY - H * 0.02;
      add(g, rb(H * 0.03, H * 0.03, H * 0.12, H * 0.008), M.trim, sd * b.W * 0.42, y, b.D * 0.5);
      const c = add(g, torgeo(H * 0.05, H * 0.013, 14, 6), M.accent, sd * b.W * 0.42, y - H * 0.06, b.D * 0.56, 0.6);
      c.rotation.z = sd * 0.3;
    }
  },
  drill(g, H, M) {
    const y = H * 0.26, z = H * 0.36;
    add(g, cy(H * 0.055, H * 0.07, H * 0.16, 16), M.dark, 0, y, z - H * 0.06);
    add(g, cone(H * 0.07, H * 0.24, 14), M.accent, 0, y, z + H * 0.14, Math.PI / 2);
    add(g, torgeo(H * 0.055, H * 0.01, 16, 6), M.trim, 0, y, z + H * 0.02, Math.PI / 2);
  },
  drillBig(g, H, M) {
    const spin = [];
    const z = H * 0.42;
    add(g, cy(H * 0.20, H * 0.23, H * 0.34, 20), M.main, 0, H * 0.36, z - H * 0.1, Math.PI / 2);
    add(g, torgeo(H * 0.22, H * 0.02, 22, 8), M.trim, 0, H * 0.36, z + H * 0.06, Math.PI / 2);
    for (let i = 0; i < 10; i++) {
      const a = (i / 10) * Math.PI * 2;
      add(g, rb(H * 0.02, H * 0.14, H * 0.03, H * 0.006), M.accent,
        Math.cos(a) * H * 0.21, H * 0.36 + Math.sin(a) * H * 0.21, z + H * 0.02, 0, 0, -a);
    }
    add(g, cone(H * 0.19, H * 0.3, 18), M.steel, 0, H * 0.36, z + H * 0.28, Math.PI / 2);
    return spin;
  },
  cannon(g, H, M, b, s) {
    const spin = [];
    const sd = 1;
    const x = sd * b.W * 0.34, y = b.shoulderY + H * 0.075;
    add(g, rb(H * 0.075, H * 0.06, H * 0.2, H * 0.015), M.dark, x, y, -H * 0.02);
    add(g, rb(H * 0.065, H * 0.05, H * 0.12, H * 0.012), M.main, x, y + H * 0.01, -H * 0.02);
    const barrel = add(g, cy(H * 0.019, H * 0.019, H * 0.3, 12), M.trim, x, y + H * 0.012, H * 0.16, Math.PI / 2);
    for (let i = 0; i < 2; i++) {
      add(g, torgeo(H * 0.023, H * 0.006, 12, 5), M.accent, x, y + H * 0.012, H * 0.1 + i * H * 0.06, Math.PI / 2);
    }
    add(g, cy(H * 0.026, H * 0.026, H * 0.03, 12), M.accent, x, y + H * 0.012, H * 0.3, Math.PI / 2);
    return spin;
  },
  railgun(g, H, M, b) {
    const x = 0, y = b.shoulderY + H * 0.05, z = -b.D * 0.1;
    add(g, rb(H * 0.1, H * 0.05, H * 0.16, H * 0.015), M.dark, x, y, z);
    for (const sd of [-1, 1]) {
      add(g, rb(H * 0.02, H * 0.05, H * 0.42, H * 0.006), M.trim, x + sd * H * 0.038, y + H * 0.03, z + H * 0.18);
      add(g, rb(H * 0.012, H * 0.03, H * 0.36, H * 0.004), M.accent, x + sd * H * 0.038, y + H * 0.03, z + H * 0.2);
    }
    for (let i = 0; i < 4; i++) {
      add(g, rb(H * 0.09, H * 0.012, H * 0.02, 0.003), M.dark, x, y + H * 0.055, z + H * (0.02 + i * 0.09));
    }
  },
  missiles(g, H, M, b) {
    for (const sd of [-1, 1]) {
      const x = sd * b.W * 0.32, y = b.shoulderY + H * 0.03;
      add(g, rb(H * 0.11, H * 0.08, H * 0.11, H * 0.015), M.main, x, y, -b.D * 0.25, 0, 0, sd * 0.15);
      for (let i = 0; i < 3; i++) {
        for (let j = 0; j < 2; j++) {
          add(g, cy(H * 0.011, H * 0.011, H * 0.02, 8), M.dark,
            x + (i - 1) * H * 0.03, y + (j - 0.5) * H * 0.026, -b.D * 0.25 + H * 0.058, Math.PI / 2, 0, 0);
        }
      }
    }
  },
  pod(g, H, M, b) {
    for (const sd of [-1, 1]) {
      const x = sd * b.W * 0.4, y = b.shoulderY + H * 0.06;
      add(g, rb(H * 0.07, H * 0.09, H * 0.09, H * 0.02), M.plate, x, y, -b.D * 0.2);
      add(g, rb(H * 0.06, H * 0.02, H * 0.08, H * 0.006), M.dark, x, y + H * 0.05, -b.D * 0.2);
      add(g, cy(H * 0.01, H * 0.01, H * 0.02, 8), M.glow, x, y - H * 0.02, -b.D * 0.2 - H * 0.05, Math.PI / 2);
    }
  },
  shieldDisc(g, H, M, b) {
    const sd = -1;
    const x = sd * (b.W * 0.72 + H * 0.03), y = b.shoulderY - H * 0.12, z = -H * 0.02;
    const disc = add(g, cy(H * 0.20, H * 0.20, H * 0.03, 24), M.main, x, y, z, 0, 0, Math.PI / 2);
    for (let i = 0; i < 3; i++) {
      add(g, cylRing(H * (0.06 + i * 0.05), H * 0.005), M.trim, x + sd * H * 0.018, y, z, 0, Math.PI / 2);
    }
    add(g, cy(H * 0.05, H * 0.05, H * 0.04, 16), M.accent, x + sd * H * 0.022, y, z, 0, 0, Math.PI / 2);
    add(g, rb(H * 0.03, H * 0.09, H * 0.05, H * 0.01), M.dark, x, y + H * 0.2, z);
    return disc;
  },
  radar(g, H, M, b) {
    const dish = add(g, new THREE.SphereGeometry(H * 0.075, 18, 10, 0, Math.PI * 2, 0, Math.PI / 2.6), M.plate,
      b.W * 0.22, b.shoulderY + H * 0.15, -b.D * 0.2);
    dish.rotation.set(-1.0, 0.5, 0);
    dish.material.side = THREE.DoubleSide;
    rod(g, M.dark, V(b.W * 0.22, b.shoulderY + H * 0.05, -b.D * 0.2), V(b.W * 0.22, b.shoulderY + H * 0.14, -b.D * 0.2), H * 0.008);
    add(g, cy(H * 0.005, H * 0.005, H * 0.1, 6), M.steel, b.W * 0.22, b.shoulderY + H * 0.2, -b.D * 0.14, -0.9);
  },
  wing(g, H, M, b, s) {
    const base = b.shoulderY + H * 0.02;
    for (const sd of [-1, 1]) {
      const w = add(g, taper(H * 0.30, H * 0.02, H * 0.03, H * 0.16, H * 0.05), M.main,
        sd * (b.W * 0.7 + H * 0.15), base, -b.D * 0.35, 0, sd * 0.5, sd * 0.12);
      add(g, rb(H * 0.22, H * 0.006, H * 0.02, 0.002), M.accent,
        sd * (b.W * 0.74 + H * 0.18), base + H * 0.02, -b.D * 0.34, 0, sd * 0.5, sd * 0.12);
      add(g, rb(H * 0.012, H * 0.16, H * 0.02, 0.003), M.trim,
        sd * (b.W * 0.62 + H * 0.05), base + H * 0.01, -b.D * 0.35, 0, sd * 0.5, sd * 0.12);
      if (w) w.castShadow = true;
    }
  },
  fin(g, H, M, b) {
    for (const sd of [-1, 1]) {
      add(g, taper(H * 0.14, H * 0.02, H * 0.22, H * 0.03, H * 0.01), M.trim,
        sd * H * 0.04, b.topY - H * 0.02, -b.D * 0.5, -0.4, 0, sd * 0.15);
    }
    add(g, taper(H * 0.03, H * 0.01, H * 0.16, H * 0.12, H * 0.04), M.main, 0, b.topY + H * 0.02, -b.D * 0.4, -0.5);
  },
  turbine(g, H, M, b) {
    for (const sd of [-1, 1]) {
      const x = sd * (b.W * 0.62 + H * 0.06), y = b.shoulderY + H * 0.02;
      add(g, cy(H * 0.085, H * 0.075, H * 0.13, 20), M.dark, x, y, -b.D * 0.3, Math.PI / 2);
      add(g, cy(H * 0.075, H * 0.075, H * 0.015, 20), M.glow, x, y, -b.D * 0.3 + H * 0.068, Math.PI / 2);
      for (let i = 0; i < 5; i++) {
        add(g, rb(H * 0.012, H * 0.06, H * 0.01, 0.002), M.trim,
          x, y + Math.cos(i / 5 * Math.PI * 2) * H * 0.04, -b.D * 0.3 + Math.sin(i / 5 * Math.PI * 2) * H * 0.04,
          0, 0, i / 5 * Math.PI);
      }
      add(g, rb(H * 0.05, H * 0.09, H * 0.16, H * 0.02), M.main, x, y, -b.D * 0.15);
    }
  },
  crate(g, H, M, b) {
    const y = b.shoulderY - H * 0.09, z = -b.D * 0.72;
    add(g, rb(b.W * 0.62, H * 0.13, b.D * 0.36, H * 0.015), M.main, 0, y, z);
    add(g, rb(b.W * 0.64, H * 0.014, b.D * 0.38, 0.004), M.dark, 0, y + H * 0.06, z);
    for (let i = 0; i < 3; i++) {
      add(g, rb(b.W * 0.56, H * 0.006, H * 0.006, 0.002), M.dark, 0, y - H * 0.01 + i * H * 0.03, z + b.D * 0.19);
    }
    for (const sd of [-1, 1]) {
      add(g, rb(H * 0.02, H * 0.11, H * 0.02, 0.004), M.trim, sd * b.W * 0.3, y, z + b.D * 0.17);
    }
  },
  panel(g, H, M, b) {
    for (const sd of [-1, 1]) {
      add(g, rb(H * 0.03, H * 0.34, H * 0.26, H * 0.012), M.main,
        sd * (b.W * 0.6 + H * 0.03), b.shoulderY + H * 0.05, -H * 0.02, 0, sd * 0.16, sd * 0.04);
      add(g, rb(H * 0.012, H * 0.3, H * 0.05, 0.004), M.accent,
        sd * (b.W * 0.6 + H * 0.045), b.shoulderY + H * 0.05, H * 0.09, 0, sd * 0.16, sd * 0.04);
      add(g, rb(H * 0.012, H * 0.22, H * 0.03, 0.004), M.trim,
        sd * (b.W * 0.6 + H * 0.045), b.shoulderY + H * 0.05, -H * 0.11, 0, sd * 0.16, sd * 0.04);
      rod(g, M.dark, V(sd * b.W * 0.5, b.shoulderY, 0), V(sd * (b.W * 0.6 + H * 0.03), b.shoulderY + H * 0.05, -H * 0.02), H * 0.01);
    }
  },
  antenna(g, H, M, b) {
    const x = b.W * 0.3;
    rod(g, M.trim, V(x, b.topY, -b.D * 0.3), V(x + H * 0.02, b.topY + H * 0.24, -b.D * 0.32), H * 0.004, 5);
    add(g, spgeo(H * 0.008, 6), M.accent, x + H * 0.02, b.topY + H * 0.25, -b.D * 0.32);
    rod(g, M.trim, V(-b.W * 0.26, b.topY, -b.D * 0.35), V(-b.W * 0.3, b.topY + H * 0.16, -b.D * 0.4), H * 0.003, 5);
  },
  jet(g, H, M, b) {
    for (const sd of [-1, 1]) {
      add(g, cy(H * 0.045, H * 0.055, H * 0.12, 16), M.dark, sd * b.W * 0.3, b.shoulderY - H * 0.06, -b.D * 0.75, Math.PI / 2);
      add(g, cy(H * 0.04, H * 0.04, H * 0.01, 16), M.glow, sd * b.W * 0.3, b.shoulderY - H * 0.06, -b.D * 0.82, Math.PI / 2);
    }
  },
  drum(g, H, M, b) {
    const y = b.shoulderY + H * 0.05, z = -b.D * 0.5;
    const drum = add(g, cy(H * 0.09, H * 0.09, H * 0.22, 18), M.trim, 0, y, z, 0, 0, Math.PI / 2);
    for (let i = 0; i < 3; i++) {
      add(g, torgeo(H * 0.092, H * 0.006, 18, 6), M.dark, -H * 0.08 + i * H * 0.08, y, z, 0, 0, Math.PI / 2);
    }
    add(g, cy(H * 0.03, H * 0.03, H * 0.24, 10), M.accent, 0, y, z, 0, 0, Math.PI / 2);
    return drum;
  },
  tank(g, H, M, b) {
    for (const sd of [-1, 1]) {
      add(g, cy(H * 0.05, H * 0.05, H * 0.2, 14), M.main, sd * b.W * 0.5, b.shoulderY - H * 0.1, -b.D * 0.6, Math.PI / 2);
      add(g, spgeo(H * 0.05, 12), M.main, sd * b.W * 0.5, b.shoulderY - H * 0.1, -b.D * 0.6 + H * 0.1);
    }
  },
  spines(g, H, M, b) {
    for (let i = 0; i < 5; i++) {
      const z = -b.D * 0.5 + i * b.D * 0.24;
      add(g, cone(H * 0.014, H * 0.09, 6), M.accent, 0, b.topY + H * 0.02, z, -0.7, 0, 0);
    }
  },
  tentacle(g, H, M, b) {
    for (let i = 0; i < 5; i++) {
      const a = (i / 5 - 0.5) * 1.9;
      const base = V(Math.sin(a) * b.W * 0.4, b.shoulderY - H * 0.02, -b.D * 0.4);
      const mid = base.clone().add(V(Math.sin(a) * H * 0.10, H * 0.06, -H * 0.10));
      const tip = mid.clone().add(V(Math.sin(a) * H * 0.07, -H * 0.11, -H * 0.06));
      rod(g, M.main, base, mid, H * 0.012, 7);
      rod(g, M.plate, mid, tip, H * 0.008, 7);
      add(g, spgeo(H * 0.008, 6), M.glow, tip.x, tip.y, tip.z);
    }
  },
  disc(g, H, M, b) {
    for (const sd of [-1, 1]) {
      const x = sd * (b.W * 0.55 + H * 0.05);
      const d = add(g, cy(H * 0.13, H * 0.13, H * 0.02, 24), M.plate, x, b.shoulderY + H * 0.02, -H * 0.01, 0, 0, Math.PI / 2);
      add(g, cylRing(H * 0.11, H * 0.006), M.trim, x + sd * H * 0.012, b.shoulderY + H * 0.02, -H * 0.01, 0, Math.PI / 2);
      add(g, cy(H * 0.03, H * 0.03, H * 0.024, 14), M.accent, x + sd * H * 0.014, b.shoulderY + H * 0.02, -H * 0.01, 0, 0, Math.PI / 2);
      return d;
    }
  },
  saw(g, H, M, b) {
    const x = b.W * 0.72, y = b.shoulderY - H * 0.28;
    const blade = add(g, cy(H * 0.075, H * 0.075, H * 0.02, 22), M.steel, x, y, H * 0.06, 0, 0, Math.PI / 2);
    for (let i = 0; i < 10; i++) {
      const a = (i / 10) * Math.PI * 2;
      add(g, rb(H * 0.016, H * 0.02, H * 0.026, 0.003), M.accent,
        x + H * 0.008, y + Math.cos(a) * H * 0.078, H * 0.06 + Math.sin(a) * H * 0.078, a);
    }
    return blade;
  },
  lance(g, H, M, b) {
    const x = b.W * 0.66, y = b.shoulderY - H * 0.22;
    add(g, cy(H * 0.012, H * 0.012, H * 0.46, 10), M.trim, x, y, H * 0.16, Math.PI / 2);
    add(g, cone(H * 0.022, H * 0.09, 10), M.accent, x, y, H * 0.42, Math.PI / 2);
    add(g, rb(H * 0.05, H * 0.08, H * 0.1, H * 0.012), M.main, x, y + H * 0.02, H * 0.02);
  },
  rifle(g, H, M, b) {
    const y = b.shoulderY - H * 0.3;
    const sd = 1;
    const x = sd * (b.W * 0.62 + H * 0.045);
    add(g, rb(H * 0.055, H * 0.055, H * 0.2, H * 0.012), M.dark, x, y, H * 0.06);
    add(g, cy(H * 0.013, H * 0.013, H * 0.26, 10), M.trim, x, y + H * 0.01, H * 0.2, Math.PI / 2);
    add(g, rb(H * 0.07, H * 0.03, H * 0.1, H * 0.01), M.main, x, y + H * 0.05, H * 0.02);
    add(g, rb(H * 0.03, H * 0.02, H * 0.06, 0.006), M.accent, x, y - H * 0.04, -H * 0.01);
  },
  fist(g, H, M, b) {
    for (const sd of [-1, 1]) {
      const x = sd * (b.W * 0.62 + H * 0.045), y = b.shoulderY - H * 0.34;
      add(g, rb(H * 0.09, H * 0.09, H * 0.09, H * 0.02), M.main, x, y, H * 0.02);
      add(g, rb(H * 0.1, H * 0.02, H * 0.1, H * 0.006), M.accent, x, y + H * 0.045, H * 0.02);
      for (let i = 0; i < 3; i++) {
        add(g, rb(H * 0.024, H * 0.04, H * 0.05, H * 0.008), M.trim, x + (i - 1) * H * 0.028, y - H * 0.055, H * 0.05);
      }
    }
  },
  farmTool(g, H, M, b) {
    for (const sd of [-1, 1]) {
      const x = sd * (b.W * 0.62 + H * 0.04), y = b.shoulderY - H * 0.3;
      for (let i = 0; i < 4; i++) {
        add(g, cone(H * 0.008, H * 0.07, 5), M.steel, x + (i - 1.5) * H * 0.022, y - H * 0.03, H * 0.08, 0.9);
      }
      add(g, rb(H * 0.09, H * 0.02, H * 0.02, 0.005), M.trim, x, y, H * 0.04);
    }
  },
  dronePod(g, H, M) {
    const p = add(g, new THREE.SphereGeometry(H * 0.045, 14, 10), M.plate, H * 0.32, H * 0.82, -H * 0.06);
    add(g, cylRing(H * 0.047, H * 0.006), M.trim, H * 0.32, H * 0.82, -H * 0.06, Math.PI / 2);
    add(g, spgeo(H * 0.013, 8), M.glow, H * 0.34, H * 0.82, -H * 0.02);
    p.userData.pulse = 0.02;
    return [p];
  },
  legs6() { return []; },
};

/* ------------------------ manufacturer garnish ------------------- */

function garnish(g, H, M, b, s) {
  const lang = s.lang;
  const spin = [];
  if (lang === 'round') {
    /* Evantis: rounded cowls and a crest */
    for (const sd of [-1, 1]) {
      const c = add(g, spgeo(H * 0.06, 14), M.plate, sd * b.W * 0.36, b.shoulderY + H * 0.04, b.D * 0.2);
      c.scale.set(1.2, 0.7, 1.1);
    }
    add(g, rb(H * 0.02, H * 0.1, H * 0.16, H * 0.008), M.accent, 0, b.topY + H * 0.06, -b.D * 0.2, -0.3);
  } else if (lang === 'sleek') {
    /* Contour: swept fins and sensor blades */
    for (const sd of [-1, 1]) {
      add(g, taper(H * 0.11, H * 0.02, H * 0.07, H * 0.02, H * 0.01), M.trim,
        sd * (b.W * 0.5 + H * 0.04), b.shoulderY + H * 0.05, -b.D * 0.35, -0.25, sd * 0.4, sd * 0.3);
    }
    add(g, rb(H * 0.28, H * 0.008, H * 0.03, 0.002), M.accent, 0, b.shoulderY + H * 0.02, b.D * 0.5);
  } else if (lang === 'elegant') {
    /* Sakura: tall blade shoulders and a crest */
    for (const sd of [-1, 1]) {
      add(g, taper(H * 0.06, H * 0.015, H * 0.24, H * 0.03, H * 0.01), M.plate,
        sd * (b.W * 0.66 + H * 0.05), b.shoulderY + H * 0.10, -H * 0.01, 0, 0, sd * 0.24);
      add(g, rb(H * 0.012, H * 0.16, H * 0.02, 0.004), M.accent,
        sd * (b.W * 0.66 + H * 0.06), b.shoulderY + H * 0.12, H * 0.005, 0, 0, sd * 0.24);
    }
    add(g, cone(H * 0.02, H * 0.09, 8), M.accent, 0, b.topY + H * 0.1, -H * 0.02, -0.2);
  } else if (lang === 'slab') {
    /* Thatcher: bolt-on slab armour and hazard chevrons */
    for (const sd of [-1, 1]) {
      add(g, rb(H * 0.03, H * 0.16, H * 0.2, H * 0.01), M.plate, sd * (b.W * 0.55), b.shoulderY - H * 0.06, 0, 0, 0, sd * 0.06);
    }
    hazard(g, M, H * 0.14, H * 0.03, 0, b.shoulderY - H * 0.13, b.D * 0.52);
  } else if (lang === 'gothic') {
    /* Stefanus: ribbed arches and a tall crest */
    for (let i = 0; i < 3; i++) {
      add(g, torgeo(b.W * (0.26 - i * 0.02), H * 0.007, 18, 6), M.accent,
        0, b.shoulderY - H * 0.1 + i * H * 0.05, b.D * 0.55, 0, 0, 0);
    }
    add(g, rb(H * 0.018, H * 0.16, H * 0.1, H * 0.006), M.trim, 0, b.topY + H * 0.08, -b.D * 0.2, -0.15);
    for (const sd of [-1, 1]) {
      add(g, cone(H * 0.018, H * 0.11, 8), M.trim, sd * H * 0.05, b.topY + H * 0.1, -b.D * 0.22, -0.2, 0, sd * 0.3);
    }
  } else if (lang === 'aquatic') {
    /* Aegean: ballast tanks and portholes */
    for (const sd of [-1, 1]) {
      const tank = add(g, cy(H * 0.045, H * 0.045, H * 0.22, 14), M.plate, sd * b.W * 0.42, b.shoulderY - H * 0.08, -b.D * 0.6, 0.3);
      add(g, spgeo(H * 0.045, 12), M.plate, sd * b.W * 0.42, b.shoulderY + H * 0.02, -b.D * 0.66);
      add(g, cylRing(H * 0.024, H * 0.006), M.glow, sd * b.W * 0.36, b.shoulderY - H * 0.02, b.D * 0.5, Math.PI / 2);
    }
  } else if (lang === 'crystal') {
    /* Aeon: floating shards */
    for (let i = 0; i < 6; i++) {
      const a = (i / 6) * Math.PI * 2;
      const c = add(g, new THREE.OctahedronGeometry(H * 0.03, 0), M.glow,
        Math.cos(a) * b.W * 0.62, b.shoulderY + H * (0.08 + Math.sin(a * 2) * 0.05), Math.sin(a) * b.D * 0.55);
      c.userData.pulse = 0.03;
      spin.push(c);
    }
  } else if (lang === 'industrial' || lang === 'agri') {
    /* exposed hydraulics and a hazard band */
    for (const sd of [-1, 1]) {
      rod(g, M.steel, V(sd * b.W * 0.3, b.y0 + H * 0.02, -b.D * 0.4), V(sd * b.W * 0.42, b.shoulderY - H * 0.06, -b.D * 0.35), H * 0.008, 6);
      add(g, cy(H * 0.014, H * 0.014, H * 0.05, 8), M.trim, sd * b.W * 0.3, b.y0 + H * 0.05, -b.D * 0.42, 0.4);
      hazard(g, M, H * 0.07, H * 0.02, sd * b.W * 0.42, b.shoulderY - H * 0.12, b.D * 0.5);
    }
  } else if (lang === 'heavy') {
    /* Herrsch: bolted reinforcement and angled spikes */
    for (const sd of [-1, 1]) {
      add(g, cone(H * 0.018, H * 0.075, 8), M.trim, sd * b.W * 0.46, b.shoulderY + H * 0.075, -b.D * 0.15, -0.35, 0, sd * 0.55);
      add(g, rb(H * 0.02, H * 0.12, H * 0.16, H * 0.006), M.plate, sd * b.W * 0.55, b.shoulderY - H * 0.03, -b.D * 0.2, 0, 0, sd * 0.08);
    }
    add(g, rb(H * 0.2, H * 0.05, H * 0.06, H * 0.012), M.dark, 0, b.y0 + H * 0.04, b.D * 0.5);
  } else if (lang === 'asymmetric') {
    /* TJG: mismatched plates */
    add(g, rb(H * 0.08, H * 0.12, H * 0.06, H * 0.01), M.accent, b.W * 0.36, b.shoulderY - H * 0.05, b.D * 0.45, 0, 0, 0.3);
    add(g, rb(H * 0.05, H * 0.06, H * 0.05, H * 0.008), M.plate, -b.W * 0.4, b.shoulderY + H * 0.03, b.D * 0.4);
  } else if (lang === 'blade') {
    /* Ascension: angular blades */
    for (const sd of [-1, 1]) {
      add(g, taper(H * 0.06, H * 0.01, H * 0.18, H * 0.02, H * 0.005), M.accent,
        sd * (b.W * 0.6), b.shoulderY + H * 0.06, -b.D * 0.3, -0.3, sd * 0.3, sd * 0.1);
    }
  } else if (lang === 'bio') {
    bioRibs(g, H, M, b);
  }
  return spin;
}

function bioRibs(g, H, M, b) {
  for (const sd of [-1, 1]) {
    for (let i = 0; i < 4; i++) {
      add(g, torgeo(H * (0.05 - i * 0.006), H * 0.012, 16, 6), M.plate,
        sd * b.W * (0.28 + i * 0.03), b.y0 + H * (0.08 + i * 0.06), -b.D * 0.12, 0.3, sd * 0.2, 0.4);
    }
  }
  for (let i = 0; i < 3; i++) {
    add(g, cone(H * 0.014, H * 0.08, 6), M.accent, 0, b.topY + H * 0.02 - i * H * 0.02, -b.D * 0.45 + i * H * 0.02, -0.9);
  }
}

/* ---------------------------- assembly --------------------------- */

/* Merge fixed parts by material. This keeps the extra armour detail cheap
 * to draw: each chassis drops from hundreds of draw calls to about a dozen.
 * Animated parts (spinners, pulsing crystals, drone pods) stay separate. */
function mergeStatic(group, keep) {
  const keepSet = new Set();
  for (const k of keep) if (k) k.traverse(o => keepSet.add(o));
  group.updateMatrixWorld(true);
  const byMat = new Map();
  const remove = [];
  group.traverse(o => {
    if (!o.isMesh || keepSet.has(o) || Array.isArray(o.material)) return;
    let geo = o.geometry.clone();
    if (!geo.index) geo.setIndex([...Array(geo.attributes.position.count).keys()]);
    geo.applyMatrix4(o.matrixWorld);
    for (const name of Object.keys(geo.attributes)) {
      if (name !== 'position' && name !== 'normal') geo.deleteAttribute(name);
    }
    let list = byMat.get(o.material);
    if (!list) { list = []; byMat.set(o.material, list); }
    list.push(geo);
    remove.push(o);
  });
  for (const o of remove) o.parent.remove(o);
  for (const [mat, geos] of byMat) {
    if (!geos.length) continue;
    if (geos.length === 1) {
      const mesh = new THREE.Mesh(geos[0], mat);
      mesh.castShadow = true;
      mesh.receiveShadow = true;
      group.add(mesh);
      continue;
    }
    const merged = mergeGeometries(geos, false);
    if (!merged) {
      for (const geo of geos) {
        const mesh = new THREE.Mesh(geo, mat);
        mesh.castShadow = true;
        mesh.receiveShadow = true;
        group.add(mesh);
      }
      continue;
    }
    for (const geo of geos) geo.dispose();
    merged.computeBoundingBox();
    merged.computeBoundingSphere();
    const mesh = new THREE.Mesh(merged, mat);
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    group.add(mesh);
  }
}

function normalize(group, targetH) {
  const bb = new THREE.Box3().setFromObject(group);
  const size = bb.getSize(new THREE.Vector3());
  if (size.y > 0.001) group.scale.multiplyScalar(targetH / size.y);
  bb.setFromObject(group);
  /* very long vehicles shouldn't sprawl across the gallery */
  const wide = Math.max(size.x, size.z);
  if (wide > targetH * 1.55) {
    group.scale.multiplyScalar((targetH * 1.55) / wide);
    bb.setFromObject(group);
  }
  group.position.x -= (bb.min.x + bb.max.x) / 2;
  group.position.z -= (bb.min.z + bb.max.z) / 2;
  group.position.y -= bb.min.y;
}

export function buildMech(c) {
  const t = traits(c);
  const s = t.spec;
  const { H, bulk, pal, lang, bio } = t;
  const M = mats(pal, bio);

  let seed = 2166136261;
  for (let i = 0; i < c.slug.length; i++) { seed ^= c.slug.charCodeAt(i); seed = Math.imul(seed, 16777619); }
  const rnd = () => { seed ^= seed << 13; seed ^= seed >>> 17; seed ^= seed << 5; seed >>>= 0; return seed / 4294967296; };

  const root = new THREE.Group();
  const g = new THREE.Group();
  root.add(g);

  const spec = { ...s, bulk, lang };
  let rig;
  switch (spec.rig) {
    case 'reverse': rig = reverseRig(g, H, M, spec); break;
    case 'thin': rig = thinRig(g, H, M, spec); break;
    case 'knuckle': rig = knuckleRig(g, H, M, spec); break;
    case 'quad': rig = quadRig(g, H, M, spec); break;
    case 'spider': rig = spiderRig(g, H, M, spec); break;
    case 'hover': rig = hoverRig(g, H, M, spec); break;
    case 'saucer': rig = saucerRig(g, H, M, spec); break;
    case 'track': rig = trackRig(g, H, M, spec); break;
    case 'wheel': rig = wheelRig(g, H, M, spec); break;
    case 'serpent': rig = serpentRig(g, H, M, spec); break;
    case 'carrier': rig = carrierRig(g, H, M, spec); break;
    default: rig = bipedRig(g, H, M, spec);
  }

  const body = buildTorso(g, H, M, spec, { bulk, hipY: rig.hipY });

  if (spec.body !== 'turret' || spec.rig !== 'quad') buildHead(g, H, M, spec, body);

  const spin = [];
  spin.push(...buildArms(g, H, M, spec, body));

  for (const name of spec.gear || []) {
    const fn = GEAR[name];
    if (fn) {
      const r = fn(g, H, M, body, spec);
      if (Array.isArray(r)) spin.push(...r);
      else if (r) spin.push(r);
    }
  }

  spin.push(...garnish(g, H, M, body, spec));

  /* weapon pods / plating jitter so no two hulls are identical */
  if (spec.body === 'box' || spec.body === 'slab') {
    for (let i = 0; i < 3; i++) {
      add(g, rb(H * (0.02 + rnd() * 0.02), H * 0.05, H * 0.012, 0.003), M.trim,
        (rnd() - 0.5) * body.W * 0.7, body.y0 + H * (0.06 + rnd() * 0.18), body.D * 0.52);
    }
  }

  const spinners = [...rig.spinners, ...spin];
  mergeStatic(g, spinners);
  normalize(g, H);

  root.userData = {
    float: rig.float || 0,
    spinners,
    form: spec.rig + '/' + spec.body,
    height: H,
    palette: pal,
    lang,
    phase: rnd() * Math.PI * 2,
  };
  return root;
}
