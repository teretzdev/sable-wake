import * as THREE from "three";
import { seeded } from "./textures.js";
import { randomPaint, BALE_H } from "./carBale.js";
import { closestOnPath, outwardNormal, offsetPoly, insidePoly } from "./mapWall.js";
import { CRANE_SPOTS, MOUND_SPOTS, WATCH_SPOTS, WORKSHOP } from "./yard.js";
import { box, tube, strut, addMerged } from "./parts.js";

const TAU = Math.PI * 2;

/* ---------------------------------------------------------------- the moat */

function ringGeometry(inner, outer, y0, y1) {
  const pos = [];
  const uv = [];
  for (let i = 0; i < inner.length; i++) {
    const j = (i + 1) % inner.length;
    const a = inner[i];
    const b = inner[j];
    const c = outer[j];
    const e = outer[i];
    pos.push(a.x, y0, a.y, b.x, y0, b.y, c.x, y1, c.y);
    pos.push(a.x, y0, a.y, c.x, y1, c.y, e.x, y1, e.y);
  }
  for (let i = 0; i < pos.length; i += 3) {
    uv.push(pos[i] * 0.11, pos[i + 2] * 0.11);
  }
  const g = new THREE.BufferGeometry();
  g.setAttribute("position", new THREE.Float32BufferAttribute(pos, 3));
  g.setAttribute("uv", new THREE.Float32BufferAttribute(uv, 2));
  g.computeVertexNormals();
  return g;
}

/** Water-filled ditch round the whole circuit, with dredged banks either side. */
export function buildMoat(scene, mats, poly, baseY) {
  // kept inside the widest mitred offset the circuit can take: any wider and
  // the ring folds over itself at the sharp bastion points
  const bands = [
    [0.05, 1.4, baseY - 0.04, 0.2, mats.dirt, "moat inner bank"],
    [1.4, 6.4, 0.16, 0.16, mats.water, "moat"],
    [6.4, 8.4, 0.16, 0.92, mats.dirt, "moat outer bank"],
    [8.4, 9.8, 0.92, 0.02, mats.dirt, "moat skirt"],
  ];
  for (const [d0, d1, y0, y1, mat, name] of bands) {
    const mesh = new THREE.Mesh(ringGeometry(offsetPoly(poly, d0), offsetPoly(poly, d1), y0, y1), mat);
    mesh.name = name;
    mesh.receiveShadow = true;
    scene.add(mesh);
  }
}

/* ------------------------------------------------------------- drawbridges */

export function buildBridges(scene, mats, gates, poly, baseY) {
  for (const g of gates) {
    const { point: p, dir } = closestOnPath(poly, g.at);
    const out = outwardNormal(p, dir);
    const span = 13.2;
    const width = Math.max(4.2, g.radius * 0.9);
    const deck = [];

    deck.push(box(span, 0.3, width, span / 2, baseY - 0.12, 0));
    for (const s of [-1, 1]) {
      deck.push(box(span, 0.55, 0.32, span / 2, baseY - 0.44, s * (width / 2 - 0.16)));
      deck.push(box(span, 0.13, 0.13, span / 2, baseY + 1.28, s * (width / 2 - 0.2)));
      for (let i = 1; i <= 5; i++) {
        deck.push(box(0.13, 1.4, 0.13, (i / 5) * (span - 0.8), baseY + 0.58, s * (width / 2 - 0.2)));
      }
      deck.push(box(0.34, 1.6, 0.34, span - 1.1, baseY - 0.9, s * (width / 2 - 0.6)));
    }
    const group = new THREE.Group();
    group.position.set(p.x, 0, p.y);
    group.rotation.y = Math.atan2(-out.y, out.x);
    group.name = `${g.name} approach`;
    addMerged(group, deck, mats.steel, `${g.name} deck`);

    // the two bridges over the river get a lifting frame and slack chains
    if (g.main || g.name === "The Old Bridge") {
      const rig = [];
      const top = baseY + 4.6;
      for (const s of [-1, 1]) {
        rig.push(box(0.26, 4.9, 0.26, 0.5, top - 2.4, s * (width / 2 + 0.5)));
        // chain: two straight runs sagging to the deck end
        const a = new THREE.Vector3(0.5, top, s * (width / 2 + 0.5));
        const mid = new THREE.Vector3(7.0, baseY + 1.0, s * (width / 2 - 0.1));
        const end = new THREE.Vector3(span - 1.4, baseY + 0.9, s * (width / 2 - 0.1));
        rig.push(strut(a, mid, 0.11, 0.11));
        rig.push(strut(mid, end, 0.11, 0.11));
      }
      addMerged(group, rig, mats.steel, `${g.name} chains`);
    }

    // a toothed scrap gate across the main opening
    if (g.main) {
      const bars = [];
      const w = g.radius * 2;
      for (let i = -3; i <= 3; i++) {
        bars.push(box(0.16, 4.0, 0.16, 0.6, baseY + 2.1, (i / 3.6) * w));
      }
      bars.push(box(0.2, 0.2, w, 0.6, baseY + 3.9, 0));
      addMerged(group, bars, mats.steel, "portcullis");
    }

    scene.add(group);
  }
}

