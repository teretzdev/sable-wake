"""Build GLB 3D models of Nightshade Mile (club district raid map) in generation passes.

Every pass is a full .glb that holds all earlier passes plus new content:

  Pass 1  Shell      ground slab, the 3 alleys and 2 streets, the 11 block shells
                     (floors + walls), and the hidden Vault Room with its tunnel
                     under Club Halcyon
  Pass 2  Fixtures   venue interiors: Club Halcyon (dance floor, stage, DJ booth,
                     main bar, east bar, chill room, breaker room), Hotel Velvet
                     (lobby, lobby office, lift, hotel bar, penthouse floor),
                     The Pit (cage, betting, bar, back office), Skyrail Station
                     (platforms, ticket hall, newsstand), Garage Lift (car stack,
                     lift), Canal Dock (water, skiff, boat lockers, sluice gate),
                     Neon Arcade Market (stalls, ripperdoc, fence stall, lockers,
                     noodle counters), Bone Alley Tenements (3 rows of rooms),
                     Subway Stair (stair landing, vending row), Cannery
                     (locker row, loading bay, cold room), Bassment rave cave
                     (cave floor, cave bar, cloakroom) and Static Lane Yard
                     (3 containers)
  Pass 3  Props      the 15 loot nodes (10 district nodes + vault crates V1-V5),
                     the 5 exfil pads (E1-E5), the 9 cut-through markers (P1-P9),
                     the 3 breaker boxes, street cover, Velvet Row vents,
                     Static Lane Yard cover and the Cannery hatch
  Pass 4  Cast       the 17 named cast tokens (12 Velvet Jackals + 5 neutrals)
                     and the vault door with its 3 locks

Writes into nightshade_mile/glb/:
  pass1_shell.glb, pass2_fixtures.glb, pass3_props.glb, pass4_cast_locks.glb,
  nightshade_mile.glb (final, same bytes as pass 4), passes.json, passes.md

Coordinates come from the district map in make_club_district_map.py:
1 map pixel = 0.05 m. Y is up. The Vault Room sits one level down (Y = -3.6 m)
under Club Halcyon (B2); its tunnel starts in the Cannery (B10).
"""

from __future__ import annotations

import hashlib
import json
import math
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

from .glb_export import GlbBuilder, glb_summary

OUT_DIR = Path("nightshade_mile/glb")

# ---------------------------------------------------------------- geometry scale
OX, OY = 900.0, 574.0    # map pixel that becomes world (0, 0)
S = 0.05                 # metres per map pixel
FLOOR_Y = 0.15           # top of each block floor slab
STREET_Y = 0.02          # top of the alley and street strips
VAULT_Y = -3.6           # floor of the hidden Vault Room
VAULT_H = 2.4

# ---------------------------------------------------------------- map data (from make_club_district_map.py)
# code -> (x, y, w, h, fill colour, title, short name, wall height)
BLOCKS = {
    "B1": (70, 130, 370, 270, "#12202b", "B1 · SKYRAIL STATION", "Skyrail Station", 4.5),
    "B2": (480, 130, 370, 270, "#2a1130", "B2 · CLUB HALCYON (C1)", "Club Halcyon", 5.6),
    "B3": (890, 130, 370, 270, "#2a1812", "B3 · THE PIT (C2)", "The Pit", 5.0),
    "B4": (1300, 130, 410, 270, "#16202a", "B4 · GARAGE LIFT", "Garage Lift", 5.5),
    "B5": (70, 440, 370, 270, "#0f2530", "B5 · CANAL DOCK", "Canal Dock", 3.2),
    "B6": (480, 440, 370, 270, "#2a2210", "B6 · NEON ARCADE MARKET (C5)", "Neon Arcade Market", 4.2),
    "B7": (890, 440, 370, 270, "#25142a", "B7 · HOTEL VELVET (C3)", "Hotel Velvet", 7.0),
    "B8": (1300, 440, 410, 270, "#1c1c24", "B8 · BONE ALLEY TENEMENTS", "Bone Alley Tenements", 5.0),
    "B9": (70, 750, 370, 270, "#12202b", "B9 · SUBWAY STAIR", "Subway Stair", 3.6),
    "B10": (480, 750, 370, 270, "#20242a", "B10 · CANNERY / LOCKER ROW (C6)", "Cannery Locker Row", 4.6),
    "B11": (890, 750, 820, 270, "#2a1130", "B11 · BASSMENT RAVE CAVE (C4) & STATIC LANE YARD",
            "Bassment Rave Cave and Static Lane Yard", 4.6),
}

# the 3 alleys (x, width) and 2 streets (y, height) from the map
ALLEYS = [("Rat Run", 440), ("Bone Alley", 850), ("Static Lane", 1260)]
STREETS = [("Hush Street", 400), ("Velvet Row", 710)]

# exfils: code, (badge x, y), name, floor level
EXFILS = [
    ("E1", (352, 336), "Skyrail Station", FLOOR_Y),
    ("E2", (296, 454), "Canal Dock", FLOOR_Y),
    ("E3", (1642, 146), "Garage Lift", FLOOR_Y),
    ("E4", (300, 764), "Subway Stair", FLOOR_Y),
    ("E5", (782, 146), "Rooftop Pad (Club Halcyon roof)", 5.6),
]

