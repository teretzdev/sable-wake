import * as THREE from 'three';
import { EffectComposer } from 'three/addons/postprocessing/EffectComposer.js';
import { RenderPass } from 'three/addons/postprocessing/RenderPass.js';
import { UnrealBloomPass } from 'three/addons/postprocessing/UnrealBloomPass.js';
import { ShaderPass } from 'three/addons/postprocessing/ShaderPass.js';
import { OutputPass } from 'three/addons/postprocessing/OutputPass.js';
import './style.css';
import { GATES, type GateDef, type Zone } from './data/town';
import { PALETTES } from './data/palettes';
import {
  EXCHANGE_AMOUNT,
  EXCHANGE_FEE,
  HINT_PRICE,
  ITEM_BY_ID,
  KEY_COPY_FOR_GATE,
  KEY_KINDS,
  KEY_RECHARGE_PRICE,
  KIND_LABEL,
  SELL_RESOURCE_PRICE,
  SHOPS,
  TONIC_BATCH,
  TONIC_BATCH_COST,
  TONIC_HUM_AT,
  TONIC_PRICE,
  WARD_KINDS,
  ZONE_ORDER,
  isSmallItem,
  moneyLabel,
} from './data/shops';
import { KEY_HINTS, RANK_TITLES, getJobs, type JobDef } from './data/jobs';
import { GATE_POS, HINGE_STAND, KEY_PICKUPS, LANDMARK_POS, SPAWN, cameraBlocked, canStand, groundHeight } from './data/world';
import {
  CHANNEL_SECONDS,
  DOWNED_SECONDS,
  FALL_CURRENCY_LOSS,
  HAZARD_DPS,
  HAZARD_RADIUS,
  KEY_RECHARGE_MINUTES,
  MAX_HEALTH,
  dayNumber,
  formatDayClock,
  formatMMSS,
  gateStatus,
  isDark,
  nextDusk,
  nextStormWindow,
  openStormWindowAt,
  stormWindowAt,
} from './game/clock';
import { buildGateMarkers, buildKeyPickup, type GateMarkerSet, type KeyPickupVisual } from './scene/markers';
import { buildZone, type ZoneWorld } from './scene/world';
import { PlayerRig } from './scene/player';
import { HALL_DIAL, HALL_DOORS, HALL_ORIGIN, HALL_START, INNER_DOOR, buildHingeHall, hallWalkable, hallWorld, type HallDoor } from './scene/hinge';
import {
  APPLAUSE_MAX,
  BACK_DOORS,
  CAPERS,
  CHARITY_COST,
  DIAL_MARKS,
  JAR_CAP,
  LOCK_COOLDOWN_MINUTES,
  LOCK_PLAQUE,
  LOCK_SOCKETS,
  LOCK_WINDOW_SECONDS,
  MAP_ORIGIN,
  ROOM_DOOR,
  ROOM_DOOR_INSIDE,
  ROOM_NAMES,
  ROOM_START,
  SUSPICION_MAX,
  THEATRE_ORIGIN,
  VAT_CHARGES,
  VAT_MINUTES,
  applauseTitle,
  backDoorById,
  isLabRoom,
  mapRoomWalkable,
  roomWorld,
  suspicionTitle,
  theatreWalkable,
  type BackDoorDef,
  type CaperJobDef,
  type CaperStage,
  type DialMark,
  type LabRoom,
} from './data/lab';
import { buildJobMarker, buildMapRoom, buildTheatre, type JobMarker, type MapRoomView } from './scene/lab';
import { renderShop, type ShopJobVM, type ShopViewModel } from './ui/shop';
import { renderHandoff, type HandoffViewModel } from './ui/handoff';
import {
  GUARD_CATCH_RADIUS,
  GUARD_LINGER_SECONDS,
  GUARD_PATROL_SPEED,
  GUARD_SPEED,
  HEAT_CHASE_AT,
  HEAT_COOL_MINUTES,
  HEAT_FINE_RATE,
  HEAT_HANDOFF,
  HEAT_MAX,
  HEAT_STEAL_KEY,
  HEAT_TIMED_CROSS,
  HEAT_UNSTABLE_CROSS,
  HEAT_WARRANT_AT,
  LAW_NAMES,
  SHOP_SAFE_RADIUS,
  WARRANT_GAME_HOURS,
  WARRANT_MINUTES,
  clampHeat,
  heatTitle,
  patrolCount,
} from './game/heat';
import { addItem as addItemTo, hasItemKind, removeItem as removeItemFrom, type Stack } from './game/inventory';
import { jobForDay, shopRankFor, zoneKeyGateFor } from './game/shop';
import {
  keysTurned as keysTurnedIn,
  lockCooldownLeft as lockCooldownLeftIn,
  socketsFilled as socketsFilledIn,
  socketsLoaded as socketsLoadedIn,
} from './game/lock';
import {
  caperAllDone as caperAllDoneFor,
  currentCaper as currentCaperFor,
  jobsDoneCount as jobsDoneCountFor,
  nextCaper as nextCaperFor,
  nextCaperBlockReason as nextCaperBlockReasonFor,
} from './game/capers';
import { vatState as vatStateFor, type VatState } from './game/vat';
import {
  campBuildMecha,
  campCanStart,
  campCommitRaid,
  campCrewMax,
  campNormalizeLoadout,
  createCampState,
  parseCampState,
  type CampState,
} from './game/camp';
import { renderCamp, type CampCrewMember, type CampViewModel } from './ui/camp';
import { drawMinimap } from './ui/minimap';
import { SAVE_VERSION, parseSave, saveToText } from './game/save';
import { LawUnit, moveGuard } from './scene/guards';
import {
  LOOT_META,
  RAID_EXITS,
  RAID_GOALS,
  RAID_OLD_MECHA,
  RAID_PROPS,
  RAID_SPAWNS_FOOT,
  RAID_SPAWNS_MECHA,
  raidBlocked,
  raidCameraBlocked,
  raidZoneAt,
  raidZoneName,
  setOldMechaBlocker,
  type MoveMode,
} from './data/raid';
import {
  HEAVY_EXIT_ID,
  createRaidState,
  heavyExitState,
  raidActionAt,
  raidBoardOld,
  raidBoardParked,
  raidEmitNoise,
  raidEscape,
  raidGoalState,
  raidLeaveMecha,
  raidLootById,
  raidModeLabel,
  raidPhaseLabel,
  raidResultLine,
  raidSecondsLeft,
  raidStartOld,
  raidTakeLoot,
  tickRaid,
  type RaidAction,
  type RaidState,
} from './game/raid';
import { buildRaid } from './scene/raid';

function el<T extends HTMLElement>(sel: string): T {
  const node = document.querySelector<T>(sel);
  if (!node) throw new Error(`Missing element: ${sel}`);
  return node;
}

const sceneEl = el<HTMLDivElement>('#scene');
const minimapEl = el<HTMLCanvasElement>('#minimap');
const zoneName = el<HTMLDivElement>('#zoneName');
const zoneSub = el<HTMLDivElement>('#zoneSub');
const zoneBanner = el<HTMLDivElement>('#zoneBanner');
const bannerTitle = el<HTMLDivElement>('#bannerTitle');
const bannerSub = el<HTMLDivElement>('#bannerSub');
const clockTime = el<HTMLDivElement>('#clockTime');
const clockPhase = el<HTMLDivElement>('#clockPhase');
const healthRow = el<HTMLDivElement>('#healthRow');
const healthFill = el<HTMLElement>('#healthFill');
const healthNum = el<HTMLSpanElement>('#healthNum');
const downedBanner = el<HTMLDivElement>('#downedBanner');
const downedSub = el<HTMLDivElement>('#downedSub');
const heatRow = el<HTMLDivElement>('#heatRow');
const heatFill = el<HTMLElement>('#heatFill');
const heatNum = el<HTMLSpanElement>('#heatNum');
const warrantLine = el<HTMLDivElement>('#warrantLine');
const pauseBtn = el<HTMLButtonElement>('#pauseBtn');
const viewBtn = el<HTMLButtonElement>('#viewBtn');
const moneyEl = el<HTMLDivElement>('#money');
const bagEl = el<HTMLDivElement>('#bag');
const bagCount = el<HTMLSpanElement>('#bagCount');
const gatesEl = el<HTMLDivElement>('#gates');
const gatesTitle = el<HTMLHeadingElement>('#gatesTitle');
const logEl = el<HTMLDivElement>('#log');
const promptEl = el<HTMLDivElement>('#prompt');
const promptText = el<HTMLSpanElement>('#promptText');
const promptExtra = el<HTMLSpanElement>('#promptExtra');
const promptBar = el<HTMLDivElement>('#promptBar');
const promptFill = el<HTMLElement>('#promptFill');
const shopOverlay = el<HTMLDivElement>('#shopOverlay');
const shopCard = el<HTMLDivElement>('#shopCard');
const handoffOverlay = el<HTMLDivElement>('#handoffOverlay');
const handoffCard = el<HTMLDivElement>('#handoffCard');
const campOverlay = el<HTMLDivElement>('#campOverlay');
const campCard = el<HTMLDivElement>('#campCard');
const campBtn = el<HTMLButtonElement>('#campBtn');
const partyEl = el<HTMLDivElement>('#party');
const partyCount = el<HTMLSpanElement>('#partyCount');
const labHud = el<HTMLDivElement>('#labHud');
const applauseHint = el<HTMLSpanElement>('#applauseHint');
const loadingEl = document.querySelector<HTMLDivElement>('#loading');

const state = {
  zone: 'modern' as Zone,
  inHinge: true, // true = Hinge Hall interior; false = town
  raid: null as RaidState | null, // active raid slice, or null in town / Hinge
  campOpen: false, // Crawler camp / prepare overlay
  camp: createCampState() as CampState,
  dialZone: 'modern' as Zone, // Room Dial setting (H4)
  elapsed: 30, // game minutes since start of day 1 (Day 1 starts at 30:00)
  speed: 1,
  paused: false,
  currencies: { modern: 150, scifi: 150, fantasy: 150 } as Record<Zone, number>,
  bag: [] as Stack[],
  shopOpen: false,
  handoffOpen: false,
  handoffGateId: null as string | null,
  handoffPending: null as { id: string; itemId: string; gateId: string; to: string } | null,
  channel: null as { gateId: string; left: number } | null,
  health: MAX_HEALTH,
  downed: null as { left: number } | null,
  hazardHit: null as string | null, // unstable gate id whose hazard is hurting the player now
  // Rule R8 — heat per zone, cross-zone warrant, and the active chase.
  heat: { modern: 0, scifi: 0, fantasy: 0 } as Record<Zone, number>,
  heatCool: { modern: 0, scifi: 0, fantasy: 0 } as Record<Zone, number>,
  warrantUntil: 0, // game minute when the cross-zone warrant ends
  chase: null as { zone: Zone; guard: number; linger: number } | null,
  keyReadyAt: {} as Record<string, number>, // key item id -> game minute when it is charged again
  day: 1,
  jobsDone: { modern: 0, scifi: 0, fantasy: 0 } as Record<Zone, number>,
  activeJob: { modern: null, scifi: null, fantasy: null } as Record<Zone, string | null>,
  completedJobIds: [] as string[],
  keyHintLevel: { modern: 0, scifi: 0, fantasy: 0 } as Record<Zone, number>,
  gateHint: { modern: '', scifi: '', fantasy: '' } as Record<Zone, string>,
  // The Hinge lab: active room, Room Dial mark, and evil-plan state (planning/13-evil-lab.md).
  room: 'hall' as 'hall' | LabRoom,
  dialMark: 'modern' as DialMark,
  applause: 0,
  jars: 0,
  suspicion: { modern: 0, scifi: 0, fantasy: 0 } as Record<Zone, number>,
  askedThisCaper: { modern: false, scifi: false, fantasy: false } as Record<Zone, boolean>,
  caper: 'idle' as CaperStage,
  caperIndex: 0,
  caperJobs: { modern: false, scifi: false, fantasy: false } as Record<Zone, boolean>,
  // Caper loot and Marrow Tonic (Caper 2, The Family Recipe).
  voucher: false, // Kestrel static voucher from Caper 1 (jammer part)
  jammer: false, // Null Choir jammer built from copper wire + voucher
  nightJar: false, // Night Jar filled with 1 storm charge
  tonicRecipe: false,
  tonicBottles: 0,
  tonicDoses: 0, // bottles sold or given, in any layer
  tonicHummed: false, // true when the 10th bottle hums
  patentParts: 0, // three-part Kestrel patent (0-3)
  backDoors: [] as string[], // earned back-door tags
  backDoorTag: '', // tag selected at the Hall back door
  // Room Dial Lock (prompt 12): sockets loaded, phase keys turned, timer and cooldown.
  lockSockets: { modern: false, scifi: false, fantasy: false } as Record<Zone, boolean>,
  lockKeys: { modern: false, scifi: false, fantasy: false } as Record<Zone, boolean>,
  lockTimer: 0, // real seconds left after the first phase key
  lockCooldownUntil: 0, // game minute when the cooldown ends
  lockLastZone: null as Zone | null,
  lockSolved: false,
  vatReadyAt: null as number | null,
  colossus: false,
  log: [] as string[],
};

let uiDirty = true;

// ----- Renderer and scene -----
const renderer = new THREE.WebGLRenderer({ antialias: true, powerPreference: 'high-performance' });
const gl = renderer.getContext();
const dbgInfo = gl.getExtension('WEBGL_debug_renderer_info');
const gpuName = dbgInfo ? String(gl.getParameter(dbgInfo.UNMASKED_RENDERER_WEBGL)) : '';
// Software WebGL (no GPU) gets a cheaper path so the test browser stays usable.
const softwareGL = /swiftshader|llvmpipe|software/i.test(gpuName);
renderer.setPixelRatio(softwareGL ? 1 : Math.min(window.devicePixelRatio, 2));
renderer.setSize(sceneEl.clientWidth || 1280, sceneEl.clientHeight || 720);
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1;
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = softwareGL ? THREE.PCFShadowMap : THREE.PCFSoftShadowMap;
sceneEl.appendChild(renderer.domElement);

const scene = new THREE.Scene();
scene.fog = new THREE.FogExp2(0x000000, 0.004);

const camera = new THREE.PerspectiveCamera(52, (sceneEl.clientWidth || 1280) / (sceneEl.clientHeight || 720), 0.2, 900);

const composer = new EffectComposer(
  renderer,
  new THREE.WebGLRenderTarget(sceneEl.clientWidth || 1280, sceneEl.clientHeight || 720, {
    type: THREE.HalfFloatType,
    samples: softwareGL ? 0 : 4,
  }),
);
composer.setSize(sceneEl.clientWidth || 1280, sceneEl.clientHeight || 720);
composer.addPass(new RenderPass(scene, camera));
const bloomPass = new UnrealBloomPass(new THREE.Vector2(sceneEl.clientWidth || 1280, sceneEl.clientHeight || 720), 0.4, 0.5, 0.7);
composer.addPass(bloomPass);
// Color grade and vignette in linear space, before tone mapping.
const GradeShader = {
  uniforms: {
    tDiffuse: { value: null as THREE.Texture | null },
    uTint: { value: new THREE.Color(1, 1, 1) },
    uSaturation: { value: 1.08 },
    uContrast: { value: 1.05 },
    uVignette: { value: 0.3 },
  },
  vertexShader: /* glsl */ `
    varying vec2 vUv;
    void main() {
      vUv = uv;
      gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0);
    }
  `,
  fragmentShader: /* glsl */ `
    uniform sampler2D tDiffuse;
    uniform vec3 uTint;
    uniform float uSaturation;
    uniform float uContrast;
    uniform float uVignette;
    varying vec2 vUv;
    void main() {
      vec4 src = texture2D(tDiffuse, vUv);
      vec3 col = src.rgb;
      float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
      col = mix(vec3(l), col, uSaturation);
      col = max(vec3(0.0), (col - 0.18) * uContrast + 0.18);
      col *= uTint;
      vec2 q = vUv - 0.5;
      float v = smoothstep(0.32, 0.86, length(q * vec2(1.05, 1.15)));
      col *= 1.0 - uVignette * v;
      gl_FragColor = vec4(col, src.a);
    }
  `,
};
const gradePass = new ShaderPass(GradeShader);
composer.addPass(gradePass);
composer.addPass(new OutputPass());

// Build the three zone skins on the same town shape (R1, W5).
const shadowSize = softwareGL ? 1024 : 2048;
const zoneWorlds: Record<Zone, ZoneWorld> = {
  modern: buildZone('modern', shadowSize),
  scifi: buildZone('scifi', shadowSize),
  fantasy: buildZone('fantasy', shadowSize),
};
for (const z of ZONE_ORDER) {
  zoneWorlds[z].group.visible = z === 'modern';
  scene.add(zoneWorlds[z].group);
}

// 3D markers for keyed and unstable gates, and the three key pickups.
const gateMarkers: Record<Zone, GateMarkerSet> = {
  modern: buildGateMarkers('modern'),
  scifi: buildGateMarkers('scifi'),
  fantasy: buildGateMarkers('fantasy'),
};
for (const z of ZONE_ORDER) zoneWorlds[z].group.add(gateMarkers[z].group);

const pickupVisuals: KeyPickupVisual[] = KEY_PICKUPS.map((p) => {
  const visual = buildKeyPickup(p);
  zoneWorlds[p.zone].group.add(visual.group);
  return visual;
});

const player = new PlayerRig(scene, SPAWN.x, SPAWN.z);

// Rule R8: two patrol routes in the town shape (same in all three layers, R1). Two guards by day, one by night (R29).
const PATROL_ROUTES: Array<Array<{ x: number; z: number }>> = [
  [
    { x: GATE_POS.B01.x + 1.2, z: GATE_POS.B01.z + 1.2 },
    { x: SPAWN.x + 1.2, z: SPAWN.z + 1.2 },
    { x: LANDMARK_POS.shop.x - 1.8, z: LANDMARK_POS.shop.z + 2.4 },
  ],
  [
    { x: LANDMARK_POS.shop.x + 1.8, z: LANDMARK_POS.shop.z + 2.4 },
    { x: SPAWN.x - 1.2, z: SPAWN.z + 1.2 },
    { x: GATE_POS.B01.x - 1.2, z: GATE_POS.B01.z + 1.2 },
  ],
];
const guardSets: Record<Zone, LawUnit[]> = {
  modern: PATROL_ROUTES.map((r) => new LawUnit('modern', r[0].x, r[0].z)),
  scifi: PATROL_ROUTES.map((r) => new LawUnit('scifi', r[0].x, r[0].z)),
  fantasy: PATROL_ROUTES.map((r) => new LawUnit('fantasy', r[0].x, r[0].z)),
};
for (const z of ZONE_ORDER) for (const u of guardSets[z]) scene.add(u.group);
const hinge = buildHingeHall();
scene.add(hinge.group);

// The Hinge lab rooms sit in their own spaces, far from the Hall and the town.
const mapRoom = buildMapRoom();
mapRoom.group.visible = false;
scene.add(mapRoom.group);
const theatre = buildTheatre();
theatre.group.visible = false;
scene.add(theatre.group);

// The greybox depot map for the first raid slice.
const raidView = buildRaid();
raidView.group.visible = false;
scene.add(raidView.group);

// Caper job markers in the town (one per caper job, in its layer skin).
const jobMarkers: Array<{ caperIndex: number; marker: JobMarker; job: CaperJobDef }> = CAPERS.flatMap((caper, ci) =>
  caper.jobs.map((job) => {
    const marker = buildJobMarker(job, caper.markerTag);
    marker.group.position.set(job.x, groundHeight(job.x, job.z), job.z);
    zoneWorlds[job.zone].group.add(marker.group);
    return { caperIndex: ci, marker, job };
  }),
);

function resize(): void {
  const w = sceneEl.clientWidth;
  const h = sceneEl.clientHeight;
  if (w === 0 || h === 0) return;
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
  renderer.setSize(w, h);
  composer.setSize(w, h);
}
window.addEventListener('resize', resize);

// ----- Game helpers -----
function addLog(msg: string): void {
  state.log.push(msg);
  if (state.log.length > 30) state.log.shift();
  uiDirty = true;
}

