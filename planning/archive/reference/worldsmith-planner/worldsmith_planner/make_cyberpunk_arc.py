"""Generate the Cyberpunk City arc / long-session rewards pack.

Writes into the project root:
  arc_cyberpunk_city.md  a 5-act arc of 10 jobs that pay in riches (creds),
                        favors, City Skills (skills learned only in the city)
                        and unique cyberpunk loot, plus a one-long-night plan.

All content is deterministic and game-ready.
"""

from __future__ import annotations

from pathlib import Path

OUT = Path(".")
ARC_FILE = "arc_cyberpunk_city.md"

ARC_NAME = "The Hollow Run"

ACTS = [
    (1, "The Drop", "levels 1-3",
     "The crew gets into the city and learns the districts: who owns each block, "
     "where the shops sit, and which rooftop patios are open after dark. Small jobs, "
     "small pay, first favors.",
     [1, 2]),
    (2, "The Mesh", "levels 3-5",
     "The city OS sees everything. The crew jacks in, reads the mesh, and finds the "
     "arena's back door and the shop ledgers before the corps notice.",
     [3, 4]),
    (3, "The Arena", "levels 5-7",
     "The oval rooftop patios host skycar duels and corp showcases. The crew gets "
     "a seat, a sponsor, and a shot at the arena purse.",
     [5, 6]),
    (4, "The Corp", "levels 7-9",
     "A megacorp wants the city's shop row and the AI pantheon's blessing. The "
     "crew picks a side, or burns both.",
     [7, 8]),
    (5, "Last Call", "levels 9-11",
     "The final push: shut down the city OS for one hour, take the vault under the "
     "arena, and choose who holds the keys when the lights come back.",
     [9, 10]),
]

JOBS = [
    (1, "The First Skycar", 1, "Fixer Maren", "Skycar lot and rooftop patio R1",
     "Buy or steal a skycar and learn the rooftop lanes. Land on three patios "
     "without tripping a corp alert.",
     "The skycar is bugged. The bug feeds the crew's route to a rival fixer.",
     "400 creds, Maren's favor and the City Skill Lane Sense",
     "riches, favor, skill"),
    (2, "The Street Map", 1, "Netrunner Sable", "Neon market and the mesh kiosk",
     "Jack the mesh kiosk and pull the district map: blocks, shops, and the "
     "rooftop patio codes.",
     "The kiosk is a honeypot. A corp ICE program traces the jack.",
     "500 creds, Sable's favor and the City Skill Mesh Read",
     "riches, favor, skill"),
    (3, "The Shop Ledger", 2, "Shopkeeper Otis", "Equipment shop row",
     "Get the shop ledger that lists every buyer and every corp contract. Read it "
     "fast and stash a copy.",
     "Otis sells the same ledger to a corp. The copy is watermarked.",
     "700 creds, Otis's favor and the City Skill Shop Eye",
     "riches, favor, skill"),
    (4, "The AI Blessing", 2, "Cleric Vex", "AI pantheon shrine",
     "Get the AI pantheon's blessing for the crew's run. The shrine needs a data "
     "offering and a clean record.",
     "The pantheon is split. One AI god refuses the crew; another demands a favor.",
     "600 creds, Vex's favor and the City Skill God Read",
     "riches, favor, skill"),
    (5, "The Arena Seat", 3, "Sponsor Hilde", "Arena and rooftop patio R2",
     "Buy or win an arena seat and a skycar slot. The slot opens the crew to the "
     "arena purse.",
     "The seat is double-booked. A rival crew holds the same slot.",
     "800 creds, Hilde's favor and the City Skill Crowd Read",
     "riches, favor, skill"),
    (6, "The Skycar Duel", 3, "Arena master Vex", "Rooftop patio R2 and R3",
     "Win one skycar duel on the rooftop lanes. The purse pays the crew's next run.",
     "The duel is rigged. The rival's skycar has a hidden boost.",
     "1,000 creds, the duel purse and the City Skill Boost Sense",
     "riches, skill"),
    (7, "The Corp Offer", 4, "Exec Nora", "Corp tower lobby",
     "Hear the corp's offer: shop row and AI blessing in exchange for the arena "
     "vault code.",
     "The offer is a trap. The exec wants the crew to open the vault for her.",
     "1,200 creds, Nora's favor and the City Skill Corp Read",
     "riches, favor, skill"),
    (8, "The Vault Code", 4, "Netrunner Sable", "Arena basement and mesh node",
     "Pull the vault code from the arena mesh node. The node is guarded by corp ICE.",
     "The code is split across three nodes. Each node sets off an alarm.",
     "1,500 creds, Sable's favor and the City Skill Node Sense",
     "riches, favor, skill"),
    (9, "The Shutdown", 5, "The crew", "City OS core and arena vault",
     "Shut down the city OS for one hour. Open the arena vault and take what is "
     "inside before the lights return.",
     "The shutdown draws every corp guard and every skycar in the city.",
     "The vault contents and the City Skill Blackout",
     "riches, item, skill"),
    (10, "The Exfil", 5, "The crew", "Any rooftop patio or skycar lane",
     "Leave the city with the vault contents and the arena purse. Choose who holds "
     "the keys when the OS reboots.",
     "The crew can DITCH at any time, but the vault marks them. A clean run pays "
     "a bonus.",
     "2,000 creds and the epilogue of your choice",
     "riches"),
]

