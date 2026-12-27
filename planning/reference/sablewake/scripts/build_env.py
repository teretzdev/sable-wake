"""Environment builder: island, water, mainland, roads, bridges, Metrolink, street furniture."""
import math
import random

from glb_core import MeshBuilder, normalize, cross, sub, rot_y, yaw_quat
from city_context import (ISLAND_TOP, ROAD_Y, WALK_TOP, GROUND, SEA_Y,
                          TRACK_DECK_Y, TRACK_TOP_Y, LOOP_X0, LOOP_X1, LOOP_Z0, LOOP_Z1, LOOP_R, SPUR_X1,
                          ISLAND_RX, ISLAND_RZ, ISLAND_EXP, RING_RX, RING_RZ)

NS_ROADS = [(-320, -246, 262, 14), (-140, -244, 262, 14), (0, -246, 268, 18), (160, -246, 268, 14), (320, -246, 260, 14)]
EW_ROADS = [(-230, -338, 338, 14), (-110, -342, 448, 14), (20, -346, 346, 18), (140, -438, 340, 14)]
CROSS_Z = [-230, -110, 20, 140]
CROSS_X = [-320, -140, 0, 160, 320]


def qrot_local(cx, cz, lx, lz, yaw):
    c, s = math.cos(yaw), math.sin(yaw)
    return cx + lx * c + lz * s, cz - lx * s + lz * c


# ---------------------------------------------------------------- labels
def plane_mat(mb, mat, x, y, z, w, h, facing="S"):
    if facing == "S":
        pts = [(x - w / 2, y - h / 2, z), (x + w / 2, y - h / 2, z), (x + w / 2, y + h / 2, z), (x - w / 2, y + h / 2, z)]
        n = (0, 0, 1)
    elif facing == "N":
        pts = [(x + w / 2, y - h / 2, z), (x - w / 2, y - h / 2, z), (x - w / 2, y + h / 2, z), (x + w / 2, y + h / 2, z)]
        n = (0, 0, -1)
    elif facing == "E":
        pts = [(x, y - h / 2, z + w / 2), (x, y - h / 2, z - w / 2), (x, y + h / 2, z - w / 2), (x, y + h / 2, z + w / 2)]
        n = (1, 0, 0)
    elif facing == "W":
        pts = [(x, y - h / 2, z - w / 2), (x, y - h / 2, z + w / 2), (x, y + h / 2, z + w / 2), (x, y + h / 2, z - w / 2)]
        n = (-1, 0, 0)
    elif facing == "U":
        pts = [(x - w / 2, y, z + h / 2), (x + w / 2, y, z + h / 2), (x + w / 2, y, z - h / 2), (x - w / 2, y, z - h / 2)]
        n = (0, 1, 0)
    elif facing == "D":
        pts = [(x - w / 2, y, z - h / 2), (x + w / 2, y, z - h / 2), (x + w / 2, y, z + h / 2), (x - w / 2, y, z + h / 2)]
        n = (0, -1, 0)
    else:
        raise ValueError(facing)
    mb.quad(mat, pts[0], pts[1], pts[2], pts[3], normal=n, uvs=[(0, 1), (1, 1), (1, 0), (0, 0)])


def add_sign(ctx, mb, text, x, y, z, h, facing="S", color="#13e0ff", sub=None, w=None, style="sign", kicker=None):
    mat = ctx.tex.label(text, color=color, sub=sub, style=style, kicker=kicker)
    if w is None:
        w = h * 4.0
    plane_mat(mb, mat, x, y, z, w, h, facing)
    return w


def add_plaque(ctx, mb, text, x, z, width, y=WALK_TOP + 0.035, color="#13e0ff", sub=None, kicker=None):
    mat = ctx.tex.label(text, color=color, sub=sub, style="plaque", kicker=kicker)
    plane_mat(mb, mat, x, y, z, width, width / 4.0, "U")


def add_screen(ctx, mb, title, lines, x, y, z, w, facing="N", color="#13e0ff", kicker="SABLEWAKE"):
    mat = ctx.tex.screen(title, lines, color=color, kicker=kicker)
    plane_mat(mb, mat, x, y, z, w, w * 9.0 / 16.0, facing)


# ---------------------------------------------------------------- terrain / water / mainland
def build_terrain(ctx, mb):
    top = ctx.std["terrain_top"]
    rock = ctx.std["terrain_rock"]
    n = 144
    rings = [0.24, 0.46, 0.66, 0.82, 0.92, 0.975, 1.0]
    grid = []
    for t in rings:
        ring = []
        for i in range(n):
            th = 2 * math.pi * i / n
            c, s = math.cos(th), math.sin(th)
            rr = ((abs(c) / ISLAND_RX) ** ISLAND_EXP + (abs(s) / ISLAND_RZ) ** ISLAND_EXP) ** (-1.0 / ISLAND_EXP)
            x, z = c * rr * t, s * rr * t
            y = ISLAND_TOP if t < 0.99 else ISLAND_TOP - 0.08
            ring.append((x, y, z))
        grid.append(ring)
    # center fan (order gives +Y winding)
    for i in range(n):
        j = (i + 1) % n
        p1 = grid[0][j]
        p2 = grid[0][i]
        mb.tri(top, (0, ISLAND_TOP, 0), p1, p2, normals=[(0, 1, 0)] * 3,
               uvs=[(0, 0), (p1[0] / 42, p1[2] / 42), (p2[0] / 42, p2[2] / 42)])
    for r in range(len(rings) - 1):
        a, b = grid[r], grid[r + 1]
        for i in range(n):
            j = (i + 1) % n
            pts = [a[i], a[j], b[j], b[i]]
            uvs = [(p[0] / 42, p[2] / 42) for p in pts]
            mb.quad(top, pts[0], pts[1], pts[2], pts[3], normal=(0, 1, 0), uvs=uvs)
    # cliffs: upper shore ring -> lower shore ring -> sea floor
    top_ring = grid[-1]
    low_ring = []
    shelf_ring = []
    for i in range(n):
        th = 2 * math.pi * i / n
        c, s = math.cos(th), math.sin(th)
        rr = ((abs(c) / ISLAND_RX) ** ISLAND_EXP + (abs(s) / ISLAND_RZ) ** ISLAND_EXP) ** (-1.0 / ISLAND_EXP)
        low_ring.append((c * rr * 1.03, 0.35, s * rr * 1.03))
        shelf_ring.append((c * rr * 1.06, -2.5, s * rr * 1.06))
    arc = 0.0
    for i in range(n):
        j = (i + 1) % n
        seg = math.hypot(top_ring[j][0] - top_ring[i][0], top_ring[j][2] - top_ring[i][2])
        for ra, rb, v0, v1 in ((top_ring, low_ring, 0.0, 1.0), (low_ring, shelf_ring, 1.0, 2.0)):
            p0, p1, p2, p3 = ra[i], ra[j], rb[j], rb[i]
            nrm = normalize(cross(sub(p1, p0), sub(p2, p0)))
            mx, mz = (p0[0] + p2[0]) / 2, (p0[2] + p2[2]) / 2
            if nrm[0] * mx + nrm[2] * mz < 0:
                p0, p1, p2, p3 = p0, p3, p2, p1
                nrm = (-nrm[0], -nrm[1], -nrm[2])
            u0, u1 = arc / 18.0, (arc + seg) / 18.0
            uvs = [(u0, v1), (u1, v1), (u1, v0), (u0, v0)] if ra is top_ring else [(u0, v0 + 1.4), (u1, v0 + 1.4), (u1, v1 + 1.4), (u0, v1 + 1.4)]
            mb.quad(rock, p0, p1, p2, p3, normal=nrm, uvs=uvs)
        arc += seg


