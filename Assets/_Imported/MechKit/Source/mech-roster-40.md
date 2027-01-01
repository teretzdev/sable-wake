# IRONHOLD MECHA DEPOT — 46 mech roster on 20 mocap sources

This pack defines **46 original mecha** built on **20 different mocap data sources**: a base of 40 mechs (2 per source) plus **6 light runner mechs** (two legs, reverse-bent or extra-joint knees, and no arms — they fight with leg kicks). Each mech has **10 looping attack clips** (460 attack loops in total) and an AI loop configuration shaped like **Emerald AI 2025** (Behavior, Animation Profile, Combat Actions, Ability Objects, Animation Events, Pick Type, Cooldowns, Phases).

Data source: `mech-roster-40.mjs` (exports `MOCAP_SOURCES`, `MECHA_40`, `AI_LOOP_PROFILES`, `AI_STATE_LOOP`, `KIND_META`, `validateRoster`). This file is generated from that module.

## Status and limits

- Design and data pack only. No 3D meshes, rigs, motion clips or runtime AI code are built yet.
- Clip ids use the pattern `<mocap>/<mech>/<attack-key>` (for example `cmu/knucklebox/piston-jab`). They are slot names for retargeted clips.
- All 46 mechs are 2.8–4.7 m tall, so they fit under the IRONHOLD ring door headers (5.3 m).
- The 6 light runners mark their leg setup with `runner: true` and a `limbs` object: `legs: 2`, `legStyle`, `extraJoint`, `legSegments`, `arms: 0`, plus a short note.
- Every mocap source has its own license. Research datasets are mostly non-commercial; commercial libraries need a purchase. Check the license before shipping any retargeted clip.
- No existing Ironhold class or roster name is reused; all 46 names are new.

## Counts

- Mechs: 46 (40 base + 6 light runners)
- Mocap sources: 20 (each source has 2 mechs; 6 sources carry a third mech, a light runner)
- Attack loops: 460 (10 per mech)
- AI loop profiles: 10
- Attack kinds: light 108, heavy 104, dash 41, grab 6, counter 51, finisher 46, special 27, ranged 35, burst 21, aoe 21
- Bands: close 259, mid 168, far 33
- Ability categories: Melee Damage 303, Grab 13, AOE 57, Bullet Projectile 53, Beam 8, Shield 6, Flame 3, Rocket Projectile 16, Buff 1

## Light runner mechs

All 6 runners are two-legged, light (under 3.4 m, under 6 t, 12+ m/s) and have **no arms**: they fight with leg kicks using knee, shin and foot-claw parts. Some legs are **reverse-bent** (digitigrade, knee bends back like a bird leg); some carry an **extra joint** (a third leg segment); two have both.

| Mech | Role | Mocap | Leg style | Extra joint | Segments | Arms | Height | Mass | Speed | Armor | AI profile |
| --- | --- | --- | --- | --- | ---: | --- | ---: | ---: | ---: | ---: | --- |
| Skitter (`skitter`) | Digitigrade sprinter | `eyesjapan` | reverse-bent | no | 2 | 0 | 2.9 m | 4.2 t | 13.5 m/s | 14 | assassin |
| Springhare (`springhare`) | Spring-leg jumper | `lafan1` | extra-joint | yes | 3 | 0 | 3 m | 4.6 t | 13 m/s | 15 | skirmisher |
| Scissorstep (`scissorstep`) | Scissor-kick runner | `style100` | reverse-bent+extra-joint | yes | 3 | 0 | 3.1 m | 5 t | 12.4 m/s | 16 | brawler |
| Pistonjack (`pistonjack`) | Piston-leg sprinter | `amass` | extra-joint | yes | 3 | 0 | 3.2 m | 5.4 t | 12 m/s | 17 | skirmisher |
| Needlefoot (`needlefoot`) | Needle-foot racer | `movi` | reverse-bent | no | 2 | 0 | 2.8 m | 3.8 t | 14 m/s | 12 | assassin |
| Blinkstep (`blinkstep`) | Double-joint hopper | `mixamo` | reverse-bent+extra-joint | yes | 3 | 0 | 3 m | 4.4 t | 13.2 m/s | 14 | trickster |

Runner limb notes:

- **Skitter**: Digitigrade reverse-bent legs; no arms, attacks are taloned foot kicks.
- **Springhare**: Three-segment spring legs with an extra joint; no arms, attacks are spring-loaded leg kicks.
- **Scissorstep**: Reverse-bent legs with an extra joint; the legs end in scissor blades that snap open and closed.
- **Pistonjack**: Three-segment piston legs with an extra knee joint; the piston legs carry rams and clamp feet.
- **Needlefoot**: Thin reverse-bent legs with needle feet; the legs end in long stiletto points for stabbing.
- **Blinkstep**: Reverse-bent legs with a second knee joint; the legs split at the knee to feint and strike from two angles.

## How the AI loop mirrors Emerald AI 2025

| Emerald AI 2025 idea | Field in this pack |
| --- | --- |
| Behavior Type (Passive / Aggressive / Cautious / Coward) | `ai.behavior` |
| Confidence Level (Coward / Brave / Foolhardy) | `ai.confidence` |
| Cautious Seconds | `ai.cautionSeconds` |
| Detection radius and line of sight | `ai.detection`, `ai.lineOfSight` |
| Wander Type / radius | `ai.wanderType`, `ai.wanderRadius` |
| Animation Profile (idle, attack, hit, death lists) | `attack.clip` per loop + `ai.events` |
| Attack pick type and cooldown module | `ai.pickType` (Weighted / Ordered / Random), `ai.attackCooldown`, `attack.cooldown`, `attack.weight` |
| Ability Objects (11 categories) | `attack.ability` (`key`, `name`, `category`) |
| Attack Animation Events (`CreateAbility`) | `attack.event` (`frame`, `time`, `target`, `string`) |
| Collider events | `attack.hitbox` (`enableFrame`, `disableFrame`) |
| Combat Actions (block, dodge, strafe, switch target, random movement) | `ai.combatActions` (chance, cooldown, duration/radius) |
| Flee / health threshold | `ai.fleeAtHp` |
| Custom conditions / phases | `attack.condition`, `attack.trigger`, `ai.phases` |
| Root Motion vs Nav Mesh | `attack.rootMotion` (`in-place` or `root`) |

### Shared state loop (`AI_STATE_LOOP`)

- **Idle**: Play idle list while no enemy is in the detection radius.
- **Detect**: Enemy enters detection radius with line of sight: switch to combat idle and face it.
- **Cautious**: If cautionSeconds > 0: face enemy, play warning loop, wait cautionSeconds.
- **Chase**: No attack loop fits the current band: move toward the enemy until a band is in range.
- **CombatLoop** (loop): Face target → Pick attack loop → Play attack loop → Fire CreateAbility event at hit frame → Resolve ability → Start cooldown → React
- **React**: undefined
- **Flee**: If hp <= fleeAtHp: run away, then re-enter Chase after the cooldown.
- **Death**: hp <= 0: stop the loop, play death list, clear cooldowns.
- **Reset**: Respawn: full hp, clear cooldowns, return to Idle.

### AI loop profiles (`AI_LOOP_PROFILES`)

| Profile | Behavior / confidence | Caution s | Detect m | Pick | Global CD s | Flee at HP | Mechs |
| --- | --- | ---: | ---: | --- | ---: | ---: | ---: |
| brawler | Aggressive / Foolhardy | 0 | 24 | Weighted | 0.35 | never | 4 |
| duelist | Aggressive / Brave | 0.5 | 26 | Ordered | 0.45 | never | 7 |
| skirmisher | Cautious / Brave | 0.75 | 30 | Weighted | 0.4 | 0.22 | 7 |
| gunner | Aggressive / Brave | 0.3 | 34 | Weighted | 0.5 | 0.15 | 5 |
| artillery | Passive / Brave | 1 | 40 | Ordered | 1 | never | 2 |
| grappler | Aggressive / Foolhardy | 0 | 24 | Weighted | 0.55 | never | 1 |
| assassin | Cautious / Brave | 0.4 | 32 | Weighted | 0.35 | 0.18 | 4 |
| sentinel | Cautious / Brave | 1.25 | 28 | Ordered | 0.7 | 0.1 | 7 |
| berserker | Aggressive / Foolhardy | 0 | 26 | Weighted | 0.5 | never | 4 |
| trickster | Cautious / Foolhardy | 0.6 | 30 | Random | 0.5 | 0.2 | 5 |

Combat Actions per profile:

- **brawler**: block: 15% / 5s, dur 1.2s · dodge: 30% / 3.5s lateral · strafe: 60% / 2s · switchTarget: off · randomCombatMovement: 50% / 2.5s r=2.5m
- **duelist**: block: 45% / 4s, dur 1s · dodge: 35% / 3s lateral · strafe: 70% / 1.8s · switchTarget: off · randomCombatMovement: 40% / 2.5s r=3m
- **skirmisher**: block: 10% / 5s, dur 1.2s · dodge: 45% / 3s lateral · strafe: 80% / 1.5s · switchTarget: 30% / 6s · randomCombatMovement: 60% / 2s r=5m
- **gunner**: block: 8% / 6s, dur 1.2s · dodge: 20% / 4s lateral · strafe: 80% / 1.5s · switchTarget: 35% / 5s · randomCombatMovement: 45% / 2.5s r=4m
- **artillery**: block: off · dodge: off · strafe: off · switchTarget: 25% / 8s · randomCombatMovement: off
- **grappler**: block: 10% / 6s, dur 1.2s · dodge: 25% / 4s lateral · strafe: 30% / 3s · switchTarget: off · randomCombatMovement: 40% / 3s r=2m
- **assassin**: block: 5% / 6s, dur 1.2s · dodge: 55% / 2.5s lateral · strafe: 90% / 1.2s · switchTarget: 50% / 4s · randomCombatMovement: 70% / 1.5s r=6m
- **sentinel**: block: 65% / 3s, dur 1.4s · dodge: 10% / 5s lateral · strafe: 20% / 3s · switchTarget: off · randomCombatMovement: 15% / 4s r=1.5m
- **berserker**: block: off · dodge: 8% / 5s lateral · strafe: 20% / 4s · switchTarget: off · randomCombatMovement: 35% / 2.5s r=3m
- **trickster**: block: 25% / 5s, dur 1.2s · dodge: 35% / 3.5s lateral · strafe: 50% / 2.2s · switchTarget: 40% / 5s · randomCombatMovement: 60% / 2s r=6m

### Attack loop anatomy

- `loop: true`, `fps: 30`: every attack is an authored loop clip at 30 fps.
- `timing: { windup, active, recover }` in frames; `duration` in seconds; `hitAt` = windup / 30.
- `event`: `CreateAbility` fires on `windup` at `target` (weapon transform), with the Ability Object category as string.
- `hitbox`: melee-type loops enable at `windup` and disable at `windup + active`. Ranged loops have `hitbox: null`.
- `ability`: Ability Object with `key`, `name` and `category` (Melee Damage, Bullet Projectile, Rocket Projectile, Beam, Flame, AOE, Grab, Shield, Buff, Summon, Heal).
- `band`: `close` (0–3.0/3.2 m), `mid` (3.0–10/12 m), `far` (8–40 m) — the AI picks loops from the band that matches the current range.
- `trigger`: counter loops fire on `onBlock`, `onDodge` or `onHit`; `condition`: finishers require `targetHpBelow35`.
- `combo`: follow-up loop key in the same Ordered/Weighted chain; `weight`: weighted pick bias.

### Attack kinds (`KIND_META`)

| Kind | Default ability category | Default root motion | Weight | Hitbox | Notes |
| --- | --- | --- | ---: | --- | --- |
| light | Melee Damage | in-place | 1.5 | yes | — |
| heavy | Melee Damage | in-place | 0.8 | yes | — |
| ranged | Bullet Projectile | in-place | 1.2 | no | — |
| burst | Bullet Projectile | in-place | 0.7 | no | — |
| aoe | AOE | in-place | 0.5 | yes | — |
| grab | Grab | root | 0.5 | yes | — |
| dash | Melee Damage | root | 0.7 | yes | — |
| counter | Melee Damage | in-place | 0.5 | yes | trigger onBlock |
| special | Buff | in-place | 0.4 | yes | — |
| finisher | AOE | in-place | 0.2 | yes | condition targetHpBelow35 |

## Mocap sources

| # | Source | Kind | Formats | Motion flavour | License note | Mechs |
| ---: | --- | --- | --- | --- | --- | --- |
| 1 | CMU Graphics Lab Motion Capture Database (`cmu`) | open | BVH, ASF/AMC | boxing, martial arts, sports, everyday actions | Free for all uses including commercial products; do not resell the data itself. | Knucklebox, Takedown |
| 2 | Ubisoft La Forge Animation Dataset (LAFAN1) (`lafan1`) | research | BVH | locomotion, aiming, obstacles, falls and get-ups, dance, fights | CC BY-NC-ND 4.0; non-commercial research terms — verify before shipping. | Aimline, Tumblejack, Springhare (runner) |
| 3 | 100STYLE (`style100`) | research | BVH | 100 styled walk, run, sidestep and idle loops | Check 100STYLE Zenodo license terms before use. | Peacock, Lurch, Scissorstep (runner) |
| 4 | SFU Motion Capture Database (`sfu`) | research | BVH, FBX | martial arts, sports, dance, everyday actions | Free for research only; no commercial products or resale. | Spin Kicker, Pitch |
| 5 | HDM05 Motion Database (Max Planck) (`hdm05`) | research | ASF/AMC, C3D | boxing, kicking, locomotion, gestures, sports | CC BY-SA 3.0; check share-alike terms. | Counterpunch, Thresher |
| 6 | ACCAD Motion Lab (Ohio State) (`accad`) | research | BVH, C3D, AMC/ASF | dance, athletic actions, everyday motion, performance | Research sample data; check Ohio State terms. | Sabre Dancer, Aerialist |
| 7 | TotalCapture (`totalcapture`) | research | multi-view video, IMU, Vicon | walking, acting, freestyle performance | Free for research only. | Crouchline, Copycat |
| 8 | AIST++ Dance Motion Dataset (`aistpp`) | research | NPZ / 3D pose | street dance styles: breaking, popping, locking, house, jazz | Check AIST++ license; research/non-commercial terms apply. | Breaker, Lockstep |
| 9 | AMASS (`amass`) | research | SMPL/NPZ | large unified mocap collection: locomotion, fights, dance, sports | Non-commercial scientific research and artistic use only. | Allrounder, Longstrider, Pistonjack (runner) |
| 10 | MoVi Dataset (`movi`) | research | markerless 3D pose | varied full-body motion: dance, martial arts, walking, acting | Research dataset; check MoVi terms. | Freestyle, Polecat, Needlefoot (runner) |
| 11 | Bandai Namco Research Motion Dataset (`bandai`) | research | motion data + labels | fighting, dance and daily actions in styled takes (active, tired, happy) | Research dataset; check repository license. | Moodshift, Lethargy |
| 12 | KIT Motion-Language Dataset (`kitml`) | research | BVH + language labels | daily actions, gestures and locomotion with text instructions | Research dataset; check KIT terms. | Instructor, Pacesetter |
| 13 | Eyes JAPAN Motion Capture Database (`eyesjapan`) | research | BVH | daily actions, sports, dance and martial arts | Research dataset; check Eyes JAPAN terms. | Spearhead, Scramble, Skitter (runner) |
| 14 | DanceDB (`dancedb`) | research | BVH | dance and performance motion capture | Research dataset; check DanceDB terms. | Ribbonstorm, Pirouette |
| 15 | DFAUST Mocap Dataset (`dfaust`) | research | BVH / FBX (via DFAUST/AMASS) | jumping, falling, walking, dancing and dynamic actions | Research dataset; check MPI terms. | Updraft, Quakestep |
| 16 | Adobe Mixamo (`mixamo`) | commercial-library | FBX | attack, idle, locomotion, magic and dance clips | Free to use with an Adobe account; royalty-free terms apply, no resale of clips. | Mixmaster, Hardpoint, Blinkstep (runner) |
| 17 | Rokoko Motion Library (`rokoko`) | commercial-library | FBX | thousands of studio mocap clips: combat, locomotion, performance | Commercial marketplace licenses per asset; check each asset license. | Oathblade, Quickdraw |
| 18 | ActorCore (Reallusion) (`actorcore`) | commercial-library | FBX, BVH | combat, locomotion, dance, daily motions, SLE loop packs | Commercial royalty-free license per motion pack; check product license. | Twinloop, Breacher |
| 19 | Truebones Motion (`truebones`) | commercial-library | FBX, BVH | martial arts, creature and quadruped motion, zombie and monster clips | Commercial licenses per pack; check pack terms. | Lopehound, Iron Monk |
| 20 | Human3.6M (`h36m`) | research | C3D / 3D pose | everyday human actions: posing, greeting, walking, sitting, waiting | Research-only license. | Greeter, Anchorite |

## The 46 mechs

### Source: CMU Graphics Lab Motion Capture Database (`cmu`)

#### 01 · Knucklebox — Boxing brawler (`knucklebox`)

- Frame: biped, 3.4 m tall, 6 t, 9 m/s, armor 24. Weapons: piston fists, reinforced forearms.
- Design: Light ring fighter with oversized hydraulic fists and a low boxer stance.
- Mocap use: CMU boxing, punching and footwork takes retargeted to piston fists.
- AI profile: `brawler` — Aggressive / Foolhardy, caution 0s, detect 24 m, Dynamic, pick Weighted, global cooldown 0.35s, flee at HP never.
- Combat actions: block: 15% / 5s, dur 1.2s · dodge: 30% / 3.5s lateral · strafe: 60% / 2s · switchTarget: off · randomCombatMovement: 50% / 2.5s r=2.5m.
- Band ranges: close 0–3 m, mid 3–7.5 m, far 7.5–18 m.
- Phases: HP ≤ 40% → attackCooldown x0.8; pickType -> Ordered.
- Loop bands: close [piston-jab, cross-counter, rivet-hook, rising-uppercut, body-blow, guard-breaker, clinch-knee, weave-riposte, piston-barrage]; mid [shoulder-rush]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `piston-jab` | Piston Jab | light | close | 7/4/9 | 0.23 | 2.3 | 40 | 7 | 0.3 | Melee Damage | handR | weight 1.5 |
| 2 | `cross-counter` | Cross Counter | light | close | 8/4/10 | 0.27 | 2.4 | 45 | 9 | 0.4 | Melee Damage | handL | combo → piston-jab; weight 1.5 |
| 3 | `rivet-hook` | Rivet Hook | light | close | 10/5/12 | 0.33 | 2.2 | 65 | 11 | 0.6 | Melee Damage | handL | combo → cross-counter; weight 1.5 |
| 4 | `rising-uppercut` | Rising Uppercut | heavy | close | 14/6/16 | 0.47 | 2.2 | 30 | 18 | 1.1 | Melee Damage | handR | combo → rivet-hook; weight 0.8 |
| 5 | `body-blow` | Body Blow | light | close | 9/4/11 | 0.3 | 2.3 | 50 | 8 | 0.5 | Melee Damage | handR | weight 1.5 |
| 6 | `guard-breaker` | Guard Breaker | heavy | close | 18/6/20 | 0.6 | 2.8 | 60 | 22 | 1.5 | Melee Damage | handL | weight 0.8 |
| 7 | `shoulder-rush` | Shoulder Rush | dash | mid | 10/10/14 | 0.33 | 5.5 | 30 | 12 | 2.4 | Melee Damage | shoulder | root motion; weight 0.7 |
| 8 | `clinch-knee` | Clinch Knee | grab | close | 12/8/18 | 0.4 | 2.5 | 35 | 13 | 3 | Grab | handR | root motion; weight 0.5 |
| 9 | `weave-riposte` | Weave Riposte | counter | close | 5/4/16 | 0.17 | 2.3 | 70 | 14 | 2.6 | Melee Damage | handL | trigger onDodge; weight 0.5 |
| 10 | `piston-barrage` | Twelve-Piston Barrage | finisher | close | 24/14/24 | 0.8 | 2.6 | 50 | 40 | 12 | AOE | handR | targetHpBelow35; weight 0.2 |

