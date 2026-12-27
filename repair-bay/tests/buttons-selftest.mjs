// In-page button self-test for the Repair Bay page.
// It runs in the browser (it needs the live DOM and the page's QA hooks on window):
//   const m = await import('./tests/buttons-selftest.mjs?t=' + Date.now());
//   JSON.stringify(await m.runButtonSelfTest())
//
// Every control is pressed the way a player presses it: scroll it into view, hit-test its centre
// with document.elementFromPoint, then send pointerdown > mousedown > pointerup > mouseup > click to
// the element that is really on top at that point. An overlay in the way, a control left disabled
// or a dead handler fails the run. The 3D bay is clicked through real pointerdown/pointerup events
// on the canvas. Robot jobs are advanced with window.__stepRefit, so the run takes a few seconds.

export async function runButtonSelfTest() {
  const $ = (s, root = document) => root.querySelector(s);
  const $$ = (s, root = document) => Array.from(root.querySelectorAll(s));
  const S = () => window.__shift();
  const R = () => window.__refit();
  const results = [];
  const check = (name, ok, detail = '') => { results.push({ name, ok: !!ok, detail: String(detail) }); return !!ok; };

  const settle = () => { let n = 0; while (R().job && n++ < 900) window.__stepRefit(0.05, 10); };
  const scrollTo = (el) => { el.scrollIntoView({ block: 'center', inline: 'center' }); };
  const evInit = (x, y, buttons) => ({ bubbles: true, cancelable: true, clientX: x, clientY: y, button: 0, buttons, pointerId: 1, pointerType: 'mouse', isPrimary: true });
  const where = (el) => (el ? (el.id ? '#' + el.id : String(el.className || el.tagName)) : 'nothing');
  const targetId = (t, key) => (key === 'extra' ? (t.extras && t.extras[0]) || null : t[key] || null);

  // Press a button with the full mouse event sequence, sent to whatever is on top at its centre.
  function press(el) {
    if (!el) return { ok: false, why: 'element not found' };
    scrollTo(el);
    const b = el.getBoundingClientRect();
    if (b.width < 1 || b.height < 1) return { ok: false, why: 'zero size' };
    const x = Math.round(b.left + b.width / 2), y = Math.round(b.top + b.height / 2);
    const top = document.elementFromPoint(x, y);
    if (!top || !(top === el || el.contains(top))) return { ok: false, why: `covered by ${where(top)}` };
    if (el.disabled) return { ok: false, why: 'disabled' };
    top.dispatchEvent(new PointerEvent('pointerdown', evInit(x, y, 1)));
    top.dispatchEvent(new MouseEvent('mousedown', evInit(x, y, 1)));
    top.dispatchEvent(new PointerEvent('pointerup', evInit(x, y, 0)));
    top.dispatchEvent(new MouseEvent('mouseup', evInit(x, y, 0)));
    top.dispatchEvent(new MouseEvent('click', evInit(x, y, 0)));
    return { ok: true };
  }
  function pressCheck(name, el, test, detail = '') {
    const p = press(el);
    const pass = p.ok && !!test();
    check(name, pass, p.ok ? (typeof detail === 'function' ? detail() : detail) : `${p.why}`);
    return pass;
  }
  // Pick an option from a select: hit test the select, then select the option and fire change.
  function choose(sel, value) {
    if (!sel) return { ok: false, why: 'element not found' };
    scrollTo(sel);
    const b = sel.getBoundingClientRect();
    const x = Math.round(b.left + b.width / 2), y = Math.round(b.top + b.height / 2);
    const top = document.elementFromPoint(x, y);
    if (top !== sel && !sel.contains(top)) return { ok: false, why: `covered by ${where(top)}` };
    if (sel.disabled) return { ok: false, why: 'disabled' };
    if (!Array.from(sel.options).some((o) => o.value === value && !o.disabled)) return { ok: false, why: `no option "${value}"` };
    sel.value = value;
    sel.dispatchEvent(new Event('change', { bubbles: true }));
    return { ok: true };
  }
  function chooseCheck(name, sel, value, test, detail = '') {
    const p = choose(sel, value);
    const pass = p.ok && !!test();
    check(name, pass, p.ok ? (typeof detail === 'function' ? detail() : detail) : `${p.why}`);
    return pass;
  }

  // Real mouse click sequence on the canvas at an NDC point. Returns false if the point is covered
  // by the panel (not on the canvas for a player).
  function canvasClick(nx, ny) {
    const cv = $('#view canvas');
    const rect = cv.getBoundingClientRect();
    const cx = Math.round(rect.left + (nx * 0.5 + 0.5) * rect.width);
    const cy = Math.round(rect.top + (-ny * 0.5 + 0.5) * rect.height);
    if (cx < 0 || cy < 0 || cx > innerWidth || cy > innerHeight) return false;
    if (document.elementFromPoint(cx, cy) !== cv) return false;
    cv.dispatchEvent(new PointerEvent('pointerdown', evInit(cx, cy, 1)));
    cv.dispatchEvent(new PointerEvent('pointerup', evInit(cx, cy, 0)));
    return true;
  }

  window.setPausedForScreenshot(true, 180000);
  try {
    await window.setState('free-play');
    window.__refitShelf('shoulderWeapon', 0);
    const defSpec = JSON.stringify(R().spec);
    const defLegs = R().slots.legs;

    // 01 mute toggle
    let b = $('#muteBtn');
    pressCheck('01 mute button turns sound off', b, () => b.textContent === 'Sound off' && b.getAttribute('aria-pressed') === 'true', () => b.textContent);
    pressCheck('01 mute button turns sound on', b, () => b.textContent === 'Sound on' && b.getAttribute('aria-pressed') === 'false', () => b.textContent);
    // 02 rack paging
    const r0 = R();
    pressCheck('02 next page button', $('#nextPage'), () => R().page === (r0.page + 1) % r0.pages, () => `page ${r0.page} -> ${R().page}/${r0.pages}`);
    pressCheck('02 previous page button', $('#prevPage'), () => R().page === r0.page, () => `page ${R().page}`);
    // 03 kit group select
    chooseCheck('03 kit group select', $('#groupSel'), 'shield', () => R().group === 'shield' && R().shelf.length > 0, () => `group ${R().group}, ${R().shelf.length} on racks`);
    // 04 rack item fits a part (job starts, then settles)
    const shelf = R().shelf.slice();
    const idx = Math.max(0, shelf.findIndex((id) => id !== R().slots.shield));
    const want = shelf[idx];
    const item = $$('#rackList .item')[idx];
    pressCheck('04 rack part click starts the swap job', item, () => !!R().job && R().job.newId === want, () => `job ${R().job && R().job.newId}`);
    check('04 panel controls lock while the robot works', $('#prevPage').disabled && $('#nextPage').disabled && $('#groupSel').disabled && $$('#rackList .item:disabled').length === $$('#rackList .item').length && $('#prevPage').title.includes('working'), $('#prevPage').title);
    settle();
    check('04 swap job finishes and the part is on the mech', R().slots.shield === want && !R().job && !$('#prevPage').disabled, `shield = ${R().slots.shield}`);
    check('04 bay mech select shows "Custom mech" after an edit', $('#presetSel').value === '', `value "${$('#presetSel').value}"`);
    // 05 big Cut off button
    pressCheck('05 Cut off button starts a cut-off job', $('#cutBtn'), () => !!R().job && R().job.newId === null && R().job.oldId === want, () => `job oldId ${R().job && R().job.oldId}`);
    settle();
    check('05 cut-off job empties the slot and disables the Cut off button', R().slots.shield == null && $('#cutBtn').disabled, $('#cutBtn').textContent);
    // 06 On the mech: Cut off button in the slot list
    const legsRow = $$('#mechList .slot').find((row) => row.querySelector('.slotLabel').textContent.trim().toLowerCase() === 'legs');
    const legsBtn = legsRow && legsRow.querySelector('button');
    pressCheck('06 On the mech Cut off button', legsBtn, () => !!R().job && R().job.newId === null && R().job.oldId === defLegs, () => `job oldId ${R().job && R().job.oldId}`);
    settle();
    check('06 legs slot is empty after the cut-off job', R().slots.legs == null, String(R().slots.legs));
    // 07 Reset bay button
    pressCheck('07 Reset bay button restores the default mech', $('#resetBtn'), () => JSON.stringify(R().spec) === defSpec && $('#presetSel').value === 'default', () => `preset select "${$('#presetSel').value}"`);
    // 08 mech preset select
    chooseCheck('08 preset select: SandPiper', $('#presetSel'), 'sandpiper', () => JSON.stringify(R().spec) !== defSpec && $('#presetSel').value === 'sandpiper' && R().slots.legs !== defLegs, () => `legs ${R().slots.legs}`);
    pressCheck('08 Reset bay after a preset', $('#resetBtn'), () => JSON.stringify(R().spec) === defSpec && $('#presetSel').value === 'default', () => `preset select "${$('#presetSel').value}"`);
    chooseCheck('08 preset select: Champion', $('#presetSel'), 'champion', () => JSON.stringify(R().spec) !== defSpec && $('#presetSel').value === 'champion', () => `preset select "${$('#presetSel').value}"`);
    pressCheck('08 Reset bay after Champion', $('#resetBtn'), () => JSON.stringify(R().spec) === defSpec && $('#presetSel').value === 'default', () => `preset select "${$('#presetSel').value}"`);

    // 09 Start shift
    pressCheck('09 Start shift button starts a shift', $('#startShift'), () => {
      const s = S();
      return s.mode === 'playing' && s.phase === 'playing' && s.orders.length === 3 && $$('#orderRows .orderRow').length === s.orders[0].changed.length;
    }, () => `seed ${S().seed}, ${$$('#orderRows .orderRow').length} order rows`);
    check('09 HUD shows the clock and score, bay mech controls are locked with a reason', !$('#clockBox').classList.contains('off') && !$('#scoreBox').classList.contains('off') && $('#presetSel').disabled && $('#resetBtn').disabled && /Locked during a shift/.test($('#presetSel').title), $('#presetSel').title);
    // 10 work order row jumps the racks
    let s = S();
    const key0 = s.orders[0].changed[0];
    const tid = targetId(s.orders[0].target, key0);
    pressCheck('10 work order row jumps the racks to the part', $$('#orderRows .orderRow')[0], () => R().group === key0 && R().shelf.includes(tid), () => `group ${R().group}, target ${tid} on shelf: ${R().shelf.includes(tid)}`);
    // 11 wrong part click
    const wrongIdx = R().shelf.findIndex((id) => id !== tid);
    const wrongId = R().shelf[wrongIdx];
    const t0 = S().timeLeft;
    pressCheck('11 wrong rack part starts a job', $$('#rackList .item')[wrongIdx], () => !!R().job && R().job.newId === wrongId, () => `job ${R().job && R().job.newId}`);
    check('11 order rows are disabled while the robot works', $$('#orderRows .orderRow').every((r) => r.disabled));
    settle();
    s = S();
    check('11 wrong fit costs 10 s, resets the streak and shows the banner', s.wrongs === 1 && s.score === 0 && s.combo === 1 && s.timeLeft < t0 - 9.5 && s.timeLeft > t0 - 20 && /WRONG PART/.test($('#banner').textContent), `time ${t0.toFixed(1)} -> ${s.timeLeft.toFixed(1)}, banner "${$('#banner').textContent}"`);
    // 12 right part click
    pressCheck('12 work order row works again after the job', $$('#orderRows .orderRow')[0], () => R().group === key0 && R().shelf.includes(tid));
    const rightIdx = R().shelf.indexOf(tid);
    pressCheck('12 right rack part starts a job', $$('#rackList .item')[rightIdx], () => !!R().job && R().job.newId === tid, () => `job ${R().job && R().job.newId}`);
    settle();
    s = S();
    check('12 right fit pays 100 and builds the streak', s.fixed.includes(key0) && s.fits === 1 && s.score === 100 && s.combo === 2 && R().slots[key0] === tid, `score ${s.score}, combo ${s.combo}`);
    check('12 fitted order row shows FITTED and is disabled', $$('#orderRows .orderRow')[0].textContent.includes('FITTED') && $$('#orderRows .orderRow')[0].disabled);
    // 13 leave shift
    pressCheck('13 Leave shift button returns to free play', $('#leaveShift'), () => S().mode === 'idle' && !$('#presetSel').disabled && !$('#resetBtn').disabled && !$('#shiftIdle').hidden, () => `mode ${S().mode}`);
    // 14 won -> Run shift again -> leave
    await window.setState('shift-won');
    check('14 won state shows the result card', S().phase === 'won' && !$('#shiftEnd').hidden && $('#endTitle').textContent.includes('Shift complete'), $('#endTitle').textContent);
    pressCheck('14 Run shift again button replays the same shift', $('#againShift'), () => S().mode === 'playing' && S().phase === 'playing' && S().seed === 7 && S().score === 0 && $$('#orderRows .orderRow').length === 2, () => `seed ${S().seed}, ${$$('#orderRows .orderRow').length} rows`);
    pressCheck('14 Leave shift after a replay', $('#leaveShift'), () => S().mode === 'idle');
    // 15 timeout -> Free play
    await window.setState('shift-over');
    check('15 timeout state shows "Clock ran out"', S().phase === 'lost' && $('#endTitle').textContent === 'Clock ran out', $('#endTitle').textContent);
    pressCheck('15 Free play button closes the result card', $('#freePlayBtn'), () => S().mode === 'idle' && !$('#shiftIdle').hidden && $('#shiftEnd').hidden && $('#clockBox').classList.contains('off'), () => `mode ${S().mode}`);
    // 16 timeout -> Run shift again
    await window.setState('shift-over');
    pressCheck('16 Run shift again after a timeout', $('#againShift'), () => S().mode === 'playing' && S().phase === 'playing' && S().seed === 7, () => `seed ${S().seed}`);
    pressCheck('16 Leave shift after the replay', $('#leaveShift'), () => S().mode === 'idle');

    // 17 click a mech part in the 3D bay (real pointerdown/pointerup on the canvas).
    // __bayHover only reads: it tells which mech slot is under a point before the click.
    await window.setState('free-play');
    let mechHit = null;
    outer: for (let ny = 0.95; ny >= -0.95; ny -= 0.07) {
      for (let nx = -0.95; nx <= 0.95; nx += 0.07) {
        const key = window.__bayHover(nx, ny);
        if (!key) continue;
        const oldId = R().slots[key];
        if (!oldId) continue;
        if (!canvasClick(nx, ny)) continue;
        const j = R().job;
        if (j && j.newId === null && j.oldId === oldId) { mechHit = { key, oldId }; break outer; }
        if (j) settle();
      }
    }
    settle();
    check('17 clicking a mech part in the 3D bay cuts it off', !!mechHit && R().slots[mechHit.key] == null, mechHit ? `${mechHit.key}: ${mechHit.oldId} -> empty` : 'no mech part hit on the canvas');
    window.__refitShelf('handWeapon', 0);
    pressCheck('17 Reset bay after the 3D cut', $('#resetBtn'), () => JSON.stringify(R().spec) === defSpec);

    // 18 click a shelf part in the 3D bay (real pointerdown/pointerup on the canvas).
    // On a phone-width view the cabinets sit mostly outside the narrow view, so the rack list is the
    // phone input and this check only runs when both cabinets are in view.
    await window.setState('free-play');
    const cv = $('#view canvas');
    const rect = cv.getBoundingClientRect();
    let shelfHit = null;
    if (innerWidth > 480) {
      outer2: for (const order of [-1, 1]) {
        for (let ny = 0.95; ny >= -0.95; ny -= 0.06) {
          for (let k = 0.05; k <= 0.98; k += 0.05) {
            const nx = order * k;
            const cx = Math.round(rect.left + (nx * 0.5 + 0.5) * rect.width), cy = Math.round(rect.top + (-ny * 0.5 + 0.5) * rect.height);
            if (cx < 0 || cy < 0 || cx > innerWidth || cy > innerHeight) continue;
            if (document.elementFromPoint(cx, cy) !== cv) continue;
            if (window.__bayHover(nx, ny)) continue; // over the mech: skip, that is a cut-off click
            if (canvasClick(nx, ny)) {
              const j = R().job;
              if (j && j.newId) { shelfHit = { newId: j.newId, wasOnMech: Object.values(R().slots).includes(j.newId) }; break outer2; }
              if (j) settle();
            }
          }
        }
      }
      settle();
      const fitted = shelfHit && Object.values(R().slots).includes(shelfHit.newId);
      check('18 clicking a shelf part in the 3D bay fits it', !!fitted && !R().job, shelfHit ? `${shelfHit.newId} fitted` : 'no shelf part hit on the canvas');
    } else {
      check('18 3D shelf click skipped on the phone layout (racks list is the phone input)', true, `${innerWidth}x${innerHeight}`);
    }
    await window.setState('free-play');
    check('19 page ends clean: free play, default mech, idle', S().mode === 'idle' && JSON.stringify(R().spec) === defSpec && !R().job, '');

    // 20 panel minimize button: folds the body away so the bay below it is free, then brings it back.
    // The state is stored in browser storage so a reload keeps the panel as the player left it.
    const panelEl = $('#panel'), toggleBtn = $('#panelToggle'), bodyEl = $('#panelBody'), cv20 = $('#view canvas');
    const storedPanel = () => { try { return localStorage.getItem('repairbay.panelMin'); } catch (e) { return null; } };
    const normalisePanel = () => { if (panelEl.classList.contains('min')) toggleBtn.click(); };
    normalisePanel();
    const pr = panelEl.getBoundingClientRect();
    const bx = Math.round(Math.min(innerWidth - 4, pr.right - 24)), by = Math.round(pr.bottom - 80);
    const wasCovered = document.elementFromPoint(bx, by) !== cv20;
    pressCheck('20 Hide button minimizes the panel', toggleBtn, () => panelEl.classList.contains('min') && bodyEl.offsetParent === null
      && toggleBtn.textContent === 'Show' && toggleBtn.getAttribute('aria-expanded') === 'false'
      && panelEl.getBoundingClientRect().height < 80 && wasCovered && document.elementFromPoint(bx, by) === cv20,
      () => `${Math.round(panelEl.getBoundingClientRect().height)} px tall, bay point free: ${document.elementFromPoint(bx, by) === cv20}`);
    check('20 Hide button stores the hidden state for the next reload', storedPanel() === '1', `stored "${storedPanel()}"`);
    pressCheck('20 Show button restores the panel', toggleBtn, () => !panelEl.classList.contains('min') && bodyEl.offsetParent !== null
      && toggleBtn.textContent === 'Hide' && toggleBtn.getAttribute('aria-expanded') === 'true' && bodyEl.getBoundingClientRect().height > 80,
      () => toggleBtn.textContent);
    check('20 Show button stores the open state for the next reload', storedPanel() === '0', `stored "${storedPanel()}"`);
    // 21 keyboard: H hides and shows the panel; the button names the shortcut
    const key21 = (key) => window.dispatchEvent(new KeyboardEvent('keydown', { key, bubbles: true, cancelable: true }));
    key21('h');
    const hidByH = panelEl.classList.contains('min') && toggleBtn.textContent === 'Show' && toggleBtn.getAttribute('aria-expanded') === 'false' && storedPanel() === '1';
    key21('H');
    check('21 H key hides the panel and Shift+H shows it again', hidByH && !panelEl.classList.contains('min')
      && bodyEl.offsetParent !== null && toggleBtn.textContent === 'Hide' && storedPanel() === '0', `hidden by h: ${hidByH}`);
    check('21 toggle button names the H shortcut', toggleBtn.getAttribute('aria-keyshortcuts') === 'H' && toggleBtn.title.includes('H'), toggleBtn.title);
    // H works while the robot is busy too (the Hide button is never disabled)
    await window.setState('free-play');
  } catch (e) {
    check('selftest crashed', false, e && e.stack ? e.stack.split('\n').slice(0, 3).join(' | ') : String(e));
  } finally {
    window.setPausedForScreenshot(false);
  }
  const failed = results.filter((r) => !r.ok);
  return { total: results.length, passed: results.length - failed.length, failed: failed.length, results };
}
