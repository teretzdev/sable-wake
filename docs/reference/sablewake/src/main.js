import * as THREE from "three";
import { GLTFLoader } from "three/addons/loaders/GLTFLoader.js";
import { OrbitControls } from "three/addons/controls/OrbitControls.js";
import { EffectComposer } from "three/addons/postprocessing/EffectComposer.js";
import { RenderPass } from "three/addons/postprocessing/RenderPass.js";
import { UnrealBloomPass } from "three/addons/postprocessing/UnrealBloomPass.js";
import { OutputPass } from "three/addons/postprocessing/OutputPass.js";
import "./style.css";

const $ = (sel, root = document) => root.querySelector(sel);
const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
const esc = (v) => String(v ?? "").replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
const clamp = (v, lo, hi) => Math.min(hi, Math.max(lo, v));
const easeInOut = (t) => (t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2);
const DAY = 86400000;

const KIND_LABEL = {
  landmark: "Landmark", civic: "Civic", service: "City service", nightlife: "Nightlife", shop: "Shop",
  retail: "Retail", gang: "Gang territory", player: "Player crew", mecha: "Mecha facility", industrial: "Industry",
};
const KIND_ICON = {
  landmark: "◆", civic: "▣", service: "✚", nightlife: "♪", shop: "▤", retail: "⛽",
  gang: "☠", player: "★", mecha: "⬢", industrial: "▥",
};
const MONTHS = ["JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC"];
const MONTHS_LONG = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];

const VIEWS = {
  overview: { pos: [630, 515, 800], target: [-36, 8, 10] },
  square: { pos: [18, 58, 154], target: [-64, 10, 78] },
  neon: { pos: [160, 30, -124], target: [-12, 10, -174] },
  mecha: { pos: [478, 88, 32], target: [365, 10, -108] },
  foundry: { pos: [-84, 122, 382], target: [-218, 15, 195] },
  marina: { pos: [440, 118, 452], target: [232, 10, 168] },
};
const DISTRICT_VIEWS = {
  "meridian-core": { pos: [185, 125, 255], target: [-28, 11, 56] },
  "neon-row": { pos: [182, 52, -96], target: [-8, 12, -176] },
  "the-stack": { pos: [-52, 152, 106], target: [-232, 32, -110] },
  "foundry-flats": { pos: [-84, 124, 386], target: [-222, 15, 192] },
  "glasswater": { pos: [470, 154, 274], target: [236, 38, 46] },
  "undertow": { pos: [154, 100, 388], target: [-8, 13, 200] },
  "rustline-yard": { pos: [484, 92, 34], target: [365, 10, -112] },
};
const FILTERS = [
  { id: "all", label: "All" }, { id: "nightlife", label: "Nightlife" }, { id: "shops", label: "Shops" },
  { id: "fuel", label: "Fuel" }, { id: "liquor", label: "Liquor" }, { id: "dispensary", label: "Dispensary" },
  { id: "services", label: "Services" }, { id: "gangs", label: "Gangs & crew" }, { id: "mecha", label: "Mecha" },
];
const VENUE_SITES = [
  [/Static Bloom/i, "static-bloom"], [/The Glitch/i, "the-glitch"], [/The Anchor/i, "anchor"], [/Rustline Mecha Bay/i, "mecha-bay"],
  [/Rustline Checkpoint/i, "mech-parking"], [/Tideglass/i, "tideglass-hotel"], [/Meridian Square/i, "city-square"],
  [/Precinct 9/i, "pd"], [/Stack Market/i, "stack-market"], [/Cloud Nine/i, "cloud-nine"], [/The Drain/i, "drain-club"],
  [/Noodle Circuit/i, "noodle-circuit"], [/Quay Hardware/i, "quay-hardware"], [/Last Stop Fuel/i, "last-stop"],
  [/Glasswater Marina/i, "marina-office"], [/Sulfate|Sulfur/i, "sulfur-garage"], [/Undertow/i, null], [/Neon Row/i, null],
  [/Foundry/i, null], [/Glasswater/i, null], [/The Stack/i, null],
];

let scene, camera, renderer, controls, composer, bloomPass, raycaster, model;
let data = null;
let siteLookup = {};
let allSites = [];
let districtById = {};
let trains = [];
let trainAnimEnabled = true;
let trainTime = 0;
let metroPaths = {};
let clock;
let camTween = null;
let selectedSite = null;
let lastFocus = null;
let lastRoute = null;
let lastRouteLabel = "Show in list";
let activeQuick = "overview";
let currentDetailAccent = "#13e0ff";
let pointerDown = null;

init().catch((err) => {
  console.error(err);
  const status = $("#loader-status");
  if (status) status.textContent = "Could not start: " + (err?.message || err);
});

