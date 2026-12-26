// Procedural tiny people for Three.js.
//
// Each person is built from primitive meshes at load time: a big head with
// simple features and hair, a tapered tunic, two-segment arms and legs, boots,
// a scarf, a belt pouch and a tool or weapon. No rigged model or animation
// clips are needed. Motion is generated in code:
//   - walking and running gaits (stride, knee lift, lean, arm pump)
//   - strafing side-steps and turning-in-place shuffles
//   - shield guard stance and shield bash
//   - hit flinch with a stagger and recovery
//   - stun (drooped wobble with orbiting stars) and slow recovery
//   - three death falls (back, forward, sideways) with dropped weapons
//   - a get-up recovery after revival
//   - several attacks per class (spear, bow, club, axe, staff, basket)
//
// The hierarchy follows the same "six rigid parts" idea as the Unity project's
// procedural characters, with extra knee, elbow, hand and foot joints so the
// motion reads as human.

import * as THREE from 'three';
import { RoundedBoxGeometry } from 'three/addons/geometries/RoundedBoxGeometry.js';

const TAU = Math.PI * 2;

export const PEOPLE_SPECS = {
  Wren: {
    skin: '#edbd97', hair: '#6a4029', hairStyle: 'tousled',
    tunic: '#2f8c7b', tunic2: '#e9dcc0', pants: '#4d4038', boots: '#3a2a22',
    accent: '#ffd37a', weapon: 'spear', shield: true, cape: true,
    height: 0.98, build: 1.0
  },
  Pip: {
    skin: '#e6b38b', hair: '#b65f35', hairStyle: 'bun',
    tunic: '#3b7f95', tunic2: '#e8ddc7', pants: '#433b36', boots: '#2f2520',
    accent: '#66e0bd', weapon: 'bow', quiver: true,
    height: 0.86, build: 0.9
  },
  Bram: {
    skin: '#c88f6a', hair: '#3a2a21', hairStyle: 'cap', hat: '#6e4a31',
    tunic: '#37736f', tunic2: '#cdbb9b', pants: '#4b4037', boots: '#2c231e',
    accent: '#66e0bd', weapon: 'sword', shield: true,
    height: 1.0, build: 1.06
  },
  Tess: {
    skin: '#efc09c', hair: '#a44d2c', hairStyle: 'braid',
    tunic: '#2d6d84', tunic2: '#d9cab0', pants: '#433b36', boots: '#2e2520',
    accent: '#66e0bd', weapon: 'throwAxe',
    height: 0.95, build: 0.95
  },
  Nia: {
    skin: '#8f5d43', hair: '#201b19', hairStyle: 'bun',
    tunic: '#3c8974', tunic2: '#ebdec4', pants: '#463b31', boots: '#2b221d',
    accent: '#66e0bd', weapon: 'bow', quiver: true,
    height: 0.93, build: 0.92
  },
  Fen: {
    skin: '#e4ad83', hair: '#c7a46b', hairStyle: 'short',
    tunic: '#a17b50', tunic2: '#eadfc9', pants: '#52463b', boots: '#32271f',
    accent: '#ecd08e', weapon: 'maul',
    height: 0.9, build: 0.96
  },
  Mara: {
    skin: '#d69b74', hair: '#6b4a37', hairStyle: 'long',
    tunic: '#9a5d6d', tunic2: '#ecdfcb', pants: '#4d403c', boots: '#30241f',
    accent: '#ecd08e', weapon: 'hatchet',
    height: 0.88, build: 0.94
  },
  Grix: {
    skin: '#b77b55', hair: '#2c1d18', hairStyle: 'mohawk', warpaint: true,
    tunic: '#8c4030', tunic2: '#3c2b27', pants: '#342b27', boots: '#211917',
    accent: '#f58a60', weapon: 'sword', fur: '#65503f',
    height: 1.02, build: 1.1
  },
  Mog: {
    skin: '#d29b74', hair: '#7a3a24', hairStyle: 'topknot',
    tunic: '#7a3b32', tunic2: '#332724', pants: '#312825', boots: '#201816',
    accent: '#f58a60', weapon: 'shotgun',
    height: 0.97, build: 1.02
  },
  Snarl: {
    skin: '#9b6a4d', hair: '#1e1a19', hairStyle: 'short', warpaint: true,
    tunic: '#6f3b34', tunic2: '#2e2522', pants: '#2e2623', boots: '#1e1715',
    accent: '#f58a60', weapon: 'hatchet',
    height: 0.96, build: 1.0
  },
  Krag: {
    skin: '#c58a63', hair: '#3a241b', hairStyle: 'mohawk', warpaint: true,
    tunic: '#5b3b33', tunic2: '#2b2320', pants: '#2c2421', boots: '#1d1614',
    accent: '#f58a60', weapon: 'maul', fur: '#5d4837',
    height: 1.08, build: 1.18
  },
  Vex: {
    skin: '#e0aa82', hair: '#c9853c', hairStyle: 'braid',
    tunic: '#8a4a3f', tunic2: '#2f2623', pants: '#332a26', boots: '#211917',
    accent: '#f58a60', weapon: 'bow', quiver: true,
    height: 0.93, build: 0.9
  },
  Nix: {
    skin: '#a97652', hair: '#231b18', hairStyle: 'short',
    tunic: '#7a4038', tunic2: '#2c2421', pants: '#302825', boots: '#1f1816',
    accent: '#f58a60', weapon: 'bow', quiver: true,
    height: 0.95, build: 0.92
  }
};

// Ten testers, one for each weapon type on the Armory test bench.
export const ARMORY_ROSTER = [
  {
    name: 'Sword', label: 'One-handed Sword', weapon: 'sword',
    skin: '#e8b58d', hair: '#4a2f22', hairStyle: 'short',
    tunic: '#3c6f8f', tunic2: '#e4d8c2', pants: '#3f3832', boots: '#2a221d',
    accent: '#ffd37a', height: 1.0, build: 1.02
  },
  {
    name: 'Greatsword', label: 'Two-handed Greatsword', weapon: 'greatsword',
    skin: '#c48d67', hair: '#2a1d18', hairStyle: 'long',
    tunic: '#7a3d3d', tunic2: '#d9c7aa', pants: '#38302b', boots: '#241c18',
    accent: '#f2a25c', height: 1.04, build: 1.08
  },
  {
    name: 'Maul', label: 'Two-handed Maul', weapon: 'maul',
    skin: '#b47b56', hair: '#3a241b', hairStyle: 'topknot',
    tunic: '#6c4a2f', tunic2: '#d6c0a0', pants: '#3d332c', boots: '#2a211c',
    accent: '#e8b25c', fur: '#5a4638', height: 1.08, build: 1.16
  },
  {
    name: 'Flail', label: 'Flail', weapon: 'flail',
    skin: '#d7a17a', hair: '#1c1917', hairStyle: 'mohawk', warpaint: true,
    tunic: '#5c3a33', tunic2: '#3a2c28', pants: '#322a26', boots: '#1f1816',
    accent: '#f07f56', height: 1.0, build: 1.04
  },
  {
    name: 'Brass Knuckles', label: 'Brass Knuckles', weapon: 'knuckles',
    skin: '#e9b891', hair: '#6b442e', hairStyle: 'short', warpaint: true,
    tunic: '#496273', tunic2: '#d6c9b3', pants: '#3a342f', boots: '#2b221d',
    accent: '#e8bd65', height: 0.97, build: 0.98
  },
  {
    name: 'Broken Bottle', label: 'Broken Bottle', weapon: 'bottle',
    skin: '#c9a07d', hair: '#9a5a35', hairStyle: 'tousled',
    tunic: '#5f5a4a', tunic2: '#d8cfb9', pants: '#3b3630', boots: '#29221d',
    accent: '#7ee0a8', height: 0.95, build: 0.96
  },
  {
    name: 'Shotgun', label: 'Shotgun', weapon: 'shotgun',
    skin: '#d9a47c', hair: '#3a2a21', hairStyle: 'cap', hat: '#5d4632',
    tunic: '#5a4636', tunic2: '#cdbb9b', pants: '#3c342e', boots: '#2a211c',
    accent: '#ffb86b', height: 1.0, build: 1.02
  },
  {
    name: 'Hatchet', label: 'Hatchet', weapon: 'hatchet',
    skin: '#e2ad85', hair: '#a44d2c', hairStyle: 'braid',
    tunic: '#3f7265', tunic2: '#e1d4bd', pants: '#40372f', boots: '#2c241e',
    accent: '#9ff0d5', height: 0.95, build: 0.98
  },
  {
    name: 'Throwing Axes', label: 'Throwing Axes', weapon: 'throwAxe',
    skin: '#b9825e', hair: '#2b1f1a', hairStyle: 'bun',
    tunic: '#7d4a3a', tunic2: '#dccbb0', pants: '#372f2a', boots: '#241d19',
    accent: '#ffcf7a', height: 0.98, build: 1.0
  },
  {
    name: 'Broad Axe', label: 'Broad Axe', weapon: 'broadAxe',
    skin: '#c78e68', hair: '#5a3020', hairStyle: 'tousled',
    tunic: '#6a3f34', tunic2: '#cdbb9b', pants: '#352d29', boots: '#221b17',
    accent: '#ff9a66', fur: '#5d4837', height: 1.07, build: 1.14
  }
];

const SKIN_TONES = ['#f0c19c', '#d99d75', '#b97c57', '#8e5c41', '#e7b48d', '#c88f6a'];
const HAIR_TONES = ['#2a1d18', '#4a2f22', '#6b442e', '#9a5a35', '#c19a62', '#1c1917', '#7d3d27'];
const VILLAGE_TUNICS = ['#37736f', '#3c8974', '#2f8c7b', '#4d7f63', '#3b7f95', '#a17b50'];
const VILLAGE_SECONDARY = ['#e9dcc0', '#d9cab0', '#cdbb9b', '#ebdec4'];
const RAIDER_TUNICS = ['#6f3b34', '#7a3b32', '#8a4033', '#5b3b33', '#8a4a3f'];
const RAIDER_SECONDARY = ['#2f2623', '#3c2b27', '#2c2421'];
const PANTS = ['#433b36', '#4d4038', '#342b27', '#51453a'];

function hashString(text) {
  let h = 2166136261;
  for (let i = 0; i < text.length; i++) {
    h ^= text.charCodeAt(i);
    h = Math.imul(h, 16777619);
  }
  return h >>> 0;
}

/** Returns a hand-authored spec or a stable generated one for any name. */
export function getPersonSpec(name, faction = 'village') {
  if (PEOPLE_SPECS[name]) return PEOPLE_SPECS[name];
  const h = hashString(`${name}:${faction}`);
  const pick = (list, offset) => list[(h >>> offset) % list.length];
  const raider = faction === 'raiders';
  const hairStyles = ['short', 'bun', 'braid', 'long', 'tousled', 'topknot'];
  const weapons = raider ? ['sword', 'hatchet', 'maul'] : ['spear', 'hatchet', 'sword'];
  return {
    skin: pick(SKIN_TONES, 2),
    hair: pick(HAIR_TONES, 5),
    hairStyle: pick(hairStyles, 8),
    tunic: pick(raider ? RAIDER_TUNICS : VILLAGE_TUNICS, 11),
    tunic2: pick(raider ? RAIDER_SECONDARY : VILLAGE_SECONDARY, 14),
    pants: pick(PANTS, 17),
    boots: '#2c231e',
    accent: raider ? '#f58a60' : '#66e0bd',
    weapon: weapons[(h >>> 20) % weapons.length],
    quiver: false,
    height: 0.9 + ((h >>> 3) % 14) / 100,
    build: 0.92 + ((h >>> 7) % 14) / 100
  };
}

// ------------------------------------------------------------------ materials

function adjustHex(hex, amount) {
  const value = parseInt(hex.replace('#', ''), 16);
  const r = Math.max(0, Math.min(255, ((value >> 16) & 255) * (1 + amount)));
  const g = Math.max(0, Math.min(255, ((value >> 8) & 255) * (1 + amount)));
  const b = Math.max(0, Math.min(255, (value & 255) * (1 + amount)));
  return `rgb(${Math.round(r)}, ${Math.round(g)}, ${Math.round(b)})`;
}

function standard(color, options = {}) {
  const {
    roughness = 0.82, metalness = 0, emissive = null, emissiveIntensity = 0,
    transparent = false, opacity = 1, side = THREE.FrontSide
  } = options;
  const mat = new THREE.MeshStandardMaterial({
    color, roughness, metalness, transparent, opacity, side,
    depthWrite: !transparent
  });
  if (emissive) {
    mat.emissive.set(emissive);
    mat.emissiveIntensity = emissiveIntensity;
  }
  return mat;
}

function makeMaterials(spec) {
  const accent = spec.accent ?? '#66e0bd';
  return {
    skin: standard(spec.skin, { roughness: 0.74 }),
    skinShade: standard(adjustHex(spec.skin, -0.16), { roughness: 0.78 }),
    hair: standard(spec.hair, { roughness: 0.9 }),
    tunic: standard(spec.tunic, { roughness: 0.9 }),
    tunic2: standard(spec.tunic2, { roughness: 0.88 }),
    pants: standard(spec.pants, { roughness: 0.92 }),
    leather: standard(spec.boots ?? '#3b2a20', { roughness: 0.86 }),
    leatherDark: standard(adjustHex(spec.boots ?? '#3b2a20', -0.22), { roughness: 0.9 }),
    wood: standard('#8a5a34', { roughness: 0.82 }),
    woodLight: standard('#b9824b', { roughness: 0.78 }),
    metal: standard('#bcc7cb', { roughness: 0.34, metalness: 0.72 }),
    gold: standard('#e8bd65', { roughness: 0.38, metalness: 0.6 }),
    accent: standard(accent, { roughness: 0.66, emissive: accent, emissiveIntensity: 0.32 }),
    accentSoft: standard(adjustHex(accent === '#ffd37a' ? '#e7b95d' : accent, -0.12), { roughness: 0.82 }),
    eye: standard('#1d1513', { roughness: 0.35 }),
    white: standard('#fff8ea', { roughness: 0.5 }),
    string: standard('#efe4cc', { roughness: 0.85 }),
    fur: standard(spec.fur ?? '#5b4636', { roughness: 0.98 }),
    rosy: standard('#e8897c', { roughness: 1, transparent: true, opacity: 0.32 }),
    mouth: standard('#6b3a33', { roughness: 0.9 }),
    glass: standard('#3f9a63', { roughness: 0.16, metalness: 0.05, transparent: true, opacity: 0.82, emissive: '#1d5a39', emissiveIntensity: 0.28 }),
    brass: standard('#cba54d', { roughness: 0.3, metalness: 0.78 }),
    steelDark: standard('#6f7a80', { roughness: 0.4, metalness: 0.68 })
  };
}

