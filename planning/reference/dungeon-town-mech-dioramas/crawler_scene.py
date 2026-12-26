"""Union Crawler (Salvage Union): a walking settlement mech diorama.
    blender -b -P crawler_scene.py
Writes files/crawler-diorama.blend
"""
import bpy, bmesh, math, random, os, sys, contextlib
from mathutils import Vector, Matrix, Euler
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import arena_lib as L
import mech_env as E
from arena_lib import M, TAU, crate, barrel, rock, bush, tree

D = math.radians
random.seed(11)
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "files")
os.makedirs(OUT, exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)
L.build_materials()
scene = bpy.context.scene
scene.unit_settings.system = 'METRIC'

# ---------------------------------------------------------------- materials
def TM(name, c1, c2, **kw):
    return L.textured(name, c1, c2, **kw)

M['steel'] = TM("crawler steel", (0.050, 0.058, 0.068, 1), (0.175, 0.198, 0.225, 1),
                scale=2.0, rough=0.50, metal=0.72, bump=0.35, bump_scale=24.0, bump_dist=0.02)
M['steel_light'] = TM("crawler light steel", (0.085, 0.098, 0.112, 1), (0.235, 0.258, 0.285, 1),
                      scale=2.4, rough=0.42, metal=0.78, bump=0.30, bump_scale=26.0, bump_dist=0.015)
M['dark'] = TM("crawler dark steel", (0.022, 0.024, 0.027, 1), (0.085, 0.092, 0.102, 1),
               scale=3.0, rough=0.58, metal=0.70, bump=0.45, bump_scale=30.0, bump_dist=0.02)
M['armor'] = TM("ochre armor", (0.140, 0.095, 0.035, 1), (0.370, 0.265, 0.095, 1),
                scale=1.6, rough=0.62, metal=0.35, bump=0.50, bump_scale=22.0, bump_dist=0.025)
M['armor_red'] = TM("oxide red armor", (0.150, 0.042, 0.022, 1), (0.350, 0.105, 0.050, 1),
                    scale=1.6, rough=0.66, metal=0.30, bump=0.50, bump_scale=22.0, bump_dist=0.025)
M['armor_blue'] = TM("faded blue armor", (0.038, 0.068, 0.092, 1), (0.105, 0.170, 0.210, 1),
                     scale=1.6, rough=0.58, metal=0.42, bump=0.45, bump_scale=22.0, bump_dist=0.025)
M['armor_green'] = TM("olive armor", (0.055, 0.078, 0.032, 1), (0.170, 0.205, 0.085, 1),
                      scale=1.6, rough=0.60, metal=0.35, bump=0.50, bump_scale=22.0, bump_dist=0.025)
M['chrome'] = TM("piston chrome", (0.360, 0.380, 0.400, 1), (0.640, 0.660, 0.680, 1),
                 scale=6.0, rough=0.16, metal=1.0, bump=0.06, bump_scale=40.0)
M['rust'] = TM("rust streak", (0.120, 0.048, 0.020, 1), (0.290, 0.130, 0.050, 1),
               scale=2.2, rough=0.92, metal=0.25, bump=0.75, bump_scale=18.0, bump_dist=0.02)
M['rubber'] = TM("rubber tread", (0.014, 0.014, 0.016, 1), (0.052, 0.052, 0.056, 1),
                 scale=5.0, rough=0.88, metal=0.0, bump=0.75, bump_scale=36.0)
M['brass'] = TM("brass fittings", (0.240, 0.140, 0.040, 1), (0.520, 0.350, 0.120, 1),
                scale=4.0, rough=0.32, metal=0.90, bump=0.25, bump_scale=30.0)
M['hazard'] = TM("hazard paint", (0.380, 0.220, 0.030, 1), (0.640, 0.410, 0.070, 1),
                 scale=2.0, rough=0.60, metal=0.20, bump=0.4, bump_scale=24.0)
M['canvas'] = TM("canvas tarp", (0.105, 0.088, 0.062, 1), (0.230, 0.200, 0.150, 1),
                 scale=2.2, rough=0.95, metal=0.0, bump=0.6, bump_scale=40.0)
M['window'] = TM("lit window", (0.180, 0.085, 0.030, 1), (0.300, 0.150, 0.050, 1),
                 scale=2.0, rough=0.25, metal=0.0, emissive=(1.0, 0.56, 0.22), emit=4.2)
M['window_cool'] = TM("cool lamp", (0.120, 0.160, 0.200, 1), (0.240, 0.300, 0.360, 1),
                      scale=2.0, rough=0.2, metal=0.0, emissive=(0.62, 0.82, 1.0), emit=6.0)
M['beacon'] = TM("red beacon", (0.400, 0.050, 0.030, 1), (0.700, 0.100, 0.060, 1),
                 scale=2.0, rough=0.3, emissive=(1.0, 0.10, 0.04), emit=9.0)
M['glass'] = TM("dark glass", (0.010, 0.020, 0.032, 1), (0.030, 0.055, 0.080, 1),
                scale=2.0, rough=0.06, metal=0.0, transmission=0.4, ior=1.5, bump=0.02)
M['boulder'] = TM("wasteland boulder", (0.085, 0.075, 0.062, 1), (0.210, 0.185, 0.150, 1),
                  scale=1.1, rough=0.93, metal=0.0, bump=0.8, bump_scale=14.0, bump_dist=0.05)
M['scrub'] = TM("dry scrub", (0.060, 0.055, 0.022, 1), (0.170, 0.145, 0.060, 1),
                scale=3.0, rough=0.95, metal=0.0, bump=0.85, bump_scale=30.0, bump_dist=0.04)

# ---------------------------------------------------------------- mesh helpers
_cur_parent = [None]


@contextlib.contextmanager
def at(parent):
    old = _cur_parent[0]
    _cur_parent[0] = parent
    yield parent
    _cur_parent[0] = old


def group(name, loc=(0, 0, 0), rot=(0, 0, 0)):
    e = bpy.data.objects.new(name, None)
    scene.collection.objects.link(e)
    e.location = loc
    e.rotation_euler = rot
    if _cur_parent[0] is not None:
        e.parent = _cur_parent[0]
    return e


def add_mesh(bm, name, mat, loc=(0, 0, 0), rot=(0, 0, 0), bevel=0.04, seg=2):
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    ob = bpy.data.objects.new(name, me)
    scene.collection.objects.link(ob)
    me.materials.append(mat)
    ob.location = loc
    ob.rotation_euler = rot
    if bevel and bevel > 0:
        md = ob.modifiers.new("bevel", 'BEVEL')
        md.width = bevel
        md.segments = seg
        md.limit_method = 'ANGLE'
        md.angle_limit = math.radians(32)
    if _cur_parent[0] is not None:
        ob.parent = _cur_parent[0]
    return ob


def box(name, loc, size, mat, rot=(0, 0, 0), bevel=0.05, seg=2):
    """Box centred at loc with size (sx, sy, sz), Euler rot."""
    bm = L.bm_new()
    L.bm_box(bm, 0, 0, -size[2] / 2.0, size[0], size[1], size[2])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add_mesh(bm, name, mat, loc, rot, bevel, seg)


def cyl(name, loc, r, h, mat, rot=(0, 0, 0), seg=24, r2=None, bevel=0.04, smooth=True):
    """Cylinder centred at loc, axis along local Z, radius r (local -Z end) to r2 (top)."""
    bm = L.bm_new()
    r2 = r if r2 is None else r2
    bot, top = [], []
    for i in range(seg):
        a = i * TAU / seg
        bot.append(bm.verts.new((math.cos(a) * r, math.sin(a) * r, -h / 2.0)))
        top.append(bm.verts.new((math.cos(a) * r2, math.sin(a) * r2, h / 2.0)))
    for i in range(seg):
        j = (i + 1) % seg
        f = bm.faces.new((bot[i], bot[j], top[j], top[i]))
        f.smooth = smooth
    bm.faces.new(list(reversed(bot)))
    bm.faces.new(top)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add_mesh(bm, name, mat, loc, rot, bevel, 1)


def rod(name, p0, p1, r, mat, seg=14, r2=None, bevel=0.02):
    """Cylinder between two points."""
    p0, p1 = Vector(p0), Vector(p1)
    dv = p1 - p0
    ln = dv.length
    if ln < 1e-5:
        return None
    rot = dv.to_track_quat('Z', 'Y').to_euler()
    return cyl(name, (p0 + p1) / 2.0, r, ln, mat, rot=rot, seg=seg, r2=r2, bevel=bevel)


def beam(name, p0, p1, w, d, mat, bevel=0.05):
    """Rectangular beam from p0 to p1: w x d cross-section, length along the segment."""
    p0, p1 = Vector(p0), Vector(p1)
    dv = p1 - p0
    ln = dv.length
    if ln < 1e-5:
        return None
    rot = dv.to_track_quat('Z', 'Y').to_euler()
    return box(name, (p0 + p1) / 2.0, (w, d, ln), mat, rot=rot, bevel=bevel)


def loft_x(name, stations, mat, bevel=0.08):
    """Loft closed cross-sections along X. stations: [(x, [(y, z), ...]), ...]."""
    bm = L.bm_new()
    rings = []
    for x, pts in stations:
        rings.append([bm.verts.new((x, y, z)) for y, z in pts])
    n = len(rings[0])
    for a, b in zip(rings[:-1], rings[1:]):
        for i in range(n):
            j = (i + 1) % n
            bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add_mesh(bm, name, mat, bevel=bevel)


