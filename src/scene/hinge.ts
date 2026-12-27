import * as THREE from 'three';
import type { Zone } from '../data/town';
import { HINGE_FRONT, HINGE_SIZE, HINGE_STAFF_DOOR } from '../data/world';
import { makeGlowTexture } from './textures';
import { DIAL_MARKS, isLabRoom, type DialMark, type LabRoom } from '../data/lab';

// ----- Hinge Hall layout (planning/13-evil-lab.md) -----
// The Hall sits in its own space, far from the town, so it does not touch the town map (R1 stays intact).
export const HALL_ORIGIN = { x: 0, z: -230 };
export const HALL_START = { x: 0, z: 2.6 };
export const HALL_DIAL = { x: 0, z: 0 };
const HALL_R = 9.35; // octagon vertex radius -> wall flat at 8.64 from the center
const DOOR_AXIS = 8.36; // door plane sits on its wall flat

export interface HallDoor {
  zone: Zone;
  name: string;
  where: string;
  color: string;
  lx: number;
  lz: number;
  insideLx: number;
  insideLz: number;
}

// H2: Brass Door (Modern), Glass Door (Sci-fi), Rune Door (Fantasy).
export const HALL_DOORS: HallDoor[] = [
  {
    zone: 'modern',
    name: 'Brass Door',
    where: 'Marrow House Free Clinic, Grayhaven',
    color: '#d6a446',
    lx: -DOOR_AXIS,
    lz: 0,
    insideLx: -6.4,
    insideLz: 0,
  },
  {
    zone: 'scifi',
    name: 'Glass Door',
    where: 'Marrow Reclamation, Ward Nine, Neon Grid',
    color: '#62e6ff',
    lx: 0,
    lz: -DOOR_AXIS,
    insideLx: 0,
    insideLz: -6.4,
  },
  {
    zone: 'fantasy',
    name: 'Rune Door',
    where: 'The Hospice of Saint Lazarus, Marrowhold',
    color: '#f0c96a',
    lx: DOOR_AXIS,
    lz: 0,
    insideLx: 6.4,
    insideLz: 0,
  },
];

// Room Dial marks (H3, H4): three layer marks on the outer ring, two room marks on the inner ring.
const MARK_ANGLES: Record<DialMark, number> = {
  modern: 0,
  scifi: (2 * Math.PI) / 3,
  fantasy: (4 * Math.PI) / 3,
  map: Math.PI / 3,
  theatre: Math.PI,
};
const ROOM_MARK_COLORS: Record<LabRoom, string> = { map: '#8fe0cc', theatre: '#9fdf80' };

// The inner door on the north-east diagonal wall opens onto the room mark set on the Room Dial.
export const INNER_DOOR = { lx: 5.91, lz: -5.91, insideLx: 4.2, insideLz: -4.2 };

export function hallWorld(lx: number, lz: number): { x: number; z: number } {
  return { x: HALL_ORIGIN.x + lx, z: HALL_ORIGIN.z + lz };
}

// Walk rules inside the Hall: octagon walls, the Room Dial pedestal, and the bench on the south wall.
export function hallWalkable(x: number, z: number): boolean {
  const lx = x - HALL_ORIGIN.x;
  const lz = z - HALL_ORIGIN.z;
  if (Math.abs(lx) > 8.12 || Math.abs(lz) > 8.12) return false;
  if (Math.abs(lx) + Math.abs(lz) > 11.5) return false;
  if (Math.hypot(lx - HALL_DIAL.x, lz - HALL_DIAL.z) < 1.45) return false;
  if (lz > 6.85 && Math.abs(lx) < 2.25) return false;
  return true;
}

// ----- Canvas helpers -----

export function canvasTexture(w: number, h: number, draw: (g: CanvasRenderingContext2D, w: number, h: number) => void): THREE.CanvasTexture {
  const canvas = document.createElement('canvas');
  canvas.width = w;
  canvas.height = h;
  const g = canvas.getContext('2d')!;
  draw(g, w, h);
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.anisotropy = 8;
  return tex;
}

export interface LabelLine {
  text: string;
  size: number;
  color: string;
  bold?: boolean;
  italic?: boolean;
}

export function makeLabelTexture(lines: LabelLine[], w: number, h: number, bg: string, border?: string): THREE.CanvasTexture {
  return canvasTexture(w, h, (g) => {
    g.fillStyle = bg;
    g.fillRect(0, 0, w, h);
    if (border) {
      g.strokeStyle = border;
      g.lineWidth = 10;
      g.strokeRect(12, 12, w - 24, h - 24);
    }
    const gap = 1.24;
    const total = lines.reduce((a, l) => a + l.size * gap, 0);
    let y = (h - total) / 2;
    for (const l of lines) {
      g.font = `${l.italic ? 'italic ' : ''}${l.bold === false ? '' : 'bold '}${l.size}px Georgia, 'Times New Roman', serif`;
      g.fillStyle = l.color;
      g.textAlign = 'center';
      g.textBaseline = 'middle';
      g.fillText(l.text, w / 2, y + (l.size * gap) / 2);
      y += l.size * gap;
    }
  });
}

// The Three-Faced Seal: a red drop inside a white ring, cut with three notches.
function makeSealTexture(): THREE.CanvasTexture {
  return canvasTexture(128, 128, (g) => {
    g.clearRect(0, 0, 128, 128);
    g.fillStyle = '#f2ecdc';
    g.beginPath();
    g.arc(64, 64, 56, 0, Math.PI * 2);
    g.fill();
    g.strokeStyle = '#2a1b12';
    g.lineWidth = 5;
    g.stroke();
    g.globalCompositeOperation = 'destination-out';
    for (const a of [-Math.PI / 2, Math.PI / 6, (5 * Math.PI) / 6]) {
      g.beginPath();
      g.arc(64 + Math.cos(a) * 48, 64 + Math.sin(a) * 48, 9, 0, Math.PI * 2);
      g.fill();
    }
    g.globalCompositeOperation = 'source-over';
    g.fillStyle = '#a3261f';
    g.beginPath();
    g.moveTo(64, 28);
    g.bezierCurveTo(74, 46, 88, 58, 88, 76);
    g.arc(64, 76, 24, 0, Math.PI, false);
    g.bezierCurveTo(40, 58, 54, 46, 64, 28);
    g.fill();
    g.fillStyle = '#e8b1a6';
    g.beginPath();
    g.ellipse(56, 72, 5, 9, -0.5, 0, Math.PI * 2);
    g.fill();
  });
}

function makeCheckerTexture(): THREE.CanvasTexture {
  const tex = canvasTexture(128, 128, (g) => {
    const cols = ['#d8d0bd', '#1d1916'];
    for (let y = 0; y < 2; y++) {
      for (let x = 0; x < 2; x++) {
        g.fillStyle = cols[(x + y) % 2];
        g.fillRect(x * 64, y * 64, 64, 64);
      }
    }
    let seed = 12345;
    const rnd = (): number => {
      seed = (seed * 16807) % 2147483647;
      return seed / 2147483647;
    };
    for (let i = 0; i < 90; i++) {
      g.fillStyle = rnd() > 0.5 ? 'rgba(0,0,0,0.07)' : 'rgba(255,255,255,0.05)';
      const x = rnd() * 128;
      const y = rnd() * 128;
      const r = 2 + rnd() * 8;
      g.beginPath();
      g.ellipse(x, y, r, r * 0.6, rnd() * 3, 0, Math.PI * 2);
      g.fill();
    }
    g.strokeStyle = 'rgba(0,0,0,0.35)';
    g.lineWidth = 1.5;
    for (const p of [0, 64, 128]) {
      g.beginPath();
      g.moveTo(p, 0);
      g.lineTo(p, 128);
      g.stroke();
      g.beginPath();
      g.moveTo(0, p);
      g.lineTo(128, p);
      g.stroke();
    }
  });
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  tex.repeat.set(10, 10);
  return tex;
}

