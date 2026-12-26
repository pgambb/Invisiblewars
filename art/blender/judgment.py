"""Blender 4.2 -b -P art/blender/judgment.py -- all
Use proof for isolated samples. Frame UVs are before Unity's ally mirror.
Editable sources are the original Guard rigs. All changes are in memory.
"""
import bpy as b, math as m, sys, json, uuid
from pathlib import Path
from mathutils import Vector as V
from bpy_extras.object_utils import world_to_camera_view
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
from planted_guard import joint, hinge, assets
proof=sys.argv[-1]=='proof'
dest=(base.parents[1]/'work' if proof else assets)/'Judgment'
dest.mkdir(exist_ok=True)
def meta(path,fields=''):
    q=Path(str(path)+'.meta')
    if not proof and not q.exists():
        q.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n'+fields)
meta(dest,'folderAsset: yes\n')
def smooth(t):
    u=min(1,max(0,t))
    return u*u*(3-2*u)
def arms(targets):
    for sign,label,end in zip((1,-1),('Weapon shoulder','Guard shoulder'),targets):
        upper=d[label];lower=d[label+' elbow']
        hand=d['Glove.001' if sign>0 else 'Glove']
        a=upper.location.copy()
        length=max(.466,(end-a).length*.502)
        mid=joint(a,end,V((sign*.72,.08,-.55)),length,length)
        lower.location=mid;hand.location=end
        upper.rotation_euler=hinge(a,mid,upper);lower.rotation_euler=hinge(mid,end,lower)
        upper.scale.z=length/.30;lower.scale.z=length/.28
def uv(o,p=(0,0,0)):
    v=world_to_camera_view(s,s.camera,o.matrix_world@V(p))
    return [round(k,5) for k in v.xy]
def render(name,i):
    b.context.view_layer.update()
    path=dest/f'{name}_{i:02}.png'
    s.render.filepath=str(path)
    b.ops.render.render(write_still=True)
    meta(path,"""TextureImporter:
  serializedVersion: 13
  mipmaps:
    enableMipMap: 0
    sRGBTexture: 1
  textureSettings:
    filterMode: 1
    wrapU: 1
    wrapV: 1
  nPOTScale: 0
  alphaIsTransparency: 1
  textureType: 0
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 512
    textureCompression: 0
""")
def open_rig(name):
    global s,d,pelvis,chest,head
    b.ops.wm.open_mainfile(filepath=str(base/'Guard'/(name+'.blend')),use_scripts=False)
    s=b.context.scene;d=s.objects;s.frame_set(1)
    pelvis=d['Pelvis'];chest=d.get('Torso') or d['Chest'];head=d['Head']
    s.render.resolution_x=s.render.resolution_y=320 if name=='Elior' else 256
    s.render.resolution_percentage=100;s.display.render_aa='8'
    s.render.image_settings.file_format='PNG'
    s.render.image_settings.color_mode='RGBA';s.render.film_transparent=True
    print(name,s.camera.data.ortho_scale,[(o.name,o.parent.name if o.parent else '') for o in d if o.name.startswith(('Glove','Spirit wing','Staff between','Guard shoulder','Weapon shoulder'))])
    global poses
    poses=[]
    for f in range(1,45):
        s.frame_set(f)
        poses.append([(o,o.matrix_basis.copy()) for o in d if o.animation_data or o.name.startswith('Planted boot')])
    for o in list(d):o.animation_data_clear()
def pose(i):
    for o,mat in poses[i]:o.matrix_basis=mat
def legs(load):
    pelvis.location.z-=.09*load
    for sign,suffix in ((-1,''),(1,'.001')):
        hip=d['Hip'+suffix];shin=d['Knee'+suffix];foot=d['Planted boot'+suffix]
        foot.location.y+=sign*.21*load
        foot.location.x+=sign*.07*load
        a=hip.location+pelvis.location;ankle=foot.location+V((0,0,.14))
        knee=joint(a,ankle,V((.49*sign,-1,0)),.48,.39)
        shin.location=knee
        hip.rotation_euler=hinge(a,knee,hip)
        shin.rotation_euler=hinge(knee,ankle,shin)
