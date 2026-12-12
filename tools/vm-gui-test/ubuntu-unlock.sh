#!/bin/bash
# Runs on the Ubuntu test VM as the signed-in desktop user: unlocks the desktop session and stops GNOME from blanking or locking it,
# so GUI tests can drive real input. Test VM only.
eval "$(systemctl --user show-environment | grep -E '^(DBUS_SESSION_BUS_ADDRESS)=' | sed 's/^/export /')"
gsettings set org.gnome.desktop.screensaver lock-enabled false
gsettings set org.gnome.desktop.screensaver ubuntu-lock-on-suspend false
gsettings set org.gnome.desktop.session idle-delay 0
gsettings set org.gnome.settings-daemon.plugins.power idle-dim false
for s in $(loginctl list-sessions --no-legend | awk -v u="$USER" '$3==u{print $1}'); do
    # A user may unlock their own session without elevation (logind/polkit); no sudo is used.
    loginctl unlock-session "$s" || echo "could not unlock session $s; unlock the VM desktop once by hand"
done
sleep 2
loginctl list-sessions --no-legend
echo "lock-enabled=$(gsettings get org.gnome.desktop.screensaver lock-enabled) idle-delay=$(gsettings get org.gnome.desktop.session idle-delay)"
