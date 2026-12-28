"""Render a cyberpunk town map that follows the black-and-white town layout
template (Free City of Lemensk), with every supplied asset refitted to cyberpunk.

Template geometry (from the B&W map):
  - Sea on the SOUTH and EAST, irregular coastline
  - Harbor on the EAST with piers/docks extending into the water
  - Hills / rough terrain at the TOP (north), bordering the north edge
  - Walled citadel / keep at TOP CENTER against the hills
  - Buildings in an organic, irregular pattern (not a strict grid),
    winding narrow streets between dense polygonal blocks, densest in center
  - Circular open plaza in the SOUTH-CENTER
  - Compass rose bottom-right with a NE arrow; scale bar bottom-right above
    the place-name label

Cyberpunk refits of the 10 supplied assets:
  1 wooden amphitheater/arena      -> Neon Colosseum in the plaza (tiered neon
                                     seating, holographic stage, energy rings, dais)
  2 coastal settlement map         -> neon city shell: energy-barrier walls,
                                     docking-bay harbor, data-tower hills N
  3 stone bridge (grid)            -> maglev skybridge crossing the city with
                                     supply crates + drone-charging alcove
  4 tactical room (shuriken)       -> secure server room (plasma blade, laser
                                     grid, hardware crates)
  5 dungeon pixel tileset          -> neon grates, laser barriers, server racks,
                                     cable conduits, LED spikes
  6 sprite sheet (stone/wood)      -> brushed-metal walls, composite panels,
                                     maintenance stairs, neon corner trims
  7 pixel floor tiles              -> glow-in-dark plates, L-corners, octagon
                                     service plates, glowing seams
  8 modular floor plans            -> hab-pod interiors (cyber furniture,
                                     hydroponic gardens, coolant pools)
  9 interior layouts               -> neon interiors (hab units, control room
                                     w/ server stacks, coolant reservoir)
  10 building assets kit           -> blast doors, floor plates, laser holes,
                                     catwalks, railings, roofs, debris, stairs
"""

from __future__ import annotations

import html
import random
from pathlib import Path

W, H = 1600, 1240
random.seed(7)


def esc(s: str) -> str:
    return html.escape(s, quote=True)


def poly(points, fill, stroke=None, sw=1, opacity=1.0):
    pts = " ".join(f"{x},{y}" for x, y in points)
    s = f'<polygon points="{pts}" fill="{fill}"'
    if stroke:
        s += f' stroke="{stroke}" stroke-width="{sw}"'
    if opacity != 1.0:
        s += f' opacity="{opacity}"'
    return s + "/>"


def rect(x, y, w, h, fill, stroke=None, sw=1, rx=0, opacity=1.0):
    s = f'<rect x="{x}" y="{y}" width="{w}" height="{h}" fill="{fill}"'
    if stroke:
        s += f' stroke="{stroke}" stroke-width="{sw}"'
    if rx:
        s += f' rx="{rx}"'
    if opacity != 1.0:
        s += f' opacity="{opacity}"'
    return s + "/>"


def circle(cx, cy, r, fill, stroke=None, sw=1, opacity=1.0):
    s = f'<circle cx="{cx}" cy="{cy}" r="{r}" fill="{fill}"'
    if stroke:
        s += f' stroke="{stroke}" stroke-width="{sw}"'
    if opacity != 1.0:
        s += f' opacity="{opacity}"'
    return s + "/>"


def text(x, y, s, size=14, fill="#c8d8f0", anchor="start", weight="normal",
         rotate=None, opacity=1.0):
    tr = f' transform="rotate({rotate} {x} {y})"' if rotate is not None else ""
    op = f' opacity="{opacity}"' if opacity != 1.0 else ""
    return (f'<text x="{x}" y="{y}" font-size="{size}" fill="{fill}" '
            f'text-anchor="{anchor}" font-weight="{weight}"{tr}{op}>{esc(s)}</text>')


def point_in_poly(px, py, pts):
    inside = False
    n = len(pts)
    j = n - 1
    for i in range(n):
        xi, yi = pts[i]
        xj, yj = pts[j]
        if ((yi > py) != (yj > py)) and (px < (xj - xi) * (py - yi) / (yj - yi) + xi):
            inside = not inside
        j = i
    return inside


