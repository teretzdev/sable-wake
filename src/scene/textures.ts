import * as THREE from 'three';
import type { Zone } from '../data/town';
import { RAID_EXITS, RAID_GATES, RAID_REACTOR } from '../data/raid';
import { makeRng } from '../data/world';

function toTexture(canvas: HTMLCanvasElement): THREE.CanvasTexture {
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  tex.anisotropy = 4;
  return tex;
}

// Facade sheet per zone style: wall material, ground-floor storefront, framed windows with glass,
// and an emissive sheet (black, with colored lit windows and shop glow).
export interface FacadeTex {
  map: THREE.CanvasTexture;
  emissiveMap: THREE.CanvasTexture;
  bump: THREE.CanvasTexture;
}

const WINDOW_DARK_A = '#3a4f63';
const WINDOW_DARK_B = '#141c27';

export function makeFacadeTextures(seed: number, cols: number, rows: number, zone: Zone, variant: number): FacadeTex {
  const W = 256;
  const H = 384;
  const cMap = document.createElement('canvas');
  cMap.width = W;
  cMap.height = H;
  const cEm = document.createElement('canvas');
  cEm.width = W;
  cEm.height = H;
  const g = cMap.getContext('2d')!;
  const e = cEm.getContext('2d')!;
  const rng = makeRng(seed);

  // Wall base (light, so the per-building instance color tints it).
  const wallBase =
    zone === 'modern'
      ? ['#e9e2d7', '#e6d9cc', '#e2e3df'][variant % 3]
      : zone === 'scifi'
        ? ['#d3dae4', '#cdd4de', '#d8dde6'][variant % 3]
        : ['#eadfc8', '#e4d8c0', '#e9e0cc'][variant % 3];
  g.fillStyle = wallBase;
  g.fillRect(0, 0, W, H);
  e.fillStyle = '#000000';
  e.fillRect(0, 0, W, H);

  // Soft stains so large walls are not flat.
  for (let i = 0; i < 120; i++) {
    const x = rng() * W;
    const y = rng() * H;
    const r = 8 + rng() * 26;
    g.fillStyle = rng() > 0.5 ? 'rgba(0,0,0,0.035)' : 'rgba(255,255,255,0.05)';
    g.beginPath();
    g.ellipse(x, y, r, r * 0.6, rng() * 3, 0, Math.PI * 2);
    g.fill();
  }

  const corniceH = 18;
  const groundH = 92;
  const top = corniceH + 8;
  const upperH = H - groundH - top - 6;

  // ---- Wall patterns ----
  if (zone === 'modern') {
    if (variant === 1) {
      g.fillStyle = 'rgba(60,40,30,0.16)';
      for (let y = 0; y < H; y += 9) g.fillRect(0, y, W, 1);
      for (let y = 0; y < H; y += 9) {
        const off = (Math.floor(y / 9) % 2) * 9;
        for (let x = off; x < W; x += 18) g.fillRect(x, y, 1, 9);
      }
    } else if (variant === 2) {
      g.fillStyle = 'rgba(0,0,0,0.14)';
      for (let x = 0; x < W; x += 64) g.fillRect(x, 0, 2, H);
      for (let y = 40; y < H; y += 72) g.fillRect(0, y, W, 2);
      g.fillStyle = 'rgba(0,0,0,0.2)';
      for (let x = 20; x < W; x += 64) {
        for (let y = 20; y < H; y += 72) {
          g.beginPath();
          g.arc(x, y, 1.5, 0, Math.PI * 2);
          g.fill();
        }
      }
    } else {
      g.fillStyle = 'rgba(0,0,0,0.05)';
      for (let i = 0; i < 26; i++) {
        const x = rng() * W;
        g.fillRect(x, rng() * 60, 1 + rng() * 2, 80 + rng() * 200);
      }
    }
  } else if (zone === 'scifi') {
    for (let x = 0; x < W; x += 32) {
      g.fillStyle = 'rgba(0,0,0,0.34)';
      g.fillRect(x, 0, 2, H);
      g.fillStyle = 'rgba(255,255,255,0.35)';
      g.fillRect(x + 2, 0, 1, H);
    }
    for (let y = 22; y < H; y += 46) {
      g.fillStyle = 'rgba(0,0,0,0.3)';
      g.fillRect(0, y, W, 2);
      g.fillStyle = 'rgba(255,255,255,0.28)';
      g.fillRect(0, y + 2, W, 1);
    }
    g.fillStyle = 'rgba(20,30,45,0.5)';
    for (let x = 8; x < W; x += 32) {
      for (let y = 8; y < H; y += 46) {
        g.beginPath();
        g.arc(x, y, 1.3, 0, Math.PI * 2);
        g.arc(x + 18, y + 24, 1.3, 0, Math.PI * 2);
        g.fill();
      }
    }
    for (let i = 0; i < 3; i++) {
      const vx = 20 + Math.floor(rng() * 6) * 32 + 5;
      const vy = 70 + Math.floor(rng() * 5) * 46;
      g.fillStyle = 'rgba(0,0,0,0.32)';
      for (let k = 0; k < 5; k++) g.fillRect(vx, vy + k * 3, 20, 1.5);
    }
  } else {
    if (variant === 1) {
      g.fillStyle = 'rgba(60,45,30,0.22)';
      for (let y = 0; y < H; y += 21) {
        g.fillRect(0, y, W, 1.5);
        const off = (Math.floor(y / 21) % 2) * 24;
        for (let x = off; x < W; x += 48) g.fillRect(x, y, 1.5, 21);
      }
      g.fillStyle = 'rgba(255,255,255,0.14)';
      for (let y = 0; y < H; y += 21) g.fillRect(0, y + 2, W, 1);
    } else if (variant === 2) {
      g.fillStyle = 'rgba(90,70,40,0.08)';
      for (let x = 0; x < W; x += 5) g.fillRect(x, 0, 1.5, H);
    }
    // Timber frame: posts, floor beams, diagonal braces.
    const timber = '#6b5138';
    g.fillStyle = timber;
    g.globalAlpha = 0.86;
    for (const x of [5, W - 15, W / 2 - 5]) g.fillRect(x, corniceH, 10, H - corniceH);
    for (let r = 0; r <= rows; r++) {
      const y = top + (r * upperH) / rows - 5;
      g.fillRect(0, y, W, 8);
    }
    g.strokeStyle = timber;
    g.lineWidth = 7;
    for (let r = 0; r < rows; r++) {
      const y0 = top + (r * upperH) / rows + 2;
      const y1 = top + ((r + 1) * upperH) / rows - 4;
      const midL = 18 + (W / 2 - 28) * 0.55;
      const midR = W - 18 - (W / 2 - 28) * 0.55;
      g.beginPath();
      if ((r + variant) % 2 === 0) {
        g.moveTo(18, y1);
        g.lineTo(midL, y0 + 2);
        g.moveTo(W - 18, y1);
        g.lineTo(midR, y0 + 2);
      } else {
        g.moveTo(18, y0 + 2);
        g.lineTo(midL, y1);
        g.moveTo(W - 18, y0 + 2);
        g.lineTo(midR, y1);
      }
      g.stroke();
    }
    g.globalAlpha = 1;
  }

  // ---- Cornice ----
  g.fillStyle = zone === 'scifi' ? 'rgba(255,255,255,0.3)' : 'rgba(255,255,255,0.5)';
  g.fillRect(0, 3, W, 5);
  g.fillStyle = 'rgba(0,0,0,0.32)';
  g.fillRect(0, corniceH - 5, W, 5);

  // ---- Ground floor ----
  g.fillStyle = zone === 'scifi' ? '#2c3644' : zone === 'fantasy' ? '#8b7c64' : '#9c968c';
  g.fillRect(0, H - groundH, W, groundH);
  g.fillStyle = 'rgba(0,0,0,0.28)';
  g.fillRect(0, H - groundH - 5, W, 5);
  if (zone === 'fantasy') {
    g.fillStyle = 'rgba(40,30,20,0.25)';
    for (let y = H - groundH + 8; y < H; y += 22) {
      g.fillRect(0, y, W, 1.5);
      const off = (Math.floor((y - (H - groundH)) / 22) % 2) * 30;
      for (let x = off; x < W; x += 60) g.fillRect(x, y, 1.5, 22);
    }
  }

  if (zone === 'modern') {
    const y0 = H - groundH + 20;
    const y1 = H - 14;
    g.fillStyle = 'rgba(0,0,0,0.22)';
    g.fillRect(0, H - 12, W, 12);
    const bays: Array<[number, number, 'window' | 'door']> = [
      [16, 68, 'window'],
      [94, 46, 'door'],
      [150, 90, 'window'],
    ];
    for (const [bx, bw, kind] of bays) {
      g.fillStyle = '#2e3237';
      g.fillRect(bx - 4, y0 - 4, bw + 8, y1 - y0 + 8);
      const grad = g.createLinearGradient(bx, y0, bx + bw * 0.3, y1);
      grad.addColorStop(0, kind === 'door' ? '#3a2c20' : '#3c5266');
      grad.addColorStop(1, kind === 'door' ? '#20170f' : '#111a24');
      g.fillStyle = grad;
      g.fillRect(bx, y0, bw, y1 - y0);
      if (kind === 'window') {
        g.fillStyle = '#2e3237';
        g.fillRect(bx + bw / 2 - 1.5, y0, 3, y1 - y0);
        e.fillStyle = 'rgba(255,205,140,0.78)';
        e.fillRect(bx + 2, y0 + 2, bw / 2 - 5, y1 - y0 - 4);
        e.fillRect(bx + bw / 2 + 3, y0 + 2, bw / 2 - 5, y1 - y0 - 4);
        e.fillStyle = 'rgba(0,0,0,0.55)';
        e.fillRect(bx + bw / 2 - 1.5, y0, 3, y1 - y0);
        e.fillStyle = 'rgba(0,0,0,0.45)';
        e.fillRect(bx + 6, y0 + (y1 - y0) * 0.6, bw / 2 - 14, 2);
        e.fillRect(bx + bw / 2 + 8, y0 + (y1 - y0) * 0.45, bw / 2 - 16, 2);
      } else {
        e.fillStyle = 'rgba(255,205,140,0.7)';
        e.fillRect(bx + 6, y0 + 4, bw - 12, 10);
        g.fillStyle = '#b9a888';
        g.fillRect(bx + bw - 12, y0 + (y1 - y0) * 0.5, 4, 4);
      }
    }
    // Awning band and shop sign
    g.fillStyle = 'rgba(0,0,0,0.22)';
    g.fillRect(0, y0 - 16, W, 9);
    g.fillStyle = 'rgba(255,255,255,0.16)';
    for (let x = 0; x < W; x += 20) g.fillRect(x, y0 - 16, 10, 9);
    g.fillStyle = '#262a2f';
    g.fillRect(24, H - groundH + 3, 110, 11);
    g.fillStyle = 'rgba(255,225,180,0.8)';
    e.fillStyle = 'rgba(255,225,180,0.55)';
    for (let k = 0; k < 4; k++) {
      g.fillRect(32 + k * 22, H - groundH + 7, 14, 3);
      e.fillRect(32 + k * 22, H - groundH + 7, 14, 3);
    }
  } else if (zone === 'scifi') {
    const y0 = H - groundH + 16;
    const y1 = H - 12;
    g.fillStyle = 'rgba(0,0,0,0.35)';
    for (const bx of [14, 150]) g.fillRect(bx, y0 - 4, 92, y1 - y0 + 4);
    g.fillStyle = '#4b5666';
    for (let k = 0; k < 4; k++) g.fillRect(24 + k * 22, y0 + 6, 10, 4);
    g.fillStyle = '#39434f';
    g.fillRect(108, y0 - 2, 36, y1 - y0 + 2);
    g.fillStyle = 'rgba(0,0,0,0.45)';
    for (let yy = y0 + 2; yy < y1; yy += 5) g.fillRect(108, yy, 36, 2);
    for (const bx of [22, 160]) {
      g.fillStyle = '#101820';
      g.fillRect(bx - 2, y0 + 12, 38, 9);
      e.fillStyle = 'rgba(120,225,255,0.9)';
      e.fillRect(bx, y0 + 14, 34, 5);
    }
    const neonA = variant === 1 ? 'rgba(255,105,200,0.95)' : 'rgba(95,230,255,0.95)';
    const neonB = variant === 2 ? 'rgba(255,180,90,0.9)' : 'rgba(95,230,255,0.9)';
    g.fillStyle = '#0f1620';
    g.fillRect(14, H - groundH + 2, 100, 9);
    g.fillRect(148, H - groundH + 2, 88, 9);
    e.fillStyle = neonA;
    e.fillRect(16, H - groundH + 4, 96, 5);
    e.fillStyle = neonB;
    e.fillRect(150, H - groundH + 4, 84, 5);
    e.fillStyle = 'rgba(255,170,90,0.55)';
    e.fillRect(122, y0 + 12, 6, y1 - y0 - 16);
  } else {
    const y0 = H - groundH + 14;
    const y1 = H - 8;
    const dx = W / 2 - 24;
    g.fillStyle = '#4a3420';
    g.beginPath();
    g.moveTo(dx, y1);
    g.lineTo(dx, y0 + 24);
    g.arc(dx + 24, y0 + 24, 24, Math.PI, 0);
    g.lineTo(dx + 48, y1);
    g.closePath();
    g.fill();
    g.strokeStyle = '#2f1f12';
    g.lineWidth = 2;
    for (const px of [dx + 12, dx + 24, dx + 36]) {
      g.beginPath();
      g.moveTo(px, y0 + 10);
      g.lineTo(px, y1);
      g.stroke();
    }
    g.fillStyle = '#c9a35a';
    g.beginPath();
    g.arc(dx + 40, y0 + 52, 2.5, 0, Math.PI * 2);
    g.fill();
    for (const bx of [22, 172]) {
      g.fillStyle = '#4a3420';
      g.fillRect(bx - 3, y0 + 10, 62, 52);
      const grad = g.createLinearGradient(bx, y0 + 12, bx, y0 + 60);
      grad.addColorStop(0, '#3a2c1d');
      grad.addColorStop(1, '#1c140c');
      g.fillStyle = grad;
      g.fillRect(bx, y0 + 13, 56, 46);
      g.strokeStyle = '#4a3420';
      g.lineWidth = 2;
      for (const lx of [bx + 18, bx + 37]) {
        g.beginPath();
        g.moveTo(lx, y0 + 13);
        g.lineTo(lx, y0 + 59);
        g.stroke();
      }
      g.beginPath();
      g.moveTo(bx, y0 + 36);
      g.lineTo(bx + 56, y0 + 36);
      g.stroke();
      e.fillStyle = 'rgba(255,190,110,0.82)';
      e.fillRect(bx + 2, y0 + 15, 16, 44);
      e.fillRect(bx + 20, y0 + 15, 15, 44);
      e.fillRect(bx + 39, y0 + 15, 15, 44);
      e.fillStyle = 'rgba(0,0,0,0.5)';
      for (const lx of [bx + 18, bx + 37]) e.fillRect(lx, y0 + 13, 2, 46);
      e.fillRect(bx, y0 + 36, 56, 2);
    }
    g.fillStyle = '#3d2a18';
    g.fillRect(104, H - groundH + 6, 48, 4);
    g.fillRect(120, H - groundH + 10, 16, 14);
    e.fillStyle = 'rgba(255,200,120,0.5)';
    e.fillRect(124, H - groundH + 13, 8, 8);
  }

  // ---- Upper windows ----
  const frameCol = zone === 'modern' ? '#d9d2c4' : zone === 'scifi' ? '#aeb9c6' : '#5d4630';
  const sillCol = zone === 'modern' ? '#f2ede2' : zone === 'scifi' ? '#c9d2dc' : '#7a6244';
  const cw = W / cols;
  const ch = upperH / rows;
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      const px = c * cw + cw * 0.22;
      const py = top + r * ch + ch * 0.22;
      const pw = cw * 0.56;
      const ph = ch * 0.52;
      if (zone === 'fantasy' && variant !== 1 && rng() < 0.45) {
        g.fillStyle = '#6d4a2e';
        g.fillRect(px - 9, py - 1, 8, ph + 2);
        g.fillRect(px + pw + 1, py - 1, 8, ph + 2);
        g.fillStyle = 'rgba(0,0,0,0.35)';
        for (let s = py + 4; s < py + ph; s += 5) {
          g.fillRect(px - 8, s, 6, 1);
          g.fillRect(px + pw + 2, s, 6, 1);
        }
      }
      g.fillStyle = sillCol;
      g.fillRect(px - 3, py - 5, pw + 6, 4);
      g.fillStyle = 'rgba(0,0,0,0.4)';
      g.fillRect(px - 2, py + ph, pw + 4, 3);
      g.fillStyle = frameCol;
      g.fillRect(px - 2, py - 2, pw + 4, ph + 4);
      const grad = g.createLinearGradient(px, py, px + pw * 0.35, py + ph);
      grad.addColorStop(0, WINDOW_DARK_A);
      grad.addColorStop(1, WINDOW_DARK_B);
      g.fillStyle = grad;
      g.fillRect(px, py, pw, ph);
      g.fillStyle = 'rgba(190,220,240,0.14)';
      g.beginPath();
      g.moveTo(px, py + ph * 0.6);
      g.lineTo(px + pw * 0.55, py);
      g.lineTo(px + pw * 0.82, py);
      g.lineTo(px + pw * 0.2, py + ph);
      g.lineTo(px, py + ph);
      g.closePath();
      g.fill();
      g.fillStyle = frameCol;
      g.fillRect(px + pw / 2 - 1, py, 2, ph);
      if (ph > 30) g.fillRect(px, py + ph * 0.48, pw, 2);

      const litChance = zone === 'scifi' ? 0.5 : 0.4;
      if (rng() < litChance) {
        const bright = 0.55 + rng() * 0.45;
        let col: string;
        if (zone === 'modern') col = `rgba(255, ${Math.round(205 + rng() * 20)}, ${Math.round(130 + rng() * 25)}, ${bright})`;
        else if (zone === 'fantasy') col = `rgba(255, ${Math.round(175 + rng() * 25)}, ${Math.round(95 + rng() * 20)}, ${bright})`;
        else {
          const n = rng();
          col =
            n < 0.62
              ? `rgba(115, 225, 255, ${bright})`
              : n < 0.82
                ? `rgba(255, 125, 210, ${bright})`
                : `rgba(255, 200, 120, ${bright})`;
        }
        e.fillStyle = col;
        e.fillRect(px + 1, py + 1, pw - 2, ph - 2);
        const styleRoll = rng();
        if (styleRoll < 0.4) {
          e.fillStyle = 'rgba(0,0,0,0.32)';
          for (let yy = py + 3; yy < py + ph * 0.55; yy += 3) e.fillRect(px + 1, yy, pw - 2, 1.5);
        } else if (styleRoll < 0.65) {
          e.fillStyle = 'rgba(0,0,0,0.45)';
          e.fillRect(px + 1, py + 1, pw * 0.24, ph - 2);
          e.fillRect(px + pw - 1 - pw * 0.24, py + 1, pw * 0.24, ph - 2);
        }
        e.fillStyle = '#000000';
        e.fillRect(px + pw / 2 - 1, py, 2, ph);
        if (ph > 30) e.fillRect(px, py + ph * 0.48, pw, 2);
      }
    }
  }
  // Bump sheet from the wall sheet: dark glass and gaps sink in, trim and frames stand out.
  const cBump = document.createElement('canvas');
  cBump.width = W;
  cBump.height = H;
  const bg2 = cBump.getContext('2d')!;
  const srcImg = g.getImageData(0, 0, W, H);
  const emImg = e.getImageData(0, 0, W, H);
  const bumpImg = bg2.createImageData(W, H);
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < W; x++) {
      const o = (y * W + x) * 4;
      const lum = (srcImg.data[o] * 0.3 + srcImg.data[o + 1] * 0.59 + srcImg.data[o + 2] * 0.11) / 255;
      let h = 46 + Math.pow(lum, 0.85) * 180 + (hash2(x * 0.93, y * 1.31) - 0.5) * 16;
      // Glass panes read recessed: the lit sheet marks the windows and shop panes.
      if (emImg.data[o] + emImg.data[o + 1] + emImg.data[o + 2] > 60) h -= 26;
      const hc = Math.max(0, Math.min(255, Math.round(h)));
      bumpImg.data[o] = bumpImg.data[o + 1] = bumpImg.data[o + 2] = hc;
      bumpImg.data[o + 3] = 255;
    }
  }
  bg2.putImageData(bumpImg, 0, 0);
  const bumpTex = new THREE.CanvasTexture(cBump);
  bumpTex.wrapS = THREE.RepeatWrapping;
  bumpTex.wrapT = THREE.RepeatWrapping;
  bumpTex.anisotropy = 8;
  return { map: toTexture(cMap), emissiveMap: toTexture(cEm), bump: bumpTex };
}