/* -------------------------------------------------- box trucks as gatehouses */

export function truckParts() {
  const paint = [];
  const dark = [];
  const rubber = [];
  const body = 2.45;

  paint.push(box(7.1, 0.42, 1.1, 0.1, 1.0, 0)); // chassis
  paint.push(box(2.2, 1.8, 2.35, 2.55, 1.95, 0)); // cab
  paint.push(box(0.85, 1.1, 2.25, 3.95, 1.5, 0)); // snout
  paint.push(box(0.3, 0.52, 2.55, 4.4, 0.98, 0)); // bumper
  paint.push(box(5.0, 2.6, body, -0.95, 2.5, 0)); // box body
  paint.push(box(5.15, 0.14, body + 0.1, -0.95, 3.87, 0)); // roof
  paint.push(box(0.3, 0.9, 1.9, -3.5, 1.2, 0)); // rear roller door

  dark.push(box(0.12, 0.92, 2.1, 3.63, 2.2, 0)); // windscreen
  dark.push(box(0.1, 0.78, 2.15, 4.33, 1.35, 0)); // grille
  dark.push(box(0.1, 0.5, 1.95, -3.53, 2.4, 0)); // door panel shade

  for (const x of [2.6, -1.9, -3.05]) {
    for (const z of [-1, 1]) {
      rubber.push(tube(0.6, 0.6, 0.38, 12, x, 0.6, z * 1.1, Math.PI / 2));
    }
  }
  return { paint, dark, rubber };
}

const TRUCK_PAINT = ["#7c4a34", "#4d5a5e", "#6f6a54", "#5b3f39", "#3f4a44", "#6b563f"];

export function buildGatehouses(scene, mats, gates, poly, baseY) {
  const rnd = seeded(313);
  for (const g of gates) {
    const { point: p, dir } = closestOnPath(poly, g.at);
    const n = outwardNormal(p, dir);
    const yaw = Math.atan2(-dir.y, dir.x);
    for (const side of [-1, 1]) {
      // start beside the opening, then walk inboard until the truck is on the
      // pad: at a corner the along-wall step alone can leave it in the moat
      const spot = new THREE.Vector2(
        p.x + dir.x * side * (g.radius + 2.2) - n.x * 1.3,
        p.y + dir.y * side * (g.radius + 2.2) - n.y * 1.3,
      );
      let guard = 0;
      while (!insidePoly(spot, poly) && guard++ < 14) {
        spot.x -= n.x * 0.7;
        spot.y -= n.y * 0.7;
      }
      if (!insidePoly(spot, poly)) continue;
      const grp = new THREE.Group();
      grp.position.set(spot.x, baseY, spot.y);
      grp.rotation.y = yaw + (side > 0 ? Math.PI : 0) + (rnd() - 0.5) * 0.12;
      grp.name = `${g.name} gate truck`;

      const { paint, dark, rubber } = truckParts();
      const mat = mats.paint.clone();
      mat.color.set(TRUCK_PAINT[Math.floor(rnd() * TRUCK_PAINT.length)]);
      addMerged(grp, paint, mat, "truck body");
      addMerged(grp, dark, mats.trim, "truck glass");
      addMerged(grp, rubber, mats.tire, "truck wheels");

      // a bale or a plate of scrap thrown onto the roof
      grp.add(
        new THREE.Mesh(
          new THREE.BoxGeometry(2.2, 0.12, 1.9).translate(-0.9, 4.1, 0),
          mats.steel,
        ),
      );
      scene.add(grp);
    }
  }
}

