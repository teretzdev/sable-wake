// The Union walker as real geometry: hull plates, knee pins, piston rods, a
// cockpit and a hinged canopy, assembled from beams, boxes and cylinders.
// The shape comes from a MechSpec (see mechSpec.ts): legs, arms, cockpit,
// weapon mount and livery, so each frame on the table is its own machine.
// Nothing here draws to a screen — walkerShot.ts renders it once off screen and
// the UI reuses the picture, so a page can hold a dozen walkers for free.
import * as THREE from 'three';
import { mountGear } from './walkerGear';
import { DEFAULT_SPEC, type MechSpec } from './mechSpec';

export type WalkerVariant = 'heavy' | 'light' | 'quad';
export type WalkerTone = 'union' | 'npc';

const V = (x: number, y: number, z: number) => new THREE.Vector3(x, y, z);
const UP = new THREE.Vector3(0, 1, 0);

/** Points an object's local +Y axis from a to b. */
function alignBetween(obj: THREE.Object3D, a: THREE.Vector3, b: THREE.Vector3) {
  const dir = new THREE.Vector3().subVectors(b, a);
  obj.position.copy(a).addScaledVector(dir, 0.5);
  obj.quaternion.setFromUnitVectors(UP, dir.clone().normalize());
  return dir.length();
}

/** A box beam spanning two points. */
function strut(a: THREE.Vector3, b: THREE.Vector3, w: number, d: number, mat: THREE.Material) {
  const m = new THREE.Mesh(new THREE.BoxGeometry(w, a.distanceTo(b), d), mat);
  alignBetween(m, a, b);
  return m;
}

/** A cylinder spanning two points. */
function rod(a: THREE.Vector3, b: THREE.Vector3, r: number, mat: THREE.Material, seg = 10) {
  const m = new THREE.Mesh(new THREE.CylinderGeometry(r, r, a.distanceTo(b), seg), mat);
  alignBetween(m, a, b);
  return m;
}

function box(w: number, h: number, d: number, mat: THREE.Material) {
  return new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);
}

function at<T extends THREE.Object3D>(o: T, x: number, y: number, z: number): T {
  o.position.set(x, y, z);
  return o;
}

/* ---------------- materials ---------------- */

let panelTex: THREE.Texture | null = null;

/** Pitted, seamed hull plating, painted once and shared by every walker. */
function panelTexture(): THREE.Texture {
  if (panelTex) return panelTex;
  const c = document.createElement('canvas');
  c.width = 256;
  c.height = 256;
  const g = c.getContext('2d');
  if (!g) return (panelTex = new THREE.Texture());

  g.fillStyle = '#9b9b93';
  g.fillRect(0, 0, 256, 256);

  // pitting and dust
  for (let i = 0; i < 2600; i++) {
    const light = Math.random() < 0.5;
    const v = light ? 255 : 18;
    g.fillStyle = `rgba(${v},${v},${v},${0.03 + Math.random() * 0.08})`;
    g.beginPath();
    g.arc(Math.random() * 256, Math.random() * 256, 0.4 + Math.random() * 2.4, 0, Math.PI * 2);
    g.fill();
  }

  // plate seams, four to a side
  g.lineWidth = 2;
  for (const p of [0, 64, 128, 192]) {
    g.strokeStyle = 'rgba(26,21,17,0.5)';
    g.beginPath();
    g.moveTo(p + 0.5, 0);
    g.lineTo(p + 0.5, 256);
    g.stroke();
    g.beginPath();
    g.moveTo(0, p + 0.5);
    g.lineTo(256, p + 0.5);
    g.stroke();
    g.strokeStyle = 'rgba(255,255,255,0.12)';
    g.beginPath();
    g.moveTo(p + 2.5, 0);
    g.lineTo(p + 2.5, 256);
    g.stroke();
  }

  // rivets in the corners of each plate
  g.fillStyle = 'rgba(40,32,25,0.45)';
  for (const x of [14, 50, 78, 114, 142, 178, 206, 242]) {
    for (const y of [14, 50, 78, 114, 142, 178, 206, 242]) {
      g.beginPath();
      g.arc(x, y, 1.3, 0, Math.PI * 2);
      g.fill();
    }
  }

  // scratches and rust bleeds
  for (let i = 0; i < 80; i++) {
    const x = Math.random() * 256;
    const y = Math.random() * 256;
    const len = 4 + Math.random() * 26;
    g.strokeStyle = Math.random() < 0.35 ? 'rgba(122,72,38,0.3)' : 'rgba(24,20,16,0.16)';
    g.lineWidth = 0.6 + Math.random();
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + len * (Math.random() - 0.5), y + len * (Math.random() - 0.5));
    g.stroke();
  }

  const t = new THREE.CanvasTexture(c);
  t.wrapS = THREE.RepeatWrapping;
  t.wrapT = THREE.RepeatWrapping;
  t.colorSpace = THREE.SRGBColorSpace;
  panelTex = t;
  return t;
}

