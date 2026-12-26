// Repair bay app: three.js scene, bay room with cabinets, ceiling ring robot, mech and UI.
// Shift mode (the game loop) lives in shift.mjs + shift-core.mjs; rules tests are in tests/.
// Parts data and geometry come from the read-only kit in ../mech-kit.

import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { RoomEnvironment } from 'three/addons/environments/RoomEnvironment.js';
import { MECH_ROSTER, validateKit } from '../mech-kit/mech-components.mjs';
import {
  MECH_SLOTS, SLOT_BY_GROUP, REFIT_DEFAULT_SPEC, REFIT_SANDPIPER_SPEC, KIT, KIT_GROUPS,
  initBay, getRefit, loadSpec, cutCurrentGroup, refitSetShelf, refitSlotId, refitGroupIds,
  startRefit, updateBay, hoverAt, clearHover, clickAt, refitState,
} from './ring.bot.mjs';
import { createShiftUi } from './shift.mjs';
import { SLOT_KEYS, slotId } from './shift-core.mjs';

// ---- renderer, tone mapping and image based light ----
const renderer = new THREE.WebGLRenderer({ antialias: true, powerPreference: 'high-performance', preserveDrawingBuffer: true });
renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
renderer.setSize(innerWidth, innerHeight);
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFShadowMap;
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.08;
document.getElementById('view').appendChild(renderer.domElement);

const scene = new THREE.Scene();
scene.background = new THREE.Color('#060b11');
scene.fog = new THREE.Fog('#060b11', 65, 230);
const pmrem = new THREE.PMREMGenerator(renderer);
scene.environment = pmrem.fromScene(new RoomEnvironment(), 0.04).texture;
scene.environmentIntensity = 0.5;
pmrem.dispose();

const camera = new THREE.PerspectiveCamera(40, innerWidth / innerHeight, 0.1, 500);
const controls = new OrbitControls(camera, renderer.domElement);
controls.enableDamping = true;
controls.dampingFactor = 0.08;
controls.maxPolarAngle = Math.PI * 0.495;
controls.minDistance = 2;
controls.maxDistance = 80;

// Base framing: bay and mech sit right of the 336 px panel. Narrow windows pull the camera back so
// the whole bay fits; on the bottom-sheet layout (width <= 760 px, same as the CSS breakpoint) the
// view is aimed low so the bay sits in the open strip above the sheet.
const CAM_POS = new THREE.Vector3(-4.4, 9.4, 21.6);
const CAM_TGT = new THREE.Vector3(-2.6, 3.4, 0.6);
const CAM_DIR = CAM_POS.clone().sub(CAM_TGT);
const SHEET_BREAK = 760;
function frameView() {
  const w = innerWidth, h = Math.max(1, innerHeight), aspect = w / h;
  const sheet = w <= SHEET_BREAK;
  // on the bottom sheet: fit the open strip (above the sheet) from the floor up past the ring robot;
  // on a narrow view the strip is short, so pull back enough to keep ~14 m of bay width in view
  const wVis = Math.max(14, 24 * aspect);
  const hVis = wVis / aspect;
  const tgt = sheet ? new THREE.Vector3(0, -0.04 * hVis, 0.6) : CAM_TGT.clone();
  const k = Math.max(1, hVis / 16);
  camera.aspect = aspect;
  camera.updateProjectionMatrix();
  camera.position.copy(tgt).addScaledVector(CAM_DIR, k);
  controls.target.copy(tgt);
  controls.update();
}
let viewW = 0, viewH = 0;
function fitView() {
  const w = Math.max(1, innerWidth), h = Math.max(1, innerHeight);
  if (w === viewW && h === viewH) return;
  viewW = w; viewH = h;
  renderer.setSize(w, h);
  frameView();
}
fitView();
window.addEventListener('resize', fitView);
window.addEventListener('orientationchange', fitView);
if (typeof ResizeObserver !== 'undefined') new ResizeObserver(fitView).observe(document.documentElement);

