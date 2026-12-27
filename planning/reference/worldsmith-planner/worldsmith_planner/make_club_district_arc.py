"""Generate the Nightshade Mile arc / long-raid rewards pack.

Writes into nightshade_mile/:
  arc_club_district.md  a 5-act arc of 10 jobs that pay in riches (chits),
                       favors, Mile Skills (skills learned only on the Mile)
                       and unique loot, plus a one-long-raid plan.

All content is deterministic and game-ready. Keep it tasteful.
"""

from __future__ import annotations

from pathlib import Path

OUT = Path("nightshade_mile")

ARC_NAME = "The Crown Job"

# (act number, act title, levels, premise, jobs)
ACTS = [
    (1, "The Drop", "levels 1-3",
     "The squad gets onto the Mile and learns the streets: who owns each block, "
     "where the neutrals sell, and which doors open from the inside. Small jobs, "
     "small pay, first favors.",
     [1, 2]),
    (2, "The Ledger", "levels 3-5",
     "Tally Vane's ledger holds every Jackal's post. Get it, read it, and learn "
     "the layout of the cut-throughs before the gang knows you are inside.",
     [3, 4]),
    (3, "The Vault", "levels 5-7",
     "The hidden Vault Room under Club Halcyon has three locks. Find each lock, "
     "take each key, and get to the door before the Jackals do.",
     [5, 6]),
    (4, "The Names", "levels 7-9",
     "Twelve named Jackals, twelve ear tags. Rival squads want the same tags. "
     "Inspector Vale wants his recorder. The clock is running.",
     [7, 8]),
    (5, "Last Call", "levels 9-11",
     "The final push: open the Vault, take the Crown, and choose an exfil. "
     "The squad decides who holds the Mile's keys, and who leaves with the chits.",
     [9, 10]),
]

# (number, title, act, giver, where, ask, twist, reward line, reward kind)
JOBS = [
    (1, "The Crown Pinger", 1, "Splice and Wick", "Neon Arcade Market and the Cannery basement",
     "Buy the Crown Pinger from Splice and use it to find the hidden hatch in the "
     "Cannery basement. Do not let the Jackals see you take the reading.",
     "A rival squad is buying the same Pinger. The Pinger's ping draws a Jackal Hound "
     "drone to whoever holds it.",
     "300 chits, Wick's favor and the Mile Skill Tunnel Sense",
     "riches, favor, skill"),
    (2, "First Drop", 1, "The Outfit (via Toll)", "Skyrail Station and Rat Run",
     "Drop one low-CR Jackal (Pup Mendoza or a runner) and take the ear tag without "
     "raising the alarm meter. Tag the body so the kill board counts it.",
     "The tag is booby-trapped: a wrong pull sets off a whistle. Disarm it on DC 12 Tech.",
     "500 chits, the ear tag and the Mile Skill Quiet Step",
     "riches, skill"),
    (3, "The Ledger", 2, "The Outfit", "Hotel Velvet lobby office (HV-OFFICE)",
     "Steal or buy Tally Vane's ledger. It lists every named Jackal's post and the "
     "breaker box locations. Read it fast and stash a copy.",
     "Tally runs for the lift when shot at. The ledger is trapped with a dye pack that "
     "marks the thief's hands for an hour.",
     "700 chits, Tally's favor and the Mile Skill Jackal Read",
     "riches, favor, skill"),
    (4, "The Street Map", 2, "Gutter Saint", "Bone Alley checkpoint",
     "Get Gutter Saint's street map. It shows all nine cut-throughs (P1-P9) and the "
     "quiet routes the Jackals use.",
     "Gutter wants a truce in Bone Alley. He asks you to drop Nyx Caliber first, "
     "or pay 1,500 chits.",
     "900 chits, Gutter's favor and the Mile Skill Alley Sense",
     "riches, favor, skill"),
    (5, "Lock 1 — The Vault Key", 3, "The Outfit (or Tally Vane)", "Hotel Velvet lobby office desk (HV-OFFICE)",
     "Take the Vault Key from Tally's desk (locked, DC 14) or from Tally herself. "
     "The key is a brass key with a jackal-ear bow.",
     "Tally keeps a spare. Take the real one and the spare alerts Vanta Six. Take the "
     "spare and the real one still works, but Vanta knows who has it.",
     "The Vault Key and 200 chits",
     "riches, item"),
    (6, "Lock 2 — The Gate Code", 3, "Deacon Pale (or his locker)", "Cannery / Locker Row (CAN-LOCKERS)",
     "Get the Vault Gate Code chip from Deacon's locker, or pull the code from Tally's "
     "ledger (DC 14). Wire the chip reader on DC 15 if the chip is dead.",
     "Deacon wired the locker. The wrong code triggers a Hush-gas burst (DC 14 Con, "
     "poisoned 1 minute).",
     "The Gate Code chip, 1,200 chits and Deacon's favor",
     "riches, favor, item"),
    (7, "Lock 3 — The Rave Override", 4, "Sister Static (or the breaker boxes)", "Club Halcyon DJ booth",
     "Get the Rave Override from Sister Static, or power the three breaker boxes "
     "(Club Halcyon breaker room, The Pit beer cellar, Cannery fuse box). Each box takes 20 s.",
     "Sister Static trades the Override for one kill: Moxie Cyan. Refuse and you power boxes.",
     "The Rave Override, 1,000 chits and the Mile Skill Bass Drop",
     "riches, skill, item"),
    (8, "The Names", 4, "The Outfit", "All nine blocks",
     "Down six of the twelve named Jackals and collect their ear tags. Each tag is a "
     "kill on the board. The squad that drops the sixth named Jackal draws every Jackal "
     "in the district.",
     "Once three named Jackals are down, the gang stops patrolling and starts hunting. "
     "Rival squads may steal tags from downed Jackals (PvP).",
     "Six ear tags, 3,000 chits bounty and the Mile Skill Tag Sense",
     "riches, skill"),
    (9, "The Crown", 5, "The Outfit", "Vault Room under Club Halcyon",
     "Satisfy all three locks, open the Vault Room door (20 s, alarm +2), and take the "
     "Crown of the Mile from crate V1. Carry it out, or stash it for later.",
     "Opening the door wails like a fire alarm. Every Jackal in the district heads for "
     "the Cannery. The Crown can be shot out of a carrier's hands.",
     "The Crown of the Mile (8,000 chits) and the other four vault crates",
     "riches, item"),
    (10, "The Exfil", 5, "The Outfit", "Any exfil E1-E5",
     "Leave through an exfil with the Crown and/or twelve ear tags. Total Wipe pays "
     "10,000 chits if all twelve named Jackals are down and a tagged squad extracts. "
     "Or DITCH at any time and keep what you carry.",
     "The squad can DITCH at any time, but the Crown makes it a target. A squad that "
     "leaves with zero Jackal kills gets the Ghost Ditch bonus (+500 chits).",
     "10,000 chits (Total Wipe) plus the epilogue of your choice",
     "riches"),
]

