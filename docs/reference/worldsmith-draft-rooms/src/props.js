import * as THREE from "three";
import { seeded } from "./textures.js";
import { insidePoly, distToEdge } from "./mapWall.js";


/**
 * The yard floor, the raised pad inside the rampart (a slab, so the wall stands
 * above the moat), and standing water on top of it.
 */
export function buildGround(scene, mats, poly, { size = 2400, baseY = 0 } = {}) {
  const rnd = seeded(5);

  // vertex-coloured so the plane has metre-scale variation without any
  // texture repeat showing where one tile meets the next
  const groundGeo = new THREE.PlaneGeometry(size, size, 48, 48);
  const gpos = groundGeo.attributes.position;
  const colours = [];
  const dark = new THREE.Color(0x6d6252);
  const light = new THREE.Color(0x8f8269);
  const shade = new THREE.Color();
  for (let i = 0; i < gpos.count; i++) {
    const x = gpos.getX(i);
    const y = gpos.getY(i);
    const n =
      0.5 +
      0.28 * Math.sin(x * 0.011 + Math.sin(y * 0.007) * 2.1) * Math.cos(y * 0.009 - x * 0.004) +
      0.14 * Math.sin(x * 0.041 + y * 0.037);
    shade.copy(dark).lerp(light, Math.min(1, Math.max(0, n)));
    colours.push(shade.r, shade.g, shade.b);
  }
  groundGeo.setAttribute("color", new THREE.Float32BufferAttribute(colours, 3));

  const ground = new THREE.Mesh(groundGeo, mats.ground);
  ground.name = "yard ground";
  ground.rotation.x = -Math.PI / 2;
  ground.receiveShadow = true;
  scene.add(ground);

  const shape = new THREE.Shape(poly.map((p) => new THREE.Vector2(p.x, -p.y)));
  const slab = new THREE.Mesh(
    new THREE.ExtrudeGeometry(shape, { depth: baseY, bevelEnabled: false, curveSegments: 1 }),
    mats.yard,
  );
  slab.name = "yard pad";
  slab.rotation.x = -Math.PI / 2;
  slab.castShadow = true;
  slab.receiveShadow = true;
  scene.add(slab);

  for (let i = 0; i < 8; i++) {
    const p = pickInside(poly, rnd, 6);
    if (!p) continue;
    const r = 1.2 + rnd() * 2.4;
    const pool = new THREE.Mesh(new THREE.CircleGeometry(r, 22), mats.water);
    pool.rotation.x = -Math.PI / 2;
    pool.rotation.z = rnd() * Math.PI;
    pool.position.set(p.x, baseY + 0.045, p.y);
    scene.add(pool);
  }
}

export function pickInside(poly, rnd, clearance = 0) {
  for (let tries = 0; tries < 40; tries++) {
    const [[minX, minZ], [maxX, maxZ]] = bounds(poly);
    const p = new THREE.Vector2(minX + rnd() * (maxX - minX), minZ + rnd() * (maxZ - minZ));
    if (insidePoly(p, poly) && distToEdge(p, poly) > clearance) return p;
  }
  return null;
}

export function bounds(poly) {
  let minX = Infinity;
  let minZ = Infinity;
  let maxX = -Infinity;
  let maxZ = -Infinity;
  for (const p of poly) {
    minX = Math.min(minX, p.x);
    maxX = Math.max(maxX, p.x);
    minZ = Math.min(minZ, p.y);
    maxZ = Math.max(maxZ, p.y);
  }
  return [
    [minX, minZ],
    [maxX, maxZ],
  ];
}