// Thin wrappers: the rules live in ./game/inventory.ts.
function playerHas(kind: string): boolean {
  return hasItemKind(state.bag, kind, ITEM_BY_ID);
}

function addItem(id: string): boolean {
  return addItemTo(state.bag, id);
}

function removeItem(id: string): void {
  removeItemFrom(state.bag, id);
}

// ----- Shop ranks and jobs (rules in ./game/shop.ts) -----
function shopRank(zone: Zone): 1 | 2 | 3 {
  return shopRankFor(state.jobsDone[zone]);
}

function zoneKeyGate(zone: Zone): GateDef | undefined {
  return zoneKeyGateFor(zone);
}

function jobFor(zone: Zone, id: string): JobDef | undefined {
  return jobForDay(zone, id, state.day);
}

// ----- Party link for the two-tab hand-off test (R12) -----
const PARTY_CHANNEL = 'breachline-party-v1';
const PEER_TTL_MS = 4000;
const PRESENCE_MS = 200;
const clientId = Math.random().toString(36).slice(2, 10) + Date.now().toString(36).slice(-4);
const joinedAt = (() => {
  try {
    const saved = Number(sessionStorage.getItem('breachline.joinedAt'));
    if (saved > 0) return saved;
    const now = Date.now();
    sessionStorage.setItem('breachline.joinedAt', String(now));
    return now;
  } catch {
    return Date.now();
  }
})();

interface PeerInfo {
  id: string;
  joinedAt: number;
  hidden: boolean;
  zone: Zone;
  gateId: string | null;
  elapsed: number;
  speed: number;
  paused: boolean;
  seen: number;
}

const peers = new Map<string, PeerInfo>();
let partyChannel: BroadcastChannel | null = null;
let lastPartySig = '';
let lastOwnGateId: string | null = null;

function postParty(msg: unknown): void {
  try {
    partyChannel?.postMessage(msg);
  } catch {
    /* channel closed */
  }
}

function gateOther(g: GateDef): Zone {
  return g.link[0] === state.zone ? g.link[1] : g.link[0];
}

function isAtGate(g: GateDef): boolean {
  const p = GATE_POS[g.id];
  return Math.hypot(player.x - p.x, player.z - p.z) <= 4.4;
}

function timedGateAtPlayer(): GateDef | null {
  if (state.raid) return null;
  for (const g of GATES) {
    if (g.kind !== 'timed' || !g.link.includes(state.zone)) continue;
    if (isAtGate(g)) return g;
  }
  return null;
}

function sendPresence(reply = false): void {
  if (!partyChannel) return;
  postParty({
    type: 'presence',
    from: clientId,
    reply,
    joinedAt,
    hidden: document.hidden,
    zone: state.zone,
    gateId: timedGateAtPlayer()?.id ?? null,
    elapsed: state.elapsed,
    speed: state.speed,
    paused: state.paused,
    ts: Date.now(),
  });
}

// R29: one shared clock. The active (visible) tab leads; if several are visible, the oldest tab leads.
function leaderId(): string {
  const all = [
    { id: clientId, joinedAt, hidden: document.hidden },
    ...[...peers.values()].map((p) => ({ id: p.id, joinedAt: p.joinedAt, hidden: p.hidden })),
  ];
  all.sort((a, b) => Number(a.hidden) - Number(b.hidden) || a.joinedAt - b.joinedAt || a.id.localeCompare(b.id));
  return all[0].id;
}

function partySignature(): string {
  return [...peers.values()]
    .sort((a, b) => a.id.localeCompare(b.id))
    .map((p) => `${p.id}:${p.zone}:${p.gateId ?? '-'}`)
    .join('|');
}

function prunePeers(): boolean {
  const now = Date.now();
  let changed = false;
  for (const [id, p] of peers) {
    if (now - p.seen <= PEER_TTL_MS) continue;
    peers.delete(id);
    changed = true;
    addLog(`Partner tab left (${PALETTES[p.zone].title}).`);
  }
  return changed;
}

function onPartyMessage(ev: MessageEvent): void {
  const m = ev.data as Record<string, unknown> | null;
  if (!m || typeof m !== 'object') return;
  const from = typeof m.from === 'string' ? m.from : '';
  if (!from || from === clientId) return;
  if (m.type === 'presence') {
    if (typeof m.zone !== 'string' || !ZONE_ORDER.includes(m.zone as Zone)) return;
    const prev = peers.get(from);
    const p: PeerInfo = {
      id: from,
      joinedAt: Number(m.joinedAt) || 0,
      hidden: !!m.hidden,
      zone: m.zone as Zone,
      gateId: typeof m.gateId === 'string' ? m.gateId : null,
      elapsed: Number(m.elapsed) || 0,
      speed: Number(m.speed) || 1,
      paused: !!m.paused,
      seen: Date.now(),
    };
    peers.set(from, p);
    if (!prev) {
      addLog(`Partner tab connected: ${PALETTES[p.zone].title} (R12 test).`);
      sendPresence(true);
    }
    // Reply to each fresh presence with a marked reply. This keeps both tabs paired
    // even when a hidden tab's timers are paused or throttled by the browser.
    if (!m.reply) sendPresence(true);
    const lead = leaderId();
    if (lead !== clientId && from === lead) {
      // Follow the lead tab's shared clock so gate windows match in both zones (R14, R29).
      state.elapsed = p.elapsed;
      state.speed = p.speed;
      state.paused = p.paused;
    }
    const sig = partySignature();
    if (sig !== lastPartySig) {
      lastPartySig = sig;
      uiDirty = true;
    }
    if (state.handoffOpen && (!prev || prev.zone !== p.zone || prev.gateId !== p.gateId)) refreshHud();
  } else if (m.type === 'bye') {
    const prev = peers.get(from);
    if (!prev) return;
    peers.delete(from);
    lastPartySig = '';
    addLog(`Partner tab left (${PALETTES[prev.zone].title}).`);
    uiDirty = true;
    if (state.handoffOpen) refreshHud();
  } else if (m.type === 'handoff-offer') {
    if (m.to !== clientId) return;
    handleHandoffOffer({
      id: String(m.id ?? ''),
      from,
      gateId: String(m.gateId ?? ''),
      itemId: String(m.itemId ?? ''),
    });
  } else if (m.type === 'handoff-result') {
    if (m.to !== clientId) return;
    handleHandoffResult({ id: String(m.id ?? ''), ok: !!m.ok, reason: String(m.reason ?? '') });
  }
}

function initParty(): void {
  if (typeof BroadcastChannel === 'undefined') {
    addLog('This browser has no BroadcastChannel. Two-tab hand-off is off.');
    return;
  }
  partyChannel = new BroadcastChannel(PARTY_CHANNEL);
  partyChannel.onmessage = onPartyMessage;
  window.addEventListener('beforeunload', () => postParty({ type: 'bye', from: clientId }));
  document.addEventListener('visibilitychange', () => sendPresence());
  sendPresence();
  window.setInterval(() => {
    if (prunePeers()) {
      lastPartySig = '';
      uiDirty = true;
      if (state.handoffOpen) refreshHud();
    }
    sendPresence();
  }, PRESENCE_MS);
}

// ----- Gate readiness (R11, R15, R16) -----
interface GateReadiness {
  open: boolean;
  ready: boolean; // open and the key/ward requirement is met
  status: string;
}

function hasItemId(id: string | undefined): boolean {
  return !!id && state.bag.some((s) => s.id === id && s.qty > 0);
}

// A key copy works as a spare key for the same gate (rank 2 stock).
function gateKeyInBag(g: GateDef): string | null {
  if (!g.keyItem) return null;
  if (hasItemId(g.keyItem)) return g.keyItem;
  const copyId = KEY_COPY_FOR_GATE[g.id];
  return copyId && hasItemId(copyId) ? copyId : null;
}

function hasGateKey(g: GateDef): boolean {
  return !!gateKeyInBag(g);
}

function gateKeyName(g: GateDef): string {
  const id = gateKeyInBag(g);
  if (id) return ITEM_BY_ID[id].name;
  return KEY_KINDS[g.keyItem ?? ''] ?? 'key';
}

function keyCooldownLeft(g: GateDef): number {
  if (!g.keyItem) return 0;
  return Math.max(0, (state.keyReadyAt[g.keyItem] ?? 0) - state.elapsed);
}

function hasWard(g: GateDef): boolean {
  if (!g.ward) return true;
  return state.bag.some((s) => s.qty > 0 && s.id === g.ward);
}

function wardShopWhere(g: GateDef): string {
  const item = g.ward ? ITEM_BY_ID[g.ward] : undefined;
  return item ? `sold at the Market shop in ${PALETTES[item.zone].title}` : 'sold at the Market shop';
}

function keyWhere(g: GateDef): string {
  return KEY_PICKUPS.find((p) => p.id === g.keyItem)?.source ?? 'its landmark';
}

// R16: an unstable gate's hazard hurts in its own zone near the gate, unless the ward is in the bag.
function hazardExposure(): GateDef | null {
  if (state.downed || state.shopOpen || state.inHinge) return null;
  for (const g of GATES) {
    if (g.kind !== 'unstable' || !g.hazard || !g.hazardZone) continue;
    if (g.hazardZone !== state.zone || hasWard(g)) continue;
    const p = GATE_POS[g.id];
    if (Math.hypot(player.x - p.x, player.z - p.z) <= HAZARD_RADIUS) return g;
  }
  return null;
}

function goDown(g: GateDef): void {
  if (state.downed) return;
  state.health = 0;
  state.channel = null;
  if (state.handoffOpen) closeHandoff();
  state.downed = { left: DOWNED_SECONDS };
  player.setDowned(true);
  addLog(`You are downed by ${g.hazard}. No teammate nearby: you wake at the shop in ${DOWNED_SECONDS} s (R19–R20).`);
  refreshHud();
}

// R20: wake at the breacher shop of the zone where you fell. Keep the bag, lose 10% of that zone's money.
function wakeAtShop(): void {
  const zone = state.zone;
  const loss = Math.floor(state.currencies[zone] * FALL_CURRENCY_LOSS);
  state.currencies[zone] -= loss;
  state.downed = null;
  state.hazardHit = null;
  state.channel = null;
  state.health = MAX_HEALTH;
  player.setDowned(false);
  player.placeAt(LANDMARK_POS.shop.x, LANDMARK_POS.shop.z + 2.2);
  addLog(
    `You wake at ${SHOPS[zone].name} in ${PALETTES[zone].title}. Lost ${moneyLabel(zone, loss)} (10%) and kept your bag (R20).`,
  );
  refreshHud();
}

// ----- Rule R8: local heat, chases, guards, and the cross-zone warrant -----
function warrantActive(): boolean {
  return state.warrantUntil > 0 && state.elapsed < state.warrantUntil;
}

// R22: a breacher shop and its doorstep are a safe spot. Guards will not enter.
function inSafeSpot(): boolean {
  if (state.shopOpen) return true;
  return !state.inHinge && Math.hypot(player.x - LANDMARK_POS.shop.x, player.z - LANDMARK_POS.shop.z) <= SHOP_SAFE_RADIUS;
}

function hideGuards(): void {
  for (const z of ZONE_ORDER) for (const u of guardSets[z]) u.setActive(false);
}

function endChase(reason: string): void {
  if (!state.chase) return;
  state.chase = null;
  for (const z of ZONE_ORDER) for (const u of guardSets[z]) u.setAlert(false);
  if (reason) addLog(reason);
}

// R8: heat is local to the zone. At 5 (Crackdown) the law posts a cross-zone warrant for 8 game hours.
function addHeat(zone: Zone, delta: number, reason: string): void {
  const before = state.heat[zone];
  const after = clampHeat(before + delta);
  if (after !== before) {
    state.heat[zone] = after;
    state.heatCool[zone] = 0;
    addLog(`Heat in ${PALETTES[zone].title}: ${after} / ${HEAT_MAX} (${heatTitle(after)}) — ${reason}.`);
    if (after >= HEAT_CHASE_AT && before < HEAT_CHASE_AT) {
      addLog(`${LAW_NAMES[zone]} take notice. At ${HEAT_CHASE_AT} / ${HEAT_MAX} they start a chase (R8).`);
    }
  }
  // Another offence at heat 5 posts a new warrant once the old one has run out.
  if (after >= HEAT_WARRANT_AT && !warrantActive()) {
    state.warrantUntil = state.elapsed + WARRANT_MINUTES;
    addLog(`Cross-zone warrant posted: the law hunts you in all three zones for ${WARRANT_GAME_HOURS} game hours (R8).`);
  }
  if (after !== before) refreshHud();
}

// R8: heat cools over time. It pauses inside a safe shop (R22) and while a chase is on.
function tickHeat(dtMinutes: number): void {
  for (const z of ZONE_ORDER) {
    if (state.heat[z] <= 0) continue;
    if (z === state.zone) {
      if (state.inHinge || inSafeSpot() || state.downed) continue;
      if (state.chase && state.chase.zone === z) continue;
    }
    state.heatCool[z] += dtMinutes;
    if (state.heatCool[z] < HEAT_COOL_MINUTES) continue;
    const steps = Math.floor(state.heatCool[z] / HEAT_COOL_MINUTES);
    state.heatCool[z] -= steps * HEAT_COOL_MINUTES;
    const before = state.heat[z];
    state.heat[z] = clampHeat(before - steps);
    if (state.heat[z] !== before) {
      addLog(`Heat cools in ${PALETTES[z].title}: ${state.heat[z]} / ${HEAT_MAX} (${heatTitle(state.heat[z])}).`);
    }
  }
  if (state.warrantUntil > 0 && state.elapsed >= state.warrantUntil) {
    state.warrantUntil = 0;
    addLog('The cross-zone warrant has expired (8 game hours, R8).');
  }
}

// Caught: fine (20% of the zone's money, guess), heat −1, and you are put at the shop door (R22).
function caughtByLaw(zone: Zone): void {
  const fine = Math.floor(state.currencies[zone] * HEAT_FINE_RATE);
  state.currencies[zone] -= fine;
  state.heat[zone] = clampHeat(state.heat[zone] - 1);
  state.heatCool[zone] = 0;
  state.channel = null;
  if (state.handoffOpen) closeHandoff();
  player.placeAt(LANDMARK_POS.shop.x, LANDMARK_POS.shop.z + 2.2);
  addLog(
    `Caught by the ${LAW_NAMES[zone]}. Fine ${moneyLabel(zone, fine)} (${Math.round(HEAT_FINE_RATE * 100)}%) and heat −1. You are at ${SHOPS[zone].name} (R8, R22).`,
  );
  endChase('');
  refreshHud();
}

// One unit per patrol slot: 2 by day, 1 at night (R29). A chase starts at heat 3 (Wanted) or during a warrant.
// A safe shop pauses the chase (R22): the guard gives up after GUARD_LINGER_SECONDS. Crossing zones ends the chase (R8).
function updateGuards(dt: number): void {
  if (state.inHinge) return;
  const zone = state.zone;
  const active = patrolCount(isDark(state.elapsed));
  const units = guardSets[zone];
  const warrant = warrantActive();
  if (state.chase && state.chase.zone !== zone) {
    const left = state.chase.zone;
    endChase(`You left ${PALETTES[left].title}. The chase ends (R8).`);
  }
  // The warrant has run out and local heat is under Wanted: the chase stops.
  if (state.chase && state.chase.zone === zone && !warrant && state.heat[zone] < HEAT_CHASE_AT) {
    endChase('The law loses interest. The chase ends (R8).');
  }
  if (!state.chase && !inSafeSpot() && !state.downed && (warrant || state.heat[zone] >= HEAT_CHASE_AT)) {
    let best = -1;
    let bestD = Infinity;
    for (let i = 0; i < active; i++) {
      const d = Math.hypot(units[i].x - player.x, units[i].z - player.z);
      if (d < bestD) {
        bestD = d;
        best = i;
      }
    }
    if (best >= 0) {
      state.chase = { zone, guard: best, linger: 0 };
      addLog(
        `A chase starts in ${PALETTES[zone].title}: the ${LAW_NAMES[zone]} want you (${
          warrant ? 'cross-zone warrant' : `heat ${state.heat[zone]} / ${HEAT_MAX}`
        }). Reach ${SHOPS[zone].name} or leave the zone (R8, R22).`,
      );
    }
  }
  if (state.chase && inSafeSpot()) {
    state.chase.linger += dt;
    if (state.chase.linger >= GUARD_LINGER_SECONDS) {
      endChase('The law gives up and goes back to patrol.');
    }
  }
  const chaseHere = state.chase !== null && state.chase.zone === zone;
  for (let i = 0; i < units.length; i++) {
    const u = units[i];
    if (i >= active) {
      u.setActive(false);
      continue;
    }
    u.setActive(true);
    if (chaseHere && state.chase!.guard === i) {
      u.setAlert(true);
      if (inSafeSpot() || state.downed) {
        u.rest(dt);
        u.turnTo(player.x, player.z, dt);
        u.syncMesh();
        continue;
      }
      const dist = Math.hypot(player.x - u.x, player.z - u.z);
      if (dist <= GUARD_CATCH_RADIUS) {
        caughtByLaw(zone);
        return;
      }
      moveGuard(u, player.x, player.z, GUARD_SPEED, dt);
    } else {
      u.setAlert(false);
      const route = PATROL_ROUTES[i];
      if (Math.hypot(route[u.wp].x - u.x, route[u.wp].z - u.z) < 1.1) u.wp = (u.wp + 1) % route.length;
      const next = route[u.wp];
      moveGuard(u, next.x, next.z, GUARD_PATROL_SPEED, dt);
    }
  }
}

function gateReadiness(g: GateDef): GateReadiness {
  if (g.kind === 'timed') {
    const st = gateStatus(g, state.elapsed);
    return st.open
      ? { open: true, ready: true, status: `OPEN · ${formatMMSS(st.remaining)} left` }
      : { open: false, ready: false, status: `opens in ${formatMMSS(st.nextIn)}` };
  }
  if (g.kind === 'keyed') {
    const keyName = KEY_KINDS[g.keyItem ?? ''] ?? 'key';
    if (!hasGateKey(g)) return { open: false, ready: false, status: `sealed · needs ${keyName}` };
    const left = keyCooldownLeft(g);
    if (left > 0) return { open: false, ready: false, status: `key recharging · ${formatMMSS(left)}` };
    return { open: true, ready: true, status: `READY · key: ${gateKeyName(g)}` };
  }
  if (g.kind === 'unstable') {
    const wardName = WARD_KINDS[g.ward ?? ''] ?? 'ward';
    if (!hasWard(g)) {
      return { open: true, ready: false, status: `ALWAYS OPEN · hazard: ${g.hazard} · needs ${wardName} (${HAZARD_DPS} health/s)` };
    }
    return { open: true, ready: true, status: `ALWAYS OPEN · ward ready (${g.hazard})` };
  }
  return { open: false, ready: false, status: 'crew gate · not in this build' };
}

function shopVm(): ShopViewModel {
  const zone = state.zone;
  const jobs: ShopJobVM[] = getJobs(zone, state.day).map((job) => ({
    id: job.id,
    kind: job.kind,
    gateId: job.gateId,
    gateName: job.gateName,
    title: job.title,
    desc: job.desc,
    reward: job.reward,
    status: state.activeJob[zone] === job.id ? 'active' : state.completedJobIds.includes(job.id) ? 'done' : 'open',
  }));
  const keyGate = zoneKeyGate(zone);
  return {
    zone,
    currencies: state.currencies,
    bag: state.bag,
    day: state.day,
    jobsDone: state.jobsDone[zone],
    activeJobId: state.activeJob[zone],
    jobs,
    keyHintLevel: state.keyHintLevel[zone],
    gateHint: state.gateHint[zone],
    keyRecharge: { left: keyGate ? keyCooldownLeft(keyGate) : 0 },
    zoneKeyName: keyGate?.keyItem ? (KEY_KINDS[keyGate.keyItem] ?? 'zone key') : 'zone key',
    tonic: {
      recipe: state.tonicRecipe,
      bottles: state.tonicBottles,
      doses: state.tonicDoses,
      hummed: state.tonicHummed,
    },
    suspicion: state.suspicion[zone],
    suspicionLabel: suspicionTitle(state.suspicion[zone]),
  };
}

