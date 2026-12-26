// Tiny procedural sound kit: Web Audio tones only, no audio files.
// The context starts on the first click (browser gesture rule) and fails silently if audio is off.

let ctx = null;
let master = null;
let muted = false;

export function isMuted() { return muted; }

export function setMuted(m) {
  muted = !!m;
  if (master) master.gain.value = muted ? 0 : 0.9;
}

export function unlock() {
  if (!ctx) {
    try {
      const AC = window.AudioContext || window.webkitAudioContext;
      if (!AC) return;
      ctx = new AC();
      master = ctx.createGain();
      master.gain.value = muted ? 0 : 0.9;
      master.connect(ctx.destination);
    } catch (e) { ctx = null; return; }
  }
  if (ctx && ctx.state === 'suspended') ctx.resume().catch(() => {});
}

function tone(freq, dur, type = 'sine', gain = 0.07, slideTo = null, delay = 0) {
  if (!ctx || !master || muted) return;
  try {
    const t0 = ctx.currentTime + delay;
    const osc = ctx.createOscillator();
    const g = ctx.createGain();
    osc.type = type;
    osc.frequency.setValueAtTime(freq, t0);
    if (slideTo) osc.frequency.exponentialRampToValueAtTime(slideTo, t0 + dur);
    g.gain.setValueAtTime(0.0001, t0);
    g.gain.exponentialRampToValueAtTime(gain, t0 + 0.012);
    g.gain.exponentialRampToValueAtTime(0.0001, t0 + dur);
    osc.connect(g).connect(master);
    osc.start(t0);
    osc.stop(t0 + dur + 0.02);
  } catch (e) { /* audio is optional */ }
}

function noise(dur, gain = 0.05, delay = 0, freq = 1400) {
  if (!ctx || !master || muted) return;
  try {
    const t0 = ctx.currentTime + delay;
    const n = Math.floor(ctx.sampleRate * dur);
    const buf = ctx.createBuffer(1, n, ctx.sampleRate);
    const d = buf.getChannelData(0);
    for (let i = 0; i < n; i++) d[i] = (Math.random() * 2 - 1) * Math.pow(1 - i / n, 2.2);
    const src = ctx.createBufferSource();
    src.buffer = buf;
    const f = ctx.createBiquadFilter();
    f.type = 'bandpass'; f.frequency.value = freq; f.Q.value = 0.9;
    const g = ctx.createGain();
    g.gain.value = gain;
    src.connect(f).connect(g).connect(master);
    src.start(t0);
  } catch (e) { /* audio is optional */ }
}

export function sfx(kind) {
  switch (kind) {
    case 'click': tone(420, 0.05, 'square', 0.025); break;
    case 'start':
      tone(330, 0.12, 'triangle', 0.06);
      tone(495, 0.16, 'triangle', 0.06, null, 0.09);
      break;
    case 'ok':
      tone(660, 0.09, 'triangle', 0.08);
      tone(990, 0.14, 'triangle', 0.07, null, 0.07);
      break;
    case 'bad':
      tone(180, 0.22, 'sawtooth', 0.05, 110);
      noise(0.12, 0.03, 0, 380);
      break;
    case 'order':
      [523, 659, 784, 1047].forEach((f, i) => tone(f, 0.16, 'triangle', 0.07, null, i * 0.08));
      break;
    case 'win':
      [523, 659, 784, 1047, 1319].forEach((f, i) => tone(f, 0.3, 'triangle', 0.075, null, i * 0.1));
      tone(261, 0.6, 'sine', 0.05, null, 0.1);
      break;
    case 'lose':
      tone(330, 0.5, 'sawtooth', 0.05, 98);
      tone(220, 0.6, 'triangle', 0.05, 82, 0.08);
      break;
    case 'tick': tone(880, 0.04, 'square', 0.03); break;
    case 'job':
      noise(0.5, 0.05, 0, 900);
      tone(140, 0.5, 'sawtooth', 0.03, 180);
      break;
    default: break;
  }
}
