// Shift mode rules for the repair bay. Pure logic: no DOM, no three.js, no timers.
// A shift is three rush orders. Each order asks for 2-3 new parts on the mech in the bay.
// Fit the right part with the ring robot before the shift clock runs out.
// Correct fit: 100 x streak (streak up to x5). Order complete: +500. Wrong fit: -10 s, streak reset.

export const SHIFT = {
  orders: 3,
  changeCounts: [2, 3, 3],
  clock: 120,
  fitScore: 100,
  orderBonus: 500,
  comboMax: 5,
  wrongPenalty: 10,
  gradeS: 45,
  gradeA: 25,
  gradeB: 10,
};

// The 9 mech slots of the kit, in the order the panel lists them.
export const SLOT_KEYS = ['legs', 'torso', 'shoulders', 'arms', 'back', 'shoulderWeapon', 'handWeapon', 'shield', 'extra'];

export function slotId(spec, key) {
  if (!spec) return null;
  if (key === 'extra') return (spec.extras && spec.extras[0]) || null;
  return spec[key] || null;
}

export function setSlot(spec, key, id) {
  if (key === 'extra') {
    if (id) spec.extras = [id]; else delete spec.extras;
  } else if (id) spec[key] = id;
  else delete spec[key];
}

export function cloneSpec(spec) {
  return JSON.parse(JSON.stringify(spec || {}));
}

// mulberry32: small seeded random, same orders on every run and machine.
export function makeRng(seed) {
  let a = (seed >>> 0) || 1;
  return function rng() {
    a = (a + 0x6D2B79F5) >>> 0;
    let t = a;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

export function gradeFor(timeLeft) {
  if (timeLeft >= SHIFT.gradeS) return 'S';
  if (timeLeft >= SHIFT.gradeA) return 'A';
  if (timeLeft >= SHIFT.gradeB) return 'B';
  return 'C';
}

// Build the shift orders for a seed from the start spec and the kit part ids per slot key.
// Each order starts from the order before it and changes 2-3 slots to different parts.
export function buildOrders(seed, startSpec, idsBySlot) {
  const rng = makeRng(seed);
  const orders = [];
  let base = cloneSpec(startSpec);
  for (let o = 0; o < SHIFT.orders; o++) {
    const target = cloneSpec(base);
    const keys = SLOT_KEYS.filter((k) => Array.isArray(idsBySlot[k]) && idsBySlot[k].length > 1);
    for (let i = keys.length - 1; i > 0; i--) {
      const j = Math.floor(rng() * (i + 1));
      const tmp = keys[i]; keys[i] = keys[j]; keys[j] = tmp;
    }
    const changed = keys.slice(0, SHIFT.changeCounts[o] || 2);
    for (const k of changed) {
      const cur = slotId(target, k);
      const pool = idsBySlot[k].filter((id) => id !== cur);
      setSlot(target, k, pool[Math.floor(rng() * pool.length)]);
    }
    orders.push({ base: cloneSpec(base), target, changed });
    base = target;
  }
  return orders;
}

// Create a running shift. `best` is the stored best score (for the HUD only).
export function createShift(seed, startSpec, idsBySlot, best = 0) {
  const orders = buildOrders(seed, startSpec, idsBySlot);
  return {
    seed: (seed >>> 0) || 1,
    phase: 'playing',
    startSpec: cloneSpec(startSpec),
    orders,
    orderIndex: 0,
    fixed: [],
    timeLeft: SHIFT.clock,
    elapsed: 0,
    score: 0,
    combo: 1,
    maxCombo: 1,
    fits: 0,
    wrongs: 0,
    grade: null,
    best: best || 0,
    last: null,
  };
}

export function currentOrder(s) {
  return s.orders[Math.min(s.orderIndex, s.orders.length - 1)];
}

// Advance the shift clock. Returns the event when time runs out, else null.
export function tick(s, dt) {
  if (!s || s.phase !== 'playing' || !(dt > 0)) return null;
  s.elapsed += dt;
  s.timeLeft = Math.max(0, s.timeLeft - dt);
  if (s.timeLeft <= 0) {
    s.phase = 'lost';
    s.last = { kind: 'timeout' };
    return s.last;
  }
  return null;
}

// A robot job just finished. `slotKey` is the slot that changed, `newId` the fitted part (null = cut
// off), `spec` the mech spec after the job. Returns the event for the HUD and the sound.
export function finishJob(s, slotKey, newId, spec) {
  if (!s || s.phase !== 'playing') return { kind: 'none' };
  const order = currentOrder(s);
  const targetId = slotId(order.target, slotKey);
  const ev = {
    kind: 'neutral', slotKey, newId, targetId, gain: 0, bonus: 0, penalty: 0,
    orderDone: false, won: false, grade: null, timeout: false, orderIndex: s.orderIndex,
  };
  if (newId === targetId) {
    // a part that is already right (cut off and fitted again) pays nothing and costs nothing
    if (s.fixed.includes(slotKey)) { s.last = ev; return ev; }
    s.fixed.push(slotKey);
    ev.kind = 'correct';
    ev.gain = SHIFT.fitScore * s.combo;
    s.score += ev.gain;
    s.fits++;
    s.combo = Math.min(s.combo + 1, SHIFT.comboMax);
    if (s.combo > s.maxCombo) s.maxCombo = s.combo;
  } else {
    s.wrongs++;
    s.combo = 1;
    s.timeLeft = Math.max(0, s.timeLeft - SHIFT.wrongPenalty);
    ev.kind = 'wrong';
    ev.penalty = SHIFT.wrongPenalty;
  }
  const done = SLOT_KEYS.every((k) => slotId(spec, k) === slotId(order.target, k));
  if (ev.kind === 'correct' && done) {
    s.score += SHIFT.orderBonus;
    ev.orderDone = true;
    ev.bonus = SHIFT.orderBonus;
    if (s.orderIndex + 1 >= s.orders.length) {
      s.phase = 'won';
      s.grade = gradeFor(s.timeLeft);
      ev.won = true;
      ev.grade = s.grade;
      if (s.score > s.best) s.best = s.score;
    } else {
      s.orderIndex++;
      s.fixed = [];
    }
  }
  if (s.phase === 'playing' && s.timeLeft <= 0) {
    s.phase = 'lost';
    ev.timeout = true;
  }
  s.last = ev;
  return ev;
}

// Leave the shift early (free play). No score is saved.
export function abandon(s) {
  if (!s) return null;
  if (s.phase === 'playing') s.phase = 'left';
  return s;
}
