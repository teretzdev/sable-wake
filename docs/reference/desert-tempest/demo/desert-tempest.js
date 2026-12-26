// DesertTempest viewer: loads desert-tempest.json and renders locations, entries, Motorhog rules and sources.
const DATA_URL = '/data/DesertTempest/desert-tempest.json';
const rawUrl = (name) => `/data/DesertTempest/raw/${name}.json`;
const reduceMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

const $ = (sel, root = document) => root.querySelector(sel);

function el(tag, attrs = {}, ...children) {
  const node = document.createElement(tag);
  for (const [k, v] of Object.entries(attrs || {})) {
    if (v == null || v === false) continue;
    if (k === 'class') node.className = v;
    else if (k === 'text') node.textContent = v;
    else if (k === 'dataset') Object.assign(node.dataset, v);
    else if (k.startsWith('on') && typeof v === 'function') node.addEventListener(k.slice(2), v);
    else node.setAttribute(k, v === true ? '' : v);
  }
  for (const c of children.flat(Infinity)) {
    if (c == null || c === false) continue;
    node.append(c.nodeType ? c : document.createTextNode(String(c)));
  }
  return node;
}

// ---------- WorldSmith raw text (lazy) ----------
const rawCache = new Map();
function loadRaw(name) {
  if (!rawCache.has(name)) {
    rawCache.set(name, fetch(rawUrl(name)).then(async (res) => {
      if (!res.ok) throw new Error(`HTTP ${res.status}`);
      const data = await res.json();
      return { text: data.text || '', title: data.title || name };
    }));
  }
  return rawCache.get(name);
}

function lazyRaw(name, { cls = 'source', summary = 'WorldSmith source', bodyClass = 'source-body' } = {}) {
  const body = el('div', { class: bodyClass }, el('p', { text: 'Loading…' }));
  const sum = el('summary', {}, ...(Array.isArray(summary) ? summary : [summary]));
  const det = el('details', { class: cls }, sum, body);
  det.addEventListener('toggle', async () => {
    if (!det.open || det.dataset.loaded === '1') return;
    det.dataset.loaded = '1';
    try {
      const raw = await loadRaw(name);
      body.replaceChildren(el('pre', { class: 'raw-text', text: raw.text }));
    } catch (err) {
      det.dataset.loaded = '0';
      body.replaceChildren(el('p', { text: `Could not load raw/${name}.json (${err.message}).` }));
    }
  });
  return det;
}

function fmtDate(iso) {
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return '';
  const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
  const p = (n) => String(n).padStart(2, '0');
  return `${d.getUTCDate()} ${months[d.getUTCMonth()]} ${d.getUTCFullYear()}, ${p(d.getUTCHours())}:${p(d.getUTCMinutes())} UTC`;
}

// ---------- hero + nav ----------
function renderHero(data) {
  $('#eyebrow').textContent = data.eyebrow;
  $('#title').textContent = data.title;
  $('#subtitle').textContent = data.subtitle;
  $('#intro').replaceChildren(...data.intro.map((t) => el('p', { text: t })));
  $('#facts').replaceChildren(...data.facts.map((f) => el('li', {},
    el('span', { class: 'k', text: f.label }),
    el('span', { class: 'v', text: f.value }))));
  const note = $('#draft-note');
  if (note) note.textContent = data.draftNote || '';
}

function renderNav() {
  const links = [...document.querySelectorAll('section[data-nav]')].map((s) =>
    el('a', { href: `#${s.id}` }, s.dataset.nav));
  $('#topnav-links').replaceChildren(...links);
}

