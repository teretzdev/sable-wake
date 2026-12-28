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

const RUST = ["#6f5a46", "#7d6750", "#5c4c3d", "#8f7c63", "#4f463c", "#9a7a55"];
const BLOOM = ["#7a5a44", "#5f5448", "#8d7a63", "#4a3f35", "#a08466"];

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
 * Yard dirt. Deliberately low contrast: the plane is hundreds of metres wide
 * and repeated, so big blotches or heavy tyre marks read as a quilt.
 */
export function dirtTexture(seed = 3, repeat = 1, wet = false) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(1024);
  const S = 1024;

  g.fillStyle = wet ? "#6d6152" : "#877963";
  g.fillRect(0, 0, S, S);

  const tones = ["#7e7159", "#8f8168", "#796c55", "#948770", "#726652"];

  for (let i = 0; i < 280; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 40 + rnd() * 190;
    const grd = g.createRadialGradient(x, y, 0, x, y, r);
    grd.addColorStop(0, tones[i % tones.length]);
    grd.addColorStop(1, "rgba(0,0,0,0)");
    g.globalAlpha = 0.05 + rnd() * 0.07;
    g.fillStyle = grd;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  // a few oil soaks, small and soft
  for (let i = 0; i < 7; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 12 + rnd() * 32;
    const grd = g.createRadialGradient(x, y, 0, x, y, r);
    grd.addColorStop(0, "rgba(32, 27, 22, 0.3)");
    grd.addColorStop(0.7, "rgba(40, 34, 27, 0.12)");
    grd.addColorStop(1, "rgba(0,0,0,0)");
    g.fillStyle = grd;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }

  // gravel: fine, low contrast grit
  for (let i = 0; i < 15000; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 0.35 + rnd() * 1.4;
    const v = 100 + Math.floor(rnd() * 55);
    g.fillStyle = `rgba(${v + 12}, ${v + 4}, ${v - 12}, ${0.06 + rnd() * 0.18})`;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }

  return finish(canvas, repeat);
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

/**
 * Faded striped canvas for awnings and the funhouse roof. The stripes run
 * across the weave, then get sun-bleached in patches and torn in places, so a
 * row of stalls never reads as one clean sheet.
 */
export function awningTexture(seed = 5) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const stripe = 38;
  // one dark dyed stripe against one bleached ground, so the canvas reads as
  // painted cloth at a distance instead of as one pale sheet
  const darks = ["#7a3226", "#2f3d3a", "#4e3550", "#6a3a24", "#294052"];
  const pales = ["#cdbb96", "#bcae8c", "#d4c4a2"];
  const a = darks[Math.floor(rnd() * darks.length)];
  const b = pales[Math.floor(rnd() * pales.length)];

  g.fillStyle = b;
  g.fillRect(0, 0, S, S);
  g.fillStyle = a;
  for (let x = 0; x < S; x += stripe * 2) g.fillRect(x, 0, stripe, S);

  // sun bleach: the top of a sheet fades faster than the hem
  const grd = g.createLinearGradient(0, 0, 0, S);
  grd.addColorStop(0, "rgba(236, 228, 206, 0.32)");
  grd.addColorStop(1, "rgba(40, 34, 26, 0.28)");
  g.fillStyle = grd;
  g.fillRect(0, 0, S, S);

  // weave, then grime and a few tears
  for (let i = 0; i < 9000; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    g.fillStyle = rnd() < 0.5 ? "rgba(255,255,255,0.05)" : "rgba(0,0,0,0.06)";
    g.fillRect(x, y, 1, 1);
  }
  for (let i = 0; i < 26; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 8 + rnd() * 46;
    const grd2 = g.createRadialGradient(x, y, 0, x, y, r);
    grd2.addColorStop(0, "rgba(52, 40, 28, 0.3)");
    grd2.addColorStop(1, "rgba(0,0,0,0)");
    g.fillStyle = grd2;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }
  for (let i = 0; i < 7; i++) {
    g.fillStyle = "rgba(24, 20, 16, 0.55)";
    const x = rnd() * S;
    const y = rnd() * S;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + 6 + rnd() * 22, y + 4 + rnd() * 10);
    g.lineTo(x + rnd() * 10, y + 14 + rnd() * 26);
    g.fill();
  }

  return finish(canvas, 1);
}

/** Rough sawn boards: grain, knots, dark joints and nail heads. */
export function plankTexture(seed = 17) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const board = 64;

  g.fillStyle = "#9b8a70";
  g.fillRect(0, 0, S, S);

  for (let x = 0; x < S; x += board) {
    const v = 74 + Math.floor(rnd() * 40);
    g.fillStyle = `rgb(${v + 62}, ${v + 46}, ${v + 22})`;
    g.fillRect(x + 2, 0, board - 4, S);
    // grain
    for (let i = 0; i < 26; i++) {
      const gx = x + 4 + rnd() * (board - 8);
      g.strokeStyle = `rgba(58, 44, 28, ${0.05 + rnd() * 0.16})`;
      g.lineWidth = 0.6 + rnd() * 1.2;
      g.beginPath();
      g.moveTo(gx, 0);
      for (let y = 0; y <= S; y += 32) g.lineTo(gx + Math.sin(y * 0.02 + i) * 2.4, y);
      g.stroke();
    }
    // nails
    for (const y of [18, S - 18]) {
      g.fillStyle = "rgba(42, 34, 26, 0.7)";
      g.beginPath();
      g.arc(x + board / 2 + (rnd() - 0.5) * 8, y, 2.2, 0, Math.PI * 2);
      g.fill();
    }
    // joint shadow
    g.fillStyle = "rgba(24, 18, 12, 0.55)";
    g.fillRect(x, 0, 2.5, S);
  }

  return finish(canvas, 1);
}

/**
 * Blacklight paint on board: black ground, twisted neon swirls, stars and
 * zigzags. Unlit, so it stays bright in the shade exactly like UV paint does.
 */
export function blacklightTexture(seed = 9) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const neon = ["#ff2fb4", "#22e6ff", "#9dff3d", "#ffb02e", "#b46bff"];

  // a deep indigo ground, not black: painted board still catches a little light
  g.fillStyle = "#170a2c";
  g.fillRect(0, 0, S, S);
  for (let i = 0; i < 60; i++) {
    g.fillStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.05 + rnd() * 0.09;
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 20 + rnd() * 90, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  // big spirals and swooshes
  for (let i = 0; i < 9; i++) {
    const cx = rnd() * S;
    const cy = rnd() * S;
    const turns = 1.4 + rnd() * 2.2;
    const rad = 26 + rnd() * 110;
    g.strokeStyle = neon[Math.floor(rnd() * neon.length)];
    g.lineWidth = 4 + rnd() * 8;
    g.beginPath();
    for (let t = 0; t <= 1.0001; t += 0.02) {
      const a = t * turns * Math.PI * 2;
      const r = rad * (1 - t * 0.82);
      const x = cx + Math.cos(a) * r;
      const y = cy + Math.sin(a) * r;
      if (t === 0) g.moveTo(x, y);
      else g.lineTo(x, y);
    }
    g.stroke();
  }

  // lightning zigzags
  for (let i = 0; i < 14; i++) {
    g.strokeStyle = neon[Math.floor(rnd() * neon.length)];
    g.lineWidth = 2.5 + rnd() * 5;
    let x = rnd() * S;
    let y = rnd() * S;
    g.beginPath();
    g.moveTo(x, y);
    for (let k = 0; k < 5; k++) {
      x += (rnd() - 0.5) * 90;
      y += 20 + rnd() * 50;
      g.lineTo(x, y);
    }
    g.stroke();
  }

  // stars and dots
  for (let i = 0; i < 130; i++) {
    g.fillStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.35 + rnd() * 0.6;
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 0.8 + rnd() * 2.6;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  // drips of paint running off the swirls
  for (let i = 0; i < 18; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    g.strokeStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.5;
    g.lineWidth = 1.4;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x, y + 10 + rnd() * 46);
    g.stroke();
  }
  g.globalAlpha = 1;

  return finish(canvas, 1);
}

/**
 * Circus paint: bold candy stripes in magenta, cream, teal and yellow, then
 * scuffed and grubby at the hem. Used on the Crooked House walls and the
 * midway roofs, so the funhouse territory reads as painted fairground board
 * and not as bare timber.
 */
