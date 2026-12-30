/* Shared 3D level viewer for the IRONHOLD MECHA DEPOT levels.
   One module for both pages; each level passes a small config object:
   title, GLB path, data JSON (collision + gameplay), lights, cameras, names.

   Features:
   - camera preset buttons (from config.cams)
   - free orbit and zoom camera (drag to rotate, wheel or pinch to zoom, shift-drag to pan)
   - first-person walk-through mode with collision and floor height (WASD, Shift run, drag or click to look)
   - room, door and mech labels drawn over the level; click one to jump the camera to it and show an info card
   - surface texture switches per map (base, normal, roughness, emissive) and a normal-strength slider
   - quality and speed panel (FPS, draw calls, triangles, high / medium / low preset)
   - collision debug overlay (collision shapes, walkable floor, door headers, mech clearance)
   - deep links: URL params cam, mode, labels, maps, normal, quality, collision
   - keyboard shortcuts: [ ] cameras, w walk, o orbit, t textures, l labels, c collision, h hide HUD, Esc exit */
import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';

const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
const fmt = (n, d = 2) => String(Math.round(Number(n) * 10 ** d) / 10 ** d);
const esc = (s) => String(s).replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));

const CSS = `
  html, body { margin: 0; padding: 0; overflow: hidden; background: #070c12; }
  canvas { display: block; position: fixed; inset: 0; touch-action: none; }
  #title { position: fixed; left: 18px; top: 14px; color: #eaf4f8; font: 700 15px/1.2 "Segoe UI", Arial, sans-serif; letter-spacing: .04em; text-shadow: 0 1px 4px #000; pointer-events: none; display: none; z-index: 2; }
  #title small { display: block; margin-top: 4px; color: #7fb6ca; font: 400 11px ui-monospace, Consolas, monospace; letter-spacing: .02em; }
  body.ui #title { display: block; }
  body.nohud #title, body.nohud #hud, body.nohud #side, body.nohud #labels, body.nohud #card { display: none !important; }

  #hud { position: fixed; left: 18px; right: 18px; bottom: 14px; display: none; flex-direction: column; gap: 8px; align-items: flex-start; pointer-events: none; z-index: 2; }
  body.ui #hud { display: flex; }
  #cams, #tools { display: flex; flex-wrap: wrap; gap: 6px; pointer-events: auto; max-width: 100%; }
  #cams button, #tools button {
    font: 600 12px/1 "Segoe UI", Arial, sans-serif; color: #d7e8f0; background: rgba(10, 18, 24, .82);
    border: 1px solid #2a3d4d; border-radius: 6px; padding: 7px 10px; cursor: pointer;
  }
  #cams button:hover, #tools button:hover { border-color: #7fb6ca; color: #fff; }
  #cams button.active, #tools button.active { background: #ff9f1c; border-color: #ff9f1c; color: #081016; }
  #tools button.off { border-color: #8e3b3b; color: #fb7185; }

  #side { position: fixed; right: 18px; top: 14px; width: 232px; display: none; flex-direction: column; gap: 8px; z-index: 2; max-height: calc(100vh - 140px); overflow: auto; }
  body.ui #side { display: flex; }
  .panel { background: rgba(10, 18, 24, .86); border: 1px solid #2a3d4d; border-radius: 8px; padding: 9px 10px; color: #d7e8f0; font: 500 11px/1.35 "Segoe UI", Arial, sans-serif; }
  .panel h3 { margin: 0 0 6px; font: 700 11px/1.1 "Segoe UI", Arial, sans-serif; letter-spacing: .08em; color: #7fb6ca; text-transform: uppercase; }
  .stat { display: flex; justify-content: space-between; gap: 8px; font: 500 11px/1.5 ui-monospace, Consolas, monospace; }
  .stat b { color: #eaf4f8; font-weight: 600; }
  .qrow { display: flex; gap: 5px; margin-top: 7px; }
  .qrow button { flex: 1; font: 600 11px/1 "Segoe UI", Arial, sans-serif; color: #d7e8f0; background: rgba(16, 28, 36, .9); border: 1px solid #2a3d4d; border-radius: 5px; padding: 5px 4px; cursor: pointer; }
  .qrow button.active { background: #ff9f1c; border-color: #ff9f1c; color: #081016; }
  .maps label { display: flex; align-items: center; gap: 6px; cursor: pointer; padding: 1px 0; }
  .maps input[type=checkbox] { accent-color: #ff9f1c; }
  .maps input[type=range] { width: 100%; accent-color: #ff9f1c; margin-top: 4px; }
  .maps .val { float: right; color: #eaf4f8; font: 500 11px ui-monospace, Consolas, monospace; }

  #labels { position: fixed; inset: 0; pointer-events: none; z-index: 1; display: none; }
  .lbl { position: absolute; left: 0; top: 0; pointer-events: auto; cursor: pointer; white-space: nowrap;
    font: 700 11px/1 "Segoe UI", Arial, sans-serif; letter-spacing: .04em; color: #eaf4f8;
    background: rgba(8, 15, 21, .78); border: 1px solid #2a3d4d; border-radius: 4px; padding: 3px 6px; }
  .lbl:hover { border-color: #fff; color: #fff; }
  .lbl-room { color: #ffe2b8; border-color: rgba(255, 159, 28, .55); background: rgba(20, 14, 6, .72); font-size: 12px; }
  .lbl-door { color: #9fe3f7; border-color: rgba(56, 189, 248, .5); font-weight: 600; font-size: 10px; }
  .lbl-mech { color: #ffd08a; border-color: rgba(255, 159, 28, .4); font-weight: 600; font-size: 10px; }
  .lbl.sel { background: #ff9f1c; color: #081016; border-color: #ff9f1c; }

  #card { position: fixed; right: 18px; top: 300px; width: 232px; display: none; z-index: 3; background: rgba(8, 15, 21, .94); border: 1px solid #2a3d4d; border-radius: 8px; padding: 10px 12px 12px; color: #d7e8f0; font: 500 12px/1.4 "Segoe UI", Arial, sans-serif; }
  #card.on { display: block; }
  #card-close { position: absolute; right: 6px; top: 4px; background: none; border: none; color: #7fb6ca; font-size: 18px; cursor: pointer; line-height: 1; }
  #card-kind { font: 700 10px/1 "Segoe UI", Arial, sans-serif; letter-spacing: .1em; color: #ff9f1c; }
  #card-title { margin-top: 4px; font: 700 14px/1.25 "Segoe UI", Arial, sans-serif; color: #eaf4f8; padding-right: 16px; }
  #card-sub { color: #7fb6ca; font: 500 11px/1.3 ui-monospace, Consolas, monospace; margin-top: 2px; }
  #card table { width: 100%; border-collapse: collapse; margin-top: 8px; }
  #card th { text-align: left; font-weight: 500; color: #7fb6ca; padding: 2px 6px 2px 0; vertical-align: top; white-space: nowrap; }
  #card td { color: #eaf4f8; padding: 2px 0; }

  #walkhint { position: fixed; left: 50%; top: 16px; transform: translateX(-50%); display: none; z-index: 2; background: rgba(8, 15, 21, .86); border: 1px solid #2a3d4d; border-radius: 6px; padding: 6px 12px; color: #d7e8f0; font: 600 12px/1.2 "Segoe UI", Arial, sans-serif; pointer-events: none; white-space: nowrap; }
  #walkhint.on { display: block; }
  body:not(.ui) #walkhint { display: none !important; }

  #load { position: fixed; inset: 0; display: flex; align-items: center; justify-content: center; background: rgba(7, 12, 18, .72); z-index: 5; }
  #load.done { display: none; }
  body:not(.ui) #load { display: none; }
  #loadbox { width: 280px; color: #eaf4f8; font: 600 13px/1.3 "Segoe UI", Arial, sans-serif; text-align: center; }
  #loadbar { margin-top: 10px; height: 8px; border-radius: 4px; background: #14222c; border: 1px solid #2a3d4d; overflow: hidden; }
  #loadfill { display: block; height: 100%; width: 0%; background: #ff9f1c; transition: width .12s linear; }

  @media (max-width: 900px) {
    #title { left: 10px; top: 8px; font-size: 12px; }
    #title small { display: none; }
    #hud { left: 8px; right: 8px; bottom: 8px; gap: 5px; }
    #cams, #tools { gap: 4px; }
    #cams button, #tools button { font-size: 10px; padding: 5px 6px; border-radius: 5px; }
    #side { right: 8px; top: 8px; width: 172px; max-height: 46vh; font-size: 10px; }
    .panel { padding: 6px 7px; }
    #card { right: 8px; top: auto; bottom: 120px; width: 190px; }
    #walkhint { font-size: 10px; padding: 4px 8px; top: 6px; }
  }
`;

