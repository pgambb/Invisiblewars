# Trial protocol | Third pass

[Review](Review.md) · [Source rulings](Eligibility.md) · [Baseline experiment](../Pass2/Methods.md)

## Scope

Offline design study at Release 98, commit c0674b7b. The harness reads copies of the C# rules and content from Git and local encounter resources, and uses the previous offline engine shim. Selah is the Pass 2 numerical proxy. No production class, art, Unity build, trivia generation, question selection, campaign save or live player instrumentation. Historical counts are aggregate reads of existing contact rows only.

## Reproduction

From the repository root with the original Pass 2 files, Python 3, .NET 9 and Git, use a dedicated scratch folder. The preparation script creates work/psalmist-pass3. Keep those copied sources separate from Unity. Use the original encounter resources. The commands regenerate the study CSVs.

```powershell
python -B planning/Psalmist/Pass3/inventory.py
python -B planning/Psalmist/Pass3/prepare.py
dotnet build work/psalmist-pass3/Test.csproj -c Release
dotnet work/psalmist-pass3/bin/Release/net9.0/Test.dll 512 work/psalmist-pass3/trials.csv
python -B planning/Psalmist/Pass3/summarize.py 512
python -B planning/Psalmist/Pass3/exposure.py
```

Optional --history on exposure.py rebuilds the contact snapshot when the original local December 19–26 log set is available. Aggregate checks protect the frozen snapshot from a changed sample. inventory.py compares the hand-audited matrix keys against both release enums. Coverage checks catch missing identifiers. The interpretation of each resolution path requires source review.

## Pairing and limits

1,010,688 fights, 512 seeds per condition, zero 160-step timeouts. Each seed fixes the encounter, initiative inputs, separate offensive and defensive accuracy draws and equipment. The shared random streams can diverge as actions change. Each profile has the same attack and defense probabilities. Learning uses 80/69/55/40%, regular 95/88/80/65%, expert 99/97/93/86% from Easy to Very Hard. All questions use Hard except the nominated Restoration tier. Responses are synthetic, with uniform timing input. The harness asserts a single Questions increment on every requested answer and zero for automatic phases. Results count both sides. Victory rates use all starts. Median and nearest-rank p90 use actual victory question counts. Ending resources use winners only. A different set of surviving seeds can change means.

| Hero level | Board | Weapon / armor rank | Route fixture |
|---|---|---|---|
| 1–2 | Genesis | 0 / 0 | Two enemies |
| 3 | Genesis | 1 / 1 | Three enemies |
| 4 | Noah | 1 / 1 | Three enemies |
| 5–6 | Abraham | 2 / 1 | Four enemies |
| 7 | Jacob | 1 / 2 | Four enemies |
| 8 | Joseph | 2 / 2 | Four enemies |
| 9 | Moses | 2 / 3 | Level 7 Egyptian Chariot, 26 HP |
| 10 | Wilderness | 3 / 4 | Level 4 Twin Captors, 14 HP each |
| 11–15 | Wilderness stress test | 4 / 4 | Same pair |

Route uses roster draws with the chapter level roll and one level less for additional minions, then the scripted Chariot and coordinated Captor fixtures. Host uses the chapter boss plus two supports from level 3 onward, the leader's authored Fear moves, rank and 80% HP scaling, seeded creature substitutions and actual boss-level formula. One route per level is a sample. A given boss at every test level is a counterfactual comparison. The table is a test schedule. Actual progression varies. Pooled rows weight each level from 4 through 15 equally, so late Wilderness stress tests have substantial weight. Consult individual rows for a particular campaign stop.

All start at full class-specific HP, full corresponding armor and identical absolute Faith within a pair. Faith is min(level + 5, smallest current peer cap), which gives 1 at level 1 and level + 2 thereafter. The two additional Opening rows use Selah's real 6/12 level-one start with 10/10 armor. Worn threshold pairs begin at ceil(half HP) with wear of floor(75% durability). World Fear is held at 23. No chapter-to-chapter carryover, healing economy, supply spending, advanced build optimization, campaign Book modifiers, custom resistances or live difficulty selection. No artificial hostile incapacitation was injected into the trials. The inherited validation method uses isolated synthetic statuses to test the old response only.

- Peers use affordable offered skills in Fire, Cleave, Darkness, Truth, Trap, Flurry, Light, Dodge order, skipping lone-target Cleave and Future Warrior Dodge. Otherwise Attack or Block. Scholar receives Elior and Prodigal attempts calls. This limits conclusions about class ceilings.
- Selah uses Dodge if offered, otherwise Block. Judgment and Refuge renew the chosen song when possible. Switch opens Refuge and tries Judgment from three rounds after song start. Otherwise use Resonance or a five-note Finale when the remaining group is in finishing range. The proxy uses the generic tactical attack for Resonance. Future integration must explicitly flag its ranged status. No complete sixth-class skill tree is simulated.
- Restoration comparisons prioritize a wounded cast for 4 Faith with three intervening cooldown rounds, then Judgment. Heal from summed HP loss through Hit with area cover disabled, wards respected and overkill removed. Use one ceiling, one conditional bonus and both caps. The harness asserts zero damage, tier examples, missing-health and maximum-health limits. The summary checks exact equality of every Easy and Medium pair.
- Emergency experiments use the separate stone random stream and the first surviving hit crossing. Damage is immediate. Shield absorption counts only barrier points actually spent after Refuge and before armor. A fallen source cannot transfer its bonus. This variant never applies a disable. The study assumes no song requirement and permits protection against the remaining attackers of the same phase through the next enemy phase. No concurrent real disable exists to test overlap with the new event. The summary checks identical first crossings, direct lethal skips and pre-crossing song state in each pair, at most one activation, and equal measured outcomes in pairs without activation.
- In threshold.csv, cross counts first surviving crossings, lethal_skip counts deaths crossing directly before any valid opportunity, song_up counts surviving crossings with active song time, procs counts successful rolls, bonus_per_fight counts realized source bonus and saved_wins/lost_wins compare paired outcomes. In restoration.csv both members carry the same pair comparison counts. Never sum the two versions together.
- The twelve-fight illustration sums independent per-fixture proc rates and multiplies the complementary rates for zero appearances. Replacing proc with surviving crossing gives the no-opportunity estimate. A continuous campaign would require a model of healing, encounter counts, retries, changing equipment and leveling. This illustration answers how visibility varies with play style in the stated sample.
