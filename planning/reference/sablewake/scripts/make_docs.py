#!/usr/bin/env python3
"""Generate docs/CITY_PLAN.md, docs/WORLDSMITH_SYNC.md and worldsmith/plan.json from the data files."""
import json
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DATA = ROOT / "data"
OUT_DOCS = ROOT / "docs"
OUT_WS = ROOT / "worldsmith"

city = json.loads((DATA / "city.json").read_text())
sites_doc = json.loads((DATA / "sites.json").read_text())
lore = json.loads((DATA / "lore.json").read_text())
scene = json.loads((ROOT / "public" / "scene.json").read_text())

sites = list(sites_doc["sites"])
known = {s["id"] for s in sites}
for s in scene["sites"]:
    if s["id"] not in known:
        sites.append({
            **s,
            "special": "docks", "w": 210, "d": 74, "facing": "S", "retailType": None,
            "desc": "Four cargo piers, two gantry cranes, a container yard, and the Tideborn smuggling berths. The sunken cargo skiff lies under the second crane.",
        })
site_by_id = {s["id"]: s for s in sites}
district_by_id = {d["id"]: d for d in city["districts"]}

GLB_PATH = ROOT / "output" / "Sablewake.glb"
glb_stats = {}
if GLB_PATH.exists():
    raw = GLB_PATH.read_bytes()
    jl = struct.unpack("<I", raw[12:16])[0]
    g = json.loads(raw[20:20 + jl])
    tris = 0
    verts = 0
    for m in g.get("meshes", []):
        for p in m.get("primitives", []):
            if "indices" in p:
                tris += g["accessors"][p["indices"]]["count"] // 3
            if "POSITION" in p.get("attributes", {}):
                verts += g["accessors"][p["attributes"]["POSITION"]]["count"]
    glb_stats = {
        "nodes": len(g.get("nodes", [])), "meshes": len(g.get("meshes", [])),
        "materials": len(g.get("materials", [])), "textures": len(g.get("textures", [])),
        "triangles": tris, "vertices": verts, "size_mb": len(raw) / (1024 * 1024),
    }

LINE = {l["id"]: l for l in city["metro"]["lines"]}
KIND_LABEL = {
    "landmark": "Landmark", "civic": "Civic", "service": "Service", "nightlife": "Nightlife",
    "shop": "Shop", "retail": "Retail", "gang": "Gang", "player": "Player crew",
    "mecha": "Mecha", "industrial": "Industry",
}
GENERATOR_LABEL = {
    "world": "World", "maps": "Maps", "group": "Group", "calendar": "Calendar",
    "encounter": "Encounter", "quest": "Quest", "npc": "NPC", "shop": "Shop",
    "story": "Story", "session": "Session", "treasure": "Treasure", "rollTable": "Roll Table",
}
WS_SUBFOLDER = {
    "world": "01 World Overview", "maps": "02 Maps", "group": "03 Groups & Factions",
    "calendar": "04 Calendar", "encounter": "05 Encounters", "quest": "06 Quests & Story",
    "story": "06 Quests & Story", "session": "07 Sessions", "npc": "08 NPCs", "shop": "09 Shops",
    "treasure": "10 Loot & Tables", "rollTable": "10 Loot & Tables",
}