def guardian():
    open_rig('Elior')
    wing=[d['Spirit wing'],d['Spirit wing.001']]
    staff=d['Staff between hands']
    anchors=[]
    for i in range(58):
        if proof and i not in (0,8,16,21,31,34,40):continue
        pose(0)
        t=i/20;phase=(i-34)*m.tau/24 if i>=34 else 0
        brace=smooth(t/.45);reach=smooth((t-.32)/.48)
        push=smooth((t-.72)/.17)-smooth((t-1.28)/.26)
        pull=smooth((t-1.28)/.24)
        strain=m.sin(phase)*.45+m.sin(2*phase)*.55
        load=brace*(1+.055*strain)
        legs(brace)
        chest.rotation_euler.x+=.21*push-.30*pull-.066*strain
        chest.rotation_euler.z+=.12*brace+.045*m.sin(phase)
        head.rotation_euler.x+=.17*pull-.06*push+.06*strain
        for side,o in zip((-1,1),wing):
            o.scale=(max(.0001,brace*.81),)*3
            o.rotation_euler=(.05+.16*m.sin(phase),side*(-.26+.37*pull+.12*strain),side*(.14+.23*pull+.07*strain))
        staff.scale*=max(.0001,1-smooth(t/.32))
        ends=[]
        for side,key in ((1,'Glove.001'),(-1,'Glove')):
            goal=V((side*(.36+.09*push),-.61-.32*push+.05*strain,.54+side*.17+.09*push+.05*strain))
            ends.append(d[key].location.lerp(goal,reach))
        arms(ends)
        render('Elior',i)
        anchors.append(uv(d['Glove'])+uv(d['Glove.001'])+uv(head,(0,-.16,.095)))
    p=dest/'Fists.json'
    p.write_text(json.dumps({'frames':sum(anchors,[])}))
    meta(p)
def scholar(name):
    open_rig(name)
    staff=d['Staff between hands']
    for i in range(13):
        if proof and i not in (5,8):continue
        pose(i)
        raised=smooth(i/5)-smooth((i-5)/3)
        upright=smooth(i/5)-smooth((i-8)/5)
        chest.rotation_euler.x+=.19*upright-.25*raised
        head.rotation_euler.x+=.13*upright-.24*raised
        staff.rotation_euler.y=-.27*(1-upright)
        staff.location=V((.34,-.52-.12*upright,.34*raised))+staff.rotation_euler.to_matrix()@V((0,0,.82))
        arms([chest.matrix_basis.inverted()@(staff.location+staff.rotation_euler.to_matrix()@V((0,0,z))-pelvis.location) for z in (.048,.47)])
        render(name,i)
        if i==8:print('ground',uv(staff,(0,0,-.82)))
bodies=[]
def struggle(name):
    open_rig(name)
    for i in range(16):
        if proof and i!=5:continue
        pose(round(i*44/16))
        t=i*m.tau/16
        chest.rotation_euler.x-=.16+.11*m.sin(t)
        chest.rotation_euler.z+=.18*m.sin(t)
        head.rotation_euler.x+=.15*m.cos(t)
        head.rotation_euler.z-=.25*m.sin(2*t)
        for side,key in ((1,'Weapon shoulder'),(-1,'Guard shoulder')):
            if key in d:d[key].rotation_euler.y+=side*.22
        render(name,i)
        bodies.extend(uv(chest,(0,0,.48))+uv(pelvis))
guardian()
for file in sorted((base/'Guard').glob('*Staff*.blend')):
    if not proof or file.stem=='BandedStaffMantle':scholar(file.stem)
for name in ('Warrior','BoardBowman','BoardThug','BoardProphet'):struggle(name)
p=dest/'Bodies.json'
p.write_text(json.dumps({'frames':bodies}))
meta(p)
