"""Foundry, mecha, gang, dock and marina site builders."""
import math
import random

from glb_core import MeshBuilder, cross, sub, normalize
from city_context import GROUND, ROAD_Y, WALK_TOP, ISLAND_RX, ISLAND_RZ, ISLAND_EXP
from build_env import add_sign, add_plaque, add_screen, add_car, add_tree, plane_mat, qrot_local
from sites_common import (building_shell, front_sign, front_edge, sign_meta, local_frame, disc, yaw_for_facing,
                          add_mech, add_bike, add_boat, add_container, add_truck, add_fence)
from sites_civic import add_van


def shore_z(x):
    return ISLAND_RZ * (1.0 - (abs(x) / ISLAND_RX) ** ISLAND_EXP) ** (1.0 / ISLAND_EXP)


# ---------------------------------------------------------------- Warehouse 13 (player crew)
def build_warehouse(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    amber = ctx.accent("#ff9d2e")
    cyan = ctx.accent("#18e0ff")
    dark = ctx.std["metal_dark"]
    garage = ctx.std["garage"]
    # big yard slab
    px, pz = W(0, 2.0)
    mb.box(ctx.std["parking"], px, GROUND + 0.07, pz, w + 12, 0.14, d + 16, yaw=yaw, top_mat=ctx.std["parking"])
    building_shell(ctx, mb, site, ground_h=5.6, facade="industrial", tile_w=18.0, gear=False)
    top = GROUND + H + 0.46
    # loading bays and dock platform
    dx, dz = W(-8.0, 2.3)
    mb.box(ctx.std["concrete_light"], dx, GROUND + 0.62, dz, 39.0, 1.1, 3.8, yaw=yaw, top_mat=ctx.std["concrete_light"])
    mb.box(amber, W(-8.0, d / 2 + 4.2)[0], GROUND + 1.18, W(-8.0, d / 2 + 4.2)[1], 39.0, 0.1, 0.18, yaw=yaw)
    for lx in (-20.0, -8.0, 4.0):
        px, pz = W(lx, d / 2 + 0.15)
        mb.box(garage, px, GROUND + 3.6, pz, 9.0, 4.6, 0.26, yaw=yaw, top_mat=garage)
        for k in range(4):
            qx, qz = W(lx, d / 2 + 0.3)
            mb.box(ctx.std["metal_light"], qx, GROUND + 1.8 + k * 1.0, qz, 8.6, 0.06, 0.12, yaw=yaw)
        for sx in (-4.85, 4.85):
            qx, qz = W(lx + sx, d / 2 + 0.24)
            mb.box(amber, qx, GROUND + 3.7, qz, 0.34, 5.2, 0.32, yaw=yaw)
        qx, qz = W(lx, d / 2 + 0.24)
        mb.box(amber, qx, GROUND + 6.25, qz, 10.0, 0.32, 0.32, yaw=yaw)
    # mech-height freight door
    px, pz = W(22.0, d / 2 + 0.17)
    mb.box(garage, px, GROUND + 5.0, pz, 10.6, 9.6, 0.36, yaw=yaw, top_mat=garage)
    for k in range(8):
        qx, qz = W(22.0, d / 2 + 0.36)
        mb.box(ctx.std["metal_light"], qx, GROUND + 0.9 + k * 1.1, qz, 10.0, 0.07, 0.12, yaw=yaw)
    for sx in (-5.8, 5.8):
        qx, qz = W(22.0 + sx, d / 2 + 0.28)
        mb.box(amber, qx, GROUND + 5.0, qz, 0.4, 10.2, 0.36, yaw=yaw)
    qx, qz = W(22.0, d / 2 + 0.28)
    mb.box(cyan, qx, GROUND + 10.2, qz, 12.0, 0.36, 0.36, yaw=yaw)
    px, pz = W(22.0, d / 2 + 0.44)
    add_sign(ctx, mb, "MECH FREIGHT DOOR", px, GROUND + 8.9, pz, 1.25, facing=site["facing"], color="#18e0ff", w=5.0, kicker="CARGO FRAMES ONLY", sub=None)
    # main signs
    front_sign(ctx, mb, site, y=GROUND + H * 0.7, max_w=38.0, h=8.2, dist_frac=0.7)
    sxw, szw = W(18.0, d / 2 + 0.52)
    mb.box(dark, sxw, GROUND + H * 0.72, szw, 13.0, 1.1, 0.3, yaw=yaw)
    # side sign facing east
    add_sign(ctx, mb, "THE TALLY", x + w / 2 + 0.18, GROUND + 15.6, z - 4.0, 3.6, facing="E", color="#ff9d2e",
             sub="CREW HQ · NEUTRAL GROUND", kicker="WAREHOUSE 13", w=14.4)
    # roof ridges, vents, water tank
    for lz in (-12.0, 0.0, 12.0):
        px, pz = W(0, lz)
        mb.box(dark, px, top + 0.7, pz, w * 0.86, 1.4, 6.2, yaw=yaw, top_mat=ctx.std["metal"])
        qx, qz = W(0, lz + 3.1)
        mb.box(amber, qx, top + 0.72, qz, w * 0.84, 0.12, 0.14, yaw=yaw)
    for lx, lz in ((-24.0, -4.0), (15.0, 7.0)):
        px, pz = W(lx, lz)
        mb.box(ctx.std["metal"], px, top + 1.1, pz, 3.2, 2.2, 2.6, yaw=yaw, top_mat=ctx.std["metal"])
    tx, tz = W(24.0, -15.0)
    for dx, dz in ((-2.2, -2.2), (2.2, -2.2), (-2.2, 2.2), (2.2, 2.2)):
        qx, qz = qrot_local(tx, tz, dx, dz, yaw)
        mb.box(dark, qx, top + 1.6, qz, 0.22, 3.2, 0.22, yaw=yaw)
    mb.cylinder(ctx.std["wood"], (tx, top + 3.2, tz), (tx, top + 8.2, tz), 3.2, 3.2, segments=16, caps=True)
    mb.cylinder(dark, (tx, top + 8.2, tz), (tx, top + 9.7, tz), 3.35, 0.3, segments=16, caps=True)
    # yard containers
    for (lx, lz, col, yaw_l, stack) in ((-27.0, d / 2 + 7.0, "#ff6a3d", 0.0, 0), (-27.0, d / 2 + 7.0, "#13e0ff", 0.0, 1),
                                         (-20.5, d / 2 + 8.0, "#f5d90a", 0.0, 0),
                                         (33.0, d / 2 + 2.0, "#19d3c5", math.pi / 2, 0), (33.0, d / 2 + 2.0, "#e8eef5", math.pi / 2, 1)):
        px, pz = W(lx, lz)
        add_container(ctx, mb, px, GROUND + 0.15 + stack * 2.66, pz, yaw=yaw + yaw_l, color=col)
    # floodlight masts
    for lx in (-39.0, 39.0):
        px, pz = W(lx, d / 2 + 12.0)
        mb.cylinder(dark, (px, GROUND, pz), (px, GROUND + 12.0, pz), 0.18, 0.1, segments=6, caps=False)
        mb.box(amber, px, GROUND + 12.0, pz, 1.6, 0.3, 0.9, yaw=yaw)
    # crew truck
    px, pz = W(7.0, d / 2 + 9.5)
    add_truck(ctx, mb, px, pz, yaw=yaw + math.pi, color="#ff9d2e", y=GROUND + 0.15, trailer=True)
    add_plaque(ctx, mb, "WAREHOUSE 13 · THE TALLY", W(-12.0, d / 2 + 10.2)[0], W(-12.0, d / 2 + 10.2)[1], 22.0,
               y=GROUND + 0.16, color="#ff9d2e", kicker="LOADING BAYS 1-3 · MECH FREIGHT DOOR · NEUTRAL GROUND")


# ---------------------------------------------------------------- Chrome Jackals HQ
def build_kennel(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    yellow = ctx.accent("#f5d90a")
    chrome = ctx.std["metal_light"]
    dark = ctx.std["metal_dark"]
    garage = ctx.std["garage"]
    px, pz = W(0, 2.5)
    mb.box(ctx.std["parking"], px, GROUND + 0.07, pz, w + 8, 0.14, d + 14, yaw=yaw, top_mat=ctx.std["parking"])
    building_shell(ctx, mb, site, ground_h=5.8, facade="neon", gear=False)
    top = GROUND + H + 0.46
    # huge yellow neon roof sign with backing frame
    sxw, szw = W(0.0, -d / 2 + 5.0)
    mb.box(dark, sxw, top + 2.6, szw, 25.5, 7.4, 0.7, yaw=yaw, top_mat=dark)
    for sx in (-10.0, 10.0):
        qx, qz = W(sx, -d / 2 + 5.0)
        mb.box(dark, qx, top + 1.0, qz, 0.5, 2.2, 0.5, yaw=yaw)
    add_sign(ctx, mb, "CHROME JACKALS", sxw, top + 2.6, szw + 0.4, 7.0, facing=site["facing"], color="#f5d90a",
             sub="RUN THE NIGHT", kicker="NEON ROW · EST. 2081", w=28.0)
    # entrance marquee
    px, pz = W(0, d / 2 + 2.0)
    mb.box(dark, px, GROUND + 5.7, pz, 30.0, 0.42, 4.0, yaw=yaw, top_mat=ctx.std["roof"])
    px, pz = W(0, d / 2 + 4.02)
    mb.box(yellow, px, GROUND + 5.62, pz, 29.0, 0.18, 0.2, yaw=yaw)
    px, pz = W(0, d / 2 + 1.9)
    mb.box(ctx.std["neon_white"], px, GROUND + 5.4, pz, 20.0, 0.07, 0.24, yaw=yaw)
    for sx in (-13.6, 13.6):
        px, pz = W(sx, d / 2 + 3.75)
        mb.box(dark, px, GROUND + 2.8, pz, 0.4, 5.6, 0.4, yaw=yaw)
        mb.box(yellow, px, GROUND + 2.9, pz, 0.46, 4.4, 0.46, yaw=yaw)
    # doors: club entrance left, workshop bay right
    px, pz = W(-8.0, d / 2 + 0.16)
    mb.box(ctx.std["glass"], px, GROUND + 2.9, pz, 7.0, 4.0, 0.24, yaw=yaw)
    for sx in (-3.6, 3.6):
        qx, qz = W(-8.0 + sx, d / 2 + 0.26)
        mb.box(yellow, qx, GROUND + 2.9, qz, 0.28, 4.4, 0.3, yaw=yaw)
    px, pz = W(12.0, d / 2 + 0.16)
    mb.box(garage, px, GROUND + 3.0, pz, 10.5, 4.9, 0.26, yaw=yaw, top_mat=garage)
    for sx in (-5.6, 5.6):
        qx, qz = W(12.0 + sx, d / 2 + 0.26)
        mb.box(yellow, qx, GROUND + 3.0, qz, 0.32, 5.4, 0.3, yaw=yaw)
    qx, qz = W(12.0, d / 2 + 0.26)
    mb.box(yellow, qx, GROUND + 5.65, qz, 11.6, 0.3, 0.3, yaw=yaw)
    # main facade sign
    front_sign(ctx, mb, site, y=GROUND + H * 0.72, max_w=34.0, h=8.2, dist_frac=0.72)
    # Jackal ears: two leaning neon pylons on the roof corners
    for sx in (-1, 1):
        px, pz = W(sx * (w / 2 - 3.0), d / 2 - 8.0)
        mb.box(yellow, px, top + 3.2, pz, 1.1, 6.4, 1.1, yaw=yaw)
        mb.box(chrome, px, top + 6.7, pz, 0.45, 1.8, 0.45, yaw=yaw + sx * 0.5)
    # bikes parked out front
    for i, lx in enumerate((-18.0, -13.5, 18.0, 22.5)):
        px, pz = W(lx, d / 2 + 5.8)
        add_bike(ctx, mb, px, pz, yaw=yaw - math.pi / 2, color="#f5d90a" if i % 2 == 0 else "#c9d4e0", y=GROUND + 0.15)
    # crate and barrel props
    for lx, lz in ((-21.0, d / 2 + 3.0), (21.0, d / 2 + 3.4)):
        px, pz = W(lx, lz)
        mb.box(ctx.std["wood"], px, GROUND + 0.7, pz, 1.5, 1.1, 1.5, yaw=yaw, top_mat=ctx.std["wood"])


# ---------------------------------------------------------------- Tideborn HQ
def build_anchor(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    teal = ctx.accent("#19d3c5")
    coral = ctx.accent("#ff6a5a")
    dark = ctx.std["metal_dark"]
    wood = ctx.std["wood"]
    building_shell(ctx, mb, site, ground_h=5.5, facade="industrial", gear=False)
    top = GROUND + H + 0.46
    # boardwalk deck and railing out front
    px, pz = W(0, d / 2 + 3.4)
    mb.box(wood, px, GROUND + 0.16, pz, w * 0.98, 0.24, 6.8, yaw=yaw, top_mat=wood)
    for lx in (-w * 0.42, -w * 0.14, w * 0.14, w * 0.42):
        qx, qz = W(lx, d / 2 + 6.5)
        mb.box(wood, qx, GROUND + 1.0, qz, 0.28, 1.9, 0.28, yaw=yaw)
        mb.box(wood, qx, GROUND + 2.7, qz, 0.26, 1.6, 0.26, yaw=yaw)
    qx, qz = W(0, d / 2 + 6.5)
    mb.box(teal, qx, GROUND + 3.05, qz, w * 0.88, 0.14, 0.16, yaw=yaw)
    mb.box(wood, qx, GROUND + 1.6, qz, w * 0.88, 0.14, 0.14, yaw=yaw)
    # balcony over the entrance
    px, pz = W(0, d / 2 + 1.9)
    mb.box(wood, px, GROUND + 6.4, pz, w * 0.82, 0.3, 3.6, yaw=yaw, top_mat=wood)
    qx, qz = W(0, d / 2 + 3.62)
    mb.box(teal, qx, GROUND + 7.5, qz, w * 0.8, 0.12, 0.14, yaw=yaw)
    for lx in (-w * 0.39, -w * 0.13, w * 0.13, w * 0.39):
        qx, qz = W(lx, d / 2 + 3.6)
        mb.box(wood, qx, GROUND + 7.0, qz, 0.2, 1.15, 0.2, yaw=yaw)
    for lx in (-w * 0.38, w * 0.38):
        qx, qz = W(lx, d / 2 + 3.3)
        mb.box(wood, qx, GROUND + 3.3, qz, 0.36, 5.9, 0.36, yaw=yaw)
    # doors and teal windows
    for lx, mat, ww in ((-8.0, ctx.std["glass"], 6.0), (5.0, ctx.std["glass"], 6.0)):
        px, pz = W(lx, d / 2 + 0.15)
        mb.box(mat, px, GROUND + 2.6, pz, ww, 3.6, 0.24, yaw=yaw)
        for sx in (-ww / 2 - 0.2, ww / 2 + 0.2):
            qx, qz = W(lx + sx, d / 2 + 0.26)
            mb.box(teal, qx, GROUND + 2.6, qz, 0.26, 4.0, 0.28, yaw=yaw)
    front_sign(ctx, mb, site, y=GROUND + H * 0.74, max_w=28.0, h=6.4, dist_frac=0.74)
    # roof anchor emblem
    ax, az = W(0.0, -d / 2 + 9.0)
    mb.cylinder(teal, (ax, top, az), (ax, top + 8.2, az), 0.42, 0.42, segments=8, caps=True)
    mb.box(coral, ax, top + 6.4, az, 5.4, 0.42, 0.42, yaw=yaw)
    for sgn in (-1, 1):
        ex, ez = W(sgn * 2.6, -d / 2 + 9.0)
        mb.cylinder(coral, (ax, top + 5.6, az), (ex, top + 1.4, ez), 0.34, 0.34, segments=7, caps=True)
        tx, tz = W(sgn * 2.8, -d / 2 + 9.0)
        mb.box(coral, tx, top + 2.0, tz, 1.5, 0.4, 0.4, yaw=yaw)
    qx, qz = W(0.0, -d / 2 + 9.0)
    mb.cylinder(coral, (qx, top + 8.2, qz), (qx, top + 9.0, qz), 0.9, 0.9, segments=12, caps=False)
    # wooden crates and a fish-drying rack
    for lx, lz, sx in ((-15.0, d / 2 + 5.2, 1.6), (-12.4, d / 2 + 4.8, 1.2), (14.0, d / 2 + 5.2, 1.5)):
        px, pz = W(lx, lz)
        mb.box(wood, px, GROUND + 0.7, pz, sx, 1.2, sx, yaw=yaw, top_mat=wood)
    for lx in (10.5, 16.0):
        px, pz = W(lx, d / 2 + 5.6)
        mb.cylinder(dark, (px, GROUND + 0.28, pz), (px, GROUND + 2.6, pz), 0.08, 0.08, segments=5, caps=False)
    px, pz = W(13.2, d / 2 + 5.6)
    mb.box(dark, px, GROUND + 2.5, pz, 6.4, 0.1, 0.1, yaw=yaw)


# ---------------------------------------------------------------- Rustline Mecha Bay
def build_mechabay(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    orange = ctx.accent("#ff6a3d")
    yellow = ctx.accent("#ffb020")
    dark = ctx.std["metal_dark"]
    metal = ctx.std["metal_light"]
    garage = ctx.std["garage"]
    building_shell(ctx, mb, site, ground_h=5.6, facade="industrial", tile_w=18.0, gear=False)
    top = GROUND + H + 0.46
    # four huge roll-up doors on the bridge-facing front
    for i, lx in enumerate((-12.0, -4.0, 4.0, 12.0)):
        px, pz = W(lx, d / 2 + 0.16)
        mb.box(garage, px, GROUND + 5.7, pz, 6.7, 11.0, 0.3, yaw=yaw, top_mat=garage)
        for k in range(8):
            qx, qz = W(lx, d / 2 + 0.33)
            mb.box(ctx.std["metal"], qx, GROUND + 1.1 + k * 1.3, qz, 6.3, 0.07, 0.12, yaw=yaw)
        for sx in (-3.65, 3.65):
            qx, qz = W(lx + sx, d / 2 + 0.28)
            mb.box(yellow, qx, GROUND + 5.7, qz, 0.34, 11.6, 0.36, yaw=yaw)
        qx, qz = W(lx, d / 2 + 0.3)
        mb.box(orange, qx, GROUND + 8.8, qz, 4.5, 0.42, 0.2, yaw=yaw)
        qx, qz = W(lx, d / 2 + 0.28)
        mb.box(orange, qx, GROUND + 11.42, qz, 8.0, 0.34, 0.36, yaw=yaw)
    # entrance canopy
    px, pz = W(0, d / 2 + 1.3)
    mb.box(dark, px, GROUND + 12.4, pz, 31.0, 0.4, 2.6, yaw=yaw, top_mat=ctx.std["roof"])
    px, pz = W(0, d / 2 + 2.62)
    mb.box(orange, px, GROUND + 12.35, pz, 30.6, 0.18, 0.18, yaw=yaw)
    px, pz = W(0, d / 2 + 0.5)
    mb.box(ctx.std["neon_white"], px, GROUND + 12.16, pz, 24.0, 0.06, 0.2, yaw=yaw)
    front_sign(ctx, mb, site, y=GROUND + H * 0.81, max_w=32.0, h=7.4, dist_frac=0.81)
    # rooftop gantry crane
    for lx in (-(w / 2 - 2.2), w / 2 - 2.2):
        px, pz = W(lx, 0.0)
        mb.box(dark, px, top + 0.75, pz, 0.55, 0.55, d * 0.86, yaw=yaw)
        for lz in (-d * 0.34, 0.0, d * 0.34):
            qx, qz = W(lx, lz)
            mb.box(metal, qx, top + 0.2, qz, 0.9, 0.4, 1.4, yaw=yaw)
    cz_l = 9.0
    px, pz = W(0.0, cz_l)
    mb.box(orange, px, top + 2.1, pz, w * 0.86, 1.25, 1.4, yaw=yaw, top_mat=orange)
    for sx in (-w * 0.41, w * 0.41):
        qx, qz = W(sx, cz_l)
        mb.box(dark, qx, top + 1.55, qz, 2.4, 1.1, 2.8, yaw=yaw, top_mat=dark)
    px, pz = W(4.0, cz_l)
    mb.box(dark, px, top + 1.25, pz, 2.6, 1.2, 2.3, yaw=yaw, top_mat=metal)
    for sx in (-0.55, 0.55):
        qx, qz = W(4.0 + sx, cz_l)
        mb.cylinder(metal, (qx, top + 0.65, qz), (qx, top - 3.4, qz), 0.07, 0.07, segments=5, caps=False)
    px, pz = W(4.0, cz_l)
    mb.box(yellow, px, top - 3.7, pz, 1.1, 0.7, 0.8, yaw=yaw)
    # roof vents and charging units
    for lx, lz in ((-10.0, -17.0), (9.0, -18.0), (-11.0, 2.0)):
        px, pz = W(lx, lz)
        mb.box(dark, px, top + 1.0, pz, 3.0, 2.0, 2.6, yaw=yaw, top_mat=metal)
    # coolant tanks beside the doors (inside the pad)
    for lx in (-(w / 2 + 2.6),):
        px, pz = W(lx, d / 2 - 5.0)
        mb.cylinder(metal, (px, GROUND + 0.14, pz), (px, GROUND + 5.2, pz), 1.2, 1.2, segments=12, caps=True)
        mb.cylinder(orange, (px, GROUND + 4.4, pz), (px, GROUND + 4.9, pz), 1.26, 1.26, segments=12, caps=False)
    # inspection bay light sign at the roadside corner
    px, pz = W(w / 2 - 1.0, d / 2 - 1.0)
    add_sign(ctx, mb, "CLASS-M BAYS 1-4", W(w / 2 + 1.8, d / 2 + 0.4)[0], GROUND + 3.4, W(w / 2 + 1.8, d / 2 + 0.4)[1], 1.5,
             facing=site["facing"], color="#ffb020", w=7.0, kicker="LICENSE INSPECTION", sub=None)


# ---------------------------------------------------------------- Rustline Mech Parking
def _pad_rect(mb, W, yaw, lx, lz, pw, pd, mat, y):
    for (ox, oz, sx, sz) in ((0, -pd / 2, pw, 0.18), (0, pd / 2, pw, 0.18), (-pw / 2, 0, 0.18, pd), (pw / 2, 0, 0.18, pd)):
        px, pz = W(lx + ox, lz + oz)
        mb.box(mat, px, y, pz, sx, 0.04, sz, yaw=yaw)


def build_parking(ctx, mb, site):
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    yaw, W = local_frame(x, z, site["facing"])
    amber = ctx.accent("#ffb020")
    cyan = ctx.accent("#13e0ff")
    dark = ctx.std["metal_dark"]
    metal = ctx.std["metal"]
    # slab
    px, pz = W(0, 0)
    mb.box(ctx.std["parking"], px, GROUND + 0.06, pz, w + 7, 0.15, d + 7, yaw=yaw, top_mat=ctx.std["parking"])
    top = GROUND + 0.145
    # lane markings
    for lz in (-0.4, 0.4):
        qx, qz = W(0, lz)
        mb.box(amber, qx, top + 0.025, qz, w - 6, 0.02, 0.16, yaw=yaw)
    # 6 pads: south row P1-P3, north row P4-P6
    pads = {1: (-24.0, 10.6), 2: (0.0, 10.6), 3: (24.0, 10.6), 4: (-24.0, -10.6), 5: (0.0, -10.6), 6: (24.0, -10.6)}
    for num, (lx, lz) in pads.items():
        _pad_rect(mb, W, yaw, lx, lz, 13.0, 18.6, amber, top + 0.02)
        qx, qz = W(lx, lz - 7.5)
        add_plaque(ctx, mb, f"P{num}", qx, qz, 5.0, y=top + 0.045, color="#ffb020", kicker="MECH PAD" if num != 6 else "RESERVED")
    # mechs on five pads, one empty reserved pad
    mechs = [
        (1, 14.2, "#ff6a3d", "#13e0ff", 0),
        (2, 11.4, "#19d3c5", "#ffb020", 1),
        (3, 15.0, "#c9d4e0", "#ff2e88", 1),
        (4, 12.6, "#f5d90a", "#ff2e88", 0),
        (5, 13.2, "#7a5cff", "#9dff5a", 1),
    ]
    for num, ht, col, accent_col, style in mechs:
        lx, lz = pads[num]
        qx, qz = W(lx, lz - 1.0)
        add_mech(ctx, mb, qx, top + 0.02, qz, yaw=0.0 if site["facing"] == "S" else yaw, height=ht, color=col, accent_color=accent_col, style=style)
    # empty pad P6: wheel chocks and barrier
    lx, lz = pads[6]
    qx, qz = W(lx, lz + 4.0)
    mb.box(ctx.std["metal_dark"], qx, top + 0.35, qz, 8.0, 0.5, 0.5, yaw=yaw + 0.0)
    for sx in (-3.4, 3.4):
        qx, qz = W(lx + sx, lz + 4.0)
        mb.box(amber, qx, top + 0.7, qz, 0.7, 0.7, 0.7, yaw=yaw)
    # fence around three sides
    pts = [W(-w / 2 - 2.8, d / 2 + 2.8), W(-w / 2 - 2.8, -d / 2 - 2.8), W(w / 2 + 2.8, -d / 2 - 2.8), W(w / 2 + 2.8, d / 2 + 2.8),
           W(12.0, d / 2 + 2.8), W(12.0, d / 2 + 0.2), W(-12.0, d / 2 + 0.2), W(-12.0, d / 2 + 2.8), W(-w / 2 - 2.8, d / 2 + 2.8)]
    add_fence(mb, ctx, pts[:4], y=GROUND + 0.13, height=1.6, accent=amber, post_every=8.0)
    add_fence(mb, ctx, [W(-w / 2 - 2.8, d / 2 + 2.8), W(-10.0, d / 2 + 2.8)], y=GROUND + 0.13, height=1.6, accent=amber, post_every=8.0)
    add_fence(mb, ctx, [W(10.0, d / 2 + 2.8), W(w / 2 + 2.8, d / 2 + 2.8)], y=GROUND + 0.13, height=1.6, accent=amber, post_every=8.0)
    # gantry sign at the entrance
    gz = d / 2 + 3.4
    for lx in (-17.0, 17.0):
        px, pz = W(lx, gz)
        mb.box(dark, px, GROUND + 5.8, pz, 0.5, 11.6, 0.5, yaw=yaw)
        mb.box(amber, px, GROUND + 0.6, pz, 0.7, 1.2, 0.7, yaw=yaw)
    px, pz = W(0, gz)
    mb.box(dark, px, GROUND + 11.3, pz, 35.0, 0.5, 0.6, yaw=yaw)
    add_sign(ctx, mb, "RUSTLINE MECH PARKING", px, GROUND + 11.0, W(0, gz + 0.36)[1], 7.4,
             facing=site["facing"], color="#ffb020", w=29.6, sub="OUTSIDE CITY LIMITS · LICENSE REQUIRED BEYOND CHECKPOINT",
             kicker="PARK · PLUG IN · RIDE THE METROLINK")
    # pay station kiosk
    kx, kz = W(-31.0, d / 2 + 0.2)
    mb.box(dark, kx, GROUND + 1.6, kz, 2.4, 3.0, 1.7, yaw=yaw, top_mat=ctx.std["roof"])
    mb.box(cyan, W(-31.0, d / 2 + 1.08)[0], GROUND + 2.0, W(-31.0, d / 2 + 1.08)[1], 1.6, 1.0, 0.08, yaw=yaw)
    add_sign(ctx, mb, "PAY HERE", W(-31.0, d / 2 + 1.2)[0], GROUND + 3.28, W(-31.0, d / 2 + 1.2)[1], 0.9, facing=site["facing"], color="#13e0ff", w=3.6, kicker=None, sub=None)
    # street-side warning totem near the bridge
    wx, wz = W(-w / 2 - 2.0, d / 2 + 6.5)
    mb.box(dark, wx, GROUND + 3.0, wz, 0.4, 6.0, 0.4, yaw=yaw)
    add_sign(ctx, mb, "NO MECHA BEYOND THIS POINT", wx, GROUND + 6.7, wz, 2.6, facing="S", color="#ffb020", w=10.4,
             kicker="CITY LIMIT · SMC 44-B", sub=None)


# ---------------------------------------------------------------- Marina / Docks
def _pier(ctx, mb, x, z0, z1, width=3.4, plaque=None, plaque_color="#13e0ff", lamp_color="#ffb020", y=GROUND):
    wood = ctx.std["wood"]
    dark = ctx.std["metal_dark"]
    lamp = ctx.neon_lamp(lamp_color)
    zc = (z0 + z1) / 2.0
    L = z1 - z0
    mb.box(wood, x, 0.82, zc, width, 0.34, L, top_mat=wood)
    for sx in (-width / 2 + 0.15, width / 2 - 0.15):
        mb.box(ctx.accent(plaque_color) if plaque_color else dark, x + sx, 1.0, zc, 0.12, 0.04, L)
    # fender piles
    z = z0 + 2.0
    while z <= z1:
        for sx in (-width / 2 - 0.05, width / 2 + 0.05):
            mb.cylinder(dark, (x + sx, -2.5, z), (x + sx, 1.3, z), 0.2, 0.18, segments=6, caps=True)
        z += 7.0
    # lamp posts on alternating sides
    for i, zz in enumerate((z0 + 5.0, (z0 + z1) / 2.0, z1 - 5.0)):
        sx = (1 if i % 2 == 0 else -1) * (width / 2 - 0.25)
        mb.cylinder(dark, (x + sx, 1.0, zz), (x + sx, 4.2, zz), 0.09, 0.06, segments=5, caps=False)
        mb.sphere(lamp, (x + sx, 4.4, zz), (0.26, 0.3, 0.26), lat=5, lon=8)
    if plaque:
        add_plaque(ctx, mb, plaque, x, z0 + 2.6, 4.6, y=1.04, color=plaque_color, kicker=None)


def build_marina(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    building_shell(ctx, mb, site, ground_h=4.9, facade="office", gear=False)
    front_sign(ctx, mb, site, y=GROUND + 6.2, max_w=16.0, h=2.6, dist_frac=0.7)
    # boardwalk along the shore
    mb.box(ctx.std["wood"], 226.0, GROUND + 0.14, 270.0, 136.0, 0.28, 5.0, top_mat=ctx.std["wood"])
    for xx in range(162, 296, 12):
        mb.box(ctx.std["metal_dark"], xx, GROUND + 0.75, 272.35, 0.14, 1.1, 0.14)
    mb.box(ctx.accent("#13e0ff"), 226.0, GROUND + 1.32, 272.35, 134.0, 0.09, 0.1)
    # four piers and moored boats
    pier_xs = [196.0, 220.0, 244.0, 268.0]
    boat_cols = ["#e8eef5", "#13e0ff", "#c9d4e0", "#7a5cff", "#e8eef5", "#ffb020", "#19d3c5", "#ff6a3d"]
    yachts = [True, False, True, True, False, True, False, True]
    lengths = [10.5, 7.5, 11.5, 8.5, 7.0, 10.0, 8.0, 9.0]
    k = 0
    for i, px in enumerate(pier_xs):
        z0 = shore_z(px) + 1.0
        z1 = z0 + 72.0
        _pier(ctx, mb, px, z0, z1, width=3.4, plaque=f"PIER {i + 1}", plaque_color="#13e0ff", lamp_color="#13e0ff")
        for j, dz in enumerate((16.0, 36.0, 56.0)):
            if k >= len(boat_cols):
                break
            side = 1 if (j + i) % 2 == 0 else -1
            add_boat(ctx, mb, px + side * 3.7, z0 + dz, yaw=0.0 if j % 2 == 0 else math.pi, length=lengths[k],
                     color=boat_cols[k], accent_color="#13e0ff" if k % 2 == 0 else "#ff2e88", cabin=yachts[k])
            k += 1
    add_plaque(ctx, mb, "GLASSWATER MARINA", 226.0, 266.0, 24.0, y=GROUND + 0.18, color="#13e0ff", kicker="PIERS 1-4 · FUEL DOCK · BERTHS 1-22")


def build_docks(ctx, mb, site):
    """Foundry Docks pseudo-site: piers, gantry cranes, containers and skiffs."""
    wood = ctx.std["wood"]
    dark = ctx.std["metal_dark"]
    orange = ctx.accent("#ff6a3d")
    teal = ctx.accent("#19d3c5")
    # shore containers
    for (cx, cz, col, yw) in ((-236.0, 293.0, "#ff6a3d", 0.0), (-230.0, 296.4, "#19d3c5", 0.0), (-210.0, 293.0, "#e8eef5", 0.0),
                              (-204.0, 296.4, "#f5d90a", 0.0), (-222.0, 293.0, "#13e0ff", 0.0), (-226.0, 296.4, "#ff2e88", 0.0)):
        add_container(ctx, mb, cx, GROUND + 0.13, cz, yaw=yw, color=col)
    add_container(ctx, mb, -230.0, GROUND + 0.13 + 2.66, 296.4, yaw=0.0, color="#7a5cff")
    add_container(ctx, mb, -210.0, GROUND + 0.13 + 2.66, 293.0, yaw=0.0, color="#ff6a3d")
    # two gantry cranes at the shore
    for (cx, cz, col) in ((-261.0, 303.0, orange), (-160.0, 302.0, teal)):
        mb.box(ctx.std["concrete"], cx, GROUND + 0.5, cz, 7.0, 1.0, 7.0, top_mat=ctx.std["concrete_light"])
        mb.box(ctx.std["metal_dark"], cx, GROUND + 11.5, cz, 2.6, 22.0, 2.6, top_mat=ctx.std["metal"])
        for k in range(5):
            mb.box(col, cx, GROUND + 4.0 + k * 4.0, cz + 1.34, 2.2, 0.24, 0.12)
        # boom reaching out over the water (south, +Z)
        mb.box(ctx.car_color("#ffb020"), cx, GROUND + 21.6, cz + 11.0, 1.8, 1.9, 30.0, top_mat=ctx.std["metal"])
        mb.box(ctx.std["metal_dark"], cx, GROUND + 26.0, cz - 0.4, 2.6, 6.0, 2.6, top_mat=ctx.std["metal_dark"])
        mb.box(ctx.std["glass"], cx + 1.42, GROUND + 25.0, cz - 0.4, 0.2, 1.4, 2.0)
        mb.cylinder(col, (cx, GROUND + 28.8, cz - 0.4), (cx, GROUND + 22.4, cz + 24.0), 0.12, 0.12, segments=5, caps=False)
        mb.cylinder(dark, (cx, GROUND + 22.3, cz + 22.0), (cx, GROUND + 11.0, cz + 22.0), 0.09, 0.09, segments=5, caps=False)
        mb.box(col, cx, GROUND + 10.2, cz + 22.0, 1.4, 1.2, 1.4, top_mat=dark)
        mb.sphere(ctx.std["neon_red"], (cx, GROUND + 29.2, cz - 0.4), (0.32, 0.32, 0.32), lat=5, lon=8)
    # piers
    for i, px in enumerate((-250.0, -226.0, -202.0, -178.0)):
        z0 = shore_z(px) + 1.5
        z1 = z0 + 76.0
        _pier(ctx, mb, px, z0, z1, width=4.2, plaque=f"DOCK {i + 1}", plaque_color="#ff6a3d", lamp_color="#ffb020")
    # cargo skiffs
    add_boat(ctx, mb, -246.0, shore_z(-250.0) + 1.5 + 30.0, yaw=0.0, length=11.0, color="#ff6a3d", accent_color="#19d3c5", cabin=True)
    add_boat(ctx, mb, -254.0, shore_z(-250.0) + 1.5 + 56.0, yaw=math.pi, length=9.0, color="#19d3c5", accent_color="#ffb020", cabin=False)
    add_boat(ctx, mb, -222.0, shore_z(-226.0) + 1.5 + 40.0, yaw=0.0, length=10.0, color="#2a3b4a", accent_color="#19d3c5", cabin=True)
    add_boat(ctx, mb, -174.0, shore_z(-178.0) + 1.5 + 24.0, yaw=math.pi, length=8.5, color="#c9d4e0", accent_color="#ff6a3d", cabin=True)
    # a small fuel / cargo barge parked at the far end of Dock 2
    bx, bz = -221.4, shore_z(-226.0) + 1.5 + 67.0
    mb.box(ctx.car_color("#2a3446"), bx, 0.7, bz, 15.0, 1.1, 4.4, top_mat=ctx.std["metal"])
    mb.box(orange, bx, 1.3, bz, 14.2, 0.12, 4.5)
    mb.box(ctx.std["metal_dark"], bx - 4.0, 2.3, bz, 4.0, 2.0, 3.4, top_mat=ctx.std["roof"])
    mb.box(ctx.car_color("#ffb020"), bx + 2.0, 2.2, bz, 5.0, 1.8, 3.2, top_mat=ctx.std["roof"])
    mb.box(ctx.std["neon_white"], bx + 7.46, 0.9, bz - 1.0, 0.08, 0.24, 0.36)
    mb.box(ctx.std["neon_white"], bx + 7.46, 0.9, bz + 1.0, 0.08, 0.24, 0.36)
    add_plaque(ctx, mb, "FOUNDRY DOCKS", -212.5, 301.0, 26.0, y=GROUND + 0.18, color="#ff6a3d", kicker="BERTHS 1-4 · TIDEBORN TURF · NO TRESPASS AFTER DARK")


# ---------------------------------------------------------------- Rustline Checkpoint
def build_checkpoint(ctx, mb):
    x = 331.0
    z = -110.0
    yellow = ctx.accent("#f5d90a")
    orange = ctx.accent("#ff6a3d")
    cyan = ctx.accent("#13e0ff")
    dark = ctx.std["metal_dark"]
    metal = ctx.std["metal_light"]
    # big arch across the road
    for zs in (-8.8, 8.8):
        mb.box(dark, x, ROAD_Y + 5.4, z + zs, 1.8, 10.8, 1.8, top_mat=dark)
        for k in range(4):
            mb.box(yellow, x + (0.92 if k % 2 == 0 else -0.92), ROAD_Y + 1.2 + k * 2.6, z + zs, 0.06, 0.6, 1.84)
            mb.box(yellow, x, ROAD_Y + 1.2 + k * 2.6, z + zs + (0.92 if k % 2 == 0 else -0.92), 1.84, 0.6, 0.06)
    mb.box(dark, x, ROAD_Y + 11.4, z, 2.4, 1.9, 21.0, top_mat=dark)
    for zs in (-10.45, 10.45):
        mb.box(yellow, x, ROAD_Y + 11.4, z + zs * 0.985, 2.46, 1.9, 0.14)
    for yy in (ROAD_Y + 10.5, ROAD_Y + 12.3):
        mb.box(yellow, x, yy, z, 2.5, 0.14, 20.8)
    # signs on the arch (eastbound traffic heading into the city sees +X face; westbound sees -X)
    add_sign(ctx, mb, "CITY LIMIT", x + 1.26, ROAD_Y + 11.4, z, 4.7, facing="E", color="#f5d90a", w=19.0,
             sub="MECHA LICENSE REQUIRED BEYOND THIS POINT", kicker="SABLEWAKE MUNICIPAL CODE 44-B")
    add_sign(ctx, mb, "RUSTLINE YARD", x - 1.26, ROAD_Y + 11.4, z, 4.7, facing="W", color="#ff6a3d", w=19.0,
             sub="MECHA BAY · PARKING · REDLINE GAS", kicker="LEAVING CITY LIMITS · DRIVE SAFE")
    # scanner gantry just inside the limit
    sx = x - 4.0
    for zs in (-7.6, 7.6):
        mb.box(metal, sx, ROAD_Y + 3.6, z + zs, 0.4, 7.2, 0.4)
        mb.box(cyan, sx, ROAD_Y + 3.9, z + zs, 0.46, 4.0, 0.46)
    mb.box(metal, sx, ROAD_Y + 7.1, z, 0.5, 0.42, 15.6, top_mat=metal)
    mb.box(cyan, sx, ROAD_Y + 6.86, z, 0.56, 0.1, 14.8)
    add_sign(ctx, mb, "LICENSE SCANNER", sx + 0.32, ROAD_Y + 7.35, z, 1.9, facing="E", color="#13e0ff", w=7.6, kicker="CLASS-M CHECK", sub=None)
    # barriers across the two inbound lanes
    for cz in (-114.8, -111.0):
        mb.box(dark, x + 3.0, ROAD_Y + 0.55, cz - 1.55, 0.5, 1.1, 0.5)
        for k in range(4):
            mb.box(ctx.std["neon_red"] if k % 2 == 0 else ctx.std["neon_white"], x + 3.0, ROAD_Y + 1.2, cz - 0.3 - k * 0.82, 0.26, 0.24, 0.8)
        mb.box(dark, x + 3.0, ROAD_Y + 0.5, cz + 1.55, 0.45, 1.0, 0.45)
    # road warning decal
    add_plaque(ctx, mb, "MECHA LICENSE REQUIRED BEYOND THIS POINT", x - 12.0, z, 30.0, y=ROAD_Y + 0.06, color="#f5d90a", kicker="CITY LIMIT · SMC 44-B")
    # small guard booth on the south sidewalk
    bx, bz = x + 2.0, z + 11.0
    mb.box(ctx.std["concrete_light"], bx, GROUND + 1.5, bz, 3.2, 3.0, 3.2, top_mat=ctx.std["roof"])
    mb.box(ctx.std["glass"], bx, GROUND + 2.0, bz - 1.62, 2.4, 1.2, 0.1)
    mb.box(yellow, bx, GROUND + 3.15, bz, 3.5, 0.25, 3.5)
    mb.sphere(ctx.std["neon_red"], (bx, GROUND + 3.5, bz), (0.22, 0.22, 0.22), lat=4, lon=6)
