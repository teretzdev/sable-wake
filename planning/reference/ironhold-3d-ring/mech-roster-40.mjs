// IRONHOLD MECHA DEPOT — 46 original mecha on 20 mocap data sources.
// Base 40 mechs (2 per source) plus 6 light runner mechs: two legs,
// reverse-bent or extra-joint knees, and leg-shaped arms ("leg arms").
// Each mech has 10 looping attack clips (460 loops total) and an AI loop
// config shaped like Emerald AI 2025: Behavior, Animation Profile, Combat
// Actions, Ability Objects, Animation Events, Pick Type, Cooldowns and Phases.
// Data only: no 3D meshes or motion files are included here. Every mocap
// source has its own license; check it before shipping clips.

export const MOCAP_SOURCES = [
  { id: 'cmu', name: 'CMU Graphics Lab Motion Capture Database', kind: 'open', formats: 'BVH, ASF/AMC',
    motion: 'boxing, martial arts, sports, everyday actions',
    license: 'Free for all uses including commercial products; do not resell the data itself.' },
  { id: 'lafan1', name: 'Ubisoft La Forge Animation Dataset (LAFAN1)', kind: 'research', formats: 'BVH',
    motion: 'locomotion, aiming, obstacles, falls and get-ups, dance, fights',
    license: 'CC BY-NC-ND 4.0; non-commercial research terms — verify before shipping.' },
  { id: 'style100', name: '100STYLE', kind: 'research', formats: 'BVH',
    motion: '100 styled walk, run, sidestep and idle loops',
    license: 'Check 100STYLE Zenodo license terms before use.' },
  { id: 'sfu', name: 'SFU Motion Capture Database', kind: 'research', formats: 'BVH, FBX',
    motion: 'martial arts, sports, dance, everyday actions',
    license: 'Free for research only; no commercial products or resale.' },
  { id: 'hdm05', name: 'HDM05 Motion Database (Max Planck)', kind: 'research', formats: 'ASF/AMC, C3D',
    motion: 'boxing, kicking, locomotion, gestures, sports',
    license: 'CC BY-SA 3.0; check share-alike terms.' },
  { id: 'accad', name: 'ACCAD Motion Lab (Ohio State)', kind: 'research', formats: 'BVH, C3D, AMC/ASF',
    motion: 'dance, athletic actions, everyday motion, performance',
    license: 'Research sample data; check Ohio State terms.' },
  { id: 'totalcapture', name: 'TotalCapture', kind: 'research', formats: 'multi-view video, IMU, Vicon',
    motion: 'walking, acting, freestyle performance',
    license: 'Free for research only.' },
  { id: 'aistpp', name: 'AIST++ Dance Motion Dataset', kind: 'research', formats: 'NPZ / 3D pose',
    motion: 'street dance styles: breaking, popping, locking, house, jazz',
    license: 'Check AIST++ license; research/non-commercial terms apply.' },
  { id: 'amass', name: 'AMASS', kind: 'research', formats: 'SMPL/NPZ',
    motion: 'large unified mocap collection: locomotion, fights, dance, sports',
    license: 'Non-commercial scientific research and artistic use only.' },
  { id: 'movi', name: 'MoVi Dataset', kind: 'research', formats: 'markerless 3D pose',
    motion: 'varied full-body motion: dance, martial arts, walking, acting',
    license: 'Research dataset; check MoVi terms.' },
  { id: 'bandai', name: 'Bandai Namco Research Motion Dataset', kind: 'research', formats: 'motion data + labels',
    motion: 'fighting, dance and daily actions in styled takes (active, tired, happy)',
    license: 'Research dataset; check repository license.' },
  { id: 'kitml', name: 'KIT Motion-Language Dataset', kind: 'research', formats: 'BVH + language labels',
    motion: 'daily actions, gestures and locomotion with text instructions',
    license: 'Research dataset; check KIT terms.' },
  { id: 'eyesjapan', name: 'Eyes JAPAN Motion Capture Database', kind: 'research', formats: 'BVH',
    motion: 'daily actions, sports, dance and martial arts',
    license: 'Research dataset; check Eyes JAPAN terms.' },
  { id: 'dancedb', name: 'DanceDB', kind: 'research', formats: 'BVH',
    motion: 'dance and performance motion capture',
    license: 'Research dataset; check DanceDB terms.' },
  { id: 'dfaust', name: 'DFAUST Mocap Dataset', kind: 'research', formats: 'BVH / FBX (via DFAUST/AMASS)',
    motion: 'jumping, falling, walking, dancing and dynamic actions',
    license: 'Research dataset; check MPI terms.' },
  { id: 'mixamo', name: 'Adobe Mixamo', kind: 'commercial-library', formats: 'FBX',
    motion: 'attack, idle, locomotion, magic and dance clips',
    license: 'Free to use with an Adobe account; royalty-free terms apply, no resale of clips.' },
  { id: 'rokoko', name: 'Rokoko Motion Library', kind: 'commercial-library', formats: 'FBX',
    motion: 'thousands of studio mocap clips: combat, locomotion, performance',
    license: 'Commercial marketplace licenses per asset; check each asset license.' },
  { id: 'actorcore', name: 'ActorCore (Reallusion)', kind: 'commercial-library', formats: 'FBX, BVH',
    motion: 'combat, locomotion, dance, daily motions, SLE loop packs',
    license: 'Commercial royalty-free license per motion pack; check product license.' },
  { id: 'truebones', name: 'Truebones Motion', kind: 'commercial-library', formats: 'FBX, BVH',
    motion: 'martial arts, creature and quadruped motion, zombie and monster clips',
    license: 'Commercial licenses per pack; check pack terms.' },
  { id: 'h36m', name: 'Human3.6M', kind: 'research', formats: 'C3D / 3D pose',
    motion: 'everyday human actions: posing, greeting, walking, sitting, waiting',
    license: 'Research-only license.' },
];

// Attack loop kinds and their default Ability Object settings.
export const KIND_META = {
  light:    { ability: 'Melee Damage',      root: 'in-place', weight: 1.5, hitbox: true },
  heavy:    { ability: 'Melee Damage',      root: 'in-place', weight: 0.8, hitbox: true },
  ranged:   { ability: 'Bullet Projectile', root: 'in-place', weight: 1.2, hitbox: false },
  burst:    { ability: 'Bullet Projectile', root: 'in-place', weight: 0.7, hitbox: false },
  aoe:      { ability: 'AOE',               root: 'in-place', weight: 0.5, hitbox: true },
  grab:     { ability: 'Grab',              root: 'root',     weight: 0.5, hitbox: true },
  dash:     { ability: 'Melee Damage',      root: 'root',     weight: 0.7, hitbox: true },
  counter:  { ability: 'Melee Damage',      root: 'in-place', weight: 0.5, hitbox: true, trigger: 'onBlock' },
  special:  { ability: 'Buff',              root: 'in-place', weight: 0.4, hitbox: true },
  finisher: { ability: 'AOE',               root: 'in-place', weight: 0.2, hitbox: true, condition: 'targetHpBelow35' },
};

export const ABILITY_CATEGORIES = [
  'Melee Damage', 'Bullet Projectile', 'Rocket Projectile', 'Beam', 'Flame',
  'AOE', 'Grab', 'Shield', 'Buff', 'Summon', 'Heal',
];

export const AI_BEHAVIOR_TYPES = ['Aggressive', 'Cautious', 'Coward', 'Passive'];
export const AI_CONFIDENCE_LEVELS = ['Coward', 'Brave', 'Foolhardy'];
export const AI_PICK_TYPES = ['Weighted', 'Ordered', 'Random'];
export const AI_COMBAT_ACTION_KEYS = ['block', 'dodge', 'strafe', 'switchTarget', 'randomCombatMovement'];

// The shared AI loop, in the same order Emerald AI runs its behavior and combat
// loop: detect -> caution (optional) -> chase -> combat loop -> react -> flee -> death.
export const AI_STATE_LOOP = [
  { id: 'Idle',    rule: 'Play idle list while no enemy is in the detection radius.' },
  { id: 'Detect',  rule: 'Enemy enters detection radius with line of sight: switch to combat idle and face it.' },
  { id: 'Cautious', rule: 'If cautionSeconds > 0: face enemy, play warning loop, wait cautionSeconds.' },
  { id: 'Chase',   rule: 'No attack loop fits the current band: move toward the enemy until a band is in range.' },
  { id: 'CombatLoop', loop: true, steps: [
    'Face target', 'Pick attack loop', 'Play attack loop', 'Fire CreateAbility event at hit frame',
    'Resolve ability', 'Start cooldown', 'React',
  ] },
  { id: 'React', options: ['block', 'dodge', 'strafe', 'switchTarget', 'randomCombatMovement', 'counter'] },
  { id: 'Flee',    rule: 'If hp <= fleeAtHp: run away, then re-enter Chase after the cooldown.' },
  { id: 'Death',   rule: 'hp <= 0: stop the loop, play death list, clear cooldowns.' },
  { id: 'Reset',   rule: 'Respawn: full hp, clear cooldowns, return to Idle.' },
];

const on = (chance, cooldown, extra = {}) => ({ enabled: true, chance, cooldown, ...extra });
const off = (extra = {}) => ({ enabled: false, chance: 0, cooldown: 0, ...extra });
const actions = (o) => ({
  block: { ...on(0, 0, { duration: 1.2 }), ...(o.block || {}) },
  dodge: { ...on(0, 0, { direction: 'lateral', distance: 2.4 }), ...(o.dodge || {}) },
  strafe: { ...on(0, 0, { dir: 'orbit' }), ...(o.strafe || {}) },
  switchTarget: { ...on(0, 0), ...(o.switchTarget || {}) },
  randomCombatMovement: { ...on(0, 0, { radius: 3 }), ...(o.randomCombatMovement || {}) },
});
const events = () => ({
  attack: 'CreateAbility',
  hitboxOn: 'EnableWeaponCollider',
  hitboxOff: 'DisableWeaponCollider',
  damaged: 'OnDamaged',
  blocked: 'OnBlocked',
  death: 'OnDeath',
});

// 10 shared AI loop profiles. Mechs point at one and may override simple fields.
export const AI_LOOP_PROFILES = {
  brawler: {
    behavior: 'Aggressive', confidence: 'Foolhardy', cautionSeconds: 0,
    detection: 24, lineOfSight: true, wanderType: 'Dynamic', wanderRadius: 5, fleeAtHp: 0,
    pickType: 'Weighted', attackCooldown: 0.35,
    bandRanges: { close: [0, 3.0], mid: [3.0, 7.5], far: [7.5, 18] },
    combatActions: actions({
      block: on(0.15, 5), dodge: on(0.30, 3.5), strafe: on(0.60, 2.0),
      switchTarget: off(), randomCombatMovement: on(0.50, 2.5, { radius: 2.5 }),
    }),
    phases: [{ atHp: 0.4, effect: 'attackCooldown x0.8; pickType -> Ordered' }],
    events: events(),
  },
  duelist: {
    behavior: 'Aggressive', confidence: 'Brave', cautionSeconds: 0.5,
    detection: 26, lineOfSight: true, wanderType: 'Dynamic', wanderRadius: 5, fleeAtHp: 0,
    pickType: 'Ordered', attackCooldown: 0.45,
    bandRanges: { close: [0, 3.1], mid: [3.1, 8.0], far: [8.0, 20] },
    combatActions: actions({
      block: on(0.45, 4.0, { duration: 1.0 }), dodge: on(0.35, 3.0), strafe: on(0.70, 1.8),
      switchTarget: off(), randomCombatMovement: on(0.40, 2.5, { radius: 3 }),
    }),
    phases: [{ atHp: 0.5, effect: 'finisher enabled; attackCooldown x0.9' }],
    events: events(),
  },
  skirmisher: {
    behavior: 'Cautious', confidence: 'Brave', cautionSeconds: 0.75,
    detection: 30, lineOfSight: true, wanderType: 'Dynamic', wanderRadius: 8, fleeAtHp: 0.22,
    pickType: 'Weighted', attackCooldown: 0.4,
    bandRanges: { close: [0, 3.0], mid: [3.0, 9.0], far: [9.0, 30] },
    combatActions: actions({
      block: on(0.10, 5.0), dodge: on(0.45, 3.0), strafe: on(0.80, 1.5),
      switchTarget: on(0.30, 6.0), randomCombatMovement: on(0.60, 2.0, { radius: 5 }),
    }),
    phases: [],
    events: events(),
  },
  gunner: {
    behavior: 'Aggressive', confidence: 'Brave', cautionSeconds: 0.3,
    detection: 34, lineOfSight: true, wanderType: 'Dynamic', wanderRadius: 6, fleeAtHp: 0.15,
    pickType: 'Weighted', attackCooldown: 0.5,
    bandRanges: { close: [0, 3.0], mid: [3.0, 10.0], far: [10.0, 38] },
    combatActions: actions({
      block: on(0.08, 6.0), dodge: on(0.20, 4.0), strafe: on(0.80, 1.5),
      switchTarget: on(0.35, 5.0), randomCombatMovement: on(0.45, 2.5, { radius: 4 }),
    }),
    phases: [{ atHp: 0.35, effect: 'attackCooldown x0.8; far band weight x1.5' }],
    events: events(),
  },
  artillery: {
    behavior: 'Passive', confidence: 'Brave', cautionSeconds: 1.0,
    detection: 40, lineOfSight: true, wanderType: 'Stationary', wanderRadius: 0, fleeAtHp: 0,
    pickType: 'Ordered', attackCooldown: 1.0, reactWhenAttacked: 'Aggressive',
    bandRanges: { close: [0, 3.2], mid: [3.2, 12.0], far: [12.0, 40] },
    combatActions: actions({
      block: off(), dodge: off(), strafe: off(),
      switchTarget: on(0.25, 8.0), randomCombatMovement: off(),
    }),
    phases: [],
    events: events(),
  },
  grappler: {
    behavior: 'Aggressive', confidence: 'Foolhardy', cautionSeconds: 0,
    detection: 24, lineOfSight: true, wanderType: 'Dynamic', wanderRadius: 4, fleeAtHp: 0,
    pickType: 'Weighted', attackCooldown: 0.55,
    bandRanges: { close: [0, 3.0], mid: [3.0, 8.0], far: [8.0, 18] },
    combatActions: actions({
      block: on(0.10, 6.0), dodge: on(0.25, 4.0), strafe: on(0.30, 3.0),
      switchTarget: off(), randomCombatMovement: on(0.40, 3.0, { radius: 2 }),
    }),
    phases: [{ atHp: 0.5, effect: 'grab cooldowns x0.6; dash weights x2' }],
    events: events(),
  },
  assassin: {
    behavior: 'Cautious', confidence: 'Brave', cautionSeconds: 0.4,
    detection: 32, lineOfSight: true, wanderType: 'Dynamic', wanderRadius: 9, fleeAtHp: 0.18,
    pickType: 'Weighted', attackCooldown: 0.35,
    bandRanges: { close: [0, 3.0], mid: [3.0, 9.0], far: [9.0, 30] },
    combatActions: actions({
      block: on(0.05, 6.0), dodge: on(0.55, 2.5), strafe: on(0.90, 1.2),
      switchTarget: on(0.50, 4.0), randomCombatMovement: on(0.70, 1.5, { radius: 6 }),
    }),
    phases: [],
    events: events(),
  },
  sentinel: {
    behavior: 'Cautious', confidence: 'Brave', cautionSeconds: 1.25,
    detection: 28, lineOfSight: true, wanderType: 'Stationary', wanderRadius: 0, fleeAtHp: 0.1,
    pickType: 'Ordered', attackCooldown: 0.7,
    bandRanges: { close: [0, 3.1], mid: [3.1, 8.0], far: [8.0, 26] },
    combatActions: actions({
      block: on(0.65, 3.0, { duration: 1.4 }), dodge: on(0.10, 5.0), strafe: on(0.20, 3.0),
      switchTarget: off(), randomCombatMovement: on(0.15, 4.0, { radius: 1.5 }),
    }),
    phases: [{ atHp: 0.3, effect: 'counter weight x2; attackCooldown x0.8' }],
    events: events(),
  },
  berserker: {
    behavior: 'Aggressive', confidence: 'Foolhardy', cautionSeconds: 0,
    detection: 26, lineOfSight: true, wanderType: 'Dynamic', wanderRadius: 4, fleeAtHp: 0,
    pickType: 'Weighted', attackCooldown: 0.5,
    bandRanges: { close: [0, 3.2], mid: [3.2, 8.0], far: [8.0, 20] },
    combatActions: actions({
      block: off(), dodge: on(0.08, 5.0), strafe: on(0.20, 4.0),
      switchTarget: off(), randomCombatMovement: on(0.35, 2.5, { radius: 3 }),
    }),
    phases: [{ atHp: 0.5, effect: 'pickType -> Ordered; attackCooldown x0.75; damage x1.15' }],
    events: events(),
  },
  trickster: {
    behavior: 'Cautious', confidence: 'Foolhardy', cautionSeconds: 0.6,
    detection: 30, lineOfSight: true, wanderType: 'Dynamic', wanderRadius: 7, fleeAtHp: 0.2,
    pickType: 'Random', attackCooldown: 0.5,
    bandRanges: { close: [0, 3.1], mid: [3.1, 9.0], far: [9.0, 28] },
    combatActions: actions({
      block: on(0.25, 5.0), dodge: on(0.35, 3.5), strafe: on(0.50, 2.2),
      switchTarget: on(0.40, 5.0), randomCombatMovement: on(0.60, 2.0, { radius: 6 }),
    }),
    phases: [{ atHp: 0.5, effect: 'special cooldown resets; randomCombatMovement radius x2' }],
    events: events(),
  },
};

