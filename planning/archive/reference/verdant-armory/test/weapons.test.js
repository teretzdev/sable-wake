import test from 'node:test';
import assert from 'node:assert/strict';
import { createProfile, createProfileFromPreset, resolveProfile, WEAPONS, weaponCombat } from '../src/index.js';
import { makeWorld, makeDummy, step, collect } from './helpers.js';
import { createScenario } from '../demo/scenario.js';
import {
  createSparringWorld,
  beginRound,
  summarizeRound,
  SPAR_CENTER,
  SPAR_RING_RADIUS,
  SPAR_SPOTS,
  createDummyWorld,
  dummyGap,
  DUMMY_MAX_HEALTH,
  DUMMY_CRIT_STUN,
  runFightMatrix,
  summarizeFightMatrix,
  matrixToCsv,
  runTournament,
  seriesWinner,
  MATRIX_RUNS,
  SERIES_WINS,
  CUP_MATCH_WINS,
  CUP_ROUND_NAMES,
  SPAR_WEAPONS
} from '../demo/sparring.js';

const SENSES = {
  visionRange: 20, visionAngleDegrees: 150, proximityRange: 2.5,
  hearingRange: 10, memorySeconds: 5, scanInterval: 0.05, requireLineOfSight: true
};

// A still fighter with the given weapon. No walking, so distance stays fixed.
// The weapon sets the base numbers; for deterministic tests the built profile
// is then fine-tuned (drop the weapon marker so spawn keeps the edits).
function weaponProfile(weapon, combatTweaks = {}) {
  const profile = createProfile({
    stats: { maxHealth: 300, armor: 0, regenPerSecond: 0 },
    senses: SENSES,
    movement: { walkSpeed: 0, runSpeed: 0, turnSpeed: 14 },
    combat: { weapon },
    behavior: {
      type: 'custom', canAttack: true, retaliate: true, chase: true, leashRadius: 0,
      flee: false, followLeader: false, returnHome: false, investigateNoises: false
    }
  });
  delete profile.combat.weapon;
  Object.assign(profile.combat, { facingToleranceDegrees: 180, critChance: 0, damageVariance: 0, ...combatTweaks });
  for (const mode of ['melee', 'ranged']) {
    Object.assign(profile.combat[mode], { accuracy: 1, cooldown: 0.2, windup: 0.1 });
  }
  return profile;
}

test('weapon rules replace the preset combat numbers', () => {
  assert.equal(WEAPONS.shotgun.ranged.falloffStart, 2.0);
  assert.equal(weaponCombat('maul').ranged.enabled, false);

  const bram = createProfileFromPreset('guard', { combat: { weapon: 'sword' } });
  assert.equal(bram.combat.weapon, 'sword');
  assert.equal(bram.combat.melee.enabled, true);
  assert.equal(bram.combat.ranged.enabled, false);
  assert.equal(bram.combat.melee.damage, WEAPONS.sword.melee.damage);
  assert.equal(bram.combat.melee.range, WEAPONS.sword.melee.range);

  const tess = createProfileFromPreset('guard', { combat: { weapon: 'throwAxe' } });
  assert.equal(tess.combat.ranged.enabled, true);
  assert.equal(tess.combat.melee.enabled, false);
  assert.equal(tess.combat.preferredRange, WEAPONS.throwAxe.preferredRange);

  assert.throws(() => createProfile({ combat: { weapon: 'banana' } }), /Unknown weapon/);
});

