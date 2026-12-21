"""Blender 4.2 background generator. Shared sculpt, charge shape poses and altar."""
import bpy as b, math as m, random
from mathutils import Vector
from pathlib import Path
root=Path(__file__).resolve().parents[2]
out=root/'Invisible Wars/Assets/Resources/Siege'
out.mkdir(exist_ok=True)
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene
s.render.engine='CYCLES'
s.cycles.samples=5
s.cycles.max_bounces=2
s.cycles.use_denoising=True
s.render.resolution_x=s.render.resolution_y=384
s.render.resolution_percentage=100
s.render.film_transparent=True
s.render.image_settings.color_mode='RGBA'
s.render.image_settings.compression=25
world=s.world=b.data.worlds.new("Twilight")
world.color=(.38,.39,.52)
def aim(o,p):
    o.rotation_euler=(Vector(p)-o.location).to_track_quat('-Z','Y').to_euler()
b.ops.object.camera_add(location=(5,-10,3.45))
cam=s.camera=b.context.object
cam.data.type='ORTHO'
cam.data.ortho_scale=5.14
s.view_settings.view_transform='Standard'
s.view_settings.exposure=-.65
aim(cam,(0,-.15,1.24))
def light(pos,color,power,size):
    b.ops.object.light_add(type='AREA',location=pos)
    o=b.context.object
    o.data.energy=power;o.data.color=color;o.data.shape='DISK';o.data.size=size
    aim(o,(0,0,1))
light((-4,-5,7),(1,.84,.64),850,4)
light((2,3,4),(.64,.49,1),800,3)
light((4,-4,2),(.75,.85,1),180,3)
def mat(h,e=0):
    a=b.data.materials.new(h)
    c=tuple((v/255)**2.2 for v in bytes.fromhex(h))+(1,)
    a.diffuse_color=c
    a.use_nodes=True
    n=a.node_tree.nodes['Principled BSDF']
    n.inputs['Base Color'].default_value=c
    n.inputs['Roughness'].default_value=.67
    if e:
        n.inputs['Emission Color'].default_value=c
        n.inputs['Emission Strength'].default_value=e
    return a
ink=mat('191421');maw=mat('240e1a');bone=mat('dec598');lip=mat('908058')
skin=[mat(x) for x in ('564439','505338','39334e')]
ridge=[mat(x) for x in ('85604a','848258','615676')]
iris=[mat(x,3) for x in ('ff091a','ff6904','8122ff')]
tongue=mat('ae3981');vapor=mat('8638be',.6)
def geo(v,f,a,name):
    mesh=b.data.meshes.new(name)
    mesh.from_pydata(v,[],f);mesh.update()
    o=b.data.objects.new(name,mesh);col.objects.link(o);mesh.materials.append(a)
    return o
def egg(p,r,a,name='Hide',tilt=0):
    import bmesh
    mesh=b.data.meshes.new(name)
    bm=bmesh.new();bmesh.ops.create_icosphere(bm,subdivisions=2,radius=1);bm.to_mesh(mesh);bm.free()
    o=b.data.objects.new(name,mesh);col.objects.link(o);mesh.materials.append(a)
    o.location=p;o.scale=r;o.rotation_euler[1]=tilt
    return o
def tube(points,rs,a,name='Ridge',N=7):
    v=[];f=[]
    for j,p in enumerate(points):
        d=(Vector(points[min(j+1,len(points)-1)])-Vector(points[max(j-1,0)])).normalized()
        u=d.cross(Vector((0,1,0)) if abs(d.y)<.85 else Vector((1,0,0))).normalized()
        w=d.cross(u)
        for k in range(N):
            t=k*2*m.pi/N
            v.append(Vector(p)+rs[j]*(u*m.cos(t)+w*m.sin(t)))
            i=j*N+k;h=j*N+(k+1)%N
            if j:f.append((i-N,h-N,h,i))
    f.extend([tuple(reversed(range(N))),tuple(range(len(v)-N,len(v)))])
    return geo(v,f,a,name)
