"""Build the Future Warrior and Fallen Angel from editable Blender parts."""

import math

import bpy
from mathutils import Vector


def plate(name, outline, depth, color, parent):
    """Extrude a profile in the X/Z plane. Each point includes its own Y depth."""
    count = len(outline)
    vertices = [(x, y + offset, z) for offset in (0, depth) for x, y, z in outline]
    faces = [tuple(reversed(range(count))), tuple(range(count, count * 2))]
    faces.extend((i, (i + 1) % count, (i + 1) % count + count, i + count)
                 for i in range(count))
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    item = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(item)
    item.parent = parent
    mesh.materials.append(color)
    return item


ROLES = {
    "BoardScholar": ("Scholar", "staff", (58, 52, 120), (121, 113, 179), (187, 143, 69)),
    "BoardArchaeologist": ("Archaeologist", "whip", (119, 77, 40), (115, 125, 82), (209, 147, 65)),
    "BoardMinister": ("Minister", "bible", (102, 91, 69), (171, 162, 130), (204, 151, 56)),
    "BoardWarrior": ("Warrior", "sword", (100, 32, 22), (109, 77, 54), (149, 95, 51)),
    "BoardBowman": ("Bowman", "bow", (64, 86, 35), (76, 100, 66), (141, 98, 46)),
    "BoardProphet": ("FalseProphet", "scepter", (83, 22, 57), (117, 58, 102), (152, 75, 104)),
    "BoardThug": ("FutureThug", "baton", (33, 35, 63), (77, 79, 101), (146, 68, 58)),
}
NOAH_ROLES = {
    "BoardFirebrand": ("Firebrand", "torch", (95, 45, 27), (78, 53, 39), (163, 111, 58)),
    "BoardHewer": ("Hewer", "axe", (107, 82, 50), (88, 78, 64), (144, 100, 60)),
    "BoardRopeCutter": ("RopeCutter", "knife", (65, 85, 75), (61, 72, 63), (134, 105, 62)),
    "BoardPitchBearer": ("PitchBearer", "pitch", (74, 55, 47), (78, 65, 49), (143, 87, 45)),
    "BoardScaffoldWrecker": ("ScaffoldWrecker", "mallet", (70, 78, 49), (98, 82, 53), (177, 126, 62)),
    "BoardOverseer": ("Overseer", "staff", (111, 40, 48), (115, 66, 45), (181, 140, 68)),
}
ABRAHAM_ROLES = {
    "BoardFalseGuide": ("FalseGuide", "staff", (91, 71, 42), (91, 77, 60), (179, 137, 77)),
    "BoardCampInfiltrator": ("CampInfiltrator", "knife", (93, 65, 86), (81, 58, 78), (146, 103, 86)),
    "BoardRavineAmbusher": ("RavineAmbusher", "axe", (108, 74, 46), (93, 80, 62), (160, 115, 67)),
    "BoardAbrahamDisguise": ("AbrahamDisguise", "staff", (151, 117, 80), (141, 120, 92), (179, 129, 76)),
}


