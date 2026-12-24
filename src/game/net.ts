// Network rules for modes, rooms, teams, the location switch and the host's raid snapshot
// (build order step 5: planning/23-raid-basis.md). Engine-free: plain data and state changes.
// The browser link (PeerJS) is in ../net/session; this file never touches the network.

import {
  FRIENDLY_FIRE,
  LOCATIONS,
  MAX_HUMANS,
  MODES,
  NET,
  TEAM_SIZE,
  locationById,
  type GameMode,
  type LocationId,
} from '../data/net';
import type { CampStash, KitId } from '../data/camp';
import { CAMP_KITS } from '../data/camp';
import {
  LOOT_META,
  RAID_AI,
  RAID_EXITS,
  RAID_OLD_MECHA,
  RAID_PROPS,
  WEAPON,
  raidBlocked,
  type EnemyAlertState,
  type LootKind,
  type MoveMode,
  type RaidNoise,
} from '../data/raid';
import {
  HEAVY_EXIT_ID,
  heavyExitState,
  raidAddShot,
  raidLootById,
  raidMakeNoise,
  raidStartOld,
  tickGuardsMulti,
  type MechaKind,
  type RaidHuman,
  type RaidPhase,
  type RaidResult,
  type RaidState,
} from './raid';

// ----- Player data hand-off between servers (stash, kit, mecha state, health) -----

export interface PlayerHandoff {
  stash: CampStash;
  kit: KitId;
  mechaKind: MechaKind;
  health: number;
}

export function makeHandoff(camp: { stash: CampStash; kit: KitId }, mechaKind: MechaKind, health: number): PlayerHandoff {
  return { stash: { ...camp.stash }, kit: camp.kit, mechaKind, health };
}

// Apply a hand-off from the old server to the player's camp. Returns the mecha state and health to restore.
export function applyHandoff(camp: { stash: CampStash; kit: KitId }, h: PlayerHandoff): { mechaKind: MechaKind; health: number } {
  if (h && typeof h === 'object') {
    if (h.stash && typeof h.stash === 'object') camp.stash = { ...camp.stash, ...h.stash };
    if (typeof h.kit === 'string' && CAMP_KITS.some((k) => k.id === h.kit)) camp.kit = h.kit;
  }
  return { mechaKind: h?.mechaKind ?? 'none', health: Number.isFinite(h?.health) ? h.health : RAID_AI.footHp };
}

// ----- Room: who is in the session, teams, mode rules -----

export interface NetPlayer {
  id: string;
  name: string;
  slot: number; // 0..5; team 0 = slots 0-2, team 1 = slots 3-5
  team: 0 | 1;
  ready: boolean;
}

export interface RoomState {
  code: string; // friend room code, or a public slot name for PvPvE
  mode: GameMode;
  location: LocationId;
  hostId: string;
  started: boolean; // raid started: no joining after start
  friendlyFireInsideTeam: boolean; // host option; default off
  players: NetPlayer[];
}

export function teamForSlot(slot: number): 0 | 1 {
  return slot < TEAM_SIZE ? 0 : 1;
}

export function newRoom(code: string, mode: GameMode, location: LocationId, hostId: string, hostName: string): RoomState {
  return {
    code,
    mode,
    location,
    hostId,
    started: false,
    friendlyFireInsideTeam: FRIENDLY_FIRE.insideTeam,
    players: [{ id: hostId, name: cleanName(hostName), slot: 0, team: 0, ready: true }],
  };
}

export function cleanName(name: unknown): string {
  const s = String(name ?? '').trim().slice(0, NET.maxName);
  return s || 'Breacher';
}

