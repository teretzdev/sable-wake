// The battlefield, live. Your walker stands in the dust, the opposition holds
// the range bands, the camera drifts, and every shot throws a muzzle flash,
// a tracer and a burst of sparks where it lands.
import * as THREE from 'three';
import { buildWalker } from '../three/walkerModel';
import { mechSpecFor } from '../three/mechSpec';
import { buildWasteland, glowTexture, makeRenderer } from './wasteland';
import { isDark, type Conditions } from './conditions';
import type { Field } from '../engine/terrain';
import { POSES, R_HEAD, idlePose, joints, mirror, type Direction, type Joints, type Pose } from './stickRig';

export interface BattleUnitView {
  id: string;
  name: string;
  kind: string;
  side: string;
  range: string;
  destroyed: boolean;
  shutdown: boolean;
  inoperable?: boolean;
  sp: number;
  maxSp: number;
  hp: number;
  maxHp: number;
}

export interface BattleHandle {
  sync(units: BattleUnitView[]): void;
  setTarget(id: string | null): void;
  fire(fromId: string, toId: string): void;
  /** A hit worth looking at: the camera goes in and the world runs slow. */
  beat(id: string, kind: 'critical' | 'finish', holdMs: number): void;
  resize(): void;
  dispose(): void;
}

const BAND_Z: Record<string, number> = { Close: 2, Medium: -11, Long: -26, Far: -44 };



/**
 * A humanoid on foot, drawn as a stick figure on a billboard: a flat canvas
 * redrawn from the shared rig. The mechs stay full 3D walkers; only the small
 * human figures use the stick-figure skill rig.
 */
interface StickFigure {
  sprite: THREE.Sprite;
  texture: THREE.CanvasTexture;
  facing: Direction;
  paint(pose: Pose, rot: number): void;
}

const STICK_TEX = 512;
const STICK_GROUND = 468;
const STICK_S = 0.551;

function stickFigure(tone: 'union' | 'npc', facing: Direction): StickFigure {
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = STICK_TEX;
  const c = canvas.getContext('2d')!;
  const color = tone === 'union' ? '#9feee4' : '#ff7a48';
  const texture = new THREE.CanvasTexture(canvas);
  texture.colorSpace = THREE.SRGBColorSpace;
  texture.minFilter = THREE.LinearFilter;

  const sprite = new THREE.Sprite(
    new THREE.SpriteMaterial({ map: texture, transparent: true, depthWrite: false, alphaTest: 0.04 }),
  );
  const height = 2.7;
  sprite.scale.set(height, height, 1);
  sprite.center.set(0.5, 0);
  // The ground line sits a little above the bottom edge of the texture.
  sprite.position.y = ((STICK_TEX - STICK_GROUND) / STICK_TEX) * height;

  const chains: (keyof Joints)[][] = [
    ['hip', 'l_knee', 'l_foot'],
    ['hip', 'r_knee', 'r_foot'],
    ['hip', 'sh'],
    ['sh', 'l_elbow', 'l_hand'],
    ['sh', 'r_elbow', 'r_hand'],
    ['sh', 'head'],
  ];

  const paint = (pose: Pose, rot: number) => {
    c.clearRect(0, 0, STICK_TEX, STICK_TEX);
    const p = facing > 0 ? pose : mirror(pose);
    const J = joints(p, STICK_TEX / 2, STICK_GROUND, STICK_S);
    c.save();
    if (rot) {
      // Lying figures turn a quarter turn about the hip and shrink to fit the sprite.
      c.translate(J.hip[0], J.hip[1]);
      c.rotate((rot * Math.PI) / 180);
      c.scale(0.8, 0.8);
      c.translate(-J.hip[0], -J.hip[1]);
    }
    c.strokeStyle = color;
    c.fillStyle = color;
    c.lineWidth = 20 * STICK_S;
    c.lineCap = 'round';
    c.lineJoin = 'round';
    for (const chain of chains) {
      const first = J[chain[0]];
      c.beginPath();
      c.moveTo(first[0], first[1]);
      for (let i = 1; i < chain.length; i++) {
        const pt = J[chain[i]];
        c.lineTo(pt[0], pt[1]);
      }
      c.stroke();
    }
    const [hx, hy] = J.head;
    c.beginPath();
    c.arc(hx, hy, R_HEAD * STICK_S, 0, Math.PI * 2);
    c.fill();
    c.strokeStyle = 'rgba(255,255,255,0.92)';
    c.lineWidth = 8 * STICK_S;
    c.beginPath();
    c.moveTo(hx + facing * 14 * STICK_S, hy - 8 * STICK_S);
    c.lineTo(hx + facing * 38 * STICK_S, hy - 2 * STICK_S);
    c.stroke();
    c.restore();
    texture.needsUpdate = true;
  };

  paint(POSES.stance, 0);
  return { sprite, texture, facing, paint };
}

