"""District maps for Nightshade Mile (PvPvE club-district raid).

Writes into nightshade_mile/:
  - map_club_district.svg / .txt           : GM district map + key
  - map_club_district_handout.svg / .txt   : player handout (no vault, no tunnels, no endings, no gang names)

Layout: 9 blocks in a 4x3 grid, split by Rat Run, Bone Alley and Static Lane (vertical)
and Hush Street and Velvet Row (horizontal). 9 cut-throughs P1-P9. 5 exfils E1-E5.
The hidden Vault Room sits under Club Halcyon; its tunnel starts in the Cannery (B10).
"""

from __future__ import annotations

import html
from pathlib import Path

W, H = 1800, 1540
HANDOUT = False  # when True: no vault, no tunnel, no P8, no ending/roster panels

BG = "#070a10"
PANEL = "#0d121b"
EDGE = "#3a4a5e"
TEXT = "#e6f0f8"
MUTED = "#8fa3b8"
CYAN = "#5ad8ff"
PINK = "#ff4f9a"
PURPLE = "#b07cff"
GOLD = "#ffd25a"
GREEN = "#5affa0"
ORANGE = "#ff8a3a"
RED = "#ff5a5a"
STEEL = "#9ab0c4"

# blocks: code -> (x, y, w, h, fill, stroke, title, sub, col)
BLOCKS = {
    "B1":  (70, 130, 370, 270, "#12202b", CYAN,   "B1 · SKYRAIL STATION", "north gate · exfil E1", CYAN),
    "B2":  (480, 130, 370, 270, "#2a1130", PINK,  "B2 · CLUB HALCYON (C1)", "rave warehouse · roof pad E5", PINK),
    "B3":  (890, 130, 370, 270, "#2a1812", ORANGE, "B3 · THE PIT (C2)", "cage fight club", ORANGE),
    "B4":  (1300, 130, 410, 270, "#16202a", STEEL, "B4 · GARAGE LIFT", "car stack · exfil E3", STEEL),
    "B5":  (70, 440, 370, 270, "#0f2530", CYAN,   "B5 · CANAL DOCK", "west edge · exfil E2", CYAN),
    "B6":  (480, 440, 370, 270, "#2a2210", GOLD,  "B6 · NEON ARCADE MARKET (C5)", "stalls · vendors · lockers", GOLD),
    "B7":  (890, 440, 370, 270, "#25142a", PINK,  "B7 · HOTEL VELVET (C3)", "Jackal territory · penthouse", PINK),
    "B8":  (1300, 440, 410, 270, "#1c1c24", "#8a94a6", "B8 · BONE ALLEY TENEMENTS", "a warren of tiny rooms", TEXT),
    "B9":  (70, 750, 370, 270, "#12202b", CYAN,   "B9 · SUBWAY STAIR", "south edge · exfil E4", CYAN),
    "B10": (480, 750, 370, 270, "#20242a", STEEL, "B10 · CANNERY / LOCKER ROW (C6)", "locker rows · loading bay", STEEL),
    "B11": (890, 750, 820, 270, "#2a1130", PURPLE, "B11 · BASSMENT RAVE CAVE (C4) & STATIC LANE YARD", "Mama Ocho's cave · containers", PURPLE),
}

# exfils: code, block, (badge x, y), name
EXFILS = [
    ("E1", "B1", (352, 336), "Skyrail Station"),
    ("E5", "B2", (782, 146), "Rooftop Pad"),
    ("E3", "B4", (1642, 146), "Garage Lift"),
    ("E2", "B5", (296, 454), "Canal Dock"),
    ("E4", "B9", (300, 764), "Subway Stair"),
]

# cut-throughs: code, x, y (in an alley), gm_only
CUTS = [
    ("P1", 460, 178, False),
    ("P2", 870, 190, False),
    ("P3", 955, 420, False),
    ("P4", 1280, 190, False),
    ("P5", 870, 512, False),
    ("P6", 1280, 556, False),
    ("P7", 1385, 730, False),
    ("P8", 870, 800, True),
    ("P9", 460, 838, False),
]

JACKALS = [
    ("Vanta Six", "boss · Hotel Velvet penthouse"),
    ("Rook Halloran", "The Pit cage"),
    ("Moxie Cyan", "Club Halcyon stage"),
    ("Deacon Pale", "Cannery · Gate Code"),
    ("Sister Static", "DJ booth · Rave Override"),
    ("Tally Vane", "Hotel lobby office · Vault Key"),
    ("Gutter Saint", "Bone Alley"),
    ("Nyx Caliber", "tenement roofs"),
    ("Kilowatt Brask", "Garage Lift"),
    ("Lace Marrow", "Chill Room"),
    ("Pup Mendoza", "Skyrail + Rat Run"),
    ("Old Cass", "market stall"),
]


def esc(s: str) -> str:
    return html.escape(s, quote=True)


