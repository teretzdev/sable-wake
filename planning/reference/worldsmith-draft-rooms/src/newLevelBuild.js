/**
 * The new level in 3D, built from the WorldSmith map and session.
 *
 * The ten map rooms become groups of buildings on islands in a spiked pit, so
 * a player cannot walk from one group to the next. Every link on the map is a
 * crossing: planks over the pit, funhouse tubes, a ribbed exit chute, spring
 * launch pads, or a short neon coaster track. Each island has a fence round it
 * with a door frame, a lintel and a room sign at every crossing.
 *
 * Nothing here touches the built park: `buildNewLevelGroup()` returns its own
 * group for `/new-level.html`.
 */
import * as THREE from "three";
import { OrbitControls } from "three/addons/controls/OrbitControls.js";
import { NEW_LEVEL, sceneById, roomSign, crossingFor } from "./newLevel.js";
import { makeMaterials } from "./materials.js";
import { buildGrandTop } from "./grandtop.js";
import { buildCrookedHouse } from "./funhouse.js";
import { buildShowTent } from "./showground.js";
import { buildTeacupShop, klownHead } from "./expansion.js";
import { duskSkyTexture, gritTexture } from "./textures.js";
import { Motion } from "./motion.js";

/** Metres per map pixel. */
export const SCALE = 0.11;
const OX = 610;
const OY = 960;
const PIT_Y = -2.6;
/** Room camera place relative to the room centre: metres out along the outward line, height, side offset, and aim height. */
const FOCUS = { aim: 6.6, side: 2.5, maxOut: 40 };

const SCENE_COLOUR = { 1: 0xffd24a, 2: 0xff8a3d, 3: 0x22e6ff, 4: 0xff2fb4, 5: 0xa6ff3d };
const SCENE_CSS = { 1: "#ffd24a", 2: "#ff8a3d", 3: "#22e6ff", 4: "#ff2fb4", 5: "#a6ff3d" };

function rngFor(seed) {
  let s = seed % 2147483647;
  if (s <= 0) s += 2147483646;
  return () => {
    s = (s * 16807) % 2147483647;
    return (s - 1) / 2147483646;
  };
}

const V = (x, y, z) => new THREE.Vector3(x, y, z);

/** Every room in world metres, from its pixel place on the map. */
export function layoutRooms() {
  return NEW_LEVEL.rooms.map((r) => {
    const wx = (r.x - OX) * SCALE;
    const wz = (r.y - OY) * SCALE;
    // a small inset creates a pit gap even where the map draws two rooms
    // sharing a wall (rooms 1 and 3)
    const hx = r.shape === "circle" ? r.r * SCALE - 0.4 : (r.w * SCALE) / 2 - 0.55;
    const hz = r.shape === "circle" ? r.r * SCALE - 0.4 : (r.h * SCALE) / 2 - 0.55;
    return { ...r, wx, wz, hx, hz };
  });
}

/** How far from the room centre its edge lies along a unit direction. */
function extentAlong(room, dx, dz) {
  if (room.shape === "circle") return room.hx;
  const tx = Math.abs(dx) > 1e-6 ? room.hx / Math.abs(dx) : Infinity;
  const tz = Math.abs(dz) > 1e-6 ? room.hz / Math.abs(dz) : Infinity;
  return Math.min(tx, tz);
}

/** The start and end points of every crossing, in world metres. */
export function layoutCrossings(rooms = layoutRooms()) {
  const byId = new Map(rooms.map((r) => [r.id, r]));
  return NEW_LEVEL.crossings.map((c) => {
    const a = byId.get(c.from);
    const b = byId.get(c.to);
    const dx = b.wx - a.wx;
    const dz = b.wz - a.wz;
    const dist = Math.hypot(dx, dz);
    const ux = dx / dist;
    const uz = dz / dist;
    const ra = extentAlong(a, ux, uz);
    const rb = extentAlong(b, -ux, -uz);
    const start = { x: a.wx + ux * ra, z: a.wz + uz * ra, y: 0 };
    const end = { x: b.wx - ux * rb, z: b.wz - uz * rb, y: 0 };
    return { ...c, ux, uz, start, end, gap: Math.hypot(end.x - start.x, end.z - start.z), a, b };
  });
}

/**
 * The outward line and room camera place for every room. The line starts at the
 * room's outward direction (away from the centre of the cluster) and turns, up
 * to 90 degrees either way, to the side with the most clear pit beside the
 * island, so the room camera never lands on a neighbour island. `dist` and `up`
 * are how far the camera stands out and how high it is.
 */
export function roomViews(rooms = layoutRooms()) {
  const cx = rooms.reduce((s, r) => s + r.wx, 0) / rooms.length;
  const cz = rooms.reduce((s, r) => s + r.wz, 0) / rooms.length;
  const views = new Map();
  for (const r of rooms) {
    const base = Math.atan2(r.wx - cx, r.wz - cz);
    let best = null;
    for (let deg = -90; deg <= 90; deg += 15) {
      const a = base + (deg * Math.PI) / 180;
      const ux = Math.sin(a);
      const uz = Math.cos(a);
      let clear = 60;
      for (let t = Math.max(r.hx, r.hz); t <= 60; t += 0.5) {
        const px = r.wx + ux * t;
        const pz = r.wz + uz * t;
        let hit = false;
        for (const o of rooms) {
          if (o === r) continue;
          if (o.shape === "circle") {
            if (Math.hypot(px - o.wx, pz - o.wz) < o.hx + 2.5) hit = true;
          } else if (Math.abs(px - o.wx) < o.hx + 2.5 && Math.abs(pz - o.wz) < o.hz + 2.5) hit = true;
          if (hit) break;
        }
        if (hit) {
          clear = t;
          break;
        }
      }
      const score = clear - 0.22 * Math.abs(deg);
      if (!best || score > best.score) best = { score, ux, uz, clear };
    }
    // the camera stands 20 metres of clear view past the board edge, so the
    // whole scene board (top at 15.3) and the fence foot both fit in the frame
    const edgeR = extentAlong(r, best.ux, best.uz) - 0.6;
    const dist = Math.min(FOCUS.maxOut, Math.max(14, Math.min(best.clear - 4, edgeR + 20)));
    views.set(r.id, { x: best.ux, z: best.uz, dist, up: FOCUS.aim + dist * 0.3, side: FOCUS.side, aim: FOCUS.aim });
  }
  return views;
}

/**
 * The path a traveller takes across one crossing, in world metres: eye height
 * over the planks, the launch arc of the spring pads, the inside of the tube
 * or chute, and a seat in the coaster train.
 */
export function crossingPath(c) {
  const S = c.start;
  const E = c.end;
  const mix = (t) => ({ x: S.x + (E.x - S.x) * t, z: S.z + (E.z - S.z) * t });
  const pts = [];
  if (c.kind === "plank") {
    // a low hop over the boards; short door-to-door walks hop higher so the camera
    // clears the door signs and shows the pit below
    const lift = c.gap < 3.5 ? 4.2 : 1.1;
    for (let i = 0; i <= 10; i++) {
      const t = i / 10;
      const p = mix(t);
      pts.push(V(p.x, 2.6 + Math.sin(t * Math.PI) * lift, p.z));
    }
  } else if (c.kind === "spring") {
    for (let i = 0; i <= 10; i++) {
      const t = i / 10;
      const p = mix(t);
      pts.push(V(p.x, 1.4 + Math.pow(Math.sin(t * Math.PI), 0.8) * 4.6, p.z));
    }
  } else if (c.kind === "slide" || c.kind === "chute") {
    const arc = c.kind === "slide" ? 2.6 : 1.2;
    const a = mix(0.28);
    const m = mix(0.5);
    const b = mix(0.72);
    pts.push(V(S.x, 0.55, S.z), V(a.x, arc * 0.8, a.z), V(m.x, arc, m.z), V(b.x, arc * 0.8, b.z), V(E.x, 0.55, E.z));
  } else {
    for (let i = 0; i <= 16; i++) {
      const t = i / 16;
      const p = mix(t);
      pts.push(V(p.x, 1.6 + Math.sin(Math.min(1, Math.max(0, t)) * Math.PI) * 4.6, p.z));
    }
  }
  return new THREE.CatmullRomCurve3(pts);
}

export const KIND_WORD = { plank: "PLANKS", spring: "SPRING PADS", slide: "TUBE", chute: "CHUTE", coaster: "COASTER" };
export const KIND_CSS = { plank: "#e09a52", spring: "#ffd66b", slide: "#22e6ff", chute: "#d6cff0", coaster: "#ff2fb4" };

function wrapLines(ctx, text, maxWidth) {
  const words = String(text).split(/\s+/);
  const lines = [];
  let line = "";
  for (const w of words) {
    const test = line ? `${line} ${w}` : w;
    if (ctx.measureText(test).width > maxWidth && line) {
      lines.push(line);
      line = w;
    } else line = test;
  }
  if (line) lines.push(line);
  return lines;
}

/** A large board for one island: the scene name and its objective. */
function sceneBoardTexture(sign) {
  const canvas = document.createElement("canvas");
  canvas.width = 1024;
  canvas.height = 512;
  const ctx = canvas.getContext("2d");
  const colour = SCENE_CSS[sign.colour];
  ctx.fillStyle = "#0d0a16";
  ctx.fillRect(0, 0, 1024, 512);
  ctx.strokeStyle = colour;
  ctx.lineWidth = 10;
  ctx.strokeRect(10, 10, 1004, 492);
  ctx.textAlign = "left";
  ctx.textBaseline = "top";
  ctx.fillStyle = colour;
  ctx.font = "bold 32px ui-monospace, Menlo, Consolas, monospace";
  ctx.fillText(`ROOM ${sign.room} · SCENE ${sign.scene}`, 42, 32);
  ctx.fillStyle = "#ffffff";
  ctx.font = "bold 54px Georgia, serif";
  let y = 80;
  for (const line of wrapLines(ctx, sign.title.toUpperCase(), 940).slice(0, 2)) {
    ctx.fillText(line, 42, y);
    y += 60;
  }
  ctx.fillStyle = colour;
  ctx.fillRect(42, y + 4, 940, 4);
  y += 26;
  ctx.fillStyle = "#ece6da";
  ctx.font = "33px Georgia, serif";
  for (const line of wrapLines(ctx, sign.objective, 940).slice(0, 4)) {
    ctx.fillText(line, 42, y);
    y += 40;
  }
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.anisotropy = 4;
  return tex;
}

