// Walk 3 of the Sable-Wake WebGL build: full keyboard walk, longer key presses, console captured.
// Run from the repo root: node C:/Users/Shadow/AppData/Local/Temp/sable-walk/walk3.mjs
import { spawn } from 'node:child_process';
import fs from 'node:fs';
import http from 'node:http';
import net from 'node:net';
import os from 'node:os';
import path from 'node:path';

const root = process.cwd();
const webgl = path.join(root, 'Builds', 'WebGL');
const shots = path.join(root, 'Builds', 'walk3');
fs.mkdirSync(shots, { recursive: true });
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
const log = (...a) => console.log(new Date().toISOString().slice(11, 19), ...a);
const MIME = { '.html': 'text/html', '.js': 'application/javascript', '.mjs': 'application/javascript', '.wasm': 'application/wasm', '.data': 'application/octet-stream', '.png': 'image/png', '.jpg': 'image/jpeg', '.css': 'text/css', '.json': 'application/json', '.ico': 'image/x-icon', '.svg': 'image/svg+xml', '.txt': 'text/plain' };

function freePort() { return new Promise((res, rej) => { const s = net.createServer(); s.unref(); s.on('error', rej); s.listen(0, '127.0.0.1', () => { const { port } = s.address(); s.close(() => res(port)); }); }); }
async function waitFor(fn, ms, label) { const t0 = Date.now(); while (Date.now() - t0 < ms) { try { if (await fn()) return; } catch (e) { /* retry */ } await sleep(250); } throw new Error('timeout waiting for ' + label); }
class Cdp {
  constructor(ws) { this.ws = ws; this.id = 0; this.pending = new Map(); ws.addEventListener('message', (ev) => { const m = JSON.parse(typeof ev.data === 'string' ? ev.data : Buffer.from(ev.data).toString('utf8')); if (m.id && this.pending.has(m.id)) { const p = this.pending.get(m.id); this.pending.delete(m.id); if (m.error) p.reject(new Error(m.error.message)); else p.resolve(m.result); } }); }
  send(method, params = {}) { const id = ++this.id; return new Promise((res, rej) => { this.pending.set(id, { resolve: res, reject: rej }); this.ws.send(JSON.stringify({ id, method, params })); }); }
}

const KEYS = {
  W: ['KeyW', 'w', 87, null], A: ['KeyA', 'a', 65, null], D: ['KeyD', 'd', 68, null], E: ['KeyE', 'e', 69, null],
  Tab: ['Tab', 'Tab', 9, null], Enter: ['Enter', 'Enter', 13, '\r'], Escape: ['Escape', 'Escape', 27, null],
  Up: ['ArrowUp', 'ArrowUp', 38, null], Down: ['ArrowDown', 'ArrowDown', 40, null], Left: ['ArrowLeft', 'ArrowLeft', 37, null], Right: ['ArrowRight', 'ArrowRight', 39, null],
};

