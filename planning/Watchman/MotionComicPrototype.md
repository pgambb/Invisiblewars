# The Last Broadcast | Motion comic review

Peter approved this cut on 29 December 2026. The Watchman class preview and new-character introduction now use the same 95 cues. The original illustrated sequence stays available as a fallback. This decision applies only to Drubles. Release 108 is the packaged comparison baseline.

[Watch the reviewed cut or highlights](../../work/LastBroadcast/Screening/Watch.html). These local reference movies stay outside the game. Unity draws the panels at runtime and plays the existing narration.

## Review in Unity

1. The motion comic starts by default. To compare in the Editor, uncheck **Tools → Invisible Wars → Motion Comic → Use Watchman motion comic** during playback. Recheck to return at the current narration sample. The switch lasts for one Editor session.
2. In Play mode open the Watchman story from class selection. Under **Motion Comic → Preview** choose **Both escapes**, **Michael shows the vision**, or **Hook and boulder** to jump to the relevant conversation. These shortcuts operate only during the class preview, outside a fade or menu.
3. Test Pause, Back, Fast forward, Continue and Return to class. For the full handoff start a fresh Watchman. The origin follows the usual setup and precedes FirstGarden and the Genesis board.
4. For this workstation open [the local visual review](../../work/LastBroadcast/Review.html). It includes the 95 compositions, the original art for comparison, transition samples and alternate aspect ratios. Captures and logs stay in the ignored work folder. The [storyboard](../../Invisible%20Wars/Assets/Content/Resources/Story/LastBroadcastMotion.json) and [artwork record](MotionComicPrompts.md) are project sources.

## Storyboard

Clip numbers are zero-based and match the existing WatchVoice files. The caption counter in the game starts at one. The script and recorded speakers identify the angel as Michael.

| Clips | What the viewer sees | Direction |
|---|---|---|
| 0–5 | The broadcaster, his Bible, packed bags and family portrait | Establish the room, then reveal the cost of staying on air one object at a time. |
| 6–27 | The lit chat, shoes through the doorway and microphone | Move attention between the message and details only someone inside could know. Keep the messenger off camera. |
| 28–39 | Drubles and his wife flee. He is back at his keyboard. He runs alone. He is back again. | Reveal bags, face and exit on pauses in clip 31. Reverse the reading direction on clips 32 and 37. Land on the identical startled pose, keyboard and headphones each time. Echo the chat panel after each return. |
| 40–55 | Chat gives way to Michael at his shoulder and the family photograph | Reserve the physical reveal for “Fifteen.” Establish the clear family image before the vision. |
| 56–65 | Michael opens the vision. Ruins fill the frame. An aged Drubles searches a nearly erased photograph. | Follow Michael’s hand into the skyline, then the alley, the old man and finally the paper. Only faded shapes survive. Return to Michael to frame this as the enemy’s intended future. |
| 66–79 | Kneeling, hands, microphone and light | Recall the fourteen listeners through a triptych. Use light for the voice without depicting the speaker. |
| 80–97 | His wife, joined hands and the children | Hold the embrace, then return to the question and his answer. |
| 98–109 | Beyond the door, Jonah Bell, the church and the crane hook | Introduce the hook as a familiar object during the recognition exchange. |
| 110–115 | Michael and Drubles walk outside. The angel points directly at the massive grounded rock. | Leave the hook behind. Reveal the rock at 3.85 seconds in clip 110, before “Move it.” Keep it grounded throughout the wait. |
| 116–123 | The enormous stone overhead, hand contact and the Watchman commission | Show both boots and the weight above him in a fitted frame. Use the same new painting for every lift angle and the final montage. |
| 124–125 | Empty chair, lit screen, Bible and Ezekiel 33:7 | Let the room settle and keep the original fade and handoff. |

## Implementation and authoring

- `MotionComic.cs` supplies two pooled pages under the existing heading, caption and controls. Only the Watchman origin invokes the controller. The comparison switch and chapter shortcuts compile only in the Editor. Each original scene remains underneath. Missing or invalid storyboard data or an unavailable sheet leaves the original scene in place without restarting narration. Closing the origin disables and destroys the overlay.
- `MotionPanel.cs` clips textured quads directly to diagonal frames. Each crop reads the shared source texture. A separate mesh draws ink edges, brass rules and corner diamonds. Inset drift, independent crops and motes give relative depth. Characters remain painted stills. No rig or generated movie is involved.
- `LastBroadcastMotion.json` records the sequence ID, voice folder, subtitle resource, clip lengths, sheet references, named layouts and ordered beats. Each beat starts at a clip and local second. Its end is the next cue or the end of the last clip and hold. The running clip’s sample position controls reveals. The existing player owns pauses, holds, curtains, subtitles, skip, replay and scene completion. The Watchman has no separate looping hymn. No audio was added or retimed.
- Quadrant numbers run from the upper left, across then down, four per sheet. A whole image uses the first index of its sheet with `whole` enabled. Camera x and y run from the top left, z is magnification from 1. Slot edges are measured from the bottom left of the space above the caption. Lean offsets move the top corners. Delay is in seconds. Drift moves a foreground frame relative to the base painting. The poster layout keeps the full 16:9 composition above the controls.
- Edit the JSON using **Select storyboard**, then restart the preview. Use fades for held conversations, ink reveals for related details and rewind only for the two resets. Reduced motion shows settled frames and suppresses animated camera, impact and particles. The data has no dependency on combat RNG.
- For another approved introduction, bind its own clips and subtitle resource, measure pauses and mark discontinuities in place, time or a prop’s meaning first. Spend art budget on those discontinuities. Test wide and narrow framing and use the existing playback owner. Before any rollout, review the full sequence with sound and measure a separately authorized packaged build on representative hardware.

