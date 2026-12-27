"""Blender 4.2 -b -P art/blender/title_watch.py -- proof|all|selah. Renders grounded rear portraits from campaign rigs."""
import bpy, sys, math, numpy as np, zlib, struct
from pathlib import Path
from mathutils import Vector
from math import sin,cos,pi
here=Path(__file__).resolve().parent
root=here.parents[1]
out=root/'Invisible Wars/Assets/Resources/Threshold'
temp=root/'work/title'
out.mkdir(exist_ok=True,parents=True)
names=['ArchaeologistEquipment','ScholarEquipment','FutureWarriorEquipment','MinisterEquipment','ProdigalBrawler','Selah']
proof=sys.argv[-1]=='proof'
N=224
def png(p,pixels):
    def chunk(t,d):return struct.pack('>I',len(d))+t+d+struct.pack('>I',zlib.crc32(t+d))
    h,w,_=pixels.shape
    rows=b''.join(b'\0'+row.tobytes() for row in pixels)
    p.write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>2I5B',w,h,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(rows,5))+chunk(b'IEND',b''))
def ancestors(ob):
    while ob.parent:
        ob=ob.parent
        yield ob
def pose(id,ob,points,a,react):
    name=ob.name.lower()
    x,y,z=points.T
    arm=any(v in name for v in ['glove','gauntlet','wrap','finger','knuckle','bandage','forearm','braided','grip','whip','fist','hand'])
    def sat(x):return np.clip(x,0,1)
    weight=sat((z-.35)/.75)
    breath=sin(a*2+.6*id)
    nod=max(0,cos(a+.4*id))**10
    sway=.037*sin(a)
    dx=sway*weight
    dy=(.021*breath+.025*react)*weight
    dz=.033*breath*sat((z-.86)/.68)-.012*weight*(sin(a)**2)
    # Boot and ankle vertices stay in their frame-one transforms throughout.
    if 'boot' in name:return points
    if 'greave' in name or 'thigh' in name:dy-=.025*np.sin(pi*sat((z-.27)/.8))*(1+sin(a))
    # All head accessories turn about the same neck axis.
    if ob.name=='Head' or any(p.name=='Head' for p in ancestors(ob)):
        turn=.105*nod*(-1 if id%2 else 1)+react*.19
        dx+=x*(cos(turn)-1)-y*sin(turn)
        dy+=x*sin(turn)+y*(cos(turn)-1)
        dz-=.04*nod
    if any(k in name for k in ['coat tail','mantle','stole','cloak','tunic']):
        dx+=sat((1.12-z)/.75)*.065*np.sin(3*a+z*5+x)
    if name=='tattered scarf':
        w=sat(np.sqrt(x*x+(y-.06)**2+(.1+z-1.86)**2)/.88)
        dx-=w*.58
        dy+=w*.15*np.sin(3*a-3*w)
        dz+=w*(.06+.115*np.sin(4*a-5*w))
    parents=[p.name for p in ancestors(ob)]
    if name=='wind silk':
        w=sat((-x+.02)/1.08)
        dy+=w*.12*np.sin(3*a-5*w)
        dz+=w*(.11*np.sin(4*a-5*w)+.08*react)
    if id==0 and ('braided' in name or 'whip' in name or 'glove.001' in name or 'gauntlet.001' in name):
        dx+=.29+.03*nod
        dz+=.08*nod
    if id==1 and ('Staff between hands' in parents or 'glove' in name or 'gauntlet' in name):
        dx+=.36+.04*(z-1)*sin(a)
    if id==2:
        weapon='Sword socket' in parents or 'gauntlet.001' in name
        if weapon:
            if 'glove' in name or 'gauntlet' in name:
                dx+=.24-.14*react
                dz+=.095*react
                dy+=.26+.27*react
            else:
                # Rest the point of the sword toward the ground beside his right hip.
                dx+=.12
                dy+=.53
                dz+=.08
    if id==3 and ('Bible spine' in parents or 'glove.001' in name or 'gauntlet.001' in name):
        dx+=.29-.05*react
        dy+=.55
        dz+=.13*react+.045*nod
    if id==4 and any(v in name for v in ['upper arm','forearm','fist','thumb','wound linen']):
        theta=1.72+.15*nod
        dy+=(cos(theta)-1)*(y+.05)-sin(theta)*(z-1.62)
        dz+=sin(theta)*(y+.05)+(cos(theta)-1)*(z-1.62)
        dx+=np.sign(x)*sat((1.63-z-y)*1.5)*.28
    if 'upper arm' in name and '.001' in name and id!=4:
        dx+=[.29,.28,.12,.24][id]*sat((1.6-z)/.29)
        dy+=[0,0,.29,.37][id]*sat((1.6-z)/.29)
    if id==3 and 'Bible spine' in parents:
        dx+=.06-2*(x-.31)
        dy+=.11-2*(y+.39)
        dz-=.22
    if id==3 and 'gauntlet.001' in name:dy-=.15
    return points+np.stack((dx,dy,dz),axis=1)