WS_PROMPTS = {
    "sablewake-world": "Build a system-agnostic cyberpunk island city called Sablewake, year 2089, tagline 'The city that never sleeps, because the tide won't let it.' Seven districts: Meridian Core (civic), Neon Row (nightlife), The Stack (apartment towers), Foundry Flats (docks and industry), Glasswater (corporate marina), Undertow (night market and canals), and Rustline Yard (mecha bay outside the city limit). Two rival gangs, the Chrome Jackals and the Tideborn, are ready for war over a sunken neural-core haul. The player crew, The Tally, owns Warehouse 13. Mechs are banned in town without a Class-M license (Municipal Code 44-B), so civilians park at the Rustline Mecha Bay and ride the Metrolink.",
    "sablewake-city-map": "Top-down cyberpunk map of Sablewake island. Show the whole island, the three bridges to the mainland (Eastgate Causeway to the east, Tideway Bridge to the southwest, Metrolink Rail Span to the west), seven labeled districts, the nine fuel/liquor/dispensary sites, Rustline Mecha Bay and its parking pads outside the checkpoint, the ring road, and the Cyan Loop and Causeway Spur metro lines with stations. Neon dark palette, readable labels, grid.",
    "meridian-square-street": "Street-level tactical map of Meridian Square in Meridian Core, Sablewake. Show the plaza with The Wake holo-spire, amphitheater steps, event screen, market stalls and fountain ring; City Hall, Sablewake General Hospital, Precinct 9, Fire Station 1, Central Library, and Meridian Exchange station. Mark road approaches, crosswalks, camera drone posts, and crowd-cover spots for the Tidefall Festival.",
    "neon-row-street": "Street-level tactical map of Neon Row, Sablewake's nightlife strip. Include The Glitch, Static Bloom, Kuro Karaoke, Holovio Arcade, Green Hour Dispensary, Noodle Circuit and The Kennel (Chrome Jackals HQ) at the east end. Show the elevated metro line and Neon Row station along the south edge, back alleys, club doors and bouncer posts, noodle stalls, and Jackal lookout corners. This is a cyberpunk nightlife district with wet streets and bright signs.",
    "foundry-docks-street": "Street-level tactical map of Foundry Flats and the Foundry Docks in Sablewake. Include Warehouse 13 (Warehouse 13 sign, three loading bays, mech-height freight door, The Tally crew HQ), The Anchor (Tideborn HQ), QuayMart Liquor, Quay Hardware, Volt Yard Substation, Sablewake Waterworks, Foundry Flats metro station, four cargo piers, two gantry cranes, container stacks and the Tideborn smuggling berths. Mark the sunken skiff under the second crane.",
    "rustline-mecha-bay": "Street-level tactical map of Rustline Yard, outside the Sablewake city limit. Show the Rustline Mecha Bay with four service bays, repair gantries, charging yard, parts shop; six numbered mech parking pads P1-P6; Redline Gas & Charge; the Mecha License Checkpoint arch with scanner lane and barrier arms; Causeway Gate Metrolink station; the elevated Causeway Spur; and the Eastgate Causeway bridge. Add a city-limit line and SMC 44-B warning: no unlicensed mech beyond this point.",
    "sablewake-roads": "Clean diagram of Sablewake's roads and Metrolink. Show the island ring road, five north-south roads, four east-west roads, Eastgate Causeway, Tideway Bridge and the Metrolink Rail Span to the mainland. Show the Cyan Loop with six stations (Stack Central, Neon Row, Glasswater, Undertow, Foundry Flats, Meridian Exchange) and the Causeway Spur (Neon Row to Causeway Gate). Label bridges, roads, stations and districts. Dark blueprint style.",
    "chrome-jackals": "Create the Chrome Jackals, one of two rival gangs in Sablewake. Leader: Vex Alder. HQ: The Kennel, 88 Neon Row. Colors: yellow, chrome and black. Symbol: jackal skull with circuit-board teeth. About 40 members, 12 hard-core enforcers, 6 rigged bikes, 2 ex-racing mechs kept at Rustline. Rackets: chrome theft and resale, protection at clubs, illegal street races, club money laundering. Goal: own the sunken neural-core haul and humiliate the Tideborn in public. Fast, loud and online.",
    "tideborn": "Create the Tideborn, one of two rival gangs in Sablewake. Leader: Nyx Marlow. HQ: The Anchor, 4 Dockside Walk, Foundry Flats. Colors: teal, coral and deep navy. Symbol: wave curling around an anchor. About 35 members, 9 divers, 4 cargo skiffs, 1 stolen police launch, 10 ex-navy enforcers. Rackets: dock smuggling, cargo theft, synthetic-drug trade, bribing dock and gate officials. Goal: keep the neural cores, sell one to VertiCorp and buy the docks. Quiet, patient and everywhere the water is.",
    "the-tally": "Create The Tally, the player crew in Sablewake. Base: Warehouse 13, 13 Quay Street, Foundry Flats, owned free and clear. Three loading bays, a mech-height freight door used only for cargo frames, a hidden armory, a radio room, and a neutral-table rule both gangs have broken once. Assets: Warehouse 13, a share in a dockside cargo crane, a borrowed flatbed truck, an encrypted ledger of favors owed, a safe room under the loading dock. Both gangs think the crew knows where the fourth neural-core crate went. The crew has the manifest, not the crate.",
    "sablewake-calendar": "Create a 2089 calendar of events for Sablewake. Include 22 dated events: First Spark Street Party (Jan 9, Neon Row), Foundry Auction (Jan 24, The Anchor), Neon Hearts (Feb 14, Static Bloom), Rustline Mech Expo (Mar 3, Rustline Mecha Bay), Equinox Market (Mar 21, Undertow), Quay Run (Apr 12, Foundry Docks), Chrome Bloom (May 1, Neon Row), Tideglass Gala (May 22, Tideglass Hotel), Summer Surge (Jun 18, Glasswater Marina), Blackout Party (Jul 9, The Drain), Harbor Regatta (Jul 28, Glasswater Marina), Foundry Fire Sale (Aug 13, Quay Hardware), Neon Night Market (Aug 30, Undertow), Stack Towers Open (Sep 9, Stack One), Equinox Riot (Sep 22, Neon Row), Tidefall Festival (Sep 30, Meridian Square; both gangs plan to move; flashpoint), Dockworkers' Strike (Oct 11, Foundry Docks), Halloween in Undertow (Oct 31), Static Bloom Anniversary (Nov 14), Winter Lights (Dec 1, Meridian Square), Last Train to Rustline (Dec 20, Rustline Mecha Bay), New Year's Static (Dec 31, Neon Row). Also add weekly events: Sunday Market in Meridian Square, Friday Undertow Night Market, Wednesday Fight Night at The Anchor, Saturday Static Bloom all-nighters.",
    "gang-flashpoints": "Create escalating street encounters for Sablewake's gang war, The Sablewake Split. Tier 1 Shakedowns (Tideborn tax Undertow stalls; Jackals stop bikes outside clubs), Tier 2 Arson (QuayMart Liquor burns on a Thursday night; each gang blames the other), Tier 3 Raids (Tideborn cut power at The Kennel; Jackals hit a dock skiff with a drone), Tier 4 Tidefall (both gangs move on Meridian Square during the festival, using the crowd as cover and the missing neural-core crate as the prize). Include stat-light cyberpunk mooks, bikes, skiffs, drones and a dormant defense frame called Bogey-9 in Rustline Yard.",
    "warehouse-13-quest": "Create the central quest line 'The Fourth Crate' for Sablewake. A cargo sub carrying six crates of military-grade neural cores sank off the Foundry Docks nine days ago. One crate is missing. Both gangs claim the haul. A crate stencil points to Warehouse 13, the player crew's base. The crew has the manifest, not the crate. The missing crate is inside a sealed Tideborn skiff at the bottom of the Foundry slip. Old Brass knows the location. The cores can wake Bogey-9, a pre-collapse defense frame in Rustline Yard. Include scenes for Neon Row, The Anchor, the docks, Rustline Mecha Bay and the Tidefall Festival.",
    "npcs-major": "Create major NPCs for Sablewake, year 2089. Include Captain Mara Voss (PD Precinct 9 commander, secretly taking a cut of Jackal chrome sales), Councilor Juno Vale (Clean Streets mecha-license campaign, family holds VertiCorp stock), Vex Alder (Chrome Jackals leader, ex-mech racer with a knee replacement), Nyx Marlow (Tideborn leader, more machine than lung below the neck), Dr. Imani Sato (Sablewake General Hospital trauma surgeon), and the crew's fixer contacts. Keep them system-agnostic with motives, secrets and hooks.",
    "npcs-street": "Create street-level NPCs for Sablewake: noodle vendor Mama Osei (Noodle Circuit, neutral ground), mecha mechanic Tink Okafor (Rustline Mecha Bay, knows Bogey-9), dock fixer Old Brass (Foundry Docks), ripperdoc, club bouncer, arcade owner, precinct desk sergeant, pawn shop keeper, chemist, metrolink driver, and street kids who see everything. Give each a district, site, rumor and simple hook. Use the names and sites in the Sablewake city plan.",
    "shops-neon-row": "Create a shop and nightlife guide for Neon Row, Sablewake: The Glitch nightclub, Static Bloom club, Kuro Karaoke, Holovio Arcade, Noodle Circuit ramen stall, Synth Sushi, Pawn Kernel, Chrome & Thread, Voltage Tattoo, Green Hour Dispensary, and Sulfur Garage. Include goods, prices in credits, services, who runs each place, and one rumor or complication per venue. Cyberpunk tone, system-agnostic.",
    "shops-retail-nine": "Create shop inventories and site details for Sablewake's nine retail sites. Fuel: Ember 24 Fuel (Meridian Core), Redline Gas & Charge (Rustline Yard, sells mech-grade cells), Last Stop Fuel (Glasswater). Liquor: QuayMart Liquor (Foundry Flats), Salt & Sin Liquor (Glasswater), Blackwater Bottle Shop (Undertow). Dispensaries: Green Hour Dispensary (Neon Row), Cloud Nine Dispensary (The Stack), Ninth Leaf Dispensary (Glasswater). For each: owner, stock, prices, security, legal quirks, and a story hook. Note that QuayMart Liquor is burned in the gang war escalation.",
    "shops-foundry-glasswater": "Create shop guides for Foundry Flats and Glasswater in Sablewake. Foundry: Quay Hardware, Foundry Depot, Sulfur Garage, Volt Yard Substation services, Sablewake Waterworks. Glasswater: Glasswater Fine Goods, Tideglass Hotel & Casino, Harborview Hotel, Glasswater Marina, VertiCorp Tower lobby. Include goods, services, prices in credits, clientele and hooks. High-end corporate goods in Glasswater, practical machinery and cargo gear in Foundry Flats.",
    "shops-services": "Create a city services and necessities guide for Sablewake: Sablewake General Hospital (24-hour trauma, rooftop helipad, cyberware repair theater), Sablewake PD Precinct 9, Fire Station 1, City Hall permit office, Central Library, Municipal Records Annex, Sablewake Waterworks, Volt Yard Substation, Sablewake Metro Authority (Metrolink), Meridian Square, and the Sablewake Ledger news desk. Include hours, fees, what the service does, who runs it, and what the player crew can get there.",
    "sablewake-story": "Create the story bible and a d8 rumor table for Sablewake, 2089. The Sablewake Split: a cargo sub with neural cores sank off Foundry Docks; one crate is missing; both gangs claim the haul; a stencil points to Warehouse 13. Include 8 rumors, e.g. Old Brass says the sunken skiff is under the second dock crane, not the third. Add history, tone, themes and three story arcs for the player crew The Tally.",
    "first-night-session": "Create an opening session for Sablewake, 'Last Train to Rustline'. Start with the crew at Warehouse 13. A contact asks them to meet at the Rustline Mecha Bay outside the classified zone, or to collect a mech parked on pad P4 and ride the Causeway Spur to Neon Row. Include an encounter with Chrome Jackal bikers on the Eastgate Causeway, a checkpoint license inspection under SMC 44-B, a meeting at Noodle Circuit, and a clue that leads to the sunken skiff. End with the Tidefall Festival invitation.",
    "neural-core-loot": "Create loot and rewards for the Sablewake neural-core arc: a neural-core crate (six military-grade cores, dangerous to wake), Chrome Jackal loot (shock batons, reflex boosters, rigged bike parts, club cash), Tideborn loot (harpoon guns, diving gear, bio-lung implants, smuggled cargo), VertiCorp security gear, and a Rustline mecha bay salvage table. Use credits and system-agnostic item descriptions.",
    "nightlife-rumors": "Create a d12 nightlife rumors table for Sablewake. Rumors should be heard at The Glitch, Static Bloom, Kuro Karaoke, Holovio Arcade, The Drain, Undertow Night Market and The Anchor. Include gang movements, who is skimming PD evidence, VertiCorp's Clean Streets campaign, Old Brass and the sunken skiff, and the dormant frame Bogey-9 at Rustline Yard. Half the rumors are true, half are partly true.",
}