export function circusTexture(seed = 13) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const band = 64;
  const colours = ["#e0397e", "#f4e7c4", "#28b6b2", "#f2c33f"];

  for (let i = 0; i < S / band; i++) {
    g.fillStyle = colours[i % colours.length];
    g.fillRect(i * band, 0, band, S);
  }

  // a pale pin stripe down the middle of every band, like signwriter's tape
  g.strokeStyle = "rgba(250, 244, 226, 0.5)";
  g.lineWidth = 2;
  for (let i = 0; i < S / band; i++) {
    g.beginPath();
    g.moveTo(i * band + band / 2, 0);
    g.lineTo(i * band + band / 2, S);
    g.stroke();
  }

  // paint wear: chips down to primer, and grime along the bottom edge
  for (let i = 0; i < 220; i++) {
    g.fillStyle = rnd() < 0.6 ? "rgba(120, 108, 92, 0.55)" : "rgba(236, 230, 214, 0.35)";
    const x = rnd() * S;
    const y = rnd() * S;
    g.beginPath();
    g.arc(x, y, 0.8 + rnd() * 4.2, 0, Math.PI * 2);
    g.fill();
  }
  const grd = g.createLinearGradient(0, S * 0.55, 0, S);
  grd.addColorStop(0, "rgba(30, 24, 18, 0)");
  grd.addColorStop(1, "rgba(30, 24, 18, 0.38)");
  g.fillStyle = grd;
  g.fillRect(0, 0, S, S);

  return finish(canvas, 1);
}

/** Harlequin diamonds: two candy tones on a cream ground, chipped and dusty. */
export function harlequinTexture(seed = 17) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const cell = 128;

  g.fillStyle = "#f2e6c8";
  g.fillRect(0, 0, S, S);

  // half-drop diamond grid in two tones
  for (let row = 0; row < S / cell + 2; row++) {
    for (let col = 0; col < S / cell + 2; col++) {
      const cx = col * cell + (row % 2 ? cell / 2 : 0);
      const cy = row * (cell / 2);
      g.fillStyle = (row + col) % 2 ? "#d93470" : "#25a8a6";
      g.beginPath();
      g.moveTo(cx, cy - cell / 2);
      g.lineTo(cx + cell / 2, cy);
      g.lineTo(cx, cy + cell / 2);
      g.lineTo(cx - cell / 2, cy);
      g.closePath();
      g.fill();
    }
  }

  for (let i = 0; i < 260; i++) {
    g.fillStyle = rnd() < 0.55 ? "rgba(120, 108, 92, 0.5)" : "rgba(244, 238, 222, 0.3)";
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 0.7 + rnd() * 3.6, 0, Math.PI * 2);
    g.fill();
  }

  return finish(canvas, 1);
}

/**
 * A blacklit clown face, painted in UV colours on black board: bone plate,
 * hollow sockets with a pin of cyan light, angry brows, paint running down the
 * cheeks and a wide grin with fangs. Unlit, so it burns in the shade the way
 * blacklight paint does.
 */
