import bpy, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "files")
scene = bpy.context.scene
shots = [("cam_hero","walker-hero.png"),("cam_side","walker-side.png"),
         ("cam_front","walker-front.png"),("cam_plan","walker-plan.png"),
         ("cam_vtt","walker-vtt.png")]
for camname, fname in shots:
    scene.camera = bpy.data.objects[camname]
    scene.render.filepath = os.path.join(OUT, fname)
    bpy.ops.render.render(write_still=True)
    print("RENDERED", fname)
print("ALL_DONE")