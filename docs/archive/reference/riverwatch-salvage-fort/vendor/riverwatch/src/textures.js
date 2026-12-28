import * as THREE from "three";

/** Deterministic PRNG so the yard looks the same on every load. */
export function seeded(seed) {
  let s = seed >>> 0;
  return () => {
    s = (s + 0x6d2b79f5) >>> 0;
    let t = s;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

function surface(size) {
  const canvas = document.createElement("canvas");
  canvas.width = size;
  canvas.height = size;
  return [canvas, canvas.getContext("2d")];
}

function finish(canvas, repeat) {
  const tex = new THREE.CanvasTexture(canvas);
  tex.wrapS = tex.wrapT = THREE.RepeatWrapping;
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.anisotropy = 8;
  if (repeat) tex.repeat.set(repeat, repeat);
  return tex;
}

const BLOOM = ["#7a5a44", "#5f5448", "#8d7a63", "#4a3f35", "#a08466"];

/**
 * Chain-link mesh: open diamonds on a transparent canvas, so a fence panel
 * shows the yard through the holes instead of a grey wall.
 */
export function chainlinkTexture() {
  const [canvas, g] = surface(128);
  g.clearRect(0, 0, 128, 128);
  g.strokeStyle = "rgba(196, 201, 197, 0.95)";
  g.lineWidth = 1.7;
  for (let i = -128; i <= 256; i += 20) {
    g.beginPath();
    g.moveTo(i, 0);
    g.lineTo(i + 128, 128);
    g.stroke();
    g.beginPath();
    g.moveTo(i, 128);
    g.lineTo(i + 128, 0);
    g.stroke();
  }
  // a little rust where the wire has stood in the weather
  g.globalAlpha = 0.5;
  g.strokeStyle = "#8a6446";
  g.lineWidth = 1.2;
  for (let i = 0; i < 26; i++) {
    const x = (i * 37) % 128;
    const y = (i * 61) % 128;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + 22, y + 22);
    g.stroke();
  }
  g.globalAlpha = 1;
  return finish(canvas);
}

/** Scrap metal: painted sheet gone patchy, pitted, streaked with rust. */
export function metalTexture(seed = 7) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;

  g.fillStyle = "#cdc7bc";
  g.fillRect(0, 0, S, S);

  for (let i = 0; i < 90; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 24 + rnd() * 120;
    const grd = g.createRadialGradient(x, y, 0, x, y, r);
    grd.addColorStop(0, BLOOM[i % BLOOM.length]);
    grd.addColorStop(0.65, "rgba(90, 74, 58, 0.35)");
    grd.addColorStop(1, "rgba(0,0,0,0)");
    g.globalAlpha = 0.14 + rnd() * 0.2;
    g.fillStyle = grd;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  // rust runs down the panels
  for (let i = 0; i < 130; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const len = 20 + rnd() * 150;
    const grd = g.createLinearGradient(x, y, x, y + len);
    grd.addColorStop(0, "rgba(74, 55, 40, 0.5)");
    grd.addColorStop(1, "rgba(74, 55, 40, 0)");
    g.strokeStyle = grd;
    g.lineWidth = 0.6 + rnd() * 2.4;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + (rnd() - 0.5) * 6, y + len);
    g.stroke();
  }

  // bare-metal scratches
  for (let i = 0; i < 220; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const a = rnd() * Math.PI;
    const len = 4 + rnd() * 34;
    g.strokeStyle = rnd() < 0.5 ? "rgba(232, 228, 218, 0.5)" : "rgba(52, 46, 40, 0.4)";
    g.lineWidth = rnd() < 0.85 ? 0.7 : 1.6;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + Math.cos(a) * len, y + Math.sin(a) * len);
    g.stroke();
  }

  // pitting
  for (let i = 0; i < 9000; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 0.3 + rnd() * 1.5;
    g.fillStyle = rnd() < 0.6 ? "rgba(40, 34, 28, 0.22)" : "rgba(236, 232, 224, 0.2)";
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }

  return finish(canvas, 1);
}

/**
 * Fine grit for the open ground: no blotches at all, so a hundreds-of-metres
 * plane tiled at a few metres never shows where one tile ends.
 */
export function gritTexture(seed = 31, repeat = 1) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;

  g.fillStyle = "#d8d0c1";
  g.fillRect(0, 0, S, S);

  for (let i = 0; i < 22000; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 0.3 + rnd() * 1.1;
    const v = 150 + Math.floor(rnd() * 90);
    g.fillStyle = `rgba(${v + 8}, ${v}, ${v - 16}, ${0.08 + rnd() * 0.2})`;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }

  return finish(canvas, repeat);
}

/** Overcast late-afternoon sky for the background plane. */
export function skyTexture() {
  const canvas = document.createElement("canvas");
  canvas.width = 16;
  canvas.height = 512;
  const g = canvas.getContext("2d");
  const grd = g.createLinearGradient(0, 0, 0, 512);
  grd.addColorStop(0, "#5f707c");
  grd.addColorStop(0.34, "#8d99a0");
  grd.addColorStop(0.6, "#b9b6ac");
  grd.addColorStop(0.8, "#cbc2b0");
  grd.addColorStop(1, "#8e8375");
  g.fillStyle = grd;
  g.fillRect(0, 0, 16, 512);
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}