def prism(name, profile, extrude, mat, loc=(0, 0, 0), rot=(0, 0, 0), axis='y', bevel=0.05):
    """Extruded 2D profile centred on its origin. axis='y': profile (x, z);
    axis='x': profile (y, z); axis='z': profile (x, y)."""
    bm = L.bm_new()
    e = extrude / 2.0
    if axis == 'y':
        a = [bm.verts.new((u, -e, v)) for u, v in profile]
        b = [bm.verts.new((u, e, v)) for u, v in profile]
    elif axis == 'x':
        a = [bm.verts.new((-e, u, v)) for u, v in profile]
        b = [bm.verts.new((e, u, v)) for u, v in profile]
    else:
        a = [bm.verts.new((u, v, -e)) for u, v in profile]
        b = [bm.verts.new((u, v, e)) for u, v in profile]
    n = len(profile)
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(list(reversed(a)))
    bm.faces.new(b)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add_mesh(bm, name, mat, loc, rot, bevel)


def bolts_line(name, p0, p1, n, normal=(0, 1, 0), r=0.09, h=0.14, mat=None):
    """Row of hex bolt heads along p0..p1, protruding along normal."""
    p0, p1 = Vector(p0), Vector(p1)
    nrm = Vector(normal).normalized()
    mt = nrm.to_track_quat('Z', 'Y').to_matrix().to_4x4()
    bm = L.bm_new()
    for i in range(n):
        t = i / (n - 1) if n > 1 else 0.5
        m = Matrix.Translation(p0.lerp(p1, t)) @ mt
        bmesh.ops.create_cone(bm, cap_ends=True, segments=6, radius1=r, radius2=r * 0.82,
                              depth=h, matrix=m)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add_mesh(bm, name, mat or M['dark'], bevel=0.0)


def bolt_ring(name, loc, axis, R, count, r=0.10, h=0.16, mat=None, phase=0.0):
    """Ring of hex bolt heads around a local axis ('x', 'y' or 'z')."""
    rm = Matrix.Identity(4)
    if axis == 'x':
        rm = Matrix.Rotation(math.pi / 2.0, 4, 'Y')
    elif axis == 'y':
        rm = Matrix.Rotation(math.pi / 2.0, 4, 'X')
    bm = L.bm_new()
    for i in range(count):
        a = phase + i * TAU / count
        if axis == 'z':
            m = Matrix.Translation(Vector((math.cos(a) * R, math.sin(a) * R, 0)))
        elif axis == 'x':
            m = Matrix.Translation(Vector((0, math.cos(a) * R, math.sin(a) * R))) @ rm
        else:
            m = Matrix.Translation(Vector((math.cos(a) * R, 0, math.sin(a) * R))) @ rm
        bmesh.ops.create_cone(bm, cap_ends=True, segments=6, radius1=r, radius2=r * 0.82,
                              depth=h, matrix=m)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add_mesh(bm, name, mat or M['dark'], loc, bevel=0.0)


def tube(name, pts, r, mat, seg=10, joints=True):
    """Single mesh made of cylinder segments and sphere joints (hoses, cables)."""
    bm = L.bm_new()
    P = [Vector(p) for p in pts]
    for p0, p1 in zip(P[:-1], P[1:]):
        dv = p1 - p0
        ln = dv.length
        if ln < 1e-5:
            continue
        m = Matrix.Translation((p0 + p1) / 2.0) @ dv.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r, depth=ln, matrix=m)
    if joints:
        for p in P:
            bmesh.ops.create_icosphere(bm, subdivisions=1, radius=r * 1.06, matrix=Matrix.Translation(p))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = add_mesh(bm, name, mat, bevel=0.0)
    for p in ob.data.polygons:
        p.use_smooth = True
    return ob


def louver(name, loc, w, h, n, mat, rot=(0, 0, 0), depth=0.14, tilt=0.6):
    """Stack of tilted slats in the local XZ plane (facing local +/-Y)."""
    bm = L.bm_new()
    sh = h / n * 0.72
    for i in range(n):
        z = (i + 0.5) / n * h - h / 2.0
        m = (Matrix.Translation(Vector((0, 0, z))) @ Matrix.Rotation(-tilt, 4, 'X')
             @ Matrix.Diagonal(Vector((w, depth, sh, 1.0))))
        bmesh.ops.create_cube(bm, size=1.0, matrix=m)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return add_mesh(bm, name, mat, loc, rot, bevel=0.012, seg=1)


def railing(name, pts, z, h=1.15, mat=None, gap=2.3):
    mat = mat or M['dark']
    for (x0, y0), (x1, y1) in zip(pts[:-1], pts[1:]):
        ln = math.hypot(x1 - x0, y1 - y0)
        if ln < 0.05:
            continue
        n = max(1, int(round(ln / gap)))
        ang = math.atan2(y1 - y0, x1 - x0)
        box(name + " rail", ((x0 + x1) / 2, (y0 + y1) / 2, z + h), (ln + 0.08, 0.10, 0.10), mat,
            rot=(0, 0, ang), bevel=0.02)
        box(name + " rail", ((x0 + x1) / 2, (y0 + y1) / 2, z + h * 0.55), (ln + 0.06, 0.06, 0.06), mat,
            rot=(0, 0, ang), bevel=0.015)
        for i in range(n + 1):
            t = i / n
            box(name + " post", (x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, z + h / 2.0),
                (0.10, 0.10, h), mat, bevel=0.02)


def ladder(name, p0, p1, width, mat=None, rung=0.45, side_dir=(0, 1, 0)):
    mat = mat or M['dark']
    p0, p1 = Vector(p0), Vector(p1)
    dv = p1 - p0
    ln = dv.length
    side = Vector(side_dir).normalized() * (width / 2.0)
    for s in (-1, 1):
        beam(name + " stile", p0 + side * s, p1 + side * s, 0.10, 0.09, mat, bevel=0.02)
    n = max(1, int(ln / rung))
    for i in range(1, n):
        c = p0 + dv * (i / n)
        beam(name + " rung", c - side, c + side, 0.07, 0.07, mat, bevel=0.015)


# ---------------------------------------------------------------- terrain
gmat = E.ground_material(name="wasteland ground", sand=(0.330, 0.255, 0.155),
                         earth=(0.185, 0.138, 0.078), grass=(0.085, 0.075, 0.034),
                         rock=(0.115, 0.098, 0.080), water_z=-0.45, sand_h=0.65)
terrain, hfn = E.build_terrain(name="terrain", half=330.0, res=240, seed=5, flat_r=34.0,
                               hill_start=58.0, hill_h=28.0, hill_scale=0.018, bump=0.09,
                               water=(-0.82, -0.57), water_dist=50.0, water_depth=3.4,
                               water_z=-0.45, mat=gmat)
E.add_water(hfn, half=330.0, water_z=-0.45, mat=E.water_material())

# dirt track leading across the land side
E.track_ribbon([(96, 80), (64, 55), (42, 31), (32, 12), (27, 2)], hfn, width=7.5, lift=0.05, seed=2)

# boulders along the shore and across the desert
random.seed(101)
shore_c, shore_p = (-0.82 * 49.0, -0.57 * 49.0), (0.57, -0.82)
for i in range(12):
    t = random.uniform(-55, 55)
    x = shore_c[0] + shore_p[0] * t + random.uniform(-4, 4)
    y = shore_c[1] + shore_p[1] * t + random.uniform(-4, 4)
    rock(x, y, hfn(x, y), s=random.uniform(0.7, 1.9), mat=M['boulder'], seed=i + 20)
for i in range(36):
    a = random.uniform(0, TAU)
    r = random.uniform(38, 170)
    x, y = math.cos(a) * r, math.sin(a) * r
    rock(x, y, hfn(x, y), s=random.uniform(0.5, 2.3), mat=M['boulder'], seed=i + 40)
# dry scrub clumps
random.seed(107)
for i in range(80):
    a = random.uniform(0, TAU)
    r = random.uniform(36, 155)
    x, y = math.cos(a) * r, math.sin(a) * r
    z = hfn(x, y)
    if z < -0.1:
        continue
    s = random.uniform(0.5, 1.4)
    for k in range(random.randint(2, 4)):
        ox, oy = random.uniform(-0.5, 0.5) * s, random.uniform(-0.5, 0.5) * s
        L.blob(x + ox, y + oy, z + 0.28 * s, 0.42 * s, M['scrub'], seed=i * 7 + k, squash=0.62)
# sparse windswept trees on the far hills
random.seed(113)
placed = 0
for i in range(60):
    if placed >= 12:
        break
    a = random.uniform(0, TAU)
    r = random.uniform(78, 230)
    x, y = math.cos(a) * r, math.sin(a) * r
    z = hfn(x, y)
    if z > 1.6:
        tree(x, y, z, h=random.uniform(8.0, 13.0), r=random.uniform(3.0, 4.6), seed=i + 5)
        placed += 1
# pebbles and dry scrub right on the pad edge, clear of the hull and feet
random.seed(131)
for i in range(60):
    a = random.uniform(0, TAU)
    r = random.uniform(29, 46)
    x, y = math.cos(a) * r, math.sin(a) * r
    if abs(x) < 31 and abs(y) < 21:
        continue
    if i % 3 == 0:
        rock(x, y, hfn(x, y), s=random.uniform(0.25, 0.7), mat=M['boulder'], seed=i + 90)
    else:
        s = random.uniform(0.35, 0.85)
        for k in range(3):
            L.blob(x + random.uniform(-0.4, 0.4) * s, y + random.uniform(-0.4, 0.4) * s,
                   hfn(x, y) + 0.22 * s, 0.36 * s, M['scrub'], seed=i * 5 + k, squash=0.62)
# driftwood and scrap by the shore
for i, (dx, dy, ang, ln) in enumerate([(-33, -22, 0.4, 5.5), (-37, -18, -0.3, 4.0),
                                       (24, -30, 0.9, 4.6), (-28, 15, 1.2, 3.4)]):
    beam("driftwood", (dx - math.cos(ang) * ln / 2, dy - math.sin(ang) * ln / 2, hfn(dx, dy) + 0.3),
         (dx + math.cos(ang) * ln / 2, dy + math.sin(ang) * ln / 2, hfn(dx, dy) + 0.2),
         0.38, 0.34, M['rust'] if i % 2 else M['canvas'], bevel=0.08)

# ---------------------------------------------------------------- crawler geometry
HULL_ZB, HULL_ZTOP = 7.7, 14.5
DECK_Z = 14.86
LBX, LBY = 16.5, 10.4  # leg mount points


