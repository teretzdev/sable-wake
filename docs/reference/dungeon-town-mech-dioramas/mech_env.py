"""Shared environment kit for the mech diorama scenes.

Natural terrain, water, sky, sun, ground material and render helpers so the
three diorama scripts (crawler, walker, APC) share one consistent look.
"""
import bpy, bmesh, math, random
from mathutils import Vector
from mathutils import noise as mnoise
import arena_lib as L

TAU = math.tau


def smooth01(v, a, b):
    if b == a:
        return 1.0 if v >= b else 0.0
    t = max(0.0, min(1.0, (v - a) / (b - a)))
    return t * t * (3.0 - 2.0 * t)


# ------------------------------------------------------------------ node helpers
def mr(nt, val, a, b, clamp=True):
    n = nt.nodes.new('ShaderNodeMapRange')
    n.interpolation_type = 'SMOOTHSTEP'
    n.clamp = clamp
    if isinstance(val, (int, float)):
        n.inputs['Value'].default_value = val
    else:
        nt.links.new(val, n.inputs['Value'])
    n.inputs['From Min'].default_value = a
    n.inputs['From Max'].default_value = b
    return n.outputs['Result']


def ground_material(name="terrain ground", sand=(0.34, 0.26, 0.17),
                    grass=(0.050, 0.072, 0.020), earth=(0.150, 0.108, 0.062),
                    rock=(0.100, 0.094, 0.088), water_z=-0.45, wet_dark=0.55,
                    sand_h=1.05):
    """Layered terrain material: wet sand at the waterline, dry sand, grass and
    bare earth patches inland, rock on slopes. No grid lines, all procedural."""
    m, nt, out = L.mat_new(name)
    g = nt.nodes.new('ShaderNodeNewGeometry')
    pos = g.outputs['Position']
    sp = nt.nodes.new('ShaderNodeSeparateXYZ')
    nt.links.new(pos, sp.inputs['Vector'])
    sn = nt.nodes.new('ShaderNodeSeparateXYZ')
    nt.links.new(g.outputs['Normal'], sn.inputs['Vector'])

    n_big = L.noise(nt, pos, 0.035, 5.0, 0.62)
    n_mid = L.noise(nt, pos, 0.22, 6.0, 0.6)
    n_fine = L.noise(nt, pos, 2.6, 8.0, 0.68)
    n_micro = L.noise(nt, pos, 11.0, 6.0, 0.6)

    # inland mix of grass and bare earth, broken up by two noise fields
    patch = L.mixrgb(nt, 'MIX', n_big.outputs['Fac'],
                     (*earth, 1), (*grass, 1))
    patch = L.mixrgb(nt, 'MIX', mr(nt, n_mid.outputs['Fac'], 0.35, 0.7),
                     patch, (grass[0] * 1.35, grass[1] * 1.35, grass[2] * 1.35, 1))
    # sand near the shore, vegetation further up
    zf = mr(nt, sp.outputs['Z'], water_z + sand_h * 0.35, water_z + sand_h)
    col = L.mixrgb(nt, 'MIX', zf, (*sand, 1), patch)
    # wet dark band just above the waterline
    wet = mr(nt, sp.outputs['Z'], water_z - 0.05, water_z + 0.30)
    col = L.mixrgb(nt, 'MIX', wet, (sand[0] * wet_dark, sand[1] * wet_dark,
                                    sand[2] * wet_dark, 1), col)
    # rock on steep slopes
    slope = mr(nt, sn.outputs['Z'], 0.70, 0.92)
    col = L.mixrgb(nt, 'MIX', slope, (*rock, 1), col)
    # fine tonal variation
    fine = L.mixrgb(nt, 'MIX', mr(nt, n_fine.outputs['Fac'], 0.3, 0.7),
                    (0.82, 0.82, 0.82, 1), (1.10, 1.10, 1.10, 1))
    col = L.mixrgb(nt, 'MULTIPLY', 1.0, col, fine)

    b = nt.nodes.new('ShaderNodeBsdfPrincipled')
    L.inp(b, Roughness=0.94, Metallic=0.0)
    nt.links.new(col, b.inputs['Base Color'])
    # bump: broad undulation + grain
    hgt = L.mth(nt, 'ADD', L.mth(nt, 'MULTIPLY', n_fine.outputs['Fac'], 0.7),
                L.mth(nt, 'MULTIPLY', n_micro.outputs['Fac'], 0.3))
    bu = nt.nodes.new('ShaderNodeBump')
    L.inp(bu, Strength=0.45, Distance=0.06)
    nt.links.new(hgt, bu.inputs['Height'])
    nt.links.new(bu.outputs['Normal'], b.inputs['Normal'])
    nt.links.new(b.outputs['BSDF'], out.inputs['Surface'])
    return m


