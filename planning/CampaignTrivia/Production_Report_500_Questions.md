# KJV trivia production report

28 December 2026 · Batches 61–68 · **500 of 500 validated drafts added**

The SQL library now holds **3,699 questions** across **3,687 repeat identities**. It contains **1,200 approved questions** and **2,499 inactive, unbanked campaign drafts**. Across the run, 540 candidates passed through editorial review and 40 were held. All 30 proposed adventures have associated candidates at all four difficulties. The audit identified 220 of 224 primary syllabus chapters with inventory, up from 217. Across the KJV, 540 of 1,189 chapters and all 66 books now have at least one stored question.

## Inventory

| Difficulty | Approved | Drafts at batch 60 | New in this run | Drafts at batch 68 | Total SQL |
|---|---:|---:|---:|---:|---:|
| Easy | 165 | 609 | 256 | 865 | 1,030 |
| Medium | 282 | 623 | 163 | 786 | 1,068 |
| Hard | 456 | 505 | 69 | 574 | 1,030 |
| Very Hard | 297 | 262 | 12 | 274 | 571 |
| **Total** | **1,200** | **1,999** | **500** | **2,499** | **3,699** |

The Final War now has **337 associated drafts**, including **102 Easy**. The new Bible student has **14 Easy selections** still unfilled there, down eight in the final batch. All seven mixed profiles meet their Medium, Hard, and Very Hard demand at that position. The Armor of God corpus has 47 directly tagged drafts. [Production dashboard](Production_Dashboard.md)

## Modeled campaign coverage

Coverage is the share of requested quiz selections filled across the same 30 proposed adventures at each checkpoint. Each profile can use an identity once, drawing from its current adventure first and then from unused earlier eligible material at the requested difficulty. The 500 drafts count toward planned eligibility. The simulation uses inventory and demand estimates informed by historical play logs. Actual quiz frequency and the final route can shift these results. Efficient and question-intensive profiles use 80% and 125% of standard encounter demand at the experienced difficulty mix. Struggling uses 125% with a more accessible difficulty mix. Specialists request a single difficulty throughout the route.

| Player profile | Filled / requested | Batch 60 | Batch 68 | Change (percentage points) | Unfilled E / M / H / VH |
|---|---:|---:|---:|---:|---:|
| New Bible student | 1,665 / 2,846 | 49.5% | 58.5% | +9.0 | 1,181 / 0 / 0 / 0 |
| Developing | 2,169 / 2,847 | 62.3% | 76.2% | +13.8 | 491 / 187 / 0 / 0 |
| Experienced | 2,243 / 2,847 | 70.7% | 78.8% | +8.1 | 0 / 297 / 307 / 0 |
| Advanced | 1,741 / 2,845 | 58.3% | 61.2% | +2.8 | 0 / 0 / 659 / 445 |
| Efficient hero | 2,124 / 2,283 | 83.0% | 93.0% | +10.1 | 0 / 66 / 93 / 0 |
| Question-intensive hero | 2,391 / 3,557 | 60.7% | 67.2% | +6.5 | 0 / 589 / 577 / 0 |
| Struggling or retry exposure | 2,407 / 3,557 | 55.9% | 67.7% | +11.7 | 1,002 / 148 / 0 / 0 |
| Easy specialist | 954 / 2,847 | 24.5% | 33.5% | +9.0 | 1,893 / 0 / 0 / 0 |
| Medium specialist | 945 / 2,847 | 27.5% | 33.2% | +5.7 | 0 / 1,902 / 0 / 0 |
| Hard specialist | 859 / 2,847 | 27.7% | 30.2% | +2.4 | 0 / 0 / 1,988 / 0 |
| Very Hard specialist | 437 / 2,847 | 14.9% | 15.3% | +0.4 | 0 / 0 / 0 / 2,410 |

The run fills **256 additional Easy selections for the new Bible student**, **230 additional selections for the experienced profile** and **81 for the advanced profile**. In the advanced profile, the gains are 69 Hard and 12 Very Hard. [Batch 60 model](../../work/CampaignTrivia/planned-demand-scenarios-batch60.csv) · [Batch 68 model](../../work/CampaignTrivia/planned-demand-scenarios-batch68.csv) · [Observed clears and attempts](../../work/CampaignAudit101/Clears_and_Wilderness.csv)

