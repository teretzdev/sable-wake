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
import { GATE_POS, HINGE_STAND, KEY_PICKUPS, LANDMARK_POS, SPAWN, canStand, groundHeight } from './data/world';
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
import { SAVE_VERSION, parseSave, saveToText } from './game/save';
import { LawUnit, moveGuard } from './scene/guards';
import {
  LOOT_META,
  RAID_AI,
  RAID_EXITS,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_PROPS,
  RAID_SPAWNS_FOOT,
  RAID_SPAWNS_MECHA,
  WEAPON,
  raidBlocked,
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
  raidChasers,
  raidEscape,
  raidLeaveMecha,
  raidMakeNoise,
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
import { CAMP_GOALS, CAMP_KITS, GARAGE_COST, STASH_LABEL, type GoalId, type KitId } from './data/camp';
import {
  applyRaidResult,
  buildMecha,
  canBuildMecha,
  createCampState,
  kitById,
  parseCampState,
  takeMecha,
  type CampState,
} from './game/camp';
import { LOCATIONS, MODES, NET, locationById, modeById, type GameMode, type LocationId } from './data/net';
import {
  addPlayer,
  applyHandoff,
  applySnapshot,
  buildSnapshot,
  canGoLocation,
  cleanName,
  hostApplyRequest,
  hostApplyShot,
  hostStepRaid,
  makeHandoff,
  newNetRaidPlayer,
  newRoom,
  switchLocation,
  type GuestRequest,
  type HostSnapshot,
  type NetRaidPlayer,
  type PlayerHandoff,
  type RoomState,
  type SnapshotPlayer,
} from './game/net';
import {
  GuestNet,
  HostNet,
  matchPublicRaid,
  netErrorText,
  newRoomCode,
  type NetClient,
  type NetHandlers,
} from './net/session';

function el<T extends HTMLElement>(sel: string): T {
  const node = document.querySelector<T>(sel);
  if (!node) throw new Error(`Missing element: ${sel}`);
  return node;
}

const sceneEl = el<HTMLDivElement>('#scene');
const zoneName = el<HTMLDivElement>('#zoneName');
const zoneSub = el<HTMLDivElement>('#zoneSub');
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

function loadCamp(): CampState {
  try {
    const raw = localStorage.getItem('breachline-camp-v1');
    if (raw) return parseCampState(JSON.parse(raw));
  } catch {
    /* no storage or bad JSON: fresh camp */
  }
  return createCampState();
}

function saveCamp(): void {
  try {
    localStorage.setItem('breachline-camp-v1', JSON.stringify(state.camp));
  } catch {
    /* storage off: camp stays for this tab only */
  }
}

const state = {
  zone: 'modern' as Zone,
  inHinge: true, // true = Hinge Hall interior; false = town
  raid: null as RaidState | null, // active raid slice, or null in town / Hinge
  camp: loadCamp(), // crawler camp: kit, goal, stash and garage (step 4)
  campOpen: false,
  crawlerGuest: null as string | null, // friend tab whose crawler you joined
  // Step 5: modes, servers and the free browser network link (PeerJS).
  net: {
    mode: 'solo' as GameMode,
    client: null as NetClient | null,
    room: null as RoomState | null,
    myId: '',
    name: '',
    busy: false,
    error: '',
    joinCode: '',
    inNetRaid: false,
    raidPlayers: [] as NetRaidPlayer[],
    snapPlayers: [] as SnapshotPlayer[],
    handoffQueue: {} as Record<string, PlayerHandoff>,
    lastSendAt: 0,
    lastSnapAt: 0,
  },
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
renderer.shadowMap.type = THREE.PCFShadowMap;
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
  crawlerOpen: boolean;
  crawlerGuest: string | null;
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
    crawlerOpen: state.campOpen && !state.crawlerGuest,
    crawlerGuest: state.crawlerGuest,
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
      crawlerOpen: !!m.crawlerOpen,
      crawlerGuest: typeof m.crawlerGuest === 'string' ? m.crawlerGuest : null,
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
    if (state.campOpen && (!prev || prev.crawlerOpen !== p.crawlerOpen)) refreshCampCard();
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
  const selBack = selectedBackDoor();
  hinge.setBackDoor(selBack?.tag ?? '', PALETTES[state.dialZone].title, !!selBack);
  hinge.setLock(state.lockSockets, state.lockKeys, state.lockSolved);
}

let lastSkyKey = '';

// Background, fog, and sky follow the day half. The Sci-fi layer is always dark blue.
function applySky(zone: Zone, dark: boolean): void {
  const a = zoneWorlds[zone].atmosphere;
  const night = dark && zone !== 'scifi';
  if (!(scene.background instanceof THREE.Color)) scene.background = new THREE.Color();
  (scene.background as THREE.Color).setHex(night ? a.nightBackground : a.background);
  const fog = scene.fog as THREE.FogExp2;
  fog.color.setHex(night ? a.nightFogColor : a.fogColor);
  fog.density = night ? a.fogDensity * 1.15 : a.fogDensity;
  scene.environment = night ? a.envNight : a.envDay;
  scene.environmentIntensity = night ? a.nightEnvIntensity : a.envIntensity;
  (gradePass.uniforms.uTint.value as THREE.Color).setHex(night ? a.nightGradeTint : a.gradeTint);
  gradePass.uniforms.uVignette.value = a.vignette;
  lastSkyKey = `${zone}:${night ? 'dark' : 'light'}`;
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
  state.hazardHit = null;
  whisperBeat(zone);
  hinge.group.visible = false;
  mapRoom.group.visible = false;
  theatre.group.visible = false;
  for (const z of ZONE_ORDER) zoneWorlds[z].group.visible = z === zone;
  const a = zoneWorlds[zone].atmosphere;
  applySky(zone, isDark(state.elapsed));
  renderer.toneMappingExposure = a.exposure;
  bloomPass.strength = a.bloomStrength;
  bloomPass.radius = a.bloomRadius;
  bloomPass.threshold = a.bloomThreshold;
  player.setCollision(canStand, groundHeight);
  player.setCameraClamp(null);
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
  if (state.shopOpen || state.handoffOpen || state.channel || state.downed) return;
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
}

function computePrompt(): Prompt | null {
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
    if (state.room === 'map' && nearMapTable()) return { text: tablePrompt(), tone: 'ok' };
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
  clockPhase.textContent = dark ? 'DARK' : 'LIGHT';
  clockPhase.classList.toggle('dark', dark);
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
    return;
  }
  promptEl.classList.remove('hidden');
  promptEl.classList.toggle('ok', prompt.tone === 'ok');
  promptEl.classList.toggle('warn', prompt.tone === 'warn');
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
  if (state.shopOpen || state.handoffOpen || state.channel || state.downed) return;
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
  if (state.shopOpen || state.handoffOpen || state.channel || state.downed) return;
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
  addLog(
    `You wait ${Math.round(waited)} game minutes. Time is now ${formatDayClock(state.elapsed)} (${
      isDark(state.elapsed) ? 'dark' : 'light'
    }).`,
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

// ----- Raid slice: first greybox depot (planning/27-raid-slice-handoff.md) -----
let raidDevHold = false;
let raidDevFire = false;
let lastGuestFireAt = 0;
// Solo shooter record for the weapon rule (cooldown and off-map checks); no other humans in a solo raid.
const soloShooter: NetRaidPlayer = newNetRaidPlayer({ id: 'solo', name: 'You', slot: 0, team: 0 }, 'foot');
let raidHoldKey = '';
let raidHoldTime = 0;
let raidMoving = false;
let raidStartMode: MoveMode = 'foot';
let raidStartSpawn = 0;
let raidFromCamp = false; // started from the crawler camp: kit, goal and stash apply
let raidGoal: GoalId = 'any';
let raidStashApplied = false; // the camp stash took this raid's result once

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

function applyRaidSky(): void {
  if (!(scene.background instanceof THREE.Color)) scene.background = new THREE.Color();
  (scene.background as THREE.Color).setHex(0x9a8d7d);
  const fog = scene.fog as THREE.FogExp2;
  fog.color.setHex(0xb3a48f);
  fog.density = 0.007;
  scene.environment = zoneWorlds.modern.atmosphere.envDay;
  scene.environmentIntensity = 0.35;
  (gradePass.uniforms.uTint.value as THREE.Color).setRGB(1.03, 0.98, 0.9);
  gradePass.uniforms.uVignette.value = 0.34;
  renderer.toneMappingExposure = 1.18;
  bloomPass.strength = 0.45;
  bloomPass.radius = 0.5;
  bloomPass.threshold = 0.72;
  lastSkyKey = 'raid';
}

function enterRaid(mode: MoveMode, spawnIndex = 0, fromCamp = false): void {
  closeShop();
  closeHandoff();
  state.campOpen = false;
  campOverlay.classList.add('hidden');
  state.channel = null;
  state.hazardHit = null;
  state.downed = null;
  player.setDowned(false);
  endChase('');
  hideGuards();
  state.inHinge = false;
  state.room = 'hall';
  const rs = createRaidState(mode);
  raidFromCamp = fromCamp;
  raidStashApplied = false;
  raidGoal = fromCamp ? state.camp.goal : 'any';
  if (fromCamp) {
    // Kit stats from the camp prepare screen.
    const kit = kitById(state.camp.kit);
    rs.bagSmallMax = RAID_PROPS.bagSmallOnFoot + kit.bagSmallBonus;
    rs.maxHealth = mode === 'mecha' ? RAID_AI.mechaHp : kit.footHp;
    rs.health = rs.maxHealth;
  }
  state.raid = rs;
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
  player.placeAt(sp.x, sp.z);
  player.camYaw = 0;
  player.camPitch = mode === 'mecha' ? 0.42 : 0.5;
  player.camDist = mode === 'mecha' ? 16 : 12.5;
  resetRaidHold();
  raidDevHold = false;
  raidMoving = false;
  applyRaidSky();
  document.body.dataset.zone = 'raid';
  uiDirty = true;
  addLog(
    mode === 'mecha'
      ? 'Raid start: in a mecha at the south spawn. Heavy exit opens at 2:00, closes with the storm at 4:00.'
      : 'Raid start: on foot at the north spawn. Small exits are open from the start. The old mecha starts in 30 s, then boards in 2 s.',
  );
  addLog(`Raid clock ${Math.round(RAID_PROPS.raidSecondsFirstTest / 60)} min. On foot: ${RAID_PROPS.bagSmallOnFoot} small items. In a mecha: ${RAID_PROPS.bagHeavyInMecha} heavy items. Hold E for actions.`);
  // Every raid entry starts solo-linked; session starts set the link right after.
  state.net.inNetRaid = false;
  state.net.snapPlayers = [];
  state.net.raidPlayers = [];
  raidView.setPeers([]);
  refreshHud();
}

function restartRaid(): void {
  if (state.net.inNetRaid) {
    addLog('Restart is solo only in this slice. Leave the session in the camp (C → Leave session) to play solo.');
    return;
  }
  enterRaid(raidStartMode, raidStartSpawn, raidFromCamp);
}

// ----- Crawler camp (build order step 4) -----

function toggleCamp(open?: boolean): void {
  if (!state.raid) return;
  state.campOpen = open ?? !state.campOpen;
  campOverlay.classList.toggle('hidden', !state.campOpen);
  if (state.campOpen) {
    refreshCampCard();
    sendPresence();
  }
}

function refreshCampCard(): void {
  const c = state.camp;
  const kit = kitById(c.kit);
  const stashCells = (Object.keys(STASH_LABEL) as Array<keyof typeof STASH_LABEL>)
    .map((k) => `<div class="camp-cell"><div class="camp-num">${c.stash[k]}</div><div class="camp-lab">${STASH_LABEL[k]}</div></div>`)
    .join('');
  const kitChips = CAMP_KITS.map(
    (k) => `<button class="btn camp-chip${k.id === c.kit ? ' active' : ''}" data-action="kit" data-id="${k.id}">${k.name}</button>`,
  ).join('');
  const goalChips = CAMP_GOALS.map(
    (g) => `<button class="btn camp-chip${g.id === c.goal ? ' active' : ''}" data-action="goal" data-id="${g.id}">${g.name}</button>`,
  ).join('');
  const friends = [...peers.values()].filter((p) => p.crawlerOpen);
  const friendRows = friends.length
    ? friends
        .map(
          (p) =>
            `<div class="gate-row${state.crawlerGuest === p.id ? ' open' : ''}"><div><strong>Friend's crawler</strong> · tab ${p.id.slice(0, 4)}</div><div class="gate-state">${
              state.crawlerGuest === p.id ? 'joined as guest · your loot goes to your own stash' : 'open'
            }</div><button class="btn" data-action="${state.crawlerGuest === p.id ? 'leave' : 'join'}" data-id="${p.id}">${
              state.crawlerGuest === p.id ? 'Leave' : 'Join'
            }</button></div>`,
        )
        .join('')
    : `<p class="shop-note">No friend crawler open. Open a second tab, press C in a raid, and it will show here. Your crawler is ${state.crawlerGuest ? 'behind you as a guest' : 'open'}.</p>`;
  const mechaCount = c.stash.mecha;
  const net = state.net;
  const isGuest = net.client?.role === 'guest';
  const inSession = !!net.client;
  const mode = modeById(net.mode);
  const modeChips = MODES.map(
    (m) => `<button class="btn camp-chip${m.id === net.mode ? ' active' : ''}" data-action="mode" data-id="${m.id}" ${inSession ? 'disabled' : ''}>${m.name}</button>`,
  ).join('');
  const room = net.room;
  let sessionPanel = '';
  if (!inSession) {
    if (net.mode === 'solo') {
      sessionPanel = `<p class="shop-note">Solo: private depot, AI only. No network is used.</p>`;
    } else if (net.mode === 'join') {
      sessionPanel = `
        <p class="shop-note">Host a room and give the code to a friend, or join with a friend's code. The host tab is the server; the free PeerJS broker only connects the tabs.</p>
        <div class="shop-actions">
          <button class="btn" data-action="host-room" ${net.busy ? 'disabled' : ''}>Host a room</button>
          <input class="camp-input" id="joinCodeInput" maxlength="${NET.codeLen}" placeholder="CODE" value="${net.joinCode}" aria-label="Room code" />
          <button class="btn" data-action="join-code" ${net.busy ? 'disabled' : ''}>Join room</button>
        </div>`;
    } else {
      sessionPanel = `
        <p class="shop-note">Public depot: Find a public depot joins the first open public slot, or hosts one when no public slot is open.</p>
        <div class="shop-actions">
          <button class="btn" data-action="find-public" ${net.busy ? 'disabled' : ''}>Find a public depot</button>
        </div>`;
    }
  } else if (!room) {
    sessionPanel = `<p class="shop-note">Connecting... waiting for the host server.</p>`;
  } else {
    const meId = net.client?.selfId ?? '';
    const playerRows = room.players
      .map(
        (p) =>
          `<div class="gate-row"><div><strong>${p.name}</strong>${p.id === meId ? ' (you)' : ''}${p.id === room.hostId ? ' · host' : ''}</div><div class="gate-state">team ${p.team === 0 ? 'A' : 'B'} · slot ${p.slot + 1}</div></div>`,
      )
      .join('');
    const loc = locationById(room.location);
    const locButtons = LOCATIONS.map(
      (l) =>
        `<button class="btn camp-chip${l.id === room.location ? ' active' : ''}" data-action="goto" data-id="${l.id}" ${l.id === room.location || net.busy || isGuest ? 'disabled' : ''}>${l.name}</button>`,
    ).join('');
    sessionPanel = `
      <p class="shop-note"><strong>Room ${room.code}</strong> · ${modeById(room.mode).name} · server <code>${net.client?.server ?? ''}</code> · location: <strong>${loc.name}</strong> (${loc.scene}) · you are ${isGuest ? 'guest' : 'host'}.</p>
      <div class="gates">${playerRows}</div>
      <p class="shop-note">Directory: each location is its own server. The host moves the session; the old server hands every player's stash, kit, mecha state and health to the new one. Friendly fire inside a team: <strong>${room.friendlyFireInsideTeam ? 'on' : 'off'}</strong>, between teams: <strong>${room.mode === 'solo' ? 'none' : 'on'}</strong>.</p>
      <div class="camp-chips">${locButtons}</div>
      ${isGuest ? '<p class="shop-note">The host moves the session and starts the raid.</p>' : `<p class="shop-note">${loc.blurb}</p>`}
      <div class="shop-actions">
        ${isGuest ? '' : `<button class="btn" data-action="ff" ${net.busy ? 'disabled' : ''}>Friendly fire in a team: ${room.friendlyFireInsideTeam ? 'on' : 'off'}</button>`}
        <button class="btn" data-action="leave-session">Leave session</button>
      </div>`;
  }
  if (net.error) sessionPanel += `<p class="shop-note">${net.error}</p>`;
  const startDisabled = isGuest ? 'disabled' : '';
  campCard.innerHTML = `
    <div class="shop-head">
      <div>
        <div class="shop-tag">CRAWLER CAMP · BUILD ORDER STEP 5</div>
        <h2>Crawler</h2>
        <div class="shop-meta">Raids: ${c.raids} · escaped: ${c.escaped} · goals done: ${c.goalDone}</div>
      </div>
      <button class="close-btn" data-action="close" aria-label="Close">×</button>
    </div>
    <section class="shop-sec">
      <h3>Stash</h3>
      <div class="camp-grid">${stashCells}</div>
    </section>
    <section class="shop-sec">
      <h3>Garage</h3>
      <p class="shop-note">Mechas in the Garage: <strong>${mechaCount}</strong>. A mecha you bring in is lost if you leave it in the depot or go down. Build one mecha for ${GARAGE_COST.heavy} heavy parts, ${GARAGE_COST.rare} rare parts and ${GARAGE_COST.fuel} fuel cell.</p>
      <button class="btn" data-action="build" ${canBuildMecha(c) ? '' : 'disabled'}>Build mecha</button>
    </section>
    <section class="shop-sec">
      <h3>Prepare · kit</h3>
      <div class="camp-chips">${kitChips}</div>
      <p class="shop-note">${kit.blurb}</p>
      <h3>Prepare · goal</h3>
      <div class="camp-chips">${goalChips}</div>
      <p class="shop-note">${CAMP_GOALS.find((g) => g.id === c.goal)?.blurb ?? ''}</p>
    </section>
    <section class="shop-sec">
      <h3>Friends' crawlers</h3>
      ${friendRows}
    </section>
    <section class="shop-sec">
      <h3>Play mode · servers</h3>
      <div class="camp-chips">${modeChips}</div>
      <p class="shop-note">${mode.blurb}</p>
      ${sessionPanel}
    </section>
    <div class="shop-actions">
      <button class="btn primary" data-action="start-foot" ${startDisabled}>Start raid on foot</button>
      <button class="btn" data-action="start-mecha" ${mechaCount > 0 && !isGuest ? '' : 'disabled'}>Start raid in a mecha (uses 1)</button>
    </div>
    <p class="shop-note">${isGuest ? 'The host starts the raid for the session. Your loot still goes to your own stash. ' : ''}The camp pauses the raid. Press C to close it and go back.</p>
  `;
}

function startRaidFromCamp(mode: MoveMode): void {
  const c = state.net.client;
  const room = state.net.room;
  if (c && room) {
    if (c.role === 'host') {
      if (room.location === 'depot') {
        hostStartRaidNow(mode, true);
      } else {
        void hostGoLocation('depot', mode);
      }
    } else {
      addLog('The host starts the raid for the session. Wait for the raid-start message.');
    }
    return;
  }
  if (c && !room) {
    addLog('Still connecting to the host server...');
    return;
  }
  if (mode === 'mecha') {
    if (!takeMecha(state.camp)) {
      addLog('The Garage is empty. Build a mecha from heavy, rare and fuel parts first.');
      refreshCampCard();
      return;
    }
  }
  saveCamp();
  enterRaid(mode, 0, true);
  addLog(`Camp: ${kitById(state.camp.kit).name}, goal “${CAMP_GOALS.find((g) => g.id === state.camp.goal)?.name}”${state.crawlerGuest ? ' · guest in a friend\'s crawler' : ''}.`);
  sendPresence();
}

// ----- Modes, servers and the free network layer (build order step 5) -----

const knownPeers = new Set<string>();

function sleep(ms: number): Promise<void> {
  return new Promise((resolve) => window.setTimeout(resolve, ms));
}

function netPlayerName(): string {
  if (!state.net.name) {
    let n = '';
    try {
      n = localStorage.getItem('breachline-name') ?? '';
    } catch {
      /* storage off */
    }
    if (!n) {
      n = `Breacher-${clientId.slice(0, 3)}`;
      try {
        localStorage.setItem('breachline-name', n);
      } catch {
        /* storage off */
      }
    }
    state.net.name = cleanName(n);
  }
  return state.net.name;
}

function makeNetHandlers(): NetHandlers {
  return {
    onPeers: () => onNetPeers(),
    onMessage: (from, msg) => onNetMessage(from, msg),
    onClosed: (reason) => onNetClosed(reason),
  };
}

function onNetPeers(): void {
  const c = state.net.client;
  if (!c || c.role !== 'host') return;
  const ids = new Set(c.peerIds());
  for (const id of ids) {
    if (!knownPeers.has(id)) {
      knownPeers.add(id);
      addLog(`Session: ${c.guestName(id)} connected to ${c.server}.`);
    }
  }
  for (const id of [...knownPeers]) {
    if (!ids.has(id)) {
      knownPeers.delete(id);
      addLog(`Session: a guest left (${id}).`);
    }
  }
  refreshCampCard();
  uiDirty = true;
}

function onNetMessage(from: string, msg: any): void {
  const c = state.net.client;
  if (!c || !msg || typeof msg !== 'object') return;
  if (c.role === 'host') onHostMessage(from, msg);
  else onGuestMessage(msg);
}

function onHostMessage(from: string, msg: any): void {
  const c = state.net.client as HostNet;
  const room = state.net.room;
  if (!room) return;
  if (msg.type === 'hello') {
    const res = addPlayer(room, from, String(msg.name ?? ''));
    if (!res.ok) {
      c.send(from, { type: 'reject', reason: res.reason });
      addLog(`Session: refused ${cleanName(msg.name)} — ${res.reason}`);
      return;
    }
    c.send(from, { type: 'welcome', room, yourId: from });
    addLog(`Session: ${res.player!.name} joined as slot ${res.player!.slot + 1}, team ${res.player!.team === 0 ? 'A' : 'B'}.`);
    refreshCampCard();
  } else if (msg.type === 'handoff' && msg.handoff) {
    state.net.handoffQueue[from] = msg.handoff as PlayerHandoff;
  } else if (msg.type === 'me') {
    const p = state.net.raidPlayers.find((x) => x.id === from);
    const rs = state.raid;
    if (p && rs) hostApplyRequest(rs, p, { type: 'me', x: msg.x, z: msg.z, facing: msg.facing, moving: !!msg.moving });
  } else if (msg.type === 'req' && msg.req) {
    const p = state.net.raidPlayers.find((x) => x.id === from);
    const rs = state.raid;
    if (!p || !rs) return;
    const req = msg.req as GuestRequest;
    // A shot is decided by the host: hits, damage and the friendly-fire rule.
    const res = req.type === 'fire' ? hostApplyShot(room, rs, p, req.dx, req.dz, state.net.raidPlayers, c.selfId) : hostApplyRequest(rs, p, req);
    if (res.note) addLog(res.note);
    // Tell the guest what the host server decided (accepted action or refusal).
    if (res.note && (res.ok || req.type !== 'pickup')) c.send(from, { type: 'note', text: res.ok ? `Host server: ${res.note}` : res.note });
    // Tell the human who got hit (or whose friendly-fire block stopped the shot).
    if (req.type === 'fire' && res.hitId && res.hitId !== c.selfId) {
      const text =
        res.ok && res.hp !== undefined && res.hp > 0
          ? `Host server: ${p.name} shot you for ${WEAPON.damage} (${Math.ceil(res.hp)} HP left).`
          : (res.note ?? 'You were hit.');
      c.send(res.hitId, { type: 'note', text });
    }
    refreshCampCard();
  }
}

function onGuestMessage(msg: any): void {
  if (msg.type === 'welcome') {
    state.net.room = msg.room as RoomState;
    state.net.myId = String(msg.yourId ?? state.net.myId);
    const r = state.net.room;
    const me = r.players.find((p) => p.id === state.net.myId);
    addLog(`Session: joined room ${r.code} (${modeById(r.mode).name}) at ${locationById(r.location).name}${me ? ` · team ${me.team === 0 ? 'A' : 'B'}` : ''}.`);
    refreshCampCard();
  } else if (msg.type === 'room') {
    state.net.room = msg.room as RoomState;
    refreshCampCard();
  } else if (msg.type === 'reject') {
    const reason = String(msg.reason ?? 'Refused.');
    addLog(`Join refused: ${reason}`);
    state.net.error = reason;
    leaveNet(false);
  } else if (msg.type === 'note') {
    addLog(String(msg.text ?? ''));
  } else if (msg.type === 'prepare-move') {
    // The old server asks for this player's data to hand to the new server.
    const c = state.net.client;
    if (c && c.role === 'guest') {
      c.broadcast({ type: 'handoff', handoff: makeHandoff(state.camp, state.raid?.mechaKind ?? 'none', state.raid?.health ?? RAID_AI.footHp) });
    }
  } else if (msg.type === 'move') {
    void guestFollowMove(msg);
  } else if (msg.type === 'raid-start') {
    guestStartRaid(msg.mode as MoveMode);
  } else if (msg.type === 'snap') {
    guestApplySnapshot(msg.snap as HostSnapshot);
  }
}

function onNetClosed(reason: string): void {
  const c = state.net.client;
  if (!c) return;
  if (c.role === 'guest') {
    addLog(`Session closed by the host (${netErrorText(reason)}). You are solo again; the raid goes on locally.`);
    state.net.inNetRaid = false;
    state.net.client = null;
    state.net.room = null;
    state.net.myId = '';
    state.net.snapPlayers = [];
    try {
      c.close();
    } catch {
      /* already closed */
    }
    raidView.setPeers([]);
    refreshCampCard();
    uiDirty = true;
  } else {
    addLog(`Host server closed: ${netErrorText(reason)}`);
  }
}

async function hostRoom(mode: GameMode): Promise<void> {
  if (state.net.busy || state.net.client) return;
  if (mode === 'solo') return;
  state.net.busy = true;
  state.net.error = '';
  refreshCampCard();
  try {
    const code = newRoomCode();
    const loc: LocationId = 'crawler';
    const c = await HostNet.start(code, loc, netPlayerName(), makeNetHandlers());
    state.net.client = c;
    state.net.myId = c.selfId;
    state.net.room = newRoom(code, mode, loc, c.selfId, netPlayerName());
    knownPeers.clear();
    addLog(`Room ${code} open as host (${modeById(mode).name}) at ${locationById(loc).name}. Server ${c.server}. A friend joins with the code (camp → Join room, or ?room=${code}).`);
  } catch (e) {
    state.net.error = netErrorText((e as Error).message);
    addLog(`Could not host a room: ${state.net.error}`);
  } finally {
    state.net.busy = false;
    refreshCampCard();
  }
}

async function joinRoom(codeRaw: string): Promise<void> {
  if (state.net.busy || state.net.client) return;
  const code = String(codeRaw ?? '').trim().toUpperCase();
  if (code.length !== NET.codeLen) {
    state.net.error = `A room code has ${NET.codeLen} letters.`;
    addLog(`Join: ${state.net.error}`);
    refreshCampCard();
    return;
  }
  state.net.busy = true;
  state.net.error = '';
  state.net.joinCode = code;
  refreshCampCard();
  try {
    const c = await GuestNet.join(code, 'crawler', netPlayerName(), makeNetHandlers());
    state.net.client = c;
    state.net.myId = c.selfId;
    state.net.room = null;
    addLog(`Connecting to room ${code}...`);
    showLocation('crawler');
  } catch (e) {
    state.net.error = netErrorText((e as Error).message);
    addLog(`Could not join room ${code}: ${state.net.error}`);
  } finally {
    state.net.busy = false;
    refreshCampCard();
  }
}

async function findPublic(): Promise<void> {
  if (state.net.busy || state.net.client) return;
  state.net.busy = true;
  state.net.error = '';
  refreshCampCard();
  try {
    const res = await matchPublicRaid('crawler', netPlayerName(), makeNetHandlers());
    if (!res.ok || !res.match) {
      state.net.error = netErrorText(res.reason ?? 'error');
      addLog(`PvPvE: ${state.net.error}`);
      return;
    }
    const { net: c, code } = res.match;
    state.net.client = c;
    state.net.myId = c.selfId;
    knownPeers.clear();
    if (c.role === 'host') {
      state.net.room = newRoom(code, 'pvpve', 'crawler', c.selfId, netPlayerName());
      addLog(`PvPvE: no public depot was open, so this tab hosts public slot ${code} (${c.server}). Other players find it with Find a public depot.`);
      showLocation('crawler');
    } else {
      state.net.room = null;
      addLog(`PvPvE: found a public depot (${code}). Joining...`);
      showLocation('crawler');
    }
  } catch (e) {
    state.net.error = netErrorText((e as Error).message);
    addLog(`PvPvE: ${state.net.error}`);
  } finally {
    state.net.busy = false;
    refreshCampCard();
  }
}

function leaveNet(announce = true): void {
  const c = state.net.client;
  if (!c) return;
  if (c.role === 'host') c.broadcast({ type: 'note', text: 'The host closed the session.' });
  try {
    c.close();
  } catch {
    /* already closed */
  }
  state.net.client = null;
  state.net.room = null;
  state.net.myId = '';
  state.net.raidPlayers = [];
  state.net.snapPlayers = [];
  state.net.inNetRaid = false;
  state.net.busy = false;
  knownPeers.clear();
  if (announce) addLog('Left the session. You are back to solo play.');
  raidView.setPeers([]);
  refreshCampCard();
  uiDirty = true;
}

function toggleFriendlyFire(): void {
  const room = state.net.room;
  const c = state.net.client;
  if (!room || !c || c.role !== 'host') return;
  room.friendlyFireInsideTeam = !room.friendlyFireInsideTeam;
  c.broadcast({ type: 'room', room });
  addLog(`Session: friendly fire inside a team is now ${room.friendlyFireInsideTeam ? 'on' : 'off'}. Between teams: ${room.mode === 'solo' ? 'none' : 'on'}.`);
  refreshCampCard();
}

// Local scene change for a location (crawler camp, depot raid, town).
function showLocation(to: LocationId): void {
  if (to === 'crawler') {
    if (!state.raid) enterRaid('foot', 0, true);
    state.campOpen = true;
    campOverlay.classList.remove('hidden');
    refreshCampCard();
    sendPresence();
  } else if (to === 'depot') {
    state.campOpen = false;
    campOverlay.classList.add('hidden');
  } else {
    state.campOpen = false;
    campOverlay.classList.add('hidden');
    state.net.inNetRaid = false;
    state.net.snapPlayers = [];
    raidView.setPeers([]);
    if (state.raid) {
      state.raid = null;
      syncOldMechaBlocker();
    }
    raidView.group.visible = false;
    applyZone('modern');
    addLog(`Location: ${locationById('town').name} · server ${state.net.client?.server ?? '-'} · ${locationById('town').scene}.`);
  }
}

// Host only: move the whole session to a new location. The new server opens while the old one is up;
// the old server hands every player's data over; guests follow; then the old server closes.
async function hostGoLocation(to: LocationId, raidMode?: MoveMode): Promise<void> {
  const c = state.net.client as HostNet | null;
  const room = state.net.room;
  if (!c || c.role !== 'host' || !room || state.net.busy) return;
  const check = canGoLocation(room, c.selfId, to);
  if (!check.ok) {
    addLog(`Location switch refused: ${check.reason}`);
    return;
  }
  state.net.busy = true;
  state.net.error = '';
  refreshCampCard();
  try {
    const oldServer = c.server;
    const guests = c.peerIds();
    // 1. Ask every guest for its player data (stash, kit, mecha state, health).
    state.net.handoffQueue = {};
    if (guests.length) {
      c.broadcastOn(oldServer, { type: 'prepare-move', to });
      for (let i = 0; i < 15 && guests.some((g) => !state.net.handoffQueue[g]); i++) await sleep(100);
    }
    // 2. The old server hands the data to the new server.
    const handoffs: Record<string, PlayerHandoff> = {};
    handoffs[c.selfId] = makeHandoff(state.camp, state.raid?.mechaKind ?? 'none', state.raid?.health ?? RAID_AI.footHp);
    for (const g of guests) handoffs[g] = state.net.handoffQueue[g] ?? handoffs[c.selfId];
    const sw = switchLocation(room, to, handoffs);
    if (!sw.ok) {
      addLog(`Location switch refused: ${sw.reason}`);
      return;
    }
    // 3. Open the new server while the old one is still up; then tell guests to move.
    const server = await c.openServer(to);
    const startMode: MoveMode | null = to === 'depot' ? (raidMode ?? 'foot') : null;
    for (const g of guests) c.broadcastOn(oldServer, { type: 'move', to, server, handoff: handoffs[g], start: startMode });
    // 4. Drop the old server after the guests had time to join the new one.
    window.setTimeout(() => {
      try {
        c.closeServer(oldServer);
      } catch {
        /* already closed */
      }
    }, 3000);
    addLog(`Server switch: ${oldServer} → ${server} (${locationById(to).name}). Player data handed over.`);
    if (to === 'depot') hostStartRaidNow(startMode ?? 'foot', false);
    else showLocation(to);
  } catch (e) {
    addLog(`Location switch failed: ${netErrorText((e as Error).message)}`);
  } finally {
    state.net.busy = false;
    refreshCampCard();
  }
}

// Guest: follow the host's server switch.
async function guestFollowMove(msg: any): Promise<void> {
  const c = state.net.client;
  if (!c || c.role !== 'guest') return;
  const g = c as GuestNet;
  const to = msg.to as LocationId;
  const handoff = msg.handoff as PlayerHandoff | undefined;
  if (handoff) {
    applyHandoff(state.camp, handoff);
    saveCamp();
  }
  addLog(`Server switch: the old server hands your stash, kit, mecha and health to the new one (${locationById(to).name}).`);
  try {
    await g.moveTo(to, String(msg.server));
  } catch (e) {
    addLog(`Server switch failed: ${netErrorText((e as Error).message)}`);
    return;
  }
  if (state.net.room) state.net.room.location = to;
  refreshCampCard();
  if (msg.start === 'foot' || msg.start === 'mecha') guestStartRaid(msg.start as MoveMode);
  else showLocation(to);
}

// Host: start the session raid (the host tab runs the shared raid state).
function hostStartRaidNow(mode: MoveMode, announce = true): void {
  const c = state.net.client;
  const room = state.net.room;
  if (!c || c.role !== 'host' || !room) return;
  let m = mode;
  if (m === 'mecha' && !takeMecha(state.camp)) {
    addLog('The Garage is empty. Starting on foot.');
    m = 'foot';
  }
  saveCamp();
  room.started = true;
  enterRaid(m, 0, true);
  const kit = kitById(state.camp.kit);
  const players: NetRaidPlayer[] = [];
  for (const rp of room.players) {
    if (rp.id === c.selfId) {
      const p = newNetRaidPlayer(rp, m, { footHp: kit.footHp, bagSmallBonus: kit.bagSmallBonus });
      p.x = player.x;
      p.z = player.z;
      p.bagSmallMax = state.raid!.bagSmallMax;
      p.maxHealth = state.raid!.maxHealth;
      p.health = state.raid!.health;
      players.push(p);
    } else {
      players.push(newNetRaidPlayer(rp, 'foot'));
    }
  }
  state.net.raidPlayers = players;
  state.net.inNetRaid = true;
  state.net.lastSnapAt = 0;
  state.net.lastSendAt = 0;
  if (announce) {
    c.broadcast({ type: 'raid-start', mode: m });
    c.broadcast({ type: 'room', room });
  }
  addLog(`Session raid start: ${players.length} human${players.length === 1 ? '' : 's'} · ${modeById(room.mode).name} · shared clock, loot and old mecha come from the host server.`);
  refreshCampCard();
}

// Guest: the host started the raid (or the switch into the depot carries the start).
function guestStartRaid(mode: MoveMode): void {
  const c = state.net.client;
  if (!c || c.role !== 'guest') return;
  let m = mode;
  if (m === 'mecha' && !takeMecha(state.camp)) {
    addLog('Your Garage is empty. You enter on foot.');
    m = 'foot';
  }
  saveCamp();
  enterRaid(m, 0, true);
  state.net.inNetRaid = true;
  state.net.snapPlayers = [];
  addLog('Session raid start: the host server runs the shared clock, loot, old mecha and guard damage. You send your position and action requests.');
  refreshCampCard();
}

// Host: advance the shared raid for every active human (guards react to all of them, and the raid
// keeps running for guests after the host's own character leaves), then send the shared snapshot.
function stepNetHost(dt: number): void {
  const c = state.net.client;
  const rs = state.raid;
  if (!c || c.role !== 'host' || !rs || !state.net.inNetRaid) return;
  const me = state.net.raidPlayers.find((p) => p.id === c.selfId);
  if (me) {
    me.x = Math.round(player.x * 100) / 100;
    me.z = Math.round(player.z * 100) / 100;
    me.facing = Math.round(player.facing * 100) / 100;
    me.moving = rs.phase === 'active' && raidMoving;
    if (me.phase === 'active') {
      me.mode = rs.mode;
      me.mechaKind = rs.mechaKind;
      me.health = rs.health;
      me.maxHealth = rs.maxHealth;
      me.bagSmallMax = rs.bagSmallMax;
      me.small = [...rs.small];
      me.heavy = [...rs.heavy];
      // The host's own character ended its raid (escape, downed or timer): copy that to its record.
      if (rs.phase !== 'active') {
        me.phase = rs.phase;
        me.lossReason = rs.lossReason;
        me.result = rs.result;
      }
    }
  }
  // One shared tick: clock, noise fade, guards for the host and every active guest, guard damage.
  for (const line of hostStepRaid(rs, dt, state.net.raidPlayers, c.selfId)) addLog(line);
  if (me && me.phase === 'active' && rs.phase !== 'active') {
    me.phase = rs.phase;
    me.lossReason = rs.lossReason;
    me.result = rs.result;
  }
  if (me && me.phase === 'active' && rs.phase === 'active') {
    me.health = rs.health;
    me.maxHealth = rs.maxHealth;
    me.mode = rs.mode;
    me.mechaKind = rs.mechaKind;
  }
  if (performance.now() - state.net.lastSnapAt >= NET.snapshotMs) {
    state.net.lastSnapAt = performance.now();
    const snap = buildSnapshot(rs, state.net.raidPlayers);
    state.net.snapPlayers = snap.players;
    c.broadcast({ type: 'snap', snap });
  }
}

// Guest: send position on a timer; the shared state arrives in host snapshots.
function stepNetGuest(): void {
  const c = state.net.client;
  const rs = state.raid;
  if (!c || c.role !== 'guest' || !rs || !state.net.inNetRaid) return;
  const now = performance.now();
  if (now - state.net.lastSendAt < NET.syncMs) return;
  state.net.lastSendAt = now;
  c.broadcast({
    type: 'me',
    x: Math.round(player.x * 100) / 100,
    z: Math.round(player.z * 100) / 100,
    facing: Math.round(player.facing * 100) / 100,
    moving: raidMoving,
  });
}

function guestApplySnapshot(snap: HostSnapshot): void {
  const rs = state.raid;
  const c = state.net.client;
  if (!rs || !c || !state.net.inNetRaid) return;
  const prevPhase = rs.phase;
  const own = applySnapshot(rs, snap, c.selfId);
  state.net.snapPlayers = snap.players;
  if (!own) return;
  if (own.phase !== 'active' && own.phase !== prevPhase) {
    settleRaidOnce(rs);
    resetRaidHold();
    addLog(own.phase === 'escaped' ? `Host server: escape confirmed. ${resultSummary(rs)} Press R to restart (solo).` : 'Host server: your raid is over. Loot lost.');
  }
  uiDirty = true;
}


function settleRaidOnce(rs: RaidState): void {
  if (raidStashApplied || rs.phase === 'active' || !raidFromCamp) return;
  raidStashApplied = true;
  const res = applyRaidResult(state.camp, rs.phase === 'escaped', rs.result, raidGoal);
  saveCamp();
  for (const line of res.lines) addLog(line);
  refreshCampCard();
}

function resultSummary(rs: RaidState): string {
  if (rs.phase === 'escaped') return `Kept: ${raidResultLine(rs)}.`;
  return 'The raid timer ran out. Loot lost.';
}

function finishRaidHold(rs: RaidState, action: RaidAction): void {
  // Guest in a session: send an action request; the host server decides (loot, old mecha, exits).
  if (state.net.inNetRaid && state.net.client?.role === 'guest') {
    const c = state.net.client;
    let req: GuestRequest | null = null;
    if (action.kind === 'pickup' && action.targetId) req = { type: 'pickup', lootId: action.targetId };
    else if (action.kind === 'startOld') req = { type: 'startOld' };
    else if (action.kind === 'boardOld') req = { type: 'boardOld' };
    else if (action.kind === 'boardParked') req = { type: 'boardParked' };
    else if (action.kind === 'leave') req = { type: 'leave', x: player.x, z: player.z, rot: player.facing };
    if (req) c.broadcast({ type: 'req', req });
    uiDirty = true;
    return;
  }
  switch (action.kind) {
    case 'pickup': {
      const loot = action.targetId ? raidLootById(action.targetId) : undefined;
      if (action.targetId && raidTakeLoot(rs, action.targetId)) {
        raidMakeNoise(rs, player.x, player.z, RAID_AI.pickupNoiseRadius, 'pickup');
        const meta = loot ? LOOT_META[loot.kind] : null;
        addLog(
          rs.mode === 'mecha'
            ? `Picked up ${meta?.name ?? 'loot'} (heavy bag ${rs.heavy.length} / ${RAID_PROPS.bagHeavyInMecha}).`
            : `Picked up ${meta?.name ?? 'loot'} (small bag ${rs.small.length} / ${rs.bagSmallMax}).`,
        );
      }
      break;
    }
    case 'startOld': {
      if (raidStartOld(rs)) {
        raidMakeNoise(rs, RAID_OLD_MECHA.x, RAID_OLD_MECHA.z, RAID_AI.oldMechaNoiseRadius, 'old');
        addLog('The old mecha starts: 30 s done. The bay alarm is on. Every guard in earshot heard it. Hold E to board it (2 s).');
      }
      break;
    }
    case 'boardOld': {
      if (raidBoardOld(rs)) {
        syncOldMechaBlocker();
        player.camDist = 16;
        player.camPitch = 0.42;
        addLog('You board the old mecha. Drive out the old bay wide gate to the heavy exit.');
      }
      break;
    }
    case 'boardParked': {
      if (raidBoardParked(rs)) {
        syncOldMechaBlocker();
        player.camDist = 16;
        player.camPitch = 0.42;
        addLog(rs.mechaKind === 'old' ? 'You board the old mecha.' : 'You board the mecha.');
      }
      break;
    }
    case 'leave': {
      if (raidLeaveMecha(rs, player.x, player.z, player.facing)) {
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

// Aim along the camera yaw: the camera looks toward (-sin(yaw), -cos(yaw)) on the map.
function aimVector(): { dx: number; dz: number } {
  return { dx: -Math.sin(player.camYaw), dz: -Math.cos(player.camYaw) };
}

// One trigger pull. Solo and host fire at once; a guest sends a fire request and the host decides.
function tryFire(rs: RaidState): void {
  if (rs.phase !== 'active') return;
  const dir = aimVector();
  const c = state.net.client;
  const room = state.net.room;
  const inNet = state.net.inNetRaid && !!c && !!room;
  player.facing = Math.atan2(dir.dx, dir.dz);
  if (inNet && c!.role === 'guest') {
    const now = performance.now();
    if (now - lastGuestFireAt < WEAPON.cooldownSeconds * 1000) return;
    lastGuestFireAt = now;
    c!.broadcast({ type: 'req', req: { type: 'fire', dx: dir.dx, dz: dir.dz } });
    return;
  }
  if (inNet && c!.role === 'host') {
    const p = state.net.raidPlayers.find((x) => x.id === c!.selfId);
    if (!p) return;
    const res = hostApplyShot(room, rs, p, dir.dx, dir.dz, state.net.raidPlayers, c!.selfId);
    if (res.note) addLog(`Host server: ${res.note}`);
    if (res.hitId && res.hitId !== c!.selfId) {
      c!.send(res.hitId, { type: 'note', text: `Host server: ${p.name} shot you for ${WEAPON.damage} (${Math.ceil(res.hp ?? 0)} HP left).` });
    }
    uiDirty = true;
    return;
  }
  // Solo: no other humans; the shot still makes noise and shows a tracer.
  soloShooter.phase = rs.phase;
  soloShooter.x = player.x;
  soloShooter.z = player.z;
  const res = hostApplyShot(null, rs, soloShooter, dir.dx, dir.dz, [soloShooter], 'solo');
  if (res.note) addLog(res.note);
  uiDirty = true;
}

function stepRaid(dt: number, input: { forward: number; strafe: number }): void {
  const rs = state.raid!;
  // Host of a session: keep snapshots flowing even while the camp is open or after the host's own raid ends.
  if (state.net.inNetRaid && state.net.client?.role === 'host') stepNetHost(dt);
  if (state.net.inNetRaid && state.net.client?.role === 'guest') stepNetGuest();
  if (state.campOpen) {
    raidMoving = false;
    player.update(dt, { forward: 0, strafe: 0 }, 0);
    return;
  }
  if (rs.phase !== 'active') {
    raidMoving = false;
    settleRaidOnce(rs);
    player.update(dt, { forward: 0, strafe: 0 }, 0);
    return;
  }
  // Guards and the clock: solo runs them here; in a session the host server ticks them once for
  // every human in stepNetHost (and the raid keeps running for guests after the host leaves).
  if (!(state.net.inNetRaid && state.net.client)) tickRaid(rs, dt, { x: player.x, z: player.z, moving: raidMoving });
  if ((rs.phase as RaidState['phase']) === 'lost') settleRaidOnce(rs);
  if ((rs.phase as RaidState['phase']) === 'lost') {
    resetRaidHold();
    raidMoving = false;
    addLog(
      rs.lossReason === 'downed'
        ? 'The depot guards took you down. Loot lost. Press R to restart.'
        : 'Raid lost: the timer reached 0. Loot lost. Press R to restart.',
    );
    uiDirty = true;
    player.update(dt, { forward: 0, strafe: 0 }, 0);
    return;
  }
  if (keys.has('KeyF') || keys.has('Mouse0') || raidDevFire) tryFire(rs);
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
      raidMakeNoise(
        rs,
        player.x,
        player.z,
        action!.kind === 'heavyExit' ? RAID_AI.heavyExitNoiseRadius : RAID_AI.smallExitNoiseRadius,
        'exit',
      );
    }
    rs.call.progress += dt;
    if (rs.call.progress >= action!.seconds) {
      const exitId = rs.call.exitId;
      if (state.net.inNetRaid && state.net.client?.role === 'guest') {
        state.net.client.broadcast({ type: 'req', req: { type: 'exit', exitId } });
        rs.call = null;
        resetRaidHold();
        addLog('Exit call sent to the host server. Wait for the answer.');
        uiDirty = true;
      } else if (state.net.inNetRaid && state.net.client?.role === 'host') {
        // Host: record the host's own escape on its player record, then mirror it into the raid state.
        // The shared raid (clock, guards) keeps running for the guests in stepNetHost.
        const meRec = state.net.raidPlayers.find((p) => p.id === state.net.client!.selfId);
        if (meRec && hostApplyRequest(rs, meRec, { type: 'exit', exitId }).ok) {
          rs.phase = meRec.phase;
          rs.result = meRec.result;
          rs.call = null;
          rs.noises = [];
          rs.shots = [];
          settleRaidOnce(rs);
          const exit = RAID_EXITS.find((e) => e.id === exitId);
          addLog(
            `Escaped through ${exit?.name ?? 'the exit'}! ${resultSummary(rs)} The host server keeps the raid running for the guests.`,
          );
        }
        resetRaidHold();
        uiDirty = true;
      } else if (raidEscape(rs, exitId)) {
        const exit = RAID_EXITS.find((e) => e.id === exitId);
        settleRaidOnce(rs);
        addLog(`Escaped through ${exit?.name ?? 'the exit'}! ${resultSummary(rs)} Press R to restart.`);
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
  const kitBonus = raidFromCamp ? kitById(state.camp.kit).footSpeedBonus : 0;
  const speed = rs.mode === 'mecha' ? RAID_PROPS.mechaSpeed : RAID_PROPS.footSpeed + kitBonus;
  raidMoving = !busy && (input.forward !== 0 || input.strafe !== 0);
  player.update(dt, busy ? { forward: 0, strafe: 0 } : input, speed);
}

function raidPrompt(): Prompt | null {
  const rs = state.raid!;
  if (rs.phase === 'escaped') return { text: `ESCAPED — ${resultSummary(rs)} Press R to restart.`, tone: 'ok' };
  if (rs.phase === 'lost') {
    return {
      text:
        rs.lossReason === 'downed'
          ? 'DOWNED — the depot guards took you down. Loot lost. Press R to restart.'
          : 'LOST — the raid timer reached 0. Loot lost. Press R to restart.',
      tone: 'warn',
    };
  }
  const action = raidActionAt(rs, player.x, player.z);
  if (!action) {
    // No hold-E action here: show the weapon hint and the friendly-fire rule in force.
    const r = state.net.inNetRaid ? state.net.room : null;
    const ff = r ? `inside team ${r.friendlyFireInsideTeam ? 'ON' : 'OFF'} · between teams ON` : 'solo (no PvP)';
    return { text: `${WEAPON.name}: F or click to fire · ${WEAPON.damage} dmg · friendly fire: ${ff}`, tone: 'ok' };
  }
  if (action.blocked) return { text: action.blocked, tone: 'warn' };
  const isCall = action.kind === 'smallExit' || action.kind === 'heavyExit';
  let progress: number | undefined;
  if (isCall) {
    if (rs.call && rs.call.exitId === action.key) progress = rs.call.progress / action.seconds;
  } else if (raidHoldKey === action.key && raidHoldTime > 0) {
    progress = raidHoldTime / action.seconds;
  }
  return { text: action.label, progress, tone: 'ok', extra: isCall ? 'Stay in the zone. Leaving or releasing E resets the call' : undefined };
}

function refreshRaidHud(): void {
  const rs = state.raid!;
  if (!rs) return;
  bagCount.textContent = `${rs.small.length} / ${rs.bagSmallMax} small · ${rs.heavy.length} / ${RAID_PROPS.bagHeavyInMecha} heavy`;
  const slots: string[] = [];
  for (let i = 0; i < rs.bagSmallMax; i++) {
    const k = rs.small[i];
    slots.push(
      k
        ? `<div class="slot"><span class="slot-name">${LOOT_META[k].name}</span><span class="slot-kind">small</span></div>`
        : `<div class="slot empty">${i === 0 ? 'small' : '—'}</div>`,
    );
  }
  for (let i = 0; i < RAID_PROPS.bagHeavyInMecha; i++) {
    const k = rs.heavy[i];
    slots.push(
      k
        ? `<div class="slot"><span class="slot-name">${LOOT_META[k].name}</span><span class="slot-kind">heavy</span></div>`
        : `<div class="slot empty">${i === 0 ? 'heavy' : '—'}</div>`,
    );
  }
  bagEl.innerHTML = slots.join('');
  logEl.innerHTML = state.log
    .slice(-7)
    .reverse()
    .map((l) => `<div class="log-line">${l.replace(/&/g, '&amp;').replace(/</g, '&lt;')}</div>`)
    .join('');
}

function tickRaidHud(prompt: Prompt | null): void {
  const rs = state.raid!;
  const left = raidSecondsLeft(rs);
  const phase = raidPhaseLabel(rs);
  clockTime.textContent = formatMMSS(left);
  clockPhase.textContent = phase;
  clockPhase.classList.toggle('dark', phase !== 'RAID');
  downedBanner.classList.add('hidden');
  // Health row in a raid: on foot 100, in a mecha 400. Guards hurt on contact.
  const hp = Math.ceil(rs.health);
  healthNum.textContent = `${hp} / ${rs.maxHealth}`;
  healthFill.style.width = `${Math.max(0, Math.min(100, (rs.health / rs.maxHealth) * 100))}%`;
  healthRow.classList.toggle('low', rs.health <= rs.maxHealth * 0.3 && rs.phase === 'active');
  healthRow.classList.toggle('down', rs.phase === 'lost');
  const zoneId = raidZoneAt(player.x, player.z);
  zoneName.textContent = 'DEPOT RAID';
  zoneSub.textContent = `${raidZoneName(zoneId)} · ${raidModeLabel(rs)}`;
  bannerTitle.textContent = rs.phase === 'escaped' ? 'ESCAPED' : rs.phase === 'lost' ? 'LOST' : phase === 'STORM' ? 'STORM' : 'DEPOT RAID';
  bannerSub.textContent =
    rs.phase === 'escaped'
      ? resultSummary(rs)
      : rs.phase === 'lost'
        ? rs.lossReason === 'downed'
          ? 'The depot guards took you down. Loot lost.'
          : 'The raid timer reached 0. Loot lost.'
        : `${raidZoneName(zoneId)} · ${raidModeLabel(rs)} · ${formatMMSS(left)} left`;
  gatesTitle.textContent = 'Raid exits';
  const rows: string[] = [];
  if (state.net.inNetRaid && state.net.room && state.net.client) {
    const r = state.net.room;
    const me = r.players.find((p) => p.id === state.net.client!.selfId);
    rows.push(
      `<div class="gate-row open"><div><strong>Session ${r.code}</strong></div><div class="gate-state">${modeById(r.mode).name} · ${r.players.length} human${r.players.length === 1 ? '' : 's'} · you are ${state.net.client.role} · team ${me ? (me.team === 0 ? 'A' : 'B') : '-'}</div></div>`,
    );
  }
  {
    const r = state.net.inNetRaid ? state.net.room : null;
    const ff = r ? `inside team ${r.friendlyFireInsideTeam ? 'ON' : 'OFF'} · between teams ON` : 'solo (no PvP)';
    rows.push(
      `<div class="gate-row open"><div><strong>${WEAPON.name}</strong></div><div class="gate-state">${WEAPON.damage} dmg · ${WEAPON.cooldownSeconds} s · F or click · friendly fire: ${ff}</div></div>`,
    );
  }
  const chasing = raidChasers(rs);
  const searching = rs.enemies.filter((e) => e.active && e.state === 'investigate').length;
  rows.push(
    `<div class="gate-row${chasing ? ' open' : ''}"><div><strong>Depot guards</strong></div><div class="gate-state">${
      chasing ? `${chasing} chasing you` : searching ? `${searching} searching` : 'on patrol'
    }${chasing && searching ? ` · ${searching} searching` : ''}</div></div>`,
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
              ? `opens in ${formatMMSS(RAID_PROPS.heavyExitOpensAtSeconds - rs.time)}`
              : st === 'open'
                ? `OPEN · ${RAID_PROPS.callHeavyExitSeconds} s call in a mecha`
                : 'closed by storm';
      rows.push(
        `<div class="gate-row${st === 'open' || calling ? ' open' : ''}"><div><strong>${e.name}</strong></div><div class="gate-state">${status}</div></div>`,
      );
    }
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
    else if (e.code === 'KeyF') keys.add('KeyF');
    else if (e.code === 'KeyR') restartRaid();
    else if (e.code === 'KeyV') toggleView();
    else if (e.code === 'KeyC') toggleCamp();
    else if (e.code === 'Escape' && state.campOpen) toggleCamp(false);
    return;
  }
  if (e.code === 'Escape') {
    if (state.shopOpen) closeShop();
    else if (state.handoffOpen) closeHandoff();
    return;
  }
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
campBtn.addEventListener('click', () => toggleCamp());
campOverlay.addEventListener('click', (e) => {
  const t = e.target as HTMLElement;
  const target = t.closest<HTMLElement>('[data-action]');
  if (!target) {
    if (e.target === campOverlay) toggleCamp(false);
    return;
  }
  const action = target.dataset.action;
  const id = target.dataset.id ?? '';
  if (action === 'close') toggleCamp(false);
  else if (action === 'kit' && CAMP_KITS.some((k) => k.id === id)) {
    state.camp.kit = id as KitId;
    saveCamp();
    refreshCampCard();
  } else if (action === 'goal' && CAMP_GOALS.some((g) => g.id === id)) {
    state.camp.goal = id as GoalId;
    saveCamp();
    refreshCampCard();
  } else if (action === 'build') {
    if (buildMecha(state.camp)) {
      saveCamp();
      addLog(`Garage: built a mecha (${state.camp.stash.mecha} in the Garage).`);
      refreshCampCard();
    }
  } else if (action === 'start-foot') startRaidFromCamp('foot');
  else if (action === 'start-mecha') startRaidFromCamp('mecha');
  else if (action === 'join') {
    state.crawlerGuest = id;
    addLog(`Joined a friend's crawler as a guest. Your loot still goes to your own stash.`);
    sendPresence();
    refreshCampCard();
  } else if (action === 'leave') {
    state.crawlerGuest = null;
    addLog('Left the friend crawler. Your crawler is yours again.');
    sendPresence();
    refreshCampCard();
  } else if (action === 'mode') {
    if (!state.net.client && MODES.some((m) => m.id === id)) {
      state.net.mode = id as GameMode;
      state.net.error = '';
      refreshCampCard();
    }
  } else if (action === 'host-room') void hostRoom(state.net.mode);
  else if (action === 'join-code') {
    const inp = campCard.querySelector<HTMLInputElement>('#joinCodeInput');
    const code = (inp?.value ?? state.net.joinCode).trim().toUpperCase();
    state.net.joinCode = code;
    void joinRoom(code);
  } else if (action === 'find-public') void findPublic();
  else if (action === 'leave-session') leaveNet();
  else if (action === 'ff') toggleFriendlyFire();
  else if (action === 'goto') void hostGoLocation(id as LocationId);
});
campCard.addEventListener('input', (e) => {
  const t = e.target as HTMLInputElement;
  if (t && t.id === 'joinCodeInput') state.net.joinCode = t.value.toUpperCase();
});

const dom = renderer.domElement;
let dragging = false;
let lastX = 0;
let lastY = 0;
dom.addEventListener('pointerdown', (e) => {
  // Left click fires in a raid (F also fires).
  if (state.raid && e.button === 0) keys.add('Mouse0');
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
  keys.delete('Mouse0');
  try {
    dom.releasePointerCapture(e.pointerId);
  } catch {
    /* pointer already released */
  }
});
dom.addEventListener('pointercancel', () => {
  dragging = false;
  keys.delete('Mouse0');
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
const requestedZone = new URLSearchParams(location.search).get('zone');
const startZone: Zone | null =
  requestedZone === 'modern' || requestedZone === 'scifi' || requestedZone === 'fantasy' ? requestedZone : null;
const raidParam = new URLSearchParams(location.search).get('raid');
const campParam = new URLSearchParams(location.search).get('camp');
if (raidParam === '1' || raidParam === 'mecha') {
  enterRaid(raidParam === 'mecha' ? 'mecha' : 'foot');
} else if (campParam === '1') {
  enterRaid('foot');
  toggleCamp(true);
} else if (new URLSearchParams(location.search).get('room')) {
  enterRaid('foot', 0, true);
  void joinRoom(new URLSearchParams(location.search).get('room') ?? '');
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
    if (state.shopOpen || state.handoffOpen) {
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
    if (state.inHinge) {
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
    } else {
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
      holdE: (down: boolean) => {
        raidDevHold = !!down;
      },
      fire: () => {
        if (state.raid) tryFire(state.raid);
      },
      setFire: (down: boolean) => {
        raidDevFire = !!down;
      },
      aim: (dx: number, dz: number) => {
        player.camYaw = Math.atan2(-dx, -dz);
      },
      shots: () => state.raid?.shots ?? [],
      restart: () => restartRaid(),
      camp: () => state.camp,
      toggleCamp: (open?: boolean) => toggleCamp(open),
      startFromCamp: (mode: MoveMode = 'foot') => startRaidFromCamp(mode),
      resetCamp: () => {
        state.camp = createCampState();
        saveCamp();
        refreshCampCard();
      },
      noise: (x: number, z: number, radius: number) => {
        if (state.raid) raidMakeNoise(state.raid, x, z, radius, 'gate');
      },
      enemies: () => state.raid?.enemies ?? [],
      placeAt: (x: number, z: number) => player.placeAt(x, z),
      loot: () => RAID_LOOT.map((l) => ({ id: l.id, kind: l.kind, x: l.x, z: l.z })),
      net: () => ({
        role: state.net.client?.role ?? null,
        code: state.net.room?.code ?? state.net.client?.code ?? '',
        server: state.net.client?.server ?? '',
        room: state.net.room,
        myId: state.net.client?.selfId ?? '',
        inRaid: state.net.inNetRaid,
        mode: state.net.mode,
        error: state.net.error,
        busy: state.net.busy,
        players: state.net.snapPlayers.map((p) => ({ id: p.id, name: p.name, team: p.team, x: p.x, z: p.z, phase: p.phase, mode: p.mode, health: p.health, small: p.small.length, heavy: p.heavy.length })),
        raidPlayers: state.net.raidPlayers.map((p) => ({ id: p.id, name: p.name, team: p.team, x: p.x, z: p.z, health: p.health, phase: p.phase })),
      }),
      netMode: (m: GameMode) => {
        state.net.mode = m;
        refreshCampCard();
      },
      hostRoom: (m?: GameMode) => hostRoom(m ?? state.net.mode),
      joinRoom: (code: string) => joinRoom(code),
      findPublic: () => findPublic(),
      leaveNet: () => leaveNet(),
      goto: (to: LocationId) => hostGoLocation(to),
      netStartRaid: (m: MoveMode = 'foot') => startRaidFromCamp(m),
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
  if (state.raid) {
    if (lastSkyKey !== 'raid') applyRaidSky();
    player.group.visible = false;
    const rs = state.raid;
    raidView.setPeers(
      state.net.inNetRaid
        ? state.net.snapPlayers
            .filter((p) => p.id !== (state.net.client?.selfId ?? ''))
            .map((p) => ({ id: p.id, name: p.name, team: p.team, x: p.x, z: p.z, facing: p.facing, mode: p.mode, phase: p.phase }))
        : [],
    );
    raidView.update(timeSec, dtGame, {
      rs,
      x: player.x,
      z: player.z,
      facing: player.facing,
      moving: raidMoving,
      firstPerson: player.view === 'first',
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
    if (`${state.zone}:${dark ? 'dark' : 'light'}` !== lastSkyKey) applySky(state.zone, dark);
    zoneWorlds[state.zone].update(timeSec, dtGame, dark);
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