// ---- lights: sky fill, warm key sun with soft shadows, cool rim and low front fill ----
scene.add(new THREE.HemisphereLight('#cfe6f5', '#111a22', 0.7));
const sun = new THREE.DirectionalLight('#fff0d8', 3.0);
sun.position.set(16, 28, 20);
sun.castShadow = true;
sun.shadow.mapSize.set(2048, 2048); // 2048 keeps the bay crisp and stays inside the shadow-map budget
sun.shadow.camera.left = -36; sun.shadow.camera.right = 36; sun.shadow.camera.top = 36; sun.shadow.camera.bottom = -36;
sun.shadow.camera.near = 1; sun.shadow.camera.far = 100;
sun.shadow.bias = -0.00035;
sun.shadow.normalBias = 0.03;
scene.add(sun);
const rim = new THREE.DirectionalLight('#6fb7d6', 1.1);
rim.position.set(-18, 13, -16);
scene.add(rim);
const fill = new THREE.DirectionalLight('#ffb347', 0.32);
fill.position.set(-10, 5, 16);
scene.add(fill);

// ---- floor: dark steel plates with seams, rivets and worn marks ----
function makeFloorTexture() {
  const S = 512, c = document.createElement('canvas');
  c.width = c.height = S;
  const g = c.getContext('2d');
  g.fillStyle = '#101a23';
  g.fillRect(0, 0, S, S);
  for (let i = 0; i < 700; i++) {
    const x = Math.random() * S, y = Math.random() * S, r = 6 + Math.random() * 34, a = 0.015 + Math.random() * 0.03;
    g.fillStyle = Math.random() < 0.5 ? `rgba(190,225,245,${a})` : `rgba(0,0,0,${a * 1.6})`;
    g.beginPath(); g.arc(x, y, r, 0, Math.PI * 2); g.fill();
  }
  for (const p of [0, S / 2]) {
    g.fillStyle = 'rgba(3,7,11,0.9)';
    g.fillRect(p, 0, 4, S); g.fillRect(0, p, S, 4);
    g.fillStyle = 'rgba(130,180,210,0.12)';
    g.fillRect(p + 4, 0, 1.5, S); g.fillRect(0, p + 4, S, 1.5);
  }
  for (const x of [18, S / 2 + 18, S / 2 - 18, S - 18]) for (const y of [18, S / 2 + 18, S / 2 - 18, S - 18]) {
    g.fillStyle = 'rgba(0,0,0,0.55)';
    g.beginPath(); g.arc(x + 1, y + 1, 3.4, 0, Math.PI * 2); g.fill();
    g.fillStyle = 'rgba(120,160,185,0.35)';
    g.beginPath(); g.arc(x, y, 2.6, 0, Math.PI * 2); g.fill();
  }
  const t = new THREE.CanvasTexture(c);
  t.wrapS = t.wrapT = THREE.RepeatWrapping;
  t.repeat.set(50, 50);
  t.colorSpace = THREE.SRGBColorSpace;
  t.anisotropy = renderer.capabilities.getMaxAnisotropy();
  return t;
}
const floor = new THREE.Mesh(
  new THREE.PlaneGeometry(400, 400),
  new THREE.MeshStandardMaterial({ map: makeFloorTexture(), color: '#c4d2dc', roughness: 0.78, metalness: 0.2, envMapIntensity: 0.45 })
);
floor.rotation.x = -Math.PI / 2;
floor.receiveShadow = true;
scene.add(floor);
const grid = new THREE.GridHelper(240, 120, '#22394c', '#16242f');
grid.position.y = 0.012;
grid.material.transparent = true;
grid.material.opacity = 0.45;
grid.material.depthWrite = false;
scene.add(grid);

// ---- bay world ----
const world = new THREE.Group();
scene.add(world);

const PRESETS = [
  { id: 'default', name: 'Service mech (default)', spec: REFIT_DEFAULT_SPEC },
  { id: 'sandpiper', name: 'SandPiper', spec: REFIT_SANDPIPER_SPEC },
  { id: 'champion', name: 'Champion (colossus)', spec: MECH_ROSTER.champion },
];

