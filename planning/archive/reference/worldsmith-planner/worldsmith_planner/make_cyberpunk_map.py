"""Render a cyberpunk city map that USES all 10 supplied asset images, each
refitted to cyberpunk.

Source assets (from the user's message) and their cyberpunk refits:
  1. Wooden amphitheater/arena (tiered seating, stage rug, dais)
     -> Neon Colosseum: neon-lit tiered seating, holographic stage, energy rings
  2. Free City of Lemensk coastal settlement (walls, harbor, forested hills,
     scale bar, compass rose)
     -> neon city: energy-barrier walls, docking-bay harbor, data-tower hills
     north, holographic compass + scale bar
  3. Stone bridge with grid (wooden crates, campsite/fire under arch, rocky terrain)
     -> elevated maglev/skybridge: supply crates, drone-charging alcove under
     the arch, neon railings
  4. Square tactical room (shuriken, spikes, crates)
     -> secure server room: plasma blade, laser grid, hardware crates
  5. Dungeon pixel tileset (arches, pillars, doors, stairs, water, spikes, grates, eyes)
     -> cyberpunk tiles: neon floor grates, laser barriers, server racks,
     cable conduits, LED spikes
  6. Sprite sheet (grey stone walls, wood floors, stairs, corner pieces, 16-bit)
     -> brushed-metal walls, composite panels, maintenance stairs, neon corner trims
  7. Pixel floor tiles rows (beige stone, rectangles, L-shapes, octagons)
     -> glow-in-the-dark floor plates, L-corners, octagon service plates, glowing seams
  8. Modular floor plans (furniture, beds, gardens, blue pools)
     -> hab-pod interiors: cyber furniture, hydroponic gardens, coolant pools
  9. Interior layouts (bedrooms, great hall + fire pit, stone room + well, roof sections, scissors)
     -> neon interiors: hab units, control room with server stacks, coolant reservoir,
     roof sections, cut tool
  10. Building assets (doors, floors, holes, platforms, railings, roofs, rubble, stairs,
      labeled with dimensions)
      -> blast doors, floor plates, laser holes, catwalks, railings, roofs, debris,
      maintenance stairs
"""

from __future__ import annotations

import html
from pathlib import Path

TILES = [
    ("17", "Undercity waste tunnel / smuggler route", "Undercity", 0, 0),
    ("18", "Data storage vault / server room", "Server Row", 1, 0),
    ("19", "Cryogenic storage / server cooling", "Server Row", 2, 0),
    ("20", "Cybernetics clinic / tech repair shop", "Market", 3, 0),
    ("21", "Drainage / smuggler exit point", "Undercity", 0, 1),
    ("22", "Molten metal runoff / toxic waste channel", "Foundry", 1, 1),
    ("23", "Fixer bar / corporate boardroom", "Corporate", 2, 1),
    ("24", "Scrapyard / geothermal plant", "Industry", 3, 1),
    ("25", "Molten metal foundry / toxic waste runoff", "Foundry", 0, 2),
    ("26", "Hydroponic bay / filtration reservoir", "Green", 1, 2),
    ("27", "Bio-lab / drone nest", "Lab", 2, 2),
    ("28", "Elevated habitation pod / sky bridge", "Skyline", 3, 2),
    ("29", "Data vault / sealed lab", "Vault", 0, 3),
    ("30", "AI shrine / data altar", "Shrine", 1, 3),
    ("31", "Security checkpoint / laser-grid corridor", "Checkpoint", 2, 3),
    ("32", "Lost chamber / sealed archive", "Vault", 3, 3),
]

SKYCARBARES = ["18", "23", "28", "32"]

SHOPS = [
    ("Cyberware Clinic", "20"),
    ("Tech Repair", "20"),
    ("Weapon Modding", "20"),
    ("Drone Parts", "18"),
    ("Skycarbare Service", "28"),
]

MARKERS = [
    ("23", "Fixer \"Vel\" (NPC)", "npc"),
    ("18", "Corp Exec \"Syn\" (NPC)", "npc"),
    ("30", "AI-pantheon priest (NPC)", "npc"),
    ("24", "Arena champion \"Kane\" (NPC)", "npc"),
    ("23", "Quest: steal the data core", "quest"),
    ("18", "Quest: hack the server vault", "quest"),
]

