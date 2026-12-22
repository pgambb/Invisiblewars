# Daniel Genesis playtest - 22 December 2026

Source: `CampaignCombat-20261222-134919-f8f9e43dd12a4bbb8ce7ede64da8e0e2.tsv` in the player PlaytestLogs directory, read only. Recorded combat ran approximately 07:49-08:42 Central. This is the existing Windows player, not the unbuilt Provoking Roar work. No saves or settings were changed.

## Result

Genesis cleared at level 3: 13 HP, 2 Faith and 6 armor HP at boss defeat. Entered the boss with 20 HP, 8 Faith and 10 armor HP. The log then records entry into the next board. There were 13 regular two-enemy formations, the optional Spirit of the Grove, and the Fallen Angel.

| Segment | Combat answers | Correct | Hero HP lost in logged combat |
|---|---:|---:|---:|
| Regular formations | 53 | 51 (96.2%) | 11 |
| Spirit of the Grove | 15 | 14 (93.3%) | 3 |
| Fallen Angel | 11 | 8 (72.7%) | 7 |
| Total | 79 | 73 (92.4%) | 21 |

Difficulty profile: Hard 66/68, Very Hard 6/10, Medium 1/1. The inn had four additional questions with two correct; those are excluded from combat accuracy. Lowest recorded combat HP was 7 during a level-1 Future Thug/Warrior formation. Later level gains and recovery make raw start/end HP unsuitable for measuring damage.

## Interpretation

The regular route was comfortable for this high-accuracy player, with a real early pressure point: one formation removed 6 HP, dropping Daniel from 13 to 7. The boss remained punishing on a failed defense: one wrong Very Hard block cost 5 of the 7 HP lost there. The successful defenses lost 1, 1 and 0 HP. This supports keeping failure consequences meaningful without treating this single successful run as evidence for a blanket difficulty increase.

Companions mattered. Logged independent Shield Bash and Sword Strike damage totaled 48 HP across regular formations, 3 against the Grove Spirit, and 7 of the boss's 24 HP (29.2%). These are actual logged HP losses, not theoretical damage. Team Up's combined attack damage is separate. Formation selections included six Flurries and four Team Ups; Triple Team Up was not exercised because Daniel finished at level 3. Boss action logging calls offensive moves `None`, so the log cannot reliably separate individual boss skills without additional telemetry.

The Grove Spirit took 15 questions despite 14 correct answers, versus 11 questions for the boss. Spirit resistance and multiple low-damage attacks are worth reviewing for pacing before altering costs. World Fear rose as high as 41 at boss contact. One failed boss offense explicitly triggered Gather Dread for 4 World Fear. There were no stun labels in this run's answer reports; this is not evidence that current stun tuning is correct. Forced volley tests and this existing player cannot measure the new Provoking Roar's natural frequency.

## Confirmed presentation defect

The final Grove answer says the hero hit for 1 HP, followed by Shamar's Shield Bash for 1 HP and Fallen. The spirit had 2 HP before that answer. Shamar's attack was the valid killing blow, but the old presentation used final resolved HP to play the death before the companion animation. Local source now defers final enemy defeat until resolved companion playback finishes. A separate rule regression checks that companions do not attack when the hero already kills the final enemy.

The legacy chapter Team Up and Triple Team Up used the old staff ally. Both now load Azriel's current tactical sword frames. Team playback also hides the corresponding stationary companion to prevent a duplicate model. Daniel's kick and punch continue to use his equipped brawler clips. These are source changes, not changes to the running playtest package.

## Next balance work

Keep costs unchanged pending the planned Daniel/Mari comparison using the same Priority 1 answer profiles, plus the observed accuracy profile as a separate sensitivity case. Review the long Grove encounter and companion critical-hit frequency. Complete Provoking Roar presentation and gameplay verification before World Idol battle tint/music. Scripture visibility remains a recorded required UI fix.