/* ----------------------------------------------------------------- cranes */

/**
 * Crane geometry in two parts: the fixed mast, and the jib with its
 * counterweight, cab and trolley. The split lets the jib slew on the tower.
 */
export function craneParts() {
  const towerSteel = [];
  const towerPaint = [];
  const jibSteel = [];
  const jibPaint = [];
  const H = 15;
  const JIB = 15;

  towerPaint.push(box(4.6, 1.1, 4.6, 0, 0.55, 0)); // concrete pad
  for (const sx of [-0.78, 0.78]) {
    for (const sz of [-0.78, 0.78]) {
      towerSteel.push(box(0.26, H, 0.26, sx, H / 2 + 1.1, sz));
    }
  }
  for (let y = 2.2; y < H + 1; y += 2.4) {
    for (const sz of [-0.78, 0.78]) {
      towerSteel.push(box(1.56, 0.1, 0.12, 0, y, sz));
    }
    for (const sx of [-0.78, 0.78]) {
      towerSteel.push(box(0.12, 0.1, 1.56, sx, y, 0));
    }
    towerSteel.push(
      strut(
        new THREE.Vector3(-0.78, y, -0.78),
        new THREE.Vector3(0.78, y + 2.4, -0.78),
        0.09,
        0.09,
      ),
    );
    towerSteel.push(
      strut(
        new THREE.Vector3(0.78, y, 0.78),
        new THREE.Vector3(-0.78, y + 2.4, 0.78),
        0.09,
        0.09,
      ),
    );
  }

  const top = H + 1.15;
  // jib: two bottom chords, one top chord, zig-zag lacing
  for (const sz of [-0.62, 0.62]) {
    jibSteel.push(box(JIB, 0.24, 0.24, JIB / 2, top, sz));
    for (let x = 1; x < JIB; x += 1.7) {
      jibSteel.push(strut(new THREE.Vector3(x, top, sz), new THREE.Vector3(x + 0.85, top + 0.8, sz), 0.07, 0.07));
    }
  }
  jibSteel.push(box(JIB, 0.2, 0.2, JIB / 2, top + 0.8, 0));
  for (let x = 0.6; x < JIB; x += 1.7) {
    for (const sz of [-0.62, 0.62]) {
      jibSteel.push(box(0.07, 0.8, 0.07, x, top + 0.4, sz));
    }
  }
  // counter-jib and its counterweight
  jibSteel.push(box(5.2, 0.22, 0.22, -2.6, top, -0.62));
  jibSteel.push(box(5.2, 0.22, 0.22, -2.6, top, 0.62));
  jibPaint.push(box(2.2, 1.5, 2.4, -4.6, top - 0.4, 0));
  // cab
  jibPaint.push(box(1.9, 1.7, 2.0, 1.5, top + 1.5, 0));
  // trolley at the far end, where the hook hangs
  jibPaint.push(box(1.1, 0.5, 1.4, 9.4, top - 0.35, 0));
  return { towerSteel, towerPaint, jibSteel, jibPaint, top };
}

/**
 * A tower crane with a slewing jib and a swinging hook. `id` names the moving
 * parts so the GLB can carry their loop; `load` picks what hangs on the hook.
 */
export function addCrane(parent, mats, { id = "crane-0", load = "magnet", lift = 0 } = {}) {
  const parts = craneParts();
  const grp = new THREE.Group();
  addMerged(grp, parts.towerSteel, mats.steel, "crane mast steel");
  addMerged(grp, parts.towerPaint, mats.scrap, "crane ballast");

  const slew = new THREE.Group();
  slew.name = `${id}-slew`;
  grp.add(slew);
  addMerged(slew, parts.jibSteel, mats.steel, "crane jib steel");
  addMerged(slew, parts.jibPaint, mats.scrap, "crane machinery");

  const hook = new THREE.Group();
  hook.name = `${id}-hook`;
  hook.position.set(9.4, parts.top, 0);
  slew.add(hook);

  const reach = 7.0;
  addMerged(hook, [box(0.07, reach, 0.07, 0, -reach / 2, 0)], mats.steel, "crane cable");

  const loadGroup = new THREE.Group();
  loadGroup.position.y = -reach;
  hook.add(loadGroup);

  if (load === "magnet") {
    addMerged(
      loadGroup,
      [box(1.2, 0.8, 1.2, 0, 0, 0), tube(1.05, 0.75, 0.5, 16, 0, -0.8, 0)],
      mats.scrap,
      "crane magnet",
    );
  } else if (load === "ball") {
    const ball = new THREE.Mesh(new THREE.SphereGeometry(0.9, 16, 12), mats.scrap);
    ball.position.y = -0.9;
    ball.castShadow = true;
    loadGroup.add(ball);
  } else {
    const crate = new THREE.Mesh(new THREE.BoxGeometry(4.4, 2.5, 2.4), mats.scrap);
    crate.position.y = -1.25;
    crate.rotation.y = lift;
    crate.castShadow = true;
    loadGroup.add(crate);
  }

  parent.add(grp);
  return { group: grp, slew, swing: hook, hook, load: loadGroup, top: parts.top };
}

