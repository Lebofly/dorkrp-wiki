# A DorkRP server on Linux that keeps itself up to date

Three things get updates, and none of them should send players back to the menu:

| What has an update | What happens | Set up with |
|---|---|---|
| The game, its map, or an addon made in the s&box editor | The server notices within a few minutes, warns everyone, saves, and restarts. Players stay in the game for 45 seconds, then come back by themselves and download the new version from the Workshop. They keep trying for up to a minute and a half. | Nothing. It's on by default. |
| A script addon installed on the Addons page | It's downloaded and swapped while everyone plays. | Nothing. |
| s&box itself | The program has to stop and start. Players wait and come back in the same way. | This guide. |

Downloading and starting have been done on a real Ubuntu 24.04 server. The update of s&box has only been tried with
stand-ins for Steam and the server, and the waiting and coming back with a real server on Windows, so watch the first update.

## Restarting by hand

As a superadmin in game, or with `rp_restart` in the server's console:

- `/restart` starts again on the same map. `/restart 5m` gives more warning. With a token the whole program restarts, which
  gives players longer to come back. Without one only the game is loaded again, so those who came from the server list can return.
- `/restart full` stops the whole program. It's refused unless something starts it again, which the scripts here do.
- `/restart cancel` calls off any restart, also an automatic one. The same update isn't tried again after that until the
  server has restarted.

In Server setup, "Restart for updates" turns the automatic ones off and "Warning before an update" sets how long they wait.
Until the server has the new version **nobody new can join**: s&box refuses players whose version isn't the server's.
`rp_updates` in the console looks for updates now and shows what it found.

## Setting it up

For Debian or Ubuntu, 64-bit. It needs room for s&box twice: the one that runs, and the next one.

### 1. A user, and Steam's downloader

```sh
sudo dpkg --add-architecture i386
sudo apt update
sudo apt install rsync curl lib32gcc-s1 libfontconfig1 locales
sudo locale-gen en_US.UTF-8
sudo useradd --system --create-home --home-dir /srv/dorkrp --shell /bin/bash dorkrp
sudo -Hu dorkrp mkdir -p /srv/dorkrp/bin /srv/dorkrp/steamcmd /srv/dorkrp/.steam/sdk64
curl -sL https://steamcdn-a.akamaihd.net/client/installer/steamcmd_linux.tar.gz | sudo -Hu dorkrp tar -xz -C /srv/dorkrp/steamcmd
sudo -Hu dorkrp /srv/dorkrp/steamcmd/steamcmd.sh +quit
sudo -Hu dorkrp ln -s /srv/dorkrp/steamcmd/linux64/steamclient.so /srv/dorkrp/.steam/sdk64/steamclient.so
```

### 2. A token

Make one at <https://steamcommunity.com/dev/managegameservers>, for app **590830**.

Without it the server is a different one to Steam every time the program starts, so players who came from the server list
can't find it again by itself. With `+net_hide_address 0` (see `EXTRA_ARGS` below) the server tells them to come back to its
IP address instead, so a restart still brings everyone back. Favourites and invites made before it don't work any more: only
a token keeps those. Restarts that only load the game again don't need either.

### 3. Settings

`/etc/dorkrp-server.env`:

```ini
STEAM_TOKEN=the token
PORT=27015
QUERY_PORT=27016
```

```sh
sudo chown root:root /etc/dorkrp-server.env
sudo chmod 600 /etc/dorkrp-server.env
```

Other users of the same machine can see the token in the list of running programs.

These are optional:

| | |
|---|---|
| `GAME` | Which game to run. Normally `flyinglizard.dorkrp`. |
| `WHITELIST` | Only these people may join: their SteamID64s, with commas between them. Leave it out to let everyone in. |
| `WARNING` | Seconds of warning before an update of s&box. Normally 300. |
| `RP_SERVER` | The server's own name, when several share a folder or a database. Small letters, numbers and dashes. |
| `BRANCH` | Another version of s&box, like `staging`. |
| `ADDRESS` | Where people can join by IP, like `203.0.113.5:27015`. `start.sh` finds it by itself when `EXTRA_ARGS` has `+net_hide_address 0` and the machine has a public address of its own. Set it when the server is behind a router. |
| `EXTRA_ARGS` | Anything else to start the server with. `+net_hide_address 0` lets people join with `connect <ip>:27015`, which stays the same without a token. Steam's relays no longer hide the server then, so it's easier to attack. |

### 4. The scripts

From this folder:

