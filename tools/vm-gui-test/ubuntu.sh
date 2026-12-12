# Source this: SSH helpers for the Ubuntu test VM. Opt-in maintainer tooling; configure it in vm.env (see vm.env.example).
. "$(dirname "${BASH_SOURCE[0]}")/config.sh"
require MDI_VM_SSH_KEY MDI_UBUNTU_HOST || return 1
UOPTS="-i $MDI_VM_SSH_KEY -o BatchMode=yes -o ConnectTimeout=10 -o LogLevel=ERROR"
[ -n "${MDI_VM_KNOWN_HOSTS:-}" ] && UOPTS="$UOPTS -o UserKnownHostsFile=$MDI_VM_KNOWN_HOSTS"
UHOST=$MDI_UBUNTU_HOST
ussh() { ssh $UOPTS $UHOST "$@"; }
uput() { scp -q $UOPTS -r "$1" "$UHOST:$2"; }
uget() { scp -q $UOPTS "$UHOST:$1" "$2"; }
