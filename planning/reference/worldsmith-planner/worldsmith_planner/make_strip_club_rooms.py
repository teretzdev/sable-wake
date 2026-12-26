"""Render the furniture-level sheet for the two very large rooms of Tiddy Mountain.

Writes tiddy_mountains/map_strip_club_rooms.svg and map_strip_club_rooms.txt.
Sheet 2 of the map set:
  Panel A  Grand Stage Hall (Room A): stage, runway, DJ booth, Main Bar (9 stools),
           11 numbered tables, 4 numbered banquette booths, doors.
  Panel B  Velvet Lounge (Room B): Stage 2, oval Velvet Bar (12 stools),
           5 numbered tables, 3 numbered banquette booths, doors.
Numbers on the sheet match the key in the right-hand column and the TXT file.
"""

from __future__ import annotations

from pathlib import Path

from .make_strip_club_map import (
    BG, EDGE, GOLD, PINK, PURPLE, CYAN, TEXT, MUTED,
    FILL_A, FILL_B, FILL_HALL, FILL_STAGE, FILL_BAR, FILL_TABLE,
    rect, circle, line, text, door, booth, table,
)

W, H = 1600, 1720
SCALE = 1.448  # 670x500 -> ~970x724

# ---------------------------------------------------------------- furniture data
# (code, cx, cy, note)
HALL_A_TABLES = [
    ("T1", 500, 250, "west side, beside the Main Bar, 4 chairs"),
    ("T2", 500, 340, "west side, beside the Main Bar, 4 chairs"),
    ("T3", 500, 430, "west side, beside the Main Bar, 4 chairs"),
    ("T4", 570, 530, "south-west, near the service door, 4 chairs"),
    ("T5", 660, 480, "south-centre, foot of the runway, 4 chairs"),
    ("T6", 770, 500, "south-centre, foot of the runway, 4 chairs"),
    ("T7", 860, 560, "south-east corner, 4 chairs"),
    ("T8", 820, 320, "centre-east, faces the stage, 4 chairs"),
    ("T9", 880, 400, "centre-east, faces the stage, 4 chairs"),
    ("T10", 940, 330, "north-east, beside the DJ booth, 4 chairs"),
    ("T11", 930, 230, "north-east, beside the DJ booth, 4 chairs"),
]
HALL_A_BOOTHS = [
    ("B1", 1012, 250, "east wall, top, 2 seats"),
    ("B2", 1012, 330, "east wall, 2 seats"),
    ("B3", 1012, 410, "east wall, 2 seats"),
    ("B4", 1012, 490, "east wall, bottom, 2 seats"),
]
# Hall A bar stools: x=452, y=252 + i*31.25
HALL_A_STOOLS = [(f"S{i + 1}", 452, round(252 + i * 31.25, 1)) for i in range(9)]

LOUNGE_TABLES = [
    ("L1", 1125, 300, "north-west, near Stage 2, 4 seats"),
    ("L2", 1180, 505, "south-west, near the door, 4 seats"),
    ("L3", 1285, 340, "centre, 4 seats"),
    ("L4", 1440, 300, "north-east, 4 seats"),
    ("L5", 1435, 500, "south-east, 4 seats"),
]
LOUNGE_BOOTHS = [
    ("LB1", 1110, 566, "bottom wall, left, 2 seats"),
    ("LB2", 1300, 566, "bottom wall, centre, 2 seats"),
    ("LB3", 1415, 566, "bottom wall, right, 2 seats"),
]
LOUNGE_STOOLS = (
    [(f"S{i + 1}", 1170 + i * 46, 379, "top row") for i in range(6)]
    + [(f"S{i + 7}", 1170 + i * 46, 459, "bottom row") for i in range(6)]
)


