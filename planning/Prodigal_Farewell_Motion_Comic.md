# Daniel at the arch · motion comic review

The finished motion comic covers the last 24 pages of *The One He Came Looking For*. The shared story player owns all 57 existing voice clips, captions, music, and the transition to Genesis. The opening 33 pages play as before. It uses 17 timed cues in the final church scene.

## Watch the preview

In Unity Play mode, open the Prodigal Son story from character selection. Choose **Tools → Invisible Wars → Motion Comic → Preview → Daniel at the arch** to jump to the final scene once its transition has settled. The **Use Daniel farewell preview** switch in the Motion Comic menu compares the new sequence with the original painting at the current narration position. A fresh Prodigal Son origin and the class preview both use the same sequence. The new images and storyboard load from the Story resources in the Windows campaign.

## Cue choices

Pages start at one. Cue seconds are local to that page's existing voice clip. The voice file stem is one less than the page.

| Page and cue | What the player sees |
|---|---|
| 34 · start and 5.64 s | A recall of the shutter rescue leads into the staff and shield bearers in the church. |
| 34 · 12.08 s | The framing reveals Michael as the third figure. |
| 36–38 | Daniel's doubt and Michael's reply get individual views before the discussion focuses on the arch. |
| 42 · 2.24 s | The valley appears as Michael turns to it, while Daniel is still inside. |
| 49 · 2.12 s | Close on his mother putting the coins into the pouch. |
| 53 · start | The new embrace gives the goodbye its own space. |
| 53 · 2.84 s | Return to the companions as they step forward. |
| 57 · 4.80 s | The complete earlier tableau returns when Daniel crosses. |

The pouch and embrace show actions the existing tableau could only imply. A third painting gives the valley a clear reveal without the tower or the figure visible in the earlier tableau. The farewell framing puts Daniel and his mother in the foreground and holds the full arch composition for the crossing. Story review should confirm that the short recall reads as a memory and that the coins and faces are legible at the smallest supported size.

## Illustration sources and prompts

All three images were created with the built-in imagegen tool. The character panels used `ProdigalSonOrigin4.png` for character likenesses and `ProdigalSonOrigin5.png` for the church setting. The source PNGs are preserved with their Unity metadata.

### [Silver pouch](../Invisible%20Wars/Assets/Content/Resources/Story/ProdigalSilverPouch.png)

New independent painted insert for the Invisible Wars Daniel Ríos origin motion comic, landscape 16:9. Reference 1 establishes the elderly mother's likeness, silver hair, burgundy shawl and the ruined Church of Beginnings interior. Reference 2 establishes the same location and color at the farewell. Match the exact original painterly realistic visual language and warm late light over weathered stone. Close three-quarter view of the mother's weathered hands and shawl cuff gently sweeping a few scattered tarnished silver coins from the wooden church pew into Daniel's small open worn drawstring leather pouch. Capture one coin clearly dropping between fingers and the open mouth of the pouch. Keep pouch visibly small and empty except those few coins, silver not gold. Coins and hand centered in the upper-middle of the frame, clearly legible even if trimmed along the bottom. Quiet emotional restraint and tangible cloth, wood and leather. No other characters, wings, gaudy effects, modern currency, text, borders or captions. One clean unlettered illustration.

### [Farewell](../Invisible%20Wars/Assets/Content/Resources/Story/ProdigalFarewell.png)

New independent painted still for the Invisible Wars Daniel Ríos origin motion comic, landscape 16:9. Reference 1 establishes the exact faces, ages and clothing of Daniel and his mother in the ruined Church of Beginnings. Reference 2 establishes the location, direction of the sunset through the arch, and its final farewell tableau. Keep Daniel the same young broad-shouldered Latino man with the same wavy brown hair, faded rust cloak and wrapped forearms. Keep his mother the same small elderly woman with silver hair, worn burgundy shawl and lined face. In the same ruined church just beside the wooden pew and several paces inside the stone arch, film a heartfelt last embrace between mother and adult son. He bows his head and closes his eyes, supporting her back with both hands. She rests her cheek against him and holds him near the shoulder. Medium two-shot, unambiguous physical contact, natural anatomy, their hands distinct, warm light entering through the distant arch as amber rim light. A small worn closed leather pouch can rest on the pew if unobtrusive. Deep warm shadows, imperfect old stone, restrained cinematic brushwork matching reference 1. Keep the arch secondary, Daniel has not crossed. Only two foreground people, no weapons, no visible angels, no extra faces, no captions or borders. One finished unlettered illustration.

