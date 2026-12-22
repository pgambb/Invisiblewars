# Construct balance trials at 8cf15c6

The strongest first change to playtest is **Joseph boss Soak 1 → 0**. Across the same 60 basic-attack trials per version, wins rose from 31 to 42. For Genesis, 16 HP is the better compromise between Easy and Medium players. On the three-fight route, the hybrid Faith reward preserved considerably less class activity than ordinary Tabletop. None of these values has been applied to the campaign.

Baseline: [progression audit](Progression_Audit_8cf15c6.md). The [per-fight observations](../Construct_Balance_Trials.tsv) include losses, question counts, and damage split by source. Three matched RNG seeds (34–36) measure sensitivity; their win fractions are not population forecasts.

## Encounter length

All five classes used basic weapons for the first comparisons. Level 1 had starter gear; Captors and lieutenant tests used native levels 4 and 5 respectively and +1 weapon/armor. All answers were correct. Easy-mostly selects Medium every fifth attack; reliable Medium selects it every time. Defenses use the highest available tier. Captors/lieutenant attacks select at least Medium and enough Strike to reach Guard when possible. Within each variant pair, only enemy maximum and initial HP changed. Independent medians below include attack and defense prompts, so their medians need not add to the median total.

| Enemy / HP | Attack choice | Wins | Questions | Attack | Defense | Landed | Crits | Crit HP | Noncrit HP |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Genesis Warrior 12 | Easy-mostly | 15/15 | 9 | 5 | 4 | 5 | 1 | 4 | 8 |
| Genesis Warrior 12 | Medium | 15/15 | 6 | 3 | 3 | 3 | 3 | 12 | 0 |
| Genesis Warrior 16 | Easy-mostly | 15/15 | 14 | 7 | 7 | 7 | 1 | 4 | 12 |
| Genesis Warrior 16 | Medium | 15/15 | 8 | 4 | 4 | 4 | 4 | 16 | 0 |
| Genesis Warrior 18 | Easy-mostly | 15/15 | 15 | 8 | 7 | 8 | 1 | 4 | 14 |
| Genesis Warrior 18 | Medium | 15/15 | 9 | 5 | 4 | 5 | 5 | 18 | 0 |
| Rope Cutter 7 | Easy-mostly | 15/15 | 8 | 4 | 4 | 4 | 0 | 0 | 7 |
| Rope Cutter 7 | Medium | 15/15 | 3 | 2 | 1 | 2 | 2 | 7 | 0 |
| Twin Captors 34 | Guard-aware | 15/15 | 27 | 14 | 13 | 14 | 0 | 0 | 34 |
| Twin Captors 28 | Guard-aware | 15/15 | 24 | 12 | 12 | 12 | 0 | 0 | 28 |
| Wilderness lieutenant 22 | Guard-aware | 15/15 | 18 | 9 | 9 | 9 | 0 | 0 | 22 |

**Trade-offs.** At 16 HP a reliable Medium player takes four landed hits and an Easy-mostly player takes seven. At 18 HP Medium reaches the five-hit minion target, but Easy-mostly takes eight. Keep Rope Cutter short. At 28 HP the Captors save three questions versus 34 HP, but still take twelve landed hits, above the 9–11 sub-boss target. The lieutenant takes nine. Try 28 before changing Guard or the shared crit threshold.

## Joseph boss

Native level-9 Grief Bearer versus level-6 heroes with +1 weapon and armor. Each comparison uses the same setup and random stream by seed, fight, side and question ordinal. Full means the class base cap, low means 1 Faith. Imperfect misses every fourth attack and every fourth defense independently. Attacks and defenses request Very Hard when legal. Basic declines paid follow-ups. Class policy uses legal paid actions when useful and affordable. Each cell pools five classes × three seeds. Medians include defeated heroes, so a short loss does not demonstrate a quick kill.

