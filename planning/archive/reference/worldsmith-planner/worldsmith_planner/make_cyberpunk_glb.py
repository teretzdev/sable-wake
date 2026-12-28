"""Build GLB 3D models of Cyberpunk City (Neon Hollow) in generation passes.

Every pass is a full .glb that holds all earlier passes plus new content:

  Pass 1  Shell      ground slab, energy-barrier perimeter, the 16 district
                     tile floors and curbs, the Neon Colosseum seating tiers,
                     the skybridge deck and columns, and the arena vault shell
  Pass 2  Fixtures   city buildings on the 12 block tiles, arena holo stage,
                     energy ring and dais, skybridge railings, the secure server
                     room (racks, laser grid, plasma blade), hab-pod garden and
                     coolant pool, control-room server stacks, AI shrine altar,
                     the 5 shops and the 4 rooftop skycarbare pads
  Pass 3  Props      skybridge supply crates and drone alcove, skycars on the
                     rooftop pads, market stalls, cover crates, hardware crates,
                     the 3 mesh nodes and the data core
  Pass 4  Cast       the 4 named NPCs as coloured tokens, the 5 exfil pads
                     (E1-E5), the vault door and 3 locks, the vault loot and
                     the 2 quest beacons

Writes into cyberpunk_city/glb/:
  pass1_shell.glb, pass2_fixtures.glb, pass3_props.glb,
  pass4_cast_exfils_vault.glb, cyberpunk_city.glb (final, same bytes as pass 4),
  passes.json, passes.md

Coordinates come from the tile grid in make_cyberpunk_map.py: 1 tile = 10 m,
1 grid gap = 1 m, so the model is 43 m x 43 m. Y is up.
"""

from __future__ import annotations

import hashlib
import json
import math
import random
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

from .glb_export import GlbBuilder, glb_summary

OUT_DIR = Path("cyberpunk_city/glb")

# ---------------------------------------------------------------- geometry scale
TILE = 10.0                      # metres per map tile (190 SVG grid pixels)
GAP = 1.0                        # metres between tiles (14 SVG grid pixels)
SPAN = 4 * TILE + 3 * GAP        # 43.0 m
C0 = -SPAN / 2.0                 # world coordinate of the north-west tile corner
FLOOR_Y = 0.15                   # top of each tile floor slab
WALL_H = 5.0                     # energy-barrier perimeter wall
VAULT_Y = -4.0                   # floor of the arena vault (under the Colosseum)
VAULT_H = 3.0
ARENA_TIERS = (8.6, 7.0, 5.4)    # ring radius of outer, middle and inner seating
ARENA_TIER_H = (3.0, 2.2, 1.4)   # block height of each seating ring
BRIDGE_Y = 8.2                   # top of the maglev skybridge deck
BRIDGE_Z = -11.0                 # skybridge centre line (gap between rows 0 and 1)
BRIDGE_LEN = 49.0
BRIDGE_W = 3.0

# ---------------------------------------------------------------- map data (from make_cyberpunk_map.py)
# (tile id, function, zone, tile col, tile row)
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
ARENA_TILES = {"22", "23", "26", "27"}       # 2x2 cells (col 1-2, row 1-2)
SPECIAL_OPEN = {"18", "20", "28", "29", "30", "32"}  # south half kept clear for fixtures
SKYCARBARES = ["18", "23", "28", "32"]

ZONE_HEIGHT = {
    "Undercity": (1.0, 2.2), "Server Row": (2.4, 4.2), "Market": (1.6, 2.8),
    "Corporate": (3.4, 6.2), "Industry": (2.0, 3.6), "Foundry": (1.8, 3.4),
    "Green": (1.2, 2.2), "Lab": (2.4, 4.0), "Skyline": (3.0, 5.0),
    "Vault": (2.6, 4.4), "Shrine": (2.0, 3.2), "Checkpoint": (1.6, 2.8),
}
ZONE_MAT = {
    "Undercity": "zone_undercity", "Server Row": "zone_server", "Market": "zone_market",
    "Corporate": "zone_corporate", "Industry": "zone_industry", "Foundry": "zone_foundry",
    "Green": "zone_green", "Lab": "zone_lab", "Skyline": "zone_skyline",
    "Vault": "zone_vault", "Shrine": "zone_shrine", "Checkpoint": "zone_checkpoint",
}

