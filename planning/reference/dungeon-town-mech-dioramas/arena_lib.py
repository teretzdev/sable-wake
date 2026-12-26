"""Shared kit for the amphitheatre diorama: materials, masonry, props.

The stone is procedural, driven by world position (no UVs to maintain), so the
erosion keeps running across separate objects. Wedge-shaped pieces use a polar
projection so the mortar courses wrap the drum instead of fanning out.
"""
import bpy
import bmesh
import math
import random
from mathutils import Vector

TAU = math.tau


# ------------------------------------------------------------------ node bits
def mat_new(name):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    out = nt.nodes.new('ShaderNodeOutputMaterial')
    return m, nt, out


def nd(nt, kind, **kw):
    n = nt.nodes.new(kind)
    for k, v in kw.items():
        if k == 'loc':
            n.location = v
        elif hasattr(n, k) and k not in ('name',):
            setattr(n, k, v)
    return n


def inp(n, **kw):
    for k, v in kw.items():
        s = n.inputs.get(k)
        if s is not None:
            s.default_value = v
    return n


def mth(nt, op, a, b=None, clamp=False):
    n = nt.nodes.new('ShaderNodeMath')
    n.operation = op
    n.use_clamp = clamp
    for i, s in enumerate((a, b)):
        if s is None:
            continue
        if isinstance(s, (int, float)):
            n.inputs[i].default_value = s
        else:
            nt.links.new(s, n.inputs[i])
    return n.outputs[0]


def mixrgb(nt, blend, fac, c1, c2):
    n = nt.nodes.new('ShaderNodeMix')
    n.data_type = 'RGBA'
    n.blend_type = blend
    if isinstance(fac, (int, float)):
        n.inputs['Factor'].default_value = fac
    else:
        nt.links.new(fac, n.inputs['Factor'])
    for sock, c in (('A', c1), ('B', c2)):
        if isinstance(c, (tuple, list)):
            n.inputs[sock].default_value = c if len(c) == 4 else (*c, 1)
        else:
            nt.links.new(c, n.inputs[sock])
    return n.outputs['Result']


def ramp(nt, fac, stops, interp='LINEAR'):
    n = nt.nodes.new('ShaderNodeValToRGB')
    n.color_ramp.interpolation = interp
    els = n.color_ramp.elements
    els.remove(els[1])
    els[0].position = stops[0][0]
    els[0].color = stops[0][1]
    for pos, col in stops[1:]:
        e = els.new(pos)
        e.color = col
    nt.links.new(fac, n.inputs['Fac'])
    return n.outputs['Color']


def vertical_uv(nt, geom):
    """Wall coordinates: u runs along the face, v is height, so courses stay
    level on every wall regardless of its heading."""
    sp = nt.nodes.new('ShaderNodeSeparateXYZ')
    nt.links.new(geom.outputs['Position'], sp.inputs['Vector'])
    sn = nt.nodes.new('ShaderNodeSeparateXYZ')
    nt.links.new(geom.outputs['Normal'], sn.inputs['Vector'])
    ax = mth(nt, 'ABSOLUTE', sn.outputs['X'])
    ay = mth(nt, 'ABSOLUTE', sn.outputs['Y'])
    az = mth(nt, 'MAXIMUM', sn.outputs['Z'], 0.0)
    horiz = mth(nt, 'ADD', ax, ay)
    tot = mth(nt, 'ADD', mth(nt, 'ADD', horiz, az), 1e-4)
    u = mth(nt, 'DIVIDE', mth(nt, 'ADD', mth(nt, 'MULTIPLY', sp.outputs['X'], mth(nt, 'ADD', ax, az)),
                             mth(nt, 'MULTIPLY', sp.outputs['Y'], ay)), tot)
    v = mth(nt, 'DIVIDE', mth(nt, 'ADD', mth(nt, 'MULTIPLY', sp.outputs['Z'], horiz),
                             mth(nt, 'MULTIPLY', sp.outputs['Y'], az)), tot)
    comb = nt.nodes.new('ShaderNodeCombineXYZ')
    nt.links.new(u, comb.inputs['X'])
    nt.links.new(v, comb.inputs['Y'])
    return comb.outputs['Vector']


def polar_uv(nt, geom):
    sp = nt.nodes.new('ShaderNodeSeparateXYZ')
    nt.links.new(geom.outputs['Position'], sp.inputs['Vector'])
    x, y = sp.outputs['X'], sp.outputs['Y']
    ang = mth(nt, 'ARCTAN2', y, x)
    rad = mth(nt, 'SQRT', mth(nt, 'ADD', mth(nt, 'MULTIPLY', x, x), mth(nt, 'MULTIPLY', y, y)))
    arc = mth(nt, 'MULTIPLY', ang, rad)
    comb = nt.nodes.new('ShaderNodeCombineXYZ')
    nt.links.new(arc, comb.inputs['X'])
    nt.links.new(sp.outputs['Z'], comb.inputs['Y'])
    return comb.outputs['Vector']


def noise(nt, vec, scale=3.0, detail=6.0, rough=0.6, dist=0.0):
    n = nt.nodes.new('ShaderNodeTexNoise')
    inp(n, Scale=scale, Detail=detail, Roughness=rough, Distortion=dist)
    if vec is not None:
        nt.links.new(vec, n.inputs['Vector'])
    return n


