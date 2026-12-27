// Shift mode HUD and in-world order markers for the repair bay.
// Rules live in shift-core.mjs (pure); this file wires them to the DOM, the bay and the sound kit.

import * as THREE from 'three';
import { KIT, MECH_SLOTS, REFIT, getRefit, refitSetShelf, loadSpec, refitGroupIds } from './ring.bot.mjs';
import { SHIFT, SLOT_KEYS, slotId, createShift, tick, finishJob, abandon, currentOrder } from './shift-core.mjs';
import { sfx, unlock, isMuted, setMuted } from './sfx.mjs';

const BEST_KEY = 'repairbay.bestShift';
const el = (id) => document.getElementById(id);

const slotLabel = (key) => (MECH_SLOTS.find((s) => s.key === key)?.label || key);

function fmtClock(t) {
  const s = Math.max(0, Math.ceil(t));
  return `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`;
}

function readBest() {
  try { return Number(localStorage.getItem(BEST_KEY)) || 0; } catch (e) { return 0; }
}

function writeBest(v) {
  try { localStorage.setItem(BEST_KEY, String(v)); } catch (e) { /* private mode */ }
}

export function createShiftUi({ groups, scene, onModeChange = null }) {
  const notify = () => { if (onModeChange) onModeChange(); };
  const dom = {
    idle: el('shiftIdle'), play: el('shiftPlay'), end: el('shiftEnd'),
    start: el('startShift'), again: el('againShift'), free: el('freePlayBtn'), leave: el('leaveShift'),
    best: el('bestScore'), endBest: el('endBest'), orderTitle: el('orderTitle'), orderRows: el('orderRows'),
    orderHint: el('orderHint'), endTitle: el('endTitle'), endStats: el('endStats'),
    clockBox: el('clockBox'), scoreBox: el('scoreBox'), clock: el('clock'), clockFill: el('clockFill'),
    score: el('score'), combo: el('combo'), orderHud: el('orderHud'), banner: el('banner'),
    muteBtn: el('muteBtn'),
  };

  let shift = null;     // shift-core state (running or last ended)
  let mode = 'idle';    // idle | playing | ended
  let retry = null;     // { seed, startSpec } of the last shift, for "Run shift again"
  let best = readBest();
  let lastClock = '';
  let animT = 0;

  // ---- order markers in the 3D bay: one amber arrow over every slot the order still needs ----
  const markerMat = new THREE.MeshBasicMaterial({ color: '#ffb347', transparent: true, opacity: 0.92, depthWrite: false });
  const markerRoot = new THREE.Group();
  markerRoot.name = 'OrderMarkers';
  scene.add(markerRoot);
  const gemGeo = new THREE.OctahedronGeometry(0.2, 0);
  const tipGeo = new THREE.ConeGeometry(0.15, 0.3, 4);
  const markers = {};
  for (const key of SLOT_KEYS) {
    const g = new THREE.Group();
    const gem = new THREE.Mesh(gemGeo, markerMat);
    gem.position.y = 0.42;
    const tip = new THREE.Mesh(tipGeo, markerMat);
    tip.rotation.x = Math.PI;
    tip.position.y = 0.06;
    g.add(gem, tip);
    g.visible = false;
    markerRoot.add(g);
    markers[key] = g;
  }

  function updateMarkers() {
    const r = getRefit();
    const playing = mode === 'playing' && shift && shift.phase === 'playing';
    const order = playing ? currentOrder(shift) : null;
    for (const key of SLOT_KEYS) {
      const m = markers[key];
      const slot = r && r.slots ? r.slots[key] : null;
      const on = !!order && !!slot && !!slot.viz && order.changed.includes(key) && !shift.fixed.includes(key);
      if (!on) {
        if (m.visible) m.visible = false;
        continue;
      }
      const c = slot.viz.center, s = slot.viz.size;
      let x = c.x, y = c.y + s.y * 0.5 + 0.5, z = c.z;
      if (key === 'legs') { x = c.x - (s.x * 0.5 + 0.65); y = Math.min(3.4, Math.max(1.4, s.y * 1.15)); }
      else if (key === 'arms' || key === 'handWeapon' || key === 'shield') x = c.x + Math.sign(c.x || 1) * (s.x * 0.5 + 0.55);
      else if (key === 'back') { z = c.z - (s.z * 0.5 + 0.55); y = c.y + s.y * 0.3; }
      else if (key === 'shoulders' || key === 'shoulderWeapon') y = c.y + s.y * 0.5 + 0.8;
      m.position.set(x, y + Math.sin(animT * 3.2 + c.x * 0.7) * 0.09, z);
      m.rotation.y = animT * 1.9;
      m.visible = true;
    }
  }

  // ---- banner and small HUD punches ----
  function showBanner(text, tone) {
    dom.banner.textContent = text;
    dom.banner.className = '';
    void dom.banner.offsetWidth; // restart the CSS animation
    dom.banner.className = `show ${tone}`;
  }
  function punch(node) {
    if (!node) return;
    node.classList.remove('punch');
    void node.offsetWidth;
    node.classList.add('punch');
  }

  // ---- rendering ----
  function renderHud() {
    const playing = mode === 'playing' && shift;
    dom.clockBox.classList.toggle('off', !playing);
    dom.scoreBox.classList.toggle('off', !playing);
    if (!playing) { lastClock = ''; return; }
    const txt = fmtClock(shift.timeLeft);
    if (txt !== lastClock) { lastClock = txt; dom.clock.textContent = txt; }
    dom.clockFill.style.width = `${Math.max(0, Math.min(1, shift.timeLeft / SHIFT.clock)) * 100}%`;
    dom.clockBox.classList.toggle('low', shift.timeLeft <= 15);
    dom.score.textContent = String(shift.score);
    dom.combo.textContent = `×${shift.combo}`;
    dom.orderHud.textContent = `${Math.min(shift.orderIndex + 1, SHIFT.orders)}/${SHIFT.orders}`;
  }

  function buildOrderRows() {
    const r = getRefit();
    const busy = !!(r && r.job);
    const order = currentOrder(shift);
    dom.orderRows.innerHTML = '';
    for (const key of order.changed) {
      const id = slotId(order.target, key);
      const c = KIT[id];
      const fixed = shift.fixed.includes(key);
      const row = document.createElement('button');
      row.type = 'button';
      row.className = 'orderRow' + (fixed ? ' fixed' : busy ? ' wait' : '');
      row.disabled = fixed || busy;
      const name = c ? `${c.rarity === 'legendary' ? '★ ' : ''}${c.name}` : '—';
      const slotSpan = document.createElement('span');
      slotSpan.className = 'oSlot';
      slotSpan.textContent = slotLabel(key);
      const nameSpan = document.createElement('span');
      nameSpan.className = 'oName';
      nameSpan.textContent = name;
      const goSpan = document.createElement('span');
      goSpan.className = 'oGo';
      goSpan.textContent = fixed ? 'FITTED ✓' : 'FIND ›';
      row.append(slotSpan, nameSpan, goSpan);
      row.title = fixed ? 'Fitted' : `Jump the racks to the ${slotLabel(key).toLowerCase()} and look for ${name}`;
      row.addEventListener('click', () => { jumpTo(key); });
      dom.orderRows.appendChild(row);
    }
    dom.orderHint.textContent = shift.fixed.length
      ? 'Good. Fit the rest, then the next order rolls in.'
      : 'Fit these parts on the mech. Click a row to jump the racks to its group.';
  }

  function render() {
    const playing = mode === 'playing' && shift;
    const ended = mode === 'ended' && shift;
    dom.idle.hidden = playing || ended;
    dom.play.hidden = !playing;
    dom.end.hidden = !ended;
    dom.best.textContent = `Best shift: ${best || '—'}`;
    if (playing) {
      dom.orderTitle.textContent = `Order ${shift.orderIndex + 1} / ${SHIFT.orders}`;
      buildOrderRows();
    } else if (ended) {
      const won = shift.phase === 'won';
      dom.endTitle.textContent = won ? `Shift complete · Grade ${shift.grade}` : 'Clock ran out';
      dom.endStats.textContent = won
        ? `Score ${shift.score} · ${shift.fits} right fits · ${shift.wrongs} wrong · ${fmtClock(shift.timeLeft)} left on the clock`
        : `Orders finished ${shift.orderIndex} / ${SHIFT.orders} · ${shift.wrongs} wrong fits · score ${shift.score}`;
      dom.endBest.textContent = `Best shift: ${best || '—'}`;
      const r = getRefit();
      dom.again.disabled = !!(r && r.job);
    }
    renderHud();
  }

  // ---- intents ----
  function start(seed) {
    unlock();
    const r = getRefit();
    if (!r || r.job || mode === 'playing') return false;
    const useSeed = (seed !== undefined && seed !== null) ? (seed >>> 0) || 1 : (((Date.now() ^ Math.floor(Math.random() * 0x7fffffff)) >>> 0) || 1);
    const startSpec = JSON.parse(JSON.stringify(r.spec));
    shift = createShift(useSeed, startSpec, groups, best);
    retry = { seed: shift.seed, startSpec: JSON.parse(JSON.stringify(startSpec)) };
    mode = 'playing';
    lastClock = '';
    sfx('start');
    render();
    notify();
    return true;
  }

  function retryRun() {
    if (!retry) return false;
    const r = getRefit();
    if (!r || r.job) return false;
    if (mode === 'playing') return false;
    // put the mech back to the start of that shift, then run the same seed again
    const want = JSON.stringify(r.spec) !== JSON.stringify(retry.startSpec);
    if (want) loadSpec(retry.startSpec);
    mode = 'idle';
    shift = null;
    return start(retry.seed);
  }

  function leave() {
    if (shift && shift.phase === 'playing') abandon(shift);
    mode = 'idle';
    shift = null;
    sfx('click');
    render();
    notify();
    return true;
  }

  function finish(ev) {
    const won = shift.phase === 'won';
    if (won && shift.score > best) { best = shift.score; writeBest(best); }
    sfx(won ? 'win' : 'lose');
    mode = 'ended';
    notify();
  }

  function onJobDone(slotKey, newId) {
    if (mode !== 'playing' || !shift) return null;
    const r = getRefit();
    const ev = finishJob(shift, slotKey, newId, r ? r.spec : shift.startSpec);
    if (ev.kind === 'correct') {
      if (ev.won) {
        showBanner(`SHIFT COMPLETE · +${ev.gain + ev.bonus}`, 'good');
        punch(dom.scoreBox);
        finish(ev);
      } else if (ev.orderDone) {
        sfx('order');
        showBanner(`ORDER ${ev.orderIndex + 1} DONE · +${ev.gain + ev.bonus}`, 'good');
        punch(dom.scoreBox);
      } else {
        sfx('ok');
        showBanner(`+${ev.gain} · STREAK ×${shift.combo}`, 'good');
        punch(dom.scoreBox);
      }
    } else if (ev.kind === 'wrong') {
      sfx('bad');
      showBanner(`WRONG PART · −${ev.penalty} s`, 'bad');
      punch(dom.clockBox);
      if (ev.timeout) finish(ev);
    }
    render();
    return ev;
  }

  function tickShift(dt) {
    if (mode !== 'playing' || !shift) return null;
    const ev = tick(shift, dt);
    if (ev) { finish(ev); render(); }
    return ev;
  }

  // Jump the racks to the group and page that holds the part an order row asks for.
  function jumpTo(key) {
    if (mode !== 'playing' || !shift) return false;
    const r = getRefit();
    if (!r || r.job) return false;
    const order = currentOrder(shift);
    if (!order.changed.includes(key) || shift.fixed.includes(key)) return false;
    const id = slotId(order.target, key);
    const ids = refitGroupIds(key);
    const idx = ids.indexOf(id);
    if (idx < 0) return false;
    const per = REFIT.perPage || 12;
    refitSetShelf(key, Math.floor(idx / per));
    sfx('click');
    return true;
  }

  function onBayChange(kind) {
    if (kind === 'job') sfx('job');
    if (mode === 'playing' || mode === 'ended') render();
  }

  function update(dt) {
    animT += dt || 0;
    tickShift(dt || 0);
    if (mode === 'playing') renderHud();
    updateMarkers();
  }

  function state() {
    const s = shift;
    return {
      mode,
      phase: s ? s.phase : 'idle',
      seed: s ? s.seed : null,
      orderIndex: s ? s.orderIndex : 0,
      orders: s ? s.orders.map((o) => ({ changed: o.changed.slice(), target: JSON.parse(JSON.stringify(o.target)) })) : [],
      fixed: s ? s.fixed.slice() : [],
      timeLeft: s ? +s.timeLeft.toFixed(2) : SHIFT.clock,
      score: s ? s.score : 0,
      combo: s ? s.combo : 1,
      maxCombo: s ? s.maxCombo : 1,
      fits: s ? s.fits : 0,
      wrongs: s ? s.wrongs : 0,
      grade: s ? s.grade : null,
      best,
      last: s ? s.last : null,
    };
  }

  // ---- static buttons ----
  dom.start.addEventListener('click', () => start());
  dom.again.addEventListener('click', () => retryRun());
  dom.free.addEventListener('click', () => leave());
  dom.leave.addEventListener('click', () => leave());
  dom.muteBtn.addEventListener('click', () => {
    unlock();
    setMuted(!isMuted());
    dom.muteBtn.textContent = isMuted() ? 'Sound off' : 'Sound on';
    dom.muteBtn.setAttribute('aria-pressed', String(isMuted()));
  });
  render();

  return {
    start, retryRun, leave, onJobDone, tickShift, jumpTo, onBayChange, update, state, render,
    isPlaying: () => mode === 'playing',
  };
}