| Policy | Sequence | Start | Soak 1: wins · Q · landed · paid HP · follow-up HP | Soak 0: same measures |
| --- | --- | --- | --- | --- |
| Basic | Clean | Full | 15/15 · 53 · 27 · 0 · 0 | 15/15 · 33 · 17 · 0 · 0 |
| Basic | Clean | 1 Faith | 15/15 · 54 · 27 · 0 · 0 | 15/15 · 33 · 17 · 0 · 0 |
| Basic | Imperfect | Full | 1/15 · 39 · 15 · 0 · 0 | 6/15 · 39 · 15 · 0 · 0 |
| Basic | Imperfect | 1 Faith | 0/15 · 39 · 15 · 0 · 0 | 6/15 · 39 · 15 · 0 · 0 |
| Class policy | Clean | Full | 15/15 · 22 · 11 · 30 · 0 | 15/15 · 16 · 9 · 33 · 0 |
| Class policy | Clean | 1 Faith | 15/15 · 25 · 13 · 28 · 0 | 15/15 · 20 · 10 · 27 · 0 |
| Class policy | Imperfect | Full | 13/15 · 29 · 12 · 28 · 0 | 15/15 · 21 · 9 · 29 · 0 |
| Class policy | Imperfect | 1 Faith | 9/15 · 37 · 15 · 17 · 0 | 14/15 · 28 · 11 · 22 · 0 |

No Joseph trial reached the ordinary critical margin. Soak therefore chiefly changes the value of ordinary noncritical hits here. Paid HP is actual enemy HP removed by the entire paid primary, including its weapon component; it is not incremental damage over basic. Ally strikes and paid follow-ups have their own columns. Actual HP caps the final blow.

| Hero | Soak | Wins / 12 | Median Q | Median hits | Paid primary HP Σ | Follow-up HP Σ | Fire HP Σ¹ | Ally HP Σ | Healing Prayer HP Σ |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| FutureWarrior | 1 | 12/12 | 20 | 9 | 391 | 62 | 0 | 0 | 0 |
| FutureWarrior | 0 | 12/12 | 14.5 | 7 | 402 | 52 | 0 | 0 | 0 |
| BibleScholar | 1 | 8/12 | 38.5 | 21 | 323 | 0 | 188 | 0 | 0 |
| BibleScholar | 0 | 12/12 | 24 | 13.5 | 335 | 0 | 184 | 0 | 0 |
| Archaeologist | 1 | 12/12 | 26 | 12 | 453 | 0 | 0 | 0 | 0 |
| Archaeologist | 0 | 12/12 | 20.5 | 9 | 442 | 0 | 0 | 0 | 0 |
| Minister | 1 | 8/12 | 40 | 20 | 279 | 0 | 0 | 0 | 136 |
| Minister | 0 | 11/12 | 30.5 | 13.5 | 283 | 0 | 0 | 0 | 92 |
| ProdigalSon | 1 | 12/12 | 24.5 | 11 | 177 | 0 | 0 | 182 | 0 |
| ProdigalSon | 0 | 12/12 | 19 | 8 | 169 | 0 | 0 | 151 | 0 |

¹ Call Fire Down is included in paid primary HP. Minister matched control used Rebuke Darkness on odd attacks when affordable and basic otherwise. With Soak 1, healing and Rebuke both won 8/12; median duration was 40 versus 32 questions. With Soak 0, healing won 11/12 versus 8/12 but took 30.5 versus 24 questions. Healing bought survival at an appreciable time cost. A human test should time both strategies, especially at low starting Faith.

## Carry-over and class identity

All level-5 routes run Genesis Warrior → Bowman → Fallen Angel, with +1 gear and the imperfect sequence above. Initial HP and Faith are full. Each surviving hero gets one +2 prayer opportunity after the Warrior and one +4 movement recovery from an existing altar after the Bowman, capped by the base maximum. One Samaritan’s Oil and Wine is available for the route, +3 HP once. Anyone uses it at a stop at half health or lower; the Archaeologist can also use it in an encounter when missing at least 3 HP. Remaining inventory, actual HP and Faith carry into the next fight. No replacement on loss. These are controlled intermissions, not a board playthrough. Board-only gives no answer Faith; hybrid credits at most three actual answer-earned points per encounter. All keep the same technique prices and ordinary critical rule.

