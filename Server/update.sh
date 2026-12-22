#!/usr/bin/env bash
# Downloads the newest s&box server next to the one that runs, then asks that one to restart.
set -euo pipefail
. "$(dirname "$(readlink -f "$0")")/common.sh"

mkdir -p "$ROOT"
exec 9> "$LOCK"
flock -n 9 || { echo "Already updating."; exit 0; }

# Not complete until Steam says so.
rm -f "$READY"
branch=()
[ -z "${BRANCH:-}" ] || branch=(-beta "$BRANCH")
download() { "${STEAMCMD:-$ROOT/steamcmd/steamcmd.sh}" +force_install_dir "$NEXT" +login anonymous +app_update "$APP" "${branch[@]}" +quit; }
# The very first time it tends to fail with "Missing configuration", and then works.
download || { sleep 5; download; }

manifest="$NEXT/steamapps/appmanifest_$APP.acf"
value() { sed -n "s/^[[:space:]]*\"$1\"[[:space:]]*\"\([0-9]*\)\".*/\1/p" "$manifest" | head -n 1; }
build=$(value buildid)
if [ -z "$build" ] || [ "$(value StateFlags)" != 4 ]; then
	echo "Steam didn't finish the download. It's tried again next time." >&2
	exit 1
fi
echo "$build" > "$READY"
flock -u 9

[ "$build" != "$(cat "$LIVE/.build" 2>/dev/null || true)" ] || exit 0
echo "There's a new version of s&box: $build"
# When it's off, the next start puts it in.
systemctl is-active --quiet "${SERVICE:-dorkrp-server}" || exit 0

# Whoever called the restart off isn't asked again straight away.
asked="$ROOT/asked-$build"
[ -z "$(find "$asked" -mmin -360 2>/dev/null)" ] || exit 0
rm -f "$ROOT"/asked-*
touch "$asked"
ask "full ${WARNING:-300}"