# (name, role, material, world x, world z, floor level, post)
CAST = [
    ("Fixer Vel", "fixer", "npc_fixer", 8.6, -8.6, FLOOR_Y, "Arena concourse (tile 23)"),
    ("Corp Exec Syn", "corp", "npc_corp", -5.5, -16.5, FLOOR_Y, "Server Row (tile 18)"),
    ("AI-pantheon priest", "priest", "npc_priest", -5.5, 14.6, FLOOR_Y, "AI shrine (tile 30)"),
    ("Arena champion Kane", "arena", "npc_arena", 16.5, -5.5, FLOOR_Y, "Industry (tile 24)"),
]

# (code, name, world x, world z, floor level, where)
EXFILS = [
    ("E1", "Skycar lot", 16.5, 8.9, FLOOR_Y, "Tile 28 skycar lot"),
    ("E2", "Harbor dock", 20.0, 19.6, FLOOR_Y, "South-east perimeter"),
    ("E3", "Maglev skybridge", 4.0, BRIDGE_Z, BRIDGE_Y, "Skybridge deck"),
    ("E4", "Undercity exit", -16.5, -5.5, FLOOR_Y, "Tile 21"),
    ("E5", "Arena roof", 0.0, -8.6, FLOOR_Y + ARENA_TIER_H[0], "Neon Colosseum outer tier"),
]

VAULT_LOCK_ITEMS = [
    (1, "The Vault Key", "Held by Exec Syn in the corp tower (tile 23)"),
    (2, "The Gate Code", "Split across the 3 mesh nodes (tiles 18, 29, 32)"),
    (3, "The Blackout", "Shut down the city OS at the server room (tile 29)"),
]

VAULT_LOOT = [
    ("Neon Crown", "gold", -2.2, -2.0, "8,000 creds"),
    ("Hollow Runner", "cyan", 2.2, -2.0, "+1 prototype skycar"),
    ("Corp Mantle", "red", -2.2, 2.0, "AC 16 light armor"),
    ("Med-gel and ammo", "green", 2.2, 2.0, "4 med-gel, 200 rounds"),
]

# (name, world x, world z, base, where)
SHOP_SPOTS = [
    ("Cyberware Clinic", 14.2, -13.2, FLOOR_Y, "Tile 20 (Market)"),
    ("Tech Repair", 16.5, -13.2, FLOOR_Y, "Tile 20 (Market)"),
    ("Weapon Modding", 18.8, -13.2, FLOOR_Y, "Tile 20 (Market)"),
    ("Drone Parts", -5.5, -13.2, FLOOR_Y, "Tile 18 (Server Row)"),
    ("Skycarbare Service", 19.4, 9.0, FLOOR_Y, "Tile 28 (Skyline)"),
]

MESH_NODES = [
    ("18", -7.6, -13.6, FLOOR_Y, "Data storage vault (tile 18)"),
    ("29", -20.2, 17.4, FLOOR_Y, "Data vault / sealed lab (tile 29)"),
    ("32", 13.4, 16.6, FLOOR_Y, "Lost chamber / sealed archive (tile 32)"),
]

