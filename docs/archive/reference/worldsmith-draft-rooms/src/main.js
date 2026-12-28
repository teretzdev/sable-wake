import * as THREE from "three";
import { OrbitControls } from "three/addons/controls/OrbitControls.js";
import {
  POLY,
  GATES,
  perimeter,
  closestOnPath,
  outwardNormal,
  WALL_BASE,
} from "./mapWall.js";
import { buildSite } from "./buildScene.js";
import { buildLevelData } from "./levelData.js";
import { skyTexture, duskSkyTexture } from "./textures.js";
import {
  RING as BOWL,
  ringPoint,
  CARNIVAL,
  SUMP_ALLEY,
  section,
  sectionPoint,
  portalOf,
} from "./plan.js";
import { helterRideCourse, tunnelRideCourse, helterRidePose } from "./ride.js";
import { createAmbience } from "./sound.js";
import { attractionList, BASELINE_TEMPLATE } from "./worldsmith.js";

const app = document.getElementById("app");

const params = new URLSearchParams(location.search);
// the war-party variant keeps the circuit and adds the armoury
const WAR = params.get("variant") === "war";
// ?dusk=1 opens the park at night
const START_DUSK = params.get("dusk") === "1";

// visitors who ask their system for less motion get instant camera moves, an
// instant dusk switch and a jump-cut tour, instead of slow camera glides
const motionQuery = window.matchMedia("(prefers-reduced-motion: reduce)");
let reducedMotion = motionQuery.matches;
motionQuery.addEventListener?.("change", (event) => {
  reducedMotion = event.matches;
});

const renderer = new THREE.WebGLRenderer({ antialias: true, powerPreference: "high-performance" });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 1));
renderer.setSize(window.innerWidth, window.innerHeight);
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFShadowMap;
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.42;
renderer.outputColorSpace = THREE.SRGBColorSpace;
app.appendChild(renderer.domElement);

const scene = new THREE.Scene();
const sky = skyTexture();
sky.mapping = THREE.EquirectangularReflectionMapping;
const nightSky = duskSkyTexture();
nightSky.mapping = THREE.EquirectangularReflectionMapping;

// the backdrop is one blended sky canvas: the day sky under the dusk sky, so
// the switch crossfades night in rather than cutting to it
const skyMix = (() => {
  const canvas = document.createElement("canvas");
  canvas.width = 1024;
  canvas.height = 512;
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.mapping = THREE.EquirectangularReflectionMapping;
  return { ctx: canvas.getContext("2d"), tex };
})();
function drawSky(mix) {
  const { ctx, tex } = skyMix;
  ctx.globalAlpha = 1;
  ctx.drawImage(sky.image, 0, 0, 1024, 512);
  if (mix > 0) {
    ctx.globalAlpha = mix;
    ctx.drawImage(nightSky.image, 0, 0, 1024, 512);
    ctx.globalAlpha = 1;
  }
  tex.needsUpdate = true;
}
drawSky(0);
// the blended sky is a dome round the yard, so the canvas can be redrawn as
// dusk falls; a texture put straight into scene.background is cached by Three
scene.background = null;
const skyDome = new THREE.Mesh(
  new THREE.SphereGeometry(1800, 32, 16),
  new THREE.MeshBasicMaterial({
    map: skyMix.tex,
    side: THREE.BackSide,
    fog: false,
    depthWrite: false,
    toneMapped: false,
  }),
);
skyDome.name = "sky-dome";
skyDome.renderOrder = -1000;
skyDome.frustumCulled = false;
scene.add(skyDome);

// the day sky and the dusk sky each light the scene, so the night switch can
// fade both the backdrop and the reflections the metal picks up
const pmrem = new THREE.PMREMGenerator(renderer);
const envDay = pmrem.fromEquirectangular(sky).texture;
const envNight = pmrem.fromEquirectangular(nightSky).texture;
scene.environment = envDay;
scene.environmentIntensity = 0.55;
scene.fog = new THREE.Fog(0xb0aa9d, 210, 700);

const camera = new THREE.PerspectiveCamera(42, window.innerWidth / window.innerHeight, 0.5, 3000);

const centre = POLY.reduce((acc, p) => acc.add(p), new THREE.Vector2()).multiplyScalar(1 / POLY.length);