function materials(spec: MechSpec, damaged: boolean) {
  const tex = panelTexture();
  const union = spec.glow !== 0xe8b53f && spec.glow !== 0xff7a3c;

  const paint = (hex: number, roughness = 0.62) => {
    const col = new THREE.Color(hex);
    if (damaged) col.multiplyScalar(0.74);
    return new THREE.MeshStandardMaterial({
      map: tex,
      bumpMap: tex,
      bumpScale: 0.012,
      color: col,
      roughness,
      metalness: 0.42,
      envMapIntensity: 0.55,
    });
  };

  return {
    hull: paint(spec.hull),
    accent: paint(spec.accent, 0.5),
    chassis: paint(spec.trim),
    trim: paint(spec.trim, 0.64),
    steel: new THREE.MeshStandardMaterial({ color: 0xa9aeb1, roughness: 0.34, metalness: 1, envMapIntensity: 0.9 }),
    rubber: new THREE.MeshStandardMaterial({ color: 0x17191a, roughness: 0.95, metalness: 0.05 }),
    glass: new THREE.MeshPhysicalMaterial({
      color: 0xdfeef2,
      transparent: true,
      opacity: 0.28,
      roughness: 0.05,
      metalness: 0,
      clearcoat: 1,
      side: THREE.DoubleSide,
      envMapIntensity: 1.4,
      depthWrite: false,
    }),
    cockpit: new THREE.MeshStandardMaterial({
      color: union ? 0x08120f : 0x120d08,
      emissive: spec.glow,
      emissiveIntensity: damaged ? 0.55 : 1.5,
      roughness: 0.4,
    }),
    ember: new THREE.MeshStandardMaterial({ color: 0x2a1206, emissive: 0xff5a1e, emissiveIntensity: 2.6, roughness: 0.6 }),
  };
}

export type WalkerMats = ReturnType<typeof materials>;

type Mats = WalkerMats;

/* ---------------- the legs ---------------- */

interface LegShape {
  hip: THREE.Vector3;
  knee: THREE.Vector3;
  ankle: THREE.Vector3;
  /** Strut width, so a scout's legs are thin and a hauler's are thick. */
  w: number;
  /** Foot and pin size. */
  foot: number;
}

/**
 * One leg: foot pad, ankle pin, shin guard, piston, knee pin and thigh. The
 * same parts make every leg; only the joint positions and the size change.
 */
function leg(parent: THREE.Group, s: LegShape, side: number, m: Mats) {
  const { hip, knee, ankle, w, foot } = s;

  parent.add(at(box(0.68 * foot, 0.22 * foot, 1.06 * foot, m.hull), ankle.x, 0.12 * foot, ankle.z + 0.12));
  parent.add(at(box(0.62 * foot, 0.12 * foot, 0.3, m.steel), ankle.x, 0.07 * foot, ankle.z + 0.62 * foot));
  parent.add(at(box(0.56 * foot, 0.14 * foot, 0.24, m.rubber), ankle.x, 0.06 * foot, ankle.z - 0.3 * foot));
  parent.add(at(box(0.68 * foot, 0.05 * foot, 0.9 * foot, m.accent), ankle.x, 0.22 * foot, ankle.z + 0.1));

  const pin = new THREE.Mesh(new THREE.CylinderGeometry(0.17 * foot, 0.17 * foot, 0.66 * foot, 10), m.steel);
  pin.rotation.z = Math.PI / 2;
  pin.position.set(ankle.x, 0.52 * foot, ankle.z);
  parent.add(pin);

  // shin, guard and piston
  parent.add(strut(ankle.clone().setY(0.58), knee, 0.3 * w, 0.4 * w, m.hull));
  parent.add(
    strut(ankle.clone().setY(0.62).add(V(0, 0, 0.2 * w)), knee.clone().add(V(0, -0.12, 0.21 * w)), 0.16 * w, 0.12, m.accent),
  );
  parent.add(
    rod(
      ankle.clone().setY(0.52).add(V(-0.14 * side, 0, -0.16)),
      knee.clone().add(V(-0.16 * side, 0.1, -0.18)),
      0.09 * w,
      m.steel,
      8,
    ),
  );

  // knee pin and guard
  const kp = new THREE.Mesh(new THREE.CylinderGeometry(0.24 * w, 0.24 * w, 0.68, 12), m.steel);
  kp.rotation.z = Math.PI / 2;
  kp.position.copy(knee);
  parent.add(kp);
  parent.add(at(box(0.5 * w, 0.32, 0.32, m.accent), knee.x, knee.y + 0.2, knee.z + 0.16));

  // thigh
  parent.add(strut(knee.clone(), hip, 0.34 * w, 0.44 * w, m.hull));
  parent.add(rod(hip.clone().add(V(0, -0.1, -0.3)), knee.clone().add(V(0, 0.22, -0.3)), 0.09 * w, m.steel, 8));
}