function initNavSpy() {
  const links = [...document.querySelectorAll('#topnav-links a')];
  const sections = [...document.querySelectorAll('section[data-nav]')];
  let ticking = false;
  let lastCurrent = null;
  const update = () => {
    ticking = false;
    const y = window.scrollY + 110;
    let current = sections[0]?.id;
    for (const s of sections) {
      if (s.getBoundingClientRect().top + window.scrollY <= y) current = s.id;
    }
    if (window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 4) {
      current = sections[sections.length - 1].id;
    }
    for (const a of links) {
      const on = a.getAttribute('href') === `#${current}`;
      a.classList.toggle('is-active', on);
      if (on) a.setAttribute('aria-current', 'true'); else a.removeAttribute('aria-current');
    }
    // keep the active pill in view when the nav strip scrolls sideways
    if (current !== lastCurrent) {
      lastCurrent = current;
      const strip = $('#topnav-links');
      const active = links.find((a) => a.getAttribute('href') === `#${current}`);
      if (strip && active && strip.scrollWidth > strip.clientWidth + 2) {
        const sr = strip.getBoundingClientRect(), ar = active.getBoundingClientRect();
        strip.scrollLeft = Math.max(0, strip.scrollLeft + (ar.left - sr.left) - (strip.clientWidth - active.offsetWidth) / 2);
      }
    }
  };
  const onScroll = () => {
    if (!ticking) { ticking = true; requestAnimationFrame(update); }
  };
  window.addEventListener('scroll', onScroll, { passive: true });
  window.addEventListener('resize', onScroll);
  update();
}

function jumpTo(target) {
  const node = document.getElementById(target);
  if (!node) return;
  node.scrollIntoView({ behavior: reduceMotion ? 'auto' : 'smooth', block: 'start' });
  node.classList.remove('is-flash');
  void node.offsetWidth;
  node.classList.add('is-flash');
  node.addEventListener('animationend', () => node.classList.remove('is-flash'), { once: true });
}

let filterApi = null; // set by initFilters; lets openEntry and printing reset the filter

function openEntry(file) {
  const node = document.getElementById(`entry-${file}`);
  if (!node) return;
  if (node.hidden && filterApi) filterApi.reset();
  const det = node.querySelector('details.entry-text');
  if (det) det.open = true;
  jumpTo(`entry-${file}`);
}

// ---------- cross-links between entries ----------
function buildXref(data) {
  const m = new Map();
  for (const list of Object.values(data.sections)) for (const e of list) m.set(e.n, { file: e.file, title: e.title });
  return m;
}

function withXrefs(text, xref) {
  if (!xref || !text) return [text];
  // Links: "(09)", "(area 37)", "entry 52", "location 33". Any number that is not a known entry is left as plain text.
  const re = /\((?:area[ \t]+)?(\d{2,3})\)|\b(?:entry|entries|location)[ \t]+(\d{2,3})\b/gi;
  const out = [];
  let last = 0;
  let m;
  while ((m = re.exec(text))) {
    const num = m[1] || m[2];
    const hit = xref.get(num);
    if (!hit) continue;
    if (m.index > last) out.push(text.slice(last, m.index));
    const a = el('a', { class: 'xref', href: `#entry-${hit.file}`, title: `Open entry ${num} · ${hit.title}`, text: m[0] });
    a.addEventListener('click', (ev) => { ev.preventDefault(); openEntry(hit.file); });
    out.push(a);
    last = m.index + m[0].length;
  }
  if (last < text.length) out.push(text.slice(last));
  return out;
}

// ---------- entry text formatting ----------
const STAT_RE = /^(Hit Points|Armor Class|STR|DEX|CON|INT|WIS|CHA|Senses|Languages|Speed|Skills|Saving Throws|Damage [A-Za-z]+|Condition Immunities|Challenge Rating|Experience Points|Initiative|Proficiency Bonus|CR)\b/;

