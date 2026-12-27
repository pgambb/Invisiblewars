# Developer level starts and projected encounters

[Campaign scope for every hero](../Campaign_Growth_to_Level_15.md) · [Watchman specification](../Watchman/Watchman.md) · [Verified loadouts](Starts.csv) · [Projected outcomes](Projected.csv)

## Start an isolated encounter

From E:\InvisibleWars, choose the hero and any level from 1 to 15. The first command builds a small offline study using Git, Python 3 and .NET SDK 9. Subsequent starts use the compiled study. The result is a scripted tactical fight with a CSV readout. No Unity scene, player save, question bank, profile, play log, campaign progress or production asset is opened for writing.

~~~powershell
python -B planning/CharacterTrials/trial.py start Watchman 13 --scene Supported --entry Wounded
python -B planning/CharacterTrials/trial.py start Watchman 14 --scene SubBoss --policy call
python -B planning/CharacterTrials/trial.py start Watchman 15 --scene Extended --policy save
python -B planning/CharacterTrials/trial.py start Psalmist 15 --scene Lieutenant --seed 101
python -B planning/CharacterTrials/trial.py start FutureWarrior 1
~~~

- Hero keys are FutureWarrior, ProdigalSon, Archaeologist, Minister, BibleScholar, Psalmist and Watchman. Each start uses an independent in-memory actor and formation. Watchman is the approved discovery model. The six peers use a pinned rules snapshot. Add future heroes to the offline roster with their own fresh-state rules and verify every level before reporting results.
- Scene keys are Stronger, Lieutenant, SubBoss, Boss, Supported and Extended. Default Stronger. Select seed 1–10000000, default 101. Hard answers use separate attack and defense streams. Low, Regular and Experienced accuracy represent 55%, 80% and 93%. Use --accuracy Experienced to override Regular.
- Fresh starts at full class HP. Faith uses the ordinary class maximum except Selah starts at 6 and Drubles starts at level + 4. Full fills current Faith. Wounded starts at half HP rounded up. Zero starts at zero Faith. Worn combines half HP, zero Faith and 75% armor wear rounded down. No assumed travel blessings, bonus inventory, injuries or campaign score edits. Class and level determine natural training and eligible actions. Optional campaign choices and player-specific gear drops are outside this fixture.
- The standard test loadout equips the hero's own weapon and armor at matched ranks with no special resistance. Levels 1–2 get +0, 3–4 get +1, 5–9 get +2, 10–12 get +3 and 13–15 get +4. Durability is 10/15/20/26/32. This is a transparent developer preset. Campaign loot and upgrade eligibility stay unchanged. Watchman begins with zero force and Conviction, an empty heart and no reservation. A scripted policy may choose to reserve on the first legal decision.
- Watchman policies include auto for mixed tactics, off for the matched control without Second Wind, call from 14 for Greater Altar Call priority and save at 15 to conserve links and Faith for Spirit. Save is a strategy name with no disk save. Other heroes use the [inherited peer strategies](../Watchman/Pass1/Methods.md). The runner exposes selected combat events. A zero in another hero's column has no balance meaning.
- Run **python -B planning/CharacterTrials/trial.py build** after changes to the study. **python -B planning/CharacterTrials/trial.py matrix** rebuilds, verifies all hero/level starts and regenerates the two CSVs here. [Source](trial.py) · [Driver](Driver.txt). The generator reuses the [Pass 4 builder](../Watchman/Pass4/prepare.py), earlier harnesses, Psalmist shim and a13f3475. It writes generated code and build output only under work/campaign-level-trials. Rebase and verify the rules snapshot before comparing a later release.

## Existing interactive developer path

In the Unity editor select **Invisible Wars → The Construct → Play in Editor**. Choose the character and Hero level, set weapon and armor using the table above, then choose **Tabletop — Tactical Encounters → Start mock battle**. The formation planner provides health, Faith, seed and opponents. Use simulated outcomes for deterministic manual checks. This path was inspected in [TheConstruct](../../Invisible%20Wars/Assets/Scripts/Presentation/TheConstruct.cs), [TacticalSetup](../../Invisible%20Wars/Assets/Scripts/Presentation/TacticalSetup.cs) and [TacticalView](../../Invisible%20Wars/Assets/Scripts/Presentation/TacticalView.cs).

**Release 100 limitation.** The Construct's character selector still cycles five IDs. The Psalmist is playable in the campaign but missing from this selector. Drubles has no playable implementation yet. The offline command above covers both. No interactive build or Unity playtest was performed.

