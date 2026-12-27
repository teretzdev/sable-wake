import {
  clampToBounds,
  distance,
  rotateTowardsYaw,
  vec3
} from './math.js';

/**
 * Engine-agnostic ground motor. It moves a position toward a destination,
 * turns smoothly, and optionally stays inside a rectangular X/Z arena.
 *
 * Replace it with a custom motor (for example a navmesh or physics adapter)
 * that implements the same surface: position, yaw, arrived, moving,
 * setDestination, stop, teleport, facePoint, update and configure.
 */
export class SimpleMotor {
  constructor(options = {}) {
    const p = options.position ?? vec3();
    this.position = vec3(p.x, p.y ?? 0, p.z);
    this.yaw = options.yaw ?? 0;
    this.walkSpeed = options.walkSpeed ?? 2.2;
    this.runSpeed = options.runSpeed ?? 4.8;
    this.turnSpeed = options.turnSpeed ?? 8;
    this.radius = options.radius ?? 0.45;
    this.bounds = options.bounds ?? null;
    this.faceMovement = true;
    this.velocity = vec3();
    this.destination = null;
    this.speedMode = 'walk';
    this.arriveDistance = 0.2;
    this.arrived = true;
    this.moving = false;
  }

  configure({ walkSpeed, runSpeed, turnSpeed, radius, bounds } = {}) {
    if (walkSpeed != null) this.walkSpeed = walkSpeed;
    if (runSpeed != null) this.runSpeed = runSpeed;
    if (turnSpeed != null) this.turnSpeed = turnSpeed;
    if (radius != null) this.radius = radius;
    if (bounds !== undefined) this.bounds = bounds;
  }

  setDestination(point, { speed = 'walk', arriveDistance = 0.2 } = {}) {
    const target = { x: point.x, y: point.y ?? 0, z: point.z };
    const bounded = this.bounds ? clampToBounds(target, this.bounds) : target;
    const same = this.destination
      && distance(this.destination, bounded) < 0.06
      && this.speedMode === speed
      && Math.abs(this.arriveDistance - arriveDistance) < 1e-3;

    if (same && !this.arrived) return;

    this.destination = bounded;
    this.speedMode = speed === 'run' ? 'run' : 'walk';
    this.arriveDistance = Math.max(0, arriveDistance);
    this.arrived = false;
  }

  stop() {
    this.destination = null;
    this.arrived = true;
    this.moving = false;
    this.velocity.x = 0;
    this.velocity.y = 0;
    this.velocity.z = 0;
  }

  teleport(position, yaw = this.yaw) {
    const p = this.bounds ? clampToBounds(position, this.bounds) : position;
    this.position.x = p.x;
    this.position.y = p.y ?? 0;
    this.position.z = p.z;
    this.yaw = yaw;
    this.stop();
  }

  facePoint(point, dt, multiplier = 1) {
    const dx = point.x - this.position.x;
    const dz = point.z - this.position.z;
    if (Math.hypot(dx, dz) < 1e-4) return;
    this.yaw = rotateTowardsYaw(this.yaw, Math.atan2(dx, dz), this.turnSpeed * multiplier * dt);
  }

  faceYaw(targetYaw, dt, multiplier = 1) {
    this.yaw = rotateTowardsYaw(this.yaw, targetYaw, this.turnSpeed * multiplier * dt);
  }

  update(dt, speedMultiplier = 1) {
    if (!this.destination) {
      this.arrived = true;
      this.moving = false;
      this.velocity.x = 0;
      this.velocity.y = 0;
      this.velocity.z = 0;
      return;
    }

    const dest = this.destination;
    let toX = dest.x - this.position.x;
    let toY = (dest.y ?? 0) - this.position.y;
    let toZ = dest.z - this.position.z;
    let dist = Math.hypot(toX, toY, toZ);

    if (dist <= this.arriveDistance + 1e-5) {
      this.arrived = true;
      this.destination = null;
      this.moving = false;
      this.velocity.x = 0;
      this.velocity.y = 0;
      this.velocity.z = 0;
      return;
    }

    const baseSpeed = this.speedMode === 'run' ? this.runSpeed : this.walkSpeed;
    const speed = Math.max(0, baseSpeed * speedMultiplier);
    if (speed <= 0 || dt <= 0) {
      this.moving = false;
      this.velocity.x = 0;
      this.velocity.y = 0;
      this.velocity.z = 0;
      return;
    }

    const inv = 1 / dist;
    const dirX = toX * inv;
    const dirY = toY * inv;
    const dirZ = toZ * inv;
    const step = Math.min(speed * dt, dist - this.arriveDistance);

    this.position.x += dirX * step;
    this.position.y += dirY * step;
    this.position.z += dirZ * step;

    if (this.bounds) {
      const clamped = clampToBounds(this.position, this.bounds);
      this.position.x = clamped.x;
      this.position.z = clamped.z;
    }

    const invDt = dt > 0 ? 1 / dt : 0;
    this.velocity.x = dirX * step * invDt;
    this.velocity.y = dirY * step * invDt;
    this.velocity.z = dirZ * step * invDt;
    this.moving = step > 1e-7;

    if (this.faceMovement && Math.hypot(dirX, dirZ) > 1e-4) {
      this.yaw = rotateTowardsYaw(this.yaw, Math.atan2(dirX, dirZ), this.turnSpeed * dt);
    }

    dist = distance(dest, this.position);
    if (dist <= this.arriveDistance + 1e-4) {
      this.arrived = true;
      this.destination = null;
      this.moving = false;
      this.velocity.x = 0;
      this.velocity.y = 0;
      this.velocity.z = 0;
    }
  }
}