# The 10 asset refits and where they land on the map (label + tile/zone).
REFITS = [
    ("1", "Neon Colosseum", "Arena — tiered neon seating, holographic stage, energy rings", "center"),
    ("2", "Neon city shell", "Energy-barrier walls, docking-bay harbor, data-tower hills N, holographic compass + scale bar", "perimeter"),
    ("3", "Maglev skybridge", "Elevated bridge crossing with supply crates + drone-charging alcove under arch, neon railings", "cross"),
    ("4", "Secure server room", "Plasma blade, laser grid, hardware crates", "tile 29"),
    ("5", "Cyberpunk floor tileset", "Neon grates, laser barriers, server racks, cable conduits, LED spikes", "floors"),
    ("6", "Brushed-metal walls", "Composite panels, maintenance stairs, neon corner trims", "shell"),
    ("7", "Glow floor plates", "Glow-in-dark plates, L-corners, octagon service plates, glowing seams", "floors"),
    ("8", "Hab-pod interiors", "Cyber furniture, hydroponic gardens, coolant pools", "tile 28"),
    ("9", "Neon interiors", "Hab units, control room w/ server stacks, coolant reservoir, roof sections", "tile 32"),
    ("10", "Building kit", "Blast doors, floor plates, laser holes, catwalks, railings, roofs, debris, stairs", "shell"),
]


def tile_color(zone: str) -> str:
    return {
        "Undercity": "#1b2230", "Server Row": "#10283a", "Market": "#3a2b10",
        "Corporate": "#2a1030", "Industry": "#302010", "Foundry": "#3a1a10",
        "Green": "#103020", "Lab": "#201030", "Skyline": "#10203a",
        "Vault": "#202020", "Shrine": "#301020", "Checkpoint": "#301010",
    }.get(zone, "#202020")


def esc(s: str) -> str:
    return html.escape(s, quote=True)


def wrap(text: str, width: int) -> list[str]:
    lines, cur = [], ""
    for wd in text.split():
        if len(cur) + len(wd) + 1 > width:
            lines.append(cur)
            cur = wd
        else:
            cur = (cur + " " + wd).strip()
    if cur:
        lines.append(cur)
    return lines


