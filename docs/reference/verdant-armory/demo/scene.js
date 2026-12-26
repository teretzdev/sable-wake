// Tiny village diorama for the Three.js showcase. Everything here is built
// from primitive geometry at load time: a floating grass island, three
// half-timbered cottages, raider tents, paths, a pond, trees, rocks, flowers,
// campfires, banners and drifting dust.

import * as THREE from 'three';
import { RoundedBoxGeometry } from 'three/addons/geometries/RoundedBoxGeometry.js';
import { ARENA, BLOCKS, CAMPFIRES } from './scenario.js';

const TAU = Math.PI * 2;

function standard(color, options = {}) {
  const { roughness = 0.86, metalness = 0, emissive = null, emissiveIntensity = 0, transparent = false, opacity = 1, side = THREE.FrontSide, flatShading = false } = options;
  const mat = new THREE.MeshStandardMaterial({
    color, roughness, metalness, transparent, opacity, side, flatShading, depthWrite: !transparent
  });
  if (emissive) {
    mat.emissive.set(emissive);
    mat.emissiveIntensity = emissiveIntensity;
  }
  return mat;
}

function add(parent, geometry, material, x = 0, y = 0, z = 0, options = {}) {
  const {
    rx = 0, ry = 0, rz = 0, sx = 1, sy = 1, sz = 1,
    cast = true, receive = true, name = ''
  } = options;
  const mesh = new THREE.Mesh(geometry, material);
  mesh.position.set(x, y, z);
  mesh.rotation.set(rx, ry, rz);
  mesh.scale.set(sx, sy, sz);
  mesh.castShadow = cast;
  mesh.receiveShadow = receive;
  if (name) mesh.name = name;
  parent.add(mesh);
  return mesh;
}

const rbox = (w, h, d, radius = 0.06, segments = 3) =>
  new RoundedBoxGeometry(w, h, d, segments, Math.min(radius, w * 0.48, h * 0.48, d * 0.48));

function triangleGeometry(points) {
  const geometry = new THREE.BufferGeometry();
  geometry.setAttribute('position', new THREE.Float32BufferAttribute(points.flat(), 3));
  geometry.setIndex([0, 1, 2]);
  geometry.computeVertexNormals();
  return geometry;
}

function tubeBetween(parent, a, b, radius, material, segments = 6) {
  const start = new THREE.Vector3(...a);
  const end = new THREE.Vector3(...b);
  const delta = end.clone().sub(start);
  const geometry = new THREE.CylinderGeometry(radius, radius, delta.length(), segments);
  const mesh = new THREE.Mesh(geometry, material);
  mesh.position.copy(start).add(end).multiplyScalar(0.5);
  mesh.quaternion.setFromUnitVectors(new THREE.Vector3(0, 1, 0), delta.clone().normalize());
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}

function makeSoftDiscTexture() {
  const canvas = document.createElement('canvas');
  canvas.width = 128;
  canvas.height = 128;
  const ctx = canvas.getContext('2d');
  const gradient = ctx.createRadialGradient(64, 64, 4, 64, 64, 62);
  gradient.addColorStop(0, 'rgba(255,255,255,0.95)');
  gradient.addColorStop(0.55, 'rgba(255,255,255,0.5)');
  gradient.addColorStop(1, 'rgba(255,255,255,0)');
  ctx.fillStyle = gradient;
  ctx.fillRect(0, 0, 128, 128);
  const texture = new THREE.CanvasTexture(canvas);
  texture.colorSpace = THREE.SRGBColorSpace;
  return texture;
}

