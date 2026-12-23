# Saved playthrough balance evidence - 23 December 2026

Read-only analysis of saved checkpoints and recorded campaign combat. No balance settings, player saves, or question histories were changed.

Scope: 5 current saves, 6886 historical combat-log rows, 315 explicit contacts. 294 contacts have resolved outcomes and answers. Primary sample: 94 complete contacts attached to current saves, starting on/after 22 December UTC. Earlier contacts remain contextual evidence only.
9 defeat/reset entries have no active recorded contact; 0 additional resets lack a resolved fatal answer. These are excluded from losses. Censored contacts are not counted as defeats. No logs identify an exact build; the recent cutoff is not proof that all contacts ran the same revision. All observed play predates build 76.

## Current checkpoints

| Hero | Board | HP | Faith | Score |
|---|---|---:|---:|---:|
| Archaeologist | Abraham | 26 | 16 | 45446 |
| BibleScholar | Noah | 14 | 18 | 19909 |
| FutureWarrior | Jacob | 25 | 15 | 73074 |
| Minister | Jacob | 4 | 15 | 79818 |
| ProdigalSon | Noah | 13 | 6 | 21054 |

Checkpoints record current state, not a complete combat history. HP is shown as an absolute value, not a percentage of an inferred maximum.

## Recent complete contacts

| Hero | Board | Mode | Fights | Recorded wins | Questions median / max | Correct answers | Question starts at Faith <=2 |
|---|---|---|---:|---:|---|---|---|
| Archaeologist | Genesis | boss | 1 | 1 | 35 / 35 | 31/35 (89%) | 25/35 (71%) |
| Archaeologist | Genesis | formation | 11 | 11 | 7 / 10 | 70/72 (97%) | 16/72 (22%) |
| Archaeologist | Noah | boss | 1 | 1 | 13 / 13 | 13/13 (100%) | 4/13 (31%) |
| Archaeologist | Noah | formation | 7 | 7 | 6 / 12 | 45/48 (94%) | 8/48 (17%) |
| Archaeologist | Noah | single | 1 | 1 | 7 / 7 | 5/7 (71%) | 1/7 (14%) |
| BibleScholar | Genesis | boss | 1 | 1 | 9 / 9 | 9/9 (100%) | 4/9 (44%) |
| BibleScholar | Genesis | formation | 35 | 35 | 4 / 10 | 160/168 (95%) | 1/168 (1%) |
| FutureWarrior | Abraham | boss | 1 | 1 | 31 / 31 | 20/31 (65%) | 8/31 (26%) |
| FutureWarrior | Abraham | formation | 8 | 8 | 12.5 / 14 | 78/92 (85%) | 12/92 (13%) |
| FutureWarrior | Noah | boss | 1 | 1 | 17 / 17 | 13/17 (76%) | 4/17 (24%) |
| FutureWarrior | Noah | formation | 8 | 8 | 7.5 / 14 | 59/67 (88%) | 5/67 (7%) |
| FutureWarrior | Noah | single | 1 | 1 | 5 / 5 | 5/5 (100%) | 4/5 (80%) |
| ProdigalSon | Genesis | boss | 1 | 1 | 11 / 11 | 8/11 (73%) | 4/11 (36%) |
| ProdigalSon | Genesis | formation | 13 | 13 | 4 / 6 | 51/53 (96%) | 13/53 (25%) |
| ProdigalSon | Genesis | single | 1 | 1 | 15 / 15 | 14/15 (93%) | 10/15 (67%) |
| ProdigalSon | Noah | formation | 3 | 3 | 6 / 6 | 15/16 (94%) | 0/16 (0%) |

These are observed contacts, not population win probabilities. Hero choice, experience, equipment, answer accuracy and fight composition differ. Successful runs are overrepresented. Faith <=2 is a low-resource marker, not proof that every ability was unavailable.

## Recent boss detail

