"""GM follow-up pack for Nightshade Mile (PvPvE club-district raid map).

Writes six markdown files into nightshade_mile/:
  - district_club_district.md  : 9 blocks, 6 venues, alleys, 9 cut-throughs, 5 exfils
  - vault_club_district.md     : the hidden Vault Room, its 3 locks and its loot
  - endings_club_district.md   : the 4 endings, exfil rules and ending matrix
  - night_club_district.md     : the 10-beat raid clock, alarm meter, d6 disruption
  - stats_club_district.md     : 20 light stat blocks (12 named Jackals + 8 mooks)
  - opening_scene_club_district.md : drop-in scene at 23:00
"""

from __future__ import annotations

from pathlib import Path

OUT = Path("nightshade_mile")

# ---------------------------------------------------------------- district key
BLOCKS = [
    ("B1", "Skyrail Station (north gate)", "Ticket hall, platforms, newsstand, two Jackal look-out chairs. Exfil E1 on the north platform. Cut-through P1 to Rat Run."),
    ("B2", "Club Halcyon", "The biggest rave warehouse on the Mile: ticket door, coat cage, dance floor, DJ stage, two bars, VIP mezzanine, Chill Room, keg room, kitchen, breaker room, loading door to Static Lane (P2) and roof stairs to exfil E5. The Vault Room sits under it."),
    ("B3", "The Pit", "Cage fight club: betting window, cage ring with chain-link fence, bar, locker rooms, back office (Rook's room). Passage P3 south to Hush Street."),
    ("B4", "Garage Lift", "Multi-storey car stack: ramps looping up, dead cars for cover, a freight lift at the top. Exfil E3. Passage P4 to Static Lane."),
    ("B5", "Canal Dock", "West edge water: boat lockers, the skiff and boatman Toll. Exfil E2. Sluice gate under the dock opens the water route to the Vault chute. Shock grates in the water."),
    ("B6", "Neon Arcade Market", "Covered market of stalls under a neon roof: Splice's ripperdoc chair, Old Cass's fence stall, noodle counters, lockers. Service bridge P5 to Hotel Velvet."),
    ("B7", "Hotel Velvet", "The Jackals' home base: lobby, bar, lift to the rooms and the penthouse, lobby office (Tally's desk), service stair, roof fire escape. Vanta Six is on the penthouse floor. P6 to Bone Alley."),
    ("B8", "Bone Alley Tenements", "A warren of tiny rooms stacked five high: laundry, chop shop, bunks, roof walkways. Gutter Saint holds the alley below; Nyx Caliber holds the roofs. Passage P7 to Hush Street."),
    ("B9", "Subway Stair, Bassment and the Cannery", "South-east row: Subway Stair with exfil E4; the Bassment rave cave (Mama Ocho's club); the Cannery / Locker Row (Deacon Pale). The Cannery basement hides the tunnel to the Vault Room (P8). Subway passage P9 to Rat Run."),
]

VENUES = [
    ("C1", "B2", "Club Halcyon — rave warehouse", "Dance floor (rave), DJ booth (Sister Static), stage (Moxie Cyan), two bars, VIP mezzanine, Chill Room (Lace Marrow), breaker room, roof (E5).",
     ["HAL-BAR till: 300 chits", "VIP lockers: 2 loot cases", "Chill Room fridge: Hush vials", "Breaker room: power switch (roof pad, vault lock 3)"]),
    ("C2", "B3", "The Pit — cage fight club", "Cage ring, betting window, locker rooms, back office.",
     ["PIT-SAFE: betting safe 600 chits", "Rook's locker: Rook's Knuckle"]),
    ("C3", "B7", "Hotel Velvet — Jackal HQ", "Lobby, bar, lobby office, lift, rooms, penthouse.",
     ["HV-OFFICE: Vault Key in Tally's desk (locked, DC 14)", "HV-PENT: penthouse safe 1,500 chits + Vanta's Signet + Vale's recorder", "Room 4 minibar: med-gel"]),
    ("C4", "B9", "Bassment — rave cave", "Cave dance floor, cave bar, cloakroom, generator nook, one tunnel mouth toward the Cannery.",
     ["BASS-CLOAK: 2 loot cases", "BASS-BAR till: 200 chits"]),
    ("C5", "B6", "Neon Arcade Market", "Stalls, ripperdoc chair, fence stall, lockers, noodle counters.",
     ["MKT-LOCKERS: 1 loot case (DC 13)", "Old Cass's strongbox: 500 chits"]),
    ("C6", "B9", "Cannery / Locker Row", "Locker rows, loading bay, cold room, basement stairs and the hidden vault tunnel.",
     ["CAN-LOCKERS: 3 loot cases", "CAN-COLD: ammo crate + med-gel", "Deacon Pale: Vault Gate Code chip"]),
]

