import * as THREE from "three";
import { seeded } from "./textures.js";
import { BALE_H } from "./carBale.js";
import { closestOnPath, outwardNormal, pathAt, perimeter } from "./mapWall.js";
import { LAAGER, SPARE_FLAMERS, WAR_CRANE_SPOTS } from "./yard.js";
import { box, tube, strut, addMerged } from "./parts.js";
import { truckParts, addCrane } from "./stronghold.js";

const COURSE = BALE_H * 0.94;

/* -------------------------------------------------------------- .50 cal MG */

// Built around the trunnion, pointing down +x, so the whole gun can be
// elevated by rotating the body group about z.
function fiftyParts() {
  const steel = [];
  const dark = [];
  const paint = [];

  // receiver, top cover and feed tray
  dark.push(box(0.94, 0.26, 0.24, 0.44, 0, 0));
  dark.push(box(0.36, 0.11, 0.3, 0.34, 0.17, 0));
  dark.push(box(0.22, 0.16, 0.3, 0.82, 0.12, 0));
  // barrel jacket, cooling rings, muzzle
  steel.push(tube(0.082, 0.082, 0.9, 12, 1.28, 0, 0, 0, 0, Math.PI / 2));
  for (let i = 0; i < 5; i++) {
    steel.push(tube(0.104, 0.104, 0.045, 12, 1.02 + i * 0.15, 0, 0, 0, 0, Math.PI / 2));
  }
  steel.push(tube(0.07, 0.07, 0.24, 10, 1.85, 0, 0, 0, 0, Math.PI / 2));
  steel.push(tube(0.11, 0.11, 0.1, 10, 1.96, 0, 0, 0, 0, Math.PI / 2));
  // cradle arms
  for (const sz of [-0.2, 0.2]) steel.push(box(0.34, 0.3, 0.07, 0.1, -0.05, sz));
  // ammo can and its belt
  paint.push(box(0.42, 0.3, 0.24, 0.26, 0.2, -0.32));
  dark.push(box(0.26, 0.04, 0.045, 0.3, 0.13, -0.16));
  // spade grips and the trigger bar
  for (const sz of [-0.12, 0.12]) {
    dark.push(box(0.18, 0.045, 0.045, -0.14, 0, sz));
    dark.push(box(0.045, 0.14, 0.045, -0.22, 0.06, sz));
  }
  // gun shield, notched round the jacket
  steel.push(box(0.055, 0.6, 0.82, 0.02, 0.08, 0));
  return { steel, dark, paint };
}

function fiftyPedestal() {
  const steel = [];
  const paint = [];
  steel.push(tube(0.5, 0.58, 0.1, 16, 0, 0.05, 0));
  steel.push(tube(0.13, 0.15, 1.06, 12, 0, 0.6, 0));
  steel.push(tube(0.24, 0.24, 0.14, 12, 0, 1.12, 0));
  // traverse wheel and a brace back down to the plate
  paint.push(tube(0.2, 0.2, 0.05, 12, -0.28, 0.98, 0, 0, Math.PI / 2));
  steel.push(strut(new THREE.Vector3(-0.24, 0.95, 0), new THREE.Vector3(-0.5, 0.12, 0), 0.06, 0.06));
  return { steel, paint };
}

/** A .50 cal on its pedestal, pintle at the group origin. */
function mountFifty(parent, mats, { pitch = 0.1, tint = 0x474f39, scale = 1 } = {}) {
  const post = new THREE.Group();
  const ped = fiftyPedestal();
  addMerged(post, ped.steel, mats.steel, "fifty pedestal");
  const armour = mats.paint.clone();
  armour.color.setHex(tint);
  addMerged(post, ped.paint, armour, "fifty traverse wheel");

  const body = new THREE.Group();
  body.position.y = 1.18;
  body.rotation.z = pitch;
  const gun = fiftyParts();
  addMerged(body, gun.steel, mats.steel, "fifty steel");
  addMerged(body, gun.dark, mats.trim, "fifty receiver");
  addMerged(body, gun.paint, armour, "fifty ammo");
  post.add(body);

  post.scale.setScalar(scale);
  parent.add(post);
  return post;
}

