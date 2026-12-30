- Unity 6 or 2022 LTS, 3D template. Build every object from Unity primitive cubes and capsules. Use no final art, no animation, and no terrain.
- One material per role: floor grey, player blue, rival red, junk yellow, crusher orange, scavenger green, cover dark grey.
- Part tier colors: Common grey, Uncommon green, Rare blue, Epic purple.
- Three scenes: Garage, Arena, Junkyard. One `GameState` object holds the save and carries it across scenes.
- Save file: JSON at `Application.persistentDataPath/save.json`. Write on every change. Load on boot. If the file is bad, start a new save.
- Save version: the save has a version field, `saveVersion: 1`. A save with a missing or unknown version starts a new save.
- `PartDefinition` ScriptableObject fields: id, name, slot, tier, rating, damage, fire rate, range, heat per shot.
- UI: TextMeshPro. Input: the Input System package. Lock the cursor in the Arena and Junkyard scenes. Esc unlocks it.
- Pause menu: Esc opens it in the Garage, Arena, Junkyard, and Raid. It shows Resume, Restart (runs only), Main menu, and Quit. Quit follows the quit rule in section 8.
- Test keys, allowed in Steps 1–3 only: F1 adds one Uncommon part. F2 adds 100 scrap. F3 adds 1 fuel cell. F4 sets rival HP to 50 (Arena). F5 sets the clock to 10 s (Arena). F6 makes you take no damage (Arena) or sets the run clock to 8 s (Junkyard).

---

### Step 1 — Parts and the garage

**Goal:** one box mech built from 6 parts, with a rating that changes when parts change, saved to disk.

**What to build**

1. **Slots and tiers.** A slot list: Chassis, Core, Legs, Arms, WeaponL, WeaponR. A tier list: Common, Uncommon, Rare, Epic.
2. **Part assets.** Make 24 `PartDefinition` assets: Chassis, Core, Legs, and Arms at 4 tiers each, plus two weapons (Machine Gun, Scatter Cannon) at 4 tiers each. No other weapon families yet.
3. **Stat rules.** A mech reads its health from the chassis, energy from the core, speed from the legs, and punch damage from the arms. Weapon damage is the base value times the tier multiplier. Rating is the sum of the 6 part ratings.
4. **Box mech.** Build a mech from 6 cubes in the Garage scene: chassis 2 × 1.5 × 1.5 on two leg boxes 0.4 × 1.5 × 0.4, two arm boxes 0.4 × 0.8 × 0.4 on the sides, a core cube 0.6 on top, and one weapon box 0.3 × 0.3 × 1.5 on each arm. Tint each box by its part tier. Rebuild the boxes each time a part changes.
5. **Garage screen.** Camera at (0, 3, −8) looks at the mech. Show the rating, scrap, fuel cells, and repair kits. Show 6 slot buttons. Click a slot to list owned parts for that slot. Click a part to equip it. Show two league buttons that are not wired yet: Junkyard Bouts and Circuit.
6. **Stash and save.** Store owned parts, equipped parts, scrap, fuel cells, repair kits, and a wrecked flag. Save on every change. Add a New Game button.
7. **Starter save.** All 6 Common parts equipped (Chassis, Core, Legs, Arms, Machine Gun, Scatter Cannon). Rating 12. 2 fuel cells. 0 scrap. 0 repair kits. Not wrecked.

**Numbers**

| Tier | Rating | Health (chassis) | Energy (core) | Speed (legs) | Punch (arms) | Weapon damage |
|---|---|---|---|---|---|---|
| Common | 2 | 1,000 | 60 | 5 m/s | 40 | ×1.0 |
| Uncommon | 3 | 1,250 | 80 | 6 m/s | 60 | ×1.2 |
| Rare | 5 | 1,600 | 110 | 7 m/s | 90 | ×1.45 |
| Epic | 8 | 2,000 | 150 | 8 m/s | 130 | ×1.8 |

- Base weapon damage: Machine Gun 12 per shot. Scatter Cannon 18 per pellet, 5 pellets.
- Rating = sum of 6 parts. Starter: 6 × 2 = 12. All Uncommon: 18. All Rare: 30. All Epic: 48.

**How to test**

1. Start a new game. Check: 6 Common boxes show, rating is 12, fuel is 2.
2. Open the WeaponL slot list. Check: only Machine Gun and Scatter Cannon parts appear, not a chassis.
3. Press F1 to add an Uncommon part. Equip it in its matching slot. Check: rating rises by 1 (Common 2 → Uncommon 3), the box turns green, and the stat changes.
4. Press F1 until you own 6 Uncommon parts. Equip all six. Check: rating is 18.
5. Exit Play and enter Play again. Check: parts, equipped slots, and rating are the same as before.
6. Press New Game. Check: back to the starter mech, rating 12, 2 fuel cells, 0 scrap.

---

### Step 2 — One Junkyard Bouts arena fight

**Goal:** one 1v1 fight against Rustfang in the Junkyard Bouts league. It must have a win, a loss, a draw, a prize, and a repair cost.

