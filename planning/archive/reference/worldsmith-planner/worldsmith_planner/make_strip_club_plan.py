"""Generate the full plan for Tiddy Mountain (a strip club venue).

Every WorldSmith generator gets its own distinct, self-contained prompt.
Writes plan_strip_club.json and runbook_strip_club.md into tiddy_mountains/.

The venue layout requested by the user is saved explicitly:
  - 2 very large rooms (Grand Stage Hall, Velvet Lounge) with tables, seats, bars
  - 15 small rooms (VIP rooms, champagne room, private dance booths, dressing room,
    manager's office, security/CCTV, stockroom, kitchen/bar-back, staff break room,
    first aid room)
  - 4 halls (Entrance Foyer, Central Hall, Back-of-House Staff Hall, Restroom Hall)
  - 4 restrooms (Men's, Women's, All-Gender, Staff)
"""

from __future__ import annotations

import time
from pathlib import Path

from .catalog import GeneratorCatalog
from .models import Plan, Requirement
from .adapter import WorldsmithAdapter

# Where every result from this plan is saved (local theme folder; no website).
SAVE_PATH = "saved_items/TittyMountains/"
SAVE_ITEM = "TittyMountains"

VENUE = (
    "Tiddy Mountain is a single-story strip club / adult cabaret: an entrance "
    "foyer hall with coat check, security desk and waiting seats; two very large "
    "main rooms — the Grand Stage Hall (main stage and runway, long main bar with "
    "bar stools, tables with chairs, banquette booths, DJ booth) and the Velvet "
    "Lounge (second stage, oval bar with stools, tables with seats, wall booths); "
    "a long central hall joining the foyer and both big rooms; a back-of-house "
    "staff hall; 15 small rooms (4 private VIP rooms, a champagne room, 3 private "
    "dance booths, a dressing room, a manager's office, a security/CCTV room, a "
    "stockroom, a kitchen/bar-back, a staff break room and a first aid room); and "
    "a restroom hall with 4 restrooms (men's, women's, all-gender and staff). "
    "A lower wing reached by stairs from the central hall holds two long dead-end "
    "halls: doors sit along both walls at irregular intervals, all locked from the "
    "hall side, and each hall ends in a dead end; staff sometimes open a door from "
    "the inside (the other side) and step into the hall. "
    "CAST RULE: almost every employee is either a robotic female (service, bar, "
    "security and coat-check androids) or a human female dancer, usually with minor "
    "cybernetic implants. The men on staff are the owner Donnie Draco (a strip club "
    "owner and high-powered rifle dealer), DJ Vex, and a few male bouncers who mostly "
    "work outside the club at the doors and curb. "
    "Keep it tasteful and game-ready."
)

GOAL = (
    "Plan Tiddy Mountain, a strip club: 2 very large rooms with tables, seats "
    "and bars; 15 small rooms; halls; 4 restrooms; long dead-end halls with "
    "locked doors that staff open from the other side; almost all staff are robotic "
    "females or human female dancers (usually with minor cybernetic implants); the men "
    "on staff are owner Donnie Draco (a high-powered rifle dealer), male DJ Vex, and "
    "male bouncers who mostly work outside the club."
)