def water_material(name="open water", deep=(0.006, 0.020, 0.026),
                   shallow=(0.020, 0.055, 0.050), rough=0.035):
    m, nt, out = L.mat_new(name)
    g = nt.nodes.new('ShaderNodeNewGeometry')
    pos = g.outputs['Position']
    n1 = L.noise(nt, pos, 0.25, 4.0, 0.55, dist=0.6)
    col = L.mixrgb(nt, 'MIX', n1.outputs['Fac'], (*deep, 1), (*shallow, 1))
    n2 = L.noise(nt, pos, 1.6, 6.0, 0.62, dist=1.2)
    b = nt.nodes.new('ShaderNodeBsdfPrincipled')
    L.inp(b, Roughness=rough, Metallic=0.0, IOR=1.333)
    nt.links.new(col, b.inputs['Base Color'])
    bu = nt.nodes.new('ShaderNodeBump')
    L.inp(bu, Strength=0.22, Distance=0.10)
    nt.links.new(n2.outputs['Fac'], bu.inputs['Height'])
    nt.links.new(bu.outputs['Normal'], b.inputs['Normal'])
    nt.links.new(b.outputs['BSDF'], out.inputs['Surface'])
    return m


# ------------------------------------------------------------------ terrain
def build_terrain(name="terrain", half=280.0, res=160, seed=1, flat_r=24.0,
                  hill_start=42.0, hill_h=14.0, hill_scale=0.020, bump=0.07,
                  water=None, water_dist=30.0, water_depth=3.2, water_z=-0.45,
                  mat=None, water_mat=None, flat_shape=None):
    """Noise-displaced square ground.

    The pad within flat_r of the origin stays level (z ~ 0) so the mech sits
    on it. Rolling dunes and hills rise beyond hill_start and hide the
    horizon. If water=(dx, dy) is given, the land drops below water_z on that
    side (irregular shore line starting near water_dist) and a water sheet is
    laid at water_z.
    Returns (terrain_object, height_fn).
    """
    wdir = None
    if water is not None:
        wl = math.hypot(water[0], water[1])
        wdir = (water[0] / wl, water[1] / wl)

    def height(x, y):
        r = math.hypot(x, y)
        # broad dunes
        n_big = mnoise.fractal(Vector((x * hill_scale + 11.3, y * hill_scale - 7.1, seed * 2.7)),
                               1.0, 2.0, 4, noise_basis='PERLIN_ORIGINAL')
        n_mid = mnoise.fractal(Vector((x * 0.055 - 4.0, y * 0.055 + 9.0, seed * 1.3)),
                               1.0, 2.0, 3, noise_basis='PERLIN_ORIGINAL')
        # ramps: 0 on the pad, 1 at full hills
        ramp_out = smooth01(r, flat_r, hill_start)
        far = smooth01(r, hill_start, min(half * 0.85, hill_start * 3.0))
        z = ramp_out * (far * hill_h * (0.55 + 0.75 * n_big) + 1.6 * n_mid)
        # gentle hummocks and pebbles on the pad itself
        pad = 1.0 - ramp_out
        z += pad * bump * (0.6 * n_mid + 0.4 * mnoise.noise(Vector((x * 0.35, y * 0.35, seed))))
        if wdir is not None:
            d = x * wdir[0] + y * wdir[1]
            wob = 6.0 * mnoise.noise(Vector((x * 0.045 + 3.0, y * 0.045 - 2.0, seed * 0.7)))
            wob += 2.0 * mnoise.noise(Vector((x * 0.14, y * 0.14, seed * 1.9)))
            shore = water_dist + wob
            w = smooth01(d, shore - 3.0, shore + 11.0)
            # sink the bed, but keep the pad untouched
            keep_pad = smooth01(r, flat_r * 0.9, flat_r * 1.15)
            sink = w * keep_pad
            z = z * (1.0 - sink) - (water_depth + 0.6) * sink
            # beach: gently pull down the land just before the shore
            z -= 0.35 * w * keep_pad
        return z

    bm = L.bm_new()
    step = (2.0 * half) / res
    grid = []
    for j in range(res + 1):
        row = []
        for i in range(res + 1):
            x = -half + i * step
            y = -half + j * step
            row.append(bm.verts.new((x, y, height(x, y))))
        grid.append(row)
    for j in range(res):
        for i in range(res):
            bm.faces.new((grid[j][i], grid[j][i + 1], grid[j + 1][i + 1], grid[j + 1][i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = L.mesh_obj(bm, name, mat or ground_material(), bevel=0.0, smooth=True, mods=False)
    return ob, height


def add_water(height_fn, half=280.0, water_z=-0.45, mat=None, name="water"):
    """Flat water sheet at water_z; terrain hides it wherever land is higher."""
    bm = L.bm_new()
    h = half * 0.98
    r = 0.0
    vs = [bm.verts.new((-h, -h, water_z)), bm.verts.new((h, -h, water_z)),
          bm.verts.new((h, h, water_z)), bm.verts.new((-h, h, water_z))]
    bm.faces.new(vs)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return L.mesh_obj(bm, name, mat or water_material(), bevel=0.0, mods=False)


def track_ribbon(points, height_fn, width=6.0, lift=0.04, seed=0, mat=None,
                 name="track", step=1.5):
    """Dirt road ribbon along a polyline, draped on the terrain with soft edges."""
    if mat is None:
        mat = L.textured("track dirt", (0.115, 0.094, 0.066, 1), (0.245, 0.208, 0.155, 1),
                         scale=0.5, rough=0.97, bump=0.6, bump_scale=26.0, bump_dist=0.03)
    rng = random.Random(seed)
    dense = []
    for (x0, y0), (x1, y1) in zip(points[:-1], points[1:]):
        seg = math.hypot(x1 - x0, y1 - y0)
        n = max(1, int(seg / step))
        for k in range(n):
            t = k / n
            dense.append((x0 + (x1 - x0) * t, y0 + (y1 - y0) * t))
    dense.append(points[-1])
    bm = L.bm_new()
    cols = []
    for i, (x, y) in enumerate(dense):
        # tangent
        if i == 0:
            tx, ty = dense[1][0] - x, dense[1][1] - y
        elif i == len(dense) - 1:
            tx, ty = x - dense[i - 1][0], y - dense[i - 1][1]
        else:
            tx, ty = dense[i + 1][0] - dense[i - 1][0], dense[i + 1][1] - dense[i - 1][1]
        tl = math.hypot(tx, ty) or 1.0
        nx, ny = -ty / tl, tx / tl
        w = width * (0.5 + 0.12 * math.sin(i * 0.31 + seed))
        row = []
        for s in (-1.0, -0.62, 0.0, 0.62, 1.0):
            px = x + nx * w * 0.5 * s
            py = y + ny * w * 0.5 * s
            pz = height_fn(px, py) + lift - (0.10 if abs(s) == 1.0 else 0.0)
            row.append(bm.verts.new((px, py, pz)))
        cols.append(row)
    for a, b in zip(cols[:-1], cols[1:]):
        for k in range(4):
            bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return L.mesh_obj(bm, name, mat, bevel=0.0, mods=False)


# ------------------------------------------------------------------ sky + lights
def sun_vector(elev_deg, az_deg):
    """Unit vector pointing from the origin towards the sun.
    az is measured clockwise from +Y (matches Blender's sky texture)."""
    el = math.radians(elev_deg)
    az = math.radians(az_deg)
    return Vector((math.sin(az) * math.cos(el), math.cos(az) * math.cos(el), math.sin(el)))


def setup_sky(elev=9.0, az=215.0, sun_energy=9.0, sun_color=(1.0, 0.66, 0.38),
              sky_strength=0.16, fill_energy=350.0, fill_color=(0.42, 0.58, 0.95),
              fill_loc=(60, -40, 45), rim_energy=900.0, rim_color=(1.0, 0.60, 0.32),
              rim_loc=(-50, 60, 22), rim_target=(0, 0, 8), sun_angle=0.8,
              sky_type='MULTIPLE_SCATTERING', exposure=0.0, look=None,
              fog_density=0.0):
    """Low golden sun, cool sky fill, warm rim. Returns the sun object."""
    scene = bpy.context.scene
    world = bpy.data.worlds.new("sky")
    scene.world = world
    world.use_nodes = True
    wnt = world.node_tree
    wnt.nodes.clear()
    wout = wnt.nodes.new('ShaderNodeOutputWorld')
    sky = wnt.nodes.new('ShaderNodeTexSky')
    try:
        sky.sky_type = sky_type
    except Exception:
        sky.sky_type = 'HOSEK_WILKIE'
    sky.sun_disc = True
    sky.sun_elevation = math.radians(elev)
    sky.sun_rotation = math.radians(az)
    if hasattr(sky, 'air_density'):
        sky.air_density = 1.0
    if hasattr(sky, 'aerosol_density'):
        sky.aerosol_density = 1.6
    if hasattr(sky, 'ozone_density'):
        sky.ozone_density = 1.2
    bg = wnt.nodes.new('ShaderNodeBackground')
    bg.inputs['Strength'].default_value = sky_strength
    wnt.links.new(sky.outputs['Color'], bg.inputs['Color'])
    wnt.links.new(bg.outputs['Background'], wout.inputs['Surface'])

    sv = sun_vector(elev, az)
    sun_data = bpy.data.lights.new("sun", 'SUN')
    sun_data.energy = sun_energy
    sun_data.angle = math.radians(sun_angle)
    sun_data.color = sun_color
    sun = bpy.data.objects.new("sun", sun_data)
    scene.collection.objects.link(sun)
    # sun lamp shines along its -Z axis, so aim -Z from the sun towards the origin
    sun.rotation_euler = (-sv).to_track_quat('-Z', 'Y').to_euler()
    sun.location = sv * 120.0

    fill_data = bpy.data.lights.new("fill", 'AREA')
    fill_data.energy = fill_energy
    fill_data.size = 60.0
    fill_data.color = fill_color
    fill = bpy.data.objects.new("fill", fill_data)
    scene.collection.objects.link(fill)
    fill.location = fill_loc
    fill.rotation_euler = (Vector((0, 0, 6)) - Vector(fill_loc)).to_track_quat('-Z', 'Y').to_euler()

    if rim_energy > 0:
        rim_data = bpy.data.lights.new("rim", 'AREA')
        rim_data.energy = rim_energy
        rim_data.size = 40.0
        rim_data.color = rim_color
        rim = bpy.data.objects.new("rim", rim_data)
        scene.collection.objects.link(rim)
        rim.location = rim_loc
        rim.rotation_euler = (Vector(rim_target) - Vector(rim_loc)).to_track_quat('-Z', 'Y').to_euler()

    scene.view_settings.view_transform = 'AgX'
    scene.view_settings.exposure = exposure
    if look:
        try:
            scene.view_settings.look = look
        except Exception:
            try:
                scene.view_settings.look = 'AgX - Medium High Contrast'
            except Exception:
                pass
    return sun


# ------------------------------------------------------------------ cameras + render
def make_cam(name, loc, target, lens=45.0, ortho=None, dof=None, fstop=4.0):
    scene = bpy.context.scene
    cdat = bpy.data.cameras.new(name)
    cdat.lens = lens
    cdat.sensor_width = 36
    cdat.clip_start = 0.1
    cdat.clip_end = 2000
    ob = bpy.data.objects.new(name, cdat)
    scene.collection.objects.link(ob)
    ob.location = loc
    t = bpy.data.objects.new(name + " tgt", None)
    scene.collection.objects.link(t)
    t.location = target
    con = ob.constraints.new('TRACK_TO')
    con.target = t
    con.track_axis = 'TRACK_NEGATIVE_Z'
    con.up_axis = 'UP_Y'
    if ortho:
        cdat.type = 'ORTHO'
        cdat.ortho_scale = ortho
    if dof is not None:
        cdat.dof.use_dof = True
        cdat.dof.focus_distance = dof
        cdat.dof.aperture_fstop = fstop
    return ob


def setup_render(samples=56, size=1500, exposure=None, threshold=0.025):
    scene = bpy.context.scene
    scene.render.engine = 'CYCLES'
    scene.cycles.device = 'CPU'
    scene.cycles.samples = samples
    scene.cycles.use_adaptive_sampling = True
    scene.cycles.adaptive_threshold = threshold
    scene.cycles.use_denoising = True
    scene.cycles.denoiser = 'OPENIMAGEDENOISE'
    scene.cycles.max_bounces = 6
    scene.cycles.diffuse_bounces = 3
    scene.cycles.glossy_bounces = 3
    scene.cycles.transmission_bounces = 4
    scene.render.resolution_x = size
    scene.render.resolution_y = size
    scene.render.resolution_percentage = 100
    scene.render.film_transparent = False
    scene.render.image_settings.file_format = 'PNG'
    scene.render.image_settings.color_depth = '8'
    if exposure is not None:
        scene.view_settings.exposure = exposure


def render_to(cam_name, filepath, size=None, samples=None):
    scene = bpy.context.scene
    scene.camera = bpy.data.objects[cam_name]
    if size:
        scene.render.resolution_x = size
        scene.render.resolution_y = size
    if samples:
        scene.cycles.samples = samples
    scene.render.filepath = filepath
    bpy.ops.render.render(write_still=True)
    print("RENDERED", filepath)