# cut-throughs: code, map x, map y, hidden
CUTS = [
    ("P1", 460, 178, False), ("P2", 870, 190, False), ("P3", 955, 420, False),
    ("P4", 1280, 190, False), ("P5", 870, 512, False), ("P6", 1280, 556, False),
    ("P7", 1385, 730, False), ("P8", 870, 800, True), ("P9", 460, 838, False),
]

# loot nodes: code, where, what, map x, y, w, d, height (m), floor level (m)
LOOT = [
    ("HAL-BAR", "Club Halcyon main bar till", "300 chits", 514, 322, 20, 20, 0.3, 1.25),
    ("HAL-VIP", "Club Halcyon VIP lockers", "2 loot cases (DC 13)", 770, 330, 22, 22, 0.5, 0.4),
    ("DJ", "Club Halcyon DJ booth", "Rave Override (Sister Static)", 690, 192, 18, 18, 0.4, 1.55),
    ("HUSH", "Club Halcyon Chill Room", "Hush vials", 800, 322, 16, 16, 0.4, 0.15),
    ("OFFICE", "Hotel Velvet lobby office", "Vault Key + 200 chits", 1096, 524, 22, 18, 0.35, 0.4),
    ("PENT", "Hotel Velvet penthouse safe", "1,500 chits, Signet, recorder", 1060, 662, 26, 18, 0.5, 4.25),
    ("PIT-SAFE", "The Pit betting safe", "600 chits", 1108, 356, 18, 16, 0.55, 0.15),
    ("BASS-CLOAK", "Bassment cloakroom", "2 loot cases", 1186, 974, 22, 18, 0.45, 0.15),
    ("MKT-LOCKERS", "Neon Arcade lockers", "1 loot case", 556, 670, 18, 14, 0.35, 0.15),
    ("CAN-LOCKERS", "Cannery Locker Row", "3 cases, Gate Code", 630, 880, 16, 14, 0.35, 0.15),
]
VAULT_CRATES = [
    ("V1", "Vault Chamber - Crown plinth", "Crown of the Mile (8,000 chits)", 606, 220, 26, 20),
    ("V2", "Vault Chamber crate", "rifles", 676, 220, 26, 20),
    ("V3", "Vault Chamber crate", "armor", 606, 268, 26, 20),
    ("V4", "Vault Chamber crate", "Hush", 676, 268, 26, 20),
    ("V5", "Vault Chamber crate", "4,000 chits", 676, 296, 26, 18),
]

# breakers: code, where, map x, y, w, d
BREAKERS = [
    (1, "Club Halcyon breaker room", 640, 386, 16, 10),
    (2, "The Pit cellar", 1120, 330, 16, 10),
    (3, "Cannery fuse box", 700, 900, 18, 12),
]

# cast: name, role, faction, material, map x, map y, floor level, post
CAST = [
    ("Vanta Six", "boss", "Velvet Jackals", "cast_boss", 1074, 668, 4.25, "Hotel Velvet penthouse"),
    ("Rook Halloran", "enforcer", "Velvet Jackals", "cast_enforcer", 1075, 272, 0.45, "The Pit cage"),
    ("Moxie Cyan", "promoter", "Velvet Jackals", "cast_promoter", 560, 198, 1.35, "Club Halcyon stage"),
    ("Deacon Pale", "quartermaster", "Velvet Jackals", "cast_quartermaster", 739, 792, 0.15,
     "Cannery loading bay"),
    ("Sister Static", "dj", "Velvet Jackals", "cast_dj", 696, 198, 1.55, "Club Halcyon DJ booth"),
    ("Tally Vane", "bookkeeper", "Velvet Jackals", "cast_bookkeeper", 1110, 534, 0.4,
     "Hotel Velvet lobby office"),
    ("Gutter Saint", "street", "Velvet Jackals", "cast_street", 870, 650, 0.02, "Bone Alley"),
    ("Nyx Caliber", "sniper", "Velvet Jackals", "cast_sniper", 1560, 520, 2.55,
     "Bone Alley tenement roofs"),
    ("Kilowatt Brask", "heavy", "Velvet Jackals", "cast_heavy", 1667, 340, 0.15, "Garage Lift"),
    ("Lace Marrow", "chemist", "Velvet Jackals", "cast_chemist", 821, 356, 0.15,
     "Club Halcyon chill room"),
    ("Pup Mendoza", "lookout", "Velvet Jackals", "cast_lookout", 370, 260, 0.65,
     "Skyrail Station platform"),
    ("Old Cass", "fence", "Velvet Jackals", "cast_fence", 743, 600, 0.15, "Neon Arcade fence stall"),
    ("Mama Ocho", "owner", "Neutral", "cast_owner", 1075, 880, 0.4, "Bassment rave cave"),
    ("Splice", "ripperdoc", "Neutral", "cast_ripperdoc", 573, 600, 0.15,
     "Neon Arcade ripperdoc chair"),
    ("Toll", "boatman", "Neutral", "cast_boatman", 236, 628, 0.88, "Canal Dock skiff (E2)"),
    ("Wick", "tunnel rat", "Neutral", "cast_tunnelrat", 620, 422, 0.02, "Hush Street (vault tunnel)"),
    ("Inspector Vale", "cop", "Neutral", "cast_cop", 460, 250, 0.02, "Rat Run"),
]

