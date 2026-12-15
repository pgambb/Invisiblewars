"""Build the Abraham high place and its masked guardian. Run in Blender background mode."""
from pathlib import Path
from math import atan2, radians, sin, cos
import random
import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
ART = HERE.parents[1] / "Invisible Wars/Assets/Content/Resources/PrototypeArt"


def scene_setup(target, camera, scale):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 8
    scene.render.film_transparent = True
    scene.render.resolution_x = scene.render.resolution_y = 512
    scene.render.resolution_percentage = 100
    for pos, power, color in [((-4,-5,7),800,(1,.82,.62)), ((3,-4,5),500,(.76,.81,1)), ((1,3,5),1000,(1,.74,.47))]:
        bpy.ops.object.light_add(type="AREA", location=pos)
        obj = bpy.context.object
        obj.data.energy, obj.data.color, obj.data.size = power, color, 4
        obj.rotation_euler = (Vector(target)-obj.location).to_track_quat("-Z","Y").to_euler()
    bpy.ops.object.camera_add(location=camera)
    scene.camera = bpy.context.object
    scene.camera.rotation_euler = (Vector(target)-scene.camera.location).to_track_quat("-Z","Y").to_euler()
    scene.camera.data.type = "ORTHO"
    scene.camera.data.ortho_scale = scale
    return scene


def mat(name, rgb, metal=0, glow=0):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*rgb,1)
    m.use_nodes = True
    shader = m.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (*rgb,1)
    shader.inputs["Metallic"].default_value = metal
    shader.inputs["Emission Color"].default_value = (*rgb,1)
    shader.inputs["Emission Strength"].default_value = glow
    return m


def joint(name, loc, parent=None):
    obj = bpy.data.objects.new(name,None)
    bpy.context.collection.objects.link(obj)
    obj.parent, obj.location = parent, loc
    return obj


def finish(name, material, parent):
    obj = bpy.context.object
    obj.name, obj.parent = name, parent
    obj.data.materials.append(material)
    return obj


def oval(name, loc, scale, material, parent=None):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,location=loc)
    obj = finish(name,material,parent)
    obj.scale = scale
    return obj


def rod(name, a, b, base, tip, material, parent=None, sides=8):
    a,b = Vector(a),Vector(b)
    bpy.ops.mesh.primitive_cone_add(vertices=sides,radius1=base,radius2=tip,
                                    depth=(b-a).length,location=(a+b)/2)
    obj = finish(name,material,parent)
    obj.rotation_euler = (b-a).to_track_quat("Z","Y").to_euler()
    return obj


def render(scene, name):
    scene.render.filepath = str(ART/(name+".png"))
    bpy.ops.render.render(write_still=True)


def high_place():
    scene = scene_setup((0,0,1.16),(2,-7,4.4),3.75)
    rock = mat("Warm limestone",(.50,.36,.22))
    shale = mat("Ochre bedrock",(.30,.19,.105))
    wood = mat("Split cedar",(.24,.092,.031))
    cut = mat("Cut heartwood",(.57,.31,.10))
    # A bare, stepped knoll with an open approach at the front.
    for z,size,height,m in [(0,1.52,.27,shale),(.22,1.29,.23,rock),(.40,1.06,.18,shale)]:
        terrace = rod("Limestone terrace",(0,0,z),(0,0,z+height),size,size*.92,m,sides=11)
        for v in terrace.data.vertices:
            angle = round(11 * atan2(v.co.y,v.co.x) / 6.283)
            variation = 1 + .085*sin(angle*5.7+z)
            v.co.x *= variation
            v.co.y *= variation*.88
            v.co.z += .04*sin(angle*3.4+z)
    rng = random.Random(24)
    for i in range(9):
        angle = i*.51
        oval("Loose stone",(.94*cos(angle),.85*sin(angle),.61),(.18,.13,rng.uniform(.09,.15)),rock)
    for z,y,r in [(.57,.18,.25),(1.31,.15,.21),(2.07,.12,.17)]:
        rod("Hewn timber",(0,y,z),(.025,y-.02,z+.76),r,r-.05,wood,sides=7)
    for z in (1.04,1.51,2.02,2.48):
        for side in (-1,1):
            rod("Carved chevron",(0,-.068,z),(side*.15,-.042,z+.13),.030,.024,cut)
    for side,h in [(-1,2.55),(1,2.78)]:
        rod("Lopped fork",(0,.15,2.22),(side*.36,.16,h),.10,.062,wood)
    for x,y in [(-.48,-.37),(-.14,-.42),(-.48,-.10),(-.13,-.10)]:
        oval("Rough altar stone",(x,y,.70),(.23,.20,.15),rock)
    oval("Altar cap",(-.31,-.27,.87),(.46,.32,.10),rock)
    render(scene,"AbrahamGrove")


