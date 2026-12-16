"""Render the six grove guardians beating their wings from their original Blender rigs."""
from pathlib import Path
from math import cos, radians, tau
import bpy

root = Path(__file__).resolve().parents[2]
output = root / "Invisible Wars/Assets/Content/Resources/PrototypeArt"
for name in ("EarthSentinel", "FurnaceHerald", "DustWitness", "BriarSower", "RimeBearer", "StormAccuser"):
    bpy.ops.wm.open_mainfile(filepath=str(root / "art/blender/crossing" / (name + ".blend")))
    wings = [o for o in bpy.context.scene.objects if o.type == "EMPTY" and o.name.startswith("Wing")]
    assert len(wings) == 2, name
    for frame in range(8):
        beat = cos(tau * frame / 8)
        for wing in wings:
            side = 1 if wing.location.x > 0 else -1
            wing.rotation_euler.y = side * radians(8 + 26 * beat)
            wing.rotation_euler.z = side * radians(12 * beat)
        bpy.context.scene.render.filepath = str(output / f"{name}Flight_{frame:02}.png")
        bpy.ops.render.render(write_still=True)