| Hero | Reward | Clears | Signature uses Σ | Affordable turns Σ | Unaffordable turns Σ | Faith spent Σ | Answer gain Σ | Board gain Σ | Oils Σ | Median boss entry HP/Faith |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| FutureWarrior | Tabletop | 3/3 | 30 | 43 | 0 | 60 | 54 | 6 | 0 | 28/12 |
| FutureWarrior | Board-only | 3/3 | 27 | 33 | 21 | 54 | 0 | 18 | 0 | 28/10 |
| FutureWarrior | Cap 3 | 3/3 | 30 | 45 | 0 | 60 | 27 | 6 | 0 | 28/12 |
| BibleScholar | Tabletop | 1/3 | 5 | 34 | 45 | 199 | 132 | 18 | 0 | 16/5 |
| BibleScholar | Board-only | 0/3 | 0 | 15 | 56 | 72 | 0 | 18 | 0 | 16/5 |
| BibleScholar | Cap 3 | 0/3 | 0 | 21 | 52 | 99 | 27 | 18 | 0 | 16/5 |
| Archaeologist | Tabletop | 3/3 | 29 | 59 | 0 | 123 | 93 | 12 | 3 | 22/16 |
| Archaeologist | Board-only | 3/3 | 9 | 39 | 48 | 63 | 0 | 18 | 3 | 22/10 |
| Archaeologist | Cap 3 | 3/3 | 18 | 48 | 25 | 90 | 27 | 18 | 3 | 22/16 |
| Minister | Tabletop | 3/3 | 23 | 56 | 14 | 204 | 129 | 18 | 0 | 15/24 |
| Minister | Board-only | 0/3 | 6 | 34 | 28 | 90 | 0 | 18 | 0 | 15/18 |
| Minister | Cap 3 | 2/3 | 9 | 38 | 29 | 117 | 27 | 18 | 0 | 15/24 |
| ProdigalSon | Tabletop | 3/3 | 17 | 38 | 0 | 87 | 72 | 9 | 0 | 20/13 |
| ProdigalSon | Board-only | 3/3 | 9 | 21 | 31 | 57 | 0 | 18 | 0 | 20/12 |
| ProdigalSon | Cap 3 | 3/3 | 12 | 25 | 25 | 69 | 21 | 9 | 0 | 20/13 |

Signature tracked per hero: Sword of Truth, Call Fire Down, Expose Weakness, Healing Prayer and Team Up respectively. Affordable is evaluated on a legal attack opportunity before action selection; an affordable skill can deliberately be passed over. Unaffordable counts attack turns below its cost. These counts include only fights reached; early death reduces the number of further turns. Full route results were 13/15, 6/15 and 8/15 in reward order. Keeping identical prayer and altar opportunities did not equalize actual recovery because capacity and death affect it.

### What each class actually did

**FutureWarrior** — Used Sword of Truth before lethal range and used ordinary parries when allowed. Against native Joseph, 15 accepted Double Strike follow-ups dealt 62 HP. Basic controls declined them.

**BibleScholar** — Used Discernment 110 times across the three route economies and chose Dodge. On native Joseph, Call Fire Down was committed 51 times for 188 HP. Scriptural Rebuke interrupted 0 Fear moves. The tabletop attack cue does not expose the legacy armed-special reaction here. Scripted answers cannot measure whether actual question help improves recall.

**Archaeologist** — Used Guided Survey on alternate ordinary turns (54 route uses), Expose Weakness against higher Guard, and the carried oil when wounded. Expose does not bypass the tabletop Strike check. Surveying an easier prompt does not alter a scripted answer.

**Minister** — Used Healing Prayer when missing at least 3 HP, otherwise tried Rebuke on alternate attacks. Used the free legal tabletop block. Its results measure the generic parry, not the Minister’s unconverted paid Faith shield.

**ProdigalSon** — Activated a ready ally when affordable, otherwise used Team Up, and parried when permitted. At fresh level 1, starting with 1/1 Faith, the three trials produced 4 ally calls, 3 ally damage and 0 shield absorption. Team Up is locked at level 1. The paid shield-bearer defense is not available at the tabletop reaction prompt.

### Working of Miracles