**Playable requirement after approval.** Extend that same developer-only entry to enumerate enabled class definitions, including Selah, optional Drubles and future heroes. Preserve serialized IDs. Select any legal level independent of score or completed boards. Apply the level preset, legal skills and resource caps before constructing the encounter. Show and allow overrides for equipment, wear, HP, Faith, earned choices, test enemies and seed. Validate changes to class and level, clear encounter state on restart, retain Arrange UI and isolate storage. No developer controls or special-edition references in standard shipping builds. Test a return to the normal campaign without modifying a save.

## Current campaign evidence

The seven developed boards run through Mount Nebo. The [route audit](../Archived/Progression_Audit_8cf15c6.md) modeled about level 10 for mixed play. The [prior Watchman study](../Watchman/Pass4/Review.md) applied the proposed character to existing encounters at staged levels. Neither set provides lifetime campaign usage. The level 13 unlock remains fixed.

## Future encounter projections

**These are synthetic scenarios.** No future board, campaign schedule, encounter frequency, score curve, player behavior or revised enemy budget is implied. Each hero has 64 fresh starts per level and encounter at 13, 14 and 15. The scoped matrix contains 10,368 starts including Watchman alternatives, separate from the 105 loadout checks. No 200-phase timeouts. Seeds are 100000 × level + 1000 × scene index in the order below + 19 through 82. Policies share seeds within a scene. Scenes have different seeds. Use these as examples, with no inferred campaign-wide average.

| Scenario | Future-facing assumption |
|---|---|
| Stronger | Single high-level minion from the chapter roster, hero level + 1 capped at 15. |
| Lieutenant | Same level rule, rank 1 and existing rank scaling. |
| SubBoss | Same level rule, rank 2 and existing rank scaling. |
| Boss | Solo boss, 72 HP within the historical 56–84 design range, Wilderness boss moves and level + 1 capped at 15. |
| Supported | Same boss scaled to 58 HP under the existing 80% rule, plus a Guardian lieutenant and a Mender at the hero's level. Native support rank draw and attacker budget. |
| Extended | Solo boss with 108 HP for a duration stress test, retaining the same move family. This intentionally exceeds ordinary planning budgets. |

### Projected Watchman results

Second Wind releases per 64 starts under mixed tactics. The last two columns give level 15 mean questions across all starts and Spirit activations for mixed play versus conserving links and Faith. Normal costs, two healing deposits, one release and no automatic healing apply throughout.

| Fixture | L13 | L14 | L15 | Questions | Spirit mixed / conserving |
|---|---:|---:|---:|---:|---:|
| Stronger | 15 | 16 | 17 | 9.58 | 17 / 22 |
| Lieutenant | 33 | 37 | 30 | 14.89 | 39 / 50 |
| SubBoss | 61 | 62 | 61 | 21.38 | 0 / 57 |
| Boss | 0 | 2 | 0 | 12.84 | 4 / 9 |
| Supported | 61 | 61 | 62 | 29.98 | 2 / 63 |
| Extended | 21 | 19 | 12 | 17.62 | 24 / 32 |

**The kind of incoming attack matters.** Even a long solo boss can offer fewer actively prevented points than a sub-boss or supported fight. At 15, the supported scenario averaged 3.23 HP per release. With recovery enabled, 62/64 won versus 63/64 without it. The higher appearance rate alone makes no case for a buff. Saving for Spirit drastically changed access. At 14, prioritizing Greater Call shortened the solo boss mean from 12.98 to 10.42 questions and lengthened the supported mean from 29.17 to 31.22. The move remains a targeted choice. These tests do not cover every interrupt type.

### Projected roster comparison

Level 15 supported encounter, 64 scripted starts per hero. See Projected.csv for all levels and opponent types. Fixed equipment and scripted decisions make these useful for identifying test cases. They do not establish a hero ranking or independently measure every passive.

| Character | Wins | Mean questions |
|---|---:|---:|
| Future Warrior | 64 | 19.50 |
| Prodigal Son | 64 | 16.25 |
| Archaeologist | 27 | 33.48 |
| Minister | 64 | 25.61 |
| Bible Scholar | 64 | 14.86 |
| Psalmist | 57 | 23.20 |
| Watchman | 62 | 29.98 |

Selah attempted Let Everything That Hath Breath 60 times in 64 supported starts and 11 times against single stronger enemies. Rock Band triggered 23 and 3 times respectively. This illustrates why short fights alone are a poor basis for moving unlocks. The Archaeologist's scripted results warrant a player-controlled trap and decoy test before drawing conclusions. Preserve all existing hero strengths. Track class-specific eligibility, affordability, use and payoff separately in future reviews.

**Keep these playable tests open.** Wounded Bowman, two wrong opening Hooks with correct projectile defenses, then compare honest attacks. Repeat against Twin Captors, check the two-deposit pause across a counter and cancel, and record HP, Faith, questions and wear. The [existing exploit evidence](../Watchman/Pass4/Opening.md) remains relevant. No combat changes are part of this study.
