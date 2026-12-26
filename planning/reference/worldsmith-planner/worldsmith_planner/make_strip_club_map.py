"""Render a top-down floor plan map for Tiddy Mountain strip club.

Writes map_strip_club.svg and map_strip_club.txt in the project root.

Layout saved on the map:
  - Entrance Foyer (hall): entrance doors, security desk, coat check, waiting seats
  - Grand Stage Hall (very large room A): main stage + runway + poles, DJ booth,
    long Main Bar with bar stools, tables with chairs, banquette booths
  - Velvet Lounge (very large room B): second stage, oval Velvet Bar with stools,
    tables with seats, banquette booths
  - Central Hall joining the foyer and both big rooms
  - Back-of-House Staff Hall with back exit
  - 15 small rooms: 4 Private VIP Rooms, Champagne Room, Dressing Room,
    Manager's Office, 3 Private Dance Booths, Stockroom, Kitchen/Bar-back,
    Staff Break Room, First Aid Room, Security/CCTV Room
  - Restroom Hall with 4 restrooms: Men's, Women's, All-Gender, Staff
"""

from __future__ import annotations

import html
from pathlib import Path

W, H = 1600, 1780
HANDOUT = False  # when True: no staff name tags, no roster panel, no hall wing

BG = "#0e0810"
EDGE = "#5a4a5a"
GOLD = "#ffd25a"
PINK = "#ff5a8a"
PURPLE = "#c8a0ff"
CYAN = "#6ac8ff"
TEXT = "#ece4f4"
MUTED = "#a89ab8"

FILL_A = "#241019"
FILL_B = "#1c1228"
FILL_HALL = "#181822"
FILL_SMALL = "#1f1724"
FILL_REST = "#0f2029"
FILL_STAGE = "#301428"
FILL_BAR = "#2a2030"
FILL_TABLE = "#3a2030"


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


def ellipse(cx, cy, rx, ry, fill="none", stroke=None, sw=1, opacity=1.0):
    s = f'<ellipse cx="{cx}" cy="{cy}" rx="{rx}" ry="{ry}" fill="{fill}"'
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


def text(x, y, s, size=12, fill=TEXT, anchor="start", weight="normal", opacity=1.0):
    op = f' opacity="{opacity}"' if opacity != 1.0 else ""
    return (
        f'<text x="{x}" y="{y}" font-size="{size}" fill="{fill}" '
        f'text-anchor="{anchor}" font-weight="{weight}"{op}>{esc(s)}</text>'
    )


ROLE_COL = {
    "owner": GOLD,
    "bar": GOLD,
    "server": "#ff9fc0",
    "dancer": PINK,
    "security": CYAN,
    "host": "#ffe08a",
    "dj": PURPLE,
}


# Named staff posts: (name, panel line, role colour key).
POSTS = [
    ("Donnie Draco", "Donnie Draco — owner, office", "owner"),
    ("Vesper", "Vesper — head bar, Main Bar", "bar"),
    ("Cassis", "Cassis — Main Bar", "bar"),
    ("Marnie", "Marnie — Velvet Bar", "bar"),
    ("Cherry", "Cherry — server, Stage Hall", "server"),
    ("Pippa", "Pippa — server, Velvet Lounge", "server"),
    ("Vex", "Vex — DJ booth (male)", "dj"),
    ("Neon", "Neon — stage mgr + dressing", "dj"),
    ("Hilde", "Hilde — head, Security/CCTV", "security"),
    ("Greta", "Greta — bouncer, Stage Hall", "security"),
    ("Onyx", "Onyx — bouncer, VIPs + BOH", "security"),
    ("Bruno", "Bruno — front door (outside)", "security"),
    ("Otis", "Otis — back exit (outside)", "security"),
    ("Penny", "Penny — coat check, foyer", "host"),
    ("Sable", "Sable — VIP 1, 2, Champagne", "host"),
    ("Sapphire", "Sapphire — Main Stage (lead)", "dancer"),
    ("Cherry Noir", "Cherry Noir — Stage Hall", "dancer"),
    ("Lola Lumen", "Lola Lumen — Velvet Lounge", "dancer"),
    ("Ivy Volt", "Ivy Volt — runway", "dancer"),
    ("Dahlia Dusk", "Dahlia Dusk — Stage 2", "dancer"),
    ("Ruby Static", "Ruby Static — booths, VIP 3, 4", "dancer"),
]

POST_TEXT = [
    ("Donnie Draco", "owner (human male, rifle dealer) — Manager's Office"),
    ("Vesper", "head bartender (robot) — Main Bar, Grand Stage Hall"),
    ("Cassis", "bartender (robot) — Main Bar, Grand Stage Hall"),
    ("Marnie", "bartender (robot) — oval Velvet Bar, Velvet Lounge"),
    ("Cherry", "cocktail server (robot) — Grand Stage Hall floor"),
    ("Pippa", "cocktail server (robot) — Velvet Lounge floor"),
    ("Vex", "DJ (human male) — DJ booth, lights and sound for both big halls"),
    ("Neon", "stage manager (robot) — Main Stage, runway, Stage 2 and Dressing Room"),
    ("Hilde", "head of security (robot) — Security/CCTV room"),
    ("Greta", "inside bouncer (robot) — Grand Stage Hall floor"),
    ("Onyx", "inside bouncer (robot) — VIP rooms and back-of-house staff hall"),
    ("Bruno", "door bouncer (human male, outside) — front entrance door with the entrance foyer"),
    ("Otis", "door bouncer (human male, outside) — back exit of the back-of-house staff hall"),
    ("Penny", "coat check (robot) — Entrance Foyer coat check"),
    ("Sable", "VIP host (dancer) — host podium, VIP Rooms 1 and 2, Champagne Room"),
    ("Sapphire", "lead dancer — Main Stage, Grand Stage Hall"),
    ("Cherry Noir", "dancer — Grand Stage Hall"),
    ("Lola Lumen", "dancer — Velvet Lounge floor"),
    ("Ivy Volt", "dancer — runway, Grand Stage Hall"),
    ("Dahlia Dusk", "dancer — Stage 2, Velvet Lounge"),
    ("Ruby Static", "dancer — Private Dance Booths 1, 2, 3 and VIP Rooms 3 and 4"),
]


