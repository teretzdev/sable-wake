"""Render the ring-court shots from the saved blend.

    blender -b files/arena-diorama.blend -P arena_shots.py -- [quick|full|hero2k|vtt] [shot...]

quick   560 px previews to preview-<name>.png, 14 samples
full    final stills to arena-<name>.png at the sizes below
hero2k  one 2048 px hero to arena-hero-2k.png, 112 samples
vtt     one 4096 px tabletop map to arena-vtt.png, 48 samples, denoised, with
        no grid. It renders as four saved full-frame tiles and joins them, so a
        stopped run resumes.
        (ARENA_RES / ARENA_SAMPLES override size and samples, for smoke tests)

Draw the tabletop grid over arena-vtt.png with arena_grid.py.

Shot names: hero bowl gate west plan.
"""
import bpy
import os
import sys

import numpy as np

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
mode = argv[0] if argv else "quick"
wanted = set(argv[1:])
out = bpy.path.abspath("//")
scene = bpy.context.scene

# name -> camera, width, height, samples at full quality
SHOTS = {
    "hero": ("cam_hero", 1200, 1200, 44),
    "bowl": ("cam_bowl", 1100, 785, 38),
    "gate": ("cam_gate", 1100, 785, 38),
    "west": ("cam_west", 1400, 1000, 110),
    "plan": ("cam_plan", 1100, 1100, 34),
}

scene.cycles.device = 'CPU'
scene.cycles.use_adaptive_sampling = True
scene.cycles.use_denoising = True
scene.cycles.denoiser = 'OPENIMAGEDENOISE'


def render(name, cam, width, height, samples, filename, threshold=None):
    scene.camera = bpy.data.objects[cam]
    scene.render.resolution_x = width
    scene.render.resolution_y = height
    scene.render.resolution_percentage = 100
    scene.cycles.samples = samples
    if threshold is not None:
        scene.cycles.adaptive_threshold = threshold
    if name in ("plan", "vtt"):
        scene.view_settings.view_transform = 'Standard'
        scene.view_settings.look = 'None'
        scene.view_settings.exposure = 0.0
    else:
        scene.view_settings.view_transform = 'AgX'
        scene.view_settings.look = 'AgX - Medium High Contrast'
        scene.view_settings.exposure = 0.55
    scene.render.filepath = os.path.join(out, filename)
    bpy.ops.render.render(write_still=True)
    print("SHOT", name, filename)


def vtt_tiles(size, samples):
    """Render the tabletop map as four saved tiles, then join them.

    Cycles skips the denoiser on border crops, and OpenImageDenoise runs out of
    room on a full 4096 px frame here. So each quarter is a whole frame of its
    own: the straight-down orthographic camera covers half the width and half
    the height, and moves to the quarter. Every tile is denoised as it renders.
    Each tile is kept on disk, so a stopped run starts at the tile it reached
    instead of at the first sample. The four files are removed after the join.
    """
    half = size // 2
    cam = bpy.data.objects["cam_vtt"]
    full_scale = cam.data.ortho_scale
    home = cam.location.copy()
    wpp = full_scale / size             # metres per pixel in the full frame
    cam.data.ortho_scale = full_scale / 2.0
    tiles = []
    for row in (0, 1):
        for col in (0, 1):
            name = "vtt-tile-%d%d.png" % (row, col)
            path = os.path.join(out, name)
            if os.path.exists(path) and os.path.getsize(path) > 100000:
                print("VTT tile kept", name)
            else:
                cam.location = (home.x + (col - 0.5) * half * wpp,
                                home.y + (row - 0.5) * half * wpp,
                                home.z)
                render("vtt", "cam_vtt", half, half, samples, name, 0.02)
            tiles.append((row, col, path))
    cam.location = home
    cam.data.ortho_scale = full_scale

    canvas = np.zeros((size, size, 4), dtype=np.float32)
    for row, col, path in tiles:
        tile = bpy.data.images.load(path)
        buf = np.empty(half * half * 4, dtype=np.float32)
        tile.pixels.foreach_get(buf)
        canvas[row * half:(row + 1) * half, col * half:(col + 1) * half] = buf.reshape(half, half, 4)
        bpy.data.images.remove(tile)

    joined = bpy.data.images.new("arena-vtt", size, size, alpha=True)
    joined.pixels.foreach_set(canvas.ravel())
    joined.filepath_raw = os.path.join(out, "arena-vtt.png")
    joined.file_format = 'PNG'
    joined.save()
    print("VTT_JOINED", joined.size[0], "x", joined.size[1])
    for _, _, path in tiles:
        os.remove(path)


if mode == "vtt":
    size = int(os.environ.get("ARENA_RES", "4096"))
    samples = int(os.environ.get("ARENA_SAMPLES", "48"))
    scene.cycles.use_denoising = True
    scene.render.image_settings.color_depth = '8'
    vtt_tiles(size, samples)
elif mode == "hero2k":
    size = int(os.environ.get("ARENA_RES", "2048"))
    samples = int(os.environ.get("ARENA_SAMPLES", "112"))
    render("hero", "cam_hero", size, size, samples, "arena-hero-2k.png", 0.02)
else:
    quick = mode == "quick"
    for name, (cam, width, height, samples) in SHOTS.items():
        if wanted and name not in wanted:
            continue
        if quick:
            preview_width = 560
            render(name, cam, preview_width, round(preview_width * height / width), 14,
                   "preview-%s.png" % name, 0.07)
        else:
            render(name, cam, width, height, samples, "arena-%s.png" % name)

print("SHOTS_DONE")
