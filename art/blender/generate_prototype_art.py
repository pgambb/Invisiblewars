"""Build the editable Blender sources and Unity assets for the visual prototype."""

import math
import random
import sys
from pathlib import Path

import bpy
from mathutils import Vector


SOURCE = Path(__file__).resolve().parent
UNITY = SOURCE.parents[1] / "Invisible Wars" / "Assets" / "Content" / "Resources" / "PrototypeArt"


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.render.film_transparent = True
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.render.resolution_x = scene.render.resolution_y = 80
    scene.render.resolution_percentage = 100
    scene.render.fps = 12
    scene.display.render_aa = "OFF"
    shading = scene.display.shading
    shading.light = "STUDIO"
    shading.color_type = "MATERIAL"
    shading.show_cavity = True
    shading.cavity_type = "WORLD"
    shading.show_specular_highlight = False
    bpy.context.preferences.filepaths.save_version = 0
    return scene


def material(name, color):
    item = bpy.data.materials.new(name)
    item.diffuse_color = (*color, 1.0)
    return item


def box(name, position, dimensions, color, bevel=0.025, parent=None):
    bpy.ops.mesh.primitive_cube_add(size=1)
    item = bpy.context.object
    item.name = name
    item.dimensions = dimensions
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    item.parent = parent
    item.location = position
    item.data.materials.append(color)
    if bevel:
        edge = item.modifiers.new("Soft edges", "BEVEL")
        edge.width = bevel
        edge.segments = 2
    return item


def disk(name, position, direction, radius, depth, color, parent=None, sides=16):
    bpy.ops.mesh.primitive_cylinder_add(vertices=sides, radius=radius, depth=depth)
    item = bpy.context.object
    item.name = name
    item.parent = parent
    item.location = position
    item.rotation_euler = Vector((0, 0, 1)).rotation_difference(Vector(direction)).to_euler()
    item.data.materials.append(color)
    return item


def position_segment(item, start, end):
    start = Vector(start)
    end = Vector(end)
    length = end - start
    item.location = (start + end) / 2
    item.rotation_euler = Vector((0, 0, 1)).rotation_difference(length.normalized()).to_euler()
    item.scale.z = length.length


def pivot(name, position):
    item = bpy.data.objects.new(name, None)
    bpy.context.collection.objects.link(item)
    item.location = position
    return item


def camera(scene, position, target, size):
    bpy.ops.object.camera_add(location=position)
    item = bpy.context.object
    item.rotation_euler = (Vector(target) - item.location).to_track_quat("-Z", "Y").to_euler()
    item.data.type = "ORTHO"
    item.data.ortho_scale = size
    scene.camera = item
    return item


def set_cast_quality(scene):
    # Full-size combat art also supplies the smaller board tokens.
    scene.render.resolution_x = scene.render.resolution_y = 384
    scene.render.resolution_percentage = 100
    scene.display.render_aa = "8"


def is_cast_frame(name):
    return name.startswith(("BoardWarrior", "BoardThug", "BoardBowman", "BoardProphet",
        "BoardFirebrand", "BoardHewer", "BoardRopeCutter", "BoardPitchBearer", "BoardScaffoldWrecker",
        "BoardOverseer", "BoardFalseGuide", "BoardCampInfiltrator", "BoardRavineAmbusher",
        "BoardAbrahamDisguise", "BoardFallenAngel", "BoardCinderHerald", "BoardFalseWitness",
        "Angel", "Cinder", "FalseWitness", "DepartingSpirit", "MosesGuard", "MosesArcher",
        "MosesCommander", "MosesChariot", "MosesLucifer", "HewerWood", "HewerBearded",
        "CutterKnife", "CutterHook", "WreckerTimber", "WreckerBanded", "WildRunner",
        "WildCaptors", "WildCarry", "WildTravel")) and not name.endswith("Portrait")


def render(scene, name, frame, folder=UNITY):
    if is_cast_frame(name):
        set_cast_quality(scene)
    scene.frame_set(frame)
    scene.render.filepath = str(folder / f"{name}.png")
    bpy.ops.render.render(write_still=True)


def save(name):
    bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE / f"{name}.blend"))


