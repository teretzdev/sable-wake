// Tiny folk village scenario. This file is pure simulation: no DOM and no Three.js.
// The browser demo and the tests both use it.

import {
  AIWorld,
  FactionRegistry,
  Stats,
  clampToBounds,
  createProfileFromPreset,
  dampAngle,
  resolveCircleRectXZ,
  segmentIntersectsRectXZ,
  yawTo
} from '../src/index.js';

/** A profile that keeps its role but fights with one of the Armory weapons. */
function armed(preset, weapon, extra = {}) {
  return createProfileFromPreset(preset, { ...extra, combat: { weapon } });
}

// Villagers with a weapon stand and fight near their homes instead of fleeing
// at once. They still run when badly hurt.
const VILLAGER_MILITIA = {
  type: 'cautious',
  canAttack: true,
  retaliate: true,
  chase: true,
  investigateNoises: true,
  flee: true,
  returnHome: true
};

// Everyone in the fight: preset, Armory weapon, route and respawn time.
// Wren is the external hero and is not in this list.
function buildRoster(hero) {
  return [
  // Guards: Bram carries the one-handed sword and shield; Tess throws axes.
  { name: 'Bram', preset: 'guard', weapon: 'sword', idPrefix: 'guard', respawnDelay: 5, spawn: ROUTES.bram[0], route: ROUTES.bram },
  { name: 'Tess', preset: 'guard', weapon: 'throwAxe', idPrefix: 'guard', respawnDelay: 5, spawn: ROUTES.tess[0], route: ROUTES.tess },
  // Archer.
  { name: 'Nia', preset: 'archer', idPrefix: 'archer', respawnDelay: 6, spawn: ROUTES.nia[0], route: ROUTES.nia },
  // Villagers: Fen swings a maul, Mara chops with a hatchet.
  { name: 'Fen', preset: 'villager', weapon: 'maul', idPrefix: 'villager', respawnDelay: 7, spawn: ROUTES.fen[0], route: ROUTES.fen,
    extra: { behavior: { ...VILLAGER_MILITIA, leashRadius: 7.5, fleeHealthPercent: 0.35, fleeDistance: 6.5 } } },
  { name: 'Mara', preset: 'villager', weapon: 'hatchet', idPrefix: 'villager', respawnDelay: 7, spawn: ROUTES.mara[0], route: ROUTES.mara,
    extra: { behavior: { ...VILLAGER_MILITIA, leashRadius: 6.5, fleeHealthPercent: 0.38, fleeDistance: 6 } } },
  // Wren's companion.
  { name: 'Pip', preset: 'companion', idPrefix: 'pip', respawnDelay: 6, spawn: P(-3.4, 3.8), route: null, leader: hero },
  // Raiders: Grix fights with a sword, Mog blasts a shotgun, Snarl chops with
  // a hatchet and Krag swings the maul.
  { name: 'Grix', preset: 'raider', weapon: 'sword', idPrefix: 'raider', respawnDelay: 5, spawn: ROUTES.grix[0], route: ROUTES.grix, faction: 'raiders' },
  { name: 'Mog', preset: 'raider', weapon: 'shotgun', idPrefix: 'raider', respawnDelay: 5, spawn: ROUTES.mog[0], route: ROUTES.mog, faction: 'raiders' },
  { name: 'Snarl', preset: 'raider', weapon: 'hatchet', idPrefix: 'raider', respawnDelay: 5, spawn: ROUTES.snarl[0], route: ROUTES.snarl, faction: 'raiders' },
  { name: 'Krag', preset: 'raider', weapon: 'maul', idPrefix: 'raider', respawnDelay: 5, spawn: ROUTES.krag[0], route: ROUTES.krag, faction: 'raiders' },
  // Raider rangers.
  { name: 'Vex', preset: 'ranger', idPrefix: 'ranger', respawnDelay: 6, spawn: ROUTES.vex[0], route: ROUTES.vex, faction: 'raiders' },
  { name: 'Nix', preset: 'ranger', idPrefix: 'ranger', respawnDelay: 6, spawn: ROUTES.nix[0], route: ROUTES.nix, faction: 'raiders' }
  ];
}