CUTS = [
    ("P1", "Skyrail Station (B1)", "Rat Run", "Staff door behind the newsstand; one flight of steps."),
    ("P2", "Club Halcyon kitchen (B2)", "Static Lane", "Loading door, one Jackal guard, opens from inside only."),
    ("P3", "The Pit back office (B3)", "Hush Street", "Beer cellar hatch, low ceiling."),
    ("P4", "Garage Lift (B4)", "Static Lane", "Break in the wall behind the dead cars."),
    ("P5", "Neon Arcade Market (B6)", "Hotel Velvet service door (B7)", "Covered service bridge over Hush Street, one camera."),
    ("P6", "Hotel Velvet service stair (B7)", "Bone Alley (B8)", "Locks from the alley side, DC 13."),
    ("P7", "Bone Alley Tenements (B8)", "Hush Street / Velvet Row", "Basement laundry chute and fire stairs."),
    ("P8", "Cannery basement (B9)", "Vault Room", "HIDDEN. Marked by a Jackal-ear tag; narrow tunnel, one crawl hatch."),
    ("P9", "Subway Stair (B9)", "Rat Run", "Maintenance door, half blocked by a vending machine."),
]

EXFILS = [
    ("E1", "Skyrail Station", "B1", "North platform.", "10 s in the platform zone, or 5 s with Fast Exfil. The tram sweeps through every 30 min."),
    ("E2", "Canal Dock", "B5", "Boat dock, west edge.", "10 s at Toll's skiff. Toll leaves on the hour and on any 1 on a d6."),
    ("E3", "Garage Lift", "B4", "Top of the car stack.", "10 s in the freight lift. Loud: the lift whine adds +1 alarm while it runs."),
    ("E4", "Subway Stair", "B9", "South edge, under the tracks.", "10 s on the stair landing. Tight corridor, easy to ambush."),
    ("E5", "Rooftop Pad", "B2", "Club Halcyon roof, stairs behind the DJ booth.", "10 s on the pad. The VTOL comes when the zone is held; the climb is the hard part."),
]

ALLEY_NOTES = [
    ("Rat Run", "North-south alley between B1/B5 and B2/B6. Spike strips, Hush-gas vent, Pup Mendoza's look-out post. Passage P1 and P9."),
    ("Bone Alley", "North-south alley between B6/B9 and B3/B7. Proximity mine at the checkpoint, Gutter Saint's corner, Nyx Caliber's sight line from the roofs."),
    ("Static Lane", "North-south alley between B3/B7 and B4/B8. Wanted-scanner cameras; feeds Sister Static's alarm meter."),
    ("Hush Street", "East-west street between row 1 and row 2. Open to fire from both sides; no cover in the middle."),
    ("Velvet Row", "East-west street between row 2 and row 3. Steam vents, noodle cart for cover, tunnel cover from the Cannery."),
]

LOOT_NODES = [
    ("HAL-BAR", "Club Halcyon bar", "300 chits, 1 random club drop"),
    ("HAL-VIP", "Club Halcyon VIP lockers", "2 loot cases (DC 13 lock)"),
    ("PIT-SAFE", "The Pit betting safe", "600 chits"),
    ("HV-OFFICE", "Hotel Velvet lobby office desk", "VAULT KEY (Lock 1), 200 chits"),
    ("HV-PENT", "Hotel Velvet penthouse safe", "1,500 chits, Vanta's Signet, Vale's recorder"),
    ("BASS-CLOAK", "Bassment cloakroom", "2 loot cases"),
    ("MKT-LOCKERS", "Neon Arcade lockers", "1 loot case"),
    ("CAN-LOCKERS", "Cannery Locker Row", "3 loot cases; Deacon Pale's locker holds the VAULT GATE CODE (Lock 2)"),
    ("DJ-BOOTH", "Club Halcyon DJ booth", "Sister Static drops the RAVE OVERRIDE (Lock 3)"),
    ("VAULT", "Vault Room under Club Halcyon", "See vault_club_district.md"),
]


def district_md() -> str:
    L = ["# Nightshade Mile — district key", "",
         "A large labyrinthine cyberpunk club district: 9 blocks, 6 venues, 5 streets and alleys,",
         "9 cut-throughs, 5 exfils and the hidden Vault Room. Map: `map_club_district.svg`.",
         "Club interiors: `map_club_district_interiors.svg`.", "",
         "## The nine blocks", "",
         "| Block | Name | Contents |", "| --- | --- | --- |"]
    for code, name, desc in BLOCKS:
        L.append(f"| **{code}** | {name} | {desc} |")
    L += ["", "## The six venues (C1–C6)", ""]
    for code, block, name, body, loot in VENUES:
        L += [f"### {code} · {name} ({block})", "", body, ""]
        L += ["Loot nodes: " + "; ".join(loot), ""]
    L += ["## Streets and alleys", "", "| Place | Notes |", "| --- | --- |"]
    for name, note in ALLEY_NOTES:
        L.append(f"| **{name}** | {note} |")
    L += ["", "## Covered cut-throughs (P1–P9)", "",
          "These passages loop the maze back on itself. Each one skips a street and a Jackal checkpoint.",
          "", "| Code | From | To | Notes |", "| --- | --- | --- | --- |"]
    for code, a, b, note in CUTS:
        L.append(f"| **{code}** | {a} | {b} | {note} |")
    L += ["", "## Five exfils — leave when you choose", "",
          "All five exfils are open from the 23:00 drop-in. No exfil is locked. A squad stands in the",
          "zone for 10 seconds and leaves with everything it carries (Ending 2, DITCH).", "",
          "| Code | Exfil | Block | Where | Rule |", "| --- | --- | --- | --- | --- |"]
    for code, name, block, where, rule in EXFILS:
        L.append(f"| **{code}** | {name} | {block} | {where} | {rule} |")
    L += ["", "## Loot nodes", "", "| Node | Where | Loot |", "| --- | --- | --- |"]
    for code, where, what in LOOT_NODES:
        L.append(f"| **{code}** | {where} | {what} |")
    L += ["", "## Territory markers (the Velvet Jackals)", "",
          "- **Checkpoints:** Rat Run (Pup Mendoza), Bone Alley (Gutter Saint), Static Lane cameras, Garage Lift ramp.",
          "- **Tag:** a chalk jackal ear on every door the gang owns. On the Vault tunnel hatch (P8) the ear is drawn in cyan.",
          "- **Quiet route for players:** Velvet Row → Cannery basement → P8 tunnel → Vault Room. No checkpoint, but Deacon Pale patrols it.",
          ""]
    return "\n".join(L)