function makeCarpetTexture(): THREE.CanvasTexture {
  const tex = canvasTexture(128, 128, (g) => {
    g.fillStyle = '#6c1d1c';
    g.fillRect(0, 0, 128, 128);
    let seed = 777;
    const rnd = (): number => {
      seed = (seed * 16807) % 2147483647;
      return seed / 2147483647;
    };
    for (let i = 0; i < 160; i++) {
      g.fillStyle = rnd() > 0.55 ? 'rgba(20,4,4,0.22)' : 'rgba(190,110,80,0.10)';
      const x = rnd() * 128;
      const y = rnd() * 128;
      const r = 3 + rnd() * 12;
      g.beginPath();
      g.ellipse(x, y, r, r * 0.6, rnd() * 3, 0, Math.PI * 2);
      g.fill();
    }
    g.strokeStyle = '#b98d47';
    g.lineWidth = 5;
    g.strokeRect(4, 4, 120, 120);
    g.strokeStyle = '#3c1111';
    g.lineWidth = 4;
    g.strokeRect(14, 14, 100, 100);
  });
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  return tex;
}

// ----- Door builder -----

interface DoorStyle {
  frame: string;
  leaf: string;
  leafMetal: number;
  leafRough: number;
  emissive: string;
  emissiveInt: number;
  glass?: boolean;
}

const DOOR_STYLE: Record<Zone, DoorStyle> = {
  modern: { frame: '#5a4020', leaf: '#b98a3a', leafMetal: 0.75, leafRough: 0.32, emissive: '#3a2408', emissiveInt: 0.2 },
  scifi: { frame: '#14263c', leaf: '#6fd4f0', leafMetal: 0.3, leafRough: 0.18, emissive: '#2aa9dc', emissiveInt: 0.55, glass: true },
  fantasy: { frame: '#4b3a24', leaf: '#5a3a22', leafMetal: 0.08, leafRough: 0.85, emissive: '#2a1a08', emissiveInt: 0.1 },
};

const std = (color: string, opts: Partial<THREE.MeshStandardMaterialParameters> = {}): THREE.MeshStandardMaterial =>
  new THREE.MeshStandardMaterial({ color, roughness: 0.78, metalness: 0.08, ...opts });

function buildHallDoor(door: HallDoor, glowTex: THREE.Texture, seed: number): { group: THREE.Group; anim: (t: number) => void } {
  const st = DOOR_STYLE[door.zone];
  const g = new THREE.Group();
  const solid = (mesh: THREE.Mesh, parent: THREE.Object3D = g): THREE.Mesh => {
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    parent.add(mesh);
    return mesh;
  };
  const box = (w: number, h: number, d: number, mat: THREE.Material, x: number, y: number, z: number, parent: THREE.Object3D = g): THREE.Mesh => {
    const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);
    m.position.set(x, y, z);
    return solid(m, parent);
  };

  // Frame: two columns and a lintel, built facing +z (toward the room).
  const frameMat = std(st.frame, { roughness: 0.6, metalness: door.zone === 'scifi' ? 0.55 : 0.25 });
  box(0.34, 3.55, 0.42, frameMat, -1.2, 1.78, 0.08);
  box(0.34, 3.55, 0.42, frameMat, 1.2, 1.78, 0.08);
  box(2.74, 0.38, 0.48, frameMat, 0, 3.72, 0.08);
  if (door.zone === 'scifi') {
    const cyan = new THREE.MeshStandardMaterial({ color: '#6fe6ff', emissive: '#3fd0ff', emissiveIntensity: 1.8, roughness: 0.4 });
    box(0.06, 3.2, 0.06, cyan, -0.98, 1.75, 0.33);
    box(0.06, 3.2, 0.06, cyan, 0.98, 1.75, 0.33);
    box(2.1, 0.06, 0.06, cyan, 0, 3.48, 0.33);
  }
  if (door.zone === 'fantasy') {
    // Carved stones either side of the frame.
    for (const sx of [-1.48, 1.48]) {
      box(0.42, 3.0, 0.46, std('#7a6c52', { roughness: 0.92 }), sx, 1.5, 0.06);
      box(0.52, 0.26, 0.52, std('#6a5c44', { roughness: 0.92 }), sx, 3.08, 0.06);
    }
  }

  // Threshold plate: glows where the town light comes in.
  const thresholdMat = std(door.color, { emissive: door.color, emissiveIntensity: 1.5, roughness: 0.4 });
  const threshold = new THREE.Mesh(new THREE.BoxGeometry(2.1, 0.05, 0.72), thresholdMat);
  threshold.position.set(0, 0.03, 0.62);
  g.add(threshold);

  // Door leaves, swung open into the hall.
  const leafMat = new THREE.MeshStandardMaterial({
    color: st.leaf,
    roughness: st.leafRough,
    metalness: st.leafMetal,
    emissive: st.emissive,
    emissiveIntensity: st.emissiveInt,
    ...(st.glass ? { transparent: true, opacity: 0.5, side: THREE.DoubleSide } : {}),
  });
  const brass = std('#c9973f', { roughness: 0.32, metalness: 0.78 });
  for (const side of [-1, 1]) {
    const pivot = new THREE.Group();
    pivot.position.set(side * 1.02, 0, 0.12);
    pivot.rotation.y = side * 1.15;
    g.add(pivot);
    box(0.98, 3.15, 0.1, leafMat, -side * 0.49, 1.6, 0, pivot);
    if (door.zone === 'modern') {
      for (const py of [0.95, 2.25]) box(0.62, 0.95, 0.035, std('#8f6a2a', { metalness: 0.7, roughness: 0.36 }), -side * 0.49, py, 0.065, pivot);
      const ring = new THREE.Mesh(new THREE.TorusGeometry(0.09, 0.022, 8, 20), brass);
      ring.position.set(-side * 0.82, 1.62, 0.09);
      pivot.add(ring);
    } else if (door.zone === 'scifi') {
      const rib = std('#12233a', { metalness: 0.5, roughness: 0.4 });
      box(0.98, 0.12, 0.13, rib, -side * 0.49, 0.35, 0, pivot);
      box(0.98, 0.12, 0.13, rib, -side * 0.49, 2.85, 0, pivot);
      const strip = new THREE.MeshStandardMaterial({ color: '#7fe9ff', emissive: '#5fd8ff', emissiveIntensity: 1.6, roughness: 0.35 });
      box(0.07, 2.0, 0.12, strip, -side * 0.78, 1.6, 0, pivot);
    } else {
      const iron = std('#2b2620', { metalness: 0.4, roughness: 0.55 });
      box(0.98, 0.14, 0.14, iron, -side * 0.49, 0.9, 0, pivot);
      box(0.98, 0.14, 0.14, iron, -side * 0.49, 2.35, 0, pivot);
      const rune = new THREE.MeshStandardMaterial({ color: '#ffd27a', emissive: '#ffb347', emissiveIntensity: 2.1, roughness: 0.4 });
      for (const [ry, rx] of [[1.25, -0.6], [1.62, -0.72], [1.98, -0.55]] as Array<[number, number]>) {
        const r = box(0.075, 0.2, 0.05, rune, -side * rx, ry, 0.075, pivot);
        r.rotation.z = 0.5;
      }
    }
  }

  // Name board above the door.
  const title = door.name.toUpperCase();
  const sub = door.zone === 'modern' ? 'GRAYHAVEN · MODERN' : door.zone === 'scifi' ? 'NEON GRID · SCI-FI' : 'MARROWHOLD · FANTASY';
  const labelTex = makeLabelTexture(
    [
      { text: title, size: 46, color: door.color },
      { text: sub, size: 24, color: '#eadfc8' },
    ],
    640,
    200,
    '#120d09',
    door.color,
  );
  const board = new THREE.Mesh(
    new THREE.PlaneGeometry(2.55, 0.8),
    new THREE.MeshStandardMaterial({ map: labelTex, emissiveMap: labelTex, emissive: '#ffffff', emissiveIntensity: 0.6, roughness: 0.7 }),
  );
  board.position.set(0, 4.36, 0.2);
  g.add(board);

  // Soft glow and a small light in front of the door.
  const glow = new THREE.Sprite(
    new THREE.SpriteMaterial({
      map: glowTex,
      color: door.color,
      transparent: true,
      opacity: 0.42,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
    }),
  );
  glow.position.set(0, 1.9, 0.9);
  glow.scale.set(2.8, 2.8, 1);
  g.add(glow);
  const light = new THREE.PointLight(door.color, 8, 6.5, 2);
  light.position.set(0, 2.3, 1.05);
  g.add(light);

  g.position.set(door.lx, 0, door.lz);
  g.rotation.y = Math.atan2(-door.lx, -door.lz);
  return {
    group: g,
    anim: (t: number) => {
      thresholdMat.emissiveIntensity = 1.25 + 0.35 * Math.sin(t * 2.2 + seed);
      glow.material.opacity = 0.36 + 0.1 * Math.sin(t * 1.9 + seed);
    },
  };
}

