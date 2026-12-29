# Drubles combat review · Windows 108

## Skills and targeting

The campaign resolver remains authoritative. The combat menu shows the current Faith price, including the two-point Spirit discount on Valor and Ball. The ability guide gives the regular prices.

| Ability | Level | Faith | Revised skill text |
|---|---:|---:|---|
| Watchman’s Warning | 3 | 3 | 3 Faith. Answer correctly for 3 enemy phases. Correct defenses reduce enemy Strike by 1. Each phase absorbs 1 damage (2 at 3+ links), shared with the altar even on a miss. |
| Mighty Man of Valor | 5 | 5 | Deal 6 base damage solo or 5 to the primary and 3 to the second enemy. Each hit may stun a survivor for one action. See the odds for each difficulty. |
| Wrecking Ball | 7 | 6 | Deal 3–6 base damage by difficulty and 1–4 to one adjacent enemy. At 3+ links, test against 1 less Guard (minimum 1) for this attack only. |

**Valor.** The gold ring marks the primary. The blue ring and target panel identify the secondary. Select Second Target cycles eligible alternatives without consuming an action. Two eligible enemies make a pair automatically. A single eligible enemy receives the solo strike. Taunt enforces the existing focus lock. The tier choices show stun chances conditional on a damaging hit and survival.

Minions, lieutenants, sub-bosses and chapter bosses start at 60%, 40%, 20% and 5%. Easy, Medium, Hard and Very Hard modify that by −10, −5, 0 and +5 percentage points. Add twice the hero’s level advantage. Spirit raises the minion minimum to 25% before resistance. Subtract stun resistance and clamp to 0–95%. A successful roll cancels a pending action or skips the next one. Existing stun, a stun pose, a cleanse requirement or binding prevents another roll.

**Ball.** Primary damage runs 3/4/5/6 from Easy to Very Hard. One adjacent enemy takes 1/2/3/4. The resolver checks the next slot ID first, then the preceding one. A gap can leave the primary alone. Three links improve the hit test only. Critical hits and evasion still check the original Guard. There is no lasting debuff or new knockback rule. Combat results include any applicable weapon, critical, Burden, cover, shield, Soak and remaining HP limits. Going Live’s extra point has its own feedback.

**Warning.** A correct activation sets or refreshes three enemy phases. A failed activation still costs Faith. Normal tier-based Faith recovery applies on success, subject to Curse, Joseph’s ward and the Faith cap. Warning preserves stored Burden. A correct defense applies the Strike adjustment. The separate damage pool refreshes each defense using current Conviction after any Unshakeable expenditure. The gate absorbs first. The remaining pool protects Drubles and then the altar in siege resolution. Eligible area damage can consume the pool. It does not confer general immunity to Fear or status effects. The passive pool does not itself charge Burden. There is no implemented hidden-intent reveal to announce. The phase badge expires after three defenses.

## Presentation and evidence

The former Ball clip projected the rock as far as x = 1491 into a 1280-pixel actor render. It crossed the render edge even when the stage continued. Valor also had fixed endpoints. Both now use a separately projected right-hand grip, battlefield coordinates, a variable number of links and timed contacts. The rock rises, accelerates, rotates, strikes and breaks into debris before the hook returns. The stage impulse stops on cleanup. Reduced motion uses a still contact and shows all results. Warning retains the existing actor clip, voice and horn.

The Unity graphics review runs on isolated campaign fixtures with synthetic outcomes. Run InvisibleWars.Editor.CombatVisualReview.WatchChainDemo in graphics-enabled batch mode. IW_VISUAL_REVIEW_DIR selects the capture directory. The local [review log](../../work/Watch108f.log) records the checks. These captures are outside the distribution.

| Check | Unity evidence |
|---|---|
| Valor | [Selection](../../work/Watch108f/Valor-four-targets-1280.png) · [Primary](../../work/Watch108f/Valor-four-hit1-1280.png) · [Secondary](../../work/Watch108f/Valor-four-hit2-1280.png) |
| Wrecking Ball | [Extraction](../../work/Watch108f/Ball-four-extract-1280.png) · [First hit](../../work/Watch108f/Ball-four-hit1-1280.png) · [Second hit](../../work/Watch108f/Ball-four-hit2-1280.png) · [Breakup](../../work/Watch108f/Ball-four-crash-1280.png) |
| Warning | [Active](../../work/Watch108f/Warning-0.0-active-1280.png) · [Direct hit](../../work/Watch108f/Warning-0.0-impact-1280.png) · [Area hit](../../work/Watch108f/Warning-0.0-area-1280.png) · [Altar](../../work/Watch108f/Warning-3.0-impact-1280.png) · [Expired](../../work/Watch108f/Warning-0.0-expired-1280.png) |
| Altar Call | [Scaffold Wrecker](../../work/Watch108f/ScaffoldWrecker-repent-1280.png) · [False Guide](../../work/Watch108f/FalseGuide-repent-1280.png) · [Pitch Bearer](../../work/Watch108f/PitchBearer-repent-1280.png) |
| Trap | [Watchman with Hedge available](../../work/Watch108f/trap-watchman-1280.png) |

The existing Pitch Bearer fix remains in place. Added reactions for Scaffold Wrecker, False Guide, Camp Infiltrator and Ravine Ambusher using the same guard rigs as tactical formations. Their shared art aliases inherit the reactions. Trap protection is now restricted to the four implemented class responses. Only the Archaeologist sees Fieldcraft. The action checks eligibility again before charging Faith.

## Assets and cost

No new audio or Unity texture imports. The external Watchman payload decreased from 298,778,665 to 297,267,456 bytes. Replacing the baked actor frames with cropped versions offsets 8,366,014 bytes for 232 reaction frames and 258,993 bytes for the hook and limestone. Runtime costs include the chain mesh during casts, two cached textures and per-frame actor decoding. No frame-rate benchmark is claimed. The [package verification](../../work/release108/package-verification.json) records exact ZIP and installed sizes against release 107.

[Chain export](../../art/blender/Watchman/chain_cast.py) uses the existing Drubles rig. Blender writes editable working files in work/WatchChain. [Reaction export](../../art/blender/Watchman/victims.py) uses BoardScaffoldWrecker, BoardFalseGuide, BoardCampInfiltrator and BoardRavineAmbusher. Keep frames 18–75 inclusive in art/Watchman/Toss. The editable sources and review files stay outside the player.