VAULT_LOCK_ITEMS = [
    (1, "Vault Key", "Tally Vane, Hotel Velvet lobby office"),
    (2, "Gate Code", "Deacon Pale, Cannery lockers"),
    (3, "Rave Override", "Sister Static, DJ booth (or 3 breaker boxes)"),
]

# ---------------------------------------------------------------- materials
PALETTE: Dict[str, Any] = {
    "ground": {"color": "#070a10", "roughness": 0.95},
    "street": {"color": "#141b26", "roughness": 0.9},
    "wall_block": {"color": "#2a3646", "roughness": 0.9},
    "floor_b1": {"color": "#12202b", "roughness": 0.85},
    "floor_b2": {"color": "#2a1130", "roughness": 0.8},
    "floor_b3": {"color": "#2a1812", "roughness": 0.85},
    "floor_b4": {"color": "#16202a", "roughness": 0.85},
    "floor_b5": {"color": "#0f2530", "roughness": 0.85},
    "floor_b6": {"color": "#2a2210", "roughness": 0.85},
    "floor_b7": {"color": "#25142a", "roughness": 0.8},
    "floor_b8": {"color": "#1c1c24", "roughness": 0.85},
    "floor_b9": {"color": "#12202b", "roughness": 0.85},
    "floor_b10": {"color": "#20242a", "roughness": 0.85},
    "floor_b11": {"color": "#2a1130", "roughness": 0.8},
    "floor_vault": {"color": "#0f2a22", "roughness": 0.9},
    "wall_vault": {"color": "#1f4a3a", "roughness": 0.9},
    "tunnel": {"color": "#14201c", "roughness": 0.9},
    "water": {"color": "#1a5a78", "emissive": "#082028", "roughness": 0.2},
    "cyan": {"color": "#3aa8d0", "emissive": "#10405a", "roughness": 0.5},
    "pink": {"color": "#d04080", "emissive": "#3a1024", "roughness": 0.5},
    "purple": {"color": "#9460d8", "emissive": "#24143c", "roughness": 0.5},
    "gold": {"color": "#e0b040", "emissive": "#4a3410", "roughness": 0.5},
    "green": {"color": "#40d088", "emissive": "#124a2c", "roughness": 0.5},
    "orange": {"color": "#e07a30", "emissive": "#4a240c", "roughness": 0.5},
    "red": {"color": "#e04040", "emissive": "#4a1010", "roughness": 0.5},
    "steel": {"color": "#9ab0c4", "roughness": 0.5},
    "dark": {"color": "#1a1f28", "roughness": 0.8},
    "stage": {"color": "#b03060", "emissive": "#3a0e20", "roughness": 0.5},
    "bar": {"color": "#8a6a30", "emissive": "#3a2c10", "roughness": 0.6},
    "crate": {"color": "#3a2b10", "roughness": 0.8},
    "vent": {"color": "#3a4a5e", "roughness": 0.7},
    "pad": {"color": "#40d088", "emissive": "#1a6a40", "roughness": 0.4},
    "vault_door": {"color": "#2a7a5a", "emissive": "#0e3a2a", "roughness": 0.5},
    "lock": {"color": "#ffd25a", "emissive": "#5a3a08", "roughness": 0.3, "metallic": 0.5},
    "loot": {"color": "#ffd25a", "emissive": "#6a4a10", "roughness": 0.4},
    "breaker": {"color": "#ff8a3a", "emissive": "#6a2a0a", "roughness": 0.4},
    "cast_boss": {"color": "#ffd25a", "emissive": "#3a2a08", "roughness": 0.5},
    "cast_enforcer": {"color": "#ff8a3a", "emissive": "#4a2208", "roughness": 0.5},
    "cast_promoter": {"color": "#ff4f9a", "emissive": "#4a1028", "roughness": 0.5},
    "cast_quartermaster": {"color": "#9ab0c4", "emissive": "#2a3a48", "roughness": 0.5},
    "cast_dj": {"color": "#b07cff", "emissive": "#2a1a4a", "roughness": 0.5},
    "cast_bookkeeper": {"color": "#ffc060", "emissive": "#4a3010", "roughness": 0.5},
    "cast_street": {"color": "#ff8a3a", "emissive": "#4a2208", "roughness": 0.5},
    "cast_sniper": {"color": "#5ad8ff", "emissive": "#12384c", "roughness": 0.5},
    "cast_heavy": {"color": "#ff5a5a", "emissive": "#4a1010", "roughness": 0.5},
    "cast_chemist": {"color": "#5affa0", "emissive": "#154a30", "roughness": 0.5},
    "cast_lookout": {"color": "#5ad8ff", "emissive": "#12384c", "roughness": 0.5},
    "cast_fence": {"color": "#ffd25a", "emissive": "#3a2a08", "roughness": 0.5},
    "cast_owner": {"color": "#5affa0", "emissive": "#154a30", "roughness": 0.5},
    "cast_ripperdoc": {"color": "#b07cff", "emissive": "#2a1a4a", "roughness": 0.5},
    "cast_boatman": {"color": "#5ad8ff", "emissive": "#12384c", "roughness": 0.5},
    "cast_tunnelrat": {"color": "#8fa3b8", "emissive": "#28323c", "roughness": 0.5},
    "cast_cop": {"color": "#c0d0e0", "emissive": "#2a3a48", "roughness": 0.5},
}