// -------------------------------------------------------------------- meshes

function addMesh(parent, geometry, material, x = 0, y = 0, z = 0, options = {}) {
  const {
    rx = 0, ry = 0, rz = 0, sx = 1, sy = 1, sz = 1, shadow = true, name = ''
  } = options;
  const mesh = new THREE.Mesh(geometry, material);
  mesh.position.set(x, y, z);
  mesh.rotation.set(rx, ry, rz);
  mesh.scale.set(sx, sy, sz);
  mesh.castShadow = shadow;
  mesh.receiveShadow = shadow;
  if (name) mesh.name = name;
  parent.add(mesh);
  return mesh;
}

const box = (w, h, d, radius = 0.04, segments = 3) =>
  new RoundedBoxGeometry(w, h, d, segments, Math.min(radius, w * 0.48, h * 0.48, d * 0.48));

const capsule = (radius, length, radial = 10) =>
  new THREE.CapsuleGeometry(radius, length, 5, radial);

// ---------------------------------------------------------------------- hair

function buildHair(head, mats, spec, hc) {
  const style = spec.hairStyle ?? 'short';
  const cap = (thetaLength, material = mats.hair, radius = 0.17) => addMesh(
    head,
    new THREE.SphereGeometry(radius, 22, 14, 0, TAU, 0, thetaLength),
    material,
    hc.x, hc.y + 0.004, hc.z - 0.004,
    { sx: 1.02, sy: 1.04, sz: 1.0 }
  );

  if (style === 'bald') return;
  if (style === 'cap') {
    cap(0.98, mats.leather, 0.176);
    addMesh(head, box(0.28, 0.036, 0.15, 0.028), mats.leather, 0, hc.y + 0.09, hc.z + 0.14, { rx: -0.12 });
    addMesh(head, box(0.034, 0.095, 0.075, 0.026), mats.hair, -0.142, hc.y - 0.01, hc.z - 0.004);
    addMesh(head, box(0.034, 0.095, 0.075, 0.026), mats.hair, 0.142, hc.y - 0.01, hc.z - 0.004);
    addMesh(head, new THREE.TorusGeometry(0.158, 0.012, 6, 24), mats.accent, 0, hc.y + 0.07, hc.z - 0.002, { rx: Math.PI / 2, shadow: false });
    return;
  }

  if (style === 'mohawk') {
    const heights = [0.105, 0.15, 0.17, 0.14, 0.10];
    heights.forEach((h, i) => {
      addMesh(
        head, box(0.062, h, 0.09, 0.03), mats.hair,
        0, hc.y + 0.165 + h * 0.35, hc.z + 0.105 - i * 0.062,
        { rx: -0.12 + i * 0.05, shadow: false }
      );
    });
    addMesh(head, box(0.03, 0.085, 0.075, 0.025), mats.hair, -0.146, hc.y - 0.015, hc.z - 0.01, { shadow: false });
    addMesh(head, box(0.03, 0.085, 0.075, 0.025), mats.hair, 0.146, hc.y - 0.015, hc.z - 0.01, { shadow: false });
    return;
  }

  cap(style === 'long' ? 1.32 : 1.17);

  if (style === 'tousled') {
    addMesh(head, new THREE.ConeGeometry(0.05, 0.115, 7), mats.hair, -0.055, hc.y + 0.15, hc.z + 0.02, { rz: 0.42, rx: -0.15, shadow: false });
    addMesh(head, new THREE.ConeGeometry(0.045, 0.105, 7), mats.hair, 0.055, hc.y + 0.155, hc.z + 0.01, { rz: -0.38, rx: -0.2, shadow: false });
    addMesh(head, new THREE.ConeGeometry(0.042, 0.095, 7), mats.hair, 0.0, hc.y + 0.165, hc.z - 0.045, { rx: -0.45, shadow: false });
  } else if (style === 'bun') {
    addMesh(head, new THREE.SphereGeometry(0.078, 16, 12), mats.hair, 0, hc.y + 0.14, hc.z - 0.115, { shadow: false });
    addMesh(head, new THREE.TorusGeometry(0.056, 0.012, 6, 18), mats.accent, 0, hc.y + 0.112, hc.z - 0.09, { rx: 0.5, shadow: false });
  } else if (style === 'topknot') {
    addMesh(head, new THREE.SphereGeometry(0.062, 16, 12), mats.hair, 0, hc.y + 0.19, hc.z - 0.012, { shadow: false });
    addMesh(head, new THREE.TorusGeometry(0.046, 0.012, 6, 18), mats.leather, 0, hc.y + 0.162, hc.z - 0.012, { rx: Math.PI / 2, shadow: false });
  } else if (style === 'braid') {
    addMesh(head, new THREE.SphereGeometry(0.064, 14, 10), mats.hair, 0, hc.y + 0.09, hc.z - 0.155, { shadow: false });
    addMesh(head, new THREE.SphereGeometry(0.052, 14, 10), mats.hair, 0, hc.y - 0.015, hc.z - 0.185, { shadow: false });
    addMesh(head, new THREE.SphereGeometry(0.044, 14, 10), mats.hair, 0, hc.y - 0.115, hc.z - 0.18, { shadow: false });
    addMesh(head, new THREE.TorusGeometry(0.03, 0.011, 6, 16), mats.accent, 0, hc.y - 0.16, hc.z - 0.175, { rx: Math.PI / 2, shadow: false });
  } else if (style === 'long') {
    addMesh(head, box(0.245, 0.36, 0.115, 0.055), mats.hair, 0, hc.y - 0.115, hc.z - 0.12, { rx: 0.05, shadow: false });
    addMesh(head, box(0.06, 0.205, 0.08, 0.03), mats.hair, -0.142, hc.y - 0.06, hc.z + 0.03, { rz: -0.06, shadow: false });
    addMesh(head, box(0.06, 0.205, 0.08, 0.03), mats.hair, 0.142, hc.y - 0.06, hc.z + 0.03, { rz: 0.06, shadow: false });
  }
}

// ---------------------------------------------------------------------- face

function buildFace(head, mats, spec, hc) {
  const { x, y, z } = hc;
  const front = z + 0.148;
  for (const side of [-1, 1]) {
    addMesh(head, new THREE.SphereGeometry(0.023, 12, 10), mats.eye, x + side * 0.057, y + 0.018, front, { sz: 0.72, shadow: false });
    addMesh(head, new THREE.SphereGeometry(0.0075, 8, 6), mats.white, x + side * 0.063, y + 0.026, front + 0.016, { shadow: false });
    addMesh(head, box(0.056, 0.014, 0.016, 0.006, 1), mats.hair, x + side * 0.058, y + 0.055, front + 0.003, { rz: side * -0.14, shadow: false });
    addMesh(head, new THREE.SphereGeometry(0.037, 12, 8), mats.rosy, x + side * 0.09, y - 0.027, front - 0.012, { sy: 0.68, sz: 0.35, shadow: false });
    addMesh(head, new THREE.SphereGeometry(0.042, 12, 8), mats.skin, x + side * 0.156, y, z - 0.002, { sx: 0.52, sy: 0.85, sz: 0.66, shadow: false });
  }
  addMesh(head, new THREE.SphereGeometry(0.03, 12, 10), mats.skinShade, x, y - 0.015, front + 0.02, { sx: 0.95, sy: 0.86, sz: 0.95, shadow: false });
  addMesh(head, box(0.045, 0.011, 0.014, 0.005, 1), mats.mouth, x, y - 0.062, front + 0.008, { shadow: false });

  if (spec.warpaint) {
    for (const side of [-1, 1]) {
      addMesh(head, box(0.017, 0.062, 0.012, 0.005, 1), mats.accent, x + side * 0.088, y + 0.008, front - 0.006, { rz: side * 0.28, shadow: false });
    }
  }
  if (spec.fur) {
    addMesh(head, new THREE.TorusGeometry(0.14, 0.04, 8, 20), mats.fur, 0, hc.y - 0.19, hc.z - 0.02, { rx: Math.PI / 2, sz: 1.08, shadow: false });
  }
}

// -------------------------------------------------------------------- weapons

