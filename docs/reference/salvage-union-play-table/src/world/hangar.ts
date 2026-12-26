// The start screen's hangar: six Mechs on their stalls in one dark bay, a camera
// that drifts until you look at one, and a close shot with the frame powered up
// when you step in. Built from code like the rest of the game: no models on disk.
import * as THREE from 'three';
import { buildWalker } from '../three/walkerModel';
import type { MechSpec } from '../three/mechSpec';
import { makeRenderer } from './wasteland';

export interface HangarMech {
  id: string;
  spec: MechSpec;
}

export interface HangarHandle {
  resize(): void;
  dispose(): void;
  /** Steps in to one Mech, or back to the wide shot with null. */
  focus(id: string | null): void;
}

interface Props {
  mechs: HangarMech[];
  onHover: (id: string | null) => void;
  onPick: (id: string) => void;
}

/** Where each Mech stands: two rows of three, front row nearer the camera. */
const STALLS: [number, number][] = [
  [-7.2, -3.4],
  [0, -3.4],
  [7.2, -3.4],
  [-7.2, 5.4],
  [0, 5.4],
  [7.2, 5.4],
];

interface Slot {
  id: string;
  walker: THREE.Group;
  lamp: THREE.PointLight;
  at: THREE.Vector3;
  glow: THREE.MeshBasicMaterial;
}

const WIDE_CAM = new THREE.Vector3(0, 3.4, 20.6);
const WIDE_LOOK = new THREE.Vector3(0, 1.9, 0.9);

