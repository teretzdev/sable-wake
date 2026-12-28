"""Generate the plan for Nightshade Mile: a PvPvE looter-shooter club district.

Every WorldSmith generator gets its own distinct, self-contained prompt.
Writes nightshade_mile/plan_club_district.json and runbook_club_district.md.

The elements requested by the user are saved explicitly:
  - PvPvE looter-shooter multiplayer raid environment (squads of players vs the
    rival gang and vs each other)
  - one large, labyrinthine cyberpunk map: a club district in the city
  - a rival gang (the Velvet Jackals), their territory, their clubs, raves and
    night scene
  - multiple endings: kill all gang members (Total Wipe), ditch them (Ditch),
    fail (Fail), and unlock a hidden loot room (Loot Room / Jackpot)
  - exits ("exfils") are by choice: five exfils, all open, leave when you choose
"""

from __future__ import annotations

import time
from pathlib import Path

from .catalog import GeneratorCatalog
from .models import Plan, Requirement
from .adapter import WorldsmithAdapter

# Where every result from this plan is saved (local theme folder; no website).
SAVE_PATH = "saved_items/NightshadeMile/"
SAVE_ITEM = "NightshadeMile"

VENUE = (
    "Nightshade Mile is a nine-block club district in a cyberpunk city, built as a "
    "PvPvE looter-shooter raid map for 2-6 squads of 1-4 players each. Squads drop "
    "in at 23:00, fight the rival gang (the Velvet Jackals) and each other, grab "
    "loot, and leave through any of five exfils when they choose. "
    "THE MAP is one large, dense maze: nine blocks split by narrow streets and "
    "covered cut-throughs, six clubs and venues (Club Halcyon rave warehouse, The "
    "Pit fight club, Hotel Velvet and its penthouse, Bassment rave cave, the Neon "
    "Arcade market, the Cannery / Locker Row), dark alleys (Rat Run, Bone Alley, "
    "Static Lane), the Canal Dock on the west edge, Skyrail Station on the north "
    "gate, the Subway on the south edge, and a rooftop pad. "
    "THE RIVAL GANG is the Velvet Jackals: they run every club, the raves, the "
    "drug trade and the arms cache on the Mile. Twelve named Jackals lead a rank "
    "and file of runners, gunners, buzzers, lookouts, chemists, enforcers, snipers "
    "and hound drones. "
    "RAVES AND NIGHT SCENE: a rave runs all night in Club Halcyon and the Bassment "
    "cave; strobe lights, bass, fog, packed dance floors and loud music hide "
    "movement and gunfire. "
    "ENDINGS (chosen by the players): Total Wipe (kill all 12 named Jackals, then "
    "exfil), Ditch (leave through any exfil at any time and keep what you carry), "
    "Fail (squad wiped, raid clock hits 04:00, or the lockdown meter fills), and "
    "Loot Room (find the hidden Vault Room under Club Halcyon, open its three "
    "locks, and exfil with the Crown of the Mile). "
    "EXFILS ARE BY CHOICE: five exfils (Skyrail Station, Canal Dock, Garage Lift, "
    "Subway Stair, Rooftop Pad) are open from the start; squads choose when and "
    "where to leave. Keep it tasteful and game-ready."
)

GOAL = (
    "Plan Nightshade Mile, a PvPvE looter-shooter multiplayer raid map: one large "
    "labyrinthine cyberpunk club district, a rival gang (the Velvet Jackals) and "
    "their territory, raves and night scene, multiple endings (kill all gang "
    "members, ditch them, fail, unlock a hidden loot room) and exfils that players "
    "choose to use."
)

