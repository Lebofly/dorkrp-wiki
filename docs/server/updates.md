---
icon: material/update
description: How updates and restarts work, the countdowns, and what players see.
---

# Updates and restarts

The server can restart itself to get new versions, and bring players back. Your money and name are saved first.

## Restart

Superadmins can type these in chat. The server console has `rp_restart` with the same options.

| Command | What it does |
|---|---|
| `/restart` | Restarts on the same map after 15 seconds |
| `/restart 5m` | Restarts in 5 minutes (up to an hour) |
| `/restart full` | Stops the program too. Dedicated servers only, and only if something starts it again, as the [Linux](linux.md) scripts do. |
| `/restart cancel` | Calls it off |

You can also restart from the **Server** page of the admin menu.

On the Linux setup, a restart for an update restarts the whole program, which takes longer. A plain `/restart` does too if the server has a token or a public address to come back to. Otherwise only the game is loaded again.

## What players see

A banner says why, such as "There's an update" or "The server is restarting", and counts down. Warnings come at 10, 5, 2 and 1 minutes, then 30, 10 and 5 seconds. It tells them the restart brings them back, and that money and name are saved.

For a full restart on the Linux setup, players are told to stay where they are. They rejoin by themselves after about half a minute (45 seconds for an update). Nothing they do in that time counts.

## Updates from the Workshop

Dedicated servers look for new versions every few minutes. Games hosted from your own computer don't.

| What changed | What happens |
|---|---|
| Script addon from the Addons page | Swapped while you play |
| Game, map or editor-made addon | A countdown, then a restart. An empty server restarts at once. |

Nobody new can join an out of date server until it restarts.

Two settings in the **Server** group control this:

| Setting | Usual value |
|---|---|
| Restart for updates | On |
| Warning before an update | 120 seconds (5 to 3,600) |

With **Restart for updates** off, superadmins get a message and use `/restart` themselves. If you call off an automatic restart, the same version isn't tried again until the server restarts.

`rp_updates` in the server console looks right away and shows what's up to date.

## Updates to s&box

The server can't update s&box by itself from inside the game. On Linux, the update service does it (see [Linux](linux.md)). On Windows, stop the server and run SteamCMD again (see [Running a server](index.md)).