// one attack loop: timing is [windup, active, recover] in frames at 30 fps.
const A = (key, name, kind, band, timing, reach, arc, damage, cooldown, xform, opts = {}) => {
  const meta = KIND_META[kind];
  const [windup, active, recover] = timing;
  const hitAt = +(windup / 30).toFixed(2);
  const category = opts.cat ?? meta.ability;
  return {
    key, name, kind, band, loop: true, fps: 30,
    timing: { windup, active, recover },
    duration: +((windup + active + recover) / 30).toFixed(2),
    hitAt, reach, arc, damage, cooldown,
    ability: { key: `${key}-ability`, name, category },
    event: { type: 'CreateAbility', frame: windup, time: hitAt, target: xform, string: category },
    hitbox: meta.hitbox ? { enableFrame: windup, disableFrame: windup + active } : null,
    weight: opts.weight ?? meta.weight,
    rootMotion: opts.root ?? meta.root,
    trigger: opts.trigger ?? null,
    condition: opts.condition ?? meta.condition ?? null,
    combo: opts.combo ?? [],
  };
};

function clone(v) { return JSON.parse(JSON.stringify(v)); }

function makeAI(profileId, attacks, overrides = {}) {
  const base = AI_LOOP_PROFILES[profileId];
  if (!base) throw new Error(`unknown AI loop profile: ${profileId}`);
  const bands = { close: [], mid: [], far: [] };
  for (const a of attacks) bands[a.band].push(a.key);
  return {
    ...clone(base),
    ...clone(overrides),
    profileId,
    bands,
    attackOrder: attacks.map((a) => a.key),
    weights: Object.fromEntries(attacks.map((a) => [a.key, a.weight])),
  };
}

