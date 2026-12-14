"""Build the Egyptian soldiers and render the Exodus cast in the board art style.
Run Blender in background mode with --python art/blender/exodus_cast.py.
"""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import generate_prototype_art as art
from character_pilot import plate

STORY = art.UNITY.parent / "Story"


def open_actor(source):
    bpy.ops.wm.open_mainfile(filepath=str(HERE / (source + ".blend")))
    bpy.context.preferences.filepaths.save_version = 0
    scene = bpy.context.scene
    scene.frame_set(1)
    scene.render.resolution_x = scene.render.resolution_y = 256
    scene.display.render_aa = "5"
    return scene


def shade(name, rgb):
    mat = bpy.data.materials.get(name)
    if mat:
        mat.diffuse_color = (*rgb, 1)


def omit(*names):
    for part in bpy.context.scene.objects:
        if part.name.split(".")[0] in names:
            part.hide_render = True
            part.hide_viewport = True


def panel(name, outline, y, depth, material, parent):
    return plate(name, [(x, y, z) for x, z in outline], depth, material, parent)


def reed(name, start, end, radius, mat, parent=None):
    part = art.disk(name, (0, 0, 0), (0, 0, 1), radius, 1, mat, parent, 10)
    art.position_segment(part, start, end)
    return part


def frame_camera(scene, target, size, direction=(6, -7, 2.1)):
    cam = scene.camera
    cam.location = Vector(target) + Vector(direction)
    cam.rotation_euler = (-Vector(direction)).to_track_quat("-Z", "Y").to_euler()
    cam.data.ortho_scale = size


def courses(name, rings, material, parent, sides=12):
    """Build a faceted surface from elliptical sections (height, width, depth, y)."""
    verts = []
    for z, rx, ry, cy in rings:
        for i in range(sides):
            angle = math.tau * i / sides
            verts.append((rx * math.cos(angle), cy + ry * math.sin(angle), z))
    faces = [tuple(reversed(range(sides)))]
    for row in range(len(rings) - 1):
        first = row * sides
        for i in range(sides):
            j = (i + 1) % sides
            faces.append((first+i, first+j, first+sides+j, first+sides+i))
    faces.append(tuple(range(len(verts)-sides, len(verts))))
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.parent = parent
    mesh.materials.append(material)
    return obj


