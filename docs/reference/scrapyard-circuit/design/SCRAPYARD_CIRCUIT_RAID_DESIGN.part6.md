**Numbers**

- Bag: 8 slots. Slot sizes: card 1, gear 1, fuel cell 1, arms 2, core 2, personal weapon 2, mech weapon 2 (heavy), chassis 3 (heavy), legs 3 (heavy).
- Speed: 5 m/s × 0.92 per heavy part carried. 1 heavy: 4.6 m/s. 2 heavy: 4.23 m/s. 3 heavy: 3.89 m/s.
- Primary vault: 1 top item, 2 bonus rolls, 300–600 scrap. Secondary vault: 1 main roll, 2 fill rolls, 150–300 scrap.
- Placeholder rooms: as listed above.

**How to test**

1. Open the primary vault and take the container contents. Check: the panel lists the rolled items and scrap, and each result matches a row of the table. Log the roll.
2. Press F11. Check: 100 rolls, every top-item and bonus-item chance is within 5 points of the table, and every item class shows up.
3. Take an Epic chassis: 3 slots fill and speed reads 4.6 m/s. Add legs: 4.23 m/s. Drop both with G: speed returns to 5 m/s.
4. Fill the bag to 8/8. Try one more item: «Bag full», and it stays in the container.
5. Take scrap: 0 slots used, and the scrap count rises.
6. Before the vault door opens, the container cannot be seen or used. The armory and motor pool containers exist behind their closed doors from raid start.
7. Take a card from an armory container: its door ping appears at once.
8. Check the secondary vault (1 main, 2 fill, 150–300 scrap) and the placeholder room lists.

---

### Step 9 — Exfil, death, and loss

**Goal:** three exfil types with clock rules and channel holds, clean exfil saves the haul, death or timeout loses it, unused cards return, and the debug tools are removed. All three exfil types, including the hot exfil, ship in this step.

**What to build**

1. **Exfil spots and types.** Three fixed candidate spots. Roll their types at raid start: Hot = the spot nearest the primary vault. Quiet = the spot farthest from the two vaults. Standard = the third spot. Each zone is a 6 × 6 m green floor box with a sign: CLOSED, OPEN, or LOCKED.
2. **Map icons.** Standard and quiet icons show from raid start. The hot icon shows when it opens.
3. **Clock events.** 03:00 standard opens. 12:00 hot opens if it is still locked, and «6 minutes left» shows. 15:00 standard closes. 16:00 «Last call» banner. 18:00 raid ends.
4. **Channel.** Standard 10 s, quiet 15 s, hot 10 s. Stand in the zone and hold. A progress bar shows. Stepping out, or taking 1 damage or more, resets it. On finish: end the raid with a payout.
5. **Payout summary.** Bag items go to the stash, scrap is added, unused carried cards return to the stash. Fuel is not refunded. The mech is not wrecked.
6. **Loss.** Death or 18:00: bag items and carried cards are lost. The stash is not touched. The summary shows «Lost».
7. **Hot exfil ping.** When a player starts to channel at the hot exfil, show a map ping there for 10 s.
8. **Remove the debug tools:** F7–F11 and the debug Leave button.
9. **Garage.** Add «Raid: Mecha Depot (1 fuel cell)» with checks for wrecked and fuel. Keep the card picker.

**Numbers**

- Raid clock 18:00. Standard: 03:00–15:00, 10 s. Quiet: all raid, 15 s. Hot: opens at the alarm or at 12:00, 10 s channel, 10 s ping on channel start.
- Damage of 1 or more resets the hold.
- Raid entry: 1 fuel cell, no refund. 6 raiders per raid. Player 100 HP.
- Stash rule example: 5 cards in stash, bring 2, use 1, exfil → stash has 4.

**How to test**

