import test from "node:test";
import assert from "node:assert/strict";
import * as THREE from "three";
import {
  POLY,
  GATES,
  distToEdge,
  insidePoly,
  closestOnPath,
} from "../src/mapWall.js";
import { rideLayout } from "../src/rides.js";
import { helterRideCourse, tunnelRideCourse, helterRidePose, rideProgress } from "../src/ride.js";
import { wreckLayout } from "../src/wrecks.js";
import { existsSync, readFileSync } from "node:fs";
import { WORLDSMITH_PARTS, BASELINE_TEMPLATE, worldsmithPack } from "../src/worldsmith.js";
import { NEW_LEVEL, roomById, crossingFor, routeIsLinked, newLevelSummary, roomSign } from "../src/newLevel.js";
import { layoutRooms, layoutCrossings } from "../src/newLevelBuild.js";
import {
  RING,
  SECTIONS,
  AVENUE,
  SUMP_ALLEY,
  MAIN_GATE,
  sectionCorners,
  sectionPoint,
  sectionClearance,
  portalOf,
  reservedCircles,
  isFree,
  openGround,
  CARNIVAL,
  BIG_RIDES,
  COOL,
  HELTER_ROUTE,
  GRAND_TOP,
  SHOWGROUND,
  PORTAL_SHUTS,
  BOWL_GATES,
  WARD,
  PITS,
  COASTERS,
  TEACUP,
  KLOWN_SPEC,
  WARDEN_HEAD,
  wardenAttackHits,
  wardenSave,
  GATE_PUZZLE,
  coasterPoint,
  plotGap,
} from "../src/plan.js";

/** The yard helpers take 2D points, where z is y. */
const flat = (p) => new THREE.Vector2(p.x, p.z);

/** Separating-axis test for two oriented rectangles given as corner lists. */
function overlaps(a, b) {
  for (const corners of [a, b]) {
    for (let i = 0; i < 4; i++) {
      const p = corners[i];
      const q = corners[(i + 1) % 4];
      const axis = { x: -(q.z - p.z), z: q.x - p.x };
      const len = Math.hypot(axis.x, axis.z);
      axis.x /= len;
      axis.z /= len;
      const project = (set) => {
        let lo = Infinity;
        let hi = -Infinity;
        for (const c of set) {
          const v = c.x * axis.x + c.z * axis.z;
          lo = Math.min(lo, v);
          hi = Math.max(hi, v);
        }
        return [lo, hi];
      };
      const [a0, a1] = project(a);
      const [b0, b1] = project(b);
      if (a1 < b0 + 0.01 || b1 < a0 + 0.01) return false;
    }
  }
  return true;
}

test("the bowl stands on the roomiest ground in the yard", () => {
  assert.ok(distToEdge(flat({ x: RING.x, z: RING.z }), POLY) > RING.rOuter + 10);
  assert.ok(RING.rPit < RING.rTier && RING.rTier < RING.rMid && RING.rMid < RING.rOuter);
});

test("every territory stands inside the wall with room to spare", () => {
  assert.equal(SECTIONS.length, 6);
  assert.equal(new Set(SECTIONS.map((s) => s.id)).size, SECTIONS.length);
  for (const s of SECTIONS) {
    for (const c of sectionCorners(s)) {
      assert.equal(insidePoly(flat(c), POLY), true, `${s.name} reaches past the wall`);
    }
    const clear = sectionClearance(s);
    assert.ok(clear > 4, `${s.name} has only ${clear.toFixed(1)} m to the wall`);
    assert.ok(s.w > 6 && s.d > 6, `${s.name} is too small to hold a stall`);
  }
});

test("no territory sits on the bowl or on another territory", () => {
  for (let i = 0; i < SECTIONS.length; i++) {
    const s = SECTIONS[i];
    let nearest = Infinity;
    for (let u = -0.5; u <= 0.5; u += 0.25) {
      for (let v = -0.5; v <= 0.5; v += 0.25) {
        const p = sectionPoint(s, u * s.w, v * s.d);
        nearest = Math.min(nearest, Math.hypot(p.x - RING.x, p.z - RING.z));
      }
    }
    assert.ok(
      nearest > RING.rMid + 1.5,
      `${s.name} closes to ${nearest.toFixed(1)} m of the bowl`,
    );
    for (let k = i + 1; k < SECTIONS.length; k++) {
      assert.equal(
        overlaps(sectionCorners(s), sectionCorners(SECTIONS[k])),
        false,
        `${s.name} overlaps ${SECTIONS[k].name}`,
      );
    }
  }
});

test("every territory has a door: on the midway, or on its own alley", () => {
  for (const s of SECTIONS) {
    if (s.link === "alley") continue;
    const portal = portalOf(s);
    assert.ok(portal.gap > 0 && portal.gap < 9, `${s.name}'s door is ${portal.gap.toFixed(1)} m from the midway`);
    assert.ok(Math.hypot(portal.at.x - RING.x, portal.at.z - RING.z) > RING.rMid - 0.01);
  }
});

