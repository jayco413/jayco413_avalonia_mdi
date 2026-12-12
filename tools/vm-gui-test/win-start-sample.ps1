# Runs on the Windows test VM's desktop: (re)starts the AvaloniaMdi sample with its state file, at 0,0 1000x700.
param([string]$App = 'C:\Test\mdi\sample\JayCo413.AvaloniaMdi.Sample.exe', [string]$State = 'C:\Test\mdi\state.json')
Add-Type -Namespace Mdi -Name Win -MemberDefinition @'
[DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
[DllImport("user32.dll")] public static extern bool SetForegroundWindow(System.IntPtr h);
[DllImport("user32.dll")] public static extern bool SetWindowPos(System.IntPtr h, System.IntPtr after, int x, int y, int cx, int cy, uint flags);
'@
[Mdi.Win]::SetProcessDPIAware() | Out-Null
Get-Process JayCo413.AvaloniaMdi.Sample -ErrorAction SilentlyContinue | Stop-Process -Force
Remove-Item $State -ErrorAction SilentlyContinue
$env:MDI_SAMPLE_STATE = $State
$p = Start-Process $App -PassThru
for ($i = 0; $i -lt 120 -and -not (Test-Path $State); $i++) { Start-Sleep -Milliseconds 250 }
Start-Sleep -Seconds 1
$p.Refresh()
[Mdi.Win]::SetWindowPos($p.MainWindowHandle, [IntPtr]::Zero, 0, 0, 1000, 700, 0x40) | Out-Null
[Mdi.Win]::SetForegroundWindow($p.MainWindowHandle) | Out-Null
Start-Sleep -Seconds 1
"started $($p.Id)"
