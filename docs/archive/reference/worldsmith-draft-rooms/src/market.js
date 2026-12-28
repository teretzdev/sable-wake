/**
 * The market territories of the settlement: the betting row, the trade stalls,
 * the camp and the far pump house. Everything is welded scrap and salvaged
 * sheet, thrown up round the arena and patched as it failed.
 *
 * Each territory is built in its own frame: +x looks at the ring, +z runs along
 * the frontage, and the front edge sits at x = d / 2. The group is then moved
 * onto the plan and turned to face the bowl.
 */
import * as THREE from "three";
import { SECTIONS, sectionYaw } from "./plan.js";
import { seeded } from "./textures.js";
import { paintAt } from "./carBale.js";
import { box, tube, strut, addMerged } from "./parts.js";

const TAU = Math.PI * 2;

/* ------------------------------------------------------------------ the kit */

/**
 * Collects parts by material and merges each pile into one mesh. One stall is
 * then a handful of draw calls instead of forty.
 */
class Kit {
  constructor() {
    this.sets = new Map();
  }

  add(mat, geo) {
    if (!this.sets.has(mat)) this.sets.set(mat, []);
    this.sets.get(mat).push(geo);
  }

  /** A tinted copy of the painted-sheet material, one per stall. */
  static paint(mats, rnd) {
    const mat = mats.paint.clone();
    mat.color.set(paintAt(rnd));
    return mat;
  }

  flush(parent, prefix) {
    let count = 0;
    for (const [mat, geos] of this.sets) {
      if (addMerged(parent, geos, mat, `${prefix} ${mat.name || "part"}`)) count += 1;
    }
    this.sets.clear();
    return count;
  }
}

/* ------------------------------------------------------------------ shapes */

/**
 * A sagging canvas awning: a plane in XZ, wider at the back than the front
 * edge, dropped between the posts so it bellys the way wet canvas does.
 */
function awningGeo(width, depth, yFront, yBack, seed, sag = 0.11) {
  const rnd = seeded(seed);
  const g = new THREE.PlaneGeometry(width, depth, Math.max(3, Math.round(width / 1.1)), 4);
  g.rotateX(-Math.PI / 2);
  g.rotateY(Math.PI / 2);
  const pos = g.attributes.position;
  for (let i = 0; i < pos.count; i++) {
    const x = pos.getX(i);
    const z = pos.getZ(i);
    const t = x / depth + 0.5; // 0 at the wall, 1 at the hem
    const y =
      yBack + (yFront - yBack) * t -
      sag * Math.sin(Math.PI * t) -
      0.03 * Math.sin(z * 2.2 + rnd() * TAU);
    pos.setXYZ(i, x, y, z);
  }
  pos.needsUpdate = true;
  g.computeVertexNormals();
  return g;
}

/** Places a sagging awning over a stall at (x, z) in the local frame. */
function awning(kit, mats, width, depth, yFront, yBack, x, z, seed, sag = 0.11) {
  const g = awningGeo(width, depth, yFront, yBack, seed, sag);
  g.translate(x, 0, z);
  kit.add(mats.canvas, g);
}

/** A string of bare bulbs between two points in the local frame. */
function bulbString(kit, mats, a, b, count = 6, droop = 0.22) {
  const sag = droop;
  // a slack cable: two straight runs meeting at the lowest point
  const mid = a.clone().add(b).multiplyScalar(0.5);
  mid.y -= sag;
  kit.add(mats.trim, strut(a, mid, 0.045, 0.045));
  kit.add(mats.trim, strut(mid, b, 0.045, 0.045));
  for (let i = 1; i < count; i++) {
    const t = i / count;
    const p = a.clone().lerp(b, t);
    p.y -= sag * 4 * t * (1 - t);
    const g = new THREE.SphereGeometry(0.075, 7, 5);
    g.translate(p.x, p.y - 0.09, p.z);
    kit.add(mats.lamp, g);
    const cap = tube(0.03, 0.05, 0.1, 5, p.x, p.y - 0.01, p.z);
    kit.add(mats.trim, cap);
  }
}

/** A crate, sized to the plan and knocked a little out of true. */
function crate(kit, mats, x, y, z, s = 0.6, rot = 0, lean = 0) {
  kit.add(mats.wood, box(s, s * 0.92, s * 0.95, x, y + s * 0.46, z, rot, lean, lean * 0.6));
  for (const k of [-1, 1]) {
    kit.add(
      mats.steel,
      box(s * 1.02, 0.05, s * 0.08, x, y + s * 0.46 + k * s * 0.34, z, rot, lean, lean * 0.6),
    );
  }
}

/** An oil drum, upright or on its side. */
function drum(kit, mats, x, y, z, tipped = false, rot = 0) {
  if (tipped) {
    kit.add(mats.drum, tube(0.3, 0.3, 0.9, 14, x, y + 0.3, z, 0, 0, Math.PI / 2));
    kit.add(mats.steel, tube(0.31, 0.31, 0.06, 14, x - 0.3, y + 0.3, z, 0, 0, Math.PI / 2));
  } else {
    kit.add(mats.drum, tube(0.3, 0.3, 0.9, 14, x, y + 0.45, z));
    kit.add(mats.steel, tube(0.31, 0.31, 0.04, 14, x, y + 0.5, z));
    kit.add(mats.steel, tube(0.31, 0.31, 0.04, 14, x, y + 0.8, z));
    void rot;
  }
}

