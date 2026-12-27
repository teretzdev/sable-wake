// Headless browser checks for the Repair Bay page (no npm packages).
// Run: node tests/buttons-headless.mjs   (`npm test` runs this after the rules tests)
// It starts the tiny static server, opens the page in headless Chrome at a desktop, a tablet and
// a phone viewport, and checks:
//   1. the in-page button self-test (tests/buttons-selftest.mjs) passes at every viewport,
//   2. real keyboard keys work: Tab order, Enter and Space on Hide/Show, H hides and shows the
//      panel, and Tab skips the folded panel body,
//   3. the hidden/shown panel state survives a reload,
//   4. the console stays free of errors.
// Set CHROME_PATH to use a Chrome or Chromium that is not in a standard place.

import { spawn } from 'node:child_process';
import fs from 'node:fs';
import net from 'node:net';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const VIEWPORTS = [
  { width: 1280, height: 720 },
  { width: 731, height: 711 },
  { width: 390, height: 844 },
];
const SELFTEST = `(async () => { const m = await import('./tests/buttons-selftest.mjs?t=' + Date.now()); const r = await m.runButtonSelfTest(); return { total: r.total, passed: r.passed, failed: r.failed, fails: r.results.filter(x => !x.ok) }; })()`;
const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

function findChrome() {
  const local = process.env.LOCALAPPDATA;
  const list = [
    process.env.CHROME_PATH, process.env.CHROME_BIN,
    'C:/Program Files/Google/Chrome/Application/chrome.exe',
    'C:/Program Files (x86)/Google/Chrome/Application/chrome.exe',
    local && path.join(local, 'Google/Chrome/Application/chrome.exe'),
    'C:/Program Files/Microsoft/Edge/Application/msedge.exe',
    '/usr/bin/google-chrome', '/usr/bin/google-chrome-stable', '/usr/bin/chromium', '/usr/bin/chromium-browser',
    '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
  ].filter(Boolean);
  return list.find((p) => { try { return fs.existsSync(p); } catch (e) { return false; } }) || null;
}

function freePort() {
  return new Promise((resolve, reject) => {
    const s = net.createServer();
    s.unref();
    s.on('error', reject);
    s.listen(0, '127.0.0.1', () => {
      const { port } = s.address();
      s.close(() => resolve(port));
    });
  });
}

async function waitFor(fn, timeoutMs) {
  const t0 = Date.now();
  while (Date.now() - t0 < timeoutMs) {
    try { if (await fn()) return true; } catch (e) { /* retry */ }
    await sleep(100);
  }
  return false;
}

class Cdp {
  constructor(ws) {
    this.ws = ws;
    this.nextId = 0;
    this.pending = new Map();
    this.handlers = [];
    ws.addEventListener('message', (ev) => {
      const msg = JSON.parse(typeof ev.data === 'string' ? ev.data : Buffer.from(ev.data).toString('utf8'));
      if (msg.id && this.pending.has(msg.id)) {
        const p = this.pending.get(msg.id);
        this.pending.delete(msg.id);
        if (msg.error) p.reject(new Error(msg.error.message)); else p.resolve(msg.result);
      } else if (msg.method) {
        for (const h of this.handlers.slice()) h(msg);
      }
    });
  }
  send(method, params = {}) {
    const id = ++this.nextId;
    return new Promise((resolve, reject) => {
      this.pending.set(id, { resolve, reject });
      this.ws.send(JSON.stringify({ id, method, params }));
    });
  }
  on(fn) { this.handlers.push(fn); }
  off(fn) { const i = this.handlers.indexOf(fn); if (i >= 0) this.handlers.splice(i, 1); }
  once(method) {
    return new Promise((resolve) => {
      const h = (m) => { if (m.method === method) { this.off(h); resolve(m.params); } };
      this.on(h);
    });
  }
}

const results = [];
const check = (group, name, ok, detail = '') => {
  results.push({ group, name, ok: !!ok, detail: String(detail) });
  return !!ok;
};

function findChromeOrSkip() {
  const chrome = findChrome();
  if (!chrome) {
    console.log('SKIP headless button checks: Chrome was not found. Set CHROME_PATH to run them.');
    process.exit(0);
  }
  return chrome;
}

