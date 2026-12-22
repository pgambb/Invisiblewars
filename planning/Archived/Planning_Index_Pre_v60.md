# Invisible Wars planning index

Eight design documents have outstanding work. This index covers all 24 original plans. The [archive index](README.md) locates the other sixteen by feature. The status below comes from comparing the plans with the Unity source, chapter assets, earlier verification records and Peter's latest approvals.

## Implementation and playtest queue

| Area | Outstanding work | Design and evidence |
|---|---|---|
| Egypt exploration | Playtest the nine-region Egypt approach, chariot pursuit and animated Red Sea crossing. | [Egypt route and art plan](../Egypt_Through_the_Sea_Exploration.md) |
| Abraham exploration | Playtest the grazing road, ravine and False Witness basin. | [Abraham valley plan](../Abraham_Valley_Exploration.md) |
| Jacob Valley exploration | Playtest the rebuilt valley, the Jabbok spur and nighttime pursuit. | [Jacob valley plan](../Jacob_Valley_Exploration.md) |
| Noah Valley exploration | Playtest the rebuilt nine-region campaign board. Compare the town and countryside routes, nighttime pursuit and family events. | [Noah Valley plan](../Noah_Valley_Exploration.md) |
| Combat HUD playtest | Ask a first-time tester to predict the Faith left after a skill and identify a newly applied effect unaided. The meter, cost previews and status callouts are in the Windows build. | [Combat HUD follow-up](Combat_Status_and_Fear_Visuals.md#playtest-follow-up-for-the-combat-hud) |
| Enemy Fear skills | Playtest the False Prophet's Shaken transfer, Words of Doubt and False Truce. Compare the separate Cheap Shot pilot with the two-skill build. Later-tier moves remain open. The accepted Dirty Tricks III price is 6 Fear. Preserve normal armor and defensive blocks. For each new skill, resolve targeting, cost, interrupt, cleanse and any Tongues capture interaction before assigning it to enemies. | [Approved mechanics](../Enemy_Fear_Skills.md#approved-fear-balance-and-progression) and [move-by-move review](../Enemy_Fear_Skills.md#mechanics-to-playtest) |
| Fear animation coverage | Keep the current Fear tells and combat animations. Fill the gaps at actual resolution, including Bleeding, answer clouds and item/scan-specific feedback. Shield Pin, poison HP loss, and Fear locks on difficulty and Faith ability controls now have activation cues. The Shaken transfer, Ranging Shot, Pinning Shot, Critical Shot and combat timer deduction are ready for player review. Verify interrupted and zero-effect cases, controller focus and reduced motion. | [Shared animation families](../Enemy_Fear_Skills.md#animation-coverage) |
| Level 5-6 encounters | Playtest quick minions, fewer lieutenants, and the proposed hero-relative range of -1 to +1. Choose authored levels or dynamic scaling and tune spawn ratios against questions per fight, interruptions per lap and Faith left for the boss. The Wilderness trial uses two 7-HP roamers and a level 5, 22-HP Tablet Keeper for level 5+ heroes. Regular victory score and voucher awards now support levels through 15. | [Later-board pacing](../Enemy_Spawns.md#later-board-pacing-for-level-5-and-6-heroes) and [reward rules](../../Invisible%20Wars/Assets/Scripts/Rules/CampaignLoot.cs) |
| Hero levels 7-15 | Set score thresholds from actual campaign runs, define class refinements and mastery, and test stat/proc ceilings. Handle promotions crossed by an existing high-score save. Tune regular enemy HP, local Fear and boss burst damage against heroes arriving with full, half or little Faith. | [Campaign growth](../Campaign_Growth_to_Level_15.md) and [current level rules](../../Invisible%20Wars/Assets/Scripts/Rules/HeroOccupation.cs) |
| Gear and trivia supply | Decide the level 5/7/9 gear perk schedule, Blessed and Cloaked ranks, later trait options, visible enemy gear and trigger ceilings. Resolve how a proposed +2 numeric cap handles existing legal +3 gear. The paired Moses/Wilderness route audit and 15 new Wilderness cards cover Hard and Extra Hard demand in the tested mix. Recheck supply for other chapters and difficulty preferences. | [Equipment and trivia](../Equipment_and_Progression.md) and [gear save validation](../../Invisible%20Wars/Assets/Scripts/Rules/HeroGear.cs) |
| Loot and silver | Decide whether to trial the 16-silver upgrade service and the Damp Cloth, Bundle of Incense, Reinforced Shield Strap and Traveler's Token. Reconcile overlapping treasure effects, rarity and price against the implemented inventory. Compare recovery, rerolls, fatal-hit protection, extra capacity and rewards on fast versus combat-heavy routes. | [Loot and item proposals](../Item_Drop_Rates.md) and [implemented inventory](../../Invisible%20Wars/Assets/Scripts/Rules/TreasureInventory.cs) |
| Wilderness polish | Decide whether empty stretches need more activity. The Broken Tablets fork now frames two Israelites gathering their belongings and names the nearby calf and runner routes. Check its readability during an unaided lap. Play a full chase with quarter-lap roamer respawns. Review captor silhouettes, landmark and pickup feedback, sound-muted play, and reduced motion at small window size before commissioning more art. | [Art brief](../Wilderness_Art_and_Animation.md) and [authored board and story](Wilderness_Pursuit_and_Level_15.md) |
| Campaign and release | Plan subsequent chapters and their reviewed trivia. The roadmap also calls for a tutorial and an unaided first-player run, cross-class balance testing, biblical content review, save-upgrade checks and a fresh-player Windows launch test. Speed-based bonus damage remains an older optional proposal distinct from existing time-based scoring. LAN and online multiplayer are future phases requiring separate scope decisions. | [Project roadmap](../Invisible_Wars_Plan.md) |

## Completed in the Windows build

- Combat HUD shows HP and spendable Faith side by side, the current balance with a skill cost on hover or focus, and a brief signed change when Faith moves. Applied effects are named and timed question locks show remaining questions. Unity Play Mode verified a Sword of Truth purchase from 5 to 3 Faith, two simultaneous conditions, their removal, and a fresh encounter. The HUD was inspected at 1280 x 720 and 1920 x 1080.
- The [Windows quick start](../../Invisible%20Wars/WINDOWS-START.txt) is included beside the executable in the verified Wilderness Pursuit ZIP. An unaided first-player run remains open.

## Follow-ups from archived plans

- **Combat regressions.** Recheck the level-five gifts, scan interactions, Tongues conversions, stun duration and cleanse eligibility when introducing new Fear skills. The ordinary stun has a 3-Fear override and the boss version has an 8-Fear base. Recheck fully blocked, reflected, lethal and temporary-HP-only hits when changing damage feedback. [Gift rules](../../Invisible%20Wars/Assets/Scripts/Rules/SpiritGifts.cs) and [boss design](Boss_Abilities.md)
- **Balance and readability.** Compare the Prodigal Son's aid frequency and team attacks in short fights and boss encounters. Check gift affordability across classes, Genesis opening encounters across seeds, and combat HUD readability with several statuses. These need player observations even where the underlying rules are implemented.
- **Chapter checks.** The Moses handoff still identifies human audio, difficulty and pacing checks. Earlier-board ambience has small-window, muted and reduced-motion checks. Repeat them when those scenes change. Joseph's household debrief has a deliberate special save path. Wilderness uses the board entrance on load and reset. Include both in save regressions.

A plan in the archive preserves the authored design and historical test notes. Some early documents use future tense for features the game now contains. The active queue carries forward the outstanding tuning and verification work.

## Open bug — Genesis patrol on the inn

Peter defeated a patrol occupying the Genesis inn, accepted the 4-silver stay, received no questions and recovered no HP. The game counted the visit against the inn cooldown.

Source inspection found a path consistent with the report. In EdenMap.PromptEdenInn, the paid prompt appears before quiz eligibility is checked. Full HP bypasses the quiz. A wounded hero also bypasses it if any difficulty has no unused question and the hero owns a Fish Coin. Owning the coin allows entry even if the player never uses it. In BoardPrototypeController.FinishRestStop, a missing quiz contributes zero healing but falls through to TryCompleteInnStay, which records the eight-hour stay and cooldown. The player's post-battle HP, inventory and question pool were not captured, so the exact trigger is unconfirmed.

Implemented in the map inn flow. Evaluate the recovery options using post-combat HP before offering the paid stay. Present a quiz, an explicit Fish Coin choice, or a clearly labeled time-only stay if wanted at full HP. A greeting or unavailable quiz alone must never commit payment, time or cooldown. Verify a wounded hero after a patrol victory with a full quiz pool, an exhausted tier with and without a coin, declining the coin, and a full-health visit. Check HP, silver, clock and cooldown together. Keep the between-board Future Inn separate.

## UI and asset improvements

- [Battle UI layout, menu readiness and Blender asset utility](Battle_UI_And_Asset_Improvements.md) - combat/UI implementation started December 19, 2026; first native-layout increment validated. Blender remains deferred.

- [Opening character stories](../Opening_Character_Stories.md) - all five origins moved ahead of Genesis after the general prologue; save compatibility and playback evidence.

- [ElevenLabs character voice direction](../ElevenLabs_Voice_Direction.md) - annotated scripts for all 205 origin passages, five narrator roles, explicit character casting and offline validation.