# (skill, trainer, unlocked by job, effect, why it is exclusive)
MILE_SKILLS = [
    ("Tunnel Sense", "Wick", 1,
     "Find the vault hatch without the Crown Pinger. In the Cannery basement, an "
     "Investigation check finds the hatch on DC 10 instead of DC 13.",
     "Only Wick and the tunnel rats know the cyan jackal-ear mark. No map, shop or "
     "other district teaches it."),
    ("Quiet Step", "Toll", 2,
     "Move through a rave crowd without triggering the alarm. Stealth checks in a "
     "crowd are made with advantage, and gunfire is masked by the bass.",
     "Learned only from the boatman's runs through the Canal Dock crowds. Not sold, "
     "not written down."),
    ("Jackal Read", "Tally Vane", 3,
     "Once per scene, ask the GM which block a named Jackal is in. Advantage on "
     "Insight against Jackal NPCs for the rest of the scene.",
     "Comes from reading Tally's ledger. The ledger is the only copy; no school or "
     "guild has it."),
    ("Alley Sense", "Gutter Saint", 4,
     "Advantage on Stealth and Survival in alleys and cut-throughs. You know which "
     "P-codes are open and which are watched, without a map.",
     "Gutter Saint trains only those who have earned his truce. The Jackals' own "
     "runners do not share it."),
    ("Bass Drop", "Sister Static", 7,
     "Once per night: cut or boost all sound and light in one big hall or one corridor "
     "for 1 minute. The room falls quiet or fills with strobe. Ranged attacks in the "
     "room take -2.",
     "Only Sister Static holds the override console. The skill needs her implant, her "
     "console and her yes."),
    ("Tag Sense", "The Outfit", 8,
     "Once per scene, sense the nearest uncollected ear tag within 100 ft. You know "
     "which named Jackal it came from.",
     "Taught by the Outfit's handlers after six tags are banked. No school or shop "
     "teaches it."),
]