/** A floating badge over a crossing: its kind, name and room pair. */
function crossingLabelTexture(c) {
  const canvas = document.createElement("canvas");
  canvas.width = 512;
  canvas.height = 192;
  const ctx = canvas.getContext("2d");
  ctx.fillStyle = "rgba(13, 10, 22, 0.9)";
  ctx.fillRect(0, 0, 512, 192);
  ctx.strokeStyle = KIND_CSS[c.kind];
  ctx.lineWidth = 9;
  ctx.strokeRect(5, 5, 502, 182);
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.fillStyle = KIND_CSS[c.kind];
  ctx.font = "bold 70px Georgia, serif";
  ctx.fillText(KIND_WORD[c.kind], 256, 76);
  ctx.fillStyle = "#ece6da";
  let size = 40;
  ctx.font = `bold ${size}px Georgia, serif`;
  const sub = `${c.name} · ${c.from}–${c.to}`;
  while (ctx.measureText(sub).width > 478 && size > 22) {
    size -= 2;
    ctx.font = `bold ${size}px Georgia, serif`;
  }
  ctx.fillText(sub, 256, 148);
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

function signTexture(text, sub, colour) {
  const canvas = document.createElement("canvas");
  canvas.width = 512;
  canvas.height = 160;
  const ctx = canvas.getContext("2d");
  ctx.fillStyle = "#100d18";
  ctx.fillRect(0, 0, 512, 160);
  ctx.strokeStyle = colour;
  ctx.lineWidth = 10;
  ctx.strokeRect(8, 8, 496, 144);
  // long lines shrink to fit the board, so no words are cut off at the edge
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.fillStyle = colour;
  let size = 62;
  ctx.font = `bold ${size}px Georgia, serif`;
  while (ctx.measureText(text).width > 464 && size > 22) {
    size -= 2;
    ctx.font = `bold ${size}px Georgia, serif`;
  }
  ctx.fillText(text, 256, 62);
  const line = sub.slice(0, 40);
  let subSize = 26;
  ctx.fillStyle = "#ece6da";
  ctx.font = `${subSize}px Georgia, serif`;
  while (ctx.measureText(line).width > 470 && subSize > 14) {
    subSize -= 1;
    ctx.font = `${subSize}px Georgia, serif`;
  }
  ctx.fillText(line, 256, 118);
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

/** Build the whole draft level. Returns the group and handles for selection. */
export function buildNewLevelGroup() {
  const root = new THREE.Group();
  root.name = "worldsmith-new-level";
  const rooms = layoutRooms();
  const byId = new Map(rooms.map((r) => [r.id, r]));
  const crossings = layoutCrossings(rooms);
  // outward line for every island: the landmarks, boards and doors face along
  // it, and the room camera stands on it, so they share one open direction
  const views = roomViews(rooms);
  const outward = (room) => views.get(room.id);

  const platformMat = new THREE.MeshStandardMaterial({ map: gritTexture(31, 3), color: 0x6f6988, roughness: 0.94, metalness: 0.05 });
  const fenceMat = new THREE.MeshStandardMaterial({ color: 0x424854, roughness: 0.55, metalness: 0.45 });
  const woodMat = new THREE.MeshStandardMaterial({ color: 0x9a6a3c, roughness: 0.85 });
  const postMat = new THREE.MeshStandardMaterial({ color: 0x2f3540, roughness: 0.6, metalness: 0.4 });
  const spikeMat = new THREE.MeshStandardMaterial({ color: 0xd8cfb6, roughness: 0.6 });
  const pitMat = new THREE.MeshStandardMaterial({ map: gritTexture(53, 26), color: 0x1a1528, roughness: 1, metalness: 0 });
  const neon = (hex) => new THREE.MeshBasicMaterial({ color: hex });

  /* ------------------------------------------------------------- the pit */

  // the pit floor runs past the fog, so its far edge never shows a strip of sky
  const pit = new THREE.Mesh(new THREE.PlaneGeometry(900, 900), pitMat);
  pit.rotation.x = -Math.PI / 2;
  pit.position.y = PIT_Y;
  pit.name = "pit floor";
  root.add(pit);

  {
    const rnd = rngFor(4711);
    const geos = [];
    let made = 0;
    let tries = 0;
    while (made < 300 && tries < 4000) {
      tries += 1;
      const x = (rnd() - 0.5) * 92;
      const z = (rnd() - 0.5) * 118;
      let inside = false;
      for (const r of rooms) {
        const dx = Math.max(0, Math.abs(x - r.wx) - r.hx - 1.0);
        const dz = Math.max(0, Math.abs(z - r.wz) - r.hz - 1.0);
        if (Math.hypot(dx, dz) <= 0) {
          inside = true;
          break;
        }
        if (r.shape === "circle" && Math.hypot(x - r.wx, z - r.wz) < r.hx + 1.0) {
          inside = true;
          break;
        }
      }
      if (inside) continue;
      const h = 0.7 + rnd() * 1.5;
      const cone = new THREE.ConeGeometry(0.12 + rnd() * 0.2, h, 5);
      cone.rotateZ((rnd() - 0.5) * 0.25);
      cone.translate(x, PIT_Y + h / 2, z);
      geos.push(cone);
      made += 1;
    }
    const spikeGrp = new THREE.Group();
    spikeGrp.name = "pit spikes";
    for (const g of geos) spikeGrp.add(new THREE.Mesh(g, spikeMat));
    root.add(spikeGrp);
  }

  /* ------------------------------------------------------ plan the doors */

  const doorsByRoom = new Map(rooms.map((r) => [r.id, []]));
  for (const c of crossings) {
    doorsByRoom.get(c.from).push({ x: c.start.x, z: c.start.z, dx: c.ux, dz: c.uz, crossing: c, other: c.to });
    doorsByRoom.get(c.to).push({ x: c.end.x, z: c.end.z, dx: -c.ux, dz: -c.uz, crossing: c, other: c.from });
  }

  /* ---------------------------------------------------------- the rooms */

  // the park's own materials and textures, so the park models reused on the
  // islands (Grand Top, Crooked House, teacup shop, big top) look as they do
  // in the built park
  const parkMats = makeMaterials();
  // the park's looping motion, so the reused models and the big-top key move
  // on the islands as they do in the built park
  const motion = new Motion();

  const roomGroups = new Map();
  const crossingDots = new Map();
  const crossingLabels = new Map();

  for (const room of rooms) {
    const g = new THREE.Group();
    g.name = `room-${room.id}`;
    g.userData.roomId = room.id;
    root.add(g);
    roomGroups.set(room.id, g);
    const colour = SCENE_COLOUR[room.scene];
    const neonMat = neon(colour);
    const doors = doorsByRoom.get(room.id);

    // platform
    let plat;
    if (room.shape === "circle") {
      plat = new THREE.Mesh(new THREE.CylinderGeometry(room.hx, room.hx + 0.3, 1.0, 32), platformMat);
      plat.position.set(room.wx, -0.5, room.wz);
    } else {
      plat = new THREE.Mesh(new THREE.BoxGeometry(room.hx * 2, 1.0, room.hz * 2), platformMat);
      plat.position.set(room.wx, -0.5, room.wz);
    }
    plat.userData.roomId = room.id;
    plat.receiveShadow = true;
    g.add(plat);

    // neon rim round the platform top
    if (room.shape === "circle") {
      const rim = new THREE.Mesh(new THREE.TorusGeometry(room.hx - 0.08, 0.07, 6, 48), neonMat);
      rim.rotation.x = Math.PI / 2;
      rim.position.set(room.wx, 0.04, room.wz);
      g.add(rim);
    } else {
      for (const [w, d, ox, oz] of [
        [room.hx * 2, 0.1, 0, -room.hz + 0.05],
        [room.hx * 2, 0.1, 0, room.hz - 0.05],
        [0.1, room.hz * 2, -room.hx + 0.05, 0],
        [0.1, room.hz * 2, room.hx - 0.05, 0],
      ]) {
        const rim = new THREE.Mesh(new THREE.BoxGeometry(w, 0.06, d), neonMat);
        rim.position.set(room.wx + ox, 0.04, room.wz + oz);
        g.add(rim);
      }
    }

    // fence round the island, with a gap at every door
    addFence(g, room, doors, colour, { fenceMat, postMat, neonMat });

    // door frames and room signs
    for (const door of doors) {
      addDoor(g, room, door, colour, { postMat, neonMat });
    }

    // landmark: one clear feature on each island, with its front turned to
    // face away from the centre of the level
    const out = outward(room);
    const faceRy = Math.atan2(out.x, out.z);
    const before = g.children.length;
    addLandmarks(g, room, doors, { platformMat, woodMat }, parkMats, motion);
    if (Math.abs(faceRy) > 0.01) {
      const m = new THREE.Matrix4()
        .makeTranslation(room.wx, 0, room.wz)
        .multiply(new THREE.Matrix4().makeRotationY(faceRy))
        .multiply(new THREE.Matrix4().makeTranslation(-room.wx, 0, -room.wz));
      for (let i = before; i < g.children.length; i++) g.children[i].applyMatrix4(m);
    }

    // a scene board on two posts at the outward edge of the island: scene name
    // and objective, made of two back-to-back faces so it reads from any side.
    // It floats just above the landmark roofs, so it never sits in front of the
    // landmark, and it is small enough not to tower over the island.
    const sign = roomSign(room.id);
    const boardW = 6.8;
    const boardH = boardW / 2;
    const boardY = 13.6;
    const edgeR =
      room.shape === "circle"
        ? room.hx - 0.6
        : Math.min(room.hx / Math.max(0.25, Math.abs(out.x)), room.hz / Math.max(0.25, Math.abs(out.z))) - 0.6;
    const bx = room.wx + out.x * edgeR;
    const bz = room.wz + out.z * edgeR;
    const boardMat = new THREE.MeshBasicMaterial({ map: sceneBoardTexture(sign) });
    for (const flip of [0, Math.PI]) {
      const board = new THREE.Mesh(new THREE.PlaneGeometry(boardW, boardH), boardMat);
      const side = flip === 0 ? 0.07 : -0.07;
      board.position.set(bx + out.x * side, boardY, bz + out.z * side);
      board.rotation.y = faceRy + flip;
      board.name = `scene-board room ${room.id}`;
      board.userData.roomId = room.id;
      g.add(board);
    }
    const legH = boardY - boardH / 2;
    for (const sd of [-1, 1]) {
      const leg = new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.18, legH, 6), postMat);
      leg.position.set(
        bx + out.z * sd * (boardW / 2 - 0.15) - out.x * 0.25,
        legH / 2,
        bz - out.x * sd * (boardW / 2 - 0.15) - out.z * 0.25,
      );
      leg.userData.roomId = room.id;
      g.add(leg);
    }
  }

  /* ------------------------------------------------------- the crossings */

  for (const c of crossings) {
    const g = new THREE.Group();
    g.name = `crossing-${c.id}`;
    g.userData.crossingId = c.id;
    root.add(g);
    const colour = SCENE_COLOUR[c.a.scene];
    const ctx = { woodMat, postMat, neon, colour };
    g.userData.crossingId = c.id;
    g.userData.kind = c.kind;
    if (c.kind === "plank") addPlank(g, c, ctx);
    else if (c.kind === "spring") addSpring(g, c, ctx);
    else if (c.kind === "slide") addSlide(g, c, ctx, 2.6, 1.15);
    else if (c.kind === "chute") addSlide(g, c, ctx, 1.2, 1.05, true);
    else if (c.kind === "coaster") addCoaster(g, c, ctx);

    // guide dots along the crossing, shown when either end room is selected
    const path = crossingPath(c);
    const dots = new THREE.Group();
    dots.name = `crossing-dots-${c.id}`;
    dots.visible = false;
    const dotMat = new THREE.MeshBasicMaterial({ color: 0xfff2a8 });
    const inside = c.kind === "slide" || c.kind === "chute";
    const dotCount = c.kind === "plank" ? 9 : 15;
    for (let i = 1; i < dotCount; i++) {
      const dot = new THREE.Mesh(new THREE.SphereGeometry(inside ? 0.4 : 0.36, 8, 6), dotMat);
      dot.position.copy(path.getPointAt(i / dotCount));
      // tubes hide their centre from outside, so their dots ride above the roof
      if (inside) dot.position.y += 1.45;
      dots.add(dot);
    }
    g.add(dots);
    crossingDots.set(c.id, dots);

    // a floating badge over the crossing: kind, name and room pair
    const mid = between(c, 0.5);
    // each badge sits a little above its own crossing, clear of the landmark
    // roofs and the scene boards
    const labelY = { plank: 4.6, spring: 8.4, slide: 7.2, chute: 6.8, coaster: 9.4 }[c.kind] || 5;
    const label = new THREE.Sprite(
      new THREE.SpriteMaterial({ map: crossingLabelTexture(c), transparent: true, depthWrite: false }),
    );
    label.position.set(mid.x, labelY, mid.z);
    label.scale.set(4.8, 1.8, 1);
    label.name = `crossing-label ${c.id}`;
    g.add(label);
    crossingLabels.set(c.id, label);
  }

  // verify every room's board sign uses its scene title and objective
  for (const r of rooms) {
    const sign = roomSign(r.id);
    const scene = sceneById(r.scene);
    if (sign.title !== scene.title || sign.objective !== scene.objective) {
      throw new Error(`room ${r.id} sign does not match scene ${r.scene}`);
    }
    crossingFor(r.id, r.links[0]);
  }

  // every solid lit mesh casts and takes shadows; boards, neon, labels and the
  // pit floor do not
  root.traverse((o) => {
    if (!o.isMesh || !o.material || !o.material.isMeshStandardMaterial) return;
    o.castShadow = true;
    o.receiveShadow = true;
  });

  return { root, rooms: roomGroups, crossings, crossingDots, crossingLabels, motion, sceneColours: SCENE_CSS, roomColours: SCENE_CSS };
}

