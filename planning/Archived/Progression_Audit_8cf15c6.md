# Invisible Wars progression audit

**Baseline** `8cf15c6`, feature/tabletop-strike-parry-dodge. Campaign progression and Construct combat answer different questions. The campaign awards levels from score up to 6. The Construct sets a level directly and can exercise stats up to 15. A level-15 Construct victory does not establish a playable level-15 campaign.

## What a level buys

Each class cell gives maximum HP / base maximum Faith. The gain per step from level 2 through 15 is **+4/+1 Warrior, +2/+3 Scholar, +3/+2 Archaeologist, +1/+4 Minister, +2/+3 Son**. Level 1 is the initial allocation. “Extra Hard” below means the fourth button, labeled Very Hard in game.

| Level | Cumulative score | From previous | Future Warrior | Bible Scholar | Archaeologist | Minister | Prodigal Son | Tabletop gain at this level |
|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 1 | 0 | — | 12/8 | 10/8 | 12/8 | 11/8 | 12/1 | Warrior +1 Parry, Scholar +1 Dodge |
| 2 | 5,500 | 5,500 | 16/9 | 12/11 | 15/10 | 12/12 | 14/4 | — |
| 3 | 14,500 | 9,000 | 20/10 | 14/14 | 18/12 | 13/16 | 16/7 | — |
| 4 | 28,500 | 14,000 | 24/11 | 16/17 | 21/14 | 14/20 | 18/10 | — |
| 5 | 42,000 | 13,500 | 28/12 | 18/20 | 24/16 | 15/24 | 20/13 | — |
| 6 | 56,000 | 14,000 | 32/13 | 20/23 | 27/18 | 16/28 | 22/16 | — |
| 7 | 75,000 | 19,000 | 36/14 | 22/26 | 30/20 | 17/32 | 24/19 | — |
| 8 | 97,000 | 22,000 | 40/15 | 24/29 | 33/22 | 18/36 | 26/22 | — |
| 9 | 122,000 | 25,000 | 44/16 | 26/32 | 36/24 | 19/40 | 28/25 | +1 Strike and +1 attack damage |
| 10 | 150,000 | 28,000 | 48/17 | 28/35 | 39/26 | 20/44 | 30/28 | — |
| 11 | 181,000 | 31,000 | 52/18 | 30/38 | 42/28 | 21/48 | 32/31 | — |
| 12 | 215,000 | 34,000 | 56/19 | 32/41 | 45/30 | 22/52 | 34/34 | — |
| 13 | 252,000 | 37,000 | 60/20 | 34/44 | 48/32 | 23/56 | 36/37 | +1 Strike and +1 attack damage |
| 14 | 292,000 | 40,000 | 64/21 | 36/47 | 51/34 | 24/60 | 38/40 | — |
| 15 | 335,000 | 43,000 | 68/22 | 38/50 | 54/36 | 25/64 | 40/43 | — |

Levels 1–6 use executable score thresholds. The scores for 7–15 are the growth draft's candidate thresholds. The HP, Faith and training at those levels are executable. No other level adds base Parry or Dodge. Training also enters attack damage outside the two special journey/trial exclusions. Advanced skill choice at 2, Gift choice at 5 and class mastery at 6 are discrete unlocks in addition to these stats.

| Level-5 Gift check | New campaign hero's starting current Faith (level 1) | Level-5 base cap / fresh Construct current | Effective cap with Working of Miracles |
|---|---:|---:|---:|
| Future Warrior | 0 | 12 | 0 |
| Bible Scholar | 0 | 20 | 8 |
| Archaeologist | 0 | 16 | 4 |
| Minister | 0 | 24 | 12 |
| Prodigal Son | 1 | 13 | 1 |

All five can reach 12. Activation checks **current available Faith** and the Gift's once-per-encounter state. Selecting a Gift gives no automatic 12-point refill. The Warrior can reach the price exactly and has zero effective capacity while Miracles is armed. Tabletop board-only Faith makes the amount brought from the board especially important.

- Jabbok's perfect trial grants the d6 result in permanent maximum Faith, adds that much current Faith up to capacity and imposes a 2-point maximum HP hip injury. Next-fight temporary HP is separate.
- The Son adds +1 maximum Faith for each of his first three qualifying distinct chapter/enemy-origin victories. Thus his level-5 cap can be 16, leaving 4 after Miracles, and his level-15 cap can be 46. A respawn at the same origin does not qualify again. The fresh Construct figures omit these awards.
- Equipment is earned separately. Weapon rank adds damage on an upgrade proc, with chance capped at 50% (25 + hero level + current Faith, in percent). The ordinary margin crit multiplies eligible resolved weapon damage, then enemy Soak applies once. Armor rank enters the Tabletop incoming-damage reduction. A fixed rank of +2 does not guarantee +2 outgoing damage every hit.

Sources: [class formulas and score gate](../../Invisible%20Wars/Assets/Scripts/Rules/HeroOccupation.cs), [level override and scoring](../../Invisible%20Wars/Assets/Scripts/Rules/BoardRun.cs), [growth draft](../Campaign_Growth_to_Level_15.md), [Gift checks](../../Invisible%20Wars/Assets/Scripts/Rules/SpiritGifts.cs), [trial](../../Invisible%20Wars/Assets/Scripts/Presentation/AngelTrial.cs), [Construct entry](../../Invisible%20Wars/Assets/Scripts/Presentation/TheConstruct.cs).


## Score and board pacing

**Campaign scenario estimates**, independent of the Tabletop fight matrix. I instantiated the production board population generator for seeds 0–99. The route columns are encounter budgets, not navigation replays. “Fewest” is the favorable lower bound with no discretionary fights or interceptions. “Mixed” samples half the initial ordinary population, rounded up, without replacement. “Sweep” defeats every initially placed foe once. In the race, four segment holders and the captors are compulsory; mixed adds one ordinary runner and sweep adds both initial ordinary runners. Replacements and nightly events have no finite completionist ceiling.

The central estimate uses correct Hard attacks for 3 damage, 10 seconds remaining (+350 score per correct Hard), no gear procs, gifts, healing, instant clears or bonus questions. This estimates **legacy campaign** points; a correct Tabletop defense must not be priced as an extra campaign answer. Each enemy takes ceiling(HP/3) correct answers. Enemy HP, levels and victory payments use the seed's roster. Boss HP uses the authored amount plus 1–6 on applicable boards. The range varies seed and remaining time (5–15 s); it is a scenario range, not a guaranteed bound. The lower-bound route can be very hard to survive at the entry level it implies. Three toad spirits and three shore successes follow Egypt's Last Camp boss. The Egypt pre-boss column is immediately before the Commander. Jacob's finite four-question angel trial is included in the sweep (four correct); incidental patrols, generated idol fights and an unlocked inn are treated separately.

| Board | Route | Initial ordinary fights taken | Fixed victory points, seed range | Estimated board gain, central (range) | Entry → before boss → exit, draft levels |
|---|---|---:|---:|---:|---|
| Genesis | Fewest | 0 | 0–0 | 2,800 (2,600–3,000) | 1 → 1 → 1 |
| Noah | Fewest | 0 | 0–0 | 3,500 (2,925–4,125) | 1 → 1 → 2 |
| Abraham | Fewest | 0 | 0–0 | 4,550 (3,900–5,250) | 2 → 2 → 2 |
| Jacob | Fewest | 0 | 0–0 | 4,550 (4,225–5,250) | 2 → 2 → 3 |
| Joseph | Fewest | 0 | 0–0 | 4,900 (4,225–5,625) | 3 → 3 → 3 |
| Egypt | Fewest | 0 | 1,425–1,425 | 13,725 (12,825–14,625) | 3 → 3 → 4 |
| Wilderness | Fewest | 0 | 950–950 | 20,900 (19,475–22,325) | 4 → 5 → 5 |
| Genesis | Mixed | 8 | 400–800 | 14,200 (12,100–16,550) | 1 → 2 → 2 |
| Noah | Mixed | 9 | 700–1,425 | 18,488 (15,900–21,375) | 2 → 4 → 4 |
| Abraham | Mixed | 12 | 1,325–2,400 | 30,500 (26,175–34,875) | 4 → 6 → 6 |
| Jacob | Mixed | 12 | 1,600–2,550 | 29,112 (25,000–34,050) | 6 → 7 → 7 |
| Joseph | Mixed | 11 | 1,700–2,525 | 28,250 (24,275–32,150) | 7 → 8 → 8 |
| Egypt | Mixed | 7 | 2,500–3,100 | 29,025 (25,275–32,725) | 8 → 9 → 9 |
| Wilderness | Mixed | 1 | 1,200–1,200 | 22,900 (21,350–24,450) | 9 → 10 → 10 |
| Genesis | Sweep | 16 | 900–1,400 | 25,412 (21,700–29,325) | 1 → 3 → 3 |
| Noah | Sweep | 18 | 1,725–2,350 | 33,212 (29,175–37,600) | 3 → 5 → 6 |
| Abraham | Sweep | 23 | 2,500–4,100 | 54,425 (47,025–61,475) | 6 → 8 → 8 |
| Jacob | Sweep | 24 | 3,375–4,800 | 55,288 (48,250–62,950) | 8 → 10 → 10 |
| Joseph | Sweep | 22 | 3,550–4,825 | 51,400 (45,300–58,150) | 10 → 11 → 12 |
| Egypt | Sweep | 14 | 3,500–4,475 | 44,262 (38,300–49,400) | 12 → 12 → 13 |
| Wilderness | Sweep | 2 | 1,300–1,300 | 24,050 (22,425–25,675) | 13 → 13 → 13 |

Read any draft level above 6 as **6 live**. The three itineraries accumulate independently. The mixed entry/exit columns describe the median-score itinerary, not the median of actual player saves. Seed-specific patrol movement, enemy placement, chapter arrival timing and time spent answering can all change it. The first Wilderness segment holder is taken first: the level-3 version on the fewest-fights itinerary and the level-5 lieutenant on the other two. Segment order changes HP. Wild runner replacements sit outside the finite sweep. The shore's Easy/Medium/Hard successes contribute 750 central points. A four-question optional volley or inn adds the sum of its correct-answer awards, e.g. 1,000 at four Medium answers with 10 s remaining. These are repeatable or contingent, not fixed kill rewards.

**What drives the spread.** Every scored correct answer pays 100 × tier (1–4) plus up to 99 timing points. Wrong answers award zero. Some misses lead to more scored questions. Killing a level-1 enemy pays 50 fixed points; four Medium answers at 10 s remaining pay 1,000. Gear or a successful paid attack that saves one Hard question costs the hero roughly 350 score under this model. Chest items, silver and a boss loot roll are distinct from score. Uncleared enemies yield zero victory credit on chapter clear. A Sling instant clear grants 100; Moses' Rod can clear a foe for zero. Substitute that clear for the fight rather than counting both. Jacob’s four trial answers are Very Hard and contribute 1,800 central points. Terrain, optional altar actions, replayed quizzes and waystation visits need visit counts for exact totals. An optional grove can add combat-answer points if an idol forms. No single total covers every completionist save.

A separate advancement counter paying once per encounter origin and per major objective would let a fast kill and a slow kill advance equally. Keep score for speed, accuracy and mastery. Such a counter would still advance sweep players faster than explorers unless boss/objective rewards carry most of the budget. First log entry/boss/exit and score by source before migrating saves or adopting that split.

Sources: [board populations and chapter level draws](../../Invisible%20Wars/Assets/Scripts/Rules/BoardEncounters.cs), [victory awards](../../Invisible%20Wars/Assets/Scripts/Rules/CampaignLoot.cs), [campaign scoring and enemy initialization](../../Invisible%20Wars/Assets/Scripts/Presentation/BoardPrototypeController.cs), [clear rewards](../../Invisible%20Wars/Assets/Scripts/Presentation/BoardClearRewards.cs), [Egypt crossing](../../Invisible%20Wars/Assets/Scripts/Presentation/MosesBoard.cs), [race](../../Invisible%20Wars/Assets/Scripts/Presentation/WildernessBoard.cs).


