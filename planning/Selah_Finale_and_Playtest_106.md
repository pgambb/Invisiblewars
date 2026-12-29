# Selah and silver playtest follow-up

## Grand Finale

The old playback grouped all song events into one animation aimed at the selected opponent. The rules already emitted a hit per eligible enemy. The new playback uses the HP snapshot for each hit before subsequent pulses. It plays the existing GrandFinale score once, using the five recorded accents and contact at 0.575 seconds. No audio or frame files changed. Rendered UI geometry follows the lyre pin on the 18 existing poses. One temporary graphic and one panel with a badge per target disappear after the hit. No new shipped textures, clips or models. No packaged size or hardware frame-time comparison was run.

Run InvisibleWars.Editor.CombatVisualReview.FinaleDemo in Unity batch mode with graphics enabled. [Video](../work/Finale5/GrandFinale.mp4) · [Five notes](../work/Finale5/finale-build-1280.png) · [Impact](../work/Finale5/finale-formation-1280.png) · [Song timer](../work/Finale5/active-refuge-1280.png) · [Unity log](../work/Finale5.log)

| Fixture | Observed HP lost in formation order |
|---|---|
| Four enemies, second selected | 3, 6, 3, 3 |
| Single / pair | 6 / 3, 6 |
| Primary at 2 HP | 3, 2, 3 |
| First secondary at 2 HP | 2, 6, 3 |
| All at 2 HP | 2, 2, 2 |
| Tier 2 shield on primary | 3, 3, 3 |
| Reduced motion | 3, 6, 3 |
| Miss | 0, 0, 0 |

All nine fixtures checked numbers, health, playback completion, return to idle or the active guard cycle, and cleanup. Normal-motion hits also checked each hit or fall texture. All nine scheduled the existing cue at 0.575 seconds. Correct answers spent five notes, cost zero Faith and restored two (5 to 7). A miss left four notes and five Faith at level 6. The rules check covers Unbroken Praise at level 13. No changes to damage, note, song or barrier rules. Refuge and Judgment replace each other on success. Recasts refresh. Correct offensive answers can extend the song up to three rounds. The counter ticks at round end. Refuge absorbs first, then the four-note reserve, then Harmonic Barrier.

## Silver sample

In 11 CampaignCombat files from the tester folder, 75 ordinary reward summaries showed 119 silver. Another 20 post-victory rows simply recorded items left behind. The eight ledger entries overlap the summaries. They are not additional income. Using the preceding formation in each encounter gives the following counts.

| Enemies | Paid 1 | Paid 2 |
|---|---:|---:|
| 1 | 2 | 9 |
| 2 | 25 | 3 |
| 3 | 4 | 7 |
| 4 | 0 | 25 |

Silver is guaranteed per ordinary encounter. The chance roll controls items. The only partial ledger recorded eight Genesis wins, 20 durability used, eight silver earned, and no shop visits. That amount buys one 5-silver kit and leaves three. Two kits cost 10. A 12-silver armor purchase is also out of reach. There is insufficient spending history to estimate typical balances at merchants or attribute defeats to the economy.

For a controlled test, try one extra silver per ordinary win against three or more initial foes. Across this sample that would add 36 silver (155 total, +30%). It would miss most early fights. I recommend first testing 2 instead of 1 at level 2. The two level-2 fights in the partial Genesis wallet would bring it from 8 to 10, enough for two kits in total. Across the 75 summaries this would add 17 silver at the current 75-point level-2 award (136 total, +14%). Compare first-merchant affordability, repairs, unused cash and repeat patrol income separately. Do not combine trials initially. [Decision 11](Equipment_Economy_Phase2/K_Decision_Register.md) requests measured spending before changing live payouts. This review leaves them unchanged.