def wx(px: float) -> float:
    return (px - OX) * S


def wz(py: float) -> float:
    return (py - OY) * S


class Site:
    """Small map-pixel front end over GlbBuilder."""

    def __init__(self, builder: GlbBuilder) -> None:
        self.b = builder

    def box(self, node: str, material: str, x: float, y: float, w: float, d: float, h: float,
            base: float = 0.0, kind: str = "fixture", **extra: Any) -> None:
        """Box from a map-pixel footprint (top-left x, y and w, d in px); base and h in m."""
        self.b.add_box(node, material, (wx(x + w / 2.0), base + h / 2.0, wz(y + d / 2.0)),
                       (w * S, h, d * S))
        self.b.node(node, self._extras(kind, extra))

    def floor(self, node: str, material: str, x: float, y: float, w: float, d: float,
              top: float = FLOOR_Y, thick: float = 0.15, kind: str = "floor",
              **extra: Any) -> None:
        self.box(node, material, x, y, w, d, thick, base=top - thick, kind=kind, **extra)

    def walls(self, node: str, material: str, x: float, y: float, w: float, d: float,
              level: float = 0.0, height: float = 4.0, t: float = 0.18, sides: str = "NESW",
              kind: str = "wall", **extra: Any) -> None:
        x0, x1 = wx(x), wx(x + w)
        z0, z1 = wz(y), wz(y + d)
        cy = level + height / 2.0
        extras = self._extras(kind, extra)
        if "N" in sides:
            self.b.add_box(node, material, ((x0 + x1) / 2, cy, z0 + t / 2), (x1 - x0, height, t))
        if "S" in sides:
            self.b.add_box(node, material, ((x0 + x1) / 2, cy, z1 - t / 2), (x1 - x0, height, t))
        if "E" in sides:
            self.b.add_box(node, material, (x1 - t / 2, cy, (z0 + z1) / 2), (t, height, z1 - z0 - 2 * t))
        if "W" in sides:
            self.b.add_box(node, material, (x0 + t / 2, cy, (z0 + z1) / 2), (t, height, z1 - z0 - 2 * t))
        self.b.node(node, extras)

    def cyl(self, node: str, material: str, cx: float, cy: float, radius: float, height: float,
            base: float = 0.0, segments: int = 16, top_radius: Optional[float] = None,
            kind: str = "fixture", **extra: Any) -> None:
        """Upright cylinder at map pixel (cx, cy); radius and height in metres."""
        self.b.add_cylinder(node, material, (wx(cx), base, wz(cy)), radius, height,
                            segments=segments, top_radius=top_radius)
        self.b.node(node, self._extras(kind, extra))

    def sphere(self, node: str, material: str, cx: float, cy: float, base_y: float, radius: float,
               kind: str = "fixture", **extra: Any) -> None:
        self.b.add_sphere(node, material, (wx(cx), base_y, wz(cy)), radius)
        self.b.node(node, self._extras(kind, extra))

    def person(self, name: str, role: str, faction: str, mat: str, cx: float, cy: float,
               level: float, post: str) -> None:
        node = f"Cast/{name}"
        info = {"kind": "cast", "name": name, "role": role, "faction": faction, "post": post}
        self.b.node(node, info)
        self.cyl(node, mat, cx, cy, 0.26, 1.45, base=level + 0.05, segments=12, **info)
        self.sphere(node, mat, cx, cy, level + 1.72, 0.22, **info)

    @staticmethod
    def _extras(kind: str, extra: dict) -> dict:
        out: Dict[str, Any] = {"kind": kind}
        out.update(extra)
        return out


# ---------------------------------------------------------------- pass 1: shell
def pass_shell(s: Site) -> None:
    # district ground slab
    s.box("District/Ground", "ground", 40, 86, 1720, 950, 0.3, base=-0.3, kind="ground",
          room="Nightshade Mile")

    # 3 alleys (north-south) + 2 streets (east-west)
    for name, ax in ALLEYS:
        s.floor(f"Street/{name}", "street", ax, 126, 40, 896, top=STREET_Y, thick=0.12,
                kind="alley", room=name)
    for name, ay in STREETS:
        s.floor(f"Street/{name}", "street", 66, ay, 1668, 40, top=STREET_Y, thick=0.12,
                kind="street", room=name)

    # 11 block shells: floor + perimeter walls
    for code, (x, y, w, h, _fill, title, _short, wall_h) in BLOCKS.items():
        s.floor(f"{code}/Floor", f"floor_{code.lower()}", x, y, w, h, top=FLOOR_Y, thick=0.15,
                room=title, block=code)
        s.walls(f"{code}/Walls", "wall_block", x, y, w, h, level=0.0, height=wall_h, t=0.18,
                room=title, block=code)

    # hidden Vault Room under Club Halcyon (B2) + tunnel from the Cannery (B10)
    s.floor("Vault Room/Floor", "floor_vault", 595, 205, 140, 120, top=VAULT_Y, thick=0.2,
            kind="vault_floor", room="The hidden Vault Room")
    s.walls("Vault Room/Walls", "wall_vault", 595, 205, 140, 120, level=VAULT_Y, height=VAULT_H,
            t=0.2, room="The hidden Vault Room")
    s.floor("Vault Tunnel/Floor", "tunnel", 648, 325, 34, 560, top=VAULT_Y, thick=0.12,
            kind="tunnel", room="Vault tunnel (Cannery to Club Halcyon)")
    s.walls("Vault Tunnel/Walls", "tunnel", 648, 325, 34, 560, level=VAULT_Y, height=1.5,
            t=0.15, sides="EW", room="Vault tunnel (Cannery to Club Halcyon)")