// Tileable roof sheet per zone, pale so the per-building roof colour tints it.
export function makeRoofTexture(zone: Zone): THREE.CanvasTexture {
  const size = 256;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  const rng = makeRng(6401 + zone.length * 31);
  if (zone === 'modern') {
    g.fillStyle = '#c9c9c6';
    g.fillRect(0, 0, size, size);
    for (let i = 0; i < 1600; i++) {
      const v = 140 + Math.floor(rng() * 90);
      g.fillStyle = `rgba(${v},${v},${v},0.22)`;
      g.fillRect(rng() * size, rng() * size, 1 + rng() * 2, 1 + rng() * 2);
    }
    g.fillStyle = 'rgba(0,0,0,0.28)';
    for (let p = 0; p < size; p += 64) {
      g.fillRect(p, 0, 2, size);
      g.fillRect(0, p, size, 2);
    }
    g.fillStyle = 'rgba(255,255,255,0.22)';
    for (let p = 0; p < size; p += 64) {
      g.fillRect(p + 2, 0, 1, size);
      g.fillRect(0, p + 2, size, 1);
    }
  } else if (zone === 'scifi') {
    g.fillStyle = '#c4ccd6';
    g.fillRect(0, 0, size, size);
    for (let p = 0; p < size; p += 64) {
      g.fillStyle = 'rgba(0,0,0,0.4)';
      g.fillRect(p, 0, 2, size);
      g.fillRect(0, p, size, 2);
      g.fillStyle = 'rgba(255,255,255,0.3)';
      g.fillRect(p + 2, 0, 1, size);
      g.fillRect(0, p + 2, size, 1);
    }
    for (let x = 12; x < size; x += 32) {
      for (let y = 12; y < size; y += 32) {
        g.fillStyle = 'rgba(30,42,60,0.4)';
        g.beginPath();
        g.arc(x, y, 1.6, 0, Math.PI * 2);
        g.fill();
      }
    }
    g.fillStyle = 'rgba(150,230,255,0.5)';
    for (let p = 0; p < size; p += 128) g.fillRect(p + 10, 30, 44, 3);
    g.fillStyle = 'rgba(0,0,0,0.12)';
    for (let i = 0; i < 26; i++) g.fillRect(rng() * size, rng() * size, 18 + rng() * 30, 2);
  } else {
    g.fillStyle = '#c8b89c';
    g.fillRect(0, 0, size, size);
    const rows = 8;
    const rh = size / rows;
    const tw = 32;
    for (let r = 0; r < rows; r++) {
      const y = r * rh;
      g.fillStyle = 'rgba(40,25,12,0.34)';
      g.fillRect(0, y, size, 2.5);
      g.fillStyle = 'rgba(255,245,220,0.2)';
      g.fillRect(0, y + 2.5, size, 1.5);
      const off = (r % 2) * (tw / 2);
      for (let x = off; x < size + tw; x += tw) {
        g.fillStyle = 'rgba(50,32,16,0.26)';
        g.fillRect(x, y, 1.6, rh);
        // Overlapping tile shade.
        const gr = g.createLinearGradient(0, y, 0, y + rh);
        gr.addColorStop(0, 'rgba(0,0,0,0.02)');
        gr.addColorStop(1, 'rgba(0,0,0,0.16)');
        g.fillStyle = gr;
        g.fillRect(x + 1.6, y + 2.5, tw - 1.6, rh - 2.5);
      }
    }
    for (let i = 0; i < 120; i++) {
      g.fillStyle = rng() > 0.5 ? 'rgba(30,60,24,0.15)' : 'rgba(255,230,190,0.12)';
      g.beginPath();
      g.arc(rng() * size, rng() * size, 2 + rng() * 5, 0, Math.PI * 2);
      g.fill();
    }
  }
  const tex = toTexture(canvas);
  tex.anisotropy = 8;
  return tex;
}

