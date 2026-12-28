// Shareable, plain-object AI profiles. A profile bundles stats, senses,
// movement, combat and behavior so one definition can drive many people.

import { weaponCombat } from './weapons.js';

/** Fresh combat block from the default rules plus one weapon's numbers. */
function combatForWeapon(weaponName) {
  const rules = weaponCombat(weaponName);
  const combat = deepClone(DEFAULT_PROFILE.combat);
  combat.melee = deepMerge(combat.melee, rules.melee);
  combat.ranged = deepMerge(combat.ranged, rules.ranged);
  if (rules.preferredRange !== undefined) combat.preferredRange = rules.preferredRange;
  if (rules.attackTolerance !== undefined) combat.attackTolerance = rules.attackTolerance;
  if (rules.critChance !== undefined) combat.critChance = rules.critChance;
  if (rules.critMultiplier !== undefined) combat.critMultiplier = rules.critMultiplier;
  combat.weapon = weaponName;
  return combat;
}

function weaponNameOf(overrides) {
  return typeof overrides?.combat?.weapon === 'string' ? overrides.combat.weapon : null;
}

function isPlainObject(value) {
  return value !== null && typeof value === 'object' && !Array.isArray(value);
}

export function deepClone(value) {
  if (Array.isArray(value)) return value.map(deepClone);
  if (isPlainObject(value)) {
    const out = {};
    for (const [key, val] of Object.entries(value)) out[key] = deepClone(val);
    return out;
  }
  return value;
}

export function deepMerge(base, overrides) {
  if (overrides === undefined) return deepClone(base);
  if (!isPlainObject(base) || !isPlainObject(overrides)) return deepClone(overrides);
  const out = deepClone(base);
  for (const [key, value] of Object.entries(overrides)) {
    if (value === undefined) continue;
    out[key] = isPlainObject(value) && isPlainObject(out[key])
      ? deepMerge(out[key], value)
      : deepClone(value);
  }
  return out;
}

export function normalizePatrolRoute(route) {
  if (!route) return null;
  const isArray = Array.isArray(route);
  const points = isArray ? route : route.points;
  if (!Array.isArray(points) || points.length === 0) return null;
  const rawMode = isArray ? 'loop' : route.mode ?? 'loop';
  const mode = ['loop', 'pingpong', 'once'].includes(rawMode) ? rawMode : 'loop';
  return {
    mode,
    points: points.map((point) => ({
      x: Number(point.x) || 0,
      y: Number(point.y) || 0,
      z: Number(point.z) || 0
    }))
  };
}

export const BEHAVIOR_PRESETS = Object.freeze({
  aggressive: Object.freeze({
    canAttack: true,
    retaliate: true,
    chase: true,
    leashRadius: 0,
    flee: false,
    followLeader: false,
    investigateNoises: true,
    returnHome: true
  }),
  cautious: Object.freeze({
    canAttack: true,
    retaliate: true,
    chase: true,
    leashRadius: 9,
    flee: true,
    fleeHealthPercent: 0.25,
    fleeExitPercent: 0.55,
    fleeDistance: 8,
    followLeader: false,
    investigateNoises: true,
    returnHome: true
  }),
  defensive: Object.freeze({
    canAttack: true,
    retaliate: true,
    chase: true,
    leashRadius: 6.5,
    flee: false,
    followLeader: false,
    investigateNoises: true,
    returnHome: true
  }),
  companion: Object.freeze({
    canAttack: true,
    retaliate: true,
    chase: true,
    leashRadius: 12,
    flee: false,
    followLeader: true,
    followDistance: 2.6,
    investigateNoises: true,
    returnHome: true
  }),
  passive: Object.freeze({
    canAttack: false,
    retaliate: false,
    chase: false,
    leashRadius: 0,
    flee: true,
    fleeHealthPercent: 0.3,
    fleeExitPercent: 0.65,
    fleeDistance: 7,
    followLeader: false,
    investigateNoises: false,
    returnHome: true
  }),
  custom: Object.freeze({})
});

