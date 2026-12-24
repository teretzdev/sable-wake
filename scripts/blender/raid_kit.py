"""Phase 1 raid material kit (April 2026 style pass for sable-wake).

Builds every depot prop as a named template root, all at the world origin, so
OhMyGame's Blender export makes one GLB the Three.js raid scene can clone.

Run through OhMyGame:
  omg blender script scripts/blender/raid_kit.py --arg assets-src/raid-kit.blend
  omg blender export assets-src/raid-kit.blend --to public/models/raid --name raid-kit

Axes: Blender X = three X, Blender Y = -three Z, Blender Z = three up (Y).
"""

import os
import sys
import math

import bpy

# ----- Args -----

argv = sys.argv
out_blend = "assets-src/raid-kit.blend"
if "--" in argv:
    rest = argv[argv.index("--") + 1 :]
    if rest:
        out_blend = rest[0]
if not os.path.isabs(out_blend):
    out_blend = os.path.abspath(out_blend)

# ----- Clean scene -----

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene

# ----- Materials -----


def srgb_to_linear(c):
    if c <= 0.04045:
        return c / 12.92
    return ((c + 0.055) / 1.055) ** 2.4


def hex_lin(h):
    h = h.lstrip("#")
    r = int(h[0:2], 16) / 255.0
    g = int(h[2:4], 16) / 255.0
    b = int(h[4:6], 16) / 255.0
    return (srgb_to_linear(r), srgb_to_linear(g), srgb_to_linear(b), 1.0)


_mats = {}


def material(name, colour, metallic=0.05, roughness=0.85, emission=None, emission_strength=0.0):
    if name in _mats:
        return _mats[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = None
    for n in m.node_tree.nodes:
        if n.type == "BSDF_PRINCIPLED":
            bsdf = n
            break
    if bsdf is not None:
        bsdf.inputs["Base Color"].default_value = hex_lin(colour)
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
        if emission:
            bsdf.inputs["Emission Color"].default_value = hex_lin(emission)
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    _mats[name] = m
    return m


# Palette (matches the greybox colours, with more material contrast)
M = {
    "wall_depot": material("wall_depot", "#6b7075", 0.1, 0.88),
    "wall_depot_trim": material("wall_depot_trim", "#53585d", 0.2, 0.8),
    "wall_room": material("wall_room", "#7a5a3a", 0.05, 0.95),
    "wall_room_trim": material("wall_room_trim", "#5c4127", 0.05, 0.95),
    "gate_metal": material("gate_metal", "#8d949a", 0.4, 0.5),
    "gate_dark": material("gate_dark", "#565d64", 0.45, 0.55),
    "hazard": material("hazard", "#d9a520", 0.1, 0.7, "#6b4c00", 0.3),
    "crate_wood": material("crate_wood", "#7d6a4f", 0.03, 0.92),
    "crate_wood_b": material("crate_wood_b", "#8a7658", 0.03, 0.92),
    "crate_metal": material("crate_metal", "#4c5157", 0.45, 0.55),
    "tank_steel": material("tank_steel", "#5d6770", 0.45, 0.52),
    "tank_band": material("tank_band", "#444c54", 0.5, 0.5),
    "pipe_steel": material("pipe_steel", "#6f7880", 0.5, 0.45),
    "concrete": material("concrete", "#6f7276", 0.05, 0.95),
    "tower_metal": material("tower_metal", "#5f666c", 0.3, 0.75),
    "catwalk_steel": material("catwalk_steel", "#7b838a", 0.4, 0.5),
    "vent_metal": material("vent_metal", "#5e432b", 0.15, 0.9),
    "reactor_base": material("reactor_base", "#4a5259", 0.5, 0.6),
    "reactor_core": material("reactor_core", "#eef8ff", 0.0, 0.25, "#cfe9ff", 2.6),
    "reactor_ring": material("reactor_ring", "#39424a", 0.55, 0.45),
    "road": material("road", "#3b3e42", 0.05, 0.95),
    "exit_frame": material("exit_frame", "#35d07a", 0.1, 0.5, "#35d07a", 0.8),
    "exit_dark": material("exit_dark", "#3c454d", 0.45, 0.55),
    "loot_common": material("loot_common", "#e8c547", 0.15, 0.55, "#6b5a10", 0.5),
    "loot_rare": material("loot_rare", "#f08a2a", 0.15, 0.5, "#7a3d0a", 0.65),
    "loot_heavy": material("loot_heavy", "#e05a2a", 0.2, 0.55, "#5a2008", 0.5),
    "loot_fuel": material("loot_fuel", "#ffffff", 0.0, 0.25, "#ffffff", 1.8),
    "loot_dark": material("loot_dark", "#3a3d40", 0.45, 0.55),
    "foot_body": material("foot_body", "#3f8cff", 0.1, 0.5, "#1b4f9e", 0.5),
    "foot_dark": material("foot_dark", "#22324a", 0.2, 0.7),
    "mecha_body": material("mecha_body", "#8b9095", 0.25, 0.65),
    "mecha_trim": material("mecha_trim", "#6e747a", 0.3, 0.65),
    "mecha_dark": material("mecha_dark", "#3d4349", 0.4, 0.6),
    "mecha_light": material("mecha_light", "#9fd8ff", 0.1, 0.3, "#4fa8ff", 1.6),
}

# ----- Mesh helpers -----


def _finish(obj, parent, loc, rot, name):
    obj.name = name
    if parent is not None:
        obj.parent = parent
    obj.location = loc
    obj.rotation_euler = rot
    return obj


def new_root(name):
    e = bpy.data.objects.new(name, None)
    e.empty_display_size = 0.2
    bpy.context.collection.objects.link(e)
    e.location = (0.0, 0.0, 0.0)
    return e


def empty(name, parent, loc=(0.0, 0.0, 0.0)):
    return _finish(new_root(name), parent, loc, (0.0, 0.0, 0.0), name)


def box(name, size, loc, mat, parent, rot=(0.0, 0.0, 0.0), bevel=0.0):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.0, 0.0))
    o = bpy.context.active_object
    o.data.name = name
    o.data.transform(__import__("mathutils").Matrix.Diagonal((size[0], size[1], size[2], 1.0)))
    o.data.materials.append(mat)
    if bevel > 0:
        mod = o.modifiers.new("bevel", "BEVEL")
        mod.width = bevel
        mod.segments = 1
        mod.limit_method = "ANGLE"
        mod.angle_limit = math.radians(40)
    return _finish(o, parent, loc, rot, name)


