"""Modern APC (amphibious): 8x8 armoured personnel carrier diorama.
    blender -b -P apc_scene.py
Writes files/apc-diorama.blend
"""
import bpy, bmesh, math, random, os, sys
from mathutils import Vector, Matrix, Euler
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import arena_lib as L
import mech_env as E
from arena_lib import M, TAU, box, disc, crate, barrel, bush, tree, rock, blob, patch

D = math.radians
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "files")
os.makedirs(OUT, exist_ok=True)
random.seed(31)

bpy.ops.wm.read_factory_settings(use_empty=True)
L.build_materials()
scene = bpy.context.scene
scene.unit_settings.system = 'METRIC'


# ------------------------------------------------------------------ materials
def camo(name, c1, c2, c3, scale=1.0, rough=0.52, metal=0.3, bump=0.35, bump_scale=24.0):
    m, nt, out = L.mat_new(name)
    g = nt.nodes.new('ShaderNodeNewGeometry')
    p = g.outputs['Position']
    n = L.noise(nt, p, scale, 6.0, 0.55, dist=0.5)
    col = L.ramp(nt, n.outputs['Fac'], [(0.40, (*c1, 1)), (0.52, (*c2, 1)), (0.64, (*c3, 1))])
    b = nt.nodes.new('ShaderNodeBsdfPrincipled')
    L.inp(b, Roughness=rough, Metallic=metal)
    nt.links.new(col, b.inputs['Base Color'])
    bn = L.noise(nt, p, bump_scale, 5.0, 0.6)
    bu = nt.nodes.new('ShaderNodeBump')
    L.inp(bu, Strength=bump, Distance=0.02)
    nt.links.new(bn.outputs['Fac'], bu.inputs['Height'])
    nt.links.new(bu.outputs['Normal'], b.inputs['Normal'])
    nt.links.new(b.outputs['BSDF'], out.inputs['Surface'])
    return m


M['camo'] = camo("apc camo olive", (0.038, 0.048, 0.023), (0.070, 0.078, 0.034),
                 (0.034, 0.030, 0.020), scale=1.1)
M['camo_dk'] = camo("apc camo dark", (0.024, 0.030, 0.017), (0.050, 0.056, 0.028),
                    (0.022, 0.021, 0.016), scale=1.5)
M['plate'] = L.textured("apc plate", (0.066, 0.076, 0.044, 1), (0.140, 0.146, 0.088, 1),
                        scale=2.2, rough=0.5, metal=0.35, bump=0.35, bump_scale=26.0)
M['steel'] = L.textured("apc steel", (0.035, 0.036, 0.038, 1), (0.115, 0.108, 0.098, 1),
                        scale=5.0, rough=0.45, metal=0.85, bump=0.5, bump_scale=30.0)
M['steel_dk'] = L.textured("apc steel dark", (0.016, 0.016, 0.018, 1), (0.055, 0.052, 0.048, 1),
                           scale=5.0, rough=0.52, metal=0.8, bump=0.5, bump_scale=30.0)
M['rubber'] = L.textured("apc rubber", (0.012, 0.012, 0.012, 1), (0.045, 0.044, 0.042, 1),
                         scale=4.0, rough=0.9, metal=0.0, bump=0.9, bump_scale=36.0)
M['glass'] = L.textured("apc glass", (0.012, 0.020, 0.028, 1), (0.05, 0.08, 0.10, 1),
                        scale=2.0, rough=0.05, metal=0.3, bump=0.05)
M['rust'] = L.textured("apc rust", (0.150, 0.070, 0.028, 1), (0.285, 0.140, 0.055, 1),
                       scale=2.4, rough=0.92, metal=0.15, bump=0.8, bump_scale=20.0)
M['lamp_w'] = L.textured("apc lamp warm", (0.90, 0.75, 0.45, 1), (1.0, 0.90, 0.65, 1),
                         scale=1.0, rough=0.15, metal=0.0, emissive=(1.0, 0.80, 0.50), emit=28.0)
M['lamp_r'] = L.textured("apc lamp red", (0.60, 0.05, 0.02, 1), (0.9, 0.10, 0.04, 1),
                         scale=1.0, rough=0.2, metal=0.0, emissive=(1.0, 0.10, 0.03), emit=9.0)
M['canvas'] = L.textured("apc canvas", (0.050, 0.055, 0.030, 1), (0.110, 0.110, 0.065, 1),
                         scale=2.0, rough=0.95, metal=0.0, bump=0.6, bump_scale=40.0)
M['brass'] = L.textured("apc brass", (0.25, 0.16, 0.06, 1), (0.55, 0.40, 0.16, 1),
                        scale=4.0, rough=0.35, metal=0.9)


# ------------------------------------------------------------------ geometry helpers
def bm_obj(bm, name, mat, bevel=0.0, smooth=False):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return L.mesh_obj(bm, name, mat, bevel=bevel, smooth=smooth, mods=False)


def cube_bm(bm, centre, size, rot=(0, 0, 0)):
    T = Matrix.Translation(centre)
    R = Euler(rot, 'XYZ').to_matrix().to_4x4()
    S = Matrix.Diagonal((size[0], size[1], size[2], 1.0))
    bmesh.ops.create_cube(bm, size=1.0, matrix=T @ R @ S)


def tube_bm(bm, p0, p1, r0, r1=None, seg=10, caps=True):
    if r1 is None:
        r1 = r0
    p0 = Vector(p0)
    p1 = Vector(p1)
    d = p1 - p0
    if d.length < 1e-6:
        return
    w = d.normalized()
    ref = Vector((0, 0, 1)) if abs(w.z) < 0.92 else Vector((1, 0, 0))
    u = w.cross(ref).normalized()
    v = w.cross(u).normalized()
    ra, rb = [], []
    for i in range(seg):
        a = TAU * i / seg
        off = u * math.cos(a) + v * math.sin(a)
        ra.append(bm.verts.new(p0 + off * r0))
        rb.append(bm.verts.new(p1 + off * r1))
    for i in range(seg):
        j = (i + 1) % seg
        bm.faces.new((ra[i], ra[j], rb[j], rb[i]))
    if caps:
        bm.faces.new(list(reversed(ra)))
        bm.faces.new(rb)


