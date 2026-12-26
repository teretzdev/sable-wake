"""Site dispatch and procedural filler blocks."""
import math
import random

from glb_core import MeshBuilder, cross, sub, normalize
from city_context import GROUND, ROAD_Y, ISLAND_RX, ISLAND_RZ, ISLAND_EXP, RING_RX, RING_RZ
from build_env import add_sign, add_plaque, plane_mat, qrot_local
from sites_common import building_shell, front_sign, local_frame, roof_gear
from sites_retail import (build_shop, build_clinic, build_fuel, build_liquor, build_dispensary, build_club,
                          build_arcade, build_hotel, build_tower, build_generic_office)
from sites_civic import (build_square, build_hospital, build_police, build_fire, build_cityhall, build_library,
                         build_waterworks, build_substation)
from sites_foundry import (build_warehouse, build_kennel, build_anchor, build_mechabay, build_parking, build_marina,
                           build_docks, build_checkpoint)


def build_site(ctx, mb, site):
    sp = site.get("special", "")
    if sp == "square":
        build_square(ctx, mb, site)
    elif sp == "hospital":
        build_hospital(ctx, mb, site)
    elif sp == "police":
        build_police(ctx, mb, site)
    elif sp == "fire":
        build_fire(ctx, mb, site)
    elif sp == "cityhall":
        build_cityhall(ctx, mb, site)
    elif sp == "library":
        build_library(ctx, mb, site)
    elif sp == "waterworks":
        build_waterworks(ctx, mb, site)
    elif sp == "substation":
        build_substation(ctx, mb, site)
    elif sp == "tower":
        build_tower(ctx, mb, site)
    elif sp == "hotel":
        build_hotel(ctx, mb, site)
    elif sp == "club":
        build_club(ctx, mb, site)
    elif sp == "arcade":
        build_arcade(ctx, mb, site)
    elif sp == "fuel":
        build_fuel(ctx, mb, site)
    elif sp == "liquor":
        build_liquor(ctx, mb, site)
    elif sp == "dispensary":
        build_dispensary(ctx, mb, site)
    elif sp == "shop":
        build_shop(ctx, mb, site)
    elif sp == "clinic":
        build_clinic(ctx, mb, site)
    elif sp == "office":
        build_generic_office(ctx, mb, site)
    elif sp == "gang_kennel":
        build_kennel(ctx, mb, site)
    elif sp == "gang_anchor":
        build_anchor(ctx, mb, site)
    elif sp == "warehouse":
        build_warehouse(ctx, mb, site)
    elif sp == "mechabay":
        build_mechabay(ctx, mb, site)
    elif sp == "parking":
        build_parking(ctx, mb, site)
    elif sp == "marina":
        build_marina(ctx, mb, site)
    elif sp == "docks":
        build_docks(ctx, mb, site)
    else:
        build_generic_office(ctx, mb, site)


# ---------------------------------------------------------------- filler blocks
COLS = [(-308.5, -151.5), (-128.5, -13.5), (13.5, 148.5), (171.5, 308.5)]
ROWS = [(-218.5, -121.5), (-98.5, 6.5), (33.5, 128.5), (151.5, 278.0)]
FILLER_SIGNS = [
    ("NOVA ARMS", "#13e0ff", "RESIDENCES"), ("TIDE DATA", "#7a5cff", "DATA · CLOUD · SECURE"), ("HELIX CLINIC", "#9dff5a", "WALK-IN"),
    ("LUCKY 8", "#ffb020", "PAWN · LOANS"), ("RAMEN ZERO", "#ff6a3d", "OPEN LATE"), ("CAPSULE HOTEL", "#ff2e88", "ROOMS BY THE HOUR"),
    ("KITE OPTICS", "#13e0ff", "EYES · LENSES · IMPLANTS"), ("MOTH & MAIL", "#ffb020", "POST · PARCELS"), ("ORBITAL COFFEE", "#ffb020", "ROASTED OFF-WORLD"),
    ("STATIC TEA", "#9dff5a", "TEA · KRATOM · TONICS"), ("REDLINE CYCLES", "#ff6a3d", "REPAIR · PARTS"), ("HALO PHARMA", "#13e0ff", "24H PHARMACY"),
    ("THE GREY MARKET", "#c9d4e0", "USED · UNTESTED"), ("SIREN FITNESS", "#ff2e88", "24H GYM"), ("BLUE HOUR", "#13e0ff", "BAR · NOODLES"),
    ("PIXEL BODEGA", "#9dff5a", "GROCERY · ICE"),
]
FILLER_FACING = {"S": "S", "N": "N", "E": "E", "W": "W"}


def _overlap(a, b, pad=0.0):
    return not (a[2] + pad <= b[0] or b[2] + pad <= a[0] or a[3] + pad <= b[1] or b[3] + pad <= a[1])


