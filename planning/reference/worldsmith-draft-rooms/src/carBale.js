import * as THREE from "three";
import { mergeGeometries } from "three/addons/utils/BufferGeometryUtils.js";
import { seeded } from "./textures.js";

// One bale: a car pancaked to roughly a third of its height, then squeezed
// lengthways. Sized like a real baled shell so a stack reads as cars at any
// distance: 2.6 m long, 1.0 m tall, 1.6 m through the wall.
export const BALE_L = 2.62;
export const BALE_H = 0.99;
export const BALE_W = 1.62;

/**
 * A box with just enough segments to take the crumple. A bale draws 1,300
 * times over the wall, so this stays coarse: two or three segments a side is
 * all the dent needs, and the whole field then costs a fifth of the triangles.
 */
function part(w, h, d, x, y, z, rx = 0, ry = 0, rz = 0) {
  const geo = new THREE.BoxGeometry(
    w,
    h,
    d,
    Math.max(1, Math.min(3, Math.round(w * 1.4))),
    Math.max(1, Math.min(2, Math.round(h * 3))),
    Math.max(1, Math.min(3, Math.round(d * 1.6))),
  );
  const m = new THREE.Matrix4().makeRotationFromEuler(new THREE.Euler(rx, ry, rz));
  m.setPosition(x, y, z);
  geo.applyMatrix4(m);
  return geo;
}

/**
 * Dents every vertex along its normal with two crossed sine fields, so the
 * panels buckle in continuous folds rather than per-vertex noise, and squeezes
 * the top in to the crushed profile.
 */
function crumple(geo, amp) {
  const pos = geo.attributes.position;
  const nrm = geo.attributes.normal;
  for (let i = 0; i < pos.count; i++) {
    let x = pos.getX(i);
    let y = pos.getY(i);
    let z = pos.getZ(i);
    const k = Math.max(0, Math.min(1, y / BALE_H));
    x *= 1 - 0.07 * k;
    z *= 1 - 0.13 * k;
    const s =
      amp *
      (Math.sin(x * 2.4 + z * 1.9) * Math.cos(y * 4.1 - x * 0.7) +
        0.55 * Math.sin(z * 5.1 - y * 2.6) * Math.cos(x * 1.6 + z * 0.8));
    pos.setXYZ(i, x + nrm.getX(i) * s, y + nrm.getY(i) * s * 0.8, z + nrm.getZ(i) * s);
  }
  pos.needsUpdate = true;
  geo.computeVertexNormals();
  geo.computeBoundingSphere();
}

function makeBale(seed) {
  const rnd = seeded(seed);
  const solid = [];
  const dark = [];

  // lower body flattened onto the wheels
  solid.push(part(BALE_L, 0.4, BALE_W, 0, 0.2, 0));
  solid.push(part(BALE_L * 0.94, 0.26, BALE_W * 0.98, 0, 0.42, 0));
  // cabin collapsed towards the front, roof plate buckled and proud
  solid.push(part(BALE_L * 0.54, 0.26, BALE_W * 0.8, 0.06, 0.62, 0, 0, 0, 0.07));
  solid.push(part(BALE_L * 0.46, 0.12, BALE_W * 0.84, 0.14, 0.77, 0, 0, 0, 0.15));
  // bonnet and boot folded up over the crush
  solid.push(part(0.7, 0.2, BALE_W * 0.92, -BALE_L * 0.36, 0.5, 0, 0, 0, 0.3));
  solid.push(part(0.74, 0.18, BALE_W * 0.92, BALE_L * 0.36, 0.48, 0, 0, 0.04, -0.26));
  // fender bulges, one pair only: enough to break the slab silhouette
  for (const sx of [-1, 1]) {
    solid.push(part(0.9, 0.28, 0.16, sx * BALE_L * 0.27, 0.24, BALE_W / 2 - 0.02));
  }
  // torn sheet metal hanging off the ends
  const fins = 1 + Math.floor(rnd() * 2);
  for (let i = 0; i < fins; i++) {
    const sx = rnd() < 0.5 ? -1 : 1;
    solid.push(
      part(
        0.1,
        0.3 + rnd() * 0.24,
        0.45 + rnd() * 0.3,
        sx * (BALE_L / 2 - 0.12),
        0.26 + rnd() * 0.3,
        (rnd() - 0.5) * BALE_W * 0.7,
        rnd() * 0.5,
        rnd(),
        rnd() * 0.6,
      ),
    );
  }

  // glass band, tyres and bumpers: the details that still say "car"
  dark.push(part(BALE_L * 0.5, 0.15, BALE_W * 0.86, 0.06, 0.64, 0));
  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      const wheel = new THREE.CylinderGeometry(0.26, 0.26, 0.2, 6);
      wheel.rotateX(Math.PI / 2);
      wheel.translate(sx * BALE_L * 0.3, 0.14, sz * (BALE_W / 2 - 0.08));
      dark.push(wheel);
    }
    dark.push(part(0.14, 0.3, BALE_W * 0.96, sx * (BALE_L / 2 - 0.05), 0.22, 0));
  }

  const body = mergeGeometries(solid, false);
  const trim = mergeGeometries(dark, false);
  body.scale(1, 0.94 + rnd() * 0.1, 0.98 + rnd() * 0.05);
  trim.scale(1, 1, 1);
  crumple(body, 0.042);
  crumple(trim, 0.03);
  solid.forEach((g) => g.dispose());
  dark.forEach((g) => g.dispose());
  return { body, trim };
}

