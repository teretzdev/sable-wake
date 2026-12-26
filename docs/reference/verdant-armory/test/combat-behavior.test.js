import test from 'node:test';
import assert from 'node:assert/strict';
import { createProfile, distanceXZ } from '../src/index.js';
import { makeWorld, makeDummy, step, collect } from './helpers.js';

const FAST_SENSES = {
  visionRange: 20,
  visionAngleDegrees: 130,
  proximityRange: 2.5,
  hearingRange: 10,
  memorySeconds: 5,
  scanInterval: 0.05,
  requireLineOfSight: true
};

function meleeProfile(overrides = {}) {
  return createProfile({
    stats: { maxHealth: 300, armor: 0, regenPerSecond: 0 },
    senses: FAST_SENSES,
    movement: { walkSpeed: 2, runSpeed: 5, turnSpeed: 14 },
    combat: {
      melee: { enabled: true, damage: 15, range: 2.0, cooldown: 0.8, windup: 0.2, accuracy: 1, noiseLoudness: 0 },
      ranged: { enabled: false },
      critChance: 0,
      damageVariance: 0,
      facingToleranceDegrees: 180
    },
    behavior: {
      type: 'aggressive',
      leashRadius: 0,
      returnHome: false,
      investigateNoises: false,
      patrolRoute: null
    },
    ...overrides
  });
}

function rangedProfile(overrides = {}) {
  return createProfile({
    stats: { maxHealth: 300, armor: 0, regenPerSecond: 0 },
    senses: FAST_SENSES,
    movement: { walkSpeed: 2, runSpeed: 5, turnSpeed: 14 },
    combat: {
      melee: { enabled: false },
      ranged: { enabled: true, damage: 9, range: 16, cooldown: 0.7, windup: 0.15, accuracy: 1, noiseLoudness: 1 },
      preferredRange: 10,
      attackTolerance: 1,
      strafeWhileAttacking: false,
      critChance: 0,
      damageVariance: 0,
      facingToleranceDegrees: 180
    },
    behavior: {
      type: 'custom',
      canAttack: true,
      retaliate: true,
      chase: true,
      leashRadius: 0,
      flee: false,
      followLeader: false,
      returnHome: false,
      investigateNoises: false,
      patrolRoute: null
    },
    ...overrides
  });
}

test('aggressive melee person chases and kills a dummy target', () => {
  const world = makeWorld({ seed: 5 });
  const agent = world.spawn(meleeProfile(), { position: { x: 0, z: 0 }, yaw: 0, name: 'Guard' });
  const dummy = makeDummy(world, { id: 'dummy', position: { x: 0, z: 6 }, maxHealth: 60 });
  const events = collect(world, ['stateChanged', 'attackStarted', 'attackHit', 'targetAcquired', 'targetLost', 'died']);

  step(world, 10);

  const states = events.filter((e) => e.type === 'stateChanged' && e.agent === agent).map((e) => e.state);
  assert.ok(states.includes('chase'));
  assert.ok(states.includes('attack'));
  assert.equal(agent.state, 'idle');
  assert.equal(agent.target, null);
  assert.equal(dummy.stats.isAlive, false);
  assert.equal(events.filter((e) => e.type === 'attackHit' && e.agent === agent).length, 4);
  for (const hit of events.filter((e) => e.type === 'attackHit')) {
    assert.equal(hit.mode, 'melee');
    assert.equal(hit.amount, 15);
    assert.equal(hit.critical, false);
  }
  assert.ok(events.some((e) => e.type === 'targetAcquired' && e.target === dummy));
  assert.ok(events.some((e) => e.type === 'targetLost' && e.reason === 'lost'));
  assert.ok(events.some((e) => e.type === 'died' && e.agent === dummy));
});