test("the gate road runs from the north gate to the ring", () => {
  const gap = closestOnPath(POLY, MAIN_GATE.at).dist;
  assert.ok(gap < 1, "the main gate moved off the wall");
  for (let t = 0; t <= 1.0001; t += 0.05) {
    const x = AVENUE.from.x + (AVENUE.to.x - AVENUE.from.x) * t;
    const z = AVENUE.from.z + (AVENUE.to.z - AVENUE.from.z) * t;
    if (t > 0.08 && t < 0.94) assert.equal(insidePoly(flat({ x, z }), POLY), true, "the gate road leaves the yard");
  }
  assert.ok(Math.hypot(AVENUE.to.x - RING.x, AVENUE.to.z - RING.z) > RING.rMid);
});

test("the crooked alley to the sump stays on the pad", () => {
  for (let i = 0; i < SUMP_ALLEY.length - 1; i++) {
    const a = SUMP_ALLEY[i];
    const b = SUMP_ALLEY[i + 1];
    for (let t = 0; t <= 1.0001; t += 0.2) {
      const x = a.x + (b.x - a.x) * t;
      const z = a.z + (b.z - a.z) * t;
      assert.equal(insidePoly(flat({ x, z }), POLY), true, `the alley leaves the yard near ${x.toFixed(1)},${z.toFixed(1)}`);
      assert.ok(distToEdge(flat({ x, z }), POLY) > 2.2, "the alley runs too close to the wall");
    }
  }
});

test("the carnival stands clear of the bowl, the plots and the walls", () => {
  const circles = reservedCircles();
  for (const t of CARNIVAL.tents) {
    assert.equal(insidePoly(flat(t), POLY), true, `${t.id} is outside the wall`);
    assert.ok(distToEdge(flat(t), POLY) > t.r + 3, `${t.id} has only ${distToEdge(flat(t), POLY).toFixed(1)} m to the wall`);
    assert.ok(isFree(t.x, t.z, circles, t.r), `${t.id} stands on something else`);
    assert.ok(
      Math.hypot(t.x - RING.x, t.z - RING.z) > RING.rOuter + t.r,
      `${t.id} reaches the bowl`,
    );
    for (const o of CARNIVAL.tents) {
      if (o.id === t.id) continue;
      assert.ok(
        Math.hypot(t.x - o.x, t.z - o.z) > t.r + o.r + 1,
        `${t.id} closes on ${o.id}`,
      );
    }
  }
  // the fake fronts, the klown mouth and the signs are thin, so they only need
  // room off the wall and off the bowl
  for (const item of [...CARNIVAL.walls, CARNIVAL.mouth, ...CARNIVAL.signs]) {
    assert.equal(insidePoly(flat(item), POLY), true, `${item.id} is outside the wall`);
    assert.ok(distToEdge(flat(item), POLY) > 6, `${item.id} is too close to the wall`);
    assert.ok(
      Math.hypot(item.x - RING.x, item.z - RING.z) > RING.rOuter + 2,
      `${item.id} stands on the bowl`,
    );
  }
});

test("the helter-skelter line runs round the walkway, downhill", () => {
  const r = HELTER_ROUTE;
  // the board keeps to the ring walkway, clear of the tiers and the plots
  assert.ok(r.radius > RING.rConcourse && r.radius < RING.rOuter, "the line leaves the walkway");
  assert.ok(r.top > r.bottom, "the line does not run downhill");
  assert.ok(r.top < 10.4, "the line starts above the tower");
  for (const s of r.stops) {
    assert.ok(s.at > 0 && s.at < 1, `${s.id} is not on the lap`);
  }
  for (let i = 1; i < r.stops.length; i++) {
    assert.ok(r.stops[i].at > r.stops[i - 1].at, "the stops are out of order");
  }
});

test("the helter-skelter ride follows the chute from the top deck to the mat", () => {
  const course = helterRideCourse();
  const site = BIG_RIDES.find((r) => r.id === "helter");
  // it starts at the top of the tower, above the landing deck
  assert.ok(Math.hypot(course.start.x - site.x, course.start.z - site.z) < 3.6, "the ride does not start on the tower");
  assert.ok(course.start.y > course.baseY + 10, "the ride does not start up the tower");
  // it ends stood on the mat on the walkway, lower than the start by the drop
  const r = HELTER_ROUTE;
  assert.ok(Math.abs(Math.hypot(course.stand.x - RING.x, course.stand.z - RING.z) - (r.radius + 1)) < 0.01, "the ride does not end on the mat");
  assert.ok(Math.abs(course.stand.y - (course.baseY + 1.7)) < 1e-6, "the ride does not end at eye height");
  assert.ok(course.start.y - course.stand.y > 7, "the ride does not drop down the slide");
  // the middle of the ride stays on the lap, over the walkway board
  const pose = helterRidePose(course, 0.5);
  const rho = Math.hypot(pose.pos.x - RING.x, pose.pos.z - RING.z);
  assert.ok(Math.abs(rho - r.radius) < 0.8, "the ride leaves the lap");
  assert.ok(pose.pos.y > course.baseY + 3, "the ride drops below the board");
  // the whole course keeps off the ground, and the pose closes on the mat facing the walkway
  for (let i = 0; i <= 40; i++) {
    const q = helterRidePose(course, i / 40);
    assert.ok(q.pos.y > course.baseY + 1.5, "the camera goes underground on the ride");
  }
  const end = helterRidePose(course, 1);
  assert.ok(end.pos.distanceTo(course.stand) < 1e-4, "the ride does not stop on the mat");
  assert.ok(end.look.distanceTo(course.endLook) < 1e-4, "the ride does not settle facing the walkway");
  // the ride moves along the course over time and has a sane length in seconds
  assert.equal(rideProgress(0), 0);
  assert.equal(rideProgress(1), 1);
  const early = helterRidePose(course, 0.25).pos;
  const late = helterRidePose(course, 0.75).pos;
  assert.ok(early.distanceTo(late) > 20, "the ride barely moves");
  assert.ok(course.duration > 15 && course.duration < 45, `the ride takes ${course.duration} s`);
});