def build_water(ctx, mb):
    wmat = ctx.std["water"]
    mb.quad(wmat, (-1350, SEA_Y, 900), (1350, SEA_Y, 900), (1350, SEA_Y, -900), (-1350, SEA_Y, -900),
            normal=(0, 1, 0), uvs=[(0, 0), (22, 0), (22, 15), (0, 15)])


def _land_slab(mb, ctx, x0, x1, z0, z1, y_top=4.4):
    top = ctx.std["terrain_top"]
    rock = ctx.std["terrain_rock"]
    mb.quad(top, (x0, y_top, z1), (x1, y_top, z1), (x1, y_top, z0), (x0, y_top, z0),
            normal=(0, 1, 0), uvs=[(x0 / 40, z1 / 40), (x1 / 40, z1 / 40), (x1 / 40, z0 / 40), (x0 / 40, z0 / 40)])
    # inward-facing cliff along the coast edge (x = x0 for east mainland, x = x1 for west)
    edge_x = x0 if x0 > 0 else x1
    inward = -1 if x0 > 0 else 1
    pa = (edge_x, -2.5, z0)
    pb = (edge_x, -2.5, z1)
    pc = (edge_x, y_top, z1)
    pd = (edge_x, y_top, z0)
    nrm = (inward, 0, 0)
    mb.quad(rock, pa, pb, pc, pd, normal=nrm, uvs=[(0, 0), (40, 0), (40, 2), (0, 2)])


def build_mainland(ctx, mb):
    top = ctx.std["terrain_top"]
    asph = ctx.std["asphalt"]
    side_walk = ctx.std["sidewalk"]
    amber = ctx.std["line_amber"]
    white = ctx.std["line_white"]
    rng = random.Random(2089)
    for side, x0, x1 in (("E", 652, 1400), ("W", -1400, -652)):
        _land_slab(mb, ctx, x0 - 22, x1 + 22, -500, 500)
        roads = [(-110, x0, 1320)] if side == "E" else [(140, -1320, x1), (-20, -1320, x1)]
        for rz, ra, rb in roads:
            mb.quad(asph, (ra, ROAD_Y, rz + 7), (rb, ROAD_Y, rz + 7), (rb, ROAD_Y, rz - 7), (ra, ROAD_Y, rz - 7),
                    normal=(0, 1, 0), uvs=[(0, 0), (1, 0), (1, 1), (0, 1)])
            for zs in (-1, 1):
                mb.box(side_walk, (ra + rb) / 2, ROAD_Y + 0.12, rz + zs * 8.5, abs(rb - ra), 0.24, 3.0, top_mat=side_walk)
            # lane lines
            xa, xb = min(ra, rb), max(ra, rb)
            mb.box(amber, (xa + xb) / 2, ROAD_Y + 0.03, rz - 0.22, xb - xa, 0.02, 0.12)
            mb.box(amber, (xa + xb) / 2, ROAD_Y + 0.03, rz + 0.22, xb - xa, 0.02, 0.12)
            x = xa + 6
            while x < xb - 6:
                mb.box(white, x, ROAD_Y + 0.03, rz + 3.4, 3.2, 0.02, 0.13)
                mb.box(white, x, ROAD_Y + 0.03, rz - 3.4, 3.2, 0.02, 0.13)
                x += 9
        # mainland skyline
        specs = []
        if side == "E":
            for cx, w, d, h in ((742, 46, 44, 54), (800, 38, 40, 86), (870, 52, 46, 42), (950, 44, 40, 104), (1040, 60, 52, 66),
                                (760, 40, 42, 36), (850, 40, 36, 62), (935, 40, 40, 48)):
                for cz in (-182, -56, 8, 92, 168):
                    if abs(cz - (-110)) < 50 and cz < -60:
                        continue
                    specs.append((cx + rng.uniform(-12, 12), cz + rng.uniform(-8, 8), w * rng.uniform(0.7, 1.0), d * rng.uniform(0.7, 1.0), h * rng.uniform(0.6, 1.1)))
        else:
            for cx, w, d, h in ((-742, 46, 44, 60), (-805, 38, 40, 78), (-878, 52, 46, 44), (-958, 44, 40, 112), (-1050, 60, 52, 58),
                                (-760, 40, 42, 34), (-852, 40, 36, 58), (-940, 40, 40, 46)):
                for cz in (-160, -72, 42, 92, 208, 262):
                    if abs(cz - 140) < 44 or abs(cz + 20) < 20:
                        continue
                    specs.append((cx + rng.uniform(-12, 12), cz + rng.uniform(-8, 8), w * rng.uniform(0.7, 1.0), d * rng.uniform(0.7, 1.0), h * rng.uniform(0.6, 1.1)))
        kinds = ["office", "res", "corp", "office", "civic"]
        for k, (cx, cz, w, d, h) in enumerate(specs):
            ctx.facade_box(mb, kinds[k % len(kinds)], cx, 4.4, cz, w, h, d, tile_w=16, tile_h=16)
            mb.box(ctx.std["roof"], cx, 4.4 + h + 0.4, cz, w * 0.96, 0.8, d * 0.96, top_mat=ctx.std["roof"])
    # welcome plaques on the mainland approaches
    add_plaque(ctx, mb, "EAST MAINLAND", 760, -166, 60, y=4.47, color="#13e0ff", kicker="BRIDGE APPROACH")
    add_plaque(ctx, mb, "WEST MAINLAND", -760, 196, 60, y=4.47, color="#ff2e88", kicker="BRIDGE APPROACH")
    add_plaque(ctx, mb, "WELCOME TO SABLEWAKE", 730, -136, 96, y=4.49, color="#ffb020", kicker="ISLAND CITY · POP. 41,800")


