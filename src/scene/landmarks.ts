import * as THREE from 'three';
import type { Zone } from '../data/town';
import { BRIDGE_WORLD, LANDMARK_POS } from '../data/world';

interface LmStyle {
  stone: string;
  stoneDark: string;
  trim: string;
  door: string;
  glow: string;
  glow2: string;
  towerBody: string;
  towerGlass: string;
  towerTrim: string;
  dome: string;
  domeFrame: string;
  foliage: string;
  stall: [string, string, string];
  dock: string;
  cargo: [string, string, string];
  lighthouse: string;
  lighthouseBand: string;
  beam: string;
}

const STYLES: Record<Zone, LmStyle> = {
  modern: {
    stone: '#b8b0a0',
    stoneDark: '#8d8577',
    trim: '#5d4f3f',
    door: '#6f5a3a',
    glow: '#ffd28a',
    glow2: '#ffb347',
    towerBody: '#8fa6b8',
    towerGlass: '#cfe6f5',
    towerTrim: '#3f566a',
    dome: '#cfe9df',
    domeFrame: '#4f7a63',
    foliage: '#5fa35a',
    stall: ['#cf7a55', '#dba64b', '#7fa88a'],
    dock: '#b8946a',
    cargo: ['#c96a4d', '#4f86a8', '#d8b04a'],
    lighthouse: '#f2ede1',
    lighthouseBand: '#c9483d',
    beam: '#fff0b0',
  },
  scifi: {
    stone: '#152b4d',
    stoneDark: '#0e1e38',
    trim: '#3fe6ff',
    door: '#0b1a30',
    glow: '#3fe6ff',
    glow2: '#ff4fd8',
    towerBody: '#122847',
    towerGlass: '#2fd0ff',
    towerTrim: '#6fe6ff',
    dome: '#0f3d44',
    domeFrame: '#37f0c0',
    foliage: '#1fae86',
    stall: ['#ff4f9a', '#ffb347', '#36e6c4'],
    dock: '#16324f',
    cargo: ['#ff4f9a', '#2aa9dc', '#a56bff'],
    lighthouse: '#10243c',
    lighthouseBand: '#a56bff',
    beam: '#7fe9ff',
  },
  fantasy: {
    stone: '#8a7a58',
    stoneDark: '#6a5c42',
    trim: '#f0c96a',
    door: '#5a4428',
    glow: '#ffc46a',
    glow2: '#ff9a3c',
    towerBody: '#7d7258',
    towerGlass: '#9fd8b0',
    towerTrim: '#f0d27a',
    dome: '#3a5a44',
    domeFrame: '#8fd070',
    foliage: '#4f9a4a',
    stall: ['#c25a4a', '#d8a04a', '#7fae6a'],
    dock: '#6a5236',
    cargo: ['#a85a3a', '#8a7a3a', '#7a4a5a'],
    lighthouse: '#a89a7a',
    lighthouseBand: '#8a4a32',
    beam: '#ffe9a0',
  },
};

export interface LandmarkSet {
  group: THREE.Group;
  update(timeSec: number): void;
}