# ---------------------------------------------------------------- materials
PALETTE: Dict[str, Any] = {
    "ground": {"color": "#0a0a12", "roughness": 0.95},
    "curb": {"color": "#3a4a5e", "roughness": 0.9},
    "barrier": {"color": "#3aa0d0", "emissive": "#1a5a80", "roughness": 0.3},
    "zone_undercity": {"color": "#1b2230", "roughness": 0.9},
    "zone_server": {"color": "#10283a", "roughness": 0.8},
    "zone_market": {"color": "#3a2b10", "roughness": 0.85},
    "zone_corporate": {"color": "#2a1030", "roughness": 0.8},
    "zone_industry": {"color": "#302010", "roughness": 0.9},
    "zone_foundry": {"color": "#3a1a10", "roughness": 0.9},
    "zone_green": {"color": "#103020", "roughness": 0.85},
    "zone_lab": {"color": "#201030", "roughness": 0.8},
    "zone_skyline": {"color": "#10203a", "roughness": 0.8},
    "zone_vault": {"color": "#202020", "roughness": 0.85},
    "zone_shrine": {"color": "#301020", "roughness": 0.85},
    "zone_checkpoint": {"color": "#301010", "roughness": 0.85},
    "brick": {"color": "#2a2420", "roughness": 0.9},
    "brick2": {"color": "#332b24", "roughness": 0.9},
    "metal": {"color": "#232a33", "roughness": 0.7, "metallic": 0.3},
    "steel": {"color": "#9ab0c4", "roughness": 0.5},
    "tier_outer": {"color": "#4a2030", "roughness": 0.8},
    "tier_mid": {"color": "#3a1a2a", "roughness": 0.8},
    "tier_inner": {"color": "#2a1020", "roughness": 0.8},
    "stage": {"color": "#0f3a50", "emissive": "#0e4a66", "roughness": 0.4},
    "cyan": {"color": "#4ab8e0", "emissive": "#1a5a78", "roughness": 0.4},
    "pink": {"color": "#e0407a", "emissive": "#4a1028", "roughness": 0.5},
    "gold": {"color": "#ffd25a", "emissive": "#4a3410", "roughness": 0.4, "metallic": 0.3},
    "green": {"color": "#4ad890", "emissive": "#154a30", "roughness": 0.5},
    "purple": {"color": "#9a6ae0", "emissive": "#2a1a4a", "roughness": 0.5},
    "red": {"color": "#e04040", "emissive": "#4a1010", "roughness": 0.5},
    "water": {"color": "#1d6a8a", "emissive": "#0a2a3a", "roughness": 0.2},
    "bridge": {"color": "#1a2a3a", "roughness": 0.6, "metallic": 0.3},
    "crate": {"color": "#3a2b10", "roughness": 0.8},
    "stall": {"color": "#2a2210", "roughness": 0.8},
    "skycar": {"color": "#234a66", "roughness": 0.4, "metallic": 0.4},
    "pad": {"color": "#4ad890", "emissive": "#1a6a40", "roughness": 0.4},
    "vault": {"color": "#0f2a22", "roughness": 0.9},
    "vault_wall": {"color": "#1f4a3a", "roughness": 0.9},
    "vault_door": {"color": "#2a7a5a", "emissive": "#0e3a2a", "roughness": 0.5},
    "lock": {"color": "#ffd25a", "emissive": "#5a3a08", "roughness": 0.3, "metallic": 0.5},
    "npc_fixer": {"color": "#ffd25a", "emissive": "#3a2a08", "roughness": 0.5},
    "npc_corp": {"color": "#6ac8ff", "emissive": "#12384c", "roughness": 0.5},
    "npc_priest": {"color": "#c8a0ff", "emissive": "#2a1a4a", "roughness": 0.5},
    "npc_arena": {"color": "#ff8a3a", "emissive": "#4a2208", "roughness": 0.5},
    "beacon": {"color": "#4ad890", "emissive": "#1a6a40", "roughness": 0.4},
}


def tile_origin(tx: int, ty: int) -> Tuple[float, float]:
    """World x/z of the north-west corner of tile cell (col, row)."""
    return C0 + tx * (TILE + GAP), C0 + ty * (TILE + GAP)


def _tile_buildings() -> Dict[str, List[dict]]:
    """Deterministic building boxes on the 4 corners of every non-arena tile."""
    out: Dict[str, List[dict]] = {}
    for tid, _func, zone, tx, ty in TILES:
        x0, z0 = tile_origin(tx, ty)
        cx, cz = x0 + TILE / 2.0, z0 + TILE / 2.0
        rng = random.Random(int(tid) * 977)
        lo, hi = ZONE_HEIGHT[zone]
        items: List[dict] = []
        if tid in ARENA_TILES:
            out[tid] = items
            continue
        corners = [(-3.25, -3.25), (3.25, -3.25), (-3.25, 3.25), (3.25, 3.25)]
        count = 2 if tid in SPECIAL_OPEN else 4
        for ox, oz in corners[:count]:
            w = round(rng.uniform(2.6, 3.0), 2)
            d = round(rng.uniform(2.6, 3.0), 2)
            h = round(rng.uniform(lo, hi), 2)
            items.append({"cx": cx + ox, "cz": cz + oz, "w": w, "d": d, "h": h,
                          "mat": rng.choice(("brick", "brick2", "metal"))})
        out[tid] = items
    return out


BUILDINGS = _tile_buildings()

# rooftop skycarbare pads: (tile, world x, world z, base)
PADS: List[Tuple[str, float, float, float]] = []
for _tid in ("18", "28", "32"):
    _ne = BUILDINGS[_tid][1]
    PADS.append((_tid, _ne["cx"], _ne["cz"], round(FLOOR_Y + _ne["h"], 3)))
PADS.append(("23", ARENA_TIERS[0], 0.0, FLOOR_Y + ARENA_TIER_H[0]))
PAD_BY_TILE = {p[0]: p for p in PADS}


