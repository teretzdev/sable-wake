"""Generate the Tiddy Mountain follow-up pack (GM reference markdown files).

Writes into tiddy_mountains/:
  back_rooms_strip_club.md      22 back rooms behind the hall-wing doors (contents, inside handle, hook)
  keys_secrets_strip_club.md    keys, codes and the secrets sheet
  night_strip_club.md           "one night at the club" hour-by-hour timeline
  stats_strip_club.md           stat blocks for the 21 named staff
  opening_scene_strip_club.md   session-one opening scene at the front door

All content is deterministic and game-ready. Keep it tasteful.
"""

from __future__ import annotations

from pathlib import Path

OUT = Path("tiddy_mountains")

# ------------------------------------------------------------------ back rooms
# (code, location text, name, contents, inside handle (who opens), hook)
BACK_ROOMS = [
    ("A1", "Hall 1, top wall, door 1 (west end)", "OLD WALK-IN COOLER",
     "Dead cooler, wire shelves, spare glassware, two empty kegs",
     "Marnie", "The compressor hums even though it is unplugged; it covers the sound of a door closing."),
    ("A2", "Hall 1, top wall, door 2", "COAT & LINEN STORE",
     "Spare coats, lost umbrellas, folded linens, rail of branded jackets",
     "Penny", "The real lost-and-found box is kept here; a dancer's locket is at the bottom."),
    ("A3", "Hall 1, top wall, door 3", "COIN & TILL ROOM",
     "Counting table, coin bags, two old tills, adding machine",
     "Vesper", "Friday's drop bags are still on the table, counted twice."),
    ("A4", "Hall 1, top wall, door 4", "FUSE & BREAKER CLOSET",
     "Breaker panels, stage-light dimmers, cable trays",
     "Vex", "One breaker is taped on and labelled 'HALL WING - DO NOT'."),
    ("A5", "Hall 1, top wall, door 5", "OLD DRESSING ROOM",
     "Dead-bulb mirrors, one chair, rail of torn costumes",
     "Neon", "Fresh lipstick on one mirror; a name written in the dust is the missing dancer's."),
    ("A6", "Hall 1, top wall, door 6 (the example door on the map)", "COSTUME ARCHIVE",
     "Costume trunks, feathered fans, old headliner posters",
     "Sapphire", "A trunk marked for the last lead has been opened from the inside."),
    ("A7", "Hall 1, top wall, door 7 (east end, near the dead end)", "SERVICE & CLEANING CLOSET",
     "Service-bot charging dock, mop sinks, barrels of cleaner",
     "an unnamed service android", "An android stands in the dark dock; it turns its head when the light comes on."),
    ("B1", "Hall 1, bottom wall, door 1 (west end, near the stairs)", "WINE & CHAMPAGNE CAGE",
     "Wire cage, reserve bottles, champagne racks",
     "Vesper", "The best vintage is kept for Donnie's rifle buyers."),
    ("B2", "Hall 1, bottom wall, door 2", "OLD STAGE FLATS",
     "Stacked plywood flats, painted backdrops, loose timber",
     "Neon", "A good hiding spot; a backdrop leans over a gap in the wall."),
    ("B3", "Hall 1, bottom wall, door 3", "RIFLE CASE VAULT (OVERFLOW)",
     "Hard rifle cases, desiccant packs, serial-number ledger",
     "Donnie Draco", "One case is open and the foam is empty."),
    ("B4", "Hall 1, bottom wall, door 4", "VENTILATION & DUCT ROOM",
     "Large ducts, fan motors, a loose grille",
     "Hilde", "Voices from the Main Bar come through the grille; you can hear the bar from here."),
    ("B5", "Hall 1, bottom wall, door 5", "RECORDS ROOM",
     "Filing cabinets, payroll binders, old ledgers",
     "Donnie Draco", "A ledger shows payments to a name that is not on the roster."),
    ("B6", "Hall 1, bottom wall, door 6", "OVERFLOW LOCKER ROOM",
     "Narrow dancer lockers, a bench, shoe rack",
     "Ruby Static", "One locker is freshly taped shut."),
    ("B7", "Hall 1, bottom wall, door 7", "SOUND & LIGHT STORE",
     "Spare speakers, cable coils, spare mic, gel filters",
     "Vex", "A spare mic is live and feeding the DJ booth."),
    ("B8", "Hall 1, bottom wall, door 8", "DISUSED OFFICE",
     "Dusty desk, dead phone, old safe with no dial, framed staff photo",
     "Hilde", "The staff photo shows the club before the Velvet Lounge was built, with a door that is not on the map."),
    ("B9", "Hall 1, bottom wall, door 9 (near the dead end)", "RIFLE LOADING BAY",
     "Sealed roll-up shutter, loading marks on the floor, trolley, crates",
     "Donnie Draco and Otis", "The shutter opens onto a sealed service tunnel where the armoured van backs up."),
    ("C1", "Hall 2, west wall, door 1 (north end)", "PUMP & BOILER ROOM",
     "Hot-water tanks, boiler, loud pipes",
     "Hilde", "The noise hides footsteps."),
    ("C2", "Hall 2, west wall, door 2", "DISUSED RESTROOM",
     "Tiled stalls, OUT OF ORDER sign, one working tap",
     "an unnamed service android", "A clean towel and fresh water: someone still uses this room."),
    ("C3", "Hall 2, west wall, door 3 (near the dead end)", "DRY GOODS STORE",
     "Paper towels, napkins, bulk cans, spare menus",
     "Cherry", "The stock list does not match the shelves."),
    ("D1", "Hall 2, east wall, door 1 (near the branch top)", "CABLE & SERVER CLOSET",
     "Network rack, CCTV junction box, labelled cables",
     "Hilde", "One camera feed from the Back-of-House Staff Hall is unplugged."),
    ("D2", "Hall 2, east wall, door 2", "SAFE ROOM",
     "Reinforced door, cot, water cans, monitor on the Manager's Office",
     "Donnie Draco", "Donnie's panic room; the monitor shows the office safe."),
    ("D3", "Hall 2, east wall, door 3 (near the dead end)", "DEAD-FILE STORE",
     "Boxes of old receipts, a shredder, empty rifle crates",
     "Donnie Draco", "The shredder is still warm."),
]