def dice():
    clear_scene()
    ivory = material("Ivory", (0.94, 0.82, 0.57))
    ink = material("Ink", (0.025, 0.035, 0.07))
    box("Ivory Body", (0, 0, 0), (1, 1, 1), ivory, 0.075)
    normals = [(0, 0, 1), (0, -1, 0), (1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, 0, -1)]
    pip_layouts = [
        [(0, 0)], [(-1, -1), (1, 1)], [(-1, -1), (0, 0), (1, 1)],
        [(-1, -1), (-1, 1), (1, -1), (1, 1)],
        [(-1, -1), (-1, 1), (0, 0), (1, -1), (1, 1)],
        [(-1, -1), (-1, 0), (-1, 1), (1, -1), (1, 0), (1, 1)],
    ]
    for face, (normal, layout) in enumerate(zip(normals, pip_layouts), 1):
        normal = Vector(normal)
        reference = Vector((0, 0, 1)) if abs(normal.z) < 0.9 else Vector((0, 1, 0))
        horizontal = reference.cross(normal).normalized()
        vertical = normal.cross(horizontal)
        for index, (x, y) in enumerate(layout):
            position = normal * 0.503 + (horizontal * x + vertical * y) * 0.235
            disk(f"Face_{face}_Pip_{index}", position, normal, 0.072, 0.017, ink)

    save("BoardDie")
    bpy.ops.export_scene.fbx(filepath=str(UNITY / "BoardDie.fbx"), object_types={"MESH"},
                             use_mesh_modifiers=True, bake_anim=False, axis_forward="-Z", axis_up="Y")


def board_props():
    scene = clear_scene()
    shade = material("Shadowed stone", (0.23, 0.26, 0.22))
    moss = material("Moss", (0.23, 0.38, 0.22))
    wood = material("Walnut", (0.38, 0.15, 0.062))
    dark = material("Deep wood", (0.115, 0.05, 0.024))
    brass = material("Brass", (0.84, 0.52, 0.115))
    plaster = material("Sandstone", (0.72, 0.51, 0.28))
    tile = material("Roof tiles", (0.42, 0.13, 0.086))
    lantern = material("Window light", (1.0, 0.66, 0.22))

    for x in (0, 4):
        box("Board space", (x, 0, 0.06), (1.82, 1.65, 0.16), shade, 0.065)
        box("Moss edging", (x, 0.05, 0.155), (1.70, 1.54, 0.07), moss, 0.055)

    box("Chest base", (0, 0, 0.44), (1.14, 0.75, 0.53), wood, 0.045)
    box("Chest opening", (0, 0, 0.71), (1.05, 0.65, 0.055), dark)
    for x in (-0.49, 0.49):
        box("Chest band", (x, -0.385, 0.46), (0.145, 0.036, 0.54), brass, 0.01)
    box("Chest latch", (0, -0.40, 0.63), (0.20, 0.07, 0.21), brass)
    lid = pivot("Chest hinge", (0, 0.36, 0.73))
    box("Chest lid", (0, -0.36, 0.10), (1.18, 0.76, 0.24), wood, 0.062, lid)
    for x in (-0.48, 0.48):
        box("Lid band", (x, -0.36, 0.19), (0.14, 0.76, 0.065), brass, 0.018, lid)
    for frame, angle in enumerate((0, -17, -40, -65, -80), 1):
        lid.rotation_euler.x = math.radians(angle)
        lid.keyframe_insert(data_path="rotation_euler", frame=frame)

    x = 4
    box("Inn walls", (x, 0, 0.66), (1.34, 1.0, 1.0), plaster, 0.02)
    for side in (-1, 1):
        roof = box("Sloping roof", (x + side * 0.34, 0, 1.23), (0.87, 1.21, 0.14), tile)
        roof.rotation_euler.y = side * math.radians(26)
    box("Chimney", (x + 0.41, 0.27, 1.45), (0.25, 0.25, 0.57), shade)
    box("Inn door", (x, -0.51, 0.49), (0.34, 0.065, 0.63), wood)
    for offset in (-0.45, 0.45):
        box("Lit window", (x + offset, -0.515, 0.80), (0.25, 0.067, 0.31), lantern)
        box("Window crossbar", (x + offset, -0.557, 0.80), (0.25, 0.034, 0.035), dark, 0)

    chest_camera = camera(scene, (2.6, -5.5, 3.4), (0, 0, 0.52), 2.5)
    inn_camera = camera(scene, (6.6, -5.5, 3.5), (4, 0, 0.70), 2.7)
    scene.frame_end = 5
    scene.camera = chest_camera
    scene.frame_set(1)
    save("BoardProps")
    for index in range(5):
        render(scene, f"Treasure_{index:02d}", index + 1)
    scene.camera = inn_camera
    render(scene, "InnTile", 1)


