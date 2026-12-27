import * as THREE from 'three';
import type { Zone } from '../data/town';
import { canStand, groundHeight } from '../data/world';

export interface MoveInput {
  forward: number;
  strafe: number;
}

const ZONE_STYLE: Record<Zone, { accent: string; glow: number }> = {
  modern: { accent: '#4fb3e8', glow: 0.4 },
  scifi: { accent: '#3fe6ff', glow: 2.4 },
  fantasy: { accent: '#f0c96a', glow: 1.2 },
};

// Doctor Lazarus Marrow (planning/13-evil-lab.md): tall, thin, wild white hair,
// a white lab coat over a dark tailcoat, rubber gloves, brass goggles pushed up on his forehead.
export class PlayerRig {
  readonly group = new THREE.Group();
  x: number;
  z: number;
  y = 0;
  facing = Math.PI;
  camYaw = 0;
  camPitch = 0.5;
  camDist = 12.5;
  camDistNow = 12.5; // horizontal distance to the camera after wall clipping
  view: 'third' | 'first' = 'third';

  private readonly THIRD_PITCH_MIN = 0.22;
  private readonly THIRD_PITCH_MAX = 1.15;
  private readonly FIRST_PITCH_MIN = -1.05;
  private readonly FIRST_PITCH_MAX = 1.05;
  private savedThirdPitch = 0.5;
  private savedFirstPitch = 0.05;

  private readonly accentMat: THREE.MeshStandardMaterial;
  private readonly legL = new THREE.Group();
  private readonly legR = new THREE.Group();
  private readonly armL = new THREE.Group();
  private readonly armR = new THREE.Group();
  private walkPhase = 0;
  private downed = false;
  private canWalk: (x: number, z: number) => boolean = canStand;
  private ground: (x: number, z: number) => number = groundHeight;
  private   camClamp: ((p: THREE.Vector3) => void) | null = null;
  private camBlocked: ((x: number, z: number, y: number) => boolean) | null = null;
  private readonly camPos = new THREE.Vector3();
  private readonly camLook = new THREE.Vector3();
  private readonly desired = new THREE.Vector3();
  private readonly lookTarget = new THREE.Vector3();
  private camInit = false;

