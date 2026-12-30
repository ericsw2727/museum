import bpy,bmesh,os,sys,time
from mathutils import Vector,Matrix,Euler
from math import *
from pathlib import Path
root=Path(__file__).resolve().parent
os.chdir(root)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
V=Vector; tw=pi*2
def rgb(h):
    c=[int(h[i:i+2],16)/255 for i in (0,2,4)]
    return tuple((x/12.92 if x<.04045 else ((x+.055)/1.055)**2.4) for x in c)+(1,)
M={}
sets={}
def mat(name,h,metal,rough,coat=0,img='',normal='',strength=1):
    m=bpy.data.materials.new(name)
    M[name]=m
    m.use_nodes=True
    m.diffuse_color=rgb(h); m.metallic=metal; m.roughness=rough
    nodes=m.node_tree.nodes; wire=m.node_tree.links.new
    sh=nodes.get('Principled BSDF')
    def setval(n,x):
        if n in sh.inputs:sh.inputs[n].default_value=x
    setval('Base Color',rgb(h));setval('Metallic',metal);setval('Roughness',rough)
    setval('Coat Weight',coat);setval('Coat Roughness',.17);setval('IOR',1.48)
    if name=='Light':
        setval('Emission Color',rgb(h));setval('Emission Strength',.5)
    if img:
        tex=nodes.new('ShaderNodeTexImage'); tex.location=(-500,410)
        tex.image=bpy.data.images.load(str(root/img),check_existing=True)
        wire(tex.outputs[0],sh.inputs['Base Color'])
    if normal:
        tex=nodes.new('ShaderNodeTexImage');tex.location=(-900,-420)
        tex.image=bpy.data.images.load(str(root/normal),check_existing=True)
        tex.image.colorspace_settings.name='Non-Color'
        nm=nodes.new('ShaderNodeNormalMap');nm.location=(-430,-300)
        nm.inputs[0].default_value=strength
        wire(tex.outputs[0],nm.inputs['Color']);wire(nm.outputs[0],sh.inputs['Normal'])
    sets[name]=(sh,nodes,wire)


mat('Pearl','fff0d6',.025,.24,.37)
mat('Bronze','926442',.85,.35,.04,'','BronzeNormal.png',.64)
mat('Verdigris','386961',.56,.38,.08,'','BronzeNormal.png',.47)
mat('Gold','ffbf62',.92,.245,.12)
mat('Brass','c48341',.91,.28,.11)
mat('Celadon','72bead',.08,.231,.45)
mat('Enamel','122e38',.37,.26,.3)
mat('Lagoon','155967',.35,.21,.3)
mat('Ink','091420',.25,.17,.55)
mat('Light','fff8e6',0,.32)
mat('Aqua','1eb7b0',.18,.16,.48)
mat('Wood','352125',.19,.30,.10)
mat('Jade','4ac09a',.05,.182,.48)
mat('Velvet','112432',.02,.72)
mat('Antique','dfa845',.84,.33,.06,'','BronzeNormal.png',.265)
group='00_Stand'
parts={}
def make(name,verts,faces,mat,uv=None,smooth=True):
    me=bpy.data.meshes.new(name)
    me.from_pydata(verts,[],faces)
    me.materials.append(M[mat]);me.update()
    if uv is not None:
        lay=me.uv_layers.new(name='UVMap')
        for poly,row in zip(me.polygons,uv):
            for ix,q in zip(poly.loop_indices,row):lay.data[ix].uv=q
    else: me.uv_layers.new(name='UVMap')
    if smooth: me.polygons.foreach_set('use_smooth',[True]*len(me.polygons))
    ob=bpy.data.objects.new(name,me);scene.collection.objects.link(ob)
    parts.setdefault(group,[]).append(ob)
    return ob
