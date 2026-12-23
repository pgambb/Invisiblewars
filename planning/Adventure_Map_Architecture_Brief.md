# Adventure map architecture redesign - supplied brief

Recorded 23 December 2026. Historical supplied brief below, preserved verbatim. Subsequent authorization: Peter approved beginning the Genesis update after release 77 was checked in; the original investigation-only restriction has been superseded by that instruction. See [standing map guidance](Adventure_Map_Standard.md) and [completed assessment](Genesis_Map_Architecture_Assessment.md).

---

Adventure Map Architecture Redesign
1. Objective
We need to improve the adventure board generation system throughout Invisible Wars.

This is a global architectural improvement applicable to all existing and future adventure boards.

The current system appears to generate nine environmental illustrations arranged in a 3×3 configuration. Movement spaces and connecting lines are subsequently drawn over these illustrations.

While the environmental artwork looks beautiful, the movement system frequently creates paths that cross buildings, trees, walls, archways, cliffs and other obstacles.

We need to create a system where the environment and movement paths are designed together, creating the appearance of an immersive, explorable RPG landscape while preserving our underlying tabletop movement mechanics.

Maintain the current illustrated environmental art style, camera perspective and overall visual quality.
2. Design philosophy
The adventure layout should determine the environmental design.

Establish the following elements before generating or placing environmental artwork.
- Starting location.
- Final destination.
- Mandatory story locations.
- Primary roads.
- Secondary roads.
- Branching intersections.
- Optional exploration routes.
- Dead ends.
- Hidden paths.
- Dangerous shortcuts.
- Rivers and crossings.
- Mountain passes.
- Villages and settlements.
- Resting locations.
- Merchant locations.
- Treasure locations.
- Enemy patrol routes.
- Boss and sub-boss locations.
Environmental artwork and objects must accommodate the resulting adventure layout.
3. Separate logical movement from visual presentation
Retain the underlying node-based movement system.

Each movement space should maintain its existing gameplay functionality, including movement costs, encounters, special events and connections.

However, introduce independent visual positioning and curved traversal paths.

Each movement connection should support:
- Starting node.
- Destination node.
- Intermediate path control points.
- Curved traversal.
- Movement cost.
- Terrain classification.
- Traversal restrictions.
- Encounter triggers.
- Exploration visibility.
Use Unity splines, Bézier curves or an equivalent appropriate system to create natural movement paths.

Characters should physically follow the road between connected spaces.

A curved road connecting two ordinary movement spaces should still consume one movement point.

Do not change the existing dice movement economy.
4. Layered environmental architecture
Investigate and design a layered 2.5D environmental system.

Separate environmental components into independently controlled rendering layers.
Layer 1 — Base terrain
- Grasslands.
- Sand.
- Dirt.
- Rocky ground.
- Agricultural terrain.
- Desert terrain.
Layer 2 — Geography
- Mountains.
- Cliffs.
- Rivers.
- Lakes.
- Ravines.
- Waterfalls.
- Hills.
Layer 3 — Roads and traversal
- Winding dirt roads.
- Village streets.
- Cobblestone paths.
- Mountain trails.
- Forest paths.
- Desert caravan routes.
- Bridges and crossings.
Layer 4 — Structures
- Houses.
- Walls.
- Gates.
- Archways.
- Shepherd tents.
- Wells.
- Merchants.
- Inns.
- Altars.
- Biblical landmarks.
Layer 5 — Environmental decoration
- Trees.
- Bushes.
- Rocks.
- Flowers.
- Crops.
- Fences.
- Grass.
- Wooden carts.
- Barrels.
- Livestock.
Layer 6 — Interactive gameplay objects
- Treasure chests.
- Encounter locations.
- NPCs.
- Traps.
- Story objects.
- Collectibles.
Layer 7 — Characters
- Player characters.
- Roaming enemies.
- Nighttime supernatural creatures.
- Friendly characters.
Layer 8 — Atmospheric effects
- Weather.
- Rain.
- Wind.
- Environmental particles.
- Daylight and nighttime lighting.
- Moving shadows.
Layer 9 — Exploration concealment
- Existing exploration visibility system.
- Concealed territory.
- Progressive discovery.
- Visibility boundaries.
Layer 10 — User interface
Preserve all existing HUD elements and Arrange UI functionality.

Support appropriate depth sorting so characters can pass behind trees, underneath archways and through settlement gates.
5. Natural road generation
Replace the appearance of straight connecting lines with actual environmental roads and trails.

