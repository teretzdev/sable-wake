import * as THREE from "three";
import { box, strut, addMerged } from "./parts.js";
import { BIG_RIDES, HELTER_ROUTE, RING, PORTAL_SHUTS } from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The three big rides, stood out past the midway where the crowd on the walkway
 * can see them over the plots: a wheel of scrap rims, a helter-skelter with a
 * spiral chute, and a wall of death, the barrel the bikes ride round.
 *
 * All three are painted in the carnival's neon and blacklight: striped board with
 * rings of neon tube, worn canvas with murals, and a blacklit sign with each
 * name on it. The paint is unlit, so it reads after dark; the board and steel
 * take the sun and cast the shadows.
 */
export function buildBigRides(root, mats, { baseY = 0, motion } = {}) {
  const grp = new THREE.Group();
  grp.position.y = baseY;
  grp.name = "big rides";
  root.add(grp);

  let store = new Map();
  const put = (mat, geo) => {
    if (!store.has(mat)) store.set(mat, []);
    store.get(mat).push(geo);
  };
  const flush = (label) => {
    for (const [mat, geoms] of store) addMerged(grp, geoms, mat, `${label} ${mat.name || "part"}`);
    store = new Map();
  };

  /** Yaw that turns a part built facing +x towards the bowl. */
  const toBowl = (x, z) => -Math.atan2(RING.z - z, RING.x - x);

  /* ------------------------------------------------------------ the big wheel */

  function bigWheel(site) {
    const m = new THREE.Matrix4().makeRotationY(site.yaw).setPosition(site.x, 0, site.z);
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const hubY = 7.4;
    const radius = 6.2;

    // two A-frames of scaffold, and the axle between them
    for (const sd of [-1, 1]) {
      for (const leg of [-1, 1]) {
        add(mats.steel, strut(V(leg * 2.2, 0, sd * 2.4), V(0, hubY, sd * 0.5), 0.22, 0.22));
      }
      add(mats.steel, box(4.6, 0.16, 0.16, 0, 2.4, sd * 1.7));
      add(mats.steel, box(3.4, 0.16, 0.16, 0, 4.9, sd * 1.35));
      add(mats.steel, box(0.5, 0.5, 0.5, 0, hubY, sd * 0.5));
    }
    const axle = new THREE.CylinderGeometry(0.22, 0.22, 5.2, 8);
    axle.rotateX(Math.PI / 2);
    axle.translate(0, hubY, 0);
    add(mats.steel, axle);
    add(mats.drum, box(0.9, 0.9, 1.0, 0, hubY, 0));

    // the wheel turns on its axle: a group at the hub, in the frame of the ride.
    // The spokes, rims, neon and a string of rim bulbs turn with it; each scrap
    // car rides upright on its own counter-spinning hanger.
    const mount = new THREE.Group();
    mount.name = "big-wheel-mount";
    mount.position.set(site.x, 0, site.z);
    mount.rotation.y = site.yaw;
    grp.add(mount);
    const spinWheel = new THREE.Group();
    spinWheel.name = "big-wheel";
    spinWheel.position.set(0, hubY, 0);
    mount.add(spinWheel);

    let spinStore = new Map();
    const wput = (mat, geo) => {
      if (!spinStore.has(mat)) spinStore.set(mat, []);
      spinStore.get(mat).push(geo);
    };

    // 14 heavy spokes out to a bright rim, with zigzag braces between the
    // spokes so it reads as a real wheel of steel
    const spokes = 14;
    const pt = (a, rr, z = 0) => V(Math.cos(a) * rr, Math.sin(a) * rr, z);
    for (const z of [-0.55, 0.55]) {
      for (let i = 0; i < spokes; i++) {
        const a = (i / spokes) * TAU;
        const b = ((i + 1) / spokes) * TAU;
        wput(mats.steel, strut(pt(a, 0.3, z), pt(a, radius, z), 0.18, 0.18));
        wput(mats.steel, strut(pt(a, radius * 0.55, z), pt(b, radius * 0.55, z), 0.12, 0.12));
        wput(mats.steel, strut(pt(a, radius * 0.55, z), pt(b, radius, z), 0.09, 0.09));
        wput(mats.steel, strut(pt(a, radius, z), pt(b, radius * 0.55, z), 0.09, 0.09));
      }
      const rim = new THREE.TorusGeometry(radius, 0.2, 5, 44);
      rim.translate(0, 0, z);
      wput(mats.steel, rim);
    }
    // a bulb on every other spoke head, chasing round the rim as it turns
    for (let i = 0; i < spokes; i++) {
      const a = ((i + 0.5) / spokes) * TAU;
      const bulb = new THREE.SphereGeometry(0.14, 6, 5);
      bulb.translate(Math.cos(a) * (radius + 0.12), Math.sin(a) * (radius + 0.12), 0);
      wput(i % 2 ? mats.uvLamp : mats.lamp, bulb);
    }
    // two rings of neon round the rim, a third on the inner ring
    for (const z of [-0.62, 0.62]) {
      const ring = new THREE.TorusGeometry(radius + 0.06, 0.13, 4, 40);
      ring.translate(0, 0, z);
      wput(z < 0 ? mats.uvPink : mats.uvCyan, ring);
    }
    for (const z of [-0.65, 0.65]) {
      const inner = new THREE.TorusGeometry(radius * 0.55, 0.09, 4, 30);
      inner.translate(0, 0, z);
      wput(mats.uvLime, inner);
    }
    for (const [mat, geoms] of spinStore) addMerged(spinWheel, geoms, mat, `big wheel ${mat.name || "part"}`);
    spinStore = new Map();

    // a gondola on every other spoke: a little scrap car on a steady hanger.
    // Each car hangs in its own group at the rim end of its spoke, so it stays
    // upright while the wheel goes round under it.
    const carPaints = [0x8a3a2a, 0x46564a, 0x6a5434, 0x3e4a5c, 0x6a2f3a].map((hex) => {
      const m = mats.paint.clone();
      m.color.setHex(hex);
      m.name = "car";
      return m;
    });
    const cars = [];
    for (let i = 0; i < spokes; i += 2) {
      const a = (i / spokes) * TAU;
      const car = new THREE.Group();
      car.position.set(Math.cos(a) * radius, Math.sin(a) * radius, 0);
      spinWheel.add(car);
      const parts = new Map();
      const cput = (mat, geo) => {
        if (!parts.has(mat)) parts.set(mat, []);
        parts.get(mat).push(geo);
      };
      cput(mats.steel, strut(V(0, 0, -0.6), V(0, -0.9, 0), 0.1, 0.1));
      cput(mats.steel, strut(V(0, 0, 0.6), V(0, -0.9, 0), 0.1, 0.1));
      cput(carPaints[(i / 2) % carPaints.length], box(1.5, 0.9, 1.2, 0, -1.35, 0));
      cput(mats.steel, box(1.66, 0.14, 1.34, 0, -0.86, 0));
      cput(mats.uvBone, box(1.4, 0.5, 0.06, 0, -1.35, 0.62));
      cput(i % 4 ? mats.uvPink : mats.uvCyan, box(1.55, 0.12, 0.08, 0, -1.78, 0.6));
      cput(i % 4 ? mats.uvCyan : mats.uvLime, box(1.55, 0.12, 0.08, 0, -1.78, -0.6));
      for (const [mat, geoms] of parts) addMerged(car, geoms, mat, `big wheel car ${mat.name || "part"}`);
      cars.push(car);
    }
    const wheelTurn = motion?.addWheel(spinWheel, 0, 1);
    if (wheelTurn) for (const car of cars) motion.addCounterSpin(car, wheelTurn);
    // a click on the wheel sets it spinning fast for a few seconds
    spinWheel.userData.click = "wheel";
    spinWheel.userData.kick = wheelTurn;

    // the base: a blacklight board and the name in paint, facing the bowl
    const bm = new THREE.Matrix4().makeRotationY(toBowl(site.x, site.z)).setPosition(site.x, 0, site.z);
    const addBase = (mat, geo) => put(mat, geo.applyMatrix4(bm));
    addBase(mats.blacklight, box(6.4, 2.0, 0.14, 0, 1.1, 4.2));
    addBase(mats.signWheel, box(5.4, 1.9, 0.12, 0, 2.9, 4.25));
    addBase(mats.uvLamp, box(5.2, 0.1, 0.07, 0, 3.95, 4.3));
    addBase(mats.uvPink, box(6.4, 0.1, 0.07, 0, 2.15, 4.3));
    // a sawdust ring and a fence of tyres round the foot
    const dust = new THREE.CircleGeometry(radius * 0.8, 20);
    dust.rotateX(-Math.PI / 2);
    dust.translate(0, 0.05, 0);
    add(mats.sawdust, dust);
    for (let i = 0; i < 8; i++) {
      const a = (i / 8) * TAU;
      const t = new THREE.TorusGeometry(0.45, 0.16, 6, 12);
      t.rotateX(Math.PI / 2);
      t.translate(Math.cos(a) * 4.4, 0.2, Math.sin(a) * 3.4);
      add(mats.tire, t);
    }
  }

  /* ------------------------------------------------------- the helter-skelter */

  function helterSkelter(site) {
    const m = new THREE.Matrix4().makeRotationY(site.yaw).setPosition(site.x, 0, site.z);
    // the ride gets its own group, so a click on the slide can start the ride
    const ride = new THREE.Group();
    ride.name = "helter-skelter";
    ride.userData.click = "helter";
    grp.add(ride);
    let hstore = new Map();
    const put = (mat, geo) => {
      if (!hstore.has(mat)) hstore.set(mat, []);
      hstore.get(mat).push(geo);
    };
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const h = 10.4;

    // a mast, four legs and a landing at the top under a striped cap
    add(mats.steel, box(0.34, h + 2.2, 0.34, 0, (h + 2.2) / 2, 0));
    for (const sx of [-1, 1]) {
      for (const sz of [-1, 1]) {
        add(mats.steel, strut(V(sx * 2.0, 0, sz * 2.0), V(sx * 0.7, h, sz * 0.7), 0.18, 0.18));
      }
    }
    for (let k = 0; k < 5; k++) {
      const y = 1.4 + k * (h / 5.4);
      add(mats.steel, box(3.0, 0.08, 0.08, 0, y, 1.6));
      add(mats.steel, box(0.08, 0.08, 3.0, 1.6, y, 0));
    }
    // the striped roof, and the landing deck round the mast
    for (let i = 0; i < 10; i++) {
      const g = new THREE.ConeGeometry(3.0, 2.4, 1, 1, true, (i / 10) * TAU, TAU / 10);
      g.translate(0, h + 3.4, 0);
      add(i % 2 ? mats.neonTent : mats.neonTentDim, g);
    }
    const deck = new THREE.CylinderGeometry(2.6, 2.6, 0.22, 14);
    deck.translate(0, h, 0);
    add(mats.wood, deck);

    // the chute: a turn round the tower, then the local service. The board drops
    // onto the ring walkway and runs a full lap of the bowl, calling at stops.
    const route = HELTER_ROUTE;
    const turns = 1.15;
    const steps = 16;
    let exit = null;
    for (let i = 0; i < steps; i++) {
      const t0 = i / steps;
      const t1 = (i + 1) / steps;
      const a0 = t0 * turns * TAU;
      const a1 = t1 * turns * TAU;
      const r0 = 2.5 + t0 * 0.6;
      const r1 = 2.5 + t1 * 0.6;
      const y0 = h - 0.2 - t0 * (h - 0.6 - (route.top + 0.7));
      const y1 = h - 0.2 - t1 * (h - 0.6 - (route.top + 0.7));
      const p0 = V(Math.cos(a0) * r0, y0, Math.sin(a0) * r0);
      const p1 = V(Math.cos(a1) * r1, y1, Math.sin(a1) * r1);
      add(i % 2 ? mats.candy : mats.nightStripe, strut(p0, p1, 1.1, 0.12));
      // a lip on the outer edge of the chute
      add(mats.uvPink, strut(V(p0.x * 1.22, y0 + 0.22, p0.z * 1.22), V(p1.x * 1.22, y1 + 0.22, p1.z * 1.22), 0.1, 0.1));
      if (i % 8 === 4) {
        const post = new THREE.CylinderGeometry(0.1, 0.1, y1, 6);
        post.translate(p1.x * 1.3, y1 / 2, p1.z * 1.3);
        add(mats.steel, post);
      }
      exit = p1.clone().applyMatrix4(m);
    }

    // a point on the line, as a fraction of the lap
    const at = (t) => {
      const a = route.from + t * route.laps * TAU;
      return {
        a,
        x: RING.x + Math.cos(a) * route.radius,
        z: RING.z + Math.sin(a) * route.radius,
        y: route.top + (route.bottom - route.top) * t,
      };
    };
    const pAt = (s) => new THREE.Vector3(s.x, s.y, s.z);
    const outAt = (s, d, up = 0) =>
      new THREE.Vector3(
        RING.x + Math.cos(s.a) * (route.radius + d),
        s.y + up,
        RING.z + Math.sin(s.a) * (route.radius + d),
      );

    // the approach from the tower out to the walkway
    const join = at(0);
    for (let i = 0; i < 3; i++) {
      const a = exit.clone().lerp(pAt(join), i / 3);
      const b = exit.clone().lerp(pAt(join), (i + 1) / 3);
      put(i % 2 ? mats.candy : mats.nightStripe, strut(a, b, 1.2, 0.14));
      put(mats.uvPink, strut(a.clone().add(V(0, 0.22, 0)), b.clone().add(V(0, 0.22, 0)), 0.1, 0.1));
      // a leg off the board down to the ground, so the run is carried
      const mid = a.clone().lerp(b, 0.5);
      put(mats.steel, strut(V(mid.x, 0, mid.z), mid.clone().add(V(0, -0.2, 0)), 0.16, 0.16));
    }

    // the lap: the board runs right round the bowl, dropping all the way
    const segs = 96;
    for (let i = 0; i < segs; i++) {
      const s0 = at(i / segs);
      const s1 = at((i + 1) / segs);
      put(i % 2 ? mats.candy : mats.nightStripe, strut(pAt(s0), pAt(s1), 1.25, 0.16));
      // a neon lip along the outside of the board
      put(mats.uvCyan, strut(outAt(s0, 0.72, 0.26), outAt(s1, 0.72, 0.26), 0.1, 0.1));
      // carrying legs to the edge of the walkway, every eighth segment
      if (i % 8 === 0) {
        const foot = outAt(s0, 1.2, 0);
        put(mats.steel, strut(V(foot.x, 0, foot.z), V(foot.x, s0.y - 0.1, foot.z), 0.18, 0.18));
        put(mats.steel, strut(V(foot.x, s0.y * 0.55, foot.z), outAt(s0, 0.2, -0.15), 0.1, 0.1));
      }
    }

    // the stops: a platform, a rail, a ladder down and a sign on a post
    for (let si = 0; si < route.stops.length; si++) {
      const stop = route.stops[si];
      const s = at(stop.at);
      const ry = Math.PI / 2 - s.a;
      put(mats.wood, box(2.6, 0.16, 2.2, s.x, s.y, s.z, ry));
      // rail on the outer edge of the platform
      const rx = s.x + Math.cos(s.a) * 1.05;
      const rz = s.z + Math.sin(s.a) * 1.05;
      put(mats.uvLime, box(2.6, 0.1, 0.1, rx, s.y + 1.0, rz, ry));
      for (const sd of [-1, 1]) {
        put(mats.steel, box(0.1, 1.0, 0.1, rx + Math.cos(s.a + Math.PI / 2) * sd * 1.2, s.y + 0.5, rz + Math.sin(s.a + Math.PI / 2) * sd * 1.2));
      }
      // a ladder down to the walkway
      for (const sd of [-1, 1]) {
        put(
          mats.steel,
          strut(
            V(rx + Math.cos(s.a + Math.PI / 2) * sd * 0.42, 0, rz + Math.sin(s.a + Math.PI / 2) * sd * 0.42),
            V(rx + Math.cos(s.a + Math.PI / 2) * sd * 0.42, s.y, rz + Math.sin(s.a + Math.PI / 2) * sd * 0.42),
            0.09,
            0.09,
          ),
        );
      }
      for (let k = 1; k < Math.floor(s.y / 0.45); k++) {
        put(mats.steel, box(0.9, 0.06, 0.06, rx, k * 0.45, rz, s.a + Math.PI / 2));
      }
      // the stop sign on a post, facing out over the walkway
      const sx2 = s.x + Math.cos(s.a) * 2.1;
      const sz2 = s.z + Math.sin(s.a) * 2.1;
      put(mats.steel, strut(V(sx2, 0, sz2), V(sx2, s.y + 2.0, sz2), 0.14, 0.14));
      put(mats.signStops[si % mats.signStops.length], box(1.7, 1.7, 0.1, sx2, s.y + 2.6, sz2, ry));
      put(mats.uvLamp, box(1.8, 0.1, 0.07, sx2, s.y + 3.5, sz2, ry));
    }

    // the end of the line: the board runs out on the walkway, to a mat
    const end = at(1);
    const land = outAt(end, 1.0, 0);
    land.y = 0.5;
    put(mats.candy, strut(pAt(end), land, 1.3, 0.18));
    put(mats.uvPink, strut(pAt(end).add(V(0, 0.24, 0)), land.clone().add(V(0, 0.24, 0)), 0.1, 0.1));
    put(mats.rag, box(3.2, 0.12, 3.2, land.x, 0.1, land.z));
    put(mats.signLocal, box(3.6, 1.8, 0.12, land.x + Math.cos(end.a) * 2.2, 2.4, land.z + Math.sin(end.a) * 2.2, Math.PI / 2 - end.a));
    // a klown face over the mouth of the chute, at the top landing
    add(mats.klownBoard, box(2.4, 1.8, 0.1, 0, h + 1.6, 2.6));
    const yaw = -Math.atan2(RING.z - site.z, RING.x - site.x);

    // tickets and the name at the foot, facing the bowl
    add(mats.signHelter, box(4.6, 1.8, 0.12, Math.cos(yaw) * 3.4, 2.4, Math.sin(yaw) * 3.4, yaw + Math.PI / 2));
    add(mats.uvLamp, box(4.4, 0.1, 0.07, Math.cos(yaw) * 3.4, 3.4, Math.sin(yaw) * 3.4, yaw + Math.PI / 2));
    add(mats.blacklight, box(3.6, 1.4, 0.1, Math.cos(yaw) * 3.45, 1.0, Math.sin(yaw) * 3.45, yaw + Math.PI / 2));
    const dust = new THREE.CircleGeometry(4.2, 20);
    dust.rotateX(-Math.PI / 2);
    dust.translate(0, 0.05, 0);
    add(mats.sawdust, dust);
    // a mat at the bottom of the chute, and bunting off the roof
    add(mats.rag, box(2.4, 0.1, 2.4, 2.9, 0.12, 0.6));
    for (let k = 0; k < 5; k++) {
      const a = -0.8 + k * 0.4;
      add(k % 2 ? mats.uvCyan : mats.uvPink, box(0.34, 0.3, 0.04, Math.cos(a) * 4.4, h + 1.4, Math.sin(a) * 4.4));
    }
    for (const [mat, geoms] of hstore) addMerged(ride, geoms, mat, `helter ${mat.name || "part"}`);
    hstore = new Map();
  }

  /* ---------------------------------------------------------- wall of death */

  function wallOfDeath(site) {
    const m = new THREE.Matrix4().makeRotationY(site.yaw).setPosition(site.x, 0, site.z);
    // the drum is its own group, so a click on it starts the stunt bikes
    const wallGrp = new THREE.Group();
    wallGrp.name = "wall-of-death";
    wallGrp.userData.click = "wall";
    grp.add(wallGrp);
    let wstore = new Map();
    const put = (mat, geo) => {
      if (!wstore.has(mat)) wstore.set(mat, []);
      wstore.get(mat).push(geo);
    };
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    const r = 5.2;
    const h = 7.4;

    // the barrel: 24 striped panels outside, blacklit murals inside
    const panels = 24;
    for (let i = 0; i < panels; i++) {
      const a0 = (i / panels) * TAU;
      const p = new THREE.CylinderGeometry(r, r * 1.06, h, 2, 1, true, a0, TAU / panels);
      p.translate(0, h / 2, 0);
      add(i % 2 ? mats.neonTentDim : mats.nightCanvas, p);
    }
    const inner = new THREE.CylinderGeometry(r - 0.16, r * 1.06 - 0.16, h, 28, 1, true);
    inner.translate(0, h / 2, 0);
    add(mats.blacklight, inner);
    for (const y of [0.4, h * 0.55, h - 0.15]) {
      const ring = new THREE.TorusGeometry(r - 0.06, 0.1, 4, 30);
      ring.rotateX(Math.PI / 2);
      ring.translate(0, y, 0);
      add(y < 1 ? mats.uvCyan : y > h - 1 ? mats.uvPink : mats.uvLime, ring);
    }
    // ribs up the outside, and a band of sawdust for the bikes
    for (let i = 0; i < 16; i++) {
      const a = (i / 16) * TAU;
      add(mats.steel, strut(V(Math.cos(a) * r, 0, Math.sin(a) * r), V(Math.cos(a) * r, h, Math.sin(a) * r), 0.12, 0.12));
    }
    const floor = new THREE.CylinderGeometry(r * 1.02, r * 1.02, 0.08, 26);
    floor.translate(0, 0.05, 0);
    add(mats.sawdust, floor);
    // the gate: an opening with a ramp up to the lip, and a rail round the top
    add(mats.wood, box(0.2, 3.4, 3.0, r * 0.98, 1.7, 0));
    add(mats.wood, box(4.6, 0.2, 3.0, r + 1.6, 1.2, 0, 0, 0, 0.24));
    for (let i = 0; i < 26; i++) {
      const a = (i / 26) * TAU;
      if (Math.abs(a) < 0.26 || Math.abs(a - TAU) < 0.26) continue;
      add(mats.steel, box(0.1, 0.9, 0.1, Math.cos(a) * (r - 0.02), h + 0.45, Math.sin(a) * (r - 0.02)));
    }
    const rail = new THREE.TorusGeometry(r - 0.02, 0.07, 4, 30);
    rail.rotateX(Math.PI / 2);
    rail.translate(0, h + 0.9, 0);
    add(mats.uvCyan, rail);
    // the name over the gate, and lights strung round the top
    const yaw = -Math.atan2(RING.z - site.z, RING.x - site.x);
    const sx = Math.cos(yaw) * (r + 2.0);
    const sz = Math.sin(yaw) * (r + 2.0);
    add(mats.signWall, box(5.6, 2.0, 0.12, sx, 4.6, sz, yaw + Math.PI / 2));
    add(mats.uvLamp, box(5.4, 0.1, 0.07, sx, 5.75, sz, yaw + Math.PI / 2));
    add(mats.blacklight, box(5.0, 1.6, 0.1, sx, 2.6, sz, yaw + Math.PI / 2));
    // the sign stands on two posts, clear of the drum
    for (const sd of [-1, 1]) {
      const px = Math.cos(yaw + Math.PI / 2) * sd * 2.2;
      const pz = Math.sin(yaw + Math.PI / 2) * sd * 2.2;
      add(mats.steel, box(0.16, 5.8, 0.16, sx + px, 2.9, sz + pz));
    }
    // a tall pylon over the drum, so the ride shows above the camp from the
    // walkway: a striped mast with the klown face on top
    add(mats.steel, box(0.3, 4.6, 0.3, 0, h + 2.3, 0));
    add(mats.neonTentDim, box(1.4, 2.4, 1.4, 0, h + 4.2, 0, 0.6));
    add(mats.klownBoard, box(2.6, 1.9, 0.12, 0, h + 7.4, 0));
    add(mats.uvCyan, box(2.8, 0.12, 0.07, 0, h + 8.4, 0.1));
    add(mats.uvPink, box(2.8, 0.12, 0.07, 0, h + 6.4, 0.1));
    add(mats.uvLamp, box(2.6, 0.1, 0.07, 0, h + 8.45, -0.1));
    for (let i = 0; i < 10; i++) {
      const a = (i / 10) * TAU;
      const bulb = new THREE.SphereGeometry(0.12, 6, 5);
      bulb.translate(Math.cos(a) * (r + 0.1), h + 0.2, Math.sin(a) * (r + 0.1));
      add(i % 2 ? mats.uvLamp : mats.lamp, bulb);
    }
    // two bikes waiting their turn, painted in neon
    for (const [px, pz, py] of [
      [-r - 1.8, 1.6, 0.0],
      [-r - 2.9, -1.4, 0.0],
    ]) {
      const mm = new THREE.Matrix4().makeRotationY(yaw + 0.4).setPosition(px, py, pz).premultiply(m);
      add(mats.armourPlate, box(1.6, 0.5, 0.5, 0, 0.55, 0).applyMatrix4(mm));
      const w1 = new THREE.CylinderGeometry(0.42, 0.42, 0.16, 12);
      w1.rotateX(Math.PI / 2);
      w1.translate(0.62, 0.42, 0);
      add(mats.tire, w1.applyMatrix4(mm));
      const w2 = new THREE.CylinderGeometry(0.42, 0.42, 0.16, 12);
      w2.rotateX(Math.PI / 2);
      w2.translate(-0.62, 0.42, 0);
      add(mats.tire, w2.applyMatrix4(mm));
      add(mats.uvPink, box(1.2, 0.1, 0.06, 0, 0.72, 0.26).applyMatrix4(mm));
    }
    for (const [mat, geoms] of wstore) addMerged(wallGrp, geoms, mat, `wall ${mat.name || "part"}`);
    wstore = new Map();

    // two stunt riders circling the top rim of the drum, where they show from
    // outside: slow on the loop, fast when the drum is clicked
    const holder = new THREE.Group();
    holder.position.set(site.x, 0, site.z);
    holder.rotation.y = site.yaw;
    wallGrp.add(holder);
    const orbit = new THREE.Group();
    orbit.name = "wall-bikes";
    holder.add(orbit);
    let bstore = new Map();
    const bput = (mat, geo) => {
      if (!bstore.has(mat)) bstore.set(mat, []);
      bstore.get(mat).push(geo);
    };
    for (const a0 of [0, Math.PI]) {
      const bike = new THREE.Group();
      bike.position.set(Math.cos(a0) * (r - 0.5), h + 0.35, Math.sin(a0) * (r - 0.5));
      bike.rotation.y = Math.PI / 2 - a0;
      orbit.add(bike);
      const tilt = new THREE.Group();
      tilt.rotation.x = -0.5;
      bike.add(tilt);
      bput(mats.armourPlate, box(1.7, 0.32, 0.42, 0, 0.5, 0));
      bput(mats.uvPink, box(1.25, 0.1, 0.08, 0, 0.66, 0.24));
      bput(mats.uvCyan, box(1.55, 0.1, 0.08, 0, 0.32, -0.22));
      for (const wx of [-0.66, 0.66]) {
        const wgeo = new THREE.CylinderGeometry(0.42, 0.42, 0.16, 12);
        wgeo.rotateX(Math.PI / 2);
        wgeo.translate(wx, 0.42, 0);
        bput(mats.tire, wgeo);
      }
      bput(mats.klownSuit, box(0.34, 0.72, 0.4, -0.1, 0.62, 0));
      bput(mats.uvBone, box(0.25, 0.27, 0.25, 0.06, 1.12, 0));
      bput(mats.uvLime, box(0.34, 0.1, 0.36, 0.02, 1.28, 0));
    }
    for (const [mat, geoms] of bstore) addMerged(orbit, geoms, mat, `wall bike ${mat.name || "part"}`);
    bstore.clear();
    const bikeTurn = motion?.addSpin(orbit, { turns: 1 });
    wallGrp.userData.kick = bikeTurn;
  }

  /* ---------------------------------------------------------- the shuts */

  /**
   * One shut, built in a local frame where x runs across the opening, and
   * `side` (+1 or -1 on z) picks the walkway side for the wreck or the rail.
   */
  function shut(m, len, kind, side) {
    const add = (mat, geo) => put(mat, geo.applyMatrix4(m));
    // end posts, timber hoarding, pasted bills over it and a rail on the top
    for (const sd of [-1, 1]) add(mats.steel, box(0.18, 2.6, 0.18, sd * (len / 2 - 0.15), 1.3, 0));
    add(mats.wood, box(len, 1.3, 0.2, 0, 0.7, 0));
    add(mats.poster, box(len - 0.3, 1.05, 0.14, 0, 1.85, 0));
    add(mats.steel, box(len, 0.12, 0.12, 0, 2.45, 0));
    add(mats.uvPink, box(len, 0.08, 0.06, 0, 2.62, 0));
    // the board over the top, read from either side, and a lamp over it
    add(mats.signShut, box(2.6, 1.5, 0.1, 0, 3.4, 0));
    add(mats.uvLamp, box(2.7, 0.09, 0.06, 0, 4.2, 0));
    if (kind === "wreck") {
      // a hull up on its side, jammed into the boards, and a pair of tyres
      add(mats.rustPlate, box(2.4, 1.2, 1.6, 0.45, 0.95, side * 0.95, 0.18, 0, 0.45));
      add(mats.steel, box(1.6, 0.18, 0.5, 0.45, 1.55, side * 1.45, 0.18));
      for (const sd of [-1, 1]) {
        const t = new THREE.TorusGeometry(0.44, 0.16, 6, 12);
        t.rotateX(Math.PI / 2);
        t.translate(sd * 0.95 + 0.45, 0.42, side * 1.4);
        add(mats.tire, t);
      }
    } else {
      // a run of scaffold rail on the walkway side, with a rag flag over it
      const z = side * 0.55;
      for (let k = 0; k < 3; k++) add(mats.steel, box(len - 0.5, 0.08, 0.08, 0, 0.55 + k * 0.6, z));
      const fx = len / 2 - 0.3;
      add(mats.steel, strut(V(fx, 0, z), V(fx, 4.0, z), 0.1, 0.1));
      add(mats.rag, box(0.9, 0.6, 0.04, fx, 3.7, z));
      add(mats.uvCyan, box(1.0, 0.06, 0.05, fx, 4.05, z));
    }
  }

  // the walkway is shut in four places between the stops of the slide, so the
  // line is the local service, not a short cut round the ring
  {
    const { inner, outer } = HELTER_ROUTE.barrierSpan;
    const mid = (inner + outer) / 2;
    for (const b of HELTER_ROUTE.barriers) {
      const a = HELTER_ROUTE.from + b.at * HELTER_ROUTE.laps * TAU;
      const m = new THREE.Matrix4()
        .makeRotationY(-a)
        .setPosition(RING.x + Math.cos(a) * mid, 0, RING.z + Math.sin(a) * mid);
      shut(m, outer - inner, b.kind, 1);
    }
  }

  // and the six plots open onto the ring by a crooked door run, so a shut
  // stands at each plot front where that run ends: no way through a plot to
  // the next stretch of walkway
  for (const s of PORTAL_SHUTS) {
    shut(new THREE.Matrix4().makeRotationY(s.ry).setPosition(s.x, 0, s.z), s.len, s.kind, -1);
  }

  const BUILD = { wheel: bigWheel, helter: helterSkelter, wall: wallOfDeath };
  for (const site of BIG_RIDES) BUILD[site.id]?.(site);
  flush("big ride");

  return {
    rides: BIG_RIDES.length,
    wheel: BIG_RIDES.some((s) => s.id === "wheel"),
  };
}