1. Enter with 1 fuel cell, 2 cards, and an empty bag. At 0:10 the standard zone shows CLOSED «opens 03:00». Stand in the quiet zone for 15 s: you leave. Check the summary: unused cards are back in the stash, fuel is spent, the mech is not wrecked.
2. Hold the standard zone. Step out at 6 s: the bar resets. Hold 10 s: you leave.
3. Take a raider hit at 5 s of a hold: the bar resets.
4. Press F8 (clock 14:50): the standard zone closes 10 s later. Press F9 (clock 17:50): at 18:00 the raid ends and the haul is lost. Check: bag items and cards are gone, stash unchanged.
5. Hot exfil. At 11:00 it shows LOCKED. In a new raid open the primary vault at 2:00: the hot exfil opens at once and shows on the map. Start the channel there: the ping shows for 10 s.
6. In a raid where no vault opens, at 12:00 check: the hot exfil opens and «6 minutes left» shows.
7. Let raiders kill you while carrying parts and cards. Check: bag and carried cards are lost, the stash is unchanged, and the mech is not wrecked.
8. Card math. Put 5 cards in the stash, bring 2, use 1, exfil. Check: the stash has 4. Die with 2 in hand: the stash keeps 3.
9. With no debug keys: do one full raid from the Garage (bring cards, open the primary vault, carry loot, exfil) and check the stash rises. Do one raid and die: the stash is unchanged. Exit Play and re-enter: the state is saved.
10. Phase B gate: three raids in a row with no debug keys: one exfil with vault loot, one exfil through the quiet exfil, and one death. The stash matches the rules each time. Then run one full Phase A loop (junkyard, arena, bench) to check nothing broke.

### Phase C — Content and depth

Phase C completes the game on the Phase A and B spine. It adds the full rooms and loot tables, all four leagues with 13 rivals, the other six maps, blueprints, crafting and traders, and a real loadout for the pilot. Each step ends in a playable build.

**Setup common to Phase C**

- Reuse the Phase A and B systems: save file, stash, Garage, Arena, raid controller, and map. All seven raid maps share one raid controller and one `MapDefinition` data asset each.
- New data assets: personal weapons, gear, blueprints, leagues, rivals, and maps. Fields are given in each step.
- Save file: add gear, loadout, unlocked blueprints, the league that wrecked the mech, and the Championship win flag. If an old save lacks a field, fill it with the default. New Game also adds Pistol C and Armor Plate C to the stash.
- Test keys for Steps 10–14 only. F2 adds one Epic part for each slot (Chassis, Core, Legs, Arms, Machine Gun, Scatter Cannon). F3 sets rival HP to 50 (Arena). F7 adds 1 of each card type. F8 sets the arena clock to 10 s. F9 sets the raid clock to 2:50; each press moves to the next: 5:50, 9:50, 14:50, 17:50, then back to 2:50. F10 rolls 100 room lists for the current map, and 100 rolls of each loot or prize table, into the log. F11 adds 1 fuel cell. F12 adds 500 scrap (in a raid: to your carried scrap). Remove all of them at the end of Step 14.

---

### Step 10 — Full rooms and full loot tables

**Goal:** replace the Phase B placeholders with the full tables: armory, motor pool, typed side rooms, loose crates, raid variants, and the full personal item pool.

**What to build**

1. **Item assets.** Add 8 personal weapons and 21 gear items as stash items (inert until Step 14). Add a blueprint item: tier (Rare or Epic) plus one part (Chassis, Core, Legs, Arms, or a mech weapon family; a weapon family is picked at random when it drops). Delete the 4 Phase B placeholder items. Gear list: Armor Plate C/U/R/E; Backpack Rig C/U/R; Scope, Suppressor, and Grip C/U/R; Ammo C; Medkit C/U; Grenade U; Shield Belt R.
2. **Side room types.** Each side room rolls a type, equal odds: Tool shed, Fuel store, Supply cache, Office safe (the Trader stall arrives in Step 13). Door break: Tool shed 3 s, Fuel store open, Supply cache 3 s, Office safe 5 s. Hold F to break, like a door.
   - Tool shed: 100–250 scrap, 1 common gear, 40% repair kit, 10% Armory Card.
   - Fuel store: 2 fuel cells, 50–100 scrap, 15% Motor Pool Card.
   - Supply cache: 1 Ammo C, 1 medkit (C 70%, U 30%), 1 common weapon (Pistol 50%, SMG 50%), 15% Secondary Vault Card.
   - Office safe: 150–350 scrap, 25% any card (4 types equal), 5% blueprint (Rare 75%, Epic 25%).
   - Common gear roll (used by tool sheds and crates): Armor Plate C 50%; otherwise Scope C, Suppressor C, or Grip C at equal odds.
