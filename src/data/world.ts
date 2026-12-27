import { BAY_POLY, BRIDGE, DISTRICTS, GATES, SHOP_POS, START_POS, type Zone } from './town';

// Map pixels (1600 x 1150 base map) -> 3D world units. 10 map px = 1 world unit.
export const SCALE = 0.1;
export const CX = 800;
export const CY = 560;
export const wx = (mapX: number): number => (mapX - CX) * SCALE;
export const wz = (mapY: number): number => (mapY - CY) * SCALE;

export function makeRng(seed: number): () => number {
  let a = seed >>> 0;
  return () => {
    a |= 0;
    a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

export interface WorldRect {
  x1: number;
  x2: number;
  z1: number;
  z2: number;
}

export function districtRect(id: string): WorldRect {
  const d = DISTRICTS.find((x) => x.id === id);
  if (!d) throw new Error(`Unknown district ${id}`);
  return {
    x1: wx(d.rect.x),
    x2: wx(d.rect.x + d.rect.w),
    z1: wz(d.rect.y),
    z2: wz(d.rect.y + d.rect.h),
  };
}

export interface BuildingDef {
  x: number;
  z: number;
  w: number;
  d: number;
  h: number;
  district: string;
  kind: 'tower' | 'block' | 'shed' | 'house';
}

export interface TreeDef {
  x: number;
  z: number;
  s: number;
}

export interface Poi {
  x: number;
  z: number;
}

export const LANDMARK_POS: Record<string, Poi> = {
  bridge: { x: wx(786), z: wz(594) },
  vault: { x: wx(265), z: wz(340) },
  tower: { x: wx(645), z: wz(334) },
  glasshouse: { x: wx(265), z: wz(826) },
  market: { x: wx(841), z: wz(792) },
  shop: { x: wx(SHOP_POS.x), z: wz(SHOP_POS.y) },
  docks: { x: wx(1196), z: wz(746) },
  harbor: { x: wx(1340), z: wz(830) },
};

export const SPAWN: Poi = { x: wx(START_POS.x), z: wz(START_POS.y) };

// ----- The Hinge (planning/13-evil-lab.md) -----
// The Hinge sits at the old Marrow Ironworks: west end of Foundry Row, one block from the north bank.
export const HINGE_FRONT = { x: wx(985), z: wz(462) }; // front building center (18.5, -9.8)
export const HINGE_SIZE = { w: 6.2, h: 5.6, d: 4.2 };
// Staff door on the south face; HINGE_STAND is where you stand outside and where you exit to.
export const HINGE_STAFF_DOOR = { x: HINGE_FRONT.x + 1.95, z: HINGE_FRONT.z + HINGE_SIZE.d / 2 + 0.06 };
export const HINGE_STAND = { x: HINGE_STAFF_DOOR.x, z: HINGE_FRONT.z + HINGE_SIZE.d / 2 + 2.1 };

export const GATE_POS: Record<string, Poi> = Object.fromEntries(
  GATES.map((g) => [g.id, { x: wx(g.pos[0]), z: wz(g.pos[1]) }]),
);

export const BRIDGE_WORLD = {
  x1: wx(BRIDGE.x),
  x2: wx(BRIDGE.x + BRIDGE.w),
  z1: wz(BRIDGE.y),
  z2: wz(BRIDGE.y + BRIDGE.h),
  y: 0.22,
};

export const ROAD_STRIPS = [
  { x1: -1.4, z1: -36.2, x2: -1.4, z2: -3.9, w: 1.9 }, // Bridge Street north
  { x1: -1.4, z1: 10.6, x2: -1.4, z2: 32.6, w: 1.9 }, // Bridge Street south
  { x1: 25.0, z1: -40.2, x2: 25.0, z2: -3.9, w: 1.7 }, // Gear Street
  { x1: -68.8, z1: -10.8, x2: -33.8, z2: -10.8, w: 1.7 }, // Ledger Lane
  { x1: -20.0, z1: -7.4, x2: -4.0, z2: -7.4, w: 1.6 }, // Clockyard
  { x1: -68.8, z1: 33.6, x2: -11.0, z2: 33.6, w: 1.7 }, // Hearth Lane
  { x1: 21.8, z1: 28.2, x2: 51.8, z2: 28.8, w: 1.6 }, // Salt Row
  { x1: 53.0, z1: 30.2, x2: 74.0, z2: 30.2, w: 1.6 }, // Beacon Walk
];

export const ROAD_RINGS = [
  { cx: -5.2, cz: -20.4, rx: 26.2, rz: 18.0, w: 1.9 }, // Lantern Ring north
  { cx: -4.0, cz: 24.8, rx: 28.5, rz: 15.4, w: 1.9 }, // Lantern Ring south
];

export const WATER_BAY: Array<[number, number]> = BAY_POLY.map(([px, py]) => [wx(px), wz(py)]);
export const WATER_RIVER: Array<[number, number]> = [
  [wx(40), wz(536)],
  [wx(1320), wz(536)],
  [wx(1320), wz(648)],
  [wx(40), wz(648)],
];

export interface KeyPickupDef {
  id: string;
  name: string;
  zone: Zone;
  x: number;
  z: number;
  source: string;
  color: string;
}

// One key item per zone, at the landmark named in planning/03-breach-map.md (key cycle).
export const KEY_PICKUPS: KeyPickupDef[] = [
  { id: 'keycard', name: 'Modern key card', zone: 'modern', x: wx(308), z: wz(368), source: 'Vault security office', color: '#4fb3e8' },
  { id: 'cipher', name: 'Sci-fi cipher', zone: 'scifi', x: wx(666), z: wz(382), source: 'Tower data core', color: '#ff4fd8' },
  { id: 'rune', name: 'Fantasy rune', zone: 'fantasy', x: wx(940), z: wz(858), source: 'Guild ledger at the Market', color: '#f0c96a' },
];

const KEEPOUT: Array<{ x: number; z: number; r: number }> = [
  { x: LANDMARK_POS.vault.x, z: LANDMARK_POS.vault.z, r: 3.4 },
  { x: LANDMARK_POS.tower.x, z: LANDMARK_POS.tower.z, r: 5.2 },
  { x: LANDMARK_POS.glasshouse.x, z: LANDMARK_POS.glasshouse.z, r: 4.2 },
  { x: LANDMARK_POS.market.x, z: LANDMARK_POS.market.z, r: 3.2 },
  { x: LANDMARK_POS.shop.x, z: LANDMARK_POS.shop.z, r: 2.9 },
  { x: LANDMARK_POS.docks.x + 3, z: LANDMARK_POS.docks.z, r: 3.2 },
  { x: LANDMARK_POS.harbor.x, z: LANDMARK_POS.harbor.z, r: 2.6 },
  { x: HINGE_FRONT.x, z: HINGE_FRONT.z + 0.6, r: 5.6 }, // Hinge front and its forecourt
  ...GATES.map((g) => ({ x: GATE_POS[g.id].x, z: GATE_POS[g.id].z, r: 2.0 })),
  ...KEY_PICKUPS.map((p) => ({ x: p.x, z: p.z, r: 1.8 })),
];

interface DistrictSpec {
  cell: number;
  hMin: number;
  hMax: number;
  kind: BuildingDef['kind'];
  density: number;
  pad: number;
}

const SPECS: Record<string, DistrictSpec> = {
  'vault-quarter': { cell: 4.6, hMin: 4.6, hMax: 8.2, kind: 'block', density: 0.78, pad: 1.3 },
  'spire-heights': { cell: 4.1, hMin: 6.0, hMax: 12.5, kind: 'tower', density: 0.76, pad: 1.3 },
  'foundry-row': { cell: 5.4, hMin: 2.6, hMax: 4.6, kind: 'shed', density: 0.8, pad: 1.3 },
  'glasshouse-green': { cell: 4.4, hMin: 2.6, hMax: 4.4, kind: 'house', density: 0.38, pad: 1.7 },
  'the-rows': { cell: 3.6, hMin: 3.2, hMax: 5.6, kind: 'house', density: 0.84, pad: 1.3 },
  'market-row': { cell: 4.0, hMin: 3.4, hMax: 5.6, kind: 'house', density: 0.66, pad: 1.3 },
  docklands: { cell: 4.8, hMin: 2.8, hMax: 5.0, kind: 'shed', density: 0.66, pad: 1.3 },
};

function rectHitsCircle(x: number, z: number, w: number, d: number, cx: number, cz: number, r: number): boolean {
  const nx = Math.max(x - w / 2, Math.min(cx, x + w / 2));
  const nz = Math.max(z - d / 2, Math.min(cz, z + d / 2));
  return (nx - cx) ** 2 + (nz - cz) ** 2 < r * r;
}

function rectHitsRoad(x: number, z: number, w: number, d: number): boolean {
  const hw = w / 2 + 0.55;
  const hd = d / 2 + 0.55;
  for (const s of ROAD_STRIPS) {
    const minX = Math.min(s.x1, s.x2) - s.w / 2;
    const maxX = Math.max(s.x1, s.x2) + s.w / 2;
    const minZ = Math.min(s.z1, s.z2) - s.w / 2;
    const maxZ = Math.max(s.z1, s.z2) + s.w / 2;
    if (x + hw > minX && x - hw < maxX && z + hd > minZ && z - hd < maxZ) return true;
  }
  for (const r of ROAD_RINGS) {
    const band = Math.max(0.1, (r.w / 2 + 0.75) / ((r.rx + r.rz) / 2));
    for (const [px, pz] of [[x - w / 2, z - d / 2], [x + w / 2, z - d / 2], [x - w / 2, z + d / 2], [x + w / 2, z + d / 2], [x, z]]) {
      const rr = Math.hypot((px - r.cx) / r.rx, (pz - r.cz) / r.rz);
      if (rr > 1 - band && rr < 1 + band) return true;
    }
  }
  return false;
}

function makeBuildings(): BuildingDef[] {
  const rng = makeRng(20261220);
  const list: BuildingDef[] = [];
  for (const d of DISTRICTS) {
    const spec = SPECS[d.id];
    if (!spec) continue;
    const r = districtRect(d.id);
    const cols = Math.floor((r.x2 - r.x1 - spec.pad * 2) / spec.cell);
    const rows = Math.floor((r.z2 - r.z1 - spec.pad * 2) / spec.cell);
    const ox = r.x1 + spec.pad + (r.x2 - r.x1 - spec.pad * 2 - cols * spec.cell) / 2;
    const oz = r.z1 + spec.pad + (r.z2 - r.z1 - spec.pad * 2 - rows * spec.cell) / 2;
    for (let i = 0; i < cols; i++) {
      for (let j = 0; j < rows; j++) {
        const roll = rng();
        const rw = rng();
        const rd = rng();
        const rh = rng();
        if (roll > spec.density) continue;
        const w = spec.cell * (0.56 + rw * 0.2);
        const dd = spec.cell * (0.56 + rd * 0.2);
        const x = ox + (i + 0.5) * spec.cell + (rw - 0.5) * 0.5;
        const z = oz + (j + 0.5) * spec.cell + (rd - 0.5) * 0.5;
        if (KEEPOUT.some((k) => rectHitsCircle(x, z, w, dd, k.x, k.z, k.r))) continue;
        if (rectHitsRoad(x, z, w, dd)) continue;
        if (spec.kind === 'tower') {
          // Taller towers sit closer to the center of Spire Heights.
          const distC = Math.hypot(x - LANDMARK_POS.tower.x, z - LANDMARK_POS.tower.z);
          const centerBoost = Math.max(0, 1 - distC / 20) * 3.5;
          list.push({ x, z, w, d: dd, h: spec.hMin + rh * (spec.hMax - spec.hMin) + centerBoost, district: d.id, kind: spec.kind });
        } else {
          list.push({ x, z, w, d: dd, h: spec.hMin + rh * (spec.hMax - spec.hMin), district: d.id, kind: spec.kind });
        }
      }
    }
  }
  return list;
}

export const BUILDINGS: BuildingDef[] = makeBuildings();

function makeTrees(): TreeDef[] {
  const rng = makeRng(7771);
  const r = districtRect('glasshouse-green');
  const out: TreeDef[] = [];
  let guard = 0;
  while (out.length < 20 && guard++ < 400) {
    const x = r.x1 + 1.5 + rng() * (r.x2 - r.x1 - 3);
    const z = r.z1 + 1.5 + rng() * (r.z2 - r.z1 - 3);
    const g = LANDMARK_POS.glasshouse;
    if (Math.hypot(x - g.x, z - g.z) < 4.8) continue;
    if (Math.hypot(x - LANDMARK_POS.shop.x, z - LANDMARK_POS.shop.z) < 3) continue;
    if (BUILDINGS.some((b) => Math.abs(x - b.x) < b.w / 2 + 0.8 && Math.abs(z - b.z) < b.d / 2 + 0.8)) continue;
    if (out.some((t) => Math.hypot(x - t.x, z - t.z) < 2.2)) continue;
    out.push({ x, z, s: 0.8 + rng() * 0.55 });
  }
  return out;
}

export const TREES: TreeDef[] = makeTrees();

function pointInPoly(px: number, py: number, poly: Array<[number, number]>): boolean {
  let inside = false;
  for (let i = 0, j = poly.length - 1; i < poly.length; j = i++) {
    const xi = poly[i][0];
    const yi = poly[i][1];
    const xj = poly[j][0];
    const yj = poly[j][1];
    if (yi > py !== yj > py && px < ((xj - xi) * (py - yi)) / (yj - yi) + xi) inside = !inside;
  }
  return inside;
}

// Walk rules in world space: stay on land, do not walk on water, except Old Bridge.
export function onLand(x: number, z: number): boolean {
  const mx = x / SCALE + CX;
  const mz = z / SCALE + CY;
  if (mx < 58 || mx > 1548 || mz < 104 || mz > 1030) return false;
  const onBridge = x > BRIDGE_WORLD.x1 - 0.25 && x < BRIDGE_WORLD.x2 + 0.25;
  if (!onBridge && z > -2.55 && z < 8.95) return false;
  if (!onBridge && mx > 1290 && pointInPoly(mx, mz, BAY_POLY)) return false;
  return true;
}

export function hitsBuilding(x: number, z: number, r: number): boolean {
  if (
    x > HINGE_FRONT.x - HINGE_SIZE.w / 2 - r &&
    x < HINGE_FRONT.x + HINGE_SIZE.w / 2 + r &&
    z > HINGE_FRONT.z - HINGE_SIZE.d / 2 - r &&
    z < HINGE_FRONT.z + HINGE_SIZE.d / 2 + r
  )
    return true;
  for (const b of BUILDINGS) {
    if (x > b.x - b.w / 2 - r && x < b.x + b.w / 2 + r && z > b.z - b.d / 2 - r && z < b.z + b.d / 2 + r) return true;
  }
  return false;
}

export function canStand(x: number, z: number, r = 0.5): boolean {
  return onLand(x, z) && !hitsBuilding(x, z, r);
}

// Camera wall test for the town: buildings, the Hinge front and the Tower block the camera
// only below their roof, so a high camera can look over low roofs.
export function cameraBlocked(x: number, z: number, y: number, r = 0.35): boolean {
  if (
    y < HINGE_SIZE.h &&
    x > HINGE_FRONT.x - HINGE_SIZE.w / 2 - r && x < HINGE_FRONT.x + HINGE_SIZE.w / 2 + r &&
    z > HINGE_FRONT.z - HINGE_SIZE.d / 2 - r && z < HINGE_FRONT.z + HINGE_SIZE.d / 2 + r
  )
    return true;
  const tw = LANDMARK_POS.tower;
  if (y < 8.8 && Math.abs(x - tw.x) < 1.95 + r && Math.abs(z - tw.z) < 1.95 + r) return true;
  if (y < 14.2 && Math.abs(x - tw.x) < 1.35 + r && Math.abs(z - tw.z) < 1.35 + r) return true;
  for (const b of BUILDINGS) {
    if (y >= b.h) continue;
    if (x > b.x - b.w / 2 - r && x < b.x + b.w / 2 + r && z > b.z - b.d / 2 - r && z < b.z + b.d / 2 + r) return true;
  }
  return false;
}

export function groundHeight(x: number, z: number): number {
  if (x > BRIDGE_WORLD.x1 && x < BRIDGE_WORLD.x2 && z > BRIDGE_WORLD.z1 && z < BRIDGE_WORLD.z2) return BRIDGE_WORLD.y;
  return 0;
}