def build(art, fallen, board_only=False, fall_only=False, role=None, cinder=False, witness=False):
    scene = art.clear_scene()
    scene.view_settings.view_transform = "Standard"
    shading = scene.display.shading
    shading.show_object_outline = True
    shading.object_outline_color = (0.055, 0.043, 0.077)
    shading.show_cavity = False

    def paint(name, rgb):
        return art.material(name, tuple(component / 255 for component in rgb))

    ink = paint("Night under armor", (9, 8, 16) if fallen else (8, 16, 24))
    armor = paint("Blackened violet metal" if fallen else "Blue steel",
                  (43, 26, 52) if fallen else (39, 82, 108))
    edge = paint("Tarnished copper" if fallen else "Ivory silver",
                 (129, 51, 44) if fallen else (148, 182, 189))
    gold = paint("Ember trim" if fallen else "Old brass", (223, 84, 39) if fallen else (180, 104, 34))
    light = paint("Ember core" if fallen else "Enamel light", (255, 159, 67) if fallen else (119, 235, 208))
    cloth = paint("Wine cloth" if fallen else "Petrol cloth", (61, 13, 32) if fallen else (8, 65, 64))
    leather = paint("Straps", (37, 13, 20) if fallen else (40, 23, 16))
    face = paint("Ash mask" if fallen else "Face", (67, 40, 58) if fallen else (147, 69, 36))
    period_worker = role in NOAH_ROLES or role in ABRAHAM_ROLES
    enemy = (period_worker and role != "BoardAbrahamDisguise") or role in ("BoardWarrior", "BoardBowman", "BoardProphet", "BoardThug")
    weapon_kind = "demolition" if cinder else "sword"
    if cinder:
        armor = paint("Scorched iron", (33, 17, 18))
        edge = paint("Oxidized iron", (114, 49, 24))
        cloth = paint("Charred mantle", (58, 21, 10))
        gold = paint("Hot seams", (242, 69, 17))
    if witness:
        armor = paint("Mirror-gray iron", (66, 60, 81))
        edge = paint("Pale cracked mask", (156, 143, 111))
        cloth = paint("Folded violet mantle", (66, 33, 85))
        gold = paint("Broken silver light", (162, 142, 190))
        light = paint("Fissure glow", (180, 115, 240))
    if role:
        roster = ABRAHAM_ROLES if role in ABRAHAM_ROLES else NOAH_ROLES if period_worker else ROLES
        model_name, weapon_kind, fabric_rgb, armor_rgb, trim_rgb = roster[role]
        cloth = paint("Dyed cloth", fabric_rgb)
        armor = paint("Equipment", armor_rgb)
        edge = paint("Shoulder and hem", tuple(min(c + 29, 255) for c in armor_rgb))
        gold = paint("Fittings", trim_rgb)
        light = paint("Possessed eyes" if enemy else "Ivory enamel",
                      (255, 115, 76) if enemy else (217, 187, 119))
        if period_worker:
            complexions = ((116, 62, 36), (149, 89, 52), (186, 117, 65),
                           (119, 64, 37), (151, 96, 55), (177, 103, 59))
            face = paint("Period complexion", complexions[list(roster).index(role)])

    body = art.pivot("Fighter root", (0, 0, 0))
    if period_worker:
        body.scale.x = {"axe": 1.13, "mallet": 1.10, "knife": 0.86}.get(weapon_kind, 1.0)

    def pivot(name, location, parent):
        part = art.pivot(name, location)
        part.parent = parent
        return part

    def shape(name, points, y, depth, color, parent=body):
        return plate(name, [(x, y, z) for x, z in points], depth, color, parent)

    def block(name, pos, size, color, parent=body, bevel=0.035):
        return art.box(name, pos, size, color, bevel, parent)

    def link(name, start, end, width, depth, color, parent):
        piece = block(name, (0, 0, 0), (width, depth, 1), color, parent)
        art.position_segment(piece, start, end)
        return piece

    hips = []
    for side in (-1, 1):
        hip = pivot("Hip", (side * 0.21, 0, 1.02), body)
        hips.append(hip)
        link("Greave", (0, -0.02, -0.48), (side * 0.055, -0.055, -0.86), 0.24, 0.25, armor, hip)
        block("Thigh", (0, 0.025, -0.22), (0.255, 0.31, 0.49), ink, hip)
        block("Boot", (side * 0.055, -0.105, -0.91), (0.27, 0.43, 0.18), leather, hip)
        shape("Knee plate", [(-0.13, -0.45), (0, -0.38), (0.13, -0.45), (0.08, -0.58),
                             (0, -0.63), (-0.08, -0.58)], -0.18, 0.07, edge, hip)

    robed = weapon_kind in ("staff", "scepter", "bible")
    block("Padded torso", (0, 0.03, 1.43), (0.64, 0.40, 0.73), cloth if role else ink, bevel=0.09)
    for side in (-1, 1):
        shape("Split coat tail", [(side * x, z) for x, z in ((0.03, 1.15), (0.34, 1.19),
              (0.47, 0.54), (0.25, 0.63), (0.08, 0.52))], 0.09, 0.13, cloth)
    tier = [(-0.37, 1.65), (-0.24, 1.80), (0.24, 1.80), (0.37, 1.65), (0.26, 1.42),
            (0, 1.28), (-0.26, 1.42)]
    shape("Chestplate", tier, -0.23, 0.18, edge)
    shape("Chest inlay", [(x * 0.86, 1.56 + (z - 1.56) * 0.80) for x, z in tier],
          -0.247, 0.05, armor)
    for z in (1.22, 1.32):
        shape("Chest lames", [(-0.26, z + 0.11), (0, z), (0.26, z + 0.11), (0.21, z - 0.035),
              (0, z - 0.10), (-0.21, z - 0.035)], -0.219, 0.15, armor)
    shape("Chest insignia", [(-0.14, 1.62), (0, 1.72), (0.14, 1.62), (0, 1.48)], -0.28, 0.04, gold)
    shape("Chest gem", [(-0.045, 1.62), (0, 1.68), (0.045, 1.62), (0, 1.55)], -0.306, 0.025, light)
    block("Baldric belt", (0, -0.015, 1.09), (0.68, 0.48, 0.115), leather)
    block("Belt clasp", (0, -0.27, 1.09), (0.16, 0.045, 0.105), gold)
    if period_worker:
        shape("Weathered work apron", [(-0.31, 1.76), (0.29, 1.76), (0.38, 0.86), (-0.33, 0.88)],
              -0.32, 0.10, cloth)
        for x in (-0.19, 0.17):
            block("Apron straps", (x, -0.292, 1.75), (0.065, 0.10, 0.20), leather)
        if weapon_kind == "knife":
            for radius in (0.12, 0.17, 0.22):
                rope = [(0.24 + radius * math.cos(i * math.tau / 10), 0.98 + radius * math.sin(i * math.tau / 10))
                        for i in range(10)]
                for a, b in zip(rope, rope[1:] + rope[:1]):
                    link("Coil of hemp rope", (a[0], -0.35, a[1]), (b[0], -0.35, b[1]), 0.056, 0.045, gold, body)
    if robed:
        shape("Woven mantle", [(-0.43, 1.65), (-0.27, 1.84), (0.22, 1.84), (0.44, 1.61),
              (0.21, 1.31), (0.06, 1.46), (-0.19, 1.30)], -0.30, 0.56, cloth)
        for side in (-1, 1):
            shape("Long stole", [(side * x, z) for x, z in ((0.06, 1.79), (0.16, 1.77),
                  (0.23, 0.71), (0.12, 0.64))], -0.32, 0.04, gold)
    if weapon_kind == "whip":
        block("Leather field satchel", (-0.40, 0.13, 0.99), (0.38, 0.29, 0.38), leather, bevel=0.055)
        shape("Leather shoulder strap", [(-0.38, 1.15), (-0.30, 1.10), (0.34, 1.74),
              (0.24, 1.80)], -0.31, 0.028, leather)
    if weapon_kind == "bow":
        block("Quiver", (0.27, 0.25, 1.56), (0.20, 0.24, 0.75), leather)
        for x, z in ((0.21, 1.97), (0.28, 2.05), (0.34, 1.92)):
            block("Arrow fletching", (x, 0.27, z), (0.055, 0.10, 0.20), edge)

    head = pivot("Head", (0, -0.018, 1.88), body)
    block("Head", (0, -0.016, 0.13), (0.40, 0.35, 0.39), face, head, 0.07)
    if fallen:
        shape("Split crest", [(-0.25, 0.16), (-0.24, 0.48), (-0.06, 0.36), (0.02, 0.42),
              (0.13, 0.34), (0.25, 0.53), (0.26, 0.15), (0.0, -0.12)],
              -0.22, 0.32, armor, head)
        for side in (-1, 1):
            shape("Copper death mask", [(side * x, z) for x, z in ((0.01, 0.29), (0.21, 0.37),
                  (0.22, 0.18), (0.15, 0.015), (0.022, -0.095), (0.062, 0.105))],
                  -0.255, 0.07, edge, head)
            shape("Ember eye", [(side * x, z) for x, z in
                  ((0.050, 0.165), (0.168, 0.234), (0.150, 0.17), (0.055, 0.121))],
                  -0.27, 0.02, light, head)
    elif period_worker:
        block("Linen head wrap", (0, 0.01, 0.30), (0.48, 0.45, 0.20), cloth if weapon_kind == "torch" else edge, head, 0.07)
        block("Head wrap band", (0, -0.208, 0.265), (0.44, 0.06, 0.07), armor, head)
        for side in (-1, 1):
            block("Eyes", (side * 0.087, -0.207, 0.169), (0.063, 0.038, 0.028), light if enemy else ink, head, 0)
            if weapon_kind == "torch":
                block("Soot", (side * 0.115, -0.202, 0.103), (0.11, 0.032, 0.047), ink, head, 0.014)
        if weapon_kind in ("axe", "staff", "mallet"):
            shape("Beard", [(-0.17, 0.11), (0.16, 0.11), (0.17, -0.01),
                  (0.04, -0.13), (-0.13, -0.038)], -0.194, 0.066, edge if not enemy else leather, head)
    elif role and weapon_kind != "sword":
        if weapon_kind in ("bow", "scepter", "staff"):
            shape("Tailored hood", [(-0.27, 0.06), (-0.27, 0.32), (-0.13, 0.48), (0.11, 0.48),
                  (0.27, 0.29), (0.24, 0.03), (0.13, 0.15), (0.12, 0.30), (-0.14, 0.32),
                  (-0.18, 0.14)], -0.21, 0.42, cloth, head)
        elif weapon_kind == "whip":
            block("Travel hat crown", (0, 0.025, 0.32), (0.45, 0.40, 0.23), leather, head, 0.07)
            block("Travel hat brim", (0, -0.035, 0.25), (0.65, 0.54, 0.06), gold, head)
        elif weapon_kind == "baton":
            block("Mask", (0, -0.181, 0.08), (0.39, 0.10, 0.19), armor, head)
            block("Hood crown", (0, 0.04, 0.28), (0.49, 0.48, 0.30), cloth, head, 0.07)
        else:
            block("Swept hair", (0.01, 0.001, 0.30), (0.45, 0.37, 0.17), leather, head, 0.06)
        if weapon_kind in ("staff", "bible"):
            shape("Weathered beard", [(-0.17, 0.11), (0.17, 0.11), (0.12, -0.07),
                  (0.02, -0.16), (-0.11, -0.08)], -0.205, 0.15, edge, head)
        for side in (-1, 1):
            block("Eyes", (side * 0.091, -0.205, 0.198), (0.075, 0.025, 0.026),
                  light if enemy else ink, head, 0)
    else:
        block("Helmet crown", (0, 0.02, 0.29), (0.50, 0.43, 0.31), armor, head, 0.10)
        shape("Angled brow", [(-0.257, 0.27), (-0.19, 0.39), (0, 0.34), (0.21, 0.39),
              (0.26, 0.25), (0, 0.20)], -0.225, 0.12, edge, head)
        shape("Visor", [(-0.208, 0.245), (0, 0.22), (0.212, 0.245), (0.16, 0.10),
              (0, 0.056), (-0.16, 0.10)], -0.248, 0.08, ink, head)
        for side in (-1, 1):
            shape("Visor light", [(side * x, z) for x, z in ((0.025, 0.18), (0.17, 0.214),
                  (0.147, 0.162), (0.034, 0.146))], -0.262, 0.025, light, head)
            shape("Cheek guard", [(side * x, z) for x, z in ((0.18, 0.24), (0.25, 0.24),
                  (0.20, 0.04), (0.09, 0.006), (0.13, 0.12))], -0.227, 0.12, armor, head)

    guard = pivot("Guard shoulder", (-0.39, -0.01, 1.65), body)
    weapon = pivot("Weapon shoulder", (0.39, -0.03, 1.65), body)
    for side, arm in ((-1, guard), (1, weapon)):
        block("Upper arm", (side * 0.032, 0, -0.19), (0.24, 0.26, 0.32), cloth, arm)
        block("Gauntlet", (side * 0.052, -0.09, -0.37), (0.23, 0.26, 0.27), armor, arm)
        block("Glove", (side * 0.065, -0.12, -0.51), (0.16, 0.20, 0.16), leather, arm)
        if period_worker:
            block("Wrapped sleeve", (0, 0, -0.095), (0.30, 0.30, 0.27), cloth, arm)
            continue
        for index in range(3):
            shape("Overlapping shoulder plate", [(side * x, z - index * 0.075) for x, z in
                  ((-0.14, 0.08), (0.02, 0.17), (0.20, 0.12), (0.22, -0.01), (0.035, -0.06))],
                  -0.15 + index * 0.008, 0.30, edge if index == 0 else armor, arm)

    whip = []
    if weapon_kind == "sword":
        blade_x = 0.075
        length = 1.55 if fallen else 1.38
        shape("Forged blade", [(blade_x - 0.085, -0.58), (blade_x + 0.10, -0.58),
          (blade_x + 0.145, -length + 0.24), (blade_x + 0.012, -length),
          (blade_x - 0.092, -length + 0.21)], -0.15, 0.07, edge, weapon)
        shape("Blade fuller", [(blade_x - 0.024, -0.61), (blade_x + 0.051, -0.62),
          (blade_x + 0.068, -length + 0.24), (blade_x + 0.007, -length + 0.09)],
          -0.164, 0.025, gold if fallen else armor, weapon)
        shape("Quillons", [(-0.14, -0.51), (0.07, -0.56), (0.30, -0.48), (0.25, -0.62),
          (0.08, -0.64), (-0.13, -0.61)], -0.195, 0.16, gold, weapon)
    elif weapon_kind in ("torch", "axe", "mallet", "demolition"):
        block("Tool handle", (0.065, -0.14, -0.77), (0.09, 0.09, 1.13), leather if cinder else gold, weapon)
        if weapon_kind == "torch":
            block("Bound kindling", (0.08, -0.15, -1.19), (0.22, 0.20, 0.31), leather, weapon)
            shape("Torch fire", [(-0.10, -1.28), (0.18, -1.24), (0.24, -1.47), (0.09, -1.69),
                  (0.048, -1.51), (-0.11, -1.73), (-0.23, -1.46)], -0.24, 0.17, light, weapon)
            shape("Flame core", [(-0.06, -1.29), (0.12, -1.29), (0.09, -1.49), (-0.080, -1.57),
                  (-0.14, -1.43)], -0.26, 0.04, paint("Flame core", (255, 188, 72)), weapon)
        elif weapon_kind == "mallet":
            block("Timber mallet", (0.08, -0.15, -1.17), (0.48, 0.24, 0.27), gold, weapon)
            block("Mallet binding", (0.21, -0.15, -1.17), (0.072, 0.26, 0.29), edge, weapon)
        else:
            scale = 1.42 if cinder else 1.0
            shape("Jagged demolition head" if cinder else "Woodcutting axe",
                  [(x * scale, z) for x, z in ((-0.18, -0.96), (0.09, -1.03), (0.44, -0.91),
                  (0.56, -1.19), (0.43, -1.51), (0.10, -1.28), (-0.14, -1.33))], -0.23, 0.15, edge, weapon)
            if cinder:
                shape("Burning axe edge", [(0.49, -0.97), (0.78, -0.83), (0.85, -1.14), (0.98, -1.08),
                      (0.84, -1.39), (0.61, -1.60), (0.73, -1.24)], -0.25, 0.14, gold, weapon)
    elif weapon_kind == "knife":
        shape("Short cutting blade", [(0.01, -0.55), (0.16, -0.55), (0.25, -0.95),
              (0.12, -0.88), (0.037, -0.72)], -0.22, 0.08, edge, weapon)
    elif weapon_kind == "pitch":
        for z, radius, height in ((-0.43, 0.24, 0.29), (-0.27, 0.18, 0.09), (-0.20, 0.11, 0.10)):
            art.disk("Clay pitch vessel", (-0.025, -0.235, z), (0, 0, 1), radius, height, gold, guard, 10)
        art.disk("Black pitch", (-0.025, -0.235, -0.15), (0, 0, 1), 0.089, 0.028, ink, guard, 10)
    elif weapon_kind in ("staff", "scepter", "bow"):
        points = {
            "staff": [(0.06, -1.46), (0.09, -0.69), (0.16, 0.07), (0.31, 0.25), (0.51, 0.25), (0.57, 0.11)],
            "scepter": [(0.01, -1.36), (0.07, 0.31), (0.16, 0.49)],
            "bow": [(0.01, -1.32), (0.22, -1.08), (0.29, -0.57), (0.21, -0.19), (0.01, 0.07)],
        }[weapon_kind]
        for start, end in zip(points, points[1:]):
            link("Carved wood", (start[0], -0.16, start[1]), (end[0], -0.16, end[1]), 0.08, 0.075, gold, weapon)
        if weapon_kind == "bow":
            link("Bowstring", (0.01, -0.16, -1.32), (0.01, -0.16, 0.07), 0.019, 0.019, edge, weapon)
        if weapon_kind == "scepter":
            shape("Scepter stone", [(0.16, 0.70), (0.31, 0.52), (0.16, 0.32), (0.0, 0.52)],
                  -0.19, 0.13, light, weapon)
    elif weapon_kind == "bible":
        parchment = paint("Gilt paper", (231, 195, 134))
        for side in (-1, 1):
            cover = block("Bound leather cover", (side * 0.145, -0.225, -0.42), (0.31, 0.12, 0.47), leather, guard)
            pages = block("Bible pages", (side * 0.145, -0.29, -0.42), (0.28, 0.07, 0.42), parchment, guard)
            cover.rotation_euler.z = pages.rotation_euler.z = side * 0.20
        block("Spine clasp", (0, -0.33, -0.39), (0.056, 0.034, 0.39), gold, guard)
    elif weapon_kind == "baton":
        block("Shock baton", (0.072, -0.12, -0.76), (0.15, 0.15, 0.63), armor, weapon)
        block("Baton conductor", (0.072, -0.207, -0.81), (0.064, 0.034, 0.39), light, weapon)
    else:
        block("Whip grip", (0.073, -0.12, -0.57), (0.12, 0.14, 0.28), leather, weapon)
        for index in range(12):
            width = 0.069 - 0.004 * index
            whip.append(block("Braided leather", (0, 0, 0), (width, width, 1), gold, weapon, 0.008))

    wings = []
    scarf = None
    if fallen:
        feather = paint("Flight feathers", (48, 20, 15) if cinder else (47, 24, 56))
        mantle = paint("Feather coverts", (100, 33, 17) if cinder else (85, 41, 69))
        ash = paint("Flight feather highlights", (157, 56, 26) if cinder else (136, 75, 100))
        for side in (-1, 1):
            wing = pivot("Wing joint", (side * 0.18, 0.31, 1.60), body)
            wings.append(wing)
            for index in range(8):
                along = index / 7
                tip_x = 1.88 - 1.12 * along
                tip_z = 0.83 - 2.01 * along
                outline = [(0.10 + 0.21 * along, 0.0), (0.65 + 0.31 * (1 - along), 0.48 - along * 0.46),
                           (tip_x, tip_z), (tip_x - 0.20, tip_z - 0.23),
                           (tip_x - 0.45, tip_z - 0.25), (0.18, -0.43)]
                shape("Tapered flight feather", [(side * x, z) for x, z in outline],
                      -0.012 * index, 0.08, feather if index % 2 else armor, wing)
                shape("Feather ridge", [(side * x, z) for x, z in
                      (outline[1], (tip_x - 0.06, tip_z - 0.05),
                       (tip_x - 0.29, tip_z - 0.16), (0.29, -0.16))],
                      -0.012 * index - 0.018, 0.02, ash if index % 3 == 0 else mantle, wing)
            shape("Wing shoulder", [(side * x, z) for x, z in ((0, -0.16), (0.27, 0.39),
                  (0.89, 0.59), (1.07, 0.43), (0.68, 0.38), (0.49, 0.14), (0.15, -0.19))],
                  -0.11, 0.15, mantle, wing)
        # An incomplete halo distinguishes the boss even at board scale.
        for start, end in ((20, 141), (158, 221), (250, 327), (337, 355)):
            angles = [math.radians(start + (end - start) * i / 8) for i in range(9)]
            outline = [(radius * math.cos(t), 0.23, 0.39 + radius * math.sin(t))
                       for radius, arc in ((0.44, angles), (0.385, reversed(angles))) for t in arc]
            plate("Fractured halo", outline, 0.05, gold, head)
    elif weapon_kind == "sword":
        scarf = pivot("Scarf tail", (0, 0.12, 1.76), body)
        shape("Tattered scarf", [(0.03, 0.08), (0.58, 0.20), (0.90, 0.10),
              (0.71, 0.028), (0.88, -0.08), (0.51, -0.06), (0, -0.065)], 0.10, 0.08, cloth, scarf)
        block("Scarf collar", (0, -0.03, 1.79), (0.49, 0.42, 0.13), cloth)
        kite = [(-0.51, -0.27), (-0.37, -0.11), (-0.10, -0.14), (0.15, -0.11),
                (0.25, -0.25), (0.17, -0.57), (-0.12, -0.79), (-0.41, -0.58)]
        shape("Kite shield rim", kite, -0.285, 0.125, gold, guard)
        shape("Shield enamel", [(-0.12 + (x + 0.12) * 0.84, -0.39 + (z + 0.39) * 0.82)
                                for x, z in kite], -0.303, 0.06, cloth, guard)
        if enemy:
            shape("Shield gash", [(-0.25, -0.22), (-0.16, -0.23), (-0.09, -0.36), (0.01, -0.39),
                  (0.05, -0.58), (-0.08, -0.43), (-0.17, -0.39)], -0.315, 0.02, edge, guard)
        else:
            shape("Shield inlaid cross", [(-0.165, -0.22), (-0.072, -0.22), (-0.072, -0.33),
                  (0.045, -0.33), (0.045, -0.41), (-0.072, -0.41), (-0.072, -0.60),
                  (-0.165, -0.60), (-0.165, -0.41), (-0.29, -0.41), (-0.29, -0.33),
                  (-0.165, -0.33)], -0.315, 0.02, edge, guard)

    cam = art.camera(scene, (4.3, -8.3, 3.5), (0.16 if fallen else 0, 0, 1.28),
                     5.9 if cinder else 5.45 if fallen else 4.27 if period_worker else 3.96 if role else 3.48)
    walking_prefix = role or "BoardHero"
    boss_prefix = "FalseWitness" if witness else "Cinder" if cinder else "Angel"
    boss_name = "FalseWitness" if witness else "CinderHerald" if cinder else "FallenAngel"
    attack_name = boss_prefix + "Swing" if fallen else role + ("Attack" if enemy else "Swing") if role else "Swing"
    guard_name = role + "Guard" if role else "Shield"
    actions = {
        attack_name: [
            (0, 16, -16), (11, 63, -12), (5, 170, -16), (-12, -105, -35),
            (-7, -44, -55), (0, 16, -16)],
    }
    if role and not enemy:
        actions[attack_name] = actions[attack_name][0:4]
        actions[guard_name] = [(0, 16, -16), (10, 12, -16), (0, 16, -16)]
    if not fallen and not role:
        actions[guard_name] = [(0, 16, -16)] + [(tilt, 12, -16) for tilt in (5, 10, 9, 4, 0)]
    fall_name = boss_prefix + "Fall" if fallen else role + ("Defeat" if enemy else "Fall") if role else "WarriorFall"
    hit_name = boss_prefix + "Hit" if fallen else role + "Hit" if role else "WarriorHit"

    def pose(lean=0, sword_y=16, sword_x=-16, block_angle=0, fall=0, stride=0, flare=0, attack=0):
        body.location = (-0.006 * fall, 0, abs(stride) * 0.025 + 0.0047 * fall)
        body.rotation_euler = (0, math.radians(fall + lean), math.radians(lean * 0.7))
        head.rotation_euler.y = math.radians(-lean * 0.35)
        weapon.rotation_euler = tuple(map(math.radians, (sword_x + stride * 15, sword_y, -7)))
        guard.location = (-0.39 + block_angle * 0.0032, -0.01 - block_angle * 0.003, 1.65 + block_angle * 0.0015)
        guard.rotation_euler = tuple(map(math.radians, (-24 - block_angle * 0.24 - stride * 13,
                                                        -13 + block_angle * 0.52, 13)))
        for hip, direction in zip(hips, (-1, 1)):
            hip.rotation_euler.x = math.radians((29 * stride + lean * 0.43) * direction)
        for wing, side in zip(wings, (-1, 1)):
            wing.rotation_euler = tuple(map(math.radians, (fall * 0.36, side * (-flare + fall * 0.48),
                                                           side * (14 - flare * 0.5))))
        for index, segment in enumerate(whip):
            def point(step):
                t = step / len(whip)
                angle = t * math.tau * 1.1
                coil = Vector((0.08 + 0.22 * math.sin(angle), -0.15, -0.64 - 0.19 * (1 - math.cos(angle))))
                lash = Vector((0.08 + 0.32 * t, -0.15 - 1.37 * t, -0.64 + 0.23 * math.sin(math.pi * t)))
                return coil.lerp(lash, attack)
            art.position_segment(segment, point(index), point(index + 1))

    def key(frame):
        for item in (body, head, weapon, guard, *hips, *wings, *whip):
            for channel in ("location", "rotation_euler", "scale"):
                item.keyframe_insert(data_path=channel, frame=frame)

    clips = {}
    for name, poses in actions.items():
        start = 1 + 10 * len(clips)
        clips[name] = range(start, start + len(poses))
        for index, (frame, (lean, swing, lift)) in enumerate(zip(clips[name], poses)):
            guard_lift = ((0, 64, 0) if role else (0, 33, 64, 62, 31, 0))[index] if name == guard_name else 0
            if weapon_kind == "bible" and name == attack_name:
                guard_lift = (0, 38, 65, 0)[index]
                swing, lift = 16, -16
            if weapon_kind == "pitch":
                guard_lift = (0, 31, 63, 73, 24, 0)[index]
                swing, lift = 16, -16
            if weapon_kind == "torch":
                swing, lift = (154, 161, 162, -120, -52, 154)[index], (-9, -28, -18, -65, -44, -9)[index]
            if weapon_kind == "bow":
                swing, lift = (16, 31, 35, 29, 21, 16)[index], (-16, -56, -76, -54, -35, -16)[index]
            if weapon_kind == "whip" and name == attack_name:
                swing, lift = (16, 44, -53, 16)[index], (-16, -21, -65, -16)[index]
            pose(lean, swing, lift, block_angle=guard_lift, flare=(0, 10, 21, 24, 13, 0)[index],
                 attack=(0, 0.27, 1, 0)[index] if whip and name == attack_name else 0)
            key(frame)

    falls = (0, 10, 24, 20, 8) if enemy else (0, 19, 48, 84) if role else (0, 13, 28, 49, 70, 84)
    clips[fall_name] = range(31, 31 + len(falls))
    for frame, tilt in zip(clips[fall_name], falls):
        pose(sword_y=16 + tilt * 0.45, fall=tilt)
        if fallen:
            body.location.z += max(0, tilt - 49) * 0.014
        key(frame)
    clips[hit_name] = range(41, 44)
    for frame, tilt in zip(clips[hit_name], (13, 8, 2)):
        pose(-tilt, sword_y=16 + tilt * 1.8, flare=tilt * 0.9)
        key(frame)
    if not fallen:
        clips[walking_prefix + "Walk"] = range(51, 57)
        for index, frame in enumerate(clips[walking_prefix + "Walk"]):
            phase = index * math.tau / 6
            if weapon_kind == "torch":
                pose(sword_y=154, sword_x=-9, stride=math.cos(phase))
            else:
                pose(stride=math.cos(phase))
            body.location.z = abs(math.sin(phase)) * 0.058
            if scarf:
                scarf.rotation_euler.y = math.sin(phase) * 0.16
                scarf.keyframe_insert(data_path="rotation_euler", frame=frame)
            key(frame)

    scene.frame_end = 43 if fallen else 56
    scene.timeline_markers.new("Idle / Attack", frame=1)
    if not fallen:
        scene.timeline_markers.new("Shield", frame=11)
        scene.timeline_markers.new("Board walk", frame=51)
    scene.timeline_markers.new("Defeat", frame=31)
    scene.timeline_markers.new("Hit recoil", frame=41)
    scene.render.resolution_x = scene.render.resolution_y = 160
    scene.frame_set(1)
    if not board_only and not fall_only:
        art.save(boss_name if fallen else model_name if role else "FutureWarrior")
    if not board_only:
        for name, frames in clips.items():
            if name == walking_prefix + "Walk" or (fall_only and name != fall_name):
                continue
            for index, frame in enumerate(frames):
                art.render(scene, f"{name}_{index:02d}", frame)
    if fall_only:
        return

    scene.render.resolution_x = scene.render.resolution_y = 112
    cam.data.ortho_scale = 4.4 if fallen else 3.90 if weapon_kind == "torch" else 3.30 if role else 2.90
    if weapon_kind == "torch":
        cam.location += cam.rotation_euler.to_matrix() @ Vector((0, 0.20, 0))
    if fallen:
        art.render(scene, "Board" + boss_name, 1)
    else:
        art.render(scene, walking_prefix + ("" if enemy else "Idle"), 1)
        for index, frame in enumerate(clips[walking_prefix + "Walk"]):
            art.render(scene, f"{walking_prefix}Walk_{index:02d}", frame)
    if board_only:
        return

    scene.render.resolution_x = scene.render.resolution_y = 384
    scene.display.render_aa = "16"
    art.camera(scene, (3.1, -8.8, 2.85), (0, 0, 1.58 if period_worker else 1.89),
               2.82 if period_worker else 2.48 if fallen else 1.95)
    folder = art.UNITY.parent / "Encounters" if fallen or enemy else art.UNITY
    name = (boss_name if fallen else model_name if role else "FutureWarrior") + "Portrait"
    art.render(scene, name, 1, folder)


