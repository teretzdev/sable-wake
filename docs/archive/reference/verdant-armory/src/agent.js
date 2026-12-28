import { BehaviorController } from './behavior.js';
import { CombatSystem } from './combat.js';
import { SimpleMotor } from './motor.js';
import { Senses } from './senses.js';
import { Stats } from './stats.js';
import {
  clamp,
  cloneVec,
  distance,
  normalize,
  vec3,
  yawToForward
} from './math.js';
import { getTargetPosition, isTargetAlive } from './targets.js';

/**
 * One AI person. It owns the optional components (stats, senses, motor, combat
 * and behavior) and coordinates them each tick. Rendering is fully external:
 * listen to world events and read position, yaw and state.
 */
export class Agent {
  constructor(world, profile, options = {}) {
    this.world = world;
    this.profile = profile;
    this.id = options.id ?? world.nextAgentId(options.idPrefix ?? 'folk');
    this.name = options.name ?? profile.name;
    this.faction = options.faction ?? profile.faction ?? null;
    this.active = true;

    const start = options.position ?? vec3(0, 0, 0);
    const yaw = options.yaw ?? 0;
    this.motor = options.motor ?? new SimpleMotor({
      position: { x: start.x, y: start.y ?? 0, z: start.z },
      yaw,
      ...profile.movement,
      bounds: world.bounds
    });
    if (options.motor) {
      this.motor.configure?.({ ...profile.movement, bounds: world.bounds });
    }

    this.stats = new Stats(profile.stats);
    this.senses = new Senses(profile.senses);
    this.combat = new CombatSystem(this, profile.combat);
    this.behavior = new BehaviorController(this);

    this.home = cloneVec(this.motor.position);
    this.homeYaw = this.motor.yaw;
    this.leader = options.leader ?? null;

    this.target = null;
    this.targetForcedUntil = 0;
    // Auto battle on: the person picks targets and fights on their own.
    // Off: they hold their post and only fight when given orderAttack().
    this.autoBattle = options.autoBattle ?? true;
    this._orderTarget = null;
    this.lastAttacker = null;
    this.lastDamagedAt = -Infinity;
    this._ignoredTargetId = null;
    this._ignoreUntil = 0;

    this._stunUntil = 0;
    this._slowUntil = 0;
    this._slowFactor = 1;

    this.stats.on('damaged', (event) => this._onDamaged(event));
    this.stats.on('healed', (event) => this.world.emit('healed', { agent: this, ...event }));
    this.stats.on('died', (event) => this._onDied(event));
    this.stats.on('revived', (event) => this._onRevived(event));
  }

  // ---------------------------------------------------------------- getters

  get position() {
    return this.motor.position;
  }

  get yaw() {
    return this.motor.yaw;
  }

  get forward() {
    return yawToForward(this.motor.yaw);
  }

  get eyePosition() {
    const eye = this.senses.config.eyeHeight;
    return { x: this.position.x, y: this.position.y + eye, z: this.position.z };
  }

  get state() {
    return this.behavior.state;
  }

  get isAlive() {
    return this.stats.isAlive;
  }

  get isStunned() {
    return this.world.time < this._stunUntil;
  }

  get isSlowed() {
    return this.world.time < this._slowUntil;
  }

  get speedMultiplier() {
    return this.isSlowed ? this._slowFactor : 1;
  }

  get isTargetForced() {
    return !!this.target && this.world.time < this.targetForcedUntil;
  }

  // -------------------------------------------------------------- targeting

  /**
   * Set the current target. Hostile targets are accepted normally. `force: true`
   * is used when this person was attacked, so the attacker is tracked even
   * outside the vision cone for a short time.
   */
  setTarget(target, { force = false } = {}) {
    if (!target || target === this || !isTargetAlive(target)) return false;
    const now = this.world.time;
    const b = this.profile.behavior;
    const duration = Math.max(0.1, b.forceTargetDuration ?? 8);

    if (this.target === target) {
      if (force) {
        this.targetForcedUntil = now + duration;
        this.senses.forceSense(this, target, now, duration);
      }
      return false;
    }

    if (!force) {
      if (!this.world.factions.areHostile(this.faction, target.faction ?? null)) return false;
      if (this._ignoredTargetId === target.id && now < this._ignoreUntil) return false;
    } else {
      this._ignoredTargetId = null;
      this._ignoreUntil = 0;
    }

    const previous = this.target;
    this.target = target;
    this.targetForcedUntil = force ? now + duration : 0;
    if (force) this.senses.forceSense(this, target, now, duration);
    this.behavior._strafeDest = null;
    this.world.emit('targetAcquired', { agent: this, target, previous, forced: force, time: now });
    return true;
  }