# ---------------------------------------------------------------- pass 2: fixtures
def pass_fixtures(s: Site) -> None:
    # ---- Club Halcyon (B2)
    ra = "Club Halcyon"
    s.floor("Club Halcyon/Dance Floor", "pink", 560, 224, 236, 142, top=0.4, thick=0.25,
            room=ra, furniture="dance floor (rave)")
    s.box("Club Halcyon/Stage", "stage", 498, 180, 124, 36, 1.2, base=FLOOR_Y, room=ra,
          furniture="stage")
    s.box("Club Halcyon/DJ Booth", "purple", 634, 180, 124, 36, 1.4, base=FLOOR_Y, room=ra,
          furniture="DJ booth")
    s.box("Club Halcyon/Main Bar", "bar", 498, 300, 52, 64, 1.1, base=FLOOR_Y, room=ra,
          furniture="bar")
    s.box("Club Halcyon/East Bar", "bar", 804, 216, 40, 54, 1.1, base=FLOOR_Y, room=ra,
          furniture="bar")
    s.box("Club Halcyon/Chill Room", "purple", 798, 300, 46, 40, 2.4, base=FLOOR_Y, room=ra,
          furniture="chill room")
    s.box("Club Halcyon/Breaker Room", "dark", 610, 380, 60, 16, 2.2, base=FLOOR_Y, room=ra,
          furniture="breaker room")

    # ---- Hotel Velvet (B7)
    rh = "Hotel Velvet"
    s.floor("Hotel Velvet/Lobby", "pink", 904, 506, 140, 56, top=0.4, thick=0.25, room=rh,
            furniture="lobby")
    s.floor("Hotel Velvet/Lobby Office", "gold", 1058, 506, 104, 56, top=0.4, thick=0.25, room=rh,
            furniture="lobby office")
    s.box("Hotel Velvet/Lift", "dark", 1186, 500, 58, 62, 5.0, base=FLOOR_Y, room=rh,
          furniture="lift shaft")
    s.box("Hotel Velvet/Hotel Bar", "bar", 904, 600, 110, 34, 1.1, base=FLOOR_Y, room=rh,
          furniture="bar")
    s.floor("Hotel Velvet/Penthouse Floor", "purple", 904, 650, 340, 44, top=4.25, thick=0.25,
            room="Hotel Velvet penthouse", furniture="penthouse floor")

    # ---- The Pit (B3)
    rp = "The Pit"
    s.cyl("The Pit/Cage Floor", "dark", 1075, 272, 3.2, 0.3, base=FLOOR_Y, segments=24, room=rp,
          furniture="cage floor")
    for i in range(8):
        a = 2.0 * math.pi * i / 8
        s.cyl("The Pit/Cage Fence", "orange", 1075 + 66 * math.cos(a), 272 + 66 * math.sin(a),
              0.06, 1.6, base=FLOOR_Y, segments=8, room=rp, furniture="cage post", post=i + 1)
    s.box("The Pit/Betting", "orange", 904, 172, 96, 30, 1.1, base=FLOOR_Y, room=rp,
          furniture="betting counter")
    s.box("The Pit/Bar", "bar", 1176, 172, 72, 30, 1.1, base=FLOOR_Y, room=rp, furniture="bar")
    s.box("The Pit/Back Office", "orange", 1140, 344, 100, 38, 2.4, base=FLOOR_Y, room=rp,
          furniture="locker room and back office")

    # ---- Skyrail Station (B1)
    rs = "Skyrail Station"
    for i, py in enumerate((214, 252, 290), 1):
        s.floor("Skyrail/Platforms", "cyan", 84, py, 342, 16, top=0.65, thick=0.5, room=rs,
                furniture="platform", platform=i)
    s.box("Skyrail/Ticket Hall", "cyan", 90, 172, 96, 30, 2.4, base=FLOOR_Y, room=rs,
          furniture="ticket hall")
    s.box("Skyrail/Newsstand", "gold", 320, 168, 100, 32, 2.2, base=FLOOR_Y, room=rs,
          furniture="newsstand")

    # ---- Garage Lift (B4)
    rg = "Garage Lift"
    cars = [
        (1340, 220, 0.15), (1450, 300, 1.55), (1360, 340, 0.15), (1560, 230, 2.95), (1470, 180, 1.55),
    ]
    for i, (cx, cy, base) in enumerate(cars, 1):
        s.box("Garage Lift/Car Stack", "steel", cx, cy, 64, 32, 1.2, base=base, room=rg,
              furniture="car", car=i)
    s.box("Garage Lift/Lift", "green", 1636, 318, 62, 40, 2.6, base=FLOOR_Y, room=rg,
          furniture="freight lift (exfil E3)")

    # ---- Canal Dock (B5)
    rc = "Canal Dock"
    s.floor("Canal Dock/Water", "water", 84, 470, 342, 200, top=0.18, thick=0.1, room=rc,
            furniture="canal water")
    s.box("Canal Dock/Skiff", "gold", 174, 608, 124, 40, 0.7, base=0.18, room=rc,
          furniture="skiff")
    s.box("Canal Dock/Boat Lockers", "cyan", 92, 588, 70, 42, 2.2, base=FLOOR_Y, room=rc,
          furniture="boat lockers")
    s.box("Canal Dock/Sluice Gate", "steel", 340, 520, 84, 34, 2.0, base=FLOOR_Y, room=rc,
          furniture="sluice gate")

    # ---- Neon Arcade Market (B6)
    rm = "Neon Arcade Market"
    for i in range(4):
        s.box("Neon Arcade Market/Stalls", "gold", 498 + i * 84, 470, 70, 44, 2.3, base=FLOOR_Y,
              room=rm, furniture="stall", stall=i + 1)
    s.box("Neon Arcade Market/Ripperdoc", "purple", 498, 540, 150, 46, 1.0, base=FLOOR_Y, room=rm,
          furniture="ripperdoc chair")
    s.box("Neon Arcade Market/Fence Stall", "gold", 668, 540, 150, 46, 1.2, base=FLOOR_Y, room=rm,
          furniture="fence stall")
    s.box("Neon Arcade Market/Lockers", "steel", 498, 620, 150, 40, 2.0, base=FLOOR_Y, room=rm,
          furniture="lockers (MKT)")
    s.box("Neon Arcade Market/Noodle Counters", "gold", 676, 620, 142, 40, 1.1, base=FLOOR_Y,
          room=rm, furniture="noodle counters")

    # ---- Bone Alley Tenements (B8): 5 x 3 warren of tiny rooms
    rt = "Bone Alley Tenements"
    for j in range(3):
        for i in range(5):
            mat = "dark" if (i + j) % 2 else "steel"
            s.box(f"Tenements/Row {j + 1}", mat, 1316 + i * 76, 480 + j * 58, 66, 48, 2.4,
                  base=FLOOR_Y, room=rt, furniture="tenement room", row=j + 1, room_no=i + 1)

    # ---- Subway Stair (B9)
    rsub = "Subway Stair"
    s.floor("Subway/Stair Landing", "green", 84, 880, 150, 52, top=0.65, thick=0.5, room=rsub,
            furniture="stair landing (exfil E4)")
    for i in range(3):
        s.box("Subway/Vending Row", "cyan", 250 + i * 50, 960, 34, 22, 1.9, base=FLOOR_Y, room=rsub,
              furniture="vending machine", machine=i + 1)

    # ---- Cannery / Locker Row (B10)
    rcan = "Cannery Locker Row"
    for j in range(2):
        for i in range(5):
            s.box("Cannery/Locker Row", "steel", 498 + i * 26, 848 + j * 38, 20, 30, 1.9,
                  base=FLOOR_Y, room=rcan, furniture="locker", row=j + 1, locker=i + 1)
    s.box("Cannery/Loading Bay", "steel", 644, 772, 190, 40, 2.6, base=FLOOR_Y, room=rcan,
          furniture="loading bay (P8 tunnel)")
    s.box("Cannery/Cold Room", "cyan", 498, 920, 64, 46, 2.4, base=FLOOR_Y, room=rcan,
          furniture="cold room")

    # ---- Bassment rave cave + Static Lane Yard (B11)
    rb = "Bassment Rave Cave"
    s.cyl("Bassment/Cave Floor", "purple", 1075, 880, 4.1, 0.25, base=FLOOR_Y, segments=24,
          room=rb, furniture="cave floor")
    s.box("Bassment/Cave Bar", "bar", 904, 800, 74, 26, 1.1, base=FLOOR_Y, room=rb,
          furniture="cave bar")
    s.box("Bassment/Cloakroom", "purple", 1166, 956, 92, 44, 2.4, base=FLOOR_Y, room=rb,
          furniture="cloakroom and generator")
    for i in range(3):
        s.box("Static Lane Yard/Containers", "steel", 1330 + i * 118, 800, 96, 52, 2.4,
              base=FLOOR_Y, room="Static Lane Yard", furniture="container", container=i + 1)