#### 02 · Takedown — Wrestler grappler (`takedown`)

- Frame: biped, 4.4 m tall, 14 t, 6.5 m/s, armor 40. Weapons: grapple hooks, pile-driver arms.
- Design: Heavy ring wrestler with wide shoulders built to grab, lift and slam.
- Mocap use: CMU wrestling, lifting and throwing takes retargeted to grapple arms.
- AI profile: `grappler` — Aggressive / Foolhardy, caution 0s, detect 24 m, Dynamic, pick Weighted, global cooldown 0.55s, flee at HP never.
- Combat actions: block: 10% / 6s, dur 1.2s · dodge: 25% / 4s lateral · strafe: 30% / 3s · switchTarget: off · randomCombatMovement: 40% / 3s r=2m.
- Band ranges: close 0–3 m, mid 3–8 m, far 8–18 m.
- Phases: HP ≤ 50% → grab cooldowns x0.6; dash weights x2.
- Loop bands: close [collar-tie, hip-toss, slam-press, elbow-drop, boot-stomp, pile-driver, last-grip]; mid [double-leg-ram, chain-drag, turnbuckle-throw]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `double-leg-ram` | Double-Leg Ram | dash | mid | 12/10/16 | 0.4 | 5.2 | 30 | 14 | 2.8 | Melee Damage | shoulder | root motion; weight 0.7 |
| 2 | `collar-tie` | Collar Tie | grab | close | 10/8/18 | 0.33 | 2.6 | 35 | 9 | 2.4 | Grab | handL | root motion; weight 0.5 |
| 3 | `hip-toss` | Hip Toss | grab | close | 12/10/22 | 0.4 | 2.8 | 40 | 16 | 3.4 | Grab | handR | root motion; weight 0.5 |
| 4 | `slam-press` | Slam Press | heavy | close | 18/6/20 | 0.6 | 2.6 | 50 | 22 | 1.6 | Melee Damage | handR | weight 0.8 |
| 5 | `elbow-drop` | Elbow Drop | heavy | close | 16/6/18 | 0.53 | 2.4 | 45 | 18 | 1.4 | Melee Damage | handL | weight 0.8 |
| 6 | `boot-stomp` | Boot Stomp | heavy | close | 14/5/14 | 0.47 | 2.6 | 35 | 15 | 1 | Melee Damage | footR | weight 0.8 |
| 7 | `chain-drag` | Chain Drag | special | mid | 16/12/20 | 0.53 | 7.5 | 25 | 12 | 5.5 | Grab | handL | weight 0.4 |
| 8 | `turnbuckle-throw` | Turnbuckle Throw | grab | mid | 14/10/20 | 0.47 | 3.6 | 40 | 20 | 4.5 | Grab | handR | root motion; weight 0.5 |
| 9 | `pile-driver` | Pile-Driver | finisher | close | 28/12/26 | 0.93 | 2.9 | 35 | 46 | 14 | AOE | handR | targetHpBelow35; weight 0.2 |
| 10 | `last-grip` | Last Grip | counter | close | 6/5/18 | 0.2 | 2.5 | 60 | 14 | 3 | Melee Damage | handL | trigger onHit; weight 0.5 |

### Source: Ubisoft La Forge Animation Dataset (LAFAN1) (`lafan1`)

#### 03 · Aimline — Rifle skirmisher (`aimline`)

- Frame: biped, 3.6 m tall, 7 t, 9.8 m/s, armor 22. Weapons: marksman carbine, underslung blade.
- Design: Lean shooter with a stabilized carbine and a long sight line.
- Mocap use: LAFAN1 aiming, walking and obstacle takes retargeted to a marksman frame.
- AI profile: `gunner` — Aggressive / Brave, caution 0.3s, detect 34 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP 15%.
- Combat actions: block: 8% / 6s, dur 1.2s · dodge: 20% / 4s lateral · strafe: 80% / 1.5s · switchTarget: 35% / 5s · randomCombatMovement: 45% / 2.5s r=4m.
- Band ranges: close 0–3 m, mid 3–10 m, far 10–38 m.
- Phases: HP ≤ 35% → attackCooldown x0.8; far band weight x1.5.
- Loop bands: close [stock-bash, counter-shot]; mid [knee-shot, bayonet-thrust, aimed-burst, slide-shot]; far [snap-shot, double-tap, overcharge-shot, rail-finisher].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `snap-shot` | Snap Shot | ranged | far | 9/3/10 | 0.3 | 28 | 6 | 11 | 0.6 | Bullet Projectile | muzzleR | weight 1.2 |
| 2 | `double-tap` | Double Tap | burst | far | 11/10/13 | 0.37 | 24 | 8 | 6 | 0.9 | Bullet Projectile | muzzleR | weight 0.7 |
| 3 | `knee-shot` | Knee Shot | ranged | mid | 8/3/9 | 0.27 | 8 | 8 | 8 | 0.5 | Bullet Projectile | muzzleR | weight 1.2 |
| 4 | `stock-bash` | Stock Bash | light | close | 7/4/10 | 0.23 | 2.2 | 45 | 7 | 0.4 | Melee Damage | stock | weight 1.5 |
| 5 | `bayonet-thrust` | Bayonet Thrust | heavy | mid | 13/5/16 | 0.43 | 3.6 | 25 | 15 | 1.2 | Melee Damage | blade | weight 0.8 |
| 6 | `aimed-burst` | Aimed Burst | burst | mid | 10/12/12 | 0.33 | 9 | 10 | 5 | 1.1 | Bullet Projectile | muzzleR | weight 0.7 |
| 7 | `overcharge-shot` | Overcharge Shot | special | far | 16/5/18 | 0.53 | 32 | 8 | 24 | 6.5 | Beam | muzzleR | weight 0.4 |
| 8 | `slide-shot` | Slide Shot | dash | mid | 10/8/14 | 0.33 | 4.6 | 15 | 10 | 2.4 | Bullet Projectile | muzzleR | root motion; weight 0.7 |
| 9 | `counter-shot` | Counter Shot | counter | close | 5/3/14 | 0.17 | 2.8 | 40 | 14 | 2.8 | Bullet Projectile | muzzleR | trigger onBlock; weight 0.5 |
| 10 | `rail-finisher` | Rail Finisher | finisher | far | 26/8/26 | 0.87 | 34 | 5 | 42 | 13 | Beam | muzzleR | targetHpBelow35; weight 0.2 |

#### 04 · Tumblejack — Agile duelist (`tumblejack`)

- Frame: biped, 3.2 m tall, 5.5 t, 11 m/s, armor 18. Weapons: twin batons, jump jets.
- Design: Acrobatic duelist that rolls under swings and strikes with two batons.
- Mocap use: LAFAN1 falls, rolls, vaults and get-up takes retargeted to twin batons.
- AI profile: `duelist` — Aggressive / Brave, caution 0.5s, detect 26 m, Dynamic, pick Ordered, global cooldown 0.45s, flee at HP never.
- Combat actions: block: 45% / 4s, dur 1s · dodge: 35% / 3s lateral · strafe: 70% / 1.8s · switchTarget: off · randomCombatMovement: 40% / 2.5s r=3m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–20 m.
- Phases: HP ≤ 50% → finisher enabled; attackCooldown x0.9.
- Loop bands: close [left-baton, right-baton, spinning-cross, air-parry, rising-flip, double-baton-flurry]; mid [vault-kick, jump-jet-slam, sliding-sweep, fall-line-finisher]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `left-baton` | Left Baton | light | close | 6/4/9 | 0.2 | 2.4 | 45 | 7 | 0.3 | Melee Damage | batonL | weight 1.5 |
| 2 | `right-baton` | Right Baton | light | close | 6/4/9 | 0.2 | 2.4 | 45 | 7 | 0.3 | Melee Damage | batonR | combo → left-baton; weight 1.5 |
| 3 | `spinning-cross` | Spinning Cross | light | close | 9/5/10 | 0.3 | 2.6 | 80 | 10 | 0.6 | Melee Damage | batonL | weight 1.5 |
| 4 | `vault-kick` | Vault Kick | heavy | mid | 12/6/14 | 0.4 | 3.4 | 40 | 15 | 0.9 | Melee Damage | footR | root motion; weight 0.8 |
| 5 | `jump-jet-slam` | Jump Jet Slam | dash | mid | 10/10/16 | 0.33 | 5.4 | 35 | 13 | 2.3 | Melee Damage | footL | root motion; weight 0.7 |
| 6 | `sliding-sweep` | Sliding Sweep | light | mid | 8/5/12 | 0.27 | 3.3 | 70 | 8 | 0.6 | Melee Damage | batonR | weight 1.5 |
| 7 | `air-parry` | Air Parry | counter | close | 4/4/14 | 0.13 | 2.4 | 80 | 13 | 2.2 | Melee Damage | batonL | trigger onBlock; weight 0.5 |
| 8 | `rising-flip` | Rising Flip | special | close | 12/8/16 | 0.4 | 3 | 90 | 16 | 4.8 | Melee Damage | footR | weight 0.4 |
| 9 | `double-baton-flurry` | Double Baton Flurry | heavy | close | 16/8/18 | 0.53 | 2.6 | 50 | 21 | 1.5 | Melee Damage | batonL | combo → right-baton; weight 0.8 |
| 10 | `fall-line-finisher` | Fall Line Finisher | finisher | mid | 22/10/24 | 0.73 | 4.5 | 40 | 38 | 11.5 | AOE | batonR | targetHpBelow35; weight 0.2 |

#### 05 · Springhare — Spring-leg jumper (`springhare`) · LIGHT RUNNER

- Frame: biped, 3 m tall, 4.6 t, 13 m/s, armor 15. Weapons: spring legs, coil feet.
- Limbs: 2 legs, extra-joint (3 segments, extra joint: yes), no arms. Three-segment spring legs with an extra joint; no arms, attacks are spring-loaded leg kicks.
- Design: Spring-loaded jumper with a third joint in each leg and legs that fold like a hare.
- Mocap use: LAFAN1 jump, obstacle and quick-step takes retargeted to a spring-leg runner with leg kicks.
- AI profile: `skirmisher` — Cautious / Brave, caution 0.75s, detect 30 m, Dynamic, pick Weighted, global cooldown 0.4s, flee at HP 22%.
- Combat actions: block: 10% / 5s, dur 1.2s · dodge: 45% / 3s lateral · strafe: 80% / 1.5s · switchTarget: 30% / 6s · randomCombatMovement: 60% / 2s r=5m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [triple-joint-hook, rabbit-punch, spring-brace, sweep-leap, coil-burst]; mid [spring-jab, coil-kick, bound-dash, double-hop-kick, final-bound]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `spring-jab` | Spring Jab | light | mid | 6/3/8 | 0.2 | 3 | 35 | 6 | 0.3 | Melee Damage | legL | weight 1.5 |
| 2 | `coil-kick` | Coil Kick | light | mid | 7/4/9 | 0.23 | 3.2 | 45 | 7 | 0.3 | Melee Damage | footR | weight 1.5 |
| 3 | `triple-joint-hook` | Triple-Joint Hook | heavy | close | 11/5/13 | 0.37 | 2.5 | 60 | 13 | 0.9 | Melee Damage | legR | weight 0.8 |
| 4 | `rabbit-punch` | Rabbit Punch | heavy | close | 10/5/12 | 0.33 | 2.3 | 40 | 12 | 0.8 | Melee Damage | legL | weight 0.8 |
| 5 | `bound-dash` | Bound Dash | dash | mid | 8/8/12 | 0.27 | 5.8 | 25 | 10 | 2 | Melee Damage | legR | root motion; weight 0.7 |
| 6 | `double-hop-kick` | Double Hop Kick | heavy | mid | 11/6/13 | 0.37 | 3.4 | 50 | 12 | 1 | Melee Damage | footL | root motion; weight 0.8 |
| 7 | `spring-brace` | Spring Brace | counter | close | 4/3/12 | 0.13 | 2.2 | 70 | 10 | 1.9 | Melee Damage | legL | trigger onDodge; weight 0.5 |
| 8 | `sweep-leap` | Sweep Leap | light | close | 8/5/10 | 0.27 | 2.7 | 100 | 8 | 0.4 | Melee Damage | footR | weight 1.5 |
| 9 | `coil-burst` | Coil Burst | aoe | close | 12/8/16 | 0.4 | 2.9 | 360 | 13 | 3 | AOE | footL | weight 0.5 |
| 10 | `final-bound` | Final Bound | finisher | mid | 18/10/20 | 0.6 | 3.8 | 45 | 30 | 9.2 | AOE | legR | targetHpBelow35; weight 0.2 |

### Source: 100STYLE (`style100`)

#### 06 · Peacock — Showman duelist (`peacock`)

- Frame: biped, 3.8 m tall, 8 t, 9.4 m/s, armor 26. Weapons: parade sabre, trick buckler.
- Design: Flamboyant arena showman with a mirror sabre and a buckler built for flourishes.
- Mocap use: 100STYLE strut, swagger and sidestep styles retargeted to a sabre and buckler.
- AI profile: `trickster` — Cautious / Foolhardy, caution 0.6s, detect 30 m, Dynamic, pick Random, global cooldown 0.5s, flee at HP 20%.
- Combat actions: block: 25% / 5s, dur 1.2s · dodge: 35% / 3.5s lateral · strafe: 50% / 2.2s · switchTarget: 40% / 5s · randomCombatMovement: 60% / 2s r=6m.
- Band ranges: close 0–3.1 m, mid 3.1–9 m, far 9–28 m.
- Phases: HP ≤ 50% → special cooldown resets; randomCombatMovement radius x2.
- Loop bands: close [flourish-cut, cape-parry, pirouette-slash, trick-guard, misdirect, mirror-feint, final-bow]; mid [strut-thrust, hat-tip-shot, stage-rush]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `flourish-cut` | Flourish Cut | light | close | 8/4/10 | 0.27 | 2.5 | 55 | 8 | 0.4 | Melee Damage | sabre | weight 1.5 |
| 2 | `strut-thrust` | Strut Thrust | light | mid | 10/5/11 | 0.33 | 3.3 | 25 | 10 | 0.6 | Melee Damage | sabre | weight 1.5 |
| 3 | `cape-parry` | Cape Parry | counter | close | 5/4/15 | 0.17 | 2.4 | 75 | 13 | 2.4 | Melee Damage | buckler | trigger onBlock; weight 0.5 |
| 4 | `pirouette-slash` | Pirouette Slash | heavy | close | 15/7/17 | 0.5 | 2.8 | 120 | 18 | 1.3 | Melee Damage | sabre | weight 0.8 |
| 5 | `hat-tip-shot` | Hat Tip Shot | ranged | mid | 9/3/12 | 0.3 | 10 | 10 | 9 | 0.7 | Bullet Projectile | wristL | weight 1.2 |
| 6 | `stage-rush` | Stage Rush | dash | mid | 10/9/14 | 0.33 | 4.8 | 35 | 12 | 2.4 | Melee Damage | shoulder | root motion; weight 0.7 |
| 7 | `trick-guard` | Trick Guard | special | close | 12/10/14 | 0.4 | 2.4 | 360 | 9 | 5.5 | Shield | buckler | weight 0.4 |
| 8 | `misdirect` | Misdirect | counter | close | 4/4/16 | 0.13 | 2.6 | 60 | 15 | 3.2 | Melee Damage | sabre | trigger onDodge; weight 0.5 |
| 9 | `mirror-feint` | Mirror Feint | light | close | 7/5/9 | 0.23 | 2.5 | 70 | 11 | 0.5 | Melee Damage | sabre | combo → flourish-cut; weight 1.5 |
| 10 | `final-bow` | Final Bow | finisher | close | 24/10/26 | 0.8 | 3 | 80 | 37 | 12 | AOE | sabre | targetHpBelow35; weight 0.2 |

#### 07 · Lurch — Limping juggernaut (`lurch`)

- Frame: biped, 4.6 m tall, 18 t, 5.2 m/s, armor 46. Weapons: drag-hammer, brace shield.
- Design: Slow heavy frame that drags a huge hammer and leans on a scrap brace shield.
- Mocap use: 100STYLE injured, zombie and heavy walk loops retargeted to a drag-hammer frame.
- AI profile: `berserker` — Aggressive / Foolhardy, caution 0s, detect 26 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP never.
- Combat actions: block: off · dodge: 8% / 5s lateral · strafe: 20% / 4s · switchTarget: off · randomCombatMovement: 35% / 2.5s r=3m.
- Band ranges: close 0–3.2 m, mid 3.2–8 m, far 8–20 m.
- Phases: HP ≤ 50% → pickType -> Ordered; attackCooldown x0.75; damage x1.15.
- Loop bands: close [drag-swing, shin-kick, hammer-sweep, shield-shove, overhead-crash, ground-drag, brace-and-break, last-limp]; mid [limp-charge, spit-furnace]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `drag-swing` | Drag Swing | light | close | 10/5/12 | 0.33 | 2.7 | 60 | 11 | 0.7 | Melee Damage | hammer | weight 1.5 |
| 2 | `shin-kick` | Shin Kick | heavy | close | 14/5/18 | 0.47 | 2.6 | 35 | 16 | 1.2 | Melee Damage | footR | weight 0.8 |
| 3 | `hammer-sweep` | Hammer Sweep | heavy | close | 20/8/22 | 0.67 | 3.2 | 140 | 24 | 1.9 | Melee Damage | hammer | weight 0.8 |
| 4 | `limp-charge` | Limp Charge | dash | mid | 14/12/18 | 0.47 | 5.8 | 30 | 16 | 3 | Melee Damage | shoulder | root motion; weight 0.7 |
| 5 | `shield-shove` | Shield Shove | heavy | close | 12/5/14 | 0.4 | 2.6 | 50 | 14 | 1.1 | Melee Damage | shield | weight 0.8 |
| 6 | `overhead-crash` | Overhead Crash | heavy | close | 22/7/24 | 0.73 | 3 | 45 | 27 | 2.1 | Melee Damage | hammer | weight 0.8 |
| 7 | `ground-drag` | Ground Drag | aoe | close | 18/10/22 | 0.6 | 3.4 | 360 | 19 | 3.8 | AOE | hammer | weight 0.5 |
| 8 | `spit-furnace` | Spit Furnace | ranged | mid | 12/6/14 | 0.4 | 8 | 30 | 12 | 1.8 | Flame | chest | weight 1.2 |
| 9 | `brace-and-break` | Brace and Break | counter | close | 6/6/18 | 0.2 | 2.7 | 70 | 18 | 3.4 | Melee Damage | shield | trigger onHit; weight 0.5 |
| 10 | `last-limp` | Last Limp | finisher | close | 28/12/28 | 0.93 | 3.2 | 80 | 44 | 15 | AOE | hammer | targetHpBelow35; weight 0.2 |

#### 08 · Scissorstep — Scissor-kick runner (`scissorstep`) · LIGHT RUNNER