function renderEntryBody(body, headings, xref = null) {
  const set = new Set(headings || []);
  const paras = (body || '').split(/\n\s*\n/).map((s) => s.trim()).filter(Boolean);
  const out = [];
  let stats = [];
  const flushStats = () => {
    if (stats.length) {
      out.push(el('div', { class: 'stat-line' }, stats.map((s) => el('span', { class: 'stat', text: s }))));
      stats = [];
    }
  };
  for (const p of paras) {
    if (!p.includes('\n') && STAT_RE.test(p) && p.length <= 90) {
      stats.push(p.replace(/\s+/g, ' '));
      continue;
    }
    flushStats();
    if (!p.includes('\n') && (set.has(p) || /^Tier \d+$/.test(p))) {
      out.push(el('h4', { class: 'entry-h', text: p }));
      continue;
    }
    if (p.includes('\n')) {
      const lines = p.split('\n').map((s) => s.trim().replace(/^[-•*]\s+/, '')).filter(Boolean);
      if (lines.length >= 2) {
        out.push(el('ul', { class: 'entry-list' }, lines.map((l) => el('li', {}, withXrefs(l, xref)))));
        continue;
      }
    }
    out.push(el('p', {}, withXrefs(p, xref)));
  }
  flushStats();
  return out;
}

function entryCard(e, headings, { wide = false, open = false } = {}, xref = null) {
  const det = el('details', { class: 'entry-text' },
    el('summary', {}, `Read the WorldSmith entry · ${Number(e.chars).toLocaleString('en-US')} chars`),
    el('div', { class: 'entry-body' }, renderEntryBody(e.body, headings, xref)));
  if (open) det.open = true;
  return el('article', { class: `card panel entry${wide ? ' is-wide' : ''}`, id: `entry-${e.file}`, dataset: { gen: e.generator, loc: e.location } },
    el('div', { class: 'card-head' },
      el('div', {}, el('span', { class: 'kicker', text: `${e.label} · ${e.locationName}` }), el('h3', { text: e.title })),
      el('span', { class: 'badge', text: `#${e.n}` })),
    e.subtitle ? el('p', { class: 'sub', text: e.subtitle }) : null,
    det,
    lazyRaw(e.file, { summary: `WorldSmith source · ${e.generator}` }));
}

// ---------- sections ----------
function renderLocations(data) {
  const all = Object.values(data.sections).flat();
  const cards = data.locations.map((loc) => {
    const maps = loc.maps.map((m) => el('figure', {},
      el('a', { href: m.url, target: '_blank', rel: 'noreferrer', title: 'Open the map full size' },
        el('img', { src: m.url, alt: `${m.title} labeled map`, loading: 'lazy' })),
      el('figcaption', { text: `${m.title} · ${m.px[0]}x${m.px[1]} px · ${m.cells[0]}x${m.cells[1]} cells (128 px grid)` })));
    const keys = loc.keys.length
      ? [
        el('p', { class: 'meta-label', text: `Map keys · ${loc.keys.length}` }),
        el('ul', { class: 'keys' }, loc.keys.map((k) => el('li', {},
          el('span', { class: 'k', text: k.key }),
          el('span', { text: k.reads }))))
      ]
      : [el('p', { class: 'summary', text: 'No map: this is the open dune country between the sites.' })];
    const entries = all.filter((e) => e.location === loc.id);
    const chips = entries.map((e) => {
      const b = el('button', { class: 'jump', type: 'button', 'data-kind': e.generator, title: `Open ${e.title}` },
        el('span', { class: 'jump-tag', text: e.n }),
        el('span', { text: e.title }));
      b.addEventListener('click', () => openEntry(e.file));
      return b;
    });
    return el('article', { class: 'card is-wide panel loc-card', id: `loc-${loc.id}` },
      el('div', { class: 'loc-head' },
        el('div', {},
          el('span', { class: 'kicker', text: 'Draft location' }),
          el('h3', { text: loc.name }),
          el('p', { class: 'sub', text: loc.role })),
        el('span', { class: 'badge teal', text: loc.status })),
      el('p', { class: 'summary', text: loc.blurb }),
      el('div', { class: 'loc-body' },
        loc.maps.length ? el('div', { class: 'loc-maps' }, maps) : null,
        el('div', { class: 'loc-info' },
          keys,
          el('p', { class: 'meta-label', text: `Entries here · ${entries.length}` }),
          el('div', { class: 'dp-links' }, chips))));
  });
  $('#locations-body').replaceChildren(...cards);
}