// Abstract shop sign board, drawn in code. No real words.
export function makeShopSignTexture(seed: number, zone: Zone, colorA: string, colorB: string): THREE.CanvasTexture {
  const w = 256;
  const h = 64;
  const canvas = document.createElement('canvas');
  canvas.width = w;
  canvas.height = h;
  const g = canvas.getContext('2d')!;
  const rng = makeRng(seed);
  if (zone === 'modern') {
    g.fillStyle = '#1f2a33';
    g.fillRect(0, 0, w, h);
    g.strokeStyle = '#d9c8a4';
    g.lineWidth = 4;
    g.strokeRect(4, 4, w - 8, h - 8);
    g.fillStyle = colorA;
    g.fillRect(18, 20, 10 + rng() * 12, 24);
    for (let i = 0; i < 5; i++) {
      g.fillStyle = i % 2 === 0 ? '#f0e4c8' : colorB;
      g.fillRect(46 + i * 34, 22 + (i % 2) * 4, 24, 8);
      g.fillRect(48 + i * 34, 36, 16, 5);
    }
  } else if (zone === 'scifi') {
    g.fillStyle = '#050a16';
    g.fillRect(0, 0, w, h);
    g.strokeStyle = colorA;
    g.lineWidth = 3;
    g.strokeRect(3, 3, w - 6, h - 6);
    for (let i = 0; i < 7; i++) {
      g.fillStyle = i % 3 === 0 ? colorB : colorA;
      const bw = 14 + rng() * 20;
      g.fillRect(16 + i * 32, 14 + (i % 2) * 8, bw, 8 + (i % 3) * 6);
    }
    g.fillStyle = colorB;
    g.fillRect(18, 46, w - 36, 4);
  } else {
    g.fillStyle = '#3a2716';
    g.fillRect(0, 0, w, h);
    g.strokeStyle = '#c9a35a';
    g.lineWidth = 4;
    g.strokeRect(4, 4, w - 8, h - 8);
    for (let i = 0; i < 4; i++) {
      const x = 22 + i * 56;
      g.fillStyle = i % 2 === 0 ? colorA : colorB;
      g.fillRect(x, 18, 12, 12);
      g.fillRect(x, 36, 34, 6);
      g.fillRect(x + 2, 46, 22, 4);
    }
  }
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.anisotropy = 8;
  return tex;
}

// Striped canvas awning sheet.
export function makeAwningTexture(colorA: string, colorB: string): THREE.CanvasTexture {
  const w = 128;
  const h = 64;
  const canvas = document.createElement('canvas');
  canvas.width = w;
  canvas.height = h;
  const g = canvas.getContext('2d')!;
  for (let i = 0; i < 8; i++) {
    g.fillStyle = i % 2 === 0 ? colorA : colorB;
    g.fillRect(i * 16, 0, 16, h);
  }
  const gr = g.createLinearGradient(0, 0, 0, h);
  gr.addColorStop(0, 'rgba(255,255,255,0.2)');
  gr.addColorStop(0.6, 'rgba(0,0,0,0)');
  gr.addColorStop(1, 'rgba(0,0,0,0.34)');
  g.fillStyle = gr;
  g.fillRect(0, 0, w, h);
  g.fillStyle = 'rgba(0,0,0,0.35)';
  g.fillRect(0, h - 5, w, 5);
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.anisotropy = 8;
  return tex;
}

// Abstract neon sign sheet: bright bars and blocks on black. No real text.
export function makeSignTexture(seed: number, colorA: string, colorB: string): THREE.CanvasTexture {
  const w = 64;
  const h = 128;
  const canvas = document.createElement('canvas');
  canvas.width = w;
  canvas.height = h;
  const g = canvas.getContext('2d')!;
  const rng = makeRng(seed);
  g.fillStyle = '#05030c';
  g.fillRect(0, 0, w, h);
  g.strokeStyle = colorA;
  g.lineWidth = 3;
  g.strokeRect(4, 4, w - 8, h - 8);
  let y = 12;
  while (y < h - 16) {
    const bh = 5 + Math.floor(rng() * 8);
    g.fillStyle = rng() > 0.45 ? colorA : colorB;
    const bw = 10 + rng() * (w - 30);
    const bx = 9 + rng() * Math.max(0, w - 18 - bw);
    g.fillRect(bx, y, bw, bh);
    y += bh + 5 + Math.floor(rng() * 5);
  }
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.anisotropy = 4;
  return tex;
}

// Soft contact shadow blob used under buildings to ground them.
export function makeContactShadowTexture(): THREE.CanvasTexture {
  const size = 128;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  const grad = g.createRadialGradient(size / 2, size / 2, 8, size / 2, size / 2, size / 2);
  grad.addColorStop(0, 'rgba(255,255,255,1)');
  grad.addColorStop(0.55, 'rgba(255,255,255,0.78)');
  grad.addColorStop(0.82, 'rgba(255,255,255,0.32)');
  grad.addColorStop(1, 'rgba(255,255,255,0)');
  g.fillStyle = grad;
  g.fillRect(0, 0, size, size);
  const tex = new THREE.CanvasTexture(canvas);
  tex.wrapS = THREE.ClampToEdgeWrapping;
  tex.wrapT = THREE.ClampToEdgeWrapping;
  return tex;
}

// Small leaf or petal silhouette for drifting points.
export function makeLeafTexture(): THREE.CanvasTexture {
  const size = 64;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  g.translate(size / 2, size / 2);
  g.rotate(-0.55);
  g.fillStyle = '#ffffff';
  g.beginPath();
  g.moveTo(0, -24);
  g.bezierCurveTo(16, -14, 16, 10, 0, 24);
  g.bezierCurveTo(-16, 10, -16, -14, 0, -24);
  g.fill();
  g.strokeStyle = 'rgba(0,0,0,0.28)';
  g.lineWidth = 2;
  g.beginPath();
  g.moveTo(0, -20);
  g.lineTo(0, 22);
  g.stroke();
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

// Soft round sprite for lamps, light pools, and stars.
export function makeGlowTexture(inner: string, outer: string): THREE.CanvasTexture {
  const size = 64;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  const grad = g.createRadialGradient(size / 2, size / 2, 0, size / 2, size / 2, size / 2);
  grad.addColorStop(0, inner);
  grad.addColorStop(0.35, outer);
  grad.addColorStop(1, 'rgba(0,0,0,0)');
  g.fillStyle = grad;
  g.fillRect(0, 0, size, size);
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

function hash2(ix: number, iy: number): number {
  const s = Math.sin(ix * 127.1 + iy * 311.7) * 43758.5453123;
  return s - Math.floor(s);
}

function smoothstepJs(a: number, b: number, x: number): number {
  const t = Math.max(0, Math.min(1, (x - a) / (b - a)));
  return t * t * (3 - 2 * t);
}

// Value noise that repeats every `period` cells, so textures tile without seams.
function tileNoise(x: number, y: number, period: number): number {
  const ix = Math.floor(x);
  const iy = Math.floor(y);
  const fx = x - ix;
  const fy = y - iy;
  const sx = fx * fx * (3 - 2 * fx);
  const sy = fy * fy * (3 - 2 * fy);
  const w = (i: number, j: number): number =>
    hash2(((i % period) + period) % period, ((j % period) + period) % period);
  const a = w(ix, iy);
  const b = w(ix + 1, iy);
  const c = w(ix, iy + 1);
  const d = w(ix + 1, iy + 1);
  return a + (b - a) * sx + (c - a) * sy + (a - b - c + d) * sx * sy;
}

function fbmTile(u: number, v: number, freq: number, octaves = 4): number {
  let amp = 0.5;
  let sum = 0;
  let norm = 0;
  let f = freq;
  for (let o = 0; o < octaves; o++) {
    sum += amp * tileNoise(u * f, v * f, f);
    norm += amp;
    amp *= 0.5;
    f *= 2;
  }
  return sum / norm;
}

// Tileable ground sheet: concrete pavers (Modern), metal deck plates (Sci-fi), moss and earth (Fantasy).
export function makeGroundTexture(zone: Zone): THREE.CanvasTexture {
  const size = 256;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  const img = g.createImageData(size, size);
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const u = x / size;
      const v = y / size;
      let r = 0;
      let gr = 0;
      let b = 0;
      if (zone === 'modern') {
        const big = fbmTile(u, v, 4, 4);
        const fine = fbmTile(u, v, 24, 2);
        const grain = hash2(x * 1.7, y * 2.3);
        const gu = (u * 8) % 1;
        const gv = (v * 8) % 1;
        const joint = gu < 0.05 || gv < 0.05 ? 0.86 : 1;
        const stain = Math.max(0, fbmTile(u + 0.37, v + 0.11, 3, 3) - 0.55) * 0.5;
        const t = (0.8 + 0.2 * (big - 0.5) + 0.12 * (fine - 0.5) + 0.07 * (grain - 0.5) - stain * 0.35) * joint;
        r = 134 * t * 1.04;
        gr = 136 * t;
        b = 132 * t * 0.98;
      } else if (zone === 'scifi') {
        const big = fbmTile(u, v, 3, 3);
        const fine = fbmTile(u, v, 20, 2);
        const pu = (u * 4) % 1;
        const pv = (v * 4) % 1;
        const seam = pu < 0.04 || pv < 0.04 ? 1 : 0;
        const edge = (pu > 0.04 && pu < 0.085) || (pv > 0.04 && pv < 0.085) ? 1 : 0;
        let t = 0.78 + 0.3 * big + 0.14 * fine;
        if (seam) t *= 0.5;
        if (edge) t *= 1.22;
        const led = Math.abs(pv - 0.5) < 0.013 && pu > 0.14 && pu < 0.86 ? 1 : 0;
        r = 44 * t + led * 24;
        gr = 82 * t + led * 78;
        b = 124 * t + led * 108;
      } else {
        const big = fbmTile(u, v, 3, 4);
        const med = fbmTile(u, v, 9, 3);
        const fine = fbmTile(u, v, 32, 2);
        const grassK = smoothstepJs(0.42, 0.6, big);
        const tg = 0.8 + 0.45 * med + 0.3 * (fine - 0.5);
        const te = 0.82 + 0.35 * med + 0.18 * (fine - 0.5);
        const rr = 56 * tg * grassK + 108 * te * (1 - grassK);
        const rg = 86 * tg * grassK + 90 * te * (1 - grassK);
        const rb = 38 * tg * grassK + 58 * te * (1 - grassK);
        r = rr;
        gr = rg;
        b = rb;
      }
      const o = (y * size + x) * 4;
      img.data[o] = Math.max(0, Math.min(255, Math.round(r)));
      img.data[o + 1] = Math.max(0, Math.min(255, Math.round(gr)));
      img.data[o + 2] = Math.max(0, Math.min(255, Math.round(b)));
      img.data[o + 3] = 255;
    }
  }
  g.putImageData(img, 0, 0);
  return toTexture(canvas);
}