// ----- The Hinge Hall -----

export interface HingeHall {
  group: THREE.Group;
  setDial(mark: DialMark): void;
  setBackDoor(tag: string, layer: string, open: boolean): void;
  setLock(sockets: Partial<Record<Zone, boolean>>, keys: Partial<Record<Zone, boolean>>, solved: boolean): void;
  update(timeSec: number, dt: number): void;
}

export function buildHingeHall(): HingeHall {
  const group = new THREE.Group();
  group.position.set(HALL_ORIGIN.x, 0, HALL_ORIGIN.z);
  const anim: Array<(t: number) => void> = [];
  const glowTex = makeGlowTexture('rgba(255,255,255,1)', 'rgba(255,255,255,0.4)');

  const solid = (mesh: THREE.Mesh, parent: THREE.Object3D = group): THREE.Mesh => {
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    parent.add(mesh);
    return mesh;
  };
  const box = (w: number, h: number, d: number, mat: THREE.Material, x: number, y: number, z: number, parent: THREE.Object3D = group): THREE.Mesh => {
    const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);
    m.position.set(x, y, z);
    return solid(m, parent);
  };
  const octagon = (geo: THREE.BufferGeometry, y: number): THREE.BufferGeometry => {
    geo.rotateX(-Math.PI / 2);
    geo.rotateY(Math.PI / 8);
    geo.translate(0, y, 0);
    return geo;
  };

  // ----- Lights -----
  const hemi = new THREE.HemisphereLight('#ffd9b0', '#2a1a12', 0.52);
  group.add(hemi);
  const keyLight = new THREE.DirectionalLight('#ffe2bd', 1.15);
  keyLight.position.set(3.5, 10, 6);
  keyLight.target.position.set(0, 0.5, -0.5);
  keyLight.castShadow = true;
  keyLight.shadow.mapSize.set(1024, 1024);
  keyLight.shadow.camera.left = -12;
  keyLight.shadow.camera.right = 12;
  keyLight.shadow.camera.top = 12;
  keyLight.shadow.camera.bottom = -12;
  keyLight.shadow.camera.near = 1;
  keyLight.shadow.camera.far = 30;
  keyLight.shadow.bias = -0.0005;
  keyLight.shadow.normalBias = 0.04;
  group.add(keyLight, keyLight.target);

  // ----- Floor, carpet, walls, ceiling -----
  const floorMat = new THREE.MeshStandardMaterial({ map: makeCheckerTexture(), roughness: 0.55, metalness: 0.08 });
  const floor = new THREE.Mesh(new THREE.CircleGeometry(HALL_R, 8), floorMat);
  octagon(floor.geometry, 0);
  floor.receiveShadow = true;
  group.add(floor);

  const carpetMat = new THREE.MeshStandardMaterial({ map: makeCarpetTexture(), roughness: 0.96 });
  for (const [rot, x, z, len] of [
    [0, 0, -4.1, 8.2],
    [0, 0, 4.1, 8.2],
    [Math.PI / 2, -4.1, 0, 8.2],
    [Math.PI / 2, 4.1, 0, 8.2],
  ] as Array<[number, number, number, number]>) {
    const strip = new THREE.Mesh(new THREE.PlaneGeometry(1.7, len), carpetMat);
    strip.rotation.x = -Math.PI / 2;
    strip.rotation.z = rot;
    strip.position.set(x, 0.012, z);
    strip.receiveShadow = true;
    group.add(strip);
  }
  const medallion = new THREE.Mesh(new THREE.CircleGeometry(2.7, 40), carpetMat);
  medallion.rotation.x = -Math.PI / 2;
  medallion.position.y = 0.016;
  medallion.receiveShadow = true;
  group.add(medallion);

  // Octagon walls (inside faces only, so the camera can sit outside the wall when needed).
  const wallGeo = new THREE.CylinderGeometry(HALL_R, HALL_R, 5.8, 8, 1, true);
  wallGeo.rotateY(Math.PI / 8);
  const walls = new THREE.Mesh(wallGeo, new THREE.MeshStandardMaterial({ color: '#b7a383', roughness: 0.95, side: THREE.BackSide }));
  walls.position.y = 2.9;
  group.add(walls);
  const wainGeo = new THREE.CylinderGeometry(HALL_R - 0.06, HALL_R - 0.06, 1.45, 8, 1, true);
  wainGeo.rotateY(Math.PI / 8);
  const wainscot = new THREE.Mesh(wainGeo, new THREE.MeshStandardMaterial({ color: '#442c1d', roughness: 0.82, side: THREE.BackSide }));
  wainscot.position.y = 0.725;
  group.add(wainscot);
  const railGeo = new THREE.CylinderGeometry(HALL_R - 0.08, HALL_R - 0.08, 0.1, 8, 1, true);
  railGeo.rotateY(Math.PI / 8);
  const rail = new THREE.Mesh(railGeo, new THREE.MeshStandardMaterial({ color: '#b48d45', metalness: 0.72, roughness: 0.34, side: THREE.BackSide }));
  rail.position.y = 1.5;
  group.add(rail);

  const ceiling = new THREE.Mesh(new THREE.CircleGeometry(HALL_R, 8), new THREE.MeshStandardMaterial({ color: '#241913', roughness: 0.96 }));
  octagon(ceiling.geometry, 0);
  ceiling.rotation.x = Math.PI; // face down
  ceiling.position.y = 5.8;
  group.add(ceiling);
  // Oculus: glowing ring over the Room Dial.
  const oculusRing = new THREE.Mesh(new THREE.TorusGeometry(1.65, 0.11, 10, 40), std('#b48d45', { metalness: 0.75, roughness: 0.35 }));
  oculusRing.rotation.x = Math.PI / 2;
  oculusRing.position.y = 5.66;
  group.add(oculusRing);
  const oculus = new THREE.Mesh(new THREE.CircleGeometry(1.58, 32), new THREE.MeshBasicMaterial({ color: new THREE.Color(1.45, 1.2, 0.86) }));
  oculus.rotation.x = Math.PI / 2;
  oculus.position.y = 5.7;
  group.add(oculus);
  const oculusLight = new THREE.PointLight('#ffe2b8', 26, 20, 2);
  oculusLight.position.set(0, 4.9, 0);
  group.add(oculusLight);
  anim.push((t) => {
    oculusLight.intensity = 25 + Math.sin(t * 1.3) * 2;
  });

  // ----- Three front doors (H2) -----
  HALL_DOORS.forEach((door, i) => {
    const d = buildHallDoor(door, glowTex, i * 1.7);
    group.add(d.group);
    anim.push(d.anim);
  });

  // ----- Room Dial (H4) -----
  const dialGroup = new THREE.Group();
  dialGroup.position.set(HALL_DIAL.x, 0, HALL_DIAL.z);
  group.add(dialGroup);
  const pedestalMat = std('#3d2b1f', { roughness: 0.8 });
  const brassMat = std('#b48d45', { metalness: 0.75, roughness: 0.32 });
  const base = new THREE.Mesh(new THREE.CylinderGeometry(0.96, 1.06, 0.26, 20), pedestalMat);
  base.position.y = 0.13;
  solid(base, dialGroup);
  const stem = new THREE.Mesh(new THREE.CylinderGeometry(0.52, 0.68, 0.62, 16), pedestalMat);
  stem.position.y = 0.57;
  solid(stem, dialGroup);
  const plate = new THREE.Mesh(new THREE.CylinderGeometry(0.8, 0.72, 0.1, 24), brassMat);
  plate.position.y = 0.93;
  solid(plate, dialGroup);
  const dialFace = new THREE.Mesh(new THREE.CylinderGeometry(0.62, 0.62, 0.06, 28), std('#221912', { roughness: 0.6 }));
  dialFace.position.y = 1.0;
  solid(dialFace, dialGroup);
  const dialRim = new THREE.Mesh(new THREE.TorusGeometry(0.63, 0.045, 8, 32), brassMat);
  dialRim.rotation.x = Math.PI / 2;
  dialRim.position.y = 1.02;
  dialGroup.add(dialRim);
  const pointer = new THREE.Group();
  pointer.position.y = 1.07;
  dialGroup.add(pointer);
  const pointerMat = std('#f0c96a', { emissive: '#c99a3a', emissiveIntensity: 0.7, roughness: 0.4, metalness: 0.5 });
  box(0.075, 0.035, 0.5, pointerMat, 0, 0, 0.16, pointer);
  const tip = new THREE.Mesh(new THREE.ConeGeometry(0.09, 0.2, 8), pointerMat);
  tip.rotation.x = Math.PI / 2;
  tip.position.set(0, 0, 0.48);
  pointer.add(tip);
  const knob = new THREE.Mesh(new THREE.SphereGeometry(0.1, 14, 10), brassMat);
  knob.position.y = 0.04;
  dialGroup.add(knob);
  const markMats: Partial<Record<DialMark, THREE.MeshStandardMaterial>> = {};
  for (const mark of DIAL_MARKS) {
    const a = MARK_ANGLES[mark];
    const isRoom = isLabRoom(mark);
    const color = isRoom ? ROOM_MARK_COLORS[mark] : HALL_DOORS.find((d) => d.zone === mark)!.color;
    const mat = new THREE.MeshStandardMaterial({ color, emissive: color, emissiveIntensity: 0.35, roughness: 0.4 });
    markMats[mark] = mat;
    const orb = new THREE.Mesh(new THREE.SphereGeometry(isRoom ? 0.075 : 0.095, 14, 10), mat);
    const radius = isRoom ? 0.34 : 0.5;
    orb.position.set(Math.sin(a) * radius, 1.06, Math.cos(a) * radius);
    dialGroup.add(orb);
  }

  // ----- Inner door (north-east diagonal wall): opens onto the room mark set on the Room Dial (H3) -----
  const innerDoor = new THREE.Group();
  innerDoor.position.set(INNER_DOOR.lx, 0, INNER_DOOR.lz);
  innerDoor.rotation.y = Math.atan2(-INNER_DOOR.lx, -INNER_DOOR.lz);
  group.add(innerDoor);
  const innerFrameMat = std('#3a3f42', { roughness: 0.55, metalness: 0.5 });
  const innerBrass = std('#b48d45', { metalness: 0.75, roughness: 0.32 });
  box(0.32, 3.5, 0.44, innerFrameMat, -1.1, 1.75, 0.1, innerDoor);
  box(0.32, 3.5, 0.44, innerFrameMat, 1.1, 1.75, 0.1, innerDoor);
  box(2.52, 0.36, 0.48, innerFrameMat, 0, 3.66, 0.1, innerDoor);
  // Warm light behind the door leaves, shown when the door is open.
  const innerGlow = new THREE.Mesh(
    new THREE.PlaneGeometry(1.95, 3.1),
    new THREE.MeshBasicMaterial({ color: new THREE.Color(1.0, 0.84, 0.58), transparent: true, opacity: 0, side: THREE.DoubleSide }),
  );
  innerGlow.position.set(0, 1.62, 0.02);
  innerGlow.visible = false;
  innerDoor.add(innerGlow);
  const innerLeaves: Array<{ pivot: THREE.Group; side: number }> = [];
  const innerLeafMat = std('#28333a', { roughness: 0.5, metalness: 0.55 });
  for (const side of [-1, 1]) {
    const pivot = new THREE.Group();
    pivot.position.set(side * 0.97, 0, 0.12);
    innerDoor.add(pivot);
    box(0.94, 3.06, 0.1, innerLeafMat, -side * 0.47, 1.56, 0, pivot);
    box(0.9, 0.12, 0.04, innerBrass, -side * 0.47, 2.72, 0.07, pivot);
    box(0.9, 0.12, 0.04, innerBrass, -side * 0.47, 0.42, 0.07, pivot);
    innerLeaves.push({ pivot, side });
  }
  const roomBoardTex = makeLabelTexture(
    [
      { text: 'ROOMS', size: 46, color: '#f0c96a' },
      { text: 'Map Room · Theatre — set the Room Dial', size: 22, color: '#eadfc8', bold: false },
    ],
    760,
    200,
    '#120d09',
    '#8a6a32',
  );
  const roomBoard = new THREE.Mesh(
    new THREE.PlaneGeometry(2.6, 0.68),
    new THREE.MeshStandardMaterial({ map: roomBoardTex, emissiveMap: roomBoardTex, emissive: '#ffffff', emissiveIntensity: 0.5, roughness: 0.7 }),
  );
  roomBoard.position.set(0, 4.28, 0.24);
  innerDoor.add(roomBoard);
  const innerLight = new THREE.PointLight('#ffd9a0', 6, 7, 2);
  innerLight.position.set(0, 3.2, 1.0);
  innerDoor.add(innerLight);

  // ----- Three-Faced Bust (south-west diagonal wall) -----
  {
    const bust = new THREE.Group();
    bust.position.set(-4.9, 0, 4.9);
    bust.rotation.y = Math.atan2(4.9, -4.9);
    group.add(bust);
    const marble = std('#dad3c2', { roughness: 0.58, metalness: 0.05 });
    const marbleDark = std('#bfb7a4', { roughness: 0.62 });
    box(1.25, 0.9, 1.05, std('#3a2c22', { roughness: 0.85 }), 0, 0.45, 0, bust);
    const seal = new THREE.Mesh(
      new THREE.PlaneGeometry(0.56, 0.56),
      new THREE.MeshStandardMaterial({ map: makeSealTexture(), transparent: true, roughness: 0.55 }),
    );
    seal.position.set(0, 0.48, 0.54);
    bust.add(seal);
    box(0.95, 0.32, 0.82, std('#6b5b4a', { roughness: 0.8 }), 0, 1.06, 0, bust);
    const torso = new THREE.Mesh(new THREE.CylinderGeometry(0.34, 0.46, 0.9, 14), marble);
    torso.position.y = 1.66;
    solid(torso, bust);
    for (const sx of [-1, 1]) {
      const sh = new THREE.Mesh(new THREE.SphereGeometry(0.3, 12, 10), marble);
      sh.position.set(sx * 0.42, 2.08, 0);
      sh.scale.set(1.1, 0.62, 0.86);
      solid(sh, bust);
    }
    const head = new THREE.Mesh(new THREE.SphereGeometry(0.35, 18, 14), marble);
    head.position.y = 2.62;
    solid(head, bust);
    const hair = new THREE.Mesh(new THREE.SphereGeometry(0.37, 16, 10, 0, Math.PI * 2, 0, Math.PI * 0.55), marbleDark);
    hair.position.y = 2.66;
    hair.rotation.x = -0.18;
    solid(hair, bust);
    // Three faces: one for each layer.
    for (let k = 0; k < 3; k++) {
      const f = new THREE.Group();
      f.rotation.y = (k * Math.PI * 2) / 3;
      bust.add(f);
      const plate = new THREE.Mesh(new THREE.BoxGeometry(0.24, 0.34, 0.07), marble);
      plate.position.set(0, 2.62, 0.31);
      solid(plate, f);
      const nose = new THREE.Mesh(new THREE.BoxGeometry(0.055, 0.15, 0.08), marble);
      nose.position.set(0, 2.59, 0.37);
      solid(nose, f);
      for (const ex of [-0.06, 0.06]) {
        const eye = new THREE.Mesh(new THREE.SphereGeometry(0.028, 8, 6), std('#2a2118', { roughness: 0.6 }));
        eye.position.set(ex, 2.68, 0.35);
        f.add(eye);
      }
    }
  }

  // ----- Applause board (south-east diagonal wall) -----
  {
    const board = new THREE.Group();
    board.position.set(4.9, 0, 4.9);
    board.rotation.y = Math.atan2(-4.9, -4.9);
    group.add(board);
    box(2.7, 1.85, 0.14, std('#3c2a1a', { roughness: 0.82 }), 0, 2.35, 0, board);
    const tex = makeLabelTexture(
      [
        { text: 'APPLAUSE', size: 62, color: '#f0c96a' },
        { text: '1 CHUCKLE · 2 CACKLE · 3 PEAL', size: 25, color: '#e8dcc6', bold: false },
        { text: '4 OVATION · 5 THE MARROW LAUGH', size: 25, color: '#e8dcc6', bold: false },
      ],
      800,
      480,
      '#1c120c',
      '#6b4a22',
    );
    const face = new THREE.Mesh(
      new THREE.PlaneGeometry(2.4, 1.5),
      new THREE.MeshStandardMaterial({ map: tex, emissiveMap: tex, emissive: '#ffffff', emissiveIntensity: 0.42, roughness: 0.8 }),
    );
    face.position.set(0, 2.35, 0.08);
    board.add(face);
  }

  // ----- Lab bench with glowing jars and the old furnace, along the south wall -----
  {
    box(3.9, 0.85, 0.78, std('#3f2a1b', { roughness: 0.85 }), 0, 0.43, 7.45);
    box(4.1, 0.1, 0.88, std('#5a3c26', { roughness: 0.75 }), 0, 0.9, 7.45);
    const jarCols = ['#7fe08a', '#ffb347', '#e86bd0', '#8fd8ff', '#ffd27a'];
    jarCols.forEach((c, i) => {
      const jh = 0.3 + (i % 2) * 0.12;
      const jar = new THREE.Mesh(
        new THREE.CylinderGeometry(0.13, 0.14, jh, 12),
        new THREE.MeshStandardMaterial({ color: c, emissive: c, emissiveIntensity: 1.5, roughness: 0.3 }),
      );
      jar.position.set(-1.55 + i * 0.78, 0.95 + jh / 2, 7.38 + (i % 2) * 0.12);
      solid(jar);
      const lid = new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.11, 0.06, 10), brassMat);
      lid.position.set(jar.position.x, jar.position.y + jh / 2 + 0.03, jar.position.z);
      solid(lid);
    });
    // Old ironworks furnace on the south wall.
    box(2.5, 2.7, 0.24, std('#1b1614', { roughness: 0.9, metalness: 0.3 }), 0, 1.75, 8.44);
    const ember = new THREE.Mesh(
      new THREE.BoxGeometry(1.15, 0.62, 0.1),
      new THREE.MeshStandardMaterial({ color: '#ff8a3a', emissive: '#ff6a1f', emissiveIntensity: 1.6, roughness: 0.5 }),
    );
    ember.position.set(0, 0.95, 8.3);
    group.add(ember);
    box(1.45, 0.14, 0.3, std('#3a3430', { roughness: 0.8, metalness: 0.3 }), 0, 1.34, 8.3);
    anim.push((t) => {
      (ember.material as THREE.MeshStandardMaterial).emissiveIntensity = 1.3 + 0.35 * Math.sin(t * 3.1) + 0.2 * Math.sin(t * 7.3);
    });
  }

  // ----- Back door to the tagged Back Doors (H5): north-west diagonal wall -----
  const BACK_DOOR = { lx: -5.91, lz: -5.91, insideLx: -4.2, insideLz: -4.2 };
  const backBoard = document.createElement('canvas');
  backBoard.width = 760;
  backBoard.height = 220;
  const backCtx = backBoard.getContext('2d')!;
  const backTex = new THREE.CanvasTexture(backBoard);
  backTex.colorSpace = THREE.SRGBColorSpace;
  let backTag = '';
  let backLayer = '';
  let backOpen = false;
  const drawBackBoard = (): void => {
    backCtx.fillStyle = '#120d09';
    backCtx.fillRect(0, 0, 760, 220);
    backCtx.strokeStyle = backOpen ? '#f0c96a' : '#6b5433';
    backCtx.lineWidth = 10;
    backCtx.strokeRect(12, 12, 736, 196);
    backCtx.textAlign = 'center';
    backCtx.fillStyle = '#f0c96a';
    backCtx.font = "bold 46px Georgia, 'Times New Roman', serif";
    backCtx.fillText('BACK DOORS', 380, 72);
    backCtx.font = 'bold 32px Georgia, \'Times New Roman\', serif';
    backCtx.fillStyle = backOpen ? '#f4ead2' : '#a2937a';
    backCtx.fillText(backTag ? `TAG: ${backTag.toUpperCase()}` : 'NO TAGS YET — EARN ONE IN A CAPER', 380, 128);
    backCtx.font = '25px Georgia, \'Times New Roman\', serif';
    backCtx.fillStyle = backOpen ? '#9fdf80' : '#bfb49c';
    backCtx.fillText(backOpen ? `opens onto ${backLayer}` : 'Turn the dial to a layer. Press E to pick a tag.', 380, 176);
  };
  drawBackBoard();
  const backDoorGroup = new THREE.Group();
  backDoorGroup.position.set(BACK_DOOR.lx, 0, BACK_DOOR.lz);
  backDoorGroup.rotation.y = Math.atan2(5.91, 5.91);
  group.add(backDoorGroup);
  const backFrameMat = std('#3a2c1d', { roughness: 0.6, metalness: 0.35 });
  box(0.3, 3.4, 0.4, backFrameMat, -1.05, 1.7, 0.08, backDoorGroup);
  box(0.3, 3.4, 0.4, backFrameMat, 1.05, 1.7, 0.08, backDoorGroup);
  box(2.4, 0.32, 0.44, backFrameMat, 0, 3.56, 0.08, backDoorGroup);
  box(1.86, 3.12, 0.1, std('#241c14', { roughness: 0.8 }), 0, 1.56, 0.06, backDoorGroup);
  for (const sx of [-0.5, 0.5]) box(0.07, 2.7, 0.06, brassMat, sx, 1.6, 0.13, backDoorGroup);
  const backThreshold = new THREE.Mesh(
    new THREE.BoxGeometry(1.9, 0.04, 0.62),
    new THREE.MeshStandardMaterial({ color: '#f0c96a', emissive: '#f0c96a', emissiveIntensity: 0.25, roughness: 0.4 }),
  );
  backThreshold.position.set(0, 0.02, 0.42);
  backDoorGroup.add(backThreshold);
  const backPlate = new THREE.Mesh(
    new THREE.PlaneGeometry(2.2, 0.64),
    new THREE.MeshStandardMaterial({ map: backTex, emissiveMap: backTex, emissive: '#ffffff', emissiveIntensity: 0.55, roughness: 0.7 }),
  );
  backPlate.position.set(0, 3.98, 0.2);
  backDoorGroup.add(backPlate);

  // ----- Room Dial Lock: three sockets round the dial rim and three phase keys on the floor (prompt 12) -----
  const socketMats: Partial<Record<Zone, THREE.MeshStandardMaterial>> = {};
  const LOCK_COLORS: Record<Zone, string> = { modern: '#ffb347', scifi: '#3fe6ff', fantasy: '#f0c96a' };
  const SOCKET_ANGLE: Record<Zone, number> = { modern: 0, scifi: (2 * Math.PI) / 3, fantasy: (4 * Math.PI) / 3 };
  (['modern', 'scifi', 'fantasy'] as Zone[]).forEach((z) => {
    const a = SOCKET_ANGLE[z];
    const cup = new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.09, 0.12, 12), std('#2a2118', { roughness: 0.6, metalness: 0.4 }));
    cup.position.set(Math.sin(a) * 0.82, 0.99, Math.cos(a) * 0.82);
    solid(cup, dialGroup);
    const mat = new THREE.MeshStandardMaterial({ color: LOCK_COLORS[z], emissive: LOCK_COLORS[z], emissiveIntensity: 0.15, roughness: 0.35 });
    socketMats[z] = mat;
    const orb = new THREE.Mesh(new THREE.SphereGeometry(0.075, 12, 10), mat);
    orb.position.set(Math.sin(a) * 0.82, 1.07, Math.cos(a) * 0.82);
    dialGroup.add(orb);
  });
  const keyMats: Record<Zone, THREE.MeshStandardMaterial> = {
    modern: new THREE.MeshStandardMaterial({ color: '#ffb347', emissive: '#ffb347', emissiveIntensity: 0.35, roughness: 0.35, metalness: 0.4 }),
    scifi: new THREE.MeshStandardMaterial({ color: '#3fe6ff', emissive: '#3fe6ff', emissiveIntensity: 0.35, roughness: 0.35, metalness: 0.4 }),
    fantasy: new THREE.MeshStandardMaterial({ color: '#f0c96a', emissive: '#f0c96a', emissiveIntensity: 0.35, roughness: 0.35, metalness: 0.4 }),
  };
  const KEY_SPOTS: Record<Zone, [number, number]> = { modern: [-3.0, 2.4], scifi: [0, -3.6], fantasy: [3.0, 2.4] };
  for (const z of ['modern', 'scifi', 'fantasy'] as Zone[]) {
    const [kx, kz] = KEY_SPOTS[z];
    const kg = new THREE.Group();
    kg.position.set(kx, 0, kz);
    group.add(kg);
    const base = new THREE.Mesh(new THREE.CylinderGeometry(0.26, 0.3, 0.08, 14), std('#3a2c1d', { roughness: 0.7, metalness: 0.3 }));
    base.position.y = 0.04;
    solid(base, kg);
    const stem = box(0.07, 0.5, 0.07, keyMats[z], 0, 0.34, 0, kg);
    stem.rotation.z = 0.35;
    const bow = new THREE.Mesh(new THREE.TorusGeometry(0.12, 0.035, 8, 18), keyMats[z]);
    bow.position.set(-0.09, 0.66, 0);
    bow.rotation.y = Math.PI / 2;
    kg.add(bow);
    const sp = new THREE.Sprite(
      new THREE.SpriteMaterial({ map: glowTex, color: LOCK_COLORS[z], transparent: true, opacity: 0.28, blending: THREE.AdditiveBlending, depthWrite: false }),
    );
    sp.position.set(0, 0.45, 0);
    sp.scale.set(1.3, 1.3, 1);
    kg.add(sp);
  }

  // ----- Wall sconce on the north-west diagonal, lamp posts by the start -----
  {
    const sconceSpots: Array<[number, number]> = [[-3.05, -8.18]];
    for (const [x, z] of sconceSpots) {
      box(0.26, 0.5, 0.26, brassMat, x, 3.0, z);
      const orb = new THREE.Mesh(
        new THREE.SphereGeometry(0.15, 14, 10),
        new THREE.MeshStandardMaterial({ color: '#ffd9a0', emissive: '#ffc27a', emissiveIntensity: 2.2, roughness: 0.3 }),
      );
      orb.position.set(x, 3.34, z);
      group.add(orb);
      const sp = new THREE.Sprite(
        new THREE.SpriteMaterial({ map: glowTex, color: '#ffc27a', transparent: true, opacity: 0.6, blending: THREE.AdditiveBlending, depthWrite: false }),
      );
      sp.position.set(x, 3.34, z);
      sp.scale.set(1.9, 1.9, 1);
      group.add(sp);
      const l = new THREE.PointLight('#ffc27a', 11, 8.5, 2);
      l.position.set(x, 3.1, z);
      group.add(l);
    }
    for (const sx of [-6.6, 6.6]) {
      const post = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.11, 2.5, 8), brassMat);
      post.position.set(sx, 1.25, 3.6);
      solid(post);
      const orb = new THREE.Mesh(
        new THREE.SphereGeometry(0.16, 14, 10),
        new THREE.MeshStandardMaterial({ color: '#ffd9a0', emissive: '#ffc27a', emissiveIntensity: 2.0, roughness: 0.3 }),
      );
      orb.position.set(sx, 2.66, 3.6);
      group.add(orb);
      const sp = new THREE.Sprite(
        new THREE.SpriteMaterial({ map: glowTex, color: '#ffc27a', transparent: true, opacity: 0.5, blending: THREE.AdditiveBlending, depthWrite: false }),
      );
      sp.position.set(sx, 2.66, 3.6);
      sp.scale.set(2.0, 2.0, 1);
      group.add(sp);
      const l = new THREE.PointLight('#ffc27a', 9, 8, 2);
      l.position.set(sx, 2.6, 3.6);
      group.add(l);
    }
  }

  // ----- Dust motes in the light -----
  const moteCount = 70;
  const moteBase = new Float32Array(moteCount * 3);
  const motePos = new Float32Array(moteCount * 3);
  const motePhase = new Float32Array(moteCount);
  let seed = 911;
  const rnd = (): number => {
    seed = (seed * 16807) % 2147483647;
    return seed / 2147483647;
  };
  for (let i = 0; i < moteCount; i++) {
    const a = rnd() * Math.PI * 2;
    const rr = Math.sqrt(rnd()) * 7.4;
    moteBase[i * 3] = Math.cos(a) * rr;
    moteBase[i * 3 + 1] = 0.6 + rnd() * 4.4;
    moteBase[i * 3 + 2] = Math.sin(a) * rr;
    motePhase[i] = rnd() * Math.PI * 2;
  }
  const moteGeo = new THREE.BufferGeometry();
  moteGeo.setAttribute('position', new THREE.BufferAttribute(motePos, 3));
  const motes = new THREE.Points(
    moteGeo,
    new THREE.PointsMaterial({
      map: glowTex,
      color: '#ffe2b0',
      size: 0.14,
      transparent: true,
      opacity: 0.42,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
      sizeAttenuation: true,
    }),
  );
  motes.frustumCulled = false;
  group.add(motes);

  let innerOpen = 0;
  let innerTarget = 0;
  const hall: HingeHall = {
    group,
    setDial(mark: DialMark): void {
      for (const m of DIAL_MARKS) {
        const mat = markMats[m];
        if (mat) mat.emissiveIntensity = m === mark ? 2.6 : 0.3;
      }
      pointer.userData.target = MARK_ANGLES[mark];
      innerTarget = isLabRoom(mark) ? 1 : 0;
    },
    setBackDoor(tag: string, layer: string, open: boolean): void {
      if (tag === backTag && layer === backLayer && open === backOpen) return;
      backTag = tag;
      backLayer = layer;
      backOpen = open;
      drawBackBoard();
      backTex.needsUpdate = true;
      (backThreshold.material as THREE.MeshStandardMaterial).emissiveIntensity = open ? 1.5 : 0.2;
    },
    setLock(sockets: Partial<Record<Zone, boolean>>, keys: Partial<Record<Zone, boolean>>, solved: boolean): void {
      for (const z of ['modern', 'scifi', 'fantasy'] as Zone[]) {
        const sm = socketMats[z];
        if (sm) sm.emissiveIntensity = sockets[z] ? 2.2 : 0.15;
        keyMats[z].emissiveIntensity = keys[z] || solved ? 2.4 : 0.35;
      }
    },
    update(timeSec: number, dt: number): void {
      for (const fn of anim) fn(timeSec);
      const target = (pointer.userData.target as number | undefined) ?? 0;
      let diff = target - pointer.rotation.y;
      diff = Math.atan2(Math.sin(diff), Math.cos(diff));
      pointer.rotation.y += diff * Math.min(1, dt * 6 + 0.02);
      innerOpen += (innerTarget - innerOpen) * Math.min(1, dt * 5 + 0.02);
      for (const l of innerLeaves) l.pivot.rotation.y = l.side * 1.2 * innerOpen;
      (innerGlow.material as THREE.MeshBasicMaterial).opacity = 0.9 * innerOpen;
      innerGlow.visible = innerOpen > 0.02;
      for (let i = 0; i < moteCount; i++) {
        const ph = motePhase[i];
        motePos[i * 3] = moteBase[i * 3] + Math.sin(timeSec * 0.35 + ph) * 0.5;
        motePos[i * 3 + 1] = moteBase[i * 3 + 1] + Math.sin(timeSec * 0.6 + ph * 1.7) * 0.3;
        motePos[i * 3 + 2] = moteBase[i * 3 + 2] + Math.cos(timeSec * 0.3 + ph * 1.3) * 0.5;
      }
      moteGeo.attributes.position.needsUpdate = true;
    },
  };
  hall.setDial('modern');
  pointer.rotation.y = 0;
  return hall;
}