def frog(kind,t):
    hide=skin[kind];brow=ridge[kind]
    egg((0,.28,1.24),(1.34,1.52,1.01),hide)
    egg((0,-.56,1.86),(1.3,1,.71),hide)
    egg((0,-1.27,1.63),(1.07,.33,.58),maw,'Gullet')
    egg((0,-1.41,1.32),(.91,.29,.15),mat('652443'),'Tongue')
    egg((0,-1.06,1.13),(.99,.63,.2),brow,'Jaw')
    egg((0,-1.25,2.02),(1.11,.48,.28),hide)
    charge=mat('8915ff',1.65*t) if t else mat('4f2549')
    r=.50+.39*t
    egg((0,-.84,.87),(.82+.15*t,r,.58+.18*t),charge,'Vocal sac')
    for sign in (-1,1):
        x=sign
        tube([(0,-.84-r,.88),(.23*x,-.84-r*.95,.7),(.47*x,-.84-r*.78,.76),(.6*x,-.84-r*.55,.5)],[.02,.037,.025,.004],mat('d759ff',1+t*4),'Veins')
        egg((x*.66,-1.11,2.21),(.51,.48,.36),ink)
        egg((x*.68,-1.53,2.24),(.31,.105,.133),iris[kind],'Eyes',-.32*x)
        tube([(x*.14,-1.62,2.29),(x*.87,-1.45,2.51),(x*1.38,-1.23,2.69)],[.05,.205,.01],brow)
        egg((x*.23,-1.7,2.11),(.08,.045,.043),ink)
        tube([(x*1.01,-1.24,1.63),(x*.92,-1.45,1.86),(x*.52,-1.65,1.99),(0,-1.71,2.03)],[.055,.08,.075,.075],lip)
        for j in range(5):
            u=.105+j*.19
            z=2.04-.27*u*u
            y=-1.69+.29*u*u
            length=(.38 if j==3 else .19+.05*(j%2))*(1.34 if kind==1 else 1)
            tube([(x*u,y,z),(x*u*.98,y-.03,z-length)],[.097,.004],bone,'Fang')
            if j>=1:tube([(x*u,y,1.2+.24*u*u),(x*u*.94,y-.025,1.35+.27*u*u+(.14 if j==4 else 0))],[.085,.004],bone,'Fang')
        egg((x*1.22,.62,.89),(.75,.96,.86),hide,'Haunch')
        tube([(x*1.35,.57,.92),(x*1.59,1.4,.24),(x*1.64,.4,.105)],[.45,.25,.15],brow,'Hock')
        bulk=.52 if kind==0 else .38
        tube([(x*.92,-.35,1.53),(x*1.48,-.42,.86),(x*1.28,-1.28,.19)],[bulk,bulk*.91,.175],hide,'Arm')
        egg((x*1.24,-.59,1.35),(bulk,bulk,bulk*1.18),brow,'Shoulder')
        egg((x*1.3,-1.33,.18),(.43,.39,.15),brow)
        for j in (-1,0,1):
            for u,y in ((1.3,-1.39),(1.62,.44)):
                toe=x*(u+.36*j);end=y-.61+.14*abs(j)
                tube([(x*(u+j*.13),y,.18),(toe,end,.12)],[.115,.082],brow,'Toe')
                tube([(toe,end,.12),(toe,end-.13,.14),(toe,end-.26,.012)],[.087,.058,.003],ink,'Talon')
        if kind==0:
            tube([(x*.79,-.91,2.29),(x*1.18,-.72,2.75),(x*1.56,-.21,3.04),(x*1.69,.15,3.47)],[.33,.22,.117,.003],ink,'Charred horn')
        if kind==1:
            for j in range(3):
                p=(x*(1.21-.08*j),-.27+.58*j,1.72+.14*j)
                egg(p,(.64,.53,.37),brow,'Scute',x*.49)
                tube([p,(x*1.7,p[1]+.43,p[2]+.66)],[.3,.001],lip,'Spur')
        if kind==2:
            tube([(0,-2,1.48),(x*.19,-2.24,1.4),(x*.34,-2.45,1.14)],[.09,.055,.003],tongue,'Fork')
            tube([(x*1.1,.1,1.67),(x*1.51,.06,2.16),(x*1.3,.14,2.56),(x*1.66,.16,2.99),(x*1.51,.25,3.36)],[.19,.135,.1,.06,.001],vapor,'Vapour')
    if kind==2:tube([(0,-1.48,1.36),(0,-1.8,1.51),(0,-2.02,1.48)],[.18,.15,.098],tongue)