export const HERO_SPEED = 6.0;
export const HERO_RESPAWN_SECONDS = 3;
export const HERO_RADIUS = 0.34;

export const ARENA = {
  // Diorama footprint and the smaller area where people may walk.
  width: 28.8,
  depth: 20.2,
  bounds: { minX: -12.4, maxX: 12.4, minZ: -8.0, maxZ: 8.0 }
};

// Houses and tents block sight and movement. x/z is the centre; w/d are size.
export const BLOCKS = [
  {
    id: 'house-nw', kind: 'house', x: -9.3, z: -5.4, w: 3.0, d: 2.3,
    wall: '#ead9b8', roof: '#b1583f', trim: '#7a4a33', variant: 0, label: 'Cottage'
  },
  {
    id: 'house-w', kind: 'house', x: -10.2, z: 1.2, w: 2.5, d: 2.6,
    wall: '#e5d2ae', roof: '#8c6541', trim: '#6f4a2f', variant: 1, label: 'Cottage'
  },
  {
    id: 'house-n', kind: 'house', x: -4.7, z: -6.95, w: 2.8, d: 2.0,
    wall: '#f0e3c8', roof: '#6d7f4f', trim: '#556443', variant: 2, label: 'Cottage'
  },
  {
    id: 'tent-ne', kind: 'tent', x: 9.8, z: -4.8, w: 2.4, d: 2.3,
    wall: '#8f4a3b', roof: '#743b31', trim: '#f09a5a', variant: 0, label: 'Raider tent'
  },
  {
    id: 'tent-se', kind: 'tent', x: 9.6, z: 4.9, w: 2.3, d: 2.4,
    wall: '#7e4638', roof: '#65362d', trim: '#f09a5a', variant: 1, label: 'Raider tent'
  }
].map((block) => ({
  ...block,
  rect: {
    minX: block.x - block.w / 2,
    maxX: block.x + block.w / 2,
    minZ: block.z - block.d / 2,
    maxZ: block.z + block.d / 2
  }
}));

export const CAMPFIRES = {
  village: { x: -5.0, z: 0.1 },
  raiders: { x: 11.0, z: 0.5 }
};

// Round things on the ground that people must walk around: the pond and the
// campfires. The renderer places matching meshes at these spots.
export const ROUND_BLOCKERS = [
  { id: 'pond', x: -12.0, z: 6.9, radius: 1.62 },
  { id: 'fire-village', x: CAMPFIRES.village.x, z: CAMPFIRES.village.z, radius: 0.58 },
  { id: 'fire-raiders', x: CAMPFIRES.raiders.x, z: CAMPFIRES.raiders.z, radius: 0.58 }
];

const P = (x, z) => ({ x, y: 0, z });

const ROUTES = {
  bram: [P(-3.6, -2.6), P(-1.2, -2.2), P(1.4, -3.4), P(-1.4, 1.2), P(-3.9, 0.8)],
  tess: [P(-1.8, 3.0), P(1.8, 3.4), P(3.4, 1.0), P(1.0, -0.8), P(-2.3, 0.4)],
  nia: [P(-7.8, 4.8), P(-6.0, 5.4), P(-6.2, 3.8), P(-7.8, 4.2)],
  fen: [P(-3.0, 2.2), P(-1.2, 4.4), P(-3.2, 5.6), P(-5.6, 4.4)],
  mara: [P(-7.4, -2.8), P(-6.9, -1.4), P(-5.6, -2.0), P(-6.4, -3.2)],
  grix: [P(8.4, -2.3), P(5.4, -1.6), P(2.6, -1.6), P(-0.2, -0.8), P(2.4, 0.6), P(5.8, 0.4)],
  mog: [P(8.4, 2.0), P(5.6, 3.2), P(2.4, 3.6), P(0.4, 1.8), P(3.0, 0.4), P(6.2, -0.8)],
  snarl: [P(7.0, -0.8), P(4.6, -2.8), P(1.8, -1.4), P(-0.6, 0.4), P(2.0, 2.2), P(5.6, 2.4)],
  krag: [P(7.2, 5.6), P(5.0, 6.4), P(2.6, 5.2), P(1.2, 2.8), P(4.4, 1.8), P(6.8, 3.2)],
  vex: [P(8.0, -1.0), P(7.2, 0.8), P(8.0, 2.4), P(7.0, 1.0)],
  nix: [P(7.2, 1.6), P(6.6, 3.0), P(5.6, 1.8), P(6.4, 0.2)]
};