class City:
    """Small world-metre front end over GlbBuilder."""

    def __init__(self, builder: GlbBuilder) -> None:
        self.b = builder

    def box(self, node: str, material: str, cx: float, cz: float, w: float, d: float, h: float,
            base: float = 0.0, ry: float = 0.0, kind: str = "fixture", **extra: Any) -> None:
        self.b.add_box(node, material, (cx, base + h / 2.0, cz), (w, h, d), ry=ry)
        self.b.node(node, self._extras(kind, extra))

    def cyl(self, node: str, material: str, cx: float, cz: float, radius: float, height: float,
            base: float = 0.0, segments: int = 16, top_radius: Optional[float] = None,
            kind: str = "fixture", **extra: Any) -> None:
        self.b.add_cylinder(node, material, (cx, base, cz), radius, height,
                            segments=segments, top_radius=top_radius)
        self.b.node(node, self._extras(kind, extra))

    def sphere(self, node: str, material: str, cx: float, cz: float, base_y: float, radius: float,
               kind: str = "fixture", **extra: Any) -> None:
        self.b.add_sphere(node, material, (cx, base_y, cz), radius)
        self.b.node(node, self._extras(kind, extra))

    def person(self, name: str, role: str, mat: str, cx: float, cz: float, level: float,
               post: str) -> None:
        node = f"Cast/{name}"
        info = {"kind": "npc", "name": name, "role": role, "post": post}
        self.b.node(node, info)
        self.cyl(node, mat, cx, cz, 0.28, 1.45, base=level + 0.05, segments=12, **info)
        self.sphere(node, mat, cx, cz, level + 1.72, 0.24, **info)

    @staticmethod
    def _extras(kind: str, extra: dict) -> dict:
        out: Dict[str, Any] = {"kind": kind}
        out.update(extra)
        return out


# ---------------------------------------------------------------- pass 1: shell
def pass_shell(c: City) -> None:
    # city ground slab
    c.box("City/Ground", "ground", 0.0, 0.0, SPAN + 3.4, SPAN + 3.4, 0.3, base=-0.3, kind="ground",
          room="Neon Hollow")
    # energy-barrier perimeter (4 walls)
    edge = SPAN / 2.0 + 1.0
    half = SPAN / 2.0 + 1.4
    for side, cx, cz, w, d in (
        ("North", 0.0, -edge, 2 * half, 0.5),
        ("South", 0.0, edge, 2 * half, 0.5),
        ("West", -edge, 0.0, 0.5, 2 * half),
        ("East", edge, 0.0, 0.5, 2 * half),
    ):
        c.box(f"Barrier/{side} Wall", "barrier", cx, cz, w, d, WALL_H, base=0.0, kind="wall",
              room="Energy-barrier perimeter", side=side)

    # 16 district tiles: floor slab + low curb walls
    for tid, func, zone, tx, ty in TILES:
        x0, z0 = tile_origin(tx, ty)
        cx, cz = x0 + TILE / 2.0, z0 + TILE / 2.0
        room = f"Tile {tid} - {func}"
        node = f"Tile {tid}/Floor"
        c.box(node, ZONE_MAT[zone], cx, cz, TILE, TILE, FLOOR_Y, base=0.0, kind="floor",
              tile=tid, zone=zone, room=room)
        curb = f"Tile {tid}/Walls"
        t = 0.18
        c.box(curb, "curb", cx, z0 + t / 2.0, TILE, t, 0.5, base=FLOOR_Y, kind="wall",
              tile=tid, room=room, side="N")
        c.box(curb, "curb", cx, z0 + TILE - t / 2.0, TILE, t, 0.5, base=FLOOR_Y, kind="wall",
              tile=tid, room=room, side="S")
        c.box(curb, "curb", x0 + t / 2.0, cz, t, TILE - 2 * t, 0.5, base=FLOOR_Y, kind="wall",
              tile=tid, room=room, side="W")
        c.box(curb, "curb", x0 + TILE - t / 2.0, cz, t, TILE - 2 * t, 0.5, base=FLOOR_Y, kind="wall",
              tile=tid, room=room, side="E")

    # Neon Colosseum seating tiers (3 rings of 16 blocks around the stage)
    for tier, (radius, height) in enumerate(zip(ARENA_TIERS, ARENA_TIER_H), 1):
        node = f"Neon Colosseum/Tier {tier}"
        mat = ("tier_outer", "tier_mid", "tier_inner")[tier - 1]
        seg = 16
        depth = 1.7
        width = 2.0 * math.pi * radius / seg * 0.96
        for i in range(seg):
            a = 2.0 * math.pi * i / seg
            px, pz = radius * math.cos(a), radius * math.sin(a)
            ry = -math.degrees(a) - 90.0
            c.box(node, mat, px, pz, width, depth, height, base=FLOOR_Y, ry=ry, kind="seating",
                  tier=tier, room="Neon Colosseum")

    # arena vault shell under the Colosseum (floor + walls, door gap on the south side)
    c.box("Vault Room/Floor", "vault", 0.0, 0.0, 8.4, 8.4, 0.2, base=VAULT_Y - 0.2, kind="floor",
          room="Arena vault (under the Neon Colosseum)")
    vw = "Vault Room/Walls"
    c.box(vw, "vault_wall", 0.0, -4.0, 8.4, 0.25, VAULT_H, base=VAULT_Y, kind="wall",
          room="Arena vault (under the Neon Colosseum)", side="N")
    c.box(vw, "vault_wall", -2.5, 4.0, 3.4, 0.25, VAULT_H, base=VAULT_Y, kind="wall",
          room="Arena vault (under the Neon Colosseum)", side="S-west")
    c.box(vw, "vault_wall", 2.5, 4.0, 3.4, 0.25, VAULT_H, base=VAULT_Y, kind="wall",
          room="Arena vault (under the Neon Colosseum)", side="S-east")
    c.box(vw, "vault_wall", -4.0, 0.0, 0.25, 8.4, VAULT_H, base=VAULT_Y, kind="wall",
          room="Arena vault (under the Neon Colosseum)", side="W")
    c.box(vw, "vault_wall", 4.0, 0.0, 0.25, 8.4, VAULT_H, base=VAULT_Y, kind="wall",
          room="Arena vault (under the Neon Colosseum)", side="E")

    # maglev skybridge shell: deck + support columns
    c.box("Skybridge/Deck", "bridge", 0.0, BRIDGE_Z, BRIDGE_LEN, BRIDGE_W, 0.4,
          base=BRIDGE_Y - 0.4, kind="bridge", room="Maglev skybridge")
    for cx in (-21.0, -12.5, 12.5, 21.0):
        c.box("Skybridge/Columns", "bridge", cx, BRIDGE_Z, 0.7, 0.7, BRIDGE_Y - 0.4, base=0.0,
              kind="bridge", room="Maglev skybridge", column=cx)