def soldier_mesh(role):
    scene = art.clear_scene()
    scene.view_settings.view_transform = "Standard"
    scene.render.resolution_x = scene.render.resolution_y = 256
    scene.display.render_aa = "5"
    scene.display.shading.show_object_outline = True
    scene.display.shading.object_outline_color = (.10,.065,.045)
    scene.display.shading.show_cavity = False
    art.camera(scene, (6,-7,3.4), (0,0,1.24), 3.52)
    root = art.pivot("Fighter root",(0,0,0))

    linen = art.material("Sun bleached linen",(.94,.84,.64))
    lapis = art.material("Blue faience",(.018,.14,.35))
    teal = art.material("Turquoise beads",(.035,.54,.58))
    gold = art.material("Polished electrum",(.95,.58,.13))
    red = art.material("Madder red",(.63,.085,.035))
    leather = art.material("Oiled leather",(.17,.077,.033))
    hair = art.material("Kohl and hair",(.032,.025,.025))
    wood = art.material("Tamarisk",(.45,.22,.073))
    skin = art.material("Skin", {"Guard":(.53,.26,.13),"Archer":(.41,.18,.085),
                                 "Commander":(.60,.30,.14),"Chariot":(.49,.235,.113)}[role])
    def joint(name, pos):
        obj = art.pivot(name,pos)
        obj.parent = root
        return obj

    courses("Chest and waist",[(.86,.23,.17,0),(1.16,.26,.18,0),(1.51,.385,.215,0),
                              (1.66,.375,.19,.012),(1.71,.16,.13,0)],skin,root)
    courses("Neck",[(1.62,.13,.13,0),(1.83,.115,.12,-.01)],skin,root)
    for side in (-1,1):
        y = .065*side
        reed("Calf",(side*.16,y,.78),(side*.19,y-.04,.14),.091,skin,root)
        art.box("Sandal sole",(side*.19,y-.103,.091),(.20,.38,.074),leather,.03,root)
        art.box("Foot",(side*.19,y-.115,.143),(.177,.315,.09),skin,.032,root)
        art.box("Sandal strap",(side*.19,y-.11,.182),(.18,.056,.030),leather,.008,root)

    courses("Wrapped linen kilt",[(.64,.395,.25,-.015),(.76,.366,.243,0),
                                (1.05,.284,.198,0),(1.11,.263,.19,0)],linen,root)
    sash = lapis if role == "Commander" else red if role in ("Archer","Chariot") else leather
    courses("Woven sash",[(1.015,.293,.208,0),(1.11,.274,.202,0)],sash,root)
    apron = [(-.16,1.04),(.14,1.04),(.255,.59),(0,.47),(-.24,.59)]
    panel("Pleated apron",apron,-.27,.12,linen,root)
    for i in range(-2,3):
        x = i*.051
        reed("Woven fold",(x,-.279,1.00),(x*1.65,-.279,.58+abs(i)*.015),.009,gold if role=="Commander" else wood,root)

    head = joint("Head",(0,-.012,1.72))
    courses("Face",[(0,.123,.117,-.026),(.075,.167,.155,-.03),(.25,.201,.172,0),
                    (.39,.190,.164,.018),(.45,.122,.121,.018)],skin,head)
    art.box("Nose",(0,-.178,.18),(.071,.10,.095),skin,.022,head)
    for side in (-1,1):
        art.box("Kohl eye",(side*.087,-.159,.245),(.083,.03,.026),hair,.006,head)
        art.box("Ear",(side*.194,.0,.186),(.05,.083,.093),skin,.016,head)
    if role=="Commander":
        courses("High blue battle crown",[(.275,.21,.184,.02),(.38,.231,.208,.03),
                (.56,.216,.196,.065),(.70,.145,.153,.08),(.74,.076,.085,.079)],lapis,head)
        courses("Gold brow band",[(.285,.217,.194,.02),(.326,.222,.196,.02)],gold,head)
        panel("Cobra crest",[(-.028,.31),(-.071,.48),(-.043,.54),(.04,.54),(.072,.48),(.029,.31)],-.188,.05,gold,head)
        for z,rx,ry,cy,mat in ((1.69,.17,.15,0,gold),(1.65,.23,.175,0,teal),
                             (1.60,.31,.203,-.004,lapis),(1.54,.36,.226,0,gold)):
            courses("Broad beaded collar",[(z,rx,ry,cy),(z+.053,rx*.88,ry*.91,cy)],mat,root)
    elif role=="Guard":
        courses("Linen cap",[(.28,.204,.182,0),(.39,.21,.177,.016),(.46,.152,.14,.018)],linen,head)
        courses("Headcloth binding",[(.275,.207,.185,0),(.31,.212,.185,0)],lapis,head)
        for side in (-1,1):
            panel("Headcloth end",[(side*x,z) for x,z in ((.15,.34),(.218,.34),(.285,-.14),(.178,-.12))],-.045,.18,linen,head)
    else:
        courses("Close cropped wig",[(.25,.205,.179,.013),(.36,.214,.187,.019),
                               (.46,.15,.144,.018),(.48,.085,.081,.01)],hair,head)
        courses("Dyed headband",[(.27,.212,.19,0),(.306,.214,.19,0)],teal if role=="Chariot" else red,head)
        panel("Tied ribbon",[(.15,.32),(.215,.30),(.318,.02),(.273,-.05)],.10,.045,sash,head)
    near = joint("Weapon arm",(.33,0,1.58))
    far = joint("Off arm",(-.33,0,1.58))
    for i,arm in enumerate((near,far)):
        sign=1 if i==0 else -1
        elbow=(sign*.07,-.10,-.26)
        hand=(sign*.10,-.33,-.35)
        reed("Upper arm",(0,0,0),elbow,.107,skin,arm)
        reed("Forearm",elbow,hand,.082,skin,arm)
        reed("Wrist cuff",(hand[0],-.282,-.33),hand,.088,gold if role=="Commander" else leather,arm)
        art.box("Hand",hand,(.145,.15,.143),skin,.035,arm)
    if role=="Guard":
        reed("Long spear haft",(.10,-.03,-.95),(.10,-.97,.66),.035,wood,near)
        art.disk("Bronze spearhead",(.10,-1.01,.73),(0,-.5,.866),.075,.14,gold,near,4)
        reed("Tip",(.10,-1.04,.78),(.10,-1.11,.90),.021,gold,near)
        shield=[(-.33,-.92),(.27,-.92),(.29,-.32),(.22,-.15),(.08,-.045),(-.10,-.045),(-.27,-.15),(-.34,-.34)]
        panel("Round topped hide shield",shield,-.46,.095,leather,far)
        panel("Ochre hide face",[(x*.90,-.48+(z+.48)*.92) for x,z in shield],-.481,.055,wood,far)
        art.disk("Bronze shield boss",(-.02,-.50,-.43),(0,1,0),.079,.046,gold,far)
    elif role=="Archer":
        bow = art.pivot("Bow grip",(.10,-.33,-.35))
        bow.parent = near
        bow.rotation_euler.z = math.radians(-26)
        pts=[(-.05,-.03,-.73),(-.16,-.14,-.58),(-.26,-.17,-.31),(0,0,0),
             (-.26,-.17,.32),(-.17,-.15,.59),(-.05,-.03,.76)]
        for a,b in zip(pts,pts[1:]):
            reed("Composite bow limb",a,b,.042,wood,bow)
        draw=(.19,.12,0)
        reed("Lower bowstring",pts[0],draw,.011,linen,bow)
        reed("Upper bowstring",draw,pts[-1],.011,linen,bow)
        reed("Nocked arrow",draw,(-.56,-.88,0),.017,wood,bow)
        reed("Quiver",(-.20,.18,1.08),(.27,.20,1.70),.113,leather,root)
        for i in range(3):
            reed("Fletched shaft",(.22+.049*i,.20,1.60),(.32+.056*i,.20,1.87),.021,linen,root)
    elif role=="Commander":
        panel("Bronze khopesh",[(.044,-.42),(.14,-.42),(.14,-.70),(.40,-.85),(.47,-1.03),
            (.44,-1.24),(.32,-1.38),(.34,-1.12),(.27,-.98),(.042,-.84)],-.36,.075,gold,near)
        reed("Bound hilt",(.095,-.33,-.19),(.095,-.33,-.48),.047,leather,near)
        panel("Commander's sash",[(.24,1.67),(.34,1.61),(-.20,1.10),(-.29,1.13)],-.224,.05,lapis,root)
    else:
        reed("Driver's switch",(.10,-.32,-.37),(.17,-.66,.35),.025,wood,near)

    for frame,tilt in enumerate((0,10,23,-26,-12,0),1):
        for arm,ratio in ((near,1),(far,-.42)):
            arm.rotation_euler.x=math.radians(tilt*ratio - (29 if role=="Archer" else 0))
            arm.keyframe_insert(data_path="rotation_euler",frame=frame)
        root.rotation_euler.z=math.radians(tilt*.45)
        root.keyframe_insert(data_path="rotation_euler",frame=frame)
    for frame,tilt in [(31,0),(32,14),(33,34),(34,60),(35,81),(41,14),(42,7),(43,0)]:
        fall = math.sin(math.radians(tilt)) if frame < 40 else 0.0
        root.location = (-.68 * fall, 0, .36 * fall)
        root.keyframe_insert(data_path="location",frame=frame)
        root.rotation_euler=(0, math.radians(tilt), 0)
        root.keyframe_insert(data_path="rotation_euler",frame=frame)
    scene.frame_set(1)
    return scene


