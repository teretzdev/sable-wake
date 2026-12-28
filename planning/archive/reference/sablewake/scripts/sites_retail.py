"""Commercial and landmark site builders: shops, clubs, hotels, towers, fuel, liquor, dispensaries."""
import math
import random

from glb_core import MeshBuilder, cross, sub, normalize
from city_context import GROUND, ROAD_Y, WALK_TOP
from build_env import add_sign, add_plaque, add_screen, add_car, add_tree, plane_mat, qrot_local
from sites_common import (building_shell, front_sign, front_edge, sign_meta, local_frame, disc, yaw_for_facing,
                          add_mech, add_bike, add_boat, add_container, add_truck, roof_gear)


def _awning(ctx, mb, site, depth=2.4, height=4.35, width_frac=0.82, sign=True, sign_sub=None, sign_h=None):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    acc = ctx.accent(site.get("color", "#13e0ff"))
    aw = w * width_frac
    lz = d / 2 + depth / 2
    wx, wz = W(0, lz)
    mb.box(ctx.std["metal_dark"], wx, GROUND + height, wz, aw, 0.24, depth, yaw=yaw, top_mat=ctx.std["roof"])
    # neon front lip and side stripes
    fx, fz = W(0, d / 2 + depth + 0.02)
    mb.box(acc, fx, GROUND + height + 0.02, fz, aw * 0.96, 0.14, 0.16, yaw=yaw)
    for sx in (-1, 1):
        px, pz = W(sx * aw * 0.46, d / 2 + depth - 0.3)
        mb.box(ctx.std["metal_dark"], px, GROUND + (height - 0.1) / 2, pz, 0.22, height - 0.1, 0.22, yaw=yaw)
    if sign:
        disp, dsub, dkick = sign_meta(site)
        ww = min(aw * 0.86, 16.0)
        hh = sign_h or min(2.0, ww / 4.0)
        ww = min(ww, hh * 4.0)
        sxw, szw = W(0, d / 2 + depth + 0.14)
        add_sign(ctx, mb, disp, sxw, GROUND + height + 0.02 + hh * 0.3, szw, hh * 0.9, facing=site["facing"],
                 color=site.get("color", "#13e0ff"), sub=sign_sub if sign_sub is not None else dsub, w=ww, kicker=dkick)
    return W, yaw


def build_shop(ctx, mb, site):
    H = site["h"]
    building_shell(ctx, mb, site, ground_h=min(4.8, H - 1.0), facade=site.get("facade", "shop"), gear=True,
                   accent_strips=H > 20)
    _awning(ctx, mb, site, depth=2.2 if H < 10 else 2.6, height=min(4.2, H * 0.55), width_frac=0.8, sign=False)
    f = site["facing"]
    y = GROUND + (H * 0.69 if H <= 12 else H * 0.8)
    front_sign(ctx, mb, site, y=y, max_w=(site["w"] * 0.74 if f in ("S", "N") else site["d"] * 0.72), dist_frac=0.8)
    # blade sign on a front corner
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    if H >= 8:
        yaw, W = local_frame(x, z, f)
        sxw, szw = W(w / 2 - 1.0, d / 2 + 0.7)
        mb.box(ctx.std["metal_dark"], sxw, GROUND + H * 0.62, szw, 0.2, 0.2, 1.4, yaw=yaw)
        # small glowing tag at the shopfront
        px, pz = W(-w * 0.36, d / 2 + 0.18)
        mb.box(ctx.accent(site.get("color", "#13e0ff")), px, GROUND + 3.4, pz, 0.55, 1.9, 0.14, yaw=yaw)


def build_clinic(ctx, mb, site):
    H = site["h"]
    building_shell(ctx, mb, site, ground_h=min(4.8, H - 1.0), facade=site.get("facade", "medical") if site["id"] == "st-ives" else "shop", gear=True)
    _awning(ctx, mb, site, depth=2.2, height=4.2, width_frac=0.82, sign=False)
    front_sign(ctx, mb, site, y=GROUND + H * 0.7, max_w=min(site["w"] * 0.78, 15.0))


