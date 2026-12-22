---
icon: material/map-marker
description: The superadmin tools that place doors, windows, spawns, ATMs and more on a map, and how to change map.
---

# The map

Superadmins can change what's on a map with tools in the toolgun: add doors, spawn points, safe zones, ATMs and more. Each map has its own layout, saved as you go. There's no draft and no save button.

## Placing things

Find the tools in the toolgun's **Setup** group, or open **Server setup > Map** and press **Take out the toolgun**.

| Key | What it does |
|---|---|
| ++left-button++ | Place, or move the picked thing here |
| ++right-button++ | Remove, or leave it as it was |
| ++r++ | Pick a thing up to change it, or save it where it is |
| ++z++ | Undo |

Keys can be changed in the game's controls. Every change can be undone, up to 200 steps. The undo history is gone after a new game.

By default these tools need superadmin. You can change that in the [build rules](moderation.md).

A map holds up to 500 placed items.

## The Map page

**Server setup > Map** lists everything placed on the map, by kind. Search for it, or turn on **Outlines** to see it in the world. Pick a thing to:

- **Go there**
- **Change** it, which hands you the toolgun with its settings
- **Remove** it, or **Put it back**

For shop stands and vending machines you also pick up to 12 goods. Anyone can buy them, whatever their job, at the shop price.

## Spawns and jail cells

| Tool | What it does |
|---|---|
| Spawn point | Where players appear, for everyone or one job. It faces the way you face. It must be on a floor. Up to 64 per job. |
| Jail cell | Where arrested players go. Place several to spread prisoners. Up to 64. |

A job's own spawns are used instead of the ones for everyone. The game prefers a spawn nobody is standing near.

These commands work too:

| Command | Who | What it does |
|---|---|---|
| `/setspawn <job>` | Admin | Makes where you stand the job's only spawn |
| `/addspawn <job>` | Admin | Adds a spawn where you stand |
| `/removespawn <job>` | Admin | Removes the job's spawns |
| `/jailpos` | Admin or police command | Makes where you stand the only cell |
| `/addjailpos` | Admin or police command | Adds a cell |
| `/resetjailpos` | Admin | Goes back to the map's own cells |

## Doors and windows

The **Map door** tool places a door or a roller shutter.

| Setting | What it does |
|---|---|
| Look, width, leaves | How it looks. One leaf or two. |
| Property name | Doors with the same name are bought together |
| Belongs to | A group, or whoever buys it |
| Can be bought | Whether players can own it |
| Price | 0 means the usual price, $30 a door |
| Starts locked | Locked when the game starts |
| Size it to the opening | Fits the doorway for you |

You can move the door in small steps, change the map's own doors, take them out and put them back. If you change a property that someone owns, they're refunded.

The **Window** tool follows the shape of an opening and fills it with glass that breaks. You can set how much damage each piece takes (usually 30), how long before it mends (usually 300 seconds, 0 for never), the number of panes, the tint and the bar colour. Players can also pay to mend a window.

## Signs and pictures

| Tool | What it does |
|---|---|
| World text | Up to 4 lines of text in the world, with colour, outline and an optional board. It can always face the reader. |
| Decal | A picture from a list, on a surface, with size, colour and turn |

## Zones

A zone is a box with its own rules. Click two opposite corners. Give it a name, and choose whether it shows when someone walks in.

| Rule | What it means |
|---|---|
| Nobody gets hurt | No damage inside, and none from inside to outside |
| Weapons stay away | Guns are put away. Police can still use the baton. |
| No building | Players can't build there |
| No printers | No money printers |

Player-owned things that break a zone's rules are removed after an 8 second warning. Printers give back half their price. The city's own things stay, and staff who skip build rules can still build.

## Things, machines and boards

| Tool | What it does |
|---|---|
| Fixed thing | A shop stand, vending machine, law board, advert board or any shop item that stays for good. You can also aim at a spawned prop to keep it. It comes back after being broken or taken, usually after 60 seconds. |
| ATM | A cash machine on a flat wall. It comes back after 10 seconds. |
| Card seller | A trading card stall on the floor. The city's usual stall can be moved but not removed. |
| Leaderboard | A board of top players, on a wall, floor or ceiling. Pick what it ranks and its size. |

## Addon tools

Bundled [addons](addons.md) add their own tools while they're on.

| Tool | What it places |
|---|---|
| Casino | Slot machines, blackjack and roulette tables, signs and the greeter |
| Dartboard | A dartboard and its throwing line. Needs about eight feet free in front. |
| Pool table | A pool table |
| Kart entrance | The door to the indoor karts. One per map. |
| Bank vault | The vault that can be robbed. One per map. |
| Vault table, shelves, deposit boxes | Fittings inside the vault |
| Launderer | Where robbers can launder money. Place a few, away from the bank. |
| Fish market | A stall that buys fish |
| Mineral spawn, Ore refinery | Mining veins and the ore exchange |
| Weed buyer | Where growers sell |
| Drop place | Where black market orders turn up |

## Layouts per map

Every map keeps its own layout, spawns and cells. Change map and your work on the old one stays.

The included map, `thieves.rpdowntown3t`, comes with doors, windows, machines and addon places already set up. Once you change one kind of thing, your server saves its own copy of that file, and updates leave it alone. See [Files and backups](files.md).

## Choose another map

`/map` with nothing after it lists the current map and the ones the server knows. Superadmins can change map:

```
/map <author.name> [seconds]
```

- Part of a known map's name is enough.
- `/map default` goes back to the included map.
- `/map cancel` calls it off.
- Players get a 15 second warning unless you give another time (up to 600). Money and names are saved.
- If the map can't be loaded, the server goes back to the included one.
- The server comes back to your chosen map after a restart, unless you turn **Restart on the same map** off.

You can also change map from the **Server** page of the admin menu (++k++).

!!! warning "A new map starts bare"
    A new map has no doors until you place them. Plan to set up spawns, jail cells, ATMs and properties before players arrive. The city map picture on the phone only exists for the included map.
