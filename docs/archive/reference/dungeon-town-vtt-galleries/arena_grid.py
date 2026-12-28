"""Draw a tabletop grid over a flat top-down render.

    blender -b -P arena_grid.py -- files/arena-vtt.png [cell px]

Writes <name>-grid.png next to the input: uniform squares, 2 px lines in a mid
grey that shows on pale stone and in deep shadow alike. The default 100 px cell
is 5 ft at the camera used for arena-vtt.png.
"""
import bpy
import os
import sys

import numpy as np

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
if not argv:
    raise SystemExit("usage: blender -b -P arena_grid.py -- <top-down.png> [cell px]")

path = os.path.abspath(argv[0])
CELL = int(argv[1]) if len(argv) > 1 else 100
LINE = 2
STRENGTH = 0.45       # how far a line pixel moves towards the line colour
INK = 0.32            # darker than stone, lighter than shadow: shows on both

image = bpy.data.images.load(path)
width, height = image.size
pixels = np.empty(width * height * 4, dtype=np.float32)
image.pixels.foreach_get(pixels)
rgba = pixels.reshape(height, width, 4)


def starts(total):
    """Line positions: whole squares, centred, so both margins are equal."""
    count = total // CELL
    first = (total - count * CELL) // 2
    return [first + i * CELL for i in range(count + 1)]


for x in starts(width):
    rgba[:, x:x + LINE, :3] = rgba[:, x:x + LINE, :3] * (1.0 - STRENGTH) + INK * STRENGTH
for y in starts(height):
    rgba[y:y + LINE, :, :3] = rgba[y:y + LINE, :, :3] * (1.0 - STRENGTH) + INK * STRENGTH

image.pixels.foreach_set(pixels)
out = os.path.splitext(path)[0] + "-grid.png"
image.filepath_raw = out
image.file_format = 'PNG'
image.save()
print("GRID", out, "%dx%d" % (width, height), CELL, "px squares")
print("GRID_DONE")
