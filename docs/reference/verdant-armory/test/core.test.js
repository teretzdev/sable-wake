import test from 'node:test';
import assert from 'node:assert/strict';
import {
  Stats,
  FactionRegistry,
  EventBus,
  SimpleMotor,
  PROFILE_PRESETS,
  createProfile,
  createProfileFromPreset,
  resolveProfile,
  normalizePatrolRoute,
  deepClone,
  vec3,
  yawTo,
  yawToForward,
  angleBetweenXZ,
  segmentIntersectsRectXZ,
  resolveCircleRectXZ,
  clampToBounds
} from '../src/index.js';

test('math helpers handle yaw, angles and rectangles', () => {
  assert.deepEqual(yawToForward(0), { x: 0, y: 0, z: 1 });
  const right = yawToForward(Math.PI / 2);
  assert.ok(Math.abs(right.x - 1) < 1e-9 && Math.abs(right.z) < 1e-9);
  assert.ok(Math.abs(yawTo({ x: 0, z: 0 }, { x: 0, z: 5 })) < 1e-9);
  assert.ok(Math.abs(yawTo({ x: 0, z: 0 }, { x: 5, z: 0 }) - Math.PI / 2) < 1e-9);

  const a = angleBetweenXZ({ x: 0, z: 1 }, { x: 1, z: 0 });
  assert.ok(Math.abs(a - Math.PI / 2) < 1e-9);
  assert.equal(angleBetweenXZ({ x: 0, z: 0 }, { x: 1, z: 0 }), 0);

  const rect = { minX: -1, maxX: 1, minZ: 2, maxZ: 4 };
  assert.equal(segmentIntersectsRectXZ({ x: 0, z: 0 }, { x: 0, z: 5 }, rect), true);
  assert.equal(segmentIntersectsRectXZ({ x: 3, z: 0 }, { x: 3, z: 5 }, rect), false);
  assert.equal(segmentIntersectsRectXZ({ x: 0, z: 0 }, { x: 0, z: 1.5 }, rect), false);

  const pushed = resolveCircleRectXZ({ x: 0.2, z: 1.8 }, 0.5, rect);
  assert.ok(pushed.z <= 2 - 0.5 + 1e-9, 'circle is pushed out of the rectangle');
  const inside = resolveCircleRectXZ({ x: 0, z: 2.2 }, 0.5, rect);
  assert.ok(inside.z <= 2 - 0.5 + 1e-9, 'circle inside exits through nearest face');

  assert.deepEqual(
    clampToBounds({ x: 12, y: 1, z: -8 }, { minX: -5, maxX: 5, minZ: -3, maxZ: 3 }),
    { x: 5, y: 1, z: -3 }
  );
});

test('Stats applies armour, heals, regenerates and revives cleanly', () => {
  const stats = new Stats({ maxHealth: 100, armor: 5, regenPerSecond: 10, regenDelay: 2 });
  const log = [];
  stats.on('damaged', (e) => log.push(['damaged', e.amount, e.remaining]));
  stats.on('healed', (e) => log.push(['healed', e.amount, e.remaining]));
  stats.on('died', (e) => log.push(['died', e.mode]));

  assert.equal(stats.damage(25), 20);
  assert.equal(stats.health, 80);
  assert.equal(stats.invulnerable, false);
  stats.invulnerable = true;
  assert.equal(stats.damage(25), 0);
  stats.invulnerable = false;

  assert.equal(stats.damage(10, { ignoreArmor: true }), 10);
  assert.equal(stats.health, 70);

  stats.update(1);
  assert.equal(stats.health, 70, 'no regen before the delay');
  stats.update(1.5);
  assert.equal(stats.health, 85, 'regen starts after the delay');

  assert.equal(stats.heal(50), 15);
  assert.equal(stats.health, 100);
  assert.equal(stats.heal(10), 0);

  assert.equal(stats.damage(500), 100);
  assert.equal(stats.isAlive, false);
  assert.equal(stats.health, 0);
  assert.equal(stats.damage(10), 0, 'dead targets take no more damage');

  const deaths = log.filter((entry) => entry[0] === 'died');
  assert.equal(deaths.length, 1);
  assert.deepEqual(log[0], ['damaged', 20, 80]);

  stats.revive();
  assert.equal(stats.isAlive, true);
  assert.equal(stats.health, 100);
  assert.equal(stats.healthRatio, 1);
});

test('FactionRegistry keeps symmetric hostile and friendly relations', () => {
  const factions = new FactionRegistry()
    .define('village', { name: 'Village', color: '#58d7b4' })
    .define('raiders')
    .setHostile('village', 'raiders');

  assert.equal(factions.areHostile('village', 'raiders'), true);
  assert.equal(factions.areHostile('raiders', 'village'), true);
  assert.equal(factions.areHostile('village', 'village'), false);
  assert.equal(factions.areHostile('village', 'unknown'), false);
  assert.equal(factions.isNeutral('village', 'unknown'), true);
  assert.equal(factions.colorOf('raiders'), '#9ca3af');

  factions.setFriendly('village', 'raiders');
  assert.equal(factions.areFriendly('village', 'raiders'), true);
  assert.equal(factions.areHostile('village', 'raiders'), false);

  factions.setHostile('raiders', 'village');
  assert.equal(factions.areFriendly('village', 'raiders'), false);

  const copy = FactionRegistry.fromJSON(JSON.parse(JSON.stringify(factions)));
  assert.equal(copy.areHostile('village', 'raiders'), true);
  assert.equal(copy.get('village').color, '#58d7b4');
});