const RAW_MECHS = [
  // ---- cmu (2) ----
  {
    id: 'knucklebox', name: 'Knucklebox', role: 'Boxing brawler', rig: 'biped',
    height: 3.4, mass: 6.0, speed: 9.0, armor: 24, mocap: 'cmu',
    mocapUse: 'CMU boxing, punching and footwork takes retargeted to piston fists.',
    weapons: ['piston fists', 'reinforced forearms'],
    design: 'Light ring fighter with oversized hydraulic fists and a low boxer stance.',
    profileId: 'brawler',
    attacks: [
      A('piston-jab', 'Piston Jab', 'light', 'close', [7, 4, 9], 2.3, 40, 7, 0.35, 'handR'),
      A('cross-counter', 'Cross Counter', 'light', 'close', [8, 4, 10], 2.4, 45, 9, 0.42, 'handL', { combo: ['piston-jab'] }),
      A('rivet-hook', 'Rivet Hook', 'light', 'close', [10, 5, 12], 2.2, 65, 11, 0.55, 'handL', { combo: ['cross-counter'] }),
      A('rising-uppercut', 'Rising Uppercut', 'heavy', 'close', [14, 6, 16], 2.2, 30, 18, 1.05, 'handR', { combo: ['rivet-hook'] }),
      A('body-blow', 'Body Blow', 'light', 'close', [9, 4, 11], 2.3, 50, 8, 0.45, 'handR'),
      A('guard-breaker', 'Guard Breaker', 'heavy', 'close', [18, 6, 20], 2.8, 60, 22, 1.5, 'handL'),
      A('shoulder-rush', 'Shoulder Rush', 'dash', 'mid', [10, 10, 14], 5.5, 30, 12, 2.4, 'shoulder', { root: 'root' }),
      A('clinch-knee', 'Clinch Knee', 'grab', 'close', [12, 8, 18], 2.5, 35, 13, 3.0, 'handR'),
      A('weave-riposte', 'Weave Riposte', 'counter', 'close', [5, 4, 16], 2.3, 70, 14, 2.6, 'handL', { trigger: 'onDodge' }),
      A('piston-barrage', 'Twelve-Piston Barrage', 'finisher', 'close', [24, 14, 24], 2.6, 50, 40, 12, 'handR'),
    ],
  },
  {
    id: 'takedown', name: 'Takedown', role: 'Wrestler grappler', rig: 'biped',
    height: 4.4, mass: 14.0, speed: 6.5, armor: 40, mocap: 'cmu',
    mocapUse: 'CMU wrestling, lifting and throwing takes retargeted to grapple arms.',
    weapons: ['grapple hooks', 'pile-driver arms'],
    design: 'Heavy ring wrestler with wide shoulders built to grab, lift and slam.',
    profileId: 'grappler',
    attacks: [
      A('double-leg-ram', 'Double-Leg Ram', 'dash', 'mid', [12, 10, 16], 5.2, 30, 14, 2.8, 'shoulder', { root: 'root' }),
      A('collar-tie', 'Collar Tie', 'grab', 'close', [10, 8, 18], 2.6, 35, 9, 2.4, 'handL'),
      A('hip-toss', 'Hip Toss', 'grab', 'close', [12, 10, 22], 2.8, 40, 16, 3.4, 'handR'),
      A('slam-press', 'Slam Press', 'heavy', 'close', [18, 6, 20], 2.6, 50, 22, 1.6, 'handR'),
      A('elbow-drop', 'Elbow Drop', 'heavy', 'close', [16, 6, 18], 2.4, 45, 18, 1.4, 'handL'),
      A('boot-stomp', 'Boot Stomp', 'heavy', 'close', [14, 5, 14], 2.6, 35, 15, 1.0, 'footR'),
      A('chain-drag', 'Chain Drag', 'special', 'mid', [16, 12, 20], 7.5, 25, 12, 5.5, 'handL', { cat: 'Grab' }),
      A('turnbuckle-throw', 'Turnbuckle Throw', 'grab', 'mid', [14, 10, 20], 3.6, 40, 20, 4.5, 'handR'),
      A('pile-driver', 'Pile-Driver', 'finisher', 'close', [28, 12, 26], 2.9, 35, 46, 14, 'handR'),
      A('last-grip', 'Last Grip', 'counter', 'close', [6, 5, 18], 2.5, 60, 14, 3.0, 'handL', { trigger: 'onHit' }),
    ],
  },
  // ---- lafan1 (2) ----
  {
    id: 'aimline', name: 'Aimline', role: 'Rifle skirmisher', rig: 'biped',
    height: 3.6, mass: 7.0, speed: 9.8, armor: 22, mocap: 'lafan1',
    mocapUse: 'LAFAN1 aiming, walking and obstacle takes retargeted to a marksman frame.',
    weapons: ['marksman carbine', 'underslung blade'],
    design: 'Lean shooter with a stabilized carbine and a long sight line.',
    profileId: 'gunner',
    attacks: [
      A('snap-shot', 'Snap Shot', 'ranged', 'far', [9, 3, 10], 28, 6, 11, 0.55, 'muzzleR', { cat: 'Bullet Projectile' }),
      A('double-tap', 'Double Tap', 'burst', 'far', [11, 10, 13], 24, 8, 6, 0.9, 'muzzleR', { cat: 'Bullet Projectile' }),
      A('knee-shot', 'Knee Shot', 'ranged', 'mid', [8, 3, 9], 8, 8, 8, 0.5, 'muzzleR', { cat: 'Bullet Projectile' }),
      A('stock-bash', 'Stock Bash', 'light', 'close', [7, 4, 10], 2.2, 45, 7, 0.4, 'stock'),
      A('bayonet-thrust', 'Bayonet Thrust', 'heavy', 'mid', [13, 5, 16], 3.6, 25, 15, 1.2, 'blade'),
      A('aimed-burst', 'Aimed Burst', 'burst', 'mid', [10, 12, 12], 9, 10, 5, 1.1, 'muzzleR', { cat: 'Bullet Projectile' }),
      A('overcharge-shot', 'Overcharge Shot', 'special', 'far', [16, 5, 18], 32, 8, 24, 6.5, 'muzzleR', { cat: 'Beam' }),
      A('slide-shot', 'Slide Shot', 'dash', 'mid', [10, 8, 14], 4.6, 15, 10, 2.4, 'muzzleR', { cat: 'Bullet Projectile' }),
      A('counter-shot', 'Counter Shot', 'counter', 'close', [5, 3, 14], 2.8, 40, 14, 2.8, 'muzzleR', { cat: 'Bullet Projectile', trigger: 'onBlock' }),
      A('rail-finisher', 'Rail Finisher', 'finisher', 'far', [26, 8, 26], 34, 5, 42, 13, 'muzzleR', { cat: 'Beam' }),
    ],
  },
  {
    id: 'tumblejack', name: 'Tumblejack', role: 'Agile duelist', rig: 'biped',
    height: 3.2, mass: 5.5, speed: 11.0, armor: 18, mocap: 'lafan1',
    mocapUse: 'LAFAN1 falls, rolls, vaults and get-up takes retargeted to twin batons.',
    weapons: ['twin batons', 'jump jets'],
    design: 'Acrobatic duelist that rolls under swings and strikes with two batons.',
    profileId: 'duelist',
    attacks: [
      A('left-baton', 'Left Baton', 'light', 'close', [6, 4, 9], 2.4, 45, 7, 0.32, 'batonL'),
      A('right-baton', 'Right Baton', 'light', 'close', [6, 4, 9], 2.4, 45, 7, 0.32, 'batonR', { combo: ['left-baton'] }),
      A('spinning-cross', 'Spinning Cross', 'light', 'close', [9, 5, 10], 2.6, 80, 10, 0.55, 'batonL'),
      A('vault-kick', 'Vault Kick', 'heavy', 'mid', [12, 6, 14], 3.4, 40, 15, 0.95, 'footR', { root: 'root' }),
      A('jump-jet-slam', 'Jump Jet Slam', 'dash', 'mid', [10, 10, 16], 5.4, 35, 13, 2.3, 'footL', { root: 'root' }),
      A('sliding-sweep', 'Sliding Sweep', 'light', 'mid', [8, 5, 12], 3.3, 70, 8, 0.6, 'batonR'),
      A('air-parry', 'Air Parry', 'counter', 'close', [4, 4, 14], 2.4, 80, 13, 2.2, 'batonL', { trigger: 'onBlock' }),
      A('rising-flip', 'Rising Flip', 'special', 'close', [12, 8, 16], 3.0, 90, 16, 4.8, 'footR', { cat: 'Melee Damage' }),
      A('double-baton-flurry', 'Double Baton Flurry', 'heavy', 'close', [16, 8, 18], 2.6, 50, 21, 1.5, 'batonL', { combo: ['right-baton'] }),
      A('fall-line-finisher', 'Fall Line Finisher', 'finisher', 'mid', [22, 10, 24], 4.5, 40, 38, 11.5, 'batonR'),
    ],
  },
  // ---- style100 (2) ----
  {
    id: 'peacock', name: 'Peacock', role: 'Showman duelist', rig: 'biped',
    height: 3.8, mass: 8.0, speed: 9.4, armor: 26, mocap: 'style100',
    mocapUse: '100STYLE strut, swagger and sidestep styles retargeted to a sabre and buckler.',
    weapons: ['parade sabre', 'trick buckler'],
    design: 'Flamboyant arena showman with a mirror sabre and a buckler built for flourishes.',
    profileId: 'trickster',
    attacks: [
      A('flourish-cut', 'Flourish Cut', 'light', 'close', [8, 4, 10], 2.5, 55, 8, 0.4, 'sabre'),
      A('strut-thrust', 'Strut Thrust', 'light', 'mid', [10, 5, 11], 3.3, 25, 10, 0.55, 'sabre'),
      A('cape-parry', 'Cape Parry', 'counter', 'close', [5, 4, 15], 2.4, 75, 13, 2.4, 'buckler', { trigger: 'onBlock' }),
      A('pirouette-slash', 'Pirouette Slash', 'heavy', 'close', [15, 7, 17], 2.8, 120, 18, 1.3, 'sabre'),
      A('hat-tip-shot', 'Hat Tip Shot', 'ranged', 'mid', [9, 3, 12], 10, 10, 9, 0.65, 'wristL', { cat: 'Bullet Projectile' }),
      A('stage-rush', 'Stage Rush', 'dash', 'mid', [10, 9, 14], 4.8, 35, 12, 2.4, 'shoulder', { root: 'root' }),
      A('trick-guard', 'Trick Guard', 'special', 'close', [12, 10, 14], 2.4, 360, 9, 5.5, 'buckler', { cat: 'Shield' }),
      A('misdirect', 'Misdirect', 'counter', 'close', [4, 4, 16], 2.6, 60, 15, 3.2, 'sabre', { trigger: 'onDodge' }),
      A('mirror-feint', 'Mirror Feint', 'light', 'close', [7, 5, 9], 2.5, 70, 11, 0.5, 'sabre', { combo: ['flourish-cut'] }),
      A('final-bow', 'Final Bow', 'finisher', 'close', [24, 10, 26], 3.0, 80, 37, 12, 'sabre'),
    ],
  },
  {
    id: 'lurch', name: 'Lurch', role: 'Limping juggernaut', rig: 'biped',
    height: 4.6, mass: 18.0, speed: 5.2, armor: 46, mocap: 'style100',
    mocapUse: '100STYLE injured, zombie and heavy walk loops retargeted to a drag-hammer frame.',
    weapons: ['drag-hammer', 'brace shield'],
    design: 'Slow heavy frame that drags a huge hammer and leans on a scrap brace shield.',
    profileId: 'berserker',
    attacks: [
      A('drag-swing', 'Drag Swing', 'light', 'close', [10, 5, 12], 2.7, 60, 11, 0.7, 'hammer'),
      A('shin-kick', 'Shin Kick', 'heavy', 'close', [14, 5, 18], 2.6, 35, 16, 1.2, 'footR'),
      A('hammer-sweep', 'Hammer Sweep', 'heavy', 'close', [20, 8, 22], 3.2, 140, 24, 1.9, 'hammer'),
      A('limp-charge', 'Limp Charge', 'dash', 'mid', [14, 12, 18], 5.8, 30, 16, 3.0, 'shoulder', { root: 'root' }),
      A('shield-shove', 'Shield Shove', 'heavy', 'close', [12, 5, 14], 2.6, 50, 14, 1.1, 'shield'),
      A('overhead-crash', 'Overhead Crash', 'heavy', 'close', [22, 7, 24], 3.0, 45, 27, 2.1, 'hammer'),
      A('ground-drag', 'Ground Drag', 'aoe', 'close', [18, 10, 22], 3.4, 360, 19, 3.8, 'hammer', { cat: 'AOE' }),
      A('spit-furnace', 'Spit Furnace', 'ranged', 'mid', [12, 6, 14], 8, 30, 12, 1.8, 'chest', { cat: 'Flame' }),
      A('brace-and-break', 'Brace and Break', 'counter', 'close', [6, 6, 18], 2.7, 70, 18, 3.4, 'shield', { trigger: 'onHit' }),
      A('last-limp', 'Last Limp', 'finisher', 'close', [28, 12, 28], 3.2, 80, 44, 15, 'hammer'),
    ],
  },
  // ---- sfu (2) ----
  {
    id: 'spin-kicker', name: 'Spin Kicker', role: 'Kickboxer', rig: 'biped',
    height: 3.7, mass: 7.5, speed: 10.0, armor: 24, mocap: 'sfu',
    mocapUse: 'SFU martial arts kicks and spinning forms retargeted to heel pistons and knee spikes.',
    weapons: ['heel pistons', 'knee spikes'],
    design: 'Tall kickboxer with long piston legs and a narrow tournament stance.',
    profileId: 'duelist',
    attacks: [
      A('snap-roundhouse', 'Snap Roundhouse', 'light', 'mid', [8, 5, 10], 3.4, 70, 9, 0.45, 'footR'),
      A('low-shin-kick', 'Low Shin Kick', 'light', 'close', [7, 4, 9], 2.4, 40, 7, 0.38, 'footL'),
      A('knee-spike', 'Knee Spike', 'heavy', 'close', [13, 5, 15], 2.4, 25, 16, 1.05, 'kneeR'),
      A('axe-kick', 'Axe Kick', 'heavy', 'close', [16, 6, 18], 2.7, 40, 21, 1.5, 'footR'),
      A('spin-kick', 'Spin Kick', 'heavy', 'mid', [15, 7, 19], 3.5, 120, 20, 1.6, 'footL'),
      A('tornado-kick', 'Tornado Kick', 'special', 'close', [14, 8, 18], 3.2, 180, 19, 5.0, 'footR', { cat: 'Melee Damage' }),
      A('step-in-elbow', 'Step-In Elbow', 'light', 'close', [8, 4, 10], 2.2, 45, 8, 0.4, 'elbowL', { combo: ['low-shin-kick'] }),
      A('push-kick', 'Push Kick', 'heavy', 'mid', [11, 5, 13], 3.5, 30, 12, 0.9, 'footL'),
      A('trip-sweep', 'Trip Sweep', 'counter', 'close', [5, 5, 14], 2.6, 80, 14, 2.6, 'footR', { trigger: 'onBlock' }),
      A('kick-storm', 'Kick Storm', 'finisher', 'close', [24, 14, 24], 3.1, 90, 38, 11.5, 'footR'),
    ],
  },
  {
    id: 'pitch', name: 'Pitch', role: 'Harpoon gunner', rig: 'biped',
    height: 3.5, mass: 6.5, speed: 8.6, armor: 20, mocap: 'sfu',
    mocapUse: 'SFU throwing, baseball and tugging takes retargeted to a harpoon rack and winch line.',
    weapons: ['harpoon launcher', 'tether winch'],
    design: 'Harpoon thrower with a rack of barbed spears on its back and a powered tether.',
    profileId: 'gunner',
    attacks: [
      A('harpoon-shot', 'Harpoon Shot', 'ranged', 'far', [10, 4, 12], 26, 8, 12, 0.6, 'launcher', { cat: 'Bullet Projectile' }),
      A('twin-harpoon', 'Twin Harpoon', 'burst', 'far', [12, 10, 14], 22, 10, 7, 1.0, 'launcher', { cat: 'Bullet Projectile' }),
      A('tether-snag', 'Tether Snag', 'special', 'mid', [11, 8, 16], 8.5, 20, 9, 4.6, 'launcher', { cat: 'Grab' }),
      A('pull-in', 'Pull In', 'dash', 'mid', [10, 10, 14], 6.0, 25, 11, 2.8, 'winch', { root: 'root' }),
      A('anchor-bash', 'Anchor Bash', 'heavy', 'close', [14, 5, 16], 2.5, 50, 15, 1.2, 'winch'),
      A('bola-toss', 'Bola Toss', 'ranged', 'mid', [9, 5, 12], 9, 25, 9, 0.7, 'handL', { cat: 'Bullet Projectile' }),
      A('rope-whip', 'Rope Whip', 'light', 'mid', [8, 5, 10], 3.8, 40, 8, 0.5, 'winch'),
      A('ground-anchor', 'Ground Anchor', 'aoe', 'close', [16, 8, 20], 3.0, 360, 18, 3.9, 'winch', { cat: 'AOE' }),
      A('counter-snag', 'Counter Snag', 'counter', 'close', [5, 4, 15], 2.6, 60, 13, 2.9, 'winch', { trigger: 'onBlock' }),
      A('skewer-volley', 'Skewer Volley', 'finisher', 'far', [26, 10, 26], 30, 8, 41, 13, 'launcher', { cat: 'Rocket Projectile' }),
    ],
  },
  // ---- hdm05 (2) ----
  {
    id: 'counterpunch', name: 'Counterpunch', role: 'Counter-boxer', rig: 'biped',
    height: 3.6, mass: 8.0, speed: 8.8, armor: 30, mocap: 'hdm05',
    mocapUse: 'HDM05 boxing, guard and footwork loops retargeted to buckler gauntlets.',
    weapons: ['buckler gauntlets'],
    design: 'Compact defensive boxer that blocks with buckler-plated forearms and answers at once.',
    profileId: 'sentinel',
    attacks: [
      A('guard-jab', 'Guard Jab', 'light', 'close', [7, 4, 9], 2.3, 40, 7, 0.35, 'handR'),
      A('buckler-bash', 'Buckler Bash', 'light', 'close', [8, 4, 10], 2.4, 50, 8, 0.42, 'bucklerL'),
      A('counter-cross', 'Counter Cross', 'counter', 'close', [5, 4, 14], 2.4, 70, 15, 2.2, 'handR', { trigger: 'onBlock' }),
      A('rib-hook', 'Rib Hook', 'light', 'close', [9, 5, 11], 2.2, 55, 10, 0.5, 'handL', { combo: ['guard-jab'] }),
      A('short-uppercut', 'Short Uppercut', 'heavy', 'close', [13, 5, 15], 2.2, 30, 17, 1.0, 'handR'),
      A('shield-shoulder', 'Shield Shoulder', 'heavy', 'close', [12, 6, 16], 2.5, 45, 13, 1.2, 'shoulder'),
      A('pivot-elbow', 'Pivot Elbow', 'counter', 'close', [6, 4, 14], 2.3, 60, 14, 2.4, 'elbowL', { trigger: 'onDodge' }),
      A('body-rip', 'Body Rip', 'heavy', 'close', [15, 6, 17], 2.4, 45, 19, 1.3, 'handL'),
      A('parry-riposte', 'Parry Riposte', 'special', 'close', [8, 8, 16], 2.5, 90, 21, 5.2, 'bucklerL', { cat: 'Shield' }),
      A('final-bell', 'Final Bell', 'finisher', 'close', [24, 10, 24], 2.7, 60, 36, 11, 'handR'),
    ],
  },
  {
    id: 'thresher', name: 'Thresher', role: 'Kick-sweep duelist', rig: 'biped',
    height: 3.9, mass: 9.0, speed: 9.0, armor: 26, mocap: 'hdm05',
    mocapUse: 'HDM05 kicking, scything and turning takes retargeted to scythe shins and a chain hook.',
    weapons: ['scythe shins', 'chain hook'],
    design: 'Long-legged duelist with crescent blades on both shins and a hook on a chain.',
    profileId: 'duelist',
    attacks: [
      A('low-sweep', 'Low Sweep', 'light', 'close', [8, 5, 10], 2.8, 80, 8, 0.45, 'shinR'),
      A('hook-kick', 'Hook Kick', 'light', 'mid', [9, 5, 11], 3.3, 65, 9, 0.5, 'shinL'),
      A('chain-yank', 'Chain Yank', 'special', 'mid', [11, 8, 16], 8, 20, 8, 4.2, 'hook', { cat: 'Grab' }),
      A('heel-drop', 'Heel Drop', 'heavy', 'close', [14, 5, 16], 2.5, 30, 17, 1.1, 'shinR'),
      A('scythe-wheel', 'Scythe Wheel', 'heavy', 'close', [17, 8, 20], 3.0, 160, 21, 1.7, 'shinL'),
      A('rising-crescent', 'Rising Crescent', 'heavy', 'mid', [14, 7, 16], 3.5, 120, 18, 1.4, 'shinR'),
      A('backfist', 'Backfist', 'light', 'close', [7, 4, 9], 2.2, 45, 7, 0.36, 'handL'),
      A('hook-and-spin', 'Hook and Spin', 'dash', 'mid', [12, 10, 16], 5.0, 40, 14, 2.6, 'hook', { root: 'root' }),
      A('chain-guard', 'Chain Guard', 'counter', 'close', [5, 5, 15], 2.6, 80, 14, 2.7, 'hook', { trigger: 'onBlock' }),
      A('full-moon', 'Full Moon', 'finisher', 'close', [24, 12, 24], 3.2, 180, 39, 11.8, 'shinL'),
    ],
  },
  // ---- accad (2) ----
  {
    id: 'sabre-dancer', name: 'Sabre Dancer', role: 'Sword dancer', rig: 'biped',
    height: 3.1, mass: 5.8, speed: 10.5, armor: 20, mocap: 'accad',
    mocapUse: 'ACCAD dance and performance takes retargeted to a ribbon sabre and tempo shield.',
    weapons: ['ribbon sabre', 'tempo shield'],
    design: 'Slender performance duelist with a long trailing ribbon blade that paints wide arcs.',
    profileId: 'duelist',
    attacks: [
      A('tempo-slash', 'Tempo Slash', 'light', 'close', [7, 4, 9], 2.5, 50, 7, 0.34, 'sabre'),
      A('ribbon-cut', 'Ribbon Cut', 'light', 'mid', [9, 5, 11], 3.4, 70, 9, 0.48, 'sabre', { combo: ['tempo-slash'] }),
      A('turn-step-thrust', 'Turn Step Thrust', 'light', 'mid', [9, 4, 11], 3.3, 25, 9, 0.5, 'sabre'),
      A('spin-arc', 'Spin Arc', 'heavy', 'close', [15, 7, 17], 2.9, 140, 18, 1.25, 'sabre'),
      A('sash-guard', 'Sash Guard', 'counter', 'close', [5, 4, 15], 2.4, 80, 13, 2.3, 'shield', { trigger: 'onBlock' }),
      A('leap-cut', 'Leap Cut', 'dash', 'mid', [11, 9, 15], 5.0, 45, 14, 2.5, 'sabre', { root: 'root' }),
      A('crescendo', 'Crescendo', 'special', 'close', [13, 10, 16], 2.9, 360, 16, 5.0, 'sabre', { cat: 'AOE' }),
      A('low-ribbon', 'Low Ribbon', 'light', 'close', [7, 4, 10], 2.6, 60, 8, 0.4, 'sabre'),
      A('stage-parry', 'Stage Parry', 'counter', 'close', [4, 4, 14], 2.3, 60, 15, 2.8, 'shield', { trigger: 'onDodge' }),
      A('curtain-call', 'Curtain Call', 'finisher', 'close', [24, 12, 26], 3.1, 120, 37, 12, 'sabre'),
    ],
  },
  {
    id: 'aerialist', name: 'Aerialist', role: 'Acrobat skirmisher', rig: 'biped',
    height: 3.3, mass: 6.0, speed: 11.0, armor: 18, mocap: 'accad',
    mocapUse: 'ACCAD vaulting, tumbling and aerial dance takes retargeted to a vault staff and ring blades.',
    weapons: ['vault staff', 'ring blades'],
    design: 'Light acrobat that vaults on a long staff and throws spinning ring blades.',
    profileId: 'skirmisher',
    attacks: [
      A('staff-jab', 'Staff Jab', 'light', 'mid', [7, 4, 9], 3.3, 20, 7, 0.36, 'staff'),
      A('vault-sweep', 'Vault Sweep', 'light', 'close', [9, 5, 11], 2.8, 90, 8, 0.46, 'staff'),
      A('ring-toss', 'Ring Toss', 'ranged', 'mid', [9, 4, 11], 11, 20, 9, 0.62, 'ringR', { cat: 'Bullet Projectile' }),
      A('aerial-spin', 'Aerial Spin', 'heavy', 'mid', [12, 8, 16], 3.6, 180, 15, 2.0, 'staff', { root: 'root' }),
      A('tuck-dash', 'Tuck Dash', 'dash', 'mid', [9, 9, 13], 5.6, 30, 11, 2.2, 'body', { root: 'root' }),
      A('double-ring', 'Double Ring', 'burst', 'mid', [11, 10, 13], 9, 30, 5, 0.95, 'ringL', { cat: 'Bullet Projectile' }),
      A('pole-vault-kick', 'Pole Vault Kick', 'heavy', 'close', [13, 6, 14], 2.9, 40, 14, 1.2, 'footR'),
      A('ring-guard', 'Ring Guard', 'counter', 'close', [5, 4, 14], 2.5, 80, 12, 2.5, 'ringL', { trigger: 'onDodge' }),
      A('cirque-hurricane', 'Cirque Hurricane', 'aoe', 'close', [16, 10, 20], 3.2, 360, 17, 4.4, 'staff', { cat: 'AOE' }),
      A('free-fall-finish', 'Free-Fall Finish', 'finisher', 'mid', [22, 10, 24], 4.2, 50, 35, 11, 'ringR'),
    ],
  },
  // ---- totalcapture (2) ----
  {
    id: 'crouchline', name: 'Crouchline', role: 'Low-profile sniper', rig: 'biped',
    height: 3.5, mass: 7.2, speed: 7.4, armor: 22, mocap: 'totalcapture',
    mocapUse: 'TotalCapture crouch-walk, acting and freestyle takes retargeted to a rail sniper frame.',
    weapons: ['rail sniper', 'cloak'],
    design: 'Hunched marksman that stays low, braces a rail rifle and lines up long shots.',
    profileId: 'gunner', aiOverrides: { detection: 38, cautionSeconds: 0.2 },
    attacks: [
      A('prone-shot', 'Prone Shot', 'ranged', 'far', [12, 4, 14], 36, 5, 16, 0.85, 'muzzle', { cat: 'Beam' }),
      A('kneel-shot', 'Kneel Shot', 'ranged', 'far', [10, 3, 12], 30, 5, 13, 0.65, 'muzzle', { cat: 'Bullet Projectile' }),
      A('cloak-step', 'Cloak Step', 'dash', 'mid', [9, 8, 12], 4.8, 15, 8, 2.6, 'footR', { root: 'root' }),
      A('butt-strike', 'Butt Strike', 'light', 'close', [7, 4, 10], 2.3, 45, 7, 0.4, 'stock'),
      A('trip-wire', 'Trip Wire', 'special', 'mid', [14, 10, 16], 7.5, 30, 12, 4.8, 'handL', { cat: 'AOE' }),
      A('quick-scope', 'Quick Scope', 'burst', 'far', [12, 8, 14], 26, 5, 8, 1.2, 'muzzle', { cat: 'Bullet Projectile' }),
      A('low-sweep-shot', 'Low Sweep Shot', 'ranged', 'mid', [9, 4, 11], 8, 15, 9, 0.55, 'muzzle', { cat: 'Bullet Projectile' }),
      A('silent-takedown', 'Silent Takedown', 'grab', 'close', [12, 8, 18], 2.5, 35, 15, 3.2, 'handR'),
      A('muzzle-parry', 'Muzzle Parry', 'counter', 'close', [5, 4, 14], 2.4, 70, 13, 2.7, 'stock', { trigger: 'onHit' }),
      A('headhunter', 'Headhunter', 'finisher', 'far', [28, 6, 28], 38, 4, 44, 14, 'muzzle', { cat: 'Beam' }),
    ],
  },
  {
    id: 'copycat', name: 'Copycat', role: 'Mimic counter-fighter', rig: 'biped',
    height: 3.8, mass: 8.0, speed: 8.6, armor: 28, mocap: 'totalcapture',
    mocapUse: 'TotalCapture acting and freestyle mirroring retargeted to a mirrored blade and offhand.',
    weapons: ['mirrored blade', 'stance module'],
    design: 'Duelist that reads an opponent, copies the swing and answers with the same cut.',
    profileId: 'sentinel',
    attacks: [
      A('echo-cut', 'Echo Cut', 'light', 'close', [7, 4, 9], 2.5, 50, 7, 0.36, 'blade'),
      A('mimic-slash', 'Mimic Slash', 'light', 'mid', [9, 5, 11], 3.3, 60, 9, 0.5, 'blade'),
      A('borrowed-parry', 'Borrowed Parry', 'counter', 'close', [5, 4, 14], 2.4, 80, 14, 2.2, 'offhand', { trigger: 'onBlock' }),
      A('stance-break', 'Stance Break', 'heavy', 'close', [15, 6, 17], 2.8, 55, 18, 1.25, 'blade'),
      A('mirror-feint', 'Mirror Feint', 'light', 'close', [7, 4, 10], 2.4, 45, 8, 0.4, 'offhand'),
      A('second-stance', 'Second Stance', 'special', 'close', [12, 10, 16], 2.6, 360, 12, 5.4, 'core', { cat: 'Shield' }),
      A('copy-rush', 'Copy Rush', 'dash', 'mid', [11, 9, 14], 4.9, 30, 12, 2.5, 'shoulder', { root: 'root' }),
      A('reverse-riposte', 'Reverse Riposte', 'counter', 'close', [5, 4, 15], 2.5, 70, 16, 2.8, 'blade', { trigger: 'onDodge' }),
      A('double-mirror', 'Double Mirror', 'heavy', 'close', [17, 7, 19], 2.9, 110, 20, 1.6, 'blade'),
      A('perfect-echo', 'Perfect Echo', 'finisher', 'close', [24, 12, 24], 3.0, 90, 37, 12, 'blade'),
    ],
  },
  // ---- aistpp (2) ----
  {
    id: 'breaker', name: 'Breaker', role: 'Breakdance spinner', rig: 'biped',
    height: 3.0, mass: 5.2, speed: 11.5, armor: 16, mocap: 'aistpp',
    mocapUse: 'AIST++ breaking, windmill and freeze clips retargeted to spinning leg blades and a floor saw.',
    weapons: ['spinning leg blades', 'floor saw'],
    design: 'Low round frame built for floor work: it spins on hands, head and back with blades out.',
    profileId: 'trickster',
    attacks: [
      A('toprock-jab', 'Toprock Jab', 'light', 'close', [6, 4, 9], 2.2, 45, 6, 0.32, 'handL'),
      A('six-step-sweep', 'Six-Step Sweep', 'light', 'close', [9, 6, 12], 2.9, 140, 9, 0.55, 'legR'),
      A('windmill-wheel', 'Windmill Wheel', 'heavy', 'close', [14, 10, 18], 3.0, 180, 16, 1.9, 'legL'),
      A('headspin-grind', 'Headspin Grind', 'special', 'close', [12, 10, 18], 3.1, 360, 19, 4.9, 'body', { cat: 'AOE' }),
      A('floor-slide', 'Floor Slide', 'dash', 'mid', [9, 8, 12], 5.2, 35, 11, 2.2, 'body', { root: 'root' }),
      A('freeze-kick', 'Freeze Kick', 'heavy', 'mid', [12, 6, 15], 3.4, 70, 14, 1.2, 'footR'),
      A('baby-freeze-bash', 'Baby Freeze Bash', 'light', 'close', [8, 5, 10], 2.4, 50, 8, 0.42, 'handR', { combo: ['toprock-jab'] }),
      A('swipe-counter', 'Swipe Counter', 'counter', 'close', [4, 4, 14], 2.6, 90, 13, 2.3, 'legL', { trigger: 'onDodge' }),
      A('backspin-burst', 'Backspin Burst', 'heavy', 'close', [13, 8, 16], 2.8, 180, 17, 1.6, 'legR'),
      A('cypher-finale', 'Cypher Finale', 'finisher', 'close', [22, 14, 24], 3.2, 360, 36, 11.5, 'body', { cat: 'AOE' }),
    ],
  },
  {
    id: 'lockstep', name: 'Lockstep', role: 'Popping gunner', rig: 'biped',
    height: 3.3, mass: 6.2, speed: 9.2, armor: 20, mocap: 'aistpp',
    mocapUse: 'AIST++ popping, locking and house clips retargeted to wrist beat blasters.',
    weapons: ['beat blasters', 'sub chest cannon'],
    design: 'Rhythmic gunner that fires on the beat with twin wrist blasters and a chest bass cannon.',
    profileId: 'gunner',
    attacks: [
      A('pop-shot', 'Pop Shot', 'ranged', 'far', [8, 3, 10], 24, 8, 10, 0.52, 'blasterR', { cat: 'Bullet Projectile' }),
      A('lock-burst', 'Lock Burst', 'burst', 'mid', [10, 10, 13], 10, 12, 5, 0.95, 'blasterL', { cat: 'Bullet Projectile' }),
      A('robot-guard', 'Robot Guard', 'counter', 'close', [5, 4, 14], 2.4, 70, 12, 2.4, 'forearmL', { trigger: 'onBlock' }),
      A('wave-sweep', 'Wave Sweep', 'ranged', 'mid', [9, 4, 12], 9, 60, 8, 0.6, 'blasterR', { cat: 'Bullet Projectile' }),
      A('puppet-string', 'Puppet String', 'special', 'mid', [13, 10, 16], 8, 25, 11, 4.7, 'handL', { cat: 'Grab' }),
      A('moonwalk-step', 'Moonwalk Step', 'dash', 'mid', [9, 8, 12], 4.8, 25, 9, 2.3, 'footL', { root: 'root' }),
      A('bass-drop', 'Bass Drop', 'aoe', 'mid', [18, 8, 22], 5.5, 360, 20, 5.0, 'chest', { cat: 'AOE' }),
      A('tutting-blades', 'Tutting Blades', 'light', 'close', [7, 5, 9], 2.3, 60, 8, 0.4, 'blasterL'),
      A('stutter-fire', 'Stutter Fire', 'burst', 'far', [12, 12, 14], 20, 12, 5, 1.4, 'blasterR', { cat: 'Rocket Projectile' }),
      A('encore-cannon', 'Encore Cannon', 'finisher', 'far', [24, 8, 24], 30, 8, 39, 12.5, 'chest', { cat: 'Beam' }),
    ],
  },
  // ---- amass (2) ----
  {
    id: 'allrounder', name: 'Allrounder', role: 'Hybrid vanguard', rig: 'biped',
    height: 4.0, mass: 9.5, speed: 9.0, armor: 32, mocap: 'amass',
    mocapUse: 'AMASS fight, aim and run clips retargeted to a carbine and arm blade.',
    weapons: ['carbine', 'arm blade'],
    design: 'Balanced front-line frame that switches between rifle fire and blade work.',
    profileId: 'skirmisher',
    attacks: [
      A('carbine-tap', 'Carbine Tap', 'ranged', 'mid', [8, 3, 10], 11, 8, 9, 0.5, 'muzzle', { cat: 'Bullet Projectile' }),
      A('burst-group', 'Burst Group', 'burst', 'mid', [10, 10, 12], 10, 12, 5, 0.9, 'muzzle', { cat: 'Bullet Projectile' }),
      A('long-shot', 'Long Shot', 'ranged', 'far', [10, 4, 12], 26, 5, 11, 0.65, 'muzzle', { cat: 'Bullet Projectile' }),
      A('arm-blade-cut', 'Arm Blade Cut', 'light', 'close', [7, 4, 9], 2.5, 50, 8, 0.38, 'blade'),
      A('rifle-bash', 'Rifle Bash', 'light', 'close', [8, 4, 10], 2.4, 45, 7, 0.4, 'stock'),
      A('slide-tackle', 'Slide Tackle', 'dash', 'mid', [10, 9, 14], 5.0, 30, 12, 2.4, 'legR', { root: 'root' }),
      A('blade-lunge', 'Blade Lunge', 'heavy', 'mid', [13, 6, 15], 3.5, 30, 15, 1.2, 'blade'),
      A('explosive-round', 'Explosive Round', 'aoe', 'far', [14, 6, 18], 18, 60, 19, 4.6, 'muzzle', { cat: 'Rocket Projectile' }),
      A('deflect-guard', 'Deflect Guard', 'counter', 'close', [5, 4, 14], 2.4, 75, 13, 2.4, 'blade', { trigger: 'onBlock' }),
      A('final-volley', 'Final Volley', 'finisher', 'mid', [22, 12, 22], 9, 20, 37, 11.5, 'muzzle', { cat: 'Rocket Projectile' }),
    ],
  },
  {
    id: 'longstrider', name: 'Longstrider', role: 'Patrol fighter', rig: 'biped',
    height: 4.3, mass: 13.0, speed: 8.0, armor: 38, mocap: 'amass',
    mocapUse: 'AMASS long walk, march and guard clips retargeted to road pikes and a road shield.',
    weapons: ['strider pike', 'road shield'],
    design: 'Long-legged patrol frame that plants a road shield and fences with a tall pike.',
    profileId: 'sentinel',
    attacks: [
      A('pike-jab', 'Pike Jab', 'light', 'mid', [8, 4, 10], 3.6, 20, 8, 0.42, 'pike'),
      A('shield-step', 'Shield Step', 'heavy', 'close', [12, 5, 14], 2.7, 50, 13, 1.1, 'shield'),
      A('road-sweep', 'Road Sweep', 'heavy', 'mid', [18, 8, 20], 3.8, 130, 20, 1.7, 'pike'),
      A('trample', 'Trample', 'dash', 'mid', [14, 12, 18], 6.0, 35, 16, 3.0, 'footR', { root: 'root' }),
      A('pike-butt', 'Pike Butt', 'light', 'close', [7, 4, 9], 2.4, 40, 7, 0.36, 'pike'),
      A('brace-wall', 'Brace Wall', 'counter', 'close', [6, 5, 16], 2.6, 90, 15, 2.8, 'shield', { trigger: 'onBlock' }),
      A('long-thrust', 'Long Thrust', 'heavy', 'mid', [15, 6, 17], 4.0, 20, 19, 1.4, 'pike'),
      A('signal-flare', 'Signal Flare', 'ranged', 'far', [12, 4, 14], 24, 20, 10, 3.2, 'shoulder', { cat: 'Rocket Projectile' }),
      A('halt-order', 'Halt Order', 'special', 'close', [14, 10, 16], 3.0, 360, 14, 5.6, 'shield', { cat: 'Shield' }),
      A('roads-end', "Road's End", 'finisher', 'mid', [26, 10, 26], 3.8, 45, 40, 13, 'pike'),
    ],
  },
  // ---- movi (2) ----
  {
    id: 'freestyle', name: 'Freestyle', role: 'Freeform brawler', rig: 'biped',
    height: 3.9, mass: 8.4, speed: 9.6, armor: 27, mocap: 'movi',
    mocapUse: 'MoVi martial arts, dance and everyday takes retargeted to a gauntlet and grapple claw.',
    weapons: ['gauntlet', 'grapple claw'],
    design: 'Improvisational brawler with one armored fist and one three-finger claw.',
    profileId: 'brawler',
    attacks: [
      A('left-hook', 'Left Hook', 'light', 'close', [7, 4, 9], 2.3, 50, 7, 0.34, 'handL'),
      A('right-hook', 'Right Hook', 'light', 'close', [7, 4, 9], 2.3, 50, 7, 0.34, 'handR', { combo: ['left-hook'] }),
      A('claw-rake', 'Claw Rake', 'light', 'close', [9, 5, 11], 2.5, 65, 10, 0.5, 'clawR'),
      A('spinning-backfist', 'Spinning Backfist', 'heavy', 'close', [13, 6, 15], 2.6, 120, 16, 1.15, 'handL'),
      A('knee-lift', 'Knee Lift', 'heavy', 'close', [12, 5, 14], 2.4, 35, 14, 1.0, 'kneeR'),
      A('step-kick', 'Step Kick', 'light', 'mid', [9, 5, 11], 3.4, 40, 9, 0.48, 'footR'),
      A('tackle', 'Tackle', 'dash', 'mid', [11, 10, 15], 5.4, 30, 13, 2.6, 'shoulder', { root: 'root' }),
      A('claw-bind', 'Claw Bind', 'grab', 'close', [11, 8, 18], 2.6, 35, 12, 3.1, 'clawL'),
      A('sway-counter', 'Sway Counter', 'counter', 'close', [5, 4, 14], 2.4, 75, 14, 2.5, 'handR', { trigger: 'onDodge' }),
      A('freeform-finale', 'Freeform Finale', 'finisher', 'close', [24, 14, 24], 2.9, 70, 38, 12, 'clawR'),
    ],
  },
  {
    id: 'polecat', name: 'Polecat', role: 'Vault lancer', rig: 'biped',
    height: 3.6, mass: 7.0, speed: 10.2, armor: 23, mocap: 'movi',
    mocapUse: 'MoVi vaulting, tumbling and reaching clips retargeted to a vaulting lance and tether.',
    weapons: ['vaulting lance', 'tether'],
    design: 'Nimble pole fighter that vaults on a long lance and pulls targets off balance with a tether.',
    profileId: 'skirmisher',
    attacks: [
      A('lance-jab', 'Lance Jab', 'light', 'mid', [8, 4, 10], 3.5, 20, 8, 0.42, 'lance'),
      A('vault-over', 'Vault Over', 'dash', 'mid', [9, 9, 13], 5.5, 25, 10, 2.2, 'handL', { root: 'root' }),
      A('tether-snap', 'Tether Snap', 'special', 'mid', [11, 8, 16], 8, 20, 9, 4.4, 'tether', { cat: 'Grab' }),
      A('pole-sweep', 'Pole Sweep', 'heavy', 'mid', [15, 8, 18], 3.7, 120, 18, 1.5, 'lance'),
      A('heel-snap', 'Heel Snap', 'light', 'close', [7, 4, 9], 2.4, 45, 7, 0.36, 'footL'),
      A('rolling-thrust', 'Rolling Thrust', 'heavy', 'close', [13, 6, 14], 2.8, 25, 15, 1.1, 'lance', { combo: ['lance-jab'] }),
      A('tether-guard', 'Tether Guard', 'counter', 'close', [5, 5, 15], 2.6, 80, 13, 2.5, 'tether', { trigger: 'onDodge' }),
      A('pole-vault-kick', 'Pole Vault Kick', 'heavy', 'mid', [13, 6, 15], 3.6, 45, 16, 1.25, 'footR'),
      A('wild-swing', 'Wild Swing', 'light', 'close', [8, 5, 11], 2.7, 90, 9, 0.5, 'lance'),
      A('polecat-plunge', 'Polecat Plunge', 'finisher', 'mid', [23, 10, 24], 4.4, 40, 36, 11.5, 'lance'),
    ],
  },
  // ---- bandai (2) ----
  {
    id: 'moodshift', name: 'Moodshift', role: 'Style-shifting fighter', rig: 'biped',
    height: 3.8, mass: 8.6, speed: 9.4, armor: 28, mocap: 'bandai',
    mocapUse: 'Bandai Namco fighting takes in active, tired and happy styles retargeted to a three-mode arm cannon.',
    weapons: ['three-mode arm cannon', 'forearm blade'],
    design: 'Unstable arena frame whose posture flips between energetic, slumped and angry modes.',
    profileId: 'trickster',
    attacks: [
      A('happy-jab', 'Happy Jab', 'light', 'close', [7, 4, 9], 2.4, 45, 7, 0.34, 'blade'),
      A('active-slash', 'Active Slash', 'light', 'mid', [9, 5, 11], 3.3, 60, 9, 0.48, 'blade'),
      A('tired-swing', 'Tired Swing', 'heavy', 'close', [15, 7, 17], 2.7, 70, 17, 1.3, 'armCannon'),
      A('joy-burst', 'Joy Burst', 'burst', 'mid', [11, 10, 13], 10, 15, 5, 0.95, 'armCannon', { cat: 'Bullet Projectile' }),
      A('gloom-shot', 'Gloom Shot', 'ranged', 'far', [12, 5, 14], 24, 8, 14, 3.8, 'armCannon', { cat: 'Beam' }),
      A('calm-guard', 'Calm Guard', 'counter', 'close', [5, 4, 14], 2.4, 80, 13, 2.4, 'blade', { trigger: 'onBlock' }),
      A('angry-charge', 'Angry Charge', 'dash', 'mid', [11, 10, 15], 5.1, 30, 14, 2.6, 'shoulder', { root: 'root' }),
      A('style-switch', 'Style Switch', 'special', 'close', [12, 10, 16], 2.8, 360, 12, 5.2, 'core', { cat: 'Buff' }),
      A('mood-swing', 'Mood Swing', 'heavy', 'close', [17, 8, 19], 2.9, 120, 21, 1.7, 'armCannon'),
      A('final-feeling', 'Final Feeling', 'finisher', 'mid', [24, 12, 24], 4.0, 60, 37, 12, 'armCannon', { cat: 'Rocket Projectile' }),
    ],
  },
  {
    id: 'lethargy', name: 'Lethargy', role: 'Tired heavy', rig: 'biped',
    height: 4.5, mass: 16.0, speed: 6.0, armor: 44, mocap: 'bandai',
    mocapUse: 'Bandai Namco fighting takes in tired style retargeted to a dragging cleaver and scrap shield.',
    weapons: ['dragging cleaver', 'scrap shield'],
    design: 'Droopy heavy frame that drags a huge cleaver and swings only when it must.',
    profileId: 'berserker',
    attacks: [
      A('slow-chop', 'Slow Chop', 'light', 'close', [10, 5, 12], 2.8, 55, 11, 0.7, 'cleaver'),
      A('drag-cut', 'Drag Cut', 'heavy', 'close', [18, 7, 20], 3.0, 80, 21, 1.7, 'cleaver'),
      A('scrap-bash', 'Scrap Bash', 'heavy', 'close', [13, 5, 15], 2.6, 50, 14, 1.2, 'shield'),
      A('shuffle-step', 'Shuffle Step', 'light', 'close', [9, 4, 11], 2.4, 40, 8, 0.45, 'footL'),
      A('yawn-guard', 'Yawn Guard', 'counter', 'close', [6, 5, 16], 2.7, 70, 16, 2.9, 'shield', { trigger: 'onHit' }),
      A('slouch-rush', 'Slouch Rush', 'dash', 'mid', [15, 12, 18], 5.6, 30, 17, 3.1, 'shoulder', { root: 'root' }),
      A('floor-scrape', 'Floor Scrape', 'aoe', 'close', [19, 10, 24], 3.5, 360, 20, 4.2, 'cleaver', { cat: 'AOE' }),
      A('heavy-sigh', 'Heavy Sigh', 'ranged', 'mid', [14, 6, 16], 8, 35, 13, 2.4, 'chest', { cat: 'Flame' }),
      A('wake-up-swing', 'Wake-Up Swing', 'heavy', 'close', [20, 8, 22], 3.1, 150, 24, 1.9, 'cleaver'),
      A('last-grind', 'Last Grind', 'finisher', 'close', [28, 12, 28], 3.3, 90, 43, 15, 'cleaver'),
    ],
  },
  // ---- kitml (2) ----
  {
    id: 'instructor', name: 'Instructor', role: 'Drill-master sentinel', rig: 'biped',
    height: 3.7, mass: 8.0, speed: 7.8, armor: 31, mocap: 'kitml',
    mocapUse: 'KIT motion-language instruction and gesture takes retargeted to a shield baton and signal emitter.',
    weapons: ['shield baton', 'signal emitter'],
    design: 'Upright sentinel that points, warns and strikes in crisp drill motions.',
    profileId: 'sentinel',
    attacks: [
      A('command-tap', 'Command Tap', 'light', 'close', [7, 4, 9], 2.4, 45, 7, 0.36, 'baton'),
      A('drill-slash', 'Drill Slash', 'light', 'mid', [9, 5, 11], 3.3, 55, 9, 0.48, 'baton'),
      A('discipline-bash', 'Discipline Bash', 'light', 'close', [8, 5, 10], 2.5, 50, 8, 0.42, 'shield'),
      A('warning-shot', 'Warning Shot', 'ranged', 'mid', [9, 4, 11], 10, 8, 9, 0.6, 'shoulder', { cat: 'Bullet Projectile' }),
      A('inspection-guard', 'Inspection Guard', 'counter', 'close', [5, 4, 14], 2.4, 85, 13, 2.3, 'shield', { trigger: 'onBlock' }),
      A('formation-break', 'Formation Break', 'heavy', 'close', [15, 6, 17], 2.7, 60, 17, 1.25, 'baton'),
      A('pace-sweep', 'Pace Sweep', 'heavy', 'mid', [14, 7, 18], 3.5, 120, 16, 1.35, 'baton'),
      A('hold-position', 'Hold Position', 'special', 'close', [12, 10, 16], 2.8, 360, 11, 5.3, 'shield', { cat: 'Shield' }),
      A('signal-flare', 'Signal Flare', 'aoe', 'far', [14, 6, 18], 16, 40, 18, 4.6, 'shoulder', { cat: 'Rocket Projectile' }),
      A('schools-out', "School's Out", 'finisher', 'close', [24, 12, 24], 3.0, 90, 36, 11.8, 'baton'),
    ],
  },
  {
    id: 'pacesetter', name: 'Pacesetter', role: 'Mobile fire director', rig: 'biped',
    height: 4.1, mass: 11.0, speed: 6.8, armor: 34, mocap: 'kitml',
    mocapUse: 'KIT motion-language walking and pointing takes retargeted to a shoulder mortar and spotter.',
    weapons: ['shoulder mortar', 'spotter array'],
    design: 'Walking mortar platform that sets the pace of a fight with arcing shells.',
    profileId: 'artillery',
    attacks: [
      A('range-find', 'Range Find', 'ranged', 'far', [12, 4, 14], 30, 5, 12, 0.8, 'shoulder', { cat: 'Bullet Projectile' }),
      A('mortar-arc', 'Mortar Arc', 'aoe', 'far', [20, 8, 24], 26, 120, 24, 5.2, 'shoulder', { cat: 'Rocket Projectile' }),
      A('cluster-drop', 'Cluster Drop', 'burst', 'far', [18, 12, 22], 24, 100, 7, 4.6, 'shoulder', { cat: 'Rocket Projectile' }),
      A('spotter-shot', 'Spotter Shot', 'ranged', 'mid', [9, 4, 11], 9, 10, 9, 0.6, 'hand', { cat: 'Bullet Projectile' }),
      A('tripod-kick', 'Tripod Kick', 'heavy', 'close', [14, 5, 16], 2.7, 40, 15, 1.3, 'footR'),
      A('shell-slam', 'Shell Slam', 'heavy', 'close', [16, 6, 18], 2.8, 50, 18, 1.5, 'shoulder'),
      A('belly-brace', 'Belly Brace', 'counter', 'close', [6, 5, 16], 2.8, 80, 14, 3.0, 'core', { trigger: 'onBlock' }),
      A('smoke-barrage', 'Smoke Barrage', 'burst', 'mid', [13, 12, 16], 10, 40, 5, 2.0, 'shoulder', { cat: 'Rocket Projectile' }),
      A('seismic-shell', 'Seismic Shell', 'aoe', 'close', [22, 10, 26], 5.0, 360, 25, 6.0, 'shoulder', { cat: 'AOE' }),
      A('grid-eraser', 'Grid Eraser', 'finisher', 'far', [30, 8, 30], 36, 60, 46, 15, 'shoulder', { cat: 'Rocket Projectile' }),
    ],
  },
  // ---- eyesjapan (2) ----
  {
    id: 'spearhead', name: 'Spearhead', role: 'Staff lancer', rig: 'biped',
    height: 3.9, mass: 8.8, speed: 9.2, armor: 26, mocap: 'eyesjapan',
    mocapUse: 'Eyes JAPAN staff and martial arts takes retargeted to a shaft glaive.',
    weapons: ['shaft glaive'],
    design: 'Disciplined lancer with a long glaive that keeps enemies at the end of its reach.',
    profileId: 'duelist',
    attacks: [
      A('glaive-thrust', 'Glaive Thrust', 'light', 'mid', [8, 4, 10], 3.6, 20, 8, 0.4, 'glaive'),
      A('reap-cut', 'Reap Cut', 'light', 'close', [9, 5, 11], 2.9, 80, 9, 0.48, 'glaive'),
      A('rising-pole', 'Rising Pole', 'heavy', 'mid', [14, 7, 16], 3.6, 90, 17, 1.3, 'glaive'),
      A('butt-strike', 'Butt Strike', 'light', 'close', [7, 4, 9], 2.4, 40, 7, 0.35, 'glaive'),
      A('whirl-arc', 'Whirl Arc', 'heavy', 'close', [17, 8, 20], 3.1, 160, 20, 1.6, 'glaive'),
      A('lunge-thrust', 'Lunge Thrust', 'dash', 'mid', [11, 9, 15], 5.0, 25, 15, 2.5, 'glaive', { root: 'root' }),
      A('shaft-guard', 'Shaft Guard', 'counter', 'close', [5, 4, 14], 2.6, 80, 14, 2.4, 'glaive', { trigger: 'onBlock' }),
      A('sweep-leg', 'Sweep Leg', 'light', 'close', [8, 5, 11], 2.9, 110, 9, 0.5, 'legR'),
      A('pole-vault-cut', 'Pole Vault Cut', 'heavy', 'mid', [15, 7, 17], 3.8, 120, 18, 1.45, 'glaive'),
      A('final-stroke', 'Final Stroke', 'finisher', 'mid', [24, 10, 24], 4.0, 60, 37, 12, 'glaive'),
    ],
  },
  {
    id: 'scramble', name: 'Scramble', role: 'Fast skirmisher', rig: 'biped',
    height: 3.2, mass: 5.6, speed: 12.0, armor: 16, mocap: 'eyesjapan',
    mocapUse: 'Eyes JAPAN sprint, jump and strike takes retargeted to a short blade and sprint pack.',
    weapons: ['short blade', 'sprint pack'],
    design: 'Featherweight runner that darts in and out of reach on a rocket sprint pack.',
    profileId: 'skirmisher',
    attacks: [
      A('dash-cut', 'Dash Cut', 'light', 'close', [6, 4, 9], 2.3, 45, 6, 0.3, 'blade'),
      A('quick-slash', 'Quick Slash', 'light', 'mid', [8, 4, 10], 3.3, 55, 8, 0.42, 'blade'),
      A('flip-kick', 'Flip Kick', 'heavy', 'close', [12, 6, 14], 2.6, 50, 14, 1.0, 'footR'),
      A('sprint-tackle', 'Sprint Tackle', 'dash', 'mid', [9, 9, 13], 5.8, 25, 11, 2.2, 'shoulder', { root: 'root' }),
      A('feint-stab', 'Feint Stab', 'light', 'close', [7, 4, 9], 2.4, 40, 7, 0.34, 'blade', { combo: ['dash-cut'] }),
      A('backstep-shot', 'Backstep Shot', 'ranged', 'mid', [8, 3, 10], 10, 10, 8, 0.62, 'wristR', { cat: 'Bullet Projectile' }),
      A('spin-kick', 'Spin Kick', 'heavy', 'mid', [13, 6, 15], 3.4, 120, 15, 1.2, 'footL'),
      A('slip-guard', 'Slip Guard', 'counter', 'close', [4, 4, 14], 2.4, 75, 12, 2.2, 'blade', { trigger: 'onDodge' }),
      A('triple-cut', 'Triple Cut', 'heavy', 'close', [15, 9, 18], 2.7, 70, 20, 1.6, 'blade'),
      A('blur-finish', 'Blur Finish', 'finisher', 'close', [20, 12, 22], 2.9, 80, 34, 10.8, 'blade'),
    ],
  },
  // ---- dancedb (2) ----
  {
    id: 'ribbonstorm', name: 'Ribbonstorm', role: 'Ribbon arc fighter', rig: 'biped',
    height: 3.4, mass: 6.0, speed: 10.2, armor: 18, mocap: 'dancedb',
    mocapUse: 'DanceDB arm-line and turn clips retargeted to plasma ribbon blades.',
    weapons: ['plasma ribbon blades'],
    design: 'Whirling performer with two long plasma ribbons that sweep whole arcs.',
    profileId: 'trickster',
    attacks: [
      A('ribbon-snap', 'Ribbon Snap', 'light', 'mid', [7, 5, 10], 3.6, 70, 8, 0.4, 'ribbonR'),
      A('ribbon-coil', 'Ribbon Coil', 'light', 'close', [8, 5, 11], 2.8, 90, 9, 0.46, 'ribbonL'),
      A('arc-twirl', 'Arc Twirl', 'heavy', 'close', [14, 8, 18], 3.1, 180, 17, 1.5, 'ribbonL'),
      A('whip-line', 'Whip Line', 'ranged', 'mid', [9, 4, 12], 11, 25, 9, 0.58, 'ribbonR', { cat: 'Beam' }),
      A('ribbon-shield', 'Ribbon Shield', 'counter', 'close', [5, 4, 14], 2.5, 90, 12, 2.3, 'ribbonL', { trigger: 'onBlock' }),
      A('dance-rush', 'Dance Rush', 'dash', 'mid', [10, 9, 14], 5.1, 35, 12, 2.4, 'body', { root: 'root' }),
      A('cascade-slash', 'Cascade Slash', 'heavy', 'mid', [16, 8, 18], 3.6, 160, 19, 1.6, 'ribbonR'),
      A('lasso-ribbon', 'Lasso Ribbon', 'special', 'mid', [12, 9, 16], 8, 25, 10, 4.8, 'ribbonR', { cat: 'Grab' }),
      A('strobe-sweep', 'Strobe Sweep', 'aoe', 'close', [17, 10, 20], 3.4, 360, 18, 4.5, 'ribbonL', { cat: 'AOE' }),
      A('grand-ribbon', 'Grand Ribbon', 'finisher', 'mid', [24, 12, 26], 4.2, 140, 36, 12, 'ribbonL'),
    ],
  },
  {
    id: 'pirouette', name: 'Pirouette', role: 'Balanced lancer', rig: 'biped',
    height: 3.7, mass: 7.8, speed: 9.3, armor: 26, mocap: 'dancedb',
    mocapUse: 'DanceDB balance, turn and leap clips retargeted to a pirouette lance and mirror shield.',
    weapons: ['pirouette lance', 'mirror shield'],
    design: 'Poised lancer that spins on one leg and keeps a mirror shield high.',
    profileId: 'duelist',
    attacks: [
      A('lance-prick', 'Lance Prick', 'light', 'mid', [8, 4, 10], 3.5, 20, 8, 0.4, 'lance'),
      A('turn-slash', 'Turn Slash', 'light', 'close', [8, 5, 11], 2.8, 70, 8, 0.45, 'lance'),
      A('balance-kick', 'Balance Kick', 'heavy', 'close', [13, 5, 15], 2.6, 45, 14, 1.05, 'footR'),
      A('spinning-guard', 'Spinning Guard', 'counter', 'close', [5, 4, 15], 2.5, 90, 14, 2.4, 'shield', { trigger: 'onBlock' }),
      A('arabesque-thrust', 'Arabesque Thrust', 'heavy', 'mid', [14, 6, 16], 3.7, 25, 17, 1.3, 'lance'),
      A('jete-cut', 'Jeté Cut', 'dash', 'mid', [11, 9, 15], 5.0, 45, 14, 2.5, 'lance', { root: 'root' }),
      A('mirror-flash', 'Mirror Flash', 'ranged', 'mid', [9, 4, 11], 10, 30, 10, 0.9, 'shield', { cat: 'Beam' }),
      A('pique-sweep', 'Piqué Sweep', 'heavy', 'close', [15, 7, 18], 3.0, 130, 18, 1.4, 'lance'),
      A('fouette-flurry', 'Fouetté Flurry', 'light', 'close', [8, 5, 11], 2.7, 60, 8, 0.4, 'lance', { combo: ['lance-prick'] }),
      A('final-turn', 'Final Turn', 'finisher', 'mid', [24, 10, 24], 4.0, 90, 36, 11.8, 'lance'),
    ],
  },
  // ---- dfaust (2) ----
  {
    id: 'updraft', name: 'Updraft', role: 'Jump-jet striker', rig: 'biped',
    height: 3.3, mass: 6.4, speed: 10.8, armor: 20, mocap: 'dfaust',
    mocapUse: 'DFAUST jump, fall and landing clips retargeted to jump boots and dive gauntlets.',
    weapons: ['jump boots', 'dive gauntlets'],
    design: 'Light jumper that leaps over swings and drops on targets with both fists.',
    profileId: 'brawler',
    attacks: [
      A('hop-jab', 'Hop Jab', 'light', 'close', [6, 4, 9], 2.3, 45, 7, 0.32, 'gauntletL'),
      A('air-kick', 'Air Kick', 'light', 'mid', [8, 5, 10], 3.3, 55, 9, 0.46, 'bootR'),
      A('dive-punch', 'Dive Punch', 'heavy', 'close', [13, 6, 15], 2.6, 40, 16, 1.1, 'gauntletR'),
      A('jump-stomp', 'Jump Stomp', 'aoe', 'close', [15, 10, 18], 3.2, 360, 17, 3.6, 'bootL', { cat: 'AOE' }),
      A('bounce-uppercut', 'Bounce Uppercut', 'heavy', 'close', [12, 5, 14], 2.4, 30, 15, 1.0, 'gauntletL'),
      A('jet-dash', 'Jet Dash', 'dash', 'mid', [9, 9, 13], 5.7, 30, 12, 2.3, 'body', { root: 'root' }),
      A('tuck-slash', 'Tuck Slash', 'light', 'mid', [9, 5, 11], 3.2, 60, 9, 0.48, 'bootR'),
      A('landing-guard', 'Landing Guard', 'counter', 'close', [5, 4, 14], 2.4, 75, 13, 2.3, 'gauntletR', { trigger: 'onDodge' }),
      A('double-drop', 'Double Drop', 'heavy', 'mid', [14, 8, 16], 3.6, 45, 18, 1.45, 'gauntletL'),
      A('sky-fall', 'Sky Fall', 'finisher', 'mid', [22, 10, 22], 4.2, 50, 36, 11.5, 'gauntletR'),
    ],
  },
  {
    id: 'quakestep', name: 'Quakestep', role: 'Stomper', rig: 'biped',
    height: 4.7, mass: 19.0, speed: 5.8, armor: 48, mocap: 'dfaust',
    mocapUse: 'DFAUST jump, landing and heavy fall clips retargeted to seismic boots and boom fists.',
    weapons: ['seismic boots', 'boom fists'],
    design: 'Massive stomper that cracks the floor with every step and punches the ground.',
    profileId: 'berserker',
    attacks: [
      A('stomp', 'Stomp', 'heavy', 'close', [13, 5, 16], 2.8, 60, 16, 1.15, 'bootR'),
      A('quake-step', 'Quake Step', 'aoe', 'close', [17, 10, 20], 3.6, 360, 22, 4.0, 'bootL', { cat: 'AOE' }),
      A('fist-slam', 'Fist Slam', 'heavy', 'close', [16, 6, 18], 2.7, 50, 19, 1.4, 'fistR'),
      A('double-hammer', 'Double Hammer', 'heavy', 'close', [20, 8, 22], 3.0, 90, 25, 1.9, 'fistL'),
      A('shoulder-toss', 'Shoulder Toss', 'dash', 'mid', [13, 12, 17], 5.3, 30, 15, 2.9, 'shoulder', { root: 'root' }),
      A('ground-punch', 'Ground Punch', 'aoe', 'mid', [20, 10, 24], 4.4, 360, 22, 4.8, 'fistR', { cat: 'AOE' }),
      A('shockwave', 'Shockwave', 'special', 'mid', [16, 10, 20], 6.5, 180, 20, 5.8, 'footL', { cat: 'AOE' }),
      A('forward-boot', 'Forward Boot', 'heavy', 'close', [12, 5, 14], 2.8, 35, 14, 1.05, 'bootR'),
      A('brace-and-boom', 'Brace and Boom', 'counter', 'close', [6, 5, 16], 2.8, 70, 17, 3.1, 'fistL', { trigger: 'onHit' }),
      A('fault-line', 'Fault Line', 'finisher', 'close', [28, 14, 28], 3.5, 360, 45, 15, 'bootR', { cat: 'AOE' }),
    ],
  },
  // ---- mixamo (2) ----
  {
    id: 'mixmaster', name: 'Mixmaster', role: 'Assault generalist', rig: 'biped',
    height: 3.9, mass: 9.0, speed: 9.2, armor: 30, mocap: 'mixamo',
    mocapUse: 'Mixamo assault rifle, roll and hit reaction clips retargeted to an assault rifle and bayonet.',
    weapons: ['assault rifle', 'bayonet'],
    design: 'Standard-issue assault frame with a rifle, bayonet and under-barrel flame tube.',
    profileId: 'skirmisher',
    attacks: [
      A('rifle-burst', 'Rifle Burst', 'burst', 'mid', [10, 10, 12], 10, 12, 5, 0.9, 'muzzle', { cat: 'Bullet Projectile' }),
      A('single-shot', 'Single Shot', 'ranged', 'far', [9, 3, 11], 25, 6, 10, 0.55, 'muzzle', { cat: 'Bullet Projectile' }),
      A('bayonet-jab', 'Bayonet Jab', 'light', 'mid', [8, 4, 10], 3.4, 20, 8, 0.42, 'blade'),
      A('stock-hit', 'Stock Hit', 'light', 'close', [7, 4, 9], 2.4, 45, 7, 0.36, 'stock'),
      A('roll-tackle', 'Roll Tackle', 'dash', 'mid', [10, 9, 14], 5.0, 30, 12, 2.4, 'shoulder', { root: 'root' }),
      A('aimed-burst', 'Aimed Burst', 'burst', 'far', [12, 10, 14], 22, 8, 5, 1.5, 'muzzle', { cat: 'Bullet Projectile' }),
      A('grenade-toss', 'Grenade Toss', 'aoe', 'mid', [13, 5, 18], 8, 60, 20, 4.8, 'handL', { cat: 'Rocket Projectile' }),
      A('frag-guard', 'Frag Guard', 'counter', 'close', [5, 4, 14], 2.4, 75, 13, 2.4, 'stock', { trigger: 'onHit' }),
      A('under-barrel-flame', 'Under-Barrel Flame', 'ranged', 'close', [10, 6, 14], 5.5, 35, 15, 2.2, 'under', { cat: 'Flame' }),
      A('suppression-finish', 'Suppression Finish', 'finisher', 'mid', [24, 16, 24], 12, 20, 38, 12, 'muzzle', { cat: 'Bullet Projectile' }),
    ],
  },
  {
    id: 'hardpoint', name: 'Hardpoint', role: 'Heavy gunner', rig: 'biped',
    height: 4.4, mass: 15.0, speed: 6.6, armor: 42, mocap: 'mixamo',
    mocapUse: 'Mixamo heavy weapon and wide stance clips retargeted to a minigun and ammo drum.',
    weapons: ['minigun', 'ammo drum'],
    design: 'Walking gun platform with a rotary minigun and a belt-fed drum on its back.',
    profileId: 'gunner',
    attacks: [
      A('spin-up-burst', 'Spin-Up Burst', 'burst', 'mid', [14, 14, 16], 11, 15, 6, 1.1, 'minigun', { cat: 'Bullet Projectile' }),
      A('sustained-rain', 'Sustained Rain', 'burst', 'far', [16, 18, 18], 22, 15, 6, 2.0, 'minigun', { cat: 'Bullet Projectile' }),
      A('snap-shot', 'Snap Shot', 'ranged', 'mid', [9, 4, 11], 9, 8, 9, 0.55, 'minigun', { cat: 'Bullet Projectile' }),
      A('gun-bash', 'Gun Bash', 'heavy', 'close', [13, 5, 15], 2.7, 50, 15, 1.2, 'minigun'),
      A('drum-charge', 'Drum Charge', 'dash', 'mid', [14, 12, 17], 5.6, 30, 16, 3.1, 'body', { root: 'root' }),
      A('suppressing-arc', 'Suppressing Arc', 'burst', 'mid', [15, 16, 18], 9, 60, 5, 1.8, 'minigun', { cat: 'Bullet Projectile' }),
      A('flak-shell', 'Flak Shell', 'aoe', 'mid', [18, 8, 22], 6.5, 360, 22, 4.8, 'shoulder', { cat: 'AOE' }),
      A('armor-brace', 'Armor Brace', 'counter', 'close', [6, 5, 16], 2.8, 70, 15, 3.0, 'chest', { trigger: 'onHit' }),
      A('bullet-wall', 'Bullet Wall', 'special', 'mid', [16, 12, 20], 9, 40, 16, 5.6, 'minigun', { cat: 'Bullet Projectile' }),
      A('lead-storm', 'Lead Storm', 'finisher', 'mid', [30, 20, 28], 14, 25, 45, 15, 'minigun', { cat: 'Bullet Projectile' }),
    ],
  },
  // ---- rokoko (2) ----
  {
    id: 'oathblade', name: 'Oathblade', role: 'Sword-and-shield veteran', rig: 'biped',
    height: 4.2, mass: 13.0, speed: 7.6, armor: 40, mocap: 'rokoko',
    mocapUse: 'Rokoko sword-and-shield performance clips retargeted to a broadsword and tower shield.',
    weapons: ['broadsword', 'tower shield'],
    design: 'Old war frame with a slab shield, a broadsword and a slow, deliberate step.',
    profileId: 'sentinel',
    attacks: [
      A('oath-slash', 'Oath Slash', 'light', 'close', [9, 5, 11], 2.8, 55, 9, 0.5, 'sword'),
      A('shield-bash', 'Shield Bash', 'heavy', 'close', [12, 5, 14], 2.6, 50, 14, 1.15, 'shield'),
      A('heavy-cut', 'Heavy Cut', 'heavy', 'close', [18, 7, 20], 3.0, 80, 22, 1.7, 'sword'),
      A('vow-guard', 'Vow Guard', 'counter', 'close', [5, 5, 16], 2.5, 90, 16, 2.7, 'shield', { trigger: 'onBlock' }),
      A('step-thrust', 'Step Thrust', 'heavy', 'mid', [14, 6, 16], 3.5, 25, 17, 1.3, 'sword'),
      A('bulwark-rush', 'Bulwark Rush', 'dash', 'mid', [13, 11, 16], 5.2, 30, 15, 2.8, 'shield', { root: 'root' }),
      A('rising-edge', 'Rising Edge', 'light', 'mid', [10, 5, 12], 3.3, 60, 10, 0.58, 'sword'),
      A('shield-edge', 'Shield Edge', 'heavy', 'close', [14, 6, 17], 2.8, 100, 16, 1.4, 'shield'),
      A('oathbreaker', 'Oathbreaker', 'special', 'close', [16, 10, 20], 3.1, 360, 20, 5.5, 'sword', { cat: 'AOE' }),
      A('last-stand', 'Last Stand', 'finisher', 'close', [28, 12, 28], 3.2, 80, 44, 15, 'sword'),
    ],
  },
  {
    id: 'quickdraw', name: 'Quickdraw', role: 'Pistol skirmisher', rig: 'biped',
    height: 3.4, mass: 6.0, speed: 10.6, armor: 20, mocap: 'rokoko',
    mocapUse: 'Rokoko pistol draw, roll and shoot clips retargeted to twin burst pistols.',
    weapons: ['twin burst pistols'],
    design: 'Fast sidearm frame with one pistol on each forearm and a spring-loaded draw.',
    profileId: 'assassin', aiOverrides: { cautionSeconds: 0.3 },
    attacks: [
      A('hip-shot', 'Hip Shot', 'ranged', 'mid', [8, 3, 10], 10, 8, 9, 0.5, 'pistolR', { cat: 'Bullet Projectile' }),
      A('fan-fire', 'Fan Fire', 'burst', 'mid', [10, 10, 13], 9, 25, 5, 0.9, 'pistolL', { cat: 'Bullet Projectile' }),
      A('quickdraw', 'Quickdraw', 'ranged', 'far', [7, 3, 10], 22, 5, 12, 0.7, 'pistolR', { cat: 'Bullet Projectile' }),
      A('pistol-whip', 'Pistol Whip', 'light', 'close', [6, 4, 9], 2.3, 45, 7, 0.32, 'pistolL'),
      A('spin-kick', 'Spin Kick', 'heavy', 'close', [12, 6, 14], 2.6, 70, 14, 1.05, 'footR'),
      A('slip-shot', 'Slip Shot', 'counter', 'close', [5, 4, 13], 2.5, 60, 14, 2.2, 'pistolR', { cat: 'Bullet Projectile', trigger: 'onDodge' }),
      A('roll-shot', 'Roll Shot', 'dash', 'mid', [9, 8, 12], 5.4, 20, 10, 2.3, 'body', { cat: 'Bullet Projectile', root: 'root' }),
      A('reload-feint', 'Reload Feint', 'light', 'close', [8, 5, 11], 2.4, 40, 8, 0.42, 'pistolL'),
      A('cross-fire', 'Cross Fire', 'burst', 'far', [11, 10, 14], 18, 20, 5, 1.6, 'pistolR', { cat: 'Bullet Projectile' }),
      A('last-bullet', 'Last Bullet', 'finisher', 'mid', [20, 6, 22], 12, 8, 36, 11.5, 'pistolR', { cat: 'Bullet Projectile' }),
    ],
  },
  // ---- actorcore (2) ----
  {
    id: 'twinloop', name: 'Twinloop', role: 'Dual-wield arena fighter', rig: 'biped',
    height: 3.5, mass: 6.8, speed: 10.4, armor: 22, mocap: 'actorcore',
    mocapUse: 'ActorCore SLE combat loop packs retargeted to paired short blades.',
    weapons: ['paired short blades'],
    design: 'Clean arena duelist with two matched short blades built for fast chains.',
    profileId: 'duelist',
    attacks: [
      A('left-cut', 'Left Cut', 'light', 'close', [6, 4, 9], 2.4, 45, 7, 0.3, 'bladeL'),
      A('right-cut', 'Right Cut', 'light', 'close', [6, 4, 9], 2.4, 45, 7, 0.3, 'bladeR', { combo: ['left-cut'] }),
      A('scissor-slash', 'Scissor Slash', 'light', 'close', [9, 5, 11], 2.6, 70, 10, 0.5, 'bladeL'),
      A('double-thrust', 'Double Thrust', 'heavy', 'mid', [12, 6, 14], 3.4, 25, 15, 1.05, 'bladeR'),
      A('cross-parry', 'Cross Parry', 'counter', 'close', [5, 4, 14], 2.4, 85, 13, 2.3, 'bladeR', { trigger: 'onBlock' }),
      A('blade-wheel', 'Blade Wheel', 'heavy', 'close', [16, 8, 18], 2.9, 160, 20, 1.6, 'bladeL'),
      A('twin-rush', 'Twin Rush', 'dash', 'mid', [10, 9, 14], 5.1, 30, 13, 2.4, 'body', { root: 'root' }),
      A('riposte-chain', 'Riposte Chain', 'counter', 'close', [5, 4, 14], 2.5, 60, 15, 2.7, 'bladeL', { trigger: 'onDodge' }),
      A('whirl-dance', 'Whirl Dance', 'aoe', 'close', [15, 10, 18], 3.2, 360, 17, 4.3, 'bladeR', { cat: 'AOE' }),
      A('closing-loop', 'Closing Loop', 'finisher', 'close', [23, 12, 24], 3.0, 90, 37, 11.8, 'bladeL'),
    ],
  },
  {
    id: 'breacher', name: 'Breacher', role: 'Shotgun brawler', rig: 'biped',
    height: 4.3, mass: 14.5, speed: 7.0, armor: 42, mocap: 'actorcore',
    mocapUse: 'ActorCore shotgun, door kick and heavy recoil clips retargeted to a breaching shotgun and ram plate.',
    weapons: ['breaching shotgun', 'ram plate'],
    design: 'Close-quarter heavy with a short shotgun on one arm and a ram plate on the other.',
    profileId: 'berserker',
    attacks: [
      A('breach-blast', 'Breach Blast', 'ranged', 'close', [9, 4, 12], 6, 35, 20, 1.5, 'shotgun', { cat: 'Bullet Projectile' }),
      A('double-barrel', 'Double Barrel', 'burst', 'close', [11, 8, 14], 6.5, 35, 10, 1.9, 'shotgun', { cat: 'Bullet Projectile' }),
      A('ram-plate', 'Ram Plate', 'heavy', 'close', [12, 5, 14], 2.6, 50, 14, 1.15, 'shield'),
      A('stock-slam', 'Stock Slam', 'heavy', 'close', [14, 6, 16], 2.7, 45, 16, 1.25, 'shotgun'),
      A('door-kick', 'Door Kick', 'heavy', 'mid', [12, 5, 14], 3.4, 35, 14, 1.15, 'footR'),
      A('charge-breach', 'Charge Breach', 'dash', 'mid', [14, 12, 17], 5.4, 30, 16, 3.0, 'shoulder', { root: 'root' }),
      A('scatter-sweep', 'Scatter Sweep', 'ranged', 'mid', [11, 5, 14], 8, 50, 18, 2.6, 'shotgun', { cat: 'Bullet Projectile' }),
      A('breach-guard', 'Breach Guard', 'counter', 'close', [6, 5, 16], 2.7, 70, 15, 3.0, 'shield', { trigger: 'onHit' }),
      A('shock-slug', 'Shock Slug', 'ranged', 'mid', [12, 5, 15], 10, 15, 20, 3.4, 'shotgun', { cat: 'Rocket Projectile' }),
      A('total-breach', 'Total Breach', 'finisher', 'close', [26, 12, 26], 3.3, 60, 43, 14.5, 'shotgun', { cat: 'Bullet Projectile' }),
    ],
  },
  // ---- truebones (2) ----
  {
    id: 'lopehound', name: 'Lopehound', role: 'Quadruped hunter', rig: 'quadruped',
    height: 2.9, mass: 9.0, speed: 11.0, armor: 30, mocap: 'truebones',
    mocapUse: 'Truebones quadruped run, pounce and bite clips retargeted to a low four-legged frame.',
    weapons: ['jaw pincers', 'back harpoon'],
    design: 'Four-legged hunter with pincer jaws and a harpoon pod on its back.',
    profileId: 'assassin',
    attacks: [
      A('jaw-snap', 'Jaw Snap', 'light', 'close', [6, 4, 9], 2.1, 50, 7, 0.32, 'jaw'),
      A('pounce', 'Pounce', 'dash', 'mid', [9, 9, 13], 6.0, 30, 13, 2.2, 'body', { root: 'root' }),
      A('claw-swipe', 'Claw Swipe', 'light', 'close', [7, 4, 10], 2.2, 60, 8, 0.38, 'clawR'),
      A('tail-sweep', 'Tail Sweep', 'heavy', 'close', [12, 6, 14], 2.8, 150, 15, 1.25, 'tail'),
      A('back-harpoon', 'Back Harpoon', 'ranged', 'far', [10, 4, 12], 22, 8, 11, 0.8, 'harpoon', { cat: 'Bullet Projectile' }),
      A('savage-bite', 'Savage Bite', 'heavy', 'close', [13, 5, 15], 2.3, 35, 17, 1.15, 'jaw'),
      A('crawl-guard', 'Crawl Guard', 'counter', 'close', [5, 4, 14], 2.3, 70, 13, 2.3, 'clawL', { trigger: 'onDodge' }),
      A('leap-rake', 'Leap Rake', 'heavy', 'mid', [12, 7, 15], 3.8, 50, 16, 1.4, 'clawL', { root: 'root' }),
      A('harpoon-drag', 'Harpoon Drag', 'special', 'mid', [13, 9, 16], 8, 20, 12, 4.6, 'harpoon', { cat: 'Grab' }),
      A('alpha-rip', 'Alpha Rip', 'finisher', 'close', [22, 10, 24], 2.6, 60, 35, 11, 'jaw'),
    ],
  },
  {
    id: 'iron-monk', name: 'Iron Monk', role: 'Staff master', rig: 'biped',
    height: 3.8, mass: 8.2, speed: 9.0, armor: 28, mocap: 'truebones',
    mocapUse: 'Truebones kung-fu staff and palm clips retargeted to an iron staff and palm plates.',
    weapons: ['iron staff', 'palm plates'],
    design: 'Calm staff master with a heavy iron staff and open-palm strike plates.',
    profileId: 'sentinel',
    attacks: [
      A('staff-tap', 'Staff Tap', 'light', 'mid', [7, 4, 9], 3.5, 20, 7, 0.36, 'staff'),
      A('palm-strike', 'Palm Strike', 'light', 'close', [8, 4, 10], 2.4, 45, 8, 0.4, 'palmR'),
      A('sweep-circle', 'Sweep Circle', 'heavy', 'mid', [14, 8, 17], 3.7, 150, 17, 1.4, 'staff'),
      A('monk-guard', 'Monk Guard', 'counter', 'close', [5, 5, 15], 2.5, 85, 14, 2.4, 'palmL', { trigger: 'onBlock' }),
      A('spinning-staff', 'Spinning Staff', 'heavy', 'close', [16, 8, 19], 3.0, 160, 19, 1.55, 'staff'),
      A('crane-kick', 'Crane Kick', 'heavy', 'mid', [13, 6, 15], 3.5, 45, 15, 1.2, 'footL'),
      A('pressure-point', 'Pressure Point', 'light', 'close', [7, 4, 9], 2.3, 35, 9, 0.38, 'palmL', { combo: ['palm-strike'] }),
      A('iron-palm', 'Iron Palm', 'special', 'close', [14, 10, 18], 2.8, 360, 18, 5.1, 'palmR', { cat: 'AOE' }),
      A('staff-vault', 'Staff Vault', 'dash', 'mid', [11, 9, 14], 5.0, 30, 13, 2.4, 'staff', { root: 'root' }),
      A('silent-bell', 'Silent Bell', 'finisher', 'mid', [24, 10, 24], 4.0, 70, 37, 12, 'staff'),
    ],
  },
  // ---- h36m (2) ----
  {
    id: 'greeter', name: 'Greeter', role: 'Pose-master sentinel', rig: 'biped',
    height: 3.7, mass: 8.5, speed: 7.5, armor: 32, mocap: 'h36m',
    mocapUse: 'Human3.6M greeting, posing, waiting and walking clips retargeted to a signal shield and palm cannon.',
    weapons: ['signal shield', 'palm cannon'],
    design: 'Formal sentinel that greets intruders with a raised palm, then a palm cannon shot.',
    profileId: 'sentinel', aiOverrides: { cautionSeconds: 1.5 },
    attacks: [
      A('welcome-jab', 'Welcome Jab', 'light', 'close', [7, 4, 9], 2.4, 45, 7, 0.36, 'palmR'),
      A('signal-backhand', 'Signal Backhand', 'light', 'close', [8, 5, 10], 2.4, 60, 8, 0.44, 'palmL'),
      A('shield-greet', 'Shield Greet', 'heavy', 'close', [12, 5, 14], 2.6, 50, 13, 1.1, 'shield'),
      A('polite-shot', 'Polite Shot', 'ranged', 'mid', [9, 4, 11], 10, 8, 9, 0.6, 'palmCannon', { cat: 'Bullet Projectile' }),
      A('wave-sweep', 'Wave Sweep', 'heavy', 'mid', [14, 7, 16], 3.4, 120, 16, 1.3, 'armR'),
      A('pose-guard', 'Pose Guard', 'counter', 'close', [5, 4, 14], 2.5, 85, 14, 2.3, 'shield', { trigger: 'onBlock' }),
      A('escort-push', 'Escort Push', 'dash', 'mid', [11, 9, 14], 4.9, 30, 12, 2.4, 'shield', { root: 'root' }),
      A('beacon-flash', 'Beacon Flash', 'special', 'close', [13, 10, 17], 3.0, 360, 13, 5.2, 'shield', { cat: 'Shield' }),
      A('gesture-combo', 'Gesture Combo', 'light', 'close', [7, 5, 9], 2.4, 50, 8, 0.4, 'palmL', { combo: ['welcome-jab'] }),
      A('closing-statement', 'Closing Statement', 'finisher', 'close', [24, 12, 24], 2.9, 80, 36, 11.8, 'palmCannon', { cat: 'AOE' }),
    ],
  },
  {
    id: 'anchorite', name: 'Anchorite', role: 'Deployable turret', rig: 'biped',
    height: 4.0, mass: 12.5, speed: 5.5, armor: 36, mocap: 'h36m',
    mocapUse: 'Human3.6M sitting, standing and waiting clips retargeted to a planted mortar pod frame.',
    weapons: ['mortar pods', 'gyro stabilizer'],
    design: 'Heavy emplacement frame that locks its legs like a chair and becomes a mortar battery.',
    profileId: 'artillery', aiOverrides: { detection: 36 },
    attacks: [
      A('deploy-shot', 'Deploy Shot', 'ranged', 'far', [12, 4, 14], 28, 6, 12, 0.8, 'pod', { cat: 'Bullet Projectile' }),
      A('anchored-burst', 'Anchored Burst', 'burst', 'far', [16, 14, 18], 24, 15, 6, 1.9, 'pod', { cat: 'Bullet Projectile' }),
      A('arc-mortar', 'Arc Mortar', 'aoe', 'far', [20, 8, 24], 30, 100, 24, 5.2, 'mortar', { cat: 'Rocket Projectile' }),
      A('turret-sweep', 'Turret Sweep', 'burst', 'mid', [14, 14, 18], 10, 40, 5, 1.7, 'pod', { cat: 'Bullet Projectile' }),
      A('gyro-kick', 'Gyro Kick', 'heavy', 'close', [14, 5, 16], 2.8, 40, 15, 1.25, 'footR'),
      A('pod-slam', 'Pod Slam', 'heavy', 'close', [17, 6, 19], 2.9, 50, 19, 1.5, 'pod'),
      A('raised-guard', 'Raised Guard', 'counter', 'close', [6, 5, 16], 2.8, 80, 15, 3.0, 'core', { trigger: 'onHit' }),
      A('satellite-drop', 'Satellite Drop', 'aoe', 'mid', [18, 8, 22], 8, 120, 21, 5.0, 'mortar', { cat: 'Rocket Projectile' }),
      A('overpressure', 'Overpressure', 'special', 'close', [18, 10, 22], 5.5, 360, 22, 6.0, 'core', { cat: 'AOE' }),
      A('full-battery', 'Full Battery', 'finisher', 'far', [30, 10, 30], 34, 60, 45, 15, 'pod', { cat: 'Rocket Projectile' }),
    ],
  },
  // ---- light runners (6): two legs, reverse-bent / extra-joint knees, leg arms ----
  {
    id: 'skitter', name: 'Skitter', role: 'Digitigrade sprinter', rig: 'biped', runner: true,
    limbs: { legs: 2, legStyle: 'reverse-bent', extraJoint: false, legSegments: 2, legArms: true,
      note: 'Digitigrade reverse-bent legs; both arms are leg-shaped limbs with knee, shin and foot-talons used as weapons.' },
    height: 2.9, mass: 4.2, speed: 13.5, armor: 14, mocap: 'eyesjapan',
    mocapUse: 'Eyes JAPAN sprint, jump and quick-strike takes retargeted to a reverse-bent runner with leg arms.',
    weapons: ['leg-arm talons', 'digitigrade feet'],
    design: 'Tiny digitigrade sprinter that runs on reversed knees and slashes with its leg-shaped arms.',
    profileId: 'assassin',
    attacks: [
      A('ankle-nick', 'Ankle Nick', 'light', 'close', [5, 3, 7], 2.0, 40, 5, 0.24, 'legArmL'),
      A('double-talon', 'Double Talon', 'light', 'close', [6, 4, 8], 2.2, 55, 6, 0.3, 'legArmR', { combo: ['ankle-nick'] }),
      A('heel-flick', 'Heel Flick', 'light', 'mid', [7, 4, 9], 3.0, 50, 7, 0.36, 'footR'),
      A('reverse-stomp', 'Reverse Stomp', 'heavy', 'close', [10, 5, 12], 2.4, 40, 12, 0.85, 'footL'),
      A('leg-arm-scissor', 'Leg-Arm Scissor', 'heavy', 'close', [12, 6, 14], 2.6, 80, 14, 1.05, 'legArmL'),
      A('skitter-dash', 'Skitter Dash', 'dash', 'mid', [8, 8, 12], 5.4, 25, 9, 1.9, 'legArmR', { root: 'root' }),
      A('split-leap', 'Split Leap', 'heavy', 'mid', [10, 6, 12], 3.3, 45, 11, 0.95, 'legArmL', { root: 'root' }),
      A('ankle-parry', 'Ankle Parry', 'counter', 'close', [4, 3, 12], 2.1, 75, 10, 1.8, 'legArmL', { trigger: 'onDodge' }),
      A('spit-dart', 'Spit Dart', 'ranged', 'mid', [7, 3, 9], 9, 8, 7, 0.55, 'chest', { cat: 'Bullet Projectile' }),
      A('thousand-needles', 'Thousand Needles', 'finisher', 'close', [18, 10, 20], 2.4, 50, 30, 9.5, 'legArmR', { cat: 'Melee Damage' }),
    ],
  },
  {
    id: 'springhare', name: 'Springhare', role: 'Spring-leg jumper', rig: 'biped', runner: true,
    limbs: { legs: 2, legStyle: 'extra-joint', extraJoint: true, legSegments: 3, legArms: true,
      note: 'Three-segment spring legs with an extra joint; arms are folded spring leg-arms that punch out straight.' },
    height: 3.0, mass: 4.6, speed: 13.0, armor: 15, mocap: 'lafan1',
    mocapUse: 'LAFAN1 jump, obstacle and quick-step takes retargeted to a spring-leg runner with leg arms.',
    weapons: ['spring leg-arms', 'coil feet'],
    design: 'Spring-loaded jumper with a third joint in each leg and leg-arms that fold like a hare.',
    profileId: 'skirmisher',
    attacks: [
      A('spring-jab', 'Spring Jab', 'light', 'mid', [6, 3, 8], 3.0, 35, 6, 0.28, 'legArmL'),
      A('coil-kick', 'Coil Kick', 'light', 'mid', [7, 4, 9], 3.2, 45, 7, 0.34, 'footR'),
      A('triple-joint-hook', 'Triple-Joint Hook', 'heavy', 'close', [11, 5, 13], 2.5, 60, 13, 0.9, 'legArmR'),
      A('rabbit-punch', 'Rabbit Punch', 'heavy', 'close', [10, 5, 12], 2.3, 40, 12, 0.85, 'legArmL'),
      A('bound-dash', 'Bound Dash', 'dash', 'mid', [8, 8, 12], 5.8, 25, 10, 2.0, 'legArmR', { root: 'root' }),
      A('double-hop-kick', 'Double Hop Kick', 'heavy', 'mid', [11, 6, 13], 3.4, 50, 12, 1.0, 'footL', { root: 'root' }),
      A('spring-brace', 'Spring Brace', 'counter', 'close', [4, 3, 12], 2.2, 70, 10, 1.9, 'legArmL', { trigger: 'onDodge' }),
      A('sweep-leap', 'Sweep Leap', 'light', 'close', [8, 5, 10], 2.7, 100, 8, 0.42, 'footR'),
      A('coil-burst', 'Coil Burst', 'aoe', 'close', [12, 8, 16], 2.9, 360, 13, 3.0, 'footL', { cat: 'AOE' }),
      A('final-bound', 'Final Bound', 'finisher', 'mid', [18, 10, 20], 3.8, 45, 30, 9.2, 'legArmR'),
    ],
  },
  {
    id: 'scissorstep', name: 'Scissorstep', role: 'Scissor-kick runner', rig: 'biped', runner: true,
    limbs: { legs: 2, legStyle: 'reverse-bent+extra-joint', extraJoint: true, legSegments: 3, legArms: true,
      note: 'Reverse-bent legs with an extra joint; both leg-arms end in scissor blades that snap open and closed.' },
    height: 3.1, mass: 5.0, speed: 12.4, armor: 16, mocap: 'style100',
    mocapUse: '100STYLE long-stride and skidding run styles retargeted to a double-jointed runner with leg arms.',
    weapons: ['scissor leg-arms', 'heel blades'],
    design: 'Stylish double-jointed kicker that runs in long strides and fights with scissor leg-arms.',
    profileId: 'brawler',
    attacks: [
      A('scissor-snip', 'Scissor Snip', 'light', 'close', [5, 4, 8], 2.1, 45, 5, 0.25, 'legArmL'),
      A('cross-snip', 'Cross Snip', 'light', 'close', [6, 4, 8], 2.2, 50, 6, 0.3, 'legArmR', { combo: ['scissor-snip'] }),
      A('strut-kick', 'Strut Kick', 'light', 'mid', [7, 4, 9], 3.1, 50, 7, 0.36, 'footR'),
      A('heel-blade', 'Heel Blade', 'heavy', 'close', [10, 5, 12], 2.4, 45, 12, 0.85, 'footL'),
      A('scissor-slam', 'Scissor Slam', 'heavy', 'close', [12, 6, 14], 2.6, 70, 14, 1.05, 'legArmL'),
      A('run-through', 'Run-Through', 'dash', 'mid', [8, 8, 12], 5.6, 25, 10, 2.0, 'legArmR', { root: 'root' }),
      A('skid-sweep', 'Skid Sweep', 'light', 'mid', [8, 5, 10], 3.3, 90, 8, 0.44, 'footR'),
      A('strut-parry', 'Strut Parry', 'counter', 'close', [4, 4, 12], 2.2, 80, 9, 1.9, 'legArmR', { trigger: 'onDodge' }),
      A('double-heel-whirl', 'Double Heel Whirl', 'aoe', 'close', [12, 8, 15], 2.9, 360, 13, 3.1, 'footL', { cat: 'AOE' }),
      A('final-straddle', 'Final Straddle', 'finisher', 'close', [19, 10, 20], 2.5, 60, 29, 9.4, 'legArmL'),
    ],
  },
  {
    id: 'pistonjack', name: 'Pistonjack', role: 'Piston-leg sprinter', rig: 'biped', runner: true,
    limbs: { legs: 2, legStyle: 'extra-joint', extraJoint: true, legSegments: 3, legArms: true,
      note: 'Three-segment piston legs with an extra knee joint; leg-arms carry piston rams and clamp hands.' },
    height: 3.2, mass: 5.4, speed: 12.0, armor: 17, mocap: 'amass',
    mocapUse: 'AMASS sprint, jump and strike clips retargeted to an extra-joint piston runner with leg arms.',
    weapons: ['piston leg-arms', 'clamp feet'],
    design: 'Piston-legged sprinter with a third leg joint that snaps straight to punch and kick.',
    profileId: 'skirmisher',
    attacks: [
      A('piston-tap', 'Piston Tap', 'light', 'close', [5, 3, 8], 2.2, 40, 6, 0.26, 'legArmL'),
      A('snap-knee', 'Snap Knee', 'light', 'close', [6, 4, 9], 2.2, 35, 7, 0.32, 'kneeR'),
      A('clamp-kick', 'Clamp Kick', 'light', 'mid', [7, 4, 9], 3.1, 45, 7, 0.34, 'footR'),
      A('piston-jack', 'Piston Jack', 'heavy', 'close', [10, 5, 12], 2.4, 45, 13, 0.86, 'legArmR'),
      A('third-joint-slam', 'Third-Joint Slam', 'heavy', 'close', [12, 6, 14], 2.6, 65, 14, 1.0, 'legArmL'),
      A('overdrive-rush', 'Overdrive Rush', 'dash', 'mid', [8, 8, 12], 5.7, 25, 10, 2.0, 'legArmR', { root: 'root' }),
      A('clamp-guard', 'Clamp Guard', 'counter', 'close', [4, 3, 12], 2.2, 70, 10, 1.9, 'legArmL', { trigger: 'onDodge' }),
      A('air-piston', 'Air Piston', 'heavy', 'mid', [11, 6, 13], 3.4, 45, 12, 0.96, 'footL', { root: 'root' }),
      A('piston-volley', 'Piston Volley', 'special', 'close', [11, 8, 14], 2.7, 360, 11, 2.8, 'legArmR', { cat: 'AOE' }),
      A('full-stroke', 'Full Stroke', 'finisher', 'close', [18, 10, 20], 2.6, 60, 30, 9.3, 'legArmL'),
    ],
  },
  {
    id: 'needlefoot', name: 'Needlefoot', role: 'Needle-foot racer', rig: 'biped', runner: true,
    limbs: { legs: 2, legStyle: 'reverse-bent', extraJoint: false, legSegments: 2, legArms: true,
      note: 'Thin reverse-bent legs with needle feet; the leg-arms end in long stiletto points for stabbing.' },
    height: 2.8, mass: 3.8, speed: 14.0, armor: 12, mocap: 'movi',
    mocapUse: 'MoVi agile dance and leap takes retargeted to a thin reverse-bent runner with leg arms.',
    weapons: ['needle leg-arms', 'stiletto feet'],
    design: 'Extremely light needle-foot runner that darts on thin reverse-bent legs and stabs with leg-arms.',
    profileId: 'assassin',
    attacks: [
      A('needle-prick', 'Needle Prick', 'light', 'mid', [4, 3, 7], 2.8, 20, 5, 0.22, 'legArmR'),
      A('stiletto-kick', 'Stiletto Kick', 'light', 'close', [5, 3, 8], 2.2, 35, 6, 0.26, 'footR'),
      A('heel-needle', 'Heel Needle', 'light', 'mid', [6, 4, 8], 3.0, 30, 7, 0.32, 'footL'),
      A('needle-riposte', 'Needle Riposte', 'counter', 'close', [4, 3, 11], 2.1, 65, 9, 1.7, 'legArmL', { trigger: 'onDodge' }),
      A('double-prick', 'Double Prick', 'light', 'close', [6, 4, 8], 2.1, 40, 6, 0.28, 'legArmL', { combo: ['needle-prick'] }),
      A('dart-dash', 'Dart Dash', 'dash', 'mid', [7, 7, 11], 5.9, 25, 9, 1.8, 'legArmR', { root: 'root' }),
      A('needle-sweep', 'Needle Sweep', 'heavy', 'close', [10, 5, 12], 2.4, 90, 11, 0.82, 'legArmL'),
      A('stiletto-drop', 'Stiletto Drop', 'heavy', 'mid', [10, 6, 12], 3.2, 40, 11, 0.9, 'footR', { root: 'root' }),
      A('lattice-cut', 'Lattice Cut', 'aoe', 'close', [11, 8, 14], 2.6, 360, 11, 2.7, 'legArmR', { cat: 'AOE' }),
      A('last-stitch', 'Last Stitch', 'finisher', 'close', [17, 9, 19], 2.2, 45, 27, 8.8, 'legArmR'),
    ],
  },
  {
    id: 'blinkstep', name: 'Blinkstep', role: 'Double-joint hopper', rig: 'biped', runner: true,
    limbs: { legs: 2, legStyle: 'reverse-bent+extra-joint', extraJoint: true, legSegments: 3, legArms: true,
      note: 'Reverse-bent legs with a second knee joint; leg-arms split at the elbow to feint and strike from two angles.' },
    height: 3.0, mass: 4.4, speed: 13.2, armor: 14, mocap: 'mixamo',
    mocapUse: 'Mixamo run, dodge and roll clips retargeted to a double-joint hopper with leg arms.',
    weapons: ['double-joint leg-arms', 'split-toe feet'],
    design: 'Hopping double-joint runner that splits its legs and leg-arms into fast feints and kicks.',
    profileId: 'trickster',
    attacks: [
      A('blink-jab', 'Blink Jab', 'light', 'close', [5, 3, 7], 2.1, 40, 5, 0.24, 'legArmL'),
      A('split-toe-kick', 'Split-Toe Kick', 'light', 'mid', [6, 4, 8], 3.1, 45, 6, 0.3, 'footR'),
      A('double-joint-cut', 'Double-Joint Cut', 'heavy', 'close', [10, 5, 12], 2.3, 55, 12, 0.84, 'legArmR'),
      A('feint-strike', 'Feint Strike', 'light', 'close', [5, 4, 8], 2.1, 50, 6, 0.27, 'legArmL', { combo: ['blink-jab'] }),
      A('hop-step', 'Hop Step', 'dash', 'mid', [7, 7, 11], 5.5, 25, 9, 1.9, 'footL', { root: 'root' }),
      A('blink-kick', 'Blink Kick', 'light', 'mid', [6, 4, 9], 3.2, 60, 7, 0.34, 'footR'),
      A('mirror-legs', 'Mirror Legs', 'counter', 'close', [4, 3, 11], 2.2, 80, 9, 1.8, 'legArmR', { trigger: 'onDodge' }),
      A('double-joint-slam', 'Double-Joint Slam', 'heavy', 'mid', [11, 6, 13], 3.4, 55, 12, 0.98, 'legArmL'),
      A('double-brace', 'Double Brace', 'special', 'close', [10, 7, 12], 2.5, 360, 10, 2.6, 'legArmR', { cat: 'AOE' }),
      A('vanish-kick', 'Vanish Kick', 'finisher', 'mid', [17, 9, 19], 3.6, 40, 28, 9.0, 'footR'),
    ],
  },
];

