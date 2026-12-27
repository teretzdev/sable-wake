"""Interior sheets for Nightshade Mile: Club Halcyon, Hotel Velvet and the Vault Room.

Writes nightshade_mile/map_club_district_interiors.svg and .txt.
W = 1800, H = 1480.

  Panel A (top-left)  : Club Halcyon rave warehouse (C1, B2) with the roof pad (E5)
  Panel B (top-right) : Hotel Velvet (C3, B7) — lobby, office, bar, rooms, penthouse
  Panel C (bottom-left) : the hidden Vault Room and the tunnel from the Cannery (C6)
  Panel D (bottom-right): loot node key, the 3 locks, alarm and clock reference
"""

from __future__ import annotations

from pathlib import Path

from .make_club_district_map import (
    esc, rect, circle, line, text, polyline,
    BG, PANEL, EDGE, TEXT, MUTED, CYAN, PINK, PURPLE, GOLD, GREEN, ORANGE, RED, STEEL,
)

W, H = 1800, 1480


def room(x, y, w, h, fill, stroke, title, sub=None, tcol=TEXT, tsize=11.5, sw=2.2):
    o = [rect(x, y, w, h, fill, stroke, sw, rx=4)]
    lines = 1 + (1 if sub else 0)
    ty = y + 20 if h > 60 else y + 17
    o.append(text(x + w / 2, ty, title, tsize, tcol, "middle", "bold"))
    if sub:
        o.append(text(x + w / 2, ty + 14, sub, 8.8, MUTED, "middle"))
    return "".join(o)


def node(cx, cy, code, col=GOLD):
    """Loot node marker."""
    return (circle(cx, cy, 11, "#1c1408", col, 1.6)
            + text(cx, cy + 3.4, code, 6.8, col, "middle", "bold"))


def lock(cx, cy, n):
    return (circle(cx, cy, 14, "#2a1a0c", GOLD, 2)
            + text(cx, cy + 4.5, str(n), 12, GOLD, "middle", "bold"))