async function init() {
  clock = new THREE.Clock();
  setLoader(6, "Reading city records…");
  const [city, sitesDoc, lore, sceneData] = await Promise.all([
    fetch("./data/city.json").then((r) => r.json()),
    fetch("./data/sites.json").then((r) => r.json()),
    fetch("./data/lore.json").then((r) => r.json()),
    fetch("./scene.json").then((r) => r.json()),
  ]);
  data = { city, sites: sitesDoc.sites, lore, scene: sceneData };
  districtById = Object.fromEntries(city.districts.map((d) => [d.id, d]));
  const extra = sceneData.sites
    .filter((s) => !data.sites.some((x) => x.id === s.id))
    .map((s) => ({ ...s, kind: s.kind || "service", w: s.id === "foundry-docks" ? 210 : 40, d: s.id === "foundry-docks" ? 74 : 40, facing: s.id === "foundry-docks" ? "S" : "S", desc: "Foundry Docks — four cargo piers, two gantry cranes, a container yard, and the Tideborn smuggling berths. The sunken cargo skiff lies under the second crane." }));
  allSites = [...data.sites, ...extra];
  siteLookup = Object.fromEntries(allSites.map((s) => [s.id, s]));

  setupScene();
  setupUI();
  renderer.setAnimationLoop(animate);

  setLoader(14, "Summoning the island…");
  const loader = new GLTFLoader();
  loader.load(
    "./models/Sablewake.glb",
    (gltf) => {
      model = gltf.scene;
      model.traverse((o) => {
        if (o.isMesh) {
          o.frustumCulled = true;
          const mats = Array.isArray(o.material) ? o.material : [o.material];
          for (const m of mats) {
            if (!m) continue;
            if (m.map) m.map.anisotropy = Math.min(8, renderer.capabilities.getMaxAnisotropy());
          }
        }
      });
      scene.add(model);
      setupTrains();
      setLoader(100, "Welcome to Sablewake");
      setTimeout(() => {
        const el = $("#loader");
        el.classList.add("done");
        setTimeout(() => el.remove(), 900);
      }, 320);
    },
    (ev) => {
      if (ev.total) {
        const pct = Math.min(97, 14 + Math.round((ev.loaded / ev.total) * 82));
        setLoader(pct, "Raising towers and neon…");
      }
    },
    (err) => {
      console.error(err);
      setLoader(100, "Could not load the 3D model. Run npm run build:city first.");
    }
  );
}

function setLoader(pct, status) {
  const fill = $("#loader-fill");
  if (fill) fill.style.width = `${pct}%`;
  const p = $("#loader-pct");
  if (p) p.textContent = `${pct}%`;
  const s = $("#loader-status");
  if (s && status) s.textContent = status;
}

// ------------------------------------------------------------------ three.js scene
function setupScene() {
  const viewport = $("#viewport");
  scene = new THREE.Scene();
  scene.fog = new THREE.Fog(0x0b1f36, 1050, 3200);

  camera = new THREE.PerspectiveCamera(42, window.innerWidth / window.innerHeight, 0.5, 6500);
  camera.position.set(...VIEWS.overview.pos);

  renderer = new THREE.WebGLRenderer({ antialias: true, powerPreference: "high-performance" });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
  renderer.setSize(window.innerWidth, window.innerHeight);
  renderer.outputColorSpace = THREE.SRGBColorSpace;
  renderer.toneMapping = THREE.ACESFilmicToneMapping;
  renderer.toneMappingExposure = 1.05;
  viewport.appendChild(renderer.domElement);

  controls = new OrbitControls(camera, renderer.domElement);
  controls.target.set(...VIEWS.overview.target);
  controls.enableDamping = true;
  controls.dampingFactor = 0.065;
  controls.rotateSpeed = 0.55;
  controls.zoomSpeed = 0.9;
  controls.panSpeed = 0.8;
  controls.minDistance = 22;
  controls.maxDistance = 1600;
  controls.maxPolarAngle = Math.PI * 0.496;
  controls.update();

  raycaster = new THREE.Raycaster();
  pointerDown = null;
  renderer.domElement.addEventListener("pointerdown", (e) => {
    pointerDown = { x: e.clientX, y: e.clientY, button: e.button };
  });
  renderer.domElement.addEventListener("pointerup", (e) => {
    if (!pointerDown || pointerDown.button !== 0) { pointerDown = null; return; }
    const moved = Math.hypot(e.clientX - pointerDown.x, e.clientY - pointerDown.y);
    pointerDown = null;
    if (moved > 6 || !model) return;
    pickSite(e);
  });

  buildSky();
  buildLights();
  setupPost();
  window.addEventListener("resize", onResize);
}

