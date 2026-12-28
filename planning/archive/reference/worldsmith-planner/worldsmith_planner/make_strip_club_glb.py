"""Build GLB 3D models of the Tiddy Mountain strip club in generation passes.

Every pass is a full .glb that holds all earlier passes plus new content:

  Pass 1  Shell      floors, walls, slabs, stairs and the 22 back rooms: the 2 very
                     large rooms, foyer, halls, 15 small rooms, 4 restrooms, and
                     the lower Dead-End Hall Wing (Hall 1 + Hall 2)
  Pass 2  Fixtures   main stage, runway, poles, DJ booth, bars, stage 2, restroom
                     stalls and sinks, and the fixtures of the small rooms
  Pass 3  Furniture  tables, chairs, bar stools, banquette booths, waiting seats
  Pass 4  Cast       the 21 named staff posts and the 22 locked hall doors

Writes into tiddy_mountains/glb/:
  pass1_shell.glb, pass2_fixtures.glb, pass3_furniture.glb, pass4_cast_doors.glb,
  tiddy_mountains.glb (final, same bytes as pass 4), passes.json, passes.md

Coordinates come from the floor plan in make_strip_club_map.py:
1 map pixel = 0.1 ft = 0.03048 m. Y is up. The Dead-End Hall Wing is one storey
below the main floor (Y = -3.4 m).
"""

from __future__ import annotations

import hashlib
import json
import math
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

from .glb_export import GlbBuilder, glb_summary

OUT_DIR = Path("tiddy_mountains/glb")

# ---------------------------------------------------------------- geometry scale
OX, OY = 760.0, 760.0   # map pixel that becomes world (0, 0)
S = 0.03048             # metres per map pixel (1 px = 0.1 ft)
WALL_H = 3.2            # main rooms and halls
SMALL_H = 3.0           # small rooms and restrooms
WING_Y = -3.4           # floor level of the lower Dead-End Hall Wing
WING_H = 2.9
BACK_H = 2.5
WALL_T = 0.22

# ---------------------------------------------------------------- materials
PALETTE: Dict[str, Any] = {
    "slab": {"color": "#18121f", "roughness": 0.95},
    "floor_main": {"color": "#2a1220", "roughness": 0.75},
    "floor_lounge": {"color": "#211530", "roughness": 0.75},
    "floor_hall": {"color": "#1c1c28", "roughness": 0.85},
    "floor_small": {"color": "#241a2a", "roughness": 0.85},
    "floor_rest": {"color": "#122630", "roughness": 0.7},
    "floor_wing_hall": {"color": "#2a2a3a", "roughness": 0.85},
    "floor_back": {"color": "#1e1828", "roughness": 0.9},
    "wall_a": {"color": "#6a2644", "roughness": 0.85},
    "wall_b": {"color": "#4a2a70", "roughness": 0.85},
    "wall_hall": {"color": "#46465e", "roughness": 0.9},
    "wall_small": {"color": "#64503e", "roughness": 0.9},
    "wall_rest": {"color": "#2c5e78", "roughness": 0.8},
    "wall_wing": {"color": "#4c4866", "roughness": 0.9},
    "wall_back": {"color": "#4a3e54", "roughness": 0.9},
    "wall_gold": {"color": "#8a6a3a", "roughness": 0.6, "metallic": 0.2},
    "stairs": {"color": "#5a5470", "roughness": 0.8},
    "stage": {"color": "#9a2450", "roughness": 0.6},
    "stage_b": {"color": "#5230a0", "roughness": 0.6},
    "pole": {"color": "#ffd25a", "emissive": "#6a4a10", "metallic": 0.6, "roughness": 0.3},
    "trim": {"color": "#ffd25a", "roughness": 0.4, "metallic": 0.4},
    "bar": {"color": "#5a3c52", "roughness": 0.6},
    "bar_back": {"color": "#3a2438", "roughness": 0.7},
    "dj": {"color": "#3c2660", "roughness": 0.6},
    "counter": {"color": "#3a2c3c", "roughness": 0.8},
    "furniture": {"color": "#3e2c3c", "roughness": 0.85},
    "rest_fixture": {"color": "#24506a", "roughness": 0.5},
    "porcelain": {"color": "#c8d8e0", "roughness": 0.4},
    "table_top": {"color": "#7c3e5c", "roughness": 0.55},
    "table_base": {"color": "#2c1a26", "roughness": 0.8},
    "seat": {"color": "#ffcf6a", "roughness": 0.7},
    "booth": {"color": "#8a3256", "roughness": 0.7},
    "bench": {"color": "#52344e", "roughness": 0.8},
    "monitor": {"color": "#2a8ab0", "emissive": "#0e3a4c", "roughness": 0.3},
    "cot": {"color": "#b8d4e0", "roughness": 0.8},
    "podium": {"color": "#6a5430", "roughness": 0.6},
    "ice": {"color": "#bfefff", "emissive": "#2a4a5a", "roughness": 0.2},
    "door_locked": {"color": "#9a6626", "roughness": 0.6},
    "lock": {"color": "#ffd25a", "emissive": "#5a3a08", "roughness": 0.3, "metallic": 0.6},
    "staff_owner": {"color": "#ffd25a", "roughness": 0.6},
    "staff_bar": {"color": "#ffb84a", "roughness": 0.6},
    "staff_server": {"color": "#ff9fc0", "roughness": 0.6},
    "staff_dancer": {"color": "#ff4a8a", "emissive": "#3a0a1c", "roughness": 0.5},
    "staff_security": {"color": "#6ac8ff", "roughness": 0.6},
    "staff_host": {"color": "#ffe08a", "roughness": 0.6},
    "staff_dj": {"color": "#c8a0ff", "roughness": 0.6},
}

