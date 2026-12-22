---
icon: lucide/workflow
description: The addon folder, what runs on the server and what on a player's computer, and what happens on a reload.
---

# How addons work

This page explains what an addon is made of, where each piece of code runs, and what happens when you reload it.

## The folder

```text
addons/
  lemonade/
    addon.json            name, author and description (optional)
    lemonade.csx          runs on the server and on every player's computer
    stand.csx             as many scripts as you like
    secrets.server.csx    runs on the server only
```

All the scripts of an addon are loaded together, so they can use each other's classes in any order. A single script right in `addons/` works too, without a folder of its own.

`addon.json` is what the Addons page shows:

```json title="lemonade/addon.json"
{
	"Title": "Lemonade stand",
	"Author": "You",
	"Description": "A job, a stand and a lot of lemons."
}
```

An addon can have 200 scripts and two million characters in total. A folder with the same name as an addon that comes with the game replaces that one on your server.

## Two kinds of script

| | Runs on | Use it for |
|---|---|---|
| `name.csx` | the server **and** every player's computer | jobs, items, weapons, menus, anything people see |
| `name.server.csx` | the server only | web addresses, secret rules, anything nobody should read |

!!! warning "Players can read your scripts"
    Every `.csx` that isn't a `.server.csx` is sent to everybody who joins, as you wrote it. The settings of a class in a `.server.csx` aren't sent to players either.

## The same code runs on many computers

This trips people up the most. Your script runs on the server, and it also runs on the computer of everyone who plays.

```mermaid
flowchart LR
  A[Player's computer<br>draws menus, reads keys] -- "asks: [Rpc.Host]" --> S[Server<br>checks and decides]
  S -- "[Sync] values, PlayerData, [Rpc.Broadcast]" --> A
  S -- "the same" --> B[Everybody else's computer]
```

- **The server decides.** Money, items, health and who wins: only code on the server can change those. `AddMoney` on a player's computer does nothing.
- **A player's computer shows things and asks.** It draws menus, reads keys, and asks the server for what the player wants.
- `Networking.IsHost` is true on the server. When somebody hosts from their own game, that computer is both.
- `RpPlayer.Local` is the player at this computer. A dedicated server has nobody at it, so there it's null.

Where each thing runs:

| On the server only | On every computer |
|---|---|
| `[Command]` methods | `[Content]` methods |
| every event and rule of `RpAddon` (`OnPlayerJoined`, `CanBuy` and so on) | `OnStart`, `OnUpdate`, `OnDestroy` and `OnSettings` |
| `OnStopping` | menus, windows and HUD (players only) |
| `OnUse` and `OnBroken` of an `RpEntity` | `UsePrompt`, `UseDetail` and `OnStart` of an `RpEntity` |
| `BuyDef.Create` and `WeaponDef.Create` | what a weapon looks like |
| `[Rpc.Host]` methods, whoever calls them | `[Rpc.Broadcast]` methods |

A method that's in the right column often starts by asking where it is:

```csharp
protected override void OnStart()
{
	CloudModels.Get( "facepunch.can_small" ); // everybody needs the model
	if ( !Networking.IsHost ) return;
	SpawnEverything();                        // only the server puts things in the world
}
```

!!! warning "Don't use `Networking.IsDedicatedServer` on its own"
    It also says true on the computers of players who joined a dedicated server. To ask "is this the dedicated server itself", write `Networking.IsHost && Networking.IsDedicatedServer`.

## The four building blocks

| | What it is | How the game finds it |
|---|---|---|
| **Content** | jobs, shop items, weapons, boards | `[Content]` on a static method |
| **Commands** | `/something` in chat | `[Command]` on a static method |
| **The addon class** | settings, events and rules | a class based on `RpAddon` |
| **Things and screens** | objects in the world, tools, pages, HUD | a class based on `RpEntity`, `HeldTool` or `SetupTool`, or a screen with `[MenuTab]`, `[HudPanel]`, `[PageSection]` or `[PhoneApp]` |

You never register a class yourself. Write it, press **Reload**, and the game finds it.

## What happens when

| | |
|---|---|
| **The addon starts** | One of each `RpAddon` class is made on every computer. Its settings are filled in and `OnSettings` runs, then `OnStart`. |
| **You press Reload** | New code replaces the old. Your `RpAddon` object stays, with everything in it, so `OnStart` does **not** run again. HUD, windows and menu pages are made again. |
| **A reload fails** | The version from before keeps running, and the page shows what's wrong. A new addon with a mistake doesn't start at all. |
| **It's turned off** | `OnStopping` runs on the server. About a second and a half later its classes are gone. Turning it on again starts from the beginning. |
| **Somebody joins late** | They get your scripts shortly **after** they join. `PlayerData`, `SharedData` and `[Sync]` allow for that. Something you sent once with an `[Rpc.Broadcast]` is missed. |

## Remembering things while it runs

A script can't have static fields that change. Anything that has to be remembered goes in your `RpAddon`, and the rest of your code gets to it with `RpAddon.Find`:

```csharp title="counter/counter.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class Counter : RpAddon
{
	// In memory only: back to 0 when the server restarts or the addon is turned off.
	public int Jumps { get; set; }

	// The one that's running, or null when the addon is off.
	public static Counter Get() => RpAddon.Find<Counter>();
}

public static class CounterCommands
{
	[Command( "countjump", Help = "Count a jump.", Category = "Counter" )]
	public static void Count( CommandContext ctx )
	{
		var counter = Counter.Get();
		if ( counter == null ) return;
		counter.Jumps++;
		ctx.Ok( $"That's {counter.Jumps} jumps today." );
	}
}
```

Always allow for `Get()` being null: a click or a timer can arrive just after somebody turned the addon off. For what should survive a restart, see [Saving](saving.md). For what a single player did until they leave, there's `player.Temp`, a dictionary on the server.

## Names

- **Class names have to be different from those of every other addon.** Start them with the name of yours: `LemonadeStand`, not `Stand`.
- **Don't put your classes in `namespace DorkRP`.** Use no namespace, or your own. The game wouldn't see those screens as an addon's, and wouldn't make them again after a reload.
- **Ids are for ever.** Job ids, item ids, command names and the names you give `PlayerData` end up in saves. Start them with the name of your addon too.