# (id index, generator, prompt, dependencies, priority)
REQS = [
    (0, "World",
     "Create the map and location key for Nightshade Mile, a PvPvE looter-shooter "
     "raid map: a large, labyrinthine cyberpunk club district in the lower city, for "
     "2-6 squads of 1-4 players. Lay it out as nine blocks cut by narrow streets and "
     "covered cut-throughs that loop back on themselves: (1) Skyrail Station and the "
     "north gate; (2) Club Halcyon, a huge rave warehouse with a dance floor, DJ "
     "stage, bars, mezzanine, chill room, breaker room and roof access; (3) The Pit, a "
     "cage fight club; (4) the multi-storey Garage Lift; (5) the Canal Dock on the "
     "west edge; (6) the Neon Arcade covered market; (7) Hotel Velvet with a lobby, "
     "bar, rooms and a penthouse; (8) the Bone Alley tenements, a warren of tiny "
     "rooms; (9) the Subway station, the Bassment rave cave and the Cannery / Locker "
     "Row. Add dark alleys named Rat Run, Bone Alley and Static Lane, plus a hidden "
     "service tunnel from the Cannery basement to the sealed Vault Room under Club "
     "Halcyon. Mark five exfils: E1 Skyrail Station, E2 Canal Dock, E3 Garage Lift, "
     "E4 Subway Stair, E5 Rooftop Pad. All five are open from the start; squads leave "
     "when they choose. Mark the Velvet Jackals' territory: checkpoints, look-out "
     "posts, the tag they spray on walls, and the twelve named members' posts. For "
     "every block, club, alley and exfil list its contents, entrances, cover, loot "
     "nodes and hazards.",
     (), 1),

    (1, "NPC",
     "Create the cast of Nightshade Mile, a cyberpunk club district held by the "
     "rival gang the Velvet Jackals. Named Jackals (12, one line each plus full "
     "profile): Vanta Six, the boss called the Queen of the Mile (Hotel Velvet "
     "penthouse); Rook Halloran, door boss and head enforcer (The Pit cage); Moxie "
     "Cyan, rave promoter and MC (Club Halcyon stage); Deacon Pale, quartermaster "
     "(Cannery / Locker Row; carries the Vault Gate Code); Sister Static, DJ and "
     "signals (Club Halcyon DJ booth; carries the Rave Override); Tally Vane, "
     "bookkeeper (Hotel Velvet lobby office; carries the Vault Key); Gutter Saint, "
     "street boss (Bone Alley); Nyx Caliber, sniper (tenement rooftops); Kilowatt "
     "Brask, heavy (Garage Lift); Lace Marrow, chemist who cooks the drug Hush "
     "(Club Halcyon chill room); Pup Mendoza, lookout captain (Skyrail Station and "
     "Rat Run); Old Cass, fence (Neon Arcade market). Neutrals (5): Mama Ocho, owner "
     "of the Bassment rave cave; Splice, market ripperdoc and vendor; Toll, canal "
     "boatman who runs exfil E2; Wick, a tunnel rat kid who knows the vault tunnel; "
     "Inspector Vale, a corrupt Night Watch cop who wants the Jackals gone. For "
     "each give name, role, appearance, personality, gear, a secret, a hook, and "
     "for the Jackals what they drop when downed. Say who carries each of the three "
     "vault-lock items and where they are posted. Kept tasteful.",
     ("req-0",), 1),

    (2, "Group",
     "Create the factions of Nightshade Mile, a PvPvE club-district raid map. "
     "Factions: the Velvet Jackals (the rival gang that holds the clubs, raves, Hush "
     "trade and arms cache); the player squads (rival looter squads, PvP threat, "
     "truce or betray); the club owners and staff who just want the night to end; "
     "the Night Watch (underfunded city police, paid to stay out); the market "
     "fences and ripperdocs of the Neon Arcade; the tunnel rats who live under the "
     "district; and the Outfit, an outside buyer paying for the Crown of the Mile. "
     "For each give name, purpose, members, territory inside the district, allies, "
     "enemies, and how they react to a squad during a raid.",
     ("req-1",), 2),

    (3, "Shop",
     "Create the black-market vendor kiosks inside Nightshade Mile, a PvPvE club "
     "district: Splice's ripperdoc chair in the Neon Arcade market, Old Cass's "
     "fence stall in the market, Toll's boat locker at the Canal Dock, and a vending "
     "row in the Subway station. Sell weapons, ammo, armor plates, med-gel, hacker "
     "keys, silencers, a one-use jammer and the 'Crown Pinger' that points to the "
     "Vault Room. Give prices in chits, stock, and 5 rumors overheard at the stalls "
     "about the Jackals, the vault locks and which exfil is quiet tonight.",
     ("req-0",), 2),

    (4, "Encounter",
     "Stage 6 PvPvE encounters across Nightshade Mile, a cyberpunk club district: "
     "(1) a firefight on the Club Halcyon dance floor during the rave peak, with "
     "strobe, fog and loud bass; (2) a three-way stand-off at the Canal Dock between "
     "two player squads, Jackal runners and the boatman Toll; (3) a cage brawl in "
     "The Pit; (4) a sniper duel on the Bone Alley tenement roofs; (5) a squad "
     "holding the Vault Room door while the Jackals try to break in; (6) a contested "
     "exfil at the Subway Stair. For each give setup, enemies, environment, player "
     "choices, tactics and reward. Remember exfils are always open and players may "
     "walk away from any fight.",
     ("req-1", "req-2"), 2),

    (5, "Quest",
     "Create 5 raid contracts for squads dropping into Nightshade Mile, a PvPvE club "
     "district: (1) Total Wipe: down all twelve named Velvet Jackals and exfil; "
     "(2) Ditch: steal any marked loot case from a club and leave through any exfil; "
     "(3) Crown Run: find the hidden Vault Room under Club Halcyon, collect the "
     "Vault Key, the Gate Code and the Rave Override, open the door and exfil with "
     "the Crown of the Mile; (4) Night Watch: get Inspector Vale's recorder out of "
     "the Hotel Velvet penthouse; (5) Tunnel Rats: escort Wick through the service "
     "tunnel before the Jackals seal it. For each give hook, objectives, stages, "
     "rewards and complications.",
     ("req-1", "req-3"), 3),

    (6, "Story",
     "Create the raid arc for Nightshade Mile, a cyberpunk club district held by the "
     "Velvet Jackals on the night of their biggest rave. Build the premise, the ten "
     "raid beats from drop-in at 23:00 to the 04:00 shutdown, the four endings and "
     "how they branch: Total Wipe (all twelve named Jackals down, then exfil), Ditch "
     "(any squad leaves through any exfil by choice, keeping what it carries), Fail "
     "(squad wiped, clock runs out, or lockdown meter fills) and the Loot Room "
     "ending (open the hidden Vault Room with its three locks and carry the Crown of "
     "the Mile out). Give themes and an epilogue for each ending.",
     ("req-0", "req-5"), 3),

    (7, "Monster",
     "Create the rank-and-file forces of the Velvet Jackals in Nightshade Mile, a "
     "PvPvE club-district raid map: Jackal Runner, Jackal Gunner, Jackal Rave Buzzer "
     "(fights in crowds with a shock baton), Jackal Lookout (spike trap caller), "
     "Jackal Chemist (throws Hush gas), Jackal Enforcer (shield and shotgun), Jackal "
     "Sniper (rooftops), and the Jackal Hound (an attack drone). For each give name, "
     "type, description, abilities, AI tactics, where it patrols in the district and "
     "what loot it drops.",
     ("req-0",), 2),

    (8, "Trap",
     "Create security hazards for Nightshade Mile, a PvPvE club district: spike "
     "strips and Hush-gas vents in Rat Run, a proximity mine at the Bone Alley "
     "checkpoint, a strobe-and-shutter lockdown in Club Halcyon that fires when the "
     "alarm meter reaches 5, a laser fence in front of the Vault Room, shock grates "
     "in the Canal Dock water, a collapsible fire escape on the Hotel Velvet roof, "
     "and wanted-scanner cameras on Static Lane. For each give trigger, effect, "
     "disarm method, alarm value added and damage.",
     ("req-0",), 2),

    (9, "Puzzle",
     "Create 5 puzzles for Nightshade Mile, a PvPvE club district: (1) the three "
     "locks on the Vault Room door, opened with the Vault Key from Tally Vane, the "
     "Gate Code from Deacon Pale and the Rave Override from Sister Static, or by "
     "powering three breaker boxes; (2) the DJ light console in Club Halcyon that "
     "drops the lockdown shutters if played in the right order; (3) the Canal Dock "
     "sluice gate that opens the water route to the Vault Room chute; (4) a hidden "
     "door in the Cannery basement marked by a Jackal-ear tag; (5) the four-digit "
     "keypad on the Hotel Velvet penthouse lift. Give setup, clues, solution and "
     "failure, and say how long each takes while a raid is running.",
     ("req-8",), 2),

    (10, "Magic Item",
     "Create 6 signature loot items (cyberware relics) found in Nightshade Mile, a "
     "cyberpunk club-district raid: the Crown of the Mile (the Vault Room prize), "
     "the Vault Key, the Gate Code chip, the Rave Override, a Jackal-ear tag "
     "(proof of a kill) and the Hush vial. Give name, type, appearance, powers, lore "
     "and whether it is bound to a squad on pickup. Note which items count toward "
     "which ending.",
     ("req-0",), 2),

    (11, "Spell",
     "Create 4 street-tech abilities used on the dance floors and alleys of "
     "Nightshade Mile, a cyberpunk club-district raid: Bass Drop (a shockwave from "
     "a speaker stack), Neon Veil (a hologram decoy), Ghost Step (a short dash "
     "through smoke and strobe) and Overclock (a 10-second speed boost). Give name, "
     "level, school, casting time, effect, components and cooldown.",
     ("req-0",), 2),

    (12, "Deity",
     "Create the local legend revered by ravers, club staff and the Velvet Jackals "
     "of Nightshade Mile: the Neon Saint, a street spirit of last call, lost keys and "
     "second chances. Give name, domain, alignment, tenets, symbols, shrines in the "
     "district (the Club Halcyon booth, the Canal Dock shrine, the market wall) and "
     "its clergy.",
     ("req-0",), 2),

    (13, "Species",
     "Create 4 district cultures for players and gangs in Nightshade Mile, a "
     "cyberpunk club district: the Jackal-Born (raised inside the gang's clubs), the "
     "Mile Rats (locals who know every cut-through), the Club Kids (ravers and "
     "runners who live for the night) and the Wireheads (hackers and signal "
     "tappers). Give name, appearance, traits, culture, languages and a starting "
     "perk.",
     ("req-0",), 2),

    (14, "Class",
     "Create 4 looter-shooter raid classes for squads in Nightshade Mile: the "
     "Breacher (doors, vault locks, shotguns), the Face (talks past checkpoints, "
     "pistols), the Runner (fast flanks, extraction runs, SMGs) and the Wirehead "
     "(drones, cameras, alarms, the Rave Override). Give name, role, abilities, "
     "progression and starting gear.",
     ("req-0",), 2),

    (15, "Feat",
     "Create 4 raid perks tied to Nightshade Mile, a PvPvE club district: Crowd "
     "Blend (slip through a rave dance floor unseen), Wall Hugger (extra cover in "
     "alleys and cut-throughs), Loot Gremlin (carry two more loot cases) and Fast "
     "Exfil (cut extraction time at any exfil from 10 seconds to 5). Give name, "
     "prerequisite, benefit and description.",
     ("req-0",), 2),

    (16, "Player",
     "Create 4 pre-generated squad members built for a raid on Nightshade Mile, a "
     "cyberpunk club district: a Breacher who owes the Jackals money, a Runner who "
     "used to deliver for Vanta Six, a Wirehead who helped design the Vault Room "
     "locks, and a Face who is really Inspector Vale's informant. Give name, "
     "species/culture, class, backstory, gear and a hook for each.",
     ("req-13", "req-14"), 3),

    (17, "Treasure",
     "Create the loot of Nightshade Mile, a PvPvE club-district raid: the Vault Room "
     "crates under Club Halcyon, the Club Halcyon bar till and VIP lockers, The Pit "
     "betting safe, the Hotel Velvet penthouse safe, the Cannery lockers and the "
     "Jackal drop table. Give contents, chit value, notable items, which ending the "
     "loot feeds and who guards it.",
     ("req-0",), 2),

    (18, "Roll Table",
     "Create random d6/d10 tables for Nightshade Mile, a PvPvE club-district raid: "
     "10 things happening on the streets, 10 rave-floor events in Club Halcyon, 8 "
     "alley events in Rat Run and Bone Alley, 8 events inside the clubs and Hotels, "
     "8 exfil events (rival squads arriving, a Jackal patrol, the boatman early), "
     "and 8 loot drops from downed Jackals. Give table, entries and range.",
     ("req-4",), 3),

    (19, "Calendar",
     "Create the nightlife calendar of Nightshade Mile: the weekly rave nights, the "
     "monthly 'Last Call' festival when the Jackals hold the whole Mile, the two "
     "quiet nights when the clubs are shut, the city's moon phases and the raid "
     "window from 23:00 drop-in to 04:00 shutdown. Give months, holidays, moon "
     "phases and year length.",
     ("req-0",), 2),

    (20, "Mount",
     "Create the vehicles of Nightshade Mile, a cyberpunk club-district raid: the "
     "squad drop van, the Canal Dock skiff that runs exfil E2, a Jackal interceptor "
     "bike, the Skyrail tram at exfil E1, and the rooftop VTOL at exfil E5. Give "
     "name, type, appearance, abilities, care and which exfil or patrol each serves.",
     ("req-0",), 2),

    (21, "Familiar",
     "Create the companions and drones of Nightshade Mile, a PvPvE club-district "
     "raid: a spotter drone, a loot-magnet bot, a stray club cat that lives in Club "
     "Halcyon, and a captured Jackal Hound that follows whoever holds its leash. "
     "Give name, type, appearance, bond and abilities, and say what each does in a "
     "raid.",
     ("req-0",), 2),
]