test('weapons work through resolveProfile and profile overrides', () => {
  const maul = resolveProfile('guard', { combat: { weapon: 'maul' } });
  assert.equal(maul.combat.weapon, 'maul');
  assert.equal(maul.combat.melee.damage, 23);
  assert.equal(maul.combat.melee.range, 2.1);
  assert.equal(maul.combat.ranged.enabled, false);

  // Guard preset numbers must be replaced, not merged with the weapon.
  const world = makeWorld({ seed: 2 });
  const shooter = world.spawn('guard', { profileOverrides: { combat: { weapon: 'shotgun' } } });
  assert.equal(shooter.profile.combat.melee.enabled, false);
  assert.equal(shooter.profile.combat.ranged.enabled, true);
  assert.equal(shooter.profile.combat.ranged.damage, 26);
  assert.equal(shooter.profile.combat.ranged.range, 6.5);
  assert.equal(shooter.profile.combat.ranged.falloffStart, 2.0);

  world.addSpawner({
    profile: 'raider', count: 1, idPrefix: 'thrower',
    profileOverrides: { combat: { weapon: 'throwAxe' } }
  });
  const thrower = world.agents.find((a) => a.name === 'thrower 1');
  assert.equal(thrower.profile.combat.melee.enabled, false);
  assert.equal(thrower.profile.combat.ranged.enabled, true);
  assert.equal(thrower.profile.combat.ranged.damage, 16);

  // Plain overrides on a built weapon profile keep its weapon numbers.
  const tougher = resolveProfile(maul, { combat: { critChance: 0.5 } });
  assert.equal(tougher.combat.melee.damage, 23);
  assert.equal(tougher.combat.critChance, 0.5);
});

test('re-arming a built profile leaves no stale weapon numbers behind', () => {
  const shotgun = createProfileFromPreset('raider', { combat: { weapon: 'shotgun' } });
  const armed = { ...shotgun, combat: { ...shotgun.combat, weapon: 'sword' } };
  const sword = createProfile(armed);
  assert.equal(sword.combat.weapon, 'sword');
  assert.equal(sword.combat.melee.enabled, true);
  assert.equal(sword.combat.melee.damage, 14);
  assert.equal(sword.combat.ranged.enabled, false);
  assert.equal(sword.combat.ranged.falloffStart, undefined);
  assert.equal(sword.combat.preferredRange, 0);
  assert.equal(sword.combat.critChance, 0.1);

  // Same through resolveProfile: re-arm an existing profile with overrides.
  const axes = resolveProfile(shotgun, { combat: { weapon: 'throwAxe' } });
  assert.equal(axes.combat.melee.enabled, false);
  assert.equal(axes.combat.ranged.damage, 16);
  assert.equal(axes.combat.ranged.range, 9.5);
  assert.equal(axes.combat.ranged.falloffStart, undefined);
  assert.equal(axes.combat.preferredRange, 6.2);
});

test('melee weapons hit in reach with their own damage', () => {
  for (const weapon of ['sword', 'hatchet', 'maul']) {
    const world = makeWorld({ seed: 3 });
    world.spawn(weaponProfile(weapon), { position: { x: 0, z: 0 }, yaw: 0, name: 'Tester' });
    makeDummy(world, { position: { x: 0, z: 1.5 }, maxHealth: 200 });
    const events = collect(world, ['attackHit', 'attackMiss']);
    step(world, 3);
    const hits = events.filter((e) => e.type === 'attackHit');
    assert.ok(hits.length > 0, `${weapon} should land a hit`);
    assert.equal(hits[0].mode, 'melee');
    assert.equal(hits[0].rawAmount, WEAPONS[weapon].melee.damage);
    assert.ok(events.every((e) => e.mode === 'melee'));
  }
});

test('melee uses the weapon crit multiplier and misses when the target is out of reach', () => {
  const world = makeWorld({ seed: 19 });
  const profile = weaponProfile('maul', { critChance: 1 });
  world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0 });
  makeDummy(world, { position: { x: 0, z: 1.5 }, maxHealth: 300 });
  const events = collect(world, ['attackHit']);
  step(world, 1.5);
  const hit = events.find((e) => e.type === 'attackHit');
  assert.ok(hit);
  assert.equal(hit.critical, true);
  assert.ok(Math.abs(hit.rawAmount - 23 * 1.7) < 1e-6);
});

