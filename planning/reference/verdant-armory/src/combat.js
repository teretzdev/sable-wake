import {
  angleBetweenXZ,
  distance,
  normalize,
  sub
} from './math.js';
import { getTargetPosition, isTargetAlive } from './targets.js';

/**
 * Windup-based melee and ranged combat. Combat rolls damage and accuracy with
 * the world RNG, applies damage to any target with Stats, and emits events so
 * renderers can draw arrows, swings and damage numbers.
 */
export class CombatSystem {
  constructor(agent, config) {
    this.agent = agent;
    this.config = config;
    this.cooldownRemaining = 0;
    this.pending = null;
    this.attackCount = 0;
  }

  configure(config) {
    this.config = config;
    const longest = Math.max(
      config.melee?.enabled ? config.melee.cooldown : 0,
      config.ranged?.enabled ? config.ranged.cooldown : 0
    );
    if (this.cooldownRemaining > longest) this.cooldownRemaining = 0;
  }

  reset() {
    this.cooldownRemaining = 0;
    this.pending = null;
  }

  cancel() {
    this.pending = null;
  }

  get isAttacking() {
    return this.pending !== null;
  }

  get hasAnyAttack() {
    return !!(this.config.melee.enabled || this.config.ranged.enabled);
  }

  get maxRange() {
    if (this.config.ranged.enabled) return this.config.ranged.range;
    if (this.config.melee.enabled) return this.config.melee.range;
    return 0;
  }

  get preferredRange() {
    if (this.config.ranged.enabled) {
      const wanted = this.config.preferredRange > 0 ? this.config.preferredRange : this.config.ranged.range * 0.65;
      return Math.min(wanted, this.config.ranged.range * 0.95);
    }
    if (this.config.melee.enabled) return this.config.melee.range * 0.8;
    return 0;
  }

  /** Distances the behavior uses to chase, enter attack and leave attack. */
  getRanges() {
    if (this.config.ranged.enabled) {
      const ranged = this.config.ranged;
      const enter = Math.min(this.preferredRange + this.config.attackTolerance, ranged.range * 0.98);
      return { enter, leave: ranged.range * 0.98, desired: this.preferredRange };
    }
    if (this.config.melee.enabled) {
      const melee = this.config.melee;
      return {
        enter: melee.range * 0.95,
        leave: melee.range * 0.98,
        desired: melee.range * 0.8
      };
    }
    return { enter: 0, leave: 0, desired: 0 };
  }

  chooseMode(dist) {
    const melee = this.config.melee;
    const ranged = this.config.ranged;
    if (melee.enabled && dist <= melee.range + 0.05) return 'melee';
    if (ranged.enabled && dist <= ranged.range + 0.05) return 'ranged';
    return null;
  }

  update(agent, dt) {
    if (this.cooldownRemaining > 0) {
      this.cooldownRemaining = Math.max(0, this.cooldownRemaining - dt);
    }
    if (!this.pending) return;
    if (agent.world.time >= this.pending.hitAt) {
      const pending = this.pending;
      this.pending = null;
      this._resolve(pending, agent);
    }
  }

  /**
   * Start an attack against `target`, aimed at `targetPos` (its last known
   * position). Returns true when an attack starts.
   */
  tryAttack(target, targetPos = null) {
    const agent = this.agent;
    if (!agent.isAlive || !this.hasAnyAttack || !isTargetAlive(target)) return false;
    if (this.pending || this.cooldownRemaining > 0) return false;

    const aimPos = targetPos ?? getTargetPosition(target);
    const dist = distance(agent.position, aimPos);
    const mode = this.chooseMode(dist);
    if (!mode) return false;

    const toAim = { x: aimPos.x - agent.position.x, y: 0, z: aimPos.z - agent.position.z };
    const forward = agent.forward;
    const facingError = Math.abs(Math.atan2(
      forward.x * toAim.z - forward.z * toAim.x,
      forward.x * toAim.x + forward.z * toAim.z
    ));
    if (facingError > (this.config.facingToleranceDegrees * Math.PI) / 180) return false;

    const profile = mode === 'melee' ? this.config.melee : this.config.ranged;
    const now = agent.world.time;
    this.cooldownRemaining = profile.cooldown;
    this.attackCount++;
    const origin = {
      x: agent.position.x + Math.sin(agent.yaw) * 0.45,
      y: agent.position.y + 0.92,
      z: agent.position.z + Math.cos(agent.yaw) * 0.45
    };
    const targetPoint = { x: aimPos.x, y: aimPos.y + 0.75, z: aimPos.z };
    // `travelTime` delays the hit until a thrown weapon reaches the target.
    // Bows and melee leave it unset (or 0), so their hit lands at the windup end.
    const travelTime = Math.max(0, profile.travelTime ?? 0);
    this.pending = {
      mode,
      target,
      hitAt: now + Math.max(0, profile.windup) + travelTime,
      targetPos: aimPos,
      origin,
      targetPoint,
      profile
    };

    agent.world.emit('attackStarted', {
      agent,
      target,
      mode,
      windup: profile.windup,
      travelTime,
      origin,
      targetPosition: targetPoint,
      direction: normalize(sub(targetPoint, origin))
    });
    return true;
  }