# ---------------------------------------------------------------- vault
VAULT_LOCKS = [
    ("1", "Vault Key", "Vault Key", "Tally Vane — Hotel Velvet lobby office desk (HV-OFFICE), locked DC 14",
     "None. The key is a physical brass key with a jackal-ear bow.",
     "Turns the left drum in 1 action (5 s in real time)."),
    ("2", "Gate Code", "Vault Gate Code chip", "Deacon Pale — Cannery / Locker Row (CAN-LOCKERS)",
     "Wire the chip reader (DC 15 Wirehead check, 30 s) or pull the code from Tally's ledger (DC 14).",
     "Opens the middle drum in 1 action."),
    ("3", "Rave Override", "Rave Override", "Sister Static — Club Halcyon DJ booth",
     "Alternatively power the three breaker boxes: Club Halcyon breaker room, The Pit beer cellar and the Cannery fuse box. Each takes 20 s.",
     "Satisfies the right drum in 1 action."),
]

VAULT_CRATES = [
    ("V1", "Crown plinth", "Crown of the Mile (contract item, 8,000 chits) — carrying it out is Ending 4 LOOT ROOM", "8,000"),
    ("V2", "Weapon crate", "Two prototype rifles (Jackal 'Mile Special', +1), 400 rounds", "2,000"),
    ("V3", "Armor crate", "Jackal's Hide (boss armor, AC 16 light), 2 med-gel", "1,500"),
    ("V4", "Hush case", "6 Hush vials, a Hush-gas grenade", "900"),
    ("V5", "Chit case", "4,000 chits", "4,000"),
]


def vault_md() -> str:
    L = ["# The Vault Room — the loot room you can unlock", "",
         "The Vault Room (the 'Crown Room') is a sealed loot room under Club Halcyon (B2). It has one",
         "door with three locks. All three locks must be satisfied before the door opens.", "",
         "## Finding it", "",
         "- The way in is the hidden tunnel from the Cannery basement (B9, passage P8). A chalk jackal",
         "  ear drawn in **cyan** marks the hatch. Wick the tunnel rat knows it; Splice sells the Crown Pinger.",
         "- Second way in: the hatch in the Club Halcyon breaker room (behind the speaker stacks).",
         "- Searching for the hatch: DC 13 Investigation in the Cannery basement, or ask Wick, or buy the",
         "  Crown Pinger (400 chits) at the market.", "",
         "## The three locks", "",
         "| Lock | Key item | Where to get it | Alternate way | How it opens |",
         "| --- | --- | --- | --- | --- |"]
    for n, title, item, holder, alt, use in VAULT_LOCKS:
        L.append(f"| **Lock {n}** | {title} (`{item}`) | {holder} | {alt} | {use} |")
    L += ["", "### Lock 1 — Vault Key", "", "- Item: `Vault Key`. Carrier: Tally Vane.", "",
          "### Lock 2 — Gate Code", "", "- Item: `Vault Gate Code chip`. Carrier: Deacon Pale. The chip sits in his locker (CAN-LOCKERS).", "",
          "### Lock 3 — Rave Override", "", "- Item: `Rave Override`. Carrier: Sister Static. Alternate: power the three breaker boxes.", "",
          "## Opening the door", "",
          "- With all three locks satisfied, the door takes **20 seconds** to cycle open and wails like a fire",
          "  alarm. The alarm meter goes up **+2** and every Jackal in the district heads for the Cannery.",
          "- If a lock item is brought to the door by any squad, that squad may use it. Items are dropped on",
          "  the floor and can be stolen (PvP).", "",
          "## What is inside", "",
          "| Crate | Name | Contents | Value (chits) |", "| --- | --- | --- | --- |"]
    for code, name, what, val in VAULT_CRATES:
        L.append(f"| **{code}** | {name} | {what} | {val} |")
    L += ["", "## Escape chute", "",
          "- Behind crate V5 a one-way chute drops into the canal beside the Canal Dock (E2). It takes 15 s",
          "  to slide down and comes out in the water 30 ft from Toll's skiff. It is a fast way to DITCH.",
          "- The chute cannot be climbed back up.", "",
          "## Loot room ending check", "",
          "Take the Crown of the Mile (V1) out through **any** exfil, or down the chute to E2. That is",
          "Ending 4 LOOT ROOM (Jackpot). It does not end the raid; the squad may go back for Ending 1.",
          ""]
    return "\n".join(L)