def cyl(name, radius, depth, loc, mat, parent, rot=(0.0, 0.0, 0.0), segments=14, radius_top=None):
    if radius_top is None:
        bpy.ops.mesh.primitive_cylinder_add(vertices=segments, radius=radius, depth=depth, location=(0.0, 0.0, 0.0))
    else:
        bpy.ops.mesh.primitive_cone_add(
            vertices=segments, radius1=radius, radius2=radius_top, depth=depth, location=(0.0, 0.0, 0.0)
        )
    o = bpy.context.active_object
    o.data.name = name
    o.data.materials.append(mat)
    return _finish(o, parent, loc, rot, name)


def sphere(name, radius, loc, mat, parent, segments=14):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=max(6, segments // 2), radius=radius, location=(0.0, 0.0, 0.0))
    o = bpy.context.active_object
    o.data.name = name
    o.data.materials.append(mat)
    return _finish(o, parent, loc, (0.0, 0.0, 0.0), name)


def torus(name, major, minor, loc, mat, parent, rot=(0.0, 0.0, 0.0)):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, major_segments=20, minor_segments=6, location=(0.0, 0.0, 0.0))
    o = bpy.context.active_object
    o.data.name = name
    o.data.materials.append(mat)
    return _finish(o, parent, loc, rot, name)


# =====================================================================
# Templates (each root stays at the origin; three.js clones it)
# =====================================================================

