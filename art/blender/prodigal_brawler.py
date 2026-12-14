"""Bake unarmed combat, travel and portrait art from the Prodigal Son's campaign model."""
import json
import math
import sys
from pathlib import Path
import bpy
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view

here=Path(__file__).resolve().parent
sys.path.insert(0,str(here))
import generate_prototype_art as art
bpy.ops.wm.open_mainfile(filepath=str(here/"ProdigalSon.blend"))
scene=bpy.context.scene
scene.frame_set(1)
objects=bpy.data.objects
body=objects["Fighter root"]
head=objects["Head"]
for obj in [body,*body.children_recursive]:
    obj.animation_data_clear()
    if obj.name.startswith("Carved wood"): obj.hide_render=obj.hide_viewport=True
rad=math.radians
skin=art.material("Sun-browned skin",(.53,.29,.17))
linen=art.material("Linen hand wraps",(.79,.68,.48))
hide=art.material("Oiled hide",(.27,.12,.061))
trim=art.material("Warm brass",(.67,.42,.16))
hair=objects["Hair"].data.materials[0]
def oval(name,loc,size,mat,parent):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10,ring_count=6)
    obj=bpy.context.object
    obj.name=name
    obj.parent=parent
    obj.location=loc
    obj.scale=size
    obj.data.materials.append(mat)
    return obj

def pivot(name,parent):
    obj=art.pivot(name,(0,0,0))
    obj.parent=parent
    return obj

for name,scale in (("Padded torso",1.16),("Travel tunic",1.10),("Shoulder cloak",1.13),("Mended seam",1.13)):
    objects[name].scale.x*=scale
for side in (-1,1):
    oval("Temple curl",(side*.19,-.015,.20),(.085,.16,.18),hair,head)
    oval("Hair at nape",(side*.12,.15,.10),(.13,.11,.22),hair,head)
art.box("Nose",(0,-.21,.135),(.084,.085,.095),skin,.024,head)
arms=[]
wraps=[]
bracers=[]
for n,label in enumerate(("Weapon shoulder","Guard shoulder")):
    upper=objects[label]
    side=1 if n==0 else -1
    upper.location.x=side*.43
    for obj in list(upper.children):
        obj.hide_render=obj.hide_viewport=True
    lower=pivot(label+" forearm",body)
    hand=pivot(label+" fist",body)
    oval("Shoulder cap",(0,0,-.055),(.172,.16,.18),skin,upper)
    oval("Upper arm muscle",(0,-.015,-.23),(.146,.138,.205),skin,upper)
    oval("Forearm",(0,0,-.15),(.13,.13,.20),skin,lower)
    oval("Closed fist",(0,-.018,0),(.121,.116,.124),skin,hand)
    oval("Folded thumb",(side*.092,-.085,.014),(.048,.054,.079),skin,hand)
    for i in range(3):
        wraps.append(art.disk("Wound linen",(0,0,-.24+i*.052),(0,0,1),.124+i*.002,.047,linen,lower,10))
    bracers.append(art.disk("Leather cuff",(0,0,-.205),(0,0,1),.139,.20,hide,lower,10))
    bracers.append(art.disk("Cuff binding",(0,0,-.268),(0,0,1),.143,.029,trim,lower,10))
    arms.append((upper,lower,hand,side))
hips=[objects["Hip"],objects["Hip.001"]]
knees=[]
boots=[]
for hip in hips:
    knee=pivot("Knee hinge",hip)
    knee.location=(0,0,-.48)
    for obj in list(hip.children):
        if obj.name.startswith(("Greave","Boot")):
            obj.parent=knee
            obj.location.z+=.48
            if obj.name.startswith("Boot"): boots.append(obj)
    knees.append(knee)
cloak=objects["Shoulder cloak"]
original=cloak.data.materials[0]
teal=art.material("Deep teal cloak",(.09,.30,.29))
lining=art.box("Reinforced shoulder",(.26,-.005,1.70),(.43,.52,.12),hide,.045,body)
# Punch extension, kick chamber, kick extension, torso rotation, lean and stride.
idle=(0,0,0,-8,0,5)
attack=[idle,(-.06,0,0,-14,3,14),(-.12,0,0,-22,4,-16),(-.04,0,0,-16,0,22),
        (.51,0,0,3,-7,28),(1,0,0,23,-12,33),(.93,0,0,19,-10,28),(.47,0,0,4,-4,-13),(.12,0,0,-4,0,10),idle]
kick=[idle,(0,.11,0,-15,0,15),(0,.40,0,-20,3,-12),(0,.88,.05,-26,5,4),
      (0,1,.55,-24,9,0),(0,1,1,-18,12,0),(0,.98,.54,-22,8,0),idle]
guard=[idle,(-.01,0,0,-9,2,10),(-.02,0,0,-14,3,13),(-.03,0,0,-17,4,15),(-.03,0,0,-18,9,16),(-.01,0,0,-11,3,7),idle]
clips={"Attack":attack,"Kick":kick,"Guard":guard,"Hit":[idle,(0,0,0,18,17,-10),idle],"Fall":[idle]*6,
       "Signal":[idle],"Walk":[idle]*6}