**Unlock timing.** Mixed play crosses the 5,500 first promotion during Genesis, reaches the advanced choice early, and crosses both the 42,000 Gift and the 56,000 mastery thresholds during Abraham. The favorable skip route can finish Genesis still at level 1 and reach Egypt still at 3. Even a roster sweep ends the seven-board itinerary at draft level 13, leaving the level-15 capstone for future boards or repeat activity. The resulting central totals at Nebo are 54,925 / 172,475 / 288,049, against 335,000 for level 15. A recorded player screenshot also shows a Warrior at 115,258 on Egypt’s Departure Road, level 6 live and level 8 on the draft ladder; other board boundaries for that save are unknown. These are useful differences for an optional boss or treasure. They are too wide to assume every player has a level-5 Gift at a particular story gate.


### What a specific road actually crosses

I also ran breadth-first search on the six production exploration graphs, for 100 seeds each. The direct route runs from Start to Boss (Last Camp in Egypt). The detour visits the inn and the first seeded chest before the boss. Route length is in spaces. Foes are distinct **initial** occupants intersected by the road. For the detour score, stop and fight each once; the estimate includes 10-second Hard answer points and kill points before the boss. This is a reproducible representative alternative to the half-population itinerary. Walking through a stationary foe can avoid it, and moving patrols can intercept elsewhere. The race has its own moving-runner objective and does not use these graphs.

| Road | Direct spaces | Direct foes | Inn/chest spaces | Inn/chest foes | Detour pre-boss encounter score range |
|---|---:|---:|---:|---:|---:|
| Genesis | 14 | 9 | 15–32 | 8–12 | 9,900–18,000 |
| Noah | 13 | 8 | 13–30 | 8–14 | 12,225–23,500 |
| Abraham | 29 | 16 | 37–67 | 16–22 | 31,850–49,750 |
| Jacob | 34 | 14–15 | 35–62 | 13–19 | 24,325–39,175 |
| Joseph | 29 | 11 | 29–53 | 11–16 | 20,175–36,575 |
| Egypt | 24 | 10 | 24–52 | 10–13 | 18,675–29,750 |

## Enemy ranks in the checked-in implementation

There is no universal rank HP or rank XP multiplier. The encounter builder picks the pool, the chapter/rank overrides and the Fear loadout. The Tabletop resolver then reads rank, boss flag and level separately. The draft's older “local Fear = level − 1” description is superseded in configured battles. The following are **Tabletop** Guard/Soak/weapon numbers; campaign Legacy uses difficulty-based damage and its own defense/Fear timing.

| Rank | Actual HP source and important overrides | Guard at enemy levels 1–7 / 8–15 | Initial local Fear at levels 1–5 / 6–10 / 11–15 | +1 local Fear per eligible hero answers | Assigned moves |
|---|---|---|---|---|---|
| Minion | Authored HP + 2 × (level − 1), fallback 12. Cap 22 at levels 9–12 and 28 at 13–15. Pickpocket 8–10. Ordinary race runner 7. | 1 / 2 | 3 / 4 / 5 | No passive refill | 4 |
| Lieutenant | Grove spirit 15; idol bearer ordinary HP +4; level-5 striped runner 22 | 2 / 3 | 6 / 8 / 10 | 3 | 5–6 |
| Sub-boss | Twin Captors 34, or 40 from enemy level 10. Three sea spirits 22/26/30 at levels 6/7/8. | 3 / 4 | 10 / 13 / 16 | 2 | 7–8 |
| Chapter boss | Authored HP or 24 fallback; level in campaign = 5 + zero-based chapter index. Construct adjusts authored health by 2 × (selected level − native level), minimum 1. | 4 / 4 | 16 / 20 / 24 | 1 | 9–12 |

| Campaign chapter opponent | Native level | Actual starting HP |
|---|---:|---:|
| Genesis Fallen Angel | 5 | 24 |
| Cinder Herald | 6 | 27–32 |
| False Witness | 7 | 35–40 |
| Sower of Strife | 8 | 37–42 |
| Grief Bearer | 9 | 38–43 |
| Last Camp Commander | 10 | 18 |
| Accuser of Nebo | 11 | 54 (race override replaces the earlier boss roll) |

Ordinary authored level-1 HP: Rope Cutter 7; False Prophet, Future Thug and Pitch Bearer 8; Firebrand 9; Bowman, False Messenger, Possessed Scout and Egyptian Archer 10; Scaffold Wrecker 11; Warrior, Hewer, False Guide, Armed Infiltrator, Shepherd Ambusher and Egyptian Guard 12; Overseer and Camp Infiltrator 13; Ravine Ambusher and Egyptian Chariot 14. The race overrides segment carriers to 16 + 2 × pieces already held unless the special lieutenant override applies.

- **All ranks** roll enemy Strike as d4 + min(2, floor(enemy level / 6)). Base weapon damage is 2 + floor(enemy level / 4), plus 1 on an enemy crit (10%, or 15% with boss flag), plus any paid weapon special. Rank adds Guard; level 8 adds another Guard point up to 4. Boss flag **or** enemy level 8 sets Soak to 1; both together still give 1. A boss can combine high Guard, Soak, more Fear and a higher crit chance.
- **Fear payment and timing.** On the enemy Tabletop action, choose a uniformly random affordable assigned direct weapon special; Venom Arrow also qualifies. Counter Strike and Dread Blade are excluded. With no eligible move it makes a basic strike. Funding is local plus board Fear; the matrix starts with zero world Fear. Costs use base + 0/1/2 at levels 1–5/6–10/11–15. Twin Cut, Chain Snare, Hail of Stones and Raining Arrows cost 3/4/5; Lightning Storm costs 5/6/7. The active Faith Gift doubles boss costs. Other exceptions include the Scholar's Twisted Words surcharge and nonboss player-stun base 3. Charging can add 2 extra Fear per eligible question. A loadout of twelve moves does not mean twelve can fire under present Tabletop timing.
- **Rewards.** Ordinary kills and eligible lieutenant/sub-boss kills share level-based payouts: 50/100/175/250 at levels 1–4, then +75 per level (325 at 5, 1,075 at 15). Sea spirits pay the level award directly; Grove victory branches to its own reward/refill. Chapter clear rolls boss loot and pays 4 silver, with no corresponding rank-score premium. Hence a rank upgrade raises threat while often leaving fixed advancement identical.
- **Roles are suggestions for encounter design.** Armored Guard fits the Grove Spirit (bait its guard or use Blessed damage); Duelist fits a Twin Cut Warrior (weigh another attack against defense); Wrecker fits the Scaffold Wrecker (prepare for impact); Fearweaver fits Cinder (manage the field); Captain fits the Twin Captors (survive coordinated attacks); Ambusher fits the Ravine Ambusher or Night Pickpocket (respond to burst or escape). Keep rank on the reward side and role on the decision side. No additional role is needed for this pass.

Sources: [encounter HP data](../../Invisible%20Wars/Assets/Content/Resources/Encounters), [rank loadouts](../../Invisible%20Wars/Assets/Scripts/Rules/EnemyFearLoadout.cs), [special costs and strikes](../../Invisible%20Wars/Assets/Scripts/Rules/FearSpecial.cs), [battle calculation](../../Invisible%20Wars/Assets/Scripts/Rules/TriviaBattle.cs), [Tabletop resolver](../../Invisible%20Wars/Assets/Scripts/Rules/TabletopCombat.cs).

## Construct results

**500 resolved fights in Unity Play Mode.** The primary matrix contains 420 fights. A second 80-fight comparison permits a class technique on alternating attacks. Each pair used the same Construct opponent, hero, gear, initial resources, seed and correct/incorrect policy. Both went through the Construct's actual battle startup and Tabletop resolver. These are automated combat results; board route estimates above use legacy damage.

**Protocol.** Start at full HP with a plain weapon and armor both at rank floor(hero level / 4): +0 at 1, +1 at 4–6, +2 at 9, +3 at 13–15. This is a moderate drop history, not a level entitlement. No unlimited resources, Gift, blessing, packed item or infinite enemy Fear. Full means the Construct's base cap. Low means exactly 1 current Faith, including the Son whose level-1 cap is already 1. Sample enemy loadout seed 34, Unity random seed 228 reset at battle setup. Each round uses normal initiative and enemy special selection. Aim for the lowest attack tier at or above Medium that reaches Guard (fourth tier maximum), and the highest defense tier. If a chosen tier is unavailable, step down to the next available tier. The imperfect policy misses every fourth attack and every fourth defense, counted separately. On three-hit wins it can finish before its first error. The appendix follows the actual resolver, including any restricted tier. The rank-only pace benchmark uses basic attacks, with the Warrior accepting available post-hit Double Strikes. Other classes' deliberate spending is measured separately. No manual answers or animations were timed in the matrix.

| Hero level | Nonboss fixture | Boss fixture | What is playable in the campaign |
|---:|---|---|---|
| 1 | Genesis Warrior 1 | Fallen Angel adjusted to 1 | Warrior is native; level-1 angel is a projection |
| 4 | Twin Captors 4 | Fallen Angel adjusted to 4 | Captors are native; stage gear +1 |
| 5 | Wilderness lieutenant 5 | Genesis Fallen Angel 5 | Both native encounter levels |
| 6 | Genesis Warrior adjusted to 6 | Joseph Grief Bearer 9 | Native Joseph boss versus actual campaign-cap hero |
| 9 | Warrior adjusted to 9 | Fallen Angel adjusted to 9 | Construct projections |
| 13 | Captors adjusted to 13 | Fallen Angel adjusted to 13 | Construct projections |
| 15 | Warrior adjusted to 15 | Fallen Angel adjusted to 15 | Construct projections |

**Clean, full-Faith ordinary attack results** below give the number of landed primary hits by class, in normal Tabletop. Paid follow-ups can shorten the Warrior's fight. The appendix includes wins, losses and the board-only figures.

| Hero level | Rank and opponent | Warrior | Scholar | Archaeologist | Minister | Son | Draft target |
|---:|---|---:|---:|---:|---:|---:|---|
| 1 | Minion · Warrior | 3 | 3 | 3 | 3 | 3 | ~5 |
| 1 | Chapter boss · Fallen Angel | 16 | 16 | 16 | 16 | 16 | 10–15 |
| 4 | Sub-boss · Captors | 14 | 14 | 14 | 14 | 14 | 9–11 |
| 4 | Chapter boss · Fallen Angel | 14 | 13 | 13 | 13 | 18 | 10–15 |
| 5 | Lieutenant · striped runner | 8 | 8 | 8 | 8 | 9 | 7–9 |
| 5 | Chapter boss · Fallen Angel | 15 | 15 | 15 | 15 | 16 | 10–15 |
| 6 | Minion · Warrior | 4 | 5 | 4 | 5 | 5 | ~5 |
| 6 | Chapter boss · Grief Bearer | 21 | 25 | 26 | 25 | 26 | 10–15 |
| 9 | Minion · Warrior | 5 | 7 | 7 | 7 | 8 | ~5 |
| 9 | Chapter boss · Fallen Angel | 10 | 9 | 11 | 9 | 11 | 10–15 |
| 13 | Sub-boss · Captors | 8 | 8 | 10 | 8 | 10 | 9–11 |
| 13 | Chapter boss · Fallen Angel | 8 | 8 | 10 | 8 | 10 | 10–15 |
| 15 | Minion · Warrior | 3 | 4 | 3 | 4 | 3 | ~5 |
| 15 | Chapter boss · Fallen Angel | 9 | 9 | 11 | 9 | 11 | 10–15 |