export function startLevelViewer(cfg) {
  const params = new URLSearchParams(location.search);
  // render=1 (headless stills) hides every overlay; ui=1 forces it on
  const uiOn = params.get('render') !== '1' || params.get('ui') === '1';
  if (uiOn) document.body.classList.add('ui');

  // ------------------------------------------------------------ page markup ---
  const style = document.createElement('style');
  style.textContent = CSS;
  document.head.appendChild(style);
  const markup = document.createElement('div');
  markup.id = 'chrome';
  markup.innerHTML = `
    <div id="title">${esc(cfg.title)}<small>${esc(cfg.subtitle || '')}</small></div>
    <div id="side">
      <div class="panel" id="panel-stats">
        <h3>Quality &amp; speed</h3>
        <div class="stat"><span>FPS</span><b id="st-fps">-</b></div>
        <div class="stat"><span>Draw calls</span><b id="st-calls">-</b></div>
        <div class="stat"><span>Triangles</span><b id="st-tris">-</b></div>
        <div class="qrow" id="quality">
          <button type="button" data-q="high">High</button>
          <button type="button" data-q="medium">Medium</button>
          <button type="button" data-q="low">Low</button>
        </div>
      </div>
      <div class="panel maps" id="panel-maps">
        <h3>Surface maps</h3>
        <label><input type="checkbox" id="map-base"> Base colour</label>
        <label><input type="checkbox" id="map-normal"> Normal</label>
        <label><input type="checkbox" id="map-rough"> Roughness</label>
        <label><input type="checkbox" id="map-emissive"> Emissive</label>
        <label for="normal-strength">Normal strength <span class="val" id="normal-val">1.00</span></label>
        <input type="range" id="normal-strength" min="0" max="2" step="0.05" value="1">
      </div>
    </div>
    <div id="labels"></div>
    <div id="card">
      <button id="card-close" type="button" title="Close">×</button>
      <div id="card-kind"></div>
      <div id="card-title"></div>
      <div id="card-sub"></div>
      <table><tbody id="card-body"></tbody></table>
    </div>
    <div id="walkhint">WASD move · Shift run · drag or click to look · Esc exit</div>
    <div id="hud">
      <div id="cams"></div>
      <div id="tools">
        <button id="btn-orbit" type="button">Free orbit</button>
        <button id="btn-walk" type="button">Walk-through</button>
        <button id="texbtn" type="button">Surface textures: on</button>
        <button id="btn-labels" type="button">Labels: on</button>
        <button id="btn-collision" type="button">Collision: off</button>
      </div>
    </div>
    <div id="load"><div id="loadbox"><span id="loadtxt">Loading level ...</span><div id="loadbar"><i id="loadfill"></i></div></div></div>`;
  while (markup.firstChild) document.body.appendChild(markup.firstChild);
  markup.remove();

  const W = () => window.innerWidth || 1600;
  const H = () => window.innerHeight || 1000;

  const renderer = new THREE.WebGLRenderer({ antialias: true, preserveDrawingBuffer: true, alpha: false });
  renderer.setPixelRatio(1);
  renderer.setSize(W(), H());
  renderer.outputColorSpace = THREE.SRGBColorSpace;
  renderer.toneMapping = THREE.ACESFilmicToneMapping;
  renderer.toneMappingExposure = cfg.exposure ?? 1.16;
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = THREE.PCFShadowMap;
  document.body.prepend(renderer.domElement);
  const canvas = renderer.domElement;

  const scene = new THREE.Scene();
  scene.background = new THREE.Color(0x070c12);
  if (cfg.fog) scene.fog = new THREE.Fog(0x070c12, cfg.fog[0], cfg.fog[1]);

  scene.add(new THREE.HemisphereLight(0xbfd9ea, 0x2a2118, 1.05));
  const key = new THREE.DirectionalLight(0xfff0d8, 2.35);
  key.position.set(55, 95, 48);
  key.castShadow = true;
  key.shadow.mapSize.set(2048, 2048);
  const sh = cfg.shadow || {};
  key.shadow.camera.left = sh.left ?? -80;
  key.shadow.camera.right = sh.right ?? 80;
  key.shadow.camera.top = sh.top ?? 68;
  key.shadow.camera.bottom = sh.bottom ?? -68;
  key.shadow.camera.near = 1;
  key.shadow.camera.far = sh.far ?? 300;
  key.shadow.bias = -0.0006;
  key.shadow.normalBias = 0.04;
  scene.add(key);

  const fillLight = new THREE.DirectionalLight(0x7fd8ff, 0.9);
  fillLight.position.set(-70, 50, -55);
  scene.add(fillLight);
  const rimLight = new THREE.DirectionalLight(0xffb066, 0.55);
  rimLight.position.set(15, 30, -90);
  scene.add(rimLight);

  // one main lamp per zone + two softer fill lamps placed off-centre in each zone
  const fillLights = [];
  const zw = cfg.zoneLight || {};
  for (const l of cfg.zoneLights || []) {
    const main = new THREE.PointLight(l.c, l.i, zw.mainRange ?? 44, 2);
    main.position.set(l.p[0], l.p[1], l.p[2]);
    scene.add(main);
    const soft = new THREE.Color(l.c).lerp(new THREE.Color(0xffffff), 0.35);
    for (const [ox, oz, inten] of zw.fillOffsets || [[-6.5, -6.0, 40], [6.5, 6.0, 40]]) {
      const fl = new THREE.PointLight(soft, inten, zw.fillRange ?? 28, 2);
      fl.position.set(l.p[0] + ox, Math.min(l.p[1] - (zw.fillDrop ?? 0.4), zw.fillYMax ?? 4.4), l.p[2] + oz);
      scene.add(fl);
      fillLights.push(fl);
    }
  }

  // ---------------------------------------------------------------- state ---
  const state = {
    mode: 'cam',            // 'cam' | 'orbit' | 'walk' | 'jump'
    current: cfg.cams[params.get('cam')] ? params.get('cam') : (cfg.defaultCam || Object.keys(cfg.cams)[0]),
    labels: params.has('labels') ? params.get('labels') !== '0' : uiOn,
    maps: { base: true, normal: true, rough: true, emissive: true },
    normalStrength: 1,
    quality: 'high',
    collision: false,
  };
  if (params.get('tex') === '0') state.maps.base = state.maps.normal = state.maps.rough = false;
  if (params.get('maps') != null) {
    const on = new Set(params.get('maps').split(',').map((s) => s.trim()));
    for (const k of Object.keys(state.maps)) state.maps[k] = on.has(k);
  }
  if (params.has('normal')) { const v = parseFloat(params.get('normal')); if (Number.isFinite(v)) state.normalStrength = clamp(v, 0, 2); }
  if (['high', 'medium', 'low'].includes(params.get('quality'))) state.quality = params.get('quality');
  if (params.get('collision') === '1') state.collision = true;
  const startMode = params.get('mode');

  let model = null;
  let data = null;
  let labelDefs = [];
  let labelEls = [];
  let cardDef = null;
  const textured = new Set();
  const emissiveMats = new Set();
  let collisionGroup = null;

  // cameras
  const camDefs = cfg.cams;
  const camNames = Object.keys(camDefs);
  const presetCams = new Map();
  function makeCamera(def) {
    const aspect = W() / H();
    if (def.type === 'ortho') {
      const halfH = def.halfH, halfW = halfH * aspect;
      const cam = new THREE.OrthographicCamera(-halfW, halfW, halfH, -halfH, def.near ?? 0.1, def.far ?? 400);
      cam.position.fromArray(def.pos);
      cam.up.fromArray(def.up || [0, 1, 0]);
      cam.lookAt(new THREE.Vector3().fromArray(def.look));
      return cam;
    }
    const cam = new THREE.PerspectiveCamera(def.fov ?? 55, aspect, def.near ?? 0.1, def.far ?? 800);
    cam.position.fromArray(def.pos);
    cam.up.fromArray(def.up || [0, 1, 0]);
    cam.lookAt(new THREE.Vector3().fromArray(def.look));
    return cam;
  }
  function presetCamera(name) {
    const n = camDefs[name] ? name : (cfg.defaultCam || camNames[0]);
    if (!presetCams.has(n)) presetCams.set(n, makeCamera(camDefs[n]));
    return presetCams.get(n);
  }
  const walkCam = new THREE.PerspectiveCamera(72, W() / H(), 0.08, 400);
  walkCam.rotation.order = 'YXZ';
  const orbitCam = new THREE.PerspectiveCamera(55, W() / H(), 0.1, 900);
  const orbit = { target: new THREE.Vector3(0, 0, 0), theta: 0.7, phi: 0.6, dist: 80 };
  let jumpCam = null;
  let jumpLook = null;
  let walk = { x: 0, z: 0, y: 0, yaw: 0, pitch: 0, started: false };

  function activeCamera() {
    if (state.mode === 'walk') return walkCam;
    if (state.mode === 'orbit') return orbitCam;
    if (state.mode === 'jump' && jumpCam) return jumpCam;
    return presetCamera(state.current);
  }

  // buttons
  const camsEl = document.getElementById('cams');
  const camButtons = new Map();
  for (const name of camNames) {
    const b = document.createElement('button');
    b.type = 'button';
    b.textContent = camDefs[name].label || name;
    b.dataset.cam = name;
    b.addEventListener('click', () => setCam(name));
    camsEl.appendChild(b);
    camButtons.set(name, b);
  }
  const btnOrbit = document.getElementById('btn-orbit');
  const btnWalk = document.getElementById('btn-walk');
  const texBtn = document.getElementById('texbtn');
  const btnLabels = document.getElementById('btn-labels');
  const btnCollision = document.getElementById('btn-collision');
  const hintEl = document.getElementById('walkhint');
  const labelsWrap = document.getElementById('labels');
  const cardEl = document.getElementById('card');
  const cardKind = document.getElementById('card-kind');
  const cardTitle = document.getElementById('card-title');
  const cardSub = document.getElementById('card-sub');
  const cardBody = document.getElementById('card-body');
  const mapBoxes = {
    base: document.getElementById('map-base'), normal: document.getElementById('map-normal'),
    rough: document.getElementById('map-rough'), emissive: document.getElementById('map-emissive'),
  };
  const normalRange = document.getElementById('normal-strength');
  const normalVal = document.getElementById('normal-val');
  const statFps = document.getElementById('st-fps');
  const statCalls = document.getElementById('st-calls');
  const statTris = document.getElementById('st-tris');
  const qButtons = [...document.querySelectorAll('#quality button')];

  function syncUI() {
    for (const [n, b] of camButtons) b.classList.toggle('active', state.mode === 'cam' && n === state.current);
    btnOrbit.classList.toggle('active', state.mode === 'orbit');
    btnWalk.classList.toggle('active', state.mode === 'walk');
    hintEl.classList.toggle('on', state.mode === 'walk');
    const surfOn = state.maps.base && state.maps.normal && state.maps.rough;
    const anySurf = state.maps.base || state.maps.normal || state.maps.rough;
    texBtn.textContent = `Surface textures: ${surfOn ? 'on' : 'off'}`;
    texBtn.classList.toggle('off', !surfOn);
    btnLabels.textContent = `Labels: ${state.labels ? 'on' : 'off'}`;
    btnLabels.classList.toggle('off', !state.labels);
    btnCollision.textContent = `Collision: ${state.collision ? 'on' : 'off'}`;
    btnCollision.classList.toggle('active', state.collision);
    for (const k of Object.keys(mapBoxes)) mapBoxes[k].checked = state.maps[k];
    normalVal.textContent = Number(state.normalStrength).toFixed(2);
    normalRange.value = String(state.normalStrength);
    for (const b of qButtons) b.classList.toggle('active', b.dataset.q === state.quality);
    if (collisionGroup) collisionGroup.visible = state.collision;
    if (labelsWrap) labelsWrap.style.display = state.labels && uiOn ? 'block' : 'none';
    if (data && mapsReady) { /* no-op: keeps syncUI cheap before load */ }
  }

  // --------------------------------------------------------------- URL sync ---
  function writeUrl() {
    const p = new URLSearchParams(location.search);
    p.set('cam', state.current);
    if (state.mode === 'walk' || state.mode === 'orbit') p.set('mode', state.mode); else p.delete('mode');
    p.set('labels', state.labels ? '1' : '0');
    p.set('maps', Object.keys(state.maps).filter((k) => state.maps[k]).join(','));
    p.delete('tex');
    p.set('normal', fmt(state.normalStrength, 2));
    p.set('quality', state.quality);
    p.set('collision', state.collision ? '1' : '0');
    history.replaceState(null, '', `${location.pathname}?${p.toString()}${location.hash}`);
  }

  // --------------------------------------------------------------- cameras ---
  function setCam(name) {
    if (!camDefs[name]) return false;
    if (state.mode === 'walk') releaseLock();
    state.mode = 'cam';
    state.current = name;
    jumpCam = null; jumpLook = null;
    syncUI();
    writeUrl();
    return true;
  }
  window.__setCam = (name) => setCam(name);
  window.__camNames = camNames;

  function enterOrbit() {
    if (!model) return;
    const prev = activeCamera();
    const from = prev.position.clone();
    let target;
    if (state.mode === 'walk') {
      target = from.clone().add(new THREE.Vector3(-Math.sin(walk.yaw), -Math.sin(walk.pitch || 0), -Math.cos(walk.yaw)).multiplyScalar(10));
      releaseLock();
    } else if (state.mode === 'jump' && jumpLook) {
      target = jumpLook.clone();
    } else {
      const def = camDefs[state.current];
      target = new THREE.Vector3().fromArray(def && def.look ? def.look : (cfg.orbitTarget || [0, 0, 0]));
    }
    const off = from.clone().sub(target);
    orbit.target.copy(target);
    orbit.dist = clamp(off.length(), 2, 300);
    orbit.theta = Math.atan2(off.x, off.z);
    orbit.phi = clamp(Math.asin(clamp(off.y / (off.length() || 1), -1, 1)), 0.03, 1.52);
    state.mode = 'orbit';
    jumpCam = null;
    syncUI();
    writeUrl();
  }

  function updateOrbitCamera() {
    if (state.mode !== 'orbit') return;
    const cp = Math.cos(orbit.phi);
    orbitCam.position.set(
      orbit.target.x + orbit.dist * cp * Math.sin(orbit.theta),
      orbit.target.y + orbit.dist * Math.sin(orbit.phi),
      orbit.target.z + orbit.dist * cp * Math.cos(orbit.theta),
    );
    orbitCam.up.set(0, 0, -1);
    orbitCam.lookAt(orbit.target);
  }

  function exitToCam() {
    if (state.mode === 'walk') releaseLock();
    state.mode = 'cam';
    jumpCam = null; jumpLook = null;
    syncUI();
    writeUrl();
  }
  function toggleOrbit() { if (state.mode === 'orbit') exitToCam(); else enterOrbit(); }
  function toggleWalk() { if (state.mode === 'walk') exitToCam(); else enterWalk(); }
  btnOrbit.addEventListener('click', toggleOrbit);
  btnWalk.addEventListener('click', toggleWalk);

  // ---------------------------------------------------------------- labels ---
  function buildLabels() {
    labelDefs = [];
    if (data && Array.isArray(data.rooms)) {
      for (const r of data.rooms) {
        const rows = [
          ['Room', r.num], ['Area', r.area], ['Shape', r.shape],
          ['Centre', `${fmt(r.center[0], 1)}, ${fmt(r.center[1], 1)} m`],
          ['Ceiling', `${fmt(r.ceilingY ?? cfg.ceilingY ?? 6, 1)} m`],
        ];
        if (r.radius != null) rows.push(['Radius', `${fmt(r.radius, 2)} m`]);
        if (r.bounds) rows.push(['Size', `${fmt(r.bounds.max[0] - r.bounds.min[0], 1)} x ${fmt(r.bounds.max[1] - r.bounds.min[1], 1)} m`]);
        rows.push(['Floor', '0 m']);
        labelDefs.push({
          kind: 'room', id: 'room-' + r.num, title: r.area, sub: 'Room ' + r.num,
          anchor: new THREE.Vector3(r.center[0], (r.ceilingY ?? 6) * 0.58, r.center[1]),
          center: r.center,
          extent: r.radius ?? (r.bounds ? Math.max(r.bounds.max[0] - r.bounds.min[0], r.bounds.max[1] - r.bounds.min[1]) / 2 : 12),
          rows,
        });
      }
    }
    for (const r of cfg.rooms || []) {
      const floor = r.floorY ?? 0;
      const rows = [['Area', r.num != null ? r.num : r.id], ['Centre', `${fmt(r.center[0], 1)}, ${fmt(r.center[1], 1)} m`], ['Ceiling', `${fmt(r.ceilingY ?? cfg.ceilingY ?? 6, 1)} m`]];
      if (r.radius != null) rows.push(['Radius', `${fmt(r.radius, 1)} m`]);
      if (r.size) rows.push(['Size', `${fmt(r.size[0], 1)} x ${fmt(r.size[1], 1)} m`]);
      if (floor) rows.push(['Floor', `${fmt(floor, 2)} m`]);
      if (r.note) rows.push(['Note', r.note]);
      labelDefs.push({
        kind: 'room', id: r.id, title: r.name, sub: r.sub || 'Area',
        anchor: new THREE.Vector3(r.center[0], r.labelY ?? (floor + 3.4), r.center[1]),
        center: r.center,
        extent: r.radius ?? (r.size ? Math.max(r.size[0], r.size[1]) / 2 : 12),
        rows,
      });
    }
    if (data && Array.isArray(data.portals)) {
      const roomName = new Map((data.rooms || []).map((r) => [r.num, r.area]));
      const roomCenter = new Map((data.rooms || []).map((r) => [r.num, r.center]));
      for (const p of data.portals) {
        const from = roomName.get(p.fromRoom) || ('Room ' + p.fromRoom);
        const to = roomName.get(p.toRoom) || ('Room ' + p.toRoom);
        const kindLabel = p.kind === 'gate' ? 'Gate' : p.kind === 'hall' ? 'Hall' : 'Door';
        const num = p.id.replace(/^\D+/, '');
        const rows = [
          ['Connects', `${from} ↔ ${to}`], ['Clear width', `${fmt(p.clearWidth ?? 9, 1)} m`],
          ['Header height', `${fmt(p.headerY ?? 5.4, 1)} m`], ['Kind', p.kind], ['Access', p.access],
          ['Mech pass', p.mechPass ? 'yes' : 'no'],
        ];
        if (data.doorClearance) rows.push(['Tallest mech', `${fmt(data.doorClearance.mechMaxHeight, 2)} m (margin ${fmt(data.doorClearance.heightMargin, 2)} m)`]);
        labelDefs.push({
          kind: 'door', id: p.id, title: `${kindLabel} ${num} — ${from} / ${to}`, short: `${kindLabel.toUpperCase()} ${num}`,
          sub: kindLabel, anchor: new THREE.Vector3(p.center[0], (p.headerY ?? 5.4) + 0.45, p.center[1]),
          center: p.center, fromCenter: roomCenter.get(p.fromRoom), rows,
        });
      }
    }
    for (const d of cfg.doors || []) {
      const rows = [['Connects', `${d.from} ↔ ${d.to}`], ['Clear width', `${fmt(d.width, 1)} m`], ['Header height', `${fmt(d.headerY, 1)} m`], ['Kind', d.kind || 'door']];
      if (d.note) rows.push(['Note', d.note]);
      labelDefs.push({
        kind: 'door', id: d.id, title: d.name, short: d.short || d.name, sub: d.kind || 'Door',
        anchor: new THREE.Vector3(d.center[0], d.headerY + 0.45, d.center[1]),
        center: d.center, fromCenter: d.fromCenter || [0, 0], rows,
      });
    }
    const mechs = (data && data.mechs) || [];
    for (let i = 0; i < mechs.length; i++) {
      const m = mechs[i];
      const name = Array.isArray(cfg.mechNames) ? cfg.mechNames[i] : (cfg.mechNames && m.key ? cfg.mechNames[m.key] : null);
      const title = name || (m.key && m.key !== 'mech' ? m.key.toUpperCase() : `MECH ${i + 1}`);
      const rows = [
        ['Position', `${fmt(m.x, 2)}, ${fmt(m.z, 2)} m`], ['Height', `${fmt(m.height, 2)} m`],
        ['Width', `${fmt(m.width, 2)} m`], ['Radius', `${fmt(m.radius, 2)} m`], ['Parts', m.parts],
      ];
      labelDefs.push({
        kind: 'mech', id: 'mech-' + i, title, short: title, sub: 'Mech',
        anchor: new THREE.Vector3(m.x, m.height + 0.45, m.z),
        center: [m.x, m.z], height: m.height, radius: m.radius, rows, mech: m,
      });
    }
    renderLabelDom();
  }

  function renderLabelDom() {
    labelsWrap.innerHTML = '';
    labelEls = [];
    const frag = document.createDocumentFragment();
    for (const def of labelDefs) {
      const el = document.createElement('button');
      el.type = 'button';
      el.className = `lbl lbl-${def.kind}`;
      el.dataset.kind = def.kind;
      el.dataset.id = def.id;
      el.textContent = def.kind === 'room' ? def.title : (def.short || def.title);
      el.addEventListener('click', (e) => { e.stopPropagation(); selectLabel(def); });
      frag.appendChild(el);
      labelEls.push({ def, el });
    }
    labelsWrap.appendChild(frag);
  }

  function jumpFor(def) {
    if (def.kind === 'room') {
      const ext = def.extent || 12;
      const dist = Math.max(18, ext * 1.9);
      return {
        pos: [def.center[0] + 0.62 * dist, Math.max(13, ext * 0.95), def.center[1] + 0.78 * dist],
        look: [def.center[0], 1.4, def.center[1]],
      };
    }
    if (def.kind === 'door') {
      const fc = def.fromCenter || def.center;
      let dx = def.center[0] - fc[0], dz = def.center[1] - fc[1];
      const L = Math.hypot(dx, dz) || 1;
      dx /= L; dz /= L;
      return { pos: [def.center[0] + dx * 13, 3.4, def.center[1] + dz * 13], look: [def.center[0], 2.2, def.center[1]] };
    }
    const h = def.height || 4;
    const dist = Math.max(8, h * 1.75 + 3);
    return {
      pos: [def.center[0] + 0.65 * dist, h * 0.78, def.center[1] + 0.76 * dist],
      look: [def.center[0], h * 0.48, def.center[1]],
    };
  }

  function selectLabel(def) {
    if (!model) return;
    if (state.mode === 'walk') releaseLock();
    const j = jumpFor(def);
    jumpCam = new THREE.PerspectiveCamera(52, W() / H(), 0.1, 900);
    jumpCam.position.fromArray(j.pos);
    jumpCam.lookAt(new THREE.Vector3().fromArray(j.look));
    jumpLook = new THREE.Vector3().fromArray(j.look);
    state.mode = 'jump';
    cardDef = def;
    cardKind.textContent = def.kind === 'room' ? 'ROOM / AREA' : def.kind === 'door' ? 'DOOR' : 'MECH';
    cardTitle.textContent = def.title;
    cardSub.textContent = def.sub || '';
    cardBody.innerHTML = def.rows.map(([k, v]) => `<tr><th>${esc(k)}</th><td>${esc(String(v))}</td></tr>`).join('');
    cardEl.classList.add('on');
    for (const L of labelEls) L.el.classList.toggle('sel', L.def === def);
    syncUI();
    writeUrl();
  }
  document.getElementById('card-close').addEventListener('click', () => {
    cardEl.classList.remove('on');
    for (const L of labelEls) L.el.classList.remove('sel');
    cardDef = null;
  });
  btnLabels.addEventListener('click', () => { state.labels = !state.labels; syncUI(); writeUrl(); });
  window.__setLabels = (on) => { state.labels = !!on; syncUI(); writeUrl(); return true; };

  function updateLabels(cam) {
    if (!labelEls.length) return;
    const show = state.labels && uiOn && !document.body.classList.contains('nohud');
    if (!show) { labelsWrap.style.display = 'none'; return; }
    labelsWrap.style.display = 'block';
    const w = W(), h = H();
    const v = new THREE.Vector3();
    for (const L of labelEls) {
      const def = L.def;
      v.copy(def.anchor).project(cam);
      let vis = v.z > -1 && v.z < 1;
      const sx = (v.x * 0.5 + 0.5) * w, sy = (-v.y * 0.5 + 0.5) * h;
      if (sx < -20 || sx > w + 20 || sy < -20 || sy > h + 20) vis = false;
      if (vis && def.kind !== 'room') {
        // doors and mechs are small: hide their labels when the camera is far away
        const dx = def.anchor.x - cam.position.x, dy = def.anchor.y - cam.position.y, dz = def.anchor.z - cam.position.z;
        const lim = def.kind === 'door' ? 75 : 62;
        if (Math.hypot(dx, dy, dz) > lim) vis = false;
      }
      if (vis && state.mode === 'walk') {
        const dx = def.anchor.x - walkCam.position.x, dz = def.anchor.z - walkCam.position.z;
        if (Math.hypot(dx, dz) > 70) vis = false;
      }
      L.el.style.display = vis ? 'block' : 'none';
      if (vis) L.el.style.transform = `translate(-50%, -50%) translate(${sx.toFixed(1)}px, ${sy.toFixed(1)}px)`;
    }
  }

  // ------------------------------------------------------------------ maps ---
  function applyMaps() {
    for (const m of textured) {
      const s = m.userData.savedMaps;
      m.map = state.maps.base ? s.map : null;
      m.normalMap = state.maps.normal ? s.normalMap : null;
      m.roughnessMap = state.maps.rough ? s.roughnessMap : null;
      const k = (m.userData.normalScale ?? 1) * state.normalStrength;
      if (m.normalScale) m.normalScale.set(k, k);
      m.needsUpdate = true;
    }
    for (const m of emissiveMats) {
      m.emissiveMap = state.maps.emissive ? m.userData.savedEmissive : null;
      m.needsUpdate = true;
    }
    syncUI();
  }
  function setSurface(on) {
    state.maps.base = state.maps.normal = state.maps.rough = !!on;
    if (model) applyMaps(); else syncUI();
    writeUrl();
  }
  texBtn.addEventListener('click', () => setSurface(!(state.maps.base && state.maps.normal && state.maps.rough)));
  for (const k of Object.keys(mapBoxes)) {
    mapBoxes[k].addEventListener('change', () => { state.maps[k] = mapBoxes[k].checked; if (model) applyMaps(); writeUrl(); });
  }
  normalRange.addEventListener('input', () => {
    state.normalStrength = clamp(parseFloat(normalRange.value) || 0, 0, 2);
    for (const m of textured) {
      const k = (m.userData.normalScale ?? 1) * state.normalStrength;
      if (m.normalScale) m.normalScale.set(k, k);
    }
    normalVal.textContent = Number(state.normalStrength).toFixed(2);
  });
  normalRange.addEventListener('change', writeUrl);
  window.__setTextures = (on) => { setSurface(!!on); return true; };

  // --------------------------------------------------------------- quality ---
  function applyQuality(q) {
    state.quality = ['high', 'medium', 'low'].includes(q) ? q : 'high';
    const shadows = state.quality === 'high';
    const pr = state.quality === 'low' ? 0.75 : 1;
    const fills = state.quality !== 'low';
    renderer.shadowMap.enabled = shadows;
    key.castShadow = shadows;
    if (renderer.getPixelRatio() !== pr) renderer.setPixelRatio(pr);
    renderer.setSize(W(), H());
    for (const l of fillLights) l.visible = fills;
    if (model) {
      model.traverse((o) => {
        if (!o.isMesh) return;
        const mats = Array.isArray(o.material) ? o.material : [o.material];
        for (const m of mats) if (m) m.needsUpdate = true;
      });
    }
    syncUI();
  }
  for (const b of qButtons) b.addEventListener('click', () => { applyQuality(b.dataset.q); writeUrl(); });
  window.__setQuality = (q) => { applyQuality(q); writeUrl(); return true; };

  // ------------------------------------------------------ collision overlay ---
  function buildCollisionOverlay() {
    if (collisionGroup || !data) return;
    const c = data.collision || {};
    collisionGroup = new THREE.Group();
    collisionGroup.name = 'collision-overlay';
    const segs = { boxes: [], obbs: [], cyls: [], arcs: [], walk: [], doors: [], mechs: [] };
    const seg = (arr, a, b) => arr.push(a[0], a[1], a[2], b[0], b[1], b[2]);
    const edges = (arr, mn, mx) => {
      const [x0, y0, z0] = mn, [x1, y1, z1] = mx;
      const pts = [[x0, y0, z0], [x1, y0, z0], [x1, y0, z1], [x0, y0, z1], [x0, y1, z0], [x1, y1, z0], [x1, y1, z1], [x0, y1, z1]];
      for (const [i, j] of [[0, 1], [1, 2], [2, 3], [3, 0], [4, 5], [5, 6], [6, 7], [7, 4], [0, 4], [1, 5], [2, 6], [3, 7]]) seg(arr, pts[i], pts[j]);
    };
    const circle = (arr, cx, cz, r, y, n = 24) => {
      for (let i = 0; i < n; i++) {
        const a0 = (i / n) * Math.PI * 2, a1 = ((i + 1) / n) * Math.PI * 2;
        seg(arr, [cx + r * Math.cos(a0), y, cz + r * Math.sin(a0)], [cx + r * Math.cos(a1), y, cz + r * Math.sin(a1)]);
      }
    };
    for (const b of c.boxes || []) edges(segs.boxes, b.min, b.max);
    for (const o of c.obbs || []) {
      const co = Math.cos(o.rot), si = Math.sin(o.rot), hx = o.w / 2, hz = o.d / 2;
      const pts = [[-hx, -hz], [hx, -hz], [hx, hz], [-hx, hz]].map(([lx, lz]) => [o.x + lx * co - lz * si, o.z + lx * si + lz * co]);
      for (const y of [o.y0, o.y1]) {
        for (let i = 0; i < 4; i++) {
          const a = pts[i], b2 = pts[(i + 1) % 4];
          seg(segs.obbs, [a[0], y, a[1]], [b2[0], y, b2[1]]);
        }
      }
      for (let i = 0; i < 4; i++) seg(segs.obbs, [pts[i][0], o.y0, pts[i][1]], [pts[i][0], o.y1, pts[i][1]]);
    }
    for (const cy of c.cylinders || []) {
      circle(segs.cyls, cy.x, cy.z, cy.r, cy.y0, 14);
      circle(segs.cyls, cy.x, cy.z, cy.r, cy.y1, 14);
      for (let k = 0; k < 4; k++) {
        const a = (k / 4) * Math.PI * 2;
        seg(segs.cyls, [cy.x + cy.r * Math.cos(a), cy.y0, cy.z + cy.r * Math.sin(a)], [cy.x + cy.r * Math.cos(a), cy.y1, cy.z + cy.r * Math.sin(a)]);
      }
    }
    const arcSegs = 12;
    for (const a of c.arcs || []) {
      for (let i = 0; i < arcSegs; i++) {
        const t0 = a.a0 + ((a.a1 - a.a0) * i) / arcSegs, t1 = a.a0 + ((a.a1 - a.a0) * (i + 1)) / arcSegs;
        const p0 = [a.cx + a.r * Math.cos(t0), a.cz + a.r * Math.sin(t0)];
        const p1 = [a.cx + a.r * Math.cos(t1), a.cz + a.r * Math.sin(t1)];
        for (const y of [a.y0, a.y1]) seg(segs.arcs, [p0[0], y, p0[1]], [p1[0], y, p1[1]]);
        seg(segs.arcs, [p0[0], a.y0, p0[1]], [p0[0], a.y1, p0[1]]);
      }
      const tE = a.a1;
      const pe = [a.cx + a.r * Math.cos(tE), a.cz + a.r * Math.sin(tE)];
      seg(segs.arcs, [pe[0], a.y0, pe[1]], [pe[0], a.y1, pe[1]]);
    }
    const walkShapes = (data.walkable && data.walkable.length ? data.walkable : cfg.walkable) || [];
    for (const w of walkShapes) {
      const y = 0.1;
      if (w.kind === 'rect') {
        const x0 = w.min[0], z0 = w.min[1], x1 = w.max[0], z1 = w.max[1];
        seg(segs.walk, [x0, y, z0], [x1, y, z0]); seg(segs.walk, [x1, y, z0], [x1, y, z1]);
        seg(segs.walk, [x1, y, z1], [x0, y, z1]); seg(segs.walk, [x0, y, z1], [x0, y, z0]);
      } else if (w.kind === 'circle') {
        circle(segs.walk, w.center[0], w.center[1], w.radius, y, 48);
      } else if (w.kind === 'annulus') {
        circle(segs.walk, w.center[0], w.center[1], w.r0, y, 64);
        circle(segs.walk, w.center[0], w.center[1], w.r1, y, 64);
      }
    }
    for (const def of labelDefs) {
      if (def.kind === 'door') {
        const fc = def.fromCenter || def.center;
        let dx = def.center[0] - fc[0], dz = def.center[1] - fc[1];
        const L = Math.hypot(dx, dz) || 1; dx /= L; dz /= L;
        const px = -dz, pz = dx;
        const w = (def.rows.find(([k]) => k === 'Clear width') || [])[1];
        const hh = (def.rows.find(([k]) => k === 'Header height') || [])[1];
        const half = (parseFloat(w) || 4) / 2, hY = parseFloat(hh) || 5.3;
        const a = [def.center[0] - px * half, 0.1, def.center[1] - pz * half];
        const b = [def.center[0] + px * half, 0.1, def.center[1] + pz * half];
        seg(segs.doors, a, b);
        seg(segs.doors, [a[0], hY, a[2]], [b[0], hY, b[2]]);
        seg(segs.doors, a, [a[0], hY, a[2]]);
        seg(segs.doors, b, [b[0], hY, b[2]]);
      } else if (def.kind === 'mech' && def.mech) {
        const m = def.mech, r = m.width / 2;
        circle(segs.mechs, m.x, m.z, r, 0.08, 24);
        circle(segs.mechs, m.x, m.z, r, m.height, 24);
        for (let k = 0; k < 4; k++) {
          const a = (k / 4) * Math.PI * 2;
          seg(segs.mechs, [m.x + r * Math.cos(a), 0.08, m.z + r * Math.sin(a)], [m.x + r * Math.cos(a), m.height, m.z + r * Math.sin(a)]);
        }
      }
    }
    const colors = { boxes: 0x38bdf8, obbs: 0xf43f5e, cyls: 0xfde047, arcs: 0xf43f5e, walk: 0x34d399, doors: 0xc084fc, mechs: 0xff9f1c };
    for (const k of Object.keys(segs)) {
      if (!segs[k].length) continue;
      const g = new THREE.BufferGeometry();
      g.setAttribute('position', new THREE.Float32BufferAttribute(segs[k], 3));
      const mat = new THREE.LineBasicMaterial({ color: colors[k], transparent: true, opacity: 0.85, depthWrite: false });
      collisionGroup.add(new THREE.LineSegments(g, mat));
    }
    collisionGroup.visible = state.collision;
    scene.add(collisionGroup);
  }
  function setCollision(on) {
    state.collision = !!on;
    if (state.collision) buildCollisionOverlay();
    if (collisionGroup) collisionGroup.visible = state.collision;
    syncUI();
    writeUrl();
  }
  btnCollision.addEventListener('click', () => setCollision(!state.collision));
  window.__setCollision = (on) => { setCollision(!!on); return true; };

  // ---------------------------------------------------------- walk-through ---
  const keys = new Set();
  const PLAYER_R = cfg.walk?.radius ?? 0.38;
  const EYE = cfg.walk?.eye ?? 1.7;
  const WALK_SPEED = cfg.walk?.speed ?? 4.0;
  const RUN_SPEED = cfg.walk?.runSpeed ?? 8.0;

  function walkShapes() {
    return (data && data.walkable && data.walkable.length ? data.walkable : cfg.walkable) || [];
  }
  function inShape(w, x, z) {
    if (w.kind === 'rect') return x >= w.min[0] && x <= w.max[0] && z >= w.min[1] && z <= w.max[1];
    if (w.kind === 'circle') return Math.hypot(x - w.center[0], z - w.center[1]) <= w.radius;
    if (w.kind === 'annulus') { const d = Math.hypot(x - w.center[0], z - w.center[1]); return d >= w.r0 && d <= w.r1; }
    return false;
  }
  function floorAt(x, z) {
    let best = null;
    for (const w of walkShapes()) {
      if (!inShape(w, x, z)) continue;
      const fy = w.floorY ?? 0;
      if (best === null || fy < best) best = fy;
    }
    return best;
  }
  function hitsShape(x, z, radius, yLo, yHi) {
    const c = data.collision || {};
    for (const b of c.boxes || []) {
      if (b.max[1] <= yLo || b.min[1] >= yHi) continue;
      if (x < b.min[0] - radius || x > b.max[0] + radius || z < b.min[2] - radius || z > b.max[2] + radius) continue;
      const px = Math.max(b.min[0], Math.min(x, b.max[0]));
      const pz = Math.max(b.min[2], Math.min(z, b.max[2]));
      const dx = x - px, dz = z - pz;
      if (dx * dx + dz * dz < radius * radius) return true;
    }
    for (const o of c.obbs || []) {
      if (o.y1 <= yLo || o.y0 >= yHi) continue;
      const dx = x - o.x, dz = z - o.z;
      const rr = Math.hypot(o.w, o.d) / 2 + radius;
      if (dx * dx + dz * dz > rr * rr) continue;
      const co = Math.cos(o.rot), si = Math.sin(o.rot);
      const lx = dx * co + dz * si, lz = -dx * si + dz * co;
      const qx = Math.max(-o.w / 2, Math.min(lx, o.w / 2));
      const qz = Math.max(-o.d / 2, Math.min(lz, o.d / 2));
      const ex = lx - qx, ez = lz - qz;
      if (ex * ex + ez * ez < radius * radius) return true;
    }
    for (const cy of c.cylinders || []) {
      if (cy.y1 <= yLo || cy.y0 >= yHi) continue;
      const dx = x - cy.x, dz = z - cy.z, rr = cy.r + radius;
      if (dx * dx + dz * dz < rr * rr) return true;
    }
    for (const a of c.arcs || []) {
      if (a.y1 <= yLo || a.y0 >= yHi) continue;
      const dx = x - a.cx, dz = z - a.cz, d = Math.hypot(dx, dz);
      const half = a.thick / 2;
      if (d < a.r - half - radius || d > a.r + half + radius) continue;
      const ang = Math.atan2(dz, dx);
      let inArc = false;
      for (let k = -2; k <= 2; k++) {
        const t = ang + k * Math.PI * 2;
        if (t >= a.a0 && t <= a.a1) { inArc = true; break; }
      }
      if (inArc) return true;
      for (const t of [a.a0, a.a1]) {
        const ex = a.cx + a.r * Math.cos(t) - x, ez = a.cz + a.r * Math.sin(t) - z;
        const rr = half + radius;
        if (ex * ex + ez * ez < rr * rr) return true;
      }
    }
    return false;
  }
  function canStand(x, z) {
    const fy = floorAt(x, z);
    if (fy === null) return false;
    return !hitsShape(x, z, PLAYER_R, fy + 0.28, fy + 1.75);
  }

  function enterWalk() {
    if (!model || !data) return;
    if (!walk.started) {
      walk.x = cfg.spawn?.x ?? 0;
      walk.z = cfg.spawn?.z ?? 0;
      walk.yaw = cfg.spawn?.yaw ?? 0;
      walk.started = true;
    }
    if (floorAt(walk.x, walk.z) === null || !canStand(walk.x, walk.z)) {
      // move to the nearest clear spot around the spawn point
      outer: for (let r = 0.5; r <= 8; r += 0.5) {
        for (let a = 0; a < 16; a++) {
          const x = walk.x + r * Math.cos((a / 16) * Math.PI * 2), z = walk.z + r * Math.sin((a / 16) * Math.PI * 2);
          if (canStand(x, z)) { walk.x = x; walk.z = z; break outer; }
        }
      }
    }
    state.mode = 'walk';
    jumpCam = null;
    walk.pitch = 0;
    walk.y = floorAt(walk.x, walk.z) ?? 0;
    walkCam.aspect = W() / H();
    walkCam.updateProjectionMatrix();
    walkCam.position.set(walk.x, walk.y + EYE, walk.z);
    walkCam.rotation.set(0, walk.yaw, 0, 'YXZ');
    syncUI();
    writeUrl();
  }
  function releaseLock() {
    if (document.pointerLockElement === canvas) { try { document.exitPointerLock(); } catch {} }
    dragging = null;
  }
  function updateWalk(dt) {
    let f = 0, s = 0;
    if (keys.has('KeyW') || keys.has('ArrowUp')) f += 1;
    if (keys.has('KeyS') || keys.has('ArrowDown')) f -= 1;
    if (keys.has('KeyD')) s += 1;
    if (keys.has('KeyA')) s -= 1;
    if (keys.has('ArrowLeft')) walk.yaw += 1.9 * dt;
    if (keys.has('ArrowRight')) walk.yaw -= 1.9 * dt;
    if (f || s) {
      const speed = keys.has('ShiftLeft') || keys.has('ShiftRight') ? RUN_SPEED : WALK_SPEED;
      const len = Math.hypot(f, s) || 1;
      const fwdX = -Math.sin(walk.yaw), fwdZ = -Math.cos(walk.yaw);
      const rightX = Math.cos(walk.yaw), rightZ = -Math.sin(walk.yaw);
      const vx = ((fwdX * f + rightX * s) / len) * speed * dt;
      const vz = ((fwdZ * f + rightZ * s) / len) * speed * dt;
      const steps = Math.max(1, Math.ceil(Math.hypot(vx, vz) / 0.15));
      for (let i = 0; i < steps; i++) {
        const sx = vx / steps, sz = vz / steps;
        if (canStand(walk.x + sx, walk.z)) walk.x += sx;
        if (canStand(walk.x, walk.z + sz)) walk.z += sz;
      }
    }
    const fy = floorAt(walk.x, walk.z) ?? walk.y;
    walk.y += (fy - walk.y) * Math.min(1, dt * 12);
    walkCam.position.set(walk.x, walk.y + EYE, walk.z);
    walkCam.rotation.set(walk.pitch, walk.yaw, 0, 'YXZ');
  }
  window.__setMode = (m) => {
    if (m === 'walk') enterWalk();
    else if (m === 'orbit') enterOrbit();
    else exitToCam();
    return state.mode;
  };
  window.__walkState = () => ({ x: walk.x, z: walk.z, y: walk.y, yaw: walk.yaw, floor: floorAt(walk.x, walk.z), stand: data ? canStand(walk.x, walk.z) : null });
  window.__setWalk = (x, z, yaw) => {
    if (!data || floorAt(x, z) === null || !canStand(x, z)) return false;
    walk.x = x; walk.z = z; walk.started = true;
    if (yaw != null) walk.yaw = yaw;
    walk.y = floorAt(x, z);
    walkCam.position.set(walk.x, walk.y + EYE, walk.z);
    return true;
  };

  // ------------------------------------------------------------ input events ---
  let dragging = null; // { id, x, y, moved, pan, pinch }
  const pointers = new Map();
  let pinchPrev = null;

  canvas.addEventListener('pointerdown', (e) => {
    try { canvas.setPointerCapture?.(e.pointerId); } catch {}
    pointers.set(e.pointerId, { x: e.clientX, y: e.clientY });
    if (state.mode === 'orbit' && pointers.size === 2) {
      const [a, b] = [...pointers.values()];
      pinchPrev = { dist: Math.hypot(a.x - b.x, a.y - b.y), mx: (a.x + b.x) / 2, my: (a.y + b.y) / 2 };
      dragging = null;
      return;
    }
    dragging = { id: e.pointerId, x: e.clientX, y: e.clientY, moved: 0, pan: e.shiftKey || e.button === 2 };
  });
  canvas.addEventListener('pointermove', (e) => {
    if (pointers.has(e.pointerId)) pointers.set(e.pointerId, { x: e.clientX, y: e.clientY });
    if (state.mode === 'walk') {
      if (document.pointerLockElement === canvas) {
        walk.yaw -= (e.movementX || 0) * 0.0022;
        walk.pitch = clamp(walk.pitch - (e.movementY || 0) * 0.0022, -1.45, 1.45);
      } else if (dragging && dragging.id === e.pointerId) {
        const dx = e.clientX - dragging.x, dy = e.clientY - dragging.y;
        dragging.x = e.clientX; dragging.y = e.clientY;
        dragging.moved += Math.abs(dx) + Math.abs(dy);
        walk.yaw -= dx * 0.0032;
        walk.pitch = clamp(walk.pitch - dy * 0.0032, -1.45, 1.45);
      }
      return;
    }
    if (state.mode === 'orbit') {
      if (pointers.size === 2 && pinchPrev) {
        const [a, b] = [...pointers.values()];
        const dist = Math.hypot(a.x - b.x, a.y - b.y);
        const mx = (a.x + b.x) / 2, my = (a.y + b.y) / 2;
        if (dist > 0 && pinchPrev.dist > 0) orbit.dist = clamp(orbit.dist * (pinchPrev.dist / dist), 2, 300);
        const dx = mx - pinchPrev.mx, dy = my - pinchPrev.my;
        orbit.theta -= dx * 0.005;
        orbit.phi = clamp(orbit.phi - dy * 0.005, 0.03, 1.52);
        pinchPrev = { dist, mx, my };
        return;
      }
      if (!dragging || dragging.id !== e.pointerId) return;
      const dx = e.clientX - dragging.x, dy = e.clientY - dragging.y;
      dragging.x = e.clientX; dragging.y = e.clientY;
      if (dragging.pan) {
        // pan the target in the camera's right / up plane
        const scale = orbit.dist * 0.0016;
        const right = new THREE.Vector3().setFromMatrixColumn(orbitCam.matrix, 0);
        const up = new THREE.Vector3().setFromMatrixColumn(orbitCam.matrix, 1);
        orbit.target.addScaledVector(right, -dx * scale).addScaledVector(up, dy * scale);
      } else {
        orbit.theta -= dx * 0.005;
        orbit.phi = clamp(orbit.phi + dy * 0.005, 0.03, 1.52);
      }
    }
  });
  function endPointer(e) {
    pointers.delete(e.pointerId);
    if (pointers.size < 2) pinchPrev = null;
    if (!dragging || dragging.id !== e.pointerId) return;
    const d = dragging;
    dragging = null;
    if (state.mode === 'walk' && d.moved < 5 && document.pointerLockElement !== canvas) {
      try { const r = canvas.requestPointerLock?.(); if (r && r.catch) r.catch(() => {}); } catch {}
    }
  }
  canvas.addEventListener('pointerup', endPointer);
  canvas.addEventListener('pointercancel', endPointer);
  canvas.addEventListener('contextmenu', (e) => e.preventDefault());
  canvas.addEventListener('wheel', (e) => {
    if (state.mode !== 'orbit') return;
    e.preventDefault();
    orbit.dist = clamp(orbit.dist * Math.exp(e.deltaY * 0.0012), 2, 300);
  }, { passive: false });

  addEventListener('keydown', (e) => {
    const tag = (e.target && e.target.tagName) || '';
    if (tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT') return;
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    keys.add(e.code);
    if (state.mode === 'walk' && ['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Space'].includes(e.code)) e.preventDefault();
    if (e.code === 'Escape') {
      if (state.mode === 'walk' || state.mode === 'orbit') exitToCam();
      else if (state.mode === 'jump') exitToCam();
      return;
    }
    if (e.repeat) return;
    if (e.code === 'BracketLeft' || e.code === 'BracketRight') {
      const i = camNames.indexOf(state.current);
      const ni = (i + (e.code === 'BracketRight' ? 1 : -1) + camNames.length) % camNames.length;
      setCam(camNames[ni]);
      return;
    }
    if (e.code === 'KeyW' && state.mode !== 'walk') toggleWalk();
    else if (e.code === 'KeyO') toggleOrbit();
    else if (e.code === 'KeyT') setSurface(!(state.maps.base && state.maps.normal && state.maps.rough));
    else if (e.code === 'KeyL') { state.labels = !state.labels; syncUI(); writeUrl(); }
    else if (e.code === 'KeyC') setCollision(!state.collision);
    else if (e.code === 'KeyH') document.body.classList.toggle('nohud');
  });
  addEventListener('keyup', (e) => keys.delete(e.code));
  addEventListener('blur', () => keys.clear());

  // --------------------------------------------------------------- resize ---
  function onResize() {
    renderer.setSize(W(), H());
    presetCams.clear();
    for (const c of [walkCam, orbitCam, jumpCam]) {
      if (!c) continue;
      c.aspect = W() / H();
      c.updateProjectionMatrix();
    }
  }
  addEventListener('resize', onResize);

  // ------------------------------------------------------------- loading ---
  const loadEl = document.getElementById('load');
  const loadTxt = document.getElementById('loadtxt');
  const loadFill = document.getElementById('loadfill');
  function setProgress(loaded, total) {
    if (total > 0) {
      const pct = Math.max(0, Math.min(100, Math.round((loaded / total) * 100)));
      loadTxt.textContent = `Loading level ${pct}%`;
      loadFill.style.width = `${pct}%`;
    } else {
      loadTxt.textContent = `Loading level ${(loaded / 1048576).toFixed(1)} MB`;
    }
  }

  let mapsReady = false;
  function onModelLoaded(gltf) {
    model = gltf.scene;
    model.traverse((o) => {
      if (!o.isMesh) return;
      o.castShadow = true;
      o.receiveShadow = true;
      const mats = Array.isArray(o.material) ? o.material : [o.material];
      for (const m of mats) {
        if (!m) continue;
        if (m.map) m.map.anisotropy = 4;
        if (m.emissiveMap && !m.map) {
          if (!emissiveMats.has(m)) { m.userData.savedEmissive = m.emissiveMap; emissiveMats.add(m); }
        } else if (m.map && m.normalMap && !m.userData.savedMaps) {
          m.userData.savedMaps = { map: m.map, normalMap: m.normalMap, roughnessMap: m.roughnessMap };
          m.userData.normalScale = m.normalScale ? m.normalScale.x : 1;
          textured.add(m);
        }
      }
    });
    scene.add(model);
    buildLabels();
    applyQuality(state.quality);
    createCollisionIfNeeded();
    applyMaps();
    setProgress(1, 1);
    loadEl.classList.add('done');
    // deep-link start state
    if (startMode === 'walk') enterWalk();
    else if (startMode === 'orbit') enterOrbit();
    else { state.mode = 'cam'; jumpCam = null; }
    syncUI();
    window.__ready = true;
  }

  function createCollisionIfNeeded() {
    if (state.collision) buildCollisionOverlay();
  }

  function loadAll() {
    const onErr = (err) => {
      window.__error = String((err && err.message) || err);
      loadTxt.textContent = 'Load failed';
      console.error(err);
    };
    new GLTFLoader().load(cfg.glb, (gltf) => {
      if (!data) { onErr(new Error('level data did not load')); return; }
      onModelLoaded(gltf);
    }, (ev) => setProgress(ev.loaded || 0, ev.total || 0), onErr);
    fetch(cfg.data).then((r) => {
      if (!r.ok) throw new Error(`GET ${cfg.data} -> ${r.status}`);
      return r.json();
    }).then((j) => { data = j; }).catch(onErr);
  }
  loadAll();

  // --------------------------------------------------------- render loop ---
  let lastT = performance.now(), fpsFrames = 0, fpsT = lastT;
  function loop(now) {
    requestAnimationFrame(loop);
    const dt = Math.min(0.1, Math.max(0, (now - lastT) / 1000));
    lastT = now;
    if (!model) return;
    if (state.mode === 'walk') updateWalk(dt);
    updateOrbitCamera();
    const cam = activeCamera();
    renderer.render(scene, cam);
    updateLabels(cam);
    fpsFrames++;
    if (now - fpsT >= 500) {
      statFps.textContent = String(Math.round((fpsFrames * 1000) / (now - fpsT)));
      statCalls.textContent = String(renderer.info.render.calls);
      statTris.textContent = renderer.info.render.triangles.toLocaleString('en-US');
      fpsFrames = 0; fpsT = now;
    }
  }
  syncUI();
  requestAnimationFrame(loop);

  window.__state = () => ({
    mode: state.mode, cam: state.current, labels: state.labels, maps: { ...state.maps },
    normalStrength: state.normalStrength, quality: state.quality, collision: state.collision,
    walk: state.mode === 'walk' ? window.__walkState() : null,
    labelCount: labelEls.length,
  });
}