  clearTarget(reason = 'cleared') {
    if (!this.target) return;
    const previous = this.target;
    this.target = null;
    this.targetForcedUntil = 0;
    this.behavior._strafeDest = null;
    this.world.emit('targetLost', { agent: this, target: previous, reason, time: this.world.time });
  }

  setLeader(leader) {
    this.leader = leader ?? null;
    return this;
  }

  /** Stop choosing `target` as a normal target for a while (forced hits still work). */
  suppressTarget(target, seconds = 6) {
    if (!target || !(seconds > 0)) return;
    this._ignoredTargetId = target.id;
    this._ignoreUntil = this.world.time + seconds;
  }

  /**
   * Switch automatic fighting on or off for this person.
   * Off: they stop hunting, cancel any order, and hold their post.
   * On: they go back to choosing targets on their own.
   */
  setAutoBattle(on) {
    on = !!on;
    if (this.autoBattle === on) return false;
    this.autoBattle = on;
    if (!on) {
      this._orderTarget = null;
      if (this.target) this.clearTarget('holding');
      this.combat.cancel();
      this.motor.stop();
    }
    this.world.emit('autoBattleChanged', { agent: this, auto: on, time: this.world.time });
    return true;
  }

  /**
   * Direct order: fight this target until it is down or gone, then go back to
   * holding post. Works even while auto battle is off.
   */
  orderAttack(target) {
    if (!target || target === this) return false;
    const b = this.profile.behavior;
    if (!b.canAttack || !this.combat.hasAnyAttack) return false;
    if (!isTargetAlive(target) || !this.world.factions.areHostile(this.faction, target.faction ?? null)) return false;
    this._orderTarget = target;
    this.setTarget(target, { force: true });
    this.behavior._strafeDest = null;
    return true;
  }

  /** Remove the current direct order (the person holds post again). */
  clearOrder(reason = 'orderCleared') {
    if (!this._orderTarget) return false;
    const target = this._orderTarget;
    this._orderTarget = null;
    if (this.target === target) this.clearTarget(reason);
    return true;
  }

  _updateTarget(now) {
    const b = this.profile.behavior;
    const canFight = b.canAttack && this.combat.hasAnyAttack;

    // A direct order wins over normal target picking while the target lives.
    if (this._orderTarget) {
      const ordered = this._orderTarget;
      if (canFight && isTargetAlive(ordered) && this.world.factions.areHostile(this.faction, ordered.faction ?? null)) {
        if (this.target !== ordered) this.setTarget(ordered, { force: true });
        this.targetForcedUntil = Math.max(this.targetForcedUntil, now + 1);
        return;
      }
      this._orderTarget = null;
      if (this.target === ordered) this.clearTarget('orderDone');
    }

    // Auto battle off: do not pick or keep targets on our own.
    if (!this.autoBattle) {
      if (this.target) this.clearTarget('holding');
      return;
    }

    if (!canFight) {
      // Passive people only keep a forced target while it is needed for fleeing.
      if (!b.flee) {
        if (this.target) this.clearTarget('cannotFight');
      } else if (this.target && now >= this.targetForcedUntil) {
        this.clearTarget('forcedExpired');
      }
      return;
    }

    const current = this.target;
    if (current) {
      const stillValid = isTargetAlive(current) && this.senses.remembers(this, current);
      if (!stillValid) {
        this.clearTarget('lost');
      } else if (now < this.targetForcedUntil) {
        return; // Forced target wins while the timer runs.
      }
    }

    const ignoreId = this._ignoredTargetId && now < this._ignoreUntil ? this._ignoredTargetId : null;
    const best = this.senses.bestTarget(this, ignoreId);
    if (!best) {
      if (this.target) this.clearTarget('lost');
      return;
    }

    if (!this.target) {
      this.setTarget(best);
      return;
    }

    if (best !== this.target) {
      const currentScore = this.senses.scoreTarget(this, this.target);
      const bestScore = this.senses.scoreTarget(this, best);
      if (bestScore < currentScore * 0.65) this.setTarget(best);
    }
  }

  // ---------------------------------------------------------------- combat

  /** Apply a hit from any source and pass it on to listeners. */
  applyDamage(amount, info = {}) {
    return this.stats.damage(amount, info);
  }

  heal(amount, source = null) {
    return this.stats.heal(amount, source);
  }

  kill(source = null) {
    this.stats.kill(source ?? null);
  }

  _onDamaged(event) {
    const now = this.world.time;
    this.lastDamagedAt = now;
    const source = event.source;
    const b = this.profile.behavior;

    if (source && source !== this && isTargetAlive(source) && source.id != null) {
      this.lastAttacker = source;
      // People holding their post do not hit back unless they were ordered to.
      if ((b.canAttack || b.flee) && this.isAlive && this.autoBattle && !this._orderTarget) {
        this.setTarget(source, { force: true });
      }
    }

    this.world.emit('damaged', {
      agent: this,
      ...event,
      source: source ?? null
    });
  }