// ---- UI elements ----
const el = (id) => document.getElementById(id);
const statusEl = el('status'), groupSel = el('groupSel'), pageInfo = el('pageInfo');
const rackList = el('rackList'), mechList = el('mechList'), presetSel = el('presetSel');
const prevBtn = el('prevPage'), nextBtn = el('nextPage'), cutBtn = el('cutBtn'), resetBtn = el('resetBtn');
const panelEl = el('panel'), panelToggle = el('panelToggle');

for (const g of KIT_GROUPS) {
  if (!refitGroupIds(g.id).length) continue;
  const o = document.createElement('option');
  o.value = g.id; o.textContent = `${g.label} (${refitGroupIds(g.id).length})`;
  groupSel.appendChild(o);
}
{
  const o = document.createElement('option');
  o.value = ''; o.disabled = true; o.hidden = true; o.textContent = 'Custom mech (edited)';
  presetSel.appendChild(o);
}
for (const p of PRESETS) {
  const o = document.createElement('option');
  o.value = p.id; o.textContent = p.name;
  presetSel.appendChild(o);
}

const groupLabel = (id) => KIT_GROUPS.find((g) => g.id === id)?.label || id;
const star = (c) => (c.rarity === 'legendary' ? '★ ' : '');

function refreshPanel() {
  const r = getRefit(); if (!r) return;
  const busy = !!r.job;
  groupSel.value = r.group;
  const total = refitGroupIds(r.group).length;
  pageInfo.textContent = `page ${r.page + 1} / ${r.pages} · ${total} parts in this group · ${r.shelfItems.size} on the racks`;
  const locked = busy || (shift ? shift.isPlaying() : false);
  const shiftOn = !!(shift && shift.isPlaying());
  const busyTip = 'Ring robot is working. It takes a few seconds.';
  const lockTip = shiftOn ? 'Locked during a shift. Leave the shift to change the bay mech.' : busyTip;
  prevBtn.disabled = busy; nextBtn.disabled = busy; groupSel.disabled = busy; cutBtn.disabled = busy;
  prevBtn.title = busy ? busyTip : 'Previous page (←)';
  nextBtn.title = busy ? busyTip : 'Next page (→)';
  groupSel.title = busy ? busyTip : 'Kit group shown on the racks';
  presetSel.disabled = locked; resetBtn.disabled = locked;
  presetSel.title = locked ? lockTip : 'Preset mech for the bay';
  resetBtn.title = locked ? lockTip : 'Load the default service mech';
  // keep the select in step with the mech on screen: preset name, or "Custom mech (edited)" after edits
  presetSel.value = currentPresetId();

  // rack parts on the current page
  rackList.innerHTML = '';
  for (const it of r.shelfItems.values()) {
    const c = KIT[it.id];
    const btn = document.createElement('button');
    btn.type = 'button';
    btn.className = 'item' + (c.rarity === 'legendary' ? ' legendary' : '');
    btn.disabled = busy;
    const sub = [c.skill ? c.skill.name : '', c.mass || '', c.rarity === 'legendary' ? 'legendary' : ''].filter(Boolean).join(' · ');
    btn.innerHTML = `<span>${star(c)}${c.name}</span><small>${sub || groupLabel(c.group)}</small>`;
    const slotKey = SLOT_BY_GROUP[c.group];
    btn.title = `Fit ${c.name} in the ${MECH_SLOTS.find((s) => s.key === slotKey)?.label || c.group} slot`;
    btn.addEventListener('click', () => startRefit(slotKey, it.id));
    rackList.appendChild(btn);
  }

  // slots on the mech
  mechList.innerHTML = '';
  for (const s of MECH_SLOTS) {
    const id = refitSlotId(r.spec, s.key);
    const row = document.createElement('div');
    row.className = 'slot' + (r.group === s.group ? ' current' : '');
    const name = id ? star(KIT[id]) + KIT[id].name : '— empty —';
    row.innerHTML = `<span class="slotLabel">${s.label}</span><span class="slotName${id ? '' : ' empty'}">${name}</span>`;
    if (id) {
      const b = document.createElement('button');
      b.type = 'button'; b.textContent = 'Cut off'; b.disabled = busy;
      b.title = `Cut off ${KIT[id].name} and park it on the salvage pallet`;
      b.addEventListener('click', () => startRefit(s.key, null));
      row.appendChild(b);
    }
    mechList.appendChild(row);
  }

  const key = SLOT_BY_GROUP[r.group];
  const cur = key ? refitSlotId(r.spec, key) : null;
  cutBtn.textContent = cur ? `Cut off ${KIT[cur].name}` : `Cut off (no ${groupLabel(r.group).toLowerCase()} on mech)`;
  cutBtn.disabled = busy || !cur;
  cutBtn.title = busy ? busyTip : cur ? 'Park this part on the salvage pallet' : `No ${groupLabel(r.group).toLowerCase()} on the mech to cut off`;
}

