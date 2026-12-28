import test from "node:test";
import assert from "node:assert/strict";
import {
  POLY,
  GATES,
  closestOnPath,
  insidePoly,
  distToEdge,
} from "../src/mapWall.js";
import {
  CENTRE,
  MUSTER,
  GATE_SPURS,
  AVENUE,
  ZONES,
  CELLS,
  WATCH_SPOTS,
  CRANE_SPOTS,
  MOUND_SPOTS,
  WORKSHOP,
  BUNKERS,
  FENCE,
  BARRIER_LINES,
  SPARE_FLAMERS,
} from "../src/yard.js";

const distToSegment = (p, a, b) => {
  const ab = b.clone().sub(a);
  const t = Math.max(0, Math.min(1, p.clone().sub(a).dot(ab) / Math.max(ab.lengthSq(), 1e-6)));
  return a.clone().addScaledVector(ab, t).distanceTo(p);
};

test("a ring road runs inside the wall, and every gate has a spur onto it", () => {
  assert.equal(GATE_SPURS.length, 5);
  assert.equal(new Set(GATE_SPURS.map((s) => s.gate)).size, 5);
  for (const spur of GATE_SPURS) {
    const g = GATES.find((q) => q.name === spur.gate);
    const onWall = closestOnPath(POLY, g.at).point;
    assert.ok(spur.from.distanceTo(onWall) < g.radius + 3, `${spur.gate} spur starts off its gate`);
    assert.ok(spur.from.distanceTo(spur.to) > 6, `${spur.gate} spur is too short to read`);
    assert.ok(spur.width >= 5, `${spur.gate} spur is too narrow for a truck`);
    // the spur reaches the ring road, and the whole run stays on the pad
    assert.ok(distToEdge(spur.to, POLY) > 8, `${spur.gate} spur stops short of the ring road`);
    for (let t = 0; t <= 1; t += 0.05) {
      const p = spur.from.clone().lerp(spur.to, t);
      assert.ok(insidePoly(p, POLY), `${spur.gate} spur leaves the yard at t=${t}`);
      if (t > 0.35) assert.ok(distToEdge(p, POLY) > 4, `${spur.gate} spur runs into the wall`);
    }
  }
});

test("the main street runs from the main gate to the muster yard", () => {
  const mainGate = GATES.find((g) => g.main);
  assert.equal(AVENUE.gate, mainGate.name);
  const onWall = closestOnPath(POLY, mainGate.at).point;
  assert.ok(AVENUE.from.distanceTo(onWall) < mainGate.radius + 3, "the street starts off its gate");
  assert.ok(AVENUE.from.distanceTo(AVENUE.to) > 20, "the street is too short to read");
  assert.ok(AVENUE.width >= 6, "the street is too narrow for a truck");
  for (let t = 0; t <= 1; t += 0.05) {
    const p = AVENUE.from.clone().lerp(AVENUE.to, t);
    assert.ok(insidePoly(p, POLY), `the street leaves the yard at t=${t}`);
    assert.ok(distToEdge(p, POLY) > 4, `the street runs into the wall at t=${t}`);
  }
  // it ends on the edge of the muster yard, not in the middle of it
  assert.ok(
    AVENUE.to.x > MUSTER.x0 - 1 &&
      AVENUE.to.x < MUSTER.x1 + 1 &&
      AVENUE.to.y > MUSTER.z0 - 1 &&
      AVENUE.to.y < MUSTER.z1 + 1,
    "the street does not reach the muster yard",
  );
  const inset = Math.min(
    Math.abs(AVENUE.to.x - MUSTER.x0),
    Math.abs(AVENUE.to.x - MUSTER.x1),
    Math.abs(AVENUE.to.y - MUSTER.z0),
    Math.abs(AVENUE.to.y - MUSTER.z1),
  );
  assert.ok(inset < 1.5, "the street runs past the edge of the muster yard");
});

test("the yard is laid out in four quarters, each with a job", () => {
  assert.equal(ZONES.length, 4);
  assert.deepEqual(
    ZONES.map((z) => z.kind).sort(),
    ["bales", "scrap", "stores", "works"],
  );
  for (const kind of ["bales", "stores", "scrap"]) {
    assert.ok(CELLS.filter((c) => c.kind === kind).length > 0, `the ${kind} yard is empty`);
  }
});