test("the mirror tunnel ride runs from the tunnel mouth into the big top", () => {
  const course = tunnelRideCourse();
  const [from, to] = SHOWGROUND.tunnel;
  const top = SHOWGROUND.bigTop;
  // it starts just outside the tunnel mouth, at walk height
  assert.ok(Math.hypot(course.start.x - from.x, course.start.z - from.z) < 2.6, "the tunnel ride does not start at the mouth");
  assert.ok(Math.abs(course.start.y - (course.baseY + 1.67)) < 0.01, "the tunnel ride does not start at eye height");
  // the path goes through the tunnel, round the big top and stops in the middle
  const samples = [];
  for (let i = 0; i <= 120; i++) samples.push(course.curve.getPointAt(i / 120));
  const nearTunnelEnd = Math.min(...samples.map((p) => Math.hypot(p.x - to.x, p.z - to.z)));
  assert.ok(nearTunnelEnd < 1.2, "the tunnel ride misses the tunnel end");
  const insideTop = samples.filter((p) => Math.hypot(p.x - top.x, p.z - top.z) < 4.5).length;
  assert.ok(insideTop > 15, "the tunnel ride does not enter the big top");
  for (const p of samples) assert.ok(p.y > course.baseY + 1.4, "the tunnel ride camera goes underground");
  assert.ok(Math.hypot(course.stand.x - top.x, course.stand.z - top.z) < 0.01, "the tunnel ride does not stop in the big top");
  const end = helterRidePose(course, 1);
  assert.ok(end.pos.distanceTo(course.stand) < 1e-4, "the tunnel ride does not settle at the stop");
  assert.ok(end.look.distanceTo(course.endLook) < 1e-4, "the tunnel ride does not settle facing the porch");
  assert.ok(course.duration > 8 && course.duration < 30, `the tunnel ride takes ${course.duration} s`);
});

test("the walkway is shut between the stops, so the slide is the only way on", () => {
  const r = HELTER_ROUTE;
  // one shut for each stretch of walkway between two stops
  assert.equal(r.barriers.length, r.stops.length, "a stretch of walkway is left open");
  // the shut covers the walkway from its inside edge to its outside edge
  assert.ok(r.barrierSpan.inner <= RING.rConcourse, "the shut leaves a way past on the inside");
  assert.ok(r.barrierSpan.outer >= RING.rOuter, "the shut leaves a way past on the outside");
  const stops = r.stops.map((s) => s.at).sort((a, b) => a - b);
  const shuts = r.barriers.map((b) => b.at).sort((a, b) => a - b);
  const lap = 2 * Math.PI * r.radius;
  for (let i = 0; i < stops.length; i++) {
    const lo = stops[i];
    const hi = i + 1 < stops.length ? stops[i + 1] : stops[0] + 1;
    const inGap = shuts.filter((t) => (t > lo && t < hi) || (t + 1 > lo && t + 1 < hi));
    assert.equal(inGap.length, 1, `the stretch from ${lo} to ${hi} is not shut once`);
    // standing room either side of the shut, so the crowd can still reach the stop
    for (const t of inGap) {
      for (const st of stops) {
        const d = Math.min(Math.abs(t - st), Math.abs(t + 1 - st));
        assert.ok(d * lap > 6, `a shut stands on top of the stop at ${st}`);
      }
    }
  }
  // no shut stands in a gate opening on the bowl: the north gate and the six
  // plot portals all stay clear
  assert.equal(BOWL_GATES.length, SECTIONS.length + 1);
  for (const b of r.barriers) {
    const a = r.from + b.at * r.laps * 2 * Math.PI;
    for (const g of BOWL_GATES) {
      const d = Math.abs(Math.atan2(Math.sin(a - g.angle), Math.cos(a - g.angle)));
      assert.ok(
        d * r.radius >= r.gateClear,
        `${b.id} shuts the gate to ${g.id}, only ${(d * r.radius).toFixed(1)} m away`,
      );
    }
  }
});

