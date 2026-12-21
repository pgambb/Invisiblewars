"""Bake the Minister's hinged Bible, reading face and pointing-hand cast."""
import json
import math
import sys
from pathlib import Path
import bpy
from mathutils import Vector, Matrix
from bpy_extras.object_utils import world_to_camera_view

here = Path(__file__).resolve().parent
sys.path.insert(0, str(here))
import generate_prototype_art as art

bpy.ops.wm.open_mainfile(filepath=str(here/"Minister.blend"))
scene = bpy.context.scene
scene.frame_set(1)
objects = bpy.data.objects
body = objects["Fighter root"]
head = objects["Head"]
for part in [body,*body.children_recursive]:
    part.animation_data_clear()

def pivot(name,parent):
    obj = art.pivot(name,(0,0,0))
    obj.parent = parent
    return obj

arms = []
for label in ("Weapon shoulder","Guard shoulder"):
    shoulder = objects[label]
    for part in list(shoulder.children):
        if part.name.startswith(("Bible pages","Bound leather","Spine clasp")):
            part.hide_render = part.hide_viewport = True
    elbow = pivot(label+" elbow",body)
    sleeve = next(o for o in shoulder.children if o.name.startswith("Gauntlet"))
    sleeve.parent = elbow
    sleeve.location = (0,0,-.15)
    hand = next(o for o in shoulder.children if o.name.startswith("Glove"))
    hand.parent = body
    arms.append((shoulder,elbow,hand))

ink = art.material("Printed ink",(.085,.039,.021))
brass = art.material("Gilt edges",(.78,.48,.11))
paper = art.material("Ivory leaves",(.96,.83,.57))
leather = art.material("Oxblood leather",(.28,.045,.031))
green = art.material("Forest leather",(.026,.17,.125))
cream = art.material("Ivory vestment",(.88,.78,.58))
skin = art.material("Warm skin",(.53,.28,.15))
lips = art.box("Speaking mouth",(0,-.235,.066),(.14,.043,.068),ink,.014,head)
chin = objects["Weathered beard"]
finger = art.box("Extended index finger",(-.136,-.04,.027),(.27,.072,.071),skin,.025,arms[1][2])
book = pivot("Bible hand socket",body)
assembly = pivot("Bible spine",book)
def orient_book(opened,frame):
    # The negative-X leaf faces the camera. Apply one half turn to the
    # common parent of both leaves in the current front-cover plane.
    front=leaves[0]
    basis=front.rotation_euler.to_matrix()
    normal=basis @ Vector((0,0,-1))
    center=front.location+basis @ Vector((-.17,0,-.018))
    # With the leaves spread, keep the binding over the supporting palm.
    center*=1-opened
    turn=Matrix.Rotation(math.pi,3,normal)
    assembly.rotation_mode='QUATERNION'
    assembly.rotation_quaternion=(0,*normal)
    # Seat the newly reversed binding on top of the fixed palm as it opens.
    seat=opened*(2-opened)*(.82+.35*(1-opened))
    assembly.location=center-turn@center+Vector((.077,-.055,.135))*seat
    for path in ('rotation_quaternion','location'):
        assembly.keyframe_insert(data_path=path,frame=frame)

leaves, covers, gilding = [],[],[]
for side in (-1,1):
    leaf = pivot("Hinged cover",assembly)
    leaf.location.x = side*.035
    leaves.append(leaf)
    covers.append(art.box("Leather cover",(side*.17,0,-.018),(.35,.49,.045),leather,.015,leaf))
    art.box("Page block",(side*.17,0,.012),(.322,.449,.036),paper,.009,leaf)
    for row in range(4):
        art.box("Passage",(side*.17,.12-row*.080,.032),(.245 if row!=3 else .18,.014,.006),ink,.002,leaf)
    for y in (-.17,.17):
        gilding.append(art.box("Gilt cover corner",(side*.29,y,-.045),(.085,.085,.015),brass,.009,leaf))
    art.box("Embossed cross",(side*.17,0,-.045),(.041,.20,.011),brass,.006,leaf)
    art.box("Crossbar",(side*.17,.035,-.046),(.14,.043,.011),brass,.006,leaf)
mantles=[o for o in body.children if o.name.startswith(("Long stole","Woven mantle"))]
original=[o.data.materials[0] for o in mantles]
# Lift, opening angle, pointing extension, mouth opening and head inclination.
idle=(0,0,0,0,0)
cast=[idle,(.42,0,0,0,4),(.91,.13,.03,0,9),(1,.64,.15,.34,13),
      (1,1,.42,.93,14),(1,1,.75,.12,10),(1,1,1,.82,6),
      (1,1,1,.20,5),(1,1,1,.95,4),(1,1,1,.18,2),
      (.97,1,.98,.65,1),(.89,.86,.64,.08,5),(.55,.34,.21,0,4),idle]
guard=[idle,(.2,0,.03,0,2),(.48,0,.05,0,5),(.67,0,.10,0,8),(.52,0,.08,0,9),(.25,0,.03,0,4),idle]
clips={"Attack":cast,"Guard":guard,"Hit":[idle,(.31,0,.11,0,-12),idle],"Fall":[idle]*6}
def key(o,frame):
    for prop in ("location","rotation_euler","scale"):
        o.keyframe_insert(data_path=prop,frame=frame)
