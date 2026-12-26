"""Generate the Tiddy Mountain arc / long-session rewards pack.

Writes into tiddy_mountains/:
  arc_strip_club.md   a 5-act arc of 10 jobs that pay in riches, favors,
                      House Skills (skills taught only at the club) and
                      unique club-styled weapons, plus a one-long-night plan.

All content is deterministic and game-ready. Keep it tasteful.
"""

from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "tiddy_mountains"

ARC_NAME = "The Velvet Ledger"

# (act number, act title, levels, premise, jobs)
ACTS = [
    (1, "The Velvet Rope", "levels 1-3",
     "The players get in at Tiddy Mountain and learn the house rules: who lets you in, "
     "who watches the floor, and who takes your coat. Small jobs, small pay, first favors.",
     [1, 2]),
    (2, "The Short Crate", "levels 3-5",
     "Donnie Draco's side trade in high-powered rifles is one crate short. Otis's loading "
     "marks do not add up, and someone in the club is moving the stock.",
     [3, 4]),
    (3, "The Missing Dancer", "levels 5-7",
     "A dancer walked into a private room and never came out. The only lead sits in a "
     "lost-and-found box and behind a door in the Dead-End Hall Wing that only opens from inside.",
     [5, 6]),
    (4, "The Rival's Offer", "levels 7-9",
     "A rival club owner wants the VIP list and the dancers. The city licensing inspector "
     "wants a reason to close the doors. Both are pressing Donnie at once.",
     [7, 8]),
    (5, "Last Call", "levels 9-11",
     "The crime crew moves on the rifle stock during the headliner set. The club, the "
     "dancers and the Safe Room all come due in one night. The players pick who holds the keys.",
     [9, 10]),
]

# (number, title, act, giver, where, ask, twist, reward line, reward kind)
JOBS = [
    (1, "The Forged Invite", 1, "Sable", "Front door and Entrance Foyer",
     "A regular is paying cash to skip the queue with a VIP invitation that looks wrong. "
     "Spot the forgery and hand the man to Bruno without a scene.",
     "The man is a scout for the rival club owner. He carries a list of dancers' names.",
     "200 credits and Sable's favor",
     "riches, favor"),
    (2, "The Skipped Tab", 2, "Vesper", "Main Bar, Grand Stage Hall",
     "A VIP left a gold watch as collateral on a bar tab and never came back. Vesper wants "
     "the tab settled and the watch returned to the right hand, not to a thief.",
     "The watch was stolen from another regular, who is still in the hall.",
     "300 credits and the House Skill Bar Sight (taught by Vesper)",
     "riches, skill"),
    (3, "Loading Marks", 2, "Otis", "Back exit, loading area and bay B9",
     "Read the tyre tracks and crate marks on the bay floor and find out how many rifles are "
     "really missing. Otis will not leave the back door.",
     "The bay opens onto a sealed service tunnel. Someone used it last night.",
     "400 credits and Greta's favor (a bouncer who stands at your back)",
     "riches, favor"),
    (4, "The Sample Rifle", 2, "Donnie Draco", "Manager's Office to the buyer's car outside",
     "A buyer took Donnie's sample high-powered rifle on approval and stopped answering. "
     "Bring back the rifle and the money, or bring back proof of where they went.",
     "The buyer is a crew runner. The rifle is already promised to the crime crew.",
     "500 credits and the unique weapon Velvet Thunder",
     "riches, weapon"),
    (5, "The Locket", 3, "Penny", "Coat check and back room A2, Hall 1",
     "Penny's lost-and-found box is not at the coat check. Find it in the back room, find "
     "the dancer's locket inside, and do not read the name aloud.",
     "The locket holds the missing dancer's real name and a photo of the rival club owner.",
     "Sable's favor and the House Skill Inside Handle (taught by Sable)",
     "favor, skill"),
    (6, "The Door That Opens Inward", 3, "Sapphire", "Dead-End Hall Wing, Hall 1 and back room A5",
     "Sapphire saw the door of the Old Dressing Room open from the inside the night the dancer "
     "vanished. Get into the wing, get that door open, and speak to whoever opens it.",
     "A service android has kept the room clean for someone who still comes back.",
     "The House Skill Velvet Presence (taught by Sapphire) and the unique weapon Curtain Call",
     "skill, weapon"),
    (7, "The VIP Leak", 4, "Neon", "VIP Rooms 1-4 and the Champagne Room",
     "Somebody is copying the VIP list and pushing dancers to the rival club. Find the leak "
     "before the headliner set on Saturday.",
     "The leak is a paid debt, not a traitor's heart. Sable's debt is the first thread.",
     "800 credits and the dancers' favor (the troupe as witnesses, lookouts and escorts)",
     "riches, favor"),
    (8, "The Inspector's Price", 4, "Hilde", "Security/CCTV room",
     "The city licensing inspector is being paid to write the club up. Bring Hilde the proof "
     "and keep the club's own hands clean, or the shutters come down for good.",
     "The inspector's handler is a shell company of the rival club owner.",
     "600 credits and the House Skill Lockstep (taught by Hilde)",
     "riches, skill"),
    (9, "The Sound of the Override", 5, "Vex", "DJ booth, Grand Stage Hall",
     "The crime crew moves on the rifle stock during the headliner set. Hold the DJ booth "
     "with Vex and keep the lights and the sound in the club's hands.",
     "The crew's first move is to cut the power. The override key is the answer.",
     "The House Skill Sound Override (taught by Vex) and the unique weapon Encore",
     "skill, weapon"),
    (10, "The Safe Room", 5, "Donnie Draco", "Manager's Office, Safe Room D2 and the Dead-End Hall Wing",
     "The crew, the rival and the inspector all come for Donnie in one night. Decide who holds "
     "the club's keys: Donnie, the dancers, or the players. The Safe Room door opens from inside only.",
     "Whoever holds the keys sets the next chapter of the club, and who gets the rifle stock.",
     "2,000 credits, Donnie's favor (a rifle from his case) and the future of the club",
     "riches, favor, weapon"),
]