test("the cartoon corner stands on free ground", () => {
  const w = COOL.wall;
  assert.equal(openGround(w.x, w.z, w.r), true, "the painted city front has no room");
  for (const d of COOL.doodles) {
    assert.equal(openGround(d.x, d.z, d.r), true, `${d.id} has no room where it stands`);
    assert.ok(
      Math.hypot(d.x - w.x, d.z - w.z) > d.r + w.r,
      `${d.id} crowds the city front`,
    );
    for (const o of BIG_RIDES) {
      assert.ok(Math.hypot(d.x - o.x, d.z - o.z) > d.r + o.r, `${d.id} crowds the ${o.id}`);
    }
  }
});

test("the three big rides stand on free ground, clear of each other", () => {
  for (const r of BIG_RIDES) {
    assert.equal(openGround(r.x, r.z, r.r), true, `${r.id} has no room where it stands`);
    for (const o of BIG_RIDES) {
      if (o.id === r.id) continue;
      assert.ok(
        Math.hypot(r.x - o.x, r.z - o.z) > r.r + o.r + 2,
        `${r.id} closes on ${o.id}`,
      );
    }
    // close enough to the bowl that the crowd on the walkway can see it
    assert.ok(
      Math.hypot(r.x - RING.x, r.z - RING.z) < RING.rMid + 22,
      `${r.id} stands too far out to be seen from the walkway`,
    );
  }
});

test("every plot door on the ring side is shut", () => {
  assert.equal(PORTAL_SHUTS.length, SECTIONS.length, "a plot door is left open");
  for (const s of SECTIONS) {
    const sh = PORTAL_SHUTS.find((p) => p.id === s.id);
    assert.ok(sh, `${s.id} has no shut on its door`);
    const p = portalOf(s);
    // the shut stands at the plot front, where the crooked door run ends
    assert.ok(Math.hypot(sh.x - p.door.x, sh.z - p.door.z) < 0.5, `${s.id} shut is off its door`);
    // it is wider than the door run (posts at 1.35 m each side), so it closes it
    assert.ok(sh.len >= 2.9, `${s.id} shut leaves a gap at the door`);
    // it faces along the door run, so its length runs across the doorway
    const run = { x: p.door.x - p.at.x, z: p.door.z - p.at.z };
    const rl = Math.hypot(run.x, run.z);
    const face = { x: Math.sin(sh.ry), z: Math.cos(sh.ry) };
    assert.ok((face.x * run.x + face.z * run.z) / rl > 0.99, `${s.id} shut is turned off the doorway`);
    // and it stands outside the ring walkway, clear of the slide and its stops
    const rd = Math.hypot(sh.x - RING.x, sh.z - RING.z);
    assert.ok(rd > RING.rMid + 1.5, `${s.id} shut stands on the ring walkway`);
  }
});

test("the Grand Top roofs the bowl and is the biggest tent in the yard", () => {
  // it stands over the middle of the bowl
  assert.equal(GRAND_TOP.x, RING.x);
  assert.equal(GRAND_TOP.z, RING.z);
  // wider and higher than every other tent, by a long way
  for (const t of CARNIVAL.tents) {
    assert.ok(GRAND_TOP.r > t.r * 2, `${t.id} is close in width to the Grand Top`);
    assert.ok(GRAND_TOP.peak > t.peak * 2, `${t.id} is close in height to the Grand Top`);
  }
  assert.ok(GRAND_TOP.r > SHOWGROUND.bigTop.r * 2, "the showground top is close in width");
  assert.ok(GRAND_TOP.r > SHOWGROUND.sideshow.r * 4, "the sideshow is close in width");
  // the roof reaches past the outer edge of the walkway
  assert.ok(GRAND_TOP.r > RING.rOuter + 0.3, "the roof stops short of the walkway");
  // the eave clears the floodlight masts and the top of the helter chute
  assert.ok(GRAND_TOP.eave > HELTER_ROUTE.top + 8, "the eave hangs too low over the walkway");
  // the masts stand on the fence round the tiers, clear of the slide and its stops
  assert.ok(GRAND_TOP.mastR <= RING.rFence && GRAND_TOP.mastR > RING.rTier, "the masts miss the fence round the tiers");
  assert.ok(HELTER_ROUTE.radius - GRAND_TOP.mastR > 2.5, "a mast stands in the way of the slide");
  // the orb hangs over the middle of the bowl, well under the roof
  assert.ok(GRAND_TOP.orbY > 12 && GRAND_TOP.orbY < GRAND_TOP.peak - 8, "the orb does not hang under the roof");
});

test("the carnival rides stand clear of everything", () => {
  const items = rideLayout();
  assert.ok(items.length > 45, "the rides layout is too thin");
  for (const it of items) {
    if (it.kind === "arch") continue; // an arch spans a road on purpose
    assert.equal(openGround(it.x, it.z, it.r - 0.2), true, `${it.kind} at ${it.x},${it.z} stands on something`);
  }
});

