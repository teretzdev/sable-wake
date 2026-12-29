**What to build**

1. **Blueprint items.** Tier (Rare or Epic) plus one part: Chassis, Core, Legs, Arms, or a mech weapon family. Example names: «Rare Legs blueprint», «Epic Rocket Pod blueprint».
   - Carry: 1 slot. On exfil, the blueprint adds its part to «Unlocked blueprints» in the save. On death it is lost.
   - A second copy of an unlocked blueprint does nothing. Blueprints in the stash are inert items until unlocked.
   - A blueprint picked in a raid cannot be crafted during that raid.
2. **Blueprint sources.** Primary vault top item: 30% (Rare 50%, Epic 50%). Office safe: 5% (Rare 75%, Epic 25%). Arena prizes: 5% Rare (Junkyard Bouts), 15% Rare (Circuit), 35% Epic (Prime Circuit), 60% Epic (Championship).
3. **Part bench.** Rebuild the Step 4 bench as a list of craftable parts.
   - Uncommon: any part, no blueprint. 200 scrap. Pick a slot; a weapon slot picks one of the 6 families.
   - Rare: needs its blueprint unlocked. 250 scrap.
   - Epic: needs its blueprint unlocked. 500 scrap.
   - A crafted part goes to the stash. Crafting does not use up the blueprint; you can craft the same part again.
   - A disabled button shows the reason: «Need blueprint» or «Need 250 scrap».
   - A second panel lists unlocked blueprints and which parts they unlock.
4. **Trader stall.** Add it to the side room type roll: 5 types, 20% each. Build it as a counter box, a keeper box, and a sign. Press F to open the shop.
   - The stall takes carried scrap only (scrap in your bag).
   - Stock per stall: 1 of each card (Armory 100, Motor Pool 150, Secondary Vault 250, Primary Vault 500), 2 fuel cells (250 each), and 1 of each gear item below.
   - Gear: Armor Plate C 100, Armor Plate U 200, Shield Belt R 350, Medkit C 100, Ammo C 50, Scope C 80.
   - Bought items go to the bag with normal slot rules (card 1, gear 1, fuel cell 1). No space: «Bag full» and no scrap is taken. Short on scrap: «Need [price] scrap». Sold-out items grey out.
5. **Goblin Town.** Turn on the stall trait: 2 side rooms are always trader stalls.
6. **Garage.** Add the craft list, the blueprint list, and a bench button. Save unlocked blueprints.

**Numbers**

- Craft: Uncommon 200 scrap, Rare 250 scrap + blueprint, Epic 500 scrap + blueprint.
- Stall prices: cards 100 / 150 / 250 / 500. Fuel cell 250. Gear 50–350 as listed.
- Blueprint tiers: Rare in Junkyard Bouts and Circuit; Epic in Prime Circuit and Championship.

**How to test**

1. Blueprint exfil. Find a Rare blueprint, exfil, and open the Garage. Check: the blueprint list shows it, the bench lists the part, and crafting takes 250 scrap and adds the part to the stash. Equip it: rating and box change. Craft it again: another 250 scrap and a second part.
2. Blueprint lost. Carry a blueprint and die. Check: it is not unlocked, and the bench does not list it.
3. During the raid: a Vault blueprint in the bag has no craft button.
4. Uncommon. Press F12 (500 scrap) in the Garage and craft an Uncommon Rocket Pod: scrap 300, part in the stash. At 150 scrap the button says «Need 200 scrap».
5. Rare at 200 scrap: «Need 250 scrap». After F12: enabled.
6. Epic. With an Epic blueprint and 500 scrap: craft it. Check: the part's slot, tier, and weapon family match the blueprint name.
7. Duplicate. Exfil with a second copy of an unlocked blueprint: no change. One unlock still allows crafting.
8. Press F10. Check: primary vault top item is a blueprint in about 30 of 100 rolls, and office safes give about 5 in 100.
9. Trader. Press F7, enter a raid, find a stall, and press F12 (500 carried scrap). Buy an Armory Card (100): check carried scrap 400 and the card in the bag (1 slot), and an armory door pings if one exists. Buy a Primary Vault Card (500): «Need 500 scrap». Press F12 again (carried scrap 900), buy the Primary Vault Card: check scrap 400. Sold-out items are greyed. Fill the bag to 8/8 and try to buy: «Bag full», scrap unchanged.
10. Exfil with bought cards, fuel, and gear: all go to the stash.
11. Goblin Town: every raid has 2 trader stalls, and both open a shop.
12. Full run with no keys: collect loose crate scrap, buy an Armory Card at a stall, open the armory with it, exfil. Then carry a vault blueprint out and craft it.

---

### Step 14 — Personal weapons, gear, and the raid loadout

**Goal:** personal weapons and gear work on foot, the Garage loadout picks what you carry into a raid, and brought gear is lost on death like all carried items.