test('ranged attacks use windup, accuracy, damage and emit noise', () => {
  const world = makeWorld({ seed: 11 });
  const agent = world.spawn(rangedProfile(), { position: { x: 0, z: 0 }, yaw: 0 });
  const dummy = makeDummy(world, { id: 'dummy', position: { x: 0, z: 10.5 }, maxHealth: 100 });
  const events = collect(world, ['attackStarted', 'attackHit', 'attackMiss', 'noise']);

  step(world, 0.1);
  assert.equal(events.filter((e) => e.type === 'attackStarted').length, 1);
  assert.equal(events.filter((e) => e.type === 'attackHit').length, 0, 'the shot lands after its windup');

  step(world, 1.5);
  const starts = events.filter((e) => e.type === 'attackStarted');
  const hits = events.filter((e) => e.type === 'attackHit');
  assert.ok(starts.length >= 2);
  assert.equal(starts[0].mode, 'ranged');
  assert.ok(hits.length >= 2);
  assert.equal(dummy.stats.health, 100 - hits.length * 9);
  assert.ok(events.some((e) => e.type === 'noise' && e.source === agent), 'a ranged shot makes noise');
  assert.ok(events.some((e) => e.type === 'noise' && e.loudness === 1));
});

test('zero accuracy misses but still fires and makes noise', () => {
  const world = makeWorld({ seed: 2 });
  const profile = rangedProfile();
  profile.combat.ranged.accuracy = 0;
  const agent = world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0 });
  const dummy = makeDummy(world, { id: 'dummy', position: { x: 0, z: 10.5 }, maxHealth: 100 });
  const events = collect(world, ['attackStarted', 'attackHit', 'attackMiss', 'noise']);

  step(world, 2.2);
  assert.ok(events.filter((e) => e.type === 'attackStarted').length >= 2);
  assert.equal(events.filter((e) => e.type === 'attackHit').length, 0);
  const misses = events.filter((e) => e.type === 'attackMiss');
  assert.ok(misses.length >= 2);
  assert.ok(misses.every((e) => e.reason === 'accuracy'));
  assert.equal(dummy.stats.health, 100);
  assert.ok(events.some((e) => e.type === 'noise' && e.source === agent));
});

test('line of sight blocks attacks until cover is removed', () => {
  let blocked = true;
  const world = makeWorld({
    seed: 4,
    losCheck: (_from, _to, _agent, target) => !(blocked && target.id === 'hidden')
  });
  world.spawn(rangedProfile(), { position: { x: 0, z: 0 }, yaw: 0 });
  const dummy = makeDummy(world, { id: 'hidden', position: { x: 0, z: 10.5 }, maxHealth: 100 });
  const events = collect(world, ['attackStarted', 'noise']);

  step(world, 1.5);
  assert.equal(events.filter((e) => e.type === 'attackStarted').length, 0);
  assert.equal(dummy.stats.health, 100);

  blocked = false;
  step(world, 2.0);
  assert.ok(events.filter((e) => e.type === 'attackStarted').length >= 1);
  assert.ok(dummy.stats.health < 100);
});

test('fleeing: a hurt non-combatant runs away, then stops once healed', () => {
  const world = makeWorld({ seed: 9 });
  const profile = createProfile({
    stats: { maxHealth: 100, armor: 0, regenPerSecond: 0 },
    senses: { ...FAST_SENSES, visionRange: 20, visionAngleDegrees: 140, proximityRange: 3, requireLineOfSight: false },
    movement: { walkSpeed: 3, runSpeed: 5, turnSpeed: 14 },
    combat: { melee: { enabled: false }, ranged: { enabled: false } },
    behavior: {
      type: 'custom',
      canAttack: false,
      retaliate: false,
      chase: false,
      flee: true,
      fleeHealthPercent: 0.5,
      fleeExitPercent: 0.8,
      fleeDistance: 6,
      leashRadius: 0,
      followLeader: false,
      returnHome: false,
      investigateNoises: false,
      patrolRoute: null
    }
  });
  const person = world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0 });
  const threat = makeDummy(world, { id: 'threat', position: { x: 0, z: 2 }, maxHealth: 500 });

  person.applyDamage(60, { source: threat });
  assert.equal(person.stats.health, 40);
  assert.equal(person.target, threat, 'being hit forces the attacker as a target');

  step(world, 0.3);
  const gapAfterHit = distanceXZ(person.position, threat.position);
  assert.equal(person.state, 'flee');
  assert.ok(gapAfterHit > 3.2, 'runs away from the threat');

  step(world, 1.5);
  const gapLater = distanceXZ(person.position, threat.position);
  assert.ok(gapLater > gapAfterHit + 2, 'keeps distance while hurt');
  assert.equal(person.state, 'flee');

  person.heal(45);
  assert.ok(person.stats.healthRatio > 0.8);
  step(world, 0.4);
  assert.notEqual(person.state, 'flee', 'stops fleeing after healing above the exit threshold');
});