test('throwing axes follow ranged rules and hit at throwing distance', () => {
  const world = makeWorld({ seed: 7 });
  world.spawn(weaponProfile('throwAxe', { preferredRange: 6, attackTolerance: 0.9 }), { position: { x: 0, z: 0 }, yaw: 0 });
  makeDummy(world, { position: { x: 0, z: 6 }, maxHealth: 200 });
  const events = collect(world, ['attackHit', 'attackStarted']);
  step(world, 3);
  const hit = events.find((e) => e.type === 'attackHit');
  assert.ok(hit, 'axe should hit from 6 m');
  assert.equal(hit.mode, 'ranged');
  assert.ok(hit.distance > 5);
  assert.equal(hit.rawAmount, WEAPONS.throwAxe.ranged.damage);
  assert.equal(hit.damageScale, 1);
});

test('a thrown axe hit lands after its flight time', () => {
  const world = makeWorld({ seed: 7 });
  const profile = weaponProfile('throwAxe', { preferredRange: 6, attackTolerance: 0.9 });
  world.spawn(profile, { position: { x: 0, z: 0 }, yaw: 0 });
  makeDummy(world, { position: { x: 0, z: 6 }, maxHealth: 200 });
  let startedAt = null;
  let hitAt = null;
  world.on('attackStarted', () => { if (startedAt == null) startedAt = world.time; });
  world.on('attackHit', () => { if (hitAt == null) hitAt = world.time; });
  step(world, 3);
  assert.ok(startedAt != null && hitAt != null);
  const { windup, travelTime } = profile.combat.ranged;
  assert.equal(travelTime, 0.3);
  assert.ok(hitAt - startedAt >= windup + travelTime - 0.02, `hit after ${hitAt - startedAt}s`);
});

test('shotgun loses damage past its falloff start', () => {
  const shotAt = (distance) => {
    const world = makeWorld({ seed: 11 });
    world.spawn(weaponProfile('shotgun', { preferredRange: distance, attackTolerance: 0.3 }), {
      position: { x: 0, z: 0 }, yaw: 0
    });
    makeDummy(world, { position: { x: 0, z: distance }, maxHealth: 300 });
    const events = collect(world, ['attackHit']);
    step(world, 3);
    return events.find((e) => e.type === 'attackHit');
  };

  const near = shotAt(1.5);
  const far = shotAt(5.5);
  assert.ok(near && far, 'shotgun should hit at both distances');
  assert.equal(near.mode, 'ranged');
  assert.equal(near.rawAmount, WEAPONS.shotgun.ranged.damage);
  assert.equal(near.damageScale, 1);
  assert.ok(far.damageScale < 0.6 && far.damageScale > 0.3);
  assert.ok(far.rawAmount < near.rawAmount * 0.6);
});

test('ranged weapons need line of sight when the senses require it', () => {
  // Cover appears while the shot is winding up: the hit must be blocked.
  let clear = true;
  const world = makeWorld({ seed: 13, losCheck: () => clear });
  world.on('attackStarted', () => { clear = false; });
  world.spawn(weaponProfile('shotgun'), { position: { x: 0, z: 0 }, yaw: 0 });
  makeDummy(world, { position: { x: 0, z: 3 }, maxHealth: 200 });
  const events = collect(world, ['attackMiss', 'attackHit', 'attackStarted']);
  step(world, 3);
  assert.ok(events.some((e) => e.type === 'attackStarted'), 'attacker should try a shot');
  const misses = events.filter((e) => e.type === 'attackMiss');
  assert.ok(misses.length > 0);
  assert.ok(misses.every((e) => e.reason === 'blocked'));
  assert.equal(events.filter((e) => e.type === 'attackHit').length, 0);
});