# --- Crates (data: w 3, d 3, h ~3) ---
root = new_root("kit_crates")
crates = [
    (-0.6, 0.5, 0.7, 1.4, 1.4, 1.4, 0.06, "crate_wood"),
    (0.65, 0.45, 0.6, 1.25, 1.3, 1.2, -0.09, "crate_wood_b"),
    (-0.5, -0.65, 0.55, 1.3, 1.2, 1.1, 0.14, "crate_wood_b"),
    (0.55, -0.5, 0.95, 1.2, 1.15, 1.9, -0.12, "crate_wood"),
    (-0.1, 0.1, 2.35, 1.1, 1.1, 1.2, 0.2, "crate_wood_b"),
]
for i, (x, y, z, sx, sy, sz, rz, mk) in enumerate(crates):
    box(f"crate_{i}", (sx, sy, sz), (x, y, z), M[mk], root, rot=(0.0, 0.0, rz), bevel=0.05)
    # steel corner straps
    for dz in (-sz * 0.36, sz * 0.36):
        box(f"crate_{i}_strap_a_{dz}", (sx + 0.05, sy * 0.14, 0.1), (x, y, z + dz), M["crate_metal"], root, rot=(0.0, 0.0, rz))
    box(f"crate_{i}_band", (sx * 0.12, sy + 0.05, sz + 0.03), (x, y, z), M["crate_metal"], root, rot=(0.0, 0.0, rz))

# --- Tank ---
root = new_root("kit_tank")
cyl("tank_barrel", 0.95, 4.6, (0.0, 0.0, 1.2), M["tank_steel"], root, rot=(0.0, math.pi / 2, 0.0), segments=18)
for bx in (-1.35, 0.0, 1.35):
    cyl(f"tank_band_{bx}", 1.0, 0.24, (bx, 0.0, 1.2), M["tank_band"], root, rot=(0.0, math.pi / 2, 0.0), segments=18)
for cx in (-2.3, 2.3):
    sphere(f"tank_cap_{cx}", 0.95, (cx * 0.97, 0.0, 1.2), M["tank_steel"], root, segments=14).scale = (0.35, 1.0, 1.0)
box("tank_saddle_a", (0.4, 1.9, 0.75), (-1.4, 0.0, 0.37), M["tower_metal"], root, bevel=0.04)
box("tank_saddle_b", (0.4, 1.9, 0.75), (1.4, 0.0, 0.37), M["tower_metal"], root, bevel=0.04)
cyl("tank_valve", 0.16, 0.4, (0.0, 0.0, 2.3), M["tank_band"], root, segments=10)
cyl("tank_valve_wheel", 0.28, 0.08, (0.0, 0.0, 2.55), M["hazard"], root, segments=10)
box("tank_plate", (1.1, 0.08, 0.5), (0.0, -0.97, 1.25), M["hazard"], root)

# --- Pipe ---
root = new_root("kit_pipe")
cyl("pipe_body", 0.48, 6.8, (0.0, 0.0, 0.75), M["pipe_steel"], root, rot=(0.0, math.pi / 2, 0.0), segments=14)
for fx in (-2.8, 2.8):
    cyl(f"pipe_flange_{fx}", 0.62, 0.18, (fx, 0.0, 0.75), M["tank_band"], root, rot=(0.0, math.pi / 2, 0.0), segments=14)
for sx in (-2.2, 2.2):
    box(f"pipe_post_{sx}", (0.35, 1.1, 0.5), (sx, 0.0, 0.25), M["tower_metal"], root, bevel=0.04)

# --- Broken wall ---
root = new_root("kit_brokenwall")
chunks = [
    (-1.5, 0.0, 0.85, 1.1, 0.7, 1.7, 0.1, 0.0, 0.08),
    (-0.45, -0.05, 0.7, 1.0, 0.75, 1.4, -0.08, 0.25, -0.06),
    (0.55, 0.05, 0.95, 1.05, 0.7, 1.9, 0.12, -0.15, 0.1),
    (1.5, -0.1, 0.55, 0.95, 0.7, 1.1, -0.18, 0.4, -0.12),
]
for i, (x, y, z, sx, sy, sz, rx, ry, rz) in enumerate(chunks):
    box(f"broken_chunk_{i}", (sx, sy, sz), (x, y, z), M["concrete"], root, rot=(rx, ry, rz), bevel=0.06)
# rebar rods sticking out of the chunks
for i, (x, y, z, rx) in enumerate([(-1.0, 0.35, 1.5, 0.5), (0.3, 0.3, 1.7, -0.4), (1.2, 0.2, 1.1, 0.7)]):
    cyl(f"broken_rebar_{i}", 0.04, 0.9, (x, y, z), M["gate_dark"], root, rot=(rx, 0.3, 0.0), segments=6)

