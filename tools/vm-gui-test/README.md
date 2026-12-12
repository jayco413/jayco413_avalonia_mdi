# Real-desktop GUI tests (optional)

The headless tests (`dotnet test`) check the controls without a display, and they are all that the build and CI
need. The scripts here are **opt-in maintainer tooling**: they check the published sample on real desktops with real
input, on two virtual machines you provide. Nothing in this folder runs unless you configure it, and no machine
names, hosts, paths or credentials are stored in the repository.

| Guest | Desktop | Input |
|---|---|---|
| Ubuntu 24.04 (or similar) | GNOME on X11, `xdotool`, .NET 10 SDK, OpenSSH server | `xdotool` through the X server |
| Windows 10/11 on Hyper-V | a signed-in user, OpenSSH server; no .NET needed | Hyper-V synthetic mouse and keyboard from the host |

The sample writes each window's title, state, active flag and on-screen rectangles to the file named by
`MDI_SAMPLE_STATE`; the scripts aim input from it and check every step against it.

## Configure

1. Copy `vm.env.example` to `vm.env` in this folder (it is git-ignored) and fill in:
   `MDI_VM_SSH_KEY` (private key for both guests, kept outside the repository), optional `MDI_VM_KNOWN_HOSTS`,
   `MDI_UBUNTU_HOST` (`user@host`), `MDI_WIN_VM` (Hyper-V VM name), `MDI_WIN_HOST` (`user@host`), optional
   `MDI_VM_OUT` (host output folder; default `./vm-gui-test-output`). Environment variables work too.
2. Guests: install the OpenSSH server with key authentication for that key, and keep a user signed in to the
   desktop (the same user as the SSH user). On Windows, create `C:\Test` and copy `guest/run-on-desktop.ps1` to
   `C:\Test\run-on-desktop.ps1`; it starts the sample in the desktop session, which SSH sessions do not have.
3. Host (Windows, one time): the user running the Windows test must be a member of the local **Hyper-V
   Administrators** group (adding yourself needs an administrator once:
   `Add-LocalGroupMember -Group 'Hyper-V Administrators' -Member $env:USERNAME`, then sign out and in). The tests
   themselves never ask for elevation.

The scripts stop with a message naming any missing setting.

## Ubuntu

```bash
source tools/vm-gui-test/ubuntu.sh
tar --exclude=bin --exclude=obj --exclude=nupkgs --exclude=.git -czf /tmp/src.tgz -C .. "$(basename "$PWD")"
ussh 'rm -rf ~/mdi && mkdir -p ~/mdi/src'; uput /tmp/src.tgz '~/mdi/'; uput tools/vm-gui-test/linux-gui-test.sh '~/mdi/'; uput tools/vm-gui-test/ubuntu-unlock.sh '~/mdi/'
ussh 'cd ~/mdi/src && tar xzf ../src.tgz --strip-components=1 && dotnet test tests/JayCo413.AvaloniaMdi.Tests'
ussh 'cd ~/mdi/src && dotnet publish samples/JayCo413.AvaloniaMdi.Sample -c Release -r linux-x64 --self-contained -o ~/mdi/sample'
ussh 'bash ~/mdi/ubuntu-unlock.sh && bash ~/mdi/linux-gui-test.sh ~/mdi/sample/JayCo413.AvaloniaMdi.Sample'
```

`ubuntu-unlock.sh` unlocks the session and turns off GNOME's idle lock: a locked screen swallows all input. The test
also refuses to run if the sample isn't the active window. Screenshots land in `~/mdi/shots` in the VM.

## Windows

```bash
source tools/vm-gui-test/windows.sh
out=${MDI_VM_OUT:-$PWD/vm-gui-test-output}
dotnet publish tests/JayCo413.AvaloniaMdi.Tests -c Release -r win-x64 --self-contained -o "$out/win-tests"
dotnet publish samples/JayCo413.AvaloniaMdi.Sample -c Release -r win-x64 --self-contained -o "$out/win-sample"
cp tools/vm-gui-test/win-start-sample.ps1 "$out/win-sample/"
vmssh 'New-Item -ItemType Directory -Force C:\Test\mdi | Out-Null'
vmput "$out/win-tests" 'C:/Test/mdi/tests'; vmput "$out/win-sample" 'C:/Test/mdi/sample'
vmput tools/vm-gui-test/win-start-sample.ps1 'C:/Test/mdi/win-start-sample.ps1'
vmssh '& C:\Test\mdi\tests\JayCo413.AvaloniaMdi.Tests.exe'
bash tools/vm-gui-test/windows-gui-test.sh
```

`SendInput` inside the guest does nothing while no Hyper-V console window is attached, so `hv-input.ps1` injects input
from the host through the Hyper-V WMI provider (`Msvm_SyntheticMouse`, `Msvm_Keyboard`; coordinates are guest screen
pixels), and `hv-shot.ps1` takes screenshots from the host (`GetVirtualSystemThumbnailImage`), so no console window
opens on the guest desktop. Screenshots land in `$MDI_VM_OUT/shots-windows`.