def tube(p0, p1, r0, r1=None, mat=None, seg=10, name="tube", caps=True):
    bm = L.bm_new()
    tube_bm(bm, p0, p1, r0, r1, seg, caps)
    return bm_obj(bm, name, mat or M['steel'], smooth=True)


def cube(centre, size, mat, rot=(0, 0, 0), name="part", bevel=0.012):
    bm = L.bm_new()
    cube_bm(bm, centre, size, rot)
    return bm_obj(bm, name, mat, bevel=bevel)


def studs(xz, y, sy, mat=None, r=0.030, h=0.038, name="bolts"):
    bm = L.bm_new()
    for (x, z) in xz:
        tube_bm(bm, (x, y, z), (x, y + sy * h, z), r, r * 0.85, 6)
    return bm_obj(bm, name, mat or M['steel_dk'], smooth=True)


def loft(name, stations, mat, bevel=0.03, smooth=False):
    bm = L.bm_new()
    rings = [[bm.verts.new(p) for p in st] for st in stations]
    n = len(stations[0])
    for a, b in zip(rings[:-1], rings[1:]):
        for i in range(n):
            j = (i + 1) % n
            bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])
    return bm_obj(bm, name, mat, bevel=bevel, smooth=smooth)


def upper_sec(x, zb, zt, wb, wt, ch=0.14):
    return [(x, -wb, zb), (x, wb, zb), (x, wb, zb + 0.10),
            (x, wt + ch, zt - ch), (x, wt, zt),
            (x, -wt, zt), (x, -(wt + ch), zt - ch), (x, -wb, zb + 0.10)]


def lower_sec(x, zb, zt, w):
    return [(x, -w, zt), (x, w, zt), (x, w, zb + 0.22), (x, w * 0.84, zb),
            (x, -w * 0.84, zb), (x, -w, zb + 0.22)]


def oval_patch(cx, cy, rx, ry, z, seed=0, mat=None, n=56, jitter=0.20, name="ground patch"):
    rng = random.Random(seed)
    bm = L.bm_new()
    rim = []
    for i in range(n):
        a = TAU * i / n
        k = 1.0 - jitter * rng.random()
        rim.append(bm.verts.new((cx + math.cos(a) * rx * k, cy + math.sin(a) * ry * k, z)))
    hub = bm.verts.new((cx, cy, z))
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((hub, rim[i], rim[j]))
    return bm_obj(bm, name, mat or M['dirt'])


def side_y(z):
    """Half-width of the upper hull side at height z (full-width stations)."""
    if z <= 1.40:
        return 1.30
    if z <= 2.20:
        return 1.30 - (z - 1.40) * (0.13 / 0.80)
    return 1.17 - (z - 2.20) * (0.14 / 0.14)


# ------------------------------------------------------------------ hull
UPPER = [
    (-4.26, 1.34, 2.12, 1.10, 0.86),
    (-4.12, 1.30, 2.28, 1.26, 0.98),
    (-3.95, 1.30, 2.34, 1.30, 1.03),
    (2.30, 1.30, 2.34, 1.30, 1.03),
    (3.05, 1.32, 2.26, 1.28, 0.92),
    (3.80, 1.38, 1.84, 1.20, 0.82),
    (4.36, 1.46, 1.62, 1.00, 0.70),
]
loft("upper hull", [upper_sec(*s) for s in UPPER], M['camo'], bevel=0.035)

LOWER = [
    (-4.22, 0.86, 1.40, 1.02),
    (-4.05, 0.70, 1.40, 1.20),
    (-3.85, 0.64, 1.40, 1.26),
    (3.30, 0.64, 1.40, 1.26),
    (3.85, 0.74, 1.40, 1.20),
    (4.42, 1.02, 1.46, 0.94),
]
loft("lower hull", [lower_sec(*s) for s in LOWER], M['camo_dk'], bevel=0.035)

# rub strip along the waist join
for sy in (-1, 1):
    L.box(0.0, sy * 1.305, 1.34, 7.5, 0.05, 0.08, M['steel_dk'], bevel=0.01, name="waist strip")

# ------------------------------------------------------------------ wheels
RW = 0.62
WW = 0.40
WHEEL_X = [-3.05, -1.55, 1.55, 3.05]
WHEEL_Y = 1.50


