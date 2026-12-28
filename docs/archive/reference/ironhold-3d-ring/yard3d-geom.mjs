/* Geometry for the yard slice, in metres, Y-up, centred on the crop.
   Used by both the browser viewer and the GLB exporter so the two can't drift.
   No three.js here on purpose: plain arrays that either side can wrap. */

export const WIRE_MESH = 0.14;    // metres between wires in the fence mesh

export class Bag {
  constructor() { this.pos = []; this.nrm = []; this.uv = []; this.idx = []; }

  quad(p0, p1, p2, p3, uvs) {
    // normal from the winding; callers order vertices so it points outward
    const ax = p1[0] - p0[0], ay = p1[1] - p0[1], az = p1[2] - p0[2];
    const bx = p2[0] - p0[0], by = p2[1] - p0[1], bz = p2[2] - p0[2];
    let nx = ay * bz - az * by, ny = az * bx - ax * bz, nz = ax * by - ay * bx;
    const l = Math.hypot(nx, ny, nz);
    if (l < 1e-12) { nx = 0; ny = 1; nz = 0; } else { nx /= l; ny /= l; nz /= l; }
    const base = this.pos.length / 3;
    for (const p of [p0, p1, p2, p3]) { this.pos.push(p[0], p[1], p[2]); this.nrm.push(nx, ny, nz); }
    for (const [u, v] of uvs) this.uv.push(u, v);
    this.idx.push(base, base + 1, base + 2, base, base + 2, base + 3);
  }

  box(x0, y0, z0, x1, y1, z1) {
    if (x1 - x0 <= 0 || y1 - y0 <= 0 || z1 - z0 <= 0) return;
    const z = [[0, 0], [1, 0], [1, 1], [0, 1]];
    const uv = (a) => z.map(([u, v]) => [u, v]);
    this.quad([x1, y0, z1], [x1, y0, z0], [x1, y1, z0], [x1, y1, z1], uv());
    this.quad([x0, y0, z0], [x0, y0, z1], [x0, y1, z1], [x0, y1, z0], uv());
    this.quad([x0, y1, z1], [x1, y1, z1], [x1, y1, z0], [x0, y1, z0], uv());
    this.quad([x0, y0, z0], [x1, y0, z0], [x1, y0, z1], [x0, y0, z1], uv());
    this.quad([x0, y0, z1], [x1, y0, z1], [x1, y1, z1], [x0, y1, z1], uv());
    this.quad([x1, y0, z0], [x0, y0, z0], [x0, y1, z0], [x1, y1, z0], uv());
  }

  // straight bar between two points on the floor, no bottom face: kerbs, copings
  beam(ax, az, bx, bz, w, y0, y1) {
    const dx = bx - ax, dz = bz - az;
    const L = Math.hypot(dx, dz);
    if (L < 1e-6 || y1 <= y0) return;
    const ux = dx / L, uz = dz / L;
    const nx = -uz * w / 2, nz = ux * w / 2;
    const ex = ux * w / 2, ez = uz * w / 2;   // overlap the ends so joints close
    const AX = ax - ex, AZ = az - ez, BX = bx + ex, BZ = bz + ez;
    const ap = [AX + nx, AZ + nz], am = [AX - nx, AZ - nz];
    const bp = [BX + nx, BZ + nz], bm = [BX - nx, BZ - nz];
    const uv = [[0, 1], [1, 1], [1, 0], [0, 0]];
    this.quad([ap[0], y0, ap[1]], [bp[0], y0, bp[1]], [bp[0], y1, bp[1]], [ap[0], y1, ap[1]], uv);
    this.quad([bm[0], y0, bm[1]], [am[0], y0, am[1]], [am[0], y1, am[1]], [bm[0], y1, bm[1]], uv);
    this.quad([ap[0], y1, ap[1]], [bp[0], y1, bp[1]], [bm[0], y1, bm[1]], [am[0], y1, am[1]], uv);
  }