# (id index, generator, prompt, dependencies, priority)
REQS = [
    (0, "World",
     "Create the floor plan and room key for Tiddy Mountain, a single-story strip "
     "club / adult cabaret. Layout: an entrance foyer hall with coat check, security desk "
     "and waiting seats; two very large main rooms — (A) the Grand Stage Hall with a main "
     "stage and runway, a long main bar with bar stools, tables with chairs, banquette "
     "booths and a DJ booth, and (B) the Velvet Lounge with a second stage, an oval bar "
     "with stools, tables with seats and wall booths; a long central hall connecting the "
     "foyer and both big rooms; a back-of-house staff hall; 15 small rooms (4 private VIP "
     "rooms, a champagne room, 3 private dance booths, a dressing room, a manager's office, "
     "a security/CCTV room, a stockroom, a kitchen/bar-back, a staff break room and a first "
     "aid room); and a restroom hall with 4 restrooms (men's, women's, all-gender and "
     "staff). Add a lower wing reached by stairs from the central hall: two long halls "
     "that dead-end — Hall 1 runs long and dead-ends at the far wall, and Hall 2 branches "
     "off Hall 1 and dead-ends at the bottom. Put many doors along both walls of both "
     "halls at irregular intervals. Every door is locked from the hall side, so nobody "
     "can leave the hall through them; staff sometimes open a door from the inside (the "
     "other side) and step into the hall. Staffing note: almost every employee is a "
     "robotic female or a human female dancer with minor cybernetic implants. The men "
     "on staff are owner Donnie Draco (a high-powered rifle dealer, manager's office), "
     "DJ Vex (DJ booth), and male bouncers who mostly work outside the club at the "
     "entrance, curb and back exit. For every room and hall list its contents, doors "
     "and capacity.",
     (), 1),

    (1, "NPC",
     "Create the cast of Tiddy Mountain, a single-story strip club with two very large "
     "halls (Grand Stage Hall and Velvet Lounge), 15 small rooms, 4 restrooms and a "
     "dead-end hall wing. CAST RULE: almost every employee is either a robotic female "
     "or a human female dancer, usually with minor cybernetic implants. The men on staff "
     "are owner Donnie Draco (strip club owner and high-powered rifle dealer), DJ Vex "
     "(works the DJ booth), and male bouncers who mostly work outside the club at the "
     "doors and curb and rarely go on the main floor; inside security is handled by "
     "robotic female androids. Use these saved names and types: Owner Donnie Draco "
     "(human male; full profile, his rifle-dealing side business, his rule over the "
     "club); head bartender Vesper (robotic female, Main Bar); bartender androids Cassis "
     "(Main Bar) and Marnie (oval Velvet Bar); cocktail server androids Cherry (Grand "
     "Stage Hall) and Pippa (Velvet Lounge); DJ Vex (human male with a minor cybernetic "
     "audio implant; runs the DJ booth, lights and sound for both big halls; holds the "
     "sound-system override key); male door bouncers Bruno and Otis (work outside the "
     "club at the front door, curb, parking and back exit; seldom on the floor); stage "
     "manager android Neon; head of security android Hilde; inside bouncer androids "
     "Greta and Onyx; coat-check android Penny; VIP host Sable (human dancer); human "
     "dancers / strippers with minor cybernetic implants — Sapphire (troupe leader), "
     "Cherry Noir, Lola Lumen, Ivy Volt, Dahlia Dusk and Ruby Static; plus three "
     "regulars. For each give name, role, type (robotic female, human dancer, or male "
     "staff), model or implants, appearance, personality, a secret and a plot hook. Note "
     "which staff carry keys to the locked dead-end hall doors and who may use the "
     "inside door handles. Keep it tasteful.",
     ("req-0",), 1),

    (2, "Group",
     "Create the factions tied to Tiddy Mountain, a strip club with two large public "
     "halls, private VIP rooms, back-of-house offices and a cash office. Factions: Donnie "
     "Draco and the management; the robotic female service crew (bars, servers, coat "
     "check); DJ Vex; the inside security androids plus the male door bouncers who work "
     "outside; the human dancers' troupe; the wealthy VIP regulars; "
     "Donnie's rifle-dealing customers and suppliers; a rival club owner; a local crime "
     "crew that wants a cut of the rifle trade; and the city licensing inspector. For each "
     "give name, purpose, members, allies, enemies.",
     ("req-1",), 2),

    (3, "Shop",
     "Create the bar and bottle-service menu for the two very large halls at Tiddy Mountain: "
     "the long main bar in the Grand Stage Hall and the oval Velvet Bar in the Velvet "
     "Lounge. Include signature cocktails, champagne and bottle service, VIP packages, "
     "prices, and 5 rumors overheard at the bar (some about owner Donnie Draco's rifle "
     "deals). Proprietor: the head bartender, a robotic female.",
     ("req-0",), 2),

    (4, "Encounter",
     "Stage 6 encounters across Tiddy Mountain: a dispute at the main bar in the Grand "
     "Stage Hall; a tense negotiation inside a private VIP room; a brawl near the stage "
     "runway; a confrontation in the restroom hall; an intruder caught in the "
     "back-of-house staff hall; and a chase into the dead-end hall wing, where every "
     "door is locked from the hall side, the halls dead-end, and a staff member opens a "
     "door from the inside. For each give setup, enemies, environment (tables, chairs, "
     "bar, stage, hall, locked doors, dead end), tactics and reward.",
     ("req-1", "req-2"), 2),

    (5, "Quest",
     "Create 5 quest hooks for Tiddy Mountain: a missing dancer last seen entering a "
     "private room; a stolen heirloom left in the champagne room; protecting a VIP during a "
     "sold-out night in the Grand Stage Hall; finding who is skimming cash from the "
     "manager's office; and a crate of Donnie Draco's high-powered rifles that went "
     "missing from his office. Give a hook, objectives, stages, rewards and complications.",
     ("req-1", "req-3"), 3),

    (6, "Story",
     "Create the campaign arc for Tiddy Mountain: a beloved strip club with two huge "
     "halls, a maze of small rooms, a busy restroom hall and a dead-end hall wing. Owner "
     "Donnie Draco runs the club with an all-robotic female service and security staff and "
     "human dancers; he is also a high-powered rifle dealer. He is being pressured to sell "
     "to a rival, a crime crew wants his rifle stock, and a secret from the private rooms "
     "could change everything. Give premise, beats, climax, themes and epilogue.",
     ("req-0", "req-5"), 3),

    (7, "Monster",
     "Create the enemies and guards found at or around Tiddy Mountain: two robotic "
     "female bouncer/android security types (with minor cybernetic enhancements) who "
     "work inside the club, two male door bouncers who work outside at the entrance and "
     "back exit, a guard dog, three gang toughs who want Donnie Draco's rifle trade, and "
     "a lurking threat hiding in the back-of-house storage. Give name, type, description, "
     "abilities, tactics and loot for each.",
     ("req-0",), 2),

    (8, "Trap",
     "Create security hazards inside Tiddy Mountain: one-way locked doors in the dead-end "
     "halls (locked from the hall side, opened from inside by staff), a dead-end corner "
     "with no exit, an alarmed VIP-room door, a CCTV blind spot in the back-of-house staff "
     "hall, a panic button in the cash office, roll-down security shutters at the entrance "
     "foyer, and strobe-plus-lockdown lights in the two very large halls. Give trigger, "
     "effect, DC, disable and damage.",
     ("req-0",), 2),

    (9, "Puzzle",
     "Create 5 puzzles for Tiddy Mountain: a door in the dead-end hall that only opens "
     "from the far side (get a staff member to open it, or find the inside latch), the "
     "code for the cash office safe, a hidden compartment behind the Velvet Bar, a "
     "password that unlocks a private VIP room, and a sequence puzzle on the DJ booth's "
     "light console. Give setup, clues, solution and failure.",
     ("req-8",), 2),

    (10, "Magic Item",
     "Create 5 notable items found at Tiddy Mountain: a sample high-powered rifle from "
     "owner Donnie Draco's private stock, the manager's ledger of debts (and rifle sales), "
     "a lucky champagne flute from the Velvet Lounge, DJ Vex's sound-system "
     "override key, and a dancer's heirloom locket. Give name, type, appearance, powers, "
     "lore and attunement.",
     ("req-0",), 2),

    (11, "Spell",
     "Create 4 performance spells used on the stages of Tiddy Mountain: Spotlight Step, "
     "Velvet Hush, Mirror Glamour and Encore. Give name, level, school, casting time, effect "
     "and components.",
     ("req-0",), 2),

    (12, "Deity",
     "Create the patron figure revered by the performers and night owls of Tiddy Mountain: "
     "the Lady of the Velvet Stage, a spirit of music, masks, luck and secrets. "
     "Give name, domain, alignment, tenets, symbols and clergy.",
     ("req-0",), 2),

    (13, "Species",
     "Create 4 nightlife lineages / cultures for regulars and staff at Tiddy Mountain: "
     "the Velvet-born (raised in show business), the Night Owls (nocturnal city folk), "
     "the Mask-Kin (dancers who never show their real face) and the Service Synths "
     "(robotic female service and security staff with minor cybernetic implants). Give "
     "name, appearance, traits, culture and languages.",
     ("req-0",), 2),

    (14, "Class",
     "Create 4 nightlife classes / archetypes that fit Tiddy Mountain, usable by both "
     "robotic female staff and human dancers: the Headliner (stage performer), the "
     "Bouncer (android enforcer), the Host (fixer and VIP handler) and the Mixologist "
     "(bartender-alchemist). Give name, role, abilities, progression and equipment.",
     ("req-0",), 2),

    (15, "Feat",
     "Create 4 feats tied to Tiddy Mountain: Velvet Presence (command a room), Bar "
     "Brawler (fighting around tables and bar stools), Stage Whisperer (read a crowd), and "
     "Regular's Welcome (favors from staff). Give name, prerequisite, benefit and "
     "description.",
     ("req-0",), 2),

    (16, "Player",
     "Create 4 pre-generated player characters built for a story set at Tiddy Mountain: "
     "a human dancer with minor cybernetic implants and a secret, a robotic female "
     "bouncer with a past, a robotic female bartender who hears everything, and a VIP host "
     "who owes owner Donnie Draco a debt. Give name, species/type (robotic female or human "
     "dancer), class, backstory and hook.",
     ("req-13", "req-14"), 3),

    (17, "Treasure",
     "Create the treasure found inside Tiddy Mountain: the cash office vault, Donnie "
     "Draco's locked rifle cases in the manager's office, VIP lockboxes in the private "
     "rooms, the lost-and-found box behind the coat check, and the top-shelf reserve "
     "behind the Velvet Bar. Give contents, value, notable items and guardian.",
     ("req-0",), 2),

    (18, "Roll Table",
     "Create random tables for Tiddy Mountain: 10 things happening in the Grand Stage "
     "Hall, 10 in the Velvet Lounge, 10 behind the doors of the small rooms, 8 scenes in "
     "the restroom hall, 8 events in the dead-end halls (a staff member stepping through a "
     "locked door, footsteps behind a door, a door clicking open, a dead-end corner), and "
     "8 rumors heard at the bar. Give table, entries and range.",
     ("req-4",), 3),

    (19, "Calendar",
     "Create the events calendar for Tiddy Mountain: weekly theme nights, monthly "
     "headliner shows, holiday parties, VIP-only evenings and the quiet closure days. Give "
     "months, holidays, moon phases and year length in the club's calendar.",
     ("req-0",), 2),

    (20, "Mount",
     "Create the vehicles tied to Tiddy Mountain: owner Donnie Draco's luxury sedan, "
     "his armoured rifle-transport van, the security van, the dancers' tour bus and the "
     "liquor delivery truck. Give name, type, appearance, abilities and care.",
     ("req-0",), 2),

    (21, "Familiar",
     "Create the resident companions of Tiddy Mountain: the club cat that sleeps on "
     "the Velvet Bar, the guard dog at the back door, and the DJ booth parrot that repeats "
     "secrets. Give name, type, appearance, bond and abilities.",
     ("req-0",), 2),
]