/** The two hips and four legs a Mech's leg kind asks for. */
function legsFor(g: THREE.Group, spec: MechSpec, m: Mats) {
  const b = spec.build;

  if (spec.legs === 'quad') {
    for (const s of [-1, 1]) {
      for (const z of [0.52, -0.62]) {
        leg(
          g,
          {
            hip: V(0.36 * b * s, 1.94, z * 0.5),
            knee: V(0.74 * b * s, 1.22, z),
            ankle: V(0.8 * b * s, 0.44, z * 1.15),
            w: 1,
            foot: 1,
          },
          s,
          m,
        );
      }
    }
    return;
  }

  const shapes: Record<Exclude<MechSpec['legs'], 'quad'>, LegShape> = {
    // Straight knees, the standard fighting stance.
    biped: {
      hip: V(0.4 * b, 2.0, 0),
      knee: V(0.58 * b, 1.26, 0.1),
      ankle: V(0.52 * b, 0.44, 0.02),
      w: 1,
      foot: 1,
    },
    // Knees that bend the other way, for a light, fast frame.
    reverse: {
      hip: V(0.38 * b, 2.02, -0.06),
      knee: V(0.6 * b, 1.34, -0.36),
      ankle: V(0.5 * b, 0.46, 0.2),
      w: 0.8,
      foot: 0.86,
    },
    // Long thin legs and small feet, so the frame stands tall.
    stilt: {
      hip: V(0.32 * b, 2.1, 0),
      knee: V(0.44 * b, 1.18, 0.08),
      ankle: V(0.4 * b, 0.5, 0.02),
      w: 0.66,
      foot: 0.8,
    },
    // A wide, braced stance under a heavy body.
    heavy: {
      hip: V(0.54 * b, 1.94, 0),
      knee: V(0.74 * b, 1.12, 0.12),
      ankle: V(0.68 * b, 0.4, 0.02),
      w: 1.34,
      foot: 1.24,
    },
  };

  const shape = shapes[spec.legs as Exclude<MechSpec['legs'], 'quad'>] ?? shapes.biped;
  for (const s of [-1, 1]) {
    leg(
      g,
      {
        hip: V(shape.hip.x * s, shape.hip.y, shape.hip.z),
        knee: V(shape.knee.x * s, shape.knee.y, shape.knee.z),
        ankle: V(shape.ankle.x * s, shape.ankle.y, shape.ankle.z),
        w: shape.w,
        foot: shape.foot,
      },
      s,
      m,
    );
  }
}

/* ---------------- the chassis ---------------- */