## Remaining shortages by adventure and difficulty

Each cell shows the **largest shortage among the seven mixed profiles / the single-tier specialist shortage**. The mixed maximum may come from a different profile in each cell. The totals by individual profile are above. The dashboard has the local reserve targets for every adventure. [All 1,320 adventure, profile, and tier results](../../work/CampaignTrivia/planned-demand-scenarios-batch68.csv) · [Local reserve targets](Production_Dashboard.md#adventure-reserves)

| Position | Adventure | Easy | Medium | Hard | Very Hard |
|---:|---|---:|---:|---:|---:|
| 1 | Cain and Abel | 30 / 54 | 8 / 52 | 0 / 25 | 0 / 26 |
| 2 | Noah’s Ark | 32 / 54 | 8 / 50 | 0 / 49 | 0 / 75 |
| 3 | Abraham | 26 / 58 | 14 / 74 | 0 / 70 | 0 / 104 |
| 4 | Jacob and Esau | 19 / 44 | 18 / 64 | 0 / 23 | 0 / 73 |
| 5 | Joseph | 31 / 62 | 9 / 67 | 0 / 83 | 15 / 110 |
| 6 | The Passover | 47 / 73 | 17 / 66 | 24 / 77 | 9 / 81 |
| 7 | Red Sea Crossing | 45 / 74 | 29 / 82 | 40 / 94 | 16 / 95 |
| 8 | Mount Sinai | 44 / 73 | 17 / 70 | 29 / 83 | 18 / 97 |
| 9 | Race to Mount Nebo | 35 / 60 | 12 / 58 | 12 / 59 | 12 / 81 |
| 10 | Crossing of Jordan and Jericho | 39 / 61 | 13 / 55 | 29 / 71 | 13 / 75 |
| 11 | The Land of Giants | 41 / 62 | 16 / 55 | 17 / 57 | 14 / 73 |
| 12 | Gideon’s Three Hundred | 37 / 55 | 19 / 52 | 17 / 51 | 17 / 67 |
| 13 | Ruth and Boaz | 32 / 48 | 15 / 45 | 25 / 56 | 15 / 60 |
| 14 | David and Goliath | 51 / 75 | 36 / 80 | 39 / 84 | 24 / 90 |
| 15 | David the Fugitive | 62 / 89 | 24 / 74 | 28 / 79 | 20 / 95 |
| 16 | The Heir to the Throne | 39 / 55 | 20 / 48 | 12 / 41 | 16 / 59 |
| 17 | Solomon’s Temple | 42 / 62 | 24 / 61 | 27 / 65 | 15 / 70 |
| 18 | Elijah and Mount Carmel | 51 / 75 | 22 / 66 | 35 / 80 | 26 / 92 |
| 19 | The Siege of Jerusalem | 43 / 64 | 30 / 69 | 25 / 65 | 17 / 76 |
| 20 | The Fall of Jerusalem | 42 / 63 | 24 / 63 | 33 / 73 | 20 / 79 |
| 21 | Daniel in Babylon | 53 / 78 | 25 / 71 | 30 / 77 | 25 / 94 |
| 22 | Esther | 53 / 75 | 21 / 61 | 32 / 72 | 23 / 82 |
| 23 | The Restoration of Jerusalem | 46 / 70 | 21 / 65 | 28 / 73 | 21 / 87 |
| 24 | The Journey to Bethlehem | 40 / 62 | 29 / 69 | 34 / 74 | 24 / 83 |
| 25 | The Flight into Egypt | 35 / 51 | 26 / 54 | 25 / 54 | 16 / 59 |
| 26 | The Voice in the Wilderness | 30 / 48 | 25 / 57 | 28 / 61 | 15 / 63 |
| 27 | The Ministry of Christ | 34 / 60 | 23 / 72 | 35 / 84 | 21 / 93 |
| 28 | The Raising of Lazarus | 36 / 54 | 19 / 51 | 22 / 55 | 16 / 64 |
| 29 | The Appointed Hour | 52 / 84 | 25 / 85 | 33 / 94 | 17 / 107 |
| 30 | The Final War | 14 / 50 | 0 / 66 | 0 / 59 | 0 / 100 |

The first seven positions account for **230 of the new Bible student’s 1,181 remaining Easy selections**. The largest early gaps are the Passover (47) and the Red Sea (45), followed by Sinai (44) at position 8. Across the full route, the largest Easy gaps are David the Fugitive (62), Daniel and Esther (53 each), and The Appointed Hour (52). For advanced players, Red Sea Crossing, David and Goliath, Carmel, and the Ministry of Christ each have at least 35 unfilled Hard selections. The biggest Very Hard gaps for that profile are Carmel (26), Daniel (25), and David and Goliath and Bethlehem (24 each).

## Revised production effort

The fixed 30-adventure model needs at least the largest remaining total shortage in each tier across the target profiles. One new eligible identity can fill at most one selection per profile. Summing the four tier requirements avoids counting the same new question separately for each profile. Where a question first becomes eligible still matters. Later inventory cannot fill an earlier shortage.

| Target | Easy | Medium | Hard | Very Hard | Minimum new draft identities | Estimated batches |
|---|---:|---:|---:|---:|---:|---:|
| Full coverage for the seven mixed profiles | 1,181 | 589 | 659 | 445 | 2,874 | 45–53 |
| Full coverage including the four single-tier stress tests | 1,893 | 1,902 | 1,988 | 2,410 | 8,193 | 129–151 |

- **Mixed profiles.** The minimum declined from 3,373 to 2,874 in this run. Estimate **2,874–3,382 more validated drafts**, or about **45–53 batches**, at the observed median of 64 validated drafts per batch. The range assumes 85–100% of additions fill a limiting slot in the selected profiles. This run reduced the mixed-profile minimum by 499 for 500 new drafts.
- **Single-tier stress tests.** Supporting 100% single-difficulty demand throughout the full route raises the estimate to **8,193–9,639 drafts**, or **129–151 batches** under the same assumptions. The prior minimum was 8,693. Treat this as a separate design target pending a decision about expected single-tier use.
- **Near-term accessibility.** Raising the new Bible student from 58.5% to 75% would require at least **470 additional eligible Easy selections**. The same throughput and efficiency assumptions give a first milestone of **8–9 batches**. Start with the 230 unmet Easy selections across the first seven positions, especially the Passover and the Red Sea. Keep authoring contextual Hard and Very Hard items where the Scripture gives distinct teaching material.

These are planning estimates at current route and retry volumes. The estimates assume enough distinct, meaningful Scripture material in the required adventure pools. Board scope, trivia frequency, retry behavior, and future eligibility can change the workload materially.

## Verified checkpoint

| Batch | Passage focus | Validated | Held |
|---:|---|---:|---:|
| 61 | [Daniel, Esther, and the Flight](61-daniel-esther-and-the-flight.review.json) | 54 | 3 |
| 62 | [The Passion and Final War](62-passion-and-final-war.review.json) | 63 | 3 |
| 63 | [Opening Genesis boards](63-opening-genesis-story-depth.review.json) | 55 | 6 |
| 64 | [Joseph, Passover, the Red Sea, and Sinai](64-joseph-and-exodus-foundations.review.json) | 65 | 1 |
| 65 | [Mount Nebo, Jordan and Jericho, and the Land of Giants](65-nebo-jordan-and-inheritance.review.json) | 67 | 4 |
| 66 | [Solomon’s Temple, the siege and fall, and restoration](66-jerusalem-temple-siege-and-return.review.json) | 70 | 2 |
| 67 | [John’s witness, the ministry of Christ, and Lazarus](67-wilderness-galilee-and-bethany.review.json) | 68 | 3 |
| 68 | [Joseph, Passover, Sinai, David, Carmel, and the Final War](68-goshen-sinai-carmel-and-hope.review.json) | 58 | 18 |
|  | **Run total** | **500** | **40** |

Every inserted card passed KJV reference validation and the duplicate review. All 500 are distinct repeat identities and are inactive, unpublished, and outside the approved banks. The approved export still matches the published snapshot. The final SQL integrity check and checksummed backup verification passed. Replaying batch 68 inserted zero rows. [Inventory summary](../../work/CampaignTrivia/inventory-summary.json) · [Review workflow](../../tools/question_library/README.md) · [Batch 68 recovery backup](../../work/CampaignTrivia/InvisibleWars-after-batch68-20261228-153255.bak)

The backup SHA-256 is `0a3dfc76721a6981651f7c5d9f9d9d78b83b683b13cb05f3d2f59c5c0cd84522`. Batch 69 is the next production number.