# --- Tower ---
root = new_root("kit_tower")
cyl("tower_base", 2.1, 7.4, (0.0, 0.0, 3.7), M["tower_metal"], root, rot=(0.0, 0.0, 0.0), segments=18)
cyl("tower_foot", 2.4, 0.5, (0.0, 0.0, 0.25), M["concrete"], root, segments=18)
box("tower_platform", (3.0, 3.0, 0.3), (0.0, 0.0, 6.9), M["gate_dark"], root, bevel=0.04)
box("tower_cabin", (2.6, 2.6, 1.4), (0.0, 0.0, 7.6), M["wall_depot"], root, bevel=0.06)
box("tower_windows", (2.66, 2.66, 0.36), (0.0, 0.0, 7.8), M["tower_metal"], root)
box("tower_roof", (2.9, 2.9, 0.16), (0.0, 0.0, 8.38), M["gate_dark"], root)
cyl("tower_mast", 0.07, 1.4, (0.7, 0.0, 9.1), M["gate_metal"], root, segments=8)
box("tower_lamp", (0.42, 0.42, 0.3), (-0.7, -0.9, 8.55), M["hazard"], root)
cyl("tower_rail_post_a", 0.06, 1.0, (1.45, 1.45, 7.35), M["catwalk_steel"], root, segments=6)
cyl("tower_rail_post_b", 0.06, 1.0, (-1.45, 1.45, 7.35), M["catwalk_steel"], root, segments=6)

# --- Catwalk ---
root = new_root("kit_catwalk")
box("catwalk_deck", (7.0, 2.2, 0.25), (0.0, 0.0, 3.0), M["catwalk_steel"], root, bevel=0.04)
for lx in (-3.25, -1.1, 1.1, 3.25):
    for ly in (-0.95, 0.95):
        box(f"catwalk_leg_{lx}_{ly}", (0.22, 0.22, 3.0), (lx, ly, 1.5), M["tower_metal"], root)
for ly in (-1.05, 1.05):
    box(f"catwalk_rail_{ly}", (7.0, 0.12, 0.12), (0.0, ly, 3.95), M["catwalk_steel"], root)
    for lx in (-3.3, -1.1, 1.1, 3.3):
        box(f"catwalk_rail_post_{lx}_{ly}", (0.1, 0.1, 0.85), (lx, ly, 3.55), M["catwalk_steel"], root)
    box(f"catwalk_kick_{ly}", (7.0, 0.06, 0.18), (0.0, ly * 0.94, 3.24), M["gate_dark"], root)

# --- Ramp ---
root = new_root("kit_ramp")
ang = math.atan2(1.5, 3.5)
box("ramp_deck", (3.5, 2.2, 0.18), (0.0, 0.0, 0.75), M["catwalk_steel"], root, rot=(0.0, -ang, 0.0), bevel=0.03)
for ly in (-1.0, 1.0):
    box(f"ramp_rail_{ly}", (3.5, 0.08, 0.08), (0.0, ly, 1.2), M["hazard"], root, rot=(0.0, -ang, 0.0))
box("ramp_support", (0.18, 2.0, 1.45), (1.6, 0.0, 0.72), M["tower_metal"], root)

# --- Vent tunnel (data: 2.4 wide, 16 long, ~2.5 high; centre at vent x, z) ---
root = new_root("kit_vent")
L = 16.0
for sx in (-1.05, 1.05):
    box(f"vent_side_{sx}", (0.3, L, 2.2), (sx, 0.0, 1.1), M["vent_metal"], root, bevel=0.04)
    for ry in (-7.0, -3.5, 0.0, 3.5, 7.0):
        box(f"vent_rib_{sx}_{ry}", (0.38, 0.22, 2.24), (sx, ry, 1.1), M["tank_band"], root)
box("vent_top", (2.4, L, 0.3), (0.0, 0.0, 2.35), M["vent_metal"], root, bevel=0.04)
for ry in (-7.0, -3.5, 0.0, 3.5, 7.0):
    box(f"vent_top_rib_{ry}", (2.46, 0.24, 0.14), (0.0, ry, 2.54), M["tank_band"], root)
box("vent_floor", (1.8, L, 0.08), (0.0, 0.0, 0.04), M["tank_band"], root)