function partyHtml(): string {
  const ownGate = timedGateAtPlayer();
  const rows: string[] = [
    `<div class="party-row"><div><strong>You</strong> · ${
      state.inHinge ? (state.room === 'hall' ? 'The Hinge' : `The Hinge · ${ROOM_NAMES[state.room]}`) : PALETTES[state.zone].title
    }</div><div class="party-state">${
      state.inHinge
        ? state.room === 'hall'
          ? 'in the Hinge Hall'
          : `in the ${ROOM_NAMES[state.room]}`
        : ownGate
          ? `at ${ownGate.id} ${ownGate.name}`
          : 'not at a timed gate'
    }</div></div>`,
  ];
  const list = [...peers.values()].sort((a, b) => b.seen - a.seen);
  for (const p of list) {
    const g = p.gateId ? GATES.find((x) => x.id === p.gateId) : undefined;
    const ready =
      !!g && g.kind === 'timed' && g.link.includes(state.zone) && gateOther(g) === p.zone && gateStatus(g, state.elapsed).open;
    rows.push(
      `<div class="party-row${ready ? ' ready' : ''}"><div><strong>Partner</strong> · ${PALETTES[p.zone].title}</div><div class="party-state">${
        g ? `at ${g.id} ${g.name}${ready ? ' · hand-off ready' : ''}` : 'not at a timed gate'
      }</div></div>`,
    );
  }
  if (list.length === 0) {
    const hints = ZONE_ORDER.filter((z) => z !== state.zone)
      .map((z) => `?zone=${z}`)
      .join(' or ');
    rows.push(`<p class="party-note">No partner tab. Open this page in a second tab with ${hints} for the R12 hand-off test.</p>`);
  }
  return rows.join('');
}

function refreshHud(): void {
  if (state.raid) {
    refreshRaidHud();
    return;
  }
  campBtn.classList.remove('hidden');
  zoneBanner.classList.remove('catch-flash');
  const pal = PALETTES[state.zone];
  if (state.inHinge) {
    const roomTitle = state.room === 'hall' ? 'THE HINGE' : ROOM_NAMES[state.room].toUpperCase();
    zoneName.textContent = roomTitle;
    zoneSub.textContent =
      state.room === 'hall'
        ? 'Hinge Hall · old Marrow Ironworks'
        : state.room === 'map'
          ? 'The Hinge lab · plot the next caper'
          : "The Hinge lab · Mother's vat";
    bannerTitle.textContent = roomTitle;
    bannerSub.textContent = state.room === 'hall' ? 'Hinge Hall · Doctor Marrow' : `The Hinge · ${ROOM_NAMES[state.room]}`;
  } else {
    zoneName.textContent = pal.title;
    zoneSub.textContent = pal.subtitle;
    bannerTitle.textContent = pal.title;
    bannerSub.textContent = pal.subtitle;
  }
  const purseZone = state.inHinge ? state.dialZone : state.zone;
  moneyEl.innerHTML = ZONE_ORDER.map(
    (z) =>
      `<div class="money-row${z === purseZone ? ' current' : ''}"><span class="money-zone">${PALETTES[z].title}</span><span>${moneyLabel(
        z,
        state.currencies[z],
      )}</span></div>`,
  ).join('');
  bagCount.textContent = `${state.bag.length} / 8`;
  const slots: string[] = [];
  for (let i = 0; i < 8; i++) {
    const s = state.bag[i];
    if (s) {
      const it = ITEM_BY_ID[s.id];
      slots.push(
        `<div class="slot" title="${it.desc.replace(/"/g, '&quot;')}"><span class="slot-name">${it.name}${
          s.qty > 1 ? ` ×${s.qty}` : ''
        }</span><span class="slot-kind">${KIND_LABEL[it.kind]}</span></div>`,
      );
    } else {
      slots.push('<div class="slot empty">—</div>');
    }
  }
  bagEl.innerHTML = slots.join('');
  logEl.innerHTML = state.log
    .slice(-7)
    .reverse()
    .map((l) => `<div class="log-line">${l.replace(/&/g, '&amp;').replace(/</g, '&lt;')}</div>`)
    .join('');
  const live = [...peers.values()];
  partyCount.textContent = `${live.length + 1} tab${live.length === 0 ? '' : 's'}`;
  partyEl.innerHTML = partyHtml();
  if (state.shopOpen) renderShop(shopCard, shopVm());
  if (state.handoffOpen) refreshHandoffUi();
  if (state.campOpen) renderCamp(campCard, campVm());
  const selBack = selectedBackDoor();
  hinge.setBackDoor(selBack?.tag ?? '', PALETTES[state.dialZone].title, !!selBack);
  hinge.setLock(state.lockSockets, state.lockKeys, state.lockSolved);
}

let lastSkyKey = '';

// Background, fog, and sky follow the day half. The Sci-fi layer is always dark blue.
// A layer's 6-minute storm window (13-evil-lab) darkens the picture and shifts the grade.
function applySky(zone: Zone, dark: boolean, storm = false): void {
  const a = zoneWorlds[zone].atmosphere;
  const night = dark && zone !== 'scifi';
  if (!(scene.background instanceof THREE.Color)) scene.background = new THREE.Color();
  (scene.background as THREE.Color).setHex(night ? a.nightBackground : a.background);
  const fog = scene.fog as THREE.FogExp2;
  fog.color.setHex(night ? a.nightFogColor : a.fogColor);
  fog.density = night ? a.fogDensity * 1.15 : a.fogDensity;
  scene.environment = night ? a.envNight : a.envDay;
  scene.environmentIntensity = night ? a.nightEnvIntensity : a.envIntensity;
  renderer.toneMappingExposure = night ? a.nightExposure : a.exposure;
  (gradePass.uniforms.uTint.value as THREE.Color).setHex(night ? a.nightGradeTint : a.gradeTint);
  gradePass.uniforms.uSaturation.value = night ? a.nightSaturation : a.saturation;
  gradePass.uniforms.uContrast.value = night ? a.nightContrast : a.contrast;
  gradePass.uniforms.uVignette.value = a.vignette;
  if (storm) {
    (scene.background as THREE.Color).multiplyScalar(0.42);
    fog.color.multiplyScalar(0.55);
    fog.density *= 1.55;
    scene.environmentIntensity *= 0.55;
    renderer.toneMappingExposure *= 0.86;
    (gradePass.uniforms.uTint.value as THREE.Color).multiply(new THREE.Color(0.82, 0.88, 1));
    gradePass.uniforms.uSaturation.value *= 0.8;
    gradePass.uniforms.uVignette.value = Math.min(0.68, a.vignette + 0.16);
  }
  lastSkyKey = `${zone}:${night ? 'dark' : 'light'}:${storm ? 'storm' : 'calm'}`;
}

// The Hinge Hall has its own warm interior light, separate from the town sky.
function applyHingeSky(): void {
  if (!(scene.background instanceof THREE.Color)) scene.background = new THREE.Color();
  (scene.background as THREE.Color).setHex(0x120b08);
  const fog = scene.fog as THREE.FogExp2;
  fog.color.setHex(0x1b110c);
  fog.density = 0.014;
  scene.environment = zoneWorlds.modern.atmosphere.envDay;
  scene.environmentIntensity = 0.32;
  (gradePass.uniforms.uTint.value as THREE.Color).setRGB(1.05, 0.99, 0.92);
  gradePass.uniforms.uVignette.value = 0.42;
  renderer.toneMappingExposure = 1.08;
  bloomPass.strength = 0.36;
  bloomPass.radius = 0.55;
  bloomPass.threshold = 0.78;
  lastSkyKey = 'hinge';
}

function showHingeSpace(): void {
  hinge.group.visible = state.room === 'hall';
  mapRoom.group.visible = state.room === 'map';
  theatre.group.visible = state.room === 'theatre';
  for (const z of ZONE_ORDER) zoneWorlds[z].group.visible = false;
}

function applyZone(zone: Zone): void {
  state.zone = zone;
  state.inHinge = false;
  state.room = 'hall';
  player.group.visible = true;
  state.hazardHit = null;
  whisperBeat(zone);
  hinge.group.visible = false;
  mapRoom.group.visible = false;
  theatre.group.visible = false;
  for (const z of ZONE_ORDER) zoneWorlds[z].group.visible = z === zone;
  const a = zoneWorlds[zone].atmosphere;
  applySky(zone, isDark(state.elapsed), stormWindowAt(zone, state.elapsed));
  bloomPass.strength = a.bloomStrength;
  bloomPass.radius = a.bloomRadius;
  bloomPass.threshold = a.bloomThreshold;
  player.setCollision(canStand, groundHeight);
  player.setCameraClamp(null);
  player.setCameraBlocked(townCamBlocked);
  player.setZone(zone);
  document.body.dataset.zone = zone;
  uiDirty = true;
  refreshHud();
  sendPresence();
}

// ----- The Hinge: Hall start, three front doors, staff door in town -----
const HALL_DOOR_WORLD = HALL_DOORS.map((door) => ({
  door,
  center: hallWorld(door.lx, door.lz),
  inside: hallWorld(door.insideLx, door.insideLz),
}));
const HALL_DIAL_WORLD = hallWorld(HALL_DIAL.x, HALL_DIAL.z);
const INNER_DOOR_WORLD = hallWorld(INNER_DOOR.lx, INNER_DOOR.lz);
const INNER_DOOR_INSIDE = hallWorld(INNER_DOOR.insideLx, INNER_DOOR.insideLz);
const BACK_DOOR_LOCAL = { lx: -5.91, lz: -5.91, insideLx: -4.2, insideLz: -4.2 };
const BACK_DOOR_WORLD = hallWorld(BACK_DOOR_LOCAL.lx, BACK_DOOR_LOCAL.lz);
const BACK_DOOR_INSIDE = hallWorld(BACK_DOOR_LOCAL.insideLx, BACK_DOOR_LOCAL.insideLz);
const ROOM_DOOR_WORLD: Record<LabRoom, { door: { x: number; z: number }; inside: { x: number; z: number } }> = {
  map: { door: roomWorld('map', ROOM_DOOR.lx, ROOM_DOOR.lz), inside: roomWorld('map', ROOM_DOOR_INSIDE.lx, ROOM_DOOR_INSIDE.lz) },
  theatre: {
    door: roomWorld('theatre', ROOM_DOOR.lx, ROOM_DOOR.lz),
    inside: roomWorld('theatre', ROOM_DOOR_INSIDE.lx, ROOM_DOOR_INSIDE.lz),
  },
};

function nearHallDoor(maxDist = 3.2): HallDoor | null {
  let best: HallDoor | null = null;
  let bestD = maxDist;
  for (const d of HALL_DOOR_WORLD) {
    const dist = Math.hypot(player.x - d.inside.x, player.z - d.inside.z);
    if (dist < bestD) {
      bestD = dist;
      best = d.door;
    }
  }
  return best;
}

// Walking into a doorway takes you out of the Hall.
function atHallDoor(): HallDoor | null {
  for (const d of HALL_DOOR_WORLD) {
    if (Math.hypot(player.x - d.center.x, player.z - d.center.z) <= 1.05) return d.door;
  }
  return null;
}

function nearDial(): boolean {
  return Math.hypot(player.x - HALL_DIAL_WORLD.x, player.z - HALL_DIAL_WORLD.z) <= 2.6;
}

function nearInnerDoor(): boolean {
  return state.room === 'hall' && Math.hypot(player.x - INNER_DOOR_INSIDE.x, player.z - INNER_DOOR_INSIDE.z) <= 2.8;
}
function atInnerDoor(): boolean {
  return state.room === 'hall' && Math.hypot(player.x - INNER_DOOR_WORLD.x, player.z - INNER_DOOR_WORLD.z) <= 1.05;
}
function nearBackDoor(): boolean {
  return state.room === 'hall' && Math.hypot(player.x - BACK_DOOR_INSIDE.x, player.z - BACK_DOOR_INSIDE.z) <= 2.6;
}
function atBackDoor(): boolean {
  return state.room === 'hall' && Math.hypot(player.x - BACK_DOOR_WORLD.x, player.z - BACK_DOOR_WORLD.z) <= 0.8;
}
function nearRoomDoor(): boolean {
  if (state.room === 'hall') return false;
  const d = ROOM_DOOR_WORLD[state.room].inside;
  return Math.hypot(player.x - d.x, player.z - d.z) <= 2.6;
}
function atRoomDoor(): boolean {
  if (state.room === 'hall') return false;
  const d = ROOM_DOOR_WORLD[state.room].door;
  return Math.hypot(player.x - d.x, player.z - d.z) <= 1.05;
}

// Keep the Hall camera inside the octagon walls, under the ceiling, and clear of the bench wall.
function clampHallCamera(p: THREE.Vector3): void {
  let lx = THREE.MathUtils.clamp(p.x - HALL_ORIGIN.x, -8.2, 8.2);
  let lz = THREE.MathUtils.clamp(p.z - HALL_ORIGIN.z, -8.2, 8.2);
  const sum = Math.abs(lx) + Math.abs(lz);
  if (sum > 11.6) {
    const k = 11.6 / sum;
    lx *= k;
    lz *= k;
  }
  p.x = HALL_ORIGIN.x + lx;
  p.z = HALL_ORIGIN.z + lz;
  p.y = Math.min(p.y, 5.35);
}

function dialLabel(mark: DialMark): string {
  return isLabRoom(mark) ? ROOM_NAMES[mark] : PALETTES[mark].title;
}

// Set the Room Dial mark (H4): layer marks set the purse highlight, room marks open the inner door.
function setDialMark(mark: DialMark): void {
  state.dialMark = mark;
  if (!isLabRoom(mark)) state.dialZone = mark;
  hinge.setDial(mark);
}

function cycleDial(): void {
  const i = (DIAL_MARKS.indexOf(state.dialMark) + 1) % DIAL_MARKS.length;
  const mark = DIAL_MARKS[i];
  setDialMark(mark);
  if (isLabRoom(mark)) {
    addLog(`Room Dial set to ${ROOM_NAMES[mark]}. The inner door is open — walk through it on the north-east wall.`);
  } else {
    addLog(`Room Dial set to ${PALETTES[mark].title}. Your purse highlight follows the dial. The inner door is closed.`);
  }
  refreshHud();
}

// Camera limits for the lab rooms.
function clampMapCamera(p: THREE.Vector3): void {
  let lx = p.x - MAP_ORIGIN.x;
  let lz = p.z - MAP_ORIGIN.z;
  const r = Math.hypot(lx, lz);
  if (r > 8.05) {
    const k = 8.05 / r;
    lx *= k;
    lz *= k;
  }
  p.x = MAP_ORIGIN.x + lx;
  p.z = MAP_ORIGIN.z + lz;
  p.y = Math.min(p.y, 4.9);
}
function clampTheatreCamera(p: THREE.Vector3): void {
  p.x = THEATRE_ORIGIN.x + THREE.MathUtils.clamp(p.x - THEATRE_ORIGIN.x, -5.2, 5.2);
  p.z = THEATRE_ORIGIN.z + THREE.MathUtils.clamp(p.z - THEATRE_ORIGIN.z, -4.0, 8.0);
  p.y = Math.min(p.y, 6.2);
}

// Put the player in the active Hinge space (Hall or a lab room): room walk rules, camera, light and HUD.
function placeInHingeRoom(lp: { x: number; z: number }, camYaw: number): void {
  const room = state.room;
  showHingeSpace();
  player.setCameraBlocked(null);
  let wp: { x: number; z: number };
  if (room === 'hall') {
    player.setCollision(hallWalkable, () => 0);
    player.setCameraClamp(clampHallCamera);
    player.camPitch = 0.34;
    player.camDist = 6.8;
    wp = hallWorld(lp.x, lp.z);
  } else if (room === 'map') {
    player.setCollision(mapRoomWalkable, () => 0);
    player.setCameraClamp(clampMapCamera);
    player.camPitch = 0.4;
    player.camDist = 7.4;
    wp = roomWorld('map', lp.x, lp.z);
  } else {
    player.setCollision(theatreWalkable, () => 0);
    player.setCameraClamp(clampTheatreCamera);
    player.camPitch = 0.42;
    player.camDist = 8.4;
    wp = roomWorld('theatre', lp.x, lp.z);
  }
  player.placeAt(wp.x, wp.z);
  player.camYaw = camYaw;
  applyHingeSky();
  document.body.dataset.zone = 'hinge';
  uiDirty = true;
}

function startInHinge(): void {
  state.zone = 'modern';
  state.inHinge = true;
  state.room = 'hall';
  setDialMark('modern');
  placeInHingeRoom(HALL_START, 0);
  refreshHud();
}

function enterHinge(fromZone?: Zone): void {
  closeShop();
  closeHandoff();
  player.group.visible = true;
  state.channel = null;
  state.hazardHit = null;
  state.downed = null;
  player.setDowned(false);
  endChase('You step off the street. The chase ends (R8).');
  hideGuards();
  const zone = fromZone ?? state.zone;
  state.zone = zone;
  state.inHinge = true;
  state.room = 'hall';
  setDialMark(zone);
  const door = fromZone ? HALL_DOORS.find((d) => d.zone === zone) : null;
  // Step a little into the hall from the door so the camera has room behind the player.
  const lp = door ? { x: door.insideLx * 0.68, z: door.insideLz * 0.68 } : HALL_START;
  placeInHingeRoom(lp, door ? Math.atan2(door.insideLx, door.insideLz) : 0);
  addLog(`You step into the Hinge Hall through the ${door?.name ?? 'staff door'}. Walk out any of the three doors to the town.`);
  refreshHud();
}

function enterRoom(room: LabRoom): void {
  if (state.dialMark !== room) return;
  state.inHinge = true;
  state.room = room;
  closeShop();
  placeInHingeRoom(ROOM_START, 0);
  addLog(
    room === 'map'
      ? 'Map Room: the town model turns under the lamp. Stand at the table and press E to plan the caper.'
      : "Theatre: Mother's vat hums on the dais. Six Chorus vats line the east wall.",
  );
  refreshHud();
}

function toHall(room: LabRoom): void {
  state.room = 'hall';
  placeInHingeRoom({ x: INNER_DOOR.insideLx, z: INNER_DOOR.insideLz }, Math.atan2(INNER_DOOR.insideLx, INNER_DOOR.insideLz));
  addLog(`You walk out of the ${ROOM_NAMES[room]} into the Hinge Hall.`);
  refreshHud();
}

// ----- Back doors (H5) and the Room Dial Lock (prompt 12, planning/13) -----
function earnedBackDoors(): BackDoorDef[] {
  return state.backDoors.map((tag) => BACK_DOORS.find((b) => b.tag === tag)).filter((b): b is BackDoorDef => !!b);
}
function selectedBackDoor(): BackDoorDef | null {
  return earnedBackDoors().find((b) => b.tag === state.backDoorTag) ?? null;
}
function cycleBackDoor(): void {
  const list = earnedBackDoors();
  if (list.length === 0) {
    addLog('Back Doors: no tags yet. Capers earn brass tags (Caper 1: Docks; Caper 2: Glasshouse Shed and Market Cellar).');
    refreshHud();
    return;
  }
  const i = list.findIndex((b) => b.tag === state.backDoorTag);
  const next = list[(i + 1) % list.length];
  state.backDoorTag = next.tag;
  addLog(`Back door tag set: ${next.tag} (${next.place}). Turn the Room Dial to a layer, then walk through the back door in the Hall.`);
  refreshHud();
}
function travelBackDoor(tag: string): void {
  const list = earnedBackDoors();
  const bd = list.find((b) => b.tag === tag);
  if (!bd) return;
  const layer = state.dialZone;
  if (state.suspicion[layer] >= 4) {
    addSuspicion(layer, 1, `used the ${bd.tag} back door at Warrant talk`);
  } else if (state.suspicion[layer] === 3 && list[0]?.tag === bd.tag) {
    addSuspicion(layer, 1, `used the watched ${bd.tag} back door at Watched`);
  }
  applyZone(layer);
  player.camPitch = 0.5;
  player.camDist = 12.5;
  player.camYaw = 0;
  player.placeAt(bd.x, bd.z);
  addLog(`You step out of the ${bd.tag} back door into ${PALETTES[layer].title} — ${bd.place}.`);
  refreshHud();
}
function backDoorRowHtml(): string {
  const bd = selectedBackDoor();
  const count = earnedBackDoors().length;
  return `<div class="gate-row${bd ? ' open' : ''}"><div><strong>Back Doors</strong> → ${
    bd ? `${bd.tag} · ${PALETTES[state.dialZone].title}` : 'no tags yet'
  }</div><div class="gate-state">${bd ? `${bd.place} · walk out` : `${count} tag${count === 1 ? '' : 's'} · capers earn tags`}</div></div>`;
}