# ---------------------------------------------------------------- panels
def panel_a() -> str:
    """Grand Stage Hall in original map coordinates, drawn inside a scaled group."""
    o = [rect(380, 100, 670, 500, FILL_A, PINK, 2.2, rx=5)]
    o.append(text(715, 124, "GRAND STAGE HALL — FURNITURE", 11.5, PINK, "middle", "bold"))
    o.append(text(715, 140, "seating and fixtures · numbers match the key", 7.6, MUTED, "middle"))
    # main stage
    o.append(rect(560, 150, 310, 90, FILL_STAGE, PINK, 1.8, rx=6))
    o.append(text(715, 174, "MAIN STAGE", 9, "#ffd0dd", "middle", "bold"))
    for px in (640, 715, 790):
        o.append(circle(px, 204, 4, "#ffd25a", PINK, 1.2))
        o.append(line(px, 192, px, 216, "#ffd25a", 1.2))
    o.append(text(715, 228, "3 poles · lip at y=240", 6.8, MUTED, "middle"))
    # runway
    o.append(rect(678, 240, 74, 164, FILL_STAGE, PINK, 1.6, rx=4))
    o.append(text(715, 300, "RUNWAY", 8, "#ffd0dd", "middle", "bold"))
    o.append(text(715, 312, "2 poles", 6.6, MUTED, "middle"))
    o.append(circle(715, 268, 4, "#ffd25a", PINK, 1.2))
    o.append(circle(715, 388, 4, "#ffd25a", PINK, 1.2))
    for ry in (270, 300, 330, 360):
        o.append(circle(659, ry, 2.8, "#ffcf6a"))
        o.append(circle(771, ry, 2.8, "#ffcf6a"))
    o.append(text(634, 250, "rail", 6.2, MUTED, "end"))
    o.append(text(796, 250, "rail", 6.2, MUTED, "start"))
    # DJ booth
    o.append(rect(890, 120, 128, 58, "#2a1830", PURPLE, 1.6, rx=5))
    o.append(text(954, 143, "DJ BOOTH", 8, PURPLE, "middle", "bold"))
    o.append(text(954, 162, "faces the runway", 6.6, MUTED, "middle"))
    # main bar
    o.append(rect(393, 240, 7, 280, "#3a1a2a", GOLD, 0.9, rx=2))
    o.append(rect(402, 240, 34, 280, FILL_BAR, GOLD, 1.5, rx=4))
    o.append(line(419, 248, 419, 512, "#6a4a5a", 0.9, dash="4 4"))
    o.append(text(419, 534, "MAIN BAR", 7.6, GOLD, "middle", "bold"))
    # service door
    o.append(door(715, 600))
    o.append(text(715, 590, "to Central Hall", 6.8, MUTED, "middle"))
    # booths
    for code, cx, cy, _ in HALL_A_BOOTHS:
        o.append(booth(cx, cy))
        o.append(text(cx, cy + 3, code, 6.2, GOLD, "middle", "bold"))
    # tables
    for code, cx, cy, _ in HALL_A_TABLES:
        o.append(table(cx, cy, 12, 4))
        o.append(text(cx, cy + 3.4, code, 7.4, GOLD, "middle", "bold"))
    # stools
    for code, sx, sy in HALL_A_STOOLS:
        o.append(circle(sx, sy, 5.6, "#ffcf6a", GOLD, 1))
        o.append(text(sx + 9, sy + 2.4, code, 6.4, TEXT, "start", "bold"))
    return "".join(o)


def panel_b() -> str:
    """Velvet Lounge in original map coordinates, drawn inside a scaled group."""
    o = [rect(1070, 100, 430, 500, FILL_B, PURPLE, 2.2, rx=5)]
    o.append(text(1285, 124, "VELVET LOUNGE — FURNITURE", 11, PURPLE, "middle", "bold"))
    o.append(text(1285, 140, "seating and fixtures · numbers match the key", 7.6, MUTED, "middle"))
    # Stage 2
    o.append(circle(1285, 212, 54, FILL_STAGE, PURPLE, 1.8))
    o.append(circle(1285, 212, 41, "none", "#6a4a8a", 1))
    o.append(text(1285, 172, "STAGE 2", 8, "#e0d0ff", "middle", "bold"))
    o.append(text(1285, 183, "round · 1 pole", 6.2, MUTED, "middle"))
    o.append(circle(1285, 212, 4.4, GOLD, PURPLE, 1.2))
    o.append(rect(1269, 266, 32, 44, FILL_STAGE, PURPLE, 1.4, rx=4))
    o.append(text(1285, 291, "steps", 6.0, MUTED, "middle"))
    # oval bar
    o.append(rect(1125, 392, 320, 54, FILL_BAR, GOLD, 1.8, rx=26))
    o.append(rect(1140, 402, 290, 34, "none", "#6a4a5a", 1.0, rx=16, dash="5 5"))
    o.append(text(1285, 424, "VELVET BAR (OVAL)", 8, GOLD, "middle", "bold"))
    o.append(text(1285, 438, "12 stools: 6 top row, 6 bottom row", 6.4, MUTED, "middle"))
    # door
    o.append(door(1285, 600))
    o.append(text(1285, 590, "to Central Hall", 6.8, MUTED, "middle"))
    # booths
    for code, cx, cy, _ in LOUNGE_BOOTHS:
        o.append(booth(cx, cy))
        o.append(text(cx, cy + 3, code, 6.2, GOLD, "middle", "bold"))
    # tables
    for code, cx, cy, _ in LOUNGE_TABLES:
        o.append(table(cx, cy, 12, 4))
        o.append(text(cx, cy + 3.4, code, 7.4, GOLD, "middle", "bold"))
    # stools
    for code, sx, sy, row in LOUNGE_STOOLS:
        o.append(circle(sx, sy, 5.4, "#ffcf6a", GOLD, 1))
        if row == "top row":
            o.append(text(sx, sy - 9, code, 6.2, TEXT, "middle", "bold"))
        else:
            o.append(text(sx, sy + 14, code, 6.2, TEXT, "middle", "bold"))
    return "".join(o)


