// Sparring ring and straw dummy for the weapon Armory.
// Each Armory weapon gets real combat numbers, and two chosen testers fight
// as ordinary AI agents in a small AIWorld: real hits, crit stuns, death and
// weapon drop come from the same core rules the village battle uses. This file
// also holds the dummy world and the per-round summary helpers for the panel.

import { AIWorld, FactionRegistry, createProfile } from '../src/index.js';

// Where the ring sits: the open raider-camp dust patch, clear of tents,
// the campfire and the Armory rows.
export const SPAR_CENTER = { x: 7.9, z: 0.0 };
export const SPAR_RING_RADIUS = 2.35;
export const SPAR_BOUNDS = { minX: 5.6, maxX: 10.2, minZ: -3.4, maxZ: 3.4 };
// Staggered corner to corner so both fighters stay readable on screen. Both
// marks sit inside the painted ring, so ranged fighters that hold their spot
// do not stand on the ring line.
export const SPAR_SPOTS = [
  { x: 7.15, z: 1.9, yaw: Math.atan2(1.5, -3.8) },
  { x: 8.65, z: -1.9, yaw: Math.atan2(-1.5, 3.8) }
];

// `style`: 'melee' swings in reach, 'ranged' fires a shotgun, 'thrown' hurls
// an axe (melee rules with a long reach so the hurl animation plays).
// damage and range are the untweaked numbers; critical hits deal x1.5.
export const SPAR_WEAPONS = {
  sword: { style: 'melee', damage: 14, range: 2.0, cooldown: 0.85, windup: 0.28, critChance: 0.15, accuracy: 1, maxHealth: 105, note: 'Fast one-handed blade' },
  greatsword: { style: 'melee', damage: 24, range: 2.6, cooldown: 1.45, windup: 0.42, critChance: 0.16, accuracy: 1, maxHealth: 120, note: 'Long two-handed reach' },
  maul: { style: 'melee', damage: 30, range: 2.5, cooldown: 1.8, windup: 0.5, critChance: 0.25, accuracy: 1, maxHealth: 125, note: 'Slow heavy smash' },
  flail: { style: 'melee', damage: 18, range: 2.25, cooldown: 1.05, windup: 0.3, critChance: 0.15, accuracy: 1, maxHealth: 110, note: 'Swings around a guard' },
  knuckles: { style: 'melee', damage: 8, range: 1.15, cooldown: 0.42, windup: 0.16, critChance: 0.12, accuracy: 1, maxHealth: 115, note: 'Short reach, fast jabs' },
  bottle: { style: 'melee', damage: 10, range: 1.35, cooldown: 0.6, windup: 0.2, critChance: 0.18, accuracy: 1, maxHealth: 90, note: 'Short reach, sharp crits' },
  shotgun: { style: 'ranged', damage: 26, range: 7.5, preferredRange: 4.4, tolerance: 0.9, cooldown: 1.35, windup: 0.3, critChance: 0.14, accuracy: 0.9, maxHealth: 95, note: 'Hits hard from range' },
  hatchet: { style: 'melee', damage: 12, range: 1.7, cooldown: 0.7, windup: 0.22, critChance: 0.12, accuracy: 1, maxHealth: 95, note: 'Quick light axe' },
  throwAxe: { style: 'thrown', damage: 20, range: 6.0, cooldown: 1.25, windup: 0.28, travel: 0.3, critChance: 0.16, accuracy: 0.9, maxHealth: 90, note: 'Thrown from range' },
  broadAxe: { style: 'melee', damage: 20, range: 2.3, cooldown: 1.3, windup: 0.4, critChance: 0.18, accuracy: 1, maxHealth: 115, note: 'Wide heavy cleave' }
};