# ---------------------------------------------------------------- roads
def _intervals(lo, hi, crossings, pad=2.0):
    cs = sorted([(p, hw) for p, hw in crossings if lo + 1 < p < hi - 1])
    bounds = [(lo, 0.0)] + cs + [(hi, 0.0)]
    for (a, ha), (b, hb) in zip(bounds, bounds[1:]):
        s = a + (ha + pad if ha else 0.0)
        e = b - (hb + pad if hb else 0.0)
        if e - s > 3:
            yield s, e


def _dashes_along(mb, mat, cx, cz, yaw, length, width=0.14, dash=3.3, gap=5.7, y=ROAD_Y + 0.035, height=0.02):
    x = -length / 2.0 + dash / 2.0
    while x < length / 2.0:
        wx, wz = qrot_local(cx, cz, x, 0.0, yaw)
        mb.box(mat, wx, y, wz, dash, height, width, yaw=yaw)
        x += dash + gap


def _lane_markings(mb, mat_amber, mat_white, cx, cz, yaw, length, road_hw, trimmed):
    """Straight road segment centered at cx,cz, local X along the road. trimmed = usable start/end along local X."""
    x0, x1 = trimmed
    L = x1 - x0
    mid = (x0 + x1) / 2
    wcx, wcz = qrot_local(cx, cz, mid, 0.0, yaw)
    for off in (-0.22, 0.22):
        wx, wz = qrot_local(cx, cz, mid, off, yaw)
        mb.box(mat_amber, wx, ROAD_Y + 0.028, wz, L, 0.02, 0.12, yaw=yaw)
    for off in (-3.4, 3.4):
        _dashes_along(mb, mat_white, wcx, wcz, yaw, L, width=0.13, y=ROAD_Y + 0.032)
    for off in (-(road_hw - 1.05), road_hw - 1.05):
        wx, wz = qrot_local(cx, cz, mid, off, yaw)
        mb.box(mat_white, wx, ROAD_Y + 0.028, wz, L, 0.02, 0.14, yaw=yaw)


def build_roads(ctx, mb):
    asph = ctx.std["asphalt"]
    side_walk = ctx.std["sidewalk"]
    amber = ctx.std["line_amber"]
    white = ctx.std["line_white"]
    cyan = ctx.std["line_cyan"]

    # --- vertical (north-south) roads
    for x, zmin, zmax, width in NS_ROADS:
        hw = width / 2.0
        mb.quad(asph, (x - hw, ROAD_Y, zmax), (x + hw, ROAD_Y, zmax), (x + hw, ROAD_Y, zmin), (x - hw, ROAD_Y, zmin),
                normal=(0, 1, 0), uvs=[(0, 0), (width / 10, 0), (width / 10, (zmax - zmin) / 10), (0, (zmax - zmin) / 10)])
        crosses = [(z, 9.0 if z != 20 else 13.0) for z in CROSS_Z]
        for s, e in _intervals(zmin, zmax, crosses, pad=1.6):
            for side in (-1, 1):
                mb.box(side_walk, x + side * (hw + 2.25), ROAD_Y + 0.12, (s + e) / 2, 4.5, 0.24, e - s, top_mat=side_walk)
                mb.box(ctx.std["curb"], x + side * (hw + 0.14), ROAD_Y + 0.15, (s + e) / 2, 0.28, 0.3, e - s)
            # lanes, yaw=pi/2 so local X points along +Z? use yaw=-pi/2 so local +X -> +Z
            _lane_markings(mb, amber, white, x, (zmin + zmax) / 2, -math.pi / 2, zmax - zmin, hw, (s + 3.5 - (zmin + zmax) / 2, e - 3.5 - (zmin + zmax) / 2))

    # --- horizontal (east-west) roads
    for z, xmin, xmax, width in EW_ROADS:
        hw = width / 2.0
        mb.quad(asph, (xmin, ROAD_Y, z + hw), (xmax, ROAD_Y, z + hw), (xmax, ROAD_Y, z - hw), (xmin, ROAD_Y, z - hw),
                normal=(0, 1, 0), uvs=[(0, 0), ((xmax - xmin) / 10, 0), ((xmax - xmin) / 10, width / 10), (0, width / 10)])
        crosses = [(x, 9.0 if x != 0 else 13.0) for x in CROSS_X]
        for s, e in _intervals(xmin, xmax, crosses, pad=1.6):
            for side in (-1, 1):
                mb.box(side_walk, (s + e) / 2, ROAD_Y + 0.12, z + side * (hw + 2.25), e - s, 0.24, 4.5, top_mat=side_walk)
                mb.box(ctx.std["curb"], (s + e) / 2, ROAD_Y + 0.15, z + side * (hw + 0.14), e - s, 0.3, 0.28)
            _lane_markings(mb, amber, white, (xmin + xmax) / 2, z, 0.0, xmax - xmin, hw, (s + 3.5 - (xmin + xmax) / 2, e - 3.5 - (xmin + xmax) / 2))

    # --- ring road
    n = 160
    ring_path = []
    for i in range(n):
        th = 2 * math.pi * i / n
        c, s = math.cos(th), math.sin(th)
        rr = ((abs(c) / RING_RX) ** ISLAND_EXP + (abs(s) / RING_RZ) ** ISLAND_EXP) ** (-1.0 / ISLAND_EXP)
        ring_path.append((c * rr, s * rr))
    mb.ribbon(asph, ring_path, ROAD_Y + 0.015, 13.0, thickness=0.1, closed=True)
    # ring dashes and edge glow
    for i in range(0, n, 2):
        a = ring_path[i]
        b = ring_path[(i + 1) % n]
        dx, dz = b[0] - a[0], b[1] - a[1]
        l = math.hypot(dx, dz) or 1
        tx, tz = dx / l, dz / l
        yaw = math.atan2(tx, tz)
        mx, mz = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
        mb.box(amber, mx, ROAD_Y + 0.06, mz, 0.15, 0.02, 5.5, yaw=yaw)
    for i in range(0, n, 4):
        a = ring_path[i]
        nx, nz = a[0] / max(1, math.hypot(a[0], a[1])), a[1] / max(1, math.hypot(a[0], a[1]))
        # tiny cyan road studs on the ring edges
        for s in (-6.0, 6.0):
            mb.box(cyan, a[0] + nx * s, ROAD_Y + 0.06, a[1] + nz * s, 0.32, 0.03, 0.32, yaw=math.atan2(a[0], a[1]))

    # --- crosswalks on every grid intersection
    for x, _, _, nsw in NS_ROADS:
        for z, _, _, eww in EW_ROADS:
            nsh, ewh = nsw / 2.0, eww / 2.0
            # across the vertical road, at the north and south mouths of the intersection
            for sgn in (-1, 1):
                zc = z + sgn * (ewh + 2.25)
                k = -nsh + 2.6
                while k <= nsh - 2.6:
                    mb.box(white, x + k, ROAD_Y + 0.035, zc, 0.62, 0.02, 2.7)
                    k += 1.35
                xc = x + sgn * (nsh + 2.25)
                k = -ewh + 2.6
                while k <= ewh - 2.6:
                    mb.box(white, xc, ROAD_Y + 0.035, z + k, 2.7, 0.02, 0.62)
                    k += 1.35


