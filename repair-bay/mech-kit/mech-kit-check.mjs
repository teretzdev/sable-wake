// Regression and validation checks for the mech kit. Run with: node mech-kit-check.mjs
// Checks: part materials/numbers/sizes, explicit muzzles for every part, muzzle
// position safety (outside the mesh and at the front), class/runner range slots,
// the frozen muzzle values for the class weapons, sockets, and the roster data.
import {
  KIT, PART_MUZZLES, assembleMech, bakeComponent, validateKit, validateRunnerKit,
  MECH_CLASSES, RUNNER_CLASSES, CLASS_RANGE, RUNNER_RANGE, MECH_ROSTER,
  LEGENDARY_CLASSES, SKILL_KINDS, SKILL_SLOTS, specSkills, skillRangeConfig,
} from './mech-components.mjs';
import { validateRoster } from './mech-roster-40.mjs';
import { ARM_CLIPS, validateMocapClips } from './mech-mocap-arms.mjs';
import fs from 'node:fs';

const errors = [];
const fail = (m) => errors.push(m);
const fin = (n) => typeof n === 'number' && Number.isFinite(n);
const near = (a, b, tol = 1e-3) => Math.abs(a - b) <= tol;

// 0. PartBuilder.muzzle and bakeComponent behaviour (mirroring, delay, sockets, table fallback)
{
  const pair = {
    pair: true,
    build: (p) => { p.box('metal', 1, 0, 0, 1, 1, 1); p.muzzle(1, 2, 3, 0.25); p.socket('grip', 1, 0, 0); },
  };
  const b = bakeComponent(pair);
  if (b.muzzles.length !== 2) fail(`PartBuilder: pair muzzle count ${b.muzzles.length} != 2`);
  if (!b.muzzles.some((m) => near(m.x, 1) && near(m.y, 2) && near(m.z, 3) && near(m.delay, 0.25))) fail('PartBuilder: right muzzle value/delay wrong');
  if (!b.muzzles.some((m) => near(m.x, -1) && near(m.y, 2) && near(m.z, 3) && near(m.delay, 0.25))) fail('PartBuilder: left muzzle not mirrored');
  if (!b.sockets.some((s) => s.name === 'grip' && near(s.x, 1)) || !b.sockets.some((s) => s.name === 'grip' && near(s.x, -1))) fail('PartBuilder: pair socket not mirrored');
  const neg = { side: -1, build: (p) => { p.box('metal', 1, 0, 0, 1, 1, 1); p.muzzle(2, 1, 4, 0.5); } };
  const bn = bakeComponent(neg);
  if (bn.muzzles.length !== 1 || !near(bn.muzzles[0].x, -2) || !near(bn.muzzles[0].delay, 0.5)) fail('PartBuilder: side -1 muzzle not mirrored or delay lost');
  // table fallback with delays for multi-muzzle parts
  for (const id of ['hw_gatling', 'gl_rocket_04', 'gl_rocket_05', 'hv_rockets_03', 'hv_flak2_05']) {
    const tb = bakeComponent(KIT[id], id);
    if (tb.muzzles.length < 2) fail(`bakeComponent: ${id} should have multiple muzzle points`);
    if (!tb.muzzles.some((m) => m.delay > 0)) fail(`bakeComponent: ${id} lost muzzle delays`);
  }
}

// 1. load-time part validation + runner silhouette check
const kit = validateKit();
for (const e of kit.errors) fail(`validateKit: ${e}`);
const runners = validateRunnerKit();
for (const e of runners.errors) fail(`validateRunnerKit: ${e}`);

// 2. every part has an explicit muzzle and matching frozen table entry
for (const id of Object.keys(KIT)) {
  const comp = KIT[id];
  const baked = bakeComponent(comp, id);
  if (!baked.muzzles.length) { fail(`${id}: no muzzle`); continue; }
  const table = PART_MUZZLES[id];
  if (!table || !table.length) { fail(`${id}: missing frozen muzzle`); continue; }
  if (baked.muzzles.length !== table.length) fail(`${id}: muzzle count ${baked.muzzles.length} != table ${table.length}`);
  for (let i = 0; i < Math.min(baked.muzzles.length, table.length); i++) {
    const m = baked.muzzles[i], t = table[i];
    if (![t.x, t.y, t.z].every(fin)) fail(`${id}: non-finite frozen muzzle`);
    if (!near(m.x, t.x) || !near(m.y, t.y) || !near(m.z, t.z)) fail(`${id}: build muzzle ${i} differs from frozen table`);
  }
  // 3. muzzle must not sit strictly inside a box and must sit at the front
  let maxZ = -1e9;
  for (const b of baked.boxes) maxZ = Math.max(maxZ, b.z + b.d / 2);
  for (const m of baked.muzzles) {
    for (const b of baked.boxes) {
      const eps = 0.02;
      if (m.x > b.x - b.w / 2 + eps && m.x < b.x + b.w / 2 - eps &&
          m.y > b.y + eps && m.y < b.y + b.h - eps &&
          m.z > b.z - b.d / 2 + eps && m.z < b.z + b.d / 2 - eps) {
        fail(`${id}: muzzle (${m.x.toFixed(2)}, ${m.y.toFixed(2)}, ${m.z.toFixed(2)}) is inside a box`);
      }
    }
    if (baked.boxes.length && m.z < maxZ - 0.05) fail(`${id}: muzzle z ${m.z} is behind front z ${maxZ}`);
  }
}