function buildProfile(stats) {
  const ranged = stats.style === 'ranged';
  return createProfile({
    name: 'Armory Tester',
    stats: { maxHealth: stats.maxHealth, armor: 0, regenPerSecond: 0, regenDelay: 99 },
    senses: {
      visionRange: 22,
      visionAngleDegrees: 170,
      proximityRange: 2.6,
      hearingRange: 0,
      memorySeconds: 8,
      scanInterval: 0.05,
      requireLineOfSight: false,
      targetPreference: 'nearest'
    },
    movement: { walkSpeed: 1.9, runSpeed: 4.6, turnSpeed: 12, radius: 0.34 },
    combat: {
      melee: ranged
        ? { enabled: false }
        : { enabled: true, damage: stats.damage, range: stats.range, cooldown: stats.cooldown, windup: stats.windup, travelTime: stats.travel ?? 0, accuracy: stats.accuracy, noiseLoudness: 0.05 },
      ranged: ranged
        ? { enabled: true, damage: stats.damage, range: stats.range, cooldown: stats.cooldown, windup: stats.windup, accuracy: stats.accuracy, noiseLoudness: 0.9 }
        : { enabled: false },
      preferredRange: stats.preferredRange ?? 0,
      attackTolerance: stats.tolerance ?? 0.6,
      strafeWhileAttacking: false,
      facingToleranceDegrees: ranged ? 150 : 180,
      critChance: stats.critChance,
      critMultiplier: 1.5,
      damageVariance: 0
    },
    behavior: {
      type: 'custom',
      canAttack: true,
      retaliate: true,
      chase: true,
      leashRadius: 0,
      flee: false,
      followLeader: false,
      investigateNoises: false,
      returnHome: false,
      patrolRoute: null,
      forceTargetDuration: 10
    }
  });
}

/**
 * Build a fresh two-person sparring world. Returns { world, fighters } where
 * each fighter is { weapon, stats, agent }.
 */
export function createSparringWorld(weaponA, weaponB, { seed = 1, names = null } = {}) {
  const statsA = SPAR_WEAPONS[weaponA];
  const statsB = SPAR_WEAPONS[weaponB];
  if (!statsA || !statsB) throw new Error('Unknown sparring weapon');

  const factions = new FactionRegistry()
    .define('sparA', { name: 'Left corner', color: '#57d6b3' })
    .define('sparB', { name: 'Right corner', color: '#f07f56' })
    .setHostile('sparA', 'sparB');

  const world = new AIWorld({ factions, bounds: SPAR_BOUNDS, seed });

  // Critical hits stun for a moment, the same rule the village uses.
  world.on('attackHit', (event) => {
    const target = event.target;
    if (!event.critical || !target || typeof target.stun !== 'function' || !target.isAlive) return;
    target.stun(0.85);
  });

  const make = (weapon, stats, faction, spot, index) => world.spawn(buildProfile(stats), {
    position: { x: spot.x, y: 0, z: spot.z },
    yaw: spot.yaw,
    faction,
    name: names?.[index] ?? 'Tester'
  });

  const agentA = make(weaponA, statsA, 'sparA', SPAR_SPOTS[0], 0);
  const agentB = make(weaponB, statsB, 'sparB', SPAR_SPOTS[1], 1);

  return {
    world,
    fighters: [
      { weapon: weaponA, stats: statsA, agent: agentA },
      { weapon: weaponB, stats: statsB, agent: agentB }
    ]
  };
}

// Short series: the first weapon to this many round wins takes a watched
// series. Single rounds stay the default.
export const SERIES_WINS = 3;

/**
 * Side that has reached the series target, or null while the series goes on.
 * wins is [left, right] and target is the number of round wins needed.
 */
export function seriesWinner(wins, target = SERIES_WINS) {
  if (!Array.isArray(wins) || wins.length !== 2) return null;
  if (wins[0] >= target) return 0;
  if (wins[1] >= target) return 1;
  return null;
}

// Fight-all matrix: every unordered pair of Armory weapons fights a set number
// of rounds with real combat rules, stepped directly with no rendering.
export const MATRIX_RUNS = 20;
export const MATRIX_MAX_SECONDS = 60;

/**
 * Run every unordered weapon pair headlessly. Each pair fights `runs` rounds
 * with seeds 1..runs, and each round stops on the first death or after
 * `maxSeconds` of sim time. Returns { runs, weapons, cells } where each cell
 * is { a, b, fights, winsA, winsB, winRateA, winRateB, avgTime }.
 * a is the row weapon and b is the column weapon in the matrix.
 */
