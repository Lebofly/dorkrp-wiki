---
icon: material/wrench
description: What to do when a server won't start, save, update or behave.
---

# Troubleshooting

Find your problem below. The server console and the log in the data folder often say what's wrong.

## Joining and ranks

| Problem | What to do |
|---|---|
| "This server isn't open to everyone yet." | The server has a whitelist. Add the player's SteamID64 to `+rp_whitelist`. |
| Server setup is missing from the menu | You need superadmin. Use `rp_setrank <SteamID64> superadmin` in the server console. |
| `/setrank` says they outrank you | Use a rank at least as high, or the server console |
| Favourites stop working after a restart | Start the server with a Steam token. See [Running a server](index.md). |
| Nobody new can join | The server may be out of date, or waiting on its database. Check the console, then `/restart`. |

## Setup and map

| Problem | What to do |
|---|---|
| "Someone else saved meanwhile." | Press **Discard**, then make your changes again |
| A layout won't import | It was made for another map |
| No doors after changing map | Place them. A new map has none. See [The map](map.md). |
| ATMs and windows vanished after a reset | See pre-placed things in [Files and backups](files.md) |
| A save went wrong | Use **Go back to this** on the Backups page |
| The map couldn't be loaded | The server went back to the included one. Check the map's name. |

## Addons

| Problem | What to do |
|---|---|
| An addon says it isn't running or has problems | Read the problems on its card, fix them and press **Reload** |
| "That one was made in the s&box editor" | Subscribe to it, or add it to `config/workshop.json`, then restart. See [Addons](addons.md). |
| A newly added editor addon doesn't appear | Restart the whole program, with `/restart full` where that works |
| "That addon is for another game." | It can't run here |
| Addon from a Workshop search won't download | The Workshop may not be answering. Try again. |

## Restarts and database

| Problem | What to do |
|---|---|
| `/restart full` is refused | Only dedicated servers that are started again by something can do it. Use `/restart`. |
| "The bridge at ... doesn't answer." | Check the bridge is running and the address in `database.json` |
| "The Token in database.json isn't the bridge's." | Make both secrets match |
| "s&box doesn't allow ..." | Use port 80, 443, 8080 or 8443, or start with `-allowlocalhttp` |
| "This server has to be restarted" | Another server has the same name. Give each its own. See [Database](database.md). |

## Lag

Almost all the work runs on one processor core, so a faster core helps most. Lots of props cost time: check the [limits](jobs-and-shop.md) and clear up with `/cleanup left`. On Linux, see the performance notes in [Linux](linux.md).