def make_wheel(wx, cy, side):
    # tyre carcass: revolved closed profile (radius, y offset)
    prof = [(0.30, -0.13), (0.44, -0.19), (0.56, -WW / 2), (RW - 0.045, -WW / 2 + 0.015),
            (RW, -0.11), (RW, 0.11), (RW - 0.045, WW / 2 - 0.015), (0.56, WW / 2),
            (0.44, 0.19), (0.30, 0.13)]
    n = 28
    bm = L.bm_new()
    rings = []
    for i in range(n):
        a = TAU * i / n
        ca, sa = math.cos(a), math.sin(a)
        rings.append([bm.verts.new((wx + ca * rr, cy + yy, RW + sa * rr)) for rr, yy in prof])
    m = len(prof)
    for i in range(n):
        j = (i + 1) % n
        for k in range(m):
            k2 = (k + 1) % m
            bm.faces.new((rings[i][k], rings[j][k], rings[j][k2], rings[i][k2]))
    bm_obj(bm, "tyre", M['rubber'], smooth=True)
    # tread lugs (two staggered rows)
    bm2 = L.bm_new()
    nl = 20
    for i in range(nl):
        a = TAU * i / nl
        for off, da in ((-0.092, 0.0), (0.092, TAU / nl / 2)):
            aa = a + da
            c = (wx + math.cos(aa) * (RW - 0.008), cy + off, RW + math.sin(aa) * (RW - 0.008))
            cube_bm(bm2, c, (0.10, 0.155, 0.105), (0, -aa, 0))
    bm_obj(bm2, "tread lugs", M['rubber'], bevel=0.008)
    # hub and rim
    tube((wx, cy - 0.12, RW), (wx, cy + 0.12, RW), 0.31, 0.31, M['camo_dk'], seg=20, name="rim")
    outer = cy + side * 0.135
    tube((wx, outer - side * 0.03, RW), (wx, outer, RW), 0.33, 0.30, M['steel'], seg=20, name="rim lip")
    tube((wx, outer, RW), (wx, outer + side * 0.06, RW), 0.13, 0.11, M['brass'], seg=14, name="hub cap")
    # hub studs
    bm3 = L.bm_new()
    for k in range(8):
        a = TAU * k / 8
        px, pz = wx + math.cos(a) * 0.215, RW + math.sin(a) * 0.215
        tube_bm(bm3, (px, outer, pz), (px, outer + side * 0.035, pz), 0.026, 0.022, 6)
    bm_obj(bm3, "hub studs", M['steel_dk'], smooth=True)


def arch(cx, cy, a0, a1, r_in, r_out, y_half, mat, seg=14, name="fender"):
    bm = L.bm_new()
    cols = []
    for i in range(seg + 1):
        a = a0 + (a1 - a0) * i / seg
        ca, sa = math.cos(a), math.sin(a)
        cols.append((
            bm.verts.new((cx + ca * r_out, cy - y_half, RW + sa * r_out)),
            bm.verts.new((cx + ca * r_out, cy + y_half, RW + sa * r_out)),
            bm.verts.new((cx + ca * r_in, cy + y_half, RW + sa * r_in)),
            bm.verts.new((cx + ca * r_in, cy - y_half, RW + sa * r_in)),
        ))
    for a, b in zip(cols[:-1], cols[1:]):
        bm.faces.new((a[0], a[1], b[1], b[0]))
        bm.faces.new((a[3], b[3], b[2], a[2]))
        bm.faces.new((a[0], b[0], b[3], a[3]))
        bm.faces.new((a[1], a[2], b[2], b[1]))
    bm.faces.new(cols[0])
    bm.faces.new(list(reversed(cols[-1])))
    return bm_obj(bm, name, mat, bevel=0.012)


for wx in WHEEL_X:
    for sy in (-1, 1):
        cy = sy * WHEEL_Y
        make_wheel(wx, cy, sy)
        # wheel arch / mudguard
        arch(wx, cy, D(22), D(158), 0.68, 0.755, 0.25, M['camo_dk'])
        # mud flaps
        L.box(wx - 0.66, cy, 0.46, 0.05, 0.44, 0.54, M['rubber'], bevel=0.012, name="mud flap")
        L.box(wx + 0.66, cy, 0.82, 0.05, 0.44, 0.16, M['rubber'], bevel=0.012, name="front flap")
        # axle, differential, suspension arms
    tube((wx, -1.30, RW), (wx, 1.30, RW), 0.075, 0.075, M['steel_dk'], seg=12, name="axle")
    L.box(wx, 0.0, RW - 0.17, 0.36, 0.52, 0.34, M['steel_dk'], bevel=0.03, name="diff")
    for sy in (-1, 1):
        tube((wx - 0.28, sy * 0.95, 0.80), (wx, sy * 1.42, 0.64), 0.045, 0.045, M['steel'], seg=8, name="susp arm")
        tube((wx + 0.28, sy * 0.95, 0.80), (wx, sy * 1.42, 0.64), 0.045, 0.045, M['steel'], seg=8, name="susp arm")

# ------------------------------------------------------------------ bilge keels
for sy in (-1, 1):
    L.box(-0.3, sy * 1.14, 0.62, 6.7, 0.08, 0.34, M['steel_dk'], bevel=0.02, name="bilge keel")
    for x in (-3.0, -1.5, 0.0, 1.5, 2.6):
        L.box(x, sy * 1.13, 0.60, 0.12, 0.26, 0.38, M['steel'], bevel=0.02, name="keel rib")

