// Build the baked arm motion data for the mech kit from real CMU mocap BVH files.
// Source: CMU Graphics Lab Motion Capture Database (mocap.cs.cmu.edu), BVH
// conversion by Bruce Hahne, mirror at github.com/una-dinosauria/cmu-mocap.
// CMU data is free for all uses; keep the credit line in the generated module.
//
// Usage:
//   node mech-mocap-build.mjs scan <file.bvh> [...]
//   node mech-mocap-build.mjs still <file.bvh> [win]
//   node mech-mocap-build.mjs build [--offline]
//
// Output (build): mech-mocap-arms.mjs, plain data, no three.js.
// Each frame stores 12 numbers: left upper dir xyz, left fore dir xyz,
// right upper dir xyz, right fore dir xyz. Directions are unit vectors in the
// mech torso frame (x right, y up, z forward), from the chest joint "Spine1"
// of the BVH, so torso lean and twist of the performer are not applied.

import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.dirname(fileURLToPath(import.meta.url));
const MOCAP_DIR = path.join(ROOT, 'mocap');
// Raw BVH files are not kept in the repo. A local mocap/ cache (ignored by git)
// is used first; with the cache in place the build makes no network calls.
// Missing files come from the public CMU mirror. Pass --offline (or set
// MOCAP_OFFLINE=1) to fail instead of fetching when a cache file is missing.
const MOCAP_URL = 'https://raw.githubusercontent.com/una-dinosauria/cmu-mocap/master/data';
const OFFLINE = process.env.MOCAP_OFFLINE === '1' || process.argv.includes('--offline');
// mirror folders use a three-digit subject number (data/002/, data/014/, ...)
const bvhUrl = (name) => `${MOCAP_URL}/${name.slice(0, 2).padStart(3, '0')}/${name}`;
async function ensureBVH(name) {
  const file = path.join(MOCAP_DIR, name);
  if (fs.existsSync(file) && fs.statSync(file).size > 0) return file;
  if (OFFLINE) {
    throw new Error(`${name} is not in the local mocap/ cache (${file}) and --offline is set`);
  }
  fs.mkdirSync(MOCAP_DIR, { recursive: true });
  const url = bvhUrl(name);
  console.log(`fetch ${name} from ${url}`);
  let res;
  try {
    res = await fetch(url);
  } catch (err) {
    throw new Error(`fetch ${name} failed: ${err.message}. Put the file at ${file} for an offline build.`);
  }
  if (!res.ok) throw new Error(`fetch ${name} failed: HTTP ${res.status}. Put the file at ${file} for an offline build.`);
  fs.writeFileSync(file, Buffer.from(await res.arrayBuffer()));
  return file;
}

// ---- BVH parse --------------------------------------------------------------
function parseBVH(text) {
  const lines = text.replace(/\r/g, '').split('\n');
  const joints = [];
  let i = 0;
  let cur = null;
  const stack = [];
  for (; i < lines.length; i++) {
    const line = lines[i].trim();
    if (!line) continue;
    if (line === 'MOTION') { i++; break; }
    const parts = line.split(/\s+/);
    if (parts[0] === 'ROOT' || parts[0] === 'JOINT') {
      const j = { name: parts[1], parent: stack.length ? joints.indexOf(stack[stack.length - 1]) : null, offset: null, channels: [] };
      joints.push(j);
      cur = j;
    } else if (parts[0] === '{') {
      stack.push(cur);
    } else if (parts[0] === '}') {
      stack.pop();
    } else if (parts[0] === 'End') {
      cur = { name: 'End', parent: stack.length ? joints.indexOf(stack[stack.length - 1]) : null, offset: null, channels: [] };
    } else if (parts[0] === 'OFFSET') {
      cur.offset = parts.slice(1, 4).map(Number);
    } else if (parts[0] === 'CHANNELS') {
      cur.channels = parts.slice(2);
    }
  }
  const framesLine = lines[i]?.trim() || '';
  const m = framesLine.match(/Frames:\s*(\d+)/);
  const frameTimeLine = lines[i + 1]?.trim() || '';
  const ft = frameTimeLine.match(/Frame Time:\s*([\d.]+)/);
  const nFrames = m ? Number(m[1]) : 0;
  const frameTime = ft ? Number(ft[1]) : 1 / 120;
  const data = [];
  for (let k = i + 2; k < lines.length && data.length < nFrames; k++) {
    const s = lines[k].trim();
    if (!s) continue;
    data.push(s.split(/\s+/).map(Number));
  }
  // channel column offsets
  let col = 0;
  for (const j of joints) { j.col = col; col += j.channels.length; }
  return { joints, nFrames, frameTime, data, nCols: col };
}