def key(obj,f):
    for p in ("location","rotation_euler","scale"):obj.keyframe_insert(data_path=p,frame=f)

frame=0
starts={}
for clip,poses in clips.items():
    starts[clip]=frame+1
    for i,(reach,chamber,extension,twist,lean,stride) in enumerate(poses):
        frame+=1
        fall=i*16 if clip=="Fall" else 0
        step=math.cos(i*math.tau/6) if clip=="Walk" else 0
        body.rotation_euler=(0,rad(lean+fall),rad(twist))
        body.location=(-.004*fall,0,.045*abs(step)-abs(stride)*.001)
        head.rotation_euler=(0,rad(-lean*.48),rad(-twist*.58-16))
        for upper,lower,hand,side in arms:
            block=math.sin(i*math.pi/6) if clip=="Guard" else 0
            target=Vector((side*(.27-.10*block),-.45+.04*step*side,1.57+.08*side+.23*block))
            if side==1: target+=reach*Vector((-.97,-.50,-.06))
            else: target+=reach*Vector((.24,-.19,.24))
            if clip=="Signal" and side==1:target=Vector((.34,-.20,2.33))
            start=upper.location.copy()
            delta=target-start
            axis=delta.normalized()
            pole=Vector((side*.7,.06,-.88))
            bend=(pole-axis*axis.dot(pole)).normalized()
            joint=(start+target)/2+bend*math.sqrt(max(.004,.46**2-delta.length_squared/4))
            for bone,a,b,length in ((upper,start,joint,.38),(lower,joint,target,.32)):
                bone.location=a
                bone.rotation_euler=Vector((0,0,-1)).rotation_difference((b-a).normalized()).to_euler()
                bone.scale=(1,1,(b-a).length/length)
                key(bone,frame)
            hand.location=target
            hand.rotation_euler=(0,rad(-reach*60),rad(twist))
            key(hand,frame)
        for n,(hip,knee) in enumerate(zip(hips,knees)):
            sign=1 if n else -1
            spread = 9 + stride*.53 if clip not in ("Walk","Fall") else 0
            hip.rotation_euler=(rad((step*28+spread*.70)*sign),rad(-spread*sign),0)
            knee.rotation_euler=(0,0,0)
            if n==0 and chamber:
                hip.rotation_euler=(rad(-39*chamber),rad(106*chamber),0)
                knee.rotation_euler=(0,rad(-91*chamber*(1-extension)),0)
            key(hip,frame);key(knee,frame)
        key(body,frame);key(head,frame)
scene.frame_end=frame
scene.render.resolution_x=scene.render.resolution_y=224
scene.display.render_aa="8"
scene.camera.data.ortho_scale=3.58
marks=[]
for v in range(4):
    cuff,reinforced=bool(v&1),bool(v&2)
    prefix=("HideBracer" if cuff else "LinenWrap")+("Cloak" if reinforced else "")
    for pieces,visible in ((wraps,not cuff),(bracers,cuff),([lining],reinforced)):
        for obj in pieces:obj.hide_render=obj.hide_viewport=not visible
    cloak.data.materials[0]=teal if reinforced else original
    scene.frame_set(1)
    if v:
        for i in range(6): art.render(scene,f"{prefix}Walk_{i:02}",starts["Walk"]+i)
    if "--board-upgrades-only" in sys.argv: continue
    if not v:
        bpy.context.preferences.filepaths.save_version=0
        art.save("ProdigalBrawler")
        art.render(scene,"BoardProdigalSonIdle",1)
        for i in range(6): art.render(scene,f"BoardProdigalSonWalk_{i:02}",starts["Walk"]+i)
        # Map resurrection also uses the campaign's four board fall frames.
        for i,pose in enumerate((0,2,4,5)): art.render(scene,f"BoardProdigalSonFall_{i:02}",starts["Fall"]+pose)
        camera=scene.camera
        art.camera(scene,(3.1,-8.8,2.85),(0,0,1.65),2.12)
        scene.render.resolution_x=scene.render.resolution_y=384
        art.render(scene,"ProdigalSonPortrait",1)
        scene.camera=camera
        scene.render.resolution_x=scene.render.resolution_y=224
    for clip,poses in clips.items():
        if clip=="Walk":continue
        for i in range(len(poses)):
            art.render(scene,f"{prefix}{clip}_{i:02}",starts[clip]+i)
            if (clip,i) in (("Attack",5),("Kick",5)):
                point=(arms[0][2].matrix_world @ Vector((-.09,-.04,0)) if clip=="Attack"
                       else boots[0].matrix_world @ Vector((0,-.20,0)))
                pos=world_to_camera_view(scene,scene.camera,point)
                assert 0<pos.x<1 and 0<pos.y<1
                marks.append(dict(clip=prefix+clip,x=pos.x,y=pos.y))
if "--board-upgrades-only" not in sys.argv:
    (art.UNITY/"BrawlerContacts.json").write_text(json.dumps({"attacks":marks},indent=2)+"\n")