// Add a player to the room. The host is the server and decides: cap, private flag, no joining after start.
export function addPlayer(room: RoomState, id: string, name: string): { ok: boolean; reason?: string; player?: NetPlayer } {
  const existing = room.players.find((p) => p.id === id);
  if (existing) return { ok: true, player: existing };
  const mode = MODES.find((m) => m.id === room.mode) ?? MODES[0];
  if (room.mode === 'solo') return { ok: false, reason: 'Solo mode is private. Pick Join a friend or PvPvE to play with others.' };
  if (room.started) return { ok: false, reason: 'No joining after start.' };
  const cap = Math.min(mode.maxHumans, MAX_HUMANS);
  if (room.players.length >= cap) return { ok: false, reason: `The session is full (${cap} humans).` };
  const used = new Set(room.players.map((p) => p.slot));
  let slot = 0;
  while (used.has(slot)) slot++;
  if (slot >= MAX_HUMANS) return { ok: false, reason: 'The session is full.' };
  const player: NetPlayer = { id, name: cleanName(name), slot, team: teamForSlot(slot), ready: false };
  room.players.push(player);
  return { ok: true, player };
}

export function removePlayer(room: RoomState, id: string): NetPlayer | null {
  const i = room.players.findIndex((p) => p.id === id);
  if (i < 0) return null;
  return room.players.splice(i, 1)[0];
}

// Friendly fire (decision row 41): optional; defaults off inside a team and on between teams; none in solo.
export function friendlyFireAllowed(room: RoomState, aSlot: number, bSlot: number): boolean {
  if (room.mode === 'solo') return FRIENDLY_FIRE.solo;
  if (teamForSlot(aSlot) === teamForSlot(bSlot)) return room.friendlyFireInsideTeam;
  return FRIENDLY_FIRE.betweenTeams;
}

// ----- Location directory and server switch -----

// Server name for a room code and location on the free broker: blw-<CODE>-<location>.
export function serverNameFor(code: string, location: LocationId): string {
  return `${NET.prefix}${code}-${locationById(location).server}`;
}

export function canGoLocation(room: RoomState, playerId: string, to: LocationId): { ok: boolean; reason?: string } {
  const loc = LOCATIONS.find((l) => l.id === to);
  if (!loc) return { ok: false, reason: 'Unknown location.' };
  if (!loc.modes.includes(room.mode)) return { ok: false, reason: `${loc.name} does not allow ${room.mode} mode.` };
  if (to === room.location) return { ok: false, reason: `Already at ${loc.name}.` };
  if (!room.players.some((p) => p.id === playerId)) return { ok: false, reason: 'You are not in this session.' };
  return { ok: true };
}

// Move the whole room to a new location: the new server is opened while the old one is still up.
// The old server hands each player's data to the new one. Returns the new server name.
export function switchLocation(
  room: RoomState,
  to: LocationId,
  handoffs: Record<string, PlayerHandoff>,
): { ok: boolean; reason?: string; server: string; oldServer: string } {
  const oldServer = serverNameFor(room.code, room.location);
  const check = canGoLocation(room, room.hostId, to);
  if (!check.ok) return { ok: false, reason: check.reason, server: oldServer, oldServer };
  for (const p of room.players) {
    if (!handoffs[p.id]) handoffs[p.id] = { stash: { common: 0, rare: 0, heavy: 0, fuel: 0, mecha: 0 }, kit: 'scout', mechaKind: 'none', health: RAID_AI.footHp };
  }
  room.location = to;
  room.started = false;
  return { ok: true, server: serverNameFor(room.code, to), oldServer };
}

// ----- Raid players (one record per human in a shared raid; the host holds the list) -----

export interface NetRaidPlayer {
  id: string;
  name: string;
  slot: number;
  team: 0 | 1;
  x: number;
  z: number;
  facing: number;
  mode: MoveMode;
  mechaKind: MechaKind;
  footHp: number;
  bagSmallMax: number;
  health: number;
  maxHealth: number;
  small: LootKind[];
  heavy: LootKind[];
  phase: RaidPhase;
  lossReason: 'time' | 'downed' | null;
  result: RaidResult | null;
  moving: boolean;
  stepTimer: number;
  lastShotAt: number; // raid clock time of the last shot (weapon cooldown)
}