  // upright tube, no caps: side only, as the foundry well was drawn
  tube(cx, cz, r, y0, y1, segs = 40) {
    for (let i = 0; i < segs; i++) {
      const a0 = (i / segs) * Math.PI * 2, a1 = ((i + 1) / segs) * Math.PI * 2;
      const x0 = cx + Math.cos(a0) * r, z0 = cz + Math.sin(a0) * r;
      const x1 = cx + Math.cos(a1) * r, z1 = cz + Math.sin(a1) * r;
      // winding chosen so the side faces point outward (visible in single-sided viewers)
      this.quad([x1, y0, z1], [x0, y0, z0], [x0, y1, z0], [x1, y1, z1], [[(i + 1) / segs, 1], [i / segs, 1], [i / segs, 0], [(i + 1) / segs, 0]]);
    }
  }

  torus(cx, cy, cz, R, r, segs = 44, tubes = 10) {
    const P = (u, v) => [
      cx + (R + r * Math.cos(v)) * Math.cos(u),
      cy + r * Math.sin(v),
      cz + (R + r * Math.cos(v)) * Math.sin(u),
    ];
    for (let i = 0; i < segs; i++) {
      const u0 = (i / segs) * Math.PI * 2, u1 = ((i + 1) / segs) * Math.PI * 2;
      for (let j = 0; j < tubes; j++) {
        const v0 = (j / tubes) * Math.PI * 2, v1 = ((j + 1) / tubes) * Math.PI * 2;
        this.quad(P(u0, v0), P(u1, v0), P(u1, v1), P(u0, v1), [[i / segs, j / tubes], [(i + 1) / segs, j / tubes], [(i + 1) / segs, (j + 1) / tubes], [i / segs, (j + 1) / tubes]]);
      }
    }
  }

  disc(cx, cz, r, y, segs = 36, flip = false) {
    for (let i = 0; i < segs; i++) {
      const a0 = (i / segs) * Math.PI * 2, a1 = ((i + 1) / segs) * Math.PI * 2;
      const p0 = [cx + Math.cos(a0) * r, y, cz + Math.sin(a0) * r];
      const p1 = [cx + Math.cos(a1) * r, y, cz + Math.sin(a1) * r];
      const ring = [[(Math.cos(a0) + 1) / 2, (Math.sin(a0) + 1) / 2], [(Math.cos(a1) + 1) / 2, (Math.sin(a1) + 1) / 2], [0.5, 0.5], [0.5, 0.5]];
      if (flip) this.quad(p1, p0, [cx, y, cz], [cx, y, cz], [ring[1], ring[0], ring[2], ring[3]]);
      else this.quad(p0, p1, [cx, y, cz], [cx, y, cz], ring);
    }
  }

  get vertices() { return this.pos.length / 3; }
}

export function mergeBags(bags) {
  const out = new Bag();
  for (const b of bags) {
    const base = out.pos.length / 3;
    out.pos.push(...b.pos);
    out.nrm.push(...b.nrm);
    out.uv.push(...b.uv);
    for (const i of b.idx) out.idx.push(i + base);
  }
  return out;
}