# ------------------------------------------------------------------ hull side details
for sy in (-1, 1):
    # upper side applique armour plates (above the wheels)
    for cx, pw in ((-2.95, 1.45), (-1.25, 1.55), (1.25, 1.55), (2.65, 0.78)):
        py = side_y(1.94) + 0.035
        L.box(cx, sy * py, 1.72, pw, 0.06, 0.44, M['plate'], bevel=0.015, name="side plate")
        # corner bolts + rust weep below
        studs([(cx - pw / 2 + 0.09, 2.10), (cx + pw / 2 - 0.09, 2.10),
               (cx - pw / 2 + 0.09, 1.78), (cx + pw / 2 - 0.09, 1.78)],
              sy * (py + 0.03), sy, M['steel_dk'])
        L.box(cx + pw * 0.22, sy * (py + 0.02), 1.44, 0.07, 0.02, 0.30, M['rust'], bevel=0.005, name="rust")

    # side doors (centre)
    dy = sy * 1.30
    L.box(0.45, dy, 0.98, 0.92, 0.06, 1.14, M['camo_dk'], bevel=0.02, name="side door")
    L.box(0.45, sy * 1.335, 1.00, 0.84, 0.03, 0.14, M['plate'], bevel=0.01, name="door frame")
    L.box(0.45, sy * 1.345, 1.86, 0.36, 0.05, 0.16, M['steel_dk'], bevel=0.01, name="vision frame")
    L.box(0.45, sy * 1.36, 1.88, 0.28, 0.03, 0.10, M['glass'], bevel=0.005, name="vision block")
    for hz in (1.10, 1.55, 2.00):
        tube((0.93, sy * 1.35, hz), (0.93, sy * 1.35, hz + 0.14), 0.036, 0.036, M['steel'], seg=8, name="hinge")
    tube((0.10, sy * 1.37, 1.50), (0.10, sy * 1.37, 1.74), 0.022, 0.022, M['steel'], seg=8, name="handle")
    tube((0.10, sy * 1.34, 1.50), (0.10, sy * 1.37, 1.50), 0.018, 0.018, M['steel'], seg=6, name="handle post")
    tube((0.10, sy * 1.34, 1.74), (0.10, sy * 1.37, 1.74), 0.018, 0.018, M['steel'], seg=6, name="handle post")
    L.box(0.45, sy * 1.40, 0.80, 0.62, 0.22, 0.05, M['steel'], bevel=0.01, name="door step")
    L.box(0.62, sy * 1.315, 1.02, 0.06, 0.02, 0.42, M['rust'], bevel=0.005, name="rust")

    # vertical panel seams
    for sx in (-3.45, -2.15, -0.85, 1.65, 2.95):
        L.box(sx, sy * (side_y(1.80) + 0.012), 1.78, 0.05, 0.03, 0.84, M['steel_dk'], bevel=0.004, name="seam")
    # horizontal seam
    L.box(-0.8, sy * (side_y(2.16) + 0.012), 2.15, 6.6, 0.03, 0.045, M['steel_dk'], bevel=0.004, name="seam")

    # grab rail above the wheels
    ry = sy * (side_y(2.02) + 0.075)
    tube((-3.55, ry, 2.04), (2.85, ry, 2.04), 0.024, 0.024, M['steel'], seg=8, name="grab rail")
    for rx in (-3.5, -2.2, -0.9, 0.4, 1.7, 2.8):
        tube((rx, sy * (side_y(2.02) + 0.01), 2.04), (rx, ry, 2.04), 0.018, 0.018, M['steel'], seg=6, name="rail post")

    # rust streaks below rail posts
    for rx, rz in ((-3.2, 1.94), (-1.9, 1.86), (0.9, 1.95), (2.2, 1.88)):
        L.box(rx, sy * (side_y(rz) + 0.02), rz - 0.16, 0.05, 0.02, 0.32, M['rust'], bevel=0.004, name="rust")

# exhaust (left rear)
L.box(-3.35, -1.40, 1.56, 1.0, 0.22, 0.30, M['steel'], bevel=0.05, name="muffler")
for k in range(4):
    L.box(-3.72 + k * 0.24, -1.52, 1.60, 0.15, 0.03, 0.22, M['steel_dk'], bevel=0.008, name="heat shield")
tube((-3.86, -1.40, 1.70), (-4.10, -1.36, 1.84), 0.060, 0.060, M['steel_dk'], seg=10, name="exhaust pipe")
tube((-4.10, -1.36, 1.84), (-4.10, -1.36, 2.30), 0.060, 0.066, M['steel_dk'], seg=10, name="exhaust stack")
tube((-4.10, -1.36, 2.30), (-4.06, -1.36, 2.42), 0.066, 0.074, M['rust'], seg=10, name="exhaust tip")
L.box(-4.04, -1.335, 1.86, 0.14, 0.05, 0.42, M['steel_dk'], bevel=0.01, name="exhaust bracket")

# pioneer tools and tow cable on the hull sides
yL = -(side_y(1.60) + 0.085)
for (x0, x1, z0, z1) in ((-3.50, -2.10, 1.58, 1.50), (-2.10, -0.70, 1.50, 1.57),
                         (-0.70, 0.70, 1.57, 1.50), (0.70, 2.10, 1.50, 1.57),
                         (2.10, 2.70, 1.57, 1.56)):
    tube((x0, yL, z0), (x1, yL, z1), 0.022, 0.022, M['steel_dk'], seg=8, name="tow cable")
for cx in (-3.55, 2.74):
    L.box(cx, yL + 0.04, 1.50, 0.10, 0.10, 0.16, M['steel'], bevel=0.015, name="cable eye")
yR = side_y(1.80) + 0.085
for (tx0, tx1, tz) in ((-1.55, -0.55, 1.88), (-3.30, -2.10, 1.90)):
    tube((tx0, yR, tz), (tx1, yR, tz), 0.024, 0.024, M['wood'], seg=8, name="tool shaft")
for cx in (-1.42, -0.72, -3.15, -2.28):
    L.box(cx, yR - 0.02, 1.83, 0.07, 0.07, 0.13, M['steel_dk'], bevel=0.012, name="tool clamp")
L.box(-0.50, yR, 1.80, 0.24, 0.035, 0.19, M['steel'], bevel=0.02, name="shovel blade")
L.box(-2.02, yR, 1.84, 0.09, 0.045, 0.26, M['steel'], bevel=0.02, name="pick head")

# side ladder (right rear)
for ly in (0.72, 1.02):
    tube((-3.88, ly, 0.92), (-3.88, ly, 2.32), 0.022, 0.022, M['steel'], seg=8, name="ladder rail")
    L.box(-3.88, ly, 2.30, 0.05, 0.05, 0.06, M['steel_dk'], bevel=0.01, name="ladder bracket")
for lz in (1.16, 1.46, 1.76, 2.06):
    tube((-3.88, 0.72, lz), (-3.88, 1.02, lz), 0.018, 0.018, M['steel'], seg=6, name="ladder rung")