test('EventBus supports on, once, off, wildcard and clear', () => {
  const bus = new EventBus();
  const seen = [];
  const off = bus.on('hello', (p) => seen.push(['on', p]));
  bus.once('hello', (p) => seen.push(['once', p]));
  bus.on('*', (type, p) => seen.push(['*', type, p]));

  bus.emit('hello', 1);
  bus.emit('hello', 2);
  assert.deepEqual(seen, [
    ['on', 1], ['once', 1], ['*', 'hello', 1],
    ['on', 2], ['*', 'hello', 2]
  ]);
  off();
  assert.equal(bus.listenerCount('hello'), 0);
  bus.clear();
  assert.equal(bus.listenerCount(), 0);
  assert.throws(() => bus.on('x', null), TypeError);
});

test('SimpleMotor walks, turns, arrives, stops and clamps to bounds', () => {
  const motor = new SimpleMotor({
    position: { x: 0, y: 0, z: 0 },
    yaw: 0,
    walkSpeed: 2,
    runSpeed: 4,
    turnSpeed: 20,
    bounds: { minX: -3, maxX: 3, minZ: -3, maxZ: 3 }
  });
  motor.setDestination({ x: 0, y: 0, z: 5 }, { speed: 'walk', arriveDistance: 0.5 });
  assert.equal(motor.arrived, false);
  motor.update(1, 1);
  assert.ok(Math.abs(motor.position.z - 2) < 1e-9);
  assert.equal(motor.moving, true);
  motor.update(1, 1);
  assert.equal(motor.arrived, true, 'stops at the arrive distance');
  assert.ok(Math.abs(motor.position.z - 2.5) < 1e-9);

  // With no arrival margin, movement is clamped to the world bound.
  motor.teleport({ x: 0, y: 0, z: 0 }, 0);
  motor.setDestination({ x: 0, y: 0, z: 5 }, { speed: 'walk', arriveDistance: 0 });
  motor.update(10, 1);
  assert.ok(Math.abs(motor.position.z - 3) < 1e-9);
  assert.equal(motor.arrived, true);

  motor.teleport({ x: 0, y: 0, z: 0 }, 0);
  motor.setDestination({ x: 3, y: 0, z: 0 }, { speed: 'run', arriveDistance: 0.1 });
  motor.update(0.25, 0.5);
  assert.ok(Math.abs(motor.position.x - 0.5) < 1e-9, 'speed multiplier scales movement');
  assert.ok(Math.abs(motor.yaw - Math.PI / 2) < 1e-6, 'turns toward travel direction');

  motor.stop();
  assert.equal(motor.arrived, true);
  motor.update(1, 1);
  assert.ok(Math.abs(motor.position.x - 0.5) < 1e-9, 'stopped motors do not move');
});

test('Profiles merge presets and overrides without mutating shared data', () => {
  const guard = createProfileFromPreset('guard', { name: 'Bram' });
  assert.equal(guard.name, 'Bram');
  assert.equal(guard.behavior.type, 'cautious');
  assert.equal(guard.combat.melee.enabled, true);
  assert.equal(guard.behavior.leashRadius, 9.5);
  assert.equal(PROFILE_PRESETS.guard.name, 'Village Guard', 'preset is unchanged');

  const custom = createProfile({
    behavior: {
      type: 'cautious',
      canAttack: true,
      chase: true,
      flee: true,
      patrolRoute: [{ x: 1, z: 2 }, { x: 3, z: 4 }],
      patrolWait: 0.5
    },
    combat: { ranged: { enabled: true, accuracy: 1 } }
  });
  assert.equal(custom.behavior.type, 'cautious');
  assert.equal(custom.behavior.leashRadius, 9, 'preset fields fill the gaps');
  assert.equal(custom.behavior.patrolWait, 0.5, 'explicit override wins');
  assert.equal(custom.combat.ranged.accuracy, 1);
  assert.equal(custom.behavior.patrolRoute.mode, 'loop');
  assert.equal(custom.behavior.patrolRoute.points.length, 2);

  const route = normalizePatrolRoute({ mode: 'pingpong', points: [{ x: 1, z: 1 }] });
  assert.equal(route.mode, 'pingpong');
  assert.equal(normalizePatrolRoute([]), null);
  assert.equal(normalizePatrolRoute({ mode: 'weird', points: [{ x: 0, z: 0 }] }).mode, 'loop');

  assert.equal(createProfile({ behavior: { type: 'passive', patrolWait: 3 } }).behavior.patrolWait, 3);
  assert.throws(() => createProfile({ behavior: { type: 'dragon' } }), /Unknown behavior preset/);
  assert.throws(() => createProfileFromPreset('missing'), /Unknown profile preset/);

  const traveler = resolveProfile('traveler', { name: 'Wren', stats: { maxHealth: 200 } });
  assert.equal(traveler.name, 'Wren');
  assert.equal(traveler.stats.maxHealth, 200);
  assert.equal(JSON.parse(JSON.stringify(traveler)).stats.maxHealth, 200, 'profiles are JSON-safe');

  const clone = deepClone(guard);
  clone.stats.maxHealth = 1;
  assert.equal(guard.stats.maxHealth, 125);
  assert.equal(vec3(1, 2, 3).y, 2);
});