# ------------------------------------------------------------------ keys
# (item, held by, opens, kept where)
KEYS = [
    ("Front door key", "Bruno", "Main entrance doors, from outside", "On Bruno's belt (outside only)"),
    ("Back exit key", "Otis", "Back exit at the west end of the Back-of-House Staff Hall", "On Otis's belt (outside only)"),
    ("Manager's office key", "Donnie Draco; spare with Hilde", "Manager's Office door",
     "Donnie's pocket; spare in Hilde's desk in Security/CCTV"),
    ("Office safe key", "Donnie Draco", "Safe in the Manager's Office", "Donnie's pocket"),
    ("Safe code (4 digits)", "Donnie Draco and Hilde", "Safe in the Manager's Office",
     "Donnie's memory; sealed envelope taped under Hilde's console"),
    ("Till / cash-drop key", "Vesper; spare with Donnie", "Bar tills and the drop box",
     "Vesper's apron; spare in the office safe"),
    ("Wine cage key", "Vesper; spare with Marnie", "Back room B1, Wine & Champagne Cage (inside handle)",
     "Vesper's key ring; spare behind the Velvet Bar"),
    ("Stockroom key", "Vesper", "Stockroom off the Back-of-House Staff Hall", "Hook behind the Main Bar"),
    ("CCTV cabinet key", "Hilde", "CCTV monitors and recorder in Security/CCTV", "Hilde's belt"),
    ("DJ booth key", "Vex", "DJ booth", "Vex's neck lanyard"),
    ("Sound-system override key", "Vex only", "Full sound and light override in both big halls",
     "Vex's neck lanyard (see the Magic Item requirement)"),
    ("Dressing room key", "Neon; Sapphire has one", "Dressing Room", "Neon's belt; Sapphire's bag"),
    ("VIP room keys", "Sable", "VIP Rooms 1-4 and the Champagne Room", "Podium drawer; master card with Hilde"),
    ("Master key card", "Hilde", "All VIP rooms and the Champagne Room", "Locked drawer in Security/CCTV"),
    ("Rifle case keys", "Donnie Draco", "Rifle cases in the Manager's Office and back room B3", "Donnie's pocket"),
    ("Loading-bay padlock key", "Otis", "B9 Rifle Loading Bay shutter padlock (inside side)", "Otis's belt"),
    ("Break-glass fire release", "Hilde only",
     "Releases every electronic lock in the club, the 22 hall doors included, for 60 seconds; raises every alarm",
     "Red box in Security/CCTV"),
]

# (secret, who knows, how it leaks, what it is worth)
SECRETS = [
    ("Someone skims the till on Fridays.", "Vesper",
     "She counts the drop bags herself; she tells Donnie only with proof.", "A favor from Vesper"),
    ("A rifle crate is short by three.", "Donnie Draco",
     "Otis suspects from the loading marks on the bay floor.", "Leverage over Donnie"),
    ("The missing dancer left through a hall door in the wing.", "Sapphire",
     "She saw the door of A5 open from the inside.", "The first real lead"),
    ("A CCTV feed from the Back-of-House Staff Hall is unplugged.", "Hilde",
     "The bad cable is in back room D1.", "A blind spot for one scene"),
    ("Vex's parrot repeats what is said in the DJ booth.", "Vex",
     "It says a number and a name when the booth is quiet.", "A clue with feathers"),
    ("The Champagne Room's best vintage is kept for rifle buyers.", "Sable",
     "She pours it only when Donnie nods.", "A way into the rifle trade"),
    ("Sable is paying off a debt to Donnie.", "Sable and Donnie",
     "Her host tips never stay in her pocket.", "A hold over the VIP host"),
    ("Penny's lost-and-found holds a locket with the missing dancer's real name.",
     "Penny (does not know its value)", "The box is in back room A2, not at the coat check.", "A key to the dancer's past"),
    ("The Safe Room (D2) exists and only Donnie can open it from inside.", "Hilde and Donnie",
     "Its monitor line shows up on the CCTV console.", "A bolt-hole to corner Donnie"),
    ("Bruno lets one regular in without the cover charge.", "Penny",
     "She marks the headcount every night.", "A hold over Bruno"),
    ("A signal from one dancer's implant is relayed out of the building.", "Neon",
     "She saw the ping on the lighting console's network page.", "A tracker plot"),
    ("The old staff photo in B8 shows a door that is not on any map.", "anyone who looks",
     "The photo hangs in the Disused Office.", "A hidden room to find"),
]


