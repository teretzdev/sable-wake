// VerdantAI tiny-folk village showcase.
// Pure simulation lives in scenario.js; procedural people live in rig.js;
// this file renders the diorama, drives the camera and wires up the UI.

import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { buildEnvironment } from './scene.js';
import { TinyPersonRig, StrawDummyRig, getPersonSpec, ARMORY_ROSTER } from './rig.js';
import {
  createSparringWorld,
  beginRound,
  summarizeRound,
  runFightMatrix,
  summarizeFightMatrix,
  matrixToCsv,
  runTournament,
  createDummyWorld,
  dummyGap,
  DUMMY_CRIT_STUN,
  SPAR_WEAPONS,
  SPAR_CENTER,
  SPAR_SPOTS,
  SPAR_RING_RADIUS,
  SERIES_WINS,
  seriesWinner,
  MATRIX_RUNS,
  MATRIX_MAX_SECONDS,
  CUP_MATCH_WINS,
  CUP_MAX_FIGHTS
} from './sparring.js';
import {
  createScenario,
  stepScenario,
  setHeroDestination,
  ARENA,
  HERO_SPEED
} from './scenario.js';
import { WEAPONS } from '../src/index.js';

const FACTION_COLOR = { village: '#57d6b3', raiders: '#f07f56' };
const FACTION_LABEL = { village: 'Village Folk', raiders: 'Raiders' };
const FIXED_STEP = 1 / 60;
const SPEEDS = [1, 2, 4];
const TAU = Math.PI * 2;

const STATE_LABEL = {
  idle: 'idle', patrol: 'patrol', investigate: 'investigate', chase: 'chase',
  attack: 'attack', flee: 'flee', follow: 'follow', stunned: 'stunned',
  dead: 'down', return: 'return', hold: 'holding'
};

function clamp(value, min, max) {
  return value < min ? min : value > max ? max : value;
}

/** Short state label shown for an agent (down when dead). */
function agentTag(entity) {
  return entity.isAlive ? (STATE_LABEL[entity.state] ?? entity.state) : 'down';
}

function formatTime(seconds) {
  const s = Math.max(0, Math.floor(seconds));
  return `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`;
}

// ------------------------------------------------------------------ audio

class Sfx {
  constructor() {
    this.enabled = false;
    this.ctx = null;
    this.master = null;
    this.noiseBuffer = null;
    this.last = new Map();
  }

  async enable() {
    if (!this.ctx) {
      const AC = window.AudioContext || window.webkitAudioContext;
      if (!AC) throw new Error('WebAudio is not available');
      this.ctx = new AC();
      this.master = this.ctx.createGain();
      this.master.gain.value = 0.2;
      this.master.connect(this.ctx.destination);
      const length = Math.floor(this.ctx.sampleRate * 0.6);
      this.noiseBuffer = this.ctx.createBuffer(1, length, this.ctx.sampleRate);
      const data = this.noiseBuffer.getChannelData(0);
      for (let i = 0; i < length; i++) data[i] = Math.random() * 2 - 1;
    }
    await this.ctx.resume();
    this.enabled = true;
  }

  disable() {
    this.enabled = false;
  }

  gate(key, ms) {
    const now = performance.now();
    const prev = this.last.get(key) ?? -Infinity;
    if (now - prev < ms) return false;
    this.last.set(key, now);
    return true;
  }

  tone(freq, endFreq, dur, type = 'sine', vol = 0.5, delay = 0) {
    if (!this.enabled || !this.ctx) return;
    const t0 = this.ctx.currentTime + delay;
    const osc = this.ctx.createOscillator();
    const gain = this.ctx.createGain();
    osc.type = type;
    osc.frequency.setValueAtTime(freq, t0);
    if (endFreq) osc.frequency.exponentialRampToValueAtTime(Math.max(20, endFreq), t0 + dur);
    gain.gain.setValueAtTime(0.0001, t0);
    gain.gain.exponentialRampToValueAtTime(vol, t0 + 0.008);
    gain.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);
    osc.connect(gain).connect(this.master);
    osc.start(t0);
    osc.stop(t0 + dur + 0.03);
  }

  noise(dur, vol, freq, q = 1, type = 'bandpass', delay = 0) {
    if (!this.enabled || !this.ctx || !this.noiseBuffer) return;
    const t0 = this.ctx.currentTime + delay;
    const src = this.ctx.createBufferSource();
    src.buffer = this.noiseBuffer;
    src.loop = true;
    const filter = this.ctx.createBiquadFilter();
    filter.type = type;
    filter.frequency.value = freq;
    filter.Q.value = q;
    const gain = this.ctx.createGain();
    gain.gain.setValueAtTime(0.0001, t0);
    gain.gain.exponentialRampToValueAtTime(vol, t0 + 0.01);
    gain.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);
    src.connect(filter).connect(gain).connect(this.master);
    src.start(t0);
    src.stop(t0 + dur + 0.03);
  }

  bow(variant = 'draw') {
    if (!this.gate('bow', 70)) return;
    const base = variant === 'snap' ? 520 : variant === 'high' ? 360 : 420;
    this.tone(base, base * 0.36, variant === 'snap' ? 0.11 : 0.16, 'triangle', 0.35);
    this.noise(variant === 'snap' ? 0.06 : 0.09, 0.22, variant === 'high' ? 1500 : 1900, 0.8);
  }

  swing(variant = '') {
    if (!this.gate('swing', 70)) return;
    const heavy = ['smash', 'cleave', 'chop', 'overhead', 'cast', 'hurlOver'].includes(variant);
    this.noise(heavy ? 0.13 : 0.08, heavy ? 0.18 : 0.12, heavy ? 480 : 820, 0.7);
  }

  boom() {
    if (!this.gate('boom', 120)) return;
    this.noise(0.26, 0.5, 380, 0.7, 'lowpass');
    this.tone(130, 42, 0.24, 'sine', 0.85);
    this.noise(0.075, 0.32, 2200, 0.6, 'highpass', 0.012);
  }

  hit(critical) {
    if (!this.gate('hit', 55)) return;
    this.tone(critical ? 150 : 190, 58, 0.12, 'sine', critical ? 0.75 : 0.5);
    this.noise(0.055, critical ? 0.35 : 0.22, critical ? 1400 : 900, 0.9);
    if (critical) this.tone(1300, 1900, 0.09, 'triangle', 0.14);
  }

  death() {
    if (!this.gate('death', 110)) return;
    this.tone(300, 110, 0.34, 'triangle', 0.32);
    this.noise(0.16, 0.12, 320, 0.7, 'lowpass');
  }

  spawn() {
    if (!this.gate('spawn', 160)) return;
    this.tone(520, 660, 0.11, 'sine', 0.22);
    this.tone(780, 980, 0.13, 'sine', 0.16, 0.08);
  }
}

// ------------------------------------------------------------------- main

