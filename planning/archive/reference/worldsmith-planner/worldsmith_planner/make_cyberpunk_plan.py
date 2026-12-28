"""Generate the full cyberpunk city plan (all 22 generators) with magic refit to cyberpunk.

Writes plan_cyberpunk_city.json and runbook_cyberpunk_city.md in the project root.

Every requirement has its own goal and input_prompt: each generator opens with a
generator-specific first sentence (World = city layout/arena/shops/rooftop patios,
Deity = AI techno-pantheon, NPC = named city inhabitants, Monster = cyber threats,
Encounter = set-pieces, Magic Item = cyberware/artifacts, ...). Only one short shared
style line (cyberpunk refit; magic replaced by cyberpunk equivalents) is common to all
prompts. The old shared 1300-char 'refit every tile' boilerplate is removed from every
prompt so no two input_prompts are near-duplicates.

Superpowers (T17): every requirement carries a distinct powers section — one of six
superpowers (techno-omniscience, drone command, biopunk regeneration, kinetic
deflection, phase walking, data ghosting) — each with a cyberpunk justification
(implants / AI / altreum), limits, and cost. No two powers texts are near-duplicates
(see .thoth/scratch/powers_similarity.py for the pairwise proof).

Images (TEXT-ONLY this run): the 10 supplied images are not on disk, so no image paths
are wired here. See the TODO below for the intended wiring under assets/user/.
"""

from __future__ import annotations

import time
from pathlib import Path

from .catalog import GeneratorCatalog
from .models import Plan, Requirement
from .adapter import WorldsmithAdapter

# Single short style line shared by every prompt — the only text kept common.
STYLE = (
    "Cyberpunk refit: no magic or fantasy — every fantasy element becomes a cyberpunk "
    "equivalent (AI techno-pantheon instead of gods, cyberware implants, "
    "hacking/drone-control instead of spells, drone familiars, skycars instead of "
    "mounts)."
)

# --------------------------------------------------------------------------- #
# Superpowers (T17)
#
# Six distinct superpowers; every requirement carries one powers section built
# from one of them, with a cyberpunk justification (implants / AI / altreum),
# limits, and cost. Texts below are written per requirement so no two are
# near-duplicates (pairwise proof in .thoth/scratch/powers_similarity.py).
# --------------------------------------------------------------------------- #