def back_rooms_md() -> str:
    lines = [
        "# Tiddy Mountain — the 22 back rooms behind the hall-wing doors",
        "",
        "The lower Dead-End Hall Wing has 22 doors: 16 along Hall 1 (7 on the top wall,",
        "9 on the bottom wall) and 6 along Hall 2 (3 on each wall). Each door opens onto",
        "one back room. Every door is locked from the hall side, so a person in the hall",
        "cannot go through. Each door has an inside handle, and the staff member listed",
        "below can open it from the room side and step into the hall.",
        "",
        "Door codes match the walls on `map_strip_club.svg`:",
        "",
        "- **A1–A7**: Hall 1, top wall, west to east.",
        "- **B1–B9**: Hall 1, bottom wall, west to east.",
        "- **C1–C3**: Hall 2, west wall, north to south.",
        "- **D1–D3**: Hall 2, east wall, north to south.",
        "",
        "| Door | Where on the map | Room | Contents | Inside handle (who steps out) | Hook |",
        "| --- | --- | --- | --- | --- | --- |",
    ]
    for code, where, name, contents, who, hook in BACK_ROOMS:
        lines.append(f"| **{code}** | {where} | **{name}** | {contents} | {who} | {hook} |")
    lines += [
        "",
        "## How to use the back rooms",
        "",
        "- A hall-side key does not exist. The only way through a door is for someone",
        "  on the room side to open it. That is why the doors are sealed from the hall.",
        "- A player who waits in the hall may see a door open: pick the room, roll a d6,",
        "  and on a 4 or more the listed staff member steps out (or a sound comes from",
        "  inside on a 1 or 2).",
        "- The rooms are small (about 15 by 20 ft) and have no other exit, except B9",
        "  (the sealed loading tunnel) and B4 (a voice grille to the Main Bar).",
        "- The staff roster says who is posted where. Anyone in a back room is off",
        "  their post, so a missing staff member can be a clue.",
        "",
    ]
    return "\n".join(lines)


def keys_secrets_md() -> str:
    lines = [
        "# Tiddy Mountain — keys, codes and secrets",
        "",
        "## Keys and codes",
        "",
        "| Item | Held by | Opens | Kept where |",
        "| --- | --- | --- | --- |",
    ]
    for item, held, opens, kept in KEYS:
        lines.append(f"| **{item}** | {held} | {opens} | {kept} |")
    lines += [
        "",
        "### Hall-wing door handles (no hall-side key exists)",
        "",
        "The 22 hall doors are locked from the hall side. Each has one inside handle.",
        "",
        "| Door | Room | Who can open it from inside |",
        "| --- | --- | --- |",
    ]
    for code, _where, name, _contents, who, _hook in BACK_ROOMS:
        lines.append(f"| **{code}** | {name} | {who} |")
    lines += [
        "",
        "## Secrets sheet",
        "",
        "| Secret | Who knows | How it can leak | What it is worth |",
        "| --- | --- | --- | --- |",
    ]
    for secret, who, leak, worth in SECRETS:
        lines.append(f"| {secret} | {who} | {leak} | {worth} |")
    lines += [
        "",
        "## Rules to keep the plot honest",
        "",
        "- A secret moves only when a player asks the right person or finds the item.",
        "- Named staff do not all tell the truth. Roll or decide before the scene.",
        "- Hilde can open every VIP door and the CCTV cabinet. Vex alone holds the",
        "  sound override. Donnie alone can open the Safe Room from inside.",
        "- The break-glass release is a last resort: it opens the 22 hall doors for 60",
        "  seconds and sets off every alarm in the club.",
        "",
    ]
    return "\n".join(lines)


# ------------------------------------------------------------------ night timeline
TIMELINE = [
    ("16:30", "Deliveries at the back", [
        "Liquor truck backs up to the back exit; Otis signs the sheet outside.",
        "Marnie and Vesper check the order into the Kitchen / Bar-back and the Stockroom.",
        "Donnie's armoured van never comes before dark.",
    ]),
    ("17:00", "Opening crew clocks in", [
        "Donnie Draco is in the Manager's Office, door shut.",
        "Hilde starts the CCTV wall in the Security/CCTV room; Greta walks the Grand Stage Hall.",
        "Vesper opens the Main Bar; Marnie opens the oval Velvet Bar.",
        "Penny takes coat check; Sable sets the host podium in the Entrance Foyer.",
        "Neon checks the Main Stage, the runway and Stage 2.",
    ]),
    ("18:00", "Pre-shift and dancer call", [
        "Staff meal in the Staff Break Room; Pippa and Cherry set the floor stations.",
        "Dancers arrive at the Dressing Room; Sapphire runs the order for the night.",
        "Vex powers up the DJ booth and tests lights and sound in both big halls.",
        "Onyx unlocks VIP Rooms 1-4 and the Champagne Room.",
        "Ruby Static checks the Private Dance Booths.",
    ]),
    ("18:30", "Ready for doors", [
        "Service androids cycle through the Service & Cleaning Closet (back room A7).",
        "Table candles lit in both big halls; bar fruit cut; ice stocked.",
    ]),
    ("19:00", "Doors open", [
        "Bruno takes the front door and curb (outside). Otis takes the back exit (outside).",
        "Sable works the host podium and picks out the VIPs early.",
        "Penny logs coats; the queue runs down the foyer past the waiting seats.",
    ]),
    ("20:00", "First show", [
        "Sapphire opens on the Main Stage; Cherry Noir on the runway.",
        "Dahlia Dusk holds Stage 2 in the Velvet Lounge.",
        "Cherry and Pippa work the floors; Greta stays near the stage rail.",
    ]),
    ("21:00", "Peak hour", [
        "Both big halls are full; the foyer queue is short and loud.",
        "Sable seats VIPs in VIP Rooms 1 and 2; Ruby Static takes VIP 3 and 4.",
        "Onyx drifts between the VIP corridor and the Back-of-House Staff Hall.",
        "Hilde watches the floor cameras and the VIP corridor.",
    ]),
    ("22:00", "Headliner set", [
        "Vex runs lights and sound from the DJ booth; Neon cues from the stage edge.",
        "VIP doors shut; Sable keeps the keys.",
        "The Champagne Room fills for bottle service.",
    ]),
    ("23:00", "VIP hour", [
        "Sable and Ruby Static are tied up in the VIP rooms and the Champagne Room.",
        "Onyx holds the VIP corridor; Greta holds the Stage Hall floor.",
        "Vesper and Cassis push the top shelf at the Main Bar.",
    ]),
    ("00:00", "Late crowd", [
        "Dancers rotate through the stages and the booths.",
        "Lola Lumen works the Velvet Lounge floor; Ivy Volt takes the runway again.",
        "A first brawl can start near the stage rail; Greta moves in, Hilde calls it.",
    ]),
    ("01:30", "Last call", [
        "Vesper and Cassis close out the tills; drop bags go to the Coin & Till Room (A3).",
        "Vex starts the slow set; the floor thins.",
    ]),
    ("02:00", "Close", [
        "Bruno clears the curb; Sable and Penny cash out coat check.",
        "Neon locks the Dressing Room; Vex powers down the DJ booth.",
        "Onyx walks the Back-of-House Staff Hall and back exit.",
    ]),
    ("02:15", "Cash-up", [
        "Donnie in the office; Vesper brings the drop bags.",
        "Hilde plays back the CCTV from the night.",
    ]),
    ("03:00", "Lock-up", [
        "Bruno locks the front; Otis locks the back exit; Onyx kills the floor lights.",
        "On the last round, a service android steps out of a hall door in the wing.",
        "The building settles. The 22 hall doors are shut and dark.",
    ]),
]