// rotation matrices (row-major 3x3) -------------------------------------------------
const ident = () => [1, 0, 0, 0, 1, 0, 0, 0, 1];
const mul = (a, b) => {
  const o = new Array(9);
  for (let r = 0; r < 3; r++) for (let c = 0; c < 3; c++) {
    o[r * 3 + c] = a[r * 3] * b[c] + a[r * 3 + 1] * b[3 + c] + a[r * 3 + 2] * b[6 + c];
  }
  return o;
};
const rotX = (a) => { const c = Math.cos(a), s = Math.sin(a); return [1, 0, 0, 0, c, -s, 0, s, c]; };
const rotY = (a) => { const c = Math.cos(a), s = Math.sin(a); return [c, 0, s, 0, 1, 0, -s, 0, c]; };
const rotZ = (a) => { const c = Math.cos(a), s = Math.sin(a); return [c, -s, 0, s, c, 0, 0, 0, 1]; };
const rotFor = (name, a) => (name[0] === 'X' ? rotX(a) : name[0] === 'Y' ? rotY(a) : rotZ(a));
const transpose = (m) => [m[0], m[3], m[6], m[1], m[4], m[7], m[2], m[5], m[8]];
const applyM = (m, v) => [
  m[0] * v[0] + m[1] * v[1] + m[2] * v[2],
  m[3] * v[0] + m[4] * v[1] + m[5] * v[2],
  m[6] * v[0] + m[7] * v[1] + m[8] * v[2],
];
const add = (a, b) => [a[0] + b[0], a[1] + b[1], a[2] + b[2]];
const sub = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]];
const norm = (v) => { const l = Math.hypot(v[0], v[1], v[2]) || 1; return [v[0] / l, v[1] / l, v[2] / l]; };

const DEG = Math.PI / 180;

// evaluate one frame: world transforms for every joint
function evalFrame(bvh, f) {
  const row = bvh.data[f];
  const world = new Array(bvh.joints.length);
  for (let ji = 0; ji < bvh.joints.length; ji++) {
    const j = bvh.joints[ji];
    let R = ident();
    let pos = j.offset.slice();
    for (let c = 0; c < j.channels.length; c++) {
      const ch = j.channels[c], val = row[j.col + c];
      if (!ch) continue;
      if (ch.endsWith('position')) pos[ch[0] === 'X' ? 0 : ch[0] === 'Y' ? 1 : 2] = val;
      else if (ch.endsWith('rotation')) R = mul(R, rotFor(ch, val * DEG));
    }
    if (!j.parent) { world[ji] = { R, p: pos }; continue; }
    const pw = world[j.parent];
    const rp = applyM(pw.R, pos);
    world[ji] = { R: mul(pw.R, R), p: add(pw.p, rp) };
  }
  return world;
}

function findJoint(bvh, name) {
  const j = bvh.joints.findIndex((x) => x.name === name);
  if (j < 0) throw new Error(`joint ${name} not found`);
  return j;
}

// ---- arm extraction ---------------------------------------------------------
// mech frame: x right, y up, z forward. Mocap: x = performer left, y up, z forward.
// So mech = (-x, y, z) of the chest-frame direction.
const toMech = (v) => [-v[0], v[1], v[2]];

