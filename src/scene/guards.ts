import * as THREE from 'three';
import type { Zone } from '../data/town';
import { canStand, groundHeight } from '../data/world';

// Law units for rule R8 (planning/02-zone-rules.md, planning/10-town-plan.md).
// One law slot per layer (R9) with three looks: City Police, Grid Security, Town Watch.

interface GuardLook {
  coat: string;
  trim: string;
  accent: string;
  glow: number;
  headgear: 'cap' | 'visor' | 'helm';
  hover: number;
}

const LOOKS: Record<Zone, GuardLook> = {
  modern: { coat: '#1f3559', trim: '#cfd7e4', accent: '#4fb3e8', glow: 0.55, headgear: 'cap', hover: 0 },
  scifi: { coat: '#3a4356', trim: '#9aa7bd', accent: '#3fe6ff', glow: 2.2, headgear: 'visor', hover: 0.3 },
  fantasy: { coat: '#4a3a2a', trim: '#8f2f2a', accent: '#f0c96a', glow: 1.15, headgear: 'helm', hover: 0 },
};

export class LawUnit {
  readonly group = new THREE.Group();
  x: number;
  z: number;
  wp = 0;
  facing = 0;
  private readonly hover: number;
  private readonly accent: string;
  private readonly legs: THREE.Group[] = [];
  private readonly alertMesh: THREE.Mesh;
  private readonly ringMat: THREE.MeshBasicMaterial;
  private walkPhase = 0;

  constructor(zone: Zone, x: number, z: number) {
    this.x = x;
    this.z = z;
    const look = LOOKS[zone];
    this.hover = look.hover;
    this.accent = look.accent;
    const coat = new THREE.MeshStandardMaterial({ color: look.coat, roughness: 0.7 });
    const trim = new THREE.MeshStandardMaterial({ color: look.trim, roughness: 0.6 });
    const accent = new THREE.MeshStandardMaterial({ color: look.accent, emissive: look.accent, emissiveIntensity: look.glow, roughness: 0.35 });
    const skin = new THREE.MeshStandardMaterial({ color: '#d9b28c', roughness: 0.75 });
    const metal = new THREE.MeshStandardMaterial({ color: '#8e979f', roughness: 0.35, metalness: 0.7 });
    const add = (mesh: THREE.Mesh, parent: THREE.Object3D = this.group): THREE.Mesh => {
      mesh.castShadow = true;
      parent.add(mesh);
      return mesh;
    };
    // Legs (pivot at the hip)
    for (const sx of [-0.15, 0.15]) {
      const leg = new THREE.Group();
      leg.position.set(sx, 0.72, 0);
      add(new THREE.Mesh(new THREE.CylinderGeometry(0.1, 0.09, 0.72, 8), coat), leg).position.y = -0.36;
      add(new THREE.Mesh(new THREE.BoxGeometry(0.19, 0.11, 0.3), metal), leg).position.set(0, -0.69, 0.05);
      this.group.add(leg);
      this.legs.push(leg);
    }
    // Torso, arms, badge light
    const torso = add(new THREE.Mesh(new THREE.CapsuleGeometry(0.27, 0.48, 4, 10), coat));
    torso.position.y = 1.14;
    torso.scale.set(1, 1, 0.82);
    for (const sx of [-0.34, 0.34]) {
      const arm = add(new THREE.Mesh(new THREE.CylinderGeometry(0.075, 0.07, 0.62, 8), coat));
      arm.position.set(sx, 1.12, 0);
      arm.rotation.z = sx > 0 ? -0.12 : 0.12;
    }
    const badge = add(new THREE.Mesh(new THREE.BoxGeometry(0.16, 0.12, 0.05), accent));
    badge.position.set(0.11, 1.32, 0.23);
    // Head and headgear
    const head = add(new THREE.Mesh(new THREE.SphereGeometry(0.21, 12, 10), skin));
    head.position.y = 1.72;
    if (look.headgear === 'cap') {
      const cap = add(new THREE.Mesh(new THREE.CylinderGeometry(0.21, 0.22, 0.16, 12), coat));
      cap.position.y = 1.9;
      const brim = add(new THREE.Mesh(new THREE.BoxGeometry(0.32, 0.04, 0.2), trim));
      brim.position.set(0, 1.84, 0.19);
    } else if (look.headgear === 'visor') {
      const shell = add(new THREE.Mesh(new THREE.BoxGeometry(0.34, 0.24, 0.3), trim));
      shell.position.y = 1.76;
      const visor = add(new THREE.Mesh(new THREE.BoxGeometry(0.26, 0.07, 0.03), accent));
      visor.position.set(0, 1.78, 0.17);
    } else {
      const helm = add(new THREE.Mesh(new THREE.ConeGeometry(0.24, 0.3, 12), metal));
      helm.position.y = 1.95;
      const spear = add(new THREE.Mesh(new THREE.CylinderGeometry(0.025, 0.025, 1.9, 6), metal));
      spear.position.set(0.4, 1.25, 0.05);
      const tip = add(new THREE.Mesh(new THREE.ConeGeometry(0.06, 0.22, 6), accent));
      tip.position.set(0.4, 2.31, 0.05);
    }
    // Alert marker: a red cone over the head while this unit chases you.
    this.alertMesh = new THREE.Mesh(new THREE.ConeGeometry(0.17, 0.3, 10), new THREE.MeshBasicMaterial({ color: '#ff4a3a' }));
    this.alertMesh.rotation.x = Math.PI;
    this.alertMesh.position.y = 2.55;
    this.alertMesh.visible = false;
    this.group.add(this.alertMesh);
    // Soft ground ring so the guard reads at night (R29 dark half).
    this.ringMat = new THREE.MeshBasicMaterial({ color: look.accent, transparent: true, opacity: 0.4, depthWrite: false });
    const ring = new THREE.Mesh(new THREE.RingGeometry(0.62, 0.86, 24), this.ringMat);
    ring.rotation.x = -Math.PI / 2;
    ring.position.y = 0.03;
    this.group.add(ring);
    this.group.visible = false;
    this.syncMesh();
  }