// Stand off the west-south-west face: that stretch points into the low sun, so
// the whole five-course car wall reads lit instead of in its own shadow. The
// war variant instead frames the north gate, where a flamethrower is firing.
const anchorAt = WAR ? new THREE.Vector2(6, -52) : new THREE.Vector2(-48, 32);
const anchor = closestOnPath(POLY, anchorAt);
const out = outwardNormal(anchor.point, anchor.dir, POLY);
// the war variant pulls further back and climbs, so the wall face, the gun
// trucks in the gateway and the flamethrower jet all sit in the frame
const faceStand = WAR ? 42 : 30;
const faceLift = WAR ? 13.5 : 5.0;
const faceSide = WAR ? 9 : 12;
const faceAim = WAR ? 2.6 : 3.4;
const facePos = new THREE.Vector3(
  anchor.point.x + out.x * faceStand + anchor.dir.x * faceSide,
  WALL_BASE + faceLift,
  anchor.point.y + out.y * faceStand + anchor.dir.y * faceSide,
);
const faceTarget = new THREE.Vector3(
  anchor.point.x + anchor.dir.x * 4,
  WALL_BASE + faceAim,
  anchor.point.y + anchor.dir.y * 4,
);

const controls = new OrbitControls(camera, renderer.domElement);
controls.enableDamping = true;
controls.dampingFactor = 0.07;
controls.minDistance = 4;
controls.maxDistance = 900;
// a little past level, so the sand-level view can stand below its target and
// look up at the tiers instead of being pushed back above the rim
controls.maxPolarAngle = Math.PI * 0.62;

// eye-level framing of the settlement: from the sand, and from the midway
const lowRing = new THREE.Vector3(BOWL.x - 0.8, WALL_BASE - 0.85, BOWL.z + 7.4);
const lowRingAim = new THREE.Vector3(BOWL.x + 0.5, WALL_BASE + 2.1, BOWL.z - 10);
// stood on the walkway between two bent frames, looking along the crooked run;
// set just past the fair frame so the blacklight clown at 1.0 rad does not
// stand right in front of the lens
const midAngle = 0.72;
const midAt = ringPoint(midAngle, BOWL.rMid + 0.7);
const midNext = ringPoint(midAngle + 0.95, BOWL.rMid);

const VIEWS = {
  "3d": {
    // high over the south-east corner: the bowl sits in the middle of the frame
    // and the territories spread either side of it, clear of the HUD panel
    pos: new THREE.Vector3(centre.x + (WAR ? 78 : 58), WAR ? 112 : 128, centre.y + (WAR ? 128 : 142)),
    target: new THREE.Vector3(centre.x + (WAR ? -4 : -2), 2, centre.y + (WAR ? -4 : -4)),
  },
  ring: {
    pos: lowRing,
    target: lowRingAim,
  },
  midway: {
    pos: new THREE.Vector3(midAt.x, WALL_BASE + 1.45, midAt.z),
    target: new THREE.Vector3(midNext.x, WALL_BASE + 1.15, midNext.z),
  },
  show: {
    // over the south-east yard: the big top, the sideshow, the mirror tunnel
    pos: new THREE.Vector3(58, 33, 55),
    target: new THREE.Vector3(26, 3, 20),
  },
  mirror: {
    // at the mouth of the mirror tunnel, looking down the neon rings
    pos: new THREE.Vector3(20.8, WALL_BASE + 2.0, 11.6),
    target: new THREE.Vector3(27.0, WALL_BASE + 1.2, 19.0),
  },
  bridge: {
    // from the gate road, under the high plank bridge that crosses it
    pos: new THREE.Vector3(2.5, WALL_BASE + 11.4, -55),
    target: new THREE.Vector3(7.5, WALL_BASE + 3.4, -38.5),
  },
  house: {
    // in front of the Crooked House, where the clown face and the slide show
    pos: new THREE.Vector3(13, WALL_BASE + 14, -9),
    target: new THREE.Vector3(-6.5, WALL_BASE + 4, -37),
  },
  carnival: {
    // over the bowl, south-west: the three big neon tents, the fake fronts and
    // the blacklight signs of the Dark Carnival
    pos: new THREE.Vector3(-2, WALL_BASE + 40.4, 60),
    target: new THREE.Vector3(-7, WALL_BASE + 3.4, 24),
  },
  spook: {
    // from the bowl, over the near edge of the blacklight tent: the dark board
    // of the Crooked House, the clown face, the paint on the deck and the
    // bright fairground beyond it, so the dark end reads as blacklight
    pos: new THREE.Vector3(10, WALL_BASE + 9.0, -16),
    target: new THREE.Vector3(-5, WALL_BASE + 3.4, -34),
  },
  wall: {
    pos: facePos,
    target: faceTarget,
  },
  plan: {
    // far up with a long lens, so the circuit reads flat like the drawn map
    pos: new THREE.Vector3(centre.x - 4, 640, centre.y + 4),
    target: new THREE.Vector3(centre.x - 4, 0, centre.y),
  },
};

camera.position.copy(VIEWS["3d"].pos);
controls.target.copy(VIEWS["3d"].target);