function buildWeapon(type, mats) {
  const group = new THREE.Group();
  group.name = `Weapon_${type}`;

  if (type === 'spear') {
    addMesh(group, new THREE.CylinderGeometry(0.022, 0.026, 1.58, 8), mats.wood, 0, 0, 0.38, { rx: Math.PI / 2 });
    addMesh(group, new THREE.ConeGeometry(0.056, 0.21, 6), mats.metal, 0, 0, 1.26, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.035, 0.035, 0.09, 10), mats.accent, 0, 0, 1.1, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.03, 0.03, 0.2, 8), mats.leatherDark, 0, 0, -0.18, { rx: Math.PI / 2 });
    return { group, holder: 'right', baseX: 0.76 };
  }
  if (type === 'club') {
    addMesh(group, new THREE.CylinderGeometry(0.035, 0.028, 0.62, 8), mats.wood, 0, 0, 0.2, { rx: Math.PI / 2 });
    addMesh(group, new THREE.IcosahedronGeometry(0.105, 1), mats.woodLight, 0, 0, 0.54, { sx: 1.0, sy: 1.0, sz: 1.12 });
    addMesh(group, new THREE.CylinderGeometry(0.04, 0.04, 0.14, 8), mats.leatherDark, 0, 0, 0.04, { rx: Math.PI / 2 });
    addMesh(group, new THREE.ConeGeometry(0.035, 0.09, 6), mats.metal, 0, 0.075, 0.56, { rx: -0.2 });
    addMesh(group, new THREE.ConeGeometry(0.035, 0.09, 6), mats.metal, 0, -0.075, 0.56, { rx: 0.9 });
    return { group, holder: 'right', baseX: 0.42 };
  }
  if (type === 'axe') {
    addMesh(group, new THREE.CylinderGeometry(0.028, 0.034, 0.76, 8), mats.wood, 0, 0, 0.22, { rx: Math.PI / 2 });
    addMesh(group, box(0.035, 0.25, 0.18, 0.025), mats.metal, 0, 0.055, 0.52, { rx: -0.12 });
    addMesh(group, box(0.055, 0.1, 0.08, 0.02), mats.metal, 0, -0.01, 0.52);
    addMesh(group, new THREE.CylinderGeometry(0.04, 0.04, 0.17, 8), mats.leatherDark, 0, 0, 0.04, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.037, 0.039, 0.08, 8), mats.accent, 0, 0, 0.43, { rx: Math.PI / 2 });
    return { group, holder: 'right', baseX: 0.48 };
  }
  if (type === 'staff') {
    addMesh(group, new THREE.CylinderGeometry(0.026, 0.032, 1.38, 8), mats.wood, 0, 0, 0.34, { rx: Math.PI / 2 });
    addMesh(group, new THREE.SphereGeometry(0.065, 16, 12), mats.accent, 0, 0, 1.07);
    addMesh(group, new THREE.TorusGeometry(0.095, 0.016, 6, 18), mats.gold, 0, 0, 1.07, { ry: 0.4 });
    addMesh(group, new THREE.CylinderGeometry(0.04, 0.042, 0.13, 8), mats.leatherDark, 0, 0, 0.12, { rx: Math.PI / 2 });
    addMesh(group, box(0.035, 0.16, 0.02, 0.008), mats.accent, 0.055, -0.055, 1.0, { rz: 0.3, shadow: false });
    return { group, holder: 'right', baseX: -0.48 };
  }
  if (type === 'basket') {
    addMesh(group, new THREE.CylinderGeometry(0.15, 0.115, 0.24, 14), mats.woodLight, 0, -0.28, 0.45);
    addMesh(group, new THREE.CylinderGeometry(0.115, 0.115, 0.025, 14), mats.wood, 0, -0.4, 0.45);
    addMesh(group, new THREE.TorusGeometry(0.11, 0.022, 6, 20, Math.PI), mats.wood, 0, -0.16, 0.45, { rz: 0 });
    addMesh(group, new THREE.SphereGeometry(0.06, 12, 10), mats.accent, 0.05, -0.29, 0.42);
    addMesh(group, new THREE.SphereGeometry(0.052, 12, 10), mats.tunic2, -0.04, -0.31, 0.48);
    addMesh(group, new THREE.SphereGeometry(0.05, 12, 10), mats.leather, 0.0, -0.27, 0.53);
    return { group, holder: 'left', baseX: 0.18 };
  }

  if (type === 'sword') {
    addMesh(group, new THREE.CylinderGeometry(0.026, 0.03, 0.24, 8), mats.leatherDark, 0, 0, 0.02, { rx: Math.PI / 2 });
    addMesh(group, new THREE.SphereGeometry(0.045, 12, 10), mats.gold, 0, 0, -0.11);
    addMesh(group, box(0.27, 0.055, 0.06, 0.022), mats.gold, 0, 0, 0.155);
    addMesh(group, box(0.088, 0.028, 0.78, 0.012, 2), mats.metal, 0, 0, 0.57);
    addMesh(group, box(0.03, 0.032, 0.6, 0.01, 1), mats.accent, 0, 0, 0.55, { shadow: false });
    addMesh(group, new THREE.ConeGeometry(0.064, 0.18, 4), mats.metal, 0, 0, 1.05, { rx: Math.PI / 2, sx: 1.0, sz: 0.32, ry: Math.PI / 4 });
    return { group, holder: 'right', baseX: 0.6 };
  }
  if (type === 'greatsword') {
    addMesh(group, new THREE.CylinderGeometry(0.033, 0.037, 0.46, 8), mats.leatherDark, 0, 0, -0.02, { rx: Math.PI / 2 });
    addMesh(group, new THREE.SphereGeometry(0.055, 12, 10), mats.gold, 0, 0, -0.28);
    addMesh(group, box(0.38, 0.065, 0.07, 0.026), mats.gold, 0, 0, 0.23);
    addMesh(group, box(0.125, 0.032, 1.24, 0.012, 2), mats.metal, 0, 0, 0.87);
    addMesh(group, box(0.034, 0.036, 0.98, 0.01, 1), mats.steelDark, 0, 0, 0.82, { shadow: false });
    addMesh(group, new THREE.ConeGeometry(0.09, 0.24, 4), mats.metal, 0, 0, 1.61, { rx: Math.PI / 2, sx: 1.0, sz: 0.3, ry: Math.PI / 4 });
    return { group, holder: 'right', baseX: 1.2 };
  }
  if (type === 'maul') {
    addMesh(group, new THREE.CylinderGeometry(0.036, 0.044, 1.44, 8), mats.wood, 0, 0, 0.44, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.042, 0.042, 0.32, 10), mats.leatherDark, 0, 0, -0.07, { rx: Math.PI / 2 });
    addMesh(group, new THREE.SphereGeometry(0.052, 12, 10), mats.metal, 0, 0, -0.29);
    addMesh(group, box(0.36, 0.36, 0.48, 0.08, 3), mats.wood, 0, 0, 0.96);
    addMesh(group, box(0.385, 0.385, 0.08, 0.03, 2), mats.metal, 0, 0, 0.83);
    addMesh(group, box(0.385, 0.385, 0.08, 0.03, 2), mats.metal, 0, 0, 1.09);
    addMesh(group, box(0.39, 0.12, 0.5, 0.04, 2), mats.steelDark, 0, 0, 0.96, { shadow: false });
    addMesh(group, new THREE.TorusGeometry(0.05, 0.014, 6, 16), mats.accent, 0, 0, 0.2, { rx: Math.PI / 2 });
    return { group, holder: 'right', baseX: 1.2 };
  }
  if (type === 'flail') {
    addMesh(group, new THREE.CylinderGeometry(0.036, 0.044, 0.6, 8), mats.wood, 0, 0, 0.2, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.044, 0.04, 0.22, 10), mats.leatherDark, 0, 0, 0.06, { rx: Math.PI / 2 });
    addMesh(group, new THREE.SphereGeometry(0.048, 12, 10), mats.gold, 0, 0, -0.11);
    addMesh(group, new THREE.TorusGeometry(0.05, 0.016, 6, 16), mats.metal, 0, 0, 0.5, { ry: Math.PI / 2 });
    // Hanging chain and spiked ball live in a pivot so the flail can sway.
    const head = new THREE.Group();
    head.position.set(0, 0, 0.52);
    group.add(head);
    for (let i = 0; i < 4; i++) {
      addMesh(head, new THREE.TorusGeometry(0.036, 0.013, 6, 14), mats.steelDark, 0, 0, 0.06 + i * 0.075, {
        rx: i % 2 ? Math.PI / 2 : 0, ry: i % 2 ? Math.PI / 2 : 0
      });
    }
    const ballZ = 0.43;
    addMesh(head, new THREE.IcosahedronGeometry(0.14, 1), mats.steelDark, 0, 0, ballZ);
    addMesh(head, new THREE.ConeGeometry(0.036, 0.12, 6), mats.metal, 0, 0.18, ballZ, { shadow: false });
    addMesh(head, new THREE.ConeGeometry(0.036, 0.12, 6), mats.metal, 0, -0.18, ballZ, { rx: Math.PI, shadow: false });
    addMesh(head, new THREE.ConeGeometry(0.036, 0.12, 6), mats.metal, 0.18, 0, ballZ, { rz: -Math.PI / 2, shadow: false });
    addMesh(head, new THREE.ConeGeometry(0.036, 0.12, 6), mats.metal, -0.18, 0, ballZ, { rz: Math.PI / 2, shadow: false });
    addMesh(head, new THREE.ConeGeometry(0.036, 0.12, 6), mats.metal, 0, 0, ballZ + 0.18, { rx: Math.PI / 2, shadow: false });
    addMesh(head, new THREE.ConeGeometry(0.036, 0.12, 6), mats.metal, 0, 0, ballZ - 0.18, { rx: -Math.PI / 2, shadow: false });
    return { group, holder: 'right', baseX: 0.55, head };
  }
  if (type === 'knuckles') {
    // A brass knuckle duster sits over the right fist.
    for (let i = 0; i < 4; i++) {
      addMesh(group, new THREE.TorusGeometry(0.028, 0.011, 6, 14), mats.brass, -0.069 + i * 0.044, -0.028, 0.048, { shadow: false });
    }
    addMesh(group, box(0.19, 0.026, 0.036, 0.012, 2), mats.leatherDark, 0, -0.068, 0.024, { shadow: false });
    addMesh(group, new THREE.SphereGeometry(0.022, 8, 6), mats.brass, 0.092, -0.04, 0.035, { shadow: false });
    return { group, holder: 'right', baseX: 0 };
  }
  if (type === 'bottle') {
    addMesh(group, new THREE.CylinderGeometry(0.058, 0.062, 0.27, 14), mats.glass, 0, 0, 0.34, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.03, 0.058, 0.1, 14), mats.glass, 0, 0, 0.52, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.025, 0.027, 0.13, 12), mats.glass, 0, 0, 0.62, { rx: Math.PI / 2 });
    // Jagged shards where the bottle was broken off.
    for (let i = 0; i < 4; i++) {
      const a = (i / 4) * TAU + 0.4;
      addMesh(group, new THREE.ConeGeometry(0.021, 0.11 + (i % 2) * 0.035, 5), mats.glass,
        Math.cos(a) * 0.025, Math.sin(a) * 0.025, 0.7, { rx: Math.PI / 2 + Math.sin(a) * 0.28, ry: Math.cos(a) * 0.28, shadow: false });
    }
    addMesh(group, new THREE.CylinderGeometry(0.065, 0.065, 0.105, 16), mats.tunic2, 0, 0, 0.35, { rx: Math.PI / 2, shadow: false });
    addMesh(group, box(0.07, 0.06, 0.12, 0.02), mats.accent, 0, 0, 0.35, { shadow: false });
    addMesh(group, new THREE.CylinderGeometry(0.048, 0.05, 0.16, 10), mats.leatherDark, 0, 0, 0.04, { rx: Math.PI / 2 });
    return { group, holder: 'right', baseX: 0.55 };
  }
  if (type === 'shotgun') {
    // Twin barrels, wooden stock and pump fore-end. Points along +Z.
    addMesh(group, new THREE.CylinderGeometry(0.027, 0.027, 0.82, 10), mats.steelDark, -0.031, 0.028, 0.46, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.027, 0.027, 0.82, 10), mats.steelDark, 0.031, 0.028, 0.46, { rx: Math.PI / 2 });
    addMesh(group, new THREE.TorusGeometry(0.028, 0.008, 6, 14), mats.metal, -0.031, 0.028, 0.87, { shadow: false });
    addMesh(group, new THREE.TorusGeometry(0.028, 0.008, 6, 14), mats.metal, 0.031, 0.028, 0.87, { shadow: false });
    addMesh(group, box(0.1, 0.07, 0.06, 0.02, 2), mats.metal, 0, 0.028, 0.28);
    addMesh(group, box(0.12, 0.11, 0.34, 0.035, 3), mats.steelDark, 0, 0.012, 0.02);
    addMesh(group, box(0.08, 0.115, 0.44, 0.04, 3), mats.wood, 0, -0.06, -0.24, { rx: -0.3 });
    addMesh(group, box(0.09, 0.135, 0.05, 0.025, 2), mats.leatherDark, 0, -0.115, -0.44, { rx: -0.3 });
    addMesh(group, box(0.14, 0.085, 0.28, 0.045, 3), mats.wood, 0, -0.02, 0.42);
    addMesh(group, box(0.15, 0.02, 0.05, 0.01, 1), mats.leatherDark, 0, -0.02, 0.36, { shadow: false });
    addMesh(group, box(0.15, 0.02, 0.05, 0.01, 1), mats.leatherDark, 0, -0.02, 0.5, { shadow: false });
    addMesh(group, new THREE.TorusGeometry(0.042, 0.011, 6, 14, Math.PI), mats.steelDark, 0, -0.06, -0.03, { rx: Math.PI });
    addMesh(group, new THREE.SphereGeometry(0.02, 8, 6), mats.gold, 0, -0.012, 0.09);
    return { group, holder: 'right', baseX: 1.8 };
  }
  if (type === 'hatchet') {
    addMesh(group, new THREE.CylinderGeometry(0.03, 0.036, 0.5, 8), mats.wood, 0, 0, 0.18, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.036, 0.033, 0.16, 10), mats.leatherDark, 0, 0, 0.02, { rx: Math.PI / 2 });
    addMesh(group, box(0.036, 0.2, 0.15, 0.03, 2), mats.steelDark, 0, 0.075, 0.4);
    addMesh(group, box(0.042, 0.055, 0.2, 0.016, 2), mats.metal, 0, 0.155, 0.4, { shadow: false });
    addMesh(group, box(0.06, 0.08, 0.07, 0.022), mats.steelDark, 0, 0.005, 0.34);
    addMesh(group, new THREE.TorusGeometry(0.04, 0.013, 6, 14), mats.accent, 0, 0, 0.475, { ry: Math.PI / 2 });
    return { group, holder: 'right', baseX: 0.55 };
  }
  if (type === 'throwAxe') {
    addMesh(group, new THREE.CylinderGeometry(0.026, 0.03, 0.38, 8), mats.wood, 0, 0, 0.14, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.03, 0.028, 0.12, 8), mats.leatherDark, 0, 0, 0.01, { rx: Math.PI / 2 });
    addMesh(group, box(0.032, 0.17, 0.125, 0.026, 2), mats.steelDark, 0, 0.04, 0.31);
    addMesh(group, box(0.038, 0.05, 0.165, 0.014, 2), mats.metal, 0, 0.105, 0.31, { shadow: false });
    addMesh(group, new THREE.TorusGeometry(0.034, 0.012, 6, 14), mats.accent, 0, 0, 0.35, { ry: Math.PI / 2 });
    addMesh(group, new THREE.SphereGeometry(0.035, 10, 8), mats.metal, 0, 0, -0.06);
    return { group, holder: 'right', baseX: 0.55 };
  }
  if (type === 'broadAxe') {
    addMesh(group, new THREE.CylinderGeometry(0.036, 0.046, 1.32, 8), mats.wood, 0, 0, 0.36, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.045, 0.043, 0.34, 10), mats.leatherDark, 0, 0, -0.06, { rx: Math.PI / 2 });
    addMesh(group, new THREE.CylinderGeometry(0.042, 0.04, 0.22, 10), mats.leatherDark, 0, 0, 0.6, { rx: Math.PI / 2 });
    addMesh(group, box(0.052, 0.56, 0.38, 0.05, 3), mats.steelDark, 0, 0.1, 0.98);
    addMesh(group, box(0.064, 0.09, 0.44, 0.02, 2), mats.metal, 0, 0.37, 0.98, { shadow: false });
    addMesh(group, box(0.07, 0.12, 0.14, 0.03, 2), mats.metal, 0, -0.13, 0.94);
    addMesh(group, box(0.1, 0.14, 0.3, 0.04, 2), mats.steelDark, 0, 0.1, 0.975, { shadow: false });
    addMesh(group, new THREE.TorusGeometry(0.055, 0.016, 6, 16), mats.accent, 0, 0, 0.42, { rx: Math.PI / 2 });
    addMesh(group, new THREE.SphereGeometry(0.05, 12, 10), mats.metal, 0, 0, -0.31);
    return { group, holder: 'right', baseX: 1.2 };
  }

  // Default: a short bow held in the left hand. Limbs arc through +Z.
  const curve = new THREE.QuadraticBezierCurve3(
    new THREE.Vector3(0, 0.33, 0),
    new THREE.Vector3(0, 0, 0.2),
    new THREE.Vector3(0, -0.33, 0)
  );
  addMesh(group, new THREE.TubeGeometry(curve, 22, 0.016, 7, false), mats.wood);
  addMesh(group, box(0.05, 0.15, 0.06, 0.022), mats.leatherDark, 0, 0, 0.095);
  addMesh(group, new THREE.CylinderGeometry(0.02, 0.02, 0.06, 8), mats.accent, 0, 0.33, 0, { rz: Math.PI / 2 });
  addMesh(group, new THREE.CylinderGeometry(0.02, 0.02, 0.06, 8), mats.accent, 0, -0.33, 0, { rz: Math.PI / 2 });
  const stringGeometry = new THREE.BufferGeometry();
  stringGeometry.setAttribute('position', new THREE.BufferAttribute(new Float32Array([
    0, 0.33, 0,
    0, 0, 0,
    0, -0.33, 0
  ]), 3));
  const string = new THREE.Line(stringGeometry, new THREE.LineBasicMaterial({ color: 0xefe4cc, transparent: true, opacity: 0.9 }));
  string.name = 'BowString';
  group.add(string);
  return { group, holder: 'left', baseX: 0.08, string };
}

// ------------------------------------------------------------- attack tables

// Ranged variants. `draw` scales the string pull, `kick` the recoil.
const RANGED_VARIANTS = {
  draw: { draw: 0.96, arm: 0.26, elbow: -0.48, twist: 0.2, kick: 0.95, armL: 0.03, release: 0.085, after: 0.36 },
  snap: { draw: 0.54, arm: 0.12, elbow: -0.3, twist: 0.07, kick: 0.55, armL: 0.02, release: 0.055, after: 0.24 },
  high: { draw: 1.0, arm: 0.42, elbow: -0.58, twist: 0.24, kick: 1.25, armL: -0.2, release: 0.09, after: 0.4 }
};

