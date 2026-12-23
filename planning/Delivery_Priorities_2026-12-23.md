# Delivery priorities - 23 December 2026

Current working order requested by Peter after the first Eden wildlife pass. This supersedes the historical queue in Delivery_Priorities_2026-12-22.md; completed releases and their detailed records remain there.

## Release checkpoint before new development

Commit and push the verified tactical boss/companion fixes, original Eden wildlife, and planning updates. Build Main Campaign once from that commit and package using the embedded Git-derived release version/hash. Preserve all player saves, settings, unrelated work and Unity metadata. Do not build a second campaign flavor or reset/clean the workspace.

Included: tactical chapter bosses with either one lieutenant plus one minion or two lieutenants, initial 80% boss HP, boss Flurry access, lethal Flurry-cover cleanup, companion Miss feedback and AOE stun-contact timing. Eden replaces fixed-path sheep/bird shadows with original habitat-aware animated sheep/doves. The visibility redesign is recorded only, not implemented in this checkpoint.

## Prioritized development

1. **Original darkness creatures: Unclean Spirit and Roaring Lion.** Replace the next placeholder designs with original amphibian/feline anatomy, editable Blender sources, map and battle representations, required action/idle/status/defeat clips, and corresponding encounter/AI integration. Follow Character_Model_Standard.md and Powers_of_Darkness_Proposal.md. Review each design in graphics-enabled Unity before wider roster rollout. Preserve the approved Night Pilferer. Deliver these two as the next contained milestone rather than attempting the whole roster at once.
2. **Eden terrain-preserving visibility prototype.** Implement Eden_Visibility_Redesign.md: visible landscape and wildlife, three feathered exploration treatments, independent graph-based encounter detection initially at three spaces, fade transitions, configurable discovered-chest persistence and input/effect leak prevention. Eden first; no new class abilities. This was requested for later and remains behind the first creature milestone.
3. **Complete the remaining darkness roster in approved stages.** Locust of the Abyss, then Infirmity/Divination/Lying Spirit, then Deceiver/transformation and Fallen Angel integration; finish nighttime formations and behavior. Original models and complete action coverage, not recolored minions. Abaddon stays concept/isolated prototype only, not campaign activation.
4. **Extend Eden life and then map adoption.** Add reviewed perching, drinking, suitable night behavior, ambient audio and further species. Refine painted-water placement masks before bank animals. Evaluate the Eden visibility/layering approach in play before migrating Noah and later boards. Preserve each chapter's story identity and gameplay graph.
5. **Class growth and broader balance follow-ups.** Revisit Future Knight progression and other class choices using current-build evidence. No arbitrary cost/stat changes bundled with creature art or map presentation.

6. **Workspace artifact cleanup (todo only).** Peter requested this during the release checkpoint. Inventory obsolete QA/build logs, superseded PNG/MP4 captures, duplicate review exports and temporary files; distinguish disposable output from editable sources and current evidence before removing anything. Keep all play logs, player saves, settings, original art/model/audio sources, Unity assets and metadata, and representative current verification evidence. Preserve release/version records and avoid breaking documentation links. This entry authorizes recording/planning only: do not delete files as part of this commit/build.

## Parallel playtest track - starts with this release

Test the new Eden boss formation with Prodigal Son and Future Knight: boss-first vs support-first tactics, companion misses/stun timing, Flurry cleanup, and successful chapter transition with surviving supports. Compare real HP/Faith/armor attrition and actual Fear/stun frequency before tuning the provisional boss HP or support strength. Existing forced-volley and staged-low-HP tests prove rules/transitions, not live difficulty.

Continue read-only campaign telemetry and Jacob question-demand monitoring. If a real question shortage recurs, it takes priority over cosmetic work; follow the full KJV standard and SQL review workflow before any trivia changes. Player-reported regressions likewise interrupt this queue.

## Release verification evidence

- Wildlife and existing Genesis playback: work/eden-wildlife-final.log.
- Map/habitat invariants: work/eden-wildlife-map-regression.log.
- All 36 original wildlife frames, transparency and framing: work/eden-wildlife-assets.log.
- Boss/companion/support checks: planning/Tactical_Boss_Integration.md; final combined release run in work/release79-boss-verification.log.
- Release build/package verification is performed after the commit so the binary and ZIP identify that exact revision.