  _resolve(pending, agent) {
    const world = agent.world;
    const { mode, target, profile } = pending;
    const targetPos = getTargetPosition(target);
    const dist = distance(agent.position, targetPos);
    const origin = { ...pending.origin };
    const aimPoint = { x: targetPos.x, y: targetPos.y + 0.75, z: targetPos.z };

    // Ranged shots always make noise; melee swings only make noise on a hit.
    if (mode === 'ranged') {
      world.emitNoise(pending.targetPoint, profile.noiseLoudness ?? 1, agent);
    }

    const fail = (reason) => {
      world.emit('attackMiss', { agent, target, mode, reason, origin, targetPosition: aimPoint });
    };

    if (!isTargetAlive(target)) {
      fail('targetDown');
      return;
    }
    if (dist > profile.range + (mode === 'ranged' ? 0.75 : 0.55)) {
      fail('outOfRange');
      return;
    }
    // Both modes need the target in front of the attacker when the blow lands.
    // Melee has a wider arc; ranged shots need a clear line of sight.
    {
      const forward = agent.forward;
      const toTarget = { x: targetPos.x - agent.position.x, y: 0, z: targetPos.z - agent.position.z };
      if (angleBetweenXZ(forward, toTarget) > (mode === 'ranged' ? 1.25 : 1.5)) {
        fail('notFacing');
        return;
      }
      if (mode === 'ranged' && agent.senses.config.requireLineOfSight && agent.senses.hasLineOfSight(agent, target) === false) {
        fail('blocked');
        return;
      }
    }

    const accuracy = profile.accuracy ?? 1;
    if (accuracy < 1 && world.random() > accuracy) {
      fail('accuracy');
      return;
    }

    // Ranged falloff: weapons like the shotgun lose damage past falloffStart,
    // down to minDamageScale at the end of their range.
    let damageScale = 1;
    // Melee has full damage anywhere in reach.
    const falloffStart = mode === 'ranged' ? (profile.falloffStart ?? 0) : 0;
    if (falloffStart > 0 && dist > falloffStart) {
      const span = Math.max(0.01, profile.range - falloffStart);
      const t = Math.min(1, Math.max(0, (dist - falloffStart) / span));
      const floor = Math.min(1, Math.max(0, profile.minDamageScale ?? 0.4));
      damageScale = 1 + (floor - 1) * t;
    }

    const variance = this.config.damageVariance ?? 0;
    const varianceScale = variance > 0 ? 1 + (world.random() * 2 - 1) * variance : 1;
    const critical = (this.config.critChance ?? 0) > 0 && world.random() < this.config.critChance;
    const amount = profile.damage * varianceScale * damageScale * (critical ? (this.config.critMultiplier ?? 1.5) : 1);

    const actual = target.stats.damage(amount, {
      source: agent,
      critical,
      mode,
      ability: mode === 'melee' ? 'melee' : 'ranged'
    });

    if (mode === 'melee') {
      world.emitNoise(aimPoint, profile.noiseLoudness ?? 0.35, agent);
    }

    world.emit('attackHit', {
      agent,
      target,
      mode,
      amount: actual,
      rawAmount: amount,
      critical,
      damageScale,
      distance: dist,
      origin,
      targetPosition: aimPoint
    });
  }
}
