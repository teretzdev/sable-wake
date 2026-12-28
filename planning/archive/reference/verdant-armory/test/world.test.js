import test from 'node:test';
import assert from 'node:assert/strict';
import { createRng, AIWorld, createProfile } from '../src/index.js';
import { makeFactions, makeWorld, makeDummy, step, collect } from './helpers.js';

function dummyProfile() {
  return createProfile({
    stats: { maxHealth: 50, armor: 0 },
    combat: { melee: { enabled: false }, ranged: { enabled: false } },
    behavior: { type: 'passive', flee: false, patrolRoute: null, returnHome: false }
  });
}

test('spawner creates people, stores names and respawns the same person after a delay', () => {
  const world = makeWorld({ seed: 12 });
  const spawner = world.addSpawner({
    profile: dummyProfile(),
    count: 2,
    positions: [{ x: -2, z: 0 }, { x: 2, z: 0 }],
    yaws: [0.25, -0.5],
    names: ['Bram', 'Tess'],
    idPrefix: 'villager',
    respawnDelay: 2,
    autoStart: false
  });
  const spawned = collect(world, ['spawned']);
  const respawned = collect(world, ['respawned']);

  const [first, second] = spawner.spawnAll();
  assert.equal(world.agents.length, 2);
  assert.equal(first.name, 'Bram');
  assert.equal(second.name, 'Tess');
  assert.deepEqual({ x: first.position.x, z: first.position.z }, { x: -2, z: 0 });
  assert.equal(first.yaw, 0.25);
  assert.equal(spawned.length, 2);
  assert.equal(spawner.agents.length, 2);

  first.knockback({ x: 1, z: 0 }, 3);
  first.kill(null);
  assert.equal(first.state, 'dead');
  step(world, 1.0);
  assert.equal(first.isAlive, false);
  step(world, 1.2);
  assert.equal(first.isAlive, true, 'same agent is revived');
  assert.equal(first.stats.health, first.stats.maxHealth);
  assert.equal(first.state, 'idle');
  assert.deepEqual({ x: first.position.x, z: first.position.z }, { x: -2, z: 0 }, 'returns to spawn position');
  assert.equal(first.yaw, 0.25, 'returns to spawn facing');
  assert.equal(respawned.length, 1);
  assert.equal(respawned[0].agent, first);
  assert.equal(second.isAlive, true);
});

test('spawner with no respawn delay leaves fallen people down', () => {
  const world = makeWorld();
  const spawner = world.addSpawner({
    profile: dummyProfile(),
    count: 1,
    position: undefined,
    positions: [{ x: 1, z: 1 }],
    idPrefix: 'folk'
  });
  const agent = spawner.agents[0];
  agent.kill(null);
  step(world, 5);
  assert.equal(agent.isAlive, false);
  assert.equal(agent.state, 'dead');
});

test('spawned patrol routes, leaders and per-spawn names work', () => {
  const world = makeWorld({ seed: 2, bounds: { minX: -10, maxX: 10, minZ: -10, maxZ: 10 } });
  const hero = makeDummy(world, { id: 'hero', faction: 'village', position: { x: 0, z: 0 } });
  const spawner = world.addSpawner({
    profile: 'companion',
    count: 1,
    center: { x: 20, z: 0 },
    radius: 0,
    leader: hero,
    idPrefix: 'friend',
    autoStart: false
  });
  const [friend] = spawner.spawnAll();
  assert.equal(friend.position.x, 10, 'spawn point is clamped to world bounds');
  assert.equal(friend.leader, hero);
  assert.equal(friend.name, 'friend 1');
});