// faded yard paint: rust reds and ochres, chalked blues and greens, plenty of
// primer grey so the wall reads as scrap rather than stacked containers
const PAINT = [
  "#7c3a2f",
  "#8a5136",
  "#58604c",
  "#3d5160",
  "#a2957f",
  "#6a6457",
  "#817b6e",
  "#494a4b",
  "#6d5740",
  "#43605a",
  "#87724f",
  "#52485c",
  "#8d5d42",
  "#37484e",
  "#8b7f69",
  "#5c4d3f",
  "#746a58",
];

export function paintAt(rnd) {
  return PAINT[Math.floor(rnd() * PAINT.length)];
}

export function randomPaint() {
  return paintAt(Math.random);
}

const _primer = new THREE.Color(0x6f6555);
const _euler = new THREE.Euler(0, 0, 0, "YXZ");
const _quat = new THREE.Quaternion();
const _pos = new THREE.Vector3();
const _scale = new THREE.Vector3();

/**
 * Collects bale placements and turns them into three instanced meshes (one per
 * bale variant), so a mile of scrap wall draws in a handful of calls.
 */
export class BaleField {
  constructor(seed = 1337) {
    // one seeded stream for paint, variant and squash, so a rebuild of the same
    // scene lands the same bales in the same colours
    this.rnd = seeded(seed);
    this.variants = [makeBale(3), makeBale(19), makeBale(41)];
    this.slots = [[], [], []];
    this.count = 0;
    this.wallBales = 0;
  }

  add({ x, y, z, yaw = 0, lean = 0, roll = 0, scale = 1, color = paintAt(this.rnd), variant }) {
    const v = variant ?? Math.floor(this.rnd() * 3);
    _euler.set(lean, yaw, roll, "YXZ");
    _quat.setFromEuler(_euler);
    _pos.set(x, y, z);
    _scale.set(scale, scale * (0.97 + this.rnd() * 0.06), scale);
    const matrix = new THREE.Matrix4().compose(_pos, _quat, _scale);
    // knock the paint back towards primer so a thousand bales do not read as
    // a box of toy bricks
    const tint = new THREE.Color(color).lerp(_primer, 0.22);
    this.slots[v].push([matrix, tint]);
    this.count += 1;
  }

  /**
   * A bale as its own two meshes, tinted like the instanced ones. Used for the
   * loads on the crane hooks, which have to swing as a group.
   */
  place(parent, mats, { x = 0, y = 0, z = 0, yaw = 0, lean = 0, roll = 0, scale = 1, color, variant } = {}) {
    const v = variant ?? Math.floor(this.rnd() * 3);
    const jitter = 0.97 + this.rnd() * 0.06;
    const grp = new THREE.Group();
    const bodyMat = mats.bale.clone();
    bodyMat.color = new THREE.Color(color ?? paintAt(this.rnd)).lerp(_primer, 0.22);
    const body = new THREE.Mesh(this.variants[v].body, bodyMat);
    const trim = new THREE.Mesh(this.variants[v].trim, mats.trim);
    body.castShadow = body.receiveShadow = true;
    trim.receiveShadow = true;
    grp.add(body, trim);
    grp.position.set(x, y, z);
    grp.rotation.set(lean, yaw, roll, "YXZ");
    grp.scale.set(scale, scale * jitter, scale);
    parent.add(grp);
    this.count += 1;
    return grp;
  }

  build(parent, mats) {
    const meshes = [];
    this.variants.forEach((geo, i) => {
      const rows = this.slots[i];
      if (!rows.length) return;
      const body = new THREE.InstancedMesh(geo.body, mats.bale, rows.length);
      const trim = new THREE.InstancedMesh(geo.trim, mats.trim, rows.length);
      body.name = `bale body ${i}`;
      trim.name = `bale trim ${i}`;
      rows.forEach(([matrix, color], k) => {
        body.setMatrixAt(k, matrix);
        trim.setMatrixAt(k, matrix);
        body.setColorAt(k, color);
      });
      body.instanceMatrix.needsUpdate = true;
      trim.instanceMatrix.needsUpdate = true;
      if (body.instanceColor) body.instanceColor.needsUpdate = true;
      body.castShadow = true;
      body.receiveShadow = true;
      trim.receiveShadow = true;
      for (const mesh of [body, trim]) {
        mesh.frustumCulled = true;
        parent.add(mesh);
        meshes.push(mesh);
      }
    });
    return meshes;
  }
}