function buildSky() {
  const skyGeo = new THREE.SphereGeometry(3400, 32, 18);
  const skyMat = new THREE.ShaderMaterial({
    side: THREE.BackSide,
    depthWrite: false,
    fog: false,
    uniforms: {
      cTop: { value: new THREE.Color(0x02040b) },
      cMid: { value: new THREE.Color(0x08172e) },
      cHorizon: { value: new THREE.Color(0x1b3554) },
    },
    vertexShader: `varying vec3 vPos; void main(){ vPos = position; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }`,
    fragmentShader: `
      varying vec3 vPos; uniform vec3 cTop; uniform vec3 cMid; uniform vec3 cHorizon;
      void main(){
        float h = normalize(vPos).y;
        vec3 c = mix(cHorizon, cMid, smoothstep(-0.08, 0.16, h));
        c = mix(c, cTop, smoothstep(0.12, 0.72, h));
        float glow = exp(-abs(h) * 16.0);
        c += vec3(0.07, 0.16, 0.27) * glow * 0.7;
        gl_FragColor = vec4(c, 1.0);
      }`,
  });
  const sky = new THREE.Mesh(skyGeo, skyMat);
  sky.renderOrder = -10;
  scene.add(sky);

  // stars
  const starCount = 950;
  const pos = new Float32Array(starCount * 3);
  let seed = 2089;
  const rnd = () => { seed = (seed * 1664525 + 1013904223) >>> 0; return seed / 4294967296; };
  for (let i = 0; i < starCount; i++) {
    const theta = rnd() * Math.PI * 2;
    const y = 0.08 + rnd() * 0.92;
    const r = 3000;
    const horiz = Math.sqrt(Math.max(0, 1 - y * y));
    pos[i * 3] = Math.cos(theta) * horiz * r;
    pos[i * 3 + 1] = y * r;
    pos[i * 3 + 2] = Math.sin(theta) * horiz * r;
  }
  const starGeo = new THREE.BufferGeometry();
  starGeo.setAttribute("position", new THREE.BufferAttribute(pos, 3));
  const starMat = new THREE.PointsMaterial({ color: 0xcfe6ff, size: 2.4, sizeAttenuation: true, transparent: true, opacity: 0.82, depthWrite: false, fog: false });
  scene.add(new THREE.Points(starGeo, starMat));

  // moon glow
  const moon = new THREE.Mesh(new THREE.CircleGeometry(78, 40), new THREE.MeshBasicMaterial({ color: 0xcfe4ff, fog: false, transparent: true, opacity: 0.88 }));
  moon.position.set(-1500, 1080, -2100);
  moon.lookAt(0, 200, 0);
  scene.add(moon);
  const halo = new THREE.Mesh(new THREE.CircleGeometry(150, 40), new THREE.MeshBasicMaterial({ color: 0x4f86c6, fog: false, transparent: true, opacity: 0.16, depthWrite: false, blending: THREE.AdditiveBlending }));
  halo.position.copy(moon.position).multiplyScalar(0.995);
  halo.lookAt(0, 200, 0);
  scene.add(halo);
}

function buildLights() {
  scene.add(new THREE.HemisphereLight(0x7fd8ff, 0x1c1032, 1.15));
  scene.add(new THREE.AmbientLight(0x2a3a5a, 0.5));

  const moon = new THREE.DirectionalLight(0xb9d4ff, 2.25);
  moon.position.set(-520, 680, -300);
  scene.add(moon);

  const fill = new THREE.DirectionalLight(0xff7bb8, 0.55);
  fill.position.set(420, 240, 520);
  scene.add(fill);

  const neonPink = new THREE.PointLight(0xff2e88, 15000, 460, 2);
  neonPink.position.set(35, 26, -170);
  scene.add(neonPink);
  const corpCyan = new THREE.PointLight(0x13e0ff, 30000, 600, 2);
  corpCyan.position.set(238, 105, -42);
  scene.add(corpCyan);
  const squareAmber = new THREE.PointLight(0xffb020, 10000, 360, 2);
  squareAmber.position.set(-70, 22, 80);
  scene.add(squareAmber);
  const foundryTeal = new THREE.PointLight(0x19d3c5, 11000, 380, 2);
  foundryTeal.position.set(-222, 22, 190);
  scene.add(foundryTeal);
  const rustlineAmber = new THREE.PointLight(0xffb020, 9000, 300, 2);
  rustlineAmber.position.set(364, 20, -76);
  scene.add(rustlineAmber);
}

function setupPost() {
  composer = new EffectComposer(renderer);
  composer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
  composer.setSize(window.innerWidth, window.innerHeight);
  composer.addPass(new RenderPass(scene, camera));
  bloomPass = new UnrealBloomPass(new THREE.Vector2(window.innerWidth, window.innerHeight), 0.46, 0.55, 0.8);
  composer.addPass(bloomPass);
  composer.addPass(new OutputPass());
}

function onResize() {
  const w = window.innerWidth, h = window.innerHeight;
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
  renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
  renderer.setSize(w, h);
  composer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
  composer.setSize(w, h);
  bloomPass.setSize(w, h);
}

function animate() {
  const dt = Math.min(clock.getDelta(), 0.05);
  if (trainAnimEnabled) {
    trainTime += dt;
    updateTrains();
  }
  if (camTween) {
    camTween.t = Math.min(1, camTween.t + dt * 1000 / camTween.dur);
    const k = easeInOut(camTween.t);
    camera.position.lerpVectors(camTween.fromPos, camTween.toPos, k);
    controls.target.lerpVectors(camTween.fromTar, camTween.toTar, k);
    if (camTween.t >= 1) camTween = null;
  }
  controls.update();
  composer.render();
}