DISRUPTION = [
    "A crate is missing from the rifle loading bay (B9).",
    "A dancer does not come back from the VIP corridor.",
    "The DJ booth loses power; Vex reaches for the override key.",
    "A door in the Dead-End Hall Wing opens from the inside at the wrong hour.",
    "Hilde finds a camera feed dark and sends Greta to look.",
    "A regular tries to pay with a name that is not his.",
]


def night_md() -> str:
    lines = [
        "# Tiddy Mountain — one night at the club (timeline)",
        "",
        "A normal Friday night, hour by hour, with where the named staff should be.",
        "Use it to run a session clock, or as a background the players can break.",
        "",
    ]
    for time, title, bullets in TIMELINE:
        lines.append(f"## {time} — {title}")
        lines.append("")
        for b in bullets:
            lines.append(f"- {b}")
        lines.append("")
    lines += [
        "## Ways a normal night goes wrong (d6)",
        "",
        "| d6 | What happens | Where it starts |",
        "| --- | --- | --- |",
    ]
    places = [
        "Rifle Loading Bay (B9) / Manager's Office",
        "VIP corridor / Champagne Room",
        "DJ booth, Grand Stage Hall",
        "Hall 1, Dead-End Hall Wing",
        "Security/CCTV room",
        "Bar, Grand Stage Hall",
    ]
    for i, (ev, place) in enumerate(zip(DISRUPTION, places), 1):
        lines.append(f"| {i} | {ev} | {place} |")
    lines += [
        "",
        "Midnight, 1:30, and 2:15 are the best moments to roll. On a 1-3 the night stays",
        "calm; on a 4-6 the event happens and the clock moves on.",
        "",
    ]
    return "\n".join(lines)