function armFrame(bvh, f, idx) {
  const world = evalFrame(bvh, f);
  const chest = world[idx.Spine1];
  const inv = transpose(chest.R);
  const res = {};
  for (const side of ['Left', 'Right']) {
    const sh = world[idx[`${side}Arm`]].p;
    const el = world[idx[`${side}ForeArm`]].p;
    const wr = world[idx[`${side}Hand`]].p;
    const upW = norm(sub(el, sh));
    const foW = norm(sub(wr, el));
    const up = toMech(applyM(inv, upW));
    const fo = toMech(applyM(inv, foW));
    const wrC = toMech(applyM(inv, sub(wr, sh)));
    res[side] = { up, fo, wrist: wrC };
  }
  return res;
}

function loadBVH(name) {
  const file = path.join(MOCAP_DIR, name);
  if (!fs.existsSync(file)) throw new Error(`missing ${file}`);
  const bvh = parseBVH(fs.readFileSync(file, 'utf8'));
  const idx = {};
  for (const n of ['Hips', 'Spine', 'Spine1', 'LeftArm', 'LeftForeArm', 'LeftHand', 'RightArm', 'RightForeArm', 'RightHand']) {
    idx[n] = findJoint(bvh, n);
  }
  return { bvh, idx, name };
}

// ---- scan: print hand speed peaks to pick clip windows ----------------------
async function scan(name) {
  await ensureBVH(name);
  const { bvh, idx } = loadBVH(name);
  const fps = 1 / bvh.frameTime;
  let prev = null;
  const rows = [];
  for (let f = 0; f < bvh.nFrames; f++) {
    const a = armFrame(bvh, f, idx);
    const sp = { L: 0, R: 0 };
    if (prev) {
      for (const s of ['Left', 'Right']) {
        const d = sub(a[s].wrist, prev[s].wrist);
        sp[s[0]] = Math.hypot(d[0], d[1], d[2]) * fps;
      }
    }
    rows.push({ f, t: f / fps, L: sp.L, R: sp.R, wl: a.Left.wrist, wr: a.Right.wrist });
    prev = a;
  }
  // local maxima of max hand speed, spaced at least 0.6 s
  const speed = (r) => Math.max(r.L, r.R);
  const peaks = [];
  for (let f = 1; f < rows.length - 1; f++) {
    if (speed(rows[f]) >= speed(rows[f - 1]) && speed(rows[f]) >= speed(rows[f + 1]) && speed(rows[f]) > 1.4) {
      const p = rows[f];
      if (!peaks.length || p.t - peaks[peaks.length - 1].t > 0.6) peaks.push(p);
      else if (speed(p) > speed(peaks[peaks.length - 1])) peaks[peaks.length - 1] = p;
    }
  }
  peaks.sort((a, b) => speed(b) - speed(a));
  console.log(`\n== ${name} frames=${bvh.nFrames} dur=${(bvh.nFrames / fps).toFixed(1)}s fps=${fps.toFixed(1)} cols=${bvh.nCols}`);
  for (const p of peaks.slice(0, 12)) {
    console.log(`  t=${p.t.toFixed(2)} f=${p.f} speed=${speed(p).toFixed(2)} L=${p.L.toFixed(2)} R=${p.R.toFixed(2)} wristL=(${p.wl.map((v) => v.toFixed(2))}) wristR=(${p.wr.map((v) => v.toFixed(2))})`);
  }
  // static pose stats at a few times (to find raised-arm frames for aim clips)
  for (const t of [0.05, 0.25, 0.5, 0.75, 0.95]) {
    const r = rows[Math.floor(t * (rows.length - 1))];
    console.log(`  pose t=${r.t.toFixed(2)} armL up=(${rows[0] && ''}) wristL=(${r.wl.map((v) => v.toFixed(2))}) wristR=(${r.wr.map((v) => v.toFixed(2))})`);
  }
}