export function runFightMatrix({ weapons = Object.keys(SPAR_WEAPONS), runs = MATRIX_RUNS, maxSeconds = MATRIX_MAX_SECONDS } = {}) {
  for (const weapon of weapons) {
    if (!SPAR_WEAPONS[weapon]) throw new Error('Unknown matrix weapon');
  }
  const cells = [];
  const maxSteps = Math.round(maxSeconds * 60);
  for (let i = 0; i < weapons.length; i++) {
    for (let j = i + 1; j < weapons.length; j++) {
      const a = weapons[i];
      const b = weapons[j];
      let winsA = 0;
      let winsB = 0;
      let totalTime = 0;
      let fights = 0;
      for (let seed = 1; seed <= runs; seed++) {
        const { world, fighters } = createSparringWorld(a, b, { seed });
        let winner = null;
        world.on('died', (event) => {
          if (winner != null) return;
          winner = event.agent === fighters[0].agent ? 1 : 0;
        });
        let steps = 0;
        while (winner == null && steps < maxSteps) {
          world.update(1 / 60);
          steps++;
        }
        if (winner == null) continue;
        const time = steps / 60;
        fights++;
        totalTime += time;
        if (winner === 0) winsA++;
        else winsB++;
      }
      cells.push({
        a,
        b,
        fights,
        winsA,
        winsB,
        winRateA: fights > 0 ? winsA / fights : 0,
        winRateB: fights > 0 ? winsB / fights : 0,
        avgTime: fights > 0 ? totalTime / fights : 0
      });
    }
  }
  return { runs, weapons: [...weapons], cells };
}

/**
 * Per-weapon totals over a fight-matrix result: total fights, wins, overall
 * win rate, and the best and worst matchup. Each matchup entry is
 * { opponent, wins, fights, winRate }. The list is sorted by win rate (best
 * first); ties keep the matrix weapon order. Weapons with no finished fights
 * have winRate 0 and null matchup entries.
 */
export function summarizeFightMatrix(result) {
  const weapons = result.weapons ?? [];
  return weapons.map((weapon, order) => {
    let fights = 0;
    let wins = 0;
    let best = null;
    let worst = null;
    for (const cell of result.cells ?? []) {
      let ownWins;
      let opponent;
      if (cell.a === weapon) {
        ownWins = cell.winsA;
        opponent = cell.b;
      } else if (cell.b === weapon) {
        ownWins = cell.winsB;
        opponent = cell.a;
      } else {
        continue;
      }
      if (cell.fights <= 0) continue;
      fights += cell.fights;
      wins += ownWins;
      const entry = { opponent, wins: ownWins, fights: cell.fights, winRate: ownWins / cell.fights };
      if (!best || entry.winRate > best.winRate) best = entry;
      if (!worst || entry.winRate < worst.winRate) worst = entry;
    }
    return {
      weapon,
      fights,
      wins,
      losses: fights - wins,
      winRate: fights > 0 ? wins / fights : 0,
      best,
      worst,
      order
    };
  })
    .sort((x, y) => y.winRate - x.winRate || x.order - y.order)
    .map(({ order, ...row }) => row);
}

/** CSV text for a fight-matrix result: one row per weapon pair. */
export function matrixToCsv(result) {
  const lines = ['row_weapon,column_weapon,fights,wins_row,wins_column,row_win_percent,column_win_percent,avg_round_seconds'];
  for (const cell of result.cells ?? []) {
    lines.push([
      cell.a,
      cell.b,
      cell.fights,
      cell.winsA,
      cell.winsB,
      (cell.winRateA * 100).toFixed(1),
      (cell.winRateB * 100).toFixed(1),
      cell.avgTime.toFixed(2)
    ].join(','));
  }
  return `${lines.join('\n')}\n`;
}

// Weapon cup: a knockout bracket for all ten Armory weapons. Each match is a
// short series (first to CUP_MATCH_WINS round wins, at most CUP_MAX_FIGHTS
// fights). Seeds follow the weapon order: the lowest four seeds play in, and
// the winners join seeds 1 to 6 in the quarterfinals.
export const CUP_ROUND_NAMES = ['Play-in', 'Quarterfinals', 'Semifinals', 'Final'];
export const CUP_MATCH_WINS = 3;
export const CUP_MAX_FIGHTS = 7;