/* ---------------------------------------------------------------- fences */

function addFence(g, room, doors, colour, mats) {
  const { fenceMat, postMat, neonMat } = mats;
  const H = 1.75;
  const R = 1.9;
  const post = (x, y, z, h = H + 0.15, r = 0.08) => {
    const m = new THREE.Mesh(new THREE.CylinderGeometry(r, r, h, 6), postMat);
    m.position.set(x, y + h / 2, z);
    g.add(m);
  };
  const rail = (ax, az, bx, bz, y, r = 0.045) => {
    const len = Math.hypot(bx - ax, bz - az);
    if (len < 0.2) return;
    const m = new THREE.Mesh(new THREE.BoxGeometry(len, r * 2, r * 2), fenceMat);
    m.position.set((ax + bx) / 2, y, (az + bz) / 2);
    m.rotation.y = Math.atan2(-(bz - az), bx - ax);
    g.add(m);
  };

  if (room.shape === "circle") {
    const gaps = doors
      .map((d) => ({ a: Math.atan2(d.dz, d.dx), w: 2.2 / room.hx }))
      .sort((p, q) => p.a - q.a);
    // rails as arcs between the gaps
    const rr = room.hx - 0.15;
    if (!gaps.length) arcs(0, Math.PI * 2);
    else {
      for (let i = 0; i < gaps.length; i++) {
        const a0 = gaps[i].a + gaps[i].w;
        const a1 = gaps[(i + 1) % gaps.length].a - gaps[(i + 1) % gaps.length].w + (i + 1 === gaps.length ? Math.PI * 2 : 0);
        arcs(a0, a1);
      }
    }
    function arcs(a0, a1) {
      if (a1 - a0 < 0.05) return;
      for (const y of [0.45, 0.95, 1.45]) {
        const arc = new THREE.Mesh(new THREE.TorusGeometry(rr, 0.045, 4, 28, a1 - a0), fenceMat);
        arc.rotation.x = Math.PI / 2;
        arc.rotation.z = a0;
        arc.position.set(room.wx, y, room.wz);
        // TorusGeometry lies in XY; after rotateX the arc starts at angle a0 in XZ
        arc.rotation.set(Math.PI / 2, 0, 0);
        arc.rotateOnWorldAxis(new THREE.Vector3(0, 1, 0), -a0);
        g.add(arc);
      }
      const count = Math.max(1, Math.round(((a1 - a0) * rr) / 2.1));
      for (let i = 0; i <= count; i++) {
        const a = a0 + ((a1 - a0) * i) / count;
        post(room.wx + Math.cos(a) * rr, 0, room.wz + Math.sin(a) * rr);
      }
    }
    // a brighter band at the top of the fence
    if (!gaps.length) arcsNeon(0, Math.PI * 2);
    else {
      for (let i = 0; i < gaps.length; i++) {
        const a0 = gaps[i].a + gaps[i].w;
        const a1 = gaps[(i + 1) % gaps.length].a - gaps[(i + 1) % gaps.length].w + (i + 1 === gaps.length ? Math.PI * 2 : 0);
        arcsNeon(a0, a1);
      }
    }
    function arcsNeon(a0, a1) {
      if (a1 - a0 < 0.05) return;
      const arc = new THREE.Mesh(new THREE.TorusGeometry(rr, 0.03, 4, 28, a1 - a0), neonMat);
      arc.rotation.set(Math.PI / 2, 0, 0);
      arc.rotateOnWorldAxis(new THREE.Vector3(0, 1, 0), -a0);
      arc.position.set(room.wx, H, room.wz);
      g.add(arc);
    }
    return;
  }

  // square island: four sides, each split round any door gap on it
  const sides = [
    { id: "n", alongX: true, fixed: -room.hz, from: -room.hx, to: room.hx },
    { id: "s", alongX: true, fixed: room.hz, from: -room.hx, to: room.hx },
    { id: "w", alongX: false, fixed: -room.hx, from: -room.hz, to: room.hz },
    { id: "e", alongX: false, fixed: room.hx, from: -room.hz, to: room.hz },
  ];
  const inset = 0.16;
  for (const side of sides) {
    const gaps = [];
    for (const d of doors) {
      if (side.alongX) {
        if (Math.abs(d.z - (room.wz + side.fixed)) < 0.8) gaps.push(d.x - room.wx);
      } else if (Math.abs(d.x - (room.wx + side.fixed)) < 0.8) gaps.push(d.z - room.wz);
    }
    gaps.sort((p, q) => p - q);
    const runs = [];
    let cur = side.from;
    for (const gpos of gaps) {
      runs.push([cur, Math.min(gpos - 1.45, side.to)]);
      cur = Math.max(cur, gpos + 1.45);
    }
    runs.push([cur, side.to]);
    for (const [a, b] of runs) {
      if (b - a < 0.3) continue;
      const n = Math.max(1, Math.round((b - a) / 2.1));
      for (let i = 0; i <= n; i++) {
        const t = a + ((b - a) * i) / n;
        if (side.alongX) post(room.wx + t * (1 - inset / room.hx), 0, room.wz + side.fixed * (1 - inset / room.hz));
        else post(room.wx + side.fixed * (1 - inset / room.hx), 0, room.wz + t * (1 - inset / room.hz));
      }
      const f = 1 - inset / (side.alongX ? room.hx : room.hz);
      for (const y of [0.45, 0.95, 1.45]) {
        if (side.alongX) rail(room.wx + a * f, room.wz + side.fixed * f, room.wx + b * f, room.wz + side.fixed * f, y);
        else rail(room.wx + side.fixed * f, room.wz + a * f, room.wx + side.fixed * f, room.wz + b * f, y);
      }
      // neon top strip
      const len = b - a;
      const strip = new THREE.Mesh(new THREE.BoxGeometry(len, 0.05, 0.05), neonMat);
      if (side.alongX) strip.position.set(room.wx + ((a + b) / 2) * f, H, room.wz + side.fixed * f);
      else {
        strip.position.set(room.wx + side.fixed * f, H, room.wz + ((a + b) / 2) * f);
        strip.rotation.y = Math.PI / 2;
      }
      g.add(strip);
    }
  }
}

