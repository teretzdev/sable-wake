"""Civic and service site builders: square, hospital, police, fire, city hall, library, utilities."""
import math
import random

from glb_core import MeshBuilder, cross, sub, normalize
from city_context import GROUND, ROAD_Y, WALK_TOP
from build_env import add_sign, add_plaque, add_screen, add_car, add_tree, plane_mat, qrot_local
from sites_common import (building_shell, front_sign, front_edge, sign_meta, local_frame, disc, add_truck,
                          sign_meta, roof_gear)
from sites_retail import _awning


def add_van(ctx, mb, x, z, yaw, body="#e8eef5", stripe="#ff4d5a", y=GROUND + 0.14, lights=True):
    body_m = ctx.car_color(body)
    stripe_m = ctx.accent(stripe)
    dark = ctx.std["metal_dark"]
    glass = ctx.std["glass"]
    white = ctx.std["neon_white"]
    red = ctx.std["neon_red"]
    blue = ctx.std["neon_cyan"]

    def P(lx, lz):
        return qrot_local(x, z, lx, lz, yaw)

    def B(mat, lx, ly, lz, sx, sy, sz, top=None):
        wx, wz = P(lx, lz)
        mb.box(mat, wx, y + ly, wz, sx, sy, sz, yaw=yaw, top_mat=top)

    B(body_m, -0.4, 1.55, 0.0, 4.9, 2.15, 2.15, top=body_m)
    B(stripe_m, -0.4, 1.8, 0.0, 4.94, 0.28, 2.2)
    B(body_m, 2.05, 1.2, 0.0, 1.4, 1.45, 2.1)
    B(glass, 2.72, 1.62, 0.0, 0.12, 0.62, 1.9)
    B(glass, 1.8, 1.72, 1.08, 0.9, 0.55, 0.06)
    B(glass, 1.8, 1.72, -1.08, 0.9, 0.55, 0.06)
    B(stripe_m, 2.06, 1.95, 0.0, 1.3, 0.14, 2.16)
    for lx in (-1.8, 1.6):
        for lz in (-1.02, 1.02):
            B(dark, lx, 0.42, lz, 0.95, 0.8, 0.32)
    for lz in (-0.68, 0.68):
        B(white, 2.76, 0.95, lz, 0.08, 0.22, 0.32)
        B(red, -2.86, 0.95, lz, 0.08, 0.22, 0.32)
    if lights:
        B(blue, 0.5, 2.74, -0.42, 0.5, 0.16, 0.36)
        B(red, 0.5, 2.74, 0.42, 0.5, 0.16, 0.36)


def _pad_top(ctx, mb, mat, x, z, w, d, y, uv_scale=16.0, thick=0.16):
    """Textured flat pad top (for plaza, forecourt)."""
    mb.box(ctx.std["concrete"], x, y - thick / 2, z, w, thick, d)
    mb.quad(mat, (x - w / 2, y + 0.012, z + d / 2), (x + w / 2, y + 0.012, z + d / 2), (x + w / 2, y + 0.012, z - d / 2), (x - w / 2, y + 0.012, z - d / 2),
            normal=(0, 1, 0), uvs=[(0, d / uv_scale), (w / uv_scale, d / uv_scale), (w / uv_scale, 0), (0, 0)])


def _stall(ctx, mb, x, z, color, y=GROUND + 0.2, yaw=0.0):
    acc = ctx.accent(color)
    dark = ctx.std["metal_dark"]
    wood = ctx.std["wood"]

    def B(mat, lx, ly, lz, sx, sy, sz, top=None):
        wx, wz = qrot_local(x, z, lx, lz, yaw)
        mb.box(mat, wx, y + ly, wz, sx, sy, sz, yaw=yaw, top_mat=top)

    B(wood, 0, 0.62, 0.7, 3.6, 0.9, 1.0, top=wood)
    B(acc, 0, 1.1, 0.7, 3.7, 0.1, 1.06)
    for lx in (-1.6, 1.6):
        for lz in (-1.1, 1.0):
            B(dark, lx, 1.45, lz, 0.12, 2.9, 0.12)
    B(acc, 0, 2.95, 0.0, 4.0, 0.16, 2.8, top=ctx.std["roof"])
    B(ctx.std["neon_white"], 0, 2.83, 0.0, 3.0, 0.06, 0.16)
    # produce / crates
    for i, c in enumerate(("#ffb020", "#9dff5a", "#ff2e88")):
        B(ctx.car_color(c), -1.0 + i * 1.0, 1.17, 0.72, 0.55, 0.24, 0.5)