// Melee variants. Each has a "raise" pose, a "strike" pose, a swing time and a
// follow-through time. Values are pose offsets from the class ready pose.
const MELEE_VARIANTS = {
  thrust: {
    raise: { armRx: 0.3, elbowRx: -0.9, torsoYaw: 0.32, weaponRx: 0.14, torsoPitch: 0.03 },
    strike: { armRx: -0.9, elbowRx: 0.55, torsoYaw: -0.28, weaponRx: -0.12, torsoPitch: 0.16, lunge: 0.16 },
    swing: 0.11, follow: 0.22, kick: 0.35
  },
  overhead: {
    raise: { armRx: -1.42, elbowRx: 0.32, torsoYaw: 0.32, torsoPitch: -0.12, weaponRx: -0.1 },
    strike: { armRx: 0.34, elbowRx: -0.24, torsoYaw: -0.36, torsoPitch: 0.16, lunge: 0.1, weaponRx: 0.1 },
    swing: 0.16, follow: 0.27, kick: 0.45
  },
  sweep: {
    raise: { armRx: -0.55, armRy: 0.62, elbowRx: -0.42, torsoYaw: 0.5, torsoPitch: 0.02 },
    strike: { armRx: -0.26, armRy: -0.92, elbowRx: 0.1, torsoYaw: -0.55, torsoPitch: 0.08, lunge: 0.08, weaponRx: 0.26 },
    swing: 0.15, follow: 0.25, kick: 0.4
  },
  bash: {
    raise: { armLx: 0.24, armLz: 0.16, elbowLx: 0.2, torsoYaw: 0.26, torsoPitch: 0.02, armRx: 0.12, elbowRx: -0.2 },
    strike: { armLx: -0.78, elbowLx: 0.42, armLz: 0.3, torsoYaw: -0.42, torsoPitch: 0.12, lunge: 0.24, armRx: 0.06 },
    swing: 0.1, follow: 0.24, kick: 0.42
  },
  smash: {
    raise: { armRx: -1.74, elbowRx: 0.5, torsoYaw: 0.38, torsoPitch: -0.14, weaponRx: -0.18, armRy: 0.1 },
    strike: { armRx: 0.46, elbowRx: -0.22, torsoYaw: -0.4, torsoPitch: 0.24, lunge: 0.18, weaponRx: 0.14 },
    swing: 0.2, follow: 0.34, kick: 0.7
  },
  swing: {
    raise: { armRx: -0.38, armRy: 0.72, elbowRx: -0.36, torsoYaw: 0.55, torsoPitch: 0.02 },
    strike: { armRx: -0.22, armRy: -0.88, elbowRx: 0.12, torsoYaw: -0.6, torsoPitch: 0.1, lunge: 0.1, weaponRx: 0.3 },
    swing: 0.16, follow: 0.27, kick: 0.55
  },
  jab: {
    raise: { armRx: 0.26, elbowRx: -0.76, torsoYaw: 0.24, weaponRx: 0.1 },
    strike: { armRx: -0.74, elbowRx: 0.5, torsoYaw: -0.24, torsoPitch: 0.13, lunge: 0.14, weaponRx: -0.08 },
    swing: 0.1, follow: 0.2, kick: 0.4
  },
  chop: {
    raise: { armRx: -1.5, armRy: 0.36, elbowRx: 0.22, torsoYaw: 0.36, torsoRoll: -0.1, torsoPitch: -0.1, weaponRx: -0.2 },
    strike: { armRx: -0.05, armRy: -0.55, elbowRx: 0.04, torsoYaw: -0.45, torsoRoll: 0.14, torsoPitch: 0.2, lunge: 0.15, weaponRx: 0.26 },
    swing: 0.15, follow: 0.28, kick: 0.62
  },
  cleave: {
    raise: { armRx: -0.42, armRy: 0.82, elbowRx: -0.3, torsoYaw: 0.6, torsoRoll: -0.08, weaponRx: 0.05 },
    strike: { armRx: -0.2, armRy: -0.98, elbowRx: 0.1, torsoYaw: -0.65, torsoRoll: 0.13, torsoPitch: 0.12, lunge: 0.12, weaponRx: 0.32 },
    swing: 0.18, follow: 0.3, kick: 0.62
  },
  hook: {
    raise: { armRx: 0.42, elbowRx: -0.7, torsoYaw: 0.3, torsoPitch: 0.2, weaponRx: 0.15 },
    strike: { armRx: -1.12, elbowRx: 0.36, torsoYaw: -0.3, torsoPitch: -0.14, lunge: 0.1, weaponRx: -0.34 },
    swing: 0.13, follow: 0.24, kick: 0.5
  },
  cast: {
    raise: { armRx: -1.15, elbowRx: 0.46, torsoYaw: 0.2, torsoPitch: -0.1, weaponRx: -0.15 },
    strike: { armRx: -0.08, elbowRx: -0.35, torsoYaw: -0.26, torsoPitch: 0.16, lunge: 0.08, weaponRx: -0.45 },
    swing: 0.17, follow: 0.3, kick: 0.5
  },
  swat: {
    raise: { armLx: -0.95, armLz: 0.12, elbowLx: 0.34, torsoYaw: 0.28, torsoPitch: -0.04 },
    strike: { armLx: 0.42, elbowLx: -0.3, torsoYaw: -0.32, torsoPitch: 0.12, lunge: 0.1 },
    swing: 0.14, follow: 0.24, kick: 0.35
  },
  // Throwing axe moves: a big overhand hurl, a sidearm throw, and a quick flip.
  hurlOver: {
    raise: { armRx: -2.0, armRy: 0.15, elbowRx: 0.35, torsoYaw: 0.45, torsoPitch: -0.16, armLx: -0.35, elbowLx: -0.4 },
    strike: { armRx: -1.0, elbowRx: 0.5, torsoYaw: -0.35, torsoPitch: 0.26, lunge: 0.16, armLx: 0.2 },
    swing: 0.1, follow: 0.24, kick: 0.5
  },
  hurlSide: {
    raise: { armRx: -1.0, armRy: 1.0, elbowRx: -0.2, torsoYaw: 0.55, torsoRoll: -0.1, armLx: -0.3 },
    strike: { armRx: -1.1, armRy: -0.6, elbowRx: 0.35, torsoYaw: -0.5, torsoPitch: 0.2, lunge: 0.14, armLx: 0.2 },
    swing: 0.11, follow: 0.24, kick: 0.5
  },
  hurlQuick: {
    raise: { armRx: -1.45, elbowRx: 0.2, torsoYaw: 0.2, torsoPitch: -0.08, armLx: -0.2 },
    strike: { armRx: -0.8, elbowRx: 0.5, torsoYaw: -0.2, torsoPitch: 0.18, lunge: 0.12, armLx: 0.1 },
    swing: 0.08, follow: 0.2, kick: 0.4
  }
};

// Shotgun moves. `brace` is how hard the stock is tucked in before the shot,
// `recoil` how far the gun kicks back, and `pump` slides the fore-end.
const GUN_VARIANTS = {
  blast: { brace: 0.34, recoil: 1.0, kick: 1.2, after: 0.34, raise: 0.0, pump: false },
  double: { brace: 0.36, recoil: 0.68, kick: 1.35, after: 0.4, raise: -0.07, pump: false },
  pump: { brace: 0.32, recoil: 0.78, kick: 1.05, after: 0.5, raise: 0.04, pump: true }
};

const MOVESETS = {
  spearShield: ['bash', 'thrust', 'overhead', 'sweep'],
  spear: ['thrust', 'sweep', 'overhead'],
  bow: ['draw', 'snap', 'high'],
  club: ['smash', 'swing', 'jab'],
  axe: ['chop', 'cleave', 'hook'],
  staff: ['sweep', 'cast', 'overhead'],
  basket: ['swat', 'bash'],
  sword: ['chop', 'cleave', 'thrust'],
  greatsword: ['overhead', 'cleave', 'thrust'],
  maul: ['smash', 'overhead', 'sweep'],
  flail: ['swing', 'smash', 'cleave'],
  knuckles: ['jab', 'hook', 'swing'],
  bottle: ['jab', 'overhead', 'swing'],
  shotgun: ['blast', 'double', 'pump'],
  hatchet: ['chop', 'jab', 'swing'],
  throwAxe: ['hurlOver', 'hurlSide', 'hurlQuick'],
  broadAxe: ['cleave', 'chop', 'sweep'],
  default: ['thrust', 'overhead', 'sweep']
};

const POSE_KEYS = [
  'armRx', 'armRy', 'armRz', 'elbowRx',
  'armLx', 'armLy', 'armLz', 'elbowLx',
  'torsoYaw', 'torsoPitch', 'torsoRoll', 'weaponRx', 'lunge'
];

function emptyPose() {
  const pose = {};
  for (const key of POSE_KEYS) pose[key] = 0;
  return pose;
}

function poseLerp(from, to, t) {
  const pose = {};
  for (const key of POSE_KEYS) {
    const a = from[key] ?? 0;
    const b = to[key] ?? 0;
    pose[key] = a + (b - a) * t;
  }
  return pose;
}

// ----------------------------------------------------------------- tiny person

export class TinyPersonRig {
  constructor(spec) {
    this.spec = spec;
    this.materials = makeMaterials(spec);
    this.root = new THREE.Group();
    this.root.name = `TinyPerson_${spec.name ?? 'folk'}`;
    this.visual = new THREE.Group();
    this.root.add(this.visual);
    this.visual.scale.setScalar(spec.height ?? 1);

    const build = spec.build ?? 1;
    this.build = build;
    this.idleTime = 0;
    this.idleOffset = (hashString(spec.name + (spec.hair ?? '')) % 1000) / 1000 * TAU;
    this.phase = this.idleOffset;
    this.turnPhase = this.idleOffset * 0.5;
    this.moveBlend = 0;
    this.hitKick = 0;
    this.blockKick = 0;
    this.hitSide = (hashString(`${spec.name ?? 'folk'}hit`) % 2) ? 1 : -1;
    this.deadBlend = 0;
    this.fallSide = ((hashString(spec.name ?? 'x') % 2) ? 1 : -1) * (0.08 + (hashString(spec.name ?? 'y') % 100) / 1000);
    // Three fall styles. Bows and staffs mostly topple backwards.
    const styleRoll = hashString(`${spec.name ?? 'folk'}death`) % 3;
    this.deathStyle = spec.weapon === 'bow' ? 'back' : ['back', 'forward', 'side'][styleRoll];
    this.headYaw = 0;
    this.headPitch = 0;
    this.kick = 0;
    this.attack = null;
    this.attackCount = 0;
    this.stringDraw = 0;
    this._released = false;

    // Motion state
    this.targetYaw = 0;
    this.yawRate = 0;
    this.runBlend = 0;
    this.strafeAmt = 0;
    this.backBlend = 0;
    this.turnBlend = 0;
    this.guardBlend = 0;
    this.stunBlend = 0;
    this.stunTime = 0;

    // Dropped weapon state
    this.wasDead = false;
    this.drop = null;
    this.weaponHolder = null;
    this.weaponBaseX = 0;
    this.weaponType = spec.weapon ?? 'spear';
    this.twoHanded = ['greatsword', 'maul', 'broadAxe'].includes(this.weaponType);
    this.gun = this.weaponType === 'shotgun';
    this.thrower = this.weaponType === 'throwAxe';
    // When true, even a fighter without a shield holds the guard stance
    // (the Showcase uses this for the Guard pose).
    this.forceGuard = false;
    this.flailHead = null;
    this.moveset = this._pickMoveset();

    this.hipY = 0.56;
    this.modelHeight = 1.36;

    this._buildLegsAndBody();
    this._buildArms();
    this._buildHead();
    this._buildExtras();
    this._buildStunStars();
    this._applyPose();
    this.update(0, { speed: 0, dead: false });
  }

  _pickMoveset() {
    const weapon = this.weaponType;
    if (weapon === 'spear') return this.spec.shield ? MOVESETS.spearShield : MOVESETS.spear;
    if (weapon === 'bow') return MOVESETS.bow;
    if (weapon === 'club') return MOVESETS.club;
    if (weapon === 'axe') return MOVESETS.axe;
    if (weapon === 'staff') return MOVESETS.staff;
    if (weapon === 'basket') return MOVESETS.basket;
    if (weapon === 'sword') return MOVESETS.sword;
    if (weapon === 'greatsword') return MOVESETS.greatsword;
    if (weapon === 'maul') return MOVESETS.maul;
    if (weapon === 'flail') return MOVESETS.flail;
    if (weapon === 'knuckles') return MOVESETS.knuckles;
    if (weapon === 'bottle') return MOVESETS.bottle;
    if (weapon === 'shotgun') return MOVESETS.shotgun;
    if (weapon === 'hatchet') return MOVESETS.hatchet;
    if (weapon === 'throwAxe') return MOVESETS.throwAxe;
    if (weapon === 'broadAxe') return MOVESETS.broadAxe;
    return MOVESETS.default;
  }