**What to build**

1. **Loadout screen** (Garage, before raid entry). Slots: Weapon (1), Attachment (0–1, for that weapon), Armor (1), Rig (0–1). Keep the card picker (up to 2). Add a «Bring» list from the stash: Ammo C, Medkit C/U, Grenade U, Shield Belt R.
   - At raid load, all loadout and brought items leave the stash and become carried or equipped. On exfil they return to the stash. On death they are lost.
   - Cards and brought items must fit the bag at start (8 + rig bonus − items).
   - Without a weapon the raid button says «Pick a weapon». Default loadout: Pistol C + Armor Plate C when owned.
   - Raids only. The Junkyard keeps its unlimited placeholder pistol and takes no loadout.
2. **Personal weapons.** Replace the placeholder pistol with Pistol C. Fixed tier per weapon; no tier multiplier.

| Weapon | Tier | Damage | Rate | Range | Magazine | Notes |
|---|---|---|---|---|---|---|
| Pistol | C | 20 | 2/s | 30 m | 12 | None |
| SMG | C | 12 | 8/s | 20 m | 30 | 4° spread |
| Shotgun | U | 8 × 5 pellets | 0.9/s | 12 m | 6 | 9° cone |
| Assault Rifle | U | 16 | 6/s | 35 m | 30 | 2° spread |
| Marksman Rifle | R | 55 | 1.2/s | 60 m | 10 | None |
| Rail Rifle | R | 120 | 0.35/s | 80 m | 5 | 1.0 s charge with aim line; passes 1 m cover and catwalk floors; dash or jump cancels |
| Plasma Cutter | E | 70 | 1.0/s | 30 m | 12 | Ball at 40 m/s |
| Siege Hammer | E | 180 | 0.7/s | 3 m | — | Melee, no ammo |

   - Reserve: 3 magazines at raid start. Auto-reload takes 1.5 s when the magazine is empty. Q also reloads. With 0 reserve the weapon does not fire.
3. **Attachments.** One per weapon, fitted in the Garage.

| Attachment | C | U | R |
|---|---|---|---|
| Scope | range +20% | range +35% | range +50% |
| Grip | fire rate +10% | fire rate +15% | fire rate +20% |
| Suppressor | gunfire heard within 15 m | 10 m | 5 m |

   - Without a suppressor, gunfire is heard within 25 m.
4. **Gear effects.**

| Item | Slots | Effect |
|---|---|---|
| Armor Plate C / U / R / E | worn | Max HP 125 / 150 / 180 / 220 (base 100) |
| Backpack Rig C / U / R | worn | +2 / +3 / +4 bag slots (base 8) |
| Scope / Grip / Suppressor C / U / R | fitted to a weapon | See the attachment table |
| Ammo C | 1 | +2 magazines (brought in, or picked up and used at once) |
| Medkit C / U | 1 | H: 2 s hold, heal 50 / 100 HP, 1 use |
| Grenade U | 1 | T: throw at 20 m/s, 3 s fuse, 120 damage in 4 m to enemies and turrets |
| Shield Belt R | 1 | Active while in the bag: 50 shield HP, takes damage before health, recharges after 6 s without damage |

   - Medkit: taking damage cancels the hold and the medkit is not used.
   - Grenade: no self damage.
5. **Enemy alert rule** (replaces the always-chase behavior). Raiders, creatures, goblins, and klowns stand still until they see the player (25 m, clear line of sight) or hear a shot (25 m). Klowns and the boss chase as soon as the raid starts. Turrets are unchanged (20 m, line of sight).
6. **Garage gear screens.** Lists for weapons, armor, rigs, attachments, and consumables, with equip and remove. A count shows for each consumable. Fit an attachment from the weapon entry.
7. **HUD.** HP, shield, weapon name, magazine, reserve, reload bar, charge bar, grenade count, and the existing slot pips and scrap.
8. **Save and cleanup.** Save gear, loadout, and unlocked blueprints. Remove all test keys: F2, F3, F7–F12.

**Numbers**

- Player on foot: 100 HP, 5 m/s, bag 8 slots. Weapon reserve: 3 magazines. Reload 1.5 s. Enemy alert range: 25 m by sight and by hearing.
- Armor: +25 / +50 / +80 / +120 HP. Rigs: +2 / +3 / +4 slots. Shield belt: 50 shield HP, 6 s recharge.
- Weapon damages: see the table. Starter pistol: 20 damage, 30 m, 12-round magazine.

**How to test**