# ---------------------------------------------------------------- geometry
SEA = "#071522"
LAND = "#16241a"
LAND_EDGE = "#2e4a33"
HILL = "#1d2a1e"
HILL_SHADE = "#26332a"
CITADEL = "#2a2438"
CITADEL_EDGE = "#8a7ad0"
WATER = "#0a2233"
WATER_EDGE = "#1d4a63"
PLAZA = "#0f1a16"
PLAZA_EDGE = "#3be08a"
BRICK = "#2a2420"
BRICK2 = "#332b24"
BRICK_EDGE = "#4a4038"
METAL = "#232a33"
METAL_EDGE = "#4a5a7a"

# landmass: irregular, sea on south/east, harbor notch on east/southeast
LAND_PTS = [
    (60, 120), (1420, 120), (1420, 640), (1330, 700), (1360, 790),
    (1240, 830), (1200, 920), (1080, 960), (1040, 860), (920, 900),
    (880, 820), (760, 850), (720, 770), (600, 800), (560, 720),
    (440, 750), (400, 670), (280, 700), (240, 620), (140, 660),
    (100, 580), (60, 520),
]

# harbor inlet carved on the east/southeast (water over land)
HARBOR_PTS = [(1120, 700), (1420, 720), (1420, 960), (1120, 940),
              (1040, 820), (1120, 740)]

# circular plaza, south-central
PLAZA_C = (720, 800)
PLAZA_R = 175

# walled citadel, top center against the hills
CITADEL_RECT = (670, 150, 200, 190)  # x,y,w,h

# maglev skybridge crossing the city (refit 3)
BRIDGE_Y = 600


def in_harbor(x, y):
    return point_in_poly(x, y, HARBOR_PTS)


def in_plaza(x, y, pad=0):
    return (x - PLAZA_C[0]) ** 2 + (y - PLAZA_C[1]) ** 2 < (PLAZA_R + pad) ** 2


def in_citadel(x, y):
    cx, cy, w, h = CITADEL_RECT
    return cx <= x <= cx + w and cy <= y <= cy + h


def hex_building(cx, cy, sx, sy, fill, edge):
    pts = []
    for i in range(6):
        ang = i * 60 + 15 + random.uniform(-12, 12)
        rx = sx * random.uniform(0.85, 1.15)
        ry = sy * random.uniform(0.85, 1.15)
        pts.append((cx + rx * __import__("math").cos(__import__("math").radians(ang)),
                    cy + ry * __import__("math").sin(__import__("math").radians(ang))))
    return poly(pts, fill, edge, 1.5)