  _buildLegsAndBody() {
    const b = this.build;
    const m = this.materials;

    this.hips = new THREE.Group();
    this.hips.position.y = this.hipY;
    this.visual.add(this.hips);

    // Torso pivots at the hips and carries arms, head, tools and cloth.
    this.torso = new THREE.Group();
    this.hips.add(this.torso);

    // Tapered tunic: a smooth lathe from flared hem to shoulders.
    const profile = [
      new THREE.Vector2(0.205, 0.0),
      new THREE.Vector2(0.21, 0.045),
      new THREE.Vector2(0.19, 0.14),
      new THREE.Vector2(0.168, 0.25),
      new THREE.Vector2(0.152, 0.34),
      new THREE.Vector2(0.132, 0.41),
      new THREE.Vector2(0.085, 0.455)
    ];
    addMesh(this.torso, new THREE.LatheGeometry(profile, 20), m.tunic, 0, 0.025, 0, { sx: b, sz: b });

    // Soft rounded shoulders under the scarf.
    addMesh(this.torso, new THREE.SphereGeometry(0.165, 18, 12), m.tunic2, 0, 0.375, -0.005, { sx: 1.2 * b, sy: 0.68, sz: 0.8 * b });

    // Hem, belt, buckle and a bright scarf.
    addMesh(this.torso, new THREE.TorusGeometry(0.207 * b, 0.017, 7, 26), m.accent, 0, 0.072, 0, { rx: Math.PI / 2 });
    addMesh(this.torso, new THREE.TorusGeometry(0.174 * b, 0.025, 8, 24), m.leatherDark, 0, 0.225, 0, { rx: Math.PI / 2 });
    addMesh(this.torso, box(0.062, 0.066, 0.032, 0.02), m.gold, 0, 0.225, 0.185 * b);
    addMesh(this.torso, new THREE.TorusGeometry(0.098 * b, 0.04, 9, 22), m.accent, 0, 0.45, 0.008, { rx: Math.PI / 2 });
    addMesh(this.torso, box(0.078, 0.23, 0.042, 0.028), m.accent, 0.085 * b, 0.335, -0.13 * b, { rx: -0.16, rz: -0.14 });

    // Belt pouch and a small wooden charm.
    addMesh(this.torso, box(0.1, 0.115, 0.07, 0.028), m.leather, 0.17 * b, 0.16, 0.07, { rz: -0.12 });
    addMesh(this.torso, box(0.104, 0.036, 0.076, 0.014), m.leatherDark, 0.17 * b, 0.202, 0.07, { rz: -0.12 });
    addMesh(this.torso, new THREE.SphereGeometry(0.022, 10, 8), m.gold, 0.17 * b, 0.2, 0.112);

    // Legs: hip -> thigh -> knee -> shin + boot.
    const makeLeg = (side) => {
      const leg = new THREE.Group();
      leg.position.set(side * 0.086 * b, 0, 0);
      this.hips.add(leg);
      addMesh(leg, capsule(0.064, 0.15), m.pants, 0, -0.115, 0);
      const knee = new THREE.Group();
      knee.position.set(0, -0.235, 0);
      leg.add(knee);
      addMesh(knee, capsule(0.054, 0.12), m.pants, 0, -0.108, 0);
      addMesh(knee, new THREE.CylinderGeometry(0.071, 0.066, 0.105, 12), m.leatherDark, 0, -0.195, 0);
      addMesh(knee, box(0.138, 0.102, 0.235, 0.048, 3), m.leather, 0, -0.256, 0.048);
      addMesh(knee, box(0.142, 0.032, 0.255, 0.014, 2), m.leatherDark, 0, -0.307, 0.052);
      return { leg, knee };
    };
    const left = makeLeg(-1);
    const right = makeLeg(1);
    this.legL = left.leg;
    this.legR = right.leg;
    this.kneeL = left.knee;
    this.kneeR = right.knee;

    // A small cloth skirt panel on each side adds life to the tunic.
    addMesh(this.hips, box(0.14, 0.17, 0.03, 0.028), m.tunic, 0, -0.075, 0.17 * b, { rx: 0.08 });
    addMesh(this.hips, box(0.14, 0.19, 0.03, 0.028), m.tunic, 0, -0.085, -0.165 * b, { rx: -0.08 });
  }

  _buildArms() {
    const b = this.build;
    const m = this.materials;
    const weapon = this.spec.weapon ?? 'spear';
    const hasShield = !!this.spec.shield;

    const makeArm = (side) => {
      const arm = new THREE.Group();
      arm.position.set(side * 0.185 * b, 0.395, 0);
      this.torso.add(arm);
      addMesh(arm, new THREE.SphereGeometry(0.075, 14, 10), m.tunic2, 0, -0.004, 0, { sx: 1.02, sy: 0.92, sz: 1.0 });
      addMesh(arm, capsule(0.048, 0.11), m.tunic2, 0, -0.078, 0);
      const elbow = new THREE.Group();
      elbow.position.set(0, -0.165, 0);
      arm.add(elbow);
      addMesh(elbow, capsule(0.041, 0.11), m.skin, 0, -0.066, 0);
      addMesh(elbow, new THREE.CylinderGeometry(0.048, 0.045, 0.048, 12), m.leather, 0, -0.126, 0);
      const hand = new THREE.Group();
      hand.position.set(0, -0.165, 0);
      elbow.add(hand);
      addMesh(hand, new THREE.SphereGeometry(0.054, 12, 10), m.skin, 0, -0.008, 0.004, { sy: 1.08, sz: 0.92 });
      return { arm, elbow, hand };
    };

    const left = makeArm(-1);
    const right = makeArm(1);
    this.armL = left.arm;
    this.elbowL = left.elbow;
    this.handL = left.hand;
    this.armR = right.arm;
    this.elbowR = right.elbow;
    this.handR = right.hand;

    // Base pose, chosen by the tool in hand.
    const pose = {
      armL: { x: -0.07, y: 0, z: -0.09 },
      elbowL: { x: -0.22 },
      armR: { x: -0.38, y: 0, z: 0.12 },
      elbowR: { x: -0.62 }
    };

    if (weapon === 'shotgun') {
      // Both hands up: trigger hand on the grip, support hand under the fore-end.
      pose.armL = { x: -1.0, y: -0.45, z: 0.25 };
      pose.elbowL = { x: -0.9 };
      pose.armR = { x: -0.75, y: 0.1, z: 0.08 };
      pose.elbowR = { x: -1.05 };
    } else if (this.twoHanded) {
      // Two hands on the haft: both arms reached forward toward the grip.
      pose.armL = { x: -0.72, y: -0.42, z: 0.34 };
      pose.elbowL = { x: -0.78 };
      pose.armR = { x: -0.62, y: 0.18, z: 0.1 };
      pose.elbowR = { x: -0.78 };
    } else if (weapon === 'knuckles') {
      // Brawler guard with both fists up.
      pose.armL = { x: -0.8, y: -0.1, z: -0.28 };
      pose.elbowL = { x: -1.55 };
      pose.armR = { x: -0.7, y: 0.15, z: 0.22 };
      pose.elbowR = { x: -1.6 };
    } else if (weapon === 'bow') {
      pose.armL = { x: -1.28, y: 0.1, z: -0.06 };
      pose.elbowL = { x: -0.1 };
      pose.armR = { x: -0.95, y: -0.32, z: 0.16 };
      pose.elbowR = { x: -1.02 };
    } else if (weapon === 'basket') {
      pose.armL = { x: 0.08, y: 0, z: -0.16 };
      pose.elbowL = { x: -0.32 };
      pose.armR = { x: -0.08, y: 0, z: 0.18 };
      pose.elbowR = { x: -0.32 };
    } else if (hasShield) {
      pose.armL = { x: -0.55, y: 0.05, z: -0.12 };
      pose.elbowL = { x: -0.85 };
      pose.armR = { x: -0.42, y: 0.05, z: 0.1 };
      pose.elbowR = { x: -0.55 };
    }
    this.pose = pose;

    // Tool / weapon goes in the right hand, except bows and baskets (left).
    const built = buildWeapon(weapon, m);
    this.weaponType = weapon;
    this.weaponHolder = built.holder === 'left' ? this.handL : this.handR;
    if (built.holder === 'left') {
      this.handL.add(built.group);
      this.weaponBaseX = built.baseX - (pose.armL.x + pose.elbowL.x);
    } else {
      this.handR.add(built.group);
      this.weaponBaseX = built.baseX;
    }
    this.weapon = built.group;
    this.bowString = built.string ?? null;
    this.flailHead = built.head ?? null;

    // Round shield strapped to the left forearm; counter-rotated every frame so it faces forward.
    if (hasShield) {
      const shield = new THREE.Group();
      shield.position.set(0, -0.13, 0.075);
      this.elbowL.add(shield);
      addMesh(shield, new THREE.CylinderGeometry(0.215, 0.215, 0.045, 24), m.wood, 0, 0, 0, { rx: Math.PI / 2 });
      addMesh(shield, new THREE.TorusGeometry(0.214, 0.024, 8, 26), m.metal, 0, 0, 0.008);
      addMesh(shield, new THREE.TorusGeometry(0.145, 0.014, 6, 24), m.accent, 0, 0, 0.026, { shadow: false });
      addMesh(shield, new THREE.SphereGeometry(0.07, 14, 10), m.metal, 0, 0, 0.012, { sz: 0.55 });
      shield.rotation.x = -(pose.armL.x + pose.elbowL.x);
      this.shield = shield;
    }

    // A thick fur collar for the big raider.
    if (this.spec.fur) {
      addMesh(this.torso, new THREE.TorusGeometry(0.17 * b, 0.055, 9, 22), m.fur, 0, 0.405, -0.02, { rx: Math.PI / 2, sz: 1.0 });
    }
  }

  _buildHead() {
    const b = this.build;
    const m = this.materials;
    const hc = { x: 0, y: 0.16, z: 0.012 };

    this.head = new THREE.Group();
    this.head.position.set(0, 0.47, 0);
    this.torso.add(this.head);

    addMesh(this.head, new THREE.CylinderGeometry(0.056, 0.062, 0.09, 12), m.skin, 0, 0.025, 0);
    addMesh(this.head, new THREE.SphereGeometry(0.158, 24, 18), m.skin, hc.x, hc.y, hc.z, { sy: 1.045, sz: 0.985 });
    buildHair(this.head, m, this.spec, hc);
    buildFace(this.head, m, this.spec, hc);

    this.headCenter = hc;
  }

  _buildExtras() {
    const b = this.build;
    const m = this.materials;

    if (this.spec.quiver) {
      const quiver = new THREE.Group();
      quiver.position.set(0.11 * b, 0.35, -0.17 * b);
      quiver.rotation.set(-0.18, 0.1, -0.38);
      this.torso.add(quiver);
      addMesh(quiver, new THREE.CylinderGeometry(0.058, 0.052, 0.44, 12), m.leatherDark, 0, 0, 0);
      addMesh(quiver, new THREE.TorusGeometry(0.058, 0.014, 6, 18), m.accent, 0, 0.18, 0, { rx: Math.PI / 2, shadow: false });
      for (let i = 0; i < 3; i++) {
        const ox = (i - 1) * 0.027;
        addMesh(quiver, new THREE.CylinderGeometry(0.008, 0.008, 0.32, 6), m.woodLight, ox, 0.34, 0.005 * i, { shadow: false });
        addMesh(quiver, new THREE.ConeGeometry(0.026, 0.085, 6), i === 1 ? m.accent : m.tunic2, ox, 0.515, 0.005 * i, { shadow: false });
      }
      // Cross-body strap.
      addMesh(this.torso, new THREE.TorusGeometry(0.188 * b, 0.016, 6, 24), m.leatherDark, 0, 0.31, 0, { rx: Math.PI / 2, rz: 0.38 });
    }

    if (this.spec.cape) {
      this.cape = new THREE.Group();
      this.cape.position.set(0, 0.44, -0.135 * b);
      this.torso.add(this.cape);
      addMesh(this.cape, box(0.36, 0.55, 0.035, 0.032), m.tunic, 0, -0.27, -0.01, { rx: -0.03 });
      addMesh(this.cape, box(0.365, 0.055, 0.04, 0.018), m.accent, 0, -0.54, -0.012, { rx: -0.03 });
      addMesh(this.cape, new THREE.TorusGeometry(0.115 * b, 0.024, 8, 20), m.accent, 0, 0.045, 0.02, { rx: Math.PI / 2, sz: 0.9 });
    }
  }

  _buildStunStars() {
    // Three little gold stars that circle the head while stunned.
    this.stars = new THREE.Group();
    this.stars.visible = false;
    this.visual.add(this.stars);
    const material = new THREE.MeshBasicMaterial({ color: '#ffe27a' });
    const geometry = new THREE.OctahedronGeometry(0.055, 0);
    for (let i = 0; i < 3; i++) {
      const star = new THREE.Mesh(geometry, material);
      star.scale.set(1, 1.25, 0.55);
      star.castShadow = false;
      this.stars.add(star);
    }
    this.starGeometry = geometry;
    this.starMaterial = material;
  }

  _applyPose(overrides = {}) {
    const p = this.pose;
    const o = overrides;
    this.armL.rotation.set(p.armL.x + (o.armLx ?? 0), p.armL.y + (o.armLy ?? 0), p.armL.z + (o.armLz ?? 0));
    this.elbowL.rotation.x = p.elbowL.x + (o.elbowLx ?? 0);
    this.armR.rotation.set(p.armR.x + (o.armRx ?? 0), p.armR.y + (o.armRy ?? 0), p.armR.z + (o.armRz ?? 0));
    this.elbowR.rotation.x = p.elbowR.x + (o.elbowRx ?? 0);
    if (this.weapon) this.weapon.rotation.x = this.weaponBaseX + (o.weaponRx ?? 0);
    if (this.shield) {
      this.shield.rotation.x = -(this.armL.rotation.x + this.elbowL.rotation.x) * 0.94 + 0.06;
    }
  }

  // --------------------------------------------------------- dropped weapon

  _dropWeapon() {
    if (!this.weapon || this.drop) return;
    this.root.updateWorldMatrix(true, true);
    const worldPos = new THREE.Vector3();
    const worldQuat = new THREE.Quaternion();
    this.weapon.getWorldPosition(worldPos);
    this.weapon.getWorldQuaternion(worldQuat);

    // Move the weapon out of the hand and into the root, at the same world pose.
    this.root.add(this.weapon);
    const localPos = this.root.worldToLocal(worldPos.clone());
    const rootQuat = new THREE.Quaternion();
    this.root.getWorldQuaternion(rootQuat);
    const localQuat = rootQuat.invert().multiply(worldQuat);

    const holderLeft = this.weaponHolder === this.handL;
    const r = (hashString(`${this.spec.name ?? 'folk'}drop`) % 1000) / 1000;
    const side = holderLeft ? -1 : 1;
    const spread = 0.42 + r * 0.24;
    const direction = side * (0.85 + r * 0.55);
    const toPos = new THREE.Vector3(side * spread, 0.055, 0.22 + r * 0.3);
    let toQuat;
    if (this.weaponType === 'bow') {
      toQuat = new THREE.Quaternion().setFromEuler(new THREE.Euler(0.08, direction, Math.PI / 2 - 0.1, 'YXZ'));
    } else if (this.weaponType === 'basket') {
      toQuat = new THREE.Quaternion().setFromEuler(new THREE.Euler(-Math.PI / 2 + 0.25, direction, 0.2, 'YXZ'));
      toPos.y = 0.15;
    } else {
      toQuat = new THREE.Quaternion().setFromEuler(new THREE.Euler(0.05, direction, 0.12 * side + (r - 0.5) * 0.2, 'YXZ'));
    }

    this.drop = {
      t: 0,
      duration: 0.46,
      fromPos: localPos,
      fromQuat: localQuat,
      toPos,
      toQuat,
      spin: (r - 0.5) * 0.9
    };
    this.weapon.position.copy(localPos);
    this.weapon.quaternion.copy(localQuat);
  }