def tag(x, y, s, role="security", size=8.8, anchor="middle"):
    """Cyan-style name tag chip: marks which named staff member is posted here."""
    if HANDOUT:
        return ""
    col = ROLE_COL.get(role, CYAN)
    w = len(s) * size * 0.6 + 10
    if anchor == "middle":
        x0 = x - w / 2
    elif anchor == "end":
        x0 = x - w + 5
    else:
        x0 = x - 5
    return (
        rect(round(x0, 1), round(y - size - 2, 1), round(w, 1), round(size + 6, 1),
             "#0c1218", col, 1.1, rx=3, opacity=0.94)
        + text(x, y, s, size, col, anchor, "bold")
    )


# ---------------------------------------------------------------- symbols
def table(cx, cy, r=12, n=4, seats="#ffcf6a"):
    o = [circle(cx, cy, r, FILL_TABLE, GOLD, 1.4)]
    import math
    for i in range(n):
        ang = math.radians(-90 + i * 360 / n + 45)
        sx = cx + (r + 13) * math.cos(ang)
        sy = cy + (r + 13) * math.sin(ang)
        o.append(circle(round(sx, 1), round(sy, 1), 4.6, seats, None, 0))
    return "".join(o)


def booth(cx, cy, w=56, h=34):
    """Banquette booth: padded back, table, two seats."""
    x0, y0 = cx - w / 2, cy - h / 2
    o = [
        rect(x0, y0, w, 8, "#5a2a3a", PINK, 1, rx=3),
        rect(x0 + 6, y0 + 14, w - 12, h - 20, FILL_TABLE, GOLD, 1.2, rx=3),
        circle(x0 + 10, y0 + 29, 4.2, "#ffcf6a"),
        circle(x0 + w - 10, y0 + 29, 4.2, "#ffcf6a"),
    ]
    return "".join(o)


def vbar(x, y, w, h, n_stools=9):
    """Vertical bar counter with back bar and stools on the right."""
    o = [
        rect(x - 9, y, 7, h, "#3a1a2a", GOLD, 1, rx=2),
        rect(x, y, w, h, FILL_BAR, GOLD, 2, rx=4),
        line(x + w / 2, y + 8, x + w / 2, y + h - 8, "#6a4a5a", 1, dash="4 4"),
    ]
    step = (h - 30) / (n_stools - 1)
    for i in range(n_stools):
        o.append(circle(x + w + 16, y + 12 + i * step, 5.6, "#ffcf6a", GOLD, 1))
    return "".join(o)


def hbar(x, y, w, h, n_stools=6):
    """Horizontal bar counter with back bar above and stools below."""
    o = [
        rect(x, y - 9, w, 7, "#3a1a2a", GOLD, 1, rx=2),
        rect(x, y, w, h, FILL_BAR, GOLD, 2, rx=4),
    ]
    step = (w - 30) / (n_stools - 1)
    for i in range(n_stools):
        o.append(circle(x + 12 + i * step, y + h + 15, 5.6, "#ffcf6a", GOLD, 1))
    return "".join(o)


def door(cx, cy, horizontal=True):
    if horizontal:
        return rect(cx - 14, cy - 3, 28, 6, GOLD, None, 0, rx=2)
    return rect(cx - 3, cy - 14, 6, 28, GOLD, None, 0, rx=2)


def room(x, y, w, h, fill, stroke, title, sub=None, size=12, tcol=TEXT, sub2=None):
    o = [rect(x, y, w, h, fill, stroke, 2.6, rx=4)]
    lines = 1 + (1 if sub else 0) + (1 if sub2 else 0)
    ty = y + 20 if h > 90 else y + 17
    o.append(text(x + w / 2, ty, title, size, tcol, "middle", "bold"))
    if sub:
        o.append(text(x + w / 2, ty + 15, sub, 10, MUTED, "middle"))
    if sub2:
        o.append(text(x + w / 2, ty + 29, sub2, 10, MUTED, "middle"))
    return "".join(o)


def restroom(x, y, w, h, title, stalls=3):
    o = [rect(x, y, w, h, FILL_REST, CYAN, 2.4, rx=4)]
    o.append(text(x + w / 2, y + 19, title, 11.5, CYAN, "middle", "bold"))
    # stalls along the top wall
    sw_ = (w - 20) / stalls
    for i in range(stalls):
        sx = x + 10 + i * sw_
        o.append(rect(sx + 3, y + 28, sw_ - 8, 34, "#162e3a", "#3a7a9a", 1.2, rx=2))
        o.append(circle(sx + sw_ / 2, y + 46, 6, "#0c2a36", CYAN, 1.2))
    # sinks along the bottom wall
    for i in range(2):
        sx = x + w * (0.32 + 0.36 * i)
        o.append(rect(sx - 14, y + h - 24, 28, 14, "#162e3a", CYAN, 1.2, rx=4))
        o.append(circle(sx, y + h - 17, 3, CYAN))
    return "".join(o)