// low sun raking the wall face, cool sky fill, faint bounce from the west
const sun = new THREE.DirectionalLight(0xffeed4, 3.6);
sun.position.set(centre.x - 104, 138, centre.y + 86);
sun.castShadow = true;
sun.shadow.mapSize.set(1024, 1024);
sun.shadow.camera.left = -140;
sun.shadow.camera.right = 140;
sun.shadow.camera.top = 140;
sun.shadow.camera.bottom = -140;
sun.shadow.camera.near = 10;
sun.shadow.camera.far = 460;
sun.shadow.bias = -0.0004;
sun.shadow.normalBias = 0.06;
sun.target.position.set(centre.x, 0, centre.y);
scene.add(sun, sun.target);

const hemi = new THREE.HemisphereLight(0xb9cddb, 0x594936, 1.7);
scene.add(hemi);

const rim = new THREE.DirectionalLight(0xd7dee4, 1.0);
rim.position.set(centre.x + 120, 56, centre.y - 120);
scene.add(rim);

// build it
const { root, mats, field, war, motion, settlement, expansion } = buildSite({ variant: WAR ? "war" : "base" });
scene.add(root);

document.getElementById("cars").textContent = field.count.toLocaleString("en-GB");
document.getElementById("length").textContent = Math.round(perimeter(POLY)).toLocaleString("en-GB");
document.getElementById("gates").textContent = String(GATES.length);
document.getElementById("sections").textContent = String(settlement.sections);
document.getElementById("portals").textContent = String(settlement.portals);

// the Klown Keep quest line: key count, gate state and a short message
const questEl = document.getElementById("quest");
const noteEl = document.getElementById("note");
let noteTimer = 0;
function updateQuest() {
  if (!questEl) return;
  const s = expansion.state;
  const label =
    {
      locked: "locked",
      sulking: "locked (sulking)",
      open: "open",
      closed: "closed",
      sealed: "sealed",
    }[expansion.gateStatus()] || "locked";
  questEl.textContent = `Key ${s.hasKey ? "1/1" : "0/1"} · Klown Gate ${label}${
    s.wardenSmashed ? " · Warden broken" : s.wardenHits ? ` · Warden hurt (${s.wardenHp}/${expansion.info.wardenHead.hp})` : ""
  }`;
}
function say(text) {
  if (!noteEl) return;
  noteEl.textContent = text;
  noteEl.classList.add("show");
  clearTimeout(noteTimer);
  noteTimer = setTimeout(() => noteEl.classList.remove("show"), 4600);
}
expansion.onChange = updateQuest;
updateQuest();

if (WAR) {
  document.getElementById("eyebrow").textContent = "Riverwatch — war party";
  document.getElementById("title").textContent = "Guns on the ramparts";
  document.getElementById("blurb").textContent =
    "The same circuit, garrisoned: a .50 cal on every bastion, armoured box trucks " +
    "parked as a laager and on the approaches, flamethrowers firing across the north " +
    "gate and the old bridge, and cranes still working the yard.";
  const ordnance = document.getElementById("ordnance");
  ordnance.hidden = false;
  document.getElementById("guns").textContent = String(war.guns);
  document.getElementById("flamers").textContent = String(war.flamers);
  document.getElementById("trucks").textContent = String(war.trucks);
  document.getElementById("cranes").textContent = String(war.cranes + 2);
  document.title = "Riverwatch — war party";
}

// camera presets
const goalPos = VIEWS["3d"].pos.clone();
const goalTarget = VIEWS["3d"].target.clone();
const buttons = {
  "3d": document.getElementById("view3d"),
  ring: document.getElementById("viewRing"),
  midway: document.getElementById("viewMidway"),
  show: document.getElementById("viewShow"),
  plan: document.getElementById("viewPlan"),
};

// the plan camera sits 250 m up, where the scene fog would wash the yard out,
// so each framing carries its own fog range
const FOG = {
  "3d": [230, 760],
  ring: [90, 420],
  midway: [90, 420],
  show: [110, 460],
  mirror: [60, 300],
  bridge: [80, 360],
  house: [70, 330],
  carnival: [140, 560],
  spook: [50, 240],
  wall: [120, 480],
  plan: [700, 2200],
};

// move the camera to a view; reduced motion snaps there instead of gliding
function applyView(name) {
  const view = VIEWS[name];
  goalPos.copy(view.pos);
  goalTarget.copy(view.target);
  const [near, far] = FOG[name];
  scene.fog.near = near;
  scene.fog.far = far;
  camera.fov = name === "plan" ? 17 : 42;
  camera.updateProjectionMatrix();
  Object.entries(buttons).forEach(([key, el]) => el.classList.toggle("active", key === name));
  if (reducedMotion) {
    camera.position.copy(goalPos);
    controls.target.copy(goalTarget);
    controls.update();
  }
}

function setView(name) {
  if (ride.active) stopRide();
  if (tour.active) stopTour(false);
  applyView(name);
}

Object.entries(buttons).forEach(([name, el]) => el.addEventListener("click", () => setView(name)));