function renderSection(id, list, headings, opts = {}, xref = null) {
  $(`#${id}-body`).replaceChildren(...list.map((e) => entryCard(e, headings, opts, xref)));
}

function renderStory(data, xref = null) {
  const s = data.sections.story[0];
  $('#story-body').replaceChildren(entryCard(s, data.headings, { wide: true, open: true }, xref));
}

function renderMotorhog(data) {
  const m = data.motorhog;
  const modes = el('div', { class: 'mh-modes' }, m.modes.map((x) => el('article', { class: 'panel mh-mode' },
    el('span', { class: 'kicker', text: 'Game mode' }),
    el('h3', { text: x.name }),
    el('p', { text: x.text }))));

  const vhead = el('thead', {}, el('tr', {}, ['Vehicle', 'Level', 'Price', 'Size', 'Crew', 'Speed', 'Stats', 'Notes'].map((h) => el('th', { text: h }))));
  const vrows = el('tbody', {}, m.vehicles.map((v) => el('tr', {},
    el('td', { text: v.name }), el('td', { text: v.level }), el('td', { text: v.price }), el('td', { text: v.size }),
    el('td', { text: v.crew }), el('td', { text: v.speed }), el('td', { text: v.stats }), el('td', { text: v.note }))));
  const vehicles = el('article', { class: 'panel mh-panel' },
    el('span', { class: 'kicker', text: 'Combustion vehicles' }),
    el('h3', { text: 'Motorhog vehicles' }),
    el('div', { class: 'mh-scroll' }, el('table', { class: 'mh-table' }, vhead, vrows)),
    el('p', { class: 'mh-note', text: m.vehiclesNote }));

  const whead = el('thead', {}, el('tr', {}, ['Weapon', 'Item', 'Price', 'Aim', 'Load', 'Launch'].map((h) => el('th', { text: h }))));
  const wrows = el('tbody', {}, m.weapons.map((w) => el('tr', {},
    el('td', { text: w.name }), el('td', { text: w.item }), el('td', { text: w.price }),
    el('td', { text: w.aim }), el('td', { text: w.load }), el('td', { text: w.launch }))));
  const weapons = el('article', { class: 'panel mh-panel' },
    el('span', { class: 'kicker', text: 'Mounted siege weapons' }),
    el('h3', { text: 'Mounted siege weapons' }),
    el('div', { class: 'mh-scroll' }, el('table', { class: 'mh-table' }, whead, wrows)));

  const extras = el('article', { class: 'panel mh-panel' },
    el('span', { class: 'kicker', text: 'Actions, bonus items and obstacles' }),
    el('p', { class: 'meta-label', text: 'Racing and rally actions' }),
    el('ul', { class: 'chips' }, m.actions.map((a) => el('li', { text: a }))),
    el('p', { class: 'meta-label', text: 'Bonus items (d20)' }),
    el('ul', { class: 'chips magic' }, m.bonus.map((b) => el('li', { text: `${b[0]} · ${b[1]}` }))),
    el('p', { class: 'meta-label', text: 'Obstacle examples' }),
    el('ul', { class: 'chips' }, m.obstacles.map((o) => el('li', { text: o }))),
    el('p', { class: 'mh-note', text: m.credit }));

  $('#motorhog-body').replaceChildren(modes, vehicles, weapons, extras);
}

function renderSources(data) {
  const rows = data.generators.map((g) => lazyRaw(g.file, {
    cls: 'source source-row',
    summary: [
      el('span', { class: 's-num', text: g.file.slice(0, 2) }),
      el('span', { class: 's-gen', text: g.generator }),
      el('span', { class: 's-title', text: g.title }),
      el('span', { class: 's-date', text: fmtDate(g.capturedAt) })
    ]
  }));
  $('#sources-body').replaceChildren(el('div', { class: 'panel sources-panel' }, rows));
}

