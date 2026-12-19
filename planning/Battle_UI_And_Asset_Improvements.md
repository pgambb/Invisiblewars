# Battle UI and Blender asset improvements

Recorded December 19, 2026. **Deferred for reevaluation at the user's request.** Do not implement the layout utility, alter scene/prefab layout, or generate/export Blender assets as part of the pre-overhaul checkpoint.

## Before the overhaul

- [ ] Commit and push the existing gameplay, story, assets, tooling and planning baseline to the current feature branch; verify remote HEAD.
- [ ] Reevaluate these requirements against the actual runtime battle UI builder and current scenes before changing layout. Preserve player saves and existing UI behavior.

## Attack and defense menu readiness

- [ ] Plan separate Strike, Block, melee-only Parry, eligible Dodge, and voluntary Counterattack actions with space for class skills and status/remaining-duration feedback.
- [ ] Give every class a usable Block; distinguish staff, shield, cover and ward protection. Reflect ranged Dodge/Parry restrictions and the revised Fear skills without leaving any hero without a legal response.
- [ ] Replace prescriptive safe-question hints with approved enemy stance/attack-category cues; retain understandable action labels, disabled-state reasons, keyboard/controller navigation, and inspectable rules.
- [ ] Ensure new skill labels, costs and timers fit without unreadably shrinking text. Preserve actual question grading, timers, save history and input-release protections.

## Requested Unity editor utility

Create `Invisible Wars/Assets/Editor/BattleUILayoutFixer.cs` with `[MenuItem("Tools/Fix Battle UI Layout")]` when this work is approved. Inspect scene/prefab structure and/or the C# runtime UI builder; do not edit `.unity` or `.prefab` YAML directly.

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

- [ ] Preserve the preferred Knight physical shield sound and audit full, partial, projectile, guardian and volley blocks. Distinguish staff impact, field-cover contact and magical wards. Trigger at actual contact/protection; prevent missing, duplicated or false block sounds. See the [parry and baseline brief](Parry_Threat_And_Player_Baseline.md).

## Deferred Blender Python utility

- [ ] Write a standalone `bpy` script for a low-poly beveled **RPG frame / health-bar housing / battle podium**. The bracketed asset selection, exact dimensions and whether one or all three are wanted remain to be chosen at reevaluation.
- [ ] Metric scene, **1 Blender unit = 1 meter**; dimensions expressed cleanly in meters; mesh/object origin centered at **(0,0,0)** with applied transforms and predictable bounds.
- [ ] Clean geometry, consistent normals, restrained bevel segments, clean UV unwrap with nonzero island area and padding; verify scale and orientation after Unity import.
- [ ] FBX export: **Scale 1.0**, **-Z Forward**, **Y Up**. Export only the intended asset, avoid accidental cameras/lights or unrelated scene objects, and validate the resulting Unity dimensions rather than relying on exporter flags alone.
- [ ] Keep source script and reproducible parameters alongside the generated asset. Create preview/render evidence and import validation when implemented.

Related plans: [Fear implementation](Enemy_Fear_Skills_Implementation.md), [parry, class blocks and player baseline](Parry_Threat_And_Player_Baseline.md).
