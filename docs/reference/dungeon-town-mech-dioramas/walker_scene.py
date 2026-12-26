"""Land Walker (amphibious): walker variant of the Union Crawler, no sails.

    blender -b -P walker_scene.py
Writes files/walker-diorama.blend

Six-legged walking settlement mech on a green coastal shore at golden hour:
chamfered armoured hull, articulated legs with hydraulics, side pontoons,
shrouded stern propellers, low command tower, deck bays, cargo and a crane.
"""
import bpy, bmesh, math, random, os, sys
from mathutils import Vector
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import arena_lib as L
import mech_env as E
from arena_lib import (box, disc, column, barrel, crate, rack, bush, tree, blob,
                       rock, patch, M, TAU)

D = math.radians
random.seed(21)
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "files")
os.makedirs(OUT, exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)
L.build_materials()
scene = bpy.context.scene
scene.unit_settings.system = 'METRIC'

# ------------------------------------------------------------------ materials
M['armor'] = L.textured("hull armor", (0.055, 0.070, 0.058, 1), (0.165, 0.195, 0.160, 1),
                        scale=2.4, rough=0.5, metal=0.55, bump=0.4, bump_scale=22.0, bump_dist=0.03)
M['armor_dark'] = L.textured("hull dark", (0.022, 0.026, 0.028, 1), (0.080, 0.090, 0.095, 1),
                             scale=3.0, rough=0.55, metal=0.70, bump=0.5, bump_scale=28.0)
M['armor_light'] = L.textured("hull light", (0.125, 0.145, 0.120, 1), (0.270, 0.300, 0.245, 1),
                              scale=2.6, rough=0.45, metal=0.60, bump=0.3, bump_scale=18.0)
M['paint'] = L.textured("weathered paint", (0.15, 0.070, 0.035, 1), (0.31, 0.160, 0.075, 1),
                        scale=2.0, rough=0.72, metal=0.25, bump=0.45, bump_scale=20.0)
M['leg'] = L.textured("leg metal", (0.032, 0.036, 0.040, 1), (0.130, 0.140, 0.155, 1),
                      scale=5.0, rough=0.48, metal=0.85, bump=0.55, bump_scale=30.0)
M['joint'] = L.textured("joint bronze", (0.065, 0.045, 0.020, 1), (0.190, 0.135, 0.055, 1),
                        scale=3.0, rough=0.45, metal=0.88, bump=0.4, bump_scale=24.0)
M['brass'] = L.textured("brass", (0.25, 0.16, 0.05, 1), (0.55, 0.38, 0.13, 1),
                        scale=4.0, rough=0.35, metal=0.9, bump=0.3, bump_scale=26.0)
M['rubber'] = L.textured("rubber", (0.012, 0.012, 0.012, 1), (0.045, 0.045, 0.045, 1),
                         scale=5.0, rough=0.9, metal=0.0, bump=0.7, bump_scale=36.0)
M['track'] = L.textured("track steel", (0.025, 0.025, 0.028, 1), (0.085, 0.085, 0.090, 1),
                        scale=7.0, rough=0.78, metal=0.6, bump=0.7, bump_scale=40.0)
M['glow'] = L.textured("warm window", (0.55, 0.28, 0.08, 1), (0.95, 0.55, 0.18, 1),
                       scale=2.0, rough=0.35, metal=0.0, emissive=(1.0, 0.62, 0.28), emit=4.5)
M['lamp'] = L.textured("flood lamp", (0.6, 0.68, 0.8, 1), (0.9, 0.95, 1.0, 1),
                       scale=2.0, rough=0.2, metal=0.0, emissive=(0.82, 0.92, 1.0), emit=9.0)
M['glass'] = L.textured("dark glass", (0.020, 0.035, 0.050, 1), (0.060, 0.095, 0.130, 1),
                        scale=2.0, rough=0.06, metal=0.0, bump=0.05)
M['rust'] = L.textured("rust streak", (0.14, 0.060, 0.028, 1), (0.30, 0.150, 0.065, 1),
                       scale=2.2, rough=0.9, metal=0.25, bump=0.8, bump_scale=16.0)
M['canvas'] = L.textured("tarpaulin", (0.115, 0.095, 0.060, 1), (0.245, 0.205, 0.140, 1),
                         scale=3.0, rough=0.95, metal=0.0, bump=0.5, bump_scale=30.0, sheen=0.3)
M['crate'] = L.textured("cargo paint", (0.095, 0.110, 0.075, 1), (0.235, 0.260, 0.170, 1),
                        scale=3.0, rough=0.7, metal=0.3, bump=0.4, bump_scale=22.0)

HULL_L, HALF_W = 40.0, 9.0
Z_BOT, Z_TOP = 6.2, 12.4
Z_DECK = 12.62


# ------------------------------------------------------------------ primitives
def loft(stations, mat, name="loft", bevel=0.05, smooth=False):
    """Loft an 8-sided chamfered hull section along X.
    station = (x, yc, half_w, z0, z1)."""
    bm = L.bm_new()
    rings = []
    for x, yc, w, z0, z1 in stations:
        bw = w * 0.74
        tw = w * 0.88
        ch = min(0.85, (z1 - z0) * 0.30)
        pts = [(-bw, z0), (bw, z0), (w, z0 + ch), (w, z1 - ch), (tw, z1),
               (-tw, z1), (-w, z1 - ch), (-w, z0 + ch)]
        rings.append([bm.verts.new((x, yc + py, pz)) for py, pz in pts])
    for a, b in zip(rings[:-1], rings[1:]):
        n = len(a)
        for i in range(n):
            j = (i + 1) % n
            bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return L.mesh_obj(bm, name, mat, bevel=bevel, smooth=smooth)