// the tour chips under the buttons jump straight to one attraction
document.querySelectorAll("[data-view]").forEach((el) => {
  el.addEventListener("click", () => setView(el.dataset.view));
});

/* ------------------------------------------------------ the rides */

// Two camera rides use the same course code: the helter-skelter, the only way
// round the ring, and the mirror tunnel into the big top. A click on either
// ride, or its button, sets the camera on the course; Escape, a view button or
// the stop button gives the camera back to the orbit controls.
const HINT = "drag to orbit · scroll to zoom · 1–5 views · N dusk · T tour";
const hint = document.getElementById("hint");
const rideButton = document.getElementById("rideHelter");
const tunnelButton = document.getElementById("rideTunnel");
const helterCourse = helterRideCourse(WALL_BASE);
const tunnelCourse = tunnelRideCourse(WALL_BASE);
const ride = {
  active: false,
  kind: "helter",
  course: helterCourse,
  courses: { helter: helterCourse, tunnel: tunnelCourse },
  started: 0,
  savedFov: 42,
};

function setRideButtons() {
  const active = ride.active;
  if (rideButton) {
    rideButton.textContent = active && ride.kind === "helter" ? "Stop the ride" : "Ride the helter-skelter";
    rideButton.classList.toggle("on", active && ride.kind === "helter");
  }
  if (tunnelButton) {
    tunnelButton.textContent = active && ride.kind === "tunnel" ? "Stop the ride" : "Ride the mirror tunnel";
    tunnelButton.classList.toggle("on", active && ride.kind === "tunnel");
  }
}

function startRide(kind = "helter") {
  if (ride.active) return;
  const course = ride.courses[kind];
  if (!course) return;
  if (tour.active) stopTour(false);
  ride.active = true;
  ride.kind = kind;
  ride.course = course;
  ride.started = clock.elapsedTime;
  ride.savedFov = camera.fov;
  camera.fov = 56;
  camera.updateProjectionMatrix();
  scene.fog.near = 70;
  scene.fog.far = 380;
  controls.enabled = false;
  Object.values(buttons).forEach((el) => el.classList.remove("active"));
  setRideButtons();
  if (hint) {
    hint.textContent =
      kind === "helter"
        ? "riding the helter-skelter · press Esc to stop"
        : "riding the mirror tunnel · press Esc to stop";
  }
}

function stopRide({ finished = false } = {}) {
  if (!ride.active) return;
  ride.active = false;
  controls.enabled = true;
  camera.fov = finished ? 42 : ride.savedFov;
  camera.updateProjectionMatrix();
  scene.fog.near = 90;
  scene.fog.far = 420;
  if (finished) {
    controls.target.copy(ride.course.endLook);
  } else {
    const dir = new THREE.Vector3();
    camera.getWorldDirection(dir);
    controls.target.copy(camera.position).addScaledVector(dir, 10);
  }
  goalPos.copy(camera.position);
  goalTarget.copy(controls.target);
  controls.update();
  setRideButtons();
  if (hint) hint.textContent = HINT;
}

rideButton?.addEventListener("click", () => (ride.active ? stopRide() : startRide("helter")));
tunnelButton?.addEventListener("click", () => (ride.active ? stopRide() : startRide("tunnel")));

/* -------------------------------------------------- the guided tour */

// One button (or T) flies a slow loop round the best views, pausing at each so
// a first-time visitor sees the whole park without clicking through it. Any
// drag, view button or Escape stops the tour where it is.
const TOUR = ["show", "mirror", "spook", "house", "carnival", "bridge", "midway", "ring", "3d"];
const TOUR_DWELL = 5.2;
const tour = { active: false, index: 0, nextAt: 0 };
const tourButton = document.getElementById("tourPark");

function startTour() {
  if (ride.active) stopRide();
  tour.active = true;
  tour.index = 0;
  applyView(TOUR[0]);
  tour.nextAt = clock.elapsedTime + TOUR_DWELL;
  if (tourButton) {
    tourButton.textContent = "Stop the tour (T)";
    tourButton.classList.add("on");
  }
}

function stopTour(hold = true) {
  if (!tour.active) return;
  tour.active = false;
  if (hold) {
    // keep the camera where it is, so stopping mid-flight does not snap away
    goalPos.copy(camera.position);
    goalTarget.copy(controls.target);
  }
  if (tourButton) {
    tourButton.textContent = "Tour the park (T)";
    tourButton.classList.remove("on");
  }
}

function toggleTour() {
  if (tour.active) stopTour();
  else startTour();
}

tourButton?.addEventListener("click", toggleTour);

/* -------------------------------------------------- clicks in the park */

// Builders tag the pieces that answer a click: the two rides, the big wheel,
// the wall of death, the Grand Top and the three big tents. The pointer picks
// the nearest tagged piece under the cursor and runs its action.
const clickables = [];
root.traverse((o) => {
  if (o.userData && o.userData.click) clickables.push(o);
});
const raycaster = new THREE.Raycaster();
const pointer = new THREE.Vector2();
let pointerDown = null;

