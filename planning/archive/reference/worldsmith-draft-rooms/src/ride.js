import * as THREE from "three";
import { RING, BIG_RIDES, HELTER_ROUTE, SHOWGROUND } from "./plan.js";
import { WALL_BASE } from "./mapWall.js";

const TAU = Math.PI * 2;

/** Eye height above the chute board while riding, and while stood on the mat. */
const EYE_RIDE = 1.25;
const EYE_STAND = 1.7;

/** Ride a little out from the middle of the tower chute, clear of the klown face. */
const SPIRAL_OUT = 0.58;

/** Looking this far on, in metres of chute, sets the aim of the camera. */
const LOOK_AHEAD = 3.0;

/** Aim a little below the eye line, so the camera watches the board ahead. */
const LOOK_DROP = 0.75;

/** Steady slide speed in metres a second; the duration is set from the length. */
const RIDE_SPEED = 4.3;

/**
 * The helter-skelter as a camera course: the spiral round the tower from the
 * top deck, the drop out onto the walkway, the full lap of the bowl and the run
 * out onto the mat. It is built from the same plan numbers as the built chute,
 * so the ride follows the board exactly and the tests can check it with no scene.
 */
export function helterRideCourse(baseY = WALL_BASE) {
  const site = BIG_RIDES.find((r) => r.id === "helter");
  const route = HELTER_ROUTE;
  const yaw = site.yaw;
  const c = Math.cos(yaw);
  const s = Math.sin(yaw);
  /** A tower-local point, on the pad. */
  const towerAt = (x, y, z) =>
    new THREE.Vector3(site.x + x * c + z * s, baseY + y, site.z - x * s + z * c);

  const h = 10.4;
  const turns = 1.15;
  // the spiral round the tower: the same line as the chute in bigrides.js
  const spiralY = (u) => h - 0.2 - u * (h - 0.6 - (route.top + 0.7));
  const spiralAt = (u) => {
    const a = u * turns * TAU;
    // the klown face board hangs at 2.6 m from the mast, 0.9 m over the board,
    // so the ride keeps to the outer half of the chute and passes under its edge
    const r = 2.5 + u * 0.6 + SPIRAL_OUT;
    return towerAt(Math.cos(a) * r, spiralY(u), Math.sin(a) * r);
  };
  const lapAt = (t) => {
    const a = route.from + t * route.laps * TAU;
    return new THREE.Vector3(
      RING.x + Math.cos(a) * route.radius,
      baseY + route.top + (route.bottom - route.top) * t,
      RING.z + Math.sin(a) * route.radius,
    );
  };

  const exit = spiralAt(1);
  const join = lapAt(0);
  const end = lapAt(1);
  const endA = route.from + route.laps * TAU;
  // the landing mat: 1 m out from the end of the lap, on the walkway
  const mat = new THREE.Vector3(
    RING.x + Math.cos(endA) * (route.radius + 1.0),
    baseY + 0.5,
    RING.z + Math.sin(endA) * (route.radius + 1.0),
  );

  const UP = new THREE.Vector3(0, EYE_RIDE, 0);
  const points = [];
  // the turn round the tower from the top deck
  for (let i = 0; i <= 72; i++) points.push(spiralAt(i / 72).add(UP));
  // the approach out to the walkway
  for (let i = 1; i <= 24; i++) points.push(exit.clone().lerp(join, i / 24).add(UP));
  // the lap of the bowl, dropping all the way
  for (let i = 1; i <= 240; i++) points.push(lapAt(i / 240).add(UP));
  // the run out onto the mat, then up to standing height
  for (let i = 1; i <= 12; i++) points.push(end.clone().lerp(mat, i / 12).add(UP));
  const stand = new THREE.Vector3(mat.x, baseY + EYE_STAND, mat.z);
  points.push(stand);

  const curve = new THREE.CatmullRomCurve3(points, false, "centripetal");
  curve.arcLengthDivisions = 1200;
  const length = curve.getLength();
  const duration = Math.round((length / RIDE_SPEED) * 10) / 10;
  // at the mat the camera aims along the walkway, the way the line runs on
  const endLook = new THREE.Vector3(
    mat.x - Math.sin(endA) * 7,
    baseY + 1.5,
    mat.z + Math.cos(endA) * 7,
  );

  return {
    curve,
    length,
    duration,
    start: points[0].clone(),
    mat: mat.clone(),
    stand,
    endLook,
    baseY,
  };
}