- Frame: biped, 3.1 m tall, 5 t, 12.4 m/s, armor 16. Weapons: scissor legs, heel blades.
- Limbs: 2 legs, reverse-bent+extra-joint (3 segments, extra joint: yes), no arms. Reverse-bent legs with an extra joint; the legs end in scissor blades that snap open and closed.
- Design: Stylish double-jointed kicker that runs in long strides and fights with scissor legs.
- Mocap use: 100STYLE long-stride and skidding run styles retargeted to a double-jointed runner with leg kicks.
- AI profile: `brawler` — Aggressive / Foolhardy, caution 0s, detect 24 m, Dynamic, pick Weighted, global cooldown 0.35s, flee at HP never.
- Combat actions: block: 15% / 5s, dur 1.2s · dodge: 30% / 3.5s lateral · strafe: 60% / 2s · switchTarget: off · randomCombatMovement: 50% / 2.5s r=2.5m.
- Band ranges: close 0–3 m, mid 3–7.5 m, far 7.5–18 m.
- Phases: HP ≤ 40% → attackCooldown x0.8; pickType -> Ordered.
- Loop bands: close [scissor-snip, cross-snip, heel-blade, scissor-slam, strut-parry, double-heel-whirl, final-straddle]; mid [strut-kick, run-through, skid-sweep]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `scissor-snip` | Scissor Snip | light | close | 5/4/8 | 0.17 | 2.1 | 45 | 5 | 0.3 | Melee Damage | legL | weight 1.5 |
| 2 | `cross-snip` | Cross Snip | light | close | 6/4/8 | 0.2 | 2.2 | 50 | 6 | 0.3 | Melee Damage | legR | combo → scissor-snip; weight 1.5 |
| 3 | `strut-kick` | Strut Kick | light | mid | 7/4/9 | 0.23 | 3.1 | 50 | 7 | 0.4 | Melee Damage | footR | weight 1.5 |
| 4 | `heel-blade` | Heel Blade | heavy | close | 10/5/12 | 0.33 | 2.4 | 45 | 12 | 0.8 | Melee Damage | footL | weight 0.8 |
| 5 | `scissor-slam` | Scissor Slam | heavy | close | 12/6/14 | 0.4 | 2.6 | 70 | 14 | 1.1 | Melee Damage | legL | weight 0.8 |
| 6 | `run-through` | Run-Through | dash | mid | 8/8/12 | 0.27 | 5.6 | 25 | 10 | 2 | Melee Damage | legR | root motion; weight 0.7 |
| 7 | `skid-sweep` | Skid Sweep | light | mid | 8/5/10 | 0.27 | 3.3 | 90 | 8 | 0.4 | Melee Damage | footR | weight 1.5 |
| 8 | `strut-parry` | Strut Parry | counter | close | 4/4/12 | 0.13 | 2.2 | 80 | 9 | 1.9 | Melee Damage | legR | trigger onDodge; weight 0.5 |
| 9 | `double-heel-whirl` | Double Heel Whirl | aoe | close | 12/8/15 | 0.4 | 2.9 | 360 | 13 | 3.1 | AOE | footL | weight 0.5 |
| 10 | `final-straddle` | Final Straddle | finisher | close | 19/10/20 | 0.63 | 2.5 | 60 | 29 | 9.4 | AOE | legL | targetHpBelow35; weight 0.2 |

### Source: SFU Motion Capture Database (`sfu`)

#### 09 · Spin Kicker — Kickboxer (`spin-kicker`)

- Frame: biped, 3.7 m tall, 7.5 t, 10 m/s, armor 24. Weapons: heel pistons, knee spikes.
- Design: Tall kickboxer with long piston legs and a narrow tournament stance.
- Mocap use: SFU martial arts kicks and spinning forms retargeted to heel pistons and knee spikes.
- AI profile: `duelist` — Aggressive / Brave, caution 0.5s, detect 26 m, Dynamic, pick Ordered, global cooldown 0.45s, flee at HP never.
- Combat actions: block: 45% / 4s, dur 1s · dodge: 35% / 3s lateral · strafe: 70% / 1.8s · switchTarget: off · randomCombatMovement: 40% / 2.5s r=3m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–20 m.
- Phases: HP ≤ 50% → finisher enabled; attackCooldown x0.9.
- Loop bands: close [low-shin-kick, knee-spike, axe-kick, tornado-kick, step-in-elbow, trip-sweep, kick-storm]; mid [snap-roundhouse, spin-kick, push-kick]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `snap-roundhouse` | Snap Roundhouse | light | mid | 8/5/10 | 0.27 | 3.4 | 70 | 9 | 0.5 | Melee Damage | footR | weight 1.5 |
| 2 | `low-shin-kick` | Low Shin Kick | light | close | 7/4/9 | 0.23 | 2.4 | 40 | 7 | 0.4 | Melee Damage | footL | weight 1.5 |
| 3 | `knee-spike` | Knee Spike | heavy | close | 13/5/15 | 0.43 | 2.4 | 25 | 16 | 1.1 | Melee Damage | kneeR | weight 0.8 |
| 4 | `axe-kick` | Axe Kick | heavy | close | 16/6/18 | 0.53 | 2.7 | 40 | 21 | 1.5 | Melee Damage | footR | weight 0.8 |
| 5 | `spin-kick` | Spin Kick | heavy | mid | 15/7/19 | 0.5 | 3.5 | 120 | 20 | 1.6 | Melee Damage | footL | weight 0.8 |
| 6 | `tornado-kick` | Tornado Kick | special | close | 14/8/18 | 0.47 | 3.2 | 180 | 19 | 5 | Melee Damage | footR | weight 0.4 |
| 7 | `step-in-elbow` | Step-In Elbow | light | close | 8/4/10 | 0.27 | 2.2 | 45 | 8 | 0.4 | Melee Damage | elbowL | combo → low-shin-kick; weight 1.5 |
| 8 | `push-kick` | Push Kick | heavy | mid | 11/5/13 | 0.37 | 3.5 | 30 | 12 | 0.9 | Melee Damage | footL | weight 0.8 |
| 9 | `trip-sweep` | Trip Sweep | counter | close | 5/5/14 | 0.17 | 2.6 | 80 | 14 | 2.6 | Melee Damage | footR | trigger onBlock; weight 0.5 |
| 10 | `kick-storm` | Kick Storm | finisher | close | 24/14/24 | 0.8 | 3.1 | 90 | 38 | 11.5 | AOE | footR | targetHpBelow35; weight 0.2 |

#### 10 · Pitch — Harpoon gunner (`pitch`)

- Frame: biped, 3.5 m tall, 6.5 t, 8.6 m/s, armor 20. Weapons: harpoon launcher, tether winch.
- Design: Harpoon thrower with a rack of barbed spears on its back and a powered tether.
- Mocap use: SFU throwing, baseball and tugging takes retargeted to a harpoon rack and winch line.
- AI profile: `gunner` — Aggressive / Brave, caution 0.3s, detect 34 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP 15%.
- Combat actions: block: 8% / 6s, dur 1.2s · dodge: 20% / 4s lateral · strafe: 80% / 1.5s · switchTarget: 35% / 5s · randomCombatMovement: 45% / 2.5s r=4m.
- Band ranges: close 0–3 m, mid 3–10 m, far 10–38 m.
- Phases: HP ≤ 35% → attackCooldown x0.8; far band weight x1.5.
- Loop bands: close [anchor-bash, ground-anchor, counter-snag]; mid [tether-snag, pull-in, bola-toss, rope-whip]; far [harpoon-shot, twin-harpoon, skewer-volley].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `harpoon-shot` | Harpoon Shot | ranged | far | 10/4/12 | 0.33 | 26 | 8 | 12 | 0.6 | Bullet Projectile | launcher | weight 1.2 |
| 2 | `twin-harpoon` | Twin Harpoon | burst | far | 12/10/14 | 0.4 | 22 | 10 | 7 | 1 | Bullet Projectile | launcher | weight 0.7 |
| 3 | `tether-snag` | Tether Snag | special | mid | 11/8/16 | 0.37 | 8.5 | 20 | 9 | 4.6 | Grab | launcher | weight 0.4 |
| 4 | `pull-in` | Pull In | dash | mid | 10/10/14 | 0.33 | 6 | 25 | 11 | 2.8 | Melee Damage | winch | root motion; weight 0.7 |
| 5 | `anchor-bash` | Anchor Bash | heavy | close | 14/5/16 | 0.47 | 2.5 | 50 | 15 | 1.2 | Melee Damage | winch | weight 0.8 |
| 6 | `bola-toss` | Bola Toss | ranged | mid | 9/5/12 | 0.3 | 9 | 25 | 9 | 0.7 | Bullet Projectile | handL | weight 1.2 |
| 7 | `rope-whip` | Rope Whip | light | mid | 8/5/10 | 0.27 | 3.8 | 40 | 8 | 0.5 | Melee Damage | winch | weight 1.5 |
| 8 | `ground-anchor` | Ground Anchor | aoe | close | 16/8/20 | 0.53 | 3 | 360 | 18 | 3.9 | AOE | winch | weight 0.5 |
| 9 | `counter-snag` | Counter Snag | counter | close | 5/4/15 | 0.17 | 2.6 | 60 | 13 | 2.9 | Melee Damage | winch | trigger onBlock; weight 0.5 |
| 10 | `skewer-volley` | Skewer Volley | finisher | far | 26/10/26 | 0.87 | 30 | 8 | 41 | 13 | Rocket Projectile | launcher | targetHpBelow35; weight 0.2 |

### Source: HDM05 Motion Database (Max Planck) (`hdm05`)

#### 11 · Counterpunch — Counter-boxer (`counterpunch`)

- Frame: biped, 3.6 m tall, 8 t, 8.8 m/s, armor 30. Weapons: buckler gauntlets.
- Design: Compact defensive boxer that blocks with buckler-plated forearms and answers at once.
- Mocap use: HDM05 boxing, guard and footwork loops retargeted to buckler gauntlets.
- AI profile: `sentinel` — Cautious / Brave, caution 1.25s, detect 28 m, Stationary, pick Ordered, global cooldown 0.7s, flee at HP 10%.
- Combat actions: block: 65% / 3s, dur 1.4s · dodge: 10% / 5s lateral · strafe: 20% / 3s · switchTarget: off · randomCombatMovement: 15% / 4s r=1.5m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–26 m.
- Phases: HP ≤ 30% → counter weight x2; attackCooldown x0.8.
- Loop bands: close [guard-jab, buckler-bash, counter-cross, rib-hook, short-uppercut, shield-shoulder, pivot-elbow, body-rip, parry-riposte, final-bell]; mid []; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `guard-jab` | Guard Jab | light | close | 7/4/9 | 0.23 | 2.3 | 40 | 7 | 0.3 | Melee Damage | handR | weight 1.5 |
| 2 | `buckler-bash` | Buckler Bash | light | close | 8/4/10 | 0.27 | 2.4 | 50 | 8 | 0.4 | Melee Damage | bucklerL | weight 1.5 |
| 3 | `counter-cross` | Counter Cross | counter | close | 5/4/14 | 0.17 | 2.4 | 70 | 15 | 2.2 | Melee Damage | handR | trigger onBlock; weight 0.5 |
| 4 | `rib-hook` | Rib Hook | light | close | 9/5/11 | 0.3 | 2.2 | 55 | 10 | 0.5 | Melee Damage | handL | combo → guard-jab; weight 1.5 |
| 5 | `short-uppercut` | Short Uppercut | heavy | close | 13/5/15 | 0.43 | 2.2 | 30 | 17 | 1 | Melee Damage | handR | weight 0.8 |
| 6 | `shield-shoulder` | Shield Shoulder | heavy | close | 12/6/16 | 0.4 | 2.5 | 45 | 13 | 1.2 | Melee Damage | shoulder | weight 0.8 |
| 7 | `pivot-elbow` | Pivot Elbow | counter | close | 6/4/14 | 0.2 | 2.3 | 60 | 14 | 2.4 | Melee Damage | elbowL | trigger onDodge; weight 0.5 |
| 8 | `body-rip` | Body Rip | heavy | close | 15/6/17 | 0.5 | 2.4 | 45 | 19 | 1.3 | Melee Damage | handL | weight 0.8 |
| 9 | `parry-riposte` | Parry Riposte | special | close | 8/8/16 | 0.27 | 2.5 | 90 | 21 | 5.2 | Shield | bucklerL | weight 0.4 |
| 10 | `final-bell` | Final Bell | finisher | close | 24/10/24 | 0.8 | 2.7 | 60 | 36 | 11 | AOE | handR | targetHpBelow35; weight 0.2 |

#### 12 · Thresher — Kick-sweep duelist (`thresher`)

- Frame: biped, 3.9 m tall, 9 t, 9 m/s, armor 26. Weapons: scythe shins, chain hook.
- Design: Long-legged duelist with crescent blades on both shins and a hook on a chain.
- Mocap use: HDM05 kicking, scything and turning takes retargeted to scythe shins and a chain hook.
- AI profile: `duelist` — Aggressive / Brave, caution 0.5s, detect 26 m, Dynamic, pick Ordered, global cooldown 0.45s, flee at HP never.
- Combat actions: block: 45% / 4s, dur 1s · dodge: 35% / 3s lateral · strafe: 70% / 1.8s · switchTarget: off · randomCombatMovement: 40% / 2.5s r=3m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–20 m.
- Phases: HP ≤ 50% → finisher enabled; attackCooldown x0.9.
- Loop bands: close [low-sweep, heel-drop, scythe-wheel, backfist, chain-guard, full-moon]; mid [hook-kick, chain-yank, rising-crescent, hook-and-spin]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `low-sweep` | Low Sweep | light | close | 8/5/10 | 0.27 | 2.8 | 80 | 8 | 0.5 | Melee Damage | shinR | weight 1.5 |
| 2 | `hook-kick` | Hook Kick | light | mid | 9/5/11 | 0.3 | 3.3 | 65 | 9 | 0.5 | Melee Damage | shinL | weight 1.5 |
| 3 | `chain-yank` | Chain Yank | special | mid | 11/8/16 | 0.37 | 8 | 20 | 8 | 4.2 | Grab | hook | weight 0.4 |
| 4 | `heel-drop` | Heel Drop | heavy | close | 14/5/16 | 0.47 | 2.5 | 30 | 17 | 1.1 | Melee Damage | shinR | weight 0.8 |
| 5 | `scythe-wheel` | Scythe Wheel | heavy | close | 17/8/20 | 0.57 | 3 | 160 | 21 | 1.7 | Melee Damage | shinL | weight 0.8 |
| 6 | `rising-crescent` | Rising Crescent | heavy | mid | 14/7/16 | 0.47 | 3.5 | 120 | 18 | 1.4 | Melee Damage | shinR | weight 0.8 |
| 7 | `backfist` | Backfist | light | close | 7/4/9 | 0.23 | 2.2 | 45 | 7 | 0.4 | Melee Damage | handL | weight 1.5 |
| 8 | `hook-and-spin` | Hook and Spin | dash | mid | 12/10/16 | 0.4 | 5 | 40 | 14 | 2.6 | Melee Damage | hook | root motion; weight 0.7 |
| 9 | `chain-guard` | Chain Guard | counter | close | 5/5/15 | 0.17 | 2.6 | 80 | 14 | 2.7 | Melee Damage | hook | trigger onBlock; weight 0.5 |
| 10 | `full-moon` | Full Moon | finisher | close | 24/12/24 | 0.8 | 3.2 | 180 | 39 | 11.8 | AOE | shinL | targetHpBelow35; weight 0.2 |

### Source: ACCAD Motion Lab (Ohio State) (`accad`)

#### 13 · Sabre Dancer — Sword dancer (`sabre-dancer`)

- Frame: biped, 3.1 m tall, 5.8 t, 10.5 m/s, armor 20. Weapons: ribbon sabre, tempo shield.
- Design: Slender performance duelist with a long trailing ribbon blade that paints wide arcs.
- Mocap use: ACCAD dance and performance takes retargeted to a ribbon sabre and tempo shield.
- AI profile: `duelist` — Aggressive / Brave, caution 0.5s, detect 26 m, Dynamic, pick Ordered, global cooldown 0.45s, flee at HP never.
- Combat actions: block: 45% / 4s, dur 1s · dodge: 35% / 3s lateral · strafe: 70% / 1.8s · switchTarget: off · randomCombatMovement: 40% / 2.5s r=3m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–20 m.
- Phases: HP ≤ 50% → finisher enabled; attackCooldown x0.9.
- Loop bands: close [tempo-slash, spin-arc, sash-guard, crescendo, low-ribbon, stage-parry, curtain-call]; mid [ribbon-cut, turn-step-thrust, leap-cut]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `tempo-slash` | Tempo Slash | light | close | 7/4/9 | 0.23 | 2.5 | 50 | 7 | 0.3 | Melee Damage | sabre | weight 1.5 |
| 2 | `ribbon-cut` | Ribbon Cut | light | mid | 9/5/11 | 0.3 | 3.4 | 70 | 9 | 0.5 | Melee Damage | sabre | combo → tempo-slash; weight 1.5 |
| 3 | `turn-step-thrust` | Turn Step Thrust | light | mid | 9/4/11 | 0.3 | 3.3 | 25 | 9 | 0.5 | Melee Damage | sabre | weight 1.5 |
| 4 | `spin-arc` | Spin Arc | heavy | close | 15/7/17 | 0.5 | 2.9 | 140 | 18 | 1.3 | Melee Damage | sabre | weight 0.8 |
| 5 | `sash-guard` | Sash Guard | counter | close | 5/4/15 | 0.17 | 2.4 | 80 | 13 | 2.3 | Melee Damage | shield | trigger onBlock; weight 0.5 |
| 6 | `leap-cut` | Leap Cut | dash | mid | 11/9/15 | 0.37 | 5 | 45 | 14 | 2.5 | Melee Damage | sabre | root motion; weight 0.7 |
| 7 | `crescendo` | Crescendo | special | close | 13/10/16 | 0.43 | 2.9 | 360 | 16 | 5 | AOE | sabre | weight 0.4 |
| 8 | `low-ribbon` | Low Ribbon | light | close | 7/4/10 | 0.23 | 2.6 | 60 | 8 | 0.4 | Melee Damage | sabre | weight 1.5 |
| 9 | `stage-parry` | Stage Parry | counter | close | 4/4/14 | 0.13 | 2.3 | 60 | 15 | 2.8 | Melee Damage | shield | trigger onDodge; weight 0.5 |
| 10 | `curtain-call` | Curtain Call | finisher | close | 24/12/26 | 0.8 | 3.1 | 120 | 37 | 12 | AOE | sabre | targetHpBelow35; weight 0.2 |

#### 14 · Aerialist — Acrobat skirmisher (`aerialist`)

- Frame: biped, 3.3 m tall, 6 t, 11 m/s, armor 18. Weapons: vault staff, ring blades.
- Design: Light acrobat that vaults on a long staff and throws spinning ring blades.
- Mocap use: ACCAD vaulting, tumbling and aerial dance takes retargeted to a vault staff and ring blades.
- AI profile: `skirmisher` — Cautious / Brave, caution 0.75s, detect 30 m, Dynamic, pick Weighted, global cooldown 0.4s, flee at HP 22%.
- Combat actions: block: 10% / 5s, dur 1.2s · dodge: 45% / 3s lateral · strafe: 80% / 1.5s · switchTarget: 30% / 6s · randomCombatMovement: 60% / 2s r=5m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [vault-sweep, pole-vault-kick, ring-guard, cirque-hurricane]; mid [staff-jab, ring-toss, aerial-spin, tuck-dash, double-ring, free-fall-finish]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `staff-jab` | Staff Jab | light | mid | 7/4/9 | 0.23 | 3.3 | 20 | 7 | 0.4 | Melee Damage | staff | weight 1.5 |
| 2 | `vault-sweep` | Vault Sweep | light | close | 9/5/11 | 0.3 | 2.8 | 90 | 8 | 0.5 | Melee Damage | staff | weight 1.5 |
| 3 | `ring-toss` | Ring Toss | ranged | mid | 9/4/11 | 0.3 | 11 | 20 | 9 | 0.6 | Bullet Projectile | ringR | weight 1.2 |
| 4 | `aerial-spin` | Aerial Spin | heavy | mid | 12/8/16 | 0.4 | 3.6 | 180 | 15 | 2 | Melee Damage | staff | root motion; weight 0.8 |
| 5 | `tuck-dash` | Tuck Dash | dash | mid | 9/9/13 | 0.3 | 5.6 | 30 | 11 | 2.2 | Melee Damage | body | root motion; weight 0.7 |
| 6 | `double-ring` | Double Ring | burst | mid | 11/10/13 | 0.37 | 9 | 30 | 5 | 0.9 | Bullet Projectile | ringL | weight 0.7 |
| 7 | `pole-vault-kick` | Pole Vault Kick | heavy | close | 13/6/14 | 0.43 | 2.9 | 40 | 14 | 1.2 | Melee Damage | footR | weight 0.8 |
| 8 | `ring-guard` | Ring Guard | counter | close | 5/4/14 | 0.17 | 2.5 | 80 | 12 | 2.5 | Melee Damage | ringL | trigger onDodge; weight 0.5 |
| 9 | `cirque-hurricane` | Cirque Hurricane | aoe | close | 16/10/20 | 0.53 | 3.2 | 360 | 17 | 4.4 | AOE | staff | weight 0.5 |
| 10 | `free-fall-finish` | Free-Fall Finish | finisher | mid | 22/10/24 | 0.73 | 4.2 | 50 | 35 | 11 | AOE | ringR | targetHpBelow35; weight 0.2 |