| Fight | Hero / board | Boss | Questions / last round | Correct | Tiers E/M/H/VH | HP start -> last answer | Armor start -> last answer | Faith start -> last answer | Logged Faith paid |
|---|---|---|---|---|---|---|---|---|
| F241 | ProdigalSon / Genesis | Fallen Angel | 11 / 6 | 8/11 (73%) | 0/0/2/9 | 20 -> 13 | 10 -> 6 | 8 -> 2 | 18 |
| F272 | Archaeologist / Genesis | Fallen Angel | 35 / 19 | 31/35 (89%) | 0/0/35/0 | 17 -> 9 | 15 -> 7 | 9 -> 4 | 20 |
| F288 | BibleScholar / Genesis | Fallen Angel | 9 / 5 | 9/9 (100%) | 0/0/9/0 | 14 -> 14 | 12 -> 11 | 13 -> 3 | 20 |
| F296 | Archaeologist / Noah | The Cinder Herald | 13 / 7 | 13/13 (100%) | 0/0/11/2 | 23 -> 26 | 15 -> 13 | 4 -> 10 | 7 |
| F306 | FutureWarrior / Noah | The Cinder Herald | 17 / 9 | 13/17 (76%) | 0/0/1/16 | 29 -> 7 | 16 -> 9 | 5 -> 8 | 12 |
| F315 | FutureWarrior / Abraham | The False Witness | 31 / 17 | 20/31 (65%) | 0/3/1/27 | 30 -> 6 | 0 -> 0 | 8 -> 6 | 36 |

## Earlier current-save Minister bosses (separate historical cohort)

| Board | Questions / last round | Correct | HP start -> last answer |
|---|---|---|---|
| Genesis | 15 / 8 | 14/15 (93%) | 10 -> 8 |
| Noah | 9 / 5 | 8/9 (89%) | 16 -> 14 |
| Abraham | 29 / 15 | 21/29 (72%) | 15 -> 1 |

HP/armor/Faith changes are net snapshots, not gross damage or cost: healing, level-ups, rewards and items can occur between them. Last round is the maximum reported round, not a count of enemy attacks.

## Solo defense questions: explicit damage only

| Hero | Reaction | Correct | Attempts | Zero HP lost | Mean recorded HP lost |
|---|---|---|---:|---|---:|
| Archaeologist | Cover Block | correct | 17 | 14/17 (82%) | 0.24 |
| Archaeologist | Cover Block | wrong | 4 | 0/4 (0%) | 2 |
| Archaeologist | Whip Guard | correct | 1 | 1/1 (100%) | 0 |
| BibleScholar | Dodge | correct | 2 | 2/2 (100%) | 0 |
| BibleScholar | Scriptural Rebuke | correct | 1 | 1/1 (100%) | 0 |
| BibleScholar | Steady Mind | correct | 1 | 1/1 (100%) | 0 |
| FutureWarrior | Shield Block | correct | 15 | 5/15 (33%) | 2.07 |
| FutureWarrior | Shield Block | wrong | 5 | 0/5 (0%) | 5 |
| ProdigalSon | Braced Block | correct | 3 | 1/3 (33%) | 0.67 |
| ProdigalSon | Braced Block | wrong | 1 | 0/1 (0%) | 5 |
| ProdigalSon | Dodge | correct | 7 | 5/7 (71%) | 0.43 |

A zero-damage outcome can include armor, soak, cover or companions; it does not isolate the reaction's intrinsic probability. Formation shared defense is excluded because a single answer can resolve several attacks and level-up healing can obscure HP deltas.

## Recent action and Faith evidence

