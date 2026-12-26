import {
  clamp,
  clampToBounds,
  distance,
  distanceXZ,
  normalize,
  yawTo
} from './math.js';
import { getTargetPosition, isTargetAlive } from './targets.js';

/**
 * The behavior state machine. It turns senses, stats and combat into one of:
 * idle, patrol, investigate, chase, attack, flee, follow, stunned, dead.
 *
 * Profiles choose the policy, for example aggressive, cautious, defensive,
 * companion or passive. All motion goes through the motor adapter so a
 * renderer or engine can replace movement without touching this logic.
 */
export class BehaviorController {
  constructor(agent) {
    this.agent = agent;
    this.config = agent.profile.behavior;
    this.state = 'idle';
    this.stateTime = 0;
    this.reset();
  }

  reset() {
    this.state = 'idle';
    this.stateTime = 0;
    this._patrolIndex = 0;
    this._patrolDir = 1;
    this._patrolWait = 0;
    this._patrolMoving = false;
    this._patrolFinished = false;
    this._investigateNoiseAt = -1;
    this._investigateBaseYaw = null;
    this._strafeDest = null;
    this._strafeTimer = 0;
    this._strafeSide = 1;
    this._fleeDest = null;
    this._fleeNextThink = 0;
  }

  setState(agent, next, reason = '') {
    if (this.state === next) return;
    const previous = this.state;
    this.state = next;
    this.stateTime = 0;
    if (next === 'attack') {
      this._strafeDest = null;
      this._strafeTimer = 0;
    }
    if (next !== 'investigate') {
      this._investigateBaseYaw = null;
    }
    if (next !== 'patrol') {
      this._patrolMoving = false;
      this._patrolWait = 0;
    }
    agent.world.emit('stateChanged', { agent, previous, state: next, reason, time: agent.world.time });
  }

  handleDeath(agent) {
    agent.motor.stop();
    agent.combat.cancel();
    this._resetTransient();
    this.setState(agent, 'dead', 'died');
  }

  handleRevive(agent) {
    this.reset();
    this.state = 'idle';
    agent.world.emit('stateChanged', {
      agent,
      previous: 'dead',
      state: 'idle',
      reason: 'revived',
      time: agent.world.time
    });
  }

  _resetTransient() {
    this._strafeDest = null;
    this._strafeTimer = 0;
    this._investigateBaseYaw = null;
    this._fleeDest = null;
    this._fleeNextThink = 0;
  }