# Elements the user named explicitly, mapped to where they were saved.
CHECKLIST = [
    ("PvPvE looter shooter multiplayer environment",
     "req-0 World (raid map, 2-6 squads of 1-4 players); req-2 Group (player squads "
     "as a faction); req-4 Encounter (three-way PvPvE fights); req-5 Quest (raid "
     "contracts); req-6 Story (raid arc); req-14 Class and req-15 Feat (raid roles "
     "and perks); req-17 Treasure (loot); req-18 Roll Table; map: 'RAID FLOW' panel"),
    ("large labyrinthine map",
     "req-0 World (nine blocks, covered cut-throughs, three alleys, service tunnel); "
     "map: Nightshade Mile district map with 9 blocks, 9 cut-throughs (P1-P9), Rat "
     "Run, Bone Alley, Static Lane, the Vault tunnel and 5 exfils; interiors sheet: "
     "Club Halcyon, Hotel Velvet, the Vault Room"),
    ("cyberpunk-style club district in the city",
     "req-0 World; req-3 Shop (Neon Arcade market); req-12 Deity (Neon Saint); "
     "req-19 Calendar (Last Call festival); req-20 Mount; map: six clubs and venues "
     "C1-C6, neon-styled"),
    ("a rival gang, their territory",
     "req-1 NPC (12 named Velvet Jackals + 5 neutrals); req-2 Group; req-7 Monster "
     "(8 rank-and-file types); req-8 Trap (checkpoints); map: 'THE VELVET JACKALS' "
     "roster panel, territory shading and checkpoints"),
    ("raves and night scene",
     "req-0 World (Club Halcyon, Bassment rave cave); req-4 Encounter (rave-floor "
     "firefight); req-11 Spell (Bass Drop, Neon Veil); req-18 Roll Table (rave-floor "
     "events); req-19 Calendar (rave nights); gm_pack/night.md (10-beat night "
     "timeline)"),
    ("multiple endings: kill all other gang members",
     "Ending 1 TOTAL WIPE in gm_pack/endings.md; req-5 Quest (Wipe contract); "
     "req-6 Story; req-17 Treasure (Jackal ear tags); map: ENDINGS panel"),
    ("multiple endings: ditch them",
     "Ending 2 DITCH in gm_pack/endings.md (leave at any exfil, keep your loot); "
     "req-5 Quest (Ditch contract); map: ENDINGS panel"),
    ("multiple endings: fail",
     "Ending 3 FAIL in gm_pack/endings.md (squad wiped, 04:00 shutdown, or lockdown "
     "meter full); req-8 Trap (lockdown); map: ENDINGS panel"),
    ("multiple endings: find a loot room you could unlock",
     "Ending 4 LOOT ROOM in gm_pack/endings.md; gm_pack/vault.md (Vault Room, three "
     "locks, loot); req-9 Puzzle; req-10 Magic Item (Crown of the Mile); map: VAULT "
     "ROOM box and tunnel to the hidden room; interiors sheet: Vault Room panel"),
    ("exits (exfils) are by choice",
     "req-0 World and req-4 Encounter (exfils always open); map: FIVE EXFILS panel "
     "E1-E5; gm_pack/endings.md 'Exfil rules' (leave any time, any exfil, 10 s)"),
]

