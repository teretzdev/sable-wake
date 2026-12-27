// Rules tests for the repair bay shift mode. Run: node --test tests/
import test from 'node:test';
import assert from 'node:assert/strict';
import {
  SHIFT, SLOT_KEYS, buildOrders, createShift, finishJob, tick, gradeFor, slotId, setSlot, cloneSpec, abandon,
} from '../src/shift-core.mjs';

const IDS = {
  legs: ['legs_a', 'legs_b', 'legs_c', 'legs_d'],
  torso: ['torso_a', 'torso_b', 'torso_c'],
  shoulders: ['sh_a', 'sh_b', 'sh_c'],
  arms: ['arms_a', 'arms_b', 'arms_c'],
  back: ['back_a', 'back_b', 'back_c'],
  shoulderWeapon: ['sw_a', 'sw_b', 'sw_c'],
  handWeapon: ['hw_a', 'hw_b', 'hw_c'],
  shield: ['shield_a', 'shield_b', 'shield_c'],
  extra: ['extra_a', 'extra_b', 'extra_c'],
};

function startSpec() {
  return {
    legs: 'legs_a', torso: 'torso_a', shoulders: 'sh_a', arms: 'arms_a', back: 'back_a',
    shoulderWeapon: 'sw_a', handWeapon: 'hw_a', shield: 'shield_a', extras: ['extra_a'],
  };
}

// Fit a part the way the bay does: copy the spec, set the slot, run the rule.
function fit(s, spec, key, id) {
  setSlot(spec, key, id);
  return finishJob(s, key, id, spec);
}

test('orders: 3 orders, 2-3 changed slots each, same seed gives the same orders', () => {
  const a = buildOrders(77, startSpec(), IDS);
  const b = buildOrders(77, startSpec(), IDS);
  assert.deepEqual(a, b);
  assert.equal(a.length, SHIFT.orders);
  assert.deepEqual(a.map((o) => o.changed.length), SHIFT.changeCounts);
  // every changed slot gets a real part of its own group that differs from the step before
  let base = startSpec();
  for (const o of a) {
    for (const k of SLOT_KEYS) {
      const want = slotId(o.target, k);
      if (o.changed.includes(k)) {
        assert.ok(IDS[k].includes(want), `${k}: ${want} is a kit part of its slot`);
        assert.notEqual(want, slotId(base, k), `${k} changes to a new part`);
      } else {
        assert.equal(want, slotId(base, k), `${k} stays the same`);
      }
    }
    base = o.target;
  }
  const c = buildOrders(78, startSpec(), IDS);
  assert.notDeepEqual(a, c, 'another seed gives other orders');
});

test('orders: a partial mech stays valid (empty slots stay empty or get a real part of their group)', () => {
  const partial = { legs: 'legs_b', torso: 'torso_b', shoulders: 'sh_b', arms: 'arms_b', back: 'back_b', shoulderWeapon: 'sw_b' };
  const orders = buildOrders(5, partial, IDS);
  assert.equal(orders.length, SHIFT.orders);
  let base = partial;
  for (const o of orders) {
    for (const k of SLOT_KEYS) {
      const want = slotId(o.target, k);
      const had = slotId(base, k);
      if (o.changed.includes(k)) {
        assert.ok(IDS[k].includes(want), `${k}: changed slot gets a real part`);
        assert.notEqual(want, had);
      } else {
        assert.equal(want, had, `${k}: untouched slot keeps its part (or stays empty)`);
      }
    }
    base = o.target;
  }
});

test('shift: starts at 2:00 with no score and streak x1', () => {
  const s = createShift(77, startSpec(), IDS);
  assert.equal(s.phase, 'playing');
  assert.equal(s.timeLeft, SHIFT.clock);
  assert.equal(s.score, 0);
  assert.equal(s.combo, 1);
  assert.equal(s.orderIndex, 0);
  assert.equal(SHIFT.clock, 120);
});

// Play a full shift correctly: fit every changed slot of every order in order.
function playPerfect(s, spec, swap) {
  const events = [];
  for (let guard = 0; guard < 20 && s.phase === 'playing'; guard++) {
    const o = s.orders[s.orderIndex];
    const key = o.changed.find((k) => !s.fixed.includes(k));
    if (!key) break;
    events.push(fit(s, spec, key, swap ? swap(key, slotId(o.target, key)) : slotId(o.target, key)));
  }
  return events;
}

test('score: streak x1..x5 pays 100, 200, 300, 400, 500, then stays x5', () => {
  const s = createShift(77, startSpec(), IDS);
  s.orders = [{ base: startSpec(), target: startSpec(), changed: [] }];
  s.orders[0].target = cloneSpec(startSpec());
  const spec = startSpec();
  const keys = ['legs', 'torso', 'shoulders', 'arms', 'back', 'shoulderWeapon', 'handWeapon'];
  keys.forEach((k) => setSlot(s.orders[0].target, k, IDS[k][1]));
  const gains = keys.map((k) => fit(s, spec, k, IDS[k][1]).gain);
  assert.deepEqual(gains, [100, 200, 300, 400, 500, 500, 500]);
  assert.equal(s.combo, 5);
  assert.equal(s.maxCombo, 5);
  // the last fit also completes the order, so the +500 order bonus lands on top
  assert.equal(s.score, 2500 + SHIFT.orderBonus);
});