test('passive villagers never attack, even with a weapon and an enemy in range', () => {
  const world = makeWorld({ seed: 3 });
  const profile = createProfile({
    stats: { maxHealth: 65, armor: 0, regenPerSecond: 0 },
    senses: { ...FAST_SENSES, visionRange: 12, visionAngleDegrees: 160, proximityRange: 2.5 },
    movement: { walkSpeed: 2, runSpeed: 4.5, turnSpeed: 9 },
    combat: {
      melee: { enabled: true, damage: 20, range: 3, cooldown: 0.5, windup: 0.1, accuracy: 1, noiseLoudness: 0 },
      ranged: { enabled: false },
      critChance: 0,
      damageVariance: 0
    },
    behavior: {
      type: 'passive',
      fleeHealthPercent: 0.3,
      fleeExitPercent: 0.7,
      fleeDistance: 5,
      returnHome: false,
      patrolRoute: null
    }
  });
  const villager = world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0 });
  const raider = makeDummy(world, { id: 'raider', position: { x: 0, z: 2.5 }, maxHealth: 100 });
  const events = collect(world, ['attackStarted', 'attackHit']);

  step(world, 3.0);
  assert.equal(events.length, 0, 'passive people never start attacks');
  assert.equal(raider.stats.health, 100);
  assert.notEqual(villager.state, 'flee');

  villager.applyDamage(50, { source: raider });
  step(world, 0.6);
  assert.equal(villager.state, 'flee');
  assert.ok(distanceXZ(villager.position, raider.position) > 3);
  assert.equal(events.length, 0);
});

test('leash keeps a defender near home, drops a far target and returns', () => {
  const world = makeWorld({ seed: 21 });
  const profile = rangedProfile();
  profile.senses.visionRange = 30;
  profile.senses.visionAngleDegrees = 180;
  profile.combat.ranged.range = 9;
  profile.combat.preferredRange = 8;
  profile.combat.attackTolerance = 0.6;
  profile.combat.ranged.noiseLoudness = 0;
  profile.behavior.leashRadius = 3;
  profile.behavior.returnHome = true;

  const agent = world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0 });
  const dummy = makeDummy(world, { id: 'far', position: { x: 0, z: 18 }, maxHealth: 100 });
  const events = collect(world, ['targetLost', 'attackStarted']);
  let maxFromHome = 0;

  step(world, 4.5, 1 / 60, () => {
    maxFromHome = Math.max(maxFromHome, distanceXZ(agent.position, agent.home));
  });

  assert.ok(maxFromHome > 2.7, 'chases toward the target');
  assert.ok(maxFromHome <= 3 + 5 / 60 + 1e-6, 'never leaves the leash');
  assert.ok(events.some((e) => e.type === 'targetLost' && e.reason === 'leash'));
  assert.equal(events.filter((e) => e.type === 'attackStarted').length, 0, 'target stayed out of range');
  assert.equal(dummy.stats.health, 100);
  assert.equal(agent.state, 'idle');
  assert.ok(distanceXZ(agent.position, agent.home) < 1.0, 'returns home after dropping the target');
});