docs = []
a = docs.append
a(f"# {city['fullName']} — City Plan")
a("")
a(f"> {city['tagline']}")
a("")
a(city["logline"])
a("")
a("## 1. At a glance")
a("")
a("| Item | Count / detail |")
a("|---|---|")
a(f"| Year | {city['year']} |")
a(f"| Districts | {len(city['districts'])} |")
a(f"| Named sites | {len(sites)} (includes Foundry Docks) |")
a(f"| Fuel, liquor and dispensary sites | {sum(1 for s in sites if s.get('retailType'))} |")
a(f"| Rival gangs | {len(city['factions']['gangs'])} |")
a("| Player crew | 1 — The Tally, HQ Warehouse 13 |")
a(f"| Bridges | {len(city['bridges'])} (2 road, 1 rail) |")
a(f"| Metrolink lines / stations | {len(city['metro']['lines'])} / {len(city['metro']['stations'])} |")
a(f"| NPCs | {len(lore['npcs'])} |")
a(f"| Threats and baddies | {len(lore['threats'])} |")
a(f"| Dated events | {len(lore['events'])} in 2089, plus {len(lore['weekly'])} weekly events |")
a(f"| 3D model | {glb_stats.get('triangles', 0):,} triangles, {glb_stats.get('nodes', 0)} nodes, {glb_stats.get('materials', 0)} materials, {glb_stats.get('size_mb', 0):.1f} MB |")
a("")
a("## 2. Theme and tone")
a("")
a(f"- **Mood:** {city['theme']['mood']}")
a(f"- **Rules:** {city['theme']['rules']}")
a(f"- **Palette:** {', '.join(city['theme']['palette'])}")
a("")
a("## 3. Districts")
a("")
for d in city["districts"]:
    a(f"### {d['name']} — {d['role']}")
    a("")
    a(f"- **Map bounds (x, z):** `{d['bounds']}`")
    a(f"- **Vibe:** {d['vibe']}")
    a(f"- **Description:** {d['description']}")
    a(f"- **Landmarks:** {', '.join(d['landmarks'])}")
    a("")
