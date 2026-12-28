import * as THREE from "three";
import { seeded } from "./textures.js";
import { POLY, distToEdge, insidePoly, WALL_BASE } from "./mapWall.js";
import {
  RING,
  SECTIONS,
  sectionYaw,
  AVENUE,
  SUMP_ALLEY,
  reservedCircles,
  isFree,
  BIG_RIDES,
  COOL,
} from "./plan.js";
import { box, addMerged } from "./parts.js";
import { buildArena } from "./arena.js";
import { buildMarket } from "./market.js";
import { buildFair } from "./fair.js";
import { buildFunhouse } from "./funhouse.js";
import { buildShowground } from "./showground.js";
import { buildSpooks } from "./spooks.js";
import { buildCarnival } from "./carnival.js";
import { buildRides, rideLayout } from "./rides.js";
import { buildWrecks, wreckLayout } from "./wrecks.js";
import { buildBigRides } from "./bigrides.js";
import { buildCoolWorld } from "./coolworld.js";
import { buildGrandTop } from "./grandtop.js";

const TAU = Math.PI * 2;

/** A flat strip of ground from a to b, `width` metres across. */
function strip(parent, mat, a, b, width, y, name) {
  const len = Math.hypot(b.x - a.x, b.z - a.z);
  const yaw = Math.atan2(-(b.z - a.z), b.x - a.x);
  const geo = new THREE.BoxGeometry(len, 0.06, width);
  geo.applyMatrix4(new THREE.Matrix4().makeRotationY(yaw));
  geo.translate((a.x + b.x) / 2, y, (a.z + b.z) / 2);
  addMerged(parent, [geo], mat, name);
}

/**
 * The settlement inside the walls: the fighting bowl at the centre, six
 * territories round it, the crooked midway joining them all, and the gate road
 * and alley that feed it. `buildGround` already laid the raised pad; this puts
 * the walkways and the loose salvage on top.
 */