- **Guard 1 is a crit breakpoint.** A 12-HP Warrior fell to three Medium attacks from all five level-1 classes, with zero HP lost in this seed. At Guard 2 and no training, Easy fails, Medium and Hard hit normally, and Very Hard crits. Guard 3 with +0 needs Hard or higher and cannot be critted. Guard 4 with +0 needs Very Hard. Even +2 training only brings Very Hard to Strike 6, short of the 8 needed to crit Guard 4. A tier restriction can therefore leave a hero with no hittable question.
- **Soak and Guard create different problems.** A default 2-point ordinary weapon against boss Soak 1 still deals 1 on a normal hit. The fetched rank defaults cannot produce zero from Soak alone on a clean, unmodified ordinary hit. Additional guard effects, negation, or a Rampart absorbing the remainder can produce zero actual HP loss. Zero-tier access and a correct hit that deals zero need different feedback.
- **Son and Minister.** The Son cannot build beyond 1 Faith at level 1 without victory capacity. The 1-Faith level-1 boss test lost after 9 landed hits on the imperfect run. Against Joseph at native boss level 9, the level-6 Minister took all 16 HP after 9 landed hits on that policy. In the projected level-15 low-Faith boss test he won with 3 HP remaining in normal Tabletop and died in board-only. Current Faith also affects weapon-proc odds even when a hero never spends.
- **Faith modes.** In the primary 210 paired setups only two pairs changed winner. Recovery and spending can differ substantially even when the winner is the same. The level-6 low-Faith Warrior against Joseph spent 40, recovered 44 and won the imperfect run; the paired board-only Warrior spent/recovered 0 and lost. The primary matrix is deliberately conservative about spending. Use the paid comparison below before concluding that Faith mode is unimportant.

**Paid comparison.** On imperfect answers at native Joseph, a fresh Scholar spent 64 and recovered 45 in normal Tabletop, won and lost 6 HP. In board-only he spent 16, recovered zero and died. A fresh Son won the same normal-mode setup at 2 HP (40 spent, 39 recovered) and lost the board-only version. The Minister lost both with an attack-only policy. Healing Prayer and deliberate defensive play remain important follow-up tests.

### Paired measurements

Each row has two outcomes, **T** for Tabletop and **B** for Tabletop with board-only Faith. Each cell is `result · landed primary hits · total questions (attack+defense) · round · HP lost · Faith spent/recovered · margin crits · Double Strike offers/paid follow-ups · enemy specials`. Round is the resolver's round counter at finish. HP lost is opening minus ending actual HP. Faith recovery is the amount credited after capacity limits; a hit at full Faith can earn zero. Special counts are enemy actions launched, including successfully defended ones. A dash means zero specials. A lost fight's hit count is progress at defeat. Each row is one seed, not a win-rate estimate.

Special key: H = Hail of Stones, F = Falling Debris, S = Splintering Blow, G = Frost Gale, R = Read the Rhythm, A = Ambush, P = Pincer Strike, T = Twin Cut, C = Chain Snare. Other specials, if any, are written in full.

<details>
<summary>Primary matrix · 210 pairs</summary>