def sheet(name,grid,material,close=False,cap=False,rep=1,vrep=1,uvf=None,flip=False):
    m=len(grid);n=len(grid[0]); verts=[a for row in grid for a in row]
    faces=[];uv=[]
    for j in range(m-1):
        for i in range(n if close else n-1):
            a=j*n+i; b=j*n+(i+1)%n
            face=(a,b,b+n,a+n)
            idx=[(i,j),(i+1,j),(i+1,j+1),(i,j+1)]
            tt=[uvf(k,h) if uvf else (k*rep/(n if close else n-1),h*vrep/(m-1)) for k,h in idx]
            faces.append(face[::-1] if flip else face);uv.append(tt[::-1] if flip else tt)
    if close and cap:
        for j,rev in [(0,True),(m-1,False)]:
            row=grid[j];ctr=sum((V(x) for x in row),V())/n
            c=len(verts);verts.append(ctr)
            for i in range(n):
                f=[j*n+i,j*n+(i+1)%n,c]
                faces.append(f[::-1] if rev!=flip else f)
                uv.append([(.5,.5)]*3)
    return make(name,verts,faces,material,uv)
def polar(r,a,z):
    return V((r*sin(a),-r*cos(a),z))
def lathe(name,p,ma,n=96,u=None,v=None,cap=True,wobble=0,lobes=20,custom=None):
    g=[[polar(r+(wobble*cos(lobes*tw*i/n) if r>.3 else 0),tw*i/n,z) for i in range(n)] for r,z in p]
    length=[0.]
    for a,b in zip(p,p[1:]):length.append(length[-1]+hypot(a[0]-b[0],a[1]-b[1]))
    if u==None:u=round(tw*max(k[0] for k in p)/1.6) or 1
    if v==None:v=length[-1]/1.6
    def mp(i,j):return (i*u/n+.1,length[j]*v/length[-1])
    return sheet(name,g,ma,True,cap,uvf=custom or mp)
def tor(r,z,t,ma,n=96,k=10):
    p=[(r+t*cos(tw*i/k),z+t*sin(tw*i/k)) for i in range(k+1)]
    return lathe('Fillet',p,ma,n,cap=False)
def orient(a):return V((sin(a),-cos(a),0))
def ell(pos,r,ma,rot=(0,0,0),n=16,k=10,name='Cabochon'):
    A=Euler(rot).to_matrix() if type(rot)==tuple else rot
    def xyz(a,b):return V(pos)+A@V((r[0]*cos(a)*cos(b),r[1]*sin(a)*cos(b),r[2]*sin(b)))
    grid=[[xyz(i*tw/n,pi*(j/k-.5)*.9996) for i in range(n)] for j in range(k+1)]
    return sheet(name,grid,ma,True,True)
