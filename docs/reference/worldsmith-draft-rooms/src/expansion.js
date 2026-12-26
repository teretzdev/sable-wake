import * as THREE from "three";
import { seeded, signTexture } from "./textures.js";
import { box, strut, addMerged } from "./parts.js";
import {
  WARD,
  PITS,
  COASTERS,
  TEACUP,
  KLOWN_SPEC,
  WARDEN_HEAD,
  GATE_PUZZLE,
  wardenSave,
  wardenAttackHits,
  coasterPoint,
} from "./plan.js";

const TAU = Math.PI * 2;
const V = (x, y, z) => new THREE.Vector3(x, y, z);

/**
 * The Klown Keep expansion. It is added on top of the existing park and
 * changes nothing already built:
 *
 * - a hoarding wall round a 10 x 11 m pen in the south-west of the yard,
 * - one locked Klown Gate on its north face (it opens with the big-top key),
 * - an open stage door on the east face and an open back door on the south,
 * - five spiked pits that close the gaps round the keep,
 * - six oversized killer klowns and a giant warden head inside the keep,
 * - the oversized key on a crate under the big top,
 * - two neon blacklight coasters on the grit outside the moat, with running
 *   trains and billboard signs.
 */
export function buildExpansion(root, mats, { baseY = 0, motion } = {}) {
  const rnd = seeded(8801);

  const signMat = (opts) => {
    const mat = new THREE.MeshBasicMaterial({ map: signTexture(opts), side: THREE.DoubleSide });
    mat.name = "expansion sign";
    return mat;
  };
  const signKeep = signMat({ title: "KLOWN KEEP", sub: "KEY HOLDERS ONLY", colour: "#a6ff3d", icon: "skull", seed: 201 });
  const signKey = signMat({ title: "KEY", sub: "UNDER THE BIG TOP", colour: "#ffd24a", icon: "arrow", seed: 202 });
  const signPit = signMat({ title: "SPIKED PIT", sub: "KEEP BACK", colour: "#ff9a2e", icon: "skull", seed: 203 });
  const signDoor = signMat({ title: "STAGE DOOR", sub: "KLOWNS ONLY", colour: "#22e6ff", icon: "arrow", seed: 204 });
  const signBack = signMat({ title: "BACK DOOR", sub: "NO REFUNDS", colour: "#ff2fb4", icon: "arrow", seed: 205 });
  const signTea = signMat({
    title: "TILTED TEACUP EXCHANGE",
    sub: 'MAGS "TEETH" VOLGRIN',
    colour: "#ff2fb4",
    icon: "eye",
    seed: 206,
  });
  const coasterSigns = COASTERS.map((c, i) =>
    signMat({ title: c.name, sub: "OUTSIDE THE WALL", colour: i ? "#a6ff3d" : "#22e6ff", icon: "arrow", seed: 210 + i }),
  );
  const keyMat = new THREE.MeshBasicMaterial({ color: 0xffe066 });
  const lockMat = new THREE.MeshBasicMaterial({ color: 0xffd24a });
  const holeMat = new THREE.MeshBasicMaterial({ color: 0x050209 });
  const custom = new Set([signKeep, signKey, signPit, signDoor, signBack, signTea, ...coasterSigns, keyMat, lockMat, holeMat]);
  const noShadow = (mesh) => {
    if (mesh && custom.has(mesh.material)) mesh.castShadow = false;
    return mesh;
  };

  /* ------------------------------------------------------------ the ward */

  const wardGrp = new THREE.Group();
  wardGrp.name = "klown keep";
  wardGrp.position.y = baseY;
  root.add(wardGrp);

  let store = new Map();
  const put = (mat, geo) => {
    if (!store.has(mat)) store.set(mat, []);
    store.get(mat).push(geo);
  };
  const flush = (parent, label) => {
    for (const [mat, geoms] of store) {
      const mesh = addMerged(parent, geoms, mat, `${label} ${mat.name || "part"}`);
      noShadow(mesh);
    }
    store = new Map();
  };

  const { x: WX, z: WZ, w: WW, d: WD, wallH: WH } = WARD;
  const x0 = WX - WW / 2;
  const x1 = WX + WW / 2;
  const z0 = WZ - WD / 2;
  const z1 = WZ + WD / 2;
  const gate = WARD.gate;
  const door = WARD.doors[0];
  const back = WARD.doors[1];

  // a straight run of hoarding: poster boards in a steel frame with a UV strip
  function wallRun(ax, az, bx, bz) {
    const len = Math.hypot(bx - ax, bz - az);
    if (len < 0.2) return;
    const yaw = Math.atan2(-(bz - az), bx - ax);
    const mx = (ax + bx) / 2;
    const mz = (az + bz) / 2;
    put(mats.poster, box(len, WH, 0.3, mx, WH / 2 + 0.05, mz, yaw));
    put(mats.steel, box(len + 0.1, 0.18, 0.44, mx, WH + 0.12, mz, yaw));
    put(mats.steel, box(len + 0.1, 0.22, 0.5, mx, 0.12, mz, yaw));
    put(mats.uvLime, box(len * 0.94, 0.09, 0.36, mx, WH - 0.28, mz, yaw));
    const posts = Math.max(2, Math.round(len / 2.6) + 1);
    for (let i = 0; i < posts; i++) {
      const t = posts === 1 ? 0.5 : i / (posts - 1);
      const px = ax + (bx - ax) * t;
      const pz = az + (bz - az) * t;
      put(mats.wood, box(0.34, WH + 0.75, 0.46, px, (WH + 0.75) / 2, pz));
      put(mats.lamp, box(0.16, 0.16, 0.16, px, WH + 0.86, pz));
    }
  }

  // north wall, split by the locked gate
  wallRun(x0, z0, gate.x - gate.w / 2, z0);
  wallRun(gate.x + gate.w / 2, z0, x1, z0);
  // west wall, solid
  wallRun(x0, z0, x0, z1);
  // east wall, split by the open stage door
  wallRun(x1, z0, x1, door.z - door.w / 2);
  wallRun(x1, door.z + door.w / 2, x1, z1);
  // south wall, split by the open back door
  wallRun(x0, z1, back.x - back.w / 2, z1);
  wallRun(back.x + back.w / 2, z1, x1, z1);

  // mirrored shards bolted to the hoarding either side of the gate
  for (const [sx, sy, sz, tilt] of [
    [-22.25, 2.2, z0 - 0.18, 0.3],
    [-21.2, 1.35, z0 - 0.18, -0.2],
    [-15.85, 2.35, z0 - 0.18, 0.25],
    [-14.45, 1.45, z0 - 0.18, -0.3],
  ]) {
    put(mats.mirror, box(0.78, 0.78, 0.06, sx, sy, sz, 0, 0, tilt));
  }

  // dark floor and UV paint inside the keep
  put(mats.nightFloor, box(WW - 0.8, 0.06, WD - 0.8, WX, 0.07, WZ));
  for (const [px, pz, r] of [
    [-20.6, 41.2, 1.7],
    [-16.3, 44.3, 1.9],
    [-19.2, 46.5, 1.3],
  ]) {
    const pool = new THREE.CircleGeometry(r, 16);
    pool.rotateX(-Math.PI / 2);
    pool.translate(px, 0.11, pz);
    put(mats.uvGlow, pool);
  }

  /* ------------------------------------------------ the giant klown head */

  // a head facing local +x at 2.48 m, the same paint kit as the spooks, but
  // built big so it can crown a gate or stand as the warden inside
  /* ---------------------------------------------- the locked klown gate */

  // steel frame above the opening
  put(mats.steel, box(0.36, 5.4, 0.5, gate.x - gate.w / 2 - 0.2, 2.7, z0));
  put(mats.steel, box(0.36, 5.4, 0.5, gate.x + gate.w / 2 + 0.2, 2.7, z0));
  put(mats.steel, box(gate.w + 1.4, 0.44, 0.56, gate.x, 5.1, z0));
  put(mats.neonPink, box(gate.w + 1.6, 0.12, 0.6, gate.x, 5.38, z0));
  put(mats.neonCyan, box(0.12, 4.2, 0.12, gate.x - gate.w / 2 - 0.2, 2.2, z0 - 0.3));
  put(mats.neonCyan, box(0.12, 4.2, 0.12, gate.x + gate.w / 2 + 0.2, 2.2, z0 - 0.3));
  // sign over the gate, facing the yard side
  put(signKeep, box(5.6, 1.8, 0.14, gate.x, 6.05, z0 - 0.05));
  // the giant head crowning the gate, looking out over the yard
  klownHead(mats, put, gate.x, 4.0, z0 - 0.15, 2.05, Math.PI / 2, mats.uvPink, 1);
  put(mats.steel, box(0.34, 4.4, 0.34, gate.x, 2.3, z0 - 0.4));

  // the warden: a huge lime klown head at the back of the keep, facing the
  // gate. It lives in its own group so a click can smash it (Warden Morale).
  const wardenGrp = new THREE.Group();
  wardenGrp.name = "warden-head";
  wardenGrp.userData.click = "warden";
  wardenGrp.position.set(WX, 0, WZ + 2.7);
  wardGrp.add(wardenGrp);
  {
    let ws = new Map();
    const wput = (mat, geo) => {
      if (!ws.has(mat)) ws.set(mat, []);
      ws.get(mat).push(geo);
    };
    klownHead(mats, wput, 0, 2.4, 0, 1.7, -Math.PI / 2, mats.uvLime);
    wput(mats.steel, box(0.5, 4.0, 0.5, 0, 2.0, 0.5));
    wput(mats.uvDark, box(3.2, 0.5, 2.2, 0, 0.25, 0.3));
    for (const [mat, geoms] of ws) {
      const mesh = addMerged(wardenGrp, geoms, mat, `warden ${mat.name || "part"}`);
      noShadow(mesh);
    }
  }

  // the two open doors (static, swung open so they read as ways in)
  function openDoor(d, sign, yawFace) {
    const alongX = d.side === "south";
    if (alongX) {
      put(mats.steel, box(0.28, d.h + 0.5, 0.42, d.x - d.w / 2 - 0.1, (d.h + 0.5) / 2, d.z));
      put(mats.steel, box(0.28, d.h + 0.5, 0.42, d.x + d.w / 2 + 0.1, (d.h + 0.5) / 2, d.z));
      put(mats.steel, box(d.w + 0.8, 0.28, 0.48, d.x, d.h + 0.2, d.z));
      put(mats.neonCyan, box(d.w + 0.2, 0.1, 0.1, d.x, d.h + 0.42, d.z));
      // leaf hinged at the west jamb, swung out into the yard (+z)
      const hinge = new THREE.Matrix4().makeRotationY(-1.25).setPosition(d.x - d.w / 2, 0, d.z + 0.2);
      put(mats.wood, box(d.w, d.h, 0.14, d.w / 2, d.h / 2, 0).applyMatrix4(hinge));
      put(mats.neonPink, box(d.w * 0.9, 0.08, 0.18, d.w / 2, d.h - 0.2, 0).applyMatrix4(hinge));
    } else {
      put(mats.steel, box(0.42, d.h + 0.5, 0.28, d.x, (d.h + 0.5) / 2, d.z - d.w / 2 - 0.1));
      put(mats.steel, box(0.42, d.h + 0.5, 0.28, d.x, (d.h + 0.5) / 2, d.z + d.w / 2 + 0.1));
      put(mats.steel, box(0.48, 0.28, d.w + 0.8, d.x, d.h + 0.2, d.z));
      put(mats.neonCyan, box(0.1, 0.1, d.w + 0.2, d.x, d.h + 0.42, d.z));
      // leaf hinged at the south jamb, swung out (+x)
      const hinge = new THREE.Matrix4().makeRotationY(1.15).setPosition(d.x + 0.2, 0, d.z + d.w / 2);
      put(mats.wood, box(d.w, d.h, 0.14, d.w / 2, d.h / 2, 0).applyMatrix4(hinge));
      put(mats.neonPink, box(d.w * 0.9, 0.08, 0.18, d.w / 2, d.h - 0.2, 0).applyMatrix4(hinge));
    }
    put(sign, box(2.2, 0.85, 0.1, d.x, d.h + 1.15, d.z + (alongX ? 0.3 : 0), yawFace));
  }
  openDoor(back, signBack, 0);
  openDoor(door, signDoor, Math.PI / 2);

  flush(wardGrp, "keep");

  // the gate leaves live in their own group so a click can swing them
  const gateGrp = new THREE.Group();
  gateGrp.name = "klown-gate";
  gateGrp.position.set(gate.x, 0, z0);
  gateGrp.userData.click = "door";
  gateGrp.userData.id = gate.id;
  wardGrp.add(gateGrp);

  const leafW = gate.w / 2 - 0.03;
  const leafH = gate.h - 0.35;
  function makeLeaf(dir) {
    const leaf = new THREE.Group();
    const board = [box(leafW, leafH, 0.24, (dir * leafW) / 2, leafH / 2, 0)];
    addMerged(leaf, board, mats.poster, "gate leaf");
    const frame = [
      box(0.16, leafH + 0.1, 0.34, dir * 0.08, leafH / 2, 0),
      box(0.16, leafH + 0.1, 0.34, dir * (leafW - 0.08), leafH / 2, 0),
      box(leafW, 0.2, 0.34, (dir * leafW) / 2, leafH - 0.1, 0),
      box(leafW, 0.22, 0.34, (dir * leafW) / 2, 0.12, 0),
      box(leafW * 0.86, 0.12, 0.36, (dir * leafW) / 2, leafH * 0.62, 0),
    ];
    addMerged(leaf, frame, mats.steel, "gate frame");
    addMerged(
      leaf,
      [box(leafW * 0.82, 0.1, 0.3, (dir * leafW) / 2, leafH - 0.32, 0)],
      mats.neonPink,
      "gate neon",
    );
    const teeth = [];
    for (let i = 0; i < 5; i++) {
      const t = new THREE.ConeGeometry(0.1, 0.4, 4);
      t.rotateX(Math.PI / 2);
      t.translate(dir * (0.35 + i * (leafW - 0.7) / 4), leafH * 0.34, 0.2);
      teeth.push(t);
    }
    addMerged(leaf, teeth, mats.uvBone, "gate teeth");
    // a blacklit klown face on each leaf
    addMerged(leaf, [box(leafW * 0.5, 1.5, 0.08, (dir * leafW) / 2, leafH * 0.5, -0.17)], mats.uvFace, "gate face");
    return leaf;
  }
  const leafLeft = makeLeaf(1);
  leafLeft.position.set(-gate.w / 2, 0, 0);
  const leafRight = makeLeaf(-1);
  leafRight.position.set(gate.w / 2, 0, 0);
  gateGrp.add(leafLeft, leafRight);

  // the padlock on the meeting edge, facing the yard
  const lockGrp = new THREE.Group();
  lockGrp.name = "gate-lock";
  lockGrp.position.set(0, gate.h * 0.48, -0.3);
  addMerged(lockGrp, [box(0.72, 0.6, 0.18, 0, -0.1, 0)], lockMat, "lock body");
  const shackle = new THREE.TorusGeometry(0.26, 0.07, 6, 14, Math.PI);
  shackle.translate(0, 0.18, 0);
  addMerged(lockGrp, [shackle], lockMat, "lock shackle");
  noShadow(lockGrp.children[0]);
  noShadow(lockGrp.children[1]);
  gateGrp.add(lockGrp);

  // barred teeth for the second-click hidden routine
  const teethBar = new THREE.Group();
  teethBar.name = "gate-teeth-bar";
  {
    const bars = [];
    for (let i = 0; i < 5; i++) {
      const bx = -gate.w / 2 + 0.45 + i * ((gate.w - 0.9) / 4);
      bars.push(box(0.14, gate.h - 0.5, 0.14, bx, (gate.h - 0.5) / 2, 0.05));
    }
    addMerged(teethBar, bars, mats.steel, "gate bars");
    const teeth = [];
    for (let i = 0; i < 8; i++) {
      const tx = -gate.w / 2 + 0.5 + i * ((gate.w - 1.0) / 7);
      for (const [ty, flip] of [
        [gate.h * 0.42, 0],
        [gate.h * 0.64, Math.PI],
      ]) {
        const tooth = new THREE.ConeGeometry(0.13, 0.4, 4);
        tooth.rotateX(Math.PI / 2);
        if (flip) tooth.rotateZ(Math.PI);
        tooth.translate(tx, ty, 0.08);
        teeth.push(tooth);
      }
    }
    addMerged(teethBar, teeth, mats.uvBone, "gate bar teeth");
  }
  teethBar.visible = false;
  gateGrp.add(teethBar);

  // the threshold stash: shown once the riddle and the key open the gate
  const stashGrp = new THREE.Group();
  stashGrp.name = "gate-stash";
  {
    addMerged(stashGrp, [box(1.5, 0.16, 0.62, 0, 0.12, 0)], mats.uvDark, "stash tray");
    const bottle = new THREE.CylinderGeometry(0.11, 0.13, 0.4, 7);
    bottle.translate(-0.42, 0.4, 0);
    addMerged(stashGrp, [bottle], mats.uvCyan, "stash fuel").castShadow = false;
    const tin = box(0.36, 0.26, 0.34, 0.02, 0.33, 0.02);
    addMerged(stashGrp, [tin], mats.lamp, "stash ticket tin").castShadow = false;
    const gems = [];
    for (let i = 0; i < 5; i++) {
      const gem = new THREE.SphereGeometry(0.08, 6, 5);
      gem.translate(0.36 + (i % 3) * 0.14, 0.28 + (i > 2 ? 0.1 : 0), -0.1 + (i % 2) * 0.16);
      gems.push(gem);
    }
    addMerged(stashGrp, gems, mats.uvPink, "stash jewellery").castShadow = false;
    const glow = new THREE.CircleGeometry(1.1, 18).rotateX(-Math.PI / 2);
    glow.translate(0, 0.06, -0.1);
    addMerged(stashGrp, [glow], mats.uvGlow, "stash glow").castShadow = false;
  }
  stashGrp.position.set(0, 0, 0.75);
  stashGrp.visible = false;
  gateGrp.add(stashGrp);

  /* ---------------------------------------------------------- the key */

  const keyRoot = new THREE.Group();
  keyRoot.name = "big-top-key";
  keyRoot.position.y = baseY;
  keyRoot.userData.click = "key";
  root.add(keyRoot);

  const keyGrp = new THREE.Group();
  keyGrp.position.set(WARD.key.x, 0, WARD.key.z);
  keyGrp.userData.click = "key";
  keyRoot.add(keyGrp);

  let kstore = new Map();
  const kput = (mat, geo) => {
    if (!kstore.has(mat)) kstore.set(mat, []);
    kstore.get(mat).push(geo);
  };
  // a crate, with the oversized key laid across it
  kput(mats.wood, box(1.5, 0.85, 1.2, 0, 0.43, 0));
  kput(mats.uvDark, box(1.7, 0.08, 1.4, 0, 0.9, 0));
  const keyFace = Math.atan2(32 - WARD.key.x, 25 - WARD.key.z);
  const keyYaw = keyFace + Math.PI / 2;
  const keyPlane = new THREE.Matrix4().makeRotationY(keyYaw).setPosition(0, 1.28, 0);
  kput(keyMat, box(1.7, 0.18, 0.2, 0.35, 0, 0).applyMatrix4(keyPlane));
  kput(keyMat, box(0.22, 0.54, 0.2, 0.95, -0.2, 0).applyMatrix4(keyPlane));
  kput(keyMat, box(0.22, 0.4, 0.2, 1.15, -0.12, 0).applyMatrix4(keyPlane));
  const bow = new THREE.TorusGeometry(0.44, 0.14, 7, 16);
  bow.rotateX(Math.PI / 2);
  bow.translate(-0.72, 0, 0);
  kput(keyMat, bow.applyMatrix4(keyPlane));
  const keyGlow = new THREE.CircleGeometry(1.4, 20);
  keyGlow.rotateX(-Math.PI / 2);
  keyGlow.translate(0, 0.09, 0);
  kput(mats.uvGlow, keyGlow);
  for (const [mat, geoms] of kstore) {
    const mesh = addMerged(keyGrp, geoms, mat, `key ${mat.name || "part"}`);
    noShadow(mesh);
  }
  keyGrp.traverse((o) => {
    if (o.isMesh) o.castShadow = false;
  });
  // a little board on the crate, pointing at the key
  const keySign = new THREE.Mesh(new THREE.BoxGeometry(1.5, 0.62, 0.08), signKey);
  keySign.position.set(0, 1.7, 0.55);
  keySign.rotation.y = keyFace;
  keySign.name = "key sign";
  keyGrp.add(keySign);
  const spin = motion?.addSpin(keyGrp, { turns: 1 });

  /* ------------------------------------------ the tilted teacup exchange */

  // The shop from WorldSmith: a cracked 30 ft porcelain teacup lying on its side
  // on a chipped saucer west of the keep. The mouth opens toward the yard: gilt
  // rim, chain-ladder, tilted shelves, a 12 ft counter with a bucket and pulley,
  // a 4 ft teaspoon door bar, neon fungus and violet lanterns. Outside, rusted
  // ride-cars, busted mannequins, signs and wind-up klown heads make narrow
  // aisles.
  const teaRoot = buildTeacupShop(mats, klownHead);
  teaRoot.position.set(TEACUP.x, baseY, TEACUP.z);
  teaRoot.rotation.y = TEACUP.yaw;
  teaRoot.userData.click = "shop";
  root.add(teaRoot);

  /* ---------------------------------------------------------- the klowns */

  const klownGrp = new THREE.Group();
  klownGrp.name = "killer klowns";
  wardGrp.add(klownGrp);

  const HATS = {
    pink: mats.uvPink,
    orange: mats.uvOrange,
    cyan: mats.uvCyan,
    lime: mats.uvLime,
  };
  const PATCH = [mats.uvCyan, mats.uvPink, mats.uvLime, mats.uvOrange, mats.uvViolet];

  // Junkyard Carnival Klown from the WorldSmith monster block: gaunt and
  // towering with long whiplike limbs, a UV-white face, black socket hollows,
  // cyan eye pins, a pink/orange/cyan/lime hat, a striped suit stitched with
  // patches and caution tape, and either a cleaver or a mallet.
  function makeKlown({ scale, hat, patch, weapon }) {
    const g = new THREE.Group();
    let s = new Map();
    const add = (mat, geo) => {
      if (!s.has(mat)) s.set(mat, []);
      s.get(mat).push(geo);
    };
    // long thin legs and big bone boots
    for (const sd of [-1, 1]) {
      add(mats.klownSuit, box(0.24, 0.86, 0.24, 0, 0.44, sd * 0.2));
      add(mats.uvBone, box(0.44, 0.14, 0.34, 0.08, 0.07, sd * 0.2));
    }
    add(mats.klownSuit, box(0.52, 0.4, 0.72, 0, 0.98, 0));
    // thin torso with a stitched patch and a caution-tape belt
    const belly = new THREE.SphereGeometry(0.4, 8, 6);
    belly.scale(0.84, 1.3, 0.84);
    belly.translate(0, 1.48, 0);
    add(mats.klownSuit, belly);
    add(patch, box(0.09, 0.32, 0.44, 0.29, 1.5, 0.04, 0, 0, 0.3));
    add(mats.uvLime, box(0.56, 0.07, 0.68, 0, 1.1, 0, 0, 0, 0.2));
    // ruff and whiplike arms: the left arm hangs low, the right is raised
    const ruff = new THREE.TorusGeometry(0.36, 0.11, 5, 12);
    ruff.rotateX(-Math.PI / 2);
    ruff.translate(0, 1.98, 0);
    add(mats.uvBone, ruff);
    add(mats.klownSuit, strut(V(0, 1.84, -0.3), V(0.1, 1.05, -0.82), 0.09, 0.11));
    add(mats.klownSuit, strut(V(0, 1.84, 0.3), V(0.4, 2.48, 0.7), 0.1, 0.12));
    add(patch, box(0.12, 0.08, 0.12, 0.24, 2.22, 0.52));
    for (const [hx, hy, hz] of [
      [0.12, 1.0, -0.84],
      [0.46, 2.54, 0.7],
    ]) {
      const hand = new THREE.SphereGeometry(0.12, 6, 5);
      hand.translate(hx, hy, hz);
      add(mats.uvBone, hand);
    }
    // weapon in the raised hand
    if (weapon === "cleaver") {
      add(mats.steel, box(0.09, 0.55, 0.09, 0.48, 2.84, 0.7, 0, 0, 0.25));
      add(mats.uvBone, box(0.07, 0.95, 0.82, 0.66, 3.5, 0.7, 0, 0, 0.25));
      add(patch, box(0.08, 0.3, 0.68, 0.6, 3.42, 0.7, 0, 0, 0.25));
    } else {
      add(mats.steel, box(0.09, 0.62, 0.09, 0.48, 2.84, 0.7, 0, 0, 0.25));
      add(mats.scrap, box(0.4, 0.4, 1.0, 0.52, 3.22, 0.7, 0, 0, 0.25));
      add(patch, box(0.44, 0.09, 0.78, 0.52, 3.32, 0.7, 0, 0, 0.25));
    }
    klownHead(mats, add, 0, 0, 0, 1, 0, hat);
    for (const [mat, geoms] of s) {
      const mesh = addMerged(g, geoms, mat, `klown ${mat.name || "part"}`);
      noShadow(mesh);
    }
    g.scale.setScalar(scale);
    return g;
  }

  const KEEP_KLOWNS = [
    { x: -21.4, z: 39.8, hat: "pink", weapon: "cleaver" },
    { x: -15.6, z: 39.8, hat: "orange", weapon: "mallet" },
    { x: -21.5, z: 44.2, hat: "cyan", weapon: "cleaver" },
    { x: -15.5, z: 44.3, hat: "lime", weapon: "mallet" },
    { x: WX, z: 42.2, hat: "pink", weapon: "cleaver" },
    { x: -15.9, z: 47.0, hat: "orange", weapon: "mallet" },
  ];
  const KEEP_EXITS = [
    [
      { x: -14.4, z: 45.5 },
      { x: -11.9, z: 45.5 },
    ],
    [
      { x: -16.5, z: 47.6 },
      { x: -16.5, z: 50.0 },
    ],
  ];
  const klowns = KEEP_KLOWNS.map((k, i) => {
    const scale = KLOWN_SPEC.heights[i] / KLOWN_SPEC.modelHeight;
    const g = makeKlown({ scale, hat: HATS[k.hat], patch: PATCH[i % PATCH.length], weapon: k.weapon });
    g.position.set(k.x, 0.02, k.z);
    const baseYaw = -Math.atan2(z0 - k.z, gate.x - k.x);
    g.rotation.y = baseYaw;
    g.name = `killer-klown-${i}`;
    klownGrp.add(g);
    // nearest open door, for the Warden Morale panic
    const nearest = KEEP_EXITS.map((path) => ({ path, d: Math.hypot(k.x - path[0].x, k.z - path[0].z) })).sort(
      (a, b) => a.d - b.d,
    )[0];
    return {
      grp: g,
      baseYaw,
      runYaw: null,
      phase: i * 1.37,
      path: nearest.path,
      pathIndex: 0,
      panicked: false,
      panickedUntil: 0,
      nextSaveAt: 0,
      mode: null,
    };
  });

  /* ----------------------------------------------------------- the pits */

  const pitGrp = new THREE.Group();
  pitGrp.name = "spiked pits";
  wardGrp.add(pitGrp);

  for (const pit of PITS) {
    const g = new THREE.Group();
    g.name = pit.id;
    g.position.set(pit.x, 0, pit.z);
    g.userData.click = "pit";
    g.userData.id = pit.id;
    pitGrp.add(g);
    const r = pit.r;
    const hole = new THREE.Mesh(new THREE.CircleGeometry(r, 24).rotateX(-Math.PI / 2), holeMat);
    hole.position.y = 0.07;
    hole.name = `${pit.id} hole`;
    g.add(hole);
    noShadow(hole);

    const rim = [];
    const ring = new THREE.TorusGeometry(r, 0.1, 6, 26);
    ring.rotateX(Math.PI / 2);
    ring.translate(0, 0.1, 0);
    rim.push(ring);
    for (let i = 0; i < 10; i++) {
      const a = (i / 10) * TAU;
      rim.push(box(0.62, 0.05, 0.16, Math.cos(a) * (r + 0.2), 0.1, Math.sin(a) * (r + 0.2), -a + Math.PI / 2));
    }
    addMerged(g, rim, mats.uvOrange, `${pit.id} rim`).castShadow = false;

    const spikes = [];
    for (let i = 0; i < 7; i++) {
      const a = rnd() * TAU;
      const rr = rnd() * r * 0.62;
      const h = 0.7 + rnd() * 0.6;
      const cone = new THREE.ConeGeometry(0.13, h, 5);
      cone.rotateZ((rnd() - 0.5) * 0.4);
      cone.translate(Math.cos(a) * rr, h / 2 + 0.05, Math.sin(a) * rr);
      spikes.push(cone);
    }
    addMerged(g, spikes, mats.uvBone, `${pit.id} spikes`).castShadow = false;

    // a warning board on a post at the pit edge
    const sx = r * 0.72 * (rnd() < 0.5 ? -1 : 1);
    const sz = (pit.id.includes("south") ? 1 : -1) * (r + 0.45);
    addMerged(g, [box(0.1, 2.0, 0.1, sx, 1.0, sz)], mats.steel, `${pit.id} post`);
    const board = new THREE.Mesh(new THREE.BoxGeometry(1.5, 0.85, 0.08), signPit);
    board.position.set(sx, 2.15, sz);
    board.rotation.y = (rnd() - 0.5) * 0.5;
    board.name = `${pit.id} sign`;
    g.add(board);
    noShadow(board);
  }

  /* -------------------------------------------------------- the coasters */

  const outer = new THREE.Group();
  outer.name = "outer coasters";
  root.add(outer);

  const trains = [];

  COASTERS.forEach((site, ci) => {
    const g = new THREE.Group();
    g.name = `coaster-${site.id}`;
    outer.add(g);
    const rndC = seeded(9100 + ci * 17);
    const N = 96;
    const pts = [];
    for (let i = 0; i <= N; i++) pts.push(coasterPoint(site, i / N));

    const neonA = ci === 0 ? mats.neonCyan : mats.uvLime;
    const neonB = ci === 0 ? mats.neonPink : mats.uvViolet;
    const steel = [];
    const railA = [];
    const railB = [];
    const ties = [];

    const sideAt = (i) => {
      const a = pts[i % N];
      const b = pts[(i + 1) % N];
      const tx = b.x - a.x;
      const tz = b.z - a.z;
      const len = Math.hypot(tx, tz) || 1;
      return { x: -tz / len, z: tx / len, tx: tx / len, tz: tz / len };
    };

    for (let i = 0; i < N; i++) {
      const a = pts[i];
      const b = pts[i + 1];
      const sa = sideAt(i);
      const sb = sideAt((i + 1) % N);
      const gauge = 0.44;
      const aL = V(a.x + sa.x * gauge, a.y, a.z + sa.z * gauge);
      const bL = V(b.x + sb.x * gauge, b.y, b.z + sb.z * gauge);
      const aR = V(a.x - sa.x * gauge, a.y, a.z - sa.z * gauge);
      const bR = V(b.x - sb.x * gauge, b.y, b.z - sb.z * gauge);
      railA.push(strut(aL, bL, 0.13, 0.13));
      railB.push(strut(aR, bR, 0.13, 0.13));
      // spine under the track
      steel.push(strut(V(a.x, a.y - 0.26, a.z), V(b.x, b.y - 0.26, b.z), 0.2, 0.16));
      if (i % 2 === 0) {
        ties.push(strut(V(aL.x, a.y - 0.08, aL.z), V(aR.x, a.y - 0.08, aR.z), 0.09, 0.09));
      }
      if (i % 6 === 0 && a.y > 2.9) {
        steel.push(strut(V(a.x, 0.12, a.z), V(a.x, a.y - 0.3, a.z), 0.28, 0.28));
        steel.push(strut(V(a.x + sa.tx * 1.9, 0.12, a.z + sa.tz * 1.9), V(a.x, a.y * 0.62, a.z), 0.14, 0.14));
      }
    }
    addMerged(g, steel, mats.steel, `coaster ${site.id} steel`);
    addMerged(g, ties, mats.steel, `coaster ${site.id} ties`);
    addMerged(g, railA, neonA, `coaster ${site.id} rail A`).castShadow = false;
    addMerged(g, railB, neonB, `coaster ${site.id} rail B`).castShadow = false;

    // station platform at the lowest point of the loop
    let low = 0;
    for (let i = 1; i < N; i++) if (pts[i].y < pts[low].y) low = i;
    const base = pts[low];
    const bside = sideAt(low);
    const deckY = Math.max(base.y - 0.85, 1.0);
    const deck = [
      box(3.4, 0.34, 2.2, base.x - bside.x * 1.7, deckY, base.z - bside.z * 1.7, Math.atan2(-bside.tz, bside.tx)),
    ];
    addMerged(g, deck, mats.wood, `coaster ${site.id} station`);
    const stSteel = [
      box(0.2, deckY, 0.2, base.x - bside.x * 3.2, deckY / 2, base.z - bside.z * 3.2),
      box(0.2, deckY, 0.2, base.x - bside.x * 0.3, deckY / 2, base.z - bside.z * 0.3),
    ];
    addMerged(g, stSteel, mats.steel, `coaster ${site.id} station legs`);

    // billboard facing the yard, big enough to read over the wall
    const toYard = new THREE.Vector2(-site.x, -site.z).normalize();
    const byaw = Math.atan2(toYard.x, toYard.y);
    const bx = base.x - toYard.x * 4.2;
    const bz = base.z - toYard.y * 4.2;
    const signBoard = new THREE.Mesh(new THREE.BoxGeometry(9.5, 4.2, 0.22), coasterSigns[ci]);
    signBoard.position.set(bx, 6.4, bz);
    signBoard.rotation.y = byaw;
    signBoard.name = `coaster ${site.id} sign`;
    g.add(signBoard);
    noShadow(signBoard);
    const legs = [
      box(0.3, 8.6, 0.3, bx + Math.sin(byaw + Math.PI / 2) * 3.2, 4.3, bz + Math.cos(byaw + Math.PI / 2) * 3.2),
      box(0.3, 8.6, 0.3, bx - Math.sin(byaw + Math.PI / 2) * 3.2, 4.3, bz - Math.cos(byaw + Math.PI / 2) * 3.2),
    ];
    addMerged(g, legs, mats.steel, `coaster ${site.id} sign legs`);
    const trim = new THREE.Mesh(new THREE.BoxGeometry(9.9, 0.16, 0.3), neonA);
    trim.position.set(bx, 8.55, bz);
    trim.rotation.y = byaw;
    trim.name = `coaster ${site.id} sign neon`;
    g.add(trim);
    trim.castShadow = false;

    // two trains of three cars, running the loop whole turns per 24 s
    const makeTrain = (phaseOffset) => {
      const train = new THREE.Group();
      train.name = `coaster ${site.id} train`;
      const dark = [];
      const shell = [];
      const lamps = [];
      const teeth = [];
      for (let c = 0; c < 3; c++) {
        const z = -c * 2.05;
        dark.push(box(0.92, 0.5, 1.8, 0, 0.32, z));
        shell.push(box(1.0, 0.14, 1.62, 0, 0.58, z));
        shell.push(box(0.16, 0.3, 1.7, 0.5, 0.42, z));
        if (c === 0) {
          lamps.push(box(0.2, 0.2, 0.12, 0.22, 0.48, 0.94));
          lamps.push(box(0.2, 0.2, 0.12, -0.22, 0.48, 0.94));
          // a bone skull on the nose of the lead car
          const sk = new THREE.SphereGeometry(0.22, 7, 5);
          sk.scale(1, 1.05, 0.9);
          sk.translate(0, 0.82, 0.35);
          teeth.push(sk);
        }
      }
      addMerged(train, dark, mats.uvDark, "train body").castShadow = false;
      addMerged(train, shell, neonB, "train shell").castShadow = false;
      addMerged(train, lamps, mats.lamp, "train lamps").castShadow = false;
      addMerged(train, teeth, mats.uvBone, "train skull").castShadow = false;
      outer.add(train);
      trains.push({ group: train, site, offset: phaseOffset });
    };
    makeTrain(0);
    makeTrain(0.5);
    void rndC;
  });

  /* --------------------------------------------------------- the motion */

  const gateState = { angle: 0 };
  let lastT = null;
  let wardenTilt = 0;

  motion?.addLive((t) => {
    const dt = lastT == null ? 0.016 : Math.min(Math.max(t - lastT, 0), 0.1);
    lastT = t;
    const now = Date.now();

    // after a seal the gate opens again by itself, as the puzzle says
    if (state.gateUnlocked && state.sealedUntil && now >= state.sealedUntil) {
      state.sealedUntil = 0;
      state.gateOpen = true;
      notify();
    }

    // the gate eases open or shut, with a short jolt when the teeth snap
    const target = state.gateOpen ? 1.82 : 0;
    gateState.angle += (target - gateState.angle) * Math.min(1, dt * 4.5);
    const snapAge = state.snapAtMs ? (now - state.snapAtMs) / 1000 : 9;
    const jolt = snapAge >= 0 && snapAge < 0.55 ? Math.sin(snapAge * 46) * 0.07 * (1 - snapAge / 0.55) : 0;
    leafLeft.rotation.y = -gateState.angle + jolt;
    leafRight.rotation.y = gateState.angle - jolt;
    teethBar.visible = state.gateUnlocked && now < state.sealedUntil;

    // the warden head leans with each hit, jolts, and falls when it breaks
    const wTarget = state.wardenSmashed ? 1.15 : Math.min(0.66, state.wardenHits * 0.22);
    wardenTilt += (wTarget - wardenTilt) * Math.min(1, dt * 6);
    const hitAge = state.wardenHitAtMs ? (now - state.wardenHitAtMs) / 1000 : 9;
    const wJig = hitAge >= 0 && hitAge < 0.35 ? Math.sin(hitAge * 60) * 0.08 * (1 - hitAge / 0.35) : 0;
    wardenGrp.rotation.z = wardenTilt + wJig;
    wardenGrp.position.y = state.wardenSmashed ? -0.5 * wardenTilt : 0;

    // Warden Morale: a panicked klown uses its action each turn to move to the
    // nearest exit; with no exit it attacks the nearest non-klown creature. It
    // repeats the DC 13 Wisdom save at the end of each of its turns (6 s) and
    // the panic ends after 1 minute or when a save succeeds.
    for (const k of klowns) {
      if (k.panickedUntil && now >= k.panickedUntil) {
        k.panickedUntil = 0;
        k.panicked = false;
        k.mode = null;
        k.pathIndex = 0;
        if (k.runYaw != null) k.baseYaw = k.runYaw;
      }
      if (k.panickedUntil > now && k.nextSaveAt && now >= k.nextSaveAt) {
        k.nextSaveAt = now + KLOWN_SPEC.turnSeconds * 1000;
        if (wardenSave(rollD20())) {
          k.panickedUntil = 0;
          k.panicked = false;
          k.mode = null;
          k.pathIndex = 0;
          if (k.runYaw != null) k.baseYaw = k.runYaw;
          notify();
        }
      }
      let moving = false;
      if (k.panickedUntil > now) {
        const mode = exitsAvailable ? "exit" : "attack";
        if (k.mode !== mode) {
          k.mode = mode;
          k.pathIndex = 0;
        }
        let goal = null;
        if (mode === "exit" && k.pathIndex < k.path.length) goal = k.path[k.pathIndex];
        else if (mode === "attack") goal = { x: viewer.x, z: viewer.z };
        if (goal) {
          const dx = goal.x - k.grp.position.x;
          const dz = goal.z - k.grp.position.z;
          const dist = Math.hypot(dx, dz);
          const reach = mode === "exit" ? 0.25 : 1.5;
          if (dist <= reach) {
            if (mode === "exit") {
              k.pathIndex += 1;
              if (k.pathIndex === k.path.length && k.runYaw != null) k.baseYaw = k.runYaw;
            } else {
              // no exit: attack the nearest non-klown creature with reckless abandon
              k.runYaw = -Math.atan2(dz, dx);
              k.grp.rotation.y = k.runYaw + Math.sin(t * 9 + k.phase) * 0.5;
              k.grp.position.y = 0.02 + Math.abs(Math.sin(t * 6 + k.phase)) * 0.5;
              moving = true;
            }
          } else {
            const step = Math.min(dist, dt * 2.6);
            k.grp.position.x += (dx / dist) * step;
            k.grp.position.z += (dz / dist) * step;
            k.runYaw = -Math.atan2(dz, dx);
            k.grp.rotation.y = k.runYaw;
            moving = true;
          }
        }
      }
      if (!moving) {
        const rattled = k.panickedUntil > now || state.wardenSmashed;
        const sway = rattled ? 0.55 : 0.28;
        const rate = rattled ? 3.2 : 0.8;
        k.grp.rotation.y = k.baseYaw + Math.sin(t * rate + k.phase) * sway;
        const hop = k.panickedUntil > now ? 0.16 : 0.07;
        const hopRate = k.panickedUntil > now ? 5.5 : 1.5;
        k.grp.position.y = 0.02 + Math.abs(Math.sin(t * hopRate + k.phase)) * hop;
      }
    }

    // the coaster trains run the loop, nose first, whole turns per loop
    for (const tr of trains) {
      const phase = (((t / 24) * tr.site.turns + tr.offset) % 1 + 1) % 1;
      const p = coasterPoint(tr.site, phase);
      const pn = coasterPoint(tr.site, phase + 0.006);
      tr.group.position.set(p.x, p.y + 0.12, p.z);
      tr.group.lookAt(pn.x, pn.y + 0.12, pn.z);
    }
  });

  /* ------------------------------------------------------------ the state */

  const state = {
    hasKey: false,
    gateUnlocked: false,
    gateOpen: false,
    pickedAt: null,
    riddleSolved: false,
    lockedUntil: 0,
    sealedUntil: 0,
    snapAtMs: 0,
    wardenSmashed: false,
    wardenHp: WARDEN_HEAD.hp,
    wardenHits: 0,
    wardenSwings: 0,
    wardenHitAtMs: 0,
    attempts: 0,
  };
  let onChange = null;
  let roller = Math.random;
  let exitsAvailable = true;
  const viewer = new THREE.Vector3(gate.x, 0, z0 - 6);
  const notify = () => {
    if (onChange) onChange();
  };
  const nowMs = () => Date.now();
  const rollD20 = () => 1 + Math.floor(roller() * 20);
  const trap = () => {
    state.attempts += 1;
    state.lockedUntil = nowMs() + GATE_PUZZLE.lockoutMs;
    state.snapAtMs = nowMs();
    notify();
  };
  function gateStatus() {
    const now = nowMs();
    if (!state.gateUnlocked) return now < state.lockedUntil ? "sulking" : "locked";
    if (now < state.sealedUntil) return "sealed";
    return state.gateOpen ? "open" : "closed";
  }
  function answerGate(answer) {
    if (state.gateUnlocked) return "already";
    if (nowMs() < state.lockedUntil) return "sulking";
    if (answer !== GATE_PUZZLE.answer) {
      trap();
      return "wrong";
    }
    if (!state.hasKey) return "need-key";
    state.riddleSolved = true;
    state.gateUnlocked = true;
    state.gateOpen = true;
    lockGrp.visible = false;
    stashGrp.visible = true;
    notify();
    return "open";
  }
  function pickGate() {
    if (state.gateUnlocked) return "already";
    if (nowMs() < state.lockedUntil) return "sulking";
    trap();
    return "trapped";
  }
  function clickGate() {
    if (!state.gateUnlocked) return nowMs() < state.lockedUntil ? "sulking" : "riddle";
    const now = nowMs();
    if (now < state.sealedUntil) return "sealed";
    if (state.gateOpen) {
      // the second-click routine: the leaves snap shut, teeth bar the gate and
      // the klown faces honk; it stays sealed for 10 minutes
      state.gateOpen = false;
      state.sealedUntil = now + GATE_PUZZLE.sealMs;
      state.snapAtMs = now;
      notify();
      return "snap";
    }
    state.gateOpen = true;
    notify();
    return "open";
  }
  function toggleGate() {
    return clickGate();
  }
  function hitWarden() {
    if (state.wardenSmashed) {
      return {
        result: "broken",
        already: true,
        hp: 0,
        maxHp: WARDEN_HEAD.hp,
        hits: state.wardenHits,
        broken: true,
        saves: [],
        panicked: 0,
        total: klowns.length,
      };
    }
    const now = nowMs();
    state.wardenSwings += 1;
    // each click is a d20 attack against AC 12: a miss deals no damage and
    // triggers no Warden Morale save
    const attack = rollD20();
    if (!wardenAttackHits(attack)) {
      return {
        result: "miss",
        already: false,
        attack,
        ac: WARDEN_HEAD.ac,
        hp: state.wardenHp,
        maxHp: WARDEN_HEAD.hp,
        hits: state.wardenHits,
        broken: false,
        saves: [],
        panicked: 0,
        total: klowns.length,
      };
    }
    state.wardenHits += 1;
    state.wardenHp = Math.max(0, state.wardenHp - WARDEN_HEAD.hitDamage);
    const broken = state.wardenHp <= 0;
    state.wardenSmashed = broken;
    state.wardenHitAtMs = now;
    // Warden Morale: every klown that can see or hear the head makes a DC 13
    // Wisdom save or panics for 1 minute (it repeats the save each turn).
    const saves = [];
    let panicked = 0;
    const wx = WX;
    const wz = WZ + 2.7;
    for (const k of klowns) {
      const dist = Math.hypot(k.grp.position.x - wx, k.grp.position.z - wz);
      if (dist > KLOWN_SPEC.senseRange) continue;
      const roll = rollD20();
      const saved = wardenSave(roll);
      saves.push({ name: k.grp.name, roll, total: roll + KLOWN_SPEC.wisSaveBonus, saved });
      if (!saved) {
        k.panickedUntil = now + KLOWN_SPEC.panicSeconds * 1000;
        k.nextSaveAt = now + KLOWN_SPEC.turnSeconds * 1000;
        k.panicked = true;
        k.mode = null;
        k.pathIndex = 0;
        const nearest = KEEP_EXITS.map((path) => ({
          path,
          d: Math.hypot(k.grp.position.x - path[0].x, k.grp.position.z - path[0].z),
        })).sort((a, b) => a.d - b.d)[0];
        k.path = nearest.path;
        panicked += 1;
      }
    }
    notify();
    return {
      result: broken ? "broken" : "hit",
      already: false,
      attack,
      ac: WARDEN_HEAD.ac,
      hp: state.wardenHp,
      maxHp: WARDEN_HEAD.hp,
      hits: state.wardenHits,
      broken,
      saves,
      panicked,
      total: klowns.length,
    };
  }
  function smashWarden() {
    const before = state.wardenSmashed;
    const res = hitWarden();
    return !before && res.broken;
  }
  function klownStatus() {
    const now = nowMs();
    return klowns.map((k) => ({
      name: k.grp.name,
      x: +k.grp.position.x.toFixed(2),
      z: +k.grp.position.z.toFixed(2),
      panicked: k.panickedUntil > now,
      panicLeftMs: Math.max(0, k.panickedUntil - now),
      nextSaveInMs: k.panickedUntil > now && k.nextSaveAt ? Math.max(0, k.nextSaveAt - now) : 0,
      mode: k.mode,
      pathIndex: k.pathIndex,
    }));
  }

  return {
    state,
    pickKey() {
      if (state.hasKey) return false;
      state.hasKey = true;
      keyGrp.visible = false;
      notify();
      return true;
    },
    toggleGate,
    clickGate,
    answerGate,
    pickGate,
    gateStatus,
    hitWarden,
    smashWarden,
    klownStatus,
    setViewer(pos) {
      viewer.set(pos.x, 0, pos.z);
    },
    setExitsAvailable(open) {
      exitsAvailable = !!open;
    },
    setRoller(fn) {
      roller = typeof fn === "function" ? fn : Math.random;
    },
    set onChange(fn) {
      onChange = fn;
    },
    get onChange() {
      return onChange;
    },
    gateGroup: gateGrp,
    keyGroup: keyGrp,
    klownGroup: klownGrp,
    wardenGroup: wardenGrp,
    teacupGroup: teaRoot,
    stashGroup: stashGrp,
    teethBar,
    info: {
      keep: { x: WX, z: WZ, w: WW, d: WD, wallH: WH },
      gate: WARD.gate,
      doors: WARD.doors,
      key: WARD.key,
      teacup: { x: TEACUP.x, z: TEACUP.z, yaw: TEACUP.yaw, groundR: TEACUP.groundR },
      klowns: klowns.length,
      klownHeights: KLOWN_SPEC.heights.slice(),
      wardenHead: WARDEN_HEAD,
      morale: {
        dc: KLOWN_SPEC.moraleDC,
        wisSaveBonus: KLOWN_SPEC.wisSaveBonus,
        panicSeconds: KLOWN_SPEC.panicSeconds,
        turnSeconds: KLOWN_SPEC.turnSeconds,
        senseRange: KLOWN_SPEC.senseRange,
      },
      pits: PITS.length,
      coasters: COASTERS.length,
      trains: trains.length,
      riddle: GATE_PUZZLE.riddle,
      answer: GATE_PUZZLE.answer,
    },
  };
}