  update(agent, dt) {
    const b = this.config;
    const motor = agent.motor;
    this.stateTime += dt;

    if (!agent.isAlive) {
      motor.stop();
      if (this.state !== 'dead') this.setState(agent, 'dead', 'died');
      return;
    }

    if (agent.isStunned) {
      motor.stop();
      agent.combat.cancel();
      this.setState(agent, 'stunned', 'stunned');
      return;
    }

    // 1. Flee overrides everything else while the person is hurt and threatened.
    // People holding their post (auto battle off) do not flee on their own.
    const healthRatio = agent.stats.healthRatio;
    const alreadyFleeing = this.state === 'flee';
    const shouldFlee = agent.autoBattle && b.flee && (alreadyFleeing
      ? healthRatio <= b.fleeExitPercent && this._hasThreat(agent)
      : healthRatio <= b.fleeHealthPercent);
    if (shouldFlee) {
      this._updateFlee(agent, dt);
      return;
    }
    if (alreadyFleeing) {
      this._fleeDest = null;
    }

    // 2. Manage the current target against the perception memory.
    const target = agent.target;
    const ordered = !!target && agent._orderTarget === target;
    const targetValid = !!target
      && isTargetAlive(target)
      && b.canAttack
      && agent.combat.hasAnyAttack
      && (ordered || agent.senses.remembers(agent, target));
    if (target && !targetValid) {
      agent.clearTarget('lost');
    }

    if (targetValid) {
      const targetPos = ordered ? getTargetPosition(target) : (agent.senses.lastKnownPosition(target) ?? getTargetPosition(target));
      const dist = distance(agent.position, targetPos);
      const ranges = agent.combat.getRanges();
      const inAttack = (this.state === 'attack' && dist <= ranges.leave) || dist <= ranges.enter;

      // Leash: do not chase farther from home once the boundary is reached.
      // A direct order ignores the leash.
      if (!ordered && b.leashRadius > 0 && !inAttack) {
        const fromHome = distanceXZ(agent.position, agent.home);
        const targetFromHome = distanceXZ(targetPos, agent.home);
        if (fromHome >= b.leashRadius - 0.05 && targetFromHome > fromHome) {
          agent.suppressTarget(target, 6);
          agent.clearTarget('leash');
        } else {
          this._updateEngage(agent, dt, target, targetPos, dist, ranges, inAttack);
          return;
        }
      } else {
        this._updateEngage(agent, dt, target, targetPos, dist, ranges, inAttack);
        return;
      }
    }

    // Auto battle off and nothing ordered: hold post and wait to be told.
    if (!agent.autoBattle) {
      this._updateHold(agent, dt);
      return;
    }

    // 3. No attackable target: react to hostile noise, follow a leader, go home, patrol, idle.
    const noise = agent.senses.noise;
    if (!noise) this._investigateBaseYaw = null;
    if (b.investigateNoises && noise && this._noiseIsRelevant(agent, noise)) {
      this._updateInvestigate(agent, dt, noise);
      if (this.state === 'investigate') return;
    }

    const leader = agent.leader;
    if (b.followLeader && leader && isTargetAlive(leader)) {
      const leaderPos = getTargetPosition(leader);
      const gap = distanceXZ(agent.position, leaderPos);
      if (gap > b.followDistance + 0.35) {
        this.setState(agent, 'follow', 'leaderAway');
        const fast = gap > b.followDistance * 2.2;
        motor.faceMovement = true;
        motor.setDestination(leaderPos, {
          speed: fast ? 'run' : 'walk',
          arriveDistance: b.followDistance
        });
        return;
      }
    }

    if (b.returnHome && distanceXZ(agent.position, agent.home) > 0.9) {
      const homeGap = distanceXZ(agent.position, agent.home);
      this.setState(agent, 'return', 'goingHome');
      motor.faceMovement = true;
      motor.setDestination(agent.home, { speed: homeGap > 6 ? 'run' : 'walk', arriveDistance: 0.5 });
      return;
    }

    const route = b.patrolRoute;
    if (route && route.points && route.points.length > 0) {
      this._updatePatrol(agent, dt, route);
      return;
    }

    this.setState(agent, 'idle', 'noTarget');
    motor.stop();
    motor.faceMovement = false;
    motor.faceYaw(agent.homeYaw, dt, 0.45);
  }

  // -------------------------------------------------------------------- hold

  /** Stand watch at home. Walk back first if an order took us away. */
  _updateHold(agent, dt) {
    const motor = agent.motor;
    agent.senses.clearNoise();
    const fromHome = distanceXZ(agent.position, agent.home);
    if (fromHome > 0.8) {
      this.setState(agent, 'return', 'returnToPost');
      motor.faceMovement = true;
      motor.setDestination(agent.home, { speed: fromHome > 6 ? 'run' : 'walk', arriveDistance: 0.5 });
      return;
    }
    this.setState(agent, 'hold', 'holdingPost');
    motor.faceMovement = false;
    motor.stop();
    // Watch the nearest known enemy without engaging.
    const foe = agent.senses.bestTarget(agent, null);
    if (foe) {
      motor.facePoint(getTargetPosition(foe), dt, 0.9);
    } else {
      motor.faceYaw(agent.homeYaw, dt, 0.5);
    }
  }

  // ------------------------------------------------------------------ engage

  _updateEngage(agent, dt, target, targetPos, dist, ranges, inAttack) {
    const motor = agent.motor;
    const combat = agent.combat;
    const cfg = combat.config;

    if (inAttack) {
      this.setState(agent, 'attack', 'targetInRange');
      motor.faceMovement = false;
      motor.facePoint(targetPos, dt, 1.15);

      const closeForMelee = cfg.melee.enabled && dist <= cfg.melee.range * 0.95;
      if (cfg.strafeWhileAttacking && cfg.ranged.enabled && !closeForMelee) {
        this._updateStrafe(agent, dt, targetPos);
      } else {
        motor.stop();
        this._strafeDest = null;
      }

      combat.tryAttack(target, targetPos);
      return;
    }

    this.setState(agent, 'chase', 'closing');
    motor.faceMovement = true;
    const arrive = Math.max(0.35, ranges.enter * 0.92);
    motor.setDestination(targetPos, { speed: 'run', arriveDistance: arrive });
  }

