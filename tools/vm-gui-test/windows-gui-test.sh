#!/bin/bash
# Runs on the host: drives the AvaloniaMdi sample on the Windows test VM's desktop with real input injected by
# Hyper-V (synthetic mouse and keyboard; hv-input.ps1), checking each step against the sample's state file over SSH.
set -u
HERE=$(cd "$(dirname "$0")" && pwd -W)
# Opt-in maintainer tooling: needs tools/vm-gui-test/vm.env (see vm.env.example and README.md).
source "$(dirname "$0")/windows.sh" || exit 1
OUT=${MDI_VM_OUT:-$(pwd)/vm-gui-test-output}
mkdir -p "$OUT/shots-windows"
rm -f "$OUT"/shots-windows/*.png
fails=0
hv() { powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$HERE/hv-input.ps1" -Vm "$MDI_WIN_VM" -Steps "$1" >/dev/null || { echo "hv-input failed: $1"; exit 2; }; sleep 0.8; }
state() { vmssh 'Get-Content C:\Test\mdi\state.json' | tr -d '\r' > "$OUT/state-win.json"; }
q() { python -I -c "import json,sys; s=json.load(open(sys.argv[2])); w={x['title']:x for x in s['windows']}; print(eval(sys.argv[1]))" "$1" "$OUT/state-win.json"; }
check() { state; local got; got=$(q "$2"); if [ "$got" = "$3" ]; then echo "PASS $1 ($got)"; else echo "FAIL $1: expected $3, got $got"; fails=$((fails+1)); fi; }
shot() { powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$HERE/hv-shot.ps1" -Vm "$MDI_WIN_VM" -Out "$OUT/shots-windows/$1.png" >/dev/null; }
pt() { state; q "$1"; }
titlept() { pt "(lambda t: f'{t[0]+60},{t[1]+t[3]//2}')(w['$1']['titleBarScreen'])"; }
btn() { pt "(lambda t: f'{t[0]+t[2]-$2},{t[1]+t[3]//2}')(w['$1']['titleBarScreen'])"; }
click() { hv "move:$1;wait:150;click"; }
drag() { local x=${1%,*} y=${1#*,} s="move:$1;wait:150;down"; for k in 1 2 3 4 5; do s="$s;move:$(( x + $2 * k / 5 )),$(( y + $3 * k / 5 ))"; done; hv "$s;up"; }

vmdesk 'C:\Test\mdi\win-start-sample.ps1' '' 120
shot 01-start
check "three windows open" "len(s['windows'])" 3
check "last opened is active" "w['Document 3']['active']" True

click "$(titlept 'Document 1')"
check "click activates Document 1" "w['Document 1']['active']" True

state; L=$(q "w['Document 1']['left']"); T=$(q "w['Document 1']['top']")
drag "$(titlept 'Document 1')" 200 120
check "drag moves Document 1 right" "round(w['Document 1']['left'] - $L)" 200
check "drag moves Document 1 down" "round(w['Document 1']['top'] - $T)" 120
shot 02-dragged

state; W=$(q "w['Document 1']['width']"); H=$(q "w['Document 1']['height']")
drag "$(pt "(lambda r: f'{r[0]+r[2]-3},{r[1]+r[3]-3}')(w['Document 1']['screen'])")" 90 60
check "corner drag widens" "round(w['Document 1']['width'] - $W)" 90
check "corner drag heightens" "round(w['Document 1']['height'] - $H)" 60
shot 03-resized

click "$(btn 'Document 1' 28)"
check "maximize button" "w['Document 1']['state']" Maximized
check "maximized fills desktop" "(round(w['Document 1']['width']), round(w['Document 1']['height'])) == tuple(round(v) for v in s['desktop'])" True
shot 04-maximized
click "$(btn 'Document 1' 28)"
check "restore button" "w['Document 1']['state']" Normal
check "restore keeps size" "round(w['Document 1']['width'] - $W)" 90

click "$(titlept 'Document 1')"
hv "move:$(titlept 'Document 1');wait:100;click;wait:80;click"
check "double-click title maximizes" "w['Document 1']['state']" Maximized
hv "move:$(titlept 'Document 1');wait:100;click;wait:80;click"
check "double-click title restores" "w['Document 1']['state']" Normal

click "$(btn 'Document 2' 44)"
check "minimize button" "w['Document 2']['state']" Minimized
shot 05-minimized

state; BEFORE=$(q "[t for t,x in w.items() if x['active']][0]")
hv "combo:17+9"   # Ctrl+Tab
check "ctrl+tab moves activation off $BEFORE" "[t for t,x in w.items() if x['active']] not in ([], ['$BEFORE'])" True

click "$(btn 'Document 3' 10)"
check "close button" "'Document 3' in w" False
check "two windows left" "len(s['windows'])" 2

hv "combo:17+78"  # Ctrl+N
check "ctrl+n opens Document 4" "'Document 4' in w and w['Document 4']['active']" True
hv "combo:17+115" # Ctrl+F4
check "ctrl+f4 closes Document 4" "'Document 4' in w" False
shot 06-end

vmssh 'Get-Process JayCo413.AvaloniaMdi.Sample -EA SilentlyContinue | Stop-Process -Force'
echo "failures: $fails"