  _onDied(event) {
    this.behavior.handleDeath(this);
    this.target = null;
    this._orderTarget = null;
    this.targetForcedUntil = 0;
    this.senses.clearNoise();
    this.world.emit('died', { agent: this, ...event, source: event.source ?? null });
  }

  _onRevived(event) {
    this._stunUntil = 0;
    this._slowUntil = 0;
    this._slowFactor = 1;
    this.lastAttacker = null;
    this.lastDamagedAt = -Infinity;
    this.target = null;
    this._orderTarget = null;
    this.targetForcedUntil = 0;
    this._ignoredTargetId = null;
    this._ignoreUntil = 0;
    this.combat.reset();
    this.senses.reset();
    this.behavior.reset();
    this.world.emit('revived', { agent: this, health: event.health ?? this.stats.health });
    this.world.emit('stateChanged', {
      agent: this,
      previous: 'dead',
      state: this.behavior.state,
      reason: 'revived',
      time: this.world.time
    });
  }

  // ---------------------------------------------------------- status effects

  stun(seconds = 1) {
    if (!this.isAlive || !(seconds > 0)) return false;
    const until = this.world.time + seconds;
    if (until > this._stunUntil) this._stunUntil = until;
    this.combat.cancel();
    this.motor.stop();
    this.world.emit('stunned', { agent: this, duration: seconds, until: this._stunUntil });
    return true;
  }

  slow(factor = 0.5, seconds = 3) {
    if (!this.isAlive || !(seconds > 0)) return false;
    const until = this.world.time + seconds;
    this._slowFactor = clamp(factor, 0.05, 1);
    this._slowUntil = Math.max(this._slowUntil, until);
    this.world.emit('slowed', { agent: this, factor: this._slowFactor, duration: seconds, until: this._slowUntil });
    return true;
  }

  /** Push this person away. `direction` is the direction of the push. */
  knockback(direction, distanceMetres = 1.5) {
    if (!this.isAlive || !(distanceMetres > 0)) return false;
    const flat = normalize({ x: direction.x, y: 0, z: direction.z });
    if (Math.hypot(flat.x, flat.z) < 1e-6) return false;
    const next = {
      x: this.position.x + flat.x * distanceMetres,
      y: this.position.y,
      z: this.position.z + flat.z * distanceMetres
    };
    this.motor.teleport(next, this.motor.yaw);
    this.world.emit('knockback', { agent: this, direction: flat, distance: distanceMetres });
    return true;
  }

  // ----------------------------------------------------------- reset / tick

  /** Move to a position and fully restore this person. Used for spawns and respawns. */
  resetAt(position, yaw = this.motor.yaw) {
    const wasAlive = this.isAlive;
    const previousState = this.state;
    this.motor.teleport(position, yaw);
    this.home = cloneVec(this.motor.position);
    this.homeYaw = yaw;
    this.leader = this.leader ?? null;
    this.lastAttacker = null;
    this.lastDamagedAt = -Infinity;
    this._orderTarget = null;
    this._ignoredTargetId = null;
    this._ignoreUntil = 0;
    this._stunUntil = 0;
    this._slowUntil = 0;
    this._slowFactor = 1;

    if (!wasAlive) {
      this.stats.revive();
      // stats.revived handler resets components and emits stateChanged.
    } else {
      this.target = null;
      this.targetForcedUntil = 0;
      this.combat.reset();
      this.senses.reset();
      this.behavior.reset();
      this.stats.health = this.stats.maxHealth;
      this.stats._timeSinceDamage = Infinity;
      this.stats.events.emit('healthChanged', {
        health: this.stats.health,
        maxHealth: this.stats.maxHealth,
        stats: this.stats
      });
      if (previousState !== 'idle') {
        this.world.emit('stateChanged', {
          agent: this,
          previous: previousState,
          state: 'idle',
          reason: 'reset',
          time: this.world.time
        });
      }
    }
    return this;
  }

  update(dt) {
    this.stats.update(dt);
    if (!this.isAlive) return;

    this.senses.update(this, dt);
    this._updateTarget(this.world.time);
    this.behavior.update(this, dt);
    this.combat.update(this, dt);
    this.motor.update(dt, this.speedMultiplier);
  }

  distanceTo(target) {
    return distance(this.position, getTargetPosition(target));
  }

  toSnapshot() {
    return {
      id: this.id,
      name: this.name,
      faction: this.faction,
      state: this.state,
      alive: this.isAlive,
      health: this.stats.health,
      maxHealth: this.stats.maxHealth,
      position: { x: this.position.x, y: this.position.y, z: this.position.z },
      yaw: this.yaw,
      targetId: this.target?.id ?? null,
      leaderId: this.leader?.id ?? null,
      attackCount: this.combat.attackCount
    };
  }
}
