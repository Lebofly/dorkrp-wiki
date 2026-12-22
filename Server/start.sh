#!/usr/bin/env bash
# Puts in a new version of s&box if one is waiting, then runs the server.
set -euo pipefail
. "$(dirname "$(readlink -f "$0")")/common.sh"
export LC_ALL=C

# What a server makes itself. None of it may be replaced or removed.
KEEP=(data config download logs steamapps)

install_next() {
	local new old
	[ -f "$READY" ] || return 0
	new=$(cat "$READY")
	old=$(cat "$LIVE/.build" 2>/dev/null || true)
	[ "$new" != "$old" ] || return 0
	echo "Installing s&box build $new (was ${old:-none})"

	local excludes=() dir
	for dir in "${KEEP[@]}"; do excludes+=("--exclude=/$dir"); done
	mkdir -p "$LIVE"
	rsync -a "${excludes[@]}" "$NEXT/" "$LIVE/"
	# New settings files, but never over the owner's.
	[ ! -d "$NEXT/config" ] || rsync -a --ignore-existing "$NEXT/config/" "$LIVE/config/"

	# What the last version had and this one doesn't.
	(cd "$NEXT" && find . -type f | sort) > "$LIVE/.files.new"
	if [ -f "$LIVE/.files" ]; then
		comm -23 "$LIVE/.files" "$LIVE/.files.new" | while IFS= read -r file; do
			for dir in "${KEEP[@]}"; do [[ $file != "./$dir/"* ]] || continue 2; done
			rm -f -- "$LIVE/$file"
		done
	fi
	mv -f "$LIVE/.files.new" "$LIVE/.files"
	# Last: if this stops halfway it's done again on the next start.
	echo "$new" > "$LIVE/.build"
}

mkdir -p "$ROOT"
exec 9> "$LOCK"
# Steam may be changing the files right now. Then it's for the next time: players are waiting.
if flock -n 9; then install_next; else echo "An update is being downloaded. Starting the version that's here."; fi
exec 9>&-

if [ ! -x "$LIVE/sbox-server" ]; then
	echo "There's no server in $LIVE yet. Run update.sh first." >&2
	exit 1
fi

args=(+game "$GAME" +port "${PORT:-27015}" +net_query_port "${QUERY_PORT:-27016}" +rp_comes_back 1 +rp_cut_off 1)
[ -z "${RP_SERVER:-}" ] || args+=(+rp_server "$RP_SERVER")
[ -z "${STEAM_TOKEN:-}" ] || args+=(+net_game_server_token "$STEAM_TOKEN")
[ -z "${WHITELIST:-}" ] || args+=(+rp_whitelist "${WHITELIST// /,}")
# shellcheck disable=SC2206 # meant to be split
args+=(${EXTRA_ARGS:-})

# Without a token the server is a new one to Steam each time it starts, so players who came from the server list are told to
# come back to this address. Only one that people can join by: with +net_hide_address 0, or set by hand in ADDRESS.
address="${ADDRESS:-}"
if [ -z "$address" ] && [[ " ${EXTRA_ARGS:-} " == *" +net_hide_address 0 "* ]]; then
	for ip in $(hostname -I 2>/dev/null || true); do
		# Addresses that only mean something on this machine or its own network, and IPv6.
		case "$ip" in
			*:*|10.*|127.*|169.254.*|192.168.*|172.1[6-9].*|172.2[0-9].*|172.3[01].*|100.6[4-9].*|100.[7-9][0-9].*|100.1[01][0-9].*|100.12[0-7].*) ;;
			*) address="$ip:${PORT:-27015}"; break ;;
		esac
	done
fi
[ -z "$address" ] || args+=(+rp_address "$address")

cd "$LIVE"
# Only a request from after this counts: the one that ended the last server is still there.
started="$ROOT/started${RP_SERVER:+-$RP_SERVER}"
touch "$started"
./sbox-server "${args[@]}" &
server=$!
trap 'kill -TERM "$server" 2>/dev/null || true' TERM INT

# A server that closes by itself tells the players, and that throws them out. One that's ended like this can't, so they
# stay in the game for the first half minute of the restart. By then it has saved everything.
while kill -0 "$server" 2>/dev/null; do
	if [ "$CUT_OFF" -nt "$started" ]; then
		echo "The server has saved. Ending it, while the players wait for the next one."
		kill -KILL "$server" 2>/dev/null || true
		break
	fi
	sleep 0.2
done
wait "$server" || true
