import * as THREE from "three";
import { POLY, GATES, TOWERS, perimeter, closestOnPath, WALL_BASE } from "./mapWall.js";
import {
  CENTRE,
  MUSTER,
  GATE_SPURS,
  AVENUE,
  ZONES,
  RING,
  BUNKERS,
  FENCE,
  BARRIER_LINES,
} from "./yard.js";

const round = (n, places = 2) => {
  const f = 10 ** places;
  return Math.round(n * f) / f;
};

const point = (p) => ({ x: round(p.x), z: round(p.y) });

// every war-kit placement carries a group name; the level file sorts them by it
const KINDS = [
  [/fifty cal$/, "gun"],
  [/flamethrower$/, "flamer"],
  [/truck$/, "truck"],
  [/crane$/, "crane"],
];

function kindOf(name) {
  for (const [re, kind] of KINDS) if (re.test(name)) return kind;
  return null;
}

/**
 * The stronghold as plain data: the circuit, gates and towers in metres, then
 * every gun, flamer, truck and crane found in a built scene. Enough for a game
 * or a map tool to lay the place out again without reading the mesh code.
 */
export function buildLevelData(root, { variant = "base" } = {}) {
  root.updateMatrixWorld(true);

  const objects = [];
  const counts = { gun: 0, flamer: 0, truck: 0, crane: 0 };
  const at = new THREE.Vector3();

  // walk the whole tree: a truck carries its own gun, and both belong in the
  // file. Only groups count (a merged "crane steel" part is not a placement).
  const walk = (parent) => {
    for (const child of parent.children) {
      const kind = child.isGroup ? kindOf(child.name) : null;
      if (kind) {
        child.getWorldPosition(at);
        counts[kind] += 1;
        objects.push({
          kind,
          name: child.name,
          x: round(at.x),
          y: round(at.y),
          z: round(at.z),
          yaw: round(child.rotation.y, 3),
        });
      }
      walk(child);
    }
  };
  walk(root);

  const gates = GATES.map((g) => {
    const { point: onWall, dir, dist } = closestOnPath(POLY, g.at);
    return {
      name: g.name,
      x: round(g.at.x),
      z: round(g.at.y),
      radius: g.radius,
      main: g.main === true,
      onWall: { x: round(onWall.x), z: round(onWall.y), gap: round(dist) },
      facing: { x: round(dir.x, 3), z: round(dir.y, 3) },
    };
  });

  return {
    format: "riverwatch-level/1",
    name: variant === "war" ? "riverwatch-war-party" : "riverwatch-salvage",
    variant,
    units: "metres",
    groundY: WALL_BASE,
    wall: {
      length: round(perimeter(POLY)),
      corners: POLY.map((p) => ({ x: round(p.x), z: round(p.y) })),
    },
    gates,
    // how the inside is laid out, so a map tool can draw the yard's plan too
    yard: {
      centre: point(CENTRE),
      muster: {
        width: round(MUSTER.x1 - MUSTER.x0),
        depth: round(MUSTER.z1 - MUSTER.z0),
        x0: round(MUSTER.x0),
        x1: round(MUSTER.x1),
        z0: round(MUSTER.z0),
        z1: round(MUSTER.z1),
      },
      roads: {
        ring: { near: RING.near, far: RING.far, width: RING.width },
        avenue: {
          gate: AVENUE.gate,
          width: AVENUE.width,
          from: point(AVENUE.from),
          to: point(AVENUE.to),
        },
        spurs: GATE_SPURS.map((s) => ({
          gate: s.gate,
          width: s.width,
          from: point(s.from),
          to: point(s.to),
        })),
      },
      zones: ZONES.map((z) => ({ kind: z.kind, area: z.area })),
      structures: {
        bunkers: BUNKERS.map((b) => ({
          name: b.name,
          kind: b.kind,
          x: round(b.at.x),
          z: round(b.at.y),
          yaw: round(b.yaw, 3),
          width: b.w,
          depth: b.d,
          height: b.h,
        })),
        fence: {
          x0: round(FENCE.x0),
          z0: round(FENCE.z0),
          x1: round(FENCE.x1),
          z1: round(FENCE.z1),
          height: FENCE.height,
          gate: { z: FENCE.gate.z, width: FENCE.gate.width },
        },
        barriers: BARRIER_LINES.map((l) => ({
          name: l.name,
          count: l.count,
          from: point(l.from),
          to: point(l.to),
        })),
      },
    },
    towers: TOWERS.map((t) => ({
      x: round(t.at.x),
      z: round(t.at.y),
      radius: t.radius,
      role: t.role,
    })),
    objects,
    counts,
  };
}
