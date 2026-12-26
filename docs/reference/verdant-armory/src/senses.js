import {
  add,
  angleBetweenXZ,
  distance,
  sub
} from './math.js';
import { getTargetFaction, getTargetPosition, isTargetAlive } from './targets.js';

/**
 * Perception: vision cone, close proximity, hearing, line-of-sight callback,
 * target memory and target preference. Memory keeps the last seen position.
 */
export class Senses {
  constructor(config = {}) {
    this.configure(config);
    this.reset();
  }

  configure(config = {}) {
    const c = this.config ?? {};
    this.config = {
      visionRange: config.visionRange ?? c.visionRange ?? 16,
      visionAngleDegrees: config.visionAngleDegrees ?? c.visionAngleDegrees ?? 120,
      proximityRange: config.proximityRange ?? c.proximityRange ?? 2.5,
      hearingRange: config.hearingRange ?? c.hearingRange ?? 12,
      memorySeconds: config.memorySeconds ?? c.memorySeconds ?? 5,
      scanInterval: config.scanInterval ?? c.scanInterval ?? 0.15,
      requireLineOfSight: config.requireLineOfSight ?? c.requireLineOfSight ?? true,
      targetPreference: config.targetPreference ?? c.targetPreference ?? 'nearest',
      investigateMemory: config.investigateMemory ?? c.investigateMemory ?? 4,
      eyeHeight: config.eyeHeight ?? c.eyeHeight ?? 1.05,
      targetEyeHeight: config.targetEyeHeight ?? c.targetEyeHeight ?? 0.95,
      losCheck: config.losCheck ?? c.losCheck ?? null
    };
  }

  reset() {
    this.records = new Map();
    this.noise = null;
    this._scanTimer = 0;
  }

  update(agent, dt) {
    const now = agent.world.time;
    this._scanTimer -= dt;
    if (this._scanTimer <= 0) {
      this._scanTimer = Math.max(0.02, this.config.scanInterval);
      this.scan(agent, now);
    }

    const cfg = this.config;
    for (const [id, rec] of this.records) {
      const forced = now < rec.forcedUntil;
      const hostile = agent.world.factions.areHostile(agent.faction, getTargetFaction(rec.target));
      const expired = now - rec.lastSeenAt > cfg.memorySeconds;
      if (!isTargetAlive(rec.target) || (!forced && (!hostile || expired))) {
        this.records.delete(id);
      }
    }
    if (this.noise && now - this.noise.at > cfg.investigateMemory) this.noise = null;
  }

  scan(agent, now) {
    const world = agent.world;
    const cfg = this.config;
    const pos = agent.position;
    const forward = agent.forward;
    const forcedActive = agent.target && now < agent.targetForcedUntil ? agent.target : null;
    const halfAngle = (cfg.visionAngleDegrees * Math.PI) / 360;

    for (const candidate of world.getCombatants()) {
      if (candidate === agent || !isTargetAlive(candidate)) continue;
      const cpos = getTargetPosition(candidate);

      if (candidate === forcedActive) {
        // A forced target (usually an attacker) is tracked for a short time,
        // even outside the vision cone.
        this._remember(candidate, cpos, now, 'forced', agent.targetForcedUntil);
        continue;
      }

      if (!world.factions.areHostile(agent.faction, getTargetFaction(candidate))) continue;

      const d = distance(pos, cpos);
      let kind = null;
      if (d <= cfg.proximityRange) {
        kind = 'proximity';
      } else if (d <= cfg.visionRange) {
        const dir = sub(cpos, pos);
        dir.y = 0;
        const angle = angleBetweenXZ(forward, dir);
        if (angle <= halfAngle) kind = 'sight';
      }
      if (!kind) continue;
      if (cfg.requireLineOfSight && !this._hasLineOfSight(agent, candidate, world)) continue;
      this._remember(candidate, cpos, now, kind, 0);
    }
  }

  _remember(target, position, now, kind, forcedUntil = 0) {
    const lastKnownPosition = { x: position.x, y: position.y ?? 0, z: position.z };
    const existing = this.records.get(target.id);
    if (existing) {
      existing.target = target;
      existing.lastSeenAt = now;
      existing.lastKnownPosition = lastKnownPosition;
      existing.kind = kind;
      existing.forcedUntil = Math.max(existing.forcedUntil ?? 0, forcedUntil);
    } else {
      this.records.set(target.id, {
        target,
        lastSeenAt: now,
        lastKnownPosition,
        kind,
        forcedUntil
      });
    }
  }

