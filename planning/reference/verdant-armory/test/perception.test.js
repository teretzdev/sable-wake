import test from 'node:test';
import assert from 'node:assert/strict';
import { createProfile } from '../src/index.js';
import { makeWorld, makeDummy, step, collect } from './helpers.js';

function observerProfile(overrides = {}) {
  const { behavior = {}, senses = {}, ...rest } = overrides;
  return createProfile({
    stats: { maxHealth: 500, armor: 0 },
    senses: {
      visionRange: 18,
      visionAngleDegrees: 120,
      proximityRange: 2.5,
      hearingRange: 12,
      memorySeconds: 5,
      scanInterval: 0.05,
      targetPreference: 'nearest',
      ...senses
    },
    movement: { walkSpeed: 4, runSpeed: 5, turnSpeed: 12 },
    combat: { melee: { enabled: false }, ranged: { enabled: false } },
    behavior: {
      type: 'passive',
      canAttack: false,
      retaliate: false,
      chase: false,
      flee: false,
      investigateNoises: true,
      investigateDuration: 0.4,
      investigateMemory: 4,
      returnHome: false,
      followLeader: false,
      patrolRoute: null,
      ...behavior
    },
    ...rest
  });
}

test('vision cone, proximity and faction filtering', () => {
  const world = makeWorld();
  const observer = world.spawn(observerProfile(), { position: { x: 0, z: 0 }, yaw: 0 });
  const front = makeDummy(world, { id: 'front', position: { x: 0, z: 10 } });
  const side = makeDummy(world, { id: 'side', position: { x: 9, z: 1 } });
  const behind = makeDummy(world, { id: 'behind', position: { x: 0, z: -6 } });
  const friend = makeDummy(world, { id: 'friend', faction: 'village', position: { x: 0, z: 4 } });

  step(world, 0.2);
  assert.equal(observer.senses.bestTarget(observer), front);
  assert.equal(observer.senses.recordKind('front'), 'sight');
  assert.equal(observer.senses.remembers(observer, front), true);
  assert.equal(observer.senses.remembers(observer, side), false, 'outside the cone');
  assert.equal(observer.senses.remembers(observer, behind), false, 'behind the observer');
  assert.equal(observer.senses.remembers(observer, friend), false, 'same faction is ignored');

  // Close people are felt even when behind the observer.
  behind.position.z = -1.5;
  step(world, 0.2);
  assert.equal(observer.senses.remembers(observer, behind), true);
  assert.equal(observer.senses.recordKind('behind'), 'proximity');
});

test('line-of-sight callback blocks and restores detection', () => {
  let blocked = true;
  const world = makeWorld({
    losCheck: (_from, _to, _agent, target) => !(blocked && target.id === 'hidden')
  });
  const observer = world.spawn(observerProfile(), { position: { x: 0, z: 0 }, yaw: 0 });
  const target = makeDummy(world, { id: 'hidden', position: { x: 0, z: 10 } });

  step(world, 0.2);
  assert.equal(observer.senses.remembers(observer, target), false);

  blocked = false;
  step(world, 0.2);
  assert.equal(observer.senses.remembers(observer, target), true);
  assert.equal(observer.senses.lastKnownPosition(target).z, 10);
});

test('memory remembers the last seen position, then forgets', () => {
  const world = makeWorld();
  const observer = world.spawn(observerProfile({
    senses: { memorySeconds: 1, scanInterval: 0.05 }
  }), { position: { x: 0, z: 0 }, yaw: 0 });
  const target = makeDummy(world, { id: 'runner', position: { x: 0, z: 9 } });

  step(world, 0.15);
  assert.equal(observer.senses.remembers(observer, target), true);
  assert.equal(observer.senses.lastKnownPosition(target).z, 9);

  target.position.z = 60;
  step(world, 0.5);
  assert.equal(observer.senses.remembers(observer, target), true, 'memory persists briefly');
  assert.equal(observer.senses.lastKnownPosition(target).z, 9, 'last known position stays at 9');

  step(world, 0.8);
  assert.equal(observer.senses.remembers(observer, target), false, 'memory expires');
  assert.equal(observer.senses.bestTarget(observer), null);
});

test('target preference chooses nearest, weakest or strongest', () => {
  const setup = (preference) => {
    const world = makeWorld();
    world.spawn(observerProfile({
      senses: { targetPreference: preference, scanInterval: 0.05 }
    }), { position: { x: 0, z: 0 }, yaw: 0 });
    const healthy = makeDummy(world, { id: 'healthy', position: { x: 0, z: 8 }, maxHealth: 100 });
    const hurt = makeDummy(world, { id: 'hurt', position: { x: 0, z: 12 }, maxHealth: 100 });
    hurt.stats.health = 20;
    step(world, 0.15);
    return world.agents[0].senses.bestTarget(world.agents[0]).id;
  };
  assert.equal(setup('nearest'), 'healthy');
  assert.equal(setup('weakest'), 'hurt');
  assert.equal(setup('strongest'), 'healthy');
});

test('hearing records the last known position and investigating walks there', () => {
  const world = makeWorld();
  const listener = world.spawn(observerProfile({
    behavior: { patrolRoute: null, investigateMemory: 4, investigateDuration: 0.4 },
    senses: { hearingRange: 12, scanInterval: 0.05 }
  }), { position: { x: 0, z: 0 }, yaw: 0 });

  // Too far away: nothing heard.
  world.emitNoise({ x: 0, z: 30 }, 1, null);
  world.update(0.05);
  assert.equal(listener.senses.noise, null);

  // Within hearing range: the person turns and walks to the sound.
  world.emitNoise({ x: 0, z: 5 }, 1, null);
  assert.ok(listener.senses.noise);
  assert.equal(listener.senses.noise.position.z, 5);
  const startGap = Math.hypot(listener.position.x - 0, listener.position.z - 5);
  step(world, 0.5);
  const midGap = Math.hypot(listener.position.x - 0, listener.position.z - 5);
  assert.ok(midGap < startGap - 1, 'walks toward the noise');
  assert.equal(listener.state, 'investigate');

  step(world, 3);
  assert.ok(Math.hypot(listener.position.x, listener.position.z - 5) < 1, 'arrives at the sound');
  assert.equal(listener.senses.noise, null, 'noise is cleared after looking around');
  assert.equal(listener.state, 'idle');
});

test('a hostile noise also flags its source, and the hearer emits noiseHeard', () => {
  const world = makeWorld();
  const listener = world.spawn(observerProfile(), { position: { x: 0, z: 0 }, yaw: 0 });
  const raider = world.spawn('raider', { position: { x: 0, z: 8 }, yaw: Math.PI });
  const heard = collect(world, ['noiseHeard']);

  world.emitNoise({ x: 0, z: 8 }, 1, raider);
  world.update(0.05);
  assert.ok(listener.senses.noise);
  assert.equal(listener.senses.remembers(listener, raider), true, 'hearing identifies a hostile source');
  assert.ok(heard.some((e) => e.agent === listener));
  assert.ok(!heard.some((e) => e.agent === raider), 'the source does not hear itself');
});