/** A leaning sheet wall with a few patch plates on it. */
function sheetWall(kit, mats, w, h, x, y, z, ry = 0, seed = 1) {
  const rnd = seeded(seed);
  kit.add(mats.scrap, box(w, h, 0.08, x, y + h / 2, z, ry, 0, (rnd() - 0.5) * 0.05));
  const patches = 2 + Math.floor(rnd() * 3);
  for (let i = 0; i < patches; i++) {
    const px = x + (rnd() - 0.5) * w * 0.7;
    const py = y + 0.3 + rnd() * (h - 0.6);
    kit.add(
      mats.paint,
      box(0.16, 0.22 + rnd() * 0.24, 0.03, px, py, z + 0.06, ry, 0, rnd() * 0.4),
    );
  }
}

/** A chalked board: dark plate with rows of pale marks, on two legs. */
function chalkBoard(kit, mats, w, h, x, y, z, rows = 4, seed = 2) {
  const rnd = seeded(seed);
  kit.add(mats.board, box(0.1, h, w, x, y + h / 2, z));
  kit.add(mats.trim, box(0.13, h + 0.16, w + 0.16, x - 0.01, y + h / 2, z));
  for (let r = 0; r < rows; r++) {
    const ry = y + 0.28 + (r / rows) * (h - 0.5);
    let u = -w / 2 + 0.22;
    while (u < w / 2 - 0.35) {
      const len = 0.16 + rnd() * 0.42;
      kit.add(mats.canvas, box(0.03, 0.075, len, x + 0.07, ry, z + u + len / 2));
      u += len + 0.16;
    }
  }
  for (const s of [-1, 1]) {
    kit.add(mats.steel, box(0.09, y + 0.1, 0.09, x - 0.02, (y + 0.1) / 2, z + s * (w / 2 - 0.2)));
  }
}

/* ------------------------------------------------------- bookmaker's row */

