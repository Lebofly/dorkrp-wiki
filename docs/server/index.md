---
icon: material/server
description: How to run your own DorkRP server, make yourself superadmin and set it up for the first time.
---

# Running a server

You can run DorkRP from your own game, or as a dedicated server: a program that runs on its own, without a window you play in. Everything on this page describes the game by default, before anyone changes a setting.

## Ways to run one

| Way | Good for | What to know |
|---|---|---|
| Host from your own game | Playing with friends | You're always superadmin. The server stops when you leave. |
| Dedicated server on Windows | A server that stays up | Runs in a console window. |
| Dedicated server on Linux | A server that stays up and looks after itself | See [Linux](linux.md). |

A server takes up to 64 players.

## Host from your own game

1. Start DorkRP from s&box and create a game of your own.
2. Open the menu with ++tab++ and pick **Server setup**.
3. Work through the getting started checklist.

Your saves stay on your computer, in the `data/flyinglizard/dorkrp` folder inside your s&box folder.

## Dedicated server on Windows

1. Install SteamCMD, Valve's command line download tool.
2. Install the s&box server:

    ```
    steamcmd +login anonymous +app_update 1892930 validate +quit
    ```

3. The server needs Steam's client files. Install the Steam desktop client on the same computer, or follow Facepunch's [dedicated server guide](https://sbox.game/dev/doc/networking/dedicated-servers).
4. In the server's folder, start it:

    ```
    sbox-server.exe +game flyinglizard.dorkrp
    ```

To update s&box, run the command from step 2 again with the server stopped.

!!! tip "Get a server token"
    Without a Steam game server token, Steam sees a new server every time it starts, so favourites stop working. Make a token at [steamcommunity.com/dev/managegameservers](https://steamcommunity.com/dev/managegameservers) for app 590830, and add `+net_game_server_token <token>` when you start the server. Keep the token private.

## Get the first superadmin

A superadmin can do everything on a server. If you host from your own game, you're one already.

On a dedicated server, type this into the server console:

```
rp_setrank <SteamID64> superadmin
```

`SteamID64` is the 17 digit number that identifies a Steam account. The other ranks are `user`, `moderator` and `admin`. Only the server console can use `rp_setrank`. In game, use `/setrank` (see [Staff](staff.md)).

## First things to set

1. Name your server and write a welcome message.
2. Look through the jobs and the shop. See [Jobs and the shop](jobs-and-shop.md).
3. Write your founding laws.
4. Go over the settings. The full list is in [Settings](../reference/settings.md).
5. Set up the map. See [The map](map.md).
6. Make your staff ranks. See [Staff](staff.md).
7. Check the [build rules](moderation.md).

[Server setup](setup.md) explains every page of that menu.

## Start options

Add these after the start command, as `+name value`.

| Option | What it does |
|---|---|
| `+game flyinglizard.dorkrp` | Starts DorkRP. A second name after it picks the map. |
| `+net_game_server_token <token>` | Keeps the server's Steam identity between starts. |
| `+port <port>` | The port players connect to. |
| `+net_query_port <port>` | The port that answers server list questions. |
| `+rp_whitelist <SteamID64,SteamID64>` | Lets only these players in. The host always gets in. |
| `+rp_server <name>` | Gives this server its own name when several share a folder or a database. |
| `+rp_address <ip:port>` | The address players are told to come back to after a restart. |

## Server console commands

| Command | What it does |
|---|---|
| `rp_setrank <SteamID64> <rank>` | Gives someone a rank. |
| `rp_restart [seconds, full or cancel]` | Restarts with a warning. See [Updates and restarts](updates.md). |
| `rp_updates` | Looks for updates now. |
| `rp_database` | Shows where the database settings file goes. See [Database](database.md). |

For chat commands, see [Commands](../reference/commands.md).