# ---------------------------------------------------------------- endings
ENDINGS = [
    ("1", "TOTAL WIPE (kill all 12 named Jackals)",
     "All 12 named Velvet Jackals are down (the kill board shows 12 of 12), then any squad with the ear tags reaches any exfil and extracts.",
     "Each named Jackal drops a Jackal-ear tag. Twelve tags (together or split across squads at the same exfil) complete the contract. Killing the 12th member starts Total Wipe; the squad still has to leave to bank it. If the clock runs out first, it becomes Ending 3 FAIL.",
     "Contract 10,000 chits (split among squads at the exfil), plus every carried loot case. The Mile flips out of Jackal hands.",
     "By dawn the neon on Hotel Velvet is dark. The rave is still going in Club Halcyon, but the door is open and nobody is charging."),
    ("2", "DITCH (leave by choice)",
     "Any squad stands in any exfil zone for 10 seconds at any time (from 23:00 on) and leaves.",
     "Exfils are by choice: E1–E5 are all open, all night. A squad keeps everything it carries (chits, loot cases, items), even the Crown. No contract bonus. A squad that leaves with zero Jackal kills gets the 'Ghost Ditch' bonus of +500 chits.",
     "Kept loot only (+500 chits for Ghost Ditch).",
     "The squad wakes in a safehouse with full pockets and a short list of things it did not finish."),
    ("3", "FAIL",
     "Any one of: (a) a squad is wiped (all members down and out of respawn tokens), or (b) the raid clock reaches 04:00 (rave shutdown), or (c) the alarm meter reaches 5 and the lockdown fires.",
     "On FAIL the squad loses everything it carries that is not stashed (stashed items stay). Each squad has 2 respawn tokens per member; a token puts a member back at a random exfil after 30 s. Lockdown at 5 alarm: shutters fall on every street, the Jackals get +2 to all attacks and the remaining time is cut to 10 minutes. A squad can still DITCH through an exfil during lockdown if it reaches one.",
     "Nothing. The Jackals keep the Mile and the Crown stays in the Vault Room.",
     "At 04:00 the shutters roll up and the cleaners hose the dance floor. The Jackals post a new jackal-ear tag with your squad's name on it."),
    ("4", "LOOT ROOM (Jackpot)",
     "Satisfy the three locks on the Vault Room door, take the Crown of the Mile (crate V1) and carry it out through any exfil or down the canal chute to E2.",
     "The three locks are the Vault Key (Tally Vane), the Gate Code (Deacon Pale) and the Rave Override (Sister Static), or the three breaker boxes instead of lock 3. Opening the door sets the alarm +2. The Crown is a physical item; whoever holds it can be shot for it.",
     "Crown 8,000 chits + the other four vault crates. Stacks with Ending 1 if the squad also kills all 12 and exfils.",
     "The Outfit pays on the spot. The Crown of the Mile goes into a case, and the Mile's neon looks a little dimmer without it."),
]


def endings_md() -> str:
    L = ["# Endings and exfil rules — Nightshade Mile", "",
         "Four endings. Every one ends the same way: a squad chooses to leave through an exfil,",
         "or the raid ends it for them.", "",
         "## Exfil rules (exits are by choice)", "",
         "- Five exfils: **E1** Skyrail Station, **E2** Canal Dock, **E3** Garage Lift, **E4** Subway Stair,",
         "  **E5** Rooftop Pad. All five are open from 23:00. None is locked.",
         "- A squad chooses when to leave. Stand in an exfil zone for **10 seconds** (5 s with Fast Exfil).",
         "  Taking damage resets the timer. A squad may leave mid-fight, at any time, with any loot.",
         "- Any squad may use any exfil. Two squads in the same zone at once can leave together; they can",
         "  also fight over it (PvP).",
         "- Leaving does not require the objective. That is Ending 2 DITCH.", "",
         "## The four endings", ""]
    for n, title, trigger, rules, payout, epi in ENDINGS:
        L += [f"## Ending {n} — {title}", "",
              f"- **Trigger:** {trigger}",
              f"- **Rules:** {rules}",
              f"- **Payout:** {payout}",
              f"- **Epilogue:** {epi}", ""]
    L += ["## Ending matrix", "",
          "| What the squad did | Ending |", "| --- | --- |",
          "| Killed all 12 named Jackals, then exfil | 1 TOTAL WIPE |",
          "| Killed all 12, opened the Vault Room, carried the Crown out | 1 + 4 (Crown Wipe) |",
          "| Left through any exfil before any objective was done | 2 DITCH |",
          "| Left through any exfil with 0 Jackal kills | 2 DITCH (Ghost Ditch) |",
          "| Opened the Vault Room and carried the Crown out | 4 LOOT ROOM |",
          "| Squad wiped, or clock at 04:00, or alarm meter at 5 | 3 FAIL |", ""]
    return "\n".join(L)


