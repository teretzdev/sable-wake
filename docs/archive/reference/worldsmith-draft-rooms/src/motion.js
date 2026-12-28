import * as THREE from "three";

const TAU = Math.PI * 2;

/** One loop of every moving part. Keep every frequency a whole multiple of it. */
export const LOOP_SECONDS = 24;

/** Bulb chase sweeps per loop: four gives a calm six-second pulse. */
export const CHASE_SWEEPS = 4;

// glTF has no procedural animation, so the loop is baked at this many keys a
// second: fast enough for the flame flicker, small enough to keep the GLB lean.
const KEYS_PER_SECOND = 12;

/**
 * The scene's looping motion: flamethrower jets flicker, crane jibs slew, the
 * bales on the hooks swing, the Grand Top roof and rings turn, the flags flap
 * and the big wheel turns. The live scene calls `update(t)` once a frame; the
 * GLB exporter calls `loopClip()` once, which samples the same maths into an
 * AnimationClip, so the viewer plays the same node motion the browser shows.
 * The lamp chase is a shader on the lamp materials, so it is live-only.
 */
export class Motion {
  constructor() {
    this.jets = [];
    this.cranes = [];
    this.swings = [];
    this.wheels = [];
    this.counters = [];
    this.spins = [];
    this.flaps = [];
    this.bobs = [];
    this.targets = [];
    this.live = [];
    this.chase = null;
    this._lastT = 0;
    this._bake = false;
  }

  /** Give an animated node a unique name, so the baked clip can target it. */
  _label(node, prefix) {
    if (!node.name) node.name = `${prefix}-${this.targets.length}`;
  }

  _channel(node, props, phase) {
    if (!node.name) throw new Error("an animated node needs a name");
    if (this.targets.some((t) => t.node !== node && t.node.name === node.name)) {
      throw new Error(`two animated nodes share the name ${node.name}`);
    }
    this.targets.push({
      node,
      props,
      restQuat: node.quaternion.clone(),
      restScale: node.scale.clone(),
    });
    return this.targets[this.targets.length - 1];
  }

  /** A flame plume, scaling and wavering from the nozzle. */
  addJet(node, phase = 0) {
    this.jets.push({ node, phase, base: node.scale.clone() });
    this._channel(node, ["quaternion", "scale"], phase);
  }

  /** A crane: the jib slews one way and back, the hook sways under it. */
  addCrane({ slew, swing }, phase = 0) {
    this.cranes.push({ slew, swing, phase, baseYaw: slew.rotation.y });
    this._channel(slew, ["quaternion"], phase);
    this._channel(swing, ["quaternion"], phase);
  }

  /** A bale hanging from a hook, swinging a little behind the hook itself. */
  addSwing(node, phase = 0) {
    this.swings.push({ node, phase });
    this._channel(node, ["quaternion"], phase);
  }

  /**
   * A fairground wheel: one whole turn each loop, so the clip repeats clean.
   * It spins about its own z, which is the axle when the wheel faces -x.
   */
  addWheel(node, phase = 0, turns = 1) {
    this._label(node, "wheel");
    const entry = { node, phase, turns, base: node.rotation.z, kicks: [] };
    this.wheels.push(entry);
    this._channel(node, ["quaternion"], phase);
    return entry;
  }

  /**
   * A gondola hung from a turning wheel: it rides round with the wheel but
   * turns the other way, so the car stays upright.
   */
  addCounterSpin(node, driver) {
    this._label(node, "rider");
    this.counters.push({ node, driver, base: node.rotation.z });
    this._channel(node, ["quaternion"], 0);
  }

  /**
   * A part that turns slowly about its own vertical axis, such as the Grand Top
   * roof or a ring hung under it. `turns` is whole turns per loop.
   */
  addSpin(node, { turns = 1, phase = 0 } = {}) {
    this._label(node, "spin");
    const entry = { node, turns, phase, base: node.rotation.y, kicks: [] };
    this.spins.push(entry);
    this._channel(node, ["quaternion"], phase);
    return entry;
  }

  /**
   * A short surge on a wheel or a spin: the part speeds up to about 1 + gain
   * times its slow pace, then settles back on the loop. Live-only, so the
   * baked clip stays a clean repeat.
   */
  kick(entry, { gain = 6, dur = 6 } = {}) {
    if (!entry) return;
    if (!entry.kicks) entry.kicks = [];
    entry.kicks.push({ start: this._lastT, dur, gain });
  }

  /** Extra angle from any live kicks, so the part keeps turning as it settles. */
  _kickAngle(entry, t) {
    if (this._bake || !entry || !entry.kicks || !entry.kicks.length) return 0;
    const omega = (TAU * entry.turns) / LOOP_SECONDS;
    let extra = 0;
    for (const k of entry.kicks) {
      let x = (t - k.start) / k.dur;
      if (x <= 0) continue;
      if (x > 1) x = 1;
      // integral of sin^2(pi x): the surge eases in and out
      extra += omega * k.gain * k.dur * (x / 2 - Math.sin(TAU * x) / (2 * TAU));
    }
    return extra;
  }

  /** A live-only callback for one-way motion such as walkers; not in the clip. */
  addLive(fn) {
    this.live.push(fn);
  }