def stone(name, c1, c2, courses=True, up=False, polar=False, moss=1.0, rough=0.8,
          brick_w=1.15, brick_h=0.52, mortar=0.016, bump_amt=1.0, wet=1.0,
          ground_dirt=True, z_moss=True, brick_color=False):
    m, nt, out = mat_new(name)
    g = nt.nodes.new('ShaderNodeNewGeometry')
    p = g.outputs['Position']

    brick = None
    if courses:
        brick = nt.nodes.new('ShaderNodeTexBrick')
        brick.offset = 0.37
        brick.offset_frequency = 2
        brick.squash = 1.0
        inp(brick, Scale=1.0, Bias=0.0,
            **{'Mortar Size': mortar, 'Mortar Smooth': 0.25,
               'Brick Width': brick_w, 'Row Height': brick_h})
        brick.inputs['Color1'].default_value = c1
        brick.inputs['Color2'].default_value = c2
        brick.inputs['Mortar'].default_value = (0.100, 0.089, 0.073, 1)
        if up:
            nt.links.new(p, brick.inputs['Vector'])
        elif polar:
            nt.links.new(polar_uv(nt, g), brick.inputs['Vector'])
        else:
            nt.links.new(vertical_uv(nt, g), brick.inputs['Vector'])
        if brick_color:
            base = brick.outputs['Color']
        else:
            n0 = noise(nt, p, 1.5, 7.0, 0.55)
            base = ramp(nt, n0.outputs['Fac'], [(0.34, (*c1[:3], 1)), (0.66, (*c2[:3], 1))])
        blk = noise(nt, p, 2.3, 4.0, 0.5)
        blkc = ramp(nt, blk.outputs['Fac'], [(0.28, (0.66, 0.64, 0.60, 1)), (0.74, (1.10, 1.06, 1.0, 1))])
        base = mixrgb(nt, 'MULTIPLY', 1.0, base, blkc)
    else:
        n0 = noise(nt, p, 2.6, 8.0, 0.62)
        base = ramp(nt, n0.outputs['Fac'], [(0.34, (*c1[:3], 1)), (0.66, (*c2[:3], 1))])

    # broad tonal mottle, then rain streaks that run down the face
    mot = noise(nt, p, 0.9, 5.0, 0.6)
    motc = ramp(nt, mot.outputs['Fac'], [(0.30, (0.62, 0.60, 0.56, 1)), (0.72, (1.10, 1.07, 1.02, 1))])
    base = mixrgb(nt, 'MULTIPLY', 1.0, base, motc)

    mapn = nt.nodes.new('ShaderNodeMapping')
    mapn.inputs['Scale'].default_value = (2.2, 0.28, 1.0)
    nt.links.new(p, mapn.inputs['Vector'])
    st = noise(nt, mapn.outputs['Vector'], 2.2, 6.0, 0.7)
    stc = ramp(nt, st.outputs['Fac'], [(0.38, (0.66, 0.64, 0.60, 1)), (0.70, (0.98, 0.97, 0.94, 1))])
    base = mixrgb(nt, 'MULTIPLY', wet, base, stc)

    if ground_dirt:
        sp = nt.nodes.new('ShaderNodeSeparateXYZ')
        nt.links.new(p, sp.inputs['Vector'])
        gr = nt.nodes.new('ShaderNodeMapRange')
        gr.inputs['From Min'].default_value = 0.05
        gr.inputs['From Max'].default_value = 1.9
        gr.inputs['To Min'].default_value = 0.66
        gr.inputs['To Max'].default_value = 1.0
        nt.links.new(sp.outputs['Z'], gr.inputs['Value'])
        base = mixrgb(nt, 'MULTIPLY', 1.0, base, gr.outputs['Result'])

    # cavity shading: every joint, chip and shaded corner darkens a little
    ao = nt.nodes.new('ShaderNodeAmbientOcclusion')
    ao.inputs['Distance'].default_value = 0.75
    ao.inputs['Color'].default_value = (0.45, 0.44, 0.42, 1)
    ao.samples = 8
    base = mixrgb(nt, 'MULTIPLY', 0.42, base, ao.outputs['Color'])

    bsdf = nt.nodes.new('ShaderNodeBsdfPrincipled')
    inp(bsdf, Roughness=rough, Metallic=0.0, **{'Specular IOR Level': 0.4})
    nt.links.new(base, bsdf.inputs['Base Color'])

    # surface relief: grain, then a recessed mortar line
    grain = noise(nt, p, 34.0, 8.0, 0.7)
    b1 = nt.nodes.new('ShaderNodeBump')
    inp(b1, Strength=0.75 * bump_amt, Distance=0.04)
    nt.links.new(grain.outputs['Fac'], b1.inputs['Height'])

    chips = nt.nodes.new('ShaderNodeTexVoronoi')
    chips.inputs['Scale'].default_value = 11.0
    nt.links.new(p, chips.inputs['Vector'])
    b2 = nt.nodes.new('ShaderNodeBump')
    inp(b2, Strength=0.32 * bump_amt, Distance=0.055)
    nt.links.new(chips.outputs['Distance'], b2.inputs['Height'])
    nt.links.new(b1.outputs['Normal'], b2.inputs['Normal'])
    last = b2

    if brick is not None:
        inv = mth(nt, 'SUBTRACT', 1.0, brick.outputs['Fac'])
        b3 = nt.nodes.new('ShaderNodeBump')
        inp(b3, Strength=0.5, Distance=0.012)
        nt.links.new(inv, b3.inputs['Height'])
        nt.links.new(last.outputs['Normal'], b3.inputs['Normal'])
        last = b3
    nt.links.new(last.outputs['Normal'], bsdf.inputs['Normal'])

    if moss > 0.01:
        mn = noise(nt, p, 1.7, 8.0, 0.72)
        mramp = nt.nodes.new('ShaderNodeValToRGB')
        mramp.color_ramp.interpolation = 'EASE'
        mramp.color_ramp.elements[0].position = 0.47
        mramp.color_ramp.elements[1].position = 0.63
        nt.links.new(mn.outputs['Fac'], mramp.inputs['Fac'])
        fac = mramp.outputs['Color']

        if z_moss:
            sp2 = nt.nodes.new('ShaderNodeSeparateXYZ')
            nt.links.new(p, sp2.inputs['Vector'])
            hm = nt.nodes.new('ShaderNodeMapRange')
            hm.inputs['From Min'].default_value = 0.35
            hm.inputs['From Max'].default_value = 2.66
            hm.inputs['To Min'].default_value = 1.0
            hm.inputs['To Max'].default_value = 0.06
            nt.links.new(sp2.outputs['Z'], hm.inputs['Value'])
            fac = mixrgb(nt, 'MULTIPLY', 1.0, fac, hm.outputs['Result'])
        fac = mixrgb(nt, 'MULTIPLY', moss, fac, (1, 1, 1, 1))

        mos = nt.nodes.new('ShaderNodeBsdfPrincipled')
        inp(mos, Roughness=0.98, **{'Base Color': (0.040, 0.046, 0.024, 1)})
        mb = nt.nodes.new('ShaderNodeBump')
        inp(mb, Strength=1.0, Distance=0.06)
        nt.links.new(grain.outputs['Fac'], mb.inputs['Height'])
        nt.links.new(mb.outputs['Normal'], mos.inputs['Normal'])

        sh = nt.nodes.new('ShaderNodeMixShader')
        nt.links.new(fac, sh.inputs['Fac'])
        nt.links.new(bsdf.outputs['BSDF'], sh.inputs[1])
        nt.links.new(mos.outputs['BSDF'], sh.inputs[2])
        nt.links.new(sh.outputs['Shader'], out.inputs['Surface'])
    else:
        nt.links.new(bsdf.outputs['BSDF'], out.inputs['Surface'])
    return m