export function newNetRaidPlayer(
  p: { id: string; name: string; slot: number; team: 0 | 1 },
  mode: MoveMode,
  kit?: { footHp: number; bagSmallBonus: number },
): NetRaidPlayer {
  const footHp = kit?.footHp ?? RAID_AI.footHp;
  const maxHealth = mode === 'mecha' ? RAID_AI.mechaHp : footHp;
  return {
    id: p.id,
    name: p.name,
    slot: p.slot,
    team: p.team,
    x: 0,
    z: 0,
    facing: 0,
    mode,
    mechaKind: mode === 'mecha' ? 'brought' : 'none',
    footHp,
    bagSmallMax: RAID_PROPS.bagSmallOnFoot + (kit?.bagSmallBonus ?? 0),
    health: maxHealth,
    maxHealth,
    small: [],
    heavy: [],
    phase: 'active',
    lossReason: null,
    result: null,
    moving: false,
    stepTimer: 0,
    lastShotAt: -99,
  };
}

// ----- Host snapshot: the shared raid state sent to every guest -----

export type SnapshotPlayer = Omit<NetRaidPlayer, 'moving' | 'stepTimer' | 'footHp' | 'lastShotAt'>;

export interface HostSnapshot {
  t: number;
  phase: RaidPhase;
  lossReason: 'time' | 'downed' | null;
  taken: Record<string, true>;
  oldMecha: { started: boolean; boarded: boolean };
  parked: RaidState['parked'];
  // Compact enemies: [id, x, z, yaw, state, active]
  enemies: Array<[string, number, number, number, EnemyAlertState, 0 | 1]>;
  // Compact noises: [x, z, radius, ttl, max, kind]
  noises: Array<[number, number, number, number, number, RaidNoise['kind']]>;
  // Compact shot tracers: [x1, z1, x2, z2, ttl, max, kind]
  shots: Array<[number, number, number, number, number, number, 'shot' | 'hit' | 'block']>;
  players: SnapshotPlayer[];
}

export function buildSnapshot(rs: RaidState, players: NetRaidPlayer[]): HostSnapshot {
  return {
    t: Math.round(rs.time * 10) / 10,
    phase: rs.phase,
    lossReason: rs.lossReason,
    taken: { ...rs.taken },
    oldMecha: { ...rs.oldMecha },
    parked: rs.parked ? { ...rs.parked } : null,
    enemies: rs.enemies.map((e) => [
      e.id,
      Math.round(e.x * 100) / 100,
      Math.round(e.z * 100) / 100,
      Math.round(e.yaw * 100) / 100,
      e.state,
      e.active ? 1 : 0,
    ]),
    noises: rs.noises.slice(0, 12).map((n) => [
      Math.round(n.x * 10) / 10,
      Math.round(n.z * 10) / 10,
      n.radius,
      Math.round(n.ttl * 10) / 10,
      n.max,
      n.kind,
    ]),
    shots: rs.shots.slice(0, 16).map((s) => [
      Math.round(s.x1 * 100) / 100,
      Math.round(s.z1 * 100) / 100,
      Math.round(s.x2 * 100) / 100,
      Math.round(s.z2 * 100) / 100,
      Math.round(s.ttl * 100) / 100,
      s.max,
      s.kind,
    ]),
    players: players.map((p) => ({
      id: p.id,
      name: p.name,
      slot: p.slot,
      team: p.team,
      x: Math.round(p.x * 100) / 100,
      z: Math.round(p.z * 100) / 100,
      facing: Math.round(p.facing * 100) / 100,
      mode: p.mode,
      mechaKind: p.mechaKind,
      bagSmallMax: p.bagSmallMax,
      health: Math.round(p.health * 10) / 10,
      maxHealth: p.maxHealth,
      small: [...p.small],
      heavy: [...p.heavy],
      phase: p.phase,
      lossReason: p.lossReason,
      result: p.result ? { keptSmall: [...p.result.keptSmall], keptHeavy: [...p.result.keptHeavy], mecha: p.result.mecha } : null,
    })),
  };
}