def build_svg(handout: bool = False) -> str:
    global HANDOUT
    HANDOUT = handout
    canvas_h = 1130 if handout else H
    o = []
    o.append(
        f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{canvas_h}" '
        f'viewBox="0 0 {W} {canvas_h}" font-family="monospace">'
    )
    o.append(rect(0, 0, W, canvas_h, BG))
    if handout:
        o.append(text(60, 52, "TIDDY MOUNTAIN — FLOOR PLAN (PLAYER HANDOUT)", 24, GOLD, weight="bold"))
        o.append(text(60, 72, "main floor · 2 very large rooms · 15 small rooms · 4 halls · 4 restrooms",
                      12, MUTED))
    else:
        o.append(text(60, 52, "TIDDY MOUNTAIN — STRIP CLUB FLOOR PLAN", 24, GOLD, weight="bold"))
        o.append(text(60, 72, "main floor + dead-end hall wing · 2 very large rooms · 15 small rooms · 6 halls · 4 restrooms",
                      12, MUTED))

    # outer building shell
    o.append(rect(60, 80, 1480, 965, "#0b060c", EDGE, 4, rx=6))

    # ------------------------------------------------ ROOM A: Grand Stage Hall
    ax, ay, aw, ah = 380, 100, 670, 500
    o.append(rect(ax, ay, aw, ah, FILL_A, PINK, 3, rx=5))
    o.append(text(ax + aw / 2, ay + 22, "GRAND STAGE HALL — VERY LARGE ROOM A", 15, PINK, "middle", "bold"))
    o.append(text(ax + aw / 2, ay + 38, "main stage + runway · main bar · tables · booths · DJ booth", 10.5, MUTED, "middle"))

    # main stage + runway
    o.append(rect(560, 150, 310, 90, FILL_STAGE, PINK, 2.4, rx=6))
    o.append(text(715, 174, "MAIN STAGE", 13, "#ffd0dd", "middle", "bold"))
    for px in (640, 715, 790):
        o.append(circle(px, 204, 5, "#ffd25a", PINK, 1.5))
        o.append(line(px, 192, px, 216, "#ffd25a", 1.5))
    o.append(tag(715, 234, "SAPPHIRE (lead) · CHERRY NOIR", "dancer"))
    o.append(tag(552, 191, "NEON (stage mgr)", "dj", 8.4, "end"))
    o.append(rect(678, 240, 74, 164, FILL_STAGE, PINK, 2.2, rx=4))
    o.append(text(715, 310, "RUNWAY", 11, "#ffd0dd", "middle", "bold"))
    o.append(tag(715, 290, "IVY VOLT", "dancer", 8.4))
    o.append(circle(715, 268, 5, "#ffd25a", PINK, 1.5))
    o.append(circle(715, 388, 5, "#ffd25a", PINK, 1.5))
    # stage rails along the runway
    for ry in (270, 300, 330, 360):
        o.append(circle(668, ry, 3.4, "#ffcf6a"))
        o.append(circle(762, ry, 3.4, "#ffcf6a"))
    # DJ booth
    o.append(rect(890, 120, 128, 58, "#2a1830", PURPLE, 2, rx=5))
    o.append(text(954, 143, "DJ BOOTH" if HANDOUT else "DJ BOOTH (VEX)", 11, PURPLE, "middle", "bold"))
    o.append(text(954, 160, "lights · sound", 9.5, MUTED, "middle"))
    # main bar (vertical, left wall)
    o.append(vbar(402, 240, 34, 280, 9))
    o.append(text(419, 534, "MAIN BAR", 11, GOLD, "middle", "bold"))
    o.append(tag(389, 552, "VESPER (head) · CASSIS", "bar", 8.4, "start"))
    # banquette booths along the right wall
    for by in (250, 330, 410, 490):
        o.append(booth(1012, by))
    # tables
    for tx, ty, n in [
        (500, 250, 4), (500, 340, 4), (500, 430, 4),
        (570, 530, 4), (660, 480, 4), (770, 500, 4), (860, 560, 4),
        (820, 320, 4), (880, 400, 4), (940, 330, 4), (930, 230, 4),
    ]:
        o.append(table(tx, ty, 12, n))
    o.append(tag(950, 576, "GRETA (bouncer)", "security"))
    # service door to central hall
    o.append(door(715, 600))
    o.append(text(715, 592, "to Central Hall", 9, MUTED, "middle"))

    # ------------------------------------------------ ROOM B: Velvet Lounge
    bx, by, bw, bh = 1070, 100, 430, 500
    o.append(rect(bx, by, bw, bh, FILL_B, PURPLE, 3, rx=5))
    o.append(text(bx + bw / 2, by + 22, "VELVET LOUNGE — VERY LARGE ROOM B", 14, PURPLE, "middle", "bold"))
    o.append(text(bx + bw / 2, by + 38, "second stage · oval Velvet Bar · tables · wall booths", 10.5, MUTED, "middle"))
    # second stage (round)
    o.append(circle(1285, 212, 54, FILL_STAGE, PURPLE, 2.4))
    o.append(circle(1285, 212, 41, "none", "#6a4a8a", 1.2))
    o.append(text(1285, 168, "STAGE 2", 11, "#e0d0ff", "middle", "bold"))
    o.append(tag(1285, 189, "DAHLIA DUSK", "dancer", 8.4))
    o.append(circle(1285, 212, 5, GOLD, PURPLE, 1.5))
    o.append(rect(1269, 266, 32, 44, FILL_STAGE, PURPLE, 2, rx=4))
    o.append(circle(1285, 288, 4.5, GOLD, PURPLE, 1.5))
    # oval bar -> rounded rect bar with two stool rows
    o.append(rect(1125, 392, 320, 54, FILL_BAR, GOLD, 2.4, rx=26))
    o.append(rect(1140, 402, 290, 34, "none", "#6a4a5a", 1.2, rx=16, dash="5 5"))
    o.append(text(1285, 425, "VELVET BAR (OVAL)", 11.5, GOLD, "middle", "bold"))
    o.append(tag(1148, 412, "MARNIE (bar)", "bar", 8.4, "start"))
    for i in range(6):
        sx = 1170 + i * 46
        o.append(circle(sx, 379, 5.4, "#ffcf6a", GOLD, 1))
        o.append(circle(sx, 459, 5.4, "#ffcf6a", GOLD, 1))
    # tables
    for tx, ty, n in [(1125, 300, 4), (1180, 505, 4), (1285, 340, 4), (1440, 300, 4), (1435, 500, 4)]:
        o.append(table(tx, ty, 12, n))
    o.append(tag(1185, 262, "LOLA LUMEN", "dancer"))
    o.append(tag(1285, 529, "PIPPA (server)", "server"))
    # banquette booths along the bottom wall
    for cx in (1110, 1300, 1415):
        o.append(booth(cx, 566))
    o.append(door(1285, 600))
    o.append(text(1285, 592, "to Central Hall", 9, MUTED, "middle"))

    # ------------------------------------------------ Foyer (entrance hall)
    fx, fy, fw, fh = 80, 100, 280, 500
    o.append(rect(fx, fy, fw, fh, FILL_HALL, "#9a9ab8", 3, rx=5))
    o.append(text(fx + fw / 2, fy + 22, "ENTRANCE FOYER", 14, "#d8d8f0", "middle", "bold"))
    o.append(text(fx + fw / 2, fy + 38, "hall · doors, security, coat check, waiting seats", 10, MUTED, "middle"))
    # main entrance (double doors on top wall)
    o.append(rect(fx + fw / 2 - 44, fy - 8, 88, 10, GOLD, None, 0, rx=2))
    o.append(text(fx + fw / 2, fy - 12, "MAIN ENTRANCE", 10, GOLD, "middle", "bold"))
    # security desk
    o.append(rect(100, 140, 96, 40, "#2a2030", CYAN, 2, rx=4))
    o.append(text(148, 158, "SECURITY", 10, CYAN, "middle", "bold"))
    o.append(text(148, 172, "DESK / SCAN", 9, MUTED, "middle"))
    o.append(tag(148, 207, "BRUNO — door (outside)", "security", 8.2))
    # coat check
    o.append(rect(270, 140, 74, 52, "#2a2030", GOLD, 2, rx=4))
    o.append(text(307, 162, "COAT", 10, GOLD, "middle", "bold"))
    o.append(text(307, 177, "CHECK", 10, GOLD, "middle", "bold"))
    o.append(tag(307, 207, "PENNY (coat check)", "host", 8.2))
    # podium
    o.append(circle(225, 260, 11, "#2a2030", GOLD, 1.8))
    o.append(text(225, 290, "host podium", 9.5, MUTED, "middle"))
    o.append(tag(225, 311, "SABLE (VIP host)", "host"))
    # waiting benches + seats
    for ry in (480, 512):
        o.append(rect(100, ry, 236, 14, "#3a2a3a", "#9a9ab8", 1.4, rx=5))
        for i in range(8):
            o.append(circle(116 + i * 29, ry + 24, 5.2, "#ffcf6a", GOLD, 1))
    o.append(text(218, 562, "WAITING SEATS", 10, MUTED, "middle"))
    o.append(text(220, 420, "open floor / queue", 10, MUTED, "middle"))
    o.append(text(220, 442, "male door bouncers: outside only", 9.5, GOLD, "middle"))
    o.append(door(220, 600))
    o.append(text(220, 592, "to Central Hall", 9, MUTED, "middle"))

    # ------------------------------------------------ Central Hall
    o.append(rect(80, 620, 1420, 72, FILL_HALL, "#9a9ab8", 2.8, rx=4))
    o.append(text(790, 650, "CENTRAL HALL", 14, "#d8d8f0", "middle", "bold"))
    o.append(text(790, 668, "long corridor joining the Foyer, Grand Stage Hall and Velvet Lounge to the small rooms and Restroom Hall",
                  10, MUTED, "middle"))
    # arrows
    o.append(text(160, 660, "◀ FOYER", 10, "#9a9ab8", "middle"))
    o.append(text(1415, 660, "STAIRS ▼ to HALL WING", 10, GOLD, "middle"))

    # ------------------------------------------------ small rooms, row 1
    row1 = [
        (80, 712, 140, 148, "VIP ROOM 1", "table + seats", PINK),
        (230, 712, 140, 148, "VIP ROOM 2", "table + seats", PINK),
        (380, 712, 140, 148, "VIP ROOM 3", "table + seats", PINK),
        (530, 712, 140, 148, "VIP ROOM 4", "table + seats", PINK),
        (680, 712, 130, 148, "CHAMPAGNE ROOM", "VIP table + service", GOLD),
        (820, 712, 170, 148, "DRESSING ROOM", "vanities · lockers", PURPLE),
        (1000, 712, 160, 148, "MANAGER'S OFFICE", "Donnie Draco · desk · safe", GOLD),
    ]
    for x, y, w, h, title, sub, col in row1:
        if HANDOUT and title == "MANAGER'S OFFICE":
            sub = "desk · safe"
        o.append(room(x, y, w, h, FILL_SMALL, "#b48a5a", title, sub, 10.5, col))
        o.append(door(x + w / 2, 712))
    # contents for row 1 + the assigned VIP host / dancer
    for cx, who, role in [(150, "SABLE", "host"), (300, "SABLE", "host"),
                          (450, "RUBY STATIC", "dancer"), (600, "RUBY STATIC", "dancer")]:
        o.append(table(cx, 790, 11, 4))
        o.append(rect(cx - 44, 830, 88, 8, "#5a2a3a", PINK, 1, rx=3))
        o.append(tag(cx, 852, who, role, 8.4))
    # champagne room
    o.append(table(745, 790, 12, 4))
    o.append(rect(700, 834, 90, 8, "#5a2a3a", GOLD, 1, rx=3))
    o.append(circle(745, 780, 4, "#bfefff", CYAN, 1))
    o.append(tag(745, 854, "SABLE (host)", "host", 8.4))
    # dressing room
    for i in range(3):
        o.append(rect(836 + i * 50, 766, 36, 34, "#2a2030", PURPLE, 1.4, rx=3))
        o.append(circle(854 + i * 50, 783, 8, "#120a10", PURPLE, 1))
    o.append(rect(836, 814, 134, 12, "#3a2a3a", PURPLE, 1.2, rx=3))
    o.append(text(904, 838, "racks + mirrors", 9.5, MUTED, "middle"))
    o.append(tag(904, 854, "NEON (stage mgr)", "dj", 8.4))
    # manager office
    o.append(rect(1030, 762, 96, 34, "#2a2030", GOLD, 1.6, rx=3))
    o.append(circle(1078, 814, 9, "#120a10", GOLD, 1.4))
    o.append(rect(1128, 820, 28, 30, "#2a2030", GOLD, 1.4, rx=3))
    o.append(text(1142, 862, "safe", 9, MUTED, "middle"))

    # ------------------------------------------------ BOH staff hall
    o.append(rect(80, 868, 1085, 30, FILL_HALL, "#9a9ab8", 2.4, rx=3))
    o.append(text(622, 888, "BACK-OF-HOUSE STAFF HALL  (back exit ◀ at west end)", 10.5, "#d8d8f0", "middle", "bold"))
    o.append(tag(250, 888, "OTIS — back exit (outside)", "security", 8.2, "start"))
    o.append(tag(800, 888, "ONYX (BOH bouncer)", "security", 8.2, "start"))
    o.append(rect(60, 871, 18, 24, GOLD, None, 0, rx=2))
    # doors from central hall / to rooms
    o.append(door(150, 868))
    o.append(door(1100, 868))
    # connector to restroom hall
    o.append(rect(1160, 852, 30, 44, FILL_HALL, "#9a9ab8", 2, rx=3))
    o.append(text(1175, 846, "link", 8.5, MUTED, "middle"))

    # ------------------------------------------------ small rooms, row 2
    row2 = [
        (80, 906, 105, 134, "DANCE BOOTH 1", "seat + table", PINK),
        (195, 906, 105, 134, "DANCE BOOTH 2", "seat + table", PINK),
        (310, 906, 105, 134, "DANCE BOOTH 3", "seat + table", PINK),
        (425, 906, 155, 134, "STOCKROOM", "bar storage · shelves", GOLD),
        (590, 906, 155, 134, "KITCHEN / BAR-BACK", "back bar · sink", GOLD),
        (755, 906, 145, 134, "STAFF BREAK ROOM", "table + seats", PURPLE),
        (910, 906, 125, 134, "FIRST AID ROOM", "cot · cabinet", CYAN),
        (1045, 906, 115, 134, "SECURITY / CCTV", "monitors", CYAN),
    ]
    for x, y, w, h, title, sub, col in row2:
        o.append(room(x, y, w, h, FILL_SMALL, "#b48a5a", title, sub, 10, col))
        o.append(door(x + w / 2, 906))
    # dance booths contents + the dancer who works them
    for cx in (132, 247, 362):
        o.append(rect(cx - 36, 948, 72, 8, "#5a2a3a", PINK, 1, rx=3))
        o.append(table(cx, 985, 9, 2))
        o.append(tag(cx, 1026, "RUBY STATIC", "dancer", 8.4))
    # stockroom shelves
    for i in range(4):
        o.append(rect(438 + i * 34, 962, 24, 44, "#2a2030", GOLD, 1.2, rx=2))
    # kitchen: back bar, counter, sink, pass
    o.append(rect(602, 952, 130, 14, FILL_BAR, GOLD, 1.4, rx=3))
    o.append(text(667, 963, "BACK BAR", 8.5, GOLD, "middle"))
    o.append(rect(602, 980, 130, 12, "#2a2030", GOLD, 1.2, rx=3))
    o.append(rect(602, 1004, 56, 16, "#162e3a", CYAN, 1.2, rx=3))
    o.append(text(630, 1016, "sink", 8.5, CYAN, "middle"))
    # staff break room
    o.append(table(827, 978, 12, 4))
    # first aid
    o.append(rect(926, 962, 26, 54, "#2a2030", CYAN, 1.4, rx=8))
    o.append(text(939, 994, "cot", 8.5, MUTED, "middle"))
    o.append(rect(984, 952, 24, 18, "#2a2030", CYAN, 1.2, rx=2))
    # security / cctv monitors
    for i in range(3):
        o.append(rect(1055 + i * 28, 948, 22, 16, "#162e3a", CYAN, 1.2, rx=2))
    o.append(rect(1060, 978, 86, 16, "#2a2030", CYAN, 1.2, rx=2))
    o.append(text(1102, 990, "console", 8.5, MUTED, "middle"))
    o.append(tag(1102, 1024, "HILDE (head)", "security", 8.4))

    # ------------------------------------------------ Restroom Hall + 4 restrooms
    o.append(rect(1180, 712, 320, 328, FILL_HALL, "#9a9ab8", 2.4, rx=4))
    # internal hall cross (fill background of the block then rooms drawn on top)
    o.append(rect(1312, 730, 46, 292, "#23232f", "#9a9ab8", 2, rx=3))
    o.append(rect(1198, 850, 284, 40, "#23232f", "#9a9ab8", 2, rx=3))
    o.append(text(1335, 874, "RESTROOM HALL", 9.5, "#d8d8f0", "middle", "bold"))
    o.append(restroom(1188, 720, 112, 122, "MEN'S", 2))
    o.append(restroom(1370, 720, 122, 122, "WOMEN'S", 2))
    o.append(restroom(1188, 900, 112, 132, "ALL-GENDER", 2))
    o.append(restroom(1370, 900, 122, 132, "STAFF", 2))
    # opening from central hall
    o.append(door(1335, 712))
    o.append(text(1335, 704, "from Central Hall", 9, MUTED, "middle"))

    if handout:
        # Player handout: main floor only. No staff names, no roster, no hall wing.
        o.append(rect(40, 1062, 1520, 52, "#120c14", "#3a2a3a", 2, rx=8))
        o.append(text(60, 1084, "PLAYER HANDOUT — main floor only. Staff names and the lower Dead-End Hall Wing are left off.",
                      11.5, GOLD, weight="bold"))
        o.append(text(60, 1102, "The stairs at the east end of Central Hall lead down to a lower level (see the GM map).",
                      10, MUTED))
        o.append("</svg>")
        return "\n".join(o)

    # ------------------------------------------------ DEAD-END HALL WING (lower level)
    o.append(rect(60, 1060, 1480, 490, "#0d0a12", "#5a4a5a", 3, rx=6))
    o.append(text(80, 1092, "DEAD-END HALL WING — long halls, locked doors, dead ends", 16, GOLD, weight="bold"))
    o.append(text(80, 1112, "every door along the halls is locked from the hall side; staff sometimes open a door from the inside (the other side) and step into the hall",
                  10.5, MUTED))

    # stairs down from Central Hall
    o.append(rect(90, 1130, 240, 52, FILL_HALL, "#9a9ab8", 2, rx=4))
    o.append(text(210, 1152, "STAIRS ▲ to CENTRAL HALL", 11, "#d8d8f0", "middle", "bold"))
    o.append(text(210, 1170, "the only way in from the main floor", 9.5, MUTED, "middle"))
    o.append(rect(190, 1180, 40, 32, FILL_HALL, "#9a9ab8", 2, rx=2))

    def locked_door(cx, cy, horizontal=True):
        if horizontal:
            return (rect(cx - 11, cy - 4, 22, 8, "#6a4a22", GOLD, 1.4, rx=2)
                    + circle(cx, cy, 3.2, "#120c14", GOLD, 1.1))
        return (rect(cx - 4, cy - 11, 8, 22, "#6a4a22", GOLD, 1.4, rx=2)
                + circle(cx, cy, 3.2, "#120c14", GOLD, 1.1))

    # Hall 1: long horizontal dead-end hall
    o.append(rect(100, 1210, 940, 65, "#23232f", "#b0b0c8", 2.6, rx=4))
    o.append(text(610, 1247, "HALL 1 — LONG HALL", 12, "#e8e8ff", "middle", "bold"))
    o.append(rect(1038, 1208, 8, 69, GOLD, None, 0, rx=2))
    o.append(text(1030, 1227, "DEAD END ▶", 9.5, PINK, "end", "bold"))
    hall1_top = [275, 312, 505, 560, 745, 790, 930]
    hall1_bottom = [150, 255, 300, 405, 620, 665, 835, 880, 1000]
    for cx in hall1_top:
        o.append(locked_door(cx, 1210, True))
    for cx in hall1_bottom:
        o.append(locked_door(cx, 1275, True))

    # Hall 2: long vertical branch off Hall 1, dead-ends at the bottom
    o.append(rect(470, 1275, 60, 245, "#23232f", "#b0b0c8", 2.6, rx=4))
    o.append('<text x="500" y="1330" font-size="12" fill="#e8e8ff" text-anchor="middle" '
             'font-weight="bold" transform="rotate(90 500 1330)">HALL 2 — LONG BRANCH</text>')
    o.append(rect(470, 1516, 60, 8, GOLD, None, 0, rx=2))
    o.append(text(558, 1500, "DEAD END ▼", 9.5, PINK, "start", "bold"))
    hall2_left = [1320, 1372, 1440]
    hall2_right = [1300, 1410, 1470]
    for cy in hall2_left:
        o.append(locked_door(470, cy, False))
    for cy in hall2_right:
        o.append(locked_door(530, cy, False))

    # staff entering from the far side of a locked door (example at Hall 1 top door, x=790)
    o.append(line(790, 1182, 790, 1240, CYAN, 2.4))
    o.append('<polygon points="790,1250 782,1234 798,1234" fill="#6ac8ff"/>')
    o.append(text(806, 1192, "example: staff open this door from the inside → step into the hall", 9.5, CYAN))

    # how the halls work (info box, lower-left of wing)
    o.append(rect(90, 1320, 358, 168, "#15101a", "#3a2a3a", 1.6, rx=6))
    o.append(text(104, 1344, "HOW THE HALLS WORK", 11.5, GOLD, weight="bold"))
    hall_notes = [
        "• Hall 1 runs long to the east wall and dead-ends.",
        "• Hall 2 branches south from Hall 1 and dead-ends.",
        "• Doors sit at irregular gaps on both walls.",
        "• 22 doors: all locked from the hall side (no exit).",
        "• Staff can open a door from the inside (far side)",
        "  and step into the hall; that is the only way through.",
        "• Behind the doors: 22 back rooms (see back_rooms_strip_club.md).",
        "• Dead-end corners make good hiding or ambush spots.",
    ]
    for i, s in enumerate(hall_notes):
        o.append(text(104, 1366 + i * 15, s, 9.5, TEXT))

    # door behaviour cross-section (lower-right of wing)
    o.append(rect(600, 1320, 610, 168, "#15101a", "#3a2a3a", 1.6, rx=6))
    o.append(text(614, 1344, "DOOR BEHAVIOUR — CROSS-SECTION", 11.5, GOLD, weight="bold"))
    o.append(rect(614, 1360, 220, 92, "#23232f", "#b0b0c8", 2, rx=4))
    o.append(text(724, 1414, "HALL", 12, "#e8e8ff", "middle", "bold"))
    o.append(text(724, 1432, "(locked side)", 9.5, MUTED, "middle"))
    o.append(rect(834, 1360, 14, 92, "#6a5a6a", GOLD, 1))
    o.append(rect(832, 1388, 18, 36, "#6a4a22", GOLD, 1.8, rx=2))
    o.append(circle(841, 1406, 3.4, "#120c14", GOLD, 1.1))
    o.append(rect(860, 1360, 170, 92, FILL_SMALL, "#b48a5a", 2, rx=4))
    o.append(text(945, 1396, "BACK ROOM", 11, "#ffcf6a", "middle", "bold"))
    o.append(text(945, 1414, "far side · staff", 9.5, MUTED, "middle"))
    o.append(line(878, 1424, 620, 1424, CYAN, 2.2))
    o.append('<polygon points="610,1424 626,1416 626,1432" fill="#6ac8ff"/>')
    o.append(text(724, 1378, "staff open from inside", 9, CYAN, "middle"))
    o.append(text(614, 1472, "• Room side (far side): staff open the door and step into the hall.", 9.5, CYAN))
    o.append(text(614, 1488, "• Hall side: always locked — no way from the hall into the room.", 9.5, PINK))
    o.append(text(614, 1504, "• Halls end in dead ends: no other exit from the wing.", 9.5, TEXT))

    # staff roster (lower-right of wing) — where each named person is posted
    o.append(rect(1222, 1320, 308, 182, "#15101a", "#3a2a3a", 1.6, rx=6))
    o.append(text(1236, 1344, "STAFF ROSTER — WHERE EACH PERSON IS POSTED", 10.5, GOLD, weight="bold"))
    for i, (_, row, role) in enumerate(POSTS[:11]):
        o.append(text(1236, 1364 + i * 12.5, row, 8.2, ROLE_COL[role], weight="bold"))
    for i, (_, row, role) in enumerate(POSTS[11:]):
        o.append(text(1390, 1364 + i * 12.5, row, 8.2, ROLE_COL[role], weight="bold"))

    # ------------------------------------------------ footer: legend + saved elements
    o.append(rect(40, 1580, 1520, 180, "#120c14", "#3a2a3a", 2, rx=8))
    o.append(text(60, 1606, "LEGEND", 13, GOLD, weight="bold"))
    lx, ly = 60, 1624
    o.append(rect(lx, ly, 20, 16, FILL_A, PINK, 2))
    o.append(text(lx + 28, ly + 13, "very large room", 10.5, TEXT))
    o.append(rect(lx + 170, ly, 20, 16, FILL_SMALL, "#b48a5a", 2))
    o.append(text(lx + 198, ly + 13, "small room", 10.5, TEXT))
    o.append(rect(lx + 310, ly, 20, 16, FILL_HALL, "#9a9ab8", 2))
    o.append(text(lx + 338, ly + 13, "hall", 10.5, TEXT))
    o.append(rect(lx + 410, ly, 20, 16, FILL_REST, CYAN, 2))
    o.append(text(lx + 438, ly + 13, "restroom", 10.5, TEXT))
    o.append(rect(lx + 530, ly, 20, 16, FILL_BAR, GOLD, 2))
    o.append(text(lx + 558, ly + 13, "bar", 10.5, TEXT))
    o.append(circle(lx + 622, ly + 8, 7, FILL_TABLE, GOLD, 1.4))
    o.append(circle(lx + 640, ly + 8, 3.6, "#ffcf6a"))
    o.append(text(lx + 652, ly + 13, "table + seats", 10.5, TEXT))
    o.append(rect(lx + 790, ly, 20, 12, "#5a2a3a", PINK, 1))
    o.append(text(lx + 818, ly + 13, "banquette booth", 10.5, TEXT))
    o.append(rect(lx + 950, ly - 2, 16, 6, GOLD, None, 0, rx=2))
    o.append(text(lx + 974, ly + 13, "door / opening", 10.5, TEXT))
    o.append(rect(lx + 1110, ly - 2, 16, 6, "#6a4a22", GOLD, 1.4, rx=2))
    o.append(circle(lx + 1118, ly + 1, 2.6, "#120c14", GOLD, 1))
    o.append(text(lx + 1134, ly + 13, "locked door (hall side)", 10.5, TEXT))
    o.append(rect(lx + 1300, ly - 3, 46, 15, "#0c1218", CYAN, 1.1, rx=3, opacity=0.94))
    o.append(text(lx + 1323, ly + 8, "NAME", 8, CYAN, "middle", "bold"))
    o.append(text(lx + 1352, ly + 13, "named staff post", 10.5, TEXT))

    o.append(text(60, 1658, "STAFF CAST: almost all staff are robotic females or human female dancers (usually with minor cybernetic implants). Men on staff: owner DONNIE DRACO (rifle dealer), male DJ VEX, and male door bouncers who mostly work outside the club.",
                  10.5, "#ffcf6a", weight="bold"))
    o.append(text(60, 1680, "SAVED FROM THE REQUEST", 13, PINK, weight="bold"))
    left = [
        "• 2 VERY LARGE ROOMS: A Grand Stage Hall · B Velvet Lounge",
        "• BARS: Main Bar (Hall A) · oval Velvet Bar (Lounge) · Back Bar (Kitchen)",
        "• TABLES + SEATS: 21 tables + chairs · 21 bar stools · 7 banquette booths + foyer seats",
        "• 15 SMALL ROOMS: 4 VIP Rooms · Champagne · 3 Dance Booths · Dressing · Manager's Office",
        "• 4 RESTROOMS: Men's · Women's · All-Gender · Staff (stalls + sinks)",
    ]
    for i, s in enumerate(left):
        o.append(text(60, 1698 + i * 14, s, 10.5, TEXT))
    right = [
        "• SMALL ROOMS (cont.): Security/CCTV · Stockroom · Kitchen/Bar-back · Staff Break · First Aid",
        "• 4 MAIN HALLS: Entrance Foyer · Central Hall · Back-of-House Staff Hall · Restroom Hall",
        "• 2 DEAD-END HALLS (lower wing): Hall 1 (long, east dead end) · Hall 2 (south dead end)",
        "• LOCKED DOORS: 22 doors at irregular gaps, locked from the hall side; staff open from inside",
        "• Also: Main Stage + runway · Stage 2 · DJ booth · safe · CCTV · coat check · stairs",
    ]
    for i, s in enumerate(right):
        o.append(text(775, 1698 + i * 14, s, 10, TEXT))

    o.append("</svg>")
    return "\n".join(o)