// Tileable road sheet: asphalt (Modern), tech deck (Sci-fi), cobbles (Fantasy).
export function makeRoadTexture(zone: Zone): THREE.CanvasTexture {
  const size = 256;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  const img = g.createImageData(size, size);
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const u = x / size;
      const v = y / size;
      let r = 0;
      let gr = 0;
      let b = 0;
      if (zone === 'modern') {
        const big = fbmTile(u, v, 4, 3);
        const fine = fbmTile(u, v, 28, 2);
        const grain = hash2(x * 2.1, y * 1.3);
        let t = 0.84 + 0.22 * (big - 0.5) + 0.16 * (fine - 0.5) + 0.1 * (grain - 0.5);
        if (grain > 0.985) t *= 1.25;
        r = 70 * t;
        gr = 74 * t;
        b = 81 * t;
      } else if (zone === 'scifi') {
        const big = fbmTile(u, v, 3, 3);
        const fine = fbmTile(u, v, 22, 2);
        const gu = (u * 4) % 1;
        const gv = (v * 4) % 1;
        const seam = gu < 0.035 || gv < 0.035 ? 1 : 0;
        let t = 0.82 + 0.26 * big + 0.12 * fine;
        if (seam) t *= 0.55;
        r = 36 * t;
        gr = 72 * t;
        b = 110 * t;
      } else {
        const cells = 8;
        const row = Math.floor(v * cells);
        const off = row % 2 === 0 ? 0 : 0.5;
        const cu = u * cells + off;
        const col = ((Math.floor(cu) % cells) + cells) % cells;
        const fx = cu - Math.floor(cu) - 0.5;
        const fy = v * cells - row - 0.5;
        const d = Math.sqrt(fx * fx + fy * fy);
        const tone = 0.86 + 0.24 * hash2(col + 3, row + 7);
        const grit = 0.92 + 0.16 * hash2(x * 1.9, y * 2.7);
        if (d < 0.44) {
          r = 112 * tone * grit;
          gr = 94 * tone * grit;
          b = 64 * tone * grit;
        } else {
          r = 74 * grit;
          gr = 60 * grit;
          b = 42 * grit;
        }
      }
      const o = (y * size + x) * 4;
      img.data[o] = Math.max(0, Math.min(255, Math.round(r)));
      img.data[o + 1] = Math.max(0, Math.min(255, Math.round(gr)));
      img.data[o + 2] = Math.max(0, Math.min(255, Math.round(b)));
      img.data[o + 3] = 255;
    }
  }
  g.putImageData(img, 0, 0);
  return toTexture(canvas);
}

// Bump sheet for the town ground, matching the joints and seams of makeGroundTexture.
export function makeGroundBumpTexture(zone: Zone): THREE.CanvasTexture {
  const size = 256;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  const img = g.createImageData(size, size);
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const u = x / size;
      const v = y / size;
      let h = 128;
      const grain = hash2(x * 1.7, y * 2.3);
      if (zone === 'modern') {
        const big = fbmTile(u, v, 4, 3);
        const fine = fbmTile(u, v, 24, 2);
        const gu = (u * 8) % 1;
        const gv = (v * 8) % 1;
        const joint = gu < 0.05 || gv < 0.05;
        h = joint ? 38 : 118 + 58 * (big - 0.5) + 42 * (fine - 0.5) + 26 * (grain - 0.5) + (gu < 0.12 || gv < 0.12 ? 20 : 0);
      } else if (zone === 'scifi') {
        const big = fbmTile(u, v, 3, 3);
        const fine = fbmTile(u, v, 20, 2);
        const pu = (u * 4) % 1;
        const pv = (v * 4) % 1;
        const seam = pu < 0.045 || pv < 0.045;
        const edge = (pu > 0.045 && pu < 0.09) || (pv > 0.045 && pv < 0.09);
        const led = Math.abs(pv - 0.5) < 0.018 && pu > 0.14 && pu < 0.86;
        h = 120 + 50 * (big - 0.5) + 30 * (fine - 0.5) + 20 * (grain - 0.5);
        if (seam) h = 28;
        else if (edge) h += 52;
        if (led) h += 66;
      } else {
        const big = fbmTile(u, v, 3, 4);
        const med = fbmTile(u, v, 9, 3);
        const fine = fbmTile(u, v, 32, 2);
        const grassK = smoothstepJs(0.42, 0.6, big);
        h = 122 + 44 * (med - 0.5) + 34 * (fine - 0.5) + 22 * (grain - 0.5) + (grassK > 0.5 ? 18 : -10);
      }
      const hc = Math.max(0, Math.min(255, Math.round(h)));
      const o = (y * size + x) * 4;
      img.data[o] = img.data[o + 1] = img.data[o + 2] = hc;
      img.data[o + 3] = 255;
    }
  }
  g.putImageData(img, 0, 0);
  const tex = new THREE.CanvasTexture(canvas);
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  tex.anisotropy = 8;
  return tex;
}

// Soft-edged irregular shape mask for wet puddles on roads and plazas.
// Metaball blobs with a wobbly edge, faded to exact zero at the texture border so no
// straight cut edge shows when the plane crosses the puddle.
export function makePuddleTexture(seed = 311): THREE.CanvasTexture {
  const size = 256;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  const rng = makeRng(seed);
  const blobs: Array<{ x: number; y: number; r: number }> = [];
  const count = 7;
  for (let i = 0; i < count; i++) {
    const a = (i / count) * Math.PI * 2 + rng() * 0.75;
    const dist = i === 0 ? 0 : 26 + rng() * 34;
    blobs.push({ x: Math.cos(a) * dist, y: Math.sin(a) * dist * 0.74, r: i === 0 ? 60 : 34 + rng() * 24 });
  }
  const img = g.createImageData(size, size);
  const phase = seed * 0.37;
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const px = x - size / 2 + 0.5;
      const py = y - size / 2 + 0.5;
      let field = 0;
      for (const b of blobs) {
        const dx = px - b.x;
        const dy = py - b.y;
        field += (b.r * b.r) / (dx * dx + dy * dy + 1);
      }
      const ang = Math.atan2(py, px);
      const wob =
        Math.sin(ang * 4 + phase) * 0.1 + Math.sin(ang * 7 - phase * 1.7) * 0.05 + Math.sin(px * 0.08 + py * 0.06 + seed) * 0.08;
      const edge = Math.min(1, Math.hypot(px, py) / (size / 2 - 4));
      const a = Math.max(0, Math.min(1, (field - 0.6 + wob) * 1.9)) * (1 - edge * edge);
      const v = Math.round(a * 255);
      const o = (y * size + x) * 4;
      img.data[o] = img.data[o + 1] = img.data[o + 2] = v;
      img.data[o + 3] = 255;
    }
  }
  g.putImageData(img, 0, 0);
  const tex = new THREE.CanvasTexture(canvas);
  tex.wrapS = THREE.ClampToEdgeWrapping;
  tex.wrapT = THREE.ClampToEdgeWrapping;
  tex.anisotropy = 4;
  return tex;
}

export interface PuddleUniforms {
  [key: string]: THREE.IUniform;
  uTime: { value: number };
  uAlphaMap: { value: THREE.Texture | null };
  uTint: { value: THREE.Color };
  uSkyTop: { value: THREE.Color };
  uSkyHorizon: { value: THREE.Color };
  uGlowColor: { value: THREE.Color };
  uGlow: { value: number };
  uDiskColor: { value: THREE.Color };
  uDiskGlow: { value: number };
  uStars: { value: number };
  uSunDir: { value: THREE.Vector3 };
  uFogColor: { value: THREE.Color };
  uFogDensity: { value: number };
  uLampColor: { value: THREE.Color };
  uLampLevel: { value: number };
  uLamps: { value: THREE.Vector3[] };
  uLampCount: { value: number };
  uRain: { value: number };
}

// Number of lamp heads a puddle shader can mirror; extra entries stay far below ground.
export const PUDDLE_LAMPS = 24;

