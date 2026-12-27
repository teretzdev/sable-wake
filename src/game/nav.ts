import { canStand } from '../data/world';

// Grid navigation for town guards (planning/02-zone-rules.md R8).
// A guard used to walk straight at its target and slide with a few test angles.
// That left guards stuck against block corners, on patrol and in a chase.
// Now a guard plans a path over a 1 m grid of walkable cells (canStand, radius 0.45)
// and then walks the line-of-sight smoothed corners.
// The C# port is unity/Breachline/Assets/Scripts/Core/TownNav.cs; CoreCheck compares paths.

export interface NavPoint {
  x: number;
  z: number;
}

export const NAV_RADIUS = 0.45; // guard body radius used for the grid (same as GuardRadius in TownLaw.cs)
export const NAV_STEP = 1.0; // grid cell size in metres
export const NAV_MIN_X = -74.0; // town land starts at x = -74.2 (onLand in world.ts)
export const NAV_MIN_Z = -45.5; // town land starts at z = -45.6
export const NAV_COLS = 149; // cells from x = -74 to 74
export const NAV_ROWS = 93; // cells from z = -45.5 to 46.5

const ROOT2 = Math.SQRT2;
const LINE_STEP = 0.25; // sample step of the straight-line walk test

export function navCellX(i: number): number {
  return NAV_MIN_X + (i + 0.5) * NAV_STEP;
}

export function navCellZ(j: number): number {
  return NAV_MIN_Z + (j + 0.5) * NAV_STEP;
}

let walkable: Uint8Array | null = null;

// 1 = a guard can stand at the centre of this cell.
function grid(): Uint8Array {
  if (!walkable) {
    walkable = new Uint8Array(NAV_COLS * NAV_ROWS);
    for (let j = 0; j < NAV_ROWS; j++) {
      for (let i = 0; i < NAV_COLS; i++) {
        walkable[j * NAV_COLS + i] = canStand(navCellX(i), navCellZ(j), NAV_RADIUS) ? 1 : 0;
      }
    }
  }
  return walkable;
}

// The walkable cell whose centre is nearest to (x, z); the lower cell index wins a tie.
function nearestWalkable(x: number, z: number): number {
  const g = grid();
  let best = -1;
  let bestD = Infinity;
  for (let j = 0; j < NAV_ROWS; j++) {
    const cz = navCellZ(j);
    for (let i = 0; i < NAV_COLS; i++) {
      const idx = j * NAV_COLS + i;
      if (!g[idx]) continue;
      const dx = navCellX(i) - x;
      const dz = cz - z;
      const d2 = dx * dx + dz * dz;
      if (d2 < bestD || (d2 === bestD && idx < best)) {
        bestD = d2;
        best = idx;
      }
    }
  }
  return best;
}

const DIR_I = [1, -1, 0, 0, 1, 1, -1, -1];
const DIR_J = [0, 0, 1, -1, 1, -1, 1, -1];
const DIR_COST = [1, 1, 1, 1, ROOT2, ROOT2, ROOT2, ROOT2];

function heuristic(i: number, j: number, gi: number, gj: number): number {
  const dx = Math.abs(i - gi);
  const dz = Math.abs(j - gj);
  return dx + dz + (ROOT2 - 2) * Math.min(dx, dz);
}