Roads must:
- Curve naturally through the landscape.
- Navigate around buildings.
- Avoid trees and large rocks.
- Follow mountain passes.
- Cross rivers using designated bridges or fords.
- Enter settlements through designated entrances.
- Respect walls, fences and impassable terrain.
- Connect accurately to interactive destinations.
- Maintain consistent perspective and scale.
Use textured spline-based road rendering or an equivalent solution that integrates naturally with the illustrated terrain.

Roads should have irregular edges, slight width variation, worn surfaces and surrounding vegetation.

The player should be able to identify a traversable route by looking at the environmental artwork.
6. Movement space redesign
Retain the logical movement spaces while reducing the visibility of the current hexagonal overlay.

Investigate replacing ordinary movement spaces with subtle environmental markers such as:
- Weathered circular stepping stones.
- Small engraved stones.
- Subtle bronze or gold borders.
- Ground-level markers integrated into the road.
Ordinary spaces should remain visually understated.

When a player rolls the movement die:
- Illuminate eligible visible movement spaces.
- Highlight the planned route.
- Display subtle golden footsteps or traveling illumination along the selected road.
- Clearly identify branching decisions.
- Highlight the selected destination.
- Remove unnecessary highlighting after movement concludes.
Preserve existing movement selection, undo, confirmation and end-turn functionality.
7. Environmental placement restrictions
Introduce a placement validation system that understands traversable and non-traversable regions.

Environmental objects should support appropriate placement information, including:
- Physical footprint.
- Traversal exclusion area.
- Visual bounds.
- Ground anchor.
- Depth sorting position.
- Entrance location.
- Permitted terrain.
- Road clearance.
- Scale restrictions.
Reserve sufficient clearance around roads for character movement.

Buildings and environmental decorations must never be generated directly over required movement corridors unless they are intentionally traversable structures.

Bridges must align with both approaches to the road and span the corresponding water crossing.

Archways should support appropriate foreground and background rendering so characters visibly walk underneath them.
8. Reusable environmental asset library
Investigate using ImageGen to generate reusable environmental assets with transparent backgrounds.

Establish a consistent visual standard for:
- Camera perspective.
- Viewing angle.
- Environmental lighting.
- Artistic detail.
- Color palette.
- Ground contact.
- Relative scale.
- Shadow direction.
Create a reusable library of terrain textures, architecture, vegetation, geographical features and environmental decorations.

Assets should be reusable across multiple boards where historically and geographically appropriate.

Avoid generating modern structures, medieval European castles or unrelated fantasy architecture within ancient biblical settings.

The existing 3×3 environmental image system may remain useful for generating base terrain, provided that baked-in obstacles do not conflict with movement routes.

Evaluate whether this hybrid approach is appropriate before replacing the existing implementation.
9. Exploration concealment — Critical requirement
The existing cloud-like covering on the adventure board is an intentional exploration mechanic.

Its purpose is to restrict how far the player can see and require physical exploration to discover the adventure map.

This is an exploration visibility system. It is independent of atmospheric fog, weather, lighting and environmental decoration.

Preserve the existing exploration rules and visibility distances.

Players must discover the following through exploration:
- Movement paths.
- Intersections.
- Alternate routes.
- Dead ends.
- Bridges.
- Settlements.
- Geographic features.
- Merchants.
- Enemies.
- Treasure.
- Story locations.
- Boss locations.
The system must conceal undiscovered portions of every relevant environmental layer.

A road should visibly disappear into concealed territory without revealing where it leads.

Ensure that:
- Zooming out cannot expose undiscovered territory.
- Camera movement cannot bypass exploration restrictions.
- Movement previews cannot expose unauthorized destinations.
- Enemy indicators cannot reveal concealed enemies.
- Environmental objects cannot unintentionally reveal hidden paths.
- Tooltips cannot expose undiscovered information.
- Concealment updates correctly during movement.
- Existing previously discovered territory rules remain unchanged.
- Save and load operations preserve exploration progress.
Do not introduce new exploration mechanics, visibility bonuses or class-specific visibility changes during this redesign.
10. Maintain procedural replayability
Separate permanent geography from randomized adventure content.

Where appropriate, allow the following to vary between playthroughs:
- Enemy placement.
- Enemy patrols.
- Treasure placement.
- Random encounters.
- Special events.
- Merchant appearances.
- Hidden rewards.
- Nighttime creatures.
- Optional objectives.
Preserve existing procedural generation capabilities.

Investigate whether road layouts can also be procedurally generated from predefined geographical constraints without sacrificing environmental quality or narrative reliability.

Use deterministic generation seeds where appropriate.
11. Board-specific environmental identities
Each existing adventure board should retain its unique geographical and narrative identity.

Genesis

Untamed wilderness, primitive settlements, rivers, agricultural clearings and natural trails.

Noah

Ark construction areas, forests, lumber yards, farming settlements, construction roads and supply routes.