// Reflective water puddle: mirrors the sky look (clouds glow, sun or moon disk, stars),
// takes a fresnel sky reflection, and mirrors lamp heads as bright streaks on the ripples.
export function makePuddleMaterial(alphaMap: THREE.Texture, tint: string): THREE.ShaderMaterial {
  const uniforms: PuddleUniforms = {
    uTime: { value: 0 },
    uAlphaMap: { value: alphaMap },
    uTint: { value: new THREE.Color(tint) },
    uSkyTop: { value: new THREE.Color('#3f6f9c') },
    uSkyHorizon: { value: new THREE.Color('#c6deec') },
    uGlowColor: { value: new THREE.Color('#ffe7c2') },
    uGlow: { value: 0.5 },
    uDiskColor: { value: new THREE.Color('#fff2d6') },
    uDiskGlow: { value: 1 },
    uStars: { value: 0 },
    uSunDir: { value: new THREE.Vector3(0.4, 0.7, 0.3).normalize() },
    uFogColor: { value: new THREE.Color('#bcd0dc') },
    uFogDensity: { value: 0.003 },
    uLampColor: { value: new THREE.Color('#ffd9a0') },
    uLampLevel: { value: 0.2 },
    uLamps: { value: Array.from({ length: PUDDLE_LAMPS }, () => new THREE.Vector3(0, -500, 0)) },
    uLampCount: { value: 0 },
    uRain: { value: 0 },
  };
  return new THREE.ShaderMaterial({
    transparent: true,
    depthWrite: false,
    polygonOffset: true,
    polygonOffsetFactor: -2,
    uniforms,
    vertexShader: /* glsl */ `
      varying vec2 vUv;
      varying vec3 vWorld;
      void main() {
        vUv = uv;
        vec4 wp = modelMatrix * vec4(position, 1.0);
        vWorld = wp.xyz;
        gl_Position = projectionMatrix * viewMatrix * wp;
      }
    `,
    fragmentShader: /* glsl */ `
      uniform float uTime;
      uniform sampler2D uAlphaMap;
      uniform vec3 uTint;
      uniform vec3 uSkyTop;
      uniform vec3 uSkyHorizon;
      uniform vec3 uGlowColor;
      uniform float uGlow;
      uniform vec3 uDiskColor;
      uniform float uDiskGlow;
      uniform float uStars;
      uniform vec3 uSunDir;
      uniform vec3 uFogColor;
      uniform float uFogDensity;
      uniform vec3 uLampColor;
      uniform float uLampLevel;
      uniform vec3 uLamps[24];
      uniform float uLampCount;
      uniform float uRain;
      varying vec2 vUv;
      varying vec3 vWorld;

      float pHash(vec2 p) {
        p = fract(p * vec2(123.34, 456.21));
        p += dot(p, p + 45.32);
        return fract(p.x * p.y);
      }

      // Small wind waves plus rain rings; p is the world xz position in metres.
      float rippleHeight(vec2 p, float t, float rain) {
        float h = 0.0;
        h += sin(p.x * 2.4 + p.y * 1.1 + t * 1.05) * 0.5;
        h += sin(p.x * -1.5 + p.y * 3.1 - t * 0.8 + 1.7) * 0.34;
        h += sin((p.x + p.y) * 5.6 + t * 2.1) * 0.13;
        if (rain > 0.001) {
          vec2 g = p * 0.85;
          vec2 id = floor(g);
          vec2 f = fract(g) - 0.5;
          float rnd = pHash(id);
          float tt = fract(t * (0.75 + rnd * 0.45) + rnd * 7.3);
          vec2 c = (vec2(pHash(id + 3.1), pHash(id + 9.7)) - 0.5) * 0.5;
          float r = length(f - c);
          float rad = tt * 0.46;
          h += sin((r - rad) * 54.0) * smoothstep(0.07, 0.0, abs(r - rad)) * (1.0 - tt) * 0.45 * rain;
        }
        return h;
      }

      // The sky look mirrored in the water, matching the sky dome colours.
      vec3 skyAt(vec3 d) {
        float h = max(d.y, 0.0);
        float t = smoothstep(0.0, 0.5, h);
        vec3 col = mix(uSkyHorizon, uSkyTop, pow(t, 0.62));
        vec3 sunFlat = normalize(vec3(uSunDir.x, 0.0, uSunDir.z) + vec3(1e-5));
        float sunAmt = max(dot(normalize(vec3(d.x, 0.0, d.z) + vec3(1e-5)), sunFlat), 0.0);
        col += uGlowColor * uGlow * exp(-abs(h) * 8.0) * (0.35 + 0.65 * sunAmt);
        float sd = max(dot(d, uSunDir), 0.0);
        float disk = smoothstep(0.9970, 0.9988, sd);
        float halo = pow(sd, 240.0) * 0.55 + pow(sd, 18.0) * 0.16;
        col += uDiskColor * (disk * 2.6 + halo) * uDiskGlow;
        if (uStars > 0.001) {
          vec2 sp = vec2(atan(d.z, d.x) / 6.2831853 + 0.5, asin(clamp(d.y, -1.0, 1.0)) / 3.14159265 + 0.5) * vec2(260.0, 130.0);
          vec2 id = floor(sp);
          vec2 f = fract(sp) - 0.5;
          float hs = pHash(id);
          float h2 = pHash(id + 7.31);
          vec2 off = (vec2(hs, h2) - 0.5) * 0.55;
          float star = smoothstep(0.11, 0.0, length(f - off)) * step(0.972, hs);
          float tw = 0.55 + 0.45 * sin(uTime * 1.8 + hs * 60.0);
          col += vec3(0.82, 0.9, 1.0) * star * tw * uStars * 1.6;
        }
        return col;
      }

      void main() {
        float shape = texture2D(uAlphaMap, vUv).g;
        if (shape < 0.02) discard;
        vec2 p = vWorld.xz;
        float t = uTime;
        float e = 0.05;
        float h0 = rippleHeight(p, t, uRain);
        float hx = rippleHeight(p + vec2(e, 0.0), t, uRain);
        float hz = rippleHeight(p + vec2(0.0, e), t, uRain);
        float k = 0.06;
        vec3 n = normalize(vec3(-(hx - h0) / e * k, 1.0, -(hz - h0) / e * k));
        vec3 V = normalize(cameraPosition - vWorld);
        float cosT = clamp(dot(V, n), 0.0, 1.0);
        float fres = 0.03 + 0.97 * pow(1.0 - cosT, 5.0);
        float refl = clamp(0.16 + fres * 1.1, 0.0, 0.92);
        vec3 R = reflect(-V, n);
        R.y = max(R.y, 0.03);
        R = normalize(R);
        vec3 sky = skyAt(R);
        vec3 body = uTint * (0.82 + 0.18 * h0);
        vec3 col = mix(body, sky, refl);
        // Lamp heads mirror as bright streaks that break up with the ripples.
        float lampAcc = 0.0;
        for (int i = 0; i < 24; i++) {
          float on = step(float(i), uLampCount - 0.5);
          vec3 toL = uLamps[i] - vWorld;
          float d = length(toL);
          vec3 H = normalize(toL / max(d, 1e-3) + V);
          float nh = max(dot(n, H), 0.0);
          lampAcc += (pow(nh, 140.0) * 2.8 + pow(nh, 22.0) * 0.06) / (1.0 + 0.07 * d * d) * on;
        }
        col += uLampColor * lampAcc * uLampLevel;
        // Thin bright waterline where the puddle meets the road.
        float rim = smoothstep(0.10, 0.38, shape) * smoothstep(0.72, 0.38, shape);
        col += uSkyHorizon * rim * 0.16;
        float dist = length(cameraPosition - vWorld);
        float fogF = clamp(1.0 - exp(-uFogDensity * uFogDensity * dist * dist), 0.0, 0.8);
        col = mix(col, uFogColor, fogF);
        float a = smoothstep(0.03, 0.55, shape) * 0.94;
        gl_FragColor = vec4(col, a);
      }
    `,
  });
}

export interface WaterUniforms {
  [key: string]: THREE.IUniform;
  uTime: { value: number };
  uDeep: { value: THREE.Color };
  uShallow: { value: THREE.Color };
  uGlow: { value: THREE.Color };
  uSky: { value: THREE.Color };
  uSunDir: { value: THREE.Vector3 };
  uSunColor: { value: THREE.Color };
  uFog: { value: THREE.Color };
}

export function makeWaterMaterial(deep: string, shallow: string, glow: string): THREE.ShaderMaterial {
  const uniforms: WaterUniforms = {
    uTime: { value: 0 },
    uDeep: { value: new THREE.Color(deep) },
    uShallow: { value: new THREE.Color(shallow) },
    uGlow: { value: new THREE.Color(glow) },
    uSky: { value: new THREE.Color('#bcd8e6') },
    uSunDir: { value: new THREE.Vector3(0.4, 0.6, 0.3).normalize() },
    uSunColor: { value: new THREE.Color('#fff2d8') },
    uFog: { value: new THREE.Color('#bcd0dc') },
  };
  return new THREE.ShaderMaterial({
    transparent: true,
    depthWrite: false,
    uniforms,
    vertexShader: /* glsl */ `
      varying vec3 vWorld;
      void main() {
        vec4 wp = modelMatrix * vec4(position, 1.0);
        vWorld = wp.xyz;
        gl_Position = projectionMatrix * viewMatrix * wp;
      }
    `,
    fragmentShader: /* glsl */ `
      uniform float uTime;
      uniform vec3 uDeep;
      uniform vec3 uShallow;
      uniform vec3 uGlow;
      uniform vec3 uSky;
      uniform vec3 uSunDir;
      uniform vec3 uSunColor;
      uniform vec3 uFog;
      varying vec3 vWorld;
      void main() {
        vec2 p = vWorld.xz;
        float t = uTime;
        float a1 = p.x * 0.42 + t * 0.75;
        float a2 = p.y * 0.55 - t * 0.55 + 1.3;
        float a3 = (p.x + p.y) * 1.15 + t * 1.05;
        float a4 = p.x * 2.6 - p.y * 1.8 + t * 1.7;
        float w1 = sin(a1) * 0.55 + sin(a2) * 0.45;
        float w2 = sin(a3 + w1 * 1.6);
        float w3 = sin(a4 + w2 * 0.8);
        float w4 = sin(p.x * 5.1 + p.y * 3.7 - t * 2.4);
        float dx = cos(a1) * 0.55 * 0.42 * 0.8 + cos(a3 + w1 * 1.6) * 1.15 * 0.35 + cos(a4 + w2 * 0.8) * 2.6 * 0.12;
        float dz = cos(a2) * 0.45 * 0.55 * 0.8 + cos(a3 + w1 * 1.6) * 1.15 * 0.35 - cos(a4 + w2 * 0.8) * 1.8 * 0.12;
        vec3 n = normalize(vec3(-dx * 0.55, 1.0, -dz * 0.55));
        vec3 viewDir = normalize(cameraPosition - vWorld);
        float fres = pow(1.0 - max(dot(viewDir, n), 0.0), 3.2);
        float depthMix = clamp(0.45 + 0.10 * w1 + 0.07 * w2 + 0.05 * w4, 0.0, 1.0);
        vec3 col = mix(uDeep, uShallow, depthMix);
        col = mix(col, uSky, clamp(fres * 0.78 + 0.05, 0.0, 0.6));
        vec3 hdir = normalize(viewDir + normalize(uSunDir));
        float spec = pow(max(dot(n, hdir), 0.0), 110.0);
        float spec2 = pow(max(dot(n, hdir), 0.0), 560.0);
        float glint = smoothstep(0.84, 0.99, w3 * 0.5 + 0.5) * (0.35 + 0.35 * w4);
        float foam = smoothstep(0.72, 0.98, w2 * 0.5 + 0.5 + 0.18 * sin(p.x * 1.7 + p.y * 2.1 + t));
        col += uSunColor * (spec * 1.15 + spec2 * 2.4);
        col += uGlow * (glint * 0.45 + foam * 0.12) * (0.35 + fres);
        float dist = length(cameraPosition - vWorld);
        col = mix(col, uFog, clamp(1.0 - exp(-dist * 0.011), 0.0, 0.8) * 0.8);
        gl_FragColor = vec4(col, 0.95);
      }
    `,
  });
}

export interface SkyLook {
  top: string;
  horizon: string;
  glowColor: string;
  glow: number;
  diskColor: string;
  diskGlow: number;
  cloudColor: string;
  cloud: number;
  stars: number;
}

export interface SkyUniforms {
  [key: string]: THREE.IUniform;
  uTime: { value: number };
  uTop: { value: THREE.Color };
  uHorizon: { value: THREE.Color };
  uGlowColor: { value: THREE.Color };
  uGlow: { value: number };
  uDiskColor: { value: THREE.Color };
  uDiskGlow: { value: number };
  uCloudColor: { value: THREE.Color };
  uCloud: { value: number };
  uStars: { value: number };
  uSunDir: { value: THREE.Vector3 };
}

export function makeSkyDome(top: string, horizon: string, sunDir: [number, number, number]): THREE.Mesh {
  const uniforms: SkyUniforms = {
    uTime: { value: 0 },
    uTop: { value: new THREE.Color(top) },
    uHorizon: { value: new THREE.Color(horizon) },
    uGlowColor: { value: new THREE.Color('#ffffff') },
    uGlow: { value: 0 },
    uDiskColor: { value: new THREE.Color('#ffffff') },
    uDiskGlow: { value: 1 },
    uCloudColor: { value: new THREE.Color('#ffffff') },
    uCloud: { value: 0 },
    uStars: { value: 0 },
    uSunDir: { value: new THREE.Vector3(...sunDir).normalize() },
  };
  const material = new THREE.ShaderMaterial({
    side: THREE.BackSide,
    depthWrite: false,
    fog: false,
    uniforms,
    vertexShader: /* glsl */ `
      varying vec3 vPos;
      void main() {
        vPos = position;
        gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0);
      }
    `,
    fragmentShader: /* glsl */ `
      uniform float uTime;
      uniform vec3 uTop;
      uniform vec3 uHorizon;
      uniform vec3 uGlowColor;
      uniform float uGlow;
      uniform vec3 uDiskColor;
      uniform float uDiskGlow;
      uniform vec3 uCloudColor;
      uniform float uCloud;
      uniform float uStars;
      uniform vec3 uSunDir;
      varying vec3 vPos;

      float hash21(vec2 p) {
        p = fract(p * vec2(123.34, 456.21));
        p += dot(p, p + 45.32);
        return fract(p.x * p.y);
      }
      float vnoise(vec2 p) {
        vec2 i = floor(p);
        vec2 f = fract(p);
        f = f * f * (3.0 - 2.0 * f);
        float a = hash21(i);
        float b = hash21(i + vec2(1.0, 0.0));
        float c = hash21(i + vec2(0.0, 1.0));
        float d = hash21(i + vec2(1.0, 1.0));
        return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
      }
      float fbm(vec2 p) {
        float v = 0.0;
        float a = 0.5;
        for (int i = 0; i < 4; i++) {
          v += a * vnoise(p);
          p = p * 2.03 + vec2(17.1, 9.2);
          a *= 0.5;
        }
        return v;
      }

      void main() {
        vec3 d = normalize(vPos);
        float h = d.y;
        float t = smoothstep(-0.02, 0.5, h);
        vec3 col = mix(uHorizon, uTop, pow(t, 0.62));
        vec3 sunFlat = normalize(vec3(uSunDir.x, 0.0, uSunDir.z) + vec3(1e-5));
        float sunAmt = max(dot(normalize(vec3(d.x, 0.0, d.z) + vec3(1e-5)), sunFlat), 0.0);
        col += uGlowColor * uGlow * exp(-abs(h) * 8.0) * (0.35 + 0.65 * sunAmt);
        col = mix(col, uHorizon, exp(-abs(h) * 17.0) * 0.22);
        if (uCloud > 0.001 && h > 0.0) {
          vec2 base = d.xz / (h + 0.27);
          vec2 c1 = base * 0.72 + vec2(uTime * 0.007, uTime * 0.003);
          vec2 c2 = base * 1.55 + vec2(-uTime * 0.004, uTime * 0.006 + 3.7);
          float n1 = fbm(c1 * 1.3);
          float n2 = fbm(c2 * 1.5);
          float c = mix(n1, n2, 0.34) + 0.12 * (n1 - 0.5);
          float cm = smoothstep(0.43, 0.8, c) * smoothstep(0.01, 0.2, h);
          float lit = 0.68 + 0.32 * smoothstep(0.48, 0.95, c) + 0.24 * sunAmt * (1.0 - smoothstep(0.46, 0.78, c));
          col = mix(col, uCloudColor * lit + uGlowColor * 0.16 * sunAmt * uGlow, cm * uCloud);
        }
        float sd = max(dot(d, normalize(uSunDir)), 0.0);
        float disk = smoothstep(0.99915, 0.99965, sd);
        float halo = pow(sd, 260.0) * 0.55 + pow(sd, 18.0) * 0.22 + pow(sd, 4.0) * 0.06;
        col += uDiskColor * (disk * 3.2 + halo) * uDiskGlow;
        if (uStars > 0.001 && h > 0.0) {
          vec2 sp = vec2(atan(d.z, d.x) / 6.2831853 + 0.5, asin(clamp(d.y, -1.0, 1.0)) / 3.14159265 + 0.5) * vec2(260.0, 130.0);
          vec2 id = floor(sp);
          vec2 f = fract(sp) - 0.5;
          float hs = hash21(id);
          float h2 = hash21(id + 7.31);
          vec2 off = (vec2(hs, h2) - 0.5) * 0.55;
          float star = smoothstep(0.11, 0.0, length(f - off)) * step(0.972, hs);
          float tw = 0.55 + 0.45 * sin(uTime * 1.8 + hs * 60.0);
          col += vec3(0.82, 0.9, 1.0) * star * tw * uStars * 1.6 * smoothstep(0.0, 0.22, h);
        }
        col = mix(col, uHorizon * 0.88, smoothstep(0.0, -0.12, h));
        gl_FragColor = vec4(col, 1.0);
      }
    `,
  });
  const mesh = new THREE.Mesh(new THREE.SphereGeometry(420, 32, 20), material);
  mesh.renderOrder = -10;
  return mesh;
}