test("the wreck belt stands clear of the grounds and the rides", () => {
  const rides = rideLayout();
  const belt = wreckLayout(31337, rides);
  const circles = reservedCircles();
  assert.ok(belt.length > 60, "the wreck belt is too thin");
  for (const it of belt) {
    assert.equal(openGround(it.x, it.z, it.r - 0.2), true, `a ${it.kind} at ${it.x},${it.z} stands on something`);
    for (const other of rides) {
      assert.ok(
        Math.hypot(it.x - other.x, it.z - other.z) > it.r + other.r - 0.5,
        `a ${it.kind} at ${it.x},${it.z} sits on a ${other.kind}`,
      );
    }
  }
});

test("the reserved ground is inside the wall or on its line", () => {
  for (const c of reservedCircles()) {
    const inside = insidePoly(flat(c), POLY);
    assert.ok(inside || distToEdge(flat(c), POLY) < 4, `reserved ground at ${c.x},${c.z} is out in the field`);
  }
});

test("the Klown Keep stands clear of the plots, tents and wall, with one locked gate", () => {
  const x0 = WARD.x - WARD.w / 2;
  const x1 = WARD.x + WARD.w / 2;
  const z0 = WARD.z - WARD.d / 2;
  const z1 = WARD.z + WARD.d / 2;
  for (const [x, z] of [
    [x0, z0],
    [x1, z0],
    [x1, z1],
    [x0, z1],
    [WARD.x, WARD.z],
  ]) {
    assert.equal(insidePoly(flat({ x, z }), POLY), true, `keep corner ${x},${z} is outside the wall`);
    assert.ok(distToEdge(flat({ x, z }), POLY) >= 4, `keep corner ${x},${z} is too close to the wall`);
    assert.ok(plotGap(x, z) >= 2, `keep corner ${x},${z} crowds a territory plot`);
    for (const t of CARNIVAL.tents) {
      assert.ok(Math.hypot(x - t.x, z - t.z) > t.r + 1, `keep corner ${x},${z} sits under tent ${t.id}`);
    }
  }
  // the locked gate is on the north wall, the open doors on the east and south
  assert.equal(WARD.gate.locked, true);
  assert.equal(WARD.gate.z, z0);
  assert.ok(WARD.gate.x > x0 && WARD.gate.x < x1);
  assert.ok(WARD.doors.every((d) => !d.locked), "only one door needs a key");
  const east = WARD.doors.find((d) => d.side === "east");
  const south = WARD.doors.find((d) => d.side === "south");
  assert.equal(east.x, x1);
  assert.ok(east.z > z0 && east.z < z1);
  assert.equal(south.z, z1);
  assert.ok(south.x > x0 && south.x < x1);
});

test("the key lies under the big top, near the tunnel stop", () => {
  const top = SHOWGROUND.bigTop;
  const d = Math.hypot(WARD.key.x - top.x, WARD.key.z - top.z);
  assert.ok(d > 1.5 && d < top.r - 1.5, `key is ${d.toFixed(1)} m from the big-top centre`);
  assert.equal(insidePoly(flat(WARD.key), POLY), true);
});

test("the spiked pits close the gaps round the keep without blocking a door", () => {
  assert.ok(PITS.length >= 4, "not enough pits to restrict the keep");
  const x0 = WARD.x - WARD.w / 2;
  const x1 = WARD.x + WARD.w / 2;
  const z0 = WARD.z - WARD.d / 2;
  const z1 = WARD.z + WARD.d / 2;
  const all = PITS.concat(WARD.doors);
  for (const pit of PITS) {
    assert.equal(insidePoly(flat(pit), POLY), true, `${pit.id} is outside the wall`);
    assert.ok(distToEdge(flat(pit), POLY) >= 3.5, `${pit.id} is too close to the wall`);
    assert.ok(plotGap(pit.x, pit.z) >= 1, `${pit.id} sits on a plot`);
    const dx = Math.max(x0 - pit.x, 0, pit.x - x1);
    const dz = Math.max(z0 - pit.z, 0, pit.z - z1);
    assert.ok(Math.hypot(dx, dz) > pit.r, `${pit.id} overlaps the keep wall`);
    for (const t of CARNIVAL.tents) {
      assert.ok(Math.hypot(pit.x - t.x, pit.z - t.z) > t.r + 1, `${pit.id} sits under tent ${t.id}`);
    }
    for (const other of all) {
      if (other === pit) continue;
      const gap = Math.hypot(pit.x - other.x, pit.z - other.z) - pit.r - (other.w || 0) / 2;
      assert.ok(gap > 0.6, `${pit.id} blocks ${other.id || "another pit"}`);
    }
  }
});

