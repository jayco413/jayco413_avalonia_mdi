# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- The real-desktop VM GUI test now uses the shared vm-gui-test harness: `tools/vm-gui-test` holds only its
  `vm-gui-test.json` (build, start, steps) and a README; the copied scripts are gone, and no machine names, hosts
  or paths are built in.
- Test and CI dependencies: Microsoft.NET.Test.Sdk 18.13.0, actions/checkout v7, actions/setup-dotnet v6,
  actions/upload-artifact v7.

## [1.0.0] - 2026-12-12

### Added

- First version: `MdiDesktop`, `MdiWindow`, `MdiLayout`, the default theme, UI Automation names for windows and
  caption buttons, a sample app, headless tests (layout, pointer and keyboard interaction, Skia rendering), and
  real-desktop GUI test scripts for Windows and Ubuntu test VMs.
- Open-source packaging: MIT license, contributing/security/conduct docs, package icon, readme and SourceLink in the
  package, symbol package (`.snupkg`), CI on every push and pull request, and a tag-triggered release workflow.

[Unreleased]: https://github.com/jayco413/jayco413_avalonia_mdi/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/jayco413/jayco413_avalonia_mdi/releases/tag/v1.0.0