# --- Wide gate pieces ---
root = new_root("kit_gate_pillar_x")
box("gate_pillar_x", (0.8, 1.2, 5.0), (0.0, 0.0, 2.5), M["gate_metal"], root, bevel=0.06)
box("gate_pillar_x_band", (0.86, 1.26, 0.45), (0.0, 0.0, 1.1), M["hazard"], root)
box("gate_pillar_x_cap", (0.95, 1.35, 0.28), (0.0, 0.0, 5.05), M["gate_dark"], root, bevel=0.03)

root = new_root("kit_gate_pillar_z")
box("gate_pillar_z", (1.2, 0.8, 5.0), (0.0, 0.0, 2.5), M["gate_metal"], root, bevel=0.06)
box("gate_pillar_z_band", (1.26, 0.86, 0.45), (0.0, 0.0, 1.1), M["hazard"], root)
box("gate_pillar_z_cap", (1.35, 0.95, 0.28), (0.0, 0.0,5.05), M["gate_dark"], root, bevel=0.03)

root = new_root("kit_gate_bar")
box("gate_bar", (1.0, 1.0, 0.6), (0.0, 0.0, 0.0), M["gate_metal"], root, bevel=0.08)
box("gate_bar_stripe", (1.02, 0.22, 0.62), (0.0, 0.0, 0.0), M["hazard"], root)

# --- Reactor ---
root = new_root("kit_reactor")
cyl("reactor_base", 1.9, 0.35, (0.0, 0.0, 0.17), M["reactor_base"], root, segments=22)
cyl("reactor_base_top", 1.5, 0.22, (0.0, 0.0, 0.45), M["reactor_ring"], root, segments=22)
cyl("reactor_core", 1.3, 3.2, (0.0, 0.0, 1.9), M["reactor_core"], root, segments=20, radius_top=1.15)
sphere("reactor_cap", 1.15, (0.0, 0.0, 3.5), M["reactor_core"], root, segments=20)
torus("reactor_ring_a", 1.45, 0.11, (0.0, 0.0, 1.05), M["reactor_ring"], root)
torus("reactor_ring_b", 1.38, 0.11, (0.0, 0.0, 2.85), M["reactor_ring"], root)
for i in range(4):
    a = i * math.pi / 2 + math.pi / 4
    x = math.cos(a) * 1.75
    y = math.sin(a) * 1.75
    box(f"reactor_fin_{i}", (0.34, 0.5, 3.0), (x, y, 1.7), M["reactor_base"], root, rot=(0.0, 0.0, a), bevel=0.04)

# --- Small exit ---
root = new_root("kit_exit_small")
box("exit_small_pad", (3.4, 3.4, 0.25), (0.0, 0.0, 0.12), M["road"], root, bevel=0.04)
for sx in (-1.3, 1.3):
    box(f"exit_small_post_{sx}", (0.35, 0.35, 3.2), (sx, 0.0, 1.6), M["exit_frame"], root, bevel=0.05)
    box(f"exit_small_foot_{sx}", (0.6, 0.6, 0.3), (sx, 0.0, 0.28), M["exit_dark"], root)
box("exit_small_top", (3.0, 0.35, 0.35), (0.0, 0.0, 3.3), M["exit_frame"], root, bevel=0.05)
box("exit_small_beacon", (0.5, 0.5, 0.3), (0.0, 0.0, 3.62), M["exit_frame"], root)

# --- Heavy exit (crane) ---
root = new_root("kit_exit_heavy")
box("exit_heavy_pad", (9.0, 6.0, 0.3), (0.0, 0.0, 0.15), M["road"], root, bevel=0.04)
for sx in (-3.6, 3.6):
    box(f"exit_heavy_mast_{sx}", (0.7, 0.7, 8.0), (sx, 0.0, 4.0), M["gate_metal"], root, bevel=0.07)
    box(f"exit_heavy_mast_base_{sx}", (1.3, 1.3, 0.6), (sx, 0.0, 0.6), M["exit_dark"], root, bevel=0.05)
    box(f"exit_heavy_mast_band_{sx}", (0.78, 0.78, 0.4), (sx, 0.0, 2.0), M["hazard"], root)