def build_handout_text() -> str:
    return "\n".join([
        "TIDDY MOUNTAIN — player handout floor plan (top-down)",
        "",
        "This sheet shows the main floor only. Staff names are not shown.",
        "The lower Dead-End Hall Wing is not shown: stairs at the east end of",
        "Central Hall lead down to a lower level that the map does not show.",
        "",
        "VERY LARGE ROOMS (2):",
        "  A  Grand Stage Hall — main stage, runway, DJ booth, long Main Bar with",
        "     9 stools, 11 tables with chairs, 4 banquette booths.",
        "  B  Velvet Lounge — Stage 2, oval Velvet Bar with 12 stools, 5 tables,",
        "     3 banquette booths.",
        "",
        "HALLS (4): Entrance Foyer (main doors, security desk, coat check, host podium,",
        "  waiting seats) · Central Hall · Back-of-House Staff Hall (back exit at the west",
        "  end) · Restroom Hall (cross-shaped).",
        "",
        "SMALL ROOMS (15): VIP Rooms 1-4, Champagne Room, Dressing Room, Manager's Office,",
        "  Private Dance Booths 1-3, Stockroom, Kitchen/Bar-back, Staff Break Room,",
        "  First Aid Room, Security/CCTV room.",
        "",
        "RESTROOMS (4): Men's, Women's, All-Gender, Staff.",
        "",
        "GM note: this is map_strip_club.svg with all staff name tags, the staff roster",
        "panel and the Dead-End Hall Wing removed.",
    ])