def landscape(ridge, region=None):
    scene = clear_scene()
    scene.render.resolution_x, scene.render.resolution_y = 320, 180
    scene.render.film_transparent = False
    sky = material("Evening sky", (0.41, 0.25, 0.30) if ridge else (0.26, 0.37, 0.43))
    ground = material("Ground", (0.28, 0.19, 0.13) if ridge else (0.17, 0.29, 0.17))
    path = material("Worn path", (0.46, 0.29, 0.16) if ridge else (0.32, 0.31, 0.18))
    stone = material("Weathered stone", (0.36, 0.24, 0.21) if ridge else (0.22, 0.30, 0.28))
    bark = material("Bark", (0.20, 0.12, 0.075))
    foliage = [material("Juniper", (0.23, 0.26, 0.16) if ridge else (0.11, 0.25, 0.17)),
               material("Oak", (0.36, 0.32, 0.18) if ridge else (0.19, 0.34, 0.20))]
    distant = material("Distant ridge", (0.29, 0.21, 0.28) if ridge else (0.22, 0.31, 0.34))
    rng = random.Random({"Fields": 31, "Ford": 82, "Thorns": 109, "Woods": 136}.get(region, 17 if ridge else 63))
    if region == "Fields":
        ground.diffuse_color = (0.32, 0.35, 0.17, 1)
        path.diffuse_color = (0.41, 0.31, 0.17, 1)
    elif region == "Ford":
        ground.diffuse_color = (0.18, 0.29, 0.21, 1)
        path.diffuse_color = (0.34, 0.35, 0.27, 1)
    elif region == "Thorns":
        ground.diffuse_color = (0.32, 0.24, 0.14, 1)
        path.diffuse_color = (0.49, 0.34, 0.18, 1)
    elif region == "Woods":
        ground.diffuse_color = (0.13, 0.24, 0.17, 1)
        path.diffuse_color = (0.25, 0.30, 0.21, 1)
        sky.diffuse_color = (0.22, 0.31, 0.32, 1)

    def rock(name, position, scales, surface):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=1, location=position)
        item = bpy.context.object
        item.name = name
        item.scale = scales
        item.data.materials.append(surface)

    box("Sky", (0, 15, 5), (40, 0.2, 23), sky, 0)
    box("Ground", (0, 0, -0.18), (32, 30, 0.34), ground, 0)
    box("Battle clearing", (0, -2.0, 0.0), (22, 4.1, 0.05), path, 0.025)
    for x in range(-15, 16, 3):
        rock("Distant hills", (x, 11, 0.45), (3.8, 2.4, rng.uniform(2.2, 4.0)), distant)
    for index in range(43 if region == "Woods" else 28):
        x = rng.uniform(-12, 12)
        y = rng.uniform(2, 9)
        if region == "Fields" and (index % 3 or y < 5):
            continue
        if ridge or index % 4 == 0:
            height = rng.uniform(0.45, 1.5 if ridge else 0.85)
            rock("Outcrop", (x, y, height * 0.45), (height * 1.4, height, height), stone)
        else:
            height = rng.uniform(1.9, 4.1)
            box("Trunk", (x, y, height * 0.40), (0.16, 0.22, height * 0.80), bark, 0)
            rock("Canopy", (x, y, height * 0.85), (height * 0.32, height * 0.28, height * 0.44), foliage[index % 2])
    for x, y in [(-6.7, -4.0), (6.3, -3.6), (-5.4, -3.3), (7.1, -4.5)]:
        rock("Foreground stones", (x, y, 0.16), (0.6, 0.51, 0.32), stone)

    if region == "Fields":
        soft_soil = material("Tilled soil", (0.25, 0.15, 0.08))
        seedlings = material("Young crops", (0.38, 0.46, 0.15))
        for row in range(5):
            y = 0.75 + row * 0.66
            box("Worked furrow", (0, y, 0.015), (14, 0.44, 0.07), soft_soil, 0.03)
            for x in range(-7, 8):
                z = rng.uniform(0.10, 0.24)
                rock("Seedlings", (x + rng.uniform(-0.18, 0.18), y, z), (0.22, 0.17, z), seedlings)
    elif region == "Ford":
        water = material("Ford water", (0.11, 0.39, 0.48))
        ripple = material("Current", (0.41, 0.60, 0.60))
        box("Shallow stream", (0, 1.05, 0.025), (25, 2.2, 0.06), water, 0.08)
        for x in range(-8, 9):
            length = rng.uniform(0.25, 0.90)
            box("Water glint", (x, rng.uniform(0.25, 1.95), 0.061), (length, 0.06, 0.01), ripple, 0)
        for x in (-2.4, -1.6, -0.6, 0.45, 1.4, 2.4):
            rock("Ford stone", (x, rng.uniform(0.65, 1.5), 0.15), (0.56, 0.44, 0.19), stone)
        for x in (-6.5, -5.7, 4.9, 6.2, 7.8):
            for angle in (-20, 10, 32):
                reed = box("Bank reed", (x, 2.0, 0.35), (0.045, 0.04, 0.68), foliage[1], 0)
                reed.rotation_euler.y = math.radians(angle)
    elif region == "Thorns":
        thorn = material("Tangled thorn", (0.23, 0.14, 0.08))
        scrub = material("Dry scrub", (0.47, 0.34, 0.14))
        for x, y in ((-6.4, 0.2), (-5.5, 1.2), (-2.6, 2.5), (1.8, 2.3), (4.9, 1.4), (6.7, 0.1)):
            rock("Scrub base", (x, y, 0.25), (0.65, 0.48, 0.38), scrub)
            for _ in range(10):
                twig = box("Thorn stem", (x + rng.uniform(-0.28, 0.28), y + rng.uniform(-0.22, 0.22), 0.55),
                           (0.055, 0.055, rng.uniform(0.55, 1.0)), thorn, 0)
                twig.rotation_euler = (rng.uniform(-0.75, 0.75), rng.uniform(-1.0, 1.0), 0)
    elif region == "Woods":
        for x, y in ((-6.4, -0.1), (-4.2, 2.0), (3.8, 1.3), (6.5, 0.3)):
            rock("Mossy outcrop", (x, y, 0.53), (0.90, 0.69, 0.70), stone)
            rock("Moss cap", (x - 0.09, y, 0.91), (0.68, 0.53, 0.29), foliage[1])

    camera(scene, (0, -17, 6.3), (0, 1.1, 2.8), 15.7)
    name = f"Wilderness{region}" if region else "WildernessRidge" if ridge else "WildernessGlade"
    if region is None:
        save(name)
    render(scene, name, 1)


