// Small, dependency-free vector and angle helpers.
// Units are metres and radians. The ground plane is X/Z, with Y up.

export const TAU = Math.PI * 2;

export function vec3(x = 0, y = 0, z = 0) {
  return { x, y, z };
}

export function cloneVec(v) {
  return { x: v.x, y: v.y ?? 0, z: v.z };
}

export function add(a, b) {
  return { x: a.x + b.x, y: (a.y ?? 0) + (b.y ?? 0), z: a.z + b.z };
}

export function sub(a, b) {
  return { x: a.x - b.x, y: (a.y ?? 0) - (b.y ?? 0), z: a.z - b.z };
}

export function scale(a, s) {
  return { x: a.x * s, y: (a.y ?? 0) * s, z: a.z * s };
}

export function length(a) {
  return Math.hypot(a.x, a.y ?? 0, a.z);
}

export function lengthXZ(a) {
  return Math.hypot(a.x, a.z);
}

export function distance(a, b) {
  return Math.hypot(a.x - b.x, (a.y ?? 0) - (b.y ?? 0), a.z - b.z);
}

export function distanceXZ(a, b) {
  return Math.hypot(a.x - b.x, a.z - b.z);
}

export function normalize(a) {
  const len = length(a);
  if (len < 1e-9) return { x: 0, y: 0, z: 0 };
  return { x: a.x / len, y: (a.y ?? 0) / len, z: a.z / len };
}

export function clamp(value, min, max) {
  return value < min ? min : value > max ? max : value;
}

export function clamp01(value) {
  return clamp(value, 0, 1);
}

export function lerp(a, b, t) {
  return a + (b - a) * t;
}

export function damp(current, target, lambda, dt) {
  return lerp(current, target, 1 - Math.exp(-lambda * dt));
}

export function lerpAngle(current, target, t) {
  return current + shortestAngleDelta(current, target) * t;
}

export function dampAngle(current, target, lambda, dt) {
  return lerpAngle(current, target, 1 - Math.exp(-lambda * dt));
}

export function shortestAngleDelta(from, to) {
  let d = (to - from) % TAU;
  if (d > Math.PI) d -= TAU;
  if (d < -Math.PI) d += TAU;
  return d;
}

export function rotateTowardsYaw(current, target, maxDelta) {
  const delta = shortestAngleDelta(current, target);
  if (Math.abs(delta) <= maxDelta) return target;
  return current + Math.sign(delta) * maxDelta;
}

/** Forward vector for a yaw. Yaw 0 faces +Z; positive yaw turns toward +X. */
export function yawToForward(yaw) {
  return { x: Math.sin(yaw), y: 0, z: Math.cos(yaw) };
}

/** Yaw that faces from one point to another. */
export function yawTo(from, to) {
  return Math.atan2(to.x - from.x, to.z - from.z);
}

/** Angle between two vectors on the X/Z ground plane, in radians. */
export function angleBetweenXZ(a, b) {
  const la = Math.hypot(a.x, a.z);
  const lb = Math.hypot(b.x, b.z);
  if (la < 1e-9 || lb < 1e-9) return 0;
  const dot = (a.x * b.x + a.z * b.z) / (la * lb);
  return Math.acos(clamp(dot, -1, 1));
}

export function clampToBounds(position, bounds) {
  if (!bounds) return { x: position.x, y: position.y ?? 0, z: position.z };
  return {
    x: clamp(position.x, bounds.minX, bounds.maxX),
    y: position.y ?? 0,
    z: clamp(position.z, bounds.minZ, bounds.maxZ)
  };
}

export function clampPointXZ(position, bounds) {
  return clampToBounds({ x: position.x, y: position.y ?? 0, z: position.z }, bounds);
}

/** Liang-Barsky test: does segment a -> b cross an axis-aligned X/Z rectangle? */
export function segmentIntersectsRectXZ(a, b, rect) {
  const dx = b.x - a.x;
  const dz = b.z - a.z;
  let tMin = 0;
  let tMax = 1;
  const checks = [
    [-dx, a.x - rect.minX],
    [dx, rect.maxX - a.x],
    [-dz, a.z - rect.minZ],
    [dz, rect.maxZ - a.z]
  ];
  for (const [p, q] of checks) {
    if (Math.abs(p) < 1e-9) {
      if (q < 0) return false;
      continue;
    }
    const r = q / p;
    if (p < 0) {
      if (r > tMax) return false;
      if (r > tMin) tMin = r;
    } else {
      if (r < tMin) return false;
      if (r < tMax) tMax = r;
    }
  }
  return tMin <= tMax;
}

/** Push a circle out of an X/Z rectangle. Returns a new position. */
export function resolveCircleRectXZ(position, radius, rect) {
  const nearestX = clamp(position.x, rect.minX, rect.maxX);
  const nearestZ = clamp(position.z, rect.minZ, rect.maxZ);
  let dx = position.x - nearestX;
  let dz = position.z - nearestZ;
  const distSq = dx * dx + dz * dz;
  if (distSq >= radius * radius) return position;

  if (distSq > 1e-12) {
    const dist = Math.sqrt(distSq);
    const push = radius - dist;
    return {
      x: position.x + (dx / dist) * push,
      y: position.y ?? 0,
      z: position.z + (dz / dist) * push
    };
  }

  // Centre is inside the rectangle: exit through the nearest face.
  const left = position.x - rect.minX;
  const right = rect.maxX - position.x;
  const back = position.z - rect.minZ;
  const front = rect.maxZ - position.z;
  const min = Math.min(left, right, back, front);
  if (min === left) return { x: rect.minX - radius, y: position.y ?? 0, z: position.z };
  if (min === right) return { x: rect.maxX + radius, y: position.y ?? 0, z: position.z };
  if (min === back) return { x: position.x, y: position.y ?? 0, z: rect.minZ - radius };
  return { x: position.x, y: position.y ?? 0, z: rect.maxZ + radius };
}