function buildBetting(grp, mats) {
  const rnd = seeded(2211);
  const kit = new Kit();
  const front = 4.0;
  const windows = [-9, -5.4, -1.8, 1.8, 5.4, 9];

  windows.forEach((z, i) => {
    const paint = Kit.paint(mats, rnd);
    const w = 3.0;
    const x = front - 0.9; // counter line, a step inside the plot

    // counter, braced under the top with a length of scaffold tube
    kit.add(paint, box(0.62, 0.92, w, x, 0.46, z));
    kit.add(mats.wood, box(0.74, 0.09, w + 0.14, x, 0.95, z));
    kit.add(mats.steel, box(0.09, 0.9, 0.09, x + 0.28, 0.45, z - w / 2 + 0.12));
    kit.add(mats.steel, box(0.09, 0.9, 0.09, x + 0.28, 0.45, z + w / 2 - 0.12));

    // sides and the roof over the window
    for (const s of [-1, 1]) {
      kit.add(paint, box(2.3, 2.2, 0.07, x - 1.05, 1.1, z + s * (w / 2 - 0.04)));
    }
    kit.add(mats.scrap, box(2.5, 0.09, w + 0.24, x - 1.0, 2.3, z));

    // the barred pay opening: two uprights and a run of vertical bars
    for (const s of [-1, 1]) {
      kit.add(mats.steel, box(0.1, 1.5, 0.1, x - 0.12, 1.2, z + s * (w / 2 - 0.2)));
    }
    kit.add(mats.steel, box(0.1, 0.1, w - 0.34, x - 0.12, 1.92, z));
    kit.add(mats.steel, box(0.1, 0.1, w - 0.34, x - 0.12, 0.99, z));
    for (let b = 0; b < 7; b++) {
      const bz = z - w / 2 + 0.34 + (b / 6) * (w - 0.68);
      kit.add(mats.steel, box(0.05, 0.92, 0.05, x - 0.12, 1.45, bz));
    }
    // a shelf of take, behind the bars
    kit.add(mats.wood, box(0.3, 0.05, w - 0.5, x - 0.5, 0.99, z));
    kit.add(mats.drum, tube(0.09, 0.11, 0.16, 9, x - 0.55, 1.09, z + 0.4));
    if (i % 2 === 0) {
      kit.add(mats.board, box(0.03, 0.42, 0.6, x - 0.47, 1.3, z - 0.55));
    }

    // canvas awning over the counter, and its lamp on the front post
    awning(kit, mats, w + 0.6, 1.6, 2.05, 2.55, x + 0.45, z, 90 + i, 0.1);
    kit.add(mats.wood, box(0.09, 0.09, w + 0.6, x + 0.95, 2.05, z));
    for (const s of [-1, 1]) {
      kit.add(mats.steel, box(0.07, 2.05, 0.07, x + 0.8, 1.02, z + s * (w / 2 + 0.2)));
      kit.add(mats.steel, box(0.07, 2.05, 0.07, x - 0.15, 1.02, z + s * (w / 2 + 0.2)));
    }
    kit.add(
      mats.lamp,
      new THREE.SphereGeometry(0.1, 8, 6).translate(x + 0.7, 1.95, z + 0.1),
    );
    kit.add(mats.trim, tube(0.035, 0.035, 0.18, 5, x + 0.7, 2.02, z + 0.1));

    // odds slate by each window, and a stool under it
    chalkBoard(kit, mats, 1.05, 0.72, x + 0.95, 1.15, z - w / 2 - 0.2, 3, 40 + i);
    crate(kit, mats, x + 1.0, 0, z + 1.4, 0.42, rnd() * 0.5);
    if (i !== 2 && i !== 4) {
      kit.add(mats.wood, box(0.34, 0.05, 0.4, x + 1.05, 0.5, z + 0.9));
      for (const s of [-1, 1]) {
        kit.add(mats.steel, box(0.05, 0.5, 0.05, x + 1.05 + s * 0.13, 0.25, z + 0.9 + s * 0.14));
      }
    }
  });

  // the payout cage, behind the two west windows
  const cx = -0.9;
  const cz = -6.0;
  kit.add(mats.scrap, box(3.0, 0.16, 4.0, cx, 0.08, cz));
  kit.add(mats.scrap, box(3.0, 0.12, 4.0, cx, 2.72, cz));
  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      kit.add(mats.steel, box(0.12, 2.7, 0.12, cx + sx * 1.45, 1.35, cz + sz * 1.9));
    }
  }
  for (let b = 0; b < 11; b++) {
    const bz = cz - 1.9 + (b / 10) * 3.8;
    kit.add(mats.steel, box(0.07, 2.5, 0.07, cx + 1.4, 1.3, bz));
  }
  for (let b = 0; b < 9; b++) {
    const bx = cx - 1.4 + (b / 8) * 2.8;
    kit.add(mats.steel, box(0.07, 2.5, 0.07, bx, 1.3, cz + 1.88));
    kit.add(mats.steel, box(0.07, 2.5, 0.07, bx, 1.3, cz - 1.88));
  }
  // strongbox and the bench it sits on
  kit.add(mats.wood, box(0.7, 0.06, 2.2, cx - 0.6, 0.85, cz + 0.4));
  for (const s of [-1, 1]) {
    kit.add(mats.steel, box(0.08, 0.85, 0.08, cx - 0.6, 0.42, cz + 0.4 + s * 0.9));
  }
  kit.add(mats.paint, box(0.5, 0.42, 0.7, cx - 0.6, 1.09, cz + 0.2));
  kit.add(mats.steel, box(0.1, 0.14, 0.5, cx - 0.34, 1.12, cz + 0.2));
  // hanging lamp in the cage
  kit.add(mats.lamp, new THREE.SphereGeometry(0.12, 8, 6).translate(cx, 2.28, cz));
  kit.add(mats.trim, tube(0.03, 0.03, 0.36, 5, cx, 2.5, cz));

  // the odds wall: a big chalked board on a scrap frame, at the back east
  const ox = -2.4;
  const oz = 4.2;
  kit.add(mats.scrap, box(0.14, 1.0, 9.0, ox - 0.08, 0.5, oz));
  kit.add(mats.board, box(0.12, 2.3, 8.6, ox, 2.15, oz));
  kit.add(mats.trim, box(0.16, 2.5, 8.8, ox - 0.02, 2.15, oz));
  for (const s of [-1, 1]) {
    kit.add(mats.steel, box(0.12, 2.2, 0.12, ox - 0.04, 1.1, oz + s * 3.9));
  }
  // three columns of chalked rows, each row a run of pale marks
  for (let c = 0; c < 3; c++) {
    const colZ = oz - 2.9 + c * 2.9;
    for (let r = 0; r < 7; r++) {
      const ry = 1.1 + r * 0.27;
      let u = -1.1;
      while (u < 1.1) {
        const len = 0.12 + rnd() * 0.4;
        kit.add(mats.canvas, box(0.03, 0.06, len, ox + 0.08, ry, colZ + u + len / 2));
        u += len + 0.13;
      }
    }
    // the winning line, marked in red paint
    if (c === 1) {
      kit.add(mats.paint, box(0.04, 0.05, 2.2, ox + 0.09, 1.62, colZ));
    }
  }
  // two lamps washing the board
  for (const s of [-1, 1]) {
    kit.add(mats.lamp, new THREE.SphereGeometry(0.1, 8, 6).translate(ox + 0.5, 3.55, oz + s * 2.6));
    kit.add(mats.trim, strut(
      new THREE.Vector3(ox + 0.5, 3.7, oz + s * 2.6),
      new THREE.Vector3(ox + 1.2, 3.9, oz + s * 2.6),
      0.05,
      0.05,
    ));
  }

  // queue rails in front of the windows
  for (const z of [-11.4, -7.2, -3.6, 0, 3.6, 7.2, 11.4]) {
    kit.add(mats.steel, tube(0.05, 0.05, 0.95, 8, front - 0.35, 0.48, z));
    kit.add(mats.steel, box(0.28, 0.06, 0.28, front - 0.35, 0.03, z));
  }
  for (const z of [-9.3, -5.4, 1.8, 5.4]) {
    kit.add(mats.steel, box(0.05, 0.05, 1.9, front - 0.35, 0.92, z));
  }

  // brazier at the west end, and a scrap pile of crates at the east
  kit.add(mats.drum, tube(0.4, 0.34, 0.7, 12, 1.2, 0.35, -12.1));
  kit.add(mats.lamp, new THREE.SphereGeometry(0.24, 8, 6).translate(1.2, 0.72, -12.1));
  crate(kit, mats, 1.0, 0, 12.2, 0.66, 0.2);
  crate(kit, mats, 1.4, 0.66, 12.1, 0.44, -0.5);
  drum(kit, mats, 2.2, 0, 11.6);
  drum(kit, mats, 2.0, 0, 12.6, true, 0.3);

  // a roof over the whole row, so the windows read as one building
  const roof = [];
  for (let z = -12.6; z <= 12.6; z += 1.8) {
    roof.push(box(1.1, 0.07, 1.9, -1.2, 3.05, z, 0, 0, -0.12 + rnd() * 0.04));
  }
  addMerged(grp, roof, mats.scrap, "bookmakers roof");
  for (const z of [-12.4, 12.4]) {
    kit.add(mats.steel, box(0.12, 3.1, 0.12, -1.8, 1.55, z));
  }
  bulbString(
    kit,
    mats,
    new THREE.Vector3(3.4, 3.3, -12.4),
    new THREE.Vector3(3.4, 3.3, 12.4),
    12,
    0.3,
  );

  kit.flush(grp, "bookmakers");
  return 6;
}