def rect(x, y, w, h, fill="none", stroke=None, sw=1, rx=0, opacity=1.0, dash=None):
    s = f'<rect x="{x}" y="{y}" width="{w}" height="{h}" fill="{fill}"'
    if stroke:
        s += f' stroke="{stroke}" stroke-width="{sw}"'
    if rx:
        s += f' rx="{rx}"'
    if opacity != 1.0:
        s += f' opacity="{opacity}"'
    if dash:
        s += f' stroke-dasharray="{dash}"'
    return s + "/>"


def circle(cx, cy, r, fill="none", stroke=None, sw=1, opacity=1.0):
    s = f'<circle cx="{cx}" cy="{cy}" r="{r}" fill="{fill}"'
    if stroke:
        s += f' stroke="{stroke}" stroke-width="{sw}"'
    if opacity != 1.0:
        s += f' opacity="{opacity}"'
    return s + "/>"


def line(x1, y1, x2, y2, stroke, sw=1, opacity=1.0, dash=None):
    s = f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{stroke}" stroke-width="{sw}"'
    if opacity != 1.0:
        s += f' opacity="{opacity}"'
    if dash:
        s += f' stroke-dasharray="{dash}"'
    return s + "/>"


def polyline(points, stroke, sw=1.6, dash=None, opacity=1.0):
    pts = " ".join(f"{x},{y}" for x, y in points)
    d = f' stroke-dasharray="{dash}"' if dash else ""
    op = f' opacity="{opacity}"' if opacity != 1.0 else ""
    return (f'<polyline points="{pts}" fill="none" stroke="{stroke}" stroke-width="{sw}"'
            f'{d}{op}/>')


def text(x, y, s, size=12, fill=TEXT, anchor="start", weight="normal", opacity=1.0, rotate=None):
    op = f' opacity="{opacity}"' if opacity != 1.0 else ""
    rot = f' transform="rotate({rotate} {x} {y})"' if rotate is not None else ""
    return (
        f'<text x="{x}" y="{y}" font-size="{size}" fill="{fill}" '
        f'text-anchor="{anchor}" font-weight="{weight}"{op}{rot}>{esc(s)}</text>'
    )


def exfil_badge(x, y, code, name):
    o = [
        rect(x - 3, y - 3, 58, 28, "#0c2a20", GREEN, 1.4, rx=5),
        text(x + 26, y + 16, code, 11, GREEN, "middle", "bold"),
        text(x + 26, y + 39, name, 8.6, GREEN, "middle", "bold"),
    ]
    return "".join(o)


def pmark(x, y, code):
    return (circle(x, y, 11, "#1c1408", GOLD, 1.5)
            + text(x, y + 3.6, code, 8, GOLD, "middle", "bold"))


def small_tag(x, y, s, col=GOLD, anchor="start", size=8.6):
    """GM-only note tag (hidden on the player handout)."""
    if HANDOUT:
        return ""
    w = len(s) * size * 0.6 + 10
    if anchor == "middle":
        x0 = x - w / 2
    elif anchor == "end":
        x0 = x - w + 5
    else:
        x0 = x - 5
    return (rect(round(x0, 1), round(y - size - 2, 1), round(w, 1), round(size + 6, 1),
                 "#0c1218", col, 1, rx=3, opacity=0.92)
            + text(x, y, s, size, col, anchor, "bold"))


