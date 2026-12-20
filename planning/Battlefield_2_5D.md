# 2.5D battlefield and cast

## Work order

1. Establish depth, contact and readability in The Construct. Cap each side at four. Use the same stage in the campaign.
2. Refresh the Prodigal Son, his aid and equipment, then the Minister, Màiri Fraser (the Scholar) and the Archaeologist. Preserve Elias and the angels as visual references.
3. Update common foes, specialist enemies, travel actors and rescued NPCs. Reuse the actor art on the map.
4. Supply seven chapter plates and review day, night, weather, bosses, melee and altar defense at three resolutions.

## Implementation

- [x] Reuse BattleStage and its timing, warning and contact controllers. Preserve combat rules. Drive illumination with current Faith and Fear.
- [x] Sample sky, scenery, ground and foreground from one painted plate per chapter with feathered bands. Actors and effects form the fifth layer. Include sway, parallax, dust, night grading and Noah rain.
- [x] Mirror foot positions for a single unit, diagonal pair, triangle and staggered four. Use contact shadows, depth scaling, melee travel and wing clearance. The 3v3 and 4v4 previews exercise placement only. The altar encounter retains its own targeting and three spirits.
- [x] Keep the HUD separate and expose compact enemy health with expandable details.
- [x] Keep editable Blender sources and a [visual review](../art/blender/Cast/Review.html). The map uses refreshed actors on existing terrain.
- [ ] Human review of every equipment variant in motion, especially scarf, weapon contact, skirt and wing clearance. Check HUD placement with custom player layouts.

## Reproduction

From the repository root run Blender in background mode with `-P art/blender/cast_upgrade.py -- GROUP` for each group in order. Use `heroes foes workers egypt runners strikes travel civilians portraits zones legacy kick`, then `python art/blender/publish_cast.py`. Review in Unity with `InvisibleWars.Editor.CombatVisualReview.Run`.

## Environment options

| Chapter | Examples |
| --- | --- |
| Genesis | Meadow, forest clearing, riverbank |
| Noah | Timber yard, muddy work site, approaching storm |
| Abraham | Desert valley, shepherd camp, rocky hills |
| Jacob | Moonlit river crossing, mountain pass |
| Joseph | Egyptian courtyard, grain storehouse, caravan road |
| Moses | Egyptian ruins, desert camp, divided Red Sea |
| Mount Nebo | Mountain ledge, plateau, distant Promised Land |

## Asset preparation

Keep actor renders transparent. Preserve the Blender ground origin, reference height, weapon contacts and free space for scarf, wings and equipment. Use a fixed projected ground origin for each clip instead of recentering on the visible silhouette. Validate the apparent camera angle in The Construct before deciding which models to render again.
