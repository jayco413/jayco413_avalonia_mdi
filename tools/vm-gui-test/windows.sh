# Source this: SSH helpers for the Windows test VM. Opt-in maintainer tooling; configure it in vm.env (see vm.env.example).
. "$(dirname "${BASH_SOURCE[0]}")/config.sh"
require MDI_VM_SSH_KEY MDI_WIN_HOST MDI_WIN_VM || return 1
WOPTS="-i $MDI_VM_SSH_KEY -o BatchMode=yes -o ConnectTimeout=10 -o LogLevel=ERROR"
[ -n "${MDI_VM_KNOWN_HOSTS:-}" ] && WOPTS="$WOPTS -o UserKnownHostsFile=$MDI_VM_KNOWN_HOSTS"
vmssh() { ssh $WOPTS "$MDI_WIN_HOST" "$@"; }
vmput() { scp -q $WOPTS -r "$1" "$MDI_WIN_HOST:$2"; }
# vmdesk <script> [args] [timeout]: runs a guest script in the signed-in user's desktop session (needs the guest's
# C:\Test\run-on-desktop.ps1 helper, see README) and prints its output.
vmdesk() { vmssh "C:\\Test\\run-on-desktop.ps1 -Script '$1' -Arguments \"$2\" -TimeoutSeconds ${3:-300}"; }