# ---------------------------------------------------------------- bridges
def build_bridges(ctx, mb):
    asph = ctx.std["asphalt"]
    metal = ctx.std["metal_dark"]
    concrete = ctx.std["concrete"]
    side_walk = ctx.std["sidewalk"]
    amber = ctx.std["line_amber"]
    white = ctx.std["line_white"]
    light_metal = ctx.std["metal_light"]

    specs = [
        dict(name="Eastgate Causeway", z=-110, x0=442, x1=660, width=15.0, accent=ctx.accent("#13e0ff"), sub="EAST MAINLAND  ↔  SABLEWAKE", facing="E", sign_x=486, kicker="BRIDGE · 4 LANES"),
        dict(name="Tideway Bridge", z=140, x0=-660, x1=-442, width=15.0, accent=ctx.accent("#ff2e88"), sub="WEST MAINLAND  ↔  SABLEWAKE", facing="W", sign_x=-486, kicker="BRIDGE · 4 LANES"),
    ]
    for sp in specs:
        z, x0, x1, width, cx = sp["z"], sp["x0"], sp["x1"], sp["width"], (sp["x0"] + sp["x1"]) / 2
        L = x1 - x0
        mb.box(concrete, cx, ROAD_Y - 0.55, z, L, 1.1, width + 4.2, top_mat=concrete)
        mb.quad(asph, (x0, ROAD_Y + 0.03, z + width / 2), (x1, ROAD_Y + 0.03, z + width / 2), (x1, ROAD_Y + 0.03, z - width / 2), (x0, ROAD_Y + 0.03, z - width / 2),
                normal=(0, 1, 0), uvs=[(0, 0), (L / 10, 0), (L / 10, width / 10), (0, width / 10)])
        for s in (-1, 1):
            mb.box(side_walk, cx, ROAD_Y + 0.17, z + s * (width / 2 + 1.35), L, 0.26, 2.5, top_mat=side_walk)
            mb.box(sp["accent"], cx, ROAD_Y + 0.76, z + s * (width / 2 + 2.62), L, 0.12, 0.14)
            # rail posts
            px = x0 + 10
            while px < x1 - 8:
                mb.box(light_metal, px, ROAD_Y + 0.62, z + s * (width / 2 + 2.55), 0.14, 0.95, 0.14)
                px += 22
        for off in (-0.22, 0.22):
            mb.box(amber, cx, ROAD_Y + 0.07, z + off, L - 8, 0.02, 0.12)
        _dashes_along(mb, white, cx, z, 0.0, L - 10, width=0.13, y=ROAD_Y + 0.07)
        for off in (-(width / 2 - 1.0), width / 2 - 1.0):
            mb.box(white, cx, ROAD_Y + 0.07, z + off, L - 6, 0.02, 0.14)
        tower_xs = [x0 + L * 0.34, x0 + L * 0.64]
        for tx in tower_xs:
            deck_top = ROAD_Y + 0.03
            # pier down into the sea
            mb.box(concrete, tx, (deck_top - 0.8 - 2.5) / 2 + 0.0, z, 4.6, deck_top - 0.7 + 2.5, width + 5.5)
            for zs in (-1, 1):
                pz = z + zs * (width / 2 + 2.0)
                bottom, topy = deck_top - 0.4, deck_top + 34.0
                mb.box(metal, tx, (bottom + topy) / 2, pz, 2.3, topy - bottom, 2.3, top_mat=metal)
                mb.box(sp["accent"], tx, (bottom + topy) / 2 + 2, pz + zs * 1.18, 0.22, topy - bottom - 8, 0.1)
                mb.box(light_metal, tx, topy + 1.2, pz, 1.2, 2.4, 1.2, yaw=math.pi / 4)
            mb.box(metal, tx, deck_top + 25.0, z, 2.0, 1.5, width + 7.0)
            mb.box(metal, tx, deck_top + 32.5, z, 2.0, 1.5, width + 6.5)
            mb.box(sp["accent"], tx, deck_top + 25.0, z, 2.12, 0.2, width + 6.9)
            mb.box(sp["accent"], tx, deck_top + 32.5, z, 2.12, 0.2, width + 6.4)
            # cable stays
            for zs in (-1, 1):
                pz = z + zs * (width / 2 + 2.0)
                for k in range(-5, 6):
                    if k == 0:
                        continue
                    tx2 = tx + k * 12.5
                    if tx2 < x0 + 6 or tx2 > x1 - 6:
                        continue
                    mb.cylinder(light_metal if abs(k) > 2 else sp["accent"], (tx, deck_top + (33.5 if abs(k) <= 2 else 26.0), pz),
                                (tx2, deck_top + 1.2, z + zs * (width / 2 + 1.2)), 0.085, segments=5, caps=False)
        # support piers between the towers
        for frac in (0.16, 0.5, 0.84):
            px = x0 + L * frac
            mb.box(concrete, px, (ROAD_Y - 0.9 - 2.5) / 2, z, 3.0, ROAD_Y - 0.9 + 2.5, width + 1.5)
        add_sign(ctx, mb, sp["name"], sp["sign_x"], ROAD_Y + 18.5, z, 6.4, facing=sp["facing"], color="#13e0ff" if z < 0 else "#ff2e88",
                 sub=sp["sub"], w=27.0, kicker=sp["kicker"])

    # Teal/cyan rail-only bridge
    z, x0, x1 = -20.0, -660.0, -456.0
    cx, L = (x0 + x1) / 2, x1 - x0
    accent = ctx.accent("#19d3c5")
    deck_top = 10.6
    mb.box(concrete, cx, deck_top - 0.45, z, L, 0.9, 4.6, top_mat=concrete)
    for off in (-0.7, 0.7):
        mb.box(light_metal, cx, deck_top + 0.08, z + off, L, 0.14, 0.16)
    mb.box(accent, cx, deck_top + 0.04, z, L, 0.06, 0.16)
    for zs in (-1, 1):
        mb.box(ctx.std["glass"], cx, deck_top + 0.65, z + zs * 2.15, L, 1.25, 0.12)
    tower_xs = [x0 + L * 0.34, x0 + L * 0.64]
    for tx in tower_xs:
        mb.box(concrete, tx, (deck_top - 0.9 - 2.5) / 2, z, 4.2, deck_top - 0.9 + 2.5, 10.5)
        for zs in (-1, 1):
            pz = z + zs * 3.0
            bottom, topy = deck_top - 0.4, deck_top + 27.0
            mb.box(metal, tx, (bottom + topy) / 2, pz, 2.0, topy - bottom, 2.0, top_mat=metal)
            mb.box(accent, tx, (bottom + topy) / 2 + 2, pz + zs * 1.04, 0.2, topy - bottom - 8, 0.1)
        mb.box(metal, tx, deck_top + 26.0, z, 1.8, 1.3, 10.5)
        mb.box(accent, tx, deck_top + 26.0, z, 1.92, 0.2, 10.4)
        for zs in (-1, 1):
            pz = z + zs * 3.0
            for k in range(-4, 5):
                if k == 0:
                    continue
                tx2 = tx + k * 13.0
                if tx2 < x0 + 6 or tx2 > x1 - 6:
                    continue
                mb.cylinder(accent if abs(k) <= 2 else light_metal, (tx, deck_top + 26.5, pz), (tx2, deck_top + 1.0, z + zs * 2.0), 0.08, segments=5, caps=False)
    for frac in (0.16, 0.5, 0.84):
        px = x0 + L * frac
        mb.box(concrete, px, (deck_top - 0.9 - 2.5) / 2, z, 2.8, deck_top - 0.9 + 2.5, 7.5)
    # buffer stop at the island end
    mb.box(metal, x1 - 2.0, deck_top + 0.9, z, 1.2, 1.6, 4.0)
    add_sign(ctx, mb, "Metrolink Rail Span", -496, ROAD_Y + 22.0, z, 6.0, facing="W", color="#19d3c5",
             sub="REGIONAL RAIL  →  WEST MAINLAND", w=26.0, kicker="BRIDGE · 2 TRACKS")


