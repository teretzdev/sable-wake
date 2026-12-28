// Sound, built from oscillators rather than files: no assets to load, nothing to
// license, and every effect is a couple of numbers the table can tune.

type Wave = OscillatorType;

let ctx: AudioContext | null = null;
let master: GainNode | null = null;
let noise: AudioBuffer | null = null;
let muted = false;
/** The low bed under a fight: two detuned oscillators through a low-pass. */
let bed: { a: OscillatorNode; b: OscillatorNode; filter: BiquadFilterNode; gain: GainNode } | null = null;

const AudioCtor = (): typeof AudioContext | null => {
  if (typeof window === 'undefined') return null;
  const ctor = window.AudioContext ?? (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext;
  return ctor ?? null;
};

/** Opens (or resumes) the audio graph. Must be called from a user gesture. */
export function resumeAudio(): void {
  const Ctor = AudioCtor();
  if (!Ctor) return;
  if (!ctx) {
    ctx = new Ctor();
    master = ctx.createGain();
    master.gain.value = 0.42;
    master.connect(ctx.destination);
  }
  if (ctx.state === 'suspended') void ctx.resume();
}

export const isMuted = (): boolean => muted;

export const setMuted = (value: boolean): void => {
  muted = value;
  if (master && ctx) master.gain.setTargetAtTime(value ? 0 : 0.42, ctx.currentTime, 0.02);
};

/** A short noise bed, reused by the impact and blast voices. */
function noiseBuffer(active: AudioContext): AudioBuffer {
  if (noise) return noise;
  const buffer = active.createBuffer(1, Math.floor(active.sampleRate * 0.5), active.sampleRate);
  const data = buffer.getChannelData(0);
  for (let i = 0; i < data.length; i++) data[i] = Math.random() * 2 - 1;
  noise = buffer;
  return noise;
}

function tone(args: {
  type: Wave;
  from: number;
  to: number;
  seconds: number;
  gain: number;
  delay?: number;
}): void {
  if (muted) return;
  resumeAudio();
  if (!ctx || !master) return;
  const start = ctx.currentTime + (args.delay ?? 0);
  const osc = ctx.createOscillator();
  const amp = ctx.createGain();
  osc.type = args.type;
  osc.frequency.setValueAtTime(args.from, start);
  osc.frequency.exponentialRampToValueAtTime(Math.max(20, args.to), start + args.seconds);
  amp.gain.setValueAtTime(0.0001, start);
  amp.gain.exponentialRampToValueAtTime(args.gain, start + 0.012);
  amp.gain.exponentialRampToValueAtTime(0.0001, start + args.seconds);
  osc.connect(amp).connect(master);
  osc.start(start);
  osc.stop(start + args.seconds + 0.02);
}

function burst(args: { seconds: number; gain: number; cutoff: number; delay?: number }): void {
  if (muted) return;
  resumeAudio();
  if (!ctx || !master) return;
  const start = ctx.currentTime + (args.delay ?? 0);
  const source = ctx.createBufferSource();
  source.buffer = noiseBuffer(ctx);
  const filter = ctx.createBiquadFilter();
  filter.type = 'lowpass';
  filter.frequency.setValueAtTime(args.cutoff, start);
  filter.frequency.exponentialRampToValueAtTime(Math.max(120, args.cutoff / 4), start + args.seconds);
  const amp = ctx.createGain();
  amp.gain.setValueAtTime(args.gain, start);
  amp.gain.exponentialRampToValueAtTime(0.0001, start + args.seconds);
  source.connect(filter).connect(amp).connect(master);
  source.start(start);
  source.stop(start + args.seconds + 0.02);
}

export const audio = {
  /** Your weapon: a hot capacitor snap. */
  shot: (heat = 0) => {
    tone({ type: 'sawtooth', from: 460 + heat * 40, to: 90, seconds: 0.18, gain: 0.16 });
    burst({ seconds: 0.1, gain: 0.1, cutoff: 3200 });
  },
  /** A hit landing on armour. */
  hit: () => {
    tone({ type: 'sine', from: 120, to: 44, seconds: 0.24, gain: 0.22 });
    burst({ seconds: 0.16, gain: 0.12, cutoff: 1400 });
  },
  /** Incoming fire: lower, further away. */
  volley: () => {
    tone({ type: 'square', from: 220, to: 70, seconds: 0.2, gain: 0.1 });
    burst({ seconds: 0.18, gain: 0.07, cutoff: 900, delay: 0.02 });
  },
  /** Reactor trouble. */
  alarm: () => {
    tone({ type: 'square', from: 620, to: 600, seconds: 0.1, gain: 0.08 });
    tone({ type: 'square', from: 470, to: 450, seconds: 0.12, gain: 0.08, delay: 0.14 });
  },
  /** The reactor coming back online. */
  reboot: () => {
    tone({ type: 'triangle', from: 150, to: 320, seconds: 0.32, gain: 0.09 });
  },
  /** A servo noticing the pointer: a short motor tick. */
  servo: () => tone({ type: 'sawtooth', from: 170, to: 250, seconds: 0.1, gain: 0.045 }),
  /** A frame waking up: rising whine, a clank, the reactor settling. */
  powerUp: () => {
    tone({ type: 'triangle', from: 70, to: 220, seconds: 0.55, gain: 0.11 });
    burst({ seconds: 0.16, gain: 0.05, cutoff: 1100 });
    tone({ type: 'square', from: 95, to: 58, seconds: 0.14, gain: 0.07, delay: 0.42 });
  },
  /** Committing to the run. */
  confirm: () => {
    tone({ type: 'sine', from: 320, to: 520, seconds: 0.2, gain: 0.09 });
    tone({ type: 'sine', from: 480, to: 720, seconds: 0.24, gain: 0.06, delay: 0.11 });
  },
  /** A control press. */
  click: () => tone({ type: 'triangle', from: 300, to: 240, seconds: 0.05, gain: 0.05 }),
  /** A critical or the finishing hit: a sharp crack over a low thump. */
  crit: () => {
    tone({ type: 'sawtooth', from: 1240, to: 240, seconds: 0.16, gain: 0.15 });
    tone({ type: 'sine', from: 94, to: 36, seconds: 0.32, gain: 0.28 });
    burst({ seconds: 0.2, gain: 0.15, cutoff: 5200 });
  },
  /** Starts the low bed that follows the fight's heat. Safe to call twice. */
  bedStart: () => {
    if (muted) return;
    resumeAudio();
    if (!ctx || !master || bed) return;
    const gain = ctx.createGain();
    gain.gain.value = 0.0001;
    const filter = ctx.createBiquadFilter();
    filter.type = 'lowpass';
    filter.frequency.value = 170;
    filter.Q.value = 1.1;
    const a = ctx.createOscillator();
    a.type = 'sine';
    a.frequency.value = 52;
    const b = ctx.createOscillator();
    b.type = 'triangle';
    b.frequency.value = 78.5;
    a.connect(filter);
    b.connect(filter);
    filter.connect(gain).connect(master);
    a.start();
    b.start();
    gain.gain.setTargetAtTime(0.045, ctx.currentTime, 0.4);
    bed = { a, b, filter, gain };
  },
  /** 0 to 1: how hot the reactor is. The bed opens up and the second voice rises. */
  bedHeat: (amount: number) => {
    if (!ctx || !bed) return;
    const t = Math.max(0, Math.min(1, amount));
    const now = ctx.currentTime;
    bed.filter.frequency.setTargetAtTime(170 + 360 * t, now, 0.25);
    bed.gain.gain.setTargetAtTime(0.045 + 0.05 * t, now, 0.25);
    bed.b.frequency.setTargetAtTime(78.5 + 14 * t, now, 0.3);
  },
  /** Drops the bed to near silence for the finishing beat, then brings it back. */
  bedDuck: (ms: number) => {
    if (!ctx || !bed) return;
    const now = ctx.currentTime;
    const back = now + Math.max(0.2, ms / 1000);
    bed.gain.gain.cancelScheduledValues(now);
    bed.gain.gain.setTargetAtTime(0.0001, now, 0.04);
    bed.gain.gain.setTargetAtTime(0.06, back, 0.2);
  },
  /** Stops the bed when the fight is over or paused. */
  bedStop: () => {
    if (!ctx || !bed) return;
    const { a, b, gain } = bed;
    bed = null;
    const now = ctx.currentTime;
    gain.gain.cancelScheduledValues(now);
    gain.gain.setTargetAtTime(0.0001, now, 0.05);
    try {
      a.stop(now + 0.4);
      b.stop(now + 0.4);
    } catch {
      // already stopped
    }
  },
};