| Level | Class | Rank | Start | Answers | T | B |
|---:|---|---|---|---|---|---|
| 1 | Warrior | Minion | Full | Clean | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Warrior | Minion | Full | Imperfect | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Scholar | Minion | Full | Clean | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Scholar | Minion | Full | Imperfect | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Archaeologist | Minion | Full | Clean | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Archaeologist | Minion | Full | Imperfect | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Minister | Minion | Full | Clean | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Minister | Minion | Full | Imperfect | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Son | Minion | Full | Clean | W · 3 · 6 (3+3) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 6 (3+3) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Son | Minion | Full | Imperfect | W · 3 · 6 (3+3) · 4 · 0 · 0/0 · 3 · 0/0 · R1 | W · 3 · 6 (3+3) · 4 · 0 · 0/0 · 3 · 0/0 · R1 |
| 1 | Warrior | Boss | Full | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Warrior | Boss | Full | Imperfect | L · 12 · 32 (16+16) · 17 · 12 · 0/0 · 0 · 0/0 · H10 | L · 12 · 32 (16+16) · 17 · 12 · 0/0 · 0 · 0/0 · H10 |
| 1 | Warrior | Boss | 1 Faith | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/7 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Warrior | Boss | 1 Faith | Imperfect | L · 12 · 32 (16+16) · 17 · 12 · 0/7 · 0 · 0/0 · H10 | L · 12 · 32 (16+16) · 17 · 12 · 0/0 · 0 · 0/0 · H10 |
| 1 | Scholar | Boss | Full | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Scholar | Boss | Full | Imperfect | L · 9 · 23 (11+12) · 13 · 10 · 0/0 · 0 · 0/0 · H8 | L · 9 · 23 (11+12) · 13 · 10 · 0/0 · 0 · 0/0 · H8 |
| 1 | Scholar | Boss | 1 Faith | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/7 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Scholar | Boss | 1 Faith | Imperfect | L · 9 · 23 (11+12) · 13 · 10 · 0/7 · 0 · 0/0 · H8 | L · 9 · 23 (11+12) · 13 · 10 · 0/0 · 0 · 0/0 · H8 |
| 1 | Archaeologist | Boss | Full | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Archaeologist | Boss | Full | Imperfect | L · 12 · 32 (16+16) · 17 · 12 · 0/0 · 0 · 0/0 · H10 | L · 12 · 32 (16+16) · 17 · 12 · 0/0 · 0 · 0/0 · H10 |
| 1 | Archaeologist | Boss | 1 Faith | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/7 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Archaeologist | Boss | 1 Faith | Imperfect | L · 12 · 32 (16+16) · 17 · 12 · 0/7 · 0 · 0/0 · H10 | L · 12 · 32 (16+16) · 17 · 12 · 0/0 · 0 · 0/0 · H10 |
| 1 | Minister | Boss | Full | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Minister | Boss | Full | Imperfect | L · 12 · 32 (16+16) · 17 · 11 · 0/0 · 0 · 0/0 · H10 | L · 12 · 32 (16+16) · 17 · 11 · 0/0 · 0 · 0/0 · H10 |
| 1 | Minister | Boss | 1 Faith | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/7 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Minister | Boss | 1 Faith | Imperfect | L · 12 · 32 (16+16) · 17 · 11 · 0/7 · 0 · 0/0 · H10 | L · 12 · 32 (16+16) · 17 · 11 · 0/0 · 0 · 0/0 · H10 |
| 1 | Son | Boss | Full | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Son | Boss | Full | Imperfect | L · 9 · 24 (12+12) · 13 · 12 · 0/0 · 0 · 0/0 · H9 | L · 9 · 24 (12+12) · 13 · 12 · 0/0 · 0 · 0/0 · H9 |
| 1 | Son | Boss | 1 Faith | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · H9 |
| 1 | Son | Boss | 1 Faith | Imperfect | L · 9 · 24 (12+12) · 13 · 12 · 0/0 · 0 · 0/0 · H9 | L · 9 · 24 (12+12) · 13 · 12 · 0/0 · 0 · 0/0 · H9 |
| 5 | Warrior | Lieutenant | Full | Clean | W · 8 · 16 (8+8) · 9 · 0 · 0/0 · 0 · 0/0 · R2 S2 | W · 8 · 16 (8+8) · 9 · 0 · 0/0 · 0 · 0/0 · R2 S2 |
| 5 | Warrior | Lieutenant | Full | Imperfect | W · 9 · 21 (11+10) · 12 · 4 · 0/0 · 0 · 0/0 · R2 S2 | W · 9 · 21 (11+10) · 12 · 4 · 0/0 · 0 · 0/0 · R2 S2 |
| 5 | Scholar | Lieutenant | Full | Clean | W · 8 · 16 (8+8) · 9 · 0 · 0/0 · 0 · 0/0 · R2 S2 | W · 8 · 16 (8+8) · 9 · 0 · 0/0 · 0 · 0/0 · R2 S2 |
| 5 | Scholar | Lieutenant | Full | Imperfect | W · 8 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · R2 S2 | W · 8 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · R2 S2 |
| 5 | Archaeologist | Lieutenant | Full | Clean | W · 8 · 16 (8+8) · 9 · 0 · 0/0 · 0 · 0/0 · R2 S2 | W · 8 · 16 (8+8) · 9 · 0 · 0/0 · 0 · 0/0 · R2 S2 |
| 5 | Archaeologist | Lieutenant | Full | Imperfect | W · 8 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · R2 S2 | W · 8 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · R2 S2 |
| 5 | Minister | Lieutenant | Full | Clean | W · 8 · 16 (8+8) · 9 · 0 · 0/0 · 0 · 0/0 · R2 S2 | W · 8 · 16 (8+8) · 9 · 0 · 0/0 · 0 · 0/0 · R2 S2 |
| 5 | Minister | Lieutenant | Full | Imperfect | W · 8 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · R2 S2 | W · 8 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · R2 S2 |
| 5 | Son | Lieutenant | Full | Clean | W · 9 · 17 (9+8) · 10 · 0 · 0/0 · 0 · 0/0 · C1 S2 | W · 9 · 17 (9+8) · 10 · 0 · 0/0 · 0 · 0/0 · C1 S2 |
| 5 | Son | Lieutenant | Full | Imperfect | W · 9 · 22 (11+11) · 12 · 7 · 0/0 · 0 · 0/0 · C1 R1 S2 | W · 9 · 22 (11+11) · 12 · 7 · 0/0 · 0 · 0/0 · C1 R1 S2 |
| 5 | Warrior | Boss | Full | Clean | W · 15 · 29 (15+14) · 16 · 0 · 0/0 · 0 · 0/0 · F6 H5 | W · 15 · 29 (15+14) · 16 · 0 · 0/0 · 0 · 0/0 · F6 H5 |
| 5 | Warrior | Boss | Full | Imperfect | W · 17 · 44 (22+22) · 23 · 21 · 0/0 · 0 · 0/0 · F9 H6 | W · 17 · 44 (22+22) · 23 · 21 · 0/0 · 0 · 0/0 · F9 H6 |
| 5 | Warrior | Boss | 1 Faith | Clean | W · 16 · 32 (16+16) · 17 · 0 · 0/11 · 0 · 0/0 · F6 H6 | W · 19 · 38 (19+19) · 20 · 0 · 0/0 · 0 · 0/0 · F7 H6 |
| 5 | Warrior | Boss | 1 Faith | Imperfect | W · 18 · 45 (23+22) · 24 · 21 · 0/11 · 0 · 0/0 · F9 H6 | W · 21 · 53 (27+26) · 28 · 23 · 0/0 · 0 · 0/0 · F10 H7 |
| 5 | Scholar | Boss | Full | Clean | W · 15 · 29 (15+14) · 16 · 0 · 0/0 · 0 · 0/0 · F6 H5 | W · 15 · 29 (15+14) · 16 · 0 · 0/0 · 0 · 0/0 · F6 H5 |
| 5 | Scholar | Boss | Full | Imperfect | L · 12 · 31 (15+16) · 17 · 18 · 0/0 · 0 · 0/0 · F7 H5 | L · 12 · 31 (15+16) · 17 · 18 · 0/0 · 0 · 0/0 · F7 H5 |
| 5 | Scholar | Boss | 1 Faith | Clean | W · 16 · 32 (16+16) · 17 · 0 · 0/19 · 0 · 0/0 · F6 H6 | W · 19 · 38 (19+19) · 20 · 0 · 0/0 · 0 · 0/0 · F7 H6 |
| 5 | Scholar | Boss | 1 Faith | Imperfect | L · 12 · 31 (15+16) · 17 · 18 · 0/19 · 0 · 0/0 · F7 H5 | L · 12 · 31 (15+16) · 17 · 18 · 0/0 · 0 · 0/0 · F7 H5 |
| 5 | Archaeologist | Boss | Full | Clean | W · 15 · 29 (15+14) · 16 · 0 · 0/0 · 0 · 0/0 · F6 H5 | W · 15 · 29 (15+14) · 16 · 0 · 0/0 · 0 · 0/0 · F6 H5 |
| 5 | Archaeologist | Boss | Full | Imperfect | W · 15 · 37 (19+18) · 20 · 19 · 0/0 · 0 · 0/0 · F9 H5 | W · 15 · 37 (19+18) · 20 · 19 · 0/0 · 0 · 0/0 · F9 H5 |
| 5 | Archaeologist | Boss | 1 Faith | Clean | W · 16 · 32 (16+16) · 17 · 0 · 0/15 · 0 · 0/0 · F6 H6 | W · 19 · 38 (19+19) · 20 · 0 · 0/0 · 0 · 0/0 · F7 H6 |
| 5 | Archaeologist | Boss | 1 Faith | Imperfect | W · 17 · 44 (22+22) · 23 · 21 · 0/15 · 0 · 0/0 · F9 H6 | W · 21 · 53 (27+26) · 28 · 23 · 0/0 · 0 · 0/0 · F10 H7 |
| 5 | Minister | Boss | Full | Clean | W · 15 · 29 (15+14) · 16 · 0 · 0/0 · 0 · 0/0 · F6 H5 | W · 15 · 29 (15+14) · 16 · 0 · 0/0 · 0 · 0/0 · F6 H5 |
| 5 | Minister | Boss | Full | Imperfect | L · 9 · 24 (12+12) · 13 · 15 · 0/0 · 0 · 0/0 · F6 H5 | L · 9 · 24 (12+12) · 13 · 15 · 0/0 · 0 · 0/0 · F6 H5 |
| 5 | Minister | Boss | 1 Faith | Clean | W · 16 · 32 (16+16) · 17 · 0 · 0/23 · 0 · 0/0 · F6 H6 | W · 19 · 38 (19+19) · 20 · 0 · 0/0 · 0 · 0/0 · F7 H6 |
| 5 | Minister | Boss | 1 Faith | Imperfect | L · 9 · 24 (12+12) · 13 · 15 · 0/23 · 0 · 0/0 · F6 H5 | L · 9 · 24 (12+12) · 13 · 15 · 0/0 · 0 · 0/0 · F6 H5 |
| 5 | Son | Boss | Full | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · F5 H6 | W · 16 · 31 (16+15) · 17 · 0 · 0/0 · 0 · 0/0 · F5 H6 |
| 5 | Son | Boss | Full | Imperfect | L · 12 · 31 (15+16) · 17 · 20 · 0/0 · 0 · 0/0 · F7 H5 | L · 12 · 31 (15+16) · 17 · 20 · 0/0 · 0 · 0/0 · F7 H5 |
| 5 | Son | Boss | 1 Faith | Clean | W · 16 · 31 (16+15) · 17 · 0 · 0/12 · 0 · 0/0 · F5 H6 | W · 18 · 35 (18+17) · 19 · 0 · 0/0 · 0 · 0/0 · F5 H7 |
| 5 | Son | Boss | 1 Faith | Imperfect | L · 12 · 31 (15+16) · 17 · 20 · 0/12 · 0 · 0/0 · F7 H5 | L · 12 · 31 (15+16) · 17 · 20 · 0/0 · 0 · 0/0 · F7 H5 |
| 9 | Warrior | Minion | Full | Clean | W · 5 · 9 (5+4) · 6 · 0 · 16/2 · 0 · 2/2 · T1 | W · 5 · 9 (5+4) · 6 · 0 · 16/0 · 0 · 2/2 · T1 |
| 9 | Warrior | Minion | Full | Imperfect | W · 5 · 11 (6+5) · 7 · 2 · 16/2 · 0 · 2/2 · T1 | W · 5 · 11 (6+5) · 7 · 2 · 16/0 · 0 · 2/2 · T1 |
| 9 | Scholar | Minion | Full | Clean | W · 7 · 13 (7+6) · 8 · 0 · 0/0 · 0 · 0/0 · T1 | W · 7 · 13 (7+6) · 8 · 0 · 0/0 · 0 · 0/0 · T1 |
| 9 | Scholar | Minion | Full | Imperfect | W · 9 · 21 (11+10) · 12 · 5 · 0/0 · 0 · 0/0 · T1 | W · 9 · 21 (11+10) · 12 · 5 · 0/0 · 0 · 0/0 · T1 |
| 9 | Archaeologist | Minion | Full | Clean | W · 7 · 13 (7+6) · 8 · 0 · 0/0 · 0 · 0/0 · T1 | W · 7 · 13 (7+6) · 8 · 0 · 0/0 · 0 · 0/0 · T1 |
| 9 | Archaeologist | Minion | Full | Imperfect | W · 7 · 18 (9+9) · 10 · 4 · 0/0 · 0 · 0/0 · T1 | W · 7 · 18 (9+9) · 10 · 4 · 0/0 · 0 · 0/0 · T1 |
| 9 | Minister | Minion | Full | Clean | W · 7 · 13 (7+6) · 8 · 2 · 0/0 · 0 · 0/0 · T1 | W · 7 · 13 (7+6) · 8 · 2 · 0/0 · 0 · 0/0 · T1 |
| 9 | Minister | Minion | Full | Imperfect | W · 9 · 21 (11+10) · 12 · 7 · 0/0 · 0 · 0/0 · T1 | W · 9 · 21 (11+10) · 12 · 7 · 0/0 · 0 · 0/0 · T1 |
| 9 | Son | Minion | Full | Clean | W · 8 · 15 (8+7) · 9 · 2 · 0/0 · 0 · 0/0 · T1 | W · 8 · 15 (8+7) · 9 · 2 · 0/0 · 0 · 0/0 · T1 |
| 9 | Son | Minion | Full | Imperfect | W · 7 · 17 (9+8) · 10 · 6 · 0/0 · 0 · 0/0 · T1 | W · 7 · 17 (9+8) · 10 · 6 · 0/0 · 0 · 0/0 · T1 |
| 9 | Warrior | Boss | Full | Clean | W · 10 · 20 (10+10) · 11 · 0 · 24/16 · 0 · 3/3 · A2 H5 | W · 11 · 21 (11+10) · 12 · 0 · 16/0 · 0 · 3/2 · A2 H5 |
| 9 | Warrior | Boss | Full | Imperfect | W · 10 · 25 (13+12) · 14 · 10 · 24/16 · 0 · 4/3 · A2 H5 | W · 11 · 27 (14+13) · 15 · 10 · 16/0 · 0 · 5/2 · A2 H6 |
| 9 | Warrior | Boss | 1 Faith | Clean | W · 11 · 21 (11+10) · 12 · 0 · 16/22 · 0 · 3/2 · A2 H5 | W · 12 · 23 (12+11) · 13 · 0 · 0/0 · 0 · 4/0 · A2 H5 |
| 9 | Warrior | Boss | 1 Faith | Imperfect | W · 10 · 25 (13+12) · 14 · 10 · 16/20 · 0 · 5/2 · A2 H5 | W · 14 · 35 (18+17) · 19 · 12 · 0/0 · 0 · 7/0 · A2 H7 |
| 9 | Scholar | Boss | Full | Clean | W · 9 · 18 (9+9) · 10 · 0 · 0/0 · 0 · 0/0 · A3 H3 | W · 9 · 18 (9+9) · 10 · 0 · 0/0 · 0 · 0/0 · A3 H3 |
| 9 | Scholar | Boss | Full | Imperfect | W · 10 · 25 (13+12) · 14 · 9 · 0/0 · 0 · 0/0 · A3 H4 | W · 10 · 25 (13+12) · 14 · 9 · 0/0 · 0 · 0/0 · A3 H4 |
| 9 | Scholar | Boss | 1 Faith | Clean | W · 10 · 20 (10+10) · 11 · 0 · 0/20 · 0 · 0/0 · A4 H3 | W · 13 · 25 (13+12) · 14 · 0 · 0/0 · 0 · 0/0 · A4 H3 |
| 9 | Scholar | Boss | 1 Faith | Imperfect | W · 11 · 27 (14+13) · 15 · 9 · 0/22 · 0 · 0/0 · A3 H5 | W · 13 · 33 (17+16) · 18 · 11 · 0/0 · 0 · 0/0 · A3 H5 |
| 9 | Archaeologist | Boss | Full | Clean | W · 11 · 21 (11+10) · 12 · 0 · 0/0 · 0 · 0/0 · A2 H5 | W · 11 · 21 (11+10) · 12 · 0 · 0/0 · 0 · 0/0 · A2 H5 |
| 9 | Archaeologist | Boss | Full | Imperfect | W · 12 · 30 (15+15) · 16 · 20 · 0/0 · 0 · 0/0 · A2 H6 | W · 12 · 30 (15+15) · 16 · 20 · 0/0 · 0 · 0/0 · A2 H6 |
| 9 | Archaeologist | Boss | 1 Faith | Clean | W · 11 · 21 (11+10) · 12 · 0 · 0/22 · 0 · 0/0 · A2 H5 | W · 12 · 23 (12+11) · 13 · 0 · 0/0 · 0 · 0/0 · A2 H5 |
| 9 | Archaeologist | Boss | 1 Faith | Imperfect | W · 12 · 30 (15+15) · 16 · 20 · 0/23 · 0 · 0/0 · A2 H6 | W · 14 · 35 (18+17) · 19 · 22 · 0/0 · 0 · 0/0 · A2 H7 |
| 9 | Minister | Boss | Full | Clean | W · 9 · 18 (9+9) · 10 · 7 · 0/0 · 0 · 0/0 · A3 H3 | W · 9 · 18 (9+9) · 10 · 7 · 0/0 · 0 · 0/0 · A3 H3 |
| 9 | Minister | Boss | Full | Imperfect | W · 10 · 26 (13+13) · 14 · 2 · 0/-34 · 0 · 0/0 · A3 H4 | W · 10 · 26 (13+13) · 14 · 2 · 0/-40 · 0 · 0/0 · A3 H4 |
| 9 | Minister | Boss | 1 Faith | Clean | W · 10 · 20 (10+10) · 11 · 7 · 0/20 · 0 · 0/0 · A4 H3 | W · 13 · 25 (13+12) · 14 · 7 · 0/0 · 0 · 0/0 · A4 H3 |
| 9 | Minister | Boss | 1 Faith | Imperfect | W · 11 · 27 (14+13) · 15 · 2 · 0/7 · 0 · 0/0 · A3 H4 | W · 12 · 30 (15+15) · 16 · 2 · 0/-1 · 0 · 0/0 · A4 H4 |
| 9 | Son | Boss | Full | Clean | W · 11 · 21 (11+10) · 12 · 0 · 0/0 · 0 · 0/0 · A2 H5 | W · 11 · 21 (11+10) · 12 · 0 · 0/0 · 0 · 0/0 · A2 H5 |
| 9 | Son | Boss | Full | Imperfect | W · 12 · 30 (15+15) · 16 · 14 · 0/0 · 0 · 0/0 · A2 H6 | W · 12 · 30 (15+15) · 16 · 14 · 0/0 · 0 · 0/0 · A2 H6 |
| 9 | Son | Boss | 1 Faith | Clean | W · 11 · 21 (11+10) · 12 · 0 · 0/22 · 0 · 0/0 · A2 H5 | W · 12 · 23 (12+11) · 13 · 0 · 0/0 · 0 · 0/0 · A2 H5 |
| 9 | Son | Boss | 1 Faith | Imperfect | W · 12 · 30 (15+15) · 16 · 14 · 0/24 · 0 · 0/0 · A2 H6 | W · 14 · 35 (18+17) · 19 · 16 · 0/0 · 0 · 0/0 · A2 H7 |
| 13 | Warrior | Sub-boss | Full | Clean | W · 8 · 16 (8+8) · 9 · 0 · 16/6 · 0 · 2/2 · P3 R1 | W · 8 · 16 (8+8) · 9 · 0 · 16/0 · 0 · 2/2 · P3 R1 |
| 13 | Warrior | Sub-boss | Full | Imperfect | W · 7 · 18 (9+9) · 10 · 7 · 24/5 · 0 · 3/3 · P3 R2 | W · 8 · 19 (10+9) · 11 · 7 · 16/0 · 0 · 4/2 · P3 R2 |
| 13 | Scholar | Sub-boss | Full | Clean | W · 8 · 16 (8+8) · 9 · 9 · 0/0 · 0 · 0/0 · P1 R3 | W · 8 · 16 (8+8) · 9 · 9 · 0/0 · 0 · 0/0 · P1 R3 |
| 13 | Scholar | Sub-boss | Full | Imperfect | W · 8 · 20 (10+10) · 11 · 16 · 0/0 · 0 · 0/0 · P2 R3 | W · 8 · 20 (10+10) · 11 · 16 · 0/0 · 0 · 0/0 · P2 R3 |
| 13 | Archaeologist | Sub-boss | Full | Clean | W · 10 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · P3 R2 | W · 10 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · P3 R2 |
| 13 | Archaeologist | Sub-boss | Full | Imperfect | W · 10 · 25 (13+12) · 14 · 11 · 0/0 · 0 · 0/0 · P3 R2 | W · 10 · 25 (13+12) · 14 · 11 · 0/0 · 0 · 0/0 · P3 R2 |
| 13 | Minister | Sub-boss | Full | Clean | W · 8 · 16 (8+8) · 9 · 5 · 0/0 · 0 · 0/0 · P1 R3 | W · 8 · 16 (8+8) · 9 · 5 · 0/0 · 0 · 0/0 · P1 R3 |
| 13 | Minister | Sub-boss | Full | Imperfect | W · 8 · 20 (10+10) · 11 · 11 · 0/0 · 0 · 0/0 · P2 R3 | W · 8 · 20 (10+10) · 11 · 11 · 0/0 · 0 · 0/0 · P2 R3 |
| 13 | Son | Sub-boss | Full | Clean | W · 10 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · P3 R2 | W · 10 · 19 (10+9) · 11 · 4 · 0/0 · 0 · 0/0 · P3 R2 |
| 13 | Son | Sub-boss | Full | Imperfect | W · 10 · 25 (13+12) · 14 · 11 · 0/0 · 0 · 0/0 · P3 R2 | W · 10 · 25 (13+12) · 14 · 11 · 0/0 · 0 · 0/0 · P3 R2 |
| 13 | Warrior | Boss | Full | Clean | W · 8 · 16 (8+8) · 10 · 0 · 24/6 · 0 · 3/3 · H4 S2 | W · 9 · 18 (9+9) · 10 · 0 · 16/0 · 0 · 3/2 · H4 S2 |
| 13 | Warrior | Boss | Full | Imperfect | W · 9 · 21 (11+10) · 12 · 9 · 24/7 · 0 · 4/3 · H5 S2 | W · 10 · 25 (13+12) · 14 · 11 · 16/0 · 0 · 4/2 · H5 S2 |
| 13 | Warrior | Boss | 1 Faith | Clean | W · 10 · 20 (10+10) · 11 · 0 · 8/10 · 0 · 3/1 · H4 S3 | W · 11 · 21 (11+10) · 12 · 0 · 0/0 · 0 · 3/0 · H4 S3 |
| 13 | Warrior | Boss | 1 Faith | Imperfect | W · 11 · 28 (14+14) · 15 · 11 · 8/11 · 0 · 5/1 · H5 S2 | W · 12 · 29 (15+14) · 16 · 11 · 0/0 · 0 · 5/0 · H5 S2 |
| 13 | Scholar | Boss | Full | Clean | W · 8 · 16 (8+8) · 9 · 11 · 0/0 · 0 · 0/0 · H3 S3 | W · 8 · 16 (8+8) · 9 · 11 · 0/0 · 0 · 0/0 · H3 S3 |
| 13 | Scholar | Boss | Full | Imperfect | W · 8 · 20 (10+10) · 11 · 23 · 0/0 · 0 · 0/0 · H3 S4 | W · 8 · 20 (10+10) · 11 · 23 · 0/0 · 0 · 0/0 · H3 S4 |
| 13 | Scholar | Boss | 1 Faith | Clean | W · 8 · 16 (8+8) · 9 · 11 · 0/8 · 0 · 0/0 · H3 S3 | W · 9 · 18 (9+9) · 10 · 11 · 0/0 · 0 · 0/0 · H3 S4 |
| 13 | Scholar | Boss | 1 Faith | Imperfect | W · 8 · 20 (10+10) · 11 · 23 · 0/8 · 0 · 0/0 · H3 S4 | W · 8 · 20 (10+10) · 11 · 23 · 0/0 · 0 · 0/0 · H3 S4 |
| 13 | Archaeologist | Boss | Full | Clean | W · 10 · 20 (10+10) · 11 · 22 · 0/0 · 0 · 0/0 · H4 S3 | W · 10 · 20 (10+10) · 11 · 22 · 0/0 · 0 · 0/0 · H4 S3 |
| 13 | Archaeologist | Boss | Full | Imperfect | W · 10 · 25 (13+12) · 14 · 22 · 0/0 · 0 · 0/0 · H5 S2 | W · 10 · 25 (13+12) · 14 · 22 · 0/0 · 0 · 0/0 · H5 S2 |
| 13 | Archaeologist | Boss | 1 Faith | Clean | W · 10 · 20 (10+10) · 11 · 22 · 0/10 · 0 · 0/0 · H4 S3 | W · 11 · 21 (11+10) · 12 · 22 · 0/0 · 0 · 0/0 · H4 S3 |
| 13 | Archaeologist | Boss | 1 Faith | Imperfect | W · 11 · 28 (14+14) · 15 · 23 · 0/11 · 0 · 0/0 · H5 S2 | W · 12 · 29 (15+14) · 16 · 23 · 0/0 · 0 · 0/0 · H5 S2 |
| 13 | Minister | Boss | Full | Clean | W · 8 · 16 (8+8) · 9 · 15 · 0/0 · 0 · 0/0 · H3 S3 | W · 8 · 16 (8+8) · 9 · 15 · 0/0 · 0 · 0/0 · H3 S3 |
| 13 | Minister | Boss | Full | Imperfect | L · 6 · 16 (8+8) · 9 · 23 · 0/0 · 0 · 0/0 · H3 S4 | L · 6 · 16 (8+8) · 9 · 23 · 0/0 · 0 · 0/0 · H3 S4 |
| 13 | Minister | Boss | 1 Faith | Clean | W · 8 · 16 (8+8) · 9 · 15 · 0/8 · 0 · 0/0 · H3 S3 | W · 9 · 18 (9+9) · 10 · 15 · 0/0 · 0 · 0/0 · H3 S4 |
| 13 | Minister | Boss | 1 Faith | Imperfect | L · 6 · 16 (8+8) · 9 · 23 · 0/6 · 0 · 0/0 · H3 S4 | L · 6 · 16 (8+8) · 9 · 23 · 0/0 · 0 · 0/0 · H3 S4 |
| 13 | Son | Boss | Full | Clean | W · 10 · 20 (10+10) · 11 · 10 · 0/0 · 0 · 0/0 · H4 S3 | W · 10 · 20 (10+10) · 11 · 10 · 0/0 · 0 · 0/0 · H4 S3 |
| 13 | Son | Boss | Full | Imperfect | W · 10 · 25 (13+12) · 14 · 15 · 0/0 · 0 · 0/0 · H5 S2 | W · 10 · 25 (13+12) · 14 · 15 · 0/0 · 0 · 0/0 · H5 S2 |
| 13 | Son | Boss | 1 Faith | Clean | W · 10 · 20 (10+10) · 11 · 10 · 0/10 · 0 · 0/0 · H4 S3 | W · 11 · 21 (11+10) · 12 · 10 · 0/0 · 0 · 0/0 · H4 S3 |
| 13 | Son | Boss | 1 Faith | Imperfect | W · 11 · 28 (14+14) · 15 · 16 · 0/11 · 0 · 0/0 · H5 S2 | W · 12 · 29 (15+14) · 16 · 16 · 0/0 · 0 · 0/0 · H5 S2 |
| 15 | Warrior | Minion | Full | Clean | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · T1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · T1 |
| 15 | Warrior | Minion | Full | Imperfect | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · T1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · T1 |
| 15 | Scholar | Minion | Full | Clean | W · 4 · 7 (4+3) · 5 · 7 · 0/0 · 4 · 0/0 · T1 | W · 4 · 7 (4+3) · 5 · 7 · 0/0 · 4 · 0/0 · T1 |
| 15 | Scholar | Minion | Full | Imperfect | W · 4 · 9 (5+4) · 6 · 10 · 0/0 · 4 · 0/0 · T1 | W · 4 · 9 (5+4) · 6 · 10 · 0/0 · 4 · 0/0 · T1 |
| 15 | Archaeologist | Minion | Full | Clean | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · T1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · T1 |
| 15 | Archaeologist | Minion | Full | Imperfect | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · T1 | W · 3 · 5 (3+2) · 4 · 0 · 0/0 · 3 · 0/0 · T1 |
| 15 | Minister | Minion | Full | Clean | W · 4 · 7 (4+3) · 5 · 3 · 0/0 · 4 · 0/0 · T1 | W · 4 · 7 (4+3) · 5 · 3 · 0/0 · 4 · 0/0 · T1 |
| 15 | Minister | Minion | Full | Imperfect | W · 4 · 9 (5+4) · 6 · 6 · 0/0 · 4 · 0/0 · T1 | W · 4 · 9 (5+4) · 6 · 6 · 0/0 · 4 · 0/0 · T1 |
| 15 | Son | Minion | Full | Clean | W · 3 · 6 (3+3) · 4 · 2 · 0/0 · 3 · 0/0 · T1 | W · 3 · 6 (3+3) · 4 · 2 · 0/0 · 3 · 0/0 · T1 |
| 15 | Son | Minion | Full | Imperfect | W · 3 · 6 (3+3) · 4 · 2 · 0/0 · 3 · 0/0 · T1 | W · 3 · 6 (3+3) · 4 · 2 · 0/0 · 3 · 0/0 · T1 |
| 15 | Warrior | Boss | Full | Clean | W · 9 · 18 (9+9) · 10 · 0 · 24/7 · 0 · 3/3 · H6 | W · 9 · 18 (9+9) · 10 · 0 · 16/0 · 0 · 3/2 · H6 |
| 15 | Warrior | Boss | Full | Imperfect | W · 8 · 19 (10+9) · 11 · 8 · 24/6 · 0 · 3/3 · H6 | W · 9 · 22 (11+11) · 12 · 8 · 16/0 · 0 · 3/2 · H6 |
| 15 | Warrior | Boss | 1 Faith | Clean | W · 11 · 22 (11+11) · 12 · 0 · 8/11 · 0 · 4/1 · H6 | W · 12 · 24 (12+12) · 13 · 0 · 0/0 · 0 · 4/0 · H6 |
| 15 | Warrior | Boss | 1 Faith | Imperfect | W · 10 · 26 (13+13) · 14 · 14 · 8/10 · 0 · 3/1 · H7 | W · 11 · 28 (14+14) · 15 · 14 · 0/0 · 0 · 3/0 · H7 |
| 15 | Scholar | Boss | Full | Clean | W · 9 · 18 (9+9) · 10 · 15 · 0/0 · 0 · 0/0 · H6 | W · 9 · 18 (9+9) · 10 · 15 · 0/0 · 0 · 0/0 · H6 |
| 15 | Scholar | Boss | Full | Imperfect | W · 9 · 21 (11+10) · 12 · 24 · 0/0 · 0 · 0/0 · H6 | W · 9 · 21 (11+10) · 12 · 24 · 0/0 · 0 · 0/0 · H6 |
| 15 | Scholar | Boss | 1 Faith | Clean | W · 9 · 18 (9+9) · 10 · 15 · 0/9 · 0 · 0/0 · H6 | W · 9 · 18 (9+9) · 10 · 15 · 0/0 · 0 · 0/0 · H6 |
| 15 | Scholar | Boss | 1 Faith | Imperfect | W · 9 · 21 (11+10) · 12 · 24 · 0/9 · 0 · 0/0 · H6 | W · 10 · 26 (13+13) · 14 · 29 · 0/0 · 0 · 0/0 · H7 |
| 15 | Archaeologist | Boss | Full | Clean | W · 11 · 22 (11+11) · 12 · 22 · 0/0 · 0 · 0/0 · H6 | W · 11 · 22 (11+11) · 12 · 22 · 0/0 · 0 · 0/0 · H6 |
| 15 | Archaeologist | Boss | Full | Imperfect | W · 10 · 26 (13+13) · 14 · 21 · 0/0 · 0 · 0/0 · H7 | W · 10 · 26 (13+13) · 14 · 21 · 0/0 · 0 · 0/0 · H7 |
| 15 | Archaeologist | Boss | 1 Faith | Clean | W · 11 · 22 (11+11) · 12 · 22 · 0/11 · 0 · 0/0 · H6 | W · 12 · 24 (12+12) · 13 · 22 · 0/0 · 0 · 0/0 · H6 |
| 15 | Archaeologist | Boss | 1 Faith | Imperfect | W · 10 · 26 (13+13) · 14 · 21 · 0/10 · 0 · 0/0 · H7 | W · 11 · 28 (14+14) · 15 · 21 · 0/0 · 0 · 0/0 · H7 |
| 15 | Minister | Boss | Full | Clean | W · 9 · 18 (9+9) · 10 · 20 · 0/0 · 0 · 0/0 · H6 | W · 9 · 18 (9+9) · 10 · 20 · 0/0 · 0 · 0/0 · H6 |
| 15 | Minister | Boss | Full | Imperfect | W · 9 · 21 (11+10) · 12 · 22 · 0/0 · 0 · 0/0 · H6 | W · 9 · 21 (11+10) · 12 · 22 · 0/0 · 0 · 0/0 · H6 |
| 15 | Minister | Boss | 1 Faith | Clean | W · 9 · 18 (9+9) · 10 · 20 · 0/9 · 0 · 0/0 · H6 | W · 9 · 18 (9+9) · 10 · 20 · 0/0 · 0 · 0/0 · H6 |
| 15 | Minister | Boss | 1 Faith | Imperfect | W · 9 · 21 (11+10) · 12 · 22 · 0/9 · 0 · 0/0 · H6 | L · 9 · 24 (12+12) · 13 · 25 · 0/0 · 0 · 0/0 · H7 |
| 15 | Son | Boss | Full | Clean | W · 11 · 22 (11+11) · 12 · 6 · 0/0 · 0 · 0/0 · H6 | W · 11 · 22 (11+11) · 12 · 6 · 0/0 · 0 · 0/0 · H6 |
| 15 | Son | Boss | Full | Imperfect | W · 10 · 26 (13+13) · 14 · 17 · 0/0 · 0 · 0/0 · H7 | W · 10 · 26 (13+13) · 14 · 17 · 0/0 · 0 · 0/0 · H7 |
| 15 | Son | Boss | 1 Faith | Clean | W · 11 · 22 (11+11) · 12 · 6 · 0/11 · 0 · 0/0 · H6 | W · 12 · 24 (12+12) · 13 · 6 · 0/0 · 0 · 0/0 · H6 |
| 15 | Son | Boss | 1 Faith | Imperfect | W · 10 · 26 (13+13) · 14 · 17 · 0/10 · 0 · 0/0 · H7 | W · 11 · 28 (14+14) · 15 · 17 · 0/0 · 0 · 0/0 · H7 |
| 4 | Warrior | Sub-boss | Full | Clean | W · 14 · 28 (14+14) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P1 R4 | W · 14 · 28 (14+14) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P1 R4 |
| 4 | Warrior | Sub-boss | Full | Imperfect | W · 15 · 38 (19+19) · 20 · 13 · 0/0 · 0 · 0/0 · C2 P2 R4 | W · 15 · 38 (19+19) · 20 · 13 · 0/0 · 0 · 0/0 · C2 P2 R4 |
| 4 | Scholar | Sub-boss | Full | Clean | W · 14 · 28 (14+14) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P1 R4 | W · 14 · 28 (14+14) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P1 R4 |
| 4 | Scholar | Sub-boss | Full | Imperfect | W · 14 · 36 (18+18) · 19 · 13 · 0/0 · 0 · 0/0 · C2 P2 R4 | W · 14 · 36 (18+18) · 19 · 13 · 0/0 · 0 · 0/0 · C2 P2 R4 |
| 4 | Archaeologist | Sub-boss | Full | Clean | W · 14 · 28 (14+14) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P1 R4 | W · 14 · 28 (14+14) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P1 R4 |
| 4 | Archaeologist | Sub-boss | Full | Imperfect | W · 15 · 38 (19+19) · 20 · 13 · 0/0 · 0 · 0/0 · C2 P2 R4 | W · 15 · 38 (19+19) · 20 · 13 · 0/0 · 0 · 0/0 · C2 P2 R4 |
| 4 | Minister | Sub-boss | Full | Clean | W · 14 · 28 (14+14) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P1 R4 | W · 14 · 28 (14+14) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P1 R4 |
| 4 | Minister | Sub-boss | Full | Imperfect | W · 14 · 36 (18+18) · 19 · 13 · 0/0 · 0 · 0/0 · C2 P2 R4 | W · 14 · 36 (18+18) · 19 · 13 · 0/0 · 0 · 0/0 · C2 P2 R4 |
| 4 | Son | Sub-boss | Full | Clean | W · 14 · 27 (14+13) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P2 R3 | W · 14 · 27 (14+13) · 15 · 0 · 0/0 · 0 · 0/0 · C2 P2 R3 |
| 4 | Son | Sub-boss | Full | Imperfect | L · 15 · 39 (19+20) · 21 · 18 · 0/0 · 0 · 0/0 · C2 P2 R4 | L · 15 · 39 (19+20) · 21 · 18 · 0/0 · 0 · 0/0 · C2 P2 R4 |
| 4 | Warrior | Boss | Full | Clean | W · 14 · 27 (14+13) · 15 · 0 · 0/0 · 0 · 0/0 · F4 H2 S6 | W · 14 · 27 (14+13) · 15 · 0 · 0/0 · 0 · 0/0 · F4 H2 S6 |
| 4 | Warrior | Boss | Full | Imperfect | L · 12 · 31 (15+16) · 17 · 24 · 0/0 · 0 · 0/0 · F4 H2 S8 | L · 12 · 31 (15+16) · 17 · 24 · 0/0 · 0 · 0/0 · F4 H2 S8 |
| 4 | Warrior | Boss | 1 Faith | Clean | W · 15 · 29 (15+14) · 16 · 0 · 0/10 · 0 · 0/0 · F4 H2 S7 | W · 17 · 34 (17+17) · 18 · 0 · 0/0 · 0 · 0/0 · F5 H2 S7 |
| 4 | Warrior | Boss | 1 Faith | Imperfect | L · 12 · 31 (15+16) · 17 · 24 · 0/10 · 0 · 0/0 · F4 H2 S8 | L · 12 · 31 (15+16) · 17 · 24 · 0/0 · 0 · 0/0 · F4 H2 S8 |
| 4 | Scholar | Boss | Full | Clean | W · 13 · 26 (13+13) · 14 · 0 · 0/0 · 0 · 0/0 · F4 H2 S6 | W · 13 · 26 (13+13) · 14 · 0 · 0/0 · 0 · 0/0 · F4 H2 S6 |
| 4 | Scholar | Boss | Full | Imperfect | L · 9 · 23 (11+12) · 13 · 16 · 0/0 · 0 · 0/0 · F2 H2 S8 | L · 9 · 23 (11+12) · 13 · 16 · 0/0 · 0 · 0/0 · F2 H2 S8 |
| 4 | Scholar | Boss | 1 Faith | Clean | W · 14 · 27 (14+13) · 15 · 0 · 0/16 · 0 · 0/0 · F4 H2 S6 | W · 17 · 34 (17+17) · 18 · 0 · 0/0 · 0 · 0/0 · F5 H2 S7 |
| 4 | Scholar | Boss | 1 Faith | Imperfect | L · 9 · 23 (11+12) · 13 · 16 · 0/16 · 0 · 0/0 · F2 H2 S8 | L · 9 · 23 (11+12) · 13 · 16 · 0/0 · 0 · 0/0 · F2 H2 S8 |
| 4 | Archaeologist | Boss | Full | Clean | W · 13 · 26 (13+13) · 14 · 0 · 0/0 · 0 · 0/0 · F4 H2 S6 | W · 13 · 26 (13+13) · 14 · 0 · 0/0 · 0 · 0/0 · F4 H2 S6 |
| 4 | Archaeologist | Boss | Full | Imperfect | L · 12 · 31 (15+16) · 17 · 21 · 0/0 · 0 · 0/0 · F4 H2 S8 | L · 12 · 31 (15+16) · 17 · 21 · 0/0 · 0 · 0/0 · F4 H2 S8 |
| 4 | Archaeologist | Boss | 1 Faith | Clean | W · 15 · 29 (15+14) · 16 · 0 · 0/13 · 0 · 0/0 · F4 H2 S7 | W · 17 · 34 (17+17) · 18 · 0 · 0/0 · 0 · 0/0 · F5 H2 S7 |
| 4 | Archaeologist | Boss | 1 Faith | Imperfect | L · 12 · 31 (15+16) · 17 · 21 · 0/13 · 0 · 0/0 · F4 H2 S8 | L · 12 · 31 (15+16) · 17 · 21 · 0/0 · 0 · 0/0 · F4 H2 S8 |
| 4 | Minister | Boss | Full | Clean | W · 13 · 26 (13+13) · 14 · 0 · 0/0 · 0 · 0/0 · F4 H2 S6 | W · 13 · 26 (13+13) · 14 · 0 · 0/0 · 0 · 0/0 · F4 H2 S6 |
| 4 | Minister | Boss | Full | Imperfect | L · 9 · 23 (11+12) · 13 · 14 · 0/0 · 0 · 0/0 · F2 H2 S8 | L · 9 · 23 (11+12) · 13 · 14 · 0/0 · 0 · 0/0 · F2 H2 S8 |
| 4 | Minister | Boss | 1 Faith | Clean | W · 14 · 27 (14+13) · 15 · 0 · 0/19 · 0 · 0/0 · F4 H2 S6 | W · 17 · 34 (17+17) · 18 · 0 · 0/0 · 0 · 0/0 · F5 H2 S7 |
| 4 | Minister | Boss | 1 Faith | Imperfect | L · 9 · 23 (11+12) · 13 · 14 · 0/19 · 0 · 0/0 · F2 H2 S8 | L · 9 · 23 (11+12) · 13 · 14 · 0/0 · 0 · 0/0 · F2 H2 S8 |
| 4 | Son | Boss | Full | Clean | W · 18 · 35 (18+17) · 19 · 0 · 0/0 · 0 · 0/0 · F6 H3 S5 | W · 18 · 35 (18+17) · 19 · 0 · 0/0 · 0 · 0/0 · F6 H3 S5 |
| 4 | Son | Boss | Full | Imperfect | L · 9 · 24 (12+12) · 13 · 18 · 0/0 · 0 · 0/0 · F4 H3 S5 | L · 9 · 24 (12+12) · 13 · 18 · 0/0 · 0 · 0/0 · F4 H3 S5 |
| 4 | Son | Boss | 1 Faith | Clean | W · 18 · 35 (18+17) · 19 · 0 · 0/9 · 0 · 0/0 · F6 H3 S5 | W · 18 · 35 (18+17) · 19 · 0 · 0/0 · 0 · 0/0 · F6 H3 S5 |
| 4 | Son | Boss | 1 Faith | Imperfect | L · 9 · 24 (12+12) · 13 · 18 · 0/9 · 0 · 0/0 · F4 H3 S5 | L · 9 · 24 (12+12) · 13 · 18 · 0/0 · 0 · 0/0 · F4 H3 S5 |
| 6 | Warrior | Minion | Full | Clean | W · 4 · 8 (4+4) · 5 · 0 · 8/1 · 4 · 1/1 · T1 | W · 4 · 8 (4+4) · 5 · 0 · 8/0 · 4 · 1/1 · T1 |
| 6 | Warrior | Minion | Full | Imperfect | W · 4 · 10 (5+5) · 6 · 2 · 8/1 · 4 · 1/1 · T1 | W · 4 · 10 (5+5) · 6 · 2 · 8/0 · 4 · 1/1 · T1 |
| 6 | Scholar | Minion | Full | Clean | W · 5 · 9 (5+4) · 6 · 0 · 0/0 · 5 · 0/0 · T1 | W · 5 · 9 (5+4) · 6 · 0 · 0/0 · 5 · 0/0 · T1 |
| 6 | Scholar | Minion | Full | Imperfect | W · 5 · 12 (6+6) · 7 · 3 · 0/0 · 5 · 0/0 · T1 | W · 5 · 12 (6+6) · 7 · 3 · 0/0 · 5 · 0/0 · T1 |
| 6 | Archaeologist | Minion | Full | Clean | W · 4 · 8 (4+4) · 5 · 0 · 0/0 · 4 · 0/0 · T1 | W · 4 · 8 (4+4) · 5 · 0 · 0/0 · 4 · 0/0 · T1 |
| 6 | Archaeologist | Minion | Full | Imperfect | W · 4 · 10 (5+5) · 6 · 2 · 0/0 · 4 · 0/0 · T1 | W · 4 · 10 (5+5) · 6 · 2 · 0/0 · 4 · 0/0 · T1 |
| 6 | Minister | Minion | Full | Clean | W · 5 · 9 (5+4) · 6 · 3 · 0/0 · 5 · 0/0 · T1 | W · 5 · 9 (5+4) · 6 · 3 · 0/0 · 5 · 0/0 · T1 |
| 6 | Minister | Minion | Full | Imperfect | W · 5 · 12 (6+6) · 7 · 7 · 0/0 · 5 · 0/0 · T1 | W · 5 · 12 (6+6) · 7 · 7 · 0/0 · 5 · 0/0 · T1 |
| 6 | Son | Minion | Full | Clean | W · 5 · 10 (5+5) · 6 · 2 · 0/0 · 5 · 0/0 · T1 | W · 5 · 10 (5+5) · 6 · 2 · 0/0 · 5 · 0/0 · T1 |
| 6 | Son | Minion | Full | Imperfect | W · 4 · 9 (5+4) · 6 · 4 · 0/0 · 4 · 0/0 · T1 | W · 4 · 9 (5+4) · 6 · 4 · 0/0 · 4 · 0/0 · T1 |
| 6 | Warrior | Boss | Full | Clean | W · 21 · 42 (21+21) · 23 · 0 · 64/52 · 0 · 9/8 · G7 | W · 27 · 53 (27+26) · 28 · 0 · 8/0 · 0 · 10/1 · G8 |
| 6 | Warrior | Boss | Full | Imperfect | W · 24 · 61 (31+30) · 32 · 26 · 40/40 · 0 · 6/5 · G9 | W · 27 · 69 (35+34) · 36 · 29 · 8/0 · 0 · 7/1 · G10 |
| 6 | Warrior | Boss | 1 Faith | Clean | W · 21 · 42 (21+21) · 23 · 0 · 56/56 · 0 · 9/7 · G7 | W · 30 · 59 (30+29) · 31 · 0 · 0/0 · 0 · 12/0 · G9 |
| 6 | Warrior | Boss | 1 Faith | Imperfect | W · 24 · 61 (31+30) · 32 · 26 · 40/44 · 0 · 7/5 · G9 | L · 27 · 72 (36+36) · 37 · 32 · 0/0 · 0 · 7/0 · G11 |
| 6 | Scholar | Boss | Full | Clean | W · 25 · 49 (25+24) · 26 · 0 · 0/0 · 0 · 0/0 · G8 | W · 25 · 49 (25+24) · 26 · 0 · 0/0 · 0 · 0/0 · G8 |
| 6 | Scholar | Boss | Full | Imperfect | L · 15 · 39 (19+20) · 21 · 20 · 0/0 · 0 · 0/0 · G7 | L · 15 · 39 (19+20) · 21 · 20 · 0/0 · 0 · 0/0 · G7 |
| 6 | Scholar | Boss | 1 Faith | Clean | W · 26 · 52 (26+26) · 27 · 0 · 0/22 · 0 · 0/0 · G8 | W · 31 · 62 (31+31) · 32 · 0 · 0/0 · 0 · 0/0 · G9 |
| 6 | Scholar | Boss | 1 Faith | Imperfect | L · 15 · 39 (19+20) · 21 · 20 · 0/22 · 0 · 0/0 · G7 | L · 15 · 39 (19+20) · 21 · 20 · 0/0 · 0 · 0/0 · G7 |
| 6 | Archaeologist | Boss | Full | Clean | W · 26 · 52 (26+26) · 27 · 6 · 0/0 · 0 · 0/0 · G8 | W · 26 · 52 (26+26) · 27 · 6 · 0/0 · 0 · 0/0 · G8 |
| 6 | Archaeologist | Boss | Full | Imperfect | L · 18 · 48 (24+24) · 25 · 27 · 0/0 · 0 · 0/0 · G8 | L · 18 · 48 (24+24) · 25 · 27 · 0/0 · 0 · 0/0 · G8 |
| 6 | Archaeologist | Boss | 1 Faith | Clean | W · 27 · 53 (27+26) · 28 · 6 · 0/17 · 0 · 0/0 · G8 | W · 30 · 59 (30+29) · 31 · 7 · 0/0 · 0 · 0/0 · G9 |
| 6 | Archaeologist | Boss | 1 Faith | Imperfect | L · 18 · 48 (24+24) · 25 · 27 · 0/17 · 0 · 0/0 · G8 | L · 18 · 48 (24+24) · 25 · 27 · 0/0 · 0 · 0/0 · G8 |
| 6 | Minister | Boss | Full | Clean | W · 25 · 49 (25+24) · 26 · 9 · 0/0 · 0 · 0/0 · G8 | W · 25 · 49 (25+24) · 26 · 9 · 0/0 · 0 · 0/0 · G8 |
| 6 | Minister | Boss | Full | Imperfect | L · 9 · 23 (11+12) · 13 · 16 · 0/0 · 0 · 0/0 · G6 | L · 9 · 23 (11+12) · 13 · 16 · 0/0 · 0 · 0/0 · G6 |
| 6 | Minister | Boss | 1 Faith | Clean | W · 26 · 52 (26+26) · 27 · 9 · 0/27 · 0 · 0/0 · G8 | W · 31 · 62 (31+31) · 32 · 9 · 0/0 · 0 · 0/0 · G9 |
| 6 | Minister | Boss | 1 Faith | Imperfect | L · 9 · 23 (11+12) · 13 · 16 · 0/27 · 0 · 0/0 · G6 | L · 9 · 23 (11+12) · 13 · 16 · 0/0 · 0 · 0/0 · G6 |
| 6 | Son | Boss | Full | Clean | W · 26 · 52 (26+26) · 27 · 6 · 0/0 · 0 · 0/0 · G8 | W · 26 · 52 (26+26) · 27 · 6 · 0/0 · 0 · 0/0 · G8 |
| 6 | Son | Boss | Full | Imperfect | L · 15 · 39 (19+20) · 21 · 22 · 0/0 · 0 · 0/0 · G7 | L · 15 · 39 (19+20) · 21 · 22 · 0/0 · 0 · 0/0 · G7 |
| 6 | Son | Boss | 1 Faith | Clean | W · 27 · 53 (27+26) · 28 · 6 · 0/15 · 0 · 0/0 · G8 | W · 30 · 59 (30+29) · 31 · 7 · 0/0 · 0 · 0/0 · G9 |
| 6 | Son | Boss | 1 Faith | Imperfect | L · 15 · 39 (19+20) · 21 · 22 · 0/15 · 0 · 0/0 · G7 | L · 15 · 39 (19+20) · 21 · 22 · 0/0 · 0 · 0/0 · G7 |

