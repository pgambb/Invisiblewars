# Battle UI and Blender asset improvements

Recorded December 19, 2026. **Combat and Unity UI work is now authorized and underway.** The user subsequently confirmed “Start combat and UI improvements.” Blender asset generation remains deferred. No scene/prefab YAML was edited.

## Before the overhaul

- [x] Commit and push the existing gameplay, story, assets, tooling and planning baseline to the current feature branch; verify remote HEAD. Checkpoint: `34b076b4b65e9fc73a6ec49956800d7bfbfcc81d`, pushed before implementation.
- [x] Reevaluate these requirements against the actual runtime battle UI builder and current scenes before changing layout. Player saves and existing work were preserved.

## First implementation increment

- Added `Assets/Editor/BattleUILayoutFixer.cs`: **Tools / Fix Battle UI Layout** and **Tools / Preview Battle UI Layout Changes**. Apply targets an unambiguous authored battle canvas in the active scene and groups changes into one Undo operation. Preview logs proposed changes without mutating. The campaign canvas is runtime-generated: use Preview in Play mode; Apply deliberately refuses transient Play-mode objects.
- Added `NativeBattleLayout.cs` and an ownership marker. The actual runtime builder now uses native vertical/horizontal layouts for HUD content, command/reaction rows, question tiers, paginated skills, descriptions and outcome actions. Dynamic outer frames use ContentSizeFitter; children use LayoutElement constraints. Width expansion is intentional for full-width rows; heights never force-expand.
- Root scaler now uses 1920x1080, Match Width Or Height, 0.5. Hero HUD is bottom-left, actions bottom-right, enemy HUD top-center, with matching pivots. Battle Vitals keeps its original parent because that parent controls banner visibility.
- Battle HUD/menu TMP uses 8 px margins, wrapping, minimum 16 and maximum up to 28. Removed inline percentage size reductions from reaction/card captions. Native ownership prevents old positioning calls from overwriting these rectangles. Icons, borders and lock overlays remain decorative children.
- Arrange UI continues to expose Question, Result and Pouch placement. The fixed automatic battle HUD/action frames are no longer presented as draggable samples. Existing preferences are retained; this pass does not migrate the question/result/pouch layouts themselves.
- Validation passed in Unity 6000.3.30f1: editor dry-run, scaler/anchor/text settings, one-step Undo/Redo and repeat application; actual runtime builder geometry at 16:9, 4:3 and ultrawide canvas proportions; seven simultaneous reaction commands, long captions, paginated skill descriptions, and no control overlap/text overflow in the tested cases. Fixtures used isolated preview scenes and never started a campaign or accessed saves. Evidence: `work/overhaul-foundation-qa.log`; entry point `InvisibleWars.Editor.BattleUILayoutFixerQA.Run`.
- **Still pending:** rendered/human review, full campaign state transitions, controller focus testing, unusual localization/status stacks and shared-canvas question/other-screen readability. These geometry tests are not a visual acceptance test. Combat-specific new actions, hints and sound cues remain tracked below and in the Fear checklist. No new Windows build/ZIP has been produced for this increment.

## Attack and defense menu readiness

December 19 follow-up: melee Parry is now a distinct reaction; Dodge/Parry show rule-based disabled reasons for projectiles, and the incoming attack category is explicit. The reaction row is checked with eight controls. Call for Aid and its contextual orders no longer occupy dead tabletop skill buttons. Its three-choice passive prompt uses native layout and shows 1-Faith base aid, 2-Faith total ordered aid when available, and Decline. Full rendered/controller acceptance remains open.

- [ ] Plan separate Strike, Block, melee-only Parry, eligible Dodge, and voluntary Counterattack actions with space for class skills and status/remaining-duration feedback.
- [ ] Give every class a usable Block; distinguish staff, shield, cover and ward protection. Reflect ranged Dodge/Parry restrictions and the revised Fear skills without leaving any hero without a legal response.
- [ ] Replace prescriptive safe-question hints with approved enemy stance/attack-category cues; retain understandable action labels, disabled-state reasons, keyboard/controller navigation, and inspectable rules.
- [ ] Ensure new skill labels, costs and timers fit without unreadably shrinking text. Preserve actual question grading, timers, save history and input-release protections.

## Requested Unity editor utility

Implemented `Invisible Wars/Assets/Editor/BattleUILayoutFixer.cs` with `[MenuItem("Tools/Fix Battle UI Layout")]`. Remaining broad acceptance items below stay open until checked across actual gameplay states. Do not edit `.unity` or `.prefab` YAML directly.