/* ------------------------------------------------------------ box trucks */

const TRUCK_TINTS = ["#6d4a35", "#464f52", "#5f5a46", "#52393a", "#39443f", "#5c4a38", "#4a3f4a"];

/**
 * A box truck in local space with its wheels on y = 0, +x forward. `armour`
 * throws scrap plate over the cab and box, `gun` bolts a .50 cal to the roof.
 */
function addBoxTruck(parent, mats, { tint, armour = true, gun = true, rnd = seeded(4242) } = {}) {
  const grp = new THREE.Group();
  const { paint, dark, rubber } = truckParts();
  const mat = mats.paint.clone();
  mat.color.set(tint || TRUCK_TINTS[Math.floor(rnd() * TRUCK_TINTS.length)]);
  addMerged(grp, paint, mat, "truck body");
  addMerged(grp, dark, mats.trim, "truck glass");
  addMerged(grp, rubber, mats.tire, "truck wheels");

  if (armour) {
    const plate = [
      box(0.09, 0.72, 2.3, 3.6, 2.15, 0), // windscreen plate, tipped back
      box(5.3, 0.09, 0.14, -0.95, 2.55, 1.28), // box sides skirt
      box(5.3, 0.09, 0.14, -0.95, 2.55, -1.28),
      box(0.1, 1.0, 2.4, -3.55, 2.9, 0), // rear door plate
      box(0.9, 0.5, 2.2, 4.0, 0.55, 0), // dozer blade on the nose
    ];
    addMerged(grp, plate, mats.scrap, "truck armour");
    const spikes = [];
    for (let i = -2; i <= 2; i++) {
      spikes.push(box(0.5, 0.07, 0.07, 4.6, 0.8, i * 0.42, 0, 0, 0.35));
    }
    addMerged(grp, spikes, mats.steel, "truck spikes");
  }
  if (gun) {
    const mount = new THREE.Group();
    mount.name = "roof fifty cal";
    mount.position.set(-0.95, 3.92, 0);
    mountFifty(mount, mats, { pitch: 0.06, tint: 0x3f4636 });
    grp.add(mount);
  }
  parent.add(grp);
  return grp;
}

export function buildWarTrucks(scene, mats, poly, gates, baseY) {
  const rnd = seeded(7723);
  const total = perimeter(poly);
  let trucks = 0;
  let guns = 0;

  // the motor pool: two rows of two trucks nose to nose on the works apron,
  // facing the muster yard, so the motor pool reads as a park and not a jam
  const pool = LAAGER;
  const tan = new THREE.Vector2(Math.cos(pool.yaw), -Math.sin(pool.yaw));
  const rad = new THREE.Vector2(tan.y, -tan.x);
  for (let i = 0; i < 4; i++) {
    const row = i < 2 ? -1 : 1; // first pair nose in, second pair nose out
    const side = (i % 2) - 0.5;
    const grp = new THREE.Group();
    const at = pool.at.clone().addScaledVector(rad, row * 4.0).addScaledVector(tan, side * 5.6);
    grp.position.set(at.x, baseY, at.y);
    grp.rotation.y = pool.yaw + (row > 0 ? Math.PI : 0) + (rnd() - 0.5) * 0.05;
    grp.name = "gun truck";
    addBoxTruck(grp, mats, { rnd });
    scene.add(grp);
    trucks += 1;
    guns += 1;
  }

  // trucks guarding the two approach roads, nose out over the bridge
  for (const name of ["North Gate", "The Old Bridge", "South Gate"]) {
    const g = gates.find((q) => q.name === name);
    if (!g) continue;
    const { point: p, dir } = closestOnPath(poly, g.at);
    const out = outwardNormal(p, dir);
    const grp = new THREE.Group();
    const at = p.clone().addScaledVector(out, -3.4).addScaledVector(dir, (g.radius + 1.4) * 0.8);
    grp.position.set(at.x, baseY, at.y);
    grp.rotation.y = Math.atan2(-out.y, out.x);
    grp.name = `${name} gun truck`;
    addBoxTruck(grp, mats, { rnd, gun: true });
    scene.add(grp);
    trucks += 1;
    guns += 1;
  }

  // dead trucks: one tipped on its side out past the moat, one bogged down
  const wreckSpots = [total * 0.62, total * 0.14, total * 0.86];
  wreckSpots.forEach((s, k) => {
    const { p, dir } = pathAt(poly, s);
    const out = outwardNormal(p, dir);
    const at = p.clone().addScaledVector(out, 12.5 + rnd() * 5);
    const outer = new THREE.Group();
    outer.position.set(at.x, k === 1 ? 0 : baseY, at.y);
    outer.rotation.y = Math.atan2(-out.y, out.x) + (rnd() - 0.5) * 0.9;
    outer.name = "wrecked box truck";
    const inner = addBoxTruck(outer, mats, { rnd, gun: k === 0 });
    if (k === 0) {
      inner.rotation.x = Math.PI / 2;
      inner.position.y = 1.3;
    } else if (k === 2) {
      inner.rotation.x = -0.16;
      inner.position.y = -0.28;
    }
    scene.add(outer);
    trucks += 1;
    if (k === 0) guns += 1;
  });

  return { trucks, guns };
}