# ------------------------------------------------------------------ hull top edges / bow details
# glacis trim vane (sloped plate on the bow wedge)
GA = D(26.0)
bm = L.bm_new()
cube_bm(bm, (3.70, 0.0, 1.98), (1.42, 1.34, 0.06), (0, GA, 0))
for ry in (-0.46, 0.0, 0.46):
    cube_bm(bm, (3.70, ry, 2.02), (1.36, 0.07, 0.07), (0, GA, 0))
bm_obj(bm, "trim vane", M['camo_dk'], bevel=0.012)
for sy in (-1, 1):
    tube((3.08, sy * 0.48, 2.27), (3.08, sy * 0.48 + 0.14, 2.27), 0.04, 0.04, M['steel'], seg=8, name="vane hinge")
    tube((3.08, sy * 0.48, 2.27), (3.08, sy * 0.48, 2.27), 0.04, 0.04, M['steel'], seg=8, name="vane hinge")

# driver vision blocks on the glacis
for vy in (-0.32, 0.0, 0.32):
    cube((3.36, vy, 2.13), (0.36, 0.21, 0.08), M['steel_dk'], (0, D(29.0), 0), name="vision frame")
    cube((3.39, vy, 2.155), (0.24, 0.15, 0.04), M['glass'], (0, D(29.0), 0), name="vision glass")

# headlights in armoured housings with brush guards
for sy in (-1, 1):
    hy = sy * 0.62
    tube((4.00, hy, 1.71), (4.20, hy, 1.62), 0.165, 0.16, M['camo_dk'], seg=18, name="lamp housing")
    tube((4.20, hy, 1.62), (4.226, hy, 1.611), 0.140, 0.140, M['lamp_w'], seg=18, name="headlight")
    tube((4.23, hy - 0.16, 1.79), (4.31, hy - 0.16, 1.67), 0.015, 0.015, M['steel_dk'], seg=6, name="lamp guard")
    tube((4.25, hy, 1.80), (4.32, hy, 1.68), 0.015, 0.015, M['steel_dk'], seg=6, name="lamp guard")
    tube((4.26, hy + 0.16, 1.80), (4.33, hy + 0.16, 1.67), 0.015, 0.015, M['steel_dk'], seg=6, name="lamp guard")

# tow hooks and winch fairlead at the bow
for sy in (-1, 1):
    L.box(4.38, sy * 0.36, 1.02, 0.14, 0.14, 0.18, M['steel'], bevel=0.03, name="tow hook")
    tube((4.47, sy * 0.36, 1.10), (4.53, sy * 0.36, 1.12), 0.055, 0.045, M['steel_dk'], seg=10, name="tow eye")
L.box(4.42, 0.0, 1.06, 0.10, 0.50, 0.34, M['steel_dk'], bevel=0.02, name="fairlead")
tube((4.49, -0.20, 1.16), (4.49, 0.20, 1.16), 0.045, 0.045, M['steel'], seg=10, name="fairlead roller")
tube((4.49, -0.20, 1.33), (4.49, 0.20, 1.33), 0.045, 0.045, M['steel'], seg=10, name="fairlead roller")

# ------------------------------------------------------------------ roof
L.box(-0.82, 0.0, 2.335, 5.75, 2.04, 0.05, M['camo_dk'], bevel=0.02, name="roof plate")

# troop hatches (two rectangular roof hatches with hinges, handles, periscopes)
for hx in (-0.95, -2.42):
    L.box(hx, 0.0, 2.385, 1.04, 1.16, 0.07, M['camo_dk'], bevel=0.02, name="roof hatch")
    L.box(hx - 0.54, 0.0, 2.40, 0.07, 0.62, 0.08, M['steel'], bevel=0.01, name="hatch hinge")
    tube((hx + 0.28, -0.18, 2.455), (hx + 0.28, 0.18, 2.455), 0.022, 0.022, M['steel'], seg=8, name="hatch handle")
    for py in (-0.30, 0.0, 0.30):
        cube((hx - 0.70, py, 2.43), (0.13, 0.22, 0.10), M['steel_dk'], (0, D(-18.0), 0), name="periscope frame")
        cube((hx - 0.735, py, 2.446), (0.04, 0.16, 0.06), M['glass'], (0, D(-18.0), 0), name="periscope glass")
    for (px, pz) in ((hx - 0.42, 2.385), (hx + 0.42, 2.385), (hx - 0.42, 2.385), (hx + 0.42, 2.385)):
        pass

# driver and commander round hatches
for hy in (-0.52, 0.52):
    tube((2.42, hy, 2.385), (2.42, hy, 2.45), 0.29, 0.27, M['camo_dk'], seg=20, name="driver hatch")
    L.box(2.72, hy, 2.40, 0.10, 0.30, 0.07, M['steel'], bevel=0.012, name="hatch hinge")
    tube((2.26, hy - 0.09, 2.47), (2.26, hy + 0.09, 2.47), 0.02, 0.02, M['steel'], seg=8, name="hatch handle")
    # forward periscope
    cube((2.82, hy, 2.44), (0.14, 0.26, 0.10), M['steel_dk'], (0, D(-22.0), 0), name="driver periscope")
    cube((2.85, hy, 2.458), (0.04, 0.20, 0.06), M['glass'], (0, D(-22.0), 0), name="driver visor")