export function clownFaceTexture(seed = 21) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const neon = ["#ff2fb4", "#22e6ff", "#9dff3d", "#ffb02e", "#b46bff"];
  const cx = S / 2;
  const cy = S * 0.53;

  // deep UV ground, with a haze of paint round the face
  g.fillStyle = "#120720";
  g.fillRect(0, 0, S, S);
  for (let i = 0; i < 34; i++) {
    g.fillStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.05 + rnd() * 0.07;
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 30 + rnd() * 110, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  // the bone plate of the face, wider at the jaw than a real head
  g.fillStyle = "#efe6ff";
  g.beginPath();
  g.ellipse(cx, cy, 166, 206, 0, 0, Math.PI * 2);
  g.fill();
  // a shadow of violet under the brow and round the jaw
  const shade = g.createRadialGradient(cx, cy - 30, 40, cx, cy, 210);
  shade.addColorStop(0, "rgba(180, 107, 255, 0)");
  shade.addColorStop(0.72, "rgba(150, 80, 230, 0.18)");
  shade.addColorStop(1, "rgba(60, 20, 120, 0.5)");
  g.fillStyle = shade;
  g.beginPath();
  g.ellipse(cx, cy, 166, 206, 0, 0, Math.PI * 2);
  g.fill();

  // hair: two ragged sprays of paint either side of the head
  for (let i = 0; i < 22; i++) {
    const sd = i % 2 ? 1 : -1;
    const a = -0.9 + rnd() * 1.8;
    const rad = 150 + rnd() * 30;
    g.strokeStyle = neon[Math.floor(rnd() * neon.length)];
    g.lineWidth = 5 + rnd() * 8;
    g.beginPath();
    g.moveTo(cx + sd * rad * 0.9, cy + Math.sin(a) * 40);
    g.lineTo(cx + sd * (rad + 40 + rnd() * 40), cy - 60 + rnd() * 140);
    g.stroke();
  }

  // hollow sockets: black, ringed in pink, with a small cyan light inside
  for (const sd of [-1, 1]) {
    const ex = cx + sd * 66;
    const ey = cy - 34;
    g.fillStyle = "#0b0313";
    g.beginPath();
    g.ellipse(ex, ey, 48, 56, sd * 0.12, 0, Math.PI * 2);
    g.fill();
    g.strokeStyle = "#ff2fb4";
    g.lineWidth = 6;
    g.stroke();
    const glow = g.createRadialGradient(ex + sd * 4, ey + 6, 1, ex + sd * 4, ey + 6, 22);
    glow.addColorStop(0, "#b9fbff");
    glow.addColorStop(0.45, "#22e6ff");
    glow.addColorStop(1, "rgba(34, 230, 255, 0)");
    g.fillStyle = glow;
    g.beginPath();
    g.arc(ex + sd * 4, ey + 6, 22, 0, Math.PI * 2);
    g.fill();
    // the brow, dragged down and in
    g.strokeStyle = "#9dff3d";
    g.lineWidth = 13;
    g.beginPath();
    g.moveTo(ex + sd * 54, ey - 76);
    g.lineTo(ex - sd * 30, ey - 40);
    g.stroke();
    // paint running out of the socket, down the cheek
    g.strokeStyle = "#ff2fb4";
    g.lineWidth = 7;
    g.beginPath();
    g.moveTo(ex, ey + 52);
    g.lineTo(ex + sd * 6, ey + 104 + rnd() * 40);
    g.stroke();
    g.beginPath();
    g.arc(ex + sd * 6, ey + 112 + rnd() * 30, 5, 0, Math.PI * 2);
    g.fillStyle = "#ff2fb4";
    g.fill();
  }

  // nose: a fat ball of orange light
  const nose = g.createRadialGradient(cx - 6, cy + 34, 2, cx, cy + 40, 34);
  nose.addColorStop(0, "#ffe6c2");
  nose.addColorStop(0.5, "#ffb02e");
  nose.addColorStop(1, "rgba(255, 122, 46, 0)");
  g.fillStyle = nose;
  g.beginPath();
  g.arc(cx, cy + 40, 32, 0, Math.PI * 2);
  g.fill();

  // the grin: a wide dark mouth with a zigzag of teeth
  g.fillStyle = "#0b0313";
  g.beginPath();
  g.moveTo(cx - 118, cy + 82);
  g.quadraticCurveTo(cx, cy + 168, cx + 118, cy + 82);
  g.quadraticCurveTo(cx, cy + 126, cx - 118, cy + 82);
  g.fill();
  g.strokeStyle = "#ff2fb4";
  g.lineWidth = 7;
  g.stroke();
  g.fillStyle = "#f3eaff";
  for (let i = 0; i < 7; i++) {
    const t = i / 6;
    const x0 = cx - 96 + t * 192;
    const drop = Math.sin(t * Math.PI) * 46;
    g.beginPath();
    g.moveTo(x0 - 11, cy + 90);
    g.lineTo(x0 + 11, cy + 90);
    g.lineTo(x0, cy + 108 + drop);
    g.fill();
  }

  // stars and drips over the whole board
  for (let i = 0; i < 80; i++) {
    g.fillStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.4 + rnd() * 0.55;
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 0.9 + rnd() * 2.4, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  return finish(canvas, 1);
}

/**
 * Bone on black: a blacklit skull board with splashes of UV paint, for the far
 * end of the crooked alley. Unlit, like all the blacklight paint here.
 */
export function spookyTexture(seed = 23) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const neon = ["#ff2fb4", "#22e6ff", "#9dff3d", "#ffb02e", "#b46bff"];

  g.fillStyle = "#0f0619";
  g.fillRect(0, 0, S, S);

  // thrown splashes of paint
  for (let i = 0; i < 26; i++) {
    g.fillStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.12 + rnd() * 0.16;
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 20 + rnd() * 90, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  // three skulls, the middle one the largest
  const skulls = [
    { x: S * 0.29, y: S * 0.36, r: 56 },
    { x: S * 0.7, y: S * 0.3, r: 46 },
    { x: S * 0.52, y: S * 0.7, r: 74 },
  ];
  for (const sk of skulls) {
    g.fillStyle = "#efe6ff";
    g.beginPath();
    g.ellipse(sk.x, sk.y, sk.r * 0.92, sk.r, 0, 0, Math.PI * 2);
    g.fill();
    // jaw
    g.fillRect(sk.x - sk.r * 0.5, sk.y + sk.r * 0.55, sk.r, sk.r * 0.55);
    g.fillStyle = "#0b0313";
    for (const sd of [-1, 1]) {
      g.beginPath();
      g.ellipse(sk.x + sd * sk.r * 0.42, sk.y - sk.r * 0.05, sk.r * 0.26, sk.r * 0.3, 0, 0, Math.PI * 2);
      g.fill();
    }
    g.beginPath();
    g.moveTo(sk.x, sk.y + sk.r * 0.16);
    g.lineTo(sk.x - sk.r * 0.14, sk.y + sk.r * 0.45);
    g.lineTo(sk.x + sk.r * 0.14, sk.y + sk.r * 0.45);
    g.fill();
    // teeth
    g.strokeStyle = "#0b0313";
    g.lineWidth = 4;
    for (let i = 0; i < 5; i++) {
      const tx = sk.x - sk.r * 0.42 + (i / 4) * sk.r * 0.84;
      g.beginPath();
      g.moveTo(tx, sk.y + sk.r * 0.66);
      g.lineTo(tx, sk.y + sk.r * 1.02);
      g.stroke();
    }
    // a glow of cyan round the sockets
    g.strokeStyle = "#22e6ff";
    g.lineWidth = 3;
    for (const sd of [-1, 1]) {
      g.beginPath();
      g.ellipse(sk.x + sd * sk.r * 0.42, sk.y - sk.r * 0.05, sk.r * 0.26, sk.r * 0.3, 0, 0, Math.PI * 2);
      g.stroke();
    }
  }

  // drips of paint and a few stars
  for (let i = 0; i < 26; i++) {
    const x = rnd() * S;
    const y = rnd() * S * 0.8;
    g.strokeStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.45;
    g.lineWidth = 1.5 + rnd() * 2.5;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + (rnd() - 0.5) * 6, y + 14 + rnd() * 60);
    g.stroke();
  }
  g.globalAlpha = 1;
  for (let i = 0; i < 90; i++) {
    g.fillStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.3 + rnd() * 0.5;
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 0.8 + rnd() * 2, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  return finish(canvas, 1);
}

/**
 * A klown poster: a huge pale face on a black ground, with a tall striped hat,
 * small black eyes and a wide dark-red grin full of big teeth, lit by rays of
 * UV paint. Painted for blacklight, so it is used unlit.
 */
export function klownTexture(seed = 29) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const cx = S / 2;
  const cy = S * 0.56;
  const neon = ["#ff2fb4", "#22e6ff", "#9dff3d", "#ffb02e", "#b46bff"];

  g.fillStyle = "#08030f";
  g.fillRect(0, 0, S, S);

  // rays of paint out from behind the head
  for (let i = 0; i < 26; i++) {
    const a = (i / 26) * Math.PI * 2;
    g.strokeStyle = neon[i % neon.length];
    g.globalAlpha = 0.16 + rnd() * 0.2;
    g.lineWidth = 6 + rnd() * 16;
    g.beginPath();
    g.moveTo(cx + Math.cos(a) * 70, cy + Math.sin(a) * 70);
    g.lineTo(cx + Math.cos(a) * 320, cy + Math.sin(a) * 320);
    g.stroke();
  }
  g.globalAlpha = 1;

  // the hat: a tall cone of stripes, leaning a little
  g.save();
  g.translate(cx + 10, cy - 150);
  g.rotate(0.12);
  for (let i = 0; i < 7; i++) {
    g.fillStyle = i % 2 ? "#d8cbb0" : "#5a0f1e";
    g.beginPath();
    g.moveTo(-96 + i * 27, 0);
    g.lineTo(-96 + (i + 1) * 27, 0);
    g.lineTo(-14 + (i + 1) * 4, -230);
    g.lineTo(-14 + i * 4, -230);
    g.fill();
  }
  g.fillStyle = "#ff2fb4";
  g.beginPath();
  g.arc(-10, -236, 16, 0, Math.PI * 2);
  g.fill();
  g.restore();

  // the face: a long pale oval with a heavy jaw
  g.fillStyle = "#e9e2f2";
  g.beginPath();
  g.ellipse(cx, cy, 132, 168, 0, 0, Math.PI * 2);
  g.fill();
  const shade = g.createRadialGradient(cx, cy - 40, 30, cx, cy, 180);
  shade.addColorStop(0, "rgba(180, 107, 255, 0)");
  shade.addColorStop(1, "rgba(40, 10, 70, 0.55)");
  g.fillStyle = shade;
  g.beginPath();
  g.ellipse(cx, cy, 132, 168, 0, 0, Math.PI * 2);
  g.fill();

  // small black eyes with a green pin of light
  for (const sd of [-1, 1]) {
    g.fillStyle = "#05020a";
    g.beginPath();
    g.ellipse(cx + sd * 52, cy - 34, 26, 34, sd * 0.2, 0, Math.PI * 2);
    g.fill();
    g.fillStyle = "#9dff3d";
    g.beginPath();
    g.arc(cx + sd * 52 + sd * 4, cy - 30, 7, 0, Math.PI * 2);
    g.fill();
  }

  // the grin: a wide dark-red mouth, then big square teeth
  g.fillStyle = "#3d0713";
  g.beginPath();
  g.moveTo(cx - 116, cy + 44);
  g.quadraticCurveTo(cx, cy + 186, cx + 116, cy + 44);
  g.quadraticCurveTo(cx, cy + 96, cx - 116, cy + 44);
  g.fill();
  g.strokeStyle = "#ff2fb4";
  g.lineWidth = 6;
  g.stroke();
  g.fillStyle = "#f6f0ff";
  for (let i = 0; i < 9; i++) {
    const t = i / 8;
    const x0 = cx - 100 + t * 200;
    const drop = Math.sin(t * Math.PI) * 52;
    g.beginPath();
    g.moveTo(x0 - 12, cy + 52);
    g.lineTo(x0 + 12, cy + 52);
    g.lineTo(x0, cy + 74 + drop);
    g.fill();
  }

  // paint running off the jaw, and stars over the board
  for (let i = 0; i < 16; i++) {
    const x = cx - 110 + rnd() * 220;
    g.strokeStyle = neon[i % neon.length];
    g.globalAlpha = 0.5;
    g.lineWidth = 2 + rnd() * 3;
    g.beginPath();
    g.moveTo(x, cy + 120);
    g.lineTo(x + (rnd() - 0.5) * 8, cy + 160 + rnd() * 70);
    g.stroke();
  }
  g.globalAlpha = 1;
  for (let i = 0; i < 70; i++) {
    g.fillStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.35 + rnd() * 0.5;
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 0.9 + rnd() * 2.2, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  return finish(canvas, 1);
}

/**
 * Klown costume cloth: bold vertical stripes in deep red, bone and violet,
 * grubby and stitched. Dark enough that a suit reads as black under a
 * blacklight, with only the paint on it bright.
 */
export function klownSuitTexture(seed = 31) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const band = 42;
  const colours = ["#4a0c1a", "#c9bda4", "#2a1038", "#6d1226", "#1a0c24"];

  for (let i = 0; i < S / band + 1; i++) {
    g.fillStyle = colours[i % colours.length];
    g.fillRect(i * band, 0, band, S);
  }

  // weave and grime
  for (let i = 0; i < 9000; i++) {
    g.fillStyle = rnd() < 0.5 ? "rgba(255,255,255,0.04)" : "rgba(0,0,0,0.09)";
    g.fillRect(rnd() * S, rnd() * S, 1, 1);
  }
  for (let i = 0; i < 22; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 10 + rnd() * 40;
    const grd = g.createRadialGradient(x, y, 0, x, y, r);
    grd.addColorStop(0, "rgba(18, 10, 8, 0.4)");
    grd.addColorStop(1, "rgba(0,0,0,0)");
    g.fillStyle = grd;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }
  // stitches down a seam
  g.strokeStyle = "rgba(240, 232, 214, 0.5)";
  g.lineWidth = 2;
  for (let y = 0; y < S; y += 18) {
    g.beginPath();
    g.moveTo(S * 0.5 - 6, y);
    g.lineTo(S * 0.5 + 6, y + 9);
    g.stroke();
  }

  return finish(canvas, 1);
}