  _updateStrafe(agent, dt, targetPos) {
    const motor = agent.motor;
    const cfg = agent.combat.config;
    const b = this.config;
    this._strafeTimer -= dt;

    if (!this._strafeDest || this._strafeTimer <= 0 || motor.arrived) {
      this._strafeSide *= -1;
      const radius = clamp(cfg.strafeRadius > 0 ? cfg.strafeRadius : agent.combat.preferredRange, 2.5, 20);
      const currentAngle = Math.atan2(agent.position.x - targetPos.x, agent.position.z - targetPos.z);
      const swing = 1.0 + agent.world.random() * 0.65;
      const angle = currentAngle + this._strafeSide * swing;
      let point = {
        x: targetPos.x + Math.sin(angle) * radius,
        y: targetPos.y ?? 0,
        z: targetPos.z + Math.cos(angle) * radius
      };
      if (agent.world.bounds) point = clampToBounds(point, agent.world.bounds);
      if (b.leashRadius > 0) {
        const fromHome = distanceXZ(point, agent.home);
        if (fromHome > b.leashRadius) {
          const dir = normalize({ x: point.x - agent.home.x, y: 0, z: point.z - agent.home.z });
          point = {
            x: agent.home.x + dir.x * b.leashRadius,
            y: point.y,
            z: agent.home.z + dir.z * b.leashRadius
          };
        }
      }
      this._strafeDest = point;
      this._strafeTimer = cfg.strafeInterval * (0.7 + agent.world.random() * 0.6);
    }

    motor.setDestination(this._strafeDest, { speed: 'walk', arriveDistance: 0.35 });
  }

  // -------------------------------------------------------------------- flee

  _threatInfo(agent) {
    const now = agent.world.time;
    const target = agent.target;
    if (target && isTargetAlive(target) && agent.senses.remembers(agent, target)) {
      return { position: agent.senses.lastKnownPosition(target) ?? getTargetPosition(target), target };
    }
    const attacker = agent.lastAttacker;
    if (attacker && isTargetAlive(attacker) && now - agent.lastDamagedAt <= 5) {
      return { position: getTargetPosition(attacker), target: attacker };
    }
    return null;
  }

  _hasThreat(agent) {
    return this._threatInfo(agent) !== null;
  }

  _updateFlee(agent, dt) {
    const b = this.config;
    const motor = agent.motor;
    const world = agent.world;
    const now = world.time;
    const threat = this._threatInfo(agent);
    const entering = this.state !== 'flee';
    this.setState(agent, 'flee', 'hurt');

    if (!threat) {
      // Hurt, but nobody is nearby: catch a breath where we are.
      motor.stop();
      motor.faceMovement = true;
      this._fleeDest = null;
      return;
    }

    const threatPos = threat.position;
    if (entering) {
      this._fleeDest = null;
      this._fleeNextThink = 0;
    }

    let needNewSpot = !this._fleeDest;
    if (!needNewSpot && motor.arrived) {
      if (now < this._fleeNextThink) {
        // Just arrived: catch a breath and face the danger.
        motor.stop();
        motor.faceMovement = false;
        motor.facePoint(threatPos, dt, 1.1);
        return;
      }
      // Run again only while the threat is still close. If it is far away,
      // stand here and watch it until health recovers or it approaches.
      if (distanceXZ(agent.position, threatPos) > b.fleeDistance * 1.25) {
        this._fleeDest = null;
        this._fleeNextThink = now + 0.35;
        motor.stop();
        motor.faceMovement = false;
        motor.facePoint(threatPos, dt, 1.1);
        return;
      }
      needNewSpot = true;
    }

    if (needNewSpot) {
      let away = { x: agent.position.x - threatPos.x, y: 0, z: agent.position.z - threatPos.z };
      if (distanceXZ(agent.position, threatPos) < 1e-4) {
        away = { x: Math.sin(now * 1.7), y: 0, z: Math.cos(now * 1.7) };
      }
      away = normalize(away);
      let destination = {
        x: agent.position.x + away.x * b.fleeDistance,
        y: agent.position.y,
        z: agent.position.z + away.z * b.fleeDistance
      };
      if (world.bounds) destination = clampToBounds(destination, world.bounds);
      if (b.leashRadius > 0) {
        // Flee may leave the normal leash, but not by an unlimited amount.
        const limit = b.leashRadius + b.fleeDistance;
        const fromHome = distanceXZ(destination, agent.home);
        if (fromHome > limit) {
          const dir = normalize({ x: destination.x - agent.home.x, y: 0, z: destination.z - agent.home.z });
          destination = {
            x: agent.home.x + dir.x * limit,
            y: destination.y,
            z: agent.home.z + dir.z * limit
          };
        }
      }

      // Pinned against a boundary: cower, face the threat, try again soon.
      if (distanceXZ(destination, agent.position) < 0.75) {
        this._fleeDest = null;
        this._fleeNextThink = now + 0.5;
        motor.stop();
        motor.faceMovement = false;
        motor.facePoint(threatPos, dt, 1.1);
        return;
      }

      this._fleeDest = destination;
      this._fleeNextThink = now + 0.35;
      motor.faceMovement = true;
      motor.setDestination(destination, { speed: 'run', arriveDistance: 0.35 });
      return;
    }

    motor.faceMovement = true;
    motor.setDestination(this._fleeDest, { speed: 'run', arriveDistance: 0.35 });
  }