### Source: TotalCapture (`totalcapture`)

#### 15 · Crouchline — Low-profile sniper (`crouchline`)

- Frame: biped, 3.5 m tall, 7.2 t, 7.4 m/s, armor 22. Weapons: rail sniper, cloak.
- Design: Hunched marksman that stays low, braces a rail rifle and lines up long shots.
- Mocap use: TotalCapture crouch-walk, acting and freestyle takes retargeted to a rail sniper frame.
- AI profile: `gunner` — Aggressive / Brave, caution 0.2s, detect 38 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP 15%.
- Combat actions: block: 8% / 6s, dur 1.2s · dodge: 20% / 4s lateral · strafe: 80% / 1.5s · switchTarget: 35% / 5s · randomCombatMovement: 45% / 2.5s r=4m.
- Band ranges: close 0–3 m, mid 3–10 m, far 10–38 m.
- Phases: HP ≤ 35% → attackCooldown x0.8; far band weight x1.5.
- Loop bands: close [butt-strike, silent-takedown, muzzle-parry]; mid [cloak-step, trip-wire, low-sweep-shot]; far [prone-shot, kneel-shot, quick-scope, headhunter].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `prone-shot` | Prone Shot | ranged | far | 12/4/14 | 0.4 | 36 | 5 | 16 | 0.8 | Beam | muzzle | weight 1.2 |
| 2 | `kneel-shot` | Kneel Shot | ranged | far | 10/3/12 | 0.33 | 30 | 5 | 13 | 0.7 | Bullet Projectile | muzzle | weight 1.2 |
| 3 | `cloak-step` | Cloak Step | dash | mid | 9/8/12 | 0.3 | 4.8 | 15 | 8 | 2.6 | Melee Damage | footR | root motion; weight 0.7 |
| 4 | `butt-strike` | Butt Strike | light | close | 7/4/10 | 0.23 | 2.3 | 45 | 7 | 0.4 | Melee Damage | stock | weight 1.5 |
| 5 | `trip-wire` | Trip Wire | special | mid | 14/10/16 | 0.47 | 7.5 | 30 | 12 | 4.8 | AOE | handL | weight 0.4 |
| 6 | `quick-scope` | Quick Scope | burst | far | 12/8/14 | 0.4 | 26 | 5 | 8 | 1.2 | Bullet Projectile | muzzle | weight 0.7 |
| 7 | `low-sweep-shot` | Low Sweep Shot | ranged | mid | 9/4/11 | 0.3 | 8 | 15 | 9 | 0.6 | Bullet Projectile | muzzle | weight 1.2 |
| 8 | `silent-takedown` | Silent Takedown | grab | close | 12/8/18 | 0.4 | 2.5 | 35 | 15 | 3.2 | Grab | handR | root motion; weight 0.5 |
| 9 | `muzzle-parry` | Muzzle Parry | counter | close | 5/4/14 | 0.17 | 2.4 | 70 | 13 | 2.7 | Melee Damage | stock | trigger onHit; weight 0.5 |
| 10 | `headhunter` | Headhunter | finisher | far | 28/6/28 | 0.93 | 38 | 4 | 44 | 14 | Beam | muzzle | targetHpBelow35; weight 0.2 |

#### 16 · Copycat — Mimic counter-fighter (`copycat`)

- Frame: biped, 3.8 m tall, 8 t, 8.6 m/s, armor 28. Weapons: mirrored blade, stance module.
- Design: Duelist that reads an opponent, copies the swing and answers with the same cut.
- Mocap use: TotalCapture acting and freestyle mirroring retargeted to a mirrored blade and offhand.
- AI profile: `sentinel` — Cautious / Brave, caution 1.25s, detect 28 m, Stationary, pick Ordered, global cooldown 0.7s, flee at HP 10%.
- Combat actions: block: 65% / 3s, dur 1.4s · dodge: 10% / 5s lateral · strafe: 20% / 3s · switchTarget: off · randomCombatMovement: 15% / 4s r=1.5m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–26 m.
- Phases: HP ≤ 30% → counter weight x2; attackCooldown x0.8.
- Loop bands: close [echo-cut, borrowed-parry, stance-break, mirror-feint, second-stance, reverse-riposte, double-mirror, perfect-echo]; mid [mimic-slash, copy-rush]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `echo-cut` | Echo Cut | light | close | 7/4/9 | 0.23 | 2.5 | 50 | 7 | 0.4 | Melee Damage | blade | weight 1.5 |
| 2 | `mimic-slash` | Mimic Slash | light | mid | 9/5/11 | 0.3 | 3.3 | 60 | 9 | 0.5 | Melee Damage | blade | weight 1.5 |
| 3 | `borrowed-parry` | Borrowed Parry | counter | close | 5/4/14 | 0.17 | 2.4 | 80 | 14 | 2.2 | Melee Damage | offhand | trigger onBlock; weight 0.5 |
| 4 | `stance-break` | Stance Break | heavy | close | 15/6/17 | 0.5 | 2.8 | 55 | 18 | 1.3 | Melee Damage | blade | weight 0.8 |
| 5 | `mirror-feint` | Mirror Feint | light | close | 7/4/10 | 0.23 | 2.4 | 45 | 8 | 0.4 | Melee Damage | offhand | weight 1.5 |
| 6 | `second-stance` | Second Stance | special | close | 12/10/16 | 0.4 | 2.6 | 360 | 12 | 5.4 | Shield | core | weight 0.4 |
| 7 | `copy-rush` | Copy Rush | dash | mid | 11/9/14 | 0.37 | 4.9 | 30 | 12 | 2.5 | Melee Damage | shoulder | root motion; weight 0.7 |
| 8 | `reverse-riposte` | Reverse Riposte | counter | close | 5/4/15 | 0.17 | 2.5 | 70 | 16 | 2.8 | Melee Damage | blade | trigger onDodge; weight 0.5 |
| 9 | `double-mirror` | Double Mirror | heavy | close | 17/7/19 | 0.57 | 2.9 | 110 | 20 | 1.6 | Melee Damage | blade | weight 0.8 |
| 10 | `perfect-echo` | Perfect Echo | finisher | close | 24/12/24 | 0.8 | 3 | 90 | 37 | 12 | AOE | blade | targetHpBelow35; weight 0.2 |

### Source: AIST++ Dance Motion Dataset (`aistpp`)

#### 17 · Breaker — Breakdance spinner (`breaker`)

- Frame: biped, 3 m tall, 5.2 t, 11.5 m/s, armor 16. Weapons: spinning leg blades, floor saw.
- Design: Low round frame built for floor work: it spins on hands, head and back with blades out.
- Mocap use: AIST++ breaking, windmill and freeze clips retargeted to spinning leg blades and a floor saw.
- AI profile: `trickster` — Cautious / Foolhardy, caution 0.6s, detect 30 m, Dynamic, pick Random, global cooldown 0.5s, flee at HP 20%.
- Combat actions: block: 25% / 5s, dur 1.2s · dodge: 35% / 3.5s lateral · strafe: 50% / 2.2s · switchTarget: 40% / 5s · randomCombatMovement: 60% / 2s r=6m.
- Band ranges: close 0–3.1 m, mid 3.1–9 m, far 9–28 m.
- Phases: HP ≤ 50% → special cooldown resets; randomCombatMovement radius x2.
- Loop bands: close [toprock-jab, six-step-sweep, windmill-wheel, headspin-grind, baby-freeze-bash, swipe-counter, backspin-burst, cypher-finale]; mid [floor-slide, freeze-kick]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `toprock-jab` | Toprock Jab | light | close | 6/4/9 | 0.2 | 2.2 | 45 | 6 | 0.3 | Melee Damage | handL | weight 1.5 |
| 2 | `six-step-sweep` | Six-Step Sweep | light | close | 9/6/12 | 0.3 | 2.9 | 140 | 9 | 0.6 | Melee Damage | legR | weight 1.5 |
| 3 | `windmill-wheel` | Windmill Wheel | heavy | close | 14/10/18 | 0.47 | 3 | 180 | 16 | 1.9 | Melee Damage | legL | weight 0.8 |
| 4 | `headspin-grind` | Headspin Grind | special | close | 12/10/18 | 0.4 | 3.1 | 360 | 19 | 4.9 | AOE | body | weight 0.4 |
| 5 | `floor-slide` | Floor Slide | dash | mid | 9/8/12 | 0.3 | 5.2 | 35 | 11 | 2.2 | Melee Damage | body | root motion; weight 0.7 |
| 6 | `freeze-kick` | Freeze Kick | heavy | mid | 12/6/15 | 0.4 | 3.4 | 70 | 14 | 1.2 | Melee Damage | footR | weight 0.8 |
| 7 | `baby-freeze-bash` | Baby Freeze Bash | light | close | 8/5/10 | 0.27 | 2.4 | 50 | 8 | 0.4 | Melee Damage | handR | combo → toprock-jab; weight 1.5 |
| 8 | `swipe-counter` | Swipe Counter | counter | close | 4/4/14 | 0.13 | 2.6 | 90 | 13 | 2.3 | Melee Damage | legL | trigger onDodge; weight 0.5 |
| 9 | `backspin-burst` | Backspin Burst | heavy | close | 13/8/16 | 0.43 | 2.8 | 180 | 17 | 1.6 | Melee Damage | legR | weight 0.8 |
| 10 | `cypher-finale` | Cypher Finale | finisher | close | 22/14/24 | 0.73 | 3.2 | 360 | 36 | 11.5 | AOE | body | targetHpBelow35; weight 0.2 |

#### 18 · Lockstep — Popping gunner (`lockstep`)

- Frame: biped, 3.3 m tall, 6.2 t, 9.2 m/s, armor 20. Weapons: beat blasters, sub chest cannon.
- Design: Rhythmic gunner that fires on the beat with twin wrist blasters and a chest bass cannon.
- Mocap use: AIST++ popping, locking and house clips retargeted to wrist beat blasters.
- AI profile: `gunner` — Aggressive / Brave, caution 0.3s, detect 34 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP 15%.
- Combat actions: block: 8% / 6s, dur 1.2s · dodge: 20% / 4s lateral · strafe: 80% / 1.5s · switchTarget: 35% / 5s · randomCombatMovement: 45% / 2.5s r=4m.
- Band ranges: close 0–3 m, mid 3–10 m, far 10–38 m.
- Phases: HP ≤ 35% → attackCooldown x0.8; far band weight x1.5.
- Loop bands: close [robot-guard, tutting-blades]; mid [lock-burst, wave-sweep, puppet-string, moonwalk-step, bass-drop]; far [pop-shot, stutter-fire, encore-cannon].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `pop-shot` | Pop Shot | ranged | far | 8/3/10 | 0.27 | 24 | 8 | 10 | 0.5 | Bullet Projectile | blasterR | weight 1.2 |
| 2 | `lock-burst` | Lock Burst | burst | mid | 10/10/13 | 0.33 | 10 | 12 | 5 | 0.9 | Bullet Projectile | blasterL | weight 0.7 |
| 3 | `robot-guard` | Robot Guard | counter | close | 5/4/14 | 0.17 | 2.4 | 70 | 12 | 2.4 | Melee Damage | forearmL | trigger onBlock; weight 0.5 |
| 4 | `wave-sweep` | Wave Sweep | ranged | mid | 9/4/12 | 0.3 | 9 | 60 | 8 | 0.6 | Bullet Projectile | blasterR | weight 1.2 |
| 5 | `puppet-string` | Puppet String | special | mid | 13/10/16 | 0.43 | 8 | 25 | 11 | 4.7 | Grab | handL | weight 0.4 |
| 6 | `moonwalk-step` | Moonwalk Step | dash | mid | 9/8/12 | 0.3 | 4.8 | 25 | 9 | 2.3 | Melee Damage | footL | root motion; weight 0.7 |
| 7 | `bass-drop` | Bass Drop | aoe | mid | 18/8/22 | 0.6 | 5.5 | 360 | 20 | 5 | AOE | chest | weight 0.5 |
| 8 | `tutting-blades` | Tutting Blades | light | close | 7/5/9 | 0.23 | 2.3 | 60 | 8 | 0.4 | Melee Damage | blasterL | weight 1.5 |
| 9 | `stutter-fire` | Stutter Fire | burst | far | 12/12/14 | 0.4 | 20 | 12 | 5 | 1.4 | Rocket Projectile | blasterR | weight 0.7 |
| 10 | `encore-cannon` | Encore Cannon | finisher | far | 24/8/24 | 0.8 | 30 | 8 | 39 | 12.5 | Beam | chest | targetHpBelow35; weight 0.2 |

### Source: AMASS (`amass`)

#### 19 · Allrounder — Hybrid vanguard (`allrounder`)

- Frame: biped, 4 m tall, 9.5 t, 9 m/s, armor 32. Weapons: carbine, arm blade.
- Design: Balanced front-line frame that switches between rifle fire and blade work.
- Mocap use: AMASS fight, aim and run clips retargeted to a carbine and arm blade.
- AI profile: `skirmisher` — Cautious / Brave, caution 0.75s, detect 30 m, Dynamic, pick Weighted, global cooldown 0.4s, flee at HP 22%.
- Combat actions: block: 10% / 5s, dur 1.2s · dodge: 45% / 3s lateral · strafe: 80% / 1.5s · switchTarget: 30% / 6s · randomCombatMovement: 60% / 2s r=5m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [arm-blade-cut, rifle-bash, deflect-guard]; mid [carbine-tap, burst-group, slide-tackle, blade-lunge, final-volley]; far [long-shot, explosive-round].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `carbine-tap` | Carbine Tap | ranged | mid | 8/3/10 | 0.27 | 11 | 8 | 9 | 0.5 | Bullet Projectile | muzzle | weight 1.2 |
| 2 | `burst-group` | Burst Group | burst | mid | 10/10/12 | 0.33 | 10 | 12 | 5 | 0.9 | Bullet Projectile | muzzle | weight 0.7 |
| 3 | `long-shot` | Long Shot | ranged | far | 10/4/12 | 0.33 | 26 | 5 | 11 | 0.7 | Bullet Projectile | muzzle | weight 1.2 |
| 4 | `arm-blade-cut` | Arm Blade Cut | light | close | 7/4/9 | 0.23 | 2.5 | 50 | 8 | 0.4 | Melee Damage | blade | weight 1.5 |
| 5 | `rifle-bash` | Rifle Bash | light | close | 8/4/10 | 0.27 | 2.4 | 45 | 7 | 0.4 | Melee Damage | stock | weight 1.5 |
| 6 | `slide-tackle` | Slide Tackle | dash | mid | 10/9/14 | 0.33 | 5 | 30 | 12 | 2.4 | Melee Damage | legR | root motion; weight 0.7 |
| 7 | `blade-lunge` | Blade Lunge | heavy | mid | 13/6/15 | 0.43 | 3.5 | 30 | 15 | 1.2 | Melee Damage | blade | weight 0.8 |
| 8 | `explosive-round` | Explosive Round | aoe | far | 14/6/18 | 0.47 | 18 | 60 | 19 | 4.6 | Rocket Projectile | muzzle | weight 0.5 |
| 9 | `deflect-guard` | Deflect Guard | counter | close | 5/4/14 | 0.17 | 2.4 | 75 | 13 | 2.4 | Melee Damage | blade | trigger onBlock; weight 0.5 |
| 10 | `final-volley` | Final Volley | finisher | mid | 22/12/22 | 0.73 | 9 | 20 | 37 | 11.5 | Rocket Projectile | muzzle | targetHpBelow35; weight 0.2 |

#### 20 · Longstrider — Patrol fighter (`longstrider`)

- Frame: biped, 4.3 m tall, 13 t, 8 m/s, armor 38. Weapons: strider pike, road shield.
- Design: Long-legged patrol frame that plants a road shield and fences with a tall pike.
- Mocap use: AMASS long walk, march and guard clips retargeted to road pikes and a road shield.
- AI profile: `sentinel` — Cautious / Brave, caution 1.25s, detect 28 m, Stationary, pick Ordered, global cooldown 0.7s, flee at HP 10%.
- Combat actions: block: 65% / 3s, dur 1.4s · dodge: 10% / 5s lateral · strafe: 20% / 3s · switchTarget: off · randomCombatMovement: 15% / 4s r=1.5m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–26 m.
- Phases: HP ≤ 30% → counter weight x2; attackCooldown x0.8.
- Loop bands: close [shield-step, pike-butt, brace-wall, halt-order]; mid [pike-jab, road-sweep, trample, long-thrust, roads-end]; far [signal-flare].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `pike-jab` | Pike Jab | light | mid | 8/4/10 | 0.27 | 3.6 | 20 | 8 | 0.4 | Melee Damage | pike | weight 1.5 |
| 2 | `shield-step` | Shield Step | heavy | close | 12/5/14 | 0.4 | 2.7 | 50 | 13 | 1.1 | Melee Damage | shield | weight 0.8 |
| 3 | `road-sweep` | Road Sweep | heavy | mid | 18/8/20 | 0.6 | 3.8 | 130 | 20 | 1.7 | Melee Damage | pike | weight 0.8 |
| 4 | `trample` | Trample | dash | mid | 14/12/18 | 0.47 | 6 | 35 | 16 | 3 | Melee Damage | footR | root motion; weight 0.7 |
| 5 | `pike-butt` | Pike Butt | light | close | 7/4/9 | 0.23 | 2.4 | 40 | 7 | 0.4 | Melee Damage | pike | weight 1.5 |
| 6 | `brace-wall` | Brace Wall | counter | close | 6/5/16 | 0.2 | 2.6 | 90 | 15 | 2.8 | Melee Damage | shield | trigger onBlock; weight 0.5 |
| 7 | `long-thrust` | Long Thrust | heavy | mid | 15/6/17 | 0.5 | 4 | 20 | 19 | 1.4 | Melee Damage | pike | weight 0.8 |
| 8 | `signal-flare` | Signal Flare | ranged | far | 12/4/14 | 0.4 | 24 | 20 | 10 | 3.2 | Rocket Projectile | shoulder | weight 1.2 |
| 9 | `halt-order` | Halt Order | special | close | 14/10/16 | 0.47 | 3 | 360 | 14 | 5.6 | Shield | shield | weight 0.4 |
| 10 | `roads-end` | Road's End | finisher | mid | 26/10/26 | 0.87 | 3.8 | 45 | 40 | 13 | AOE | pike | targetHpBelow35; weight 0.2 |

#### 21 · Pistonjack — Piston-leg sprinter (`pistonjack`) · LIGHT RUNNER

