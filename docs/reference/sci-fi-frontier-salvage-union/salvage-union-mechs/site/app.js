import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { GLTFExporter } from 'three/addons/exporters/GLTFExporter.js';
import { CHASSIS } from './data.js';
import { buildMech } from './mech.js';

/* ----------------------------- setup ----------------------------- */

const canvas = document.getElementById('scene');
const stage = document.getElementById('stage');
const info = document.getElementById('info');
const tooltip = document.getElementById('tooltip');
const crumb = document.getElementById('crumb');
const listEl = document.getElementById('list');
const filtersEl = document.getElementById('filters');
const searchEl = document.getElementById('search');
const rail = document.getElementById('rail');

const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, alpha: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.08;
renderer.outputColorSpace = THREE.SRGBColorSpace;

const scene = new THREE.Scene();
scene.fog = new THREE.FogExp2(0x0a0e12, 0.009);

const camera = new THREE.PerspectiveCamera(42, 1, 0.1, 500);
camera.position.set(0, 24, 26);

const controls = new OrbitControls(camera, canvas);
controls.enableDamping = true;
controls.dampingFactor = 0.07;
controls.minDistance = 4;
controls.maxDistance = 70;
controls.maxPolarAngle = Math.PI * 0.495;
controls.target.set(0, 1, 0);
controls.update();

/* lights */
scene.add(new THREE.HemisphereLight(0x93b7ff, 0x241a12, 0.85));

const key = new THREE.DirectionalLight(0xfff0d8, 2.1);
key.position.set(9, 16, 10);
key.castShadow = true;
key.shadow.mapSize.set(2048, 2048);
key.shadow.camera.near = 1;
key.shadow.camera.far = 70;
key.shadow.camera.left = -28;
key.shadow.camera.right = 28;
key.shadow.camera.top = 28;
key.shadow.camera.bottom = -28;
key.shadow.bias = -0.0006;
key.shadow.normalBias = 0.03;
scene.add(key);
scene.add(key.target);

const rim = new THREE.DirectionalLight(0x6a9bff, 1.35);
rim.position.set(-12, 8, -14);
scene.add(rim);

const fill = new THREE.DirectionalLight(0xc8dcff, 0.7);
fill.position.set(2, 5, 16);
scene.add(fill);

const warm = new THREE.PointLight(0xff9440, 40, 40, 2);
warm.position.set(0, 3.5, 9);
scene.add(warm);

/* ground */
const ground = new THREE.Mesh(
  new THREE.CircleGeometry(90, 64),
  new THREE.MeshStandardMaterial({ color: 0x11161a, roughness: 0.95, metalness: 0.1 })
);
ground.rotation.x = -Math.PI / 2;
ground.receiveShadow = true;
scene.add(ground);

const grid = new THREE.GridHelper(140, 70, 0x2b4a55, 0x1b2a31);
grid.material.transparent = true;
grid.material.opacity = 0.35;
grid.position.y = 0.002;
scene.add(grid);

/* groups */
const galleryGroup = new THREE.Group();
const focusGroup = new THREE.Group();
scene.add(galleryGroup, focusGroup);

/* --------------------------- gallery ---------------------------- */

const COLS = 8;
const SX = 3.0;
const SZ = 3.4;

const pedGeo = new THREE.CylinderGeometry(1.06, 1.14, 0.16, 24);
const pedMat = new THREE.MeshStandardMaterial({ color: 0x1d262b, roughness: 0.7, metalness: 0.4 });
const ringGeo = new THREE.TorusGeometry(1.06, 0.018, 8, 40);
const proxyMat = new THREE.MeshBasicMaterial({ transparent: true, opacity: 0, depthWrite: false });
const proxyGeo = new THREE.BoxGeometry(2.5, 5.4, 2.5);

const entries = [];
const proxies = [];