def hull_section(s, zb, zt):
    h = zt - zb
    return [(6.2 * s, zb), (8.5 * s, zb + 0.22), (10.3 * s, zb + 0.22 * h), (11.0 * s, zb + 0.44 * h),
            (11.0 * s, zt - 1.7), (9.4 * s, zt), (-9.4 * s, zt), (-11.0 * s, zt - 1.7),
            (-11.0 * s, zb + 0.44 * h), (-10.3 * s, zb + 0.22 * h), (-8.5 * s, zb + 0.22),
            (-6.2 * s, zb)]


hull_stations = [(-26.0, 0.60, 10.8, 13.4), (-24.2, 0.88, 9.0, 14.1), (-20.5, 1.0, 7.7, 14.5),
                 (13.5, 1.0, 7.7, 14.5), (19.5, 1.0, 7.7, 14.5), (23.5, 0.95, 8.2, 14.0),
                 (26.2, 0.72, 9.6, 12.7), (28.4, 0.36, 10.8, 11.7)]
loft_x("hull", [(x, hull_section(s, zb, zt)) for x, s, zb, zt in hull_stations], M['steel'], bevel=0.14)

# deck slab
box("deck plate", (1.0, 0, DECK_Z - 0.20), (42.0, 19.4, 0.40), M['steel'], bevel=0.10)
for x in range(-18, 22, 5):
    box("deck seam", (x, 0, DECK_Z + 0.015), (0.16, 19.0, 0.035), M['dark'], bevel=0.01)
for sy in (-1, 1):
    box("deck edge", (1.0, sy * 9.62, DECK_Z + 0.06), (42.2, 0.36, 0.28), M['dark'], bevel=0.04)
    box("deck hazard", (1.0, sy * 9.80, DECK_Z + 0.02), (42.0, 0.16, 0.10), M['hazard'], bevel=0.01)

# ---- hull flanks -----------------------------------------------------------
plate_mats = [M['steel_light'], M['armor'], M['steel_light'], M['dark'], M['steel_light'], M['armor_red'], M['armor'], M['steel_light']]
for sy in (-1, 1):
    # belt armour plates
    for i in range(8):
        x = -19.5 + i * 4.9
        box("belt plate", (x, sy * 11.30, 9.45), (4.55, 0.52, 2.35), plate_mats[i], bevel=0.10)
        box("belt lip", (x, sy * 11.58, 10.56), (4.55, 0.16, 0.14), M['dark'], bevel=0.02)
        bolts_line("belt bolt", (x - 1.7, sy * 11.57, 10.22), (x + 1.7, sy * 11.57, 10.22), 5,
                   normal=(0, sy, 0), r=0.09, h=0.16, mat=M['dark'])
        bolts_line("belt bolt", (x - 1.7, sy * 11.57, 8.55), (x + 1.7, sy * 11.57, 8.55), 5,
                   normal=(0, sy, 0), r=0.09, h=0.16, mat=M['dark'])
    # vertical ribs on upper hull
    for x in (-19.6, -13.0, -6.5, 0.0, 6.5, 13.0, 19.0):
        box("hull rib", (x, sy * 11.10, 12.55), (0.55, 0.34, 3.85), M['dark'], bevel=0.05)
        bolts_line("rib bolt", (x + sy * 0.0, sy * 11.28, 10.9), (x, sy * 11.28, 14.1), 5,
                   normal=(0, sy, 0), r=0.07, h=0.12, mat=M['steel'])
    # portholes between ribs (alternate lit and dark glass)
    for k, x in enumerate((-16.3, -9.75, -3.25, 3.25, 9.75, 16.0)):
        cyl("port frame", (x, sy * 11.06, 12.55), 0.50, 0.28, M['brass'], rot=(math.pi / 2, 0, 0), seg=20, bevel=0.04)
        cyl("port glass", (x, sy * 11.20, 12.55), 0.34, 0.14, M['window'] if k % 2 == 0 else M['glass'],
            rot=(math.pi / 2, 0, 0), seg=20, bevel=0.02)
        box("port hood", (x, sy * 11.22, 13.12), (1.25, 0.34, 0.13), M['dark'], bevel=0.03)
    # rust streaks
    for x in (-17.9, -14.2, -8.4, -5.0, 1.8, 5.6, 8.1, 11.4, 14.9, 18.2):
        box("rust streak", (x, sy * 11.06, 11.9 + 0.25 * math.sin(x)), (0.42, 0.05, 3.3), M['rust'], bevel=0.008)
    # pipe run along the top of the flank
    tube("side pipe", [(-19.2, sy * 11.20, 14.05), (-12.0, sy * 11.20, 14.05), (-11.3, sy * 11.20, 13.35),
                       (-4.2, sy * 11.20, 13.35), (-3.5, sy * 11.20, 14.05), (4.2, sy * 11.20, 14.05)],
         0.14, M['dark'], seg=10)
    for xv in (-12.0, -4.2):
        cyl("valve", (xv, sy * 11.48, 14.05), 0.30, 0.10, M['brass'], rot=(math.pi / 2, 0, 0), seg=14, bevel=0.02)
        box("valve bar", (xv, sy * 11.56, 14.05), (0.72, 0.06, 0.09), M['brass'], bevel=0.015)
    # side access hatch
    box("side hatch", (5.8, sy * 11.26, 12.35), (2.0, 0.30, 2.4), M['steel_light'], bevel=0.12)
    box("side hatch frame", (5.8, sy * 11.20, 12.35), (2.3, 0.16, 2.7), M['dark'], bevel=0.04)
    bolts_line("hatch bolt", (4.9, sy * 11.43, 11.35), (6.7, sy * 11.43, 11.35), 4, normal=(0, sy, 0), r=0.07, h=0.14)
    bolts_line("hatch bolt", (4.9, sy * 11.43, 13.35), (6.7, sy * 11.43, 13.35), 4, normal=(0, sy, 0), r=0.07, h=0.14)
    cyl("hatch wheel", (5.8, sy * 11.56, 12.35), 0.36, 0.14, M['brass'], rot=(math.pi / 2, 0, 0), seg=16, bevel=0.03)
    box("hatch spoke", (5.8, sy * 11.64, 12.35), (0.78, 0.07, 0.10), M['brass'], rot=(0, 0.5, 0), bevel=0.015)
    # flank ladder
    ladder("flank ladder", (-18.4, sy * 11.52, 10.7), (-18.4, sy * 11.16, 15.4), 0.72, side_dir=(1, 0, 0))
    ladder("flank ladder", (16.6, sy * 11.50, 10.7), (16.6, sy * 11.16, 15.4), 0.72, side_dir=(1, 0, 0))


# ---- sponson turrets -------------------------------------------------------
def build_turret(name, cx, cy, cz, yaw):
    g = group(name, (cx, cy, cz), (0, 0, yaw))
    with at(g):
        box("sponson", (-0.3, 0.0, 0.0), (5.2, 3.1, 1.05), M['steel_light'], bevel=0.14)
        box("sponson hull", (-0.4, -0.2, -1.10), (4.2, 2.3, 1.7), M['dark'], bevel=0.12)
        bolts_line("sponson bolt", (-2.4, 1.57, 0.25), (1.8, 1.57, 0.25), 6, normal=(0, 1, 0), r=0.08, h=0.14)
        cyl("turret ring", (0.0, 0.15, 0.78), 1.58, 0.50, M['dark'], seg=28, bevel=0.05)
        bolt_ring("ring bolt", (0.0, 0.15, 1.04), 'z', 1.36, 14, r=0.085, h=0.13, mat=M['steel'])
        # mantlet
        box("mantlet", (1.25, 0.15, 1.55), (0.75, 1.5, 0.85), M['dark'], bevel=0.08)
        for s in (-0.45, 0.45):
            cyl("barrel", (3.05, 0.15 + s, 1.70), 0.17, 3.0, M['dark'], rot=(0, math.pi / 2, 0), seg=14, bevel=0.02)
            cyl("muzzle", (4.48, 0.15 + s, 1.70), 0.26, 0.60, M['dark'], rot=(0, math.pi / 2, 0), seg=14, bevel=0.03)
            cyl("recoil sleeve", (2.05, 0.15 + s, 1.70), 0.24, 0.8, M['steel_light'], rot=(0, math.pi / 2, 0), seg=14, bevel=0.03)
        box("ammo box", (-1.25, 0.15, 1.35), (0.85, 1.9, 1.05), M['armor_green'], bevel=0.06)
        box("sight", (0.55, 0.15, 2.12), (0.55, 0.5, 0.36), M['dark'], bevel=0.05)
        cyl("sight lens", (0.86, 0.15, 2.16), 0.14, 0.08, M['glass'], rot=(0, math.pi / 2, 0), seg=12, bevel=0.01)
        # hazard chevrons
        box("turret stripe", (0.35, 0.15, 1.36), (0.6, 2.36, 0.14), M['hazard'], bevel=0.02)
    return g


for sx in (-1, 1):
    for sy in (-1, 1):
        yaw = math.atan2(sy * 0.9, sx * 0.55)
        build_turret("turret", sx * 13.2, sy * 11.95, 12.25, yaw)

# proper turret shells (profile XZ, extruded across local Y)
for sx in (-1, 1):
    for sy in (-1, 1):
        yaw = math.atan2(sy * 0.9, sx * 0.55)
        g = group("turret shell", (sx * 13.2, sy * 11.95, 12.25), (0, 0, yaw))
        with at(g):
            prism("turret body", [(-1.35, 0.0), (1.25, 0.0), (1.70, 0.68), (1.48, 1.42), (-1.05, 1.52), (-1.55, 0.80)],
                  2.55, M['armor'], loc=(0.0, 0.15, 1.02), axis='y', bevel=0.10)
            box("turret cheek", (0.1, 0.15 + 1.29, 1.76), (2.1, 0.16, 0.80), M['steel_light'], bevel=0.05)
            box("turret cheek", (0.1, 0.15 - 1.29, 1.76), (2.1, 0.16, 0.80), M['steel_light'], bevel=0.05)
            box("turret roof", (0.0, 0.15, 2.52), (1.9, 1.9, 0.16), M['dark'], bevel=0.04)