- Frame: biped, 3.2 m tall, 5.4 t, 12 m/s, armor 17. Weapons: piston legs, clamp feet.
- Limbs: 2 legs, extra-joint (3 segments, extra joint: yes), no arms. Three-segment piston legs with an extra knee joint; the piston legs carry rams and clamp feet.
- Design: Piston-legged sprinter with a third leg joint that snaps straight to punch and kick.
- Mocap use: AMASS sprint, jump and strike clips retargeted to an extra-joint piston runner with leg kicks.
- AI profile: `skirmisher` — Cautious / Brave, caution 0.75s, detect 30 m, Dynamic, pick Weighted, global cooldown 0.4s, flee at HP 22%.
- Combat actions: block: 10% / 5s, dur 1.2s · dodge: 45% / 3s lateral · strafe: 80% / 1.5s · switchTarget: 30% / 6s · randomCombatMovement: 60% / 2s r=5m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [piston-tap, snap-knee, piston-jack, third-joint-slam, clamp-guard, piston-volley, full-stroke]; mid [clamp-kick, overdrive-rush, air-piston]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `piston-tap` | Piston Tap | light | close | 5/3/8 | 0.17 | 2.2 | 40 | 6 | 0.3 | Melee Damage | legL | weight 1.5 |
| 2 | `snap-knee` | Snap Knee | light | close | 6/4/9 | 0.2 | 2.2 | 35 | 7 | 0.3 | Melee Damage | kneeR | weight 1.5 |
| 3 | `clamp-kick` | Clamp Kick | light | mid | 7/4/9 | 0.23 | 3.1 | 45 | 7 | 0.3 | Melee Damage | footR | weight 1.5 |
| 4 | `piston-jack` | Piston Jack | heavy | close | 10/5/12 | 0.33 | 2.4 | 45 | 13 | 0.9 | Melee Damage | legR | weight 0.8 |
| 5 | `third-joint-slam` | Third-Joint Slam | heavy | close | 12/6/14 | 0.4 | 2.6 | 65 | 14 | 1 | Melee Damage | legL | weight 0.8 |
| 6 | `overdrive-rush` | Overdrive Rush | dash | mid | 8/8/12 | 0.27 | 5.7 | 25 | 10 | 2 | Melee Damage | legR | root motion; weight 0.7 |
| 7 | `clamp-guard` | Clamp Guard | counter | close | 4/3/12 | 0.13 | 2.2 | 70 | 10 | 1.9 | Melee Damage | legL | trigger onDodge; weight 0.5 |
| 8 | `air-piston` | Air Piston | heavy | mid | 11/6/13 | 0.37 | 3.4 | 45 | 12 | 1.0 | Melee Damage | footL | root motion; weight 0.8 |
| 9 | `piston-volley` | Piston Volley | special | close | 11/8/14 | 0.37 | 2.7 | 360 | 11 | 2.8 | AOE | legR | weight 0.4 |
| 10 | `full-stroke` | Full Stroke | finisher | close | 18/10/20 | 0.6 | 2.6 | 60 | 30 | 9.3 | AOE | legL | targetHpBelow35; weight 0.2 |

### Source: MoVi Dataset (`movi`)

#### 22 · Freestyle — Freeform brawler (`freestyle`)

- Frame: biped, 3.9 m tall, 8.4 t, 9.6 m/s, armor 27. Weapons: gauntlet, grapple claw.
- Design: Improvisational brawler with one armored fist and one three-finger claw.
- Mocap use: MoVi martial arts, dance and everyday takes retargeted to a gauntlet and grapple claw.
- AI profile: `brawler` — Aggressive / Foolhardy, caution 0s, detect 24 m, Dynamic, pick Weighted, global cooldown 0.35s, flee at HP never.
- Combat actions: block: 15% / 5s, dur 1.2s · dodge: 30% / 3.5s lateral · strafe: 60% / 2s · switchTarget: off · randomCombatMovement: 50% / 2.5s r=2.5m.
- Band ranges: close 0–3 m, mid 3–7.5 m, far 7.5–18 m.
- Phases: HP ≤ 40% → attackCooldown x0.8; pickType -> Ordered.
- Loop bands: close [left-hook, right-hook, claw-rake, spinning-backfist, knee-lift, claw-bind, sway-counter, freeform-finale]; mid [step-kick, tackle]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `left-hook` | Left Hook | light | close | 7/4/9 | 0.23 | 2.3 | 50 | 7 | 0.3 | Melee Damage | handL | weight 1.5 |
| 2 | `right-hook` | Right Hook | light | close | 7/4/9 | 0.23 | 2.3 | 50 | 7 | 0.3 | Melee Damage | handR | combo → left-hook; weight 1.5 |
| 3 | `claw-rake` | Claw Rake | light | close | 9/5/11 | 0.3 | 2.5 | 65 | 10 | 0.5 | Melee Damage | clawR | weight 1.5 |
| 4 | `spinning-backfist` | Spinning Backfist | heavy | close | 13/6/15 | 0.43 | 2.6 | 120 | 16 | 1.1 | Melee Damage | handL | weight 0.8 |
| 5 | `knee-lift` | Knee Lift | heavy | close | 12/5/14 | 0.4 | 2.4 | 35 | 14 | 1 | Melee Damage | kneeR | weight 0.8 |
| 6 | `step-kick` | Step Kick | light | mid | 9/5/11 | 0.3 | 3.4 | 40 | 9 | 0.5 | Melee Damage | footR | weight 1.5 |
| 7 | `tackle` | Tackle | dash | mid | 11/10/15 | 0.37 | 5.4 | 30 | 13 | 2.6 | Melee Damage | shoulder | root motion; weight 0.7 |
| 8 | `claw-bind` | Claw Bind | grab | close | 11/8/18 | 0.37 | 2.6 | 35 | 12 | 3.1 | Grab | clawL | root motion; weight 0.5 |
| 9 | `sway-counter` | Sway Counter | counter | close | 5/4/14 | 0.17 | 2.4 | 75 | 14 | 2.5 | Melee Damage | handR | trigger onDodge; weight 0.5 |
| 10 | `freeform-finale` | Freeform Finale | finisher | close | 24/14/24 | 0.8 | 2.9 | 70 | 38 | 12 | AOE | clawR | targetHpBelow35; weight 0.2 |

#### 23 · Polecat — Vault lancer (`polecat`)

- Frame: biped, 3.6 m tall, 7 t, 10.2 m/s, armor 23. Weapons: vaulting lance, tether.
- Design: Nimble pole fighter that vaults on a long lance and pulls targets off balance with a tether.
- Mocap use: MoVi vaulting, tumbling and reaching clips retargeted to a vaulting lance and tether.
- AI profile: `skirmisher` — Cautious / Brave, caution 0.75s, detect 30 m, Dynamic, pick Weighted, global cooldown 0.4s, flee at HP 22%.
- Combat actions: block: 10% / 5s, dur 1.2s · dodge: 45% / 3s lateral · strafe: 80% / 1.5s · switchTarget: 30% / 6s · randomCombatMovement: 60% / 2s r=5m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [heel-snap, rolling-thrust, tether-guard, wild-swing]; mid [lance-jab, vault-over, tether-snap, pole-sweep, pole-vault-kick, polecat-plunge]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `lance-jab` | Lance Jab | light | mid | 8/4/10 | 0.27 | 3.5 | 20 | 8 | 0.4 | Melee Damage | lance | weight 1.5 |
| 2 | `vault-over` | Vault Over | dash | mid | 9/9/13 | 0.3 | 5.5 | 25 | 10 | 2.2 | Melee Damage | handL | root motion; weight 0.7 |
| 3 | `tether-snap` | Tether Snap | special | mid | 11/8/16 | 0.37 | 8 | 20 | 9 | 4.4 | Grab | tether | weight 0.4 |
| 4 | `pole-sweep` | Pole Sweep | heavy | mid | 15/8/18 | 0.5 | 3.7 | 120 | 18 | 1.5 | Melee Damage | lance | weight 0.8 |
| 5 | `heel-snap` | Heel Snap | light | close | 7/4/9 | 0.23 | 2.4 | 45 | 7 | 0.4 | Melee Damage | footL | weight 1.5 |
| 6 | `rolling-thrust` | Rolling Thrust | heavy | close | 13/6/14 | 0.43 | 2.8 | 25 | 15 | 1.1 | Melee Damage | lance | combo → lance-jab; weight 0.8 |
| 7 | `tether-guard` | Tether Guard | counter | close | 5/5/15 | 0.17 | 2.6 | 80 | 13 | 2.5 | Melee Damage | tether | trigger onDodge; weight 0.5 |
| 8 | `pole-vault-kick` | Pole Vault Kick | heavy | mid | 13/6/15 | 0.43 | 3.6 | 45 | 16 | 1.3 | Melee Damage | footR | weight 0.8 |
| 9 | `wild-swing` | Wild Swing | light | close | 8/5/11 | 0.27 | 2.7 | 90 | 9 | 0.5 | Melee Damage | lance | weight 1.5 |
| 10 | `polecat-plunge` | Polecat Plunge | finisher | mid | 23/10/24 | 0.77 | 4.4 | 40 | 36 | 11.5 | AOE | lance | targetHpBelow35; weight 0.2 |

#### 24 · Needlefoot — Needle-foot racer (`needlefoot`) · LIGHT RUNNER

- Frame: biped, 2.8 m tall, 3.8 t, 14 m/s, armor 12. Weapons: needle legs, stiletto feet.
- Limbs: 2 legs, reverse-bent (2 segments, extra joint: no), no arms. Thin reverse-bent legs with needle feet; the legs end in long stiletto points for stabbing.
- Design: Extremely light needle-foot runner that darts on thin reverse-bent legs and stabs with needle-leg kicks.
- Mocap use: MoVi agile dance and leap takes retargeted to a thin reverse-bent runner with leg kicks.
- AI profile: `assassin` — Cautious / Brave, caution 0.4s, detect 32 m, Dynamic, pick Weighted, global cooldown 0.35s, flee at HP 18%.
- Combat actions: block: 5% / 6s, dur 1.2s · dodge: 55% / 2.5s lateral · strafe: 90% / 1.2s · switchTarget: 50% / 4s · randomCombatMovement: 70% / 1.5s r=6m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [stiletto-kick, needle-riposte, double-prick, needle-sweep, lattice-cut, last-stitch]; mid [needle-prick, heel-needle, dart-dash, stiletto-drop]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `needle-prick` | Needle Prick | light | mid | 4/3/7 | 0.13 | 2.8 | 20 | 5 | 0.2 | Melee Damage | legR | weight 1.5 |
| 2 | `stiletto-kick` | Stiletto Kick | light | close | 5/3/8 | 0.17 | 2.2 | 35 | 6 | 0.3 | Melee Damage | footR | weight 1.5 |
| 3 | `heel-needle` | Heel Needle | light | mid | 6/4/8 | 0.2 | 3 | 30 | 7 | 0.3 | Melee Damage | footL | weight 1.5 |
| 4 | `needle-riposte` | Needle Riposte | counter | close | 4/3/11 | 0.13 | 2.1 | 65 | 9 | 1.7 | Melee Damage | legL | trigger onDodge; weight 0.5 |
| 5 | `double-prick` | Double Prick | light | close | 6/4/8 | 0.2 | 2.1 | 40 | 6 | 0.3 | Melee Damage | legL | combo → needle-prick; weight 1.5 |
| 6 | `dart-dash` | Dart Dash | dash | mid | 7/7/11 | 0.23 | 5.9 | 25 | 9 | 1.8 | Melee Damage | legR | root motion; weight 0.7 |
| 7 | `needle-sweep` | Needle Sweep | heavy | close | 10/5/12 | 0.33 | 2.4 | 90 | 11 | 0.8 | Melee Damage | legL | weight 0.8 |
| 8 | `stiletto-drop` | Stiletto Drop | heavy | mid | 10/6/12 | 0.33 | 3.2 | 40 | 11 | 0.9 | Melee Damage | footR | root motion; weight 0.8 |
| 9 | `lattice-cut` | Lattice Cut | aoe | close | 11/8/14 | 0.37 | 2.6 | 360 | 11 | 2.7 | AOE | legR | weight 0.5 |
| 10 | `last-stitch` | Last Stitch | finisher | close | 17/9/19 | 0.57 | 2.2 | 45 | 27 | 8.8 | AOE | legR | targetHpBelow35; weight 0.2 |

### Source: Bandai Namco Research Motion Dataset (`bandai`)

#### 25 · Moodshift — Style-shifting fighter (`moodshift`)

- Frame: biped, 3.8 m tall, 8.6 t, 9.4 m/s, armor 28. Weapons: three-mode arm cannon, forearm blade.
- Design: Unstable arena frame whose posture flips between energetic, slumped and angry modes.
- Mocap use: Bandai Namco fighting takes in active, tired and happy styles retargeted to a three-mode arm cannon.
- AI profile: `trickster` — Cautious / Foolhardy, caution 0.6s, detect 30 m, Dynamic, pick Random, global cooldown 0.5s, flee at HP 20%.
- Combat actions: block: 25% / 5s, dur 1.2s · dodge: 35% / 3.5s lateral · strafe: 50% / 2.2s · switchTarget: 40% / 5s · randomCombatMovement: 60% / 2s r=6m.
- Band ranges: close 0–3.1 m, mid 3.1–9 m, far 9–28 m.
- Phases: HP ≤ 50% → special cooldown resets; randomCombatMovement radius x2.
- Loop bands: close [happy-jab, tired-swing, calm-guard, style-switch, mood-swing]; mid [active-slash, joy-burst, angry-charge, final-feeling]; far [gloom-shot].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `happy-jab` | Happy Jab | light | close | 7/4/9 | 0.23 | 2.4 | 45 | 7 | 0.3 | Melee Damage | blade | weight 1.5 |
| 2 | `active-slash` | Active Slash | light | mid | 9/5/11 | 0.3 | 3.3 | 60 | 9 | 0.5 | Melee Damage | blade | weight 1.5 |
| 3 | `tired-swing` | Tired Swing | heavy | close | 15/7/17 | 0.5 | 2.7 | 70 | 17 | 1.3 | Melee Damage | armCannon | weight 0.8 |
| 4 | `joy-burst` | Joy Burst | burst | mid | 11/10/13 | 0.37 | 10 | 15 | 5 | 0.9 | Bullet Projectile | armCannon | weight 0.7 |
| 5 | `gloom-shot` | Gloom Shot | ranged | far | 12/5/14 | 0.4 | 24 | 8 | 14 | 3.8 | Beam | armCannon | weight 1.2 |
| 6 | `calm-guard` | Calm Guard | counter | close | 5/4/14 | 0.17 | 2.4 | 80 | 13 | 2.4 | Melee Damage | blade | trigger onBlock; weight 0.5 |
| 7 | `angry-charge` | Angry Charge | dash | mid | 11/10/15 | 0.37 | 5.1 | 30 | 14 | 2.6 | Melee Damage | shoulder | root motion; weight 0.7 |
| 8 | `style-switch` | Style Switch | special | close | 12/10/16 | 0.4 | 2.8 | 360 | 12 | 5.2 | Buff | core | weight 0.4 |
| 9 | `mood-swing` | Mood Swing | heavy | close | 17/8/19 | 0.57 | 2.9 | 120 | 21 | 1.7 | Melee Damage | armCannon | weight 0.8 |
| 10 | `final-feeling` | Final Feeling | finisher | mid | 24/12/24 | 0.8 | 4 | 60 | 37 | 12 | Rocket Projectile | armCannon | targetHpBelow35; weight 0.2 |

#### 26 · Lethargy — Tired heavy (`lethargy`)

- Frame: biped, 4.5 m tall, 16 t, 6 m/s, armor 44. Weapons: dragging cleaver, scrap shield.
- Design: Droopy heavy frame that drags a huge cleaver and swings only when it must.
- Mocap use: Bandai Namco fighting takes in tired style retargeted to a dragging cleaver and scrap shield.
- AI profile: `berserker` — Aggressive / Foolhardy, caution 0s, detect 26 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP never.
- Combat actions: block: off · dodge: 8% / 5s lateral · strafe: 20% / 4s · switchTarget: off · randomCombatMovement: 35% / 2.5s r=3m.
- Band ranges: close 0–3.2 m, mid 3.2–8 m, far 8–20 m.
- Phases: HP ≤ 50% → pickType -> Ordered; attackCooldown x0.75; damage x1.15.
- Loop bands: close [slow-chop, drag-cut, scrap-bash, shuffle-step, yawn-guard, floor-scrape, wake-up-swing, last-grind]; mid [slouch-rush, heavy-sigh]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `slow-chop` | Slow Chop | light | close | 10/5/12 | 0.33 | 2.8 | 55 | 11 | 0.7 | Melee Damage | cleaver | weight 1.5 |
| 2 | `drag-cut` | Drag Cut | heavy | close | 18/7/20 | 0.6 | 3 | 80 | 21 | 1.7 | Melee Damage | cleaver | weight 0.8 |
| 3 | `scrap-bash` | Scrap Bash | heavy | close | 13/5/15 | 0.43 | 2.6 | 50 | 14 | 1.2 | Melee Damage | shield | weight 0.8 |
| 4 | `shuffle-step` | Shuffle Step | light | close | 9/4/11 | 0.3 | 2.4 | 40 | 8 | 0.5 | Melee Damage | footL | weight 1.5 |
| 5 | `yawn-guard` | Yawn Guard | counter | close | 6/5/16 | 0.2 | 2.7 | 70 | 16 | 2.9 | Melee Damage | shield | trigger onHit; weight 0.5 |
| 6 | `slouch-rush` | Slouch Rush | dash | mid | 15/12/18 | 0.5 | 5.6 | 30 | 17 | 3.1 | Melee Damage | shoulder | root motion; weight 0.7 |
| 7 | `floor-scrape` | Floor Scrape | aoe | close | 19/10/24 | 0.63 | 3.5 | 360 | 20 | 4.2 | AOE | cleaver | weight 0.5 |
| 8 | `heavy-sigh` | Heavy Sigh | ranged | mid | 14/6/16 | 0.47 | 8 | 35 | 13 | 2.4 | Flame | chest | weight 1.2 |
| 9 | `wake-up-swing` | Wake-Up Swing | heavy | close | 20/8/22 | 0.67 | 3.1 | 150 | 24 | 1.9 | Melee Damage | cleaver | weight 0.8 |
| 10 | `last-grind` | Last Grind | finisher | close | 28/12/28 | 0.93 | 3.3 | 90 | 43 | 15 | AOE | cleaver | targetHpBelow35; weight 0.2 |

### Source: KIT Motion-Language Dataset (`kitml`)

#### 27 · Instructor — Drill-master sentinel (`instructor`)

- Frame: biped, 3.7 m tall, 8 t, 7.8 m/s, armor 31. Weapons: shield baton, signal emitter.
- Design: Upright sentinel that points, warns and strikes in crisp drill motions.
- Mocap use: KIT motion-language instruction and gesture takes retargeted to a shield baton and signal emitter.
- AI profile: `sentinel` — Cautious / Brave, caution 1.25s, detect 28 m, Stationary, pick Ordered, global cooldown 0.7s, flee at HP 10%.
- Combat actions: block: 65% / 3s, dur 1.4s · dodge: 10% / 5s lateral · strafe: 20% / 3s · switchTarget: off · randomCombatMovement: 15% / 4s r=1.5m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–26 m.
- Phases: HP ≤ 30% → counter weight x2; attackCooldown x0.8.
- Loop bands: close [command-tap, discipline-bash, inspection-guard, formation-break, hold-position, schools-out]; mid [drill-slash, warning-shot, pace-sweep]; far [signal-flare].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `command-tap` | Command Tap | light | close | 7/4/9 | 0.23 | 2.4 | 45 | 7 | 0.4 | Melee Damage | baton | weight 1.5 |
| 2 | `drill-slash` | Drill Slash | light | mid | 9/5/11 | 0.3 | 3.3 | 55 | 9 | 0.5 | Melee Damage | baton | weight 1.5 |
| 3 | `discipline-bash` | Discipline Bash | light | close | 8/5/10 | 0.27 | 2.5 | 50 | 8 | 0.4 | Melee Damage | shield | weight 1.5 |
| 4 | `warning-shot` | Warning Shot | ranged | mid | 9/4/11 | 0.3 | 10 | 8 | 9 | 0.6 | Bullet Projectile | shoulder | weight 1.2 |
| 5 | `inspection-guard` | Inspection Guard | counter | close | 5/4/14 | 0.17 | 2.4 | 85 | 13 | 2.3 | Melee Damage | shield | trigger onBlock; weight 0.5 |
| 6 | `formation-break` | Formation Break | heavy | close | 15/6/17 | 0.5 | 2.7 | 60 | 17 | 1.3 | Melee Damage | baton | weight 0.8 |
| 7 | `pace-sweep` | Pace Sweep | heavy | mid | 14/7/18 | 0.47 | 3.5 | 120 | 16 | 1.4 | Melee Damage | baton | weight 0.8 |
| 8 | `hold-position` | Hold Position | special | close | 12/10/16 | 0.4 | 2.8 | 360 | 11 | 5.3 | Shield | shield | weight 0.4 |
| 9 | `signal-flare` | Signal Flare | aoe | far | 14/6/18 | 0.47 | 16 | 40 | 18 | 4.6 | Rocket Projectile | shoulder | weight 0.5 |
| 10 | `schools-out` | School's Out | finisher | close | 24/12/24 | 0.8 | 3 | 90 | 36 | 11.8 | AOE | baton | targetHpBelow35; weight 0.2 |

