import { AIWorld, FactionRegistry, Stats } from '../src/index.js';

export function makeFactions() {
  return new FactionRegistry()
    .define('village', { name: 'Village', color: '#58d7b4' })
    .define('raiders', { name: 'Raiders', color: '#f0855a' })
    .setHostile('village', 'raiders');
}

export function makeWorld({ seed = 123, bounds = null, losCheck = null } = {}) {
  return new AIWorld({ seed, bounds, losCheck, factions: makeFactions() });
}

export function step(world, seconds, dt = 1 / 60, onStep = null) {
  const count = Math.round(seconds / dt);
  for (let i = 0; i < count; i++) {
    world.update(dt);
    if (onStep) onStep(world, i);
  }
  return world;
}

export function makeDummy(world, {
  id = 'dummy',
  name = id,
  faction = 'raiders',
  position = { x: 0, y: 0, z: 10 },
  maxHealth = 100,
  armor = 0,
  regenPerSecond = 0,
  regenDelay = 5
} = {}) {
  const target = {
    id,
    name,
    faction,
    position: { x: position.x, y: position.y ?? 0, z: position.z },
    stats: new Stats({ maxHealth, armor, regenPerSecond, regenDelay })
  };
  world.addExternalTarget(target);
  return target;
}

/** Collect world events of the listed types for assertions. */
export function collect(world, types) {
  const events = [];
  for (const type of types) {
    world.on(type, (payload) => events.push({ type, ...payload }));
  }
  return events;
}