def build_square(ctx, mb, site):
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    top_y = GROUND + 0.16
    _pad_top(ctx, mb, ctx.std["plaza"], x, z, w + 4, d + 4, top_y, uv_scale=16.0, thick=0.2)
    acc = ctx.accent("#13e0ff")
    pink = ctx.accent("#ff2e88")
    amber = ctx.accent("#ffb020")
    dark = ctx.std["metal_dark"]
    metal = ctx.std["metal_light"]

    # perimeter inlay strips
    for zz in (z - d / 2 + 3, z + d / 2 - 3):
        mb.box(acc, x, top_y + 0.025, zz, w - 6, 0.05, 0.22)
    for xx in (x - w / 2 + 3, x + w / 2 - 3):
        mb.box(acc, xx, top_y + 0.025, z, 0.22, 0.05, d - 6)

    # --- The Wake holo-spire (west side of the square)
    wx, wz = -96.0, 66.0
    mb.cylinder(dark, (wx, top_y, wz), (wx, top_y + 0.8, wz), 4.6, 4.2, segments=16, caps=True)
    mb.cylinder(metal, (wx, top_y + 0.8, wz), (wx, top_y + 2.0, wz), 3.2, 2.6, segments=16, caps=True)
    mb.cylinder(acc, (wx, top_y + 2.0, wz), (wx, top_y + 9.0, wz), 1.2, 0.8, segments=8, caps=False)
    mb.cylinder(acc, (wx, top_y + 9.0, wz), (wx, top_y + 25.0, wz), 0.8, 0.12, segments=8, caps=False)
    mb.sphere(pink, (wx, top_y + 25.6, wz), (0.9, 0.9, 0.9), lat=6, lon=10)
    for yy, rr, m in ((top_y + 13.0, 6.2, pink), (top_y + 18.5, 4.4, acc), (top_y + 22.5, 2.8, amber)):
        pts = [(wx + rr * math.cos(a), wz + rr * math.sin(a)) for a in [2 * math.pi * i / 28 for i in range(28)]]
        mb.ribbon(m, pts, yy, 0.22, thickness=0.1, closed=True)
    for i in range(4):
        a = i * math.pi / 2 + 0.4
        mb.cylinder(metal, (wx + 5.2 * math.cos(a), top_y, wz + 5.2 * math.sin(a)), (wx + 5.2 * math.cos(a), top_y + 1.6, wz + 5.2 * math.sin(a)), 0.12, 0.12, segments=5)
    add_plaque(ctx, mb, "THE WAKE", wx, wz + 9.5, 15.0, y=top_y + 0.05, color="#13e0ff", kicker="MERIDIAN SQUARE")

    # --- fountain ring (east side)
    fx, fz = -40.0, 63.0
    mb.cylinder(ctx.std["concrete_light"], (fx, top_y, fz), (fx, top_y + 0.65, fz), 7.4, 7.4, segments=24, caps=True)
    mb.cylinder(ctx.std["water_flat"], (fx, top_y + 0.66, fz), (fx, top_y + 0.7, fz), 6.4, 6.4, segments=24, caps=True)
    mb.cylinder(metal, (fx, top_y + 0.66, fz), (fx, top_y + 2.2, fz), 0.85, 0.55, segments=10, caps=True)
    for i in range(6):
        a = i * math.pi / 3
        mb.cylinder(ctx.std["neon_cyan"], (fx + 0.5 * math.cos(a), top_y + 2.2, fz + 0.5 * math.sin(a)),
                    (fx + 2.0 * math.cos(a), top_y + 3.4, fz + 2.0 * math.sin(a)), 0.09, 0.05, segments=5, caps=False)
        mb.cylinder(ctx.std["neon_cyan"], (fx + 2.0 * math.cos(a), top_y + 3.4, fz + 2.0 * math.sin(a)),
                    (fx + 3.3 * math.cos(a), top_y + 1.0, fz + 3.3 * math.sin(a)), 0.05, 0.03, segments=5, caps=False)
    mb.sphere(acc, (fx, top_y + 2.9, fz), (0.5, 0.7, 0.5), lat=5, lon=8)

    # --- event screen and amphitheater steps on the south side
    sz = 122.0
    for i, (zz, yy) in enumerate(((105.0, 0.3), (112.0, 0.65), (118.5, 1.0))):
        mb.box(ctx.std["concrete_light"], -70.0, top_y + yy / 2, zz, 46.0, yy + 0.08, 6.6, top_mat=ctx.std["concrete_light"])
        mb.box(acc if i == 2 else pink, -70.0, top_y + yy + 0.045, zz - 3.1, 44.0, 0.05, 0.16)
    mb.box(dark, -70.0, top_y + 7.4, sz + 1.2, 28.8, 15.4, 0.9, top_mat=dark)
    for sx in (-12.2, 12.2):
        mb.box(metal, -70.0 + sx, top_y + 7.4, sz + 2.0, 0.55, 15.8, 0.6)
    add_screen(ctx, mb, "TIDEFALL FESTIVAL", ["MERIDIAN SQUARE  ·  30 SEPTEMBER 2089", "GATES 18:00  ·  FIREWORKS 23:30  ·  LIVE ON THE BIG SCREEN", "SPONSORED BY VERTICORP  ·  KEEP THE TIDE HIGH"],
               -70.0, top_y + 7.6, sz + 0.72, 26.0, facing="N", color="#ffb020", kicker="SABLEWAKE EVENTS")
    for sx in (-28.0, 28.0):
        for zz in (96.0, 104.0, 114.0, 124.0):
            mb.cylinder(dark, (-70.0 + sx, top_y, zz), (-70.0 + sx, top_y + 4.2, zz), 0.12, 0.08, segments=5, caps=False)
            mb.box(amber, -70.0 + sx, top_y + 4.25, zz, 0.5, 0.16, 0.5)

    # --- market stalls around the edges
    for i, (sx, sz2, col) in enumerate(((-118, 46, "#ffb020"), (-118, 100, "#ff2e88"), (-20, 44, "#9dff5a"),
                                        (-20, 96, "#13e0ff"), (-114, 74, "#7a5cff"), (-26, 118, "#ffb020"))):
        _stall(ctx, mb, sx, sz2, col, y=top_y + 0.02, yaw=0.0 if i % 2 == 0 else math.pi)

    # --- trees, planters and benches
    for tx in (-124, -106, -32, -16):
        for tz in (39, 124.5):
            add_tree(mb, ctx, tx, tz, scale=0.7, y=top_y + 0.02)
    for tz in (56, 88, 106):
        add_tree(mb, ctx, -126, tz, scale=0.65, y=top_y + 0.02)
        add_tree(mb, ctx, -14, tz, scale=0.65, y=top_y + 0.02)
    for (bx, bz, byaw) in ((-70, 48, 0.0), (-70, 70, 0.0), (-52, 84, 0.0), (-88, 96, 0.0), (-22, 80, 0.0)):
        mb.box(ctx.std["wood"], bx, top_y + 0.45, bz, 3.0, 0.16, 0.7, yaw=byaw, top_mat=ctx.std["wood"])
        for lx in (-1.1, 1.1):
            px, pz = qrot_local(bx, bz, lx, 0, byaw)
            mb.box(dark, px, top_y + 0.22, pz, 0.18, 0.44, 0.6, yaw=byaw)

    # --- entrance plaques
    add_plaque(ctx, mb, "MERIDIAN SQUARE", -70.0, 28.5, 34.0, y=top_y + 0.05, color="#13e0ff", kicker="CITY SQUARE OF SABLEWAKE", sub="SUNDAY MARKET  ·  TIDEFALL FESTIVAL  ·  ALL ARE WELCOME")
    add_plaque(ctx, mb, "SUNDAY MARKET", -70.0, 134.0, 22.0, y=GROUND + 0.2, color="#ffb020", kicker="EVERY SUNDAY 09:00-16:00")