# ---------------------------------------------------------------- night clock
BEATS = [
    (0, "23:00", "Drop-in", "Squads enter from the drop van at the edges of the Mile (B1, B4, B5, B9). Rave doors open. Alarm meter at 0."),
    (1, "23:25", "Warm-up", "Club Halcyon fills; Bassment cave opens. Runners patrol Rat Run and Hush Street."),
    (2, "23:50", "First check", "A Jackal runner sweeps the district. Roll d6 on the disruption table."),
    (3, "00:15", "Rave peak", "The dance floor is packed. Crowd Blend works, gunfire is masked, strobes blur aim (-2 to ranged attacks inside Club Halcyon and Bassment)."),
    (4, "00:40", "Sister Static's set", "The DJ plays the lockdown track. If the alarm meter is 3 or more, shutters test-fire (one round of +1 alarm and noise)."),
    (5, "01:05", "Shift change", "Rook swaps the Pit door for the Garage Lift. Two mooks move from Bone Alley to the Cannery."),
    (6, "01:30", "Halfway", "All exfils still open. Roll d6 on the disruption table. A rival squad may reach the Vault tunnel first."),
    (7, "01:55", "Closing time for the clubs", "The Pit and the market shut; staff leave through Velvet Row. Jackal patrols double in the alleys."),
    (8, "02:20", "The hunt", "The Jackals know squads are inside. Every checkpoint gets a sniper. Alarm meter +1 if any exfil has been used."),
    (9, "03:40", "Last call", "Ten minutes to 04:00 (twice that at the table). Any squad still inside must reach an exfil or FAIL at 04:00."),
]

DISRUPTION = [
    (1, "A rival squad trips the Bone Alley mine. Everyone in the alley hears it: alarm +1, and the squads learn where the rivals are."),
    (2, "Toll's skiff arrives early at the Canal Dock (E2) and waits 5 minutes. A free window to DITCH."),
    (3, "The rave crowd surges out of Club Halcyon onto Hush Street, a moving wall of bodies: great cover, no shooting through it."),
    (4, "Nyx Caliber takes a roof post with a clear line down one street the GM picks. A squad in the open is spotted."),
    (5, "The Skyrail tram stops at E1 for 2 minutes. Any squad there can leave at once."),
    (6, "A Jackal Hound drone loses its owner and locks onto the nearest squad. It follows them until destroyed."),
]

ALARM = [
    (0, "Quiet. The Jackals do not know anyone is inside."),
    (1, "A lookout has called it in. Patrols walk faster."),
    (2, "Buzzer teams move to the last known spot. Vault Room opening sets at least this."),
    (3, "Sister Static watches the Scanners. One shutter test per beat."),
    (4, "Every checkpoint is manned and the Vault door is watched."),
    (5, "LOCKDOWN. Shutters fall, the Jackals get +2 to all attacks, 10 minutes remain. FAIL unless a squad reaches an exfil."),
]


def night_md() -> str:
    L = ["# One night on the Mile — raid clock and disruption", "",
         "The raid runs from the 23:00 drop-in to the 04:00 shutdown, in 10 beats. Use the beats as",
         "turns or as real-time 20-minute blocks.", "",
         "## Raid clock", "",
         "| Beat | Time | Name | What happens |", "| --- | --- | --- | --- |"]
    for n, t, name, text in BEATS:
        L.append(f"| {n} | {t} | {name} | {text} |")
    L += ["", "## d6 disruption (roll at beats 2, 6 and when the night drags)", "",
          "| d6 | Event |", "| --- | --- |"]
    for roll, text in DISRUPTION:
        L.append(f"| {roll} | {text} |")
    L += ["", "## Alarm meter (0–5)", "",
          "- +1: a Jackal look-out spots a squad and lives; a camera on Static Lane sees a squad; an alarm is triggered.",
          "- +2: the Vault Room door opens; a squad is seen inside Hotel Velvet above the lobby.",
          "- −1: all look-outs in a block are down; a camera is shot out; the squad uses a jammer.", "",
          "| Meter | State |", "| --- | --- |"]
    for n, text in ALARM:
        L.append(f"| **{n}** | {text} |")
    L += ["", "## Raves and the night scene", "",
          "- **Club Halcyon** (C1): main rave, 00:15 to 03:30. Strobe, fog, 120+ dB bass. Inside the dance floor,",
          "  Stealth checks are made with advantage and ranged attacks have -2 to hit.",
          "- **Bassment** (C4): smaller cave rave, opens 23:25. Darker, smoke, one narrow exit.",
          "- **The Pit** (C2): cage fights every beat; the crowd roars on a 6 on a d6 and masks gunfire.",
          "- **Market** (C5): stalls close at 01:55. Before that it is the safe-ish place to buy, sell and heal.",
          ""]
    return "\n".join(L)