def paving(name, c1, c2, moss=0.6):
    """Flagstone: no courses, but slab-scale tone shifts and joint grime."""
    m, nt, out = mat_new(name)
    g = nt.nodes.new('ShaderNodeNewGeometry')
    p = g.outputs['Position']

    vor = nt.nodes.new('ShaderNodeTexVoronoi')
    inp(vor, Scale=0.62, Randomness=1.0)
    nt.links.new(p, vor.inputs['Vector'])
    bw = nt.nodes.new('ShaderNodeRGBToBW')
    nt.links.new(vor.outputs['Color'], bw.inputs['Color'])
    lo = tuple(c * 0.88 for c in c1[:3]) + (1,)
    hi = tuple(min(1.0, c * 1.05) for c in c1[:3]) + (1,)
    tone = ramp(nt, bw.outputs['Val'], [(0.15, lo), (0.55, (*c1[:3], 1)), (0.92, hi)])
    base = tone

    n0 = noise(nt, p, 7.0, 9.0, 0.68)
    motc = ramp(nt, n0.outputs['Fac'], [(0.32, (0.58, 0.57, 0.53, 1)), (0.72, (1.06, 1.03, 0.98, 1))])
    base = mixrgb(nt, 'MULTIPLY', 1.0, base, motc)

    # damp patches: a dark sheen where water sits
    wet = noise(nt, p, 0.55, 5.0, 0.7)
    wc = ramp(nt, wet.outputs['Fac'], [(0.48, (1, 1, 1, 1)), (0.62, (0.55, 0.60, 0.58, 1))])
    base = mixrgb(nt, 'MULTIPLY', 0.75, base, wc)

    ao = nt.nodes.new('ShaderNodeAmbientOcclusion')
    ao.inputs['Distance'].default_value = 0.5
    ao.inputs['Color'].default_value = (0.55, 0.55, 0.54, 1)
    ao.samples = 6
    base = mixrgb(nt, 'MULTIPLY', 0.55, base, ao.outputs['Color'])

    bsdf = nt.nodes.new('ShaderNodeBsdfPrincipled')
    inp(bsdf, Roughness=0.78, **{'Specular IOR Level': 0.45})
    nt.links.new(base, bsdf.inputs['Base Color'])

    grain = noise(nt, p, 46.0, 8.0, 0.7)
    b1 = nt.nodes.new('ShaderNodeBump')
    inp(b1, Strength=0.45, Distance=0.02)
    nt.links.new(grain.outputs['Fac'], b1.inputs['Height'])

    chips = nt.nodes.new('ShaderNodeTexVoronoi')
    chips.inputs['Scale'].default_value = 24.0
    nt.links.new(p, chips.inputs['Vector'])
    b2 = nt.nodes.new('ShaderNodeBump')
    inp(b2, Strength=0.3, Distance=0.03)
    nt.links.new(chips.outputs['Distance'], b2.inputs['Height'])
    nt.links.new(b1.outputs['Normal'], b2.inputs['Normal'])
    nt.links.new(b2.outputs['Normal'], bsdf.inputs['Normal'])

    if moss > 0.01:
        mn = noise(nt, p, 2.2, 8.0, 0.7)
        mr = nt.nodes.new('ShaderNodeValToRGB')
        mr.color_ramp.interpolation = 'EASE'
        mr.color_ramp.elements[0].position = 0.57
        mr.color_ramp.elements[1].position = 0.71
        nt.links.new(mn.outputs['Fac'], mr.inputs['Fac'])
        mos = nt.nodes.new('ShaderNodeBsdfPrincipled')
        inp(mos, Roughness=0.99, **{'Base Color': (0.036, 0.042, 0.022, 1)})
        sh = nt.nodes.new('ShaderNodeMixShader')
        sh.inputs['Fac'].default_value = 1.0
        nt.links.new(mr.outputs['Color'], sh.inputs['Fac'])
        nt.links.new(bsdf.outputs['BSDF'], sh.inputs[1])
        nt.links.new(mos.outputs['BSDF'], sh.inputs[2])
        # keep moss subtle on paving
        nt.links.new(sh.outputs['Shader'], out.inputs['Surface'])
    else:
        nt.links.new(bsdf.outputs['BSDF'], out.inputs['Surface'])
    return m


def textured(name, c1, c2, scale=3.0, rough=0.85, metal=0.0, bump=0.4,
             bump_scale=18.0, bump_dist=0.02, stretch=(1, 1, 1), sheen=0.0,
             transmission=0.0, ior=1.45, emissive=None, emit=0.0):
    m, nt, out = mat_new(name)
    g = nt.nodes.new('ShaderNodeNewGeometry')
    p = g.outputs['Position']
    mp = nt.nodes.new('ShaderNodeMapping')
    mp.inputs['Scale'].default_value = stretch
    nt.links.new(p, mp.inputs['Vector'])
    n = noise(nt, mp.outputs['Vector'], scale, 8.0, 0.66)
    col = ramp(nt, n.outputs['Fac'], [(0.32, (*c1[:3], 1)), (0.70, (*c2[:3], 1))])
    b = nt.nodes.new('ShaderNodeBsdfPrincipled')
    inp(b, Roughness=rough, Metallic=metal, IOR=ior)
    if sheen:
        inp(b, **{'Sheen Weight': sheen})
    if transmission:
        inp(b, **{'Transmission Weight': transmission})
    if emissive:
        b.inputs['Emission Color'].default_value = (*emissive, 1)
        b.inputs['Emission Strength'].default_value = emit
    nt.links.new(col, b.inputs['Base Color'])
    bn = noise(nt, mp.outputs['Vector'], bump_scale, 6.0, 0.65)
    bu = nt.nodes.new('ShaderNodeBump')
    inp(bu, Strength=bump, Distance=bump_dist)
    nt.links.new(bn.outputs['Fac'], bu.inputs['Height'])
    nt.links.new(bu.outputs['Normal'], b.inputs['Normal'])
    nt.links.new(b.outputs['BSDF'], out.inputs['Surface'])
    return m


def leafy(name):
    m, nt, out = mat_new(name)
    g = nt.nodes.new('ShaderNodeNewGeometry')
    p = g.outputs['Position']
    n = noise(nt, p, 2.2, 9.0, 0.7)
    col = ramp(nt, n.outputs['Fac'], [(0.28, (0.016, 0.034, 0.009, 1)),
                                      (0.52, (0.028, 0.052, 0.015, 1)),
                                      (0.76, (0.072, 0.095, 0.026, 1))])
    b = nt.nodes.new('ShaderNodeBsdfPrincipled')
    inp(b, Roughness=0.62, **{'Subsurface Weight': 0.18, 'Subsurface Radius': (0.06, 0.12, 0.03),
                              'Sheen Weight': 0.25})
    nt.links.new(col, b.inputs['Base Color'])
    vor = nt.nodes.new('ShaderNodeTexVoronoi')
    inp(vor, Scale=48.0)
    nt.links.new(p, vor.inputs['Vector'])
    bu = nt.nodes.new('ShaderNodeBump')
    inp(bu, Strength=0.9, Distance=0.03)
    nt.links.new(vor.outputs['Distance'], bu.inputs['Height'])
    nt.links.new(bu.outputs['Normal'], b.inputs['Normal'])
    nt.links.new(b.outputs['BSDF'], out.inputs['Surface'])
    return m