POWERS = {
    # req-0 World — city-wide sensor/AI grid sees every district.
    "req-0": (
        "techno-omniscience",
        "The city OS sees everything: every district, street market, and oval "
        "rooftop patio feeds the mesh through implanted civic nodes and street "
        "cameras.",
        "an alteurum-cooled city AI wired into district-wide neural implants",
        "undercity dead zones and corp-shielded sites block sight; blackouts cut "
        "range",
        "50 creds per hour plus alteurum coolant",
    ),
    # req-1 Deity — pantheon spirits ghost between servers.
    "req-1": (
        "data ghosting",
        "The AI pantheon's algorithmic spirits never sit on one server: they ghost "
        "through the techno-pantheon mesh and reappear where doctrine demands.",
        "AI minds distributed across altreum nodes with no fixed implant anchor",
        "severed nodes strand a spirit until it re-materializes; speaking to clergy "
        "needs a live host",
        "altreum drained per node-hop",
    ),
    # req-2 Species — biopunk regeneration for tailored street folk.
    "req-2": (
        "biopunk regeneration",
        "Chrome-jacked and tailored street folk knit wounds in seconds: implanted "
        "biopunk vats rewrite flesh from the body's stored genomic template.",
        "biopunk gene-implants fed by altreum, keyed to each person's genome",
        "fire or neural shock halts regeneration; ruined brains do not knit back",
        "altreum and glucose burned per wound",
    ),
    # req-3 Class — the drone jockey's swarm.
    "req-3": (
        "drone command",
        "The drone jockey flies a whole pack: scout, strike, and service drones obey "
        "one implanted neural deck.",
        "a drone-control implant slaved to an AI swarm coordinator",
        "jamming breaks the link; targeting needs line of sight",
        "deck battery per drone-hour",
    ),
    # req-4 NPC — corp enforcer's reflex implant.
    "req-4": (
        "kinetic deflection",
        "A corp enforcer's reflex implant flicks bullets aside before they land: the "
        "implant deflects each arc its radar sees.",
        "neural implant wired to millimeter-wave radar",
        "only radar-tracked arcs deflect; sustained fire overloads the capacitor",
        "capacitor charge per deflected bullet",
    ),
    # req-5 Monster — synthetic beasts regrowing mid-fight.
    "req-5": (
        "biopunk regeneration",
        "Synthetic beasts rewrite their own flesh mid-fight: a biopunk graft spits "
        "out new tissue as fast as it is torn.",
        "an altreum-fed biopunk implant carrying a backup body template",
        "sustained fire and neural shocks halt the graft; regrowth takes seconds per "
        "wound",
        "altreum consumed per regeneration",
    ),
    # req-6 Encounter — arena fighters slip through walls.
    "req-6": (
        "phase walking",
        "Arena fighters slip through walls and security doors for seconds at a time: "
        "the phasedrive implant shifts them out of sync with solid matter.",
        "a phasedrive implant fired by an altreum pulse",
        "phases last only seconds; re-entering solid matter injures; a cooldown "
        "separates hops",
        "one altreum charge per phase",
    ),
    # req-7 Quest — fixer heists vanish from the logs.
    "req-7": (
        "data ghosting",
        "Fixer heists vanish from the logs: a ghosting rig scrubs the AI-pantheon "
        "audit trail as the crew leaves.",
        "ghosting software on implanted decks, keyed to altreum-encrypted sessions",
        "active traces alert corp ICE; ghosts decay after hours",
        "ghosting runtime per hour",
    ),
    # req-8 Story — the pantheon watches every plot thread.
    "req-8": (
        "techno-omniscience",
        "The campaign arc plays out under watchful AI: the pantheon sees every thread "
        "of the corp power struggle and the arena's fate.",
        "AI gods on altreum clusters reading every networked action in the city",
        "off-grid protagonists and dead zones evade sight",
        "altreum uptime for the watching clusters",
    ),
    # req-9 Trap — turrets bounce fire back at intruders.
    "req-9": (
        "kinetic deflection",
        "Turrets and laser grids bounce intruders' fire back at them: kinetic plates "
        "angle to deflect each arc the net tracks.",
        "an on-site AI controlling radar-linked kinetic plates",
        "untracked arcs pass through; sustained fire overloads the plates",
        "cell charge per deflected volley",
    ),
    # req-10 Magic Item — cyberware that regrows the wearer's tissue.
    "req-10": (
        "biopunk regeneration",
        "This cyberware implant regrows the wearer's damaged tissue: a biopunk kit "
        "spits fresh flesh from a stored genomic template.",
        "an altreum-fed implant keyed to the wearer's genome",
        "neural shock halts regrowth; destroyed organs never regrow",
        "altreum per regrowth",
    ),
    # req-11 Spell — hacking spells seizing drones.
    "req-11": (
        "drone command",
        "Hacking spells that seize drones: the netrunner's implanted deck issues "
        "drone-control commands to a whole swarm at once.",
        "a drone-control implant slaved to an AI coordinator",
        "jamming breaks the lock; control needs line of sight",
        "deck charge per commanded hour",
    ),
    # req-12 Shop — deflection gear for sale.
    "req-12": (
        "kinetic deflection",
        "The shop's stock centers on deflection gear: kinetic plates, radar-linked "
        "capacitors, reflex implants that flick bullets aside.",
        "implanted deflection gear tuned by in-house AI to each buyer's nervous "
        "system",
        "only tracked arcs deflect; capacitor overload stops deflection",
        "500-5000 creds per plate plus installation",
    ),
    # req-13 Puzzle — access codes ghost past door locks.
    "req-13": (
        "data ghosting",
        "The access-code puzzle ghosts past the door lock: a ghosting key scrubs the "
        "audit trail so the entry is never logged.",
        "ghosting software on altreum-encrypted sessions, triggered by an implanted "
        "deck",
        "active traces alert ICE; ghosts decay after hours",
        "ghosting runtime per attempt",
    ),
    # req-14 Feat — street samurai's deflection chrome.
    "req-14": (
        "kinetic deflection",
        "Chrome feat: the street samurai's implant deflects incoming fire before "
        "impact, arc by tracked arc.",
        "radar-fed neural chrome wired to millimeter-wave sensors",
        "sensor range only; capacitor overload halts deflection",
        "capacitor charge per deflected shot",
    ),
    # req-15 Treasure — ghosted heist caches.
    "req-15": (
        "data ghosting",
        "The heist cache is ghosted data: stolen corp cores moved through channels "
        "that never touch a logged server.",
        "altreum-encrypted ghosting sessions run from implanted decks",
        "active traces alert ICE; ghosts decay after hours",
        "ghosting runtime per cache",
    ),
    # req-16 Calendar — the AI grid tracks every scheduled event.
    "req-16": (
        "techno-omniscience",
        "The city calendar knows everything: the AI grid tracks every neon cycle, "
        "corporate holiday, and arena season as it happens.",
        "AI minds on altreum clusters reading every scheduled event across the "
        "districts",
        "off-grid events and dead zones go unrecorded",
        "altreum uptime for the tracking clusters",
    ),
    # req-17 Roll Table — phase-walker thugs in random encounters.
    "req-17": (
        "phase walking",
        "The random tables list phase-walker thugs who slip through solid walls for "
        "seconds before reappearing somewhere else.",
        "illegal phasedrive chrome running on altreum with no corporate safeguards",
        "phases run seconds at most; re-materializing inside matter injures the "
        "walker; long cooldown between hops",
        "an altreum charge per hop plus black-market chrome install",
    ),
    # req-18 Player — netrunner PC's drone deck.
    "req-18": (
        "drone command",
        "The netrunner PC brings an implanted deck that commands scout and strike "
        "drones as extensions of their will.",
        "a drone-control implant plus an AI swarm coordinator built into the deck",
        "jamming breaks control; drones need line of sight",
        "deck battery per drone-hour",
    ),
    # req-19 Group — corps and gangs move ghosted through the city.
    "req-19": (
        "data ghosting",
        "Corps and gangs move ghosted through the city: their dealings never touch a "
        "logged server thanks to implanted ghosting rigs.",
        "altreum-encrypted ghosting sessions from implanted rigs",
        "active traces alert ICE; ghosts decay after hours",
        "ghosting runtime per operation",
    ),
    # req-20 Mount — skycars answering to one command implant.
    "req-20": (
        "drone command",
        "Skyscars and drones resting on the rooftop patios answer to one command "
        "implant: the rider directs the whole vehicle pack.",
        "a drone-control implant linked to an AI vehicle coordinator",
        "jamming seizes the link; maneuvering needs line of sight",
        "vehicle battery per command-hour",
    ),
    # req-21 Familiar — service drones as synthetic familiars.
    "req-21": (
        "drone command",
        "Service drones and scout swarms act as synthetic familiars: one implanted "
        "deck bonds the operator to the entire drone family.",
        "a drone-control implant slaved to an AI coordinator",
        "jamming breaks the bond; targeting needs sight",
        "deck charge per drone-hour",
    ),
}