function runCupMatch(a, b, { matchWins, maxFights, maxSeconds }) {
  let winsA = 0;
  let winsB = 0;
  let fights = 0;
  let totalTime = 0;
  let healthA = 0;
  let healthB = 0;
  const maxSteps = Math.round(maxSeconds * 60);
  for (let seed = 1; seed <= maxFights; seed++) {
    const { world, fighters } = createSparringWorld(a, b, { seed });
    let winner = null;
    world.on('died', (event) => {
      if (winner != null) return;
      winner = event.agent === fighters[0].agent ? 0 : 1;
    });
    let steps = 0;
    while (winner == null && steps < maxSteps) {
      world.update(1 / 60);
      steps++;
    }
    fights++;
    totalTime += steps / 60;
    // Health left after each fight breaks a tie on time-outs.
    healthA += Math.max(0, fighters[0].agent.stats.health);
    healthB += Math.max(0, fighters[1].agent.stats.health);
    if (winner === 0) winsA++;
    else if (winner === 1) winsB++;
    if (winsA >= matchWins || winsB >= matchWins) break;
  }
  let winner;
  if (winsA !== winsB) winner = winsA > winsB ? a : b;
  else if (healthA !== healthB) winner = healthA > healthB ? a : b;
  else winner = a;
  return {
    a,
    b,
    winsA,
    winsB,
    fights,
    avgTime: fights > 0 ? totalTime / fights : 0,
    winner,
    winnerSide: winner === a ? 0 : 1
  };
}

/**
 * Run the ten-weapon knockout cup headlessly. Returns
 * { weapons, matchWins, maxFights, rounds, matches, champion } where rounds is
 * [{ name, matches }] from the play-in to the final, and champion is the
 * weapon key that won the final.
 */
export function runTournament({
  weapons = Object.keys(SPAR_WEAPONS),
  matchWins = CUP_MATCH_WINS,
  maxFights = CUP_MAX_FIGHTS,
  maxSeconds = MATRIX_MAX_SECONDS
} = {}) {
  if (!Array.isArray(weapons) || weapons.length !== 10) throw new Error('The cup needs ten weapons');
  if (new Set(weapons).size !== weapons.length) throw new Error('The cup needs ten different weapons');
  for (const weapon of weapons) {
    if (!SPAR_WEAPONS[weapon]) throw new Error('Unknown cup weapon');
  }
  const [s1, s2, s3, s4, s5, s6, s7, s8, s9, s10] = weapons;
  const opts = { matchWins, maxFights, maxSeconds };

  const playInA = runCupMatch(s7, s10, opts);
  const playInB = runCupMatch(s8, s9, opts);
  const qf1 = runCupMatch(s1, playInB.winner, opts);
  const qf2 = runCupMatch(s4, s5, opts);
  const qf3 = runCupMatch(s3, s6, opts);
  const qf4 = runCupMatch(s2, playInA.winner, opts);
  const sf1 = runCupMatch(qf1.winner, qf2.winner, opts);
  const sf2 = runCupMatch(qf3.winner, qf4.winner, opts);
  const final = runCupMatch(sf1.winner, sf2.winner, opts);

  const rounds = [
    { name: CUP_ROUND_NAMES[0], matches: [playInA, playInB] },
    { name: CUP_ROUND_NAMES[1], matches: [qf1, qf2, qf3, qf4] },
    { name: CUP_ROUND_NAMES[2], matches: [sf1, sf2] },
    { name: CUP_ROUND_NAMES[3], matches: [final] }
  ];
  return {
    weapons: [...weapons],
    matchWins,
    maxFights,
    rounds,
    matches: rounds.flatMap((round) => round.matches),
    champion: final.winner
  };
}

/**
 * Round bookkeeping for the Armory sparring panel. Call beginRound when a round
 * starts: it remembers each fighter's running totals. Then call summarizeRound
 * once the tick that ended the round has run, so the killing blow is counted.
 */
export function beginRound(fighters) {
  for (const f of fighters) {
    f.roundStart = { hits: f.hits ?? 0, dealt: f.dealt ?? 0, crits: f.crits ?? 0 };
  }
}

/** Per-round stats and the winner for the round summary panel. */
export function summarizeRound(fighters, { round, winnerSide, winnerLabel }) {
  return {
    round,
    winnerSide,
    winnerLabel,
    fighters: fighters.map((f, index) => {
      const side = f.side ?? index;
      const start = f.roundStart ?? { hits: 0, dealt: 0, crits: 0 };
      return {
        side,
        label: f.tester?.spec?.label ?? f.weapon,
        damage: f.stats.damage,
        range: f.stats.range,
        hits: (f.hits ?? 0) - start.hits,
        crits: (f.crits ?? 0) - start.crits,
        dealt: (f.dealt ?? 0) - start.dealt,
        won: side === winnerSide
      };
    })
  };
}

