# Armor trial | 26 December 2026

The [approved plan](Invisible_Wars_Plan.md#3-armor-durability-and-traits) sets the HP targets. Release 96 keeps weapon progression, armor rank ceilings, incoming attacker counts, ordinary absorption and enemy Soak unchanged. Starting armor and existing plain gear keep their identity. Each new armor drop rolls one of seven equally likely properties after its rank is set. This distribution and Heavy's odds are trial choices.

| Armor rank | Starting | +1 | +2 | +3 | +4 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Original HP | 8 | 12 | 16 | 20 | 24 |
| Trial HP | 10 | 15 | 20 | 26 | 32 |
| Reinforced HP | 13 | 19 | 25 | 33 | 40 |

The starting column is the rank-zero rule. New drops start at +1.

* Reinforced adds 25% durability, rounded to the nearest point with halves rounded up.
* Tempered prevents all wear on 25% of absorbing hits. It never rolls for a miss or zero absorption.
* Blessed repairs one point after four consecutive perfect rounds in the same encounter. A complete round needs at least one answered question and all answers correct. A miss or timeout resets the streak. A round without questions pauses it. No banking at full HP, revival at zero HP or carryover between encounters.
* Lightweight adds one to the next opposed initiative roll while intact. Combine it with Quickened, timing, Parry and Haste before clamping to ±2. Breaking the armor leaves the current order alone. Swinging Log still wins.
* Heavy has a 25% chance of stopping one additional point if damage and durability allow. Each stopped point costs one durability. Previews show guaranteed absorption.
* Fire and poison resistance each block up to two of their own type and zero of the opposite type. Physical protection remains one.

## Compatibility and checks

Save version 11 migrates versions 1 through 10 on read. Usable armor keeps absolute wear. A broken piece stays broken in the worn slot, starter reserve, original parcel, extra slots and vault. Checkpoint arrays are copied. Older checkpoints updated for history or dialogue also migrate before their version changes. Reading the save list never writes a migration to disk.

Run `InvisibleWars.Editor.CombatVisualReview.ArmorRules` in Unity batch mode. The editor tests cover the old and new durability limits, all trait IDs, percentile boundaries, repeated reads, serialization, spares, repairs, the combined roll cap and existing defense, initiative and Judgment rules. `DefenseFaithDemo` also exercises equipping a Blessed spare and the reminder. See [the Unity equipment capture](../work/iw-manuscript-check/56/defense-faith-spare-1280.png).

## Matched Jacob runs

Unity review 59 ran 128 paired seeds per plan. The level 6 hero starts with 25 HP, 15 Faith, a +1 weapon and unmodified +2 armor against the same four-foe contact twice, with no recovery. The 16 HP arm starts with four wear. Each pair reuses its encounter seeds and answer streams. Defense Faith is enabled for both. Values show old and trial results in that order.

| Plan | First wins | Both wins | First questions, total | First remaining armor, mean |
| --- | --- | --- | --- | --- |
| Knight Cleave | 128 / 128 | 128 / 128 | 1360 / 1360 | 12.46 / 16.46 |
| Minister Rebuke | 128 / 128 | 126 / 126 | 1223 / 1223 | 13.34 / 17.34 |
| Archaeologist Trap | 128 / 128 | 127 / 127 | 1301 / 1301 | 10.95 / 14.92 |

These short encounters largely leave armor intact. They show carryover, with no change in wins or first-fight question counts. They do not measure full-route survival, tradeoffs among traits or final balance. Next compare longer routes, wear on correct and missed defenses, repairs, swaps and break timing. Opt-in formation logs record the trait and maximum HP in an armor event alongside the existing armor HP column.