#### 28 · Pacesetter — Mobile fire director (`pacesetter`)

- Frame: biped, 4.1 m tall, 11 t, 6.8 m/s, armor 34. Weapons: shoulder mortar, spotter array.
- Design: Walking mortar platform that sets the pace of a fight with arcing shells.
- Mocap use: KIT motion-language walking and pointing takes retargeted to a shoulder mortar and spotter.
- AI profile: `artillery` — Passive / Brave, caution 1s, detect 40 m, Stationary, pick Ordered, global cooldown 1s, flee at HP never.
- Combat actions: block: off · dodge: off · strafe: off · switchTarget: 25% / 8s · randomCombatMovement: off.
- Band ranges: close 0–3.2 m, mid 3.2–12 m, far 12–40 m.
- Loop bands: close [tripod-kick, shell-slam, belly-brace, seismic-shell]; mid [spotter-shot, smoke-barrage]; far [range-find, mortar-arc, cluster-drop, grid-eraser].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `range-find` | Range Find | ranged | far | 12/4/14 | 0.4 | 30 | 5 | 12 | 0.8 | Bullet Projectile | shoulder | weight 1.2 |
| 2 | `mortar-arc` | Mortar Arc | aoe | far | 20/8/24 | 0.67 | 26 | 120 | 24 | 5.2 | Rocket Projectile | shoulder | weight 0.5 |
| 3 | `cluster-drop` | Cluster Drop | burst | far | 18/12/22 | 0.6 | 24 | 100 | 7 | 4.6 | Rocket Projectile | shoulder | weight 0.7 |
| 4 | `spotter-shot` | Spotter Shot | ranged | mid | 9/4/11 | 0.3 | 9 | 10 | 9 | 0.6 | Bullet Projectile | hand | weight 1.2 |
| 5 | `tripod-kick` | Tripod Kick | heavy | close | 14/5/16 | 0.47 | 2.7 | 40 | 15 | 1.3 | Melee Damage | footR | weight 0.8 |
| 6 | `shell-slam` | Shell Slam | heavy | close | 16/6/18 | 0.53 | 2.8 | 50 | 18 | 1.5 | Melee Damage | shoulder | weight 0.8 |
| 7 | `belly-brace` | Belly Brace | counter | close | 6/5/16 | 0.2 | 2.8 | 80 | 14 | 3 | Melee Damage | core | trigger onBlock; weight 0.5 |
| 8 | `smoke-barrage` | Smoke Barrage | burst | mid | 13/12/16 | 0.43 | 10 | 40 | 5 | 2 | Rocket Projectile | shoulder | weight 0.7 |
| 9 | `seismic-shell` | Seismic Shell | aoe | close | 22/10/26 | 0.73 | 5 | 360 | 25 | 6 | AOE | shoulder | weight 0.5 |
| 10 | `grid-eraser` | Grid Eraser | finisher | far | 30/8/30 | 1 | 36 | 60 | 46 | 15 | Rocket Projectile | shoulder | targetHpBelow35; weight 0.2 |

### Source: Eyes JAPAN Motion Capture Database (`eyesjapan`)

#### 29 · Spearhead — Staff lancer (`spearhead`)

- Frame: biped, 3.9 m tall, 8.8 t, 9.2 m/s, armor 26. Weapons: shaft glaive.
- Design: Disciplined lancer with a long glaive that keeps enemies at the end of its reach.
- Mocap use: Eyes JAPAN staff and martial arts takes retargeted to a shaft glaive.
- AI profile: `duelist` — Aggressive / Brave, caution 0.5s, detect 26 m, Dynamic, pick Ordered, global cooldown 0.45s, flee at HP never.
- Combat actions: block: 45% / 4s, dur 1s · dodge: 35% / 3s lateral · strafe: 70% / 1.8s · switchTarget: off · randomCombatMovement: 40% / 2.5s r=3m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–20 m.
- Phases: HP ≤ 50% → finisher enabled; attackCooldown x0.9.
- Loop bands: close [reap-cut, butt-strike, whirl-arc, shaft-guard, sweep-leg]; mid [glaive-thrust, rising-pole, lunge-thrust, pole-vault-cut, final-stroke]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `glaive-thrust` | Glaive Thrust | light | mid | 8/4/10 | 0.27 | 3.6 | 20 | 8 | 0.4 | Melee Damage | glaive | weight 1.5 |
| 2 | `reap-cut` | Reap Cut | light | close | 9/5/11 | 0.3 | 2.9 | 80 | 9 | 0.5 | Melee Damage | glaive | weight 1.5 |
| 3 | `rising-pole` | Rising Pole | heavy | mid | 14/7/16 | 0.47 | 3.6 | 90 | 17 | 1.3 | Melee Damage | glaive | weight 0.8 |
| 4 | `butt-strike` | Butt Strike | light | close | 7/4/9 | 0.23 | 2.4 | 40 | 7 | 0.3 | Melee Damage | glaive | weight 1.5 |
| 5 | `whirl-arc` | Whirl Arc | heavy | close | 17/8/20 | 0.57 | 3.1 | 160 | 20 | 1.6 | Melee Damage | glaive | weight 0.8 |
| 6 | `lunge-thrust` | Lunge Thrust | dash | mid | 11/9/15 | 0.37 | 5 | 25 | 15 | 2.5 | Melee Damage | glaive | root motion; weight 0.7 |
| 7 | `shaft-guard` | Shaft Guard | counter | close | 5/4/14 | 0.17 | 2.6 | 80 | 14 | 2.4 | Melee Damage | glaive | trigger onBlock; weight 0.5 |
| 8 | `sweep-leg` | Sweep Leg | light | close | 8/5/11 | 0.27 | 2.9 | 110 | 9 | 0.5 | Melee Damage | legR | weight 1.5 |
| 9 | `pole-vault-cut` | Pole Vault Cut | heavy | mid | 15/7/17 | 0.5 | 3.8 | 120 | 18 | 1.4 | Melee Damage | glaive | weight 0.8 |
| 10 | `final-stroke` | Final Stroke | finisher | mid | 24/10/24 | 0.8 | 4 | 60 | 37 | 12 | AOE | glaive | targetHpBelow35; weight 0.2 |

#### 30 · Scramble — Fast skirmisher (`scramble`)

- Frame: biped, 3.2 m tall, 5.6 t, 12 m/s, armor 16. Weapons: short blade, sprint pack.
- Design: Featherweight runner that darts in and out of reach on a rocket sprint pack.
- Mocap use: Eyes JAPAN sprint, jump and strike takes retargeted to a short blade and sprint pack.
- AI profile: `skirmisher` — Cautious / Brave, caution 0.75s, detect 30 m, Dynamic, pick Weighted, global cooldown 0.4s, flee at HP 22%.
- Combat actions: block: 10% / 5s, dur 1.2s · dodge: 45% / 3s lateral · strafe: 80% / 1.5s · switchTarget: 30% / 6s · randomCombatMovement: 60% / 2s r=5m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [dash-cut, flip-kick, feint-stab, slip-guard, triple-cut, blur-finish]; mid [quick-slash, sprint-tackle, backstep-shot, spin-kick]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `dash-cut` | Dash Cut | light | close | 6/4/9 | 0.2 | 2.3 | 45 | 6 | 0.3 | Melee Damage | blade | weight 1.5 |
| 2 | `quick-slash` | Quick Slash | light | mid | 8/4/10 | 0.27 | 3.3 | 55 | 8 | 0.4 | Melee Damage | blade | weight 1.5 |
| 3 | `flip-kick` | Flip Kick | heavy | close | 12/6/14 | 0.4 | 2.6 | 50 | 14 | 1 | Melee Damage | footR | weight 0.8 |
| 4 | `sprint-tackle` | Sprint Tackle | dash | mid | 9/9/13 | 0.3 | 5.8 | 25 | 11 | 2.2 | Melee Damage | shoulder | root motion; weight 0.7 |
| 5 | `feint-stab` | Feint Stab | light | close | 7/4/9 | 0.23 | 2.4 | 40 | 7 | 0.3 | Melee Damage | blade | combo → dash-cut; weight 1.5 |
| 6 | `backstep-shot` | Backstep Shot | ranged | mid | 8/3/10 | 0.27 | 10 | 10 | 8 | 0.6 | Bullet Projectile | wristR | weight 1.2 |
| 7 | `spin-kick` | Spin Kick | heavy | mid | 13/6/15 | 0.43 | 3.4 | 120 | 15 | 1.2 | Melee Damage | footL | weight 0.8 |
| 8 | `slip-guard` | Slip Guard | counter | close | 4/4/14 | 0.13 | 2.4 | 75 | 12 | 2.2 | Melee Damage | blade | trigger onDodge; weight 0.5 |
| 9 | `triple-cut` | Triple Cut | heavy | close | 15/9/18 | 0.5 | 2.7 | 70 | 20 | 1.6 | Melee Damage | blade | weight 0.8 |
| 10 | `blur-finish` | Blur Finish | finisher | close | 20/12/22 | 0.67 | 2.9 | 80 | 34 | 10.8 | AOE | blade | targetHpBelow35; weight 0.2 |

#### 31 · Skitter — Digitigrade sprinter (`skitter`) · LIGHT RUNNER

- Frame: biped, 2.9 m tall, 4.2 t, 13.5 m/s, armor 14. Weapons: taloned feet, digitigrade feet.
- Limbs: 2 legs, reverse-bent (2 segments, extra joint: no), no arms. Digitigrade reverse-bent legs; no arms, attacks are taloned foot kicks.
- Design: Tiny digitigrade sprinter that runs on reversed knees and slashes with its taloned feet.
- Mocap use: Eyes JAPAN sprint, jump and quick-strike takes retargeted to a reverse-bent runner with leg kicks.
- AI profile: `assassin` — Cautious / Brave, caution 0.4s, detect 32 m, Dynamic, pick Weighted, global cooldown 0.35s, flee at HP 18%.
- Combat actions: block: 5% / 6s, dur 1.2s · dodge: 55% / 2.5s lateral · strafe: 90% / 1.2s · switchTarget: 50% / 4s · randomCombatMovement: 70% / 1.5s r=6m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [ankle-nick, double-talon, reverse-stomp, leg-scissor, ankle-parry, thousand-needles]; mid [heel-flick, skitter-dash, split-leap, spit-dart]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `ankle-nick` | Ankle Nick | light | close | 5/3/7 | 0.17 | 2 | 40 | 5 | 0.2 | Melee Damage | legL | weight 1.5 |
| 2 | `double-talon` | Double Talon | light | close | 6/4/8 | 0.2 | 2.2 | 55 | 6 | 0.3 | Melee Damage | legR | combo → ankle-nick; weight 1.5 |
| 3 | `heel-flick` | Heel Flick | light | mid | 7/4/9 | 0.23 | 3 | 50 | 7 | 0.4 | Melee Damage | footR | weight 1.5 |
| 4 | `reverse-stomp` | Reverse Stomp | heavy | close | 10/5/12 | 0.33 | 2.4 | 40 | 12 | 0.8 | Melee Damage | footL | weight 0.8 |
| 5 | `leg-scissor` | Leg Scissor | heavy | close | 12/6/14 | 0.4 | 2.6 | 80 | 14 | 1.1 | Melee Damage | legL | weight 0.8 |
| 6 | `skitter-dash` | Skitter Dash | dash | mid | 8/8/12 | 0.27 | 5.4 | 25 | 9 | 1.9 | Melee Damage | legR | root motion; weight 0.7 |
| 7 | `split-leap` | Split Leap | heavy | mid | 10/6/12 | 0.33 | 3.3 | 45 | 11 | 0.9 | Melee Damage | legL | root motion; weight 0.8 |
| 8 | `ankle-parry` | Ankle Parry | counter | close | 4/3/12 | 0.13 | 2.1 | 75 | 10 | 1.8 | Melee Damage | legL | trigger onDodge; weight 0.5 |
| 9 | `spit-dart` | Spit Dart | ranged | mid | 7/3/9 | 0.23 | 9 | 8 | 7 | 0.6 | Bullet Projectile | chest | weight 1.2 |
| 10 | `thousand-needles` | Thousand Needles | finisher | close | 18/10/20 | 0.6 | 2.4 | 50 | 30 | 9.5 | Melee Damage | legR | targetHpBelow35; weight 0.2 |

### Source: DanceDB (`dancedb`)

#### 32 · Ribbonstorm — Ribbon arc fighter (`ribbonstorm`)

- Frame: biped, 3.4 m tall, 6 t, 10.2 m/s, armor 18. Weapons: plasma ribbon blades.
- Design: Whirling performer with two long plasma ribbons that sweep whole arcs.
- Mocap use: DanceDB arm-line and turn clips retargeted to plasma ribbon blades.
- AI profile: `trickster` — Cautious / Foolhardy, caution 0.6s, detect 30 m, Dynamic, pick Random, global cooldown 0.5s, flee at HP 20%.
- Combat actions: block: 25% / 5s, dur 1.2s · dodge: 35% / 3.5s lateral · strafe: 50% / 2.2s · switchTarget: 40% / 5s · randomCombatMovement: 60% / 2s r=6m.
- Band ranges: close 0–3.1 m, mid 3.1–9 m, far 9–28 m.
- Phases: HP ≤ 50% → special cooldown resets; randomCombatMovement radius x2.
- Loop bands: close [ribbon-coil, arc-twirl, ribbon-shield, strobe-sweep]; mid [ribbon-snap, whip-line, dance-rush, cascade-slash, lasso-ribbon, grand-ribbon]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `ribbon-snap` | Ribbon Snap | light | mid | 7/5/10 | 0.23 | 3.6 | 70 | 8 | 0.4 | Melee Damage | ribbonR | weight 1.5 |
| 2 | `ribbon-coil` | Ribbon Coil | light | close | 8/5/11 | 0.27 | 2.8 | 90 | 9 | 0.5 | Melee Damage | ribbonL | weight 1.5 |
| 3 | `arc-twirl` | Arc Twirl | heavy | close | 14/8/18 | 0.47 | 3.1 | 180 | 17 | 1.5 | Melee Damage | ribbonL | weight 0.8 |
| 4 | `whip-line` | Whip Line | ranged | mid | 9/4/12 | 0.3 | 11 | 25 | 9 | 0.6 | Beam | ribbonR | weight 1.2 |
| 5 | `ribbon-shield` | Ribbon Shield | counter | close | 5/4/14 | 0.17 | 2.5 | 90 | 12 | 2.3 | Melee Damage | ribbonL | trigger onBlock; weight 0.5 |
| 6 | `dance-rush` | Dance Rush | dash | mid | 10/9/14 | 0.33 | 5.1 | 35 | 12 | 2.4 | Melee Damage | body | root motion; weight 0.7 |
| 7 | `cascade-slash` | Cascade Slash | heavy | mid | 16/8/18 | 0.53 | 3.6 | 160 | 19 | 1.6 | Melee Damage | ribbonR | weight 0.8 |
| 8 | `lasso-ribbon` | Lasso Ribbon | special | mid | 12/9/16 | 0.4 | 8 | 25 | 10 | 4.8 | Grab | ribbonR | weight 0.4 |
| 9 | `strobe-sweep` | Strobe Sweep | aoe | close | 17/10/20 | 0.57 | 3.4 | 360 | 18 | 4.5 | AOE | ribbonL | weight 0.5 |
| 10 | `grand-ribbon` | Grand Ribbon | finisher | mid | 24/12/26 | 0.8 | 4.2 | 140 | 36 | 12 | AOE | ribbonL | targetHpBelow35; weight 0.2 |

#### 33 · Pirouette — Balanced lancer (`pirouette`)

- Frame: biped, 3.7 m tall, 7.8 t, 9.3 m/s, armor 26. Weapons: pirouette lance, mirror shield.
- Design: Poised lancer that spins on one leg and keeps a mirror shield high.
- Mocap use: DanceDB balance, turn and leap clips retargeted to a pirouette lance and mirror shield.
- AI profile: `duelist` — Aggressive / Brave, caution 0.5s, detect 26 m, Dynamic, pick Ordered, global cooldown 0.45s, flee at HP never.
- Combat actions: block: 45% / 4s, dur 1s · dodge: 35% / 3s lateral · strafe: 70% / 1.8s · switchTarget: off · randomCombatMovement: 40% / 2.5s r=3m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–20 m.
- Phases: HP ≤ 50% → finisher enabled; attackCooldown x0.9.
- Loop bands: close [turn-slash, balance-kick, spinning-guard, pique-sweep, fouette-flurry]; mid [lance-prick, arabesque-thrust, jete-cut, mirror-flash, final-turn]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `lance-prick` | Lance Prick | light | mid | 8/4/10 | 0.27 | 3.5 | 20 | 8 | 0.4 | Melee Damage | lance | weight 1.5 |
| 2 | `turn-slash` | Turn Slash | light | close | 8/5/11 | 0.27 | 2.8 | 70 | 8 | 0.5 | Melee Damage | lance | weight 1.5 |
| 3 | `balance-kick` | Balance Kick | heavy | close | 13/5/15 | 0.43 | 2.6 | 45 | 14 | 1.1 | Melee Damage | footR | weight 0.8 |
| 4 | `spinning-guard` | Spinning Guard | counter | close | 5/4/15 | 0.17 | 2.5 | 90 | 14 | 2.4 | Melee Damage | shield | trigger onBlock; weight 0.5 |
| 5 | `arabesque-thrust` | Arabesque Thrust | heavy | mid | 14/6/16 | 0.47 | 3.7 | 25 | 17 | 1.3 | Melee Damage | lance | weight 0.8 |
| 6 | `jete-cut` | Jeté Cut | dash | mid | 11/9/15 | 0.37 | 5 | 45 | 14 | 2.5 | Melee Damage | lance | root motion; weight 0.7 |
| 7 | `mirror-flash` | Mirror Flash | ranged | mid | 9/4/11 | 0.3 | 10 | 30 | 10 | 0.9 | Beam | shield | weight 1.2 |
| 8 | `pique-sweep` | Piqué Sweep | heavy | close | 15/7/18 | 0.5 | 3 | 130 | 18 | 1.4 | Melee Damage | lance | weight 0.8 |
| 9 | `fouette-flurry` | Fouetté Flurry | light | close | 8/5/11 | 0.27 | 2.7 | 60 | 8 | 0.4 | Melee Damage | lance | combo → lance-prick; weight 1.5 |
| 10 | `final-turn` | Final Turn | finisher | mid | 24/10/24 | 0.8 | 4 | 90 | 36 | 11.8 | AOE | lance | targetHpBelow35; weight 0.2 |

### Source: DFAUST Mocap Dataset (`dfaust`)

#### 34 · Updraft — Jump-jet striker (`updraft`)