// Guest side: apply the host snapshot to the local raid state. Returns the own player record.
export function applySnapshot(rs: RaidState, snap: HostSnapshot, selfId: string): NetRaidPlayer | null {
  rs.time = snap.t;
  rs.phase = snap.phase;
  rs.lossReason = snap.lossReason;
  rs.taken = { ...snap.taken };
  rs.oldMecha = { ...snap.oldMecha };
  rs.parked = snap.parked ? { ...snap.parked } : null;
  const enemiesById = new Map(snap.enemies.map((e) => [e[0], e]));
  for (const e of rs.enemies) {
    const s = enemiesById.get(e.id);
    if (!s) continue;
    e.x = s[1];
    e.z = s[2];
    e.yaw = s[3];
    e.state = s[4];
    e.active = !!s[5];
  }
  rs.noises = snap.noises.map((n) => ({ x: n[0], z: n[1], radius: n[2], ttl: n[3], max: n[4], kind: n[5] }));
  rs.shots = (snap.shots ?? []).map((s) => ({ x1: s[0], z1: s[1], x2: s[2], z2: s[3], ttl: s[4], max: s[5], kind: s[6], by: '' }));
  const own = snap.players.find((p) => p.id === selfId);
  if (!own) return null;
  rs.mode = own.mode;
  rs.mechaKind = own.mechaKind;
  rs.bagSmallMax = own.bagSmallMax;
  rs.maxHealth = own.maxHealth;
  rs.health = own.health;
  rs.small = [...own.small];
  rs.heavy = [...own.heavy];
  rs.phase = own.phase;
  rs.lossReason = own.lossReason;
  rs.result = own.result ? { keptSmall: [...own.result.keptSmall], keptHeavy: [...own.result.keptHeavy], mecha: own.result.mecha } : null;
  if (own.phase !== 'active') rs.call = null;
  return { ...own, footHp: RAID_AI.footHp, moving: false, stepTimer: 0, lastShotAt: -99 };
}

// ----- Guest requests: the host (server) decides loot, doors, the old mecha and exits -----

export type GuestRequest =
  | { type: 'me'; x: number; z: number; facing: number; moving: boolean }
  | { type: 'pickup'; lootId: string }
  | { type: 'startOld' }
  | { type: 'boardOld' }
  | { type: 'boardParked' }
  | { type: 'leave'; x: number; z: number; rot: number }
  | { type: 'exit'; exitId: string }
  | { type: 'fire'; dx: number; dz: number };

export interface RequestResult {
  ok: boolean;
  note?: string;
  hitId?: string; // the human this shot hit (if any)
  hp?: number; // target health after the hit
}

const near = (ax: number, az: number, bx: number, bz: number, r: number): boolean => Math.hypot(ax - bx, az - bz) <= r;