// ---- still: find low-speed windows (for guard/idle/aim loop clips) ----------
async function still(name, win = 1.2) {
  await ensureBVH(name);
  const { bvh, idx } = loadBVH(name);
  const fps = 1 / bvh.frameTime;
  const rows = [];
  let prev = null;
  for (let f = 0; f < bvh.nFrames; f++) {
    const a = armFrame(bvh, f, idx);
    let sp = 0;
    if (prev) for (const s of ['Left', 'Right']) {
      const d = sub(a[s].wrist, prev[s].wrist);
      sp = Math.max(sp, Math.hypot(d[0], d[1], d[2]) * fps);
    }
    rows.push({ t: f / fps, sp, wl: a.Left.wrist, wr: a.Right.wrist });
    prev = a;
  }
  // drop the first 0.2 s (rest pose jump)
  const start = Math.ceil(0.2 * fps), n = Math.ceil(win * fps);
  const out = [];
  for (let i = start; i + n < rows.length; i += Math.ceil(fps * 0.1)) {
    let mx = 0;
    const mean = { ly: 0, lz: 0, ry: 0, rz: 0, lx: 0, rx: 0 };
    for (let k = i; k < i + n; k++) {
      mx = Math.max(mx, rows[k].sp);
      mean.ly += rows[k].wl[1]; mean.lz += rows[k].wl[2]; mean.lx += rows[k].wl[0];
      mean.ry += rows[k].wr[1]; mean.rz += rows[k].wr[2]; mean.rx += rows[k].wr[0];
    }
    for (const k of Object.keys(mean)) mean[k] /= n;
    out.push({ t0: rows[i].t, t1: rows[i + n].t, mx, ...mean });
  }
  out.sort((a, b) => a.mx - b.mx);
  console.log(`\n== still ${name} win=${win}s`);
  for (const o of out.slice(0, 10)) {
    console.log(`  t=${o.t0.toFixed(2)}..${o.t1.toFixed(2)} maxSpeed=${o.mx.toFixed(1)} wristL=(${o.lx.toFixed(1)},${o.ly.toFixed(1)},${o.lz.toFixed(1)}) wristR=(${o.rx.toFixed(1)},${o.ry.toFixed(1)},${o.rz.toFixed(1)})`);
  }
}

// ---- build -------------------------------------------------------------------
// Clip windows picked from the scan/still output (hand speed peaks and low-speed
// holds). hit null = auto peak hand speed; hit 0.5 = idle loop without a strike.
const CLIP_SPECS = [
  { key: 'guard', file: '14_01.bvh', t0: 3.13, t1: 4.34, label: 'Boxing guard', use: 'idle', hit: 0.5, loop: true },
  { key: 'jab', file: '14_01.bvh', t0: 15.14, t1: 16.05, label: 'Boxing jab', use: 'melee', loop: false },
  { key: 'cross', file: '14_02.bvh', t0: 7.95, t1: 8.90, label: 'Boxing cross', use: 'melee', loop: false },
  { key: 'hook', file: '14_01.bvh', t0: 36.85, t1: 37.80, label: 'Boxing hook', use: 'melee', loop: false },
  { key: 'uppercut', file: '14_03.bvh', t0: 33.48, t1: 34.43, label: 'Boxing uppercut', use: 'melee', loop: false },
  { key: 'slam', file: '13_18.bvh', t0: 15.30, t1: 16.25, label: 'Two-arm hammer strike', use: 'melee', loop: false },
  { key: 'slash', file: '02_07.bvh', t0: 15.00, t1: 15.98, label: 'Sword slash', use: 'melee', loop: false },
  { key: 'slash2', file: '02_08.bvh', t0: 1.45, t1: 2.50, label: 'Sword cut', use: 'melee', loop: false },
  { key: 'slash3', file: '02_09.bvh', t0: 5.10, t1: 6.10, label: 'Sword swing', use: 'melee', loop: false },
  { key: 'sword_guard', file: '02_07.bvh', t0: 17.32, t1: 18.73, label: 'Sword guard', use: 'idle', hit: 0.5, loop: true },
  { key: 'aim', file: '13_20.bvh', t0: 7.90, t1: 9.31, label: 'Both arms aimed forward', use: 'ranged idle', hit: 0.5, loop: true },
  { key: 'point', file: '13_26.bvh', t0: 10.38, t1: 11.32, label: 'Raise arm and point', use: 'rocket', loop: false },
];

