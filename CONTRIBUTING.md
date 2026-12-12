# Contributing to JayCo413.AvaloniaMdi

Thanks for your interest in improving JayCo413.AvaloniaMdi! Bug reports, ideas, documentation fixes and code are all welcome.
By participating you agree to follow the [Code of Conduct](CODE_OF_CONDUCT.md).

## Reporting bugs and requesting features

- Search the [existing issues](https://github.com/jayco413/jayco413_avalonia_mdi/issues) first.
- Use the issue templates; include the package version, the Avalonia version, your operating system and exact steps to reproduce.
- Security problems: **do not** open an issue; follow [SECURITY.md](SECURITY.md).

## Development setup

- Windows, Linux or macOS
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (the exact feature band is pinned in `global.json`)
- Any editor; Visual Studio 2026, Rider and VS Code with C# Dev Kit all work.

```powershell
dotnet build JayCo413.AvaloniaMdi.slnx -c Release
dotnet test JayCo413.AvaloniaMdi.slnx -c Release
dotnet pack src/JayCo413.AvaloniaMdi -c Release -o nupkgs
```

The tests run on Avalonia's headless platform with Skia and need no display. `samples/JayCo413.AvaloniaMdi.Sample`
is a runnable demo for trying changes by hand. Public types start with `Mdi`, every public member needs XML
documentation, and colors belong in `Themes/MdiTheme.axaml` as `Mdi*` resources.

The build treats warnings as errors; please keep it at zero warnings.

## Branches and pull requests

- `master` holds released code; `develop` is the integration branch and the target for pull requests.
- Create a branch named `feature/<short-name>` (or `fix/<short-name>`) from `develop`.
- Keep pull requests focused on one change, add or update tests for behavior changes, and update
  `README.md` / `CHANGELOG.md` (under **Unreleased**) when user-visible behavior changes.
- CI must be green before a pull request is merged.
- Code style follows `.editorconfig`; match the surrounding code.

## Releases

Maintainers release by bumping `Version` in `Directory.Build.props`, merging `develop` into `master` through a
release pull request and pushing a `vX.Y.Z` tag on `master`; the release workflow packs the package, pushes it to
nuget.org and attaches it to a GitHub Release. Versions follow [Semantic Versioning](https://semver.org/).

## License

By contributing you agree that your contributions are licensed under the project's [MIT License](LICENSE).
