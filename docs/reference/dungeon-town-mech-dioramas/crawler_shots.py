"""Render the crawler diorama.
    blender -b files/crawler-diorama.blend -P crawler_shots.py
"""
import bpy, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "files")
scene = bpy.context.scene
shots = [("cam_hero","crawler-hero.png"),("cam_side","crawler-side.png"),
         ("cam_front","crawler-front.png"),("cam_plan","crawler-plan.png"),
         ("cam_vtt","crawler-vtt.png")]
for camname, fname in shots:
    scene.camera = bpy.data.objects[camname]
    scene.render.filepath = os.path.join(OUT, fname)
    bpy.ops.render.render(write_still=True)
    print("RENDERED", fname)
print("ALL_DONE")
