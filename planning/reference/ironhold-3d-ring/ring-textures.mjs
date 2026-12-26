import fs from 'node:fs';
import path from 'node:path';
import sharp from 'sharp';

/* Procedural PNG textures for the Ring level (pass 3 + pass 4 maps).
   Every texture is 512x512, seamless, and built from deterministic hash noise
   so repeated builds give the same files. UVs are applied in world metres by
   the builder (mat.uvWorld), so one tile covers a fixed floor/wall area.
   For each base colour map this module also writes:
     <name>_n.png  tangent-space normal map from the luminance height
     <name>_r.png  metallic-roughness map (G = roughness, B = 255 so the
                   material metallicFactor still applies, R unused) */

const N = 512;
const TEX_DIR = 'assets/ring/tex';

const clampByte = (v) => Math.max(0, Math.min(255, Math.round(v)));
const clamp01 = (v) => Math.max(0, Math.min(1, v));

function hash(ix, iy, seed) {
  let h = (Math.imul(ix, 374761393) + Math.imul(iy, 668265263) + Math.imul(seed, 1442695041)) | 0;
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  h ^= h >>> 16;
  return ((h >>> 0) % 1048576) / 1048576;
}
const smooth = (t) => t * t * (3 - 2 * t);
const wrap = (i, p) => ((i % p) + p) % p;

function vnoise(x, y, seed, px, py) {
  const ix = Math.floor(x), iy = Math.floor(y);
  const fx = smooth(x - ix), fy = smooth(y - iy);
  const a = hash(wrap(ix, px), wrap(iy, py), seed);
  const b = hash(wrap(ix + 1, px), wrap(iy, py), seed);
  const c = hash(wrap(ix, px), wrap(iy + 1, py), seed);
  const d = hash(wrap(ix + 1, px), wrap(iy + 1, py), seed);
  return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
}

function fbm(u, v, freq, seed, oct = 4, anisoX = 1) {
  let amp = 1, sum = 0, norm = 0, f = freq;
  for (let o = 0; o < oct; o++) {
    const fx = f * anisoX;
    sum += amp * vnoise(u * fx, v * f, seed + o * 31, fx, f);
    norm += amp; amp *= 0.5; f *= 2;
  }
  return sum / norm;
}

const seamDist = (t, step) => {
  const h = step / 2;
  return Math.abs(((t + h) % step) - h);
};

function boltShade(l, lu, lv, panelPx, inset, radius) {
  const d = Math.min(
    Math.hypot(lu - inset, lv - inset), Math.hypot(lu - (panelPx - inset), lv - inset),
    Math.hypot(lu - inset, lv - (panelPx - inset)), Math.hypot(lu - (panelPx - inset), lv - (panelPx - inset)),
  );
  if (d < radius) return l * 0.55;
  if (d < radius + 2) return l * 0.74;
  if (d < radius + 4) return l * 1.09;
  return l;
}

const NORMAL_STRENGTH = 2.6;

async function writeTex(name, fn) {
  const data = Buffer.alloc(N * N * 3);
  for (let y = 0; y < N; y++) {
    for (let x = 0; x < N; x++) {
      const c = fn((x + 0.5) / N, (y + 0.5) / N, x, y);
      const i = (y * N + x) * 3;
      data[i] = clampByte(c[0]); data[i + 1] = clampByte(c[1]); data[i + 2] = clampByte(c[2]);
    }
  }
  const baseFile = path.join(TEX_DIR, `${name}.png`);
  await sharp(data, { raw: { width: N, height: N, channels: 3 } }).png({ compressionLevel: 9 }).toFile(baseFile);

  // luminance height, relative to the texture mean so tinted maps keep contrast
  const lum = new Float32Array(N * N);
  let sum = 0;
  for (let i = 0; i < N * N; i++) {
    const l = (0.299 * data[i * 3] + 0.587 * data[i * 3 + 1] + 0.114 * data[i * 3 + 2]) / 255;
    lum[i] = l; sum += l;
  }
  const mean = sum / (N * N) || 1;
  const rel = new Float32Array(N * N);
  for (let i = 0; i < N * N; i++) rel[i] = lum[i] / mean;

  // normal map: n = normalize(-dh/du, +dh/dv, 1); v runs down the PNG rows
  const nrm = Buffer.alloc(N * N * 3);
  const rgh = Buffer.alloc(N * N * 3);
  for (let y = 0; y < N; y++) {
    for (let x = 0; x < N; x++) {
      const i = (y * N + x) * 3;
      const l = rel[y * N + wrap(x - 1, N)], r = rel[y * N + wrap(x + 1, N)];
      const u = rel[wrap(y - 1, N) * N + x], d = rel[wrap(y + 1, N) * N + x];
      const gx = (r - l) * 0.5, gy = (d - u) * 0.5;
      let nx = -gx * NORMAL_STRENGTH, ny = gy * NORMAL_STRENGTH, nz = 1;
      const len = Math.hypot(nx, ny, nz) || 1;
      nx /= len; ny /= len; nz /= len;
      nrm[i] = clampByte((nx * 0.5 + 0.5) * 255);
      nrm[i + 1] = clampByte((ny * 0.5 + 0.5) * 255);
      nrm[i + 2] = clampByte((nz * 0.5 + 0.5) * 255);
      // rough: dark seams and grime are rougher, bright tread and plate faces smoother
      const rough = clamp01(0.68 + (1 - rel[y * N + x]) * 0.45); // 0.25..0.98 range below
      const g = clampByte(clamp01(rough < 0.25 ? 0.25 : rough > 0.98 ? 0.98 : rough) * 255);
      rgh[i] = 255; rgh[i + 1] = g; rgh[i + 2] = 255;
    }
  }
  const normalFile = path.join(TEX_DIR, `${name}_n.png`);
  const roughFile = path.join(TEX_DIR, `${name}_r.png`);
  await sharp(nrm, { raw: { width: N, height: N, channels: 3 } }).png({ compressionLevel: 9 }).toFile(normalFile);
  await sharp(rgh, { raw: { width: N, height: N, channels: 3 } }).png({ compressionLevel: 9 }).toFile(roughFile);
  return { base: baseFile, normal: normalFile, rough: roughFile };
}