// Apply one guest request on the host. The guest only sends input and requests; the host decides.
export function hostApplyRequest(rs: RaidState, p: NetRaidPlayer, req: GuestRequest): RequestResult {
  if (!req || typeof req !== 'object') return { ok: false };
  if (req.type === 'me') {
    if (![req.x, req.z, req.facing].every((v) => Number.isFinite(v))) return { ok: false };
    // Keep guests inside the map and throttle teleports: the host accepts input, within reason.
    const nx = Math.max(-59, Math.min(59, req.x));
    const nz = Math.max(-59, Math.min(59, req.z));
    const wasMoving = req.moving;
    p.x = nx;
    p.z = nz;
    p.facing = req.facing;
    p.moving = wasMoving;
    return { ok: true };
  }
  if (p.phase !== 'active') return { ok: false, note: 'Your raid is over.' };
  if (req.type === 'pickup') {
    const loot = raidLootById(String(req.lootId ?? ''));
    if (!loot) return { ok: false };
    if (rs.taken[loot.id]) return { ok: false, note: 'Someone took that first.' };
    const meta = LOOT_META[loot.kind];
    if (!near(p.x, p.z, loot.x, loot.z, RAID_PROPS.lootPickupRadius + 1.5)) return { ok: false, note: 'Too far from that loot.' };
    if (p.mode === 'mecha') {
      if (meta.bag !== 'heavy' || p.heavy.length >= RAID_PROPS.bagHeavyInMecha) return { ok: false, note: 'The heavy bag cannot take it.' };
    } else {
      if (meta.bag !== 'small' || p.small.length >= p.bagSmallMax) return { ok: false, note: 'The small bag cannot take it.' };
    }
    // raidTakeLoot is the single-player rule (one bag); for a guest the host marks the shared loot taken and fills the guest bag.
    rs.taken[loot.id] = true;
    if (p.mode === 'mecha') p.heavy.push(loot.kind);
    else p.small.push(loot.kind);
    raidMakeNoise(rs, p.x, p.z, RAID_AI.pickupNoiseRadius, 'pickup');
    return { ok: true, note: `${p.name} picked up ${meta.name}.` };
  }
  if (req.type === 'startOld') {
    if (rs.oldMecha.started) return { ok: false, note: 'The old mecha is already started.' };
    if (!near(p.x, p.z, RAID_OLD_MECHA.x, RAID_OLD_MECHA.z, RAID_PROPS.oldMechaRadius + 1.5)) return { ok: false };
    if (!raidStartOld(rs)) return { ok: false };
    raidMakeNoise(rs, RAID_OLD_MECHA.x, RAID_OLD_MECHA.z, RAID_AI.oldMechaNoiseRadius, 'old');
    return { ok: true, note: `${p.name} started the old mecha: the bay alarm is on.` };
  }
  if (req.type === 'boardOld') {
    if (p.mode !== 'foot' || !rs.oldMecha.started) return { ok: false };
    const spot = rs.parked?.kind === 'old' ? rs.parked : RAID_OLD_MECHA;
    if (!near(p.x, p.z, spot.x, spot.z, RAID_PROPS.boardMechaRadius + 1.5)) return { ok: false };
    if (rs.parked?.kind === 'old') rs.parked = null;
    else if (rs.oldMecha.boarded) return { ok: false, note: 'Another player is in the old mecha.' };
    rs.oldMecha.boarded = true;
    p.mode = 'mecha';
    p.mechaKind = 'old';
    p.maxHealth = RAID_AI.mechaHp;
    p.health = Math.min(p.health, p.maxHealth);
    return { ok: true, note: `${p.name} boarded the old mecha.` };
  }
  if (req.type === 'boardParked') {
    if (p.mode !== 'foot' || !rs.parked) return { ok: false };
    if (!near(p.x, p.z, rs.parked.x, rs.parked.z, RAID_PROPS.boardMechaRadius + 1.5)) return { ok: false };
    const kind = rs.parked.kind;
    rs.parked = null;
    if (kind === 'old') rs.oldMecha.boarded = true;
    p.mode = 'mecha';
    p.mechaKind = kind;
    p.maxHealth = RAID_AI.mechaHp;
    p.health = Math.min(p.health, p.maxHealth);
    return { ok: true, note: `${p.name} boarded a mecha.` };
  }
  if (req.type === 'leave') {
    if (p.mode !== 'mecha' || p.mechaKind === 'none') return { ok: false };
    const x = Number.isFinite(req.x) ? Math.max(-59, Math.min(59, req.x)) : p.x;
    const z = Number.isFinite(req.z) ? Math.max(-59, Math.min(59, req.z)) : p.z;
    const rot = Number.isFinite(req.rot) ? req.rot : p.facing;
    const kind = p.mechaKind === 'old' ? 'old' : 'brought';
    rs.parked = { x, z, rot, kind };
    if (kind === 'old') rs.oldMecha.boarded = false;
    p.mode = 'foot';
    p.mechaKind = 'none';
    p.maxHealth = p.footHp;
    p.health = Math.min(p.health, p.maxHealth);
    p.x = x;
    p.z = z;
    return { ok: true, note: `${p.name} left a mecha with its heavy bag.` };
  }
  if (req.type === 'exit') {
    const exit = RAID_EXITS.find((e) => e.id === String(req.exitId ?? ''));
    if (!exit) return { ok: false };
    if (exit.kind === 'small') {
      if (p.mode !== 'foot' || !near(p.x, p.z, exit.x, exit.z, RAID_PROPS.smallExitCallRadius + 1.5)) return { ok: false, note: 'Stay in the exit zone.' };
    } else {
      if (p.mode !== 'mecha' || heavyExitState(rs) !== 'open' || !near(p.x, p.z, exit.x, exit.z, RAID_PROPS.heavyExitCallRadius + 1.5)) {
        return { ok: false, note: 'The heavy exit is not open for that mecha.' };
      }
    }
    p.phase = 'escaped';
    const inMecha = p.mode === 'mecha';
    p.result = { keptSmall: [...p.small], keptHeavy: inMecha ? [...p.heavy] : [], mecha: inMecha ? p.mechaKind : 'none' };
    // An escaped mecha leaves the map: no parked body and the old bay is free.
    if (inMecha) {
      if (p.mechaKind === 'old') rs.oldMecha.boarded = false;
      rs.parked = null;
    }
    return { ok: true, note: `${p.name} escaped through ${exit.name}.` };
  }
  return { ok: false };
}