const PHASE_KEY_NAMES: Record<Zone, string> = { modern: 'amber phase key', scifi: 'cyan phase key', fantasy: 'gold phase key' };

// Dial Lock rule helpers live in ./game/lock.ts.
function lockCooldownLeft(): number {
  return lockCooldownLeftIn(state);
}
function socketsFilled(): number {
  return socketsFilledIn(state);
}
function socketsLoaded(): boolean {
  return socketsLoadedIn(state);
}
function keysTurned(): number {
  return keysTurnedIn(state);
}
function lockPrompt(): string {
  if (state.lockSolved) return 'Dial Lock open';
  const cd = lockCooldownLeft();
  if (cd > 0) return `Dial Lock cooling ${formatMMSS(cd)}`;
  if (!socketsLoaded()) return `load sockets (${socketsFilled()} / 3)`;
  return `phase keys ${keysTurned()} / 3`;
}
function hingeFrontLockHint(): string | undefined {
  if (state.lockSolved) return undefined;
  const cd = lockCooldownLeft();
  if (cd > 0) return `Room Dial Lock cooling down · ${formatMMSS(cd)} left`;
  if (!socketsLoaded()) return undefined;
  if (state.lockKeys[state.zone]) return `Room Dial Lock — ${PHASE_KEY_NAMES[state.zone]} already turned`;
  return `R — Turn the ${PHASE_KEY_NAMES[state.zone]} (Room Dial Lock${
    state.lockTimer > 0 ? ` · ${Math.ceil(state.lockTimer)} s left` : ''
  })`;
}
function loadSockets(): void {
  if (state.lockSolved) {
    addLog('The Room Dial Lock is already open. The deep passage waits below the Hall.');
    refreshHud();
    return;
  }
  for (const s of LOCK_SOCKETS) {
    if (state.lockSockets[s.zone]) continue;
    if (!state.bag.some((b) => b.id === s.item && b.qty > 0)) continue;
    removeItem(s.item);
    state.lockSockets[s.zone] = true;
    addLog(`Loaded the ${s.label} with 1 ${ITEM_BY_ID[s.item].name} (${socketsFilled()} / 3 sockets).`);
    if (socketsLoaded()) {
      addLog(
        `All three sockets are loaded. Walk out a layer door and turn the three phase keys at the Hinge front in each layer within ${LOCK_WINDOW_SECONDS} s. The first turn starts the clock.`,
      );
    }
    refreshHud();
    return;
  }
  const missing = LOCK_SOCKETS.filter((s) => !state.lockSockets[s.zone]).map((s) => ITEM_BY_ID[s.item].name);
  addLog(`Room Dial Lock: sockets ${socketsFilled()} / 3. Still missing: ${missing.join(', ')} (10 local money each in its own layer's shop).`);
  refreshHud();
}
function lockAction(): void {
  if (state.shopOpen || state.handoffOpen || state.campOpen || state.channel || state.downed) return;
  if (state.inHinge) {
    if (state.room === 'hall' && nearDial()) {
      loadSockets();
    } else {
      addLog('Room Dial Lock: stand at the Room Dial in the Hinge Hall and press R to load a socket.');
      refreshHud();
    }
    return;
  }
  turnPhaseKey();
}
function turnPhaseKey(): void {
  if (state.inHinge || !nearHingeFront()) {
    addLog(`Phase keys turn only at the Hinge front in their own layer: stand at the staff door in ${PALETTES[state.zone].title}.`);
    refreshHud();
    return;
  }
  if (state.lockSolved) {
    addLog('The Room Dial Lock is already open.');
    refreshHud();
    return;
  }
  const cd = lockCooldownLeft();
  if (cd > 0) {
    addLog(`The Room Dial Lock is cooling down. ${formatMMSS(cd)} left.`);
    refreshHud();
    return;
  }
  if (!socketsLoaded()) {
    addLog(`The Room Dial Lock needs all three sockets loaded first (${socketsFilled()} / 3). Load them at the Room Dial in the Hinge Hall (R).`);
    refreshHud();
    return;
  }
  const z = state.zone;
  if (state.lockKeys[z]) {
    addLog(`The ${PHASE_KEY_NAMES[z]} is already turned.`);
    refreshHud();
    return;
  }
  if (keysTurned() === 0) state.lockTimer = LOCK_WINDOW_SECONDS;
  state.lockKeys[z] = true;
  state.lockLastZone = z;
  if (keysTurned() === 3) {
    solveDialLock();
    return;
  }
  addLog(`You turn the ${PHASE_KEY_NAMES[z]} at the Hinge front. Phase keys ${keysTurned()} / 3 — ${Math.ceil(state.lockTimer)} s left.`);
  refreshHud();
}
function solveDialLock(): void {
  state.lockSolved = true;
  state.lockTimer = 0;
  const lit = ['vault-tunnel', 'harbor-lamp']
    .map((id) => backDoorById(id)?.tag ?? '')
    .filter((tag) => tag !== '' && state.backDoors.includes(tag));
  const litText = lit.length
    ? `Lit tags: ${lit.join(', ')}.`
    : 'Vault Tunnel and Harbor Lamp Room tags light up when you earn them (Capers 3 and 5).';
  addLog(`The Room Dial Lock opens! "${LOCK_PLAQUE}" The deep passage below the Hinge Hall is open. ${litText}`);
  refreshHud();
}
function tickDialLock(dt: number): void {
  if (state.lockSolved || state.lockTimer <= 0) return;
  state.lockTimer -= dt;
  if (state.lockTimer > 0) return;
  state.lockTimer = 0;
  state.lockKeys = { modern: false, scifi: false, fantasy: false };
  state.lockCooldownUntil = state.elapsed + LOCK_COOLDOWN_MINUTES;
  addLog(`A phase key was late. The Room Dial Lock resets and cools down for ${LOCK_COOLDOWN_MINUTES} game minutes.`);
  if (state.lockLastZone) addSuspicion(state.lockLastZone, 1, 'late phase key at the Hinge front');
}

// ----- Capers: The Borrowed Thunder and The Family Recipe (planning/14-capers.md) -----
// Rule helpers live in ./game/capers.ts.
function currentCaper(): (typeof CAPERS)[number] {
  return currentCaperFor(state);
}
function nextCaper(): (typeof CAPERS)[number] | null {
  return nextCaperFor(state);
}
function jobsDoneCount(): number {
  return jobsDoneCountFor(state);
}
function caperAllDone(): boolean {
  return caperAllDoneFor(state);
}
function nextCaperBlockReason(): string | null {
  return nextCaperBlockReasonFor(state);
}

const MAP_TABLE = { x: MAP_ORIGIN.x, z: MAP_ORIGIN.z };
const VAT_WORLD = roomWorld('theatre', 0, -6.3);

function nearMapTable(): boolean {
  return state.room === 'map' && Math.hypot(player.x - MAP_TABLE.x, player.z - MAP_TABLE.z) <= 4.2;
}
function nearVat(): boolean {
  return state.room === 'theatre' && Math.hypot(player.x - VAT_WORLD.x, player.z - VAT_WORLD.z) <= 3.6;
}

// Suspicion (planning/13-evil-lab.md): one track per layer, 0-6.
function addSuspicion(zone: Zone, delta: number, reason: string): void {
  const before = state.suspicion[zone];
  const after = Math.max(0, Math.min(SUSPICION_MAX, before + delta));
  if (after === before) return;
  state.suspicion[zone] = after;
  addLog(`Suspicion ${PALETTES[zone].title} ${before} → ${after} (${suspicionTitle(after)}): ${reason}.`);
  if (after >= SUSPICION_MAX && before < SUSPICION_MAX) {
    addLog(
      `RAID! Suspicion in ${PALETTES[zone].title} reached ${SUSPICION_MAX}. The Raid on Marrow House starts in this layer (prompt 14). Win: Suspicion drops to 2. Lose: the front closes for 2 game days.`,
    );
  }
}

// At Whispers (2+), a local asks a question when the Doctor enters that layer during a caper.
function whisperBeat(zone: Zone): void {
  if (state.caper !== 'active' || state.askedThisCaper[zone]) return;
  if (state.suspicion[zone] < 2) return;
  state.askedThisCaper[zone] = true;
  const who = zone === 'modern' ? 'a clinic clerk' : zone === 'scifi' ? 'a ward keeper' : 'a town patrol';
  addLog(
    `Whispers in ${PALETTES[zone].title}: ${who} asks Doctor Marrow a question. He answers in his public face with a warm story. No Suspicion gained.`,
  );
}

function startCaperAloud(): void {
  const c = currentCaper();
  state.caper = 'active';
  state.askedThisCaper = { modern: false, scifi: false, fantasy: false };
  state.applause = Math.min(APPLAUSE_MAX, state.applause + c.planApplause);
  addLog(
    `You plan ${c.title} aloud at the town model: ${c.story} (+${c.planApplause} Applause). Three jobs are marked in the town.`,
  );
}

function planCaper(): void {
  const c = currentCaper();
  if (state.caper === 'idle') {
    startCaperAloud();
  } else if (state.caper === 'active') {
    addLog(`${c.title} is in progress: ${jobsDoneCount()} / ${c.jobs.length} jobs done. The glowing marks in the town show the job spots.`);
  } else {
    const next = nextCaper();
    if (!next) {
      addLog(`${c.title} is done. All planned capers are complete.`);
    } else {
      const block = nextCaperBlockReason();
      if (block) {
        addLog(`Caper ${state.caperIndex + 2} (${next.title}) cannot start yet: ${block}.`);
      } else {
        if (next.id === 'family-recipe') {
          // Bench prep: build the Null Choir jammer, and a clone fills the Night Jar.
          removeItem('copper-wire');
          state.voucher = false;
          state.jammer = true;
          state.jars -= 1;
          state.nightJar = true;
          addLog(
            'Prep on the Bench: copper wire + Kestrel voucher make the Null Choir jammer. A Hinge clone fills the Night Jar with 1 storm charge (empty jar now).',
          );
        }
        state.caperIndex++;
        state.caperJobs = { modern: false, scifi: false, fantasy: false };
        startCaperAloud();
      }
    }
  }
  refreshHud();
}

function mapRoomView(): MapRoomView {
  const showNext = state.caper === 'done' && state.caperIndex + 1 < CAPERS.length;
  return {
    caperIndex: showNext ? state.caperIndex + 1 : state.caperIndex,
    stage: showNext ? 'idle' : state.caper,
    jobs: showNext ? { modern: false, scifi: false, fantasy: false } : state.caperJobs,
    suspicion: state.suspicion,
  };
}

function jobHere(): CaperJobDef | null {
  if (state.inHinge || state.caper !== 'active') return null;
  for (const job of currentCaper().jobs) {
    if (job.zone === state.zone && !state.caperJobs[job.zone] && Math.hypot(player.x - job.x, player.z - job.z) <= 2.4) return job;
  }
  return null;
}

function finishCaper(): void {
  const c = currentCaper();
  state.caper = 'done';
  state.applause = Math.min(APPLAUSE_MAX, state.applause + c.finishApplause);
  if (c.id === 'borrowed-thunder') {
    state.jars = Math.min(JAR_CAP, state.jars + c.charges);
    state.voucher = true;
    if (!state.backDoors.includes('Docks')) state.backDoors.push('Docks');
    if (!state.backDoorTag) state.backDoorTag = 'Docks';
    setDialMark('scifi');
    addLog(
      `${c.title} is done! The storm jars catch ${c.charges} charges (${state.jars} / ${JAR_CAP}). +${c.finishApplause} Applause. Kestrel static voucher kept for the next caper's jammer. The Room Dial spins to ${PALETTES.scifi.title}. Take ${VAT_CHARGES} charges to the Theatre.`,
    );
  } else if (c.id === 'family-recipe') {
    state.tonicRecipe = true;
    state.tonicBottles += TONIC_BATCH;
    state.patentParts = 3;
    if (!state.backDoors.includes('Glasshouse Shed')) state.backDoors.push('Glasshouse Shed');
    if (!state.backDoors.includes('Market Cellar')) state.backDoors.push('Market Cellar');
    addLog(
      `${c.title} is done! Loot: the Marrow Tonic recipe, ${TONIC_BATCH} tonic bottles (sell for ${TONIC_PRICE} local money each in any shop), the three-part Kestrel patent, and the Glasshouse Shed and Market Cellar back doors.${c.finishApplause ? ` +${c.finishApplause} Applause.` : ''}`,
    );
  }
}

function doCaperJob(job: CaperJobDef): void {
  if (state.caper !== 'active' || state.caperJobs[job.zone]) return;
  state.caperJobs[job.zone] = true;
  let msg = `Caper job done: ${job.action} — ${job.where}.`;
  if (job.applause > 0) {
    state.applause = Math.min(APPLAUSE_MAX, state.applause + job.applause);
    msg += ` +${job.applause} Applause.`;
  }
  addLog(`${msg} (${jobsDoneCount()} / ${currentCaper().jobs.length})`);
  if (currentCaper().id === 'family-recipe' && job.zone === 'modern') {
    addLog(
      'A gardener\'s child says the bloom smells like the Doctor\'s laugh. The Doctor answers sweetly; the crowd reads it as a joke. No Suspicion, no Applause.',
    );
  }
  // Loud caper at Warrant talk (4+): a public scene in that layer adds +1 Suspicion.
  if (job.applause > 0 && state.suspicion[job.zone] >= 4) {
    addSuspicion(job.zone, 1, 'loud caper (public scene) in a layer at Warrant talk');
  }
  if (caperAllDone()) finishCaper();
  refreshHud();
}

// Mother's vat: two storm charges and 12 game minutes wake the Stitched Colossus. Rule in ./game/vat.ts.
function vatState(): VatState {
  return vatStateFor(state);
}

function useVat(): void {
  const st = vatState();
  if (st === 'born') {
    addLog('The Stitched Colossus is awake and stands before the dais.');
  } else if (st === 'busy') {
    addLog(`Mother's vat is still brewing. Ready in ${formatMMSS(state.vatReadyAt! - state.elapsed)}.`);
  } else if (st === 'ready') {
    state.colossus = true;
    state.applause = Math.min(APPLAUSE_MAX, state.applause + 1);
    addLog("You wake the Stitched Colossus! It steps out of Mother's vat. +1 Applause.");
  } else if (state.jars < VAT_CHARGES) {
    addLog(`Mother's vat needs ${VAT_CHARGES} storm charges (you have ${state.jars} / ${JAR_CAP}). Finish ${currentCaper().title} first.`);
  } else {
    state.jars -= VAT_CHARGES;
    state.vatReadyAt = state.elapsed + VAT_MINUTES;
    addLog(
      `You pour ${VAT_CHARGES} storm charges into Mother's vat. The Stitched Colossus will be ready in ${VAT_MINUTES} game minutes (at ${formatDayClock(state.vatReadyAt)}).`,
    );
  }
  refreshHud();
}

function tablePrompt(): string {
  const c = currentCaper();
  if (state.caper === 'idle') return `E — Plan ${c.title} aloud (+${c.planApplause} Applause)`;
  if (state.caper === 'active') return `${c.title}: ${jobsDoneCount()} / ${c.jobs.length} jobs done — the board lists them`;
  const next = nextCaper();
  if (next) {
    const block = nextCaperBlockReason();
    if (block) return `Next: ${next.title} — ${block}`;
    return `E — Plan Caper ${state.caperIndex + 2}: ${next.title} (build the jammer, fill the Night Jar)`;
  }
  return `${c.title} is done — all planned capers are complete`;
}

function vatPrompt(): string {
  const st = vatState();
  if (st === 'born') return 'The Stitched Colossus is awake';
  if (st === 'busy') return `Mother's vat is brewing — Stitched Colossus ready in ${formatMMSS(state.vatReadyAt! - state.elapsed)}`;
  if (st === 'ready') return 'E — Wake the Stitched Colossus';
  if (state.jars < VAT_CHARGES) return `Mother's vat needs ${VAT_CHARGES} storm charges (you have ${state.jars} / ${JAR_CAP})`;
  return `E — Pour ${VAT_CHARGES} storm charges into Mother's vat (${VAT_MINUTES} min)`;
}

function exitThroughDoor(zone: Zone): void {
  if (!state.inHinge || state.room !== 'hall') return;
  const door = HALL_DOORS.find((d) => d.zone === zone);
  applyZone(zone);
  player.camPitch = 0.5;
  player.camDist = 12.5;
  player.camYaw = 0;
  player.placeAt(HINGE_STAND.x, HINGE_STAND.z);
  addLog(`You walk out the ${door?.name ?? 'door'} into ${PALETTES[zone].title}. Foundry Row, at the Hinge front.`);
  refreshHud();
  uiDirty = true;
}

function nearHingeFront(): boolean {
  return !state.inHinge && Math.hypot(player.x - HINGE_STAND.x, player.z - HINGE_STAND.z) <= 2.4;
}

// ----- Gates and shop proximity -----
function nearestGate(maxDist = 4.4): GateDef | null {
  let best: GateDef | null = null;
  let bestD = maxDist;
  for (const g of GATES) {
    if (!g.link.includes(state.zone)) continue;
    const p = GATE_POS[g.id];
    const d = Math.hypot(player.x - p.x, player.z - p.z);
    if (d < bestD) {
      bestD = d;
      best = g;
    }
  }
  return best;
}

function nearestPickup(maxDist = 2.7): KeyPickupVisual | null {
  let best: KeyPickupVisual | null = null;
  let bestD = maxDist;
  for (const pv of pickupVisuals) {
    if (pv.taken || pv.pickup.zone !== state.zone) continue;
    const d = Math.hypot(player.x - pv.pickup.x, player.z - pv.pickup.z);
    if (d < bestD) {
      bestD = d;
      best = pv;
    }
  }
  return best;
}

function isNearShop(): boolean {
  return Math.hypot(player.x - LANDMARK_POS.shop.x, player.z - LANDMARK_POS.shop.z) < 3.1;
}

interface Prompt {
  text: string;
  progress?: number;
  tone?: 'ok' | 'warn';
  extra?: string;
  flash?: boolean;
}

