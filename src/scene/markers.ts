import * as THREE from 'three';
import { GATES, type GateDef, type Zone } from '../data/town';
import { GATE_POS, type KeyPickupDef } from '../data/world';

// 3D markers for keyed and unstable gates, plus the three key pickups.
// Timed gates (B01, B03, B10) keep their existing look for now.

const KIND_COLOR: Record<string, string> = {
  timed: '#5fd8ff',
  keyed: '#ffd35a',
  unstable: '#c26bff',
};

const ZONE_ACCENT: Record<Zone, string> = {
  modern: '#4fb3e8',
  scifi: '#3fe6ff',
  fantasy: '#f0c96a',
};

export interface GateMarkerSet {
  group: THREE.Group;
  update(timeSec: number, active: Record<string, boolean>): void;
}

export function buildGateMarkers(zone: Zone): GateMarkerSet {
  const group = new THREE.Group();
  const records: Array<{ id: string; ringMat: THREE.MeshBasicMaterial; ring2Mat: THREE.MeshBasicMaterial; gemMat: THREE.MeshBasicMaterial; gem: THREE.Mesh; color: THREE.Color; dim: THREE.Color }> = [];

  for (const g of GATES as GateDef[]) {
    if (!g.link.includes(zone)) continue;
    if (g.kind === 'timed') continue; // B01, B03, B10 keep the slice 1 look
    const p = GATE_POS[g.id];
    const color = new THREE.Color(g.kind === 'keyed' ? KIND_COLOR.keyed : KIND_COLOR.unstable);
    const dim = color.clone().multiplyScalar(0.22);
    const accent = new THREE.Color(ZONE_ACCENT[zone]);

    const marker = new THREE.Group();
    marker.position.set(p.x, 0.05, p.z);

    // Base pad
    const baseMat = new THREE.MeshStandardMaterial({ color: '#1c1d22', roughness: 0.7, metalness: 0.3 });
    const base = new THREE.Mesh(new THREE.CylinderGeometry(1.15, 1.35, 0.1, 24), baseMat);
    base.position.y = 0.05;
    base.receiveShadow = true;
    marker.add(base);

    const trimMat = new THREE.MeshBasicMaterial({ color });
    const trim = new THREE.Mesh(new THREE.TorusGeometry(1.05, 0.045, 8, 40), trimMat);
    trim.rotation.x = Math.PI / 2;
    trim.position.y = 0.13;
    marker.add(trim);

    // Portal ring (two crossed rings so it reads from every camera angle)
    const ringMat = new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 0.95 });
    const ring = new THREE.Mesh(new THREE.TorusGeometry(1.35, 0.08, 10, 44), ringMat);
    ring.position.y = 1.65;
    marker.add(ring);

    const ring2Mat = new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 0.4 });
    const ring2 = new THREE.Mesh(new THREE.TorusGeometry(1.35, 0.055, 8, 36), ring2Mat);
    ring2.position.y = 1.65;
    ring2.rotation.y = Math.PI / 2;
    marker.add(ring2);

    // Two pillars
    const pillarMat = new THREE.MeshStandardMaterial({ color: '#24252c', roughness: 0.55, metalness: 0.4 });
    for (const dx of [-1.48, 1.48]) {
      const pillar = new THREE.Mesh(new THREE.CylinderGeometry(0.075, 0.095, 2.55, 8), pillarMat);
      pillar.position.set(dx, 1.32, 0);
      pillar.castShadow = true;
      marker.add(pillar);
      const cap = new THREE.Mesh(new THREE.SphereGeometry(0.15, 10, 8), new THREE.MeshBasicMaterial({ color: accent.clone().lerp(color, 0.5) }));
      cap.position.set(dx, 2.72, 0);
      marker.add(cap);
    }

    // Floating gem
    const gemMat = new THREE.MeshBasicMaterial({ color });
    const gem = new THREE.Mesh(new THREE.OctahedronGeometry(0.3, 0), gemMat);
    gem.position.y = 3.3;
    marker.add(gem);

    group.add(marker);
    records.push({ id: g.id, ringMat, ring2Mat, gemMat, gem, color, dim });
  }

  return {
    group,
    update(timeSec: number, active: Record<string, boolean>): void {
      for (const r of records) {
        const on = active[r.id] !== false;
        r.ringMat.color.copy(on ? r.color : r.dim);
        r.ring2Mat.color.copy(on ? r.color : r.dim);
        r.gemMat.color.copy(on ? r.color : r.dim);
        r.gem.rotation.y = timeSec * 1.6;
        r.gem.position.y = 3.3 + Math.sin(timeSec * 2.2 + r.id.charCodeAt(2)) * 0.14;
        r.ringMat.opacity = on ? 0.95 : 0.45;
      }
    },
  };
}

export interface KeyPickupVisual {
  pickup: KeyPickupDef;
  group: THREE.Group;
  taken: boolean;
  update(timeSec: number): void;
}

export function buildKeyPickup(pickup: KeyPickupDef): KeyPickupVisual {
  const group = new THREE.Group();
  group.position.set(pickup.x, 0.05, pickup.z);

  const stoneMat = new THREE.MeshStandardMaterial({ color: '#2a2c33', roughness: 0.75, metalness: 0.2 });
  const base = new THREE.Mesh(new THREE.CylinderGeometry(0.62, 0.78, 0.32, 20), stoneMat);
  base.position.y = 0.16;
  base.castShadow = true;
  base.receiveShadow = true;
  group.add(base);

  const color = new THREE.Color(pickup.color);
  const glowStrip = new THREE.Mesh(new THREE.TorusGeometry(0.64, 0.05, 8, 32), new THREE.MeshBasicMaterial({ color }));
  glowStrip.rotation.x = Math.PI / 2;
  glowStrip.position.y = 0.35;
  group.add(glowStrip);

  const crystalMat = new THREE.MeshStandardMaterial({
    color,
    emissive: color,
    emissiveIntensity: 2.0,
    roughness: 0.25,
    metalness: 0.15,
  });
  const crystal = new THREE.Mesh(new THREE.OctahedronGeometry(0.42, 0), crystalMat);
  crystal.position.y = 1.35;
  crystal.scale.set(0.8, 1.15, 0.8);
  group.add(crystal);

  const halo = new THREE.Mesh(
    new THREE.TorusGeometry(0.72, 0.045, 8, 32),
    new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 0.65 }),
  );
  halo.position.y = 1.35;
  halo.rotation.x = Math.PI / 2.4;
  group.add(halo);

  const light = new THREE.PointLight(color, 18, 9, 2);
  light.position.y = 1.5;
  group.add(light);

  return {
    pickup,
    group,
    taken: false,
    update(timeSec: number): void {
      crystal.rotation.y = timeSec * 1.4;
      crystal.position.y = 1.35 + Math.sin(timeSec * 2.4) * 0.12;
      halo.rotation.z = timeSec * 0.9;
      halo.position.y = crystal.position.y;
      light.intensity = 16 + Math.sin(timeSec * 3) * 4;
    },
  };
}