def chamfer_prism(cx, cy, z0, sx, sy, h, ch, mat, name="prism", taper=0.0, bevel=0.035, rot=0.0):
    """Chamfered rectangular prism (octagonal footprint), optionally tapered to the top."""
    hx, hy = sx / 2.0, sy / 2.0
    base = [(-hx + ch, -hy), (hx - ch, -hy), (hx, -hy + ch), (hx, hy - ch),
            (hx - ch, hy), (-hx + ch, hy), (-hx, hy - ch), (-hx, -hy + ch)]
    cr, sr = math.cos(rot), math.sin(rot)
    bm = L.bm_new()
    rings = []
    for z, sc in ((z0, 1.0), (z0 + h, 1.0 - taper)):
        ring = []
        for px, py in base:
            px *= sc
            py *= sc
            ring.append(bm.verts.new((cx + px * cr - py * sr, cy + px * sr + py * cr, z)))
        rings.append(ring)
    n = 8
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((rings[0][i], rings[0][j], rings[1][j], rings[1][i]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return L.mesh_obj(bm, name, mat, bevel=bevel)


def cyl(x, y, zc, r, h, mat, seg=20, name="cyl", rot=(0, 0, 0)):
    """Cylinder centred on (x, y, zc) along local Z, then rotated and moved there."""
    bm = L.bm_new()
    top, bot = [], []
    for i in range(seg):
        a = i * TAU / seg
        top.append(bm.verts.new((math.cos(a) * r, math.sin(a) * r, h / 2.0)))
        bot.append(bm.verts.new((math.cos(a) * r, math.sin(a) * r, -h / 2.0)))
    bm.faces.new(top)
    bm.faces.new(list(reversed(bot)))
    for i in range(seg):
        j = (i + 1) % seg
        bm.faces.new((top[i], bot[i], bot[j], top[j]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = L.mesh_obj(bm, name, mat, bevel=0.0, smooth=True)
    ob.rotation_euler = rot
    ob.location = (x, y, zc)
    return ob


def rod(p0, p1, r, mat, seg=12, name="rod"):
    p0, p1 = Vector(p0), Vector(p1)
    v = p1 - p0
    ln = v.length
    bm = L.bm_new()
    top, bot = [], []
    for i in range(seg):
        a = i * TAU / seg
        top.append(bm.verts.new((math.cos(a) * r, math.sin(a) * r, ln)))
        bot.append(bm.verts.new((math.cos(a) * r, math.sin(a) * r, 0.0)))
    bm.faces.new(top)
    bm.faces.new(list(reversed(bot)))
    for i in range(seg):
        j = (i + 1) % seg
        bm.faces.new((top[i], bot[i], bot[j], top[j]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = L.mesh_obj(bm, name, mat, bevel=0.0, smooth=True)
    ob.rotation_euler = v.to_track_quat('Z', 'Y').to_euler()
    ob.location = p0
    return ob


def tbeam(p0, p1, w0, h0, w1, h1, mat, name="beam", bevel=0.04):
    """Tapered rectangular beam from p0 to p1."""
    p0, p1 = Vector(p0), Vector(p1)
    v = p1 - p0
    ln = v.length
    bm = L.bm_new()
    rings = []
    for z, w, h in ((0.0, w0, h0), (ln, w1, h1)):
        rings.append([bm.verts.new((sx * w / 2, sy * h / 2, z))
                      for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
    a, b = rings
    for i in range(4):
        j = (i + 1) % 4
        bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(list(reversed(a)))
    bm.faces.new(b)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = L.mesh_obj(bm, name, mat, bevel=bevel)
    ob.rotation_euler = v.to_track_quat('Z', 'Y').to_euler()
    ob.location = p0
    return ob


def beam(p0, p1, w, h, mat, name="beam", bevel=0.04):
    return tbeam(p0, p1, w, h, w, h, mat, name, bevel)


def ring_x(xc, y, z, r_out, r_in, length, mat, seg=28, name="shroud"):
    """Tube ring with its axis along X."""
    bm = L.bm_new()
    rings = []
    for dx, r in ((-length / 2, r_out), (length / 2, r_out), (length / 2, r_in), (-length / 2, r_in)):
        ring = []
        for i in range(seg):
            a = i * TAU / seg
            ring.append(bm.verts.new((xc + dx, y + math.cos(a) * r, z + math.sin(a) * r)))
        rings.append(ring)
    for k in range(4):
        a, b = rings[k], rings[(k + 1) % 4]
        for i in range(seg):
            j = (i + 1) % seg
            bm.faces.new((a[i], a[j], b[j], b[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return L.mesh_obj(bm, name, mat, bevel=0.02, smooth=False)


def bolthead(x, y, z, axis, mat=None, r=0.09, h=0.14):
    rot = {'x': (0, math.pi / 2, 0), 'y': (math.pi / 2, 0, 0), 'z': (0, 0, 0)}[axis]
    return cyl(x, y, z, r, h, mat or M['armor_dark'], seg=6, name="bolt", rot=rot)


# ------------------------------------------------------------------ terrain + water
gmat = E.ground_material(name="walker ground", sand_h=0.45,
                         grass=(0.034, 0.060, 0.014), earth=(0.115, 0.085, 0.048),
                         rock=(0.090, 0.085, 0.078))
terrain, hfn = E.build_terrain(name="terrain", half=320.0, res=230, seed=21, flat_r=30.0,
                               hill_start=52.0, hill_h=26.0, hill_scale=0.017, bump=0.03,
                               water=(-0.81, 0.59), water_dist=42.5, water_depth=3.2,
                               water_z=-0.45, mat=gmat)
E.add_water(hfn, half=320.0, water_z=-0.45, mat=E.water_material(), name="bay water")

ROAD = [(78, -8), (52, -12), (34, -16), (18, -21), (0, -22), (-18, -21), (-32, -18)]
E.track_ribbon(ROAD, hfn, width=6.5, lift=0.05, seed=4, name="dirt road")


def road_dist(x, y):
    best = 1e9
    for (x0, y0), (x1, y1) in zip(ROAD[:-1], ROAD[1:]):
        dx, dy = x1 - x0, y1 - y0
        t = max(0.0, min(1.0, ((x - x0) * dx + (y - y0) * dy) / (dx * dx + dy * dy)))
        px, py = x0 + dx * t, y0 + dy * t
        best = min(best, math.hypot(x - px, y - py))
    return best


def near_mech(x, y):
    return abs(x) < 25.0 and abs(y) < 18.0


def thick_tree(x, y, z, h, r, seed):
    """arena_lib tree with a sturdier trunk so distant trees do not read as lollipops."""
    tree(x, y, z, h=h, r=r, seed=seed)
    rod((x, y, z), (x, y, z + h * 0.52), 0.42, M['bark'], seg=9, name="trunk")


# shoreline boulders
for i in range(26):
    t = random.uniform(-1.0, 1.0)
    d = 38.0 + random.uniform(-3.0, 7.0)
    ux, uy = -0.81, 0.59
    px, py = -uy, ux
    x = ux * d + px * t * 46.0
    y = uy * d + py * t * 46.0
    z = hfn(x, y)
    if z > -0.6 and not near_mech(x, y) and road_dist(x, y) > 4.5:
        rock(x, y, z - 0.15, s=random.uniform(0.5, 1.9), seed=i + 40)

# reeds near the shore
reed_mat = L.textured("reeds", (0.085, 0.090, 0.030, 1), (0.210, 0.195, 0.075, 1),
                      scale=2.0, rough=0.9, metal=0.0)
for c in range(16):
    t = random.uniform(-1.0, 1.0)
    d = 40.0 + random.uniform(-1.5, 3.0)
    x = -0.81 * d + 0.59 * t * 44.0
    y = 0.59 * d + 0.81 * t * 44.0
    if near_mech(x, y) or road_dist(x, y) < 4.0:
        continue
    z = hfn(x, y)
    if z < -0.55:
        continue
    for k in range(random.randint(6, 11)):
        rx = x + random.uniform(-1.1, 1.1)
        ry = y + random.uniform(-1.1, 1.1)
        h = random.uniform(1.0, 2.3)
        tilt = (random.uniform(-0.18, 0.18), random.uniform(-0.18, 0.18))
        cyl(rx, ry, hfn(rx, ry) + h / 2.0, 0.045, h, reed_mat, seg=5, name="reed", rot=(tilt[0], tilt[1], 0))

# bushes and trees on the land
for i in range(110):
    a = random.uniform(0, TAU)
    r = random.uniform(30, 250)
    x, y = math.cos(a) * r, math.sin(a) * r
    z = hfn(x, y)
    if z < 0.75 or near_mech(x, y) or road_dist(x, y) < 5.0:
        continue
    if i % 3 == 0:
        bush(x, y, z, s=random.uniform(1.3, 2.8), seed=i, dark=(i % 2 == 0))
    else:
        blob(x + random.uniform(-0.5, 0.5), y + random.uniform(-0.5, 0.5), z + 0.35,
             random.uniform(0.6, 1.3), M['leaf_dark'] if i % 2 else M['leaf'], seed=i, squash=0.7)

for i in range(46):
    a = random.uniform(0, TAU)
    r = random.uniform(58, 255)
    x, y = math.cos(a) * r, math.sin(a) * r
    z = hfn(x, y)
    if z < 1.2 or road_dist(x, y) < 7.0:
        continue
    thick_tree(x, y, z - 0.15, h=random.uniform(7.0, 10.5), r=random.uniform(5.0, 7.2), seed=i + 3)

# foreground scrub and boulders on the camera side of the walker
for i in range(18):
    a = random.uniform(0, TAU)
    r = random.uniform(33, 48)
    x, y = math.cos(a) * r, math.sin(a) * r
    if hfn(x, y) < 0.05 or road_dist(x, y) < 4.5:
        continue
    if i % 2:
        bush(x, y, hfn(x, y) - 0.05, s=random.uniform(0.9, 1.9), seed=i + 60, dark=(i % 4 == 1))
    else:
        rock(x, y, hfn(x, y) - 0.15, s=random.uniform(0.5, 1.2), seed=i + 80)

# a few framing trees behind and beside the walker
for (tx, ty, th, tr, ts) in ((33.0, 24.0, 8.5, 6.2, 71), (38.0, 4.0, 10.0, 6.8, 72),
                             (22.0, 33.0, 9.0, 6.0, 73), (-6.0, 34.0, 8.0, 5.6, 74),
                             (44.0, 30.0, 9.5, 6.4, 75)):
    thick_tree(tx, ty, hfn(tx, ty) - 0.15, th, tr, ts)
for (bx, by, bs, bd) in ((-25.0, -27.0, 1.7, True), (-30.0, -17.0, 1.4, False),
                         (-19.0, -31.0, 1.2, False), (-35.0, -8.0, 1.6, True)):
    if hfn(bx, by) > 0.05 and road_dist(bx, by) > 4.0:
        bush(bx, by, hfn(bx, by) - 0.05, s=bs, seed=int(abs(bx * 7 + by)), dark=bd)

# small field rocks
for i in range(34):
    a = random.uniform(0, TAU)
    r = random.uniform(24, 110)
    x, y = math.cos(a) * r, math.sin(a) * r
    if near_mech(x, y) or road_dist(x, y) < 3.6:
        continue
    z = hfn(x, y)
    if z > 0.1:
        rock(x, y, z - 0.1, s=random.uniform(0.35, 0.95), seed=i + 7)


# ------------------------------------------------------------------ hull
hull_st = [(-20.0, 0, 6.2, 7.0, 11.9),
           (-19.0, 0, 7.6, 6.5, 12.25),
           (-15.0, 0, 8.8, Z_BOT, Z_TOP),
           (-4.0, 0, 9.0, Z_BOT, Z_TOP),
           (8.0, 0, 9.0, Z_BOT, Z_TOP),
           (14.5, 0, 8.6, Z_BOT, Z_TOP),
           (18.2, 0, 7.0, 6.35, 11.9),
           (20.6, 0, 4.0, 6.9, 11.15)]
loft(hull_st, M['armor'], name="hull", bevel=0.07)

# deck plate
chamfer_prism(-2.0, 0, Z_TOP, 33.6, 15.0, 0.24, 1.2, M['armor_light'], name="deck", bevel=0.04)
# deck walkway strip
box(-2.0, 0, Z_DECK, 30.0, 3.0, 0.06, M['armor_dark'], bevel=0.02, name="walkway")

# hull belly keel
chamfer_prism(-2.0, 0, Z_BOT - 0.75, 30.0, 8.4, 0.8, 1.4, M['armor_dark'], name="keel", taper=0.12)

# ---- side armour, doors, seams, bolts, pipes, ladders ----
for sy in (-1, 1):
    # long rub rail
    box(-3.5, sy * 9.06, 8.05, 23.0, 0.22, 0.38, M['armor_dark'], bevel=0.04, name="rub rail")
    # armour plates along the flat side
    for k, (x, mat) in enumerate([(-13.0, M['armor_light']), (-8.2, M['paint']),
                                  (-3.4, M['armor']), (1.4, M['armor_light']),
                                  (6.2, M['armor'])]):
        box(x, sy * 9.10, 9.05, 4.5, 0.26, 2.25, mat, bevel=0.05, name="side plate")
        for bx in (x - 1.85, x + 1.85):
            for bz in (9.35, 11.0):
                bolthead(bx, sy * 9.26, bz, 'y')
        # thin shadow line under each plate
        box(x, sy * 9.22, 8.88, 4.5, 0.08, 0.14, M['armor_dark'], bevel=0.02, name="plate lip")

    # bow quarter plates following the taper
    for (x, ln, w) in ((10.6, 3.6, 9.02), (13.4, 2.2, 8.86), (15.6, 2.2, 8.2)):
        box(x, sy * w, 9.55, ln, 0.22, 2.0, M['armor'], bevel=0.05, name="bow plate")

    # lower skirt plates
    for x in (-12.5, -7.5, -2.5, 2.5, 7.5, 12.0):
        box(x, sy * 8.95, 6.45, 4.2, 0.30, 1.25, M['armor_dark'], rot=0.0, bevel=0.05, name="skirt plate")

    # doors with porthole
    for dx in (-9.0, 4.6):
        box(dx, sy * 9.26, 7.85, 2.5, 0.20, 3.0, M['armor_dark'], bevel=0.05, name="door frame")
        box(dx, sy * 9.36, 7.98, 2.05, 0.14, 2.62, M['armor'], bevel=0.05, name="door")
        cyl(dx, sy * 9.47, 9.55, 0.46, 0.10, M['armor_dark'], seg=18, name="port frame", rot=(math.pi / 2, 0, 0))
        cyl(dx, sy * 9.52, 9.55, 0.32, 0.10, M['glow'], seg=18, name="port light", rot=(math.pi / 2, 0, 0))
        box(dx + 0.15, sy * 9.46, 8.35, 0.12, 0.10, 0.55, M['brass'], bevel=0.02, name="handle")
        for hz in (8.15, 9.15):
            box(dx - 1.02, sy * 9.42, hz, 0.22, 0.12, 0.38, M['brass'], bevel=0.03, name="hinge")

    # vision slits near the bow
    for sx in (-1, 0, 1):
        box(11.0 + sx * 1.15, sy * 9.03, 10.55, 0.72, 0.12, 0.26, M['glow'], bevel=0.02, name="slit")
        box(11.0 + sx * 1.15, sy * 9.07, 10.55, 0.95, 0.08, 0.44, M['armor_dark'], bevel=0.03, name="slit frame")

    # rust streaks
    for rx, rw, rh in ((-14.2, 0.55, 2.6), (-10.6, 0.45, 3.2), (-5.2, 0.6, 2.2), (0.2, 0.5, 2.8),
                       (5.6, 0.45, 2.3), (8.9, 0.55, 2.0)):
        box(rx, sy * 9.055, 7.15, rw, 0.06, rh, M['rust'], bevel=0.01, name="rust")
        box(rx, sy * 9.03, 7.0, rw * 1.6, 0.05, 0.22, M['rust'], bevel=0.01, name="rust lip")

    # pipes along the lower hull
    rod((-14.5, sy * 9.55, 7.45), (5.5, sy * 9.55, 7.45), 0.15, M['brass'], name="pipe")
    rod((-14.5, sy * 9.42, 7.12), (2.0, sy * 9.42, 7.12), 0.10, M['joint'], name="pipe")
    for px in (-13.0, -8.0, -3.0, 2.0, 5.0):
        box(px, sy * 9.42, 7.15, 0.22, 0.34, 0.62, M['armor_dark'], bevel=0.02, name="pipe bracket")

    # bolt rows under the deck edge
    for bx in [(-15.0 + i * 1.55) for i in range(20)]:
        bolthead(bx, sy * 8.7 if bx > 12 else sy * 9.05, 11.55, 'y', r=0.075, h=0.12)

    # top edge rail strip
    box(-2.0, sy * 8.42, 12.18, 31.0, 0.22, 0.28, M['armor_dark'], bevel=0.03, name="gunwale")

# ladders (two per side at different x)
for sy, lx in ((-1, -11.8), (-1, -1.2), (1, -11.8), (1, 8.8)):
    for dx in (-0.42, 0.42):
        rod((lx + dx, sy * 9.42, 6.95), (lx + dx, sy * 9.42, 13.35), 0.07, M['joint'], seg=8, name="ladder rail")
        box(lx + dx, sy * 8.9, 13.3, 0.09, 0.9, 0.1, M['joint'], bevel=0.02, name="ladder hook")
    for k in range(12):
        box(lx, sy * 9.42, 7.35 + k * 0.48, 0.84, 0.07, 0.07, M['joint'], bevel=0.015, name="rung")

# ---- bow: ramp, hinges, lamps, tow hooks ----
box(20.45, 0, 8.45, 0.38, 5.8, 3.3, M['armor_dark'], bevel=0.08, name="bow ramp")
box(20.62, 0, 9.0, 0.16, 4.8, 2.3, M['armor'], bevel=0.05, name="ramp plate")
for sy in (-1, 1):
    cyl(20.55, sy * 1.9, 11.05, 0.22, 1.6, M['joint'], seg=12, name="ramp hinge", rot=(math.pi / 2, 0, 0))
    # headlamp pods on the bow cheeks
    box(18.75, sy * 3.65, 9.15, 1.1, 1.0, 0.9, M['armor_dark'], bevel=0.08, name="lamp housing")
    cyl(19.36, sy * 3.65, 9.6, 0.34, 0.16, M['lamp'], seg=18, name="headlamp", rot=(0, math.pi / 2, 0))
    box(19.5, sy * 3.65, 9.42, 0.12, 0.86, 0.1, M['armor_dark'], bevel=0.02, name="lamp brow")
    # tow hook
    box(19.8, sy * 2.2, 7.25, 0.5, 0.35, 0.5, M['brass'], bevel=0.06, name="tow hook")

# ------------------------------------------------------------------ legs (hexapod)
LEG_XS = (-13.5, 0.0, 13.5)
for lx in LEG_XS:
    for sy in (-1, 1):
        # hull-side hip bracket
        chamfer_prism(lx, sy * 9.25, 6.85, 3.6, 1.1, 3.1, 0.35, M['armor_dark'], name="hip bracket")
        H = Vector((lx, sy * 10.25, 8.35))
        K = Vector((lx, sy * 12.95, 7.55))
        A = Vector((lx, sy * 13.55, 1.15))
        F = Vector((lx, sy * 13.7, 0.0))
        # hip drum + cap + bolts
        cyl(H.x, H.y, H.z, 1.55, 1.35, M['leg'], seg=24, name="hip drum", rot=(math.pi / 2, 0, 0))
        cyl(H.x, sy * 11.0, H.z, 1.68, 0.28, M['armor_dark'], seg=24, name="hip cap", rot=(math.pi / 2, 0, 0))
        cyl(H.x, sy * 11.16, H.z, 0.62, 0.16, M['joint'], seg=18, name="hip boss", rot=(math.pi / 2, 0, 0))
        for k in range(6):
            a = k * TAU / 6 + 0.3
            bolthead(H.x + math.cos(a) * 1.15, sy * 11.18, H.z + math.sin(a) * 1.15, 'y', mat=M['armor_dark'])
        # upper thigh beam + top armour
        beam(H, K, 2.1, 1.85, M['leg'], name="thigh")
        beam((H.x, H.y + sy * 0.2, H.z + 1.05), (K.x, K.y - sy * 0.1, K.z + 1.0), 2.5, 0.38, M['armor'], name="thigh armour")
        # knee drum, caps, guard
        cyl(K.x, K.y, K.z, 1.5, 2.7, M['leg'], seg=24, name="knee drum", rot=(math.pi / 2, 0, 0))
        for sy2 in (-1, 1):
            cyl(K.x, K.y + sy2 * 1.42, K.z, 1.6, 0.3, M['armor_dark'], seg=24, name="knee cap", rot=(math.pi / 2, 0, 0))
            for k in range(5):
                a = k * TAU / 5 + 0.2
                bolthead(K.x + math.cos(a) * 1.1, K.y + sy2 * 1.62, K.z + math.sin(a) * 1.1, 'y')
        chamfer_prism(K.x, K.y + sy * 0.95, K.z + 0.1, 2.4, 0.7, 2.2, 0.35, M['armor'], name="knee guard", taper=0.1)
        # shin (tapered), shin armour, front guard
        tbeam(K, A, 1.9, 1.7, 1.35, 1.2, M['leg'], name="shin")
        tbeam((K.x, K.y + sy * 0.95, K.z - 0.6), (A.x, A.y + sy * 0.7, A.z + 1.3), 2.0, 0.34, 1.4, 0.28,
              M['armor'], name="shin armour")
        tbeam((K.x, K.y - sy * 0.95, K.z - 0.5), (A.x, A.y - sy * 0.72, A.z + 1.2), 1.2, 0.3, 0.8, 0.26,
              M['armor_dark'], name="shin back")
        # hydraulic piston from thigh to shin
        P1 = Vector((lx, sy * 10.85, 9.75))
        P2 = Vector((lx, sy * 13.3, 4.4))
        PM = P1.lerp(P2, 0.55)
        rod(P1, PM, 0.30, M['joint'], name="piston barrel")
        rod(PM, P2, 0.16, M['brass'], name="piston rod")
        cyl(P1.x, P1.y, P1.z, 0.42, 0.5, M['armor_dark'], seg=14, name="piston yoke", rot=(math.pi / 2, 0, 0))
        # second slimmer cable hose down the leg
        rod(Vector((lx + 0.5, sy * 9.8, 9.2)), Vector((lx + 0.5, sy * 12.2, 7.3)), 0.09, M['rubber'], seg=8, name="hose")
        rod(Vector((lx + 0.5, sy * 12.2, 7.3)), Vector((lx + 0.5, sy * 13.1, 4.9)), 0.09, M['rubber'], seg=8, name="hose")
        # ankle
        cyl(A.x, A.y, A.z, 0.85, 2.1, M['joint'], seg=20, name="ankle", rot=(math.pi / 2, 0, 0))
        # foot pad: octagonal base, upper plate, grousers, claws
        chamfer_prism(F.x, F.y, -0.05, 5.6, 5.0, 0.92, 1.0, M['armor_dark'], name="foot pad")
        chamfer_prism(F.x, F.y, 0.85, 4.5, 3.9, 0.5, 0.75, M['armor'], name="foot top")
        for k in range(4):
            for sx2 in (-1, 1):
                box(F.x + sx2 * 1.9, F.y, 0.1 + k * 0.22, 0.35, 4.4, 0.14, M['track'], bevel=0.03, name="grouser")
        for dx in (-1.8, 0.0, 1.8):
            tbeam((F.x + dx, F.y + sy * 2.3, 0.55), (F.x + dx, F.y + sy * 3.75, 0.06),
                  1.15, 0.62, 0.42, 0.20, M['armor_dark'], name="claw")
            bolthead(F.x + dx, F.y + sy * 2.05, 0.9, 'z', mat=M['brass'], r=0.12, h=0.16)
        # heel spur
        tbeam((F.x, F.y - sy * 2.3, 0.5), (F.x, F.y - sy * 3.2, 0.08), 2.2, 0.55, 1.0, 0.2,
              M['armor_dark'], name="heel")
        # rust streak on the shin armour
        box(K.x, K.y + sy * 1.18, K.z - 2.8, 0.5, 0.08, 1.9, M['rust'], bevel=0.01, name="rust")

# ------------------------------------------------------------------ pontoons
PONT_Y = 11.3
pont_st = [(-17.4, PONT_Y, 1.05, 4.55, 6.85),
           (-15.8, PONT_Y, 1.55, 4.15, 7.05),
           (9.5, PONT_Y, 1.55, 4.15, 7.05),
           (14.0, PONT_Y, 1.40, 4.55, 7.15),
           (17.8, PONT_Y, 0.50, 5.65, 7.05)]
for sy in (-1, 1):
    loft([(x, sy * yc, w, z0, z1) for (x, yc, w, z0, z1) in pont_st], M['armor_dark'],
         name="pontoon", bevel=0.06)
    # deck strip on top of the pontoon
    box(-3.5, sy * PONT_Y, 7.05, 26.0, 2.2, 0.16, M['armor'], bevel=0.04, name="pontoon deck")
    # ribs
    for rx in range(-14, 12, 4):
        box(rx, sy * PONT_Y, 7.21, 0.34, 2.35, 0.24, M['armor_dark'], bevel=0.04, name="pontoon rib")
    # cleats
    for cx in (-12.0, -4.0, 4.0, 10.0):
        cyl(cx, sy * (PONT_Y + 0.75), 7.35, 0.16, 0.55, M['brass'], seg=10, name="cleat post")
        cyl(cx, sy * (PONT_Y + 0.75), 7.75, 0.14, 0.9, M['brass'], seg=10, name="cleat bar", rot=(math.pi / 2, 0, 0))
    # hatches
    for hx in (-8.0, 2.0):
        chamfer_prism(hx, sy * PONT_Y, 7.2, 2.2, 1.5, 0.22, 0.3, M['armor_light'], name="pontoon hatch")
        box(hx, sy * (PONT_Y + 0.55), 7.44, 0.5, 0.14, 0.1, M['brass'], bevel=0.02, name="hatch handle")
    # rubber fenders outboard
    for fx in (-11.0, -1.0, 8.0):
        cyl(fx, sy * (PONT_Y + 1.72), 5.4, 0.48, 3.4, M['rubber'], seg=16, name="fender", rot=(0, math.pi / 2, 0))
        for dx in (-1.1, 1.1):
            box(fx + dx, sy * (PONT_Y + 1.45), 6.2, 0.16, 0.55, 0.2, M['armor_dark'], bevel=0.02, name="fender strap")
    # struts to the hull
    for sx in (-14.0, -7.0, 0.0, 7.0, 13.0):
        box(sx, sy * 9.75, 6.35, 1.3, 1.5, 0.7, M['armor_dark'], bevel=0.05, name="pontoon strut")
        box(sx, sy * 9.75, 7.35, 0.5, 1.4, 0.55, M['armor_dark'], rot=0.0, bevel=0.04, name="strut brace")
    # hawser from the stern cleat to the bow cleat along the pontoon
    rod((-12.0, sy * (PONT_Y + 0.75), 7.85), (-4.0, sy * (PONT_Y + 0.75), 7.55), 0.06, M['canvas'], seg=6, name="hawser")

# ------------------------------------------------------------------ stern propellers
for sy in (-1, 1):
    py, pz = sy * 4.7, 5.6
    px = -21.0
    ring_x(px, py, pz, 2.15, 1.72, 1.5, M['armor_dark'], name="prop shroud")
    ring_x(px, py, pz, 1.78, 1.66, 1.6, M['brass'], name="shroud lip")
    # hub
    cyl(px - 0.25, py, pz, 0.46, 1.5, M['joint'], seg=16, name="prop hub", rot=(0, math.pi / 2, 0))
    cyl(px - 1.05, py, pz, 0.16, 0.7, M['brass'], seg=12, name="spinner", rot=(0, math.pi / 2, 0))
    # five blades
    for k in range(5):
        a = k * TAU / 5
        rod((px - 0.1, py + math.cos(a) * 0.45, pz + math.sin(a) * 0.45),
            (px - 0.1, py + math.cos(a) * 1.68, pz + math.sin(a) * 1.68), 0.20, M['brass'], seg=8, name="prop blade")
        rod((px - 0.1, py + math.cos(a) * 1.15, pz + math.sin(a) * 1.15),
            (px - 0.1, py + math.cos(a + 0.22) * 1.42, pz + math.sin(a + 0.22) * 1.42), 0.24, M['joint'], seg=8, name="blade cuff")
    # struts holding the shroud
    for k in range(4):
        a = k * TAU / 4 + math.pi / 4
        rod((px, py + math.cos(a) * 1.9, pz + math.sin(a) * 1.9),
            (px, py + math.cos(a) * 2.6, pz + math.sin(a) * 2.6), 0.11, M['leg'], seg=8, name="shroud strut")
    rod((px, py, pz + 2.5), (px, py, pz + 3.4), 0.22, M['armor_dark'], seg=12, name="prop mounting")
    # rudder plate behind the prop
    box(-22.2, py, pz - 1.9, 0.85, 0.22, 3.8, M['armor'], bevel=0.06, name="rudder")

# ------------------------------------------------------------------ deck: tower, bays, cargo, crane
# command tower (forward-centre)
TX, TY = 7.5, 0.0
chamfer_prism(TX, TY, Z_DECK, 8.6, 7.8, 1.0, 1.0, M['armor_dark'], name="tower plinth", taper=0.04)
chamfer_prism(TX, TY, Z_DECK + 1.0, 7.4, 6.6, 4.5, 1.0, M['armor'], name="tower")
# window band with mullions
for sy in (-1, 1):
    box(TX, TY + sy * 3.26, Z_DECK + 3.55, 5.6, 0.14, 0.95, M['glow'], bevel=0.03, name="tower window")
    box(TX, TY + sy * 3.32, Z_DECK + 3.42, 6.3, 0.12, 0.2, M['armor_dark'], bevel=0.03, name="window sill")
    box(TX, TY + sy * 3.32, Z_DECK + 4.42, 6.3, 0.12, 0.2, M['armor_dark'], bevel=0.03, name="window head")
    for mx in (-2.3, -0.75, 0.75, 2.3):
        box(TX + mx, TY + sy * 3.34, Z_DECK + 3.52, 0.16, 0.16, 1.15, M['armor_dark'], bevel=0.03, name="mullion")
box(TX + 3.66, TY, Z_DECK + 3.55, 0.14, 5.2, 0.95, M['glow'], bevel=0.03, name="tower window f")
box(TX + 3.72, TY, Z_DECK + 3.42, 0.12, 5.9, 0.2, M['armor_dark'], bevel=0.03, name="window sill f")
box(TX + 3.72, TY, Z_DECK + 4.42, 0.12, 5.9, 0.2, M['armor_dark'], bevel=0.03, name="window head f")
for my in (-2.0, -0.7, 0.7, 2.0):
    box(TX + 3.74, TY + my, Z_DECK + 3.52, 0.16, 0.16, 1.15, M['armor_dark'], bevel=0.03, name="mullion f")
# rear tower door
box(TX - 3.72, TY, Z_DECK + 1.15, 0.16, 1.7, 2.6, M['armor_dark'], bevel=0.05, name="tower door frame")
box(TX - 3.80, TY, Z_DECK + 1.25, 0.14, 1.4, 2.3, M['armor_light'], bevel=0.04, name="tower door")
box(TX - 3.88, TY + 0.5, Z_DECK + 1.9, 0.1, 0.14, 0.5, M['brass'], bevel=0.02, name="tower handle")
# tower roof + upper bridge
chamfer_prism(TX, TY, Z_DECK + 5.5, 8.3, 7.5, 0.55, 1.2, M['armor_light'], name="tower roof", taper=0.06)
chamfer_prism(TX + 0.6, TY, Z_DECK + 6.05, 4.6, 3.8, 1.7, 0.8, M['armor'], name="bridge", taper=0.04)
for sy in (-1, 1):
    box(TX + 0.6, TY + sy * 1.94, Z_DECK + 6.95, 3.2, 0.12, 0.55, M['glass'], bevel=0.02, name="bridge glass")
    box(TX + 0.6, TY + sy * 2.02, Z_DECK + 6.95, 0.14, 0.12, 0.8, M['armor_dark'], bevel=0.02, name="bridge mullion")
box(TX + 2.95, TY, Z_DECK + 6.95, 0.12, 2.8, 0.55, M['glass'], bevel=0.02, name="bridge glass f")
chamfer_prism(TX + 0.6, TY, Z_DECK + 7.75, 5.1, 4.3, 0.3, 0.9, M['armor_light'], name="bridge roof", taper=0.08)
# mast, dish, beacon, floodlights
MB = Z_DECK + 8.05
column(TX - 1.2, 0, MB, 4.8, r=0.13, mat=M['joint'])
for i, (h, ln) in enumerate(((MB + 3.6, 2.2), (MB + 2.9, 1.7), (MB + 2.2, 1.2))):
    box(TX - 1.2, 0, h, 0.09, ln, 0.09, M['joint'], bevel=0.02, name="yard")
box(TX - 1.2, 0.9, MB + 3.74, 0.12, 0.36, 0.36, M['glow'], bevel=0.05, name="beacon")
# radar dish on the roof
rod((TX + 1.9, -1.4, Z_DECK + 8.05), (TX + 1.9, -1.4, Z_DECK + 8.9), 0.12, M['armor_dark'], seg=8, name="dish post")
dish = cyl(TX + 1.9, -1.4, Z_DECK + 9.25, 0.95, 0.26, M['armor_light'], seg=24, name="radar dish", rot=(0.9, 0.3, 0))
cyl(TX + 1.9, -1.4, Z_DECK + 9.6, 0.09, 0.7, M['brass'], seg=8, name="dish feed", rot=(0.9, 0.3, 0))
# floodlights at the tower front corners
for sy in (-1, 1):
    rod((TX + 3.3, sy * 2.8, Z_DECK + 5.8), (TX + 3.3, sy * 2.8, Z_DECK + 6.5), 0.09, M['armor_dark'], seg=8, name="lamp post")
    cyl(TX + 3.4, sy * 2.8, Z_DECK + 6.6, 0.36, 0.5, M['armor_dark'], seg=14, name="searchlight", rot=(0, math.pi / 2, 0))
    cyl(TX + 3.68, sy * 2.8, Z_DECK + 6.6, 0.29, 0.1, M['lamp'], seg=14, name="searchlight lens", rot=(0, math.pi / 2, 0))

# deck bays (cargo modules) along the rear deck
for sy in (-1, 1):
    for bx in (-15.0, -8.8):
        by = sy * 4.55
        chamfer_prism(bx, by, Z_DECK, 5.4, 3.5, 3.25, 0.45, M['crate'], name="bay module")
        # ribbed sides
        for rb in range(-2, 3):
            box(bx + rb * 0.95, by + sy * 1.76, Z_DECK + 0.35, 0.22, 0.16, 2.6, M['armor_dark'], bevel=0.03, name="bay rib")
        # roof cap + roof vent
        chamfer_prism(bx, by, Z_DECK + 3.25, 5.6, 3.7, 0.22, 0.5, M['armor_light'], name="bay roof")
        box(bx + 1.2, by, Z_DECK + 3.47, 1.5, 1.2, 0.3, M['armor_dark'], bevel=0.05, name="roof vent")
        for vk in range(4):
            box(bx + 1.2, by - 0.48 + vk * 0.32, Z_DECK + 3.77, 1.3, 0.1, 0.08, M['iron'], bevel=0.02, name="vent louver")
        # outward door with frame, window, handle
        box(bx - 0.6, by + sy * 1.85, Z_DECK + 0.25, 1.9, 0.14, 2.6, M['armor_dark'], bevel=0.04, name="bay door frame")
        box(bx - 0.6, by + sy * 1.94, Z_DECK + 0.35, 1.55, 0.12, 2.3, M['crate'], bevel=0.04, name="bay door")
        box(bx - 0.6, by + sy * 2.02, Z_DECK + 1.9, 0.8, 0.1, 0.55, M['glow'], bevel=0.03, name="bay window")
        box(bx + 0.05, by + sy * 2.02, Z_DECK + 1.2, 0.12, 0.1, 0.4, M['brass'], bevel=0.02, name="latch")
        # door hinge
        for hz in (0.6, 1.35, 2.1):
            box(bx + 0.32, by + sy * 1.98, Z_DECK + hz, 0.14, 0.14, 0.34, M['brass'], bevel=0.03, name="hinge")
        # rust streak under the bay corner
        box(bx - 2.3, by + sy * 1.66, Z_DECK - 0.05, 0.4, 0.08, 3.0, M['rust'], bevel=0.01, name="rust")

# central deck cargo between the bays
tank_y = 0.0
for tx in (-13.5, -9.5):
    cyl(tx, 0.0, Z_DECK + 1.35, 0.85, 3.6, M['crate'], seg=20, name="fuel tank", rot=(0, math.pi / 2, 0))
    cyl(tx, 0.0, Z_DECK + 2.2, 0.28, 0.3, M['brass'], seg=12, name="tank cap")
    for crad in (-1.4, 1.4):
        box(tx + crad, 0.0, Z_DECK, 0.36, 2.1, 0.55, M['armor_dark'], bevel=0.04, name="tank cradle")
    for band in (-1.2, 0.0, 1.2):
        cyl(tx + band, 0.0, Z_DECK + 1.35, 0.9, 0.16, M['armor_dark'], seg=20, name="tank band", rot=(0, math.pi / 2, 0))
for (cx, cy, s) in ((-6.4, -0.9, 1.25), (-6.2, 0.7, 1.0), (-4.6, 0.0, 0.9)):
    crate(cx, cy, Z_DECK, s=s, rot=0.15, mat=M['crate'])
    box(cx, cy, Z_DECK + s + 0.02, s + 0.06, s + 0.06, 0.07, M['wood_dark'], bevel=0.02, name="crate lid")
for (bx, by) in ((-2.9, -0.85), (-2.9, 0.1), (-2.7, 1.0)):
    barrel(bx, by, Z_DECK, r=0.36, h=0.98, mat=M['crate'])
# tarpaulin-covered load
blob(-0.4, 0.0, Z_DECK + 0.55, 1.0, M['canvas'], seed=5, squash=0.62, amp=0.3)
box(-0.4, 0.0, Z_DECK, 2.1, 1.9, 0.3, M['canvas'], bevel=0.08, name="tarp base")

# crane aft of the tower
CX, CY = 2.0, 0.0
chamfer_prism(CX, CY, Z_DECK, 2.4, 2.4, 0.55, 0.45, M['armor_dark'], name="crane base", taper=0.1)
cyl(CX, CY, Z_DECK + 1.35, 0.95, 1.6, M['joint'], seg=20, name="crane turret")
chamfer_prism(CX - 0.3, CY, Z_DECK + 2.15, 1.5, 1.6, 1.5, 0.3, M['armor'], name="crane cab")
box(CX + 0.48, CY, Z_DECK + 2.75, 0.12, 1.1, 0.6, M['glass'], bevel=0.03, name="crane window")
# boom (angled aft and up)
B0 = Vector((CX - 0.8, CY, Z_DECK + 3.2))
B1 = Vector((CX - 8.2, CY, Z_DECK + 7.3))
tbeam(B0, B1, 0.75, 0.9, 0.45, 0.55, M['armor_light'], name="crane boom")
tbeam(B0 + Vector((0, 0, 0.62)), B1 + Vector((0, 0, 0.4)), 0.32, 0.26, 0.24, 0.2, M['armor_dark'], name="boom piston")
rod(B0 + Vector((0, 0.6, 0.1)), B0.lerp(B1, 0.55) + Vector((0, 0.6, 0.3)), 0.08, M['brass'], seg=8, name="boom strut")
# cable and hook block
rod(B1 - Vector((0, 0, 0.2)), B1 - Vector((0, 0, 5.4)), 0.055, M['track'], seg=6, name="crane cable")
chamfer_prism(B1.x, B1.y, B1.z - 6.1, 0.55, 0.55, 0.75, 0.12, M['paint'], name="hook block")
cyl(B1.x, B1.y, B1.z - 6.5, 0.24, 0.3, M['joint'], seg=12, name="hook sheave", rot=(math.pi / 2, 0, 0))

# exhaust stacks and vents behind the tower
for sy in (-1, 1):
    ex, ey = 1.6, sy * 3.1
    cyl(ex, ey, Z_DECK + 2.1, 0.42, 4.2, M['armor_dark'], seg=18, name="exhaust stack")
    cyl(ex, ey, Z_DECK + 4.35, 0.5, 0.45, M['rust'], seg=18, name="exhaust tip")
    cyl(ex, ey, Z_DECK + 4.7, 0.43, 0.22, M['armor_dark'], seg=18, name="exhaust cap")
    chamfer_prism(ex, ey, Z_DECK, 1.3, 1.3, 0.35, 0.3, M['armor'], name="exhaust base")
    box(ex - 0.6, ey, Z_DECK + 2.6, 0.35, 0.35, 2.2, M['rust'], bevel=0.02, name="stack rust")
# mushroom vents on deck
for (vx, vy) in ((11.5, 3.0), (11.5, -3.0), (-17.6, 2.5), (-17.6, -2.5), (3.8, 6.3), (3.8, -6.3)):
    cyl(vx, vy, Z_DECK + 0.55, 0.38, 1.1, M['armor_dark'], seg=14, name="vent stem")
    cyl(vx, vy, Z_DECK + 1.2, 0.58, 0.24, M['armor_light'], seg=14, name="vent cap")

# deck railings around the perimeter (with a gap at the bow ramp)
def railing(x0, y0, x1, y1, z0=Z_DECK, h=1.15, posts=None):
    dx, dy = x1 - x0, y1 - y0
    ln = math.hypot(dx, dy)
    a = math.atan2(dy, dx)
    n = posts or max(2, int(round(ln / 2.2)) + 1)
    for i in range(n):
        t = i / (n - 1)
        px, py = x0 + dx * t, y0 + dy * t
        box(px, py, z0, 0.10, 0.10, h, M['armor_dark'], bevel=0.02, name="rail post")
    box((x0 + x1) / 2, (y0 + y1) / 2, z0 + h - 0.1, ln, 0.08, 0.08, M['joint'], rot=a, bevel=0.02, name="rail top")
    box((x0 + x1) / 2, (y0 + y1) / 2, z0 + h * 0.52, ln, 0.06, 0.06, M['armor_dark'], rot=a, bevel=0.02, name="rail mid")

railing(-18.1, 7.15, 13.6, 7.15)
railing(-18.1, -7.15, 13.6, -7.15)
railing(14.0, 7.0, 15.9, 3.6)
railing(14.0, -7.0, 15.9, -3.6)
railing(-18.1, 7.15, -18.1, -7.15, posts=8)
# pipes running along the deck edge
for sy in (-1, 1):
    rod((-16.0, sy * 6.9, Z_DECK + 0.25), (5.0, sy * 6.9, Z_DECK + 0.25), 0.13, M['brass'], seg=8, name="deck pipe")
    # stacked stanchion boxes / lockers along the deck edge
    for lx in (-17.0, -4.6, 10.2):
        chamfer_prism(lx, sy * 6.4, Z_DECK, 2.2, 1.1, 1.25, 0.25, M['armor_dark'], name="deck locker")
        box(lx, sy * 6.98, Z_DECK + 0.55, 0.12, 0.1, 0.45, M['brass'], bevel=0.02, name="locker latch")

# railing ladders down from deck to pontoons
for sy in (-1, 1):
    for lx in (-6.0, 6.0):
        for dx in (-0.3, 0.3):
            rod((lx + dx, sy * 7.25, 7.2), (lx + dx, sy * 7.25, 13.1), 0.055, M['joint'], seg=6, name="deck ladder rail")
        for k in range(9):
            box(lx, sy * 7.25, 7.6 + k * 0.58, 0.6, 0.06, 0.06, M['joint'], bevel=0.015, name="deck rung")

# ------------------------------------------------------------------ sky + cameras + render
E.setup_sky(elev=12.0, az=110.0, sun_energy=10.0, sun_color=(1.0, 0.66, 0.40),
            sky_strength=0.15, fill_energy=650.0, fill_color=(0.44, 0.60, 0.95),
            fill_loc=(-55, -50, 42), rim_energy=420.0, rim_color=(1.0, 0.62, 0.34),
            rim_loc=(-30, 60, 30), rim_target=(0, 0, 10), exposure=-0.15,
            look='AgX - Medium High Contrast')

E.make_cam("cam_hero", (-44.0, -60.0, 13.5), (0.0, 0.0, 9.6), lens=42.0)
E.make_cam("cam_side", (2.0, -82.0, 13.0), (0.0, 0.0, 10.2), lens=48.0)
E.make_cam("cam_front", (55.0, -12.0, 11.0), (1.5, 0.0, 9.6), lens=46.0)
plan = E.make_cam("cam_plan", (0, 0, 140), (0, 0, 0), lens=50.0, ortho=56.0)
plan.constraints.clear()
plan.rotation_euler = (0, 0, 0)
vtt = E.make_cam("cam_vtt", (0, 0, 140), (0, 0, 0), lens=50.0, ortho=48.0)
vtt.constraints.clear()
vtt.rotation_euler = (0, 0, 0)
scene.camera = bpy.data.objects["cam_hero"]

E.setup_render(samples=56, size=1500, exposure=-0.15, threshold=0.025)

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "walker-diorama.blend"))
print("SCENE_DONE objects=%d" % len(bpy.data.objects))