# Role | Name | Type / post. 12 named Velvet Jackals + 5 neutrals = 17 rows.
ROSTER = [
    ("Boss (Jackal)", "Vanta Six", "Human — 'Queen of the Mile'; Hotel Velvet penthouse; drops Vanta's Signet"),
    ("Door boss / head enforcer (Jackal)", "Rook Halloran", "Cyborg — The Pit cage and its door; drops Rook's Knuckle"),
    ("Rave promoter / MC (Jackal)", "Moxie Cyan", "Human — Club Halcyon stage and dance floor; drops the promoter's list"),
    ("Quartermaster (Jackal)", "Deacon Pale", "Human — Cannery / Locker Row; carries the Vault Gate Code"),
    ("DJ / signals (Jackal)", "Sister Static", "Cyborg — Club Halcyon DJ booth; carries the Rave Override"),
    ("Bookkeeper (Jackal)", "Tally Vane", "Human — Hotel Velvet lobby office; carries the Vault Key"),
    ("Street boss (Jackal)", "Gutter Saint", "Human — Bone Alley look-outs and checkpoints"),
    ("Sniper (Jackal)", "Nyx Caliber", "Cyborg — Bone Alley tenement rooftops"),
    ("Heavy (Jackal)", "Kilowatt Brask", "Cyborg — Garage Lift; drops a rivet shield plate"),
    ("Chemist (Jackal)", "Lace Marrow", "Human — Club Halcyon chill room; cooks Hush"),
    ("Lookout captain (Jackal)", "Pup Mendoza", "Human — Skyrail Station and Rat Run; drops the whistle"),
    ("Fence (Jackal)", "Old Cass", "Human — Neon Arcade market stall; buys and sells loot"),
    ("Neutral", "Mama Ocho", "Human — owner of the Bassment rave cave"),
    ("Neutral", "Splice", "Human ripperdoc — Neon Arcade market vendor"),
    ("Neutral", "Toll", "Human — canal boatman who runs exfil E2, the Canal Dock"),
    ("Neutral", "Wick", "Human tunnel rat kid — knows the Vault Room tunnel under the Cannery"),
    ("Neutral", "Inspector Vale", "Human — corrupt Night Watch cop who wants the Jackals gone"),
]