  _restoreWeapon() {
    if (!this.weapon || !this.drop) return;
    this.weaponHolder.add(this.weapon);
    this.weapon.position.set(0, 0, 0);
    this.weapon.quaternion.identity();
    this.weapon.rotation.set(this.weaponBaseX, 0, 0);
    this.drop = null;
  }

  // ------------------------------------------------------------- public API

  /**
   * Start an attack. `mode` is 'melee' or 'ranged'. `variant` picks a move;
   * when omitted the class cycles through its own moveset. Returns the chosen
   * variant name so a renderer can pick matching effects.
   */
  playAttack(mode, windup = 0.25, variant = null) {
    const w = Math.max(0.05, windup);
    // Throwing axes use ranged combat rules but a melee-style hurl pose, so a
    // ranged throw never falls back to the bow animation.
    const throwRanged = mode === 'ranged' && this.thrower;
    const rangedTable = this.gun ? GUN_VARIANTS : this.thrower ? MELEE_VARIANTS : RANGED_VARIANTS;
    const set = mode === 'ranged'
      ? (this.gun ? MOVESETS.shotgun : this.thrower ? MOVESETS.throwAxe : MOVESETS.bow)
      : this.moveset;
    let name = variant && set.includes(variant) ? variant : set[this.attackCount % set.length];
    let spec = mode === 'ranged' ? rangedTable[name] : MELEE_VARIANTS[name];
    if (!spec) {
      name = mode === 'ranged' ? (this.gun ? 'blast' : this.thrower ? 'hurlOver' : 'draw') : 'overhead';
      spec = mode === 'ranged' ? rangedTable[name] : MELEE_VARIANTS.overhead;
    }
    this.attackCount++;
    const tail = mode === 'ranged' && !throwRanged
      ? (spec.after ?? 0.36)
      : ((spec.swing ?? 0.16) + (spec.follow ?? 0.27));
    this.attack = {
      mode,
      variant: name,
      spec,
      windup: w,
      time: 0,
      duration: w + tail,
      released: false
    };
    this._released = false;
    return name;
  }

  cancelAttack() {
    this.attack = null;
    this.stringDraw = 0;
  }

  /** Hit flinch. `strength` roughly 0..1.5; shield bearers also lift the shield. */
  playHit(strength = 1) {
    this.hitKick = Math.min(1.5, this.hitKick + strength);
    this.blockKick = Math.min(1.2, this.blockKick + strength * 0.9);
    this.hitSide = ((hashString(`${this.spec.name ?? 'folk'}${Math.round(strength * 100)}${this.idleTime.toFixed(3)}`) % 2) ? 1 : -1);
  }

  setPosition(x, y, z) {
    this.root.position.set(x, y ?? 0, z);
  }

  setYaw(yaw) {
    this.targetYaw = yaw;
  }