export function makeGeom(plan) {
  const P = plan.pxPerMetre;
  const MW = plan.map.width, MH = plan.map.height;
  const W = plan.metres.w, D = plan.metres.d;
  const X = (px) => px / P - W / 2;
  const Z = (py) => py / P - D / 2;

  const floors = new Bag();
  const base = new Bag();
  const walls = new Bag();
  const caps = new Bag();
  const fence = new Bag();
  const kerbs = new Bag();
  const posts = new Bag();
  const iron = new Bag();
  const melt = new Bag();

  // slab: only where the plan has floor or wall, so voids stay open
  for (const r of plan.floorRuns) {
    const x0 = X(r.x), x1 = X(r.x + r.w), z0 = Z(r.y), z1 = Z(r.y + r.h);
    const u0 = r.x / MW, u1 = (r.x + r.w) / MW;
    const v0 = r.y / MH, v1 = (r.y + r.h) / MH;
    floors.quad([x0, 0, z1], [x1, 0, z1], [x1, 0, z0], [x0, 0, z0],
      [[u0, v1], [u1, v1], [u1, v0], [u0, v0]]);
    base.box(x0, -0.28, z0, x1, -0.006, z1);   // top sits just under the print, no z-fight
  }

  // walls carry the plan's drawn mass, but never less than a real partition
  // thickness, so door openings read as depth rather than a line in space
  for (const r of plan.wallRuns) {
    let x0 = X(r.x), x1 = X(r.x + r.w), z0 = Z(r.y), z1 = Z(r.y + r.h);
    if (x1 - x0 < 0.22) { const c = (x0 + x1) / 2; x0 = c - 0.11; x1 = c + 0.11; }
    if (z1 - z0 < 0.22) { const c = (z0 + z1) / 2; z0 = c - 0.11; z1 = c + 0.11; }
    walls.box(x0, 0, z0, x1, plan.wallHeight, z1);
    caps.box(x0, plan.wallHeight, z0, x1, plan.wallHeight + 0.05, z1);   // flush coping
  }

  // the fence is welded mesh built from real wire, one quad per wire run, so
  // it reads as wire close up instead of a printed decal on a plane
  const FH = plan.fenceHeight;
  const T = 0.006;                                  // half wire thickness
  const UV = [[0, 0], [1, 0], [1, 1], [0, 1]];
  let fenceMetres = 0, fenceWires = 0;
  const placePost = (x, z) => posts.box(x - 0.0375, 0, z - 0.0375, x + 0.0375, FH + 0.16, z + 0.0375);
  for (const line of plan.fenceLines || []) {
    const n = line.length;
    if (n < 2) continue;
    let lastPost = null;
    for (let i = 0; i < n; i++) {
      const a = line[i], b = line[(i + 1) % n];
      const dx = b[0] - a[0], dz = b[1] - a[1];
      const len = Math.hypot(dx, dz);
      if (len < 0.02) continue;
      fenceMetres += len;
      const ux = dx / len, uz = dz / len;

      for (let h = 0.09; h < FH - 0.02; h += WIRE_MESH) {
        fence.quad([a[0], h - T, a[1]], [b[0], h - T, b[1]], [b[0], h + T, b[1]], [a[0], h + T, a[1]], UV);
        fenceWires++;
      }
      const nv = Math.max(1, Math.round(len / WIRE_MESH));
      for (let k = 0; k <= nv; k++) {
        const t = (k / nv) * len;
        const px = a[0] + ux * t, pz = a[1] + uz * t;
        fence.quad([px - ux * T, 0.05, pz - uz * T], [px + ux * T, 0.05, pz + uz * T],
          [px + ux * T, FH, pz + uz * T], [px - ux * T, FH, pz - uz * T], UV);
        fenceWires++;
      }

      posts.beam(a[0], a[1], b[0], b[1], 0.05, FH - 0.035, FH + 0.015);   // top rail
      kerbs.beam(a[0], a[1], b[0], b[1], 0.26, 0, 0.22);                 // concrete footing

      if (!lastPost || Math.hypot(a[0] - lastPost[0], a[1] - lastPost[1]) >= 0.45) {
        placePost(a[0], a[1]);
        lastPost = a;
      }
      for (let s = 2.65; s < len; s += 2.65) {
        const px = a[0] + ux * s, pz = a[1] + uz * s;
        if (Math.hypot(px - lastPost[0], pz - lastPost[1]) < 1.1) continue;
        placePost(px, pz);
        lastPost = [px, pz];
      }
    }
  }

  for (const f of plan.features) {
    if (f.kind !== 'well') continue;
    const R = f.r / P, x = X(f.x), z = Z(f.y);
    iron.tube(x, z, R, 0, 0.95, 40);
    iron.torus(x, 0.96, z, R * 0.99, 0.11, 44, 10);
    melt.disc(x, z, R * 0.92, 0.06, 36);
  }

  return { floors, base, walls, caps, fence, kerbs, posts, iron, melt, fenceMetres, fenceWires };
}