const PHASE_TEXT = {
  cut: 'Sawing the old part off…',
  fall: 'Old part is on the floor. Moving back to the cabinet…',
  fetch: 'Fetching the new part from the cabinet…',
  install: 'Welding the new part on the mech…',
  pick: 'Picking the old part up from the floor…',
  park: 'Parking the old part in the cabinet…',
};
let lastStatus = '';
function updateStatus() {
  const r = getRefit(); if (!r) return;
  let txt;
  if (r.job) {
    const j = r.job;
    txt = PHASE_TEXT[j.phase] || 'Ring robot working…';
    if (j.phase === 'cut') txt = `Sawing ${KIT[j.oldId]?.name || 'the old part'} off…`;
    if (j.phase === 'fetch' && j.newId) txt = `Fetching ${KIT[j.newId]?.name || 'the new part'} from the cabinet…`;
    if (j.phase === 'install' && j.newId) txt = `Welding ${KIT[j.newId]?.name || 'the new part'} on the mech…`;
    if (j.phase === 'pick' && j.oldId) txt = `Picking ${KIT[j.oldId]?.name || 'the old part'} up from the floor…`;
    if (j.phase === 'park') txt = j.bay ? `Parking ${KIT[j.oldId]?.name || 'the old part'} in the rack bay…` : `Parking ${KIT[j.oldId]?.name || 'the old part'} on the salvage pallet…`;
  } else {
    txt = `Ring robot idle. Racks show ${groupLabel(r.group)}. Click a rack part or a rack item to fit it; click a mech part in 3D or a Cut off button to remove it.`;
  }
  if (txt !== lastStatus) { lastStatus = txt; statusEl.textContent = txt; }
  statusEl.classList.toggle('busy', !!r.job);
}

let shift = null;
function onBayChange(kind) {
  if (kind === 'mech' || kind === 'shelf' || kind === 'job' || kind === 'done') refreshPanel();
  if (shift) shift.onBayChange(kind);
}

initBay(world, REFIT_DEFAULT_SPEC, onBayChange);
shift = createShiftUi({ groups: Object.fromEntries(SLOT_KEYS.map((k) => [k, refitGroupIds(k)])), scene, onModeChange: () => refreshPanel() });
refreshPanel();

// ---- UI events ----
// Minimize / restore the panel: the header row stays as a compact bar, so the bay is clear and
// the Show button is always in reach. The state is kept in browser storage, like the best shift,
// so a player who hides the panel keeps it hidden after a reload. The first visit starts open.
const PANEL_KEY = 'repairbay.panelMin';
function readPanelMin() {
  try { return localStorage.getItem(PANEL_KEY) === '1'; } catch (e) { return false; }
}
function writePanelMin(min) {
  try { localStorage.setItem(PANEL_KEY, min ? '1' : '0'); } catch (e) { /* private mode */ }
}
function setPanelMin(min, remember = true) {
  panelEl.classList.toggle('min', min);
  panelToggle.textContent = min ? 'Show' : 'Hide';
  panelToggle.title = (min ? 'Show the panel' : 'Minimize the panel') + ' (H)';
  panelToggle.setAttribute('aria-expanded', String(!min));
  if (remember) writePanelMin(min);
}
panelToggle.addEventListener('click', () => setPanelMin(!panelEl.classList.contains('min')));
setPanelMin(readPanelMin(), false);

