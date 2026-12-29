// Export the engine-free raid, camp and net data as JSON for the Unity project (build order step 6).
// Run: ./node_modules/.bin/esbuild scripts/export-unity-data.ts --bundle --platform=node --format=esm --outfile=.ohmygame/export-unity-data.mjs && node .ohmygame/export-unity-data.mjs
// Output: Assets/StreamingAssets/data/*.json

import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  CAMP_GOALS,
  CAMP_KITS,
  GARAGE_COST,
  STARTER_STASH,
  STASH_LABEL,
} from '../src/data/camp';
import { FRIENDLY_FIRE, LOCATIONS, MAX_HUMANS, MODES, NET, TEAM_SIZE } from '../src/data/net';
import {
  LOOT_META,
  RAID_AI,
  RAID_COVER,
  RAID_DOORS,
  RAID_ENEMY_SPAWNS,
  RAID_EXITS,
  RAID_GATES,
  RAID_LOOT,
  RAID_OLD_MECHA,
  RAID_PROPS,
  RAID_REACTOR,
  RAID_SPAWNS_FOOT,
  RAID_SPAWNS_MECHA,
  RAID_VENTS,
  RAID_WALLS,
  RAID_ZONES,
} from '../src/data/raid';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const outDir = join(root, 'Assets', 'StreamingAssets', 'data');
mkdirSync(outDir, { recursive: true });

function write(name: string, value: unknown): void {
  const file = join(outDir, name);
  writeFileSync(file, JSON.stringify(value, null, 1) + '\n', 'utf8');
  console.log(`wrote ${name} (${JSON.stringify(value).length} bytes)`);
}

write('raid-config.json', {
  props: RAID_PROPS,
  ai: RAID_AI,
  oldMecha: RAID_OLD_MECHA,
  reactor: RAID_REACTOR,
});

write('raid-map.json', {
  walls: RAID_WALLS,
  doors: RAID_DOORS,
  gates: RAID_GATES,
  vents: RAID_VENTS,
  cover: RAID_COVER,
  zones: RAID_ZONES,
  exits: RAID_EXITS,
  spawnsFoot: RAID_SPAWNS_FOOT,
  spawnsMecha: RAID_SPAWNS_MECHA,
});

const lootMeta = Object.keys(LOOT_META).map((kind) => {
  const m = LOOT_META[kind as keyof typeof LOOT_META];
  return { kind, name: m.name, bag: m.bag };
});
write('raid-loot.json', { loot: RAID_LOOT, meta: lootMeta, enemySpawns: RAID_ENEMY_SPAWNS });

write('camp.json', {
  kits: CAMP_KITS,
  goals: CAMP_GOALS,
  garageCost: GARAGE_COST,
  starterStash: STARTER_STASH,
  stashLabel: Object.keys(STASH_LABEL).map((k) => ({ key: k, label: STASH_LABEL[k as keyof typeof STASH_LABEL] })),
});

write('net.json', {
  modes: MODES,
  locations: LOCATIONS,
  net: NET,
  teamSize: TEAM_SIZE,
  maxHumans: MAX_HUMANS,
  friendlyFire: FRIENDLY_FIRE,
});