# ---------------------------------------------------------------- Metrolink
def _arc_pts(cx, cz, r, a0, a1, n=6):
    return [(cx + r * math.cos(math.radians(a0 + (a1 - a0) * i / n)), cz + r * math.sin(math.radians(a0 + (a1 - a0) * i / n))) for i in range(n + 1)]


def make_loop_path():
    pts = []
    # north edge, heading east from NW corner to NE corner
    pts.append((-120.0, -110.0))
    pts.append((140.0, -110.0))
    pts.extend(_arc_pts(140.0, -90.0, LOOP_R, -90, 0)[1:])
    pts.append((160.0, 120.0))
    pts.extend(_arc_pts(140.0, 120.0, LOOP_R, 0, 90)[1:])
    pts.append((-120.0, 140.0))
    # append arc to west edge: from (-120,140) corner center (-120,120) angle 90→180 ends (-140,120)
    pts.extend(_arc_pts(-120.0, 120.0, LOOP_R, 90, 180)[1:])
    pts.append((-140.0, -90.0))
    pts.extend(_arc_pts(-120.0, -90.0, LOOP_R, 180, 270)[1:])
    # last point should equal first (-120,-110); drop duplicate
    if abs(pts[-1][0] - pts[0][0]) < 1e-6 and abs(pts[-1][1] - pts[0][1]) < 1e-6:
        pts.pop()
    return pts


def make_spur_path():
    return [(140.0, -110.0), (296.0, -110.0)]


def offset_path(path, dist, closed=False):
    n = len(path)
    out = []
    for i in range(n):
        if closed:
            a, b = path[(i - 1) % n], path[(i + 1) % n]
        else:
            a, b = path[max(0, i - 1)], path[min(n - 1, i + 1)]
        dx, dz = b[0] - a[0], b[1] - a[1]
        l = math.hypot(dx, dz) or 1.0
        nx, nz = -dz / l, dx / l
        out.append((path[i][0] + nx * dist, path[i][1] + nz * dist))
    return out


def _resample(path, step, closed=False):
    pts = list(path) + ([path[0]] if closed else [])
    res = []
    accum = step * 0.5
    for a, b in zip(pts, pts[1:]):
        seg = math.hypot(b[0] - a[0], b[1] - a[1])
        d = 0.0
        while d < seg:
            if accum >= step:
                t = d / seg
                res.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
                accum = 0.0
            d += 1.0
            accum += 1.0
    return res


def path_point(path, t, closed=False):
    pts = list(path) + ([path[0]] if closed else [])
    segs, total = [], 0.0
    for a, b in zip(pts, pts[1:]):
        l = math.hypot(b[0] - a[0], b[1] - a[1])
        segs.append((a, b, l, total))
        total += l
    target = (t % 1.0 if closed else max(0.0, min(1.0, t))) * total
    for a, b, l, start in segs:
        if target <= start + l or (a, b, l, start) == segs[-1]:
            u = (target - start) / l if l else 0.0
            x, z = a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u
            tx, tz = (b[0] - a[0]) / l, (b[1] - a[1]) / l
            yaw = math.atan2(-tz, tx)
            return x, z, yaw
    return path[0][0], path[0][1], 0.0