# ---- bow: prow plow, cab, lights -------------------------------------------
prism("bow plow", [(0.0, 0.0), (2.7, 0.45), (3.0, 3.0), (2.0, 3.35), (-0.25, 1.25)], 10.6, M['steel'],
      loc=(26.4, 0.0, 8.05), axis='y', bevel=0.14)
box("plow cutting edge", (29.30, 0.0, 9.62), (0.36, 10.7, 2.55), M['dark'], rot=(0, 0.10, 0), bevel=0.06)
box("plow hazard", (28.80, 0.0, 11.35), (1.15, 10.6, 0.16), M['hazard'], rot=(0, -0.32, 0), bevel=0.03)
for sy in (-1, 1):
    box("plow rib", (29.42, sy * 3.3, 9.55), (0.26, 1.1, 2.35), M['steel'], rot=(0, 0.10, 0), bevel=0.05)
    box("plow rib", (29.42, sy * 0.9, 9.55), (0.26, 1.1, 2.35), M['steel'], rot=(0, 0.10, 0), bevel=0.05)
# hazard chevron and grill on the bow roof slope
box("bow slope hazard", (24.75, 0.0, 15.05), (1.55, 8.6, 0.14), M['hazard'], rot=(0, 0.42, 0), bevel=0.03)
box("bow slope grill", (23.35, 0.0, 15.30), (1.55, 6.4, 0.14), M['dark'], rot=(0, 0.36, 0), bevel=0.03)
box("bow slope plate", (25.85, 0.0, 14.25), (1.25, 7.4, 0.16), M['armor'], rot=(0, 0.42, 0), bevel=0.04)
for sy in (-1, 1):
    beam("plow arm", (20.2, sy * 6.4, 8.5), (26.3, sy * 5.6, 9.1), 0.85, 0.85, M['dark'], bevel=0.08)
    cyl("plow pivot", (20.2, sy * 6.4, 8.5), 0.62, 1.1, M['dark'], rot=(math.pi / 2, 0, 0), seg=16, bevel=0.05)
    beam("plow ram barrel", (21.4, sy * 8.1, 11.3), (24.2, sy * 6.6, 10.2), 0.62, 0.62, M['dark'], bevel=0.05)
    rod("plow ram rod", (24.0, sy * 6.7, 10.3), (26.5, sy * 5.7, 9.5), 0.20, M['chrome'])
    box("plow edge", (29.25, sy * 3.0, 8.55), (0.28, 6.4, 0.55), M['dark'], rot=(0, 0.22, 0), bevel=0.04)
# teeth on the plow
for y in (-4.8, -2.4, 0.0, 2.4, 4.8):
    prism("plow tooth", [(0.0, -0.45), (0.9, -0.28), (0.9, 0.28), (0.0, 0.45)], 0.6, M['dark'],
          loc=(29.4, y, 8.55), axis='y', bevel=0.04)
# bow cab
box("bow cab", (22.5, 0.0, 14.55), (2.8, 5.4, 2.3), M['steel_light'], bevel=0.28)
box("bow cab roof", (22.6, 0.0, 15.80), (3.2, 5.8, 0.28), M['steel'], bevel=0.08)
for y in (-1.65, 0.0, 1.65):
    box("cab frame", (23.94, y, 15.05), (0.16, 1.28, 1.02), M['brass'], bevel=0.04)
    box("cab glass", (24.02, y, 15.05), (0.10, 1.02, 0.78), M['window_cool'], bevel=0.02)
for y in (-1.2, 1.2):
    box("cab hinge", (21.05, y, 14.4), (0.12, 0.22, 1.5), M['dark'], bevel=0.03)
for y in (-1.9, 1.9):
    cyl("bow lamp", (24.05, y * 1.55, 14.15), 0.40, 0.55, M['dark'], rot=(0, math.pi / 2, 0), seg=16, bevel=0.04)
    cyl("bow lamp lens", (24.36, y * 1.55, 14.15), 0.32, 0.09, M['window_cool'], rot=(0, math.pi / 2, 0), seg=16, bevel=0.02)
# tow hooks and mooring bollards on the prow
for sy in (-1, 1):
    box("tow hook", (27.3, sy * 1.9, 9.9), (0.5, 0.5, 0.9), M['dark'], bevel=0.08)
    cyl("tow eye", (27.8, sy * 1.9, 9.9), 0.38, 0.32, M['brass'], rot=(math.pi / 2, 0, 0), seg=14, bevel=0.04)

# ---- stern: engine, stacks, ramp -------------------------------------------
box("engine block", (-24.6, 0.0, 11.35), (4.0, 10.0, 4.6), M['steel'], bevel=0.30)
box("engine top", (-24.7, 0.0, 13.80), (3.6, 8.6, 0.35), M['steel_light'], bevel=0.10)
box("engine seam", (-26.62, 0.0, 11.4), (0.12, 10.1, 0.16), M['dark'], bevel=0.02)
for y in (-3.1, -1.05, 1.05, 3.1):
    cyl("exhaust stack", (-25.6, y, 15.35), 0.44, 4.3, M['dark'], rot=(-0.20, 0, 0), seg=18, bevel=0.05)
    cyl("exhaust tip", (-26.02, y, 17.45), 0.50, 0.36, M['rust'], rot=(-0.20, 0, 0), seg=18, bevel=0.04)
    cyl("exhaust shield", (-25.80, y, 15.9), 0.55, 1.3, M['steel_light'], rot=(-0.20, 0, 0), seg=18, bevel=0.04)
    rod("exhaust bracket", (-24.9, y, 14.2), (-25.75, y, 15.8), 0.09, M['dark'])
# radiator grille on the stern face
louver("radiator", (-26.68, 2.6, 11.9), 3.6, 3.4, 7, M['dark'], rot=(0, 0, math.pi / 2), depth=0.16, tilt=0.55)
box("radiator frame", (-26.66, 2.6, 11.9), (0.14, 4.0, 3.8), M['steel_light'], bevel=0.08)
# rear ramp
box("rear ramp", (-26.35, -1.5, 9.35), (0.55, 6.4, 3.5), M['steel_light'], rot=(0, 0.10, 0), bevel=0.10)
for zz in (8.1, 9.0, 9.9, 10.8):
    box("ramp rib", (-26.66, -1.5, zz), (0.16, 6.1, 0.18), M['dark'], rot=(0, 0.10, 0), bevel=0.03)
for yy in (-4.45, 1.45):
    box("ramp hazard", (-26.75, yy, 9.4), (0.12, 0.5, 3.2), M['hazard'], rot=(0, 0.10, 0), bevel=0.02)
for y in (-4.6, 1.6):
    box("tail light", (-26.55, y, 10.9), (0.22, 0.6, 0.32), M['beacon'], bevel=0.05)
    cyl("ramp hinge", (-26.2, y, 7.7), 0.24, 1.5, M['dark'], rot=(math.pi / 2, 0, 0), seg=12, bevel=0.03)