3. **Armory table.** 2 weapons (50%) or 3 weapons (50%). Each weapon: Pistol 20%, SMG 25%, Shotgun 20%, Assault Rifle 25%, Marksman Rifle 8%, Rail Rifle 2%. Plus 2 Ammo C, 1 armor (C 60%, U 30%, R 10%), 1 attachment (Scope, Suppressor, or Grip at equal odds; tier C 50%, U 40%, R 10%), 1 card roll (Armory 60%, Secondary Vault 30%, Motor Pool 10%), and 50–100 scrap.
4. **Motor pool table.** 2 mech part rolls: tier U 55%, R 40%, E 5%; kind Legs, Arms, Core, Chassis, or Mech weapon at equal odds (20% each). A mech weapon part is Machine Gun or Scatter Cannon 50/50 (six families come in Step 11). Plus 1 fuel cell, 1 card roll (Motor Pool 50%, Armory 30%, Secondary Vault 20%), and 50–150 scrap.
5. **Loose crates.** 10 per map at fixed spots: 30–80 scrap, 30% Ammo C, 15% common gear, 3% any card.
6. **Vault tables made whole.** Primary vault top item now rolls as written in section 7.4: Blueprint 30% (Rare 50%, Epic 50%), Epic Core or Chassis 35%, Epic personal weapon 20%, Primary Vault Card 15%. Bonus rolls, the secondary vault, and scrap use the section 7.4 tables unchanged.
7. **Raid variants.** Roll at mission start, 1 in 6 raids. 5 in 6: no variant.
   - Variant 1: 2 armories, 0 motor pools.
   - Variant 2: 2 secondary vaults (all three vaults at least 40 m apart), side rooms 1–3.
   - Variant 3: 2 motor pools; the hot exfil opens only at 15:00 and ignores the vault alarm. Variant 3 wins over map traits: the hot exfil opens only at 15:00.
   - The briefing adds one line: «Variant: …».
8. **Blueprints.** 1 carry slot. They go to the stash at exfil (and are lost on death, like any carried item). Unlocking and crafting come in Step 13. Personal weapons and gear stay inert in the stash until Step 14.

**Numbers**

- Side room types: 4 types, 25% each. Side rooms per raid: 2–4.
- Loose crates: 10 per map. Raid variants: 1 in 6.
- Blueprint tier: Rare 50% / Epic 50% from the primary vault top item; Rare 75% / Epic 25% from an office safe.

**How to test**

1. Open an armory. Check the list: 2–3 weapons, 2 Ammo C, 1 armor, 1 attachment, 1 card, scrap. Compare each item with the table.
2. Press F10. Check: 100 rolls. Every category with a chance of 10% or more is within 5 points of its table, and every item appears at least once.
3. Open a motor pool. Check: exactly 2 mech parts (tier U/R/E), 1 fuel cell, 1 card, 50–150 scrap. Part kinds and tiers match the F10 log.
4. Open each side room type. Check the door break time, the contents, and the card chance. Open 20 office safes across raids: about 1 blueprint and 5 cards.
5. Loose crate: check scrap, and on the F10 log about 30% ammo, 15% common gear, 3% cards.
6. Variants. Check the F10 log: about 1 roll in 6 has a variant (11–25 of 100), and each of the three variants shows up.
   - Variant 1: briefing lists 2 armories, 0 motor pools. Both armories open.
   - Variant 2: briefing lists 2 secondary vaults. F7 gives 2 Secondary Vault Cards; both rooms ping and open. All three vaults are at least 40 m apart.
   - Variant 3: briefing lists 2 motor pools. Open the primary vault: the hot exfil stays LOCKED. Press F9 to 14:50: at 15:00 the hot exfil opens. The standard exfil closes at 15:00 as normal.
7. Blueprint: find one in a vault or safe. Check: it fills 1 slot, it is listed in the stash after exfil, and it has no craft button yet. Carry one and die: it is gone.
8. One full Phase B raid still works: roll, alarm, loot, exfil, and loss rules.

---

### Step 11 — Leagues, rival pilots, wagers, and the championship

**Goal:** all four leagues playable with 13 rivals in 4 styles, the 4 new mech weapon families, wagers, overdrive, and the Championship reward.

**What to build**

1. **New weapon families.** Add 4 families, each at 4 tiers (16 new mech part assets; 40 part assets in total). All use the tier damage multiplier from section 5.3.

| Weapon | Firing | Damage | Rate | Range | Heat | Special |
|---|---|---|---|---|---|---|
| Autocannon | hitscan | 30 | 2/s | 45 m | 9 | None |
| Plasma Repeater | ball at 45 m/s | 45 | 1.2/s | 35 m | 15 | Ball vanishes at 35 m |
| Rocket Pod | rocket at 25 m/s | 80 | 0.5/s | 60 m | 25 | Splash 4 m: 80 within 2 m, 40 from 2 to 4 m. No self damage |
| Rail Cannon | charge 1.2 s, then hitscan | 180 | 0.4/s | 90 m | 40 | Aim line while charging. Passes catwalk floors and 1 m cover blocks. Stops at mechs, 4 m pillars, and the ground. Dash or jump cancels the charge. 2.5 s between shots |