def panel_a() -> str:
    o = [rect(50, 104, 1140, 668, "#120c12", "#4a2a3a", 2, rx=8)]
    o.append(text(68, 132, "PANEL A · CLUB HALCYON (C1 in B2) — rave warehouse", 15, PINK, weight="bold"))
    o.append(text(68, 150, "strobe · fog · bass on the dance floor · ranged attacks −2 inside · roof pad E5", 9.6, MUTED))

    # outer shell
    o.append(rect(70, 168, 1100, 588, "#0c0a0e", "#5a3a4a", 3, rx=6))

    # ticket door / coat cage
    o.append(room(86, 560, 150, 120, "#241019", PINK, "TICKET DOOR", "front · 2 buzzers"))
    o.append(room(86, 440, 150, 108, "#241019", GOLD, "COAT CAGE", "chain fence · 2 cases"))
    o.append(node(116, 470, "HAL-C"))
    o.append(text(161, 706, "→ Hush Street", 8.6, MUTED, "middle"))

    # dance floor
    o.append(rect(252, 300, 520, 380, "#3a1438", PINK, 2.6, rx=6))
    for i in range(6):
        for j in range(4):
            o.append(circle(292 + i * 78, 348 + j * 82, 16, "#5a1c46", PINK, 1.2, 0.8))
    o.append(text(512, 496, "DANCE FLOOR", 17, "#ffd0e4", "middle", "bold"))
    o.append(text(512, 516, "rave crowd · Crowd Blend works here", 9.6, MUTED, "middle"))
    o.append(text(512, 534, "strobe + fog: Stealth advantage, guns −2", 9.2, MUTED, "middle"))

    # stage + DJ booth (north wall)
    o.append(room(262, 186, 260, 92, "#301428", PINK, "STAGE", "Moxie Cyan · MC"))
    o.append(room(540, 186, 230, 92, "#2a1838", PURPLE, "DJ BOOTH", "Sister Static · Rave Override"))
    o.append(node(744, 250, "DJ", PURPLE))
    o.append(text(655, 296, "speaker stacks", 8.6, MUTED, "middle"))

    # main bar + east bar
    o.append(room(86, 180, 150, 236, "#2a2030", GOLD, "MAIN BAR", "bar · till HAL-BAR"))
    o.append(node(116, 330, "HAL-B"))
    o.append(room(1000, 300, 150, 250, "#2a2030", GOLD, "EAST BAR", "quiet side · cover"))
    for i in range(5):
        o.append(circle(990, 330 + i * 46, 6, "#ffcf6a", GOLD, 1))

    # VIP mezzanine (top-right)
    o.append(room(800, 186, 350, 96, "#241030", PURPLE, "VIP MEZZANINE", "stairs at both ends · 2 lockers (HAL-VIP)"))
    o.append(node(1118, 214, "VIP", PURPLE))
    o.append(text(512, 288, "stairs up ▲", 8.4, PURPLE, "middle"))

    # right side: roof stairs, chill room; south row: kitchen, keg room, breaker room
    o.append(room(800, 300, 184, 112, "#1c2a22", GREEN, "ROOF STAIRS", "↑ exfil E5 roof pad"))
    o.append(text(892, 355, "E5", 15, GREEN, "middle", "bold"))
    o.append(room(800, 440, 184, 108, "#2a1838", PURPLE, "CHILL ROOM", "Lace Marrow · Hush"))
    o.append(node(952, 470, "HUSH", PURPLE))
    o.append(room(800, 560, 120, 110, "#1f242c", STEEL, "KITCHEN", "door → Static Ln (P2)"))
    o.append(room(930, 560, 96, 110, "#1f242c", STEEL, "KEG ROOM", "cover · crates"))
    o.append(room(1036, 560, 114, 110, "#1c2a22", GREEN, "BREAKER RM", "vault hatch · breaker"))

    # cut-through marker (Static Lane side)
    o.append(circle(1178, 616, 11, "#1c1408", GOLD, 1.5))
    o.append(text(1178, 619.5, "P2", 7.6, GOLD, "middle", "bold"))
    return "".join(o)


def panel_b() -> str:
    o = [rect(1210, 104, 540, 668, "#120c12", "#4a2a3a", 2, rx=8)]
    o.append(text(1228, 132, "PANEL B · HOTEL VELVET (C3 in B7) — Jackal HQ", 15, PINK, weight="bold"))
    o.append(text(1228, 150, "lobby · office · bar · rooms · lift · penthouse floor", 9.6, MUTED))

    o.append(rect(1228, 168, 504, 588, "#0c0a0e", "#5a3a4a", 3, rx=6))

    # penthouse floor (top strip, full width)
    o.append(room(1236, 184, 488, 108, "#241030", PURPLE, "PENTHOUSE FLOOR — Vanta Six", "lift opens here · safe (HV-PENT) · Vale's recorder"))
    o.append(node(1698, 214, "PENT", PURPLE))

    # left column: office, lobby, hotel bar
    o.append(room(1236, 306, 220, 140, "#241019", GOLD, "LOBBY OFFICE", "Tally Vane · desk (locked DC 14)"))
    o.append(node(1432, 336, "KEY", GOLD))
    o.append(room(1236, 460, 220, 160, "#241019", PINK, "LOBBY", "2 enforcers · front door on Velvet Row"))
    o.append(text(1346, 650, "→ Velvet Row", 8.6, MUTED, "middle"))
    o.append(room(1236, 634, 220, 106, "#2a2030", GOLD, "HOTEL BAR", "off-duty Jackals"))

    # middle column: service stair, lift, fire escape
    o.append(room(1470, 306, 100, 140, "#1f242c", STEEL, "SERVICE STAIR", "P6 → Bone Alley"))
    o.append(room(1470, 460, 100, 160, "#2a1838", PINK, "LIFT", "keypad DC 14"))
    o.append(room(1470, 634, 100, 106, "#1f242c", RED, "FIRE ESCAPE", "collapsible"))

    # right column: guest rooms box
    o.append(rect(1584, 306, 140, 434, "#15101a", "#3a2a3a", 1.6, rx=5))
    o.append(text(1654, 328, "GUEST ROOMS", 10, GOLD, "middle", "bold"))
    rows = ["Rm 1 · bunks", "Rm 2 · bunks", "Rm 3 · med-gel", "Rm 4 · minibar", "Rm 5 · empty", "Rm 6 · overlooks",
            "        the lobby", "", "STARTS", "lift → penthouse", "service → P6", "lobby → P5 bridge"]
    for i, s in enumerate(rows):
        o.append(text(1594, 352 + i * 32, s, 8.8, TEXT if s else MUTED))

    o.append(text(1352, 278, "2 floors + roof fire escape", 8.6, MUTED, "middle"))
    return "".join(o)