# (loot, type, source, unlocked by job, look, value)
UNIQUE_LOOT = [
    ("Crown of the Mile", "contract item", "Vault Room crate V1", 9,
     "A neon-lit crown of chrome and cyan glass, warm to the touch, humming with bass.",
     "8,000 chits. Carrying it out is Ending 4 LOOT ROOM. Stacks with Total Wipe."),
    ("Jackal 'Mile Special'", "prototype rifle (+1)", "Vault Room crate V2", 9,
     "A black rifle with a cyan jackal-ear tag on the stock and a suppressor wrapped "
     "in velvet tape.",
     "2d8 piercing, range 80/240 ft., reload 2, +1 to hit. 400 rounds in the crate."),
    ("Jackal's Hide", "boss armor (AC 16 light)", "Vault Room crate V3", 9,
     "A light jacket of black leather and chrome plates, lined with Hush-gas filters.",
     "AC 16, light armor, advantage vs Hush gas. 2 med-gel in the pockets."),
    ("Nyx's Scope", "sniper scope", "Nyx Caliber", 8,
     "A long scope with a cyan tracer reticle and a jackal-ear etched on the ring.",
     "Ignores half cover. +1 to hit at long range. Once per scene, mark a target "
     "for all allies."),
    ("Vanta's Signet", "signet ring", "Vanta Six", 10,
     "A heavy gold ring stamped with a jackal ear, warm with Vanta's authority.",
     "Opens the Hotel Velvet penthouse lift. 2,000 chits from any fence. Clears a "
     "squad member's debt to the Jackals."),
    ("Rook's Knuckle", "brass knuckle (+1)", "Rook Halloran", 8,
     "A brass knuckle shaped like a jackal jaw, still smelling of The Pit's cage.",
     "+1 to hit, 1d10+1 bludgeoning. On a hit, the target makes a DC 13 Str save "
     "or is knocked prone."),
]

FAVORS = [
    ("Wick", "The hidden hatch location, a safe path through the tunnel, or a "
     "distraction in the Cannery basement."),
    ("Splice", "One ripperdoc job (heal or implant) on the house, or the Crown "
     "Pinger's frequency."),
    ("Toll", "A free skiff ride to E2, or a heads-up on the canal shock grates."),
    ("Mama Ocho", "A safe corner in the Bassment, or one Hush-gas mask."),
    ("Inspector Vale", "A blind eye for 10 minutes, or the recorder's location "
     "in the penthouse safe."),
    ("Pup Mendoza", "One look-out call redirected, or a whistle that calls runners "
     "to a false spot."),
    ("Old Cass", "A no-questions fence for one item, or the market's back door "
     "after 01:55."),
    ("Moxie Cyan", "The shutdown beat and the breaker box locations, or a crowd "
     "wall on demand."),
]

SKILL_COUNT_LABEL = f"{len(MILE_SKILLS)} exclusive skills"