function computePrompt(): Prompt | null {
  if (state.campOpen) return null;
  if (state.raid) return raidPrompt();
  if (state.shopOpen || state.handoffOpen) return null;
  if (state.downed) {
    const left = Math.max(0, state.downed.left);
    return {
      text: `DOWNED — no teammate nearby. You wake at the shop in ${left.toFixed(1)} s (R19–R20)`,
      progress: 1 - left / DOWNED_SECONDS,
      tone: 'warn',
    };
  }
  if (state.channel) {
    const g = GATES.find((x) => x.id === state.channel!.gateId)!;
    return {
      text: `Crossing ${g.id} ${g.name} — hold still (${Math.max(0, state.channel.left).toFixed(1)} s)`,
      progress: 1 - state.channel.left / CHANNEL_SECONDS,
      tone: 'ok',
    };
  }
  if (state.inHinge) {
    if (state.room === 'hall') {
      const d = nearHallDoor();
      if (d) return { text: `Walk through the ${d.name} to ${d.where}`, tone: 'ok' };
      if (nearInnerDoor()) {
        const mark = state.dialMark;
        if (isLabRoom(mark)) return { text: `E — Walk through the inner door into the ${ROOM_NAMES[mark]}`, tone: 'ok' };
        return { text: 'Inner door to the lab rooms is closed — turn the Room Dial to Map Room or Theatre', tone: 'warn' };
      }
      if (nearBackDoor()) {
        const bd = selectedBackDoor();
        if (!bd) return { text: 'Back Doors — no tags yet. Capers earn back-door tags.', tone: 'warn' };
        return { text: `E — Pick back door tag (${bd.tag}) · walk through to ${PALETTES[state.dialZone].title}`, tone: 'ok' };
      }
      if (nearDial()) {
        return { text: `E — Turn the Room Dial (${dialLabel(state.dialMark)}) · R — ${lockPrompt()}`, tone: 'ok' };
      }
      return { text: 'Hinge Hall — walk out the Brass, Glass, or Rune Door, or use the Back Doors', tone: 'ok' };
    }
    if (nearRoomDoor()) return { text: 'Walk through the door to the Hinge Hall', tone: 'ok' };
    if (state.room === 'map' && nearMapTable()) return { text: `${tablePrompt()} · C — Raid camp (goal)`, tone: 'ok' };
    if (state.room === 'theatre' && nearVat()) return { text: vatPrompt(), tone: 'ok' };
    return {
      text: state.room === 'map' ? 'Map Room — stand at the town model to plot the caper' : "Theatre — stand before Mother's vat on the dais",
      tone: 'ok',
    };
  }
  const job = jobHere();
  if (job) return { text: `E — ${job.action} (${job.where})`, tone: 'ok' };
  const pk = nearestPickup();
  if (pk) return { text: `E — Take ${pk.pickup.name} from the ${pk.pickup.source}`, tone: 'ok' };
  const g = nearestGate();
  if (g) {
    const r = gateReadiness(g);
    const other = g.link[0] === state.zone ? g.link[1] : g.link[0];
    const keyName = KEY_KINDS[g.keyItem ?? ''] ?? 'key';
    const wardName = WARD_KINDS[g.ward ?? ''] ?? 'ward';
    if (g.kind === 'timed' && !r.open) {
      return { text: `${g.id} ${g.name} is closed — next window in ${formatMMSS(gateStatus(g, state.elapsed).nextIn)}`, tone: 'warn' };
    }
    if (g.kind === 'keyed' && !hasGateKey(g)) {
      return { text: `${g.id} ${g.name} is sealed — needs the ${keyName} (${keyWhere(g)})`, tone: 'warn' };
    }
    if (g.kind === 'keyed' && keyCooldownLeft(g) > 0) {
      return { text: `${g.id} ${g.name} — ${gateKeyName(g)} recharging (${formatMMSS(keyCooldownLeft(g))} left)`, tone: 'warn' };
    }
    if (!playerHas('stabilizer')) {
      return {
        text: `${g.id} ${g.name} is OPEN — you need a stabilizer (sold at the Market shop)`,
        tone: 'warn',
        extra: g.kind === 'timed' ? handoffHint(g) : undefined,
      };
    }
    if (g.kind === 'unstable' && !hasWard(g)) {
      if (g.hazardZone === state.zone) {
        return {
          text: `${g.id} ${g.name} — ${g.hazard} is hurting you! You need the ${wardName} (${wardShopWhere(g)}) to cross.`,
          tone: 'warn',
        };
      }
      return {
        text: `E — Cross ${g.id} ${g.name} → ${PALETTES[other].title} (no ${wardName}: ${g.hazard} hurts on the far side)`,
        tone: 'warn',
      };
    }
    const suffix =
      g.kind === 'timed'
        ? `${formatMMSS(gateStatus(g, state.elapsed).remaining)} left`
        : g.kind === 'keyed'
          ? `key: ${keyName} · recharges ${KEY_RECHARGE_MINUTES} min`
          : `${g.hazard} blocked by ${wardName}`;
    return {
      text: `E — Cross ${g.id} ${g.name} → ${PALETTES[other].title} (${suffix})`,
      tone: 'ok',
      extra: g.kind === 'timed' ? handoffHint(g) : undefined,
    };
  }
  if (isNearShop()) return { text: `E — Enter ${SHOPS[state.zone].name} (safe spot)`, tone: 'ok' };
  if (nearHingeFront()) {
    return { text: 'E — Enter the staff door (The Hinge)', tone: 'ok', extra: hingeFrontLockHint() };
  }
  return null;
}

function renderLabHud(): void {
  const pips = Array.from({ length: APPLAUSE_MAX }, (_, i) => `<i class="pip${i < state.applause ? ' on' : ''}"></i>`).join('');
  const jars = Array.from({ length: JAR_CAP }, (_, i) => `<i class="pip jar${i < state.jars ? ' on' : ''}"></i>`).join('');
  const c = currentCaper();
  const jobs = c.jobs
    .map(
      (j) =>
        `<span class="lab-job${state.caperJobs[j.zone] ? ' done' : ''}" style="--c:${j.color}" title="${j.place}">${
          j.zone === 'modern' ? 'M' : j.zone === 'scifi' ? 'S' : 'F'
        }</span>`,
    )
    .join('');
  const st = vatState();
  const vatText =
    st === 'born'
      ? 'Colossus awake'
      : st === 'busy'
        ? `brewing · ${formatMMSS(state.vatReadyAt! - state.elapsed)}`
        : st === 'ready'
          ? 'ready · wake him'
          : 'idle';
  const next = state.caper === 'done' ? nextCaper() : null;
  const stageText =
    state.caper === 'idle'
      ? 'not planned · Map Room'
      : state.caper === 'active'
        ? `in progress · ${jobsDoneCount()} / ${c.jobs.length} jobs`
        : next
          ? `done · next: ${next.title}`
          : 'done · all capers complete';
  const tonicText = state.tonicRecipe
    ? ` · Marrow Tonic ${state.tonicBottles} bottles, ${state.tonicDoses} sold${state.tonicHummed ? ' · hum heard' : ''}`
    : '';
  const cd = lockCooldownLeft();
  const lockText = state.lockSolved
    ? 'open · deep passage'
    : `sockets ${socketsFilled()} / 3 · keys ${keysTurned()} / 3${cd > 0 ? ` · cool ${formatMMSS(cd)}` : state.lockTimer > 0 ? ` · ${Math.ceil(state.lockTimer)} s` : ''}`;
  const backText = state.backDoorTag ? ` · back door: ${state.backDoorTag} → ${PALETTES[state.dialZone].title}` : '';
  labHud.innerHTML =
    `<div class="lab-row"><span class="lab-k">Applause</span><span class="pips">${pips}</span><span class="lab-v">${
      state.applause > 0 ? applauseTitle(state.applause) : '—'
    }</span></div>` +
    `<div class="lab-row"><span class="lab-k">Storm jars</span><span class="pips">${jars}</span><span class="lab-v">${state.jars} / ${JAR_CAP}</span></div>` +
    `<div class="lab-row"><span class="lab-k">Suspicion</span><span class="lab-v">M ${state.suspicion.modern} · S ${state.suspicion.scifi} · F ${
      state.suspicion.fantasy
    } — ${suspicionTitle(Math.max(state.suspicion.modern, state.suspicion.scifi, state.suspicion.fantasy))}</span></div>` +
    `<div class="lab-row"><span class="lab-k">Caper ${state.caperIndex + 1}</span><span class="lab-jobs">${jobs}</span><span class="lab-v">${stageText}</span></div>` +
    `<div class="lab-row"><span class="lab-k">Mother's vat</span><span class="lab-v">${vatText}${tonicText}</span></div>` +
    `<div class="lab-row"><span class="lab-k">Dial Lock</span><span class="lab-v">${lockText}${backText}</span></div>`;
  applauseHint.textContent = `${state.applause} / ${APPLAUSE_MAX}`;
}

function tickHud(prompt: Prompt | null): void {
  if (state.raid) {
    tickRaidHud(prompt);
    return;
  }
  clockTime.textContent = `Day ${dayNumber(state.elapsed)} · ${formatDayClock(state.elapsed)}`;
  renderLabHud();
  const dark = isDark(state.elapsed);
  const storm = !state.inHinge && stormWindowAt(state.zone, state.elapsed);
  clockPhase.textContent = storm ? 'STORM' : dark ? 'DARK' : 'LIGHT';
  clockPhase.classList.toggle('dark', dark && !storm);
  clockPhase.classList.toggle('storm', storm);
  const hp = Math.ceil(state.health);
  healthNum.textContent = `${hp} / ${MAX_HEALTH}`;
  healthFill.style.width = `${Math.max(0, Math.min(100, (state.health / MAX_HEALTH) * 100))}%`;
  healthRow.classList.toggle('low', state.health <= 30 && !state.downed);
  healthRow.classList.toggle('down', !!state.downed);
  const heatNow = state.heat[state.zone];
  const warrantLeft = state.warrantUntil > 0 ? Math.max(0, state.warrantUntil - state.elapsed) : 0;
  heatNum.textContent = `${heatNow} / ${HEAT_MAX} · ${heatTitle(heatNow)}`;
  heatFill.style.width = `${(heatNow / HEAT_MAX) * 100}%`;
  heatRow.classList.toggle('chase', heatNow >= HEAT_CHASE_AT || warrantLeft > 0);
  heatRow.classList.toggle('hidden', state.inHinge);
  warrantLine.classList.toggle('hidden', warrantLeft <= 0);
  if (warrantLeft > 0) warrantLine.textContent = `CROSS-ZONE WARRANT · ${formatMMSS(warrantLeft)} left`;
  if (state.downed) {
    downedBanner.classList.remove('hidden');
    downedSub.textContent = `No teammate nearby. You wake at the shop in ${Math.max(0, state.downed.left).toFixed(1)} s.`;
  } else {
    downedBanner.classList.add('hidden');
  }
  pauseBtn.textContent = state.paused ? 'Resume' : 'Pause';
  document.querySelectorAll<HTMLButtonElement>('[data-speed]').forEach((b) => {
    b.classList.toggle('active', Number(b.dataset.speed) === state.speed);
  });
  gatesTitle.textContent = state.inHinge ? (state.room === 'hall' ? 'Hinge doors' : `${ROOM_NAMES[state.room]} doors`) : 'Gates in this zone';
  if (state.inHinge) {
    if (state.room === 'hall') {
      const mark = state.dialMark;
      gatesEl.innerHTML =
        HALL_DOORS.map(
          (d) =>
            `<div class="gate-row open"><div><strong>${d.name}</strong> → ${PALETTES[d.zone].title}</div><div class="gate-state">${d.where} · walk out</div></div>`,
        ).join('') +
        backDoorRowHtml() +
        `<div class="gate-row${isLabRoom(mark) ? ' open' : ''}"><div><strong>Inner door</strong> → ${
          isLabRoom(mark) ? ROOM_NAMES[mark] : 'Map Room / Theatre'
        }</div><div class="gate-state">${
          isLabRoom(mark) ? 'open · walk through' : `closed · dial is on ${PALETTES[state.dialZone].title}`
        }</div></div>`;
    } else {
      gatesEl.innerHTML = `<div class="gate-row open"><div><strong>Door to Hall</strong> → Hinge Hall</div><div class="gate-state">south wall · walk out</div></div>`;
    }
  } else {
    gatesEl.innerHTML = GATES.filter((g) => g.link.includes(state.zone))
      .map((g) => {
        const r = gateReadiness(g);
        const other = g.link[0] === state.zone ? g.link[1] : g.link[0];
        return `<div class="gate-row${r.ready ? ' open' : ''}"><div><strong>${g.id}</strong> ${g.name} → ${
          PALETTES[other].title
        }</div><div class="gate-state">${r.status}</div></div>`;
      })
      .join('');
  }

  renderPrompt(prompt);
  if (state.handoffOpen && state.handoffGateId) {
    const hg = GATES.find((x) => x.id === state.handoffGateId);
    const lineEl = document.querySelector<HTMLElement>('#handoffWindow');
    if (hg && lineEl) {
      const st = gateStatus(hg, state.elapsed);
      lineEl.textContent = st.open ? `Window open · ${formatMMSS(st.remaining)} left` : 'Window closed';
      lineEl.className = `handoff-line ${st.open ? 'ok' : 'warn'}`;
    }
  }
}

function renderPrompt(prompt: Prompt | null): void {
  if (!prompt) {
    promptEl.classList.add('hidden');
    promptEl.classList.remove('catch-flash');
    return;
  }
  promptEl.classList.remove('hidden');
  promptEl.classList.toggle('ok', prompt.tone === 'ok');
  promptEl.classList.toggle('warn', prompt.tone === 'warn');
  promptEl.classList.toggle('catch-flash', !!prompt.flash);
  promptText.textContent = prompt.text;
  if (prompt.extra) {
    promptExtra.textContent = prompt.extra;
    promptExtra.classList.remove('hidden');
  } else {
    promptExtra.classList.add('hidden');
  }
  if (prompt.progress !== undefined) {
    promptBar.classList.remove('hidden');
    promptFill.style.width = `${Math.min(100, Math.max(0, prompt.progress * 100))}%`;
  } else {
    promptBar.classList.add('hidden');
  }
}

// ----- Crossing (R11, R13, R14, R15, R16) -----
function crossBlockReason(g: GateDef): string | null {
  const readiness = gateReadiness(g);
  const keyName = KEY_KINDS[g.keyItem ?? ''] ?? 'key';
  if (g.kind === 'timed' && !readiness.open) {
    return `${g.id} ${g.name} is closed. Next window in ${formatMMSS(gateStatus(g, state.elapsed).nextIn)}.`;
  }
  if (g.kind === 'keyed' && !hasGateKey(g)) {
    return `${g.id} ${g.name} is sealed. You need the ${keyName} (${keyWhere(g)}).`;
  }
  if (g.kind === 'keyed' && keyCooldownLeft(g) > 0) {
    return `${g.id} ${g.name}: the ${gateKeyName(g)} is recharging (${formatMMSS(keyCooldownLeft(g))} left).`;
  }
  if (!playerHas('stabilizer')) {
    return `You need a stabilizer to cross. Buy one at the Market shop (L5).`;
  }
  return null;
}

function tryStartCross(g: GateDef): void {
  const reason = crossBlockReason(g);
  if (reason) {
    addLog(reason);
    refreshHud();
    return;
  }
  state.channel = { gateId: g.id, left: CHANNEL_SECONDS };
  addLog(`Channeling ${g.id} ${g.name}. Stand still for ${CHANNEL_SECONDS} seconds.`);
  refreshHud();
}

function completeCrossing(): void {
  const ch = state.channel;
  state.channel = null;
  if (!ch) return;
  const g = GATES.find((x) => x.id === ch.gateId);
  if (!g) return;
  const reason = crossBlockReason(g);
  if (reason) {
    addLog(reason);
    refreshHud();
    return;
  }
  if (g.kind === 'keyed' && g.keyItem) {
    state.keyReadyAt[g.keyItem] = state.elapsed + KEY_RECHARGE_MINUTES;
    addLog(`${KEY_KINDS[g.keyItem] ?? 'Key'} used. It recharges in ${KEY_RECHARGE_MINUTES} min (R15).`);
  }
  const other = g.link[0] === state.zone ? g.link[1] : g.link[0];
  const from = state.zone;
  const p = GATE_POS[g.id];
  player.placeAt(p.x, p.z);
  addLog(`You cross ${g.id} ${g.name}: ${PALETTES[from].title} → ${PALETTES[other].title}.`);
  if (g.kind === 'unstable') addHeat(other, HEAT_UNSTABLE_CROSS, `you crossed ${g.id} in the open`);
  else if (g.kind === 'timed') addHeat(other, HEAT_TIMED_CROSS, `you crossed ${g.id} in its public window`);
  completeJobsForGate(g.id);
  applyZone(other);
}

function interact(): void {
  if (state.raid) return;
  if (state.shopOpen || state.handoffOpen || state.campOpen || state.channel || state.downed) return;
  if (state.inHinge) {
    if (state.room === 'hall') {
      const d = atHallDoor() ?? nearHallDoor(2.4);
      if (d) {
        exitThroughDoor(d.zone);
        return;
      }
      const mark = state.dialMark;
      if (nearInnerDoor() && isLabRoom(mark)) {
        enterRoom(mark);
        return;
      }
      if (nearDial()) {
        cycleDial();
        return;
      }
      if (nearBackDoor()) {
        cycleBackDoor();
        return;
      }
      addLog('Hinge Hall: walk out the Brass Door (Modern), Glass Door (Sci-fi), or Rune Door (Fantasy). Set the Room Dial to Map Room or Theatre to open the inner door.');
      refreshHud();
      return;
    }
    if (nearRoomDoor()) {
      toHall(state.room);
      return;
    }
    if (state.room === 'map' && nearMapTable()) {
      planCaper();
      return;
    }
    if (state.room === 'theatre' && nearVat()) {
      useVat();
      return;
    }
    addLog(state.room === 'map' ? 'Map Room: stand at the town model table to plan the caper.' : "Theatre: stand before Mother's vat on the dais.");
    refreshHud();
    return;
  }
  const job = jobHere();
  if (job) {
    doCaperJob(job);
    return;
  }
  const pk = nearestPickup();
  if (pk) {
    if (!addItem(pk.pickup.id)) {
      addLog('Bag is full (8 slots).');
    } else {
      pk.taken = true;
      pk.group.visible = false;
      addLog(`Took the ${pk.pickup.name} from the ${pk.pickup.source} (opens ${pk.pickup.id === 'keycard' ? 'B02' : pk.pickup.id === 'cipher' ? 'B05' : 'B06'}).`);
      addHeat(state.zone, HEAT_STEAL_KEY, 'you took the zone key from its landmark');
    }
    refreshHud();
    return;
  }
  const g = nearestGate();
  if (g) {
    tryStartCross(g);
    return;
  }
  if (isNearShop()) {
    openShop();
    return;
  }
  if (nearHingeFront()) {
    enterHinge(state.zone);
    return;
  }
  addLog('Nothing here. Timed: B01, B03, B10. Keyed: B02, B05, B06 (take the key first). Unstable: B07–B09 (always open; the hazard hurts without its ward).');
  refreshHud();
}

// ----- Hand-off through a timed gate (R12) -----
function partnerForGate(g: GateDef): { peer: PeerInfo; atGate: boolean; inOtherZone: boolean } | null {
  const other = gateOther(g);
  let bestOther: PeerInfo | null = null;
  let bestAny: PeerInfo | null = null;
  for (const p of peers.values()) {
    if (p.zone === other) {
      if (p.gateId === g.id) return { peer: p, atGate: true, inOtherZone: true };
      if (!bestOther || p.seen > bestOther.seen) bestOther = p;
    }
    if (!bestAny || p.seen > bestAny.seen) bestAny = p;
  }
  if (bestOther) return { peer: bestOther, atGate: false, inOtherZone: true };
  if (bestAny) return { peer: bestAny, atGate: false, inOtherZone: false };
  return null;
}

function peerAtGate(g: GateDef | null): PeerInfo | null {
  if (!g) return null;
  const other = gateOther(g);
  let best: PeerInfo | null = null;
  for (const p of peers.values()) {
    if (p.zone !== other || p.gateId !== g.id) continue;
    if (!best || p.seen > best.seen) best = p;
  }
  return best;
}

function handoffHint(g: GateDef): string {
  if (peerAtGate(g)) return `F — Hand off an item (partner ready at ${g.id})`;
  if (peers.size === 0) return `F — Hand off (needs a partner tab at ${g.id})`;
  return `F — Hand off (partner must stand at ${g.id} in ${PALETTES[gateOther(g)].title})`;
}

function handoffVm(): HandoffViewModel | null {
  const g = GATES.find((x) => x.id === state.handoffGateId);
  if (!g || !g.link.includes(state.zone)) return null;
  const other = gateOther(g);
  const st = gateStatus(g, state.elapsed);
  const partner = partnerForGate(g);
  return {
    zone: state.zone,
    gate: g,
    otherZone: other,
    windowOpen: st.open,
    windowLeft: st.remaining,
    partner: partner ? { zone: partner.peer.zone, atGate: partner.atGate, inOtherZone: partner.inOtherZone } : null,
    bag: state.bag,
    pendingItemId: state.handoffPending?.gateId === g.id ? state.handoffPending.itemId : null,
    myAtGate: isAtGate(g),
  };
}

function refreshHandoffUi(): void {
  if (!state.handoffOpen) return;
  const vm = handoffVm();
  if (vm) renderHandoff(handoffCard, vm);
}