function renderRaceNight(data) {
  const rn = data.raceNight;
  const host = $('#race-night-body');
  if (!rn || !host) return;
  const table = (t) => el('div', { class: 'mh-scroll' }, el('table', { class: 'mh-table' },
    el('thead', {}, el('tr', {}, t.head.map((h) => el('th', { text: h })))),
    el('tbody', {}, t.rows.map((row) => el('tr', {}, row.map((c) => el('td', { text: c })))))));
  const panel = (kicker, title, ...body) => el('article', { class: 'panel mh-panel' },
    el('span', { class: 'kicker', text: kicker }), title ? el('h3', { text: title }) : null, ...body);
  host.replaceChildren(
    panel('Tempest Cup · Festival of Spurs and Smoke', rn.title, el('p', { class: 'rn-text', text: rn.intro }), el('p', { class: 'mh-note', text: rn.credit })),
    panel('The night at a glance', 'The Tempest Cup at a glance', table({ head: ['Step', 'What', 'Entries'], rows: rn.steps })),
    ...rn.events.map((ev) => panel(ev.mode, ev.name, el('p', { class: 'rn-text', text: ev.text }), table(ev.table), el('p', { class: 'mh-note', text: ev.rivals }))),
    panel('Crews and vehicles', 'The field', table(rn.crews)),
    panel('Purse, prizes and consequences', 'Payout', el('ul', { class: 'entry-list' }, rn.payout.map((p) => el('li', { text: p })))),
    panel('Optional', 'Simple 5e-style race version', table(rn.fiveE))
  );
}

// ---------- search and filters ----------
function initFilters(data) {
  const bar = $('#toolbar');
  if (!bar) return;
  const q = $('#filter-q'), kind = $('#filter-kind'), site = $('#filter-site'), count = $('#filter-count'), clear = $('#filter-clear');
  const PLURAL = { npc: 'NPCs', shop: 'Shops', group: 'Factions', encounter: 'Events', dungeon: 'Dungeons', treasure: 'Treasures', trap: 'Traps', quest: 'Quests', story: 'Stories', monster: 'Monsters' };
  const kinds = new Map();
  const sites = new Map();
  for (const list of Object.values(data.sections)) for (const e of list) {
    if (!kinds.has(e.generator)) kinds.set(e.generator, PLURAL[e.generator] || e.label + 's');
    sites.set(e.location, e.locationName);
  }
  const addOptions = (select, all, map, sort) => {
    select.append(el('option', { value: '', text: all }));
    const rows = [...map.entries()];
    if (sort) rows.sort((a, b) => a[1].localeCompare(b[1]));
    rows.forEach(([v, l]) => select.append(el('option', { value: v, text: l })));
  };
  addOptions(kind, 'All types', kinds, true);
  addOptions(site, 'All sites', sites, false);
  const cards = [...document.querySelectorAll('article.entry')].map((c) => ({
    el: c, section: c.closest('section'),
    text: ['.kicker', 'h3', '.sub', '.entry-body'].map((s) => c.querySelector(s)?.textContent || '').join(' ').toLowerCase()
  }));
  const totals = new Map();
  for (const c of cards) totals.set(c.section, (totals.get(c.section) || 0) + 1);
  const counters = new Map();
  for (const sec of totals.keys()) {
    const h = sec.querySelector('h2');
    if (!h) continue;
    const span = el('span', { class: 'sec-count' });
    h.append(span);
    counters.set(sec, span);
  }
  let firstHit = null;
  const apply = () => {
    const words = q.value.trim().toLowerCase().split(/\s+/).filter(Boolean);
    const kv = kind.value, sv = site.value;
    const any = words.length > 0 || kv || sv;
    const shownPer = new Map();
    let shown = 0;
    firstHit = null;
    for (const c of cards) {
      const ok = words.every((w) => c.text.includes(w)) && (!kv || c.el.dataset.gen === kv) && (!sv || c.el.dataset.loc === sv);
      c.el.hidden = !ok;
      if (!ok) continue;
      shown++;
      shownPer.set(c.section, (shownPer.get(c.section) || 0) + 1);
      if (!firstHit) firstHit = c.el;
    }
    count.textContent = any ? `Showing ${shown} of ${cards.length} entries` : `${cards.length} entries`;
    clear.hidden = !any;
    for (const [sec, span] of counters) {
      const t = totals.get(sec) || 0, s = shownPer.get(sec) || 0;
      span.textContent = any ? ` · ${s} of ${t}` : '';
      sec.classList.toggle('is-empty', any && s === 0);
    }
  };
  q.addEventListener('input', apply);
  q.addEventListener('search', apply);
  kind.addEventListener('change', apply);
  site.addEventListener('change', apply);
  q.addEventListener('keydown', (ev) => {
    if (ev.key === 'Enter' && firstHit) { ev.preventDefault(); firstHit.scrollIntoView({ behavior: reduceMotion ? 'auto' : 'smooth', block: 'start' }); }
    else if (ev.key === 'Escape') { q.value = ''; apply(); }
  });
  clear.addEventListener('click', () => { filterApi.reset(); q.focus(); });
  filterApi = {
    value: () => ({ q: q.value, kind: kind.value, site: site.value }),
    set: (v) => { q.value = v.q; kind.value = v.kind; site.value = v.site; apply(); },
    reset: () => { q.value = ''; kind.value = ''; site.value = ''; apply(); }
  };
  bar.hidden = false;
  apply();
}