# ---------------------------------------------------------------- legs
def build_leg(name, lx, ly, sx, sy):
    ox, oy = sx * 0.25, sy * 0.97
    yaw = math.atan2(-ox, oy)
    g = group(name, (lx, ly, 0), (0, 0, yaw))
    with at(g):
        # hip bracket and axle
        box("hip mount", (0.0, -0.85, 7.15), (5.1, 5.0, 3.0), M['dark'], bevel=0.28)
        box("hip cheek", (0.0, 0.15, 8.45), (5.9, 2.6, 0.55), M['armor'], bevel=0.12)
        bolts_line("hip bolt", (-2.4, 0.15, 8.74), (2.4, 0.15, 8.74), 6, normal=(0, 0, 1), r=0.10, h=0.16)
        box("hip collar", (0.0, -0.55, 8.60), (4.6, 3.0, 0.75), M['steel'], bevel=0.14)
        cyl("hip axle", (0.0, 0.35, 6.10), 1.50, 5.5, M['dark'], rot=(0, math.pi / 2, 0), seg=26, bevel=0.06)
        for s in (-1, 1):
            cyl("hip flange", (s * 2.78, 0.35, 6.10), 1.80, 0.46, M['steel_light'], rot=(0, math.pi / 2, 0), seg=26, bevel=0.05)
            cyl("hip cap", (s * 3.10, 0.35, 6.10), 0.86, 0.26, M['brass'], rot=(0, math.pi / 2, 0), seg=20, bevel=0.04)
            bolt_ring("hip ring", (s * 3.02, 0.35, 6.10), 'x', 1.34, 12, r=0.10, h=0.16, mat=M['dark'])
        # thigh
        p_hip = Vector((0.0, 0.35, 6.10))
        p_knee = Vector((0.0, 3.15, 3.55))
        beam("thigh", p_hip, p_knee, 2.45, 1.85, M['steel'], bevel=0.12)
        for s in (-1, 1):
            beam("thigh plate", p_hip + Vector((s * 1.40, 0.10, 0.35)), p_knee + Vector((s * 1.40, 0.15, -0.25)),
                 0.42, 2.65, M['armor'], bevel=0.07)
            # hydraulic pistons
            A = Vector((s * 2.00, -0.55, 7.00))
            B = Vector((s * 2.00, 2.55, 4.50))
            M_ = A.lerp(B, 0.60)
            rod("thigh ram barrel", A, M_, 0.38, M['dark'], seg=18)
            rod("thigh ram rod", A.lerp(B, 0.55), B, 0.21, M['chrome'], seg=16)
            cyl("ram lug", A, 0.44, 0.64, M['dark'], rot=(0, math.pi / 2, 0), seg=14, bevel=0.04)
            cyl("ram lug", B, 0.44, 0.64, M['dark'], rot=(0, math.pi / 2, 0), seg=14, bevel=0.04)
        bolts_line("thigh bolt", (-0.9, 1.35, 6.55), (0.9, 1.35, 6.55), 4, normal=(0, 0.35, 0.94), r=0.09, h=0.16)
        # knee joint
        p_k = p_knee
        cyl("knee axle", p_k, 1.50, 5.2, M['dark'], rot=(0, math.pi / 2, 0), seg=26, bevel=0.06)
        for s in (-1, 1):
            cyl("knee flange", p_k + Vector((s * 2.66, 0, 0)), 1.80, 0.42, M['steel_light'], rot=(0, math.pi / 2, 0), seg=26, bevel=0.05)
            cyl("knee cap", p_k + Vector((s * 2.98, 0, 0)), 0.86, 0.26, M['brass'], rot=(0, math.pi / 2, 0), seg=20, bevel=0.04)
            bolt_ring("knee ring", p_k + Vector((s * 2.92, 0, 0)), 'x', 1.32, 10, r=0.09, h=0.15, mat=M['dark'])
        box("knee guard", p_k + Vector((0, 1.52, 0.25)), (3.9, 0.56, 3.1), M['armor'], rot=(-0.28, 0, 0), bevel=0.14)
        box("knee guard strip", p_k + Vector((0, 1.90, 1.45)), (3.9, 0.18, 0.30), M['hazard'], rot=(-0.28, 0, 0), bevel=0.03)
        for s in (-1, 1):
            box("knee cheek", p_k + Vector((s * 2.15, 0.85, -0.10)), (0.36, 2.1, 2.5), M['armor'], bevel=0.08)
        # shin
        p_ank = Vector((0.0, 4.25, 1.50))
        for s in (-1, 1):
            beam("shin strut", p_k + Vector((s * 1.25, 0.0, -0.2)), p_ank + Vector((s * 1.25, 0.0, 0.0)),
                 0.95, 1.45, M['steel'], bevel=0.09)
            # shin piston
            A = p_k + Vector((s * 1.88, 1.05, -0.25))
            B = p_ank + Vector((s * 1.88, 0.15, 0.90))
            rod("shin ram barrel", A, A.lerp(B, 0.58), 0.30, M['dark'], seg=16)
            rod("shin ram rod", A.lerp(B, 0.52), B, 0.17, M['chrome'], seg=14)
        for t in (0.34, 0.72):
            c = p_k.lerp(p_ank, t)
            beam("shin brace", c + Vector((-1.25, 0, -0.1)), c + Vector((1.25, 0, -0.1)), 0.60, 0.82, M['dark'], bevel=0.07)
        beam("shin plate", p_k + Vector((0, 1.12, -0.30)), p_ank + Vector((0, 1.12, 0.05)),
             3.2, 0.38, M['armor'], bevel=0.09)
        bolts_line("shin bolt", p_k + Vector((-1.1, 1.33, 0.05)), p_ank + Vector((-1.1, 1.33, 0.35)), 4,
                   normal=(0, 1, 0.1), r=0.08, h=0.14)
        # hoses down each side
        for s in (-1, 1):
            tube("leg hose", [p_k + Vector((s * 0.85, -1.2, 0.5)), p_k + Vector((s * 1.65, -0.5, 0.95)),
                              p_k.lerp(p_ank, 0.45) + Vector((s * 1.72, 0.25, 0.15)),
                              p_ank + Vector((s * 1.65, 0.25, 0.70)), p_ank + Vector((s * 1.30, 0.50, 0.55))],
                 0.11, M['rubber'], seg=8)
        # ankle
        cyl("ankle axle", p_ank, 1.02, 4.2, M['dark'], rot=(0, math.pi / 2, 0), seg=22, bevel=0.05)
        for s in (-1, 1):
            cyl("ankle flange", p_ank + Vector((s * 2.20, 0, 0)), 1.24, 0.36, M['steel_light'], rot=(0, math.pi / 2, 0), seg=22, bevel=0.04)
            cyl("ankle cap", p_ank + Vector((s * 2.44, 0, 0)), 0.60, 0.22, M['brass'], rot=(0, math.pi / 2, 0), seg=16, bevel=0.03)
            box("ankle bracket", p_ank + Vector((s * 1.88, 0.0, -0.45)), (0.52, 2.2, 1.2), M['dark'], bevel=0.08)
        # foot pad
        box("foot pad", (0.0, 5.15, 0.75), (5.6, 7.5, 1.12), M['steel'], bevel=0.18)
        box("foot sole", (0.0, 5.15, 0.14), (5.88, 7.82, 0.30), M['rubber'], bevel=0.05)
        for gy in (2.0, 3.5, 5.0, 6.5, 8.0):
            box("grouser", (0.0, gy, 0.075), (5.96, 0.38, 0.17), M['dark'], bevel=0.03)
        for s in (-1, 1):
            box("foot side", (s * 2.86, 5.15, 0.80), (0.34, 5.0, 0.78), M['armor'], bevel=0.08)
            bolts_line("foot bolt", (s * 3.04, 3.1, 0.86), (s * 3.04, 7.2, 0.86), 5, normal=(s, 0, 0), r=0.085, h=0.14)
            # toe actuator
            rod("toe ram barrel", (s * 1.0, 5.2, 1.9), (s * 1.0, 6.5, 1.35), 0.23, M['dark'], seg=14)
            rod("toe ram rod", (s * 1.0, 6.35, 1.40), (s * 1.0, 7.9, 0.98), 0.14, M['chrome'], seg=12)
        # toe claws
        for gx in (-2.0, -0.67, 0.67, 2.0):
            prism("toe claw", [(0.0, 0.0), (2.15, 0.10), (1.50, 0.95), (0.0, 0.95)], 1.16, M['steel'],
                  loc=(gx, 8.82, 0.24), axis='x', bevel=0.09)
            prism("toe tip", [(1.50, 0.10), (2.32, 0.10), (1.95, 0.45), (1.50, 0.45)], 1.16, M['hazard'],
                  loc=(gx, 8.82, 0.24), axis='x', bevel=0.04)
        # heel spurs
        for gx in (-1.35, 1.35):
            prism("heel spur", [(-1.75, 0.08), (0.0, 0.08), (0.0, 0.85), (-1.30, 0.80)], 1.25, M['dark'],
                  loc=(gx, 1.35, 0.26), axis='x', bevel=0.08)
        # top toe bolts
        bolts_line("toe bolt", (-1.8, 9.35, 1.22), (1.8, 9.35, 1.22), 5, normal=(0, 0.25, 0.97), r=0.09, h=0.14)
    return g


for sx in (-1, 1):
    for sy in (-1, 1):
        build_leg("leg", sx * LBX, sy * LBY, sx, sy)