| Hero | Resolved action | Uses | Correct |
|---|---|---:|---|
| Archaeologist | Attack | 51 | 49/51 (96%) |
| Archaeologist | Block | 43 | 40/43 (93%) |
| Archaeologist | Cover Block | 21 | 17/21 (81%) |
| Archaeologist | Dodge | 10 | 10/10 (100%) |
| Archaeologist | Expose | 3 | 3/3 (100%) |
| Archaeologist | FaultLine | 2 | 2/2 (100%) |
| Archaeologist | None | 33 | 31/33 (94%) |
| Archaeologist | Survey | 2 | 2/2 (100%) |
| Archaeologist | Trap | 9 | 9/9 (100%) |
| Archaeologist | Whip Guard | 1 | 1/1 (100%) |
| BibleScholar | Attack | 70 | 66/70 (94%) |
| BibleScholar | Block | 67 | 64/67 (96%) |
| BibleScholar | Dodge | 2 | 2/2 (100%) |
| BibleScholar | None | 1 | 1/1 (100%) |
| BibleScholar | Rebuke | 7 | 7/7 (100%) |
| BibleScholar | Reinforced | 5 | 4/5 (80%) |
| BibleScholar | Scriptural Rebuke | 1 | 1/1 (100%) |
| BibleScholar | ScripturalRebuke | 3 | 3/3 (100%) |
| BibleScholar | Serpent | 19 | 19/19 (100%) |
| BibleScholar | Steady Mind | 1 | 1/1 (100%) |
| BibleScholar | WhiteSerpent | 1 | 1/1 (100%) |
| FutureWarrior | Attack | 58 | 48/58 (83%) |
| FutureWarrior | Block | 73 | 63/73 (86%) |
| FutureWarrior | Cleave | 13 | 12/13 (92%) |
| FutureWarrior | Drive | 2 | 2/2 (100%) |
| FutureWarrior | None | 23 | 16/23 (70%) |
| FutureWarrior | Parry | 3 | 3/3 (100%) |
| FutureWarrior | Power | 1 | 1/1 (100%) |
| FutureWarrior | Shield Block | 20 | 15/20 (75%) |
| FutureWarrior | SwordOfTruth | 10 | 7/10 (70%) |
| FutureWarrior | Truth | 9 | 8/9 (89%) |
| ProdigalSon | Attack | 24 | 24/24 (100%) |
| ProdigalSon | Block | 30 | 27/30 (90%) |
| ProdigalSon | Braced Block | 4 | 3/4 (75%) |
| ProdigalSon | Dodge | 7 | 7/7 (100%) |
| ProdigalSon | Flurry | 9 | 9/9 (100%) |
| ProdigalSon | None | 15 | 12/15 (80%) |
| ProdigalSon | Parry | 1 | 1/1 (100%) |
| ProdigalSon | Team | 5 | 5/5 (100%) |

## Solo Fear question contexts (not activation rates)

| Announced move at question opening | Resolved questions |
|---|---:|
| AccusingVoice | 6 |
| Ambush | 1 |
| CinderWave | 5 |
| FallingDebris | 9 |
| FirebrandCharge | 4 |
| GatherDread | 16 |
| HailOfStones | 5 |
| None | 90 |
| ReadTheRhythm | 2 |
| VeilOfConfusion | 5 |

A move can appear on multiple questions. Gather Dread contexts include denied or interrupted attempts. These counts are not unique enemy turns, successful activations or proc probabilities. Formation Fear cannot be measured from this field.

Logged action names are preserved. Formation and solo paths can use different names for the same ability; they are not automatically merged. There is no power-selection event in this dataset, so a paid commitment cannot always be attributed to a named skill.

## Observability limits and next measurements

- No exact game version/commit is logged, so before/after patch effects cannot be estimated reliably.
- No stable encounter ID or resolved formation actor roster/HP is logged. File switches and new contacts can censor a fight; leader HP is not total formation HP.
- Automatic Swinging Log release, companion actions and enemy Fear decisions are not consistently separate events. Answer text alone cannot provide a stun proc rate, taunt activation rate, or per-enemy dodge denominator. Zero text matches does not mean an ability never happened.
- Formation question rows use the solo TableMove field, which SyncFormation explicitly clears. It cannot identify formation Fear actions.
- Logged result strings containing words such as Guard or Resisted are not independent opportunities or reliable status proc counts.
- Wall-clock gaps include menus, animation and breaks. Questions per fight is the pacing measure here; wall time is not reported as active combat time.
- Balance conclusions should use fresh build-76 runs after the Hard-bank shortage is resolved. Do not change class costs or enemy stats solely from these mixed-version, single-player observations.

Suggested telemetry follow-up: record build label, encounter ID/mode, per-actor attack and defense rolls, damage before/after protection, Faith source/cost, status attempt/resistance/duration/cleanse, delayed Trap release and automatic companion actions. Keep data local and omit player names.

## Reconciliation

All 2044 combat-answer rows were parsed and paired to their opening question. No unknown result labels. Save hashes matched before and after analysis. Encounter JSON omits save IDs and player names.