export function buildCranes(scene, field, mats, baseY, motion) {
  const rnd = seeded(1201);
  CRANE_SPOTS.forEach((spot, i) => {
    const grp = new THREE.Group();
    grp.position.set(spot.at.x, baseY, spot.at.y);
    grp.rotation.y = spot.yaw + (rnd() - 0.5) * 0.05;
    grp.name = "yard crane";
    const rig = addCrane(grp, mats, { id: spot.id, load: "magnet" });
    scene.add(grp);

    // the baled car on the magnet, hanging from a pivot so it can swing
    const bale = new THREE.Group();
    bale.name = `bale-swing-${i}`;
    bale.position.y = -0.95;
    rig.load.add(bale);
    field.place(bale, mats, {
      y: -BALE_H * 1.02,
      yaw: 0.4,
      roll: 0.12,
      scale: 1.02,
      color: randomPaint(),
    });

    motion?.addCrane(rig, i * 1.4);
    motion?.addSwing(bale, i * 2.1);
  });
}

/* ------------------------------------------------------------- works shed */

/**
 * The works shed: four posts, a corrugated roof tipped back, a scrap back wall
 * and the bench under it. It is the one roofed building inside the wall, so it
 * reads as the place where the yard is mended.
 */
export function buildWorkshop(scene, mats, baseY) {
  const grp = new THREE.Group();
  grp.position.set(WORKSHOP.at.x, baseY, WORKSHOP.at.y);
  grp.rotation.y = WORKSHOP.yaw;
  grp.name = "works shed";

  const W = 9;
  const D = 6.5;
  const H = 4.2;
  const steel = [];
  const scrap = [];

  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      steel.push(box(0.22, H, 0.22, sx * (W / 2 - 0.3), H / 2, sz * (D / 2 - 0.3)));
      steel.push(strut(new THREE.Vector3(sx * (W / 2 - 0.3), H - 1.2, sz * (D / 2 - 0.3)), new THREE.Vector3(sx * (W / 2 - 0.3), H, sz * 0), 0.12, 0.12));
    }
  }
  // roof, tipped so the weather runs off the back
  scrap.push(box(W + 1.0, 0.18, D + 1.0, 0, H + 0.28, 0, 0, 0.09, 0));
  for (let i = -3; i <= 3; i++) {
    steel.push(box(0.06, 0.07, D + 0.9, (i / 3) * (W / 2), H + 0.38, 0, 0, 0.09, 0));
  }
  // back wall of scrap sheet, braced
  scrap.push(box(W, 3.1, 0.16, 0, 1.85, D / 2 - 0.35));
  for (const sx of [-3.2, -1.1, 1.1, 3.2]) {
    steel.push(box(0.1, 3.2, 0.1, sx, 1.9, D / 2 - 0.46));
  }
  // bench, with a vice and a tool board
  scrap.push(box(6.2, 0.16, 1.1, 0, 1.0, -D / 2 + 1.3));
  for (const sx of [-2.8, 0, 2.8]) steel.push(box(0.16, 1.0, 0.16, sx, 0.5, -D / 2 + 1.3));
  steel.push(box(0.5, 0.3, 0.4, -2.0, 1.2, -D / 2 + 1.3));
  scrap.push(box(5.4, 2.0, 0.1, 0, 2.2, D / 2 - 0.6));

  addMerged(grp, steel, mats.steel, "shed frame");
  addMerged(grp, scrap, mats.scrap, "shed sheet");

  // a work lamp on the open side
  addMerged(grp, [box(0.5, 0.24, 0.3, 0, H - 0.2, -D / 2 + 0.15)], mats.paint, "shed lamp");

  scene.add(grp);
}