export const DEFAULT_PROFILE = deepFreeze({
  name: 'Village Folk',
  faction: 'village',
  stats: {
    maxHealth: 100,
    armor: 0,
    regenPerSecond: 0,
    regenDelay: 5
  },
  senses: {
    visionRange: 16,
    visionAngleDegrees: 120,
    proximityRange: 2.5,
    hearingRange: 12,
    memorySeconds: 5,
    scanInterval: 0.15,
    requireLineOfSight: true,
    targetPreference: 'nearest',
    investigateMemory: 4,
    eyeHeight: 1.05,
    targetEyeHeight: 0.95
  },
  movement: {
    walkSpeed: 2.0,
    runSpeed: 4.4,
    turnSpeed: 9,
    radius: 0.32
  },
  combat: {
    melee: {
      enabled: true,
      damage: 11,
      range: 1.9,
      cooldown: 1.1,
      windup: 0.26,
      accuracy: 1,
      noiseLoudness: 0.35
    },
    ranged: {
      enabled: false,
      damage: 9,
      range: 15,
      cooldown: 1.0,
      windup: 0.25,
      accuracy: 0.8,
      noiseLoudness: 1.1
    },
    preferredRange: 0,
    attackTolerance: 0.7,
    facingToleranceDegrees: 80,
    strafeWhileAttacking: false,
    strafeRadius: 9,
    strafeInterval: 2.4,
    critChance: 0.05,
    critMultiplier: 1.5,
    damageVariance: 0.12
  },
  behavior: {
    type: 'aggressive',
    canAttack: true,
    retaliate: true,
    chase: true,
    leashRadius: 0,
    flee: false,
    fleeHealthPercent: 0.25,
    fleeExitPercent: 0.55,
    fleeDistance: 8,
    followLeader: false,
    followDistance: 2.6,
    patrolRoute: null,
    patrolWait: 1.5,
    patrolMode: 'loop',
    returnHome: true,
    investigateNoises: true,
    investigateDuration: 2.2,
    investigateMemory: 4,
    forceTargetDuration: 8
  }
});

export function deepFreeze(value) {
  if (value && typeof value === 'object' && !Object.isFrozen(value)) {
    Object.freeze(value);
    for (const child of Object.values(value)) deepFreeze(child);
  }
  return value;
}

/**
 * Build a full, independent profile. `behavior.type` selects a preset, and
 * any fields in `overrides` win. Base defaults and presets are never mutated.
 */
export function createProfile(overrides = {}) {
  if (!isPlainObject(overrides)) throw new TypeError('Profile overrides must be an object');
  const behaviorOverrides = overrides.behavior ?? {};
  const type = behaviorOverrides.type ?? DEFAULT_PROFILE.behavior.type;
  if (!Object.prototype.hasOwnProperty.call(BEHAVIOR_PRESETS, type)) {
    throw new Error(`Unknown behavior preset: ${type}`);
  }

  const behavior = deepMerge(
    deepMerge(DEFAULT_PROFILE.behavior, BEHAVIOR_PRESETS[type]),
    behaviorOverrides
  );
  behavior.type = type;

  const weaponName = weaponNameOf(overrides);
  const base = deepClone(DEFAULT_PROFILE);
  let rest = overrides;
  if (weaponName) {
    // A weapon owns the whole combat block. Ignore any combat data supplied
    // beside it, so an old profile's melee or ranged numbers cannot leak in.
    base.combat = combatForWeapon(weaponName);
    const { combat: _combat, ...others } = overrides;
    rest = others;
  }
  const profile = deepMerge(base, rest);
  profile.behavior = behavior;
  profile.behavior.patrolRoute = normalizePatrolRoute(profile.behavior.patrolRoute);

  if (!(profile.stats.maxHealth > 0)) throw new Error('stats.maxHealth must be greater than 0');
  if (!(profile.senses.visionAngleDegrees > 0)) throw new Error('senses.visionAngleDegrees must be greater than 0');
  if (!(profile.senses.scanInterval > 0)) throw new Error('senses.scanInterval must be greater than 0');
  return profile;
}

