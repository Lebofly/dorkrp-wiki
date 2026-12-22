---
icon: lucide/puzzle
description: Learn to write DorkRP addons in C#, from a first script to a published one.
---

# Make addons

An addon is a folder of C# scripts that a server loads while it runs. It can add jobs, shop items, weapons, things to use in the city, phone apps, menu pages, rules and whole minigames. Players don't install anything: they get the scripts when they join.

Fishing, mining, the casino, go-karts and the bank heist are all addons, made with exactly what this guide describes.

<div class="grid cards" markdown>

-   :lucide-rocket:{ .lg .middle } **Never made one?**

    ---

    Go from nothing to a working job in five minutes, without the s&box editor.

    [:octicons-arrow-right-24: Quick start](quick-start.md)

-   :lucide-graduation-cap:{ .lg .middle } **Learn it properly**

    ---

    Build a whole addon step by step, with a stand, a menu page, saved records and a leaderboard.

    [:octicons-arrow-right-24: The lemonade tutorial](tutorial.md)

-   :lucide-cooking-pot:{ .lg .middle } **Copy something that works**

    ---

    Short, complete scripts for the things people ask for the most.

    [:octicons-arrow-right-24: Recipes](recipes.md)

-   :lucide-book-open:{ .lg .middle } **Look something up**

    ---

    Every public class and method of the game, taken from its source.

    [:octicons-arrow-right-24: API reference](../reference/api/index.md)

</div>

## What you need

- **A little C#.** If you know what a class, a method and an `if` are, you'll manage.
- **A server where you're a superadmin.** A game you host yourself is fine.
- **A text editor.** Notepad works. [Visual Studio Code](https://code.visualstudio.com) with the C# Dev Kit helps a lot more.

You don't need the s&box editor, unless your addon brings [its own models or sounds](looks.md#your-own-files).

## What you can make

| You want | You use | Read |
|---|---|---|
| A job, something in the shop | `JobDef`, `BuyDef` in a `[Content]` method | [Jobs, items and shop](content.md) |
| A chat command | `[Command]` | [Chat commands](commands.md) |
| A rule, or a reaction to something | a class based on `RpAddon` | [Events and rules](events.md) |
| Options for the server owner | `[Property]` in that class | [Settings](settings.md) |
| Something people use in the city | a class based on `RpEntity` | [Entities](entities.md) |
| Something in people's hands | a class based on `HeldTool` | [Held items](held-items.md) |
| A menu page, a window, a box on the screen | `MenuPage`, `MenuWindow`, `HudBox` | [Pages, windows and HUD](screens.md) |
| An app on the phone | `PhonePage` | [Phone apps](phone-apps.md) |
| Something that's remembered | `PlayerData`, `SharedData`, `MapData` | [Saving](saving.md) |
| A list of the best, a sign by a name | `LeaderboardDef`, `FlairDef` | [Leaderboards and flair](leaderboards.md) |
| Something owners place on their map | `MapData`, `SetupTool` | [Places on the map](map-places.md) |
| Parts for the wiring tool | `IWired` | [Wiring](wiring.md) |
| Something to drive | `VehicleDef` | [Vehicles](vehicles.md) |
| Votes, arrests, alarms, safes to crack | the game's own systems | [Joining in with the game](game-systems.md) |

## A good order to read in

1. [Quick start](quick-start.md): make one and see it change.
2. [How addons work](how-it-works.md): which code runs where. This is the page that saves you the most time later.
3. [The tutorial](tutorial.md).
4. Whichever page has what you want to build.
5. [Script limits](limits.md), as soon as something that's normal C# doesn't work.
6. [Security and checklist](security.md), before anybody else runs it.

Only want to install addons somebody else made? See [Addons, for server owners](../server/addons.md).