export async function makeTextures() {
  fs.mkdirSync(TEX_DIR, { recursive: true });
  const maps = { base: {}, normal: {}, rough: {} };
  const tex = async (name, fn) => {
    const r = await writeTex(name, fn);
    maps.base[name] = r.base; maps.normal[name] = r.normal; maps.rough[name] = r.rough;
  };

  // deck floor: 2x2 concrete/metal plates per tile, seams, bolts, grime
  await tex('floor_deck', (u, v, x, y) => {
    const du = seamDist(u, 0.5) * N, dv = seamDist(v, 0.5) * N;
    const seam = Math.min(du, dv);
    const grunge = fbm(u, v, 3, 11, 4);
    const fine = fbm(u, v, 24, 37, 3);
    const speck = hash(x, y, 91);
    let l = 0.9 + (grunge - 0.5) * 0.2 + (fine - 0.5) * 0.14 + (speck - 0.5) * 0.04;
    l -= Math.max(0, fbm(u, v, 2, 53, 3) - 0.6) * 1.6 * 0.18;   // oil stains
    if (seam < 2.2) l *= 0.4 + 0.22 * (seam / 2.2);
    else if (seam < 4.4) l *= 0.85 + 0.15 * ((seam - 2.2) / 2.2);
    const lu = (u * 2 % 1) * 256, lv = (v * 2 % 1) * 256;
    l = boltShade(l, lu, lv, 256, 15, 3.6);
    return [l * 0.97 * 255, l * 0.99 * 255, l * 1.02 * 255];
  });

  // wall cladding: staggered panels with seams, rivet rows and wear
  await tex('wall_panel', (u, v, x, y) => {
    const band = Math.floor(v * 3);
    const lv = (v * 3) % 1;
    const dv = Math.min(lv, 1 - lv) * (N / 3);
    const shift = band % 2 ? 0.25 : 0;
    const lu = (((u - shift) * 2) % 1 + 1) % 1;
    const du = Math.min(lu, 1 - lu) * (N / 2);
    const seam = Math.min(du, dv);
    let l = 0.9 + (fbm(u, v, 3, 201, 4) - 0.5) * 0.16 + (fbm(u, v, 20, 233, 3) - 0.5) * 0.08 + (hash(x, y, 77) - 0.5) * 0.03;
    l -= Math.max(0, fbm(u, v, 5, 145, 3) - 0.62) * 1.8 * 0.2;   // grime blotches
    if (seam < 2.2) l *= 0.42 + 0.2 * (seam / 2.2);
    else if (seam < 4) l *= 0.86 + 0.14 * ((seam - 2.2) / 1.8);
    const rvU = Math.min(u * 8 % 1, 1 - (u * 8 % 1)) * (N / 8);
    const rd = Math.hypot(rvU, dv - 9);
    if (rd < 3) l *= 0.58; else if (rd < 4) l *= 0.78; else if (rd < 5.5) l *= 1.08;
    l = boltShade(l, lu * 256, lv * (N / 3), 256, 15, 3.4);
    return [l * 0.98 * 255, l * 0.99 * 255, l * 1.01 * 255];
  });

  // crate wood: four horizontal planks per tile, grain, gaps and nails
  await tex('crate_wood', (u, v, x, y) => {
    const planks = 4;
    const pv = v * planks;
    const pi = Math.floor(pv);
    const local = pv - pi;
    const gap = Math.min(local, 1 - local) * (N / planks);
    const tone = 0.82 + hash(pi, 7, 13) * 0.2;
    const grain = fbm(u + pi * 0.21, v, 3, 61 + pi * 5, 4, 8);
    let l = tone * (0.72 + grain * 0.4);
    l += (hash(x, Math.floor(y / 3), 5) - 0.5) * 0.055;          // fibres
    if (gap < 2.4) l *= 0.28 + 0.32 * (gap / 2.4);
    else if (gap < 4.2) l *= 0.84 + 0.16 * ((gap - 2.4) / 1.8);
    const nx = Math.min(Math.abs(u - 0.045), Math.abs(u - 0.955)) * N;
    const ny = Math.min(Math.abs(local - 0.28), Math.abs(local - 0.72)) * (N / planks);
    const nd = Math.hypot(nx, ny);
    if (nd < 3.4) l *= 0.42; else if (nd < 5) l *= 1.1;
    l -= Math.max(0, fbm(u, v, 2, 99, 3) - 0.6) * 0.3;           // stains
    return [170 * l, 128 * l, 80 * l];
  });

  // metal crate: painted steel plates with diamond tread and rivets
  await tex('crate_metal', (u, v, x, y) => {
    const du = seamDist(u, 0.5) * N, dv = seamDist(v, 0.5) * N;
    const seam = Math.min(du, dv);
    let l = 0.9 + (fbm(u, v, 3, 511, 4) - 0.5) * 0.16 + (fbm(u, v, 22, 541, 3) - 0.5) * 0.08;
    const tread = Math.abs(Math.sin((x + y) * (Math.PI * 2 / 32)) * Math.sin((x - y) * (Math.PI * 2 / 32)));
    l *= tread > 0.5 ? 1.07 : 0.96;
    if (seam < 2.2) l *= 0.42 + 0.2 * (seam / 2.2);
    else if (seam < 4) l *= 0.86 + 0.14 * ((seam - 2.2) / 1.8);
    const lu = (u * 2 % 1) * 256, lv = (v * 2 % 1) * 256;
    l = boltShade(l, lu, lv, 256, 15, 3.6);
    return [l * 100, l * 114, l * 128];
  });

  // hazard stripes: diagonal yellow / black bands with worn paint
  await tex('hazard_stripes', (u, v, x, y) => {
    const s = (x + y) % 128;
    const isYellow = s < 64;
    const wear = fbm(u, v, 4, 303, 4);
    const fine = fbm(u, v, 32, 5, 2);
    const l = 0.88 + (wear - 0.5) * 0.3 + (fine - 0.5) * 0.12;
    if (isYellow) {
      if (wear > 0.68) { const k = 0.8 + fine * 0.4; return [48 * k, 50 * k, 52 * k]; }   // chipped to primer
      return [226 * l, 172 * l, 38 * l];
    }
    const scuff = Math.max(0, fbm(u, v, 10, 17, 3) - 0.66) * 2.4;
    const b = 30 + scuff * 72;
    return [b * 0.95, b, b * 1.06];
  });

  // mech armor: light neutral plate so material base colour keeps the paint job
  await tex('mech_armor', (u, v, x, y) => {
    const du = seamDist(u, 0.5) * N, dv = seamDist(v, 0.5) * N;
    const seam = Math.min(du, dv);
    let l = 0.93 + (fbm(u, v, 3, 401, 4) - 0.5) * 0.14 + (fbm(u, v, 26, 433, 3) - 0.5) * 0.07 + (hash(x, y, 19) - 0.5) * 0.03;
    if (seam < 2) l *= 0.45 + 0.2 * (seam / 2);
    else if (seam < 3.6) l *= 0.88 + 0.12 * ((seam - 2) / 1.6);
    // chipped paint near seams and scattered scuffs
    if (seam < 10 && fbm(u, v, 16, 601, 2) > 0.64) l *= 0.68;
    const scr = Math.sin((x + 2 * y) * (Math.PI * 2 / 256));
    if (scr > 0.997) l *= 1.12; else if (scr < -0.997) l *= 0.88;
    const lu = (u * 2 % 1) * 256, lv = (v * 2 % 1) * 256;
    l = boltShade(l, lu, lv, 256, 16, 3.8);
    return [l * 0.97 * 255, l * 0.99 * 255, l * 1.02 * 255];
  });

  return maps;
}