test('companion follows the leader and fights hostiles near the leader', () => {
  const world = makeWorld({ seed: 33 });
  const hero = makeDummy(world, { id: 'hero', faction: 'village', position: { x: 0, z: 9 }, maxHealth: 300 });
  const profile = createProfile({
    stats: { maxHealth: 300, armor: 0, regenPerSecond: 0 },
    senses: { ...FAST_SENSES, visionRange: 18, visionAngleDegrees: 160, hearingRange: 10 },
    movement: { walkSpeed: 2.5, runSpeed: 5.5, turnSpeed: 14 },
    combat: {
      melee: { enabled: true, damage: 5, range: 2.0, cooldown: 0.5, windup: 0.1, accuracy: 1, noiseLoudness: 0 },
      ranged: { enabled: false },
      critChance: 0,
      damageVariance: 0,
      facingToleranceDegrees: 180
    },
    behavior: {
      type: 'companion',
      followDistance: 2.2,
      leashRadius: 12,
      investigateNoises: false,
      returnHome: false,
      patrolRoute: null
    }
  });
  const companion = world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0, leader: hero });
  const events = collect(world, ['stateChanged', 'attackHit']);

  step(world, 0.2);
  assert.equal(companion.state, 'follow');
  assert.ok(distanceXZ(companion.position, hero.position) > 5);

  step(world, 3.0);
  assert.ok(distanceXZ(companion.position, hero.position) <= 3.0, 'catches up to the leader');

  const foe = makeDummy(world, { id: 'foe', position: { x: 0, z: 11 }, maxHealth: 25 });
  step(world, 8.0);

  const hits = events.filter((e) => e.type === 'attackHit' && e.agent === companion);
  assert.ok(hits.length >= 1, 'companion attacks the hostile near the leader');
  assert.ok(hits.every((h) => h.target === foe));
  assert.equal(foe.stats.isAlive, false);
  assert.ok(events.some((e) => e.type === 'stateChanged' && e.agent === companion && e.state === 'attack'));
});

test('stun interrupts an attack, holds the person, then combat resumes', () => {
  const world = makeWorld({ seed: 8 });
  const profile = rangedProfile();
  profile.combat.ranged.windup = 0.5;
  profile.combat.ranged.cooldown = 2.0;
  profile.combat.preferredRange = 10;
  profile.combat.attackTolerance = 8;
  const agent = world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0 });
  const dummy = makeDummy(world, { id: 'dummy', position: { x: 0, z: 3 }, maxHealth: 100 });
  const events = collect(world, ['attackStarted', 'attackHit', 'stunned']);

  step(world, 0.1);
  assert.equal(agent.state, 'attack');
  assert.equal(events.filter((e) => e.type === 'attackStarted').length, 1);

  assert.equal(agent.stun(1.0), true);
  step(world, 0.6);
  assert.equal(agent.state, 'stunned');
  assert.equal(agent.isStunned, true);
  assert.equal(dummy.stats.health, 100, 'the pending shot was cancelled');
  assert.equal(events.filter((e) => e.type === 'attackHit').length, 0);

  step(world, 0.6);
  assert.equal(agent.isStunned, false);
  step(world, 2.2);
  assert.ok(['attack', 'chase'].includes(agent.state));
  assert.ok(events.filter((e) => e.type === 'attackHit').length >= 1, 'combat resumes after the stun');
  assert.ok(dummy.stats.health < 100);
});

test('slow and knockback status effects apply and expire', () => {
  const world = makeWorld({ seed: 6 });
  const person = world.spawn('villager', { position: { x: 0, z: 0 }, yaw: 0 });

  assert.equal(person.knockback({ x: 1, z: 0 }, 2), true);
  assert.ok(Math.abs(person.position.x - 2) < 1e-9);
  assert.equal(person.knockback({ x: 0, z: 0 }, 2), false);

  person.slow(0.5, 1);
  assert.equal(person.speedMultiplier, 0.5);
  assert.equal(person.isSlowed, true);
  step(world, 1.1);
  assert.equal(person.isSlowed, false);
  assert.equal(person.speedMultiplier, 1);
});

test('ranged people can strafe around a target', () => {
  const world = makeWorld({ seed: 17, bounds: { minX: -15, maxX: 15, minZ: -15, maxZ: 15 } });
  const profile = rangedProfile();
  profile.combat.strafeWhileAttacking = true;
  profile.combat.strafeInterval = 1.0;
  profile.combat.strafeRadius = 8;
  profile.combat.attackTolerance = 5;
  const agent = world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0 });
  makeDummy(world, { id: 'dummy', position: { x: 0, z: 8 }, maxHealth: 500 });

  step(world, 0.3);
  const start = { x: agent.position.x, z: agent.position.z };
  step(world, 2.0);
  const moved = Math.hypot(agent.position.x - start.x, agent.position.z - start.z);
  assert.equal(agent.state, 'attack');
  assert.ok(moved > 1.0, 'moves sideways while attacking');
  assert.ok(agent.combat.attackCount >= 2);
});