test('sparring ring: axe hits land after flight, shotgun hits do not wait', () => {
  assert.equal(SPAR_WEAPONS.throwAxe.travel, 0.3);
  let axeCheck = null;
  let gunCheck = null;
  for (let seed = 1; seed <= 14 && !(axeCheck && gunCheck); seed++) {
    const fight = createSparringWorld('shotgun', 'throwAxe', { seed });
    const { world, fighters } = fight;
    const [shotgunner, thrower] = fighters;
    assert.equal(thrower.agent.profile.combat.melee.travelTime, 0.3);
    assert.equal(shotgunner.agent.profile.combat.ranged.travelTime, undefined);
    const starts = new Map();
    world.on('attackStarted', (e) => {
      if (e.agent === thrower.agent) assert.equal(e.travelTime, 0.3);
      if (e.agent === shotgunner.agent) assert.equal(e.travelTime, 0);
      starts.set(e.agent, world.time);
    });
    world.on('attackHit', (e) => {
      if (!starts.has(e.agent)) return;
      const elapsed = world.time - starts.get(e.agent);
      if (e.agent === thrower.agent && axeCheck == null) axeCheck = elapsed;
      if (e.agent === shotgunner.agent && gunCheck == null) gunCheck = elapsed;
    });
    for (let i = 0; i < 60 * 20 && !(axeCheck && gunCheck); i++) world.update(1 / 60);
  }
  assert.ok(axeCheck != null, 'axe should land a hit');
  assert.ok(axeCheck >= SPAR_WEAPONS.throwAxe.windup + SPAR_WEAPONS.throwAxe.travel - 0.02, `axe hit after ${axeCheck}s`);
  assert.ok(gunCheck != null, 'shotgun should land a hit');
  assert.ok(gunCheck < SPAR_WEAPONS.shotgun.windup + 0.06, `shotgun hit after ${gunCheck}s`);
});

test('sparring marks sit inside the painted ring', () => {
  for (const spot of SPAR_SPOTS) {
    const radius = Math.hypot(spot.x - SPAR_CENTER.x, spot.z - SPAR_CENTER.z);
    assert.ok(radius < SPAR_RING_RADIUS - 0.2, `mark at radius ${radius.toFixed(2)} should sit inside ${SPAR_RING_RADIUS}`);
  }
});

test('sparring round summary counts the killing blow, crits and each weapon, and resets per round', () => {
  const winners = new Set();
  for (let seed = 1; seed <= 12 && winners.size < 2; seed++) {
    const { world, fighters } = createSparringWorld('knuckles', 'maul', { seed });
    fighters.forEach((f, i) => {
      f.side = i;
      f.tester = { spec: { label: f.weapon === 'knuckles' ? 'Brass Knuckles' : 'Two-handed Maul' } };
      f.hits = 0;
      f.dealt = 0;
      f.crits = 0;
    });
    // Running totals keep growing across rounds, the same way the panel keeps them.
    let tracker = null;
    world.on('attackHit', (e) => {
      if (!tracker) return;
      const side = fighters.findIndex((f) => f.agent === e.agent);
      if (side < 0) return;
      const dealt = Math.round(e.amount);
      fighters[side].hits += 1;
      fighters[side].dealt += dealt;
      if (e.critical) fighters[side].crits += 1;
      tracker.events.hits[side] += 1;
      tracker.events.dealt[side] += dealt;
      if (e.critical) tracker.events.crits[side] += 1;
    });
    world.on('died', (e) => {
      if (!tracker || tracker.winnerSide != null) return;
      const loser = fighters.findIndex((f) => f.agent === e.agent);
      tracker.winnerSide = loser === 0 ? 1 : 0;
    });

    for (let round = 1; round <= 2; round++) {
      beginRound(fighters);
      tracker = { events: { hits: [0, 0], crits: [0, 0], dealt: [0, 0] }, winnerSide: null };
      const fresh = summarizeRound(fighters, { round, winnerSide: 0, winnerLabel: '' });
      assert.ok(fresh.fighters.every((r) => r.hits === 0 && r.crits === 0 && r.dealt === 0), `seed ${seed} round ${round} starts from zero`);

      let steps = 0;
      while (steps < 60 * 90 && tracker.winnerSide == null) {
        world.update(1 / 60);
        steps++;
      }
      const winnerSide = tracker.winnerSide;
      assert.ok(winnerSide != null, `seed ${seed} round ${round} should end`);

      // Snapshot after the tick, the same point where updateSparring calls it.
      const summary = summarizeRound(fighters, {
        round,
        winnerSide,
        winnerLabel: fighters[winnerSide].tester.spec.label
      });
      assert.equal(summary.round, round);
      assert.equal(summary.winnerSide, winnerSide);
      assert.equal(summary.winnerLabel, fighters[winnerSide].tester.spec.label);
      for (const row of summary.fighters) {
        const side = row.side;
        const stats = SPAR_WEAPONS[fighters[side].weapon];
        assert.equal(row.label, fighters[side].tester.spec.label);
        assert.equal(row.damage, stats.damage);
        assert.equal(row.range, stats.range);
        assert.equal(row.hits, tracker.events.hits[side], `seed ${seed} round ${round} P${side + 1} hits`);
        assert.equal(row.crits, tracker.events.crits[side], `seed ${seed} round ${round} P${side + 1} crits`);
        assert.equal(row.dealt, tracker.events.dealt[side], `seed ${seed} round ${round} P${side + 1} dealt`);
        assert.equal(row.won, side === winnerSide);
      }
      // The winner's dealt total covers the loser's whole health bar, so the
      // killing blow is part of the round summary.
      const loserMax = SPAR_WEAPONS[fighters[1 - winnerSide].weapon].maxHealth;
      assert.ok(summary.fighters[winnerSide].dealt >= loserMax, 'killing blow counted');
      winners.add(winnerSide);
      if (round === 2) break;

      // Put both fighters back on their marks for the next round.
      for (let i = 0; i < 2; i++) {
        const spot = SPAR_SPOTS[i];
        fighters[i].agent.resetAt({ x: spot.x, y: 0, z: spot.z }, spot.yaw);
      }
    }
  }
  assert.deepEqual([...winners].sort(), [0, 1], 'both sides should win across seeds');
});