def arc_md() -> str:
    lines = [
        f"# Nightshade Mile — the arc: {ARC_NAME}",
        "",
        "A 5-act raid arc of 10 jobs for squads of 1 to 4 players. Each job pays in one or",
        "more of four kinds of reward: **riches** (chits), **favors** (a named contact owes",
        "you), **Mile Skills** (skills learned only on Nightshade Mile), and **unique loot**",
        "pulled from the district and the Vault Room.",
        "",
        "The jobs use the blocks, venues, cut-throughs, exfils and secrets from the rest of",
        "the Nightshade Mile pack: `plan_club_district.json`, `map_club_district.svg`,",
        "`gm_pack/district.md`, `gm_pack/vault.md`, `gm_pack/endings.md`,",
        "`gm_pack/stats.md`, `gm_pack/night.md` and `gm_pack/opening_scene.md`.",
        "",
        "## How the arc runs",
        "",
        "- One job per session, or two short jobs per session for a fast table.",
        "- A job unlocks when its act starts. Squads can take jobs in any order inside an act.",
        "- Each job can be solved with stealth, talk, a trade or a fight. The GM picks the route",
        "  that fits the table and the characters.",
        "- A failed job is not the end. The Mile remembers: the price goes up, the favor is owed",
        "  the other way, or a rival squad takes the job over.",
        "- Exfils are by choice. Any squad may DITCH at any time and keep what it carries.",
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
        "## Mile Skills — skills not attainable elsewhere",
        "",
        "These skills exist only on Nightshade Mile. No school, guild, shop or other district",
        "teaches them. A Mile Skill is earned, not bought: the job listed must be finished, and",
        "the trainer must say yes. Once learned it stays with the character. It does not count",
        "against class limits unless the GM says so.",
        "",
        "| Mile Skill | Trainer | Unlocked by | Effect | Why it is exclusive |",
        "| --- | --- | --- | --- | --- |",
    ]
    for skill, trainer, job, effect, why in MILE_SKILLS:
        lines.append(f"| **{skill}** | {trainer} | Job {job} | {effect} | {why} |")
    lines += [
        "",
        "## Unique loot — all pulled from the Mile",
        "",
        "Each piece is one of a kind. The Mile's colours are neon cyan, chrome, black velvet and",
        "pink strobe. The Jackals' shop makes the rifles; the DJ booth, the market and the vault",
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
        f"| Riches | {sum(1 for j in JOBS if 'riches' in j[8])} jobs pay chits | Jobs 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 |",
        f"| Favors | {sum(1 for j in JOBS if 'favor' in j[8])} job favors plus the favor table above | Jobs 1, 3, 4, 6, 7 |",
        f"| Mile Skills | {len(MILE_SKILLS)} exclusive skills | Jobs 1, 2, 3, 4, 7, 8 |",
        f"| Unique loot | {len(UNIQUE_LOOT)} one-of-a-kind pieces | Jobs 8, 9, 10 (and the vault crates) |",
        "",
        "Total chits across all 10 jobs: 25,800, plus what the squad takes from loot nodes,",
        "the vault crates and the Crown (see `gm_pack/vault.md` and `gm_pack/district.md`).",
        "",
        "## Option: one long night (all 10 jobs in a single raid)",
        "",
        "Run the whole arc as one long raid from drop-in to shutdown. Use the raid clock in",
        "`gm_pack/night.md`. Each job is a scene; the Mile keeps moving between them.",
        "",
        "| Time | Job | Where | Why it happens now |",
        "| --- | --- | --- | --- |",
    ]
    night_plan = [
        ("23:00", 1, "Neon Arcade Market", "The market is open and Splice has the Pinger on the stall."),
        ("23:25", 2, "Skyrail Station", "Pup Mendoza is on the look-out chair and the tram has not arrived."),
        ("23:50", 3, "Hotel Velvet office", "Tally is at her desk and the dye pack is unset."),
        ("00:15", 4, "Bone Alley", "Gutter Saint is on his corner before the shift change."),
        ("00:40", 5, "Hotel Velvet office", "The office is quiet while Sister Static's set starts."),
        ("01:05", 6, "Cannery / Locker Row", "Deacon patrols the lockers during the shift change."),
        ("01:30", 7, "Club Halcyon DJ booth", "Sister Static is on the decks and the crowd masks the climb."),
        ("01:55", 8, "All nine blocks", "The clubs close and the Jackals start hunting."),
        ("02:20", 9, "Vault Room", "The alarm is already up; the Jackals are heading for the Cannery."),
        ("03:40", 10, "Any exfil E1-E5", "Last call: ten minutes to 04:00. Extract or FAIL."),
    ]
    for t, num, where, why in night_plan:
        title = next(j[1] for j in JOBS if j[0] == num)
        lines.append(f"| {t} | Job {num}: {title} | {where} | {why} |")
    lines += [
        "",
        "If the squad misses a scene, the Mile does not wait: move the job to the next beat or",
        "let a rival squad do it, and raise the price for the finale.",
        "",
        "## Running the arc",
        "",
        "- The Mile is a character. Named Jackals do not all tell the truth. Roll or decide before",
        "  the scene.",
        "- Chits go fast at the market and the bar; Mile Skills and unique loot are the rewards that",
        "  make squads stay loyal to the run. Make the squad earn the trainer's trust.",
        "- Jobs 8, 9 and 10 are the pressure points. A table that wants a quiet game can settle them",
        "  with proof, a code and a key instead of a fight. A table that wants a loud game can fight",
        "  through the DJ booth, the Vault door and the exfil.",
        "- Keep it tasteful. The Mile is a cyberpunk club district: neon, bass, chrome and sharp people.",
        "",
    ]
    return "\n".join(lines)


def main() -> None:
    OUT.mkdir(exist_ok=True)
    p = OUT / "arc_club_district.md"
    p.write_text(arc_md(), encoding="utf-8")
    print(f"Wrote {p} ({p.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
