"""Render the bronze ram standard used on the Abraham board."""
from pathlib import Path
import math
import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[2]
bpy.ops.wm.read_factory_settings(use_empty=True)
def material(name, color, metal):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value = (*color, 1)
    b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = .36
    return m

bronze = material("Aged bronze", (.38,.19,.064), .72)
gold = material("Hammered brass", (.82,.51,.16), .68)
basalt = material("Basalt", (.059,.055,.078), .36)
garnet = material("Garnet", (.52,.026,.065), .35)
def finish(name, mat):
    obj = bpy.context.object
    obj.name = name
    obj.data.materials.append(mat)
    return obj
def oval(name, pos, scale, mat):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, location=pos)
    o = finish(name,mat)
    o.scale = scale
    return o
def tier(z, radius, depth, mat):
    bpy.ops.mesh.primitive_cylinder_add(vertices=8, radius=radius, depth=depth,location=(0,0,z))
    finish("Octagonal pedestal",mat)
def link(a,b,r1,r2,mat):
    v = Vector(b)-Vector(a)
    bpy.ops.mesh.primitive_cone_add(vertices=10,radius1=r1,radius2=r2,depth=v.length,location=(Vector(a)+Vector(b))*.5)
    finish("Horn segment",mat).rotation_euler = v.to_track_quat("Z","Y").to_euler()

tier(.12,.91,.22,basalt)
tier(.25,.83,.085,gold)
tier(.37,.69,.17,bronze)
tier(.49,.62,.07,gold)
oval("Chest",(0,.05,.91),(.47,.36,.62),bronze)
oval("Ram mask",(0,-.08,1.60),(.48,.36,.49),gold)
oval("Muzzle",(0,-.35,1.36),(.27,.25,.35),bronze)
for side in (-1,1):
    oval("Eye",(side*.25,-.359,1.66),(.085,.045,.055),garnet)
    oval("Ear",(side*.46,.04,1.50),(.25,.14,.11),bronze)
    points=[(.31,.01,1.86),(.57,.08,2.04),(.81,.05,1.98),(.92,-.01,1.76),(.87,-.09,1.54),(.72,-.15,1.45),(.63,-.21,1.54),(.67,-.20,1.65)]
    widths=[.175,.188,.17,.143,.115,.083,.048,.008]
    for i in range(len(points)-1):
        a,b=points[i:i+2]
        link((a[0]*side,*a[1:]),(b[0]*side,*b[1:]),widths[i],widths[i+1],gold if i%3 else bronze)
scene=bpy.context.scene
def aim(o):o.rotation_euler=(Vector((0,0,1.08))-o.location).to_track_quat("-Z","Y").to_euler()
for position,power,color in [((-3,-4,5),740,(1,.81,.57)),((4,-2,3),480,(.64,.72,1)),((1,3,4),900,(1,.68,.33))]:
    bpy.ops.object.light_add(type="AREA",location=position)
    lamp=bpy.context.object
    lamp.data.energy=power
    lamp.data.color=color
    lamp.data.shape="DISK"
    lamp.data.size=3
    aim(lamp)
bpy.ops.object.camera_add(location=(1.35,-6,2.85))
scene.camera=bpy.context.object
aim(scene.camera)
scene.camera.data.type="ORTHO"
scene.camera.data.ortho_scale=2.58
scene.render.engine="CYCLES"
scene.cycles.samples=16
scene.render.film_transparent=True
scene.render.resolution_x=scene.render.resolution_y=440
scene.render.resolution_percentage=100
scene.render.filepath=str(root/"Invisible Wars/Assets/Content/Resources/PrototypeArt/AbrahamRamIdol.png")
bpy.ops.render.render(write_still=True)