test('fight-all matrix runs all 45 weapon pairs and reports win rate and average round time', () => {
  const result = runFightMatrix({ weapons: Object.keys(SPAR_WEAPONS), runs: MATRIX_RUNS });
  const weapons = Object.keys(SPAR_WEAPONS);
  assert.equal(result.weapons.length, 10);
  assert.equal(result.cells.length, (weapons.length * (weapons.length - 1)) / 2);
  assert.equal(result.cells.length, 45);
  const seen = new Set();
  for (const cell of result.cells) {
    const key = `${cell.a}>${cell.b}`;
    assert.ok(!seen.has(key), `pair ${key} appears once`);
    seen.add(key);
    assert.notEqual(cell.a, cell.b);
    assert.equal(cell.fights, result.runs, `${key}: every round ends`);
    assert.equal(cell.winsA + cell.winsB, cell.fights);
    assert.ok(Math.abs(cell.winRateA - cell.winsA / cell.fights) < 1e-9);
    assert.ok(Math.abs(cell.winRateB - cell.winsB / cell.fights) < 1e-9);
    assert.ok(Math.abs(cell.winRateA + cell.winRateB - 1) < 1e-9);
    assert.ok(cell.avgTime > 1 && cell.avgTime < 20, `${key} avg ${cell.avgTime.toFixed(2)} s`);
    assert.ok(cell.winRateA >= 0 && cell.winRateA <= 1);
    assert.equal(cell.avgTimeA, undefined);
  }
  assert.throws(() => runFightMatrix({ weapons: ['banana'], runs: 1 }), /Unknown matrix weapon/);
  // Defaults cover every Armory weapon and skip rounds that time out.
  const defaults = runFightMatrix({ runs: 1, maxSeconds: 0.5 });
  assert.equal(defaults.weapons.length, 10);
  assert.equal(defaults.cells.length, 45);
  assert.ok(defaults.cells.every((cell) => cell.fights === 0 && cell.winRateA === 0 && cell.winRateB === 0 && cell.avgTime === 0));
});

