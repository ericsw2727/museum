import bpy, os, math
import numpy as np
from math import pi
from pathlib import Path
root=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.render.engine='CYCLES'
sc.cycles.samples=1
sc.cycles.use_denoising=False
sc.render.bake.use_selected_to_active=True
sc.render.bake.use_clear=True
sc.render.bake.cage_extrusion=.15
sc.render.bake.max_ray_distance=.32
sc.render.bake.margin=0
sc.render.bake.normal_space='TANGENT'
sc.render.bake.normal_g='POS_Y'
bpy.ops.mesh.primitive_plane_add(size=1)
low=bpy.context.object
low.name='Target_UV'
mat=bpy.data.materials.new('Bake_Target')
mat.use_nodes=True
low.data.materials.append(mat)
node=mat.node_tree.nodes.new('ShaderNodeTexImage')
mat.node_tree.nodes.active=node
def relief(x,y):
    # Four overlapping rows of shell fans, modeled as concentric relief ridges.
    x=x*4; y=y*12
    total=np.zeros_like(x)
    for i in range(12,-3,-1):
        dx=(x-.5*(i%2)+.5)%1-.5
        dy=(y-i)/3
        r=np.sqrt(dx*dx+dy*dy)
        z=np.zeros_like(x)
        for j in range(4):
            ring=.128+j*.106
            z+=.0041*np.exp(-((r-ring)/.022)**2)
        z+=.0063*np.exp(-(r/.072)**2)
        z+=.002*(.5-r)
        fade=np.clip((.50-r)*22,0,1)*np.clip(dy*20,0,1)
        total=total*(1-fade)+z*fade
    return total
def hammer(x,y):
    rng=np.random.default_rng(44)
    height=np.full_like(x,999.)
    cells=29
    xx=x*cells; yy=y*cells
    A=rng.uniform(.05,.95,(cells,cells))
    B=rng.uniform(.05,.95,(cells,cells))
    for i in [-1,0,1]:
        for j in [-1,0,1]:
            ix=np.floor(xx).astype('i')+i; iy=np.floor(yy).astype('i')+j
            a=ix+A[ix%cells,iy%cells]-xx
            b=iy+B[ix%cells,iy%cells]-yy
            height=np.minimum(a*a+b*b,height)
    height=height.reshape((round(math.sqrt(height.size)),-1))
    for _ in range(7):
        height=(height*2+sum(np.roll(height,k,axis=ax) for ax in [0,1] for k in [-1,1]))/6
    return height.ravel()*.0046+.000033*np.sin(2*pi*(x*63+y*35))*np.sin(2*pi*(y*51-x*93))
def bake(label,func,n,size):
    print('Sculpting',label,flush=True)
    bpy.ops.mesh.primitive_grid_add(x_subdivisions=n,y_subdivisions=n,size=1.01)
    high=bpy.context.object
    high.name=label+' high poly relief'
    mesh=high.data
    v=np.empty(len(mesh.vertices)*3,dtype='f')
    mesh.vertices.foreach_get('co',v)
    v=v.reshape(-1,3)
    v[:,2]=func(v[:,0]+.5,v[:,1]+.5)+.008
    mesh.vertices.foreach_set('co',v.ravel())
    mesh.polygons.foreach_set('use_smooth',np.ones(len(mesh.polygons),dtype=bool))
    mesh.update()
    print('Relief faces',len(mesh.polygons),flush=True)
    im=bpy.data.images.new(label,size,size,alpha=False,float_buffer=False)
    im.colorspace_settings.name='Non-Color'
    node.image=im
    im.file_format='PNG'
    im.filepath_raw=str(root/(label+'.png'))
    high.select_set(True); low.select_set(True)
    bpy.context.view_layer.objects.active=low
    bpy.ops.object.bake(type='NORMAL')
    im.save()
    print('BAKED',im.filepath_raw,flush=True)
    bpy.data.objects.remove(high,do_unlink=True)
    bpy.data.meshes.remove(mesh)
bake('WaveNormal',relief,920,2048)
bake('BronzeNormal',hammer,550,1024)