const FPS_OUT = 30;

function sampleClip(name, t0, t1, hitOverride = null, loop = true) {
  const { bvh, idx } = loadBVH(name);
  const inFps = 1 / bvh.frameTime;
  const n = Math.max(2, Math.round((t1 - t0) * FPS_OUT) + 1);
  const frames = [];
  const raw = [];
  for (let k = 0; k < n; k++) {
    const u = k / (n - 1);
    const f = Math.min(bvh.nFrames - 1, Math.round((t0 + (t1 - t0) * u) * inFps));
    const a = armFrame(bvh, f, idx);
    frames.push([
      ...a.Left.up.map((v) => +v.toFixed(3)),
      ...a.Left.fo.map((v) => +v.toFixed(3)),
      ...a.Right.up.map((v) => +v.toFixed(3)),
      ...a.Right.fo.map((v) => +v.toFixed(3)),
    ]);
    raw.push(a);
  }
  if (loop) {
    // blend the last 15% of frames into frame 0 so the loop wraps without a jump
    const m = Math.max(2, Math.round(n * 0.15));
    for (let j = 0; j < m; j++) {
      const k = n - m + j;
      const w = (j + 1) / m;
      const s = w * w * (3 - 2 * w);
      const key = frames[k], first = frames[0];
      for (let q = 0; q < 12; q++) key[q] = +(key[q] * (1 - s) + first[q] * s).toFixed(3);
      for (let q = 0; q < 12; q += 3) {
        const l = Math.hypot(key[q], key[q + 1], key[q + 2]) || 1;
        key[q] = +(key[q] / l).toFixed(3); key[q + 1] = +(key[q + 1] / l).toFixed(3); key[q + 2] = +(key[q + 2] / l).toFixed(3);
      }
    }
  }
  // hit fraction: time of peak hand speed on either hand, measured at full
  // source frame rate so short fast strikes are not lost by 30 fps sampling
  let hit = hitOverride;
  if (hit == null) {
    const f0 = Math.round(t0 * inFps), f1 = Math.min(bvh.nFrames - 1, Math.round(t1 * inFps));
    let best = 0, bestF = Math.round((f0 + f1) / 2);
    let prevA = armFrame(bvh, f0, idx);
    for (let f = f0 + 1; f <= f1; f++) {
      const a = armFrame(bvh, f, idx);
      for (const s of ['Left', 'Right']) {
        const d = sub(a[s].wrist, prevA[s].wrist);
        const v = Math.hypot(d[0], d[1], d[2]);
        if (v > best) { best = v; bestF = f; }
      }
      prevA = a;
    }
    hit = +(((bestF / inFps) - t0) / Math.max(1e-6, t1 - t0)).toFixed(2);
  }
  return { fps: FPS_OUT, frames: n, hit, loop, keys: frames };
}

