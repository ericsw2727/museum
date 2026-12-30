# Regroups the finished studio models into the pieces used by the assembly game.
# blender -b --factory-startup --python-exit-code 1 -P GamePieces.py -- <Crown.fbx> <Whale.fbx> <output folder>
import bpy, sys
from mathutils import Matrix, Vector

crown, whale, output = sys.argv[sys.argv.index('--') + 1:]
MODELS = {
    # Scale, recentre each piece on its bounds, [(piece, source prefixes)]. The stand is not a puzzle piece.
    'Starfall': (crown, .287, True, [('0_LeftBand', ('01',)), ('1_RightBand', ('02',)), ('2_West', ('03',)),
                                     ('3_Moon', ('04',)), ('4_East', ('05',)), ('5_Stand', ('00',))]),
    'MoonTide': (whale, .265, False, [('0_Body', ('01', '02', '03', '04', '05', '06')),
                                      ('1_Lid', ('07',)), ('2_Whale', ('08',))]),
}
for name, (path, scale, centred, pieces) in MODELS.items():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=path)
    source = [o for o in bpy.data.objects if o.type == 'MESH']
    resize = Matrix.Scale(scale, 4)
    for o in source:
        world = o.matrix_world.copy()
        o.parent = None
        o.data.transform(resize @ world)
        o.matrix_world = Matrix.Identity(4)
    for empty in [o for o in bpy.data.objects if o.type != 'MESH']:
        bpy.data.objects.remove(empty)
    # Joining deletes objects, so look every group up before the first join.
    groups = [(piece, prefixes, [o for o in source if o.name.startswith(prefixes)]) for piece, prefixes in pieces]
    total = 0
    for piece, prefixes, group in groups:
        assert len(group) == len(prefixes), (piece, [o.name for o in group])
        bpy.ops.object.select_all(action='DESELECT')
        for o in group:
            o.select_set(True)
        bpy.context.view_layer.objects.active = group[0]
        if len(group) > 1:
            bpy.ops.object.join()
        o = group[0]
        o.name = o.data.name = piece
        if centred:
            points = [v.co for v in o.data.vertices]
            middle = Vector([(min(p[i] for p in points) + max(p[i] for p in points)) / 2 for i in range(3)])
            o.data.transform(Matrix.Translation(-middle))
            o.location = middle
        o.data.calc_loop_triangles()
        total += len(o.data.loop_triangles)
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.export_scene.fbx(filepath=f'{output}/{name}.fbx', use_selection=True, object_types={'MESH'},
                             apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=True, bake_anim=False, path_mode='STRIP')
    print('GAME_PIECES', name, len(pieces), total)
