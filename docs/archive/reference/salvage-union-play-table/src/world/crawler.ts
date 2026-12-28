// The crawler on the move: the hub's background is the Union Crawler from the
// repo's own model, plodding across the flats with the camera trailing in a slow
// orbit. The ground slips past under it, so the machine reads as travelling
// without ever leaving frame.
import * as THREE from 'three';
import { mergeGeometries } from 'three/examples/jsm/utils/BufferGeometryUtils.js';
import { buildCrawler } from './legacy/crawler.js';
import { buildCantina } from './legacy/cantina.js';
import { buildInterior } from './legacy/interior.js';
import { buildMechBay } from './legacy/mechbay.js';
import { createMaterials } from './legacy/textures.js';
import { buildWalker, type WalkerVariant } from '../three/walkerModel';
import type { MechSpec } from '../three/mechSpec';
import { buildWasteland, makeRenderer } from './wasteland';
import { conditionsFor, type Conditions } from './conditions';
import { DEFAULT_QUALITY, QUALITY, type Quality } from './quality';

/** Where the hub camera stands: outside the hull, or in one of its rooms. */
export type CrawlerView = 'exterior' | 'bridge' | 'cantina' | 'mechbay';

type RoomId = Exclude<CrawlerView, 'exterior'>;

/** What the run looks like from inside: food on, scrap banked, standing earned. */
export interface RoomState {
  /** Scrap in the bank, in every Tech Level. */
  scrap: number;
  /** True when this week's upkeep is paid: the cantina is serving. */
  fed: boolean;
  /** People out there who know the crew's name. */
  pins: number;
}

export interface CrawlerRunHandle {
  resize(): void;
  dispose(): void;
  /** Step inside a room, or back out to the orbit shot. */
  setView(view: CrawlerView): void;
  /** Swap the frame in the bay and the one walking alongside. */
  setMech(mech: CrawlerMech): void;
  /** Dress the rooms with this week's state. */
  setRoomState(state: RoomState): void;
  /** Turn the head: the arrow keys, from the hub. */
  look(yaw: number, pitch: number): void;
}

/** What the hub asks the page to do on a click, or when the frames are slow. */
export interface CrawlerHooks {
  /** A hatch in the room was clicked: walk the crew to that room. */
  onDoor?: (to: CrawlerView) => void;
  /** The frame in the bay was clicked: open the fitting list beside it. */
  onMech?: () => void;
  /** The first seconds of the hub ran slow. */
  onSlow?: (fps: number) => void;
}

/** The frame the run fields: its pattern, its damage, and the gear bolted to it. */
export interface CrawlerMech {
  variant?: WalkerVariant;
  /** The frame's body: legs, arms, cockpit, weapon mount and paint. */
  spec?: MechSpec;
  damaged?: boolean;
  gear?: string[];
}

/** Each room is a fixed shot: where the eye stands, where it looks and the lens. */
interface RoomShot {
  stand: THREE.Vector3;
  back: number;
  lift: number;
  yaw: number;
  pitch: number;
  fov: number;
}

/** A shot that looks straight at a point in the room, so the thing you came to
 *  see sits in the middle of the frame and not under a corner of the HUD. */
function aimed(stand: THREE.Vector3, aim: THREE.Vector3, back: number, fov: number): RoomShot {
  const d = aim.clone().sub(stand);
  // The camera looks down -Z at yaw 0, so +Z is at yaw π. Keep the result in
  // the arc the drag handler allows.
  let yaw = Math.atan2(-d.x, -d.z);
  if (yaw < 0) yaw += Math.PI * 2;
  return { stand, back, lift: 0, yaw, pitch: Math.atan2(d.y, Math.hypot(d.x, d.z)), fov };
}

const ROOM_SHOTS: Record<RoomId, RoomShot> = {
  // a step back from the glazing and a little low, so the holomap table, the
  // crew and the room frame the view instead of the glass
  bridge: { stand: new THREE.Vector3(0.1, -0.32, -1.35), back: 0, lift: 0, yaw: Math.PI, pitch: -0.13, fov: 70 },
  // just inside the hatch, looking down the mess toward the counter
  cantina: { stand: new THREE.Vector3(0, 0, 0), back: 0.3, lift: 0, yaw: Math.PI, pitch: -0.1, fov: 68 },
  // Back in the aft corner of the bay, aimed at your frame in the starboard
  // stall: the whole frame and the gear bolted to it sit in the middle of the
  // shot, with the bay door behind and the stripped scout to the left.
  mechbay: {
    ...aimed(new THREE.Vector3(-2.2, 0.55, -1.2), new THREE.Vector3(1.95, 0.85, 4.55), 0.5, 68),
    // A tall window keeps the HUD down the screen, so the frame lifts a little
    // to stand in the strip that is left.
    lift: -0.09,
  },
};

