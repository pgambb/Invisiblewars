# Replacement origin cutscenes - verification

Historical content verification: December 18, 2026

Placement was changed on December 19 at the user's request. All five origins now follow the opening setup and precede the Eden arrival briefing and first Genesis board. The after-Genesis and Noah playback statements below describe the previous release. Current sequence verification is recorded in [Opening character stories](../Opening_Character_Stories.md).

## Delivered content

- Minister: **When the Shepherd Must Leave**, five new illustrated stills, 43 caption/voice pages.
- Prodigal Son: **The One He Came Looking For**, five new illustrated stills, 57 caption/voice pages.
- Approved spoken narration/dialogue retained exactly; speaker labels remain UI text and stage directions are not spoken.
- Existing after-Genesis flashback placement retained; both continue forward to Noah.
- Narration: Windows synthetic voices, not a human performance. Minister audio totals 7.75 minutes; Prodigal audio totals 8.82 minutes, excluding transition pauses.
- Quiet original piano arrangements of Where He Leads Me (NORRIS) and Just As I Am (WOODWORTH). New hymn assets replace the earlier original themes in the normal board shuffle, preserving seasonal music selection.
- Runtime story keys, music references, credits, Daniel's spoiler-free biography and story continuity document updated.

## Checks passed

- Exact-text compiler verifies paragraph order against the approved Markdown scripts and five scene references per hero.
- All 100 narration WAVs verified non-silent.
- Unity compilation and `OriginSoundtrackSmoke.Run`: ten image assets, 100 voice assets, five distinct scenes per hero, 60 regular/seasonal playlist draws without repeats within each bag.
- `ReplacementOriginsPlaybackQA.RunMinister`: traversed all 43 pages through actual story handlers, matched narration index and hymn, then loaded Noah with Minister selected.
- `ReplacementOriginsPlaybackQA.RunProdigal`: same check for all 57 pages, then loaded Noah with Prodigal selected.
- Playback tests used isolated temporary save directories, not player saves.
- Ten source stills visually reviewed during generation.

The automated playback checks advance pages quickly; they verify resource selection and transition behavior, not the emotional delivery of the complete spoken performance. Final human review should watch both flashbacks with narration enabled and check volume, readability, character continuity, and the new story's emotional pacing.

## Source and tooling

See `Minister_When_the_Shepherd_Must_Leave.md`, `Prodigal_The_One_He_Came_Looking_For.md`, and `Church_of_Beginnings_Flashbacks.md` in this directory. Reproduction tools: `tools/compile_replacement_origins.py`, `tools/render_replacement_origins.ps1`, `art/generate_replacement_origin_hymns.py`. Art, text, and audio manifests are under `art/`.

Logs: `work/replacement-origins-check.log`, `work/replacement-minister-playback.log`, `work/replacement-prodigal-playback.log`, and `work/replacement-origins-build.log`.

Main campaign Windows build succeeded: v0.0.0.30 (da4dc15). This rebuild includes uncommitted replacement cutscene assets; the Git-derived version is unchanged until a new commit.