def panel_c() -> str:
    o = [rect(50, 790, 860, 650, "#0d1412", "#2a4a3a", 2, rx=8)]
    o.append(text(68, 818, "PANEL C · THE VAULT ROOM & TUNNEL (hidden, GM)", 15, GREEN, weight="bold"))
    o.append(text(68, 836, "under Club Halcyon · tunnel from the Cannery basement (P8) · one door, three locks", 9.6, MUTED))
    o.append(rect(70, 852, 820, 570, "#0a0f0e", "#2a4a3a", 2.6, rx=6))

    # Cannery basement
    o.append(room(86, 960, 170, 200, "#20242a", STEEL, "CANNERY BASEMENT", "B10 · P8 hatch (cyan ear)"))
    o.append(room(86, 868, 170, 80, "#1f242c", STEEL, "LOADING BAY", "Deacon Pale patrols"))
    o.append(text(171, 1178, "DC 13 Investigation to find the hatch", 8.4, MUTED, "middle"))

    # tunnel
    o.append(rect(262, 1016, 250, 70, "#14201c", GREEN, 1.8, rx=6))
    o.append(text(387, 1048, "TUNNEL (P8)", 10.5, GREEN, "middle", "bold"))
    o.append(text(387, 1064, "crawl hatch · 1 at a time · 60 ft", 8.4, MUTED, "middle"))
    o.append(polyline([(256, 1051), (270, 1051)], GREEN, 2))

    # anteroom
    o.append(room(522, 950, 170, 210, "#0f2a22", GREEN, "ANTEROOM", "1 Jackal guard pair"))
    o.append(text(760, 1176, "DC 13 Perception: alarm tripwire", 8, MUTED, "middle"))

    # door with 3 locks
    o.append(rect(696, 980, 22, 150, "#2a3a34", GREEN, 2, rx=3))
    o.append(lock(707, 1010, 1))
    o.append(lock(707, 1055, 2))
    o.append(lock(707, 1100, 3))
    o.append(text(694, 938, "VAULT DOOR", 9.6, GREEN, "end", "bold"))
    o.append(text(686, 1152, "20 s · alarm +2", 8.4, RED, "end", "bold"))

    # vault chamber
    o.append(rect(726, 890, 150, 300, "#0f2a22", GREEN, 2.6, rx=6))
    o.append(text(801, 916, "VAULT CHAMBER", 11, GREEN, "middle", "bold"))
    # crates V1..V5
    crates = [("V1", 770, 940, "Crown"), ("V2", 832, 940, "rifles"), ("V3", 770, 1044, "armor"),
              ("V4", 832, 1044, "Hush"), ("V5", 832, 1140, "chits")]
    for code, cx, cy, lab in crates:
        o.append(rect(cx - 26, cy - 16, 56, 36, "#1c3a30", GREEN, 1.4, rx=3))
        o.append(text(cx + 2, cy - 4, code, 8.4, GREEN, "middle", "bold"))
        o.append(text(cx + 2, cy + 12, lab, 7.4, MUTED, "middle"))
    # chute
    o.append(rect(750, 1190, 104, 56, "#16242e", CYAN, 1.8, rx=6))
    o.append(text(802, 1214, "ESCAPE CHUTE", 8.6, CYAN, "middle", "bold"))
    o.append(text(802, 1232, "one-way → E2 canal", 8, CYAN, "middle"))
    o.append(polyline([(802, 1190), (802, 1160)], CYAN, 2, dash="5 4"))

    # roof hatch from Club Halcyon breaker room
    o.append(room(522, 1290, 170, 80, "#1c2a22", GREEN, "BREAKER HATCH", "from Club Halcyon"))
    o.append(polyline([(670, 1290), (670, 1166)], GREEN, 1.6, dash="5 4"))
    o.append(text(607, 1392, "2nd way in (behind the speakers)", 8, MUTED, "middle"))

    # tunnel arrow
    o.append(polyline([(690, 1055), (700, 1055)], GREEN, 2))
    o.append('<polygon points="694,1055 682,1049 682,1061" fill="#5affa0"/>')

    # loot key strip
    o.append(rect(86, 1260, 420, 144, "#15101a", "#2a4a3a", 1.4, rx=6))
    o.append(text(100, 1284, "LOCK ITEMS", 10.5, GOLD, weight="bold"))
    o.append(text(100, 1304, "1 Vault Key — Tally Vane, Hotel Velvet office (HV-OFFICE)", 9.2, TEXT))
    o.append(text(100, 1322, "2 Gate Code — Deacon Pale, Cannery lockers (CAN-LOCKERS)", 9.2, TEXT))
    o.append(text(100, 1340, "3 Rave Override — Sister Static, DJ booth (DJ) · or 3 breakers:", 9.2, TEXT))
    o.append(text(100, 1358, "   Club Halcyon breaker rm · The Pit cellar · Cannery fuse box (20 s each)", 9.2, TEXT))
    o.append(text(100, 1382, "Any squad may use an item at the door. Items drop and can be stolen (PvP).", 8.6, MUTED))
    return "".join(o)


