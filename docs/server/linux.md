---
icon: material/linux
description: Set up a dedicated DorkRP server on Debian or Ubuntu that starts itself and keeps s&box up to date.
---

# Linux

This sets up a dedicated server on 64-bit Debian or Ubuntu. It runs as a service, comes back after a crash and updates itself. You need room on the disk for s&box twice.

!!! note "The files this page uses"
    [Download the server scripts](https://lebofly.github.io/dorkrp-wiki/downloads/dorkrp-server.tar.gz), or [read them on GitHub](https://github.com/Lebofly/dorkrp-wiki/tree/main/Server) first. Step 5 downloads them for you.

## How updates work

| What changed | What happens |
|---|---|
| The game, the map or an editor-made addon | The server notices within a few minutes, warns players, saves and restarts. Players come back by themselves. |
| A script addon installed from the Addons page | It's downloaded and swapped while you play |
| s&box itself | The update service downloads it next to the running server, then asks the server to restart |

Downloading and starting have been tried on a real Ubuntu 24.04 server. An s&box update hasn't had a full real run on Linux yet, so watch the first one.

## Set it up

1. Install what's needed and make a user for the server:

    ```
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

2. Make a Steam game server token at [steamcommunity.com/dev/managegameservers](https://steamcommunity.com/dev/managegameservers) for app 590830.
3. Create `/etc/dorkrp-server.env`:

    ```
    STEAM_TOKEN=your token
    PORT=27015
    QUERY_PORT=27016
    ```

4. Make it private:

    ```
    sudo chown root:root /etc/dorkrp-server.env
    sudo chmod 600 /etc/dorkrp-server.env
    ```

5. Download the scripts and services, and install them:

    ```
    curl -fsSL https://lebofly.github.io/dorkrp-wiki/downloads/dorkrp-server.tar.gz | tar -xz
    cd Server
    sudo install -o dorkrp -g dorkrp -m 755 start.sh stop.sh update.sh /srv/dorkrp/bin/
    sudo install -o dorkrp -g dorkrp -m 644 common.sh /srv/dorkrp/bin/
    sudo cp dorkrp-server.service dorkrp-update.service dorkrp-update.timer /etc/systemd/system/
    sudo systemctl daemon-reload
    ```

    When there's a newer version of the scripts, do this step again and restart the server.

6. Download s&box and start:

    ```
    sudo systemctl start dorkrp-update
    sudo systemctl enable --now dorkrp-server dorkrp-update.timer
    journalctl -u dorkrp-server -f
    ```

    The log ends with "Server started!".

## Settings file

| Line | What it does |
|---|---|
| `STEAM_TOKEN` | Keeps the server's Steam identity between starts |
| `PORT`, `QUERY_PORT` | 27015 and 27016 unless you change them |
| `GAME` | The game to run, normally `flyinglizard.dorkrp` |
| `WHITELIST` | SteamID64s, separated by commas, who may join |
| `WARNING` | Seconds of warning before an s&box update, normally 300 |
| `RP_SERVER` | The server's own name: small letters, numbers and dashes |
| `BRANCH` | An s&box test branch, such as `staging` |
| `ADDRESS` | The `ip:port` players join by. Needed if the server is behind a router. |
| `EXTRA_ARGS` | Other start options, such as `+net_hide_address 0` |

With `+net_hide_address 0`, players can use `connect <ip>:27015`, and your server's address is no longer hidden behind Steam's relays.

Without a token, the server is new to Steam each time it starts. Players who found it in the server list may not find it again, and favourites don't work.

## First superadmin

You can't type into a service, so start the server by hand once:

```
sudo systemctl stop dorkrp-server
sudo -Hu dorkrp bash -c 'cd /srv/dorkrp/server && ./sbox-server +game flyinglizard.dorkrp'
```

Type `rp_setrank <SteamID64> superadmin`, then `quit`, then start the service again:

```
sudo systemctl start dorkrp-server
```

## Day to day

| Task | How |
|---|---|
| Restart with a warning | `/restart` or `/restart full` in game |
| Restart now | `sudo systemctl restart dorkrp-server`. It saves and brings players back, without a warning. |
| Read the log | `journalctl -u dorkrp-server -f` |
| Find the saves | `/srv/dorkrp/server/data` |

Updates never touch the `data`, `config`, `download` or `logs` folders. A new addon in `config/workshop.json` is only seen when the program starts, so use `/restart full`.

??? question "Players can't see the server after an update"
    The game must be visible to everyone on the Workshop (public or unlisted). After an s&box update, players may need to update too. After a crash, the server starts again but players end up in the menu.

## Performance

Almost all the work runs on one processor core, 50 times a second, so fast cores matter more than many cores. On an older Xeon E3-1270 v3, 40 to 50 players is comfortable and 64 is the most.

The services give the game first call on the processor and run downloads at low priority. To check:

```
cat /sys/fs/cgroup/system.slice/dorkrp-server.service/cpu.weight
```

It should say 1000.

=== "Proxmox host"

    Set the processor governor to `performance`, give the server's container more weight with `pct set <id> --cpuunits 1000`, lower swapping with `sysctl vm.swappiness=10`, and run backups when nobody is playing.

To run several servers that share money and ranks, see [Database](database.md).