  /**
   * Advance the procedural animation.
   * motion: {
   *   speed, runSpeed, dead, lookYaw, lookPitch,
   *   forward (forward velocity / runSpeed, negative = backing up),
   *   strafe (lateral velocity / runSpeed, positive = moving to the right),
   *   guard (true when a shield bearer should hold the shield up),
   *   stunned (true while stunned)
   * }
   */
  update(dt, motion = {}) {
    const {
      speed = 0,
      runSpeed = 4.5,
      dead = false,
      lookYaw = null,
      lookPitch = 0,
      forward = null,
      strafe = 0,
      guard = false,
      stunned = false
    } = motion;
    const step = Math.max(0, dt);
    const alive = !dead;

    this.idleTime += step;
    if (dead && this.attack) this.cancelAttack();

    // --- yaw: follow the target yaw and remember how fast we turned
    const yawTarget = this.targetYaw;
    const yawDelta = shortestAngle(yawTarget - this.root.rotation.y);
    let rawRate = 0;
    if (step > 0) {
      if (Math.abs(yawDelta) > 1.25) {
        this.root.rotation.y = yawTarget; // teleport or respawn
      } else {
        this.root.rotation.y = yawTarget;
        rawRate = yawDelta / step;
      }
    } else {
      this.root.rotation.y = yawTarget;
    }
    this.yawRate += (clamp(rawRate, -9, 9) - this.yawRate) * (1 - Math.exp(-13 * step));

    // --- movement blending, run blend, strafe and back-pedal
    const maxRun = Math.max(2.4, runSpeed);
    const speedNorm = clamp(speed / maxRun, 0, 1.35);
    const moving = speed > 0.08 && alive && !stunned;
    const runTarget = moving ? clamp((speedNorm - 0.55) / 0.34, 0, 1) : 0;
    this.runBlend += (runTarget - this.runBlend) * (1 - Math.exp(-(runTarget > this.runBlend ? 7 : 5) * step));
    if (this.runBlend < 0.001) this.runBlend = 0;
    const run = this.runBlend;

    const blendTarget = moving ? 0.38 + Math.min(1, speedNorm) * 0.62 : 0;
    this.moveBlend += (blendTarget - this.moveBlend) * (1 - Math.exp(-(moving ? 9 : 7) * step));
    if (this.moveBlend < 0.001) this.moveBlend = 0;
    if (moving) {
      this.phase += step * (5.1 + 5.0 * Math.min(1, speedNorm) + 2.2 * run);
      if (this.phase > TAU * 1000) this.phase -= TAU * 1000;
    }

    const strafeIn = clamp(strafe ?? 0, -1.3, 1.3);
    const strafeTarget = moving && Math.abs(strafeIn) > 0.16 ? clamp(strafeIn / 0.7, -1, 1) : 0;
    this.strafeAmt += (strafeTarget - this.strafeAmt) * (1 - Math.exp(-9 * step));
    if (Math.abs(this.strafeAmt) < 0.001) this.strafeAmt = 0;
    const strafeAmount = Math.abs(this.strafeAmt);
    const strafeDir = this.strafeAmt >= 0 ? 1 : -1;

    const backTarget = (moving && forward != null && forward < -0.15) ? clamp(-forward / 0.6, 0, 1) : 0;
    this.backBlend += (backTarget - this.backBlend) * (1 - Math.exp(-9 * step));
    if (this.backBlend < 0.001) this.backBlend = 0;
    const back = this.backBlend;

    // --- turning in place: lean and shuffle feet when yaw changes quickly
    const turnTarget = alive && !stunned ? clamp(Math.abs(this.yawRate) / 5, 0, 1) * (1 - 0.55 * Math.min(1, speedNorm)) : 0;
    this.turnBlend += (turnTarget - this.turnBlend) * (1 - Math.exp(-10 * step));
    if (this.turnBlend < 0.001) this.turnBlend = 0;
    const turn = this.turnBlend;
    const turnDir = this.yawRate >= 0 ? 1 : -1;
    if (turn > 0.001) this.turnPhase += step * (7 + 3 * turn);

    // --- guard stance (shield up) and stun blend
    const guardTarget = (alive && !stunned && guard && (this.shield || this.forceGuard)) ? 1 : 0;
    this.guardBlend += (guardTarget - this.guardBlend) * (1 - Math.exp(-(guardTarget > this.guardBlend ? 11 : 6) * step));
    if (this.guardBlend < 0.001) this.guardBlend = 0;
    const guardAmt = this.guardBlend;

    const stunTarget = (alive && stunned) ? 1 : 0;
    this.stunBlend += (stunTarget - this.stunBlend) * (1 - Math.exp(-(stunTarget > this.stunBlend ? 13 : 2.7) * step));
    if (this.stunBlend < 0.001) this.stunBlend = 0;
    const stun = this.stunBlend;
    if (stun > 0.001) this.stunTime += step;

    const b = this.moveBlend;
    const s = Math.sin(this.phase);
    const c = Math.cos(this.phase);
    const breath = Math.sin(this.idleTime * 1.65 + this.idleOffset);
    const idleScan = Math.sin(this.idleTime * 0.42 + this.idleOffset);

    // --- attack overlay
    const atk = emptyPose();
    if (this.attack) {
      const a = this.attack;
      a.time += step;
      const w = a.windup;
      const sp = a.spec;
      if (a.mode === 'ranged' && !this.thrower) {
        if (this.gun) {
          // Shotgun: tuck the stock, then kick back. 'pump' works the fore-end.
          if (a.time <= w) {
            const brace = easeOutCubic(Math.min(1, a.time / w));
            atk.armRx = 0.06 * sp.brace * brace;
            atk.armLx = -0.05 * sp.brace * brace;
            atk.elbowLx = 0.08 * sp.brace * brace;
            atk.torsoPitch = 0.06 * brace;
            atk.weaponRx = sp.raise * brace;
          } else {
            const since = a.time - w;
            if (!a.released) {
              a.released = true;
              this.kick = sp.kick;
            }
            // The shot leaves on the aimed barrel, then the kick rises over the
            // next 0.05 s and fades, so the muzzle flash sits at the true muzzle.
            const rec = since < 0.05
              ? since / 0.05
              : Math.max(0, 1 - (since - 0.05) / 0.17);
            atk.armRx = -0.2 * rec * sp.recoil;
            atk.elbowRx = -0.3 * rec * sp.recoil;
            atk.armLx = -0.1 * rec * sp.recoil;
            atk.torsoPitch = -0.15 * rec * sp.recoil;
            atk.weaponRx = -0.2 * rec * sp.recoil + sp.raise;
            if (sp.pump && since > 0.1) {
              const pump = Math.sin(clamp((since - 0.1) / 0.26) * Math.PI);
              atk.armLx += 0.3 * pump;
              atk.elbowLx += -0.28 * pump;
              atk.armLz += 0.16 * pump;
            }
          }
        } else {
          let draw;
          if (a.time <= w) {
            draw = easeOutCubic(Math.min(1, a.time / w));
          } else {
            const since = a.time - w;
            draw = Math.max(0, 1 - since / sp.release);
            if (!a.released) {
              a.released = true;
              this.kick = sp.kick;
            }
          }
          this.stringDraw = draw * sp.draw;
          atk.armRx = sp.arm * draw;
          atk.elbowRx = sp.elbow * draw;
          atk.torsoYaw = sp.twist * draw;
          atk.armLx = sp.armL * draw;
          if (a.variant === 'high') {
            atk.torsoPitch = -0.1 * draw;
            atk.weaponRx = -0.2 * draw;
          } else if (a.variant === 'snap') {
            atk.torsoPitch = 0.05 * draw;
            atk.weaponRx = 0.06 * draw;
          }
        }
      } else {
        const swingTime = sp.swing;
        const followTime = sp.follow;
        if (a.time < w) {
          const p = easeOutCubic(Math.min(1, a.time / w));
          Object.assign(atk, poseLerp(emptyPose(), sp.raise, p));
        } else if (a.time < w + swingTime) {
          const q = easeInOutCubic((a.time - w) / swingTime);
          Object.assign(atk, poseLerp(sp.raise, sp.strike, q));
          if (!a.released) {
            a.released = true;
            this.kick = sp.kick * 0.55;
          }
        } else {
          const r = easeInOutCubic(Math.min(1, (a.time - w - swingTime) / followTime));
          Object.assign(atk, poseLerp(sp.strike, emptyPose(), r));
        }
      }
      if (a.time >= a.duration) {
        this.attack = null;
        this.stringDraw = 0;
      }
    } else if (this.stringDraw !== 0) {
      this.stringDraw = Math.max(0, this.stringDraw - step * 12);
    }

    // Two-handed weapons: the support hand travels with the weapon arm.
    if (this.twoHanded) {
      atk.armLx += atk.armRx * 0.55;
      atk.elbowLx += atk.elbowRx * 0.5;
      atk.armLy += atk.armRy * 0.55;
      atk.armLz += atk.armRz * 0.4;
    }

    // --- hit flinch, block lift and recoil decay
    this.hitKick += (0 - this.hitKick) * (1 - Math.exp(-8.5 * step));
    if (this.hitKick < 0.001) this.hitKick = 0;
    this.blockKick += (0 - this.blockKick) * (1 - Math.exp(-11 * step));
    if (this.blockKick < 0.001) this.blockKick = 0;
    this.kick += (0 - this.kick) * (1 - Math.exp(-12 * step));
    const flinch = this.hitKick;
    const blockLift = this.shield ? Math.min(1, this.blockKick) : 0;

    // --- gait: legs, knees, hips (walk, run, strafe, back-pedal, turn)
    const walk = 1 - 0.6 * strafeAmount;
    const stride = (0.5 * b * Math.min(1.25, 0.8 + 0.2 * speedNorm) + 0.16 * run * b) * walk * (1 - 0.25 * back);
    let legLx = -s * stride;
    let legRx = s * stride;
    let kneeLx = 0.07 * b + Math.max(0, c) * 1.02 * b * (1 + 0.28 * run) + 0.12 * run * b;
    let kneeRx = 0.07 * b + Math.max(0, -c) * 1.02 * b * (1 + 0.28 * run) + 0.12 * run * b;
    let legLz = 0;
    let legRz = 0;

    if (strafeAmount > 0.001) {
      // Side shuffle: alternate lifting feet and stepping toward the travel side.
      const liftL = Math.max(0, s);
      const liftR = Math.max(0, -s);
      legLz += strafeDir * strafeAmount * (0.08 + 0.3 * liftL);
      legRz += strafeDir * strafeAmount * (0.08 + 0.3 * liftR);
      legLx += -strafeAmount * liftL * 0.22;
      legRx += -strafeAmount * liftR * 0.22;
      kneeLx += strafeAmount * liftL * 0.5;
      kneeRx += strafeAmount * liftR * 0.5;
    }
    if (turn > 0.001) {
      const ts = Math.sin(this.turnPhase);
      const tl = Math.max(0, ts);
      const tr = Math.max(0, -ts);
      legLx += turn * turnDir * ts * 0.16 - turn * tl * 0.14;
      legRx += -turn * turnDir * ts * 0.16 - turn * tr * 0.14;
      kneeLx += turn * tl * 0.45;
      kneeRx += turn * tr * 0.45;
      legLz += turn * turnDir * tl * 0.12;
      legRz += turn * turnDir * tr * 0.12;
    }
    if (stun > 0.001) {
      kneeLx += stun * (0.2 + 0.08 * Math.sin(this.stunTime * 3.2));
      kneeRx += stun * (0.2 - 0.08 * Math.sin(this.stunTime * 3.2));
      legLz -= stun * 0.08;
      legRz += stun * 0.08;
    }

    const bob = -(1 - Math.cos(this.phase * 2)) * 0.5 * (0.058 * b + 0.03 * run * b) * (1 - 0.4 * strafeAmount)
      - 0.012 * b - 0.05 * stun + breath * 0.006 * (1 - b);
    this.hips.position.y = this.hipY + bob;
    this.hips.position.x = (strafeAmount > 0.001 ? Math.sin(this.phase) * 0.035 * strafeAmount * strafeDir : 0)
      + (turn > 0.001 ? Math.sin(this.turnPhase) * 0.02 * turn * turnDir : 0)
      + flinch * this.hitSide * 0.03;
    this.hips.position.z = (atk.lunge ?? 0) - flinch * 0.07;
    this.hips.rotation.z = s * 0.022 * b * (1 - 0.7 * strafeAmount);
    this.hips.rotation.y = -s * 0.035 * b * (1 - 0.6 * strafeAmount);
    this.legL.rotation.x = legLx;
    this.legR.rotation.x = legRx;
    this.legL.rotation.z = legLz;
    this.legR.rotation.z = legRz;
    this.kneeL.rotation.x = kneeLx;
    this.kneeR.rotation.x = kneeRx;

    // --- torso: lean, twist, breathing and overlays
    const torsoPitch = 0.07 * b + 0.16 * run * b - 0.08 * back * b + 0.01 * breath * (1 - b)
      - flinch * 0.26 + this.kick * 0.03 + atk.torsoPitch + stun * 0.2;
    const torsoYaw = -s * 0.075 * b - this.kick * 0.03 + atk.torsoYaw
      - 0.16 * guardAmt * (this.attack?.variant === 'bash' ? 0.25 : 1)
      - flinch * this.hitSide * 0.12 + stun * Math.cos(this.stunTime * 2.1) * 0.1
      - turn * turnDir * 0.08;
    const torsoRoll = s * 0.032 * b * (1 - 0.7 * strafeAmount) - strafeDir * 0.12 * strafeAmount
      - turnDir * 0.1 * turn + atk.torsoRoll + flinch * this.hitSide * 0.18 + stun * Math.sin(this.stunTime * 3.2) * 0.15;
    this.torso.rotation.set(torsoPitch, torsoYaw, torsoRoll);

    // --- arms: counter-swing, pump when running, attack, guard and flinch
    const isBow = this.weaponType === 'bow';
    const isShield = !!this.shield;
    const isBasket = this.weaponType === 'basket';
    const swingLeft = isBow || isShield || isBasket ? 0.05 : 0.44;
    const swingRight = isBow || isBasket ? 0.04 : (isShield ? 0.14 : 0.2);
    const swingScale = (1 + 0.55 * run) * (1 - 0.5 * strafeAmount) * (1 - 0.25 * back);
    const guardScale = guardAmt * (this.attack?.variant === 'bash' ? 0.2 : 1);

    let armLxO = s * swingLeft * b * swingScale + breath * 0.02 * (1 - b) + flinch * 0.06 + atk.armLx;
    let armLyO = atk.armLy;
    let armLzO = atk.armLz + flinch * 0.04 - turnDir * 0.05 * turn;
    let elbowLxO = atk.elbowLx + 0.12 * run * b * (isShield ? 0.4 : 1);
    let armRxO = -s * swingRight * b * swingScale - breath * 0.018 * (1 - b) - flinch * 0.06 + atk.armRx;
    let armRyO = atk.armRy;
    let armRzO = atk.armRz;
    let elbowRxO = atk.elbowRx - (isShield ? 0.12 : 0.55) * run * b - 0.2 * back * b;
    let weaponRxO = atk.weaponRx - s * 0.035 * b * swingScale + this.kick * 0.045 - flinch * 0.07;

    // Shield guard stance and the lift when a blow lands on the shield.
    armLxO += -0.34 * guardScale - 0.26 * blockLift;
    armLzO += 0.24 * guardScale + 0.1 * blockLift;
    elbowLxO += 0.3 * guardScale + 0.15 * blockLift;
    if (!isShield && guardScale > 0) {
      // Shield-less guard (Showcase): weapon arm comes up into a ready stance.
      armRxO += -0.42 * guardScale;
      elbowRxO += -0.55 * guardScale;
      weaponRxO += -0.25 * guardScale;
      if (this.gun) {
        armLxO += -0.2 * guardScale;
        elbowLxO += -0.25 * guardScale;
      } else if (this.twoHanded) {
        armLxO += -0.23 * guardScale;
        elbowLxO += -0.28 * guardScale;
      }
    }

    // Stunned slump: arms and weapon hang loose.
    armLxO += 0.32 * stun;
    elbowLxO += 0.4 * stun;
    armRxO += 0.42 * stun;
    elbowRxO += 0.35 * stun;
    weaponRxO += 0.55 * stun;

    this._applyPose({
      armLx: armLxO, armLy: armLyO, armLz: armLzO, elbowLx: elbowLxO,
      armRx: armRxO, armRy: armRyO, armRz: armRzO, elbowRx: elbowRxO,
      weaponRx: weaponRxO
    });

    // --- flail head sways while idle and whips around during a swing
    if (this.flailHead) {
      const busy = this.attack ? Math.sin(clamp(this.attack.time / this.attack.duration) * Math.PI) : 0;
      this.flailHead.rotation.x = Math.sin(this.idleTime * 2.2) * 0.12 - busy * 0.5;
      this.flailHead.rotation.y = Math.sin(this.idleTime * 1.3 + 0.5) * 0.1 + busy * 0.55;
      this.flailHead.rotation.z = Math.cos(this.idleTime * 1.7) * 0.08;
    }

    // --- head: look at the target, scan idly, or loll while stunned
    let wantYaw;
    let wantPitch;
    if (stun > 0.02) {
      wantYaw = Math.sin(this.stunTime * 2.6) * 0.42;
      wantPitch = -0.3 + Math.sin(this.stunTime * 1.9) * 0.08;
    } else if (lookYaw != null && alive) {
      wantYaw = clamp(shortestAngle(lookYaw - this.root.rotation.y), -0.72, 0.72);
      wantPitch = clamp(lookPitch, -0.48, 0.48);
    } else {
      wantYaw = idleScan * 0.27 * (1 - b * 0.7);
      wantPitch = 0.015 * Math.sin(this.idleTime * 1.05 + this.idleOffset * 1.7) - 0.02 * b;
    }
    wantYaw -= torsoYaw * 0.85;
    this.headYaw += (wantYaw - this.headYaw) * (1 - Math.exp(-9 * step));
    this.headPitch += (wantPitch - this.headPitch) * (1 - Math.exp(-8 * step));
    const headRoll = flinch * this.hitSide * 0.2 + stun * Math.sin(this.stunTime * 2.3) * 0.22;
    this.head.rotation.set(
      -this.headPitch + 0.02 * Math.sin(this.phase * 2) * b * (1 - 0.5 * strafeAmount) - flinch * 0.16 + stun * 0.12,
      this.headYaw,
      headRoll
    );

    // --- bow string and cape
    if (this.bowString) {
      const pos = this.bowString.geometry.attributes.position;
      pos.setXYZ(0, 0, 0.33, 0);
      pos.setXYZ(1, 0, 0, -0.02 - this.stringDraw * 0.19);
      pos.setXYZ(2, 0, -0.33, 0);
      pos.needsUpdate = true;
      this.bowString.geometry.computeBoundingSphere();
    }
    if (this.cape) {
      this.cape.rotation.x = 0.1 + b * 0.2 + run * b * 0.3 + back * b * 0.12
        + Math.sin(this.phase * 2 + 0.6) * 0.045 * b * (1 + run) + 0.02 * Math.sin(this.idleTime * 1.3);
      this.cape.rotation.z = s * 0.035 * b + strafeDir * 0.08 * strafeAmount;
    }

    // --- weapon drop: detach on death, pick back up while rising
    if (dead && !this.wasDead) this._dropWeapon();
    this.wasDead = dead;
    if (!dead && this.drop && this.deadBlend < 0.42) this._restoreWeapon();
    if (this.drop && this.drop.t < 1.2) {
      const d = this.drop;
      d.t += step;
      const p = clamp(d.t / d.duration, 0, 1);
      const ease = easeOutCubic(p);
      this.weapon.position.lerpVectors(d.fromPos, d.toPos, ease);
      this.weapon.position.y += Math.sin(p * Math.PI) * 0.1;
      this.weapon.quaternion.slerpQuaternions(d.fromQuat, d.toQuat, ease);
      // Small settle bounce after landing.
      if (p >= 1 && d.t < d.duration + 0.22) {
        const bounce = Math.sin(((d.t - d.duration) / 0.22) * Math.PI) * 0.035;
        this.weapon.position.y = d.toPos.y + bounce;
      }
    }

    // --- death falls, revival get-up, and recovery
    const deadTarget = dead ? 1 : 0;
    const rate = dead ? 4.4 : 2.9;
    this.deadBlend += (deadTarget - this.deadBlend) * (1 - Math.exp(-rate * step));
    if (!dead && this.deadBlend < 0.001) this.deadBlend = 0;

    this.visual.rotation.set(0, 0, 0);
    this.visual.position.set(0, 0, 0);
    const rising = !dead && this.deadBlend > 0.0001;
    const fall = rising ? easeInOutCubic(clamp(this.deadBlend, 0, 1)) : easeOutCubic(clamp(this.deadBlend, 0, 1));
    if (fall > 0.0001) {
      const style = this.deathStyle;
      const side = this.fallSide >= 0 ? 1 : -1;
      const buckle = Math.sin(clamp(fall * 1.6, 0, 1) * Math.PI);
      const settle = Math.sin(clamp((fall - 0.72) / 0.28, 0, 1) * Math.PI);

      if (style === 'forward') {
        this.visual.rotation.x = fall * 1.44;
        this.visual.rotation.z = fall * this.fallSide * 0.6;
        this.visual.position.y = fall * 0.11 + settle * 0.03 - buckle * 0.04;
      } else if (style === 'side') {
        this.visual.rotation.x = -fall * 0.25;
        this.visual.rotation.z = -side * fall * 1.46;
        this.visual.position.x = side * fall * 0.2;
        this.visual.position.y = fall * 0.13 + settle * 0.03;
      } else {
        this.visual.rotation.x = -fall * 1.46;
        this.visual.rotation.z = fall * this.fallSide;
        this.visual.position.y = fall * 0.1 + settle * 0.035 - buckle * 0.03;
      }

      // Knees buckle first, then the limbs relax into the fall.
      this.hips.position.y -= buckle * 0.1 + fall * 0.02;
      this.torso.rotation.x += buckle * 0.28 + (style === 'forward' ? -fall * 0.12 : fall * 0.08);
      this.kneeL.rotation.x = lerp(this.kneeL.rotation.x, 0.3 + (style === 'side' ? 0.5 : 0), fall);
      this.kneeR.rotation.x = lerp(this.kneeR.rotation.x, 0.18 + (style === 'forward' ? 0.15 : 0), fall);
      this.legL.rotation.x = lerp(this.legL.rotation.x, style === 'forward' ? 0.12 : -0.08, fall);
      this.legR.rotation.x = lerp(this.legR.rotation.x, style === 'forward' ? -0.1 : 0.1, fall);
      this.legL.rotation.z = lerp(this.legL.rotation.z, style === 'side' ? 0.18 * side : -0.06, fall);
      this.legR.rotation.z = lerp(this.legR.rotation.z, style === 'side' ? -0.25 * side : 0.06, fall);

      if (style === 'forward') {
        this.armL.rotation.x -= fall * 0.55;
        this.armR.rotation.x -= fall * 0.42;
        this.armL.rotation.z -= fall * 0.25;
        this.armR.rotation.z += fall * 0.25;
        this.head.rotation.x -= fall * 0.22;
      } else if (style === 'side') {
        this.armL.rotation.x -= fall * 0.2;
        this.armL.rotation.z -= fall * 0.35 * side;
        this.armR.rotation.x += fall * 0.15;
        this.armR.rotation.z += fall * 0.95 * side;
        this.head.rotation.z += fall * 0.25 * side;
      } else {
        this.armL.rotation.x -= fall * 0.22;
        this.armL.rotation.z -= fall * 0.55;
        this.armR.rotation.x -= fall * 0.18;
        this.armR.rotation.z += fall * 0.6;
        this.head.rotation.x -= fall * 0.2;
      }

      // Get-up recovery: roll to hands and knees, push up, then straighten.
      if (rising) {
        const push = Math.sin(Math.min(1, fall * 1.25) * Math.PI);
        this.hips.position.y -= push * 0.08;
        this.torso.rotation.x += push * 0.42;
        this.kneeL.rotation.x += push * 0.85;
        this.kneeR.rotation.x += push * 0.55;
        this.armL.rotation.x -= push * 0.55;
        this.armR.rotation.x -= push * 0.45;
        this.elbowL.rotation.x -= push * 0.3;
        this.elbowR.rotation.x -= push * 0.25;
        this.head.rotation.x -= push * 0.15;
      }
    }

    // --- stun stars orbiting above the head
    if (this.stars) {
      const show = stun > 0.02 && alive;
      this.stars.visible = show;
      if (show) {
        this.stars.scale.setScalar(0.45 + 0.75 * stun);
        const orbit = this.stunTime * 4.2;
        for (let i = 0; i < this.stars.children.length; i++) {
          const star = this.stars.children[i];
          const a = orbit + (i * TAU) / 3;
          star.position.set(Math.cos(a) * 0.24, 1.56 + Math.sin(a * 2 + i) * 0.035, Math.sin(a) * 0.24);
          star.rotation.set(0.2, a * 1.4, 0.35);
        }
      }
    }
  }