def _build_track(mb, ctx, path, closed, accent):
    guide = ctx.std["track_concrete"]
    rail = ctx.std["metal_light"]
    pillar = ctx.std["metal_dark"]
    trim = ctx.std["neon_white"]
    mb.ribbon(guide, path, TRACK_DECK_Y, 4.0, thickness=0.5, closed=closed)
    for off, m, w in ((0.0, trim, 0.16), (-1.9, accent, 0.14), (1.9, accent, 0.14), (-0.66, rail, 0.16), (0.66, rail, 0.16)):
        mb.ribbon(m, offset_path(path, off, closed), TRACK_TOP_Y + (0.02 if m == rail else 0.0), w, thickness=0.0, closed=closed)
    # support pillars
    for (x, z) in _resample(path, 27.0, closed=closed):
        h = TRACK_DECK_Y - 0.5 - GROUND
        mb.box(pillar, x, GROUND + h / 2, z, 1.25, h, 1.25, top_mat=pillar)
        mb.box(pillar, x, TRACK_DECK_Y - 0.72, z, 2.6, 0.42, 2.6, top_mat=pillar)
        mb.box(accent, x, GROUND + h * 0.6, z + 0.63, 0.12, h * 0.5, 0.06)


def _build_station(ctx, mb, st, line_color, is_spur=False):
    sx, sz, side = st["x"], st["z"], st["side"]
    along_x = side in ("N", "S")
    w, d = (32.0, 7.0) if along_x else (7.0, 28.0)
    concrete = ctx.std["concrete_light"]
    dark = ctx.std["metal_dark"]
    accent = ctx.accent(line_color)
    glass = ctx.std["glass"]
    amber = ctx.std["neon_amber"]
    # platform & tactile strip
    mb.box(concrete, sx, 10.16, sz, w, 0.55, d, top_mat=concrete)
    if side == "N":
        mb.box(amber, sx, 10.455, sz + d / 2 - 0.35, w - 2.0, 0.03, 0.28)
    elif side == "S":
        mb.box(amber, sx, 10.455, sz - d / 2 + 0.35, w - 2.0, 0.03, 0.28)
    elif side == "E":
        mb.box(amber, sx - w / 2 + 0.35, 10.455, sz, 0.28, 0.03, d - 2.0)
    else:
        mb.box(amber, sx + w / 2 - 0.35, 10.455, sz, 0.28, 0.03, d - 2.0)
    # canopy
    cw, cd = (w - 2.0, d - 0.9) if along_x else (w - 0.9, d - 3.0)
    mb.box(dark, sx, 13.75, sz, cw, 0.22, cd, top_mat=dark)
    if along_x:
        for zz in (sz - cd / 2 + 0.2, sz + cd / 2 - 0.2):
            mb.box(accent, sx, 13.88, zz, cw + 0.1, 0.06, 0.14)
        cols = [(sx - cw / 2 + 1.0, sz - cd / 2 + 0.4), (sx + cw / 2 - 1.0, sz - cd / 2 + 0.4), (sx - cw / 2 + 1.0, sz + cd / 2 - 0.4), (sx + cw / 2 - 1.0, sz + cd / 2 - 0.4)]
    else:
        for xx in (sx - cw / 2 + 0.2, sx + cw / 2 - 0.2):
            mb.box(accent, xx, 13.88, sz, 0.14, 0.06, cd + 0.1)
        cols = [(sx - cw / 2 + 0.4, sz - cd / 2 + 1.0), (sx + cw / 2 - 0.4, sz - cd / 2 + 1.0), (sx - cw / 2 + 0.4, sz + cd / 2 - 1.0), (sx + cw / 2 - 0.4, sz + cd / 2 - 1.0)]
    for cx, cz in cols:
        mb.box(dark, cx, 12.12, cz, 0.24, 3.3, 0.24)
    # back glass wall at the outer edge
    if side == "N":
        mb.box(glass, sx, 11.55, sz - d / 2 + 0.25, w - 5.0, 2.0, 0.12)
    elif side == "S":
        mb.box(glass, sx, 11.55, sz + d / 2 - 0.25, w - 5.0, 2.0, 0.12)
    elif side == "E":
        mb.box(glass, sx + w / 2 - 0.25, 11.55, sz, 0.12, 2.0, d - 5.0)
    else:
        mb.box(glass, sx - w / 2 + 0.25, 11.55, sz, 0.12, 2.0, d - 5.0)
    # elevator / stair core + walkway
    if side == "N":
        kx, kz = sx, sz - d / 2 - 4.6
        mb.box(dark, kx, 8.05, kz, 3.8, 7.2, 3.8, top_mat=dark)
        mb.box(glass, kx, 8.05, kz + 1.93, 2.2, 4.6, 0.1)
        mb.box(accent, kx + 1.93, 8.0, kz, 0.12, 6.2, 0.2)
        mb.box(concrete, sx, 10.15, (sz - d / 2 + kz + 1.9) / 2, 3.2, 0.25, abs((sz - d / 2) - (kz + 1.9)))
    elif side == "S":
        kx, kz = sx, sz + d / 2 + 4.6
        mb.box(dark, kx, 8.05, kz, 3.8, 7.2, 3.8, top_mat=dark)
        mb.box(glass, kx, 8.05, kz - 1.93, 2.2, 4.6, 0.1)
        mb.box(accent, kx + 1.93, 8.0, kz, 0.12, 6.2, 0.2)
        mb.box(concrete, sx, 10.15, (sz + d / 2 + kz - 1.9) / 2, 3.2, 0.25, abs((kz - 1.9) - (sz + d / 2)))
    elif side == "E":
        kx, kz = sx + w / 2 + 4.6, sz
        mb.box(dark, kx, 8.05, kz, 3.8, 7.2, 3.8, top_mat=dark)
        mb.box(glass, kx - 1.93, 8.05, kz, 0.1, 4.6, 2.2)
        mb.box(accent, kx, 8.0, kz + 1.93, 0.2, 6.2, 0.12)
        mb.box(concrete, (sx + w / 2 + kx - 1.9) / 2, 10.15, sz, abs((kx - 1.9) - (sx + w / 2)), 0.25, 3.2)
    else:
        kx, kz = sx - w / 2 - 4.6, sz
        mb.box(dark, kx, 8.05, kz, 3.8, 7.2, 3.8, top_mat=dark)
        mb.box(glass, kx + 1.93, 8.05, kz, 0.1, 4.6, 2.2)
        mb.box(accent, kx, 8.0, kz + 1.93, 0.2, 6.2, 0.12)
        mb.box(concrete, (sx - w / 2 + kx + 1.9) / 2, 10.15, sz, abs((sx - w / 2) - (kx + 1.9)), 0.25, 3.2)
    # station name board on the outer edge of the canopy
    # boards face the track / city side so they read from the street
    if side == "N":
        add_sign(ctx, mb, st["name"], sx, 12.75, sz + d / 2 + 0.1, 2.7, facing="S", color=line_color, w=11.5,
                 sub=("CAUSEWAY SPUR" if is_spur else "CYAN LOOP"), kicker="METROLINK STATION")
    elif side == "S":
        add_sign(ctx, mb, st["name"], sx, 12.75, sz - d / 2 - 0.1, 2.7, facing="N", color=line_color, w=11.5,
                 sub=("CAUSEWAY SPUR" if is_spur else "CYAN LOOP"), kicker="METROLINK STATION")
    elif side == "E":
        add_sign(ctx, mb, st["name"], sx - w / 2 - 0.1, 12.85, sz, 2.8, facing="W", color=line_color, w=11.5,
                 sub=("CAUSEWAY SPUR" if is_spur else "CYAN LOOP"), kicker="METROLINK STATION")
    else:
        add_sign(ctx, mb, st["name"], sx + w / 2 + 0.1, 12.85, sz, 2.8, facing="E", color=line_color, w=11.5,
                 sub=("CAUSEWAY SPUR" if is_spur else "CYAN LOOP"), kicker="METROLINK STATION")