function openHandoff(): void {
  if (state.shopOpen || state.handoffOpen || state.campOpen || state.channel || state.downed) return;
  const g = timedGateAtPlayer();
  if (!g) {
    addLog('Hand-off: stand at a timed gate (B01, B03, or B10) to pass a small item (R12).');
    refreshHud();
    return;
  }
  const st = gateStatus(g, state.elapsed);
  if (!st.open) {
    addLog(`Hand-off needs an open timed window. ${g.id} ${g.name} opens in ${formatMMSS(st.nextIn)}.`);
    refreshHud();
    return;
  }
  state.handoffOpen = true;
  state.handoffGateId = g.id;
  handoffOverlay.classList.remove('hidden');
  refreshHandoffUi();
  uiDirty = true;
}

function closeHandoff(): void {
  if (!state.handoffOpen) return;
  state.handoffOpen = false;
  handoffOverlay.classList.add('hidden');
  uiDirty = true;
}

function passItem(itemId: string): void {
  if (!state.handoffOpen) return;
  const g = GATES.find((x) => x.id === state.handoffGateId);
  if (!g) return;
  if (state.handoffPending) {
    addLog('Hand-off already in progress. Wait for your partner.');
    refreshHud();
    return;
  }
  const item = ITEM_BY_ID[itemId];
  if (!item || !isSmallItem(itemId)) {
    addLog('Only small items (resources and consumables) can pass through a breach (R12).');
    refreshHud();
    return;
  }
  if (!state.bag.some((s) => s.id === itemId && s.qty > 0)) return;
  if (!isAtGate(g)) {
    addLog(`Stand at ${g.id} ${g.name} to hand off an item.`);
    refreshHud();
    return;
  }
  const st = gateStatus(g, state.elapsed);
  if (!st.open) {
    addLog(`Hand-off failed: ${g.id} ${g.name} is closed.`);
    refreshHud();
    return;
  }
  const target = peerAtGate(g);
  if (!target) {
    addLog(`Hand-off failed: your partner must stand at ${g.id} ${g.name} in ${PALETTES[gateOther(g)].title}.`);
    refreshHud();
    return;
  }
  const id = Math.random().toString(36).slice(2, 10);
  state.handoffPending = { id, itemId, gateId: g.id, to: target.id };
  postParty({ type: 'handoff-offer', id, from: clientId, to: target.id, gateId: g.id, itemId });
  addLog(`Offering ${item.name} through ${g.id} ${g.name}...`);
  refreshHud();
  window.setTimeout(() => {
    if (state.handoffPending?.id !== id) return;
    state.handoffPending = null;
    addLog('Hand-off failed: no answer from your partner tab.');
    refreshHud();
  }, 2500);
}

function handleHandoffOffer(msg: { id: string; from: string; gateId: string; itemId: string }): void {
  const g = GATES.find((x) => x.id === msg.gateId);
  const item = ITEM_BY_ID[msg.itemId];
  const sender = peers.get(msg.from);
  let reason: string | null = null;
  if (!g || g.kind !== 'timed') reason = 'only timed gates take hand-offs.';
  else if (!item || !isSmallItem(msg.itemId)) reason = 'that item is not a small item.';
  else if (!g.link.includes(state.zone)) reason = 'wrong zone for this gate.';
  else if (state.downed) reason = 'your partner is downed.';
  else if (state.channel) reason = 'your partner is mid-crossing.';
  else if (!isAtGate(g)) reason = `your partner is not at ${g.id} ${g.name}.`;
  else if (!gateStatus(g, state.elapsed).open) reason = `${g.id} ${g.name} is closed in ${PALETTES[state.zone].title}.`;
  else if (!sender || sender.zone === state.zone || sender.gateId !== g.id) reason = 'your partner is not at this gate in the other zone.';
  else if (!addItem(msg.itemId)) reason = 'bag is full (8 slots).';
  postParty({ type: 'handoff-result', id: msg.id, from: clientId, to: msg.from, ok: !reason, reason: reason ?? '' });
  if (!reason && g && item) {
    const rose = clampHeat(state.heat[state.zone] + HEAT_HANDOFF) > state.heat[state.zone];
    addLog(
      `Partner passed ${item.name} through ${g.id} ${g.name}. You did not cross (R12).${rose ? ' Heat rose: hand-offs in the open are seen (R8).' : ''}`,
    );
    addHeat(state.zone, HEAT_HANDOFF, `a partner passed ${item.name} through ${g.id} in the open`);
    refreshHud();
  } else {
    addLog(`Hand-off refused: ${reason}`);
    refreshHud();
  }
}

function handleHandoffResult(msg: { id: string; ok: boolean; reason: string }): void {
  const pending = state.handoffPending;
  if (!pending || pending.id !== msg.id) return;
  const item = ITEM_BY_ID[pending.itemId];
  const g = GATES.find((x) => x.id === pending.gateId);
  state.handoffPending = null;
  if (msg.ok) {
    removeItem(pending.itemId);
    const where = g ? `${g.id} ${g.name}` : 'the gate';
    const rose = clampHeat(state.heat[state.zone] + HEAT_HANDOFF) > state.heat[state.zone];
    addLog(
      `Passed ${item?.name ?? 'item'} through ${where}. Neither player crossed (R12).${rose ? ' Heat rose: hand-offs in the open are seen (R8).' : ''}`,
    );
    addHeat(state.zone, HEAT_HANDOFF, `you passed ${item?.name ?? 'an item'} through ${g?.id ?? 'the gate'} in the open`);
  } else {
    addLog(`Hand-off failed: ${msg.reason || 'your partner refused.'}`);
  }
  refreshHud();
}

// ----- Jobs and ranks (planning/04-breacher-shops.md) -----
function completeJobsForGate(gateId: string): void {
  for (const z of ZONE_ORDER) {
    const id = state.activeJob[z];
    if (!id) continue;
    const job = jobFor(z, id);
    if (!job || job.gateId !== gateId) continue;
    state.activeJob[z] = null;
    if (!state.completedJobIds.includes(id)) state.completedJobIds.push(id);
    state.jobsDone[z]++;
    const before = shopRankFor(state.jobsDone[z] - 1);
    const after = shopRankFor(state.jobsDone[z]);
    state.currencies[z] += job.reward;
    addLog(
      `Job done for ${SHOPS[z].name}: ${job.title}. Paid ${moneyLabel(z, job.reward)}. (${state.jobsDone[z]} job${
        state.jobsDone[z] === 1 ? '' : 's'
      } done)`,
    );
    if (after > before) {
      addLog(`${SHOPS[z].name}: Rank ${after} — ${RANK_TITLES[after]}! New stock and services are open.`);
    }
  }
}

// Jobs turn over each game day: old jobs leave the board and active slots clear.
function syncDay(): void {
  const d = dayNumber(state.elapsed);
  if (d === state.day) return;
  state.day = d;
  const hadActive = ZONE_ORDER.some((z) => state.activeJob[z]);
  state.activeJob = { modern: null, scifi: null, fantasy: null };
  addLog(`Day ${d}: shop job boards turned over.${hadActive ? ' Your active job was dropped.' : ''}`);
  uiDirty = true;
}

function takeJob(id: string): void {
  const zone = state.zone;
  const job = getJobs(zone, state.day).find((j) => j.id === id);
  if (!job || state.completedJobIds.includes(id)) return;
  if (state.activeJob[zone]) {
    addLog(`You already have an active job from ${SHOPS[zone].name}. Finish it or drop it first.`);
    refreshHud();
    return;
  }
  state.activeJob[zone] = id;
  addLog(`Job taken (${SHOPS[zone].name}): ${job.title} — cross ${job.gateName}. Pay ${moneyLabel(zone, job.reward)}.`);
  refreshHud();
}

function dropJob(): void {
  const zone = state.zone;
  const id = state.activeJob[zone];
  if (!id) return;
  const job = jobFor(zone, id);
  state.activeJob[zone] = null;
  addLog(`Dropped job (${SHOPS[zone].name}): ${job?.title ?? 'job'}. It is still on the board today.`);
  refreshHud();
}

function rechargeKeyNow(): void {
  const zone = state.zone;
  if (shopRank(zone) < 3) return;
  const g = zoneKeyGate(zone);
  if (!g || !g.keyItem) return;
  if (keyCooldownLeft(g) <= 0) {
    addLog(`No key is recharging at ${SHOPS[zone].name}.`);
    refreshHud();
    return;
  }
  if (state.currencies[zone] < KEY_RECHARGE_PRICE) return;
  state.currencies[zone] -= KEY_RECHARGE_PRICE;
  state.keyReadyAt[g.keyItem] = 0;
  addLog(
    `Paid ${moneyLabel(zone, KEY_RECHARGE_PRICE)}: the ${KEY_KINDS[g.keyItem] ?? 'key'} is charged again (Rank 3 service).`,
  );
  refreshHud();
}

function nextTimedGateHint(zone: Zone): string {
  const rows = GATES.filter((g) => g.kind === 'timed' && g.link.includes(zone)).map((g) => ({
    g,
    st: gateStatus(g, state.elapsed),
  }));
  const open = rows.filter((r) => r.st.open).sort((a, b) => a.st.remaining - b.st.remaining)[0];
  if (open) return `${open.g.id} ${open.g.name} is open now: ${formatMMSS(open.st.remaining)} left.`;
  const next = rows.sort((a, b) => a.st.nextIn - b.st.nextIn)[0];
  if (!next) return 'No timed gate in this zone.';
  return `Next timed gate here: ${next.g.id} ${next.g.name}, opens in ${formatMMSS(next.st.nextIn)}.`;
}

function buyKeyHint(): void {
  const zone = state.zone;
  if (shopRank(zone) < 2) return;
  const steps = KEY_HINTS[zone];
  const i = state.keyHintLevel[zone];
  if (i >= steps.length) return;
  if (state.currencies[zone] < HINT_PRICE) return;
  state.currencies[zone] -= HINT_PRICE;
  state.keyHintLevel[zone] = i + 1;
  addLog(`Hint (${moneyLabel(zone, HINT_PRICE)}) step ${i + 1}/${steps.length}: ${steps[i]}`);
  refreshHud();
}

function buyGateHint(): void {
  const zone = state.zone;
  if (shopRank(zone) < 2) return;
  if (state.currencies[zone] < HINT_PRICE) return;
  state.currencies[zone] -= HINT_PRICE;
  const text = nextTimedGateHint(zone);
  state.gateHint[zone] = text;
  addLog(`Hint (${moneyLabel(zone, HINT_PRICE)}): ${text}`);
  refreshHud();
}

// ----- Shop actions -----
function openShop(): void {
  state.shopOpen = true;
  if (state.health < MAX_HEALTH && !state.downed) {
    state.health = MAX_HEALTH;
    addLog('Safe spot: health restored.');
  }
  shopOverlay.classList.remove('hidden');
  renderShop(shopCard, shopVm());
}

function closeShop(): void {
  state.shopOpen = false;
  shopOverlay.classList.add('hidden');
}

function buyItem(id: string): void {
  const item = ITEM_BY_ID[id];
  if (!item || item.zone !== state.zone || item.rank > shopRank(state.zone)) return;
  if (state.currencies[state.zone] < item.price) return;
  if (!addItem(id)) {
    addLog('Bag is full (8 slots).');
    refreshHud();
    return;
  }
  state.currencies[state.zone] -= item.price;
  addLog(`Bought ${item.name} for ${moneyLabel(state.zone, item.price)}.`);
  refreshHud();
}

function sellItem(id: string): void {
  const item = ITEM_BY_ID[id];
  if (!item || item.kind !== 'resource' || item.zone === state.zone) return;
  if (!state.bag.some((s) => s.id === id)) return;
  removeItem(id);
  state.currencies[state.zone] += SELL_RESOURCE_PRICE;
  addLog(`Sold 1 ${item.name} for ${moneyLabel(state.zone, SELL_RESOURCE_PRICE)}.`);
  refreshHud();
}

function exchange(from: Zone, to: Zone): void {
  if (from === to || state.currencies[from] < EXCHANGE_AMOUNT) return;
  const out = Math.floor(EXCHANGE_AMOUNT * (1 - EXCHANGE_FEE));
  state.currencies[from] -= EXCHANGE_AMOUNT;
  state.currencies[to] += out;
  addLog(`Exchanged ${EXCHANGE_AMOUNT} ${SHOPS[from].unit} → ${out} ${SHOPS[to].unit}. Fee 10%.`);
  refreshHud();
}

// Marrow Tonic (Caper 2): brew a batch of 3 for 30 local money, sell a bottle for 20 in any layer.
function charityDay(pay: 'money' | 'tonic'): void {
  const zone = state.zone;
  if (state.suspicion[zone] <= 0) {
    addLog(`No Suspicion to lower in ${PALETTES[zone].title}.`);
    refreshHud();
    return;
  }
  if (pay === 'money') {
    if (state.currencies[zone] < CHARITY_COST) return;
    state.currencies[zone] -= CHARITY_COST;
  } else {
    if (!state.tonicRecipe || state.tonicBottles < TONIC_BATCH) return;
    state.tonicBottles -= TONIC_BATCH;
  }
  addSuspicion(
    zone,
    -1,
    pay === 'money'
      ? `charity day (${moneyLabel(zone, CHARITY_COST)})`
      : `charity day (${TONIC_BATCH} Marrow Tonic bottles)`,
  );
  refreshHud();
}

function brewTonic(): void {
  if (!state.tonicRecipe) return;
  if (state.currencies[state.zone] < TONIC_BATCH_COST) return;
  state.currencies[state.zone] -= TONIC_BATCH_COST;
  state.tonicBottles += TONIC_BATCH;
  addLog(`You bottle a Marrow Tonic batch: ${TONIC_BATCH} bottles for ${moneyLabel(state.zone, TONIC_BATCH_COST)}.`);
  refreshHud();
}

function sellTonic(): void {
  if (!state.tonicRecipe || state.tonicBottles <= 0) return;
  state.tonicBottles -= 1;
  state.currencies[state.zone] += TONIC_PRICE;
  state.tonicDoses += 1;
  addLog(`Sold 1 Marrow Tonic for ${moneyLabel(state.zone, TONIC_PRICE)} (bottle ${state.tonicDoses} sold or given).`);
  if (state.tonicDoses >= TONIC_HUM_AT && !state.tonicHummed) {
    state.tonicHummed = true;
    addLog(
      "The 10th bottle hums the Doctor's laugh. Auditor Halden Vex hears it through her Kestrel monitoring contract, which covers all three layers. (Caper 4 hook.)",
    );
  }
  refreshHud();
}

function waitAtShop(kind: 'storm' | 'dusk'): void {
  if (!state.shopOpen) return;
  if (state.chase) {
    addLog('You cannot wait during a chase (R30).');
    refreshHud();
    return;
  }
  const before = state.elapsed;
  state.elapsed = kind === 'storm' ? nextStormWindow(state.elapsed) : nextDusk(state.elapsed);
  const waited = state.elapsed - before;
  const openStorm = openStormWindowAt(state.elapsed);
  addLog(
    `You wait ${Math.round(waited)} game minutes. Time is now ${formatDayClock(state.elapsed)} (${
      isDark(state.elapsed) ? 'dark' : 'light'
    })${openStorm ? ` — storm window open in ${PALETTES[openStorm].title}` : ''}.`,
  );
  syncDay();
  refreshHud();
}

shopCard.addEventListener('click', (e) => {
  const target = (e.target as HTMLElement).closest<HTMLElement>('[data-action]');
  if (!target || (target as HTMLButtonElement).disabled) return;
  const action = target.dataset.action;
  if (action === 'close') closeShop();
  else if (action === 'buy') buyItem(target.dataset.id ?? '');
  else if (action === 'sell') sellItem(target.dataset.id ?? '');
  else if (action === 'exchange') exchange(target.dataset.from as Zone, target.dataset.to as Zone);
  else if (action === 'tonic-brew') brewTonic();
  else if (action === 'tonic-sell') sellTonic();
  else if (action === 'charity-money') charityDay('money');
  else if (action === 'charity-tonic') charityDay('tonic');
  else if (action === 'wait-storm') waitAtShop('storm');
  else if (action === 'wait-dusk') waitAtShop('dusk');
  else if (action === 'job-take') takeJob(target.dataset.id ?? '');
  else if (action === 'job-drop') dropJob();
  else if (action === 'recharge-key') rechargeKeyNow();
  else if (action === 'hint-key') buyKeyHint();
  else if (action === 'hint-gate') buyGateHint();
});

shopOverlay.addEventListener('click', (e) => {
  if (e.target === shopOverlay) closeShop();
});

handoffCard.addEventListener('click', (e) => {
  const target = (e.target as HTMLElement).closest<HTMLElement>('[data-action]');
  if (!target || (target as HTMLButtonElement).disabled) return;
  if (target.dataset.action === 'close') closeHandoff();
  else if (target.dataset.action === 'pass') passItem(target.dataset.id ?? '');
});

handoffOverlay.addEventListener('click', (e) => {
  if (e.target === handoffOverlay) closeHandoff();
});

// ----- Camp / Crawler: prepare screen, stash, Garage (planning/23 step 4) -----
const CAMP_STORAGE_KEY = 'breachline.camp.v1';

function saveCamp(): void {
  try {
    localStorage.setItem(CAMP_STORAGE_KEY, saveToText({ camp: state.camp }));
  } catch {
    /* storage can be off in a private tab */
  }
}

function loadCamp(): void {
  try {
    const raw = localStorage.getItem(CAMP_STORAGE_KEY);
    if (!raw) return;
    const file = parseSave(raw);
    if (!file) return;
    const loaded = parseCampState((file.state as { camp?: unknown }).camp);
    if (loaded) {
      state.camp = loaded;
      campNormalizeLoadout(state.camp);
    }
  } catch {
    /* ignore a broken or blocked save */
  }
}

function campVm(): CampViewModel {
  campNormalizeLoadout(state.camp);
  const rs = state.raid;
  const resultNote = rs && rs.phase !== 'active' ? resultSummary(rs) : null;
  const crew: CampCrewMember[] = [
    {
      id: clientId,
      label: 'You',
      note: `${
        state.inHinge ? (state.room === 'hall' ? 'The Hinge' : `The Hinge · ${ROOM_NAMES[state.room]}`) : PALETTES[state.zone].title
      } · this tab`,
      isYou: true,
      hidden: document.hidden,
    },
  ];
  for (const p of [...peers.values()].sort((a, b) => b.seen - a.seen)) {
    crew.push({
      id: p.id,
      label: 'Crew tab',
      note: `${PALETTES[p.zone].title} · ${p.hidden ? 'hidden tab' : 'active tab'}`,
      isYou: false,
      hidden: p.hidden,
    });
  }
  return {
    camp: state.camp,
    crew: crew.slice(0, campCrewMax()),
    crewMax: campCrewMax(),
    raidActive: !!rs && rs.phase === 'active',
    resultNote,
    canLeaveRaid: !!rs && rs.phase !== 'active',
    inHinge: state.inHinge,
  };
}

function openCamp(): void {
  if (state.shopOpen) closeShop();
  if (state.handoffOpen) closeHandoff();
  if (state.raid && state.raid.phase === 'active') {
    addLog('Camp is closed during a raid. Finish or lose the raid, then press C.');
    refreshHud();
    return;
  }
  if (state.channel || state.downed) {
    addLog('Camp is not available while downed or mid-crossing.');
    refreshHud();
    return;
  }
  state.campOpen = true;
  campOverlay.classList.remove('hidden');
  renderCamp(campCard, campVm());
  uiDirty = true;
}

function closeCamp(): void {
  if (!state.campOpen) return;
  state.campOpen = false;
  campOverlay.classList.add('hidden');
  uiDirty = true;
}

function startRaidFromCamp(): void {
  campNormalizeLoadout(state.camp);
  const mode = state.camp.loadout;
  if (!campCanStart(state.camp, mode)) {
    addLog('Garage: no mecha ready. Build one (4 common + 2 rare parts) or raid on foot.');
    refreshHud();
    return;
  }
  if (mode === 'mecha' && state.camp.mechas === 0 && state.camp.oldMechas > 0) {
    state.camp.oldMechas -= 1;
    saveCamp();
  }
  closeCamp();
  enterRaid(mode, 0);
}