def roster_markdown() -> str:
    lines = [
        "## Cast roster (saved names)",
        "",
        "The Velvet Jackals: 12 named gang members. Down all 12, then reach any exfil,",
        "for Ending 1 TOTAL WIPE. The other 5 are neutrals who live on the Mile.",
        "",
        "| Role | Name | Type / post |",
        "| --- | --- | --- |",
    ]
    for role, name, desc in ROSTER:
        lines.append(f"| {role} | **{name}** | {desc} |")
    lines += [""]
    return "\n".join(lines)


def endings_markdown() -> str:
    lines = [
        "## Endings at a glance",
        "",
        "| # | Ending | How it happens | Payout |",
        "| --- | --- | --- | --- |",
        "| 1 | TOTAL WIPE | Down all 12 named Velvet Jackals, then reach any exfil | Contract 10,000 chits + all loot; the Mile flips |",
        "| 2 | DITCH | Leave through any exfil at any time by choice | Keep everything you carry; no contract bonus |",
        "| 3 | FAIL | Squad wiped, or the clock hits 04:00, or the lockdown meter fills | Nothing; the Jackals keep the Mile |",
        "| 4 | LOOT ROOM (JACKPOT) | Open the hidden Vault Room (3 locks) and exfil with the Crown of the Mile | Crown 8,000 chits + 4 vault crates; stacks with Total Wipe |",
        "",
        "Exfils are by choice: E1 Skyrail Station, E2 Canal Dock, E3 Garage Lift, E4 Subway",
        "Stair and E5 Rooftop Pad are open from 23:00. Stand in an exfil zone for 10 seconds",
        "to leave. Full rules are in `nightshade_mile/endings_club_district.md`.",
        "",
    ]
    return "\n".join(lines)