def erode(ob, strength=1.0, levels=3):
    """Real erosion: subdivide the shell, then push it with two shared noise
    fields, so neighbouring stones weather into one another."""
    tex = bpy.data.textures.get("erode")
    if tex is None:
        tex = bpy.data.textures.new("erode", 'CLOUDS')
        tex.noise_scale = 1.8
        tex.noise_depth = 3
    chipt = bpy.data.textures.get("chips")
    if chipt is None:
        chipt = bpy.data.textures.new("chips", 'VORONOI')
        chipt.noise_scale = 0.30
        chipt.noise_intensity = 1.0
    sub = ob.modifiers.new("subd", 'SUBSURF')
    sub.subdivision_type = 'SIMPLE'
    sub.levels = levels
    sub.render_levels = levels
    d1 = ob.modifiers.new("erode", 'DISPLACE')
    d1.texture = tex
    d1.texture_coords = 'GLOBAL'
    d1.direction = 'NORMAL'
    d1.strength = 0.05 * strength
    d1.mid_level = 0.5
    d2 = ob.modifiers.new("chips", 'DISPLACE')
    d2.texture = chipt
    d2.texture_coords = 'GLOBAL'
    d2.direction = 'NORMAL'
    d2.strength = -0.028 * strength
    d2.mid_level = 0.55
    return ob


# ------------------------------------------------------------------ material set
M = {}


def build_materials():
    M['wall'] = stone("wall limestone", (0.300, 0.262, 0.205, 1), (0.196, 0.172, 0.136, 1),
                      courses=True, moss=0.16, rough=0.8)
    M['wall_dark'] = stone("cellar stone", (0.190, 0.172, 0.146, 1), (0.118, 0.108, 0.092, 1),
                           courses=True, moss=0.18, rough=0.86)
    M['ring'] = stone("ring ashlar", (0.305, 0.266, 0.208, 1), (0.198, 0.174, 0.140, 1),
                      courses=True, polar=True, moss=0.18, rough=0.8)
    M['seat'] = stone("worn seat stone", (0.345, 0.316, 0.262, 1), (0.232, 0.212, 0.176, 1),
                      courses=False, moss=0.0, rough=0.68, bump_amt=0.7, z_moss=False)
    M['floor'] = paving("arena paving", (0.292, 0.274, 0.238, 1), (0.188, 0.178, 0.158, 1), moss=0.4)
    M['court'] = paving("court paving", (0.272, 0.254, 0.222, 1), (0.190, 0.180, 0.160, 1), moss=0.3)
    M['coping'] = stone("coping", (0.380, 0.342, 0.280, 1), (0.262, 0.236, 0.196, 1),
                        courses=False, moss=0.06, rough=0.68)
    M['carved'] = stone("carved stone", (0.400, 0.368, 0.314, 1), (0.268, 0.246, 0.210, 1),
                        courses=False, moss=0.05, rough=0.62, bump_amt=0.6)
    M['wood'] = textured("timber", (0.030, 0.017, 0.009, 1), (0.180, 0.108, 0.056, 1),
                         scale=1.4, rough=0.78, bump=0.7, bump_scale=14.0, bump_dist=0.015,
                         stretch=(1.2, 1.2, 5.0))
    M['wood_dark'] = textured("old timber", (0.016, 0.010, 0.006, 1), (0.095, 0.060, 0.033, 1),
                              scale=1.8, rough=0.86, bump=0.8, bump_scale=18.0, bump_dist=0.015,
                              stretch=(1.0, 1.0, 4.0))
    M['iron'] = textured("iron", (0.020, 0.020, 0.021, 1), (0.070, 0.062, 0.052, 1),
                         scale=8.0, rough=0.52, metal=0.85, bump=0.6, bump_scale=30.0)
    M['water'] = textured("water", (0.010, 0.030, 0.028, 1), (0.020, 0.056, 0.046, 1),
                          scale=2.4, rough=0.028, bump=0.16, bump_scale=6.0, bump_dist=0.02,
                          transmission=0.92, ior=1.333)
    M['water_puddle'] = textured("puddle water", (0.022, 0.030, 0.028, 1), (0.040, 0.056, 0.050, 1),
                                 scale=1.4, rough=0.06, bump=0.08, bump_scale=5.0, bump_dist=0.01,
                                 ior=1.36, metal=0.25)
    M['street'] = paving("street setts", (0.185, 0.172, 0.148, 1), (0.125, 0.118, 0.104, 1), moss=0.06)
    M['leaf'] = leafy("foliage")
    M['leaf_dark'] = leafy("foliage dark")
    M['bark'] = textured("bark", (0.028, 0.019, 0.012, 1), (0.095, 0.068, 0.043, 1),
                         scale=2.0, rough=0.9, bump=1.0, bump_scale=16.0, bump_dist=0.05,
                         stretch=(3.0, 3.0, 0.6))
    M['soil'] = textured("soil", (0.020, 0.014, 0.009, 1), (0.062, 0.045, 0.028, 1),
                         scale=5.0, rough=0.98, bump=0.8, bump_scale=28.0, bump_dist=0.03)
    M['sand'] = textured("sand", (0.120, 0.102, 0.078, 1), (0.215, 0.190, 0.150, 1),
                         scale=4.0, rough=0.96, bump=0.35, bump_scale=60.0, bump_dist=0.012)
    M['path'] = textured("packed earth", (0.095, 0.081, 0.058, 1), (0.205, 0.178, 0.130, 1),
                         scale=0.55, rough=0.98, bump=0.5, bump_scale=18.0, bump_dist=0.05)
    M['grass'] = textured("grass", (0.022, 0.040, 0.012, 1), (0.075, 0.098, 0.030, 1),
                          scale=3.0, rough=0.92, bump=0.7, bump_scale=90.0, bump_dist=0.03)
    M['cloth'] = textured("banner cloth", (0.075, 0.020, 0.016, 1), (0.230, 0.078, 0.050, 1),
                          scale=2.2, rough=0.95, bump=0.15, bump_scale=40.0, sheen=0.4)
    return M


# ------------------------------------------------------------------ mesh kit
def bm_new():
    return bmesh.new()


def mesh_obj(bm, name, mat, bevel=0.02, seg=2, smooth=False, mods=True):
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    ob = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    me.materials.append(mat)
    if bevel and mods:
        md = ob.modifiers.new("bevel", 'BEVEL')
        md.width = bevel
        md.segments = seg
        md.limit_method = 'ANGLE'
        md.angle_limit = math.radians(32)
    if smooth:
        for poly in me.polygons:
            poly.use_smooth = True
    return ob


def bm_box(bm, cx, cy, z0, sx, sy, sz, rot=0.0):
    hx, hy = sx / 2, sy / 2
    cr, sr = math.cos(rot), math.sin(rot)
    vs = []
    for dz in (0, sz):
        for dx, dy in ((-hx, -hy), (hx, -hy), (hx, hy), (-hx, hy)):
            vs.append(bm.verts.new((cx + dx * cr - dy * sr, cy + dx * sr + dy * cr, z0 + dz)))
    bm.faces.new((vs[0], vs[1], vs[2], vs[3]))
    bm.faces.new((vs[7], vs[6], vs[5], vs[4]))
    for i in range(4):
        j = (i + 1) % 4
        bm.faces.new((vs[i], vs[j], vs[j + 4], vs[i + 4]))
    return vs


def box(x, y, z0, sx, sy, sz, mat, rot=0.0, bevel=0.03, name="part", disp=0.0):
    bm = bm_new()
    bm_box(bm, x, y, z0, sx, sy, sz, rot)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = mesh_obj(bm, name, mat, bevel=bevel)
    if disp > 0:
        bpy.context.view_layer.objects.active = ob
    return ob