# Elements the user named explicitly, mapped to where they were saved.
CHECKLIST = [
    ("2 very large rooms",
     "req-0 World prompt + map: Room A 'Grand Stage Hall' and Room B 'Velvet Lounge'"),
    ("tables", "req-0 World; map: 21 tables (11 in Hall A, 5 in Lounge, 4 VIP, 1 champagne) + booth tables"),
    ("seats", "req-0 World; map: chairs at every table, 21 bar stools, 7 banquette booths, foyer waiting benches"),
    ("bars", "req-0 World + req-3 Shop (menu); map: Main Bar (Hall A), Velvet Bar (Lounge), Back Bar (Kitchen)"),
    ("a bunch of smaller rooms",
     "req-0 World; map: 15 small rooms — 4 VIP rooms, Champagne Room, 3 Private Dance Booths, "
     "Dressing Room, Manager's Office, Security/CCTV, Stockroom, Kitchen/Bar-back, Staff Break Room, First Aid"),
    ("halls", "req-0 World; map: Entrance Foyer, Central Hall, Back-of-House Staff Hall, Restroom Hall"),
    ("restrooms",
     "req-0 World; map: Men's, Women's, All-Gender and Staff restrooms off the Restroom Hall"),
    ("long dead-end halls with locked doors (opened from the other side by staff)",
     "req-0 World (layout); req-1 NPC (who holds keys / uses the inside handles); "
     "req-4 Encounter and req-18 Roll Table (scenes in the halls); req-8 Trap and req-9 "
     "Puzzle (locked doors, one-way latch); map: Dead-End Hall Wing — Hall 1 and Hall 2, "
     "22 locked doors at irregular gaps on both walls, dead ends at the east wall and bottom"),
    ("staff cast: robotic females + human dancers (minor cybernetic implants); men on staff are owner Donnie Draco (high-powered rifle dealer), male DJ Vex, and male bouncers who mostly work outside the club",
     "req-0 World (staffing note); req-1 NPC (full cast, who is robotic vs human); req-2 "
     "Group; req-3 Shop (robotic head bartender); req-5 Quest, req-6 Story, req-10 Magic "
     "Item, req-17 Treasure (Donnie's rifle trade); req-7 Monster (bouncer androids); "
     "req-13 Species (Service Synths); req-14 Class; req-16 Player; req-20 Mount; "
     "map: STAFF CAST line in footer"),
    ("named bartender and strippers (and the rest of the staff)",
     "Cast roster section in this runbook (21 named staff); req-1 NPC prompt lists every "
     "name; map: colour-coded name tags at every post (bars, stages, rooms, doors, runway) "
     "plus the STAFF ROSTER panel in the Dead-End Hall Wing"),
]