# ---------------------------------------------------------------- stats
# (name, cr, type, ac, hp, speed, attacks, abilities, tactics, drops, hook)
NPCS = [
    ("Vanta Six", "8", "Human — boss of the Velvet Jackals",
     17, 140, 30,
     "Signet pistol +8 (2d6+4); razor ring +8 (1d8+4)",
     "Command (bonus action: one Jackal within 60 ft attacks); Second Wind (once, 30 HP); Queen's Word (once, a squad she can see must make DC 16 Wis save or lose its next bonus action).",
     "Stays in the Hotel Velvet penthouse with 2 enforcers and a hound. Fights from the lift lobby where cover is thick.", "Vanta's Signet (2,000 chits, opens the penthouse lift), 5,000 chits, ear tag.",
     "She knows which squad is winning and offers a truce that she will break at the Vault door."),
    ("Rook Halloran", "6", "Cyborg — door boss, head enforcer",
     17, 95, 30,
     "Shock maul +7 (1d10+5 lightning); shotgun +6 (2d8, 15 ft cone)",
     "Knockback (hit with maul pushes 10 ft); Cage Master (advantage on attacks inside The Pit ring); Brace (resistance to one ranged hit per round).",
     "Holds The Pit door and the cage; steps down to the Garage Lift at beat 5.", "Rook's Knuckle (+1 brass knuckle), 1,500 chits, ear tag.",
     "He runs a side bet on which squad gets out alive."),
    ("Moxie Cyan", "4", "Human — rave promoter and MC",
     14, 60, 30,
     "SMG +5 (2d6); sonic blast from the mic +5 (2d6 thunder, DC 14 Con half, 15 ft cone, recharge 5-6)",
     "Crowd Call (bonus action: ravers crowd a 10 ft square, difficult terrain); Rally MC (allies within 30 ft get +2 to saves vs fear).",
     "Works the Club Halcyon stage; calls a crowd wall between herself and gunfire.", "Promoter's list (reveals the shutdown beat and the 3 breaker boxes), 900 chits, ear tag.",
     "She will sell out Sister Static for a first-class ticket out of the city."),
    ("Deacon Pale", "5", "Human — quartermaster",
     15, 75, 30,
     "Rivet rifle +6 (2d8+2); cutter +5 (1d8+3)",
     "Field Repairs (bonus action: set up a 1-use auto-turret, 10 HP); Quartermaster (allies in 30 ft get +1 damage).",
     "Patrols Cannery / Locker Row and the P8 vault tunnel. Falls back to the Vault door to defend it.", "Vault Gate Code chip, 1,200 chits, key to Locker Row, ear tag.",
     "His locker has a crate of prototype rifles he keeps off the books."),
    ("Sister Static", "5", "Cyborg — DJ and signals",
     14, 65, 30,
     "Arc pistol +5 (2d6+1); feedback burst +5 (3d6 lightning, DC 15 Con half, 20 ft radius, recharge 5-6)",
     "Rave Override (action: fires the Club Halcyon lockdown shutters once, alarm +2, 2 rounds); Mix (bonus action: change the track, pick stealth advantage or +1 alarm for the next round).",
     "Stays in the DJ booth above the dance floor, 15 ft up behind the speaker stacks.", "Rave Override, 1,000 chits, ear tag.",
     "She built the Vault door's third lock and resents that Deacon Pale takes the credit."),
    ("Tally Vane", "3", "Human — bookkeeper",
     13, 45, 30,
     "Holdout pistol +4 (1d6+2); ledger slash +4 (1d4+1)",
     "Run (Dash as a bonus action when below half HP); Pawn Luck (once, reroll a failed save).",
     "Works the Hotel Velvet lobby office; runs for the lift and the penthouse when shot at.", "Vault Key, Hotel Velvet ledger (records every Jackal's post), 700 chits, ear tag.",
     "Her ledger is the fastest way to find all 12 named Jackals."),
    ("Gutter Saint", "5", "Human — street boss",
     15, 80, 30,
     "Machete +6 (1d8+4); hand crossbow +5 (1d6+3)",
     "Alley Fighter (advantage on attacks in alleys and cut-throughs); Whistle (action: 2 runners arrive in 1 round).",
     "Holds the Bone Alley checkpoint; uses the P6 door and the tenement laundry chute to flank.", "900 chits, street map (shows P1-P9), ear tag.",
     "He has a truce with the tunnel rats and will not hunt anyone inside the Ditch."),
    ("Nyx Caliber", "6", "Cyborg — sniper",
     15, 70, 30,
     "Long rifle +8 (2d10+4, 150/600 ft); knife +5 (1d4+3)",
     "Steady Aim (bonus action: +2 to next shot); Roof Step (move over roofs at speed); Tracer (hit target is outlined to all Jackals for 1 round).",
     "Bone Alley tenement roofs, then The Pit roof, moving between shots.", "Nyx's scope (ignores half cover), 1,100 chits, ear tag.",
     "She never fires without a spotter; kill Pup Mendoza and her shots come slower."),
    ("Kilowatt Brask", "6", "Cyborg — heavy",
     18, 110, 25,
     "Rivet hammer +7 (1d12+5); arc gauntlet +7 (1d8+3 lightning)",
     "Rivet shield (while braced, resistance to ranged weapon damage); Charge (move 20 ft in a line, DC 14 Str or knocked prone).",
     "Guards the Garage Lift ramp and the freight lift (E3). Slow to turn.", "Rivet shield plate, 1,300 chits, ear tag.",
     "The lift only runs if Brask's key fob is in it, or on a DC 15 Tech check."),
    ("Lace Marrow", "4", "Human — chemist",
     13, 55, 30,
     "Chem thrower +5 (2d6 poison, 15 ft cone, DC 14 Con half, recharge 5-6); scalpel +4 (1d4+2)",
     "Hush Gas (action: 15 ft cloud, DC 14 Con or poisoned 1 min and cannot shout for help); Gas Mask (immune to Hush).",
     "Works the Chill Room off Club Halcyon; retreats to the breaker room and defends the roof stairs.", "Hush vial x2, Hush-gas grenade, 800 chits, ear tag.",
     "Lace knows a fourth way into the Vault Room: the breaker-room hatch."),
    ("Pup Mendoza", "3", "Human — look-out captain",
     13, 50, 35,
     "Pipe pistol +4 (1d6+2); shock baton +4 (1d6+2)",
     "Look-out Call (action: alarm +1 and 3 runners arrive in 1 round); Scurry (Disengage as a bonus action).",
     "Skyrail Station, then Rat Run. Whistles first, fights only if cornered.", "Look-out whistle (blow it: one runner arrives), 600 chits, ear tag.",
     "Pup is 16 and wants out of the gang; Wick is a friend."),
    ("Old Cass", "4", "Human — fence",
     14, 60, 30,
     "Sawed-off +5 (2d6, 10 ft); cane sword +5 (1d6+3)",
     "Fence's Eye (sees loot nodes through walls within 30 ft); Stash (one extra loot case on the stall).",
     "Sells at the market stall until 01:55, then locks up and heads for Hotel Velvet.", "1,000 chits, one random loot case, ear tag.",
     "Cass will buy anything, including the Crown, and asks no questions about the tags."),
    ("Jackal Runner", "1/2", "Human — rank and file",
     12, 22, 35,
     "Pipe pistol +4 (1d6+2); baton +4 (1d6+2)",
     "Pack (advantage when an ally is within 5 ft).",
     "Patrols in pairs on Rat Run, Hush Street and Velvet Row; runs to whistle.", "50 chits, ear tag.",
     "One of them is always sent to call for help."),
    ("Jackal Gunner", "1", "Human — rank and file",
     13, 30, 30,
     "SMG +5 (2d6, 30 ft), 3 bursts per reload",
     "Spray (reaction: fire at a second target in a 15 ft cone when two squads are close).",
     "Holds the Club Halcyon doors and the Market lockers.", "120 chits, ammo box, ear tag.",
     "Never checks the coat cage behind them."),
    ("Jackal Rave Buzzer", "1", "Human — crowd fighter",
     12, 28, 35,
     "Shock baton +4 (1d6+2 lightning)",
     "Crowd Blend (advantage on Stealth in a rave crowd); Buzzer (hit: target drops whatever it holds on a failed DC 12 Con save).",
     "Moves inside the Club Halcyon and Bassment dance floors; fights only in the crowd.", "80 chits, backstage pass (opens the DJ booth stair), ear tag.",
     "Takes bribes to 'not see' a squad for one round."),
    ("Jackal Lookout", "1/2", "Human — spotter",
     12, 20, 35,
     "Light pistol +3 (1d6+1); alarm horn",
     "Horn (action: alarm +1, every Jackal in the block knows the squad's square); Bolt (Dash when first hit).",
     "Sits at checkpoints and on the P1/P4 stairs; never holds ground.", "40 chits, whistle, ear tag.",
     "Carries a matchbook with the breaker box locations."),
    ("Jackal Chemist", "1", "Human — Hush thrower",
     12, 26, 30,
     "Hush grenade +4 (2d6 poison, DC 13 Con half, 10 ft radius, 2 per fight); knife +4 (1d4+1)",
     "Gas Mask (immune to Hush); Vanish (bonus action: smoke puff, 10 ft, heavily obscured).",
     "Guards the Chill Room and the Bassment generator nook.", "Hush vial, 90 chits, ear tag.",
     "Sells Hush to anyone, including rival squads."),
    ("Jackal Enforcer", "3", "Human — shield and shotgun",
     16, 55, 25,
     "Shotgun +5 (2d8, 15 ft cone); shield bash +5 (1d6+3, DC 13 Str or prone)",
     "Shield Wall (+2 AC against ranged attacks from the front); Hold the Line (allies behind get half cover).",
     "Escorts Vanta Six, holds the Penthouse lift and the Vault door.", "300 chits, armor plate, ear tag.",
     "Two of them are always at the Hotel Velvet lift."),
    ("Jackal Sniper", "3", "Human — roof shooter",
     14, 40, 30,
     "Rifle +6 (2d10+3, 150/600 ft)",
     "Careful Shot (bonus action: aim, +2 to hit); Roof Step.",
     "Bone Alley roofs and the Cannery gantry.", "350 chits, scope, ear tag.",
     "Laser sight gives their position away one round before they fire."),
    ("Jackal Hound", "2", "Drone — attack hound",
     14, 35, 40,
     "Shock bite +5 (2d6 lightning); ram +5 (1d6+2)",
     "Pack Tactics (advantage when another Hound is within 5 ft); Lock-on (bonus action: mark one target, +2 to track it).",
     "Prowls in pairs in the alleys and follows any marked squad.", "Drone core (250 chits).",
     "Its core can be ripped out and re-leashed (see the Familiar generator)."),
]


