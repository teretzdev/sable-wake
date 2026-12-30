(() => {
  'use strict';

  const PAGE = 24;
  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  const esc = (value) => String(value ?? '').replace(/[&<>"']/g, (ch) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[ch]));

  const state = {
    data: null,
    byId: new Map(),
    plates: [],
    entries: [],
    catLabel: {},
    category: 'all',
    query: '',
    visible: PAGE,
    filtered: [],
    rendered: 0,
    lightboxIndex: -1,
    lastFocus: null,
    toastTimer: null
  };

  const el = {
    search: $('#search-input'),
    chips: $('#filter-chips'),
    grid: $('#catalog-grid'),
    platesGrid: $('#plates-grid'),
    summary: $('#results-summary'),
    loadMore: $('#load-more'),
    loadNote: $('#load-note'),
    empty: $('#empty-state'),
    clear: $('#clear-filters'),
    emptyClear: $('#empty-clear'),
    lightbox: $('#lightbox'),
    lbImg: $('#lightbox-img'),
    lbTitle: $('#lightbox-title'),
    lbKicker: $('#lightbox-kicker'),
    lbTagline: $('#lightbox-tagline'),
    lbCopy: $('#lightbox-copy'),
    lbJump: $('#lightbox-jump'),
    lbOriginal: $('#lightbox-original'),
    lbPrev: $('#lightbox-prev'),
    lbNext: $('#lightbox-next'),
    toast: $('#toast')
  };

  init();

  async function init() {
    bindStaticEvents();
    try {
      let data = window.CATALOG_DATA || null;
      if (!data) {
        const res = await fetch('data/catalog.json');
        if (!res.ok) throw new Error(`HTTP ${res.status}`);
        data = await res.json();
      }
      setup(data);
    } catch (error) {
      console.error(error);
      el.summary.innerHTML = '<strong>Catalog could not load.</strong> Serve this folder over HTTP (not file://) and reload.';
      el.grid.innerHTML = '<div class="empty-state" style="grid-column:1/-1"><p class="empty-code">LOAD ERROR</p><h3>Catalog data is unavailable.</h3><p>Run a local server from this folder, then reopen the page.</p></div>';
      $('#master-prompt').textContent = 'Catalog data could not be loaded.';
    }
  }

  function setup(data) {
    state.data = data;
    state.entries = data.entries;
    state.plates = data.entries.filter((entry) => entry.kind === 'plate').sort((a, b) => a.id.localeCompare(b.id));
    state.entries.forEach((entry) => state.byId.set(entry.id, entry));
    data.meta.categories.forEach((category) => { state.catLabel[category.key] = category.label; });

    $$('[data-count]').forEach((node) => {
      const key = node.dataset.count;
      const value = key === 'categories' ? data.meta.categories.length : data.meta.counts[key];
      if (value != null) node.textContent = value;
    });

    $('#master-prompt').textContent = data.meta.masterPrompt;
    renderPalette(data.meta.palette);
    renderRules(data.meta.styleRules);
    renderChips();
    renderPlates();
    duplicateTicker();
    applyFilters(true);
  }

  function renderPalette(palette) {
    $('#palette-grid').innerHTML = palette.map((item) =>
      `<button class="palette-item" type="button" data-hex="${esc(item.hex)}" title="Copy ${esc(item.hex)} — ${esc(item.use)}">
        <span class="palette-chip" style="--c:${esc(item.hex)}"></span>
        <span class="palette-copy"><strong>${esc(item.name)}</strong><code>${esc(item.hex)}</code></span>
      </button>`
    ).join('');
  }

  function renderRules(rules) {
    $('#rules-grid').innerHTML = rules.map((rule, index) =>
      `<article class="rule-card">
        <span class="rule-num" aria-hidden="true">${String(index + 1).padStart(2, '0')}</span>
        <h3>${esc(rule.title)}</h3>
        <p>${esc(rule.body)}</p>
      </article>`
    ).join('');
  }

  function renderChips() {
    const counts = state.data.meta.counts;
    const chips = [{ key: 'all', label: 'All entries', count: counts.total }]
      .concat(state.data.meta.categories.map((category) => ({ key: category.key, label: category.label, count: counts.byCategory[category.key] })));
    el.chips.innerHTML = chips.map((chip) =>
      `<button class="chip${chip.key === 'all' ? ' is-active' : ''}" type="button" data-filter="${chip.key}"${chip.key === 'all' ? '' : ` data-cat="${chip.key}"`} aria-pressed="${chip.key === 'all'}">
        <span class="chip-dot" aria-hidden="true"></span>${esc(chip.label)}<span class="chip-count">${chip.count}</span>
      </button>`
    ).join('');
  }

  function renderPlates() {
    el.platesGrid.innerHTML = state.plates.map((plate, index) =>
      `<button class="plate-card" type="button" data-plate="${plate.id}" data-cat="${plate.category}" aria-label="Open ${esc(plate.name)} reference plate">
        <span class="plate-thumb">
          <img src="${esc(plate.image)}" alt="${esc(plate.name)}" ${index > 7 ? 'loading="lazy"' : ''} decoding="async">
          <span class="plate-id">${plate.id}</span>
          <span class="plate-open">Open plate ↗</span>
        </span>
        <span class="plate-meta">${esc(plate.plateType)} · ${esc(state.catLabel[plate.category])}</span>
        <span class="plate-name">${esc(plate.name)}</span>
        <span class="plate-tagline">${esc(plate.tagline)}</span>
      </button>`
    ).join('');
  }

  function duplicateTicker() {
    const track = $('#ticker-track');
    if (track) track.innerHTML += track.innerHTML;
  }

  function normalize(value) {
    return String(value ?? '').toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '');
  }

  function entryHaystack(entry) {
    const parts = [
      entry.id, entry.name, entry.tagline, entry.summary, entry.prompt,
      entry.ref, entry.plateType, entry.sourceFile, state.catLabel[entry.category],
      ...(entry.details || []), ...(entry.tags || []), ...(entry.palette || []), ...(entry.avoid || [])
    ];
    return normalize(parts.join(' '));
  }

  function computeFiltered() {
    const tokens = normalize(state.query).split(/\s+/).filter(Boolean);
    return state.entries.filter((entry) => {
      if (state.category !== 'all' && entry.category !== state.category) return false;
      if (!tokens.length) return true;
      const haystack = entryHaystack(entry);
      return tokens.every((token) => haystack.includes(token));
    });
  }

  function applyFilters(reset = true) {
    state.filtered = computeFiltered();
    if (reset) {
      state.visible = PAGE;
      state.rendered = 0;
      el.grid.innerHTML = '';
    }
    renderNextCards();
    updateResults();
  }

  function renderNextCards() {
    const batch = state.filtered.slice(state.rendered, state.visible);
    if (!batch.length) return;
    const html = batch.map((entry, index) => cardMarkup(entry, index)).join('');
    el.grid.insertAdjacentHTML('beforeend', html);
    state.rendered += batch.length;
  }

  function cardMarkup(entry, index) {
    const isPlate = entry.kind === 'plate';
    const plateId = isPlate ? entry.id : entry.ref;
    const plate = state.byId.get(plateId);
    const image = plate ? plate.image : '';
    const label = state.catLabel[entry.category] || entry.category;
    const alt = isPlate ? entry.name : `${entry.name} — reference plate ${plateId}`;
    const delay = Math.min((index % PAGE) * 22, 220);
    const checklist = (entry.details || []).map((item) => `<li>${esc(item)}</li>`).join('');
    const avoid = (entry.avoid || []).map((item) => `<li>${esc(item)}</li>`).join('');
    const paletteDetails = (entry.palette || []).map((hex) => `<span><i style="--c:${esc(hex)}"></i>${esc(hex)}</span>`).join('');
    const tags = (entry.tags || []).map((tag) => `<span class="tag">${esc(tag)}</span>`).join('');
    const swatches = (entry.palette || []).slice(0, 6).map((hex) => `<span class="swatch" style="--c:${esc(hex)}"></span>`).join('');
    return `<article class="card" id="entry-${esc(entry.id)}" data-cat="${esc(entry.category)}" data-id="${esc(entry.id)}" style="animation-delay:${delay}ms">
      <div class="card-media" data-open-plate="${esc(plateId)}" role="button" tabindex="0" aria-label="Open reference plate ${esc(plateId)}">
        <img src="${esc(image)}" alt="${esc(alt)}" loading="lazy" decoding="async">
        <span class="media-tag">${isPlate ? `Plate ${entry.id}` : `Ref ${entry.ref}`}</span>
        <span class="kind-tag">${isPlate ? 'Reference plate' : 'Asset target'}</span>
        <span class="ref-tag"><i aria-hidden="true"></i>${isPlate ? esc(entry.plateType) : `Source: ${esc(plateId)}`}</span>
        <span class="card-zoom" aria-hidden="true">↗</span>
      </div>
      <div class="card-body">
        <div class="card-topline">
          <span class="card-id">${esc(entry.id)}</span>
          <span class="card-cat">${esc(label)}</span>
          ${isPlate ? `<span class="card-plate-type">${esc(entry.plateType)}</span>` : ''}
        </div>
        <h3 class="card-title">${esc(entry.name)}</h3>
        <p class="card-tagline">${esc(entry.tagline)}</p>
        <p class="card-summary">${esc(entry.summary)}</p>
        <div class="prompt-block" data-prompt-toggle role="button" tabindex="0" aria-expanded="false">
          <div class="prompt-head"><span>Regeneration prompt</span><span class="prompt-toggle">Show full prompt</span></div>
          <p class="prompt-text">${esc(entry.prompt)}</p>
        </div>
        <details class="card-details">
          <summary>Details, avoid list, palette &amp; tags</summary>
          <div class="details-inner">
            <div><p class="details-label">Must-have details</p><ul class="checklist">${checklist}</ul></div>
            <div><p class="details-label">Avoid</p><ul class="avoid-list">${avoid}</ul></div>
            <div><p class="details-label">Palette</p><div class="detail-palette">${paletteDetails}</div></div>
            <div><p class="details-label">Tags</p><div class="tag-row">${tags}</div></div>
          </div>
        </details>
        <div class="card-foot">
          <div class="swatches" aria-label="Palette swatches">${swatches}</div>
          <div class="card-actions">
            <button class="btn btn-primary btn-sm btn-copy" type="button" data-copy-id="${esc(entry.id)}">Copy prompt</button>
            <button class="btn btn-ghost btn-sm" type="button" data-open-plate="${esc(plateId)}">Plate ${esc(plateId)} ↗</button>
          </div>
        </div>
      </div>
    </article>`;
  }

  function updateResults() {
    const total = state.filtered.length;
    const activeLabel = state.category === 'all' ? 'all categories' : state.catLabel[state.category];
    const queryPart = state.query.trim() ? ` matching “${esc(state.query.trim())}”` : '';
    el.summary.innerHTML = total
      ? `<strong>${total}</strong> ${total === 1 ? 'entry' : 'entries'} · ${esc(activeLabel)}${queryPart}`
      : `No entries · ${esc(activeLabel)}${queryPart}`;
    const hasFilters = state.category !== 'all' || state.query.trim() !== '';
    el.clear.hidden = !hasFilters;
    el.empty.hidden = total !== 0;
    el.grid.hidden = total === 0;
    el.loadMore.hidden = state.rendered >= total || total === 0;
    el.loadNote.textContent = total ? `Showing ${state.rendered} of ${total} ${total === 1 ? 'entry' : 'entries'}` : '';
    el.chips.querySelectorAll('.chip').forEach((chip) => {
      const active = chip.dataset.filter === state.category;
      chip.classList.toggle('is-active', active);
      chip.setAttribute('aria-pressed', String(active));
    });
  }

  function clearAll() {
    state.category = 'all';
    state.query = '';
    el.search.value = '';
    applyFilters(true);
  }

  async function copyText(text, trigger, toastMessage) {
    let ok = false;
    try {
      if (navigator.clipboard && window.isSecureContext) {
        await navigator.clipboard.writeText(text);
        ok = true;
      }
    } catch (_) { ok = false; }
    if (!ok) {
      const area = document.createElement('textarea');
      area.value = text;
      area.setAttribute('readonly', '');
      area.style.cssText = 'position:fixed;top:-1000px;left:-1000px;opacity:0';
      document.body.appendChild(area);
      area.select();
      try { ok = document.execCommand('copy'); } catch (_) { ok = false; }
      area.remove();
    }
    showToast(ok ? toastMessage : 'Copy failed. Select the prompt text and copy it manually.');
    if (ok && trigger) flashCopied(trigger);
    return ok;
  }

  function flashCopied(button) {
    if (button.dataset.originalText == null) button.dataset.originalText = button.textContent;
    button.textContent = 'Copied!';
    button.classList.add('is-copied');
    window.setTimeout(() => {
      button.textContent = button.dataset.originalText;
      button.classList.remove('is-copied');
    }, 1500);
  }

  function showToast(message) {
    el.toast.textContent = message;
    el.toast.classList.add('is-visible');
    window.clearTimeout(state.toastTimer);
    state.toastTimer = window.setTimeout(() => el.toast.classList.remove('is-visible'), 2300);
  }

  function togglePrompt(block) {
    const open = block.classList.toggle('is-open');
    block.setAttribute('aria-expanded', String(open));
    const hint = $('.prompt-toggle', block);
    if (hint) hint.textContent = open ? 'Collapse prompt' : 'Show full prompt';
  }

  function openLightbox(plateId, trigger) {
    const index = state.plates.findIndex((plate) => plate.id === plateId);
    if (index < 0) return;
    state.lightboxIndex = index;
    state.lastFocus = trigger || document.activeElement;
    updateLightbox();
    el.lightbox.hidden = false;
    document.body.classList.add('modal-open');
    $('.lightbox-close', el.lightbox).focus();
  }

  function updateLightbox() {
    const plate = state.plates[state.lightboxIndex];
    if (!plate) return;
    el.lbImg.src = plate.image;
    el.lbImg.alt = plate.name;
    el.lbKicker.textContent = `${plate.plateType} · ${plate.id} · ${state.catLabel[plate.category]}`;
    el.lbTitle.textContent = plate.name;
    el.lbTagline.textContent = plate.tagline;
    el.lbCopy.dataset.copyPlate = plate.id;
    el.lbCopy.textContent = 'Copy plate prompt';
    el.lbCopy.classList.remove('is-copied');
    el.lbJump.dataset.jumpPlate = plate.id;
    el.lbJump.href = `#catalog`;
    el.lbOriginal.href = plate.sourceUrl;
    el.lbJump.textContent = `Find ${plate.id} in catalog`;
    const dialog = $('.lightbox-dialog', el.lightbox);
    if (dialog) dialog.scrollTop = 0;
  }

  function stepLightbox(delta) {
    if (state.lightboxIndex < 0) return;
    const count = state.plates.length;
    state.lightboxIndex = (state.lightboxIndex + delta + count) % count;
    updateLightbox();
  }

  function closeLightbox() {
    if (el.lightbox.hidden) return;
    el.lightbox.hidden = true;
    document.body.classList.remove('modal-open');
    state.lightboxIndex = -1;
    if (state.lastFocus && document.contains(state.lastFocus)) state.lastFocus.focus();
  }

  function jumpToPlate(plateId) {
    closeLightbox();
    state.category = 'all';
    state.query = plateId;
    el.search.value = plateId;
    applyFilters(true);
    window.setTimeout(() => {
      const target = $(`#entry-${plateId}`);
      if (target) {
        target.scrollIntoView({ behavior: 'smooth', block: 'center' });
        target.classList.add('is-target');
        window.setTimeout(() => target.classList.remove('is-target'), 2400);
      }
    }, 90);
  }

  function bindStaticEvents() {
    // Search (short debounce keeps typing smooth with 155 entries)
    let searchTimer = null;
    el.search.addEventListener('input', () => {
      window.clearTimeout(searchTimer);
      searchTimer = window.setTimeout(() => {
        state.query = el.search.value;
        applyFilters(true);
      }, 90);
    });
    el.search.addEventListener('keydown', (event) => {
      if (event.key === 'Escape') {
        el.search.value = '';
        state.query = '';
        applyFilters(true);
      }
    });

    el.clear.addEventListener('click', clearAll);
    el.emptyClear.addEventListener('click', clearAll);

    el.loadMore.addEventListener('click', () => {
      state.visible += PAGE;
      renderNextCards();
      updateResults();
    });

    el.chips.addEventListener('click', (event) => {
      const chip = event.target.closest('[data-filter]');
      if (!chip) return;
      state.category = chip.dataset.filter;
      applyFilters(true);
    });

    document.addEventListener('click', (event) => {
      const palette = event.target.closest('[data-hex]');
      if (palette) {
        copyText(palette.dataset.hex, null, `Copied ${palette.dataset.hex}`);
        return;
      }
      const masterCopy = event.target.closest('[data-copy="master-prompt"]');
      if (masterCopy) {
        copyText(state.data ? state.data.meta.masterPrompt : '', masterCopy, 'Copied the master style prompt');
        return;
      }
      const plateCard = event.target.closest('.plate-card[data-plate]');
      if (plateCard) {
        openLightbox(plateCard.dataset.plate, plateCard);
        return;
      }
    });

    // Catalog grid: copy, prompt expand, lightbox triggers
    el.grid.addEventListener('click', (event) => {
      const copyBtn = event.target.closest('[data-copy-id]');
      if (copyBtn) {
        const entry = state.byId.get(copyBtn.dataset.copyId);
        if (entry) copyText(entry.prompt, copyBtn, `Copied ${entry.id} — ${entry.name}`);
        return;
      }
      const promptBlock = event.target.closest('[data-prompt-toggle]');
      if (promptBlock) {
        togglePrompt(promptBlock);
        return;
      }
      const opener = event.target.closest('[data-open-plate]');
      if (opener) openLightbox(opener.dataset.openPlate, opener);
    });

    el.grid.addEventListener('keydown', (event) => {
      if (event.key !== 'Enter' && event.key !== ' ') return;
      const promptBlock = event.target.closest('[data-prompt-toggle]');
      const opener = event.target.closest('.card-media[data-open-plate]');
      if (promptBlock) {
        event.preventDefault();
        togglePrompt(promptBlock);
      } else if (opener) {
        event.preventDefault();
        openLightbox(opener.dataset.openPlate, opener);
      }
    });

    // Lightbox controls
    $$('[data-close-modal]', el.lightbox).forEach((node) => node.addEventListener('click', closeLightbox));
    el.lbPrev.addEventListener('click', () => stepLightbox(-1));
    el.lbNext.addEventListener('click', () => stepLightbox(1));
    el.lbCopy.addEventListener('click', () => {
      const plate = state.byId.get(el.lbCopy.dataset.copyPlate);
      if (plate) copyText(plate.prompt, el.lbCopy, `Copied ${plate.id} plate prompt`);
    });
    el.lbJump.addEventListener('click', (event) => {
      event.preventDefault();
      jumpToPlate(el.lbJump.dataset.jumpPlate);
    });

    document.addEventListener('keydown', (event) => {
      const modalOpen = !el.lightbox.hidden;
      if (modalOpen) {
        if (event.key === 'Escape') { event.preventDefault(); closeLightbox(); }
        else if (event.key === 'ArrowLeft') { stepLightbox(-1); }
        else if (event.key === 'ArrowRight') { stepLightbox(1); }
        else if (event.key === 'Tab') trapFocus(event);
        return;
      }
      const tag = (event.target.tagName || '').toLowerCase();
      if (event.key === '/' && !['input', 'textarea', 'select'].includes(tag)) {
        event.preventDefault();
        el.search.focus();
        el.search.scrollIntoView({ behavior: 'smooth', block: 'center' });
      }
    });
  }

  function trapFocus(event) {
    const focusable = $$('button, a[href], input, [tabindex]:not([tabindex="-1"])', el.lightbox)
      .filter((node) => !node.hidden && node.offsetParent !== null);
    if (!focusable.length) return;
    const first = focusable[0];
    const last = focusable[focusable.length - 1];
    if (event.shiftKey && document.activeElement === first) {
      event.preventDefault();
      last.focus();
    } else if (!event.shiftKey && document.activeElement === last) {
      event.preventDefault();
      first.focus();
    }
  }
})();
