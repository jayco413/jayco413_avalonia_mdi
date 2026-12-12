# Runs on the Windows test VM: runs a script in the signed-in user's desktop session (SSH sessions have no desktop)
# and prints its output. Copy it to C:\Test\run-on-desktop.ps1 in the guest; the SSH user must be the user signed in
# to the desktop.
# Usage: run-on-desktop.ps1 -Script C:\Test\something.ps1 [-Arguments '...'] [-TimeoutSeconds 300]
param([Parameter(Mandatory)][string]$Script, [string]$Arguments = '', [int]$TimeoutSeconds = 300)
$log = 'C:\Test\desktop-run.log'
$done = 'C:\Test\desktop-run.done'
Remove-Item $log, $done -ErrorAction SilentlyContinue
# The command goes in a script file (schtasks can't take nested quotes), started with a hidden window.
$wrapper = 'C:\Test\desktop-run.ps1'
Set-Content -Path $wrapper -Encoding utf8 -Value "& '$Script' $Arguments *> '$log'; New-Item '$done' | Out-Null"
$command = "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File $wrapper"
& schtasks.exe /Create /TN MdiDesktopRun /TR $command /SC ONCE /ST 23:59 /IT /RU $env:USERNAME /F | Out-Null
& schtasks.exe /Run /TN MdiDesktopRun | Out-Null
$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
while (-not (Test-Path $done) -and (Get-Date) -lt $deadline) { Start-Sleep -Milliseconds 500 }
if (Test-Path $log) { Get-Content $log }
if (-not (Test-Path $done)) { "TIMED OUT after $TimeoutSeconds s" }