**What to build**

1. **Arena boxes.** Floor 80 × 1 × 80 at y = −0.5. Four pillars 4 × 8 × 4 at (±15, 4, ±15). Two catwalks 12 × 0.5 × 5 at y = 5, x = ±30, each with a ramp 14 long tilted to reach 5 m. Boundary walls 2 m high. Spawns at (−28, 1.7, 0) for the player and (28, 1.7, 0) for Rustfang. One directional light.
2. **Player mech.** Blue boxes on a CharacterController: radius 1.2, height 3. Third-person camera that orbits with the mouse. The mech turns to the camera yaw. Shots start from the camera center and hit the first thing under the crosshair. WASD moves relative to the camera.
3. **Controls.** WASD move, mouse aim, LMB fires Weapon L, RMB fires Weapon R, E punches, Space jumps, Left Shift dashes. No overdrive in Phase A.
4. **Movement.** Move speed comes from the legs. Jump is 8 m/s up with gravity −20 m/s² and costs 15 energy. Dash covers 8 m in 0.2 s, costs 20 energy, and has a 1.2 s cooldown. Energy regenerates 10 per second after 1.5 s without a dash or jump.
5. **Weapons.** Both are hitscan rays with no ammo. Draw each ray as a thin line for 0.05 s. A shot can only hit the other mech.
   - Machine Gun: 12 damage, 8 shots per second, 25 m, 3° spread, 3 heat per shot.
   - Scatter Cannon: 5 rays × 18 damage, 0.8 shots per second, 15 m, 10° cone, 22 heat per shot.
6. **Heat.** One heat value per gun. Cool 10 per second after 1.2 s without firing. At 100 the gun locks and OVERHEAT shows. It unlocks at 40, cooling at 20 per second while locked, so a full lock lasts 3 s.
7. **Punch.** 4 m range, 40 damage (Common arms), 1.5 s cooldown, pushes the target 3 m.
8. **Rustfang.** Red boxes, all Common, Brawler, Junkyard Bouts skill. HP 1,000, speed 5 m/s. Same Machine Gun, Scatter Cannon, and punch as the player. Every 0.2 s it picks an action: run at the player when farther than 4 m. Fire the Scatter Cannon at 15 m or less. Fire the Machine Gun at 25 m or less. Punch at 4 m or less when ready. It needs line of sight to fire. Start its firing 0.8 s after the fight begins. Add ±8° aim error to each shot. It never strafes, never dodges, never uses cover, and stops firing only on overheat.
9. **Match rules.** 3:00 clock. A mech at 0 HP loses. At 0:00 the higher health percent wins. Equal health is a draw. No healing. At 0 HP the mech is wrecked.
10. **Entry and result.** The Garage «Junkyard Bouts» button needs 1 fuel cell and an unwrecked mech. Take the fuel when the Arena loads. Win: roll 150–300 scrap and 1 part (60% Common, 40% Uncommon, random slot). No blueprints in Phase A. Lose: set wrecked, no prize. Draw: no prize, no wreck. After a 3 s result screen, return to the Garage.
11. **HUD.** Player HP bar, rival HP bar, clock, one heat bar per gun, energy bar, and labels for OVERHEAT, WIN, LOSE, and DRAW.

**How to test**

1. Entry. Click Junkyard Bouts: fuel drops by 1 and the Arena loads. With 0 fuel the button says «Need 1 fuel cell». With a wrecked mech it says «Mech is wrecked».
2. Movement. Time a 25 m walk at 5 m/s (about 5 s). Jump onto a 1.5 m box (jump height is 1.6 m, so a 2 m box is too high). Dash and check: about 8 m covered, energy 60 → 40. Energy at 0 blocks dash and jump. Regen starts 1.5 s after the last action.
3. Machine Gun heat. Hold LMB and count shots. The 34th shot (about 4.25 s) locks the gun. OVERHEAT shows. LMB does nothing. RMB still fires. The gun unlocks 3 s later at 40 heat.
4. Range. At 5 m all 5 scatter pellets can land (90 damage). At 20 m a scatter shot does 0 damage.
5. Punch. At 4 m it deals 40 and pushes Rustfang about 3 m. A second press within 1.5 s does nothing.
6. Rival. Rustfang runs straight in. It opens fire at 25 m, at 15 m, and punches at 4 m. A pillar between you stops its fire. It keeps firing until a gun overheats.
7. Win. Press F4 (rival HP 50) and kill it. Check: WIN screen, +150–300 scrap, +1 part in the stash, fuel stays spent, not wrecked.
8. Lose. Let Rustfang kill you (F6 off). Check: LOSE screen, wrecked, no prize, and the Garage blocks the arena. Pay 60 scrap: wrecked clears and scrap drops by 60.
9. Draw. Press F5 (clock 10 s) with both at full HP. Check: DRAW, no prize, no wreck. Then run the clock down with the player at higher HP: the player wins.
10. Play two full fights with no hook keys. Check: the fight can be won and lost fairly.