// ------------------------------------------------------------------ metro live
function makePath(points, closed) {
  const pts = closed ? [...points, points[0]] : points;
  const segs = [];
  let total = 0;
  for (let i = 0; i < pts.length - 1; i++) {
    const a = pts[i], b = pts[i + 1];
    const l = Math.hypot(b[0] - a[0], b[1] - a[1]);
    segs.push({ a, b, l, start: total });
    total += l;
  }
  return {
    closed, total,
    sample(t) {
      const target = (closed ? ((t % 1) + 1) % 1 : clamp(t, 0, 1)) * total;
      for (const s of segs) {
        if (target <= s.start + s.l || s === segs[segs.length - 1]) {
          const u = s.l ? (target - s.start) / s.l : 0;
          return { x: s.a[0] + (s.b[0] - s.a[0]) * u, z: s.a[1] + (s.b[1] - s.a[1]) * u, tx: (s.b[0] - s.a[0]) / s.l, tz: (s.b[1] - s.a[1]) / s.l };
        }
      }
      return { x: pts[0][0], z: pts[0][1], tx: 1, tz: 0 };
    },
  };
}

function setupTrains() {
  metroPaths = { loop: makePath(data.scene.loopPath, true), spur: makePath(data.scene.spurPath, false) };
  trains = [];
  for (const spec of data.scene.trains) {
    const obj = model.getObjectByName(spec.node);
    if (!obj) continue;
    trains.push({ ...spec, obj, path: metroPaths[spec.path] });
  }
  updateTrains();
}

function updateTrains() {
  const baseY = data?.scene?.levels?.trackTop ?? 11.34;
  for (const tr of trains) {
    const v = (trainTime * tr.speed) / tr.path.total + tr.offset;
    let t, dir = 1;
    if (tr.path.closed) {
      t = ((v % 1) + 1) % 1;
    } else {
      const u = ((v % 2) + 2) % 2;
      if (u <= 1) { t = u; dir = 1; } else { t = 2 - u; dir = -1; }
    }
    const s = tr.path.sample(t);
    tr.obj.position.set(s.x, baseY - 0.18, s.z);
    tr.obj.rotation.set(0, Math.atan2(-s.tz * dir, s.tx * dir), 0);
  }
}

// ------------------------------------------------------------------ camera moves / selection
function flyTo(pos, target, dur = 1500) {
  camTween = {
    t: 0, dur,
    fromPos: camera.position.clone(), toPos: new THREE.Vector3(...pos),
    fromTar: controls.target.clone(), toTar: new THREE.Vector3(...target),
  };
}

function applyView(key) {
  const v = VIEWS[key];
  if (!v) return;
  activeQuick = key;
  $$(".quick").forEach((b) => b.classList.toggle("active", b.dataset.view === key));
  flyTo(v.pos, v.target, key === "overview" ? 1800 : 1400);
  closeDetail();
  closeMobilePanel();
}

function flyDistrict(id) {
  const v = DISTRICT_VIEWS[id];
  if (!v) return;
  activeQuick = "";
  $$(".quick").forEach((b) => b.classList.remove("active"));
  flyTo(v.pos, v.target, 1500);
  closeMobilePanel();
}

function focusSite(site, fly = true) {
  if (!site) return;
  closeMobilePanel();
  const h = site.h || 0, w = site.w || 40, d = site.d || 40;
  const dist = clamp(Math.max(w, d) * 1.25 + h * 0.85 + 22, 44, 330);
  const target = [site.x, 9 + h * 0.34, site.z];
  const facing = site.facing || "S";
  let off;
  if (facing === "S") off = [0.44 * dist, 0.52 * dist, 0.92 * dist];
  else if (facing === "N") off = [-0.44 * dist, 0.52 * dist, -0.92 * dist];
  else if (facing === "E") off = [0.92 * dist, 0.52 * dist, -0.34 * dist];
  else off = [-0.92 * dist, 0.52 * dist, 0.34 * dist];
  const camPos = clearCameraPos(site.id, target, [target[0] + off[0], target[1] + off[1], target[2] + off[2]], dist);
  if (fly) flyTo(camPos, target, 1450);
  activeQuick = "";
  $$(".quick").forEach((b) => b.classList.remove("active"));
  selectedSite = site;
  highlightSite(site.id);
  showSiteDetail(site);
}

// Return the first building or filler block that hides a target from a camera position.
function cameraBlocker(siteId, target, pos) {
  const dir = new THREE.Vector3().subVectors(pos, target);
  const len = dir.length();
  if (len < 1) return null;
  dir.normalize();
  raycaster.set(target, dir);
  raycaster.far = len - 1;
  const hits = raycaster.intersectObject(model, true);
  raycaster.far = Infinity;
  for (const h of hits) {
    let o = h.object, sid = null, filler = false;
    while (o && o !== model) {
      const ud = o.userData || {};
      if (ud.type === "site") sid = ud.id;
      if (ud.type === "blocks") filler = true;
      o = o.parent;
    }
    if (sid === siteId) continue;
    if (sid || filler) return h;
  }
  return null;
}