def key_block(x, y, w, title, col, rows, footer):
    """Key box: title, then (code, text) rows, then footer notes."""
    h = 44 + len(rows) * 16 + len(footer) * 14 + 8
    o = [rect(x, y, w, h, "#15101a", "#3a2a3a", 1.6, rx=6)]
    o.append(text(x + 14, y + 24, title, 11.5, col, weight="bold"))
    for i, (code, desc) in enumerate(rows):
        yy = y + 46 + i * 16
        o.append(text(x + 14, yy, code, 8.6, GOLD, weight="bold"))
        o.append(text(x + 54, yy, desc, 8.6, TEXT))
    fy = y + 46 + len(rows) * 16 + 4
    for i, s in enumerate(footer):
        o.append(text(x + 14, fy + i * 14, s, 8.4, MUTED))
    return "".join(o), h


def build_svg() -> str:
    o = []
    o.append(
        f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" '
        f'viewBox="0 0 {W} {H}" font-family="monospace">'
    )
    o.append(rect(0, 0, W, H, BG))
    o.append(text(60, 52, "TIDDY MOUNTAIN — FURNITURE-LEVEL SHEET: THE TWO VERY LARGE ROOMS", 22, GOLD, weight="bold"))
    o.append(text(60, 72, "sheet 2 of the map set · every table, booth, stool and fixture is numbered · numbers match map_strip_club_rooms.txt",
                  11, MUTED))

    # ---------------- Panel A: Grand Stage Hall
    o.append(rect(48, 98, 994, 794, "#0b060c", EDGE, 3, rx=8))
    o.append(text(70, 126, "PANEL A — GRAND STAGE HALL (ROOM A)", 14, PINK, weight="bold"))
    o.append(text(70, 144, "room is about 67 x 50 ft · capacity about 120 standing, 61 seated", 10, MUTED))
    o.append(f'<g transform="translate(60,152) scale({SCALE}) translate(-380,-100)">')
    o.append(panel_a())
    o.append("</g>")

    a_rows = [(c, d) for c, _x, _y, d in HALL_A_TABLES]
    a_rows += [(c, d) for c, _x, _y, d in HALL_A_BOOTHS]
    a_rows += [("S1-S9", "Main Bar stools, numbered N to S along the bar (S1 near the back bar)")]
    a_foot = [
        "SEATS: 11 tables x 4 = 44 · 4 booths x 2 = 8 · 9 bar stools = 61 seated.",
        "STAGE: main stage 31 x 9 ft with 3 poles; runway 7.4 x 16.4 ft with 2 poles;",
        "4 rail posts each side. DJ booth 12.8 x 5.8 ft, against the north wall, faces",
        "the runway. Main Bar runs 28 ft along the west wall.",
        "DOORS: one service door on the south wall to Central Hall. No other exit.",
    ]
    k, h = key_block(1060, 98, 492, "PANEL A KEY — GRAND STAGE HALL", PINK, a_rows, a_foot)
    o.append(k)

    # ---------------- Panel B: Velvet Lounge
    yb = 910
    o.append(rect(48, yb, 674, 794, "#0b060c", EDGE, 3, rx=8))
    o.append(text(70, yb + 28, "PANEL B — VELVET LOUNGE (ROOM B)", 14, PURPLE, weight="bold"))
    o.append(text(70, yb + 46, "room is about 43 x 50 ft · capacity about 66 standing, 38 seated", 10, MUTED))
    o.append(f'<g transform="translate(60,{yb + 54}) scale({SCALE}) translate(-1070,-100)">')
    o.append(panel_b())
    o.append("</g>")

    b_rows = [(c, d) for c, _x, _y, d in LOUNGE_TABLES]
    b_rows += [(c, d) for c, _x, _y, d in LOUNGE_BOOTHS]
    b_rows += [("S1-S6", "Velvet Bar stools, top row (between the bar and the floor), west to east")]
    b_rows += [("S7-S12", "Velvet Bar stools, bottom row, west to east")]
    b_rows += [("STAGE 2", "round stage, 10.8 ft across, 1 pole; steps on the south side")]
    b_rows += [("VELVET BAR", "oval bar, 32 x 5.4 ft, 12 stools; back bar on the north side")]
    b_foot = [
        "SEATS: 5 tables x 4 = 20 · 3 booths x 2 = 6 · 12 bar stools = 38 seated.",
        "STAGE 2 sits in the north half; the bar crosses the middle; booths on the",
        "bottom wall. Doors: one opening on the south wall to Central Hall.",
    ]
    k2, h2 = key_block(738, yb, 814, "PANEL B KEY — VELVET LOUNGE", PURPLE, b_rows, b_foot)
    o.append(k2)

    # ---------------- notes strip under Panel A key
    ny = 98 + h + 16
    notes = [
        "HOW TO USE THIS SHEET",
        "• Use it for table-level scenes: where each fight starts, which table",
        "  hears a rumor, which booth a VIP takes.",
        "• A table number is also a place to stand. 'T5, foot of the runway'",
        "  is a clear position for players and NPCs.",
        "• Chairs count as 4 per table, 2 per booth. Stool numbers run in",
        "  order along the bar; S1 is nearest the back bar.",
        "• The stage lip (y=240) and the runway rail are the only cover on",
        "  the floor. The bars are heavy cover (half cover).",
        "• GM map (names of staff): map_strip_club.svg. Player map:",
        "  map_strip_club_handout.svg.",
    ]
    o.append(rect(1060, ny, 492, 44 + len(notes) * 15, "#15101a", "#3a2a3a", 1.6, rx=6))
    o.append(text(1074, ny + 24, notes[0], 11.5, GOLD, weight="bold"))
    for i, s in enumerate(notes[1:]):
        o.append(text(1074, ny + 44 + i * 15, s, 8.8, TEXT if i < 6 else MUTED))

    o.append("</svg>")
    return "\n".join(o)