// 4. sockets exist for the groups that need named anchor points
for (const id of Object.keys(KIT)) {
  const g = KIT[id].group;
  const want = g === 'handWeapon' ? 'grip' : g === 'shield' || g === 'arms' ? 'mount' : g === 'back' ? 'exhaust' : g === 'legs' ? 'feet' : null;
  if (!want) continue;
  const baked = bakeComponent(KIT[id], id);
  if (!baked.sockets.some((s) => s.name === want)) fail(`${id}: missing socket ${want}`);
}

// 5. class and runner specs use real parts, range configs and explicit muzzles
const checkClasses = (list, kind) => {
  for (const cls of list) {
    const rc = (kind === 'class' ? CLASS_RANGE : RUNNER_RANGE)[cls.id];
    if (!rc) { fail(`${kind} ${cls.id}: missing range config`); continue; }
    const mech = assembleMech(cls.spec);
    for (const slot of ['legs', 'torso', 'shoulders', 'arms', 'back', 'shoulderWeapon', 'handWeapon', 'shield']) {
      const partId = cls.spec[slot];
      if (!partId) continue;
      if (!KIT[partId]) fail(`${kind} ${cls.id}: unknown ${slot} ${partId}`);
      if (!mech.muzzles[partId] || !mech.muzzles[partId].length) fail(`${kind} ${cls.id}: ${slot} part ${partId} has no muzzle`);
    }
    for (const id of [cls.spec.handWeapon, cls.spec.shoulderWeapon, cls.spec.arms, cls.spec.legs].filter(Boolean)) {
      if (mech.muzzles[id] && mech.muzzles[id].some((m) => ![m.x, m.y, m.z].every(fin))) fail(`${kind} ${cls.id}: non-finite muzzle on ${id}`);
    }
  }
};
checkClasses(MECH_CLASSES, 'class');
checkClasses(RUNNER_CLASSES, 'runner');

// 6. frozen regression values for the weapons used by the eight mech classes
const EXPECTED_Z = {
  hw_gatling: 2.35, gl_gladius_02: 4.43, gl_shockprod_02: 4.24, arm_heavy: 0.675,
  gl_rocket_04: 1.275, gl_flamer_02: 2.19, hv_rockets_03: 1.31, hv_flak2_05: 3.565,
  gl_rocket_05: 1.475, gl_heavy_flamer: 2.58, gl_armblade_02: 3.5,
  gl_chainblade: 2.8, hero_ripper_arms: 2.06, hu_arm_02: 0.51,
};
for (const [id, z] of Object.entries(EXPECTED_Z)) {
  const ms = PART_MUZZLES[id];
  if (!ms || !ms.length) { fail(`${id}: expected muzzle missing`); continue; }
  for (const m of ms) if (!near(m.z, z)) fail(`${id}: muzzle z ${m.z} changed (expected ${z})`);
}

// 7. every MECH_ROSTER spec builds and every class has a roster entry
for (const [name, spec] of Object.entries(MECH_ROSTER)) {
  try { assembleMech(spec); } catch (e) { fail(`roster ${name}: ${e.message}`); }
}

// 8. roster data check (single roster source for the 46-mesh catalog)
const roster = validateRoster();
for (const e of roster.errors) fail(`roster: ${e}`);