// Pick the first camera angle around the site with a clear view, lifting above roofs if needed.
function clearCameraPos(siteId, targetArr, desired, dist) {
  if (!model) return desired;
  const t = new THREE.Vector3(...targetArr);
  const base = new THREE.Vector3(desired[0] - t.x, desired[1] - t.y, desired[2] - t.z);
  const hlen = Math.hypot(base.x, base.z);
  const candidates = [];
  for (const deg of [0, 35, -35, 70, -70, 105, -105, 140, -140, 180]) {
    const r = (deg * Math.PI) / 180;
    candidates.push(new THREE.Vector3(t.x + base.x * Math.cos(r) + base.z * Math.sin(r), t.y + base.y, t.z - base.x * Math.sin(r) + base.z * Math.cos(r)));
  }
  const hd = Math.max(hlen, dist * 0.85);
  for (const [sx, sz] of [[0.5, 0.95], [-0.5, 0.95], [0.95, 0.45], [-0.95, 0.45], [0.5, -0.95], [-0.5, -0.95]]) {
    candidates.push(new THREE.Vector3(t.x + sx * hd, t.y + Math.max(base.y, hd * 0.72), t.z + sz * hd));
  }
  for (const c of candidates) {
    c.y = Math.max(c.y, 12);
    let blocker = cameraBlocker(siteId, t, c);
    for (let i = 0; blocker && i < 3; i++) {
      c.y = Math.max(c.y + 14, blocker.point.y + 24);
      blocker = cameraBlocker(siteId, t, c);
    }
    if (!blocker) return c.toArray();
  }
  return [t.x + dist * 0.25, t.y + dist * 1.5 + 50, t.z + dist * 0.65];
}

function pickSite(event) {
  const rect = renderer.domElement.getBoundingClientRect();
  const ndc = new THREE.Vector2(((event.clientX - rect.left) / rect.width) * 2 - 1, -((event.clientY - rect.top) / rect.height) * 2 + 1);
  raycaster.setFromCamera(ndc, camera);
  const hits = raycaster.intersectObject(model, true);
  for (const hit of hits.slice(0, 30)) {
    let o = hit.object;
    while (o && o !== model) {
      if (o.userData && o.userData.type === "site" && siteLookup[o.userData.id]) {
        focusSite(siteLookup[o.userData.id], true);
        return;
      }
      o = o.parent;
    }
  }
}

// ------------------------------------------------------------------ detail card
const card = () => $("#detail-card");

function setDetail({ kicker, title, desc, meta = [], accent = "#13e0ff", focus = null, route = null, routeLabel = "Show in list" }) {
  const c = card();
  c.style.setProperty("--accent", accent);
  $("#detail-kicker").textContent = kicker;
  $("#detail-title").textContent = title;
  $("#detail-desc").textContent = desc;
  $("#detail-meta").innerHTML = meta.map((m) => `<span>${esc(m)}</span>`).join("");
  const routeBtn = $("#detail-route");
  lastFocus = focus;
  lastRoute = route;
  lastRouteLabel = routeLabel;
  routeBtn.style.display = route ? "" : "none";
  routeBtn.textContent = routeLabel;
  c.classList.add("open");
}

function closeDetail() {
  card().classList.remove("open");
  selectedSite = null;
  lastFocus = null;
  lastRoute = null;
  highlightSite(null);
}

function showSiteDetail(site) {
  const accent = site.color || districtColor(site.district);
  const meta = [];
  const kindLabel = KIND_LABEL[site.kind] || "Site";
  if (site.retailType) meta.push(`${site.retailType} · one of the nine`);
  if (site.kind === "gang") meta.push("gang territory");
  if (site.kind === "player") meta.push("player HQ");
  if (site.kind === "mecha") meta.push("outside city limits");
  if (site.h) meta.push(`${Math.round(site.h)} m tall`);
  meta.push(`${districtName(site.district)} · x ${site.x} · z ${site.z}`);
  setDetail({
    kicker: `${kindLabel} · ${districtName(site.district)}`,
    title: site.name,
    desc: site.desc || "",
    meta,
    accent,
    focus: () => focusSite(site, true),
    route: () => showInList(site.id),
    routeLabel: "Show in list",
  });
}

function showEventDetail(ev, site) {
  const d = parseDate(ev.date);
  const accent = site?.color || districtColor(ev.district);
  setDetail({
    kicker: `Event · ${MONTHS_LONG[d.getUTCMonth()]} ${d.getUTCDate()}, 2089`,
    title: ev.name,
    desc: `${ev.desc} Venue: ${ev.venue} (${districtName(ev.district)}).`,
    meta: [districtName(ev.district), ...ev.tags.map((t) => `#${t}`)],
    accent,
    focus: () => {
      if (site) focusSite(site, true);
      else flyDistrict(ev.district);
    },
    route: site ? () => showInList(site.id) : null,
    routeLabel: "Show venue",
  });
}