/** One hatch in each room, so the crew can walk on instead of cutting. */
const HATCHES: Record<RoomId, { to: CrawlerView; name: string; at: THREE.Vector3; yaw: number; wide: number; high: number }> = {
  bridge: { to: 'cantina', name: 'CANTINA', at: new THREE.Vector3(-2.74, -0.45, 1.2), yaw: Math.PI / 2, wide: 0.86, high: 1.7 },
  cantina: { to: 'mechbay', name: 'MECH BAY', at: new THREE.Vector3(2.42, -0.5, 5.35), yaw: -Math.PI / 2, wide: 1.08, high: 1.86 },
  mechbay: { to: 'bridge', name: 'BRIDGE', at: new THREE.Vector3(4.04, -0.55, 3.8), yaw: -Math.PI / 2, wide: 1.08, high: 1.9 },
};

/** A tall panel shows far less across a room than a wide one, so in a narrow
 *  frame the rooms widen their lens and stand a little further back. */
const NARROW_FROM = 1.25;
const NARROW_TO = 0.45;
const ROOM_FOV_MAX = 88;

/** Metres per second the ground moves under the feet. */
const SPEED = 2.4;
/** Radians per second the camera drifts around the hull. */
const ORBIT = 0.055;
/** Where the orbit starts, so the first view is three-quarter and not head-on. */
const ORBIT_START = 0.85;
/** The legacy crawler is modelled at settlement size; this brings it to frame. */
const CRAWLER_SCALE = 0.11;

/** Bake a static model into one mesh per material, keeping the same look.
 *  Anything in `skip` (a moving part) is left out of the bake. */
function mergeStatic(root: THREE.Object3D, skip?: Set<THREE.Object3D>): THREE.Group {
  root.updateMatrixWorld(true);
  const byMaterial = new Map<THREE.Material, THREE.BufferGeometry[]>();
  root.traverse((o) => {
    const mesh = o as THREE.Mesh;
    if (!mesh.isMesh) return;
    if (skip?.has(mesh)) return;
    const material = Array.isArray(mesh.material) ? mesh.material[0] : mesh.material;
    if (!material) return;
    let geo = mesh.geometry.clone();
    geo.applyMatrix4(mesh.matrixWorld);
    if (geo.index) geo = geo.toNonIndexed();
    for (const name of Object.keys(geo.attributes)) {
      if (name !== 'position' && name !== 'normal' && name !== 'uv') geo.deleteAttribute(name);
    }
    if (!geo.attributes.normal) geo.computeVertexNormals();
    if (!geo.attributes.uv) {
      geo.setAttribute('uv', new THREE.BufferAttribute(new Float32Array(geo.attributes.position.count * 2), 2));
    }
    const list = byMaterial.get(material) ?? [];
    list.push(geo);
    byMaterial.set(material, list);
  });

  const out = new THREE.Group();
  for (const [material, geos] of byMaterial) {
    const merged = mergeGeometries(geos, false);
    if (merged) out.add(new THREE.Mesh(merged, material));
    for (const geo of geos) geo.dispose();
  }
  return out;
}