  /** Directly mark a target as sensed (for example, the person who dealt damage). */
  forceSense(agent, target, now, duration) {
    if (!target) return;
    this._remember(target, getTargetPosition(target), now, 'forced', now + duration);
  }

  /** Called by the world for each noise. Returns true when this agent hears it. */
  hearNoise(agent, noise) {
    const world = agent.world;
    const now = world.time;
    if (noise.source === agent) return false;
    const listening = this.config.hearingRange;
    if (!(listening > 0)) return false;
    const noisePos = { x: noise.position.x, y: noise.position.y ?? 0, z: noise.position.z };
    const radius = listening * Math.max(0, noise.loudness ?? 1);
    if (distance(agent.position, noisePos) > radius) return false;

    this.noise = { position: noisePos, at: now, source: noise.source ?? null };
    if (noise.source && isTargetAlive(noise.source)
      && world.factions.areHostile(agent.faction, getTargetFaction(noise.source))) {
      this._remember(noise.source, noisePos, now, 'hearing', 0);
    }
    world.emit('noiseHeard', { agent, noise: this.noise });
    return true;
  }

  clearNoise() {
    this.noise = null;
  }

  isHostile(agent, target) {
    return agent.world.factions.areHostile(agent.faction, getTargetFaction(target));
  }

  hasLineOfSight(agent, target) {
    return this._hasLineOfSight(agent, target, agent.world);
  }

  _hasLineOfSight(agent, candidate, world) {
    const checker = this.config.losCheck ?? world.losCheck;
    if (!checker) return true;
    const from = add(agent.position, { x: 0, y: this.config.eyeHeight, z: 0 });
    const cpos = getTargetPosition(candidate);
    const to = add(cpos, { x: 0, y: this.config.targetEyeHeight, z: 0 });
    return checker(from, to, agent, candidate, world) !== false;
  }

  remembers(agent, target) {
    if (!target) return false;
    const rec = this.records.get(target.id);
    if (!rec || !isTargetAlive(target)) return false;
    const now = agent.world.time;
    const forced = now < rec.forcedUntil;
    if (forced) return true;
    if (now - rec.lastSeenAt > this.config.memorySeconds) return false;
    return this.isHostile(agent, target);
  }

  lastKnownPosition(target) {
    if (!target) return null;
    const rec = this.records.get(target.id);
    return rec ? rec.lastKnownPosition : getTargetPosition(target);
  }

  recordKind(targetId) {
    return this.records.get(targetId)?.kind ?? null;
  }

  bestTarget(agent, excludeId = null) {
    const now = agent.world.time;
    let best = null;
    let bestScore = Infinity;
    for (const rec of this.records.values()) {
      if (!isTargetAlive(rec.target)) continue;
      const forced = now < rec.forcedUntil;
      if (!forced) {
        if (now - rec.lastSeenAt > this.config.memorySeconds) continue;
        if (!this.isHostile(agent, rec.target)) continue;
        if (excludeId != null && rec.target.id === excludeId) continue;
      }
      const score = this._score(agent, rec);
      if (score < bestScore) {
        bestScore = score;
        best = rec.target;
      }
    }
    return best;
  }

  scoreTarget(agent, target) {
    const rec = target ? this.records.get(target.id) : null;
    return rec ? this._score(agent, rec) : Infinity;
  }

  _score(agent, rec) {
    const dist = distance(agent.position, rec.lastKnownPosition);
    const ratio = rec.target.stats?.healthRatio ?? 1;
    switch (this.config.targetPreference) {
      case 'weakest':
        return ratio * 100 + dist * 0.05;
      case 'strongest':
        return (1 - ratio) * 100 + dist * 0.05;
      case 'farthest':
        return -dist;
      case 'nearest':
      default:
        return dist;
    }
  }

  /** Debug/helper: the people this agent can currently see or remember. */
  knownTargetIds() {
    return [...this.records.keys()];
  }
}