# ---------------------------------------------------------------- floor-plan data
# (node, label, x, y, w, h, floor material, wall material, wall height)
# Rooms share their partition walls (no gaps between neighbours): each rect starts
# where the previous one ends, so the 3D shell is one continuous block.
ROOMS_MAIN = [
    ("Grand Stage Hall", "Grand Stage Hall (very large room A)", 360, 100, 690, 520, "floor_main", "wall_a", WALL_H),
    ("Velvet Lounge", "Velvet Lounge (very large room B)", 1050, 100, 450, 520, "floor_lounge", "wall_b", WALL_H),
    ("Entrance Foyer", "Entrance Foyer", 80, 100, 280, 520, "floor_hall", "wall_hall", WALL_H),
    ("Central Hall", "Central Hall", 80, 620, 1420, 92, "floor_hall", "wall_hall", WALL_H),
    ("Back of House Hall", "Back-of-House Staff Hall", 80, 860, 1100, 46, "floor_hall", "wall_hall", WALL_H),
]
ROOMS_SMALL = [
    ("VIP Room 1", "VIP Room 1", 80, 712, 150, 148, "floor_small"),
    ("VIP Room 2", "VIP Room 2", 230, 712, 150, 148, "floor_small"),
    ("VIP Room 3", "VIP Room 3", 380, 712, 150, 148, "floor_small"),
    ("VIP Room 4", "VIP Room 4", 530, 712, 150, 148, "floor_small"),
    ("Champagne Room", "Champagne Room", 680, 712, 140, 148, "floor_small"),
    ("Dressing Room", "Dressing Room", 820, 712, 180, 148, "floor_small"),
    ("Manager's Office", "Manager's Office", 1000, 712, 180, 148, "floor_small"),
    ("Dance Booth 1", "Private Dance Booth 1", 80, 906, 115, 134, "floor_small"),
    ("Dance Booth 2", "Private Dance Booth 2", 195, 906, 115, 134, "floor_small"),
    ("Dance Booth 3", "Private Dance Booth 3", 310, 906, 115, 134, "floor_small"),
    ("Stockroom", "Stockroom", 425, 906, 165, 134, "floor_small"),
    ("Kitchen", "Kitchen / Bar-back", 590, 906, 165, 134, "floor_small"),
    ("Staff Break Room", "Staff Break Room", 755, 906, 155, 134, "floor_small"),
    ("First Aid Room", "First Aid Room", 910, 906, 135, 134, "floor_small"),
    ("Security CCTV", "Security / CCTV Room", 1045, 906, 135, 134, "floor_small"),
]
ROOMS_REST = [
    ("Restroom Mens", "Men's Restroom", 1188, 720, 112, 122),
    ("Restroom Womens", "Women's Restroom", 1370, 720, 122, 122),
    ("Restroom AllGender", "All-Gender Restroom", 1188, 900, 112, 132),
    ("Restroom Staff", "Staff Restroom", 1370, 900, 122, 132),
]

HALL1_TOP = [275, 312, 505, 560, 745, 790, 930]
HALL1_BOTTOM = [150, 255, 300, 405, 620, 665, 835, 880, 1000]
HALL2_LEFT = [1320, 1372, 1440]
HALL2_RIGHT = [1300, 1410, 1470]

HALL_A_TABLES = [(500, 250), (500, 340), (500, 430), (570, 530), (660, 480), (770, 500),
                 (860, 560), (820, 320), (880, 400), (940, 330), (930, 230)]
HALL_A_BOOTHS = [(1012, 250), (1012, 330), (1012, 410), (1012, 490)]
HALL_A_STOOLS = [(452, round(252 + i * 31.25, 2)) for i in range(9)]
LOUNGE_TABLES = [(1125, 300), (1180, 505), (1285, 340), (1440, 300), (1435, 500)]
LOUNGE_BOOTHS = [(1110, 566), (1300, 566), (1415, 566)]
LOUNGE_STOOLS = [(1170 + i * 46, 379) for i in range(6)] + [(1170 + i * 46, 459) for i in range(6)]
VIP_CENTERS = [150, 300, 450, 600]
DANCE_BOOTH_CENTERS = [132, 247, 362]