# ------------------------------------------------------------------ remote weapon station
RWSX = 0.72
tube((RWSX, 0.0, 2.385), (RWSX, 0.0, 2.50), 0.52, 0.47, M['steel'], seg=24, name="turret ring")
L.box(RWSX, 0.0, 2.50, 0.94, 0.84, 0.15, M['camo_dk'], bevel=0.03, name="carousel")
L.box(RWSX - 0.02, 0.02, 2.65, 0.76, 0.64, 0.34, M['camo'], bevel=0.06, name="rws body")
cube((RWSX + 0.36, 0.02, 2.84), (0.24, 0.60, 0.08), M['camo_dk'], (0, D(38.0), 0), name="rws glacis")
L.box(RWSX + 0.06, 0.02, 2.99, 0.34, 0.36, 0.05, M['camo_dk'], bevel=0.015, name="rws roof")
# gun on the right side of the station
tube((RWSX + 0.10, -0.37, 2.82), (RWSX + 0.62, -0.37, 2.82), 0.06, 0.05, M['steel_dk'], seg=12, name="gun cradle")
tube((RWSX + 0.55, -0.37, 2.82), (RWSX + 2.65, -0.37, 2.82), 0.036, 0.030, M['steel_dk'], seg=12, name="barrel")
tube((RWSX + 0.66, -0.37, 2.82), (RWSX + 1.28, -0.37, 2.82), 0.058, 0.052, M['camo_dk'], seg=12, name="thermal sleeve")
tube((RWSX + 2.60, -0.37, 2.82), (RWSX + 2.82, -0.37, 2.82), 0.060, 0.060, M['steel_dk'], seg=12, name="muzzle brake")
tube((RWSX + 2.64, -0.37, 2.82), (RWSX + 2.70, -0.37, 2.82), 0.072, 0.072, M['steel_dk'], seg=12, name="muzzle ring")
# ammo box on the left side
L.box(RWSX + 0.02, 0.42, 2.66, 0.40, 0.24, 0.32, M['camo_dk'], bevel=0.025, name="ammo box")
tube((RWSX + 0.22, 0.31, 2.86), (RWSX + 0.30, 0.12, 2.86), 0.05, 0.04, M['brass'], seg=8, name="ammo feed")
# sight on top
L.box(RWSX + 0.30, 0.14, 3.04, 0.28, 0.24, 0.20, M['camo_dk'], bevel=0.02, name="sight")
tube((RWSX + 0.44, 0.14, 3.14), (RWSX + 0.455, 0.14, 3.14), 0.075, 0.07, M['glass'], seg=14, name="sight lens")
# smoke launchers: two clusters of three tubes
for sy in (-1, 1):
    for k in (-1, 0, 1):
        p0 = (RWSX - 0.22 + k * 0.13, sy * 0.44, 2.82)
        p1 = (RWSX - 0.36 + k * 0.13, sy * 0.66, 2.96)
        tube(p0, p1, 0.045, 0.045, M['steel_dk'], seg=10, name="smoke tube")
# short antenna on the station
tube((RWSX - 0.30, 0.24, 2.99), (RWSX - 0.40, 0.24, 3.75), 0.016, 0.007, M['steel_dk'], seg=8, name="rws antenna")

# ------------------------------------------------------------------ roof stowage
# tarpaulin roll at the rear
tube((-2.95, -0.82, 2.62), (-2.95, 0.82, 2.62), 0.21, 0.21, M['canvas'], seg=18, name="tarp roll")
for ty in (-0.46, 0.02, 0.5):
    L.box(-2.95, ty, 2.41, 0.50, 0.055, 0.48, M['steel_dk'], bevel=0.012, name="tarp strap")
# engine grilles
for gy in (-0.52, 0.52):
    L.box(-3.56, gy, 2.385, 0.60, 0.40, 0.06, M['steel_dk'], bevel=0.012, name="grille frame")
    for k in range(4):
        L.box(-3.78 + k * 0.15, gy, 2.45, 0.055, 0.34, 0.03, M['camo_dk'], bevel=0.006, name="grille slat")
# jerry cans
for jx in (-2.02, -2.42):
    L.box(jx, 0.62, 2.385, 0.17, 0.34, 0.46, M['camo_dk'], bevel=0.025, name="jerry can")
    L.box(jx, 0.62, 2.84, 0.10, 0.22, 0.05, M['steel_dk'], bevel=0.012, name="can handle")
    for kz in (2.52, 2.68):
        L.box(jx - 0.09, 0.62, kz, 0.02, 0.26, 0.03, M['steel_dk'], bevel=0.004, name="can rib")
# crates and a rolled camo net
L.crate(-0.28, -0.58, 2.385, s=0.52, h=0.40, rot=0.14, mat=M['camo_dk'])
L.box(1.72, -0.56, 2.385, 0.52, 0.62, 0.24, M['canvas'], bevel=0.05, name="camo net roll")
L.box(1.72, -0.56, 2.385, 0.54, 0.06, 0.27, M['steel_dk'], bevel=0.01, name="net strap")
L.box(1.72, -0.78, 2.385, 0.54, 0.05, 0.27, M['steel_dk'], bevel=0.01, name="net strap")
# mushroom vents
for (vx, vy) in ((1.62, 0.62), (-1.62, -0.15)):
    tube((vx, vy, 2.385), (vx, vy, 2.46), 0.09, 0.08, M['steel_dk'], seg=12, name="vent")
    tube((vx, vy, 2.46), (vx, vy, 2.50), 0.14, 0.13, M['steel_dk'], seg=12, name="vent cap")
# whip antennas
for sy in (-1, 1):
    tube((-3.70, sy * 0.76, 2.34), (-3.70, sy * 0.76, 2.50), 0.055, 0.045, M['steel_dk'], seg=10, name="antenna base")
    tube((-3.70, sy * 0.76, 2.50), (-4.55, sy * 0.94, 5.10), 0.018, 0.006, M['steel_dk'], seg=8, name="antenna whip")