/* ------------------------------------------------------------ door frames */

function addDoor(g, room, door, colour, mats) {
  const { postMat, neonMat } = mats;
  const px = -door.dz;
  const pz = door.dx;
  const half = 1.5;
  for (const sd of [-1, 1]) {
    const post = new THREE.Mesh(new THREE.BoxGeometry(0.26, 2.7, 0.26), postMat);
    post.position.set(door.x + px * half * sd, 1.35, door.z + pz * half * sd);
    g.add(post);
    const strip = new THREE.Mesh(new THREE.BoxGeometry(0.09, 2.3, 0.09), neonMat);
    strip.position.set(door.x + px * half * sd * 1.06, 1.3, door.z + pz * half * sd * 1.06);
    g.add(strip);
  }
  const lintel = new THREE.Mesh(new THREE.BoxGeometry(0.32, 0.28, half * 2 + 0.5), postMat);
  lintel.position.set(door.x, 2.82, door.z);
  lintel.rotation.y = Math.atan2(door.dx, door.dz);
  g.add(lintel);

  // room sign over the door: two faces back to back, so the words read the
  // right way round from inside the island and from outside
  const tex = signTexture(`ROOM ${room.id}`, room.title, SCENE_CSS[room.scene]);
  const yaw = Math.atan2(door.dx, door.dz);
  for (const flip of [0, Math.PI]) {
    const board = new THREE.Mesh(
      new THREE.PlaneGeometry(3.4, 1.06),
      new THREE.MeshBasicMaterial({ map: tex }),
    );
    const off = flip === 0 ? 0.25 : 0.19;
    board.position.set(door.x + door.dx * off, 3.6, door.z + door.dz * off);
    board.rotation.y = yaw + flip;
    board.name = `sign room ${room.id}`;
    g.add(board);
  }
  const signPostA = new THREE.Mesh(new THREE.BoxGeometry(0.12, 1.0, 0.12), postMat);
  signPostA.position.set(door.x - px * 1.4, 2.95, door.z - pz * 1.4);
  g.add(signPostA);
  const signPostB = signPostA.clone();
  signPostB.position.set(door.x + px * 1.4, 2.95, door.z + pz * 1.4);
  g.add(signPostB);
}

/* -------------------------------------------------------------- landmarks */

/**
 * One clear landmark on every island, taken from the session, so each group
 * reads at a glance from the overview: the north gate arch, the three dark
 * tents, the fighting bowl under the Grand Top, the Crooked House, the
 * tilted teacup, the spiked pits, the Klownlock Gate mouth, the Showground
 * Big Top with the key, the Keep exit chute and the Klown Keep with the lime
 * warden head. Small side stalls only fill the edges.
 */