test('wrong fit: costs 10 s, resets the streak, pays nothing, does not finish the order', () => {
  const s = createShift(77, startSpec(), IDS);
  const o = s.orders[0];
  const spec = startSpec();
  const k = o.changed[0];
  const first = fit(s, spec, k, slotId(o.target, k));
  assert.equal(first.kind, 'correct');
  assert.equal(s.combo, 2);
  const badKey = o.changed[1];
  const wrongId = IDS[badKey].find((id) => id !== slotId(o.target, badKey) && id !== slotId(spec, badKey));
  const ev = fit(s, spec, badKey, wrongId);
  assert.equal(ev.kind, 'wrong');
  assert.equal(ev.penalty, 10);
  assert.equal(s.timeLeft, SHIFT.clock - 10);
  assert.equal(s.combo, 1);
  assert.equal(s.wrongs, 1);
  assert.equal(s.orderIndex, 0);
  assert.equal(s.phase, 'playing');
  // cutting a right part off is a wrong fit too
  const cut = fit(s, spec, k, null);
  assert.equal(cut.kind, 'wrong');
  assert.equal(s.timeLeft, SHIFT.clock - 20);
  // fitting the right part again on a slot that was already fixed pays nothing
  const again = fit(s, spec, k, slotId(o.target, k));
  assert.equal(again.kind, 'neutral');
  assert.equal(again.gain, 0);
  assert.equal(s.fixed.includes(k), true);
});

test('order complete: +500, next order loads, three orders win with a grade', () => {
  const s = createShift(77, startSpec(), IDS);
  const spec = startSpec();
  const events = playPerfect(s, spec);
  assert.equal(s.phase, 'won');
  const done = events.filter((e) => e.orderDone);
  assert.equal(done.length, 3);
  assert.ok(done.every((e) => e.bonus === SHIFT.orderBonus));
  assert.equal(done[2].won, true);
  assert.equal(s.orderIndex, 2);
  assert.equal(s.fixed.length, s.orders[2].changed.length, 'last order keeps its fixed list');
  const expectedFits = SHIFT.changeCounts.reduce((a, b) => a + b, 0);
  assert.equal(s.fits, expectedFits);
  assert.equal(totalGain(events), s.score);
  assert.equal(s.grade, gradeFor(s.timeLeft));
  assert.equal(s.grade, 'S');
  assert.equal(s.best, s.score);
});

function totalGain(events) {
  return events.reduce((a, e) => a + e.gain + e.bonus, 0);
}

test('grades: S >= 45 s left, A >= 25, B >= 10, else C', () => {
  assert.equal(gradeFor(45), 'S');
  assert.equal(gradeFor(44.99), 'A');
  assert.equal(gradeFor(25), 'A');
  assert.equal(gradeFor(24.99), 'B');
  assert.equal(gradeFor(10), 'B');
  assert.equal(gradeFor(9.99), 'C');
});

test('clock: tick counts down while playing and time out ends the shift as lost', () => {
  const s = createShift(77, startSpec(), IDS);
  assert.equal(tick(s, 30), null);
  assert.equal(s.timeLeft, 90);
  const ev = tick(s, 90);
  assert.equal(ev.kind, 'timeout');
  assert.equal(s.phase, 'lost');
  assert.equal(s.timeLeft, 0);
  assert.equal(tick(s, 5), null, 'a lost shift does not tick');
  const late = finishJob(s, 'legs', 'legs_b', startSpec());
  assert.equal(late.kind, 'none', 'no scoring after the shift ended');
});

test('wrong fits can run the clock out', () => {
  const s = createShift(77, startSpec(), IDS);
  const spec = startSpec();
  s.orders[0].changed = ['legs', 'torso', 'shoulders'];
  s.orders[0].target = cloneSpec(spec);
  SLOT_KEYS.slice(0, 9).forEach((k) => setSlot(s.orders[0].target, k, IDS[k][2]));
  setSlot(spec, 'legs', 'legs_b');
  let ev = null;
  for (let i = 0; i < 12; i++) ev = fit(s, spec, 'legs', IDS.legs[1]);
  assert.equal(s.phase, 'lost');
  assert.equal(ev.timeout, true);
  assert.equal(s.timeLeft, 0);
});

test('abandon: leaving a running shift marks it left and keeps no score', () => {
  const s = createShift(77, startSpec(), IDS);
  abandon(s);
  assert.equal(s.phase, 'left');
  assert.equal(finishJob(s, 'legs', 'legs_b', startSpec()).kind, 'none');
});
