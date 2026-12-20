# 2.5D battlefield | deferred design brief

Requested after the Elias Vale review. Keep the existing battlefield until a separate implementation request. Use the supplied forest clearing and altar defense concept for composition. Keep the new frogs, stone altar, angels and heroes even where the mockup shows earlier designs.

## Construct prototype checklist

- [ ] Inspect BattleStage, CelestialStage, EliasStage, AltarSiegeView, the warning and contact controllers and the configurable UI before choosing a renderer. Keep every combat calculation, ability, initiative rule, question, animation trigger and day/night transition intact.
- [ ] Use a fixed composition suggesting a 15–25 degree downward view. Keep the horizon 20–25% from the top and roughly 70% open ground. Support per-board artwork in five independent layers, ordered sky and mountains, scenery and vegetation, perspective ground, combatants and effects, foreground framing.
- [ ] Use haze, terrain color variation, exposed earth, small stone clusters, grass and environmental shadows. Scale detail down toward the horizon. Keep fighting lanes clear. Add subtle cloud drift, swaying vegetation, dust, weather and parallax. Consider a slight camera push for critical strikes or boss specials, respecting reduced motion.
- [ ] Use normalized foot anchors. Test front, middle and rear scales of 100%, 90% and 80%. Draw nearer units last. Use a centered single enemy, diagonal pair, triangular trio and staggered groups of four or five. Reserve wing clearance for larger bosses.
- [ ] Give every combatant a soft contact shadow on the ground plane. Change size and opacity with elevation and keep the ground point separate from hovering or jumping. Follow curved or diagonal melee paths, interpolating size and draw order with depth. Return to the original slot after recovery.
- [ ] Keep UI independent. Attach compact HP bars and target indicators overhead. Expose details, Fear and intentions on hover or selection. Keep important warnings readable. Include the altar as a separate target.
- [ ] Before campaign use, capture single enemy, three enemies, Fallen Angel, altar defense, active melee, day and night in The Construct at 1280x720, 1920x1080 and 1024x768.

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
