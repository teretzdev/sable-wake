import * as THREE from "three";
import { mergeGeometries } from "three/addons/utils/BufferGeometryUtils.js";

/** A box, rotated about Y first (then X/Z), then moved into place. */
export function box(w, h, d, x = 0, y = 0, z = 0, ry = 0, rx = 0, rz = 0) {
  const g = new THREE.BoxGeometry(w, h, d);
  if (ry || rx || rz) {
    g.applyMatrix4(new THREE.Matrix4().makeRotationFromEuler(new THREE.Euler(rx, ry, rz, "YXZ")));
  }
  g.translate(x, y, z);
  return g;
}

export function tube(r1, r2, h, seg, x = 0, y = 0, z = 0, rx = 0, ry = 0, rz = 0) {
  const g = new THREE.CylinderGeometry(r1, r2, h, seg);
  if (rx || ry || rz) {
    g.applyMatrix4(new THREE.Matrix4().makeRotationFromEuler(new THREE.Euler(rx, ry, rz, "YXZ")));
  }
  g.translate(x, y, z);
  return g;
}

/** A square section running from a to b, for braces, chains and cables. */
export function strut(a, b, w = 0.2, h = 0.2) {
  const dir = b.clone().sub(a);
  const len = Math.max(dir.length(), 1e-4);
  const g = new THREE.BoxGeometry(w, h, len);
  const up =
    Math.abs(dir.clone().normalize().y) > 0.94 ? new THREE.Vector3(1, 0, 0) : new THREE.Vector3(0, 1, 0);
  const m = new THREE.Matrix4().lookAt(a, b, up);
  m.setPosition(a.clone().add(b).multiplyScalar(0.5));
  g.applyMatrix4(m);
  return g;
}

/** Merges a pile of part geometries into one mesh, to keep draw calls down. */
export function addMerged(parent, geoms, material, name) {
  if (!geoms.length) return null;
  const geo = mergeGeometries(geoms, false);
  geoms.forEach((g) => g.dispose());
  const mesh = new THREE.Mesh(geo, material);
  mesh.name = name;
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}