</details>

**Paid policy.** Same two native bosses and answer policy. On odd-numbered hero questions, attempt Sword of Truth, Call Fire Down, Expose Weakness, Minister slot 2 (Rebuke Darkness) or Team Up by class, if the existing action state and affordability permit; otherwise use the ordinary attack. This uses the existing commitment/resolution paths. It does not model an optimal healing, item or stance strategy. Hero hits in this subsection include landed technique attacks.

<details>
<summary>Paid comparison · 40 pairs</summary>

| Level | Class | Rank | Start | Answers | T | B |
|---:|---|---|---|---|---|---|
| 5 | Warrior | Boss | Full | Clean | W · 8 · 15 (8+7) · 9 · 0 · 8/8 · 0 · 0/0 · F3 H4 | W · 9 · 18 (9+9) · 10 · 0 · 10/0 · 0 · 0/0 · F4 H5 |
| 5 | Warrior | Boss | Full | Imperfect | W · 7 · 17 (9+8) · 10 · 11 · 10/10 · 0 · 0/0 · F4 H4 | W · 7 · 17 (9+8) · 10 · 11 · 10/0 · 0 · 0/0 · F4 H4 |
| 5 | Warrior | Boss | 1 Faith | Clean | W · 9 · 18 (9+9) · 10 · 0 · 8/19 · 0 · 0/0 · F4 H5 | W · 19 · 38 (19+19) · 20 · 0 · 0/0 · 0 · 0/0 · F7 H6 |
| 5 | Warrior | Boss | 1 Faith | Imperfect | W · 9 · 22 (11+11) · 12 · 11 · 10/21 · 0 · 0/0 · F5 H5 | W · 21 · 53 (27+26) · 28 · 23 · 0/0 · 0 · 0/0 · F10 H7 |
| 5 | Scholar | Boss | Full | Clean | W · 7 · 9 (7+2) · 8 · 0 · 32/21 · 0 · 0/0 · F1 H1 | W · 13 · 23 (13+10) · 14 · 0 · 16/0 · 0 · 0/0 · F4 H6 |
| 5 | Scholar | Boss | Full | Imperfect | W · 9 · 16 (11+5) · 12 · 6 · 40/27 · 0 · 0/0 · F4 H1 | L · 14 · 34 (18+16) · 19 · 18 · 16/0 · 0 · 0/0 · F7 H6 |
| 5 | Scholar | Boss | 1 Faith | Clean | W · 12 · 19 (12+7) · 13 · 0 · 24/36 · 0 · 0/0 · F4 H3 | W · 19 · 38 (19+19) · 20 · 0 · 0/0 · 0 · 0/0 · F7 H6 |
| 5 | Scholar | Boss | 1 Faith | Imperfect | W · 12 · 22 (15+7) · 16 · 6 · 32/36 · 0 · 0/0 · F4 H3 | L · 12 · 31 (15+16) · 17 · 18 · 0/0 · 0 · 0/0 · F7 H5 |
| 5 | Archaeologist | Boss | Full | Clean | W · 9 · 18 (9+9) · 10 · 0 · 15/15 · 0 · 0/0 · F4 H5 | W · 9 · 18 (9+9) · 10 · 0 · 15/0 · 0 · 0/0 · F4 H5 |
| 5 | Archaeologist | Boss | Full | Imperfect | W · 8 · 20 (10+10) · 11 · 11 · 15/15 · 0 · 0/0 · F4 H5 | W · 10 · 25 (13+12) · 14 · 17 · 15/0 · 0 · 0/0 · F6 H5 |
| 5 | Archaeologist | Boss | 1 Faith | Clean | W · 11 · 22 (11+11) · 12 · 0 · 15/30 · 0 · 0/0 · F5 H5 | W · 19 · 38 (19+19) · 20 · 0 · 0/0 · 0 · 0/0 · F7 H6 |
| 5 | Archaeologist | Boss | 1 Faith | Imperfect | W · 10 · 25 (13+12) · 14 · 17 · 18/30 · 0 · 0/0 · F6 H5 | W · 21 · 53 (27+26) · 28 · 23 · 0/0 · 0 · 0/0 · F10 H7 |
| 5 | Minister | Boss | Full | Clean | W · 9 · 18 (9+9) · 10 · 0 · 15/15 · 0 · 0/0 · F4 H5 | W · 9 · 18 (9+9) · 10 · 0 · 15/0 · 0 · 0/0 · F4 H5 |
| 5 | Minister | Boss | Full | Imperfect | W · 8 · 20 (10+10) · 11 · 11 · 15/15 · 0 · 0/0 · F4 H5 | W · 9 · 22 (11+11) · 12 · 11 · 18/0 · 0 · 0/0 · F5 H5 |
| 5 | Minister | Boss | 1 Faith | Clean | W · 11 · 22 (11+11) · 12 · 0 · 15/33 · 0 · 0/0 · F5 H5 | W · 19 · 38 (19+19) · 20 · 0 · 0/0 · 0 · 0/0 · F7 H6 |
| 5 | Minister | Boss | 1 Faith | Imperfect | L · 9 · 24 (12+12) · 13 · 15 · 15/27 · 0 · 0/0 · F6 H5 | L · 9 · 24 (12+12) · 13 · 15 · 0/0 · 0 · 0/0 · F6 H5 |
| 5 | Son | Boss | Full | Clean | W · 11 · 22 (11+11) · 12 · 0 · 24/23 · 0 · 0/0 · F3 H6 | W · 13 · 26 (13+13) · 14 · 0 · 12/0 · 0 · 0/0 · F4 H6 |
| 5 | Son | Boss | Full | Imperfect | W · 10 · 26 (13+13) · 14 · 19 · 28/26 · 0 · 0/0 · F6 H5 | L · 12 · 31 (15+16) · 17 · 20 · 12/0 · 0 · 0/0 · F7 H5 |
| 5 | Son | Boss | 1 Faith | Clean | W · 11 · 22 (11+11) · 12 · 0 · 20/31 · 0 · 0/0 · F3 H6 | W · 18 · 35 (18+17) · 19 · 0 · 0/0 · 0 · 0/0 · F5 H7 |
| 5 | Son | Boss | 1 Faith | Imperfect | W · 10 · 26 (13+13) · 14 · 19 · 24/30 · 0 · 0/0 · F6 H5 | L · 12 · 31 (15+16) · 17 · 20 · 0/0 · 0 · 0/0 · F7 H5 |
| 6 | Warrior | Boss | Full | Clean | W · 11 · 22 (11+11) · 13 · 0 · 42/29 · 0 · 4/4 · G5 | W · 25 · 49 (25+24) · 26 · 0 · 12/0 · 0 · 10/1 · G8 |
| 6 | Warrior | Boss | Full | Imperfect | W · 12 · 29 (15+14) · 16 · 13 · 32/32 · 0 · 4/2 · G6 | W · 24 · 61 (31+30) · 32 · 26 · 12/0 · 0 · 6/1 · G9 |
| 6 | Warrior | Boss | 1 Faith | Clean | W · 11 · 22 (11+11) · 13 · 0 · 34/33 · 0 · 4/3 · G5 | W · 30 · 59 (30+29) · 31 · 0 · 0/0 · 0 · 12/0 · G9 |
| 6 | Warrior | Boss | 1 Faith | Imperfect | W · 12 · 29 (15+14) · 16 · 13 · 30/34 · 0 · 5/2 · G6 | L · 27 · 72 (36+36) · 37 · 32 · 0/0 · 0 · 7/0 · G11 |
| 6 | Scholar | Boss | Full | Clean | W · 15 · 19 (15+4) · 16 · 0 · 64/45 · 0 · 0/0 · G4 | W · 25 · 48 (25+23) · 26 · 0 · 16/0 · 0 · 0/0 · G8 |
| 6 | Scholar | Boss | Full | Imperfect | W · 15 · 26 (19+7) · 20 · 6 · 64/45 · 0 · 0/0 · G7 | L · 20 · 50 (26+24) · 27 · 20 · 16/0 · 0 · 0/0 · G9 |
| 6 | Scholar | Boss | 1 Faith | Clean | W · 21 · 27 (21+6) · 22 · 0 · 56/63 · 0 · 0/0 · G5 | W · 31 · 62 (31+31) · 32 · 0 · 0/0 · 0 · 0/0 · G9 |
| 6 | Scholar | Boss | 1 Faith | Imperfect | W · 20 · 36 (26+10) · 27 · 9 · 48/60 · 0 · 0/0 · G8 | L · 15 · 39 (19+20) · 21 · 20 · 0/0 · 0 · 0/0 · G7 |
| 6 | Archaeologist | Boss | Full | Clean | W · 17 · 34 (17+17) · 18 · 5 · 27/27 · 0 · 0/0 · G7 | W · 22 · 44 (22+22) · 23 · 6 · 18/0 · 0 · 0/0 · G8 |
| 6 | Archaeologist | Boss | Full | Imperfect | W · 15 · 37 (19+18) · 20 · 20 · 30/30 · 0 · 0/0 · G7 | L · 18 · 48 (24+24) · 25 · 27 · 18/0 · 0 · 0/0 · G8 |
| 6 | Archaeologist | Boss | 1 Faith | Clean | W · 17 · 34 (17+17) · 18 · 5 · 24/41 · 0 · 0/0 · G7 | W · 30 · 59 (30+29) · 31 · 7 · 0/0 · 0 · 0/0 · G9 |
| 6 | Archaeologist | Boss | 1 Faith | Imperfect | W · 16 · 41 (21+20) · 22 · 24 · 30/47 · 0 · 0/0 · G7 | L · 18 · 48 (24+24) · 25 · 27 · 0/0 · 0 · 0/0 · G8 |
| 6 | Minister | Boss | Full | Clean | W · 15 · 30 (15+15) · 16 · 9 · 24/24 · 0 · 0/0 · G6 | W · 15 · 30 (15+15) · 16 · 9 · 24/0 · 0 · 0/0 · G6 |
| 6 | Minister | Boss | Full | Imperfect | L · 9 · 23 (11+12) · 13 · 16 · 18/18 · 0 · 0/0 · G6 | L · 9 · 23 (11+12) · 13 · 16 · 18/0 · 0 · 0/0 · G6 |
| 6 | Minister | Boss | 1 Faith | Clean | W · 17 · 34 (17+17) · 18 · 9 · 24/51 · 0 · 0/0 · G7 | W · 31 · 62 (31+31) · 32 · 9 · 0/0 · 0 · 0/0 · G9 |
| 6 | Minister | Boss | 1 Faith | Imperfect | L · 9 · 23 (11+12) · 13 · 16 · 15/27 · 0 · 0/0 · G6 | L · 9 · 23 (11+12) · 13 · 16 · 0/0 · 0 · 0/0 · G6 |
| 6 | Son | Boss | Full | Clean | W · 17 · 34 (17+17) · 18 · 5 · 36/35 · 0 · 0/0 · G7 | W · 24 · 48 (24+24) · 25 · 6 · 16/0 · 0 · 0/0 · G8 |
| 6 | Son | Boss | Full | Imperfect | W · 15 · 37 (19+18) · 20 · 20 · 40/39 · 0 · 0/0 · G7 | L · 15 · 39 (19+20) · 21 · 22 · 16/0 · 0 · 0/0 · G7 |
| 6 | Son | Boss | 1 Faith | Clean | W · 18 · 36 (18+18) · 19 · 5 · 32/47 · 0 · 0/0 · G7 | W · 30 · 59 (30+29) · 31 · 7 · 0/0 · 0 · 0/0 · G9 |
| 6 | Son | Boss | 1 Faith | Imperfect | L · 15 · 39 (19+20) · 21 · 22 · 36/45 · 0 · 0/0 · G7 | L · 15 · 39 (19+20) · 21 · 22 · 0/0 · 0 · 0/0 · G7 |