/**
 * A cotton-candy cocoon: pink and violet spun sugar over a dark ground, with
 * a few dark strands. Unlit, so a cocoon glows in the dark like the ones in
 * the film.
 */
export function cocoonTexture(seed = 37) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(256);
  const S = 256;
  const pinks = ["#ff8fd0", "#ffc2e8", "#d06bff", "#ff5fb0", "#b46bff"];

  g.fillStyle = "#1a0a1e";
  g.fillRect(0, 0, S, S);

  // spun sugar: many soft arcs of pink over each other
  for (let i = 0; i < 220; i++) {
    g.strokeStyle = pinks[Math.floor(rnd() * pinks.length)];
    g.globalAlpha = 0.12 + rnd() * 0.3;
    g.lineWidth = 1 + rnd() * 5;
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 8 + rnd() * 46;
    const a0 = rnd() * Math.PI * 2;
    g.beginPath();
    g.arc(x, y, r, a0, a0 + 1.2 + rnd() * 2.4);
    g.stroke();
  }
  g.globalAlpha = 1;

  // a few dark strands through the sugar
  for (let i = 0; i < 26; i++) {
    g.strokeStyle = "rgba(20, 8, 24, 0.5)";
    g.lineWidth = 1 + rnd() * 2;
    const x = rnd() * S;
    const y = rnd() * S;
    g.beginPath();
    g.moveTo(x, y);
    g.quadraticCurveTo(x + (rnd() - 0.5) * 60, y + 20, x + (rnd() - 0.5) * 90, y + 40 + rnd() * 40);
    g.stroke();
  }

  return finish(canvas, 1);
}

/**
 * Black harlequin: the Crooked House front repainted for blacklight. A near
 * black ground with diamonds drawn in neon paint, so the house reads as dark
 * board with glowing checks instead of bright candy.
 */
export function darkHarlequinTexture(seed = 41) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const cell = 128;

  g.fillStyle = "#0a0514";
  g.fillRect(0, 0, S, S);

  for (let row = 0; row < S / cell + 2; row++) {
    for (let col = 0; col < S / cell + 2; col++) {
      const cx = col * cell + (row % 2 ? cell / 2 : 0);
      const cy = row * (cell / 2);
      const lit = (row + col) % 2 === 0;
      g.fillStyle = lit ? "rgba(70, 20, 110, 0.55)" : "rgba(16, 8, 30, 0.9)";
      g.beginPath();
      g.moveTo(cx, cy - cell / 2);
      g.lineTo(cx + cell / 2, cy);
      g.lineTo(cx, cy + cell / 2);
      g.lineTo(cx - cell / 2, cy);
      g.closePath();
      g.fill();
      g.strokeStyle = lit ? "#ff2fb4" : "#22e6ff";
      g.globalAlpha = 0.75;
      g.lineWidth = 3;
      g.stroke();
      g.globalAlpha = 1;
    }
  }

  // paint thrown over the checks, and a few drips
  for (let i = 0; i < 40; i++) {
    g.fillStyle = ["#ff2fb4", "#22e6ff", "#9dff3d", "#b46bff"][i % 4];
    g.globalAlpha = 0.1 + rnd() * 0.16;
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 12 + rnd() * 60, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  return finish(canvas, 1);
}

/**
 * Neon tent cloth: bold stripes of magenta, cyan, lime and violet on near
 * black, with a bright pin line down every edge. Used on the big carnival
 * tents, so they read as a painted show tent and not as canvas.
 */
export function neonTentTexture(seed = 43) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const band = 58;
  const colours = ["#ff2fb4", "#150f22", "#22e6ff", "#2a0a3d", "#9dff3d", "#150f22", "#b46bff"];

  for (let i = 0; i < S / band + 1; i++) {
    g.fillStyle = colours[i % colours.length];
    g.fillRect(i * band, 0, band, S);
  }
  // pin lines down the stripe edges
  for (let i = 0; i < S / band + 1; i++) {
    g.fillStyle = i % 2 ? "rgba(255, 120, 220, 0.55)" : "rgba(120, 240, 255, 0.4)";
    g.fillRect(i * band, 0, 3, S);
  }
  // weave, grime and a few patches of bolt-on sheet
  for (let i = 0; i < 7000; i++) {
    g.fillStyle = rnd() < 0.5 ? "rgba(255,255,255,0.05)" : "rgba(0,0,0,0.08)";
    g.fillRect(rnd() * S, rnd() * S, 1, 1);
  }
  for (let i = 0; i < 12; i++) {
    g.fillStyle = "rgba(26, 22, 34, 0.7)";
    g.fillRect(rnd() * S, rnd() * S, 20 + rnd() * 60, 16 + rnd() * 40);
  }
  return finish(canvas, 1);
}

/**
 * A blacklight sign: big painted lettering with a bright rim on a black board,
 * and a simple icon beside it. Unlit in the scene, so it glows in the dark.
 */