/** Resolve a preset name or profile object, then apply optional overrides. */
export function resolveProfile(profile, overrides = undefined) {
  if (typeof profile === 'string') {
    return createProfileFromPreset(profile, overrides ?? {});
  }
  const base = createProfile(profile ?? {});
  if (!overrides) return base;
  const weaponName = weaponNameOf(overrides);
  let next = deepMerge(base, overrides);
  if (weaponName) {
    // Re-arm an existing profile: rebuild combat from the new weapon so no
    // numbers from the old weapon stay behind.
    next.combat = combatForWeapon(weaponName);
  } else if (next.combat) {
    // Plain overrides on a built profile: drop the marker so createProfile
    // keeps the profile's current weapon numbers plus these edits.
    delete next.combat.weapon;
  }
  next = createProfile(next);
  return next;
}

export function createProfileFromPreset(name, overrides = {}) {
  const preset = PROFILE_PRESETS[name];
  if (!preset) throw new Error(`Unknown profile preset: ${name}`);
  return createProfile(deepMerge(preset, overrides));
}

const guardPreset = createProfile({
  name: 'Village Guard',
  faction: 'village',
  stats: { maxHealth: 125, armor: 2, regenPerSecond: 5, regenDelay: 4 },
  senses: { visionRange: 18, visionAngleDegrees: 125, proximityRange: 2.6, hearingRange: 13, memorySeconds: 5 },
  movement: { walkSpeed: 1.8, runSpeed: 4.3, turnSpeed: 9 },
  combat: {
    melee: { enabled: true, damage: 11, range: 2.2, cooldown: 1.0, windup: 0.27, accuracy: 1, noiseLoudness: 0.4 },
    ranged: { enabled: false },
    preferredRange: 0,
    facingToleranceDegrees: 85,
    critChance: 0.1,
    critMultiplier: 1.6,
    damageVariance: 0.12
  },
  behavior: {
    type: 'cautious',
    leashRadius: 9.5,
    fleeHealthPercent: 0.22,
    fleeExitPercent: 0.58,
    fleeDistance: 7.5,
    patrolWait: 2.2
  }
});

const archerPreset = createProfile({
  name: 'Village Archer',
  faction: 'village',
  stats: { maxHealth: 95, armor: 0, regenPerSecond: 4, regenDelay: 4.5 },
  senses: { visionRange: 19, visionAngleDegrees: 125, proximityRange: 2.4, hearingRange: 12.5, memorySeconds: 5 },
  movement: { walkSpeed: 1.8, runSpeed: 4.1, turnSpeed: 9 },
  combat: {
    melee: { enabled: false },
    ranged: { enabled: true, damage: 10, range: 15, cooldown: 1.15, windup: 0.3, accuracy: 0.82, noiseLoudness: 1.05 },
    preferredRange: 10.5,
    attackTolerance: 0.8,
    facingToleranceDegrees: 75,
    strafeWhileAttacking: false,
    critChance: 0.12,
    critMultiplier: 1.6,
    damageVariance: 0.12
  },
  behavior: {
    type: 'defensive',
    leashRadius: 7.5,
    patrolWait: 2.8
  }
});

const raiderPreset = createProfile({
  name: 'Raider',
  faction: 'raiders',
  stats: { maxHealth: 95, armor: 1, regenPerSecond: 0, regenDelay: 5 },
  senses: { visionRange: 18, visionAngleDegrees: 115, proximityRange: 3, hearingRange: 13, memorySeconds: 6 },
  movement: { walkSpeed: 2.2, runSpeed: 4.9, turnSpeed: 9.5 },
  combat: {
    melee: { enabled: true, damage: 12, range: 1.95, cooldown: 1.05, windup: 0.26, accuracy: 1, noiseLoudness: 0.4 },
    ranged: { enabled: false },
    facingToleranceDegrees: 85,
    critChance: 0.12,
    critMultiplier: 1.6,
    damageVariance: 0.14
  },
  behavior: {
    type: 'aggressive',
    leashRadius: 0,
    patrolWait: 1.0,
    investigateNoises: true
  }
});

