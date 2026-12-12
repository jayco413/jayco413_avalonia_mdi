# Implementation plan: JayCo413.AvaloniaMdi 1.0.0

## Request

The user is building an Avalonia GUI for Blu Ray Maker Pro 9000 based on the owner's earlier WinForms app ("I love how the
tool bars and window in window parts work") and wanted it to run on Linux too. Avalonia has no MDI. The user's
direction: "if you're going to build your own MDI support then make it a separate repo, isolated for reuse with other
things, and set it up as a nuget package similar to our datamanager". Later: "make sure to do GUI testing on both
windows and linux using our two test VMs".

## Scope

- [Model: anthropic/claude-opus-5-5] Repository set up like JayCo413.DataManager: `Directory.Build.props` version,
  local `nupkgs` packing, `AGENTS.md`/`CLAUDE.md`, project guidelines, user documentation, MIT license (the user can
  ask for a proprietary license instead).
- [Model: anthropic/claude-opus-5-5] `MdiDesktop` (panel: show, activate, z-order, cascade, tile, minimized parking,
  keep-reachable on resize, Ctrl+Tab/Ctrl+Shift+Tab/Ctrl+F4), `MdiWindow` (title bar drag, eight resize parts,
  minimize/maximize/restore/close with cancellable Closing, double-click maximize, activation events), `MdiLayout`
  (pure math), default theme, automation peer.
- [Model: anthropic/claude-opus-5-5] Tests: headless layout, interaction, automation and Skia pixel tests; sample app;
  real-desktop GUI tests on both test VMs.

No delegation: all work was done in the main session.

## Decisions

- Classic MDI over a docking layout (Dock.Avalonia), because the user asked for that app's window-in-window model.
- `global.json` floor lowered from 10.0.404 to 10.0.100 (latest feature band) so the Ubuntu VM's distribution SDK
  (10.0.116) can build the repository.
- Minimizing the active window activates the front-most open window (classic MDI behavior; found when the Skia test's
  screenshot showed a minimized window still drawn as active).
- Windows GUI input goes through Hyper-V's synthetic mouse and keyboard from the host: `SendInput` inside the guest is
  ignored with no console attached (confirmed again in this work: 0 of 12 real-input steps took effect), while Hyper-V
  injection works with no window on the host.

## Validation (2026-12-12)

- Host (Windows 11, SDK 10.0.405): `dotnet build JayCo413.AvaloniaMdi.slnx` 0 warnings, 0 errors; tests 50 passed.
- Ubuntu 24.04 VM (SDK 10.0.116): build 0 warnings; tests 50 passed (including the Skia rendering test).
- Windows 11 VM (no .NET installed): self-contained test executable, 50 passed, 0 failed.
- Ubuntu VM real desktop, `linux-gui-test.sh`, xdotool input: 16 of 16 checks passed (click to activate, title drag
  +200/+120, corner resize +90/+60, maximize fills the desktop, restore keeps the size, minimize, Ctrl+Tab, close
  button, Ctrl+N). First runs failed because the GNOME session was locked (screenshot showed the lock screen);
  `ubuntu-unlock.sh` fixed that and the test now refuses to run when the sample isn't the active window. Avalonia logs
  that the llvmpipe OpenGL renderer is blacklisted and uses software rendering (no GPU in the VM).
- Windows 11 VM real desktop, `windows-gui-test.sh`, Hyper-V input: 19 of 19 checks passed (the Linux list plus
  title-bar double-click maximize/restore and Ctrl+F4).
- Screenshots of both runs were inspected; the theme renders the same on both systems.