| Hero | Reward | Route clears | Armed leg 1 | Armed leg 2 | Armed boss | Reflected HP Σ | Signature uses Σ | Unaffordable turns Σ |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| FutureWarrior | Tabletop | 3/3 | 3 | 0 | 2 | 0 | 21 | 16 |
| FutureWarrior | Board-only | 3/3 | 3 | 0 | 0 | 0 | 9 | 66 |
| FutureWarrior | Cap 3 | 3/3 | 3 | 0 | 0 | 0 | 18 | 33 |
| ProdigalSon | Tabletop | 3/3 | 3 | 0 | 0 | 0 | 14 | 15 |
| ProdigalSon | Board-only | 1/3 | 3 | 0 | 0 | 0 | 2 | 62 |
| ProdigalSon | Cap 3 | 3/3 | 3 | 0 | 0 | 0 | 6 | 48 |

Working of Miracles is armed through the native Gift action at the first affordable opportunity. Reserving 12 leaves effective max 0 on the Warrior and 1 on the Son. Re-arming in a later encounter needs the Faith again. A zero-damage reflection total on these routes is not proof of a broken Gift: arming it on the short opening fight provides little incoming damage to reflect.

In a separate positive-control fight, the level-5 hero faced the Genesis boss with full Faith. The first two eligible defenses after a hero action were deliberately missed, with other answers correct. These are fresh boss fights, not additional route wins.

| Hero | Gift | Wins | Median Q | End HP | End Faith | Reflected HP Σ |
| --- | --- | --- | --- | --- | --- | --- |
| FutureWarrior | Unarmed | 3/3 | 12 | 22 | 12 | 0 |
| FutureWarrior | Armed | 3/3 | 14 | 28 | 9 | 18 |
| ProdigalSon | Unarmed | 3/3 | 14 | 14 | 13 | 0 |
| ProdigalSon | Armed | 3/3 | 14 | 20 | 9 | 17 |

The Scholar also ran a reserve-first policy: spend on Discernment in ordinary fights only with at least 11 Faith, then prioritize the 8-Faith Call Fire Down whenever affordable at the boss. Same seeds, enemies, supplies, and answer sequence.

| Policy | Economy | Ordinary Discernments Σ | Boss entry Faith | Boss fire casts Σ | Boss fire HP Σ | Boss wins |
| --- | --- | --- | --- | --- | --- | --- |
| Spend early | Tabletop | 30 | 5 | 5 | 19 | 1/3 |
| Spend early | Board-only | 21 | 5 | 0 | 0 | 0/3 |
| Spend early | Cap 3 | 27 | 5 | 0 | 0 | 0/3 |
| Bank for boss | Tabletop | 21 | 14 | 17 | 34 | 2/3 |
| Bank for boss | Board-only | 12 | 14 | 3 | 10 | 0/3 |
| Bank for boss | Cap 3 | 18 | 14 | 6 | 21 | 2/3 |

## Real campaign pacing and shadow XP

Campaign checkpoint files preserve a board-entry baseline for restoration. The available local snapshots yielded the following **actual totals**. They are independent heroes, not five consecutive stops on one route. Neither these snapshots nor the available player logs contained a victory/answer ledger or matched boss-contact and exit totals. The Construct starts isolated fights; it cannot reconstruct those histories.

| Saved board-entry baseline | Class | Actual score | Boss contact / exit | Source split / shadow XP |
| --- | --- | --- | --- | --- |
| Genesis | Bible Scholar | 0 | Unrecorded | Unknown |
| Noah | Archaeologist | 9,722 | Unrecorded | Unknown |
| Noah | Minister | 11,148 | Unrecorded | Unknown |
| Moses / Exodus | Future Warrior | 115,258 | Unrecorded | Unknown |
| Wilderness | Prodigal Son | 79,534 | Unrecorded | Unknown |

For the next real playthrough record one row per scoring event: run ID, chapter attempt, milestone, stable spawn or objective ID, score before/after, source (answer, first victory, repeat victory, objective, other), and shadow XP. Take snapshots on entry before player input, on first boss contact before any boss question, and after the chapter reward before the transition. Count a stable spawn only once per run/chapter, including after reload. Newly respawned farmable enemies need a shared repeat key. Preserve separate optional objective IDs. Reconcile each milestone’s source deltas against the displayed score.