---

### Step 3 — The junkyard run

**Goal:** one 10-minute first-person salvage run with junk nodes, the crusher, scavengers, the exit truck, and a payout into the stash.

**What to build**

1. **Junkyard boxes.** Ground 170 × 1 × 40 with outer walls. The gate and truck sit at x = 0. Six sections at x = 10, 35, 60, 85, 110, 135. Each section has a colored floor pad and a number sign. Sections 1–3 are common, 4–5 are deep, 6 is the wreck section.
2. **Player on foot.** Blue capsule on a CharacterController: radius 0.4, height 1.8, eye height 1.6. First-person camera. WASD moves, mouse looks, Space jumps. Health 100. Placeholder pistol: LMB, 20 damage, 2 shots per second, 30 m, no ammo limit. No sprint, no reload.
3. **Junk nodes.** 8 per section, each a 1.4 × 1 × 1.4 yellow box on the section pad. In section 6, one wreck node is a 3 × 2 × 3 orange box, plus 7 deep nodes. All nodes are rebuilt each run.
4. **Salvage.** Look at a node and hold F for 2.5 s with a progress bar. Releasing F or moving more than 0.5 m cancels it. A node fills 2 carry slots. The wreck node fills 4. The box disappears when taken. If free slots are too few, show «Bag full» and take nothing.
5. **Carry.** 8 slots. Show 8 slot pips on the HUD.
6. **Node rolls.** Roll when the node is salvaged. Card results become +50 scrap in Phase A because cards do not exist yet.
7. **Scavengers.** 2 green capsules per section in sections 3–6 (8 in total). HP 60, speed 3 m/s. They run straight at the player. At 2 m they hit for 10 damage once per second. Three pistol hits kill one. At 0 player HP the haul is lost and the Garage loads.
8. **Crusher.** One orange box 8 × 6 × 8 that hovers at y = 10 over the active section and slams down. It moves through sections 1 → 6 in order, then repeats. Each section takes 90 s: 10 s of horn and flashing light, then a 3 s slam. If the player is on that section pad at the slam, the run ends and the haul is lost. Scavengers are not hurt.
9. **Timer and exit.** A 10:00 run clock. Show a 60 s warning on the HUD. At 10:00 the gate closes and the haul is lost. The exit is a 4 × 4 × 4 trigger at the truck. Stay in it and hold 5 s with a progress bar. Leaving resets the hold. On finish, the Garage loads with a payout summary.
10. **Payout.** Each taken node is converted by its rolled result. Add scrap, fuel cells, repair kits, and parts to the stash. Clear the bag.

**Numbers**

| Node | Rolls |
|---|---|
| Common (sections 1–3) | 100–200 scrap 55%, Common part 20%, 1 fuel cell 20%, +50 scrap 5% (card slot) |
| Deep (sections 4–5) | 200–350 scrap 45%, Uncommon part 20%, 1 fuel cell 25%, repair kit 5%, +50 scrap 5% (card slot) |
| Wreck (section 6) | 300–500 scrap 37%, Uncommon part 35%, Rare part 8%, 2 fuel cells 20% |

- Slots: 8. Common and deep node: 2 slots. Wreck node: 4 slots.
- Salvage time: 2.5 s. Truck hold: 5 s. Run: 10:00.
- Crusher: 90 s per section, 10 s warning, 3 s slam.
- Scavenger: 60 HP, 3 m/s, 10 damage per second at 2 m. Pistol: 20 damage, 2 per second.

**How to test**

1. Hold F on a node. Release at 1 s: the node stays and no slot fills. Hold to 2.5 s: the node vanishes and 2 slots fill.
2. Take 4 common nodes (8/8 slots). Try a fifth: «Bag full», no pickup.
3. Exit by truck. Check: the summary matches the rolled results, the stash rises by the same amounts, and on the next run the nodes are back.
4. Crusher. Stand on section 1 when the horn starts and stay: the run ends at the slam and the haul is lost. Repeat and step into section 2 before the slam: you are safe. Check: slams on one section come 90 s apart.
5. Scavenger. Stand still next to one: 10 HP per second. Kill one with 3 pistol shots. Let HP reach 0: haul lost, Garage loads.
6. Truck. Step out at 3 s of the hold: the progress bar resets. Hold 5 s: payout.
7. Clock. Press F6 (clock 8 s). Check: the 60 s warning shows, then the gate closes and the haul is lost.
8. Economy check. A run with 4 common nodes fills 8 slots and gives about 340 scrap on average (up to 800) and about 0.8 fuel cells on average. A run with 4 deep nodes gives about 505 scrap and 1.0 fuel cell on average (target 0.8–1.2 fuel cells). One run must cover a 60 scrap repair and still make progress.

---

### Step 4 — Loop closure

**Goal:** one closed, saved loop with no cheat keys: junkyard → scrap, fuel, parts → bench or repairs → arena → prize → rating gate → junkyard.