### [River valley](../Invisible%20Wars/Assets/Content/Resources/Story/ProdigalValley.png)

Make one independent wide 16:9 landscape panel for Daniel Ríos's Invisible Wars motion comic, the first glimpse of the early Genesis world through a gateway. Reference 1 is the original church-to-valley image and gives the sunlit landscape color, winding river, valley, mountain silhouettes and painterly realistic style. Reference 2 is the game's FirstGarden for the palette, ancient untouched landscape and period continuity. Take the viewpoint from the threshold looking into the valley. Fill the entire picture with the distant valley and an unbroken luminous sky, a shining curved river leading the eye through forest, patches of wild meadow and foothills, hazy hills beyond. Early morning reflected gold mixed with rich natural green and cool blue, lyrical yet textured and grounded. No stone arch border, no foreground figures, no human silhouettes or arms, no houses, roads, cultivated rows, towers, ruins, bridges, smoke or traces of settlement. No lettering, captions, floating symbols or frame. Quiet untouched landscape with a readable winding river slightly below center. Match the warm lantern-to-daylight transition of the original cinematic. Do not copy the constructed buildings in reference 1.

See the [storyboard](../Invisible%20Wars/Assets/Content/Resources/Story/DanielFarewellMotion.json) and [campaign cutscene queue](Cutscene_Clarity_Review.md).

## Unity verification

The graphics-enabled review loaded all 57 original voice clips and checked all 17 cues against the audio position. It exercised pause and resume, Back into the original section, live comparison, preview skip, a fresh Daniel origin, overlay cleanup and the Genesis checkpoint on isolated data. Captures cover 1280×720 and 1024×768, including still frames for reduced motion. The first harness seeks between cues and mutes the listener. The continuous review below plays the whole farewell from the shutter memory through the crossing.

The three new 1672×941 PNGs total 8,271,572 bytes on disk. Unity reported RGB24 for each. The Editor profiler reports 11,014,360 bytes per new texture. The current comparison is an Editor measurement. Packaged size and installed impact can be measured when a release is requested.

[Unity log](../work/DanielFarewell/daniel-final.log) · [Valley reveal](../work/DanielFarewell/daniel-final-stills/daniel-06-page-42-1280.png) · [Silver pouch at 4:3](../work/DanielFarewell/daniel-final-stills/daniel-11-page-49-still-1024.png) · [Farewell](../work/DanielFarewell/daniel-final-stills/daniel-14-page-53-1280.png) · [Departure](../work/DanielFarewell/daniel-final-stills/daniel-16-page-57-1280.png)

The Watchman regression also passed all 126 lines and 95 cues. All 180 screenshots matched the Release 109 proof byte for byte. [Watchman regression](../work/DanielFarewell/watchman-final.log)


## Continuous review

Unity played the closing 24 narration clips in order, without advancing or seeking. All 17 visual cues appeared, with a maximum measured delay of 18.7 ms. The sequence completed in 140.592 seconds and returned to the class menu. An offline speech check identified the intended line in all six mid-clip reveal windows.

The 2:21 review movie uses those measured page times with the original narration and existing hymn. The 1280×720 video track and stereo audio track differ in duration by 4 ms. The measured peak of the review mix was 0.8126 of full scale.

[Watch with scene markers](../work/DanielFarewell/daniel-listening-stills/Watch.html) · [Direct MP4](../work/DanielFarewell/daniel-listening-stills/Daniel-at-the-Arch.mp4) · [Unity playback log](../work/DanielFarewell/daniel-listening.log) · [Cue timing](../work/DanielFarewell/daniel-listening-stills/CueTiming.tsv)