# ---------------------------------------------------------------- pass 2: fixtures
def pass_fixtures(c: City) -> None:
    # city buildings on the 12 block tiles
    for tid, func, zone, _tx, _ty in TILES:
        items = BUILDINGS[tid]
        if not items:
            continue
        node = f"Tile {tid}/Buildings"
        room = f"Tile {tid} - {func}"
        for i, it in enumerate(items, 1):
            c.box(node, it["mat"], it["cx"], it["cz"], it["w"], it["d"], it["h"], base=FLOOR_Y,
                  kind="building", tile=tid, zone=zone, room=room, building=i)

    # Neon Colosseum stage, energy ring, holo stage and dais
    c.cyl("Neon Colosseum/Stage", "tier_mid", 0.0, 0.0, 3.6, 0.5, base=FLOOR_Y, segments=32,
          kind="stage", room="Neon Colosseum")
    c.cyl("Neon Colosseum/Energy Ring", "red", 0.0, 0.0, 3.0, 0.06, base=FLOOR_Y + 0.5, segments=32,
          kind="stage", room="Neon Colosseum")
    c.cyl("Neon Colosseum/Holo Stage", "cyan", 0.0, 0.0, 2.2, 0.08, base=FLOOR_Y + 0.56, segments=32,
          kind="stage", room="Neon Colosseum")
    c.box("Neon Colosseum/Dais", "purple", 0.0, -2.9, 1.8, 0.9, 0.5, base=FLOOR_Y + 0.5,
          kind="fixture", room="Neon Colosseum")

    # skybridge neon railings
    for side, cz in (("north", BRIDGE_Z - BRIDGE_W / 2.0 + 0.1), ("south", BRIDGE_Z + BRIDGE_W / 2.0 - 0.1)):
        c.box("Skybridge/Railings", "gold", 0.0, cz, BRIDGE_LEN, 0.12, 0.14, base=BRIDGE_Y + 0.28,
              kind="bridge", room="Maglev skybridge", side=side)

    # secure server room (tile 29): racks, laser grid, plasma blade
    room29 = "Tile 29 - Data vault / sealed lab"
    c.box("Secure Server Room/Racks", "metal", -19.4, 18.6, 0.7, 0.9, 2.2, base=FLOOR_Y,
          kind="fixture", room=room29, tile="29")
    c.box("Secure Server Room/Racks", "metal", -18.4, 18.6, 0.7, 0.9, 2.2, base=FLOOR_Y,
          kind="fixture", room=room29, tile="29")
    c.box("Secure Server Room/Racks", "metal", -19.4, 19.8, 0.7, 0.9, 2.2, base=FLOOR_Y,
          kind="fixture", room=room29, tile="29")
    c.box("Secure Server Room/Racks", "metal", -18.4, 19.8, 0.7, 0.9, 2.2, base=FLOOR_Y,
          kind="fixture", room=room29, tile="29")
    for i in range(5):
        c.box("Secure Server Room/Laser Grid", "red", -17.2 + i * 0.55, 19.2, 0.06, 0.9, 1.8,
              base=FLOOR_Y, kind="fixture", room=room29, tile="29", bar=i + 1)
    c.box("Secure Server Room/Plasma Blade", "pink", -13.9, 18.4, 2.2, 0.16, 0.08, base=1.25,
          ry=35.0, kind="fixture", room=room29, tile="29")

    # hab-pod interior (tile 28): hydroponic garden + coolant pool
    room28 = "Tile 28 - Elevated habitation pod / sky bridge"
    for i, gx in enumerate((14.0, 19.0), 1):
        c.box("Hab Pod/Garden", "green", gx, 6.2, 1.4, 0.9, 0.45, base=FLOOR_Y, kind="fixture",
              room=room28, tile="28", planter=i)
    c.cyl("Hab Pod/Coolant Pool", "water", 16.5, 6.2, 1.0, 0.25, base=FLOOR_Y, segments=24,
          kind="fixture", room=room28, tile="28")

    # control room (tile 32): server stacks + console
    room32 = "Tile 32 - Lost chamber / sealed archive"
    for i, (sx, sz) in enumerate(((14.8, 17.4), (15.7, 17.4), (14.8, 18.4), (15.7, 18.4)), 1):
        c.box("Control Room/Server Stacks", "metal", sx, sz, 0.7, 0.8, 2.0, base=FLOOR_Y,
              kind="fixture", room=room32, tile="32", stack=i)
    c.box("Control Room/Console", "steel", 17.6, 19.6, 2.4, 0.8, 1.0, base=FLOOR_Y,
          kind="fixture", room=room32, tile="32")

    # AI shrine (tile 30): stepped data altar
    room30 = "Tile 30 - AI shrine / data altar"
    c.box("AI Shrine/Altar", "purple", -5.5, 17.8, 2.4, 1.6, 0.4, base=FLOOR_Y, kind="fixture",
          room=room30, tile="30", step=1)
    c.box("AI Shrine/Altar", "purple", -5.5, 17.8, 1.6, 1.1, 0.4, base=FLOOR_Y + 0.4, kind="fixture",
          room=room30, tile="30", step=2)
    c.box("AI Shrine/Altar", "gold", -5.5, 17.8, 0.8, 0.6, 0.5, base=FLOOR_Y + 0.8, kind="fixture",
          room=room30, tile="30", step=3)

    # shops: 5 kiosks
    for name, sx, sz, base, where in SHOP_SPOTS:
        node = f"Shop/{name}"
        c.box(node, "stall", sx, sz, 1.9, 1.0, 2.4, base=base, kind="shop", shop=name, where=where)
        c.box(node, "green", sx, sz - 0.52, 1.9, 0.06, 0.45, base=base + 2.0, kind="shop",
              shop=name, where=where, sign=True)

    # rooftop skycarbare pads (ovals on the 4 rooftop tiles)
    for tid, px, pz, base in PADS:
        c.cyl(f"Rooftop Pad/{tid}", "pad", px, pz, 1.4, 0.18, base=base, segments=24,
              kind="rooftop_pad", tile=tid, skycarbare=True)