function leaveRaidToHinge(): void {
  if (!state.raid || state.raid.phase === 'active') return;
  closeCamp();
  state.raid = null;
  campBtn.classList.remove('hidden');
  zoneBanner.classList.remove('catch-flash');
  resetRaidHold();
  raidDevHold = false;
  raidMoving = false;
  setOldMechaBlocker(true);
  raidView.group.visible = false;
  enterHinge('modern');
  addLog('You return to the safe hub. Enter the crawler camp with C to plan the next raid.');
  refreshHud();
}

function onCampAction(action: string, id: string): void {
  if (action === 'close') {
    closeCamp();
  } else if (action === 'start') {
    startRaidFromCamp();
  } else if (action === 'goal') {
    if (RAID_GOALS.some((g) => g.id === id)) {
      state.camp.goal = id as CampState['goal'];
      saveCamp();
      addLog(`Raid goal set: ${RAID_GOALS.find((g) => g.id === id)?.name}.`);
      refreshHud();
    }
  } else if (action === 'loadout') {
    if (id === 'foot' || id === 'mecha') {
      if (id === 'mecha' && !campCanStart(state.camp, 'mecha')) {
        addLog('Garage: no mecha ready. Build one or raid on foot.');
        refreshHud();
        return;
      }
      state.camp.loadout = id;
      saveCamp();
      addLog(`Loadout: ${id === 'mecha' ? 'in a mecha' : 'on foot'}.`);
      refreshHud();
    }
  } else if (action === 'build') {
    if (campBuildMecha(state.camp)) {
      saveCamp();
      addLog('Garage: built a mecha (spent 4 common parts and 2 rare parts).');
    } else {
      addLog('Garage: need 4 common parts and 2 rare parts to build a mecha.');
    }
    refreshHud();
  } else if (action === 'crawler') {
    if (id === 'solo' || id === 'friend') {
      state.camp.crawlerMode = id;
      saveCamp();
      addLog(
        id === 'friend'
          ? 'Crawler: friend session selected. Other tabs on this browser join the camp crew (max 6).'
          : 'Crawler: solo raid selected (AI only).',
      );
      refreshHud();
    }
  } else if (action === 'leave-raid') {
    leaveRaidToHinge();
  }
}

campCard.addEventListener('click', (e) => {
  const target = (e.target as HTMLElement).closest<HTMLElement>('[data-action]');
  if (!target || (target as HTMLButtonElement).disabled) return;
  onCampAction(target.dataset.action ?? '', target.dataset.id ?? '');
});
campOverlay.addEventListener('click', (e) => {
  if (e.target === campOverlay) closeCamp();
});
campBtn.addEventListener('click', () => openCamp());

// ----- Raid slice: first greybox depot (planning/27-raid-slice-handoff.md) -----
let raidDevHold = false;
let raidCommitted = false;
let raidHoldKey = '';
let raidHoldTime = 0;
let raidMoving = false;
let raidStartMode: MoveMode = 'foot';
let raidStartSpawn = 0;

function raidWalkable(x: number, z: number): boolean {
  const rs = state.raid;
  if (!rs) return true;
  const mode = rs.phase === 'active' ? rs.mode : 'foot';
  return !raidBlocked(x, z, mode === 'mecha' ? RAID_PROPS.mechaRadius : RAID_PROPS.footRadius, mode);
}

// The old mecha blocks its bay spot only while it stands there (not while boarded, not while parked elsewhere).
function syncOldMechaBlocker(): void {
  const rs = state.raid;
  if (!rs) {
    setOldMechaBlocker(true);
    return;
  }
  setOldMechaBlocker(!rs.oldMecha.boarded && rs.parked?.kind !== 'old');
}

function resetRaidHold(): void {
  raidHoldKey = '';
  raidHoldTime = 0;
}

function applyRaidSky(rs: RaidState): void {
  const storm = heavyExitState(rs) === 'storm';
  if (!(scene.background instanceof THREE.Color)) scene.background = new THREE.Color();
  (scene.background as THREE.Color).setHex(storm ? 0x2a1712 : 0x9a8d7d);
  const fog = scene.fog as THREE.FogExp2;
  fog.color.setHex(storm ? 0x7a3b2c : 0xb3a48f);
  fog.density = storm ? 0.022 : 0.007;
  scene.environment = storm ? raidView.envStorm : raidView.envDay;
  scene.environmentIntensity = storm ? 0.5 : 0.85;
  const tint = storm ? [1.0, 0.78, 0.66] : [1.03, 0.98, 0.9];
  (gradePass.uniforms.uTint.value as THREE.Color).setRGB(tint[0], tint[1], tint[2]);
  gradePass.uniforms.uVignette.value = storm ? 0.5 : 0.34;
  renderer.toneMappingExposure = storm ? 1.0 : 1.18;
  bloomPass.strength = storm ? 0.4 : 0.45;
  bloomPass.radius = 0.5;
  bloomPass.threshold = 0.72;
  raidView.setStorm(storm);
  lastSkyKey = storm ? 'raid-storm' : 'raid';
}

// Raid camera wall test: keep the third-person camera in front of walls behind the player.
// It passes the ray height so the camera can look over low crates, tanks and pipes.
function raidCamBlocked(x: number, z: number, y: number): boolean {
  return raidCameraBlocked(x, z, y, 0.45);
}

// Town camera wall test: buildings, the Hinge front and the Tower block the camera below their roofs.
function townCamBlocked(x: number, z: number, y: number): boolean {
  return cameraBlocked(x, z, y, 0.35);
}

function enterRaid(mode: MoveMode, spawnIndex = 0): void {
  closeShop();
  closeHandoff();
  closeCamp();
  state.channel = null;
  state.hazardHit = null;
  state.downed = null;
  player.setDowned(false);
  endChase('');
  hideGuards();
  state.inHinge = false;
  state.room = 'hall';
  const rs = createRaidState(mode, state.camp.goal);
  state.raid = rs;
  raidCommitted = false;
  raidStartMode = mode;
  raidStartSpawn = spawnIndex;
  syncOldMechaBlocker();
  hinge.group.visible = false;
  mapRoom.group.visible = false;
  theatre.group.visible = false;
  for (const z of ZONE_ORDER) zoneWorlds[z].group.visible = false;
  raidView.group.visible = true;
  const spawns = mode === 'mecha' ? RAID_SPAWNS_MECHA : RAID_SPAWNS_FOOT;
  const sp = spawns[((spawnIndex % spawns.length) + spawns.length) % spawns.length];
  player.setCollision(raidWalkable, () => 0);
  player.setCameraClamp(null);
  player.setCameraBlocked(raidCamBlocked);
  player.placeAt(sp.x, sp.z);
  player.camYaw = 0;
  player.camPitch = mode === 'mecha' ? 0.42 : 0.5;
  player.camDist = mode === 'mecha' ? 16 : 12.5;
  resetRaidHold();
  raidDevHold = false;
  raidMoving = false;
  applyRaidSky(rs);
  document.body.dataset.zone = 'raid';
  uiDirty = true;
  const goal = raidGoalState(rs).def;
  state.log.length = 0;
  campBtn.classList.add('hidden');
  zoneBanner.classList.remove('catch-flash');
  addLog(
    mode === 'mecha'
      ? 'Raid start: in a mecha at the south spawn. Heavy exit opens at 2:00, closes with the storm at 4:00. Mechas are loud.'
      : 'Raid start: on foot at the north spawn. Small exits are open from the start. The old mecha starts in 30 s, then boards in 2 s. On foot is quiet.',
  );
  addLog(`Goal: ${goal.name}. Raid clock ${Math.round(RAID_PROPS.raidSecondsFirstTest / 60)} min. Hold E for actions. Guards patrol the depot and react to noise.`);
  refreshHud();
}

function restartRaid(): void {
  enterRaid(raidStartMode, raidStartSpawn);
}

function resultSummary(rs: RaidState): string {
  const g = raidGoalState(rs);
  if (rs.phase === 'escaped') {
    return `Kept: ${raidResultLine(rs)}. Goal "${g.def.name}" ${g.done ? 'done' : 'not met'}.`;
  }
  if (rs.lostReason === 'caught') {
    return `Caught by ${rs.caughtBy === 'big' ? 'a big guard' : 'a small scout'}. Bag${rs.startMode === 'mecha' ? ' and mecha' : ''} lost. Goal "${g.def.name}" not met.`;
  }
  return `The raid timer ran out. Loot lost. Goal "${g.def.name}" not met.`;
}

function commitRaidResult(rs: RaidState): void {
  if (raidCommitted) return;
  raidCommitted = true;
  const report = campCommitRaid(state.camp, rs);
  campNormalizeLoadout(state.camp);
  saveCamp();
  if (report.outcome === 'escaped') {
    const added = (['common', 'rare', 'heavy', 'fuel'] as const)
      .filter((k) => report.added[k] > 0)
      .map((k) => `${report.added[k]} ${LOOT_META[k].name}`)
      .join(', ');
    addLog(
      `Stash: ${added || 'nothing new'}.${report.oldMechasGained ? ' Old mecha added to the stash.' : ''}${
        report.lostMecha ? ' The brought mecha was left behind and is lost.' : ''
      } Goal "${report.goalName}" ${report.goalDone ? 'done' : 'not met'}. C — camp.`,
    );
  } else {
    addLog(
      `Raid lost: goal "${report.goalName}" not met.${report.lostMecha ? ' The brought mecha is lost.' : ''} Stash unchanged. C — camp.`,
    );
  }
}

function finishRaidHold(rs: RaidState, action: RaidAction): void {
  switch (action.kind) {
    case 'pickup': {
      const loot = action.targetId ? raidLootById(action.targetId) : undefined;
      if (action.targetId && raidTakeLoot(rs, action.targetId)) {
        const meta = loot ? LOOT_META[loot.kind] : null;
        raidEmitNoise(rs, player.x, player.z, 'pickup');
        addLog(
          rs.mode === 'mecha'
            ? `Picked up ${meta?.name ?? 'loot'} (heavy bag ${rs.heavy.length} / ${RAID_PROPS.bagHeavyInMecha}).`
            : `Picked up ${meta?.name ?? 'loot'} (small bag ${rs.small.length} / ${RAID_PROPS.bagSmallOnFoot}).`,
        );
      }
      break;
    }
    case 'startOld': {
      if (raidStartOld(rs)) {
        raidEmitNoise(rs, player.x, player.z, 'startOld');
        addLog('The old mecha starts: 30 s done. The bay alarm is on. Loud noise carries across the depot. Hold E to board it (2 s).');
      }
      break;
    }
    case 'boardOld': {
      if (raidBoardOld(rs)) {
        raidEmitNoise(rs, player.x, player.z, 'board');
        syncOldMechaBlocker();
        player.camDist = 16;
        player.camPitch = 0.42;
        addLog('You board the old mecha. Drive out the old bay wide gate to the heavy exit.');
      }
      break;
    }
    case 'boardParked': {
      if (raidBoardParked(rs)) {
        raidEmitNoise(rs, player.x, player.z, 'board');
        syncOldMechaBlocker();
        player.camDist = 16;
        player.camPitch = 0.42;
        addLog(rs.mechaKind === 'old' ? 'You board the old mecha.' : 'You board the mecha.');
      }
      break;
    }
    case 'leave': {
      if (raidLeaveMecha(rs, player.x, player.z, player.facing)) {
        raidEmitNoise(rs, player.x, player.z, 'board');
        syncOldMechaBlocker();
        player.camDist = 12.5;
        player.camPitch = 0.5;
        addLog('You leave the mecha. Your heavy bag stays with it.');
      }
      break;
    }
    default:
      break;
  }
  uiDirty = true;
}

function stepRaid(dt: number, input: { forward: number; strafe: number }): void {
  const rs = state.raid!;
  if (rs.phase !== 'active') {
    raidMoving = false;
    player.update(dt, { forward: 0, strafe: 0 }, 0);
    return;
  }
  const eHeld = keys.has('KeyE') || raidDevHold;
  const action = raidActionAt(rs, player.x, player.z);
  const isCall = !!action && (action.kind === 'smallExit' || action.kind === 'heavyExit');
  const callable = action && !action.blocked && isCall;
  const holdable = action && !action.blocked && !isCall;
  const busy = eHeld && !!action && !action.blocked;

  // Exit call: reset when E is released, the zone is left, or the heavy exit closes.
  if (rs.call) {
    const stillHere = !!callable && action!.key === rs.call.exitId && eHeld;
    const heavyClosed = rs.call.exitId === HEAVY_EXIT_ID && heavyExitState(rs) !== 'open';
    if (!stillHere || heavyClosed) rs.call = null;
  }
  // Hold progress: reset on a new action or when E is released.
  if (eHeld && holdable) {
    if (raidHoldKey !== action!.key) {
      raidHoldKey = action!.key;
      raidHoldTime = 0;
    }
  } else {
    resetRaidHold();
  }

  if (eHeld && holdable) {
    raidHoldTime += dt;
    if (raidHoldTime >= action!.seconds) {
      resetRaidHold();
      finishRaidHold(rs, action!);
    }
  } else if (eHeld && callable) {
    if (!rs.call || rs.call.exitId !== action!.key) {
      rs.call = { exitId: action!.key, progress: 0 };
      rs.callNoiseClock = 0;
    }
    rs.call.progress += dt;
    if (rs.call.progress >= action!.seconds) {
      const exitId = rs.call.exitId;
      if (raidEscape(rs, exitId)) {
        const exit = RAID_EXITS.find((e) => e.id === exitId);
        addLog(`Escaped through ${exit?.name ?? 'the exit'}! ${resultSummary(rs)} Press R to restart or C for camp.`);
        commitRaidResult(rs);
        resetRaidHold();
        uiDirty = true;
      }
    }
  }

  if (rs.phase !== 'active') {
    raidMoving = false;
    player.update(dt, { forward: 0, strafe: 0 }, 0);
    return;
  }
  const speed = rs.mode === 'mecha' ? RAID_PROPS.mechaSpeed : RAID_PROPS.footSpeed;
  raidMoving = !busy && (input.forward !== 0 || input.strafe !== 0);
  player.update(dt, busy ? { forward: 0, strafe: 0 } : input, speed);

  // Noise, AI and the raid clock see the player's new position this step.
  tickRaid(rs, dt, { x: player.x, z: player.z, moving: raidMoving });
  if (rs.phase !== 'active') {
    commitRaidResult(rs);
    resetRaidHold();
    raidMoving = false;
    addLog(
      rs.lostReason === 'caught'
        ? `Raid lost: ${resultSummary(rs)} Press R to restart or C for camp.`
        : `Raid lost: ${resultSummary(rs)} Press R to restart or C for camp.`,
    );
    uiDirty = true;
    player.update(dt, { forward: 0, strafe: 0 }, 0);
  }
}

function raidPrompt(): Prompt | null {
  const rs = state.raid!;
  if (rs.phase === 'escaped') {
    return { text: `ESCAPED — ${resultSummary(rs)} R — Restart · C — Camp`, tone: 'ok' };
  }
  if (rs.phase === 'lost') {
    return {
      text: `${rs.lostReason === 'caught' ? 'CAUGHT' : 'LOST'} — ${resultSummary(rs)} R — Restart · C — Camp`,
      tone: 'warn',
    };
  }
  if (rs.catchWarning) {
    return { text: 'Caught in 1.5 s - move!', tone: 'warn', flash: true };
  }
  const action = raidActionAt(rs, player.x, player.z);
  if (!action) return null;
  if (action.blocked) return { text: action.blocked, tone: 'warn' };
  const isCall = action.kind === 'smallExit' || action.kind === 'heavyExit';
  let progress: number | undefined;
  if (isCall) {
    if (rs.call && rs.call.exitId === action.key) progress = rs.call.progress / action.seconds;
  } else if (raidHoldKey === action.key && raidHoldTime > 0) {
    progress = raidHoldTime / action.seconds;
  }
  const extra = isCall
    ? 'Stay in the zone. Leaving or releasing E resets the call'
    : rs.spawnProtection > 0
      ? `Spawn protection ${Math.ceil(rs.spawnProtection)} s`
      : undefined;
  return { text: action.label, progress, tone: 'ok', extra };
}

function refreshRaidHud(): void {
  const rs = state.raid!;
  if (!rs) return;
  bagCount.textContent = `${rs.small.length} / ${RAID_PROPS.bagSmallOnFoot} small · ${rs.heavy.length} / ${RAID_PROPS.bagHeavyInMecha} heavy`;
  const smallSlots: string[] = [];
  for (let i = 0; i < RAID_PROPS.bagSmallOnFoot; i++) {
    const k = rs.small[i];
    smallSlots.push(
      k
        ? `<div class="slot" title="${LOOT_META[k].name}"><span class="slot-name">${LOOT_META[k].name}</span><span class="slot-kind">small</span></div>`
        : `<div class="slot empty">${i === 0 ? 'small' : '—'}</div>`,
    );
  }
  const heavySlots: string[] = [];
  for (let i = 0; i < RAID_PROPS.bagHeavyInMecha; i++) {
    const k = rs.heavy[i];
    heavySlots.push(
      k
        ? `<div class="slot" title="${LOOT_META[k].name}"><span class="slot-name">${LOOT_META[k].name}</span><span class="slot-kind">heavy</span></div>`
        : `<div class="slot empty">${i === 0 ? 'heavy' : '—'}</div>`,
    );
  }
  bagEl.innerHTML = `<div class="bag-row bag-small">${smallSlots.join('')}</div><div class="bag-row bag-heavy">${heavySlots.join('')}</div>`;
  logEl.innerHTML = state.log
    .slice(-7)
    .reverse()
    .map((l) => `<div class="log-line">${l.replace(/&/g, '&amp;').replace(/</g, '&lt;')}</div>`)
    .join('');
  if (state.campOpen) renderCamp(campCard, campVm());
}