- [ ] Identify the intended Battle Canvas in the open scene; handle missing or ambiguous matches explicitly, without modifying unrelated canvases.
- [ ] Set root `CanvasScaler` to **Scale With Screen Size**, reference resolution **1920 x 1080**, **Match Width Or Height**, match **0.5**.
- [ ] Replace manual positioning/sizing math with native `VerticalLayoutGroup`, `HorizontalLayoutGroup` or `GridLayoutGroup`, using `ContentSizeFitter` where dynamic content sizing needs it. Disable Child Force Expand unless full-width stretching is intentional. Avoid conflicting parent-layout/fitter ownership and recursive sizing loops.
- [ ] Use layout spacing, padding and `LayoutElement` constraints rather than hardcoded screen coordinates. Audit runtime `anchoredPosition`/`sizeDelta` assignments so the builder does not undo the editor fix on play. Distinguish animation offsets from static layout ownership during reevaluation.
- [ ] On every `TextMeshProUGUI` in the target Battle Canvas, set explicit margins of at least **8 px on each side**, enable wrapping, and enable autosizing with explicit readable bounds, for example **16-28**. Confirm longer labels remain visible at the minimum rather than claiming autosizing alone prevents overflow.
- [ ] Player HUD anchor/pivot **(0,0)**, Bottom-Left; Action Menu **(1,0)**, Bottom-Right; Enemy/Turn HUD **(0.5,1)**, Top-Center. Set matching anchorMin/anchorMax/pivot; use native layout for their contents.
- [ ] Provide a genuine dry-run mode that changes nothing and `Debug.Log`s every proposed resize, reposition, layout addition and text/scaler change with hierarchy paths and old/new values.
- [ ] Apply changes as one undoable operation: `Undo.RecordObject` before property edits, `Undo.AddComponent` for new layout components, appropriate Undo hierarchy APIs for reparenting, and prefab-instance modification recording where needed. Ctrl+Z must restore the prior configuration, including added components.
- [ ] Make the fixer idempotent. Test two successive runs, undo/redo, edit/play mode generation, prefab overrides, multiple resolutions/aspect ratios, long localized-style strings, status stacks and keyboard/controller focus. Do not rebuild unrelated features.

## Block sound requirement

December 19 foundation update: the live menu now labels the five free class Blocks and exposes paid Shield Bearer separately. Basic staff/guard contact has dedicated short cues; partial absorption now triggers contact feedback. Knight audio is preserved. Full contact/volley and listening acceptance remains open below; see the implementation log in [Fear implementation](Enemy_Fear_Skills_Implementation.md).

- [ ] Preserve the preferred Knight physical shield sound and audit full, partial, projectile, guardian and volley blocks. Distinguish staff impact, field-cover contact and magical wards. Trigger at actual contact/protection; prevent missing, duplicated or false block sounds. See the [parry and baseline brief](Parry_Threat_And_Player_Baseline.md).

## Deferred Blender Python utility

- [ ] Write a standalone `bpy` script for a low-poly beveled **RPG frame / health-bar housing / battle podium**. The bracketed asset selection, exact dimensions and whether one or all three are wanted remain to be chosen at reevaluation.
- [ ] Metric scene, **1 Blender unit = 1 meter**; dimensions expressed cleanly in meters; mesh/object origin centered at **(0,0,0)** with applied transforms and predictable bounds.
- [ ] Clean geometry, consistent normals, restrained bevel segments, clean UV unwrap with nonzero island area and padding; verify scale and orientation after Unity import.
- [ ] FBX export: **Scale 1.0**, **-Z Forward**, **Y Up**. Export only the intended asset, avoid accidental cameras/lights or unrelated scene objects, and validate the resulting Unity dimensions rather than relying on exporter flags alone.
- [ ] Keep source script and reproducible parameters alongside the generated asset. Create preview/render evidence and import validation when implemented.

Related plans: [Fear implementation](Enemy_Fear_Skills_Implementation.md), [parry, class blocks and player baseline](Parry_Threat_And_Player_Baseline.md).


## December 19 rendered review

- Reviewed actual Unity-rendered campaign UI using isolated synthetic encounters at 1280x720, 1920x1080 and 1024x768. The Windows desktop automation helper failed to initialize; these are engine renders, not an interactive desktop session.
- Fixed Menu/status overlap with native text padding; removed the empty command-description row; ordered Block, Dodge, Parry, Counter, class reaction, Discernment, Details and Pouch consistently.
- Native button contents now reserve fixed icon sizes and stretch only their text. Unavailable Dodge/Parry captions explain the attack-type restriction.
- Migrated question panels to native heading/timer/prompt rows, answer grids, verse blanks and contextual actions. TMP margins and readable font limits apply to these controls. Questions no longer overlap the bottom-left player HUD. Manual Arrange UI now applies to result/pouch panels; automatic question/action/HUD layouts retain ownership.
- Reviewed free class Blocks, ranged restrictions, paid ward, Prodigal skill drawer and attack/rescue Aid prompts. No passive Call for Aid or contextual Press Attack/Hold the Line buttons appear as ordinary skills.
- Evidence: `work/combat-visual-review/` (12 states at three resolutions), `work/combat-visual-review.log`, `work/visual-layout-qa.log`. Render harness also checks question-frame visibility and text overflow for ordinary, seven-choice and verse fixtures.
- Combined edit-mode combat/layout/Aid regression suite passed. This review does not constitute listening acceptance or a live animation/contact timing review; those remain open.