export function signTexture({
  title = "FUNHOUSE",
  sub = "",
  colour = "#ff2fb4",
  icon = "arrow",
  seed = 51,
  wide = true,
} = {}) {
  const rnd = seeded(seed);
  const W = 512;
  const H = wide ? 256 : 512;
  const canvas = document.createElement("canvas");
  canvas.width = W;
  canvas.height = H;
  const g = canvas.getContext("2d");

  g.fillStyle = "#08030f";
  g.fillRect(0, 0, W, H);

  // a rim of paint round the board
  g.strokeStyle = colour;
  g.lineWidth = 8;
  g.strokeRect(10, 10, W - 20, H - 20);
  g.globalAlpha = 0.25;
  g.lineWidth = 22;
  g.strokeRect(10, 10, W - 20, H - 20);
  g.globalAlpha = 1;

  // the icon, drawn left of the words
  const ix = wide ? 96 : W / 2;
  const iy = wide ? H / 2 : 116;
  g.strokeStyle = colour;
  g.fillStyle = colour;
  g.lineWidth = 10;
  g.lineJoin = "round";
  if (icon === "arrow") {
    for (let k = 0; k < 2; k++) {
      g.beginPath();
      g.moveTo(ix - 46 + k * 44, iy - 44);
      g.lineTo(ix + k * 44, iy);
      g.lineTo(ix - 46 + k * 44, iy + 44);
      g.stroke();
    }
  } else if (icon === "skull") {
    g.beginPath();
    g.ellipse(ix, iy - 10, 42, 46, 0, 0, Math.PI * 2);
    g.fill();
    g.fillRect(ix - 26, iy + 26, 52, 30);
    g.fillStyle = "#08030f";
    for (const sd of [-1, 1]) {
      g.beginPath();
      g.ellipse(ix + sd * 17, iy - 12, 12, 15, 0, 0, Math.PI * 2);
      g.fill();
    }
    g.beginPath();
    g.moveTo(ix, iy + 6);
    g.lineTo(ix - 8, iy + 22);
    g.lineTo(ix + 8, iy + 22);
    g.fill();
  } else if (icon === "eye") {
    g.beginPath();
    g.moveTo(ix - 52, iy);
    g.quadraticCurveTo(ix, iy - 52, ix + 52, iy);
    g.quadraticCurveTo(ix, iy + 52, ix - 52, iy);
    g.stroke();
    g.beginPath();
    g.arc(ix, iy, 18, 0, Math.PI * 2);
    g.fill();
  } else if (icon === "hatchet") {
    g.lineWidth = 14;
    g.beginPath();
    g.moveTo(ix - 30, iy + 56);
    g.lineTo(ix + 18, iy - 52);
    g.stroke();
    g.beginPath();
    g.moveTo(ix + 14, iy - 60);
    g.lineTo(ix + 62, iy - 30);
    g.lineTo(ix + 18, iy - 8);
    g.closePath();
    g.fill();
  }

  // the words, glow first then the solid face. Long names shrink to fit, so a
  // name like HELTER SKELTER is never cut off at the edge of the board.
  const fit = wide ? 108 : 96;
  const tx = wide ? W / 2 + 40 : W / 2;
  const room = wide ? W - 300 : W - 56;
  g.textAlign = "center";
  g.textBaseline = "middle";
  let size = fit;
  g.font = `900 ${size}px Impact, "Arial Black", sans-serif`;
  while (size > 30 && g.measureText(title).width > room) {
    size -= 4;
    g.font = `900 ${size}px Impact, "Arial Black", sans-serif`;
  }
  g.shadowColor = colour;
  g.shadowBlur = 34;
  g.fillStyle = "#f7ecff";
  g.fillText(title, tx, wide ? (sub ? H * 0.44 : H * 0.52) : H * 0.52);
  g.shadowBlur = 0;
  g.lineWidth = 3;
  g.strokeStyle = colour;
  g.strokeText(title, tx, wide ? (sub ? H * 0.44 : H * 0.52) : H * 0.52);

  if (sub) {
    g.font = `700 ${wide ? 40 : 34}px Impact, "Arial Black", sans-serif`;
    g.fillStyle = colour;
    g.fillText(sub, tx, wide ? H * 0.76 : H * 0.72);
  }

  // drips and stars over the board
  for (let i = 0; i < 18; i++) {
    g.strokeStyle = colour;
    g.globalAlpha = 0.45;
    g.lineWidth = 2 + rnd() * 2;
    const x = rnd() * W;
    g.beginPath();
    g.moveTo(x, H - 24);
    g.lineTo(x + (rnd() - 0.5) * 5, H - 24 - 10 - rnd() * 26);
    g.stroke();
  }
  g.globalAlpha = 1;
  for (let i = 0; i < 50; i++) {
    g.fillStyle = colour;
    g.globalAlpha = 0.3 + rnd() * 0.45;
    g.beginPath();
    g.arc(rnd() * W, rnd() * H, 0.8 + rnd() * 2, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  return finish(canvas, 1);
}

/**
 * A fake front: painted board with neon windows, a door and a jagged skyline
 * painted on. Made for the free-standing walls of the carnival street.
 */
export function facadeTexture(seed = 57) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const neon = ["#ff2fb4", "#22e6ff", "#9dff3d", "#ffb02e", "#b46bff"];

  // weathered vertical boards under a dark wash
  g.fillStyle = "#1b1124";
  g.fillRect(0, 0, S, S);
  for (let x = 0; x < S; x += 36) {
    const v = 26 + Math.floor(rnd() * 26);
    g.fillStyle = `rgb(${v + 22}, ${v + 8}, ${v + 34})`;
    g.fillRect(x + 1, 0, 34, S);
    g.fillStyle = "rgba(10, 6, 16, 0.6)";
    g.fillRect(x, 0, 2, S);
  }

  // painted bands across the front
  for (const [y, h, c] of [
    [40, 26, "#ff2fb4"],
    [S * 0.44, 18, "#22e6ff"],
    [S - 70, 30, "#9dff3d"],
  ]) {
    g.fillStyle = c;
    g.globalAlpha = 0.7;
    g.fillRect(0, y, S, h);
    g.globalAlpha = 1;
  }

  // windows and a door, drawn in paint with a bright edge
  for (const [x, y, w, hgt, c] of [
    [64, 120, 92, 120, "#22e6ff"],
    [206, 120, 92, 120, "#ff2fb4"],
    [348, 120, 100, 120, "#b46bff"],
    [206, 320, 100, 180, "#9dff3d"],
  ]) {
    g.fillStyle = "#07030d";
    g.fillRect(x, y, w, hgt);
    g.strokeStyle = c;
    g.lineWidth = 6;
    g.strokeRect(x, y, w, hgt);
    g.globalAlpha = 0.35;
    g.lineWidth = 16;
    g.strokeRect(x, y, w, hgt);
    g.globalAlpha = 1;
  }

  // grime, drips and a few stars
  for (let i = 0; i < 60; i++) {
    g.fillStyle = neon[Math.floor(rnd() * neon.length)];
    g.globalAlpha = 0.05 + rnd() * 0.1;
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 10 + rnd() * 50, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;
  for (let i = 0; i < 40; i++) {
    g.fillStyle = "rgba(214, 240, 255, 0.35)";
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 0.7 + rnd() * 1.8, 0, Math.PI * 2);
    g.fill();
  }

  return finish(canvas, 1);
}

/**
 * Rust: painted sheet that has given up. Flaking paint, bare rust, weld beads
 * and dark pits, for the wreck belt.
 */
export function rustTexture(seed = 71) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;

  g.fillStyle = "#6b4a34";
  g.fillRect(0, 0, S, S);

  const rusts = ["#8a4a22", "#a35a2a", "#5e3a20", "#7a3a1c", "#93472a"];
  for (let i = 0; i < 160; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 16 + rnd() * 90;
    const grd = g.createRadialGradient(x, y, 0, x, y, r);
    grd.addColorStop(0, rusts[i % rusts.length]);
    grd.addColorStop(1, "rgba(0,0,0,0)");
    g.globalAlpha = 0.2 + rnd() * 0.35;
    g.fillStyle = grd;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }
  g.globalAlpha = 1;

  // flaking paint islands, down to grey primer
  for (let i = 0; i < 26; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const w = 20 + rnd() * 70;
    const h = 14 + rnd() * 40;
    g.fillStyle = rnd() < 0.5 ? "rgba(126, 132, 128, 0.75)" : "rgba(74, 84, 92, 0.7)";
    g.beginPath();
    g.moveTo(x, y);
    for (let k = 0; k < 5; k++) g.lineTo(x + Math.cos(k) * w * (0.4 + rnd() * 0.6), y + Math.sin(k * 1.7) * h * (0.4 + rnd() * 0.6));
    g.closePath();
    g.fill();
  }

  // weld beads running across the sheet
  for (let i = 0; i < 7; i++) {
    const y = rnd() * S;
    g.strokeStyle = "rgba(46, 40, 36, 0.75)";
    g.lineWidth = 7;
    g.beginPath();
    g.moveTo(0, y);
    for (let x = 0; x <= S; x += 12) g.lineTo(x, y + Math.sin(x * 0.4) * 3);
    g.stroke();
    g.strokeStyle = "rgba(190, 180, 168, 0.35)";
    g.lineWidth = 2;
    for (let x = 0; x < S; x += 10) {
      g.beginPath();
      g.arc(x + rnd() * 4, y + Math.sin(x * 0.4) * 3, 2.2, 0, Math.PI * 2);
      g.fill();
    }
  }

  // pits, streaks and scratches
  for (let i = 0; i < 9000; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 0.4 + rnd() * 1.6;
    g.fillStyle = rnd() < 0.6 ? "rgba(28, 22, 18, 0.28)" : "rgba(222, 200, 178, 0.18)";
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }
  for (let i = 0; i < 40; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const len = 20 + rnd() * 90;
    const grd = g.createLinearGradient(x, y, x, y + len);
    grd.addColorStop(0, "rgba(58, 32, 18, 0.5)");
    grd.addColorStop(1, "rgba(58, 32, 18, 0)");
    g.strokeStyle = grd;
    g.lineWidth = 1 + rnd() * 4;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + (rnd() - 0.5) * 8, y + len);
    g.stroke();
  }

  return finish(canvas, 1);
}

/**
 * Bolted armour plate: galvanised sheet with rivets, weld seams and stencil
 * marks, for the buggies and tankers that are still on their wheels.
 */
export function armourTexture(seed = 73) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;

  g.fillStyle = "#7e847e";
  g.fillRect(0, 0, S, S);
  // panels
  for (let i = 0; i < 10; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    g.fillStyle = `rgba(${70 + rnd() * 50}, ${74 + rnd() * 50}, ${72 + rnd() * 48}, 0.45)`;
    g.fillRect(x, y, 60 + rnd() * 140, 50 + rnd() * 120);
  }
  // rivets round every panel edge
  for (let x = 12; x < S; x += 34) {
    for (let y = 12; y < S; y += 34) {
      g.fillStyle = "rgba(46, 50, 50, 0.65)";
      g.beginPath();
      g.arc(x + rnd() * 3, y + rnd() * 3, 3.4, 0, Math.PI * 2);
      g.fill();
      g.fillStyle = "rgba(200, 206, 202, 0.3)";
      g.beginPath();
      g.arc(x - 1, y - 1, 1.4, 0, Math.PI * 2);
      g.fill();
    }
  }
  // weld seams
  for (let i = 0; i < 4; i++) {
    const x = rnd() * S;
    g.strokeStyle = "rgba(40, 40, 38, 0.7)";
    g.lineWidth = 6;
    g.beginPath();
    g.moveTo(x, 0);
    for (let y = 0; y <= S; y += 14) g.lineTo(x + Math.sin(y * 0.3) * 4, y);
    g.stroke();
  }
  // stencil marks: a hatchet and a skull, faded white
  g.globalAlpha = 0.65;
  g.fillStyle = "#e8e4dc";
  g.save();
  g.translate(S * 0.7, S * 0.3);
  g.rotate(-0.3);
  g.fillRect(-6, -60, 12, 110);
  g.beginPath();
  g.moveTo(6, -66);
  g.lineTo(66, -40);
  g.lineTo(10, -12);
  g.closePath();
  g.fill();
  g.restore();
  g.save();
  g.translate(S * 0.3, S * 0.68);
  g.beginPath();
  g.ellipse(0, 0, 26, 30, 0, 0, Math.PI * 2);
  g.fill();
  g.fillRect(-14, 24, 28, 20);
  g.fillStyle = "#7e847e";
  for (const sd of [-1, 1]) {
    g.beginPath();
    g.ellipse(sd * 10, -4, 7, 9, 0, 0, Math.PI * 2);
    g.fill();
  }
  g.restore();
  g.globalAlpha = 1;
  // rust streaks and scratches
  for (let i = 0; i < 50; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    g.strokeStyle = "rgba(120, 74, 44, 0.35)";
    g.lineWidth = 1 + rnd() * 2.5;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + (rnd() - 0.5) * 6, y + 20 + rnd() * 70);
    g.stroke();
  }

  return finish(canvas, 1);
}