export function klownHead(mats, putFn, px, py, pz, scale, yaw, pal, deadEye = 0) {
    const m = new THREE.Matrix4().makeRotationY(yaw);
    m.multiply(new THREE.Matrix4().makeScale(scale, scale, scale));
    m.setPosition(px, py, pz);
    const add = (mat, geo) => putFn(mat, geo.applyMatrix4(m));

    const skull = new THREE.SphereGeometry(0.44, 10, 8);
    skull.scale(0.98, 1.06, 0.94);
    skull.translate(0, 2.48, 0);
    add(mats.uvBone, skull);
    for (const sd of [-1, 1]) {
      // a deep black socket, with a cyan eye pin (or a dead eye on the gate head)
      add(mats.trim, box(0.15, 0.28, 0.27, 0.35, 2.56, sd * 0.2));
      if (sd === deadEye) add(mats.uvDark, box(0.07, 0.08, 0.13, 0.42, 2.55, sd * 0.2));
      else add(mats.uvCyan, box(0.07, 0.09, 0.09, 0.42, 2.55, sd * 0.2));
      add(pal, box(0.07, 0.09, 0.3, 0.38, 2.72, sd * 0.19, 0, sd * 0.4, 0));
      add(pal, box(0.05, 0.32, 0.05, 0.4, 2.34, sd * 0.21));
    }
    const nose = new THREE.SphereGeometry(0.13, 6, 5);
    nose.translate(0.42, 2.4, 0);
    add(mats.uvOrange, nose);
    for (let i = 0; i <= 6; i++) {
      const t = -0.85 + (i / 6) * 1.7;
      const z = Math.sin(t) * 0.29;
      const y = 2.3 + (1 - Math.cos(t)) * 0.26;
      add(pal, box(0.08, 0.12, 0.14, 0.39, y, z));
      if (i === 1 || i === 5) {
        const fang = new THREE.ConeGeometry(0.05, 0.16, 4);
        fang.rotateX(Math.PI);
        fang.translate(0.41, y - 0.12, z);
        add(mats.uvBone, fang);
      }
    }
    const brim = new THREE.CylinderGeometry(0.34, 0.34, 0.05, 10);
    brim.translate(0, 2.88, 0);
    add(pal, brim);
    const hat = new THREE.ConeGeometry(0.3, 0.82, 8);
    hat.rotateZ(0.16);
    hat.translate(-0.06, 3.28, 0);
    add(pal, hat);
    const pom = new THREE.SphereGeometry(0.1, 6, 5);
    pom.translate(-0.2, 3.74, 0);
    add(mats.uvPink, pom);
    for (const sd of [-1, 1]) {
      const tuft = new THREE.ConeGeometry(0.09, 0.3, 5);
      tuft.rotateZ(sd * 1.15);
      tuft.translate(-0.06, 2.6, sd * 0.42);
      add(pal, tuft);
    }
  }

