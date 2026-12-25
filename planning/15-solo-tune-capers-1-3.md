# 15 — Solo walkthrough and tuning: Capers 1–3

This file walks through Capers 1–3 as a solo Doctor. It lists every guess number that changes and why. The tuned rules are now in `13-evil-lab.md` and `14-capers.md`.

> **Timing note (from 16):** This file keeps the Dec 20 tuning values. Some Caper 2–3 clock labels in it use old minute-style notation. `16-solo-playtest-capers-1-3.md` gives the corrected MM:SS timeline and the rulings that followed. Use 16 for times.

Clock times use the in-game display **MM:SS** (minutes:seconds in the day). So 36:00 is 36 minutes in, and dusk is 36:00. Files 03 and 12 write "00:06" for the first B03 window; in the display that is **06:00**. This file uses the display.

Labels: **tuned** = changed by this pass. **new guess** = added to fill a gap; test it later.

## 1. Clock and gates used in this pass

- Day: 00:00–36:00 light, 36:00–72:00 dark.
- B01 Old Bridge: first 00:00, every 12 min, open 90 s → 00:00, 12:00, 24:00, 36:00, 48:00, 60:00.
- B03 Docks: first 06:00, every 20 min, open 2 min → 06:00, 26:00, 46:00, 66:00.
- B04 Tower: first 12:00, every 30 min, open 60 s → 12:00, 42:00, then 00:00 next day.
- B10 Harbor Light: first 09:00, every 15 min, open 45 s → 09:00, 24:00, 39:00, 54:00, 69:00.

## 2. Starting state (new guesses)

| Item | Value | Why |
|---|---|---|
| Day 1 | 30:00 at the Hinge | Test starts 2.5 min before the first plan. |
| Clones | 2 squads = 6 clones (2 Orderly, 2 Muscle, 2 Mimic) | Capers 1–3 each need 3 layer jobs at once. Six clones fill them with 1 spare. |
| Clone cap | 3 squads (9 clones) | Leaves 1 free squad slot to grow. |
| Storm jars | 3, all **empty** | Caper 1's 1 caught charge + 2 bolt charges fill exactly 3 jars. |
| Purse | $100 | Covers the first copper wire ($10), a $10 jammer wire, and the first tonic batches. |
| Applause | 0 | Meter starts empty. |
| Suspicion | 0 in Modern, Sci-fi, Fantasy | No layer watches Marrow House yet. |
| Back doors / monsters | None | Earned in Capers 1–3. |

**Travel assumptions (new guesses):** a move between Hinge rooms takes 10 s. Hinge to any Foundry Row spot takes 1 min. Hinge to Glasshouse Green or the Vault Quarter takes 3 min. Catching a storm charge takes 10 s.

## 3. Caper 1 — The Borrowed Thunder

- **32:30** — Plan aloud in the Map Room. Applause 0 → 1.
- **32:30** — Sci-fi pair leaves for Docklands (3:00 travel; arrives 35:30).
- **33:40** — Doctor (as Brother Lazarus) arrives at the old forge with the Muscle (0:10 + 1:00 from the Hinge).
- **33:40–34:00** — Bless the copper rod. Crowd of 3+. Applause 1 → 2.
- **34:10–34:20** — A Hinge clone catches the Fantasy window charge. Jars 0/3 → 1/3.
- **35:30** — Sci-fi pair arrives at Docklands. Mimic copies Contractor Pell from the yard roster, signs the static draw, wires the Docks back door.
- **36:00** — Doctor reaches the Modern substation (two 1:00 hops from the forge). B01 opens 36:00–37:30. Modern sky is clear (Modern window not until 46:00).
  - Doctor throws the feed.
  - Sci-fi crew starts the static draw.
  - The rod on the Hinge roof catches the borrowed bolt.
  - Echo: substation lights blink, Sci-fi dock lights dim, Fantasy forge fire gutters.
  - Bolt gives 2 charges. Jars 1/3 → 3/3.
  - Fake Kestrel test left for the police. Clean scapegoat beat. Applause 2 → 3.