- Frame: biped, 3.3 m tall, 6.4 t, 10.8 m/s, armor 20. Weapons: jump boots, dive gauntlets.
- Design: Light jumper that leaps over swings and drops on targets with both fists.
- Mocap use: DFAUST jump, fall and landing clips retargeted to jump boots and dive gauntlets.
- AI profile: `brawler` — Aggressive / Foolhardy, caution 0s, detect 24 m, Dynamic, pick Weighted, global cooldown 0.35s, flee at HP never.
- Combat actions: block: 15% / 5s, dur 1.2s · dodge: 30% / 3.5s lateral · strafe: 60% / 2s · switchTarget: off · randomCombatMovement: 50% / 2.5s r=2.5m.
- Band ranges: close 0–3 m, mid 3–7.5 m, far 7.5–18 m.
- Phases: HP ≤ 40% → attackCooldown x0.8; pickType -> Ordered.
- Loop bands: close [hop-jab, dive-punch, jump-stomp, bounce-uppercut, landing-guard]; mid [air-kick, jet-dash, tuck-slash, double-drop, sky-fall]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `hop-jab` | Hop Jab | light | close | 6/4/9 | 0.2 | 2.3 | 45 | 7 | 0.3 | Melee Damage | gauntletL | weight 1.5 |
| 2 | `air-kick` | Air Kick | light | mid | 8/5/10 | 0.27 | 3.3 | 55 | 9 | 0.5 | Melee Damage | bootR | weight 1.5 |
| 3 | `dive-punch` | Dive Punch | heavy | close | 13/6/15 | 0.43 | 2.6 | 40 | 16 | 1.1 | Melee Damage | gauntletR | weight 0.8 |
| 4 | `jump-stomp` | Jump Stomp | aoe | close | 15/10/18 | 0.5 | 3.2 | 360 | 17 | 3.6 | AOE | bootL | weight 0.5 |
| 5 | `bounce-uppercut` | Bounce Uppercut | heavy | close | 12/5/14 | 0.4 | 2.4 | 30 | 15 | 1 | Melee Damage | gauntletL | weight 0.8 |
| 6 | `jet-dash` | Jet Dash | dash | mid | 9/9/13 | 0.3 | 5.7 | 30 | 12 | 2.3 | Melee Damage | body | root motion; weight 0.7 |
| 7 | `tuck-slash` | Tuck Slash | light | mid | 9/5/11 | 0.3 | 3.2 | 60 | 9 | 0.5 | Melee Damage | bootR | weight 1.5 |
| 8 | `landing-guard` | Landing Guard | counter | close | 5/4/14 | 0.17 | 2.4 | 75 | 13 | 2.3 | Melee Damage | gauntletR | trigger onDodge; weight 0.5 |
| 9 | `double-drop` | Double Drop | heavy | mid | 14/8/16 | 0.47 | 3.6 | 45 | 18 | 1.4 | Melee Damage | gauntletL | weight 0.8 |
| 10 | `sky-fall` | Sky Fall | finisher | mid | 22/10/22 | 0.73 | 4.2 | 50 | 36 | 11.5 | AOE | gauntletR | targetHpBelow35; weight 0.2 |

#### 35 · Quakestep — Stomper (`quakestep`)

- Frame: biped, 4.7 m tall, 19 t, 5.8 m/s, armor 48. Weapons: seismic boots, boom fists.
- Design: Massive stomper that cracks the floor with every step and punches the ground.
- Mocap use: DFAUST jump, landing and heavy fall clips retargeted to seismic boots and boom fists.
- AI profile: `berserker` — Aggressive / Foolhardy, caution 0s, detect 26 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP never.
- Combat actions: block: off · dodge: 8% / 5s lateral · strafe: 20% / 4s · switchTarget: off · randomCombatMovement: 35% / 2.5s r=3m.
- Band ranges: close 0–3.2 m, mid 3.2–8 m, far 8–20 m.
- Phases: HP ≤ 50% → pickType -> Ordered; attackCooldown x0.75; damage x1.15.
- Loop bands: close [stomp, quake-step, fist-slam, double-hammer, forward-boot, brace-and-boom, fault-line]; mid [shoulder-toss, ground-punch, shockwave]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `stomp` | Stomp | heavy | close | 13/5/16 | 0.43 | 2.8 | 60 | 16 | 1.1 | Melee Damage | bootR | weight 0.8 |
| 2 | `quake-step` | Quake Step | aoe | close | 17/10/20 | 0.57 | 3.6 | 360 | 22 | 4 | AOE | bootL | weight 0.5 |
| 3 | `fist-slam` | Fist Slam | heavy | close | 16/6/18 | 0.53 | 2.7 | 50 | 19 | 1.4 | Melee Damage | fistR | weight 0.8 |
| 4 | `double-hammer` | Double Hammer | heavy | close | 20/8/22 | 0.67 | 3 | 90 | 25 | 1.9 | Melee Damage | fistL | weight 0.8 |
| 5 | `shoulder-toss` | Shoulder Toss | dash | mid | 13/12/17 | 0.43 | 5.3 | 30 | 15 | 2.9 | Melee Damage | shoulder | root motion; weight 0.7 |
| 6 | `ground-punch` | Ground Punch | aoe | mid | 20/10/24 | 0.67 | 4.4 | 360 | 22 | 4.8 | AOE | fistR | weight 0.5 |
| 7 | `shockwave` | Shockwave | special | mid | 16/10/20 | 0.53 | 6.5 | 180 | 20 | 5.8 | AOE | footL | weight 0.4 |
| 8 | `forward-boot` | Forward Boot | heavy | close | 12/5/14 | 0.4 | 2.8 | 35 | 14 | 1.1 | Melee Damage | bootR | weight 0.8 |
| 9 | `brace-and-boom` | Brace and Boom | counter | close | 6/5/16 | 0.2 | 2.8 | 70 | 17 | 3.1 | Melee Damage | fistL | trigger onHit; weight 0.5 |
| 10 | `fault-line` | Fault Line | finisher | close | 28/14/28 | 0.93 | 3.5 | 360 | 45 | 15 | AOE | bootR | targetHpBelow35; weight 0.2 |

### Source: Adobe Mixamo (`mixamo`)

#### 36 · Mixmaster — Assault generalist (`mixmaster`)

- Frame: biped, 3.9 m tall, 9 t, 9.2 m/s, armor 30. Weapons: assault rifle, bayonet.
- Design: Standard-issue assault frame with a rifle, bayonet and under-barrel flame tube.
- Mocap use: Mixamo assault rifle, roll and hit reaction clips retargeted to an assault rifle and bayonet.
- AI profile: `skirmisher` — Cautious / Brave, caution 0.75s, detect 30 m, Dynamic, pick Weighted, global cooldown 0.4s, flee at HP 22%.
- Combat actions: block: 10% / 5s, dur 1.2s · dodge: 45% / 3s lateral · strafe: 80% / 1.5s · switchTarget: 30% / 6s · randomCombatMovement: 60% / 2s r=5m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [stock-hit, frag-guard, under-barrel-flame]; mid [rifle-burst, bayonet-jab, roll-tackle, grenade-toss, suppression-finish]; far [single-shot, aimed-burst].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `rifle-burst` | Rifle Burst | burst | mid | 10/10/12 | 0.33 | 10 | 12 | 5 | 0.9 | Bullet Projectile | muzzle | weight 0.7 |
| 2 | `single-shot` | Single Shot | ranged | far | 9/3/11 | 0.3 | 25 | 6 | 10 | 0.6 | Bullet Projectile | muzzle | weight 1.2 |
| 3 | `bayonet-jab` | Bayonet Jab | light | mid | 8/4/10 | 0.27 | 3.4 | 20 | 8 | 0.4 | Melee Damage | blade | weight 1.5 |
| 4 | `stock-hit` | Stock Hit | light | close | 7/4/9 | 0.23 | 2.4 | 45 | 7 | 0.4 | Melee Damage | stock | weight 1.5 |
| 5 | `roll-tackle` | Roll Tackle | dash | mid | 10/9/14 | 0.33 | 5 | 30 | 12 | 2.4 | Melee Damage | shoulder | root motion; weight 0.7 |
| 6 | `aimed-burst` | Aimed Burst | burst | far | 12/10/14 | 0.4 | 22 | 8 | 5 | 1.5 | Bullet Projectile | muzzle | weight 0.7 |
| 7 | `grenade-toss` | Grenade Toss | aoe | mid | 13/5/18 | 0.43 | 8 | 60 | 20 | 4.8 | Rocket Projectile | handL | weight 0.5 |
| 8 | `frag-guard` | Frag Guard | counter | close | 5/4/14 | 0.17 | 2.4 | 75 | 13 | 2.4 | Melee Damage | stock | trigger onHit; weight 0.5 |
| 9 | `under-barrel-flame` | Under-Barrel Flame | ranged | close | 10/6/14 | 0.33 | 5.5 | 35 | 15 | 2.2 | Flame | under | weight 1.2 |
| 10 | `suppression-finish` | Suppression Finish | finisher | mid | 24/16/24 | 0.8 | 12 | 20 | 38 | 12 | Bullet Projectile | muzzle | targetHpBelow35; weight 0.2 |

#### 37 · Hardpoint — Heavy gunner (`hardpoint`)

- Frame: biped, 4.4 m tall, 15 t, 6.6 m/s, armor 42. Weapons: minigun, ammo drum.
- Design: Walking gun platform with a rotary minigun and a belt-fed drum on its back.
- Mocap use: Mixamo heavy weapon and wide stance clips retargeted to a minigun and ammo drum.
- AI profile: `gunner` — Aggressive / Brave, caution 0.3s, detect 34 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP 15%.
- Combat actions: block: 8% / 6s, dur 1.2s · dodge: 20% / 4s lateral · strafe: 80% / 1.5s · switchTarget: 35% / 5s · randomCombatMovement: 45% / 2.5s r=4m.
- Band ranges: close 0–3 m, mid 3–10 m, far 10–38 m.
- Phases: HP ≤ 35% → attackCooldown x0.8; far band weight x1.5.
- Loop bands: close [gun-bash, armor-brace]; mid [spin-up-burst, snap-shot, drum-charge, suppressing-arc, flak-shell, bullet-wall, lead-storm]; far [sustained-rain].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `spin-up-burst` | Spin-Up Burst | burst | mid | 14/14/16 | 0.47 | 11 | 15 | 6 | 1.1 | Bullet Projectile | minigun | weight 0.7 |
| 2 | `sustained-rain` | Sustained Rain | burst | far | 16/18/18 | 0.53 | 22 | 15 | 6 | 2 | Bullet Projectile | minigun | weight 0.7 |
| 3 | `snap-shot` | Snap Shot | ranged | mid | 9/4/11 | 0.3 | 9 | 8 | 9 | 0.6 | Bullet Projectile | minigun | weight 1.2 |
| 4 | `gun-bash` | Gun Bash | heavy | close | 13/5/15 | 0.43 | 2.7 | 50 | 15 | 1.2 | Melee Damage | minigun | weight 0.8 |
| 5 | `drum-charge` | Drum Charge | dash | mid | 14/12/17 | 0.47 | 5.6 | 30 | 16 | 3.1 | Melee Damage | body | root motion; weight 0.7 |
| 6 | `suppressing-arc` | Suppressing Arc | burst | mid | 15/16/18 | 0.5 | 9 | 60 | 5 | 1.8 | Bullet Projectile | minigun | weight 0.7 |
| 7 | `flak-shell` | Flak Shell | aoe | mid | 18/8/22 | 0.6 | 6.5 | 360 | 22 | 4.8 | AOE | shoulder | weight 0.5 |
| 8 | `armor-brace` | Armor Brace | counter | close | 6/5/16 | 0.2 | 2.8 | 70 | 15 | 3 | Melee Damage | chest | trigger onHit; weight 0.5 |
| 9 | `bullet-wall` | Bullet Wall | special | mid | 16/12/20 | 0.53 | 9 | 40 | 16 | 5.6 | Bullet Projectile | minigun | weight 0.4 |
| 10 | `lead-storm` | Lead Storm | finisher | mid | 30/20/28 | 1 | 14 | 25 | 45 | 15 | Bullet Projectile | minigun | targetHpBelow35; weight 0.2 |

#### 38 · Blinkstep — Double-joint hopper (`blinkstep`) · LIGHT RUNNER

- Frame: biped, 3 m tall, 4.4 t, 13.2 m/s, armor 14. Weapons: double-joint legs, split-toe feet.
- Limbs: 2 legs, reverse-bent+extra-joint (3 segments, extra joint: yes), no arms. Reverse-bent legs with a second knee joint; the legs split at the knee to feint and strike from two angles.
- Design: Hopping double-joint runner that splits its legs into fast feints and kicks.
- Mocap use: Mixamo run, dodge and roll clips retargeted to a double-joint hopper with leg kicks.
- AI profile: `trickster` — Cautious / Foolhardy, caution 0.6s, detect 30 m, Dynamic, pick Random, global cooldown 0.5s, flee at HP 20%.
- Combat actions: block: 25% / 5s, dur 1.2s · dodge: 35% / 3.5s lateral · strafe: 50% / 2.2s · switchTarget: 40% / 5s · randomCombatMovement: 60% / 2s r=6m.
- Band ranges: close 0–3.1 m, mid 3.1–9 m, far 9–28 m.
- Phases: HP ≤ 50% → special cooldown resets; randomCombatMovement radius x2.
- Loop bands: close [blink-jab, double-joint-cut, feint-strike, mirror-legs, double-brace]; mid [split-toe-kick, hop-step, blink-kick, double-joint-slam, vanish-kick]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `blink-jab` | Blink Jab | light | close | 5/3/7 | 0.17 | 2.1 | 40 | 5 | 0.2 | Melee Damage | legL | weight 1.5 |
| 2 | `split-toe-kick` | Split-Toe Kick | light | mid | 6/4/8 | 0.2 | 3.1 | 45 | 6 | 0.3 | Melee Damage | footR | weight 1.5 |
| 3 | `double-joint-cut` | Double-Joint Cut | heavy | close | 10/5/12 | 0.33 | 2.3 | 55 | 12 | 0.8 | Melee Damage | legR | weight 0.8 |
| 4 | `feint-strike` | Feint Strike | light | close | 5/4/8 | 0.17 | 2.1 | 50 | 6 | 0.3 | Melee Damage | legL | combo → blink-jab; weight 1.5 |
| 5 | `hop-step` | Hop Step | dash | mid | 7/7/11 | 0.23 | 5.5 | 25 | 9 | 1.9 | Melee Damage | footL | root motion; weight 0.7 |
| 6 | `blink-kick` | Blink Kick | light | mid | 6/4/9 | 0.2 | 3.2 | 60 | 7 | 0.3 | Melee Damage | footR | weight 1.5 |
| 7 | `mirror-legs` | Mirror Legs | counter | close | 4/3/11 | 0.13 | 2.2 | 80 | 9 | 1.8 | Melee Damage | legR | trigger onDodge; weight 0.5 |
| 8 | `double-joint-slam` | Double-Joint Slam | heavy | mid | 11/6/13 | 0.37 | 3.4 | 55 | 12 | 1.0 | Melee Damage | legL | weight 0.8 |
| 9 | `double-brace` | Double Brace | special | close | 10/7/12 | 0.33 | 2.5 | 360 | 10 | 2.6 | AOE | legR | weight 0.4 |
| 10 | `vanish-kick` | Vanish Kick | finisher | mid | 17/9/19 | 0.57 | 3.6 | 40 | 28 | 9 | AOE | footR | targetHpBelow35; weight 0.2 |

### Source: Rokoko Motion Library (`rokoko`)

#### 39 · Oathblade — Sword-and-shield veteran (`oathblade`)

- Frame: biped, 4.2 m tall, 13 t, 7.6 m/s, armor 40. Weapons: broadsword, tower shield.
- Design: Old war frame with a slab shield, a broadsword and a slow, deliberate step.
- Mocap use: Rokoko sword-and-shield performance clips retargeted to a broadsword and tower shield.
- AI profile: `sentinel` — Cautious / Brave, caution 1.25s, detect 28 m, Stationary, pick Ordered, global cooldown 0.7s, flee at HP 10%.
- Combat actions: block: 65% / 3s, dur 1.4s · dodge: 10% / 5s lateral · strafe: 20% / 3s · switchTarget: off · randomCombatMovement: 15% / 4s r=1.5m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–26 m.
- Phases: HP ≤ 30% → counter weight x2; attackCooldown x0.8.
- Loop bands: close [oath-slash, shield-bash, heavy-cut, vow-guard, shield-edge, oathbreaker, last-stand]; mid [step-thrust, bulwark-rush, rising-edge]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `oath-slash` | Oath Slash | light | close | 9/5/11 | 0.3 | 2.8 | 55 | 9 | 0.5 | Melee Damage | sword | weight 1.5 |
| 2 | `shield-bash` | Shield Bash | heavy | close | 12/5/14 | 0.4 | 2.6 | 50 | 14 | 1.1 | Melee Damage | shield | weight 0.8 |
| 3 | `heavy-cut` | Heavy Cut | heavy | close | 18/7/20 | 0.6 | 3 | 80 | 22 | 1.7 | Melee Damage | sword | weight 0.8 |
| 4 | `vow-guard` | Vow Guard | counter | close | 5/5/16 | 0.17 | 2.5 | 90 | 16 | 2.7 | Melee Damage | shield | trigger onBlock; weight 0.5 |
| 5 | `step-thrust` | Step Thrust | heavy | mid | 14/6/16 | 0.47 | 3.5 | 25 | 17 | 1.3 | Melee Damage | sword | weight 0.8 |
| 6 | `bulwark-rush` | Bulwark Rush | dash | mid | 13/11/16 | 0.43 | 5.2 | 30 | 15 | 2.8 | Melee Damage | shield | root motion; weight 0.7 |
| 7 | `rising-edge` | Rising Edge | light | mid | 10/5/12 | 0.33 | 3.3 | 60 | 10 | 0.6 | Melee Damage | sword | weight 1.5 |
| 8 | `shield-edge` | Shield Edge | heavy | close | 14/6/17 | 0.47 | 2.8 | 100 | 16 | 1.4 | Melee Damage | shield | weight 0.8 |
| 9 | `oathbreaker` | Oathbreaker | special | close | 16/10/20 | 0.53 | 3.1 | 360 | 20 | 5.5 | AOE | sword | weight 0.4 |
| 10 | `last-stand` | Last Stand | finisher | close | 28/12/28 | 0.93 | 3.2 | 80 | 44 | 15 | AOE | sword | targetHpBelow35; weight 0.2 |

#### 40 · Quickdraw — Pistol skirmisher (`quickdraw`)

- Frame: biped, 3.4 m tall, 6 t, 10.6 m/s, armor 20. Weapons: twin burst pistols.
- Design: Fast sidearm frame with one pistol on each forearm and a spring-loaded draw.
- Mocap use: Rokoko pistol draw, roll and shoot clips retargeted to twin burst pistols.
- AI profile: `assassin` — Cautious / Brave, caution 0.3s, detect 32 m, Dynamic, pick Weighted, global cooldown 0.35s, flee at HP 18%.
- Combat actions: block: 5% / 6s, dur 1.2s · dodge: 55% / 2.5s lateral · strafe: 90% / 1.2s · switchTarget: 50% / 4s · randomCombatMovement: 70% / 1.5s r=6m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [pistol-whip, spin-kick, slip-shot, reload-feint]; mid [hip-shot, fan-fire, roll-shot, last-bullet]; far [quickdraw, cross-fire].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `hip-shot` | Hip Shot | ranged | mid | 8/3/10 | 0.27 | 10 | 8 | 9 | 0.5 | Bullet Projectile | pistolR | weight 1.2 |
| 2 | `fan-fire` | Fan Fire | burst | mid | 10/10/13 | 0.33 | 9 | 25 | 5 | 0.9 | Bullet Projectile | pistolL | weight 0.7 |
| 3 | `quickdraw` | Quickdraw | ranged | far | 7/3/10 | 0.23 | 22 | 5 | 12 | 0.7 | Bullet Projectile | pistolR | weight 1.2 |
| 4 | `pistol-whip` | Pistol Whip | light | close | 6/4/9 | 0.2 | 2.3 | 45 | 7 | 0.3 | Melee Damage | pistolL | weight 1.5 |
| 5 | `spin-kick` | Spin Kick | heavy | close | 12/6/14 | 0.4 | 2.6 | 70 | 14 | 1.1 | Melee Damage | footR | weight 0.8 |
| 6 | `slip-shot` | Slip Shot | counter | close | 5/4/13 | 0.17 | 2.5 | 60 | 14 | 2.2 | Bullet Projectile | pistolR | trigger onDodge; weight 0.5 |
| 7 | `roll-shot` | Roll Shot | dash | mid | 9/8/12 | 0.3 | 5.4 | 20 | 10 | 2.3 | Bullet Projectile | body | root motion; weight 0.7 |
| 8 | `reload-feint` | Reload Feint | light | close | 8/5/11 | 0.27 | 2.4 | 40 | 8 | 0.4 | Melee Damage | pistolL | weight 1.5 |
| 9 | `cross-fire` | Cross Fire | burst | far | 11/10/14 | 0.37 | 18 | 20 | 5 | 1.6 | Bullet Projectile | pistolR | weight 0.7 |
| 10 | `last-bullet` | Last Bullet | finisher | mid | 20/6/22 | 0.67 | 12 | 8 | 36 | 11.5 | Bullet Projectile | pistolR | targetHpBelow35; weight 0.2 |