def wall(x1, y1, x2, y2, h=3.0, t=0.9, z0=0.0, mat=None, bevel=0.035, cap=True):
    dx, dy = x2 - x1, y2 - y1
    L = math.hypot(dx, dy)
    if L < 0.06:
        return None
    a = math.atan2(dy, dx)
    ob = box((x1 + x2) / 2, (y1 + y2) / 2, z0, L, t, h, mat or M['wall'], rot=a,
             bevel=bevel, name="wall")
    erode(ob, 1.0, levels=3)
    if cap:
        box((x1 + x2) / 2, (y1 + y2) / 2, z0 + h, L + 0.04, t + 0.12, 0.10,
            M['coping'], rot=a, bevel=0.018, name="wall cap")
    return ob


def wall_run(pts, h=3.0, t=0.9, z0=0.0, mat=None, cap=True):
    for p0, p1 in zip(pts[:-1], pts[1:]):
        wall(*p0, *p1, h=h, t=t, z0=z0, mat=mat, cap=cap)


def gates_on_line(x1, y1, x2, y2, gaps, h=3.0, t=0.9, z0=0.0, mat=None, cap=True):
    """gaps: list of (from,to) as distances along the line."""
    L = math.hypot(x2 - x1, y2 - y1)
    ux, uy = (x2 - x1) / L, (y2 - y1) / L
    cuts = [0.0]
    for a, b in sorted(gaps):
        cuts += [max(0.0, a), min(L, b)]
    cuts.append(L)
    for i in range(0, len(cuts), 2):
        a, b = cuts[i], cuts[i + 1]
        if b - a < 0.1:
            continue
        wall(x1 + ux * a, y1 + uy * a, x1 + ux * b, y1 + uy * b,
             h=h, t=t, z0=z0, mat=mat, cap=cap)


def lintel(x, y, w, d, z, h=0.4, rot=0.0, mat=None):
    return box(x, y, z, w, d, h, mat or M['carved'], rot=rot, bevel=0.03, name="lintel")


