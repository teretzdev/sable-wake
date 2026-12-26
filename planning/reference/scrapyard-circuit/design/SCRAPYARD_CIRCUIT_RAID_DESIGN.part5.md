**What to build**

1. **Fuel entry.** The arena takes 1 fuel cell when the fight loads. Refunds do not exist.
2. **Wreck and repair.** While wrecked, the arena button is blocked. Add a «Repair: 60 scrap» button. It uses 1 repair kit if you hold one. Otherwise it takes 60 scrap. It then clears the wrecked flag.
3. **Part bench.** A placeholder for crafting and traders. «Part bench: 200 scrap». Pick a slot and get 1 Uncommon part for that slot. Disabled when scrap is under 200.
4. **League gate.** Show both leagues. Junkyard Bouts needs rating 0 and is playable. Circuit needs rating 18: show LOCKED under 18, then OPEN but «Not in prototype» at 18 or more. Read the gate from the mech rating.
5. **Garage main screen.** Box mech, rating, scrap, fuel cells, repair kits, three buttons: «Junkyard run», «Junkyard Bouts (1 fuel)», and «Part bench (200 scrap)». The repair button shows only when wrecked.
6. **Save.** Persist equipped parts, stash parts, scrap, fuel cells, repair kits, and the wrecked flag on every change. Load on boot. Add New Game.
7. **Remove the test keys.** Delete F1–F6 and every cheat button. The game must work without them.

**Numbers**

- Starter: rating 12, 2 fuel cells, 0 scrap, 0 repair kits, not wrecked.
- Costs: arena entry 1 fuel cell. Repair 60 scrap or 1 kit. Bench 200 scrap for 1 Uncommon part.
- Prizes: win in Junkyard Bouts gives 150–300 scrap and 1 part (60% Common, 40% Uncommon, random slot). No refunds. Lose and draw give nothing.
- Rating steps: each Common → Uncommon swap adds 1. Circuit opens at 18 (all six Uncommon).
- Fuel income: a good run gives 0.8–1.2 fuel cells, so the loop does not stall.

**How to test (the Phase A gate)**

Start a new save. Use no debug keys.

1. **Cycle 1 — earn and lose.** Run the junkyard. Take a mix of common and deep nodes. Exit by truck. Check the summary. Then start Junkyard Bouts and lose on purpose. Check: fuel −1, wrecked, arena blocked. Repair: check scrap −60, or one kit used, and wrecked cleared.
2. **Cycle 2 — climb.** Run the junkyard again. Buy 1 Uncommon part at the bench for a slot you own at Common. Check: scrap −200 and rating +1. Win a fight. Check: +150–300 scrap, +1 part, no fuel refund, not wrecked.
3. **Cycle 3 — prove.** Win twice more on fuel from the junkyard. Buy parts until the rating is 18. Check: Circuit flips from LOCKED to OPEN.
4. **No soft lock.** Set the save to 0 scrap, 0 fuel, and wrecked. Check: the junkyard is still open, the truck still pays out, and you can earn scrap, fuel, and a repair again.
5. **Save and reload.** Exit Play and re-enter. Check: rating, stash, scrap, fuel, kits, and wrecked flag match the last state. Break the file with the wrong text by hand. Check: the game starts a new save and does not crash.
6. **Gate.** One full sitting from New Game to Circuit OPEN, with wins and losses, no cheat commands, no blocked state.

### Phase B — The raid layer

Phase B adds the raid loop to the Phase A spine. It uses boxes only, one map (Mecha Depot), and the same on-foot controls, save file, and stash from Phase A.

**Setup common to Phase B**

- New scene: Raid_MechaDepot, built from boxes. Reuse from Phase A: first-person controller, placeholder pistol, health, stash, save file, scavenger logic, and HUD text.
- New stash items: key cards and carried loot. Add an «in hand» state for items you bring into a raid.
- Debug keys for Steps 5–9 only. F7 adds 1 of each card type in the Garage. F8 sets the raid clock to 14:50. F9 sets the raid clock to 17:50. F10 runs 100 room rolls into the log. F11 rolls the primary vault table 100 times into the log. A debug Leave button in the pause menu ends a raid with no loss and no gain. Remove all of them at the end of Step 9.
- Two prototype loot rules, until Phase C: personal weapons and gear are named placeholder items that go to the stash and cannot be used yet. A blueprint roll becomes an Epic mech part.
- Raid entry: Garage button «Raid: Mecha Depot (1 fuel cell)». Blocked when the mech is wrecked or fuel is short. Take the fuel when the raid loads. The mech stays in the Garage during the raid.

---

### Step 5 — The map, room spots, and the mission-start roll