def cart(scene):
    driver = bpy.data.objects["Fighter root"]
    carriage = art.pivot("Chariot", (0,0,0))
    driver.parent = carriage
    carriage.location.z = .44
    wood = art.material("Acacia", (.40,.20,.085))
    brass = art.material("Bronze bands", (.72,.41,.12))
    hide = art.material("Chestnut", (.36,.15,.07))
    dark = art.material("Mane and harness", (.085,.045,.035))
    art.box("Car floor",(0,0,.07),(1.20,.95,.12),wood,.05,carriage)
    art.box("Car front",(0,-.46,.42),(1.20,.10,.72),brass,.09,carriage)
    enamel=art.material("Chariot faience",(.025,.31,.38))
    red=art.material("Chariot red ochre",(.65,.09,.033))
    art.box("Painted front rail",(0,-.52,.72),(1.23,.06,.13),enamel,.035,carriage)
    wheels=[]
    for side in (-1,1):
        art.box("Side rail",(side*.57,0,.40),(.09,.96,.65),wood,.06,carriage)
        art.box("Painted side rail",(side*.608,0,.68),(.047,.95,.11),enamel,.015,carriage)
        for j in range(3):
            yy=-.28+j*.27
            reed("Lattice inlay",(side*.627,yy-.10,.48),(side*.627,yy,.58),.025,brass,carriage)
            reed("Lattice inlay",(side*.627,yy,.58),(side*.627,yy+.10,.48),.025,brass,carriage)
        hub = art.pivot("Wheel hub",(side*.69,.09,.055))
        hub.parent=carriage
        wheels.append(hub)
        for i in range(12):
            a,b=i*math.tau/12,(i+1)*math.tau/12
            end=(0,.47*math.cos(a),.47*math.sin(a))
            reed("Wheel rim",end,(0,.47*math.cos(b),.47*math.sin(b)),.052,brass,hub)
            if i%2==0: reed("Spoke",(0,0,0),end,.035,wood,hub)
        reed("Shaft",(side*.45,-.4,.28),(side*.45,-2.20,.63),.052,wood,carriage)
    horse=art.pivot("Harness horse",(0,-1.91,0))
    art.box("Barrel",(0,.06,.91),(.56,1.19,.65),hide,.15,horse)
    reed("Neck",(0,-.38,1.02),(0,-.69,1.65),.215,hide,horse)
    art.box("Head",(0,-.83,1.62),(.34,.59,.31),hide,.08,horse)
    art.box("Muzzle",(0,-1.12,1.52),(.29,.23,.23),dark,.06,horse)
    art.box("Woven breast strap",(0,-.36,.99),(.59,.105,.57),enamel,.09,horse)
    reed("Mane",(0,-.28,1.19),(0,-.58,1.72),.105,dark,horse)
    art.box("Bridle noseband",(0,-1.03,1.58),(.34,.068,.23),red,.033,horse)
    for side in (-1,1):
        reed("Cheek strap",(side*.16,-.61,1.75),(side*.16,-1.03,1.52),.025,brass,horse)
        ear=art.box("Ear",(side*.106,-.64,1.85),(.092,.15,.25),hide,.035,horse)
        ear.rotation_euler.x=-.20
        art.box("Horse eye",(side*.17,-.90,1.65),(.034,.076,.052),dark,.01,horse)
        reed("Rein",(side*.17,-.96,1.58),(side*.32,1.69,1.54),.021,dark,horse)
    reed("Tail",(0,.60,1.09),(0,.91,.48),.10,dark,horse)
    legs=[]
    for side in (-1,1):
        for y in (-.35,.43):
            joint=art.pivot("Horse leg",(side*.175,y,.74))
            joint.parent=horse
            reed("Leg",(0,0,0),(0,.06,-.65),.074,hide,joint)
            art.box("Hoof",(0,.035,-.66),(.15,.19,.13),dark,.025,joint)
            legs.append(joint)
    for i in range(6):
        for j,leg in enumerate(legs):
            leg.rotation_euler.x=.42*math.sin(math.tau*i/6 + (0 if j in (0,3) else math.pi))
            leg.keyframe_insert(data_path="rotation_euler",frame=51+i)
        for hub in wheels:
            hub.rotation_euler.x=-i*math.tau/36
            hub.keyframe_insert(data_path="rotation_euler",frame=51+i)
    frame_camera(scene,(0,-.99,1.30),4.25,(8,-4,2.7))