// ----- The Hinge front in town: one footprint, three skins (the three fronts) -----

interface FrontStyle {
  wall: string;
  trim: string;
  frame: string;
  roof: string;
  door: string;
  staff: string;
  glow: string;
  window: string;
  step: string;
  signBg: string;
  signFg: string;
  signAccent: string;
  signGlow: number;
  main: string;
  sub: string;
}

const FRONT_STYLE: Record<Zone, FrontStyle> = {
  modern: {
    wall: '#b58c6d',
    trim: '#e6dcc8',
    frame: '#4c4438',
    roof: '#4b4a46',
    door: '#3f5148',
    staff: '#6b6f75',
    glow: '#ffd28a',
    window: '#ffcf8a',
    step: '#8a857c',
    signBg: '#f2e7d0',
    signFg: '#7a1f1c',
    signAccent: '#7a1f1c',
    signGlow: 0.18,
    main: 'MARROW HOUSE FREE CLINIC',
    sub: 'No one is turned away.',
  },
  scifi: {
    wall: '#1c3155',
    trim: '#3fe6ff',
    frame: '#0d1c33',
    roof: '#0e1c36',
    door: '#0b1a30',
    staff: '#223a5c',
    glow: '#5fe6ff',
    window: '#5fe6ff',
    step: '#14263c',
    signBg: '#071426',
    signFg: '#7fe9ff',
    signAccent: '#3fe6ff',
    signGlow: 1.0,
    main: 'MARROW RECLAMATION · WARD NINE',
    sub: 'Licensed Kestrel contractor',
  },
  fantasy: {
    wall: '#9a8a66',
    trim: '#f0c96a',
    frame: '#4a3524',
    roof: '#7a3f2e',
    door: '#4a3524',
    staff: '#5a4028',
    glow: '#ffc46a',
    window: '#ffc46a',
    step: '#6a5e4a',
    signBg: '#2a1c12',
    signFg: '#ffd88a',
    signAccent: '#8a6a32',
    signGlow: 0.35,
    main: 'HOSPICE OF SAINT LAZARUS',
    sub: 'Brother Lazarus · all are welcome',
  },
};

