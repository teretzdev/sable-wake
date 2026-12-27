// Builds a JSON fixture from the engine-free TypeScript data and rules so the C# port
// (unity/Breachline/Assets/Scripts/Core) can be checked against the web game numbers.
// Run: node scripts/export-unity-core-fixture.mjs
// Out: unity/Tools/CoreCheck/fixtures/ts-fixture.json

import { build } from 'esbuild';
import { mkdtempSync, mkdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { pathToFileURL } from 'node:url';

const root = path.resolve(import.meta.dirname, '..');
const outDir = mkdtempSync(path.join(tmpdir(), 'bl-ts-'));
await build({
  entryPoints: {
    raiddata: path.join(root, 'src/data/raid.ts'),
    raidrules: path.join(root, 'src/game/raid.ts'),
    camp: path.join(root, 'src/game/camp.ts'),
    clock: path.join(root, 'src/game/clock.ts'),
    world: path.join(root, 'src/data/world.ts'),
    jobs: path.join(root, 'src/data/jobs.ts'),
    shops: path.join(root, 'src/data/shops.ts'),
    lab: path.join(root, 'src/data/lab.ts'),
    town: path.join(root, 'src/data/town.ts'),
    heat: path.join(root, 'src/game/heat.ts'),
    nav: path.join(root, 'src/game/nav.ts'),
  },
  bundle: true,
  format: 'esm',
  platform: 'node',
  outdir: outDir,
  logLevel: 'silent',
});
const imp = (name) => import(pathToFileURL(path.join(outDir, name + '.js')).href);
const raidData = await imp('raiddata');
const raidRules = await imp('raidrules');
const world = await imp('world');
const clock = await imp('clock');
const jobs = await imp('jobs');
const campMod = await imp('camp');
const heatMod = await imp('heat');
const navMod = await imp('nav');

const r4 = (v) => Math.round(v * 10000) / 10000;
const samplePoints = [
  [0, 0], [-3, 5], [26.1, -35], [26.1, -20], [-29, 27.5], [-19, 28.5], [27, 23], [29, -22],
  [0, 36], [16, -50], [34, 48], [38, 0], [37.2, 0], [16, 36], [-38, -6], [-50, -46], [45, 45],
  [18.5, -22], [16, 23], [-32, 27], [-22, 28], [20, -10], [-30, -30], [10, -40], [26, -44],
];
const blocked = [];
for (const [x, z] of samplePoints) {
  for (const r of [0.45, 1.5]) {
    for (const mode of ['foot', 'mecha']) blocked.push([x, z, r, mode, raidData.raidBlocked(x, z, r, mode)]);
  }
}
const zones = samplePoints.map(([x, z]) => [x, z, raidData.raidZoneAt(x, z)]);
const canStandSamples = [
  [0, 0], [0, 5], [0, 9], [0, 11], [-2.5, 7.5], [-30, -30], [30, 30], [-53.5, 31.4], [-49.5, -18],
  [20, -20], [W(786), W2(594)], [45, -45], [-45, 45], [50, 30], [4.1, 27],
].map(([x, z]) => [x, z, world.canStand(x, z)]);

function W(mapX) { return (mapX - 800) * 0.1; }
function W2(mapY) { return (mapY - 560) * 0.1; }

const bSum = world.BUILDINGS.reduce((a, b) => a + b.x + b.z + b.w + b.d + b.h, 0);
const tSum = world.TREES.reduce((a, t) => a + t.x + t.z + t.s, 0);

const fixture = {
  raid: {
    lootCount: raidData.RAID_LOOT.length,
    lootCounts: raidData.RAID_LOOT.reduce((m, l) => { m[l.kind] = (m[l.kind] || 0) + 1; return m; }, {}),
    loot: raidData.RAID_LOOT.map((l) => [l.id, l.kind, l.x, l.z]),
    blockerCount: raidData.RAID_BLOCKERS.length,
    wallCount: raidData.RAID_WALLS.length,
    coverCount: raidData.RAID_COVER.length,
    aiCount: raidData.RAID_AI_SPAWNS.length,
    blocked,
    camBlocked: [
      [40, 30, 0.8], [40, 30, 2], [7, 28, 1.5], [7, 28, 4], [10, 36, 2], [10, 36, 6],
      [52, 52, 2], [52, 52, 9], [29, -22, 2], [29, -22, 4], [26.1, -40, 1], [0, 0, 1.5],
    ].map(([x, z, y]) => [x, z, y, raidData.raidCameraBlocked(x, z, y)]),
    zones,
    aiSpawns: raidData.RAID_AI_SPAWNS.map((a) => [a.id, a.size, a.x, a.z, a.route.length]),
  },
  world: {
    buildingCount: world.BUILDINGS.length,
    buildingSum: r4(bSum),
    firstBuilding: [r4(world.BUILDINGS[0].x), r4(world.BUILDINGS[0].z), r4(world.BUILDINGS[0].w), r4(world.BUILDINGS[0].h)],
    treeCount: world.TREES.length,
    treeSum: r4(tSum),
    canStandSamples,
  },
  clock: {
    mmss: [0, 0.5, 1, 1.75, 4.75, 1.75, 0.016, 299.983].map((m) => clock.formatMMSS(m)),
    dayClock: [0, 12.5, 35.99, 36, 71.5].map((e) => clock.formatDayClock(e)),
    dark: [0, 35.99, 36, 50].map((e) => clock.isDark(e)),
    nextStorm: [0, 30, 39, 70].map((e) => clock.nextStormWindow(e)),
    stormAt: ['modern', 'scifi', 'fantasy'].flatMap((z) =>
      [0, 33.99, 34, 35, 39.99, 40, 45.99, 46, 51.99, 52, 70].map((e) => [z, e, clock.stormWindowAt(z, e)]),
    ),
  },
  camp: {
    canBuildFresh: campMod.campCanBuild(campMod.createCampState()),
    crewMax: campMod.campCrewMax(),
  },
};

// Town law numbers (R8, R16, R19, R20, R22): guards, warrant, hazard and downed state.
fixture.law = {
  max: heatMod.HEAT_MAX,
  chaseAt: heatMod.HEAT_CHASE_AT,
  warrantAt: heatMod.HEAT_WARRANT_AT,
  warrantGameHours: heatMod.WARRANT_GAME_HOURS,
  warrantMinutes: r4(heatMod.WARRANT_MINUTES),
  coolMinutes: heatMod.HEAT_COOL_MINUTES,
  stealKey: heatMod.HEAT_STEAL_KEY,
  unstableCross: heatMod.HEAT_UNSTABLE_CROSS,
  timedCross: heatMod.HEAT_TIMED_CROSS,
  handoff: heatMod.HEAT_HANDOFF,
  catchRadius: heatMod.GUARD_CATCH_RADIUS,
  safeRadius: heatMod.SHOP_SAFE_RADIUS,
  speed: heatMod.GUARD_SPEED,
  patrolSpeed: heatMod.GUARD_PATROL_SPEED,
  linger: heatMod.GUARD_LINGER_SECONDS,
  fineRate: heatMod.HEAT_FINE_RATE,
  downedSeconds: clock.DOWNED_SECONDS,
  maxHealth: clock.MAX_HEALTH,
  hazardDps: clock.HAZARD_DPS,
  hazardRadius: clock.HAZARD_RADIUS,
  fallLoss: clock.FALL_CURRENCY_LOSS,
  // Guard paths (grid A*, line-of-sight smoothing): [fromX, fromZ, toX, toZ, path points].
  nav: [
    [2.42, 15.19, -0.2, -8.6],
    [2.5, 13, 2.5, 22],
    [-30, -30, 30, 30],
    [0, 5, world.LANDMARK_POS.shop.x, world.LANDMARK_POS.shop.z + 3],
    [-45, 0, 45, 0],
    [10, 30, 10, 30],
  ].map(([x, z, tx, tz]) => [x, z, tx, tz, navMod.findPath(x, z, tx, tz).map((p) => [r4(p.x), r4(p.z)])]),
};

// gateStatus needs the town gates; compute from the bundled town module.
const townData = await imp('town');
fixture.clock.gateStatus = townData.GATES.map((g) => ({
  id: g.id,
  at: [0, 0.5, 1.4, 5.9, 6, 12, 19.5, 24].map((e) => {
    const s = clock.gateStatus(g, e);
    return [s.open, r4(s.remaining), r4(s.nextIn)];
  }),
}));

const j = jobs.getJobs('modern', 1).map((x) => [x.id, x.gateId, x.reward]);
fixture.jobs = {
  rank: [0, 2, 3, 7, 8].map((n) => jobs.rankForJobs(n)),
  modernDay1: j,
  modernDay2: jobs.getJobs('modern', 2).map((x) => x.id),
};

fixture.rules = {
  heavyExit: [0, 119.9, 120, 239.9, 240, 299.9].map((t) => {
    const rs = raidRules.createRaidState('foot');
    rs.time = t;
    return [t, raidRules.heavyExitState(rs), raidRules.raidPhaseLabel(rs)];
  }),
  actionLootFoot: (() => {
    const rs = raidRules.createRaidState('foot');
    const l = raidData.RAID_LOOT.find((x) => x.kind === 'common');
    const a = raidRules.raidActionAt(rs, l.x, l.z);
    return a ? [a.kind, a.key, a.label, a.seconds, a.blocked ?? null] : null;
  })(),
  actionFuelFoot: (() => {
    const rs = raidRules.createRaidState('foot');
    const l = raidData.RAID_LOOT.find((x) => x.kind === 'fuel');
    const a = raidRules.raidActionAt(rs, l.x, l.z);
    return a ? [a.kind, a.key, a.label, a.seconds, a.blocked ?? null] : null;
  })(),
  actionHeavyClosed: (() => {
    const rs = raidRules.createRaidState('mecha');
    const a = raidRules.raidActionAt(rs, 0, 50);
    return a ? [a.kind, a.key, a.label, a.seconds, a.blocked ?? null] : null;
  })(),
  actionOldStart: (() => {
    const rs = raidRules.createRaidState('foot');
    const a = raidRules.raidActionAt(rs, 29, -22);
    return a ? [a.kind, a.key, a.label, a.seconds, a.blocked ?? null] : null;
  })(),
};

const outFile = path.join(root, 'unity/Tools/CoreCheck/fixtures/ts-fixture.json');
mkdirSync(path.dirname(outFile), { recursive: true });
writeFileSync(outFile, JSON.stringify(fixture, null, 1));
console.log('Wrote', path.relative(root, outFile));
console.log(JSON.stringify({
  loot: fixture.raid.lootCount,
  lootCounts: fixture.raid.lootCounts,
  blockers: fixture.raid.blockerCount,
  buildings: fixture.world.buildingCount,
  buildingSum: fixture.world.buildingSum,
  trees: fixture.world.treeCount,
  treeSum: fixture.world.treeSum,
  heavyExit: fixture.rules.heavyExit.map((r) => r[1]),
}));