// Small equirect canvas for scene.environment: sky gradient plus a sun or moon glow.
export function makeEnvTexture(look: SkyLook, sunDir: [number, number, number], ground: string): THREE.CanvasTexture {
  const w = 256;
  const h = 128;
  const canvas = document.createElement('canvas');
  canvas.width = w;
  canvas.height = h;
  const g = canvas.getContext('2d')!;
  const top = new THREE.Color(look.top);
  const horizon = new THREE.Color(look.horizon);
  const groundCol = new THREE.Color(ground);
  const img = g.createImageData(w, h);
  for (let y = 0; y < h; y++) {
    const e = 1 - (2 * (y + 0.5)) / h; // +1 zenith, 0 horizon, -1 ground
    for (let x = 0; x < w; x++) {
      let c: THREE.Color;
      if (e >= 0) {
        const k = Math.pow(Math.min(1, e / 0.8), 0.75);
        c = horizon.clone().lerp(top, k);
      } else {
        c = horizon.clone().lerp(groundCol, Math.min(1, -e / 0.3));
      }
      const o = (y * w + x) * 4;
      img.data[o] = Math.round(Math.min(1, c.r) * 255);
      img.data[o + 1] = Math.round(Math.min(1, c.g) * 255);
      img.data[o + 2] = Math.round(Math.min(1, c.b) * 255);
      img.data[o + 3] = 255;
    }
  }
  g.putImageData(img, 0, 0);
  // Sun or moon glow blob
  const dir = new THREE.Vector3(...sunDir).normalize();
  const sx = (Math.atan2(dir.x, dir.z) / (Math.PI * 2) + 0.5) * w;
  const sy = (1 - (Math.asin(dir.y) / Math.PI + 0.5)) * h;
  const col = new THREE.Color(look.diskColor);
  const grad = g.createRadialGradient(sx, sy, 0, sx, sy, 34);
  const rgb = `${Math.round(col.r * 255)},${Math.round(col.g * 255)},${Math.round(col.b * 255)}`;
  grad.addColorStop(0, `rgba(${rgb},${Math.min(1, 0.75 * look.diskGlow)})`);
  grad.addColorStop(0.25, `rgba(${rgb},${Math.min(1, 0.35 * look.diskGlow)})`);
  grad.addColorStop(1, `rgba(${rgb},0)`);
  g.fillStyle = grad;
  g.fillRect(0, 0, w, h);
  const tex = new THREE.CanvasTexture(canvas);
  tex.mapping = THREE.EquirectangularReflectionMapping;
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}

// ----- Raid depot PBR sheets: colour map plus bump map, all drawn in code -----

export interface PbrSet {
  map: THREE.CanvasTexture;
  bump: THREE.CanvasTexture;
}

function pbrMapTex(canvas: HTMLCanvasElement): THREE.CanvasTexture {
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  tex.anisotropy = 8;
  return tex;
}

function pbrBumpTex(canvas: HTMLCanvasElement): THREE.CanvasTexture {
  const tex = new THREE.CanvasTexture(canvas);
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  tex.anisotropy = 8;
  return tex;
}

function pbrPair(mapCanvas: HTMLCanvasElement, bumpCanvas: HTMLCanvasElement): PbrSet {
  return { map: pbrMapTex(mapCanvas), bump: pbrBumpTex(bumpCanvas) };
}

// Worn concrete: mottled base, expansion joints every `joints` cells, cracks, stains.
export function makeConcreteSet(seed: number, base: [number, number, number] = [204, 202, 197], joints = 4): PbrSet {
  const size = 256;
  const mapCanvas = document.createElement('canvas');
  const bumpCanvas = document.createElement('canvas');
  mapCanvas.width = mapCanvas.height = bumpCanvas.width = bumpCanvas.height = size;
  const mg = mapCanvas.getContext('2d')!;
  const bg = bumpCanvas.getContext('2d')!;
  const imgM = mg.createImageData(size, size);
  const imgB = bg.createImageData(size, size);
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const u = x / size;
      const v = y / size;
      const big = fbmTile(u, v, 3, 4);
      const fine = fbmTile(u, v, 18, 2);
      const grain = hash2(x * 1.7, y * 2.3);
      const gu = (u * joints) % 1;
      const gv = (v * joints) % 1;
      const joint = gu < 0.016 || gv < 0.016 ? 0.66 : 1;
      const pit = grain > 0.988 ? 0.8 : 1;
      const t = (0.88 + 0.22 * (big - 0.5) + 0.14 * (fine - 0.5) + 0.1 * (grain - 0.5)) * joint * pit;
      const o = (y * size + x) * 4;
      imgM.data[o] = Math.max(0, Math.min(255, Math.round(base[0] * t)));
      imgM.data[o + 1] = Math.max(0, Math.min(255, Math.round(base[1] * t)));
      imgM.data[o + 2] = Math.max(0, Math.min(255, Math.round(base[2] * t)));
      imgM.data[o + 3] = 255;
      let h = 128 + (fine - 0.5) * 95 + (grain - 0.5) * 60;
      if (joint) h *= 0.55;
      if (pit) h *= 0.45;
      const hc = Math.max(0, Math.min(255, Math.round(h)));
      imgB.data[o] = imgB.data[o + 1] = imgB.data[o + 2] = hc;
      imgB.data[o + 3] = 255;
    }
  }
  mg.putImageData(imgM, 0, 0);
  bg.putImageData(imgB, 0, 0);
  // Hairline cracks wander across the sheet.
  const rng = makeRng(seed);
  mg.lineCap = 'round';
  bg.lineCap = 'round';
  for (let i = 0; i < 3; i++) {
    let x = rng() * size;
    let y = rng() * size;
    let a = rng() * Math.PI * 2;
    mg.beginPath();
    bg.beginPath();
    mg.moveTo(x, y);
    bg.moveTo(x, y);
    for (let s = 0; s < 26; s++) {
      a += (rng() - 0.5) * 0.9;
      x += Math.cos(a) * 6;
      y += Math.sin(a) * 6;
      mg.lineTo(x, y);
      bg.lineTo(x, y);
    }
    mg.strokeStyle = 'rgba(18,16,14,0.42)';
    mg.lineWidth = 1.1;
    mg.stroke();
    bg.strokeStyle = 'rgba(20,20,20,0.75)';
    bg.lineWidth = 2.2;
    bg.stroke();
  }
  // Dark oil and water stains.
  for (let i = 0; i < 9; i++) {
    const sx = rng() * size;
    const sy = rng() * size;
    const r = 10 + rng() * 26;
    const grad = mg.createRadialGradient(sx, sy, 0, sx, sy, r);
    grad.addColorStop(0, `rgba(24,20,16,${0.12 + rng() * 0.12})`);
    grad.addColorStop(1, 'rgba(24,20,16,0)');
    mg.save();
    mg.translate(sx, sy);
    mg.scale(1, 0.55 + rng() * 0.4);
    mg.translate(-sx, -sy);
    mg.fillStyle = grad;
    mg.beginPath();
    mg.arc(sx, sy, r, 0, Math.PI * 2);
    mg.fill();
    mg.restore();
  }
  return pbrPair(mapCanvas, bumpCanvas);
}

