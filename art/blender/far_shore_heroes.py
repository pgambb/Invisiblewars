"""Render the playable classes from behind for the Red Sea refusal shot."""
from pathlib import Path
import bpy
from mathutils import Vector

here = Path(__file__).resolve().parent
output = here.parents[1] / "Invisible Wars/Assets/Content/Resources/Story"
models = {"FutureWarrior":"FutureWarriorEquipment", "BibleScholar":"ScholarEquipment",
          "Archaeologist":"ArchaeologistEquipment", "Minister":"MinisterEquipment",
          "ProdigalSon":"ProdigalBrawler"}
for hero, model in models.items():
    bpy.ops.wm.open_mainfile(filepath=str(here / (model+".blend")))
    scene = bpy.context.scene
    scene.frame_set(1)
    camera = scene.camera
    target = bpy.data.objects["Head"].matrix_world.translation.copy()
    target.z -= .32
    camera.animation_data_clear()
    camera.constraints.clear()
    camera.location = target + Vector((-3.4, 6, 1.0))
    camera.rotation_euler = (target-camera.location).to_track_quat("-Z","Y").to_euler()
    camera.data.type = "ORTHO"
    camera.data.ortho_scale = 2.0
    for offset, power, tint in [(Vector((2,-2,3)),230,(1,.64,.38)), (Vector((-2,3,2)),90,(.55,.62,.78))]:
        bpy.ops.object.light_add(type="AREA",location=target+offset)
        light=bpy.context.object
        light.data.energy, light.data.color, light.data.size = power,tint,2.5
        light.rotation_euler=(-offset).to_track_quat("-Z","Y").to_euler()
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 8
    scene.render.film_transparent = True
    scene.render.resolution_x = scene.render.resolution_y = 512
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.render.filepath = str(output / ("FarShoreHero"+hero+".png"))
    bpy.ops.render.render(write_still=True)