def _back_rooms() -> List[dict]:
    """22 back rooms behind the hall-wing doors (codes A1-A7, B1-B9, C1-C3, D1-D3)."""
    rooms: List[dict] = []
    for i, cx in enumerate(HALL1_TOP, 1):
        rooms.append({"code": f"A{i}", "hall": "Hall 1", "side": "north", "cx": cx, "cy": 1210,
                      "x": cx - 15, "y": 1140, "w": 30, "h": 70})
    for i, cx in enumerate(HALL1_BOTTOM, 1):
        rooms.append({"code": f"B{i}", "hall": "Hall 1", "side": "south", "cx": cx, "cy": 1275,
                      "x": cx - 15, "y": 1275, "w": 30, "h": 70})
    for i, cy in enumerate(HALL2_LEFT, 1):
        rooms.append({"code": f"C{i}", "hall": "Hall 2", "side": "west", "cx": 470, "cy": cy,
                      "x": 400, "y": cy - 15, "w": 70, "h": 30})
    for i, cy in enumerate(HALL2_RIGHT, 1):
        rooms.append({"code": f"D{i}", "hall": "Hall 2", "side": "east", "cx": 530, "cy": cy,
                      "x": 530, "y": cy - 15, "w": 70, "h": 30})
    return rooms


BACK_ROOMS = _back_rooms()

# (name, role, map x, map y, floor level, post)
STAFF_POSTS = [
    ("Donnie Draco", "owner", 1080, 818, 0.0, "Manager's Office"),
    ("Vesper", "bar", 399, 320, 0.0, "Main Bar, Grand Stage Hall"),
    ("Cassis", "bar", 399, 450, 0.0, "Main Bar, Grand Stage Hall"),
    ("Marnie", "bar", 1340, 470, 0.0, "Velvet Bar, Velvet Lounge"),
    ("Cherry", "server", 850, 445, 0.0, "Grand Stage Hall floor"),
    ("Pippa", "server", 1285, 529, 0.0, "Velvet Lounge floor"),
    ("Vex", "dj", 954, 192, 0.0, "DJ booth"),
    ("Neon", "dj", 552, 196, 0.0, "Main Stage (stage manager)"),
    ("Hilde", "security", 1090, 1014, 0.0, "Security / CCTV room"),
    ("Greta", "security", 950, 588, 0.0, "Grand Stage Hall floor"),
    ("Onyx", "security", 800, 883, 0.0, "Back-of-House Staff Hall"),
    ("Bruno", "security", 220, 62, 0.0, "front entrance (outside)"),
    ("Otis", "security", 45, 882, 0.0, "back exit (outside)"),
    ("Penny", "host", 307, 204, 0.0, "Coat check, foyer"),
    ("Sable", "host", 225, 282, 0.0, "Host podium, foyer"),
    ("Sapphire", "dancer", 675, 196, 0.45, "Main Stage (lead)"),
    ("Cherry Noir", "dancer", 755, 196, 0.45, "Main Stage"),
    ("Lola Lumen", "dancer", 1185, 262, 0.0, "Velvet Lounge floor"),
    ("Ivy Volt", "dancer", 715, 300, 0.45, "Runway"),
    ("Dahlia Dusk", "dancer", 1285, 212, 0.45, "Stage 2"),
    ("Ruby Static", "dancer", 247, 1012, 0.0, "Private Dance Booths"),
]


def wx(px: float) -> float:
    return (px - OX) * S


def wz(py: float) -> float:
    return (py - OY) * S