// Painted steel panels: seams, rivets, grime streaks, rust dabs and scratches.
export function makeMetalPanelSet(seed: number, panels = 4): PbrSet {
  const size = 256;
  const mapCanvas = document.createElement('canvas');
  const bumpCanvas = document.createElement('canvas');
  mapCanvas.width = mapCanvas.height = bumpCanvas.width = bumpCanvas.height = size;
  const mg = mapCanvas.getContext('2d')!;
  const bg = bumpCanvas.getContext('2d')!;
  const imgM = mg.createImageData(size, size);
  const imgB = bg.createImageData(size, size);
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const u = x / size;
      const v = y / size;
      const big = fbmTile(u, v, 2, 3);
      const fine = fbmTile(u, v, 14, 2);
      const t = 0.9 + 0.14 * (big - 0.5) + 0.08 * (fine - 0.5);
      const o = (y * size + x) * 4;
      imgM.data[o] = Math.round(203 * t);
      imgM.data[o + 1] = Math.round(206 * t);
      imgM.data[o + 2] = Math.round(210 * t);
      imgM.data[o + 3] = 255;
      const hc = Math.max(0, Math.min(255, Math.round(128 + (fine - 0.5) * 44)));
      imgB.data[o] = imgB.data[o + 1] = imgB.data[o + 2] = hc;
      imgB.data[o + 3] = 255;
    }
  }
  mg.putImageData(imgM, 0, 0);
  bg.putImageData(imgB, 0, 0);
  const drawSeamV = (x: number): void => {
    mg.fillStyle = 'rgba(0,0,0,0.46)';
    mg.fillRect(x - 1, 0, 3, size);
    mg.fillStyle = 'rgba(255,255,255,0.4)';
    mg.fillRect(x + 2, 0, 1, size);
    bg.fillStyle = 'rgba(28,28,28,0.9)';
    bg.fillRect(x - 1, 0, 4, size);
  };
  const drawSeamH = (y: number): void => {
    mg.fillStyle = 'rgba(0,0,0,0.46)';
    mg.fillRect(0, y - 1, size, 3);
    mg.fillStyle = 'rgba(255,255,255,0.36)';
    mg.fillRect(0, y + 2, size, 1);
    bg.fillStyle = 'rgba(28,28,28,0.9)';
    bg.fillRect(0, y - 1, size, 4);
  };
  for (let i = 0; i < panels; i++) {
    const x = Math.round((i * size) / panels);
    drawSeamV(x);
    for (let y = 12; y < size; y += 26) {
      const rx = x + 9;
      mg.fillStyle = 'rgba(20,22,24,0.6)';
      mg.beginPath();
      mg.arc(rx, y, 2.3, 0, Math.PI * 2);
      mg.fill();
      mg.fillStyle = 'rgba(255,255,255,0.55)';
      mg.beginPath();
      mg.arc(rx - 0.7, y - 0.8, 0.9, 0, Math.PI * 2);
      mg.fill();
      bg.fillStyle = 'rgba(235,235,235,0.95)';
      bg.beginPath();
      bg.arc(rx, y, 2.3, 0, Math.PI * 2);
      bg.fill();
    }
  }
  drawSeamH(Math.round(size / 2));
  drawSeamH(0);
  const rng = makeRng(seed);
  // Grime streaks drip down from the seams.
  for (let i = 0; i < 30; i++) {
    const x = rng() * size;
    const y0 = rng() * size * 0.55;
    const len = 28 + rng() * 110;
    const w = 3 + rng() * 8;
    const grad = mg.createLinearGradient(0, y0, 0, y0 + len);
    grad.addColorStop(0, 'rgba(38,32,24,0.22)');
    grad.addColorStop(1, 'rgba(38,32,24,0)');
    mg.fillStyle = grad;
    mg.fillRect(x, y0, w, len);
  }
  // Rust dabs.
  for (let i = 0; i < 14; i++) {
    const x = rng() * size;
    const y = rng() * size;
    const r = 4 + rng() * 11;
    const grad = mg.createRadialGradient(x, y, 0, x, y, r);
    grad.addColorStop(0, 'rgba(150,82,38,0.34)');
    grad.addColorStop(1, 'rgba(150,82,38,0)');
    mg.fillStyle = grad;
    mg.beginPath();
    mg.arc(x, y, r, 0, Math.PI * 2);
    mg.fill();
  }
  // Scratches.
  for (let i = 0; i < 34; i++) {
    const x = rng() * size;
    const y = rng() * size;
    const dx = (rng() - 0.5) * 46;
    const dy = (rng() - 0.5) * 12;
    mg.strokeStyle = rng() > 0.5 ? 'rgba(255,255,255,0.16)' : 'rgba(0,0,0,0.2)';
    mg.lineWidth = 1;
    mg.beginPath();
    mg.moveTo(x, y);
    mg.lineTo(x + dx, y + dy);
    mg.stroke();
    bg.strokeStyle = 'rgba(200,200,200,0.5)';
    bg.beginPath();
    bg.moveTo(x, y);
    bg.lineTo(x + dx, y + dy);
    bg.stroke();
  }
  return pbrPair(mapCanvas, bumpCanvas);
}

// Depot crate: planks, frame, corner plates with bolts, a brace and a stencil mark.
export function makeCrateSet(seed: number, base: [number, number, number] = [176, 146, 104]): PbrSet {
  const size = 256;
  const mapCanvas = document.createElement('canvas');
  const bumpCanvas = document.createElement('canvas');
  mapCanvas.width = mapCanvas.height = bumpCanvas.width = bumpCanvas.height = size;
  const mg = mapCanvas.getContext('2d')!;
  const bg = bumpCanvas.getContext('2d')!;
  const rng = makeRng(seed);
  bg.fillStyle = '#969696';
  bg.fillRect(0, 0, size, size);
  const planks = 5;
  const ph = size / planks;
  for (let r = 0; r < planks; r++) {
    const tone = 0.88 + rng() * 0.16;
    mg.fillStyle = `rgb(${Math.round(base[0] * tone)},${Math.round(base[1] * tone)},${Math.round(base[2] * tone)})`;
    mg.fillRect(0, r * ph, size, ph);
    for (let i = 0; i < 16; i++) {
      const y = r * ph + 3 + rng() * (ph - 6);
      const alpha = 0.1 + rng() * 0.16;
      mg.strokeStyle = `rgba(62,42,22,${alpha})`;
      mg.lineWidth = 1;
      mg.beginPath();
      mg.moveTo(0, y);
      mg.bezierCurveTo(size * 0.3, y + (rng() - 0.5) * 5, size * 0.66, y + (rng() - 0.5) * 5, size, y + (rng() - 0.5) * 3);
      mg.stroke();
      bg.strokeStyle = `rgba(${rng() > 0.5 ? 168 : 110},${rng() > 0.5 ? 168 : 110},${rng() > 0.5 ? 168 : 110},0.5)`;
      bg.beginPath();
      bg.moveTo(0, y);
      bg.bezierCurveTo(size * 0.3, y + (rng() - 0.5) * 5, size * 0.66, y + (rng() - 0.5) * 5, size, y + (rng() - 0.5) * 3);
      bg.stroke();
    }
    const gap = r * ph + ph - 2;
    mg.fillStyle = 'rgba(0,0,0,0.58)';
    mg.fillRect(0, gap, size, 4);
    bg.fillStyle = 'rgba(30,30,30,0.95)';
    bg.fillRect(0, gap - 1, size, 6);
  }
  // Diagonal brace.
  mg.strokeStyle = 'rgba(255,232,196,0.18)';
  mg.lineWidth = 22;
  mg.beginPath();
  mg.moveTo(20, size - 20);
  mg.lineTo(size - 20, 20);
  mg.stroke();
  mg.strokeStyle = 'rgba(0,0,0,0.35)';
  mg.lineWidth = 1.5;
  mg.beginPath();
  mg.moveTo(17, size - 17);
  mg.lineTo(size - 23, 17);
  mg.moveTo(23, size - 23);
  mg.lineTo(size - 17, 23);
  mg.stroke();
  bg.strokeStyle = '#c8c8c8';
  bg.lineWidth = 22;
  bg.beginPath();
  bg.moveTo(20, size - 20);
  bg.lineTo(size - 20, 20);
  bg.stroke();
  // Frame borders.
  const frame = 20;
  mg.fillStyle = 'rgba(0,0,0,0.22)';
  mg.fillRect(0, 0, size, frame);
  mg.fillRect(0, size - frame, size, frame);
  mg.fillRect(0, 0, frame, size);
  mg.fillRect(size - frame, 0, frame, size);
  mg.strokeStyle = 'rgba(255,235,205,0.2)';
  mg.lineWidth = 2;
  mg.strokeRect(frame, frame, size - frame * 2, size - frame * 2);
  bg.fillStyle = 'rgba(205,205,205,0.9)';
  bg.fillRect(0, 0, size, frame);
  bg.fillRect(0, size - frame, size, frame);
  bg.fillRect(0, 0, frame, size);
  bg.fillRect(size - frame, 0, frame, size);
  // Steel corner plates.
  for (const [cx, cy] of [[0, 0], [size - 30, 0], [0, size - 30], [size - 30, size - 30]] as Array<[number, number]>) {
    mg.fillStyle = '#3c4046';
    mg.fillRect(cx, cy, 30, 30);
    bg.fillStyle = '#e2e2e2';
    bg.fillRect(cx, cy, 30, 30);
    for (const [bx, by] of [[7, 7], [22, 7], [7, 22], [22, 22]] as Array<[number, number]>) {
      mg.fillStyle = '#a9afb6';
      mg.beginPath();
      mg.arc(cx + bx, cy + by, 2.2, 0, Math.PI * 2);
      mg.fill();
      bg.fillStyle = '#ffffff';
      bg.beginPath();
      bg.arc(cx + bx, cy + by, 2.2, 0, Math.PI * 2);
      bg.fill();
    }
  }
  // Stencil mark.
  mg.fillStyle = 'rgba(190,78,30,0.75)';
  mg.fillRect(98, 58, 60, 20);
  mg.fillStyle = 'rgba(255,232,204,0.7)';
  mg.fillRect(102, 63, 36, 3);
  mg.fillRect(102, 70, 22, 3);
  mg.font = '900 32px Arial, sans-serif';
  mg.textAlign = 'center';
  mg.textBaseline = 'middle';
  mg.fillStyle = 'rgba(40,28,16,0.62)';
  mg.fillText('DEPOT', size / 2, size / 2 - 12);
  mg.fillText('07', size / 2, size / 2 + 22);
  return { map: pbrMapTex(mapCanvas), bump: pbrBumpTex(bumpCanvas) };
}

// Painted steel tank: bands, rivets, rust streaks, a hazard strip and a label plate.
export function makeTankSet(seed: number): PbrSet {
  const size = 256;
  const mapCanvas = document.createElement('canvas');
  const bumpCanvas = document.createElement('canvas');
  mapCanvas.width = mapCanvas.height = bumpCanvas.width = bumpCanvas.height = size;
  const mg = mapCanvas.getContext('2d')!;
  const bg = bumpCanvas.getContext('2d')!;
  const imgM = mg.createImageData(size, size);
  const imgB = bg.createImageData(size, size);
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const u = x / size;
      const v = y / size;
      const big = fbmTile(u, v, 2, 3);
      const fine = fbmTile(u, v, 12, 2);
      const t = 0.88 + 0.2 * (big - 0.5) + 0.08 * (fine - 0.5);
      const o = (y * size + x) * 4;
      imgM.data[o] = Math.round(166 * t);
      imgM.data[o + 1] = Math.round(177 * t);
      imgM.data[o + 2] = Math.round(186 * t);
      imgM.data[o + 3] = 255;
      const hc = Math.max(0, Math.min(255, Math.round(128 + (fine - 0.5) * 40)));
      imgB.data[o] = imgB.data[o + 1] = imgB.data[o + 2] = hc;
      imgB.data[o + 3] = 255;
    }
  }
  mg.putImageData(imgM, 0, 0);
  bg.putImageData(imgB, 0, 0);
  const rng = makeRng(seed);
  for (const y of [42, 200]) {
    mg.fillStyle = 'rgba(0,0,0,0.34)';
    mg.fillRect(0, y, size, 12);
    mg.fillStyle = 'rgba(255,255,255,0.36)';
    mg.fillRect(0, y - 2, size, 2);
    mg.fillRect(0, y + 12, size, 2);
    bg.fillStyle = 'rgba(240,240,240,0.9)';
    bg.fillRect(0, y, size, 12);
    bg.fillStyle = 'rgba(20,20,20,0.9)';
    bg.fillRect(0, y - 2, size, 2);
    bg.fillRect(0, y + 12, size, 2);
    for (let x = 8; x < size; x += 22) {
      for (const ry of [y - 8, y + 20]) {
        mg.fillStyle = 'rgba(24,26,28,0.55)';
        mg.beginPath();
        mg.arc(x, ry, 2, 0, Math.PI * 2);
        mg.fill();
        bg.fillStyle = '#ffffff';
        bg.beginPath();
        bg.arc(x, ry, 2, 0, Math.PI * 2);
        bg.fill();
      }
    }
  }
  // Rust streaks from the bands.
  for (let i = 0; i < 24; i++) {
    const x = rng() * size;
    const y0 = rng() < 0.5 ? 54 : rng() * 100;
    const len = 22 + rng() * 80;
    const w = 3 + rng() * 8;
    const grad = mg.createLinearGradient(0, y0, 0, y0 + len);
    grad.addColorStop(0, 'rgba(120,66,32,0.4)');
    grad.addColorStop(1, 'rgba(120,66,32,0)');
    mg.fillStyle = grad;
    mg.fillRect(x, y0, w, len);
  }
  // Hazard strip.
  mg.save();
  mg.beginPath();
  mg.rect(0, 146, size, 18);
  mg.clip();
  mg.fillStyle = 'rgba(216,161,28,0.82)';
  mg.fillRect(0, 146, size, 18);
  mg.fillStyle = 'rgba(16,16,18,0.86)';
  for (let i = -32; i < size + 32; i += 26) {
    mg.beginPath();
    mg.moveTo(i, 146);
    mg.lineTo(i + 13, 146);
    mg.lineTo(i + 13 + 18, 164);
    mg.lineTo(i + 18, 164);
    mg.closePath();
    mg.fill();
  }
  mg.restore();
  // Label plate.
  mg.fillStyle = 'rgba(20,23,27,0.82)';
  mg.fillRect(86, 82, 84, 42);
  mg.strokeStyle = 'rgba(200,210,220,0.55)';
  mg.lineWidth = 2;
  mg.strokeRect(86, 82, 84, 42);
  mg.fillStyle = 'rgba(220,228,235,0.72)';
  mg.fillRect(94, 91, 42, 4);
  mg.fillRect(94, 100, 62, 3);
  mg.fillRect(94, 108, 30, 3);
  mg.fillStyle = 'rgba(210,70,40,0.85)';
  mg.beginPath();
  mg.arc(154, 100, 5, 0, Math.PI * 2);
  mg.fill();
  bg.fillStyle = '#d2d2d2';
  bg.fillRect(86, 82, 84, 42);
  return { map: pbrMapTex(mapCanvas), bump: pbrBumpTex(bumpCanvas) };
}