### Source: ActorCore (Reallusion) (`actorcore`)

#### 41 · Twinloop — Dual-wield arena fighter (`twinloop`)

- Frame: biped, 3.5 m tall, 6.8 t, 10.4 m/s, armor 22. Weapons: paired short blades.
- Design: Clean arena duelist with two matched short blades built for fast chains.
- Mocap use: ActorCore SLE combat loop packs retargeted to paired short blades.
- AI profile: `duelist` — Aggressive / Brave, caution 0.5s, detect 26 m, Dynamic, pick Ordered, global cooldown 0.45s, flee at HP never.
- Combat actions: block: 45% / 4s, dur 1s · dodge: 35% / 3s lateral · strafe: 70% / 1.8s · switchTarget: off · randomCombatMovement: 40% / 2.5s r=3m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–20 m.
- Phases: HP ≤ 50% → finisher enabled; attackCooldown x0.9.
- Loop bands: close [left-cut, right-cut, scissor-slash, cross-parry, blade-wheel, riposte-chain, whirl-dance, closing-loop]; mid [double-thrust, twin-rush]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `left-cut` | Left Cut | light | close | 6/4/9 | 0.2 | 2.4 | 45 | 7 | 0.3 | Melee Damage | bladeL | weight 1.5 |
| 2 | `right-cut` | Right Cut | light | close | 6/4/9 | 0.2 | 2.4 | 45 | 7 | 0.3 | Melee Damage | bladeR | combo → left-cut; weight 1.5 |
| 3 | `scissor-slash` | Scissor Slash | light | close | 9/5/11 | 0.3 | 2.6 | 70 | 10 | 0.5 | Melee Damage | bladeL | weight 1.5 |
| 4 | `double-thrust` | Double Thrust | heavy | mid | 12/6/14 | 0.4 | 3.4 | 25 | 15 | 1.1 | Melee Damage | bladeR | weight 0.8 |
| 5 | `cross-parry` | Cross Parry | counter | close | 5/4/14 | 0.17 | 2.4 | 85 | 13 | 2.3 | Melee Damage | bladeR | trigger onBlock; weight 0.5 |
| 6 | `blade-wheel` | Blade Wheel | heavy | close | 16/8/18 | 0.53 | 2.9 | 160 | 20 | 1.6 | Melee Damage | bladeL | weight 0.8 |
| 7 | `twin-rush` | Twin Rush | dash | mid | 10/9/14 | 0.33 | 5.1 | 30 | 13 | 2.4 | Melee Damage | body | root motion; weight 0.7 |
| 8 | `riposte-chain` | Riposte Chain | counter | close | 5/4/14 | 0.17 | 2.5 | 60 | 15 | 2.7 | Melee Damage | bladeL | trigger onDodge; weight 0.5 |
| 9 | `whirl-dance` | Whirl Dance | aoe | close | 15/10/18 | 0.5 | 3.2 | 360 | 17 | 4.3 | AOE | bladeR | weight 0.5 |
| 10 | `closing-loop` | Closing Loop | finisher | close | 23/12/24 | 0.77 | 3 | 90 | 37 | 11.8 | AOE | bladeL | targetHpBelow35; weight 0.2 |

#### 42 · Breacher — Shotgun brawler (`breacher`)

- Frame: biped, 4.3 m tall, 14.5 t, 7 m/s, armor 42. Weapons: breaching shotgun, ram plate.
- Design: Close-quarter heavy with a short shotgun on one arm and a ram plate on the other.
- Mocap use: ActorCore shotgun, door kick and heavy recoil clips retargeted to a breaching shotgun and ram plate.
- AI profile: `berserker` — Aggressive / Foolhardy, caution 0s, detect 26 m, Dynamic, pick Weighted, global cooldown 0.5s, flee at HP never.
- Combat actions: block: off · dodge: 8% / 5s lateral · strafe: 20% / 4s · switchTarget: off · randomCombatMovement: 35% / 2.5s r=3m.
- Band ranges: close 0–3.2 m, mid 3.2–8 m, far 8–20 m.
- Phases: HP ≤ 50% → pickType -> Ordered; attackCooldown x0.75; damage x1.15.
- Loop bands: close [breach-blast, double-barrel, ram-plate, stock-slam, breach-guard, total-breach]; mid [door-kick, charge-breach, scatter-sweep, shock-slug]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `breach-blast` | Breach Blast | ranged | close | 9/4/12 | 0.3 | 6 | 35 | 20 | 1.5 | Bullet Projectile | shotgun | weight 1.2 |
| 2 | `double-barrel` | Double Barrel | burst | close | 11/8/14 | 0.37 | 6.5 | 35 | 10 | 1.9 | Bullet Projectile | shotgun | weight 0.7 |
| 3 | `ram-plate` | Ram Plate | heavy | close | 12/5/14 | 0.4 | 2.6 | 50 | 14 | 1.1 | Melee Damage | shield | weight 0.8 |
| 4 | `stock-slam` | Stock Slam | heavy | close | 14/6/16 | 0.47 | 2.7 | 45 | 16 | 1.3 | Melee Damage | shotgun | weight 0.8 |
| 5 | `door-kick` | Door Kick | heavy | mid | 12/5/14 | 0.4 | 3.4 | 35 | 14 | 1.1 | Melee Damage | footR | weight 0.8 |
| 6 | `charge-breach` | Charge Breach | dash | mid | 14/12/17 | 0.47 | 5.4 | 30 | 16 | 3 | Melee Damage | shoulder | root motion; weight 0.7 |
| 7 | `scatter-sweep` | Scatter Sweep | ranged | mid | 11/5/14 | 0.37 | 8 | 50 | 18 | 2.6 | Bullet Projectile | shotgun | weight 1.2 |
| 8 | `breach-guard` | Breach Guard | counter | close | 6/5/16 | 0.2 | 2.7 | 70 | 15 | 3 | Melee Damage | shield | trigger onHit; weight 0.5 |
| 9 | `shock-slug` | Shock Slug | ranged | mid | 12/5/15 | 0.4 | 10 | 15 | 20 | 3.4 | Rocket Projectile | shotgun | weight 1.2 |
| 10 | `total-breach` | Total Breach | finisher | close | 26/12/26 | 0.87 | 3.3 | 60 | 43 | 14.5 | Bullet Projectile | shotgun | targetHpBelow35; weight 0.2 |

### Source: Truebones Motion (`truebones`)

#### 43 · Lopehound — Quadruped hunter (`lopehound`)

- Frame: quadruped, 2.9 m tall, 9 t, 11 m/s, armor 30. Weapons: jaw pincers, back harpoon.
- Design: Four-legged hunter with pincer jaws and a harpoon pod on its back.
- Mocap use: Truebones quadruped run, pounce and bite clips retargeted to a low four-legged frame.
- AI profile: `assassin` — Cautious / Brave, caution 0.4s, detect 32 m, Dynamic, pick Weighted, global cooldown 0.35s, flee at HP 18%.
- Combat actions: block: 5% / 6s, dur 1.2s · dodge: 55% / 2.5s lateral · strafe: 90% / 1.2s · switchTarget: 50% / 4s · randomCombatMovement: 70% / 1.5s r=6m.
- Band ranges: close 0–3 m, mid 3–9 m, far 9–30 m.
- Loop bands: close [jaw-snap, claw-swipe, tail-sweep, savage-bite, crawl-guard, alpha-rip]; mid [pounce, leap-rake, harpoon-drag]; far [back-harpoon].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `jaw-snap` | Jaw Snap | light | close | 6/4/9 | 0.2 | 2.1 | 50 | 7 | 0.3 | Melee Damage | jaw | weight 1.5 |
| 2 | `pounce` | Pounce | dash | mid | 9/9/13 | 0.3 | 6 | 30 | 13 | 2.2 | Melee Damage | body | root motion; weight 0.7 |
| 3 | `claw-swipe` | Claw Swipe | light | close | 7/4/10 | 0.23 | 2.2 | 60 | 8 | 0.4 | Melee Damage | clawR | weight 1.5 |
| 4 | `tail-sweep` | Tail Sweep | heavy | close | 12/6/14 | 0.4 | 2.8 | 150 | 15 | 1.3 | Melee Damage | tail | weight 0.8 |
| 5 | `back-harpoon` | Back Harpoon | ranged | far | 10/4/12 | 0.33 | 22 | 8 | 11 | 0.8 | Bullet Projectile | harpoon | weight 1.2 |
| 6 | `savage-bite` | Savage Bite | heavy | close | 13/5/15 | 0.43 | 2.3 | 35 | 17 | 1.1 | Melee Damage | jaw | weight 0.8 |
| 7 | `crawl-guard` | Crawl Guard | counter | close | 5/4/14 | 0.17 | 2.3 | 70 | 13 | 2.3 | Melee Damage | clawL | trigger onDodge; weight 0.5 |
| 8 | `leap-rake` | Leap Rake | heavy | mid | 12/7/15 | 0.4 | 3.8 | 50 | 16 | 1.4 | Melee Damage | clawL | root motion; weight 0.8 |
| 9 | `harpoon-drag` | Harpoon Drag | special | mid | 13/9/16 | 0.43 | 8 | 20 | 12 | 4.6 | Grab | harpoon | weight 0.4 |
| 10 | `alpha-rip` | Alpha Rip | finisher | close | 22/10/24 | 0.73 | 2.6 | 60 | 35 | 11 | AOE | jaw | targetHpBelow35; weight 0.2 |

#### 44 · Iron Monk — Staff master (`iron-monk`)

- Frame: biped, 3.8 m tall, 8.2 t, 9 m/s, armor 28. Weapons: iron staff, palm plates.
- Design: Calm staff master with a heavy iron staff and open-palm strike plates.
- Mocap use: Truebones kung-fu staff and palm clips retargeted to an iron staff and palm plates.
- AI profile: `sentinel` — Cautious / Brave, caution 1.25s, detect 28 m, Stationary, pick Ordered, global cooldown 0.7s, flee at HP 10%.
- Combat actions: block: 65% / 3s, dur 1.4s · dodge: 10% / 5s lateral · strafe: 20% / 3s · switchTarget: off · randomCombatMovement: 15% / 4s r=1.5m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–26 m.
- Phases: HP ≤ 30% → counter weight x2; attackCooldown x0.8.
- Loop bands: close [palm-strike, monk-guard, spinning-staff, pressure-point, iron-palm]; mid [staff-tap, sweep-circle, crane-kick, staff-vault, silent-bell]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `staff-tap` | Staff Tap | light | mid | 7/4/9 | 0.23 | 3.5 | 20 | 7 | 0.4 | Melee Damage | staff | weight 1.5 |
| 2 | `palm-strike` | Palm Strike | light | close | 8/4/10 | 0.27 | 2.4 | 45 | 8 | 0.4 | Melee Damage | palmR | weight 1.5 |
| 3 | `sweep-circle` | Sweep Circle | heavy | mid | 14/8/17 | 0.47 | 3.7 | 150 | 17 | 1.4 | Melee Damage | staff | weight 0.8 |
| 4 | `monk-guard` | Monk Guard | counter | close | 5/5/15 | 0.17 | 2.5 | 85 | 14 | 2.4 | Melee Damage | palmL | trigger onBlock; weight 0.5 |
| 5 | `spinning-staff` | Spinning Staff | heavy | close | 16/8/19 | 0.53 | 3 | 160 | 19 | 1.6 | Melee Damage | staff | weight 0.8 |
| 6 | `crane-kick` | Crane Kick | heavy | mid | 13/6/15 | 0.43 | 3.5 | 45 | 15 | 1.2 | Melee Damage | footL | weight 0.8 |
| 7 | `pressure-point` | Pressure Point | light | close | 7/4/9 | 0.23 | 2.3 | 35 | 9 | 0.4 | Melee Damage | palmL | combo → palm-strike; weight 1.5 |
| 8 | `iron-palm` | Iron Palm | special | close | 14/10/18 | 0.47 | 2.8 | 360 | 18 | 5.1 | AOE | palmR | weight 0.4 |
| 9 | `staff-vault` | Staff Vault | dash | mid | 11/9/14 | 0.37 | 5 | 30 | 13 | 2.4 | Melee Damage | staff | root motion; weight 0.7 |
| 10 | `silent-bell` | Silent Bell | finisher | mid | 24/10/24 | 0.8 | 4 | 70 | 37 | 12 | AOE | staff | targetHpBelow35; weight 0.2 |

### Source: Human3.6M (`h36m`)

#### 45 · Greeter — Pose-master sentinel (`greeter`)

- Frame: biped, 3.7 m tall, 8.5 t, 7.5 m/s, armor 32. Weapons: signal shield, palm cannon.
- Design: Formal sentinel that greets intruders with a raised palm, then a palm cannon shot.
- Mocap use: Human3.6M greeting, posing, waiting and walking clips retargeted to a signal shield and palm cannon.
- AI profile: `sentinel` — Cautious / Brave, caution 1.5s, detect 28 m, Stationary, pick Ordered, global cooldown 0.7s, flee at HP 10%.
- Combat actions: block: 65% / 3s, dur 1.4s · dodge: 10% / 5s lateral · strafe: 20% / 3s · switchTarget: off · randomCombatMovement: 15% / 4s r=1.5m.
- Band ranges: close 0–3.1 m, mid 3.1–8 m, far 8–26 m.
- Phases: HP ≤ 30% → counter weight x2; attackCooldown x0.8.
- Loop bands: close [welcome-jab, signal-backhand, shield-greet, pose-guard, beacon-flash, gesture-combo, closing-statement]; mid [polite-shot, wave-sweep, escort-push]; far [].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `welcome-jab` | Welcome Jab | light | close | 7/4/9 | 0.23 | 2.4 | 45 | 7 | 0.4 | Melee Damage | palmR | weight 1.5 |
| 2 | `signal-backhand` | Signal Backhand | light | close | 8/5/10 | 0.27 | 2.4 | 60 | 8 | 0.4 | Melee Damage | palmL | weight 1.5 |
| 3 | `shield-greet` | Shield Greet | heavy | close | 12/5/14 | 0.4 | 2.6 | 50 | 13 | 1.1 | Melee Damage | shield | weight 0.8 |
| 4 | `polite-shot` | Polite Shot | ranged | mid | 9/4/11 | 0.3 | 10 | 8 | 9 | 0.6 | Bullet Projectile | palmCannon | weight 1.2 |
| 5 | `wave-sweep` | Wave Sweep | heavy | mid | 14/7/16 | 0.47 | 3.4 | 120 | 16 | 1.3 | Melee Damage | armR | weight 0.8 |
| 6 | `pose-guard` | Pose Guard | counter | close | 5/4/14 | 0.17 | 2.5 | 85 | 14 | 2.3 | Melee Damage | shield | trigger onBlock; weight 0.5 |
| 7 | `escort-push` | Escort Push | dash | mid | 11/9/14 | 0.37 | 4.9 | 30 | 12 | 2.4 | Melee Damage | shield | root motion; weight 0.7 |
| 8 | `beacon-flash` | Beacon Flash | special | close | 13/10/17 | 0.43 | 3 | 360 | 13 | 5.2 | Shield | shield | weight 0.4 |
| 9 | `gesture-combo` | Gesture Combo | light | close | 7/5/9 | 0.23 | 2.4 | 50 | 8 | 0.4 | Melee Damage | palmL | combo → welcome-jab; weight 1.5 |
| 10 | `closing-statement` | Closing Statement | finisher | close | 24/12/24 | 0.8 | 2.9 | 80 | 36 | 11.8 | AOE | palmCannon | targetHpBelow35; weight 0.2 |

#### 46 · Anchorite — Deployable turret (`anchorite`)

- Frame: biped, 4 m tall, 12.5 t, 5.5 m/s, armor 36. Weapons: mortar pods, gyro stabilizer.
- Design: Heavy emplacement frame that locks its legs like a chair and becomes a mortar battery.
- Mocap use: Human3.6M sitting, standing and waiting clips retargeted to a planted mortar pod frame.
- AI profile: `artillery` — Passive / Brave, caution 1s, detect 36 m, Stationary, pick Ordered, global cooldown 1s, flee at HP never.
- Combat actions: block: off · dodge: off · strafe: off · switchTarget: 25% / 8s · randomCombatMovement: off.
- Band ranges: close 0–3.2 m, mid 3.2–12 m, far 12–40 m.
- Loop bands: close [gyro-kick, pod-slam, raised-guard, overpressure]; mid [turret-sweep, satellite-drop]; far [deploy-shot, anchored-burst, arc-mortar, full-battery].

| # | Loop key | Name | Kind | Band | W/A/R fr | Hit s | Reach m | Arc° | Dmg | CD s | Ability | Target | Notes |
| ---: | --- | --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | --- | --- | --- |
| 1 | `deploy-shot` | Deploy Shot | ranged | far | 12/4/14 | 0.4 | 28 | 6 | 12 | 0.8 | Bullet Projectile | pod | weight 1.2 |
| 2 | `anchored-burst` | Anchored Burst | burst | far | 16/14/18 | 0.53 | 24 | 15 | 6 | 1.9 | Bullet Projectile | pod | weight 0.7 |
| 3 | `arc-mortar` | Arc Mortar | aoe | far | 20/8/24 | 0.67 | 30 | 100 | 24 | 5.2 | Rocket Projectile | mortar | weight 0.5 |
| 4 | `turret-sweep` | Turret Sweep | burst | mid | 14/14/18 | 0.47 | 10 | 40 | 5 | 1.7 | Bullet Projectile | pod | weight 0.7 |
| 5 | `gyro-kick` | Gyro Kick | heavy | close | 14/5/16 | 0.47 | 2.8 | 40 | 15 | 1.3 | Melee Damage | footR | weight 0.8 |
| 6 | `pod-slam` | Pod Slam | heavy | close | 17/6/19 | 0.57 | 2.9 | 50 | 19 | 1.5 | Melee Damage | pod | weight 0.8 |
| 7 | `raised-guard` | Raised Guard | counter | close | 6/5/16 | 0.2 | 2.8 | 80 | 15 | 3 | Melee Damage | core | trigger onHit; weight 0.5 |
| 8 | `satellite-drop` | Satellite Drop | aoe | mid | 18/8/22 | 0.6 | 8 | 120 | 21 | 5 | Rocket Projectile | mortar | weight 0.5 |
| 9 | `overpressure` | Overpressure | special | close | 18/10/22 | 0.6 | 5.5 | 360 | 22 | 6 | AOE | core | weight 0.4 |
| 10 | `full-battery` | Full Battery | finisher | far | 30/10/30 | 1 | 34 | 60 | 45 | 15 | Rocket Projectile | pod | targetHpBelow35; weight 0.2 |

## Validation

Run from the repo root:

```
node -e "import('./mech-roster-40.mjs').then(m => console.log(m.validateRoster()))"
```

The validator checks: 20 unique sources, 46 unique mechs, at least 2 mechs per source, 10 unique attack loops per mech, valid kind/band/timing/ability/event/hitbox fields, finisher conditions, counter triggers, combo targets, clip id format, every AI loop config (behavior, confidence, pick type, cooldowns, band ranges, 5 combat actions, phase list, attack order, band buckets), and the 6 light runners (2 legs, reverse-bent or extra-joint legs, no arms, light height/mass/armor, 12+ m/s, at least 4 leg-kick attack loops, both leg style families present).