def stats_md() -> str:
    L = ["# Nightshade Mile — stat blocks", "",
         "20 light 5e-compatible blocks: 12 named Velvet Jackals and 8 rank-and-file types.",
         "Downing a named Jackal gives the squad a **Jackal-ear tag** (needed for Ending 1 TOTAL WIPE).", ""]
    for name, cr, typ, ac, hp, spd, attacks, abilities, tactics, drops, hook in NPCS:
        L += [f"### {name} — CR {cr} ({typ})", "",
              f"- **AC** {ac} · **HP** {hp} · **Speed** {spd} ft.",
              f"- **Attacks:** {attacks}",
              f"- **Abilities:** {abilities}",
              f"- **Tactics:** {tactics}",
              f"- **Drops:** {drops}",
              f"- **Hook:** {hook}", ""]
    return "\n".join(L)


# ---------------------------------------------------------------- opening scene
def opening_md() -> str:
    L = ["# Opening scene — drop-in, 23:00", "",
         "**Where:** the back of the squad's drop van, parked at the edge of Nightshade Mile.",
         "**When:** 23:00, beat 0 of the raid clock. The rave doors are opening.", "",
         "## Read aloud", "",
         "> The van doors open on a wall of bass. Ahead, the Mile glows: nine blocks of neon, wet streets",
         "> and six clubs, with a chalk jackal ear sprayed on every door. The Velvet Jackals own this",
         "> street, and tonight they are throwing their biggest rave of the year. Your handler taps the",
         "> dashboard. 'Five ways out of the Mile, all open. The Jackals' twelve names are on your list.",
         "> There is also a vault under Club Halcyon that nobody has opened. When you leave is up to you.'", "",
         "## What the squad sees at the edge", "",
         "- **North (B1):** Skyrail Station, exfil E1. Two look-out chairs by the ticket hall.",
         "- **West (B5):** the Canal Dock and Toll's skiff, exfil E2.",
         "- **East (B4):** the Garage Lift, exfil E3, Brask's ramp.",
         "- **South (B9):** the Subway Stair, exfil E4, and the glow of the Bassment cave rave.",
         "- **Centre (B2):** Club Halcyon, the rave warehouse. Its roof pad is exfil E5.", "",
         "## Five player options", "",
         "1. **Walk in the front of Club Halcyon.** Fastest to the rave, the DJ booth and the Vault tunnel. Guards at the ticket door.",
         "2. **Go round the back through Static Lane (P2).** Quiet loading door into the kitchen; one guard.",
         "3. **Take the market first.** Buy from Splice and Old Cass, heal, and ask Wick about the hidden tunnel.",
         "4. **Hit a club for quick loot, then DITCH at the nearest exfil.** Ends the raid early with Ending 2.",
         "5. **Go for the names.** Use Tally's ledger or the street map to find all 12 Jackals for Ending 1.", "",
         "## NPC lines", "",
         "- **Toll (Canal Dock):** 'Skiff leaves on the hour. Or sooner, if you pay.'",
         "- **Splice (Market):** 'You want the Crown Pinger? 400 chits. It points at what the Jackals buried.'",
         "- **Wick (Market, under a stall):** 'There is a door in the Cannery basement. Cyan ear. You did not hear it from me.'",
         "- **Pup Mendoza (Skyrail):** 'No squads on the Mile tonight. Turn around.'", "",
         "## Three hooks to start the raid", "",
         "1. **Contract:** the Outfit pays 10,000 chits for Total Wipe, and 8,000 for the Crown.",
         "2. **Personal:** one squad member owes the Jackals money; Vanta Six's Signet clears the debt.",
         "3. **Trap:** Inspector Vale's recorder is in the Penthouse safe, and he wants it before 04:00.", ""]
    return "\n".join(L)


def main() -> None:
    OUT.mkdir(exist_ok=True)
    files = {
        "district_club_district.md": district_md(),
        "vault_club_district.md": vault_md(),
        "endings_club_district.md": endings_md(),
        "night_club_district.md": night_md(),
        "stats_club_district.md": stats_md(),
        "opening_scene_club_district.md": opening_md(),
    }
    for name, text in files.items():
        (OUT / name).write_text(text, encoding="utf-8")
        print(f"Wrote {OUT / name}")


if __name__ == "__main__":
    main()
