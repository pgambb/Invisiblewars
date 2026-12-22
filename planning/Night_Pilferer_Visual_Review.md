# Night Pilferer implementation and visual review

Peter approved the original creature visuals on 22 December 2026. The approved model is integrated locally into pickpocket battles and nighttime map/chase presentation. This work is not yet in a new Windows package.

## Source and assets

- Editable Blender source: `art/blender/NightPilferer.blend`; reproducible generator: `art/blender/night_pilferer.py` (Blender 4.2).
- Original low-poly anatomy, rigid-weight skeletal rig, hunched proportions, long arms, crooked fingers, bare feet, shadowed hood, amber eyes/grin, rope belt, stolen trinkets and stitched sack. No existing human mesh is used.
- Twelve named actions / 172 transparent 384-square frames at 20 fps, under `Assets/Resources/NightPilferer`, with Unity metadata. Camera and ground origin are fixed. Height targets approximately 64% of the human reference.
- Idle: 24; Run: 12; Scramble: 12; Inspect: 20; Grab: 12; Silver: 12; Hit: 8; Escape: 16; Defeat: 20; Appear: 12; Vanish: 12; Retreat: 12 frames.
- Shared GuardLoop plays the planted idle and supports the still fallback. Idle motion is in the torso and hands, not vertical root bobbing.

## Approved movement

Pilfer approaches the hero in approximately 0.22 seconds, grabs in 0.32 seconds, then retreats in 0.20 seconds. The item appears at contact only for a successful rules outcome. Failed grabs and escape attempts use a short recoil. Retreat and escape have authored rear three-quarter views: the back faces the hero. A failed escape turns back toward the battle position during recovery.

Reduced motion keeps battle travel stationary. Pause suspends the sequence. Escaped actors remain hidden; defeat leaves the dropped sack/treasure pose without resuming idle. Map fugitives and nighttime thief markers use the same creature model, with rear-facing chase movement in either direction. Daytime markers restore their previous sprite.

Existing theft eligibility, probability, Fear costs, escape and item recovery rules are unchanged. Silver theft is still a visual prototype, not an implemented economy mechanic. Final creature-specific sounds remain open; the demonstration uses existing audio placeholders.

## Reproduction and checks

Run Blender in background mode with `--python art/blender/night_pilferer.py` to regenerate source and frames. Add `-- proof` for front/side/three-quarter stills; `-- rear` regenerates only the rear Escape/Retreat frames while updating the source and manifest.

Run graphics-enabled Unity 6000.3.30f1 with `-batchmode -projectPath "Invisible Wars" -executeMethod InvisibleWars.Editor.CombatVisualReview.PilfererDemo`. The isolated harness writes `work/balance-v2/visual-review/NightPilferer.mp4` and `pilferer-*.png`. It includes the model presentation followed by actual BattleStage movement checks. Player saves and inventory are not used.

Battle checks cover shared idle/still fallback, physical approach, exactly one success callback, no callback on misses, menu pause, reduced travel, escape and terminal defeat/departure. Map checks cover the creature fugitive, rear-facing travel in both directions, reduced motion and exact destinations. Visual captures show hand contact and the back facing the hero during escape.

## Proposed tactical role and remaining work

The dodge/disruption rules pass is now implemented locally. Dodge replaces his block rating: threshold 2 at levels 1-5, 3 at 6-11, and 4 at 12-15. Armor soak remains zero at every level, including veteran levels. Stun removes his dodge threshold. This uses the existing strike-versus-defense comparison, not an additional random evasion roll. The UI labels it Dodge, and a correct but insufficient strike reports Dodged with a sidestep animation.

His focused loadout is Cut the Seconds (1 Fear), Words of Doubt (2 Fear), and Stun Faith Skills (3 Fear). On an enemy action he uses the normal minion activation chance and recovery-action gate, pays from personal Fear, and telegraphs the move through the existing incoming-attack UI. A landed effect lasts through the next offensive question only: timer +20%, Easy/Medium locked, or Faith skills locked. Defensive questions neither suffer nor consume these effects; items remain available. A full defense or Scriptural Rebuke prevents the rider. Remove-status items clear it. Existing campaign question-availability fallback preserves a usable tier if the higher-tier bank is exhausted.

Only one Pilferer pressure effect can be active, and there is no refresh while it persists. Once an item is stolen, escape receives priority over new disruption. Theft and escape chances/costs remain unchanged. The legacy pickpocket path keeps its prior Rushed behavior; the tabletop path replaces automatic Rushed spending with the announced, avoidable loadout. The same profile is used when the hero has no eligible item to steal. These are initial settings, pending a live playtest; they are not yet packaged.

Pocket Sand, Shadow Step, the wider roster, new nighttime formations and Abaddon activation remain outside this milestone. John 10:10 is the theft motif's inspiration; the physical creature and temporal setting are fictional game art/lore, not a claim about Scripture. Follow Character_Model_Standard.md for further work.

Validation: graphics checks passed in `work/pilferer-delivery.log`; all 12 clips / 172 frames have matching metadata. Movie video/audio tracks verified; peak 0.2931786 at 48 kHz. Subjective audio listening remains open.

CampaignEscortQA passed under Unity 6000.3.30f1 (work/pilferer-escort-regression.log), including companion, save-roundtrip and class-defense regressions. All 172 rendered frames passed transparent-border checks.

Rules/visual verification: `work/pilferer-rules-and-visual.log` passed the dedicated rule checks, CampaignEscortQA and graphics/movement checks. `pilferer-dodge-1280.png` shows Dodge 2 / Soak 0. A final regression in `work/pilferer-rules-delivery.log` also covers retaining a defense opportunity when armor prevents HP damage but a disruption could still land. Remaining validation is live encounter pacing/frequency and player feedback; scripted checks do not measure a natural playthrough.