a("## 4. Factions and the gang war")
a("")
for g in city["factions"]["gangs"]:
    a(f"### {g['name']}")
    a("")
    a(f"- **Leader:** {g['leader']}")
    a(f"- **HQ:** {g['hq']}")
    a(f"- **Colors:** {', '.join(g['colors'])}")
    a(f"- **Symbol:** {g['symbol']}")
    a(f"- **Turf:** {', '.join(g['turf'])}")
    a(f"- **Rackets:** {', '.join(g['rackets'])}")
    a(f"- **Strength:** {g['strength']}")
    a(f"- **Goal:** {g['goal']}")
    a(f"- **Description:** {g['description']}")
    a("")
pl = city["factions"]["players"]
a(f"### {pl['name']} — the player group")
a("")
a(f"- **Base:** {pl['base']}")
a(f"- **Colors:** {', '.join(pl['colors'])}")
a(f"- **Description:** {pl['description']}")
a(f"- **Assets:** {', '.join(pl['assets'])}")
a(f"- **Leverage:** {pl['leverage']}")
a("")
c = city["conflict"]
a(f"### {c['title']}")
a("")
a(f"- **Spark:** {c['spark']}")
a("- **Escalation track:**")
for e in c["escalation"]:
    a(f"  - {e}")
a("- **Secrets:**")
for s in c["secrets"]:
    a(f"  - {s}")