def panel_d() -> str:
    o = [rect(930, 790, 820, 650, PANEL, EDGE, 2, rx=8)]
    o.append(text(948, 818, "PANEL D · LOOT NODES, LOCKS & RAID RULES", 15, GOLD, weight="bold"))
    o.append(text(948, 836, "loot nodes across the district · the 3 vault locks · alarm and clock", 9.6, MUTED))

    # loot nodes table
    o.append(text(948, 868, "LOOT NODES", 11.5, GOLD, weight="bold"))
    nodes = [
        ("HAL-B", "Club Halcyon main bar till", "300 chits"),
        ("HAL-V", "Club Halcyon VIP lockers", "2 loot cases (DC 13)"),
        ("DJ", "Club Halcyon DJ booth", "Rave Override (Sister Static)"),
        ("HUSH", "Club Halcyon Chill Room", "Hush vials"),
        ("OFFICE", "Hotel Velvet lobby office", "Vault Key + 200 chits"),
        ("PENT", "Hotel Velvet penthouse safe", "1,500 chits · Signet · recorder"),
        ("PIT-S", "The Pit betting safe", "600 chits"),
        ("BASS-C", "Bassment cloakroom", "2 loot cases"),
        ("MKT-L", "Neon Arcade lockers", "1 loot case"),
        ("CAN-L", "Cannery Locker Row", "3 cases · Gate Code"),
        ("V1", "Vault Chamber — Crown plinth", "Crown of the Mile · 8,000"),
        ("V2-V5", "Vault Chamber crates", "rifles · armor · Hush · 4,000 chits"),
    ]
    for i, (code, where, what) in enumerate(nodes):
        colx = 948 + (i // 6) * 404
        yy = 892 + (i % 6) * 26
        o.append(circle(colx + 12, yy - 4, 10, "#1c1408", GOLD, 1.4))
        o.append(text(colx + 12, yy - 0.5, code[:4], 5.8, GOLD, "middle", "bold"))
        o.append(text(colx + 28, yy - 1, where, 9.0, TEXT, weight="bold"))
        o.append(text(colx + 28, yy + 10, what, 8.2, MUTED))

    # endings strip
    o.append(rect(948, 1050, 784, 116, "#120c14", "#4a2a3a", 1.4, rx=6))
    o.append(text(962, 1074, "THE FOUR ENDINGS", 11.5, GOLD, weight="bold"))
    ends = [
        ("1", "TOTAL WIPE — kill all 12 named Jackals, then reach any exfil.", PINK),
        ("2", "DITCH — leave through any exfil at any time by choice.", GREEN),
        ("3", "FAIL — squad wiped, or 04:00 shutdown, or alarm meter at 5.", RED),
        ("4", "LOOT ROOM — open the Vault Room, carry the Crown out.", CYAN),
    ]
    for i, (num, s, col) in enumerate(ends):
        yy = 1098 + i * 18
        o.append(circle(972, yy - 4, 8.5, "#120c14", col, 1.4))
        o.append(text(972, yy - 0.5, num, 8.8, col, "middle", "bold"))
        o.append(text(988, yy, s, 9.4, col))

    # alarm + clock
    o.append(rect(948, 1180, 384, 240, "#120c14", EDGE, 1.4, rx=6))
    o.append(text(962, 1204, "ALARM METER 0–5", 11, GREEN, weight="bold"))
    alarm = [
        "0  quiet", "1  look-out called it in", "2  buzzer teams move up",
        "3  cameras watch, shutter test", "4  checkpoints manned",
        "5  LOCKDOWN → 10 min left, FAIL unless you reach an exfil",
    ]
    for i, s in enumerate(alarm):
        o.append(text(962, 1228 + i * 22, s, 9.2, RED if i == 5 else TEXT, weight="bold" if i == 5 else "normal"))
    o.append(text(962, 1372, "+1 spotted / camera · +2 vault door · −1 look-out down", 8.4, MUTED))
    o.append(text(962, 1400, "EXFILS: 10 s in the zone (5 s with Fast Exfil).", 8.8, GREEN))

    o.append(rect(1348, 1180, 384, 240, "#120c14", EDGE, 1.4, rx=6))
    o.append(text(1362, 1204, "RAID CLOCK — 10 BEATS", 11, CYAN, weight="bold"))
    clock = [
        "0  23:00  drop-in", "1  23:25  warm-up", "2  23:50  first check (d6)",
        "3  00:15  rave peak", "4  00:40  Sister Static's set", "5  01:05  shift change",
        "6  01:30  halfway (d6)", "7  01:55  clubs shut", "8  02:20  the hunt",
        "9  03:40  last call → 04:00 FAIL",
    ]
    for i, s in enumerate(clock):
        o.append(text(1362, 1228 + i * 19, s, 9.0, RED if i == 9 else TEXT))
    return "".join(o)


def build_svg() -> str:
    o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}" font-family="monospace">']
    o.append(rect(0, 0, W, H, BG))
    o.append(text(44, 46, "NIGHTSHADE MILE — CLUB INTERIORS & VAULT ROOM (GM)", 24, GOLD, weight="bold"))
    o.append(text(44, 70, "Club Halcyon (C1) · Hotel Velvet (C3) · the hidden Vault Room · loot nodes, endings, alarm and clock",
                  12, MUTED))
    o.append(panel_a())
    o.append(panel_b())
    o.append(panel_c())
    o.append(panel_d())
    o.append(text(44, 1468, "NIGHTSHADE MILE · PvPvE club-district raid · exfils by choice: E1 Skyrail · E2 Canal Dock · E3 Garage Lift · E4 Subway Stair · E5 Rooftop Pad",
                  10.5, MUTED))
    o.append("</svg>")
    return "\n".join(o)


