# Release versioning

Use the Git-derived version for Windows releases. Keep the executable, release.txt and versioned ZIP together. Preserve Unity company and product identity for save compatibility. Refresh the portable Invisible Wars.zip alias after verification.

## Proposed Windows installer

Plan for external playtesting. The campaign ZIP remains available for portable testing. The Construct stays internal.

- Evaluate Inno Setup for a branded installer with a selectable installation folder, Start Menu entry, optional desktop shortcut and optional launch on completion.
- Package the verified campaign payload alongside the ZIP using the same Git-derived version. Use a stable application identifier, detect upgrades and reuse the existing install folder. Keep the Unity company and product identity unchanged.
- Preserve saves and preferences on upgrades and normal uninstall. Any future save removal option must be unchecked by default and require explicit confirmation.
- Verify a clean install, a custom path containing spaces, upgrade with existing saves, shortcut behavior, uninstall and reinstall. Compare the installed version with release.txt and confirm that saves still load.
- Consider signing and opt-in automatic updates separately before public distribution. No installer has been implemented yet.

## Automated Git-derived versioning

Authorized and implemented December 18, 2026. This replaced the manual v0001 numbering. Keep Tinmandesign copyright and the lower-right title placement.

### Requested components

1. `Assets/Editor/AutoVersionBuilder.cs`: implement `IPreprocessBuildWithReport`; run before every Unity build. Execute Git through `System.Diagnostics.Process` with a working directory inside the project repository, supporting Git for Windows and Unix. Run `git describe --tags --long --always`. For tag `v0.2.0` plus five commits, resolve `0.2.0.5`; at the tag use `0.2.0.0`. With no tags, use `0.0.0.<total_commit_count>`. Obtain total count with `git rev-list --count HEAD`. Set `PlayerSettings.bundleVersion`, `PlayerSettings.Android.bundleVersionCode`, and `PlayerSettings.iOS.buildNumber` (the latter two from total commit count). Log the resolved version.
2. Generate `Assets/Resources/BuildVersion.txt` (or an equivalent ScriptableObject) containing the resolved version and `git rev-parse --short HEAD`. Add generated content to `.gitignore`. Add `Assets/Scripts/Core/GameVersion.cs`, a lightweight static runtime loader exposing `GameVersion.Current`, for example `v0.2.0.5 (a1b2c3d)`. Wire the title UI to it without adding a "Game Version" prefix.
3. Add `Tools/Versioning/Sync Version Now`, calling the same update logic as the build hook.
4. If Git is unavailable, commands fail, or the project is outside a repository, warn and preserve the existing bundleVersion rather than failing the build. Runtime fallback must work without a resource or known hash and must not display stale commit metadata.

### Integration and implementation considerations

- Update `tools/package_campaign.py`, which currently accepts only v followed by digits, to accept the new dotted version and optional hash. ZIP names, release.txt, runtime resource and title must agree with the actual built binary.
- The requested four-component version is a Git-derived build version, rather than strict three-component SemVer. Keep the requested display; validate platform-specific store version requirements before mobile distribution.
- Use a no-shell process, redirected output/error, a timeout and checked exit codes. Parse only recognized version tags; handle other tags with a documented warning/fallback. Do not create or move tags automatically.
- Total commit count is not necessarily monotonic across branches or rewritten history. Check Android/iOS release-number constraints before publishing; do not silently claim store compatibility from commit count alone.
- Ensure generated resource import completes before build content collection. Handle its Unity .meta intentionally (stable tracked metadata or ignore both generated files), avoiding new untracked metadata after every build.
- Ignoring the generated resource does not prevent PlayerSettings changes from dirtying ProjectSettings.asset. For automatic builds, consider restoring original settings after the build; manual Sync should intentionally persist them. Document the chosen behavior, including failed builds.
- Account for shallow clones/missing tags in CI and projects whose Git root is above the Unity project. Preserve product/company identity and save paths.

### Acceptance checks when implemented

Test exact tag, commits after tag, no tags, missing Git, outside repository, malformed/non-version tag, paths with spaces, Windows and Unix invocation, missing runtime resource, and a build followed by packaging. Confirm the same version/hash in the title, resource and release marker; verify repository cleanliness and mobile build-number limitations. The original request was notes-only; implementation was subsequently authorized (see outcome below).

## Implementation outcome

AutoVersionBuilder runs on every Unity build and offers Tools/Versioning/Sync Version Now. GameVersion.Current reads the generated resource; title uses it. The post-build hook writes release.txt only on success. Packaging uses that marker and supports both the former v0001 archive and dotted Git versions with a commit hash. No new executable or ZIP was requested for this update.

Automatic sync intentionally persists PlayerSettings (bundle version and mobile build numbers); those tracked settings can change. Generated resource and .meta are ignored. This replaces the earlier manual increment instruction. Git history must contain new commits/tags for the derived version to change; uncommitted edits share the current commit's identifier.

Git calls trust only the enclosing project repository for that one process, addressing Windows ownership differences without changing global Git settings. Git errors preserve the existing bundle version and clear the resource's hash. Use full history for releases; shallow repositories log a warning. The four-part bundle version and commit-count mobile build numbers still require store-specific review before mobile publishing.

Windows Unity checks cover real isolated repositories (paths with spaces), no tags, exact tag, commits after a tag, invalid-tag parsing, missing Git, outside-repository errors and runtime formatting/fallback. Unix uses the same no-shell process API, but has not been executed on a Unix host here.