def pave(name, x0, y0, x1, y1, cell, z=0.0, gap=0.026, jitter=0.010, mat=None,
         seed=0, shape=None, thick=0.09, bevel=0.008):
    """Individual flagstones with real joints and a little settle, in one mesh."""
    rng = random.Random(seed)
    bm = bm_new()
    nx = max(1, int(round((x1 - x0) / cell)))
    ny = max(1, int(round((y1 - y0) / cell)))
    cw, ch = (x1 - x0) / nx, (y1 - y0) / ny
    for i in range(nx):
        for j in range(ny):
            cx = x0 + (i + 0.5) * cw
            cy = y0 + (j + 0.5) * ch
            if shape and not shape(cx, cy):
                continue
            hw = cw / 2 - gap / 2
            hh = ch / 2 - gap / 2
            zz = z + rng.uniform(-0.012, 0.006)
            pts = []
            for dx, dy in ((-hw, -hh), (hw, -hh), (hw, hh), (-hw, hh)):
                pts.append((cx + dx + rng.uniform(-jitter, jitter),
                            cy + dy + rng.uniform(-jitter, jitter)))
            vs = [bm.verts.new((px, py, zz)) for px, py in pts]
            vsb = [bm.verts.new((px, py, zz - thick)) for px, py in pts]
            bm.faces.new(vs)
            for k in range(4):
                k2 = (k + 1) % 4
                bm.faces.new((vs[k], vsb[k], vsb[k2], vs[k2]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return mesh_obj(bm, name, mat or M['floor'], bevel=bevel, seg=1)


def slab(x, y, z, w, d, thick=0.12, mat=None, rot=0.0):
    return box(x, y, z - thick, w, d, thick, mat or M['coping'], rot=rot,
               bevel=0.012, name="slab")


def disc(x, y, z, r, thick=0.1, mat=None, seg=48, name="disc"):
    bm = bm_new()
    top, bot = [], []
    for i in range(seg):
        a = i * TAU / seg
        top.append(bm.verts.new((x + math.cos(a) * r, y + math.sin(a) * r, z)))
        bot.append(bm.verts.new((x + math.cos(a) * r, y + math.sin(a) * r, z - thick)))
    bm.faces.new(top)
    bm.faces.new(list(reversed(bot)))
    for i in range(seg):
        j = (i + 1) % seg
        bm.faces.new((top[i], bot[i], bot[j], top[j]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return mesh_obj(bm, name, mat or M['floor'], bevel=0.0)


def arc_solid(name, r_in, r_out, a0, a1, z0, z1, mat, nseg=64, cx=0, cy=0, bevel=0.02):
    bm = bm_new()
    ib, ob_, it, ot = [], [], [], []
    for i in range(nseg + 1):
        a = a0 + (a1 - a0) * i / nseg
        ca, sa = math.cos(a), math.sin(a)
        ib.append(bm.verts.new((cx + ca * r_in, cy + sa * r_in, z0)))
        ob_.append(bm.verts.new((cx + ca * r_out, cy + sa * r_out, z0)))
        it.append(bm.verts.new((cx + ca * r_in, cy + sa * r_in, z1)))
        ot.append(bm.verts.new((cx + ca * r_out, cy + sa * r_out, z1)))
    for i in range(nseg):
        bm.faces.new((it[i], ot[i], ot[i + 1], it[i + 1]))       # top
        bm.faces.new((ib[i + 1], ob_[i + 1], ob_[i], ib[i]))     # bottom
        bm.faces.new((ib[i], ib[i + 1], it[i + 1], it[i]))       # inner
        bm.faces.new((ot[i], ot[i + 1], ob_[i + 1], ob_[i]))     # outer
    bm.faces.new((ib[0], it[0], ot[0], ob_[0]))
    bm.faces.new((ob_[-1], ot[-1], it[-1], ib[-1]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return mesh_obj(bm, name, mat, bevel=bevel)


def seat_bowl(name, r0, r1, z0, rise, nsteps, a0, a1, mat, nseg=180, nwedge=26,
              gapang=0.0009, cx=0, cy=0, nose=0.05, lip=0.055):
    """Stepped seating laid in radial wedges: every tread carries a projecting
    nosing, so each course throws its own shadow line from any viewpoint."""
    bm = bm_new()
    d = (r1 - r0) / nsteps
    span = a1 - a0
    wedge = span / nwedge
    for w in range(nwedge):
        wa0 = a0 + w * wedge + gapang
        wa1 = a0 + (w + 1) * wedge - gapang
        n = max(2, int(nseg / nwedge))
        for s in range(nsteps):
            ri = r0 + s * d
            ro = ri + d
            zt = z0 + (s + 1) * rise
            zb = zt - rise
            cols = {k: [] for k in ('tr_in', 'tr_out', 'n_top', 'n_low', 'r_low')}
            for i in range(n + 1):
                a = wa0 + (wa1 - wa0) * i / n
                ca, sa = math.cos(a), math.sin(a)
                cols['tr_in'].append(bm.verts.new((cx + ca * (ri + nose), cy + sa * (ri + nose), zt)))
                cols['tr_out'].append(bm.verts.new((cx + ca * ro, cy + sa * ro, zt)))
                cols['n_top'].append(bm.verts.new((cx + ca * (ri + nose), cy + sa * (ri + nose), zt)))
                cols['n_low'].append(bm.verts.new((cx + ca * (ri + nose), cy + sa * (ri + nose), zt - lip)))
                cols['r_low'].append(bm.verts.new((cx + ca * ri, cy + sa * ri, zt - lip)))
            for i in range(n):
                bm.faces.new((cols['tr_in'][i], cols['tr_out'][i], cols['tr_out'][i + 1], cols['tr_in'][i + 1]))
                bm.faces.new((cols['n_top'][i], cols['n_top'][i + 1], cols['n_low'][i + 1], cols['n_low'][i]))
                bm.faces.new((cols['n_low'][i], cols['n_low'][i + 1], cols['r_low'][i + 1], cols['r_low'][i]))
            # riser, straight down to the top of the step below
            low = []
            for i in range(n + 1):
                a = wa0 + (wa1 - wa0) * i / n
                ca, sa = math.cos(a), math.sin(a)
                low.append(bm.verts.new((cx + ca * ri, cy + sa * ri, zb)))
            for i in range(n):
                bm.faces.new((cols['r_low'][i], low[i], low[i + 1], cols['r_low'][i + 1]))
            # cheeks, one closed profile per step
            for a in (wa0, wa1):
                ca, sa = math.cos(a), math.sin(a)
                pts = ((ri, zb), (ri, zt - lip), (ri + nose, zt - lip), (ri + nose, zt), (ro, zt), (ro, zb))
                vs = [bm.verts.new((cx + ca * r, cy + sa * r, z)) for r, z in pts]
                bm.faces.new(vs)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return mesh_obj(bm, name, mat, bevel=0.01)


def stairs(name, cx, cy, angle, width, run, z0, z1, steps, mat, solid=True, bevel=0.018):
    """A straight flight ascending along local +Y, then rotated into place."""
    bm = bm_new()
    rise = (z1 - z0) / steps
    step = run / steps
    for i in range(steps):
        y0 = i * step
        ztop = z0 + (i + 1) * rise
        zb = z0 - 0.35 if solid else z0 + i * rise
        bm_box(bm, 0, (y0 + run) / 2, zb, width, run - y0, ztop - zb, 0.0)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = mesh_obj(bm, name, mat, bevel=bevel)
    ob.rotation_euler = (0, 0, angle - math.pi / 2)
    ob.location = (cx, cy, 0)
    return ob


def curved_stairs(name, r_in, r_out, a0, a1, z0, z1, steps, mat, nseg=26):
    """Flight that climbs an arc: each tread is a solid annular sector."""
    bm = bm_new()
    dr = (r_out - r_in) / steps
    rise = (z1 - z0) / steps
    n = nseg
    for s in range(steps):
        ri = r_in + s * dr
        ro = ri + dr
        zt = z0 + (s + 1) * rise
        it, ot = [], []
        for i in range(n + 1):
            a = a0 + (a1 - a0) * i / n
            ca, sa = math.cos(a), math.sin(a)
            it.append(bm.verts.new((ca * ri, sa * ri, zt)))
            ot.append(bm.verts.new((ca * ro, sa * ro, zt)))
        ib = [bm.verts.new((v.co.x, v.co.y, z0 - 0.3)) for v in it]
        ob_ = [bm.verts.new((v.co.x, v.co.y, z0 - 0.3)) for v in ot]
        for i in range(n):
            bm.faces.new((it[i], ot[i], ot[i + 1], it[i + 1]))       # tread
            bm.faces.new((ot[i], ot[i + 1], ob_[i + 1], ob_[i]))     # outer face
            bm.faces.new((ib[i], ib[i + 1], it[i + 1], it[i]))       # inner face
            bm.faces.new((ob_[i], ob_[i + 1], ib[i + 1], ib[i]))     # underside
        bm.faces.new((ib[0], it[0], ot[0], ob_[0]))
        bm.faces.new((ob_[-1], ot[-1], it[-1], ib[-1]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return mesh_obj(bm, name, mat, bevel=0.014)


def column(x, y, z0, h, r=0.34, mat=None, broken=0.0, flare=0.06):
    bm = bm_new()
    seg = 24
    rings = [(0.0, r * (1 + flare)), (0.18, r * 1.06), (h * 0.5, r), (h - 0.12, r * 0.94), (h, r * 1.18)]
    ring_vs = []
    for z, rr in rings:
        vs = []
        for i in range(seg):
            a = i * TAU / seg
            vs.append(bm.verts.new((x + math.cos(a) * rr, y + math.sin(a) * rr, z0 + z)))
        ring_vs.append(vs)
    for k in range(len(rings) - 1):
        for i in range(seg):
            j = (i + 1) % seg
            bm.faces.new((ring_vs[k][i], ring_vs[k][j], ring_vs[k + 1][j], ring_vs[k + 1][i]))
    bm.faces.new(list(reversed(ring_vs[0])))
    bm.faces.new(ring_vs[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return mesh_obj(bm, "column", mat or M['carved'], bevel=0.01)


def urn(x, y, z0, h=0.9, r=0.34, mat=None):
    prof = [(0.0, 0.30), (0.06, 0.34), (0.30, 0.52), (0.55, 0.44), (0.78, 0.23), (0.90, 0.27), (1.0, 0.30)]
    bm = bm_new()
    seg = 22
    rings = []
    for t, rr in prof:
        vs = []
        for i in range(seg):
            a = i * TAU / seg
            vs.append(bm.verts.new((x + math.cos(a) * r * rr, y + math.sin(a) * r * rr, z0 + t * h)))
        rings.append(vs)
    for k in range(len(rings) - 1):
        for i in range(seg):
            j = (i + 1) % seg
            bm.faces.new((rings[k][i], rings[k][j], rings[k + 1][j], rings[k + 1][i]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = mesh_obj(bm, "urn", mat or M['carved'], bevel=0.006)
    for p in ob.data.polygons:
        p.use_smooth = True
    return ob


def barrel(x, y, z0=0.0, r=0.34, h=0.92, mat=None, rot=0.0):
    bm = bm_new()
    seg = 20
    rings = [(0.0, 0.86), (0.12, 1.0), (0.5, 1.06), (0.88, 1.0), (1.0, 0.86)]
    rv = []
    for t, rr in rings:
        vs = []
        for i in range(seg):
            a = i * TAU / seg
            vs.append(bm.verts.new((math.cos(a) * r * rr, math.sin(a) * r * rr, t * h)))
        rv.append(vs)
    for k in range(len(rv) - 1):
        for i in range(seg):
            j = (i + 1) % seg
            bm.faces.new((rv[k][i], rv[k][j], rv[k + 1][j], rv[k + 1][i]))
    bm.faces.new(list(reversed(rv[0])))
    bm.faces.new(rv[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = mesh_obj(bm, "barrel", mat or M['wood'], bevel=0.008)
    for p in ob.data.polygons:
        p.use_smooth = True
    ob.rotation_euler = (0, 0, rot)
    ob.location = (x, y, z0)
    # iron hoops
    for t in (0.14, 0.5, 0.86):
        rr = r * (1.0 + 0.06 * (1 - abs(t - 0.5) * 2)) + 0.006
        bm3 = bm_new()
        bot, top = [], []
        for i in range(seg):
            a = i * TAU / seg
            bot.append(bm3.verts.new((math.cos(a) * rr, math.sin(a) * rr, t * h)))
            top.append(bm3.verts.new((math.cos(a) * rr, math.sin(a) * rr, t * h + 0.055)))
        for i in range(seg):
            j = (i + 1) % seg
            bm3.faces.new((bot[i], bot[j], top[j], top[i]))
        bmesh.ops.recalc_face_normals(bm3, faces=bm3.faces)
        hoop = mesh_obj(bm3, "hoop", M['iron'], bevel=0.0)
        hoop.rotation_euler = (0, 0, rot)
        hoop.location = (x, y, z0)
    return ob


def crate(x, y, z0=0.0, s=0.62, h=None, rot=0.0, mat=None):
    h = h or s
    ob = box(x, y, z0, s, s, h, mat or M['wood'], rot=rot, bevel=0.02, name="crate")
    for dz in (0.08, h - 0.09):
        box(x, y, z0 + dz, s + 0.035, s + 0.035, 0.06, M['wood_dark'], rot=rot,
            bevel=0.01, name="crate band")
    return ob


def bench(x, y, z0, length=2.4, rot=0.0, mat=None, legs=2):
    box(x, y, z0 + 0.40, length, 0.46, 0.10, mat or M['wood'], rot=rot, bevel=0.02, name="seat")
    for s in (-1, 1):
        lx = x + math.cos(rot) * s * (length / 2 - 0.25)
        ly = y + math.sin(rot) * s * (length / 2 - 0.25)
        box(lx, ly, z0, 0.16, 0.40, 0.40, mat or M['wood'], rot=rot, bevel=0.015, name="leg")


def table(x, y, z0, w=4.4, d=1.25, h=0.78, rot=0.0):
    box(x, y, z0 + h - 0.10, w, d, 0.12, M['wood'], rot=rot, bevel=0.02, name="table top")
    for sx in (-1, 1):
        for sy in (-1, 1):
            lx = x + math.cos(rot) * sx * (w / 2 - 0.30) - math.sin(rot) * sy * (d / 2 - 0.20)
            ly = y + math.sin(rot) * sx * (w / 2 - 0.30) + math.cos(rot) * sy * (d / 2 - 0.20)
            box(lx, ly, z0, 0.15, 0.15, h - 0.10, M['wood_dark'], rot=rot, bevel=0.01, name="leg")


def rack(x, y, z0, length=4.0, depth=0.62, h=1.7, rot=0.0):
    """Open shelving: four uprights and three boards, for the stores wing."""
    for sx in (-1, 1):
        for sy in (-1, 1):
            lx = x + math.cos(rot) * sx * (length / 2 - 0.1) - math.sin(rot) * sy * (depth / 2 - 0.05)
            ly = y + math.sin(rot) * sx * (length / 2 - 0.1) + math.cos(rot) * sy * (depth / 2 - 0.05)
            box(lx, ly, z0, 0.11, 0.11, h, M['wood_dark'], rot=rot, bevel=0.008, name="rack post")
    for t in (0.30, 0.92, 1.52):
        box(x, y, z0 + t, length, depth, 0.07, M['wood'], rot=rot, bevel=0.01, name="rack shelf")


def planter(x, y, z0, w, d, rot=0.0, soil=True):
    wall(x - w / 2, y - d / 2, x + w / 2, y - d / 2, h=0.42, t=0.22, z0=z0, cap=False)
    wall(x - w / 2, y + d / 2, x + w / 2, y + d / 2, h=0.42, t=0.22, z0=z0, cap=False)
    wall(x - w / 2, y - d / 2, x - w / 2, y + d / 2, h=0.42, t=0.22, z0=z0, cap=False)
    wall(x + w / 2, y - d / 2, x + w / 2, y + d / 2, h=0.42, t=0.22, z0=z0, cap=False)
    if soil:
        box(x, y, z0, w - 0.34, d - 0.34, 0.34, M['soil'], rot=rot, bevel=0.01, name="soil")
    return None


# ------------------------------------------------------------------ greenery
def blob(x, y, z, r, mat, seed=0, squash=0.7, subd=2, amp=0.26):
    rng = random.Random(seed)
    bm = bm_new()
    bmesh.ops.create_icosphere(bm, subdivisions=subd, radius=1.0)
    for v in bm.verts:
        d = 1.0 + rng.uniform(-amp, amp)
        v.co = Vector((v.co.x * d * r, v.co.y * d * r, v.co.z * d * r * squash))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = mesh_obj(bm, "foliage", mat or M['leaf'], bevel=0.0)
    ob.location = (x, y, z)
    for p in ob.data.polygons:
        p.use_smooth = True
    return ob


def bush(x, y, z0, s=1.0, seed=0, dark=False):
    rng = random.Random(seed)
    mat = M['leaf_dark'] if dark else M['leaf']
    for i in range(rng.randint(3, 5)):
        a = rng.uniform(0, TAU)
        rr = rng.uniform(0, 0.34) * s
        rr2 = rng.uniform(0.30, 0.52) * s
        blob(x + math.cos(a) * rr, y + math.sin(a) * rr, z0 + rr2 * 0.55,
             rr2, mat, seed=seed * 17 + i, squash=rng.uniform(0.55, 0.8))
    # a couple of taller sprigs
    for i in range(rng.randint(1, 3)):
        a = rng.uniform(0, TAU)
        blob(x + math.cos(a) * 0.18 * s, y + math.sin(a) * 0.18 * s, z0 + 0.42 * s,
             0.20 * s, mat, seed=seed * 31 + i, squash=1.25)


def tree(x, y, z0, h=6.0, r=2.0, seed=3):
    rng = random.Random(seed)
    # trunk, leaning slightly
    bm = bm_new()
    seg = 10
    rings = []
    for k in range(6):
        t = k / 5
        zz = t * h * 0.62
        rr = 0.30 * (1 - 0.55 * t)
        ox = math.sin(t * 1.5 + seed) * 0.28 * t * h * 0.1
        vs = []
        for i in range(seg):
            a = i * TAU / seg
            vs.append(bm.verts.new((x + ox + math.cos(a) * rr, y + math.sin(a) * rr, z0 + zz)))
        rings.append(vs)
    for k in range(len(rings) - 1):
        for i in range(seg):
            j = (i + 1) % seg
            bm.faces.new((rings[k][i], rings[k][j], rings[k + 1][j], rings[k + 1][i]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = mesh_obj(bm, "trunk", M['bark'], bevel=0.0)
    for p in ob.data.polygons:
        p.use_smooth = True
    # branches
    top = z0 + h * 0.60
    for i in range(5):
        a = i * TAU / 5 + rng.uniform(-0.3, 0.3)
        bl = rng.uniform(1.2, 2.0)
        bx = x + math.cos(a) * bl * 0.45
        by = y + math.sin(a) * bl * 0.45
        box((x + bx) / 2, (y + by) / 2, top - 0.1, bl * 0.5, 0.12, 0.12,
            M['bark'], rot=a, bevel=0.02, name="branch")
    # canopy
    for i in range(9):
        a = rng.uniform(0, TAU)
        rr = rng.uniform(0, r * 0.62)
        z = top + rng.uniform(-0.2, 0.9)
        blob(x + math.cos(a) * rr, y + math.sin(a) * rr, z,
             r * rng.uniform(0.34, 0.55), M['leaf'], seed=seed * 13 + i, squash=0.65)
    for i in range(4):
        a = rng.uniform(0, TAU)
        blob(x + math.cos(a) * r * 0.3, y + math.sin(a) * r * 0.3,
             top + 0.45 + rng.uniform(0, 0.6), r * 0.28, M['leaf_dark'],
             seed=seed * 7 + i, squash=0.6)


def leaf_patch(x, y, z, w, h, n=120, seed=0, facing='y', dir=1):
    """Loose ivy on a wall: small cupped quads, cheap and reads as leaves."""
    rng = random.Random(seed)
    bm = bm_new()
    for i in range(n):
        u = rng.uniform(-0.5, 0.5) * w
        v = rng.uniform(-0.5, 0.5) * h
        sz = rng.uniform(0.055, 0.12)
        cx = x + (u if facing != 'y' else u)
        cy = y + (v if facing == 'y' else 0)
        cz = z + (v if facing != 'y' else 0)
        verts = []
        for k in range(4):
            a = k * TAU / 4 + rng.uniform(-0.2, 0.2)
            verts.append((math.cos(a) * sz, math.sin(a) * sz * 1.4))
        vs = []
        for dx, dy in verts:
            if facing == 'y':
                vs.append(bm.verts.new((cx + dx, cy + dir * 0.01, cz + dy)))
            else:
                vs.append(bm.verts.new((cx + dir * 0.01, cy + dx, cz + dy)))
        bm.faces.new(vs)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return mesh_obj(bm, "ivy", M['leaf'], bevel=0.0)


def rock(x, y, z0=0.0, s=0.3, mat=None, seed=0):
    rng = random.Random(seed + int(x * 31 + y * 7))
    bm = bm_new()
    bmesh.ops.create_icosphere(bm, subdivisions=1, radius=1.0)
    for v in bm.verts:
        v.co.x *= rng.uniform(0.7, 1.3) * s
        v.co.y *= rng.uniform(0.6, 1.2) * s
        v.co.z *= rng.uniform(0.4, 0.8) * s
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = mesh_obj(bm, "stone", mat or M['seat'], bevel=0.012)
    ob.location = (x, y, z0)
    ob.rotation_euler = (0, 0, rng.uniform(0, TAU))
    return ob


def puddle(x, y, z, r, seed=0, mat=None, flat=True):
    rng = random.Random(seed)
    bm = bm_new()
    n = 48
    rim = []
    for i in range(n):
        a = i * TAU / n
        rr = r * rng.uniform(0.7, 1.0) * (1.0 + 0.16 * math.sin(a * 3 + seed))
        rim.append(bm.verts.new((x + math.cos(a) * rr, y + math.sin(a) * rr, z + 0.004)))
    hub = bm.verts.new((x, y, z + 0.004))
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((hub, rim[i], rim[j]))
    for f in bm.faces:
        if f.normal.z < 0:
            f.normal_flip()
    return mesh_obj(bm, "puddle", mat or M['water_puddle'], bevel=0.0)


def patch(x, y, z, r, seed=0, mat=None, n=40, jitter=0.28):
    """A soft stain on the ground: jittered rim, fanned from the centre so the
    polygon can never fold over itself."""
    rng = random.Random(seed)
    bm = bm_new()
    rim = []
    for i in range(n):
        a = i * TAU / n
        rr = r * (1 - jitter * rng.random() * 0.5 - jitter * 0.25)
        rim.append(bm.verts.new((x + math.cos(a) * rr, y + math.sin(a) * rr, z)))
    hub = bm.verts.new((x, y, z))
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((hub, rim[i], rim[j]))
    for f in bm.faces:
        if f.normal.z < 0:
            f.normal_flip()
    return mesh_obj(bm, "patch", mat or M['sand'], bevel=0.0)


def ground_ring(name, r0, r1, z, mat, seg=128, rings=9):
    """A wide ground plane with a hole where the built precinct sits, so the
    sunken arena is never capped over by the surrounding land."""
    bm = bm_new()
    cols = []
    for k in range(rings + 1):
        t = (k / rings) ** 2.2
        r = r0 + (r1 - r0) * t
        col = []
        for i in range(seg):
            a = i * TAU / seg
            col.append(bm.verts.new((math.cos(a) * r, math.sin(a) * r, z)))
        cols.append(col)
    for k in range(rings):
        for i in range(seg):
            j = (i + 1) % seg
            bm.faces.new((cols[k][i], cols[k][j], cols[k + 1][j], cols[k + 1][i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return mesh_obj(bm, name, mat, bevel=0.0)


def leaf_mass(x, y, z, r, seed=0, mat=None, clumps=15, subdiv=1):
    """A canopy built from many small, deformed leaf clusters in one mesh, so
    the silhouette breaks up instead of reading as a green ball."""
    rng = random.Random(seed)
    bm = bm_new()
    seg, rings = 9, 5
    for c in range(clumps):
        a = rng.uniform(0, TAU)
        rr = r * (rng.uniform(0.15, 0.75) ** 0.7)
        cz = z + r * rng.uniform(-0.35, 0.42)
        cx, cy = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85
        s = r * rng.uniform(0.20, 0.36)
        verts = []
        for k in range(rings + 1):
            phi = math.pi * k / rings
            for i in range(seg):
                th = TAU * i / seg + k * 0.35
                nx, ny, nz = math.sin(phi) * math.cos(th), math.sin(phi) * math.sin(th), math.cos(phi)
                f = 1.0 + rng.uniform(-0.28, 0.28)
                verts.append(bm.verts.new((cx + nx * s * f, cy + ny * s * f, cz + nz * s * f * 0.8)))
        for k in range(rings):
            for i in range(seg):
                j = (i + 1) % seg
                a0 = k * seg + i
                a1 = k * seg + j
                b0 = (k + 1) * seg + i
                b1 = (k + 1) * seg + j
                bm.faces.new((verts[a0], verts[a1], verts[b1], verts[b0]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    ob = mesh_obj(bm, "canopy", mat or M['leaf'], bevel=0.0)
    for p in ob.data.polygons:
        p.use_smooth = True
    return ob