# roof grab handles
for hx in (-1.7, 0.05):
    for sy in (-1, 1):
        tube((hx, sy * 0.88, 2.385), (hx, sy * 0.88, 2.52), 0.018, 0.018, M['steel'], seg=6, name="roof handle")
        tube((hx + 0.34, sy * 0.88, 2.385), (hx + 0.34, sy * 0.88, 2.52), 0.018, 0.018, M['steel'], seg=6, name="roof handle")
        tube((hx, sy * 0.88, 2.52), (hx + 0.34, sy * 0.88, 2.52), 0.018, 0.018, M['steel'], seg=6, name="roof handle")

# ------------------------------------------------------------------ rear
# rear ramp door
L.box(-4.30, 0.0, 1.22, 0.08, 1.24, 1.00, M['camo_dk'], bevel=0.02, name="rear ramp")
L.box(-4.345, 0.0, 1.34, 0.03, 1.10, 0.10, M['plate'], bevel=0.008, name="ramp band")
for hy in (-0.42, 0.0, 0.42):
    tube((-4.335, hy - 0.09, 1.27), (-4.335, hy + 0.09, 1.27), 0.045, 0.045, M['steel'], seg=10, name="ramp hinge")
L.box(-4.35, -0.26, 1.86, 0.03, 0.28, 0.15, M['steel_dk'], bevel=0.008, name="ramp vision frame")
L.box(-4.365, -0.26, 1.88, 0.02, 0.20, 0.09, M['glass'], bevel=0.004, name="ramp vision")
# ladder rungs on the ramp
for ly in (-0.30, 0.30):
    tube((-4.36, ly, 1.40), (-4.36, ly, 2.12), 0.018, 0.018, M['steel'], seg=6, name="ramp ladder rail")
for lz in (1.56, 1.80, 2.04):
    tube((-4.36, -0.30, lz), (-4.36, 0.30, lz), 0.016, 0.016, M['steel'], seg=6, name="ramp rung")
# taillights
for sy in (-1, 1):
    L.box(-4.26, sy * 0.80, 1.34, 0.06, 0.20, 0.13, M['steel_dk'], bevel=0.012, name="tail lamp guard")
    L.box(-4.295, sy * 0.80, 1.36, 0.03, 0.14, 0.08, M['lamp_r'], bevel=0.006, name="taillight")
    L.box(-4.26, sy * 0.80, 1.20, 0.05, 0.16, 0.07, M['lamp_w'], bevel=0.006, name="indicator")
    L.box(-4.25, sy * 0.62, 1.34, 0.05, 0.05, 0.30, M['rust'], bevel=0.004, name="rust")
# water-jet nozzles
for sy in (-1, 1):
    jy = sy * 0.42
    tube((-4.20, jy, 1.00), (-4.50, jy, 1.00), 0.175, 0.165, M['steel_dk'], seg=18, name="water jet")
    tube((-4.49, jy, 1.00), (-4.505, jy, 1.00), 0.125, 0.125, M['steel'], seg=18, name="jet nozzle")
    for k in (-0.08, 0.0, 0.08):
        L.box(-4.52, jy + k, 0.87, 0.03, 0.035, 0.26, M['steel_dk'], bevel=0.006, name="jet guard")
    L.box(-4.42, jy + sy * 0.16, 0.86, 0.28, 0.04, 0.28, M['camo_dk'], bevel=0.012, name="jet deflector")
# tow pintle
L.box(-4.32, 0.0, 0.84, 0.20, 0.24, 0.18, M['steel_dk'], bevel=0.03, name="pintle block")
tube((-4.44, 0.0, 0.93), (-4.56, 0.0, 0.93), 0.05, 0.04, M['steel'], seg=10, name="pintle")

# ------------------------------------------------------------------ environment
random.seed(7)
ground = E.ground_material(name="meadow ground", sand=(0.30, 0.24, 0.16),
                           grass=(0.045, 0.070, 0.020), earth=(0.130, 0.100, 0.058),
                           rock=(0.100, 0.095, 0.088), water_z=-0.45, sand_h=0.42)
terrain, hfn = E.build_terrain(name="terrain", half=260.0, res=210, seed=7, flat_r=11.5,
                               hill_start=25.0, hill_h=13.0, hill_scale=0.024, bump=0.008,
                               water=(-0.6, 0.8), water_dist=12.5, water_depth=2.8,
                               water_z=-0.45, mat=ground)
E.add_water(hfn, half=260.0, water_z=-0.45)

# dirt track running behind the APC
def shore_pt(s, d):
    return (s * 0.8 - d * 0.6, s * 0.6 + d * 0.8)

E.track_ribbon([shore_pt(s, 6.2 + 0.5 * math.sin(s * 0.08)) for s in (-70, -40, -22, -10, 0, 10, 22, 40, 70)],
               hfn, width=4.0, lift=0.035, seed=3)

# wooden jetty reaching into the water
wdir = (-0.6, 0.8)
udir = (0.8, 0.6)
p0 = (wdir[0] * 11.6, wdir[1] * 11.6)
rot_j = math.atan2(udir[1], udir[0])
for k in range(26):
    t = -1.4 + k * 0.40
    px = p0[0] + wdir[0] * t
    py = p0[1] + wdir[1] * t
    if k in (5, 12, 19):
        continue
    L.box(px, py, 0.16, 1.50, 0.30, 0.07, M['wood'], rot=rot_j, bevel=0.012, name="jetty plank")
for t in (-0.8, 2.2, 5.0, 7.8):
    for side in (-1, 1):
        px = p0[0] + wdir[0] * t + udir[0] * 0.68 * side
        py = p0[1] + wdir[1] * t + udir[1] * 0.68 * side
        tube((px, py, -2.6), (px, py, 0.72), 0.09, 0.085, M['wood_dark'], seg=10, name="jetty post")
        L.box(px, py, 0.70, 0.24, 0.24, 0.08, M['wood_dark'], rot=rot_j, bevel=0.015, name="post cap")