test('world events, external targets and snapshots behave as documented', () => {
  const world = makeWorld({ seed: 3, bounds: { minX: -10, maxX: 10, minZ: -10, maxZ: 10 } });
  const all = [];
  const off = world.on('*', (type, payload) => all.push([type, payload]));
  const agent = world.spawn('guard', { position: { x: 0, z: 0 }, yaw: 0, name: 'Bram', id: 'guard-1', patrolRoute: null });
  assert.equal(agent.id, 'guard-1');
  assert.equal(world.getTargetById('guard-1'), agent);

  const hero = makeDummy(world, { id: 'hero', faction: 'village', position: { x: 3, z: 1 } });
  assert.equal(world.getTargetById('hero'), hero);
  assert.throws(() => world.addExternalTarget({ ...hero }), /Duplicate target id/);
  assert.equal(world.getCombatants().length, 2);

  world.emitNoise({ x: 1, z: 2 }, 0.5, hero);
  assert.ok(all.some(([type]) => type === 'noise'));
  off();

  const snapshot = world.getSnapshot();
  assert.equal(snapshot.time, 0);
  assert.equal(snapshot.agents.length, 1);
  assert.equal(snapshot.agents[0].name, 'Bram');
  assert.equal(snapshot.agents[0].state, 'idle');
  assert.equal(snapshot.externalTargets[0].id, 'hero');
  assert.deepEqual(snapshot.bounds, { minX: -10, maxX: 10, minZ: -10, maxZ: 10 });
  assert.equal(JSON.parse(JSON.stringify(snapshot)).agents[0].health, 125);

  assert.equal(world.removeTarget('hero'), true);
  assert.equal(world.getTargetById('hero'), null);
  assert.equal(world.removeTarget('hero'), false);

  world.clear();
  assert.equal(world.agents.length, 0);
  assert.equal(world.externalTargets.length, 0);
  assert.equal(world.time, 0);
});

test('revive via resetAt restores health, state, home and awareness', () => {
  const world = makeWorld({ seed: 15 });
  const hero = makeDummy(world, { id: 'hero', faction: 'village', position: { x: 0, z: 0 } });
  const guard = world.spawn('guard', { position: { x: 0, z: 0 }, yaw: 0, patrolRoute: null });
  const foe = makeDummy(world, { id: 'foe', position: { x: 0, z: 8 } });
  const events = collect(world, ['revived', 'stateChanged', 'respawned']);

  guard.knockback({ x: 1, z: 0 }, 5);
  guard.applyDamage(999, { source: foe });
  assert.equal(guard.isAlive, false);
  assert.equal(guard.state, 'dead');
  assert.equal(guard.target, null);

  guard.resetAt({ x: 0, z: -4 }, 0);
  assert.equal(guard.isAlive, true);
  assert.equal(guard.stats.health, guard.stats.maxHealth);
  assert.equal(guard.state, 'idle');
  assert.deepEqual({ x: guard.home.x, z: guard.home.z }, { x: 0, z: -4 });
  assert.ok(events.some((e) => e.type === 'revived' && e.agent === guard));
  assert.ok(events.some((e) => e.type === 'stateChanged' && e.agent === guard && e.previous === 'dead'));

  // A living person can be reset too (used for "reset scene" buttons).
  guard.resetAt({ x: 1, z: 1 }, 1.2);
  assert.equal(guard.stats.health, guard.stats.maxHealth);
  assert.equal(guard.yaw, 1.2);
  void hero;
});

test('world random generator is deterministic for a seed', () => {
  const a = createRng(42);
  const b = createRng(42);
  const c = createRng(43);
  for (let i = 0; i < 5; i++) assert.equal(a(), b());
  assert.notEqual(createRng(42)(), c());
});

test('two worlds with the same seed stay in lockstep through a battle', () => {
  const build = () => {
    const world = makeWorld({ seed: 77, bounds: { minX: -12, maxX: 12, minZ: -12, maxZ: 12 } });
    world.addSpawner({
      profile: 'guard',
      count: 1,
      positions: [{ x: -3, z: 0 }],
      yaws: [Math.PI / 2],
      idPrefix: 'guard',
      respawnDelay: 3
    });
    world.addSpawner({
      profile: 'raider',
      count: 1,
      positions: [{ x: 3, z: 0 }],
      yaws: [-Math.PI / 2],
      idPrefix: 'raider',
      respawnDelay: 3
    });
    return world;
  };
  const w1 = build();
  const w2 = build();
  step(w1, 20);
  step(w2, 20);
  assert.deepEqual(w1.getSnapshot().agents, w2.getSnapshot().agents);
  const anyAlive = w1.agents.some((a) => a.isAlive);
  assert.equal(anyAlive, true);
  const attacker = w1.agents.find((a) => a.combat.attackCount > 0);
  assert.ok(attacker, 'at least one person fought during the battle');
});

test('minimal AIWorld works without factions and with default options', () => {
  const world = new AIWorld();
  assert.equal(world.time, 0);
  assert.equal(world.bounds, null);
  const a = world.spawn('villager');
  assert.equal(a.faction, 'village');
  world.update(0.016);
  assert.ok(world.time > 0);
  const snap = world.getSnapshot();
  assert.equal(snap.agents.length, 1);
  world.destroy();
});
