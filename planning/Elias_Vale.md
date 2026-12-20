# Elias Vale | Future Knight

Use the Fallen Angel and Elias Vale as the quality references for the five playable classes. Preserve each class silhouette and equipment identity. See [battlefield planning](Battlefield_2_5D.md) for the deferred environment brief.

## Source and reproduction

Open [Elias.blend](../art/blender/Elias/Elias.blend) or [the review gallery](../art/blender/Elias/Review.html). The Blender timeline has marked takes. Two independently keyed scarf tails follow the torso. The shield follows the left grip and the sword follows the right. The Unity battle image mirrors the render.

Use Blender 4.2 from the repo root. Run the two batches in order with Unity closed. The second batch combines their shield and sword contacts. The old future_warrior_equipment.py generates the legacy look and would overwrite these textures.

```
blender -b -P art/blender/elias.py -- full0
blender -b -P art/blender/elias.py -- full1
```

The rig stands five modeling units tall. The orthographic battle camera spans 8.56 units. Ground at Blender (0,0,0) projects near (0.537,0.216) in bottom-left texture coordinates or (0.463,0.216) after horizontal reflection. Do not use scarf or sword bounds as a floor reference. The blade arcs down through Attack_05 at 430 ms. Guard_03 sets shield contact. Existing damage, equipment rules and abilities are unchanged.

The combat shader EliasFaith uses per-frame masks. Red marks eyes and crystal, green the sword, blue the cross and magenta armor trim. Tune glow, radiance and speed in the shader properties. The live Faith fraction controls brightness. Reduced motion holds the seam wave still. The map and portrait use the base lighting.

## Future visual ranks, pending design

| Rank | Direction |
| --- | --- |
| +0 | Concept armor |
| +1 | Reinforced shoulder and forearm plates |
| +2 | Gold detailing and engraved shield |
| +3 | Illuminated seams and enhanced blade |
| +4 | Radiant cross and elaborate celestial armor |
| +5 | Complete Armor of God with flowing holy energy |

These are future visual goals. Current equipment still selects combinations of base or tempered sword, standard or reinforced armor and heater or round shield.