  constructor(scene: THREE.Scene, x: number, z: number) {
    this.x = x;
    this.z = z;
    this.accentMat = new THREE.MeshStandardMaterial({
      color: ZONE_STYLE.modern.accent,
      emissive: ZONE_STYLE.modern.accent,
      emissiveIntensity: ZONE_STYLE.modern.glow,
      roughness: 0.4,
    });
    const coat = new THREE.MeshStandardMaterial({ color: '#ece6d8', roughness: 0.88 });
    const coatShade = new THREE.MeshStandardMaterial({ color: '#cfc7b5', roughness: 0.9 });
    const tailcoat = new THREE.MeshStandardMaterial({ color: '#2e241d', roughness: 0.85 });
    const trousers = new THREE.MeshStandardMaterial({ color: '#231f1c', roughness: 0.88 });
    const shoes = new THREE.MeshStandardMaterial({ color: '#2a1d14', roughness: 0.62 });
    const gloves = new THREE.MeshStandardMaterial({ color: '#2f4a3f', roughness: 0.6 });
    const skin = new THREE.MeshStandardMaterial({ color: '#e3bc96', roughness: 0.7 });
    const hairMat = new THREE.MeshStandardMaterial({ color: '#f2f0ea', roughness: 0.95 });
    const brass = new THREE.MeshStandardMaterial({ color: '#c9973f', roughness: 0.32, metalness: 0.78 });
    const lens = new THREE.MeshStandardMaterial({ color: '#ffd27a', emissive: '#ffb347', emissiveIntensity: 1.1, roughness: 0.25 });

    const add = (mesh: THREE.Mesh, parent: THREE.Object3D = this.group): THREE.Mesh => {
      mesh.castShadow = true;
      mesh.receiveShadow = true;
      parent.add(mesh);
      return mesh;
    };

    // Legs (pivot at the hip)
    this.legL.position.set(-0.16, 0.72, 0);
    this.legR.position.set(0.16, 0.72, 0);
    add(new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.09, 0.72, 10), trousers), this.legL).position.y = -0.36;
    add(new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.09, 0.72, 10), trousers), this.legR).position.y = -0.36;
    add(new THREE.Mesh(new THREE.BoxGeometry(0.2, 0.12, 0.32), shoes), this.legL).position.set(0, -0.68, 0.06);
    add(new THREE.Mesh(new THREE.BoxGeometry(0.2, 0.12, 0.32), shoes), this.legR).position.set(0, -0.68, 0.06);
    this.group.add(this.legL, this.legR);

    // Long lab-coat skirt and torso
    const skirt = add(new THREE.Mesh(new THREE.CylinderGeometry(0.31, 0.47, 0.62, 14), coat));
    skirt.position.set(0, 0.78, -0.02);
    const torso = add(new THREE.Mesh(new THREE.CapsuleGeometry(0.3, 0.5, 6, 14), coat));
    torso.position.y = 1.2;
    torso.scale.set(1, 1, 0.82);

    // Dark tailcoat front, bow tie, and brass buttons
    const lapel = add(new THREE.Mesh(new THREE.BoxGeometry(0.2, 0.5, 0.06), tailcoat));
    lapel.position.set(0, 1.28, 0.235);
    const lapelShade = add(new THREE.Mesh(new THREE.BoxGeometry(0.1, 0.36, 0.05), tailcoat));
    lapelShade.position.set(0, 1.34, 0.265);
    const bow = add(new THREE.Mesh(new THREE.BoxGeometry(0.18, 0.06, 0.06), new THREE.MeshStandardMaterial({ color: '#7a1f1c', roughness: 0.7 })));
    bow.position.set(0, 1.58, 0.22);
    for (const by of [1.42, 1.29, 1.16, 1.03]) {
      const btn = add(new THREE.Mesh(new THREE.SphereGeometry(0.028, 8, 6), brass));
      btn.position.set(0.1, by, 0.27);
      const btn2 = add(new THREE.Mesh(new THREE.SphereGeometry(0.028, 8, 6), brass));
      btn2.position.set(-0.1, by, 0.27);
    }
    // Coat pocket flaps
    for (const sx of [-0.2, 0.2]) {
      const pocket = add(new THREE.Mesh(new THREE.BoxGeometry(0.13, 0.09, 0.03), coatShade));
      pocket.position.set(sx, 0.86, 0.31);
    }

    // Head, wild white hair, and brass goggles pushed up on the forehead
    const head = add(new THREE.Mesh(new THREE.SphereGeometry(0.23, 18, 14), skin));
    head.position.y = 1.82;
    const hairCap = add(new THREE.Mesh(new THREE.SphereGeometry(0.25, 18, 10, 0, Math.PI * 2, 0, Math.PI * 0.6), hairMat));
    hairCap.position.y = 1.86;
    hairCap.rotation.x = -0.22;
    const tufts: Array<[number, number, number, number, number]> = [
      [-0.2, 2.04, 0.02, 0.7, 0.9],
      [0.2, 2.03, 0.03, 0.7, -0.9],
      [-0.09, 2.14, -0.06, 0.3, 0.25],
      [0.11, 2.12, -0.08, 0.3, -0.3],
      [0, 2.05, -0.2, 0.8, 0],
      [-0.17, 1.98, 0.13, 0.5, 1.1],
    ];
    for (const [tx, ty, tz, rz, rx] of tufts) {
      const tuft = add(new THREE.Mesh(new THREE.ConeGeometry(0.085, 0.26, 7), hairMat));
      tuft.position.set(tx, ty, tz);
      tuft.rotation.set(rx, 0, rz);
    }
    const strap = add(new THREE.Mesh(new THREE.TorusGeometry(0.245, 0.028, 8, 24), brass));
    strap.position.set(0, 1.94, 0.01);
    strap.rotation.x = 1.32;
    for (const gx of [-0.1, 0.1]) {
      const rim = add(new THREE.Mesh(new THREE.CylinderGeometry(0.075, 0.075, 0.05, 14), brass));
      rim.position.set(gx, 1.99, 0.13);
      rim.rotation.x = 0.9;
      const glass = add(new THREE.Mesh(new THREE.CylinderGeometry(0.052, 0.052, 0.056, 12), lens));
      glass.position.set(gx, 2.0, 0.14);
      glass.rotation.x = 0.9;
    }

    // Arms (pivot at the shoulder), with rubber-gloved hands
    this.armL.position.set(-0.4, 1.5, 0);
    this.armR.position.set(0.4, 1.5, 0);
    add(new THREE.Mesh(new THREE.CapsuleGeometry(0.085, 0.46, 4, 10), coat), this.armL).position.y = -0.3;
    add(new THREE.Mesh(new THREE.CapsuleGeometry(0.085, 0.46, 4, 10), coat), this.armR).position.y = -0.3;
    add(new THREE.Mesh(new THREE.SphereGeometry(0.092, 10, 8), gloves), this.armL).position.y = -0.63;
    add(new THREE.Mesh(new THREE.SphereGeometry(0.092, 10, 8), gloves), this.armR).position.y = -0.63;
    this.group.add(this.armL, this.armR);

    // Ring under the feet so the player reads on dark ground
    const ring = new THREE.Mesh(new THREE.TorusGeometry(0.58, 0.035, 8, 36), this.accentMat);
    ring.rotation.x = Math.PI / 2;
    ring.position.y = 0.04;
    this.group.add(ring);

    this.y = this.ground(x, z);
    this.group.position.set(x, this.y, z);
    scene.add(this.group);
  }

  // Town and Hinge Hall use different walk rules; the caller swaps them on enter and exit.
  setCollision(canWalk: (x: number, z: number) => boolean, ground: (x: number, z: number) => number = () => 0): void {
    this.canWalk = canWalk;
    this.ground = ground;
  }

  // Rooms (the Hinge Hall) can keep the camera inside their walls; towns pass null.
  setCameraClamp(clamp: ((p: THREE.Vector3) => void) | null): void {
    this.camClamp = clamp;
  }

  // Town and raids pass a wall test: the third-person camera pulls in front of a wall behind
  // the player. The test also takes the ray height, so the camera can look over low roofs and crates.
  setCameraBlocked(blocked: ((x: number, z: number, y: number) => boolean) | null): void {
    this.camBlocked = blocked;
  }

  // Shortest camera distance that stays clear of walls along the heading.
  private camFreeDistance(dirX: number, dirZ: number, ty: number, rise: number): number {
    const block = this.camBlocked;
    if (!block) return this.camDist;
    for (let d = 0.4; d <= this.camDist; d += 0.25) {
      if (block(this.x + dirX * d, this.z + dirZ * d, ty + rise * d)) return Math.max(0.6, d - 0.35);
    }
    return this.camDist;
  }

  // Keep the smoothed camera in front of any wall between the look target and the camera.
  private clipCameraToWalls(ty: number): void {
    const block = this.camBlocked;
    if (!block) return;
    const ox = this.camPos.x - this.x;
    const oz = this.camPos.z - this.z;
    const od = Math.hypot(ox, oz);
    if (od < 0.05) return;
    const ux = ox / od;
    const uz = oz / od;
    const dy = this.camPos.y - ty;
    for (let d = 0.4; d <= od; d += 0.25) {
      if (block(this.x + ux * d, this.z + uz * d, ty + dy * (d / od))) {
        const k = Math.max(0.6, d - 0.35) / od;
        this.camPos.x = this.x + ox * k;
        this.camPos.z = this.z + oz * k;
        this.camPos.y = ty + dy * k;
        return;
      }
    }
  }

  setZone(zone: Zone): void {
    const s = ZONE_STYLE[zone];
    this.accentMat.color.set(s.accent);
    this.accentMat.emissive.set(s.accent);
    this.accentMat.emissiveIntensity = s.glow;
  }

  placeAt(x: number, z: number): void {
    this.x = x;
    this.z = z;
    this.y = this.ground(x, z);
    this.group.position.set(x, this.y, z);
    this.camInit = false;
  }

  setDowned(value: boolean): void {
    this.downed = value;
  }

  // V key: swap between the third-person orbit camera and a first-person eye camera.
  toggleView(): 'third' | 'first' {
    if (this.view === 'third') {
      this.savedThirdPitch = this.camPitch;
      this.view = 'first';
      this.camPitch = this.savedFirstPitch;
      this.group.visible = false;
    } else {
      this.savedFirstPitch = this.camPitch;
      this.view = 'third';
      this.camPitch = this.savedThirdPitch;
      this.group.visible = true;
    }
    return this.view;
  }

  setPitch(pitch: number): void {
    this.camPitch =
      this.view === 'first'
        ? THREE.MathUtils.clamp(pitch, this.FIRST_PITCH_MIN, this.FIRST_PITCH_MAX)
        : THREE.MathUtils.clamp(pitch, this.THIRD_PITCH_MIN, this.THIRD_PITCH_MAX);
  }

  update(dt: number, input: MoveInput, speed = 7): boolean {
    const len = Math.hypot(input.forward, input.strafe);
    let moving = false;
    if (len > 0.01) {
      const f = input.forward / len;
      const s = input.strafe / len;
      const dirX = -Math.sin(this.camYaw) * f + Math.cos(this.camYaw) * s;
      const dirZ = -Math.cos(this.camYaw) * f - Math.sin(this.camYaw) * s;
      const nx = this.x + dirX * speed * dt;
      const nz = this.z + dirZ * speed * dt;
      if (this.canWalk(nx, this.z)) this.x = nx;
      if (this.canWalk(this.x, nz)) this.z = nz;
      const target = Math.atan2(dirX, dirZ);
      let diff = target - this.facing;
      diff = Math.atan2(Math.sin(diff), Math.cos(diff));
      this.facing += diff * Math.min(1, dt * 12);
      moving = true;
      this.walkPhase += dt * 10.5;
    } else {
      this.walkPhase *= Math.max(0, 1 - dt * 9);
    }

    this.y = this.ground(this.x, this.z);
    const bob = moving ? Math.abs(Math.sin(this.walkPhase)) * 0.04 : 0;
    this.group.position.set(this.x, this.y + (this.downed ? 0.3 : bob), this.z);
    this.group.rotation.y = this.facing;
    this.group.rotation.z = this.downed ? Math.PI / 2 : 0;

    const swing = Math.sin(this.walkPhase) * 0.6 * (moving ? 1 : 0);
    this.legL.rotation.x = swing;
    this.legR.rotation.x = -swing;
    this.armL.rotation.x = -swing * 0.75;
    this.armR.rotation.x = swing * 0.75;
    return moving;
  }

  updateCamera(camera: THREE.PerspectiveCamera, dt: number): void {
    if (this.view === 'first') {
      // Eye sits at head height; look along the same yaw as the third-person camera.
      const cp = Math.cos(this.camPitch);
      const eyeY = this.y + 1.7;
      this.camPos.set(this.x, eyeY, this.z);
      this.camDistNow = 0;
      // The Hinge Hall and lab rooms clamp the camera; the first-person eye must stay inside too.
      if (this.camClamp) this.camClamp(this.camPos);
      this.camLook.set(
        this.camPos.x - Math.sin(this.camYaw) * cp,
        this.camPos.y - Math.sin(this.camPitch),
        this.camPos.z - Math.cos(this.camYaw) * cp,
      );
      camera.position.copy(this.camPos);
      camera.lookAt(this.camLook);
      return;
    }
    const ty = this.y + 1.35;
    const cp = Math.cos(this.camPitch);
    const dirX = Math.sin(this.camYaw) * cp;
    const dirZ = Math.cos(this.camYaw) * cp;
    const dist = this.camBlocked ? this.camFreeDistance(dirX, dirZ, ty, Math.sin(this.camPitch)) : this.camDist;
    this.desired.set(this.x + dirX * dist, ty + Math.sin(this.camPitch) * dist, this.z + dirZ * dist);
    this.lookTarget.set(this.x, ty, this.z);
    if (!this.camInit) {
      this.camPos.copy(this.desired);
      this.camLook.copy(this.lookTarget);
      this.camInit = true;
    }
    const kPos = 1 - Math.exp(-dt * 8);
    const kLook = 1 - Math.exp(-dt * 12);
    this.camPos.lerp(this.desired, kPos);
    this.camLook.lerp(this.lookTarget, kLook);
    if (this.camPos.y < 1.1) this.camPos.y = 1.1;
    if (this.camBlocked) this.clipCameraToWalls(ty);
    if (this.camClamp) this.camClamp(this.camPos);
    this.camDistNow = Math.hypot(this.camPos.x - this.x, this.camPos.z - this.z);
    camera.position.copy(this.camPos);
    camera.lookAt(this.camLook);
  }
}