box("exit_heavy_beam", (8.2, 0.7, 0.7), (0.0, 0.0, 8.2), M["exit_frame"], root, bevel=0.06)
box("exit_heavy_trolley", (1.5, 1.3, 0.9), (0.0, 0.0, 7.5), M["gate_dark"], root, bevel=0.05)
cyl("exit_heavy_cable", 0.06, 2.4, (0.0, 0.0, 6.2), M["gate_dark"], root, segments=8)
box("exit_heavy_hook", (0.55, 0.55, 0.6), (0.0, 0.0, 4.85), M["exit_frame"], root, bevel=0.06)

# --- Loot ---
root = new_root("kit_loot_common")
box("loot_common_box", (0.55, 0.55, 0.55), (0.0, 0.0, 0.0), M["loot_common"], root, bevel=0.06)
box("loot_common_band", (0.58, 0.58, 0.13), (0.0, 0.0, 0.0), M["loot_dark"], root)

root = new_root("kit_loot_rare")
box("loot_rare_box", (0.62, 0.62, 0.62), (0.0, 0.0, 0.0), M["loot_rare"], root, bevel=0.07)
for sx in (-0.29, 0.29):
    for sy in (-0.29, 0.29):
        box(f"loot_rare_corner_{sx}_{sy}", (0.1, 0.1, 0.66), (sx, sy, 0.0), M["loot_dark"], root)

root = new_root("kit_loot_heavy")
box("loot_heavy_box", (0.95, 0.95, 0.95), (0.0, 0.0, 0.0), M["loot_heavy"], root, bevel=0.09)
box("loot_heavy_strap_a", (0.99, 0.17, 0.98), (0.0, 0.0, 0.0), M["loot_dark"], root)
box("loot_heavy_strap_b", (0.17, 0.99, 0.98), (0.0, 0.0, 0.0), M["loot_dark"], root)
box("loot_heavy_cap", (0.8, 0.8, 0.1), (0.0, 0.0, 0.51), M["loot_heavy"], root, bevel=0.03)

root = new_root("kit_loot_fuel")
cyl("loot_fuel_body", 0.34, 0.9, (0.0, 0.0, 0.0), M["loot_fuel"], root, segments=16)
for cz in (-0.37, 0.37):
    cyl(f"loot_fuel_cap_{cz}", 0.38, 0.14, (0.0, 0.0, cz), M["loot_dark"], root, segments=16)
cyl("loot_fuel_neck", 0.12, 0.18, (0.0, 0.0, 0.53), M["loot_dark"], root, segments=10)
torus("loot_fuel_ring", 0.36, 0.045, (0.0, 0.0, 0.0), M["exit_frame"], root)

# --- Foot avatar ---
root = new_root("kit_foot")
cyl("foot_legs_hub", 0.28, 0.2, (0.0, 0.0, 0.55), M["foot_dark"], root, segments=12)
for sx in (-0.16, 0.16):
    box(f"foot_leg_{sx}", (0.2, 0.24, 0.56), (sx, 0.0, 0.28), M["foot_dark"], root, bevel=0.03)
    box(f"foot_boot_{sx}", (0.24, 0.36, 0.16), (sx, -0.06, 0.08), M["foot_dark"], root, bevel=0.03)
cyl("foot_torso", 0.3, 0.82, (0.0, 0.0, 1.0), M["foot_body"], root, segments=12)
box("foot_chest", (0.52, 0.2, 0.42), (0.0, -0.26, 1.1), M["foot_dark"], root, bevel=0.04)
box("foot_chest_light", (0.26, 0.06, 0.1), (0.0, -0.37, 1.16), M["mecha_light"], root)
box("foot_shoulders", (0.74, 0.3, 0.2), (0.0, 0.0, 1.32), M["foot_dark"], root, bevel=0.04)
for sx in (-0.43, 0.43):
    box(f"foot_arm_{sx}", (0.16, 0.18, 0.56), (sx, 0.0, 1.03), M["foot_body"], root, bevel=0.03)
sphere("foot_head", 0.23, (0.0, 0.0, 1.62), M["foot_dark"], root, segments=14)
box("foot_visor", (0.34, 0.1, 0.12), (0.0, -0.2, 1.65), M["mecha_light"], root, bevel=0.02)
box("foot_pack", (0.4, 0.2, 0.5), (0.0, 0.32, 1.05), M["foot_dark"], root, bevel=0.03)

