/**
 * Optional park ambience, off until the visitor switches it on.
 *
 * Built with WebAudio only, so there are no sound files: a muted crowd murmur
 * from filtered noise, a slow calliope loop that noodles a simple fairground
 * tune, and a far-off klaxon every few bars. Everything starts on a click or a
 * key press, because browsers block audio until the visitor acts.
 */
export function createAmbience() {
  let ctx = null;
  let master = null;
  let timer = null;
  let step = 0;
  let on = false;
  const VOLUME = 0.16;

  // a simple calliope motif, frequencies in Hz
  const TUNE = [523.25, 659.25, 783.99, 659.25, 587.33, 739.99, 880.0, 739.99, 523.25, 659.25, 783.99, 1046.5, 987.77, 880.0, 783.99, 659.25];

  function build() {
    const AC = window.AudioContext || window.webkitAudioContext;
    if (!AC) return false;
    ctx = new AC();
    master = ctx.createGain();
    master.gain.value = 0;
    master.connect(ctx.destination);

    // crowd murmur: a few seconds of soft noise looping through a warm filter
    const len = ctx.sampleRate * 4;
    const buf = ctx.createBuffer(1, len, ctx.sampleRate);
    const data = buf.getChannelData(0);
    let last = 0;
    for (let i = 0; i < len; i++) {
      // low-passed noise reads as a distant crowd rather than hiss
      last += (Math.random() * 2 - 1 - last) * 0.03;
      data[i] = last * 1.8;
    }
    const noise = ctx.createBufferSource();
    noise.buffer = buf;
    noise.loop = true;
    const crowdFilter = ctx.createBiquadFilter();
    crowdFilter.type = "bandpass";
    crowdFilter.frequency.value = 420;
    crowdFilter.Q.value = 0.5;
    const crowdGain = ctx.createGain();
    crowdGain.gain.value = 0.55;
    noise.connect(crowdFilter).connect(crowdGain).connect(master);
    noise.start();
    return true;
  }

  function note(freq, at, dur = 0.42, gain = 0.1, type = "triangle") {
    if (!ctx) return;
    for (const detune of [-6, 5]) {
      const osc = ctx.createOscillator();
      osc.type = type;
      osc.frequency.value = freq;
      osc.detune.value = detune;
      const g = ctx.createGain();
      g.gain.setValueAtTime(0, at);
      g.gain.linearRampToValueAtTime(gain, at + 0.03);
      g.gain.exponentialRampToValueAtTime(0.0008, at + dur);
      osc.connect(g).connect(master);
      osc.start(at);
      osc.stop(at + dur + 0.05);
    }
  }

  function klaxon(at) {
    if (!ctx) return;
    const osc = ctx.createOscillator();
    osc.type = "sawtooth";
    osc.frequency.setValueAtTime(196, at);
    osc.frequency.linearRampToValueAtTime(164, at + 0.5);
    osc.frequency.linearRampToValueAtTime(196, at + 1.0);
    const lp = ctx.createBiquadFilter();
    lp.type = "lowpass";
    lp.frequency.value = 620;
    const g = ctx.createGain();
    g.gain.setValueAtTime(0, at);
    g.gain.linearRampToValueAtTime(0.07, at + 0.12);
    g.gain.setValueAtTime(0.07, at + 1.0);
    g.gain.exponentialRampToValueAtTime(0.0008, at + 1.5);
    osc.connect(lp).connect(g).connect(master);
    osc.start(at);
    osc.stop(at + 1.55);
  }

  const STEP = 0.46;

  function tick() {
    if (!ctx || !on) return;
    const at = ctx.currentTime + 0.05;
    note(TUNE[step % TUNE.length], at, STEP * 0.92, 0.085);
    // a soft bass note on each bar
    if (step % 4 === 0) note(TUNE[(step + 10) % TUNE.length] / 2, at, STEP * 3.4, 0.07, "sine");
    if (step % 32 === 0) klaxon(at);
    step += 1;
  }

  function start() {
    if (!ctx && !build()) return false;
    on = true;
    ctx.resume();
    master.gain.cancelScheduledValues(ctx.currentTime);
    master.gain.setTargetAtTime(VOLUME, ctx.currentTime, 0.5);
    if (timer === null) timer = setInterval(tick, STEP * 1000);
    return true;
  }

  function stop() {
    on = false;
    if (timer !== null) {
      clearInterval(timer);
      timer = null;
    }
    if (ctx && master) {
      master.gain.cancelScheduledValues(ctx.currentTime);
      master.gain.setTargetAtTime(0, ctx.currentTime, 0.2);
      const c = ctx;
      setTimeout(() => {
        if (!on && c.state === "running") c.suspend();
      }, 500);
    }
  }

  return {
    get on() {
      return on;
    },
    start,
    stop,
    toggle() {
      if (on) {
        stop();
        return false;
      }
      return start();
    },
  };
}