test("stock stands on the pad, off the roads and off each other", () => {
  assert.ok(CELLS.length > 15, `only ${CELLS.length} stock cells were set out`);
  for (const cell of CELLS) {
    assert.ok(insidePoly(cell.at, POLY), "a stock cell is outside the wall");
    assert.ok(distToEdge(cell.at, POLY) > 16, "a stock cell crowds the ring road or the wall");
    assert.ok(
      cell.at.x < MUSTER.x0 - 1 ||
        cell.at.x > MUSTER.x1 + 1 ||
        cell.at.y < MUSTER.z0 - 1 ||
        cell.at.y > MUSTER.z1 + 1,
      "a stock cell stands on the muster yard",
    );
    for (const spur of GATE_SPURS) {
      assert.ok(
        distToSegment(cell.at, spur.from, spur.to) > spur.width / 2 + 1,
        `${cell.kind} cell blocks the ${spur.gate} spur`,
      );
    }
    assert.ok(
      distToSegment(cell.at, AVENUE.from, AVENUE.to) > AVENUE.width / 2 + 2,
      `${cell.kind} cell blocks the main street`,
    );
  }
  for (let i = 0; i < CELLS.length; i++) {
    for (let j = i + 1; j < CELLS.length; j++) {
      assert.ok(
        CELLS[i].at.distanceTo(CELLS[j].at) > 5,
        `two ${CELLS[i].kind} cells stand on top of each other`,
      );
    }
  }
});

test("the fence, bunkers and barriers stand clear of the roads and the stock", () => {
  for (const b of BUNKERS) {
    assert.ok(insidePoly(b.at, POLY), `${b.name} is outside the wall`);
    assert.ok(distToEdge(b.at, POLY) > 16, `${b.name} crowds the ring road`);
    assert.ok(
      distToSegment(b.at, AVENUE.from, AVENUE.to) > AVENUE.width / 2 + 3,
      `${b.name} blocks the main street`,
    );
    for (const cell of CELLS) {
      assert.ok(
        b.at.distanceTo(cell.at) > Math.hypot(b.w / 2, b.d / 2) + 3,
        `${b.name} crowds a stock cell`,
      );
    }
  }

  for (const [x, z] of [
    [FENCE.x0, FENCE.z0],
    [FENCE.x0, FENCE.z1],
    [FENCE.x1, FENCE.z0],
    [FENCE.x1, FENCE.z1],
  ]) {
    const p = AVENUE.from.clone().set(x, z);
    assert.ok(insidePoly(p, POLY), "the fuel compound is outside the wall");
    assert.ok(distToEdge(p, POLY) > 16, "the fuel compound crowds the ring road");
  }
  for (const f of SPARE_FLAMERS) {
    assert.ok(
      f.x > FENCE.x0 && f.x < FENCE.x1 && f.y > FENCE.z0 && f.y < FENCE.z1,
      "a spare flamethrower stands outside the compound",
    );
  }
  for (const cell of CELLS) {
    const dx = Math.max(FENCE.x0 - cell.at.x, 0, cell.at.x - FENCE.x1);
    const dz = Math.max(FENCE.z0 - cell.at.y, 0, cell.at.y - FENCE.z1);
    assert.ok(Math.hypot(dx, dz) > 3, `${cell.kind} cell crowds the fuel compound`);
  }

  for (const line of BARRIER_LINES) {
    const mid = line.from.clone().add(line.to).multiplyScalar(0.5);
    assert.ok(insidePoly(mid, POLY), `${line.name} barriers are outside the wall`);
    const gap = distToSegment(mid, AVENUE.from, AVENUE.to);
    assert.ok(gap > AVENUE.width / 2, `${line.name} barriers stand in the road`);
    assert.ok(gap < AVENUE.width / 2 + 3, `${line.name} barriers stand too far off the road`);

    const run = line.to.clone().sub(line.from);
    for (let i = 0; i < line.count; i++) {
      const block = line.from.clone().addScaledVector(run, (i + 0.5) / line.count);
      assert.ok(insidePoly(block, POLY), `${line.name} block ${i} is outside the wall`);
      for (const cell of CELLS) {
        assert.ok(block.distanceTo(cell.at) > 3, `${line.name} block ${i} crowds a stock cell`);
      }
    }
    // the line has to reach the muster yard, not stop in open ground
    const mx = Math.max(MUSTER.x0 - line.to.x, 0, line.to.x - MUSTER.x1);
    const mz = Math.max(MUSTER.z0 - line.to.y, 0, line.to.y - MUSTER.z1);
    assert.ok(Math.hypot(mx, mz) < 4, `${line.name} stops short of the muster yard`);
  }
});

test("the works, cranes and watchtowers stand in the yard", () => {
  for (const spot of [...CRANE_SPOTS.map((c) => c.at), ...MOUND_SPOTS, WORKSHOP.at]) {
    assert.ok(insidePoly(spot, POLY), "a yard fixture is outside the wall");
    assert.ok(distToEdge(spot, POLY) > 8, "a yard fixture is too close to the wall");
  }
  for (const spot of WATCH_SPOTS) {
    const g = GATES.find((q) => q.name === spot.gate);
    assert.ok(insidePoly(spot.at, POLY), `${spot.gate} watchtower is outside the wall`);
    assert.ok(spot.at.distanceTo(g.at) < 22, `${spot.gate} watchtower is not by its gate`);
  }
  assert.ok(CENTRE.distanceTo(WORKSHOP.at) > 20, "the shed sits on the muster yard");
});