function showStationDetail(st, line) {
  const color = line.color;
  const view = () => {
    const side = st.side;
    const off = side === "N" ? [34, 24, 42] : side === "S" ? [-32, 24, -44] : side === "E" ? [44, 24, 28] : [-44, 24, -28];
    flyTo([st.x + off[0], 11 + off[1], st.z + off[2]], [st.x, 11, st.z], 1300);
  };
  view();
  setDetail({
    kicker: `Metrolink station · ${line.name}`,
    title: st.name,
    desc: `${st.note} Service: ${line.loop ? "every 5 minutes peak, 10 off-peak, 15 at night" : "every 5 minutes, 24-hour Friday and Saturday"}.`,
    meta: [districtName(st.district), line.name, "2.50 credits · day pass 6"],
    accent: color,
    focus: view,
    route: () => showInList("mecha-bay"),
    routeLabel: "Mecha bay",
  });
}

// ------------------------------------------------------------------ UI rendering
function setupUI() {
  renderQuickbar();
  renderExplore("");
  renderPlaces("all");
  renderEvents();
  renderTransit();
  renderMecha();
  setupControlsUI();
}

function setupControlsUI() {
  $$(".quick").forEach((btn) => btn.addEventListener("click", () => applyView(btn.dataset.view)));
  $$(".tab").forEach((tab) => tab.addEventListener("click", () => switchTab(tab.dataset.tab)));
  $("#site-search").addEventListener("input", (e) => renderExplore(e.target.value));
  $("#detail-close").addEventListener("click", closeDetail);
  $("#detail-focus").addEventListener("click", () => { if (lastFocus) lastFocus(); });
  $("#detail-route").addEventListener("click", () => { if (lastRoute) lastRoute(); });
  $("#panel-toggle").addEventListener("click", () => $("#panel").classList.toggle("open"));
  $("#metro-toggle").addEventListener("click", (e) => {
    trainAnimEnabled = !trainAnimEnabled;
    e.currentTarget.classList.toggle("on", trainAnimEnabled);
    e.currentTarget.setAttribute("aria-pressed", String(trainAnimEnabled));
    if (trainAnimEnabled) updateTrains();
  });
  document.addEventListener("keydown", (e) => {
    if (e.key === "/" && !/input|textarea/i.test(document.activeElement?.tagName || "")) {
      e.preventDefault();
      switchTab("explore");
      $("#site-search").focus();
    }
    if (e.key === "Escape") {
      closeDetail();
      $("#panel").classList.remove("open");
      $("#site-search").blur();
    }
  });
  // close the mobile panel when the backdrop canvas is tapped
  renderer.domElement.addEventListener("pointerup", () => {
    if (window.innerWidth <= 760) $("#panel").classList.remove("open");
  });
}

function closeMobilePanel() {
  if (window.innerWidth <= 760) $("#panel").classList.remove("open");
}

function switchTab(name) {
  $$(".tab").forEach((t) => t.classList.toggle("active", t.dataset.tab === name));
  $$(".tabpane").forEach((p) => p.classList.toggle("active", p.id === `tab-${name}`));
  if (window.innerWidth <= 760) $("#panel").classList.add("open");
}

function renderQuickbar() {
  // quick buttons are static; nothing to build
}

function districtName(id) { return districtById[id]?.name || id; }
function districtColor(id) { return districtById[id]?.color || "#13e0ff"; }
function districtOf(site) { return districtById[site.district]; }

function siteSubtitle(site) {
  const bits = [KIND_LABEL[site.kind] || "Site"];
  if (site.retailType) bits.push(site.retailType);
  return bits.join(" · ");
}

function siteItemHtml(site, extraTag = "") {
  const col = site.color || districtColor(site.district);
  let tag = extraTag;
  let tagClass = "";
  if (!tag && site.retailType) { tag = "1 of 9"; tagClass = "hot"; }
  else if (!tag && site.kind === "gang") { tag = "gang"; tagClass = "red"; }
  else if (!tag && site.kind === "player") { tag = "crew HQ"; tagClass = "hot"; }
  else if (!tag && site.kind === "mecha") { tag = "no license"; tagClass = "hot"; }
  return `<button type="button" class="item" data-site="${esc(site.id)}">
    <span class="ico" style="--ico:${esc(col)}"></span>
    <span class="txt"><span class="t">${esc(site.name)}</span><span class="s">${esc(siteSubtitle(site))}</span></span>
    ${tag ? `<span class="tag ${tagClass}">${esc(tag)}</span>` : ""}
  </button>`;
}

function renderExplore(query = "") {
  const host = $("#explore-list");
  const q = query.trim().toLowerCase();
  const match = (site) => {
    if (!q) return true;
    return [site.name, site.district, districtName(site.district), KIND_LABEL[site.kind], site.retailType, site.desc].filter(Boolean).join(" ").toLowerCase().includes(q);
  };
  let html = "";
  let total = 0;
  for (const d of data.city.districts) {
    const list = allSites.filter((s) => s.district === d.id && match(s));
    if (!list.length) continue;
    total += list.length;
    html += `<button type="button" class="group-head" data-district="${esc(d.id)}" style="--group-color:${esc(d.color || districtColor(d.id))}">
      <span class="g-name">${esc(d.name)}</span><span class="g-role">${esc(d.role)}</span></button>`;
    for (const s of list) html += siteItemHtml(s);
  }
  if (!total) html = `<div class="empty">No sites match “${esc(query)}”. Try “ramen”, “mecha”, “gang”, or “dispensary”.</div>`;
  host.innerHTML = html;
  $$(".group-head", host).forEach((b) => b.addEventListener("click", () => flyDistrict(b.dataset.district)));
  $$(".item", host).forEach((b) => b.addEventListener("click", () => focusSite(siteLookup[b.dataset.site], true)));
  highlightSite(selectedSite?.id || null);
}

