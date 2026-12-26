import * as THREE from "three";
import { POLY, GATES, TOWERS, perimeter, closestOnPath, WALL_BASE } from "./mapWall.js";
import { planSummary } from "./plan.js";
import { newLevelSummary } from "./newLevel.js";

const round = (n, places = 2) => {
  const f = 10 ** places;
  return Math.round(n * f) / f;
};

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
  // file. Only groups count (a merged "crane steel" part is not a placement),
  // and a group is skipped when an ancestor already carries its name.
  const walk = (parent, matchedName) => {
    for (const child of parent.children) {
      const kind = child.isGroup ? kindOf(child.name) : null;
      if (kind && child.name !== matchedName) {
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
        walk(child, child.name);
      } else {
        walk(child, matchedName);
      }
    }
  };
  walk(root, null);

  const gates = GATES.map((g) => {
    const { point, dir, dist } = closestOnPath(POLY, g.at);
    return {
      name: g.name,
      x: round(g.at.x),
      z: round(g.at.y),
      radius: g.radius,
      main: g.main === true,
      onWall: { x: round(point.x), z: round(point.y), gap: round(dist) },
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
    towers: TOWERS.map((t) => ({ x: round(t.at.x), z: round(t.at.y), radius: t.radius })),
    // the settlement inside the walls: the bowl, its six territories and the
    // doors where each one meets the crooked midway
    settlement: planSummary(),
    // the new draft level from WorldSmith: the session scenes and the 10-room map
    draftLevel: newLevelSummary(),
    objects,
    counts,
  };
}
