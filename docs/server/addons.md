---
icon: material/puzzle
description: Turning addons on and off, getting more from the Workshop, writing your own and staying safe.
---

# Addons

An addon is a set of scripts that changes the game: a new job, item, minigame or rule. Manage them in **Server setup > Addons**, which superadmins can open. Changes there apply at once.

If you want to write one, see [Making addons](../addons/index.md).

## The ones that come with the game

All of these are on from the start.

| Addon | What it adds |
|---|---|
| Bank heist | A vault to rob |
| Being downed | Deadly wounds put you on the ground first, so others can help |
| Black market | A job selling things the shop doesn't |
| Casino | Slots, blackjack and roulette |
| Darts | Dartboards |
| Fishing | Fishing and a fish market |
| ID card | An identity card for each player |
| Indoor karts | A kart hall |
| Mining | Veins, ore and a refinery |
| Pool table | Pool |
| Vaults and safes | Safes, vault doors and cracking them |
| Weed growing | Growing and selling weed |

On the included map their things are already placed. To place them elsewhere, see [The map](map.md).

## Turn one on or off

1. Open **Server setup > Addons > On this server**.
2. Find the addon.
3. Press **Turn on** or **Turn off**.

Each shows whether it's off, loading, not running or running, and lists any problems.

## Settings

Press **Settings** on an addon that has them. Change what you like. The changes apply at once. See [Addon settings](../reference/addon-settings.md) for the list.

## Workshop addons

1. Open the **Workshop** tab.
2. Search, or paste an item's link.
3. Press **Install**, then press again to confirm.

Workshop addons update to the newest version when the server starts. A dedicated server also looks while it runs, unless **Restart for updates** is off.

!!! danger "An addon is code"
    It runs on your server and on everyone who joins it, and can change anything in the game: money, ranks and chat included. Only install one you trust.

Addons made for other games, Sandbox included, don't run here.

## Addons with their own models or sounds

These are made in the s&box editor, and s&box loads them when the server starts.

| You run | What to do |
|---|---|
| A game from your own computer | Subscribe to the addon on Steam, then start again |
| A dedicated server | Put its Workshop number in `config/workshop.json` in the server's folder, then restart the program |

The file is a list of numbers:

```
[3456789012]
```

## Write your own

1. In the Addons page, under **Write your own**, pick a starter: a job, something to buy, a menu page, a phone app or a rule.
2. Give it a name and press **Make it**. A working script appears in the `addons` folder of your server's data folder.
3. Change it, then press **Reload**, or turn on **Reload when I save a script**. Nobody has to rejoin.

**Set up code editor** prepares the folder so a code editor knows the game's names.

A file ending in `.server.csx` stays on the server and isn't sent to players. Keep passwords and private links there.

If you host from your own game, each addon in your folder has a **Publish** button that puts it on the Workshop. Dedicated servers don't have it.

## Change a bundled addon

A folder in your `addons` folder with the same name as a bundled addon runs in its place. The bundled names are `blackmarket`, `casino`, `darts`, `downed`, `fishing`, `heist`, `idcard`, `karts`, `mining`, `pool`, `vaults` and `weed`.

Your copy no longer gets the game's updates. Remove the folder and press **Reload** to get the game's version back.

The game doesn't copy a bundled addon's scripts into your folder for you.
