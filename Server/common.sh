# Shared by start.sh, stop.sh and update.sh. The settings come from /etc/dorkrp-server.env, through systemd.

ROOT="${ROOT:-/srv/dorkrp}"
GAME="${GAME:-flyinglizard.dorkrp}"
APP=1892930

LIVE="$ROOT/server"      # runs, and keeps the saves
NEXT="$ROOT/next"        # where Steam puts the newest version while the server runs
READY="$ROOT/next.ready" # the build in there, once it's complete
LOCK="$ROOT/update.lock"

# The game looks for this file every two seconds. See ServerRestart.cs.
REQUEST="$LIVE/data/${GAME%%.*}/${GAME#*.}/admin/restart${RP_SERVER:+-$RP_SERVER}.txt"

# The game writes this when it has saved and wants to be ended at once, see start.sh.
CUT_OFF="$(dirname "$REQUEST")/cut-off${RP_SERVER:+-$RP_SERVER}.txt"

ask() {
	mkdir -p "$(dirname "$REQUEST")"
	# Moved into place, so the game never reads half of it.
	printf '%s\n' "$1" > "$REQUEST.new"
	mv -f "$REQUEST.new" "$REQUEST"
}