function clickTargetAt(event) {
  const rect = renderer.domElement.getBoundingClientRect();
  pointer.set(
    ((event.clientX - rect.left) / rect.width) * 2 - 1,
    -((event.clientY - rect.top) / rect.height) * 2 + 1,
  );
  raycaster.setFromCamera(pointer, camera);
  const hits = raycaster.intersectObjects(clickables, true);
  if (!hits.length) return null;
  let o = hits[0].object;
  while (o && !(o.userData && o.userData.click)) o = o.parent;
  return o || null;
}

function runClick(target) {
  if (!target) return;
  const kind = target.userData.click;
  if (kind === "helter") startRide("helter");
  else if (kind === "tunnel") startRide("tunnel");
  else if (kind === "wheel") motion.kick(target.userData.kick, { gain: 8, dur: 6 });
  else if (kind === "wall") motion.kick(target.userData.kick, { gain: 12, dur: 8 });
  else if (kind === "grandtop") {
    for (const k of target.userData.kicks || []) motion.kick(k, { gain: 5, dur: 6 });
  } else if (kind === "tent") {
    const lamp = target.userData.lamp;
    if (lamp) lamp.intensity = lamp.intensity > 0 ? 0 : lamp.userData.power || 34;
  } else if (kind === "key") {
    if (expansion.pickKey()) {
      updateQuest();
      say("Key taken. Take it to the Klown Gate and answer the riddle.");
    }
  } else if (kind === "door") {
    const res = expansion.clickGate();
    updateQuest();
    if (res === "riddle") {
      openGatePuzzle();
      say("The Klownlock Gate asks a riddle.");
    } else if (res === "sulking") say("The gate is sulking after its teeth snapped. Wait a moment.");
    else if (res === "open") {
      closeGatePuzzle();
      say("The Klown Gate swings open.");
    } else if (res === "snap") {
      closeGatePuzzle();
      say("The hidden mechanism! The leaves snap shut, teeth bar the gate and the klown faces honk. Sealed for 10 minutes.");
    } else if (res === "sealed") say("The Klown Gate is sealed by its own teeth. It opens again after 10 minutes.");
  } else if (kind === "shop") {
    say("The Tilted Teacup Exchange. Mags 'Teeth' Volgrin sells blacklight paint, key blanks, klown masks, canned heat and pit spikes.");
  } else if (kind === "warden") {
    const res = expansion.hitWarden();
    if (res.already) say("The warden head is already broken.");
    else if (res.result === "miss") {
      say(
        `Attack ${res.attack} against AC ${res.ac}: miss. The warden head takes no damage and no klown reacts.`,
      );
    } else if (res.result === "broken") {
      say(
        `Attack ${res.attack} against AC ${res.ac}: Warden head broken! ${res.panicked} of ${res.total} klowns fail the DC 13 Wisdom save and panic for 1 minute.`,
      );
    } else if (res.result === "hit") {
      say(
        `Attack ${res.attack} against AC ${res.ac}: warden head hit (${res.hp}/${res.maxHp} hp). ${res.panicked} of ${res.total} klowns fail the DC 13 Wisdom save and panic for 1 minute.`,
      );
    } else say("The warden head is already broken.");
  } else if (kind === "pit") {
    say("Spiked pit. Keep to the doors.");
  }
}

/* ------------------------------------------- the Klownlock Gate riddle */

const gatePuzzleEl = document.getElementById("gatePuzzle");
const gatePuzzleStatus = document.getElementById("gatePuzzleStatus");

function openGatePuzzle() {
  if (!gatePuzzleEl) return;
  gatePuzzleEl.hidden = false;
  if (gatePuzzleStatus) {
    gatePuzzleStatus.textContent = expansion.state.hasKey
      ? "You carry the oversized key. The padlock wears a riddle round its shackle."
      : "The padlock wears a riddle round its shackle. You do not carry the oversized key yet.";
  }
}
function closeGatePuzzle() {
  if (gatePuzzleEl) gatePuzzleEl.hidden = true;
}
function answerGate(answer) {
  const res = expansion.answerGate(answer);
  updateQuest();
  let msg = "";
  if (res === "open") {
    closeGatePuzzle();
    msg =
      "The key turns. The Klown Gate swings open, and a neon stash lies in the threshold: junk jewellery, bottled fuel and a sealed ticket tin (300 gp).";
  } else if (res === "need-key") {
    msg =
      "The lock laughs: 'You know my name, but you do not carry me home.' Find the key under the big top.";
  } else if (res === "wrong") {
    msg = "Wrong answer! The teeth trap snaps shut. The gate bites, honks and sulks for a minute.";
  } else if (res === "sulking") {
    msg = "The gate is sulking after its teeth snapped. Wait a moment.";
  } else if (res === "already") {
    closeGatePuzzle();
    msg = "The Klown Gate is already open.";
  }
  if (gatePuzzleStatus && res !== "open" && res !== "already") gatePuzzleStatus.textContent = msg;
  say(msg);
}
function pickGate() {
  const res = expansion.pickGate();
  updateQuest();
  const msg =
    res === "trapped"
      ? "The lock bites down! Teeth trap: 2d6 piercing, DC 14 Dexterity save or be pushed 5 feet back. The gate sulks for a minute."
      : res === "sulking"
        ? "The gate is already sulking. Wait a moment."
        : "The Klown Gate is already unlocked.";
  if (gatePuzzleStatus) gatePuzzleStatus.textContent = msg;
  say(msg);
}
gatePuzzleEl?.addEventListener("click", (event) => {
  const btn = event.target.closest("button");
  if (!btn) return;
  if (btn.dataset.answer) answerGate(btn.dataset.answer);
  else if (btn.id === "gatePick") pickGate();
  else if (btn.id === "gateClose") closeGatePuzzle();
});