export const HERO_SPAWN = { x: -5.8, z: 3.4, yaw: yawTo(P(-5.8, 3.4), P(0, 0)) };

export function createFactions() {
  return new FactionRegistry()
    .define('village', { name: 'Village Folk', color: '#57d6b3' })
    .define('raiders', { name: 'Raiders', color: '#f07f56' })
    .setHostile('village', 'raiders');
}

/**
 * Build a full village scene. `seed` makes the whole battle reproducible.
 * Returns the world, the external hero target, blocks, campfires and spawners.
 */
export function createScenario({ seed = 2025 } = {}) {
  const factions = createFactions();
  const bounds = { ...ARENA.bounds };
  const losCheck = (from, to) => {
    for (const block of BLOCKS) {
      if (segmentIntersectsRectXZ(from, to, block.rect)) return false;
    }
    return true;
  };
  const world = new AIWorld({ factions, bounds, seed, losCheck });

  // Critical hits rattle the victim for a moment. This makes the stun and
  // recovery animations show up in the village fight. (Agents expose stun();
  // the hero is an external target and cannot be stunned.)
  world.on('attackHit', (event) => {
    const target = event.target;
    if (!event.critical || !target || typeof target.stun !== 'function' || !target.isAlive) return;
    target.stun(0.85);
  });

  // The hero is a regular target with Stats, owned by the renderer, not an Agent.
  const hero = {
    id: 'hero',
    name: 'Wren',
    faction: 'village',
    isHero: true,
    position: { x: HERO_SPAWN.x, y: 0, z: HERO_SPAWN.z },
    yaw: HERO_SPAWN.yaw,
    stats: new Stats({ maxHealth: 260, armor: 1, regenPerSecond: 6, regenDelay: 3.5 }),
    moveTarget: null,
    respawnTimer: 0,
    respawnPending: false
  };
  world.addExternalTarget(hero);

  hero.stats.on('died', (event) => {
    hero.moveTarget = null;
    hero.respawnPending = true;
    hero.respawnTimer = HERO_RESPAWN_SECONDS;
    world.emit('heroDied', { hero, source: event.source ?? null, time: world.time });
  });

  const spawners = [];
  for (const entry of buildRoster(hero)) {
    const profile = entry.weapon ? armed(entry.preset, entry.weapon, entry.extra) : entry.preset;
    spawners.push(world.addSpawner({
      profile,
      count: 1,
      positions: [entry.spawn],
      routes: [entry.route],
      names: [entry.name],
      idPrefix: entry.idPrefix,
      faction: entry.faction ?? 'village',
      respawnDelay: entry.respawnDelay,
      leader: entry.leader ?? null
    }));
  }

  const companion = world.agents.find((agent) => agent.name === 'Pip') ?? null;

  return {
    world,
    hero,
    factions,
    blocks: BLOCKS,
    campfires: CAMPFIRES,
    spawners,
    companion,
    bounds,
    seed
  };
}