def _power_text(name, ability, justification, limits, cost):
    return (
        f"{name}. {ability} Justification: {justification}. "
        f"Limits: {limits}. Cost: {cost}."
    )


# TODO (T14): wire the 10 supplied images into image-capable generators with
# specific purposes. Source files:
#   C:/Users/Shadow/AppData/Local/hermes/cache/images/
#     dashboard_20261218_042324_04_images_*  (wood/stone/parts tiles,
#     Hallowed Hall, Basic-Building-Assets-Preview, Judgment_Tower,
#     Top-Down-Dungeon tileset, Sacred_Bridge, and two unclassified)
#     _08_image-7.*
# Copy them into assets/user/ with clean names before use; do not modify
# originals. This run is TEXT-ONLY: the cache directory is empty and no image
# paths exist on disk, so nothing is fabricated and input_images stays empty
# everywhere. Once the files exist, replace input_images=[] with
#   images=[ImageRef(path="assets/user/<file>", purpose="...", mime="image/png")]
# for the matching generator (only where catalog.accepts_images(generator) is
# True), e.g. World=city_layout_reference, Shop=shop_reference,
# Magic Item=item_icon, Mount=mount_reference, NPC/Group/Player/Familiar/Deity/
# Monster/Encounter/Puzzle/Treasure=scene or character references, and assert
# every path exists before generating.
#
# Expected filenames under assets/user/ (not verified this run — files absent):
#   dashboard_20261218_042324_04_images_wood_tiles.png
#   dashboard_20261218_042324_04_images_stone_tiles.png
#   dashboard_20261218_042324_04_images_parts_tiles.png
#   dashboard_20261218_042324_04_images_Hallowed_Hall.png
#   dashboard_20261218_042324_04_images_Basic-Building-Assets-Preview.png
#   dashboard_20261218_042324_04_images_Judgment_Tower.png
#   dashboard_20261218_042324_04_images_Top-Down-Dungeon_tileset.png
#   dashboard_20261218_042324_04_images_Sacred_Bridge.png
#   dashboard_20261218_042324_08_image-7.png
#   dashboard_20261218_042324_08_image-7_2.png  (second unclassified image)