# ---------------------------------------------------------------- pass 3: props
def pass_props(s: Site) -> None:
    # 10 district loot nodes
    for code, where, what, x, y, w, d, h, base in LOOT:
        s.box(f"Loot/{code}", "loot", x, y, w, d, h, base=base, kind="loot", code=code,
              where=where, what=what, vault=False)

    # 5 vault crates (V1-V5) inside the Vault Room
    for code, where, what, x, y, w, d in VAULT_CRATES:
        s.box(f"Loot/{code}", "loot", x, y, w, d, 0.7, base=VAULT_Y, kind="loot", code=code,
              where=where, what=what, vault=True)

    # 5 exfil pads (open from 23:00; exfils are by choice)
    for code, (bx, by), name, base in EXFILS:
        node = f"Exfil/{code}"
        info = {"code": code, "name": name, "open_from": "23:00", "leave": "by choice"}
        cx, cy = bx + 26, by + 11
        s.cyl(node, "pad", cx, cy, 1.4 if code != "E5" else 1.2, 0.12, base=base, segments=24,
              kind="exfil", **info)
        s.cyl(node, "green", cx + 1.2, cy, 0.07, 1.3, base=base + 0.12, segments=8,
              kind="exfil", **info)

    # 9 cut-through markers (P8 is hidden)
    for code, cx, cy, hidden in CUTS:
        s.cyl(f"Cut-through/{code}", "gold", cx, cy, 0.55, 0.5, base=STREET_Y, segments=12,
              kind="cut_through", code=code, hidden=hidden)

    # 3 breaker boxes (alternate way to open Lock 3)
    for n, where, x, y, w, d in BREAKERS:
        s.box(f"Breaker/{where}", "breaker", x, y, w, d, 0.9, base=FLOOR_Y, kind="breaker",
              breaker=n, where=where)

    # street cover, Velvet Row vents, Static Lane Yard cover and the Cannery hatch
    for x, y in ((700, 410), (1100, 410)):
        s.box("Props/Street Cover", "crate", x, y, 26, 20, 0.9, base=STREET_Y, kind="prop",
              room="Hush Street", cover="crate")
    for x, y in ((650, 718), (1000, 718)):
        s.box("Props/Velvet Row Vents", "vent", x, y, 30, 14, 0.22, base=STREET_Y, kind="prop",
              room="Velvet Row", hazard="steam vent")
    for y in (890, 916):
        s.box("Props/Static Lane Yard Cover", "crate", 1330, y, 350, 8, 0.7, base=FLOOR_Y,
              kind="prop", room="Static Lane Yard", cover="cover maze")
    s.box("Props/Cannery Hatch", "gold", 660, 878, 12, 10, 0.1, base=VAULT_Y - 0.02, kind="prop",
          room="Cannery basement", where="P8 hatch (cyan ear, DC 13 Investigation)")