# ---------------------------------------------------------------- pass 3: props
def pass_props(c: City) -> None:
    # skybridge supply crates + drone alcove
    for i, cx in enumerate((-15.0, -10.0, 5.0, 12.0), 1):
        c.box("Skybridge/Supply Crates", "crate", cx, BRIDGE_Z, 1.2, 0.9, 0.8, base=BRIDGE_Y,
              kind="prop", room="Maglev skybridge", crate=i)
    c.box("Skybridge/Drone Alcove", "green", 19.5, BRIDGE_Z, 3.0, 2.0, 1.0, base=BRIDGE_Y,
          kind="fixture", room="Maglev skybridge")
    c.box("Skybridge/Drone Alcove", "steel", 19.5, BRIDGE_Z, 0.9, 0.7, 0.4, base=BRIDGE_Y + 1.0,
          kind="fixture", room="Maglev skybridge", drone=True)

    # skycars on the 4 rooftop pads
    for i, (tid, px, pz, base) in enumerate(PADS):
        node = f"Skycar/{tid}"
        ry = (0.0, 35.0, -20.0, 90.0)[i % 4]
        c.box(node, "skycar", px, pz, 1.4, 2.4, 0.5, base=base + 0.18 + 0.12, ry=ry, kind="prop",
              tile=tid, room="Rooftop skycarbare pad")
        c.box(node, "cyan", px, pz, 1.0, 1.1, 0.35, base=base + 0.18 + 0.62, ry=ry, kind="prop",
              tile=tid, room="Rooftop skycarbare pad", cockpit=True)

    # market stalls + crates on tile 20
    room20 = "Tile 20 - Cybernetics clinic / tech repair shop"
    for i, sx in enumerate((13.6, 19.4), 1):
        c.box("Props/Market Stalls", "stall", sx, -16.4, 1.6, 1.2, 1.4, base=FLOOR_Y, kind="prop",
              room=room20, tile="20", stall=i)
    c.box("Props/Market Stalls", "crate", 16.5, -16.6, 0.8, 0.8, 0.7, base=FLOOR_Y, kind="prop",
          room=room20, tile="20", crate=1)

    # cover crates on four tiles
    for tid, cx, cz in (("17", -16.5, -16.5), ("21", -16.5, -5.5),
                        ("25", -16.5, 5.5), ("31", 5.5, 16.5)):
        c.box("Props/Cover Crates", "crate", cx, cz, 0.9, 0.9, 0.8, base=FLOOR_Y, kind="prop",
              tile=tid)

    # hardware crates in the secure server room
    room29 = "Tile 29 - Data vault / sealed lab"
    for i, (cx, cz) in enumerate(((-14.6, 20.2), (-13.0, 19.6)), 1):
        c.box("Secure Server Room/Hardware Crates", "crate", cx, cz, 0.9, 0.8, 0.8, base=FLOOR_Y,
              kind="prop", room=room29, tile="29", crate=i)

    # the 3 mesh nodes (Locks 2: the Gate Code is split across them)
    for tid, cx, cz, base, where in MESH_NODES:
        node = f"Mesh Node/{tid}"
        c.cyl(node, "cyan", cx, cz, 0.3, 2.2, base=base, segments=12, kind="mesh_node",
              tile=tid, where=where, gate_code_part=True)

    # the data core (quest item) on the arena stage
    c.box("Prop/Data Core", "stage", 1.5, 1.4, 0.4, 0.4, 0.6, base=FLOOR_Y + 0.64, kind="quest_item",
          item="data core", room="Neon Colosseum")
    c.box("Prop/Data Core", "gold", 1.5, 1.4, 0.34, 0.34, 0.34, base=FLOOR_Y + 1.24,
          kind="quest_item", item="data core", room="Neon Colosseum")