**Goal:** a 90 × 90 m box map where every raid rolls its rooms into 12 tagged spots, with a briefing before the clock starts.

**What to build**

1. **Map.** Floor 90 × 90 m, outer walls 4 m high, a few cover boxes. Player spawn at the south edge. 12 candidate spots at least 15 m apart. Each spot is a box room 8 × 4 × 8 with one door and a spot number.
2. **Room spot component.** Fields: spot number, zone name, and allowed room types. Vault: all 12 spots. Armory: 8 spots. Motor pool: 6 spots. Side room: all 12 spots.
3. **Mission manager roll at raid start.**
   - 1 primary vault spot (vault spot).
   - 1 secondary vault spot (a different vault spot, at least 40 m from the primary).
   - 1–2 armory spots: 50% for 1, 50% for 2.
   - 1–2 motor pool spots: 50% for 1, 50% for 2.
   - 2–4 side room spots: equal odds of 2, 3, or 4.
   - No spot twice. Each picked spot gets its room type. Log the result: spot numbers and types.
4. **Briefing panel at raid load.** Lists the room types in this raid, for example «1 primary vault, 1 secondary vault, 2 armories, 1 motor pool, 3 side rooms». Not the spots. A Continue button starts the clock.
5. **Side rooms.** Open doorway, no lock. A loot container inside (Step 8).
6. **Raiders.** 6 red capsules with the Phase A scavenger logic: 60 HP, 3 m/s, 10 damage per second at 2 m. Put 12 candidate spawn points around the map, at least 5 m clear of rooms and cover. At raid start, after the vault roll, spawn the 6 raiders at the 6 candidate points farthest from the primary vault door. The nearest must be at least 50 m from that door. They stay out of rooms for now.

**Numbers**

- Map 90 × 90 m. 12 spots, at least 15 m apart. Vault spots: 12. Armory spots: 8. Motor pool spots: 6. Side room spots: 12.
- Roll: 1 primary vault, 1 secondary vault (40 m apart or more), 1–2 armories, 1–2 motor pools, 2–4 side rooms. 6–10 rooms out of 12 spots.
- Raider spawns: 12 candidate points. After the vault roll, use the 6 farthest from the primary vault door. The nearest spawn is at least 50 m from the door.
- Raid clock 18:00. Paused during the briefing. Different roll seed each raid.
- F10: 100 rolls.

**How to test**

1. Start a raid. Check: the briefing lists the room types, the clock waits at 18:00, and Continue starts it.
2. Compare the logged roll with the map: exactly 1 primary and 1 secondary vault, at least 40 m apart, 1–2 armories, 1–2 motor pools, 2–4 side rooms, no spot used twice.
3. Press F10. Check: all 100 rolls pass the rules, all 12 spots appear as vaults across the roll set, and no vault pair starts under 40 m apart.
4. Run 5 raids. Check: vault spots and room types change between raids. The briefing never names a spot.
5. Walk within 20 m of a side room. Check: its icon appears on the map. All other rooms stay off the map.
6. Set the same seed on two raids: identical rooms. Set different seeds: different rooms.
7. Raider spawns. Run 5 raids. Check: all 6 raiders stand at candidate points, the nearest spawn is at least 50 m from the primary vault door, and the spawns move when the vault spot changes. Log the nearest distance.

---

### Step 6 — Locked doors, key cards, and the map

**Goal:** four door types with hold-to-open, one-use cards, a bring-in card picker in the Garage, and door pings on the map.

**What to build**

1. **Card items.** 4 types, 1 slot each: Primary Vault Card, Secondary Vault Card, Armory Card, Motor Pool Card. Stored in the stash.
2. **Garage card picker.** «Bring cards: up to 2». Pick from owned cards. Picked cards move from the stash to «in hand» for the next raid.
3. **Doors.** A door box 3 × 3 × 0.4 on each room. Fields: required card type and hold time: Primary vault 20 s, Secondary vault 5 s, Armory 8 s, Motor pool 15 s.
   - Look at the door: shows «Needs [card name]» or «Hold F to open».
   - Hold F to fill a progress bar. Release F: progress resets.
   - No matching card: holding F does nothing and «Need [card name]» shows.
   - On finish: use 1 matching card, open the door in 0.5 s, and leave it open for the raid.
4. **Map overlay on M.** 90 × 90 outline, square for each known spot, player arrow.
   - Pings: a carried card pings every matching door. A card found in a raid pings on pickup. A used card removes its ping.
   - Side rooms show within 20 m.
   - Exfil icons come in Step 9.
5. **Card pickup.** From loot containers (Step 8), or from F7 in the Garage.
6. **Debug Leave button** in the pause menu: ends the raid with no loss and no gain. Removed in Step 9.

**Numbers**