test("the two outer coasters run on the grit outside the moat", () => {
  assert.ok(COASTERS.length >= 2, "need a couple of coasters");
  for (const site of COASTERS) {
    let hi = 0;
    let lo = Infinity;
    for (let i = 0; i < 96; i++) {
      const p = coasterPoint(site, i / 96);
      assert.equal(insidePoly(flat(p), POLY), false, `${site.id} track point at ${p.x.toFixed(1)},${p.z.toFixed(1)} is inside the wall`);
      assert.ok(distToEdge(flat(p), POLY) >= 12, `${site.id} track point is in the moat`);
      for (const g of GATES) {
        assert.ok(Math.hypot(p.x - g.at.x, p.z - g.at.y) > 18, `${site.id} track crosses the approach to ${g.name}`);
      }
      hi = Math.max(hi, p.y);
      lo = Math.min(lo, p.y);
    }
    assert.ok(hi >= site.height * 0.78 && hi <= site.height + 2, `${site.id} hill is ${hi.toFixed(1)} m high`);
    assert.ok(lo > 1.8, `${site.id} track dips too low: ${lo.toFixed(1)} m`);
  }
  const [a, b] = COASTERS;
  assert.ok(Math.hypot(a.x - b.x, a.z - b.z) > 80, "the two coasters stand together");
});

test("the tilted teacup shop stands on free ground west of the keep", () => {
  assert.equal(openGround(TEACUP.x, TEACUP.z, TEACUP.groundR), true, "the teacup shop has no room");
  assert.ok(distToEdge(flat(TEACUP), POLY) > TEACUP.groundR + 3, "the shop crowds the wall");
  assert.ok(Math.abs(TEACUP.counterH - 12 * 0.3048) < 0.02, "the counter is not 12 ft high");
  assert.ok(Math.abs(TEACUP.spoonLen - 4 * 0.3048) < 0.02, "the teaspoon is not 4 ft long");
  assert.ok(TEACUP.cupLen + TEACUP.saucerR > 9, "the shop is not about 30 ft across");
  const toKeep = Math.max(
    Math.abs(TEACUP.x - WARD.x) - WARD.w / 2,
    Math.abs(TEACUP.z - WARD.z) - WARD.d / 2,
    0,
  );
  assert.ok(toKeep > TEACUP.groundR, "the shop overlaps the keep");
  for (const pit of PITS) {
    assert.ok(
      Math.hypot(TEACUP.x - pit.x, TEACUP.z - pit.z) > TEACUP.groundR + pit.r,
      `the shop sits on ${pit.id}`,
    );
  }
  for (const t of CARNIVAL.tents) {
    assert.ok(
      Math.hypot(TEACUP.x - t.x, TEACUP.z - t.z) > TEACUP.groundR + t.r,
      `the shop sits under tent ${t.id}`,
    );
  }
});

test("the klowns match the WorldSmith monster block", () => {
  assert.equal(KLOWN_SPEC.count, 6);
  assert.equal(KLOWN_SPEC.heights.length, KLOWN_SPEC.count);
  assert.equal(new Set(KLOWN_SPEC.hats).size, 4);
  assert.deepEqual([...KLOWN_SPEC.hats].sort(), ["cyan", "lime", "orange", "pink"]);
  for (const w of ["cleaver", "mallet"]) assert.ok(KLOWN_SPEC.weapons.includes(w));
  for (const h of KLOWN_SPEC.heights) {
    assert.ok(h >= 14 * 0.3048 && h <= 17 * 0.3048, `a klown is ${h} m tall, outside 14-17 ft`);
    assert.ok(h > 3 && h < 6);
  }
  assert.ok(KLOWN_SPEC.modelHeight > 3.5 && KLOWN_SPEC.modelHeight < 4);
  assert.equal(KLOWN_SPEC.panicSeconds, 60);
  assert.equal(KLOWN_SPEC.moraleDC, 13);
});

test("the warden head uses the Warden Morale rule from the monster block", () => {
  // each click rolls a d20 attack against AC 12; a miss does no damage and
  // triggers no save. Each hit and the breaking hit trigger the save; it
  // breaks on the third hit.
  assert.equal(WARDEN_HEAD.ac, 12);
  assert.equal(wardenAttackHits(1), false);
  assert.equal(wardenAttackHits(11), false);
  assert.equal(wardenAttackHits(12), true);
  assert.equal(wardenAttackHits(19), true);
  assert.equal(wardenAttackHits(20), true);
  assert.equal(WARDEN_HEAD.hp / WARDEN_HEAD.hitDamage, 3);
  assert.ok(WARDEN_HEAD.hp % WARDEN_HEAD.hitDamage === 0);
  // DC 13 Wisdom save with a +1 bonus: 11 fails (12), 12 saves (13)
  assert.equal(KLOWN_SPEC.wisSaveBonus, 1);
  assert.equal(wardenSave(11), false);
  assert.equal(wardenSave(12), true);
  assert.equal(wardenSave(1), false);
  assert.equal(wardenSave(20), true);
  // panicked for 1 minute, repeats the save at the end of each 6 s turn
  assert.equal(KLOWN_SPEC.panicSeconds, 60);
  assert.equal(KLOWN_SPEC.turnSeconds, 6);
  // every klown in the keep can see or hear the warden head
  assert.ok(KLOWN_SPEC.senseRange >= Math.hypot(WARD.w, WARD.d));
  // the exits are the two open doors; the locked gate is not an exit
  assert.equal(WARD.doors.length, 2);
  assert.ok(WARD.doors.every((d) => !d.locked));
  assert.equal(WARD.gate.locked, true);
});