/* --------------------------------------------------------- watchtowers */

function watchtowerParts() {
  const steel = [];
  const paint = [];
  const H = 7.4;

  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      steel.push(
        strut(
          new THREE.Vector3(sx * 2.1, 0, sz * 2.1),
          new THREE.Vector3(sx * 1.05, H, sz * 1.05),
          0.2,
          0.2,
        ),
      );
    }
  }
  for (let y = 1.6; y < H; y += 1.9) {
    const w = 2.1 - (y / H) * 1.05;
    for (const sz of [-1, 1]) steel.push(box(w * 2, 0.1, 0.1, 0, y, sz * w));
    for (const sx of [-1, 1]) steel.push(box(0.1, 0.1, w * 2, sx * w, y, 0));
  }
  steel.push(box(3.1, 0.18, 3.1, 0, H, 0));
  // scrap parapet round the deck, so it reads as a cabin rather than a table
  for (const sz of [-1, 1]) steel.push(box(3.2, 1.0, 0.12, 0, H + 0.55, sz * 1.5));
  for (const sx of [-1, 1]) steel.push(box(0.12, 1.0, 3.2, sx * 1.5, H + 0.55, 0));
  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      steel.push(box(0.1, 1.1, 0.1, sx * 1.45, H + 0.6, sz * 1.45));
      steel.push(box(0.1, 2.4, 0.1, sx * 1.35, H + 1.2, sz * 1.35));
    }
  }
  steel.push(box(3.4, 0.14, 3.4, 0, H + 2.5, 0));
  paint.push(box(2.6, 0.9, 0.9, 0, H + 1.1, 1.1)); // floodlight bar
  return { steel, paint };
}

export function buildWatchtowers(scene, mats, baseY) {
  for (const spot of WATCH_SPOTS) {
    const grp = new THREE.Group();
    grp.position.set(spot.at.x, baseY, spot.at.y);
    grp.rotation.y = spot.yaw;
    grp.name = `${spot.gate} watchtower`;
    const { steel, paint } = watchtowerParts();
    addMerged(grp, steel, mats.steel, "tower steel");
    addMerged(grp, paint, mats.scrap, "tower lamp");
    scene.add(grp);
  }
}

/* ------------------------------------------------------------------ mounds */

export function buildMounds(scene, field, mats, baseY) {
  const rnd = seeded(811);
  MOUND_SPOTS.forEach((at, i) => {
    const r = 3.4 + rnd() * 4.2;
    const squash = 0.3 + rnd() * 0.2;
    const geo = new THREE.SphereGeometry(r, 22, 11, 0, TAU, 0, Math.PI / 2);
    const pos = geo.attributes.position;
    for (let k = 0; k < pos.count; k++) {
      const x = pos.getX(k);
      const y = pos.getY(k);
      const z = pos.getZ(k);
      const s = 1 + 0.26 * Math.sin(x * 0.5 + z * 0.35) * Math.cos(z * 0.6 - y * 0.8);
      pos.setXYZ(k, x * s, y * (0.8 + 0.4 * s), z * s);
    }
    pos.needsUpdate = true;
    geo.computeVertexNormals();
    const mound = new THREE.Mesh(geo, mats.mound);
    mound.position.set(at.x, baseY - 0.1, at.y);
    mound.scale.set(1, squash, 1);
    mound.rotation.y = rnd() * TAU;
    mound.castShadow = true;
    mound.receiveShadow = true;
    mound.name = "mound";
    scene.add(mound);

    // half-buried bales and drums tipped down the slopes
    for (let k = 0; k < 9; k++) {
      const a = rnd() * TAU;
      const rr = (0.35 + rnd() * 0.5) * r;
      const h = Math.sqrt(Math.max(0, 1 - (rr / r) ** 2)) * r * squash;
      field.add({
        x: at.x + Math.cos(a) * rr,
        y: baseY + h - 0.3,
        z: at.y + Math.sin(a) * rr,
        yaw: rnd() * Math.PI,
        lean: (rnd() - 0.5) * 0.5,
        roll: (rnd() - 0.5) * 0.5,
        scale: 0.92 + rnd() * 0.1,
        color: randomPaint(),
      });
    }
  });
}
