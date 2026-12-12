# JayCo413.AvaloniaMdi

[![CI](https://github.com/jayco413/jayco413_avalonia_mdi/actions/workflows/ci.yml/badge.svg)](https://github.com/jayco413/jayco413_avalonia_mdi/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/jayco413/jayco413_avalonia_mdi/blob/master/LICENSE)

Classic MDI (multiple-document interface) windows for [Avalonia](https://avaloniaui.net/) 12: document windows that
live inside your main window, with title bars you drag, edges you resize, minimize/maximize/close buttons, cascade and
tile, and Ctrl+Tab / Ctrl+F4. The package is a desktop panel and a window control
that run anywhere Avalonia runs (tested on Windows and Linux; macOS is expected to work but is untested).

![Three cascaded MDI document windows in the sample app](https://raw.githubusercontent.com/jayco413/jayco413_avalonia_mdi/master/docs/images/sample.png)

## Why

Avalonia has no multiple-document interface. Docking libraries solve a different problem (tabs and panes); this one
gives you real overlapping child windows, the way classic MDI desktop apps work, as a small package that depends
only on `Avalonia` and that you restyle through resources instead of forking.

## Install

Requires an app targeting **.NET 10** (`net10.0` or later) and **Avalonia 12**.

```powershell
dotnet add package JayCo413.AvaloniaMdi
```

Until the package is on nuget.org, download the `.nupkg` from the
[GitHub Releases](https://github.com/jayco413/jayco413_avalonia_mdi/releases) page (or build it, see below), put it in a folder and add that folder as a
package source in your `nuget.config`.

## Packages

- `JayCo413.AvaloniaMdi`: `MdiDesktop` (the area the windows live in), `MdiWindow` (one document window), the pure
  layout math in `MdiLayout`, and a default theme with a late-1990s look (grey desktop, bevelled frames, gradient title
  bars) whose colors are all overridable resources.

## Quick start

```xml
<!-- App.axaml: merge the theme -->
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceInclude Source="avares://JayCo413.AvaloniaMdi/Themes/MdiTheme.axaml" />
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>

<!-- MainWindow.axaml: put a desktop where the documents go -->
<mdi:MdiDesktop Name="Desktop" xmlns:mdi="using:JayCo413.AvaloniaMdi" />
```

```csharp
Desktop.Show(new MdiWindow { Title = "Report", Content = new ReportView() });
Desktop.Cascade();                              // or Tile(MdiTileOrientation.Vertical), CloseAll(), ActivateNext()
```

See the [user guide](https://github.com/jayco413/jayco413_avalonia_mdi/blob/master/User%20Documentation/USER_DOCUMENTATION.md) for the full API, theming and
keyboard shortcuts, and [`samples/JayCo413.AvaloniaMdi.Sample`](https://github.com/jayco413/jayco413_avalonia_mdi/tree/master/samples/JayCo413.AvaloniaMdi.Sample)
for a runnable demo (`dotnet run --project samples/JayCo413.AvaloniaMdi.Sample`).

## Build from source

Requirements: the [.NET 10 SDK](https://dotnet.microsoft.com/download) on Windows, Linux or macOS.

```powershell
dotnet build .\JayCo413.AvaloniaMdi.slnx -c Release
dotnet test .\JayCo413.AvaloniaMdi.slnx -c Release
dotnet pack .\src\JayCo413.AvaloniaMdi -c Release -o .\nupkgs
```

The tests run on Avalonia's headless platform with Skia, so they need no display; they pass on Windows and Linux.
Optionally, `tools/vm-gui-test` drives the sample on real Windows and Ubuntu desktops (test VMs) with real mouse and
keyboard input, through the shared [vm-gui-test](https://github.com/jayco413/jayco413_vm_gui_test) harness; see its
README.

## Contributing

Contributions are welcome. See [CONTRIBUTING.md](https://github.com/jayco413/jayco413_avalonia_mdi/blob/master/CONTRIBUTING.md) and the
[Code of Conduct](https://github.com/jayco413/jayco413_avalonia_mdi/blob/master/CODE_OF_CONDUCT.md). Report security issues privately as described in
[SECURITY.md](https://github.com/jayco413/jayco413_avalonia_mdi/blob/master/SECURITY.md). Changes are listed in [CHANGELOG.md](https://github.com/jayco413/jayco413_avalonia_mdi/blob/master/CHANGELOG.md).

## License

[MIT](https://github.com/jayco413/jayco413_avalonia_mdi/blob/master/LICENSE) © Slade Digital, LLC
