import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import tasksMd from '../../TASKS.md?raw';
import activity, { type Activity } from 'virtual:sable-activity';
import './style.css';

type StatusKind = 'done' | 'open' | 'claimed' | 'blocked';

interface Task {
  id: string;
  title: string;
  detail: string;
  phase: string;
  status: string;
  kind: StatusKind;
  block?: THREE.Mesh;
  row?: HTMLElement;
}

const LABEL: Record<StatusKind, string> = { done: 'Done', open: 'Open', claimed: 'Claimed', blocked: 'Blocked' };
const COLOR: Record<StatusKind, number> = { done: 0x2f9c82, open: 0xf5a524, claimed: 0x4aa8ff, blocked: 0xe2554d };
const HEIGHT: Record<StatusKind, number> = { done: 0.55, open: 1.9, claimed: 1.4, blocked: 1.4 };
const ORDER: StatusKind[] = ['blocked', 'claimed', 'open', 'done'];
const SRC_LABEL: Record<Activity['source'], string> = { commit: 'commit', decision: 'decision', chat: 'chat', session: 'session' };
const SRC_COLOR: Record<Activity['source'], number> = { commit: 0x9ad0ff, decision: 0xc792ea, chat: 0xffb347, session: 0xff8fab };

// Newest work per task ID, from git commits, the decisions log and the chat/session notes.
const byTask = new Map<string, Activity[]>();
for (const a of activity) {
  for (const id of a.tasks) {
    const list = byTask.get(id) ?? [];
    list.push(a);
    byTask.set(id, list);
  }
}

function latestWork(id: string): Activity | undefined {
  return byTask.get(id)?.[0];
}

function workLine(a: Activity): string {
  return `${a.date} · ${SRC_LABEL[a.source]} ${a.ref} · ${a.title}`;
}

