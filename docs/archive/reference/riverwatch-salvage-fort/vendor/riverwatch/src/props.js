import * as THREE from "three";
import { seeded } from "./textures.js";
import { paintAt, BALE_H, BALE_L, BALE_W } from "./carBale.js";
import { CENTRE, MUSTER, CELLS, PONDS, CRATE_SPOTS } from "./yard.js";
import { box, addMerged } from "./parts.js";

const COURSE = BALE_H * 0.94;
const DRUM_COLOURS = ["#7d3a2a", "#3f5b46", "#4c5560", "#8a7a58", "#6a5040", "#2f3a3f"];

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

  for (const p of PONDS) {
    const r = 1.6 + rnd() * 1.2;
    const pool = new THREE.Mesh(new THREE.CircleGeometry(r, 22), mats.water);
    pool.rotation.x = -Math.PI / 2;
    pool.rotation.z = rnd() * Math.PI;
    pool.position.set(p.x, baseY + 0.06, p.y);
    pool.name = "standing water";
    scene.add(pool);
  }
}

/* ------------------------------------------------------------ stock cells */

const tangentOf = (yaw) => new THREE.Vector2(Math.cos(yaw), -Math.sin(yaw));
const acrossOf = (tan) => new THREE.Vector2(tan.y, -tan.x);

/** A stack of baled cars, its long axis running along the stock row. */
function baleRack(field, cell, baseY, rnd, { cols = 2, rows = 2, courses = 2 } = {}) {
  const tan = tangentOf(cell.yaw);
  const rad = acrossOf(tan);
  for (let c = 0; c < courses; c++) {
    for (let r = 0; r < rows; r++) {
      for (let k = 0; k < cols; k++) {
        const along = (k - (cols - 1) / 2) * (BALE_L + 0.06);
        const across = (r - (rows - 1) / 2) * (BALE_W + 0.3);
        field.add({
          x: cell.at.x + tan.x * along + rad.x * across,
          y: baseY + c * COURSE + 0.02,
          z: cell.at.y + tan.y * along + rad.y * across,
          yaw: cell.yaw + (rnd() - 0.5) * 0.04,
          lean: (rnd() - 0.5) * 0.02,
          roll: (rnd() - 0.5) * 0.04,
          scale: 0.96 + rnd() * 0.05,
          color: paintAt(rnd),
        });
      }
    }
  }
}

/** The cairn of baled cars on the muster yard: the fort's landmark. */
function buildMuster(scene, field, mats, baseY, rnd) {
  addMerged(
    scene,
    [box(6.6, 0.22, 5.4, CENTRE.x, baseY + 0.11, CENTRE.y)],
    mats.steel,
    "muster plate",
  );

  // five tiers, turning a quarter each course, so it climbs like a cairn
  const tiers = [
    { n: 4, across: 1.55 },
    { n: 3, across: 1.7 },
    { n: 2, across: 1.7 },
    { n: 1, across: 0 },
    { n: 1, across: 0 },
  ];
  let y = baseY + 0.24;
  tiers.forEach((tier, t) => {
    const yaw = (t * Math.PI) / 2;
    const tan = tangentOf(yaw);
    const rad = acrossOf(tan);
    for (let i = 0; i < tier.n; i++) {
      const off = (i - (tier.n - 1) / 2) * tier.across;
      field.add({
        x: CENTRE.x + tan.x * off + rad.x * (t % 2 ? 0.4 : 0),
        y,
        z: CENTRE.y + tan.y * off + rad.y * (t % 2 ? 0.4 : 0),
        yaw: yaw + (rnd() - 0.5) * 0.06,
        roll: (rnd() - 0.5) * 0.04,
        scale: 0.97,
        color: paintAt(rnd),
      });
    }
    y += COURSE;
  });

  // a bollard line of tyres laid round the muster yard, with gaps where the
  // aisles come in, so the square reads as a yard and not a walled pen
  const tyreGeo = new THREE.TorusGeometry(0.44, 0.15, 7, 18);
  tyreGeo.rotateX(Math.PI / 2);
  const matrices = [];
  const lugs = [];
  const gap = 4.4;
  for (let x = MUSTER.x0 + gap / 2; x < MUSTER.x1; x += gap) {
    for (const z of [MUSTER.z0 + 0.5, MUSTER.z1 - 0.5]) lugs.push(new THREE.Vector2(x, z));
  }
  for (let z = MUSTER.z0 + gap / 2; z < MUSTER.z1; z += gap) {
    for (const x of [MUSTER.x0 + 0.5, MUSTER.x1 - 0.5]) lugs.push(new THREE.Vector2(x, z));
  }
  for (const lug of lugs) {
    for (let k = 0; k < 5; k++) {
      matrices.push(
        new THREE.Matrix4().compose(
          new THREE.Vector3(lug.x, baseY + 0.16 + k * 0.29, lug.y),
          new THREE.Quaternion().setFromEuler(new THREE.Euler(0, k * 0.3, 0)),
          new THREE.Vector3(1, 1, 1),
        ),
      );
    }
  }
  const ring = new THREE.InstancedMesh(tyreGeo, mats.tire, matrices.length);
  matrices.forEach((m, i) => ring.setMatrixAt(i, m));
  ring.instanceMatrix.needsUpdate = true;
  ring.name = "muster tyres";
  ring.castShadow = true;
  ring.receiveShadow = true;
  scene.add(ring);
}

/**
 * Inventory inside the walls, laid out by the yard plan: a rack in every cell,
 * with the scrap yard heaps and the works' crates where their quarters are.
 */