function tickRaidHud(prompt: Prompt | null): void {
  const rs = state.raid!;
  const left = raidSecondsLeft(rs);
  const phase = raidPhaseLabel(rs);
  clockTime.textContent = formatMMSS(left / 60);
  clockPhase.textContent = phase;
  clockPhase.classList.toggle('dark', phase !== 'RAID');
  clockPhase.classList.toggle('storm', phase === 'STORM');
  downedBanner.classList.add('hidden');
  campBtn.classList.toggle('hidden', rs.phase === 'active');
  zoneBanner.classList.toggle('catch-flash', rs.phase === 'active' && !!rs.catchWarning);
  const zoneId = raidZoneAt(player.x, player.z);
  const goal = raidGoalState(rs);
  const activeAi = rs.ai.filter((a) => a.active).length;
  zoneName.textContent = 'DEPOT RAID';
  zoneSub.textContent = `${raidZoneName(zoneId)} · ${raidModeLabel(rs)} · Goal: ${goal.def.name}`;
  bannerTitle.textContent = rs.phase === 'escaped' ? 'ESCAPED' : rs.phase === 'lost' ? 'LOST' : phase === 'STORM' ? 'STORM' : 'DEPOT RAID';
  bannerSub.textContent =
    rs.phase === 'escaped'
      ? resultSummary(rs)
      : rs.phase === 'lost'
        ? resultSummary(rs)
        : `${raidZoneName(zoneId)} · ${raidModeLabel(rs)} · ${formatMMSS(left / 60)} left · Goal: ${goal.def.name} ${goal.progress}`;
  gatesTitle.textContent = 'Raid board';
  const rows: string[] = [];
  rows.push(
    `<div class="gate-row${goal.done ? ' open' : ''}"><div><strong>Goal</strong> · ${goal.def.name}</div><div class="gate-state">${goal.progress}${
      goal.done ? ' · done' : ''
    }</div></div>`,
  );
  rows.push(
    `<div class="gate-row"><div><strong>Guards</strong> · active: ${activeAi}</div><div class="gate-state">${
      rs.noises.length > 0 ? `${rs.noises.length} noise circle${rs.noises.length === 1 ? '' : 's'}` : 'quiet'
    }</div></div>`,
  );
  for (const e of RAID_EXITS) {
    if (e.kind === 'small') {
      const calling = rs.call?.exitId === e.id;
      const secs = calling ? Math.max(0, Math.ceil(RAID_PROPS.callSmallExitSeconds - (rs.call?.progress ?? 0))) : 0;
      rows.push(
        `<div class="gate-row open"><div><strong>${e.name}</strong></div><div class="gate-state">${
          calling ? `calling · ${secs} s` : `OPEN · ${RAID_PROPS.callSmallExitSeconds} s call on foot`
        }</div></div>`,
      );
    } else {
      const st = heavyExitState(rs);
      const calling = rs.call?.exitId === e.id;
      const secs = calling ? Math.max(0, Math.ceil(RAID_PROPS.callHeavyExitSeconds - (rs.call?.progress ?? 0))) : 0;
      const status =
        rs.phase !== 'active'
          ? rs.phase === 'escaped'
            ? 'raid over'
            : 'lost'
          : calling
            ? `calling · ${secs} s`
            : st === 'closed'
              ? `opens in ${formatMMSS((RAID_PROPS.heavyExitOpensAtSeconds - rs.time) / 60)}`
              : st === 'open'
                ? `OPEN · ${RAID_PROPS.callHeavyExitSeconds} s call in a mecha`
                : 'closed by storm';
      rows.push(
        `<div class="gate-row${st === 'open' || calling ? ' open' : ''}"><div><strong>${e.name}</strong></div><div class="gate-state">${status}</div></div>`,
      );
    }
  }
  const nearestSmall = RAID_EXITS.filter((e) => e.kind === 'small')
    .map((e) => ({ exit: e, dist: Math.hypot(player.x - e.x, player.z - e.z) }))
    .sort((a, b) => a.dist - b.dist)[0];
  const oldPos = rs.parked?.kind === 'old' ? rs.parked : RAID_OLD_MECHA;
  const oldDistance = rs.oldMecha.boarded ? 0 : Math.hypot(player.x - oldPos.x, player.z - oldPos.z);
  if (nearestSmall) {
    rows.push(
      `<div class="gate-row"><div><strong>Nearest small exit</strong> · ${nearestSmall.exit.name} ${Math.round(nearestSmall.dist)} m</div><div class="gate-state">Old mecha ${Math.round(oldDistance)} m</div></div>`,
    );
  }
  const oldStatus = rs.oldMecha.started
    ? rs.oldMecha.boarded
      ? 'riding it'
      : rs.parked?.kind === 'old'
        ? 'started · parked'
        : 'started · board it (2 s)'
    : 'not started · 30 s start in the old bay';
  rows.push(
    `<div class="gate-row${rs.oldMecha.started ? ' open' : ''}"><div><strong>Old mecha</strong></div><div class="gate-state">${oldStatus}</div></div>`,
  );
  gatesEl.innerHTML = rows.join('');
  renderPrompt(prompt);
  drawMinimap(minimapEl, { rs, x: player.x, z: player.z, facing: player.facing });
}

// ----- Input -----
const keys = new Set<string>();
const MOVE_CODES = new Set(['KeyW', 'KeyA', 'KeyS', 'KeyD', 'ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight']);

window.addEventListener('keydown', (e) => {
  if (MOVE_CODES.has(e.code)) {
    e.preventDefault();
    keys.add(e.code);
    return;
  }
  if (e.repeat) return;
  if (state.raid) {
    if (e.code === 'KeyE') keys.add('KeyE');
    else if (e.code === 'KeyR') restartRaid();
    else if (e.code === 'KeyV') toggleView();
    else if (e.code === 'KeyC') openCamp();
    return;
  }
  if (e.code === 'Escape') {
    if (state.campOpen) closeCamp();
    else if (state.shopOpen) closeShop();
    else if (state.handoffOpen) closeHandoff();
    return;
  }
  if (e.code === 'KeyC') openCamp();
  if (state.campOpen) return;
  if (e.code === 'KeyE') interact();
  if (e.code === 'KeyF') openHandoff();
  if (e.code === 'KeyR') lockAction();
  if (e.code === 'KeyV') toggleView();
});
window.addEventListener('keyup', (e) => keys.delete(e.code));
window.addEventListener('blur', () => keys.clear());

document.querySelectorAll<HTMLButtonElement>('[data-speed]').forEach((btn) => {
  btn.addEventListener('click', () => {
    state.speed = Number(btn.dataset.speed);
    state.paused = false;
  });
});
pauseBtn.addEventListener('click', () => {
  state.paused = !state.paused;
});

function toggleView(): void {
  const v = player.toggleView();
  viewBtn.textContent = v === 'first' ? '1st' : '3rd';
  viewBtn.title = v === 'first' ? 'Switch to third-person view (V)' : 'Switch to first-person view (V)';
  addLog(`Camera: ${v === 'first' ? 'first person' : 'third person'}. Press V to switch.`);
  refreshHud();
}

viewBtn.addEventListener('click', toggleView);

const dom = renderer.domElement;
let dragging = false;
let lastX = 0;
let lastY = 0;
dom.addEventListener('pointerdown', (e) => {
  dragging = true;
  lastX = e.clientX;
  lastY = e.clientY;
  dom.setPointerCapture(e.pointerId);
});
dom.addEventListener('pointermove', (e) => {
  if (!dragging) return;
  const dx = e.clientX - lastX;
  const dy = e.clientY - lastY;
  lastX = e.clientX;
  lastY = e.clientY;
  player.camYaw -= dx * 0.006;
  player.setPitch(player.camPitch + dy * 0.004);
});
dom.addEventListener('pointerup', (e) => {
  dragging = false;
  try {
    dom.releasePointerCapture(e.pointerId);
  } catch {
    /* pointer already released */
  }
});
dom.addEventListener('pointercancel', () => {
  dragging = false;
});
dom.addEventListener(
  'wheel',
  (e) => {
    e.preventDefault();
    if (player.view === 'third') {
      player.camDist = THREE.MathUtils.clamp(player.camDist + e.deltaY * 0.012, 6.5, 24);
    }
  },
  { passive: false },
);

// ----- Start -----
addLog('Breachline — Hinge start. You are Doctor Lazarus Marrow in the Hinge Hall.');
addLog('Walk through the Brass Door (Modern), Glass Door (Sci-fi), or Rune Door (Fantasy) to step out into the town.');
addLog('Lab: set the Room Dial to Map Room or Theatre to open the inner door on the north-east wall. Plan The Borrowed Thunder in the Map Room, then do the three glowing jobs in the town.');
addLog('In town: buy gear at the Market shop (L5), take the keys from their landmarks, and use the breaches.');
addLog('Timed: B01, B03, B10. Keyed: B02, B05, B06. Unstable: B07–B09 (always open; the hazard hurts without its ward).');
addLog('Health 100. Hazard: 10 health/s. Zero health: downed 30 s, then wake at the zone shop (R16, R19–R20).');
addLog('Shop jobs: take a job at the Market shop. Finish 3 jobs for Rank 2, 8 for Rank 3. Wards, anchors and key recharge need Rank 3.');
addLog('R12 hand-off: open a second tab with ?zone=scifi (or ?zone=fantasy). Stand at an open timed gate and press F.');
addLog('Crawler camp: press C (or the Camp button) to pick a raid goal, foot kit or mecha, see your stash and build a mecha in the Garage. Old mecha or extract, then keep it in the stash.');
loadCamp();
const requestedZone = new URLSearchParams(location.search).get('zone');
const startZone: Zone | null =
  requestedZone === 'modern' || requestedZone === 'scifi' || requestedZone === 'fantasy' ? requestedZone : null;
const raidParam = new URLSearchParams(location.search).get('raid');
if (raidParam === '1' || raidParam === 'mecha') {
  enterRaid(raidParam === 'mecha' ? 'mecha' : 'foot');
} else if (startZone) {
  applyZone(startZone);
  player.placeAt(SPAWN.x, SPAWN.z);
  addLog(`Test start: ${PALETTES[startZone].title}. You skipped the Hinge start with ?zone=${startZone}.`);
  refreshHud();
} else {
  startInHinge();
}
initParty();
resize();
loadingEl?.remove();

// One fixed sub-step of game logic (max 0.05 s), so slow frames do not slow the clock or movement.
function stepGame(dt: number): void {
  const input = {
    forward: (keys.has('KeyW') || keys.has('ArrowUp') ? 1 : 0) - (keys.has('KeyS') || keys.has('ArrowDown') ? 1 : 0),
    strafe: (keys.has('KeyD') || keys.has('ArrowRight') ? 1 : 0) - (keys.has('KeyA') || keys.has('ArrowLeft') ? 1 : 0),
  };
  const moving = input.forward !== 0 || input.strafe !== 0;
  if (state.raid) {
    stepRaid(dt, input);
    return;
  }
  if (state.downed) {
    player.update(dt, { forward: 0, strafe: 0 });
    state.downed.left -= dt;
    if (state.downed.left <= 0) wakeAtShop();
  } else {
    if (state.shopOpen || state.handoffOpen || state.campOpen) {
      player.update(dt, { forward: 0, strafe: 0 });
    } else if (state.channel) {
      if (moving) {
        addLog('Crossing cancelled: you moved.');
        state.channel = null;
        refreshHud();
      } else {
        state.channel.left -= dt;
        if (state.channel.left <= 0) completeCrossing();
      }
      player.update(dt, { forward: 0, strafe: 0 });
    } else {
      player.update(dt, input);
    }
    if (!state.campOpen && state.inHinge) {
      // Stepping into a doorway walks you out: layer doors and the inner door in the Hall, the south door in a lab room.
      if (state.room === 'hall') {
        const mark = state.dialMark;
        if (atInnerDoor() && isLabRoom(mark)) enterRoom(mark);
        else if (atBackDoor() && selectedBackDoor()) travelBackDoor(selectedBackDoor()!.tag);
        else {
          const out = atHallDoor();
          if (out) exitThroughDoor(out.zone);
        }
      } else if (atRoomDoor()) {
        toHall(state.room);
      }
    } else if (!state.campOpen) {
      // R16 hazard damage. R13: damage cancels a crossing.
      const hz = hazardExposure();
      if (hz) {
        if (state.hazardHit !== hz.id) {
          state.hazardHit = hz.id;
          const wardName = WARD_KINDS[hz.ward ?? ''] ?? 'ward';
          addLog(`Hazard: ${hz.hazard}! You have no ${wardName}. You lose ${HAZARD_DPS} health a second.`);
        }
        if (state.channel) {
          addLog(`Crossing cancelled: ${hz.hazard} damage (R13).`);
          state.channel = null;
          refreshHud();
        }
        state.health = Math.max(0, state.health - HAZARD_DPS * dt);
        if (state.health <= 0) goDown(hz);
      } else if (state.hazardHit) {
        state.hazardHit = null;
      }
    }
  }
  // Clock: day is 72 real minutes at 1x. One real second = 1/60 game minute at 1x.
  state.elapsed += (dt * state.speed) / 60;
  syncDay();
  tickDialLock(dt);
  tickHeat((dt * state.speed) / 60);
  updateGuards(dt);
  if (state.handoffOpen && state.handoffGateId) {
    const hg = GATES.find((x) => x.id === state.handoffGateId);
    if (hg && !gateStatus(hg, state.elapsed).open) {
      addLog(`Hand-off window closed for ${hg.id} ${hg.name}.`);
      closeHandoff();
      refreshHud();
    }
  }
}

if (import.meta.env.DEV) {
  (window as unknown as { __breachline: unknown }).__breachline = {
    state,
    player,
    save: {
      version: SAVE_VERSION,
      text: () => saveToText(state),
      parse: (raw: string) => parseSave(raw),
    },
    applyZone,
    refreshHud,
    openShop,
    completeCrossing,
    toggleView,
    interact,
    gateReadiness,
    hazardExposure,
    GATE_POS,
    LANDMARK_POS,
    pickupVisuals,
    handoff: { open: openHandoff, close: closeHandoff, pass: passItem, vm: handoffVm },
    jobs: { take: takeJob, drop: dropJob, vm: shopVm },
    hints: { key: buyKeyHint, gate: buyGateHint },
    rechargeKey: rechargeKeyNow,
    heat: {
      get: () => ({
        heat: { ...state.heat },
        cool: { ...state.heatCool },
        warrantUntil: state.warrantUntil,
        warrantLeft: state.warrantUntil > 0 ? Math.max(0, state.warrantUntil - state.elapsed) : 0,
        chase: state.chase ? { ...state.chase } : null,
      }),
      add: (zone: Zone, n: number, reason = 'test hook') => addHeat(zone, n, reason),
      set: (zone: Zone, n: number) => {
        state.heat[zone] = clampHeat(n);
        state.heatCool[zone] = 0;
        refreshHud();
      },
      clear: () => {
        endChase('');
        state.warrantUntil = 0;
        for (const z of ZONE_ORDER) {
          state.heat[z] = 0;
          state.heatCool[z] = 0;
        }
        refreshHud();
      },
      endChase: () => endChase(''),
      guards: () =>
        guardSets[state.zone].map((u, i) => ({
          index: i,
          x: Number(u.x.toFixed(2)),
          z: Number(u.z.toFixed(2)),
          active: i < patrolCount(isDark(state.elapsed)),
          alert: state.chase !== null && state.chase.zone === state.zone && state.chase.guard === i,
        })),
      constants: {
        HEAT_MAX,
        HEAT_CHASE_AT,
        HEAT_WARRANT_AT,
        WARRANT_MINUTES,
        HEAT_COOL_MINUTES,
        GUARD_CATCH_RADIUS,
        GUARD_SPEED,
        GUARD_LINGER_SECONDS,
        HEAT_FINE_RATE,
        HEAT_STEAL_KEY,
        HEAT_UNSTABLE_CROSS,
        HEAT_TIMED_CROSS,
        HEAT_HANDOFF,
      },
    },
    party: {
      clientId,
      joinedAt,
      leader: leaderId,
      list: () => [...peers.values()].map((p) => ({ ...p })),
      sendPresence,
    },
    tick: simulateForTest,
    raid: {
      start: (mode: MoveMode = 'foot', spawn = 0) => enterRaid(mode, spawn),
      state: () => state.raid,
      action: () => (state.raid ? raidActionAt(state.raid, player.x, player.z) : null),
      goal: () => (state.raid ? raidGoalState(state.raid) : null),
      holdE: (down: boolean) => {
        raidDevHold = !!down;
      },
      place: (x: number, z: number, camYaw = 0) => {
        player.placeAt(x, z);
        player.camYaw = camYaw;
      },
      restart: () => restartRaid(),
    },
    camp: {
      state: () => state.camp,
      open: openCamp,
      close: closeCamp,
      selectGoal: (id: string) => onCampAction('goal', id),
      selectLoadout: (id: string) => onCampAction('loadout', id),
      build: () => onCampAction('build', ''),
      setCrawler: (id: string) => onCampAction('crawler', id),
      start: startRaidFromCamp,
      leaveRaid: leaveRaidToHinge,
      vm: campVm,
    },
    hinge: {
      enter: enterHinge,
      exitTo: exitThroughDoor,
      dial: cycleDial,
      setDial: setDialMark,
      doors: HALL_DOOR_WORLD,
      dialWorld: HALL_DIAL_WORLD,
      innerDoor: { world: INNER_DOOR_WORLD, inside: INNER_DOOR_INSIDE },
      start: hallWorld(HALL_START.x, HALL_START.z),
    },
    lab: {
      enter: enterRoom,
      hall: toHall,
      plan: planCaper,
      job: (zone: Zone) => {
        const j = currentCaper().jobs.find((x) => x.zone === zone);
        if (j) doCaperJob(j);
      },
      vat: useVat,
      mapTable: MAP_TABLE,
      vatStand: VAT_WORLD,
      roomStart: (room: LabRoom) => roomWorld(room, ROOM_START.x, ROOM_START.z),
      jobSpots: currentCaper().jobs.map((j) => ({ zone: j.zone, x: j.x, z: j.z })),
      brewTonic,
      sellTonic,
      backDoor: { cycle: cycleBackDoor, travel: travelBackDoor, list: () => earnedBackDoors().map((b) => b.tag) },
      lock: { load: loadSockets, turn: turnPhaseKey, action: lockAction, prompt: lockPrompt, sockets: () => socketsFilled(), keys: () => keysTurned() },
      backDoorWorld: BACK_DOOR_WORLD,
      backDoorInside: BACK_DOOR_INSIDE,
    },
    HINGE_STAND,
    canStand,
  };
}

// One drawn frame: camera, sky, animations, HUD and render.
function renderFrame(dtRaw: number, timeSec: number): void {
  player.updateCamera(camera, dtRaw);
  const dtGame = state.paused ? 0 : dtRaw;
  // Hide the town figure in first person or when the camera pulls in close to the player.
  player.group.visible = !state.raid && player.view !== 'first' && (state.inHinge || player.camDistNow >= 1.4);
  if (state.raid) {
    const rs = state.raid;
    const raidSkyKey = heavyExitState(rs) === 'storm' ? 'raid-storm' : 'raid';
    if (lastSkyKey !== raidSkyKey) applyRaidSky(rs);
    player.group.visible = false;
    raidView.update(timeSec, dtGame, {
      rs,
      x: player.x,
      z: player.z,
      facing: player.facing,
      moving: raidMoving,
      // In a tight spot the raid camera pulls in close: hide the avatar so it cannot fill the view.
      firstPerson: player.view === 'first' || player.camDistNow < 2.2,
    });
    tickHud(computePrompt());
    if (uiDirty) {
      refreshHud();
      uiDirty = false;
    }
    composer.render();
    return;
  }
  const ownGateId = timedGateAtPlayer()?.id ?? null;
  if (ownGateId !== lastOwnGateId) {
    lastOwnGateId = ownGateId;
    uiDirty = true;
    sendPresence();
  }
  const dark = isDark(state.elapsed);
  if (state.inHinge) {
    if (lastSkyKey !== 'hinge') applyHingeSky();
    hinge.update(timeSec, dtGame);
    if (state.room === 'map') {
      mapRoom.update(timeSec, dtGame, state.elapsed, mapRoomView());
    } else if (state.room === 'theatre') {
      const st = vatState();
      theatre.update(timeSec, dtGame, { busy: st === 'busy' || st === 'ready', ready: st === 'ready', born: state.colossus });
    }
  } else {
    const storm = stormWindowAt(state.zone, state.elapsed);
    const skyKey = `${state.zone}:${dark ? 'dark' : 'light'}:${storm ? 'storm' : 'calm'}`;
    if (skyKey !== lastSkyKey) applySky(state.zone, dark, storm);
    zoneWorlds[state.zone].update(timeSec, dtGame, dark, storm);
    const gateActive: Record<string, boolean> = {};
    for (const g of GATES) gateActive[g.id] = gateReadiness(g).ready;
    for (const z of ZONE_ORDER) gateMarkers[z].update(timeSec, gateActive);
    for (const pv of pickupVisuals) if (!pv.taken) pv.update(timeSec);
    for (const jm of jobMarkers)
      jm.marker.update(
        timeSec,
        state.caper === 'active' && jm.caperIndex === state.caperIndex && !state.caperJobs[jm.job.zone],
      );
  }
  tickHud(computePrompt());
  if (uiDirty) {
    refreshHud();
    uiDirty = false;
  }
  composer.render();
}

function advanceGame(dtRaw: number): void {
  if (state.paused) return;
  let remaining = dtRaw;
  while (remaining > 1e-6) {
    const step = Math.min(0.05, remaining);
    remaining -= step;
    stepGame(step);
  }
}

// DEV test hook: advance the game by `seconds` of real time and draw one frame.
// Used by browser checks while the tab is hidden and requestAnimationFrame is paused.
function simulateForTest(seconds: number): void {
  let remaining = seconds;
  while (remaining > 1e-6) {
    const step = Math.min(0.05, remaining);
    remaining -= step;
    stepGame(step);
  }
  renderFrame(0.016, performance.now() / 1000);
}

let last = performance.now();
renderer.setAnimationLoop(() => {
  const now = performance.now();
  const dtRaw = Math.min(0.5, (now - last) / 1000);
  last = now;
  advanceGame(dtRaw);
  renderFrame(dtRaw, now / 1000);
});