# ---------------------------------------------------------------- pass 4: cast, exfils, vault
def pass_cast_exfils_vault(c: City) -> None:
    # 5 exfil pads (open from 19:00, leave by choice)
    for code, name, px, pz, base, where in EXFILS:
        node = f"Exfil/{code}"
        info = {"code": code, "name": name, "where": where, "open_from": "19:00",
                "leave": "by choice"}
        c.cyl(node, "pad", px, pz, 1.1, 0.12, base=base, segments=24, kind="exfil", **info)
        c.cyl(node, "green", px + 0.95, pz, 0.07, 1.3, base=base + 0.12, segments=8,
              kind="exfil", **info)

    # the 4 named NPCs as coloured tokens
    for name, role, mat, px, pz, base, post in CAST:
        c.person(name, role, mat, px, pz, base, post)

    # vault door + 3 locks + loot (under the arena)
    room = "Arena vault (under the Neon Colosseum)"
    c.box("Vault Room/Door", "vault_door", 0.0, 4.0, 1.6, 0.26, 2.2, base=VAULT_Y, kind="door",
          locked=True, locks=3, room=room)
    for n, item, where in VAULT_LOCK_ITEMS:
        lx = (n - 2) * 0.5
        c.box(f"Vault Room/Lock {n}", "lock", lx, 4.2, 0.24, 0.12, 0.24,
              base=VAULT_Y + 1.03, kind="lock", lock=n, item=item, where=where, room=room)
    for item, mat, lx, lz, what in VAULT_LOOT:
        c.box(f"Vault Room/{item}", mat, lx, lz, 1.0, 0.8, 0.8, base=VAULT_Y, kind="loot",
              item=item, what=what, room=room)

    # 2 quest beacons
    c.cyl("Marker/Quest - data core", "beacon", 1.5, 1.4, 0.1, 1.0, base=FLOOR_Y + 1.5, segments=8,
          kind="quest", tile="23", goal="Steal the data core")
    c.cyl("Marker/Quest - server vault", "beacon", -7.6, -14.2, 0.1, 2.0, base=FLOOR_Y, segments=8,
          kind="quest", tile="18", goal="Hack the server vault")