1. Loadout. Press F7 and pick: SMG, Grip U, Armor Plate U, Backpack Rig C, 2 cards, 1 Medkit C, 1 Ammo C. Enter a raid. Check: HP 150, bag shows 10 slots, 6 are free (10 − 2 cards − 1 medkit − 1 ammo), and the SMG is in hand. Remove the weapon: the raid button says «Pick a weapon».
2. SMG. Hold fire: 30 shots in about 3.75 s, auto-reload 1.5 s, reserve 3 → 2. Empty all 4 magazines: the gun stops firing. Q reloads a half-empty magazine. With Grip U: about 9.2 shots/s. With Ammo C brought: reserve 5.
3. Each weapon. Shotgun at 5 m: 5 pellets can hit (40 damage); at 15 m: 0. Assault Rifle: 4 hits kill a 60 HP raider. Marksman Rifle: 2 hits (110). Rail Rifle: 1 hit (120) kills. Plasma Cutter: 1 hit (70) kills, 30 m range, ball takes 0.75 s to 30 m. Siege Hammer: 180 at 3 m, no hit at 4 m. Check each rate and magazine size against the table.
4. Attachments. Scope C on Marksman Rifle: range 60 → 72 m (hit at 70 m). Grip R on SMG: 8 → 9.6 shots/s. Suppressor C: fire 20 m from an idle raider: it stays still. Fire at 10 m: it chases. No suppressor: fire at 20 m: it chases.
5. Armor. Equip C / U / R / E: HP reads 125 / 150 / 180 / 220. Health and shield both show on the HUD.
6. Rig. Equip C / U / R: bag shows 10 / 11 / 12 slots. With Rig R, fill all 12 and try a 13th item: «Bag full».
7. Medkit C. At 40 HP, hold H for 2 s: 90 HP and the medkit is used. Hold 1 s and release: no heal, medkit kept. Take a hit during the hold: cancelled, medkit kept.
8. Grenade U. From 8 m, throw T at 2 raiders standing 2 m apart: both die. Stand 2 m from the blast: you take no damage.
9. Shield Belt R. Take a 10 damage hit with the belt in the bag: shield 50 → 40, HP 100. After 6 s without damage: shield 50. With 0 shield, the next hit takes HP.
10. Death and exfil. Bring a weapon, armor, rig, cards, and a found part. Die: all of them are lost and the rest of the stash stays the same. Repeat and exfil: all of them return to the stash.
11. Save. Exit Play and re-enter: gear, loadout, and unlocked blueprints match.
12. No keys. New Game → junkyard run → buy and pick a loadout → raid → open a room and take loot → exfil → craft from a blueprint → win a Circuit fight. Check the whole path.
13. Regressions: one arena fight, one raid, and one junkyard run all still pass.

---

### Phase C gate

Start a new save. Use no debug keys. One sitting must reach all of this without a block:

- One full raid on Mecha Depot with a full loadout, one vault opened, and loot exfiltrated.
- One blueprint crafted at the bench.
- One trader stall used in Goblin Town.
- One win in Circuit and one win in Prime Circuit.
- All 7 maps entered at least once.
- Save and reload after each step with the same state.

## 10. Tuning numbers and resolved questions

- Head start between alarm and first rusher: about 15 s. Raiders spawn at least 50 m from the primary vault door (about 17 s at 3 m/s, about 12 s at 4 m/s; 10 s or more in the Step 7 walk test).
- Vault hold: 20 s primary, 5 s secondary.
- Marker time: 30 s.
- Raid length: 18 min.
- Junkyard length: 10 min. Crusher cycle: 90 s per section.
- Backpack: 8 slots. Heavy slow: 8% each.
- Bring-in card cap: 2.
- Raid variants: 1 in 6 raids. Loose crates: 10 per map.
- Wagers: 50 / 100 / 200 / 500 scrap by league. A win pays 2× the wager.
- Craft: Uncommon 200 scrap; Rare 250 scrap + blueprint; Epic 500 scrap + blueprint.
- Turret: 40 HP, 20 m, 10 damage every 0.8 s. Boss: 500 HP, 4 m/s, 20 damage every 1.5 s.
- Fuel cost: 1 fuel cell per raid or arena fight.
- Starter rating: 12. League gates: 18, 28, 40.
- Arena clock: 3:00. Heat lock at 100%, unlock at 40%. Arena pit: 70 m across.
- Resolved (Step 9): the hot exfil stays in the first raid build (Phase B). It uses the same zone, clock, and channel code as the other two exfils. The map traits and Variant 3 also use it.
- Resolved (section 5): the arena stays against rival pilots only. It has no player-against-player matches. The plan has no network play, and all wagers and repairs stay tied to rival fights.
- Resolved in Step 13: a blueprint unlocks the part, and the craft costs scrap (Rare 250, Epic 500).
- Resolved in Step 7: the vault head start fits the 90 × 90 m maps. Raiders spawn at least 50 m from the primary vault door.
- Resolved (section 1): the raid is against rival raiders in the single-player build. Player-against-player raids are a later mode and need network play.
