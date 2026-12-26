"""GM follow-up pack for Cyberpunk City.

Writes five markdown files into the project root:
  - district_cyberpunk_city.md   : tile grid, zones, shops, rooftop patios, exfils
  - vault_cyberpunk_city.md      : arena vault, 3 locks, loot
  - night_cyberpunk_city.md      : 10-beat night clock
  - stats_cyberpunk_city.md      : stat blocks for NPCs and mooks
  - opening_scene_cyberpunk_city.md : drop-in scene at 19:00
"""

from __future__ import annotations

from pathlib import Path

OUT = Path(".")


def district_md() -> str:
    return "# Cyberpunk City — district key\n\nMap: `map_cyberpunk_city.svg`. Town map: `map_cyberpunk_town.svg`.\n\n## Zones\n\n- Undercity: tunnels, smuggler routes, waste channels.\n- Server Row: data storage, server cooling, vaults.\n- Market: cyberware clinic, tech repair, weapon modding.\n- Corporate: boardrooms, exec offices.\n- Industry: scrapyard, geothermal plant.\n- Foundry: molten metal, toxic waste.\n- Green: hydroponic bays, filtration.\n- Lab: bio-lab, drone nest.\n- Skyline: hab-pods, sky bridges.\n- Vault: sealed labs, data vaults.\n- Shrine: AI-pantheon altar.\n- Checkpoint: security, laser grids.\n\n## Shops\n\n- Cyberware Clinic (tile 20)\n- Tech Repair (tile 20)\n- Weapon Modding (tile 20)\n- Drone Parts (tile 18)\n- Skycarbare Service (tile 28)\n\n## Rooftop skycar patios\n\nTiles 18, 23, 28, 32 host oval rooftop patios where skycars park and rest.\n\n## Exfils\n\n- E1: Skycar lot (tile 28) — open from 19:00.\n- E2: Harbor dock (perimeter) — open from 19:00.\n- E3: Maglev skybridge (cross) — open from 19:00.\n- E4: Undercity exit (tile 21) — open from 19:00.\n- E5: Arena roof (center) — open from 19:00.\n"


def vault_md() -> str:
    return ("# Cyberpunk City — arena vault\n\n"
            "The vault sits under the Neon Colosseum (tile center). It holds the Neon Crown "
            "and three locks.\n\n"
            "## Lock 1 — The Vault Key\n\nHeld by Exec Syn in the corp tower (tile 23). Steal or trade for it.\n\n"
            "## Lock 2 — The Gate Code\n\nSplit across three mesh nodes (tiles 18, 29, 32). Each node sets an alarm.\n\n"
            "## Lock 3 — The Blackout\n\nShut down the city OS for one hour. The OS core is in the server room (tile 29).\n\n"
            "## Loot\n\n- Neon Crown (8,000 creds)\n- Hollow Runner skycar (+1)\n- Corp Mantle (AC 16)\n- 4 med-gel, 200 rounds\n")


def night_md() -> str:
    return ("# Cyberpunk City — night clock\n\n"
            "The city runs from 19:00 drop-in to 03:00 shutdown. Each beat moves the city.\n\n"
            "| Time | Beat | Where | What happens |\n"
            "| --- | --- | --- | --- |\n"
            "| 19:00 | Drop-in | Skycar lot | The crew lands and the mesh wakes up. |\n"
            "| 19:30 | First run | Market | Shops open; fixer Vel is at the bar. |\n"
            "| 20:00 | Arena doors | Neon Colosseum | The evening show starts. |\n"
            "| 20:30 | Corp patrol | Corporate | Exec Syn leaves the tower. |\n"
            "| 21:00 | Mesh spike | Server Row | A node glitches; alarms may fire. |\n"
            "| 21:30 | Skycar duel | Rooftop patio R2 | A duel draws a crowd. |\n"
            "| 22:00 | Shrine rite | Shrine | The AI pantheon holds a rite. |\n"
            "| 22:30 | Vault window | Arena basement | The vault node goes quiet. |\n"
            "| 23:00 | Shutdown prep | City OS core | The OS starts its nightly scan. |\n"
            "| 02:00 | Last call | Any exfil | Extract before the OS reboots. |\n")


def stats_md() -> str:
    return ("# Cyberpunk City — stat blocks\n\n"
            "## Fixer Vel (NPC, tile 23)\n\nAC 14, HP 45. Skills: stealth, persuasion. Gear: pistol, comm link.\n\n"
            "## Corp Exec Syn (NPC, tile 18)\n\nAC 12, HP 30. Skills: deception, insight. Gear: datapad, bodyguard.\n\n"
            "## AI-pantheon priest (NPC, tile 30)\n\nAC 11, HP 25. Skills: religion, arcana. Gear: data altar key.\n\n"
            "## Arena champion Kane (NPC, tile 24)\n\nAC 16, HP 60. Skills: athletics, intimidation. Gear: chrome arms, arena blade.\n\n"
            "## Corp guard (mook)\n\nAC 13, HP 20. Skills: perception. Gear: rifle, armor.\n\n"
            "## Netrunner (mook)\n\nAC 12, HP 15. Skills: hacking. Gear: cyberdeck.\n")


def opening_md() -> str:
    return ("# Cyberpunk City — opening scene\n\n"
            "Drop-in at 19:00. The crew lands on the skycar lot (tile 28) as the neon "
            "city wakes up. Fixer Vel meets them at the bar in tile 23 and hands over "
            "the first job: get the district map from the mesh kiosk. The mesh is live, "
            "the corps are watching, and the arena opens at 20:00.\n")


def main() -> None:
    OUT.mkdir(exist_ok=True)
    (OUT / "district_cyberpunk_city.md").write_text(district_md(), encoding="utf-8")
    (OUT / "vault_cyberpunk_city.md").write_text(vault_md(), encoding="utf-8")
    (OUT / "night_cyberpunk_city.md").write_text(night_md(), encoding="utf-8")
    (OUT / "stats_cyberpunk_city.md").write_text(stats_md(), encoding="utf-8")
    (OUT / "opening_scene_cyberpunk_city.md").write_text(opening_md(), encoding="utf-8")
    print("Wrote 5 GM files")


if __name__ == "__main__":
    main()