# ------------------------------------------------------------------ stat blocks
# 5e-compatible light blocks. One dict per named staff member.
NPCS = [
    dict(name="Donnie Draco", role="Human male — owner and high-powered rifle dealer", place="Manager's Office",
         cr="5 (1,800 XP)", ac=14, hp=75, speed="30 ft.",
         stats="STR 12 · DEX 14 · CON 14 · INT 16 · WIS 14 · CHA 17",
         attacks="Heavy pistol +5, 2d8+2 piercing, range 30/90 ft. · Rifle from the office case +5, 2d10+2 piercing, range 80/240 ft., reload 2",
         traits="Ledger Mind: advantage on checks about money, debts and rifle sales. · Owner's Authority: staff and androids of the club obey a direct order unless it puts them in clear danger. · Panic Route: can reach the Safe Room (D2) in 2 rounds from the office.",
         skills="Deception +6, Insight +5, Intimidation +6, Persuasion +6",
         gear="Fine suit, signet ring, office key ring, safe key, heavy pistol",
         tactics="Talks first and lets Hilde or Greta step in. Falls back to the office safe, then the Safe Room, if a fight turns.",
         hook="He keeps one rifle case short and one ledger hidden."),
    dict(name="Vesper", role="Robotic female — head bartender", place="Main Bar, Grand Stage Hall",
         cr="3 (700 XP)", ac=15, hp=52, speed="30 ft.",
         stats="STR 14 · DEX 16 · CON 14 · INT 14 · WIS 12 · CHA 16",
         attacks="Bar blade +5, 1d6+2 slashing · Throw glass +5, 1d4+3 bludgeoning, range 20/60 ft.",
         traits="Robot: does not eat, drink or sleep; advantage on saves against poison and charm. · Bar Sight: sees every hand on the Main Bar; cannot be surprised while behind it. · Counts Everything: knows the till to the coin.",
         skills="Insight +3, Intimidation +5, Perception +3",
         gear="Apron with key ring, bar blade, a rag that is always clean",
         tactics="Keeps pouring and calls for Greta. Uses the bar as cover and never leaves it.",
         hook="She knows who skims the till and waits for the right moment to say so."),
    dict(name="Cassis", role="Robotic female — bartender", place="Main Bar, Grand Stage Hall",
         cr="1 (200 XP)", ac=13, hp=30, speed="30 ft.",
         stats="STR 12 · DEX 14 · CON 12 · INT 12 · WIS 12 · CHA 13",
         attacks="Bar blade +3, 1d6+1 slashing · Throw glass +4, 1d4+2 bludgeoning",
         traits="Robot: does not eat, drink or sleep. · Fast Hands: can serve two drinks as one action.",
         skills="Perception +3, Performance +3",
         gear="Apron, bar blade, bottle opener",
         tactics="Calls Vesper or Greta, then keeps serving. Will not swing first.",
         hook="She remembers every order a VIP has ever made."),
    dict(name="Marnie", role="Robotic female — bartender", place="oval Velvet Bar, Velvet Lounge",
         cr="1 (200 XP)", ac=13, hp=30, speed="30 ft.",
         stats="STR 12 · DEX 14 · CON 12 · INT 12 · WIS 13 · CHA 13",
         attacks="Bar blade +3, 1d6+1 slashing · Throw glass +4, 1d4+2 bludgeoning",
         traits="Robot: does not eat, drink or sleep. · Lounge Ear: advantage on Perception checks in the Velvet Lounge.",
         skills="Insight +3, Perception +3",
         gear="Apron, key to the wine cage (spare), bar blade",
         tactics="Stays behind the oval bar and talks people down before she calls Greta.",
         hook="She checks the wine cage on her rounds and noticed a bottle moved."),
    dict(name="Cherry", role="Robotic female — cocktail server", place="Grand Stage Hall floor",
         cr="1/2 (100 XP)", ac=12, hp=18, speed="35 ft.",
         stats="STR 10 · DEX 14 · CON 11 · INT 11 · WIS 12 · CHA 13",
         attacks="Serving tray +3, 1d4+2 bludgeoning · Kick +3, 1d4+2 bludgeoning",
         traits="Robot: does not eat, drink or sleep. · Tray Balance: advantage on checks to carry drinks through a crowd.",
         skills="Acrobatics +4, Perception +3",
         gear="Serving tray, order pad, bottle opener",
         tactics="Ducks out of a fight and fetches Greta. Knows every table by number.",
         hook="She knows which table paid in cash and which one did not."),
    dict(name="Pippa", role="Robotic female — cocktail server", place="Velvet Lounge floor",
         cr="1/2 (100 XP)", ac=12, hp=18, speed="35 ft.",
         stats="STR 10 · DEX 14 · CON 11 · INT 11 · WIS 12 · CHA 13",
         attacks="Serving tray +3, 1d4+2 bludgeoning · Kick +3, 1d4+2 bludgeoning",
         traits="Robot: does not eat, drink or sleep. · Quiet Step: advantage on Stealth checks in the Velvet Lounge.",
         skills="Acrobatics +4, Stealth +4",
         gear="Serving tray, order pad, corkscrew",
         tactics="Alerts Marnie and slips toward the door for Onyx.",
         hook="She saw a VIP leave the Champagne Room with a rifle case."),
    dict(name="Vex", role="Human male — DJ, minor cybernetic audio implant", place="DJ booth, Grand Stage Hall",
         cr="2 (450 XP)", ac=12, hp=33, speed="30 ft.",
         stats="STR 9 · DEX 14 · CON 12 · INT 16 · WIS 12 · CHA 13",
         attacks="Taser baton +4, 1d4+2 lightning, shock DC 12 · Improvised cable +4, 1d4+2 bludgeoning",
         traits="Audio Implant: advantage on hearing-based Perception; can hear a whisper across the booth. · Sound Override: with the override key, can cut or boost all sound and light in both big halls for 1 minute. · Booth Shut: the DJ booth door locks from inside.",
         skills="Arcana +5, Insight +3, Perception +5, Performance +5",
         gear="Override key on a lanyard, headphones, taser baton, spare mic",
         tactics="Locks the booth, hits the strobe-and-alarm control, and calls Hilde. Avoids a fist fight.",
         hook="His parrot repeats the last thing said in the booth."),
    dict(name="Neon", role="Robotic female — stage manager", place="Main Stage, runway, Stage 2, Dressing Room",
         cr="1 (200 XP)", ac=13, hp=27, speed="30 ft.",
         stats="STR 11 · DEX 14 · CON 12 · INT 13 · WIS 13 · CHA 13",
         attacks="Headset boom mic +3, 1d4+1 bludgeoning · Flashlight +3, 1d4+1 bludgeoning",
         traits="Robot: does not eat, drink or sleep. · Cue Caller: can give one ally advantage on a check or attack once per round while she can see them.",
         skills="Acrobatics +4, Investigation +3, Perception +3",
         gear="Headset, cue sheet, dressing room key, lighter",
         tactics="Calls cues, pulls the curtain, and gets dancers off the stage. Never fights alone.",
         hook="She saw the ping from a dancer's implant on the console network page."),
    dict(name="Hilde", role="Robotic female — head of security", place="Security/CCTV room",
         cr="5 (1,800 XP)", ac=17, hp=82, speed="30 ft.",
         stats="STR 16 · DEX 14 · CON 16 · INT 15 · WIS 15 · CHA 13",
         attacks="Multiattack: two strikes. · Shock baton +6, 1d6+4 bludgeoning plus 1d6 lightning, DC 13 or stunned. · Stun pistol +5, DC 13 Constitution, range 30 ft.",
         traits="Robot: does not eat, drink or sleep; advantage on saves against poison and charm. · Camera Wall: can see any room with a working camera; gives allies in those rooms +2 on Perception. · Master Card: opens every VIP door and the CCTV cabinet. · Fire Release: one use of the break-glass release (all electronic locks open 60 seconds, all alarms sound).",
         skills="Athletics +6, Insight +5, Investigation +5, Perception +6",
         gear="Security uniform, shock baton, stun pistol, master key card, CCTV cabinet key, break-glass key",
         tactics="Directs Greta and Onyx by radio, seals the VIP corridor, then moves in with the shock baton. Goes for the biggest threat first.",
         hook="She suspects the BOH camera was unplugged on purpose."),
    dict(name="Greta", role="Robotic female — inside bouncer", place="Grand Stage Hall floor",
         cr="4 (1,100 XP)", ac=16, hp=68, speed="30 ft.",
         stats="STR 17 · DEX 13 · CON 15 · INT 10 · WIS 12 · CHA 11",
         attacks="Multiattack: two strikes. · Slam +6, 1d8+4 bludgeoning · Grab +6, target is grappled (escape DC 14)",
         traits="Robot: does not eat, drink or sleep; advantage on saves against poison and charm. · Floor Presence: advantage on Intimidation checks on the Grand Stage Hall floor. · Bodyguard: can take a hit for an adjacent staff member as a reaction.",
         skills="Athletics +6, Intimidation +4, Perception +3",
         gear="Club security jacket, radio, zip ties, shock knuckles",
         tactics="Steps between the brawl and the stage, grabs the loudest person, walks them to the foyer. Calls Hilde before it gets big.",
         hook="She has a standing order to keep the runway clear, even from staff."),
    dict(name="Onyx", role="Robotic female — inside bouncer", place="VIP rooms and Back-of-House Staff Hall",
         cr="4 (1,100 XP)", ac=16, hp=68, speed="30 ft.",
         stats="STR 16 · DEX 14 · CON 15 · INT 11 · WIS 13 · CHA 10",
         attacks="Multiattack: two strikes. · Slam +6, 1d8+4 bludgeoning · Shock baton +6, 1d6+4 bludgeoning plus 1d6 lightning",
         traits="Robot: does not eat, drink or sleep; advantage on saves against poison and charm. · Corridor Watch: advantage on Perception in the VIP corridor and the Back-of-House Staff Hall. · Quiet: advantage on Stealth in dim halls.",
         skills="Athletics +6, Insight +3, Perception +5, Stealth +4",
         gear="Security jacket, radio, shock baton, VIP pass",
         tactics="Holds the VIP corridor and checks every door. Will not leave a VIP door unguarded.",
         hook="She saw someone step into the Back-of-House Staff Hall from the stairs at 03:00."),
    dict(name="Bruno", role="Human male — door bouncer (outside only)", place="Front door, curb, parking",
         cr="3 (700 XP)", ac=14, hp=52, speed="30 ft.",
         stats="STR 16 · DEX 12 · CON 14 · INT 10 · WIS 11 · CHA 12",
         attacks="Multiattack: two strikes. · Slam +5, 1d6+3 bludgeoning · Grab +5, target is grappled (escape DC 13)",
         traits="Outside Only: stays at the door, curb and parking; enters the foyer only to hand someone to Penny or Hilde. · Door Sense: advantage on Insight when someone tries to talk their way in.",
         skills="Athletics +5, Intimidation +4, Perception +3",
         gear="Long coat, flashlight, front door key, radio, brass knuckles",
         tactics="Blocks the door with his body and calls Hilde. Will not chase into the club.",
         hook="He lets one regular in without the cover charge."),
    dict(name="Otis", role="Human male — door bouncer (outside only)", place="Back exit, loading area, staff door",
         cr="3 (700 XP)", ac=14, hp=52, speed="30 ft.",
         stats="STR 16 · DEX 12 · CON 15 · INT 10 · WIS 12 · CHA 10",
         attacks="Multiattack: two strikes. · Slam +5, 1d6+3 bludgeoning · Wrench +5, 1d6+3 bludgeoning",
         traits="Outside Only: works the back exit and loading area; seldom goes on the floor. · Loading Marks: advantage on Investigation checks on the bay floor and tyre tracks.",
         skills="Athletics +5, Investigation +3, Perception +3",
         gear="Work jacket, back exit key, loading-bay padlock key, flashlight, wrench",
         tactics="Holds the back door and the bay. Calls Onyx or Hilde; never leaves the exit open.",
         hook="He knows the loading marks do not match the number of crates."),
    dict(name="Penny", role="Robotic female — coat check", place="Entrance Foyer coat check",
         cr="1/2 (100 XP)", ac=12, hp=18, speed="30 ft.",
         stats="STR 9 · DEX 13 · CON 11 · INT 12 · WIS 13 · CHA 13",
         attacks="Coat hook +3, 1d4+1 piercing · Pepper spray (one use), DC 11 Constitution or blinded 1 minute",
         traits="Robot: does not eat, drink or sleep. · Perfect Memory: remembers every coat, every face and every ticket in the foyer.",
         skills="Insight +3, Perception +4, Sleight of Hand +3",
         gear="Ticket book, coat hooks, pepper spray, lost-and-found list",
         tactics="Crouches behind the counter and calls Sable or Bruno.",
         hook="Her lost-and-found box is in back room A2, and a locket is in it."),
    dict(name="Sable", role="Human dancer — VIP host", place="Host podium, Entrance Foyer; VIP Rooms 1-2, Champagne Room",
         cr="2 (450 XP)", ac=13, hp=33, speed="30 ft.",
         stats="STR 10 · DEX 15 · CON 12 · INT 13 · WIS 14 · CHA 17",
         attacks="High heel +4, 1d4+2 piercing · Pepper spray (one use), DC 11 or blinded 1 minute",
         traits="Read the Room: advantage on Insight to judge who is worth the VIP rooms. · VIP Keys: opens VIP Rooms 1-4 and the Champagne Room with her key ring.",
         skills="Deception +5, Insight +5, Persuasion +7, Sleight of Hand +4",
         gear="Key ring, podium tablet, pepper spray, evening bag",
         tactics="Smiles, sells a bottle, and calls Onyx before trouble starts. Never fights in a VIP room.",
         hook="She is paying off a debt to Donnie and would trade a favor to clear it."),
    dict(name="Sapphire", role="Human dancer, minor cybernetic implants — troupe leader", place="Main Stage, Grand Stage Hall",
         cr="2 (450 XP)", ac=13, hp=30, speed="35 ft.",
         stats="STR 11 · DEX 16 · CON 12 · INT 12 · WIS 13 · CHA 16",
         attacks="High kick +5, 1d6+3 bludgeoning · Stage blade (hidden) +5, 1d4+3 piercing",
         traits="Stage Presence: advantage on Performance and Intimidation checks while on a stage. · Implants: advantage on Acrobatics and saves against being knocked prone.",
         skills="Acrobatics +7, Insight +3, Performance +7, Persuasion +5",
         gear="Stage costume, hidden blade, dance shoes, dressing room key",
         tactics="Pulls the troupe off the stage and to the Dressing Room. Fights only to cover a dancer's exit.",
         hook="She saw the door of A5 open from the inside the night the dancer vanished."),
    dict(name="Cherry Noir", role="Human dancer, minor cybernetic implants", place="Grand Stage Hall",
         cr="1 (200 XP)", ac=12, hp=22, speed="35 ft.",
         stats="STR 10 · DEX 15 · CON 11 · INT 11 · WIS 12 · CHA 14",
         attacks="High kick +4, 1d6+2 bludgeoning · Throw shoe +4, 1d4+2 bludgeoning",
         traits="Implants: advantage on Acrobatics checks. · Troupe Loyal: will not talk about another dancer to a stranger.",
         skills="Acrobatics +6, Performance +5, Stealth +4",
         gear="Costume, spare shoes, phone",
         tactics="Runs to Sapphire or Greta. Throws things and keeps her distance.",
         hook="She saw a VIP take a photo of the runway that he should not have."),
    dict(name="Lola Lumen", role="Human dancer, minor cybernetic implants", place="Velvet Lounge floor",
         cr="1 (200 XP)", ac=12, hp=22, speed="35 ft.",
         stats="STR 10 · DEX 15 · CON 11 · INT 11 · WIS 13 · CHA 15",
         attacks="High kick +4, 1d6+2 bludgeoning · Heel +4, 1d4+2 piercing",
         traits="Implants: advantage on Perception checks in dim light. · Lounge Regulars: knows most Velvet Lounge regulars by name.",
         skills="Insight +3, Performance +6, Perception +4",
         gear="Costume, phone, small mirror",
         tactics="Chats her way out of trouble and signals Marnie or Onyx.",
         hook="She heard a regular say the club will change owners before the month ends."),
    dict(name="Ivy Volt", role="Human dancer, minor cybernetic implants", place="Grand Stage Hall runway",
         cr="1 (200 XP)", ac=12, hp=22, speed="35 ft.",
         stats="STR 10 · DEX 16 · CON 11 · INT 11 · WIS 12 · CHA 14",
         attacks="High kick +4, 1d6+2 bludgeoning · Taser glove (one charge), DC 12 Constitution or stunned",
         traits="Implants: advantage on Acrobatics checks. · Runway Mouse: advantage on Stealth while in the stage rail area.",
         skills="Acrobatics +6, Performance +5, Stealth +5",
         gear="Costume, taser glove, spare batteries",
         tactics="Ducks behind the DJ booth and bangs on the door for Vex.",
         hook="She saw someone crawl under the runway rail during the headliner set."),
    dict(name="Dahlia Dusk", role="Human dancer, minor cybernetic implants", place="Stage 2, Velvet Lounge",
         cr="1 (200 XP)", ac=12, hp=22, speed="35 ft.",
         stats="STR 10 · DEX 15 · CON 11 · INT 12 · WIS 13 · CHA 14",
         attacks="High kick +4, 1d6+2 bludgeoning · Whip of silk +4, 1d4+2 slashing",
         traits="Implants: advantage on saves against being frightened. · Calm Under Lights: advantage on Concentration checks.",
         skills="Performance +6, Insight +3, Persuasion +4",
         gear="Costume, silk sash, phone",
         tactics="Keeps the crowd's eyes on the stage while others move, then slips to the bar.",
         hook="She saw Ruby Static talking to a man who never came into the light."),
    dict(name="Ruby Static", role="Human dancer, minor cybernetic implants", place="Private Dance Booths 1-3, VIP Rooms 3-4",
         cr="2 (450 XP)", ac=13, hp=27, speed="35 ft.",
         stats="STR 11 · DEX 16 · CON 12 · INT 12 · WIS 13 · CHA 15",
         attacks="High kick +5, 1d6+3 bludgeoning · Hidden shiv +5, 1d4+3 piercing",
         traits="Implants: advantage on Acrobatics checks; a radio ping can be traced with a DC 14 Investigation check. · Booth Watcher: can lock a dance booth door from inside in one action.",
         skills="Acrobatics +6, Insight +4, Performance +5, Stealth +4",
         gear="Costume, hidden shiv, locker key, phone",
         tactics="Locks the booth, calls Onyx, and keeps the customer calm until help comes.",
         hook="Neon saw a signal from Ruby's implant being relayed out of the building."),
]