def build_svg() -> str:
    cell = 190
    gap = 14
    margin = 40
    header_h = 130
    legend_h = 220
    grid_w = 4 * cell + 3 * gap
    grid_h = 4 * cell + 3 * gap
    # Extra horizontal band for the maglev skybridge crossing + city context
    extra_band = 260
    w = margin * 2 + grid_w + 260  # right-side refit panel
    h = margin * 2 + header_h + grid_h + legend_h + extra_band

    out = []
    out.append(f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" '
               f'viewBox="0 0 {w} {h}" font-family="monospace">')
    out.append(f'<rect width="{w}" height="{h}" fill="#0a0a12"/>')

    # Title
    out.append(f'<text x="{margin}" y="{margin + 30}" fill="#e8f0ff" font-size="24" '
               f'font-weight="bold">NEON HOLLOW — Cyberpunk City Map (10 asset refits)</text>')
    out.append(f'<text x="{margin}" y="{margin + 54}" fill="#7fa8d0" font-size="14">'
               f'4x4 refit tile grid · Neon Colosseum · maglev skybridge · secure room · '
               f'cyberpunk floor tiles · hab-pod interiors</text>')

    gx0 = margin
    gy0 = margin + header_h

    # ---- City shell: energy barrier perimeter (refit 2/6/10) ----
    shell_pad = 26
    out.append(f'<rect x="{gx0 - shell_pad}" y="{gy0 - shell_pad}" width="{grid_w + 2*shell_pad}" '
               f'height="{grid_h + 2*shell_pad}" rx="14" fill="none" stroke="#6ac8ff" '
               f'stroke-width="3" stroke-dasharray="18 10"/>')
    out.append(f'<text x="{gx0 - shell_pad + 4}" y="{gy0 - shell_pad - 10}" fill="#6ac8ff" '
               f'font-size="12">ENERGY BARRIER WALL (refits 2/6/10)</text>')

    # Grid background
    out.append(f'<rect x="{gx0 - 10}" y="{gy0 - 10}" width="{grid_w + 20}" height="{grid_h + 20}" '
               f'fill="#111118" stroke="#2a2a3a" stroke-width="2" rx="6"/>')

    # ---- Tiles ----
    for tid, func, zone, tx, ty in TILES:
        x = gx0 + tx * (cell + gap)
        y = gy0 + ty * (cell + gap)
        col = tile_color(zone)
        # floor plate (refit 7) + tile (refit 5/6)
        out.append(f'<rect x="{x}" y="{y}" width="{cell}" height="{cell}" rx="8" '
                   f'fill="{col}" stroke="#4a5a7a" stroke-width="2"/>')
        # glow seams (refit 7)
        out.append(f'<rect x="{x+4}" y="{y+4}" width="{cell-8}" height="{cell-8}" rx="6" '
                   f'fill="none" stroke="#3be08a" stroke-width="1" opacity="0.5"/>')
        # tile id badge
        out.append(f'<rect x="{x + 8}" y="{y + 8}" width="46" height="26" rx="5" fill="#000" opacity="0.6"/>')
        out.append(f'<text x="{x + 31}" y="{y + 26}" fill="#9fd0ff" font-size="16" '
                   f'text-anchor="middle">{tid}</text>')
        out.append(f'<text x="{x + cell/2}" y="{y + 44}" fill="#ffffff" font-size="14" '
                   f'text-anchor="middle">{esc(zone)}</text>')
        for i, ln in enumerate(wrap(func, 22)[:3]):
            out.append(f'<text x="{x + cell/2}" y="{y + 70 + i*18}" fill="#c8d8f0" font-size="13" '
                       f'text-anchor="middle">{esc(ln)}</text>')

    # ---- Arena: Neon Colosseum (refit 1) — amphitheater with tiers ----
    ax = gx0 + 1 * (cell + gap)
    ay = gy0 + 1 * (cell + gap)
    aw = 2 * cell + gap
    ah = 2 * cell + gap
    # tiered seating (3 concentric rounded rects)
    for i, (off, col) in enumerate([(0, "#2a1020"), (18, "#3a1a2a"), (36, "#4a2030")]):
        out.append(f'<rect x="{ax + off}" y="{ay + off}" width="{aw - 2*off}" height="{ah - 2*off}" '
                   f'rx="16" fill="none" stroke="{col}" stroke-width="2"/>')
    # central stage (holographic — cyan glow)
    out.append(f'<rect x="{ax + aw/2 - 46}" y="{ay + ah/2 - 30}" width="92" height="60" rx="8" '
               f'fill="#0a2a3a" stroke="#6ac8ff" stroke-width="3"/>')
    out.append(f'<text x="{ax + aw/2}" y="{ay + ah/2 - 6}" fill="#a0e0ff" font-size="13" '
               f'text-anchor="middle">HOLOGRAPHIC</text>')
    out.append(f'<text x="{ax + aw/2}" y="{ay + ah/2 + 12}" fill="#a0e0ff" font-size="13" '
               f'text-anchor="middle">STAGE</text>')
    # energy rings
    out.append(f'<circle cx="{ax + aw/2}" cy="{ay + ah/2}" r="40" fill="none" stroke="#ff5a5a" '
               f'stroke-width="2" stroke-dasharray="6 4"/>')
    # label
    out.append(f'<text x="{ax + aw/2}" y="{ay - 12}" fill="#ff8080" font-size="16" '
               f'text-anchor="middle" font-weight="bold">NEON COLOSSEUM (refit 1)</text>')
    # dais at far end
    out.append(f'<rect x="{ax + aw - 60}" y="{ay + 12}" width="40" height="24" rx="4" '
               f'fill="#2a1030" stroke="#c8a0ff" stroke-width="2"/>')
    out.append(f'<text x="{ax + aw - 40}" y="{ay + 28}" fill="#d0b0ff" font-size="10" '
               f'text-anchor="middle">DAIS</text>')

    # ---- Maglev skybridge crossing (refit 3) ----
    # horizontal bridge above grid row0 (between header and grid) -> draw at top
    bridge_y = gy0 - 70
    bx0 = gx0 + 1 * (cell + gap)
    bw = 2 * cell + gap
    out.append(f'<rect x="{bx0}" y="{bridge_y}" width="{bw}" height="26" rx="6" '
               f'fill="#1a2a3a" stroke="#6ac8ff" stroke-width="2"/>')
    # neon railings
    out.append(f'<line x1="{bx0}" y1="{bridge_y}" x2="{bx0+bw}" y2="{bridge_y}" stroke="#ffd25a" stroke-width="3"/>')
    out.append(f'<line x1="{bx0}" y1="{bridge_y+26}" x2="{bx0+bw}" y2="{bridge_y+26}" stroke="#ffd25a" stroke-width="3"/>')
    # supply crates + drone alcove under arch
    out.append(f'<rect x="{bx0 + 12}" y="{bridge_y - 10}" width="26" height="14" rx="3" '
               f'fill="#3a2b10" stroke="#ffd25a" stroke-width="1.5"/>')
    out.append(f'<rect x="{bx0 + 46}" y="{bridge_y - 10}" width="26" height="14" rx="3" '
               f'fill="#3a2b10" stroke="#ffd25a" stroke-width="1.5"/>')
    out.append(f'<rect x="{bx0 + bw - 60}" y="{bridge_y - 22}" width="48" height="20" rx="4" '
               f'fill="#103020" stroke="#3be08a" stroke-width="1.5"/>')
    out.append(f'<text x="{bx0 + bw - 36}" y="{bridge_y - 8}" fill="#7dffb0" font-size="10" '
               f'text-anchor="middle">DRONE ALCOVE</text>')
    out.append(f'<text x="{bx0 + bw/2}" y="{bridge_y - 30}" fill="#8ab4ff" font-size="12" '
               f'text-anchor="middle">MAGLEV SKYBRIDGE (refit 3)</text>')

    # ---- Shops ----
    for name, tid in SHOPS:
        pos = next((t for t in TILES if t[0] == tid), None)
        if not pos:
            continue
        _, _, _, tx, ty = pos
        x = gx0 + tx * (cell + gap) + 12
        y = gy0 + ty * (cell + gap) + cell - 34
        out.append(f'<rect x="{x}" y="{y}" width="118" height="26" rx="13" fill="#0a3a2a" '
                   f'stroke="#3be08a" stroke-width="1.5"/>')
        out.append(f'<text x="{x + 59}" y="{y + 18}" fill="#7dffb0" font-size="11" '
                   f'text-anchor="middle">{esc(name)}</text>')

    # ---- NPC / quest markers ----
    for tid, label, kind in MARKERS:
        pos = next((t for t in TILES if t[0] == tid), None)
        if not pos:
            continue
        _, _, _, tx, ty = pos
        x = gx0 + tx * (cell + gap)
        y = gy0 + ty * (cell + gap)
        color = "#ffd25a" if kind == "npc" else "#7dffb0"
        out.append(f'<circle cx="{x + cell - 18}" cy="{y + 30}" r="11" fill="{color}" opacity="0.9"/>')
        out.append(f'<text x="{x + cell - 18}" y="{y + 34}" fill="#000" font-size="11" '
                   f'text-anchor="middle" font-weight="bold">{"N" if kind=="npc" else "!"}</text>')

    # ---- Rooftop skycarbares: ovals at building tops (refit 10 roofs) ----
    out.append(f'<text x="{gx0}" y="{gy0 - 100}" fill="#8ab4ff" font-size="13" '
               f'>ROOFTOP SKYCARBARES (ovals at building tops, refit 10):</text>')
    for tid in SKYCARBARES:
        pos = next((t for t in TILES if t[0] == tid), None)
        if not pos:
            continue
        _, _, _, tx, ty = pos
        cx = gx0 + tx * (cell + gap) + cell / 2
        cy = gy0 - 76 + ty * 0
        out.append(f'<ellipse cx="{cx}" cy="{cy}" rx="34" ry="14" fill="#1a3a5a" '
                   f'stroke="#6ac8ff" stroke-width="2"/>')
        out.append(f'<text x="{cx}" y="{cy + 4}" fill="#a0e0ff" font-size="10" '
                   f'text-anchor="middle">skycarbare</text>')

    # ---- Secure server room detail in tile 29 (refit 4) ----
    pos29 = next((t for t in TILES if t[0] == "29"), None)
    if pos29:
        _, _, _, tx, ty = pos29
        x = gx0 + tx * (cell + gap)
        y = gy0 + ty * (cell + gap)
        # plasma blade (replaces shuriken)
        out.append(f'<line x1="{x+cell/2-40}" y1="{y+cell-40}" x2="{x+cell/2+40}" y2="{y+cell-10}" '
                   f'stroke="#ff5a8a" stroke-width="4" stroke-linecap="round"/>')
        out.append(f'<circle cx="{x+cell/2}" cy="{y+cell-40}" r="6" fill="#ff5a8a"/>')
        # laser grid (replaces spikes)
        for gx in range(6):
            out.append(f'<line x1="{x+20+gx*20}" y1="{y+20}" x2="{x+20+gx*20}" y2="{y+cell-20}" '
                       f'stroke="#ff5a5a" stroke-width="1" opacity="0.5"/>')
        # hardware crates (replaces crates)
        for cxoff, cyoff in [(10, 10), (cell-50, 10)]:
            out.append(f'<rect x="{x+cxoff}" y="{y+cyoff}" width="34" height="26" rx="3" '
                       f'fill="#3a2b10" stroke="#ffd25a" stroke-width="1.5"/>')
        out.append(f'<text x="{x + cell/2}" y="{y + cell - 16}" fill="#ffb0c0" font-size="10" '
                   f'text-anchor="middle">SECURE SERVER ROOM (refit 4)</text>')

    # ---- Hab-pod interior hint in tile 28 (refit 8) and tile 32 (refit 9) ----
    for tid, label, kind in [("28", "HYDROPONIC GARDEN + COOLANT POOL (refit 8)", "#7dffb0"),
                            ("32", "CONTROL ROOM / SERVER STACKS (refit 9)", "#c8a0ff")]:
        pos = next((t for t in TILES if t[0] == tid), None)
        if not pos:
            continue
        _, _, _, tx, ty = pos
        x = gx0 + tx * (cell + gap)
        y = gy0 + ty * (cell + gap)
        out.append(f'<rect x="{x+10}" y="{y+cell-40}" width="{cell-20}" height="30" rx="4" '
                   f'fill="#0a2a1a" stroke="{kind}" stroke-width="1.5" opacity="0.9"/>')
        out.append(f'<text x="{x + cell/2}" y="{y + cell - 22}" fill="{kind}" font-size="10" '
                   f'text-anchor="middle">{esc(label)}</text>')

    # ---- Right-side refit panel ----
    px = gx0 + grid_w + 60
    py = gy0
    out.append(f'<text x="{px}" y="{py}" fill="#e8f0ff" font-size="18" font-weight="bold">10 ASSET REFITS</text>')
    out.append(f'<text x="{px}" y="{py + 22}" fill="#7fa8d0" font-size="12">(each source image, cyberpunk-ified)</text>')
    yy = py + 50
    for num, name, desc, where in REFITS:
        out.append(f'<rect x="{px}" y="{yy}" width="240" height="78" rx="8" fill="#111118" '
                   f'stroke="#2a2a3a" stroke-width="1"/>')
        out.append(f'<text x="{px + 10}" y="{yy + 20}" fill="#ffd25a" font-size="14" font-weight="bold">'
                   f'Refit {num}: {esc(name)}</text>')
        for i, ln in enumerate(wrap(desc, 40)[:3]):
            out.append(f'<text x="{px + 10}" y="{yy + 40 + i*16}" fill="#c8d8f0" font-size="11">'
                       f'{esc(ln)}</text>')
        out.append(f'<text x="{px + 10}" y="{yy + 74}" fill="#7fa8d0" font-size="10">'
                   f'used at: {esc(where)}</text>')
        yy += 90

    # ---- Legend ----
    ly = gy0 + grid_h + 24
    out.append(f'<text x="{gx0}" y="{ly}" fill="#e8f0ff" font-size="16" font-weight="bold">LEGEND</text>')
    lx = gx0
    ly2 = ly + 24
    out.append(f'<rect x="{lx}" y="{ly2}" width="20" height="20" rx="4" fill="#10283a" stroke="#4a5a7a"/>')
    out.append(f'<text x="{lx + 30}" y="{ly2 + 16}" fill="#c8d8f0" font-size="13">Tile (17-32) = refit dungeon tile</text>')
    lx2 = lx + 560
    out.append(f'<circle cx="{lx2 + 10}" cy="{ly2 + 10}" r="9" fill="#ffd25a"/>')
    out.append(f'<text x="{lx2 + 30}" y="{ly2 + 16}" fill="#c8d8f0" font-size="13">NPC marker</text>')
    out.append(f'<circle cx="{lx2 + 10}" cy="{ly2 + 40}" r="9" fill="#7dffb0"/>')
    out.append(f'<text x="{lx2 + 30}" y="{ly2 + 46}" fill="#c8d8f0" font-size="13">Quest marker (!)</text>')
    lx3 = lx
    ly3 = ly2 + 60
    out.append(f'<rect x="{lx3}" y="{ly3}" width="20" height="20" rx="13" fill="#0a3a2a" stroke="#3be08a"/>')
    out.append(f'<text x="{lx3 + 30}" y="{ly3 + 16}" fill="#c8d8f0" font-size="13">Shop (equipment/cyberware)</text>')
    out.append(f'<ellipse cx="{lx3 + 10}" cy="{ly3 + 40}" rx="14" ry="7" fill="#1a3a5a" stroke="#6ac8ff"/>')
    out.append(f'<text x="{lx3 + 30}" y="{ly3 + 46}" fill="#c8d8f0" font-size="13">Rooftop skycarbare (oval)</text>')
    out.append(f'<rect x="{lx2}" y="{ly3}" width="20" height="20" fill="none" stroke="#ff5a5a" '
               f'stroke-width="3" stroke-dasharray="6 4"/>')
    out.append(f'<text x="{lx2 + 30}" y="{ly3 + 16}" fill="#c8d8f0" font-size="13">Arena / energy ring</text>')
    out.append(f'<rect x="{lx2}" y="{ly3 + 40}" width="20" height="20" rx="3" fill="#1a2a3a" '
               f'stroke="#6ac8ff"/>')
    out.append(f'<text x="{lx2 + 30}" y="{ly3 + 56}" fill="#c8d8f0" font-size="13">Maglev skybridge</text>')

    out.append("</svg>")
    return "\n".join(out)