groupSel.addEventListener('change', () => {
  const r = getRefit(); if (!r || r.job) return;
  refitSetShelf(groupSel.value, 0);
});
prevBtn.addEventListener('click', () => {
  const r = getRefit(); if (!r || r.job) return;
  refitSetShelf(r.group, r.page - 1);
});
nextBtn.addEventListener('click', () => {
  const r = getRefit(); if (!r || r.job) return;
  refitSetShelf(r.group, r.page + 1);
});
cutBtn.addEventListener('click', () => { cutCurrentGroup(); });
resetBtn.addEventListener('click', () => { applyPreset('default'); });
presetSel.addEventListener('change', () => { applyPreset(presetSel.value); });

function applyPreset(id) {
  const r = getRefit(); if (!r) return;
  if (r.job || (shift && shift.isPlaying())) { presetSel.value = currentPresetId(); return; }
  const p = PRESETS.find((x) => x.id === id) || PRESETS[0];
  loadSpec(p.spec);
  refreshPanel();
}
function currentPresetId() {
  const r = getRefit(); if (!r) return 'default';
  for (const p of PRESETS) {
    if (JSON.stringify(p.spec) === JSON.stringify(r.spec)) return p.id;
  }
  return '';
}
presetSel.addEventListener('focus', () => { presetSel.value = currentPresetId(); });

// keyboard: left/right rack page, up/down kit group when the panel is not focused
window.addEventListener('keydown', (e) => {
  // H hides or shows the panel on any screen, also while the robot works and while a control has focus.
  if ((e.key === 'h' || e.key === 'H') && !e.ctrlKey && !e.metaKey && !e.altKey) {
    setPanelMin(!panelEl.classList.contains('min'));
    e.preventDefault();
    return;
  }
  const r = getRefit(); if (!r || r.job) return;
  if (e.target && ['SELECT', 'INPUT', 'BUTTON'].includes(e.target.tagName)) return;
  const groups = KIT_GROUPS.map((g) => g.id).filter((g) => refitGroupIds(g).length);
  if (e.key === 'ArrowLeft') { refitSetShelf(r.group, r.page - 1); e.preventDefault(); }
  else if (e.key === 'ArrowRight') { refitSetShelf(r.group, r.page + 1); e.preventDefault(); }
  else if (e.key === 'ArrowUp' || e.key === 'ArrowDown') {
    const i = groups.indexOf(r.group);
    const n = (i + (e.key === 'ArrowUp' ? -1 : 1) + groups.length) % groups.length;
    refitSetShelf(groups[n], 0);
    e.preventDefault();
  }
});

// ---- 3D picking: click a shelf part to fit it, click a mech part to cut it off; hover glows ----
const ndc = new THREE.Vector2();
let down = null;
function setNdc(e) {
  const rect = renderer.domElement.getBoundingClientRect();
  ndc.set(((e.clientX - rect.left) / rect.width) * 2 - 1, -((e.clientY - rect.top) / rect.height) * 2 + 1);
}
renderer.domElement.addEventListener('pointerdown', (e) => { down = { x: e.clientX, y: e.clientY }; });
renderer.domElement.addEventListener('pointerup', (e) => {
  if (!down) return;
  const dx = e.clientX - down.x, dy = e.clientY - down.y;
  down = null;
  if (dx * dx + dy * dy <= 36) {
    setNdc(e);
    clickAt(ndc, camera);
  }
});
renderer.domElement.addEventListener('pointermove', (e) => {
  if (e.buttons) { clearHover(); renderer.domElement.style.cursor = ''; return; }
  setNdc(e);
  const key = hoverAt(ndc, camera);
  renderer.domElement.style.cursor = key ? 'pointer' : '';
});
renderer.domElement.addEventListener('pointerleave', () => { clearHover(); renderer.domElement.style.cursor = ''; });