CITY_SKILLS = [
    ("Lane Sense", "Fixer Maren", 1,
     "Read the rooftop lanes. Once per scene, ask the GM which patio is open and "
     "which is watched. Advantage on skycar checks on rooftop lanes.",
     "Only the skycar lots teach it. No shop, school or other district does."),
    ("Mesh Read", "Netrunner Sable", 2,
     "Read the city mesh. Once per scene, ask the GM one fact about a district, "
     "a shop or a corp. Advantage on hacking checks against mesh kiosks.",
     "Comes from jacking the mesh kiosk. The kiosk is the only copy."),
    ("Shop Eye", "Shopkeeper Otis", 3,
     "Read a shop's stock and prices. Once per scene, know what a shop has, what "
     "it hides, and what it owes. Advantage on bargaining checks in shops.",
     "Taught only by the shop row's own keepers. No guild or other district teaches it."),
    ("God Read", "Cleric Vex", 4,
     "Read the AI pantheon. Once per scene, ask the GM which AI god favors the crew "
     "and which opposes them. Advantage on checks against shrine clerics.",
     "Comes from the shrine's data offering. The pantheon does not share it."),
    ("Crowd Read", "Sponsor Hilde", 5,
     "Read a crowd. Once per scene, ask the GM who in a crowd is armed, who is "
     "bought, and who is scared. Advantage on Persuasion in crowds.",
     "Taught only by arena sponsors. No school or other venue teaches it."),
    ("Boost Sense", "Arena master Vex", 6,
     "Spot a hidden boost. Once per scene, know if a skycar or a weapon has a "
     "hidden mod. Advantage on checks to disarm or jam it.",
     "Comes from the arena's duel prep. The mod lists are not public."),
]

UNIQUE_LOOT = [
    ("Neon Crown", "contract item", "Arena vault", 9,
     "A crown of cyan neon and chrome, warm to the touch, humming with mesh static.",
     "8,000 creds. Carrying it out is the shutdown ending. Stacks with a clean run."),
    ("Hollow Runner", "prototype skycar (+1)", "Arena vault", 9,
     "A black skycar with cyan trim and a folded rotor that hides in a garage.",
     "+1 to skycar checks. 200 mph top speed. Silent running for 1 minute per day."),
    ("Corp Mantle", "boss armor (AC 16 light)", "Corp tower", 7,
     "A light jacket of black chrome and mesh weave, lined with ICE filters.",
     "AC 16, light armor, advantage vs ICE and hacking. 2 med-gel in the pockets."),
    ("Sable's Scope", "sniper scope", "Netrunner Sable", 8,
     "A long scope with a cyan tracer reticle and a mesh jack on the ring.",
     "Ignores half cover. +1 to hit at long range. Once per scene, mark a target "
     "for all allies."),
    ("Nora's Signet", "signet ring", "Exec Nora", 10,
     "A heavy gold ring stamped with a corp crest, warm with exec authority.",
     "Opens the corp tower lift. 2,000 creds from any fence. Clears a debt to the corp."),
    ("Maren's Knuckle", "brass knuckle (+1)", "Fixer Maren", 8,
     "A brass knuckle shaped like a skycar fin, still smelling of the lot.",
     "+1 to hit, 1d10+1 bludgeoning. On a hit, the target makes a DC 13 Str save "
     "or is knocked prone."),
]