# --- Mecha rig (same proportions as the greybox; pivots legL, legR, armL, armR) ---
root = new_root("mecha")
box("torso", (2.1, 1.45, 1.7), (0.0, 0.0, 2.15), M["mecha_body"], root, bevel=0.14)
box("chest_plate", (1.5, 0.26, 0.95), (0.0, -0.74, 2.22), M["mecha_trim"], root, bevel=0.06)
box("chest_light", (0.5, 0.14, 0.3), (0.0, -0.87, 2.36), M["mecha_light"], root)
box("waist", (1.5, 1.6, 0.38), (0.0, 0.0, 1.32), M["mecha_trim"], root, bevel=0.07)
box("hip", (1.9, 1.0, 0.36), (0.0, 0.0, 1.72), M["mecha_dark"], root, bevel=0.06)
box("backpack", (1.42, 0.52, 1.12), (0.0, 0.92, 2.32), M["mecha_dark"], root, bevel=0.09)
for bx in (-0.42, 0.42):
    cyl(f"backpack_stack_{bx}", 0.16, 0.5, (bx, 0.92, 3.05), M["mecha_trim"], root, segments=10)
for sx in (-1.14, 1.14):
    box(f"shoulder_{sx}", (0.72, 0.94, 0.56), (sx, 0.0, 2.86), M["mecha_trim"], root, bevel=0.08)
box("neck", (0.56, 0.56, 0.26), (0.0, -0.02, 3.03), M["mecha_dark"], root, bevel=0.04)
box("head", (0.82, 0.78, 0.56), (0.0, -0.05, 3.29), M["mecha_body"], root, bevel=0.09)
box("visor", (0.64, 0.12, 0.16), (0.0, -0.46, 3.31), M["mecha_light"], root)
box("head_crest", (0.16, 0.6, 0.1), (0.0, -0.02, 3.6), M["mecha_trim"], root)
cyl("antenna", 0.03, 0.6, (0.34, 0.1, 3.72), M["mecha_trim"], root, segments=6)

for side, sx in (("L", -0.62), ("R", 0.62)):
    leg = empty(f"leg{side}", root, (sx, 0.0, 1.3))
    box(f"thigh_{side}", (0.62, 0.75, 1.25), (0.0, 0.0, -0.62), M["mecha_trim"], leg, bevel=0.08)
    box(f"knee_{side}", (0.7, 0.86, 0.24), (0.0, -0.03, -0.18), M["mecha_dark"], leg, bevel=0.05)
    box(f"shin_plate_{side}", (0.52, 0.22, 0.72), (0.0, -0.42, -0.72), M["mecha_body"], leg, bevel=0.06)
    box(f"foot_{side}", (0.8, 1.0, 0.25), (0.0, -0.14, -1.17), M["mecha_dark"], leg, bevel=0.05)
    box(f"toe_{side}", (0.8, 0.36, 0.18), (0.0, -0.7, -1.21), M["mecha_trim"], leg, bevel=0.04)

for side, sx in (("L", -1.35), ("R", 1.35)):
    arm = empty(f"arm{side}", root, (sx, 0.0, 2.65))
    box(f"upper_arm_{side}", (0.5, 0.6, 1.45), (0.0, 0.0, -0.72), M["mecha_trim"], arm, bevel=0.07)
    box(f"forearm_{side}", (0.58, 0.68, 0.52), (0.0, -0.02, -1.28), M["mecha_body"], arm, bevel=0.07)
    box(f"hand_{side}", (0.42, 0.46, 0.32), (0.0, -0.04, -1.62), M["mecha_dark"], arm, bevel=0.05)
    box(f"arm_band_{side}", (0.54, 0.64, 0.16), (0.0, 0.0, -1.0), M["mecha_dark"], arm)

# ----- Save -----

os.makedirs(os.path.dirname(out_blend), exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=out_blend)
count = len([o for o in bpy.data.objects if o.type == "MESH"])
tris = sum(len(o.data.polygons) for o in bpy.data.objects if o.type == "MESH")
print(f"RAID_KIT_OK saved {out_blend} objects={count} faces={tris}")