a("")
a("## 5. Mecha law and Rustline Yard (SMC 44-B)")
a("")
mr = city["mechaRules"]
a(f"- **Law:** {mr['law']}")
a(f"- **License:** {mr['license']}")
a(f"- **Enforcement:** {mr['enforcement']}")
a(f"- **Mecha bay:** {mr['mechaBay']}")
a(f"- **Civilian workaround:** {mr['workaround']}")
a("")
a("Mecha-related sites:")
a("")
a("| Site | Kind | Coordinates (x, z) | What it is |")
a("|---|---|---|---|")
for sid in ("mecha-bay", "mech-parking", "redline-gas"):
    s = site_by_id[sid]
    a(f"| {s['name']} | {KIND_LABEL.get(s['kind'], s['kind'])} | {s['x']}, {s['z']} | {s['desc']} |")
a("")
a("## 6. Bridges, roads and Metrolink")
a("")
a("### Bridges")
a("")
a("| Bridge | Type | Lanes | From | To | Note |")
a("|---|---|---|---|---|---|")
for b in city["bridges"]:
    a(f"| {b['name']} | {b['type']} | {b['lanes']} | {b['from']} | {b['to']} | {b['note']} |")
a("")
a("### Roads")
a("")
a("- Asphalt roads carry painted lane lines, center lines, crosswalks and curbs.")
a("- An island ring road follows the shore (ellipse about 432 × 300 m).")
a("- Five north-south roads at x = -320, -140, 0, 160, 320.")
a("- Four east-west roads at z = -230, -110, 20, 140.")
a("- Three bridge links: Eastgate Causeway (z = -110, east), Tideway Bridge (z = 140, west) and the Metrolink Rail Span (z = -20, rail only, west).")
a("- Sidewalks, streetlights, small trees and parked or moving-lane props dress the corridors.")
a("")
a("### Metrolink")
a("")
a(f"Operator: **{city['metro']['operator']}**")
a("")
a("| Line | Stations in order | Service | Travel time |")
a("|---|---|---|---|")
for line in city["metro"]["lines"]:
    names = [next(s["name"] for s in city["metro"]["stations"] if s["id"] == sid) for sid in line["stations"]]
    seq = " → ".join(names) + (" → repeat" if line["loop"] else "")
    a(f"| {line['name']} | {seq} | {'Loop' if line['loop'] else 'Shuttle'} | {line['travelMinutes']} min |")
a("")
a("### Stations")
a("")
a("| Station | Line | District | Coordinates (x, z) | Note |")
a("|---|---|---|---|---|")
for st in city["metro"]["stations"]:
    line = next(l["name"] for l in city["metro"]["lines"] if l["id"] == st["line"])
    a(f"| {st['name']} | {line} | {st['district']} | {st['x']}, {st['z']} | {st['note']} |")
a("")
a("### Frequency and fares")
a("")
for k, v in city["metro"]["frequency"].items():
    a(f"- **{k}:** {v}")