for id,model in enumerate(names):
    if sys.argv[-1]=='selah' and model!='Selah':continue
    temp.mkdir(parents=True,exist_ok=True)
    bpy.ops.wm.open_mainfile(filepath=str(here/(model+'.blend')))
    sc=bpy.context.scene;sc.frame_set(1)
    camera=sc.camera
    target=Vector((0,0,1.14 if model=="Selah" else 1.28))
    camera.animation_data_clear();camera.constraints.clear()
    camera.location=target+Vector(([3.4,2.35,0,-2.35,-3.4,2.7][id],8,1.0))
    camera.rotation_euler=(target-camera.location).to_track_quat('-Z','Y').to_euler()
    camera.data.type='ORTHO';camera.data.ortho_scale=2.78 if model=="Selah" else 3.1
    for ob in sc.objects:
        if ob.type=='LIGHT':ob.hide_render=True
    for offset,power,tint in [((.8,-2,2.6),550,(.36,.78,1)),((-3,1,2),115,(1,.64,.32)),((2,3,2),72,(.58,.7,1))]:
        offset=Vector(offset)
        bpy.ops.object.light_add(type='AREA',location=target+offset)
        l=bpy.context.object;l.data.energy=power;l.data.color=tint;l.data.size=2
        l.rotation_euler=(-offset).to_track_quat('-Z','Y').to_euler()
    bpy.context.view_layer.update()
    r=sc.render;r.engine='CYCLES';sc.cycles.samples=20;sc.cycles.max_bounces=1;sc.cycles.use_denoising=True
    r.use_persistent_data=True;r.film_transparent=True;r.resolution_x=r.resolution_y=N;r.resolution_percentage=100
    r.image_settings.file_format='PNG';r.image_settings.color_mode='RGBA';r.image_settings.color_depth='8'
    # Rear faces are visible here for the first time. Fit a back yoke, folded hood,
    # leather straps and brass fastenings to the existing equipment silhouettes.
    def detail(label,pos,size,color,angle=0,head=False,round=False):
        if round:bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,location=pos)
        else:bpy.ops.mesh.primitive_cube_add(size=2,location=pos)
        piece=bpy.context.object;piece.name=label;piece.scale=size;piece.rotation_euler[1]=angle
        mat=bpy.data.materials.new(label);mat.diffuse_color=(*color,1)
        piece.data.materials.append(mat)
        if head:
            piece.parent=bpy.data.objects['Head']
            piece.matrix_parent_inverse=piece.parent.matrix_world.inverted()
    brass=(.82,.44,.092);belt=(.135,.052,.018);indigo=(.06,.075,.22)
    if id==0:
        detail('Pack strap',(-.13,.255,1.44),(.047,.032,.22),belt)
        detail('Pack strap',(.13,.255,1.44),(.047,.032,.22),belt)
        detail('Expedition satchel',(0,.26,1.31),(.233,.092,.19),(.22,.092,.033))
        detail('Flap',(0,.36,1.41),(.237,.022,.082),belt)
        detail('Buckle',(0,.39,1.34),(.041,.011,.042),brass)
    if id==1:
        detail('Hood lining',(0,.136,2.02),(.235,.135,.253),indigo,head=True,round=True)
        detail('Cowl',(0,.17,1.83),(.28,.15,.142),indigo,head=True,round=True)
        for k in [-1,1]:detail('Woven edge',(.148*k,.306,1.54),(.015,.02,.19),brass,k*.86)
    if id==2:
        detail('Helmet band',(0,.14,2.),(.23,.082,.027),brass,head=True)
        detail('Harness',(0,.268,1.39),(.057,.043,.413),belt,.868)
        detail('Harness clasp',(-.06,.326,1.33),(.063,.02,.063),brass,.868)
        detail('Scarf clasp',(0,.284,1.735),(.068,.04,.068),brass,.785)
    if id==3:
        detail('Hair at nape',(0,.154,2.065),(.249,.118,.162),(.039,.014,.008),head=True,round=True)
        for k in [-1,1]:detail('Vestment braid',(.215*k,.27,1.425),(.023,.02,.236),brass,k*.16)
        detail('Cross upright',(0,.294,1.43),(.025,.024,.15),brass)
        detail('Cross beam',(0,.296,1.48),(.091,.022,.025),brass)
    if id==4:
        detail('Pack latch',(0,.372,1.36),(.051,.021,.044),brass)
        for obj in sc.objects:
            if 'Wound linen' in obj.name:
                obj.scale*=1.10
                mat=bpy.data.materials.new('Linen');mat.diffuse_color=(.94,.79,.54,1)
                obj.data.materials.clear();obj.data.materials.append(mat)
    if id==2:
        bpy.data.objects['Tattered scarf'].hide_render=True
        mesh=bpy.data.meshes.new('Scarf ribbon')
        mesh.from_pydata([(-s*.065,.245+.21*sin(s*.18),1.82-.015*s+.045*sin(s*.5)-side*(.18+.04*sin(s*.37))) for s in range(18) for side in range(2)],[],[(i,i+1,i+3,i+2) for i in range(0,34,2)])
        cloth=bpy.data.objects.new('Wind silk',mesh)
        sc.collection.objects.link(cloth)
        mat=bpy.data.materials.new('Teal');mat.diffuse_color=(.006,.43,.48,1);mesh.materials.append(mat)
    bpy.context.view_layer.update()
    parts=[]
    for ob in sc.objects:
        if model=="Selah":break  # The lyre, hands, hair and mantle already have a keyed stance.
        if ob.type!='MESH' or ob.hide_render:continue
        ob.data=ob.data.copy()
        mat=np.array(ob.matrix_world)
        verts=np.array([list(v.co) for v in ob.data.vertices])
        if not len(verts):continue
        parts.append((ob,verts@mat[:3,:3].T+mat[:3,3],np.linalg.inv(mat)))
    atlas=np.zeros((N*8,N*8,4),dtype=np.uint8)
    for i in ([0,56] if proof else range(64 if id in (2,3) else 48)):
        if model=="Selah":
            sc.frame_set(1+(i*44//48)%44)
        a=2*pi*(i%48)/48 if i<48 else 0
        react=sin(pi*(i-48)/15)**2 if i>=48 else 0
        for ob,pts,inv in parts:
            p=pose(id,ob,pts,a,react)
            ob.data.vertices.foreach_set('co',np.ascontiguousarray(p@inv[:3,:3].T+inv[:3,3],dtype='f').ravel())
            ob.data.update()
        file=temp/f'Hero{id}-{i:02}.png'
        r.filepath=str(file)
        bpy.ops.render.render(write_still=True)
        # Assemble lossless transparent frames without recentring or per-frame scaling.
        from bpy_extras.image_utils import load_image
        im=load_image(str(file));im.colorspace_settings.name='Non-Color';im.alpha_mode='CHANNEL_PACKED'
        pixels=np.empty(N*N*4,'f');im.pixels.foreach_get(pixels)
        img=(pixels.reshape(N,N,4)[::-1]*255+.5).astype('uint8')
        bpy.data.images.remove(im)
        y,x=divmod(i,8);atlas[y*N:(y+1)*N,x*N:(x+1)*N]=img
    if not proof:png(out/f'Watch{id}.png',atlas if id in (2,3) else atlas[:N*6])