def stats_md() -> str:
    lines = [
        "# Tiddy Mountain — stat blocks for the 21 named staff",
        "",
        "Light 5e-compatible blocks. Each NPC lists armor class, hit points, speed,",
        "ability scores, attacks, traits, skills, gear, tactics and a hook.",
        "Stats are sized so the club staff can be a threat without being a TPK:",
        "the androids fight to hold a door, the humans fight only when cornered.",
        "Adjust numbers to fit your table.",
        "",
        "## Quick reference",
        "",
        "| Name | Role | Post | CR | AC | HP |",
        "| --- | --- | --- | --- | --- | --- |",
    ]
    for n in NPCS:
        short = n['role'].split('\u2014')[-1].split(' - ')[-1].strip()
        lines.append(f"| **{n['name']}** | {short} | {n['place']} | {n['cr']} | {n['ac']} | {n['hp']} |")
    lines += ["", "## Full stat blocks", ""]
    for n in NPCS:
        lines += [
            f"### {n['name']} — CR {n['cr']}",
            f"*{n['role']} · posted at: {n['place']}*",
            "",
            f"- **AC** {n['ac']} · **HP** {n['hp']} · **Speed** {n['speed']}",
            f"- **Abilities:** {n['stats']}",
            f"- **Attacks:** {n['attacks']}",
            f"- **Traits:** {n['traits']}",
            f"- **Skills:** {n['skills']}",
            f"- **Gear:** {n['gear']}",
            f"- **Tactics:** {n['tactics']}",
            f"- **Hook:** {n['hook']}",
            "",
        ]
    lines += [
        "## Running the staff in a fight",
        "",
        "- Inside security androids (Hilde, Greta, Onyx) hold doors and call for each other.",
        "  They do not chase a target into a dead-end hall.",
        "- Men on staff (Donnie, Vex, Bruno, Otis) fight only when cornered or when the",
        "  club is directly threatened. Bruno and Otis stay outside unless called in.",
        "- The robots do not tire, so a long fight favors the club. Give the players a",
        "  way out: a deal, a VIP favor, or the fire release.",
        "- Named dancers are not soldiers. Use them as witnesses and messengers first.",
        "",
    ]
    return "\n".join(lines)


