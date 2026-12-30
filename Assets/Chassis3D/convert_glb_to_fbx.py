import bpy, os, glob

base = os.path.dirname(os.path.abspath(__file__))
src = os.path.join(base, 'Models')
dst = os.path.join(base, 'FBX')
os.makedirs(dst, exist_ok=True)
files = sorted(glob.glob(os.path.join(src, '*.glb')))
ok = 0
bad = []
for f in files:
    name = os.path.splitext(os.path.basename(f))[0]
    out = os.path.join(dst, name + '.fbx')
    try:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.gltf(filepath=f)
        bpy.ops.export_scene.fbx(filepath=out, use_selection=False, object_types={'MESH', 'EMPTY'}, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', mesh_smooth_type='FACE', path_mode='AUTO', embed_textures=False, add_leaf_bones=False, bake_anim=False)
        ok += 1
    except Exception as e:
        bad.append(name + ': ' + str(e))
print('DONE ok=%d bad=%d files=%d' % (ok, len(bad), len(files)))
for b in bad:
    print('BAD', b)