def build_metro(ctx, track_mb, station_mb, loop_path, spur_path):
    cyan = ctx.accent("#13e0ff")
    amber = ctx.accent("#ffb020")
    _build_track(track_mb, ctx, loop_path, True, cyan)
    _build_track(track_mb, ctx, spur_path, False, amber)
    # junction switch piece at the NE corner
    track_mb.box(ctx.std["track_concrete"], 145.0, TRACK_DECK_Y - 0.25, -110.0, 10.0, 0.5, 4.0, top_mat=ctx.std["track_concrete"])
    for st in ctx.C["metro"]["stations"]:
        is_spur = st["line"] == "causeway-spur"
        _build_station(ctx, station_mb, st, "#ffb020" if is_spur else "#13e0ff", is_spur=is_spur)


def build_train_mb(ctx, name, accent_color):
    mb = MeshBuilder(name)
    body = ctx.std["train_body"]
    dark = ctx.std["metal_dark"]
    win = ctx.std["train_window"]
    accent = ctx.accent(accent_color)
    white = ctx.std["neon_white"]
    red = ctx.std["neon_red"]
    for cx in (-9.0, 0.0, 9.0):
        mb.box(body, cx, 2.05, 0.0, 8.4, 2.5, 2.6, top_mat=dark)
        mb.box(dark, cx, 3.36, 0.0, 7.4, 0.16, 1.8)
        mb.box(dark, cx, 0.45, 0.0, 7.2, 0.36, 2.2)
        for zs in (-1, 1):
            mb.box(win, cx, 2.5, zs * 1.31, 6.7, 0.82, 0.05)
            mb.box(accent, cx, 1.32, zs * 1.32, 7.4, 0.17, 0.04)
            mb.box(accent, cx, 3.28, zs * 1.31, 7.6, 0.1, 0.05)
            # bogie boxes
            for bx in (-2.7, 2.7):
                mb.box(dark, cx + bx, 0.48, zs * 1.05, 1.5, 0.5, 0.28)
        mb.box(win, cx + 4.21, 2.52, 0.0, 0.05, 0.86, 2.05)
        mb.box(win, cx - 4.21, 2.52, 0.0, 0.05, 0.86, 2.05)
        for zs in (-0.78, 0.78):
            mb.box(white, cx + 4.23, 1.05, zs, 0.05, 0.25, 0.36)
            mb.box(red, cx - 4.23, 1.05, zs, 0.05, 0.25, 0.36)
        mb.box(accent, cx, 3.48, 0.0, 5.2, 0.08, 0.24)
    return mb


# ---------------------------------------------------------------- street furniture
def add_tree(mb, ctx, x, z, scale=1.0, y=GROUND, canopy=None, trunk=None):
    canopy = canopy if canopy is not None else ctx.std["tree"]
    trunk = trunk if trunk is not None else ctx.std["trunk"]
    s = scale
    mb.cylinder(trunk, (x, y, z), (x + 0.15 * s, y + 4.2 * s, z - 0.1 * s), 0.32 * s, 0.22 * s, segments=6, caps=False)
    mb.sphere(canopy, (x, y + 5.1 * s, z), (2.3 * s, 1.9 * s, 2.3 * s), lat=5, lon=8, y_min=-0.65, y_max=1.0)
    mb.sphere(canopy, (x + 1.2 * s, y + 6.0 * s, z - 0.6 * s), (1.6 * s, 1.4 * s, 1.6 * s), lat=4, lon=7, y_min=-0.5, y_max=1.0)
    mb.sphere(canopy, (x - 1.2 * s, y + 5.8 * s, z + 0.7 * s), (1.5 * s, 1.3 * s, 1.5 * s), lat=4, lon=7, y_min=-0.5, y_max=1.0)