export const MECHA_40 = RAW_MECHS.map((raw) => {
  const attacks = raw.attacks.map((a) => ({ ...a, clip: `${raw.mocap}/${raw.id}/${a.key}` }));
  const { profileId, aiOverrides = {}, ...rest } = raw;
  return { ...rest, profileId, attacks, ai: makeAI(profileId, attacks, aiOverrides) };
});

export const MECH_BY_ID = Object.fromEntries(MECHA_40.map((m) => [m.id, m]));

export const ROSTER_STATS = {
  mechs: MECHA_40.length,
  mocapSources: MOCAP_SOURCES.length,
  attacksPerMech: 10,
  attackLoops: MECHA_40.reduce((n, m) => n + m.attacks.length, 0),
  aiProfiles: Object.keys(AI_LOOP_PROFILES).length,
  runners: MECHA_40.filter((m) => m.runner).length,
};

export function validateRoster() {
  const errors = [];
  const check = (ok, msg) => { if (!ok) errors.push(msg); };
  const sourceIds = new Set(MOCAP_SOURCES.map((s) => s.id));
  const used = Object.fromEntries(MOCAP_SOURCES.map((s) => [s.id, 0]));
  const kindCounts = {}, bandCounts = {}, catCounts = {}, profileCounts = {};
  const ids = new Set(), names = new Set();

  check(MOCAP_SOURCES.length === 20, `sources: need 20, got ${MOCAP_SOURCES.length}`);
  check(sourceIds.size === MOCAP_SOURCES.length, 'sources: duplicate ids');
  for (const s of MOCAP_SOURCES) {
    check(typeof s.name === 'string' && s.name.length > 0, `source ${s.id}: missing name`);
    check(['open', 'research', 'commercial-library'].includes(s.kind), `source ${s.id}: bad kind ${s.kind}`);
    check(typeof s.license === 'string' && s.license.length > 0, `source ${s.id}: missing license note`);
  }
  check(MECHA_40.length === 46, `mechs: need 46, got ${MECHA_40.length}`);
  const runners = [];

  for (const m of MECHA_40) {
    check(!ids.has(m.id), `duplicate mech id: ${m.id}`); ids.add(m.id);
    check(!names.has(m.name), `duplicate mech name: ${m.name}`); names.add(m.name);
    check(sourceIds.has(m.mocap), `${m.id}: unknown mocap ${m.mocap}`);
    if (sourceIds.has(m.mocap)) used[m.mocap] += 1;
    check(['biped', 'quadruped'].includes(m.rig), `${m.id}: bad rig ${m.rig}`);
    check(m.height >= 2.8 && m.height <= 5.0, `${m.id}: height ${m.height} outside 2.8..5.0`);
    for (const f of ['mass', 'speed', 'armor']) check(m[f] > 0, `${m.id}: ${f} must be > 0`);
    check(Array.isArray(m.weapons) && m.weapons.length > 0, `${m.id}: missing weapons`);
    check(typeof m.design === 'string' && m.design.length > 0, `${m.id}: missing design`);
    check(typeof m.mocapUse === 'string' && m.mocapUse.length > 0, `${m.id}: missing mocapUse`);
    check(m.attacks.length === 10, `${m.id}: need 10 attack loops, got ${m.attacks.length}`);
    if (m.runner) {
      runners.push(m);
      const lb = m.limbs;
      check(!!lb, `${m.id}: runner needs limbs`);
      if (lb) {
        check(lb.legs === 2, `${m.id}: runner must have 2 legs`);
        check(['reverse-bent', 'extra-joint', 'reverse-bent+extra-joint'].includes(lb.legStyle), `${m.id}: bad legStyle ${lb.legStyle}`);
        check(lb.legArms === true, `${m.id}: runner needs legArms`);
        check(lb.extraJoint === (lb.legStyle !== 'reverse-bent'), `${m.id}: extraJoint flag does not match legStyle`);
        check(lb.legSegments === (lb.extraJoint ? 3 : 2), `${m.id}: bad legSegments ${lb.legSegments}`);
        check(typeof lb.note === 'string' && lb.note.length > 0, `${m.id}: missing limbs.note`);
      }
      check(m.rig === 'biped', `${m.id}: runner must be biped`);
      check(m.height <= 3.4 && m.mass <= 6.0 && m.armor <= 20, `${m.id}: runner exceeds light limits`);
      check(m.speed >= 12.0, `${m.id}: runner speed ${m.speed} below 12 m/s`);
      check(m.attacks.some((a) => a.event.target.startsWith('legArm')), `${m.id}: runner needs leg-arm attacks`);
      check(m.attacks.filter((a) => a.event.target.startsWith('legArm')).length >= 4, `${m.id}: runner needs at least 4 leg-arm attack loops`);
    } else {
      check(!m.limbs, `${m.id}: limbs field is for runner mechs`);
    }

    const profile = AI_LOOP_PROFILES[m.profileId];
    check(!!profile, `${m.id}: unknown AI profile ${m.profileId}`);
    profileCounts[m.profileId] = (profileCounts[m.profileId] || 0) + 1;
    const ai = m.ai;
    check(!!ai, `${m.id}: missing ai config`);
    if (ai) {
      check(AI_BEHAVIOR_TYPES.includes(ai.behavior), `${m.id}: bad behavior ${ai.behavior}`);
      check(AI_CONFIDENCE_LEVELS.includes(ai.confidence), `${m.id}: bad confidence ${ai.confidence}`);
      check(AI_PICK_TYPES.includes(ai.pickType), `${m.id}: bad pickType ${ai.pickType}`);
      check(ai.cautionSeconds >= 0, `${m.id}: cautionSeconds < 0`);
      check(ai.detection > 0, `${m.id}: detection <= 0`);
      check(ai.attackCooldown > 0, `${m.id}: attackCooldown <= 0`);
      check(ai.fleeAtHp >= 0 && ai.fleeAtHp < 1, `${m.id}: fleeAtHp out of range`);
      check(Array.isArray(ai.phases), `${m.id}: phases must be an array`);
      check(ai.events && ai.events.attack === 'CreateAbility', `${m.id}: missing attack event`);
      check(!!ai.bandRanges && ['close', 'mid', 'far'].every((k) => Array.isArray(ai.bandRanges[k]) && ai.bandRanges[k].length === 2), `${m.id}: bad bandRanges`);
      for (const k of AI_COMBAT_ACTION_KEYS) {
        const a = ai.combatActions && ai.combatActions[k];
        check(!!a && typeof a.enabled === 'boolean' && a.chance >= 0 && a.chance <= 1 && a.cooldown >= 0, `${m.id}: bad combat action ${k}`);
      }
      check(ai.attackOrder.length === 10, `${m.id}: attackOrder length ${ai.attackOrder.length}`);
    }

    const keys = new Set();
    for (const a of m.attacks) {
      check(!keys.has(a.key), `${m.id}: duplicate attack key ${a.key}`); keys.add(a.key);
      check(!!KIND_META[a.kind], `${m.id}/${a.key}: bad kind ${a.kind}`);
      check(['close', 'mid', 'far'].includes(a.band), `${m.id}/${a.key}: bad band ${a.band}`);
      kindCounts[a.kind] = (kindCounts[a.kind] || 0) + 1;
      bandCounts[a.band] = (bandCounts[a.band] || 0) + 1;
      catCounts[a.ability.category] = (catCounts[a.ability.category] || 0) + 1;
      check(a.loop === true && a.fps === 30, `${m.id}/${a.key}: loop/fps flags`);
      for (const t of ['windup', 'active', 'recover']) check(Number.isInteger(a.timing[t]) && a.timing[t] > 0, `${m.id}/${a.key}: bad timing.${t}`);
      check(a.hitAt === +(a.timing.windup / 30).toFixed(2), `${m.id}/${a.key}: hitAt mismatch`);
      check(a.event.type === 'CreateAbility' && a.event.frame === a.timing.windup, `${m.id}/${a.key}: attack event mismatch`);
      check(ABILITY_CATEGORIES.includes(a.ability.category), `${m.id}/${a.key}: bad ability category ${a.ability.category}`);
      check(a.reach > 0 && a.arc > 0 && a.arc <= 360, `${m.id}/${a.key}: bad reach/arc`);
      check(a.damage > 0 && a.cooldown > 0 && a.weight > 0, `${m.id}/${a.key}: bad damage/cooldown/weight`);
      check(typeof (a.event.target || '') === 'string' && a.event.target.length > 0, `${m.id}/${a.key}: missing event target`);
      check(['in-place', 'root'].includes(a.rootMotion), `${m.id}/${a.key}: bad rootMotion`);
      if (a.kind === 'finisher') check(a.condition === 'targetHpBelow35', `${m.id}/${a.key}: finisher needs targetHpBelow35`);
      if (a.kind === 'counter') check(typeof a.trigger === 'string' && a.trigger.startsWith('on'), `${m.id}/${a.key}: counter needs a trigger`);
      for (const c of a.combo) check(keys.has(c) || m.attacks.some((x) => x.key === c), `${m.id}/${a.key}: combo target ${c} missing`);
      check(a.clip === `${m.mocap}/${m.id}/${a.key}`, `${m.id}/${a.key}: bad clip id ${a.clip}`);
    }
    if (ai) {
      const bandKeys = ['close', 'mid', 'far'].flatMap((b) => ai.bands[b]);
      check(bandKeys.length === 10, `${m.id}: ai bands hold ${bandKeys.length} keys, need 10`);
      for (const a of m.attacks) check(ai.bands[a.band].includes(a.key), `${m.id}: ${a.key} missing from ai.bands.${a.band}`);
      for (const k of ai.attackOrder) check(keys.has(k), `${m.id}: ai.attackOrder has unknown key ${k}`);
    }
    check(m.attacks.some((a) => a.band === 'close'), `${m.id}: needs at least one close attack loop`);
  }

  check(runners.length >= 4 && runners.length <= 6, `light runners: need 4-6, got ${runners.length}`);
  const legStyles = new Set(runners.map((m) => m.limbs && m.limbs.legStyle).filter(Boolean));
  check(legStyles.has('reverse-bent'), 'light runners: need at least one reverse-bent runner');
  check([...legStyles].some((s) => s.includes('extra-joint')), 'light runners: need at least one extra-joint runner');
  check([...legStyles].some((s) => s === 'reverse-bent' || s === 'extra-joint'), 'light runners: need pure reverse-bent or extra-joint variants');
  for (const s of MOCAP_SOURCES) check(used[s.id] >= 2, `source ${s.id}: used by ${used[s.id]} mechs, need at least 2`);
  check(ROSTER_STATS.attackLoops === 460, `attack loops: need 460, got ${ROSTER_STATS.attackLoops}`);

  return {
    ok: errors.length === 0,
    errors,
    stats: {
      ...ROSTER_STATS,
      kinds: kindCounts,
      bands: bandCounts,
      abilityCategories: catCounts,
      profiles: profileCounts,
      runnerIds: runners.map((m) => m.id),
      legStyles: [...legStyles],
      maxHeight: Math.max(...MECHA_40.map((m) => m.height)),
    },
  };
}