// ---------- print: clear the filter, open every entry text, then restore ----------
function initPrint() {
  let savedFilter = null;
  window.addEventListener('beforeprint', () => {
    savedFilter = filterApi ? filterApi.value() : null;
    if (filterApi) filterApi.reset();
    document.querySelectorAll('details.entry-text:not([open])').forEach((d) => { d.open = true; d.dataset.printOpen = '1'; });
  });
  window.addEventListener('afterprint', () => {
    document.querySelectorAll('details.entry-text[data-print-open]').forEach((d) => { d.open = false; delete d.dataset.printOpen; });
    if (filterApi && savedFilter) filterApi.set(savedFilter);
    savedFilter = null;
  });
}

// ---------- boot ----------
async function main() {
  const status = $('#status');
  try {
    const res = await fetch(DATA_URL);
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    const data = await res.json();
    const xref = buildXref(data);
    renderHero(data);
    renderNav();
    renderLocations(data);
    renderSection('people', data.sections.people, data.headings, {}, xref);
    renderSection('shops', data.sections.shops, data.headings, {}, xref);
    renderSection('factions', data.sections.factions, data.headings, {}, xref);
    renderSection('events', data.sections.events, data.headings, {}, xref);
    renderSection('dungeons', data.sections.dungeons, data.headings, { open: true }, xref);
    renderSection('treasures', data.sections.treasures, data.headings, {}, xref);
    renderSection('traps', data.sections.traps, data.headings, {}, xref);
    renderSection('quests', data.sections.quests, data.headings, {}, xref);
    renderStory(data, xref);
    renderSection('bestiary', data.sections.bestiary, data.headings, {}, xref);
    renderMotorhog(data);
    renderRaceNight(data);
    renderSources(data);
    for (const s of document.querySelectorAll('section[data-nav]')) s.hidden = false;
    status.remove();
    initNavSpy();
    initFilters(data);
    initPrint();
  } catch (err) {
    console.error(err);
    if (status) {
      status.classList.add('is-error');
      status.replaceChildren(
        el('strong', { text: 'Could not load DesertTempest. ' }),
        el('span', { text: `${err.message || err} ` }),
        el('span', { text: 'Serve the VerdantAI folder over HTTP and open /demo/desert-tempest.html.' })
      );
    }
  }
}

main();