async function main() {
  const chromePath = findChromeOrSkip();
  const port = await freePort();
  const cdpPort = await freePort();
  const profileDir = fs.mkdtempSync(path.join(os.tmpdir(), 'repairbay-buttons-'));
  let server = null;
  let chrome = null;
  let ws = null;
  try {
    server = spawn(process.execPath, ['serve.mjs'], {
      cwd: root, env: { ...process.env, PORT: String(port) }, stdio: ['ignore', 'pipe', 'pipe'],
    });
    let serverErr = '';
    server.stderr.on('data', (d) => { serverErr += String(d); });
    const base = `http://127.0.0.1:${port}/`;
    const up = await waitFor(async () => (await fetch(base)).ok, 10000);
    if (!up) throw new Error('static server did not start: ' + serverErr);

    chrome = spawn(chromePath, [
      '--headless=new', `--remote-debugging-port=${cdpPort}`, `--user-data-dir=${profileDir}`,
      '--no-first-run', '--no-default-browser-check', '--disable-extensions', '--disable-background-networking',
      '--enable-unsafe-swiftshader', '--use-angle=swiftshader', '--ignore-gpu-blocklist',
      '--window-size=1280,720', 'about:blank',
    ], { stdio: 'ignore' });
    const target = await (async () => {
      let found = null;
      await waitFor(async () => {
        const list = await (await fetch(`http://127.0.0.1:${cdpPort}/json/list`)).json();
        found = list.find((t) => t.type === 'page' && t.webSocketDebuggerUrl) || null;
        return !!found;
      }, 20000);
      return found;
    })();
    if (!target) throw new Error('headless Chrome did not open a debugging target');
    ws = new WebSocket(target.webSocketDebuggerUrl);
    await new Promise((resolve, reject) => {
      ws.addEventListener('open', resolve, { once: true });
      ws.addEventListener('error', () => reject(new Error('CDP socket failed')), { once: true });
    });
    const cdp = new Cdp(ws);

    const errors = [];
    cdp.on((m) => {
      if (m.method === 'Runtime.consoleAPICalled' && m.params.type === 'error') {
        errors.push(m.params.args.map((a) => a.value ?? a.description ?? '').join(' '));
      } else if (m.method === 'Runtime.exceptionThrown') {
        errors.push('exception: ' + (m.params.exceptionDetails.exception?.description || m.params.exceptionDetails.text));
      } else if (m.method === 'Log.entryAdded' && m.params.entry.level === 'error') {
        errors.push(`${m.params.entry.text} ${m.params.entry.url || ''}`.trim());
      }
    });
    await cdp.send('Runtime.enable');
    await cdp.send('Page.enable');
    await cdp.send('Log.enable');

    const js = async (expression, awaitPromise = false) => {
      const r = await cdp.send('Runtime.evaluate', { expression, awaitPromise, returnByValue: true });
      if (r.exceptionDetails) throw new Error(r.exceptionDetails.exception?.description || r.exceptionDetails.text);
      return r.result.value;
    };
    const open = async (vp) => {
      await cdp.send('Emulation.setDeviceMetricsOverride', { width: vp.width, height: vp.height, deviceScaleFactor: 1, mobile: false });
      const loaded = cdp.once('Page.loadEventFired');
      await cdp.send('Page.navigate', { url: `${base}?run=${Date.now()}` });
      await loaded;
      const ready = await waitFor(() => js('window.__bayReady === true'), 45000);
      if (!ready) throw new Error(`page did not become ready at ${vp.width}x${vp.height}`);
      await sleep(500); // let resize layout settle
    };
    const tap = async (key, code, vk, text, modifiers = 0) => {
      await cdp.send('Input.dispatchKeyEvent', {
        type: text ? 'keyDown' : 'rawKeyDown', key, code, windowsVirtualKeyCode: vk, nativeVirtualKeyCode: vk, modifiers, ...(text ? { text } : {}),
      });
      await cdp.send('Input.dispatchKeyEvent', { type: 'keyUp', key, code, windowsVirtualKeyCode: vk, nativeVirtualKeyCode: vk, modifiers });
      await sleep(60);
    };
    const panelState = () => js(`(() => {
      const p = document.getElementById('panel'), t = document.getElementById('panelToggle'), a = document.activeElement;
      let stored = null; try { stored = localStorage.getItem('repairbay.panelMin'); } catch (e) { /* private mode */ }
      return { min: p.classList.contains('min'), text: t.textContent, expanded: t.getAttribute('aria-expanded'),
        active: a ? (a.id || a.tagName) : 'none', inBody: !!(a && document.getElementById('panelBody').contains(a)), stored };
    })()`);

    for (const vp of VIEWPORTS) {
      const tag = `${vp.width}x${vp.height}`;
      const errBefore = errors.length;
      await open(vp);
      // The first visit has no stored state: the panel starts open.
      const start = await panelState();
      check(`panel ${tag}`, 'first visit starts open', !start.min && start.text === 'Hide' && start.stored === null, JSON.stringify(start));

      // 1. In-page button self-test (mouse press sequence on every control).
      const r = await js(SELFTEST, true);
      check(`buttons ${tag}`, `in-page self-test ${r.passed}/${r.total}`, r.failed === 0 && r.total > 0,
        r.fails.slice(0, 4).map((f) => `${f.name}: ${f.detail}`).join(' | '));

      // 2. Real keyboard input.
      await js(`(() => { const p = document.getElementById('panel'); if (p.classList.contains('min')) document.getElementById('panelToggle').click(); document.getElementById('panelToggle').focus(); })()`);
      await tap('Enter', 'Enter', 13, '\r');
      let s = await panelState();
      const enterHid = s.min && s.text === 'Show' && s.expanded === 'false' && s.stored === '1';
      check(`keys ${tag}`, 'Enter on Hide/Show hides the panel', enterHid, JSON.stringify(s));
      await tap('Enter', 'Enter', 13, '\r');
      s = await panelState();
      check(`keys ${tag}`, 'Enter on Hide/Show shows the panel again', !s.min && s.text === 'Hide' && s.expanded === 'true' && s.stored === '0', JSON.stringify(s));

      await tap(' ', 'Space', 32, ' ');
      s = await panelState();
      const spaceHid = s.min && s.text === 'Show';
      await tap(' ', 'Space', 32, ' ');
      s = await panelState();
      check(`keys ${tag}`, 'Space on Hide/Show hides and shows the panel', spaceHid && !s.min && s.text === 'Hide', `hidden: ${spaceHid}, now ${s.text}`);

      await js(`document.activeElement && document.activeElement.blur()`);
      await tap('h', 'KeyH', 72, 'h');
      s = await panelState();
      const hHid = s.min && s.text === 'Show' && s.stored === '1';
      await tap('h', 'KeyH', 72, 'h');
      s = await panelState();
      check(`keys ${tag}`, 'H key hides and shows the panel', hHid && !s.min && s.text === 'Hide', `hidden: ${hHid}, now ${s.text}`);

      await js(`document.getElementById('panelToggle').focus()`);
      await tap('Tab', 'Tab', 9, undefined, 8); // Shift+Tab goes back to Sound
      const back = await panelState();
      await tap('Tab', 'Tab', 9);
      const atToggle = await panelState();
      await tap('Tab', 'Tab', 9);
      const intoBody = await panelState();
      check(`keys ${tag}`, 'Shift+Tab reaches Sound, Tab returns to Hide/Show, then the open panel body',
        back.active === 'muteBtn' && atToggle.active === 'panelToggle' && intoBody.inBody,
        `${back.active} -> ${atToggle.active} -> ${intoBody.inBody ? 'panelBody' : intoBody.active}`);

      await js(`document.getElementById('panelToggle').focus()`);
      await tap('Enter', 'Enter', 13, '\r'); // fold the panel; focus stays on Hide/Show
      s = await panelState();
      const folded = s.min;
      await tap('Tab', 'Tab', 9);
      const afterTab = await panelState();
      check(`keys ${tag}`, 'folded panel: Tab skips the hidden body', folded && !afterTab.inBody, `focus ${afterTab.active}, inBody ${afterTab.inBody}`);
      await js(`(() => { const p = document.getElementById('panel'); if (p.classList.contains('min')) document.getElementById('panelToggle').click(); })()`);

      // 3. The hidden/shown state survives a reload (desktop and phone layouts).
      if (vp.width === 1280 || vp.width === 390) {
        await js(`document.getElementById('panelToggle').click()`); // hide
        s = await panelState();
        const hidByClick = s.min && s.stored === '1';
        await open(vp);
        s = await panelState();
        check(`reload ${tag}`, 'hidden panel stays hidden after a reload', hidByClick && s.min && s.text === 'Show' && s.expanded === 'false', JSON.stringify(s));
        await js(`document.getElementById('panelToggle').click()`); // show
        s = await panelState();
        const shownByClick = !s.min && s.stored === '0';
        await open(vp);
        s = await panelState();
        check(`reload ${tag}`, 'shown panel stays open after a reload', shownByClick && !s.min && s.text === 'Hide' && s.expanded === 'true', JSON.stringify(s));
        await js(`localStorage.removeItem('repairbay.panelMin')`);
      } else {
        // Keep the next viewport's first visit clean.
        await js(`localStorage.removeItem('repairbay.panelMin')`);
      }

      const newErrors = errors.slice(errBefore).filter((e) => !/favicon\.ico/.test(e));
      check(`console ${tag}`, 'no console errors', newErrors.length === 0, newErrors.slice(0, 3).join(' | '));
    }

    // Done: close the browser cleanly.
    try { await cdp.send('Browser.close'); } catch (e) { /* already closing */ }
    ws.close();
    ws = null;
  } finally {
    if (chrome && chrome.exitCode === null) { try { chrome.kill(); } catch (e) { /* gone */ } }
    if (server && server.exitCode === null) { try { server.kill(); } catch (e) { /* gone */ } }
    await sleep(300);
    try { fs.rmSync(profileDir, { recursive: true, force: true, maxRetries: 5, retryDelay: 150 }); } catch (e) { /* temp folder */ }
  }
}

try {
  await main();
} catch (e) {
  check('run', 'headless run finished', false, e && e.stack ? e.stack.split('\n').slice(0, 3).join(' | ') : String(e));
}

const failed = results.filter((r) => !r.ok);
for (const r of results) console.log(`${r.ok ? 'PASS' : 'FAIL'} [${r.group}] ${r.name}${r.ok ? (r.detail ? ' — ' + r.detail : '') : (r.detail ? ' — ' + r.detail : '')}`);
console.log(failed.length === 0
  ? `HEADLESS BUTTON ALL PASS (${results.length} checks)`
  : `HEADLESS BUTTON FAILED (${failed.length} of ${results.length})`);
process.exit(failed.length === 0 ? 0 : 1);