class Venue:
    """Small map-pixel front end over GlbBuilder."""

    def __init__(self, builder: GlbBuilder) -> None:
        self.b = builder

    def box(self, node: str, material: str, x: float, y: float, w: float, d: float, h: float,
            base: float = 0.0, kind: str = "fixture", room: Optional[str] = None, **extra: Any) -> None:
        """Box from a map-pixel footprint (top-left x,y and w,d in px); base = bottom height."""
        self.b.add_box(node, material, (wx(x + w / 2.0), base + h / 2.0, wz(y + d / 2.0)),
                       (w * S, h, d * S))
        self.b.node(node, self._extras(kind, room, extra))

    def floor(self, node: str, material: str, x: float, y: float, w: float, d: float,
              top: float = 0.0, thick: float = 0.2, room: Optional[str] = None) -> None:
        self.box(node, material, x, y, w, d, thick, base=top - thick, kind="floor", room=room)

    def walls(self, node: str, material: str, x: float, y: float, w: float, d: float,
              level: float = 0.0, height: float = WALL_H, t: float = WALL_T, sides: str = "NESW",
              room: Optional[str] = None) -> None:
        x0, x1 = wx(x), wx(x + w)
        z0, z1 = wz(y), wz(y + d)
        cy = level + height / 2.0
        extras = self._extras("wall", room, {})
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
            kind: str = "fixture", room: Optional[str] = None, **extra: Any) -> None:
        self.b.add_cylinder(node, material, (wx(cx), base, wz(cy)), radius, height,
                            segments=segments, top_radius=top_radius)
        self.b.node(node, self._extras(kind, room, extra))

    def sphere(self, node: str, material: str, cx: float, cy: float, base_y: float, radius: float,
               kind: str = "fixture", room: Optional[str] = None, **extra: Any) -> None:
        self.b.add_sphere(node, material, (wx(cx), base_y, wz(cy)), radius)
        self.b.node(node, self._extras(kind, room, extra))

    @staticmethod
    def _extras(kind: str, room: Optional[str], extra: dict) -> dict:
        out: Dict[str, Any] = {"kind": kind}
        if room:
            out["room"] = room
        out.update(extra)
        return out

    # -- furniture helpers ---------------------------------------------- #
    def table(self, node: str, cx: float, cy: float, seats: int = 4, radius_px: float = 12,
              level: float = 0.0, room: Optional[str] = None, code: Optional[str] = None,
              bucket: bool = False) -> None:
        top_r = max(radius_px * S, 0.27)
        info: Dict[str, Any] = {"furniture": "table", "seats": seats}
        if code:
            info["code"] = code
        self.cyl(node, "table_base", cx, cy, 0.07, 0.72, base=level, segments=12,
                 kind="furniture", room=room, **info)
        self.cyl(node, "table_top", cx, cy, top_r, 0.05, base=level + 0.72, segments=24,
                 kind="furniture", room=room, **info)
        for i in range(seats):
            ang = math.radians(-90 + i * 360.0 / seats + 45)
            sx = cx + (radius_px + 13) * math.cos(ang)
            sy = cy + (radius_px + 13) * math.sin(ang)
            self.cyl(node, "seat", sx, sy, 0.19, 0.46, base=level, segments=12,
                     kind="furniture", room=room, **info)
        if bucket:
            self.cyl(node, "ice", cx, cy - 8, 0.11, 0.26, base=level + 0.77, segments=16,
                     kind="furniture", room=room, furniture="ice bucket", code=code or "")

    def booth(self, node: str, cx: float, cy: float, room: Optional[str] = None,
              code: Optional[str] = None) -> None:
        x0, y0 = cx - 28, cy - 17
        info: Dict[str, Any] = {"furniture": "booth", "seats": 2}
        if code:
            info["code"] = code
        self.box(node, "booth", x0, y0, 56, 8, 0.95, room=room, kind="furniture", **info)
        self.box(node, "table_top", x0 + 6, y0 + 14, 44, 14, 0.06, base=0.71,
                 room=room, kind="furniture", **info)
        for lx in (x0 + 12, x0 + 44):
            self.cyl(node, "table_base", lx, y0 + 21, 0.04, 0.71, segments=8,
                     room=room, kind="furniture", **info)
        for sx in (x0 + 10, x0 + 46):
            self.cyl(node, "seat", sx, y0 + 29, 0.16, 0.46, segments=12,
                     room=room, kind="furniture", **info)

    def stool(self, node: str, cx: float, cy: float, level: float = 0.0,
              room: Optional[str] = None, code: Optional[str] = None) -> None:
        info: Dict[str, Any] = {"furniture": "stool"}
        if code:
            info["code"] = code
        self.cyl(node, "table_base", cx, cy, 0.045, 0.70, base=level, segments=8,
                 kind="furniture", room=room, **info)
        self.cyl(node, "seat", cx, cy, 0.19, 0.09, base=level + 0.70, segments=14,
                 kind="furniture", room=room, **info)

    def person(self, name: str, role: str, cx: float, cy: float, level: float = 0.0,
               post: str = "") -> None:
        node = f"Staff/{name}"
        mat = f"staff_{role}"
        info = {"kind": "staff", "staff": name, "role": role, "post": post}
        self.b.node(node, info)
        self.cyl(node, mat, cx, cy, 0.21, 1.25, base=level + 0.02, segments=12, **info)
        self.sphere(node, mat, cx, cy, level + 1.47, 0.17, **info)