- Hold times: primary vault 20 s, secondary vault 5 s, armory 8 s, motor pool 15 s.
- 1 card per door, used at open. Bring-in cap: 2. Cards fill 1 slot.
- Ping: one icon per matching door. Two armories: both ping.
- Side room reveal: within 20 m.

**How to test**

1. Press F7 in the Garage. Bring 1 Primary Vault Card. Enter the raid and open the map: only the primary vault spot pings.
2. Walk to that door. Hold F for 15 s and release: progress resets, the door stays shut, the card is not used.
3. Hold 20 s: the card is used, the door opens, and the ping goes away.
4. Walk to the secondary vault holding only a Primary Vault Card: «Need Secondary Vault Card», holding does nothing.
5. Bring 1 Armory Card and 1 Motor Pool Card: both spots ping. Open the armory (8 s) and the motor pool (15 s). Each uses the right card and clears its ping.
6. Bring no cards: no room pings. Walk within 20 m of a side room: its icon appears.
7. Pick up a card from a container: its door pings at once.
8. Check the stash card count in the Garage after bringing cards. Leave with the debug button: unused cards return to the stash, used cards do not.

---

### Step 7 — The primary vault alarm

**Goal:** opening the primary vault fires one alarm, shows a 30 s map marker, and spawns the vault loot only at that moment.

**What to build**

1. **Alarm on door open.** Fires once per raid. Top banner for 4 s: «ALARM: Primary vault opened — [zone name]». No player name.
2. **Map marker.** Pulsing vault icon at that spot for 30 s. After 30 s the spot stays on the map with an «opened» icon.
3. **Zone names.** Give the 12 spots simple names (Crane Bay, Office, Fuel Dock, and so on). The banner uses the spot name.
4. **Vault loot timing.** Create the primary vault container at the moment the door opens, with its Step 8 roll. Not before.
5. **Alarm flag** on the room so a second alarm cannot fire.

**Numbers**

- Hold 20 s (Step 6). Banner 4 s. Map marker 30 s. 1 alarm per raid.
- Head start: raiders spawn at least 50 m from the primary vault door. 50 m takes about 17 s at 3 m/s and about 12 s at 4 m/s. The 5 m/s stopwatch walk in test 7 takes 10 s or more.
- Loot: 1 top item roll, 2 bonus rolls, 300–600 scrap (Step 8).

**How to test**

1. Start a raid with no cards. Check: no alarm fires, and the primary vault has no container before the door opens.
2. Enter with a Primary Vault Card and hold the door 20 s. At the open moment check: banner shows the spot name, marker appears on the map, and the container exists in the room. The banner has no player name.
3. Wait 30 s: the marker is gone, and the spot still shows as opened.
4. Open the secondary vault, armory, or motor pool: no banner and no marker.
5. Release at 19 s of a 20 s hold: no alarm and no container.
6. Walk back through the open vault door: no second banner.
7. Stopwatch check: walk from the primary vault door to the nearest raider spawn at 5 m/s. It must take 10 s or more (50 m or more). Log the distance and the time. Repeat on 5 rolls with the vault at different spots: every raid must pass.

---

### Step 8 — Raid loot, carry, and loot tables

**Goal:** loot containers with rolls from the vault tables, an 8-slot bag, heavy-part slow, and card pickups that ping.

**What to build**

1. **Loot items.** Reuse the 24 mech part assets from Phase A, plus: 4 key cards, 2 placeholder personal weapons (Marksman Rifle R, Plasma Cutter E), 2 placeholder gear items (Armor Plate U, Shield Belt R), fuel cells, and scrap.
2. **Bag.** 8 slots. Slot sizes below. Heavy parts slow you. Show slot pips, a speed value, and scrap on the HUD.
3. **Loot container.** Box 1 × 1 × 1. Press F to open a panel with the rolled items and scrap. Click an item to take it. If slots are free, it moves to the bag. If not, «Bag full» shows and the item stays. Scrap is taken with 0 slots. G drops the selected bag item at your feet.
4. **Vault rolls.** Use section 7.4 with the two Phase B rules: blueprint → Epic mech part. Personal weapon and gear → placeholder items. Roll once, when the container spawns.
5. **Spawn timing.** Primary and secondary vault containers at their door open. Armory, motor pool, and side room containers at raid start, inside their rooms.
6. **Placeholder room contents until Phase C.** Armory: 1 Armor Plate U, 2 Armory Cards, 50–100 scrap. Motor pool: 1 mech part (U 55%, R 40%, E 5%), 1 fuel cell, 50–150 scrap. Side room: 50–150 scrap and a 20% chance of any card.
7. **Test key F11:** roll the primary vault table 100 times and log the result counts.