/** The cockpit and its canopy, which is what a pilot's eye looks like. */
function cockpitOf(spec: MechSpec, m: Mats, canopyOpen: boolean) {
  const head = new THREE.Group();
  const h = spec.head;

  if (h === 'none') {
    // No glass: a sloped armour cowl over the pilot's well.
    head.add(at(box(0.72, 0.3, 0.62, m.hull), 0, 0.04, 0.04));
    head.add(at(box(0.66, 0.1, 0.5, m.accent), 0, 0.2, 0.04)).rotation.x = -0.18;
    head.add(at(box(0.4, 0.08, 0.04, m.cockpit), 0, -0.02, 0.35));
    return head;
  }

  if (h === 'dome') {
    head.add(at(box(0.66, 0.3, 0.58, m.hull), 0, 0, 0.04));
    const dome = new THREE.Mesh(new THREE.SphereGeometry(0.32, 16, 12, 0, Math.PI * 2, 0, Math.PI / 2), m.glass);
    dome.position.set(0, 0.14, 0.06);
    head.add(dome);
    head.add(at(new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.32, 0.06, 16), m.trim), 0, 0.14, 0.06));
    head.add(at(box(0.36, 0.16, 0.06, m.cockpit), 0, 0.08, 0.32));
    return head;
  }

  if (h === 'twin') {
    head.add(at(box(0.5, 0.42, 0.5, m.hull), 0, 0, 0.04));
    for (const s of [-1, 1]) {
      head.add(at(box(0.14, 0.14, 0.06, m.cockpit), 0.12 * s, 0.06, 0.3));
      head.add(at(box(0.18, 0.2, 0.1, m.chassis), 0.12 * s, 0.06, 0.26));
    }
    head.add(at(box(0.52, 0.06, 0.06, m.accent), 0, 0.22, 0.28));
    return head;
  }

  if (h === 'box') {
    // A square head with a full glass front and a brow plate.
    head.add(at(box(0.62, 0.46, 0.54, m.hull), 0, 0, 0.04));
    head.add(at(box(0.5, 0.28, 0.06, m.glass), 0, 0.02, 0.3));
    head.add(at(box(0.64, 0.1, 0.58, m.accent), 0, 0.22, 0.04));
    head.add(at(box(0.44, 0.1, 0.04, m.cockpit), 0, -0.02, 0.31));
    return head;
  }

  // visor: a low head with one wide slit
  head.add(at(box(0.62, 0.44, 0.54, m.hull), 0, 0, 0.04));
  head.add(at(box(0.66, 0.08, 0.58, m.trim), 0, 0.24, 0.04));
  head.add(at(box(0.46, 0.12, 0.06, m.cockpit), 0, 0.04, 0.3));
  return head;
}

function chassisOf(spec: MechSpec, m: Mats, canopyOpen: boolean) {
  const body = new THREE.Group();
  const b = spec.build;
  const h = spec.height;

  // hips, waist and torso
  body.add(at(box(0.98 * b, 0.36, 0.64, m.hull), 0, 2.06, 0));
  body.add(at(new THREE.Mesh(new THREE.CylinderGeometry(0.26, 0.3, 0.3, 12), m.steel), 0, 2.28, 0));
  body.add(at(box(1.12 * b, 0.9 * h, 0.78, m.hull), 0, 2.68, 0));
  body.add(at(box(0.94 * b, 0.52, 0.12, m.accent), 0, 2.76, 0.42)).rotation.x = -0.12;

  // livery, in the paint job this frame wears
  if (spec.livery === 'stripe') {
    for (const s of [-1, 1]) body.add(at(box(0.04, 0.4, 0.5, m.accent), 0.58 * b * s, 2.72, 0.02));
  } else if (spec.livery === 'band') {
    body.add(at(box(1.14 * b, 0.14, 0.8, m.accent), 0, 2.4, 0));
    for (const s of [-1, 1]) body.add(at(box(0.36, 0.1, 0.54, m.accent), 0.74 * b * s, 3.02, 0));
  } else if (spec.livery === 'chevron') {
    for (const s of [-1, 1]) {
      const stripe = box(0.5, 0.12, 0.06, m.accent);
      stripe.position.set(0.3 * b * s, 2.86, 0.42);
      stripe.rotation.z = 0.5 * s;
      body.add(stripe);
    }
    body.add(at(box(0.9 * b, 0.1, 0.08, m.accent), 0, 2.54, 0.42));
  } else if (spec.livery === 'hazard') {
    // Alternating plates on the hips and shoulders: the classic teeth.
    for (const s of [-1, 1]) {
      for (let i = 0; i < 4; i++) {
        body.add(at(box(0.16, 0.2, 0.66, i % 2 ? m.trim : m.accent), (0.36 + i * 0.17) * b * s, 2.06, 0));
      }
    }
    body.add(at(box(1.0 * b, 0.6, 0.1, m.accent), 0, 2.7, 0.42));
  }

  // backpack: radiator fins and two exhaust stubs
  body.add(at(box(0.74 * b, 0.64, 0.34, m.chassis), 0, 2.66, -0.52));
  for (let i = 0; i < 3; i++) body.add(at(box(0.6 * b, 0.06, 0.1, m.steel), 0, 2.8 - i * 0.15, -0.72));
  body.add(rod(V(0.26, 2.96, -0.62), V(0.3, 3.16, -0.74), 0.06, m.chassis, 6));
  body.add(rod(V(-0.26, 2.96, -0.62), V(-0.3, 3.16, -0.74), 0.06, m.chassis, 6));

  if (spec.cargo) {
    // A cargo rack, strapped over the radiator: this frame carries the haul.
    body.add(at(box(0.86 * b, 0.5, 0.2, m.trim), 0, 2.94, -0.86));
    for (const s of [-1, 1]) body.add(at(box(0.06, 0.7, 0.24, m.chassis), 0.4 * b * s, 2.9, -0.86));
    body.add(at(box(0.7 * b, 0.2, 0.22, m.hull), 0, 3.18, -0.86));
  }

  // shoulders
  for (const s of [-1, 1]) {
    body.add(at(box(0.34 * (spec.arms === 'heavy' ? 1.35 : 1), 0.44, 0.52, m.accent), 0.74 * b * s, 2.86, 0));
  }

  // cockpit
  const head = cockpitOf(spec, m, canopyOpen);
  head.position.set(0, 3.14 * h, 0.06);
  body.add(head);

  if (spec.antenna) body.add(rod(V(0.28, 3.3, 0), V(0.4, 3.92, -0.1), 0.02, m.steel, 5));

  if (canopyOpen) {
    // Hinged glass over the visor, raised for a pilot who is stepping in.
    const hinge = new THREE.Group();
    hinge.position.set(0, 3.3, 0.36);
    hinge.rotation.x = -1.05;
    const glass = box(0.46, 0.3, 0.05, m.glass);
    glass.position.set(0, -0.15, 0);
    hinge.add(glass);
    hinge.add(at(box(0.5, 0.04, 0.06, m.trim), 0, -0.3, 0.02));
    body.add(hinge);
  }

  return body;
}

