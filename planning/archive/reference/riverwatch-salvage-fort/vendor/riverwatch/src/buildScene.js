import * as THREE from "three";
import { POLY, GATES, TOWERS, buildRampart, WALL_BASE } from "./mapWall.js";
import { BaleField } from "./carBale.js";
import { buildGround, buildInterior } from "./props.js";
import {
  buildMoat,
  buildBridges,
  buildGatehouses,
  buildCranes,
  buildWatchtowers,
  buildMounds,
  buildWorkshop,
} from "./stronghold.js";
import { buildWarMachines } from "./warMachines.js";
import { buildDressing } from "./dressing.js";
import { makeMaterials } from "./materials.js";
import { Motion } from "./motion.js";
import { buildYardFloor } from "./yard.js";

/**
 * The whole salvage stronghold as one group: moat and banks, the raised pad,
 * the crushed-car rampart with its gates, gate trucks, bridges, cranes,
 * watchtowers and stock. Shared by the live scene and the GLB exporter so both
 * always match.
 *
 * `variant: "war"` keeps the same circuit but garrisons it: a .50 cal on every
 * bastion, armoured gun trucks, flamethrowers across two gates and heavier
 * cranes working the yard.
 */
export function buildSite({ groundSize = 2400, variant = "base" } = {}) {
  const root = new THREE.Group();
  root.name = variant === "war" ? "riverwatch-war-party" : "riverwatch-salvage";

  const mats = makeMaterials();
  const field = new BaleField();
  const motion = new Motion();

  buildGround(root, mats, POLY, { size: groundSize, baseY: WALL_BASE });
  buildYardFloor(root, mats, WALL_BASE);
  buildMoat(root, mats, POLY, WALL_BASE);
  buildBridges(root, mats, GATES, POLY, WALL_BASE);
  buildRampart(root, field, POLY, GATES, TOWERS, mats, { baseY: WALL_BASE });
  buildGatehouses(root, mats, GATES, POLY, WALL_BASE);
  buildMounds(root, field, mats, WALL_BASE);
  buildCranes(root, field, mats, WALL_BASE, motion);
  buildWatchtowers(root, mats, WALL_BASE);
  buildWorkshop(root, mats, WALL_BASE);
  buildInterior(root, field, mats, { baseY: WALL_BASE });
  buildDressing(root, mats, WALL_BASE);

  let war = null;
  if (variant === "war") {
    war = buildWarMachines(root, field, mats, POLY, GATES, TOWERS, WALL_BASE, motion);
  }

  field.build(root, mats);

  return { root, mats, field, war, motion };
}
