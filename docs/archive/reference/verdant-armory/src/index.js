// Verdant AI — engine-agnostic modular NPC AI toolkit.
// Public API. See src/index.d.ts for TypeScript declarations.

export {
  TAU,
  vec3,
  cloneVec,
  add,
  sub,
  scale,
  length,
  lengthXZ,
  distance,
  distanceXZ,
  normalize,
  clamp,
  clamp01,
  lerp,
  damp,
  lerpAngle,
  dampAngle,
  shortestAngleDelta,
  rotateTowardsYaw,
  yawToForward,
  yawTo,
  angleBetweenXZ,
  clampToBounds,
  clampPointXZ,
  segmentIntersectsRectXZ,
  resolveCircleRectXZ
} from './math.js';

export { EventBus } from './events.js';
export { FactionRegistry } from './factions.js';
export { Stats } from './stats.js';
export { SimpleMotor } from './motor.js';
export { Senses } from './senses.js';
export { CombatSystem } from './combat.js';
export { WEAPONS, weaponCombat } from './weapons.js';
export { BehaviorController } from './behavior.js';
export { Agent } from './agent.js';
export { Spawner, clampSpawnPoint } from './spawner.js';
export { AIWorld, createRng } from './world.js';
export {
  BEHAVIOR_PRESETS,
  DEFAULT_PROFILE,
  PROFILE_PRESETS,
  PRESET_NAMES,
  createProfile,
  createProfileFromPreset,
  resolveProfile,
  normalizePatrolRoute,
  deepClone,
  deepMerge,
  deepFreeze
} from './profiles.js';
export {
  isTargetAlive,
  getTargetPosition,
  getTargetFaction,
  getTargetName,
  getTargetId
} from './targets.js';
