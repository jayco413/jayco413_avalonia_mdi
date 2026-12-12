# OSS packaging: JayCo413.AvaloniaMdi

## Objective

Make `jayco413/jayco413_avalonia_mdi` a properly packaged, public, MIT-licensed open-source project and a
nuget.org-ready package (December 2026 repo reorganization; notes kept in the maintainer's
reorganization folder): history secret scan, trademark review, OSS community files,
NuGet metadata (readme, icon, SourceLink, symbols, XML docs), CI, a tag-triggered release workflow that pushes to
nuget.org through Trusted Publishing (public repository only), promotion to `master`, and the visibility flip.
Publishing to nuget.org was held for an owner decision; the owner later approved it (Trusted Publishing from the release workflow, see the checklist).

## Branch and workspace

- Branch: `feature/initial-mdi-package` (already holds the library; `develop` and `master` were still at the
  initial commit). Packaging is added to the same branch so the library and its packaging are reviewed and promoted
  as one feature.
- Workspace: the maintainer's per-solution scratch folder (outside the repository).

## Applicability Summary

- [x] Applicable - `AGENTS.md`: followed; unchanged.
- [x] Applicable - `CHECKIN_GUIDELINES.md`: feature -> develop PR with independent reviewer-agent review, then release -> master and sync-back (Promote-DevelopToMaster.ps1, one feature).
- [x] Not applicable - `MODEL_DELEGATION_GUIDELINES.md`: OpenCode Task-tool delegation is not available in this Claude Code session; recorded as a tooling limitation. Independent review uses a separate Claude subagent (Sonnet).
- [x] Applicable - `IMPLEMENTATION_PLAN_GUIDELINES.md`: this file.
- [x] Applicable - `CSHARP_GUIDELINES.md`: XML documentation only, if any is missing; no behavior change.
- [x] Not applicable - `DESKTOP_WPF_GUIDELINES.md`: Avalonia library, no WPF.
- [x] Not applicable - `JAVA_DESKTOP_GUIDELINES.md`: no Java.
- [x] Applicable - `DOTNET_PROJECT_METADATA_GUIDELINES.md`: package metadata, SourceLink, symbols, repository URLs.
- [x] Not applicable - `JAVASCRIPT_GUIDELINES.md`, `CSS_GUIDELINES.md`, `HTML_FRONTEND_GUIDELINES.md`, `WEB_DEVELOPMENT_GUIDELINES.md`: no web code.
- [x] Not applicable - `DATABASE_GUIDELINES.md`: no database.
- [x] Applicable - `USER_DOCUMENTATION_GUIDELINES.md`: README/User Documentation updated for consuming from nuget.org/GitHub Releases.
- [x] Not applicable - `SAVE_FILE_GUIDELINES.md`: no save files.
- [x] Applicable - `SOLUTION_STRUCTURE_GUIDELINES.md`: workflow YAML added to the `/Pipelines/` solution folder.
- [x] Not applicable - `WINDOWS_INSTALLER_GUIDELINES.md`: library, no installer.
- [x] Applicable - `Project Specific Guidelines/AVALONIAMDI_PACKAGE_GUIDELINES.md`: publishing section updated (CI pack, GitHub Releases, nuget.org on tag).

## Checklist

- [x] [Model: anthropic/claude-opus-5-5] gitleaks full-history scan (all refs) + manual grep: no secrets.
- [x] [Model: anthropic/claude-opus-5-5] Trademark review: no third-party product branding; generic MDI wording kept; "AOL4Emu" references in the initial plan generalized.
- [x] [Model: anthropic/claude-opus-5-5] Generalize hard-coded user-profile paths in `tools/vm-gui-test`.
- [x] [Model: anthropic/claude-opus-5-5] Community files: CONTRIBUTING, SECURITY, CODE_OF_CONDUCT, .editorconfig, issue/PR templates, Dependabot.
- [x] [Model: anthropic/claude-opus-5-5] NuGet metadata: fix repository URLs, icon, SourceLink, symbols, readme, tags; pack and inspect.
- [x] [Model: anthropic/claude-opus-5-5] CI (build, test, pack) and release (tag -> pack -> guarded nuget.org push -> GitHub Release) workflows.
- [x] [Model: anthropic/claude-opus-5-5] PR to develop, review, merge; promote to master (later post-merge independent review fixed in the release-hardening, public AGENTS.md, portability-pattern and Trusted Publishing PRs).
- [x] [Model: anthropic/claude-opus-5-5] Republish with a fresh single-commit history (owner decision: the old history contained internal details; full history, PR and issue exports archived privately; old GitHub repository deleted and recreated under the same name).
- [x] [Model: anthropic/claude-opus-5-5] CI green on the new repository (independent review of #1 and #3, release #4, sync-back #5); gitleaks, author and portability checks on every commit; flip public; enable secret scanning, push protection, Dependabot alerts/updates, private vulnerability reporting.
- [x] [Model: anthropic/claude-opus-5-5] Tag `v1.0.0` on `master` after inspecting the packed `.nupkg`/`.snupkg`; release run 49036696582 pushed the package and symbols to nuget.org through Trusted Publishing (no stored API key) and created the GitHub Release.

## Code paths and validation

| Path | Verification |
|---|---|
| `src/JayCo413.AvaloniaMdi/*.csproj`, `Directory.Build.props` (metadata only) | `dotnet build`/`test`/`pack -c Release`, 0 warnings; nupkg/snupkg inspected |
| `tools/vm-gui-test/*.sh` (path generalization only) | `bash -n` syntax check; no VM run (behavior unchanged, VMs not touched) |
| `.github/workflows/*.yml` | GitHub Actions run on the PR (CI); release workflow reviewed, not triggered (no tag created) |

## Validation record

Affected areas: package metadata/build configuration, documentation, CI configuration, test-VM shell scripts
(paths only). No library source changed.

- `dotnet build JayCo413.AvaloniaMdi.slnx -c Release --no-incremental`: 0 warnings, 0 errors (SDK 10.0.405).
- `dotnet test JayCo413.AvaloniaMdi.slnx -c Release`: 50 passed.
- `dotnet pack src/JayCo413.AvaloniaMdi -c Release`: nupkg contains `lib/net10.0` dll + XML docs (99 members),
  `README.md`, `icon.png`, MIT license expression, project/repository URLs and the repository commit; snupkg contains
  the portable PDB with a SourceLink map to `raw.githubusercontent.com/jayco413/jayco413_avalonia_mdi/<commit>/*`.
- `meziantou.validate-nuget-package` (CI-mode pack, `-p:ContinuousIntegrationBuild=true`): only "URL not accessible"
  findings while the repo is private and the commit unpushed, plus one known limitation: Avalonia's XAML compiler
  writes the absolute path of `Themes/MdiTheme.axaml` into the PDB (no PathMap support in Avalonia 12.2.1 build
  targets). Not a nuget.org blocker.
- `bash -n` on `tools/vm-gui-test/windows-gui-test.sh` and `ubuntu.sh`: OK. VM GUI tests not re-run: no behavior
  change, and the shared VMs are left alone.

The local `nupkgs/` folder was cleared and re-packed (same 1.0.0 code, new metadata); it is git-ignored and was
never committed.

## Deviations

- Packaging was added to `feature/initial-mdi-package` instead of a separate branch, so `develop`/`master` (still at
  the initial commit) receive the library and its packaging in one reviewed feature.
- Release workflow does not override `Version` from the tag; it fails if the tag and `Directory.Build.props` differ,
  so the version stays single-sourced per the package guideline.

## Lessons Learned

None found.

## Commits / PRs

- Recorded as they are created.
