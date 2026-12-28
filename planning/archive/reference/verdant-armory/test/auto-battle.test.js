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

test('Auto battle defaults on; Auto off holds post, skips target picking and does not hit back', () => {
  const world = makeWorld({ seed: 101 });
  const agent = world.spawn(meleeProfile(), { position: { x: 0, z: 0 }, yaw: 0, name: 'Bram' });
  const dummy = makeDummy(world, { id: 'dummy', position: { x: 0, z: 6 }, maxHealth: 500 });
  const events = collect(world, ['autoBattleChanged', 'stateChanged', 'attackStarted', 'targetAcquired']);

  assert.equal(agent.autoBattle, true, 'people fight on their own by default');

  step(world, 1.2);
  assert.equal(agent.target, dummy, 'Auto on picks a target on its own');
  assert.ok(['chase', 'attack'].includes(agent.state));
  const attacksBeforeOff = events.filter((e) => e.type === 'attackStarted' && e.agent === agent).length;
  const healthAtOff = dummy.stats.health;

  assert.equal(agent.setAutoBattle(false), true);
  assert.equal(agent.setAutoBattle(false), false, 'setting the same value again is a no-op');
  assert.equal(agent.target, null, 'the current target is dropped at once');
  assert.equal(agent.autoBattle, false);
  assert.ok(events.some((e) => e.type === 'autoBattleChanged' && e.agent === agent && e.auto === false));

  step(world, 4.0);
  assert.equal(agent.state, 'hold', 'walks back to post, then holds');
  assert.ok(distanceXZ(agent.position, agent.home) < 0.9, 'stands at the post');
  assert.equal(agent.target, null, 'never picks a target while Auto is off');
  assert.equal(dummy.stats.health, healthAtOff, 'no hits land after Auto off');
  assert.equal(
    events.filter((e) => e.type === 'attackStarted' && e.agent === agent).length,
    attacksBeforeOff,
    'no new attacks start while holding'
  );
  assert.ok(events.some((e) => e.type === 'stateChanged' && e.agent === agent && e.state === 'hold'));

  // Taking a hit while holding does not make the person hit back on their own.
  agent.applyDamage(10, { source: dummy });
  step(world, 1.5);
  assert.equal(agent.state, 'hold');
  assert.equal(agent.target, null, 'ignores the attacker while Auto is off');
  assert.equal(dummy.stats.health, healthAtOff, 'still no hits back');
  assert.equal(events.filter((e) => e.type === 'attackStarted' && e.agent === agent).length, attacksBeforeOff);
});

test('a person spawned with Auto off holds post from the start and never picks targets', () => {
  const world = makeWorld({ seed: 202 });
  const agent = world.spawn(meleeProfile(), { position: { x: 0, z: 0 }, yaw: 0, autoBattle: false });
  const dummy = makeDummy(world, { id: 'dummy', position: { x: 0, z: 3 }, maxHealth: 100 });
  const events = collect(world, ['targetAcquired', 'attackStarted', 'attackHit', 'stateChanged']);

  assert.equal(agent.autoBattle, false);
  step(world, 3.0);

  assert.equal(agent.state, 'hold');
  assert.equal(agent.target, null);
  assert.equal(dummy.stats.health, 100);
  assert.equal(events.filter((e) => ['targetAcquired', 'attackStarted', 'attackHit'].includes(e.type)).length, 0);
  assert.ok(distanceXZ(agent.position, agent.home) < 0.2, 'stays on the spot');
});

test('orderAttack fights the target until it is down, then the person holds post again', () => {
  const world = makeWorld({ seed: 303 });
  const profile = meleeProfile();
  profile.behavior.leashRadius = 2; // A direct order must ignore the leash.
  const agent = world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0, autoBattle: false });
  const dummy = makeDummy(world, { id: 'target', position: { x: 0, z: 8 }, maxHealth: 45 });
  const ally = makeDummy(world, { id: 'ally', faction: 'village', position: { x: 1, z: 1 }, maxHealth: 100 });
  const dead = makeDummy(world, { id: 'dead', position: { x: 2, z: 2 }, maxHealth: 10 });
  dead.stats.damage(999);
  const events = collect(world, ['stateChanged', 'attackHit', 'attackStarted']);

  assert.equal(agent.orderAttack(ally), false, 'cannot be ordered to attack a friendly');
  assert.equal(agent.orderAttack(dead), false, 'cannot be ordered to attack the dead');
  assert.equal(agent.orderAttack(agent), false);

  step(world, 1.0);
  assert.equal(agent.state, 'hold');
  assert.equal(agent.combat.attackCount, 0, 'waits for orders');

  assert.equal(agent.orderAttack(dummy), true);
  let maxFromHome = 0;
  let orderedSteps = 0;
  for (; orderedSteps < 600 && dummy.stats.isAlive; orderedSteps++) {
    step(world, 1 / 60);
    maxFromHome = Math.max(maxFromHome, distanceXZ(agent.position, agent.home));
  }

  assert.ok(maxFromHome > 5.0, 'chased past the leash of 2 to reach the ordered target');
  const states = events.filter((e) => e.type === 'stateChanged' && e.agent === agent).map((e) => e.state);
  assert.ok(states.includes('chase'));
  assert.ok(states.includes('attack'));
  const hits = events.filter((e) => e.type === 'attackHit' && e.agent === agent && e.target === dummy);
  assert.equal(hits.length, 3, 'kept attacking until the target was down');
  assert.equal(dummy.stats.isAlive, false);
  step(world, 1 / 60);
  assert.equal(agent.target, null, 'the order ends when the target is down');

  step(world, 4.0);
  assert.equal(agent.state, 'hold', 'back at post after the order is done');
  assert.ok(distanceXZ(agent.position, agent.home) < 0.9);
  assert.equal(agent.target, null);
  assert.equal(agent.combat.attackCount, hits.length, 'no extra attacks after the order');
});

test('Auto on restores normal fighting after a hold', () => {
  const world = makeWorld({ seed: 404 });
  const agent = world.spawn(meleeProfile(), { position: { x: 0, z: 0 }, yaw: 0, autoBattle: false });
  const dummy = makeDummy(world, { id: 'dummy', position: { x: 0, z: 4 }, maxHealth: 45 });
  const events = collect(world, ['autoBattleChanged', 'attackHit', 'stateChanged']);

  step(world, 1.5);
  assert.equal(agent.state, 'hold');
  assert.equal(agent.target, null);
  assert.equal(dummy.stats.health, 45);

  assert.equal(agent.setAutoBattle(true), true);
  assert.equal(agent.autoBattle, true);
  assert.ok(events.some((e) => e.type === 'autoBattleChanged' && e.agent === agent && e.auto === true));

  step(world, 6.0);
  assert.equal(dummy.stats.isAlive, false, 'fights on its own again once Auto is back on');
  assert.ok(events.filter((e) => e.type === 'attackHit' && e.agent === agent).length >= 3);
  assert.ok(events.some((e) => e.type === 'stateChanged' && e.agent === agent && e.state === 'chase'));
  assert.equal(agent.target, null);
  assert.equal(agent.state, 'idle', 'normal behavior after the fight');
});