CHASSIS.forEach((c, i) => {
  const col = i % COLS;
  const row = Math.floor(i / COLS);
  const inRow = Math.min(COLS, CHASSIS.length - row * COLS);
  const x = (col - (inRow - 1) / 2) * SX;
  const z = (row - (Math.ceil(CHASSIS.length / COLS) - 1) / 2) * SZ;

  const holder = new THREE.Group();
  holder.position.set(x, 0.16, z);
  galleryGroup.add(holder);

  const model = buildMech(c);
  model.scale.setScalar(0.78);
  holder.add(model);

  const ped = new THREE.Mesh(pedGeo, pedMat);
  ped.position.set(x, 0.08, z);
  ped.receiveShadow = true;
  ped.castShadow = true;
  galleryGroup.add(ped);

  const ringMat = new THREE.MeshStandardMaterial({
    color: c.tech === 'B' ? 0x8fdc4a : c.tech === 'N' ? 0x7fdcff : 0xe0a33a,
    emissive: c.tech === 'B' ? 0x4d7a1f : c.tech === 'N' ? 0x2a6a7a : 0x5c4012,
    emissiveIntensity: 1,
    metalness: 0.3,
    roughness: 0.4,
  });
  const ring = new THREE.Mesh(ringGeo, ringMat);
  ring.rotation.x = Math.PI / 2;
  ring.position.set(x, 0.165, z);
  galleryGroup.add(ring);

  const proxy = new THREE.Mesh(proxyGeo, proxyMat);
  proxy.position.set(x, 2.7, z);
  proxy.userData.slug = c.slug;
  galleryGroup.add(proxy);
  proxies.push(proxy);

  entries.push({ chassis: c, model, holder, x, z, ring });
});

/* ----------------------------- state ---------------------------- */

const state = {
  mode: 'gallery',
  tech: 'all',
  query: '',
  current: null,
  hovered: null,
  focusModel: null,
  focusT: 0,
  lastInteract: 0,
};

const visible = () => CHASSIS.filter(c => {
  const techOk = state.tech === 'all' || c.tech === state.tech;
  const q = state.query.trim().toLowerCase();
  const qOk = !q || (c.name + ' ' + c.source + ' ' + c.full + ' ' + c.ability).toLowerCase().includes(q);
  return techOk && qOk;
});

/* ------------------------------ rail ---------------------------- */

function buildFilters() {
  const techs = ['all', '1', '2', '3', '4', '5', '6', 'B', 'N'];
  filtersEl.innerHTML = techs.map(t =>
    `<button data-tech="${t}" class="${t === state.tech ? 'on' : ''}">${t === 'all' ? 'All' : 'TL ' + t}</button>`
  ).join('');
  filtersEl.querySelectorAll('button').forEach(b => {
    b.onclick = () => {
      state.tech = b.dataset.tech;
      buildFilters();
      renderList();
    };
  });
}

function renderList() {
  const items = visible();
  listEl.innerHTML = items.map(c => `
    <li data-slug="${c.slug}" class="${state.current && state.current.slug === c.slug ? 'on' : ''}">
      <span class="tl">${c.tech}</span>
      <span class="nm">${c.name}</span>
      <span class="sp">${c.sp}</span>
    </li>`).join('') || `<li class="empty">No chassis match that.</li>`;
  listEl.querySelectorAll('li[data-slug]').forEach(li => {
    li.onclick = () => focus(li.dataset.slug);
  });
}

buildFilters();
renderList();

searchEl.oninput = () => {
  state.query = searchEl.value;
  renderList();
};

document.getElementById('railToggle').onclick = () => rail.classList.toggle('open');

/* ---------------------------- info panel ------------------------ */

