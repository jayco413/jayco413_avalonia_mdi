# AvaloniaMdi Package Guidelines

These rules are specific to the `JayCo413.AvaloniaMdi` repository.

## 1. Package boundaries

- The package depends on `Avalonia` only. No Fluent or Simple theme, no Desktop, no app-specific code: anything an app
  needs (toolbars, menus, document models) stays in the app.
- Layout math lives in `MdiLayout` as pure functions of rectangles and sizes, so it is unit-testable without a UI.
- The look lives in `Themes/MdiTheme.axaml`. Every color is a resource with an `Mdi*` key, and controls find their
  template parts by the `PART_*` names published as constants on `MdiWindow`; apps restyle by overriding resources or
  replacing the `ControlTheme`, never by forking the controls.

## 2. Naming

- Package ID, project, assembly and namespace: `JayCo413.AvaloniaMdi`.
- Public types start with `Mdi`.

## 3. Versioning and publishing

- The version is in `Directory.Build.props`. Bump it before packing any change; never repack different contents under
  an existing version.
- Build and test before packing. Pack locally with `dotnet pack .\src\JayCo413.AvaloniaMdi -c Release -o .\nupkgs`;
  `nupkgs/` is git-ignored build output and never committed.
- CI (`.github/workflows/ci.yml`) builds, tests and packs every push and pull request. Releasing is tag-driven: after
  the version bump reaches `master`, push a `vX.Y.Z` tag that matches `Version`; `.github/workflows/release.yml`
  tests, packs, attaches the `.nupkg`/`.snupkg` to a GitHub Release and, only when the repository is public, pushes to
  nuget.org through Trusted Publishing (GitHub OIDC; nuget.org policy for owner `jayco413`, this repository and
  `release.yml`; no stored API key). Publishing is permanent: never push a `v*` tag unless the release is intended.
- Until the package is on nuget.org, consumers use a local folder holding the released `.nupkg` as a package source
  (with package source mapping for `JayCo413.AvaloniaMdi`) and pin explicit versions.
- The package must build with 0 warnings (`TreatWarningsAsErrors`) and keep XML documentation on every public member.

## 4. Tests

- `tests/JayCo413.AvaloniaMdi.Tests` (xunit v3 + Avalonia.Headless.XUnit with Skia) covers layout math, pointer and
  keyboard interaction through the real templates, automation names and rendered pixels. Every behavior change gets a
  test there.
- Behavior a user can see (dragging, resizing, caption buttons, keyboard shortcuts) is also checked on real Windows
  and Ubuntu desktops before a release: `tools/vm-gui-test/vm-gui-test.json`, run by the shared vm-gui-test
  harness (pinned version, see that folder's README). VM names, hosts, keys and paths are the harness's per-machine
  settings, never committed; the build, headless tests and CI never depend on a VM, and nothing requests elevation. Record the results in
  the implementation plan; never claim a VM run that did not happen.
- `global.json` pins the floor of the .NET 10 SDK (10.0.100, latest feature band) so the Ubuntu distribution SDK
  (1xx band) and newer Windows SDKs both build the repository.