// Steel grating for catwalks and ramps: bright bars with dark slots.
export function makeGrateSet(seed: number): PbrSet {
  const size = 128;
  const mapCanvas = document.createElement('canvas');
  const bumpCanvas = document.createElement('canvas');
  mapCanvas.width = mapCanvas.height = bumpCanvas.width = bumpCanvas.height = size;
  const mg = mapCanvas.getContext('2d')!;
  const bg = bumpCanvas.getContext('2d')!;
  mg.fillStyle = '#b6bcc2';
  mg.fillRect(0, 0, size, size);
  bg.fillStyle = '#c8c8c8';
  bg.fillRect(0, 0, size, size);
  const rng = makeRng(seed);
  for (let i = 0; i < 260; i++) {
    mg.fillStyle = rng() > 0.5 ? 'rgba(255,255,255,0.1)' : 'rgba(0,0,0,0.12)';
    mg.fillRect(rng() * size, rng() * size, 2, 2);
  }
  const cells = 4;
  const step = size / cells;
  for (let gy = 0; gy < cells; gy++) {
    for (let gx = 0; gx < cells; gx++) {
      const x = gx * step + 8;
      const y = gy * step + 8;
      const w = step - 16;
      mg.fillStyle = '#20242a';
      mg.fillRect(x, y, w, w);
      mg.strokeStyle = 'rgba(255,255,255,0.28)';
      mg.lineWidth = 1;
      mg.strokeRect(x - 1, y - 1, w + 2, w + 2);
      bg.fillStyle = '#1e1e1e';
      bg.fillRect(x, y, w, w);
    }
  }
  return { map: pbrMapTex(mapCanvas), bump: pbrBumpTex(bumpCanvas) };
}

// Yellow and black diagonal hazard paint (tiles seamlessly).
export function makeHazardTexture(): THREE.CanvasTexture {
  const size = 128;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = size;
  const g = canvas.getContext('2d')!;
  g.fillStyle = '#e2ad1c';
  g.fillRect(0, 0, size, size);
  g.fillStyle = '#17191c';
  for (let i = -size; i < size * 2; i += 32) {
    g.beginPath();
    g.moveTo(i, 0);
    g.lineTo(i + 16, 0);
    g.lineTo(i + 16 + size, size);
    g.lineTo(i + size, size);
    g.closePath();
    g.fill();
  }
  const rng = makeRng(6117);
  for (let i = 0; i < 46; i++) {
    g.fillStyle = rng() > 0.5 ? 'rgba(60,56,50,0.5)' : 'rgba(255,245,220,0.16)';
    g.fillRect(rng() * size, rng() * size, 2 + rng() * 5, 1 + rng() * 2);
  }
  g.strokeStyle = 'rgba(20,18,14,0.3)';
  g.lineWidth = 1.2;
  for (let i = 0; i < 14; i++) {
    const x = rng() * size;
    const y = rng() * size;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + (rng() - 0.5) * 24, y + (rng() - 0.5) * 8);
    g.stroke();
  }
  return pbrMapTex(canvas);
}

// Painted ground markings for the whole 120 x 120 m depot (drawn in world metres).
export function makeRaidMarkingsTexture(): THREE.CanvasTexture {
  const S = 1024;
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = S;
  const g = canvas.getContext('2d')!;
  const rng = makeRng(90417);
  const k = S / 120;
  const px = (x: number): number => (x + 60) * k;
  const pz = (z: number): number => (z + 60) * k;
  const m = (v: number): number => v * k;
  // Wear: oil and dirt blotches, pale scuffs.
  for (let i = 0; i < 70; i++) {
    const x = px((rng() - 0.5) * 116);
    const z = pz((rng() - 0.5) * 116);
    const r = m(0.6 + rng() * 3.4);
    const dark = rng() < 0.75;
    const grad = g.createRadialGradient(x, z, 0, x, z, r);
    grad.addColorStop(0, dark ? 'rgba(8,8,10,0.2)' : 'rgba(235,225,205,0.08)');
    grad.addColorStop(1, 'rgba(0,0,0,0)');
    g.fillStyle = grad;
    g.beginPath();
    g.ellipse(x, z, r, r * (0.55 + rng() * 0.4), rng() * 3.14, 0, Math.PI * 2);
    g.fill();
  }
  // Tyre arcs.
  g.lineCap = 'round';
  for (let i = 0; i < 10; i++) {
    const cx = px((rng() - 0.5) * 70);
    const cz = pz((rng() - 0.5) * 70);
    const r = m(7 + rng() * 12);
    const a0 = rng() * Math.PI * 2;
    const span = 0.5 + rng() * 0.9;
    g.strokeStyle = 'rgba(10,10,12,0.13)';
    g.lineWidth = m(0.28);
    g.beginPath();
    g.arc(cx, cz, r, a0, a0 + span);
    g.stroke();
    g.beginPath();
    g.arc(cx + m(0.7), cz + m(0.2), r + m(0.55), a0, a0 + span);
    g.stroke();
  }
  // Worn dashed lane lines in the central yard.
  g.strokeStyle = 'rgba(226,214,186,0.3)';
  g.lineWidth = m(0.16);
  g.setLineDash([m(1.4), m(1.2)]);
  g.beginPath();
  g.moveTo(px(0), pz(-35.2));
  g.lineTo(px(0), pz(35.2));
  g.stroke();
  g.beginPath();
  g.moveTo(px(-17.2), pz(0));
  g.lineTo(px(17.2), pz(0));
  g.stroke();
  g.setLineDash([]);
  // Thin zone edge lines.
  g.strokeStyle = 'rgba(226,214,186,0.2)';
  g.lineWidth = m(0.1);
  const borders: Array<[number, number, number, number]> = [
    [-18, -36, -18, 22],
    [-38, 22, -18, 22],
    [18, -36, 18, -8],
    [18, -8, 38, -8],
    [16, 10, 16, 36],
    [16, 10, 38, 10],
  ];
  for (const [x1, z1, x2, z2] of borders) {
    g.beginPath();
    g.moveTo(px(x1), pz(z1));
    g.lineTo(px(x2), pz(z2));
    g.stroke();
  }
  // Stencil labels.
  const label = (text: string, x: number, z: number, hM: number, alpha = 0.42): void => {
    g.save();
    g.translate(px(x), pz(z));
    g.font = `900 ${Math.round(m(hM) * 1.18)}px Arial, sans-serif`;
    g.textAlign = 'center';
    g.textBaseline = 'middle';
    g.fillStyle = `rgba(228,216,190,${alpha})`;
    g.fillText(text, 0, 0);
    g.restore();
  };
  label('DEPOT 07', 0, 21.5, 1.5, 0.3);
  label('BAY 1', -23.2, -27.4, 1.0, 0.4);
  label('BAY 2', -23.2, -7.4, 1.0, 0.4);
  label('BAY 3', -23.2, 10.6, 1.0, 0.4);
  label('REACTOR', 27.5, 32.4, 1.2, 0.42);
  label('OLD BAY', 28.5, -9.7, 0.95, 0.42);
  // Hazard bands across wide gate openings.
  for (const gate of RAID_GATES) {
    const halfW = gate.width / 2;
    g.save();
    g.beginPath();
    if (gate.along === 'x') g.rect(px(gate.x - halfW), pz(gate.z - 0.55), m(gate.width), m(1.1));
    else g.rect(px(gate.x - 0.55), pz(gate.z - halfW), m(1.1), m(gate.width));
    g.clip();
    g.fillStyle = 'rgba(224,170,28,0.5)';
    g.fillRect(0, 0, S, S);
    g.fillStyle = 'rgba(16,16,18,0.56)';
    const step = Math.max(4, Math.round(m(0.7)));
    const half = Math.max(2, Math.round(step / 2));
    for (let i = -S; i < S * 2; i += step) {
      g.beginPath();
      g.moveTo(i, 0);
      g.lineTo(i + half, 0);
      g.lineTo(i + half + S, S);
      g.lineTo(i + S, S);
      g.closePath();
      g.fill();
    }
    g.restore();
  }
  // Reactor caution ring.
  const rx = px(RAID_REACTOR.x);
  const rz = pz(RAID_REACTOR.z);
  g.strokeStyle = 'rgba(224,170,28,0.36)';
  g.lineWidth = m(0.2);
  for (const r of [5.2, 6.2]) {
    g.beginPath();
    g.arc(rx, rz, m(r), 0, Math.PI * 2);
    g.stroke();
  }
  g.strokeStyle = 'rgba(16,16,18,0.36)';
  g.lineWidth = m(0.14);
  for (let a = 0; a < 48; a++) {
    g.beginPath();
    g.arc(rx, rz, m(5.7), (a / 48) * Math.PI * 2, ((a + 0.5) / 48) * Math.PI * 2);
    g.stroke();
  }
  g.strokeStyle = 'rgba(224,170,28,0.32)';
  g.lineWidth = m(0.12);
  for (let a = 0; a < 24; a++) {
    const t = (a / 24) * Math.PI * 2;
    g.beginPath();
    g.moveTo(rx + Math.cos(t) * m(5.2), rz + Math.sin(t) * m(5.2));
    g.lineTo(rx + Math.cos(t) * m(6.2), rz + Math.sin(t) * m(6.2));
    g.stroke();
  }
  // Approach chevrons that point to each exit.
  g.lineWidth = m(0.22);
  g.lineJoin = 'miter';
  for (const e of RAID_EXITS) {
    g.strokeStyle = 'rgba(140,230,170,0.34)';
    const dir = e.z > 0 ? 1 : -1;
    for (let c = 0; c < 2; c++) {
      const zz = e.z - dir * (4.2 + c * 1.1);
      g.beginPath();
      g.moveTo(px(e.x - 1.1), pz(zz - dir * 0.8));
      g.lineTo(px(e.x), pz(zz + dir * 0.4));
      g.lineTo(px(e.x + 1.1), pz(zz - dir * 0.8));
      g.stroke();
    }
  }
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.wrapS = THREE.ClampToEdgeWrapping;
  tex.wrapT = THREE.ClampToEdgeWrapping;
  tex.anisotropy = 8;
  return tex;
}

// Flat polygon in the XZ plane from world [x, z] points.
export function flatPolygon(points: Array<[number, number]>, material: THREE.Material, y: number): THREE.Mesh {
  const shape = new THREE.Shape(points.map(([x, z]) => new THREE.Vector2(x, -z)));
  const geo = new THREE.ShapeGeometry(shape);
  geo.rotateX(-Math.PI / 2);
  const mesh = new THREE.Mesh(geo, material);
  mesh.position.y = y;
  return mesh;
}