# ---------------------------------------------------------------- pass 1: shell
def pass_shell(v: Venue) -> None:
    # exterior steps (front entrance and back exit)
    v.floor("Exterior/Front step", "floor_hall", 150, 40, 140, 40, top=0.0, room="Outside (front door)")
    v.floor("Exterior/Back step", "floor_hall", 20, 862, 50, 40, top=0.0, room="Outside (back exit)")
    # building base slabs
    v.box("Building/Main floor slab", "slab", 60, 80, 1480, 965, 0.2, base=-0.4, kind="slab")
    v.box("Hall Wing/Base slab", "slab", 70, 1055, 1000, 490, 0.25, base=WING_Y - 0.33, kind="slab")

    # main floor rooms
    for node, label, x, y, w, h, fmat, wmat, wh in ROOMS_MAIN:
        v.floor(f"{node}/Floor", fmat, x, y, w, h, top=0.0, room=label)
        v.walls(f"{node}/Walls", wmat, x, y, w, h, level=0.0, height=wh, room=label)
    # Restroom Hall sits slightly lower so the restroom floors read on top of it
    v.floor("Restroom Hall/Floor", "floor_hall", 1180, 712, 320, 328, top=-0.02, room="Restroom Hall")
    v.walls("Restroom Hall/Walls", "wall_hall", 1180, 712, 320, 328, level=-0.02, height=WALL_H,
            room="Restroom Hall")
    # 15 small rooms
    for node, label, x, y, w, h, fmat in ROOMS_SMALL:
        v.floor(f"{node}/Floor", fmat, x, y, w, h, top=0.0, room=label)
        v.walls(f"{node}/Walls", "wall_small", x, y, w, h, level=0.0, height=SMALL_H, room=label)
    # 4 restrooms
    for node, label, x, y, w, h in ROOMS_REST:
        v.floor(f"{node}/Floor", "floor_rest", x, y, w, h, top=0.0, room=label)
        v.walls(f"{node}/Walls", "wall_rest", x, y, w, h, level=0.0, height=SMALL_H, room=label)

    # lower Dead-End Hall Wing: Hall 1 (long, east dead end) and Hall 2 (south dead end)
    v.floor("Hall 1/Floor", "floor_wing_hall", 100, 1210, 940, 65, top=WING_Y, thick=0.08,
            room="Hall 1 (long hall, dead end east)")
    v.walls("Hall 1/Walls", "wall_wing", 100, 1210, 940, 65, level=WING_Y, height=WING_H, t=0.2,
            sides="ESW", room="Hall 1 (long hall, dead end east)")
    # north wall, open at x 100-165 where the stairs land in Hall 1
    v.box("Hall 1/Walls", "wall_wing", 165, 1210, 875, 0.2 / S, WING_H, base=WING_Y, kind="wall",
          room="Hall 1 (long hall, dead end east)")
    v.floor("Hall 2/Floor", "floor_wing_hall", 470, 1275, 60, 245, top=WING_Y, thick=0.08,
            room="Hall 2 (long branch, dead end south)")
    v.walls("Hall 2/Walls", "wall_wing", 470, 1275, 60, 245, level=WING_Y, height=WING_H, t=0.2,
            sides="ESW", room="Hall 2 (long branch, dead end south)")

    # 22 back rooms behind the hall doors
    for br in BACK_ROOMS:
        code = br["code"]
        room = f"Back room {code} ({br['hall']}, {br['side']} side)"
        node = f"Back Room {code}"
        v.floor(f"{node}/Floor", "floor_back", br["x"], br["y"], br["w"], br["h"], top=WING_Y,
                thick=0.06, room=room)
        v.walls(f"{node}/Walls", "wall_back", br["x"], br["y"], br["w"], br["h"], level=WING_Y,
                height=BACK_H, t=0.15, room=room)
        v.b.node(f"{node}/Floor", {"kind": "floor", "back_room": code})

    # stairs: top landing on the south edge of the main floor, flight down to Hall 1
    stair_room = "Stairs (wing to main floor)"
    v.box("Stairs/Landing", "stairs", 100, 1045, 60, 20, 0.25, base=-0.25, kind="fixture", room=stair_room)
    steps = 12
    rise = (0.0 - WING_Y) / steps
    run = (1195 - 1065) / steps
    for i in range(steps):
        y_hi = 1195 - i * run
        v.box("Stairs/Flight", "stairs", 100, y_hi - run, 60, run, (i + 1) * rise, base=WING_Y,
              kind="fixture", room=stair_room, step=i + 1)