def build_text() -> str:
    return "\n".join([
        "NIGHTSHADE MILE — CLUB INTERIORS & VAULT ROOM (GM)",
        "",
        "PANEL A — CLUB HALCYON (C1, block B2) — rave warehouse",
        "  TICKET DOOR (front, 2 buzzers) · COAT CAGE (2 loot cases)",
        "  DANCE FLOOR (rave; Stealth advantage, ranged -2) · STAGE (Moxie Cyan)",
        "  DJ BOOTH (Sister Static, Rave Override) · speaker stacks",
        "  MAIN BAR (till HAL-BAR) · EAST BAR (quiet side, cover)",
        "  VIP MEZZANINE (2 lockers HAL-VIP) · CHILL ROOM (Lace Marrow, Hush)",
        "  KITCHEN (loading door to Static Lane, P2) · KEG ROOM",
        "  BREAKER ROOM (hatch to vault, 3rd breaker) · ROOF STAIRS (exfil E5 pad)",
        "",
        "PANEL B — HOTEL VELVET (C3, block B7) — Jackal HQ",
        "  LOBBY (2 enforcers, front door on Velvet Row)",
        "  LOBBY OFFICE (Tally Vane, desk locked DC 14, Vault Key)",
        "  HOTEL BAR (off-duty Jackals) · LIFT (keypad DC 14)",
        "  SERVICE STAIR (to Bone Alley, P6) · PENTHOUSE FLOOR (Vanta Six, safe HV-PENT)",
        "  GUEST ROOMS 1-6 (bunks, med-gel, minibar, room 6 overlooks the lobby)",
        "",
        "PANEL C — THE VAULT ROOM & TUNNEL (hidden, GM)",
        "  CANNERY BASEMENT (B10, P8 hatch, cyan ear, DC 13 Investigation)",
        "  TUNNEL (crawl hatch, one at a time, 60 ft)",
        "  ANTEROOM (2 Jackal guards; tripwire DC 13 Perception)",
        "  VAULT DOOR: Lock 1 Vault Key · Lock 2 Gate Code · Lock 3 Rave Override",
        "    (or power 3 breaker boxes: Club Halcyon, The Pit cellar, Cannery fuse box)",
        "    Door opens 20 s, alarm +2",
        "  VAULT CHAMBER: V1 Crown of the Mile · V2 rifles · V3 armor · V4 Hush · V5 4,000 chits",
        "  ESCAPE CHUTE: one-way, drops beside the Canal Dock (E2)",
        "  BREAKER HATCH: second way in, from the Club Halcyon breaker room",
        "",
        "PANEL D — LOOT NODES, ENDINGS, ALARM, CLOCK",
        "  Loot nodes: HAL-BAR, HAL-VIP, DJ, HUSH, OFFICE, PENT, PIT-SAFE, BASS-CLOAK,",
        "              MKT-LOCKERS, CAN-LOCKERS, V1-V5",
        "  Endings: 1 TOTAL WIPE · 2 DITCH · 3 FAIL · 4 LOOT ROOM",
        "  Alarm 0-5; at 5 LOCKDOWN. Clock beats 0-9, 23:00 to 04:00.",
        "",
    ])


def main() -> None:
    out = Path("nightshade_mile")
    out.mkdir(exist_ok=True)
    (out / "map_club_district_interiors.svg").write_text(build_svg(), encoding="utf-8")
    (out / "map_club_district_interiors.txt").write_text(build_text(), encoding="utf-8")
    print("Wrote nightshade_mile/map_club_district_interiors.svg")
    print("Wrote nightshade_mile/map_club_district_interiors.txt")


if __name__ == "__main__":
    main()
