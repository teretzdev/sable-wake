// Convert the Ironhold mecha component kit (pure box/cylinder data) into JSON for Unity.
// Run: node scripts/export-unity-mech-kit.mjs
// Source: docs/reference/ironhold-3d-ring/mech-components.mjs and mech-roster-40.mjs
// Output: Assets/StreamingAssets/data/mech-kit.json and mech-roster.json (Sable-Wake Unity project)
// The old unity/Breachline project keeps its own copies in unity/Breachline/Assets/StreamingAssets.

import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const REF = path.join(ROOT, 'docs/reference/ironhold-3d-ring');
const OUT_DIR = path.join(ROOT, 'Assets/StreamingAssets/data');

const kit = await import(path.join(REF, 'mech-components.mjs'));
const roster = await import(path.join(REF, 'mech-roster-40.mjs'));

const {
  MAT_COLORS, EMISSIVE_MATS, GLASS_MATS, KIT_GROUPS, KIT, KIT_SAMPLES, MECH_CLASSES,
  MECH_ROSTER, RUNNER_CLASSES, RUNNER_RANGE, bakeComponent,
} = kit;

// One part -> { group, name, note, mountY, gait, pair, side, boxes, cyls, muzzles }.
// pair parts and single side parts are already baked to their final sides.
const parts = {};
for (const [id, comp] of Object.entries(KIT)) {
  const baked = bakeComponent(comp);
  parts[id] = {
    group: comp.group,
    name: comp.name,
    note: comp.note ?? '',
    mountY: comp.mountY ?? null,
    gait: comp.gait ?? null,
    pair: !!comp.pair,
    side: comp.side ?? 1,
    boxes: baked.boxes,
    cyls: baked.cyls,
    muzzles: baked.muzzles ?? [],
  };
}

const groupCounts = {};
for (const p of Object.values(parts)) groupCounts[p.group] = (groupCounts[p.group] || 0) + 1;

const kitOut = {
  meta: {
    kitParts: Object.keys(parts).length,
    groups: KIT_GROUPS.length,
    bakeNote: 'boxes/cyls/muzzles are baked from bakeComponent(KIT[id]); pair parts include both sides. Units: metres. Frames: legs on the ground under the mech, feet at y=0, facing +z, mountY = top of leg mount collar; other parts in torso frame (origin at the hip mount seam, +y up, +z front), lifted by legs.mountY.',
    groupCounts,
  },
  matColors: MAT_COLORS,
  emissiveMats: EMISSIVE_MATS,
  glassMats: [...GLASS_MATS],
  groups: KIT_GROUPS,
  parts,
  samples: KIT_SAMPLES,
  mechClasses: MECH_CLASSES,
  mechRoster: MECH_ROSTER,
  runnerClasses: RUNNER_CLASSES,
  runnerRange: RUNNER_RANGE,
};

const validation = roster.validateRoster();
const rosterOut = {
  stats: roster.ROSTER_STATS,
  validation,
  mocapSources: roster.MOCAP_SOURCES,
  kindMeta: roster.KIND_META,
  abilityCategories: roster.ABILITY_CATEGORIES,
  aiBehaviorTypes: roster.AI_BEHAVIOR_TYPES,
  aiConfidenceLevels: roster.AI_CONFIDENCE_LEVELS,
  aiPickTypes: roster.AI_PICK_TYPES,
  aiStateLoop: roster.AI_STATE_LOOP,
  aiLoopProfiles: roster.AI_LOOP_PROFILES,
  mechs: roster.MECHA_40,
};

fs.mkdirSync(OUT_DIR, { recursive: true });
const kitFile = path.join(OUT_DIR, 'mech-kit.json');
const rosterFile = path.join(OUT_DIR, 'mech-roster.json');
const kitText = JSON.stringify(kitOut);
const rosterText = JSON.stringify(rosterOut);
fs.writeFileSync(kitFile, kitText);
fs.writeFileSync(rosterFile, rosterText);

// Verify what was written.
const kitBack = JSON.parse(fs.readFileSync(kitFile, 'utf8'));
const rosterBack = JSON.parse(fs.readFileSync(rosterFile, 'utf8'));
const wantGroups = { legs: 40, torso: 48, shoulders: 37, arms: 17, back: 40, shoulderWeapon: 24, handWeapon: 122, shield: 20, extra: 26 };
const checks = [
  ['kit parts 374', Object.keys(kitBack.parts).length === 374, Object.keys(kitBack.parts).length],
  ['groups 9', kitBack.groups.length === 9, kitBack.groups.length],
  ['group counts', JSON.stringify(kitBack.meta.groupCounts) === JSON.stringify(wantGroups), JSON.stringify(kitBack.meta.groupCounts)],
  ['samples 14', kitBack.samples.length === 14, kitBack.samples.length],
  ['mech classes 8', kitBack.mechClasses.length === 8, kitBack.mechClasses.length],
  ['roster specs 17', Object.keys(kitBack.mechRoster).length === 17, Object.keys(kitBack.mechRoster).length],
  ['runner classes 6', kitBack.runnerClasses.length === 6, kitBack.runnerClasses.length],
  ['mechs 46', rosterBack.mechs.length === 46, rosterBack.mechs.length],
  ['attack loops 460', rosterBack.stats.attackLoops === 460, rosterBack.stats.attackLoops],
  ['roster validation ok', rosterBack.validation.ok === true, JSON.stringify(rosterBack.validation.errors)],
];
let failed = false;
for (const [name, ok, got] of checks) {
  console.log(`${ok ? 'OK  ' : 'FAIL'} ${name} (${got})`);
  if (!ok) failed = true;
}
console.log(`mech-kit.json    ${kitText.length} bytes (${(kitText.length / 1048576).toFixed(2)} MB)`);
console.log(`mech-roster.json ${rosterText.length} bytes (${(rosterText.length / 1048576).toFixed(2)} MB)`);
if (failed) process.exitCode = 1;