test("the Klown Gate riddle is the way to unlock the gate", () => {
  const p = GATE_PUZZLE;
  assert.equal(p.answer, "The key");
  assert.ok(p.riddle.includes("laugh") && p.riddle.includes("carries me home"));
  assert.ok(p.wrong.length >= 2);
  assert.ok(!p.wrong.includes(p.answer), "a wrong answer is the right one");
  assert.ok(p.intro.includes("NO FUN WITHOUT A KEY"));
  assert.equal(p.lockoutMs, 60000);
  assert.equal(p.sealMs, 600000);
  assert.ok(p.reward.includes("300 gp"));
});

test("every WorldSmith part has a saved generator copy with a prompt and the baseline", () => {
  const ids = new Set();
  for (const p of WORLDSMITH_PARTS) {
    assert.ok(p.id && !ids.has(p.id), `duplicate or empty part id ${p.id}`);
    ids.add(p.id);
    assert.ok(p.prompt && p.prompt.length > 60, `${p.id} has no usable prompt`);
    assert.ok(
      ["existing", "draft-unapproved"].includes(p.status),
      `${p.id} has an unknown status ${p.status}`,
    );
    assert.ok(/^(content|image)\//.test(p.generator), `${p.id} has no WorldSmith generator`);
    assert.ok(Number.isFinite(p.anchor.x) && Number.isFinite(p.anchor.z), `${p.id} has no anchor`);
    const file = `worldsmith/generators/${p.id}.md`;
    assert.equal(existsSync(file), true, `${file} is missing`);
    const text = readFileSync(file, "utf8");
    assert.ok(text.includes(p.prompt), `${file} does not hold its prompt`);
    assert.ok(text.includes("worldsmith.io/generator/"), `${file} has no generator link`);
    assert.ok(text.includes("Baseline template"), `${file} has no baseline template`);
  }
  // every existing attraction family is covered
  const altIds = { shops: "exchange", funhouse: "crooked-house", fair: "thrill-yard" };
  for (const s of SECTIONS) {
    assert.ok(ids.has(s.id) || ids.has(altIds[s.id]), `no part for territory ${s.id}`);
  }
  for (const t of CARNIVAL.tents) assert.ok(ids.has(`carnival-${t.id}`), `no part for tent ${t.id}`);
  for (const c of COASTERS) assert.ok(ids.has(c.id), `no part for coaster ${c.id}`);
  for (const id of ["teacup-shop", "klown-keep", "klown-gate", "big-top-key", "killer-klowns", "spiked-pits"]) {
    assert.ok(ids.has(id), `no draft part ${id}`);
  }
  // the saved copies stay in sync with the source and with the JSON pack
  for (const p of WORLDSMITH_PARTS) {
    assert.ok(existsSync(`worldsmith/generators/${p.id}.md`), `missing copy ${p.id}`);
  }
  assert.ok(existsSync("worldsmith/parts.json"), "worldsmith/parts.json is missing");
  assert.ok(existsSync("worldsmith/ATTRACTIONS.md"), "worldsmith/ATTRACTIONS.md is missing");
  const pack = worldsmithPack();
  assert.equal(pack.parts.length, WORLDSMITH_PARTS.length);
  assert.ok(BASELINE_TEMPLATE.graphics.every((g) => existsSync(g)), "a baseline still is missing");
  assert.ok(pack.parts.some((p) => p.status === "draft-unapproved"), "the draft expansion is not marked");
});

/* ------------------------------------------- the new level from WorldSmith */

test("the new level maps the five WorldSmith scenes onto the ten map rooms", () => {
  const L = NEW_LEVEL;
  assert.equal(L.status, "draft-unapproved");
  assert.equal(L.rooms.length, 10);
  assert.equal(L.scenes.length, 5);
  assert.equal(L.entry, 1);
  const ids = L.rooms.map((r) => r.id).sort((a, b) => a - b);
  assert.deepEqual(ids, [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]);
  // round rooms: 7, 8 and 9, as drawn on the WorldSmith PNG
  for (const r of L.rooms) {
    assert.equal(r.shape, [7, 8, 9].includes(r.id) ? "circle" : "square", `room ${r.id} shape`);
    assert.ok(r.title && r.scene >= 1 && r.scene <= 5, `room ${r.id} has no title or scene`);
    // links are symmetric and point at real rooms
    for (const n of r.links) {
      assert.ok(roomById(n).links.includes(r.id), `link ${r.id}-${n} is one-way`);
    }
  }
  // the map is one connected level from the entry stairs
  const seen = new Set([L.entry]);
  const queue = [L.entry];
  while (queue.length) {
    const id = queue.shift();
    for (const n of roomById(id).links) if (!seen.has(n)) (seen.add(n), queue.push(n));
  }
  assert.equal(seen.size, 10, "the map is not connected from room 1");
  // every scene owns rooms and every room belongs to a scene
  for (const s of L.scenes) {
    assert.ok(s.title && s.objective && s.rooms.length > 0, `scene ${s.id} is incomplete`);
    for (const rid of s.rooms) assert.equal(roomById(rid).scene, s.id, `room ${rid} scene mismatch`);
  }
  assert.deepEqual(L.scenes.flatMap((s) => s.rooms).sort((a, b) => a - b), ids);
  // the walk starts at the entry, uses only links, and meets the scenes in order
  assert.equal(routeIsLinked(), true);
  assert.equal(L.route[0], L.entry);
  const order = [];
  for (const rid of L.route) {
    const sc = roomById(rid).scene;
    if (!order.includes(sc)) order.push(sc);
  }
  assert.deepEqual(order, [1, 2, 3, 4, 5]);
  // the five scenes are the WorldSmith session scenes, with scenes 2 and 4 complete
  assert.ok(L.scenes[1].title.includes("Fighting Bowl") && L.scenes[1].features.length >= 3);
  assert.ok(L.scenes[3].title.includes("Klownlock Gate") && L.scenes[3].features.length >= 3);
});

test("every room carries a 3D board with its scene name and objective", () => {
  for (const room of NEW_LEVEL.rooms) {
    const sign = roomSign(room.id);
    const scene = NEW_LEVEL.scenes.find((s) => s.id === room.scene);
    assert.equal(sign.scene, room.scene);
    assert.equal(sign.title, scene.title, `room ${room.id} board title`);
    assert.equal(sign.objective, scene.objective, `room ${room.id} board objective`);
    assert.ok(sign.title.length > 5 && sign.objective.length > 20);
  }
});

test("every link between rooms is a crossing, never a walk", () => {
  const edges = new Map();
  for (const r of NEW_LEVEL.rooms) {
    for (const n of r.links) {
      const key = [r.id, n].sort((a, b) => a - b).join("-");
      edges.set(key, true);
    }
  }
  assert.equal(NEW_LEVEL.crossings.length, edges.size, "one crossing per map link");
  const kinds = new Set();
  for (const key of edges.keys()) {
    const [a, b] = key.split("-").map(Number);
    const c = crossingFor(a, b);
    assert.equal(c, crossingFor(b, a));
    assert.ok(["plank", "spring", "slide", "chute", "coaster"].includes(c.kind), `bad kind ${c.kind}`);
    assert.ok(c.name && c.note, `crossing ${c.id} needs a name and a note`);
    kinds.add(c.kind);
  }
  for (const kind of ["plank", "spring", "slide", "chute", "coaster"]) {
    assert.ok(kinds.has(kind), `no ${kind} crossing is used`);
  }
  // every room gets a marker kind list and at least one linked crossing
  for (const r of NEW_LEVEL.rooms) {
    assert.ok(r.links.length > 0, `room ${r.id} has no crossing`);
    for (const n of r.links) {
      const k = crossingFor(r.id, n).kind;
      assert.ok(["plank", "spring", "slide", "chute", "coaster"].includes(k));
    }
  }
  // the 3D layout gives every crossing a real gap over the pit
  const rooms = layoutRooms();
  assert.equal(rooms.length, 10);
  for (const c of layoutCrossings(rooms)) {
    assert.ok(c.gap > 1.0, `${c.id} has no pit gap (${c.gap.toFixed(2)} m)`);
    assert.ok(Number.isFinite(c.start.x) && Number.isFinite(c.end.z));
  }
});

test("the WorldSmith session and map outputs are saved, scenes 2 and 4 included", () => {
  const sessionFile = "worldsmith/sessions/riverwatch-big-top-key.md";
  assert.equal(existsSync(sessionFile), true, "the session text is missing");
  const text = readFileSync(sessionFile, "utf8");
  assert.ok(text.includes("Riverwatch Scrapring: Big-Top Key, Small-Time Terror"));
  for (const n of [1, 2, 3, 4, 5]) {
    assert.ok(new RegExp(`^### Scene ${n}:`, "m").test(text), `scene ${n} heading is missing`);
  }
  // the bodies that were missing before are saved too
  assert.ok(text.includes("Under the Grand Top, the crowd wants blood"));
  assert.ok(text.includes("A riddle with teeth"));
  assert.ok(text.includes("Ringmaster Bolo Vane") && text.includes("Klown Heraldo"));
  // the map PNG is a real PNG of the size the level data expects
  const png = readFileSync("worldsmith/maps/riverwatch-scrapring-klown-keep-run.png");
  assert.equal(png.subarray(1, 4).toString("ascii"), "PNG");
  assert.equal(png.readUInt32BE(16), NEW_LEVEL.image.w);
  assert.equal(png.readUInt32BE(20), NEW_LEVEL.image.h);
  assert.equal(existsSync("worldsmith/maps/README.md"), true, "the map notes are missing");
  // the summary is in the level file
  const sum = newLevelSummary();
  assert.equal(sum.format, "riverwatch-new-level/1");
  assert.equal(sum.rooms.length, 10);
  assert.equal(sum.scenes.length, 5);
  assert.equal(sum.route.length, NEW_LEVEL.route.length);
});