  /** World-space head height (for labels and aiming). */
  headTopWorld(target = new THREE.Vector3()) {
    return this.head.getWorldPosition(target).add(new THREE.Vector3(0, 0.36 * this.visual.scale.y, 0));
  }

  dispose() {
    const geometries = new Set();
    const materials = new Set();
    this.root.traverse((object) => {
      if (object.isMesh || object.isLine) {
        if (object.geometry) geometries.add(object.geometry);
        if (object.material) materials.add(object.material);
      }
    });
    for (const geometry of geometries) geometry.dispose();
    for (const material of materials) material.dispose();
    this.root.removeFromParent();
  }
}

// ------------------------------------------------------------- straw dummy

/**
 * A straw practice dummy for the Armory. It is a wooden post with a burlap
 * sack body and head, a crossbar with straw hands, a red painted target on
 * the chest, and a straw skirt. It takes hits (damped flinch and wobble),
 * shows stun (drooping head, shaking body and orbiting gold stars) and falls
 * flat when dead, then stands back up on reset.
 */
export class StrawDummyRig {
  constructor() {
    this.root = new THREE.Group();
    this.root.name = 'StrawDummy';
    this.visual = new THREE.Group();
    this.root.add(this.visual);

    const mats = {
      wood: standard('#7a5230', { roughness: 0.85 }),
      woodDark: standard('#573921', { roughness: 0.9 }),
      burlap: standard('#c9a970', { roughness: 0.96 }),
      burlapDark: standard('#b08f5a', { roughness: 0.96 }),
      straw: standard('#e8c76c', { roughness: 0.92 }),
      strawDark: standard('#c59d47', { roughness: 0.94 }),
      rope: standard('#8a6a3f', { roughness: 0.95 }),
      paint: standard('#a8422e', { roughness: 0.8 }),
      cream: standard('#f1e2bd', { roughness: 0.86 }),
      ink: standard('#2a2018', { roughness: 0.7 })
    };
    this.materials = mats;

    // Crossed plank feet and the post that carries everything.
    addMesh(this.visual, box(0.66, 0.09, 0.14, 0.03), mats.woodDark, 0, 0.045, 0);
    addMesh(this.visual, box(0.14, 0.09, 0.6, 0.03), mats.woodDark, 0, 0.045, 0);
    addMesh(this.visual, new THREE.CylinderGeometry(0.055, 0.072, 1.45, 8), mats.wood, 0, 0.78, 0);

    // The body wobbles around a waist pivot above the post.
    this.body = new THREE.Group();
    this.body.position.y = 0.62;
    this.visual.add(this.body);

    // Torso: a stuffed burlap sack.
    addMesh(this.body, capsule(0.22, 0.34, 14), mats.burlap, 0, 0.38, 0, { sx: 1.14, sy: 1, sz: 0.78 });
    // A patch on one side for a mended look.
    addMesh(this.body, box(0.14, 0.13, 0.03, 0.02), mats.burlapDark, -0.13, 0.24, 0.155, { rz: 0.2, rx: -0.08 });
    addMesh(this.body, box(0.15, 0.016, 0.03, 0.008), mats.rope, -0.13, 0.24, 0.165, { rz: 0.2 });

    // Painted target on the chest: outer ring, cream ring, red bullseye.
    addMesh(this.body, new THREE.TorusGeometry(0.105, 0.022, 8, 24), mats.paint, 0, 0.43, 0.18, { shadow: false });
    addMesh(this.body, new THREE.CylinderGeometry(0.072, 0.072, 0.014, 20), mats.cream, 0, 0.43, 0.172, { rx: Math.PI / 2, shadow: false });
    addMesh(this.body, new THREE.CylinderGeometry(0.034, 0.034, 0.018, 16), mats.paint, 0, 0.43, 0.176, { rx: Math.PI / 2, shadow: false });

    // Straw skirt poking out below the sack and a rope belt over it.
    for (let i = 0; i < 9; i++) {
      const a = (i / 9) * TAU;
      const tuft = addMesh(this.body, new THREE.ConeGeometry(0.052, 0.24, 5), i % 2 ? mats.straw : mats.strawDark,
        Math.cos(a) * 0.2, 0.02, Math.sin(a) * 0.155, { rx: Math.PI + 0.22 * Math.cos(a), rz: 0.22 * Math.sin(a) });
      tuft.castShadow = true;
    }
    addMesh(this.body, new THREE.TorusGeometry(0.252, 0.026, 8, 26), mats.rope, 0, 0.13, 0, { rx: Math.PI / 2, sx: 1.02, sy: 1, sz: 0.76 });
    // Rope lashing where the post meets the sack.
    addMesh(this.body, new THREE.TorusGeometry(0.13, 0.03, 8, 20), mats.rope, 0, -0.01, 0, { rx: Math.PI / 2, sz: 0.82 });

    // Crossbar arms on the shoulders with rope wraps and straw hands.
    const armY = 0.68;
    addMesh(this.body, new THREE.CylinderGeometry(0.042, 0.042, 1.18, 8), mats.wood, 0, armY, 0, { rz: Math.PI / 2 });
    for (const side of [-1, 1]) {
      addMesh(this.body, new THREE.TorusGeometry(0.052, 0.019, 7, 16), mats.rope, side * 0.31, armY, 0, { ry: Math.PI / 2 });
      addMesh(this.body, new THREE.ConeGeometry(0.062, 0.22, 6), mats.straw, side * 0.63, armY + 0.01, 0, { rz: side * -1.85 });
      addMesh(this.body, new THREE.ConeGeometry(0.05, 0.17, 6), mats.strawDark, side * 0.6, armY - 0.045, 0.02, { rz: side * -2.25, rx: 0.3 });
      addMesh(this.body, new THREE.ConeGeometry(0.046, 0.15, 6), mats.straw, side * 0.6, armY + 0.05, -0.02, { rz: side * -1.45, rx: -0.25 });
    }

    // Head: a smaller stuffed sack with a stitched face and a straw topknot.
    this.head = new THREE.Group();
    this.head.position.set(0, 0.94, 0);
    this.body.add(this.head);
    addMesh(this.head, new THREE.SphereGeometry(0.2, 20, 16), mats.burlap, 0, 0.06, 0, { sx: 1, sy: 1.06, sz: 0.94 });
    addMesh(this.head, new THREE.TorusGeometry(0.115, 0.03, 8, 20), mats.rope, 0, -0.1, 0, { rx: Math.PI / 2, sz: 0.9 });
    // Cross-stitched eyes.
    for (const side of [-1, 1]) {
      addMesh(this.head, box(0.062, 0.016, 0.012, 0.005), mats.ink, side * 0.072, 0.085, 0.184, { rz: side * 0.72, shadow: false });
      addMesh(this.head, box(0.062, 0.016, 0.012, 0.005), mats.ink, side * 0.072, 0.085, 0.184, { rz: -side * 0.72, shadow: false });
    }
    // Stitched mouth.
    addMesh(this.head, box(0.115, 0.018, 0.012, 0.005), mats.ink, 0, -0.035, 0.188, { shadow: false });
    addMesh(this.head, box(0.016, 0.05, 0.012, 0.005), mats.ink, -0.035, -0.035, 0.19, { shadow: false });
    addMesh(this.head, box(0.016, 0.05, 0.012, 0.005), mats.ink, 0.035, -0.035, 0.19, { shadow: false });
    // Straw hair tuft tied with rope.
    addMesh(this.head, new THREE.TorusGeometry(0.07, 0.022, 7, 18), mats.rope, 0, 0.225, 0, { rx: Math.PI / 2 });
    const tuftAngles = [[0, -0.15], [0.5, 0.35], [-0.55, 0.3], [0.25, 0.55], [-0.3, -0.5]];
    tuftAngles.forEach(([tx, tz], i) => {
      addMesh(this.head, new THREE.ConeGeometry(0.042, 0.17 + (i % 2) * 0.04, 5), i % 2 ? mats.strawDark : mats.straw, tx * 0.12, 0.33, tz * 0.1, { rz: tx, rx: -tz });
    });

    // Three gold stars circle the head while the dummy is stunned.
    this.stars = new THREE.Group();
    this.stars.visible = false;
    this.visual.add(this.stars);
    const starGeo = new THREE.OctahedronGeometry(0.058, 0);
    const starMat = new THREE.MeshBasicMaterial({ color: '#ffe27a' });
    for (let i = 0; i < 3; i++) {
      const star = new THREE.Mesh(starGeo, starMat);
      star.scale.set(1, 1.25, 0.55);
      star.castShadow = false;
      this.stars.add(star);
    }
    this.starGeometry = starGeo;
    this.starMaterial = starMat;

    this.idleTime = 0;
    this.idleOffset = 0.7;
    this.stunTime = 0;
    this.stunBlend = 0;
    this.hitKick = 0;
    this.hitTime = 0;
    this.hitSide = 1;
    this.deadBlend = 0;
  }

  setPosition(x, y, z) {
    this.root.position.set(x, y, z);
  }

  setYaw(yaw) {
    this.root.rotation.y = yaw;
  }

  /** Take a hit: a backward jolt and a damped wobble. */
  playHit(strength = 1, side = 1) {
    this.hitKick = Math.min(1.9, 0.85 + 0.62 * strength);
    this.hitTime = 0;
    this.hitSide = side >= 0 ? 1 : -1;
  }

  /** Stand the dummy back up, upright with a clear head. */
  reset() {
    this.idleTime = 0;
    this.stunTime = 0;
    this.stunBlend = 0;
    this.hitKick = 0;
    this.hitTime = 0;
    this.hitSide = 1;
    this.deadBlend = 0;
    if (this.stars) this.stars.visible = false;
    this.visual.rotation.set(0, 0, 0);
    this.visual.position.set(0, 0, 0);
    this.body.rotation.set(0, 0, 0);
    this.head.rotation.set(0, 0, 0);
  }

  update(dt, motion = {}) {
    const step = clamp(dt, 0, 0.05);
    const dead = !!motion.dead;
    const stunned = !!motion.stunned && !dead;
    this.idleTime += step;

    // Stun blend in fast, recover slowly.
    const stunTarget = stunned ? 1 : 0;
    this.stunBlend += (stunTarget - this.stunBlend) * (1 - Math.exp(-(stunTarget > this.stunBlend ? 13 : 2.7) * step));
    if (this.stunBlend < 0.001) this.stunBlend = 0;
    const stun = this.stunBlend;
    if (stunned) this.stunTime += step;

    // Hit flinch: a damped spring around the waist.
    this.hitTime += step;
    this.hitKick *= Math.exp(-4.6 * step);
    if (this.hitKick < 0.002) this.hitKick = 0;
    const kick = this.hitKick * Math.cos(this.hitTime * 13.5);

    // Death: topple backward over the base, then rise back up on reset.
    const deadTarget = dead ? 1 : 0;
    this.deadBlend += (deadTarget - this.deadBlend) * (1 - Math.exp(-(dead ? 5.4 : 3.4) * step));
    if (!dead && this.deadBlend < 0.001) this.deadBlend = 0;
    const fallBlend = clamp(this.deadBlend, 0, 1);
    const fall = dead ? easeOutCubic(fallBlend) : easeInOutCubic(fallBlend);
    const settle = Math.sin(clamp((fall - 0.72) / 0.28, 0, 1) * Math.PI);

    // Body wobble: idle sway, hit kick, then stunned shiver.
    const sway = Math.sin(this.idleTime * 1.25 + this.idleOffset) * 0.014;
    this.body.rotation.x = -kick * 0.3 - 0.05 * stun + Math.sin(this.stunTime * 6.4) * 0.035 * stun + Math.sin(this.idleTime * 0.9) * 0.008;
    this.body.rotation.z = sway + this.hitSide * kick * 0.085 + Math.sin(this.stunTime * 8.6) * 0.1 * stun + 0.06 * fall;
    this.head.rotation.x = -0.28 * stun - kick * 0.22 + 0.05 * Math.sin(this.stunTime * 5.6) * stun;
    this.head.rotation.z = Math.sin(this.stunTime * 7.3 + 0.8) * 0.16 * stun + this.hitSide * kick * 0.1;

    // Whole-dummy topple, pivoting on the base.
    this.visual.rotation.set(0, 0, 0);
    this.visual.position.set(0, 0, 0);
    if (fall > 0.0001) {
      this.visual.rotation.x = -fall * 1.47;
      this.visual.rotation.z = this.hitSide * fall * 0.13;
      this.visual.position.y = fall * 0.12 + settle * 0.035;
      this.body.rotation.x += fall * 0.05;
    }

    // Stun stars orbiting above the head.
    if (this.stars) {
      const show = stun > 0.02 && !dead;
      this.stars.visible = show;
      if (show) {
        this.stars.scale.setScalar(0.5 + 0.7 * stun);
        const orbit = this.stunTime * 4.2;
        for (let i = 0; i < this.stars.children.length; i++) {
          const star = this.stars.children[i];
          const a = orbit + (i * TAU) / 3;
          star.position.set(Math.cos(a) * 0.27, 2.12 + Math.sin(a * 2 + i) * 0.035, Math.sin(a) * 0.27);
          star.rotation.set(0.2, a * 1.4, 0.35);
        }
      }
    }
  }

  dispose() {
    const geometries = new Set();
    const materials = new Set();
    this.root.traverse((object) => {
      if (object.isMesh) {
        if (object.geometry) geometries.add(object.geometry);
        if (object.material) materials.add(object.material);
      }
    });
    for (const geometry of geometries) geometry.dispose();
    for (const material of materials) material.dispose();
    this.root.removeFromParent();
  }
}

// ------------------------------------------------------------------- easing

function easeOutCubic(t) {
  const x = clamp(t);
  return 1 - (1 - x) ** 3;
}

function easeInOutCubic(t) {
  const x = clamp(t);
  return x < 0.5 ? 4 * x * x * x : 1 - ((-2 * x + 2) ** 3) / 2;
}

function clamp(value, min = 0, max = 1) {
  return value < min ? min : value > max ? max : value;
}

function lerp(a, b, t) {
  return a + (b - a) * t;
}

function shortestAngle(angle) {
  let a = (angle + Math.PI) % TAU;
  if (a < 0) a += TAU;
  return a - Math.PI;
}
