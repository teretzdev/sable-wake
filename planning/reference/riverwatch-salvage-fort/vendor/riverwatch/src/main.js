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
import { skyTexture } from "./textures.js";

const app = document.getElementById("app");

// the war-party variant keeps the circuit and adds the armoury
const WAR = new URLSearchParams(location.search).get("variant") === "war";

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
scene.background = sky;

const pmrem = new THREE.PMREMGenerator(renderer);
scene.environment = pmrem.fromEquirectangular(sky).texture;
scene.environmentIntensity = 0.55;
scene.fog = new THREE.Fog(0xb0aa9d, 150, 540);

const camera = new THREE.PerspectiveCamera(42, window.innerWidth / window.innerHeight, 0.5, 3000);

const centre = POLY.reduce((acc, p) => acc.add(p), new THREE.Vector2()).multiplyScalar(1 / POLY.length);

// Stand off the South Gate: that face points into the low sun, so the whole car
// wall reads lit instead of in its own shadow. The war variant instead frames
// the North Gate, where a flamethrower is firing. Both anchors are gates, so a
// change to the plan keeps the framing.
const mainGate = GATES.find((g) => g.main);
const southGate = GATES.find((g) => g.name === "South Gate");
const anchorAt = WAR ? mainGate.at.clone() : southGate.at.clone();
const anchor = closestOnPath(POLY, anchorAt);
const out = outwardNormal(anchor.point, anchor.dir, POLY);
// the war variant pulls further back and climbs, so the wall face, the gun
// trucks in the gateway and the flamethrower jet all sit in the frame
const faceStand = WAR ? 42 : 30;
const faceLift = WAR ? 13.5 : 4.2;
const faceSide = WAR ? 9 : 13;
const faceAim = WAR ? 2.6 : 4.6;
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
controls.minDistance = 12;
controls.maxDistance = 900;
controls.maxPolarAngle = Math.PI * 0.492;

const VIEWS = {
  "3d": {
    // the war variant steps in a little, so the trucks and cranes carry, and
    // looks a touch north-west so the prow clears the HUD panel
    pos: new THREE.Vector3(
      centre.x + (WAR ? 104 : 112),
      WAR ? 110 : 118,
      centre.y + (WAR ? 126 : 136),
    ),
    target: new THREE.Vector3(centre.x + (WAR ? -4 : 0), 2, centre.y + (WAR ? -4 : 0)),
  },
  wall: {
    pos: facePos,
    target: faceTarget,
  },
  plan: {
    // far up with a long lens, so the circuit reads flat like the drawn map
    // aimed a little north of centre, so the circuit clears the HUD panel
    pos: new THREE.Vector3(centre.x, 640, centre.y),
    target: new THREE.Vector3(centre.x, 0, centre.y),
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

scene.add(new THREE.HemisphereLight(0xb9cddb, 0x594936, 1.7));

const rim = new THREE.DirectionalLight(0xd7dee4, 1.0);
rim.position.set(centre.x + 120, 56, centre.y - 120);
scene.add(rim);

// build it
const { root, field, war, motion } = buildSite({ variant: WAR ? "war" : "base" });
scene.add(root);

document.getElementById("cars").textContent = field.count.toLocaleString("en-GB");
document.getElementById("length").textContent = Math.round(perimeter(POLY)).toLocaleString("en-GB");
document.getElementById("gates").textContent = String(GATES.length);

if (WAR) {
  document.getElementById("eyebrow").textContent = "Riverwatch — war party";
  document.getElementById("title").textContent = "Guns on the ramparts";
  document.getElementById("blurb").textContent =
    "The same circuit, garrisoned: a .50 cal on every bastion, armoured box trucks " +
    "in a motor pool on the works apron and on the approaches, flamethrowers firing " +
    "across the north gate and the old bridge, and cranes still working the yard.";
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
  wall: document.getElementById("viewWall"),
  plan: document.getElementById("viewPlan"),
};

// the plan camera sits 250 m up, where the scene fog would wash the yard out,
// so each framing carries its own fog range
const FOG = { "3d": [150, 540], wall: [120, 480], plan: [620, 2000] };

function setView(name) {
  const view = VIEWS[name];
  goalPos.copy(view.pos);
  goalTarget.copy(view.target);
  const [near, far] = FOG[name];
  scene.fog.near = near;
  scene.fog.far = far;
  camera.fov = name === "plan" ? 17 : 42;
  // straight down, the camera's up vector decides which way the plan faces:
  // pin it to north-up so every still and every visit shows the same plan
  camera.up.set(0, name === "plan" ? 0 : 1, name === "plan" ? -1 : 0);
  camera.updateProjectionMatrix();
  Object.entries(buttons).forEach(([key, el]) => el.classList.toggle("active", key === name));
}

Object.entries(buttons).forEach(([name, el]) => el.addEventListener("click", () => setView(name)));

// handles for scripted stills: lets a screenshot tool frame the yard exactly
window.riverwatch = {
  scene,
  camera,
  controls,
  setView,
  // the same place as a game or map tool can read it
  levelData: buildLevelData(root, { variant: WAR ? "war" : "base" }),
  motion,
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

// time-based easing, so a view change takes the same wall-clock time on a slow
// software renderer as on a fast GPU
const clock = new THREE.Clock();
renderer.setAnimationLoop(() => {
  const dt = Math.min(clock.getDelta(), 0.5);
  motion.update(clock.elapsedTime);
  const k = 1 - Math.exp(-dt * 6);
  camera.position.lerp(goalPos, k);
  controls.target.lerp(goalTarget, k);
  controls.update();
  renderer.render(scene, camera);
});