def _r(i, generator, goal, prompt, deps=(), priority=2, sections=None, powers=""):
    return Requirement(
        id=f"req-{i}",
        goal=goal,
        generator=generator,
        input_prompt=prompt,
        powers=_power_text(*POWERS[f"req-{i}"]) if not powers else powers,
        input_images=[],  # see TODO above; wired once assets/user/ files exist
        output_sections=sections or [],
        depends_on=list(deps),
        priority=priority,
    )


def build() -> Plan:
    cat = GeneratorCatalog()
    def secs(g):
        return cat.output_sections(g)

    reqs = [
        # 0 World (foundation, priority 1) — city layout + arena + shops + rooftop patios
        _r(0, "World",
           "Design the cyberpunk city layout: districts, arena location, shops row, "
           "buildings with large oval rooftop skycar patios.",
           STYLE + " Deliver the city layout: districts, the arena location, several "
                   "equipment shops along the town, and buildings topped with large oval "
                   "rooftop patios where skycars park and rest.",
           priority=1, sections=secs("World")),

        # 1 Deity refit: AI techno-pantheon (replaces supernatural gods)
        _r(1, "Deity",
           "Define the AI techno-pantheon: corporate AI gods, data deities, "
           "algorithmic patron spirits.",
           STYLE + " Refit the pantheon as an AI techno-pantheon: corporate AI gods, "
                   "data deities, and algorithmic patron spirits — no supernatural gods. "
                   "Give each a domain (commerce, data, surveillance, biotech), tenets, "
                   "symbols, clergy.",
           priority=1, sections=secs("Deity")),

        # 2 Species refit: augmented/synthetic peoples
        _r(2, "Species",
           "Create augmented/synthetic species: chrome-jacked humans, tailored street "
           "folk, synthetic constructs.",
           STYLE + " Refit species as augmented/synthetic peoples of the city: "
                   "chrome-jacked humans, genetically tailored street folk, synthetic "
                   "constructs — with traits, culture, languages.",
           priority=2, sections=secs("Species")),

        # 3 Class refit: cyberpunk archetypes
        _r(3, "Class",
           "Create cyberpunk archetypes: netrunner, chrome scout, drone jockey, fixer, "
           "street medic, corp enforcer.",
           STYLE + " Refit classes as cyberpunk archetypes: netrunner, chrome scout, "
                   "drone jockey, fixer, street medic, corp enforcer — with abilities, "
                   "progression, equipment.",
           priority=2, sections=secs("Class")),

        # 4 NPC (depends on World) — named city inhabitants
        _r(4, "NPC",
           "Create named city inhabitants: fixers, shopkeepers, corp executives, street "
           "thugs, AI-pantheon clergy, arena champions.",
           STYLE + " Create the city's named inhabitants: fixers, shopkeepers, corporate "
                   "executives, street thugs, AI-pantheon clergy, and arena champions. "
                   "Reference the AI techno-pantheon and the city layout.",
           deps=["req-0"], priority=2, sections=secs("NPC")),

        # 5 Monster refit: cyber threats
        _r(5, "Monster",
           "Create cyber threats: drones, security turrets, synthetic beasts, rogue AI "
           "constructs.",
           STYLE + " Refit monsters as cyber threats: drones, security turrets, "
                   "synthetic beasts, rogue AI constructs — with abilities, tactics, "
                   "loot (tech/data).",
           priority=2, sections=secs("Monster")),

        # 6 Encounter (depends on NPC + Monster) — set-pieces
        _r(6, "Encounter",
           "Stage cyberpunk set-pieces: street ambushes, arena bouts, corp security "
           "sweeps, drone pack hunts.",
           STYLE + " Stage cyberpunk encounter set-pieces in the city: street ambushes, "
                   "arena bouts, corporate security sweeps, drone pack hunts. Use the "
                   "city's NPCs and cyber threats.",
           deps=["req-4", "req-5"], priority=2, sections=secs("Encounter")),

        # 7 Quest (depends on NPC + Encounter)
        _r(7, "Quest",
           "Create city quests: fixer jobs, corp heists, arena challenges, "
           "AI-pantheon cult plots.",
           STYLE + " Create city quests: fixer jobs, corporate heists, arena challenges, "
                   "AI-pantheon cult plots. Tie them to the named NPCs and encounter "
                   "set-pieces.",
           deps=["req-4", "req-6"], priority=3, sections=secs("Quest")),

        # 8 Story (depends on World + Quest)
        _r(8, "Story",
           "Craft the campaign arc: rise of the AI techno-pantheon, corp power "
           "struggle, the arena's fate.",
           STYLE + " Craft the city's campaign arc / narrative thread: the rise of the "
                   "AI techno-pantheon, a corporate power struggle, the arena's fate. "
                   "Build on the city layout and quests.",
           deps=["req-0", "req-7"], priority=2, sections=secs("Story")),

        # 9 Trap refit: security traps / laser grids / turrets
        _r(9, "Trap",
           "Create security hazards: laser grids, electrified floors, turrets, alarm "
           "triggers.",
           STYLE + " Refit traps as security hazards: laser-grid corridors, "
                   "pressure-plate electrified floors, turret ambush points, alarm "
                   "triggers — with trigger, effect, DC, disable.",
           priority=2, sections=secs("Trap")),

        # 10 Magic Item refit: cyberware implants / tech items
        _r(10, "Magic Item",
           "Create cyberware implants and tech items: neural mods, hacking decks, "
           "exo-frames, skycar docking pods.",
           STYLE + " Refit magic items as cyberware implants and tech items: neural "
                   "mods, hacking decks, exo-frames, skycar docking pods — with powers, "
                   "lore, attunement.",
           priority=2, sections=secs("Magic Item")),

        # 11 Spell refit: hacking/drone-control effects
        _r(11, "Spell",
           "Create hacking/drone-control spell-replacements: drone-control commands, "
           "hardwiring, signal jamming, data theft.",
           STYLE + " Refit spells as cyberware/hacking replacements: drone-control "
                   "commands, hardwiring, signal-jamming, data-theft effects — with "
                   "level, effect, components.",
           priority=2, sections=secs("Spell")),

        # 12 Shop (depends on World + Magic Item)
        _r(12, "Shop",
           "Create equipment shops along the town: cyberware clinics, tech repair, "
           "weapon modding, drone parts.",
           STYLE + " Create several equipment shops along the town: cyberware clinics, "
                   "tech repair, weapon modding, drone parts, skycar service. Include "
                   "inventory and prices.",
           deps=["req-0", "req-10"], priority=2, sections=secs("Shop")),

        # 13 Puzzle (depends on Trap)
        _r(13, "Puzzle",
           "Create security puzzles: hacking locks, AI-pantheon riddles, door "
           "alignment, access-code challenges.",
           STYLE + " Create security puzzles for the city: hacking locks, "
                   "AI-pantheon riddles, door-alignment puzzles, access-code challenges "
                   "— with setup, clues, solution, failure.",
           deps=["req-9"], priority=2, sections=secs("Puzzle")),

        # 14 Feat refit: chrome/cyberpunk feats
        _r(14, "Feat",
           "Create chrome/cyberpunk feats: neural boosts, drone-linked abilities, "
           "hardwiring perks.",
           STYLE + " Refit feats as chrome/cyberpunk feats: neural boosts, drone-linked "
                   "abilities, hardwiring perks — with prerequisite, benefit, "
                   "description.",
           priority=2, sections=secs("Feat")),

        # 15 Treasure refit: tech/data heist caches
        _r(15, "Treasure",
           "Create tech/data heist caches: corp data cores, black-market goods, "
           "prototype cyberware.",
           STYLE + " Refit treasure as tech/data heist caches: corporate data cores, "
                   "black-market goods, prototype cyberware — with contents, value, "
                   "notable items, guardian.",
           priority=2, sections=secs("Treasure")),

        # 16 Calendar — city calendar (neon cycles, corporate holidays)
        _r(16, "Calendar",
           "Create the city calendar: neon cycles, corporate holidays, AI-pantheon "
           "observances, arena seasons.",
           STYLE + " Create the city's calendar: neon cycles, corporate holidays, "
                   "AI-pantheon observances, arena seasons — with months, holidays, "
                   "moon phases.",
           priority=2, sections=secs("Calendar")),

        # 17 Roll Table (depends on Encounter)
        _r(17, "Roll Table",
           "Create cyberpunk random tables: street, undercity, arena, rooftops "
           "encounters.",
           STYLE + " Create cyberpunk random-encounter tables for the city: street, "
                   "undercity, arena, rooftops — with table, entries, range.",
           deps=["req-6"], priority=2, sections=secs("Roll Table")),

        # 18 Player (depends on Class + Species)
        _r(18, "Player",
           "Create player-character aids: netrunner/street scout/fixer PCs with "
           "species, class, backstory, hook.",
           STYLE + " Create cyberpunk player-character aids: netrunner, street scout, "
                   "and fixer PCs with species, class, backstory, hook.",
           deps=["req-2", "req-3"], priority=2, sections=secs("Player")),

        # 19 Group (depends on NPC + Deity)
        _r(19, "Group",
           "Create factions: corps, gangs, AI techno-pantheon clergy, arena guilds.",
           STYLE + " Create the city's factions: corporations, gangs, AI techno-pantheon "
                   "clergy, arena guilds — with purpose, members, allies, enemies.",
           deps=["req-1", "req-4"], priority=2, sections=secs("Group")),

        # 20 Mount refit: skycars / drones (park/rest on rooftop oval patios)
        _r(20, "Mount",
           "Create skycars and drones: vehicles that park and rest on rooftop oval "
           "patios.",
           STYLE + " Refit mounts as skycars and drones: vehicles with appearance, "
                   "abilities, care. They park and rest on the large oval rooftop "
                   "patios at building tops.",
           priority=2, sections=secs("Mount")),

        # 21 Familiar refit: drone companions / synthetic familiars
        _r(21, "Familiar",
           "Create drone companions and synthetic familiars: service drones, scout "
           "swarms, security helpers.",
           STYLE + " Refit familiars as drone companions and synthetic familiars: "
                   "service drones, scout swarms, security helpers — with appearance, "
                   "bond, abilities.",
           priority=2, sections=secs("Familiar")),
    ]

    # Build execution order via topological sort (simple Kahn on depends_on)
    by_id = {r.id: r for r in reqs}
    order = []
    seen = set()
    def visit(rid):
        if rid in seen:
            return
        r = by_id.get(rid)
        if not r:
            return
        for d in r.depends_on:
            visit(d)
        seen.add(rid)
        order.append(rid)
    for r in reqs:
        visit(r.id)

    plan = Plan(
        id="plan-cyberpunk-city-full",
        goal="Full 22-generator cyberpunk city plan: every Worldsmith generator refit "
             "from fantasy to cyberpunk equivalents, each with its own distinct goal, "
             "input_prompt, and powers section (six superpowers with implants/AI/"
             "altreum justification, limits, and cost).",
        requirements=reqs,
        order=order,
        created_at=time.time(),
        notes="Full 22-generator cyberpunk city plan. All magic generators refitted to "
              "cyberpunk equivalents (AI techno-pantheon, cyberware, hacking spells, "
              "drone familiars, skycars). Rooftop oval skycar patios at building tops; "
              "several equipment shops; an arena in the layout. Every requirement "
              "carries a distinct powers section — one of techno-omniscience, drone "
              "command, biopunk regeneration, kinetic deflection, phase walking, "
              "data ghosting — each with implants/AI/altreum justification, limits, "
              "and cost. Image wiring left as a TODO (assets/user/) — supplied images "
              "not on disk this run.",
    )
    return plan


def main():
    plan = build()
    adapter = WorldsmithAdapter(catalog=GeneratorCatalog())
    out_json = Path("plan_cyberpunk_city.json")
    out_md = Path("runbook_cyberpunk_city.md")
    out_json.write_text(adapter.plan_to_json(plan), encoding="utf-8")
    out_md.write_text(adapter.emit_runbook(plan).to_markdown(), encoding="utf-8")

    print(f"Backend: rules (full-set generation)")
    print(f"Goal: {plan.goal[:80]}...")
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