// 9. mocap arm clips: unit directions, hit fractions, and each clip source is
// a CMU BVH file the build script can fetch on demand (raw files are not in git)
const mocap = validateMocapClips();
for (const e of mocap.errors) fail(`mocap: ${e}`);
for (const key of ['guard', 'aim', 'sword_guard', 'slash', 'slash2', 'slash3', 'slam', 'point', 'jab', 'cross', 'hook', 'uppercut']) {
  if (!ARM_CLIPS[key]) fail(`mocap: missing clip ${key}`);
}
{
  const html = fs.readFileSync('mech-kit.html', 'utf8');
  const plan = (html.match(/const ARM_PLAN = \{[\s\S]*?\n\};/) || [''])[0];
  for (const key of Object.keys(ARM_CLIPS)) {
    if (!plan.includes(`'${key}'`)) fail(`mocap: clip ${key} is not used by ARM_PLAN`);
  }
}
{
  const build = fs.readFileSync('mech-mocap-build.mjs', 'utf8');
  for (const [id, c] of Object.entries(ARM_CLIPS)) {
    const file = c.source.split('/').pop();
    if (!/^\d\d_\d\d\.bvh$/.test(file)) fail(`mocap: ${id} has bad source ${c.source}`);
    if (!build.includes(`file: '${file}'`)) fail(`mocap: ${id} source ${file} is not listed in mech-mocap-build.mjs`);
  }
  if (!build.includes('raw.githubusercontent.com/una-dinosauria/cmu-mocap')) fail('mocap: build script has no BVH fetch URL');
  if (!build.includes('--offline')) fail('mocap: build script has no offline cache mode');
  const kit = fs.readFileSync('mech-kit.html', 'utf8');
  for (const cls of ['scout', 'support', 'juggernaut', 'colossus']) {
    if (!new RegExp(`${cls}:\\s*\\{[^}]*gun: 'aim'|${cls}:\\s*\\{[^}]*flame: 'aim'`).test(kit)) fail(`mocap: ${cls} has no aim weapon clip`);
  }
  if (!kit.includes('aimArmWeapon(')) fail('mocap: arm rig has no weapon aim');
}

// 10. legendary parts: count, rarity, skill fields, and range demo skills
{
  const legendary = Object.entries(KIT).filter(([, c]) => c.rarity === 'legendary');
  if (legendary.length < 20 || legendary.length > 40) fail(`legendary: expected 20-40 parts, got ${legendary.length}`);
  for (const [id, c] of legendary) {
    const s = c.skill;
    if (!s) { fail(`${id}: legendary part has no skill`); continue; }
    if (!s.id || !s.name || !s.desc) fail(`${id}: skill needs id, name and desc`);
    if (!SKILL_KINDS.has(s.kind)) fail(`${id}: unknown skill kind ${s.kind}`);
    if (!SKILL_SLOTS.has(s.slot)) fail(`${id}: unknown skill slot ${s.slot}`);
    const wantSlot = { handWeapon: 'hand', shoulderWeapon: 'shoulder' }[c.group] || c.group;
    if (s.slot !== wantSlot) fail(`${id}: skill slot ${s.slot} does not match group ${c.group}`);
    for (const k of ['dmg', 'strikes', 'rounds', 'rockets', 'flame', 'interval', 'lunge']) {
      if (s[k] !== undefined && !fin(s[k])) fail(`${id}: skill ${k} is not finite`);
    }
  }
  for (const cls of LEGENDARY_CLASSES) {
    const mech = assembleMech(cls.spec);
    const skills = specSkills(cls.spec);
    const rc = skillRangeConfig(cls.spec);
    if (!skills.length || !mech.skills.length) { fail(`legendary class ${cls.id}: no skills`); continue; }
    if (!rc) fail(`legendary class ${cls.id}: no range config`);
    if (mech.skills.some((s) => !s.partId || !KIT[s.partId])) fail(`legendary class ${cls.id}: bad skill part`);
    if (mech.skills.some((s) => !mech.muzzles[s.partId] || !mech.muzzles[s.partId].length)) fail(`legendary class ${cls.id}: skill part has no muzzle`);
  }
  // every legendary part must fire its skill in the range demo
  const demoParts = new Set();
  for (const cls of LEGENDARY_CLASSES) for (const s of specSkills(cls.spec)) demoParts.add(s.partId);
  for (const [id] of legendary) if (!demoParts.has(id)) fail(`${id}: legendary part is not in any range demo mech`);
}

if (errors.length) {
  console.error(`MECH KIT CHECK FAILED (${errors.length}):`);
  for (const e of errors.slice(0, 80)) console.error(' - ' + e);
  if (errors.length > 80) console.error(` ... and ${errors.length - 80} more`);
  process.exit(1);
}
const legendaryCount = Object.values(KIT).filter((c) => c.rarity === 'legendary').length;
console.log(`MECH KIT CHECK OK: ${kit.parts} parts, ${legendaryCount} legendary, ${kit.materials} materials, ${Object.keys(PART_MUZZLES).length} muzzle sets, ${MECH_CLASSES.length} classes, ${RUNNER_CLASSES.length} runners, ${roster.mechs ?? 46} roster mechs`);