/* ---------------------------------------------------------- flamethrowers */

/** A cone with the outline chewed into tongues, used for the flame jets. */
function flameCone(radius, height, seg = 18) {
  const g = new THREE.ConeGeometry(radius, height, seg, 7, true);
  const pos = g.attributes.position;
  for (let i = 0; i < pos.count; i++) {
    const x = pos.getX(i);
    const y = pos.getY(i);
    const z = pos.getZ(i);
    const t = (y + height / 2) / height; // 0 at the nozzle, 1 at the tip
    const a = Math.atan2(z, x);
    const wob = 1 + 0.34 * Math.sin(a * 3 + t * 8) * (1 - t) + 0.12 * Math.sin(a * 6 - t * 15);
    pos.setXYZ(i, x * wob, y, z * wob);
  }
  pos.needsUpdate = true;
  g.computeVertexNormals();
  g.rotateZ(-Math.PI / 2);
  return g;
}

function flamerParts() {
  const steel = [];
  const paint = [];
  const rubber = [];

  // trailer frame with a drawbar and a pair of wheels amidships
  steel.push(box(4.7, 0.26, 2.0, 0, 0.9, 0));
  steel.push(box(1.5, 0.17, 0.17, 2.9, 0.82, 0));
  steel.push(box(0.34, 0.5, 0.9, 3.55, 0.72, 0));
  for (const sz of [-1, 1]) {
    rubber.push(tube(0.58, 0.58, 0.42, 14, 0.55, 0.6, sz * 1.0, 0, 0, Math.PI / 2));
    steel.push(box(0.9, 0.14, 0.1, 0.55, 0.55, sz * 0.86));
  }
  // fuel and pressurant tanks, lying along the trailer
  for (const sz of [-0.54, 0.54]) {
    steel.push(tube(0.43, 0.43, 3.0, 16, -0.6, 1.62, sz, 0, 0, Math.PI / 2));
    steel.push(tube(0.46, 0.46, 0.08, 16, 0.9, 1.62, sz, 0, 0, Math.PI / 2));
  }
  steel.push(box(3.2, 0.1, 0.12, -0.6, 2.08, 0)); // tank straps
  paint.push(box(0.95, 0.95, 1.85, -2.15, 1.45, 0)); // pump and control box
  paint.push(box(0.5, 0.5, 0.5, -1.35, 2.0, 0.55)); // accumulator
  // hose reel looping back to the lance
  paint.push(tube(0.42, 0.42, 0.34, 14, -1.1, 1.3, -0.92, 0, 0, Math.PI / 2));

  // pintle and lance at the front of the trailer, pointing +x
  steel.push(tube(0.13, 0.18, 1.1, 10, 1.75, 1.35, 0.5));
  steel.push(strut(new THREE.Vector3(1.75, 1.5, 0.5), new THREE.Vector3(2.35, 1.6, 0.5), 0.13, 0.13));
  steel.push(tube(0.1, 0.13, 2.3, 12, 2.9, 1.75, 0.5, 0, 0, Math.PI / 2));
  paint.push(tube(0.16, 0.16, 0.2, 12, 4.05, 1.75, 0.5, 0, 0, Math.PI / 2));
  for (let i = 0; i < 3; i++) {
    steel.push(tube(0.15, 0.15, 0.05, 10, 2.3 + i * 0.55, 1.75, 0.5, 0, 0, Math.PI / 2));
  }
  return { steel, paint, rubber };
}

