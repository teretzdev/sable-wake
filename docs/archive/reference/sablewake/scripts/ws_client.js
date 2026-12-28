// Worldsmith browser-side client helpers. Paste into the signed-in worldsmith.io tab
// (preview_debug evaluate). It generates content through the Worldsmith API, converts
// the completion JSON into Worldsmith "box" items, saves it to My Creations and files it
// in the Sablewake folder. Results are kept in window.__wsJobs for collection.
(function () {
  var K = '3140e29b-42ed-4146-9009-a6cb77012fb1';
  var API = 'https://api.worldsmith.io';
  var WEB = 'https://www.worldsmith.io';
  window.__wsJobs = window.__wsJobs || {};
  window.__wsQueue = window.__wsQueue || [];
  window.__wsBusy = false;

  function pe(text, fmt) {
    var ch = { text: String(text) };
    if (fmt) ch.textFormat = fmt;
    return { type: 'paragraph', children: [ch] };
  }

  function buildBoxes(title, c, contentType) {
    function uid() { return crypto.randomUUID(); }
    var items = {};
    var rootId = uid();
    var root = {
      type: 'section', name: title, childrenIds: [], parentId: null, content_type: contentType,
      header: { title: [pe(title, 'h1')], showTitle: true, styles: { borderBottom: '1px solid #882619' } },
      id: rootId,
      customStyles: { default: { backgroundColor: 'transparent', border: 'none' }, collapsible: false, isCollapsed: false, alternatingCollapsedBackground: 'white' }
    };
    items[rootId] = root;

    function addSimple(paras) {
      var id = uid();
      items[id] = { type: 'simple', content: paras, parentId: rootId, id: id };
      root.childrenIds.push(id);
      return id;
    }
    function addLine() {
      var id = uid();
      items[id] = { type: 'line', parentId: rootId, styles: { background: 'linear-gradient(to right, #9D2A1F, transparent)', border: 'none', height: '4px', width: '100%' }, id: id };
      root.childrenIds.push(id);
    }
    function addTable(headers, rows) {
      var id = uid();
      items[id] = {
        type: 'table',
        content: { cells: [headers.map(function (h) { return { content: [pe(h, 'h4')], isHeader: true }; })].concat(rows.map(function (r) {
          return r.map(function (v) { return { content: [pe(v == null ? '' : String(v), 'paragraph')], isHeader: false }; });
        })) },
        parentId: rootId, id: id
      };
      root.childrenIds.push(id);
    }
    function human(k) {
      return String(k).replace(/_/g, ' ').replace(/([a-z0-9])([A-Z])/g, '$1 $2').replace(/^./, function (x) { return x.toUpperCase(); });
    }
    function isScalar(v) { return v == null || typeof v !== 'object'; }
    function flat(v) {
      if (Array.isArray(v)) return v.map(function (x) { return isScalar(x) ? String(x) : JSON.stringify(x); }).join(', ');
      return String(v);
    }
    function isTabular(arr) {
      return arr.length > 0 && arr.every(function (it) {
        return it && typeof it === 'object' && !Array.isArray(it) &&
          Object.values(it).every(function (v) { return isScalar(v) || (Array.isArray(v) && v.every(isScalar)); });
      });
    }
    function addText(v) {
      var parts = String(v).split(/\n{2,}/).map(function (s) { return s.trim(); }).filter(Boolean);
      if (!parts.length) parts.push('—');
      addSimple(parts.map(function (p) { return pe(p, 'paragraph'); }));
    }
    function addBlock(label, depth) {
      addSimple([pe(label, depth <= 1 ? 'underline-h2' : 'h3')]);
    }
    function walkVal(label, v, depth) {
      if (v == null || v === '') return;
      if (typeof v === 'string') {
        if (v.length <= 90 && v.indexOf('\n') < 0 && label) { addSimple([pe(label + ': ' + v, 'paragraph')]); }
        else { if (label) addBlock(label, depth); addText(v); }
        return;
      }
      if (typeof v === 'number' || typeof v === 'boolean') { addSimple([pe((label ? label + ': ' : '') + String(v), 'paragraph')]); return; }
      if (Array.isArray(v)) {
        if (!v.length) return;
        if (v.every(isScalar)) { if (label) addBlock(label, depth); addSimple(v.map(function (x) { return pe('• ' + x, 'paragraph'); })); return; }
        if (isTabular(v)) {
          if (label) addBlock(label, depth);
          var cols = [];
          v.forEach(function (o) { Object.keys(o).forEach(function (k) { if (cols.indexOf(k) < 0) cols.push(k); }); });
          addTable(cols.map(human), v.map(function (o) { return cols.map(function (col) { return flat(o[col]); }); }));
          return;
        }
        if (label) addBlock(label, depth);
        v.forEach(function (it, i) {
          if (it && typeof it === 'object' && !Array.isArray(it)) {
            var nmKey = ['name', 'title', 'label', 'roll', 'range', 'date', 'entry', 'event'].find(function (k) { return typeof it[k] === 'string' || typeof it[k] === 'number'; });
            var nm = nmKey ? String(it[nmKey]) : '#' + (i + 1);
            addSimple([pe(nm, 'h3')]);
            Object.keys(it).forEach(function (k) { if (k === nmKey) return; walkVal(human(k), it[k], depth + 1); });
          } else { addText('• ' + it); }
        });
        return;
      }
      if (label) addBlock(label, depth);
      Object.keys(v).forEach(function (k) { walkVal(human(k), v[k], depth + 1); });
    }

    var used = {};
    var cObj = (c && typeof c === 'object') ? c : { description: String(c) };
    var titleKey = ['name', 'title'].find(function (k) { return typeof cObj[k] === 'string'; });
    if (titleKey) used[titleKey] = true;
    var subKey = ['subtitle', 'tagline'].find(function (k) { return typeof cObj[k] === 'string'; });
    if (subKey) { used[subKey] = true; addSimple([pe(cObj[subKey], 'h4')]); }
    addLine();
    var descKey = ['description', 'overview', 'summary', 'introduction'].find(function (k) { return typeof cObj[k] === 'string' && cObj[k].length > 0; });
    if (descKey) { used[descKey] = true; addText(cObj[descKey]); }
    Object.keys(cObj).forEach(function (k) {
      if (used[k]) return;
      walkVal(human(k), cObj[k], 0);
    });
    return items;
  }
  window.__wsBuildBoxes = buildBoxes;

  window.__wsRunNext = async function () {
    if (window.__wsBusy || !window.__wsQueue.length) return false;
    window.__wsBusy = true;
    var job = window.__wsQueue.shift();
    var t0 = Date.now();
    window.__wsJobs[job.key] = { status: 'generating', t0: t0, order: job.order, title: job.title, contentType: job.contentType };
    try {
      var g = await fetch(API + '/api/content/generate', {
        method: 'POST', credentials: 'include',
        headers: { 'Content-Type': 'application/json', 'x-api-key': K },
        body: JSON.stringify({ prompt: job.prompt, genDetails: job.prompt, contentType: job.contentType, gptModel: 'v1' })
      });
      var gt = await g.text();
      if (g.status !== 200) throw new Error('generate ' + g.status + ' ' + gt.slice(0, 200));
      var gj = JSON.parse(gt);
      var compl = gj.completion;
      if (typeof compl === 'string') compl = JSON.parse(compl);
      if (compl && typeof compl === 'object' && compl.data && Object.keys(compl).length === 1) compl = compl.data;
      window.__wsJobs[job.key].status = 'saving';
      window.__wsJobs[job.key].completion = compl;
      var title = job.title || (compl && (compl.name || compl.title)) || 'Untitled';
      var boxes = buildBoxes(title, compl, job.contentType);
      window.__wsJobs[job.key].boxes = boxes;
      var s = await fetch(WEB + '/api/content', {
        method: 'POST', credentials: 'include',
        headers: { 'Content-Type': 'application/json', 'x-api-key': K },
        body: JSON.stringify({ items: boxes })
      });
      var st = await s.text();
      if (s.status !== 200) throw new Error('save ' + s.status + ' ' + st.slice(0, 200));
      var sj = JSON.parse(st);
      var docId = sj.doc._id;
      var a = await fetch(API + '/api/folder/add-item/' + job.folderId, {
        method: 'POST', credentials: 'include',
        headers: { 'Content-Type': 'application/json', 'x-api-key': K },
        body: JSON.stringify({ item_id: docId, item_type: job.contentType, insertIndex: job.insertIndex == null ? 100 : job.insertIndex })
      });
      var at = await a.text();
      var it = await fetch(API + '/api/content/getItem?itemId=' + docId + '&contentType=' + job.contentType, { credentials: 'include', headers: { 'x-api-key': K } });
      var itj = null;
      try { itj = await it.json(); } catch (e) { itj = null; }
      window.__wsJobs[job.key] = {
        status: 'done', t0: t0, t1: Date.now(), key: job.key, order: job.order, title: title, contentType: job.contentType,
        folderId: job.folderId, prompt: job.prompt, completion: compl, boxes: boxes, docId: docId,
        addStatus: a.status, addBody: at.slice(0, 300), docStatus: it.status, doc: itj
      };
    } catch (e) {
      var prev = window.__wsJobs[job.key] || {};
      if (prev.completion) { window.__wsJobs[job.key] = { status: 'error', key: job.key, error: String(e && e.message || e), completion: prev.completion, boxes: prev.boxes, partial: true }; }
      else { window.__wsJobs[job.key] = { status: 'error', key: job.key, error: String(e && e.message || e), prompt: job.prompt, title: job.title, contentType: job.contentType }; }
    }
    window.__wsBusy = false;
    if (window.__wsQueue.length) window.__wsRunNext();
    return true;
  };

  window.__wsEnqueue = function (jobs) {
    jobs.forEach(function (j) {
      if (!window.__wsJobs[j.key] || window.__wsJobs[j.key].status === 'error') window.__wsJobs[j.key] = { status: 'queued' };
      window.__wsQueue.push(j);
    });
    if (!window.__wsBusy) window.__wsRunNext();
    return { queued: window.__wsQueue.length, busy: window.__wsBusy };
  };

  window.__wsSummary = function () {
    var out = {};
    Object.keys(window.__wsJobs).forEach(function (k) {
      var j = window.__wsJobs[k];
      out[k] = j.status === 'done' ? { status: 'done', docId: j.docId, add: j.addStatus, ms: j.t1 - j.t0, boxes: Object.keys(j.boxes || {}).length, title: j.title }
        : (j.status === 'error' ? { status: 'error', error: j.error } : { status: j.status });
    });
    return { busy: window.__wsBusy, queue: window.__wsQueue.length, jobs: out };
  };
})();