export function buildHingeFront(zone: Zone): THREE.Group {
  const g = new THREE.Group();
  const st = FRONT_STYLE[zone];
  const cx = HINGE_FRONT.x;
  const cz = HINGE_FRONT.z;
  const w = HINGE_SIZE.w;
  const d = HINGE_SIZE.d;
  const front = cz + d / 2;

  const solid = (mesh: THREE.Mesh): THREE.Mesh => {
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    g.add(mesh);
    return mesh;
  };
  const box = (bw: number, bh: number, bd: number, mat: THREE.Material, x: number, y: number, z: number): THREE.Mesh => {
    const m = new THREE.Mesh(new THREE.BoxGeometry(bw, bh, bd), mat);
    m.position.set(x, y, z);
    return solid(m);
  };
  const glowMat = (color: string, intensity: number): THREE.MeshStandardMaterial =>
    new THREE.MeshStandardMaterial({ color, emissive: color, emissiveIntensity: intensity, roughness: 0.4 });
  const brass = std('#c9973f', { roughness: 0.32, metalness: 0.78 });

  // Base and body.
  box(
    w + 0.4,
    0.42,
    d + 0.4,
    std(zone === 'scifi' ? '#0c1a2e' : zone === 'fantasy' ? '#6a5e4a' : '#7c756b', { roughness: 0.9 }),
    cx,
    0.21,
    cz,
  );
  const bodyH = 4.55;
  box(
    w,
    bodyH,
    d,
    std(st.wall, { roughness: zone === 'scifi' ? 0.5 : 0.88, metalness: zone === 'scifi' ? 0.4 : 0.05 }),
    cx,
    0.42 + bodyH / 2,
    cz,
  );
  const topY = 0.42 + bodyH;
  box(w + 0.2, 0.2, d + 0.2, std(st.trim, { metalness: zone === 'scifi' ? 0.4 : 0.2, roughness: zone === 'scifi' ? 0.4 : 0.7 }), cx, topY - 0.5, cz);

  // Roof.
  if (zone === 'fantasy') {
    box(w + 0.7, 0.16, d + 0.7, std('#5a4630', { roughness: 0.88 }), cx, topY + 0.06, cz);
    const roof = new THREE.Mesh(new THREE.ConeGeometry(1, 1, 4), std(st.roof, { roughness: 0.85 }));
    roof.rotation.y = Math.PI / 4;
    roof.scale.set(w * 1.05, 2.3, d * 1.15);
    roof.position.set(cx, topY + 0.14 + 1.15, cz);
    solid(roof);
    box(0.5, 1.1, 0.5, std('#7a6a5a', { roughness: 0.9 }), cx - w * 0.28, topY + 1.9, cz - 0.4);
    // Timber beams on the facade.
    for (const bx of [cx - w / 2 + 0.12, cx + w / 2 - 0.12, cx - 0.15]) {
      box(0.16, bodyH, 0.14, std('#4a3524', { roughness: 0.86 }), bx, 0.42 + bodyH / 2, front + 0.02);
    }
    box(w, 0.16, 0.14, std('#4a3524', { roughness: 0.86 }), cx, 2.98, front + 0.02);
  } else {
    box(w + 0.45, 0.24, d + 0.45, std(st.roof, { roughness: 0.7, metalness: 0.2 }), cx, topY + 0.12, cz);
    box(w * 0.35, 0.5, d * 0.3, std(st.roof, { roughness: 0.7, metalness: 0.2 }), cx - w * 0.2, topY + 0.5, cz - 0.3);
    if (zone === 'scifi') {
      box(w + 0.2, 0.07, 0.07, glowMat('#3fe6ff', 1.8), cx, topY - 0.36, front + 0.11);
    }
  }

  // Signboard.
  const signTex = makeLabelTexture(
    [
      { text: st.main, size: 58, color: st.signFg },
      { text: st.sub, size: 30, color: st.signFg, italic: true, bold: false },
    ],
    1200,
    300,
    st.signBg,
    st.signAccent,
  );
  box(4.95, 1.55, 0.1, std(st.frame, { roughness: 0.72 }), cx - 0.35, 3.86, front + 0.02);
  const sign = new THREE.Mesh(
    new THREE.PlaneGeometry(4.7, 1.18),
    new THREE.MeshStandardMaterial({
      map: signTex,
      emissiveMap: signTex,
      emissive: '#ffffff',
      emissiveIntensity: st.signGlow,
      roughness: 0.75,
    }),
  );
  sign.position.set(cx - 0.35, 3.86, front + 0.09);
  g.add(sign);

  // Public door (left), step, and two lit windows.
  const pubX = cx - 1.05;
  box(1.25, 2.25, 0.14, std(st.frame, { roughness: 0.7 }), pubX, 1.55, front + 0.04);
  box(1.0, 2.05, 0.12, std(st.door, { roughness: 0.7, metalness: zone === 'scifi' ? 0.4 : 0.1 }), pubX, 1.48, front + 0.1);
  box(0.36, 0.52, 0.08, glowMat(st.window, zone === 'scifi' ? 1.9 : 1.3), pubX, 1.96, front + 0.17);
  box(1.85, 0.14, 0.95, std(st.step, { roughness: 0.9 }), pubX, 0.07, front + 0.55);
  for (const wx of [cx - 2.35, cx + 0.48]) {
    box(0.82, 1.04, 0.1, std(st.frame, { roughness: 0.7 }), wx, 1.76, front + 0.04);
    box(0.66, 0.88, 0.1, glowMat(st.window, zone === 'scifi' ? 1.6 : 1.05), wx, 1.76, front + 0.09);
    box(0.05, 0.88, 0.12, std(st.frame, { roughness: 0.7 }), wx, 1.76, front + 0.1);
    box(0.66, 0.05, 0.12, std(st.frame, { roughness: 0.7 }), wx, 1.76, front + 0.1);
  }

  // Staff door (looks like a supply closet): the way into the Hinge (H2).
  const sx = HINGE_STAFF_DOOR.x;
  box(1.12, 2.14, 0.16, std(zone === 'scifi' ? '#0b1728' : '#2a211a', { roughness: 0.75, metalness: 0.3 }), sx, 1.42, front + 0.03);
  box(0.9, 1.95, 0.12, std(st.staff, { roughness: 0.75, metalness: zone === 'scifi' ? 0.45 : 0.1 }), sx, 1.3, front + 0.09);
  box(0.08, 0.16, 0.05, brass, sx + 0.3, 1.25, front + 0.16);
  const sealTex = makeSealTexture();
  const seal = new THREE.Mesh(
    new THREE.PlaneGeometry(0.62, 0.62),
    new THREE.MeshStandardMaterial({
      map: sealTex,
      transparent: true,
      emissive: '#ffffff',
      emissiveMap: sealTex,
      emissiveIntensity: 0.3,
      roughness: 0.6,
    }),
  );
  seal.position.set(sx, 2.62, front + 0.12);
  g.add(seal);
  const supplyTex = makeLabelTexture([{ text: 'SUPPLY', size: 54, color: '#e6d6b0' }], 256, 96, '#241a12', '#6b4a22');
  const supply = new THREE.Mesh(new THREE.PlaneGeometry(0.72, 0.27), new THREE.MeshBasicMaterial({ map: supplyTex }));
  supply.position.set(sx, 3.06, front + 0.12);
  g.add(supply);
  box(0.86, 0.035, 0.08, glowMat(st.glow, 1.5), sx, 0.31, front + 0.15);

  // Door light and a small glow over the seal.
  const lamp = new THREE.PointLight(st.glow, zone === 'scifi' ? 16 : 14, 9, 2);
  lamp.position.set(pubX, 2.3, front + 1.1);
  g.add(lamp);
  const sealGlow = new THREE.Sprite(
    new THREE.SpriteMaterial({
      map: makeGlowTexture('rgba(255,255,255,1)', 'rgba(255,255,255,0.4)'),
      color: st.glow,
      transparent: true,
      opacity: 0.38,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
    }),
  );
  sealGlow.position.set(sx, 2.62, front + 0.3);
  sealGlow.scale.set(1.6, 1.6, 1);
  g.add(sealGlow);

  if (zone === 'fantasy') {
    // Lantern post beside the public door.
    const px = cx - w / 2 + 0.35;
    const pz = front + 1.15;
    const post = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.09, 2.4, 8), std('#3a2a1c', { roughness: 0.8 }));
    post.position.set(px, 1.2, pz);
    solid(post);
    const orb = new THREE.Mesh(new THREE.SphereGeometry(0.16, 12, 10), glowMat('#ffc46a', 2.2));
    orb.position.set(px, 2.5, pz);
    g.add(orb);
  }

  // Pass 3: forecourt paving, planters, bench and a lamp over the signboard.
  const pave = std(zone === 'scifi' ? '#132a44' : zone === 'fantasy' ? '#7a6a50' : '#9a958b', { roughness: 0.9 });
  box(5.6, 0.05, 2.3, pave, cx, 0.03, front + 1.25).castShadow = false;
  const planterCols = zone === 'scifi' ? ['#1fae86', '#2bd0a0'] : zone === 'fantasy' ? ['#4f9440', '#f0c96a'] : ['#4f8f48', '#e58aa0'];
  const boxCol = zone === 'scifi' ? '#1a3248' : zone === 'fantasy' ? '#5a4630' : '#6a655d';
  for (const dx of [-2.55, 2.62]) {
    box(0.62, 0.46, 0.62, std(boxCol, { roughness: 0.9 }), cx + dx, 0.25, front + 0.95);
    const shrub = new THREE.Mesh(new THREE.SphereGeometry(0.27, 10, 8), std(planterCols[0], { roughness: 0.9 }));
    shrub.position.set(cx + dx, 0.66, front + 0.95);
    shrub.scale.set(1, 0.9, 1);
    solid(shrub);
    for (let k = 0; k < 3; k++) {
      const fl = new THREE.Mesh(new THREE.SphereGeometry(0.065, 6, 5), glowMat(planterCols[1], 0.4));
      fl.position.set(cx + dx + (k - 1) * 0.18, 0.86, front + 0.95 + (k % 2 === 0 ? 0.1 : -0.1));
      g.add(fl);
    }
  }
  const benchWood = std(zone === 'scifi' ? '#2b4a63' : '#6b4a2e', { roughness: 0.8 });
  box(1.4, 0.09, 0.44, benchWood, cx + 0.05, 0.46, front + 0.85);
  box(1.4, 0.4, 0.07, benchWood, cx + 0.05, 0.68, front + 1.05);
  for (const dx of [-0.55, 0.55]) box(0.08, 0.44, 0.4, std('#2f353c', { roughness: 0.55, metalness: 0.45 }), cx + 0.05 + dx, 0.23, front + 0.85);
  box(1.2, 0.05, 0.4, std('#2f353c', { roughness: 0.5, metalness: 0.45 }), cx - 0.35, 4.74, front + 0.34);
  box(1.0, 0.04, 0.16, glowMat(st.glow, zone === 'scifi' ? 1.9 : 1.3), cx - 0.35, 4.69, front + 0.34).castShadow = false;

  return g;
}