/**
 * A flamethrower trailer. `firing` sends a tapered jet off the lance with a
 * hotter core, so a couple across the gates read as lit even in a still.
 */
function addFlamer(parent, mats, { firing = false, id = "flame-jet-0" } = {}) {
  const grp = new THREE.Group();
  const { steel, paint, rubber } = flamerParts();
  addMerged(grp, steel, mats.steel, "flamer steel");
  const body = mats.paint.clone();
  body.color.setHex(0x5a3b2c);
  addMerged(grp, paint, body, "flamer machinery");
  addMerged(grp, rubber, mats.tire, "flamer wheels");

  const nozzle = new THREE.Vector3(4.2, 1.78, 0.5);
  const pilot = new THREE.Mesh(new THREE.ConeGeometry(0.1, 0.42, 10), mats.flame);
  pilot.geometry.rotateZ(-Math.PI / 2);
  pilot.position.copy(nozzle).add(new THREE.Vector3(0.24, 0.02, 0));

  if (!firing) {
    grp.add(pilot);
    parent.add(grp);
    return { group: grp, jet: null };
  }

  // every flame mesh sits in one group pinned at the nozzle, so scaling the
  // group stretches the plume from the lance and never moves its mouth
  const jet = new THREE.Group();
  jet.name = id;
  jet.position.copy(nozzle);
  grp.add(jet);

  pilot.position.set(0.24, 0.02, 0);
  jet.add(pilot);

  const plume = new THREE.Mesh(flameCone(0.62, 5.6), mats.flame);
  plume.position.set(2.7, 0.62, 0);
  plume.rotation.z = -0.17; // thrown slightly upwards as it leaves the lance
  jet.add(plume);
  // two offshoots give the plume some body instead of one clean triangle
  for (const [yaw, lift, len] of [[0.2, 0.1, 3.4], [-0.22, -0.06, 2.9]]) {
    const lick = new THREE.Mesh(flameCone(0.3, len, 10), mats.flame);
    lick.position.set(1.7, 0.4 + lift, 0);
    lick.rotation.set(-0.17, yaw, 0, "YZX");
    jet.add(lick);
  }
  const core = new THREE.Mesh(flameCone(0.22, 2.4, 12), mats.flameHot);
  core.position.set(1.2, 0.28, 0);
  core.rotation.z = -0.17;
  jet.add(core);
  // hot blob right at the nozzle, so the lance reads as lit from up close
  const mouth = new THREE.Mesh(new THREE.SphereGeometry(0.3, 10, 8), mats.flameHot);
  mouth.position.set(0.24, 0.03, 0);
  jet.add(mouth);

  parent.add(grp);
  return { group: grp, jet };
}