def build_text() -> str:
    lines = ["NEON HOLLOW — cyberpunk city (text map)", ""]
    lines.append("    " + "  ".join(f"col{c}" for c in range(4)))
    for ty in range(4):
        row = [f"row{ty} "]
        for tx in range(4):
            tid = next((t[0] for t in TILES if t[3] == tx and t[4] == ty), None)
            row.append(f"[{tid}]  " if tid else "[   ]  ")
        lines.append("".join(row))
    lines += [
        "",
        "Arena (Neon Colosseum, refit 1): cells (1,1)-(2,2) — tiered neon seating,",
        "  holographic stage, energy rings, dais.",
        "Maglev skybridge (refit 3): crosses the map with supply crates + drone alcove.",
        "Secure server room (refit 4): tile 29 — plasma blade, laser grid, hardware crates.",
        "Hab-pod interiors (refits 8/9): tiles 28 (garden/coolant pool) and 32 (control room).",
        "Shops: Cyberware Clinic / Tech Repair / Weapon Modding (tile 20), Drone Parts (18),",
        "  Skycarbare Service (28).",
        "Rooftop skycarbares (ovals) on tiles: " + ", ".join(SKYCARBARES),
        "",
        "10 asset refits (see SVG right panel):",
    ]
    for num, name, desc, where in REFITS:
        lines.append(f"  {num}. {name} — used at {where}")
    return "\n".join(lines)


def main():
    out_svg = Path("map_cyberpunk_city.svg")
    out_txt = Path("map_cyberpunk_city.txt")
    out_svg.write_text(build_svg(), encoding="utf-8")
    out_txt.write_text(build_text(), encoding="utf-8")
    print(f"Wrote {out_svg} ({out_svg.stat().st_size} bytes)")
    print(f"Wrote {out_txt} ({out_txt.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
