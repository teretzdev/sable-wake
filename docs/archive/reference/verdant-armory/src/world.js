import { Agent } from './agent.js';
import { EventBus } from './events.js';
import { FactionRegistry } from './factions.js';
import { normalizePatrolRoute, resolveProfile } from './profiles.js';
import { Spawner } from './spawner.js';
import { clampToBounds } from './math.js';

/** Deterministic 32-bit PRNG (mulberry32). */
export function createRng(seed = 1) {
  let state = Number(seed) >>> 0;
  return function random() {
    state = (state + 0x6d2b79f5) | 0;
    let t = Math.imul(state ^ (state >>> 15), 1 | state);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

/**
 * The simulation container: owns time, people, external targets, spawners,
 * factions, the RNG and the event bus. Call `update(dt)` every frame.
 */
export class AIWorld {
  constructor({ factions, bounds = null, seed = 1, rng = null, losCheck = null } = {}) {
    this.factions = factions ?? new FactionRegistry();
    this.bounds = bounds;
    this.losCheck = losCheck;
    this.events = new EventBus();
    this.random = typeof rng === 'function' ? rng : createRng(seed ?? 1);
    this.time = 0;
    this.agents = [];
    this.externalTargets = [];
    this.spawners = [];
    this._idCounter = 0;
    this._externalDeathOff = new Map();
  }

  on(type, handler) {
    return this.events.on(type, handler);
  }

  once(type, handler) {
    return this.events.once(type, handler);
  }

  off(type, handler) {
    this.events.off(type, handler);
  }

  emit(type, payload) {
    this.events.emit(type, payload);
  }

  nextAgentId(prefix = 'folk') {
    this._idCounter += 1;
    return `${prefix}-${this._idCounter}`;
  }

  /**
   * Add one AI person. `profile` can be a preset name or a profile object.
   * Options: position, yaw, faction, name, id, idPrefix, patrolRoute, leader,
   * motor, profileOverrides.
   */
  spawn(profile, options = {}) {
    const resolved = resolveProfile(profile, options.profileOverrides);
    if (options.faction != null) resolved.faction = options.faction;
    if (options.name != null) resolved.name = options.name;
    if (options.patrolRoute !== undefined) resolved.behavior.patrolRoute = normalizePatrolRoute(options.patrolRoute);

    const agent = new Agent(this, resolved, options);
    this.agents.push(agent);
    this.emit('spawned', { agent, respawned: false, time: this.time });
    return agent;
  }

  /** Register a non-agent target, such as the player's hero. */
  addExternalTarget(target) {
    if (!target || target.id == null) throw new Error('External target needs an id');
    if (!target.position) throw new Error('External target needs a position');
    if (!target.stats) throw new Error('External target needs stats');
    if (this.getTargetById(target.id)) throw new Error(`Duplicate target id: ${target.id}`);
    this.externalTargets.push(target);

    // External targets have their own Stats. Relay their deaths through the world.
    if (typeof target.stats.on === 'function') {
      const off = target.stats.on('died', (event) => {
        if (!this.externalTargets.includes(target)) return;
        this.emit('died', {
          agent: target,
          target,
          external: true,
          source: event.source ?? null,
          mode: event.mode ?? 'direct',
          time: this.time
        });
      });
      this._externalDeathOff.set(target.id, off);
    }
    return target;
  }

  removeTarget(id) {
    const index = this.externalTargets.findIndex((target) => target.id === id);
    if (index >= 0) this.externalTargets.splice(index, 1);
    this._externalDeathOff.get(id)?.();
    this._externalDeathOff.delete(id);
    return index >= 0;
  }

  getTargetById(id) {
    if (id == null) return null;
    for (const agent of this.agents) if (agent.id === id) return agent;
    for (const target of this.externalTargets) if (target.id === id) return target;
    return null;
  }

  /** Every attackable object: AI people plus external targets. */
  getCombatants() {
    return [...this.agents, ...this.externalTargets];
  }

  addSpawner(options) {
    const spawner = new Spawner(this, options);
    this.spawners.push(spawner);
    return spawner;
  }

  /**
   * Emit a noise at a world position. `loudness` 1 is a normal shout or bow
   * shot; people hear it within their hearingRange times loudness.
   */
  emitNoise(position, loudness = 1, source = null) {
    const noise = {
      position: {
        x: position.x,
        y: position.y ?? 0,
        z: position.z
      },
      loudness,
      source: source ?? null,
      sourceId: source?.id ?? null,
      at: this.time
    };
    this.emit('noise', noise);
    for (const agent of [...this.agents]) {
      if (agent.isAlive) agent.senses.hearNoise(agent, noise);
    }
    return noise;
  }

  /** Advance the simulation by `dt` seconds. */
  update(dt) {
    if (!(dt > 0)) return;
    this.time += dt;

    for (const spawner of [...this.spawners]) spawner.update(dt);
    for (const agent of [...this.agents]) {
      if (agent.active) agent.update(dt);
    }
  }

  /** Convenience for renderers or physics layers that keep positions in bounds. */
  clampPosition(position) {
    return this.bounds ? clampToBounds(position, this.bounds) : position;
  }

  /** JSON-friendly state for debugging, saving or tests. */
  getSnapshot() {
    return {
      time: this.time,
      bounds: this.bounds ? { ...this.bounds } : null,
      factions: this.factions.toJSON(),
      agents: this.agents.map((agent) => agent.toSnapshot()),
      externalTargets: this.externalTargets.map((target) => ({
        id: target.id,
        name: target.name ?? target.id,
        faction: target.faction ?? null,
        alive: target.stats.isAlive,
        health: target.stats.health,
        maxHealth: target.stats.maxHealth,
        position: { x: target.position.x, y: target.position.y ?? 0, z: target.position.z }
      }))
    };
  }

  /** Remove every person, target and spawner, and reset the clock. */
  clear() {
    for (const spawner of this.spawners) spawner.stop();
    for (const off of this._externalDeathOff.values()) off();
    this._externalDeathOff.clear();
    this.spawners = [];
    this.agents = [];
    this.externalTargets = [];
    this.time = 0;
    this._idCounter = 0;
  }

  destroy() {
    this.clear();
    this.events.clear();
  }
}