rad=math.radians
frame=0
for clip,poses in clips.items():
    for i,(lift,opened,point,speech,nod) in enumerate(poses):
        frame+=1
        fall=16*i if clip=="Fall" else 0
        body.rotation_euler=(0,rad(fall-3*point),rad(-5*point))
        body.location=(-.003*fall,0,0)
        head.rotation_euler=(rad(nod),0,rad(12*lift-21*point))
        chin.location.z=-.035*speech
        lips.scale.z=.17+speech
        book.location=(.31+.12*lift,-.39-.14*lift,1.05+.53*lift)
        book.rotation_euler=(rad(15+13*opened),rad(-12+9*lift),rad(61-54*opened))
        for side,leaf in zip((-1,1),leaves):
            leaf.rotation_euler.y=rad(-side*(86-72*opened))
            key(leaf,frame)
        orient_book(opened,frame)
        book_hand=book.location+Vector((.016,.042,-.025))
        pointing_hand=Vector((-.28-.54*point,-.32-.16*point,1.09+.50*point))
        for n,(shoulder,elbow,hand) in enumerate(arms):
            target=pointing_hand if n else book_hand
            start=shoulder.location.copy()
            delta=target-start
            axis=delta.normalized()
            pole=Vector((-.75 if n else .75,.18,-.5))
            bend=(pole-axis*axis.dot(pole)).normalized()
            joint=(start+target)/2+bend*math.sqrt(max(.003,.46**2-delta.length_squared/4))
            for bone,a,b,length in ((shoulder,start,joint,.31),(elbow,joint,target,.29)):
                bone.location=a
                bone.rotation_euler=Vector((0,0,-1)).rotation_difference((b-a).normalized()).to_euler()
                bone.scale=(1,1,(b-a).length/length)
                key(bone,frame)
            hand.location=target
            hand.rotation_euler=(0,rad(-75*(1-point)) if n else 0,0)
            key(hand,frame)
        finger.scale.x=.36+.64*point
        finger.location.x=-.045-.091*point
        for o in (finger,body,head,book,lips,chin): key(o,frame)
# The board walk carries the same closed Bible as the combat idle.
walk_start=frame+1
for hip in (objects["Hip"],objects["Hip.001"]):
    hip.rotation_euler=(0,0,0)
    key(hip,1)
    key(hip,frame)
for i in range(6):
    walk_frame=walk_start+i
    scene.frame_set(1)
    for o in (body,head,book,lips,chin,finger,*leaves,*(part for arm in arms for part in arm)):
        key(o,walk_frame)
    orient_book(0,walk_frame)
    phase=i*math.tau/6
    body.location.z=.05*abs(math.sin(phase))
    key(body,walk_frame)
    for n,hip in enumerate((objects["Hip"],objects["Hip.001"])):
        hip.rotation_euler.x=rad(26*math.cos(phase)*(1 if n else -1))
        key(hip,walk_frame)
scene.frame_end=walk_start+5
scene.render.resolution_x=scene.render.resolution_y=256
scene.render.resolution_percentage=100
scene.camera.data.ortho_scale=3.18
scene.display.render_aa="8"
marks=[]
for v in range(4):
    bound,robed=bool(v&1),bool(v&2)
    prefix=("GiltBible" if bound else "LeatherBible")+("Vestment" if robed else "")
    for o in covers:o.data.materials[0]=green if bound else leather
    for o in gilding:o.hide_render=o.hide_viewport=not bound
    for o,mat in zip(mantles,original):o.data.materials[0]=(cream if "mantle" in o.name else green) if robed else mat
    scene.frame_set(1)
    if v==0:
        bpy.context.preferences.filepaths.save_version=0
        art.save("MinisterEquipment")
        scene.render.resolution_x=scene.render.resolution_y=112
        scene.camera.data.ortho_scale=3.30
        art.render(scene,"BoardMinisterIdle",1)
        for i in range(6): art.render(scene,f"BoardMinisterWalk_{i:02}",walk_start+i)
        scene.render.resolution_x=scene.render.resolution_y=256
        scene.camera.data.ortho_scale=3.18
    frame=0
    for clip,poses in clips.items():
        for i in range(len(poses)):
            frame+=1
            art.render(scene,f"{prefix}{clip}_{i:02}",frame)
            if clip=="Attack":
                tip=finger.matrix_world @ Vector((-.135,0,0))
                pos=world_to_camera_view(scene,scene.camera,tip)
                assert 0<pos.x<1 and 0<pos.y<1
                marks.append(dict(clip=prefix+"Finger"+str(i),x=pos.x,y=pos.y))
(art.UNITY/"MinisterContacts.json").write_text(json.dumps({"attacks":marks},indent=2)+"\n")

# A soft radial sprite is stretched for the corona and a second profile for the ray.
for name,beam in (("MinisterRadiance",False),("MinisterRay",True)):
    size=64
    pixels=[]
    for y in range(size):
        for x in range(size):
            u,v=(2*(x+.5)/size-1),(2*(y+.5)/size-1)
            distance=abs(v) if beam else math.hypot(u,v)
            alpha=max(0,1-distance)**1.8
            if beam: alpha*=min(1,(1-abs(u))*24)
            pixels.extend((1,1,1,alpha))
    img=bpy.data.images.new(name,size,size,alpha=True)
    img.pixels=pixels
    img.filepath_raw=str(art.UNITY/(name+".png"))
    img.file_format='PNG'
    img.save()
