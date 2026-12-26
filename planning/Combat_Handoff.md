**Historical. Start with [Current handoff](Current_Handoff.md) for the latest checkpoint.**

# Invisible Wars handoff · 22 December 2026

Continue in E:\InvisibleWars on feature/tabletop-strike-parry-dodge. Inspect git status and actual files first. Preserve local changes, player saves, settings and unrelated untracked files. No reset or cleanup.

- Priority 1 is pushed through 87b708e0. The previous Windows package is build 68.
- Priority 2 is local, outside that build. See [Enemy Fear skills](Enemy_Fear_Skills.md) and [Traveling Angels](Traveling_Angels_Construct.md). The change covers tactical formations and chapter encounters, companion defense dice, shared protection, stun, visual effects and CompanionStun.wav. Keep the new source and audio files with their Unity metadata.
- Verify using Unity 6000.3.30f1 with InvisibleWars.TriviaBattle.CampaignEscortQA. The staged Construct recording uses InvisibleWars.Editor.CombatVisualReview.WaveDemo with graphics. See work/balance-v2/visual-review/FearWave.mp4 and fear-lightning-1280.png and fear-arrows-1280.png. The movie has no audio track.
- Next suggested check is a Genesis balance comparison for Daniel and Mari with the same answer profiles as Priority 1. The forced volleys test rules, not live attack frequency. Also listen to the stun and area effects in gameplay. Review the timing and stun rates before changing costs. Preserve the existing single-build packaging workflow.

## Required playtest fix — Scripture visible for learning and review

Reported by Peter on 22 December 2026 while testing Daniel. The tactical incorrect-answer screen showed only “Incorrect · Psalms 104:5–6” and combat results, with no passage or explanation.

Every question result and learning/review screen must make the complete relevant KJV passage visible, together with its reference, the correct answer and the explanation. Apply this to correct answers, incorrect answers and timeouts across all trivia modes. A reference alone is insufficient. Keep the material readable and available until the player chooses Continue; provide scrolling for long passages instead of clipping or shrinking them beyond readability. Preserve access when reviewing prior questions. Follow the KJV trivia standard and SQL review workflow for any question-content changes.

Status: implemented and verified in source on 22 December; see Scripture_Review.md. The release containing this fix also includes the verified Elior hit/departure corrections.

## Answer result colors

Peter requested green Correct and red Incorrect after a playtester could not easily distinguish success from failure. Implemented shared result colors with explicit bold outcome labels in tactical and general/campaign review. Timeouts use the failure color. This is presentation only; the Scripture visibility fix above remains required.

## Next after Provoking Roar — World Idol battle presentation

Peter observed that World Idol presentation is lost when entering a battle. While the World Idol is active, battle maps must retain the same gray tint and the same idol music used on the world map. Apply this consistently to tactical formations and chapter encounters, and restore normal battle presentation when the idol effect ends. Preserve music settings and the current playtest player. Status: queued explicitly after Provoking Roar.

## Daniel completed Genesis playtest

See [22 December analysis](Daniel_Genesis_Playtest_2026-12-22.md). Cleared at level 3 with 13 HP. Grove Spirit post-death bash was a presentation ordering defect: Shamar actually dealt the killing blow. Local chapter playback defers defeat until companion attacks finish; Team Up and Triple Team Up now use current Azriel sword frames instead of the legacy staff ally. Current Windows package is unchanged.

## Release 69 scope

Commit and single Main Campaign build requested. Includes Priority 2 companion defense/shared protection/stun, angel arrivals, Flurry choreography and audio, explicit green/red answer outcomes, current Azriel team-up model, and deferred enemy defeat after companion playback. Provoking Roar rules and scaffolding are preserved but natural planning is disabled by default (`PreviewProvokingRoar` is enabled only by QA). Its dedicated presentation remains unfinished. World Idol battle tint/music and full Scripture visibility remain queued. Unrelated local tools, scratch files, saves and settings are excluded from the commit.