if __name__ == "__main__":
    sys.path.insert(0, str(SOURCE))
    import character_pilot

    art = sys.modules[__name__]
    UNITY.mkdir(parents=True, exist_ok=True)
    arguments = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    if not arguments:
        dice()
        character_pilot.build(art, fallen=False)
        board_props()
    if not arguments or arguments == ["boss"]:
        character_pilot.build(art, fallen=True)
        landscape(ridge=False)
        landscape(ridge=True)
    if arguments == ["falls"]:
        character_pilot.build(art, fallen=False, fall_only=True)
        character_pilot.build(art, fallen=True, fall_only=True)
    if arguments == ["character-pilot"]:
        character_pilot.build(art, fallen=False)
        character_pilot.build(art, fallen=True)
    if not arguments or arguments == ["character-roster"]:
        for role in character_pilot.ROLES:
            character_pilot.build(art, fallen=False, role=role)
        character_pilot.release_art(art)
    if not arguments or arguments == ["noah-roster"]:
        for role in character_pilot.NOAH_ROLES:
            character_pilot.build(art, fallen=False, role=role)
        character_pilot.build(art, fallen=True, cinder=True)
        character_pilot.release_art(art, noah=True)
    if not arguments or arguments == ["abraham-roster"]:
        for role in character_pilot.ABRAHAM_ROLES:
            character_pilot.build(art, fallen=False, role=role)
        character_pilot.build(art, fallen=True, witness=True)
        character_pilot.release_art(art, abraham=True)
    if arguments == ["board-actors"]:
        character_pilot.build(art, fallen=False, board_only=True)
        character_pilot.build(art, fallen=True, board_only=True)
        for role in character_pilot.ROLES:
            character_pilot.build(art, fallen=False, role=role, board_only=True)
    if arguments == ["hero-classes"]:
        for role in ("BoardScholar", "BoardArchaeologist", "BoardMinister"):
            character_pilot.build(art, fallen=False, role=role)
    if arguments == ["regular-battles"]:
        for role in ("BoardWarrior", "BoardBowman", "BoardProphet", "BoardThug"):
            character_pilot.build(art, fallen=False, role=role)
        character_pilot.release_art(art)
        for area in ("Fields", "Ford", "Thorns", "Woods"):
            landscape(ridge=False, region=area)