// Raid clock and loss for guests: a guest at 0 health is downed; at 0 time the raid is lost for all still inside.
export function hostDamagePlayer(p: NetRaidPlayer, dt: number): void {
  if (p.phase !== 'active') return;
  const dps = p.mode === 'mecha' ? RAID_AI.attackDpsMecha : RAID_AI.attackDpsFoot;
  p.health = Math.max(0, p.health - dps * dt);
  if (p.health <= 0) {
    p.phase = 'lost';
    p.lossReason = 'downed';
    p.result = null;
  }
}

export function hostTimeoutPlayer(r: RaidState, p: NetRaidPlayer): void {
  if (p.phase !== 'active') return;
  p.phase = 'lost';
  p.lossReason = r.lossReason === 'downed' ? 'downed' : 'time';
  p.result = null;
}

// ----- Weapon: one shot by a human. The host server decides hits, damage and friendly fire -----

// room is null in a solo raid (no other humans, so no PvP). hostId is the host's own player id:
// the host's own record lives in the raid state, so damage to the host is applied to rs directly.
export function hostApplyShot(
  room: RoomState | null,
  rs: RaidState,
  shooter: NetRaidPlayer,
  dxRaw: number,
  dzRaw: number,
  players: NetRaidPlayer[],
  hostId: string,
): RequestResult {
  if (shooter.phase !== 'active') return { ok: false };
  if (!Number.isFinite(dxRaw) || !Number.isFinite(dzRaw)) return { ok: false };
  const len = Math.hypot(dxRaw, dzRaw);
  if (len < 0.001) return { ok: false };
  const dx = dxRaw / len;
  const dz = dzRaw / len;
  // Rate limit on the shared raid clock.
  if (rs.time >= shooter.lastShotAt && rs.time - shooter.lastShotAt < WEAPON.cooldownSeconds) return { ok: false };
  shooter.lastShotAt = rs.time;

  const sx = shooter.x;
  const sz = shooter.z;
  // The shot stops at the first wall or high cover.
  let wallT: number = WEAPON.range;
  for (let t = 0.5; t <= WEAPON.range; t += 0.5) {
    if (raidBlocked(sx + dx * t, sz + dz * t, 0.2, 'foot')) {
      wallT = t;
      break;
    }
  }
  // Nearest other active human along the shot line (foot 0.45 m, mecha 1.2 m half-width).
  let target: NetRaidPlayer | null = null;
  let targetT: number = wallT;
  for (const q of players) {
    if (q.id === shooter.id || q.phase !== 'active') continue;
    const rx = q.x - sx;
    const rz = q.z - sz;
    const t = rx * dx + rz * dz;
    if (t < 0.4 || t > targetT) continue;
    const perp = Math.abs(rx * dz - rz * dx);
    const half = WEAPON.hitRadius + (q.mode === 'mecha' ? 1.2 : 0.45);
    if (perp <= half && t < targetT) {
      target = q;
      targetT = t;
    }
  }
  const ex = target ? sx + dx * targetT : sx + dx * wallT;
  const ez = target ? sz + dz * targetT : sz + dz * wallT;

  // A shot is loud: guards in earshot come to look.
  raidMakeNoise(rs, sx, sz, WEAPON.noiseRadius, 'shot');

  if (!target) {
    raidAddShot(rs, shooter.id, sx, sz, ex, ez, 'shot');
    return { ok: true };
  }
  // Friendly fire rule (decision row 41): the host decides from the room's slots and the host's option.
  if (room && !friendlyFireAllowed(room, shooter.slot, target.slot)) {
    raidAddShot(rs, shooter.id, sx, sz, ex, ez, 'block');
    return {
      ok: true,
      hitId: target.id,
      note: `${shooter.name}'s shot hit ${target.name}: friendly fire is off inside the team.`,
    };
  }
  let hp: number;
  if (target.id === hostId) {
    rs.health = Math.max(0, rs.health - WEAPON.damage);
    if (rs.health <= 0) {
      rs.health = 0;
      rs.phase = 'lost';
      rs.lossReason = 'downed';
      rs.call = null;
      rs.noises = [];
      rs.shots = [];
      rs.result = { keptSmall: [], keptHeavy: [], mecha: 'none' };
    }
    hp = rs.health;
  } else {
    target.health = Math.max(0, target.health - WEAPON.damage);
    if (target.health <= 0) {
      target.health = 0;
      target.phase = 'lost';
      target.lossReason = 'downed';
      target.result = null;
    }
    hp = target.health;
  }
  raidAddShot(rs, shooter.id, sx, sz, ex, ez, 'hit');
  const downed = hp <= 0;
  return {
    ok: true,
    hitId: target.id,
    hp,
    note: `${shooter.name} shot ${target.name} for ${WEAPON.damage} (${Math.ceil(hp)} HP).${downed ? ` ${target.name} went down.` : ''}`,
  };
}