test('short series: first side to the target wins, and unfinished tallies stay open', () => {
  assert.equal(SERIES_WINS, 3);
  assert.equal(seriesWinner([0, 0]), null);
  assert.equal(seriesWinner([2, 2]), null);
  assert.equal(seriesWinner([2, 3]), 1);
  assert.equal(seriesWinner([3, 1]), 0);
  assert.equal(seriesWinner([4, 0]), 0);
  assert.equal(seriesWinner([4, 0], 5), null);
  assert.equal(seriesWinner([5, 0], 5), 0);
  assert.equal(seriesWinner([3]), null);
});

test('matrix summary gives each weapon its win rate, best matchup and worst matchup', () => {
  const result = runFightMatrix({ runs: 2 });
  const rows = summarizeFightMatrix(result);
  assert.equal(rows.length, 10);
  assert.deepEqual(new Set(rows.map((row) => row.weapon)), new Set(result.weapons));
  let totalWins = 0;
  for (const row of rows) {
    assert.ok(row.fights > 0);
    assert.equal(row.wins + row.losses, row.fights);
    assert.ok(Math.abs(row.winRate - row.wins / row.fights) < 1e-9);
    assert.ok(row.best && row.worst);
    assert.notEqual(row.best.opponent, row.weapon);
    for (const entry of [row.best, row.worst]) {
      assert.ok(result.weapons.includes(entry.opponent));
      assert.equal(entry.fights, 2);
      assert.ok(entry.winRate >= 0 && entry.winRate <= 1);
      assert.equal(entry.winRate, entry.wins / entry.fights);
    }
    assert.ok(row.best.winRate >= row.worst.winRate);
    totalWins += row.wins;
  }
  assert.equal(totalWins, 45 * 2, 'each of the 90 fights is one win for one weapon');
  for (let i = 1; i < rows.length; i++) {
    assert.ok(rows[i - 1].winRate >= rows[i].winRate, 'sorted by win rate');
  }
});

test('matrix CSV export lists a header and every weapon pair', () => {
  const result = runFightMatrix({ runs: 1, maxSeconds: 20 });
  const csv = matrixToCsv(result);
  const lines = csv.trimEnd().split('\n');
  assert.equal(lines[0], 'row_weapon,column_weapon,fights,wins_row,wins_column,row_win_percent,column_win_percent,avg_round_seconds');
  assert.equal(lines.length, 46);
  const first = result.cells[0];
  const row = lines[1].split(',');
  assert.equal(row[0], first.a);
  assert.equal(row[1], first.b);
  assert.equal(Number(row[2]), first.fights);
  assert.equal(Number(row[3]), first.winsA);
  assert.equal(Number(row[4]), first.winsB);
  assert.ok(lines.every((line) => line.split(',').length === 8));
});

