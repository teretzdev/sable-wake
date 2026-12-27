import * as THREE from "three";

const TAU = Math.PI * 2;

/** One loop of every moving part. Keep every frequency a whole multiple of it. */
export const LOOP_SECONDS = 24;

// glTF has no procedural animation, so the loop is baked at this many keys a
// second: fast enough for the flame flicker, small enough to keep the GLB lean.
const KEYS_PER_SECOND = 12;

/**
 * The scene's looping motion: flamethrower jets flicker, crane jibs slew, and
 * the bales on the hooks swing. The live scene calls `update(t)` once a frame;
 * the GLB exporter calls `loopClip()` once, which samples the same maths into
 * an AnimationClip, so the viewer plays exactly what the browser shows.
 */
export class Motion {
  constructor() {
    this.jets = [];
    this.cranes = [];
    this.swings = [];
    this.targets = [];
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

  /** Put every moving part at its pose for time `t` in seconds. */
  update(t) {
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