def build_hospital(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    building_shell(ctx, mb, site, ground_h=6.5, facade="medical", tile_w=18.0, gear=False)
    red = ctx.std["neon_red"]
    acc = ctx.accent("#ff4d5a")
    # forecourt apron
    px, pz = W(0, 3.0)
    mb.box(ctx.std["parking"], px, GROUND + 0.07, pz, w + 8, 0.14, d + 12, yaw=yaw, top_mat=ctx.std["parking"])
    # red cross on the facade
    px, pz = W(0.0, d / 2 + 0.2)
    mb.box(red, px, GROUND + H * 0.48, pz, 0.34, 9.0, 3.0, yaw=yaw)
    mb.box(red, px, GROUND + H * 0.48, pz, 0.34, 3.0, 9.0, yaw=yaw)
    front_sign(ctx, mb, site, y=GROUND + H * 0.82, facing=site["facing"], max_w=25.0, h=6.2, dist_frac=0.82)
    # emergency canopy and ambulance
    cx_l, cz_l = 14.0, d / 2 + 3.4
    px, pz = W(cx_l, cz_l)
    mb.box(ctx.std["metal_dark"], px, GROUND + 5.35, pz, 17.0, 0.3, 6.4, yaw=yaw, top_mat=ctx.std["roof"])
    px, pz = W(cx_l, cz_l + 3.2)
    mb.box(acc, px, GROUND + 5.25, pz, 17.0, 0.18, 0.18, yaw=yaw)
    for lx in (cx_l - 7.5, cx_l + 7.5):
        px, pz = W(lx, cz_l + 2.8)
        mb.box(ctx.std["concrete_light"], px, GROUND + 2.7, pz, 0.45, 5.4, 0.45, yaw=yaw)
    px, pz = W(cx_l, cz_l + 0.4)
    add_van(ctx, mb, px, pz, yaw, body="#e8eef5", stripe="#ff4d5a", y=GROUND + 0.16)
    # helipad on the roof
    top = GROUND + H + 0.46
    hx, hz = W(-8.0, -2.0)
    mb.cylinder(ctx.std["metal_dark"], (hx, top, hz), (hx, top + 0.22, hz), 9.2, 9.2, segments=28, caps=True)
    disc(mb, ctx.std["helipad"], hx, top + 0.24, hz, 8.6, segments=28)
    for i in range(8):
        a = math.pi * 2 * i / 8
        mb.sphere(ctx.std["neon_green"], (hx + 9.0 * math.cos(a), top + 0.35, hz + 9.0 * math.sin(a)), (0.25, 0.25, 0.25), lat=4, lon=6)
    # rooftop gear at the back
    for (lx, lz, sx, sz, sy) in ((14, -20, 7.0, 5.0, 2.6), (16, -8, 4.2, 4.2, 2.2), (-18, -22, 5.0, 4.2, 2.4)):
        px, pz = W(lx, lz)
        mb.box(ctx.std["metal_dark"], px, top + sy / 2, pz, sx, sy, sz, yaw=yaw, top_mat=ctx.std["metal"])
    # antenna with red cross beacon
    px, pz = W(20.0, -24.0)
    mb.cylinder(ctx.std["metal_light"], (px, top, pz), (px, top + 13.0, pz), 0.2, 0.06, segments=6, caps=False)
    mb.sphere(red, (px, top + 13.3, pz), (0.42, 0.42, 0.42), lat=5, lon=8)
    # street-level signage near the entrance
    ex, ez = W(-22.0, d / 2 + 6.0)
    add_sign(ctx, mb, "EMERGENCY", ex, GROUND + 3.8, ez, 2.4, facing=site["facing"], color="#ff4d5a", w=9.6, kicker="24H", sub=None)


def build_police(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    building_shell(ctx, mb, site, ground_h=5.8, facade="police", tile_w=16.0, gear=False)
    blue = ctx.accent("#2b8cff")
    red = ctx.std["neon_red"]
    cyan = ctx.std["neon_cyan"]
    # forecourt
    px, pz = W(0, 4.5)
    mb.box(ctx.std["parking"], px, GROUND + 0.07, pz, w + 8, 0.14, d + 15, yaw=yaw, top_mat=ctx.std["parking"])
    # blue band + pinstripes
    for fy in (GROUND + H * 0.42, GROUND + H * 0.42 + 0.55):
        px, pz = W(0, d / 2 + 0.08)
        mb.box(blue, px, fy, pz, w * 0.94, 0.34 if fy < GROUND + H * 0.42 + 0.1 else 0.12, 0.14, yaw=yaw)
    front_sign(ctx, mb, site, y=GROUND + H * 0.8, facing=site["facing"], max_w=25.0, h=6.1, dist_frac=0.8)
    # entrance canopy
    px, pz = W(0, d / 2 + 2.2)
    mb.box(ctx.std["metal_dark"], px, GROUND + 4.45, pz, 16.0, 0.28, 4.2, yaw=yaw, top_mat=ctx.std["roof"])
    px, pz = W(0, d / 2 + 4.32)
    mb.box(blue, px, GROUND + 4.38, pz, 16.0, 0.16, 0.16, yaw=yaw)
    for lx in (-7.3, 7.3):
        px, pz = W(lx, d / 2 + 3.9)
        mb.box(ctx.std["concrete_light"], px, GROUND + 2.2, pz, 0.4, 4.4, 0.4, yaw=yaw)
    # patrol cars in the forecourt
    for lx, col, hd in ((-13.0, "#263c6b", "E"), (11.5, "#dbe6f0", "W")):
        px, pz = W(lx, d / 2 + 7.0)
        add_car(mb, ctx, px, pz, hd, col, y=GROUND + 0.16)
    # rooftop drone pad and mast
    top = GROUND + H + 0.46
    px, pz = W(-10.0, -4.0)
    mb.box(ctx.std["metal_dark"], px, top + 0.12, pz, 13.0, 0.24, 13.0, yaw=yaw, top_mat=ctx.std["roof"])
    for i in range(4):
        a = i * math.pi / 2
        qx, qz = px + 5.2 * math.cos(a), pz + 5.2 * math.sin(a)
        mb.box(blue, qx, top + 0.28, qz, 2.6 if i % 2 == 0 else 0.24, 0.12, 0.24 if i % 2 == 0 else 2.6, yaw=yaw)
    # parked drone
    qx, qz = W(-10.0, -4.0)
    mb.box(ctx.car_color("#2a3446"), qx, top + 0.72, qz, 1.2, 0.4, 1.2, yaw=yaw, top_mat=ctx.std["metal"])
    for dx, dz in ((-1.0, -1.0), (1.0, -1.0), (-1.0, 1.0), (1.0, 1.0)):
        wx, wz = qrot_local(qx, qz, dx * 1.1, dz * 1.1, yaw)
        mb.cylinder(ctx.std["metal_dark"], (wx, top + 0.95, wz), (wx, top + 1.15, wz), 0.46, 0.46, segments=10)
    # comms mast
    px, pz = W(15.0, -14.0)
    mb.cylinder(ctx.std["metal_light"], (px, top, pz), (px, top + 17.5, pz), 0.35, 0.1, segments=6, caps=False)
    mb.box(blue, px, top + 12.0, pz, 3.2, 0.18, 0.18, yaw=yaw)
    mb.box(blue, px, top + 14.2, pz, 2.2, 0.16, 0.16, yaw=yaw)
    mb.sphere(red, (px, top + 17.8, pz), (0.36, 0.36, 0.36), lat=5, lon=8)
    mb.sphere(cyan, (px, top + 16.2, pz), (0.3, 0.3, 0.3), lat=5, lon=8)
    # roof gear at the back
    px, pz = W(8.0, 12.0)
    mb.box(ctx.std["metal_dark"], px, top + 1.0, pz, 6.5, 2.0, 5.0, yaw=yaw, top_mat=ctx.std["metal"])


def build_fire(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    building_shell(ctx, mb, site, ground_h=6.2, facade="industrial", gear=False)
    red = ctx.accent("#ff3b30")
    garage = ctx.std["garage"]
    # forecourt
    px, pz = W(0, 3.2)
    mb.box(ctx.std["parking"], px, GROUND + 0.07, pz, w + 8, 0.14, d + 11, yaw=yaw, top_mat=ctx.std["parking"])
    # garage doors and red frames
    for lx in (-8.8, 0.0, 8.8):
        px, pz = W(lx, d / 2 + 0.14)
        mb.box(garage, px, GROUND + 2.5, pz, 7.2, 4.7, 0.22, yaw=yaw, top_mat=garage)
        for k in range(5):
            mb.box(ctx.std["metal_light"], px, GROUND + 0.7 + k * 0.95, pz, 6.9, 0.06, 0.26, yaw=yaw)
        px, pz = W(lx, d / 2 + 0.22)
        mb.box(red, px, GROUND + 4.95, pz, 7.8, 0.28, 0.3, yaw=yaw)
        for sx in (-3.85, 3.85):
            qx, qz = W(lx + sx, d / 2 + 0.22)
            mb.box(red, qx, GROUND + 2.5, qz, 0.28, 5.0, 0.3, yaw=yaw)
    front_sign(ctx, mb, site, y=GROUND + H * 0.78, facing=site["facing"], max_w=21.0, h=5.0, dist_frac=0.78)
    # roof trim and hose tower
    px, pz = W(0, d / 2 + 0.08)
    mb.box(red, px, GROUND + H + 0.12, pz, w * 0.94, 0.18, 0.16, yaw=yaw)
    top = GROUND + H + 0.46
    px, pz = W(10.8, -d / 2 + 3.2)
    mb.box(ctx.std["metal_dark"], px, top + 4.0, pz, 3.6, 8.0, 3.6, yaw=yaw, top_mat=ctx.std["roof"])
    mb.box(red, px, top + 7.8, pz, 3.9, 0.3, 3.9, yaw=yaw)
    mb.sphere(ctx.std["neon_red"], (px, top + 8.4, pz), (0.32, 0.32, 0.32), lat=5, lon=8)
    # engine on the apron
    px, pz = W(-2.0, d / 2 + 4.7)
    add_truck(ctx, mb, px, pz, yaw=math.pi, color="#ff3b30", y=GROUND + 0.16, trailer=False)


def build_cityhall(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    building_shell(ctx, mb, site, ground_h=6.0, facade="civic", tile_w=18.0, gear=True)
    acc = ctx.accent(site.get("color", "#13e0ff"))
    stone = ctx.std["concrete_light"]
    # colonnade and entablature on the front (west, toward the square)
    for lx in (-18.0, -6.0, 6.0, 18.0):
        px, pz = W(lx, d / 2 + 2.5)
        mb.cylinder(stone, (px, GROUND, pz), (px, GROUND + 13.2, pz), 0.85, 0.75, segments=10, caps=True)
        mb.box(stone, px, GROUND + 0.3, pz, 2.2, 0.6, 2.2, yaw=yaw)
        mb.box(stone, px, GROUND + 13.0, pz, 2.3, 0.5, 2.3, yaw=yaw)
    px, pz = W(0, d / 2 + 2.5)
    mb.box(stone, px, GROUND + 14.0, pz, 46.0, 1.6, 6.0, yaw=yaw, top_mat=ctx.std["roof"])
    mb.box(acc, px, GROUND + 14.86, pz, 45.0, 0.18, 4.6, yaw=yaw)
    # broad steps
    for zz, yy, ww in ((5.6, 0.25, 52.0), (4.6, 0.55, 48.0), (3.6, 0.85, 44.0)):
        px, pz = W(0, d / 2 + zz)
        mb.box(stone, px, GROUND + yy / 2, pz, ww, yy, 1.0, yaw=yaw, top_mat=stone)
        px, pz = W(0, d / 2 + zz + 0.42)
        mb.box(acc, px, GROUND + yy + 0.04, pz, ww - 3.0, 0.05, 0.14, yaw=yaw)
    front_sign(ctx, mb, site, y=GROUND + H * 0.76, facing=site["facing"], max_w=25.0, h=6.0, dist_frac=0.76)
    # dome and beacon
    top = GROUND + H + 0.46
    px, pz = W(0, -2.0)
    mb.cylinder(stone, (px, top, pz), (px, top + 3.6, pz), 8.5, 8.0, segments=20, caps=True)
    mb.cylinder(acc, (px, top + 3.62, pz), (px, top + 3.8, pz), 8.6, 8.6, segments=20, caps=True)
    mb.sphere(ctx.std["glass_cyan"], (px, top + 3.8, pz), (7.6, 4.2, 7.6), lat=7, lon=16, y_min=0.02, y_max=1.0)
    mb.cylinder(ctx.std["metal_light"], (px, top + 7.8, pz), (px, top + 14.0, pz), 0.22, 0.06, segments=6, caps=False)
    mb.sphere(ctx.std["neon_cyan"], (px, top + 14.3, pz), (0.5, 0.5, 0.5), lat=5, lon=8)
    add_plaque(ctx, mb, "CITY HALL", W(0, d / 2 + 6.0)[0], W(0, d / 2 + 6.0)[1], 24.0, y=GROUND + 0.19, color="#13e0ff", kicker="COUNCIL · PERMITS · LICENSES")


def build_library(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    building_shell(ctx, mb, site, ground_h=5.3, facade="civic", tile_w=16.0, gear=False)
    acc = ctx.accent(site.get("color", "#ffb020"))
    stone = ctx.std["concrete_light"]
    # reading-room fins
    for lx in (-16.0, -8.0, 0.0, 8.0, 16.0):
        px, pz = W(lx, d / 2 + 0.6)
        mb.box(stone, px, GROUND + 8.0, pz, 1.0, 14.5, 1.1, yaw=yaw)
        mb.box(acc, px, GROUND + 12.4, pz + 0.0, 0.22, 9.0, 0.2, yaw=yaw) if False else None
        qx, qz = W(lx, d / 2 + 1.16)
        mb.box(acc, qx, GROUND + 8.0, qz, 0.18, 11.0, 0.12, yaw=yaw)
    front_sign(ctx, mb, site, y=GROUND + H * 0.76, facing=site["facing"], max_w=22.0, h=5.2, dist_frac=0.76)
    top = GROUND + H + 0.46
    # skylight and rooftop reading garden
    px, pz = W(0, 0)
    mb.box(ctx.std["glass_cyan"], px, top + 0.65, pz, w * 0.46, 1.2, d * 0.34, yaw=yaw, top_mat=ctx.std["glass"])
    for lx, lz, sc in ((-16.0, -8.0, 0.42), (-9.0, 8.0, 0.38), (15.0, -6.0, 0.44), (13.0, 9.0, 0.36)):
        qx, qz = W(lx, lz)
        add_tree(mb, ctx, qx, qz, scale=sc, y=top + 0.04)
    for lx in (-8.0, 0.0, 8.0):
        qx, qz = W(lx, d / 2 - 2.2)
        mb.box(acc, qx, top + 0.16, qz, 5.6, 0.2, 1.8, yaw=yaw, top_mat=ctx.std["glass_cyan"])


def build_waterworks(ctx, mb, site):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    yaw, W = local_frame(x, z, site["facing"])
    building_shell(ctx, mb, site, ground_h=5.5, facade="industrial", gear=False)
    col = site.get("color", "#13e0ff")
    acc = ctx.accent(col)
    metal = ctx.std["metal_light"]
    front_sign(ctx, mb, site, y=GROUND + H * 0.78, facing=site["facing"], max_w=24.0, h=6.0, dist_frac=0.78)
    top = GROUND + H + 0.46
    # four filter tanks on the roof
    for lx in (-18.5, -6.2, 6.2, 18.5):
        px, pz = W(lx, -1.0)
        mb.cylinder(ctx.std["concrete_light"], (px, top, pz), (px, top + 7.0, pz), 3.4, 3.4, segments=18, caps=True)
        mb.cylinder(acc, (px, top + 6.1, pz), (px, top + 6.55, pz), 3.52, 3.52, segments=18, caps=False)
        mb.cylinder(metal, (px, top + 7.0, pz), (px, top + 7.35, pz), 2.2, 1.0, segments=12, caps=True)
    # connecting pipe gallery
    px, pz = W(0, -1.0)
    mb.cylinder(metal, (W(-18.5, -1.0)[0], top + 5.0, W(-18.5, -1.0)[1]), (W(18.5, -1.0)[0], top + 5.0, W(18.5, -1.0)[1]), 0.36, 0.36, segments=8, caps=True)
    # control penthouse
    px, pz = W(0, -d / 2 + 4.0)
    mb.box(ctx.std["metal_dark"], px, top + 1.8, pz, 10.0, 3.6, 5.0, yaw=yaw, top_mat=ctx.std["roof"])
    mb.box(ctx.std["glass_cyan"], px, top + 2.3, pz + 0.0, 9.2, 1.0, 5.06, yaw=yaw)
    # warning beacon
    qx, qz = W(0, -d / 2 + 4.0)
    mb.sphere(ctx.std["neon_red"], (qx, top + 4.0, qz), (0.34, 0.34, 0.34), lat=5, lon=8)


def build_substation(ctx, mb, site):
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    yaw, W = local_frame(x, z, site["facing"])
    acc = ctx.accent(site.get("color", "#ffb020"))
    dark = ctx.std["metal_dark"]
    metal = ctx.std["metal_light"]
    # slab and hazard inlays
    px, pz = W(0, 0)
    mb.box(ctx.std["parking"], px, GROUND + 0.06, pz, w + 4, 0.14, d + 4, yaw=yaw, top_mat=ctx.std["parking"])
    for lx in (-(w / 2 - 1.0), w / 2 - 1.0):
        qx, qz = W(lx, 0)
        mb.box(acc, qx, GROUND + 0.15, qz, 0.3, 0.045, d - 2.0, yaw=yaw)
    for lz in (-(d / 2 - 1.0), d / 2 - 1.0):
        qx, qz = W(0, lz)
        mb.box(acc, qx, GROUND + 0.15, qz, w - 2.0, 0.045, 0.3, yaw=yaw)
    # control shed at the back (local -Z)
    sx, sz = W(0, -d / 2 + 5.5)
    mb.facade_box(ctx.fmat("industrial"), sx, GROUND + 0.13, sz, 10.0, 4.8, 6.0, yaw=yaw, tile_w=8.0, tile_h=5.0, roof_mat=ctx.std["roof"])
    mb.box(ctx.std["roof"], sx, GROUND + 5.1, sz, 9.7, 0.36, 5.7, yaw=yaw, top_mat=ctx.std["roof"])
    qx, qz = W(0, -d / 2 + 5.5 + 3.08)
    add_sign(ctx, mb, "VOLT YARD", qx, GROUND + 4.0, qz, 1.2, facing=site["facing"], color=site.get("color", "#ffb020"), w=5.2, kicker="DANGER · HIGH VOLTAGE", sub=None)
    # transformers
    for lx in (-6.0, 6.0):
        for lz in (-7.5, 6.5):
            qx, qz = W(lx, lz)
            mb.box(ctx.std["concrete_light"], qx, GROUND + 0.35, qz, 5.0, 0.5, 4.0, yaw=yaw)
            mb.box(dark, qx, GROUND + 2.15, qz, 3.5, 3.1, 2.7, yaw=yaw, top_mat=ctx.std["metal"])
            for k in range(4):
                fx, fz = W(lx, lz - 1.65 + k * 1.1)
                mb.box(ctx.std["metal"], fx, GROUND + 2.15, fz, 3.1, 2.3, 0.14, yaw=yaw)
            for k in (-1.0, 0.0, 1.0):
                ix, iz = W(lx + k * 0.9, lz)
                mb.cylinder(metal, (ix, GROUND + 3.7, iz), (ix, GROUND + 5.4, iz), 0.17, 0.12, segments=6, caps=True)
                mb.sphere(ctx.std["neon_red"], (ix, GROUND + 5.5, iz), (0.15, 0.15, 0.15), lat=4, lon=6)
    # overhead bus bars
    for lz, m in ((-9.0, acc), (0.0, metal), (9.0, acc)):
        qx, qz = W(0, lz)
        mb.box(m, qx, GROUND + 7.4, qz, 18.0, 0.14, 0.14, yaw=yaw)
    for lx in (-9.0, 9.0):
        qx, qz = W(lx, 0)
        mb.box(metal, qx, GROUND + 3.8, qz, 0.28, 7.2, 0.28, yaw=yaw)
    # perimeter fence
    pts = [W(-w / 2 - 1.2, -d / 2 - 1.2), W(w / 2 + 1.2, -d / 2 - 1.2), W(w / 2 + 1.2, d / 2 + 1.2 - 6.0),
           W(w / 2 - 4.0, d / 2 + 1.2), W(-4.0, d / 2 + 1.2), W(-w / 2 - 1.2, d / 2 + 1.2), W(-w / 2 - 1.2, -d / 2 - 1.2)]
    from sites_common import add_fence
    add_fence(mb, ctx, pts, y=GROUND + 0.13, height=1.7, accent=acc, post_every=7.0)
    # entrance sign gantry
    for lx in (-6.5, 6.5):
        qx, qz = W(lx, d / 2 + 2.2)
        mb.box(dark, qx, GROUND + 3.4, qz, 0.34, 6.8, 0.34, yaw=yaw)
    gx, gz = W(0, d / 2 + 2.2)
    mb.box(dark, gx, GROUND + 6.7, gz, 14.0, 0.3, 0.34, yaw=yaw)
    add_sign(ctx, mb, "VOLT YARD", gx, GROUND + 6.7, gz, 2.5, facing=site["facing"], color=site.get("color", "#ffb020"), w=10.0, kicker="KEEP OUT · HIGH VOLTAGE", sub=None)
