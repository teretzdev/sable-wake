"""Make chat-sized JPEG copies of rendered stills (Blender is the only image tool here).

    blender -b -P arena_jpeg.py -- files/arena-hero-2k.png [more.png ...]

arena-<name>.png writes shot-<name>.jpg and quarry-<name>.png writes shot-quarry-<name>.jpg
next to it, long edge at most 1400 px.
"""
import bpy
import os
import sys

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
if not argv:
    raise SystemExit("usage: blender -b -P arena_jpeg.py -- <image.png> [...]")

LONG_EDGE = 1400

scene = bpy.context.scene
settings = scene.render.image_settings
settings.file_format = 'JPEG'
settings.color_mode = 'RGB'
settings.quality = 90


def jpeg_name(path):
    stem = os.path.splitext(os.path.basename(path))[0]
    if stem.startswith("arena-"):
        stem = "shot-" + stem[len("arena-"):]
    elif stem.startswith("quarry-"):
        stem = "shot-quarry-" + stem[len("quarry-"):]
    return os.path.join(os.path.dirname(path), stem + ".jpg")


for path in argv:
    path = os.path.abspath(path)
    image = bpy.data.images.load(path)
    width, height = image.size
    if max(width, height) > LONG_EDGE:
        scale = LONG_EDGE / float(max(width, height))
        image.scale(round(width * scale), round(height * scale))
    out = jpeg_name(path)
    image.save_render(out, scene=scene)
    print("JPEG", out, "%dx%d" % tuple(image.size))
    bpy.data.images.remove(image)

print("JPEG_DONE")