ROSTER = [
    ("Owner", "Donnie Draco", "Human male — strip club owner and high-powered rifle dealer; manager's office"),
    ("Head bartender", "Vesper", "Robotic female — Main Bar in the Grand Stage Hall"),
    ("Bartender", "Cassis", "Robotic female — Main Bar in the Grand Stage Hall"),
    ("Bartender", "Marnie", "Robotic female — oval Velvet Bar in the Velvet Lounge"),
    ("Cocktail server", "Cherry", "Robotic female — Grand Stage Hall floor"),
    ("Cocktail server", "Pippa", "Robotic female — Velvet Lounge floor"),
    ("DJ", "Vex", "Human male, minor cybernetic audio implant — runs the DJ booth, lights and sound for both big halls; holds the sound-system override key"),
    ("Stage manager", "Neon", "Robotic female — stages and dressing room"),
    ("Head of security", "Hilde", "Robotic female — Security/CCTV room; leads the inside bouncer androids"),
    ("Bouncer (inside)", "Greta", "Robotic female — main floor and Grand Stage Hall"),
    ("Bouncer (inside)", "Onyx", "Robotic female — VIP rooms and back-of-house staff hall"),
    ("Door bouncer (outside)", "Bruno", "Human male — front entrance door, curb and parking; mostly outside the club"),
    ("Door bouncer (outside)", "Otis", "Human male — back exit, loading area and staff door; mostly outside the club"),
    ("Coat check", "Penny", "Robotic female — entrance foyer coat check"),
    ("VIP host", "Sable", "Human dancer — host podium and Entrance Foyer; VIP Rooms 1 and 2 and Champagne Room"),
    ("Lead dancer / stripper", "Sapphire", "Human dancer, minor cybernetic implants — troupe leader, Main Stage in the Grand Stage Hall"),
    ("Dancer / stripper", "Cherry Noir", "Human dancer, minor cybernetic implants — Grand Stage Hall"),
    ("Dancer / stripper", "Lola Lumen", "Human dancer, minor cybernetic implants — Velvet Lounge floor"),
    ("Dancer / stripper", "Ivy Volt", "Human dancer, minor cybernetic implants — Grand Stage Hall runway"),
    ("Dancer / stripper", "Dahlia Dusk", "Human dancer, minor cybernetic implants — Stage 2 in the Velvet Lounge"),
    ("Dancer / stripper", "Ruby Static", "Human dancer, minor cybernetic implants — Private Dance Booths 1-3 and VIP Rooms 3 and 4"),
]