// ---- frame loop ----
// One simulation step: bay robot and job, then the shift rules (clock, score, order markers).
let jobInFlight = null;
let shotPaused = false;
function step(dt) {
  const r0 = getRefit();
  if (r0 && r0.job) jobInFlight = { slotKey: r0.job.slotKey, newId: r0.job.newId };
  updateBay(dt);
  const r = getRefit();
  if (jobInFlight && r && !r.job) {
    const done = jobInFlight;
    jobInFlight = null;
    if (shift) shift.onJobDone(done.slotKey, done.newId);
  }
  if (shift) shift.update(dt);
  if (r && r.dirty) { r.dirty = false; refreshPanel(); }
  updateStatus();
  controls.update();
}
const stepOnly = (dt, n = 1) => { fitView(); for (let i = 0; i < n; i++) step(dt); return refitState(); };
let last = performance.now();
function frame(now) {
  fitView(); // catches resizes that happened while the tab was hidden (events fire on next paint)
  const dt = Math.min((now - last) / 1000, 0.05);
  last = now;
  if (!shotPaused) step(dt);
  renderer.render(scene, camera);
  requestAnimationFrame(frame);
}
renderer.render(scene, camera);
requestAnimationFrame(frame);

// ---- test hooks ----
window.__refit = () => refitState();
window.__refitSwap = (slotKey, id) => startRefit(slotKey, id || null);
window.__refitShelf = (g, p = 0) => { refitSetShelf(g, p); refreshPanel(); };
window.__refitPreset = (name) => { applyPreset(name); return !!getRefit() && JSON.stringify(getRefit().spec) === JSON.stringify(PRESETS.find((x) => x.id === name)?.spec); };
window.__stepRefit = (dt, n = 1) => { const s = stepOnly(dt, n); renderer.render(scene, camera); return s; };
window.__bayHover = (x, y) => hoverAt(new THREE.Vector2(x, y), camera);
window.__bayClick = (x, y) => clickAt(new THREE.Vector2(x, y), camera);
window.__bayCheck = validateKit();

// ---- shift hooks (rules, UI and bot checks) ----
window.__shift = () => shift.state();
window.__shiftStart = (seed) => shift.start(seed);
window.__shiftLeave = () => shift.leave();
window.__shiftAgain = () => shift.retryRun();
window.__shiftRow = (key) => shift.jumpTo(key);

