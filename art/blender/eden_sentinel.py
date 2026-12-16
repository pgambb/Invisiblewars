"""Build and render the Eden sentinel, including its levitation warning, in Blender."""
from pathlib import Path
from math import cos, sin, pi, radians
import shutil
import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
ART = HERE.parents[1] / "Invisible Wars/Assets/Content/Resources/PrototypeArt"
source = (HERE / "grove_spirit.py").read_text()
exec(source[source.index("def scene_setup"):source.index("def high_place")])
scene = scene_setup((0, 0, 1.63), (5.6, -5.0, 3.05), 3.89)
scene.render.engine = "BLENDER_WORKBENCH"
shade = scene.display.shading
shade.light, shade.color_type = "STUDIO", "MATERIAL"
shade.show_shadows = True
shade.show_specular_highlight = True
scene.render.resolution_percentage = 100

skin = mat("Warm umber skin", (.66,.407,.257))
lip = mat("Lips", (.34,.145,.094))
hair = mat("Dark chestnut", (.115,.058,.032))
lock = mat("Copper hair", (.206,.095,.043))
gold = mat("Antique gold", (.69,.38,.115))
iron = mat("Patinated bronze", (.16,.224,.20))
cloth = mat("Deep pine linen", (.042,.13,.115))
ivory = mat("Ivory linen", (.77,.68,.51))
steel = mat("Pale steel", (.65,.73,.73))
shadow = mat("Wing shadow", (.071,.103,.119))
slate = mat("Flight feathers", (.22,.31,.32))
pearl = mat("Silver coverts", (.47,.52,.46))
rock = mat("Broken bedrock", (.32,.24,.145))
root = joint("Body", (0,0,0))
def smooth(name,loc,scale,m,parent=root):
    obj=oval(name,loc,scale,m,parent)
    for poly in obj.data.polygons: poly.use_smooth=True
    return obj

def rings(name, sections, material, parent=root, sides=14):
    verts=[(x+rx*cos(2*pi*i/sides),y+ry*sin(2*pi*i/sides),z)
           for x,y,z,rx,ry in sections for i in range(sides)]
    faces=[tuple(reversed(range(sides)))]
    for j in range(len(sections)-1):
        for i in range(sides):
            a=j*sides+i; b=j*sides+(i+1)%sides
            faces.append((a,b,b+sides,a+sides))
    faces.append(tuple(range(len(verts)-sides,len(verts))))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces);mesh.update()
    o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o)
    o.parent=parent;o.data.materials.append(material)
    for p in mesh.polygons:p.use_smooth=True
    return o

rings("Torso",[(0,0,1.22,.25,.18),(0,0,1.59,.28,.19),(0,0,1.99,.42,.235),(0,0,2.21,.54,.24),(0,0,2.30,.37,.20)],skin)
rings("Split battle tunic",[(0,0,.86,.40,.29),(0,0,1.30,.32,.21),(0,0,1.54,.30,.20)],cloth)
rings("Golden girdle",[(0,0,1.43,.32,.22),(0,0,1.53,.31,.22)],gold)
rod("Neck",(0,0,2.18),(0,0,2.51),.155,.13,skin,root)
rings("Sculpted face",[(0,-.075,2.42,.081,.10),(0,-.065,2.50,.157,.15),(0,-.03,2.63,.203,.185),(0,-.018,2.77,.211,.186),(0,0,2.90,.165,.157)],skin)
smooth("Bridge and tip",(0,-.218,2.65),(.037,.054,.071),skin)
smooth("Mouth",(0,-.207,2.555),(.073,.017,.014),lip)
smooth("Swept crown",(0,.007,2.835),(.224,.205,.131),hair)
# A diagonal baldric and ivory apron break up the torso at token scale.
rod("Leather baldric",(-.35,-.163,2.24),(.21,-.218,1.53),.074,.081,hair,root,8)
rings("Ivory apron",[(0,-.244,.84,.121,.021),(0,-.246,1.02,.192,.028),(0,-.211,1.44,.152,.031)],ivory)
smooth("Sun buckle",(0,-.227,1.50),(.101,.039,.076),gold)
for k in range(7):
    a=(k-3)*.32
    o=smooth("Waved forelock",(.162*sin(a),-.12*cos(a),2.843+.024*cos(a)),(.082,.101,.077),lock if k%3==0 else hair)
    o.rotation_euler.y=.46