## Integrated Windows comparison

The graphics-enabled Unity review loaded the storyboard and six textures from Resources with the default setting. All 180 PNG captures matched the approved proof byte for byte. The original 126 voice files, script, painted sheets and archived sources kept their SHA-256 hashes. All ten retired texture GUIDs are preserved. No active references to those textures were found by name or GUID.

An isolated Windows campaign test build verified the preview, advancing voice clock, skip, all 126 clips and 95 cues via sample seeks, the new paintings, cleanup, FirstGarden and a fresh Genesis checkpoint. The player could not load any retired WatchOrigin texture. [Editor log](../../work/LastBroadcast/Integrated.log) · [Build log](../../work/LastBroadcast/IntegrationBuild/Build.log) · [Player log](../../work/LastBroadcast/IntegrationBuild/Player.log)

| Size in bytes | Packaged 108 | Instrumented Windows test | Change |
|---|---:|---:|---:|
| ZIP, Deflate level 6 | 1,101,470,109 | 1,102,805,053 | +1,334,944 |
| Installed files | 3,424,055,766 | 3,403,263,869 | −20,791,897 |

Both sets contained 4,990 files after DoNotShip exclusions. The test archive passed ZIP integrity verification. The build report lists three additional 4.5 MiB paintings and 30 KiB of storyboard data. Moving ten unused 3.3 MiB cartoon textures out of Resources reduced installed size. The resource payload alone accounts for 1,323,195 bytes of ZIP growth despite shrinking by 20,831,808 bytes on disk. The test build included temporary automation that was removed from the project after compilation. Its version marker reflects the local checkout. Do not distribute this test build as release 108. The regular release folders and ZIPs remain unchanged.

## Size and timing at prototype review

The reference package is Windows 108 at cea2bb81. The pre-change inventory is in `work/LastBroadcast/baseline.json`. The release build log gives the original imported estimates. For the three new textures Unity reported the same dimensions and RGB24 format as the originals. The prototype figure extrapolates from those measurements.

| Measure | Original | Prototype |
|---|---:|---:|
| Texture files sampled | 3 | 6 |
| Distinct painted views used | 11 | 19, including the existing portrait and 9 new views |
| PNG source bytes | 8,293,585 | 16,996,927 |
| Imported texture payload, estimate | 13.5 MiB | 27 MiB |
| Summed Editor texture profiler bytes | 33,043,080 | 66,086,160 |
| Narration | 126 WAVs, 25,778,900 source bytes | Same |
| Imported narration estimate | 4.09 MiB | Same |
| Extra data | None | 30,709 B storyboard, about 5.5 KiB deflated |
| New shipping assets | 0 | 0 while Editor-only |
| ZIP | 1,101,470,109 B | Same existing ZIP, estimated change 0 B |
| Installed | 3,424,055,766 B | Same existing install, estimated change 0 B |
| Recorded speech | 536.945 s | 536.945 s |
| Nominal regular playback | 644.265 s | Same holds and fades |
| Capped Editor frame interval, median / p95 | 16.67 / 16.70 ms | 16.67 / 16.71 ms on the continuous 90-cue pass |

The three new PNGs contribute 8,703,342 bytes in development. These figures describe the Editor prototype before adoption. See the integrated build comparison below. The texture profiler totals include Editor overhead and do not measure peak player memory. Loading all sheets up front is simple for this trial. Profile page-level loading before scaling up.

## Verification and limitations

- Unity 6000.3.30f1, D3D11, RTX 2070 SUPER, 60 fps target. An isolated Editor harness played the original clips and captured all 11 original scenes. The 150-frame original sample was taken at the opening.
- The initial motion version ran uninterrupted for 647.522 seconds across 38,846 frames. All 126 clips and 90 cues occurred in order, with the largest observed cue delay 21 ms. It passed cleanup, FirstGarden and Genesis checkpoint checks. Real duration includes frame scheduling and audio buffering.
- The revised pass uses sample seeks and manual page advancement for all 126 clips and 95 cues. It is a separate test from the uninterrupted pass. It exercises live comparison, reduced motion, pause, resume, fast scan, Back, replay, return to class, the three preview shortcuts and the gameplay handoff. Capture sizes include 1280×720 for every beat and selected 1024×768, 1920×1080 and 2160×900 views.
- To reproduce in a closed project set `IW_VISUAL_REVIEW_DIR` to a separate output folder for each run. Use Unity batch mode with graphics and the project’s existing isolated `InvisibleWars.Editor.CombatVisualReview` entry points `OriginalBroadcast`, `MotionBroadcast` (continuous) or `ProofBroadcast` (sampled). Review the PASS lines and the images. The harness mutes listener output. It verifies sample timing, not mix quality.
- No further art is required for these scenes. The three new PNGs live beside the WatchSequence sheets in Content/Resources/Story. Keep the unused WatchOrigin files in Editor/RetiredWatchmanArt with their original metadata. Deep crops of the original half-sheet illustrations soften at high resolution. Additional memory and frame cost on low-end hardware, a listening review, and continuous playback of the final art pass remain release-review items. The existing original is intentionally unchanged, including its old photo and smaller rock.