/** One arm, from shoulder to wrist. Returns the wrist so a weapon can hang there. */
function arm(body: THREE.Group, side: number, spec: MechSpec, m: Mats): THREE.Vector3 {
  const b = spec.build;
  const thick = spec.arms === 'heavy' ? 1.5 : spec.arms === 'claw' ? 1.1 : spec.legs === 'stilt' ? 0.8 : 1;

  const sh = V(0.78 * b * side, 2.8, 0);
  const elbow = V(0.99 * b * side, 2.32, 0.08);
  const wrist = V(0.97 * b * side, 1.9, 0.14);

  body.add(strut(sh, elbow, 0.24 * thick, 0.3 * thick, m.hull));
  const pin = new THREE.Mesh(new THREE.CylinderGeometry(0.15 * thick, 0.15 * thick, 0.3 * thick, 10), m.steel);
  pin.rotation.z = Math.PI / 2;
  pin.position.copy(elbow);
  body.add(pin);
  body.add(strut(elbow, wrist, 0.22 * thick, 0.26 * thick, m.hull));
  body.add(at(box(0.26 * thick, 0.26, 0.28, m.chassis), wrist.x, wrist.y - 0.14, wrist.z));
  body.add(at(box(0.1, 0.22, 0.2, m.accent), wrist.x + 0.16 * side, wrist.y - 0.02, wrist.z));

  if (spec.arms === 'claw') {
    // Two heavy prongs, for a frame that grips its work.
    for (const s of [-1, 1]) {
      body.add(rod(wrist.clone().add(V(0.06 * s, -0.16, 0.1)), wrist.clone().add(V(0.12 * s, -0.24, 0.52)), 0.05, m.steel, 6));
    }
    body.add(at(box(0.3, 0.12, 0.18, m.accent), wrist.x, wrist.y - 0.2, wrist.z + 0.26));
  }

  return wrist;
}