a("- In the 3D viewer, two trains run on the Cyan Loop and one shuttle runs back and forth on the Causeway Spur.")
a("")
a("## 7. The nine: fuel, liquor and dispensaries")
a("")
a("| # | Name | Type | District | Coordinates (x, z) | Description |")
a("|---|---|---|---|---|---|")
for i, s in enumerate([x for x in sites if x.get("retailType")], 1):
    a(f"| {i} | {s['name']} | {s['retailType']} | {district_by_id[s['district']]['name']} | {s['x']}, {s['z']} | {s['desc']} |")
a("")
a("## 8. Site directory")
a("")
for d in city["districts"]:
    ds = [s for s in sites if s["district"] == d["id"]]
    if not ds:
        continue
    a(f"### {d['name']} ({len(ds)} sites)")
    a("")
    a("| Site | Kind | Coordinates (x, z) | Description |")
    a("|---|---|---|---|")
    for s in ds:
        kind = KIND_LABEL.get(s["kind"], s["kind"])
        if s.get("retailType"):
            kind += f" · {s['retailType']}"
        a(f"| {s['name']} | {kind} | {s['x']}, {s['z']} | {s['desc']} |")
    a("")
a("## 9. Shops and nightlife")
a("")
labels = {
    "nightlife": "Nightlife", "shops": "Shops", "retailNine": "Retail nine",
    "gangs": "Gang and crew HQs", "services": "Services and necessities",
}
for key, ids in lore["directory"].items():
    names = [site_by_id[i]["name"] for i in ids if i in site_by_id]
    a(f"- **{labels.get(key, key.replace('_', ' ').title())} ({len(names)}):** {', '.join(names) if names else '—'}")
a("")
a("## 10. City services and necessities")
a("")
a("| Necessity | Where | Note |")
a("|---|---|---|")
for n in lore["necessities"]:
    a(f"| {n['name']} | {n['where']} | {n['note']} |")
a("")
a("## 11. NPCs")
a("")
a("| NPC | Role | Faction | District / site | Description | Hook |")
a("|---|---|---|---|---|---|")
for n in lore["npcs"]:
    dist = district_by_id.get(n["district"], {}).get("name", n["district"])
    site = site_by_id.get(n.get("site"), {}).get("name", n.get("site", "—"))
    a(f"| {n['name']} | {n['role']} | {n['faction']} | {dist} / {site} | {n['desc']} | {n['hook']} |")
a("")
a("## 12. Cyberpunk baddies and threats")
a("")
a("| Threat | Level | Where | Description | Type |")
a("|---|---|---|---|---|")
for t in lore["threats"]:
    typ = "Baddie" if t.get("baddie") else "Hazard"
    a(f"| {t['name']} | {t['level']} | {t['where']} | {t['desc']} | {typ} |")
a("")
a("## 13. Calendar of events — 2089")
a("")
a("| Date | Event | Venue | District | Description | Tags |")
a("|---|---|---|---|---|---|")
for e in sorted(lore["events"], key=lambda x: x["date"]):
    a(f"| {e['date']} | {e['name']} | {e['venue']} | {district_by_id[e['district']]['name']} | {e['desc']} | {', '.join(e['tags'])} |")
a("")
a("### Weekly events")
a("")
a("| Day | Event | Venue | Time |")
a("|---|---|---|---|")
for w in lore["weekly"]:
    a(f"| {w['day']} | {w['name']} | {w['venue']} | {w['time']} |")
a("")
a("## 14. Rumors")
a("")
for i, r in enumerate(lore["rumors"], 1):
    a(f"{i}. {r}")
a("")
a("## 15. Worldsmith generator plan (23 items)")
a("")
a("Folder: **Sablewake** (new folder on worldsmith.io). Subfolders group the output by type. See [WORLDSMITH_SYNC.md](WORLDSMITH_SYNC.md) for live status and [worldsmith/plan.json](../worldsmith/plan.json) for the machine-readable queue with prompts.")
a("")
a("| # | Subfolder | Generator | Title | Use |")
a("|---|---|---|---|---|")
for i, item in enumerate(city["generatorPlan"], 1):
    a(f"| {i} | {WS_SUBFOLDER[item['type']]} | {GENERATOR_LABEL[item['type']]} | {item['title']} | {item['use']} |")
a("")
a("## 16. The 3D model and viewer")
a("")
a("- **GLB file:** `output/Sablewake.glb` (also copied to `public/models/Sablewake.glb` for the viewer).")
if glb_stats:
    a(f"- **Model stats:** {glb_stats['nodes']} nodes, {glb_stats['meshes']} meshes, {glb_stats['materials']} materials, {glb_stats['textures']} textures, {glb_stats['triangles']:,} triangles, {glb_stats['vertices']:,} vertices, {glb_stats['size_mb']:.1f} MB.")