renderer.domElement.addEventListener("pointerdown", (event) => {
  pointerDown = { x: event.clientX, y: event.clientY, button: event.button };
  if (tour.active) stopTour();
});
renderer.domElement.addEventListener("pointerup", (event) => {
  const down = pointerDown;
  pointerDown = null;
  if (!down || ride.active || down.button !== 0) return;
  if (Math.hypot(event.clientX - down.x, event.clientY - down.y) > 6) return;
  const target = clickTargetAt(event);
  if (target) runClick(target);
});
renderer.domElement.addEventListener("pointermove", (event) => {
  if (ride.active) return;
  renderer.domElement.style.cursor = clickTargetAt(event) ? "pointer" : "";
});

/* ------------------------------------------- the dusk and blacklight switch */

// One key (N), or the Dusk button under the ride button, drops the sun to a
// violet moon, turns the sky, fog, fill and reflections to night, and lights
// six violet lamps over the blacklight end: two under the midway canopy, one at
// the Crooked House front, one in the blacklight tent, one at the gate arch and
// one down the alley. The unlit neon, signs and UV paint then show at full
// strength, and the bulbs and blacklight tubes brighten.
const DAY = {
  fog: scene.fog.color.clone(),
  sunColor: sun.color.clone(),
  sunIntensity: sun.intensity,
  hemiSky: hemi.color.clone(),
  hemiGround: hemi.groundColor.clone(),
  hemiIntensity: hemi.intensity,
  rimColor: rim.color.clone(),
  rimIntensity: rim.intensity,
  env: scene.environmentIntensity,
  glow: mats.uvGlow.opacity,
  lamp: mats.lamp.color.clone(),
  uvLamp: mats.uvLamp.color.clone(),
};
const DUSK = {
  fog: new THREE.Color(0x160f2c),
  sunColor: new THREE.Color(0x93a2e6),
  sunIntensity: 0.62,
  hemiSky: new THREE.Color(0x41348a),
  hemiGround: new THREE.Color(0x171029),
  hemiIntensity: 1.15,
  rimColor: new THREE.Color(0x8a5cff),
  rimIntensity: 0.85,
  env: 0.26,
  glow: 0.62,
  lamp: mats.lamp.color.clone().multiplyScalar(1.25),
  uvLamp: mats.uvLamp.color.clone().multiplyScalar(1.5),
};

// the violet blacklight lamps stand at the spots the UV tubes and hoods mark;
// they sit in the scene at zero strength by day, so the switch costs no rebuild
const duskLamps = [];
{
  const fh = section("funhouse");
  const a = portalOf(fh).angle;
  const lampAt = (x, y, z, intensity, distance) => {
    const lamp = new THREE.PointLight(0xb064ff, 0, distance, 2);
    lamp.position.set(x, y, z);
    lamp.userData.dusk = intensity;
    lamp.name = "blacklight lamp";
    scene.add(lamp);
    duskLamps.push(lamp);
  };
  // two under the black canopy over the funhouse stretch of the midway
  for (const t of [a - 0.22, a + 0.22]) {
    const p = ringPoint(t, BOWL.rMid + 0.4);
    lampAt(p.x, WALL_BASE + 3.4, p.z, 34, 17);
  }
  // over the UV clowns at the Crooked House front
  const front = sectionPoint(fh, 0.4, 5.8);
  lampAt(front.x, WALL_BASE + 4.0, front.z, 34, 18);
  // inside the blacklight tent of the Dark Carnival
  const tent = CARNIVAL.tents.find((t) => t.id === "blacklight");
  lampAt(tent.x, WALL_BASE + 4.2, tent.z, 46, 22);
  // at the klown face on the gate arch, and down the crooked alley
  lampAt(11.2, WALL_BASE + 4.4, -45.2, 26, 15);
  const alley = SUMP_ALLEY[3];
  lampAt(alley.x, WALL_BASE + 3.0, alley.z, 26, 15);
}

