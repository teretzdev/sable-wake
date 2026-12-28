#!/usr/bin/env node
// Render stills of the Ring 3D level from ring-3d.html over headless Chrome CDP.
// Starts `node serve.mjs` itself when nothing answers at http://127.0.0.1:4180 (or RENDER_BASE).
import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import http from 'node:http';
import { spawn } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const ROOT = path.dirname(fileURLToPath(import.meta.url));
const OUT = path.join(ROOT, 'worldsmith/mecha-depot/3d-ring/renders');
const BASE = (process.env.RENDER_BASE || 'http://127.0.0.1:4180').replace(/\/$/, '');
const W = 1600, H = 1000;
const CAMS = ['topdown', 'overview', 'overview2', 'eye-pit', 'eye-ring', 'eye-gallery', 'eye-construction', 'eye-maintenance', 'eye-staging', 'eye-practice', 'eye-armory', 'eye-warehouse'];
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

function httpGet(url, asBuffer = false) {
  return new Promise((resolve, reject) => {
    const req = http.get(url, { timeout: 15000 }, (res) => {
      const chunks = [];
      res.on('data', (c) => chunks.push(c));
      res.on('end', () => {
        if (res.statusCode !== 200) return reject(new Error(`GET ${url} -> ${res.statusCode}`));
        const buf = Buffer.concat(chunks);
        resolve(asBuffer ? buf : buf.toString('utf8'));
      });
    });
    req.on('timeout', () => req.destroy(new Error(`GET ${url} timed out`)));
    req.on('error', reject);
  });
}

class CDP {
  constructor(url) { this.ws = new WebSocket(url); this.nextId = 0; this.pending = new Map(); this.events = []; }
  open() {
    return new Promise((resolve, reject) => {
      this.ws.addEventListener('open', () => resolve());
      this.ws.addEventListener('error', () => reject(new Error('DevTools WebSocket error')));
      this.ws.addEventListener('message', (ev) => {
        const msg = JSON.parse(typeof ev.data === 'string' ? ev.data : Buffer.from(ev.data).toString('utf8'));
        if (msg.id && this.pending.has(msg.id)) {
          const p = this.pending.get(msg.id);
          this.pending.delete(msg.id);
          if (msg.error) p.reject(new Error(`${msg.error.message || JSON.stringify(msg.error)}`));
          else p.resolve(msg.result);
        } else if (msg.method === 'Runtime.exceptionThrown') {
          this.events.push('EXCEPTION: ' + (msg.params?.exceptionDetails?.exception?.description || msg.params?.exceptionDetails?.text || ''));
        } else if (msg.method === 'Runtime.consoleAPICalled') {
          this.events.push('CONSOLE ' + msg.params.type + ': ' + (msg.params.args || []).map((a) => a.value ?? a.description ?? '').join(' '));
        }
      });
    });
  }
  send(method, params = {}) {
    return new Promise((resolve, reject) => {
      const id = ++this.nextId;
      this.pending.set(id, { resolve, reject });
      this.ws.send(JSON.stringify({ id, method, params }));
    });
  }
  close() { try { this.ws.close(); } catch {} }
}

async function launchChrome() {
  const candidates = [
    process.env.CHROME_PATH,
    'C:/Program Files/Google/Chrome/Application/chrome.exe',
    'C:/Program Files (x86)/Google/Chrome/Application/chrome.exe',
    'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',
    'C:/Program Files/Microsoft/Edge/Application/msedge.exe',
    '/usr/bin/google-chrome',
    '/usr/bin/google-chrome-stable',
    '/usr/bin/chromium',
    '/usr/bin/chromium-browser',
  ].filter(Boolean);
  const exe = candidates.find((p) => fs.existsSync(p));
  if (!exe) throw new Error('No Chrome or Edge found. Set CHROME_PATH.');
  const userDir = fs.mkdtempSync(path.join(os.tmpdir(), 'ring-render-'));
  const args = [
    '--headless=new', '--remote-debugging-port=0', `--user-data-dir=${userDir}`,
    `--window-size=${W},${H}`, '--force-device-scale-factor=1', '--hide-scrollbars',
    '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist',
    '--no-first-run', '--no-default-browser-check', '--disable-extensions',
    '--disable-background-networking', '--mute-audio', 'about:blank',
  ];
  const proc = spawn(exe, args, { stdio: ['ignore', 'pipe', 'pipe'], windowsHide: true });
  let stderr = '';
  const wsUrl = await new Promise((resolve, reject) => {
    const timer = setTimeout(() => reject(new Error('Chrome did not start DevTools in time:\n' + stderr)), 30000);
    proc.stderr.on('data', (chunk) => {
      stderr += chunk.toString();
      const m = stderr.match(/DevTools listening on (ws:\/\/[^\s]+)/);
      if (m) { clearTimeout(timer); resolve(m[1]); }
    });
    proc.on('error', (e) => { clearTimeout(timer); reject(e); });
    proc.on('exit', (code) => { clearTimeout(timer); reject(new Error('Chrome exited early with code ' + code + '\n' + stderr)); });
  });
  return { proc, userDir, wsUrl, exe };
}