</details>

## Verification and first tuning decisions

Unity 6000.3.30f1 ran on a separate verification copy. `TabletopCombatQA.Run` passed hit/guard, exact-margin preview/resolution, single Soak, wrong and expired answers, paid techniques and follow-ups, both Faith modes, legacy damage, Jabbok and crossing checks. The existing Construct Play Mode impact/review smoke check reported **TABLETOP LIVE PASS**. The two Play Mode measurement batches resolved **344 wins / 76 losses** for the primary matrix and **62 wins / 18 losses** for the paid matrix. The population and graph probes ran against 600 seeded board starts and 1,200 routes respectively. An editor SearchDatabase indexing exception appeared at Play Mode startup; the checks subsequently completed and wrote their results. One exploratory harness initially required an explicit free-attack commitment on every hero action. I corrected it to follow the Construct's existing AttackQuestion branch and reran the complete matrix. No campaign save or gameplay file was edited. Board-score estimates are not campaign gameplay replays.

1. **First Construct A/B: Genesis Warrior HP 12 → 18, keeping Guard 1.** Three ordinary Medium crits currently end the fight. At the observed 4 damage per crit, 18 HP takes five. Compare Easy as well: it would take nine 2-damage hits. Leave lighter enemies, especially the 7-HP Rope Cutter, as a separate test before adopting a global change.
2. **Test the native Captors at 28 HP versus 34.** All five level-4 clean runs needed 14 primary hits against a target of 9–11. A 28-HP trial should move a similar damage sequence toward 11–12. Keep the native 22-HP lieutenant baseline: its 8–9 hits already fit.
3. **Test Joseph boss Soak 0 versus 1 at native level 9 against cap-6 heroes before increasing boss HP.** Clean basic runs took 21–26 hits there. Normal hits with a plain 2-damage weapon lose half their damage to 1 Soak. Compare fresh/low Faith, Minister Healing Prayer, basic/paid and actual elapsed minutes before touching the boss's Fear budget. Treat this as a boss-specific sensitivity test.
4. **Keep the 42,000 Gift and 56,000 mastery thresholds for now.** Record score on entry, at boss contact and on exit, with separate totals for answer points, first kills, objectives and repeat visits. The middle itinerary and favorable skip itinerary reach the Gift several boards apart. Test an alternate XP ledger with one payout per distinct foe and a fixed chapter-clear award before setting a new level-15 ladder.
5. **Next playtest:** run multiple RNG seeds, carry real HP/Faith between encounters, test a player who answers Medium reliably but cannot sustain Very Hard, and include actual inn visits, patrol waves and optional Jabbok/idol encounters. Compare a new Son at 1 maximum Faith with a returning Son carrying +3 permanent capacity. The single-seed matrix isolates interactions; it cannot establish player win rates.