# (skill, trainer, unlocked by job, effect, not attainable elsewhere)
HOUSE_SKILLS = [
    ("Bar Sight", "Vesper", 2,
     "Read a room from behind the bar. Once per scene, ask the GM who in the room is lying, "
     "who is armed and who is out of money. Advantage on Insight checks while people are drinking.",
     "Only the bar staff of Tiddy Mountain teach it. No school, guild or other club does."),
    ("Inside Handle", "Sable", 5,
     "A word to the right person opens a locked staff door. Once per scene, call one staff "
     "favor to open a hall-wing door or a VIP door from the inside. Learn one secret from the club.",
     "Taught only to the club's trusted hands. The hall-wing doors have no hall-side key."),
    ("Velvet Presence", "Sapphire", 6,
     "Hold a crowd. While performing or speaking to a crowd, advantage on Persuasion and "
     "Intimidation checks, and enemies have disadvantage on the first attack against you in a scene.",
     "The troupe's stage secret. It is not sold, not written down, and never taught outside the Main Stage."),
    ("Lockstep", "Hilde", 8,
     "Read the club like a guard. Know every camera blind spot, staff route and lock code, "
     "and open staff doors with a DC 12 check instead of a fight. Advantage on Stealth in the halls.",
     "Hilde trains only those who have proved they will not open the hall-wing doors to the wrong side."),
    ("Sound Override", "Vex", 9,
     "One use per night: cut or boost all sound and light in one big hall or one corridor for 1 minute. "
     "The club falls quiet or the room fills with strobe.",
     "Only Vex holds the override key. The skill needs his implant, his console and his yes."),
]