const rangerPreset = createProfile({
  name: 'Raider Ranger',
  faction: 'raiders',
  stats: { maxHealth: 75, armor: 0, regenPerSecond: 0, regenDelay: 5 },
  senses: { visionRange: 20, visionAngleDegrees: 120, proximityRange: 2.6, hearingRange: 13, memorySeconds: 6 },
  movement: { walkSpeed: 1.9, runSpeed: 4.4, turnSpeed: 9 },
  combat: {
    melee: { enabled: false },
    ranged: { enabled: true, damage: 9, range: 17, cooldown: 1.3, windup: 0.32, accuracy: 0.84, noiseLoudness: 0.95 },
    preferredRange: 12,
    attackTolerance: 1.0,
    facingToleranceDegrees: 75,
    strafeWhileAttacking: true,
    strafeRadius: 12,
    strafeInterval: 2.8,
    critChance: 0.1,
    critMultiplier: 1.5,
    damageVariance: 0.14
  },
  behavior: {
    type: 'cautious',
    leashRadius: 11,
    fleeHealthPercent: 0.25,
    fleeExitPercent: 0.55,
    fleeDistance: 8,
    patrolWait: 1.2
  }
});

const villagerPreset = createProfile({
  name: 'Villager',
  faction: 'village',
  stats: { maxHealth: 65, armor: 0, regenPerSecond: 9, regenDelay: 2.5 },
  senses: { visionRange: 9, visionAngleDegrees: 150, proximityRange: 2.5, hearingRange: 9, memorySeconds: 3 },
  movement: { walkSpeed: 1.3, runSpeed: 4.2, turnSpeed: 7.5 },
  combat: {
    melee: { enabled: false },
    ranged: { enabled: false }
  },
  behavior: {
    type: 'passive',
    fleeHealthPercent: 0.3,
    fleeExitPercent: 0.68,
    fleeDistance: 7,
    patrolWait: 2.6
  }
});

const companionPreset = createProfile({
  name: 'Wayfinder Companion',
  faction: 'village',
  stats: { maxHealth: 125, armor: 1, regenPerSecond: 4, regenDelay: 4 },
  senses: { visionRange: 17, visionAngleDegrees: 130, proximityRange: 2.8, hearingRange: 12, memorySeconds: 5 },
  movement: { walkSpeed: 2.3, runSpeed: 5.2, turnSpeed: 10.5 },
  combat: {
    melee: { enabled: false },
    ranged: { enabled: true, damage: 8, range: 13.5, cooldown: 0.72, windup: 0.2, accuracy: 0.86, noiseLoudness: 0.9 },
    preferredRange: 8.2,
    attackTolerance: 0.8,
    facingToleranceDegrees: 75,
    strafeWhileAttacking: true,
    strafeRadius: 8.2,
    strafeInterval: 2.0,
    critChance: 0.08,
    critMultiplier: 1.5,
    damageVariance: 0.12
  },
  behavior: {
    type: 'companion',
    followDistance: 2.4,
    leashRadius: 12,
    patrolWait: 2.0,
    investigateNoises: true,
    returnHome: false
  }
});

const travelerPreset = createProfile({
  name: 'Traveler',
  faction: 'village',
  stats: { maxHealth: 110, armor: 1, regenPerSecond: 3, regenDelay: 4 },
  senses: { visionRange: 17, visionAngleDegrees: 120, proximityRange: 2.5, hearingRange: 12, memorySeconds: 5 },
  movement: { walkSpeed: 2.0, runSpeed: 4.5, turnSpeed: 9 },
  combat: {
    melee: { enabled: true, damage: 10, range: 1.9, cooldown: 0.95, windup: 0.24, accuracy: 1, noiseLoudness: 0.35 },
    ranged: { enabled: false },
    critChance: 0.1,
    critMultiplier: 1.5
  },
  behavior: {
    type: 'aggressive',
    leashRadius: 12
  }
});

export const PROFILE_PRESETS = deepFreeze({
  guard: guardPreset,
  archer: archerPreset,
  raider: raiderPreset,
  ranger: rangerPreset,
  villager: villagerPreset,
  companion: companionPreset,
  traveler: travelerPreset
});

export const PRESET_NAMES = Object.freeze(Object.keys(PROFILE_PRESETS));