// ------------------------------------------------------------- straw dummy

// A straw dummy target for the Armory: one tester attacks it with real combat
// rules while it stands still. Crits stun it, 0 hp knocks it flat, and a reset
// brings a fresh dummy back up. The same profile and rules serve every weapon.
export const DUMMY_MAX_HEALTH = 120;
export const DUMMY_CRIT_STUN = 0.85;

/** Distance between tester and dummy for a weapon: close enough to reach. */
export function dummyGap(weapon) {
  const stats = SPAR_WEAPONS[weapon];
  if (!stats) throw new Error('Unknown dummy weapon');
  if (stats.style === 'ranged') return 2.8;
  if (stats.style === 'thrown') return 3.2;
  return Math.min(1.85, Math.max(0.9, stats.range * 0.72));
}

function buildDummyProfile() {
  return createProfile({
    name: 'Straw Dummy',
    stats: { maxHealth: DUMMY_MAX_HEALTH, armor: 0, regenPerSecond: 0, regenDelay: 99 },
    senses: {
      visionRange: 0.4,
      visionAngleDegrees: 20,
      proximityRange: 0.2,
      hearingRange: 0,
      memorySeconds: 0.2,
      scanInterval: 1,
      requireLineOfSight: false,
      targetPreference: 'nearest'
    },
    movement: { walkSpeed: 0, runSpeed: 0, turnSpeed: 0, radius: 0.3 },
    combat: { melee: { enabled: false }, ranged: { enabled: false }, critChance: 0, damageVariance: 0 },
    behavior: {
      type: 'custom',
      canAttack: false,
      retaliate: false,
      chase: false,
      leashRadius: 0,
      flee: false,
      followLeader: false,
      investigateNoises: false,
      returnHome: false,
      patrolRoute: null,
      forceTargetDuration: 0
    }
  });
}

/**
 * Build a straw-dummy world for one Armory weapon. Returns
 * { world, weapon, stats, gap, agent, dummy, dummySpawn }. The tester stands
 * still at its mark and attacks the passive dummy; crits stun it for 0.85 s.
 */
export function createDummyWorld(weapon, { seed = 1, tester = null, dummy = null } = {}) {
  const stats = SPAR_WEAPONS[weapon];
  if (!stats) throw new Error('Unknown dummy weapon');
  const gap = dummyGap(weapon);
  const testerSpot = { x: 0, z: 0, yaw: 0, ...(tester ?? {}) };
  const dummySpot = { x: 0, z: gap, yaw: Math.PI, ...(dummy ?? {}) };

  const factions = new FactionRegistry()
    .define('tester', { name: 'Tester', color: '#57d6b3' })
    .define('dummy', { name: 'Straw Dummy', color: '#e8bd65' })
    .setHostile('tester', 'dummy');
  // Neither side moves, so the arena bounds never matter.
  const world = new AIWorld({ factions, bounds: { minX: -40, maxX: 40, minZ: -40, maxZ: 40 }, seed });

  // Critical hits stun for a moment, the same rule the village uses.
  world.on('attackHit', (event) => {
    const target = event.target;
    if (!event.critical || !target || typeof target.stun !== 'function' || !target.isAlive) return;
    target.stun(DUMMY_CRIT_STUN);
  });

  // A tester is the sparring fighter with its feet planted: no walking, so
  // the distance to the dummy stays fixed for every weapon.
  const testerProfile = buildProfile(stats);
  testerProfile.movement.walkSpeed = 0;
  testerProfile.movement.runSpeed = 0;
  const testerAgent = world.spawn(testerProfile, {
    position: { x: testerSpot.x, y: 0, z: testerSpot.z },
    yaw: testerSpot.yaw,
    faction: 'tester',
    name: 'Tester'
  });
  const dummyAgent = world.spawn(buildDummyProfile(), {
    position: { x: dummySpot.x, y: 0, z: dummySpot.z },
    yaw: dummySpot.yaw,
    faction: 'dummy',
    name: 'Straw Dummy'
  });

  return {
    world,
    weapon,
    stats,
    gap,
    agent: testerAgent,
    dummy: dummyAgent,
    dummySpawn: { x: dummySpot.x, z: dummySpot.z, yaw: dummySpot.yaw }
  };
}