# ---------------------------------------------------------------- command tower
g = group("tower", (-1.0, 0.0, DECK_Z))
with at(g):
    # pedestal
    box("tower base", (0.0, 0.0, 0.70), (11.4, 10.6, 1.40), M['steel'], bevel=0.16)
    bolts_line("base bolt", (-4.9, 5.0, 1.42), (4.9, 5.0, 1.42), 8, normal=(0, 0, 1), r=0.10, h=0.16)
    box("base stripe", (0.0, 5.36, 0.74), (11.2, 0.10, 0.42), M['hazard'], bevel=0.03)
    box("base stripe", (5.76, 0.0, 0.74), (0.10, 10.4, 0.42), M['hazard'], bevel=0.03)
    # main body
    box("tower body", (-0.2, 0.0, 4.65), (8.8, 8.2, 6.4), M['steel_light'], bevel=0.38)
    for sx_ in (-1, 1):
        for sy_ in (-1, 1):
            box("tower corner", (sx_ * 4.28, sy_ * 3.98, 4.65), (0.5, 0.5, 6.1), M['dark'], bevel=0.08)
    for zb in (3.15, 5.35):
        for s in (-1, 1):
            box("tower seam", (s * 4.44, 0.0, zb), (0.10, 8.2, 0.13), M['dark'], bevel=0.02)
            box("tower seam", (-0.2, s * 4.14, zb), (8.8, 0.10, 0.13), M['dark'], bevel=0.02)
    # front windows
    for y in (-1.7, 0.0, 1.7):
        box("tower frame", (4.44, y, 5.75), (0.18, 1.32, 1.25), M['brass'], bevel=0.05)
        box("tower glass", (4.53, y, 5.75), (0.10, 1.06, 0.98), M['window'], bevel=0.02)
    for s in (-1, 1):
        for x in (-1.8, 0.9):
            box("tower frame", (x, s * 4.14, 5.75), (1.32, 0.18, 1.25), M['brass'], bevel=0.05)
            box("tower glass", (x, s * 4.23, 5.75), (1.06, 0.10, 0.98), M['window'], bevel=0.02)
    # tower door and steps on the port side
    box("tower door frame", (-0.6, -4.20, 2.10), (2.0, 0.20, 3.0), M['dark'], bevel=0.06)
    box("tower door", (-0.6, -4.30, 2.05), (1.65, 0.14, 2.65), M['armor_green'], bevel=0.08)
    cyl("door handle", (-0.05, -4.42, 2.15), 0.11, 0.5, M['brass'], seg=10, bevel=0.02)
    for k in range(3):
        box("tower step", (-0.6, -4.85 - k * 0.34, 0.95 - k * 0.33), (1.8, 0.30, 0.10), M['dark'], bevel=0.02)
    # rear windows
    for y in (-1.6, 1.6):
        box("tower frame", (-4.64, y, 5.75), (0.18, 1.2, 1.2), M['brass'], bevel=0.05)
        box("tower glass", (-4.55, y, 5.75), (0.10, 0.95, 0.92), M['window'], bevel=0.02)
    # bridge deck (upper cabin)
    box("bridge", (0.3, 0.0, 8.55), (10.4, 9.4, 2.3), M['steel'], bevel=0.30)
    # window band: front, sides, rear
    for y in (-3.6, -1.8, 0.0, 1.8, 3.6):
        box("bridge glass", (5.54, y, 8.72), (0.12, 1.30, 1.00), M['window'], bevel=0.02)
        box("bridge mullion", (5.60, y - 0.9, 8.72), (0.16, 0.24, 1.18), M['brass'], bevel=0.03)
    box("bridge mullion", (5.60, 3.6 + 0.9, 8.72), (0.16, 0.24, 1.18), M['brass'], bevel=0.03)
    box("bridge sill", (5.60, 0.0, 8.10), (0.20, 9.4, 0.18), M['brass'], bevel=0.04)
    box("bridge lintel", (5.60, 0.0, 9.34), (0.20, 9.4, 0.18), M['brass'], bevel=0.04)
    for s in (-1, 1):
        for x in (-3.9, -1.95, 0.0, 1.95, 3.9):
            box("bridge glass", (0.3 + x, s * 4.74, 8.72), (1.32, 0.12, 1.00), M['window'], bevel=0.02)
            box("bridge mullion", (0.3 + x - 0.98, s * 4.80, 8.72), (0.24, 0.16, 1.18), M['brass'], bevel=0.03)
        box("bridge sill", (0.3, s * 4.80, 8.10), (10.4, 0.20, 0.18), M['brass'], bevel=0.04)
        box("bridge lintel", (0.3, s * 4.80, 9.34), (10.4, 0.20, 0.18), M['brass'], bevel=0.04)
    for y in (-2.2, 2.2):
        box("bridge rear glass", (-4.94, y, 8.72), (0.12, 1.2, 0.92), M['window'], bevel=0.02)
        box("bridge rear frame", (-5.0, y, 8.72), (0.16, 1.44, 1.14), M['brass'], bevel=0.04)
    # roof
    box("bridge roof", (0.3, 0.0, 9.88), (11.2, 10.2, 0.42), M['steel_light'], bevel=0.14)
    box("roof trim", (0.3, 0.0, 10.12), (11.5, 10.5, 0.10), M['dark'], bevel=0.03)
    bolts_line("roof bolt", (-4.6, -4.6, 10.10), (4.6, -4.6, 10.10), 7, normal=(0, 0, 1), r=0.08, h=0.12)
    bolts_line("roof bolt", (-4.6, 4.6, 10.10), (4.6, 4.6, 10.10), 7, normal=(0, 0, 1), r=0.08, h=0.12)
    # mast and radar
    cyl("mast base", (-1.0, 1.5, 11.0), 0.62, 1.5, M['dark'], seg=18, bevel=0.05)
    rod("mast pole", (-1.0, 1.5, 11.6), (-1.0, 1.5, 17.6), 0.26, M['steel_light'], seg=14, r2=0.14)
    box("radar bar", (-1.0, 1.5, 13.4), (4.0, 0.55, 0.62), M['steel_light'], rot=(0, 0, 0.35), bevel=0.08)
    rod("radar strut", (-1.0, 1.5, 12.7), (-2.6, 0.2, 13.3), 0.09, M['dark'])
    rod("radar strut", (-1.0, 1.5, 12.7), (0.7, 2.7, 13.3), 0.09, M['dark'])
    box("mast yard", (-1.0, 1.5, 15.6), (2.4, 0.14, 0.14), M['dark'], bevel=0.03)
    box("mast yard", (-1.0, 1.5, 16.6), (1.5, 0.12, 0.12), M['dark'], bevel=0.03)
    cyl("mast beacon", (-1.0, 1.5, 17.95), 0.22, 0.42, M['beacon'], seg=14, r2=0.14, bevel=0.03)
    # whip antennas
    for (ax, ay, top_x, top_y, hh) in [(3.9, 3.5, 4.5, 4.1, 7.6), (3.6, -3.6, 4.4, -4.2, 6.8), (-4.2, -3.6, -4.8, -4.2, 5.6)]:
        rod("whip", (ax, ay, 10.15), (top_x, top_y, 10.15 + hh), 0.085, M['dark'], seg=8, r2=0.025, bevel=0.0)
        box("whip base", (ax, ay, 10.35), (0.34, 0.34, 0.42), M['dark'], bevel=0.05)
    # satellite dish
    cyl("dish", (2.0, -2.6, 11.25), 0.30, 1.25, M['steel_light'], rot=(-1.05, 0.25, 0.5), seg=22, r2=1.42, bevel=0.04)
    rod("dish feed", (2.0, -2.6, 11.15), (2.75, -1.15, 12.0), 0.08, M['brass'])
    box("dish mount", (2.0, -2.6, 10.4), (0.8, 0.8, 0.5), M['dark'], bevel=0.08)
    # floodlights on roof corners
    for (fx, fy) in [(4.7, 3.9), (4.7, -3.9), (-4.5, 3.9), (-4.5, -3.9)]:
        box("lamp base", (fx, fy, 10.45), (0.5, 0.5, 0.75), M['dark'], bevel=0.06)
        cyl("lamp housing", (fx + 0.25, fy, 11.0), 0.40, 0.62, M['dark'], rot=(0, math.pi / 2, 0), seg=16, bevel=0.05)
        cyl("lamp lens", (fx + 0.58, fy, 11.0), 0.33, 0.10, M['window_cool'], rot=(0, math.pi / 2, 0), seg=16, bevel=0.02)
    # life-raft canisters on the roof edge
    for sy_ in (-1, 1):
        cyl("raft canister", (-3.0, sy_ * 4.35, 10.55), 0.40, 1.9, M['canvas'], rot=(math.pi / 2, 0, 0), seg=16, bevel=0.06)
        box("raft cradle", (-3.0, sy_ * 4.35, 10.22), (0.3, 2.1, 0.22), M['dark'], bevel=0.03)
        box("raft cradle", (-2.2, sy_ * 4.35, 10.22), (0.3, 2.1, 0.22), M['dark'], bevel=0.03)
    # catwalk around the bridge base
    box("catwalk front", (6.35, 0.0, 7.32), (1.10, 11.7, 0.22), M['steel'], bevel=0.05)
    box("catwalk rear", (-5.75, 0.0, 7.32), (1.10, 11.7, 0.22), M['steel'], bevel=0.05)
    for sy_ in (-1, 1):
        box("catwalk side", (0.3, sy_ * 5.35, 7.32), (10.4, 1.10, 0.22), M['steel'], bevel=0.05)
    # catwalk brackets
    for sy_ in (-1, 1):
        for cx_ in (-3.4, 0.3, 4.3):
            beam("catwalk bracket", (cx_, sy_ * 4.2, 6.2), (cx_, sy_ * 5.8, 7.2), 0.22, 0.30, M['dark'], bevel=0.04)
        beam("catwalk bracket", (4.5, sy_ * 3.6, 6.2), (6.3, sy_ * 4.4, 7.2), 0.22, 0.30, M['dark'], bevel=0.04)
        beam("catwalk bracket", (-3.9, sy_ * 3.6, 6.2), (-5.7, sy_ * 4.4, 7.2), 0.22, 0.30, M['dark'], bevel=0.04)
    railing("catwalk rail", [(6.75, -5.75), (6.75, 5.75), (-6.15, 5.75), (-6.15, -5.75), (6.75, -5.75)],
            7.43, h=1.05, gap=2.3)
    # tower ladder up the port side from deck to catwalk
    ladder("tower ladder", (-2.4, -4.72, 0.0), (-2.4, -4.50, 7.5), 0.72, side_dir=(1, 0, 0))
    ladder("tower ladder", (2.6, -4.72, 0.0), (2.6, -4.50, 7.5), 0.72, side_dir=(1, 0, 0))

# ---------------------------------------------------------------- deck bays
bay_specs = [
    # (cx, cy, Lx, Ly, H, mat, seed, ladder)
    (-17.7, -6.45, 6.0, 4.0, 2.9, M['armor'], 1, True),
    (-11.0, -6.45, 6.2, 4.0, 3.2, M['armor_blue'], 2, False),
    (7.9, -6.45, 6.2, 4.0, 3.0, M['armor_green'], 3, True),
    (-17.7, 6.45, 6.0, 4.0, 3.1, M['armor_red'], 5, False),
    (-11.0, 6.45, 6.2, 4.0, 2.9, M['armor'], 6, True),
    (7.9, 6.45, 6.2, 4.0, 3.3, M['armor_blue'], 7, False),
    (15.0, 6.45, 6.3, 4.0, 3.3, M['armor'], 4, False),
]