  setActive(on: boolean): void {
    this.group.visible = on;
    if (!on) this.alertMesh.visible = false;
  }

  setAlert(on: boolean): void {
    this.alertMesh.visible = on;
    this.ringMat.color.set(on ? '#ff4a3a' : this.accent);
  }

  turnTo(tx: number, tz: number, dt: number): void {
    const dx = tx - this.x;
    const dz = tz - this.z;
    if (Math.hypot(dx, dz) < 0.05) return;
    const target = Math.atan2(dx, dz);
    let diff = target - this.facing;
    diff = Math.atan2(Math.sin(diff), Math.cos(diff));
    this.facing += diff * Math.min(1, dt * 10);
  }

  step(dt: number): void {
    this.walkPhase += dt * 9;
  }

  rest(dt: number): void {
    this.walkPhase *= Math.max(0, 1 - dt * 8);
  }

  syncMesh(timeSec = performance.now() / 1000): void {
    const swing = Math.sin(this.walkPhase) * 0.5;
    this.legs[0].rotation.x = swing;
    this.legs[1].rotation.x = -swing;
    const bob = Math.abs(Math.sin(this.walkPhase)) * 0.04;
    const hoverBob = this.hover > 0 ? Math.sin(timeSec * 2.2) * 0.06 : 0;
    this.group.position.set(this.x, groundHeight(this.x, this.z) + this.hover + hoverBob + bob, this.z);
    this.group.rotation.y = this.facing;
  }
}

// Walk toward a target and slide around buildings with a few test angles.
// No path-finding yet: a guard can stall behind a large block (known limit of this slice).
export function moveGuard(u: LawUnit, tx: number, tz: number, speed: number, dt: number): boolean {
  const dx = tx - u.x;
  const dz = tz - u.z;
  const dist = Math.hypot(dx, dz);
  if (dist < 1e-4) {
    u.rest(dt);
    return false;
  }
  const step = Math.min(dist, speed * dt);
  const base = Math.atan2(dx, dz);
  for (const off of [0, 0.45, -0.45, 0.95, -0.95, 1.55, -1.55]) {
    const a = base + off;
    const nx = u.x + Math.sin(a) * step;
    const nz = u.z + Math.cos(a) * step;
    if (canStand(nx, nz, 0.45)) {
      u.x = nx;
      u.z = nz;
      u.step(dt);
      u.turnTo(tx, tz, dt);
      u.syncMesh();
      return true;
    }
  }
  u.rest(dt);
  u.turnTo(tx, tz, dt);
  u.syncMesh();
  return false;
}