def guardian():
    scene = scene_setup((-.16,0,1.6),(0,-9,3.12),4.1)
    scene.cycles.samples = 32
    ash = mat("Blackened cedar",(.065,.039,.058))
    cloth = mat("Indigo linen",(.105,.063,.18))
    lightcloth = mat("Worn plum",(.22,.12,.25))
    bronze = mat("Beaten bronze",(.55,.29,.095),.57)
    dark = mat("Empty mask",(.018,.01,.034))
    light = mat("Violet spirit",(.70,.18,1),.1,1.8)
    root = joint("Spirit drift",(0,0,0))
    body = joint("Mantle",(0,0,1.38),root)
    head = joint("Mask swivel",(0,-.02,1.21),body)
    oval("Hood", (0,.03,.06),(.38,.31,.48),cloth,head)
    oval("Bronze funerary mask",(0,-.21,.035),(.29,.16,.35),bronze,head)
    for s in (-1,1):
        oval("Eye socket",(s*.128,-.344,.101),(.103,.038,.052),dark,head)
        oval("Gaze",(s*.125,-.375,.104),(.067,.012,.023),light,head)
        rod("Crown prong",(s*.22,0,.33),(s*.42,.06,.71),.105,.012,bronze,head)
    rod("Central crest",(0,-.07,.32),(0,-.08,.79),.115,.016,bronze,head)
    oval("Mantled chest",(0,.04,.64),(.53,.28,.66),cloth,body)
    oval("Collar",(0,-.05,.91),(.54,.28,.20),bronze,body)
    oval("Heart opening",(0,-.24,.65),(.145,.055,.21),dark,body)
    oval("Heart flame",(0,-.287,.65),(.075,.033,.125),light,body)
    for i in range(10):
        angle = i*.6283
        x,y = .30*cos(angle),.19*sin(angle)
        rod("Torn mantle strip",(x,y,.47),(x*1.6+.18,y*1.7,-1.12+.24*sin(2*angle)),.23,.023,
            lightcloth if i%3==0 else cloth,body,sides=5)
    arms = []
    for side in (-1,1):
        arm = joint("Claw shoulder",(side*.43,0,.80),body)
        arms.append(arm)
        elbow=(side*.21,-.11,-.37)
        wrist=(side*.28,-.19,-.77)
        oval("Layered pauldron",(0,0,0),(.235,.24,.20),bronze,arm)
        rod("Upper arm",(0,0,0),elbow,.135,.105,ash,arm)
        rod("Splinted vambrace",elbow,wrist,.155,.095,bronze,arm)
        oval("Claw palm",wrist,(.14,.10,.14),ash,arm)
        for i in range(3):
            x=wrist[0]+(i-1)*.088
            rod("Hooked talon",(x,-.19,-.81),(x-.045,-.30,-1.09+.05*abs(i-1)),.048,.008,bronze,arm)
    # Separate action ranges preserve an editable posed source and a fixed camera for every clip.
    clips = {"Swing":[(0,20,-12,0),(6,-22,-5,0),(14,-90,8,0),(-9,80,-38,0),(-12,106,-24,0),(0,20,-12,0)],
             "Hit":[(0,20,-12,0),(15,-12,-28,.14),(5,12,-18,.05)],
             "Fall":[(0,20,-12,0),(12,0,-28,-.12),(23,-20,-40,-.34),(35,-34,-51,-.58),
                     (49,-50,-67,-.78),(64,-59,-83,-.96)]}
    frame=1
    for clip, poses in clips.items():
        scene.timeline_markers.new(clip,frame=frame)
        for lean, slash, guard, drop in poses:
            body.rotation_euler=(0,radians(lean),radians(-34))
            root.location=(0,0,drop*.60)
            arms[0].rotation_euler=(radians(-18),radians(slash),0)
            arms[1].rotation_euler=(radians(-26),radians(guard),0)
            head.rotation_euler.z=radians(-12-lean*.25)
            for obj in [body,*arms,head]:
                obj.keyframe_insert(data_path="rotation_euler",frame=frame)
            root.keyframe_insert(data_path="location",frame=frame)
            frame+=1
    scene.frame_end=frame-1
    scene.frame_set(1)
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(HERE/"GroveSpirit.blend"))
    frame=1
    for clip,poses in clips.items():
        for i in range(len(poses)):
            scene.frame_set(frame)
            render(scene,f"GroveSpirit{clip}_{i:02}")
            frame+=1


high_place()
guardian()