def build_bay(name, cx, cy, Lx, Ly, H, mat, seed, has_ladder):
    rng = random.Random(seed)
    z0 = DECK_Z
    g = group(name, (cx, cy, z0))
    with at(g):
        box("bay body", (0.0, 0.0, H / 2.0), (Lx, Ly, H), mat, bevel=0.12)
        box("bay roof", (0.0, 0.0, H + 0.10), (Lx + 0.36, Ly + 0.36, 0.24), M['steel_light'], bevel=0.07)
        # corner posts
        for sx_ in (-1, 1):
            for sy_ in (-1, 1):
                box("bay post", (sx_ * (Lx / 2 - 0.10), sy_ * (Ly / 2 - 0.08), H / 2.0),
                    (0.30, 0.26, H + 0.05), M['dark'], bevel=0.05)
        # corrugation ribs, outer face
        syo = 1.0 if cy > 0 else -1.0
        for i in range(9):
            x = -Lx / 2 + 0.55 + i * (Lx - 1.1) / 8.0
            box("bay rib", (x, syo * (Ly / 2 + 0.055), H / 2.0), (0.17, 0.12, H - 0.45), M['dark'], bevel=0.02)
        box("bay rail", (0.0, syo * (Ly / 2 + 0.08), H - 0.22), (Lx, 0.14, 0.20), M['dark'], bevel=0.03)
        box("bay rail", (0.0, syo * (Ly / 2 + 0.08), 0.20), (Lx, 0.14, 0.24), M['dark'], bevel=0.03)
        # inner face door (aisle side)
        box("bay door frame", (rng.uniform(-0.8, 0.8), -syo * (Ly / 2 + 0.03), 1.25),
            (1.35, 0.14, 2.35), M['dark'], bevel=0.05)
        box("bay door", (0.0, -syo * (Ly / 2 + 0.10), 1.22), (1.05, 0.12, 2.05),
            M['armor_green'] if seed % 2 else M['steel_light'], bevel=0.06)
        box("bay door handle", (0.34, -syo * (Ly / 2 + 0.19), 1.15), (0.10, 0.10, 0.42), M['brass'], bevel=0.02)
        # outer window with lit pane, near one end
        wx = (Lx / 2 - 1.15) * (1 if seed % 2 else -1)
        box("bay window frame", (wx, syo * (Ly / 2 + 0.10), 1.75), (1.25, 0.18, 0.95), M['brass'], bevel=0.04)
        box("bay window", (wx, syo * (Ly / 2 + 0.20), 1.75), (1.0, 0.08, 0.72), M['window'], bevel=0.02)
        box("bay shutter", (wx, syo * (Ly / 2 + 0.25), 2.30), (1.4, 0.10, 0.12), M['dark'], bevel=0.02)
        # hazard threshold
        box("bay threshold", (0.0, -syo * (Ly / 2 + 0.14), 0.12), (Lx * 0.9, 0.22, 0.10), M['hazard'], bevel=0.02)
        # rust streaks
        for k in range(3):
            rx = rng.uniform(-Lx / 2 + 0.8, Lx / 2 - 0.8)
            box("bay rust", (rx, syo * (Ly / 2 + 0.06), rng.uniform(0.7, H - 0.9)),
                (rng.uniform(0.25, 0.5), 0.05, rng.uniform(0.9, 2.0)), M['rust'], bevel=0.008)
        # roof clutter: AC unit, vent, skylight, tank, tarp roll
        ax = rng.uniform(-Lx / 2 + 1.3, Lx / 2 - 1.3)
        ay = rng.uniform(-0.7, 0.7)
        box("ac unit", (ax, ay, H + 0.72), (1.75, 1.25, 0.95), M['steel'], bevel=0.10)
        louver("ac grille", (ax, ay + 0.64, H + 0.74), 1.35, 0.66, 4, M['dark'], depth=0.08, tilt=0.55)
        box("ac top lip", (ax, ay, H + 1.22), (1.85, 1.35, 0.10), M['dark'], bevel=0.03)
        for k in range(2):
            vx = rng.uniform(-Lx / 2 + 0.8, Lx / 2 - 0.8)
            vy = rng.uniform(-1.2, 1.2)
            cyl("roof vent", (vx, vy, H + 0.62), 0.24, 0.85, M['steel_light'], seg=14, bevel=0.04)
            cyl("roof vent cap", (vx, vy, H + 1.10), 0.34, 0.22, M['dark'], seg=14, bevel=0.04)
        sx_ = rng.choice((-1, 1)) * (Lx / 2 - 1.6)
        box("skylight frame", (sx_, -rng.uniform(0.4, 1.1), H + 0.33), (1.15, 0.85, 0.2), M['brass'], bevel=0.04)
        box("skylight", (sx_, -rng.uniform(0.4, 1.1), H + 0.42), (0.92, 0.62, 0.08), M['window'], bevel=0.02)
        cyl("tarp roll", (rng.uniform(-0.5, 0.5), syo * (Ly / 2 - 0.62), H + 0.52), 0.36, Lx * 0.36,
            M['canvas'], rot=(0, math.pi / 2, 0), seg=16, bevel=0.07)
        # pipes on the outer face
        tube("bay pipe", [(Lx / 2 + 0.06, syo * (Ly / 2 - 0.35), H - 0.35),
                          (Lx / 2 + 0.06, syo * (Ly / 2 + 0.16), H - 0.55),
                          (Lx / 2 + 0.06, syo * (Ly / 2 + 0.16), 0.55),
                          (Lx / 2 + 0.06, syo * (Ly / 2 - 0.2), 0.30)], 0.10, M['rust'] if seed % 3 == 0 else M['dark'], seg=8)
        # door ladder to the roof
        if has_ladder:
            lx_ = -Lx / 2 + 0.9
            ladder("bay ladder", (lx_, -syo * (Ly / 2 + 0.42), 0.1), (lx_, -syo * (Ly / 2 + 0.12), H + 0.35),
                   0.62, side_dir=(1, 0, 0), rung=0.42)
            # grab rails on roof
            railing("roof rail", [(lx_ + 0.8, syo * (Ly / 2 - 0.2)), (lx_ + 0.8, -syo * 0.6)], H + 0.22, h=0.85, gap=1.2)
    return g


for i, spec in enumerate(bay_specs):
    build_bay("bay%d" % i, *spec)

# ---------------------------------------------------------------- crane (starboard bow)
def build_crane(name, cx, cy, cz, yaw):
    g = group(name, (cx, cy, cz), (0, 0, yaw))
    with at(g):
        cyl("crane base", (0.0, 0.0, 0.14), 1.62, 0.28, M['dark'], seg=26, bevel=0.05)
        bolt_ring("crane ring", (0.0, 0.0, 0.28), 'z', 1.40, 16, r=0.09, h=0.14, mat=M['steel'])
        cyl("crane pedestal", (0.0, 0.0, 0.95), 1.12, 1.55, M['steel_light'], seg=24, bevel=0.07)
        cyl("crane slew", (0.0, 0.0, 1.82), 1.28, 0.34, M['dark'], seg=24, bevel=0.05)
        # operator cab and machinery house
        box("crane cab", (0.35, 0.0, 3.15), (2.75, 2.45, 2.35), M['armor'], bevel=0.22)
        box("crane cab roof", (0.35, 0.0, 4.42), (3.0, 2.7, 0.22), M['dark'], bevel=0.06)
        box("crane window frame", (1.76, 0.0, 3.35), (0.14, 1.55, 1.1), M['brass'], bevel=0.04)
        box("crane window", (1.85, 0.0, 3.35), (0.08, 1.28, 0.86), M['window_cool'], bevel=0.02)
        box("crane side frame", (0.6, 1.26, 3.35), (1.3, 0.14, 1.1), M['brass'], bevel=0.04)
        box("crane side glass", (0.6, 1.35, 3.35), (1.05, 0.08, 0.86), M['window'], bevel=0.02)
        box("crane counterweight", (-1.75, 0.0, 2.75), (1.35, 2.85, 1.95), M['dark'], bevel=0.14)
        box("crane cw stripe", (-1.75, 0.0, 3.78), (1.38, 2.9, 0.16), M['hazard'], bevel=0.03)
        # winch drum
        cyl("crane winch", (-0.7, 0.0, 2.2), 0.52, 1.9, M['steel'], rot=(math.pi / 2, 0, 0), seg=18, bevel=0.04)
        # boom pivot
        box("boom pivot block", (0.55, 0.0, 4.35), (1.15, 1.7, 0.95), M['dark'], bevel=0.10)
        bg = group("boom", (0.75, 0.0, 4.45), (0, -D(36), 0))
        with at(bg):
            Lb = 11.2
            for sy_ in (-0.62, 0.62):
                beam("boom chord", (0.0, sy_, 0.0), (Lb, sy_ * 0.62, 0.0), 0.24, 0.26, M['armor'], bevel=0.04)
                beam("boom chord top", (0.3, sy_ * 0.5, 0.78), (Lb - 0.3, sy_ * 0.5, 0.30), 0.18, 0.20, M['armor'], bevel=0.03)
            n = 6
            for i in range(n):
                x0 = 0.7 + i * (Lb - 1.7) / n
                x1 = x0 + (Lb - 1.7) / n
                for sy_ in (-1, 1):
                    rod("boom lattice", (x0, sy_ * 0.62, 0.0), (x1, -sy_ * 0.02, 0.20), 0.085, M['dark'], seg=8)
                    rod("boom lattice", (x0, sy_ * 0.30, 0.62), (x1, -sy_ * 0.25, 0.25), 0.075, M['dark'], seg=8)
                beam("boom rung", (x0, -0.62, 0.0), (x0, 0.62, 0.0), 0.12, 0.12, M['dark'], bevel=0.02)
            cyl("boom tip sheave", (Lb, 0.0, 0.05), 0.58, 0.42, M['dark'], rot=(math.pi / 2, 0, 0), seg=20, bevel=0.04)
            cyl("boom tip hub", (Lb, 0.0, 0.05), 0.24, 0.5, M['brass'], rot=(math.pi / 2, 0, 0), seg=14, bevel=0.03)
            # hoist rope down from tip and along the boom
            rod("hoist rope", (Lb, 0.0, -0.5), (Lb, 0.0, -10.4), 0.055, M['dark'], seg=8, bevel=0.0)
            box("hook block", (Lb, 0.0, -10.75), (0.85, 0.5, 0.95), M['hazard'], bevel=0.10)
            cyl("hook sheave", (Lb, 0.0, -10.75), 0.33, 0.58, M['dark'], rot=(math.pi / 2, 0, 0), seg=16, bevel=0.03)
            tube("hook", [(Lb, 0.0, -11.25), (Lb, 0.0, -11.85), (Lb + 0.42, 0.0, -12.0),
                          (Lb + 0.56, 0.0, -11.65), (Lb + 0.22, 0.0, -11.5)], 0.13, M['brass'], seg=10)
            tube("boom rope", [(Lb - 0.15, 0.0, 0.38), (Lb * 0.55, 0.0, 0.62), (0.9, 0.0, 0.42)], 0.05, M['dark'], seg=8)
    return g


build_crane("crane", 15.35, -6.0, DECK_Z, 0.20)

# bow deck plating, hatches and bollards
for x in (20.8, 22.6, 24.4):
    box("bow deck seam", (x, 0.0, DECK_Z + 0.02), (0.18, 12.6 - (x - 20.8) * 1.3, 0.05), M['dark'], bevel=0.01)
