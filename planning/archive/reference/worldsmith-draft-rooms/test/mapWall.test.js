import test from "node:test";
import assert from "node:assert/strict";
import {
  POLY,
  GATES,
  TOWERS,
  WALL_BASE,
  perimeter,
  closestOnPath,
  distToEdge,
  insidePoly,
  offsetPoly,
} from "../src/mapWall.js";

const centre = POLY.reduce((a, p) => a.add(p), POLY[0].clone().multiplyScalar(0)).multiplyScalar(1 / POLY.length);

test("the circuit is a closed ring with no doubled corners", () => {
  assert.ok(POLY.length >= 40, `expected a traced circuit, got ${POLY.length} corners`);
  for (let i = 0; i < POLY.length; i++) {
    const a = POLY[i];
    const b = POLY[(i + 1) % POLY.length];
    assert.ok(a.distanceTo(b) > 0.2, `corners ${i} and ${i + 1} are on top of each other`);
  }
});

test("the wall runs about 410 m", () => {
  const length = perimeter(POLY);
  assert.ok(length > 380 && length < 440, `perimeter was ${length.toFixed(1)} m`);
});

test("five gates, each named once and each sitting on the wall", () => {
  assert.equal(GATES.length, 5);
  const names = new Set(GATES.map((g) => g.name));
  assert.equal(names.size, GATES.length, "gate names repeat");
  for (const g of GATES) {
    const gap = closestOnPath(POLY, g.at).dist;
    assert.ok(gap < 3, `${g.name} sits ${gap.toFixed(2)} m off the wall`);
    assert.ok(distToEdge(g.at, POLY) < 3, `${g.name} is not on a wall edge`);
    assert.ok(g.radius > 0, `${g.name} has no opening radius`);
  }
});

test("the north gate is the main one", () => {
  assert.equal(GATES.filter((g) => g.main).length, 1);
  assert.equal(GATES.find((g) => g.main).name, "North Gate");
});

test("every tower stands on the circuit", () => {
  assert.equal(TOWERS.length, 9);
  for (const t of TOWERS) {
    const gap = distToEdge(t.at, POLY);
    assert.ok(gap < 4, `tower at ${t.at.x.toFixed(1)},${t.at.y.toFixed(1)} is ${gap.toFixed(2)} m off the wall`);
    assert.ok(t.radius >= 3, "tower radius is too small to read as a bastion");
  }
});

test("the moat offset lies outside the wall", () => {
  assert.ok(insidePoly(centre, POLY), "the yard centre is not inside the circuit");
  for (const d of [1.4, 6.4, 9.8]) {
    const ring = offsetPoly(POLY, d);
    assert.equal(ring.length, POLY.length);
    for (const p of ring) {
      assert.equal(insidePoly(p, POLY), false, `offset ring at ${d} m fell inside the wall`);
      assert.ok(distToEdge(p, POLY) >= d * 0.7, `offset ring at ${d} m closed in on the wall`);
    }
  }
});

test("the yard sits on a raised pad", () => {
  assert.ok(WALL_BASE > 0 && WALL_BASE < 3, `wall base was ${WALL_BASE} m`);
});