function plain(text: string): string {
  return text.replace(/`/g, '').replace(/\*\*/g, '').trim();
}

function statusKind(text: string): StatusKind {
  const t = text.trim().toLowerCase();
  if (t.startsWith('done')) return 'done';
  if (t.startsWith('claimed')) return 'claimed';
  if (t.startsWith('blocked')) return 'blocked';
  return 'open';
}

function parseTasks(md: string): Task[] {
  const tasks: Task[] = [];
  let phase = 'Tasks';
  for (const raw of md.split(/\r?\n/)) {
    const line = raw.trim();
    if (line.startsWith('## ')) {
      phase = line.slice(3).trim();
      continue;
    }
    if (!/^\|\s*T\d+/.test(line)) continue;
    const cells = line
      .replace(/^\|/, '')
      .replace(/\|$/, '')
      .split('|')
      .map((c) => c.trim());
    if (cells.length < 6) continue;
    const id = cells[0];
    const clean = plain(cells[1]);
    const cut = clean.indexOf(':');
    const title = cut > 0 ? clean.slice(0, cut).trim() : clean;
    const detail = cut > 0 ? clean.slice(cut + 1).trim() : '';
    const status = plain(cells[5]);
    tasks.push({ id, title, detail, phase, status, kind: statusKind(status) });
  }
  return tasks;
}

const tasks = parseTasks(tasksMd);
const counts: Record<StatusKind, number> = { done: 0, open: 0, claimed: 0, blocked: 0 };
for (const t of tasks) counts[t.kind]++;
const total = tasks.length;
const remaining = total - counts.done;

// ----- header stats -----
const statsEl = document.getElementById('stats')!;
const pct = total > 0 ? Math.round((counts.done / total) * 100) : 0;
statsEl.innerHTML =
  `<span class="stat done">Done <b>${counts.done}</b>/${total}</span>` +
  `<span class="bar" title="${pct}% done"><i style="width:${pct}%"></i></span>` +
  (counts.open > 0 ? `<span class="stat open">Open <b>${counts.open}</b></span>` : '') +
  (counts.claimed > 0 ? `<span class="stat claimed">Claimed <b>${counts.claimed}</b></span>` : '') +
  (counts.blocked > 0 ? `<span class="stat blocked">Blocked <b>${counts.blocked}</b></span>` : '');

// ----- side panel -----
const panel = document.getElementById('panel')!;

function makeRow(t: Task): HTMLElement {
  const row = document.createElement('button');
  row.type = 'button';
  row.className = `task ${t.kind}`;
  const id = document.createElement('span');
  id.className = 'tid';
  id.textContent = t.id;
  const body = document.createElement('span');
  body.className = 'tbody';
  const title = document.createElement('span');
  title.className = 'ttl';
  title.textContent = t.title;
  const det = document.createElement('span');
  det.className = 'tdet';
  det.textContent = t.detail || t.phase;
  body.append(title, det);
  const lw = latestWork(t.id);
  if (lw) {
    const last = document.createElement('span');
    last.className = `tlast ${lw.source}`;
    last.textContent = `Last: ${workLine(lw)}`;
    body.append(last);
  }
  const chip = document.createElement('span');
  chip.className = `chip ${t.kind}`;
  chip.textContent = LABEL[t.kind];
  row.append(id, body, chip);
  row.title = t.status;
  row.addEventListener('mouseenter', () => setHover(t));
  row.addEventListener('mouseleave', () => setHover(null));
  row.addEventListener('click', () => setHover(t, true));
  row.addEventListener('dblclick', () => focusTask(t));
  t.row = row;
  return row;
}

const summary = document.createElement('div');
summary.className = 'summary';
const big = document.createElement('div');
big.className = remaining === 0 ? 'big none' : 'big';
big.textContent = `${remaining} remaining`;
const sub = document.createElement('div');
sub.className = 'sub';
sub.textContent = `${pct}% done · ${total} tasks in TASKS.md`;
summary.append(big, sub);
panel.append(summary);

const openTasks = tasks
  .filter((t) => t.kind !== 'done')
  .sort((a, b) => ORDER.indexOf(a.kind) - ORDER.indexOf(b.kind) || a.id.localeCompare(b.id));

const remTitle = document.createElement('h2');
remTitle.className = 'sec-title';
remTitle.textContent = openTasks.length > 0 ? 'Remaining' : 'Nothing remaining';
panel.append(remTitle);

const remList = document.createElement('div');
remList.className = 'list';
for (const t of openTasks) remList.append(makeRow(t));
panel.append(remList);

function makeConv(c: Activity): HTMLElement {
  const box = document.createElement('div');
  box.className = `conv ${c.source}`;
  const head = document.createElement('div');
  head.className = 'conv-head';
  const kind = document.createElement('span');
  kind.className = 'conv-kind';
  kind.textContent = c.source === 'chat' ? `Chat ${c.ref}` : `Session ${c.ref}`;
  const date = document.createElement('span');
  date.className = 'conv-date';
  date.textContent = c.date || 'date unknown';
  head.append(kind, date);
  const title = document.createElement('div');
  title.className = 'conv-title';
  title.textContent = c.title;
  box.append(head, title);
  if (c.detail) {
    const line = document.createElement('div');
    line.className = 'conv-det';
    line.textContent = c.detail;
    box.append(line);
  }
  const tags = document.createElement('div');
  tags.className = 'conv-tags';
  if (c.tasks.length > 0) {
    for (const id of c.tasks) {
      const tag = document.createElement('span');
      tag.className = 'tag';
      tag.textContent = id;
      tags.append(tag);
    }
  } else {
    const none = document.createElement('span');
    none.className = 'conv-none';
    none.textContent = 'no task ID';
    tags.append(none);
  }
  box.append(tags);
  return box;
}

const convs = activity.filter((a) => a.source === 'chat' || a.source === 'session');
if (convs.length > 0) {
  const convTitle = document.createElement('h2');
  convTitle.className = 'sec-title';
  convTitle.textContent = `Conversations (${convs.length})`;
  panel.append(convTitle);
  const convList = document.createElement('div');
  convList.className = 'list';
  for (const c of convs) convList.append(makeConv(c));
  panel.append(convList);
}

const doneTasks = tasks.filter((t) => t.kind === 'done');
if (doneTasks.length > 0) {
  const det = document.createElement('details');
  const sum = document.createElement('summary');
  sum.textContent = `Done (${doneTasks.length})`;
  const list = document.createElement('div');
  list.className = 'list';
  for (const t of doneTasks) list.append(makeRow(t));
  det.append(sum, list);
  panel.append(det);
}

// ----- 3D board -----
const canvas = document.getElementById('scene') as HTMLCanvasElement;
const tip = document.getElementById('tip')!;

const renderer = new THREE.WebGLRenderer({ canvas, antialias: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x050a16);
scene.fog = new THREE.Fog(0x050a16, 46, 95);

const camera = new THREE.PerspectiveCamera(42, 1, 0.1, 400);
camera.position.set(2, 27, 36);

const controls = new OrbitControls(camera, canvas);
controls.enableDamping = true;
controls.dampingFactor = 0.08;
controls.autoRotate = true;
controls.autoRotateSpeed = 0.45;
controls.maxPolarAngle = Math.PI * 0.47;
controls.minDistance = 12;
controls.maxDistance = 85;
controls.addEventListener('start', () => {
  controls.autoRotate = false;
});

scene.add(new THREE.HemisphereLight(0x9fc4ff, 0x0a0f1a, 1.15));
const sun = new THREE.DirectionalLight(0xfff1d6, 1.7);
sun.position.set(14, 26, 12);
scene.add(sun);

const floor = new THREE.Mesh(
  new THREE.PlaneGeometry(140, 140),
  new THREE.MeshStandardMaterial({ color: 0x0a1220, roughness: 0.95, metalness: 0.05 }),
);
floor.rotation.x = -Math.PI / 2;
scene.add(floor);

const grid = new THREE.GridHelper(140, 70, 0x1d3557, 0x102036);
grid.position.y = 0.01;
scene.add(grid);

function textTexture(text: string, color: string, px: number, width: number, height: number): THREE.CanvasTexture {
  const c = document.createElement('canvas');
  c.width = width;
  c.height = height;
  const ctx = c.getContext('2d')!;
  ctx.clearRect(0, 0, width, height);
  ctx.font = `700 ${px}px 'Segoe UI', system-ui, Arial, sans-serif`;
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.fillStyle = color;
  ctx.fillText(text, width / 2, height / 2 + 2);
  const tex = new THREE.CanvasTexture(c);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

function labelSprite(text: string, color: string, px: number, width: number, height: number, scale: [number, number]): THREE.Sprite {
  const mat = new THREE.SpriteMaterial({ map: textTexture(text, color, px, width, height), transparent: true, depthWrite: false });
  const sprite = new THREE.Sprite(mat);
  sprite.scale.set(scale[0], scale[1], 1);
  return sprite;
}

const phases: string[] = [];
const byPhase = new Map<string, Task[]>();
for (const t of tasks) {
  if (!byPhase.has(t.phase)) {
    byPhase.set(t.phase, []);
    phases.push(t.phase);
  }
  byPhase.get(t.phase)!.push(t);
}

const COL = 3.4;
const ROW = 4.7;
const maxPerRow = Math.max(1, ...phases.map((p) => byPhase.get(p)!.length));
const board = new THREE.Group();
scene.add(board);

const blocks: THREE.Mesh[] = [];
const boxGeo = new THREE.BoxGeometry(2.4, 1, 2.4);
const beacons: THREE.Mesh[] = [];
const beaconGeo = new THREE.OctahedronGeometry(0.28, 0);

phases.forEach((phase, rowIndex) => {
  const row = byPhase.get(phase)!;
  const z = (rowIndex - (phases.length - 1) / 2) * ROW;
  row.forEach((task, i) => {
    const x = (i - (maxPerRow - 1) / 2) * COL;
    const h = HEIGHT[task.kind];
    const color = COLOR[task.kind];
    const mat = new THREE.MeshStandardMaterial({
      color,
      emissive: color,
      emissiveIntensity: task.kind === 'done' ? 0.18 : 0.5,
      roughness: 0.45,
      metalness: 0.25,
    });
    const mesh = new THREE.Mesh(boxGeo, mat);
    mesh.position.set(x, h / 2, z);
    mesh.scale.set(1, h, 1);
    mesh.userData.task = task;
    task.block = mesh;
    board.add(mesh);
    blocks.push(mesh);

    const idSprite = labelSprite(task.id, task.kind === 'done' ? '#8fe6d2' : '#ffffff', 92, 256, 128, [2.0, 1.0]);
    idSprite.position.set(x, h + 0.85, z);
    board.add(idSprite);

    // A floating marker over remaining tasks that have work in the repo; its colour tells the source.
    const lw = latestWork(task.id);
    if (lw && task.kind !== 'done') {
      const bc = SRC_COLOR[lw.source];
      const beacon = new THREE.Mesh(
        beaconGeo,
        new THREE.MeshStandardMaterial({ color: bc, emissive: bc, emissiveIntensity: 0.95, roughness: 0.3, metalness: 0.1 }),
      );
      beacon.position.set(x, h + 1.95, z);
      beacon.userData.baseY = h + 1.95;
      board.add(beacon);
      beacons.push(beacon);
    }
  });

  // phase label: "Phase 0 — Repo baseline" shortened to the words before the dash.
  const short = phase.split('—')[0].trim();
  const phaseSprite = labelSprite(short, '#7fb6da', 44, 512, 96, [4.2, 0.8]);
  phaseSprite.position.set((-(maxPerRow - 1) / 2) * COL - 4.6, 0.45, z);
  board.add(phaseSprite);
});

// ----- hover / highlight -----
const ray = new THREE.Raycaster();
const pointer = new THREE.Vector2(-10, -10);
let pointerInside = false;
let hovered: Task | null = null;
let pinned: Task | null = null;

function showTip(t: Task | null): void {
  if (t == null || !pointerInside) {
    tip.classList.add('hidden');
    return;
  }
  tip.innerHTML = '';
  const b = document.createElement('b');
  b.textContent = `${t.id} · ${LABEL[t.kind]}`;
  const line = document.createElement('div');
  line.textContent = t.title;
  const small = document.createElement('small');
  small.textContent = t.phase;
  tip.append(b, line, small);
  const lw = latestWork(t.id);
  if (lw) {
    const work = document.createElement('div');
    work.className = 'tip-work';
    work.textContent = `Last work: ${workLine(lw)}`;
    tip.append(work);
  }
  tip.classList.remove('hidden');
}

function setHover(t: Task | null, pin = false): void {
  if (pin) pinned = pinned === t ? null : t;
  const active = t ?? pinned;
  if (active === hovered) {
    showTip(active);
    return;
  }
  if (hovered?.row) hovered.row.classList.remove('hot');
  hovered = active;
  if (hovered?.row) hovered.row.classList.add('hot');
  showTip(hovered);
}

function focusTask(t: Task): void {
  if (!t.row) return;
  const det = t.row.closest('details') as HTMLDetailsElement | null;
  if (det) det.open = true;
  t.row.scrollIntoView({ block: 'center', behavior: 'smooth' });
  pinned = t;
  setHover(t);
}

canvas.addEventListener('pointermove', (e) => {
  const r = canvas.getBoundingClientRect();
  pointer.x = ((e.clientX - r.left) / r.width) * 2 - 1;
  pointer.y = -((e.clientY - r.top) / r.height) * 2 + 1;
  pointerInside = true;
  tip.style.left = `${e.clientX}px`;
  tip.style.top = `${e.clientY}px`;
});

canvas.addEventListener('pointerleave', () => {
  pointerInside = false;
  setHover(null);
});

canvas.addEventListener('click', () => {
  if (hovered) focusTask(hovered);
});

// ----- resize + loop -----
const narrow = window.matchMedia('(max-width: 760px)');
const BASE_DIST = camera.position.distanceTo(controls.target);

function resize(): void {
  const w = window.innerWidth;
  const h = window.innerHeight;
  renderer.setSize(w, h, false);
  camera.aspect = w / h;
  // Keep the board centered in the free area to the left of the task panel.
  const free = narrow.matches ? w : Math.max(240, panel.getBoundingClientRect().left);
  camera.setViewOffset(w, h, Math.round((w - free) / 2), 0, w, h);
  camera.updateProjectionMatrix();
  // Pull the camera back when the free area is narrow, so the whole board stays in view.
  const dir = camera.position.clone().sub(controls.target);
  dir.setLength(BASE_DIST * Math.min(1.9, Math.max(1, 760 / free)));
  camera.position.copy(controls.target).add(dir);
}
window.addEventListener('resize', resize);
resize();

function frame(): void {
  const time = performance.now() / 1000;
  controls.update();

  for (const b of beacons) {
    b.rotation.y = time * 1.6;
    b.position.y = (b.userData.baseY as number) + Math.sin(time * 2 + b.position.x) * 0.12;
  }

  if (pointerInside) {
    ray.setFromCamera(pointer, camera);
    const hit = ray.intersectObjects(blocks, false)[0];
    const task = hit ? (hit.object.userData.task as Task) : null;
    if (task !== hovered && !pinned) setHover(task);
  }

  const active = hovered ?? pinned;
  for (const task of tasks) {
    const mesh = task.block;
    if (!mesh) continue;
    const mat = mesh.material as THREE.MeshStandardMaterial;
    if (task.kind === 'open') mat.emissiveIntensity = 0.55 + Math.sin(time * 2.6 + mesh.position.x) * 0.25;
    const s = task === active ? 1.12 : 1;
    const h = HEIGHT[task.kind];
    mesh.scale.x += (s - mesh.scale.x) * 0.2;
    mesh.scale.z += (s - mesh.scale.z) * 0.2;
    mesh.scale.y += (h * s - mesh.scale.y) * 0.2;
    mesh.position.y = mesh.scale.y / 2;
  }

  renderer.render(scene, camera);
  requestAnimationFrame(frame);
}

frame();