const esc = s => String(s == null ? '' : s).replace(/[&<>"]/g, ch => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[ch]));

function fillInfo(c) {
  const stat = (label, v) => `<div><span>${label}</span><strong>${v ?? '—'}</strong></div>`;
  info.innerHTML = `
    <div class="info-head">
      <div>
        <div class="kicker">${esc(c.source)}</div>
        <h2>${esc(c.name)}</h2>
      </div>
      <div class="techmark">TL ${esc(c.tech)}</div>
    </div>
    <p class="desc">${esc(c.desc)}</p>
    <figure class="ref">
      <a href="https://salvageunion.io/chassis/${c.slug}/" target="_blank" rel="noopener" title="Open the ${esc(c.name)} page on the SRD">
        <img src="https://assets.salvageunion.io/chassis/${c.slug}-440q80.webp" alt="Official illustration of the ${esc(c.name)} chassis" loading="lazy" decoding="async">
      </a>
      <figcaption>Official chassis illustration · Leyline Press</figcaption>
    </figure>
    <div class="stats">
      ${stat('Structure', c.sp)}
      ${stat('Energy', c.ep)}
      ${stat('Heat', c.heat)}
      ${stat('System', c.sys)}
      ${stat('Module', c.mod)}
      ${stat('Cargo', c.cargo)}
    </div>
    ${c.ability ? `<div class="ability"><span>Chassis ability</span><strong>${esc(c.ability)}</strong></div>` : ''}
    ${c.patterns.length ? `<div class="patterns">${c.patterns.map(p => `<span>${esc(p)}</span>`).join('')}</div>` : ''}
    <div class="actions">
      <button id="dl" class="primary">Download .glb</button>
      <div class="navbtns">
        <button id="prev" title="Previous chassis">←</button>
        <button id="next" title="Next chassis">→</button>
      </div>
    </div>`;
  document.getElementById('dl').onclick = download;
  document.getElementById('prev').onclick = () => step(-1);
  document.getElementById('next').onclick = () => step(1);
  info.classList.remove('hidden');
}

/* ----------------------------- modes ---------------------------- */

function focus(slug) {
  const c = CHASSIS.find(x => x.slug === slug);
  if (!c) return;

  if (state.mode === 'gallery') {
    state._galleryCam = camera.position.clone();
    state._galleryTarget = controls.target.clone();
  }

  state.mode = 'focus';
  state.current = c;
  state.focusT = 0;
  galleryGroup.visible = false;
  focusGroup.clear();

  const model = buildMech(c);
  focusGroup.add(model);
  state.focusModel = model;

  const h = model.userData.height;

  const ped = new THREE.Mesh(pedGeo, pedMat);
  ped.scale.setScalar(1.55);
  ped.position.y = 0.12;
  ped.receiveShadow = true;
  focusGroup.add(ped);

  const accent = c.tech === 'B' ? 0x8fdc4a : c.tech === 'N' ? 0x7fdcff : 0xe0a33a;
  const ring = new THREE.Mesh(ringGeo, new THREE.MeshStandardMaterial({
    color: accent, emissive: accent, emissiveIntensity: 1.4, metalness: 0.3, roughness: 0.4,
  }));
  ring.scale.setScalar(1.55);
  ring.rotation.x = Math.PI / 2;
  ring.position.y = 0.25;
  focusGroup.add(ring);

  frameModel(model);

  crumb.classList.remove('hidden');
  crumb.innerHTML = `<button id="back">← All chassis</button><span>${esc(c.name)}</span>`;
  document.getElementById('back').onclick = showGallery;

  fillInfo(c);
  renderList();
  history.replaceState(null, '', '#chassis/' + c.slug);
  rail.classList.remove('open');

  key.target.position.set(0, h * 0.5, 0);
  key.target.updateMatrixWorld();
}

function frame(center, radius, dir) {
  const vFov = THREE.MathUtils.degToRad(camera.fov);
  const hFov = 2 * Math.atan(Math.tan(vFov / 2) * camera.aspect);
  const dist = (radius / Math.sin(Math.min(vFov, hFov) / 2)) * 1.02;
  camera.position.copy(center).add(dir.clone().normalize().multiplyScalar(dist));
  controls.target.copy(center);
  controls.minDistance = radius * 0.5;
  controls.maxDistance = dist * 2.2;
  controls.update();
}

function frameGallery() {
  const rows = Math.ceil(CHASSIS.length / COLS);
  const w = (COLS - 1) * SX + 3.4;
  const d = (rows - 1) * SZ + 3.4;
  const radius = Math.hypot(w, d) * 0.47;
  frame(new THREE.Vector3(0, 1.2, 0), radius, new THREE.Vector3(0, 0.88, 0.5));
}

function frameModel(model) {
  const h = model.userData.height;
  frame(new THREE.Vector3(0, h * 0.5, 0), h * 0.98, new THREE.Vector3(0.42, 0.16, 0.9));
  /* keep the mech clear of the info card on wide screens */
  const panel = Math.min(392, stage.clientWidth * 0.42);
  if (stage.clientWidth > 700 && stage.clientHeight) {
    const dist = camera.position.distanceTo(controls.target);
    const worldPerPx = (2 * dist * Math.tan(THREE.MathUtils.degToRad(camera.fov) / 2)) / stage.clientHeight;
    const right = new THREE.Vector3().setFromMatrixColumn(camera.matrixWorld, 0);
    const off = right.multiplyScalar(panel * 0.5 * worldPerPx);
    camera.position.sub(off);
    controls.target.sub(off);
    controls.update();
  }
}

function showGallery() {
  state.mode = 'gallery';
  state.current = null;
  focusGroup.clear();
  state.focusModel = null;
  galleryGroup.visible = true;
  info.classList.add('hidden');
  crumb.classList.add('hidden');

  if (state._galleryCam) {
    camera.position.copy(state._galleryCam);
    controls.target.copy(state._galleryTarget);
    controls.update();
  } else {
    frameGallery();
  }

  key.target.position.set(0, 1, 0);
  key.target.updateMatrixWorld();
  renderList();
  history.replaceState(null, '', location.pathname);
}

function step(dir) {
  const items = visible();
  if (!items.length || !state.current) return;
  const i = items.findIndex(x => x.slug === state.current.slug);
  const next = items[(i + dir + items.length) % items.length];
  focus(next.slug);
}

/* --------------------------- downloads -------------------------- */

function download() {
  if (!state.focusModel) return;
  const btn = document.getElementById('dl');
  const old = btn.textContent;
  btn.textContent = 'Packing…';
  const root = state.focusModel;
  const prev = root.rotation.y;
  root.rotation.set(0, 0, 0);
  new GLTFExporter().parse(
    root,
    (buffer) => {
      const blob = new Blob([buffer], { type: 'model/gltf-binary' });
      const a = document.createElement('a');
      a.href = URL.createObjectURL(blob);
      a.download = state.current.slug + '.glb';
      a.click();
      setTimeout(() => URL.revokeObjectURL(a.href), 4000);
      btn.textContent = old;
      root.rotation.y = prev;
    },
    (err) => {
      console.error(err);
      btn.textContent = 'Export failed';
      setTimeout(() => { btn.textContent = old; }, 1800);
      root.rotation.y = prev;
    },
    { binary: true, onlyVisible: true }
  );
}

/* ------------------------- download all (zip) ------------------- */

const CRC_TABLE = (() => {
  const t = new Uint32Array(256);
  for (let n = 0; n < 256; n++) {
    let c = n;
    for (let k = 0; k < 8; k++) c = c & 1 ? 0xEDB88320 ^ (c >>> 1) : c >>> 1;
    t[n] = c >>> 0;
  }
  return t;
})();

function crc32(u8) {
  let c = 0xFFFFFFFF;
  for (let i = 0; i < u8.length; i++) c = CRC_TABLE[(c ^ u8[i]) & 0xFF] ^ (c >>> 8);
  return (c ^ 0xFFFFFFFF) >>> 0;
}

/* Minimal ZIP writer: one stored (uncompressed) file per entry. */
function makeZip(files) {
  const enc = new TextEncoder();
  const now = new Date();
  const time = ((now.getHours() << 11) | (now.getMinutes() << 5) | (now.getSeconds() >> 1)) & 0xFFFF;
  const date = (((Math.max(1980, now.getFullYear()) - 1980) << 9) | ((now.getMonth() + 1) << 5) | now.getDate()) & 0xFFFF;
  const parts = [];
  const central = [];
  let offset = 0;

  for (const f of files) {
    const name = enc.encode(f.name);
    const crc = crc32(f.data);
    const size = f.data.length;

    const lh = new DataView(new ArrayBuffer(30));
    lh.setUint32(0, 0x04034B50, true);
    lh.setUint16(4, 20, true);            /* version needed */
    lh.setUint16(6, 0x0800, true);        /* UTF-8 names */
    lh.setUint16(8, 0, true);             /* method: store */
    lh.setUint16(10, time, true);
    lh.setUint16(12, date, true);
    lh.setUint32(14, crc, true);
    lh.setUint32(18, size, true);
    lh.setUint32(22, size, true);
    lh.setUint16(26, name.length, true);
    lh.setUint16(28, 0, true);
    parts.push(new Uint8Array(lh.buffer), name, f.data);

    const ch = new DataView(new ArrayBuffer(46));
    ch.setUint32(0, 0x02014B50, true);
    ch.setUint16(4, 20, true);            /* version made by */
    ch.setUint16(6, 20, true);            /* version needed */
    ch.setUint16(8, 0x0800, true);
    ch.setUint16(10, 0, true);
    ch.setUint16(12, time, true);
    ch.setUint16(14, date, true);
    ch.setUint32(16, crc, true);
    ch.setUint32(20, size, true);
    ch.setUint32(24, size, true);
    ch.setUint16(28, name.length, true);
    ch.setUint16(30, 0, true);
    ch.setUint16(32, 0, true);
    ch.setUint16(34, 0, true);
    ch.setUint16(36, 0, true);
    ch.setUint32(38, 0, true);
    ch.setUint32(42, offset, true);
    central.push(new Uint8Array(ch.buffer), name);

    offset += 30 + name.length + size;
  }

  const cdSize = central.reduce((s, p) => s + p.length, 0);
  const end = new DataView(new ArrayBuffer(22));
  end.setUint32(0, 0x06054B50, true);
  end.setUint16(4, 0, true);
  end.setUint16(6, 0, true);
  end.setUint16(8, files.length, true);
  end.setUint16(10, files.length, true);
  end.setUint32(12, cdSize, true);
  end.setUint32(16, offset, true);
  end.setUint16(20, 0, true);

  return new Blob([...parts, ...central, new Uint8Array(end.buffer)], { type: 'application/zip' });
}

let allBusy = false;

async function downloadAll() {
  const btn = document.getElementById('dlAll');
  if (allBusy) return;
  allBusy = true;
  btn.disabled = true;
  const total = CHASSIS.length;
  const label = 'Download all as .zip';
  const files = [];

  try {
    for (let i = 0; i < total; i++) {
      const c = CHASSIS[i];
      btn.textContent = `Packing ${i + 1} / ${total}…`;
      await new Promise(r => setTimeout(r, 0));
      const model = buildMech(c);
      model.rotation.set(0, 0, 0);
      model.updateMatrixWorld(true);
      try {
        const buffer = await new GLTFExporter().parseAsync(model, { binary: true, onlyVisible: true });
        files.push({ name: c.slug + '.glb', data: new Uint8Array(buffer) });
      } catch (err) {
        console.error('GLB export failed for ' + c.slug, err);
      }
    }

    if (!files.length) throw new Error('No models exported');

    btn.textContent = 'Building .zip…';
    await new Promise(r => setTimeout(r, 0));
    const blob = makeZip(files);
    const a = document.createElement('a');
    a.href = URL.createObjectURL(blob);
    a.download = 'salvage-union-chassis-glb.zip';
    a.click();
    setTimeout(() => URL.revokeObjectURL(a.href), 60000);
  } catch (err) {
    console.error(err);
    btn.textContent = 'Export failed';
    setTimeout(() => { btn.textContent = label; btn.disabled = false; allBusy = false; }, 1800);
    return;
  }

  btn.textContent = label;
  btn.disabled = false;
  allBusy = false;
}

document.getElementById('dlAll').onclick = downloadAll;

/* ---------------------------- pointer --------------------------- */

const raycaster = new THREE.Raycaster();
const pointer = new THREE.Vector2();
let downAt = null;

function pick(ev) {
  const rect = canvas.getBoundingClientRect();
  pointer.x = ((ev.clientX - rect.left) / rect.width) * 2 - 1;
  pointer.y = -((ev.clientY - rect.top) / rect.height) * 2 + 1;
  raycaster.setFromCamera(pointer, camera);
  const hit = raycaster.intersectObjects(proxies, false)[0];
  return hit ? hit.object.userData.slug : null;
}

canvas.addEventListener('pointerdown', (ev) => { downAt = { x: ev.clientX, y: ev.clientY }; });
canvas.addEventListener('pointerup', (ev) => {
  if (!downAt) return;
  const moved = Math.hypot(ev.clientX - downAt.x, ev.clientY - downAt.y);
  downAt = null;
  if (moved > 6) return;
  if (state.mode === 'gallery') {
    const slug = pick(ev);
    if (slug) focus(slug);
  }
});

canvas.addEventListener('pointermove', (ev) => {
  if (state.mode !== 'gallery') { tooltip.classList.add('hidden'); canvas.style.cursor = 'grab'; return; }
  const slug = pick(ev);
  canvas.style.cursor = slug ? 'pointer' : 'grab';
  if (slug && (!state.hovered || state.hovered.chassis.slug !== slug)) {
    state.hovered = entries.find(e => e.chassis.slug === slug);
  }
  if (!slug) state.hovered = null;

  entries.forEach(e => {
    const on = state.hovered && state.hovered === e;
    e.ring.material.emissiveIntensity = on ? 3 : 1;
    e.model.position.y = on ? 0.12 : 0;
  });

  if (state.hovered) {
    const c = state.hovered.chassis;
    tooltip.innerHTML = `<strong>${esc(c.name)}</strong><span>TL ${esc(c.tech)} · SP ${c.sp}</span>`;
    tooltip.style.left = ev.clientX - stage.getBoundingClientRect().left + 'px';
    tooltip.style.top = ev.clientY - stage.getBoundingClientRect().top + 'px';
    tooltip.classList.remove('hidden');
  } else {
    tooltip.classList.add('hidden');
  }
});

canvas.addEventListener('pointerleave', () => {
  state.hovered = null;
  tooltip.classList.add('hidden');
  entries.forEach(e => { e.ring.material.emissiveIntensity = 1; e.model.position.y = 0; });
});

controls.addEventListener('start', () => { state.lastInteract = performance.now(); });

/* --------------------------- keyboard --------------------------- */

window.addEventListener('keydown', (e) => {
  if (e.target.tagName === 'INPUT') return;
  if (e.key === 'Escape') { if (state.mode === 'focus') showGallery(); return; }
  if (state.mode === 'focus') {
    if (e.key === 'ArrowRight') step(1);
    if (e.key === 'ArrowLeft') step(-1);
  }
});

/* ------------------------------ loop ---------------------------- */

function resize() {
  const w = stage.clientWidth, h = stage.clientHeight;
  if (!w || !h) return;
  renderer.setSize(w, h, false);
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
  if (state.mode === 'gallery' && !state._galleryCam) frameGallery();
}
window.addEventListener('resize', resize);

const clock = new THREE.Clock();

function animate() {
  requestAnimationFrame(animate);
  const dt = Math.min(clock.getDelta(), 0.05);
  const t = clock.elapsedTime;

  entries.forEach(e => {
    const u = e.model.userData;
    if (u.float) e.model.position.y = Math.sin(t * 1.5 + u.phase) * u.float + (state.hovered === e ? 0.12 : 0);
    u.spinners.forEach((s, i) => {
      if (s.userData.pulse) {
        const k = 1 + Math.sin(t * 2.2 + i) * 0.02;
        s.scale.setScalar(k);
      } else {
        s.rotation.y += dt * (1.4 + i * 0.05);
      }
    });
  });

  if (state.focusModel) {
    const u = state.focusModel.userData;
    const idle = performance.now() - state.lastInteract > 1200;
    if (idle) state.focusModel.rotation.y += dt * 0.42;
    if (u.float) state.focusModel.position.y = Math.sin(t * 1.5 + u.phase) * u.float;
    u.spinners.forEach((s, i) => {
      if (s.userData.pulse) s.scale.setScalar(1 + Math.sin(t * 2.2 + i) * 0.02);
      else s.rotation.y += dt * 1.8;
    });
  }

  controls.update();
  renderer.render(scene, camera);
}

resize();
frameGallery();
animate();

/* deep link */
const m = location.hash.match(/^#chassis\/([\w-]+)$/);
if (m) focus(m[1]);
