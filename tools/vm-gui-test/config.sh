# Source this: loads the opt-in VM GUI test configuration and fails clearly when it is missing.
# Values come from the environment or from tools/vm-gui-test/vm.env (git-ignored; copy vm.env.example).
# Nothing here is needed by the build, the headless tests or CI.
_VMCFG_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
if [ -f "$_VMCFG_DIR/vm.env" ]; then
    set -a; . "$_VMCFG_DIR/vm.env"; set +a
fi
# require NAME...: stops with a message naming every missing setting.
require() {
    local missing=()
    for name in "$@"; do [ -n "${!name:-}" ] || missing+=("$name"); done
    if [ ${#missing[@]} -gt 0 ]; then
        echo "VM GUI tests are not configured: set ${missing[*]} (see tools/vm-gui-test/README.md and vm.env.example)." >&2
        return 1
    fi
}