/**
 * The Tilted Teacup Exchange shop, built round a local origin so the park and
 * a new-level island both stand the same model. The cup mouth opens toward
 * local +z.
 */
export function buildTeacupShop(mats, klownHead, { motion } = {}) {
  const porcelain = new THREE.MeshStandardMaterial({
    color: 0xf2ece0,
    roughness: 0.3,
    metalness: 0.03,
    side: THREE.DoubleSide,
  });
  porcelain.name = "porcelain";
  const gilt = new THREE.MeshStandardMaterial({ color: 0xd8a33c, roughness: 0.34, metalness: 0.72 });
  gilt.name = "gilt";
  const signTea = new THREE.MeshBasicMaterial({
    map: signTexture({
      title: "TILTED TEACUP EXCHANGE",
      sub: 'MAGS "TEETH" VOLGRIN',
      colour: "#ff2fb4",
      icon: "eye",
      seed: 206,
    }),
    side: THREE.DoubleSide,
  });
  const noShadow = (mesh) => {
    if (mesh && mesh.material === signTea) mesh.castShadow = false;
    return mesh;
  };
  const teaRoot = new THREE.Group();
  teaRoot.name = TEACUP.id;
  {
    let ts = new Map();
    const tput = (mat, geo) => {
      if (!ts.has(mat)) ts.set(mat, []);
      ts.get(mat).push(geo);
    };
    const L = TEACUP.cupLen;
    const CR = TEACUP.cupR;
    const axisY = 0.34 + CR;
    const saucerZ = -0.5;

    // the chipped saucer: a wide flat dish with a raised gilt rim, a gap and a crack
    const saucer = new THREE.CylinderGeometry(TEACUP.saucerR, TEACUP.saucerR - 0.25, 0.36, 28, 1, true);
    saucer.translate(0, 0.18, saucerZ);
    tput(porcelain, saucer);
    const saucerFloor = new THREE.CylinderGeometry(TEACUP.saucerR - 0.25, TEACUP.saucerR - 0.25, 0.06, 28);
    saucerFloor.translate(0, 0.05, saucerZ);
    tput(porcelain, saucerFloor);
    const saucerRim = new THREE.TorusGeometry(TEACUP.saucerR - 0.1, 0.07, 6, 30, 5.45);
    saucerRim.rotateX(Math.PI / 2);
    saucerRim.rotateY(2.2);
    saucerRim.translate(0, 0.37, saucerZ);
    tput(gilt, saucerRim);
    // the chip in the saucer rim and a crack running in from it
    tput(mats.uvDark, box(1.15, 0.05, 0.24, -2.7, 0.375, saucerZ - 3.1, 0.72));
    tput(mats.uvDark, box(1.7, 0.05, 0.08, -1.6, 0.1, saucerZ - 2.2, 0.72));

    // the cup body: a lathe profile laid on its side, foot at the back, mouth at +z
    const profile = [
      [1.02, 0.0],
      [1.28, 0.06],
      [1.34, 0.36],
      [1.7, 0.72],
      [2.0, 1.4],
      [2.2, 2.2],
      [2.34, 3.0],
      [2.4, 3.9],
      [2.42, 4.9],
      [2.4, 5.75],
      [CR, L],
    ];
    const cup = new THREE.LatheGeometry(
      profile.map(([r, y]) => new THREE.Vector2(r * (CR / 2.42), y * (L / 6.4))),
      30,
    );
    cup.rotateX(Math.PI / 2);
    cup.translate(0, axisY, -L / 2);
    tput(porcelain, cup);
    const foot = new THREE.CircleGeometry(1.02, 20);
    foot.rotateY(Math.PI);
    foot.translate(0, axisY, -L / 2 - 0.002);
    tput(porcelain, foot);

    // a handle on the right side of the cup
    const handle = new THREE.TorusGeometry(1.0, 0.2, 8, 16, Math.PI);
    handle.rotateZ(-Math.PI / 2);
    handle.translate(CR - 0.05, axisY, -0.6);
    tput(porcelain, handle);

    // the gilt rim, with a missing chip at the top right
    const rim = new THREE.TorusGeometry(CR, 0.16, 8, 32, Math.PI * 1.83);
    rim.rotateZ(0.45);
    rim.translate(0, axisY, L / 2 + 0.02);
    tput(gilt, rim);

    // the crack running from the chipped rim down the top of the cup
    const radiusAt = (z) => {
      const y = Math.max(0, Math.min(L, z + L / 2));
      for (let i = 1; i < profile.length; i++) {
        if (y <= profile[i][1] * (L / 6.4)) {
          const [r0, y0] = profile[i - 1];
          const [r1, y1] = profile[i];
          const t = (y - y0 * (L / 6.4)) / ((y1 - y0) * (L / 6.4) || 1);
          return (r0 + (r1 - r0) * t) * (CR / 2.42);
        }
      }
      return CR;
    };
    const crack = [
      [0.32, L / 2 - 0.02],
      [0.12, 2.85],
      [0.36, 2.5],
      [0.14, 2.15],
      [0.4, 1.75],
      [0.2, 1.35],
      [0.46, 0.95],
      [0.28, 0.55],
    ];
    for (let i = 0; i < crack.length - 1; i++) {
      const [ax, az] = crack[i];
      const [bx, bz] = crack[i + 1];
      tput(
        mats.uvDark,
        strut(
          V(ax, axisY + radiusAt(az) + 0.02, az),
          V(bx, axisY + radiusAt(bz) + 0.02, bz),
          0.07,
          0.05,
        ),
      );
    }

    // tilted shelves inside the cup, on the right of the mouth, with paint bottles
    const BOTTLES = [mats.uvPink, mats.uvCyan, mats.uvLime, mats.uvOrange, mats.uvViolet];
    for (const [sy, sz, tilt] of [
      [1.55, 0.4, -0.24],
      [2.15, 1.05, 0.18],
      [1.85, 1.7, -0.3],
    ]) {
      tput(mats.wood, box(1.5, 0.1, 0.56, 0.85, sy, sz, -0.12, 0, tilt));
      for (let bi = 0; bi < 4; bi++) {
        const bx = 0.3 + bi * 0.34;
        const bh = 0.26 + ((bi * 3 + Math.round(sz * 10)) % 3) * 0.08;
        const bottle = new THREE.CylinderGeometry(0.1, 0.12, bh, 6);
        bottle.translate(bx, sy + 0.06 + bh / 2, sz);
        tput(BOTTLES[(bi + Math.round(sz * 7)) % BOTTLES.length], bottle);
      }
    }

    // the 12 ft (3.66 m) counter inside, with a bucket and pulley
    const CH = TEACUP.counterH;
    tput(mats.wood, box(1.4, CH, 0.5, -0.95, 0.4 + CH / 2, 2.35, 0.05));
    tput(mats.steel, box(1.5, 0.12, 0.6, -0.95, 0.4 + CH + 0.06, 2.35, 0.05));
    const pulley = new THREE.CylinderGeometry(0.14, 0.14, 0.08, 10);
    pulley.rotateZ(Math.PI / 2);
    pulley.translate(-0.95, 4.75, 2.75);
    tput(mats.steel, pulley);
    tput(mats.steel, strut(V(-0.95, 4.75, 3.1), V(-0.95, 4.75, 2.6), 0.06, 0.06));
    tput(mats.steel, strut(V(-0.95, 4.75, 2.62), V(-0.95, 4.5, 2.35), 0.035, 0.035));
    const bucket = new THREE.CylinderGeometry(0.22, 0.17, 0.32, 8, 1, true);
    bucket.translate(-0.95, 4.35, 2.35);
    tput(gilt, bucket);
    const bucketBase = new THREE.CircleGeometry(0.17, 8);
    bucketBase.rotateX(-Math.PI / 2);
    bucketBase.translate(-0.95, 4.19, 2.35);
    tput(gilt, bucketBase);

    // a 4 ft teaspoon door bar propped at the mouth, and a second on the saucer
    function teaspoon(x, y, z, ry, rz, len = TEACUP.spoonLen) {
      const m = new THREE.Matrix4().makeRotationY(ry).multiply(new THREE.Matrix4().makeRotationZ(rz)).setPosition(x, y, z);
      tput(gilt, strut(V(0, 0, 0), V(len * 0.72, 0, 0), 0.085, 0.085).applyMatrix4(m));
      const bowl = new THREE.SphereGeometry(0.13, 8, 6);
      bowl.scale(1.9, 0.45, 1.1);
      bowl.translate(len * 0.86, 0, 0);
      tput(gilt, bowl.applyMatrix4(m));
    }
    teaspoon(1.55, 0.8, 3.75, 0.35, 1.15);
    teaspoon(-1.7, 0.12, 4.4, 2.5, 0.08, 1.3);

    // chain-ladder from the saucer edge up to the rim lip
    const railA0 = V(-0.62, 0.25, 4.35);
    const railA1 = V(-0.62, 1.42, 3.32);
    const railB0 = V(0.62, 0.25, 4.35);
    const railB1 = V(0.62, 1.42, 3.32);
    tput(mats.steel, strut(railA0, railA1, 0.09, 0.09));
    tput(mats.steel, strut(railB0, railB1, 0.09, 0.09));
    for (let i = 1; i <= 4; i++) {
      const t = i / 5;
      const pt = (a, b) => V(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
      tput(mats.steel, strut(pt(railA0, railA1), pt(railB0, railB1), 0.06, 0.06));
    }

    // neon fungus on the saucer and the cup
    const fungus = [
      [-2.6, 0.42, 1.6, mats.uvLime],
      [2.5, 0.42, 1.2, mats.uvCyan],
      [3.2, 0.42, -0.6, mats.uvPink],
      [-3.2, 0.42, -1.5, mats.uvViolet],
      [1.6, 0.42, 3.4, mats.uvLime],
      [-1.4, 0.42, 3.6, mats.uvCyan],
      [-1.9, 3.9, -1.2, mats.uvLime],
      [1.8, 4.4, -1.6, mats.uvPink],
    ];
    for (const [fx, fy, fz, fm] of fungus) {
      for (let i = 0; i < 3; i++) {
        const cap = new THREE.SphereGeometry(0.16 - i * 0.03, 7, 5);
        cap.scale(1, 0.6, 1);
        cap.translate(fx + (i - 1) * 0.22, fy + (i === 1 ? 0.16 : 0), fz + ((i * 7) % 3 - 1) * 0.12);
        tput(fm, cap);
      }
    }

    // violet lanterns hung on wires at the mouth
    for (const [lx, ly, lz] of [
      [-1.5, 3.9, 3.5],
      [0.2, 4.3, 3.75],
      [1.55, 3.8, 3.45],
    ]) {
      tput(mats.steel, strut(V(lx, 5.1, 3.25), V(lx, ly + 0.25, lz), 0.025, 0.025));
      const lampBall = new THREE.SphereGeometry(0.2, 8, 6);
      lampBall.scale(1, 1.25, 1);
      lampBall.translate(lx, ly, lz);
      tput(mats.uvViolet, lampBall);
    }

    // narrow aisles outside: rusted ride-cars, busted mannequins and signs
    function rideCar(cx, cz, rot) {
      const m = new THREE.Matrix4().makeRotationY(rot).setPosition(cx, 0, cz);
      tput(mats.rustPlate, box(1.9, 0.7, 1.0, 0, 0.62, 0).applyMatrix4(m));
      tput(mats.rustPlate, box(1.0, 0.5, 0.92, -0.2, 1.22, 0).applyMatrix4(m));
      tput(mats.trim, box(0.42, 0.34, 0.94, -0.2, 1.24, 0).applyMatrix4(m));
      for (const sx of [-0.6, 0.62]) {
        for (const sz of [-0.52, 0.52]) {
          const wheel = new THREE.CylinderGeometry(0.26, 0.26, 0.14, 10);
          wheel.rotateX(Math.PI / 2);
          wheel.translate(sx, 0.28, sz);
          tput(mats.tire, wheel.applyMatrix4(m));
        }
      }
    }
    rideCar(-3.55, 2.35, 0.5);
    rideCar(3.6, 2.95, -0.7);
    function mannequin(mx, mz, lean, rot) {
      const m = new THREE.Matrix4().makeRotationY(rot).multiply(new THREE.Matrix4().makeRotationZ(lean)).setPosition(mx, 0, mz);
      tput(mats.rag, box(0.34, 0.9, 0.24, 0, 1.05, 0).applyMatrix4(m));
      const head = new THREE.SphereGeometry(0.19, 8, 6);
      head.translate(0, 1.7, 0);
      tput(porcelain, head.applyMatrix4(m));
      tput(mats.rustPlate, box(0.36, 0.5, 0.26, 0, 0.35, 0).applyMatrix4(m));
    }
    mannequin(-2.9, 3.95, 0.25, 0.4);
    mannequin(3.0, 4.35, -0.3, -0.8);

    // wind-up klown heads patrolling the aisles: each is its own group, so it
    // can turn slowly on its spot when a motion is passed in
    for (const [hi, [kx, kz, kyaw, kcol]] of [
      [-1.8, 4.7, 0.5, mats.uvOrange],
      [2.15, 4.6, -0.6, mats.uvLime],
    ].entries()) {
      let hs = new Map();
      const hput = (mat, geo) => {
        if (!hs.has(mat)) hs.set(mat, []);
        hs.get(mat).push(geo);
      };
      klownHead(mats, hput, kx, -0.62, kz, 0.5, kyaw, kcol);
      const keyBack = new THREE.Matrix4().makeRotationY(kyaw).setPosition(kx, 0.55, kz);
      hput(gilt, box(0.32, 0.05, 0.05, -0.22, 0, 0).applyMatrix4(keyBack));
      const windKey = new THREE.TorusGeometry(0.13, 0.035, 5, 10, Math.PI * 1.5);
      windKey.rotateY(Math.PI / 2);
      windKey.translate(-0.42, 0, 0);
      hput(gilt, windKey.applyMatrix4(keyBack));
      const headGrp = new THREE.Group();
      headGrp.name = `teacup-klown-${hi}`;
      headGrp.position.set(kx, 0, kz);
      for (const [mat, geoms] of hs) {
        geoms.forEach((g) => g.translate(-kx, 0, -kz));
        addMerged(headGrp, geoms, mat, `teacup klown ${mat.name || "part"}`);
      }
      teaRoot.add(headGrp);
      motion?.addSpin(headGrp, { turns: hi % 2 ? -1 : 1, phase: hi * 1.6 });
    }

    // the shop sign over the mouth, on two tall posts
    tput(mats.steel, box(0.2, 6.1, 0.2, -2.7, 3.05, 2.95));
    tput(mats.steel, box(0.2, 6.1, 0.2, 2.7, 3.05, 2.95));
    const board = new THREE.Mesh(new THREE.BoxGeometry(5.4, 2.0, 0.16), signTea);
    board.position.set(0, 6.25, 2.9);
    board.name = "teacup sign";
    teaRoot.add(board);
    noShadow(board);

    for (const [mat, geoms] of ts) {
      const mesh = addMerged(teaRoot, geoms, mat, `teacup ${mat.name || "part"}`);
      noShadow(mesh);
    }
  }

  return teaRoot;
}