function addLandmarks(g, room, doors, mats, parkMats, motion) {
  const neonMat = new THREE.MeshBasicMaterial({ color: SCENE_COLOUR[room.scene] });
  // the park's own textured steel for the iron, and a dark version of it for
  // the keep walls, so the non-park landmarks match the park's metal response
  const iron = parkMats.steel;
  const dark = parkMats.steel.clone();
  dark.color.set(0x2a2632);
  dark.roughness = 0.7;
  dark.metalness = 0.35;
  // tinted canvas cloth for the dark tents, with the park's canvas weave
  const cloth = (hex) => {
    const m = parkMats.canvas.clone();
    m.color.set(hex);
    return m;
  };
  const cream = new THREE.MeshStandardMaterial({ color: 0xf2ece0, roughness: 0.45, side: THREE.DoubleSide });
  const bone = new THREE.MeshStandardMaterial({ color: 0xe8e0cc, roughness: 0.6 });
  const pink = new THREE.MeshStandardMaterial({ color: 0xff2fb4, roughness: 0.42, side: THREE.DoubleSide });
  const cyan = new THREE.MeshStandardMaterial({ color: 0x22e6ff, roughness: 0.42, side: THREE.DoubleSide });
  const orange = new THREE.MeshStandardMaterial({ color: 0xff8a3d, roughness: 0.42, side: THREE.DoubleSide });
  const lime = new THREE.MeshStandardMaterial({ color: 0xa6ff3d, emissive: 0x365a00, roughness: 0.45 });
  const black = new THREE.MeshBasicMaterial({ color: 0x05050b });
  const yellow = new THREE.MeshBasicMaterial({ color: 0xffe066 });
  const sand = new THREE.MeshStandardMaterial({ color: 0xd9b778, roughness: 0.9 });
  const WX = room.wx;
  const WZ = room.wz;

  const tag = (obj) => {
    obj.traverse((o) => {
      if (o.isMesh) o.userData.roomId = room.id;
    });
    return obj;
  };
  const add = (mesh, x, y, z, ry = 0) => {
    mesh.position.set(x, y, z);
    if (ry) mesh.rotation.y = ry;
    mesh.userData.roomId = room.id;
    g.add(mesh);
    return mesh;
  };
  const boxM = (w, h, d, mat, x, y, z, ry = 0) => add(new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat), x, y, z, ry);
  const cyl = (rt, rb, h, mat, x, y, z, seg = 14) => add(new THREE.Mesh(new THREE.CylinderGeometry(rt, rb, h, seg), mat), x, y, z);
  const ball = (r, mat, x, y, z, sx = 1, sy = 1, sz = 1) => {
    const m = add(new THREE.Mesh(new THREE.SphereGeometry(r, 14, 10), mat), x, y, z);
    m.scale.set(sx, sy, sz);
    return m;
  };
  const cone = (r, h, mat, x, y, z, seg = 12) => add(new THREE.Mesh(new THREE.ConeGeometry(r, h, seg), mat), x, y, z);
  const ring = (r, tube, mat, x, y, z, flat = true) => {
    const m = add(new THREE.Mesh(new THREE.TorusGeometry(r, tube, 8, 28), mat), x, y, z);
    if (flat) m.rotation.x = Math.PI / 2;
    return m;
  };
  const sign = (text, sub, colour, w, x, y, z, ry = 0) =>
    add(
      new THREE.Mesh(new THREE.PlaneGeometry(w, w * (160 / 512)), new THREE.MeshBasicMaterial({ map: signTexture(text, sub, colour), side: THREE.DoubleSide })),
      x,
      y,
      z,
      ry,
    );
  const post = (x, z, h, r = 0.14, mat = iron) => cyl(r, r, h, mat, x, h / 2, z, 6);
  const flag = (x, y, z, mat, colour = 0xffffff) => {
    post(x, z, y, 0.06, iron);
    const f = add(new THREE.Mesh(new THREE.BoxGeometry(0.9, 0.5, 0.05), new THREE.MeshBasicMaterial({ color: colour })), x + 0.48, y - 0.3, z);
    f.userData.roomId = room.id;
    return f;
  };
  /** Put a model from a park builder on this island. */
  const parkModel = (obj, x, z, yaw = 0, scale = 1) => {
    obj.position.set(x, 0, z);
    obj.rotation.y = yaw;
    obj.scale.setScalar(scale);
    tag(obj);
    g.add(obj);
    return obj;
  };
  const stripes = (r, h, y, x, z, slices, matA, matB) => {
    for (let i = 0; i < slices; i++) {
      const geo = new THREE.ConeGeometry(r, h, 1, 1, true, (i / slices) * Math.PI * 2, (Math.PI * 2) / slices);
      add(new THREE.Mesh(geo, i % 2 ? matA : matB), x, y + h / 2, z);
    }
  };

  switch (room.id) {
    /* ---------------------------------------------------- 1 north gate */
    case 1: {
      // the north gate arch with its painted sign, flanked by ticket booths
      for (const sd of [-1, 1]) {
        boxM(1.5, 6.4, 1.7, iron, WX + sd * 4.0, 3.2, WZ - 2.2);
        boxM(0.14, 5.2, 0.16, neonMat, WX + sd * 3.2, 3.0, WZ - 1.32);
        // ticket booth
        boxM(2.4, 2.8, 2.4, mats.woodMat, WX + sd * 6.4, 1.4, WZ + 0.6);
        cone(2.1, 1.7, sd < 0 ? cyan : orange, WX + sd * 6.4, 3.65, WZ + 0.6, 4);
        boxM(1.2, 0.9, 0.08, yellow, WX + sd * 6.4, 1.9, WZ + 1.84);
        sign(sd < 0 ? "TICKETS" : "ENTRY", "keep your spleen inside", "#ffd24a", 2.2, WX + sd * 6.4, 4.9, WZ + 0.6);
      }
      boxM(10.4, 1.1, 1.9, iron, WX, 6.7, WZ - 2.2);
      boxM(10.8, 0.16, 2.0, neonMat, WX, 7.3, WZ - 2.2);
      // the gate sign sits low on the arch, clear of the scene board above it
      sign("WELCOME, WORTHLESS WANDERERS", "PLEASE REMAIN PANICKED", "#ffd24a", 8.2, WX, 7.7, WZ - 1.25);
      post(WX - 3.8, WZ - 1.25, 7.0, 0.12);
      post(WX + 3.8, WZ - 1.25, 7.0, 0.12);
      // the turnstile turned weapon rack
      for (const sd of [-1, 1]) cyl(0.12, 0.12, 1.5, iron, WX + sd * 1.3, 0.75, WZ + 1.4, 6);
      for (const y of [0.5, 0.95, 1.4]) boxM(2.9, 0.09, 0.09, iron, WX, y, WZ + 1.4);
      for (let i = 0; i < 4; i++) {
        const spear = boxM(0.08, 2.2, 0.08, mats.woodMat, WX - 0.9 + i * 0.6, 1.15, WZ + 1.55, 0);
        spear.rotation.z = 0.16;
      }
      break;
    }

    /* ------------------------------------------ 2 three dark tents */
    case 2: {
      const tents = [
        { x: WX - 3.7, z: WZ - 1.7, r: 2.9, mat: cloth(0x3fd9ff), name: "FORTUNE", sub: "fortuna stitch", colour: "#22e6ff" },
        { x: WX + 0.5, z: WZ + 2.3, r: 2.5, mat: cloth(0xff4fc0), name: "PRIZE", sub: "rigged games", colour: "#ff2fb4" },
        { x: WX + 4.3, z: WZ - 1.4, r: 2.7, mat: cloth(0xff9a4a), name: "REPAIR", sub: "illegal shortcuts", colour: "#ff8a3d" },
      ];
      for (const t of tents) {
        cyl(t.r, t.r * 1.04, 2.1, dark, t.x, 1.05, t.z, 20);
        cone(t.r * 1.16, t.r * 1.7, t.mat, t.x, 2.1 + (t.r * 1.7) / 2, t.z, 18);
        ring(t.r * 1.12, 0.07, neonMat, t.x, 2.16, t.z);
        ring(t.r * 0.5, 0.05, neonMat, t.x, 3.15, t.z);
        flag(t.x, 2.1 + t.r * 1.7 + 1.0, t.z, t.mat, SCENE_COLOUR[room.scene]);
        // dark door and the tent sign over it
        boxM(t.r * 0.62, 1.7, 0.14, black, t.x, 0.9, t.z + t.r * 0.96);
        sign(t.name, t.sub, t.colour, Math.min(3.4, t.r * 1.35), t.x, 2.5, t.z + t.r * 1.05);
      }
      // bunting between the tents
      for (let i = 0; i < 7; i++) {
        const m = add(new THREE.Mesh(new THREE.ConeGeometry(0.22, 0.45, 4), [cyan, pink, orange][i % 3]), WX - 5.2 + i * 1.65, 3.4 + Math.sin((i / 6) * Math.PI) * 0.5, WZ - 3.6 + Math.abs(i - 3) * 0.5);
        m.rotation.x = Math.PI;
      }
      break;
    }

    /* -------------------------------------- 3 fighting bowl + Grand Top */
    case 3: {
      const bx = WX;
      const bz = WZ - 0.6;
      // sand pit floor and three rising tiers of scrap benches
      cyl(3.6, 3.6, 0.3, sand, bx, 0.15, bz, 30);
      ring(3.7, 0.14, iron, bx, 0.34, bz);
      for (let i = 0; i < 3; i++) {
        const r = 4.5 + i * 1.05;
        const tier = add(new THREE.Mesh(new THREE.TorusGeometry(r, 0.34, 8, 40), iron), bx, 0.55 + i * 0.55, bz);
        tier.scale.z = 0.86;
        const glow = add(new THREE.Mesh(new THREE.TorusGeometry(r, 0.07, 6, 40), neonMat), bx, 0.9 + i * 0.55, bz);
        glow.rotation.x = Math.PI / 2;
        glow.scale.z = 0.86;
      }
      // the park's Grand Top: vortex roof, eight masts, ribbon rings and the
      // mirrored orb, scaled to stand over the island bowl
      const topHolder = new THREE.Group();
      buildGrandTop(topHolder, parkMats, { baseY: 0, x: 0, z: 0, motion });
      parkModel(topHolder.children[0], bx, bz, 0, 0.34);
      // the crowd slogan on the sand
      sign("HURT IS FUNNY FROM FAR AWAY", "the scrapring fighting bowl", "#ff8a3d", 6.2, bx, 1.4, bz + 5.1);
      post(bx - 2.6, bz + 5.1, 1.4, 0.08);
      post(bx + 2.6, bz + 5.1, 1.4, 0.08);
      break;
    }

    /* ------------------------------------------------ 4 crooked house */
    case 4: {
      // the park's Crooked House; it faces local +x and the outer rotation
      // turns it outward, so no extra sign in front of the painted face
      parkModel(buildCrookedHouse(parkMats, { motion }), WX, WZ - 0.8, 0, 0.72);
      break;
    }

    /* ----------------------------------------- 5 tilted teacup exchange */
    case 5: {
      // the park's Tilted Teacup Exchange: cracked porcelain cup on its chipped
      // saucer, gilt rim, chain-ladder, tall counter, teaspoon door bar, shop
      // sign and wind-up klown heads, at full park size with the mouth outward
      parkModel(buildTeacupShop(parkMats, klownHead, { motion }), WX, WZ - 0.4, 0, 1.15);
      break;
    }

    /* ----------------------------------------------- 6 spiked pits */
    case 6: {
      const rnd = rngFor(6006);
      const pits = [
        { x: WX - 3.8, z: WZ - 1.4, r: 1.8 },
        { x: WX + 0.6, z: WZ + 1.6, r: 2.1 },
        { x: WX + 4.4, z: WZ - 1.2, r: 1.6 },
      ];
      for (const p of pits) {
        cyl(p.r, p.r, 0.07, black, p.x, 0.05, p.z, 24);
        ring(p.r + 0.1, 0.14, new THREE.MeshBasicMaterial({ color: 0xff9a2e }), p.x, 0.1, p.z);
        // painted smiley on a torn tarp ring
        for (const sd of [-1, 1]) ball(0.16, black, p.x + sd * 0.55, 0.11, p.z + 0.3, 1, 0.25, 1);
        const smile = add(new THREE.Mesh(new THREE.TorusGeometry(0.62, 0.07, 5, 12, Math.PI), new THREE.MeshBasicMaterial({ color: 0xff9a2e })), p.x, 0.12, p.z + 0.38);
        smile.rotation.x = Math.PI / 2;
        smile.rotation.z = Math.PI;
        // bone spikes in the pit
        for (let i = 0; i < 8; i++) {
          const a = rnd() * Math.PI * 2;
          const rr = rnd() * p.r * 0.66;
          const h = 0.8 + rnd() * 0.9;
          const spike = cone(0.16, h, bone, p.x + Math.cos(a) * rr, 0.08 + h / 2, p.z + Math.sin(a) * rr, 5);
          spike.userData.roomId = room.id;
        }
      }
      sign("SPIKED PIT", "KEEP BACK · DC 13 DEX SAVE", "#ff9a2e", 4.6, WX, 4.2, WZ + 4.9);
      post(WX - 2.0, WZ + 4.9, 3.8, 0.11);
      post(WX + 2.0, WZ + 4.9, 3.8, 0.11);
      break;
    }

    /* ------------------------------------------ 7 the Klownlock Gate */
    case 7: {
      const GX = WX;
      const GZ = WZ + 0.4;
      // pillared gate with a huge painted mouth and rows of hinged teeth
      for (const sd of [-1, 1]) {
        boxM(1.5, 8.2, 1.7, iron, GX + sd * 4.3, 4.1, GZ - 0.4);
        boxM(0.14, 6.8, 0.16, neonMat, GX + sd * 3.5, 4.0, GZ + 0.48);
        cone(1.25, 1.5, pink, GX + sd * 4.3, 8.95, GZ - 0.4, 4);
      }
      // lips, dark throat and teeth
      const lips = add(new THREE.Mesh(new THREE.TorusGeometry(3.3, 0.62, 12, 44), pink), GX, 4.4, GZ + 0.6);
      lips.scale.set(1.05, 0.66, 1);
      const throat = add(new THREE.Mesh(new THREE.CircleGeometry(1, 32), black), GX, 4.4, GZ + 0.52);
      throat.scale.set(2.9, 1.55, 1);
      for (let i = 0; i < 7; i++) {
        const tx = -2.1 + i * 0.7;
        const topTooth = cone(0.24, 0.72, bone, GX + tx, 5.08, GZ + 0.86, 6);
        topTooth.rotation.x = Math.PI;
        cone(0.24, 0.72, bone, GX + tx, 3.72, GZ + 0.86, 6);
      }
      // yellow padlock in the middle of the bite
      boxM(0.95, 0.8, 0.28, yellow, GX, 3.75, GZ + 1.0);
      add(new THREE.Mesh(new THREE.TorusGeometry(0.3, 0.08, 6, 14, Math.PI), yellow), GX, 4.08, GZ + 1.0);
      // lintel sign
      sign("LAUGH TO ENTER. CRY TO REMAIN.", "THE KLOWNLOCK GATE · ANSWER: THE KEY", "#ff2fb4", 9.2, GX, 9.0, GZ + 0.4);
      post(GX - 4.6, GZ + 0.4, 8.4, 0.12);
      post(GX + 4.6, GZ + 0.4, 8.4, 0.12);
      // the shadowy keep towers seen behind the gate
      for (const [ox, oz, h, w] of [
        [-1.2, -4.4, 9.4, 2.8],
        [2.2, -5.0, 8.2, 2.4],
      ]) {
        boxM(w, h, w, dark, GX + ox, h / 2, WZ + oz);
        boxM(w + 0.1, 0.16, w + 0.1, neonMat, GX + ox, h - 0.8, WZ + oz);
        cone(w * 0.8, 1.8, dark, GX + ox, h + 0.9, WZ + oz, 4);
      }
      break;
    }

    /* ------------------------------------ 8 Showground Big Top + key */
    case 8: {
      const BX = WX - 1.2;
      const BZ = WZ - 2.0;
      // the park's Showground big top: striped roof, blacklight murals, scrap
      // patches, masts and guy ropes; porch faces local +x, outer rotation
      // turns it outward
      const tentGrp = buildShowTent(parkMats, { x: 0, z: 0, r: 7, eave: 4.2, peak: 11, seed: 11, face: 0, motion });
      parkModel(tentGrp, BX, BZ, 0, 0.9);
      // the oversized big-top key on a crate under a spotlight
      const KX = WX + 3.9;
      const KZ = WZ + 2.6;
      boxM(2.0, 1.15, 1.7, mats.woodMat, KX, 0.58, KZ);
      boxM(2.2, 0.12, 1.9, dark, KX, 1.2, KZ);
      const keyHolder = new THREE.Group();
      keyHolder.position.set(KX, 2.7, KZ);
      keyHolder.name = "big-top-key";
      const key = new THREE.Group();
      key.rotation.set(0.1, 0.35, 0.14);
      const kShaft = new THREE.Mesh(new THREE.BoxGeometry(4.4, 0.34, 0.38), yellow);
      const kToothA = new THREE.Mesh(new THREE.BoxGeometry(0.38, 1.05, 0.38), yellow);
      kToothA.position.set(1.6, -0.52, 0);
      const kToothB = new THREE.Mesh(new THREE.BoxGeometry(0.32, 0.7, 0.38), yellow);
      kToothB.position.set(1.02, -0.36, 0);
      const kBow = new THREE.Mesh(new THREE.TorusGeometry(0.86, 0.24, 8, 20), yellow);
      kBow.position.x = -2.3;
      key.add(kShaft, kToothA, kToothB, kBow);
      keyHolder.add(key);
      // the key turns slowly over its crate, as if hung on a invisible wire
      motion.addSpin(keyHolder, { turns: 1 });
      tag(keyHolder);
      g.add(keyHolder);
      // glow ring and a pale spotlight cone from above
      ring(2.3, 0.1, yellow, KX, 0.09, KZ);
      const spot = add(new THREE.Mesh(new THREE.ConeGeometry(2.5, 7.5, 18, 1, true), new THREE.MeshBasicMaterial({ color: 0xffe066, transparent: true, opacity: 0.11, depthWrite: false })), KX, 5.6, KZ);
      spot.name = "key spotlight";
      // the sign stands beside the key, so it never hides the key from the room camera
      const SX = KX + 2.1;
      const SZ = KZ + 0.6;
      sign("BIG-TOP KEY", "ON A CRATE UNDER A SPOTLIGHT", "#ffd24a", 3.8, SX, 4.5, SZ);
      post(SX - 1.5, SZ, 4.1, 0.1);
      post(SX + 1.5, SZ, 4.1, 0.1);
      break;
    }

    /* -------------------------------------- 9 Keep exit service chute */
    case 9: {
      const EX = WX - 1.6;
      const EZ = WZ - 0.4;
      // service tower with a round hatch and a ribbed chute down to the ground
      boxM(4.4, 5.4, 4.4, dark, EX, 2.7, EZ);
      boxM(4.5, 0.18, 4.5, neonMat, EX, 5.35, EZ);
      boxM(4.5, 0.18, 4.5, neonMat, EX, 1.1, EZ);
      // ladder up the side
      for (const sd of [-1, 1]) boxM(0.09, 5.2, 0.09, iron, EX + 2.4, 2.6, EZ + 1.2 + sd * 0.45);
      for (let i = 0; i < 6; i++) boxM(0.08, 0.08, 1.0, iron, EX + 2.4, 0.6 + i * 0.85, EZ + 1.2);
      // hatch mouth
      const hatch = add(new THREE.Mesh(new THREE.TorusGeometry(2.0, 0.34, 10, 30), cream), EX, 2.7, EZ + 2.25);
      const hole = add(new THREE.Mesh(new THREE.CircleGeometry(1, 28), black), EX, 2.7, EZ + 2.2);
      hole.scale.setScalar(1.9);
      ring(2.0, 0.1, neonMat, EX, 2.7, EZ + 2.5, false);
      // ribbed chute from the hatch to the platform floor
      const chute = new THREE.CatmullRomCurve3([
        new THREE.Vector3(EX, 2.7, EZ + 2.0),
        new THREE.Vector3(EX + 0.6, 2.9, EZ + 4.4),
        new THREE.Vector3(EX + 2.4, 1.9, EZ + 6.4),
        new THREE.Vector3(EX + 4.6, 0.7, EZ + 7.0),
        new THREE.Vector3(EX + 6.4, 0.5, EZ + 6.2),
      ]);
      const tube = add(new THREE.Mesh(new THREE.TubeGeometry(chute, 40, 1.08, 12, false), new THREE.MeshStandardMaterial({ color: 0x6e5c8a, roughness: 0.5, side: THREE.DoubleSide })), 0, 0, 0);
      tag(tube);
      for (let i = 1; i < 10; i++) {
        const t = i / 10;
        const p = chute.getPointAt(t);
        const tan = chute.getTangentAt(t).normalize();
        const rib = add(new THREE.Mesh(new THREE.TorusGeometry(1.16, 0.11, 6, 20), neonMat), p.x, p.y, p.z);
        rib.quaternion.setFromUnitVectors(new THREE.Vector3(0, 0, 1), tan);
      }
      // chute supports
      for (const t of [0.35, 0.6, 0.82]) {
        const p = chute.getPointAt(t);
        post(p.x, p.z, p.y - 1.0, 0.14);
      }
      sign("EXIT CHUTE", "SERVICE CHUTE TO THE MIDWAY", "#d6cff0", 6.6, EX, 7.8, EZ + 2.3);
      post(EX - 3.0, EZ + 2.3, 7.2, 0.12);
      post(EX + 3.0, EZ + 2.3, 7.2, 0.12);
      break;
    }

    /* ---------------------------- 10 Klown Keep + lime warden head */
    case 10: {
      // stacked dark keep towers with neon bands and crenellations
      const towers = [
        { x: WX - 5.4, z: WZ - 3.0, w: 3.1, h: 10.0 },
        { x: WX + 5.4, z: WZ - 3.2, w: 3.1, h: 8.8 },
        { x: WX - 5.6, z: WZ + 2.4, w: 2.6, h: 6.6 },
        { x: WX + 5.6, z: WZ + 2.6, w: 2.6, h: 7.2 },
      ];
      for (const t of towers) {
        boxM(t.w, t.h, t.w, dark, t.x, t.h / 2, t.z);
        boxM(t.w + 0.14, 0.22, t.w + 0.14, pink, t.x, t.h * 0.55, t.z);
        boxM(t.w + 0.14, 0.22, t.w + 0.14, lime, t.x, t.h * 0.82, t.z);
        // crenellations
        for (let i = 0; i < 2; i++) {
          for (const sd of [-1, 1]) boxM(t.w * 0.3, 0.6, t.w * 0.3, iron, t.x + sd * t.w * 0.33, t.h + 0.3, t.z + sd * t.w * 0.33);
        }
        // lit window
        boxM(t.w * 0.3, 1.0, 0.08, yellow, t.x, t.h * 0.4, t.z + t.w / 2 + 0.05);
      }
      // the lime warden head on its steel pedestal, facing the camera
      const wg = new THREE.Group();
      wg.position.set(WX, 0, WZ + 1.8);
      const wAdd = (mesh) => {
        wg.add(mesh);
        return mesh;
      };
      const ped = new THREE.Mesh(new THREE.CylinderGeometry(1.45, 1.7, 2.4, 10), iron);
      ped.position.y = 1.2;
      wAdd(ped);
      const head = new THREE.Mesh(new THREE.SphereGeometry(2.25, 20, 14), lime);
      head.position.y = 5.0;
      head.scale.set(1, 1.08, 0.95);
      wAdd(head);
      for (const sd of [-1, 1]) {
        const sock = new THREE.Mesh(new THREE.SphereGeometry(0.62, 12, 9), dark);
        sock.position.set(sd * 0.86, 5.42, 1.82);
        sock.scale.set(1, 1.2, 0.55);
        wAdd(sock);
        const eye = new THREE.Mesh(new THREE.SphereGeometry(0.26, 9, 7), new THREE.MeshBasicMaterial({ color: 0x22e6ff }));
        eye.position.set(sd * 0.86, 5.42, 2.12);
        wAdd(eye);
      }
      const nose = new THREE.Mesh(new THREE.SphereGeometry(0.42, 10, 8), orange);
      nose.position.set(0, 4.62, 2.18);
      wAdd(nose);
      const mouth = new THREE.Mesh(new THREE.TorusGeometry(0.98, 0.17, 6, 18, Math.PI), pink);
      mouth.position.set(0, 4.32, 2.08);
      mouth.rotation.z = Math.PI;
      wAdd(mouth);
      for (const sd of [-1, 1]) {
        const fang = new THREE.Mesh(new THREE.ConeGeometry(0.14, 0.42, 5), bone);
        fang.position.set(sd * 0.62, 4.2, 2.22);
        wAdd(fang);
      }
      const brim = new THREE.Mesh(new THREE.CylinderGeometry(1.55, 1.55, 0.18, 20), pink);
      brim.position.y = 6.9;
      wAdd(brim);
      const hat = new THREE.Mesh(new THREE.ConeGeometry(1.28, 2.7, 14), pink);
      hat.position.y = 8.3;
      wAdd(hat);
      const pom = new THREE.Mesh(new THREE.SphereGeometry(0.32, 9, 7), yellow);
      pom.position.y = 9.75;
      wAdd(pom);
      tag(wg);
      g.add(wg);
      // the killer klowns standing round the keep
      const klownDefs = [
        { x: WX - 3.3, z: WZ + 2.8, h: 4.8, hat: pink, suit: 0x5a3a6e },
        { x: WX + 3.3, z: WZ + 3.0, h: 5.1, hat: orange, suit: 0x3d5a5a },
        { x: WX - 2.9, z: WZ - 0.8, h: 4.5, hat: cyan, suit: 0x6e3b4e },
        { x: WX + 3.0, z: WZ - 0.6, h: 5.0, hat: lime, suit: 0x3a3a5e },
      ];
      for (const k of klownDefs) {
        const kg = new THREE.Group();
        kg.position.set(k.x, 0, k.z);
        const scale = k.h / 4.8;
        const suit = new THREE.MeshStandardMaterial({ color: k.suit, roughness: 0.7 });
        const legs = new THREE.Mesh(new THREE.CylinderGeometry(0.32 * scale, 0.42 * scale, 1.7 * scale, 8), suit);
        legs.position.y = 0.85 * scale;
        kg.add(legs);
        const torso = new THREE.Mesh(new THREE.CylinderGeometry(0.42 * scale, 0.34 * scale, 1.6 * scale, 8), suit);
        torso.position.y = 2.4 * scale;
        kg.add(torso);
        const kHead = new THREE.Mesh(new THREE.SphereGeometry(0.62 * scale, 12, 9), cream);
        kHead.position.y = 3.55 * scale;
        kg.add(kHead);
        for (const sd of [-1, 1]) {
          const eye = new THREE.Mesh(new THREE.SphereGeometry(0.11 * scale, 6, 5), new THREE.MeshBasicMaterial({ color: 0x22e6ff }));
          eye.position.set(sd * 0.24 * scale, 3.66 * scale, 0.52 * scale);
          kg.add(eye);
          const arm = new THREE.Mesh(new THREE.CylinderGeometry(0.11 * scale, 0.11 * scale, 1.9 * scale, 6), suit);
          arm.position.set(sd * 0.62 * scale, 2.7 * scale, 0.1 * scale);
          arm.rotation.z = sd * 0.55;
          kg.add(arm);
        }
        const kHat = new THREE.Mesh(new THREE.ConeGeometry(0.56 * scale, 1.35 * scale, 8), k.hat);
        kHat.position.y = 4.75 * scale;
        kg.add(kHat);
        const ruff = new THREE.Mesh(new THREE.TorusGeometry(0.42 * scale, 0.12 * scale, 5, 12), bone);
        ruff.rotation.x = Math.PI / 2;
        ruff.position.y = 3.05 * scale;
        kg.add(ruff);
        tag(kg);
        g.add(kg);
      }
      break;
    }
  }
}