# ---------------------------------------------------------------- pass 2: fixtures
def pass_fixtures(v: Venue) -> None:
    ra = "Grand Stage Hall"
    # main stage + runway + poles
    v.box(f"{ra}/Main stage", "stage", 560, 150, 310, 90, 0.45, room=ra, furniture="stage")
    # gold lip on the stage front face, split around the runway
    for lx, lw in ((560, 118), (752, 118)):
        v.box(f"{ra}/Main stage", "trim", lx, 240, lw, 2, 0.40, base=0.05, room=ra, furniture="stage lip")
    for px in (640, 715, 790):
        v.cyl(f"{ra}/Main stage", "pole", px, 204, 0.05, 2.5, base=0.45, segments=12,
              room=ra, furniture="pole")
    v.box(f"{ra}/Runway", "stage", 678, 240, 74, 164, 0.45, room=ra, furniture="runway")
    for py in (268, 388):
        v.cyl(f"{ra}/Runway", "pole", 715, py, 0.04, 2.3, base=0.45, segments=12,
              room=ra, furniture="pole")
    for ry in (270, 300, 330, 360):
        for rx in (668, 762):
            v.cyl(f"{ra}/Runway rail", "trim", rx, ry, 0.045, 0.95, segments=10,
                  room=ra, furniture="rail post")
    # DJ booth
    v.box(f"{ra}/DJ booth", "dj", 890, 120, 128, 58, 1.1, room=ra, furniture="dj booth")
    v.box(f"{ra}/DJ booth", "counter", 886, 116, 136, 3, 0.06, base=1.1, room=ra, furniture="dj booth top")
    # Main Bar and back bar
    v.box(f"{ra}/Main bar", "bar", 410, 240, 24, 280, 1.1, room=ra, furniture="bar")
    v.box(f"{ra}/Main bar", "trim", 408, 240, 28, 280, 0.05, base=1.1, room=ra, furniture="bar top")
    v.box(f"{ra}/Back bar", "bar_back", 392, 240, 6, 280, 1.9, room=ra, furniture="back bar")

    rb = "Velvet Lounge"
    # Stage 2 (round) + steps + pole
    v.cyl(f"{rb}/Stage 2", "stage_b", 1285, 212, 54 * S, 0.45, segments=32, room=rb, furniture="stage")
    v.cyl(f"{rb}/Stage 2", "trim", 1285, 212, 41 * S, 0.03, base=0.45, segments=32,
          room=rb, furniture="stage ring")
    v.cyl(f"{rb}/Stage 2", "pole", 1285, 212, 0.05, 2.4, base=0.45, segments=12,
          room=rb, furniture="pole")
    v.box(f"{rb}/Stage 2 steps", "stage_b", 1269, 266, 32, 44, 0.22, room=rb, furniture="steps")
    # oval Velvet Bar (stadium shape) + back bar
    v.box(f"{rb}/Velvet bar", "bar", 1150, 392, 270, 54, 1.1, room=rb, furniture="bar")
    v.box(f"{rb}/Velvet bar", "trim", 1150, 392, 270, 54, 0.05, base=1.1, room=rb, furniture="bar top")
    for bx in (1150, 1420):
        v.cyl(f"{rb}/Velvet bar", "bar", bx, 419, 27 * S, 1.1, segments=24, room=rb, furniture="bar")
        v.cyl(f"{rb}/Velvet bar", "trim", bx, 419, 27 * S, 0.05, base=1.1, segments=24,
              room=rb, furniture="bar top")
    v.box(f"{rb}/Back bar", "bar_back", 1170, 383, 230, 7, 1.6, room=rb, furniture="back bar")

    # entrance foyer
    rf = "Entrance Foyer"
    v.box(f"{rf}/Security desk", "counter", 100, 140, 96, 40, 1.05, room=rf, furniture="security desk")
    v.box(f"{rf}/Coat check", "counter", 270, 140, 74, 52, 1.2, room=rf, furniture="coat check")
    v.cyl(f"{rf}/Host podium", "podium", 225, 260, 11 * S, 1.1, segments=16, room=rf, furniture="podium")
    for lx in (197.5, 242.5):
        v.box(f"{rf}/Main entrance doors", "trim", lx - 20.5, 96, 41, 6, 2.2,
              base=0.0, room=rf, furniture="main entrance leaf")

    # restroom stalls and sinks
    for node, label, x, y, w, h in ROOMS_REST:
        sw = (w - 20) / 2.0
        for i in range(2):
            sx = x + 10 + i * sw
            v.box(f"{node}/Stalls", "rest_fixture", sx + 3, y + 28, sw - 8, 8, 1.9,
                  room=label, furniture="stall partition")
            v.box(f"{node}/Toilets", "porcelain", sx + sw / 2 - 12, y + 40, 24, 16, 0.42,
                  room=label, furniture="toilet")
        for i in range(2):
            sx = x + w * (0.32 + 0.36 * i)
            v.box(f"{node}/Sinks", "porcelain", sx - 14, y + h - 24, 28, 14, 0.85,
                  room=label, furniture="sink")

    # VIP rooms + Champagne Room banquettes
    for i, cx in enumerate(VIP_CENTERS, 1):
        room = f"VIP Room {i}"
        v.box(f"{room}/Banquette", "booth", cx - 44, 830, 88, 8, 0.95, room=room, furniture="banquette")
    v.box("Champagne Room/Banquette", "booth", 700, 834, 90, 8, 0.95,
          room="Champagne Room", furniture="banquette")
    # dressing room
    for i in range(3):
        x0 = 836 + i * 50
        v.box("Dressing Room/Vanities", "furniture", x0, 766, 36, 34, 0.85,
              room="Dressing Room", furniture="vanity")
        v.box("Dressing Room/Mirrors", "monitor", x0 + 3, 766, 30, 2, 0.6, base=0.85,
              room="Dressing Room", furniture="mirror")
    v.box("Dressing Room/Racks", "furniture", 836, 814, 134, 12, 1.5,
          room="Dressing Room", furniture="racks")
    # manager's office
    v.box("Manager's Office/Desk", "counter", 1030, 762, 96, 34, 0.78,
          room="Manager's Office", furniture="desk")
    v.box("Manager's Office/Safe", "wall_gold", 1128, 820, 28, 30, 0.9,
          room="Manager's Office", furniture="safe")
    # dance booth benches
    for n, cx in enumerate(DANCE_BOOTH_CENTERS, 1):
        room = f"Dance Booth {n}"
        v.box(f"{room}/Bench", "booth", cx - 36, 948, 72, 8, 0.9, room=room, furniture="bench")
    # stockroom shelves
    for i in range(4):
        v.box("Stockroom/Shelves", "furniture", 438 + i * 34, 962, 24, 44, 1.9,
              room="Stockroom", furniture="shelf")
    # kitchen / bar-back
    v.box("Kitchen/Back bar", "bar", 602, 952, 130, 14, 1.9, room="Kitchen", furniture="back bar")
    v.box("Kitchen/Counter", "counter", 602, 980, 130, 12, 0.95, room="Kitchen", furniture="counter")
    v.box("Kitchen/Sink", "porcelain", 602, 1004, 56, 16, 0.85, room="Kitchen", furniture="sink")
    # first aid room
    v.box("First Aid Room/Cot", "cot", 926, 962, 26, 54, 0.55, room="First Aid Room", furniture="cot")
    v.box("First Aid Room/Cabinet", "counter", 984, 952, 24, 18, 1.2,
          room="First Aid Room", furniture="cabinet")
    # security / CCTV
    v.box("Security CCTV/Console", "counter", 1055, 978, 84, 16, 0.9,
          room="Security CCTV", furniture="console")
    for i in range(3):
        v.box("Security CCTV/Monitors", "monitor", 1055 + i * 28, 976, 22, 2, 0.5, base=0.9,
              room="Security CCTV", furniture="monitor")


