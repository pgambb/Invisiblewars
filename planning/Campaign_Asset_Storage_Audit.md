# Campaign asset storage audit

Measured against the local Release 103 Windows ZIP, commit `38ee97d0`, and its Unity 6000.3.30f1 build report. Sizes here are decimal MB and GB. The measurement covers the Windows player and excludes the editable authoring files.

## What ships

| Portion | Download in ZIP | Extracted player |
|---|---:|---:|
| Unity `resources.assets` and its texture data | 684.4 MB | 2,865.8 MB |
| Watchman loose frame and timing files | 237.6 MB | 293.9 MB |
| Word of Power loose frames and audio | 70.2 MB | 72.6 MB |
| Selah streaming instrument and vocal assets | 15.4 MB | 18.7 MB |
| Engine, code, Unity scenes, other data and ZIP overhead | 91.0 MB | 168.4 MB |
| **Full Windows distribution** | **1,098.6 MB** | **3,419.5 MB** |

The ZIP has 4,662 files, including 4,428 loose PNGs. The loose Watchman and Word folders together are 28% of its size. The seven serialized level files together cost 0.68 MB extracted and 0.09 MB in the ZIP. The work in the current source after Release 103 is outside these measurements.

### Character and combat assets

The Blender rigs and render scripts live under `art/blender`. The campaign uses the rendered PNG poses and frame sequences in Unity `Resources`, which are imported as textures. Combat selects the frames in C# and layers them with actor shadows, action effects and lighting. Imported frame families include `PrototypeArt` (928 MB reported uncompressed), `CombatGuard` (433 MB under `Assets/Resources`), `FaithZones` (157 MB), and `Celestial` (117 MB). Some specialized heroes and abilities had separate export pipelines. The Windows build copies entire `art/Watchman` and `art/Word` trees beside the executable in addition to selected `art/tactical` PNGs. Their controllers load the named frames from disk.

### Campaign art and cinematics

Each board is an enabled Unity scene containing its layout and references. The game loads continuous painted terrain, region tiles where applicable, reusable landmarks and separate cutouts for depth. Each `Battlefields` texture is a base plate from which the battlefield code draws layered slices. All seven plates total 33.0 MB uncompressed. They do not imply a separate 3D stage model per encounter. Story JSON selects illustrations and text, while voice or music assets play as separate clips. Special action cinematics combine sprite sequences, effects and audio. Selah uses a StreamingAssets folder alongside imported narration and game audio. The checked ZIP contains no Blender source models or video files. Unity lists no native animation payload and reports textures as 97.6% of uncompressed user assets.

## Marginal cost of another board

The sample sums these existing boards' identified terrain/landmark textures, one battlefield plate and unique illustrated story/backdrop assets referenced in their story manifests. It omits reused heroes, global assets, most combat enemy assets, and audio. It is a comparison of selected art, not a per-board build size.

| Sample | Selected imported art |
|---|---:|
| Joseph | 21.5 MB |
| Abraham | 29.2 MB |
| Noah | 33.8 MB |
| Jacob | 38.1 MB |
| Genesis | 39.3 MB |
| Mount Nebo | 42.5 MB |
| Moses / Red Sea | 106.7 MB |

Existing enemy PNG groups show the cost of bespoke animations. Egyptian Guard uses about 13.1 MB imported, Egyptian Archer 14.9 MB, chariot 14.1 MB, and Torrent Maw 15.6 MB. A future board using existing characters adds no new copies of those shared frames. Red Sea fire and cloud textures alone use about 38.1 MB imported across both files.

| New board scope | Additional installed size | Additional ZIP size |
|---|---:|---:|
| Painted board, a few stills, reused enemies and effects | 20–45 MB | 6–20 MB |
| Standard board with one or two new animated enemy sets | 35–85 MB | 12–35 MB |
| Red Sea-scale scripted set piece with bespoke scenery, effects and foes | 100–175 MB | 30–75 MB |

These are planning ranges under the current pipeline. The ZIP ranges allow for variation around Release 103's measured resource compression ratio of about 24%. Unity bundles multiple boards into shared files, so their individual ZIP contributions are estimated, not separately measured. Loose PNG sequences compress much less on average. Budget them separately if adding a large cinematic. Five new standard boards would add roughly 60–175 MB to the ZIP, assuming no additional playable class.

## Where the pipeline can improve

- **Frame-heavy art is the main driver.** Set texture budgets for actor clips, masks, story stills and battlefield plates. Trial Windows texture and atlas settings on one class and one chapter. Compare the ZIP, installed bytes and in-game readability before applying it across the game.
- **Replace whole-directory copying with a release manifest.** Watchman and Word of Power currently bypass Unity's texture import controls. Validate required frames against a clean build folder and test packaging changes against existing cinematic timing. Copy only runtime inputs. An editor recording guide currently ships with Selah's streamed audio.
- **Deduplicate by content where import intent matches.** The Unity report contains 127 additional imported PNG entries whose source files are byte-identical to another imported PNG. Their reported uncompressed sizes total 33.5 MB. Loose-file deduplication alone would recover about 2.2 MB from the ZIP. Neither number assumes that the files can be removed without retargeting references.
- **Verify optional dependencies separately.** DirectML contributes 8.2 MB to the ZIP and 14.0 MB installed. The current Unity inference package is present, but a source search found no direct campaign script reference. Check indirect use in a controlled build before dropping it.

Keep editable Blender sources outside the player. Share established enemy sets, UI, sound and effects across new boards. Bundle changes alone will not shrink a full offline download unless they also change asset content or what the download includes.

## Measurement files

[Archive totals by group](../work/Release103AssetAudit/archive_groups.csv), [ZIP entries](../work/Release103AssetAudit/archive_entries.csv), [Unity resource groups](../work/Release103AssetAudit/unity_asset_groups.csv), [board samples](../work/Release103AssetAudit/sample_boards.csv), [enemy animation samples](../work/Release103AssetAudit/sample_animation_sets.csv), and [duplicate source PNGs](../work/Release103AssetAudit/unity_identical_source_pngs.csv).

Run the [archive audit](../work/Release103AssetAudit/audit_release.py), then the [board sample script](../work/Release103AssetAudit/measure_board_samples.py), from the repository root.