def soldier(role):
    scene=soldier_mesh(role)
    if role=="Chariot":
        cart(scene)
    else:
        frame_camera(scene,(0,0,1.28),3.52)
    prefix="Moses"+role
    scene.frame_set(1)
    art.save(prefix)
    art.render(scene,prefix,1,STORY)
    clips=[("Attack",1,6),("Hit",41,3),("Defeat",31,5)]
    if role=="Chariot": clips.append(("Walk",51,6))
    for action,first,count in clips:
        for i in range(count):
            art.render(scene,f"{prefix}{action}_{i:02d}",first+i)


def moses():
    scene=open_actor("Scholar")
    shade("Dyed cloth",(.43,.25,.15))
    shade("Shoulder and hem",(.80,.76,.65))
    shade("Fittings",(.41,.24,.105))
    omit("Chestplate","Chest inlay","Chest lames","Chest insignia","Chest gem")
    robe=art.material("Shepherd linen",(.64,.54,.39))
    panel("Robe",[(-.31,1.28),(.31,1.28),(.47,.19),(-.45,.18)],-.24,.45,robe,bpy.data.objects["Fighter root"])
    for name,angle in (("Guard shoulder",138),("Weapon shoulder",-142)):
        arm=bpy.data.objects[name]
        arm.animation_data_clear()
        arm.rotation_euler=(0,math.radians(angle),0)
        arm.keyframe_insert(data_path="rotation_euler",frame=1)
        arm.rotation_euler=(math.radians(-12),math.radians(angle*.12),0)
        arm.keyframe_insert(data_path="rotation_euler",frame=11)
    frame_camera(scene,(0,0,1.43),3.83)
    scene.frame_set(1)
    art.save("Moses")
    art.render(scene,"MosesRaised",1,STORY)
    art.render(scene,"MosesRest",11,STORY)


for role in ("Guard", "Archer", "Commander", "Chariot"):
    soldier(role)
if "--soldiers-only" not in sys.argv:
    moses()
    scene=open_actor("FallenAngel")
    shade("Flight feathers",(.14,.07,.19))
    shade("Ember core",(.72,.40,.88))
    frame_camera(scene,(0,0,1.28),4.65)
    art.save("MosesLucifer")
    art.render(scene,"MosesLucifer",1,STORY)
