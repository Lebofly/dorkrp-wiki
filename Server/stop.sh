#!/usr/bin/env bash
# Lets the server save and tell the players to come back, instead of just ending it. systemd ends it if this doesn't.
set -euo pipefail
. "$(dirname "$(readlink -f "$0")")/common.sh"

pid="${MAINPID:-}"
# It stopped by itself.
[ -n "$pid" ] && kill -0 "$pid" 2>/dev/null || exit 0

ask "full 0"
for _ in $(seq 20); do
	kill -0 "$pid" 2>/dev/null || exit 0
	sleep 1
done
echo "The server didn't stop by itself." >&2
rm -f "$REQUEST"