/** The weapon the frame carries, on the mount its spec asks for. */
function mountWeapon(body: THREE.Group, spec: MechSpec, m: Mats, wrists: THREE.Vector3[]) {
  const b = spec.build;
  const rightShoulder = 0.78 * b;

  if (spec.mount === 'shoulder') {
    body.add(at(box(0.3, 0.24, 0.44, m.chassis), rightShoulder, 3.14, -0.02));
    body.add(rod(V(rightShoulder, 3.16, 0.15), V(rightShoulder, 3.16, 1.35), 0.075, m.steel, 8));
    body.add(at(box(0.16, 0.16, 0.22, m.trim), rightShoulder, 3.16, 1.42));
    body.add(at(box(0.34, 0.1, 0.3, m.accent), rightShoulder, 3.0, 0.1));
    return;
  }

  if (spec.mount === 'back') {
    // A mortar tube angled over the shoulder: lobs, does not shoot flat.
    body.add(at(box(0.5, 0.3, 0.36, m.chassis), -0.2, 3.0, -0.62));
    const tube = new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.13, 1.05, 12), m.steel);
    tube.position.set(-0.2, 3.36, -0.5);
    tube.rotation.x = -0.42;
    body.add(tube);
    body.add(at(new THREE.Mesh(new THREE.CylinderGeometry(0.14, 0.14, 0.1, 12), m.accent), -0.2, 3.84, -0.29));
    body.add(at(box(0.42, 0.1, 0.18, m.accent), -0.2, 2.86, -0.7));
    return;
  }

  if (spec.mount === 'forearm' && wrists.length) {
    for (const wrist of wrists) {
      body.add(rod(wrist.clone().add(V(0.05, -0.12, 0.1)), V(wrist.x + 0.05, wrist.y - 0.12, 1.06), 0.06, m.steel, 8));
      body.add(at(box(0.14, 0.14, 0.3, m.chassis), wrist.x + 0.05, wrist.y - 0.12, 0.78));
    }
    return;
  }

  if (spec.mount === 'nose') {
    body.add(at(box(0.24, 0.2, 0.5, m.chassis), 0, 2.42, 0.62));
    body.add(rod(V(0, 2.44, 0.8), V(0, 2.44, 1.55), 0.07, m.steel, 8));
    body.add(at(box(0.16, 0.16, 0.2, m.trim), 0, 2.44, 1.62));
    return;
  }

  if (spec.mount === 'handheld' && wrists.length) {
    // Both hands on one heavy tool: a mining rig, aimed at the ground ahead.
    const x = (wrists[0].x + wrists[wrists.length - 1].x) / 2;
    const y = wrists[0].y - 0.1;
    body.add(at(box(0.24, 0.24, 0.6, m.chassis), x, y, 0.3));
    const drill = new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.06, 1.1, 10), m.steel);
    drill.rotation.x = Math.PI / 2;
    drill.position.set(x, y, 1.1);
    body.add(drill);
    body.add(at(box(0.4, 0.12, 0.24, m.accent), x, y + 0.18, 0.42));
    body.add(at(new THREE.Mesh(new THREE.CylinderGeometry(0.24, 0.24, 0.14, 12), m.trim), x, y, 0.64));
  }
}

/* ---------------- the walker ---------------- */

export interface WalkerOptions {
  variant?: WalkerVariant;
  /** The frame's shape, limbs, cockpit, weapon mount and paint. */
  spec?: MechSpec;
  tone?: WalkerTone;
  damaged?: boolean;
  /** Mounted Systems and Modules, by name: one fitting each, as the run carries them. */
  gear?: string[];
}

/** A spec for a caller that only knows the old three silhouettes. */
const specForVariant = (variant: WalkerVariant): MechSpec => {
  if (variant === 'quad') return { ...DEFAULT_SPEC, id: 'plain-quad', legs: 'quad', arms: 'none', mount: 'nose' };
  if (variant === 'light') {
    return { ...DEFAULT_SPEC, id: 'plain-light', legs: 'reverse', arms: 'single', build: 0.84, height: 0.94, mount: 'forearm' };
  }
  return DEFAULT_SPEC;
};

export function buildWalker({ variant = 'heavy', spec, tone = 'union', damaged = false, gear = [] }: WalkerOptions = {}): THREE.Group {
  const shape = spec ?? specForVariant(variant);
  const m = materials(shape, damaged);
  const g = new THREE.Group();
  const quad = shape.legs === 'quad';
  const light = !quad && (shape.arms === 'single' || shape.build < 0.9);

  legsFor(g, shape, m);

  const body = chassisOf(shape, m, light);
  if (quad) body.position.y = -0.1;
  g.add(body);

  const wrists: THREE.Vector3[] = [];
  if (shape.arms !== 'none') {
    const sides = shape.arms === 'single' ? [1] : [-1, 1];
    for (const s of sides) wrists.push(arm(body, s, shape, m));
  }
  mountWeapon(body, shape, m, wrists);

  if (gear.length) mountGear(body, m, gear, { quad, light });

  if (damaged) {
    // battle damage: glowing breaches at the shoulder, hip and backpack
    const emberGeo = new THREE.SphereGeometry(0.055, 8, 6);
    for (const p of [V(-0.62, 1.94, 0.18), V(0.5, 2.44, -0.36), V(-0.24, 2.78, -0.72)]) {
      const e = new THREE.Mesh(emberGeo, m.ember);
      e.position.copy(p);
      g.add(e);
    }
  }

  if (light) g.scale.setScalar(0.94);
  return g;
}