async function build() {
  const clips = {};
  for (const spec of CLIP_SPECS) await ensureBVH(spec.file);
  for (const spec of CLIP_SPECS) {
    const { key, file, t0, t1, label, hit, loop, use } = spec;
    clips[key] = { name: label, source: `cmu/${file}`, use: use || '', ...sampleClip(file, t0, t1, hit ?? null, loop !== false) };
  }
  const lines = [];
  lines.push('// Generated by mech-mocap-build.mjs. Do not edit by hand.');
  lines.push('// Real arm motion retargeted from CMU Graphics Lab Motion Capture Database BVH');
  lines.push('// files (mocap.cs.cmu.edu, BVH conversion by Bruce Hahne). CMU data is free');
  lines.push('// for all uses; keep this credit when you reuse the data.');
  lines.push('//');
  lines.push('// Each frame has 12 numbers in the mech torso frame (x right, y up, z forward):');
  lines.push('// left upper arm dir, left forearm dir, right upper arm dir, right forearm dir.');
  lines.push('// "hit" is the normalised time (0..1) of peak hand speed in the clip.');
  lines.push('');
  lines.push('export const MOCAP_ARM_SOURCE = {');
  lines.push("  name: 'CMU Graphics Lab Motion Capture Database',");
  lines.push("  url: 'http://mocap.cs.cmu.edu/',");
  lines.push("  note: 'BVH files in mocap/; free for all uses, do not resell the data itself.',");
  lines.push('};');
  lines.push('');
  lines.push('export const ARM_CLIPS = {');
  for (const [key, c] of Object.entries(clips)) {
    lines.push(`  ${key}: {`);
    lines.push(`    name: ${JSON.stringify(c.name)}, source: ${JSON.stringify(c.source)}, use: ${JSON.stringify(c.use)},`);
    lines.push(`    fps: ${c.fps}, frames: ${c.frames}, hit: ${c.hit}, loop: ${c.loop},`);
    lines.push('    keys: [');
    for (const k of c.keys) lines.push(`      [${k.join(',')}],`);
    lines.push('    ],');
    lines.push('  },');
  }
  lines.push('};');
  lines.push('');
  lines.push('export function validateMocapClips() {');
  lines.push('  const errors = [];');
  lines.push('  for (const [id, c] of Object.entries(ARM_CLIPS)) {');
  lines.push('    if (!(c.frames >= 2)) errors.push(`${id}: too few frames`);');
  lines.push('    if (c.keys.length !== c.frames) errors.push(`${id}: keys ${c.keys.length} != frames ${c.frames}`);');
  lines.push('    if (!(c.hit >= 0 && c.hit <= 1)) errors.push(`${id}: hit out of range`);');
  lines.push('    for (const k of c.keys) {');
  lines.push('      if (k.length !== 12) { errors.push(`${id}: bad key length`); break; }');
  lines.push('      if (!k.every(Number.isFinite)) { errors.push(`${id}: non-finite key`); break; }');
  lines.push('      for (let s = 0; s < 12; s += 3) {');
  lines.push('        const l = Math.hypot(k[s], k[s + 1], k[s + 2]);');
  lines.push('        if (l < 0.99 || l > 1.01) { errors.push(`${id}: non-unit direction`); break; }');
  lines.push('      }');
  lines.push('    }');
  lines.push('  }');
  lines.push('  return { ok: errors.length === 0, errors, clips: Object.keys(ARM_CLIPS).length };');
  lines.push('}');
  lines.push('');
  const out = path.join(ROOT, 'mech-mocap-arms.mjs');
  fs.writeFileSync(out, lines.join('\n'));
  console.log(`wrote ${path.basename(out)} with ${Object.keys(clips).length} clips`);
  for (const [k, c] of Object.entries(clips)) console.log(`  ${k}: ${c.frames} frames, hit ${c.hit}, source ${c.source}`);
}

export { parseBVH, evalFrame, loadBVH, armFrame };

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
const [, , cmd, ...rest] = process.argv;
if (isMain) {
  const files = rest.filter((a) => !a.startsWith('--'));
  if (cmd === 'scan') { for (const f of files) await scan(f); }
  else if (cmd === 'still') await still(files[0], files[1] ? Number(files[1]) : 1.2);
  else if (cmd === 'build') await build();
  else console.log('usage: node mech-mocap-build.mjs scan <file.bvh> [...] | still <file.bvh> [win] | build [--offline]');
}