- **36:00** — Hinge clones on standing orders start the Colossus vat (−2; Jars 3/3 → 1/3; ready 48:00) and fill the Night Jar (−1; Jars 1/3 → 0/3).
- **37:00** — Doctor returns to the Hinge (1:00).
- **39:55** — Sci-fi pair home with Pell as a guest in the Root.
- **40:00–40:10** — Catch Sci-fi window charge. Jars 0/3 → 1/3.
- **46:00–46:10** — Catch Modern window charge. Jars 1/3 → 2/3.
- **Hold Pell** in the Root as a guest, so no +1 Suspicion in Sci-fi.
- **End state:** Applause 3. Suspicion 0 / 0 / 0. Money $100 − $10 (copper wire relic) = $90. Voucher kept (not cashed). Colossus ready 48:00. Night Jar ready. 2 charges in jars. Docks back door. Loot also gives: dockworker imprint, iron scrap, Kestrel cabling (the rest of the Colossus recipe).

**What the walkthrough found**

1. The old cue was "00:00 B01". That is dawn (light), not the "clear night" of the public story, and the Modern storm was 44:00. **Tuned:** cue is **36:00 B01** (dusk, clear Modern night because the Modern window moved to 46:00).
2. The old crew table put the Doctor in Modern and Fantasy at once, and asked for 2 Orderlies with 1 squad. **Tuned:** starter roster is 6 clones; the Doctor does both Foundry Row beats 1 minute apart through the Hinge.
3. The starter Mimic had no imprint for the Pell twist. **Tuned:** the Mimic copies Pell from the yard roster at 35:00.
4. The Colossus recipe needed three ingredients that the old loot line did not give. **Tuned:** Caper 1 loot includes dockworker imprint, iron scrap, and Kestrel cabling.
5. The voucher was both "100 chips" loot and a required part of the Caper 2 jammer. **Tuned:** keep the voucher for the jammer, or spend 100 chips to replace it.

## 4. Caper 2 — The Family Recipe

- **Day 2, 07:50** — Buy one copper wire ($10). Money $90 → $80. Build the **Null Choir jammer** on the Bench: copper wire + Caper 1 voucher. The voucher is used up. (If the player cashed it in, the jammer costs 100 chips instead.)
- **08:00** — Plan aloud in the Map Room. Applause 3 → 4.
- **Crew:** Doctor + Orderly in Modern; Mimic (Kestrel contractor) + Orderly at the Sci-fi bio dome; Mimic as Brother Lazarus + Muscle at the Fantasy grove. One Muscle stays at the Hinge.
- **13:00–18:00** — Jobs in light. Doctor cuts Marrow Bloom cuttings and speaks on the Foundry Ghoul to the garden club (public scene, 3+ witnesses). Sci-fi pair starts the bio-core crank. Fantasy pair reaches the moonpetal bed and the guild relic vial.
- **~15:00** — Gardener's child says the bloom smells like the Doctor's laugh. Answer sweetly (0 Applause): no Suspicion, no Applause. Ignore or fail to answer: +1 Suspicion in Modern. Stage Freeze (1 Applause, 5 s) does not erase a witness.
- **17:00** — Garden speech. Public scene. Applause 3 → 4.
- **18:00** — Doctor pours the Night Jar in Modern. Dark falls for 2 minutes (18:00–20:00). By the echo rule, the Fantasy grove goes dark at the same time. The Sci-fi jammer runs for the same 2 minutes: dome drones empty and every camera turns to the glowing bio-core.
- **18:00–20:00** — In the dark: Doctor lifts the formula page; Sci-fi pair finish the gene tape and leave by the service gate; Fantasy pair swap the vial for coloured sand + mana dust, collect alms, and leave through the Bazaar into the Market Cellar.
- **23:00** — All crews home. Sell the loot crate of 3 tonic bottles at 20 each. Money $80 → $140.
- **End state:** Applause 4. Suspicion 0 / 0 / 0 (clean run). Glasshouse Shed and Market Cellar back doors. Tonic recipe. Three-part Kestrel patent. Market manager and gardener imprints. The 3 loot bottles count as doses 1–3 toward the hum.

**What the walkthrough found**