/**
 * A wall of pasted posters, torn and rained on: layer after layer of show bills
 * in neon paint. For the fake fronts and the ticket booths.
 */
export function posterTexture(seed = 77) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const neon = ["#ff2fb4", "#22e6ff", "#9dff3d", "#ffb02e", "#b46bff"];

  g.fillStyle = "#140d1c";
  g.fillRect(0, 0, S, S);

  for (let i = 0; i < 26; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const w = 60 + rnd() * 130;
    const h = 90 + rnd() * 160;
    const c = neon[i % neon.length];
    g.save();
    g.translate(x, y);
    g.rotate((rnd() - 0.5) * 0.3);
    g.fillStyle = "rgba(12, 8, 18, 0.92)";
    g.fillRect(0, 0, w, h);
    g.strokeStyle = c;
    g.lineWidth = 4;
    g.strokeRect(4, 4, w - 8, h - 8);
    // a painted face or ring, and lines of bill text
    g.globalAlpha = 0.85;
    g.fillStyle = c;
    g.beginPath();
    g.arc(w / 2, h * 0.34, Math.min(w, h) * 0.2, 0, Math.PI * 2);
    g.fill();
    g.fillStyle = "#140d1c";
    for (const sd of [-1, 1]) {
      g.beginPath();
      g.arc(w / 2 + sd * w * 0.08, h * 0.31, Math.min(w, h) * 0.05, 0, Math.PI * 2);
      g.fill();
    }
    g.fillStyle = c;
    for (let k = 0; k < 4; k++) {
      g.globalAlpha = 0.5 + rnd() * 0.4;
      g.fillRect(w * 0.14, h * 0.62 + k * 12, w * (0.3 + rnd() * 0.5), 5);
    }
    // a torn corner
    g.globalAlpha = 1;
    g.fillStyle = "rgba(20, 13, 28, 0.95)";
    g.beginPath();
    g.moveTo(w, 0);
    g.lineTo(w - 30 - rnd() * 40, 0);
    g.lineTo(w, 30 + rnd() * 40);
    g.fill();
    g.restore();
  }
  // grime over the whole wall
  for (let i = 0; i < 40; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const r = 20 + rnd() * 80;
    const grd = g.createRadialGradient(x, y, 0, x, y, r);
    grd.addColorStop(0, "rgba(10, 8, 6, 0.35)");
    grd.addColorStop(1, "rgba(0,0,0,0)");
    g.fillStyle = grd;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }

  return finish(canvas, 1);
}

/** Coarse dyed cloth with holes, for pennants, rags and bunting. */
export function ragTexture(seed = 79) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(256);
  const S = 256;
  const band = 32;

  for (let i = 0; i < S / band + 1; i++) {
    g.fillStyle = i % 2 ? "#7a2233" : "#c9bda4";
    g.fillRect(i * band, 0, band, S);
  }
  // weave
  for (let i = 0; i < 5000; i++) {
    g.fillStyle = rnd() < 0.5 ? "rgba(255,255,255,0.05)" : "rgba(0,0,0,0.08)";
    g.fillRect(rnd() * S, rnd() * S, 1, 1);
  }
  // holes and frayed spots
  for (let i = 0; i < 12; i++) {
    g.fillStyle = "rgba(18, 12, 14, 0.75)";
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 2 + rnd() * 9, 0, Math.PI * 2);
    g.fill();
  }
  // grime at the hem
  const grd = g.createLinearGradient(0, S * 0.5, 0, S);
  grd.addColorStop(0, "rgba(20, 14, 10, 0)");
  grd.addColorStop(1, "rgba(20, 14, 10, 0.5)");
  g.fillStyle = grd;
  g.fillRect(0, 0, S, S);

  return finish(canvas, 1);
}

/**
 * The carnival floor: sawdust, spilled confetti and boot scuffs, for the ground
 * under the tents.
 */
export function sawdustTexture(seed = 83) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;

  g.fillStyle = "#a08a68";
  g.fillRect(0, 0, S, S);
  // sawdust: pale curly shavings
  for (let i = 0; i < 9000; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    const v = 140 + Math.floor(rnd() * 70);
    g.strokeStyle = `rgba(${v + 22}, ${v + 6}, ${v - 26}, ${0.25 + rnd() * 0.4})`;
    g.lineWidth = 0.6 + rnd() * 1.2;
    const a = rnd() * Math.PI;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + Math.cos(a) * (2 + rnd() * 6), y + Math.sin(a) * (2 + rnd() * 6));
    g.stroke();
  }
  // confetti, trodden in
  const neon = ["#ff2fb4", "#22e6ff", "#9dff3d", "#ffb02e", "#b46bff"];
  for (let i = 0; i < 220; i++) {
    g.fillStyle = neon[i % neon.length];
    g.globalAlpha = 0.35 + rnd() * 0.45;
    g.save();
    g.translate(rnd() * S, rnd() * S);
    g.rotate(rnd() * Math.PI);
    g.fillRect(0, 0, 2 + rnd() * 5, 2 + rnd() * 3);
    g.restore();
  }
  g.globalAlpha = 1;
  // boot scuffs and oil
  for (let i = 0; i < 16; i++) {
    g.fillStyle = "rgba(40, 32, 24, 0.28)";
    g.beginPath();
    g.ellipse(rnd() * S, rnd() * S, 8 + rnd() * 26, 4 + rnd() * 14, rnd() * Math.PI, 0, Math.PI * 2);
    g.fill();
  }

  return finish(canvas, 1);
}

/**
 * A cartoon city painted flat on a board, in the style of Cool World: wobbly
 * buildings in flat neon paint, heavy black outlines, a big moon and a road.
 * Built like a movie backlot flat, so it stands as a fake front.
 */
export function cartoonCityTexture(seed = 91) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const flats = ["#ff2fa0", "#22d9e6", "#ffd21e", "#9dff3d", "#ff7a2e", "#a35bff", "#ff4f6e"];
  const ink = "#120618";

  // the sky, flat and heavy, with a big moon and a few stars
  g.fillStyle = "#3a1160";
  g.fillRect(0, 0, S, S);
  g.fillStyle = "#ffe9a8";
  g.beginPath();
  g.arc(S * 0.74, S * 0.2, S * 0.13, 0, Math.PI * 2);
  g.fill();
  g.lineWidth = 7;
  g.strokeStyle = ink;
  g.stroke();
  for (let i = 0; i < 26; i++) {
    const x = rnd() * S;
    const y = rnd() * S * 0.5;
    g.fillStyle = "#fff6d8";
    g.beginPath();
    for (let k = 0; k < 4; k++) {
      const a = (k / 4) * Math.PI * 2 - Math.PI / 2;
      g.lineTo(x + Math.cos(a) * (k % 2 ? 3 : 9), y + Math.sin(a) * (k % 2 ? 3 : 9));
    }
    g.fill();
  }

  // the buildings: wobbly blocks with black outlines and lit windows
  const base = S * 0.86;
  let x = -10;
  for (let i = 0; x < S + 20; i++) {
    const w = 54 + rnd() * 70;
    const h = S * (0.26 + rnd() * 0.46);
    const tilt = (rnd() - 0.5) * 0.06;
    g.save();
    g.translate(x + w / 2, base);
    g.rotate(tilt);
    g.fillStyle = flats[i % flats.length];
    g.strokeStyle = ink;
    g.lineWidth = 7;
    g.beginPath();
    g.moveTo(-w / 2, 0);
    g.lineTo(-w / 2, -h);
    g.lineTo(-w * 0.2, -h - 16 - rnd() * 18);
    g.lineTo(w * 0.25, -h + 4);
    g.lineTo(w / 2, -h - 10);
    g.lineTo(w / 2, 0);
    g.closePath();
    g.fill();
    g.stroke();
    // windows
    for (let wy = -h + 26; wy < -16; wy += 34) {
      for (let wx = -w / 2 + 14; wx < w / 2 - 18; wx += 30) {
        g.fillStyle = rnd() < 0.45 ? "#ffe9a8" : ink;
        g.fillRect(wx, wy, 16, 20);
      }
    }
    g.restore();
    x += w + 4 + rnd() * 10;
  }

  // the road along the bottom, in black and white dashes
  g.fillStyle = ink;
  g.fillRect(0, base, S, S - base);
  g.fillStyle = "#fff2c8";
  for (let dx = 8; dx < S; dx += 56) g.fillRect(dx, base + (S - base) / 2 - 5, 30, 10);

  // comic speed lines in the sky
  for (let i = 0; i < 10; i++) {
    g.strokeStyle = "#ff2fa0";
    g.globalAlpha = 0.5;
    g.lineWidth = 3 + rnd() * 4;
    const sy = rnd() * S * 0.4;
    g.beginPath();
    g.moveTo(rnd() * S * 0.4, sy);
    g.lineTo(rnd() * S * 0.4 + 90, sy + 10);
    g.stroke();
  }
  g.globalAlpha = 1;

  return finish(canvas, 1);
}