arms=[];wings=[]
for side in (-1,1):
    smooth("Eye",(side*.091,-.197,2.706),(.052,.019,.021),ivory)
    smooth("Iris",(side*.087,-.214,2.706),(.017,.008,.019),iron)
    rod("Brow",(side*.04,-.212,2.737),(side*.158,-.168,2.752),.020,.012,hair,root)
    smooth("Ear",(side*.201,0,2.66),(.039,.051,.074),skin)
    smooth("Cheek plane",(side*.113,-.152,2.635),(.077,.046,.048),skin)
    for j in range(5):
        o=smooth("Swept temple lock",(side*(.172+.025*sin(j)),.02+j*.032,2.69-j*.023),(.068,.067,.19+j*.018),hair if j%2 else lock)
        o.rotation_euler.x=-.28
    smooth("Pectoral",(side*.193,-.158,2.125),(.250,.079,.138),skin)
    for j in range(2):
        smooth("Abdomen",(side*.095,-.151,1.68+j*.14),(.127,.055,.097),skin)
    legx=side*.205
    rod("Thigh",(legx,0,1.17),(side*.24,side*.09,.63),.16,.128,skin,root,14)
    rod("Greave",(side*.24,side*.09,.65),(side*.265,side*.10,.155),.155,.099,iron,root,12)
    smooth("Sandal",(side*.265,side*.10-.085,.112),(.145,.218,.095),hair)
    arm=joint("Sword shoulder" if side==1 else "Casting shoulder",(side*.435,-.008,2.175),root);arms.append(arm)
    smooth("Deltoid",(side*.023,.005,-.03),(.191,.16,.17),skin,arm)
    smooth("Biceps",(side*.072,-.018,-.232),(.141,.142,.207),skin,arm)
    rod("Bracer",(side*.105,-.014,-.38),(side*.105,-.238,-.59),.122,.087,iron,arm,12)
    smooth("Palm",(side*.105,-.25,-.61),(.089,.101,.12),skin,arm)
    for digit in range(4):
        smooth("Knuckle",(side*(.14+.008*sin(digit)),-.30+.029*digit,-.642),(.041,.027,.056),skin,arm)
    smooth("Knee cap",(side*.24,side*.09-.085,.68),(.131,.076,.127),gold)
    if side==1:
        smooth("Pauldron rim",(side*.030,.002,.016),(.218,.188,.121),gold,arm)
        smooth("Etched shoulder plate",(side*.028,.004,.060),(.225,.184,.147),iron,arm)
    if side==1:
        hilt=joint("Straight sword axis",(.105,-.25,-.61),arm)
        hilt.rotation_euler.x=radians(-33)
        rod("Grip",(0,0,-.16),(0,0,.17),.045,.041,hair,hilt)
        smooth("Pommel",(0,0,.18),(.062,.062,.059),gold,hilt)
        rod("Quillons",(-.174,0,-.17),(.174,0,-.17),.034,.034,gold,hilt)
        rings("Diamond blade",[(0,0,-1.28,.003,.003),(0,0,-1.07,.064,.022),(0,0,-.22,.089,.032),(0,0,-.17,.081,.028)],steel,hilt,4)
    else:
        smooth("Mantle clasp",(side*.015,-.139,.02),(.112,.05,.105),gold,arm)
    wing=joint("Wing",(side*.23,.15,2.12),root);wings.append(wing)
    rod("Wing leading edge",(0,0,0),(side*.58,.32,.91),.17,.088,shadow,wing)
    for j in range(6):
        f=j/5
        covert=smooth("Layered scapular",(side*(.12+.47*f),.035+.20*f,.04+.63*f),(.145,.081,.26),pearl if j%3==1 else slate,wing)
        covert.rotation_euler.y=side*(-.33)
    for row in range(3):
        for j in range(9-row):
            f=j/(8-row)
            start=Vector((side*(.04+.54*f),.08+f*.24,.09+.80*f))
            end=start+Vector((side*(.38+.20*f)*(1-row*.23),.19+f*.16,-(1.29-.36*f)*(1-row*.25)))
            o=rings("Ridged feather",[(0,0,0,.015,.013),(0,0,.24,.102,.040),(0,0,.54,.122,.043),(0,0,.81,.071,.021),(0,0,1,.004,.003)],[slate,pearl,iron][row],wing,8)
            o.location=start+Vector((0,-row*.088,0));o.rotation_euler=(end-start).to_track_quat('Z','Y').to_euler()
            o.scale.z=(end-start).length
rocks=[]
for i,(x,y) in enumerate([(-.70,-.48),(.22,-.87),(.73,-.48),(-.36,-.89),(.56,-.94)]):
    rocks.append(oval("Levitating shard",(x,y,.10),(.12+i*.01,.10,.14+i*.014),rock))
for o in rocks:o.hide_render=True
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(HERE/"crossing/EarthSentinel.blend"),compress=True)
for clip,count in [("Swing",6),("Hit",3),("Fall",6),("Flight",8),("Lift",8)]:
    for i in range(count):
        t=i/(count-1)
        root.rotation_euler=(0,0,0);root.location.z=0
        arms[0].rotation_euler.x=0;arms[1].rotation_euler.x=0
        if clip=="Swing":arms[1].rotation_euler.x=radians([0,-90,-145,-67,-18,0][i])
        if clip=="Hit":root.rotation_euler.x=-.24*sin(pi*t)
        if clip=="Fall":root.rotation_euler.y=1.26*t;root.location.z=-.42*t
        if clip=="Lift":
            arms[0].rotation_euler.x=-radians([10,28,54,80,98,133,152,75][i])
            arms[1].rotation_euler.x=-.16*sin(pi*t)
        for side,w in zip((-1,1),wings):
            w.rotation_euler.y=side*(.45*cos(2*pi*i/count) if clip=="Flight" else .08*sin(pi*t))
        for j,o in enumerate(rocks):
            o.hide_render=clip!="Lift"
            o.location.z=.09+(.9+j*.13)*min(1,t*2.4)+max(0,t-.5)**2*18
            o.rotation_euler=(t*(2+j),j+t,0)
        render(scene,f"EarthSentinel{clip}_{i:02}")
shutil.copyfile(ART/"EarthSentinelSwing_00.png",ART/"EarthSentinel.png")
