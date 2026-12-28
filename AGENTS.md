# Invisible Wars

## Mandatory trivia instructions

Before any trivia generation, import, edit, review, rating, approval or publication, read and follow [the KJV trivia standard](planning/KJV_Trivia_Standard.md) in full. This applies to every bank and any script or agent producing questions. Use the SQL review workflow in [the library guide](tools/question_library/README.md).

## Mandatory character model instructions

Before creating, replacing, exporting or integrating character models or animations, read and follow [the character model standard](planning/Character_Model_Standard.md). This includes battle idle/guard movement, equipment variants, team-ups, reduced motion and visual review.

## Adventure map guidance

Before designing, generating, migrating or creating tooling for adventure maps, read [the adventure map standard](planning/Adventure_Map_Standard.md) and its linked complete brief. Cleave refinement and the architecture investigation are complete. Peter authorized the Genesis update after release 77 was checked in. Follow the assessment and migrate Genesis incrementally while preserving movement rules, exploration, saves and unrelated chapters.

## Request analysis and model choice

Identify the deliverable, constraints, evidence and cost of a mistake at the start of each request. Continuously reassess whether the current model and reasoning effort are sufficient as evidence changes. Keep advice brief. Peter prefers GPT-6.2 Sol High and controls model selection. Never assume a switch has occurred or guess subscription usage, pricing or available settings.

- If Peter is using Astra and Sol can reliably complete the work, recommend switching to Sol to conserve usage. Suggest an appropriate effort for the task. Routine formatting, lookups, established tests and packaging usually need less reasoning than implementation or diagnosis.
- If unexpected implementation complexity arises, repeated attempts fail, or a significant interaction between game systems emerges, stop at a safe checkpoint. Preserve progress and recommend a model and reasoning effort before continuing the affected work. Summarize what is complete, what remains unresolved and why the recommended setting fits. If a switch is needed, wait for Peter's decision and tell him when to switch back to Sol.
- Escalate only when additional reasoning would materially help resolve a specific uncertainty. Distinguish reasoning complexity from computational workload. Length, file count, large automated simulations, builds, rendering or transfers alone never justify escalation. If the problem is operational or the current setting remains sufficient, say so at the checkpoint and recommend staying on it.
- Reuse verified results, narrow searches and simulations to the decision at hand, and avoid repeating expensive reviews without new evidence.

## Asset Management and Build Size Standards

Invisible Wars is a commercial 2.5D Unity RPG that uses Blender-generated animation frames, painted environments, layered battlefields and ElevenLabs voiceovers. Apply these standards alongside the existing character model and adventure map guidance.

1. **Asset reuse.** Reuse existing enemy animations, textures, effects, environments and audio where they fit the setting. Preserve visual variety and fidelity.
2. **Asset deduplication.** Check for equivalent assets before creating or importing new ones. Keep separate copies only when technically necessary.
3. **Distribution packaging.** Ship only required runtime assets. Exclude unused animation frames, development documentation, editable sources, temporary exports and unnecessary dependencies.
4. **Texture budgets.** Choose resolutions and compression settings based on actual in-game display requirements. Verify visual quality in-game before applying changes broadly.
5. **Source preservation.** Keep original Blender projects, rigs, render scripts and other editable authoring materials in the development project. Exclude them from player distributions.
6. **Animation efficiency.** Evaluate storage costs for new frame sequences, cinematic effects and animation variants. Prefer reusable animation components where practical.
7. **Build-size monitoring.** When completing a new adventure board, playable character, major ability or cinematic, document the following using comparable build measurements.
   - Additional imported asset size.
   - Change in compressed distribution size.
   - Change in installed game size.
   - Significant contributors to the increase.
8. **Quality protection.** Obtain approval and run representative visual or audio tests before globally changing texture compression, animation resolution or audio quality.
9. **Release verification.** Verify asset dependencies before removing files or changing packaging rules. Test the affected animations, abilities and cinematics after packaging changes.
10. **Campaign expansion.** Use the [Release 103 asset storage audit](planning/Campaign_Asset_Storage_Audit.md) as a historical baseline. Use current build measurements for current size claims.