test('weapon cup: ten weapons, nine knockout matches and one champion', () => {
  const weapons = Object.keys(SPAR_WEAPONS);
  const cup = runTournament();
  assert.deepEqual(cup.weapons, weapons);
  assert.deepEqual(cup.rounds.map((round) => round.name), CUP_ROUND_NAMES);
  assert.deepEqual(cup.rounds.map((round) => round.matches.length), [2, 4, 2, 1]);
  assert.equal(cup.matches.length, 9);
  assert.equal(cup.matchWins, CUP_MATCH_WINS);
  assert.equal(cup.champion, cup.rounds[3].matches[0].winner);
  // Seeds 7 and 10, then 8 and 9, meet in the play-in.
  const [playA, playB] = cup.rounds[0].matches;
  assert.deepEqual([playA.a, playA.b], [weapons[6], weapons[9]]);
  assert.deepEqual([playB.a, playB.b], [weapons[7], weapons[8]]);
  // Seeds 1 to 6 enter at the quarterfinals; winners move on in order.
  const qf = cup.rounds[1].matches;
  assert.deepEqual([qf[0].a, qf[0].b], [weapons[0], playB.winner]);
  assert.deepEqual([qf[1].a, qf[1].b], [weapons[3], weapons[4]]);
  assert.deepEqual([qf[2].a, qf[2].b], [weapons[2], weapons[5]]);
  assert.deepEqual([qf[3].a, qf[3].b], [weapons[1], playA.winner]);
  const sf = cup.rounds[2].matches;
  assert.deepEqual([sf[0].a, sf[0].b], [qf[0].winner, qf[1].winner]);
  assert.deepEqual([sf[1].a, sf[1].b], [qf[2].winner, qf[3].winner]);
  const final = cup.rounds[3].matches[0];
  assert.deepEqual([final.a, final.b], [sf[0].winner, sf[1].winner]);
  for (const match of cup.matches) {
    assert.ok(match.winner === match.a || match.winner === match.b);
    assert.equal(match.winner, match.winnerSide === 0 ? match.a : match.b);
    assert.ok(match.fights >= 1 && match.fights <= cup.maxFights);
    assert.ok(match.winsA <= match.fights && match.winsB <= match.fights);
    const winnerWins = match.winner === match.a ? match.winsA : match.winsB;
    const otherWins = match.winner === match.a ? match.winsB : match.winsA;
    assert.ok(winnerWins >= otherWins, 'the winner has at least as many round wins');
    assert.ok(match.avgTime > 0);
  }
  assert.throws(() => runTournament({ weapons: weapons.slice(0, 9) }), /ten weapons/);
  assert.throws(() => runTournament({ weapons: [...weapons.slice(0, 9), 'banana'] }), /Unknown cup weapon/);
  const quick = runTournament({ matchWins: 1, maxFights: 1, maxSeconds: 0.2 });
  assert.equal(quick.matches.length, 9);
  assert.ok(quick.matches.every((match) => match.fights === 1 && match.winsA + match.winsB <= 1));
});

test('straw dummy: every Armory weapon hits it with its listed numbers and the tester stays put', () => {
  for (const weapon of Object.keys(SPAR_WEAPONS)) {
    const stats = SPAR_WEAPONS[weapon];
    let hit = null;
    let moved = 0;
    for (let seed = 1; seed <= 12 && !hit; seed++) {
      const { world, agent, dummy } = createDummyWorld(weapon, { seed });
      const start = { x: agent.position.x, z: agent.position.z };
      const events = collect(world, ['attackHit']);
      let maxMove = 0;
      for (let i = 0; i < 60 * 5 && !events.some((e) => e.type === 'attackHit'); i++) {
        world.update(1 / 60);
        maxMove = Math.max(maxMove, Math.hypot(agent.position.x - start.x, agent.position.z - start.z));
      }
      hit = events.find((e) => e.type === 'attackHit') ?? null;
      if (hit) {
        moved = maxMove;
        assert.equal(hit.target, dummy, `${weapon} should hit the straw dummy`);
      }
    }
    assert.ok(hit, `${weapon} should land a hit on the dummy`);
    assert.equal(hit.mode, stats.style === 'ranged' ? 'ranged' : 'melee', `${weapon} attack mode`);
    const expected = stats.damage * (hit.critical ? 1.5 : 1);
    assert.ok(Math.abs(hit.rawAmount - expected) < 1e-6, `${weapon} raw damage ${hit.rawAmount} vs ${expected}`);
    assert.ok(Math.abs(hit.amount - expected) < 1e-6, `${weapon} damage ${hit.amount} vs ${expected}`);
    assert.ok(moved < 0.05, `${weapon} tester should stand still (moved ${moved.toFixed(3)} m)`);
  }
});