```sh
sudo install -o dorkrp -g dorkrp -m 755 start.sh stop.sh update.sh /srv/dorkrp/bin/
sudo install -o dorkrp -g dorkrp -m 644 common.sh /srv/dorkrp/bin/
sudo cp dorkrp-server.service dorkrp-update.service dorkrp-update.timer /etc/systemd/system/
sudo systemctl daemon-reload
```

If they were copied from Windows, make sure the lines still end the Linux way: `sed -i 's/\r$//' *.sh`.

### 5. Start

The first one downloads s&box, which takes a while:

```sh
sudo systemctl start dorkrp-update
sudo systemctl enable --now dorkrp-server dorkrp-update.timer
journalctl -u dorkrp-server -f
```

It should end with "Server started!". Then make yourself superadmin with `rp_setrank`, see the next part.

## Living with it

- **Console commands** can't be typed into a service. To give yourself the first rank, stop it, run
  `sudo -Hu dorkrp bash -c 'cd /srv/dorkrp/server && ./sbox-server +game flyinglizard.dorkrp'`, type
  `rp_setrank <your SteamID64> superadmin`, then `quit`, and start the service. After that everything works from the game.
- **`systemctl restart dorkrp-server`** saves, and brings players back like `/restart full` does, but without a warning.
- **The saves** are in `/srv/dorkrp/server/data`. Updates never touch `data`, `config`, `download` or `logs`.
- **The Workshop** has to show the game to everyone: the server isn't logged in as you. Public and unlisted work, hidden doesn't.
- **After an update of s&box** players may need that update as well before they can come back. Steam does that when they
  close the game, so some of them will have to rejoin by themselves.
- **After a crash** the server starts again, but players aren't told to wait, so they end up in the menu.
- **An addon newly added** to `config/workshop.json` is only seen when the program starts: `/restart full`.

## Where things stand on the map

A new server starts with the doors, windows, machines and other things that come with the game, and updates of the game can change those.
As soon as you place, move or remove something, the server saves its own file for that kind of thing, and updates leave it alone from then on.
Doors, windows, signs, zones, ATMs and leaderboards are one file together, `setup/maps/<map>.json`. Each addon has its own, such as `darts/places/<map>.json`.

To go back to what comes with the game, stop the server, move that file (and the `.spare` next to it) out of the data folder and start it again.

## Keeping it fast

The game does nearly all its work on **one processor core**, 50 times a second, so each round has 20 milliseconds. A few fast
cores are better than many slow ones, and waiting for a core is lag that everyone feels.

What the service files already do:

- `CPUWeight=1000` for the game and `CPUWeight=10` with `Nice=19` for the downloads: the game goes first when something else is
  busy. With eight other programs wanting the processor it waited a quarter as long as before.
- `MemorySwapMax=0`: the game's memory is never put on the disk.

To see that they work: `cat /sys/fs/cgroup/system.slice/dorkrp-server.service/cpu.weight` says 1000. To try other numbers while
it runs, `sudo systemctl set-property --runtime dorkrp-server CPUWeight=500`; that's gone after a restart of the machine, or
with `sudo systemctl revert dorkrp-server`.

Network buffers, the garbage collector and s&box's own settings were looked at too, and were fine as they come.

**In a container on Proxmox** some things can only be set on the host, as root:

- The processor at full speed: `cat /sys/devices/system/cpu/cpu*/cpufreq/scaling_governor` should say `performance`.
- The container before the others, if there are any: `pct set <id> --cpuunits 1000`. The normal is 100.
- Swap as a last resort: `sysctl vm.swappiness=10`, and the same line in `/etc/sysctl.d/90-swap.conf` to keep it.
- Backups when nobody plays, with a limit on how fast they read (`bwlimit` in `/etc/vzdump.conf`).
- `nice` can't go below 0 inside a container without extra rights. `CPUWeight` does the job, so leave that.

**How many players:** on a Xeon E3-1270 v3 a round took about 2 ms with 3 people, 7 with 30, 10 with 48 and 12 with 64, all of
them walking. 1500 props add about 2. These were made up players over three connections, so as an estimate 40 to 50 is
comfortable and 64 is the most.

## How an update of s&box goes

1. Every 15 minutes `update.sh` has Steam bring `/srv/dorkrp/next` up to date, while the server runs from `/srv/dorkrp/server`.
2. If that brought a new version, it leaves a note in the game's data folder: `full 300`. The game reads it and starts counting down.
3. The game saves, tells everyone to come back, and stops.
4. systemd starts `start.sh`, which copies what changed into place and starts the server. This is the only time it's away.