FAVORS = [
    ("Fixer Maren", "A clean skycar, a rooftop lane code, or a heads-up on a corp patrol."),
    ("Netrunner Sable", "One mesh jack on the house, or the location of a hidden node."),
    ("Shopkeeper Otis", "One shop item at cost, or a buyer's name and address."),
    ("Cleric Vex", "A shrine blessing, or a blind eye from one AI god."),
    ("Sponsor Hilde", "An arena seat, or a sponsor's badge that opens a corp door."),
    ("Exec Nora", "A corp pass, or a 10-minute blind eye from corp security."),
    ("Arena master Vex", "A duel slot, or the arena's back door code."),
    ("Pup Mendoza", "One look-out call redirected, or a whistle that calls runners to a false spot."),
]

SKILL_COUNT_LABEL = f"{len(CITY_SKILLS)} exclusive skills"


def arc_md() -> str:
    lines = [
        f"# Cyberpunk City — the arc: {ARC_NAME}",
        "",
        "A 5-act arc of 10 jobs for crews of 1 to 4 players. Each job pays in one or",
        "more of four kinds of reward: **riches** (creds), **favors** (a named contact",
        "owes you), **City Skills** (skills learned only in the city), and **unique loot**",
        "pulled from the districts, the arena and the vault.",
        "",
        "The jobs use the districts, arena, shops and rooftop skycar patios from the rest",
        "of the Cyberpunk City pack: `plan_cyberpunk_city.json`, `map_cyberpunk_city.svg`,",
        "`runbook_cyberpunk_city.md`.",
        "",
        "## How the arc runs",
        "",
        "- One job per session, or two short jobs per session for a fast table.",
        "- A job unlocks when its act starts. Crews can take jobs in any order inside an act.",
        "- Each job can be solved with stealth, talk, a trade or a fight. The GM picks the route",
        "  that fits the table and the characters.",
        "- A failed job is not the end. The city remembers: the price goes up, the favor is owed",
        "  the other way, or a rival crew takes the job over.",
        "- Crews can DITCH at any time and keep what they carry.",
        "",
        "## The five acts",
        "",
        "| Act | Title | Party | What the act is about | Jobs |",
        "| --- | --- | --- | --- | --- |",
    ]
    for num, title, levels, premise, jobs in ACTS:
        lines.append(f"| **{num}** | **{title}** | {levels} | {premise} | {', '.join(str(j) for j in jobs)} |")
    lines += [
        "",
        "## The 10 jobs",
        "",
        "| # | Act | Job | Giver | Where | Reward |",
        "| --- | --- | --- | --- | --- | --- |",
    ]
    for num, title, act, giver, where, ask, twist, reward, kind in JOBS:
        lines.append(f"| **{num}** | {act} | **{title}** | {giver} | {where} | {reward} |")
    lines.append("")

    for num, title, act, giver, where, ask, twist, reward, kind in JOBS:
        act_title = next(a[1] for a in ACTS if a[0] == act)
        lines += [
            f"### Job {num} — {title} (Act {act}: {act_title})",
            "",
            f"- **Giver:** {giver}",
            f"- **Where:** {where}",
            f"- **The ask:** {ask}",
            f"- **The twist:** {twist}",
            f"- **Reward:** {reward}",
            f"- **Reward kind:** {kind}",
            "",
        ]

    lines += [
        "## City Skills — skills not attainable elsewhere",
        "",
        "These skills exist only in Cyberpunk City. No school, shop or other district",
        "teaches them. A City Skill is earned, not bought: the job listed must be finished,",
        "and the trainer must say yes. Once learned it stays with the character. It does not",
        "count against class limits unless the GM says so.",
        "",
        "| City Skill | Trainer | Unlocked by | Effect | Why it is exclusive |",
        "| --- | --- | --- | --- | --- |",
    ]
    for skill, trainer, job, effect, why in CITY_SKILLS:
        lines.append(f"| **{skill}** | {trainer} | Job {job} | {effect} | {why} |")
    lines += [
        "",
        "## Unique loot — all pulled from the city",
        "",
        "Each piece is one of a kind. The city's colours are neon cyan, chrome, black",
        "and pink strobe. The shops make the gear; the arena, the mesh and the vault",
        "make the rest. A piece belongs to one owner and is not sold in any shop.",
        "",
        "| Loot | Type | Source | Unlocked by | Look | Value |",
        "| --- | --- | --- | --- | --- | --- |",
    ]
    for name, kind, source, job, look, value in UNIQUE_LOOT:
        lines.append(f"| **{name}** | {kind} | {source} | Job {job} | {look} | {value} |")
    lines += [
        "",
        "## Favors — what a named contact's favor buys",
        "",
        "A favor is one call-in. Name the person, name the ask, and the favor is spent.",
        "",
        "| Who owes it | What one favor buys |",
        "| --- | --- |",
    ]
    for who, what in FAVORS:
        lines.append(f"| **{who}** | {what} |")
    lines += [
        "",
        "## Rewards at a glance",
        "",
        "| Kind | Count | Where it comes from |",
        "| --- | --- | --- |",
        f"| Riches | {sum(1 for j in JOBS if 'riches' in j[8])} jobs pay creds | Jobs 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 |",
        f"| Favors | {sum(1 for j in JOBS if 'favor' in j[8])} job favors plus the favor table above | Jobs 1, 2, 3, 4, 5, 7, 8 |",
        f"| City Skills | {len(CITY_SKILLS)} exclusive skills | Jobs 1, 2, 3, 4, 5, 6 |",
        f"| Unique loot | {len(UNIQUE_LOOT)} one-of-a-kind pieces | Jobs 7, 8, 9, 10 (and the vault) |",
        "",
        "Total creds across all 10 jobs: 9,700, plus what the crew takes from the vault,",
        "the shops and the arena (see the runbook and the map).",
        "",
        "## Option: one long night (all 10 jobs in a single session)",
        "",
        "Run the whole arc as one long session from drop-in to shutdown. Use the hour-by-hour",
        "clock in the runbook. Each job is a scene; the city keeps moving between them.",
        "",
        "| Time | Job | Where | Why it happens now |",
        "| --- | --- | --- | --- |",
    ]
    night_plan = [
        ("19:00", 1, "Skycar lot", "The lot opens and Maren has a skycar on the pad."),
        ("19:45", 2, "Neon market", "The mesh kiosk is unguarded during the shift change."),
        ("20:30", 3, "Shop row", "Otis counts stock while the shops are quiet."),
        ("21:00", 4, "AI shrine", "The shrine is open and the clerics are on shift."),
        ("21:45", 5, "Arena", "The arena gates open for the evening show."),
        ("22:30", 6, "Rooftop patio R2", "The skycar duel starts during the headliner."),
        ("23:15", 7, "Corp tower", "The exec is in her office late."),
        ("00:00", 8, "Arena basement", "The mesh node is quietest at midnight."),
        ("00:45", 9, "City OS core", "The shutdown window opens at 01:00."),
        ("02:00", 10, "Any rooftop patio", "Last call: extract before the OS reboots."),
    ]
    for t, num, where, why in night_plan:
        title = next(j[1] for j in JOBS if j[0] == num)
        lines.append(f"| {t} | Job {num}: {title} | {where} | {why} |")
    lines += [
        "",
        "If the crew misses a scene, the city does not wait: move the job to the next hour",
        "or let a rival crew do it, and raise the price for the finale.",
        "",
        "## Running the arc",
        "",
        "- The city is a character. Named contacts do not all tell the truth. Roll or decide",
        "  before the scene.",
        "- Creds go fast at the shops and the bar; City Skills and unique loot are the rewards",
        "  that make the crew stay loyal to the city. Make the crew earn the trainer's trust.",
        "- Jobs 8, 9 and 10 are the pressure points. A table that wants a quiet game can settle",
        "  them with proof, a code and a key instead of a fight. A table that wants a loud game",
        "  can fight through the mesh, the vault and the exfil.",
        "- Keep it tasteful. The city is cyberpunk: neon, chrome, mesh and sharp people.",
        "",
    ]
    return "\n".join(lines)


def main() -> None:
    OUT.mkdir(exist_ok=True)
    p = OUT / ARC_FILE
    p.write_text(arc_md(), encoding="utf-8")
    print(f"Wrote {p} ({p.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
