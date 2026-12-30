import bpy,os,sys,math
from mathutils import Vector as V
from pathlib import Path
from math import *
root=Path(__file__).resolve().parent;os.chdir(root)
bpy.ops.wm.open_mainfile(filepath=str(root/'Geometry.blend'))
scene=bpy.context.scene
def rgb(h):
    c=[int(h[i:i+2],16)/255 for i in (0,2,4)]
    return tuple((x/12.92 if x<.04045 else ((x+.055)/1.055)**2.4) for x in c)+(1,)
def mm(name,h,m,r):
    mat=bpy.data.materials.new(name);mat.use_nodes=True
    sh=mat.node_tree.nodes.get('Principled BSDF')
    sh.inputs['Base Color'].default_value=rgb(h);sh.inputs['Metallic'].default_value=m;sh.inputs['Roughness'].default_value=r
    return mat
def look(o,p):o.rotation_euler=(V(p)-o.location).to_track_quat('-Z','Y').to_euler()
def softbox(name,pos,target,w,h,power,c):
    a=bpy.data.lights.new(name,'AREA');a.energy=power;a.shape='RECTANGLE';a.size=w;a.size_y=h;a.color=c
    ob=bpy.data.objects.new(name,a);scene.collection.objects.link(ob);ob.location=pos;look(ob,target);return ob
def point(pos,target,angle,energy,c):
    a=bpy.data.lights.new('Pool','SPOT');a.energy=energy;a.spot_size=angle;a.spot_blend=1;a.shadow_soft_size=.52;a.color=c
    ob=bpy.data.objects.new('Pool',a);scene.collection.objects.link(ob);ob.location=pos;look(ob,target)
scene.world=bpy.data.worlds.new('Night')
scene.world.use_nodes=True
bg=scene.world.node_tree.nodes.get('Background')
bg.inputs[0].default_value=(.37,.47,.63,1);bg.inputs[1].default_value=.21
# continuous charcoal museum backdrop
prof=[(-35,-.006),(3,-.006)]+[(3+3*sin(i*pi/40),3-3*cos(i*pi/40)-.006) for i in range(1,21)]+[(6,26)]
bpy.ops.mesh.primitive_plane_add()
floor=bpy.context.object
me=bpy.data.meshes.new('InfinityWall')
me.from_pydata([(u,y,z) for y,z in prof for u in (-40,40)],[],[(i*2,i*2+1,i*2+3,i*2+2) for i in range(len(prof)-1)])
for poly in me.polygons:poly.use_smooth=True
floor.data=me;floor.name='Studio cyclorama';me.materials.append(mm('Basalt','172736',.12,.56))
softbox('Key',(-4,-4,7),(0,0,2),3.8,4.8,670,(1,.886,.737))
softbox('Warm strip',(4,-3.5,3.6),(0,0,2.4),.86,4.8,355,(1,.83,.61))
softbox('Rim',(2.5,2.4,6),(0,0,2.9),2.5,2.9,880,(.58,.82,1))
softbox('Soft left',(-4,1,3.5),(0,0,2.5),.7,4,278,(.53,.79,1))
softbox('Top rim',(-.15,.7,8.3),(0,0,2.2),3.6,1.5,385,(1,.89,.74))
softbox('Fill',(-.2,-5,.7),(0,0,1.6),4,1.6,104,(.69,.9,1))
point((-.22,1.2,5.2),(1.6,5.3,1.6),1.58,1550,(.24,.88,.9))
bpy.ops.object.camera_add()
cam=bpy.context.object
cam.name='Portrait';cam.data.lens=72;cam.data.clip_start=.03
cam.location=(-2.04,-11.76,4.45);look(cam,(0,0,2.37));scene.camera=cam
scene.render.engine='CYCLES'
scene.cycles.samples=18;scene.cycles.max_bounces=5;scene.cycles.use_adaptive_sampling=True;scene.cycles.adaptive_threshold=.038
scene.cycles.use_denoising=True
scene.render.resolution_x=1280;scene.render.resolution_y=1376;scene.render.resolution_percentage=100
scene.view_settings.view_transform='AgX'
scene.view_settings.look='AgX - Medium High Contrast'
scene.render.image_settings.file_format='PNG'
scene.render.filepath=str(root/'Starfall.png')
scene.render.image_settings.color_mode='RGB'
scene.render.image_settings.color_depth='8'
scene.render.use_file_extension=True
scene.render.film_transparent=False