  /**
   * A flag on its own pivot: the cloth runs out along local +x from a hoist at
   * the node origin, so the whole flag swings about the pole and lifts a touch.
   * `rate` is flaps per loop.
   */
  addFlap(node, { phase = 0, amp = 0.42, lift = 0.1, rate = 12 } = {}) {
    this._label(node, "flap");
    this.flaps.push({ node, phase, amp, lift, rate, base: node.rotation.clone() });
    this._channel(node, ["quaternion"], phase);
  }

  /** The shared clock the lamp materials read for their chase. */
  addChase(clock) {
    this.chase = clock;
  }

  /** A hanging sign or a lamp string that sways on its post. */
  addBob(node, phase = 0, amp = 0.09) {
    this.bobs.push({ node, phase, amp });
    this._channel(node, ["quaternion"], phase);
  }

  /** Put every moving part at its pose for time `t` in seconds. */
  update(t) {
    this._lastT = t;
    const u = t / LOOP_SECONDS;

    for (const jet of this.jets) {
      const p = jet.phase;
      const reach = 0.92 + 0.1 * Math.sin(TAU * 8 * u + p) + 0.05 * Math.sin(TAU * 21 * u + p * 1.7);
      const wide = 0.88 + 0.16 * Math.sin(TAU * 11 * u + p * 2.3) + 0.06 * Math.sin(TAU * 5 * u + p);
      jet.node.scale.set(jet.base.x * reach, jet.base.y * wide, jet.base.z * wide);
      jet.node.rotation.set(
        0,
        0.05 * Math.sin(TAU * 6 * u + p),
        0.035 * Math.sin(TAU * 9 * u + p * 0.6),
      );
    }

    for (const crane of this.cranes) {
      const p = crane.phase;
      crane.slew.rotation.y = crane.baseYaw + 0.55 * Math.sin(TAU * u + p);
      crane.swing.rotation.z = 0.085 * Math.sin(TAU * 3 * u + p);
      crane.swing.rotation.x = 0.05 * Math.sin(TAU * 5 * u + p * 1.4);
    }

    for (const swing of this.swings) {
      const p = swing.phase;
      swing.node.rotation.z = 0.13 * Math.sin(TAU * 4 * u + p);
      swing.node.rotation.x = 0.06 * Math.sin(TAU * 7 * u + p * 1.3);
    }

    for (const wheel of this.wheels) {
      wheel.node.rotation.z = wheel.base + TAU * wheel.turns * u + wheel.phase + this._kickAngle(wheel, t);
    }

    for (const rider of this.counters) {
      const d = rider.driver;
      rider.node.rotation.z = rider.base - (TAU * d.turns * u + d.phase + this._kickAngle(d, t));
    }

    for (const spin of this.spins) {
      spin.node.rotation.y = spin.base + TAU * spin.turns * u + spin.phase + this._kickAngle(spin, t);
    }

    for (const flap of this.flaps) {
      const w = TAU * flap.rate * u + flap.phase;
      const swing = Math.sin(w) + 0.35 * Math.sin(2 * w + 0.7);
      flap.node.rotation.y = flap.base.y + flap.amp * swing;
      flap.node.rotation.z = flap.base.z + flap.lift * Math.sin(w + 1.3);
    }

    // the lamps read the chase clock in their shader, so the wave runs through
    // every bulb in the yard and still closes the loop
    if (this.chase) this.chase.value = TAU * CHASE_SWEEPS * u;

    for (const bob of this.bobs) {
      const p = bob.phase;
      bob.node.rotation.z = bob.amp * Math.sin(TAU * 3 * u + p);
      bob.node.rotation.x = bob.amp * 0.55 * Math.sin(TAU * 5 * u + p * 1.3);
    }

    for (const fn of this.live) fn(t, u);
  }

  /** Undo the last sampled pose, so the exported rest pose is clean. */
  reset() {
    for (const target of this.targets) {
      target.node.quaternion.copy(target.restQuat);
      target.node.scale.copy(target.restScale);
    }
  }

  /** Bake the loop into one clip whose tracks target the named moving nodes. */
  loopClip() {
    if (!this.targets.length) return null;

    const steps = Math.round(LOOP_SECONDS * KEYS_PER_SECOND);
    const times = [];
    const values = this.targets.map((target) => target.props.map(() => []));

    this._bake = true;
    for (let i = 0; i <= steps; i++) {
      const t = (i / steps) * LOOP_SECONDS;
      times.push(t);
      this.update(t);
      this.targets.forEach((target, k) => {
        target.props.forEach((prop, q) => {
          const into = values[k][q];
          if (prop === "quaternion") target.node.quaternion.toArray(into, into.length);
          else target.node.scale.toArray(into, into.length);
        });
      });
    }
    this._bake = false;

    const tracks = [];
    this.targets.forEach((target, k) => {
      target.props.forEach((prop, q) => {
        const name = `${target.node.name}.${prop}`;
        tracks.push(
          prop === "quaternion"
            ? new THREE.QuaternionKeyframeTrack(name, times, values[k][q])
            : new THREE.VectorKeyframeTrack(name, times, values[k][q]),
        );
      });
    });

    this.reset();
    return new THREE.AnimationClip("riverwatch-loop", LOOP_SECONDS, tracks);
  }
}