const port = await freePort(); const cdpPort = await freePort();
const profileDir = fs.mkdtempSync(path.join(os.tmpdir(), 'sable-walk3-'));
const server = http.createServer((req, res) => {
  const url = decodeURIComponent(req.url.split('?')[0]);
  const file = path.join(webgl, url === '/' ? 'index.html' : url);
  if (!file.startsWith(webgl)) { res.writeHead(403); res.end(); return; }
  fs.readFile(file, (err, data) => { if (err) { res.writeHead(404); res.end('not found'); return; } res.writeHead(200, { 'Content-Type': MIME[path.extname(file).toLowerCase()] || 'application/octet-stream', 'Content-Length': data.length, 'Cache-Control': 'no-store' }); res.end(data); });
});
await new Promise((r) => server.listen(port, '127.0.0.1', r));
let chrome = null;
const consoleLines = [];
try {
  chrome = spawn('C:/Program Files/Google/Chrome/Application/chrome.exe', [
    '--headless=new', `--remote-debugging-port=${cdpPort}`, `--user-data-dir=${profileDir}`, '--no-first-run', '--no-default-browser-check',
    '--disable-extensions', '--disable-background-networking', '--enable-unsafe-swiftshader', '--use-angle=swiftshader', '--ignore-gpu-blocklist',
    '--autoplay-policy=no-user-gesture-required', '--window-size=1280,720', 'about:blank'], { stdio: 'ignore' });
  let target = null;
  await waitFor(async () => { const l = await (await fetch(`http://127.0.0.1:${cdpPort}/json/list`)).json(); target = l.find((t) => t.type === 'page' && t.webSocketDebuggerUrl) || null; return !!target; }, 20000, 'target');
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise((r, j) => { ws.addEventListener('open', r, { once: true }); ws.addEventListener('error', () => j(new Error('ws failed')), { once: true }); });
  const cdp = new Cdp(ws);
  ws.addEventListener('message', (ev) => {
    const m = JSON.parse(typeof ev.data === 'string' ? ev.data : Buffer.from(ev.data).toString('utf8'));
    if (m.method === 'Runtime.consoleAPICalled') {
      const line = m.params.type + ': ' + m.params.args.map((a) => a.value ?? a.description ?? '').join(' ');
      consoleLines.push(line);
      if (line.includes('[JD]') || /exception|error/i.test(m.params.type)) log('CONSOLE', line.slice(0, 400));
    }
    if (m.method === 'Runtime.exceptionThrown') { const line = 'exception: ' + (m.params.exceptionDetails.exception?.description || m.params.exceptionDetails.text); consoleLines.push(line); log('CONSOLE', line.slice(0, 400)); }
  });
  await cdp.send('Runtime.enable'); await cdp.send('Page.enable');
  await cdp.send('Emulation.setDeviceMetricsOverride', { width: 1280, height: 720, deviceScaleFactor: 1, mobile: false });
  const js = async (e) => { const r = await cdp.send('Runtime.evaluate', { expression: e, returnByValue: true }); return r.result.value; };
  const shot = async (name) => { const r = await cdp.send('Page.captureScreenshot', { format: 'png' }); fs.writeFileSync(path.join(shots, name + '.png'), Buffer.from(r.data, 'base64')); log('shot', name); };
  const keyDown = (n) => { const k = KEYS[n]; return cdp.send('Input.dispatchKeyEvent', Object.assign({ type: k[3] ? 'keyDown' : 'rawKeyDown', key: k[1], code: k[0], windowsVirtualKeyCode: k[2], nativeVirtualKeyCode: k[2] }, k[3] ? { text: k[3] } : {})); };
  const keyUp = (n) => { const k = KEYS[n]; return cdp.send('Input.dispatchKeyEvent', { type: 'keyUp', key: k[1], code: k[0], windowsVirtualKeyCode: k[2], nativeVirtualKeyCode: k[2] }); };
  // Arrow keys: 380 ms (below the 0.5 s key-repeat delay of the EventSystem, above a software-rendered frame).
  // Enter / Tab / Esc: 600 ms; they fire once per press.
  const press = async (n, ms) => { if (ms === undefined) ms = (n === 'Up' || n === 'Down' || n === 'Left' || n === 'Right') ? 380 : 600; await keyDown(n); await sleep(ms); await keyUp(n); await sleep(250); };
  const hold = async (n, ms) => { await keyDown(n); await sleep(ms); await keyUp(n); await sleep(150); };
  const click = async (x, y) => { await cdp.send('Input.dispatchMouseEvent', { type: 'mousePressed', x, y, button: 'left', clickCount: 1 }); await sleep(70); await cdp.send('Input.dispatchMouseEvent', { type: 'mouseReleased', x, y, button: 'left', clickCount: 1 }); await sleep(250); };

  log('navigate');
  await cdp.send('Page.navigate', { url: `http://127.0.0.1:${port}/?walk3=${Date.now()}` });
  await waitFor(async () => await js(`document.readyState === 'complete' && !!document.querySelector('canvas')`), 60000, 'page');
  await waitFor(async () => { const s = await js(`(() => { const b = document.querySelector('#unity-loading-bar'); const c = document.querySelector('canvas'); return { bar: !!b && getComputedStyle(b).display !== 'none', w: c ? c.width : 0 }; })()`); return !s.bar && s.w > 0; }, 180000, 'ready');
  await sleep(6000);
  await shot('01-main-menu-initial-focus'); // before any click: the menu opens with Garage focused
  await click(928, 519); // inside the canvas, scene side: gives the web page canvas the keyboard focus
  await sleep(1200);
  log('active:', await js('document.activeElement && (document.activeElement.id || document.activeElement.tagName)'));
  // The click on the empty scene clears the uGUI selection: Tab gives the keyboard focus back to Garage.
  await press('Tab'); await sleep(900); await shot('02-main-menu-tab-garage-focus');
  await press('Down'); await sleep(900); await shot('03-main-menu-junkyard-focus');
  await press('Enter');
  log('waiting for Junkyard scene');
  await sleep(14000);
  await shot('04-junkyard-on-foot');

  // Walk on foot: W moves +z, A moves -x. Pilot starts at (0, 0); the mech is parked at (-5, 8).
  await hold('W', 2200); await sleep(900); await shot('05-junkyard-walk-north');
  await hold('A', 1400); await sleep(900); await shot('06-junkyard-near-mech');
  await keyDown('E'); await sleep(450); await shot('07-mounting-hold'); await sleep(1100); await keyUp('E'); await sleep(1200); await shot('08-mounted');

  // Move as the mech.
  await hold('D', 800); await sleep(1000); await shot('09-mounted-moved');

  // Pause menu in the Junkyard (Restart shows): Restart asks first.
  await press('Escape'); await sleep(1100); await shot('10-pause-junkyard');
  await press('Down'); await sleep(800); await shot('11-pause-restart-focus');
  await press('Enter'); await sleep(1000); await shot('12-confirm-restart');
  await press('Enter'); await sleep(900); await shot('13-back-to-pause');
  await press('Escape'); await sleep(1100); await shot('14-resumed');

  // Top nav bar with the keyboard in a run: Tab focuses Main menu, Right moves to Garage.
  await press('Tab'); await sleep(900); await shot('15-nav-focus-main-menu');
  await press('Right'); await sleep(900); await shot('16-nav-focus-garage');
  await press('Enter'); await sleep(1000); await shot('17-confirm-leave-run');
  await press('Enter'); await sleep(900); await shot('18-nav-back-to-garage-focus');
  await press('Enter'); await sleep(1000);
  await press('Down'); await sleep(800); await shot('19-confirm-leave-run-garage-button');
  await press('Enter');
  log('waiting for Garage scene');
  await sleep(14000);
  await shot('20-garage');

  // Garage keyboard: the menu opens on Junkyard run; Tab walks to Junkyard Bouts, then New Game.
  await press('Tab'); await sleep(900); await shot('21-garage-tab-bouts-focus');
  await press('Tab'); await sleep(900); await shot('22-garage-new-game-focus');
  await press('Enter'); await sleep(1000); await shot('23-confirm-new-game');
  await press('Down'); await sleep(800); await shot('24-confirm-new-game-confirm-focus');
  await press('Enter'); await sleep(1000); await shot('25-garage-after-new-game');

  // Pause menu in the Garage (no Restart) and the Quit confirm.
  await press('Escape'); await sleep(1100); await shot('26-pause-garage');
  await press('Down'); await sleep(700); await shot('27-pause-garage-main-menu-focus');
  await press('Down'); await sleep(800); await shot('28-pause-garage-quit-focus');
  await press('Enter'); await sleep(1000); await shot('29-confirm-quit');
  await press('Escape'); await sleep(900); await shot('30-garage-after-cancel');
  await press('Escape'); await sleep(1100);

  // Garage menu: Tab focuses the nav bar's Main menu; Enter asks first, then Confirm leaves.
  await press('Tab'); await sleep(900); await shot('31-garage-nav-main-menu-focus');
  await press('Enter'); await sleep(1000); await shot('32-confirm-leave-garage');
  await press('Down'); await sleep(800); await shot('33-confirm-leave-garage-main-menu-focus');
  await press('Enter');
  log('waiting for MainMenu scene');
  await sleep(14000);
  await shot('34-main-menu-again');
  log('DONE console lines:', consoleLines.length);
  ws.close();
} finally {
  try { chrome && chrome.kill(); } catch (e) { /* ignore */ }
  try { server.close(); } catch (e) { /* ignore */ }
  await sleep(300);
  try { fs.rmSync(profileDir, { recursive: true, force: true, maxRetries: 5, retryDelay: 150 }); } catch (e) { /* ignore */ }
  try { fs.writeFileSync(path.join(os.tmpdir(), 'sable-walk', 'walk3-console.txt'), consoleLines.join('\n')); } catch (e) { /* ignore */ }
}
process.exit(0);