function boot() {
  const canvas = document.getElementById('scene');
  const labelsEl = document.getElementById('labels');
  const fxLayer = document.getElementById('fx-layer');
  const killFeedEl = document.getElementById('killfeed');
  const rosterEl = document.getElementById('roster');
  const bannerEl = document.getElementById('banner');
  const hud = {
    time: document.getElementById('hud-time'),
    labelVillage: document.getElementById('hud-label-village'),
    labelRaiders: document.getElementById('hud-label-raiders'),
    village: document.getElementById('hud-village'),
    raiders: document.getElementById('hud-raiders'),
    status: document.getElementById('hud-status'),
    fallen: document.getElementById('hud-fallen')
  };
  const rosterTitle = document.getElementById('roster-title');
  const rosterSub = document.getElementById('roster-sub');
  const sparPanel = document.getElementById('spar-panel');
  const showcasePanel = document.getElementById('showcase-panel');
  const dummyPanel = document.getElementById('dummy-panel');
  const matrixPanel = document.getElementById('matrix-panel');
  const cupPanel = document.getElementById('cup-panel');
  const helpPanel = document.getElementById('help-panel');
  const controlsEl = document.querySelector('.controls');
  const btn = {
    pause: document.getElementById('btn-pause'),
    speed: document.getElementById('btn-speed'),
    reset: document.getElementById('btn-reset'),
    labels: document.getElementById('btn-labels'),
    vision: document.getElementById('btn-vision'),
    armory: document.getElementById('btn-armory'),
    spar: document.getElementById('btn-spar'),
    showcase: document.getElementById('btn-showcase'),
    dummy: document.getElementById('btn-dummy'),
    matrix: document.getElementById('btn-matrix'),
    cup: document.getElementById('btn-cup'),
    help: document.getElementById('btn-help'),
    sound: document.getElementById('btn-sound')
  };

  // ---------------------------------------------------------------- renderer
  const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, powerPreference: 'high-performance' });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = THREE.PCFShadowMap;
  renderer.toneMapping = THREE.ACESFilmicToneMapping;
  renderer.toneMappingExposure = 1.08;

  const scene = new THREE.Scene();
  const env = buildEnvironment(scene);

  // Lighting: cool sky fill, warm key with soft shadows, teal rim from behind.
  const hemi = new THREE.HemisphereLight('#cfe9ff', '#3d2e22', 1.1);
  scene.add(hemi);

  const sun = new THREE.DirectionalLight('#ffe7c2', 2.55);
  sun.position.set(9, 17, 8);
  sun.castShadow = true;
  sun.shadow.mapSize.set(2048, 2048);
  sun.shadow.camera.left = -17;
  sun.shadow.camera.right = 17;
  sun.shadow.camera.top = 14;
  sun.shadow.camera.bottom = -12;
  sun.shadow.camera.near = 2;
  sun.shadow.camera.far = 48;
  sun.shadow.bias = -0.0005;
  sun.shadow.normalBias = 0.035;
  sun.shadow.radius = 3;
  scene.add(sun);
  scene.add(sun.target);

  const rim = new THREE.DirectionalLight('#7fc4d8', 0.55);
  rim.position.set(-11, 8, -10);
  scene.add(rim);

  // A gentle warm glow over the village center so faces stay readable.
  const villageFill = new THREE.PointLight('#ffd09a', 5.5, 14, 2);
  villageFill.position.set(-4.2, 3.4, 2.4);
  scene.add(villageFill);

  // ------------------------------------------------------------------ camera
  const camera = new THREE.PerspectiveCamera(36, 1, 0.5, 140);
  camera.position.set(0.8, 18.8, 23.2);

  const controls = new OrbitControls(camera, renderer.domElement);
  controls.target.set(0, 0.45, -0.4);
  controls.enableDamping = true;
  controls.dampingFactor = 0.075;
  controls.minDistance = 7;
  controls.maxDistance = 46;
  controls.minPolarAngle = 0.22;
  controls.maxPolarAngle = Math.PI * 0.455;
  controls.rotateSpeed = 0.62;
  controls.zoomSpeed = 0.8;
  controls.panSpeed = 0.7;
  controls.screenSpacePanning = false;
  controls.update();

  // On narrow screens the camera backs away along its view line so the whole
  // island still fits. Once the user orbits or zooms, their view is kept.
  let autoFit = true;
  const fitBase = new THREE.Vector3(0.8, 18.35, 23.6);

  // Panels sit above the controls bar; measure the bar so a wrapped or
  // scrolled bar on a narrow window never sits under a panel.
  function syncControlsHeight() {
    if (!controlsEl) return;
    const h = Math.round(controlsEl.getBoundingClientRect().height);
    if (h > 0) document.documentElement.style.setProperty('--controls-h', `${h}px`);
  }

  function resize() {
    syncControlsHeight();
    const w = canvas.clientWidth || window.innerWidth;
    const h = canvas.clientHeight || window.innerHeight;
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
    renderer.setSize(w, h, false);
    const aspect = w / Math.max(1, h);
    camera.fov = 36;
    camera.aspect = aspect;
    if (autoFit) {
      const fit = clamp(1.6 / aspect, 1, 2.15);
      camera.position.copy(controls.target).addScaledVector(fitBase, fit);
      controls.maxDistance = Math.max(46, fitBase.length() * fit * 1.06);
    }
    camera.updateProjectionMatrix();
    controls.update();
  }
  window.addEventListener('resize', resize);
  if (typeof ResizeObserver !== 'undefined' && controlsEl) {
    new ResizeObserver(syncControlsHeight).observe(controlsEl);
  }
  controls.addEventListener('start', () => { autoFit = false; });
  resize();

  // -------------------------------------------------------------------- state
  const sfx = new Sfx();
  let lastFrameTime = performance.now();
  let scenario = null;
  let people = []; // { entity, rig, name, faction, isHero, spec, height, labelEl, nameEl, barEl, barFillEl, cone }
  const personByEntity = new Map();
  let simAccumulator = 0;
  let speedIndex = 0;
  let paused = false;
  let showLabels = true;
  let showVision = false;
  let hudTimer = 0;
  let envTime = 0;
  let heroPrev = { x: 0, z: 0 };
  let heroHitTimer = 0;
  const keys = new Set();

  // Armory test bench: ten little people, one per weapon type, who cycle
  // through their moves in an open part of the meadow.
  let armoryMode = false;
  let armoryBuilt = false;
  let armory = [];
  let armoryElapsed = 0;
  let armoryPlays = 0;
  const ARMORY_VIEW_OFFSET = new THREE.Vector3(0, 9.0, 14.6);
  const ARMORY_VIEW_TARGET = new THREE.Vector3(1.0, 0.95, 4.0);
  // Resting pose for testers on the bench (no walking, no guard, not stunned).
  const BENCH_MOTION = { speed: 0, runSpeed: 4.5, dead: false, guard: false, stunned: false };
  // Two staggered rows in the open south meadow, clear of the pond, fire,
  // cottages and the raider tent at the south-east corner.
  const ARMORY_LAYOUT = {
    sword: [-3.6, 5.0], knuckles: [-1.6, 5.0], bottle: [0.4, 5.0], hatchet: [2.4, 5.0], throwAxe: [4.4, 5.0],
    greatsword: [-2.6, 3.0], maul: [-0.6, 3.0], flail: [1.4, 3.0], shotgun: [3.4, 3.0], broadAxe: [5.4, 3.0]
  };
  // Sparring: two chosen testers fight as real AI agents in the ring.
  let sparPick = [];
  let sparPicking = false;
  let sparFight = null;
  // Series mode: first weapon to SERIES_WINS round wins. Off = single rounds.
  let sparSeriesDefault = false;
  let lastSparPair = null;
  // Help card and the weapon cup (knockout bracket).
  let helpOpen = false;
  let cupOpen = false;
  let cupResult = null;
  let cupLoading = false;
  let cupToken = 0;
  let sparRing = null;
  const SPAR_VIEW_OFFSET = new THREE.Vector3(0, 7.0, 11.0);
  // Aim a little left of the ring centre and to the front so both fighters sit
  // clear of the roster and the spar panel on narrow screens.
  const SPAR_VIEW_TARGET = new THREE.Vector3(SPAR_CENTER.x - 0.7, 0.9, SPAR_CENTER.z + 0.8);
  // Showcase: one tester posed up close so the weapon model is easy to see.
  let showcase = null;
  let showcaseLast = null;
  const SHOWCASE_SPOT = { x: 0.8, z: 6.2, yaw: -0.2 };
  // Straw dummy: one tester attacks a still dummy in the south meadow with
  // real combat rules. Stats are kept per weapon for the whole session.
  let dummyFight = null;
  let dummyLast = null;
  let dummyRig = null;
  let dummyLabelEl = null;
  let dummyStateEl = null;
  const dummyRecords = new Map();
  const DUMMY_DIR = (() => {
    const len = Math.hypot(0.9, 0.44);
    return { x: 0.9 / len, z: -0.44 / len };
  })();
  const DUMMY_CENTER = { x: -0.4, z: 6.0 };
  const DUMMY_VIEW_OFFSET = new THREE.Vector3(1.2, 0.95, 4.5);
  // Fight-all matrix: all 45 weapon pairs run headlessly and shown in a grid.
  let matrixOpen = false;
  let matrixResult = null;
  let matrixLoading = false;
  let matrixToken = 0;
  let matrixRuns = MATRIX_RUNS;
  const MATRIX_RUN_CHOICES = [20, 50, 100];
  // Saved settings (speed, view toggles, runs, last picks) and deep links.
  const SETTINGS_KEY = 'verdant.settings.v1';
  // Saved matrix and cup results carry this fingerprint, so any weapon or rule
  // change makes old results stale and they are recomputed with fresh numbers.
  const TUNING_FINGERPRINT = (() => {
    const text = JSON.stringify({ w: SPAR_WEAPONS, s: SERIES_WINS, m: [MATRIX_RUNS, MATRIX_MAX_SECONDS], c: [CUP_MATCH_WINS, CUP_MAX_FIGHTS] });
    let hash = 5381;
    for (let i = 0; i < text.length; i++) hash = ((hash * 33) ^ text.charCodeAt(i)) >>> 0;
    return hash.toString(36);
  })();
  let soundPending = false;
  let booted = false;

  function loadSettings() {
    try {
      const raw = window.localStorage.getItem(SETTINGS_KEY);
      const data = raw ? JSON.parse(raw) : null;
      return data && typeof data === 'object' ? data : {};
    } catch {
      return {};
    }
  }

  let settings = loadSettings();

  function saveSettings(patch) {
    settings = { ...settings, ...patch };
    try {
      window.localStorage.setItem(SETTINGS_KEY, JSON.stringify(settings));
    } catch {
      // Storage can be off or full; the demo keeps working without it.
    }
  }

  // ... FX roots and pools
  const fxRoot = new THREE.Group();
  fxRoot.name = 'Effects';
  scene.add(fxRoot);

  const glowTex = env.blobTexture;
  const sparkMats = {
    warm: new THREE.SpriteMaterial({ map: glowTex, color: '#ffd27a', transparent: true, opacity: 0.95, depthWrite: false, blending: THREE.AdditiveBlending }),
    hot: new THREE.SpriteMaterial({ map: glowTex, color: '#ff9a62', transparent: true, opacity: 0.95, depthWrite: false, blending: THREE.AdditiveBlending }),
    crit: new THREE.SpriteMaterial({ map: glowTex, color: '#fff3b8', transparent: true, opacity: 1, depthWrite: false, blending: THREE.AdditiveBlending }),
    teal: new THREE.SpriteMaterial({ map: glowTex, color: '#7af0d1', transparent: true, opacity: 0.9, depthWrite: false, blending: THREE.AdditiveBlending })
  };
  const arrowGeometry = new THREE.CylinderGeometry(0.018, 0.024, 0.6, 5);
  arrowGeometry.rotateX(Math.PI / 2);
  const arrowMaterials = {
    village: new THREE.MeshBasicMaterial({ color: '#ffe9b8' }),
    raiders: new THREE.MeshBasicMaterial({ color: '#ffb27a' })
  };
  const ringGeometry = new THREE.RingGeometry(0.93, 1.0, 40);
  ringGeometry.rotateX(-Math.PI / 2);
  const slashGeometry = new THREE.RingGeometry(0.36, 0.56, 18, 1, 0.25, 2.1);
  const ARROW_ARCS = { draw: 0.16, snap: 0.05, high: 0.4 };
  // Each melee move gets its own impact crescent so hits read differently.
  const SLASH_STYLES = {
    thrust: { color: '#ffe2ad', sx: 1.35, sy: 0.45, tilt: 0.35, spin: 0.5, grow: 0.6 },
    jab: { color: '#ffe2ad', sx: 1.2, sy: 0.5, tilt: 0.3, spin: 0.5, grow: 0.6 },
    hook: { color: '#ffd08f', sx: 1.0, sy: 0.8, tilt: 1.0, spin: 0.8, grow: 0.7 },
    overhead: { color: '#ffd38f', sx: 0.85, sy: 1.15, tilt: 1.55, spin: 0.7, grow: 0.9 },
    smash: { color: '#ffbf7a', sx: 1.15, sy: 1.25, tilt: 1.55, spin: 0.9, grow: 1.05 },
    chop: { color: '#ffbf7a', sx: 1.05, sy: 1.2, tilt: 1.2, spin: 0.9, grow: 1.0 },
    sweep: { color: '#ffe0a4', sx: 1.35, sy: 0.85, tilt: 0.1, spin: 1.7, grow: 1.1 },
    swing: { color: '#ffc98c', sx: 1.35, sy: 0.9, tilt: 0.15, spin: 1.8, grow: 1.1 },
    cleave: { color: '#ffc98c', sx: 1.5, sy: 0.95, tilt: 0.1, spin: 2.0, grow: 1.2 },
    cast: { color: '#ffe27a', sx: 0.95, sy: 1.0, tilt: 0.6, spin: 0.9, grow: 1.05 },
    bash: { color: '#8ff0d1', sx: 0.8, sy: 0.95, tilt: 0.3, spin: 0.6, grow: 0.95 },
    swat: { color: '#ffdca0', sx: 1.1, sy: 0.85, tilt: 0.8, spin: 1.3, grow: 0.9 }
  };

  let particles = [];
  let projectiles = [];
  let slashes = [];
  let noiseRings = [];

  // Click-to-move marker.
  const moveMarker = new THREE.Group();
  const markerMat = new THREE.MeshBasicMaterial({ color: '#9ff5df', transparent: true, opacity: 0, depthWrite: false, blending: THREE.AdditiveBlending, side: THREE.DoubleSide });
  const markerRing = new THREE.Mesh(new THREE.RingGeometry(0.3, 0.37, 28), markerMat);
  markerRing.rotation.x = -Math.PI / 2;
  const markerDot = new THREE.Mesh(new THREE.CircleGeometry(0.08, 18), markerMat);
  markerDot.rotation.x = -Math.PI / 2;
  moveMarker.add(markerRing, markerDot);
  moveMarker.position.y = 0.07;
  moveMarker.visible = false;
  scene.add(moveMarker);
  let markerLife = 0;

  const groundPlane = new THREE.Plane(new THREE.Vector3(0, 1, 0), 0);
  const raycaster = new THREE.Raycaster();
  const ndc = new THREE.Vector2();
  const scratchVec = new THREE.Vector3();
  const scratchVec2 = new THREE.Vector3();

  function factionColor(faction) {
    return FACTION_COLOR[faction] ?? '#d8d2c0';
  }

  // ------------------------------------------------------------------ people
  function clearPeople() {
    for (const person of people) {
      person.rig.dispose();
      person.labelEl.remove();
      if (person.cone) {
        person.cone.geometry.dispose();
        person.cone.material.dispose();
        person.cone.removeFromParent();
      }
    }
    people = [];
    personByEntity.clear();
  }

  function addPerson(entity, isHero) {
    const name = entity.name ?? 'Folk';
    const faction = entity.faction ?? 'village';
    const spec = { ...getPersonSpec(name, faction), name };
    const rig = new TinyPersonRig(spec);
    scene.add(rig.root);
    rig.setPosition(entity.position.x, 0, entity.position.z);
    rig.setYaw(entity.yaw ?? 0);

    const labelEl = document.createElement('div');
    labelEl.className = `tag ${isHero ? 'tag-hero' : ''} faction-${faction}`;
    const nameEl = document.createElement('span');
    nameEl.className = 'tag-name';
    nameEl.textContent = name;
    if (isHero) {
      const you = document.createElement('span');
      you.className = 'tag-you';
      you.textContent = 'you';
      nameEl.appendChild(you);
    }
    const barEl = document.createElement('span');
    barEl.className = 'tag-bar';
    const barFillEl = document.createElement('i');
    barFillEl.style.background = isHero ? '#ffe08a' : factionColor(faction);
    barEl.appendChild(barFillEl);
    labelEl.append(nameEl, barEl);
    labelsEl.appendChild(labelEl);

    // Vision cone for AI people (not the hero).
    let cone = null;
    if (!isHero && entity.senses?.config) {
      const senses = entity.senses.config;
      const half = THREE.MathUtils.degToRad(senses.visionAngleDegrees ?? 120) / 2;
      const geo = new THREE.CircleGeometry(senses.visionRange ?? 16, 36, Math.PI / 2 - half, half * 2);
      geo.rotateX(Math.PI / 2);
      const mat = new THREE.MeshBasicMaterial({
        color: factionColor(faction), transparent: true, opacity: 0.085,
        depthWrite: false, side: THREE.DoubleSide, blending: THREE.AdditiveBlending
      });
      cone = new THREE.Mesh(geo, mat);
      cone.renderOrder = 1;
      cone.visible = false;
      scene.add(cone);
    }

    const person = {
      entity, rig, name, faction, isHero, spec,
      height: spec.height ?? 1,
      labelEl, nameEl, barEl, barFillEl, cone,
      topY: 1.54 * (spec.height ?? 1) + 0.16,
      wasAlive: true,
      wasReleased: false
    };
    people.push(person);
    personByEntity.set(entity, person);
    return person;
  }

  function buildPeople() {
    clearPeople();
    addPerson(scenario.hero, true);
    for (const agent of scenario.world.agents) addPerson(agent, false);
    heroPrev = { x: scenario.hero.position.x, z: scenario.hero.position.z };
  }

  // -------------------------------------------------------------------- FX
  function clearFx() {
    for (const p of particles) p.sprite.removeFromParent();
    particles = [];
    for (const p of projectiles) p.mesh.removeFromParent();
    projectiles = [];
    for (const s of slashes) {
      s.mesh.removeFromParent();
      s.mesh.geometry.dispose();
      s.material.dispose();
    }
    slashes = [];
    for (const r of noiseRings) {
      r.mesh.removeFromParent();
      r.material.dispose();
    }
    noiseRings = [];
    fxLayer.replaceChildren();
    killFeedEl.replaceChildren();
    moveMarker.visible = false;
    markerLife = 0;
    bannerEl.classList.remove('show');
  }

  function spawnBurst(x, y, z, colorKey = 'warm', count = 7, power = 1) {
    const mat = sparkMats[colorKey] ?? sparkMats.warm;
    for (let i = 0; i < count; i++) {
      const sprite = new THREE.Sprite(mat);
      const angle = Math.random() * TAU;
      const up = 0.6 + Math.random() * 1.9;
      const spread = (0.8 + Math.random() * 1.6) * power;
      sprite.position.set(x + (Math.random() - 0.5) * 0.12, y + (Math.random() - 0.5) * 0.12, z + (Math.random() - 0.5) * 0.12);
      const base = (i === 0 ? 0.5 : 0.16 + Math.random() * 0.15) * power;
      sprite.scale.setScalar(base);
      fxRoot.add(sprite);
      particles.push({
        sprite,
        vx: Math.cos(angle) * spread,
        vy: up * power,
        vz: Math.sin(angle) * spread,
        life: i === 0 ? 0.16 : 0.3 + Math.random() * 0.28,
        maxLife: i === 0 ? 0.16 : 0.58,
        base,
        gravity: i === 0 ? 0 : 5.5
      });
    }
    if (particles.length > 320) {
      const extra = particles.splice(0, particles.length - 320);
      for (const p of extra) p.sprite.removeFromParent();
    }
  }

  function spawnArrow(event, variant = 'draw') {
    const from = new THREE.Vector3(event.origin.x, event.origin.y, event.origin.z);
    const to = new THREE.Vector3(event.targetPosition.x, event.targetPosition.y, event.targetPosition.z);
    const mesh = new THREE.Mesh(arrowGeometry, arrowMaterials[event.agent?.faction] ?? arrowMaterials.village);
    mesh.position.copy(from);
    const dir = scratchVec.copy(to).sub(from).normalize();
    mesh.quaternion.setFromUnitVectors(scratchVec2.set(0, 0, 1), dir);
    fxRoot.add(mesh);
    projectiles.push({
      mesh, from, to, t: 0,
      dur: clamp(event.windup ?? 0.25, 0.12, 0.5),
      arc: ARROW_ARCS[variant] ?? 0.16
    });
  }

  // Muzzle flash at the end of the twin barrels. Shared by every armed rig.
  function gunMuzzleFx(rig, variant, ringReach = 1.7) {
    rig.root.updateWorldMatrix(true, true);
    const muzzle = rig.weapon.localToWorld(new THREE.Vector3(0, 0.028, 0.9));
    const big = variant === 'double';
    spawnBurst(muzzle.x, muzzle.y, muzzle.z, 'crit', big ? 15 : 11, big ? 1.5 : 1.25);
    spawnBurst(muzzle.x, muzzle.y, muzzle.z, 'hot', big ? 6 : 4, big ? 1.2 : 0.95);
    spawnNoiseRing({ x: muzzle.x, z: muzzle.z }, ringReach, '#ffcf8a');
    sfx.boom();
  }

  // A thrown axe leaves the hand and tumbles toward `to` (or a moving target).
  function throwAxeProjectileFx(rig, to, variant, { yaw, dur, arc, hold, follow = null, owner = null }) {
    rig.root.updateWorldMatrix(true, true);
    const from = new THREE.Vector3();
    rig.weapon.getWorldPosition(from);
    const dest = new THREE.Vector3(to.x, to.y, to.z);
    const mesh = rig.weapon.clone(true);
    mesh.position.copy(from);
    mesh.quaternion.setFromEuler(new THREE.Euler(0.15, yaw, 0));
    fxRoot.add(mesh);
    projectiles.push({ mesh, from, to: dest, t: 0, dur, arc, spin: true, hold, follow, owner });
    sfx.swing(variant === 'hurlOver' ? 'hurlOver' : 'swing');
  }

  // Release numbers shared by the sparring ring and the straw dummy.
  const DUEL_RELEASE = { ringReach: 1.6, arc: 0.3 };

  /**
   * Release moment for a gun or a throwing axe: the shotgun flashes and booms
   * at the muzzle, or the axe leaves the hand toward the target (`target`
   * entity, tracked while it flies) or straight ahead when there is no target.
   * Callers pass the hit's travel time as `dur`, so a live axe lands on the
   * same frame as its hit. `owner` is the attacker entity, so a missed throw
   * can be found in attackMiss. Returns true when it played.
   */
  function releaseWeaponFx(rig, attack, opts = {}) {
    const variant = attack.variant;
    if (rig.gun) {
      gunMuzzleFx(rig, variant, opts.ringReach ?? 1.7);
      return true;
    }
    if (!rig.thrower) return false;
    const yaw = opts.yaw ?? rig.targetYaw;
    const spot = rig.root.position;
    const distance = opts.fallbackDistance ?? 4;
    const target = opts.target ?? null;
    const targetY = opts.targetY ?? 0.75;
    // A live target is re-read every frame, so the axe follows it while flying.
    const follow = target ? () => ({ x: target.position.x, y: targetY, z: target.position.z }) : null;
    const to = follow ? follow() : {
      x: spot.x + Math.sin(yaw) * distance,
      y: opts.fallbackY ?? 0.75,
      z: spot.z + Math.cos(yaw) * distance
    };
    throwAxeProjectileFx(rig, to, variant, {
      yaw,
      dur: opts.dur ?? (attack.travelTime || 0.3),
      arc: opts.arc ?? 0.5,
      hold: opts.hold ?? 0.04,
      follow,
      owner: opts.owner ?? null
    });
    return true;
  }

  /** The live target an agent is fighting, or null. */
  function liveTarget(agent) {
    return agent.target && agent.target.stats?.isAlive ? agent.target : null;
  }

  /**
   * A thrown axe whose attack missed drops to the grass beside the target
   * instead of landing on it. Call from attackMiss with the attacker entity.
   */
  function dropMissedAxe(owner) {
    for (let i = projectiles.length - 1; i >= 0; i--) {
      const p = projectiles[i];
      if (p.owner !== owner || p.dropped) continue;
      p.dropped = true;
      p.follow = null;
      const pos = p.mesh.position;
      const dx = p.to.x - p.from.x;
      const dz = p.to.z - p.from.z;
      const len = Math.hypot(dx, dz) || 1;
      // Keep the tumble, but let it fall a little past the target and to one side.
      p.from.copy(pos);
      p.to.set(pos.x + (dx / len) * 0.35 + (dz / len) * 0.3, 0.06, pos.z + (dz / len) * 0.35 - (dx / len) * 0.3);
      p.t = 0;
      p.dur = 0.2;
      p.arc = 0;
      p.hold = 0.45;
      return;
    }
  }

  function spawnSlash(event, variant = null) {
    const style = SLASH_STYLES[variant] ?? { color: '#ffdca0', sx: 1, sy: 1, tilt: 0.8, spin: 1.2, grow: 1 };
    const mat = new THREE.MeshBasicMaterial({ color: style.color, transparent: true, opacity: 0.9, depthWrite: false, side: THREE.DoubleSide, blending: THREE.AdditiveBlending });
    const mesh = new THREE.Mesh(slashGeometry.clone(), mat);
    mesh.position.set(event.targetPosition.x, event.targetPosition.y + 0.05, event.targetPosition.z + 0.14);
    mesh.rotation.z = -style.tilt + (Math.random() - 0.5) * style.spin;
    mesh.scale.set(style.sx, style.sy, 1);
    fxRoot.add(mesh);
    slashes.push({ mesh, material: mat, life: 0.2, maxLife: 0.2, sx: style.sx, sy: style.sy, grow: style.grow });
  }

  function spawnNoiseRing(position, loudness, color = '#ffd58a') {
    const mat = new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 0.3, depthWrite: false, side: THREE.DoubleSide, blending: THREE.AdditiveBlending });
    const mesh = new THREE.Mesh(ringGeometry, mat);
    const reach = clamp(0.8 + (loudness ?? 1) * 1.15, 1, 2.4);
    mesh.position.set(position.x, 0.07, position.z);
    mesh.scale.setScalar(0.3);
    mesh.renderOrder = 2;
    fxRoot.add(mesh);
    noiseRings.push({ mesh, material: mat, life: 0.46, maxLife: 0.46, reach });
  }

  function addFloatText(x, y, z, text, className = '') {
    const el = document.createElement('span');
    el.className = `dmg ${className}`.trim();
    el.textContent = text;
    scratchVec.set(x, y, z).project(camera);
    if (scratchVec.z > 1) return;
    const w = canvas.clientWidth;
    const h = canvas.clientHeight;
    el.style.left = `${(scratchVec.x * 0.5 + 0.5) * w + (Math.random() - 0.5) * 26}px`;
    el.style.top = `${(-scratchVec.y * 0.5 + 0.5) * h}px`;
    fxLayer.appendChild(el);
    while (fxLayer.childElementCount > 26) fxLayer.firstElementChild.remove();
    window.setTimeout(() => el.remove(), 950);
  }

  function addDamageNumber(x, y, z, amount, { critical = false, hero = false, heal = false } = {}) {
    const classes = [];
    if (critical) classes.push('crit');
    if (hero) classes.push('hero');
    if (heal) classes.push('heal');
    addFloatText(x, y, z, heal ? `+${amount}` : `${critical ? '✦ ' : ''}${amount}`, classes.join(' '));
  }

  function addFeed(parts) {
    const item = document.createElement('div');
    item.className = 'feed-item';
    item.append(...parts);
    killFeedEl.prepend(item);
    while (killFeedEl.childElementCount > 5) killFeedEl.lastElementChild.remove();
    window.setTimeout(() => item.remove(), 5600);
  }

  function feedName(name, faction, isHero = false) {
    const span = document.createElement('b');
    span.className = `feed-name faction-${faction}${isHero ? ' hero' : ''}`;
    span.textContent = name;
    return span;
  }

  // ---------------------------------------------------------------- events
  function bindWorldEvents() {
    const world = scenario.world;

    world.on('attackStarted', (event) => {
      const person = personByEntity.get(event.agent);
      const rig = person?.rig;
      const variant = rig ? rig.playAttack(event.mode, event.windup ?? 0.25) : null;
      if (!rig || !person) return;
      // The core owns the flight time; FX read it from the attack.
      if (rig.attack) rig.attack.travelTime = event.travelTime ?? 0;
      if (event.mode === 'ranged') {
        if (rig.gun || rig.thrower) {
          // Shotgun blast and thrown axe play at release (releaseWeaponFx).
          return;
        }
        spawnArrow(event, variant);
        sfx.bow(variant);
      } else {
        sfx.swing(variant);
      }
    });

    world.on('attackHit', (event) => {
      const targetPerson = personByEntity.get(event.target);
      if (targetPerson) targetPerson.rig.playHit(event.critical ? 1.3 : 0.85);
      const pos = event.targetPosition;
      const heroHit = !!event.target?.isHero;
      if (heroHit) heroHitTimer = 2.0;
      const variant = personByEntity.get(event.agent)?.rig.attack?.variant ?? null;
      const shieldBash = variant === 'bash';
      const colorKey = event.critical ? 'crit' : (shieldBash ? 'teal' : (event.mode === 'ranged' ? 'warm' : 'hot'));
      spawnBurst(pos.x, pos.y, pos.z, colorKey, event.critical ? 10 : (shieldBash ? 9 : 6), event.critical ? 1.2 : (shieldBash ? 1.1 : 1));
      if (event.mode === 'melee') spawnSlash(event, variant);
      if (pos) addDamageNumber(pos.x, pos.y + 0.35, pos.z, Math.round(event.amount), { critical: event.critical, hero: heroHit });
      sfx.hit(event.critical);
    });

    world.on('stunned', (event) => {
      const agent = event.agent;
      if (!agent?.position) return;
      const person = personByEntity.get(agent);
      const y = person ? person.topY - 0.05 : 1.75;
      addFloatText(agent.position.x, y, agent.position.z, 'Stunned', 'stun');
    });

    world.on('attackMiss', (event) => {
      dropMissedAxe(event.agent);
      if (event.mode === 'ranged' && event.targetPosition) {
        spawnBurst(event.targetPosition.x, event.targetPosition.y - 0.25, event.targetPosition.z, 'teal', 3, 0.55);
      }
    });

    world.on('noise', (noise) => {
      if (!noise?.position) return;
      // Only loud sounds (bow shots and shouts) ripple across the meadow.
      if ((noise.loudness ?? 1) < 0.85) return;
      spawnNoiseRing(noise.position, noise.loudness);
    });

    world.on('died', (event) => {
      const victim = event.agent;
      if (!victim) return;
      const victimName = victim.name ?? 'Someone';
      const victimFaction = victim.faction ?? 'village';
      const source = event.source;
      const parts = [feedName(victimName, victimFaction, !!victim.isHero)];
      const fell = document.createElement('span');
      if (source && source.name && source !== victim) {
        fell.textContent = ` fell to `;
        parts.push(fell, feedName(source.name, source.faction ?? 'raiders', !!source.isHero));
      } else {
        fell.textContent = source && source !== victim ? ' was struck down' : ' fell';
        parts.push(fell);
      }
      addFeed(parts);
      sfx.death();
    });

    world.on('heroDied', () => {
      bannerEl.classList.add('show');
    });

    world.on('respawned', (event) => {
      const agent = event.agent;
      if (!agent) return;
      const parts = [feedName(agent.name ?? 'Folk', agent.faction ?? 'village'), textSpan(' is back on their feet')];
      addFeed(parts);
      sfx.spawn();
    });

    world.on('heroRespawned', () => {
      bannerEl.classList.remove('show');
      addFeed([feedName('Wren', 'village', true), textSpan(' is back')]);
      sfx.spawn();
      heroPrev = { x: scenario.hero.position.x, z: scenario.hero.position.z };
    });
  }

  function textSpan(text) {
    const s = document.createElement('span');
    s.textContent = text;
    return s;
  }

  // -------------------------------------------------------- village orders
  function findAgent(id) {
    if (!scenario) return null;
    return scenario.world.agents.find((agent) => String(agent.id) === String(id)) ?? null;
  }

  /** Flip one village person between fighting on their own and holding post. */
  function setVillageAuto(agent, on) {
    if (!agent) return;
    agent.setAutoBattle(on);
    updateRoster();
    updateHud();
  }

  function nearestRaider(agent) {
    let best = null;
    let bestDist = Infinity;
    for (const other of scenario.world.agents) {
      if (!other.isAlive || other === agent) continue;
      if (!scenario.world.factions.areHostile(agent.faction, other.faction)) continue;
      const d = Math.hypot(other.position.x - agent.position.x, other.position.z - agent.position.z);
      if (d < bestDist) {
        bestDist = d;
        best = other;
      }
    }
    return best;
  }

  /** Tell one village person to fight the nearest living raider. */
  function orderVillageAttack(agent) {
    if (!agent || !agent.isAlive || agent.autoBattle) return false;
    const target = nearestRaider(agent);
    if (!target) return false;
    const ok = agent.orderAttack(target);
    if (ok) {
      addFeed([feedName(agent.name, agent.faction, false), textSpan(` is ordered to fight ${target.name}`)]);
      updateRoster();
      updateHud();
    }
    return ok;
  }

  // ------------------------------------------------------------ armory bench
  function ensureArmory() {
    if (armoryBuilt) return;
    armoryBuilt = true;
    ARMORY_ROSTER.forEach((spec, i) => {
      const rig = new TinyPersonRig({ ...spec });
      const [x, z] = ARMORY_LAYOUT[spec.weapon] ?? [0.2 + i * 2, 4.0];
      rig.setPosition(x, 0, z);
      rig.setYaw(0.05 * ((i % 3) - 1));
      rig.root.rotation.y = rig.targetYaw;
      rig.root.visible = false;
      scene.add(rig.root);

      const labelEl = document.createElement('div');
      labelEl.className = 'tag tag-armory';
      const nameEl = document.createElement('span');
      nameEl.className = 'tag-name';
      nameEl.textContent = spec.label;
      const moveEl = document.createElement('span');
      moveEl.className = 'tag-move';
      moveEl.textContent = 'ready';
      labelEl.append(nameEl, moveEl);
      labelEl.style.display = 'none';
      labelsEl.appendChild(labelEl);

      armory.push({
        spec, rig, labelEl, moveEl,
        base: { x, z },
        baseYaw: rig.targetYaw,
        nextAt: 0.7 + i * 0.3,
        move: null,
        auto: true,
        wasReleased: false
      });
    });
    // Bring back the last weapons tested on the dummy and in the showcase.
    const picks = settings.lastPick ?? {};
    dummyLast = armory.find((tester) => tester.spec.weapon === picks.dummy) ?? null;
    showcaseLast = armory.find((tester) => tester.spec.weapon === picks.showcase) ?? null;
  }

  /** Point the orbit camera at a target from a fixed offset, fitted to the window. */
  function orbitView(target, offset, { width = 1.6, maxFit = 1.8, maxFactor = 1.12 } = {}) {
    autoFit = false;
    const aspect = (canvas.clientWidth || 1) / Math.max(1, canvas.clientHeight || 1);
    const fit = clamp(width / aspect, 1, maxFit);
    controls.minDistance = 7;
    controls.target.copy(target);
    camera.position.copy(controls.target).addScaledVector(offset, fit);
    controls.maxDistance = Math.max(46, offset.length() * fit * maxFactor);
    camera.updateProjectionMatrix();
    controls.update();
  }

  function frameArmory() {
    orbitView(ARMORY_VIEW_TARGET, ARMORY_VIEW_OFFSET);
  }

  function setArmory(on) {
    if (armoryMode === on) return;
    armoryMode = on;
    saveSettings({ armory: on });
    document.body.classList.toggle('armory-on', on);
    btn.armory.classList.toggle('active', on);
    btn.armory.setAttribute('aria-pressed', String(on));
    clearFx();
    moveMarker.visible = false;

    if (on) {
      ensureArmory();
      sparPick = [];
      sparPicking = false;
      showcase = null;
      for (const person of people) {
        person.rig.root.visible = false;
        person.labelEl.style.display = 'none';
        if (person.cone) person.cone.visible = false;
      }
      armoryElapsed = 0;
      armoryPlays = 0;
      armory.forEach((tester) => returnToBench(tester, { clearMove: true, delay: 0.7, stagger: 0.3 }));
      frameArmory();
      bannerEl.classList.remove('show');
    } else {
      closeMatrix();
      closeCup();
      helpOpen = false;
      updateHelpPanel();
      endShowcase();
      endSpar();
      endDummy();
      for (const tester of armory) {
        tester.labelEl.style.display = 'none';
        tester.rig.cancelAttack();
        tester.rig.root.visible = false;
      }
      for (const person of people) {
        person.rig.root.visible = true;
        if (person.cone) person.cone.visible = showVision && person.entity.isAlive;
      }
      controls.minDistance = 7;
      controls.target.set(0, 0.45, -0.4);
      autoFit = true;
      resize();
    }

    updatePauseButton();
    updateHud();
    updateRoster();
  }

  function setArmoryAuto(tester, on) {
    tester.auto = on;
    if (on) {
      if (!tester.rig.attack) tester.nextAt = armoryElapsed + 0.12;
    } else {
      tester.nextAt = Infinity;
      if (!tester.rig.attack) setReadyTag(tester);
    }
    updateRoster();
  }

  // Testers with a fast weapon wind up quicker on the solo bench.
  const FAST_ARMORY_WEAPONS = ['sword', 'hatchet', 'knuckles', 'bottle', 'throwAxe', 'flail'];

  /** Windup time for an Armory move; uses the next moveset move when none is given. */
  function armoryWindup(tester, variant = null) {
    const rig = tester.rig;
    if (rig.gun) {
      const move = variant ?? rig.moveset[rig.attackCount % rig.moveset.length];
      return move === 'double' ? 0.34 : 0.3;
    }
    return FAST_ARMORY_WEAPONS.includes(tester.spec.weapon) ? 0.28 : 0.42;
  }

  function triggerArmory(tester) {
    const rig = tester.rig;
    if (rig.attack) return;
    const mode = rig.gun ? 'ranged' : 'melee';
    const windup = armoryWindup(tester);
    const chosen = rig.playAttack(mode, windup);
    armoryPlays++;
    tester.move = chosen;
    tester.wasReleased = false;
    tester.moveEl.textContent = chosen;
    const duration = rig.attack?.duration ?? 0.8;
    tester.nextAt = armoryElapsed + duration + 0.45 + ((rig.attackCount * 37) % 23) / 100;
    updateRoster();
  }

  // Bench throws are cosmetic moves of their own: each hurl has its own
  // distance, arc and length.
  const ARMORY_HURLS = {
    hurlOver: { distance: 4.6, arc: 1.15, duration: 0.54 },
    hurlSide: { distance: 3.9, arc: 0.62, duration: 0.54 },
    hurlQuick: { distance: 3.3, arc: 0.62, duration: 0.4 }
  };

  function armoryReleaseFx(tester, attack) {
    const rig = tester.rig;
    const variant = attack.variant;
    if (rig.gun || rig.thrower) {
      const hurl = ARMORY_HURLS[variant] ?? ARMORY_HURLS.hurlQuick;
      releaseWeaponFx(rig, attack, {
        yaw: rig.targetYaw,
        ringReach: 1.7,
        fallbackDistance: hurl.distance,
        fallbackY: 0.07,
        arc: hurl.arc,
        dur: hurl.duration,
        hold: 0.35
      });
      return;
    }
    // Melee move: show the impact arc where the weapon lands in front.
    const reach = rig.twoHanded ? 1.35 : (tester.spec.weapon === 'knuckles' ? 0.55 : 1.0);
    const fx = tester.base.x + Math.sin(rig.targetYaw) * reach;
    const fz = tester.base.z + Math.cos(rig.targetYaw) * reach;
    spawnSlash({ targetPosition: { x: fx, y: 0.95, z: fz } }, variant);
    if (variant === 'chop' || variant === 'cleave' || variant === 'smash' || variant === 'overhead') {
      spawnBurst(fx, 0.95, fz, 'hot', 3, 0.6);
    }
    sfx.swing(variant);
  }

  /** Set a bottom-bar mode button's pressed state, label and tooltip. */
  function syncModeButton(button, on, text, title) {
    if (!button) return;
    button.classList.toggle('active', on);
    button.setAttribute('aria-pressed', String(on));
    button.textContent = text;
    button.title = title;
  }

  // --------------------------------------------------------- sparring ring
  function syncSparUi() {
    const picking = armoryMode && sparPicking && !sparFight;
    const fighting = armoryMode && !!sparFight;
    document.body.classList.toggle('spar-ui', picking || fighting);
    syncModeButton(
      btn.spar,
      picking || fighting,
      fighting ? '■ End spar' : (picking ? '✕ Cancel pick' : '⚔ Spar'),
      fighting
        ? 'End the spar and return to the bench'
        : picking
          ? 'Cancel picking sparring fighters'
          : 'Spar: pick two testers and let them fight with real combat rules'
    );
  }

  function ensureSparRing() {
    if (sparRing) return;
    const mat = new THREE.MeshBasicMaterial({ color: '#ffd37a', transparent: true, opacity: 0.6, side: THREE.DoubleSide, depthWrite: false });
    sparRing = new THREE.Mesh(new THREE.RingGeometry(SPAR_RING_RADIUS - 0.07, SPAR_RING_RADIUS, 64), mat);
    sparRing.rotation.x = -Math.PI / 2;
    sparRing.position.set(SPAR_CENTER.x, 0.068, SPAR_CENTER.z);
    sparRing.renderOrder = 1;
    sparRing.visible = false;
    scene.add(sparRing);
  }

  function frameSpar() {
    orbitView(SPAR_VIEW_TARGET, SPAR_VIEW_OFFSET, { width: 1.2, maxFit: 1.45, maxFactor: 1.15 });
  }

  function sparSideFaction(side) {
    return side === 0 ? 'village' : 'raiders';
  }

  function bindSparEvents(fight) {
    const world = fight.world;
    world.on('attackStarted', (event) => {
      const f = fight.fighters.find((x) => x.agent === event.agent);
      if (!f) return;
      const rig = f.tester.rig;
      const variant = rig.playAttack(event.mode, event.windup ?? 0.28);
      if (rig.attack) rig.attack.travelTime = event.travelTime ?? 0;
      f.lastVariant = variant;
      f.wasReleased = false;
      if (event.mode === 'melee' && !rig.thrower) sfx.swing(variant);
    });

    world.on('attackHit', (event) => {
      const attacker = fight.fighters.find((x) => x.agent === event.agent);
      const victim = fight.fighters.find((x) => x.agent === event.target);
      const rig = attacker?.tester.rig ?? null;
      const variant = attacker?.lastVariant ?? null;
      if (victim) victim.tester.rig.playHit(event.critical ? 1.3 : 0.85);
      const pos = event.targetPosition;
      if (pos) {
        const colorKey = event.critical ? 'crit' : (event.mode === 'ranged' ? 'warm' : 'hot');
        spawnBurst(pos.x, pos.y, pos.z, colorKey, event.critical ? 10 : 6, event.critical ? 1.2 : 1);
        if (event.mode === 'melee' && !rig?.thrower) spawnSlash(event, variant);
        addDamageNumber(pos.x, pos.y + 0.35, pos.z, Math.round(event.amount), { critical: event.critical, hero: false });
      }
      if (attacker) {
        attacker.hits += 1;
        attacker.dealt += Math.round(event.amount);
        if (event.critical) attacker.crits += 1;
      }
      sfx.hit(event.critical);
      updateSparPanel();
      updateRoster();
    });

    world.on('attackMiss', (event) => {
      dropMissedAxe(event.agent);
      if (event.targetPosition) {
        spawnBurst(event.targetPosition.x, event.targetPosition.y - 0.25, event.targetPosition.z, 'teal', 3, 0.55);
      }
    });

    world.on('stunned', (event) => {
      const f = fight.fighters.find((x) => x.agent === event.agent);
      if (!f) return;
      addFloatText(f.agent.position.x, 1.75, f.agent.position.z, 'Stunned', 'stun');
    });

    world.on('died', (event) => {
      const victim = fight.fighters.find((x) => x.agent === event.agent);
      const killer = fight.fighters.find((x) => x.agent !== event.agent);
      if (!victim || !killer || fight.over) return;
      fight.over = true;
      // Hold the ring for a moment so the round summary can be read.
      fight.overTimer = 4.2;
      fight.summary = null;
      fight.winnerSide = killer.side;
      fight.wins[killer.side] += 1;
      fight.lastWinner = killer.tester.spec.label;
      if (fight.seriesTo && !fight.seriesOver && seriesWinner(fight.wins, fight.seriesTo) != null) {
        fight.seriesOver = true;
        fight.champion = killer.tester.spec.label;
      }
      addFeed([
        feedName(victim.tester.spec.label, sparSideFaction(victim.side)),
        textSpan(' fell to '),
        feedName(killer.tester.spec.label, sparSideFaction(killer.side))
      ]);
      if (fight.seriesOver) {
        addFeed([
          textSpan('🏆 '),
          feedName(killer.tester.spec.label, sparSideFaction(killer.side)),
          textSpan(` takes the series ${fight.wins[0]}–${fight.wins[1]}`)
        ]);
      }
      sfx.death();
      updateSparPanel();
      updateRoster();
    });
  }

  /** Put one tester rig upright with its weapon at a mark (default: its bench spot). */
  function resetBenchRig(tester, spot = null, yaw = null) {
    const rig = tester.rig;
    const at = spot ?? tester.base;
    const facing = yaw ?? tester.baseYaw;
    rig.cancelAttack();
    rig.deadBlend = 0;
    rig.hitKick = 0;
    rig.stunBlend = 0;
    rig.guardBlend = 0;
    rig.setPosition(at.x, 0, at.z);
    rig.setYaw(facing);
    rig.root.rotation.y = facing;
    // A short idle tick picks the dropped weapon back up when dead is false.
    rig.update(0.0001, BENCH_MOTION);
  }

  /** Show a tester's resting tag: ready for auto plays, click hint for manual. */
  function setReadyTag(tester) {
    tester.moveEl.textContent = tester.auto ? 'ready' : 'manual · click';
  }

  /** Put one tester back on its bench mark, ready for solo auto plays. */
  function returnToBench(tester, { clearMove = false, delay = 0.2, stagger = 0.12 } = {}) {
    const rig = tester.rig;
    rig.forceGuard = false;
    resetBenchRig(tester);
    rig.root.visible = true;
    tester.wasReleased = false;
    if (clearMove) tester.move = null;
    setReadyTag(tester);
    tester.nextAt = tester.auto ? armoryElapsed + delay + armory.indexOf(tester) * stagger : Infinity;
  }

  /** Put one sparring fighter back on its start mark, upright and ready. */
  function resetSparFighter(f) {
    const spot = SPAR_SPOTS[f.side];
    resetBenchRig(f.tester, spot, spot.yaw);
    f.wasReleased = false;
    f.lastVariant = null;
    f.agent.clearOrder();
    f.agent.setAutoBattle(true);
    f.agent.resetAt({ x: spot.x, y: 0, z: spot.z }, spot.yaw);
  }

  /**
   * Drive an AI agent's rig for one frame: place it, face it, aim it at its
   * target and pose it from its movement. Returns its yaw and state tag.
   */
  function syncAgentRig(rig, entity, dt, { still = false, runSpeed = 4.6 } = {}) {
    const yaw = entity.yaw ?? 0;
    const sinYaw = Math.sin(yaw);
    const cosYaw = Math.cos(yaw);
    rig.setPosition(entity.position.x, 0, entity.position.z);
    rig.setYaw(yaw);
    const alive = entity.isAlive;
    const velocity = entity.motor?.velocity;
    let vx = 0;
    let vz = 0;
    let speed = 0;
    if (!still && alive && velocity) {
      vx = velocity.x;
      vz = velocity.z;
      speed = Math.hypot(vx, vz);
    }
    const hasTarget = !!entity.target && !!entity.target.stats?.isAlive;
    let lookYaw = null;
    if (alive && hasTarget) {
      const p = entity.target.position;
      lookYaw = Math.atan2(p.x - entity.position.x, p.z - entity.position.z);
    }
    const state = entity.state;
    rig.update(dt, {
      speed,
      runSpeed,
      dead: !alive,
      lookYaw,
      lookPitch: 0.02,
      forward: (vx * sinYaw + vz * cosYaw) / runSpeed,
      strafe: (vx * cosYaw - vz * sinYaw) / runSpeed,
      guard: alive && hasTarget && (state === 'attack' || state === 'chase'),
      stunned: alive && entity.isStunned
    });
    return { yaw, tag: agentTag(entity) };
  }

  function startSpar(testerA, testerB, { series = sparSeriesDefault } = {}) {
    if (!testerA || !testerB || testerA === testerB) return false;
    ensureArmory();
    if (matrixOpen) closeMatrix();
    if (cupOpen) closeCup();
    closeHelp();
    if (dummyFight) endDummy();
    if (showcase) endShowcase();
    endSpar();
    let fight;
    try {
      fight = createSparringWorld(testerA.spec.weapon, testerB.spec.weapon, {
        seed: (Date.now() ^ Math.floor(Math.random() * 0x7fffffff)) >>> 0,
        names: [testerA.spec.label, testerB.spec.label]
      });
    } catch (err) {
      console.error(err);
      return false;
    }
    fight.round = 1;
    fight.over = false;
    fight.overTimer = 0;
    fight.summary = null;
    fight.lastSummary = null;
    fight.winnerSide = null;
    fight.wins = [0, 0];
    fight.lastWinner = null;
    fight.seriesTo = series ? SERIES_WINS : 0;
    fight.seriesOver = false;
    fight.champion = null;
    fight.fighters = fight.fighters.map((f, i) => ({
      ...f,
      side: i,
      tester: i === 0 ? testerA : testerB,
      hits: 0,
      dealt: 0,
      crits: 0
    }));
    beginRound(fight.fighters);
    bindSparEvents(fight);
    sparFight = fight;
    lastSparPair = [testerA.spec.weapon, testerB.spec.weapon];
    saveSettings({ lastPair: lastSparPair });

    for (const f of fight.fighters) resetSparFighter(f);
    ensureSparRing();
    sparRing.visible = true;
    frameSpar();
    addFeed([
      feedName(testerA.spec.label, sparSideFaction(0)),
      textSpan(' steps into the sparring ring against '),
      feedName(testerB.spec.label, sparSideFaction(1))
    ]);
    updateSparPanel();
    updateRoster();
    updateHud();
    return true;
  }

  function sparRoundEnded(fight) {
    if (sparFight !== fight || fight.seriesOver) return;
    fight.round += 1;
    fight.over = false;
    fight.overTimer = 0;
    fight.summary = null;
    fight.winnerSide = null;
    for (const f of fight.fighters) resetSparFighter(f);
    beginRound(fight.fighters);
    updateSparPanel();
    updateRoster();
  }

  /**
   * Turn series mode on or off. When a fight is on, a fresh tally starts, so
   * the current round is the first one of the new series.
   */
  function setSparSeries(on, { save = true } = {}) {
    sparSeriesDefault = !!on;
    if (save) saveSettings({ series: sparSeriesDefault });
    const fight = sparFight;
    if (fight) {
      // During the post-round hold the old summary no longer fits a fresh
      // tally, so start the next round right away instead.
      const restart = fight.over && !fight.seriesOver && !!fight.summary;
      fight.seriesTo = sparSeriesDefault ? SERIES_WINS : 0;
      fight.seriesOver = false;
      fight.champion = null;
      fight.wins = [0, 0];
      fight.lastWinner = null;
      if (restart) {
        fight.round += 1;
        fight.over = false;
        fight.overTimer = 0;
        fight.summary = null;
        fight.lastSummary = null;
        fight.winnerSide = null;
        for (const f of fight.fighters) resetSparFighter(f);
        beginRound(fight.fighters);
      }
    }
    updateSparPanel();
    updateRoster();
  }

  /** Start a fresh series with the same two fighters (tally back to 0 – 0). */
  function rematchSpar() {
    const fight = sparFight;
    if (!fight) return;
    fight.round = 1;
    fight.over = false;
    fight.overTimer = 0;
    fight.summary = null;
    fight.lastSummary = null;
    fight.winnerSide = null;
    fight.wins = [0, 0];
    fight.lastWinner = null;
    fight.seriesOver = false;
    fight.champion = null;
    for (const f of fight.fighters) {
      f.hits = 0;
      f.dealt = 0;
      f.crits = 0;
      resetSparFighter(f);
    }
    beginRound(fight.fighters);
    updateSparPanel();
    updateRoster();
  }

  function endSpar() {
    if (sparFight) {
      const fight = sparFight;
      sparFight = null;
      for (const f of fight.fighters) resetBenchRig(f.tester);
      if (armoryMode) frameArmory();
    }
    if (sparRing) sparRing.visible = false;
    sparPicking = false;
    sparPick = [];
    updateSparPanel();
    updateRoster();
  }

  function updateSparring(dt) {
    const fight = sparFight;
    if (!fight) return;
    if (fight.over) {
      // A finished series holds its final summary until the user acts.
      if (!fight.seriesOver) {
        fight.overTimer -= dt;
        if (fight.overTimer <= 0) sparRoundEnded(fight);
      }
    } else {
      fight.world.update(dt);
      // The killing blow's hit event lands after the death event, so take the
      // round snapshot once the whole tick has run.
      if (fight.over && !fight.summary) {
        fight.summary = summarizeRound(fight.fighters, {
          round: fight.round,
          winnerSide: fight.winnerSide,
          winnerLabel: fight.lastWinner
        });
        fight.lastSummary = fight.summary;
        updateSparPanel();
        updateRoster();
      }
    }

    for (const f of fight.fighters) {
      const entity = f.agent;
      const rig = f.tester.rig;
      const { yaw, tag } = syncAgentRig(rig, entity, dt);
      const atk = rig.attack;
      if (atk && atk.released && !f.wasReleased) {
        f.wasReleased = true;
        releaseWeaponFx(rig, atk, {
          ...DUEL_RELEASE,
          target: liveTarget(entity),
          owner: entity,
          yaw,
          fallbackDistance: 4
        });
      } else if (!atk) {
        f.wasReleased = false;
      }
      // The tag over each fighter shows its live state instead of a move name.
      if (f.tester.moveEl.textContent !== tag) f.tester.moveEl.textContent = tag;
    }
  }

  function roundSummaryHtml(summary) {
    const rows = summary.fighters.map((f) => `<div class="spar-sum-row side-${f.side}${f.won ? ' won' : ''}">
        <div class="spar-sum-top"><span class="spar-side">P${f.side + 1}</span><span class="spar-sum-weapon"><em>weapon</em> <b>${f.label}</b></span>${f.won ? '<span class="spar-sum-tag">★ Winner</span>' : ''}</div>
        <div class="spar-sum-nums"><span>damage <b>${f.damage}</b></span><span>reach <b>${f.range.toFixed(1)} m</b></span><span>hits <b>${f.hits}</b></span><span>critical hits <b>${f.crits}</b></span><span>damage dealt <b>${f.dealt}</b></span></div>
      </div>`).join('');
    return `<div class="spar-summary">
      <div class="spar-sum-head"><span class="spar-sum-title">Round ${summary.round} summary</span><span class="spar-sum-winner">★ ${summary.winnerLabel} won</span></div>
      ${rows}
    </div>`;
  }

  /** Show or hide an Armory panel; returns true when it is shown. */
  function showPanel(panel, open) {
    if (!panel) return false;
    if (panel.hidden === open) panel.hidden = !open;
    return open;
  }

  /** Last sparred pair as testers, for the quick rematch button. */
  function getLastSparPair() {
    if (!lastSparPair) return null;
    const a = armory.find((tester) => tester.spec.weapon === lastSparPair[0]);
    const b = armory.find((tester) => tester.spec.weapon === lastSparPair[1]);
    return a && b && a !== b ? [a, b] : null;
  }

  /** True when the next round or the live fight is part of a series. */
  function sparSeriesOn() {
    return sparFight ? sparFight.seriesTo > 0 : sparSeriesDefault;
  }

  function sparSeriesToggleHtml() {
    const on = sparSeriesOn();
    const tip = on
      ? `Series is on: first weapon to ${SERIES_WINS} round wins takes the match. Click for single rounds`
      : `Series is off: single rounds repeat until you end the spar. Click for a series: first weapon to ${SERIES_WINS} round wins`;
    return `<button type="button" class="spar-toggle${on ? ' on' : ''}" data-spar="series" aria-pressed="${on}" title="${tip}">${on ? `Series on · first to ${SERIES_WINS}` : 'Series off · single rounds'}</button>`;
  }

  function sparTallyHtml(fight) {
    const target = fight.seriesTo;
    const row = (f, side) => {
      const pips = Array.from({ length: target }, (_, i) => `<i${i < fight.wins[side] ? ' class="on"' : ''}></i>`).join('');
      return `<div class="spar-tally-row side-${side}"><span class="spar-side">P${side + 1}</span><b>${f.tester.spec.label}</b><span class="spar-pips" aria-label="${fight.wins[side]} of ${target} round wins">${pips}</span><span class="spar-tally-n">${fight.wins[side]}</span></div>`;
    };
    return `<div class="spar-tally" aria-label="Series tally"><div class="spar-tally-head"><span>Series tally</span><span>first to ${target} wins</span></div>${row(fight.fighters[0], 0)}${row(fight.fighters[1], 1)}</div>`;
  }

  function updateSparPanel() {
    const fight = sparFight;
    if (!showPanel(sparPanel, armoryMode && (!!fight || sparPicking))) return;

    if (!fight) {
      // Picking: preview damage and reach for the chosen tester(s).
      const picked = sparPick.map((i) => armory[i]).filter(Boolean);
      const rows = picked.map((tester, i) => {
        const stats = SPAR_WEAPONS[tester.spec.weapon];
        return `<div class="spar-fighter side-${i}">
          <div class="spar-fighter-head"><span class="spar-side">P${i + 1}</span><b>${tester.spec.label}</b><span class="spar-state">picked</span></div>
          <div class="spar-nums"><span>damage <b>${stats.damage}</b></span><span>reach <b>${stats.range.toFixed(1)} m</b></span><span>attack every <b>${stats.cooldown} s</b></span><span class="spar-note">${stats.note}</span></div>
        </div>`;
      }).join('');
      const lastPair = getLastSparPair();
      const lastHtml = lastPair
        ? `<button type="button" class="spar-toggle" data-spar="last" title="Start a fight with the last pair again">↻ ${lastPair[0].spec.label} vs ${lastPair[1].spec.label}</button>`
        : '';
      sparPanel.innerHTML = `<div class="spar-head"><span class="spar-title">⚔ Sparring ring</span><span>Pick two fighters</span></div>
        ${rows || '<div class="spar-empty">Click two roster rows to choose the fighters.</div>'}
        <div class="spar-foot"><span>${picked.length === 0 ? 'No one picked yet' : 'Click one more row to start'}</span><span class="spar-actions">${lastHtml}${sparSeriesToggleHtml()}</span></div>`;
      document.documentElement.style.setProperty('--spar-h', `${Math.round(sparPanel.getBoundingClientRect().height)}px`);
      return;
    }

    const fighterHtml = (f, side) => {
      const e = f.agent;
      const stats = f.stats;
      const hp = Math.max(0, Math.round(e.stats.health));
      const maxHp = Math.round(e.stats.maxHealth);
      const pct = Math.max(0, Math.min(100, Math.round((hp / maxHp) * 100)));
      const state = agentTag(e);
      return `<div class="spar-fighter side-${side}">
        <div class="spar-fighter-head"><span class="spar-side">P${side + 1}</span><b>${f.tester.spec.label}</b><span class="spar-state s-${e.isAlive ? e.state : 'dead'}">${state}</span></div>
        <div class="spar-hp"><span style="width:${pct}%"></span></div>
        <div class="spar-nums"><span>damage <b>${stats.damage}</b></span><span>reach <b>${stats.range.toFixed(1)} m</b></span><span>hits <b>${f.hits}</b></span><span>dealt <b>${f.dealt}</b></span><span>crits <b>${f.crits ?? 0}</b></span><span>hp <b>${hp}/${maxHp}</b></span></div>
      </div>`;
    };
    const showSummary = fight.over && !!fight.summary;
    const seriesOn = fight.seriesTo > 0;
    let foot;
    if (fight.seriesOver) {
      foot = `<span class="spar-result">🏆 ${fight.champion} wins the series ${fight.wins[0]}–${fight.wins[1]}</span><span class="spar-actions"><button type="button" class="spar-toggle on" data-spar="rematch" title="Start a fresh series with the same two weapons">↻ Rematch series</button>${sparSeriesToggleHtml()}</span>`;
    } else if (fight.over && fight.lastWinner) {
      foot = `<span class="spar-result">Round ${fight.round} complete</span><span>Next round in ${Math.max(1, Math.round(fight.overTimer))} s</span><span class="spar-actions">${sparSeriesToggleHtml()}</span>`;
    } else if (fight.lastSummary) {
      // Keep the last winner in view while the next round is fought.
      foot = `<span class="spar-result">Last round: ★ ${fight.lastSummary.winnerLabel} won</span><span>Crits ×1.5 · stun 0.85 s</span><span class="spar-actions">${sparSeriesToggleHtml()}</span>`;
    } else {
      foot = `<span>Crits deal ×1.5 and stun for 0.85 s</span><span>0 hp drops the weapon</span><span class="spar-actions">${sparSeriesToggleHtml()}</span>`;
    }
    const body = showSummary
      ? `${fight.seriesOver ? `<div class="spar-champion"><span>🏆 Series winner</span><b>${fight.champion}</b><em>${fight.wins[0]} – ${fight.wins[1]}</em></div>` : ''}${roundSummaryHtml(fight.summary)}`
      : fighterHtml(fight.fighters[0], 0) + fighterHtml(fight.fighters[1], 1);
    const headMode = seriesOn ? `Series · first to ${fight.seriesTo}` : `Round ${fight.round}`;
    sparPanel.innerHTML = `<div class="spar-head"><span class="spar-title">⚔ Sparring ring</span><span class="spar-mode">${headMode}</span><span class="spar-score">${fight.wins[0]} – ${fight.wins[1]}</span></div>
      ${seriesOn ? sparTallyHtml(fight) : ''}
      ${body}
      <div class="spar-foot">${foot}</div>`;
    // Tell the narrow layout how much room the panel needs, so the roster
    // above it shrinks instead of sitting under the panel.
    document.documentElement.style.setProperty('--spar-h', `${Math.round(sparPanel.getBoundingClientRect().height)}px`);
  }

  // ------------------------------------------------------------ straw dummy
  function dummyRecordFor(weapon) {
    let record = dummyRecords.get(weapon);
    if (!record) {
      record = { attempts: 0, hits: 0, damage: 0, crits: 0, best: 0, stuns: 0, deaths: 0 };
      dummyRecords.set(weapon, record);
    }
    return record;
  }

  function dummyHitRate(record) {
    return record.attempts > 0 ? Math.round((record.hits / record.attempts) * 100) : null;
  }

  function ensureDummy() {
    if (dummyRig) return;
    dummyRig = new StrawDummyRig();
    dummyRig.root.visible = false;
    scene.add(dummyRig.root);
    dummyLabelEl = document.createElement('div');
    dummyLabelEl.className = 'tag tag-armory tag-dummy';
    const nameEl = document.createElement('span');
    nameEl.className = 'tag-name';
    nameEl.textContent = 'Straw Dummy';
    dummyStateEl = document.createElement('span');
    dummyStateEl.className = 'tag-move';
    dummyStateEl.textContent = 'full hp';
    dummyLabelEl.append(nameEl, dummyStateEl);
    dummyLabelEl.style.display = 'none';
    labelsEl.appendChild(dummyLabelEl);
  }

  function syncDummyUi() {
    const on = armoryMode && !!dummyFight;
    document.body.classList.toggle('dummy-on', on);
    syncModeButton(
      btn.dummy,
      on,
      on ? '■ Close dummy' : '◉ Dummy',
      on
        ? 'Close the dummy target and return to the bench'
        : 'Dummy: test one weapon against a straw dummy with real hits, stun and death'
    );
  }

  /**
   * Frame the tester and the dummy from a fixed side view. The pair is centred
   * on screen with its feet above the panel, and the zoom fits the gap for
   * this window's shape so any weapon stays readable.
   */
  function frameDummy() {
    if (!dummyFight) return;
    autoFit = false;
    const W = canvas.clientWidth || 1;
    const H = Math.max(1, canvas.clientHeight || 1);
    const aspect = clamp(W / H, 0.3, 4);
    const viewOffset = DUMMY_VIEW_OFFSET.clone();
    const baseLen = viewOffset.length();
    const dir = viewOffset.clone().divideScalar(baseLen);
    const forward = dir.clone().negate();
    const right = new THREE.Vector3().crossVectors(forward, new THREE.Vector3(0, 1, 0)).normalize();
    const up = new THREE.Vector3().crossVectors(right, forward).normalize();
    const lateral = Math.max(0.2, Math.abs(right.x * DUMMY_DIR.x + right.z * DUMMY_DIR.z));
    // Spread the pair over part of the width, but keep figures a useful size.
    const sepFrac = aspect < 1.15 ? 0.38 : 0.34;
    const scaleFit = (sepFrac * W) / (lateral * dummyFight.gap);
    const scaleCap = (0.35 * H) / 2.1;
    const pxPerM = Math.max(28, Math.min(scaleFit, scaleCap));
    const tanV = Math.tan(THREE.MathUtils.degToRad(camera.fov * 0.5));
    const center = new THREE.Vector3(dummyFight.mid.x, 0, dummyFight.mid.z);
    const desiredX = W * 0.5;
    const desiredY = H * (aspect < 1.05 ? 0.64 : 0.7);
    controls.minDistance = 4;
    camera.updateProjectionMatrix();
    const target = center.clone();
    const probe = new THREE.Vector3();
    let fit = 1.5;
    // Solve the target and zoom in a few passes so the midpoint lands on the
    // wanted screen spot at the wanted scale.
    for (let i = 0; i < 6; i++) {
      const depth = H / (2 * pxPerM * tanV);
      fit = clamp(depth / baseLen, 0.6, 9);
      controls.target.copy(target);
      camera.position.copy(target).addScaledVector(viewOffset, fit);
      camera.lookAt(target);
      camera.updateMatrixWorld(true);
      probe.copy(center).project(camera);
      const ax = (probe.x * 0.5 + 0.5) * W;
      const ay = (-probe.y * 0.5 + 0.5) * H;
      const midDepth = Math.max(0.5, scratchVec.copy(center).sub(camera.position).dot(forward));
      const realScale = H / (2 * midDepth * tanV);
      target.addScaledVector(right, -(desiredX - ax) / realScale);
      target.addScaledVector(up, (desiredY - ay) / realScale);
    }
    controls.target.copy(target);
    camera.position.copy(target).addScaledVector(viewOffset, fit);
    camera.lookAt(target);
    controls.maxDistance = Math.max(46, baseLen * fit * 1.2);
    camera.updateProjectionMatrix();
    controls.update();
  }

  function bindDummyEvents(fight) {
    const world = fight.world;
    world.on('attackStarted', (event) => {
      if (event.agent !== fight.agent) return;
      const rig = fight.tester.rig;
      const variant = rig.playAttack(event.mode, event.windup ?? 0.28);
      if (rig.attack) rig.attack.travelTime = event.travelTime ?? 0;
      fight.lastVariant = variant;
      fight.wasReleased = false;
      fight.record.attempts += 1;
      if (event.mode === 'melee' && !rig.thrower) sfx.swing(variant);
      updateDummyPanel();
      updateRoster();
    });

    world.on('attackHit', (event) => {
      if (event.target !== fight.dummy) return;
      const rig = fight.tester.rig;
      const variant = fight.lastVariant ?? null;
      const critical = !!event.critical;
      const rec = fight.record;
      dummyRig.playHit(critical ? 1.35 : 0.8, rec.hits % 2 ? 1 : -1);
      const pos = event.targetPosition;
      if (pos) {
        const colorKey = critical ? 'crit' : (event.mode === 'ranged' ? 'warm' : 'hot');
        spawnBurst(pos.x, pos.y, pos.z, colorKey, critical ? 10 : 6, critical ? 1.2 : 1);
        if (event.mode === 'melee' && !rig?.thrower) spawnSlash(event, variant);
        // Numbers float beside the dummy's head on the attacker's side, clear
        // of the hit burst and easy to read against the open background.
        const nx = pos.x - DUMMY_DIR.x * 0.62;
        const nz = pos.z - DUMMY_DIR.z * 0.62;
        addDamageNumber(nx, pos.y + 0.9, nz, Math.round(event.amount), { critical, hero: false });
      }
      rec.hits += 1;
      rec.damage += Math.round(event.amount);
      rec.best = Math.max(rec.best, Math.round(event.amount));
      if (critical) rec.crits += 1;
      sfx.hit(critical);
      updateDummyPanel();
      updateRoster();
    });

    world.on('attackMiss', (event) => {
      if (event.agent !== fight.agent) return;
      dropMissedAxe(event.agent);
      const pos = event.targetPosition;
      if (pos) {
        spawnBurst(pos.x, pos.y - 0.2, pos.z, 'teal', 3, 0.55);
        addFloatText(pos.x - DUMMY_DIR.x * 0.55, pos.y + 0.8, pos.z - DUMMY_DIR.z * 0.55, 'Miss', 'miss');
      }
      updateDummyPanel();
      updateRoster();
    });

    world.on('stunned', (event) => {
      if (event.agent !== fight.dummy) return;
      fight.record.stuns += 1;
      addFloatText(fight.dummy.position.x, 2.72, fight.dummy.position.z, 'Stunned', 'stun');
      updateDummyPanel();
    });

    world.on('died', (event) => {
      if (event.agent !== fight.dummy) return;
      fight.record.deaths += 1;
      fight.respawnTimer = 1.6;
      addFeed([textSpan('Straw dummy knocked flat by '), feedName(fight.tester.spec.label, 'village')]);
      sfx.death();
      updateDummyPanel();
      updateRoster();
    });
  }

  function startDummy(tester = null) {
    if (!armoryMode) return false;
    ensureArmory();
    ensureDummy();
    if (matrixOpen) closeMatrix();
    if (cupOpen) closeCup();
    closeHelp();
    endSpar();
    if (showcase) endShowcase();
    dummyFight = null;
    const target = tester ?? dummyLast ?? armory[0];
    if (!target) return false;
    const weapon = target.spec.weapon;
    const gap = dummyGap(weapon);
    const half = gap / 2;
    const mid = { x: DUMMY_CENTER.x, z: DUMMY_CENTER.z };
    const testerSpot = { x: mid.x - DUMMY_DIR.x * half, z: mid.z - DUMMY_DIR.z * half };
    const dummySpot = { x: mid.x + DUMMY_DIR.x * half, z: mid.z + DUMMY_DIR.z * half };
    testerSpot.yaw = Math.atan2(dummySpot.x - testerSpot.x, dummySpot.z - testerSpot.z);
    dummySpot.yaw = Math.atan2(testerSpot.x - dummySpot.x, testerSpot.z - dummySpot.z);
    let setup;
    try {
      setup = createDummyWorld(weapon, {
        seed: (Date.now() ^ Math.floor(Math.random() * 0x7fffffff)) >>> 0,
        tester: testerSpot,
        dummy: dummySpot
      });
    } catch (err) {
      console.error(err);
      return false;
    }
    const fight = {
      ...setup,
      tester: target,
      record: dummyRecordFor(weapon),
      mid,
      testerSpot,
      dummySpot,
      wasReleased: false,
      lastVariant: null,
      respawnTimer: 0
    };
    bindDummyEvents(fight);
    dummyFight = fight;
    dummyLast = target;
    saveSettings({ lastPick: { ...(settings.lastPick ?? {}), dummy: weapon } });

    for (const t of armory) {
      const rig = t.rig;
      if (t !== target) {
        // Put any earlier tester back on its bench mark before hiding it.
        rig.forceGuard = false;
        resetBenchRig(t);
        rig.root.visible = false;
        t.labelEl.style.display = 'none';
        setReadyTag(t);
        continue;
      }
      rig.root.visible = true;
      rig.forceGuard = false;
      resetBenchRig(t, testerSpot, testerSpot.yaw);
      fight.agent.resetAt({ x: testerSpot.x, y: 0, z: testerSpot.z }, testerSpot.yaw);
    }

    dummyRig.reset();
    dummyRig.root.visible = true;
    dummyRig.setPosition(dummySpot.x, 0, dummySpot.z);
    dummyRig.setYaw(dummySpot.yaw);
    dummyRig.update(0.0001, { dead: false, stunned: false });
    if (dummyLabelEl) {
      dummyLabelEl.style.display = 'none';
      dummyLabelEl.classList.remove('down');
    }
    frameDummy();
    updateDummyPanel();
    updateRoster();
    updateHud();
    return true;
  }

  function endDummy() {
    if (!dummyFight) {
      updateDummyPanel();
      return;
    }
    dummyFight = null;
    // Every tester goes back to its own bench mark, upright and ready.
    for (const t of armory) returnToBench(t, { clearMove: true });
    if (dummyRig) dummyRig.root.visible = false;
    if (dummyLabelEl) dummyLabelEl.style.display = 'none';
    if (armoryMode) frameArmory();
    updateDummyPanel();
    updateRoster();
    updateHud();
  }

  function updateDummy(dt) {
    const fight = dummyFight;
    if (!fight) return;
    const dummy = fight.dummy;
    // Keep the world running while the dummy is down so pending swings resolve
    // as misses; the fresh dummy then walks back into the tester's view.
    fight.world.update(dt);

    if (fight.respawnTimer > 0) {
      fight.respawnTimer -= dt;
      if (fight.respawnTimer <= 0 && !dummy.isAlive) {
        fight.respawnTimer = 0;
        dummy.resetAt({ x: fight.dummySpot.x, y: 0, z: fight.dummySpot.z }, fight.dummySpot.yaw);
        dummyRig.reset();
        addFloatText(dummy.position.x, 2.72, dummy.position.z, 'Fresh dummy', 'stun');
        updateDummyPanel();
      }
    }

    const entity = fight.agent;
    const rig = fight.tester.rig;
    const { yaw, tag } = syncAgentRig(rig, entity, dt, { still: true });
    const atk = rig.attack;
    if (atk && atk.released && !fight.wasReleased) {
      fight.wasReleased = true;
      releaseWeaponFx(rig, atk, {
        ...DUEL_RELEASE,
        target: dummy.isAlive ? dummy : null,
        targetY: 0.9,
        owner: entity,
        yaw,
        fallbackDistance: 3.5,
        fallbackY: 0.9
      });
    } else if (!atk) {
      fight.wasReleased = false;
    }
    if (fight.tester.moveEl.textContent !== tag) fight.tester.moveEl.textContent = tag;

    // Dummy rig, its tag and its live state text.
    dummyRig.setPosition(dummy.position.x, 0, dummy.position.z);
    dummyRig.setYaw(dummy.yaw ?? fight.dummySpot.yaw);
    dummyRig.update(dt, { dead: !dummy.isAlive, stunned: dummy.isAlive && dummy.isStunned });
    // Refresh the panel when the dummy's state changes (hit, stunned, down, up).
    const dummyState = !dummy.isAlive ? 'down' : dummy.isStunned ? 'stunned' : 'up';
    if (fight.panelState !== dummyState) {
      fight.panelState = dummyState;
      updateDummyPanel();
    }
    if (dummyLabelEl) {
      if (!showLabels) {
        if (dummyLabelEl.style.display !== 'none') dummyLabelEl.style.display = 'none';
      } else {
        const topY = 2.24 - dummyRig.deadBlend * 1.1;
        placeLabel(dummyLabelEl, dummy.position.x, topY, dummy.position.z);
        dummyLabelEl.classList.toggle('down', !dummy.isAlive);
        let stateText;
        if (!dummy.isAlive) stateText = 'down';
        else if (dummy.isStunned) stateText = 'stunned';
        else stateText = `${Math.max(0, Math.ceil(dummy.stats.health))} hp`;
        if (dummyStateEl && dummyStateEl.textContent !== stateText) dummyStateEl.textContent = stateText;
      }
    }
  }

  function updateDummyPanel() {
    const fight = dummyFight;
    if (!showPanel(dummyPanel, armoryMode && !!fight)) return;
    const tester = fight.tester;
    const stat = fight.stats;
    const rec = fight.record;
    const rate = dummyHitRate(rec);
    const dummy = fight.dummy;
    const maxHp = Math.round(dummy.stats.maxHealth);
    const hp = dummy.isAlive ? Math.max(0, Math.round(dummy.stats.health)) : 0;
    const pct = Math.max(0, Math.min(100, Math.round((hp / maxHp) * 100)));
    let hpState;
    let hpClass = '';
    if (!dummy.isAlive) { hpState = 'down'; hpClass = ' is-down'; }
    else if (dummy.isStunned) { hpState = 'stunned'; hpClass = ' is-stunned'; }
    else hpState = `${hp} / ${maxHp} hp`;
    dummyPanel.innerHTML = `<div class="dummy-head">
        <button type="button" class="pose-nav" data-dummy="prev" title="Previous weapon">‹</button>
        <div class="dummy-title"><span>◉ Straw Dummy</span><b>${tester.spec.label}</b></div>
        <button type="button" class="pose-nav" data-dummy="next" title="Next weapon">›</button>
      </div>
      <div class="dummy-stats"><span>hit <b>${stat.damage}</b></span><span>reach <b>${stat.range.toFixed(1)} m</b></span><span>crit <b>${Math.round(stat.critChance * 100)}%</b></span><span>base accuracy <b>${Math.round(stat.accuracy * 100)}%</b></span></div>
      <div class="dummy-score">
        <div class="dummy-metric"><span>Total damage</span><b data-dummy-total>${rec.damage}</b></div>
        <div class="dummy-metric"><span>Hit rate</span><b data-dummy-rate>${rate == null ? '—' : `${rate}%`}</b></div>
        <div class="dummy-metric small"><span>Hits</span><b data-dummy-hits>${rec.hits}/${rec.attempts}</b></div>
      </div>
      <div class="dummy-hp"><span class="dummy-hp-label">Dummy</span><div class="spar-hp"><span style="width:${pct}%"></span></div><span class="dummy-hp-state${hpClass}">${hpState}</span></div>
      <div class="dummy-nums"><span>crits <b>${rec.crits}</b></span><span>best hit <b>${rec.best}</b></span><span>stuns <b>${rec.stuns}</b></span><span>knocked down <b>${rec.deaths}</b></span></div>
      <div class="dummy-foot"><span>Crits ×1.5 · stun ${DUMMY_CRIT_STUN} s · resets after a fall</span><button type="button" class="dummy-reset" data-dummy="reset" title="Clear total damage, hit rate and the counts for this weapon">Reset stats</button></div>`;
  }

  // -------------------------------------------------------- fight-all matrix
  // Short names for the matrix headers; the rest come from the tester name.
  const MATRIX_SHORT_NAMES = {
    knuckles: 'Knuckles', bottle: 'Bottle', broadAxe: 'Broad Axe'
  };

  function matrixShortName(tester) {
    return MATRIX_SHORT_NAMES[tester.spec.weapon] ?? tester.spec.name;
  }

  function matrixLabelOf(weapon) {
    return armory.find((tester) => tester.spec.weapon === weapon)?.spec.label ?? weapon;
  }

  const matrixTip = document.createElement('div');
  matrixTip.className = 'matrix-tip';
  matrixTip.hidden = true;
  document.body.appendChild(matrixTip);

  function matrixRunsHtml(current) {
    const buttons = MATRIX_RUN_CHOICES.map((n) => `<button type="button" class="matrix-run${n === current ? ' on' : ''}" data-matrix-runs="${n}" aria-pressed="${n === current}" title="Run ${n} fights for every pair">${n}</button>`).join('');
    return `<div class="matrix-runs" role="group" aria-label="Fights per pair"><span class="matrix-runs-label">Fights</span>${buttons}</div>`;
  }

  function matrixCacheKey(runs) {
    return `verdant.matrix.v2:${TUNING_FINGERPRINT}:${runs}:${MATRIX_MAX_SECONDS}`;
  }

  /** Saved matrix for this runs count, or null when it is missing or malformed. */
  function readMatrixCache(runs, weapons) {
    try {
      const raw = window.localStorage.getItem(matrixCacheKey(runs));
      if (!raw) return null;
      const data = JSON.parse(raw);
      if (!data || data.runs !== runs || !Array.isArray(data.weapons) || !Array.isArray(data.cells)) return null;
      if (data.weapons.length !== weapons.length || data.weapons.some((w, i) => w !== weapons[i])) return null;
      if (data.cells.length !== (weapons.length * (weapons.length - 1)) / 2) return null;
      const ok = data.cells.every((cell) => cell
        && typeof cell.a === 'string' && typeof cell.b === 'string'
        && Number.isFinite(cell.fights) && Number.isFinite(cell.winsA) && Number.isFinite(cell.winsB) && Number.isFinite(cell.avgTime)
        && cell.fights >= 0 && cell.fights <= runs && cell.winsA >= 0 && cell.winsB >= 0 && cell.winsA + cell.winsB === cell.fights
        && cell.avgTime >= 0);
      if (!ok) return null;
      // The cells must be exactly the upper-triangle pairs, in order, once each.
      let index = 0;
      for (let i = 0; i < weapons.length - 1; i++) {
        for (let j = i + 1; j < weapons.length; j++) {
          const cell = data.cells[index++];
          if (cell.a !== weapons[i] || cell.b !== weapons[j]) return null;
        }
      }
      return {
        runs,
        weapons: data.weapons,
        cells: data.cells.map((cell) => ({
          a: cell.a,
          b: cell.b,
          fights: cell.fights,
          winsA: cell.winsA,
          winsB: cell.winsB,
          winRateA: cell.fights > 0 ? cell.winsA / cell.fights : 0,
          winRateB: cell.fights > 0 ? cell.winsB / cell.fights : 0,
          avgTime: cell.avgTime
        }))
      };
    } catch {
      return null;
    }
  }

  function writeMatrixCache(result) {
    try {
      window.localStorage.setItem(matrixCacheKey(result.runs), JSON.stringify(result));
    } catch {
      // Storage can be off or full; the matrix still shows for this visit.
    }
  }

  function scheduleMatrix(weapons) {
    if (matrixLoading) return;
    matrixLoading = true;
    const token = ++matrixToken;
    const runs = matrixRuns;
    window.setTimeout(() => {
      if (token !== matrixToken) return;
      const result = runFightMatrix({ weapons, runs });
      matrixResult = result;
      matrixLoading = false;
      writeMatrixCache(result);
      if (matrixOpen) updateMatrixPanel();
      updateHud();
    }, 40);
  }

  function ensureMatrix() {
    if (matrixResult) return matrixResult;
    ensureArmory();
    const weapons = armory.map((tester) => tester.spec.weapon);
    const cached = readMatrixCache(matrixRuns, weapons);
    if (cached) {
      matrixResult = cached;
      return matrixResult;
    }
    scheduleMatrix(weapons);
    return null;
  }

  function setMatrixRuns(runs) {
    if (!MATRIX_RUN_CHOICES.includes(runs) || runs === matrixRuns) return;
    matrixRuns = runs;
    saveSettings({ matrixRuns: runs });
    matrixToken++;
    matrixResult = null;
    matrixLoading = false;
    if (matrixOpen) updateMatrixPanel();
    updateHud();
  }

  function syncMatrixUi() {
    const on = armoryMode && matrixOpen;
    syncModeButton(
      btn.matrix,
      on,
      on ? '■ Close matrix' : '▦ Fight-all',
      on
        ? 'Close the Fight-all matrix'
        : 'Fight-all: run all 45 weapon pairs and show win rate and average round time per pair'
    );
  }

  /** Per-weapon win rate and best/worst matchup, shown under the grid. */
  function matrixSummaryHtml(result) {
    const rows = summarizeFightMatrix(result).map((row, index) => {
      const tester = armory.find((t) => t.spec.weapon === row.weapon);
      const name = tester ? matrixShortName(tester) : row.weapon;
      const matchup = (entry, kind) => entry
        ? `<span title="${kind}: ${matrixLabelOf(entry.opponent)} (${entry.wins}/${entry.fights})">${matrixShortName(armory.find((t) => t.spec.weapon === entry.opponent)) ?? entry.opponent} <i>${Math.round(entry.winRate * 100)}%</i></span>`
        : '—';
      const rate = row.fights > 0 ? `${Math.round(row.winRate * 100)}%` : '—';
      const cls = row.fights === 0 ? '' : row.winRate >= 0.6 ? ' fav' : row.winRate <= 0.4 ? ' underdog' : '';
      return `<tr><td class="matrix-sum-name"><span class="matrix-sum-rank">${index + 1}</span>${name}</td><td class="matrix-sum-rate${cls}">${rate}</td><td>${matchup(row.best, 'Best matchup')}</td><td>${matchup(row.worst, 'Worst matchup')}</td></tr>`;
    }).join('');
    return `<div class="matrix-summary">
      <div class="matrix-sum-head"><span>Weapon summary</span><span>win% over all pairs · best and worst matchup</span></div>
      <table class="matrix-sum-table"><thead><tr><th>Weapon</th><th>Win%</th><th>Best</th><th>Worst</th></tr></thead><tbody>${rows}</tbody></table>
    </div>`;
  }

  function updateMatrixPanel() {
    if (!showPanel(matrixPanel, armoryMode && matrixOpen)) return;
    const result = ensureMatrix();
    if (!result) {
      const wait = matrixRuns <= 20 ? 'half a second' : matrixRuns <= 50 ? 'a second' : 'three seconds';
      matrixPanel.innerHTML = `<div class="matrix-head"><span class="matrix-title">▦ Fight-all matrix</span>${matrixRunsHtml(matrixRuns)}</div>
        <div class="matrix-loading" role="status"><b>Computing…</b><span>Running 45 pairs × ${matrixRuns} fights. This takes about ${wait}.</span></div>`;
      return;
    }
    const weapons = result.weapons;
    const cells = new Map(result.cells.map((cell) => [`${cell.a}>${cell.b}`, cell]));
    const testerFor = (weapon) => armory.find((tester) => tester.spec.weapon === weapon);
    let head = '<tr><th class="matrix-corner" scope="col"></th>';
    for (let j = 1; j < weapons.length; j++) {
      head += `<th class="matrix-col" scope="col" title="${testerFor(weapons[j])?.spec.label ?? weapons[j]}"><span>${matrixShortName(testerFor(weapons[j]))}</span></th>`;
    }
    head += '</tr>';
    let body = '';
    for (let i = 0; i < weapons.length - 1; i++) {
      const rowTester = testerFor(weapons[i]);
      let row = `<tr><th class="matrix-row" scope="row" title="${rowTester?.spec.label ?? weapons[i]}">${matrixShortName(rowTester)}</th>`;
      for (let j = 1; j < weapons.length; j++) {
        if (j <= i) {
          row += '<td class="matrix-blank"></td>';
          continue;
        }
        const colTester = testerFor(weapons[j]);
        const cell = cells.get(`${weapons[i]}>${weapons[j]}`);
        if (!cell) {
          row += '<td class="matrix-blank"></td>';
          continue;
        }
        const hasFights = cell.fights > 0;
        const rate = Math.round(cell.winRateA * 100);
        const rateB = Math.round(cell.winRateB * 100);
        const rowLabel = rowTester?.spec.label ?? weapons[i];
        const colLabel = colTester?.spec.label ?? weapons[j];
        const cls = !hasFights ? '' : rate >= 60 ? ' fav' : rate <= 40 ? ' underdog' : '';
        const title = `${rowLabel} vs ${colLabel} · ${rowLabel} wins ${hasFights ? `${rate}% (${cell.winsA}/${cell.fights})` : '—'} · ${colLabel} wins ${hasFights ? `${rateB}% (${cell.winsB}/${cell.fights})` : '—'} · average round ${hasFights ? `${cell.avgTime.toFixed(2)} s` : '—'} · click to watch`;
        row += `<td><button type="button" class="matrix-cell${cls}" data-matrix="${i}:${j}" title="${title}" aria-label="${title}"><b>${hasFights ? `<em>${rate}%</em><i>${rateB}%</i>` : '—'}</b><span>${hasFights ? `${cell.avgTime.toFixed(1)} s` : '—'}</span></button></td>`;
      }
      row += '</tr>';
      body += row;
    }
    matrixPanel.innerHTML = `<div class="matrix-head"><span class="matrix-title">▦ Fight-all matrix</span>${matrixRunsHtml(result.runs)}<button type="button" class="matrix-export" data-matrix="csv" title="Copy all 45 pair results as CSV text">Copy CSV</button></div>
      <div class="matrix-legend">${result.cells.length} pairs · ${result.runs} fights each · cell: row win% · column win% · avg time · hover for wins and fights · click to watch · arrow keys move</div>
      <div class="matrix-scroll"><table class="matrix-table"><thead>${head}</thead><tbody>${body}</tbody></table></div>
      ${matrixSummaryHtml(result)}`;
  }

  function openMatrix() {
    if (!armoryMode) return false;
    ensureArmory();
    if (cupOpen) closeCup();
    if (dummyFight) endDummy();
    if (showcase) endShowcase();
    endSpar();
    closeHelp();
    matrixOpen = true;
    updateMatrixPanel();
    updateRoster();
    updateHud();
    return true;
  }

  function closeMatrix() {
    if (!matrixOpen) return;
    matrixOpen = false;
    updateMatrixPanel();
    updateRoster();
    updateHud();
  }

  // ------------------------------------------------------------- weapon cup
  const CUP_CACHE_KEY = `verdant.cup.v2:${TUNING_FINGERPRINT}`;

  function cupCacheIsValid(data, weapons) {
    if (!data || !Array.isArray(data.weapons) || data.weapons.length !== weapons.length) return false;
    if (data.weapons.some((w, i) => w !== weapons[i])) return false;
    if (!Number.isFinite(data.matchWins) || data.matchWins < 1 || !Number.isFinite(data.maxFights) || data.maxFights < 1) return false;
    if (!weapons.includes(data.champion)) return false;
    if (!Array.isArray(data.rounds) || data.rounds.length !== 4) return false;
    if (data.rounds.map((round) => round?.matches?.length).join(',') !== '2,4,2,1') return false;
    const okMatch = (m) => m && weapons.includes(m.a) && weapons.includes(m.b) && m.a !== m.b
      && (m.winner === m.a || m.winner === m.b) && m.winner === (m.winnerSide === 0 ? m.a : m.b)
      && Number.isFinite(m.winsA) && Number.isFinite(m.winsB) && Number.isFinite(m.fights) && Number.isFinite(m.avgTime)
      && m.fights >= 1 && m.fights <= data.maxFights && m.winsA >= 0 && m.winsB >= 0
      && m.winsA <= m.fights && m.winsB <= m.fights && m.winsA <= data.matchWins && m.winsB <= data.matchWins && m.avgTime >= 0;
    if (!data.rounds.every((round) => round.matches.every(okMatch))) return false;
    // Winners must advance through the bracket in the same order runTournament builds it.
    const [playA, playB] = data.rounds[0].matches;
    const [qf1, qf2, qf3, qf4] = data.rounds[1].matches;
    const [sf1, sf2] = data.rounds[2].matches;
    const [final] = data.rounds[3].matches;
    const pair = (m, a, b) => m.a === a && m.b === b;
    return pair(playA, weapons[6], weapons[9]) && pair(playB, weapons[7], weapons[8])
      && pair(qf1, weapons[0], playB.winner) && pair(qf2, weapons[3], weapons[4])
      && pair(qf3, weapons[2], weapons[5]) && pair(qf4, weapons[1], playA.winner)
      && pair(sf1, qf1.winner, qf2.winner) && pair(sf2, qf3.winner, qf4.winner)
      && pair(final, sf1.winner, sf2.winner) && data.champion === final.winner;
  }

  function readCupCache(weapons) {
    try {
      const raw = window.localStorage.getItem(CUP_CACHE_KEY);
      if (!raw) return null;
      const data = JSON.parse(raw);
      if (!cupCacheIsValid(data, weapons)) return null;
      return {
        weapons: data.weapons,
        matchWins: data.matchWins ?? CUP_MATCH_WINS,
        maxFights: data.maxFights ?? 7,
        rounds: data.rounds,
        matches: data.rounds.flatMap((round) => round.matches),
        champion: data.champion
      };
    } catch {
      return null;
    }
  }

  function writeCupCache(result) {
    try {
      window.localStorage.setItem(CUP_CACHE_KEY, JSON.stringify(result));
    } catch {
      // Storage can be off or full; the cup still shows this visit.
    }
  }

  function scheduleCup(weapons) {
    if (cupLoading) return;
    cupLoading = true;
    const token = ++cupToken;
    window.setTimeout(() => {
      if (token !== cupToken) return;
      const result = runTournament({ weapons });
      cupResult = result;
      cupLoading = false;
      writeCupCache(result);
      if (cupOpen) updateCupPanel();
      updateHud();
    }, 40);
  }

  function ensureCup() {
    if (cupResult) return cupResult;
    ensureArmory();
    const weapons = armory.map((tester) => tester.spec.weapon);
    const cached = readCupCache(weapons);
    if (cached) {
      cupResult = cached;
      return cupResult;
    }
    scheduleCup(weapons);
    return null;
  }

  function syncCupUi() {
    const on = armoryMode && cupOpen;
    syncModeButton(
      btn.cup,
      on,
      on ? '■ Close cup' : '🏆 Cup',
      on ? 'Close the weapon cup bracket' : 'Cup: run a knockout bracket with all ten weapons and crown a champion'
    );
  }

  function updateCupPanel() {
    if (!showPanel(cupPanel, armoryMode && cupOpen)) return;
    const result = ensureCup();
    const head = '<div class="cup-head"><span class="cup-title">🏆 Weapon cup</span><span class="cup-sub">Knockout bracket · 10 weapons</span></div>';
    if (!result) {
      cupPanel.innerHTML = `${head}<div class="matrix-loading" role="status"><b>Running the cup…</b><span>Nine matches, each first to ${CUP_MATCH_WINS} round wins. This takes about a second.</span></div>`;
      return;
    }
    const roundsHtml = result.rounds.map((round) => `<div class="cup-round"><div class="cup-round-name">${round.name}</div>${round.matches.map((match) => {
      const side = (weapon, wins, won) => `<div class="cup-side${won ? ' won' : ''}"><span>${matrixLabelOf(weapon)}</span><b>${wins}</b></div>`;
      const title = `${round.name}: ${matrixLabelOf(match.a)} ${match.winsA} – ${match.winsB} ${matrixLabelOf(match.b)} · ${match.fights} fights · winner ${matrixLabelOf(match.winner)}`;
      return `<div class="cup-match" title="${title}">${side(match.a, match.winsA, match.winner === match.a)}${side(match.b, match.winsB, match.winner === match.b)}</div>`;
    }).join('')}</div>`).join('');
    cupPanel.innerHTML = `${head}
      <div class="cup-champion"><span>🏆 Champion</span><b>${matrixLabelOf(result.champion)}</b></div>
      <div class="cup-scroll"><div class="cup-bracket">${roundsHtml}</div></div>
      <div class="cup-legend">Each match is a series: first to ${result.matchWins} round wins. Time-outs are split by health left.</div>`;
  }

  function openCup() {
    if (!armoryMode) return false;
    ensureArmory();
    if (matrixOpen) closeMatrix();
    if (dummyFight) endDummy();
    if (showcase) endShowcase();
    endSpar();
    closeHelp();
    cupOpen = true;
    updateCupPanel();
    updateRoster();
    updateHud();
    return true;
  }

  function closeCup() {
    if (!cupOpen) return;
    cupOpen = false;
    updateCupPanel();
    updateRoster();
    updateHud();
  }

  // -------------------------------------------------------------- help card
  function syncHelpUi() {
    const on = armoryMode && helpOpen;
    syncModeButton(
      btn.help,
      on,
      on ? '✕ Close help' : '? Help',
      on ? 'Close the help card' : 'How to test: open a short guide to the Armory'
    );
  }

  function closeHelp() {
    if (!helpOpen) return;
    helpOpen = false;
    updateHelpPanel();
    updateRoster();
  }

  function updateHelpPanel() {
    if (!showPanel(helpPanel, armoryMode && helpOpen)) return;
    helpPanel.innerHTML = `<div class="help-head"><span class="help-title">? How to test</span><button type="button" class="help-close" data-help="close" aria-label="Close help" title="Close help">✕</button></div>
      <ol class="help-list">
        <li><b>Test bench.</b> Click a roster row to play that weapon's next move. <i>Auto</i> lets a tester cycle its own moves. Each card shows damage, reach and attack time.</li>
        <li><b>Dummy.</b> Send one weapon against the straw dummy. Hits, critical hits, stuns and knock-downs are counted. <i>Reset stats</i> clears the record for that weapon.</li>
        <li><b>Spar.</b> Click <i>Spar</i> and pick two roster rows. With <i>Series off</i>, single rounds repeat until you end the spar. Turn <i>Series on</i> to make it first to ${SERIES_WINS} round wins; the tally shows in this panel.</li>
        <li><b>Showcase.</b> Freeze one tester up close. Pick a pose and drag the slider to scrub a move.</li>
        <li><b>Fight-all.</b> All 45 pairs run without rendering. A cell shows row win%, column win% and average round time. Click a cell to watch that pair. Use the arrow keys to move between cells, <i>Copy CSV</i> to export the numbers, and <i>Fights</i> to pick 20, 50 or 100 fights per pair.</li>
        <li><b>Cup.</b> A knockout bracket with all ten weapons. Each match is first to ${CUP_MATCH_WINS} round wins, and the final crowns one champion.</li>
      </ol>
      <div class="help-foot">Shortcuts: <kbd>T</kbd> Armory · <kbd>Space</kbd> pause · <kbd>R</kbd> reset · <kbd>L</kbd> labels · <kbd>V</kbd> vision</div>`;
  }

  /** Keep the address bar in step with the open mode, for shareable links. */
  function syncUrl() {
    if (!booted || typeof history === 'undefined' || !history.replaceState) return;
    const params = new URLSearchParams();
    if (armoryMode) {
      if (sparFight) {
        params.set('spar', `${sparFight.fighters[0].weapon},${sparFight.fighters[1].weapon}`);
        if (sparFight.seriesTo) params.set('series', '1');
      } else if (dummyFight) {
        params.set('dummy', dummyFight.weapon);
      } else if (showcase) {
        params.set('showcase', showcase.tester.spec.weapon);
      } else if (matrixOpen) {
        params.set('matrix', '1');
      } else if (cupOpen) {
        params.set('cup', '1');
      } else {
        params.set('armory', '1');
      }
    }
    const query = params.toString();
    const url = `${window.location.pathname}${query ? `?${query}` : ''}${window.location.hash}`;
    const now = `${window.location.pathname}${window.location.search}${window.location.hash}`;
    if (url !== now) {
      try {
        history.replaceState(null, '', url);
      } catch {
        // Ignore: history can be locked down in some embeds.
      }
    }
  }

  // ------------------------------------------------------- weapon showcase
  function syncShowcaseUi() {
    const on = armoryMode && !!showcase;
    document.body.classList.toggle('showcase-on', on);
    syncModeButton(
      btn.showcase,
      on,
      on ? '■ Close showcase' : '✦ Showcase',
      on ? 'Close the showcase and return to the bench' : 'Showcase: freeze one tester up close to inspect the weapon'
    );
  }

  function frameShowcase() {
    autoFit = false;
    const aspect = (canvas.clientWidth || 1) / Math.max(1, canvas.clientHeight || 1);
    const fit = clamp(1.0 / aspect, 1, 1.5);
    // Close-up on the whole figure with room for a raised weapon; allows the
    // camera much nearer than the village view.
    controls.target.set(SHOWCASE_SPOT.x, 1.12, SHOWCASE_SPOT.z);
    controls.minDistance = 1.6;
    camera.position.set(SHOWCASE_SPOT.x + 1.9 * fit, 1.12 + 0.8 * fit, SHOWCASE_SPOT.z + 4.2 * fit);
    controls.maxDistance = 46;
    camera.updateProjectionMatrix();
    controls.update();
  }

  /** Freeze the shown tester in its current pose (idle, guard or move at phase %). */
  function applyShowcasePose() {
    if (!showcase) return;
    const tester = showcase.tester;
    const rig = tester.rig;
    const pose = showcase.pose;
    const motion = { ...BENCH_MOTION };
    rig.cancelAttack();
    rig.deadBlend = 0;
    rig.hitKick = 0;
    rig.stunBlend = 0;
    rig.guardBlend = 0;
    rig.forceGuard = false;
    // A tiny idle tick picks a dropped weapon back up when dead is false.
    rig.update(0.0001, motion);
    rig.setPosition(SHOWCASE_SPOT.x, 0, SHOWCASE_SPOT.z);
    rig.setYaw(SHOWCASE_SPOT.yaw);

    if (pose === 'idle') {
      for (let i = 0; i < 36; i++) rig.update(1 / 60, motion);
    } else if (pose === 'guard') {
      rig.forceGuard = true;
      motion.guard = true;
      for (let i = 0; i < 42; i++) rig.update(1 / 60, motion);
    } else {
      const chosen = rig.playAttack(rig.gun ? 'ranged' : 'melee', armoryWindup(tester, pose), pose);
      if (chosen !== pose) rig.cancelAttack();
      const total = rig.attack?.duration ?? 0.6;
      const target = Math.max(0.02, total * clamp(showcase.phase, 0, 100) / 100);
      let t = 0;
      while (rig.attack && t < target && t < 5) {
        rig.update(1 / 120, motion);
        t += 1 / 120;
      }
    }
    rig.root.rotation.y = SHOWCASE_SPOT.yaw;
    tester.moveEl.textContent = pose;
  }

  function selectShowcaseTester(tester) {
    if (!tester || !showcase) return;
    if (showcase.tester === tester) return;
    saveSettings({ lastPick: { ...(settings.lastPick ?? {}), showcase: tester.spec.weapon } });
    const prev = showcase.tester;
    prev.rig.root.visible = false;
    prev.rig.forceGuard = false;
    prev.labelEl.style.display = 'none';
    setReadyTag(prev);
    showcase = { tester, pose: 'idle', phase: 55 };
    showcaseLast = tester;
    tester.rig.root.visible = true;
    applyShowcasePose();
    updateShowcasePanel();
    updateRoster();
  }

  function startShowcase(tester = null) {
    if (!armoryMode) return false;
    ensureArmory();
    if (matrixOpen) closeMatrix();
    if (cupOpen) closeCup();
    closeHelp();
    if (dummyFight) endDummy();
    endSpar();
    const target = tester ?? showcaseLast ?? armory[0];
    if (!target) return false;
    showcase = { tester: target, pose: 'idle', phase: 55 };
    showcaseLast = target;
    saveSettings({ lastPick: { ...(settings.lastPick ?? {}), showcase: target.spec.weapon } });
    for (const t of armory) {
      const on = t === target;
      t.rig.root.visible = on;
      if (on) {
        applyShowcasePose();
      } else {
        t.labelEl.style.display = 'none';
        setReadyTag(t);
      }
    }
    frameShowcase();
    updateShowcasePanel();
    updateRoster();
    return true;
  }

  function endShowcase() {
    if (!showcase) return;
    showcase = null;
    for (const tester of armory) returnToBench(tester);
    if (armoryMode) frameArmory();
    updateShowcasePanel();
    updateRoster();
  }

  function updateShowcasePanel() {
    if (!showPanel(showcasePanel, armoryMode && !!showcase)) return;
    const tester = showcase.tester;
    const rig = tester.rig;
    const stat = SPAR_WEAPONS[tester.spec.weapon];
    const moves = rig.moveset;
    const isMove = moves.includes(showcase.pose);
    const poseBtn = (pose, label) => `<button type="button" class="pose-btn${showcase.pose === pose ? ' on' : ''}" data-pose="${pose}">${label}</button>`;
    showcasePanel.innerHTML = `<div class="showcase-head">
        <button type="button" class="pose-nav" data-showcase="prev" title="Previous weapon">‹</button>
        <div class="showcase-title"><span>✦ Showcase</span><b>${tester.spec.label}</b></div>
        <button type="button" class="pose-nav" data-showcase="next" title="Next weapon">›</button>
      </div>
      <div class="showcase-stats"><span>damage <b>${stat?.damage ?? '—'}</b></span><span>reach <b>${stat?.range != null ? stat.range.toFixed(1) + ' m' : '—'}</b></span><span>${stat?.note ?? ''}</span></div>
      <div class="showcase-poses">${poseBtn('idle', 'Idle')}${poseBtn('guard', 'Guard')}${moves.map((m) => poseBtn(m, m)).join('')}</div>
      <div class="showcase-scrub${isMove ? '' : ' off'}"><label>${isMove ? `Freeze at <b>${showcase.phase}%</b>` : 'Move scrub'}</label><input type="range" min="0" max="100" step="1" value="${showcase.phase}" data-showcase="phase"${isMove ? '' : ' disabled'} /></div>
      <div class="showcase-foot"><span>Drag to orbit · scroll to zoom</span><span>${showcase.pose}</span></div>`;
  }

  function updateArmory(dt) {
    if (!armoryMode) return;
    armoryElapsed += dt;
    if (sparFight) updateSparring(dt);
    if (dummyFight) updateDummy(dt);
    for (const tester of armory) {
      const rig = tester.rig;
      if (showcase) {
        // Everything is frozen except the shown tester's tag.
        if (tester !== showcase.tester) {
          if (tester.labelEl.style.display !== 'none') tester.labelEl.style.display = 'none';
          continue;
        }
      } else if (dummyFight) {
        // The dummy fight drives only its own tester rig and tag.
        if (tester !== dummyFight.tester) {
          if (tester.labelEl.style.display !== 'none') tester.labelEl.style.display = 'none';
          continue;
        }
      } else {
        const fighter = sparFight ? sparFight.fighters.find((f) => f.tester === tester) : null;
        if (!fighter) {
          // Solo moves pause while a spar is on; manual clicks still work.
          if (!sparFight && tester.auto && !rig.attack && armoryElapsed >= tester.nextAt) triggerArmory(tester);
          rig.root.rotation.y = rig.targetYaw;
          rig.update(dt, BENCH_MOTION);
          const attack = rig.attack;
          if (attack && attack.released && !tester.wasReleased) {
            tester.wasReleased = true;
            armoryReleaseFx(tester, attack);
          }
        }
      }
      const label = tester.labelEl;
      if (!showLabels) {
        if (label.style.display !== 'none') label.style.display = 'none';
        continue;
      }
      const pos = rig.root.position;
      placeLabel(label, pos.x, 1.56 * (tester.spec.height ?? 1) + 0.16, pos.z);
    }
  }

  // ------------------------------------------------------------------ reset
  function reset() {
    if (armoryMode) setArmory(false);
    simAccumulator = 0;
    heroHitTimer = 0;
    paused = false;
    autoFit = true;
    resize();
    updatePauseButton();
    clearFx();
    clearPeople();
    scenario = createScenario({ seed: 2025 });
    bindWorldEvents();
    buildPeople();
    hudTimer = 0;
    updateRoster();
    updateHud();
  }

  // ------------------------------------------------------------------ HUD
  function updatePauseButton() {
    btn.pause.textContent = paused ? '▶ Play' : '❚❚ Pause';
    btn.pause.classList.toggle('active', paused);
    if (armoryMode) {
      hud.status.textContent = paused ? 'Paused · armory' : 'Armory · weapon test';
    } else {
      hud.status.textContent = paused ? 'Paused' : `${SPEEDS[speedIndex]}× speed`;
    }
    hud.status.classList.toggle('paused', paused || armoryMode);
  }

  function updateHud() {
    if (!scenario) return;
    const dotVillage = document.getElementById('hud-dot-village');
    const dotRaiders = document.getElementById('hud-dot-raiders');
    updateSparPanel();
    updateShowcasePanel();
    updateDummyPanel();
    if (armoryMode) {
      if (dummyFight) {
        const rec = dummyFight.record;
        const rate = dummyHitRate(rec);
        const d = dummyFight.dummy;
        hud.time.textContent = 'armory · straw dummy';
        hud.labelVillage.textContent = 'Weapon';
        hud.labelRaiders.textContent = 'Dummy';
        hud.village.textContent = dummyFight.tester.spec.name;
        hud.raiders.textContent = d.isAlive
          ? `${Math.max(0, Math.round(d.stats.health))}/${Math.round(d.stats.maxHealth)} hp`
          : 'down';
        hud.fallen.textContent = `${rec.damage} dmg · ${rate == null ? '—' : rate + '%'} hits`;
      } else if (matrixOpen) {
        hud.time.textContent = 'armory · fight-all';
        hud.labelVillage.textContent = 'Pairs';
        hud.labelRaiders.textContent = 'Weapons';
        hud.village.textContent = String(matrixResult ? matrixResult.cells.length : 45);
        hud.raiders.textContent = String(armory.length || ARMORY_ROSTER.length);
        hud.fallen.textContent = 'click a cell to watch';
      } else if (cupOpen) {
        hud.time.textContent = 'armory · weapon cup';
        hud.labelVillage.textContent = 'Champion';
        hud.labelRaiders.textContent = 'Matches';
        hud.village.textContent = cupResult ? matrixLabelOf(cupResult.champion) : 'running…';
        hud.raiders.textContent = String(cupResult ? cupResult.matches.length : 9);
        hud.fallen.textContent = 'knockout bracket';
      } else {
        hud.time.textContent = 'armory · 10 weapons';
        hud.labelVillage.textContent = 'Weapons';
        hud.labelRaiders.textContent = 'Moves';
        hud.village.textContent = String(armory.length || ARMORY_ROSTER.length);
        hud.raiders.textContent = String(armoryPlays);
        hud.fallen.textContent = 'click a row to test';
      }
      if (dotVillage) dotVillage.style.background = '#ffd37a';
      if (dotRaiders) dotRaiders.style.background = '#9ff5df';
      return;
    }
    hud.labelVillage.textContent = 'Village';
    hud.labelRaiders.textContent = 'Raiders';
    if (dotVillage) dotVillage.style.background = '#57d6b3';
    if (dotRaiders) dotRaiders.style.background = '#f07f56';
    hud.time.textContent = `day 1 · ${formatTime(scenario.world.time)}`;
    let villageAlive = 0;
    let villageTotal = 0;
    let raiderAlive = 0;
    let raiderTotal = 0;
    let down = 0;
    for (const agent of scenario.world.agents) {
      if (agent.faction === 'village') {
        villageTotal++;
        if (agent.isAlive) villageAlive++; else down++;
      } else {
        raiderTotal++;
        if (agent.isAlive) raiderAlive++; else down++;
      }
    }
    villageTotal++;
    if (scenario.hero.stats.isAlive) villageAlive++; else down++;
    hud.village.textContent = `${villageAlive}/${villageTotal}`;
    hud.raiders.textContent = `${raiderAlive}/${raiderTotal}`;
    hud.fallen.textContent = `${down} down`;
  }

  function updateRoster() {
    if (!scenario) return;
    syncSparUi();
    syncShowcaseUi();
    syncDummyUi();
    syncMatrixUi();
    syncCupUi();
    syncHelpUi();
    syncUrl();
    if (armoryMode) {
      const anyManual = armory.some((tester) => !tester.auto);
      let sparBar = '';
      if (dummyFight) {
        const rec = dummyFight.record;
        const rate = dummyHitRate(rec);
        sparBar = `<div class="spar-bar"><b>◉ Straw dummy</b><span>${dummyFight.tester.spec.label}</span><span class="spar-hint">${rec.damage} dmg · ${rate == null ? '—' : rate + '%'} hits</span></div>`;
        if (rosterTitle) rosterTitle.textContent = 'Straw dummy';
        if (rosterSub) rosterSub.textContent = 'Click a row to test another weapon on the dummy';
      } else if (showcase) {
        sparBar = `<div class="spar-bar"><b>✦ Showcase</b><span>${showcase.pose}</span><span class="spar-hint">click a row to switch</span></div>`;
        if (rosterTitle) rosterTitle.textContent = 'Weapon showcase';
        if (rosterSub) rosterSub.textContent = 'Close-up view of one weapon · drag to orbit';
      } else if (sparFight) {
        const [a, b] = sparFight.fighters;
        sparBar = `<div class="spar-bar"><b>⚔ Sparring</b><span>Round ${sparFight.round}</span><span class="spar-hint">${a.tester.spec.name} ${sparFight.wins[0]}–${sparFight.wins[1]} ${b.tester.spec.name}</span></div>`;
        if (rosterTitle) rosterTitle.textContent = 'Sparring ring';
        if (rosterSub) rosterSub.textContent = 'Real hits, stun, death and weapon drop';
      } else if (sparPicking) {
        sparBar = `<div class="spar-bar"><b>⚔ Spar</b><span>Pick two fighters</span><span class="spar-hint">${sparPick.length}/2 picked</span></div>`;
        if (rosterTitle) rosterTitle.textContent = 'Pick two fighters';
        if (rosterSub) rosterSub.textContent = 'Click two rows to start the spar';
      } else if (matrixOpen) {
        sparBar = `<div class="spar-bar"><b>▦ Fight-all</b><span>45 pairs</span><span class="spar-hint">click a matrix cell to watch</span></div>`;
        if (rosterTitle) rosterTitle.textContent = 'Fight-all matrix';
        if (rosterSub) rosterSub.textContent = 'Win rate and average round time for every weapon pair';
      } else if (cupOpen) {
        const champion = cupResult ? matrixLabelOf(cupResult.champion) : 'running…';
        sparBar = `<div class="spar-bar"><b>🏆 Weapon cup</b><span>${champion}</span><span class="spar-hint">knockout bracket · 10 weapons</span></div>`;
        if (rosterTitle) rosterTitle.textContent = 'Weapon cup';
        if (rosterSub) rosterSub.textContent = 'A knockout ladder that crowns one champion';
      } else {
        if (rosterTitle) rosterTitle.textContent = 'Weapon test bench';
        if (rosterSub) rosterSub.textContent = anyManual ? 'Auto is off for some members · click a row to test it' : 'Every member auto-plays its moves · click a row to test the next one';
      }
      rosterEl.innerHTML = sparBar + armory.map((tester, index) => {
        const fighter = sparFight ? sparFight.fighters.find((f) => f.tester === tester) : null;
        const shown = showcase ? showcase.tester === tester : false;
        const onDummy = dummyFight ? dummyFight.tester === tester : false;
        const pickIndex = sparPicking ? sparPick.indexOf(index) : -1;
        const stat = SPAR_WEAPONS[tester.spec.weapon];
        let stateText;
        let dotColor;
        if (onDummy) {
          stateText = dummyFight.dummy.isAlive ? (dummyFight.dummy.isStunned ? 'stunned' : 'testing') : 'resetting';
          dotColor = '#e8bd65';
        } else if (shown) {
          stateText = showcase.pose;
          dotColor = '#9fd4ef';
        } else if (fighter) {
          stateText = agentTag(fighter.agent);
          dotColor = fighter.side === 0 ? '#57d6b3' : '#f07f56';
        } else if (pickIndex >= 0) {
          stateText = `P${pickIndex + 1}`;
          dotColor = '#ffd37a';
        } else {
          stateText = tester.move ?? (tester.auto ? 'ready' : 'manual');
          dotColor = tester.auto ? '#ffd37a' : '#7d8a86';
        }
        const classes = `roster-row armory-row${pickIndex >= 0 ? ' spar-picked' : ''}${fighter ? ' spar-fighter' : ''}${shown ? ' showcase-picked' : ''}${onDummy ? ' dummy-picked' : ''}`;
        const title = `${tester.spec.label}: damage ${stat?.damage ?? '—'}, reach ${stat?.range != null ? stat.range.toFixed(1) + ' m' : '—'}, attacks every ${stat?.cooldown ?? '—'} s (${stat ? (1 / stat.cooldown).toFixed(2) : '—'} per second), critical hit ${stat ? Math.round(stat.critChance * 100) : '—'}%${stat?.note ? ' · ' + stat.note : ''}`;
        const stateClass = fighter ? ` st-${fighter.agent.isAlive ? fighter.agent.state : 'dead'}` : '';
        const statsLine = stat ? `<span class="roster-stats"><span>damage <b>${stat.damage}</b></span><span>reach <b>${stat.range.toFixed(1)} m</b></span><span>speed <b>${(1 / stat.cooldown).toFixed(2)}/s</b></span></span>` : '';
        return `<li class="${classes}" data-armory="${index}" title="${title}">
          <span class="roster-dot" style="background:${dotColor}"></span>
          <span class="roster-name">${tester.spec.label}</span>
          <span class="roster-state st-move${stateClass}">${stateText}</span>
          <button type="button" class="auto-toggle${tester.auto ? ' on' : ''}" data-auto="${index}" role="switch" aria-checked="${tester.auto}" title="Auto battle: let this member play its moves by itself">Auto ${tester.auto ? 'on' : 'off'}</button>
          ${statsLine}
        </li>`;
      }).join('');
      return;
    }
    if (rosterTitle && rosterTitle.textContent !== "Who's about") {
      rosterTitle.textContent = "Who's about";
      rosterSub.textContent = 'Live behavior state for every tiny person';
    }
    const groups = { village: [], raiders: [] };
    const hero = scenario.hero;
    groups.village.push({
      name: 'Wren', isHero: true, alive: hero.stats.isAlive, state: hero.stats.isAlive ? 'follow' : 'dead',
      health: Math.round(hero.stats.health), maxHealth: hero.stats.maxHealth
    });
    for (const agent of scenario.world.agents) {
      if (!groups[agent.faction]) groups[agent.faction] = [];
      groups[agent.faction].push({
        name: agent.name, isHero: false, alive: agent.isAlive, state: agent.isAlive ? agent.state : 'dead',
        health: Math.round(agent.stats.health), maxHealth: agent.stats.maxHealth, agent
      });
    }
    const anyManual = groups.village.some((row) => row.agent && !row.agent.autoBattle);
    if (rosterSub) {
      rosterSub.textContent = anyManual
        ? 'Auto off holds post · click that row to send them to fight'
        : 'Live behavior state for every tiny person';
    }

    const total = (list) => list.length;
    const alive = (list) => list.filter((r) => r.alive).length;
    const html = ['village', 'raiders'].map((faction) => {
      const rows = groups[faction].map((row) => {
        const stateText = row.isHero ? (row.alive ? 'you' : 'down') : (row.alive ? (STATE_LABEL[row.state] ?? row.state) : 'down');
        // Village people (not Wren) get an Auto battle switch. With Auto off
        // they hold post, and clicking the row sends them to fight.
        const weaponLabel = WEAPONS[row.agent?.profile?.combat?.weapon]?.label;
        const weaponTitle = weaponLabel ? `${row.name} · ${weaponLabel}` : row.name;
        if (faction === 'village' && !row.isHero && row.agent) {
          const auto = row.agent.autoBattle;
          const orderable = row.alive && !auto;
          const rowTitle = orderable ? `Click to send ${weaponTitle} to fight the nearest raider` : weaponTitle;
          return `<li class="roster-row v-row${row.alive ? '' : ' down'}${row.alive && row.state === 'attack' ? ' attacking' : ''}${orderable ? ' orderable' : ''}" title="${rowTitle}"${orderable ? ` data-order="${row.agent.id}"` : ''}>
            <span class="roster-dot" style="background:${factionColor(faction)}"></span>
            <span class="roster-name">${row.name}</span>
            <span class="roster-hp">${row.alive ? row.health : '—'}</span>
            <span class="roster-state st-${row.alive ? row.state : 'dead'}">${stateText}</span>
            <button type="button" class="auto-toggle${auto ? ' on' : ''}" data-vauto="${row.agent.id}" role="switch" aria-checked="${auto}" title="Auto battle ${auto ? 'is on: fights on their own. Click to make them hold post and act only on your orders' : 'is off: holds post. Click to let them fight on their own'}">Auto</button>
          </li>`;
        }
        return `<li class="roster-row${row.alive ? '' : ' down'}${row.isHero ? ' hero' : ''}${row.alive && row.state === 'attack' ? ' attacking' : ''}" title="${weaponTitle}">
          <span class="roster-dot" style="background:${row.isHero ? '#ffe08a' : factionColor(faction)}"></span>
          <span class="roster-name">${row.name}${row.isHero ? '<em>you</em>' : ''}</span>
          <span class="roster-hp">${row.alive ? row.health : '—'}</span>
          <span class="roster-state st-${row.alive ? row.state : 'dead'}">${stateText}</span>
        </li>`;
      }).join('');
      return `<section class="roster-group faction-${faction}">
        <h3><span class="group-dot" style="background:${factionColor(faction)}"></span>${FACTION_LABEL[faction]}<span class="group-count">${alive(groups[faction])}/${total(groups[faction])}</span></h3>
        <ul>${rows}</ul>
      </section>`;
    }).join('');
    rosterEl.innerHTML = html;
  }

  // ------------------------------------------------------------- frame loop
  const labelVec = new THREE.Vector3();

  /** Place a DOM tag over a world point; hide it when it leaves the view. */
  function placeLabel(label, x, y, z, { limitX = 1.08, minY = -1.12 } = {}) {
    const w = canvas.clientWidth;
    const h = canvas.clientHeight;
    labelVec.set(x, y, z).project(camera);
    const visible = labelVec.z < 1 && labelVec.z > -1 && labelVec.x > -limitX && labelVec.x < limitX && labelVec.y > minY && labelVec.y < 1.12;
    label.style.display = visible ? '' : 'none';
    if (visible) {
      label.style.transform = `translate(-50%, -100%) translate(${((labelVec.x * 0.5 + 0.5) * w).toFixed(1)}px, ${((-labelVec.y * 0.5 + 0.5) * h).toFixed(1)}px)`;
    }
    return visible;
  }

  function updateLabels() {
    for (const person of people) {
      const label = person.labelEl;
      if (!showLabels) {
        if (label.style.display !== 'none') label.style.display = 'none';
        continue;
      }
      const entity = person.entity;
      const alive = entity.stats.isAlive;
      if (!placeLabel(label, entity.position.x, person.topY, entity.position.z, { limitX: 1.12, minY: -1.15 })) continue;
      label.classList.toggle('down', !alive);
      const ratio = clamp(entity.stats.health / entity.stats.maxHealth, 0, 1);
      person.barFillEl.style.transform = `scaleX(${ratio.toFixed(3)})`;
      if (alive !== person.wasAlive) {
        person.wasAlive = alive;
        person.labelEl.classList.toggle('revived', alive);
      }
    }
  }

  function updatePeople(dt, simRunning) {
    const hero = scenario.hero;
    for (const person of people) {
      const entity = person.entity;
      const rig = person.rig;

      if (person.isHero) {
        const yaw = entity.yaw ?? 0;
        const sinYaw = Math.sin(yaw);
        const cosYaw = Math.cos(yaw);
        rig.setPosition(entity.position.x, 0, entity.position.z);
        rig.setYaw(yaw);
        const alive = entity.stats.isAlive;
        let vx = 0;
        let vz = 0;
        let speed = 0;
        if (simRunning) {
          const dx = entity.position.x - heroPrev.x;
          const dz = entity.position.z - heroPrev.z;
          const moved = Math.hypot(dx, dz);
          if (moved < HERO_SPEED * dt * 4 && dt > 1e-5) {
            vx = dx / dt;
            vz = dz / dt;
            speed = Math.hypot(vx, vz);
            if (speed > HERO_SPEED) {
              vx *= HERO_SPEED / speed;
              vz *= HERO_SPEED / speed;
              speed = HERO_SPEED;
            }
          }
        }
        heroPrev.x = entity.position.x;
        heroPrev.z = entity.position.z;
        // Wren raises the shield when raiders are near or right after a hit.
        let heroGuard = heroHitTimer > 0;
        if (!heroGuard && alive) {
          for (const agent of scenario.world.agents) {
            if (!agent.isAlive || agent.faction === entity.faction) continue;
            if (Math.hypot(agent.position.x - entity.position.x, agent.position.z - entity.position.z) < 7.5) {
              heroGuard = true;
              break;
            }
          }
        }
        rig.update(dt, {
          speed,
          runSpeed: HERO_SPEED,
          dead: !alive,
          guard: heroGuard,
          forward: (vx * sinYaw + vz * cosYaw) / HERO_SPEED,
          strafe: (vx * cosYaw - vz * sinYaw) / HERO_SPEED
        });
      } else {
        const { yaw } = syncAgentRig(rig, entity, dt, { runSpeed: entity.profile?.movement?.runSpeed ?? 4.8 });
        const atk = rig.attack;
        if (atk && atk.released && !person.wasReleased) {
          person.wasReleased = true;
          releaseWeaponFx(rig, atk, {
            target: liveTarget(entity),
            owner: entity,
            yaw,
            ringReach: 1.7,
            fallbackDistance: 5,
            arc: atk.variant === 'hurlOver' ? 0.9 : 0.5
          });
        } else if (!atk) {
          person.wasReleased = false;
        }
      }

      if (person.cone) {
        const show = showVision && entity.isAlive;
        person.cone.visible = show;
        if (show) {
          person.cone.position.set(entity.position.x, 0.062, entity.position.z);
          person.cone.rotation.y = entity.yaw ?? 0;
        }
      }
    }
  }

  function updateFx(dt) {
    // Arrows and thrown axes in flight.
    for (let i = projectiles.length - 1; i >= 0; i--) {
      const p = projectiles[i];
      p.t += dt;
      const k = clamp(p.t / p.dur, 0, 1);
      // Live targets can move while the axe is in the air: steer it to where
      // the target is now, so it lands on the hit instead of behind it.
      if (p.follow && k < 1) {
        const point = p.follow();
        if (point) p.to.set(point.x, point.y, point.z);
      }
      p.mesh.position.lerpVectors(p.from, p.to, k);
      // Each bow move has its own arc: high lobs, snap flies flat.
      p.mesh.position.y += Math.sin(k * Math.PI) * p.arc;
      if (p.spin) {
        // Thrown axes tumble in flight, then rest on the grass for a moment.
        p.mesh.rotation.x += dt * (k >= 1 ? 4 : 13);
        p.mesh.rotation.z += dt * (k >= 1 ? 1.5 : 3.5);
        if (k >= 1 && p.t >= p.dur + (p.hold ?? 0)) {
          p.mesh.removeFromParent();
          projectiles.splice(i, 1);
        }
      } else if (k >= 1) {
        p.mesh.removeFromParent();
        projectiles.splice(i, 1);
      }
    }
    // Sparks.
    for (let i = particles.length - 1; i >= 0; i--) {
      const p = particles[i];
      p.life -= dt;
      if (p.life <= 0) {
        p.sprite.removeFromParent();
        particles.splice(i, 1);
        continue;
      }
      p.vy -= p.gravity * dt;
      p.sprite.position.x += p.vx * dt;
      p.sprite.position.y += p.vy * dt;
      p.sprite.position.z += p.vz * dt;
      const k = clamp(p.life / p.maxLife, 0, 1);
      p.sprite.scale.setScalar(p.base * (0.35 + 0.65 * k));
    }
    // Melee crescents.
    for (let i = slashes.length - 1; i >= 0; i--) {
      const s = slashes[i];
      s.life -= dt;
      if (s.life <= 0) {
        s.mesh.removeFromParent();
        s.mesh.geometry.dispose();
        s.material.dispose();
        slashes.splice(i, 1);
        continue;
      }
      const k = 1 - s.life / s.maxLife;
      s.material.opacity = 0.9 * (1 - k);
      const f = 0.9 + k * s.grow;
      s.mesh.scale.set(s.sx * f, s.sy * f, 1);
    }
    // Noise rings.
    for (let i = noiseRings.length - 1; i >= 0; i--) {
      const r = noiseRings[i];
      r.life -= dt;
      if (r.life <= 0) {
        r.mesh.removeFromParent();
        r.material.dispose();
        noiseRings.splice(i, 1);
        continue;
      }
      const k = 1 - r.life / r.maxLife;
      r.mesh.scale.setScalar(0.3 + (r.reach - 0.3) * (1 - (1 - k) ** 2));
      r.material.opacity = 0.3 * (1 - k) ** 1.5;
    }
    // Move marker pulse.
    if (markerLife > 0) {
      markerLife -= dt;
      const k = clamp(markerLife / 0.8, 0, 1);
      markerMat.opacity = k * 0.9;
      markerRing.scale.setScalar(1 + (1 - k) * 0.9);
      markerRing.rotation.z = k * 1.8;
      if (markerLife <= 0) moveMarker.visible = false;
    }
  }

  function updateHeroInput(simRunning) {
    if (!scenario) return;
    const hero = scenario.hero;
    if (!simRunning || !hero.stats.isAlive) return;
    let forward = 0;
    let strafe = 0;
    if (keys.has('KeyW') || keys.has('ArrowUp')) forward += 1;
    if (keys.has('KeyS') || keys.has('ArrowDown')) forward -= 1;
    if (keys.has('KeyD') || keys.has('ArrowRight')) strafe += 1;
    if (keys.has('KeyA') || keys.has('ArrowLeft')) strafe -= 1;
    if (forward === 0 && strafe === 0) return;
    camera.getWorldDirection(scratchVec);
    scratchVec.y = 0;
    scratchVec.normalize();
    scratchVec2.set(-scratchVec.z, 0, scratchVec.x); // camera right on the ground
    const dx = scratchVec.x * forward + scratchVec2.x * strafe;
    const dz = scratchVec.z * forward + scratchVec2.z * strafe;
    const len = Math.hypot(dx, dz) || 1;
    setHeroDestination(scenario, {
      x: hero.position.x + (dx / len) * 4.2,
      y: 0,
      z: hero.position.z + (dz / len) * 4.2
    });
  }

  function frame() {
    requestAnimationFrame(frame);
    const now = performance.now();
    const rawDt = Math.min((now - lastFrameTime) / 1000, 0.05);
    lastFrameTime = now;
    const simRunning = !paused && !armoryMode;
    const speed = SPEEDS[speedIndex];

    if (simRunning) {
      updateHeroInput(true);
      simAccumulator += rawDt * speed;
      let steps = 0;
      const maxSteps = 2 + speed * 4;
      while (simAccumulator >= FIXED_STEP && steps < maxSteps) {
        stepScenario(scenario, FIXED_STEP);
        simAccumulator -= FIXED_STEP;
        steps++;
      }
      if (simAccumulator > FIXED_STEP * 6) simAccumulator = 0;
    }

    const animDt = simRunning ? rawDt : 0;
    if (heroHitTimer > 0) heroHitTimer = Math.max(0, heroHitTimer - rawDt);
    controls.update();
    // Keep the orbit target over the island.
    controls.target.x = clamp(controls.target.x, -8, 8);
    controls.target.y = clamp(controls.target.y, 0.25, 2.4);
    controls.target.z = clamp(controls.target.z, -5.5, 7.5);

    env.update(rawDt, envTime);
    envTime += rawDt;
    villageFill.intensity = 5.5 + Math.sin(envTime * 2.2) * 0.35;

    if (armoryMode) {
      if (!paused) updateArmory(rawDt);
    } else {
      updatePeople(animDt, simRunning);
      updateLabels();
    }
    updateFx(rawDt);

    hudTimer -= rawDt;
    if (hudTimer <= 0) {
      hudTimer = 0.22;
      updateHud();
      updateRoster();
    }

    // Hero banner countdown.
    if (bannerEl.classList.contains('show') && scenario.hero.respawnPending) {
      const secs = Math.max(1, Math.ceil(scenario.hero.respawnTimer));
      const count = bannerEl.querySelector('span');
      if (count) count.textContent = `Wren has fallen · returning in ${secs}s`;
    }

    renderer.render(scene, camera);
  }

  // ------------------------------------------------------------ interactions
  btn.pause.addEventListener('click', () => {
    paused = !paused;
    updatePauseButton();
    btn.pause.blur();
  });

  btn.speed.addEventListener('click', () => {
    speedIndex = (speedIndex + 1) % SPEEDS.length;
    btn.speed.textContent = `${SPEEDS[speedIndex]}× Speed`;
    saveSettings({ speed: SPEEDS[speedIndex] });
    updatePauseButton();
    btn.speed.blur();
  });

  btn.reset.addEventListener('click', () => {
    reset();
    updateHud();
    btn.reset.blur();
  });

  btn.labels.addEventListener('click', () => {
    showLabels = !showLabels;
    btn.labels.classList.toggle('active', showLabels);
    btn.labels.setAttribute('aria-pressed', String(showLabels));
    labelsEl.classList.toggle('labels-off', !showLabels);
    saveSettings({ labels: showLabels });
    btn.labels.blur();
  });

  btn.vision.addEventListener('click', () => {
    showVision = !showVision;
    btn.vision.classList.toggle('active', showVision);
    btn.vision.setAttribute('aria-pressed', String(showVision));
    saveSettings({ vision: showVision });
    btn.vision.blur();
  });

  btn.armory.addEventListener('click', () => {
    setArmory(!armoryMode);
    btn.armory.blur();
  });

  // Spar button in the bottom bar (only shown in the Armory).
  btn.spar.addEventListener('click', () => {
    if (!armoryMode) return;
    if (sparFight || sparPicking) {
      endSpar();
    } else {
      if (matrixOpen) closeMatrix();
      if (cupOpen) closeCup();
      closeHelp();
      if (dummyFight) endDummy();
      if (showcase) endShowcase();
      sparPicking = true;
      sparPick = [];
      updateSparPanel();
      updateRoster();
    }
    btn.spar.blur();
  });

  // Fight-all matrix button in the bottom bar (only shown in the Armory).
  btn.matrix.addEventListener('click', () => {
    if (!armoryMode) return;
    if (matrixOpen) closeMatrix();
    else openMatrix();
    btn.matrix.blur();
  });

  function showMatrixTip(cellEl) {
    matrixTip.textContent = cellEl.title;
    matrixTip.hidden = false;
    const r = cellEl.getBoundingClientRect();
    const tw = matrixTip.offsetWidth;
    const th = matrixTip.offsetHeight;
    const left = Math.min(window.innerWidth - tw - 8, Math.max(8, r.left + r.width / 2 - tw / 2));
    let top = r.top - th - 8;
    if (top < 8) top = r.bottom + 8;
    matrixTip.style.left = `${left}px`;
    matrixTip.style.top = `${top}px`;
  }

  function hideMatrixTip() {
    matrixTip.hidden = true;
  }

  function removeMatrixCsvBox() {
    matrixPanel.querySelector('.matrix-csv')?.remove();
  }

  /** Shown when the clipboard is blocked: a selected box the user can copy from. */
  function showMatrixCsvBox(text) {
    removeMatrixCsvBox();
    const box = document.createElement('div');
    box.className = 'matrix-csv';
    const area = document.createElement('textarea');
    area.readOnly = true;
    area.value = text;
    area.spellcheck = false;
    area.setAttribute('aria-label', 'CSV export of the fight-all matrix');
    const hint = document.createElement('span');
    hint.textContent = 'The browser blocked the clipboard. Press Ctrl+C to copy the text above.';
    box.append(area, hint);
    const anchor = matrixPanel.querySelector('.matrix-legend');
    if (anchor) anchor.after(box);
    else matrixPanel.appendChild(box);
    area.focus();
    area.select();
  }

  async function copyMatrixCsv(button) {
    if (!matrixResult) return;
    const text = matrixToCsv(matrixResult);
    let ok = false;
    try {
      if (navigator.clipboard?.writeText) {
        await navigator.clipboard.writeText(text);
        ok = true;
      }
    } catch {
      ok = false;
    }
    if (!ok) {
      try {
        const area = document.createElement('textarea');
        area.value = text;
        area.style.position = 'fixed';
        area.style.opacity = '0';
        document.body.appendChild(area);
        area.select();
        ok = document.execCommand('copy');
        area.remove();
      } catch {
        ok = false;
      }
    }
    if (ok) removeMatrixCsvBox();
    else showMatrixCsvBox(text);
    button.textContent = ok ? 'Copied ✓' : 'Copy blocked';
    button.classList.toggle('ok', ok);
    window.setTimeout(() => {
      if (button.isConnected) {
        button.textContent = 'Copy CSV';
        button.classList.remove('ok');
      }
    }, 1600);
  }

  // Matrix panel: click a cell to watch, pick fights per pair, copy CSV, keys.
  matrixPanel.addEventListener('click', (event) => {
    const runsBtn = event.target.closest('[data-matrix-runs]');
    if (runsBtn) {
      setMatrixRuns(Number(runsBtn.dataset.matrixRuns));
      return;
    }
    const csvBtn = event.target.closest('[data-matrix="csv"]');
    if (csvBtn) {
      copyMatrixCsv(csvBtn);
      return;
    }
    const cellEl = event.target.closest('.matrix-cell');
    if (!cellEl || !matrixOpen) return;
    const [i, j] = cellEl.dataset.matrix.split(':').map(Number);
    const weaponOf = (k) => matrixResult?.weapons[k];
    const testerA = armory.find((tester) => tester.spec.weapon === weaponOf(i));
    const testerB = armory.find((tester) => tester.spec.weapon === weaponOf(j));
    if (testerA && testerB) startSpar(testerA, testerB);
  });

  // Keyboard support: arrow keys move between cells and the tooltip shows on
  // focus, so the matrix works without a mouse.
  matrixPanel.addEventListener('focusin', (event) => {
    const cellEl = event.target.closest?.('.matrix-cell');
    if (cellEl) showMatrixTip(cellEl);
  });
  matrixPanel.addEventListener('focusout', (event) => {
    if (event.target.closest?.('.matrix-cell')) hideMatrixTip();
  });
  matrixPanel.addEventListener('keydown', (event) => {
    const cellEl = event.target.closest?.('.matrix-cell');
    if (!cellEl) return;
    const cellsInOrder = [...matrixPanel.querySelectorAll('.matrix-cell')];
    const at = cellsInOrder.indexOf(cellEl);
    if (at < 0) return;
    const [row] = cellEl.dataset.matrix.split(':').map(Number);
    const sameRow = (cell) => Number(cell.dataset.matrix.split(':')[0]) === row;
    let next = null;
    if (event.key === 'ArrowRight' || event.key === 'ArrowDown') next = cellsInOrder[at + 1] ?? null;
    else if (event.key === 'ArrowLeft' || event.key === 'ArrowUp') next = cellsInOrder[at - 1] ?? null;
    else if (event.key === 'Home') next = cellsInOrder.find(sameRow) ?? null;
    else if (event.key === 'End') next = [...cellsInOrder].reverse().find(sameRow) ?? null;
    if (!next) return;
    event.preventDefault();
    next.focus();
    showMatrixTip(next);
  });
  matrixPanel.addEventListener('scroll', hideMatrixTip, true);
  window.addEventListener('scroll', hideMatrixTip, true);
  window.addEventListener('resize', hideMatrixTip);

  // Spar panel buttons: series toggle, last-pair rematch and series rematch.
  sparPanel.addEventListener('click', (event) => {
    const actionEl = event.target.closest('[data-spar]');
    if (!actionEl) return;
    const action = actionEl.dataset.spar;
    if (action === 'series') {
      setSparSeries(!sparSeriesOn());
    } else if (action === 'last') {
      const pair = getLastSparPair();
      if (pair) startSpar(pair[0], pair[1], { series: sparSeriesDefault });
    } else if (action === 'rematch') {
      rematchSpar();
    }
  });

  // Cup button (Armory only) and the help card.
  btn.cup.addEventListener('click', () => {
    if (!armoryMode) return;
    if (cupOpen) closeCup();
    else openCup();
    btn.cup.blur();
  });

  btn.help.addEventListener('click', () => {
    if (!armoryMode) return;
    helpOpen = !helpOpen;
    updateHelpPanel();
    updateRoster();
    btn.help.blur();
  });

  helpPanel.addEventListener('click', (event) => {
    if (event.target.closest('[data-help="close"]')) closeHelp();
  });

  // Showcase button in the bottom bar (only shown in the Armory).
  btn.showcase.addEventListener('click', () => {
    if (!armoryMode) return;
    if (showcase) endShowcase();
    else {
      if (dummyFight) endDummy();
      startShowcase();
    }
    btn.showcase.blur();
  });

  // Dummy button in the bottom bar (only shown in the Armory).
  btn.dummy.addEventListener('click', () => {
    if (!armoryMode) return;
    if (dummyFight) endDummy();
    else startDummy();
    btn.dummy.blur();
  });

  dummyPanel.addEventListener('click', (event) => {
    if (!dummyFight) return;
    const nav = event.target.closest('[data-dummy]');
    if (!nav) return;
    const action = nav.dataset.dummy;
    if (action === 'prev' || action === 'next') {
      const idx = armory.indexOf(dummyFight.tester);
      const step = action === 'next' ? 1 : -1;
      startDummy(armory[(idx + step + armory.length) % armory.length]);
    } else if (action === 'reset') {
      // Clear the record for this weapon; later hits start it again from zero.
      // Drop a swing that is still winding up (hit and release effects) so it
      // cannot add an orphan hit or float text to the fresh count.
      const weapon = dummyFight.weapon;
      dummyFight.agent.combat.cancel();
      dummyFight.tester.rig.cancelAttack();
      dummyFight.wasReleased = false;
      dummyRecords.delete(weapon);
      dummyFight.record = dummyRecordFor(weapon);
      updateDummyPanel();
      updateRoster();
      updateHud();
    }
  });

  showcasePanel.addEventListener('click', (event) => {
    if (!showcase) return;
    const nav = event.target.closest('[data-showcase]');
    if (nav && (nav.dataset.showcase === 'prev' || nav.dataset.showcase === 'next')) {
      const idx = armory.indexOf(showcase.tester);
      const step = nav.dataset.showcase === 'next' ? 1 : -1;
      selectShowcaseTester(armory[(idx + step + armory.length) % armory.length]);
      return;
    }
    const poseBtnEl = event.target.closest('[data-pose]');
    if (!poseBtnEl) return;
    const pose = poseBtnEl.dataset.pose;
    if (pose !== 'idle' && pose !== 'guard' && !showcase.tester.rig.moveset.includes(pose)) return;
    showcase.pose = pose;
    if (pose !== 'idle' && pose !== 'guard') showcase.phase = 55;
    applyShowcasePose();
    updateShowcasePanel();
    updateRoster();
  });

  showcasePanel.addEventListener('input', (event) => {
    if (!showcase || event.target.dataset.showcase !== 'phase') return;
    showcase.phase = clamp(Number(event.target.value) || 0, 0, 100);
    applyShowcasePose();
    const label = showcasePanel.querySelector('.showcase-scrub b');
    if (label) label.textContent = `${showcase.phase}%`;
  });

  // Roster clicks: in the armory they play moves; in the village they flip a
  // person's Auto battle switch or send a holding person to fight.
  rosterEl.addEventListener('click', (event) => {
    if (armoryMode) {
      // Auto switch: turn automatic move cycling on or off for that member.
      const autoBtn = event.target.closest('[data-auto]');
      if (autoBtn) {
        const tester = armory[Number(autoBtn.dataset.auto)];
        if (!tester) return;
        setArmoryAuto(tester, !tester.auto);
        return;
      }
      const row = event.target.closest('[data-armory]');
      if (!row) return;
      const index = Number(row.dataset.armory);
      const tester = armory[index];
      if (!tester) return;
      if (dummyFight) {
        if (dummyFight.tester !== tester) startDummy(tester);
        updateHud();
        return;
      }
      if (showcase) {
        selectShowcaseTester(tester);
        updateHud();
        return;
      }
      if (sparPicking) {
        // Picking fighters: toggle this tester, start when two are chosen.
        const at = sparPick.indexOf(index);
        if (at >= 0) sparPick.splice(at, 1);
        else if (sparPick.length < 2) sparPick.push(index);
        if (sparPick.length === 2) startSpar(armory[sparPick[0]], armory[sparPick[1]]);
        else {
          updateSparPanel();
          updateRoster();
        }
        return;
      }
      if (sparFight && sparFight.fighters.some((f) => f.tester === tester)) return;
      if (tester.rig.attack) tester.rig.cancelAttack();
      triggerArmory(tester);
      updateHud();
      return;
    }
    const vauto = event.target.closest('[data-vauto]');
    if (vauto) {
      const agent = findAgent(vauto.dataset.vauto);
      if (agent) setVillageAuto(agent, !agent.autoBattle);
      return;
    }
    const orderRow = event.target.closest('[data-order]');
    if (orderRow) {
      const agent = findAgent(orderRow.dataset.order);
      if (agent) orderVillageAttack(agent);
    }
  });

  async function enableSound() {
    try {
      await sfx.enable();
      soundPending = false;
      saveSettings({ sound: true });
      btn.sound.classList.add('active');
      btn.sound.setAttribute('aria-pressed', 'true');
      btn.sound.textContent = 'Sound: on';
      return true;
    } catch {
      soundPending = false;
      btn.sound.textContent = 'Sound unavailable';
      return false;
    }
  }

  btn.sound.addEventListener('click', async () => {
    if (sfx.enabled) {
      sfx.disable();
      saveSettings({ sound: false });
      btn.sound.classList.remove('active');
      btn.sound.setAttribute('aria-pressed', 'false');
      btn.sound.textContent = 'Sound: off';
    } else if (await enableSound()) {
      sfx.spawn();
    }
    btn.sound.blur();
  });

  // Click (not drag) on the diorama sends Wren walking.
  let pointerDown = null;
  canvas.addEventListener('pointerdown', (event) => {
    pointerDown = { x: event.clientX, y: event.clientY, time: performance.now(), button: event.button };
  });
  canvas.addEventListener('pointerup', (event) => {
    const down = pointerDown;
    pointerDown = null;
    if (!down || down.button !== 0 || event.button !== 0) return;
    if (performance.now() - down.time > 420) return;
    if (Math.hypot(event.clientX - down.x, event.clientY - down.y) > 6) return;
    if (armoryMode) return;
    if (!scenario.hero.stats.isAlive) return;
    const rect = canvas.getBoundingClientRect();
    ndc.x = ((event.clientX - rect.left) / rect.width) * 2 - 1;
    ndc.y = -((event.clientY - rect.top) / rect.height) * 2 + 1;
    raycaster.setFromCamera(ndc, camera);
    const hit = raycaster.ray.intersectPlane(groundPlane, scratchVec);
    if (!hit) return;
    if (setHeroDestination(scenario, { x: hit.x, y: 0, z: hit.z })) {
      const target = scenario.hero.moveTarget;
      moveMarker.position.set(target.x, 0.07, target.z);
      moveMarker.visible = true;
      markerLife = 0.8;
    }
  });
  canvas.addEventListener('pointercancel', () => { pointerDown = null; });

  window.addEventListener('keydown', (event) => {
    const tag = event.target?.tagName;
    if (tag === 'INPUT' || tag === 'TEXTAREA' || event.metaKey || event.ctrlKey || event.altKey) return;
    const code = event.code;
    if (['KeyW', 'KeyA', 'KeyS', 'KeyD', 'ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight'].includes(code)) {
      keys.add(code);
      if (code.startsWith('Arrow')) event.preventDefault();
      return;
    }
    if (code === 'Space') {
      if (tag === 'BUTTON') return;
      event.preventDefault();
      paused = !paused;
      updatePauseButton();
    } else if (code === 'KeyR') {
      reset();
    } else if (code === 'KeyV') {
      btn.vision.click();
    } else if (code === 'KeyL') {
      btn.labels.click();
    } else if (code === 'KeyT') {
      btn.armory.click();
    } else if (code === 'Escape') {
      if (helpOpen) closeHelp();
    }
  });
  window.addEventListener('keyup', (event) => {
    keys.delete(event.code);
  });
  window.addEventListener('blur', () => keys.clear());
  document.addEventListener('visibilitychange', () => {
    if (document.hidden) keys.clear();
  });

  // ------------------------------------------------------------------- start
  reset();

  // Saved settings: speed, view toggles, runs, series mode and the last mode.
  if (SPEEDS.includes(settings.speed)) {
    speedIndex = SPEEDS.indexOf(settings.speed);
    btn.speed.textContent = `${SPEEDS[speedIndex]}× Speed`;
  }
  if (typeof settings.labels === 'boolean') {
    showLabels = settings.labels;
    btn.labels.classList.toggle('active', showLabels);
    btn.labels.setAttribute('aria-pressed', String(showLabels));
    labelsEl.classList.toggle('labels-off', !showLabels);
  }
  if (typeof settings.vision === 'boolean') {
    showVision = settings.vision;
    btn.vision.classList.toggle('active', showVision);
    btn.vision.setAttribute('aria-pressed', String(showVision));
  }
  if (MATRIX_RUN_CHOICES.includes(settings.matrixRuns)) matrixRuns = settings.matrixRuns;
  if (typeof settings.series === 'boolean') sparSeriesDefault = settings.series;
  if (Array.isArray(settings.lastPair) && settings.lastPair.length === 2
    && SPAR_WEAPONS[settings.lastPair[0]] && SPAR_WEAPONS[settings.lastPair[1]]
    && settings.lastPair[0] !== settings.lastPair[1]) {
    lastSparPair = [...settings.lastPair];
  }
  if (settings.sound === true) {
    soundPending = true;
    // Browsers need a click or key press before audio can start.
    const wake = async () => {
      window.removeEventListener('pointerdown', wake);
      window.removeEventListener('keydown', wake);
      if (soundPending && await enableSound()) sfx.spawn();
    };
    window.addEventListener('pointerdown', wake);
    window.addEventListener('keydown', wake);
  }
  if (settings.armory === true) setArmory(true);

  // Deep links: ?spar=sword,hatchet (add &series=1 for a series), ?dummy=maul,
  // ?showcase=flail, ?matrix=1, ?cup=1 or ?armory=1 open that mode directly.
  {
    const params = new URLSearchParams(window.location.search);
    const pair = (params.get('spar') ?? '').split(',').map((w) => w.trim().toLowerCase()).filter(Boolean);
    const linkSpar = pair.length === 2 && pair[0] !== pair[1] && SPAR_WEAPONS[pair[0]] && SPAR_WEAPONS[pair[1]] ? pair : null;
    const linkSeries = params.get('series') === '1' || params.get('series') === 'true';
    const linkDummy = SPAR_WEAPONS[params.get('dummy') ?? ''] ? params.get('dummy') : null;
    const linkShowcase = SPAR_WEAPONS[params.get('showcase') ?? ''] ? params.get('showcase') : null;
    const wantsArmory = !!(linkSpar || linkSeries || linkDummy || linkShowcase || params.get('matrix') === '1' || params.get('cup') === '1' || params.get('armory') === '1');
    if (wantsArmory && !armoryMode) setArmory(true);
    const testerOf = (weapon) => armory.find((tester) => tester.spec.weapon === weapon);
    // A link with series=1 starts this fight as a series without changing
    // the saved default.
    if (linkDummy) startDummy(testerOf(linkDummy));
    else if (linkShowcase) startShowcase(testerOf(linkShowcase));
    else if (params.get('matrix') === '1') openMatrix();
    else if (params.get('cup') === '1') openCup();
    else if (linkSpar) startSpar(testerOf(linkSpar[0]), testerOf(linkSpar[1]), { series: linkSeries || sparSeriesDefault });
  }
  booted = true;
  syncUrl();
  syncControlsHeight();
  updatePauseButton();
  updateHud();
  updateRoster();
  requestAnimationFrame(frame);

  // Small debug hook used while developing and handy in the console.
  window.__verdant = {
    get scenario() { return scenario; },
    get people() { return people; },
    get renderer() { return renderer; },
    camera, controls, scene, env, reset,
    get armoryMode() { return armoryMode; },
    get armory() { return armory; },
    setArmory,
    setArmoryAuto,
    triggerArmory,
    get spar() { return sparFight; },
    get sparSeries() { return sparSeriesDefault; },
    setSparSeries,
    rematchSpar,
    startSpar,
    endSpar,
    get showcase() { return showcase; },
    startShowcase,
    endShowcase,
    get dummy() { return dummyFight; },
    get dummyRecords() { return dummyRecords; },
    startDummy,
    endDummy,
    get matrixOpen() { return matrixOpen; },
    get matrix() { return matrixResult; },
    get matrixRuns() { return matrixRuns; },
    get matrixLoading() { return matrixLoading; },
    get matrixSummary() { return matrixResult ? summarizeFightMatrix(matrixResult) : null; },
    setMatrixRuns,
    openMatrix,
    closeMatrix,
    get cupOpen() { return cupOpen; },
    get cup() { return cupResult; },
    get cupLoading() { return cupLoading; },
    openCup,
    closeCup,
    get helpOpen() { return helpOpen; },
    closeHelp,
    /** Send one Armory weapon to test against the straw dummy. */
    setDummyWeapon(weapon) {
      if (!armoryMode) setArmory(true);
      const tester = armory.find((t) => t.spec.weapon === weapon);
      if (!tester) return false;
      return startDummy(tester);
    },
    /** Pose the Showcase for a weapon: 'idle', 'guard' or one of its moves. */
    showcasePose(weapon, pose = 'idle', phase = 55) {
      if (!armoryMode) setArmory(true);
      const tester = armory.find((t) => t.spec.weapon === weapon);
      if (!tester) return false;
      if (!showcase || showcase.tester !== tester) startShowcase(tester);
      if (pose !== 'idle' && pose !== 'guard' && !tester.rig.moveset.includes(pose)) return false;
      showcase.pose = pose;
      showcase.phase = clamp(phase, 0, 100);
      applyShowcasePose();
      updateShowcasePanel();
      updateRoster();
      return true;
    },
    setVillageAuto,
    orderVillageAttack,
    /** Advance the armory bench without waiting for rAF. */
    advanceArmory(seconds = 0.1) {
      const steps = Math.max(1, Math.round(seconds * 60));
      for (let i = 0; i < steps; i++) {
        updateArmory(1 / 60);
        updateFx(1 / 60);
      }
      updateHud();
      updateRoster();
      controls.update();
      renderer.render(scene, camera);
      return { moves: armory.map((t) => `${t.spec.name}:${t.move ?? 'ready'}`), plays: armoryPlays, projectiles: projectiles.length };
    },
    /** Screen position (CSS pixels) of a world point, for click tests. */
    project(x, y, z) {
      scratchVec.set(x, y, z).project(camera);
      return { x: (scratchVec.x * 0.5 + 0.5) * canvas.clientWidth, y: (-scratchVec.y * 0.5 + 0.5) * canvas.clientHeight, z: scratchVec.z };
    },
    /** Advance the simulation and the visuals without waiting for rAF. */
    advance(seconds = 0.1) {
      const steps = Math.max(1, Math.round(seconds / FIXED_STEP));
      for (let i = 0; i < steps; i++) stepScenario(scenario, FIXED_STEP);
      const dt = steps * FIXED_STEP;
      env.update(dt, envTime);
      envTime += dt;
      updatePeople(dt, true);
      updateFx(dt);
      updateLabels();
      updateHud();
      updateRoster();
      controls.update();
      renderer.render(scene, camera);
      return { time: scenario.world.time, alive: scenario.world.agents.filter((a) => a.isAlive).length, heroAlive: scenario.hero.stats.isAlive };
    },
    /** Grab the current WebGL frame as a data URL (for visual checks). */
    capture(scale = 1, quality = 0.82) {
      controls.update();
      renderer.render(scene, camera);
      const source = renderer.domElement;
      const out = document.createElement('canvas');
      out.width = Math.round(source.clientWidth * scale);
      out.height = Math.round(source.clientHeight * scale);
      out.getContext('2d').drawImage(source, 0, 0, out.width, out.height);
      return out.toDataURL('image/jpeg', quality);
    }
  };
}

try {
  boot();
} catch (error) {
  console.error(error);
  const fatal = document.getElementById('fatal');
  if (fatal) {
    fatal.hidden = false;
    fatal.textContent = `The diorama could not start: ${error?.message ?? error}`;
  }
}