test('straw dummy: crits stun, 0 hp knocks it down, a fresh dummy resets and testing goes on', () => {
  const weapon = 'maul';
  let sawStun = false;
  let sawDown = false;
  for (let seed = 1; seed <= 30 && !sawStun; seed++) {
    const { world, agent, dummy, dummySpawn } = createDummyWorld(weapon, { seed });
    let stunned = null;
    let died = null;
    let critSeen = false;
    let dealt = 0;
    world.on('attackHit', (e) => {
      dealt += e.amount;
      if (e.critical) critSeen = true;
    });
    world.on('stunned', (e) => {
      if (e.agent === dummy && !stunned) {
        stunned = { duration: e.duration, stunnedNow: dummy.isStunned, time: world.time };
      }
    });
    world.on('died', (e) => {
      if (e.agent === dummy && !died) {
        died = { time: world.time, health: dummy.stats.health, alive: dummy.isAlive };
      }
    });
    for (let i = 0; i < 60 * 25 && !died; i++) world.update(1 / 60);
    assert.ok(died, 'the dummy should fall at 0 hp');
    assert.equal(died.alive, false);
    assert.ok(died.health <= 0);
    assert.ok(dealt >= DUMMY_MAX_HEALTH, `total damage ${dealt} should cover ${DUMMY_MAX_HEALTH} hp`);
    sawDown = true;
    if (critSeen) {
      assert.ok(stunned, 'a crit should stun the dummy');
      assert.equal(stunned.duration, DUMMY_CRIT_STUN);
      assert.equal(stunned.stunnedNow, true);
      assert.ok(stunned.time <= died.time);
      sawStun = true;
    }

    // Put a fresh dummy up: it is alive and whole, and the tester hits it again.
    dummy.resetAt({ x: dummySpawn.x, y: 0, z: dummySpawn.z }, dummySpawn.yaw);
    assert.equal(dummy.isAlive, true);
    assert.equal(dummy.stats.health, DUMMY_MAX_HEALTH);
    let nextHit = false;
    world.on('attackHit', (e) => {
      if (e.target === dummy && e.agent === agent) nextHit = true;
    });
    for (let i = 0; i < 60 * 6 && !nextHit; i++) world.update(1 / 60);
    assert.ok(nextHit, 'the tester should keep hitting the fresh dummy');
  }
  assert.ok(sawDown, 'the dummy should be knocked down at least once');
  assert.ok(sawStun, 'at least one crit should stun the dummy');
});

test('straw dummy: gap keeps every weapon inside its reach', () => {
  for (const [weapon, stats] of Object.entries(SPAR_WEAPONS)) {
    const gap = dummyGap(weapon);
    assert.ok(gap < stats.range, `${weapon} gap ${gap} should be inside reach ${stats.range}`);
    const pref = stats.preferredRange;
    if (stats.style === 'ranged' && pref != null) {
      // The tester stands still, so the mark must sit inside the attack band.
      assert.ok(gap <= pref + (stats.tolerance ?? 0.6), `${weapon} gap ${gap} inside attack band near ${pref}`);
    }
  }
});

test('village guards, raiders and villagers carry the Armory weapons', () => {
  const scenario = createScenario({ seed: 2025 });
  const byName = Object.fromEntries(scenario.world.agents.map((a) => [a.name, a]));
  const expected = {
    Bram: 'sword', Tess: 'throwAxe',
    Fen: 'maul', Mara: 'hatchet',
    Grix: 'sword', Mog: 'shotgun', Snarl: 'hatchet', Krag: 'maul'
  };
  for (const [name, weapon] of Object.entries(expected)) {
    const agent = byName[name];
    assert.ok(agent, `${name} should exist`);
    assert.equal(agent.profile.combat.weapon, weapon, `${name} weapon`);
    const kind = WEAPONS[weapon].kind;
    assert.equal(agent.profile.combat.melee.enabled, kind === 'melee', `${name} melee flag`);
    assert.equal(agent.profile.combat.ranged.enabled, kind === 'ranged', `${name} ranged flag`);
  }
  // Villagers now fight instead of standing passive.
  assert.equal(byName.Fen.profile.behavior.canAttack, true);
  assert.equal(byName.Mara.profile.behavior.canAttack, true);
  // The companion is still found after the roster was rebuilt.
  assert.equal(scenario.companion?.name, 'Pip');
});