def _ring_ok(x, z, margin=0.94):
    f = (abs(x) / RING_RX) ** ISLAND_EXP + (abs(z) / RING_RZ) ** ISLAND_EXP
    return not (margin < f < 1.0 + (1.12 - 1.0))


def _island_ok(x, z):
    return (abs(x) / ISLAND_RX) ** ISLAND_EXP + (abs(z) / ISLAND_RZ) ** ISLAND_EXP < 0.90


def _district_for(x, z):
    if z < -110:
        return "neon-row" if x >= -140 else "the-stack"
    if x < -140:
        return "foundry-flats" if z > 20 else "the-stack"
    if z >= 140:
        return "glasswater" if x >= 160 else "undertow"
    if x >= 160:
        return "glasswater"
    return "meridian-core"


def build_fillers(ctx, mb, sites, stations):
    rng = random.Random(208904)
    placed = []
    for s in sites:
        pad = 5.5
        sp = s.get("special")
        if sp in ("fuel",):
            pad = 9.0
        elif sp in ("warehouse", "mechabay"):
            pad = 8.0
        elif sp == "parking":
            pad = 5.0
        placed.append((s["x"] - s["w"] / 2, s["z"] - s["d"] / 2, s["x"] + s["w"] / 2, s["z"] + s["d"] / 2, pad))
    # station platform and lift footprints
    for st in stations:
        sx, sz, side = st["x"], st["z"], st["side"]
        if side in ("N", "S"):
            out = -1 if side == "N" else 1
            kz = sz + out * 8.1
            placed.append((sx - 19, min(sz, kz) - 4.5, sx + 19, max(sz, kz) + 4.5, 1.0))
        else:
            out = 1 if side == "E" else -1
            kx = sx + out * 8.1
            placed.append((min(sx, kx) - 4.5, sz - 18, max(sx, kx) + 4.5, sz + 18, 1.0))
    # road-edge keepout for every block is already handled by safe bounds
    district_specs = {
        "meridian-core": (["office", "civic", "office"], 28, 56, 5.2, 16.0),
        "neon-row": (["neon", "office", "neon"], 18, 46, 5.2, 16.0),
        "the-stack": (["res", "res", "office"], 32, 78, 5.2, 16.0),
        "glasswater": (["office", "corp", "office"], 36, 92, 5.6, 17.0),
        "foundry-flats": (["industrial", "industrial", "office"], 12, 28, 4.6, 17.0),
        "undertow": (["res", "neon", "res"], 14, 36, 5.0, 16.0),
    }
    palette = ["#13e0ff", "#ff2e88", "#ffb020", "#9dff5a", "#7a5cff", "#ff6a3d", "#19d3c5"]
    count = 0
    sign_i = 0
    for ci, (cx0, cx1) in enumerate(COLS):
        for ri, (cz0, cz1) in enumerate(ROWS):
            midx, midz = (cx0 + cx1) / 2, (cz0 + cz1) / 2
            dist = _district_for(midx, midz)
            kinds, hmin, hmax, gh, tw = district_specs[dist]
            accepted_here = 0
            for _ in range(280):
                if accepted_here >= 5:
                    break
                w = rng.uniform(16.0, 34.0)
                d = rng.uniform(15.0, 29.0)
                x = rng.uniform(cx0 + w / 2, cx1 - w / 2) if cx1 - cx0 > w else midx
                z = rng.uniform(cz0 + d / 2, cz1 - d / 2) if cz1 - cz0 > d else midz
                # stay a little tighter against road corners
                if x + w / 2 > cx1 + 0.01 or x - w / 2 < cx0 - 0.01:
                    continue
                rect = (x - w / 2, z - d / 2, x + w / 2, z + d / 2)
                ok = True
                for (a, b, c, e, pad) in placed:
                    if _overlap(rect, (a, b, c, e), pad + 1.5):
                        ok = False
                        break
                if not ok:
                    continue
                if not (_ring_ok(rect[0], rect[1]) and _ring_ok(rect[2], rect[1]) and _ring_ok(rect[0], rect[3]) and _ring_ok(rect[2], rect[3])):
                    continue
                if not (_island_ok(rect[0], rect[1]) and _island_ok(rect[2], rect[1]) and _island_ok(rect[0], rect[3]) and _island_ok(rect[2], rect[3])):
                    continue
                placed.append(rect + (2.6,))
                accepted_here += 1
                count += 1
                H = rng.uniform(hmin, hmax)
                if dist == "the-stack" and w < 22:
                    H += 8
                kind = rng.choice(kinds)
                col = rng.choice(palette)
                acc = ctx.accent(col)
                # pad
                mb.box(ctx.std["concrete"], x, GROUND + 0.06, z, w + 5.0, 0.13, d + 5.0, top_mat=ctx.std["pad"])
                roof = ctx.std["roof"]
                if H > gh + 2.0 and kind != "industrial":
                    mb.facade_box(ctx.fmat("shop"), x, GROUND, z, w, gh, d, tile_w=12.0, tile_h=gh, roof_mat=roof)
                    mb.facade_box(ctx.fmat(kind), x, GROUND + gh, z, w, H - gh, d, tile_w=tw, tile_h=16.0, roof_mat=roof)
                else:
                    mb.facade_box(ctx.fmat(kind), x, GROUND, z, w, H, d, tile_w=tw, tile_h=16.0, roof_mat=roof)
                mb.box(roof, x, GROUND + H + 0.22, z, w * 0.96, 0.44, d * 0.96, top_mat=roof)
                # accent parapet lines near the top
                for fy in ((0.94,) if H < 40 else (0.55, 0.94)):
                    yy = GROUND + H * fy
                    mb.box(acc, x, yy, z + d / 2 + 0.05, w * 0.94, 0.16, 0.1)
                    mb.box(acc, x, yy, z - d / 2 - 0.05, w * 0.94, 0.16, 0.1)
                    mb.box(acc, x + w / 2 + 0.05, yy, z, 0.1, 0.16, d * 0.94)
                    mb.box(acc, x - w / 2 - 0.05, yy, z, 0.1, 0.16, d * 0.94)
                if H > 10 and kind != "industrial":
                    yy = GROUND + gh + 0.05
                    mb.box(acc, x, yy, z + d / 2 + 0.06, w * 0.94, 0.14, 0.12)
                    mb.box(acc, x, yy, z - d / 2 - 0.06, w * 0.94, 0.14, 0.12)
                    mb.box(acc, x + w / 2 + 0.06, yy, z, 0.12, 0.14, d * 0.94)
                    mb.box(acc, x - w / 2 - 0.06, yy, z, 0.12, 0.14, d * 0.94)
                # vertical light spines on taller blocks
                if H > 42:
                    for sgn in (-1, 1):
                        mb.box(acc, x + sgn * (w / 2 - 0.16), GROUND + (H + gh) / 2, z + d / 2 + 0.05, 0.16, H - gh - 1.6, 0.09)
                        mb.box(acc, x + sgn * (w / 2 - 0.16), GROUND + (H + gh) / 2, z - d / 2 - 0.05, 0.16, H - gh - 1.6, 0.09)
                # rooftop gear
                top = GROUND + H + 0.44
                for k in range(1 if H < 24 else 3):
                    lx, lz = rng.uniform(-w * 0.28, w * 0.28), rng.uniform(-d * 0.28, d * 0.28)
                    sx, sz, sy = rng.uniform(2.0, 4.4), rng.uniform(2.0, 3.8), rng.uniform(0.9, 2.2)
                    mb.box(ctx.std["metal_dark"], x + lx, top + sy / 2, z + lz, sx, sy, sz, top_mat=ctx.std["metal"])
                if H > 52:
                    mb.cylinder(ctx.std["metal_light"], (x + w * 0.2, top, z - d * 0.2), (x + w * 0.2, top + min(14.0, 5.0 + H * 0.08), z - d * 0.2), 0.2, 0.06, segments=6, caps=False)
                    mb.sphere(ctx.std["neon_red"], (x + w * 0.2, top + min(14.0, 5.0 + H * 0.08) + 0.25, z - d * 0.2), (0.3, 0.3, 0.3), lat=4, lon=6)
                # storefront sign on some buildings
                if rng.random() < 0.62:
                    text, scol, kick = FILLER_SIGNS[sign_i % len(FILLER_SIGNS)]
                    sign_i += 1
                    # face toward the en-route road side: choose short end, alternate
                    f = rng.choice(["S", "N", "E", "W"])
                    side_len = w if f in ("S", "N") else d
                    ww = min(side_len * 0.8, 14.0)
                    hh = ww / 4.0
                    yy = GROUND + H * rng.uniform(0.58, 0.84)
                    if f == "S":
                        add_sign(ctx, mb, text, x, yy, z + d / 2 + 0.14, hh, facing="S", color=scol, w=ww, kicker=kick, sub=None)
                    elif f == "N":
                        add_sign(ctx, mb, text, x, yy, z - d / 2 - 0.14, hh, facing="N", color=scol, w=ww, kicker=kick, sub=None)
                    elif f == "E":
                        add_sign(ctx, mb, text, x + w / 2 + 0.14, yy, z, hh, facing="E", color=scol, w=ww, kicker=kick, sub=None)
                    else:
                        add_sign(ctx, mb, text, x - w / 2 - 0.14, yy, z, hh, facing="W", color=scol, w=ww, kicker=kick, sub=None)
    return count