/* ----------------------------------------------------------- the exchange */

function buildShops(grp, mats) {
  const rnd = seeded(3307);
  const kit = new Kit();
  const stalls = [-6.6, -3.3, 0, 3.3, 6.6];
  const x = 1.1;

  const bench = (z, w, tint) => {
    kit.add(tint, box(0.6, 0.9, w, 2.85, 0.45, z));
    kit.add(mats.wood, box(0.78, 0.08, w + 0.16, 2.85, 0.94, z));
    // back board and shelves
    kit.add(tint, box(0.1, 1.9, w, x - 0.65, 1.35, z));
    kit.add(mats.wood, box(0.42, 0.06, w - 0.3, x - 0.42, 1.5, z));
    kit.add(mats.wood, box(0.42, 0.06, w - 0.3, x - 0.42, 1.95, z));
    // corner posts and the awning over the counter
    for (const s of [-1, 1]) {
      kit.add(mats.steel, box(0.07, 2.5, 0.07, 3.35, 1.25, z + s * (w / 2 - 0.1)));
      kit.add(mats.steel, box(0.07, 2.5, 0.07, x - 0.6, 1.25, z + s * (w / 2 - 0.1)));
    }
    awning(kit, mats, w + 0.3, 3.1, 2.2, 2.6, x + 0.8, z, 200 + Math.round(z * 7), 0.13);
    kit.add(mats.wood, box(3.1, 0.08, 0.08, x + 1.9, 2.2, z - w / 2 - 0.02));
    // price board and a lamp
    chalkBoard(kit, mats, 0.7, 0.5, 3.1, 1.55, z - w / 2 + 0.32, 2, 90 + Math.round(z * 3));
    kit.add(mats.lamp, new THREE.SphereGeometry(0.08, 8, 6).translate(x + 0.7, 2.24, z + 0.2));
    kit.add(mats.trim, tube(0.03, 0.03, 0.16, 5, x + 0.7, 2.32, z + 0.2));
  };

  // 1. water and fuel
  {
    const z = stalls[0];
    bench(z, 3.0, Kit.paint(mats, rnd));
    for (const s of [-1, 1]) {
      kit.add(mats.drum, tube(0.34, 0.34, 1.7, 14, x - 0.1, 1.05, z + s * 0.62, 0, 0, Math.PI / 2));
      kit.add(mats.steel, tube(0.36, 0.36, 0.05, 14, x - 0.95, 1.05, z + s * 0.62, 0, 0, Math.PI / 2));
    }
    // hand pump on the counter
    kit.add(mats.steel, tube(0.06, 0.07, 0.7, 8, 2.85, 1.3, z + 0.6));
    kit.add(mats.steel, box(0.5, 0.06, 0.06, 2.6, 1.62, z + 0.6, 0.3, 0, 0.5));
    for (let i = 0; i < 3; i++) {
      crate(kit, mats, 3.2 - i * 0.34, 0, z + 1.2 + i * 0.1, 0.26, i * 0.3);
    }
    drum(kit, mats, 2.5, 0, z - 1.0);
  }

  // 2. armoury
  {
    const z = stalls[1];
    bench(z, 3.0, Kit.paint(mats, rnd));
    // a rack of pipe guns leaning on the back board
    for (let i = 0; i < 5; i++) {
      const gz = z - 1.1 + i * 0.55;
      kit.add(mats.trim, box(0.07, 0.1, 1.0, x - 0.45, 1.05, gz, 0, 0, 0.1));
      kit.add(mats.steel, tube(0.03, 0.03, 0.42, 6, x - 0.72, 1.1, gz, 0, 0.2, Math.PI / 2));
      kit.add(mats.wood, box(0.1, 0.22, 0.12, x - 0.02, 1.0, gz));
    }
    // nail bat and a saw on the bench
    kit.add(mats.wood, box(0.08, 0.08, 0.9, 2.8, 1.02, z - 0.8, 0.2));
    for (let i = 0; i < 5; i++) {
      kit.add(mats.steel, box(0.03, 0.14, 0.03, 2.72, 1.08, z - 1.1 + i * 0.16, 0, 0.4, 0.4));
    }
    kit.add(mats.steel, box(0.3, 0.24, 0.05, 2.7, 1.0, z + 0.7, 0.4));
    kit.add(mats.steel, box(0.18, 0.1, 0.2, 2.8, 1.0, z + 1.1));
    // an anvil on a stump
    kit.add(mats.wood, tube(0.26, 0.3, 0.5, 10, 1.6, 0.25, z - 1.0));
    kit.add(mats.trim, box(0.5, 0.16, 0.22, 1.6, 0.56, z - 1.0));
    crate(kit, mats, 3.2, 0, z + 1.2, 0.5, 0.3);
  }

  // 3. cookshop
  {
    const z = stalls[2];
    bench(z, 3.0, Kit.paint(mats, rnd));
    drum(kit, mats, 2.3, 0, z - 0.4, true);
    kit.add(mats.trim, box(0.7, 0.08, 0.34, 2.3, 0.34, z - 0.4, 0.1));
    // coals in the drum front
    for (let i = 0; i < 6; i++) {
      kit.add(
        mats.lamp,
        new THREE.SphereGeometry(0.06, 6, 4).translate(2.42, 0.28, z - 0.72 + i * 0.12),
      );
    }
    // hanging pots over the fire
    for (const s of [-1, 1]) {
      kit.add(mats.trim, tube(0.12, 0.1, 0.2, 9, 2.2, 1.42, z - 0.4 + s * 0.34));
      kit.add(mats.trim, box(0.03, 0.5, 0.03, 2.2, 1.75, z - 0.4 + s * 0.34));
    }
    kit.add(mats.trim, box(0.03, 0.03, 0.8, 2.2, 2.0, z - 0.4));
    // smoke stack through the roof
    kit.add(mats.scrap, tube(0.14, 0.17, 1.4, 10, x - 0.3, 2.5, z + 0.8));
    kit.add(mats.trim, tube(0.18, 0.16, 0.2, 10, x - 0.3, 3.2, z + 0.8));
    // trestle table with bowls
    kit.add(mats.wood, box(0.5, 0.06, 1.4, 3.3, 0.72, z + 1.2));
    for (const s of [-1, 1]) {
      kit.add(mats.steel, box(0.05, 0.72, 0.05, 3.3, 0.36, z + 1.2 + s * 0.6));
    }
    for (let i = 0; i < 3; i++) {
      kit.add(mats.trim, tube(0.11, 0.08, 0.07, 9, 3.3, 0.79, z + 0.9 + i * 0.3));
    }
    for (let i = 0; i < 4; i++) crate(kit, mats, 1.4 + i * 0.28, 0, z + 1.0, 0.24, i);
  }

  // 4. parts
  {
    const z = stalls[3];
    bench(z, 3.0, Kit.paint(mats, rnd));
    for (let row = 0; row < 2; row++) {
      for (let i = 0; i < 5; i++) {
        const pz = z - 1.0 + i * 0.5;
        kit.add(mats.trim, tube(0.12, 0.12, 0.1, 10, x - 0.4, 1.5 + row * 0.45, pz, 0, 0, Math.PI / 2));
        kit.add(mats.steel, tube(0.05, 0.05, 0.16, 6, x - 0.4, 1.5 + row * 0.45, pz));
        kit.add(mats.steel, box(0.18, 0.14, 0.14, x - 0.18, 1.5 + row * 0.45, pz + 0.2));
      }
    }
    // a spring on the counter and a gear wheel leaning on the post
    for (let i = 0; i < 4; i++) {
      const coil = new THREE.TorusGeometry(0.1 + i * 0.03, 0.02, 5, 10);
      coil.rotateX(Math.PI / 2);
      coil.translate(2.8, 1.02 + i * 0.05, z + 0.9);
      kit.add(mats.steel, coil);
    }
    kit.add(mats.trim, tube(0.42, 0.42, 0.06, 16, 3.2, 0.46, z - 0.9, Math.PI / 2));
    crate(kit, mats, 1.5, 0, z - 1.2, 0.6, 0.4);
    crate(kit, mats, 1.5, 0.62, z - 1.2, 0.4, 0.1);
  }

  // 5. clinic and tattoo
  {
    const z = stalls[4];
    bench(z, 3.0, Kit.paint(mats, rnd));
    // the chair
    kit.add(mats.paint, box(0.5, 0.1, 0.6, 2.6, 0.55, z));
    kit.add(mats.paint, box(0.1, 0.8, 0.6, 2.34, 0.95, z));
    for (const s of [-1, 1]) {
      kit.add(mats.steel, box(0.06, 0.55, 0.06, 2.6, 0.27, z + s * 0.24));
    }
    kit.add(mats.steel, box(0.06, 0.55, 0.06, 2.36, 0.27, z));
    // a lamp on a bent arm over the chair
    kit.add(mats.steel, tube(0.045, 0.045, 2.0, 7, x + 0.1, 1.0, z + 0.1));
    kit.add(mats.steel, box(0.06, 0.06, 1.1, x + 0.1, 2.0, z + 0.55));
    kit.add(mats.trim, tube(0.16, 0.1, 0.14, 10, x + 0.1, 1.9, z + 1.05));
    kit.add(mats.lamp, new THREE.SphereGeometry(0.09, 8, 6).translate(x + 0.1, 1.82, z + 1.05));
    // curtain of cloth on a rail
    for (let i = 0; i < 4; i++) {
      kit.add(mats.cloth, box(0.04, 1.5, 0.26, x - 0.2, 1.25, z - 0.9 + i * 0.3, 0, 0, (i % 2 ? 0.06 : -0.05)));
    }
    kit.add(mats.trim, box(0.05, 0.05, 1.5, x - 0.2, 2.0, z - 0.5));
    // tray of tools
    kit.add(mats.board, box(0.3, 0.05, 0.5, 2.9, 0.98, z + 1.0));
    for (let i = 0; i < 4; i++) {
      kit.add(mats.steel, box(0.02, 0.02, 0.16, 2.9, 1.02, z + 0.85 + i * 0.1, 0.4));
    }
  }

  // the string of bulbs down the front, and scrap between the stalls
  bulbString(
    kit,
    mats,
    new THREE.Vector3(3.5, 3.0, -8.2),
    new THREE.Vector3(3.5, 3.0, 8.2),
    9,
    0.3,
  );
  for (const z of [-8.1, -4.9, -1.6, 1.6, 4.9, 8.1]) {
    kit.add(mats.steel, box(0.07, 3.0, 0.07, 3.5, 1.5, z));
  }
  drum(kit, mats, 2.9, 0, -4.9);
  crate(kit, mats, 3.1, 0, 4.9, 0.55, 0.2);

  // the stall row is set a step back, so the front edge stays a clear aisle
  const row = new THREE.Group();
  row.name = "shop row";
  row.position.x = -0.9;
  grp.add(row);
  kit.flush(row, "shops");
  return 5;
}