# (weapon, type, made by, unlocked by job, look, power)
WEAPONS = [
    ("Velvet Thunder", "cut-down high-powered rifle", "Donnie Draco's rifle shop", 4,
     "Black velvet wrap over a champagne-gold shroud, a folded stock that hides in a coat, "
     "one brass plate stamped TIDDY MOUNTAIN.",
     "1d10 piercing, range 80/240 ft., reload 2. The first shot in a scene is silent. "
     "On a hit, the target makes a DC 13 Constitution save or is deafened for 1 minute."),
    ("Curtain Call", "hidden stage stiletto", "the dancers' troupe", 6,
     "A slim stage blade in a ribbon-wrapped sheath that clips inside a costume sleeve; "
     "a velvet ribbon on the grip.",
     "1d6 piercing, finesse, light. Can be drawn without being seen. On a surprise hit, "
     "the target cannot call for help until the end of its next turn."),
    ("Last Call", "chrome pump shotgun", "Vesper and the bar-back", 2,
     "Sawed down and chrome-polished, kept on a hook under the Main Bar beside the bar blade; "
     "a bottle opener welded to the slide.",
     "2d8 piercing, range 30/90 ft., reload 2, two-handed. Fires a warning blast that forces "
     "a DC 13 Wisdom save or the crowd in a 15 ft. cone drops prone. (Kept as a loan from Vesper.)"),
    ("Runway", "folding chrome baton", "the club's security androids", 3,
     "A two-part chrome baton with a stage-light bulb in the tip; folds to the size of a glass.",
     "1d6 bludgeoning, finesse, light. The tip can flash: once per short rest, one target in "
     "5 ft. makes a DC 12 Constitution save or is blinded until the end of its next turn."),
    ("Encore", "strobe pistol", "Vex and Hilde", 9,
     "A heavy pistol with a strobe lens under the barrel and a cable jack that fits the DJ console.",
     "1d8 piercing, range 50/150 ft., reload 2. Three charges: spend one to fire a strobe. "
     "Every creature in a 15 ft. cone makes a DC 13 Constitution save or is blinded for 1 minute. "
     "Recharges when plugged into the DJ console."),
]

FAVORS = [
    ("Sable", "One VIP room on the house, a secret from the VIP corridor, or a door opened at the right moment."),
    ("Greta", "A bouncer at your back for one scene. She does not chase into the hall wing."),
    ("Vesper", "The Main Bar as cover, a free bottle, or the truth about who skims the till."),
    ("the dancers' troupe", "Witnesses, lookouts, an escort through the front door, or a stage distraction."),
    ("Donnie Draco", "One rifle from his case, a meeting with a buyer, or a debt erased."),
    ("Hilde", "One camera blind spot, one door opened, or the break-glass release for 60 seconds (and every alarm)."),
]