// A* over the walkable grid. Eight steps, no corner cutting. The heap order is
// (cost so far + estimate, estimate, cell index), so both ports return the same path.
function findCells(start: number, goal: number): number[] {
  const g = grid();
  const n = NAV_COLS * NAV_ROWS;
  const gScore = new Float64Array(n).fill(Infinity);
  const hScore = new Float64Array(n);
  const fScore = new Float64Array(n);
  const came = new Int32Array(n).fill(-1);
  const closed = new Uint8Array(n);
  const gi = goal % NAV_COLS;
  const gj = (goal / NAV_COLS) | 0;

  const heap: number[] = [];
  const less = (a: number, b: number): boolean => {
    if (fScore[a] !== fScore[b]) return fScore[a] < fScore[b];
    if (hScore[a] !== hScore[b]) return hScore[a] < hScore[b];
    return a < b;
  };
  const push = (idx: number): void => {
    heap.push(idx);
    let k = heap.length - 1;
    while (k > 0) {
      const p = (k - 1) >> 1;
      if (!less(heap[k], heap[p])) break;
      const t = heap[k];
      heap[k] = heap[p];
      heap[p] = t;
      k = p;
    }
  };
  const pop = (): number => {
    const top = heap[0];
    const last = heap.pop() as number;
    if (heap.length > 0) {
      heap[0] = last;
      let k = 0;
      for (;;) {
        const l = k * 2 + 1;
        const r = l + 1;
        let m = k;
        if (l < heap.length && less(heap[l], heap[m])) m = l;
        if (r < heap.length && less(heap[r], heap[m])) m = r;
        if (m === k) break;
        const t = heap[k];
        heap[k] = heap[m];
        heap[m] = t;
        k = m;
      }
    }
    return top;
  };

  hScore[start] = heuristic(start % NAV_COLS, (start / NAV_COLS) | 0, gi, gj);
  fScore[start] = hScore[start];
  gScore[start] = 0;
  push(start);

  let best = start;
  let bestH = hScore[start];
  let reached = false;
  while (heap.length > 0) {
    const cur = pop();
    if (closed[cur]) continue;
    closed[cur] = 1;
    if (hScore[cur] < bestH) {
      bestH = hScore[cur];
      best = cur;
    }
    if (cur === goal) {
      reached = true;
      break;
    }
    const ci = cur % NAV_COLS;
    const cj = (cur / NAV_COLS) | 0;
    for (let d = 0; d < 8; d++) {
      const ni = ci + DIR_I[d];
      const nj = cj + DIR_J[d];
      if (ni < 0 || ni >= NAV_COLS || nj < 0 || nj >= NAV_ROWS) continue;
      const nb = nj * NAV_COLS + ni;
      if (!g[nb] || closed[nb]) continue;
      if (DIR_I[d] !== 0 && DIR_J[d] !== 0) {
        // No corner cutting: both side cells must be walkable.
        if (!g[cj * NAV_COLS + ni] || !g[nj * NAV_COLS + ci]) continue;
      }
      const ng = gScore[cur] + DIR_COST[d];
      if (ng < gScore[nb]) {
        gScore[nb] = ng;
        came[nb] = cur;
        const h = heuristic(ni, nj, gi, gj);
        hScore[nb] = h;
        fScore[nb] = ng + h;
        push(nb);
      }
    }
  }

  // When the goal cannot be reached, end at the explored cell closest to it.
  const end = reached ? goal : best;
  const cells: number[] = [];
  for (let cur = end; cur !== -1; cur = came[cur]) {
    cells.push(cur);
    if (cur === start) break;
  }
  cells.reverse();
  return cells;
}

// A guard path from (x, z) to (tx, tz): the start cell centre, the smoothed corners and
// the goal cell centre. Both ends snap to the nearest walkable cell centre.
export function findPath(x: number, z: number, tx: number, tz: number): NavPoint[] {
  const start = nearestWalkable(x, z);
  const goal = nearestWalkable(tx, tz);
  if (start < 0 || goal < 0) return [];
  const cells = findCells(start, goal);
  const pts: NavPoint[] = cells.map((c) => ({
    x: navCellX(c % NAV_COLS),
    z: navCellZ((c / NAV_COLS) | 0),
  }));
  // String pull: from each anchor, jump to the farthest point the guard can walk to straight.
  const out: NavPoint[] = [pts[0]];
  let i = 0;
  while (i < pts.length - 1) {
    let j = i + 1;
    for (let k = pts.length - 1; k > i; k--) {
      if (lineClear(pts[i], pts[k])) {
        j = k;
        break;
      }
    }
    out.push(pts[j]);
    i = j;
  }
  return out;
}

// True when a guard (radius 0.45) can walk the straight line from a to b.
function lineClear(a: NavPoint, b: NavPoint): boolean {
  const dx = b.x - a.x;
  const dz = b.z - a.z;
  const dist = Math.sqrt(dx * dx + dz * dz);
  const n = Math.max(1, Math.ceil(dist / LINE_STEP));
  for (let k = 1; k < n; k++) {
    const t = k / n;
    if (!canStand(a.x + dx * t, a.z + dz * t, NAV_RADIUS)) return false;
  }
  return true;
}