def build_svg() -> str:
    o = []
    o.append(f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" '
             f'viewBox="0 0 {W} {H}" font-family="monospace">')
    o.append(rect(0, 0, W, H, SEA))

    # ---- subtle sea waves ----
    for i, y in enumerate(range(120, 1000, 90)):
        o.append(f'<path d="M 1180 {y} q 18 -6 36 0 t 36 0 t 36 0" fill="none" '
                 f'stroke="#123a4d" stroke-width="2" opacity="0.6"/>')

    # ---- landmass ----
    o.append(poly(LAND_PTS, LAND, LAND_EDGE, 3))

    # ---- hills band (north) with data towers ----
    o.append(rect(60, 60, 1360, 150, HILL, HILL_SHADE, 2, rx=8))
    # scribble shading
    for i in range(40):
        x = random.randint(80, 1380)
        y = random.randint(80, 190)
        o.append(f'<path d="M {x} {y} l 14 6 l -10 8" stroke="{HILL_SHADE}" '
                 f'stroke-width="2" fill="none" opacity="0.7"/>')
    # data towers on the hills
    for tx in range(140, 1380, 170):
        th = random.randint(40, 90)
        o.append(rect(tx, 200 - th, 14, th, METAL, METAL_EDGE, 1.5))
        o.append(circle(tx + 7, 200 - th - 6, 5, "#6ac8ff", None, 0))
        o.append(f'<line x1="{tx+7}" y1="{200-th-12}" x2="{tx+7}" y2="{200-th-2}" '
                 f'stroke="#6ac8ff" stroke-width="1.5" opacity="0.7"/>')
    o.append(text(80, 100, "NORTH — DATA HILLS / FOREST", 15, "#7fd0a0", weight="bold"))
    o.append(text(80, 124, "rough terrain, data spires", 12, "#5f8f72"))

    # ---- walled citadel (top center) ----
    cx, cy, cw, ch = CITADEL_RECT
    o.append(rect(cx, cy, cw, ch, CITADEL, CITADEL_EDGE, 4, rx=6))
    o.append(rect(cx + 18, cy + 18, cw - 36, ch - 36, "#221d30", CITADEL_EDGE, 2, rx=4))
    # crenellations
    for k in range(12):
        o.append(rect(cx + 12 + k * 16, cy - 8, 10, 16, CITADEL_EDGE, None, 0, rx=2))
    # data spire
    o.append(rect(cx + cw / 2 - 10, cy - 70, 20, 80, METAL, METAL_EDGE, 2))
    o.append(circle(cx + cw / 2, cy - 78, 9, "#ff5a8a", None, 0))
    o.append(text(cx + cw / 2, cy - 92, "CITADEL / CORE", 13, "#d0c0ff",
                  anchor="middle", weight="bold"))
    o.append(text(cx + cw / 2, cy + ch + 24, "walled fortress (energy barrier)",
                  11, "#a090c8", anchor="middle"))

    # ---- dense organic building blocks ----
    cell = 95
    for row_y in range(270, 960, 86):
        for col_x in range(100, 1400, 96):
            if 512 <= row_y <= 578:
                continue  # clear market street
            jx = col_x + random.uniform(-18, 18)
            jy = row_y + random.uniform(-16, 16)
            # skip streets via random gaps + exclusion zones
            if random.random() < 0.20:
                continue
            if in_plaza(jx, jy, pad=14) or in_citadel(jx, jy) or in_harbor(jx, jy):
                continue
            sx = random.uniform(58, 92)
            sy = random.uniform(52, 82)
            tall = random.random() < 0.14
            if tall:
                sy *= 1.35
            fill = random.choice([BRICK, BRICK2, METAL])
            edge = random.choice([BRICK_EDGE, METAL_EDGE])
            o.append(hex_building(jx, jy, sx, sy, fill, edge))
            # roof details / neon trim
            if random.random() < 0.5:
                o.append(f'<rect x="{jx-sx*0.4:.0f}" y="{jy-sy*0.25:.0f}" '
                         f'width="{sx*0.8:.0f}" height="{sy*0.2:.0f}" fill="none" '
                         f'stroke="#3be08a" stroke-width="1" opacity="0.5"/>')
            # rooftop skycarbare ovals on tall buildings (refit 10 roofs)
            if tall:
                o.append(f'<ellipse cx="{jx}" cy="{jy - sy - 14}" rx="22" ry="9" '
                         f'fill="#1a3a5a" stroke="#6ac8ff" stroke-width="2"/>')
                o.append(text(jx, jy - sy - 10, "skycarr pad", 8, "#a0e0ff",
                              anchor="middle"))

    # ---- plaza (south-center) + Neon Colosseum arena (refit 1) ----
    o.append(circle(PLAZA_C[0], PLAZA_C[1], PLAZA_R, PLAZA, PLAZA_EDGE, 4))
    o.append(circle(PLAZA_C[0], PLAZA_C[1], PLAZA_R - 18, "none", "#2a4a3a", 2))
    # tiered seating (3 concentric rings)
    for r, col in [(PLAZA_R - 6, "#2a1020"), (PLAZA_R - 34, "#3a1a2a"),
                   (PLAZA_R - 62, "#4a2030")]:
        o.append(circle(PLAZA_C[0], PLAZA_C[1], r, "none", col, 2))
    # holographic stage
    o.append(rect(PLAZA_C[0] - 70, PLAZA_C[1] - 45, 140, 90, "#0a2a3a",
                  "#6ac8ff", 3, rx=8))
    o.append(text(PLAZA_C[0], PLAZA_C[1] - 6, "HOLOGRAPHIC", 14, "#a0e0ff",
                  anchor="middle", weight="bold"))
    o.append(text(PLAZA_C[0], PLAZA_C[1] + 14, "STAGE", 14, "#a0e0ff",
                  anchor="middle", weight="bold"))
    # energy rings
    o.append(circle(PLAZA_C[0], PLAZA_C[1], 70, "none", "#ff5a5a", 2))
    o.append(circle(PLAZA_C[0], PLAZA_C[1], 70, "none", "#ff5a5a", 2, opacity=0.4))
    # dais at far end (north side of plaza)
    o.append(rect(PLAZA_C[0] - 40, PLAZA_C[1] - PLAZA_R + 30, 80, 34, "#2a1030",
                  "#c8a0ff", 2, rx=4))
    o.append(text(PLAZA_C[0], PLAZA_C[1] - PLAZA_R + 52, "DAIS", 11, "#d0b0ff",
                  anchor="middle"))
    # plaza label
    o.append(text(PLAZA_C[0], PLAZA_C[1] + PLAZA_R - 14,
                  "CIRCULAR PLAZA — NEON COLOSSEUM (refit 1)", 13, "#ffb0b0",
                  anchor="middle", weight="bold"))

    # ---- harbor (east) water + piers/docks (refit 2) ----
    o.append(poly(HARBOR_PTS, WATER, WATER_EDGE, 3))
    # wave lines in harbor
    for wy in range(760, 940, 40):
        o.append(f'<path d="M 1140 {wy} q 16 -5 32 0 t 32 0" fill="none" '
                 f'stroke="#1d4a63" stroke-width="2" opacity="0.7"/>')
    # piers extending into the water
    for py in range(740, 930, 55):
        o.append(rect(1180, py - 6, 120, 12, METAL, METAL_EDGE, 1.5))
        o.append(f'<line x1="1240" y1="{py-6}" x2="1240" y2="{py+6}" '
                 f'stroke="#6ac8ff" stroke-width="2"/>')
        o.append(circle(1300, py, 6, "#ffd25a", None, 0))
    o.append(text(1160, 700, "EAST HARBOR — DOCKING BAYS (refit 2)", 13, "#7fd0ff",
                  weight="bold"))

    # ---- secure server room detail (refit 4) on a building near center-east ----
    sr_x, sr_y = 1000, 700
    o.append(rect(sr_x - 70, sr_y - 45, 150, 100, "#10203a", "#6ac8ff", 2, rx=6))
    # plasma blade (replaces shuriken)
    o.append(f'<line x1="{sr_x-50}" y1="{sr_y+40}" x2="{sr_x+50}" y2="{sr_y+5}" '
             f'stroke="#ff5a8a" stroke-width="4" stroke-linecap="round"/>')
    o.append(circle(sr_x, sr_y + 40, 6, "#ff5a8a"))
    # laser grid (replaces spikes)
    for gx in range(6):
        o.append(f'<line x1="{sr_x-55+gx*22}" y1="{sr_y-35}" '
                 f'x2="{sr_x-55+gx*22}" y2="{sr_y+45}" stroke="#ff5a5a" '
                 f'stroke-width="1" opacity="0.5"/>')
    # hardware crates (replaces crates)
    for cxo, cyo in [(-60, -30), (20, -30)]:
        o.append(rect(sr_x + cxo, sr_y + cyo, 34, 26, "#3a2b10", "#ffd25a", 1.5, rx=3))
    o.append(text(sr_x, sr_y - 56, "SECURE SERVER ROOM (refit 4)", 11, "#9fd0ff",
                  anchor="middle", weight="bold"))

    # ---- hab-pod interior (refit 8) + control room (refit 9) annotations ----
    o.append(rect(300, 760, 170, 90, "#0a2a1a", "#3be08a", 2, rx=6))
    o.append(text(385, 795, "HAB-POD INTERIOR (refit 8)", 11, "#7dffb0",
                  anchor="middle", weight="bold"))
    o.append(text(385, 815, "cyber furniture · hydroponic", 10, "#7dffb0",
                  anchor="middle"))
    o.append(text(385, 830, "garden · coolant pool", 10, "#7dffb0", anchor="middle"))
    o.append(rect(1180, 700, 190, 100, "#221d30", "#c8a0ff", 2, rx=6))
    o.append(text(1275, 735, "CONTROL ROOM (refit 9)", 11, "#d0b0ff",
                  anchor="middle", weight="bold"))
    o.append(text(1275, 755, "server stacks · hab units", 10, "#d0b0ff",
                  anchor="middle"))
    o.append(text(1275, 772, "coolant reservoir", 10, "#d0b0ff", anchor="middle"))

    # ---- maglev skybridge crossing the city (refit 3) ----
    o.append(rect(140, BRIDGE_Y - 14, 1320, 30, "#1a2a3a", "#6ac8ff", 3, rx=8))
    o.append(f'<line x1="140" y1="{BRIDGE_Y-14}" x2="1460" y2="{BRIDGE_Y-14}" '
             f'stroke="#ffd25a" stroke-width="4"/>')
    o.append(f'<line x1="140" y1="{BRIDGE_Y+16}" x2="1460" y2="{BRIDGE_Y+16}" '
             f'stroke="#ffd25a" stroke-width="4"/>')
    # supply crates
    for cx in range(220, 1200, 160):
        o.append(rect(cx, BRIDGE_Y - 30, 34, 20, "#3a2b10", "#ffd25a", 1.5, rx=3))
    # drone-charging alcove under arch (east end)
    o.append(rect(1280, BRIDGE_Y - 60, 120, 50, "#103020", "#3be08a", 2, rx=6))
    o.append(text(1340, BRIDGE_Y - 30, "DRONE", 11, "#7dffb0", anchor="middle"))
    o.append(text(1340, BRIDGE_Y - 12, "ALCOVE", 11, "#7dffb0", anchor="middle"))
    o.append(text(800, BRIDGE_Y + 6, "MAGLEV SKYBRIDGE (refit 3)", 14, "#8ab4ff",
                  anchor="middle", weight="bold"))

    # ---- shops along a street (refits 5/6/7/10) ----
    shops = [("Cyberware Clinic", 260), ("Tech Repair", 470), ("Weapon Modding", 690),
             ("Drone Parts", 980), ("Skycar Service", 1220)]
    for name, sx in shops:
        o.append(rect(sx - 70, 520, 140, 34, "#0a3a2a", "#3be08a", 2, rx=17))
        o.append(text(sx, 542, name, 11, "#7dffb0", anchor="middle"))

    # ---- NPC / quest markers ----
    markers = [(430, 690, "N", "#ffd25a", "fixer Vel"),
               (860, 720, "N", "#ffd25a", "corp exec Syn"),
               (600, 560, "!", "#7dffb0", "quest: data core"),
               (1080, 820, "!", "#7dffb0", "quest: server vault")]
    for mx, my, glyph, col, label in markers:
        o.append(circle(mx, my, 14, col, None, 0, 0.9))
        o.append(text(mx, my + 5, glyph, 14, "#000", anchor="middle", weight="bold"))
        o.append(text(mx + 20, my + 4, label, 11, col))

    # ---- compass rose (bottom-right, NE arrow) + scale bar ----
    o.append(rect(1330, 820, 240, 190, "#0d1a12", "#2e4a33", 2, rx=8, opacity=0.95))
    o.append(circle(1450, 900, 62, "none", "#7fd0ff", 2))
    # 8-point star
    o.append(f'<polygon points="1450,840 1462,890 1510,900 1462,910 1450,960 '
             f'1438,910 1390,900 1438,890" fill="#7fd0ff" opacity="0.85"/>')
    # NE arrow (longer, up-right)
    o.append(f'<line x1="1450" y1="905" x2="1500" y2="860" stroke="#ffd25a" stroke-width="4"/>')
    o.append(f'<polygon points="1500,860 1482,872 1492,884" fill="#ffd25a"/>')
    o.append(text(1450, 832, "N", 16, "#ffd25a", anchor="middle", weight="bold"))
    o.append(text(1520, 905, "E", 13, "#7fd0ff", anchor="middle"))
    o.append(text(1380, 905, "W", 13, "#7fd0ff", anchor="middle"))
    o.append(text(1450, 985, "NE", 12, "#ffd25a", anchor="middle"))
    # scale bar above the place-name
    o.append(f'<line x1="1360" y1="985" x2="1520" y2="985" stroke="#c8d8f0" '
             f'stroke-width="3"/>')
    for i, sx in enumerate(range(1360, 1521, 40)):
        o.append(f'<line x1="{sx}" y1="980" x2="{sx}" y2="990" stroke="#c8d8f0" '
                 f'stroke-width="2"/>')
        if i % 2 == 0:
            o.append(text(sx, 1000, str(i // 2), 10, "#c8d8f0", anchor="middle"))
    o.append(text(1440, 1015, "Free City of Lemensk", 15, "#e8f0ff",
                  anchor="middle", weight="bold"))

    # ---- footer: legend + 10 asset refits ----
    fy = 1040
    o.append(rect(40, fy - 30, 1520, 190, "#0d0d16", "#2a2a3a", 2, rx=8))
    o.append(text(60, fy, "LEGEND", 15, "#e8f0ff", weight="bold"))
    lx, ly = 60, fy + 24
    o.append(rect(lx, ly, 22, 18, "#16241a", "#2e4a33", 1.5))
    o.append(text(lx + 32, ly + 15, "building block (organic)", 12, "#c8d8f0"))
    o.append(circle(lx + 11, ly + 44, 9, "#ffd25a"))
    o.append(text(lx + 32, ly + 49, "NPC marker", 12, "#c8d8f0"))
    o.append(circle(lx + 150, ly + 44, 9, "#7dffb0"))
    o.append(text(lx + 172, ly + 49, "quest marker (!)", 12, "#c8d8f0"))
    o.append(rect(lx + 360, ly, 140, 24, "#0a3a2a", "#3be08a", 1.5, rx=12))
    o.append(text(lx + 400, ly + 17, "shop", 12, "#7dffb0", anchor="middle"))
    o.append(f'<ellipse cx="{lx+560}" cy="ly+9" rx="18" ry="8" fill="#1a3a5a" '
             f'stroke="#6ac8ff" stroke-width="2"/>')
    o.append(text(lx + 586, ly + 14, "rooftop skycarr pad", 12, "#c8d8f0"))
    o.append(rect(lx + 780, ly, 200, 24, "#1a2a3a", "#6ac8ff", 2, rx=6))
    o.append(text(lx + 880, ly + 17, "maglev skybridge", 12, "#8ab4ff",
                  anchor="middle"))

    # 10 refit list in two columns
    o.append(text(60, fy + 90, "10 ASSET REFITS (cyberpunk)", 14, "#ffd25a",
                  weight="bold"))
    refits = [
        "1 Neon Colosseum — arena (tiers, holographics stage, rings, dais)",
        "2 Neon city shell — barrier walls, harbor, data hills N",
        "3 Maglev skybridge — bridge, crates, drone alcove",
        "4 Secure server room — plasma blade, laser grid, crates",
        "5 Cyberpunk floor tiles — grates, barriers, racks, conduits",
        "6 Brushed-metal walls — panels, stairs, corner trims",
        "7 Glow floor plates — plates, L-corners, octagon plates, seams",
        "8 Hab-pod interiors — furniture, gardens, coolant pools",
        "9 Neon interiors — hab units, control room, server stacks",
        "10 Building kit — doors, plates, holes, catwalks, roofs, debris",
    ]
    for i, r in enumerate(refits):
        col = i // 5
        row = i % 5
        o.append(text(70 + col * 740, fy + 118 + row * 22, r, 12,
                      "#c8d8f0" if col == 0 else "#c8d8f0"))

    o.append("</svg>")
    return "\n".join(o)


def build_text():
    return [
        "FREE CITY OF LEMENSK — cyberpunk town map (layout follows the B&W template)",
        "",
        "Layout (from B&W map):",
        "  - Hills/NORTH at top with data spires",
        "  - Walled citadel / core at top center against the hills",
        "  - Sea on south + east; EAST HARBOR with piers/docks into the water",
        "  - Organic dense building blocks with winding streets (not a grid)",
        "  - Circular plaza in the SOUTH-CENTER = Neon Colosseum arena",
        "  - Compass rose bottom-right (NE arrow) + scale bar above place-name",
        "",
        "Cyberpunk overlays:",
        "  - Maglev skybridge crossing the city (supply crates + drone alcove)",
        "  - Secure server room (plasma blade, laser grid, crates)",
        "  - Hab-pod interior + control room annotations",
        "  - Shops: Cyberware Clinic / Tech Repair / Weapon Modding /",
        "    Drone Parts / Skycarbare Service",
        "  - Rooftop skycarbares (ovals) on tall buildings",
        "  - NPC/quest markers",
        "",
        "10 asset refits are listed in the footer of the SVG.",
    ]


def main():
    svg = Path("map_cyberpunk_town.svg")
    txt = Path("map_cyberpunk_town.txt")
    svg.write_text(build_svg(), encoding="utf-8")
    txt.write_text("\n".join(build_text()), encoding="utf-8")
    print(f"Wrote {svg} ({svg.stat().st_size} bytes)")
    print(f"Wrote {txt} ({txt.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