/**
 * A doodle on a black card: the painted cut-out girl of the cartoon world, with
 * a flat face, long lashes, a red pout and a heavy black outline.
 */
export function doodleTexture(seed = 93) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const ink = "#120618";
  const skin = ["#ffe0c4", "#ffd0b0", "#f7c9a8"][seed % 3];
  const hair = ["#ffd21e", "#ff2fa0", "#22d9e6"][seed % 3];
  const dress = ["#ff2fa0", "#a35bff", "#ff4f6e"][seed % 3];

  g.fillStyle = "#0b0412";
  g.fillRect(0, 0, S, S);
  // a burst of paint behind her, so the card reads as a show bill
  g.fillStyle = "rgba(255, 47, 160, 0.18)";
  for (let i = 0; i < 16; i++) {
    const a = (i / 16) * Math.PI * 2;
    g.beginPath();
    g.moveTo(S / 2, S * 0.55);
    g.lineTo(S / 2 + Math.cos(a) * S, S * 0.55 + Math.sin(a) * S);
    g.lineTo(S / 2 + Math.cos(a + 0.22) * S, S * 0.55 + Math.sin(a + 0.22) * S);
    g.fill();
  }

  g.lineWidth = 9;
  g.strokeStyle = ink;
  g.lineJoin = "round";

  // shoulders and dress
  g.fillStyle = dress;
  g.beginPath();
  g.moveTo(S * 0.2, S);
  g.quadraticCurveTo(S * 0.24, S * 0.72, S * 0.5, S * 0.7);
  g.quadraticCurveTo(S * 0.76, S * 0.72, S * 0.8, S);
  g.closePath();
  g.fill();
  g.stroke();

  // neck and head
  g.fillStyle = skin;
  g.beginPath();
  g.moveTo(S * 0.42, S * 0.74);
  g.lineTo(S * 0.44, S * 0.62);
  g.lineTo(S * 0.56, S * 0.62);
  g.lineTo(S * 0.58, S * 0.74);
  g.closePath();
  g.fill();
  g.stroke();
  g.beginPath();
  g.ellipse(S * 0.5, S * 0.43, S * 0.17, S * 0.21, 0, 0, Math.PI * 2);
  g.fill();
  g.stroke();

  // hair: a big flat swirl with a curl
  g.fillStyle = hair;
  g.beginPath();
  g.moveTo(S * 0.28, S * 0.44);
  g.quadraticCurveTo(S * 0.24, S * 0.12, S * 0.52, S * 0.14);
  g.quadraticCurveTo(S * 0.82, S * 0.16, S * 0.76, S * 0.46);
  g.quadraticCurveTo(S * 0.72, S * 0.3, S * 0.5, S * 0.3);
  g.quadraticCurveTo(S * 0.33, S * 0.3, S * 0.28, S * 0.44);
  g.closePath();
  g.fill();
  g.stroke();

  // eyes: big whites, heavy lashes, a pupil each
  for (const sd of [-1, 1]) {
    const ex = S * 0.5 + sd * S * 0.075;
    g.fillStyle = "#fffaf0";
    g.beginPath();
    g.ellipse(ex, S * 0.42, S * 0.045, S * 0.055, 0, 0, Math.PI * 2);
    g.fill();
    g.stroke();
    g.fillStyle = ink;
    g.beginPath();
    g.arc(ex + sd * 3, S * 0.42, S * 0.022, 0, Math.PI * 2);
    g.fill();
    // lashes
    g.strokeStyle = ink;
    g.lineWidth = 6;
    for (let k = -1; k <= 1; k++) {
      g.beginPath();
      g.moveTo(ex + k * S * 0.02, S * 0.38);
      g.lineTo(ex + k * S * 0.032, S * 0.355);
      g.stroke();
    }
    g.lineWidth = 9;
  }

  // the pout, and a beauty spot
  g.fillStyle = "#ff2b45";
  g.beginPath();
  g.moveTo(S * 0.44, S * 0.52);
  g.quadraticCurveTo(S * 0.5, S * 0.47, S * 0.56, S * 0.52);
  g.quadraticCurveTo(S * 0.5, S * 0.58, S * 0.44, S * 0.52);
  g.closePath();
  g.fill();
  g.stroke();
  g.fillStyle = ink;
  g.beginPath();
  g.arc(S * 0.6, S * 0.48, 4, 0, Math.PI * 2);
  g.fill();

  // a neon rim round the card
  g.strokeStyle = "#22d9e6";
  g.lineWidth = 8;
  g.strokeRect(12, 12, S - 24, S - 24);
  void rnd;

  return finish(canvas, 1);
}

/** A black and white checkerboard floor, worn at the seams. */
export function checkerTexture(seed = 95) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const n = 8;
  const t = S / n;

  for (let i = 0; i < n; i++) {
    for (let j = 0; j < n; j++) {
      g.fillStyle = (i + j) % 2 ? "#f4ece0" : "#14101a";
      g.fillRect(i * t, j * t, t, t);
    }
  }
  // seams, scuffs and chips
  g.strokeStyle = "rgba(10, 8, 12, 0.5)";
  g.lineWidth = 2;
  for (let i = 0; i <= n; i++) {
    g.beginPath();
    g.moveTo(i * t, 0);
    g.lineTo(i * t, S);
    g.stroke();
    g.beginPath();
    g.moveTo(0, i * t);
    g.lineTo(S, i * t);
    g.stroke();
  }
  for (let i = 0; i < 900; i++) {
    const x = rnd() * S;
    const y = rnd() * S;
    g.fillStyle = rnd() < 0.5 ? "rgba(0,0,0,0.22)" : "rgba(255,255,255,0.14)";
    g.fillRect(x, y, 2 + rnd() * 8, 1 + rnd() * 3);
  }
  for (let i = 0; i < 12; i++) {
    g.fillStyle = "rgba(150, 130, 110, 0.5)";
    g.beginPath();
    g.arc(rnd() * S, rnd() * S, 4 + rnd() * 14, 0, Math.PI * 2);
    g.fill();
  }

  return finish(canvas, 1);
}

/**
 * Flat cartoon paint for panels and trim: bold blocks with black outlines and a
 * comic starburst, in the same bright ink as the doodle cards.
 */
export function cartoonPanelTexture(seed = 97) {
  const rnd = seeded(seed);
  const [canvas, g] = surface(512);
  const S = 512;
  const ink = "#120618";
  const flats = ["#ff2fa0", "#22d9e6", "#ffd21e", "#9dff3d", "#ff7a2e", "#a35bff"];

  g.fillStyle = flats[seed % flats.length];
  g.fillRect(0, 0, S, S);
  // flat blocks, each with a black outline, like painted tin
  for (let i = 0; i < 9; i++) {
    const w = 60 + rnd() * 140;
    const h = 50 + rnd() * 120;
    const x = rnd() * (S - w);
    const y = rnd() * (S - h);
    g.fillStyle = flats[(seed + i + 2) % flats.length];
    g.strokeStyle = ink;
    g.lineWidth = 6;
    g.beginPath();
    g.moveTo(x, y);
    g.lineTo(x + w, y + (rnd() - 0.5) * 12);
    g.lineTo(x + w - 4, y + h);
    g.lineTo(x + 3, y + h + (rnd() - 0.5) * 10);
    g.closePath();
    g.fill();
    g.stroke();
  }
  // a starburst, drawn flat
  g.save();
  g.translate(S * 0.28, S * 0.3);
  g.fillStyle = "#fff6d8";
  g.strokeStyle = ink;
  g.lineWidth = 7;
  g.beginPath();
  for (let i = 0; i < 16; i++) {
    const a = (i / 16) * Math.PI * 2;
    const rr = i % 2 ? 26 : 78;
    g.lineTo(Math.cos(a) * rr, Math.sin(a) * rr);
  }
  g.closePath();
  g.fill();
  g.stroke();
  g.restore();

  return finish(canvas, 1);
}