  // -------------------------------------------------------------- investigate

  _noiseIsRelevant(agent, noise) {
    const now = agent.world.time;
    if (now - noise.at > this.config.investigateMemory) return false;
    if (noise.source === agent) return false;
    if (!noise.source) return true;
    return agent.world.factions.areHostile(agent.faction, noise.source.faction ?? null);
  }

  _updateInvestigate(agent, dt, noise) {
    const motor = agent.motor;
    const gap = distanceXZ(agent.position, noise.position);
    const isNewNoise = this.state !== 'investigate' || this._investigateNoiseAt !== noise.at;

    if (isNewNoise) {
      this._investigateNoiseAt = noise.at;
      this._investigateBaseYaw = null;
    }
    this.setState(agent, 'investigate', 'heardNoise');

    if (gap > 0.8) {
      motor.faceMovement = true;
      motor.setDestination(noise.position, { speed: 'walk', arriveDistance: 0.55 });
      return;
    }

    motor.stop();
    motor.faceMovement = false;
    if (this._investigateBaseYaw == null) this._investigateBaseYaw = agent.yaw;
    const scanYaw = this._investigateBaseYaw + Math.sin(this.stateTime * 1.8) * 0.85;
    motor.faceYaw(scanYaw, dt, 0.9);

    if (this.stateTime >= this.config.investigateDuration) {
      agent.senses.clearNoise();
      this._investigateBaseYaw = null;
    }
  }

  // ------------------------------------------------------------------ patrol

  _nearestWaypoint(agent, route) {
    let best = 0;
    let bestDist = Infinity;
    for (let i = 0; i < route.points.length; i++) {
      const d = distanceXZ(agent.position, route.points[i]);
      if (d < bestDist) {
        bestDist = d;
        best = i;
      }
    }
    return best;
  }

  _updatePatrol(agent, dt, route) {
    const b = this.config;
    const motor = agent.motor;
    const entering = this.state !== 'patrol';

    if (entering) {
      this.setState(agent, 'patrol', 'route');
      this._patrolIndex = this._nearestWaypoint(agent, route);
      this._patrolDir = 1;
      this._patrolWait = 0;
      this._patrolMoving = false;
      this._patrolFinished = false;
    }

    if (this._patrolWait > 0) {
      motor.stop();
      this._patrolWait -= dt;
      return;
    }
    if (this._patrolFinished) {
      motor.stop();
      return;
    }

    motor.faceMovement = true;
    const point = route.points[clamp(this._patrolIndex, 0, route.points.length - 1)];

    if (!this._patrolMoving) {
      if (distanceXZ(agent.position, point) <= 0.65) {
        motor.stop();
        this._patrolWait = Math.max(0, b.patrolWait);
        this._advancePatrol(route);
        return;
      }
      motor.setDestination(point, { speed: 'walk', arriveDistance: 0.4 });
      this._patrolMoving = true;
      return;
    }

    if (motor.arrived) {
      this._patrolMoving = false;
      motor.stop();
      this._patrolWait = Math.max(0, b.patrolWait);
      this._advancePatrol(route);
    }
  }

  _advancePatrol(route) {
    const count = route.points.length;
    const mode = route.mode ?? this.config.patrolMode ?? 'loop';
    if (count <= 1) {
      if (mode === 'once') this._patrolFinished = true;
      return;
    }
    if (mode === 'once') {
      if (this._patrolIndex >= count - 1) this._patrolFinished = true;
      else this._patrolIndex += 1;
      return;
    }
    if (mode === 'pingpong') {
      let next = this._patrolIndex + this._patrolDir;
      if (next >= count || next < 0) {
        this._patrolDir *= -1;
        next = this._patrolIndex + this._patrolDir;
      }
      this._patrolIndex = clamp(next, 0, count - 1);
      return;
    }
    this._patrolIndex = (this._patrolIndex + 1) % count;
  }
}

/** Small helper: yaw that faces from one position to another. */
export function faceYaw(from, to) {
  return yawTo(from, to);
}