export function buildFlamers(scene, mats, poly, gates, baseY, motion) {
  const rnd = seeded(3319);
  let flamers = 0;

  // two firing across the approach roads, parked inside the gate openings
  for (const name of ["North Gate", "The Old Bridge"]) {
    const g = gates.find((q) => q.name === name);
    if (!g) continue;
    const { point: p, dir } = closestOnPath(poly, g.at);
    const out = outwardNormal(p, dir);
    // park the rig on the approach road beyond the moat, beside the bridge, so
    // the jet crosses the gate front instead of being lost in the gateway
    const at = p.clone().addScaledVector(out, 10.2).addScaledVector(dir, g.radius + 4.2);
    const grp = new THREE.Group();
    grp.position.set(at.x, 0, at.y);
    // throw the jet obliquely across the approach rather than straight out, so
    // the flame reads as a length from anywhere on the wall
    grp.rotation.y = Math.atan2(-out.y, out.x) + 0.75;
    grp.name = `${name} flamethrower`;
    const rig = addFlamer(grp, mats, { firing: true, id: `flame-jet-${flamers}` });
    motion?.addJet(rig.jet, flamers * 1.7);
    scene.add(grp);
    flamers += 1;

    // fuel drums and a crate stack beside the rig
    const kit = [];
    for (let i = 0; i < 3; i++) {
      kit.push(tube(0.3, 0.3, 0.9, 12, -1.6 - i * 0.66, 0.45, 1.9));
    }
    kit.push(box(0.9, 0.6, 0.7, 0.4, 0.3, 2.0));
    addMerged(grp, kit, mats.scrap, "fuel dump");
  }

  // two more under tarps in the stores, ready to be hitched up
  for (const at of SPARE_FLAMERS) {
    const grp = new THREE.Group();
    grp.position.set(at.x, baseY, at.y);
    grp.rotation.y = Math.atan2(-(0 - at.y), 0 - at.x) + 0.35;
    grp.name = "spare flamethrower";
    addFlamer(grp, mats, { firing: false });
    scene.add(grp);
    flamers += 1;
  }
  return flamers;
}

/* -------------------------------------------------------- cranes at work */

export function buildWarCranes(scene, field, mats, poly, baseY, motion) {
  const rnd = seeded(6067);
  let cranes = 0;
  WAR_CRANE_SPOTS.forEach((spot, i) => {
    const grp = new THREE.Group();
    grp.position.set(spot.at.x, baseY, spot.at.y);
    grp.rotation.y = spot.yaw + (rnd() - 0.5) * 0.05;
    grp.name = "work crane";

    const rig = addCrane(grp, mats, {
      id: spot.id,
      load: i === 1 ? "ball" : "crate",
      lift: rnd(),
    });
    scene.add(grp);
    cranes += 1;
    motion?.addCrane(rig, 0.7 + i * 1.9);
  });
  return cranes;
}

/* -------------------------------------------------------------- the works */

/**
 * The war-party kit for the same circuit: a .50 cal on every bastion, gun
 * trucks on the approaches, flamethrowers firing across two gates and heavy
 * cranes working the yard.
 */
export function buildWarMachines(scene, field, mats, poly, gates, towers, baseY, motion) {
  const rnd = seeded(5150);
  const stats = { guns: 0, flamers: 0, trucks: 0, cranes: 0 };

  // put the guns on the outward lip of each crown, where they silhouette on the
  // parapet instead of disappearing among the bales dropped on top
  const centre = poly.reduce((acc, p) => acc.add(p), new THREE.Vector2()).multiplyScalar(1 / poly.length);
  for (const t of towers) {
    const rings = t.radius > 4 ? 7 : 6;
    const crown = baseY + rings * COURSE + 0.05;
    const lip = t.at.clone().sub(centre).normalize();
    const mount = new THREE.Group();
    mount.position.set(
      t.at.x + lip.x * t.radius * 0.62,
      crown,
      t.at.y + lip.y * t.radius * 0.62,
    );
    mount.rotation.y = Math.atan2(-lip.y, lip.x) + Math.PI + (rnd() - 0.5) * 0.5;
    mount.name = "bastion fifty cal";
    mountFifty(mount, mats, { pitch: 0.12 + rnd() * 0.2, scale: 1.25 });
    scene.add(mount);
    stats.guns += 1;
  }

  const trucks = buildWarTrucks(scene, mats, poly, gates, baseY);
  stats.trucks = trucks.trucks;
  stats.guns += trucks.guns;
  stats.flamers = buildFlamers(scene, mats, poly, gates, baseY, motion);
  stats.cranes = buildWarCranes(scene, field, mats, poly, baseY, motion);
  return stats;
}