def build() -> Plan:
    cat = GeneratorCatalog()

    def secs(g: str):
        return cat.output_sections(g)

    reqs = [
        Requirement(
            id=f"req-{i}",
            goal=GOAL,
            generator=gen,
            input_prompt=prompt,
            output_sections=secs(gen),
            depends_on=list(deps),
            priority=prio,
        )
        for i, gen, prompt, deps, prio in REQS
    ]

    by_id = {r.id: r for r in reqs}
    order = []
    seen = set()

    def visit(rid: str) -> None:
        if rid in seen or rid not in by_id:
            return
        for d in by_id[rid].depends_on:
            visit(d)
        seen.add(rid)
        order.append(rid)

    for r in reqs:
        visit(r.id)

    return Plan(
        id="plan-club-district-nightshade-mile",
        goal=GOAL,
        requirements=reqs,
        order=order,
        created_at=time.time(),
        notes=(
            "Nightshade Mile club-district raid plan for a PvPvE looter shooter. "
            "Saved elements: one large labyrinthine cyberpunk club district (9 blocks, "
            "9 cut-throughs, 3 alleys, 6 clubs and venues, 5 exfils); the rival gang "
            "the Velvet Jackals (12 named members, 8 rank-and-file types) and their "
            "territory; raves and night scene; 4 endings (Total Wipe, Ditch, Fail, "
            "Loot Room); exfils by choice. "
            "Floor plan: map_club_district.svg / map_club_district.txt; interiors: "
            "map_club_district_interiors.svg; player handout: "
            "map_club_district_handout.svg. Runbook: runbook_club_district.md (offline, "
            "no website). Save all 22 generator results in the theme folder "
            "saved_items/NightshadeMile/."
        ),
    )