/**
 * A second camera course for the mirror tunnel: in from the Bookmaker's Row
 * side, through the bent tube of mirrors, out into the big top for one lap
 * under the striped roof, then to a stop in the middle of the ring. It uses the
 * same pose and easing as the helter-skelter, with a flatter look so the tunnel
 * rings and the big top roof fill the view.
 */
export function tunnelRideCourse(baseY = WALL_BASE) {
  const [from, to] = SHOWGROUND.tunnel;
  const span = Math.hypot(to.x - from.x, to.z - from.z);
  const dir = { x: (to.x - from.x) / span, z: (to.z - from.z) / span };
  const side = { x: -dir.z, z: dir.x };
  const bend = 1.8;
  const bays = 4;
  const EYE = 1.62;
  const pathAt = (f) => {
    const wobble = Math.sin(f * Math.PI) * bend;
    return { x: from.x + (to.x - from.x) * f + side.x * wobble, z: from.z + (to.z - from.z) * f + side.z * wobble };
  };

  const points = [];
  // a little way back from the mouth, at walk height
  for (let i = 0; i <= 8; i++) {
    const back = 2.4 * (1 - i / 8);
    points.push(new THREE.Vector3(from.x - dir.x * back, baseY + EYE + 0.05, from.z - dir.z * back));
  }
  // through the bent tube of mirrors, over the floor board
  for (let i = 1; i <= 16; i++) {
    const p = pathAt(i / 16);
    points.push(new THREE.Vector3(p.x, baseY + EYE, p.z));
  }

  // out into the big top, one lap round the ring under the roof, then in to the
  // middle where the ride stops facing the porch and the bowl beyond it
  const top = SHOWGROUND.bigTop;
  const mouthAng = Math.atan2(to.z - top.z, to.x - top.x);
  const loopR = 3.9;
  const mouth = new THREE.Vector3(to.x, baseY + EYE, to.z);
  const entry = new THREE.Vector3(
    top.x + Math.cos(mouthAng) * loopR,
    baseY + 2.0,
    top.z + Math.sin(mouthAng) * loopR,
  );
  for (let i = 1; i <= 10; i++) points.push(mouth.clone().lerp(entry, i / 10));
  for (let i = 1; i <= 72; i++) {
    const f = i / 72;
    const a = mouthAng + f * TAU;
    points.push(
      new THREE.Vector3(
        top.x + Math.cos(a) * loopR,
        baseY + 2.0 + 0.25 * Math.sin(f * Math.PI),
        top.z + Math.sin(a) * loopR,
      ),
    );
  }
  const stand = new THREE.Vector3(top.x, baseY + EYE_STAND, top.z);
  const lapEnd = entry.clone();
  for (let i = 1; i <= 10; i++) points.push(lapEnd.lerp(stand, i / 10));

  const curve = new THREE.CatmullRomCurve3(points, false, "centripetal");
  curve.arcLengthDivisions = 1200;
  const length = curve.getLength();
  const duration = Math.round((length / 3.2) * 10) / 10;
  const lookAng = Math.atan2(RING.z - top.z, RING.x - top.x);
  const endLook = new THREE.Vector3(
    top.x + Math.cos(lookAng) * 7,
    baseY + 1.5,
    top.z + Math.sin(lookAng) * 7,
  );

  return {
    curve,
    length,
    duration,
    start: points[0].clone(),
    stand,
    endLook,
    baseY,
    lookAhead: 3.6,
    lookDrop: 0.22,
  };
}

/**
 * Ease the ride: a soft start on the deck, a steady run, a soft stop on the mat.
 * `p` is time progress from 0 to 1.
 */
export function rideProgress(p) {
  const t = Math.min(1, Math.max(0, p));
  return t * t * (3 - 2 * t);
}

/**
 * Where the camera sits and what it looks at, `p` of the way through the ride
 * (time progress from 0 to 1). Near the end the aim lifts from the mat to the
 * walkway ahead, so the orbit controls take over level.
 */
export function helterRidePose(course, p) {
  const t = Math.min(1, Math.max(0, p));
  const u = rideProgress(t);
  const pos = course.curve.getPointAt(u);
  const ahead = Math.min(1, u + (course.lookAhead ?? LOOK_AHEAD) / course.length);
  const look = course.curve.getPointAt(ahead);
  look.y -= course.lookDrop ?? LOOK_DROP;
  const settle = THREE.MathUtils.smoothstep(t, 0.9, 1);
  look.lerp(course.endLook, settle);
  if (t >= 1) pos.copy(course.curve.getPointAt(1));
  return { pos, look };
}