def release_art(art, noah=False, abraham=False):
    """Render the period clothing and the shadow released from a possessed human."""
    civilians = (
        ("BoardWarrior", "Field worker", (0.29, 0.14, 0.075), (0.77, 0.47, 0.26)),
        ("BoardBowman", "Shepherd", (0.27, 0.32, 0.15), (0.62, 0.34, 0.21)),
        ("BoardProphet", "Farmer", (0.44, 0.26, 0.12), (0.79, 0.52, 0.31)),
        ("BoardThug", "Herdsman", (0.31, 0.22, 0.19), (0.60, 0.33, 0.20)),
    )
    if noah or abraham:
        roster = NOAH_ROLES if noah else {key: value for key, value in ABRAHAM_ROLES.items() if key != "BoardAbrahamDisguise"}
        civilians = tuple((prefix, data[0], tuple(value / 255 for value in data[2]),
                           (0.62 + index * 0.027, 0.35 + index * 0.025, 0.21 + index * 0.021))
                          for index, (prefix, data) in enumerate(roster.items()))
    for prefix, name, fabric, complexion in civilians:
        scene = art.clear_scene()
        scene.view_settings.view_transform = "Standard"
        scene.render.resolution_x = scene.render.resolution_y = 160
        root = art.pivot(name, (0, 0, 0))
        cloth = art.material("Dyed wool", fabric)
        linen = art.material("Raw linen", (0.65, 0.51, 0.34))
        skin = art.material("Skin", complexion)
        hide = art.material("Sandal leather", (0.18, 0.075, 0.036))
        art.box("Linen tunic", (0, 0.04, 1.31), (0.66, 0.48, 0.71), linen, 0.09, root)
        plate("Woven skirt", [(-0.35, -0.19, 1.13), (0.33, -0.19, 1.13),
              (0.44, -0.19, 0.57), (-0.42, -0.19, 0.59)], 0.46, cloth, root)
        art.box("Rope belt", (0, -0.01, 1.15), (0.70, 0.51, 0.074), hide, 0.024, root)
        plate("Shoulder wrap", [(-0.39, -0.27, 1.57), (-0.23, -0.27, 1.75), (0.24, -0.27, 1.72),
              (0.32, -0.27, 1.49), (-0.03, -0.27, 1.33)], 0.07, cloth, root)
        art.box("Face", (0, -0.02, 1.91), (0.39, 0.37, 0.39), skin, 0.08, root)
        if prefix in ("BoardBowman", "BoardProphet"):
            art.box("Linen head wrap", (0, 0.025, 2.09), (0.48, 0.46, 0.20), linen, 0.075, root)
            art.box("Head wrap band", (0, -0.20, 2.075), (0.45, 0.075, 0.064), cloth, 0.018, root)
        else:
            art.box("Hair", (0, 0.038, 2.08), (0.43, 0.42, 0.20), hide, 0.073, root)
        if prefix == "BoardBowman":
            crook = [(0.51, -0.24, 0.15), (0.55, -0.24, 1.74), (0.64, -0.24, 1.89),
                     (0.78, -0.24, 1.89), (0.83, -0.24, 1.78)]
            for start, end in zip(crook, crook[1:]):
                piece = art.disk("Shepherd's crook", (0, 0, 0), (0, 0, 1), 0.042, 1, hide, root, 8)
                art.position_segment(piece, start, end)
        elif prefix == "BoardProphet":
            art.box("Woven basket", (0.42, -0.09, 0.99), (0.39, 0.32, 0.28), linen, 0.06, root)
            art.box("Basket rim", (0.42, -0.09, 1.12), (0.42, 0.34, 0.07), hide, 0.04, root)
        elif prefix == "BoardThug":
            plate("Herdsman's shoulder cloak", [(-0.47, 0.05, 1.54), (-0.26, 0.05, 1.75),
                  (0.18, 0.05, 1.67), (0.31, 0.05, 0.53), (-0.45, 0.05, 0.62)], 0.31, cloth, root)
        for side in (-1, 1):
            art.box("Bare lower leg", (side * 0.18, 0.025, 0.42), (0.20, 0.24, 0.55), skin, 0.043, root)
            art.box("Sandal", (side * 0.19, -0.07, 0.17), (0.23, 0.42, 0.085), hide, 0.025, root)
            art.box("Sleeve", (side * 0.38, 0.028, 1.47), (0.24, 0.29, 0.37), linen, 0.045, root)
            arm = art.box("Bare forearm", (side * 0.43, -0.09, 1.18), (0.18, 0.23, 0.34), skin, 0.038, root)
            arm.rotation_euler.x = -0.28
            art.box("Eye", (side * 0.075, -0.212, 1.94), (0.05, 0.028, 0.022), hide, 0, root)
        art.camera(scene, (4.3, -8.3, 3.5), (0, 0, 1.28), 3.96)
        art.render(scene, prefix + "Freed", 1)

    if noah or abraham:
        return
    scene = art.clear_scene()
    scene.view_settings.view_transform = "Standard"
    scene.render.resolution_x = scene.render.resolution_y = 128
    shadow = art.material("Indigo smoke", (0.095, 0.018, 0.14))
    glow = art.material("Violet edges", (0.33, 0.075, 0.39))
    ember = art.material("Cold embers", (0.82, 0.28, 0.36))
    root = art.pivot("Departing spirit", (0, 0, 0))
    def silhouette(points, color, y=0):
        plate("Smoke", [(x, y, z) for x, z in points], 0.08, color, root)
    silhouette([(-0.13, 0.8), (-0.46, 1.32), (-0.51, 1.68), (-0.35, 1.52),
                (-0.22, 1.90), (0, 1.72), (0.21, 1.92), (0.34, 1.55),
                (0.55, 1.73), (0.52, 1.27), (0.21, 0.87), (0.11, 0.27),
                (-0.19, 0.10), (-0.03, 0.48)], shadow)
    for side in (-1, 1):
        silhouette([(side * x, z) for x, z in ((0.18, 0.73), (0.68, 1.16), (1.11, 1.79),
                    (0.62, 1.57), (0.79, 1.97), (0.36, 1.56), (0.33, 1.12))], glow, 0.08)
        silhouette([(side * x, z) for x, z in ((0.038, 1.38), (0.29, 1.49),
                    (0.22, 1.34), (0.075, 1.29))], ember, -0.038)
    art.camera(scene, (0, -8, 2.1), (0, 0, 1.11), 2.72)
    art.render(scene, "DepartingSpirit", 1)