/** Mix a short palette by t, wrapping round the ends. */
function mixPalette(pal, t) {
  const n = pal.length;
  const p = (((t % 1) + 1) % 1) * n;
  const i = Math.floor(p);
  const f = p - i;
  const a = pal[i % n];
  const b = pal[(i + 1) % n];
  return [a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f, a[2] + (b[2] - a[2]) * f];
}

/**
 * The Grand Top roof cloth: a hot vortex of pinwheel arms and warped rings that
 * tiles round a cone. Canvas top is the peak, canvas bottom the eave, so the
 * whole roof reads as one spinning wheel of colour.
 */
export function vortexTexture(seed = 131) {
  const S = 512;
  const [canvas, g] = surface(S);
  const rnd = seeded(seed);
  const img = g.createImageData(S, S);
  const d = img.data;
  // hot neon split by near-black, so the roof stays deep instead of washing out
  // in full sun
  const pal = [
    [255, 47, 180],
    [16, 6, 34],
    [34, 230, 255],
    [16, 6, 34],
    [157, 255, 61],
    [255, 176, 46],
    [255, 60, 90],
    [16, 6, 34],
  ];
  for (let y = 0; y < S; y++) {
    const rn = y / S; // 0 at the peak, 1 at the eave
    for (let x = 0; x < S; x++) {
      const a = (x / S) * Math.PI * 2;
      // ten spiral arms twisting against a set of warped rings
      const arms = Math.sin(10 * a + 11 * rn + 2.4 * Math.sin(3 * a - 5 * rn));
      const rings = Math.sin(30 * rn + 4.2 * Math.sin(2 * a + 6 * rn));
      const t = 0.5 + 0.4 * arms + 0.22 * rings;
      const [r, gg, b] = mixPalette(pal, t);
      // sharpen: neon stays hot, the dark between it goes to near black
      let rr = 255 * (r / 255) ** 1.5;
      let g2 = 255 * (gg / 255) ** 1.5;
      let b2 = 255 * (b / 255) ** 1.5;
      // thin pin lines, so the eye reads a spin in the colour
      const pin = Math.pow(Math.abs(Math.sin(5 * a + 8 * rn + 1.2 * Math.sin(4 * rn))), 30);
      const k = 1 + pin * 0.8;
      const i = (y * S + x) * 4;
      d[i] = Math.min(255, rr * k);
      d[i + 1] = Math.min(255, g2 * k);
      d[i + 2] = Math.min(255, b2 * k);
      d[i + 3] = 255;
    }
  }
  g.putImageData(img, 0, 0);
  // a weave of grime and a few sewn patches, so it still reads as cloth
  for (let i = 0; i < 6000; i++) {
    g.fillStyle = rnd() < 0.5 ? "rgba(255,255,255,0.06)" : "rgba(0,0,0,0.10)";
    g.fillRect(rnd() * S, rnd() * S, 1, 1);
  }
  for (let i = 0; i < 10; i++) {
    g.fillStyle = "rgba(20, 10, 32, 0.5)";
    g.fillRect(rnd() * S, rnd() * S, 20 + rnd() * 50, 14 + rnd() * 30);
  }
  return finish(canvas, 1);
}

/**
 * The lining under the Grand Top: neon spirals on near-black cloth, the way a
 * blacklit ceiling glows, and a great ringed eye at the peak. Unlit in the
 * scene, so the whole ceiling stays bright from below.
 */
export function psycheTexture(seed = 133) {
  const S = 512;
  const [canvas, g] = surface(S);
  const img = g.createImageData(S, S);
  const d = img.data;
  const pal = [
    [255, 62, 200],
    [20, 6, 38],
    [62, 242, 255],
    [20, 6, 38],
    [166, 255, 61],
    [18, 6, 34],
    [155, 91, 255],
    [16, 6, 30],
  ];
  for (let y = 0; y < S; y++) {
    const rn = y / S; // 0 at the peak, 1 at the eave
    for (let x = 0; x < S; x++) {
      const a = (x / S) * Math.PI * 2;
      let r, gg, b;
      if (rn < 0.14) {
        // the eye at the peak: a black pupil, a cyan iris, a pink ring, a dark rim
        if (rn < 0.03) [r, gg, b] = [10, 4, 22];
        else if (rn < 0.06) [r, gg, b] = [62, 242, 255];
        else if (rn < 0.085) [r, gg, b] = [255, 62, 200];
        else if (rn < 0.115) [r, gg, b] = [255, 245, 120];
        else [r, gg, b] = [16, 6, 30];
      } else {
        const arms = Math.sin(9 * a + 10 * rn + 2.2 * Math.sin(3 * a - 5 * rn));
        const rings = Math.sin(38 * rn + 3.4 * Math.sin(2 * a + 7 * rn));
        const t = 0.5 + 0.36 * arms + 0.2 * rings;
        [r, gg, b] = mixPalette(pal, t);
        // sharpen: neon stays hot, the dark between it goes to near black
        r = 255 * (r / 255) ** 1.8;
        gg = 255 * (gg / 255) ** 1.8;
        b = 255 * (b / 255) ** 1.8;
      }
      const i = (y * S + x) * 4;
      d[i] = r;
      d[i + 1] = gg;
      d[i + 2] = b;
      d[i + 3] = 255;
    }
  }
  g.putImageData(img, 0, 0);
  return finish(canvas, 1);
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

/**
 * Dusk sky for the night switch: indigo high up, violet and a rose band at the
 * horizon, stars above and a pale moon with a soft halo.
 */
export function duskSkyTexture() {
  const W = 1024;
  const H = 512;
  const canvas = document.createElement("canvas");
  canvas.width = W;
  canvas.height = H;
  const g = canvas.getContext("2d");
  const grd = g.createLinearGradient(0, 0, 0, H);
  grd.addColorStop(0, "#070417");
  grd.addColorStop(0.34, "#160b39");
  grd.addColorStop(0.48, "#34165f");
  grd.addColorStop(0.52, "#6b2a80");
  grd.addColorStop(0.55, "#b04088");
  grd.addColorStop(0.6, "#2c1549");
  grd.addColorStop(0.78, "#170e2c");
  grd.addColorStop(1, "#0f0a1d");
  g.fillStyle = grd;
  g.fillRect(0, 0, W, H);

  // stars over the whole sky, thinning out towards the horizon
  const rnd = seeded(20261220);
  for (let i = 0; i < 520; i++) {
    const x = rnd() * W;
    const y = rnd() * H * 0.52;
    const r = 0.45 + rnd() * rnd() * 1.7;
    const fade = 1 - y / (H * 0.56);
    const a = Math.min(1, (0.25 + rnd() * 0.75) * fade + 0.1);
    const t = rnd();
    g.fillStyle =
      t < 0.75
        ? `rgba(255,244,232,${a})`
        : t < 0.9
          ? `rgba(170,220,255,${a})`
          : `rgba(255,170,240,${a})`;
    g.beginPath();
    g.arc(x, y, r, 0, Math.PI * 2);
    g.fill();
  }

  // a pale pink moon with a halo, high over the yard
  const mx = W * 0.57;
  const my = H * 0.26;
  const halo = g.createRadialGradient(mx, my, 8, mx, my, 96);
  halo.addColorStop(0, "rgba(255,228,246,0.6)");
  halo.addColorStop(0.3, "rgba(222,150,255,0.26)");
  halo.addColorStop(1, "rgba(150,80,255,0)");
  g.fillStyle = halo;
  g.beginPath();
  g.arc(mx, my, 96, 0, Math.PI * 2);
  g.fill();
  g.fillStyle = "#fdf0e4";
  g.beginPath();
  g.arc(mx, my, 27, 0, Math.PI * 2);
  g.fill();
  g.fillStyle = "rgba(205,170,200,0.5)";
  for (const [dx, dy, cr] of [
    [-9, -5, 5],
    [7, 7, 3.8],
    [10, -9, 2.8],
    [-5, 11, 2.5],
  ]) {
    g.beginPath();
    g.arc(mx + dx, my + dy, cr, 0, Math.PI * 2);
    g.fill();
  }

  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  return tex;
}