def checklist_markdown() -> str:
    lines = [
        "## Saved elements checklist (from the request)",
        "",
        "Every element the user asked for is saved in this plan and in `map_club_district.svg`.",
        "",
        "| Element | Saved in |",
        "| --- | --- |",
    ]
    for el, where in CHECKLIST:
        lines.append(f"| {el} | {where} |")
    lines += [
        "",
        "Save location: save all 22 generator results in **`saved_items/NightshadeMile/`**. "
        "Each step names the item to save (for example `01 World - Nightshade Mile`).",
        "",
        "Deliverables (in `nightshade_mile/`): `plan_club_district.json` "
        "(machine-readable plan), `runbook_club_district.md` (this file), "
        "`map_club_district.svg` (district GM map), `map_club_district.txt` (map "
        "key), `map_club_district_interiors.svg` (club interiors), "
        "`map_club_district_handout.svg` (player handout).",
        "",
    ]
    return "\n".join(lines)


def main() -> None:
    plan = build()
    adapter = WorldsmithAdapter(catalog=GeneratorCatalog())
    out_dir = Path("nightshade_mile")
    out_dir.mkdir(exist_ok=True)
    out_json = out_dir / "plan_club_district.json"
    out_md = out_dir / "runbook_club_district.md"

    out_json.write_text(adapter.plan_to_json(plan), encoding="utf-8")
    runbook = adapter.emit_runbook(plan, title="Worldsmith plan: Nightshade Mile club-district raid")
    md = runbook.to_markdown()
    md = md.replace(
        "## Payloads (machine-readable)",
        checklist_markdown() + "\n" + roster_markdown() + "\n" + endings_markdown()
        + "\n## Payloads (machine-readable)",
    )
    # Tell the user where to save each generator result (local folder only).
    md = md.replace(
        "7. Save the result under the item name shown in the step.",
        f"7. Save the result in **`{SAVE_PATH}`** using the item name shown at the "
        "top of each step (for example `01 World - Nightshade Mile`). "
        "Nothing is sent over the network.",
    )
    for i, rid in enumerate(plan.order, 1):
        r = plan.requirement_by_id(rid)
        if r is None:
            continue
        old = f"### Step {i}\n\n**{r.generator}**"
        new = (
            f"### Step {i}\n\n"
            f"**Save to:** `{SAVE_PATH}`\n\n"
            f"**Item name:** `{i:02d} {r.generator} - Nightshade Mile`\n\n"
            f"**{r.generator}**"
        )
        md = md.replace(old, new, 1)
    out_md.write_text(md, encoding="utf-8")

    print("Backend: rules (full-set generation)")
    print(f"Goal: {plan.goal}")
    print(f"Requirements: {len(plan.requirements)}")
    print("Execution order:")
    for i, rid in enumerate(plan.order, 1):
        r = plan.requirement_by_id(rid)
        if r is None:
            continue
        deps = ",".join(r.depends_on) or "-"
        print(f"  {i}. {rid} [{r.generator}] priority={r.priority} deps={deps}")
    print(f"\nWrote plan JSON to {out_json}")
    print(f"Wrote runbook to {out_md}")


if __name__ == "__main__":
    main()