/** A dismounted pilot: small, unarmoured, still a target. */
function pilotFigure(tone: 'union' | 'npc') {
  const g = new THREE.Group();
  const cloth = new THREE.MeshStandardMaterial({ color: tone === 'union' ? 0x3d5a55 : 0x5c3a2c, roughness: 0.9 });
  const skin = new THREE.MeshStandardMaterial({ color: 0xb08a68, roughness: 0.85 });
  const pack = new THREE.MeshStandardMaterial({ color: 0x30302c, roughness: 0.9 });

  const body = new THREE.Mesh(new THREE.CapsuleGeometry(0.24, 0.62, 4, 8), cloth);
  body.position.y = 1.0;
  const head = new THREE.Mesh(new THREE.SphereGeometry(0.19, 12, 10), skin);
  head.position.y = 1.62;
  const bag = new THREE.Mesh(new THREE.BoxGeometry(0.34, 0.44, 0.22), pack);
  bag.position.set(0, 1.05, -0.2);
  g.add(body, head, bag);

  for (const x of [-0.13, 0.13]) {
    const leg = new THREE.Mesh(new THREE.CapsuleGeometry(0.09, 0.5, 3, 6), pack);
    leg.position.set(x, 0.36, 0);
    g.add(leg);
  }
  g.traverse((o) => {
    const m = o as THREE.Mesh;
    if (m.isMesh) m.castShadow = true;
  });
  return g;
}

interface UnitRig {
  id: string;
  group: THREE.Group;
  body: THREE.Object3D;
  blob: THREE.Mesh;
  proxy: THREE.Mesh;
  phase: number;
  baseY: number;
  side: string;
  kind: string;
  destroyed: boolean;
  shutdown: boolean;
  targetable: boolean;
  stick: StickFigure | null;
  hurtUntil: number;
  fireUntil: number;
  lastStickAt: number;
  lastStickKey: string;
}

interface Tracer {
  mesh: THREE.Mesh;
  life: number;
}

interface Burst {
  points: THREE.Points;
  vel: Float32Array;
  life: number;
}