/* ------------------------------------------------------------- crossings */

const between = (c, t) => ({ x: c.start.x + (c.end.x - c.start.x) * t, z: c.start.z + (c.end.z - c.start.z) * t });
const yawOf = (c) => Math.atan2(-c.uz, c.ux);

function addPlank(g, c, ctx) {
  const { woodMat, postMat } = ctx;
  const yaw = yawOf(c);
  const n = Math.max(3, Math.floor(c.gap / 0.66));
  const missing = c.id === "bowl-pits" ? Math.floor(n / 2) : -1;
  const wide = c.id === "gate-bowl" ? 2.9 : 2.2;
  for (let i = 0; i < n; i++) {
    if (i === missing) continue;
    const p = between(c, (i + 0.5) / n);
    const plank = new THREE.Mesh(new THREE.BoxGeometry(c.gap / n - 0.1, 0.11, wide + (i % 3 === 0 ? 0.3 : 0)), woodMat);
    plank.position.set(p.x + (i % 2 ? 0.04 : -0.04), 0.04, p.z);
    plank.rotation.y = yaw + ((i % 5) - 2) * 0.025;
    plank.castShadow = true;
    plank.receiveShadow = true;
    g.add(plank);
  }
  // side ropes on posts
  const px = -c.uz;
  const pz = c.ux;
  for (const sd of [-1, 1]) {
    const off = (wide / 2 + 0.12) * sd;
    let prev = null;
    for (let i = 0; i <= 4; i++) {
      const p = between(c, i / 4);
      const x = p.x + px * off;
      const z = p.z + pz * off;
      const post = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.07, 1.15, 6), postMat);
      post.position.set(x, 0.55, z);
      g.add(post);
      if (prev) {
        const len = Math.hypot(x - prev.x, z - prev.z);
        const rope = new THREE.Mesh(new THREE.CylinderGeometry(0.035, 0.035, len, 5), ctx.woodMat);
        rope.position.set((x + prev.x) / 2, 1.08, (z + prev.z) / 2);
        rope.rotation.z = Math.PI / 2;
        rope.rotation.y = Math.atan2(-(z - prev.z), x - prev.x);
        g.add(rope);
      }
      prev = { x, z };
    }
  }
}