export function buildLandmarks(zone: Zone): LandmarkSet {
  const st = STYLES[zone];
  const pal = ZONE_LOOK[zone];
  const group = new THREE.Group();
  const anim: Array<(t: number) => void> = [];

  const std = (color: string, opts: Partial<THREE.MeshStandardMaterialParameters> = {}): THREE.MeshStandardMaterial =>
    new THREE.MeshStandardMaterial({ color, roughness: 0.82, metalness: 0.06, ...opts });
  const glow = (color: string, intensity = 2.2): THREE.MeshStandardMaterial =>
    new THREE.MeshStandardMaterial({
      color,
      emissive: color,
      emissiveIntensity: zone === 'scifi' ? intensity * 0.62 : intensity,
      roughness: 0.4,
    });
  const solid = (mesh: THREE.Mesh, parent: THREE.Object3D = group): THREE.Mesh => {
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    parent.add(mesh);
    return mesh;
  };
  const box = (
    w: number,
    h: number,
    d: number,
    material: THREE.Material,
    x: number,
    y: number,
    z: number,
    parent: THREE.Object3D = group,
  ): THREE.Mesh => {
    const mesh = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), material);
    mesh.position.set(x, y, z);
    return solid(mesh, parent);
  };
  const cyl = (
    rt: number,
    rb: number,
    h: number,
    material: THREE.Material,
    x: number,
    y: number,
    z: number,
    seg = 16,
    parent: THREE.Object3D = group,
  ): THREE.Mesh => {
    const mesh = new THREE.Mesh(new THREE.CylinderGeometry(rt, rb, h, seg), material);
    mesh.position.set(x, y, z);
    return solid(mesh, parent);
  };
  const orb = (r: number, material: THREE.Material, x: number, y: number, z: number, parent: THREE.Object3D = group): THREE.Mesh => {
    const mesh = new THREE.Mesh(new THREE.SphereGeometry(r, 14, 10), material);
    mesh.position.set(x, y, z);
    parent.add(mesh);
    return mesh;
  };

  // ---------------- L1 Old Bridge (walkable deck) ----------------
  {
    const b = BRIDGE_WORLD;
    const w = b.x2 - b.x1 + 0.5;
    const len = b.z2 - b.z1;
    const cx = (b.x1 + b.x2) / 2;
    const cz = (b.z1 + b.z2) / 2;
    const deckMat = std(zone === 'fantasy' ? st.stone : st.stoneDark, { roughness: 0.9 });
    box(w, 0.24, len, deckMat, cx, 0.1, cz);
    const railMat = std(zone === 'fantasy' ? st.stone : st.trim, { roughness: 0.7 });
    box(0.16, zone === 'fantasy' ? 0.85 : 0.55, len, railMat, b.x1 - 0.08, 0.45, cz);
    box(0.16, zone === 'fantasy' ? 0.85 : 0.55, len, railMat, b.x2 + 0.08, 0.45, cz);
    if (zone === 'scifi') {
      const strip = new THREE.MeshBasicMaterial({ color: '#6fe6ff' });
      box(0.07, 0.06, len - 0.4, strip, cx - 1.35, 0.24, cz, group);
      box(0.07, 0.06, len - 0.4, strip, cx + 1.35, 0.24, cz, group);
      const pink = new THREE.MeshBasicMaterial({ color: '#ff4fd8' });
      box(0.07, 0.05, len - 2.2, pink, cx, 0.24, cz, group);
    }
    // Bank pillars and lamps
    for (const ez of [b.z1 + 0.55, b.z2 - 0.55]) {
      for (const ex of [b.x1 - 0.35, b.x2 + 0.35]) {
        box(0.8, 1.3, 1.1, railMat, ex, 0.65, ez);
        cyl(0.07, 0.09, 1.7, railMat, ex, 2.1, ez);
        orb(0.19, glow(st.glow, zone === 'scifi' ? 3 : 2.2), ex, 3.0, ez);
      }
    }
    // Mid lamps
    for (const mz of [cz - 2.6, cz + 2.6]) {
      for (const mx of [b.x1 - 0.15, b.x2 + 0.15]) {
        cyl(0.05, 0.06, 1.5, railMat, mx, 1.1, mz);
        orb(0.14, glow(st.glow, zone === 'scifi' ? 3 : 2), mx, 1.95, mz);
      }
    }
  }

  // ---------------- L4 The Vault ----------------
  {
    const p = LANDMARK_POS.vault;
    const vx = p.x;
    const vz = p.z;
    const wall = std(st.stone, { roughness: 0.9 });
    const dark = std(st.stoneDark, { roughness: 0.85 });
    box(4.8, 4.8, 4.8, wall, vx, 2.45, vz);
    box(5.3, 0.35, 5.3, dark, vx, 4.95, vz);
    for (const [dx, dz] of [[-2.25, -2.25], [2.25, -2.25], [-2.25, 2.25], [2.25, 2.25]]) {
      box(0.65, 5.5, 0.65, dark, vx + dx, 2.75, vz + dz);
    }
    // Round front door, facing the city center (+Z)
    const doorMat = std(st.lighthouseBand, { metalness: 0.65, roughness: 0.35 });
    const door = new THREE.Mesh(new THREE.CylinderGeometry(1.45, 1.45, 0.32, 28), doorMat);
    door.rotation.x = Math.PI / 2;
    door.position.set(vx, 2.25, vz + 2.45);
    solid(door);
    const rim = new THREE.Mesh(new THREE.TorusGeometry(1.2, 0.12, 10, 32), glow(zone === 'modern' ? st.trim : st.trim, zone === 'modern' ? 0.4 : 2.4));
    rim.position.set(vx, 2.25, vz + 2.64);
    group.add(rim);
    for (let i = 0; i < 4; i++) {
      const spoke = new THREE.Mesh(new THREE.BoxGeometry(0.12, 2.3, 0.12), doorMat);
      spoke.position.set(vx, 2.25, vz + 2.64);
      spoke.rotation.z = (i * Math.PI) / 4;
      group.add(spoke);
    }
    orb(0.2, glow(st.glow, zone === 'scifi' ? 3 : 2), vx, 2.25, vz + 2.78);
    if (zone === 'scifi') {
      const neon = new THREE.MeshBasicMaterial({ color: '#3fe6ff' });
      box(0.1, 4.2, 0.1, neon, vx - 1.9, 2.6, vz + 2.48);
      box(0.1, 4.2, 0.1, neon, vx + 1.9, 2.6, vz + 2.48);
      box(4.0, 0.08, 0.08, neon, vx, 4.85, vz + 2.48);
    }
    if (zone === 'fantasy') {
      for (const dx of [-1.9, 1.9]) {
        box(0.5, 0.7, 0.5, std(st.stoneDark), vx + dx, 0.35, vz + 2.7);
        orb(0.17, glow(st.glow2, 2.4), vx + dx, 0.95, vz + 2.7);
      }
    }
  }

  // ---------------- L2 Grand Central Tower ----------------
  {
    const p = LANDMARK_POS.tower;
    const tx = p.x;
    const tz = p.z;
    const base = std(st.towerBody, { roughness: zone === 'modern' ? 0.35 : 0.75, metalness: zone === 'modern' ? 0.35 : 0.1 });
    const trim = std(st.towerTrim, { roughness: 0.5, metalness: 0.3 });
    // Plaza
    const plaza = cyl(5.4, 5.6, 0.14, std(st.stone, { roughness: 0.9 }), tx, 0.07, tz, 36);
    plaza.castShadow = false;
    cyl(5.9, 5.9, 0.05, glow(st.trim, zone === 'scifi' ? 1.6 : 0.2), tx, 0.16, tz, 40).castShadow = false;
    // Tower body
    box(3.8, 8.6, 3.8, base, tx, 4.45, tz);
    box(2.6, 5.2, 2.6, base, tx, 11.35, tz);
    box(4.15, 0.35, 4.15, trim, tx, 8.85, tz);
    box(2.95, 0.3, 2.95, trim, tx, 14.05, tz);
    // Window strips on the four faces
    const winMat = zone === 'scifi' ? glow('#6fe6ff', 2.8) : zone === 'modern' ? new THREE.MeshStandardMaterial({ color: st.towerGlass, roughness: 0.15, metalness: 0.55, emissive: '#ffd9a0', emissiveIntensity: 0.25 }) : glow('#ffd88a', 1.1);
    const faces: Array<[number, number, number, number, number]> = [
      [0, 1, 1, 1.92, 0], // x, z normal, and rotation handled below
    ];
    void faces;
    for (const [nx, nz] of [[0, 1], [0, -1], [1, 0], [-1, 0]] as Array<[number, number]>) {
      for (const offset of [-1.0, 0, 1.0]) {
        const m = new THREE.Mesh(new THREE.BoxGeometry(nx === 0 ? 0.34 : 0.06, 6.6, nz === 0 ? 0.34 : 0.06), winMat);
        m.position.set(tx + nx * 1.93 + (nx === 0 ? offset : 0), 4.7, tz + nz * 1.93 + (nz === 0 ? offset : 0));
        group.add(m);
      }
      for (const offset of [-0.65, 0.65]) {
        const m = new THREE.Mesh(new THREE.BoxGeometry(nx === 0 ? 0.26 : 0.06, 3.8, nz === 0 ? 0.26 : 0.06), winMat);
        m.position.set(tx + nx * 1.33 + (nx === 0 ? offset : 0), 11.3, tz + nz * 1.33 + (nz === 0 ? offset : 0));
        group.add(m);
      }
    }
    // Crown, antenna, beacon
    cyl(1.25, 1.5, 0.6, trim, tx, 14.55, tz, 20);
    cyl(0.1, 0.16, 5.0, trim, tx, 17.3, tz);
    const beaconMat = glow(zone === 'fantasy' ? '#ffe08a' : zone === 'scifi' ? '#7fe9ff' : '#ff6b5a', 3.2);
    const beacon = orb(0.24, beaconMat, tx, 19.9, tz);
    anim.push((t) => {
      beaconMat.emissiveIntensity = 2.2 + Math.sin(t * 3.2) * 1.2;
      beacon.scale.setScalar(1 + Math.sin(t * 3.2) * 0.15);
    });
    if (zone === 'scifi') {
      const ring = new THREE.Mesh(new THREE.TorusGeometry(2.4, 0.07, 8, 48), new THREE.MeshBasicMaterial({ color: '#3fe6ff' }));
      ring.rotation.x = Math.PI / 2;
      ring.position.set(tx, 9.6, tz);
      group.add(ring);
      const ring2 = new THREE.Mesh(new THREE.TorusGeometry(2.0, 0.06, 8, 48), new THREE.MeshBasicMaterial({ color: '#ff4fd8' }));
      ring2.rotation.x = Math.PI / 2;
      ring2.position.set(tx, 12.6, tz);
      group.add(ring2);
      anim.push((t) => {
        ring.rotation.z = t * 0.6;
        ring2.rotation.z = -t * 0.8;
      });
    }
    if (zone === 'fantasy') {
      const spire = new THREE.Mesh(new THREE.ConeGeometry(2.0, 4.6, 8), std(st.towerTrim, { roughness: 0.6, metalness: 0.2 }));
      spire.position.set(tx, 16.2, tz);
      solid(spire);
      for (const [ry, rr] of [[10.2, 2.15], [13.3, 1.75]] as Array<[number, number]>) {
        const ring = new THREE.Mesh(new THREE.TorusGeometry(rr, 0.07, 8, 40), glow(st.glow, 1.8));
        ring.rotation.x = Math.PI / 2;
        ring.position.set(tx, ry, tz);
        group.add(ring);
      }
    }
    if (zone === 'modern') {
      const cap = std('#5a6a79', { metalness: 0.4, roughness: 0.4 });
      box(2.0, 0.8, 2.0, cap, tx, 14.5, tz);
    }
  }

  // ---------------- L7 The Glasshouse ----------------
  {
    const p = LANDMARK_POS.glasshouse;
    const gx = p.x;
    const gz = p.z;
    // Base ring
    cyl(3.5, 3.7, 0.55, std(st.stoneDark, { roughness: 0.9 }), gx, 0.27, gz, 32);
    // Dome
    const domeMat = new THREE.MeshStandardMaterial({
      color: st.dome,
      transparent: true,
      opacity: zone === 'scifi' ? 0.42 : 0.5,
      roughness: 0.12,
      metalness: zone === 'scifi' ? 0.55 : 0.2,
      emissive: st.domeFrame,
      emissiveIntensity: zone === 'scifi' ? 0.65 : 0.08,
      side: THREE.DoubleSide,
    });
    const dome = new THREE.Mesh(new THREE.SphereGeometry(3.25, 32, 16, 0, Math.PI * 2, 0, Math.PI / 2), domeMat);
    dome.position.set(gx, 0.55, gz);
    group.add(dome);
    // Ribs
    const ribMat = std(st.domeFrame, { roughness: 0.5, metalness: 0.3 });
    const baseRing = new THREE.Mesh(new THREE.TorusGeometry(3.27, 0.1, 8, 48), ribMat);
    baseRing.rotation.x = Math.PI / 2;
    baseRing.position.set(gx, 0.56, gz);
    group.add(baseRing);
    for (let i = 0; i < 4; i++) {
      const rib = new THREE.Mesh(new THREE.TorusGeometry(3.27, 0.055, 6, 28, Math.PI), ribMat);
      rib.position.set(gx, 0.56, gz);
      rib.rotation.set(0, (i * Math.PI) / 4, Math.PI / 2);
      group.add(rib);
    }
    // Inner glow and plants
    orb(2.2, glow(st.domeFrame, zone === 'scifi' ? 1.3 : 0.3), gx, 1.2, gz);
    for (const [dx, dz, s] of [[-1.1, 0.4, 1.0], [0.9, -0.6, 1.2], [0.3, 1.0, 0.8]] as Array<[number, number, number]>) {
      const bush = new THREE.Mesh(new THREE.ConeGeometry(0.55 * s, 1.5 * s, 7), std(st.foliage, { roughness: 0.9, emissive: st.foliage, emissiveIntensity: zone === 'scifi' ? 0.5 : 0.05 }));
      bush.position.set(gx + dx, 0.8 + 0.6 * s, gz + dz);
      group.add(bush);
    }
    // Door on the north side (toward the city)
    box(1.1, 1.5, 0.3, std(st.door), gx, 1.0, gz - 3.55);
    const doorLamp = orb(0.16, glow(st.glow, 2.4), gx, 2.0, gz - 3.65);
    void doorLamp;
  }

  // ---------------- L5 Market ----------------
  {
    const p = LANDMARK_POS.market;
    const mx = p.x;
    const mz = p.z;
    const wood = std(st.stoneDark, { roughness: 0.9 });
    const xs = [mx - 2.8, mx, mx + 2.8];
    xs.forEach((sx, i) => {
      for (const [dx, dz] of [[-0.8, -0.55], [0.8, -0.55], [-0.8, 0.55], [0.8, 0.55]]) {
        cyl(0.045, 0.05, 2.2, wood, sx + dx, 1.1, mz + dz, 8);
      }
      box(1.95, 0.12, 1.45, std(st.stall[i], { roughness: 0.75 }), sx, 2.3, mz).castShadow = true;
      box(1.6, 0.75, 0.8, wood, sx, 0.38, mz);
      const goods = new THREE.MeshStandardMaterial({ color: st.stall[(i + 1) % 3], roughness: 0.6 });
      for (const off of [-0.45, 0, 0.45]) box(0.28, 0.18, 0.3, goods, sx + off, 0.86, mz);
      orb(0.11, glow(st.glow, 2.6), sx, 2.62, mz);
    });
  }

  // ---------------- Breacher shop (Market Row, L5) ----------------
  {
    const p = LANDMARK_POS.shop;
    const sx = p.x;
    const sz = p.z;
    const front = sz - 1.5;
    const wall = std(zone === 'modern' ? '#b9ab97' : zone === 'scifi' ? '#1c3155' : '#8a7a58', { roughness: 0.85 });
    box(3.6, 3.1, 3.0, wall, sx, 1.55, sz);
    if (zone === 'fantasy') {
      const roof = new THREE.Mesh(new THREE.ConeGeometry(2.9, 1.9, 4), std(st.stall[0], { roughness: 0.8 }));
      roof.rotation.y = Math.PI / 4;
      roof.position.set(sx, 4.05, sz);
      solid(roof);
    } else {
      box(3.9, 0.25, 3.3, std(st.stoneDark), sx, 3.22, sz);
      if (zone === 'scifi') box(3.6, 0.08, 0.08, new THREE.MeshBasicMaterial({ color: '#a56bff' }), sx, 3.4, front);
    }
    // Awning and glowing sign
    box(2.9, 0.14, 0.95, glow(pal.shopFill, zone === 'scifi' ? 1.2 : 0.35), sx, 2.5, front - 0.35);
    box(2.3, 0.5, 0.12, new THREE.MeshStandardMaterial({ color: pal.shopFill, emissive: pal.shopFill, emissiveIntensity: zone === 'scifi' ? 2.6 : 1.4 }), sx, 2.98, front - 0.02);
    // Door and two glowing windows
    box(0.95, 1.75, 0.14, std(st.door), sx, 0.88, front - 0.04);
    const winMat = glow(st.glow, zone === 'scifi' ? 2.6 : 1.8);
    box(0.7, 0.85, 0.1, winMat, sx - 1.15, 1.55, front - 0.03);
    box(0.7, 0.85, 0.1, winMat, sx + 1.15, 1.55, front - 0.03);
    const lamp = new THREE.PointLight(pal.shopFill, zone === 'scifi' ? 30 : 26, 11, 2);
    lamp.position.set(sx, 2.5, front - 0.8);
    group.add(lamp);
  }

  // ---------------- L3 The Docks ----------------
  {
    const p = LANDMARK_POS.docks;
    const pierMat = std(st.dock, { roughness: 0.9 });
    const zs = [p.z - 3.6, p.z, p.z + 3.6];
    const cargoMats = st.cargo.map((c) => std(c, { roughness: 0.7, metalness: 0.15 }));
    zs.forEach((pz, i) => {
      box(15, 0.24, 3.4, pierMat, 40.5, 0.14, pz);
      for (const px of [33.3, 40.5, 47.7]) {
        cyl(0.14, 0.16, 0.9, pierMat, px, 0.45, pz - 1.55, 8);
        cyl(0.14, 0.16, 0.9, pierMat, px, 0.45, pz + 1.55, 8);
      }
      const spots: Array<[number, number, number, number]> = [
        [36 + i * 1.3, 0.86, pz - 0.5, 0],
        [38.2 + i * 1.1, 0.86, pz + 0.6, 1],
        [43.5 - i * 0.8, 0.86, pz - 0.3, 2],
      ];
      for (const [cx, cy, czz, k] of spots) {
        box(1.9, 1.3, 1.3, cargoMats[k], cx, cy, czz);
      }
    });
    // Cranes at the first and last pier
    for (const [i, cz] of [[0, zs[0]], [1, zs[2]]] as Array<[number, number]>) {
      const craneMat = std(st.trim, { roughness: 0.6, metalness: 0.35 });
      const baseX = 34.6;
      box(0.28, 5.4, 0.28, craneMat, baseX, 2.7, cz);
      box(3.8, 0.22, 0.22, craneMat, baseX + 1.7, 5.4, cz);
      box(0.05, 1.4, 0.05, craneMat, baseX + 3.4, 4.65, cz);
      orb(0.14, glow(i === 0 ? st.glow : st.glow2, 2.8), baseX, 5.6, cz);
    }
  }

  // ---------------- L8 Harbor Light ----------------
  {
    const p = LANDMARK_POS.harbor;
    const hx = p.x;
    const hz = p.z;
    const towerMat = std(st.lighthouse, { roughness: 0.7 });
    const bandMat = std(st.lighthouseBand, { roughness: 0.65 });
    cyl(1.5, 1.9, 0.5, std(st.stoneDark, { roughness: 0.9 }), hx, 0.25, hz, 20);
    cyl(1.0, 1.5, 6.4, towerMat, hx, 3.6, hz, 20);
    cyl(1.1, 1.2, 1.0, bandMat, hx, 2.5, hz, 20);
    cyl(1.25, 1.38, 1.0, bandMat, hx, 5.1, hz, 20);
    cyl(1.5, 1.5, 0.22, std(st.trim, { metalness: 0.4, roughness: 0.5 }), hx, 6.9, hz, 20);
    const lampMat = glow(st.beam, 3.6);
    cyl(0.8, 0.8, 1.25, lampMat, hx, 7.65, hz, 16).castShadow = false;
    const roof = new THREE.Mesh(new THREE.ConeGeometry(1.15, 1.2, 16), std(st.trim, { roughness: 0.6, metalness: 0.3 }));
    roof.position.set(hx, 8.9, hz);
    solid(roof);
    // Door
    box(0.7, 1.4, 0.2, std(st.door), hx, 1.0, hz - 1.5);

    // Rotating beam cone
    const beamGeo = new THREE.ConeGeometry(2.2, 26, 24, 1, true);
    beamGeo.translate(0, -13, 0);
    beamGeo.rotateZ(Math.PI / 2);
    const beamMat = new THREE.MeshBasicMaterial({
      color: st.beam,
      transparent: true,
      opacity: zone === 'scifi' ? 0.16 : 0.13,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
      side: THREE.DoubleSide,
    });
    const beam = new THREE.Mesh(beamGeo, beamMat);
    beam.position.set(hx, 7.65, hz);
    group.add(beam);
    anim.push((t) => {
      beam.rotation.y = t * (zone === 'fantasy' ? 0.45 : 0.7);
      lampMat.emissiveIntensity = 3.0 + Math.sin(t * 2.5) * 0.5;
    });
    const light = new THREE.PointLight(st.beam, zone === 'scifi' ? 55 : 45, 26, 2);
    light.position.set(hx, 7.6, hz);
    group.add(light);
  }

  return {
    group,
    update(timeSec: number): void {
      for (const fn of anim) fn(timeSec);
    },
  };
}

const ZONE_LOOK: Record<Zone, { shopFill: string }> = {
  modern: { shopFill: '#8a5a2b' },
  scifi: { shopFill: '#a56bff' },
  fantasy: { shopFill: '#9fdf80' },
};