function pushOutOfBlocks(point, radius) {
  let x = point.x;
  let z = point.z;
  const y = point.y ?? 0;
  for (const block of BLOCKS) {
    const resolved = resolveCircleRectXZ({ x, y, z }, radius, block.rect);
    x = resolved.x;
    z = resolved.z;
  }
  for (const blocker of ROUND_BLOCKERS) {
    const dx = x - blocker.x;
    const dz = z - blocker.z;
    const gap = Math.hypot(dx, dz);
    const min = blocker.radius + radius;
    if (gap < min) {
      if (gap < 1e-6) {
        z = blocker.z + min;
      } else {
        x = blocker.x + (dx / gap) * min;
        z = blocker.z + (dz / gap) * min;
      }
    }
  }
  return { x, y, z };
}

function resolveHero(scenario) {
  const { hero, bounds } = scenario;
  let next = { x: hero.position.x, y: 0, z: hero.position.z };
  next = pushOutOfBlocks(next, HERO_RADIUS);
  next = clampToBounds(next, bounds);
  hero.position.x = next.x;
  hero.position.y = 0;
  hero.position.z = next.z;
}

function resetHero(scenario) {
  const { hero, world } = scenario;
  hero.position.x = HERO_SPAWN.x;
  hero.position.y = 0;
  hero.position.z = HERO_SPAWN.z;
  hero.yaw = HERO_SPAWN.yaw;
  hero.moveTarget = null;
  hero.respawnPending = false;
  hero.respawnTimer = 0;
  hero.stats.revive();
  world.emit('heroRespawned', { hero, time: world.time });
}

/** Order the hero to walk toward a point. Returns false while the hero is down. */
export function setHeroDestination(scenario, point) {
  const { hero, bounds } = scenario;
  if (!hero.stats.isAlive) return false;
  let target = clampToBounds({ x: point.x, y: 0, z: point.z }, bounds);
  target = pushOutOfBlocks(target, HERO_RADIUS);
  target = clampToBounds(target, bounds);
  hero.moveTarget = { x: target.x, z: target.z };
  scenario.world.emit('heroMoveOrder', { hero, target: hero.moveTarget, time: scenario.world.time });
  return true;
}

/**
 * Advance the scenario by dt. This moves the hero, updates the AI world and
 * keeps people out of houses and tents. Call it for both rendering and tests.
 */
export function stepScenario(scenario, dt) {
  const { world, hero } = scenario;

  if (hero.stats.isAlive) {
    hero.stats.update(dt);
    if (hero.moveTarget) {
      const dx = hero.moveTarget.x - hero.position.x;
      const dz = hero.moveTarget.z - hero.position.z;
      const gap = Math.hypot(dx, dz);
      if (gap > 0.06) {
        const step = Math.min(HERO_SPEED * dt, gap);
        hero.position.x += (dx / gap) * step;
        hero.position.z += (dz / gap) * step;
        hero.yaw = dampAngle(hero.yaw, Math.atan2(dx, dz), 14, dt);
      }
      resolveHero(scenario);
      if (Math.hypot(hero.moveTarget.x - hero.position.x, hero.moveTarget.z - hero.position.z) < 0.14) {
        hero.moveTarget = null;
      }
    }
  } else if (hero.respawnPending) {
    hero.respawnTimer -= dt;
    if (hero.respawnTimer <= 0) resetHero(scenario);
  }

  world.update(dt);

  // Keep AI people outside cover. (The core motor intentionally has no physics.)
  for (const agent of world.agents) {
    if (!agent.isAlive) continue;
    const beforeX = agent.position.x;
    const beforeZ = agent.position.z;
    const resolved = pushOutOfBlocks(agent.position, agent.motor.radius * 1.04);
    const bounded = clampToBounds(resolved, world.bounds);
    if (Math.abs(bounded.x - beforeX) > 1e-6 || Math.abs(bounded.z - beforeZ) > 1e-6) {
      agent.motor.position.x = bounded.x;
      agent.motor.position.z = bounded.z;
    }
  }
}

/** Small helper for tests and story text: every living agent as a tiny row. */
export function livingRoster(scenario) {
  return scenario.world.agents
    .filter((agent) => agent.isAlive)
    .map((agent) => ({
      name: agent.name,
      faction: agent.faction,
      state: agent.state,
      health: Math.round(agent.stats.health)
    }));
}
