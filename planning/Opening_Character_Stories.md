# Opening character stories

December 19, 2026. User approved moving the character cutscenes ahead of Genesis after the combat UI review.

## Implemented order

1. New save and character selection.
2. General prologue: The Threshold, The Enemy's Design, The People They Took.
3. Selected character's complete origin, using the existing approved text, narration, stills and hymn.
4. Existing Genesis arrival briefing, The First Blood, explaining the Eden objective.
5. Genesis board and its initial checkpoint.

The arrival briefing was the final page of the old prologue. It now follows the origin so the game does not announce arrival before telling the journey. No story resource or approved script was rewritten. Skip advances the current segment; skipping the general prologue still offers the character origin, and skipping the origin still offers the Eden briefing.

## Implementation checklist

- [x] All five character origins use the new-game opening chain.
- [x] Retain approved prose, voice indices, illustrations, hymns, manual Continue and automatic narration advancement.
- [x] Keep the Genesis checkpoint after the opening sequence.
- [x] Remove the origin replay on departure from Genesis; travel directly to Noah.
- [x] Keep load and board restart independent of the opening chain; no save schema migration.
- [x] Update existing Minister/Prodigal playback test entry points to exercise the new placement.
- [x] Complete all-five-hero playback, skip, load/restart and Noah transition regression run.
- [x] Build and package the updated Windows campaign.

Runtime: `OpeningCharacterStories.cs`, `BoardStory.cs`, character selection in `BoardPrototypeController.cs`. Existing `BreadForTheRoad.cs` playback infrastructure remains shared by all origins; its legacy internal naming does not determine placement.

## Verification

`OpeningOriginsPlaybackQA.Run` uses the real scene and handlers, with a unique isolated save directory set before scene startup. It checks each narrated page's audio resource, illustration and hymn; the initial checkpoint; skipping all segments; loading without replay or checkpoint rewriting; board restart without replay; and direct travel to Noah while preserving character and save identity.

Log: `work/opening-origins-qa.log`. Human listening and emotional pacing acceptance remains separate from accelerated automated playback.


Automated playback passed for Future Warrior (34 pages), Bible Scholar (33), Archaeologist (38), Minister (43), and Prodigal Son (57): **205 narrated pages and 25 distinct character stills**. Each hero also passed Skip through all three segments, a real checkpoint load with byte-for-byte unchanged JSON, board restart without replay, and direct travel to Noah with the same hero and save ID. Player saves were not accessed.

The combat visual review and fixes were completed first. Evidence and remaining listening/contact-timing acceptance are in [Battle UI improvements](Archived/Battle_UI_And_Asset_Improvements.md).


Windows campaign build passed (`work/opening-origins-campaign-build.log`). Packaged and integrity-checked **Invisible Wars v0.0.0.31 (34b076b).zip**, 203 files; `Invisible Wars.zip` was also refreshed. The version comes from the existing checkpoint commit; the combat/UI/story changes in this package remain uncommitted working-tree changes. No player saves were modified. The approved story resources and Minister/Prodigal scripts have no content diff.