const DUSK_FADE = 1.5;
const dusk = { active: false, mix: 0, target: 0 };
const duskButton = document.getElementById("duskToggle");

function updateDuskButton() {
  if (!duskButton) return;
  duskButton.textContent = dusk.active ? "Back to daylight (N)" : "Dusk · blacklight (N)";
  duskButton.classList.toggle("on", dusk.active);
  duskButton.setAttribute("aria-pressed", String(dusk.active));
}

// blend every light, the fog, the reflections and the backdrop by `m`: 0 is
// full day, 1 is full dusk
function applyDusk(m) {
  scene.fog.color.lerpColors(DAY.fog, DUSK.fog, m);
  sun.color.lerpColors(DAY.sunColor, DUSK.sunColor, m);
  sun.intensity = THREE.MathUtils.lerp(DAY.sunIntensity, DUSK.sunIntensity, m);
  hemi.color.lerpColors(DAY.hemiSky, DUSK.hemiSky, m);
  hemi.groundColor.lerpColors(DAY.hemiGround, DUSK.hemiGround, m);
  hemi.intensity = THREE.MathUtils.lerp(DAY.hemiIntensity, DUSK.hemiIntensity, m);
  rim.color.lerpColors(DAY.rimColor, DUSK.rimColor, m);
  rim.intensity = THREE.MathUtils.lerp(DAY.rimIntensity, DUSK.rimIntensity, m);
  scene.environment = m >= 0.5 ? envNight : envDay;
  scene.environmentIntensity = THREE.MathUtils.lerp(DAY.env, DUSK.env, m);
  mats.uvGlow.opacity = THREE.MathUtils.lerp(DAY.glow, DUSK.glow, m);
  mats.lamp.color.lerpColors(DAY.lamp, DUSK.lamp, m);
  mats.uvLamp.color.lerpColors(DAY.uvLamp, DUSK.uvLamp, m);
  for (const lamp of duskLamps) lamp.intensity = lamp.userData.dusk * m;
  drawSky(m);
}

// Dusk falls over about a second and a half in the render loop; `instant` and
// reduced motion cut straight to the end state.
function setDusk(on, { instant = false } = {}) {
  on = Boolean(on);
  dusk.active = on;
  dusk.target = on ? 1 : 0;
  updateDuskButton();
  if (instant || reducedMotion) {
    dusk.mix = dusk.target;
    applyDusk(dusk.mix);
  }
}

function toggleDusk() {
  setDusk(!dusk.active);
}

duskButton?.addEventListener("click", toggleDusk);

if (START_DUSK) setDusk(true, { instant: true });

/* -------------------------------------------------- optional park sound */

// Off by default: the ambience starts only when the visitor clicks Sound or
// presses S, because browsers block audio before a user action.
const sound = createAmbience();
const soundButton = document.getElementById("soundToggle");

function updateSoundButton() {
  if (!soundButton) return;
  soundButton.textContent = sound.on ? "Sound off (S)" : "Sound on (S)";
  soundButton.classList.toggle("on", sound.on);
  soundButton.setAttribute("aria-pressed", String(sound.on));
}

function toggleSound() {
  sound.toggle();
  updateSoundButton();
}

soundButton?.addEventListener("click", toggleSound);
updateSoundButton();

/* -------------------------------------------------- keys and the HUD */

const VIEW_KEYS = ["3d", "ring", "midway", "show", "plan"];

window.addEventListener("keydown", (event) => {
  if (event.repeat || event.ctrlKey || event.metaKey || event.altKey) return;
  const el = event.target;
  if (el && (el.tagName === "INPUT" || el.tagName === "TEXTAREA" || el.isContentEditable)) return;
  if (event.key === "Escape") {
    if (ride.active) stopRide();
    if (tour.active) stopTour();
    closeGatePuzzle();
    return;
  }
  if (event.key === "n" || event.key === "N") {
    event.preventDefault();
    toggleDusk();
    return;
  }
  const num = Number(event.key);
  if (num >= 1 && num <= 5) {
    setView(VIEW_KEYS[num - 1]);
    return;
  }
  if (event.key === "t" || event.key === "T") toggleTour();
  else if (event.key === "r" || event.key === "R") {
    if (ride.active) stopRide();
    else startRide("helter");
  } else if (event.key === "m" || event.key === "M") {
    if (ride.active) stopRide();
    else startRide("tunnel");
  } else if (event.key === "s" || event.key === "S") toggleSound();
});

