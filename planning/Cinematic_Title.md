# The Threshold | Cinematic title review

The [Unity recording](../work/title/title6/Invisible-Wars-Threshold.mp4) shows work completed after release 96. Its footer inherits the last build's version. The portable release 96 still opens with the earlier title.

## Current title cast

The title and main menu now show all seven heroes. Drubles rests at the base of the right pillar with planted boots and his hook on the floor. The seated idle uses his existing articulated rig and occasionally turns his head toward the group. Reduced motion uses the seated still. The title uses one 1536 ? 768 atlas with 32 frames. Its source PNG adds approximately 0.55 MB to the project. The imported build and ZIP deltas have yet to be measured.

Recreate the atlas with Blender 4.2 using `-b -P art/blender/Watchman/title_rest.py -- all`. The editable scene stays in `art/blender/Watchman/TitleRest.blend`. Run the Unity graphics review `InvisibleWars.Editor.CombatVisualReview.TitleWatchmanProof` for the seat, glance, reflection, reduced motion and menu. [Title glance](../work/WatchmanTitleReview/drubles-title-glance.png) ? [Main menu](../work/WatchmanTitleReview/drubles-main-menu.png)

## Watching the sequence

The first 16 seconds reveal the hall, conduits, rings, vortex, heroes, logo and tagline. The recording then holds the title for 94 seconds. Look inside the ring around 0:40, 0:58, 1:16 and 1:32. The violet presence appears around 1:46. The review advances to the main menu at 1:50. See the [idle frame](../work/title/title6/frame-0384.png) and [menu](../work/title/title6/frame-2664.png).

The capture runs the Unity stage at 24 frames per second with a fixed random seed. The editor mixes the active clips at their scheduled levels and pitches into a stereo track. Real load times and event timings vary. The player can press a key, mouse button or gamepad button to skip while loading. Once ready, a press opens the menu immediately. F8 toggles reduced motion and saves the preference. The existing story motion restriction takes priority.

## Integration

- The campaign controller exposes the tagline and seven sound levels under Cinematic title. The mix uses existing project effects and honors the music volume and mute setting. Campaign music and story cues keep their previous owners.
- StartupLoadingView asynchronously requests the art and ten banks, then stages normal board setup. Portal segments use resource progress where available. The frame uses a moving light while the remaining work has no measurable total. History and campaign setup reuse the ordered catalog. Run TitleCatalog when adding or renaming a bank.
- Assets/Resources/Threshold contains the clean hall, transparent insignia, shaders and five Blender atlases. HallLight masks the moving sky, fabric, machinery and inner visions separately, retaining fixed supports. The five heroes share the floor with their shadows and mirrored silhouettes. Narrow screens crop the side bays. Ultrawide screens keep the full height with dark side margins.
- The first story page and the internal Construct backdrop use Prologue.png, a clean capture of the same group. The original Story/Threshold source remains available. Story text, narration and the Threshold cue are unchanged.
- Arrange UI includes Title menu. New game and Load game share the same drawing method with the preview. Importing an 18-position layout appends a centered menu without moving the other windows.

## Reproducing the checks

From the repository root use Blender 4.2 with `-b -P art/blender/title_watch.py -- all` to regenerate the five atlases from the project's equipment models. The final argument `proof` renders preview poses.

Use Unity 6000.3.30f1 with the Invisible Wars project, a fresh IW_VISUAL_REVIEW_DIR and `-batchmode -force-d3d11 -buildTarget Win64 -executeMethod InvisibleWars.Editor.CombatVisualReview.TitleProof`. The play mode reviews exit themselves. Substitute TitleFilm for the MP4 or TitleCatalog for the resource order check. The script art/blender/inspect_threshold.py decodes the movie for inspection.

- [Recorded run](../work/title/title6.log) and [audio check](../work/title/soundcheck.log). The opening, hero movement, visions, violet reaction and menu were inspected from the encoded movie.
- [Follow-up review](../work/title/title10.log) covers early skip, virtual keyboard, mouse and gamepad presses, reduced motion, menu callbacks, old layout import and 80%, 100% and 150% sizing. It also writes ThresholdWatch.png for the prologue. Physical controller and standalone title testing remain for the next playable build.
- [Catalog check](../work/title/title11.log) compares all ten resources against Unity's full scan in the same order.
- [Campaign migration](../work/title/title12.log) exercised class powers, aid and all seven boss handoffs with staged encounters. This check does not measure encounter difficulty.