function matchesFilter(site, f) {
  if (f === "all") return true;
  if (f === "nightlife") return site.kind === "nightlife";
  if (f === "shops") return site.kind === "shop";
  if (f === "fuel" || f === "liquor" || f === "dispensary") return site.retailType === f;
  if (f === "services") return ["service", "civic"].includes(site.kind);
  if (f === "gangs") return ["gang", "player"].includes(site.kind);
  if (f === "mecha") return site.kind === "mecha";
  return true;
}

function renderPlaces(filter) {
  const chips = $("#place-filters");
  chips.innerHTML = FILTERS.map((f) => {
    const n = allSites.filter((s) => matchesFilter(s, f.id)).length;
    return `<button type="button" class="filter-chip ${f.id === filter ? "active" : ""}" data-filter="${f.id}">${esc(f.label)} ${n}</button>`;
  }).join("");
  $$(".filter-chip", chips).forEach((b) => b.addEventListener("click", () => renderPlaces(b.dataset.filter)));

  const order = Object.fromEntries(data.city.districts.map((d, i) => [d.id, i]));
  const rank = { retail: 0, nightlife: 1, gang: 2, player: 3, mecha: 4, shop: 5, service: 6, civic: 7, landmark: 8, industrial: 9 };
  const list = allSites.filter((s) => matchesFilter(s, filter)).sort((a, b) => (order[a.district] - order[b.district]) || ((rank[a.kind] ?? 9) - (rank[b.kind] ?? 9)) || a.name.localeCompare(b.name));
  const host = $("#places-list");
  host.innerHTML = list.length
    ? list.map((s) => {
        let tag = "", cls = "";
        if (s.retailType) { tag = s.retailType; cls = "hot"; }
        else if (s.kind === "gang") { tag = "gang"; cls = "red"; }
        else if (s.kind === "player") { tag = "crew HQ"; cls = "hot"; }
        else if (s.kind === "mecha") { tag = "mecha"; cls = "hot"; }
        return siteItemHtml(s, tag).replace('class="tag ', `class="tag ${cls} `);
      }).join("")
    : `<div class="empty">Nothing in this category yet.</div>`;
  $$(".item", host).forEach((b) => b.addEventListener("click", () => focusSite(siteLookup[b.dataset.site], true)));
  highlightSite(selectedSite?.id || null);
}

function highlightSite(id) {
  $$(".item").forEach((el) => el.classList.toggle("active", !!id && el.dataset.site === id));
}

function showInList(id) {
  switchTab("explore");
  const site = siteLookup[id];
  const search = $("#site-search");
  search.value = "";
  selectedSite = site || selectedSite;
  renderExplore("");
  if (window.innerWidth <= 760) $("#panel").classList.add("open");
  const el = $(`.item[data-site="${id}"]`);
  if (el) {
    el.scrollIntoView({ block: "center", behavior: "smooth" });
    highlightSite(id);
  }
}

function parseDate(s) { const [y, m, d] = s.split("-").map(Number); return new Date(Date.UTC(y, m - 1, d)); }

function venueSiteForEvent(ev) {
  for (const [re, id] of VENUE_SITES) {
    if (re.test(ev.venue)) return id ? siteLookup[id] : null;
  }
  return null;
}

function renderEvents() {
  const events = [...data.lore.events].sort((a, b) => a.date.localeCompare(b.date));
  const host = $("#events-list");
  host.innerHTML = events.map((ev, i) => {
    const d = parseDate(ev.date);
    const feature = ev.tags.includes("flashpoint");
    return `<button type="button" class="event ${feature ? "feature" : ""}" data-event="${i}">
      <span class="date"><b>${String(d.getUTCDate()).padStart(2, "0")}</b><span>${MONTHS[d.getUTCMonth()]}</span></span>
      <span class="ev-txt">
        <span class="ev-name">${esc(ev.name)}</span>
        <span class="ev-meta">${esc(ev.venue)} · ${esc(districtName(ev.district))} ${ev.tags.map((t) => `<span class="ev-tag ${t === "flashpoint" ? "flash" : ""}">${esc(t)}</span>`).join("")}</span>
        <p class="ev-desc">${esc(ev.desc)}</p>
      </span>
    </button>`;
  }).join("");
  $$(".event", host).forEach((b) => b.addEventListener("click", () => {
    const ev = events[Number(b.dataset.event)];
    const site = venueSiteForEvent(ev);
    if (site) {
      focusSite(site, true);
      showEventDetail(ev, site);
    } else {
      flyDistrict(ev.district);
      selectedSite = null;
      highlightSite(null);
      showEventDetail(ev, null);
    }
    closeMobilePanel();
  }));
}