// ---- renderer diagnostics + local pixel readback (calls, triangles, memory, contrast) ----
window.__diag = () => {
  renderer.render(scene, camera);
  const info = renderer.info;
  let px = null;
  try {
    const src = renderer.domElement;
    const w = 160, h = Math.max(1, Math.round(w * src.height / src.width));
    const cv = document.createElement('canvas'); cv.width = w; cv.height = h;
    const g = cv.getContext('2d', { willReadFrequently: true });
    g.drawImage(src, 0, 0, w, h);
    const d = g.getImageData(0, 0, w, h).data;
    const n = w * h, hist = new Array(32).fill(0), bins = new Map(), lum = new Float32Array(n);
    for (let i = 0, p = 0; i < d.length; i += 4, p++) {
      const r = d[i], gg = d[i + 1], b = d[i + 2];
      const y = 0.2126 * r + 0.7152 * gg + 0.0722 * b; lum[p] = y;
      hist[Math.min(31, Math.floor(y / 8))]++;
      const key = ((r >> 4) << 8) | ((gg >> 4) << 4) | (b >> 4);
      bins.set(key, (bins.get(key) || 0) + 1);
    }
    let entropy = 0, dom = 0;
    for (const c of hist) if (c) { const q = c / n; entropy -= q * Math.log2(q); }
    for (const c of bins.values()) if (c > dom) dom = c;
    let edges = 0; const thr = 18;
    for (let y = 0; y < h; y++) for (let x = 0; x < w - 1; x++) {
      const i = y * w + x;
      let e = Math.abs(lum[i] - lum[i + 1]);
      if (y < h - 1) e = Math.max(e, Math.abs(lum[i] - lum[i + w]));
      if (e > thr) edges++;
    }
    const sorted = Array.from(lum).sort((a, b) => a - b);
    const contrast = sorted[Math.floor(n * 0.95)] - sorted[Math.floor(n * 0.05)];
    px = {
      colorEntropyBits: +entropy.toFixed(2), dominantColorShare: +(dom / n).toFixed(3),
      edgeDensity: +(edges / n).toFixed(3), contrast: +contrast.toFixed(1),
      meanLuma: +(sorted.reduce((a, b) => a + b, 0) / n).toFixed(1),
    };
  } catch (e) { px = { error: String(e) }; }
  return {
    calls: info.render.calls, triangles: info.render.triangles, geometries: info.memory.geometries,
    textures: info.memory.textures, programs: info.programs ? info.programs.length : null,
    shadowMap: sun.shadow.mapSize.x, dpr: renderer.getPixelRatio(), pixel: px,
  };
};

// ---- deterministic states for visual QA passes ----
// The pause is only for still captures. It always ends by itself after maxMs (default 15 s),
// so a QA pass can never leave a live page frozen with a robot job that never moves.
let pauseTimer = 0;
window.setPausedForScreenshot = (paused, maxMs = 15000) => {
  shotPaused = !!paused;
  clearTimeout(pauseTimer);
  if (shotPaused) pauseTimer = setTimeout(() => { shotPaused = false; }, Math.max(1000, maxMs));
  return shotPaused;
};
// Put the bay back to a clean free-play start: leave any shift, let a running robot job finish,
// then load the default mech. Used by the QA states below.
function settleBay() {
  if (shift.state().mode !== 'idle') shift.leave();
  let guard = 0;
  while (getRefit().job && guard++ < 1500) stepOnly(0.05, 10);
  jobInFlight = null;
  applyPreset('default');
  stepOnly(0.05, 2);
}
function fitCurrentOrder() {
  for (let guard = 0; guard < 12 && shift.state().phase === 'playing'; guard++) {
    const st = shift.state();
    const o = st.orders[st.orderIndex];
    const key = o.changed.find((k) => !st.fixed.includes(k));
    if (!key) break;
    const id = slotId(o.target, key);
    shift.jumpTo(key);
    startRefit(key, id);
    let ticks = 0;
    while (getRefit().job && ticks++ < 800) stepOnly(0.05, 1);
  }
}
window.setState = async (name) => {
  if (name === 'free-play') {
    settleBay();
  } else if (name === 'shift-order') {
    settleBay();
    shift.start(7);
    shift.jumpTo(shift.state().orders[0].changed[0]);
    stepOnly(0.05, 4);
  } else if (name === 'shift-mid-job') {
    settleBay();
    shift.start(7);
    const o = shift.state().orders[0];
    const key = o.changed[0];
    const id = slotId(o.target, key);
    shift.jumpTo(key);
    startRefit(key, id);
    let ticks = 0;
    while (getRefit().job && ticks++ < 800) {
      stepOnly(0.05, 1);
      const j = getRefit().job;
      if (j && j.phase === 'install' && j.weld >= 0.3) break;
    }
  } else if (name === 'shift-won') {
    settleBay();
    shift.start(7);
    fitCurrentOrder();
  } else if (name === 'shift-over') {
    settleBay();
    shift.start(7);
    stepOnly(0.05, 2500);
  } else {
    throw new Error('unknown state: ' + name);
  }
  renderer.render(scene, camera);
  return { state: name };
};
window.__bayReady = true;