// start the local server when it is not already answering; returns the child process or null
async function ensureServer() {
  try { await httpGet(`${BASE}/ring-3d.html?render=1`); return null; }
  catch {
    const u = new URL(BASE);
    if (!/^(127\.0\.0\.1|localhost)$/.test(u.hostname)) {
      throw new Error(`No server at ${BASE}. Start it with: node serve.mjs`);
    }
    const child = spawn(process.execPath, ['serve.mjs'], {
      cwd: ROOT, stdio: 'ignore', windowsHide: true, env: { ...process.env, PORT: u.port || '4180' },
    });
    for (let i = 0; i < 40; i++) {
      await sleep(250);
      try { await httpGet(`${BASE}/ring-3d.html?render=1`); console.log(`started serve.mjs on ${BASE}`); return child; }
      catch {}
    }
    try { child.kill(); } catch {}
    throw new Error(`serve.mjs did not answer at ${BASE}`);
  }
}

async function main() {
  const ownServer = await ensureServer();
  fs.mkdirSync(OUT, { recursive: true });
  const chrome = await launchChrome();
  const devPort = new URL(chrome.wsUrl).port;
  let pageWs = null;
  for (let i = 0; i < 80 && !pageWs; i++) {
    try {
      const list = JSON.parse(await httpGet(`http://127.0.0.1:${devPort}/json/list`));
      const page = list.find((t) => t.type === 'page');
      if (page) pageWs = page.webSocketDebuggerUrl;
    } catch {}
    if (!pageWs) await sleep(250);
  }
  if (!pageWs) throw new Error('No headless page target found');
  const cdp = new CDP(pageWs);
  try {
    await cdp.open();
    await cdp.send('Page.enable');
    await cdp.send('Runtime.enable');
    await cdp.send('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: 1, mobile: false });
    const evalJs = async (expression, awaitPromise = false) => {
      const res = await cdp.send('Runtime.evaluate', { expression, awaitPromise, returnByValue: true });
      if (res.exceptionDetails) throw new Error('page error: ' + (res.exceptionDetails.exception?.description || res.exceptionDetails.text));
      return res.result?.value;
    };
    await cdp.send('Page.navigate', { url: `${BASE}/ring-3d.html?render=1` });
    let state = null;
    const started = Date.now();
    for (let i = 0; i < 480; i++) {
      try { state = await evalJs('({ ready: !!window.__ready, error: window.__error || null })'); }
      catch { state = null; }
      if (state && (state.ready || state.error)) break;
      await sleep(250);
    }
    if (!state || state.error || !state.ready) {
      const log = (cdp.events || []).slice(-10).join(' | ');
      throw new Error(`render page failed: ${state?.error || 'not ready after 120 s'}${log ? '; page log: ' + log : ''}`);
    }
    console.log(`page ready in ${((Date.now() - started) / 1000).toFixed(1)} s`);
    const renders = [];
    for (const cam of CAMS) {
      await evalJs(`window.__setCam(${JSON.stringify(cam)})`, true);
      await sleep(900);
      const shot = await cdp.send('Page.captureScreenshot', {
        format: 'png', clip: { x: 0, y: 0, width: W, height: H, scale: 1 }, captureBeyondViewport: false,
      });
      const buf = Buffer.from(shot.data, 'base64');
      const rel = `renders/${cam}.png`;
      fs.writeFileSync(path.join(ROOT, 'worldsmith/mecha-depot/3d-ring', rel), buf);
      renders.push({ cam, file: rel, bytes: buf.length });
      console.log(`wrote ${rel} (${(buf.length / 1024).toFixed(0)} KB)`);
    }
    fs.writeFileSync(path.join(OUT, 'manifest.json'), JSON.stringify({
      generatedBy: 'render-ring.mjs', resolution: [W, H], glb: 'worldsmith/mecha-depot/3d-ring/ironhold-mecha-depot-ring.glb',
      cams: CAMS, renders,
    }, null, 2) + '\n');
    console.log('wrote renders/manifest.json');
  } finally {
    try { await cdp.send('Browser.close'); } catch {}
    cdp.close();
    await Promise.race([new Promise((r) => chrome.proc.once('exit', r)), sleep(2500)]);
    try { chrome.proc.kill(); } catch {}
    await sleep(250);
    try { fs.rmSync(chrome.userDir, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 }); } catch {}
    if (ownServer) { try { ownServer.kill(); } catch {} }
  }
}

main().catch((e) => { console.error('RENDER FAILED:', e.message); process.exitCode = 1; });
