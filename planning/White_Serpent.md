# Bible Scholar · White Serpent and Discernment

## Combat

White Serpent replaces the paid combat hint in the first active slot. Inspired by Exodus 4:2–4. Available from level 1. Call Fire Down remains the level 4 group attack. World map scouting is unchanged.

Commit 5 Faith and answer one question. The next two full rounds are locked even after failure or timeout. The usual correct-answer Faith recovery is separate from spending. A failed invocation deals no damage and applies neither status.

Three bites and one crush share one physical damage calculation. Base 4/5/6/7 plus one at levels 4, 8 and 12. Subtract target Soak once, then apply Dark Shield once. No weapon crit. Only a survivor rolls for effects.

| Target | Resistance | Poison turns |
| --- | ---: | ---: |
| Minion | 0% | 4 |
| Lieutenant | 10% | 3 |
| Sub-boss | 15% | 2 |
| Chapter boss | 20% | 1 |

- Poison chance is 35 plus 5/15/25/35 plus three per Scholar level minus two per enemy level minus resistance. Limit to 5–95%. Encounter JSON can set `poisonType` or `poisonImmune` to true for zero chance. No existing boss has been marked immune.
- Poison deals 1/2/3 HP at levels 1/6/11 before enemy actions, including skipped turns. It bypasses soak, cannot stack or refresh, and can be cleansed. A new fight starts clean.
- Independent stun chance is 15 plus 5/10/20/30 plus twice the level difference minus resistance. Limit to 5–65%. Poison immunity leaves stun available. Stun cancels one enemy action.
- Use the four difficulty previews to see the current target's damage and odds.

## Discernment

Passive, free, once per eligible Hard or Very Hard multiple-choice combat question, including defense. Does not combine with other answer-removal effects. Level 1 starts at 15%, plus one percentage point per subsequent level and three additional points at both 10 and 15. Maximum 35%. One incorrect option disappears through level 6. Discernment II leaves two choices starting at level 7.

## Review

- Rules and QA are in `Assets/Scripts/Rules/WhiteSerpent.cs` and `SerpentQA.cs`. Run `InvisibleWars.TriviaBattle.SerpentQA`, `InvisibleWars.TriviaBattle.FireQA` and `InvisibleWars.TabletopCombatQA.Run`.
- Blender source and generator are in `art/blender/WhiteSerpent.blend` and `art/blender/serpent.py`. The game uses rendered segments and separate staff layers with procedural motion in `Presentation/SerpentCast.cs`.
- For the 1280×720 Construct movie run `InvisibleWars.Editor.CombatVisualReview.WhiteSerpent` in graphics batch mode. Output goes to `work/balance-v2/visual-review/WhiteSerpent.mp4`.
- The Construct checks exercise levels 1, 3, 6, 10 and 15 across four ranks and four tiers. Historical Scholar balance reports predate this change. Re-run comparisons before using old hint or Faith results for balance.

## Campaign release check

Run `InvisibleWars.TriviaBattle.ScholarReleaseTrials` and `InvisibleWars.TriviaBattle.ScholarGenesisGroups` for the two TSV files beside this note. The eight Genesis route fixtures each use 40 seeds. These are simulated play policies using observed difficulty choices and correctness rates reduced by percentage points, not live player win rates.

| Accuracy reduction | Elior and passive | Add Serpent at boss | Use throughout |
| --- | ---: | ---: | ---: |
| 0 | 316 | 317 | 316 |
| 15 | 302 | 297 | 300 |
| 20 | 277 | 281 | 262 |
| 25 | 234 | 239 | 241 |

Each cell counts wins from 320 starts. At minus 20, boss-only use produced 495 casts, 107 poison damage and 39 stuns. No consistent large boss advantage. In the mixed policy, level 2 arrivals won 130/164 and level 3 arrivals won 132/153. Level and route vary together.

No route reached Call Fire Down. Separate level 4, 6 and 7 overrides tested 900 Genesis formations per policy. All won, including staff only. With Elior and the passive, staff took 6.60 questions per formation, fire priority 3.75 and mixed spells 3.77. These overlevelled encounters test pacing and availability, not endgame balance.

The graphics check `InvisibleWars.Editor.CombatVisualReview.ScholarCampaign` uses isolated campaign encounters with forced correct answers. It records the level 7 boss and formation menus, White Serpent against the Fallen Angel and Call Fire Down against a group.