def build_fuel(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    f = site["facing"]
    yaw, W = local_frame(x, z, f)
    col = site.get("color", "#ffb020")
    acc = ctx.accent(col)
    disp, dsub, dkick = sign_meta(site)
    # forecourt apron: extends to the road side
    ax, az = W(0, 1.5)
    mb.box(ctx.std["parking"], ax, GROUND + 0.06, az, w + 7.0, 0.14, d + 9.0, yaw=yaw, top_mat=ctx.std["parking"])
    # convenience store on the local -X side, rear-aligned
    sw = w * 0.42
    sd = d * 0.72
    sx_l, sz_l = -w / 2 + sw / 2, -d / 2 + sd / 2
    scx, scz = W(sx_l, sz_l)
    sh = max(7.2, H + 2.0)
    mb.facade_box(ctx.fmat("shop"), scx, GROUND + 0.13, scz, sw, sh, sd, yaw=yaw, tile_w=12.0, tile_h=5.0, roof_mat=ctx.std["roof"])
    mb.box(ctx.std["roof"], scx, GROUND + 0.13 + sh + 0.2, scz, sw * 0.97, 0.4, sd * 0.97, yaw=yaw, top_mat=ctx.std["roof"])
    mb.box(acc, scz if False else scx, GROUND + sh + 0.35, scz, sw * 0.8, 0.16, 0.16, yaw=yaw)
    # storefront sign
    ssx, ssz = W(sx_l, -d / 2 + sd + 0.16)
    add_sign(ctx, mb, "24H", ssx, GROUND + sh * 0.74, ssz, 1.6, facing=f, color=col, w=6.4, kicker="STORE · ICE · COFFEE", sub=None)
    # canopy over the pumps
    cx0 = -w / 2 + sw + 0.8
    cx1 = w / 2 - 0.2
    cw = cx1 - cx0
    cxl = (cx0 + cx1) / 2
    cd = d * 0.94
    czl = 0.7
    ccx, ccz = W(cxl, czl)
    roof_y = GROUND + 6.0
    mb.box(ctx.std["metal_dark"], ccx, roof_y, ccz, cw, 0.36, cd, yaw=yaw, top_mat=ctx.std["roof"])
    # glowing canopy edge and underside tubes
    for lx in (cx0, cx1):
        px, pz = W(lx, czl)
        mb.box(acc, px, roof_y - 0.04, pz, 0.2, 0.26, cd + 0.1, yaw=yaw)
    for lz in (czl - cd / 2, czl + cd / 2):
        px, pz = W(cxl, lz)
        mb.box(acc, px, roof_y - 0.04, pz, cw + 0.1, 0.26, 0.2, yaw=yaw)
    for lz in (czl - cd * 0.24, czl + cd * 0.24):
        px, pz = W(cxl, lz)
        mb.box(ctx.std["neon_white"], px, roof_y - 0.24, pz, cw * 0.74, 0.06, 0.16, yaw=yaw)
    # columns
    for lx in (cx0 + 1.0, cx1 - 1.0):
        for lz in (czl - cd / 2 + 1.2, czl + cd / 2 - 1.2):
            px, pz = W(lx, lz)
            mb.box(ctx.std["concrete_light"], px, GROUND + 3.1, pz, 0.42, 5.9, 0.42, yaw=yaw)
            mb.box(acc, px, GROUND + 5.3, pz, 0.46, 0.5, 0.46, yaw=yaw)
    # pump islands
    for off in (-cw * 0.22, cw * 0.22):
        px, pz = W(cxl + off, czl)
        mb.box(ctx.std["concrete_light"], px, GROUND + 0.28, pz, 1.5, 0.3, 3.8, yaw=yaw)
        for lz in (-1.0, 1.0):
            px, pz = W(cxl + off, czl + lz)
            mb.box(ctx.std["metal_dark"], px, GROUND + 1.2, pz, 0.95, 1.6, 0.7, yaw=yaw, top_mat=ctx.std["metal"])
            mb.box(acc, px, GROUND + 1.62, pz, 0.72, 0.36, 0.74, yaw=yaw)
    # price / brand totem at the road corner
    tx, tz = W(w / 2 - 2.2, d / 2 + 3.8)
    mb.box(ctx.std["metal_dark"], tx, GROUND + 3.6, tz, 0.42, 7.0, 0.42, yaw=yaw)
    add_sign(ctx, mb, disp, tx, GROUND + 8.1, tz - 0.25, 2.2, facing="S", color=col, w=8.0, kicker="OPEN 24H", sub=None)
    # main canopy fascia sign facing the road
    fx, fz = W(cxl, czl + cd / 2 + 0.16)
    ww = min(cw * 0.86, 15.0)
    add_sign(ctx, mb, disp, fx, roof_y + 1.35, fz, ww / 4.0, facing=f, color=col, sub=dsub, w=ww, kicker=dkick)
    # a parked car at the pumps
    pcx, pcz = W(cxl, czl + cd * 0.28)
    add_car(mb, ctx, pcx, pcz, {"S": "E", "N": "W", "E": "N", "W": "S"}[f], "#e8eef5", y=GROUND + 0.14)
    # side community plaque
    if site["id"] == "ember-24":
        add_plaque(ctx, mb, "EMBER 24", ax, az + d / 2 + 6.0, 18.0, y=GROUND + 0.16, color=col, kicker="FUEL · CHARGE · 24H")


def build_liquor(ctx, mb, site):
    H = site["h"]
    building_shell(ctx, mb, site, ground_h=4.9, facade="shop", gear=True, accent_strips=False)
    W, yaw = _awning(ctx, mb, site, depth=2.8, height=4.35, width_frac=0.84, sign=True,
                     sign_sub=sign_meta(site)[1], sign_h=1.9)
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    acc = ctx.accent(site.get("color", "#ffb020"))
    # neon window frame on the façade
    for sx in (-1, 1):
        px, pz = W(sx * w * 0.44, d / 2 + 0.14)
        mb.box(acc, px, GROUND + 2.3, pz, 0.14, 3.8, 0.14, yaw=yaw)
    px, pz = W(0, d / 2 + 0.14)
    mb.box(acc, px, GROUND + 4.2, pz, w * 0.88, 0.14, 0.14, yaw=yaw)
    # sidewalk ice chests / crates on one side
    for i, lx in enumerate((w * 0.34, w * 0.42)):
        px, pz = W(lx, d / 2 + 2.2)
        mb.box(ctx.std["metal_light"] if i == 0 else ctx.car_color("#13e0ff"), px, GROUND + 0.55, pz, 0.9, 0.9, 0.7, yaw=yaw, top_mat=ctx.std["neon_white"])
    add_plaque(ctx, mb, "OPEN LATE", W(0, d / 2 + 4.2)[0], W(0, d / 2 + 4.2)[1], 12.0, y=GROUND + 0.17, color=site.get("color", "#ffb020"))


def build_dispensary(ctx, mb, site):
    H = site["h"]
    building_shell(ctx, mb, site, ground_h=4.9, facade="shop", gear=True, accent_strips=False)
    W, yaw = _awning(ctx, mb, site, depth=2.6, height=4.3, width_frac=0.82, sign=True,
                     sign_sub=sign_meta(site)[1], sign_h=1.85)
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    acc = ctx.accent("#9dff5a")
    # leaf mark: two crossed neon lozenges above the awning
    for ang in (-1, 1):
        px, pz = W(ang * w * 0.39, d / 2 + 0.18)
        mb.box(acc, px, GROUND + H - 0.55, pz, 0.16, 3.4, 0.16, yaw=yaw + ang * 0.45)
    # planter boxes
    for sx in (-0.3, 0.3):
        px, pz = W(sx * w, d / 2 + 2.2)
        mb.box(ctx.std["wood"], px, GROUND + 0.45, pz, 1.6, 0.65, 0.8, yaw=yaw, top_mat=ctx.std["tree"])


def build_club(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    f = site["facing"]
    yaw, W = local_frame(x, z, f)
    col = site.get("color", "#ff2e88")
    acc = ctx.accent(col)
    building_shell(ctx, mb, site, ground_h=6.2, facade=site.get("facade", "neon"), gear=True)
    mw = min(w * 0.68, 22.0)
    # entrance marquee
    px, pz = W(0, d / 2 + 1.9)
    mb.box(ctx.std["metal_dark"], px, GROUND + 5.0, pz, mw, 0.42, 3.8, yaw=yaw, top_mat=ctx.std["roof"])
    px, pz = W(0, d / 2 + 3.82)
    mb.box(acc, px, GROUND + 4.92, pz, mw * 0.96, 0.16, 0.18, yaw=yaw)
    px, pz = W(0, d / 2 + 1.85)
    mb.box(ctx.std["neon_white"], px, GROUND + 4.74, pz, mw * 0.66, 0.07, 0.22, yaw=yaw)
    for sx in (-1, 1):
        px, pz = W(sx * mw * 0.46, d / 2 + 3.6)
        mb.box(ctx.std["metal_dark"], px, GROUND + 2.45, pz, 0.3, 4.9, 0.3, yaw=yaw)
        mb.box(acc, px, GROUND + 2.6, pz - 0.0, 0.36, 4.0, 0.36, yaw=yaw)
    # floor-line neon bars
    for fy in (GROUND + 6.2, GROUND + H * 0.52):
        px, pz = W(0, d / 2 + 0.1)
        mb.box(acc, px, fy, pz, w * 0.9, 0.16, 0.16, yaw=yaw)
    # roof sign box
    px, pz = W(0, -d * 0.1)
    mb.box(ctx.std["metal_dark"], px, GROUND + H + 2.0, pz, w * 0.55, 3.4, 0.5, yaw=yaw)
    front_sign(ctx, mb, site, y=GROUND + H + 2.1, facing=f, max_w=w * 0.5)
    # primary sign above the marquee
    front_sign(ctx, mb, site, y=GROUND + H * 0.76, facing=f, max_w=min(w * 0.74, 22.0), dist_frac=0.76)
    # door lights and a bouncer post
    for sx in (-1, 1):
        px, pz = W(sx * 2.2, d / 2 + 0.3)
        mb.box(acc, px, GROUND + 2.0, pz, 0.16, 3.8, 0.16, yaw=yaw)
    px, pz = W(mw * 0.36, d / 2 + 4.3)
    mb.box(ctx.std["metal_dark"], px, GROUND + 0.55, pz, 0.8, 1.1, 0.8, yaw=yaw, top_mat=ctx.std["metal"])
    # queue posts with velvet rope glow
    for i, lx in enumerate((-6.0, -3.0, 3.0, 6.0)):
        px, pz = W(lx, d / 2 + 5.2)
        mb.box(ctx.std["metal_light"], px, GROUND + 0.45, pz, 0.14, 0.9, 0.14, yaw=yaw)
        mb.box(acc, px, GROUND + 0.92, pz, 0.2, 0.12, 0.2, yaw=yaw)


def build_arcade(ctx, mb, site):
    H = site["h"]
    building_shell(ctx, mb, site, ground_h=5.4, facade=site.get("facade", "neon"), gear=True)
    W, yaw = _awning(ctx, mb, site, depth=2.6, height=4.7, width_frac=0.82, sign=True, sign_sub=sign_meta(site)[1], sign_h=1.8)
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    acc = ctx.accent(site.get("color", "#7a5cff"))
    # vertical arcade light columns at the entrance
    for sx in (-1, 1):
        px, pz = W(sx * w * 0.25, d / 2 + 2.75)
        mb.box(acc, px, GROUND + 2.45, pz, 0.32, 4.9, 0.32, yaw=yaw)
    # rooftop cabinet sign
    front_sign(ctx, mb, site, y=GROUND + H + 2.2, max_w=w * 0.6, h=None)
    px, pz = W(0, -0.5)
    mb.box(acc, px, GROUND + H + 0.5, pz, w * 0.5, 0.14, 0.14, yaw=yaw)


def build_hotel(ctx, mb, site):
    H = site["h"]
    building_shell(ctx, mb, site, ground_h=6.2, facade=site.get("facade", "office"), gear=True, tile_w=17.0)
    col = site.get("color", "#ffb020")
    acc = ctx.accent(col)
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    top = GROUND + H
    # stepped crown
    mb.box(ctx.std["roof"], x, top + 2.4, z, w * 0.6, 4.4, d * 0.6, top_mat=ctx.std["roof"])
    mb.box(acc, x, top + 4.62, z, w * 0.62, 0.16, d * 0.62, top_mat=ctx.std["roof"])
    mb.box(ctx.std["metal_dark"], x, top + 5.6, z, w * 0.3, 2.0, d * 0.3, top_mat=ctx.std["roof"])
    front_sign(ctx, mb, site, y=GROUND + H * 0.8, max_w=min(w * 0.78, 24.0), dist_frac=0.8)
    # rooftop club / pool glow
    yaw, W = local_frame(x, z, site["facing"])
    px, pz = W(w * 0.32, d * 0.22)
    mb.box(ctx.car_color("#13e0ff"), px, top + 4.9, pz, w * 0.2, 0.12, d * 0.26, yaw=yaw, top_mat=ctx.std["neon_cyan"])
    for sx in (-1, 1):
        px, pz = W(sx * (w / 2 - 0.2), -d * 0.05)
        mb.box(acc, px, GROUND + H * 0.55, pz, 0.16, H * 0.6, 0.16, yaw=yaw)
    if site["id"] == "tideglass-hotel":
        cx, cz = W(0.0, d * 0.3 + 0.16)
        ww = min(w * 0.5, 16.0)
        add_sign(ctx, mb, "TIDEGLASS", cx, top + 2.5, cz, ww / 4.0, facing=site["facing"], color=col, sub="CASINO · HOTEL · ROOFTOP CLUB", w=ww, kicker="GLASSWATER")


def build_tower(ctx, mb, site, variant=0):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    col = site.get("color", "#13e0ff")
    acc = ctx.accent(col)
    building_shell(ctx, mb, site, ground_h=5.5, facade=site.get("facade", "office"), gear=False, tile_w=16.0)
    top = GROUND + H + 0.44
    sid = site["id"]
    # corner neon spines on the tall towers
    if H >= 55:
        for sgn in (-1, 1):
            mb.box(acc, x + sgn * (w / 2 - 0.22), GROUND + (H + 5.5) / 2, z + d / 2 + 0.06, 0.22, H - 6.0, 0.12)
            mb.box(acc, x + sgn * (w / 2 - 0.22), GROUND + (H + 5.5) / 2, z - d / 2 - 0.06, 0.22, H - 6.0, 0.12)
    if sid == "verticorp":
        # stepped crown, halo ring and long spire
        mb.box(ctx.std["roof"], x, top + 4.0, z, w * 0.64, 8.0, d * 0.64, top_mat=ctx.std["roof"])
        mb.box(acc, x, top + 8.08, z, w * 0.66, 0.2, d * 0.66)
        mb.box(ctx.std["glass"], x, top + 11.0, z, w * 0.36, 6.0, d * 0.36, top_mat=ctx.std["roof"])
        mb.box(acc, x, top + 14.08, z, w * 0.38, 0.2, d * 0.38)
        mb.cylinder(ctx.std["metal_light"], (x, top + 14.1, z), (x, top + 42.0, z), 1.2, 0.12, segments=8, caps=False)
        mb.sphere(ctx.std["neon_red"], (x, top + 42.3, z), (0.55, 0.55, 0.55), lat=5, lon=8)
        # neon halo ring around the crown
        ringp = [(x + math.cos(a) * w * 0.47, z + math.sin(a) * w * 0.47) for a in [2 * math.pi * i / 40 for i in range(40)]]
        mb.ribbon(acc, ringp, top + 8.5, 0.32, thickness=0.1, closed=True)
        # vertical light fins on all four faces
        for sgn in (-1, 1):
            for k in (-1, 1):
                mb.box(acc, x + k * w * 0.16, GROUND + H * 0.55, z + sgn * (d / 2 + 0.06), 0.3, H * 0.62, 0.12)
        front_sign(ctx, mb, site, y=GROUND + H * 0.86, max_w=28.0, h=7.0, dist_frac=0.86)
        yw, W = local_frame(x, z, site["facing"])
        tx, tz = W(0.0, d * 0.18 + 0.16)
        add_sign(ctx, mb, "VERTICORP", tx, top + 10.9, tz, 3.6, facing=site["facing"], color=col, sub="OWN THE TIDE", w=14.4, kicker="GLASSWATER · HQ")
    elif H >= 100:
        # The Monolith: stepped crown and antenna spire
        mb.box(ctx.std["roof"], x, top + 2.6, z, w * 0.7, 5.2, d * 0.7, top_mat=ctx.std["roof"])
        mb.box(acc, x, top + 5.22, z, w * 0.72, 0.18, d * 0.72)
        mb.box(ctx.std["roof"], x, top + 7.2, z, w * 0.42, 3.8, d * 0.42, top_mat=ctx.std["roof"])
        mb.box(acc, x, top + 9.12, z, w * 0.44, 0.16, d * 0.44)
        mb.cylinder(ctx.std["metal_light"], (x, top + 9.1, z), (x, top + 25.0, z), 0.85, 0.1, segments=8, caps=False)
        mb.sphere(ctx.std["neon_red"], (x, top + 25.3, z), (0.5, 0.5, 0.5), lat=5, lon=8)
        for fy in (0.42, 0.7, 0.9):
            for sgn in (-1, 1):
                mb.box(acc, x, GROUND + H * fy, z + sgn * (d / 2 + 0.06), w * 0.96, 0.16, 0.12)
                mb.box(acc, x + sgn * (w / 2 + 0.06), GROUND + H * fy, z, 0.12, 0.16, d * 0.96)
        front_sign(ctx, mb, site, y=GROUND + H * 0.86, max_w=24.0, h=6.0, dist_frac=0.86)
    else:
        # Stack One / Beacon Heights: crown block + beacon + light bands
        mb.box(ctx.std["roof"], x, top + 2.2, z, w * 0.68, 4.4, d * 0.68, top_mat=ctx.std["roof"])
        mb.box(acc, x, top + 4.42, z, w * 0.7, 0.18, d * 0.7)
        mb.box(ctx.std["metal_dark"], x, top + 6.0, z, w * 0.34, 3.0, d * 0.34, top_mat=ctx.std["roof"])
        hh = 9.0 if sid == "stack-one" else 13.0
        mb.cylinder(ctx.std["metal_light"], (x, top + 7.5, z), (x, top + 7.5 + hh, z), 0.3, 0.08, segments=6, caps=False)
        mb.sphere(ctx.std["neon_red"], (x, top + 7.8 + hh, z), (0.5, 0.5, 0.5), lat=5, lon=8)
        for fy in (0.52, 0.8):
            for sgn in (-1, 1):
                mb.box(acc, x, GROUND + H * fy, z + sgn * (d / 2 + 0.06), w * 0.94, 0.16, 0.12)
                mb.box(acc, x + sgn * (w / 2 + 0.06), GROUND + H * fy, z, 0.12, 0.16, d * 0.94)
        front_sign(ctx, mb, site, y=GROUND + H * 0.84, max_w=min(w * 0.88, 22.0), h=5.2, dist_frac=0.84)
    roof_gear(ctx, mb, dict(site, h=max(1, H - 0.5)), rng=random.Random(100 + sum(ord(c) for c in sid)))


def build_generic_office(ctx, mb, site):
    H = site["h"]
    building_shell(ctx, mb, site, ground_h=5.4, facade=site.get("facade", "office"), gear=True)
    front_sign(ctx, mb, site, y=GROUND + H * 0.8, max_w=min(site["w"] * 0.8, 18.0), dist_frac=0.8)
