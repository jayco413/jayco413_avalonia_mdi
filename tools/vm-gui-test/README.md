# Real-desktop GUI test (opt-in)

The headless tests (`dotnet test`) check the controls without a display, and they are all that the build and CI
need. This folder adds an **opt-in** check of the published sample on real Windows 11 and Ubuntu desktops, with real
mouse and keyboard input, using the shared harness
[vm-gui-test](https://github.com/jayco413/jayco413_vm_gui_test). Nothing here runs unless you set it up, and the
repository holds no VM names, hosts, paths or credentials: those are the harness's per-machine settings.

## One-time setup

Follow the harness's [setup guide](https://github.com/jayco413/jayco413_vm_gui_test/blob/master/docs/setup.md): one
elevated host step, then `vm create ubuntu` and `vm create windows` as a normal user. The tests never elevate.

## Run

```powershell
python -m pip install "vm-gui-test @ git+https://github.com/jayco413/jayco413_vm_gui_test@v0.1.0"
python -m vm_gui_test run tools/vm-gui-test/vm-gui-test.json              # both VMs
python -m vm_gui_test run tools/vm-gui-test/vm-gui-test.json --vm ubuntu  # one VM
```

The harness publishes the sample self-contained for each guest, restores each VM's clean checkpoint, copies the
sample in and starts it on the signed-in desktop with `MDI_SAMPLE_STATE` set. The sample then writes every window's
title, state, active flag and on-screen rectangles to that file; each step aims its input from it and checks the
result there. Input is Hyper-V synthetic mouse and keyboard on Windows (`SendInput` inside a guest does nothing
without a console window) and `xdotool` on Ubuntu (GNOME on Xorg).

Checks ([vm-gui-test.json](vm-gui-test.json)): three windows open with the last active; click activates; title-bar
drag moves; corner drag resizes; maximize fills the desktop and restore keeps the size; double-click on the title
maximizes and restores; minimize; Ctrl+Tab; close button; Ctrl+N; Ctrl+F4; no unhandled exceptions logged.

Screenshots and `result.json` land in `vm-gui-test-output/<vm>/` (git-ignored).