function deterministic(seed) {
  let state = seed >>> 0;
  return () => {
    state = (state + 0x6d2b79f5) | 0;
    let t = Math.imul(state ^ (state >>> 15), 1 | state);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

export function buildEnvironment(scene) {
  const root = new THREE.Group();
  root.name = 'TinyVillageDiorama';
  scene.add(root);

  scene.background = new THREE.Color('#07120f');
  scene.fog = new THREE.Fog('#07120f', 42, 78);

  const rand = deterministic(7719);
  const blobTex = makeSoftDiscTexture();

  const M = {
    table: standard('#07110e', { roughness: 0.96 }),
    earth: standard('#3c2c22', { roughness: 0.96 }),
    earthDark: standard('#2a201a', { roughness: 1 }),
    grass: standard('#5f7d51', { roughness: 0.96 }),
    path: standard('#b9996c', { roughness: 0.94 }),
    plaza: standard('#b29266', { roughness: 0.93 }),
    campDirt: standard('#755844', { roughness: 0.97 }),
    stone: standard('#8e8c84', { roughness: 0.9 }),
    stoneDark: standard('#6e6e68', { roughness: 0.92 }),
    plaster: standard('#ead9b8', { roughness: 0.9 }),
    timber: standard('#61412c', { roughness: 0.88 }),
    timberDark: standard('#49301f', { roughness: 0.9 }),
    door: standard('#7c4d2d', { roughness: 0.84 }),
    doorDark: standard('#4d2f1c', { roughness: 0.88 }),
    glass: standard('#ffd489', { roughness: 0.35, emissive: '#ffb25a', emissiveIntensity: 1.65 }),
    roofA: standard('#ad563f', { roughness: 0.88 }),
    roofB: standard('#8a6542', { roughness: 0.9 }),
    roofC: standard('#66794c', { roughness: 0.9 }),
    ridge: standard('#5a3c2b', { roughness: 0.9 }),
    canvasA: standard('#8f4a3b', { roughness: 0.95, side: THREE.DoubleSide }),
    canvasB: standard('#7a4236', { roughness: 0.95, side: THREE.DoubleSide }),
    canvasDark: standard('#2c1d19', { roughness: 0.96, side: THREE.DoubleSide }),
    raiderAccent: standard('#f2965c', { roughness: 0.7, emissive: '#f07f56', emissiveIntensity: 0.25 }),
    villageAccent: standard('#5bd8b5', { roughness: 0.7, emissive: '#57d6b3', emissiveIntensity: 0.25 }),
    villageCloth: standard('#3d8b85', { roughness: 0.92, side: THREE.DoubleSide }),
    raiderCloth: standard('#8d4033', { roughness: 0.92, side: THREE.DoubleSide }),
    trunk: standard('#6a4831', { roughness: 0.95 }),
    trunkDark: standard('#523725', { roughness: 0.95 }),
    pineA: standard('#356247', { roughness: 0.96, flatShading: true }),
    pineB: standard('#447454', { roughness: 0.96, flatShading: true }),
    pineC: standard('#547f58', { roughness: 0.96, flatShading: true }),
    leafyA: standard('#5d8554', { roughness: 0.95, flatShading: true }),
    leafyB: standard('#73955b', { roughness: 0.95, flatShading: true }),
    leafyC: standard('#4d7550', { roughness: 0.95, flatShading: true }),
    rock: standard('#7e837b', { roughness: 0.94, flatShading: true }),
    rockWarm: standard('#938b7d', { roughness: 0.94, flatShading: true }),
    water: standard('#3f8c8e', { roughness: 0.22, metalness: 0.15, emissive: '#16494c', emissiveIntensity: 0.35 }),
    waterEdge: standard('#7d8a76', { roughness: 0.95 }),
    flameOuter: standard('#ff7a2f', { roughness: 0.5, emissive: '#ff6a1c', emissiveIntensity: 2.4 }),
    flameInner: standard('#ffd66b', { roughness: 0.4, emissive: '#ffc94e', emissiveIntensity: 3.2 }),
    ember: standard('#3d2b24', { roughness: 0.95 }),
    petalA: standard('#f4d28a', { roughness: 0.8 }),
    petalB: standard('#e9a3a0', { roughness: 0.8 }),
    petalC: standard('#d7e3f2', { roughness: 0.8 }),
    stem: standard('#4f7a43', { roughness: 0.9 }),
    bannerPole: standard('#5a3d2a', { roughness: 0.9 })
  };

  // ---------------------------------------------------------------- table + island
  add(root, new THREE.CircleGeometry(46, 64), M.table, 0, -1.27, 0, { rx: -Math.PI / 2, cast: false, name: 'DarkTable' });

  add(root, rbox(ARENA.width + 0.9, 0.86, ARENA.depth + 0.9, 0.55, 5), M.earth, 0, -0.85, 0, { name: 'EarthSlab' });
  add(root, rbox(ARENA.width, 0.62, ARENA.depth, 0.5, 5), M.grass, 0, -0.31, 0, { name: 'GrassTop' });

  // Soft colour patches so the meadow is not one flat green.
  const patches = [
    [4.2, -6.2, 3.4, '#6f8d5d'], [6.0, 6.6, 3.6, '#557549'], [-2.4, 6.8, 2.8, '#6c895b'],
    [-8.2, 6.8, 2.8, '#57784d'], [4.6, 1.2, 3.2, '#68865a'], [-7.4, -1.4, 2.2, '#678559'],
    [11.2, -2.0, 2.6, '#58774d'], [0.6, -2.8, 2.4, '#66845a'], [-1.6, 2.2, 2.0, '#5f7f52']
  ];
  for (const [x, z, radius, color] of patches) {
    const mat = standard(color, { roughness: 1, transparent: true, opacity: 0.46 });
    mat.alphaMap = blobTex;
    mat.transparent = true;
    mat.depthWrite = false;
    add(root, new THREE.CircleGeometry(radius, 28), mat, x, 0.008, z, { rx: -Math.PI / 2, cast: false, receive: true });
  }

  // Dirt path from the village square through the meadow to the raider camp.
  // Soft elliptical blobs overlap so the trail blends into the grass.
  const pathMaterial = M.path.clone();
  pathMaterial.transparent = true;
  pathMaterial.opacity = 0.94;
  pathMaterial.alphaMap = blobTex;
  pathMaterial.depthWrite = false;
  const pathPoints = [
    [-4.2, 0.35, 4.9, 3.4, 0.08], [-2.0, 0.55, 4.6, 3.0, 0.16], [0.3, 0.25, 4.5, 2.8, -0.08],
    [2.6, -0.05, 4.5, 2.8, 0.1], [4.9, 0.12, 4.4, 2.9, -0.06], [7.1, 0.2, 4.2, 3.0, 0.04]
  ];
  for (const [x, z, w, d, angle] of pathPoints) {
    add(root, new THREE.PlaneGeometry(w, d), pathMaterial, x, 0.022, z, { rx: -Math.PI / 2, rz: angle, cast: false, receive: true, name: 'PathSeg' });
  }
  add(root, new THREE.CircleGeometry(2.55, 36), M.plaza, -4.7, 0.013, 0.35, { rx: -Math.PI / 2, cast: false });
  add(root, new THREE.TorusGeometry(2.55, 0.045, 6, 40), M.plaza, -4.7, 0.02, 0.35, { rx: Math.PI / 2, cast: false });
  add(root, new THREE.CircleGeometry(2.1, 32), M.campDirt, 8.7, 0.013, 0.1, { rx: -Math.PI / 2, cast: false });

  // Little pond in the north-west corner.
  add(root, new THREE.CircleGeometry(1.52, 28), M.waterEdge, -12.0, 0.016, 6.9, { rx: -Math.PI / 2, cast: false });
  add(root, new THREE.CircleGeometry(1.34, 28), M.water, -12.0, 0.024, 6.9, { rx: -Math.PI / 2, cast: false });
  for (let i = 0; i < 9; i++) {
    const angle = (i / 9) * TAU;
    add(root, new THREE.DodecahedronGeometry(0.13 + rand() * 0.08, 0), i % 2 ? M.rock : M.rockWarm,
      -12.0 + Math.cos(angle) * 1.48, 0.08, 6.9 + Math.sin(angle) * 1.48, { ry: rand() * TAU, cast: false });
  }
  for (let i = 0; i < 3; i++) {
    add(root, new THREE.CylinderGeometry(0.16, 0.16, 0.025, 14), M.pineC, -12.0 - 0.35 + i * 0.36, 0.038, 6.9 + (i - 1) * 0.28, { rx: -Math.PI / 2, cast: false });
  }

  // ------------------------------------------------------------------- cottages
  const roofMaterials = { 0: M.roofA, 1: M.roofB, 2: M.roofC };
  const wallMaterials = {
    '#ead9b8': M.plaster,
    '#e5d2ae': standard('#e5d2ae', { roughness: 0.9 }),
    '#f0e3c8': standard('#f0e3c8', { roughness: 0.9 })
  };
  const houseGroup = new THREE.Group();
  houseGroup.name = 'Cottages';
  root.add(houseGroup);

  for (const block of BLOCKS) {
    if (block.kind !== 'house') continue;
    const g = new THREE.Group();
    g.position.set(block.x, 0, block.z);
    g.name = block.id;
    houseGroup.add(g);

    const w = block.w;
    const d = block.d;
    const wallH = 1.95;
    const frameH = 0.22;
    const roofH = 1.12;
    const wallMat = wallMaterials[block.wall] ?? M.plaster;
    const roofMat = roofMaterials[block.variant] ?? M.roofA;

    // Stone footing and plastered wall.
    add(g, rbox(w + 0.14, frameH, d + 0.14, 0.07, 2), M.stone, 0, frameH / 2, 0);
    add(g, rbox(w, wallH - frameH, d, 0.08, 3), wallMat, 0, frameH + (wallH - frameH) / 2, 0);

    // Front half-timber frame (front = +Z).
    const fz = d / 2 + 0.035;
    for (const side of [-1, 1]) {
      add(g, rbox(0.13, wallH - frameH + 0.04, 0.11, 0.03, 2), M.timber, side * (w / 2 - 0.075), frameH + (wallH - frameH) / 2, fz);
      add(g, rbox(0.11, wallH - frameH + 0.03, 0.1, 0.03, 2), M.timber, side * (w / 2 - 0.06), frameH + (wallH - frameH) / 2, -fz);
      add(g, rbox(0.1, wallH - frameH + 0.03, 0.12, 0.03, 2), M.timber, side * (w / 2 + 0.012), frameH + (wallH - frameH) / 2, 0);
    }
    add(g, rbox(w + 0.1, 0.13, 0.12, 0.035, 2), M.timber, 0, wallH - 0.07, fz);
    add(g, rbox(w + 0.1, 0.11, 0.12, 0.035, 2), M.timber, 0, 1.64, fz);
    add(g, rbox(w + 0.1, 0.13, 0.12, 0.035, 2), M.timber, 0, wallH - 0.07, -fz);
    add(g, rbox(w + 0.03, 0.1, 0.11, 0.03, 2), M.timber, 0, 1.64, -fz);
    // Corner-to-beam braces on the front, drawn as slim diagonal slats.
    for (const side of [-1, 1]) {
      add(g, rbox(0.09, 0.52, 0.08, 0.025, 2), M.timber, side * (w / 2 - 0.33), 1.75, fz + 0.012, { rz: side * 0.95 });
    }

    // Door and a little stone step.
    const doorX = block.variant === 1 ? -w * 0.15 : w * 0.18;
    const doorH = 1.34;
    add(g, rbox(0.72, doorH + 0.1, 0.1, 0.04, 2), M.timberDark, doorX, frameH + doorH / 2 + 0.04, fz + 0.012);
    add(g, rbox(0.58, doorH, 0.08, 0.045, 3), M.door, doorX, frameH + doorH / 2, fz + 0.05);
    add(g, rbox(0.46, 0.045, 0.03, 0.012, 2), M.timberDark, doorX, frameH + doorH * 0.73, fz + 0.095);
    add(g, rbox(0.46, 0.045, 0.03, 0.012, 2), M.timberDark, doorX, frameH + doorH * 0.3, fz + 0.095);
    add(g, new THREE.SphereGeometry(0.035, 10, 8), M.gold ?? M.stoneDark, doorX + 0.16, frameH + doorH * 0.5, fz + 0.105);
    add(g, rbox(0.82, 0.09, 0.36, 0.04, 2), M.stoneDark, doorX, 0.045, d / 2 + 0.23);

    // Warm window with a cross frame, sill and a tiny flower box.
    const winX = -doorX * 0.94;
    const winY = 1.2;
    const winSize = 0.47;
    add(g, rbox(winSize + 0.12, winSize + 0.12, 0.08, 0.035, 2), M.timberDark, winX, winY, fz + 0.022);
    add(g, rbox(winSize, winSize, 0.06, 0.025, 2), M.glass, winX, winY, fz + 0.05, { cast: false });
    add(g, rbox(0.035, winSize, 0.035, 0.01, 1), M.timberDark, winX, winY, fz + 0.088, { cast: false });
    add(g, rbox(winSize, 0.035, 0.035, 0.01, 1), M.timberDark, winX, winY, fz + 0.088, { cast: false });
    add(g, rbox(winSize + 0.22, 0.07, 0.2, 0.025, 2), M.timber, winX, winY - winSize / 2 - 0.1, fz + 0.05);
    add(g, rbox(winSize + 0.06, 0.1, 0.13, 0.04, 2), M.timberDark, winX, winY - winSize / 2 - 0.015, fz + 0.1);
    const flowerMats = [M.petalA, M.petalB, M.petalC];
    for (let i = 0; i < 4; i++) {
      const px = winX + (i - 1.5) * 0.13;
      add(g, new THREE.SphereGeometry(0.045, 8, 6), M.leafyB, px, winY - winSize / 2 + 0.045, fz + 0.13, { cast: false });
      add(g, new THREE.SphereGeometry(0.036, 8, 6), flowerMats[i % 3], px + (i % 2 ? 0.03 : -0.03), winY - winSize / 2 + 0.105, fz + 0.15, { cast: false });
    }
    // Side window facing the meadow.
    add(g, rbox(0.07, 0.52, 0.52, 0.03, 2), M.timberDark, w / 2 + 0.03, 1.24, 0.05);
    add(g, rbox(0.05, 0.4, 0.4, 0.02, 2), M.glass, w / 2 + 0.066, 1.24, 0.05, { cast: false });
    add(g, rbox(0.035, 0.4, 0.035, 0.01, 1), M.timberDark, w / 2 + 0.095, 1.24, 0.05, { cast: false });
    add(g, rbox(0.035, 0.035, 0.4, 0.01, 1), M.timberDark, w / 2 + 0.095, 1.24, 0.05, { cast: false });

    // Gable roof: two thick sloped slabs and a ridge beam.
    const overhang = 0.24;
    const halfSpan = d / 2 + overhang;
    const slopeLen = Math.sqrt(halfSpan * halfSpan + roofH * roofH);
    const slopeAngle = Math.atan2(roofH, halfSpan);
    add(g, rbox(w + 0.56, 0.15, slopeLen, 0.06, 3), roofMat, 0, wallH + roofH / 2, halfSpan / 2, { rx: slopeAngle });
    add(g, rbox(w + 0.56, 0.15, slopeLen, 0.06, 3), roofMat, 0, wallH + roofH / 2, -halfSpan / 2, { rx: -slopeAngle });
    add(g, rbox(w + 0.64, 0.14, 0.2, 0.05, 2), M.ridge, 0, wallH + roofH + 0.025, 0);

    // Gable triangles on both end walls.
    const gable = (x) => triangleGeometry([
      [x, wallH - 0.02, -d / 2],
      [x, wallH - 0.02, d / 2],
      [x, wallH + roofH * 0.956, 0]
    ]);
    const gableMat = wallMat.clone();
    gableMat.side = THREE.DoubleSide;
    add(g, gable(w / 2 + 0.002), gableMat, 0, 0, 0);
    add(g, gable(-w / 2 - 0.002), gableMat, 0, 0, 0);
    // Small round attic vent on each gable.
    for (const side of [-1, 1]) {
      add(g, new THREE.CylinderGeometry(0.12, 0.12, 0.05, 14), M.timberDark, side * (w / 2 + 0.03), wallH + roofH * 0.34, 0, { rz: Math.PI / 2 });
      add(g, new THREE.CylinderGeometry(0.075, 0.075, 0.056, 14), M.glass, side * (w / 2 + 0.042), wallH + roofH * 0.34, 0, { rz: Math.PI / 2, cast: false });
    }

    // Chimney.
    const chimneyX = block.variant === 1 ? -w * 0.25 : w * 0.26;
    add(g, rbox(0.36, 1.0, 0.38, 0.05, 2), M.stone, chimneyX, wallH + roofH * 0.72, -d * 0.13);
    add(g, rbox(0.44, 0.1, 0.46, 0.04, 2), M.stoneDark, chimneyX, wallH + roofH * 0.72 + 0.52, -d * 0.13);
  }

  // ------------------------------------------------------------------ raider tents
  const tentGroup = new THREE.Group();
  tentGroup.name = 'RaiderTents';
  root.add(tentGroup);

  for (const block of BLOCKS) {
    if (block.kind !== 'tent') continue;
    const g = new THREE.Group();
    g.position.set(block.x, 0, block.z);
    g.name = block.id;
    tentGroup.add(g);

    const w = block.w;
    const d = block.d;
    const h = 1.82;
    const half = w / 2 + 0.12;
    const slopeLen = Math.sqrt(half * half + h * h);
    const angle = Math.atan2(h, half);
    const canvasMat = block.variant === 0 ? M.canvasA : M.canvasB;

    // Two sloped canvas panels forming an A-frame.
    add(g, rbox(slopeLen, 0.075, d + 0.18, 0.035, 2), canvasMat, -half / 2, h / 2, 0, { rz: angle });
    add(g, rbox(slopeLen, 0.075, d + 0.18, 0.035, 2), canvasMat, half / 2, h / 2, 0, { rz: -angle });
    // Accent stripes along the lower edges.
    add(g, rbox(0.075, 0.055, d + 0.2, 0.025, 2), M.raiderAccent, -half + 0.05, 0.09, 0, { cast: false });
    add(g, rbox(0.075, 0.055, d + 0.2, 0.025, 2), M.raiderAccent, half - 0.05, 0.09, 0, { cast: false });

    // Dark entrance on the front, with two lighter door flaps.
    const fz = d / 2 + 0.095;
    add(g, triangleGeometry([[-half + 0.08, 0.02, fz], [half - 0.08, 0.02, fz], [0, h - 0.05, fz]]), M.canvasDark, 0, 0, 0);
    add(g, triangleGeometry([[-half + 0.1, 0.03, fz + 0.022], [-0.14, 0.03, fz + 0.022], [-0.02, h * 0.72, fz + 0.022]]), canvasMat, 0, 0, 0, { cast: false });
    add(g, triangleGeometry([[half - 0.1, 0.03, fz + 0.022], [0.16, 0.03, fz + 0.022], [0.04, h * 0.7, fz + 0.022]]), canvasMat, 0, 0, 0, { cast: false });

    // Ridge pole and uprights.
    add(g, new THREE.CylinderGeometry(0.05, 0.055, d + 0.5, 7), M.timber, 0, h + 0.04, 0, { rx: Math.PI / 2 });
    add(g, new THREE.CylinderGeometry(0.045, 0.055, h + 0.28, 7), M.timber, 0, (h + 0.28) / 2, fz + 0.075);
    add(g, new THREE.CylinderGeometry(0.045, 0.055, h + 0.22, 7), M.timber, 0, (h + 0.22) / 2, -fz - 0.07);

    // Guy ropes and pegs.
    for (const side of [-1, 1]) {
      tubeBetween(g, [0, h - 0.05, fz + 0.08], [side * (half + 0.5), 0.08, fz + 0.72], 0.016, M.timberDark, 5);
      add(g, new THREE.CylinderGeometry(0.035, 0.025, 0.24, 5), M.timber, side * (half + 0.5), 0.07, fz + 0.72, { rx: 0.4, rz: side * -0.35 });
    }

    // Pennant on the front pole.
    add(g, triangleGeometry([[0.02, h + 0.55, fz + 0.08], [0.02, h + 0.24, fz + 0.08], [0.48, h + 0.4, fz + 0.08]]), M.raiderCloth, 0, 0, 0, { cast: false });
    add(g, new THREE.SphereGeometry(0.055, 10, 8), M.raiderAccent, 0, h + 0.47, fz + 0.075);
  }

  // -------------------------------------------------------------------- campfires
  const fireLights = [];
  const flames = [];
  function buildCampfire(x, z, scale = 1) {
    const g = new THREE.Group();
    g.position.set(x, 0, z);
    g.scale.setScalar(scale);
    root.add(g);

    // Soft warm glow on the ground.
    const glowMat = new THREE.MeshBasicMaterial({
      map: blobTex, color: '#ff9d4f', transparent: true, opacity: 0.32, depthWrite: false, blending: THREE.AdditiveBlending
    });
    add(g, new THREE.PlaneGeometry(3.6, 3.6), glowMat, 0, 0.03, 0, { rx: -Math.PI / 2, cast: false, receive: false });

    for (let i = 0; i < 9; i++) {
      const a = (i / 9) * TAU + 0.2;
      add(g, new THREE.DodecahedronGeometry(0.13 + rand() * 0.045, 0), i % 2 ? M.stone : M.stoneDark,
        Math.cos(a) * 0.4, 0.09, Math.sin(a) * 0.4, { ry: rand() * TAU, rx: rand(), cast: true });
    }
    for (let i = 0; i < 4; i++) {
      const a = (i / 4) * Math.PI + 0.35;
      add(g, new THREE.CylinderGeometry(0.055, 0.065, 0.7, 7), M.ember, 0, 0.17, 0, { rz: Math.PI / 2 - 0.35, ry: a });
    }
    const outer = add(g, new THREE.ConeGeometry(0.2, 0.5, 7), M.flameOuter, 0, 0.42, 0, { cast: false, receive: false });
    const inner = add(g, new THREE.ConeGeometry(0.11, 0.35, 6), M.flameInner, 0.03, 0.42, 0.03, { cast: false, receive: false });
    const side = add(g, new THREE.ConeGeometry(0.09, 0.28, 6), M.flameOuter, -0.11, 0.36, -0.03, { rz: 0.28, cast: false, receive: false });
    flames.push({ outer, inner, side, offset: rand() * 10 });

    const light = new THREE.PointLight('#ff9a52', 13 * scale, 8.5 * scale, 2);
    light.position.set(x, 0.75, z);
    light.castShadow = false;
    root.add(light);
    fireLights.push({ light, base: 13 * scale, offset: rand() * 10 });
    return g;
  }
  buildCampfire(CAMPFIRES.village.x, CAMPFIRES.village.z, 1.0);
  buildCampfire(CAMPFIRES.raiders.x, CAMPFIRES.raiders.z, 0.82);

  // ----------------------------------------------------------------------- trees
  function buildPine(x, z, scale = 1, tint = 0) {
    const g = new THREE.Group();
    g.position.set(x, 0, z);
    g.scale.setScalar(scale);
    g.rotation.y = rand() * TAU;
    root.add(g);
    add(g, new THREE.CylinderGeometry(0.1, 0.16, 1.2, 7), M.trunk, 0, 0.6, 0);
    const mats = [M.pineA, M.pineB, M.pineC];
    const tiers = [[0.78, 1.0, 1.15], [0.6, 0.88, 1.78], [0.4, 0.74, 2.32]];
    tiers.forEach(([radius, height, y], i) => {
      add(g, new THREE.ConeGeometry(radius, height, 8), mats[(i + tint) % 3], 0, y, 0, { ry: i * 0.45 });
    });
    return g;
  }

  function buildLeafyTree(x, z, scale = 1, tint = 0) {
    const g = new THREE.Group();
    g.position.set(x, 0, z);
    g.scale.setScalar(scale);
    g.rotation.y = rand() * TAU;
    root.add(g);
    add(g, new THREE.CylinderGeometry(0.11, 0.19, 1.45, 7), M.trunkDark, 0, 0.72, 0);
    add(g, new THREE.CylinderGeometry(0.055, 0.08, 0.72, 6), M.trunkDark, 0.22, 1.46, 0.05, { rz: -0.62 });
    add(g, new THREE.CylinderGeometry(0.05, 0.075, 0.62, 6), M.trunkDark, -0.2, 1.5, -0.04, { rz: 0.58 });
    const mats = [M.leafyA, M.leafyB, M.leafyC];
    const blobs = [
      [0, 2.14, 0, 0.78], [0.52, 1.86, 0.12, 0.58], [-0.48, 1.9, -0.1, 0.6],
      [0.08, 2.62, -0.12, 0.55], [-0.12, 2.0, 0.48, 0.52]
    ];
    blobs.forEach(([bx, by, bz, r], i) => {
      add(g, new THREE.IcosahedronGeometry(r, 1), mats[(i + tint) % 3], bx, by, bz, { ry: rand() * TAU, rx: rand() * 0.5 });
    });
    return g;
  }

  function buildBush(x, z, scale = 1, tint = 0) {
    const g = new THREE.Group();
    g.position.set(x, 0, z);
    g.scale.setScalar(scale);
    root.add(g);
    const mats = [M.leafyA, M.leafyB, M.leafyC];
    add(g, new THREE.IcosahedronGeometry(0.34, 1), mats[tint % 3], 0, 0.26, 0, { ry: rand() * TAU, sy: 0.82 });
    add(g, new THREE.IcosahedronGeometry(0.26, 1), mats[(tint + 1) % 3], 0.27, 0.2, 0.1, { ry: rand() * TAU, sy: 0.85 });
    add(g, new THREE.IcosahedronGeometry(0.24, 1), mats[(tint + 2) % 3], -0.25, 0.19, -0.08, { ry: rand() * TAU, sy: 0.85 });
  }

  // Trees sit mostly on the outer border of the island, beyond the walking area.
  const pines = [
    [-13.0, -8.4, 1.12, 0], [-10.1, -9.15, 0.9, 1], [-6.2, -9.2, 0.82, 2], [1.7, -9.25, 1.0, 0],
    [5.4, -9.2, 1.1, 1], [12.9, -8.5, 1.05, 2], [13.55, -2.1, 0.92, 0], [13.45, 2.5, 0.8, 1],
    [13.2, 8.5, 0.95, 2], [-13.5, 4.6, 0.9, 1], [-10.0, 9.0, 0.82, 0]
  ];
  for (const [x, z, s, t] of pines) buildPine(x, z, s, t);

  const leafy = [
    [9.9, 8.9, 0.95, 0], [3.2, 9.25, 0.85, 1], [-3.2, 9.3, 1.0, 2], [-7.3, 8.9, 0.9, 0],
    [-13.4, -4.0, 0.86, 1], [-13.6, 0.2, 0.8, 2]
  ];
  for (const [x, z, s, t] of leafy) buildLeafyTree(x, z, s, t);

  const bushes = [
    [-11.4, 8.7, 1.0, 0], [-8.7, 9.2, 0.85, 1], [-2.1, 9.25, 0.9, 2], [1.0, 9.1, 0.8, 0],
    [7.0, 9.2, 0.85, 1], [11.6, 7.5, 0.9, 2], [13.0, 5.6, 0.8, 0], [-13.2, 2.6, 0.8, 1],
    [-13.35, -5.9, 0.85, 2], [4.4, -9.1, 0.8, 0], [-1.6, -9.2, 0.85, 1], [9.6, -8.9, 0.8, 2]
  ];
  for (const [x, z, s, t] of bushes) buildBush(x, z, s, t);

  // Rocks around the border and a few near the pond.
  const rocks = [
    [-13.6, 6.7, 0.55], [-10.6, 8.7, 0.4], [10.8, 9.0, 0.58], [12.9, 6.6, 0.45],
    [13.5, -5.8, 0.5], [11.6, -8.7, 0.42], [-7.8, 9.0, 0.5], [-13.2, -6.7, 0.44],
    [0.6, -9.3, 0.48], [8.3, -9.3, 0.36], [-11.9, -7.5, 0.38], [3.6, 8.9, 0.32]
  ];
  for (const [x, z, s] of rocks) {
    add(root, new THREE.DodecahedronGeometry(s, 0), rand() > 0.5 ? M.rock : M.rockWarm, x, s * 0.55, z, {
      sx: 1.15, sy: 0.8, sz: 0.95, ry: rand() * TAU, rx: rand() * 0.5
    });
  }

  // Tiny wildflowers in the meadow.
  const flowers = [];
  let flowerTries = 0;
  while (flowers.length < 34 && flowerTries < 200) {
    flowerTries++;
    const x = -11.8 + rand() * 23.6;
    const z = -7.4 + rand() * 14.8;
    if (Math.abs(z) < 1.4 && x > -6 && x < 9.5) continue; // keep the main path clear
    const blocked = BLOCKS.some((b) => x > b.rect.minX - 0.3 && x < b.rect.maxX + 0.3 && z > b.rect.minZ - 0.3 && z < b.rect.maxZ + 0.3);
    if (blocked) continue;
    if (Math.hypot(x - CAMPFIRES.village.x, z - CAMPFIRES.village.z) < 0.75) continue;
    if (Math.hypot(x - CAMPFIRES.raiders.x, z - CAMPFIRES.raiders.z) < 0.75) continue;
    if (Math.hypot(x + 12.0, z - 6.9) < 1.7) continue;
    flowers.push([x, z]);
  }
  const flowerMats = [M.petalA, M.petalB, M.petalC];
  flowers.forEach(([x, z], i) => {
    const h = 0.16 + rand() * 0.13;
    add(root, new THREE.CylinderGeometry(0.012, 0.016, h, 5), M.stem, x, h / 2, z, { cast: false });
    add(root, new THREE.SphereGeometry(0.05, 8, 6), flowerMats[i % 3], x, h + 0.025, z, { cast: false });
    add(root, new THREE.SphereGeometry(0.023, 6, 5), M.petalA, x, h + 0.05, z, { cast: false });
  });

  // -------------------------------------------------------------------- banners
  const banners = [];
  function buildBanner(x, z, yaw, clothMat, accentMat, height = 2.5) {
    const g = new THREE.Group();
    g.position.set(x, 0, z);
    g.rotation.y = yaw;
    root.add(g);
    add(g, new THREE.CylinderGeometry(0.05, 0.075, height, 7), M.bannerPole, 0, height / 2, 0);
    add(g, new THREE.SphereGeometry(0.085, 10, 8), M.gold ?? M.rockWarm, 0, height + 0.03, 0);
    add(g, new THREE.CylinderGeometry(0.032, 0.032, 0.95, 6), M.bannerPole, 0.4, height - 0.16, 0, { rz: Math.PI / 2 });
    const cloth = new THREE.Group();
    cloth.position.set(0.08, height - 0.2, 0);
    g.add(cloth);
    add(cloth, new THREE.PlaneGeometry(0.64, 0.9, 1, 3), clothMat, 0.36, -0.48, 0, { cast: true });
    add(cloth, triangleGeometry([[0.04, -0.93, 0.006], [0.68, -0.93, 0.006], [0.36, -1.2, 0.006]]), clothMat, 0, 0, 0, { cast: false });
    add(cloth, new THREE.TorusGeometry(0.13, 0.028, 6, 16), accentMat, 0.36, -0.52, 0.02, { cast: false });
    add(cloth, new THREE.SphereGeometry(0.055, 8, 6), accentMat, 0.36, -0.52, 0.03, { cast: false });
    banners.push({ cloth, offset: rand() * 6 });
  }
  buildBanner(-4.8, 8.7, -0.25, M.villageCloth, M.villageAccent, 2.5);
  buildBanner(-13.0, -1.2, 0.6, M.villageCloth, M.villageAccent, 2.35);
  buildBanner(12.7, -6.6, -0.7, M.raiderCloth, M.raiderAccent, 2.45);
  buildBanner(13.0, 6.6, -2.3, M.raiderCloth, M.raiderAccent, 2.3);

  // A few supply crates and a barrel give the camps a lived-in feel.
  const propMat = standard('#8a6039', { roughness: 0.9 });
  const propMatDark = standard('#5a3c26', { roughness: 0.9 });
  function crate(x, z, size = 0.42, yaw = 0.2) {
    add(root, rbox(size, size, size, 0.04, 2), propMat, x, size / 2, z, { ry: yaw });
    add(root, rbox(size + 0.02, 0.055, size + 0.02, 0.02, 2), propMatDark, x, size * 0.72, z, { ry: yaw });
    add(root, rbox(size + 0.02, 0.055, size + 0.02, 0.02, 2), propMatDark, x, size * 0.28, z, { ry: yaw });
  }
  // Props sit just outside the walking area so nobody clips through them.
  crate(12.85, 3.9, 0.44, 0.2);
  crate(12.5, 4.0, 0.34, -0.25);
  crate(12.85, 4.0, 0.3, 0.1);
  add(root, rbox(0.3, 0.3, 0.3, 0.035, 2), propMat, 12.85, 0.44 + 0.15, 3.9, { ry: -0.5 });
  add(root, new THREE.CylinderGeometry(0.2, 0.17, 0.5, 12), propMat, 12.9, 0.25, 4.75, {});
  add(root, new THREE.TorusGeometry(0.2, 0.025, 6, 18), propMatDark, 12.9, 0.34, 4.75, { rx: Math.PI / 2 });
  add(root, new THREE.TorusGeometry(0.185, 0.025, 6, 18), propMatDark, 12.9, 0.15, 4.75, { rx: Math.PI / 2 });
  crate(-12.85, -2.35, 0.4, 0.1);
  crate(-12.5, -2.4, 0.3, -0.2);
  add(root, new THREE.CylinderGeometry(0.19, 0.16, 0.46, 12), propMat, -12.85, 0.23, -3.0, {});

  // ------------------------------------------------------------------------ dust
  const dustCount = 150;
  const dustPositions = new Float32Array(dustCount * 3);
  const dustSeed = [];
  for (let i = 0; i < dustCount; i++) {
    dustSeed.push({
      x: -13 + rand() * 26,
      y: 0.5 + rand() * 5.6,
      z: -9 + rand() * 18,
      phase: rand() * TAU,
      speed: 0.05 + rand() * 0.12,
      amp: 0.2 + rand() * 0.45
    });
  }
  const dustGeometry = new THREE.BufferGeometry();
  dustGeometry.setAttribute('position', new THREE.BufferAttribute(dustPositions, 3));
  const dustMaterial = new THREE.PointsMaterial({
    color: '#ffe9b8', size: 0.045, transparent: true, opacity: 0.55, depthWrite: false, blending: THREE.AdditiveBlending, sizeAttenuation: true
  });
  const dust = new THREE.Points(dustGeometry, dustMaterial);
  dust.frustumCulled = false;
  dust.name = 'DustMotes';
  root.add(dust);

  // --------------------------------------------------------------------- update
  function update(dt, elapsed) {
    // Campfire light and flames.
    for (const f of fireLights) {
      const flicker = 0.86 + 0.1 * Math.sin(elapsed * 9.3 + f.offset) + 0.07 * Math.sin(elapsed * 17.1 + f.offset * 2.1);
      f.light.intensity = f.base * flicker;
    }
    for (const flame of flames) {
      const a = elapsed * 8.5 + flame.offset;
      const wobble = 1 + 0.12 * Math.sin(a);
      flame.outer.scale.set(0.94 + 0.09 * Math.sin(a * 1.3), wobble, 0.94 + 0.08 * Math.cos(a * 1.1));
      flame.outer.rotation.y = elapsed * 1.4;
      flame.inner.scale.set(0.92 + 0.1 * Math.cos(a * 1.6), 1 + 0.16 * Math.sin(a * 1.2 + 0.7), 0.92);
      flame.side.scale.set(1, 1 + 0.2 * Math.sin(a * 1.35 + 1.3), 1);
    }
    // Banners sway.
    for (const banner of banners) {
      banner.cloth.rotation.y = Math.sin(elapsed * 1.25 + banner.offset) * 0.16;
      banner.cloth.rotation.z = Math.sin(elapsed * 1.9 + banner.offset * 0.7) * 0.035;
    }
    // Dust drifts.
    for (let i = 0; i < dustCount; i++) {
      const d = dustSeed[i];
      dustPositions[i * 3] = d.x + Math.sin(elapsed * d.speed * 2.2 + d.phase) * d.amp;
      dustPositions[i * 3 + 1] = d.y + Math.sin(elapsed * d.speed * 1.3 + d.phase * 1.7) * 0.3;
      dustPositions[i * 3 + 2] = d.z + Math.cos(elapsed * d.speed * 1.8 + d.phase * 0.6) * d.amp;
    }
    dustGeometry.attributes.position.needsUpdate = true;
    M.flameOuter.emissiveIntensity = 2.4 + Math.sin(elapsed * 10) * 0.25;
    M.flameInner.emissiveIntensity = 3.2 + Math.sin(elapsed * 12 + 1) * 0.3;
    M.water.emissiveIntensity = 0.35 + Math.sin(elapsed * 1.3) * 0.08;
  }

  function dispose() {
    const geometries = new Set();
    const materials = new Set();
    root.traverse((object) => {
      if (object.geometry) geometries.add(object.geometry);
      if (object.material) {
        if (Array.isArray(object.material)) object.material.forEach((m) => materials.add(m));
        else materials.add(object.material);
      }
    });
    for (const geometry of geometries) geometry.dispose();
    for (const material of materials) {
      if (material.alphaMap) material.alphaMap.dispose?.();
      material.dispose();
    }
    blobTex.dispose();
    root.removeFromParent();
  }

  update(0, 0);
  return { root, update, dispose, materials: M, blobTexture: blobTex };
}