function addSpring(g, c, ctx) {
  const { postMat, colour } = ctx;
  const padMat = new THREE.MeshBasicMaterial({ color: colour });
  const coilMat = new THREE.MeshStandardMaterial({ color: 0xc8ccd4, metalness: 0.7, roughness: 0.35 });
  // spring pads at both ends and two floating pads across the gap
  for (const t of [0.06, 0.36, 0.68, 0.94]) {
    const p = between(c, t);
    const pad = new THREE.Group();
    pad.position.set(p.x, 0, p.z);
    const base = new THREE.Mesh(new THREE.CylinderGeometry(0.95, 1.1, 0.22, 14), postMat);
    base.position.y = 0.11;
    pad.add(base);
    for (let k = 0; k < 3; k++) {
      const coil = new THREE.Mesh(new THREE.TorusGeometry(0.56, 0.08, 6, 18), coilMat);
      coil.rotation.x = Math.PI / 2;
      coil.position.y = 0.28 + k * 0.2;
      pad.add(coil);
    }
    const top = new THREE.Mesh(new THREE.CylinderGeometry(1.05, 1.05, 0.16, 16), padMat);
    top.position.y = 0.98;
    pad.add(top);
    const ring = new THREE.Mesh(new THREE.TorusGeometry(1.1, 0.06, 6, 20), padMat);
    ring.rotation.x = Math.PI / 2;
    ring.position.y = 1.06;
    pad.add(ring);
    g.add(pad);
  }
  // dotted launch arc between the pads
  const dotMat = new THREE.MeshBasicMaterial({ color: colour });
  for (let k = 0; k < 14; k++) {
    const t = 0.12 + (k / 13) * 0.76;
    const p = between(c, t);
    const y = 1.5 + Math.sin((t - 0.12) / 0.76 * Math.PI) * 3.0;
    const dot = new THREE.Mesh(new THREE.SphereGeometry(0.12, 6, 5), dotMat);
    dot.position.set(p.x, y, p.z);
    g.add(dot);
  }
}

function addSlide(g, c, ctx, arc, radius, ribbed = false) {
  const { postMat, colour } = ctx;
  const mid = between(c, 0.5);
  const pts = [
    V(c.start.x, 0.35, c.start.z),
    V(c.start.x + (c.end.x - c.start.x) * 0.28, arc * 0.8, c.start.z + (c.end.z - c.start.z) * 0.28),
    V(mid.x, arc, mid.z),
    V(c.end.x - (c.end.x - c.start.x) * 0.28, arc * 0.8, c.end.z - (c.end.z - c.start.z) * 0.28),
    V(c.end.x, 0.35, c.end.z),
  ];
  const curve = new THREE.CatmullRomCurve3(pts);
  const bodyMat = new THREE.MeshStandardMaterial({
    color: ribbed ? 0x3a3550 : colour,
    roughness: 0.45,
    side: THREE.DoubleSide,
    transparent: ribbed,
    opacity: ribbed ? 0.86 : 1,
  });
  const tube = new THREE.Mesh(new THREE.TubeGeometry(curve, 56, radius, 12, false), bodyMat);
  tube.castShadow = true;
  g.add(tube);
  // ribs and supports
  const ribMat = new THREE.MeshBasicMaterial({ color: ribbed ? 0xffe066 : 0x14121a });
  const up = V(0, 0, 1);
  for (let i = 2; i <= 18; i += 2) {
    const t = i / 20;
    const p = curve.getPointAt(t);
    const tan = curve.getTangentAt(t).normalize();
    const rib = new THREE.Mesh(new THREE.TorusGeometry(radius + 0.07, ribbed ? 0.1 : 0.06, 6, 20), ribMat);
    rib.position.copy(p);
    rib.quaternion.setFromUnitVectors(up, tan);
    g.add(rib);
    if (i % 4 === 0) {
      const h = p.y - PIT_Y;
      const post = new THREE.Mesh(new THREE.CylinderGeometry(0.14, 0.18, h, 6), postMat);
      post.position.set(p.x, PIT_Y + h / 2, p.z);
      g.add(post);
    }
  }
  // a neon mouth at each end
  for (const end of [curve.getPointAt(0), curve.getPointAt(1)]) {
    const rim = new THREE.Mesh(new THREE.TorusGeometry(radius + 0.12, 0.1, 6, 22), ribMat);
    rim.position.copy(end);
    rim.rotation.x = Math.PI / 2;
    g.add(rim);
  }
}

function addCoaster(g, c, ctx) {
  const { postMat, colour } = ctx;
  const P = (t, side) => {
    const p = between(c, t);
    const y = 0.6 + Math.sin(Math.min(1, Math.max(0, t)) * Math.PI) * 4.6;
    return V(p.x - c.uz * side, y, p.z + c.ux * side);
  };
  const left = [];
  const right = [];
  const spine = [];
  const N = 32;
  for (let i = 0; i <= N; i++) {
    const t = i / N;
    left.push(P(t, 0.58));
    right.push(P(t, -0.58));
    spine.push(P(t, 0));
  }
  const railMatA = new THREE.MeshBasicMaterial({ color: colour });
  const railMatB = new THREE.MeshBasicMaterial({ color: 0xff2fb4 });
  g.add(new THREE.Mesh(new THREE.TubeGeometry(new THREE.CatmullRomCurve3(left), 64, 0.1, 6, false), railMatA));
  g.add(new THREE.Mesh(new THREE.TubeGeometry(new THREE.CatmullRomCurve3(right), 64, 0.1, 6, false), railMatB));
  g.add(new THREE.Mesh(new THREE.TubeGeometry(new THREE.CatmullRomCurve3(spine), 48, 0.08, 5, false), new THREE.MeshBasicMaterial({ color: 0x1c1a22 })));
  // ties
  for (let i = 1; i < N; i += 2) {
    const a = left[i];
    const b = right[i];
    const len = a.distanceTo(b);
    const tie = new THREE.Mesh(new THREE.BoxGeometry(len, 0.09, 0.18), postMat);
    tie.position.set((a.x + b.x) / 2, a.y, (a.z + b.z) / 2);
    tie.rotation.y = yawOf(c) + Math.PI / 2;
    g.add(tie);
  }
  // supports from the pit floor
  for (let i = 4; i < N - 2; i += 4) {
    const p = spine[i];
    const h = p.y - PIT_Y;
    const post = new THREE.Mesh(new THREE.CylinderGeometry(0.15, 0.22, h, 6), postMat);
    post.position.set(p.x, PIT_Y + h / 2, p.z);
    g.add(post);
  }
  // a little three-car train part way up the track
  const trainCurve = new THREE.CatmullRomCurve3(spine);
  for (let k = 0; k < 3; k++) {
    const t = 0.42 + k * 0.045;
    const p = trainCurve.getPointAt(t);
    const tan = trainCurve.getTangentAt(t);
    const car = new THREE.Mesh(new THREE.BoxGeometry(1.5, 0.65, 1.05), new THREE.MeshStandardMaterial({ color: k === 1 ? 0x22202a : 0xc9663a, roughness: 0.5 }));
    car.position.copy(p).add(V(0, 0.58, 0));
    car.rotation.y = Math.atan2(-tan.z, tan.x);
    g.add(car);
  }
}