def roster_markdown() -> str:
    lines = [
        "## Cast roster (saved names)",
        "",
        "| Role | Name | Type / post |",
        "| --- | --- | --- |",
    ]
    for role, name, desc in ROSTER:
        lines.append(f"| {role} | **{name}** | {desc} |")
    lines += [""]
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
        id="plan-strip-club-tiddy-mountains",
        goal=GOAL,
        requirements=reqs,
        order=order,
        created_at=time.time(),
        notes=(
            "Tiddy Mountain strip club venue plan. Saved elements: 2 very large rooms "
            "(Grand Stage Hall, Velvet Lounge) with tables, seats and bars; 15 small rooms; "
            "4 main halls; 4 restrooms; plus the dead-end hall wing: 2 long halls with 22 "
            "locked doors at irregular intervals, locked from the hall side, ending in dead "
            "ends; staff sometimes open a door from the other side and step into the hall. "
            "Cast rule: almost all staff are robotic females or human female dancers "
            "(usually with minor cybernetic implants); the men on staff are owner Donnie "
            "Draco (a high-powered rifle dealer), male DJ Vex, and male bouncers who "
            "mostly work outside the club. "
            "Floor plan: map_strip_club.svg / map_strip_club.txt. Runbook: runbook_strip_club.md "
            "(offline, no website). Save all 22 generator results in the theme folder "
            "saved_items/TittyMountains/."
        ),
    )