# ---------------------------------------------------------------- pass 4: cast + vault locks
def pass_cast_locks(s: Site) -> None:
    # the 17 named cast tokens: 12 Velvet Jackals + 5 neutrals
    for name, role, faction, mat, cx, cy, base, post in CAST:
        s.person(name, role, faction, mat, cx, cy, base, post)

    # vault door + 3 locks
    room = "The hidden Vault Room"
    s.box("Vault Room/Door", "vault_door", 652, 322, 26, 6, 2.2, base=VAULT_Y, kind="door",
          locked=True, locks=3, room=room)
    for n, item, where in VAULT_LOCK_ITEMS:
        s.box(f"Vault Room/Lock {n}", "lock", 657 + (n - 1) * 7, 326, 6, 4, 0.3,
              base=VAULT_Y + 1.1, kind="lock", lock=n, item=item, where=where, room=room)


PASSES = [
    (1, "shell", "Shell", "pass1_shell.glb",
     "District ground slab, 3 alleys (Rat Run, Bone Alley, Static Lane), 2 streets (Hush Street, "
     "Velvet Row), 11 block shells (floors and walls) and the hidden Vault Room under Club "
     "Halcyon with its tunnel from the Cannery.",
     pass_shell),
    (2, "fixtures", "Fixtures", "pass2_fixtures.glb",
     "Club Halcyon (dance floor, stage, DJ booth, main bar, east bar, chill room, breaker room), "
     "Hotel Velvet (lobby, lobby office, lift, hotel bar, penthouse floor), The Pit (cage, "
     "betting, bar, back office), Skyrail Station (3 platforms, ticket hall, newsstand), Garage "
     "Lift (5-car stack, lift), Canal Dock (water, skiff, boat lockers, sluice gate), Neon Arcade "
     "Market (4 stalls, ripperdoc chair, fence stall, lockers, noodle counters), Bone Alley "
     "Tenements (3 rows of 5 rooms), Subway Stair (stair landing, 3 vending machines), Cannery "
     "(10 lockers, loading bay, cold room), Bassment (cave floor, cave bar, cloakroom) and Static "
     "Lane Yard (3 containers).",
     pass_fixtures),
    (3, "props", "Props", "pass3_props.glb",
     "The 15 loot nodes (HAL-BAR, HAL-VIP, DJ, HUSH, OFFICE, PENT, PIT-SAFE, BASS-CLOAK, "
     "MKT-LOCKERS, CAN-LOCKERS and vault crates V1-V5), the 5 exfil pads (E1-E5), the 9 "
     "cut-through markers (P1-P9, P8 hidden), the 3 breaker boxes, street cover, Velvet Row "
     "steam vents, Static Lane Yard cover and the Cannery hatch.",
     pass_props),
    (4, "cast_locks", "Cast and vault locks", "pass4_cast_locks.glb",
     "The 17 named cast tokens (12 Velvet Jackals: Vanta Six, Rook Halloran, Moxie Cyan, Deacon "
     "Pale, Sister Static, Tally Vane, Gutter Saint, Nyx Caliber, Kilowatt Brask, Lace Marrow, "
     "Pup Mendoza, Old Cass; 5 neutrals: Mama Ocho, Splice, Toll, Wick, Inspector Vale) and the "
     "vault door with its 3 locks (Vault Key, Gate Code, Rave Override).",
     pass_cast_locks),
]