def altar(k):
    rng=random.Random(62)
    stones=[mat(c) for c in ('6a5952','827165','998479','675955','967e63')]
    for row in range(4):
        for j in range(3):
            for side in (-1,1):
                w=1.02-row*.063
                b.ops.mesh.primitive_cube_add(location=((j-1)*w+rng.uniform(-.05,.05),side*.53,.27+row*.48))
                o=b.context.object
                col.objects.link(o);s.collection.objects.unlink(o)
                for v in o.data.vertices:
                    v.co.x*=w*.51+rng.uniform(-.10,.11)
                    v.co.y*=.54+rng.uniform(-.07,.07)
                    v.co.z*=.266+rng.uniform(-.075,.07)
                o.rotation_euler.z=rng.uniform(-.16,.16)
                o.data.materials.append(rng.choice(stones))
                bevel=o.modifiers.new('Chisel','BEVEL');bevel.width=.135
    fire=mat('ff7808',2);core=mat('fff69b',7)
    for j in range(12):
        a=j*2.4
        x=.71*m.sin(a);y=.55*m.cos(a)
        tube([(x,y,1.95),(x*.8,y*.8,2.31),(x*.55+.17*m.sin(a+k),y*.65,2.59),(x*.8+.23*m.sin(k+a),y*.52,2.93+.38*m.cos(a+k))],[.21,.32,.18,.003],fire,'Flame')
    tube([(0,-.56,1.96),(0,-.64,2.32),(.14*m.sin(k),-.52,2.93)],[.26,.38,.002],core,'Heart')
    b.ops.object.light_add(type='POINT',location=(0,-1.36,2.22))
    o=b.context.object;col.objects.link(o);s.collection.objects.unlink(o)
    o.data.energy=120;o.data.color=(1,.42,.03)
s.render.use_persistent_data=True
import sys
if '--guard' in sys.argv:
    # Anchor each digit. Bend haunches and forelimbs against the planted toes.
    s.cycles.samples=2
    for kind,name in enumerate(('Dragon','Beast','Prophet')):
        for i in range(28):
            col=b.data.collections.new(name+str(i))
            s.collection.children.link(col)
            t=m.tau*i/28
            frog(kind,.13*(1-m.cos(t-.42)))
            for o in col.objects:
                for v in o.data.vertices:
                    p=o.matrix_basis@v.co
                    k=max(0,min(1,(p.z-.3)/1.08))
                    if k==0:continue
                    step=m.sin(t+.6*(p.x>0))
                    twitch=.084*max(0,m.cos(2*t+p.x))**6 if o.name.startswith(('Haunch','Hock','Arm')) else 0
                    p.x+=k*(.05*step+twitch*(1 if p.x>0 else -1))
                    p.y+=k*.07*m.sin(t-.24)
                    p.z+=k*(.065*m.cos(t)+twitch)
                    v.co=o.matrix_basis.inverted()@p
            s.render.filepath=str(out/f'{name}Idle_{i:02}.png')
            b.ops.render.render(write_still=True)
            col.hide_render=col.hide_viewport=True
    sys.exit(0)
for kind,name in enumerate(('Dragon','Beast','Prophet','Altar')):
    if kind==3:cam.data.ortho_scale=4.72
    for i in range(5):
        col=b.data.collections.new(name+str(i))
        s.collection.children.link(col)
        if kind==3:altar(i)
        else:frog(kind,i/4)
        s.render.filepath=str(out/(name+str(i)+'.png'))
        b.ops.render.render(write_still=True)
        col.hide_render=True;col.hide_viewport=True
s.collection.children[0].hide_viewport=s.collection.children[0].hide_render=False
s.render.filepath='//preview.png'
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(root/'art/blender/AltarSiege.blend'),compress=True)