export function buildSettlement(root, mats, { field, motion, baseY = WALL_BASE } = {}) {
  const rnd = seeded(4242);
  const ground = new THREE.Group();
  ground.name = "settlement ground";
  root.add(ground);

  const sawdust = mats.dirt.clone();
  sawdust.color.set(0xb9a88a);
  const packed = mats.yard.clone();
  packed.color.set(0x6f6553);
  const pale = mats.board.clone();
  pale.color.set(0xd8d2c4);

  // the walkway round the bowl, then the midway outside it
  const ringWalk = new THREE.RingGeometry(RING.rTier - 0.4, RING.rFence + 0.5, 72);
  ringWalk.rotateX(-Math.PI / 2);
  ringWalk.translate(RING.x, baseY + 0.02, RING.z);
  addMerged(ground, [ringWalk], sawdust, "ring walk");

  const midBand = new THREE.RingGeometry(RING.rFence + 0.5, RING.rMid + 2.4, 72);
  midBand.rotateX(-Math.PI / 2);
  midBand.translate(RING.x, baseY + 0.015, RING.z);
  addMerged(ground, [midBand], packed, "midway band");

  // the gate road and the crooked alley
  strip(ground, packed, AVENUE.from, AVENUE.to, AVENUE.width, baseY + 0.022, "gate road");
  for (let i = 0; i < SUMP_ALLEY.length - 1; i++) {
    strip(ground, packed, SUMP_ALLEY[i], SUMP_ALLEY[i + 1], 3.6, baseY + 0.02, `alley floor ${i}`);
  }

  // a pad of packed earth under every territory, a touch proud of the yard
  for (const s of SECTIONS) {
    const geo = new THREE.BoxGeometry(s.d + 1.2, 0.05, s.w + 1.2);
    geo.applyMatrix4(new THREE.Matrix4().makeRotationY(sectionYaw(s)));
    geo.translate(s.x, baseY + 0.018, s.z);
    addMerged(ground, [geo], packed, `${s.id} ground`);
  }

  // chalked marks on the ring walk: a foul line and a few tally squares
  for (let i = 0; i < 10; i++) {
    const a = (i / 10) * TAU;
    const r = RING.rTier + 0.8;
    const geo = new THREE.BoxGeometry(0.9, 0.012, 0.14);
    geo.applyMatrix4(new THREE.Matrix4().makeRotationY(-a));
    geo.translate(RING.x + Math.cos(a) * r, baseY + 0.035, RING.z + Math.sin(a) * r);
    addMerged(ground, [geo], pale, "walk mark");
  }

  const arena = buildArena(root, mats, { field, motion, baseY });
  const market = buildMarket(root, mats, { field, baseY });
  const fair = buildFair(root, mats, { field, motion, baseY });
  const funhouse = buildFunhouse(root, mats, { motion, baseY });
  const showground = buildShowground(root, mats, { baseY });
  const spooks = buildSpooks(root, mats, { baseY });
  const carnival = buildCarnival(root, mats, { baseY, motion });
  const grandTop = buildGrandTop(root, mats, { baseY, motion });
  // the three big rides take their ground first, then the small tents and signs,
  // then the wreck belt fills what is left
  const bigs = BIG_RIDES.map((r) => ({ x: r.x, z: r.z, r: r.r }));
  const bigInfo = buildBigRides(root, mats, { baseY, motion });
  // the cartoon corner takes its ground next, so nothing else crowds the cards
  const coolInfo = buildCoolWorld(root, mats, { baseY });
  const cool = [
    { x: COOL.wall.x, z: COOL.wall.z, r: COOL.wall.r },
    ...COOL.doodles.map((d) => ({ x: d.x, z: d.z, r: d.r })),
  ];
  const taken = bigs.concat(cool);
  const rides = rideLayout(20261, taken);
  const wreckage = wreckLayout(31337, rides.concat(taken));
  const rideInfo = buildRides(root, mats, { baseY, layout: rides, motion });
  const wreckInfo = buildWrecks(root, mats, { baseY, layout: wreckage });

  /* --------------------------------------------------------- loose salvage */

  // bales, tyres, drums and scrap heaps in the gaps between territories, kept
  // away from the bowl, the walkway and every plot
  const circles = reservedCircles();
  const free = [];
  for (let tries = 0; tries < 500 && free.length < 20; tries++) {
    const x = -52 + rnd() * 104;
    const z = -64 + rnd() * 128;
    if (!insidePoly(new THREE.Vector2(x, z), POLY)) continue;
    if (distToEdge(new THREE.Vector2(x, z), POLY) < 7) continue;
    if (!isFree(x, z, circles, 1.5)) continue;
    if (!isFree(x, z, free.map((p) => ({ x: p.x, z: p.z, r: 3.4 })), 0.5)) continue;
    free.push({ x, z });
  }

  for (const p of free) {
    if (rnd() < 0.45) {
      // a short stack of crushed cars left out for the wall crews
      const yaw = rnd() * Math.PI;
      const cols = 2 + Math.floor(rnd() * 3);
      for (let c = 0; c < cols; c++) {
        for (let k = 0; k < 2; k++) {
          if (rnd() < 0.2) continue;
          field.add({
            x: p.x + Math.cos(yaw) * (c - cols / 2) * 2.6,
            y: baseY + 0.02 + k * 0.95,
            z: p.z + Math.sin(yaw) * (c - cols / 2) * 2.6,
            yaw: yaw + (rnd() - 0.5) * 0.08,
            roll: (rnd() - 0.5) * 0.05,
            scale: 0.95 + rnd() * 0.06,
          });
        }
      }
    }
  }

  // tyre stacks
  const tyreGeo = new THREE.TorusGeometry(0.44, 0.15, 7, 16);
  tyreGeo.rotateX(Math.PI / 2);
  const tireMats = [];
  for (const p of free) {
    if (rnd() < 0.5) continue;
    const count = 2 + Math.floor(rnd() * 4);
    for (let k = 0; k < count; k++) {
      tireMats.push(
        new THREE.Matrix4().compose(
          new THREE.Vector3(p.x + (rnd() - 0.5) * 0.2, baseY + 0.16 + k * 0.29, p.z + (rnd() - 0.5) * 0.2),
          new THREE.Quaternion().setFromEuler(new THREE.Euler(0, rnd() * Math.PI, 0)),
          new THREE.Vector3(1, 1, 1),
        ),
      );
    }
  }
  if (tireMats.length) {
    const tires = new THREE.InstancedMesh(tyreGeo, mats.tire, tireMats.length);
    tireMats.forEach((m, i) => tires.setMatrixAt(i, m));
    tires.instanceMatrix.needsUpdate = true;
    tires.castShadow = true;
    tires.receiveShadow = true;
    tires.name = "loose tyres";
    root.add(tires);
  }

  // oil drums, some on their sides
  const drumGeo = new THREE.CylinderGeometry(0.29, 0.29, 0.88, 12);
  const drumColours = ["#7d3a2a", "#3f5b46", "#4c5560", "#8a7a58", "#6a5040"];
  const DRUMS = 24;
  const drums = new THREE.InstancedMesh(drumGeo, mats.drum, DRUMS);
  const m4 = new THREE.Matrix4();
  const q = new THREE.Quaternion();
  for (let i = 0; i < DRUMS; i++) {
    const p = free[i % free.length] || { x: RING.x, z: RING.z };
    const tipped = rnd() < 0.3;
    q.setFromEuler(new THREE.Euler(tipped ? Math.PI / 2 : 0, rnd() * Math.PI, tipped ? rnd() * Math.PI : 0));
    m4.compose(
      new THREE.Vector3(p.x + (rnd() - 0.5) * 3.2, baseY + (tipped ? 0.3 : 0.45), p.z + (rnd() - 0.5) * 3.2),
      q,
      new THREE.Vector3(1, 1, 1),
    );
    drums.setMatrixAt(i, m4);
    drums.setColorAt(i, new THREE.Color(drumColours[i % drumColours.length]));
  }
  drums.instanceMatrix.needsUpdate = true;
  if (drums.instanceColor) drums.instanceColor.needsUpdate = true;
  drums.castShadow = true;
  drums.receiveShadow = true;
  drums.name = "loose drums";
  root.add(drums);

  // scrap heaps and standing water
  const heaps = [];
  const pools = [];
  for (const p of free) {
    if (rnd() < 0.32) {
      const size = 1.2 + rnd() * 1.6;
      const geo = new THREE.IcosahedronGeometry(size, 2);
      const pos = geo.attributes.position;
      for (let k = 0; k < pos.count; k++) {
        const x = pos.getX(k);
        const y = pos.getY(k);
        const z = pos.getZ(k);
        const scale = 1 + 0.28 * Math.sin(x * 1.9 + z * 1.3) * Math.cos(z * 2.2 - y * 1.7);
        pos.setXYZ(k, x * scale, Math.max(y * scale * 0.55, -size * 0.1), z * scale);
      }
      pos.needsUpdate = true;
      geo.computeVertexNormals();
      geo.rotateY(rnd() * Math.PI);
      geo.translate(p.x, baseY + size * 0.3, p.z);
      heaps.push(geo);
    }
    if (rnd() < 0.12) {
      const pool = new THREE.CircleGeometry(1.0 + rnd() * 2.0, 20);
      pool.rotateX(-Math.PI / 2);
      pool.rotateY(rnd() * Math.PI);
      pool.translate(p.x, baseY + 0.045, p.z);
      pools.push(pool);
    }
  }
  addMerged(root, heaps, mats.scrap, "scrap heaps");
  addMerged(root, pools, mats.water, "yard pools");

  // banner poles along the gate road, flying the yard's colours. Each pole's
  // three streamers hang on their own pivot, so they flap round the pole.
  const poles = [];
  let bannerPole = 0;
  for (const t of [0.24, 0.46, 0.68]) {
    const x = AVENUE.from.x + (AVENUE.to.x - AVENUE.from.x) * t;
    const z = AVENUE.from.z + (AVENUE.to.z - AVENUE.from.z) * t;
    const dir = new THREE.Vector2(AVENUE.to.x - AVENUE.from.x, AVENUE.to.z - AVENUE.from.z).normalize();
    const side = new THREE.Vector2(-dir.y, dir.x);
    for (const sd of [-1, 1]) {
      const px = x + side.x * sd * 4.4;
      const pz = z + side.y * sd * 4.4;
      poles.push(box(0.14, 5.4, 0.14, px, baseY + 2.7, pz));
      const pivot = new THREE.Group();
      pivot.name = `road-banner-${bannerPole}`;
      pivot.position.set(px, baseY, pz);
      root.add(pivot);
      addMerged(
        pivot,
        [0, 1, 2].map((k) =>
          box(
            0.04,
            0.62,
            0.22,
            side.x * -sd * 0.2,
            4.9 - k * 0.66,
            side.y * -sd * 0.2,
            Math.atan2(-dir.y, dir.x),
          ),
        ),
        mats.canvas,
        "road banners",
      );
      motion?.addFlap(pivot, { phase: bannerPole * 1.1, amp: 0.38, lift: 0.05, rate: 13 });
      bannerPole += 1;
    }
  }
  addMerged(root, poles, mats.wood, "road banner poles");

  return {
    sections: SECTIONS.length,
    portals: funhouse.portals,
    signs: funhouse.signs,
    showground,
    spooks,
    carnival,
    grandTop,
    rides: rideInfo,
    wrecks: wreckInfo,
    bigRides: bigInfo,
    coolWorld: coolInfo,
    arena,
    market,
    fair,
    bales: field.count,
  };
}
