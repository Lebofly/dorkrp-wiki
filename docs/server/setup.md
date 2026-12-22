---
icon: material/tune
description: Every page of the Server setup menu, and how saving, backups, export and reset work.
---

# Server setup

**Server setup** is the menu where you shape your server: its name, jobs, shop, rules and map. Open the menu with ++tab++ and pick **Server setup** under Staff. Only superadmins see it.

## Drafts and saving

Most changes are a draft first. Nothing happens for players until you press **Save**.

| At the bottom | What it does |
|---|---|
| "N unsaved changes" | Lists your changes. You can undo each one. |
| **Discard** | Throws the draft away. |
| **Save** | Applies everything at once. You see "Saved. It's live now." |

A dot marks each page that has changes.

!!! warning "Some pages count at once"
    Changes on **Map**, **Build rules** and **Addons** apply immediately. There's no draft to discard.

If another superadmin saves while you're editing, the game says "Someone else saved meanwhile. Discard to see their changes."

## The pages

### General

A getting started checklist sits at the top. You can hide it and show it again. Below it:

| Field | Limit | Where players see it |
|---|---|---|
| Name | 40 characters | Menu, welcome and server list |
| Description | 160 characters | Under the name in the menu |
| Name colour | | Follows the theme until you pick one |
| Welcome title | 60 characters | The first time someone joins. `{server}` becomes your server's name. |
| Welcome message | 2,000 characters | The first 400 on screen, the rest in the help menu |

A new player sees the welcome shortly after joining. `/motd` shows it again.

### Theme

Colours and HUD parts. See [Theme](theme.md).

### Jobs, Groups, Shop

What players can be and buy. See [Jobs and the shop](jobs-and-shop.md).

### Starting kit

Pick the weapons everyone spawns with, whatever their job. **Reset** brings back the usual kit. The page warns you if you take away something players need.

### Limits

How many things each rank may have out, and how big a prop can be. See [Jobs and the shop](jobs-and-shop.md).

### Settings

The numbers behind the game: money, bank, police, hunger, chat, weather and much more. Each one shows its range and its usual value. Use the search box or the **Changed** filter. See [Settings](../reference/settings.md) for the list.

Superadmins can also use `/set <setting> <value>` and `/resetconfig <setting or all>` in chat.

### Ranks

Staff ranks and what they may do. See [Staff](staff.md).

### Laws and agendas

Write the founding laws the city starts with, or press **Use the built-in laws**. The city holds 12 laws, and you can write up to 10 founding ones. A mayor can add more but can't remove yours. A law can be up to 90 characters.

You can also write what each group's agenda (a shared to-do note on screen) says until someone writes a new one.

### Map

Everything you've placed on this map. See [The map](map.md).

### Build rules

Which tools and spawn types players may use, blocked props and protection. See [Moderation](moderation.md).

### Addons

Turn extras on and off. See [Addons](addons.md).

### Backups

Undo, copy and reset. It has two tabs, **Server setup** and **This map**.

## Backups

The game keeps the last 10. It makes one before each save, restore, import and reset. Each shows the time, the reason and who did it. Press **Go back to this** to restore one.

Map backups are also made while you change the map, at most one every 5 minutes.

Restoring a server setup is exact: anything the backup doesn't mention goes back to its usual value.

!!! info "What a backup doesn't hold"
    A setup backup doesn't include who has which rank, or bans. Copy the data folder for those. See [Files and backups](files.md).

## Export and import

1. Press **Copy as text**. The setup is now on your clipboard. Paste it somewhere safe.
2. On the other server, paste it into the import box.
3. Press **Use this**.

Importing replaces what's there. A map layout only fits the map it was made on.

Restoring, importing and resetting drop any unsaved changes.

## Back to how it comes

The **Server setup** tab can reset one part (name and welcome, theme, jobs and starting kit, groups, shop, limits, settings, ranks, laws and agendas) or the whole setup.

The **This map** tab can reset this map's layout. It clears your placements, spawns and jail cells.

!!! danger "A map reset also removes pre-placed things"
    A reset saves an empty layout. Windows, ATMs, zones and other things that came pre-placed on the included map don't come back with it. To get them back, see [Files and backups](files.md).
