# Combat action bar and floating damage

Combat toolbar and damage feedback design for the Unity playtest.

## Combat actions

Use a bottom action bar styled for Invisible Wars. Give each learned combat ability a stable slot within a fight. Keep the selected spiritual gift visible as one named slot, and replace the **Skills & Gift** menu as the main combat entry point. Keep **Save Faith** and **Items** in their current dedicated positions. The timing of actions and the existing Faith costs stay as they are.

| Class | Faith actions and level 3 ability | Activated or sustained shortcuts | Reaction or automatic effect |
| --- | --- | --- | --- |
| Future Warrior | Sword of Truth, Lay on Hands | Double Strike, Driving Strike | Shield of Faith as a damage reaction, Riposte after a successful block |
| Bible Scholar | Discernment, Scriptural Rebuke, Discernment II, Call Fire Down | Scan Weakness, including its off toggle | Steady Mind as a damage reaction, Cross-Reference after a streak of distinct correct tiers |
| Archaeologist | Guided Survey, Expose Weakness, Summon Treasure | Fieldcraft and its off toggle, Upgrade Fieldcraft, Fault Line, Improvised Weapon | Trigger a prepared counter or block through its existing rules |
| Minister | Healing Prayer, Rebuke Darkness, Blessed | Divine Intervention, Offering | Deliverance after curing a status |

- Some sustained skills trigger automatically after arming. Keep their activation buttons visible. Show **Armed**, **Active**, or **Used** so the player can tell whether they need to do anything. Fieldcraft, Scan Weakness and Working of Miracles already support manual deactivation or dismissal.
- Riposte, Cross-Reference and Deliverance need no click. Put useful readiness or progress information near the combatant's status display, with detailed descriptions available in Character. The action bar can also show a small indicator for a running toggle or committed action.
- Keep Shield of Faith and Steady Mind contextual until damage is pending. During the reaction, present them beside **Take the hit** and show the current cost, block amount and chance where applicable.
- The current interface exposes most regular Faith attacks during action selection, while sustained and utility actions can also be available during difficulty selection. Reuse the rules for each phase. Surface a learned ability in a dimmed state when timing, Faith, cooldown, prerequisites, a Fear lock, or immunity makes it unavailable.
- Slot order should stay stable as Faith changes and abilities are spent. Use compact labels or icons plus the current Faith cost. At 1280×720, use a second row if needed so the action bar, difficulty choices, and enemy warnings remain legible.
- Reuse the game's steel chains and padlock for level requirements and Fear locks. A skill that needs Faith, the right turn phase, or another prerequisite is darkened and can still show its tooltip. Use distinct skill icons alongside the names.
- Hovering with a mouse or focusing an ability with the keyboard should show its description, cost, timing, and reason it is unavailable. Show dynamic information where relevant, such as Scan Weakness's current chance and upkeep, or the relevant qualification for Fault Line and Driving Strike. Tooltips should leave the question and timer readable.

## Spiritual gifts

The player gets one chosen gift. Give it a dedicated slot, with its activation governed by the current battle state.

| Gift | Action bar behavior |
| --- | --- |
| Word of Wisdom | Show activation while a question is open and an unused question exists one tier lower. Keep it alongside the question controls while the timer runs. |
| Word of Knowledge, Faith, Gift of Healing, Prophecy, Interpretation of Tongues | Direct activation. Show armed or active state, remaining questions where relevant, or the result of Interpretation. |
| Working of Miracles | Arm the reflection or dismiss it when active. Show reserved Faith and once-per-encounter state. |
| Discerning Spirits | Open the existing enemy-Fear selection from the gift slot. Expose the Scan Weakness shortcut separately for classes that gain it through this gift, or show the enhanced Scholar scan in its normal slot. |
| Divers Kinds of Tongues | Enable the slot when a capturable Fear special is ready. Show the named enemy move and the once-per-encounter restriction. |

Keep the item picker for Improvised Weapon, the Fear-move picker for Discerning Spirits, and the campaign's permanent skill and gift selection screens. Preserve the angel trial's restrictions. Keep answer number shortcuts while the question is open. Set focus back to the source action if a picker is canceled. Enemy telegraphs, difficulty interrupts, locked difficulty choices, and item reactions retain their own controls.

## Floating damage numbers

- Show a red **−N HP** over the hero or enemy taking damage. Use the final HP lost after guards, armor, defensive reactions, lethal saves and overkill caps. Spawn it at the strike's impact, after the player resolves a shield reaction. A fully blocked hit has no HP-loss number. Use a separate cue such as **Blocked** if feedback is needed.
- Record actual losses by event. A correct answer can damage the enemy and also allow a partial counterattack, and a burn tick or reflected hit can occur in the same resolution. Give each victim its own number on the matching animation. A temporary HP loss should be distinguishable from permanent HP loss. Healing, Faith gained, and Faith stolen remain separate resource effects.
- Reuse the recovery text's rise and fade style. A reduced-motion setting can use a stationary fade. Keep the effect above the affected model, and space simultaneous cues so numbers remain readable.
- Cover ordinary, critical, guarded, defended, lethal and reflected hits, plus burning and poisoning. Check the board's separate trap and Poison Cloud damage for the same feedback over the map hero. The angel trial awards healing or temporary HP and has no damage popup.
- Validate a fully blocked hit, temporary-health-only hit, overkill, one action that hurts both fighters, a hit followed by healing, and consecutive effects on the same fighter.