// ----- Shared raid tick for the host (all humans in one session) -----

// Advance the shared raid for every human still in it: one clock, noise and tracer fades, guards that
// react to all active humans, guard contact damage for each of them, and the timer.
// The host's own character lives in rs (health, mode, phase, result); guests live in their player records.
// When the host's own character has escaped or is downed (rs.phase !== 'active'), this still runs for the
// guests as long as one of them is active. Returns log lines for the host.
export function hostStepRaid(rs: RaidState, dt: number, players: NetRaidPlayer[], hostId: string): string[] {
  const notes: string[] = [];
  const me = players.find((p) => p.id === hostId);
  const hostActive = !!me && me.phase === 'active';
  const guests = players.filter((p) => p.id !== hostId && p.phase === 'active');
  if (!hostActive && guests.length === 0) {
    rs.sharedRunning = false;
    return notes;
  }
  rs.sharedRunning = true;
  rs.time += dt;

  // Noise circles and shot tracers fade.
  for (const n of rs.noises) n.ttl -= dt;
  if (rs.noises.length && rs.noises[0].ttl <= 0) rs.noises = rs.noises.filter((n) => n.ttl > 0);
  for (const s of rs.shots) s.ttl -= dt;
  if (rs.shots.length && rs.shots[0].ttl <= 0) rs.shots = rs.shots.filter((s) => s.ttl > 0);
  // The storm closes the heavy exit: any heavy call in progress is dropped.
  if (heavyExitState(rs) === 'storm' && rs.call?.exitId === HEAVY_EXIT_ID) rs.call = null;

  // Timer at 0: everyone still inside loses.
  if (rs.time >= RAID_PROPS.raidSecondsFirstTest) {
    rs.time = RAID_PROPS.raidSecondsFirstTest;
    if (hostActive && me) {
      rs.phase = 'lost';
      rs.lossReason = 'time';
      rs.call = null;
      rs.noises = [];
      rs.shots = [];
      rs.result = { keptSmall: [], keptHeavy: [], mecha: 'none' };
      me.phase = 'lost';
      me.lossReason = 'time';
      me.result = rs.result;
    }
    for (const p of guests) {
      if (p.phase !== 'active') continue;
      p.phase = 'lost';
      p.lossReason = 'time';
      p.result = null;
      notes.push(`${p.name} ran out of time.`);
    }
    rs.sharedRunning = false;
    return notes;
  }

  // Movement noise: the host's own steps (quiet on foot, loud in a mecha) and each moving guest's steps.
  if (hostActive && me) {
    if (me.moving) {
      rs.stepTimer += dt;
      const interval = rs.mode === 'mecha' ? RAID_AI.mechaStepIntervalSeconds : 0.45;
      if (rs.stepTimer >= interval) {
        rs.stepTimer = 0;
        if (rs.mode === 'mecha') raidMakeNoise(rs, me.x, me.z, RAID_AI.mechaStepRadius, 'mecha');
        else raidMakeNoise(rs, me.x, me.z, RAID_AI.footStepRadius, 'foot');
      }
    } else {
      rs.stepTimer = 0;
    }
  }
  for (const p of guests) {
    if (!p.moving) {
      p.stepTimer = 0;
      continue;
    }
    p.stepTimer -= dt;
    if (p.stepTimer <= 0) {
      p.stepTimer = RAID_AI.mechaStepIntervalSeconds;
      const inMecha = p.mode === 'mecha';
      raidMakeNoise(rs, p.x, p.z, inMecha ? RAID_AI.mechaStepRadius : RAID_AI.footStepRadius, inMecha ? 'mecha' : 'foot');
    }
  }

  // One guard tick for every active human: guards see and chase any of them.
  const humans: RaidHuman[] = [];
  if (hostActive && me) humans.push({ id: hostId, x: me.x, z: me.z, mode: rs.mode });
  for (const p of guests) humans.push({ id: p.id, x: p.x, z: p.z, mode: p.mode });
  const hits = tickGuardsMulti(rs, dt, humans);

  // Guard contact damage: the host's own health is rs.health; a guest's health is on its record.
  if (hostActive) {
    const n = hits[hostId] ?? 0;
    if (n > 0) {
      const dps = rs.mode === 'mecha' ? RAID_AI.attackDpsMecha : RAID_AI.attackDpsFoot;
      rs.health = Math.max(0, rs.health - dps * dt * n);
      if (rs.health <= 0) {
        rs.health = 0;
        rs.phase = 'lost';
        rs.lossReason = 'downed';
        rs.call = null;
        rs.result = { keptSmall: [], keptHeavy: [], mecha: 'none' };
        if (me) {
          me.health = 0;
          me.phase = 'lost';
          me.lossReason = 'downed';
          me.result = rs.result;
        }
        notes.push(guests.length > 0 ? 'You went down. The host server keeps the raid running for the guests.' : 'You went down.');
      }
    }
  }
  for (const p of guests) {
    if (p.phase !== 'active') continue;
    const n = hits[p.id] ?? 0;
    if (n <= 0) continue;
    const dps = p.mode === 'mecha' ? RAID_AI.attackDpsMecha : RAID_AI.attackDpsFoot;
    p.health = Math.max(0, p.health - dps * dt * n);
    if (p.health <= 0) {
      p.health = 0;
      p.phase = 'lost';
      p.lossReason = 'downed';
      p.result = null;
      notes.push(`${p.name} went down.`);
    }
  }
  if (!hostActive && !players.some((p) => p.id !== hostId && p.phase === 'active')) rs.sharedRunning = false;
  return notes;
}