L.box(p0[0] + wdir[0] * 8.4 + udir[0] * 0.68, p0[1] + wdir[1] * 8.4 + udir[1] * 0.68, 0.0, 0.22, 0.22, 1.5, M['wood_dark'],
      rot=rot_j, bevel=0.02, name="mooring post")

# trees on the hills
rng = random.Random(11)
for i in range(90):
    a = rng.uniform(0, TAU)
    r = rng.uniform(27.0, 125.0)
    x, y = math.cos(a) * r, math.sin(a) * r
    z = hfn(x, y)
    if z > 0.9:
        L.tree(x, y, z - 0.1, h=rng.uniform(7.0, 12.0), r=rng.uniform(2.6, 4.6), seed=i + 11)

# bushes and scrub
for i in range(190):
    a = rng.uniform(0, TAU)
    r = rng.uniform(6.2, 95.0)
    x, y = math.cos(a) * r, math.sin(a) * r
    z = hfn(x, y)
    if z < -0.40:
        continue
    if z < -0.10:   # reeds near the waterline
        L.bush(x, y, z, s=rng.uniform(0.9, 1.5), seed=i + 40, dark=True)
    else:
        L.bush(x, y, z - 0.03, s=rng.uniform(0.35, 1.1), seed=i + 5)

# rocks and shore stones
for i in range(70):
    a = rng.uniform(0, TAU)
    r = rng.uniform(6.0, 85.0)
    x, y = math.cos(a) * r, math.sin(a) * r
    z = hfn(x, y)
    if z < -0.55:
        continue
    L.rock(x, y, z - 0.04, s=rng.uniform(0.22, 0.95), seed=i + 20)

# a few larger boulders near the shore
for (bx, by, bs) in ((-5.2, 7.0, 0.9), (5.6, 6.2, 0.7), (8.5, 9.0, 1.1), (-12.5, 2.6, 1.0), (11.5, 2.0, 0.8)):
    L.rock(bx, by, hfn(bx, by) - 0.08, s=bs, seed=int(abs(bx * 10 + by)))

# trampled earth under and around the vehicle, tyre ruts behind it
dirt = L.textured("apc dirt", (0.060, 0.046, 0.030, 1), (0.150, 0.118, 0.080, 1),
                  scale=1.6, rough=0.97, bump=0.7, bump_scale=24.0, bump_dist=0.03)
oval_patch(0.1, 0.0, 5.4, 2.9, 0.006, seed=4, mat=dirt, n=72, jitter=0.10)
oval_patch(-1.4, 0.3, 3.6, 2.6, 0.008, seed=9, mat=dirt, n=64, jitter=0.12)
oval_patch(5.2, -3.6, 2.2, 1.3, 0.005, seed=31, mat=dirt, n=64, jitter=0.14)
oval_patch(-6.2, -2.8, 2.4, 1.2, 0.005, seed=37, mat=dirt, n=64, jitter=0.14)
for lane in (-1.5, 1.5):
    pts = [(-17.0, lane + 2.0 + (0.5 if lane > 0 else -1.5)),
           (-11.5, lane + 0.5), (-7.5, lane + 0.08), (-4.4, lane)]
    E.track_ribbon(pts, hfn, width=0.55, lift=0.028, seed=int(lane * 3), mat=dirt, step=0.7)

# grass tufts close to the vehicle
for i in range(260):
    a = rng.uniform(0, TAU)
    r = rng.uniform(5.6, 19.0)
    x, y = math.cos(a) * r, math.sin(a) * r
    if abs(x) < 5.3 and abs(y) < 2.5:
        continue
    z = hfn(x, y)
    if z < 0.05:
        continue
    L.bush(x, y, z - 0.02, s=rng.uniform(0.22, 0.58), seed=i + 90)

# scattered small stones in the foreground
for i in range(26):
    a = rng.uniform(0, TAU)
    r = rng.uniform(5.6, 14.0)
    x, y = math.cos(a) * r, math.sin(a) * r
    L.rock(x, y, hfn(x, y) - 0.02, s=rng.uniform(0.10, 0.28), seed=i + 70)

# ------------------------------------------------------------------ sky + sun + cameras + render
E.setup_sky(elev=9.5, az=252.0, sun_energy=9.5, sun_color=(1.0, 0.64, 0.36),
            sky_strength=0.16, fill_energy=520.0, fill_color=(0.45, 0.60, 0.95),
            fill_loc=(12.0, -16.0, 10.0), rim_energy=800.0, rim_color=(1.0, 0.60, 0.34),
            rim_loc=(-14.0, 16.0, 8.0), rim_target=(0.0, 0.0, 1.5), exposure=-0.1)

E.make_cam("cam_hero", (8.2, -10.3, 3.4), (0.15, 0.05, 1.50), lens=43.0)
E.make_cam("cam_side", (0.30, -15.2, 2.7), (0.30, 0.0, 1.55), lens=52.0)
E.make_cam("cam_front", (12.8, -6.6, 2.8), (0.35, 0.0, 1.55), lens=50.0)
plan = E.make_cam("cam_plan", (0.05, 0.0, 50.0), (0.05, 0.0, 0.0), lens=50.0, ortho=11.6)
plan.constraints.clear()
plan.rotation_euler = (0.0, 0.0, 0.0)
vtt = E.make_cam("cam_vtt", (0.05, 0.0, 50.0), (0.05, 0.0, 0.0), lens=50.0, ortho=10.5)
vtt.constraints.clear()
vtt.rotation_euler = (0.0, 0.0, 0.0)
scene.camera = bpy.data.objects["cam_hero"]

E.setup_render(samples=56, size=1500, threshold=0.025)

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "apc-diorama.blend"))
print("SCENE_DONE objects=%d" % len(bpy.data.objects))
