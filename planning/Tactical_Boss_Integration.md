# Tactical boss and companion feedback follow-up

Local follow-up to release 78, prompted by Peter's Prodigal Son playtest on 23 December 2026.

## Defeat and companion feedback

The recent combat log included a Flurry cover event that defeated the protector. A targeted presentation fixture reproduced a zero-HP protector still visible before the UI refresh (`work/flurry-cover-reproduction.log`). Flurry now plays that protector's existing fall frames and removes its image, shadow, health plate and ward. The regression checks the state before a UI refresh can hide the defect. Normal and reduced motion are covered. Generic defeat playback also uses event HP rather than looking for the English word "Fallen".

Companion misses now have explicit result text in the retained special-encounter renderer. Standard tactical playback already supplies result text, and its boss integration is checked visually. Resolved AOE stun state is withheld from persistent status visuals until the wave's impact beat, in both tactical and legacy companion paths. This changes presentation timing, not the underlying damage or stun rolls.

## Boss integration and initial tuning

Standard chapter bosses enter the shared tactical formation and skill UI, including Flurry of Blows. The initial formation has three enemies: the chapter boss, a Warrior lieutenant guardian and a False Prophet mender. The mender is either a minion or a second lieutenant, selected with an equal-probability deterministic draw from the encounter seed. Reloading retains the same combination. Both use the existing rank-specific HP, Guard, Fear and loadout rules. The boss begins at 80% of its previous encounter HP, rounded to the nearest integer; supports use the hero's level and existing three-enemy health scaling. These are preliminary playtest values, not a validated difficulty target.

An independent enemy card carries the campaign boss's chapter, rank, hero-level matchup, assigned Fear loadout, poison immunity and existing armor exception into tactical planning. Joseph's unarmored rule was caught by the integration fixture and retained. Boss names, chapter art, boss music, supplies and the existing chapter-ending handoff are retained. Boss encounters now use tactical initiative, attack budgets and rank-three planning; this is a combat-system and balance change, not a promise that the former solo encounter's timing is unchanged.

The guard and healer prioritize protecting a living boss, while an active taunter retains first priority. Killing the boss alone must not end the encounter while supports remain. Supports belong to this encounter and do not consume separate map tokens. Special encounters such as the Grove, idol bearer and angel trial retain their dedicated paths. Legacy renderer fixtures explicitly select that path rather than assuming ordinary bosses still use it.

## Verification

- `work/flurry-cover-fixed.log`: full 13-scenario Flurry graphics suite, including lethal cover in normal/reduced motion, split targets, misses, ordinary defeat, large boss and unchanged HP/Faith/question results.
- `work/campaign-boss-final.log`: all seven chapter routes retain their configured boss stats/loadouts, expose Flurry, and reach the chapter completion UI with a forced victory fixture. Companion Miss text and AOE impact ordering pass.
- `work/campaign-boss-victory-final.log`: follow-up exercising actual boss-first and final-support victory resolution using staged low HP, plus legacy companion miss and AOE timing passed for all seven chapters.
- Graphics are under `work/balance-v2/visual-review/`: `CampaignBoss.mp4`, `boss-Genesis-1280.png`, `boss-companion-miss-1280.png`, and `boss-wave-contact-1280.png`.

These fixtures do not establish live boss difficulty, win rates or resource consumption. Gameplay balance review remains necessary. Changes are local and are not included in release 78.
`work/boss-support-roar-regression.log` passed the coordinated support/taunt checks and companion/save regressions after retaining active-taunter priority ahead of boss protection. The seven-chapter victory run passed actual staged-HP boss-first and final-support resolution, and the legacy Miss/AOE checks. Visual captures of lethal cover, boss commands, Miss feedback, stun contact and chapter completion were inspected.
`work/boss-support-ranks.log` passed 224 formations across all seven chapters after the support-rank revision: 112 lieutenant/minion and 112 two-lieutenant combinations in the sampled seeds. Repeated seeds matched, formation caps accepted both combinations, and the guardian received actual lieutenant Guard/Fear stats. This is rank/configuration verification, not a win-rate balance estimate.

## Campaign combat follow-up — 25 December 2026

Campaign encounters now enter through the tactical formation stage. The Idol Bearer stays a solo lieutenant while the Idol stands. The Grove retains its resistance to ordinary strikes. The Pilferer keeps its dodge, theft, pressure and escape behavior. The altar siege carries its three spirits, altar protection choice and shared defense into the tactical controls. Jacob’s Angel Trial keeps its Very Hard questions and trial rewards. Standard chapter boss fights disallow Flurry, including the rounds left after the boss falls, while the Idol Bearer allows it.

The December 24 play logs show the recent Jacob run but do not identify the displayed model. The tactical boss renderer was selecting older sprite families directly. It now takes the approved chapter model from the battle stage and uses that model for idle, attacks, Fear presentation, hit and defeat. Boss combat logs record the selected art family.

Tactical combat plays the Minister’s fingertip beam and light shield. Encounter treasures use their existing context and Faith costs, including Blessing, healing, status removal, temporary protection, the Scarlet Cord trigger and Paul’s Work Apron reaction. Eden walking keeps its authored gait and changes terrain visibility through the shader instead of uploading an interpolated fog texture at each step of the blend.