for sy in (-1, 1):
    box("bow hatch", (19.9, sy * 6.9, DECK_Z + 0.14), (2.3, 2.5, 0.28), M['steel_light'], bevel=0.08)
    box("bow hatch rim", (19.9, sy * 6.9, DECK_Z + 0.06), (2.7, 2.9, 0.14), M['dark'], bevel=0.04)
    bolts_line("bow hatch bolt", (18.9, sy * 6.9, DECK_Z + 0.29), (20.9, sy * 6.9, DECK_Z + 0.29), 4, normal=(0, 0, 1), r=0.08, h=0.12)
    box("bow hazard", (22.4, sy * 8.5, DECK_Z + 0.03), (3.2, 0.30, 0.06), M['hazard'], bevel=0.01)
    for bx in (18.9, 21.9):
        cyl("bollard", (bx, sy * 8.9, DECK_Z + 0.42), 0.24, 0.85, M['dark'], seg=12, bevel=0.04)
        box("bollard bar", (bx, sy * 8.9, DECK_Z + 0.72), (0.9, 0.16, 0.16), M['dark'], bevel=0.03)

# foredeck: anchor winch and cargo
g = group("foredeck", (19.3, 0.0, DECK_Z))
with at(g):
    box("winch frame", (0.0, 0.0, 0.25), (3.6, 3.4, 0.50), M['steel'], bevel=0.08)
    for sy_ in (-1.35, 1.35):
        box("winch cheek", (0.0, sy_, 0.95), (1.5, 0.32, 1.5), M['armor_red'], bevel=0.08)
    cyl("winch drum", (0.0, 0.0, 0.98), 0.62, 2.45, M['dark'], rot=(math.pi / 2, 0, 0), seg=20, bevel=0.04)
    for k in range(7):
        cyl("winch cable", (-0.5 + k * 0.165, 0.0, 0.98), 0.70, 0.09, M['rust'], rot=(math.pi / 2, 0, 0), seg=20, bevel=0.01)
    cyl("winch gear", (0.0, 1.72, 0.98), 0.55, 0.24, M['brass'], rot=(math.pi / 2, 0, 0), seg=22, bevel=0.04)
    box("winch motor", (-1.3, 0.15, 0.95), (1.1, 1.15, 1.05), M['dark'], bevel=0.10)
    tube("anchor chain", [(0.4, 0.0, 1.55), (2.2, 0.0, 1.2), (3.4, 0.0, 0.45), (4.4, 0.0, 0.15)], 0.11, M['dark'], seg=8)
    # foredeck cargo
    box("cargo hatch", (-1.9, 0.0, 0.18), (2.4, 4.2, 0.36), M['steel_light'], bevel=0.08)
    box("cargo hatch rib", (-1.9, 0.0, 0.39), (0.22, 4.0, 0.14), M['dark'], bevel=0.02)
# crates and barrels around the deck
crate(11.4, 2.6, DECK_Z, s=1.7, h=1.5, rot=0.2, mat=M['wood'])
crate(11.9, 2.3, DECK_Z + 1.5, s=1.2, h=1.1, rot=0.5, mat=M['wood'])
barrel(9.6, 3.0, DECK_Z, r=0.55, h=1.45)
barrel(8.6, 3.1, DECK_Z, r=0.55, h=1.45)
crate(-7.0, 2.2, DECK_Z, s=1.3, h=1.3, rot=0.3, mat=M['armor_green'])
crate(-6.8, -2.6, DECK_Z, s=1.4, h=1.2, rot=-0.2, mat=M['wood'])
barrel(-7.3, -0.2, DECK_Z, r=0.5, h=1.35)
barrel(-6.2, -4.2, DECK_Z, r=0.5, h=1.35)
# fuel bowsers on the aft deck centre
for sy_, fx in [(-1, -8.4), (1, -8.4)]:
    cyl("fuel tank", (fx, sy_ * 2.2, DECK_Z + 0.85), 0.85, 3.6, M['armor_red'] if sy_ < 0 else M['steel'], rot=(0, math.pi / 2, 0), seg=20, bevel=0.08)
    for k in (-1.35, 1.35):
        box("tank saddle", (fx + k, sy_ * 2.2, DECK_Z + 0.30), (0.34, 1.9, 0.60), M['dark'], bevel=0.05)
    cyl("tank cap", (fx - 0.9, sy_ * 2.2, DECK_Z + 1.78), 0.24, 0.22, M['brass'], seg=14, bevel=0.03)
    tube("tank line", [(fx + 1.8, sy_ * 2.2, DECK_Z + 0.9), (fx + 2.7, sy_ * 2.2, DECK_Z + 0.5),
                       (fx + 2.7, sy_ * 2.2, DECK_Z + 0.12)], 0.10, M['dark'], seg=8)

# deck floodlight poles at the corners
for sx in (-1, 1):
    for sy in (-1, 1):
        px_, py_ = sx * 19.6, sy * 8.7
        cyl("deck pole", (px_, py_, DECK_Z + 2.1), 0.14, 4.2, M['steel'], seg=12, bevel=0.03)
        box("pole arm", (px_, py_ - sy * 0.55, DECK_Z + 4.2), (0.16, 1.25, 0.16), M['dark'], bevel=0.03)
        cyl("pole lamp", (px_, py_ - sy * 1.20, DECK_Z + 4.05), 0.34, 0.55, M['dark'], rot=(math.pi / 2, 0, 0), seg=14, bevel=0.04)
        cyl("pole lens", (px_, py_ - sy * 1.48, DECK_Z + 4.05), 0.28, 0.08, M['window_cool'], rot=(math.pi / 2, 0, 0), seg=14, bevel=0.02)

# deck perimeter railings (with openings at the bow ramp and stern ramp)
for sy in (-1, 1):
    railing("deck rail", [(-20.0, sy * 9.42), (21.3, sy * 9.42)], DECK_Z + 0.05, h=1.15, gap=2.4)
    railing("deck rail", [(21.3, sy * 9.42), (21.3, sy * 2.4)], DECK_Z + 0.05, h=1.15, gap=2.2)
railing("deck rail", [(-20.0, -6.8), (-20.0, 6.8)], DECK_Z + 0.05, h=1.15, gap=2.3)

# cables between the tower mast and the bays / deck
tube("cable", [(-1.0, 1.5, DECK_Z + 14.6), (-5.6, 4.8, DECK_Z + 10.2), (-11.0, 6.5, DECK_Z + 4.4)], 0.05, M['rubber'], seg=6)
tube("cable", [(-1.0, 1.5, DECK_Z + 14.0), (4.4, 5.2, DECK_Z + 10.4), (7.9, 6.5, DECK_Z + 4.5)], 0.05, M['rubber'], seg=6)
tube("cable", [(4.6, 3.9, DECK_Z + 9.7), (8.2, 4.3, DECK_Z + 7.0), (11.4, 3.4, DECK_Z + 2.2)], 0.045, M['rubber'], seg=6)

# a small salvage camp at the crawler's stern (crates, barrels, canopy)
for i, (cx_, cy_, ang) in enumerate([(-30.5, -6.0, 0.3), (-31.4, -3.2, -0.4), (-29.8, 2.0, 0.8)]):
    crate(cx_, cy_, hfn(cx_, cy_), s=1.5, h=1.4, rot=ang, mat=M['wood'])
    crate(cx_ + 0.4, cy_ + 0.3, hfn(cx_, cy_) + 1.4, s=1.0, h=0.9, rot=ang + 0.5, mat=M['wood'])
for (bx_, by_) in [(-32.2, -4.6), (-31.0, 0.3), (-29.2, -1.4)]:
    barrel(bx_, by_, hfn(bx_, by_), r=0.5, h=1.35, mat=M['rust'])
rod("camp pole", (-33.2, -7.5, hfn(-33.2, -7.5)), (-33.2, -7.5, hfn(-33.2, -7.5) + 3.4), 0.11, M['dark'], seg=8)
rod("camp pole", (-29.6, -9.2, hfn(-29.6, -9.2)), (-29.6, -9.2, hfn(-29.6, -9.2) + 3.4), 0.11, M['dark'], seg=8)
box("camp canopy", (-31.4, -8.35, hfn(-31.4, -8.35) + 3.45), (4.4, 2.2, 0.10), M['canvas'], rot=(0.10, 0, 0.25), bevel=0.03)
# warm camp lantern
cyl("camp lantern", (-31.4, -8.1, hfn(-31.4, -8.1) + 3.05), 0.16, 0.34, M['window'], seg=12, bevel=0.03)

# ---------------------------------------------------------------- sky + cameras
E.setup_sky(elev=8.5, az=84.0, sun_energy=12.5, sun_color=(1.0, 0.60, 0.32), sky_strength=0.13,
            fill_energy=240.0, fill_loc=(-60, 50, 60), rim_energy=650.0,
            rim_loc=(40, -60, 30), rim_target=(0, 0, 12), exposure=-0.25)

E.make_cam("cam_hero", (-52.0, -83.0, 27.0), (1.0, 0.0, 13.0), lens=46.0)
E.make_cam("cam_side", (0.0, -108.0, 15.0), (1.0, 0.0, 13.0), lens=52.0)
E.make_cam("cam_front", (92.0, 38.0, 23.0), (0.0, 0.0, 12.5), lens=54.0)
plan = E.make_cam("cam_plan", (1.5, 0.0, 160.0), (1.5, 0.0, 0.0), lens=50.0, ortho=72.0)
plan.constraints.clear()
plan.rotation_euler = (0, 0, 0)
vtt = E.make_cam("cam_vtt", (1.0, 0.0, 160.0), (1.0, 0.0, 0.0), lens=50.0, ortho=62.0)
vtt.constraints.clear()
vtt.rotation_euler = (0, 0, 0)
scene.camera = bpy.data.objects["cam_hero"]

E.setup_render(samples=56, size=1500, exposure=-0.25, threshold=0.025)

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "crawler-diorama.blend"))
print("SCENE_DONE objects=%d" % len(bpy.data.objects))
