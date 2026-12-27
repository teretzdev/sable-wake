import * as THREE from "three";
import { POLY, GATES, TOWERS, buildRampart, WALL_BASE } from "./mapWall.js";
import { BaleField } from "./carBale.js";
import { buildGround } from "./props.js";
import { buildSettlement } from "./settlement.js";
import { buildMoat, buildBridges, buildGatehouses, buildCranes, buildWatchtowers, buildMounds } from "./stronghold.js";
import { buildWarMachines } from "./warMachines.js";
import { makeMaterials } from "./materials.js";
import { Motion } from "./motion.js";
import { buildVisitors } from "./visitors.js";
import { buildExpansion } from "./expansion.js";

/**
 * The whole salvage stronghold as one group: moat and banks, the raised pad,
 * the crushed-car rampart with its gates, gate trucks, bridges, cranes and
 * watchtowers, then the settlement inside — the fighting bowl, six territories
 * and the crooked midway that joins them. Shared by the live scene and the GLB
 * exporter so both always match.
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
  motion.addChase(mats.chase);

  buildGround(root, mats, POLY, { size: groundSize, baseY: WALL_BASE });
  buildMoat(root, mats, POLY, WALL_BASE);
  buildBridges(root, mats, GATES, POLY, WALL_BASE);
  buildRampart(root, field, POLY, GATES, TOWERS, mats, { baseY: WALL_BASE });
  buildGatehouses(root, mats, GATES, POLY, WALL_BASE);
  buildMounds(root, field, mats, POLY, WALL_BASE);
  buildCranes(root, field, mats, POLY, WALL_BASE, motion);
  buildWatchtowers(root, mats, POLY, WALL_BASE);
  const settlement = buildSettlement(root, mats, { field, motion, baseY: WALL_BASE });
  const visitors = buildVisitors(root, mats, { baseY: WALL_BASE, motion });
  // added on top of the finished park: the Klown Keep, its pits, the big-top
  // key and two outer coasters. Nothing already built is moved or replaced.
  const expansion = buildExpansion(root, mats, { baseY: WALL_BASE, motion });

  let war = null;
  if (variant === "war") {
    war = buildWarMachines(root, field, mats, POLY, GATES, TOWERS, WALL_BASE, motion);
  }

  field.build(root, mats);

  // neon, bulbs, mirror glass and UV board throw no shadow worth drawing, and
  // the yard is full of them: cut those meshes out of the shadow pass
  const noShadow = new Set([
    mats.lamp,
    mats.neonPink,
    mats.neonCyan,
    mats.blacklight,
    mats.mirror,
    mats.water,
    mats.flame,
    mats.flameHot,
    mats.uvFace,
    mats.uvSpook,
    mats.uvPink,
    mats.uvCyan,
    mats.uvLime,
    mats.uvViolet,
    mats.uvOrange,
    mats.uvBone,
    mats.uvDark,
    mats.klownBoard,
    mats.cocoon,
    mats.signCarnival,
    mats.signFunhouse,
    mats.signFreaks,
    mats.signHatchet,
    mats.uvLamp,
    mats.uvGlow,
  ]);
  root.traverse((o) => {
    if (o.isMesh && noShadow.has(o.material)) o.castShadow = false;
  });

  return { root, mats, field, war, motion, settlement, visitors, expansion };
}