# ------------------------------------------------------------------ opening scene
def opening_scene_md() -> str:
    return "\n".join([
        "# Tiddy Mountain — session one opening scene: the front door",
        "",
        "Setup: it is 21:40 on a Friday night. The players stand on the curb outside",
        "Tiddy Mountain. The queue is short but loud. The bass from the Grand Stage Hall",
        "is a heartbeat through the wall. Read the box aloud, then let them act.",
        "",
        "## Read aloud",
        "",
        "> The sign over the door says TIDDY MOUNTAIN in pink neon, with one letter",
        "> buzzing. A line of people waits behind a velvet rope. A big man in a long coat",
        "> stands at the door with his arms crossed and a radio on his shoulder. He does",
        "> not smile. Behind him, through the glass, a woman in a red jacket sits at a small",
        "> desk with a stack of tickets. Beyond her, the lights of a much bigger room.",
        ">",
        "> A woman in a hooded coat stands just outside the rope, talking fast and low to",
        "> the man at the door. He shakes his head. She says, 'He told me to come tonight.'",
        "> The man at the door says, 'Then he can come and get you hisself.'",
        "",
        "## Who is here",
        "",
        "- **Bruno**, male door bouncer, at the main door (outside only). He checks the",
        "  line, keeps the curb clear and calls Hilde on the radio if a problem grows.",
        "- **Penny**, coat-check android, behind her counter in the Entrance Foyer.",
        "- **Sable**, VIP host, at the podium inside the foyer. She watches the queue and",
        "  picks out who is worth a VIP room.",
        "- **Hilde**, head of security android, in the Security/CCTV room. She sees the",
        "  players on the door camera before they see her.",
        "- Through the foyer door: the Central Hall, and the first rise of the bass.",
        "",
        "## What the players can do",
        "",
        "1. **Join the queue.** Cost: 20 credits each at the rope (Bruno collects). Penny",
        "   takes coats. Sable greets them and names the cover charge and the VIP price.",
        "2. **Talk to the hooded woman.** She is a dancer's sister. She says her sister",
        "   went into a VIP room three nights ago and never came out. She has a photo.",
        "3. **Talk to Bruno.** A DC 13 Persuasion or a bribe (50 credits) gets a hint:",
        "   'Ask Sable who paid cash on Tuesday.' A threat gets a radio call to Hilde.",
        "4. **Go around the back.** A DC 14 Stealth check past the parking lot finds Otis",
        "   at the back exit and the loading area. He does not let anyone in the back door",
        "   without a staff name and a radio call.",
        "5. **Ask for Donnie.** Bruno says the owner is busy. Sable says the same, with a",
        "   smile. Hilde is the only one who can pass the request on.",
        "",
        "## What each NPC says",
        "",
        "- **Bruno:** 'Cover is 20. Keep the line moving. Don't touch the door.'",
        "- **Penny:** 'Ticket, please. I remember every coat. I will remember yours.'",
        "- **Sable:** 'First time? The main bar is on the left. VIP is by invitation, but",
        "  I can be persuaded.'",
        "- **Hilde (over the desk speaker):** 'Sable, the woman outside is back. Do not",
        "  let her in the booth corridor.'",
        "",
        "## First hooks (pick one or offer all three)",
        "",
        "- **The locket.** Penny mentions that a dancer's locket is in the lost-and-found",
        "  box. The box is not at coat check. It is in a back room off the lower hall.",
        "- **The short crate.** Otis at the back exit is uneasy about loading marks that",
        "  do not match the crates he moved this afternoon.",
        "- **The job.** The hooded woman has 200 credits and a photo. She wants someone",
        "  to find out what happened to her sister inside the club.",
        "",
        "## End the scene with a push",
        "",
        "When the players get through the door (paid, persuaded or sneaked), cut to the",
        "Grand Stage Hall: Sapphire is on the Main Stage, the Main Bar is three deep, and",
        "Hilde's voice comes over the foyer speaker: 'Greta, foyer. Now.' The first scene",
        "of the night has begun. See `night_strip_club.md` for the clock.",
        "",
    ])


def main() -> None:
    OUT.mkdir(exist_ok=True)
    files = {
        "back_rooms_strip_club.md": back_rooms_md(),
        "keys_secrets_strip_club.md": keys_secrets_md(),
        "night_strip_club.md": night_md(),
        "stats_strip_club.md": stats_md(),
        "opening_scene_strip_club.md": opening_scene_md(),
    }
    for name, content in files.items():
        p = OUT / name
        p.write_text(content, encoding="utf-8")
        print(f"Wrote {p} ({p.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