/* ----------------------------------------------------------------- the camp */

function buildCamp(grp, mats) {
  const rnd = seeded(5153);
  const kit = new Kit();

  // three lean-tos along the back, each a sheet wall with a tarp over it
  const shacks = [
    { x: -1.6, z: -2.8, w: 3.1, h: 2.2, lean: 0.18 },
    { x: -1.2, z: 0.7, w: 3.0, h: 2.0, lean: -0.12 },
    { x: -2.0, z: 3.4, w: 2.6, h: 2.4, lean: 0.1 },
  ];
  shacks.forEach((sh, i) => {
    const paint = Kit.paint(mats, rnd);
    // side sheets on a lean, the back sheet square
    sheetWall(kit, mats, sh.w, sh.h, sh.x - 1.1, 0, sh.z, Math.PI / 2, 700 + i);
    kit.add(paint, box(0.09, sh.h - 0.2, sh.w, sh.x + 0.9, sh.h / 2 - 0.05, sh.z, 0, 0, sh.lean));
    // tarp roof, pitched down to the front
    kit.add(
      mats.cloth,
      box(2.6, 0.06, sh.w + 0.3, sh.x, sh.h - 0.08, sh.z, 0, 0, 0.16 + sh.lean * 0.3),
    );
    // a couple of ropes to pegs
    for (const s of [-1, 1]) {
      kit.add(
        mats.trim,
        strut(
          new THREE.Vector3(sh.x + 1.25, sh.h - 0.02, sh.z + s * (sh.w / 2 + 0.1)),
          new THREE.Vector3(sh.x + 1.8, 0.02, sh.z + s * (sh.w / 2 + 0.35)),
          0.025,
          0.025,
        ),
      );
    }
    // bedroll inside
    kit.add(mats.cloth, box(0.9, 0.14, 0.5, sh.x - 0.3, 0.07, sh.z + 0.2, 0.2));
    kit.add(mats.drum, tube(0.14, 0.14, 0.4, 8, sh.x - 0.8, 0.2, sh.z + 0.3, 0, 0, Math.PI / 2));
    // a small stove and its pipe
    if (i === 1) {
      kit.add(mats.scrap, box(0.5, 0.55, 0.5, sh.x + 0.2, 0.28, sh.z - 0.8));
      kit.add(mats.trim, tube(0.07, 0.07, 1.4, 8, sh.x + 0.2, 1.2, sh.z - 0.8));
    }
  });

  // cook fire: stone ring, ash, embers, a pot on a chain
  const fx = 1.4;
  const fz = 1.6;
  for (let i = 0; i < 11; i++) {
    const a = (i / 11) * TAU + rnd() * 0.2;
    kit.add(
      mats.mound,
      box(0.26 + rnd() * 0.12, 0.2 + rnd() * 0.1, 0.22, fx + Math.cos(a) * 0.68, 0.1, fz + Math.sin(a) * 0.62, a, 0, rnd() * 0.2),
    );
  }
  kit.add(mats.mound, tube(0.55, 0.4, 0.08, 10, fx, 0.04, fz));
  for (let i = 0; i < 7; i++) {
    kit.add(
      mats.lamp,
      new THREE.SphereGeometry(0.05 + rnd() * 0.03, 6, 4).translate(
        fx + (rnd() - 0.5) * 0.5,
        0.1,
        fz + (rnd() - 0.5) * 0.5,
      ),
    );
  }
  // tripod over the fire and the pot
  for (let i = 0; i < 3; i++) {
    const a = (i / 3) * TAU + 0.4;
    kit.add(
      mats.steel,
      strut(
        new THREE.Vector3(fx + Math.cos(a) * 0.75, 0.05, fz + Math.sin(a) * 0.7),
        new THREE.Vector3(fx, 1.55, fz),
        0.05,
        0.05,
      ),
    );
  }
  kit.add(mats.trim, tube(0.017, 0.017, 0.6, 5, fx, 1.25, fz));
  kit.add(mats.trim, tube(0.22, 0.17, 0.26, 12, fx, 0.98, fz));

  // the water tower at the back east corner
  const tx = -2.4;
  const tz = -3.3;
  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      kit.add(
        mats.steel,
        strut(
          new THREE.Vector3(tx + sx * 1.0, 0, tz + sz * 1.0),
          new THREE.Vector3(tx + sx * 0.62, 4.1, tz + sz * 0.62),
          0.13,
          0.13,
        ),
      );
    }
  }
  for (const y of [1.4, 2.6]) {
    const w = 1.0 - (y / 4.1) * 0.38;
    for (const sz of [-1, 1]) kit.add(mats.steel, box(w * 2, 0.07, 0.07, tx, y, tz + sz * w));
    for (const sx of [-1, 1]) kit.add(mats.steel, box(0.07, 0.07, w * 2, tx + sx * w, y, tz));
  }
  kit.add(mats.drum, tube(1.05, 1.05, 1.5, 16, tx, 4.75, tz));
  kit.add(mats.steel, tube(1.1, 1.1, 0.07, 16, tx, 5.5, tz));
  kit.add(mats.steel, tube(1.08, 1.08, 0.06, 16, tx, 4.05, tz));
  // ladder up one leg
  for (let i = 0; i < 8; i++) {
    kit.add(mats.steel, box(0.05, 0.04, 0.42, tx + 1.02, 0.35 + i * 0.42, tz - 1.0));
  }
  kit.add(mats.steel, box(0.04, 3.5, 0.04, tx + 1.02, 1.75, tz - 1.2));
  kit.add(mats.steel, box(0.04, 3.5, 0.04, tx + 1.02, 1.75, tz - 0.8));
  // pipe down to a trough
  kit.add(mats.trim, tube(0.08, 0.08, 3.6, 8, tx + 1.25, 2.2, tz - 0.5));
  kit.add(mats.trim, tube(0.08, 0.08, 0.5, 8, tx + 1.25, 0.42, tz - 0.5, 0, 0, Math.PI / 2));
  kit.add(mats.wood, box(0.7, 0.36, 0.9, tx + 1.6, 0.18, tz - 0.5));
  kit.add(mats.water, box(0.6, 0.06, 0.8, tx + 1.6, 0.3, tz - 0.5));

  // laundry line between two posts, with cloth on it
  kit.add(mats.steel, box(0.07, 2.3, 0.07, 1.0, 1.15, 4.2));
  kit.add(mats.steel, box(0.07, 2.3, 0.07, 1.0, 1.15, -0.6));
  kit.add(mats.trim, strut(
    new THREE.Vector3(1.0, 2.2, 4.2),
    new THREE.Vector3(1.0, 1.95, -0.6),
    0.025,
    0.025,
  ));
  for (let i = 0; i < 5; i++) {
    const z = 3.7 - i * 0.85;
    kit.add(mats.cloth, box(0.05, 0.55 + rnd() * 0.3, 0.5, 1.0, 1.62 - rnd() * 0.1, z));
  }

  // crates and drums round the edge
  crate(kit, mats, 3.0, 0, -3.2, 0.6, 0.2);
  crate(kit, mats, 3.1, 0, 3.8, 0.5, -0.4);
  drum(kit, mats, 3.3, 0, 0.4);
  drum(kit, mats, 2.4, 0, 4.4, true);

  kit.flush(grp, "camp");
  return 3;
}

