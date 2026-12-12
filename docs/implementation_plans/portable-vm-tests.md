# Portable, opt-in VM GUI tests and dependency updates

## Objective

Apply the owner's VM rules from the December 2026 reorganization (`_reorg/decisions.md`): the repository must work
cloned on someone else's computer, VM names/hosts/paths are configuration only, VM tests are opt-in and documented,
no credentials in the repo, and VM testing needs no elevation. Also take the Dependabot updates that build cleanly.
Must land before the repository is made public.

## Branch and workspace

- Branch: `feature/portable-vm-tests` from `develop`.
- Workspace: the repository's own `vm-gui-test-output/` (git-ignored) for VM output.

## Applicability Summary

- [x] Applicable - `AGENTS.md`: followed; unchanged (shared-guideline references are handled by another agent).
- [x] Applicable - `CHECKIN_GUIDELINES.md`: feature -> develop PR, review, then release -> master and sync-back.
- [x] Not applicable - `MODEL_DELEGATION_GUIDELINES.md`: OpenCode delegation unavailable in this Claude Code session (tooling limitation).
- [x] Applicable - `IMPLEMENTATION_PLAN_GUIDELINES.md`: this file.
- [x] Not applicable - `CSHARP_GUIDELINES.md`: no C# changes.
- [x] Not applicable - `DESKTOP_WPF_GUIDELINES.md`, `JAVA_DESKTOP_GUIDELINES.md`: no WPF/Java.
- [x] Not applicable - `DOTNET_PROJECT_METADATA_GUIDELINES.md`: package metadata unchanged; test-only package bump.
- [x] Not applicable - `JAVASCRIPT_GUIDELINES.md`, `CSS_GUIDELINES.md`, `HTML_FRONTEND_GUIDELINES.md`, `WEB_DEVELOPMENT_GUIDELINES.md`: no web code.
- [x] Not applicable - `DATABASE_GUIDELINES.md`, `SAVE_FILE_GUIDELINES.md`, `WINDOWS_INSTALLER_GUIDELINES.md`: not touched.
- [x] Not applicable - `SOLUTION_STRUCTURE_GUIDELINES.md`: no solution changes.
- [x] Applicable - `USER_DOCUMENTATION_GUIDELINES.md`: `tools/vm-gui-test/README.md` rewritten; README points to it.
- [x] Applicable - `Project Specific Guidelines/AVALONIAMDI_PACKAGE_GUIDELINES.md`: VM-test rule updated.

## Checklist

- [x] [Model: anthropic/claude-opus-5-5] `config.sh` + `vm.env.example` (git-ignored `vm.env`); `ubuntu.sh`/`windows.sh` require settings and fail with a clear message.
- [x] [Model: anthropic/claude-opus-5-5] `windows-gui-test.sh` no longer sources another repository's helper; `hv-input.ps1`/`hv-shot.ps1` take a mandatory `-Vm`.
- [x] [Model: anthropic/claude-opus-5-5] Guest helper `guest/run-on-desktop.ps1` vendored (same owner, MIT) and generalized to the SSH user.
- [x] [Model: anthropic/claude-opus-5-5] `ubuntu-unlock.sh`: no `sudo`; unlocks the current user's own sessions.
- [x] [Model: anthropic/claude-opus-5-5] README / tools README / package guideline / CHANGELOG updated; no hostnames, VM names or machine paths left outside historical plans.
- [x] [Model: anthropic/claude-opus-5-5] Dependency updates: Test SDK 18.13.0, checkout v7, setup-dotnet v6, upload-artifact v7. xunit.v3 4.x / runner 4.x declined (needs Microsoft.Testing.Platform + new `dotnet test` mode; build fails on obsolete API) and ignored for majors in Dependabot.
- [ ] [Model: anthropic/claude-opus-5-5] PR, review, merge, release to master, sync-back.

## Code paths and validation

| Path | Verification |
|---|---|
| `tools/vm-gui-test/*.sh` | `bash -n` all scripts; unconfigured run exits 1 with the missing-settings message; configured `source ubuntu.sh` defines helpers |
| `tools/vm-gui-test/*.ps1` | parameter change only (mandatory `-Vm`), reviewed |
| VM end-to-end run | Not run: the VMs are being moved by another agent and must not be touched; recorded as pending for the next release check |
| Test SDK / Actions bumps | `dotnet build -c Release --no-incremental` 0 warnings; `dotnet test` 50 passed; CI on the PR |

## Deviations

- Dependabot PRs for xunit.v3 4.0.4 and xunit.runner.visualstudio 4.0.2 are closed instead of merged (see checklist).

## Lessons Learned

- xunit v3 4.x drops VSTest support on .NET 10 SDK; upgrading needs the Microsoft.Testing.Platform `dotnet test`
  opt-in and a check that Avalonia.Headless.XUnit supports it. Kept in this plan and in `.github/dependabot.yml`.

## Commits / PRs

- Recorded below.
