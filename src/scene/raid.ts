import * as THREE from 'three';
import {
  LOOT_META,
  RAID_COVER,
  RAID_DOORS,
  RAID_EXITS,
  RAID_GATES,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_REACTOR,
  RAID_VENTS,
  RAID_WALLS,
  type CoverKind,
  type RaidCover,
  type RaidDoor,
  type RaidGate,
} from '../data/raid';
import type { HeavyExitState, RaidExitId, RaidParkedMecha, RaidPhase } from '../game/raid';
import type { MoveMode } from '../data/raid';

// Greybox depot map view (planning/27-raid-slice-handoff.md, step 2).
// Shapes and flat colours only. All numbers come from src/data/raid.ts.

export interface RaidViewState {
  mode: MoveMode;
  x: number;
  z: number;
  facing: number;
  parked: RaidParkedMecha | null;
  oldMecha: { started: boolean; boarded: boolean };
  startProgress: number; // 0..1 while the old mecha start hold is running
  call: { exitId: RaidExitId; progress: number } | null;
  heavyState: HeavyExitState;
  taken: Record<string, true>;
  phase: RaidPhase;
}

export interface RaidView {
  group: THREE.Group;
  update(timeSec: number, dt: number, s: RaidViewState): void;
}

const GREY_WALL = '#6b6e73';
const GREY_DARK = '#43464b';
const BROWN_ROOM = '#6a5340';
const BROWN_LOW = '#4a3a2e';