/* ----------------------------------------------------------------- the sump */

function buildSump(grp, mats) {
  const rnd = seeded(7717);
  const kit = new Kit();
  const sx = -0.6;
  const sz = 0.4;

  // pump house: patched sheet walls, corrugated roof, a chain on the door
  kit.add(mats.scrap, box(4.0, 2.4, 0.1, sx, 1.2, sz - 1.9));
  kit.add(mats.scrap, box(0.1, 2.4, 3.8, sx - 2.0, 1.2, sz));
  kit.add(mats.scrap, box(0.1, 2.4, 3.8, sx + 2.0, 1.2, sz));
  kit.add(mats.scrap, box(4.2, 0.14, 4.0, sx, 2.45, sz));
  for (let i = 0; i < 9; i++) {
    kit.add(
      mats.paint,
      box(4.3, 0.05, 0.34, sx, 2.56 + (i % 2) * 0.03, sz - 1.9 + i * 0.48, 0, 0.04, 0),
    );
  }
  // door with hinge plates and a padlock chain
  kit.add(mats.wood, box(0.08, 1.9, 1.1, sx + 2.06, 0.95, sz));
  for (const y of [0.55, 1.45]) {
    kit.add(mats.steel, box(0.05, 0.08, 1.0, sx + 2.11, y, sz));
  }
  for (let i = 0; i < 7; i++) {
    kit.add(
      mats.trim,
      new THREE.TorusGeometry(0.07, 0.02, 4, 8).translate(
        sx + 2.14,
        1.0 + Math.sin(i * 0.9) * 0.14,
        sz - 0.42 + i * 0.03,
      ),
    );
  }
  kit.add(mats.trim, box(0.06, 0.16, 0.1, sx + 2.16, 1.0, sz + 0.45));

  // the big pipe out of the house and down into the ground
  kit.add(mats.trim, tube(0.34, 0.34, 2.8, 12, sx + 2.4, 1.0, sz - 1.2, 0, 0, Math.PI / 2));
  kit.add(mats.trim, tube(0.34, 0.34, 1.5, 12, sx + 3.6, 0.7, sz - 1.2, Math.PI / 4, 0, 0));
  kit.add(mats.mound, tube(0.62, 0.5, 0.16, 12, sx + 4.0, 0.06, sz - 1.2));
  kit.add(mats.trim, tube(0.42, 0.42, 0.1, 12, sx + 2.5, 1.0, sz - 1.2, 0, 0, Math.PI / 2));

  // hand pump on a concrete pad
  kit.add(mats.mound, box(0.9, 0.22, 0.9, 2.2, 0.11, -2.2));
  kit.add(mats.steel, tube(0.09, 0.11, 1.25, 9, 2.2, 0.75, -2.2));
  kit.add(mats.steel, box(0.62, 0.1, 0.1, 2.45, 1.22, -2.2, 0, 0, 0.35));
  kit.add(mats.trim, tube(0.055, 0.055, 0.9, 8, 2.2, 0.5, -2.2, 0, 0, Math.PI / 2));
  kit.add(mats.wood, box(0.5, 0.06, 0.4, 2.2, 0.34, -2.2));

  // barrels and a lamp on a hook
  for (let i = 0; i < 4; i++) {
    drum(kit, mats, 2.9 - i * 0.12, 0, 2.6 + i * 0.34, i === 3);
  }
  kit.add(mats.steel, box(0.06, 1.9, 0.06, sx + 2.2, 1.9, sz + 1.9));
  kit.add(mats.steel, box(0.06, 0.06, 0.5, sx + 2.2, 2.8, sz + 2.15));
  kit.add(mats.lamp, new THREE.SphereGeometry(0.1, 8, 6).translate(sx + 2.2, 2.66, sz + 2.38));
  kit.add(mats.trim, tube(0.03, 0.03, 0.14, 5, sx + 2.2, 2.74, sz + 2.38));

  kit.flush(grp, "sump");
  return 1;
}

/* ------------------------------------------------------------- the territory */

const BUILDERS = {
  betting: buildBetting,
  shop: buildShops,
  camp: buildCamp,
  sump: buildSump,
};

function place(root, s, baseY) {
  const grp = new THREE.Group();
  grp.name = s.id;
  grp.position.set(s.x, baseY, s.z);
  grp.rotation.y = sectionYaw(s);
  root.add(grp);
  return grp;
}

/**
 * Dresses the market territories: the betting row, the exchange, the camp and
 * the sump pump house. `root` is the settlement group, `baseY` the pad height.
 */
export function buildMarket(root, mats, { baseY = 0 } = {}) {
  const counts = {};
  for (const s of SECTIONS) {
    const builder = BUILDERS[s.kind];
    if (!builder) continue;
    const grp = place(root, s, baseY);
    counts[s.id] = builder(grp, mats);
  }
  return counts;
}
