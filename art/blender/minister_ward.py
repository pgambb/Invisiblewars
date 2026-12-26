"""Blender 4.2 -b Cast/MinisterEquipment.blend -P minister_ward.py. No source blend writes."""
import bpy
import math
from pathlib import Path
from mathutils import Vector

scene = bpy.context.scene
out = Path(__file__).resolve().parents[2] / 'work' / 'minister-ward'
out.mkdir(exist_ok=True)
parts = scene.objects
assert scene.get('finishedCast') == 'MinisterEquipment'
scene.render.resolution_x = scene.render.resolution_y = 384
scene.render.resolution_percentage = 100
scene.camera.data.ortho_scale = 3.18
finger = parts['Extended index finger']
hand = finger.parent
shoulder = parts['Guard shoulder']
elbow = parts['Guard shoulder elbow']
head = parts['Head']
for name,color in [('Forest leather',(.026,.17,.125)),('Ivory vestment',(.88,.78,.58))]:
    if name not in bpy.data.materials:
        bpy.data.materials.new(name).diffuse_color = (*color,1)
print('arm', shoulder.location, hand.name, head.name)
original = {o:o.data.materials[0] for o in parts if o.name.startswith(('Long stole','Woven mantle','Leather cover'))}
import sys
sys.path.insert(0,str(Path(__file__).parent))
import generate_prototype_art as art
skin = finger.data.materials[0]
digits = [art.box('Blessing finger', (0,(j-1.5)*.05,.116),(.065,.049,.19-abs(1.5-j)*.028),skin,.019,hand) for j in range(4)]
digits.append(art.box('Thumb',(-.018,-.114,.036),(.075,.08,.128),skin,.022,hand))
page = art.box('Turning leaf',(0,0,.06),(.303,.426,.009),bpy.data.materials['Ivory leaves'],.005,parts['Bible spine'])
for i in range(17):
    casting=i>=5
    index=i-5 if casting else i
    action='Declare' if casting else 'Shelter'
    frame=1+index if not casting else [1,2,3,4,5,6,7,8,9,10,11,12][index]
    if i==5:
        for obj in [hand,head,shoulder,elbow]:
            obj.animation_data_clear()
    scene.frame_set(frame)
    t = (i+1)/5 if not casting else [0,.04,.10,.16,.27,.48,.63,.74,.82,1,1,.94][index]
    start = shoulder.location.copy()
    end = hand.location.lerp(Vector((-.05,-.36,2.25)), t)
    if casting:
        end=Vector((-.28-.535*t,-.32-.11*t,1.09+.54*t+.21*math.sin(t*math.pi)))
        head.rotation_euler=(math.radians(13*math.sin(min(1,index/7)*math.pi)-3*t),0,math.radians(-14*t))
        finger.hide_render=index>=4
        for obj in digits:obj.hide_render=index<4
        page.hide_render=index<3 or index>8
        angle=math.radians([0,0,0,-52,15,58,-37,25,70,0,0,0][index])
        page.rotation_euler.y=angle
        page.location=(.16*math.cos(angle),0,.083-.16*math.sin(angle))
        for o in original:
            if o.name.startswith('Long stole'):o.rotation_euler.x=math.radians(6*t*math.sin(index*1.5))
    else:
        for obj in digits+[page]:obj.hide_render=True
    axis = (end-start).normalized()
    pole = Vector((-.85,-.55,-.23))
    bend = (pole-axis*axis.dot(pole)).normalized()
    joint = (start+end)/2 + bend*math.sqrt(max(.003,.46**2-(end-start).length_squared/4))
    for bone,a,b,length in ((shoulder,start,joint,.31),(elbow,joint,end,.29)):
        bone.location = a
        bone.rotation_euler = Vector((0,0,-1)).rotation_difference((b-a).normalized()).to_euler()
        bone.scale = (1,1,(b-a).length/length)
    hand.location = end
    hand.rotation_euler.y = math.radians(-75-95*t)
    if casting:hand.rotation_euler.y=math.radians(-75*(1-min(1,t*2)))
    else:head.rotation_euler.x = math.radians(22*t)
    for obj in [hand,head,shoulder,elbow]:
        for prop in ['location','rotation_euler','scale']:
            obj.keyframe_insert(data_path=prop,frame=frame)
    for robe in (False,True):
        for gilt in (False,True):
            name = ('GiltBible' if gilt else 'LeatherBible')+('Vestment' if robe else '')
            for obj,mat in original.items():
                if obj.name.startswith('Leather cover'):
                    mat = bpy.data.materials['Forest leather'] if gilt else mat
                elif robe:
                    mat = bpy.data.materials['Ivory vestment' if 'mantle' in obj.name else 'Forest leather']
                obj.data.materials[0] = mat
            for obj in parts:
                if obj.name.startswith('Gilt cover corner'): obj.hide_render = not gilt
                if obj.name.startswith('Fold') and obj.parent == parts['Fighter root']:
                    obj.data.materials[0] = parts['Long stole'].data.materials[0]
            scene.render.filepath = str(out / f'{name}{action}_{index:02}.png')
            bpy.ops.render.render(write_still=True)