**Worked estimate**, using the previous audit’s legacy Hard-answer assumption (3 damage, +350 per correct answer, no bonus actions). This is the same three enemy types as the route fixture, not an observed Genesis itinerary. Example shadow weights are +100 per first ordinary victory and +600 for the first chapter clear, paid once with no separate boss kill award. They illustrate accounting only; XP and current score have different units.

| Milestone | Answer score Σ | Finite kill score Σ | Other / repeats | Current score Σ | Shadow XP Σ |
| --- | --- | --- | --- | --- | --- |
| Entry | 0 | 0 | 0 | 0 | 0 |
| Boss contact after two 12-HP foes | 2800 | 150 | 0 | 2950 | 200 |
| Exit after a 24-HP boss | 5600 | 150 | 0 | 5750 | 800 |

One extra Hard answer changes current score by about 350 here while shadow XP stays fixed. Killing a distinct optional foe still advances the shadow tally. A repeat adds only to the score ledger. Collect real split-by-source traces before adopting weights or changing thresholds.

## Decisions to playtest first

1. **Encounter stats — Genesis Warrior 16 HP; keep Rope Cutter at 7.** Medium gets another meaningful exchange, while Easy takes two more hits than the 12-HP control. Test with a real player who sometimes misses Medium.
2. **Encounter stats — Twin Captors 28 HP.** The fight becomes shorter while staying longer than its lieutenant benchmark. Further reductions might hide the duo’s counterplay. Check real elapsed time and how many combo cues a player sees.
3. **Encounter stats — Grief Bearer 0 Soak.** More basic and strategic runs finish, and healing is viable. Paid builds can now finish faster; verify the boss still demonstrates its signature moves. Keep Guard and the 2× critical threshold.
4. **Faith economy — keep normal Tabletop for the next human route test.** It preserves the most opportunities for all five classes. Board-only and cap 3 make saved Faith matter, but several policies run dry during the boss. The reserve-first Scholar control distinguishes rationing from raw damage. Compare time-to-cast and how often question help actually changes an answer before selecting a cap.
5. **Class design — test the missing reaction windows before balancing their costs.** The paid Minister shield, Son shield bearer and Scholar Fear interruption cannot be judged from generic tabletop parry/dodge outcomes. Record enemy move, offered reaction, cost and actual prevented HP on a human run. No numerical change to those abilities follows from this sample.

## Verification and data key

Unity 6000.3.30f1 ran TabletopCombatQA.Run and the Construct Play Mode measurement batches in an isolated verification project. 660 individual battle records are attached, including the alternate Scholar and Miracle controls. Both HP variants set current and maximum HP; the Joseph variant changes only Soak. All resolve through the Construct Tabletop attack/defense path. Retained Strike ≥ 2 × Guard for ordinary landed attacks, existing technique exclusions and single post-damage Soak. Campaign code, balance assets and saves were untouched. These tests measure simulated answers, not human recall or animation timing.

TSV groups 0–2 = Genesis HP 12/16/18; 3 = Rope Cutter; 4–6 = Captors 34/28 and native lieutenant; 7–8 = Joseph Soak 1/0; 9 = route; 10 = fresh Son; 11 = Scholar reserve-first route; 12 = Miracle defense probe. Styles 0/1 mean Easy-mostly/Medium in groups 0–3. Joseph policy 0/1/2 means basic/class/Rebuke control. In other groups the group defines policy. Modes 0/1/2 mean Tabletop/board-only/cap 3. Route legs are zero-based. Flags rough/low mark Joseph imperfect/1-Faith variants; groups 9–11 use their specified imperfect sequence independently. mir is Gift selection, arms counts successful activations. hp0/f0 and hp1/f1 are actual pre/post combat resources. a/d are attack/defense questions; hits counts successful primary Strike checks, crit counts ordinary margin crits, ord/critd/tech/aid/second/reflect are actual HP removed by damage source; ds counts accepted follow-ups. fireHP is a subset of tech. spent is the FaithPaid callback; gain is net Faith change plus reported spending (can include reservation releases in Gift tests). help/interrupt/heal/oil count question assists, successful Fear interruptions, net Healing Prayer HP and oils used in combat; mapgain/mapoil are recovery and supplies at the intervening stop. calls/shield are ally activations/recorded ally absorption; cap is effective maximum immediately after arming (-1 if never armed).