Abraham

Rolling highlands, grazing lands, shepherd encampments, ancient wells, caravan routes and mountainous terrain.

Jacob and Esau

River valleys, wilderness crossings, mountain passes and winding roads.

Joseph

Ancient Egyptian settlements, cultivated farmland, irrigation canals, marketplaces and desert caravan routes.

Moses — Red Sea

Desert terrain, rocky cliffs, Israelite encampments, escape corridors and the existing scripted sea crossing.

Moses — Mount Nebo

Mountainous wilderness, steep trails, switchbacks, rocky passes and the existing race mechanics.

Preserve all existing scripted events, story progression and biblical objectives.
12. Adventure Map Editor
Investigate creating a dedicated Unity Editor tool for designing and maintaining adventure boards.

The editor should allow me to visually perform the following tasks without modifying source code:
- Create a new adventure board.
- Load an existing board.
- Import environmental artwork.
- Place movement nodes.
- Move existing nodes.
- Connect and disconnect nodes.
- Adjust curved path control points.
- Paint or generate roads.
- Place environmental assets.
- Move, rotate, resize and remove decorations.
- Define impassable terrain.
- Define building entrances.
- Place bridges and gates.
- Assign interactive locations.
- Configure encounter locations.
- Configure enemy patrol routes.
- Place mandatory story objectives.
- Preview exploration concealment.
- Preview daytime and nighttime conditions.
- Simulate movement.
- Validate the adventure layout.
- Save and reload board configurations.
- Support undo and redo.
The editor should also provide a diagnostic overlay that displays the underlying movement graph, node identifiers, obstacle boundaries and traversal corridors.

These diagnostic elements must remain hidden during normal gameplay.
13. Automated map validation
Develop a proposed validation system capable of identifying:
- Disconnected movement nodes.
- Unreachable objectives.
- Roads crossing buildings.
- Roads crossing impassable terrain.
- Roads crossing rivers without valid crossings.
- Misaligned bridges.
- Overlapping structures.
- Inaccessible merchants.
- Inaccessible treasure.
- Invalid enemy spawn locations.
- Unintended route shortcuts.
- Exploration visibility leaks.
- Invalid story progression.
- Excessively long or short adventure routes.
Include the ability to simulate multiple board seeds and evaluate route accessibility and expected movement distances.
14. Environmental animation support
Design the architecture to support future environmental animation, including:
- Flowing rivers.
- Waterfalls.
- Moving tree branches.
- Swaying vegetation.
- Flickering campfires.
- Chimney smoke.
- Grazing livestock.
- Flying birds.
- Illuminated windows during nighttime.
- Moving cloud shadows.
- Environmental changes associated with story progression.
These features should remain independent of the exploration concealment system.
15. Initial prototype
After completing the architectural investigation, propose an isolated prototype board called Adventure Map Sandbox.

The prototype should contain:
- Approximately 20–30 movement spaces.
- A starting shepherd encampment.
- A winding primary road.
- At least three branching intersections.
- A village containing several buildings.
- A merchant.
- A river.
- A functional stone bridge.
- A mountain pass.
- A forest.
- A hidden treasure.
- An optional encounter.
- A roaming enemy.
- A final destination.
- Existing dice-based movement.
- Existing exploration concealment.
- Existing camera controls.
Use the supplied concept image as the visual quality target.

The prototype should be accessible independently without modifying existing campaign boards or player saves.
16. Initial assignment — Investigation only
Before implementing this redesign, inspect the existing Unity project and report the following:
1. How the existing adventure boards are generated.
2. How the nine environmental images are created, assembled and rendered.
3. How movement nodes and connections are generated.
4. How character traversal is currently animated.
5. How exploration visibility and discovery are calculated.
6. How interactive objects and enemy locations are assigned.
7. Which existing systems can be preserved.
8. Which systems require modification.
9. Which systems require replacement.
10. Whether a layered 2.5D architecture is practical within the current project.
11. Whether Unity splines, custom curves or another solution would be most appropriate.
12. How environmental assets should be generated and managed.
13. How existing boards could be migrated individually.
14. Expected performance, memory and build-size implications.
15. Recommended architecture for the Adventure Map Editor.
16. Recommended development phases and dependencies.
17. Any limitations or alternative approaches that could produce a better visual outcome.
Identify relevant existing source files, methods, classes and asset-generation pipelines.

Exercise independent engineering judgment. If a different architecture can achieve the intended visual quality, reliable pathing and exploration experience more effectively, explain the alternative and its tradeoffs.

Do not begin replacing the existing campaign maps or implementing the proposed architecture yet.

Return a comprehensive architectural assessment and recommended implementation plan for review.