export function buildInterior(scene, field, mats, { baseY = 0 } = {}) {
  const rnd = seeded(97);

  buildMuster(scene, field, mats, baseY, rnd);

  // the bale yard: long racks, all on the same grid so the rows read
  for (const cell of CELLS.filter((c) => c.kind === "bales")) {
    baleRack(field, cell, baseY, rnd, { cols: 2, rows: 3, courses: 3 });
  }

  // stores: tyre stacks and drum racks, alternate cells
  const tireGeo = new THREE.TorusGeometry(0.44, 0.15, 7, 18);
  tireGeo.rotateX(Math.PI / 2);
  const tyreMatrices = [];
  const drums = [];
  let store = 0;
  for (const cell of CELLS.filter((c) => c.kind === "stores")) {
    if (store++ % 2 === 0) {
      const tan = tangentOf(cell.yaw);
      for (const side of [-0.85, 0.85]) {
        const x = cell.at.x + tan.x * side;
        const z = cell.at.y + tan.y * side;
        const count = 4 + Math.floor(rnd() * 3);
        for (let k = 0; k < count; k++) {
          tyreMatrices.push(
            new THREE.Matrix4().compose(
              new THREE.Vector3(x + (rnd() - 0.5) * 0.12, baseY + 0.16 + k * 0.29, z + (rnd() - 0.5) * 0.12),
              new THREE.Quaternion().setFromEuler(new THREE.Euler(0, cell.yaw + rnd() * 0.1, 0)),
              new THREE.Vector3(1, 1, 1),
            ),
          );
        }
      }
    } else {
      const tan = tangentOf(cell.yaw);
      const rad = acrossOf(tan);
      addMerged(
        scene,
        [box(3.6, 0.12, 2.3, cell.at.x, baseY + 0.06, cell.at.y, cell.yaw)],
        mats.scrap,
        "drum pallet",
      );
      for (let r = 0; r < 2; r++) {
        for (let k = 0; k < 4; k++) {
          const along = (k - 1.5) * 0.72;
          const across = (r - 0.5) * 0.86;
          drums.push({
            x: cell.at.x + tan.x * along + rad.x * across,
            y: baseY + 0.46,
            z: cell.at.y + tan.y * along + rad.y * across,
            colour: DRUM_COLOURS[(store + k + r) % DRUM_COLOURS.length],
          });
        }
      }
    }
  }

  const tyres = new THREE.InstancedMesh(tireGeo, mats.tire, tyreMatrices.length);
  tyreMatrices.forEach((m, i) => tyres.setMatrixAt(i, m));
  tyres.instanceMatrix.needsUpdate = true;
  tyres.name = "tyre stacks";
  tyres.castShadow = true;
  tyres.receiveShadow = true;
  scene.add(tyres);

  const drumGeo = new THREE.CylinderGeometry(0.29, 0.29, 0.88, 14);
  const drumMesh = new THREE.InstancedMesh(drumGeo, mats.drum, drums.length);
  const m4 = new THREE.Matrix4();
  const q = new THREE.Quaternion();
  drums.forEach((drum, i) => {
    q.setFromEuler(new THREE.Euler(0, rnd() * Math.PI, 0));
    m4.compose(new THREE.Vector3(drum.x, drum.y, drum.z), q, new THREE.Vector3(1, 1, 1));
    drumMesh.setMatrixAt(i, m4);
    drumMesh.setColorAt(i, new THREE.Color(drum.colour));
  });
  drumMesh.instanceMatrix.needsUpdate = true;
  if (drumMesh.instanceColor) drumMesh.instanceColor.needsUpdate = true;
  drumMesh.name = "drum racks";
  drumMesh.castShadow = true;
  drumMesh.receiveShadow = true;
  scene.add(drumMesh);

  // the scrap yard: big heaps with the odd rack of crushed cars between them
  let scrapCell = 0;
  for (const cell of CELLS.filter((c) => c.kind === "scrap")) {
    if (scrapCell++ % 2 === 0) {
      const size = 3.0 + rnd() * 2.0;
      const geo = new THREE.IcosahedronGeometry(size, 2);
      const pos = geo.attributes.position;
      for (let k = 0; k < pos.count; k++) {
        const x = pos.getX(k);
        const y = pos.getY(k);
        const z = pos.getZ(k);
        const s = 1 + 0.28 * Math.sin(x * 1.9 + z * 1.3) * Math.cos(z * 2.2 - y * 1.7);
        pos.setXYZ(k, x * s, Math.max(y * s * 0.55, -size * 0.1), z * s);
      }
      pos.needsUpdate = true;
      geo.computeVertexNormals();
      const heap = new THREE.Mesh(geo, mats.scrap);
      heap.position.set(cell.at.x, baseY + size * 0.3, cell.at.y);
      heap.rotation.y = cell.yaw;
      heap.castShadow = true;
      heap.receiveShadow = true;
      heap.name = "scrap heap";
      scene.add(heap);
    } else {
      baleRack(field, cell, baseY, rnd, { cols: 2, rows: 2, courses: 2 });
    }
  }

  // the works: crate stacks left where the cranes and the bench are
  const crates = [];
  for (const spot of CRATE_SPOTS) {
    const tan = tangentOf(spot.yaw);
    crates.push(box(2.6, 0.9, 1.8, spot.at.x, baseY + 0.45, spot.at.y, spot.yaw));
    crates.push(
      box(1.7, 0.7, 1.4, spot.at.x + tan.x * 0.4, baseY + 1.25, spot.at.y + tan.y * 0.4, spot.yaw + 0.08),
    );
    crates.push(
      box(1.2, 0.5, 1.1, spot.at.x - tan.x * 0.5, baseY + 1.85, spot.at.y - tan.y * 0.5, spot.yaw - 0.1),
    );
  }
  addMerged(scene, crates, mats.scrap, "work crates");
}