a("- **What is modeled:** the island terrain and sea, mainland edges and three bridges, ring road and grid roads with lane markings and crosswalks, 7 districts with 50 named sites plus 46 filler blocks, 9 retail sites, both gang HQs, Warehouse 13, Rustline Mecha Bay with parked mechs, mech parking pads, checkpoint, Redline Gas, the Metrolink track, 7 stations, 3 animated trains, streetlights, trees, vehicles, boats and rooftop details.")
a("- **Textures:** procedural facade, sign and ground textures generated in Python with Pillow. No external image assets are needed.")
a("- **Materials:** glTF PBR with `KHR_materials_unlit` and `KHR_materials_emissive_strength` for neon signs, screens and light strips.")
a("")
a("### Viewer")
a("")
a("```bash")
a("npm install")
a("npm run dev        # http://localhost:3000")
a("npm run build      # production files in dist/")
a("```")
a("")
a("- **Camera presets:** Island, Square, Neon Row, Mecha Bay, Warehouse 13, Marina.")
a("- **Panel tabs:** Explore (search and district list), Places (filters for nightlife, shops, fuel, liquor, dispensary, services, gangs and mecha), Events (22 dated events), Metro (lines, stations, live train toggle), Mecha (SMC 44-B rules and Rustline parking sequence).")
a("- **Interaction:** drag to orbit, scroll to zoom, right-drag to pan, click a building to open its card and fly to it. `Esc` closes the card. `/` focuses search.")
a("- **Live Metrolink:** the viewer animates the trains along the loop and spur paths from `public/scene.json`.")
a("- **Smart framing:** the viewer tests the line of sight for each site and picks a clear camera angle so other buildings do not block the site.")
a("")
a("### Rebuild pipeline")
a("")
a("```bash")
a(".venv/bin/python scripts/build_city.py   # rebuild GLB, scene.json and data copies")
a(".venv/bin/python scripts/make_docs.py    # rebuild docs and worldsmith plan")
a(".venv/bin/python scripts/make_maps.py    # rebuild map PNGs")
a("```")
a("")
a("Builder scripts: `glb_core.py` (GLB writer and mesh builder), `textures.py` (procedural textures), `city_context.py`, `build_env.py` (terrain, water, roads, bridges, metro, trains, lights, trees, cars), `sites_common.py`, `sites_retail.py`, `sites_civic.py`, `sites_foundry.py`, `build_sites.py` (dispatch and filler blocks) and `build_city.py` (assembly).")
a("")
a("## 17. Files")
a("")
a("- `data/city.json` — districts, factions, conflict, mecha law, bridges, metro, generator plan.")
a("- `data/sites.json` — 49 site records with coordinates, sizes, facing and descriptions.")
a("- `data/lore.json` — NPCs, threats, events, weekly events, necessities, directory, rumors.")
a("- `public/scene.json` — runtime paths, trains, stations, levels and site list for the viewer.")
a("- `docs/CITY_PLAN.md`, `docs/WORLDSMITH_SYNC.md`, `docs/maps/*.png`.")
a("- `worldsmith/plan.json` — 23-item Worldsmith queue with prompts and folder paths.")
a("- `output/Sablewake.glb`, `output/view-*.png` — model and rendered viewer screenshots.")
a("- `index.html`, `src/main.js`, `src/style.css`, `package.json` — Vite + Three.js viewer.")

OUT_DOCS.mkdir(parents=True, exist_ok=True)
(OUT_DOCS / "CITY_PLAN.md").write_text("\n".join(docs) + "\n")

# ---- Worldsmith queue
OUT_WS.mkdir(parents=True, exist_ok=True)
plan_items = []
for i, item in enumerate(city["generatorPlan"], 1):
    plan_items.append({
        "order": i,
        "key": item["key"],
        "generator": item["type"],
        "generatorLabel": GENERATOR_LABEL[item["type"]],
        "folder": f"Sablewake/{WS_SUBFOLDER[item['type']]}",
        "title": item["title"],
        "use": item["use"],
        "prompt": WS_PROMPTS.get(item["key"], f"{item['title']}: {item['use']} for Sablewake, a cyberpunk island city, year 2089."),
        "status": "pending",
        "worldsmithItemId": None,
        "savedFile": None,
    })