1. "One storm charge is enough" was vague. **Tuned:** 1 charge fills the Night Jar. Building the Colossus is optional and needs 2 more charges + ingredients.
2. The jammer recipe used the Caper 1 voucher, but the loot also sold it for 100 chips. **Tuned:** the voucher is the jammer part (or spend 100 chips to replace it).
3. The crew table asked for a Mimic in Sci-fi and a Mimic in Fantasy. **Tuned:** 2 Mimics in the starter roster cover both; the bio-core crank gets its 2 people (Mimic + Orderly).
4. One bottle in ten humming was a random chance, with only 3–12 bottles sold by Caper 3. **Tuned:** the **10th bottle** sold or given, in any layer, makes that patient hum. Vex hears it through her Kestrel monitoring contract, which covers all three layers. Track it with a counter.
5. Tonic at 30–50 per bottle paid 90–150 for a 30-cost batch. **Tuned:** **20 per bottle** in every layer. A batch of 3 sells for 60. The 3 loot bottles bring 60.

## 5. Caper 3 — The Iron Bride

- **Before Day 2, 18:00** — Buy and prep the Bride ingredients: wedding dress ($20 at Rift & Co.), church bell (20 crowns at The Threshold), jail door (20 chips at The Gateworks). 1 game min prep each on the Bench (total 3 game min, 60 money). Total 60.
- **Day 2, 18:00** — A Hinge clone catches the Sci-fi slow charge (18:00–18:10). Jars 2/3 → 3/3. It starts the Iron Bride vat at 18:10: Jars 3/3 → 1/3. Vat ready 30:10.
- **33:30** — Plan aloud in the Map Room. Applause 4 → 5 (cap). Travel to the Vault Quarter 33:30–36:30. (Caper 2 ends at 23:00.)
- **34:00** — A Hinge clone catches the Fantasy window charge. Jars 1/3 → 2/3.
- **36:00** — Dusk. B01 opens (36:00–37:30). Not used for travel; it is the evening bell.
- **Tonic business** moves to after Caper 3: bottle 3 batches, sell 9 bottles. Same money; the 10th bottle hums before Caper 4.
- **Crew:** Doctor + Iron Bride + 1 Orderly in Modern; Mimic (Kestrel contractor) + 1 Orderly in Sci-fi; Mimic as Brother Lazarus + 1 Muscle in Fantasy. One Muscle stays at the Hinge.
- **36:59** — At the bank wedding door, Doctor spends 3 Applause on Curtain Call (15 s, to 37:14). Applause 5 → 2. Every law officer in the Modern district runs to the saint's stage. This pulls the door guards to the front. The Sci-fi and Fantasy crews use the all-clear echo.
- **37:00–37:05** — Ceremonies.
  - **Modern (Doctor's stage):** the Iron Bride catches the bouquet and rings the "all clear" chime. Doctor blesses the couple at the door (public scene). Applause 2 → 3. Orderly takes $100 in "charity donation" bags and wires the **Vault Tunnel** door in the bank basement.
  - **Sci-fi:** the vault klaxon sounds "all clear" (echo). Mimic + Orderly run the storm-jar loop (15 s, swap starts at second 1) and swap the data core for a copy with the Doctor's Recorded Laugh. They leave with 100 chips as a "reclamation transfer to Ward Nine."
  - **Fantasy:** treasury bells ring "all clear" (echo). Mimic as Brother Lazarus blesses the guild wedding and asks the clerk to open the treasury poor-box for the alms. Muscle carries 100 crowns in alms boxes. The Iron Bride is **not** here.
- **37:05** — Twist in Modern. The Iron Bride announces the Doctor's real plan at the altar. Doctor turns it into a toast. Applause 3 → 4 (monster bow). The Kestrel heir loves the "performance" and hires Marrow House for the reception (the door into Caper 6). The police sergeant asks for a photo; that is part of the same public scene, so no extra Applause.
- **37:06 onward** — Escape. Modern crew leaves by the vault tunnel. Sci-fi and Fantasy crews leave by the **Docks back door** (from Caper 1) while the cargo bells and a ship's horn cover them. With the 3:00 trip to Docklands (guess), all crews are home about 40:11.
- **End state:** Applause 4. Suspicion 0 / 0 / 0 (clean run). Money $80 + $300 = $380 before the tonic business (or $470 after the 3 batches and 9 sales). Vault Tunnel back door. Modern key card (opens B02). Kestrel heir and guild clerk imprints. Iron Bride proven star.

**What the walkthrough found**

1. The Iron Bride was required in Modern **and** Fantasy at the same time, and the crew line listed 2 Orderlies and 1 Mimic while the job tables asked for 2 Mimics. **Tuned:** one monster, one stage. The Bride is in Modern with the Doctor. The truth-twist happens in Modern. The Fantasy job is now a blessing + poor-box job done by Brother Lazarus + Muscle. The 6-clone roster covers all three jobs.
2. The loot was 300 in each currency (900 total). After Caper 2 that made every 60-cost charity day trivial. **Tuned:** **100 in each currency** (300 total).
3. The prerequisite "at least two clone roles" was weaker than the jobs need. **Tuned:** the starter roster of 2 squads covers all three jobs; no extra clones needed.

## 6. Ledgers from the walkthrough

### Charges

| Time | Source | Jars after |
|---|---|---|
| Day 1, 00:00 | Start (empty) | 0/3 |
| Day 1, 34:10 | Catch Fantasy window | 1/3 |
| Day 1, 36:00 | Caper 1 bolt (+2) | 3/3 |
| Day 1, 36:00 | Start Colossus vat (−2) | 1/3 |
| Day 1, 36:00 | Fill Night Jar (−1) | 0/3 |
| Day 1, 40:00 | Catch Sci-fi window | 1/3 |
| Day 1, 46:00 | Catch Modern window | 2/3 |
| Day 2, 18:00 | Catch Sci-fi slow charge | 3/3 |
| Day 2, 18:05 | Start Iron Bride vat (−2) | 1/3 |
| Day 2, 34:00 | Catch Fantasy window | 2/3 |

Earned 7 charges. Spent 5 (Colossus 2, Night Jar 1, Iron Bride 2). Left 2. The 3-jar cap works: at 36:00 the 1 caught charge + 2 bolt charges fill all 3 jars. The player must start the Colossus vat before 40:00 or the Sci-fi window charge is lost.

### Money

| Step | Change | Balance |
|---|---|---|
| Start | — | $100 |
| Caper 1: copper wire relic | −$10 | $90 |
| Bride ingredients (dress, bell, door) | −$60 | $30 |
| Caper 2 prep: jammer copper wire | −$10 | $20 |
| Caper 2 loot: 3 tonic bottles × 20 | +$60 | $80 |
| Caper 3 vault haul (100 each currency, Purse 1:1) | +$300 | $380 |
| Tonic batches, after Caper 3: 3 × 30 | −$90 | $290 |
| Sell 9 tonic bottles × 20 | +$180 | $470 |

Note: the Caper 1 voucher is not cashed; it becomes the jammer. The Bride ingredients cost 60 (one charity day) and are bought before Day 2. A charity day costs 60, or 1 batch of 3 bottles (also worth 60). After Caper 3, the Doctor can afford about 7 charity days. The old numbers gave 900 from Caper 3 alone and 90–150 per batch, which made money stop mattering.

### Applause

| Caper | Start | Gains | Spend | End |
|---|---|---|---|---|
| 1 | 0 | +1 plan, +1 forge public scene, +1 clean scapegoat | 0 | 3 |
| 2 | 3 | +1 plan, +1 garden public scene | (none) | 5 |
| 3 | 4 | +1 plan, +1 bank-door public scene, +1 monster bow (Bride toast) | −3 Curtain Call (wedding door) | 4 |

Max gains per caper with the tuned rules: 4 (plan, public scene, monster bow, scapegoat). Capers 1–3 give 3, 2, and 3. With Stage Freeze no longer spent on the child, Caper 2 now ends at 5 (at the cap). The Caper 3 plan gain is then lost unless spent earlier; spend before the Caper 3 plan or waste it. Big Finish (5) is reachable in Caper 3 only if the Doctor spent nothing in Caper 2. Its value stays a guess.

### Suspicion

| Run | Caper 1 | Caper 2 | Caper 3 | Result |
|---|---|---|---|---|
| Clean (this walkthrough) | 0 | 0 | 0 | Stays Saint. |
| Sloppy: leave Pell, own laugh, failed Night Jar | Sci-fi 1 | Sci-fi 2, Modern 1, Fantasy 1 | Sci-fi 5, Modern 1, Fantasy 1 (Docks used +1; rush last job in Sci-fi +1) | Sci-fi reaches 5 (one step from a raid). No raid yet; no layer reaches 6 before Caper 4. The loud-caper check does not add in Sci-fi, because the monster bow is in Modern. If the echo is read as making the whole caper loud in all layers, Sci-fi goes to 6 and a raid starts at the end of Caper 3. |

Clean Capers 1–3 add 0 Suspicion. The meter moves only on listed mistakes. That is intended: the first three capers teach the cover. A Raid at 6 needs repeated mistakes or a bad Caper 4–6.

## 7. Values to change (and why)

| # | Value | Old | New | Why |
|---|---|---|---|---|
| 1 | Starting state | Not written | 2 squads (6 clones), 3 empty jars, $100, Applause 0, Suspicion 0 | Needed a testable start. Six clones fill 3 layer jobs; 3 jars fit Caper 1 exactly. |
| 2 | Storm windows | Fantasy 34:00, Sci-fi 40:00, Modern 44:00; each 6 min; "34:00 dusk" | Fantasy 34:00–40:00 (late light; dusk 36:00), Sci-fi 40:00–46:00, Modern 46:00–52:00 | Old Sci-fi and Modern windows overlapped 44:00–46:00, which is ambiguous for a solo player at the rods. New times run back to back and keep Modern clear at the 36:00 cue. Dusk is 36:00, not 34:00. |
| 3 | Catch a storm charge | "Stand at the rods during a window, or send a clone" | 10 s at the rods; 1 charge per window; a clone can do it | Standing a full 6 min is dull. |
| 4 | Storm jars at start | 3 jars, not said if full | 3 empty jars; upgrade to 5 still a guess | If full, Caper 1's bolt overflows. At 36:00 the 1 + 2 charges fill exactly 3. |
| 5 | Sci-fi slow charge | 18:00, 1/day | Kept | Works as the midday top-up. |
| 6 | Caper 1 cue | 00:00 B01 | 36:00 B01 | 00:00 is dawn and light, not the "clear night" of the story. 36:00 is dusk and the Modern window is clear. |
| 7 | Clock labels | B04 "00:12, 00:42"; B10 "00:09" / "34:09"; Caper 5 dusk "34:00" | B04 12:00, 42:00, then 00:00; B10 09:00, 24:00, 39:00, 54:00, 69:00; Caper 5 dusk 36:00 and B10 window 39:00 | Matches the game clock format (MM:SS) and `src/game/clock.ts`. |
| 8 | Caper 1 crew and timing | Doctor in Modern + Fantasy; "one Orderly" in two layers | Starter 6 clones; Doctor blesses the forge 33:40–34:00, then Modern substation at 36:00; Sci-fi Mimic copies Pell from the yard roster | Makes solo timing possible; gives the Mimic the imprint the Pell twist needs. |
| 9 | Caper 1 loot | Recipe only | Recipe + dockworker imprint, iron scrap, Kestrel cabling | Without these, the Colossus cannot be built after Caper 1. |
| 10 | Voucher | "100 chips or one favour"; also "voucher from Caper 1" in Caper 2 | Keep it for the jammer, or spend 100 chips to replace it | Removes the double-use. It also stops a free 100-chip cash-in. |
| 11 | Vat timers | Not written | Clone batch 6 min; monster 12 min; Quickening 2 skips the wait | Quickening needs a timer to skip. Colossus ready 48:00; Iron Bride ready 30:10. |
| 12 | Applause gains | +1 witnesses, +1 front-door costume, +1 monster bow, +1 plan, +1 scapegoat (up to 5/caper) | +1 plan (max 1), +1 public scene with 3+ witnesses in a public face (max 1), +1 monster bow (max 1), +1 clean scapegoat (max 1); max 4/caper; carries over; cap 5; starts 0; Raid starts 0 | Old wording counted the same crowd twice (witnesses + front door). Tuned gains give a loud caper 2–3, not 5. Carry-over lets Caper 1–2 build to a Caper 3 spend. |
| 13 | Stage Freeze | 1 Applause, 3 s | 1 Applause, 5 s | Too short to matter; gives a clean 5 / 15 / 30 s ladder with Curtain Call and Big Finish. |
| 14 | Curtain Call | 3 Applause, 10 s | 3 Applause, 15 s | Big Finish at 5 was strictly better than Curtain Call at 3 for only 2 more. 15 s gives Curtain Call a real use (Caper 3 wedding door). |
| 15 | Big Finish | 5 Applause, 30 s + clean exit + charge if storm open | Kept; still a guess | Reachable at Caper 3 but not needed there. Test later. |
| 16 | Quickening | 2 Applause | Kept; still a guess | Not used in Capers 1–3. |
| 17 | Suspicion 2 (Whispers) | "One extra witness in each scene" | At the start of each caper in that layer, a local asks a question. Answer in public face; if not, +1 Suspicion | "Extra witness" had no solo rule. |
| 18 | Suspicion 3 (Watched) | One back door watched | Using that back door adds +1 Suspicion. If the layer has no back door yet, the front is watched | "Watched" did nothing before the first back door was earned. |
| 19 | Suspicion 4 (Warrant talk) | Loud caper +1; "back-door use needs a cover check" | All back doors in that layer are watched (+1 per use); a loud caper adds +1 extra | "Cover check" was undefined. This is clear for solo play. |
| 20 | Suspicion thresholds | 0–6; Raid at 6; win drops to 2; loss closes front 2 game days | Kept | Clean Capers 1–3 add 0; sloppy play reaches 2–3. No raid before Caper 4. |
| 21 | Tonic price | 30–50 per bottle | 20 per bottle in every layer (batch of 3 = 60) | 30–50 paid 90–150 for a 30-cost batch. At 20, a batch costs 30 and sells for 60: profit 30. That is 2× the cost, not 3–5×. |
| 22 | Charity day | 50 local money or 1 batch of tonic | 60 local money or 1 batch of tonic | Equals the sale value of a batch (60), so both choices cost the same. Real choice, fair price. |
| 23 | Hospital bill | "a small bill" | 25 local money | Clear number, below a medkit (30), above a resource (10). |
| 24 | Caper 3 haul | 300 in each currency (900 total) | 100 in each currency (300 total) | After Caper 2 the Doctor already has ~$230. 900 made every 60-cost charity day trivial for the rest of the campaign. |
| 25 | Night Jar | Cost not written; 2 min dark | 1 storm charge; 2 min dark kept | Matches Caper 2's "one storm charge is enough". 2 min is enough for 1 prep + 1 action per layer because clone crews follow orders. |
| 26 | Hum rule | "One patient in ten" | The 10th bottle sold or given (any layer) hums; Vex hears it through her Kestrel monitoring contract | A random 1-in-10 might not happen before Caper 4 with only 3–12 bottles. A counter guarantees the hook. |
| 27 | Caper 2 tonic business | Mix and sell before the recipe is stolen | Recipe and 3 bottles are the caper loot; business starts after Caper 2 | The recipe is unlocked by Caper 2. Sales start after 08:25. |
| 28 | Caper 3 Bride | Iron Bride in Modern and Fantasy; truth-twist by guild clerk in Fantasy | Bride and truth-twist in Modern only; Fantasy job is a blessing + poor-box job | One monster on one stage; fits the 6-clone roster. |
| 29 | Caper 3 prerequisite | "At least two clone roles and one clean escape route" | Starter 2 squads cover all three jobs; Modern escapes by the Vault Tunnel, the other two by the Docks back door | Makes the escape route explicit and uses the Caper 1 back door. |
| 30 | Caper 1 Sci-fi job loot | "Take a charged storm jar and a coil of Kestrel cabling" | No charged jar; take Kestrel cabling + dockworker imprint | A free charged jar + the bolt's 2 charges + the optional Fantasy catch (1) = 4 charges. That overflowed 3 jars and broke the "2 charges" reward. |

## 8. Still first-pass guesses (not tested here)

- Quickening (2 Applause), Big Finish (5 Applause), and the Encore interaction with high Applause.
- Upgraded storm rack (5 jars), "steal a storm" once per day.
- One monster on stage per caper.
- Suspicion at 5–6, Raid rewards, front closure for 2 game days.
- Caper 4–6 timers and money. In particular: Caper 4 pulls the breaker at 20:00, but the next B04 window is 42:00. Leave that for a Caper 4 walkthrough.
- B12 open time (6 min) in Caper 6.
- Travel times inside the Hinge (10 s room to room, 1 min to Foundry Row, 3 min to Glasshouse Green / Vault Quarter).