export function createBattlefield(
  canvas: HTMLCanvasElement,
  units: BattleUnitView[],
  playerId: string,
  onPick: (id: string | null) => void,
  conditions?: Conditions,
  lit = false,
  /** Cover and bad ground, drawn where the rules already put them. */
  field?: Field,
): BattleHandle {
  const renderer = makeRenderer(canvas);
  const scene = new THREE.Scene();
  const camera = new THREE.PerspectiveCamera(42, 1, 0.5, 900);
  const world = buildWasteland(renderer, scene, { size: 240, dust: 900, conditions });
  const glow = glowTexture();

  // Floodlights on the frame: a cone down the range bands, so a night fight is
  // played in the light the crew brought with them.
  if (lit && conditions && isDark(conditions)) {
    const flood = new THREE.SpotLight(0xffe2b4, 3.6, 0, 0.62, 0.5, 0);
    flood.position.set(0, 7.5, 7);
    flood.target.position.set(0, 0, -34);
    scene.add(flood, flood.target);
  }

  const rigs = new Map<string, UnitRig>();
  const proxies: THREE.Mesh[] = [];
  const tracers: Tracer[] = [];
  const bursts: Burst[] = [];
  let targetId: string | null = null;
  let shake = 0;
  let clock = 0;
  // The finishing beat: how long the camera stays in and the world stays slow.
  let beatLeft = 0;
  // The OS asks for less motion: no drift, no shake, no push-in on a beat.
  const calm = typeof window !== 'undefined' && !!window.matchMedia?.('(prefers-reduced-motion: reduce)').matches;
  // The pose the beat camera holds: where the hit landed, and where it stands.
  const beatAt = new THREE.Vector3();
  const beatCam = new THREE.Vector3();

  const proxyMat = new THREE.MeshBasicMaterial({ visible: false });

  // contact shadow: a soft dark pool under every frame, so nothing floats
  const blobTex = (() => {
    const c = document.createElement('canvas');
    c.width = c.height = 128;
    const g = c.getContext('2d')!;
    const r = g.createRadialGradient(64, 64, 4, 64, 64, 62);
    r.addColorStop(0, 'rgba(0,0,0,0.62)');
    r.addColorStop(0.55, 'rgba(0,0,0,0.28)');
    r.addColorStop(1, 'rgba(0,0,0,0)');
    g.fillStyle = r;
    g.fillRect(0, 0, 128, 128);
    return new THREE.CanvasTexture(c);
  })();
  const blobMat = new THREE.MeshBasicMaterial({ map: blobTex, transparent: true, depthWrite: false, opacity: 0.9 });

  // ring under whatever is currently targeted
  const ring = new THREE.Mesh(
    new THREE.RingGeometry(2.4, 2.9, 48),
    new THREE.MeshBasicMaterial({ color: 0xe2542c, transparent: true, opacity: 0.75, side: THREE.DoubleSide, depthWrite: false }),
  );
  ring.rotation.x = -Math.PI / 2;
  ring.visible = false;
  scene.add(ring);

  // faint service lines on the ground: the range bands, read underfoot
  for (const band of Object.keys(BAND_Z)) {
    const z = BAND_Z[band];
    const line = new THREE.Mesh(
      new THREE.PlaneGeometry(150, 0.48),
      new THREE.MeshBasicMaterial({ color: 0xf2e9dc, transparent: true, opacity: 0.1, depthWrite: false }),
    );
    line.rotation.x = -Math.PI / 2;
    line.position.set(0, 0.03, z + 4);
    scene.add(line);
  }

  // Cover and bad ground: what a shot is lost to, standing on the ground.
  if (field) {
    const rockMat = new THREE.MeshStandardMaterial({ color: 0x6b6055, roughness: 0.95, flatShading: true });
    const wallMat = new THREE.MeshStandardMaterial({ color: 0x5f584e, roughness: 0.95 });
    const wreckMat = new THREE.MeshStandardMaterial({ color: 0x4a4038, roughness: 0.85, metalness: 0.2 });
    const rustMat = new THREE.MeshStandardMaterial({ color: 0x8a4a2c, roughness: 0.9 });
    const laneX = (i: number) => ((i * 9.7) % 30) - 15;
    const dress = (g: THREE.Group) => {
      g.traverse((o) => {
        const m = o as THREE.Mesh;
        if (m.isMesh) {
          m.castShadow = true;
          m.receiveShadow = true;
        }
      });
      scene.add(g);
    };

    field.covers.forEach((cover, i) => {
      const near = cover.side === 'union';
      const z = (BAND_Z[cover.band] ?? 0) + (near ? 4.0 : -2.0);
      const x = laneX(i) + (near ? -4 : 4);
      const g = new THREE.Group();

      if (cover.kind === 'rock') {
        const big = new THREE.Mesh(new THREE.DodecahedronGeometry(1.8, 0), rockMat);
        big.scale.set(1.3, 1.0, 1.2);
        big.position.y = 1.1;
        big.rotation.set(0.4, i * 1.7, 0.2);
        const small = new THREE.Mesh(new THREE.DodecahedronGeometry(0.75, 0), rockMat);
        small.position.set(1.9, 0.55, 0.6);
        g.add(big, small);
      } else if (cover.kind === 'wall') {
        const wall = new THREE.Mesh(new THREE.BoxGeometry(4.4, 2.6, 0.7), wallMat);
        wall.position.y = 1.3;
        wall.rotation.y = i % 2 ? 0.14 : -0.1;
        const buttress = new THREE.Mesh(new THREE.BoxGeometry(0.9, 3.2, 0.9), wallMat);
        buttress.position.set(2.0, 1.6, 0.45);
        g.add(wall, buttress);
      } else if (cover.kind === 'wreck') {
        const hull = new THREE.Mesh(new THREE.BoxGeometry(4.6, 1.5, 2.6), wreckMat);
        hull.position.y = 0.8;
        hull.rotation.z = 0.07;
        const plate = new THREE.Mesh(new THREE.BoxGeometry(2.4, 0.3, 1.6), rustMat);
        plate.position.set(-0.9, 1.75, 0.2);
        plate.rotation.z = 0.55;
        const leg = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.26, 2.4, 6), wreckMat);
        leg.position.set(1.9, 1.2, -0.4);
        leg.rotation.z = 0.5;
        g.add(hull, plate, leg);
      } else {
        // a crest of packed earth: low, wide, and easy to kneel behind
        const bank = new THREE.Mesh(new THREE.CylinderGeometry(3.2, 3.6, 1.15, 10, 1, false), rockMat);
        bank.scale.set(1.5, 1, 0.7);
        bank.position.y = 0.55;
        g.add(bank);
      }

      g.position.set(x, 0, z);
      dress(g);
    });

    field.hazards.forEach((hazard, i) => {
      const z = (BAND_Z[hazard.band] ?? 0) + (i % 2 ? 3.4 : -2.4);
      const x = laneX(i + 3) + (i % 2 ? 7 : -9);
      const g = new THREE.Group();
      if (hazard.kind === 'fire') {
        const embers = new THREE.Mesh(
          new THREE.CircleGeometry(2.7, 20),
          new THREE.MeshBasicMaterial({ color: 0xff7a2a, transparent: true, opacity: 0.34, depthWrite: false }),
        );
        embers.rotation.x = -Math.PI / 2;
        embers.position.y = 0.05;
        const light = new THREE.PointLight(0xff8a3c, 9, 18, 2);
        light.position.y = 1.6;
        const scrub = new THREE.Mesh(new THREE.DodecahedronGeometry(0.6, 0), wreckMat);
        scrub.position.set(0.8, 0.4, -0.6);
        g.add(embers, light, scrub);
      } else {
        const scar = new THREE.Mesh(
          new THREE.CircleGeometry(3.0, 18),
          new THREE.MeshBasicMaterial({ color: 0x121416, transparent: true, opacity: 0.55, depthWrite: false }),
        );
        scar.rotation.x = -Math.PI / 2;
        scar.position.y = 0.045;
        const rim = new THREE.Mesh(
          new THREE.RingGeometry(2.9, 3.15, 28),
          new THREE.MeshBasicMaterial({ color: 0x5fd2c6, transparent: true, opacity: 0.35, side: THREE.DoubleSide, depthWrite: false }),
        );
        rim.rotation.x = -Math.PI / 2;
        rim.position.y = 0.05;
        g.add(scar, rim);
      }
      g.position.set(x, 0, z);
      scene.add(g);
    });
  }

  // your Mech holds the near ground; the opposition spreads across its band
  const laneSpread = (list: BattleUnitView[], unit: BattleUnitView) => {
    const sameSide = list.filter((k) => k.side === unit.side);
    const i = sameSide.findIndex((k) => k.id === unit.id);
    // The opposition starts to the right of the crew lane, so a pilot on foot
    // does not end up hidden behind the player's Mech.
    if (unit.side === 'npc') return 2.5 + i * 3.5;
    return sameSide.length < 2 ? -1.5 : (i - (sameSide.length - 1) / 2) * 8 - 2;
  };

  const groups = new Map<string, BattleUnitView[]>();
  for (const u of units) {
    const list = groups.get(u.range) ?? [];
    list.push(u);
    groups.set(u.range, list);
  }

  for (const u of units) {
    const list = groups.get(u.range) ?? [];
    const x = laneSpread(list, u);
    const z = (BAND_Z[u.range] ?? 0) + (u.side === 'union' ? 2.5 : 0);

    const group = new THREE.Group();
    const facing: Direction = u.side === 'union' ? 1 : -1;
    const stick = u.kind === 'pilot' ? stickFigure(u.side === 'npc' ? 'npc' : 'union', facing) : null;
    const body =
      u.kind === 'mech'
        ? buildWalker({ spec: mechSpecFor(u.name), tone: u.side === 'npc' ? 'npc' : 'union' })
        : stick
          ? stick.sprite
          : pilotFigure(u.side === 'npc' ? 'npc' : 'union');

    if (u.kind === 'mech') {
      body.rotation.y = u.side === 'union' ? Math.PI : 0;
      const scale = u.side === 'union' ? 1.3 : 1.15;
      body.scale.setScalar(scale);
    }
    group.add(body);
    group.position.set(x, 0, z);
    scene.add(group);

    const blob = new THREE.Mesh(new THREE.PlaneGeometry(u.kind === 'mech' ? 6.4 : 2.2, u.kind === 'mech' ? 6.4 : 2.2), blobMat);
    blob.rotation.x = -Math.PI / 2;
    blob.position.set(x, 0.06, z);
    blob.renderOrder = -1;
    scene.add(blob);

    const proxy = new THREE.Mesh(new THREE.BoxGeometry(u.kind === 'mech' ? 4.4 : 1.4, u.kind === 'mech' ? 5.6 : 2.2, 4.4), proxyMat);
    proxy.position.set(x, u.kind === 'mech' ? 2.8 : 1.2, z);
    proxy.userData.unitId = u.id;
    scene.add(proxy);
    proxies.push(proxy);

    rigs.set(u.id, {
      id: u.id,
      group,
      body,
      blob,
      proxy,
      phase: Math.random() * Math.PI * 2,
      baseY: 0,
      side: u.side,
      kind: u.kind,
      destroyed: u.destroyed,
      shutdown: u.shutdown,
      targetable: u.side !== 'union',
      stick,
      hurtUntil: 0,
      fireUntil: 0,
      lastStickAt: -1,
      lastStickKey: '',
    });
  }

  /* ---------------- effects ---------------- */

  function muzzle(position: THREE.Vector3, color: number) {
    const sprite = new THREE.Sprite(
      new THREE.SpriteMaterial({ map: glow, color, transparent: true, blending: THREE.AdditiveBlending, depthWrite: false }),
    );
    sprite.position.copy(position);
    sprite.scale.setScalar(2.6);
    scene.add(sprite);
    const light = new THREE.PointLight(color, 60, 26, 2);
    light.position.copy(position);
    scene.add(light);
    tracers.push({ mesh: sprite as unknown as THREE.Mesh, life: 0.11 });

    // fade the light out with the flash
    const tick = () => {
      if (light.intensity <= 0.5) {
        scene.remove(light);
        return;
      }
      light.intensity *= 0.72;
      requestAnimationFrame(tick);
    };
    requestAnimationFrame(tick);
  }

  function tracer(from: THREE.Vector3, to: THREE.Vector3) {
    const dir = new THREE.Vector3().subVectors(to, from);
    const len = dir.length();
    const mesh = new THREE.Mesh(
      new THREE.CylinderGeometry(0.07, 0.07, len, 5, 1, true),
      new THREE.MeshBasicMaterial({ color: 0xffd28a, transparent: true, opacity: 0.9, blending: THREE.AdditiveBlending, depthWrite: false }),
    );
    mesh.position.copy(from).addScaledVector(dir, 0.5);
    mesh.quaternion.setFromUnitVectors(new THREE.Vector3(0, 1, 0), dir.clone().normalize());
    scene.add(mesh);
    tracers.push({ mesh, life: 0.16 });
  }

  function sparks(at: THREE.Vector3) {
    const count = 34;
    const positions = new Float32Array(count * 3);
    const vel = new Float32Array(count * 3);
    for (let i = 0; i < count; i++) {
      positions[i * 3] = at.x;
      positions[i * 3 + 1] = at.y;
      positions[i * 3 + 2] = at.z;
      const a = Math.random() * Math.PI * 2;
      const up = 1 + Math.random() * 5;
      const out = 2 + Math.random() * 6;
      vel[i * 3] = Math.cos(a) * out;
      vel[i * 3 + 1] = up;
      vel[i * 3 + 2] = Math.sin(a) * out;
    }
    const geo = new THREE.BufferGeometry();
    geo.setAttribute('position', new THREE.BufferAttribute(positions, 3));
    const points = new THREE.Points(
      geo,
      new THREE.PointsMaterial({
        map: glow,
        color: 0xffcf8a,
        size: 0.72,
        transparent: true,
        depthWrite: false,
        blending: THREE.AdditiveBlending,
      }),
    );
    scene.add(points);
    bursts.push({ points, vel, life: 0.6 });
    shake = Math.min(1.2, shake + 0.55);
  }

  /* ---------------- camera ---------------- */

  const camTarget = new THREE.Vector3(-1.2, 2.0, -4);
  const camGoal = new THREE.Vector3(-1.2, 2.0, -4);
  const camPos = new THREE.Vector3(6.4, 5.2, 17.6);
  const camDrift = new THREE.Vector3(6.4, 5.2, 17.6);

  function resize() {
    const w = canvas.clientWidth || 960;
    const h = canvas.clientHeight || 540;
    renderer.setSize(w, h, false);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
  }
  resize();

  /* ---------------- loop ---------------- */

  let raf = 0;
  let last = performance.now();
  let disposed = false;

  const frame = (now: number) => {
    if (disposed) return;
    raf = requestAnimationFrame(frame);
    const dt = Math.min((now - last) / 1000, 0.05);
    last = now;
    // A beat drops the world into slow motion: the sparks hang, the frames settle.
    if (calm) beatLeft = 0;
    const worldDt = beatLeft > 0 ? dt * 0.3 : dt;
    beatLeft = Math.max(0, beatLeft - dt);
    clock += worldDt;

    world.update(worldDt, clock);

    // walkers idle: a slow hydraulic bob, heavier frames lag a beat behind
    for (const rig of rigs.values()) {
      rig.blob.position.set(rig.group.position.x, 0.06, rig.group.position.z);
      if (rig.stick) {
        // Stick-figure humanoids: redraw the billboard from the rig when the
        // pose changes, and at about 20 fps for the breathing idle.
        const key = rig.destroyed
          ? 'down'
          : rig.shutdown
            ? 'off'
            : clock < rig.hurtUntil
              ? 'hurt'
              : clock < rig.fireUntil
                ? 'fire'
                : 'idle';
        if (key !== rig.lastStickKey || now - rig.lastStickAt > 45) {
          rig.lastStickAt = now;
          rig.lastStickKey = key;
          let pose: Pose;
          let rot = 0;
          if (rig.destroyed) {
            pose = POSES.down;
            rot = -rig.stick.facing * 90;
          } else if (rig.shutdown) {
            pose = POSES.slump;
          } else if (key === 'hurt') {
            pose = POSES.hurt;
          } else if (key === 'fire') {
            pose = POSES.fire;
          } else {
            pose = idlePose(clock * 1.15 + rig.phase);
          }
          rig.stick.paint(pose, rot);
        }
        continue;
      }
      if (rig.destroyed) continue;
      const heavy = rig.kind === 'mech' ? 1 : 0.4;
      rig.group.position.y = Math.sin(clock * 1.1 + rig.phase) * 0.045 * heavy;
      rig.body.rotation.z = Math.sin(clock * 0.8 + rig.phase) * 0.012 * heavy;
      if (rig.shutdown) rig.body.position.y = -0.1;
    }

    // camera: a beat takes it close to the hit; otherwise it drifts, leaning
    // toward whatever is targeted.
    const focus = targetId ? rigs.get(targetId) : null;
    // The camera belongs to your frame: it stays behind it and only leans
    // toward whatever is targeted.
    const base = rigs.get(playerId) ?? focus;
    const px = base ? base.group.position.x : 0;
    const pz = base ? base.group.position.z : 3;
    const beatOn = beatLeft > 0 && !calm;

    // While a beat holds, nothing else is allowed to pull the camera.
    if (!beatOn) {
      const lean = focus && !calm ? (focus.group.position.x - px) * 0.16 : 0;
      // Aim low enough that ground-level figures sit above the HUD rail.
      camGoal.set(px + lean + 0.9, 0.8, pz - 8.6);
      camTarget.lerp(camGoal, Math.min(1, dt * 1.4));
      camDrift.set(
        px + 5.6 + (calm ? 0 : Math.sin(clock * 0.11) * 1.1),
        5.2 + (calm ? 0 : Math.sin(clock * 0.17) * 0.3),
        pz + 12.8 + (calm ? 0 : Math.cos(clock * 0.09) * 1.0),
      );
      camPos.lerp(camDrift, Math.min(1, dt * 1.8));
    }

    // A beat overrides the drift: the hit is held in the middle of the frame.
    if (beatOn) {
      camPos.copy(beatCam);
      camTarget.copy(beatAt);
    }
    shake = calm ? 0 : Math.max(0, shake - dt * 2.2);
    camera.position.copy(camPos);
    camera.position.x += (Math.random() - 0.5) * shake * 0.5;
    camera.position.y += (Math.random() - 0.5) * shake * 0.35;
    camera.lookAt(camTarget);

    // tracers and sparks burn out
    for (let i = tracers.length - 1; i >= 0; i--) {
      const t = tracers[i];
      t.life -= dt;
      const m = t.mesh as unknown as { material: THREE.Material & { opacity: number }; scale: THREE.Vector3 };
      m.material.opacity = Math.max(0, t.life * 6);
      if (t.life <= 0) {
        scene.remove(t.mesh);
        tracers.splice(i, 1);
      }
    }
    for (let i = bursts.length - 1; i >= 0; i--) {
      const b = bursts[i];
      b.life -= dt;
      const pos = b.points.geometry.getAttribute('position') as THREE.BufferAttribute;
      const arr = pos.array as Float32Array;
      for (let k = 0; k < b.vel.length; k += 3) {
        b.vel[k + 1] -= 20 * dt;
        arr[k] += b.vel[k] * dt;
        arr[k + 1] += b.vel[k + 1] * dt;
        arr[k + 2] += b.vel[k + 2] * dt;
      }
      pos.needsUpdate = true;
      (b.points.material as THREE.PointsMaterial).opacity = Math.max(0, b.life * 1.6);
      if (b.life <= 0) {
        scene.remove(b.points);
        bursts.splice(i, 1);
      }
    }

    // target ring under the chosen Mech
    const chosen = targetId ? rigs.get(targetId) : null;
    ring.visible = !!chosen;
    if (chosen) {
      ring.position.set(chosen.group.position.x, 0.08, chosen.group.position.z);
      const pulse = 1 + Math.sin(clock * 4) * 0.06;
      ring.scale.setScalar(pulse);
    }

    renderer.render(scene, camera);
  };
  raf = requestAnimationFrame(frame);

  /* ---------------- picking ---------------- */

  const ray = new THREE.Raycaster();
  const pointer = new THREE.Vector2();

  const pick = (ev: PointerEvent) => {
    const rect = canvas.getBoundingClientRect();
    pointer.x = ((ev.clientX - rect.left) / rect.width) * 2 - 1;
    pointer.y = -((ev.clientY - rect.top) / rect.height) * 2 + 1;
    ray.setFromCamera(pointer, camera);
    const hit = ray.intersectObjects(proxies, false)[0];
    const id = hit?.object.userData.unitId as string | undefined;
    const rig = id ? rigs.get(id) : null;
    onPick(rig && rig.targetable ? (id as string) : null);
  };
  canvas.addEventListener('pointerdown', pick);

  return {
    sync(next) {
      for (const u of next) {
        const rig = rigs.get(u.id);
        if (!rig) continue;
        rig.destroyed = u.destroyed;
        rig.shutdown = u.shutdown || !!u.inoperable;
        rig.targetable = u.side !== 'union' && !u.destroyed;

        const z = (BAND_Z[u.range] ?? 0) + (u.side === 'union' ? 2.5 : 0);
        const list = next.filter((k) => k.range === u.range);
        const spread = laneSpread(list, u);
        rig.group.position.z += (z - rig.group.position.z) * 0.12;
        rig.group.position.x += (spread - rig.group.position.x) * 0.12;
        rig.proxy.position.set(rig.group.position.x, rig.kind === 'mech' ? 2.8 : 1.2, rig.group.position.z);

        // wrecked frames sag and go dark; shut-down ones slump.
        // Stick figures read the same flags straight in their frame loop.
        if (!rig.stick) {
          const body = rig.body as THREE.Object3D & { rotation: THREE.Euler };
          if (u.destroyed) {
            body.rotation.z = 0.42;
            body.position.y = -1.4;
          } else if (rig.shutdown) {
            body.rotation.z = 0.08;
            body.position.y = -0.12;
          } else {
            body.rotation.z = 0;
            body.position.y = 0;
          }
        }
      }
    },
    setTarget(id) {
      targetId = id;
    },
    fire(fromId, toId) {
      const from = rigs.get(fromId);
      const to = rigs.get(toId);
      if (!from || !to) return;
      if (from.stick) from.fireUntil = clock + 0.3;
      if (to.stick) to.hurtUntil = clock + 0.38;
      const start = new THREE.Vector3(from.group.position.x + 0.9, from.stick ? 1.25 : 3.0, from.group.position.z);
      const end = new THREE.Vector3(to.group.position.x, to.stick ? 1.15 : 2.6, to.group.position.z);
      muzzle(start, 0xffb060);
      tracer(start, end);
      window.setTimeout(() => sparks(end), 120);
    },
    beat(id, kind, holdMs) {
      // Less motion: no push-in, no shake, no slow-motion hold.
      if (calm) return;
      const rig = rigs.get(id);
      if (!rig) return;
      // The hold is the HUD's hold: the camera and the slow motion end together.
      beatLeft = Math.max(0.4, holdMs / 1000);
      shake = Math.min(1.4, shake + 0.9);
      const height = rig.kind === 'mech' ? 2.6 : 1.15;
      beatAt.set(rig.group.position.x, height, rig.group.position.z);
      // Three-quarter, low, and close: the hit fills the frame.
      beatCam.set(beatAt.x + 3.4, 2.5 + height * 0.4, beatAt.z + 11.4);
      sparks(beatAt);
      window.setTimeout(() => sparks(beatAt.clone().add(new THREE.Vector3(0, 1.5, 0))), 150);
    },
    resize,
    dispose() {
      disposed = true;
      cancelAnimationFrame(raf);
      canvas.removeEventListener('pointerdown', pick);
      for (const rig of rigs.values()) rig.stick?.texture.dispose();
      scene.traverse((o) => {
        const m = o as THREE.Mesh;
        if (m.geometry) m.geometry.dispose();
        const mat = (m as THREE.Mesh).material as THREE.Material | THREE.Material[] | undefined;
        if (Array.isArray(mat)) mat.forEach((x) => x.dispose());
        else mat?.dispose();
      });
      renderer.dispose();
    },
  };
}