plan = {
    "city": city["name"],
    "folder": "Sablewake",
    "status": "prepared_not_synced",
    "note": "Prepared queue. Nothing has been created on worldsmith.io yet. Run after the user signs in.",
    "subfolders": sorted(set(WS_SUBFOLDER.values())),
    "items": plan_items,
}
(OUT_WS / "plan.json").write_text(json.dumps(plan, indent=2, ensure_ascii=False) + "\n")

ws = []
w = ws.append
w("# Worldsmith Sync — Sablewake")
w("")
w("**Status: waiting for login. Nothing has been created on worldsmith.io yet.**")
w("")
w("The user asked to use their own login. At the last check, the Worldsmith session in the browser returned `401 Unauthorized` from `/auth/me`, so the new folder, generators and maps cannot be created until the user signs in.")
w("")
w("## What is ready")
w("")
w("- `worldsmith/plan.json` — 23 generator items with folder path, title, use and a full prompt for each.")
w("- `docs/CITY_PLAN.md` — the complete city plan, including the generator table.")
w("- `docs/maps/` — local map images: city map, roads and Metrolink diagram, and street-level maps for key districts.")
w("- `worldsmith/prompts/` — one `.txt` file per generator item, ready to paste or send to the API.")
w("")
w("## Folder layout to create")
w("")
w("New folder: **Sablewake**")
w("")
w("| Subfolder | Generators | Items |")
w("|---|---|---|")
for sub in sorted(set(WS_SUBFOLDER.values())):
    types = sorted({GENERATOR_LABEL[it["type"]] for it in city["generatorPlan"] if WS_SUBFOLDER[it["type"]] == sub})
    n = sum(1 for it in city["generatorPlan"] if WS_SUBFOLDER[it["type"]] == sub)
    w(f"| {sub} | {', '.join(types)} | {n} |")
w("")
w("## Generator queue")
w("")
w("| # | Generator | Folder | Title | Status |")
w("|---|---|---|---|---|")
for item in plan_items:
    w(f"| {item['order']} | {item['generatorLabel']} | {item['folder']} | {item['title']} | pending login |")
w("")
w("## Maps to generate in Worldsmith")
w("")
w("1. Sablewake — City and Bridges Map (top-down, full island, bridges, districts, nine retail sites, mecha bay, Metrolink).")
w("2. Meridian Square — Street Level.")
w("3. Neon Row — Street Level.")
w("4. Foundry Docks — Street Level (Warehouse 13, The Anchor, docks).")
w("5. Rustline Mecha Bay — Street Level (bay, parking pads, checkpoint, Redline Gas, Causeway Gate).")
w("6. Sablewake — Road and Metrolink Diagram.")
w("")
w("## Steps once the user signs in")
w("")
w("1. Confirm the signed-in account with `GET https://api.worldsmith.io/auth/me` from the browser tab.")
w("2. Create folder `Sablewake` and the subfolders listed above.")
w("3. Run each of the 23 generators with the prompt from `worldsmith/plan.json` (maps use `/generator/content/maps` options and the map prompts).")
w("4. Run combined follow-up generators where useful (for example shops tied to a street map, encounters tied to a district, NPCs tied to shops).")
w("5. Save every item id, title, text and image into `worldsmith/items/<key>/` and update `worldsmith/plan.json` status to `done`.")
w("6. Copy the generated maps into `docs/maps/worldsmith/`.")
w("")
w("## Local files ready to upload")
w("")
w("- `docs/maps/sablewake-city-map.png`")
w("- `docs/maps/sablewake-roads-metro.png`")
w("- `docs/maps/meridian-square-street.png`")
w("- `docs/maps/neon-row-street.png`")
w("- `docs/maps/foundry-docks-street.png`")
w("- `docs/maps/rustline-mecha-bay.png`")
w("- `docs/maps/the-stack-street.png`")
w("- `docs/maps/glasswater-street.png`")
w("- `docs/maps/undertow-street.png`")
(OUT_DOCS / "WORLDSMITH_SYNC.md").write_text("\n".join(ws) + "\n")

prompt_dir = OUT_WS / "prompts"
prompt_dir.mkdir(exist_ok=True)
for item in plan_items:
    (prompt_dir / f"{item['order']:02d}-{item['key']}.txt").write_text(
        f"Folder: {item['folder']}\nGenerator: {item['generatorLabel']}\nTitle: {item['title']}\nUse: {item['use']}\n\nPrompt:\n{item['prompt']}\n"
    )

print(f"Wrote docs/CITY_PLAN.md ({len('\n'.join(docs).splitlines())} lines), docs/WORLDSMITH_SYNC.md, worldsmith/plan.json ({len(plan_items)} items)")