def build_text() -> str:
    lines = [
        "TIDDY MOUNTAIN — FURNITURE-LEVEL SHEET (the two very large rooms)",
        "Sheet 2 of the map set. Numbers match map_strip_club_rooms.svg.",
        "",
        "PANEL A — GRAND STAGE HALL (Room A), about 67 x 50 ft:",
        "  STAGE: main stage 31 x 9 ft, 3 poles; runway 7.4 x 16.4 ft with 2 poles and",
        "    4 rail posts each side; DJ booth 12.8 x 5.8 ft on the north wall, faces runway.",
        "  MAIN BAR: along the west wall, 28 ft, 9 stools numbered S1-S9 (N to S).",
        "  TABLES (4 chairs each):",
    ]
    for code, _x, _y, d in HALL_A_TABLES:
        lines.append(f"    {code}: {d}")
    lines.append("  BANQUETTE BOOTHS (2 seats each):")
    for code, _x, _y, d in HALL_A_BOOTHS:
        lines.append(f"    {code}: {d}")
    lines += [
        "  SEATS: 44 + 8 + 9 = 61 seated; capacity about 120 standing.",
        "  DOORS: one service door, south wall, to Central Hall.",
        "",
        "PANEL B — VELVET LOUNGE (Room B), about 43 x 50 ft:",
        "  STAGE 2: round, 10.8 ft across, 1 pole, steps on the south side.",
        "  VELVET BAR: oval, 32 x 5.4 ft, 12 stools: S1-S6 top row, S7-S12 bottom row.",
        "  TABLES (4 seats each):",
    ]
    for code, _x, _y, d in LOUNGE_TABLES:
        lines.append(f"    {code}: {d}")
    lines.append("  BANQUETTE BOOTHS (2 seats each):")
    for code, _x, _y, d in LOUNGE_BOOTHS:
        lines.append(f"    {code}: {d}")
    lines += [
        "  SEATS: 20 + 6 + 12 = 38 seated; capacity about 66 standing.",
        "  DOORS: one opening, south wall, to Central Hall.",
        "",
        "OTHER FILES: map_strip_club.svg (GM map, staff names, hall wing),",
        "  map_strip_club_handout.svg (player map, main floor only).",
    ]
    return "\n".join(lines)


def main() -> None:
    Path("tiddy_mountains").mkdir(exist_ok=True)
    svg = Path("tiddy_mountains/map_strip_club_rooms.svg")
    txt = Path("tiddy_mountains/map_strip_club_rooms.txt")
    svg.write_text(build_svg(), encoding="utf-8")
    txt.write_text(build_text(), encoding="utf-8")
    print(f"Wrote {svg} ({svg.stat().st_size} bytes)")
    print(f"Wrote {txt} ({txt.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