function rng(seed: number): () => number {
  let a = seed >>> 0;
  return () => {
    a |= 0;
    a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

function mesh(geo: THREE.BufferGeometry, mat: THREE.Material, x: number, y: number, z: number): THREE.Mesh {
  const m = new THREE.Mesh(geo, mat);
  m.position.set(x, y, z);
  m.castShadow = true;
  m.receiveShadow = true;
  return m;
}

function buildMecha(color: string, emissive: number): THREE.Group {
  const g = new THREE.Group();
  const body = new THREE.MeshStandardMaterial({ color, emissive: color, emissiveIntensity: emissive, roughness: 0.55, metalness: 0.25 });
  const dark = new THREE.MeshStandardMaterial({ color: '#3a3f45', roughness: 0.7, metalness: 0.3 });
  const visor = new THREE.MeshStandardMaterial({ color: '#ffe08a', emissive: '#ffb347', emissiveIntensity: 1.2, roughness: 0.4 });
  for (const sx of [-0.72, 0.72]) {
    g.add(mesh(new THREE.CylinderGeometry(0.36, 0.42, 1.9, 10), dark, sx, 1.05, 0));
    g.add(mesh(new THREE.BoxGeometry(0.95, 0.36, 1.35), dark, sx, 0.18, 0.15));
  }
  g.add(mesh(new THREE.BoxGeometry(2.2, 1.7, 1.9), body, 0, 2.75, 0));
  g.add(mesh(new THREE.BoxGeometry(1.05, 0.65, 1.0), body, 0, 3.85, 0.2));
  g.add(mesh(new THREE.BoxGeometry(0.7, 0.16, 0.12), visor, 0, 3.88, 0.72));
  for (const sx of [-1, 1]) {
    g.add(mesh(new THREE.BoxGeometry(0.65, 0.45, 1.0), body, sx * 1.28, 3.35, 0));
    g.add(mesh(new THREE.CapsuleGeometry(0.3, 1.2, 4, 10), body, sx * 1.5, 2.45, 0.05));
  }
  g.add(mesh(new THREE.BoxGeometry(0.36, 0.36, 1.25), dark, 1.5, 2.25, 0.75));
  return g;
}

export function buildRaid(shadowSize = 2048): RaidView {
  const group = new THREE.Group();

  const M = {
    ground: new THREE.MeshStandardMaterial({ color: '#3a3c41', roughness: 0.95, metalness: 0.02 }),
    road: new THREE.MeshStandardMaterial({ color: '#232428', roughness: 0.92, metalness: 0.02 }),
    wall: new THREE.MeshStandardMaterial({ color: GREY_WALL, roughness: 0.88, metalness: 0.05 }),
    wallDark: new THREE.MeshStandardMaterial({ color: GREY_DARK, roughness: 0.88, metalness: 0.08 }),
    room: new THREE.MeshStandardMaterial({ color: BROWN_ROOM, roughness: 0.9, metalness: 0.02 }),
    roomDark: new THREE.MeshStandardMaterial({ color: '#4c3a2c', roughness: 0.9, metalness: 0.02 }),
    vent: new THREE.MeshStandardMaterial({ color: BROWN_LOW, roughness: 0.9, metalness: 0.02 }),
    gatePillar: new THREE.MeshStandardMaterial({ color: '#55585d', roughness: 0.8, metalness: 0.15 }),
    gateBar: new THREE.MeshStandardMaterial({ color: '#b9932f', roughness: 0.65, metalness: 0.2 }),
    crate: new THREE.MeshStandardMaterial({ color: '#8a6a3f', roughness: 0.9, metalness: 0.02 }),
    crateDark: new THREE.MeshStandardMaterial({ color: '#6f5532', roughness: 0.9, metalness: 0.02 }),
    tank: new THREE.MeshStandardMaterial({ color: '#7b8085', roughness: 0.6, metalness: 0.35 }),
    pipe: new THREE.MeshStandardMaterial({ color: '#3b3129', roughness: 0.8, metalness: 0.2 }),
    tower: new THREE.MeshStandardMaterial({ color: '#7b7f85', roughness: 0.85, metalness: 0.08 }),
    dummy: new THREE.MeshStandardMaterial({ color: '#8b9298', roughness: 0.6, metalness: 0.3 }),
    old: new THREE.MeshStandardMaterial({ color: '#5f6d67', roughness: 0.6, metalness: 0.3 }),
  };

  // ----- Ground, ring road, lights -----
  const ground = mesh(new THREE.PlaneGeometry(120, 120), M.ground, 0, 0, 0);
  ground.rotation.x = -Math.PI / 2;
  ground.castShadow = false;
  group.add(ground);

  const road = mesh(new THREE.RingGeometry(44, 48, 64), M.road, 0, 0.02, 0);
  road.rotation.x = -Math.PI / 2;
  road.castShadow = false;
  group.add(road);

  const grid = new THREE.GridHelper(120, 24, 0x62646a, 0x4e5056);
  grid.position.y = 0.015;
  const gridMat = grid.material as THREE.LineBasicMaterial;
  gridMat.transparent = true;
  gridMat.opacity = 0.35;
  group.add(grid);

  const hemi = new THREE.HemisphereLight(0xd8cfc0, 0x3a342e, 1.3);
  group.add(hemi);
  const sun = new THREE.DirectionalLight(0xffe0bc, 2.5);
  sun.position.set(38, 46, 34);
  sun.castShadow = true;
  sun.shadow.mapSize.set(shadowSize, shadowSize);
  sun.shadow.camera.near = 1;
  sun.shadow.camera.far = 180;
  sun.shadow.camera.left = -70;
  sun.shadow.camera.right = 70;
  sun.shadow.camera.top = 70;
  sun.shadow.camera.bottom = -70;
  sun.shadow.bias = -0.0008;
  group.add(sun);
  group.add(sun.target);

  // ----- Walls -----
  for (const w of RAID_WALLS) {
    const tone = w.tone ?? 'depot';
    const h = w.h ?? (tone === 'room' ? 3.2 : 5);
    const t = w.t ?? (tone === 'room' ? 0.6 : 0.8);
    const horizontal = w.z1 === w.z2;
    const len = horizontal ? Math.abs(w.x2 - w.x1) : Math.abs(w.z2 - w.z1);
    const mat = tone === 'room' ? M.room : M.wall;
    const m = mesh(
      horizontal ? new THREE.BoxGeometry(len, h, t) : new THREE.BoxGeometry(t, h, len),
      mat,
      (w.x1 + w.x2) / 2,
      h / 2,
      (w.z1 + w.z2) / 2,
    );
    group.add(m);
  }

  // ----- Small door frames (wall with door: 2 posts + lintel) -----
  const doorFrame = (d: RaidDoor): void => {
    const tone = d.tone ?? 'depot';
    const h = d.h ?? (tone === 'room' ? 3.2 : 5);
    const t = tone === 'room' ? 0.6 : 0.8;
    const doorH = 2.2;
    const mat = tone === 'room' ? M.room : M.wall;
    const dark = tone === 'room' ? M.roomDark : M.wallDark;
    const lintelY = doorH + (h - doorH) / 2;
    if (d.along === 'z') {
      group.add(mesh(new THREE.BoxGeometry(t, h - doorH, d.width), mat, d.x, lintelY, d.z));
      for (const sz of [-1, 1]) {
        group.add(mesh(new THREE.BoxGeometry(t + 0.08, doorH, 0.2), dark, d.x, doorH / 2, d.z + sz * (d.width / 2 - 0.1)));
      }
    } else {
      group.add(mesh(new THREE.BoxGeometry(d.width, h - doorH, t), mat, d.x, lintelY, d.z));
      for (const sx of [-1, 1]) {
        group.add(mesh(new THREE.BoxGeometry(0.2, doorH, t + 0.08), dark, d.x + sx * (d.width / 2 - 0.1), doorH / 2, d.z));
      }
    }
  };
  for (const d of RAID_DOORS) doorFrame(d);

  // ----- Wide gates (2 pillars + top bar) -----
  const wideGate = (g: RaidGate): void => {
    const h = g.h ?? 5;
    const pilW = 0.7;
    const pilD = 1.0;
    const barH = 0.7;
    const half = g.width / 2 + pilW / 2;
    if (g.along === 'x') {
      for (const sx of [-1, 1]) group.add(mesh(new THREE.BoxGeometry(pilW, h, pilD), M.gatePillar, g.x + sx * half, h / 2, g.z));
      group.add(mesh(new THREE.BoxGeometry(g.width + pilW * 2 + 0.4, barH, pilD + 0.2), M.gateBar, g.x, h - barH / 2, g.z));
    } else {
      for (const sz of [-1, 1]) group.add(mesh(new THREE.BoxGeometry(pilD, h, pilW), M.gatePillar, g.x, h / 2, g.z + sz * half));
      group.add(mesh(new THREE.BoxGeometry(pilD + 0.2, barH, g.width + pilW * 2 + 0.4), M.gateBar, g.x, h - barH / 2, g.z));
    }
  };
  for (const g of RAID_GATES) wideGate(g);

  // ----- Vents (low tunnel: 2 side cubes + top cube) -----
  for (const v of RAID_VENTS) {
    const len = Math.abs(v.z2 - v.z1);
    const zc = (v.z1 + v.z2) / 2;
    for (const sx of [-1, 1]) group.add(mesh(new THREE.BoxGeometry(0.5, 2.2, len), M.vent, v.x + sx * 1.2, 1.1, zc));
    group.add(mesh(new THREE.BoxGeometry(3.2, 0.35, len), M.vent, v.x, 2.35, zc));
  }

  // ----- Cover pieces from the 12-piece kit -----
  const buildCover = (c: RaidCover, index: number): void => {
    const rnd = rng(9001 + index * 131);
    const g = new THREE.Group();
    g.position.set(c.x, 0, c.z);
    g.rotation.y = c.rot ?? 0;
    const kind: CoverKind = c.kind;

    if (kind === 'crates') {
      const sizes = [0.95, 1.05, 0.85, 1.0, 0.9];
      const spots: Array<[number, number, number, number]> = [
        [-0.45, 0.48, 0.1, 0.12],
        [0.5, 0.42, -0.15, -0.2],
        [0.02, 1.25, 0.05, 0.32],
        [-0.35, 0.4, 0.66, -0.28],
        [0.5, 1.05, 0.35, 0.5],
      ];
      for (let i = 0; i < 4; i++) {
        const s = sizes[i];
        const [px, py, pz, ry] = spots[i];
        const cube = mesh(new THREE.BoxGeometry(s, s, s), i % 2 ? M.crateDark : M.crate, px, py + (i === 3 ? 0 : 0), pz);
        cube.rotation.y = ry;
        g.add(cube);
      }
    } else if (kind === 'tank') {
      const tank = mesh(new THREE.CylinderGeometry(1.05, 1.05, 3.8, 16), M.tank, 0, 1.45, 0);
      tank.rotation.z = Math.PI / 2;
      g.add(tank);
      for (const sx of [-1.1, 1.1]) g.add(mesh(new THREE.BoxGeometry(0.45, 1.0, 1.9), M.wallDark, sx, 0.5, 0));
    } else if (kind === 'pipe') {
      const len = c.w ?? 6;
      const pipe = mesh(new THREE.CylinderGeometry(0.42, 0.42, len, 12), M.pipe, 0, 0.55, 0);
      pipe.rotation.z = Math.PI / 2;
      g.add(pipe);
    } else if (kind === 'brokenWall') {
      const chunks: Array<[number, number, number, number, number, number]> = [
        [-1.0, 1.2, 0.0, 0.9, 2.4, 0.14],
        [0.0, 0.9, 0.1, 1.0, 1.8, -0.22],
        [0.95, 0.7, -0.05, 0.75, 1.4, 0.35],
        [0.2, 0.35, 0.5, 0.9, 0.7, 0.6],
      ];
      for (const [px, py, pz, sx, sy, rz] of chunks) {
        const chunk = mesh(new THREE.BoxGeometry(sx, sy, 0.75), M.wall, px, py, pz);
        chunk.rotation.z = rz;
        chunk.rotation.y = (rnd() - 0.5) * 0.3;
        g.add(chunk);
      }
    } else if (kind === 'tower') {
      g.add(mesh(new THREE.CylinderGeometry(1.4, 1.7, 12, 16), M.tower, 0, 6, 0));
      g.add(mesh(new THREE.BoxGeometry(2.4, 1.2, 2.4), M.wallDark, 0, 12.6, 0));
      const beacon = new THREE.Mesh(new THREE.SphereGeometry(0.32, 10, 8), new THREE.MeshStandardMaterial({ color: '#ff5a4a', emissive: '#ff3a2a', emissiveIntensity: 1.6 }));
      beacon.position.set(0, 13.5, 0);
      g.add(beacon);
    } else if (kind === 'mechaDummy') {
      const mecha = buildMecha('#8b9298', 0.05);
      mecha.traverse((o) => {
        if (o instanceof THREE.Mesh) o.material = M.dummy;
      });
      g.add(mecha);
    } else if (kind === 'ramp') {
      const w = c.w ?? 4.4;
      const d = c.d ?? 2.4;
      const rise = 3.4;
      const len = Math.hypot(w, rise) + 0.4;
      const ramp = mesh(new THREE.BoxGeometry(len, 0.28, d), M.wall, 0, rise / 2, 0);
      ramp.rotation.z = Math.atan2(rise, w);
      g.add(ramp);
    } else if (kind === 'catwalk') {
      const w = c.w ?? 10;
      const d = c.d ?? 2.4;
      const deckH = c.h ?? 3.6;
      g.add(mesh(new THREE.BoxGeometry(w, 0.25, d), M.wallDark, 0, deckH, 0));
      for (const sz of [-1, 1]) {
        g.add(mesh(new THREE.BoxGeometry(w, 0.08, 0.08), M.gateBar, 0, deckH + 1.0, sz * (d / 2 - 0.06)));
        for (const sx of [-1, 1]) g.add(mesh(new THREE.BoxGeometry(0.08, 1.0, 0.08), M.gateBar, sx * (w / 2 - 0.06), deckH + 0.5, sz * (d / 2 - 0.06)));
        for (const sx of [-1, 1]) g.add(mesh(new THREE.BoxGeometry(0.22, deckH, 0.22), M.wallDark, sx * (w / 2 - 0.3), deckH / 2, sz * (d / 2 - 0.3)));
      }
    }
    group.add(g);
  };
  RAID_COVER.forEach((c, i) => buildCover(c, i));

  // ----- Reactor core (white glow) -----
  const reactorMat = new THREE.MeshStandardMaterial({ color: '#ffffff', emissive: '#eaf6ff', emissiveIntensity: 2.0, roughness: 0.25 });
  const reactorBase = mesh(new THREE.CylinderGeometry(2.1, 2.4, 0.4, 20), M.wallDark, RAID_REACTOR.x, 0.2, RAID_REACTOR.z);
  group.add(reactorBase);
  const reactorCore = mesh(new THREE.BoxGeometry(2.6, 2.8, 2.6), reactorMat, RAID_REACTOR.x, 1.9, RAID_REACTOR.z);
  group.add(reactorCore);
  const reactorRingMat = new THREE.MeshBasicMaterial({ color: '#bfe9ff' });
  const reactorRing = new THREE.Mesh(new THREE.TorusGeometry(2.5, 0.07, 8, 40), reactorRingMat);
  reactorRing.rotation.x = Math.PI / 2;
  reactorRing.position.set(RAID_REACTOR.x, 3.45, RAID_REACTOR.z);
  group.add(reactorRing);
  const reactorLight = new THREE.PointLight(0xdfeeff, 90, 34, 2);
  reactorLight.position.set(RAID_REACTOR.x, 3.4, RAID_REACTOR.z);
  group.add(reactorLight);

  // ----- Loot boxes -----
  interface LootVisual {
    id: string;
    mesh: THREE.Mesh;
    mat: THREE.MeshStandardMaterial;
    baseY: number;
    fuel: boolean;
    seed: number;
  }
  const lootVisuals: LootVisual[] = [];
  RAID_LOOT.forEach((spot, i) => {
    const meta = LOOT_META[spot.kind];
    const size = spot.kind === 'common' ? 0.5 : spot.kind === 'rare' ? 0.58 : spot.kind === 'fuel' ? 0.7 : 0.92;
    const h = spot.kind === 'heavy' ? 0.72 : size;
    const mat = new THREE.MeshStandardMaterial({
      color: meta.color,
      emissive: meta.color,
      emissiveIntensity: spot.kind === 'fuel' ? 1.9 : spot.kind === 'rare' ? 0.85 : 0.6,
      roughness: 0.4,
      metalness: 0.1,
    });
    const baseY = h / 2;
    const cube = mesh(new THREE.BoxGeometry(size, h, size), mat, spot.x, baseY, spot.z);
    group.add(cube);
    if (spot.kind === 'fuel') {
      const l = new THREE.PointLight(0xffffff, 14, 9, 2);
      l.position.set(spot.x, 1.2, spot.z);
      group.add(l);
    }
    lootVisuals.push({ id: spot.id, mesh: cube, mat, baseY, fuel: spot.kind === 'fuel', seed: i });
  });

  // ----- Exits -----
  interface ExitVisual {
    id: RaidExitId;
    kind: 'small' | 'heavy';
    frameMats: THREE.MeshStandardMaterial[];
    glowMat: THREE.MeshStandardMaterial;
    ringMat: THREE.MeshBasicMaterial;
    beam: THREE.Mesh;
    beamMat: THREE.MeshBasicMaterial;
    beacon: THREE.Mesh;
  }
  const exitVisuals: ExitVisual[] = [];
  const green = new THREE.Color('#2fd06a');
  const greenDim = new THREE.Color('#3a5a46');
  const stormRed = new THREE.Color('#c2493a');
  for (const ex of RAID_EXITS) {
    const g = new THREE.Group();
    g.position.set(ex.x, 0, ex.z);
    const frameMat = new THREE.MeshStandardMaterial({ color: '#1f6a45', emissive: '#2fd06a', emissiveIntensity: 0.5, roughness: 0.55, metalness: 0.25 });
    const glowMat = new THREE.MeshStandardMaterial({ color: '#7dffb0', emissive: '#2fd06a', emissiveIntensity: 1.6, roughness: 0.35 });
    const ringMat = new THREE.MeshBasicMaterial({ color: green });
    const beamMat = new THREE.MeshBasicMaterial({ color: '#7dffb0', transparent: true, opacity: 0.32, depthWrite: false });
    let beacon: THREE.Mesh;

    if (ex.kind === 'small') {
      const pad = mesh(new THREE.CylinderGeometry(2.4, 2.6, 0.14, 24), M.wallDark, 0, 0.07, 0);
      g.add(pad);
      const ring = new THREE.Mesh(new THREE.TorusGeometry(2.15, 0.08, 8, 40), ringMat);
      ring.rotation.x = Math.PI / 2;
      ring.position.y = 0.18;
      g.add(ring);
      // small green arch
      for (const sx of [-1, 1]) g.add(mesh(new THREE.BoxGeometry(0.28, 2.3, 0.28), frameMat, sx * 1.25, 1.15, -1.4));
      g.add(mesh(new THREE.BoxGeometry(2.9, 0.28, 0.28), frameMat, 0, 2.3, -1.4));
      beacon = mesh(new THREE.BoxGeometry(0.7, 0.7, 0.7), glowMat, 0, 1.5, -1.4);
      beacon.rotation.y = Math.PI / 4;
      g.add(beacon);
      const beam = new THREE.Mesh(new THREE.CylinderGeometry(0.6, 0.9, 26, 16, 1, true), beamMat);
      beam.position.y = 13;
      beam.visible = false;
      g.add(beam);
      group.add(g);
      exitVisuals.push({ id: ex.id, kind: 'small', frameMats: [frameMat], glowMat, ringMat, beam, beamMat, beacon });
    } else {
      // Heavy exit: wide green gate with a crane
      const pad = mesh(new THREE.BoxGeometry(9.4, 0.14, 6.4), M.wallDark, 0, 0.07, 0);
      g.add(pad);
      const ring = new THREE.Mesh(new THREE.TorusGeometry(4.2, 0.1, 8, 48), ringMat);
      ring.rotation.x = Math.PI / 2;
      ring.scale.set(1.05, 1, 0.72);
      ring.position.y = 0.2;
      g.add(ring);
      for (const sx of [-1, 1]) {
        g.add(mesh(new THREE.BoxGeometry(0.8, 6.4, 1.1), frameMat, sx * 4.9, 3.2, -2.4));
      }
      g.add(mesh(new THREE.BoxGeometry(11.0, 0.8, 1.3), frameMat, 0, 6.0, -2.4));
      beacon = mesh(new THREE.BoxGeometry(1.4, 0.8, 0.4), glowMat, 0, 5.4, -1.7);
      g.add(beacon);
      // Crane: post, arm, cable, hook
      g.add(mesh(new THREE.BoxGeometry(0.5, 9.0, 0.5), M.gateBar, 5.6, 4.5, -3.0));
      g.add(mesh(new THREE.BoxGeometry(7.0, 0.5, 0.5), M.gateBar, 2.2, 8.8, -3.0));
      g.add(mesh(new THREE.CylinderGeometry(0.06, 0.06, 2.6, 6), M.wallDark, -1.1, 7.3, -3.0));
      g.add(mesh(new THREE.BoxGeometry(0.5, 0.5, 0.5), M.gateBar, -1.1, 5.9, -3.0));
      const beam = new THREE.Mesh(new THREE.CylinderGeometry(0.9, 1.4, 30, 16, 1, true), beamMat);
      beam.position.y = 15;
      beam.visible = false;
      g.add(beam);
      group.add(g);
      exitVisuals.push({ id: ex.id, kind: 'heavy', frameMats: [frameMat], glowMat, ringMat, beam, beamMat, beacon });
    }
  }

  // ----- Old mecha in the old mech bay (alarm light when it starts) -----
  const oldMecha = buildMecha('#5f6d67', 0.04);
  oldMecha.position.set(RAID_OLD_MECHA.x, 0, RAID_OLD_MECHA.z);
  oldMecha.rotation.y = RAID_OLD_MECHA.rot;
  const alarmMat = new THREE.MeshStandardMaterial({ color: '#ffb347', emissive: '#ff7a1a', emissiveIntensity: 0.3, roughness: 0.4 });
  const alarm = new THREE.Mesh(new THREE.SphereGeometry(0.34, 12, 10), alarmMat);
  alarm.position.set(0, 4.45, 0);
  oldMecha.add(alarm);
  const alarmLight = new THREE.PointLight(0xff8a3a, 0, 26, 2);
  alarmLight.position.set(0, 4.6, 0);
  oldMecha.add(alarmLight);
  group.add(oldMecha);

  // ----- Avatar (blue) and a parked mecha group -----
  const avatar = new THREE.Group();
  const blue = '#3fa9ff';
  const footMat = new THREE.MeshStandardMaterial({ color: blue, emissive: blue, emissiveIntensity: 0.5, roughness: 0.4, metalness: 0.1 });
  const foot = new THREE.Group();
  const bodyMesh = mesh(new THREE.CapsuleGeometry(0.38, 0.95, 6, 14), footMat, 0, 0.86, 0);
  foot.add(bodyMesh);
  foot.add(mesh(new THREE.BoxGeometry(0.42, 0.16, 0.12), new THREE.MeshStandardMaterial({ color: '#d8f1ff', emissive: '#8fd4ff', emissiveIntensity: 1.1 }), 0, 1.34, 0.33));
  const footRing = new THREE.Mesh(new THREE.TorusGeometry(0.56, 0.045, 8, 30), new THREE.MeshBasicMaterial({ color: blue }));
  footRing.rotation.x = Math.PI / 2;
  footRing.position.y = 0.05;
  foot.add(footRing);
  const mechaAvatar = buildMecha(blue, 0.35);
  avatar.add(foot, mechaAvatar);
  group.add(avatar);

  const parkedGroup = buildMecha(blue, 0.25);
  parkedGroup.visible = false;
  group.add(parkedGroup);

  // ----- Per-frame update -----
  function update(timeSec: number, _dt: number, s: RaidViewState): void {
    // Avatar and parked mecha
    avatar.position.set(s.x, 0, s.z);
    avatar.rotation.y = s.facing;
    foot.visible = s.mode === 'foot' && (s.phase === 'active' || s.phase === 'escaped');
    mechaAvatar.visible = s.mode === 'mecha' && (s.phase === 'active' || s.phase === 'escaped');
    parkedGroup.visible = !!s.parked && s.phase === 'active';
    if (s.parked) {
      parkedGroup.position.set(s.parked.x, 0, s.parked.z);
      parkedGroup.rotation.y = s.parked.rot;
    }

    // Old mecha dummy: gone once boarded (it moves with the player)
    oldMecha.visible = !s.oldMecha.boarded;
    if (s.startProgress > 0) {
      const pulse = 0.5 + 0.5 * Math.sin(timeSec * 12);
      alarmMat.emissive.set('#ff7a1a');
      alarmMat.emissiveIntensity = 0.6 + pulse * 2.2;
      alarmLight.color.set('#ff8a3a');
      alarmLight.intensity = 25 + pulse * 45;
    } else if (s.oldMecha.started && !s.oldMecha.boarded) {
      const pulse = 0.5 + 0.5 * Math.sin(timeSec * 6);
      alarmMat.emissive.set('#ff3a2a');
      alarmMat.emissiveIntensity = 1.0 + pulse * 2.5;
      alarmLight.color.set('#ff3a2a');
      alarmLight.intensity = 30 + pulse * 60;
    } else {
      alarmMat.emissive.set('#ff7a1a');
      alarmMat.emissiveIntensity = 0.25;
      alarmLight.intensity = 0;
    }

    // Reactor pulse
    const rp = 0.5 + 0.5 * Math.sin(timeSec * 2.2);
    reactorMat.emissiveIntensity = 1.5 + rp * 1.0;
    reactorLight.intensity = 70 + rp * 45;
    reactorRing.rotation.z = timeSec * 0.6;

    // Loot bob, spin and fuel pulse
    for (const l of lootVisuals) {
      l.mesh.visible = !s.taken[l.id];
      if (!l.mesh.visible) continue;
      l.mesh.position.y = l.baseY + Math.sin(timeSec * 2.0 + l.seed * 0.7) * 0.07;
      l.mesh.rotation.y = timeSec * 0.5 + l.seed;
      if (l.fuel) l.mat.emissiveIntensity = 1.6 + 0.7 * Math.sin(timeSec * 3 + l.seed);
    }

    // Exits: colour and beam
    for (const ev of exitVisuals) {
      let color: THREE.Color;
      let glow: number;
      let open = false;
      if (s.phase !== 'active') {
        color = greenDim;
        glow = 0.2;
      } else if (ev.kind === 'small') {
        color = green;
        glow = 0.7;
        open = true;
      } else if (s.heavyState === 'open') {
        color = green;
        glow = 0.7;
        open = true;
      } else if (s.heavyState === 'storm') {
        color = stormRed;
        glow = 0.25;
      } else {
        color = greenDim;
        glow = 0.2;
      }
      const calling = s.call?.exitId === ev.id && s.phase === 'active';
      const blink = 0.5 + 0.5 * Math.sin(timeSec * (calling ? 8 : 2.5));
      ev.ringMat.color.copy(open ? color : color);
      ev.ringMat.color.multiplyScalar(calling ? 0.75 + blink * 0.45 : open ? 0.72 + blink * 0.28 : 0.85);
      for (const fm of ev.frameMats) {
        fm.emissive.copy(color);
        fm.emissiveIntensity = glow + (calling ? blink * 0.8 : 0);
      }
      ev.glowMat.emissive.copy(color);
      ev.glowMat.emissiveIntensity = 1.0 + (calling ? 1.0 + blink * 1.2 : open ? 0.4 + blink * 0.5 : 0.1);
      ev.beacon.rotation.y = timeSec * (calling ? 2.6 : 0.7);
      ev.beam.visible = calling;
      if (calling) ev.beamMat.opacity = 0.22 + 0.16 * blink;
    }
  }

  return { group, update };
}