def orb(c,r,ma,n=12):return ell(c,(r,r,r),ma,n=n,k=max(6,n//2))
def smooth(pts,seg=4):
    pts=[V(p) for p in pts];result=[]
    for i in range(len(pts)-1):
        a,b,c,d=pts[max(i-1,0)],pts[i],pts[i+1],pts[min(len(pts)-1,i+2)]
        for j in range(seg):
            t=j/seg
            result.append(.5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t*t*t))
    return result+[pts[-1]]
def pipe(pts,r,ma,k=9,name='Filigree'):
    path=[V(x) for x in pts]
    g=[];old=None
    length=[0.]
    for j,p in enumerate(path):
        t=(path[min(j+1,len(path)-1)]-path[max(j-1,0)]).normalized()
        if old==None: old=V((0,1,0)) if abs(t.y)<.97 else V((1,0,0))
        nor=(old-old.dot(t)*t).normalized()
        side=t.cross(nor).normalized()
        old=nor
        w=r(j/(len(path)-1)) if callable(r) else r
        g.append([p+w*(cos(tw*i/k)*nor+sin(tw*i/k)*side) for i in range(k)])
        if j:length.append(length[-1]+(path[j]-path[j-1]).length)
    return sheet(name,g,ma,True,True,uvf=lambda i,j:(i/k*.31,length[j]*.85))
def loop(c,a,b,r,ma,n=48,k=9):
    pipe([V(c)+V(a)*cos(tw*i/n)+V(b)*sin(tw*i/n) for i in range(n+1)],r,ma,k)
def profile(pts,ma,n=96,**kw):
    return lathe('Turned '+ma,smooth(pts,4),ma,n=n,**kw)
def circ(n,off=0):return [tw*(i+off)/n for i in range(n)]
Z=V((0,0,1))

from random import Random
rng=Random(1328)
# A velvet museum support leaves the pendants free in front.
profile([(1.32,0),(1.38,.03),(1.39,.093),(1.35,.143),(1.28,.166),(1.25,.188)],'Wood')
tor(1.373,.049,.015,'Gold'); tor(1.31,.162,.018,'Brass')
profile([(1.25,.154),(1.28,.223),(1.25,.25),(.878,.28),(.756,.34),(.687,.458),(.68,.926),(.803,1.045),(1.323,1.123),(1.382,1.176),(1.375,1.244),(1.343,1.302),(1.32,1.715),(1.307,1.76),(1.22,1.789),(.026,1.796)],'Velvet')
tor(1.266,.24,.012,'Brass');tor(.698,.46,.013,'Gold')
tor(.78,1.016,.021,'Brass');tor(1.356,1.151,.014,'Gold')
def frame(a):
    return V((cos(a),sin(a),0)),orient(a)
def local(a,x,r,z):
    return V((x*cos(a)+r*sin(a),x*sin(a)-r*cos(a),z))
def bead(c,a,r,m='Gold',stretch=1):
    ell(c,(r,.47*r,r*stretch),m,(0,0,a),n=12,k=7)
def circlet(c,a,r,w,m='Gold',ratio=1):
    e,f=frame(a);loop(c,e*r,Z*r*ratio,w,m,18,6)
def plaque(a,r,z,sz,gem):
    e,f=frame(a)
    c=polar(r,a,z)
    for i in range(8):
        t=i*tw/8
        v=e*sin(t)+Z*cos(t)
        A=Matrix.Rotation(a,3,'Z')@Matrix.Rotation(t,3,'Y')
        ell(c+v*sz*.655,(.17*sz,.098*sz,.398*sz),'Gold',A,10,6)
    bead(c+f*.022,a,sz*.58,'Brass')
    circlet(c+f*.052,a,sz*.442,.011)
    bead(c+f*.062,a,sz*.397,gem,1.035)
def toggle(c,a,s,side=1,stone='Jade'):
    # Polished curved comma bead, tapering to a swept point
    e,f=frame(a);e*=side
    loop(c+Z*.043*s,f*.036*s,Z*.072*s,.012*s,'Gold',16,6)
    pts=[(-.027,0),(-.058,-.025),(-.071,-.103),(-.058,-.193),(.009,-.272),(.103,-.278),(.178,-.231)]
    spine=smooth([c+s*(e*x+Z*z) for x,z in pts],4)
    pipe(spine,lambda t:s*(.004+.101*(1-t**1.58)**.96),stone,16,'Gogok')
    orb(c+s*(f*.097-e*.044-Z*.011),.021*s,'Gold',10)
    orb(c+s*(-f*.097-e*.044-Z*.011),.021*s,'Gold',10)
def disk(c,a,r):
    e,f=frame(a)
    angle=a+rng.uniform(-.31,.31)
    loop(c+Z*(r*.92),f*.035,Z*.047,.0085,'Gold',10,5)
    ell(c,(r,.013,r),'Gold',(rng.uniform(-.23,.23),0,angle),14,6)
    bead(c+f*.01,a,r*.32,'Brass')
def ring_section(ma,a0,a1,r,z,s,t):
    # rectangular section with four rolled corners
    p=[]
    for x,y in [(1,-1),(1,1),(-1,1),(-1,-1)]:
        p.extend([(r+x*(s-.009),z+y*t),(r+x*s,z+y*(t-.009))] if x*y<0 else [(r+x*s,z+y*(t-.009)),(r+x*(s-.009),z+y*t)])
    n=68
    g=[[polar(rr,a0+(a1-a0)*i/n,zz) for rr,zz in p] for i in range(n+1)]
    sheet('Band',g,ma,True,True,rep=.32,vrep=2.6,flip=True)
R=1.445
for side in [-1,1]:
    group='01_LeftBand' if side<0 else '02_RightBand'
    a0=0 if side>0 else -pi
    def line(r,z,w,m):
        pipe([polar(r,a0+pi*i/80,z) for i in range(81)],w,m,8)
    for z in [1.268,1.85]:
        ring_section('Antique',a0,a0+pi,R,z,.046,.091)
        line(1.491,z-.079,.016,'Gold');line(1.491,z+.079,.016,'Gold')
        line(1.495,z,.034,'Brass')
        for i in range(33):
            bead(polar(1.521,a0+(i+.5)*pi/33,z),a0+(i+.5)*pi/33,.028,'Gold')
    # Open rhombus braid and applied floral bosses
    for d in [1,-1]:
        for r,w,metal in [(1.442,.063,'Antique'),(1.502,.013,'Gold')]:
            pipe([polar(r,a0+pi*i/144,1.56+.198*d*cos(i*pi/8)) for i in range(145)],w,metal,9)
    for i in range(9):
        a=a0+i*pi/9
        plaque(a,1.502,1.56,.175 if i!=0 else .227,'Jade' if i%3==0 else 'Enamel')
        b=a+pi/18
        bead(polar(1.518,b,1.56),b,.054,'Gold')
        bead(polar(1.511,b,1.948),b,.065,'Gold',1.28)
        if i%2==0:disk(polar(1.53,b,1.118),b,.069)
    # Deer-antler silhouettes at the rear
    a=side*2.08
    def horn(x,z):return local(a,.80*side*x,1.422+.187*(z-1.8),z)
    path=[(.0,1.73),(.0,2.1),(.177,2.39),(.18,2.75),(.39,3.05),(.43,3.39),(.59,3.72)]
    for j in range(4):
        pts=path if j==0 else [path[j+1],(path[j+1][0]-.18,path[j+1][1]+.13),(path[j+1][0]-.22,path[j+1][1]+.36)]
        q=smooth([horn(x,z) for x,z in pts],3)
        pipe(q,lambda t:(.075 if j==0 else .046)*(1-.68*t),'Antique',10)
        bead(q[-1],a,.064,'Gold',1.47)
        disk(q[-1]+orient(a)*.047-Z*.155,a,.072)
    # Two cascading side chains
    for j in range(2):
        a=side*(1.312+j*.198)
        e,f=frame(a);p=polar(1.55,a,1.55)
        bead(p,a,.11,'Brass')
        count=10 if j==0 else 8
        for i in range(count):
            c=p-Z*(.115+i*.10)
            loop(c,(e if i%2==0 else e*.42+f*.86)*.047,Z*.079,.014,'Gold',16,6)
            if i%3==1:disk(c+f*.076+e*.040,a,.075)
        toggle(c-Z*.108,a,1.02 if j==0 else .75,side)

for n,a in enumerate([-1.035,0,1.035]):
    group=['03_West','04_Moon','05_East'][n]
    middle=n==1
    s=1 if middle else .852
    e,f=frame(a)
    def p(x,z,o=0):
        return local(a,x*s,1.423+(z-1.8)*.078+o,1.8+(z-1.8)*s)
    def bar(x0,z0,x1,z1,w,ma='Antique'):
        L=hypot(z1-z0,x1-x0)
        u=(-(z1-z0)/L,(x1-x0)/L)
        # raised centre and softly bevelled edges of chased sheet
        g=[]
        for t in [0,.025,.975,1]:
            x=x0+(x1-x0)*t;z=z0+(z1-z0)*t
            g.append([p(x+u[0]*h*w,z+u[1]*h*w,k) for h,k in [(-.87,-.036),(-1,-.026),(-1,.027),(-.90,.039),(0,.049),(.90,.039),(1,.027),(1,-.026),(.87,-.036)]])
        sheet('Gold sheet',g,ma,True,True,rep=w*2,vrep=L*.62)
        for side in [-1,1]:
            pipe([p(x0+t*(x1-x0)+side*u[0]*w*.78,z0+t*(z1-z0)+side*u[1]*w*.78,.042) for t in [0,1]],.010,'Gold',6)
    def bud(x,z,w):
        A=p(x,z)
        for side in [1,-1]:
            pipe(smooth([p(x+side*w*b,z+w*h,.016) for b,h in [(0,-1),(.83,-.22),(.72,.6),(0,1.83)]],4),.023,'Gold',7)
        bead(A+f*.014,a,w*.55,'Celadon',1.44)
    bar(0,1.72,0,4.34,.111)
    for i in range(3):
        level=1.986+.658*i
        half=.532-.042*i
        for side in [-1,1]:
            x=side*half
            bar(0,level,x,level+.178,.080)
            bar(x,level+.14,x,level+.519,.078)
            bud(x,level+.573,.09)
            disk(p(x,level+.33,.091),a,.083*s)
            disk(p(x*.60,level+.059,.100),a,.071*s)
            for j in range(3):orb(p(x,.389+level+.044*j,.054),.016,'Gold',8)
            toggle(p(x*.61,level+.321,.073),a,.822*s,-side)
        disk(p(0,level+.047,.109),a,.098*s)
        circlet(p(0,level+.405,.069),a,.057,.013,'Gold',1.62)
        bead(p(0,level+.408,.084),a,.05,'Jade',1.58)
        for j in range(3):
            orb(p(0,level+.18+.046*j,.060),.022*s,'Gold',9)
    # pierced solar crown and star-like jade terminal
    c=p(0,4.295)
    for b in circ(8):
        v=e*sin(b)+Z*cos(b);v2=e*cos(b)-Z*sin(b)
        tip=.338 if abs(sin(b))<.1 else .247
        for q in [-1,1]:
            pipe(smooth([c+s*(v*d+v2*q*k) for d,k in [(.105,0),(.169,.054),(tip,0)]],4),.017,'Gold',7)
        orb(c+v*tip*s,.023*s,'Gold',9)
    circlet(c+f*.046,a,.139*s,.027,'Gold')
    bead(c+f*.076,a,.122*s,'Jade')
    if middle:
        for side in [-1,1]:disk(c+side*e*.224-Z*.119+f*.024,a,.064)
# Join by logical part, keeping separate material slots
for part,obs in parts.items():
    bpy.ops.object.select_all(action='DESELECT')
    for o in obs:o.select_set(True)
    bpy.context.view_layer.objects.active=obs[0]
    bpy.ops.object.join()
    obj=bpy.context.object;obj.name=part;obj.data.name=part
    print('PART',part,len(obj.data.polygons),flush=True)
    obj.data.validate()
    obj.data.update()
bpy.ops.object.select_all(action='SELECT')
tri=sum(len(poly.vertices)-2 for ob in scene.objects for poly in ob.data.polygons)
print('TRIS',tri,flush=True)
if not (root/'Crown.fbx').exists() or (root/'EXPORT').exists():
    bpy.ops.export_scene.fbx(filepath=str(root/'Crown.fbx'),use_selection=True,apply_unit_scale=True,axis_forward='-Z',axis_up='Y',bake_anim=False,add_leaf_bones=False,path_mode='RELATIVE',mesh_smooth_type='FACE')
    bpy.ops.export_scene.gltf(filepath=str(root/'Crown.glb'),export_format='GLB',use_selection=True,export_tangents=True)
    print('EXPORTED',flush=True)

bpy.ops.wm.save_as_mainfile(filepath=str(root/'Geometry.blend'),compress=True)