# ---------------------------------------------------------------- pass 3: furniture
def pass_furniture(v: Venue) -> None:
    ra = "Grand Stage Hall"
    for i, (cx, cy) in enumerate(HALL_A_TABLES, 1):
        v.table(f"{ra}/Table T{i}", cx, cy, seats=4, radius_px=12, room=ra, code=f"T{i}")
    for i, (cx, cy) in enumerate(HALL_A_BOOTHS, 1):
        v.booth(f"{ra}/Booth B{i}", cx, cy, room=ra, code=f"B{i}")
    for i, (sx, sy) in enumerate(HALL_A_STOOLS, 1):
        v.stool(f"{ra}/Bar stools", sx, sy, room=ra, code=f"S{i}")

    rb = "Velvet Lounge"
    for i, (cx, cy) in enumerate(LOUNGE_TABLES, 1):
        v.table(f"{rb}/Table L{i}", cx, cy, seats=4, radius_px=12, room=rb, code=f"L{i}")
    for i, (cx, cy) in enumerate(LOUNGE_BOOTHS, 1):
        v.booth(f"{rb}/Booth LB{i}", cx, cy, room=rb, code=f"LB{i}")
    for i, (sx, sy) in enumerate(LOUNGE_STOOLS, 1):
        row = "north" if i <= 6 else "south"
        v.stool(f"{rb}/Bar stools ({row} row)", sx, sy, room=rb, code=f"S{i}")

    for i, cx in enumerate(VIP_CENTERS, 1):
        room = f"VIP Room {i}"
        v.table(f"{room}/Table", cx, 790, seats=4, radius_px=11, room=room, code=f"V{i}")
    v.table("Champagne Room/Table", 745, 790, seats=4, radius_px=12, room="Champagne Room",
            code="CH1", bucket=True)
    for n, cx in enumerate(DANCE_BOOTH_CENTERS, 1):
        room = f"Dance Booth {n}"
        v.table(f"{room}/Table", cx, 985, seats=2, radius_px=9, room=room, code=f"DB{n}")
    v.table("Staff Break Room/Table", 827, 978, seats=4, radius_px=12,
            room="Staff Break Room", code="BR1")

    # foyer waiting seats (2 benches, 8 seats each)
    rf = "Entrance Foyer"
    for ry in (480, 512):
        v.box(f"{rf}/Waiting seats", "bench", 100, ry, 236, 14, 0.45, room=rf,
              kind="furniture", furniture="bench")
        for i in range(8):
            v.cyl(f"{rf}/Waiting seats", "seat", 116 + i * 29, ry + 24, 0.15, 0.46,
                  segments=12, room=rf, kind="furniture", furniture="seat")