def arc_md() -> str:
    lines = [
        f"# Tiddy Mountain — the arc: {ARC_NAME}",
        "",
        "A 5-act campaign arc of 10 jobs for a party of 4 to 6 characters. Each job pays in one or",
        "more of four kinds of reward: **riches** (credits), **favors** (a named staff member owes",
        "you), **House Skills** (skills that exist only inside Tiddy Mountain), and **unique weapons**",
        "built for the club and in the club's style.",
        "",
        "The jobs use the rooms, staff, keys and secrets from the rest of the Tiddy Mountain pack:",
        "`plan_strip_club.json`, `map_strip_club.svg`, `gm_pack/back_rooms.md`, `gm_pack/keys_secrets.md`,",
        "`gm_pack/stats_strip_club.md` (named `gm_pack/stats.md` in the theme folder), and `gm_pack/night.md`.",
        "",
        "## How the arc runs",
        "",
        "- One job per session, or two short jobs per session for a fast table.",
        "- A job unlocks when its act starts. The players can take the jobs in any order inside an act.",
        "- Each job can be solved with talk, stealth, a trade or a fight. The GM picks the route that fits",
        "  the table and the characters.",
        "- A failed job is not the end. The club remembers: the price goes up, the favor is owed the other",
        "  way, or the rival takes the job over.",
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
        "## House Skills — skills not attainable elsewhere",
        "",
        "These skills exist only at Tiddy Mountain. No school, guild, shop or other club teaches them.",
        "A House Skill is earned, not bought: the job listed must be finished, and the trainer must say yes.",
        "Once learned it stays with the character. It does not count against class limits unless the GM says so.",
        "",
        "| House Skill | Trainer | Unlocked by | Effect | Why it is exclusive |",
        "| --- | --- | --- | --- | --- |",
    ]
    for skill, trainer, job, effect, why in HOUSE_SKILLS:
        lines.append(f"| **{skill}** | {trainer} | Job {job} | {effect} | {why} |")
    lines += [
        "",
        "## Unique weapons — all styled like the club",
        "",
        "Each weapon is one of a kind. The club's colours are black velvet, champagne gold, chrome",
        "and pink neon. Donnie's rifle shop makes the rifles; the bar, the troupe, the security androids",
        "and the DJ booth make the rest. A weapon belongs to one owner and is not sold in any shop.",
        "",
        "| Weapon | Type | Made by | Unlocked by | Look | Power |",
        "| --- | --- | --- | --- | --- | --- |",
    ]
    for name, kind, maker, job, look, power in WEAPONS:
        lines.append(f"| **{name}** | {kind} | {maker} | Job {job} | {look} | {power} |")
    lines += [
        "",
        "## Favors — what a named staff favor buys",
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
        f"| Riches | {sum(1 for j in JOBS if 'riches' in j[8])} jobs pay credits | Jobs {', '.join(str(j[0]) for j in JOBS if 'riches' in j[8])} |",
        f"| Favors | {sum(1 for j in JOBS if 'favor' in j[8])} job favors plus the favor table above | Jobs {', '.join(str(j[0]) for j in JOBS if 'favor' in j[8])} |",
        f"| House Skills | {len(HOUSE_SKILLS)} exclusive skills | Jobs {', '.join(str(h[2]) for h in HOUSE_SKILLS)} |",
        f"| Unique weapons | {len(WEAPONS)} one-of-a-kind weapons | Jobs {', '.join(str(w[3]) for w in sorted(WEAPONS, key=lambda x: x[3]))} (one is a loan from Vesper) |",
        "",
        "Total cash across all 10 jobs: 5,350 credits, plus what the players take from the vault,",
        "the rifle cases and the VIP lockboxes (see the Treasure requirement and `gm_pack/keys_secrets.md`).",
        "",
        "## Option: one long night (all 10 jobs in a single session)",
        "",
        "Run the whole arc as one long session from open to lock-up. Use the hour-by-hour clock in",
        "`gm_pack/night.md`. Each job is a scene; the club keeps moving between them.",
        "",
        "| Time | Job | Where | Why it happens now |",
        "| --- | --- | --- | --- |",
    ]
    night_plan = [
        ("19:00", 1, "Front door", "The queue is long and the forged invite shows up at the rope."),
        ("19:45", 2, "Main Bar", "The first VIP tab is skipped while the first show starts."),
        ("20:30", 3, "Loading bay B9", "The liquor truck leaves; Otis counts the crates again."),
        ("21:00", 5, "Back room A2", "Penny sends the players for the lost-and-found box at the peak of the crowd."),
        ("21:45", 7, "VIP corridor", "The VIP list goes missing during the headliner rush."),
        ("22:15", 4, "Manager's Office and the buyer's car", "Donnie's buyer calls from the curb."),
        ("22:45", 8, "Security/CCTV", "The inspector arrives unannounced and asks to see the books."),
        ("23:30", 6, "Dead-End Hall Wing, A5", "Sapphire sees the A5 door open from the inside."),
        ("00:30", 9, "DJ booth", "The power dips during the late set; the crew makes its first move."),
        ("02:00", 10, "Manager's Office and Safe Room D2", "Last call becomes the climax. The hall doors are still locked."),
    ]
    for t, num, where, why in night_plan:
        title = next(j[1] for j in JOBS if j[0] == num)
        lines.append(f"| {t} | Job {num}: {title} | {where} | {why} |")
    lines += [
        "",
        "If the players miss a scene, the club does not wait: move the job to the next hour or let the",
        "rival do it, and raise the price for the finale.",
        "",
        "## Running the arc",
        "",
        "- The club is a character. Named staff do not all tell the truth. Roll or decide before the scene.",
        "- Riches go fast at the bar; House Skills and weapons are the rewards that make the players stay loyal",
        "  to the club. Make the players earn the trainer's trust.",
        "- Jobs 8, 9 and 10 are the pressure points. A table that wants a quiet game can settle them with",
        "  proof, a code and a key instead of a fight. A table that wants a loud game can fight through the",
        "  club, the DJ booth and the hall wing.",
        "- Keep it tasteful. The club is a nightclub: neon, music, velvet, chrome and sharp people.",
        "",
    ]
    return "\n".join(lines)


def main() -> None:
    OUT.mkdir(exist_ok=True)
    p = OUT / "arc_strip_club.md"
    p.write_text(arc_md(), encoding="utf-8")
    print(f"Wrote {p} ({p.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
