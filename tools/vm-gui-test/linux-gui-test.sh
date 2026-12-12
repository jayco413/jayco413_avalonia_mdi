#!/bin/bash
# Runs on the Ubuntu VM: starts the AvaloniaMdi sample on the signed-in user's real X11 desktop and drives it with xdotool
# (real pointer and keyboard input through the X server), checking each step against the state the sample writes.
set -u
APP="$1"; OUT="${2:-$HOME/mdi/shots}"
mkdir -p "$OUT"; rm -f "$OUT"/*.png
eval "$(systemctl --user show-environment | grep -E '^(DISPLAY|XAUTHORITY)=' | sed 's/^/export /')"
STATE=/tmp/mdi-state.json; rm -f $STATE
pkill -f "^$APP" 2>/dev/null; sleep 1
systemd-run --user --unit=mdi-sample --collect -E DISPLAY="$DISPLAY" -E XAUTHORITY="$XAUTHORITY" -E MDI_SAMPLE_STATE=$STATE "$APP" >/dev/null 2>&1
for i in $(seq 60); do [ -s $STATE ] && python3 -c "import json,sys; sys.exit(0 if len(json.load(open('$STATE'))['windows'])==3 else 1)" 2>/dev/null && break; sleep 0.5; done
WID=$(xdotool search --onlyvisible --name "JayCo413.AvaloniaMdi sample" | tail -1)
xdotool windowactivate --sync "$WID" 2>/dev/null; xdotool windowmove "$WID" 0 0; xdotool windowsize "$WID" 1000 700; sleep 1.5

fails=0
q() { python3 - "$STATE" "$@" <<'PY'
import json, sys
s = json.load(open(sys.argv[1])); expr = sys.argv[2]
w = {x['title']: x for x in s['windows']}
print(eval(expr))
PY
}
check() { local got; got=$(q "$2"); if [ "$got" = "$3" ]; then echo "PASS $1 ($got)"; else echo "FAIL $1: expected $3, got $got"; fails=$((fails+1)); fi; }
shot() { import -window root "$OUT/$1.png"; }
settle() { sleep 0.8; }
# Caption button centres from the window's on-screen title bar: close, maximize, minimize from the right.
btn() { q "(lambda t: f'{t[0]+t[2]-$2} {t[1]+t[3]//2}')(w['$1']['titleBarScreen'])"; }
titlept() { q "(lambda t: f'{t[0]+60} {t[1]+t[3]//2}')(w['$1']['titleBarScreen'])"; }
click() { xdotool mousemove $1 $2; sleep 0.2; xdotool click 1; settle; }
drag() { xdotool mousemove $1 $2; sleep 0.2; xdotool mousedown 1; sleep 0.1
  for k in 1 2 3 4 5; do xdotool mousemove $(( $1 + $3 * k / 5 )) $(( $2 + $4 * k / 5 )); sleep 0.05; done
  xdotool mouseup 1; settle; }

shot 01-start
if ! xdotool search --onlyvisible --name "JayCo413.AvaloniaMdi sample" >/dev/null || [ "$(xdotool getactivewindow 2>/dev/null)" != "$WID" ]; then
  echo "FAIL the sample is not the active window on the desktop (screen locked?)"; pkill -f "^$APP"; exit 1; fi
check "three windows open" "len(s['windows'])" 3
check "last opened is active" "w['Document 3']['active']" True

click $(titlept 'Document 1')
check "click activates Document 1" "w['Document 1']['active']" True

L=$(q "w['Document 1']['left']"); T=$(q "w['Document 1']['top']")
drag $(titlept 'Document 1') 200 120
check "drag moves Document 1 right" "round(w['Document 1']['left'] - $L)" 200
check "drag moves Document 1 down" "round(w['Document 1']['top'] - $T)" 120
shot 02-dragged

W=$(q "w['Document 1']['width']"); H=$(q "w['Document 1']['height']")
drag $(q "(lambda r: f'{r[0]+r[2]-3} {r[1]+r[3]-3}')(w['Document 1']['screen'])") 90 60
check "corner drag widens" "round(w['Document 1']['width'] - $W)" 90
check "corner drag heightens" "round(w['Document 1']['height'] - $H)" 60
shot 03-resized

click $(btn 'Document 1' 28)
check "maximize button" "w['Document 1']['state']" Maximized
check "maximized fills desktop" "(round(w['Document 1']['width']), round(w['Document 1']['height'])) == tuple(round(v) for v in s['desktop'])" True
shot 04-maximized
click $(btn 'Document 1' 28)
check "restore button" "w['Document 1']['state']" Normal
check "restore keeps size" "round(w['Document 1']['width'] - $W)" 90

click $(btn 'Document 2' 44)
check "minimize button" "w['Document 2']['state']" Minimized
shot 05-minimized

BEFORE=$(q "[t for t,x in w.items() if x['active']][0]")
xdotool key --clearmodifiers ctrl+Tab; settle
check "ctrl+tab moves activation off $BEFORE" "[t for t,x in w.items() if x['active']] not in ([], ['$BEFORE'])" True

click $(btn 'Document 3' 10)
check "close button" "'Document 3' in w" False
check "two windows left" "len(s['windows'])" 2

xdotool key --clearmodifiers ctrl+n; settle
check "ctrl+n opens Document 4" "'Document 4' in w and w['Document 4']['active']" True
shot 06-end

journalctl --user -u mdi-sample --no-pager -q 2>/dev/null | grep -i -E "exception|error" | head -5
pkill -f "^$APP"
echo "failures: $fails"