# ---------------------------------------------------------------- pass 4: cast + locked doors
def _locked_doors(v: Venue) -> None:
    """22 doors on the hall walls, locked from the hall side."""
    door_h = 2.2
    for br in BACK_ROOMS:
        code, hall, side = br["code"], br["hall"], br["side"]
        node = f"{hall}/Door {code}"
        cy = WING_Y + door_h / 2.0
        info = {"kind": "door", "door": code, "hall": hall, "locked": True,
                "locked_side": "hall", "opens_from": f"Back room {code}",
                "room": f"{hall} (dead-end hall)"}
        if side == "north":
            cx, cz = wx(br["cx"]), wz(1210) + 0.10
            v.b.add_box(node, "door_locked", (cx, cy, cz), (1.0, door_h, 0.12))
            v.b.add_box(f"{node} lock", "lock", (cx, WING_Y + 1.05, cz), (0.10, 0.18, 0.30))
        elif side == "south":
            cx, cz = wx(br["cx"]), wz(1275) - 0.10
            v.b.add_box(node, "door_locked", (cx, cy, cz), (1.0, door_h, 0.12))
            v.b.add_box(f"{node} lock", "lock", (cx, WING_Y + 1.05, cz), (0.10, 0.18, 0.30))
        elif side == "west":
            cx, cz = wx(470) + 0.10, wz(br["cy"])
            v.b.add_box(node, "door_locked", (cx, cy, cz), (0.12, door_h, 1.0))
            v.b.add_box(f"{node} lock", "lock", (cx, WING_Y + 1.05, cz), (0.30, 0.18, 0.10))
        else:  # east
            cx, cz = wx(530) - 0.10, wz(br["cy"])
            v.b.add_box(node, "door_locked", (cx, cy, cz), (0.12, door_h, 1.0))
            v.b.add_box(f"{node} lock", "lock", (cx, WING_Y + 1.05, cz), (0.30, 0.18, 0.10))
        v.b.node(node, info)
        v.b.node(f"{node} lock", dict(info, kind="lock"))


def pass_cast_doors(v: Venue) -> None:
    _locked_doors(v)
    for name, role, cx, cy, level, post in STAFF_POSTS:
        v.person(name, role, cx, cy, level=level, post=post)


PASSES = [
    (1, "shell", "Shell", "pass1_shell.glb",
     "Floors, walls, slabs, stairs and the 22 back rooms: 2 very large rooms, entrance foyer, "
     "central hall, back-of-house hall, restroom hall, 15 small rooms, 4 restrooms and the lower "
     "Dead-End Hall Wing with Hall 1 and Hall 2.", pass_shell),
    (2, "fixtures", "Fixtures", "pass2_fixtures.glb",
     "Main stage, runway, poles and rail posts, DJ booth, Main Bar and back bar, Stage 2, oval "
     "Velvet Bar, security desk, coat check, host podium, entrance doors, restroom stalls and "
     "sinks, and the fixtures of the small rooms (vanities, desk, safe, shelves, kitchen, cot, "
     "CCTV console, benches, banquettes).", pass_fixtures),
    (3, "furniture", "Furniture", "pass3_furniture.glb",
     "Tables and chairs (T1-T11, L1-L5, VIP 1-4, Champagne, 3 dance booths, break room), "
     "banquette booths (B1-B4, LB1-LB3), 9 Main Bar stools, 12 Velvet Bar stools and the 16 "
     "foyer waiting seats.", pass_furniture),
    (4, "cast_doors", "Cast and locked doors", "pass4_cast_doors.glb",
     "The 21 named staff posts as coloured tokens (owner, bar, server, dancer, security, host, "
     "DJ) and the 22 locked doors of the Dead-End Hall Wing (A1-A7, B1-B9, C1-C3, D1-D3).",
     pass_cast_doors),
]


def build_all(out_dir: Path = OUT_DIR) -> dict:
    """Write the 4 stacked passes, the final model and the pass manifest."""
    out_dir.mkdir(parents=True, exist_ok=True)
    builder = GlbBuilder(palette=PALETTE, generator="worldsmith-planner glb_export (make_strip_club_glb)")
    venue = Venue(builder)
    entries: List[dict] = []
    prev = builder.stats()
    final_bytes = b""
    for number, slug, name, filename, adds, fn in PASSES:
        builder.pass_number = number
        fn(venue)
        cur = builder.stats()
        builder.asset_extras = {
            "venue": "Tiddy Mountain",
            "content": "strip club venue",
            "pass": number,
            "pass_name": name,
            "units": "meters, Y up, right-handed",
            "scale": "1 floor-plan pixel = 0.1 ft = 0.03048 m",
            "generator": "python -m worldsmith_planner.make_strip_club_glb",
        }
        data = builder.to_glb(scene_name=f"Tiddy Mountain - Pass {number}: {name}")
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

    final_name = "tiddy_mountains.glb"
    (out_dir / final_name).write_bytes(final_bytes)
    manifest = {
        "venue": "Tiddy Mountain",
        "content": "strip club venue - 3D floor model built in 4 generation passes",
        "generator": "python -m worldsmith_planner.make_strip_club_glb",
        "format": "glTF 2.0 binary (.glb)",
        "units": "meters, Y up, right-handed",
        "scale": "1 floor-plan pixel = 0.1 ft = 0.03048 m",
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
        "# Tiddy Mountain - GLB generation passes",
        "",
        "3D floor model of the strip club venue in glTF 2.0 binary format (.glb).",
        "Every pass is a full model: it holds all earlier passes plus new content.",
        "Metres, Y up. Dead-End Hall Wing sits one storey down (Y = -3.4 m).",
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
        "Regenerate: `python -m worldsmith_planner.make_strip_club_glb`",
        "",
        "View: open any `.glb` in a glTF viewer (Blender, Windows 3D Viewer, gltf-viewer.donmccurdy.com).",
        "Node names and extras (room, kind, staff, door, pass) carry the plan data.",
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