def build_all(out_dir: Path = OUT_DIR) -> dict:
    """Write the 4 stacked passes, the final model and the pass manifest."""
    out_dir.mkdir(parents=True, exist_ok=True)
    builder = GlbBuilder(palette=PALETTE,
                         generator="worldsmith-planner glb_export (make_club_district_glb)")
    site = Site(builder)
    entries: List[dict] = []
    prev = builder.stats()
    final_bytes = b""
    for number, slug, name, filename, adds, fn in PASSES:
        builder.pass_number = number
        fn(site)
        cur = builder.stats()
        builder.asset_extras = {
            "venue": "Nightshade Mile",
            "content": "club district raid map - 3D district model built in 4 generation passes",
            "pass": number,
            "pass_name": name,
            "units": "meters, Y up, right-handed",
            "scale": "1 map pixel = 0.05 m (district about 86 m x 48 m)",
            "generator": "python -m worldsmith_planner.make_club_district_glb",
        }
        data = builder.to_glb(scene_name=f"Nightshade Mile - Pass {number}: {name}")
        (out_dir / filename).write_bytes(data)
        entries.append({
            "pass": number,
            "slug": slug,
            "name": name,
            "file": filename,
            "adds": adds,
            "bytes": len(data),
            "sha256": hashlib.sha256(data).hexdigest(),
            "nodes_added": cur["nodes"] - prev["nodes"],
            "nodes_cumulative": cur["nodes"],
            "triangles_added": cur["triangles"] - prev["triangles"],
            "triangles_cumulative": cur["triangles"],
            "vertices_cumulative": cur["vertices"],
            "materials_cumulative": cur["materials"],
        })
        prev = cur
        final_bytes = data

    final_name = "nightshade_mile.glb"
    (out_dir / final_name).write_bytes(final_bytes)
    manifest = {
        "venue": "Nightshade Mile",
        "content": "club district raid map - 3D district model built in 4 generation passes",
        "generator": "python -m worldsmith_planner.make_club_district_glb",
        "format": "glTF 2.0 binary (.glb)",
        "units": "meters, Y up, right-handed",
        "scale": "1 map pixel = 0.05 m (district about 86 m x 48 m)",
        "passes": entries,
        "final": {
            "file": final_name,
            "equals_pass": entries[-1]["pass"],
            "pass_file": entries[-1]["file"],
            "bytes": len(final_bytes),
            "sha256": hashlib.sha256(final_bytes).hexdigest(),
        },
        "totals": {
            "nodes": prev["nodes"],
            "triangles": prev["triangles"],
            "vertices": prev["vertices"],
            "materials": prev["materials"],
        },
    }
    (out_dir / "passes.json").write_text(
        json.dumps(manifest, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    md = [
        "# Nightshade Mile - GLB generation passes",
        "",
        "3D district model of the Nightshade Mile club district in glTF 2.0 binary format (.glb).",
        "Every pass is a full model: it holds all earlier passes plus new content.",
        "Metres, Y up. 11 blocks (B1-B11), 3 alleys, 2 streets, 5 exfil pads, 9 cut-throughs.",
        "The hidden Vault Room sits one level down (Y = -3.6 m) under Club Halcyon (B2).",
        "",
        "| Pass | File | Adds | Nodes (+added) | Triangles | Size |",
        "|---|---|---|---|---|---|",
    ]
    for e in entries:
        md.append(
            f"| {e['pass']} - {e['name']} | `{e['file']}` | {e['adds']} | "
            f"{e['nodes_cumulative']} (+{e['nodes_added']}) | {e['triangles_cumulative']} | {e['bytes']} B |"
        )
    md += [
        "",
        f"Final model: `{final_name}` (same bytes as pass {entries[-1]['pass']}, "
        f"{len(final_bytes)} bytes, sha256 `{manifest['final']['sha256'][:16]}...`).",
        "",
        "Regenerate: `python -m worldsmith_planner.make_club_district_glb`",
        "",
        "View: open any `.glb` in a glTF viewer (Blender, Windows 3D Viewer, gltf-viewer.donmccurdy.com).",
        "Node names and extras (block, room, kind, cast, exfil, loot, lock, pass) carry the plan data.",
        "",
    ]
    (out_dir / "passes.md").write_text("\n".join(md), encoding="utf-8")
    return manifest


def main() -> None:
    manifest = build_all()
    for e in manifest["passes"]:
        print(f"Wrote {OUT_DIR / e['file']} ({e['bytes']} bytes, pass {e['pass']} - {e['name']}: "
              f"{e['nodes_added']} nodes added, {e['nodes_cumulative']} cumulative)")
    print(f"Wrote {OUT_DIR / manifest['final']['file']} ({manifest['final']['bytes']} bytes)")
    print(f"Wrote {OUT_DIR / 'passes.json'} and {OUT_DIR / 'passes.md'}")


if __name__ == "__main__":
    main()