def build_text() -> str:
    return "\n".join([
        "TIDDY MOUNTAIN — strip club floor plan (top-down)",
        "",
        "VERY LARGE ROOMS (2):",
        "  A  Grand Stage Hall — main stage + runway + poles, DJ booth, long Main Bar",
        "     with 9 bar stools, 11 tables with chairs, 4 banquette booths, stage rail.",
        "  B  Velvet Lounge — Stage 2 (round), oval Velvet Bar with 12 stools,",
        "     5 tables with seats, 3 banquette booths.",
        "",
        "MAIN-FLOOR HALLS (4):",
        "  - Entrance Foyer: main double doors, security desk, coat check, host podium, waiting seats",
        "  - Central Hall: joins Foyer, Grand Stage Hall, Velvet Lounge, small rooms, Restroom Hall;",
        "    stairs at the east end lead down to the Dead-End Hall Wing",
        "  - Back-of-House Staff Hall: staff access, back exit at west end, link to Restroom Hall",
        "  - Restroom Hall: cross-shaped corridor serving the 4 restrooms",
        "",
        "DEAD-END HALL WING (2 long halls, reached by stairs from Central Hall):",
        "  - Hall 1: long hall running east, dead-ends at the east wall. 16 locked doors",
        "    (7 on the top wall, 9 on the bottom wall) at irregular intervals.",
        "  - Hall 2: long branch running south off Hall 1, dead-ends at the bottom.",
        "    6 locked doors (3 on each wall) at irregular intervals.",
        "  - Every hall door is locked from the hall side, so nobody exits the hall",
        "    through them. Staff can open a door from the inside (the other side) and",
        "    step into the hall; that is the only way through the doors.",
                    "  - Behind the doors: 22 back rooms, keyed A1-A7, B1-B9, C1-C3, D1-D3",
        "    (see back_rooms_strip_club.md for contents, inside handles and keys).",
        "",
        "SMALL ROOMS (15):",
        "  Row 1: VIP Room 1, VIP Room 2, VIP Room 3, VIP Room 4, Champagne Room,",
        "         Dressing Room (vanities, lockers, racks), Manager's Office (desk, safe)",
        "  Row 2: Private Dance Booth 1, 2, 3, Stockroom (bar storage shelves),",
        "         Kitchen / Bar-back (back bar, sink), Staff Break Room, First Aid Room,",
        "         Security / CCTV room (monitors, console)",
        "",
        "RESTROOMS (4):",
        "  Men's, Women's, All-Gender, Staff — each with stalls and sinks.",
        "",
        "STAFF CAST:",
                "  - Almost all staff are robotic females (bars, servers, coat check, inside security)",
        "    or human female dancers, usually with minor cybernetic implants.",
        "  - The men on staff are owner Donnie Draco (strip club owner and high-powered",
        "    rifle dealer; manager's office), DJ Vex (human male; DJ booth), and male door",
        "    bouncers Bruno and Otis, who mostly work outside the club at the front door,",
        "    curb, parking and back exit and seldom go on the floor.",
        "  - Named cast: head bartender Vesper; bartenders Cassis and Marnie; servers Cherry",
        "    and Pippa; stage manager Neon; head of security Hilde; inside bouncers Greta",
        "    and Onyx; coat check Penny; VIP host Sable; dancers Sapphire (lead), Cherry Noir,",
        "    Lola Lumen, Ivy Volt, Dahlia Dusk and Ruby Static.",
        "",
        "STAFF POSTS (name tags on the map — where each named person works):",
        *[f"  - {name}: {post}" for name, post in POST_TEXT],
        "",
        "The SVG footer repeats the saved-elements checklist. Plan: tiddy_mountains/plan_strip_club.json;",
        "runbook: tiddy_mountains/runbook_strip_club.md.",
    ])


def main() -> None:
    Path("tiddy_mountains").mkdir(exist_ok=True)
    svg = Path("tiddy_mountains/map_strip_club.svg")
    txt = Path("tiddy_mountains/map_strip_club.txt")
    svg.write_text(build_svg(), encoding="utf-8")
    txt.write_text(build_text(), encoding="utf-8")
    print(f"Wrote {svg} ({svg.stat().st_size} bytes)")
    print(f"Wrote {txt} ({txt.stat().st_size} bytes)")
    hsvg = Path("tiddy_mountains/map_strip_club_handout.svg")
    htxt = Path("tiddy_mountains/map_strip_club_handout.txt")
    hsvg.write_text(build_svg(handout=True), encoding="utf-8")
    htxt.write_text(build_handout_text(), encoding="utf-8")
    print(f"Wrote {hsvg} ({hsvg.stat().st_size} bytes)")
    print(f"Wrote {htxt} ({htxt.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