export function createHangar(canvas: HTMLCanvasElement, opts: Props): HangarHandle {
  const renderer = makeRenderer(canvas);
  renderer.toneMappingExposure = 1.05;
  renderer.shadowMap.enabled = true;

  const scene = new THREE.Scene();
  scene.background = new THREE.Color(0x0a0806);
  scene.fog = new THREE.Fog(0x0a0806, 20, 46);

  const camera = new THREE.PerspectiveCamera(46, 1, 0.1, 90);
  camera.position.copy(WIDE_CAM);

  /** Where the camera is going, and what it is aimed at. Both are eased. */
  const aim = WIDE_CAM.clone();
  const lookAim = WIDE_LOOK.clone();
  const look = WIDE_LOOK.clone();

  // ------------------------------------------------------------------ room
  const floor = new THREE.Mesh(
    new THREE.PlaneGeometry(40, 30),
    new THREE.MeshStandardMaterial({ color: 0x1d1812, roughness: 0.94, metalness: 0.08 }),
  );
  floor.rotation.x = -Math.PI / 2;
  floor.receiveShadow = true;
  scene.add(floor);

  const grid = new THREE.GridHelper(40, 40, 0x35291f, 0x211a14);
  grid.position.y = 0.012;
  (grid.material as THREE.Material).transparent = true;
  (grid.material as THREE.Material).opacity = 0.5;
  scene.add(grid);

  const wallMat = new THREE.MeshStandardMaterial({ color: 0x1a1510, roughness: 0.9, metalness: 0.12 });
  const backWall = new THREE.Mesh(new THREE.BoxGeometry(40, 10, 0.6), wallMat);
  backWall.position.set(0, 5, -11);
  backWall.receiveShadow = true;
  scene.add(backWall);

  for (const side of [-1, 1]) {
    const wall = new THREE.Mesh(new THREE.BoxGeometry(0.6, 10, 30), wallMat);
    wall.position.set(side * 19.6, 5, 1);
    scene.add(wall);
  }

  const beamMat = new THREE.MeshStandardMaterial({ color: 0x2a2219, roughness: 0.8, metalness: 0.3 });
  for (let i = 0; i < 7; i++) {
    const beam = new THREE.Mesh(new THREE.BoxGeometry(0.5, 0.5, 29), beamMat);
    beam.position.set(-16 + i * 5.4, 7.4, 1);
    scene.add(beam);
  }

  // ---------------------------------------------------------------- stalls
  // Everything that belongs to a bay answers the pointer: the frame, its pad
  // and the paint ring. Pointing anywhere at the stall is enough.
  const pickables: THREE.Object3D[] = [];
  const slots: Slot[] = opts.mechs.slice(0, STALLS.length).map((mech, i) => {
    const [x, z] = STALLS[i];
    const at = new THREE.Vector3(x, 0, z);

    const pad = new THREE.Mesh(
      new THREE.BoxGeometry(5.6, 0.32, 5.6),
      new THREE.MeshStandardMaterial({ color: 0x241c15, roughness: 0.85, metalness: 0.2 }),
    );
    pad.position.set(x, 0.16, z);
    pad.receiveShadow = true;
    pad.castShadow = true;
    pad.userData.mechId = mech.id;
    scene.add(pad);
    pickables.push(pad);

    const walker = buildWalker({ spec: mech.spec, tone: 'union' });
    walker.position.set(x, 0.32, z);
    walker.scale.setScalar(1.08);
    walker.rotation.y = 0;
    walker.traverse((child) => {
      child.castShadow = true;
      child.userData.mechId = mech.id;
    });
    walker.userData.mechId = mech.id;
    scene.add(walker);
    pickables.push(walker);

    // The stall's own lamp: dim until the pointer or the camera finds it.
    const lamp = new THREE.PointLight(0xffbe86, 2.4, 17, 2);
    lamp.position.set(x, 5.4, z + 1.6);
    scene.add(lamp);

    const fixture = new THREE.Mesh(
      new THREE.BoxGeometry(2.6, 0.16, 0.45),
      new THREE.MeshStandardMaterial({ color: 0x3a2c1d, emissive: 0xffb066, emissiveIntensity: 0.35 }),
    );
    fixture.position.set(x, 6.7, z + 1.6);
    scene.add(fixture);

    const housing = new THREE.Mesh(new THREE.BoxGeometry(3, 0.42, 0.9), beamMat);
    housing.position.set(x, 7, z + 1.6);
    scene.add(housing);

    // A paint ring on the deck: the obvious target for the pointer.
    const glow = new THREE.MeshBasicMaterial({ color: 0xe2542c, transparent: true, opacity: 0.14 });
    const ring = new THREE.Mesh(new THREE.RingGeometry(1.9, 2.15, 56), glow);
    ring.rotation.x = -Math.PI / 2;
    ring.position.set(x, 0.34, z);
    ring.userData.mechId = mech.id;
    scene.add(ring);
    pickables.push(ring);

    return { id: mech.id, walker, lamp, at, glow };
  });

  // ------------------------------------------------------------------ light
  scene.add(new THREE.HemisphereLight(0x9fb6c2, 0x241a12, 0.85));
  const key = new THREE.DirectionalLight(0xffe0b8, 2.7);
  key.position.set(4, 9, 10);
  key.castShadow = true;
  key.shadow.mapSize.set(1024, 1024);
  key.shadow.camera.near = 1;
  key.shadow.camera.far = 40;
  key.shadow.camera.left = -14;
  key.shadow.camera.right = 14;
  key.shadow.camera.top = 12;
  key.shadow.camera.bottom = -8;
  scene.add(key);

  const rim = new THREE.DirectionalLight(0x8fc8d8, 0.9);
  rim.position.set(-8, 4, -6);
  scene.add(rim);

  // ------------------------------------------------------------ interaction
  const raycaster = new THREE.Raycaster();
  const pointer = new THREE.Vector2(-4, -4);
  let hovered: string | null = null;
  let focused: string | null = null;
  let poweredAt = 0;
  let downOn: string | null = null;

  const mechAt = (event: PointerEvent): string | null => {
    const rect = canvas.getBoundingClientRect();
    pointer.x = ((event.clientX - rect.left) / rect.width) * 2 - 1;
    pointer.y = -((event.clientY - rect.top) / rect.height) * 2 + 1;
    raycaster.setFromCamera(pointer, camera);
    const hits = raycaster.intersectObjects(pickables, true);
    return hits.length ? (hits[0].object.userData.mechId as string | undefined) ?? null : null;
  };

  const setHover = (id: string | null) => {
    if (hovered === id) return;
    hovered = id;
    opts.onHover(focused ? null : id);
  };

  const onMove = (event: PointerEvent) => {
    if (focused) return;
    setHover(mechAt(event));
  };

  const onDown = (event: PointerEvent) => {
    downOn = mechAt(event);
  };

  const onUp = (event: PointerEvent) => {
    const hit = mechAt(event);
    if (hit && hit === downOn) {
      opts.onPick(hit);
      setHover(null);
    }
    downOn = null;
  };

  const onLeave = () => setHover(null);

  canvas.addEventListener('pointermove', onMove);
  canvas.addEventListener('pointerdown', onDown);
  canvas.addEventListener('pointerup', onUp);
  canvas.addEventListener('pointerleave', onLeave);

  const resize = () => {
    const w = canvas.clientWidth || 640;
    const h = canvas.clientHeight || 420;
    renderer.setSize(w, h, false);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
  };
  resize();

  const focus = (id: string | null) => {
    focused = id;
    poweredAt = id ? performance.now() : 0;
    const slot = slots.find((s) => s.id === id);
    if (slot) {
      // Step in from the front, close enough to read the frame.
      const inward = slot.at.z > 0 ? 6.4 : 7.4;
      aim.set(slot.at.x * 0.86, 2.8, slot.at.z + inward);
      lookAim.set(slot.at.x, 1.8, slot.at.z);
    } else {
      aim.copy(WIDE_CAM);
      lookAim.copy(WIDE_LOOK);
    }
    opts.onHover(null);
  };

  // ------------------------------------------------------------------- loop
  let raf = 0;
  let last = performance.now();
  let t = 0;
  let disposed = false;

  const frame = (now: number) => {
    if (disposed) return;
    raf = requestAnimationFrame(frame);
    const dt = Math.min((now - last) / 1000, 0.05);
    last = now;
    t += dt;

    // The camera drifts on its own, so the hangar never looks like a still.
    if (!focused) {
      aim.set(
        WIDE_CAM.x + Math.sin(t * 0.16) * 0.85,
        WIDE_CAM.y + Math.sin(t * 0.11) * 0.22,
        WIDE_CAM.z + Math.cos(t * 0.13) * 0.6,
      );
    }
    const k = 1 - Math.exp(-dt * 3.4);
    camera.position.lerp(aim, k);
    look.lerp(lookAim, k);
    camera.lookAt(look);

    const sincePower = poweredAt ? (now - poweredAt) / 1000 : 99;

    for (const slot of slots) {
      const isHover = !focused && hovered === slot.id;
      const isFocus = focused === slot.id;
      const boost = isFocus ? 4.4 + Math.max(0, 1 - sincePower / 0.7) * 5 : isHover ? 4.6 : 0;
      slot.lamp.intensity += (2.4 + boost - slot.lamp.intensity) * Math.min(1, dt * 7);
      slot.glow.opacity += ((isFocus ? 0.7 : isHover ? 0.55 : 0.13) - slot.glow.opacity) * Math.min(1, dt * 7);

      // Idle sway, and a quick shiver as the reactor catches on selection.
      const bob = Math.sin(t * 0.8 + slot.at.x) * 0.01;
      const shiver = isFocus ? Math.sin(sincePower * 26) * Math.max(0, 1 - sincePower / 0.9) * 0.03 : 0;
      slot.walker.position.y = 0.32 + bob + shiver;
      const sway = Math.sin(t * 0.35 + slot.at.x) * 0.06;
      slot.walker.rotation.y += (sway - slot.walker.rotation.y) * Math.min(1, dt * 2);
    }

    renderer.render(scene, camera);
  };
  raf = requestAnimationFrame(frame);

  return {
    resize,
    focus,
    dispose() {
      disposed = true;
      cancelAnimationFrame(raf);
      canvas.removeEventListener('pointermove', onMove);
      canvas.removeEventListener('pointerdown', onDown);
      canvas.removeEventListener('pointerup', onUp);
      canvas.removeEventListener('pointerleave', onLeave);
      scene.traverse((obj) => {
        const mesh = obj as THREE.Mesh;
        if (mesh.geometry) mesh.geometry.dispose();
        const material = mesh.material as THREE.Material | THREE.Material[] | undefined;
        if (Array.isArray(material)) material.forEach((m) => m.dispose());
        else material?.dispose();
      });
      renderer.dispose();
    },
  };
}