// on a phone the panel starts folded to a title bar; the Menu button opens it
const hud = document.querySelector(".hud");
const hudToggle = document.getElementById("hudToggle");
function setHudCollapsed(collapsed) {
  if (!hud || !hudToggle) return;
  hud.classList.toggle("collapsed", collapsed);
  hudToggle.textContent = collapsed ? "Menu" : "Hide";
  hudToggle.setAttribute("aria-expanded", String(!collapsed));
}
setHudCollapsed(window.matchMedia("(max-width: 640px)").matches);
hudToggle?.addEventListener("click", () => setHudCollapsed(!hud.classList.contains("collapsed")));

// handles for scripted stills: lets a screenshot tool frame the yard exactly
window.riverwatch = {
  scene,
  camera,
  controls,
  renderer,
  setView,
  // the same place as a game or map tool can read it
  levelData: buildLevelData(root, { variant: WAR ? "war" : "base" }),
  motion,
  ride,
  startRide,
  stopRide,
  courses: { helter: helterCourse, tunnel: tunnelCourse },
  tour,
  startTour,
  stopTour,
  toggleTour,
  dusk,
  setDusk,
  toggleDusk,
  sound,
  toggleSound,
  expansion,
  worldsmith: { parts: attractionList(), baseline: BASELINE_TEMPLATE },
  clickables,
  get reducedMotion() {
    return reducedMotion;
  },
  jump(pos, target) {
    camera.position.copy(pos);
    controls.target.copy(target);
    goalPos.copy(pos);
    goalTarget.copy(target);
    controls.update();
  },
};

window.addEventListener("resize", () => {
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(window.innerWidth, window.innerHeight);
});

// The sun never moves and nothing in the sun's path turns fast, so the shadow
// map is drawn once instead of every frame: the shadow pass then costs nothing
// and the shadows stay on at any frame rate.
renderer.shadowMap.autoUpdate = false;
renderer.shadowMap.needsUpdate = true;

// A weak graphics chip draws this scene slowly, and then the camera crawl makes
// the view buttons look dead. Judge that by the time the draw itself takes, not
// by the gap between frames: a tab that throttles its animation frames looks
// slow while the draw is quick. Only the pixel ratio steps down, and only after
// half a second of genuinely slow frames, so shadows and resolution stay.
const STEPS = [1, 0.8, 0.65];
let qualityStep = 0;
let slowFor = 0;

function adaptQuality(renderMs) {
  if (qualityStep >= STEPS.length - 1) return;
  slowFor = renderMs > 26 ? slowFor + renderMs : Math.max(0, slowFor - renderMs * 2);
  if (slowFor < 600) return;
  slowFor = 0;
  qualityStep += 1;
  renderer.setPixelRatio(STEPS[qualityStep]);
  renderer.setSize(window.innerWidth, window.innerHeight);
}

// time-based easing, so a view change takes the same wall-clock time on a slow
// software renderer as on a fast GPU
const clock = new THREE.Clock();
renderer.setAnimationLoop(() => {
  const raw = clock.getDelta();
  // the pad and the wall settle on the first frames, so keep the shadow map
  // fresh while it does, then leave it alone
  if (clock.elapsedTime < 2.5) renderer.shadowMap.needsUpdate = true;
  motion.update(clock.elapsedTime);

  // dusk falls over about a second and a half
  if (dusk.mix !== dusk.target) {
    const step = Math.min(Math.max(raw, 0), 0.25) / DUSK_FADE;
    dusk.mix =
      dusk.mix < dusk.target ? Math.min(dusk.target, dusk.mix + step) : Math.max(dusk.target, dusk.mix - step);
    applyDusk(dusk.mix);
  }

  // the guided tour steps on to its next view when the dwell is over
  if (tour.active && !ride.active && clock.elapsedTime >= tour.nextAt) {
    tour.index += 1;
    if (tour.index >= TOUR.length) {
      stopTour(false);
    } else {
      applyView(TOUR[tour.index]);
      tour.nextAt = clock.elapsedTime + TOUR_DWELL;
    }
  }

  if (ride.active) {
    // the ride drives the camera along its course: down the chute or through the tunnel
    const p = (clock.elapsedTime - ride.started) / ride.course.duration;
    const pose = helterRidePose(ride.course, p);
    camera.position.copy(pose.pos);
    camera.lookAt(pose.look);
    if (p >= 1) stopRide({ finished: true });
  } else {
    // ease on the real frame time, so a slow frame lands the new view at once
    // instead of crawling towards it over several seconds
    const k = reducedMotion ? 1 : 1 - Math.exp(-Math.min(raw, 1) * 8);
    camera.position.lerp(goalPos, k);
    controls.target.lerp(goalTarget, k);
    controls.update();
  }
  // let the klowns know where the nearest non-klown creature is (the viewer)
  expansion.setViewer(camera.position);
  const drawAt = performance.now();
  renderer.render(scene, camera);
  adaptQuality(performance.now() - drawAt);
});