PASSES = [
    (1, "shell", "Shell", "pass1_shell.glb",
     "Ground slab, energy-barrier perimeter, 16 district tile floors and curbs, Neon Colosseum "
     "seating tiers (3 rings x 16 blocks), skybridge deck and columns, and the arena vault shell.",
     pass_shell),
    (2, "fixtures", "Fixtures", "pass2_fixtures.glb",
     "City buildings on the 12 block tiles, arena stage, energy ring, holo stage and dais, "
     "skybridge railings, secure server room (4 racks, 5 laser bars, plasma blade), hab-pod garden "
     "and coolant pool, control-room server stacks and console, AI shrine altar, 5 shop kiosks and "
     "the 4 rooftop skycarbare pads.",
     pass_fixtures),
    (3, "props", "Props", "pass3_props.glb",
     "Skybridge supply crates (4) and drone alcove, 4 skycars on the rooftop pads, market stalls "
     "and crates, 4 cover crates, 2 hardware crates, the 3 mesh nodes (Gate Code parts) and the "
     "data core on the arena stage.",
     pass_props),
    (4, "cast_exfils_vault", "Cast, exfils and vault", "pass4_cast_exfils_vault.glb",
     "The 4 named NPCs as coloured tokens (Fixer Vel, Corp Exec Syn, AI-pantheon priest, Arena "
     "champion Kane), the 5 exfil pads (E1-E5), the vault door with 3 locks, the 4 vault loot "
     "crates (Neon Crown, Hollow Runner, Corp Mantle, Med-gel and ammo) and 2 quest beacons.",
     pass_cast_exfils_vault),
]


def build_all(out_dir: Path = OUT_DIR) -> dict:
    """Write the 4 stacked passes, the final model and the pass manifest."""
    out_dir.mkdir(parents=True, exist_ok=True)
    builder = GlbBuilder(palette=PALETTE,
                         generator="worldsmith-planner glb_export (make_cyberpunk_glb)")
    city = City(builder)
    entries: List[dict] = []
    prev = builder.stats()
    final_bytes = b""
    for number, slug, name, filename, adds, fn in PASSES:
        builder.pass_number = number
        fn(city)
        cur = builder.stats()
        builder.asset_extras = {
            "venue": "Cyberpunk City",
            "content": "Neon Hollow cyberpunk city - 3D city model built in 4 generation passes",
            "pass": number,
            "pass_name": name,
            "units": "meters, Y up, right-handed",
            "scale": "1 map tile = 10 m; 1 map grid pixel = 0.05 m",
            "generator": "python -m worldsmith_planner.make_cyberpunk_glb",
        }
        data = builder.to_glb(scene_name=f"Cyberpunk City - Pass {number}: {name}")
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

    final_name = "cyberpunk_city.glb"
    (out_dir / final_name).write_bytes(final_bytes)
    manifest = {
        "venue": "Cyberpunk City",
        "content": "Neon Hollow cyberpunk city - 3D city model built in 4 generation passes",
        "generator": "python -m worldsmith_planner.make_cyberpunk_glb",
        "format": "glTF 2.0 binary (.glb)",
        "units": "meters, Y up, right-handed",
        "scale": "1 map tile = 10 m (190 map grid pixels); 1 map grid pixel = 0.05 m",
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
        "# Cyberpunk City (Neon Hollow) - GLB generation passes",
        "",
        "3D city model of Neon Hollow in glTF 2.0 binary format (.glb).",
        "Every pass is a full model: it holds all earlier passes plus new content.",
        "Metres, Y up. 16 district tiles (4x4, 1 tile = 10 m), the Neon Colosseum on the 2x2",
        "centre tiles, the maglev skybridge at Y = 8.2 m and the arena vault at Y = -4.0 m.",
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
        "Regenerate: `python -m worldsmith_planner.make_cyberpunk_glb`",
        "",
        "View: open any `.glb` in a glTF viewer (Blender, Windows 3D Viewer, gltf-viewer.donmccurdy.com).",
        "Node names and extras (tile, zone, room, kind, npc, exfil, lock, pass) carry the plan data.",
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