function renderTransit() {
  const metro = data.city.metro;
  const lines = Object.fromEntries(metro.lines.map((l) => [l.id, l]));
  const hostLines = $("#transit-lines");
  hostLines.innerHTML = metro.lines.map((l) => {
    const n = data.scene.trains.filter((t) => t.line === l.id).length;
    return `<div class="line-card" style="--lc:${l.color}">
      <h4>${esc(l.name)} <span>${n} train${n === 1 ? "" : "s"} · ${l.loop ? `${l.travelMinutes} min loop` : `${l.travelMinutes} min`}</span></h4>
      <p>${l.stations.map((id) => esc(metro.stations.find((s) => s.id === id)?.name || id)).join(" → ")}${l.loop ? " → repeat" : ""}</p>
    </div>`;
  }).join("") + `<div class="service-grid">
      <div class="service-cell"><b>Peak</b><span>Every 5 min · 06:00–10:00, 16:00–20:00</span></div>
      <div class="service-cell"><b>Off-peak</b><span>Every 10 min</span></div>
      <div class="service-cell"><b>Night</b><span>Every 15 min to 01:00 · 24 h Fri–Sat</span></div>
      <div class="service-cell"><b>Fare</b><span>2.50 credits · 6 day pass · free with mecha parking validation</span></div>
    </div>`;
  const order = ["causeway-gate", "stack-central", "neon-row", "glasswater", "undertow", "foundry-flats", "meridian-exchange"];
  const stations = order.map((id) => metro.stations.find((s) => s.id === id)).filter(Boolean);
  const host = $("#transit-list");
  host.innerHTML = `<div class="section-label">Stations · live trains</div>` + stations.map((st, i) => {
    const line = lines[st.line];
    return `<button type="button" class="item station" data-station="${esc(st.id)}">
      <span class="station-seq">${String(i + 1).padStart(2, "0")}</span>
      <span class="txt"><span class="t">${esc(st.name)}</span><span class="s">${esc(st.district)} · ${esc(st.note)}</span></span>
      <span class="station-badge" style="color:${line.color};border-color:${line.color}55">${esc(line.name)}</span>
    </button>`;
  }).join("");
  $$(".item", host).forEach((b) => b.addEventListener("click", () => {
    const st = metro.stations.find((s) => s.id === b.dataset.station);
    const line = lines[st.line];
    selectedSite = null;
    highlightSite(null);
    activeQuick = "";
    $$(".quick").forEach((x) => x.classList.remove("active"));
    showStationDetail(st, line);
  }));
}

function renderMecha() {
  const rules = data.city.mechaRules;
  const host = $("#mecha-content");
  const ids = ["mecha-bay", "mech-parking", "redline-gas"];
  const bogey = data.lore.threats.find((t) => t.name === "Bogey-9");
  host.innerHTML = `
    <div class="law-box">
      <h3>No mech without a license</h3>
      <p>${esc(rules.law)}</p>
      <p>${esc(rules.license)}</p>
    </div>
    <div class="law-list">
      <div class="law-row"><b>Enforcement</b><span>${esc(rules.enforcement)}</span></div>
      <div class="law-row"><b>Mecha bay</b><span>${esc(rules.mechaBay)}</span></div>
      <div class="law-row"><b>Workaround</b><span>${esc(rules.workaround)}</span></div>
    </div>
    <div class="section-label">Rustline Yard · mecha sites</div>
    <div class="list" id="mecha-sites">${ids.map((id) => { const s = siteLookup[id]; return s ? siteItemHtml(s, "mecha") : ""; }).join("")}</div>
    ${bogey ? `<div class="section-label">Threat file · Rustline Bay 4</div>
      <div class="law-box" style="border-color:rgba(255,46,136,.45);background:linear-gradient(110deg,rgba(255,46,136,.1),rgba(5,10,20,.6))">
        <h3 style="color:var(--pink)">${esc(bogey.name)} · ${esc(bogey.level)}</h3>
        <p>${esc(bogey.desc)}</p>
      </div>` : ""}
    <div class="section-label">Parking sequence</div>
    <div class="service-grid">
      <div class="service-cell"><b>1 · Park</b><span>Pull into Rustline Mech Parking, pads P1–P6 outside the checkpoint.</span></div>
      <div class="service-cell"><b>2 · Validate</b><span>Pay at the kiosk. Keep the validation chip for free Metrolink.</span></div>
      <div class="service-cell"><b>3 · Ride</b><span>Causeway Gate to Meridian Exchange takes about 11 minutes.</span></div>
      <div class="service-cell"><b>No license?</b><span>Stay parked. Unlicensed frames that cross the arch get impounded.</span></div>
    </div>`;
  $$("#mecha-sites .item", host).forEach((b) => b.addEventListener("click", () => focusSite(siteLookup[b.dataset.site], true)));
}
