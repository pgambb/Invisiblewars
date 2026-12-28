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