def checklist_markdown() -> str:
    lines = [
        "## Saved elements checklist (from the request)",
        "",
        "Every element the user asked for is saved in this plan and in `map_strip_club.svg`.",
        "",
        "| Element | Saved in |",
        "| --- | --- |",
    ]
    for el, where in CHECKLIST:
        lines.append(f"| {el} | {where} |")
    lines += [
        "",
        "Save location: save all 22 generator results in **`saved_items/TittyMountains/`**. "
        "Each step names the item to save (for example `01 World - Tiddy Mountain`).",
        "",
        "Deliverables (in `tiddy_mountains/`): `plan_strip_club.json` (machine-readable plan), "
        "`runbook_strip_club.md` (this file), `map_strip_club.svg` (floor plan map), "
        "`map_strip_club.txt` (map key).",
        "",
    ]
    return "\n".join(lines)


def main() -> None:
    plan = build()
    adapter = WorldsmithAdapter(catalog=GeneratorCatalog())
    out_json = Path("tiddy_mountains/plan_strip_club.json")
    out_md = Path("tiddy_mountains/runbook_strip_club.md")

    out_json.write_text(adapter.plan_to_json(plan), encoding="utf-8")
    runbook = adapter.emit_runbook(plan, title="Worldsmith plan: Tiddy Mountain strip club")
    md = runbook.to_markdown()
    md = md.replace(
        "## Payloads (machine-readable)",
        checklist_markdown() + "\n" + roster_markdown() + "\n## Payloads (machine-readable)",
    )
    # Tell the user where to save each generator result (local folder only).
    md = md.replace(
        "7. Save the result under the item name shown in the step.",
        f"7. Save the result in **`{SAVE_PATH}`** using the item name shown at the "
        "top of each step (for example `01 World - Tiddy Mountain`). "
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
            f"**Item name:** `{i:02d} {r.generator} - Tiddy Mountain`\n\n"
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
