// Headless battle report: node examples/battle.mjs
// Shows what the AI core does in the tiny village scenario, with no renderer.

import { createScenario, stepScenario, setHeroDestination } from '../demo/scenario.js';

const scenario = createScenario({ seed: 2025 });
const { world, hero } = scenario;
const counts = {};
const hitsByFaction = { village: 0, raiders: 0 };
const statesSeen = new Set();
const lines = [];

const bump = (key) => { counts[key] = (counts[key] || 0) + 1; };

world.on('stateChanged', ({ agent, state }) => {
  statesSeen.add(state);
  bump(`state:${state}`);
  if (lines.length < 14 && ['flee', 'attack', 'follow', 'investigate'].includes(state)) {
    lines.push(`${world.time.toFixed(1).padStart(5)}s  ${agent.name} -> ${state}`);
  }
});
world.on('attackHit', ({ agent, target, mode, amount }) => {
  if (hitsByFaction[agent.faction] != null) hitsByFaction[agent.faction] += amount;
  bump(`hit:${mode}`);
  if (target === hero) lines.push(`${world.time.toFixed(1).padStart(5)}s  ${agent.name} hit Wren for ${amount.toFixed(0)}`);
});
world.on('died', ({ agent, source }) => {
  bump('deaths');
  lines.push(`${world.time.toFixed(1).padStart(5)}s  ${agent.name} fell${source?.name ? ` to ${source.name}` : ''}`);
});
world.on('respawned', ({ agent }) => {
  bump('respawns');
  if (lines.length < 24) lines.push(`${world.time.toFixed(1).padStart(5)}s  ${agent.name} is back on their feet`);
});
world.on('heroDied', () => lines.push(`${world.time.toFixed(1).padStart(5)}s  Wren is down`));
world.on('heroRespawned', () => lines.push(`${world.time.toFixed(1).padStart(5)}s  Wren is back`));

// Take the hero for a short walk, then leave them near the centre.
setHeroDestination(scenario, { x: -1.5, z: 2.2 });
for (let i = 0; i < 60 * 40; i++) {
  stepScenario(scenario, 1 / 60);
  if (i === 60 * 14) setHeroDestination(scenario, { x: 1.5, z: -0.8 });
}

const alive = world.agents.filter((a) => a.isAlive);
console.log('Verdant AI - headless tiny village report (40 simulated seconds)');
console.log('----------------------------------------------------------------');
console.log(`Seed ${scenario.seed}, time ${world.time.toFixed(1)}s`);
console.log(`Alive: ${alive.filter((a) => a.faction === 'village').length} village + hero(${hero.stats.isAlive ? 'up' : 'down'}), ${alive.filter((a) => a.faction === 'raiders').length} raiders`);
console.log(`Damage dealt: village ${hitsByFaction.village.toFixed(0)}, raiders ${hitsByFaction.raiders.toFixed(0)}`);
console.log(`Events: ${JSON.stringify(counts)}`);
console.log(`States seen: ${[...statesSeen].sort().join(', ')}`);
console.log('\nMoments:');
for (const line of lines.slice(0, 22)) console.log('  ' + line);