def build_svg(handout: bool = False) -> str:
    global HANDOUT
    HANDOUT = handout
    canvas_h = 1178 if handout else H
    o = []
    o.append(
        f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{canvas_h}" '
        f'viewBox="0 0 {W} {canvas_h}" font-family="monospace">'
    )
    o.append(rect(0, 0, W, canvas_h, BG))
    if handout:
        o.append(text(44, 46, "NIGHTSHADE MILE — CLUB DISTRICT MAP (PLAYER HANDOUT)", 24, GOLD, weight="bold"))
        o.append(text(44, 68, "9 blocks · 6 venues · 5 alleys and streets · 5 exfils (all open) · exfils are by choice",
                      12, MUTED))
    else:
        o.append(text(44, 46, "NIGHTSHADE MILE — CLUB DISTRICT RAID MAP (GM)", 24, GOLD, weight="bold"))
        o.append(text(44, 68, "PvPvE looter shooter · 9 blocks · 6 venues · 9 cut-throughs · 5 exfils · 12 named Velvet Jackals · hidden Vault Room",
                      12, MUTED))

    # ---- street map frame
    o.append(rect(40, 86, 1720, 950, "#0a0f17", EDGE, 2.6, rx=8))

    # ---- alleys and streets (drawn first, blocks sit on top)
    alley_fill = "#141b26"
    for ax in (440, 850, 1260):
        o.append(rect(ax, 126, 40, 896, alley_fill, "#2a3646", 1.2))
    for ay in (400, 710):
        o.append(rect(66, ay, 1668, 40, alley_fill, "#2a3646", 1.2))
    # Rat Run / Bone Alley / Static Lane labels (vertical)
    o.append(text(454, 640, "RAT RUN", 9.5, MUTED, "middle", "bold", rotate=-90))
    o.append(text(864, 650, "BONE ALLEY", 9.5, MUTED, "middle", "bold", rotate=-90))
    o.append(text(1274, 660, "STATIC LANE", 9.5, MUTED, "middle", "bold", rotate=-90))
    o.append(text(240, 425, "HUSH STREET  →", 10, MUTED, "middle", "bold"))
    o.append(text(240, 735, "VELVET ROW  →", 10, MUTED, "middle", "bold"))
    # hazard ticks in alleys
    if not HANDOUT:
        for hx in range(452, 1700, 60):
            o.append(circle(hx, 420, 2.2, "#3a4a5e"))
        for hx in range(452, 1700, 60):
            o.append(circle(hx, 730, 2.2, "#3a4a5e"))

    # ---- blocks
    for code, (x, y, w, h, fill, stroke, title, sub, col) in BLOCKS.items():
        if handout and code in ("B7", "B10"):
            sub = "hotel · bar · rooms" if code == "B7" else "locker row · loading bay"
        o.append(rect(x, y, w, h, fill, stroke, 2.6, rx=6))
        tsize = 12.5 if w >= 370 else 11
        o.append(text(x + 12, y + 21, title, tsize, col, "start", "bold"))
        o.append(text(x + 12, y + 36, sub, 9.2, MUTED))

    # ---- B1 Skyrail Station
    for py in (214, 252, 290):
        o.append(rect(84, py, 342, 16, "#16242e", CYAN, 1, rx=2))
    o.append(text(170, 326, "platforms · north gate", 9, MUTED, "middle"))
    o.append(rect(90, 172, 96, 30, "#16242e", CYAN, 1.2, rx=3))
    o.append(text(138, 191, "ticket hall", 8.6, CYAN, "middle"))
    o.append(rect(320, 168, 100, 32, "#16242e", CYAN, 1.2, rx=3))
    o.append(text(370, 188, "newsstand", 8.6, CYAN, "middle"))
    o.append(small_tag(370, 214, "Pup's look-outs", CYAN, "middle"))
    o.append(line(300, 214, 300, 150, CYAN, 1, 0.5, dash="4 4"))

    # ---- B2 Club Halcyon
    o.append(rect(560, 224, 236, 142, "#3a1438", PINK, 1.8, rx=6))
    for i in range(5):
        for j in range(3):
            o.append(circle(590 + i * 46, 254 + j * 40, 9, "#5a1c46", PINK, 1, 0.8))
    o.append(text(678, 374, "DANCE FLOOR (rave)", 9.4, "#ffd0e4", "middle", "bold"))
    o.append(rect(498, 180, 124, 36, "#3a1438", PINK, 1.6, rx=4))
    o.append(text(560, 203, "STAGE", 9.6, "#ffd0e4", "middle", "bold"))
    o.append(rect(634, 180, 124, 36, "#2a1838", PURPLE, 1.6, rx=4))
    o.append(text(696, 196, "DJ BOOTH", 9, PURPLE, "middle", "bold"))
    if not handout:
        o.append(text(696, 209, "Sister Static", 8, MUTED, "middle"))
    o.append(rect(498, 300, 52, 64, "#2a2030", GOLD, 1.2, rx=3))
    o.append(text(524, 330, "bar", 8.4, GOLD, "middle", "bold", rotate=-90))
    o.append(rect(804, 216, 40, 54, "#2a2030", GOLD, 1.2, rx=3))
    o.append(text(824, 243, "bar", 8.4, GOLD, "middle", "bold", rotate=-90))
    o.append(rect(798, 300, 46, 40, "#2a1838", PURPLE, 1.2, rx=3))
    o.append(text(821, 324, "chill", 8.2, PURPLE, "middle"))
    o.append(rect(610, 380, 60, 16, "#2a1838", PURPLE, 1.2, rx=3))
    o.append(text(640, 392, "breaker", 7.6, MUTED, "middle"))
    o.append(small_tag(678, 222, "Moxie · Lace", PINK, "middle"))
    o.append(line(824, 156, 824, 200, GREEN, 1.2, 0.7, dash="3 3"))
    o.append(text(760, 398, "roof stairs ↑ E5", 8.4, GREEN, "end"))

    # ---- B3 The Pit
    o.append(circle(1075, 272, 70, "#30180f", ORANGE, 2.2))
    o.append(circle(1075, 272, 56, "none", "#8a4a20", 1.2))
    o.append(text(1075, 276, "CAGE", 11, "#ffd0b0", "middle", "bold"))
    o.append(rect(904, 172, 96, 30, "#30180f", ORANGE, 1.2, rx=3))
    o.append(text(952, 191, "betting", 8.6, ORANGE, "middle"))
    o.append(rect(1176, 172, 72, 30, "#30180f", ORANGE, 1.2, rx=3))
    o.append(text(1212, 191, "bar", 8.6, ORANGE, "middle"))
    o.append(rect(1140, 344, 100, 38, "#30180f", ORANGE, 1.2, rx=3))
    o.append(text(1190, 360, "locker room", 8.2, ORANGE, "middle"))
    o.append(text(1190, 373, "back office" if handout else "Rook's office", 8, MUTED, "middle"))
    o.append(small_tag(1075, 372, "Rook · door boss", ORANGE, "middle"))

    # ---- B4 Garage Lift
    for i in range(4):
        o.append(line(1312 + i * 92, 150, 1340 + i * 92, 396, "#3a4a5e", 1.6, 0.7, dash="8 6"))
    for i, (cxx, cyy) in enumerate([(1340, 220), (1450, 300), (1360, 340), (1560, 230), (1470, 180)]):
        o.append(rect(cxx, cyy, 64, 32, "#1c2a36", STEEL, 1.2, rx=6))
        o.append(text(cxx + 32, cyy + 20, "car", 8, STEEL, "middle"))
    o.append(rect(1636, 318, 62, 40, "#1c2a36", GREEN, 1.6, rx=3))
    o.append(text(1667, 343, "LIFT", 9.6, GREEN, "middle", "bold"))
    o.append(small_tag(1667, 380, "Kilowatt Brask", ORANGE, "middle"))

    # ---- B5 Canal Dock
    for i in range(5):
        o.append(line(84, 540 + i * 32, 426, 540 + i * 32, "#1d4a63", 1.2, 0.8, dash="14 10"))
    o.append(text(255, 520, "canal water · shock grates", 9, CYAN, "middle"))
    o.append(f'<ellipse cx="236" cy="628" rx="62" ry="20" fill="#1c2a36" stroke="#ffd25a" stroke-width="1.6"/>')
    o.append(text(236, 632, "skiff" if handout else "Toll's skiff", 8.8, GOLD, "middle", "bold"))
    o.append(rect(92, 588, 70, 42, "#16242e", CYAN, 1.2, rx=3))
    o.append(text(127, 607, "boat", 8.4, CYAN, "middle"))
    o.append(text(127, 620, "lockers", 8.4, CYAN, "middle"))
    o.append(rect(340, 520, 84, 34, "#16242e", CYAN, 1.2, rx=3))
    o.append(text(382, 541, "sluice gate", 8.2, CYAN, "middle"))

    # ---- B6 Neon Arcade Market
    for i in range(4):
        o.append(rect(498 + i * 84, 470, 70, 44, "#2a2210", GOLD, 1.2, rx=3))
        o.append(text(533 + i * 84, 497, "stall", 8.6, GOLD, "middle"))
    o.append(rect(498, 540, 150, 46, "#2a1838", PURPLE, 1.4, rx=3))
    o.append(text(573, 560, "ripperdoc chair", 8.6, PURPLE, "middle", "bold"))
    if not handout:
        o.append(text(573, 574, "Splice", 8.4, MUTED, "middle"))
    o.append(rect(668, 540, 150, 46, "#2a2210", GOLD, 1.4, rx=3))
    o.append(text(743, 560, "fence stall", 8.6, GOLD, "middle", "bold"))
    if not handout:
        o.append(text(743, 574, "Old Cass", 8.4, MUTED, "middle"))
    o.append(rect(498, 620, 150, 40, "#1c2a36", STEEL, 1.2, rx=3))
    o.append(text(573, 645, "lockers MKT", 8.6, STEEL, "middle"))
    o.append(rect(676, 620, 142, 40, "#2a2210", GOLD, 1.2, rx=3))
    o.append(text(747, 645, "noodle counters", 8.4, GOLD, "middle"))

    # ---- B7 Hotel Velvet (Jackal HQ)
    o.append(rect(1300, 452, 398, 24, "#3a1838", PINK, 1, rx=3))
    o.append(text(1499, 468, "VELVET JACKALS TERRITORY — HQ", 9, PINK, "middle", "bold"))
    o.append(rect(904, 506, 140, 56, "#2a1838", PINK, 1.4, rx=3))
    o.append(text(974, 530, "LOBBY", 9.4, "#ffd0e4", "middle", "bold"))
    o.append(text(974, 546, "front desk" if handout else "Tally's office →", 8.2, MUTED, "middle"))
    o.append(rect(1058, 506, 104, 56, "#2a1838", GOLD, 1.4, rx=3))
    o.append(text(1110, 528, "OFFICE", 9, GOLD, "middle", "bold"))
    o.append(text(1110, 542, "cash box" if handout else "Vault Key", 8.2, GOLD, "middle"))
    o.append(rect(1186, 500, 58, 62, "#2a1838", PINK, 1.4, rx=3))
    o.append(text(1215, 526, "LIFT", 9, PINK, "middle", "bold"))
    o.append(text(1215, 540, "to pent.", 7.8, MUTED, "middle"))
    o.append(rect(904, 600, 110, 34, "#2a2030", GOLD, 1.2, rx=3))
    o.append(text(959, 622, "hotel bar", 8.6, GOLD, "middle"))
    o.append(rect(904, 650, 340, 44, "#2a1838", PINK, 1.2, rx=3))
    o.append(text(1074, 670, "TOP FLOOR" if handout else "PENTHOUSE FLOOR — Vanta Six", 9.6, PINK, "middle", "bold"))
    if not handout:
        o.append(text(1074, 684, "safe · Vale's recorder · Signet", 8.2, MUTED, "middle"))
    o.append(small_tag(1074, 494, "2 enforcers guard the lift", ORANGE, "middle"))

    # ---- B8 Bone Alley Tenements
    for i in range(5):
        for j in range(3):
            o.append(rect(1316 + i * 76, 480 + j * 58, 66, 48, "#20202c", "#5a6478", 1.2, rx=2))
    o.append(text(1500, 700, "bunks · chop shop · laundry" if handout else "bunks · chop shop · laundry chute (P7)", 8.8, MUTED, "middle"))
    o.append(small_tag(1560, 472, "Nyx's roofs", ORANGE, "middle"))
    o.append(small_tag(1360, 620, "Gutter Saint", ORANGE, "middle"))

    # ---- B9 Subway Stair
    for i in range(2):
        o.append(line(84, 800 + i * 14, 426, 800 + i * 14, STEEL, 1.4, 0.6, dash="10 6"))
    o.append(rect(84, 880, 150, 52, "#16242e", CYAN, 1.4, rx=3))
    o.append(text(159, 902, "STAIR LANDING", 8.8, GREEN, "middle", "bold"))
    o.append(text(159, 918, "exfil E4", 8.4, GREEN, "middle"))
    o.append(text(300, 990, "tracks", 8.6, MUTED, "middle"))

    # ---- B10 Cannery / Locker Row (+ hidden vault, GM only)
    for j in range(2):
        for i in range(5):
            o.append(rect(498 + i * 26, 848 + j * 38, 20, 30, "#28303a", STEEL, 1, rx=2))
    o.append(text(560, 836, "locker row", 8.4, STEEL, "middle"))
    o.append(rect(644, 772, 190, 40, "#28303a", STEEL, 1.2, rx=3))
    o.append(text(739, 797, "loading bay" if handout else "loading bay → P8 tunnel", 8.6, STEEL, "middle"))
    o.append(rect(498, 920, 64, 46, "#1c2a36", CYAN, 1.2, rx=3))
    o.append(text(530, 940, "cold", 7.8, CYAN, "middle"))
    o.append(text(530, 952, "room", 7.8, CYAN, "middle"))
    if not handout:
        o.append(rect(640, 926, 200, 80, "#0f2a22", GREEN, 2, rx=5))
        o.append(text(740, 950, "VAULT ROOM", 11, GREEN, "middle", "bold"))
        o.append(text(740, 968, "hidden · 3 locks", 8.6, GREEN, "middle"))
        o.append(text(740, 984, "Crown of the Mile", 8.4, MUTED, "middle"))
        o.append(text(740, 997, "chute → E2 canal", 8.2, MUTED, "middle"))
    o.append(small_tag(800, 836, "Deacon Pale · Gate Code", ORANGE, "middle"))

    # ---- B11 Bassment rave cave + Static Lane yard
    o.append(circle(1075, 880, 82, "#3a1438", PURPLE, 2))
    o.append(circle(1075, 880, 62, "none", "#6a3a9a", 1.2))
    o.append(text(1075, 884, "CAVE FLOOR", 10, "#e0d0ff", "middle", "bold"))
    o.append(rect(904, 800, 74, 26, "#2a2030", GOLD, 1.2, rx=3))
    o.append(text(941, 817, "cave bar", 8.4, GOLD, "middle"))
    o.append(rect(1166, 956, 92, 44, "#2a1838", PURPLE, 1.2, rx=3))
    o.append(text(1212, 975, "cloakroom", 8.2, PURPLE, "middle"))
    o.append(text(1212, 988, "generator", 8, MUTED, "middle"))
    o.append(small_tag(1075, 962, "Mama Ocho · neutral", GOLD, "middle"))
    for i in range(3):
        o.append(rect(1330 + i * 118, 800, 96, 52, "#28303a", STEEL, 1.2, rx=3))
        o.append(text(1378 + i * 118, 830, "container", 8.2, STEEL, "middle"))
    o.append(text(1490, 930, "STATIC LANE YARD — cover maze", 9.4, MUTED, "middle", "bold"))
    for i in range(2):
        o.append(line(1330, 890 + i * 26, 1680, 890 + i * 26, "#2a3646", 1.4, 0.9, dash="6 6"))

    # ---- exfil badges
    for code, block, (bx, by), name in EXFILS:
        o.append(rect(bx - 8, by - 8, 68, 62, "#0c2a20", GREEN, 1, rx=7, opacity=0.35))
        o.append(exfil_badge(bx, by, code, name))

    # ---- cut-through markers (GM only; hidden passages are not on the handout)
    if not handout:
        for code, cx, cy, _gm in CUTS:
            o.append(pmark(cx, cy, code))

    # ---- the hidden vault tunnel (GM only)
    if not handout:
        o.append(polyline([(840, 950), (870, 950), (870, 420), (700, 420), (700, 404)],
                          GREEN, 2.2, dash="7 5", opacity=0.9))
        o.append(rect(547, 402, 146, 34, "#0c1218", GREEN, 1, rx=4, opacity=0.92))
        o.append(text(620, 416, "vault tunnel (hidden)", 8.2, GREEN, "middle", "bold"))
        o.append(text(620, 428, "Cannery → Club Halcyon", 7.6, MUTED, "middle"))

    # ---- bottom banner
    if handout:
        o.append(rect(40, 1050, 1720, 92, "#0c1218", "#2a4a3a", 2, rx=8))
        o.append(text(60, 1076, "EXFILS ARE BY CHOICE — all five are open from 23:00.", 13, GREEN, weight="bold"))
        o.append(text(60, 1098, "E1 Skyrail Station (B1) · E2 Canal Dock (B5) · E3 Garage Lift (B4) · E4 Subway Stair (B9) · E5 Rooftop Pad (Club Halcyon roof, B2)",
                      10.5, TEXT))
        o.append(text(60, 1120, "Stand in an exfil zone for 10 seconds to leave with everything you carry. Any squad, any exfil, any time. The rave runs until 04:00.",
                      10.5, MUTED))
        o.append("</svg>")
        return "\n".join(o)

    # ---- GM panels (y 1050 .. 1520)
    px = [(40, 560), (624, 590), (1238, 522)]

    # Panel 1: exfils
    x0, w0 = px[0]
    o.append(rect(x0, 1050, w0, 212, PANEL, "#2a4a3a", 1.6, rx=8))
    o.append(text(x0 + 16, 1076, "FIVE EXFILS — LEAVE WHEN YOU CHOOSE", 13, GREEN, weight="bold"))
    ex_rows = [
        ("E1", "Skyrail Station (B1)", "north platform · 10 s"),
        ("E2", "Canal Dock (B5)", "Toll's skiff · 10 s"),
        ("E3", "Garage Lift (B4)", "freight lift · 10 s · +1 alarm"),
        ("E4", "Subway Stair (B9)", "stair landing · 10 s"),
        ("E5", "Rooftop Pad (B2 roof)", "stairs behind the DJ booth · 10 s"),
    ]
    for i, (code, name, rule) in enumerate(ex_rows):
        yy = 1102 + i * 24
        o.append(rect(x0 + 16, yy - 13, 34, 18, "#0c2a20", GREEN, 1.2, rx=3))
        o.append(text(x0 + 33, yy, code, 9.4, GREEN, "middle", "bold"))
        o.append(text(x0 + 60, yy, name, 10.2, TEXT, weight="bold"))
        o.append(text(x0 + 60, yy + 12, rule, 8.8, MUTED))
    o.append(text(x0 + 16, 1246, "All 5 open from 23:00. No exfil is locked. Any squad, any loot.", 9.4, GREEN))

    # Panel 2: endings
    x0, w0 = px[1]
    o.append(rect(x0, 1050, w0, 212, PANEL, "#4a2a3a", 1.6, rx=8))
    o.append(text(x0 + 16, 1076, "THE FOUR ENDINGS", 13, GOLD, weight="bold"))
    end_rows = [
        ("1", "TOTAL WIPE", "Kill all 12 named Jackals, then reach any exfil.", PINK),
        ("2", "DITCH", "Leave through any exfil at any time by choice. Keep your loot.", GREEN),
        ("3", "FAIL", "Squad wiped, or clock at 04:00, or alarm meter at 5.", RED),
        ("4", "LOOT ROOM", "Unlock the Vault Room (3 locks), carry the Crown out.", CYAN),
    ]
    for i, (num, name, rule, col) in enumerate(end_rows):
        yy = 1104 + i * 36
        o.append(circle(x0 + 30, yy - 4, 11, "#120c14", col, 1.6))
        o.append(text(x0 + 30, yy, num, 10.5, col, "middle", "bold"))
        o.append(text(x0 + 50, yy - 2, name, 11.5, col, "start", "bold"))
        o.append(text(x0 + 50, yy + 12, rule, 9.2, TEXT))
    o.append(text(x0 + 16, 1250, "Loot Room stacks with Total Wipe ('Crown Wipe').", 9.2, MUTED))

    # Panel 3: vault room
    x0, w0 = px[2]
    o.append(rect(x0, 1050, w0, 212, PANEL, "#1f4a3a", 1.6, rx=8))
    o.append(text(x0 + 16, 1076, "THE VAULT ROOM — 3 LOCKS", 13, GREEN, weight="bold"))
    vrows = [
        ("LOCK 1", "Vault Key — Tally Vane, Hotel Velvet office", GOLD),
        ("LOCK 2", "Gate Code — Deacon Pale, Cannery lockers", GOLD),
        ("LOCK 3", "Rave Override — Sister Static, DJ booth (or 3 breakers)", GOLD),
    ]
    for i, (lab, txt, col) in enumerate(vrows):
        yy = 1104 + i * 34
        o.append(text(x0 + 16, yy, lab, 9.6, col, weight="bold"))
        o.append(text(x0 + 76, yy, txt, 9.4, TEXT))
    o.append(text(x0 + 16, 1206, "Door opens 20 s, alarm +2. Inside: Crown of the Mile (8,000", 9.2, TEXT))
    o.append(text(x0 + 16, 1220, "chits) + 4 crates + a one-way chute to the Canal Dock (E2).", 9.2, TEXT))
    o.append(text(x0 + 16, 1246, "Hidden tunnel from the Cannery basement (P8), marked by a cyan ear.", 8.8, GREEN))

    # Panel 4: raid flow, alarms, alleys
    x0, w0 = px[0]
    y0 = 1276
    o.append(rect(x0, y0, w0, 240, PANEL, EDGE, 1.6, rx=8))
    o.append(text(x0 + 16, y0 + 24, "RAID FLOW & ALLEY HAZARDS", 12.5, CYAN, weight="bold"))
    flow = [
        "• 23:00 drop-in (beat 0) → 04:00 shutdown (beat 9). 10 beats.",
        "• Alarm meter 0–5: +1 spotted, +2 Vault door, at 5 = LOCKDOWN (FAIL).",
        "• Rat Run: spike strips, Hush vent, Pup's look-outs (P1, P9).",
        "• Bone Alley: proximity mine, Gutter Saint, Nyx's sight line (P5, P6).",
        "• Static Lane: wanted-scanner cameras feed the alarm (P2, P4).",
        "• Hush Street: open ground, no cover. Velvet Row: steam vents.",
        "• Rave: strobe and bass mask gunfire; ranged −2 inside the rave.",
        "• Cut-throughs P1–P9 skip a street and a checkpoint. P8 is hidden.",
    ]
    for i, s in enumerate(flow):
        o.append(text(x0 + 16, y0 + 48 + i * 24, s, 9.6, TEXT))

    # Panel 5: the Velvet Jackals (12 named)
    x0, w0 = px[1]
    o.append(rect(x0, y0, w0, 240, PANEL, "#4a2a3a", 1.6, rx=8))
    o.append(text(x0 + 16, y0 + 24, "THE VELVET JACKALS — 12 NAMED (down all 12 = TOTAL WIPE)", 12, PINK, weight="bold"))
    for i, (name, post) in enumerate(JACKALS):
        colx = x0 + 16 + (i // 6) * 290
        yy = y0 + 50 + (i % 6) * 31
        o.append(circle(colx + 5, yy - 4, 4, PINK))
        o.append(text(colx + 16, yy, name, 10, "#ffd0e4", weight="bold"))
        o.append(text(colx + 16, yy + 12, post, 8.4, MUTED))
    o.append(text(x0 + 16, y0 + 233, "Each drops a Jackal-ear tag. Earn tags → reach an exfil.", 8.8, PINK))

    # Panel 6: legend + saved elements
    x0, w0 = px[2]
    o.append(rect(x0, y0, w0, 240, PANEL, EDGE, 1.6, rx=8))
    o.append(text(x0 + 16, y0 + 24, "LEGEND", 12.5, GOLD, weight="bold"))
    ly = y0 + 44
    o.append(rect(x0 + 16, ly, 20, 14, "#12202b", CYAN, 1.4, rx=2)); o.append(text(x0 + 44, ly + 12, "station / dock / subway", 9, TEXT))
    o.append(rect(x0 + 216, ly, 20, 14, "#2a1130", PINK, 1.4, rx=2)); o.append(text(x0 + 244, ly + 12, "club / rave venue", 9, TEXT))
    o.append(rect(x0 + 16, ly + 22, 20, 14, "#2a1812", ORANGE, 1.4, rx=2)); o.append(text(x0 + 44, ly + 34, "fight club / gang post", 9, TEXT))
    o.append(rect(x0 + 216, ly + 22, 20, 14, "#1c1c24", "#8a94a6", 1.4, rx=2)); o.append(text(x0 + 244, ly + 34, "tenements (warren)", 9, TEXT))
    o.append(rect(x0 + 16, ly + 44, 20, 14, "#0c2a20", GREEN, 1.4, rx=2)); o.append(text(x0 + 44, ly + 56, "exfil E1–E5 (all open)", 9, GREEN))
    o.append(circle(x0 + 226, ly + 51, 8, "#1c1408", GOLD, 1.4)); o.append(text(x0 + 244, ly + 56, "cut-through P1–P9", 9, GOLD))
    o.append(rect(x0 + 16, ly + 66, 20, 14, "#0f2a22", GREEN, 1.4, rx=2, dash="3 2")); o.append(text(x0 + 44, ly + 78, "hidden vault + tunnel (GM)", 9, GREEN))
    o.append(line(x0 + 222, ly + 73, x0 + 236, ly + 73, PINK, 3)); o.append(text(x0 + 244, ly + 78, "territory edge", 9, PINK))
    o.append(text(x0 + 16, ly + 102, "SAVED FROM THE REQUEST: PvPvE looter shooter (2–6 squads) ·", 9.2, GOLD))
    o.append(text(x0 + 16, ly + 116, "large labyrinthine cyberpunk club district · rival gang and its", 9.2, GOLD))
    o.append(text(x0 + 16, ly + 130, "territory · raves and night scene · 4 endings · exfils by choice.", 9.2, GOLD))
    o.append(text(x0 + 16, ly + 152, "Runbook: runbook_club_district.md (offline, no website).", 9, MUTED))
    o.append(text(x0 + 16, ly + 166, "Save all 22 results in saved_items/NightshadeMile/", 9, MUTED))

    o.append("</svg>")
    return "\n".join(o)


def build_text(handout: bool = False) -> str:
    L = ["NIGHTSHADE MILE — CLUB DISTRICT RAID MAP" + (" (PLAYER HANDOUT)" if handout else " (GM)"), ""]
    if not handout:
        L += ["A large labyrinthine cyberpunk club district: 9 blocks, 6 venues, 3 alleys,",
              "2 streets, 9 cut-throughs, 5 exfils and the hidden Vault Room.", ""]
    L += ["BLOCKS", "-" * 52]
    for code, (_, _, _, _, _, _, title, sub, _) in BLOCKS.items():
        L.append(f"  {title} — {sub}")
    L += ["", "EXFILS (all open from 23:00; exfils are by choice)", "-" * 52]
    for code, block, _, name in EXFILS:
        L.append(f"  {code}  {name} ({block})")
    L.append("  Rule: stand in an exfil zone for 10 s to leave with what you carry.")
    if not handout:
        L += ["", "CUT-THROUGHS", "-" * 52,
              "  P1 Skyrail Station (B1) <-> Rat Run",
              "  P2 Club Halcyon kitchen (B2) <-> Static Lane",
              "  P3 The Pit back office (B3) <-> Hush Street",
              "  P4 Garage Lift (B4) <-> Static Lane",
              "  P5 Neon Arcade Market (B6) <-> Hotel Velvet service door (B7)",
              "  P6 Hotel Velvet service stair (B7) <-> Bone Alley (B8)",
              "  P7 Bone Alley Tenements (B8) <-> Hush Street / Velvet Row",
              "  P8 Cannery basement (B9) <-> Vault Room (HIDDEN)",
              "  P9 Subway Stair (B9) <-> Rat Run",
              "", "STREETS AND ALLEYS (hazards: see district_club_district.md)", "-" * 52,
              "  Rat Run      — north-south, west column; spike strips, Hush vent",
              "  Bone Alley   — north-south, middle; mine at the checkpoint",
              "  Static Lane  — north-south, east; wanted-scanner cameras",
              "  Hush Street  — east-west, between rows 1 and 2; open ground",
              "  Velvet Row   — east-west, between rows 2 and 3; steam vents",
              "", "THE VAULT ROOM (hidden, GM)", "-" * 52,
              "  Under Club Halcyon (B2). Tunnel from the Cannery basement (B10/P8).",
              "  Locks: 1 Vault Key (Tally Vane) · 2 Gate Code (Deacon Pale) ·",
              "         3 Rave Override (Sister Static) or 3 breaker boxes.",
              "  Inside: Crown of the Mile (8,000 chits) + crates V2-V5 + chute to E2.",
              "", "ENDINGS", "-" * 52,
              "  1 TOTAL WIPE — kill all 12 named Jackals, then reach any exfil.",
              "  2 DITCH      — leave through any exfil at any time by choice.",
              "  3 FAIL       — squad wiped, 04:00 shutdown, or alarm meter at 5.",
              "  4 LOOT ROOM  — open the Vault Room, exfil with the Crown.",
              "", "THE VELVET JACKALS — 12 NAMED (down all 12 = TOTAL WIPE)", "-" * 52]
        for name, post in JACKALS:
            L.append(f"  {name} — {post}")
        L += ["", "GM PACK: district_club_district.md · vault_club_district.md · endings_club_district.md",
              "         night_club_district.md · stats_club_district.md · opening_scene_club_district.md"]
    else:
        L += ["", "EXFILS ARE BY CHOICE — all five are open from 23:00.",
              "Stand in an exfil zone for 10 seconds to leave with everything you carry.",
              "Any squad, any exfil, any time. The rave runs until 04:00."]
    L.append("")
    return "\n".join(L)


def main() -> None:
    out = Path("nightshade_mile")
    out.mkdir(exist_ok=True)
    (out / "map_club_district.svg").write_text(build_svg(False), encoding="utf-8")
    (out / "map_club_district.txt").write_text(build_text(False), encoding="utf-8")
    (out / "map_club_district_handout.svg").write_text(build_svg(True), encoding="utf-8")
    (out / "map_club_district_handout.txt").write_text(build_text(True), encoding="utf-8")
    for f in ("map_club_district.svg", "map_club_district.txt",
              "map_club_district_handout.svg", "map_club_district_handout.txt"):
        print(f"Wrote nightshade_mile/{f}")


if __name__ == "__main__":
    main()
