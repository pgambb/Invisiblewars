# World Idol battle atmosphere - 22 December 2026

The active World Idol now applies the board IdolMist gray palette and drifting haze to all four battle background layers. Chapter encounters and campaign formations share the same strength and drift; day/night lighting and Noah rain remain present. Combatants and controls keep their normal colors. Reduced motion freezes the haze drift. The controller updates idol atmosphere before the formation early return, so live drift and restoration also run during tactical combat.

BearerLament stays on the same looping AudioSource through board/battle transitions at its normal idol music level. Normal battle music fades out while the idol mix rises, then returns as the idol influence fades. Existing music volume, mute and story/bread suppression still apply. Shattering the idol fades both board and battle tint to zero and stops the idol loop when its fade finishes. New boards explicitly clear stored battlefield influence.

Verification passed: Unity 6000.3.30f1, InvisibleWars.Editor.CombatVisualReview.IdolAtmosphereDemo. Uses the existing isolated idol checkpoint in memory with saveId unset. Checks every available day/night battlefield, actual campaign formation, chapter encounter, reduced motion, source continuity, volume/mute, shatter restoration and unchanged audio preferences. The review harness enables its audio listener for this check; it normally pauses audio for still-image reviews. Playback state and mix are checked programmatically; this is not a subjective listening review.

Evidence: work/idol-atmosphere-final.log and work/balance-v2/visual-review/idol-*.png. Included in release 72. No player save or setting changes; packaging workflow is unchanged.

## Nighttime sun cover

Abraham, Moses and Wilderness now use a small procedural moon mask aligned to their painted sun discs. It is enabled only at night, tracks the existing scenery UV motion, and receives the idol tint. Jacob retains its existing painted moon; the other backdrops have no exposed sun disc to cover. No duplicate background textures or new image assets are added. Verified day/night and idol combinations in Unity; work/moon-mask-review.log passed, with moon-*-night-1280.png captures in the visual-review directory.