def build_streetlights(ctx, mb):
    dark = ctx.std["metal_dark"]
    lamp = ctx.std["neon_amber"]
    cyan = ctx.std["neon_cyan"]
    for x, zmin, zmax, width in NS_ROADS:
        hw = width / 2.0
        z = zmin + 16
        while z < zmax - 8:
            if all(abs(z - cz) > 15 for cz in CROSS_Z):
                for sgn in (-1, 1):
                    px = x + sgn * (hw + 1.7)
                    mb.cylinder(dark, (px, GROUND, z), (px, GROUND + 7.4, z), 0.13, 0.09, segments=5, caps=False)
                    mb.box(dark, px - sgn * 1.1, GROUND + 7.35, z, 2.3, 0.13, 0.16)
                    mb.box(lamp, px - sgn * 2.05, GROUND + 7.22, z, 0.62, 0.14, 0.36)
            z += 36
    for z, xmin, xmax, width in EW_ROADS:
        hw = width / 2.0
        x = xmin + 18
        while x < xmax - 8:
            if all(abs(x - cx) > 16 for cx in CROSS_X):
                for sgn in (-1, 1):
                    pz = z + sgn * (hw + 1.7)
                    mb.cylinder(dark, (x, GROUND, pz), (x, GROUND + 7.4, pz), 0.13, 0.09, segments=5, caps=False)
                    mb.box(dark, x, GROUND + 7.35, pz - sgn * 1.1, 0.16, 0.13, 2.3)
                    mb.box(lamp, x, GROUND + 7.22, pz - sgn * 2.05, 0.36, 0.14, 0.62)
            x += 38
    # ring lamps (cyan)
    n = 40
    for i in range(n):
        th = 2 * math.pi * i / n + 0.04
        c, s = math.cos(th), math.sin(th)
        rr = ((abs(c) / (RING_RX * 0.94)) ** ISLAND_EXP + (abs(s) / (RING_RZ * 0.94)) ** ISLAND_EXP) ** (-1.0 / ISLAND_EXP)
        px, pz = c * rr, s * rr
        mb.cylinder(dark, (px, GROUND, pz), (px, GROUND + 7.0, pz), 0.13, 0.09, segments=5, caps=False)
        # arm points outward to the ring road
        ax, az = c * 1.7, s * 1.7
        mb.box(dark, px + ax * 0.55, GROUND + 6.95, pz + az * 0.55, 0.16 if abs(ax) < abs(az) else 2.0, 0.13, 0.16 if abs(ax) >= abs(az) else 2.0)
        mb.box(cyan, px + ax, GROUND + 6.82, pz + az, 0.42, 0.14, 0.42)


def build_trees(ctx, mb):
    rng = random.Random(44)
    n = 56
    for i in range(n):
        th = 2 * math.pi * i / n
        c, s = math.cos(th), math.sin(th)
        # skip the bridge approach angles
        if abs(th - (-0.26)) < 0.10 or abs(th - 2.84) < 0.10:
            continue
        rr = ((abs(c) / ISLAND_RX) ** ISLAND_EXP + (abs(s) / ISLAND_RZ) ** ISLAND_EXP) ** (-1.0 / ISLAND_EXP) * 0.955
        x, z = c * rr, s * rr
        add_tree(mb, ctx, x, z, scale=rng.uniform(0.85, 1.25), y=ISLAND_TOP - 0.05)
    # small park cluster behind Stack Market and near the waterworks
    for (x, z, sc) in [(-302, -126, 1.0), (-302, -142, 0.9), (-168, -48, 0.8), (-152, -54, 0.75), (-160, 238, 1.0), (-162, 250, 0.9),
                       (150, 250, 1.0), (140, 258, 0.9), (300, -100, 0.85), (304, -86, 0.8)]:
        if -142 < x < 342 and -232 < z < 142:
            continue
        add_tree(mb, ctx, x, z, scale=sc)


def add_car(mb, ctx, x, z, heading, color, y=ROAD_Y):
    """heading: 'E','W','N','S'. Right-hand traffic lanes already handled by caller."""
    yaw = {"E": 0.0, "W": math.pi, "N": math.pi / 2, "S": -math.pi / 2}[heading]
    body = ctx.car_color(color)
    dark = ctx.std["metal_dark"]
    glass = ctx.std["glass"]
    white = ctx.std["neon_white"]
    red = ctx.std["neon_red"]

    def wx(lx, lz):
        return qrot_local(x, z, lx, lz, yaw)

    bx, bz = wx(0, 0)
    mb.box(body, bx, y + 0.68, bz, 4.2, 0.72, 1.82, yaw=yaw, top_mat=body)
    cx, cz = wx(-0.25, 0)
    mb.box(glass, cx, y + 1.22, cz, 2.25, 0.58, 1.62, yaw=yaw, top_mat=dark)
    tx, tz = wx(-1.55, 0)
    mb.box(body, tx, y + 1.18, tz, 1.2, 0.5, 1.64, yaw=yaw, top_mat=body)
    for lx in (-1.35, 1.35):
        for lz in (-0.97, 0.97):
            px, pz = wx(lx, lz)
            mb.box(dark, px, y + 0.34, pz, 0.72, 0.64, 0.26, yaw=yaw)
    for lz in (-0.58, 0.58):
        px, pz = wx(2.11, lz)
        mb.box(white, px, y + 0.7, pz, 0.08, 0.22, 0.32, yaw=yaw)
        px, pz = wx(-2.11, lz)
        mb.box(red, px, y + 0.7, pz, 0.08, 0.2, 0.32, yaw=yaw)


def build_cars(ctx, mb):
    cols = ["#ffb020", "#13e0ff", "#ff2e88", "#e8eef5", "#7a5cff", "#19d3c5", "#ff6a3d", "#35465c"]
    cars = [
        # E-W roads: (z, x, heading)
        (-230, -215, "E"), (-230, -70, "W"), (-230, 75, "E"), (-230, 235, "W"),
        (-110, -235, "E"), (-110, -65, "W"), (-110, 85, "E"), (-110, 235, "W"), (-110, 385, "E"),
        (20, -275, "E"), (20, -180, "W"), (20, -72, "E"), (20, 90, "W"), (20, 225, "E"), (20, 282, "W"),
        (140, -270, "E"), (140, -82, "W"), (140, 66, "E"), (140, 112, "W"), (140, 240, "E"),
        # N-S roads: (x, z, heading)
        (-320, -180, "S"), (-320, -48, "N"), (-320, 82, "S"), (-320, 205, "N"),
        (-140, -188, "S"), (-140, -48, "N"), (-140, 80, "S"), (-140, 190, "N"), (-140, 236, "S"),
        (0, -190, "S"), (0, -62, "N"), (0, 72, "S"), (0, 185, "N"), (0, 242, "S"),
        (160, -188, "N"), (160, -62, "S"), (160, 84, "N"), (160, 188, "S"), (160, 240, "N"),
        (320, -64, "N"), (320, 78, "S"), (320, 204, "N"),
    ]
    for i, (road, pos, hd) in enumerate(cars):
        color = cols[i % len(cols)]
        if road in CROSS_Z and hd in ("E", "W"):
            z = road + (2.3 if hd == "E" else -2.3)
            add_car(mb, ctx, pos, z, hd, color)
        else:
            x = road + (-2.3 if hd == "S" else 2.3)
            add_car(mb, ctx, x, pos, hd, color)