def tint(name,stops,spread,detail,rough0,rough1,grain,distance,mineral=False):
    m=bpy.data.materials.get(name)
    if not m:return
    nodes=m.node_tree.nodes
    wire=m.node_tree.links.new
    sh=nodes.get('Principled BSDF')
    def node(ty,x,y):
        a=nodes.new(ty);a.location=x,y
        return a
    tex=node('ShaderNodeTexCoord',-1510,940)
    def noise(scale,det,x,y):
        a=node('ShaderNodeTexNoise',x,y)
        a.inputs['Scale'].default_value=scale;a.inputs['Detail'].default_value=det
        a.inputs['Roughness'].default_value=.63
        wire(tex.outputs['Object'],a.inputs['Vector']);return a
    cloud=noise(spread,detail,-1240,1150)
    micro=noise(grain,3.3,-1240,460)
    medium=noise(spread*5.74,3.7,-1240,790)
    combined=node('ShaderNodeMixRGB',-970,930)
    combined.blend_type='MIX';combined.inputs[0].default_value=.324
    wire(cloud.outputs[0],combined.inputs[1]);wire(medium.outputs[0],combined.inputs[2])
    if stops:
        ramp=node('ShaderNodeValToRGB',-460,798)
        cr=ramp.color_ramp
        cr.interpolation='EASE'
        cr.elements.remove(cr.elements[1])
        for j,(t,c) in enumerate(stops):
            e=cr.elements[0] if j==0 else cr.elements.new(t)
            e.position=t;e.color=rgb(c)
        wire(combined.outputs[0],ramp.inputs[0]);wire(ramp.outputs[0],sh.inputs['Base Color'])
    rough=node('ShaderNodeMapRange',-710,540)
    rough.inputs['From Min'].default_value=.29;rough.inputs['From Max'].default_value=.70
    rough.inputs['To Min'].default_value=rough0;rough.inputs['To Max'].default_value=rough1
    wire(medium.outputs[0],rough.inputs[0]);wire(rough.outputs[0],sh.inputs['Roughness'])
    if mineral:
        mask=node('ShaderNodeMapRange',-200,1100)
        for i,v in enumerate((.41,.493,.30,.89)):mask.inputs[i+1].default_value=v
        wire(combined.outputs[0],mask.inputs[0]);wire(mask.outputs[0],sh.inputs['Metallic'])
    if distance:
        bump=node('ShaderNodeBump',-208,-288)
        bump.inputs['Strength'].default_value=.255
        bump.inputs['Distance'].default_value=distance
        if sh.inputs['Normal'].is_linked:wire(sh.inputs['Normal'].links[0].from_socket,bump.inputs['Normal'])
        wire(micro.outputs[0],bump.inputs['Height'])
        wire(bump.outputs[0],sh.inputs['Normal'])

tint('Bronze',[(.22,'28180f'),(.415,'785131'),(.548,'ad7240'),(.69,'cdac6e')],6,4,.48,.255,212,.003)
tint('Antique',[(.24,'70441b'),(.36,'ab6622'),(.448,'c58b37'),(.556,'f2b959'),(.68,'ffdb85')],5.1,4.8,.41,.21,214,.0025)
tint('Gold',[(.16,'af7326'),(.41,'e4a640'),(.58,'ffc768'),(.81,'ffdfa7')],13,4,.36,.14,260,.00096)
tint('Brass',[(.16,'5e3413'),(.41,'a46627'),(.55,'c8792b'),(.85,'efa14e')],10,4,.435,.184,222,.0015)
tint('Jade',[(.155,'123830'),(.375,'25775c'),(.47,'319c77'),(.558,'6ace99'),(.684,'c5efd1')],8.1,5,.31,.15,133,.0007)
tint('Basalt',[(.25,'08181f'),(.5,'0f272d'),(.735,'1a3338')],4,4,.64,.52,157,.0021)
tint('Velvet',[(.28,'08191d'),(.72,'183639')],8,4,.8,.69,209,.0054)
j=bpy.data.materials['Jade'].node_tree.nodes.get('Principled BSDF')
j.inputs['Subsurface Weight'].default_value=.143
j.inputs['Subsurface Scale'].default_value=.065
j.inputs['Transmission Weight'].default_value=.112
v=bpy.data.materials['Velvet'].node_tree.nodes.get('Principled BSDF')
v.inputs['Sheen Weight'].default_value=.13
v.inputs['Sheen Tint'].default_value=rgb('448284')
softbox('Silk',(-1.82,-6,3.96),(0,0,2.65),1.76,5.4,142,(1,.92,.77))
scene.cycles.max_bounces=4
bpy.context.preferences.filepaths.save_version=0
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        area.spaces.active.region_3d.view_perspective='CAMERA'
        area.spaces.active.overlay.show_overlays=False
        area.spaces.active.shading.color_type='MATERIAL'
bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Starfall.blend'),compress=True)
bpy.ops.render.render(write_still=True)