/** A painted hatch plate, with the name of the room beyond it. */
function hatchLabel(text: string): THREE.CanvasTexture {
  const canvas = document.createElement('canvas');
  canvas.width = 512;
  canvas.height = 128;
  const x = canvas.getContext('2d') as CanvasRenderingContext2D;
  x.fillStyle = '#12100c';
  x.fillRect(0, 0, 512, 128);
  x.strokeStyle = '#d2601c';
  x.lineWidth = 7;
  x.strokeRect(4, 4, 504, 120);
  x.fillStyle = '#e8b06a';
  x.font = 'bold 54px "Arial Narrow", Impact, sans-serif';
  x.textAlign = 'center';
  x.textBaseline = 'middle';
  x.fillText(text, 268, 66);
  // a chevron, pointing the way the crew walks
  x.fillStyle = '#d2601c';
  x.beginPath();
  x.moveTo(28, 44);
  x.lineTo(46, 44);
  x.lineTo(64, 64);
  x.lineTo(46, 84);
  x.lineTo(28, 84);
  x.lineTo(46, 64);
  x.closePath();
  x.fill();
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

export function createCrawlerRun(
  canvas: HTMLCanvasElement,
  quality: Quality = DEFAULT_QUALITY,
  mechFit: CrawlerMech = {},
  hooks: CrawlerHooks = {},
  conditions: Conditions = conditionsFor(1),
): CrawlerRunHandle {
  // How much of the walking town to build. "Ultra-low" keeps the hull and the
  // legs and drops the deck settlement, which is the slow part to build.
  const spec = QUALITY[quality] ?? QUALITY[DEFAULT_QUALITY];
  const renderer = makeRenderer(canvas);
  const screenRatio = typeof window !== 'undefined' ? window.devicePixelRatio || 1 : 1;
  renderer.setPixelRatio(Math.min(screenRatio, spec.pixelRatio));
  renderer.shadowMap.enabled = false;
  renderer.toneMappingExposure = 1.06;
  // The OS asks for less motion, or the quality setting does: hold the shot
  // still instead of orbiting.
  const less = typeof window !== 'undefined' && !!window.matchMedia?.('(prefers-reduced-motion: reduce)').matches;
  const still = less || !spec.drift;

  const scene = new THREE.Scene();
  const camera = new THREE.PerspectiveCamera(42, 1, 0.5, 900);
  const world = buildWasteland(renderer, scene, { size: 320, dust: spec.dust, shadows: false, conditions });

  // The imported crawler's own paint: plate seams, rivets, rust runs, painted
  // bay signs and the bow decal. The wasteland has already painted that set, so
  // the hull and the rooms borrow it instead of a second, flat one.
  const textures = world.textures;
  const materials = createMaterials(textures);
  // The whole machine: hull, legs, gear, the scavenger layers and the town on
  // the deck. Static parts are merged by material; the moving parts (tarps,
  // banners, flags, awnings) are left out and animated each frame.
  // With cloth off, the awnings and flags are baked in with the hull instead of
  // being animated every frame.
  const built = buildCrawler(materials, textures, {
    detail: spec.town || spec.scavenger,
    town: spec.town,
    scavenger: spec.scavenger,
  });
  const animated: { obj: THREE.Object3D; axis: string; base: number; amp: number; speed: number; phase: number }[] =
    spec.cloth ? built.animated ?? [] : [];
  const moving = new Set<THREE.Object3D>();
  for (const a of animated) a.obj.traverse((o) => moving.add(o));
  const crawler = mergeStatic(built.root, moving);
  for (const a of animated) crawler.attach(a.obj);
  crawler.scale.setScalar(CRAWLER_SCALE);
  crawler.rotation.y = Math.PI / 2;
  scene.add(crawler);

  // At night the hull lights its own way: floods on the bow and both flanks,
  // aimed at the ground ahead, and a work lamp on the frame walking alongside.
  if (conditions.time === 'night') {
    for (const [x, z, tx, tz] of [
      [0, 10.6, 0, 40],
      [0, -10.6, 0, -40],
      [5.9, 0, 34, 0],
      [-5.9, 0, -34, 0],
    ]) {
      const flood = new THREE.SpotLight(0xffe2b4, 4.2, 0, 0.52, 0.55, 0);
      flood.position.set(x, 19.6, z);
      flood.target.position.set(tx, 0, tz);
      crawler.add(flood, flood.target);
    }
    // A warm lamp over the deck, so the hull and the town on it are not a
    // silhouette at night.
    const deckLamp = new THREE.PointLight(0xffc48a, 1.15, 0, 0);
    deckLamp.position.set(0, 24, 2);
    crawler.add(deckLamp);
    const walkLamp = new THREE.PointLight(0xffd9a8, 1.8, 0, 0);
    walkLamp.position.set(14, 7, -6);
    scene.add(walkLamp);
  }

  // The frame the run fields. Gear mounted in the bay shows on it here too:
  // the same walker model, with a fitting for every System and Module.
  const fit: CrawlerMech = { ...mechFit };
  const buildMech = () =>
    buildWalker({
      spec: fit.spec,
      tone: 'union',
      damaged: !!fit.damaged,
      gear: fit.gear ?? [],
    });

  // The pilot's Mech walks alongside, so the hub still shows the walker.
  const mechRig = new THREE.Group();
  mechRig.position.set(14, 0, -6);
  mechRig.rotation.y = Math.PI / 2;
  mechRig.scale.setScalar(1.3);
  mechRig.visible = !!spec.mech;
  if (mechRig.visible) mechRig.add(buildMech());
  scene.add(mechRig);

  /* ---------------- inside the hull: bridge, cantina, mech bay ---------------- */
  // The rooms stand at true human scale inside the hull, and only the room you
  // are in is drawn. They are far bigger than the hub's shrunk hull, so drawing
  // them in the outside shot would show boxes through the plate.
  const roomAnchors: Record<RoomId, THREE.Vector3> = {
    bridge: built.eyeLocal.clone(),
    cantina: built.cantinaEye.clone(),
    mechbay: built.mechBayEye.clone(),
  };
  const rooms: Partial<Record<RoomId, THREE.Group>> = {};
  const eyes: Partial<Record<RoomId, THREE.Vector3>> = {};
  // The rooms borrow the imported crawler's own signs, screens and holomap.
  const roomTex = world.textures;

  /** Everything a room shows about the run, kept beside the room. */
  let roomState: RoomState = { scrap: 0, fed: false, pins: 0 };
  const propGroups: Partial<Record<RoomId, THREE.Group>> = {};
  /** The cantina's cook, once the room is built: stirred and tossed on the clock. */
  let cantinaCook: { update(t: number): void } | null = null;

  const pinMat = new THREE.MeshStandardMaterial({ color: 0x2a1c0a, emissive: 0xffc267, emissiveIntensity: 2.4, roughness: 0.5 });
  const crateMat = new THREE.MeshStandardMaterial({ map: textures.panel, color: 0x7a5539, roughness: 0.95, metalness: 0.25 });
  const palletMat = new THREE.MeshStandardMaterial({ map: textures.panel, color: 0x6b5a3d, roughness: 1, metalness: 0.1 });
  const jacket = (color: number) => new THREE.MeshStandardMaterial({ map: textures.panel, color, roughness: 0.92, metalness: 0.06 });

  /** A crew member waiting at the counter, with a tray at chest height. */
  const patron = (x: number, z: number, ry: number, cloth: THREE.Material) => {
    const p = new THREE.Group();
    const legs = new THREE.Mesh(new THREE.CylinderGeometry(0.15, 0.18, 1.0, 8), materials.chassis);
    legs.position.y = 0.5;
    const torso = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.24, 0.62, 9), cloth);
    torso.position.y = 1.28;
    const head = new THREE.Mesh(new THREE.SphereGeometry(0.13, 12, 10), materials.hull);
    head.position.y = 1.72;
    const tray = new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.16, 0.04, 10), materials.steel);
    tray.position.set(0, 1.06, 0.24);
    p.add(legs, torso, head, tray);
    p.position.set(x, -1.46, z);
    p.rotation.y = ry;
    return p;
  };

  /** The props each room shows for the current state of the run. */
  const buildProps = (id: RoomId): void => {
    const have = propGroups[id];
    if (have) {
      have.parent?.remove(have);
      have.traverse((o) => {
        const m = o as THREE.Mesh;
        if (m.isMesh) m.geometry.dispose();
      });
    }
    const g = new THREE.Group();

    if (id === 'bridge') {
      // A pin on the holomap for every face who will take the crew's word.
      const count = Math.max(0, Math.min(8, Math.round(roomState.pins)));
      for (let i = 0; i < count; i++) {
        const a = i * 2.1 + 0.4;
        const r = 0.34 + (i % 3) * 0.14;
        const pin = new THREE.Mesh(new THREE.CylinderGeometry(0.018, 0.026, 0.14, 8), pinMat);
        pin.position.set(Math.cos(a) * r, -0.71, 0.78 + Math.sin(a) * r * 0.9);
        g.add(pin);
      }
      // The crawler itself: a steady ring at the edge of the map.
      const ring = new THREE.Mesh(new THREE.TorusGeometry(0.1, 0.012, 6, 18), pinMat);
      ring.rotation.x = -Math.PI / 2;
      ring.position.set(0.52, -0.76, 0.5);
      g.add(ring);
    } else if (id === 'cantina') {
      if (roomState.fed) {
        // The cook is serving: a queue beside the cart, mugs on the near table
        // and the lamps up over it, so a fed crawler reads from the hatch.
        g.add(patron(1.85, 2.95, -Math.PI / 2, jacket(0x415c52)));
        g.add(patron(1.9, 3.45, -Math.PI / 2, jacket(0x7c4b2c)));
        g.add(patron(1.78, 3.88, -Math.PI / 2 - 0.2, jacket(0x3d4a5c)));
        for (const [mx, mz] of [[-1.05, 1.78], [0.35, 2.05], [0.9, 2.0]]) {
          const mug = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.045, 0.11, 8), materials.hull);
          mug.position.set(mx, -0.55, mz);
          g.add(mug);
        }
        const warm = new THREE.PointLight(0xffc48a, 11, 7, 2);
        warm.position.set(-0.1, 1.1, 3.0);
        g.add(warm);
      } else {
        // Nothing is cooking: the tables are bare and the trays are stacked.
        for (let i = 0; i < 3; i++) {
          const tray = new THREE.Mesh(new THREE.CylinderGeometry(0.19, 0.17, 0.03, 12), materials.steel);
          tray.position.set(-1.1, -0.6 + i * 0.035, 2.2);
          g.add(tray);
        }
        const cup = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.045, 0.11, 8), materials.hull);
        cup.position.set(0.2, -0.56, 2.4);
        cup.rotation.z = Math.PI / 2;
        g.add(cup);
      }
    } else {
      // The Mech bay: the bank on the deck, in crates.
      const crates = Math.min(9, Math.max(0, Math.round(roomState.scrap / 5)));
      if (crates > 0) {
        const pallet = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.12, 1.2), palletMat);
        pallet.position.set(0.05, -1.7 + 0.06, 5.2);
        g.add(pallet);
        for (let i = 0; i < crates; i++) {
          const row = Math.floor(i / 3);
          const col = i % 3;
          const box = new THREE.Mesh(new THREE.BoxGeometry(0.54, 0.5, 0.54), crateMat);
          box.position.set(-0.38 + col * 0.56, -1.7 + 0.37 + row * 0.52, 5.2 + (col % 2 === 0 ? -0.04 : 0.04));
          box.rotation.y = (i % 3) * 0.14 - 0.14;
          g.add(box);
        }
      }
    }

    propGroups[id] = g;
    rooms[id]?.add(g);
  };

  // Built on first visit: each room costs time and memory, and most visits
  // never go inside.
  let mechSlot: THREE.Group | null = null;
  const markMech = (o: THREE.Object3D) =>
    o.traverse((n) => {
      n.userData.mech = 'frame';
    });

  const buildHatch = (id: RoomId): THREE.Group => {
    const spec2 = HATCHES[id];
    const g = new THREE.Group();
    g.position.copy(spec2.at);
    g.rotation.y = spec2.yaw;

    const frame = new THREE.Mesh(new THREE.BoxGeometry(spec2.wide + 0.2, spec2.high + 0.2, 0.12), materials.chassis);
    g.add(frame);
    const glowRim = new THREE.Mesh(
      new THREE.PlaneGeometry(spec2.wide + 0.04, spec2.high + 0.04),
      new THREE.MeshBasicMaterial({ color: 0xffa552, toneMapped: false }),
    );
    glowRim.position.z = 0.07;
    g.add(glowRim);
    const leaf = new THREE.Mesh(new THREE.BoxGeometry(spec2.wide, spec2.high, 0.05), materials.hull);
    leaf.position.z = 0.09;
    g.add(leaf);
    // ribs across the leaf, and a handle
    for (let i = 0; i < 4; i++) {
      const rib = new THREE.Mesh(new THREE.BoxGeometry(spec2.wide - 0.1, 0.05, 0.04), materials.chassis);
      rib.position.set(0, -spec2.high / 2 + 0.28 + i * ((spec2.high - 0.5) / 3), 0.12);
      g.add(rib);
    }
    const handle = new THREE.Mesh(new THREE.CylinderGeometry(0.03, 0.03, 0.24, 8), materials.steel);
    handle.position.set(spec2.wide / 2 - 0.16, 0.05, 0.16);
    handle.rotation.z = Math.PI / 2;
    g.add(handle);

    // the sign over the hatch, so the way on is readable
    const label = new THREE.Mesh(
      new THREE.PlaneGeometry(0.82, 0.21),
      new THREE.MeshBasicMaterial({ map: hatchLabel(spec2.name), toneMapped: false }),
    );
    label.position.set(0, spec2.high / 2 + 0.23, 0.1);
    g.add(label);

    g.traverse((o) => {
      o.userData.door = spec2.to;
    });
    return g;
  };

  const ensureRoom = (id: RoomId): THREE.Group => {
    const have = rooms[id];
    if (have) return have;
    const builtRoom =
      id === 'bridge'
        ? buildInterior(materials, roomTex)
        : id === 'cantina'
          ? buildCantina(materials, roomTex)
          : buildMechBay(materials, roomTex, { mech: buildMech() });
    if (id === 'mechbay') {
      mechSlot = (builtRoom as { mechSlot?: THREE.Group }).mechSlot ?? null;
      if (mechSlot) markMech(mechSlot);
    }
    if (id === 'cantina') cantinaCook = (builtRoom as { cook?: { update(t: number): void } }).cook ?? null;
    const group = builtRoom.group as THREE.Group;
    crawler.updateMatrixWorld(true);
    group.position.copy(roomAnchors[id]).applyMatrix4(crawler.matrixWorld);
    group.visible = false;
    group.add(buildHatch(id));
    scene.add(group);
    rooms[id] = group;
    eyes[id] = group.position.clone().add(ROOM_SHOTS[id].stand);
    buildProps(id);
    return group;
  };

  const setRoomState = (next: RoomState) => {
    if (next.scrap === roomState.scrap && next.fed === roomState.fed && next.pins === roomState.pins) return;
    roomState = { scrap: next.scrap, fed: next.fed, pins: next.pins };
    (Object.keys(rooms) as RoomId[]).forEach((id) => buildProps(id));
  };

  const narrowness = () =>
    THREE.MathUtils.clamp((NARROW_FROM - camera.aspect) / (NARROW_FROM - NARROW_TO), 0, 1);

  const view = {
    mode: 'exterior' as CrawlerView,
    look: { yaw: Math.PI, pitch: -0.13 },
    tween: null as null | { p0: THREE.Vector3; p1: THREE.Vector3; q0: THREE.Quaternion; q1: THREE.Quaternion; t: number; dur: number },
    dragging: false,
    moved: 0,
    lastX: 0,
    lastY: 0,
  };

  const roomPose = (id: RoomId): { pos: THREE.Vector3; quat: THREE.Quaternion; fov: number } => {
    ensureRoom(id);
    const shot = ROOM_SHOTS[id];
    const k = narrowness();
    const pos = (eyes[id] as THREE.Vector3).clone();
    pos.z -= shot.back * k;
    const quat = new THREE.Quaternion().setFromEuler(new THREE.Euler(view.look.pitch + shot.lift * k, view.look.yaw, 0, 'YXZ'));
    return { pos, quat, fov: THREE.MathUtils.lerp(shot.fov, Math.min(ROOM_FOV_MAX, shot.fov * 1.28), k) };
  };

  // The outside shot: a slow orbit around the hull, from three-quarter front.
  const exteriorPose = (t: number) => {
    const sway = still ? 0 : t;
    const angle = ORBIT_START + sway * ORBIT;
    // A portrait window sees less sideways: step back so the whole hull fits.
    const fit = camera.aspect < 0.9 ? 1.55 : 1;
    const radius = (46 + Math.sin(sway * 0.05) * 2.5) * fit;
    const pos = new THREE.Vector3(Math.cos(angle) * radius, 18 + Math.sin(sway * 0.08) * 1, Math.sin(angle) * radius);
    const m = new THREE.Matrix4().lookAt(pos, new THREE.Vector3(0, 8, 0), camera.up);
    return { pos, quat: new THREE.Quaternion().setFromRotationMatrix(m) };
  };

  const startTween = (pos: THREE.Vector3, quat: THREE.Quaternion) => {
    view.tween = { p0: camera.position.clone(), p1: pos.clone(), q0: camera.quaternion.clone(), q1: quat.clone(), t: 0, dur: 1 };
  };

  const setView = (next: CrawlerView) => {
    if (next === view.mode) return;
    if (next === 'exterior') {
      const pose = exteriorPose(t);
      startTween(pose.pos, pose.quat);
    } else {
      view.look.yaw = ROOM_SHOTS[next].yaw;
      view.look.pitch = ROOM_SHOTS[next].pitch;
      const pose = roomPose(next);
      startTween(pose.pos, pose.quat);
    }
    view.mode = next;
    // Only the room you stand in is drawn: each one is bigger than the hull.
    (Object.keys(rooms) as RoomId[]).forEach((id) => {
      (rooms[id] as THREE.Group).visible = id === next;
    });
    // The walking town is the whole hull at hub scale, so a copy of it stands
    // in the middle of every room. The bay is sealed: hide it there, or its
    // plating fills the shot behind your frame. The other rooms keep it, seen
    // through their glass.
    crawler.visible = next !== 'mechbay';
  };

  /** Mounted gear changed: put the new fit in the stall and on the walker. */
  const setMech = (next: CrawlerMech) => {
    const key = (m: CrawlerMech) => `${m.spec?.id ?? m.variant ?? 'heavy'}|${m.damaged ? 1 : 0}|${(m.gear ?? []).join(',')}`;
    if (key(next) === key(fit)) return;
    fit.spec = next.spec;
    fit.variant = next.variant;
    fit.damaged = next.damaged;
    fit.gear = next.gear;
    if (mechRig.visible) {
      mechRig.clear();
      mechRig.add(buildMech());
    }
    if (mechSlot) {
      mechSlot.clear();
      const frame = buildMech();
      markMech(frame);
      mechSlot.add(frame);
    }
  };

  const clampLook = () => {
    view.look.pitch = Math.max(-0.9, Math.min(0.5, view.look.pitch));
    view.look.yaw = Math.max(Math.PI - 1.5, Math.min(Math.PI + 1.5, view.look.yaw));
  };

  /* ---------------- clicking a hatch, or the frame in the bay ---------------- */
  const ray = new THREE.Raycaster();
  const ndc = new THREE.Vector2();

  const tagOf = (start: THREE.Object3D | null, key: string): string | null => {
    for (let n = start; n; n = n.parent) {
      const value = n.userData[key];
      if (typeof value === 'string') return value;
    }
    return null;
  };

  /** What the click landed on, if it was a thing you can walk to or work on. */
  const pick = (clientX: number, clientY: number) => {
    if (view.mode === 'exterior' || view.tween) return;
    const group = rooms[view.mode as RoomId];
    if (!group) return;
    const rect = canvas.getBoundingClientRect();
    ndc.set(((clientX - rect.left) / rect.width) * 2 - 1, -((clientY - rect.top) / rect.height) * 2 + 1);
    ray.setFromCamera(ndc, camera);
    const hits = ray.intersectObject(group, true);
    for (const hit of hits) {
      const door = tagOf(hit.object, 'door');
      if (door) {
        hooks.onDoor?.(door as CrawlerView);
        return;
      }
      if (tagOf(hit.object, 'mech')) {
        hooks.onMech?.();
        return;
      }
    }
  };

  // Look around a room by dragging. The outside shot is left to the orbit.
  const onDown = (e: PointerEvent) => {
    if (view.mode === 'exterior' || view.tween) return;
    view.dragging = true;
    view.moved = 0;
    view.lastX = e.clientX;
    view.lastY = e.clientY;
    try {
      canvas.setPointerCapture?.(e.pointerId);
    } catch {
      // a pointer the browser no longer tracks: the drag still works
    }
  };
  const onMove = (e: PointerEvent) => {
    if (!view.dragging) return;
    view.look.yaw -= (e.clientX - view.lastX) * 0.0035;
    view.look.pitch -= (e.clientY - view.lastY) * 0.0035;
    view.moved += Math.abs(e.clientX - view.lastX) + Math.abs(e.clientY - view.lastY);
    clampLook();
    view.lastX = e.clientX;
    view.lastY = e.clientY;
  };
  const onUp = (e: PointerEvent) => {
    if (!view.dragging) return;
    view.dragging = false;
    // A drag looks around; a tap on a hatch walks, a tap on the frame opens it.
    if (view.moved < 8) pick(e.clientX, e.clientY);
  };
  // The arrow keys turn the head, so the rooms can be looked at without a mouse.
  const onKey = (e: KeyboardEvent) => {
    if (view.mode === 'exterior') return;
    const target = e.target as HTMLElement | null;
    if (target && /^(INPUT|TEXTAREA|SELECT)$/.test(target.tagName)) return;
    const step = 0.1;
    if (e.key === 'ArrowLeft') view.look.yaw += step;
    else if (e.key === 'ArrowRight') view.look.yaw -= step;
    else if (e.key === 'ArrowUp') view.look.pitch += step;
    else if (e.key === 'ArrowDown') view.look.pitch -= step;
    else return;
    clampLook();
    e.preventDefault();
  };

  const look = (yaw: number, pitch: number) => {
    view.look.yaw += yaw;
    view.look.pitch += pitch;
    clampLook();
  };

  canvas.addEventListener('pointerdown', onDown);
  window.addEventListener('pointermove', onMove);
  window.addEventListener('pointerup', onUp);
  window.addEventListener('keydown', onKey);

  const resize = () => {
    const w = canvas.clientWidth || window.innerWidth;
    const h = canvas.clientHeight || window.innerHeight;
    renderer.setSize(w, h, false);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
  };
  resize();

  let raf = 0;
  let last = performance.now();
  let t = 0;
  let lastScreen = -1;
  let disposed = false;
  // The first seconds decide whether this machine can carry the deck town.
  let probeFrames = 0;
  let probeTime = 0;
  let probed = false;

  const frame = (now: number) => {
    if (disposed) return;
    raf = requestAnimationFrame(frame);
    const raw = Math.max(0, (now - last) / 1000);
    const dt = Math.min(raw, 0.05);
    last = now;
    t += dt;

    if (!probed) {
      probeFrames += 1;
      probeTime += raw;
      if (probeFrames > 8) {
        probed = true;
        const fps = probeFrames / Math.max(0.001, probeTime);
        if (fps < 12) hooks.onSlow?.(fps);
      }
    }

    world.update(dt, t);
    if (view.mode === 'cantina') cantinaCook?.update(t);
    const sway = still ? 0 : t;

    if (!still) {
      // The treadmill: ground slips past, so the crawler keeps its place in frame.
      world.scroll(SPEED * dt);
    }

    // A walking town rolls on its legs: a slow rise and fall, and a lean.
    crawler.position.y = Math.sin(sway * 0.8) * 0.16;
    crawler.rotation.z = Math.sin(sway * 0.8 + 0.5) * 0.008;

    // Cloth on the deck and the flanks: tarps, banners, awnings and flags.
    for (const a of animated) {
      if (a.obj.parent !== crawler) continue;
      const s = Math.sin(sway * a.speed + a.phase) * a.amp;
      (a.obj.rotation as unknown as Record<string, number>)[a.axis] = a.base + s;
    }
    if (mechRig.visible) mechRig.position.y = Math.abs(Math.sin(sway * 1.4)) * 0.06;

    /* ---------------- the shot ---------------- */
    // Inside a room the lens widens in a narrow frame and the near plane comes
    // in, because the room is shrunk with the hull. Outside it is the orbit.
    const room = view.mode === 'exterior' ? null : view.mode;
    const targetFov = room ? roomPose(room).fov : 42;
    const targetNear = room ? 0.3 : 0.5;
    if (camera.near !== targetNear) {
      camera.near = targetNear;
      camera.updateProjectionMatrix();
    }

    if (view.tween) {
      view.tween.t += dt;
      const k = Math.min(1, view.tween.t / view.tween.dur);
      const e = k < 0.5 ? 4 * k * k * k : 1 - Math.pow(-2 * k + 2, 3) / 2;
      camera.position.lerpVectors(view.tween.p0, view.tween.p1, e);
      camera.quaternion.slerpQuaternions(view.tween.q0, view.tween.q1, e);
      if (k >= 1) view.tween = null;
    } else if (room) {
      const pose = roomPose(room);
      camera.position.copy(pose.pos);
      camera.quaternion.copy(pose.quat);
    } else {
      const pose = exteriorPose(t);
      camera.position.copy(pose.pos);
      camera.lookAt(0, 8, 0);
    }

    if (Math.abs(camera.fov - targetFov) > 0.05) {
      camera.fov += (targetFov - camera.fov) * Math.min(1, dt * 4);
      camera.updateProjectionMatrix();
    }

    // The command bay screens are live while you stand in the bridge.
    if (view.mode === 'bridge' && t - lastScreen > 0.1) {
      lastScreen = t;
      (roomTex.screens ?? []).forEach((s: { draw?: (time: number) => void }) => s.draw?.(t));
    }

    renderer.render(scene, camera);
  };
  raf = requestAnimationFrame(frame);

  return {
    resize,
    setView,
    setMech,
    setRoomState,
    look,
    dispose() {
      disposed = true;
      cancelAnimationFrame(raf);
      canvas.removeEventListener('pointerdown', onDown);
      window.removeEventListener('pointermove', onMove);
      window.removeEventListener('pointerup', onUp);
      window.removeEventListener('keydown', onKey);
      scene.traverse((o) => {
        const m = o as THREE.Mesh;
        if (m.geometry) m.geometry.dispose();
        const mat = m.material as THREE.Material | THREE.Material[] | undefined;
        if (Array.isArray(mat)) mat.forEach((x) => x.dispose());
        else mat?.dispose();
      });
      renderer.dispose();
    },
  };
}
