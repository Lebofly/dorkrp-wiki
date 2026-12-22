---
icon: material/folder
description: What's in the server's data folder, what to back up, and how the pre-placed map things work.
---

# Files and backups

Your server keeps its saves in one data folder. Inside your s&box or server folder it's `data/flyinglizard/dorkrp`. On the [Linux](linux.md) setup that's under `/srv/dorkrp/server`.

## What's in it

| Path | What it holds |
|---|---|
| `players/` | One file per player, with a backup copy |
| `admin/` | Ranks, bans, settings, welcome message, restrictions, buddies, addon list |
| `setup/profile.json` | Your server setup |
| `setup/maps/` | Each map's layout |
| `setup/backups/` | The last backups from Server setup |
| `build_rules.json` | Build rules |
| `social/`, `jail/` | Spawn points and jail cells |
| `phone/` | Phone data: messages, pictures, Glimpse |
| `market/`, `cards/` | Stocks and card trading |
| `leaderboards.json`, `reports.json` | Leaderboards and reports |
| `screens/`, `stations/` | Saved screen and station designs |
| `logs/` | A text log for each day |
| `lang/` | Your translation files |
| `addons/` | Your own addons |
| `casino/`, `darts/` and others | What addons placed, per map |
| `database.json` | Database settings, if you use one |

## Back it up

Copy the whole folder, with the server stopped or at a quiet time. It holds everything on a server without a database.

With a [database](database.md), back up PostgreSQL too, and keep `database.json` private.

The backups in **Server setup** only cover the setup and map layouts. See [Server setup](setup.md).

## Damaged files

If the game can't read a file, it keeps it with `.bad` on the end and uses the spare copy if there is one. A broken setup or layout falls back to the newest backup.

## Pre-placed and your own

A new server starts with the doors, windows, machines and addon places that come with the included map. Updates can change these.

Once you place, move or remove something of a kind, your server saves its own file for that kind, and updates leave it alone. Doors, windows, signs, zones, ATMs and leaderboards share `setup/maps/<map>.json`. Each addon has its own, such as `darts/places/<map>.json`.

To go back to the pre-placed version:

1. Stop the server.
2. Move the file, and its `.spare` copy, out of the data folder.
3. Start the server.

!!! warning "You lose your own changes"
    Moving the file takes your own placements of that kind with it. Keep the copy in case you want it back.