/* --------------------------------------------------------------- the view */

export const VIEW_POINTS = {
  overview: { pos: [8, 82, 116], target: [0, 2, 10] },
  gate: { pos: [-24, 9, 38], target: [-9, 2, 8] },
  bowl: { pos: [10, 24, 42], target: [-4, 1, 12] },
  keep: { pos: [-44, 21, 84], target: [-24, 2, 46] },
  top: { pos: [0, 150, 2], target: [0, 0, 0] },
};

/** Mount the draft level in a container and return handles to drive it. */
export function createNewLevelView(container, { onSelect, onCrossing } = {}) {
  const renderer = new THREE.WebGLRenderer({ antialias: true, powerPreference: "high-performance" });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
  renderer.setSize(container.clientWidth || 640, container.clientHeight || 520);
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = THREE.PCFShadowMap;
  renderer.toneMapping = THREE.ACESFilmicToneMapping;
  renderer.toneMappingExposure = 1.22;
  renderer.outputColorSpace = THREE.SRGBColorSpace;
  container.append(renderer.domElement);

  const scene = new THREE.Scene();
  // the park's dusk sky as the backdrop, the fog colour and the reflections the
  // metal and mirror pick up, so the islands sit in a lit place and not a void
  const dusk = duskSkyTexture();
  dusk.mapping = THREE.EquirectangularReflectionMapping;
  scene.background = dusk;
  scene.fog = new THREE.Fog(0x2a1748, 120, 360);
  const pmrem = new THREE.PMREMGenerator(renderer);
  scene.environment = pmrem.fromEquirectangular(dusk).texture;
  scene.environmentIntensity = 0.7;
  const camera = new THREE.PerspectiveCamera(46, (container.clientWidth || 640) / (container.clientHeight || 520), 0.5, 700);
  const controls = new OrbitControls(camera, renderer.domElement);
  controls.enableDamping = true;
  controls.dampingFactor = 0.07;
  controls.minDistance = 6;
  controls.maxDistance = 240;
  controls.maxPolarAngle = Math.PI * 0.62;

  scene.add(new THREE.HemisphereLight(0x9db4ff, 0x2a2140, 1.0));
  const sun = new THREE.DirectionalLight(0xffe8cf, 2.4);
  sun.position.set(-46, 90, 40);
  sun.castShadow = true;
  sun.shadow.mapSize.set(2048, 2048);
  sun.shadow.camera.left = -70;
  sun.shadow.camera.right = 70;
  sun.shadow.camera.top = 70;
  sun.shadow.camera.bottom = -70;
  sun.shadow.camera.near = 10;
  sun.shadow.camera.far = 260;
  sun.shadow.bias = -0.0005;
  sun.shadow.normalBias = 0.05;
  scene.add(sun);
  // a cool rim light from behind, so the roofs and masts have an edge
  const rim = new THREE.DirectionalLight(0x66d9ff, 0.9);
  rim.position.set(60, 40, -50);
  scene.add(rim);
  const pink = new THREE.PointLight(0xff2fb4, 260, 90, 2);
  pink.position.set(-2, 14, 26);
  const lime = new THREE.PointLight(0xa6ff3d, 260, 90, 2);
  lime.position.set(-26, 14, 46);
  const cyan = new THREE.PointLight(0x22e6ff, 220, 80, 2);
  cyan.position.set(-8, 14, -28);
  scene.add(pink, lime, cyan);

  const { root, rooms, crossingDots, crossingLabels, motion } = buildNewLevelGroup();
  scene.add(root);

  const roomList = layoutRooms();
  const byId = new Map(roomList.map((r) => [r.id, r]));
  const viewMap = roomViews(roomList);
  const crossingsWorld = layoutCrossings(roomList);
  const crossingById = new Map(crossingsWorld.map((c) => [c.id, c]));
  const goalPos = new THREE.Vector3();
  const goalTarget = new THREE.Vector3();
  let trip = null;
  const clock = new THREE.Clock();

  function snap() {
    camera.position.copy(goalPos);
    controls.target.copy(goalTarget);
    controls.update();
  }

  function setView(name) {
    const v = VIEW_POINTS[name] || VIEW_POINTS.overview;
    goalPos.set(...v.pos);
    goalTarget.set(...v.target);
    if (name === "overview") clearHighlight();
  }

  function focusRoom(id) {
    const r = byId.get(id);
    const v = viewMap.get(id);
    if (!r || !v) return;
    // stand on the island's open outward line, so the camera looks over clear
    // pit at the landmark and its outward-facing scene board
    goalTarget.set(r.wx - v.x * 0.4, v.aim, r.wz - v.z * 0.4);
    goalPos.set(r.wx + v.x * v.dist - v.z * v.side, v.up, r.wz + v.z * v.dist + v.x * v.side);
  }

  /** Show the guide dots of every crossing that touches this room. */
  function highlightRoom(id) {
    for (const c of crossingsWorld) {
      const touches = c.from === id || c.to === id;
      const dots = crossingDots.get(c.id);
      if (dots) dots.visible = touches;
      // badges of the selected room's crossings stay readable but see-through,
      // so they do not hide the landmark; the other badges nearly fade out
      const label = crossingLabels.get(c.id);
      if (label) {
        label.material.opacity = touches ? 0.9 : 0.1;
        // a room view keeps its own crossing badges small, so they do not
        // cover the landmark; the overview shows them at full size
        const s = touches ? 0.55 : 1;
        label.scale.set(4.8 * s, 1.8 * s, 1);
      }
    }
  }

  /** Back to the overview: every crossing badge is solid and full size again. */
  function clearHighlight() {
    for (const c of crossingsWorld) {
      const dots = crossingDots.get(c.id);
      if (dots) dots.visible = false;
      const label = crossingLabels.get(c.id);
      if (label) {
        label.material.opacity = 1;
        label.scale.set(4.8, 1.8, 1);
      }
    }
  }

  /**
   * Travel across one crossing between two linked rooms. The camera rides the
   * crossing path: over the planks, on the spring arc, inside the tube or
   * chute, or in a coaster car. Calls `onArrive(to)` when it reaches the far
   * room. Returns the crossing or null.
   */
  function travel(from, to, { onArrive } = {}) {
    const c = crossingsWorld.find((x) => (x.from === from && x.to === to) || (x.from === to && x.to === from));
    if (!c) return null;
    const curve = crossingPath(c);
    const dir = c.from === from && c.to === to ? 1 : -1;
    const speed = { plank: 0.36, spring: 0.4, slide: 0.3, chute: 0.32, coaster: 0.3 }[c.kind] || 0.34;
    trip = {
      curve,
      dir,
      started: clock.elapsedTime,
      duration: Math.max(1.5, Math.min(5, c.gap * speed)),
      from,
      to,
      crossing: c,
      onArrive,
    };
    controls.enabled = false;
    // keep the selected room's crossing glow on while we ride
    highlightRoom(c.from);
    highlightRoom(c.to);
    return c;
  }

  /** Stop a ride in its tracks and hand the camera back to orbit controls. */
  function stopTravel() {
    if (!trip) return;
    trip = null;
    controls.enabled = true;
    goalPos.copy(camera.position);
    const dir = new THREE.Vector3();
    camera.getWorldDirection(dir);
    goalTarget.copy(camera.position).addScaledVector(dir, 10);
  }

  setView("overview");
  snap();

  // click a room, building or crossing to select it or ride across it
  const raycaster = new THREE.Raycaster();
  const pointer = new THREE.Vector2();
  let down = null;
  renderer.domElement.addEventListener("pointerdown", (e) => {
    down = { x: e.clientX, y: e.clientY };
  });
  renderer.domElement.addEventListener("pointerup", (e) => {
    if (!down || Math.hypot(e.clientX - down.x, e.clientY - down.y) > 6) return;
    down = null;
    const rect = renderer.domElement.getBoundingClientRect();
    pointer.set(((e.clientX - rect.left) / rect.width) * 2 - 1, -((e.clientY - rect.top) / rect.height) * 2 + 1);
    raycaster.setFromCamera(pointer, camera);
    const hits = raycaster.intersectObjects(root.children, true);
    for (const hit of hits) {
      let o = hit.object;
      while (o && o.userData.roomId === undefined && o.userData.crossingId === undefined) o = o.parent;
      if (o && o.userData.roomId !== undefined) {
        onSelect?.(o.userData.roomId);
        break;
      }
      if (o && o.userData.crossingId !== undefined) {
        onCrossing?.(o.userData.crossingId);
        break;
      }
    }
  });

  renderer.setAnimationLoop(() => {
    const raw = clock.getDelta();
    if (trip) {
      const t = Math.min(1, (clock.elapsedTime - trip.started) / trip.duration);
      const u = trip.dir > 0 ? t : 1 - t;
      const pos = trip.curve.getPointAt(Math.min(1, Math.max(0, u)));
      const aheadU = Math.min(1, Math.max(0, u + trip.dir * 0.03));
      const ahead = trip.curve.getPointAt(aheadU);
      camera.position.copy(pos);
      camera.lookAt(ahead.x, ahead.y - 0.55, ahead.z);
      if (t >= 1) {
        const done = trip;
        trip = null;
        controls.enabled = true;
        focusRoom(done.to);
        controls.target.copy(camera.position);
        done.onArrive?.(done.to, done.crossing);
      }
    } else {
      const k = 1 - Math.exp(-Math.min(raw, 1) * 8);
      camera.position.lerp(goalPos, k);
      controls.target.lerp(goalTarget, k);
      controls.update();
    }
    motion.update(clock.elapsedTime);
    renderer.render(scene, camera);
  });

  const resize = () => {
    const w = container.clientWidth || 640;
    const h = container.clientHeight || 520;
    renderer.setSize(w, h);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
  };
  const observer = new ResizeObserver(resize);
  observer.observe(container);

  return {
    setView,
    focusRoom,
    highlightRoom,
    travel,
    stopTravel,
    crossingById,
    get traveling() {
      return Boolean(trip);
    },
    dispose() {
      renderer.setAnimationLoop(null);
      observer.disconnect();
      renderer.dispose();
      renderer.domElement.remove();
    },
  };
}
