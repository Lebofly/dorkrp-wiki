---
icon: lucide/terminal
description: Add chat commands with help, limits and arguments, and a button on every player.
---

# Chat commands

A public static method with `[Command]` becomes something people can type in chat. It runs on the server.

```csharp title="bribes/bribes.csx"
using System;
using Sandbox;
using DorkRP;

public static class BribesCommands
{
	[Command( "bribe", Help = "Slip somebody some money.", Usage = "<player> <amount>", Category = "Bribes", Cooldown = 2, Free = true )]
	public static void Bribe( CommandContext ctx )
	{
		// A name, a SteamId, "me", or "@" for whoever they're looking at. It tells them when it finds nobody.
		var target = ctx.Target( 0 );
		if ( !target.IsValid() ) return;
		var amount = ctx.Int( 1 ) ?? 0;
		// Always check numbers. Without this, /bribe homer -1000 would take money.
		if ( amount <= 0 || target == ctx.Player )
		{
			ctx.Fail( "Say who and how much, like /bribe homer 50." );
			return;
		}
		if ( !ctx.Player.TryPay( amount, $"a bribe for {target.RpName}" ) )
		{
			ctx.Fail( "You don't have that much on you." );
			return;
		}
		target.AddMoney( amount, $"a bribe from {ctx.Player.RpName}" );
		ctx.Ok( $"You gave {target.RpName} {RpConfig.Money( amount )}." );
		Notify.To( target, $"{ctx.Player.RpName} gave you {RpConfig.Money( amount )}.", NotifyKind.Money );
	}
}
```

It shows up in the help pages by itself, under the category you gave it.

## The attribute

| | |
|---|---|
| `[Command( "name", "second", "third" )]` | up to three names for the same command |
| `Help`, `Usage`, `Category` | for the help pages. `<this>` is needed and `[this]` is optional |
| `Needs = "admin"` | the lowest rank that can use it: `moderator`, `admin` or `superadmin`. Owners can still give it to other ranks |
| `Cooldown = 2` | seconds before the same player can use it again. 0.3 if you leave it out |
| `Alive = true` | not while they're dead |
| `Free = true` | not while they're in jail or in handcuffs |
| `PlayerButton`, `Icon` | a button on every player, see below |

!!! note "Write `Needs`, not `MinRank`"
    The game's own code uses `MinRank = Rank.Admin`. Scripts can't use one of the game's enums in an attribute, so there's `Needs` with the name in quotes.

A command can't replace one that the game has. Its own goes first, and the console says the name is defined twice. Look through [all commands](../reference/commands.md) before you pick one.

## What they typed

`ctx` has everything. For `/note homer "see you" at the bank`:

| | |
|---|---|
| `ctx.Player` | who typed it |
| `ctx.Text` | all of it after the name |
| `ctx.Args` | in words. `"Quoted words"` stay together |
| `ctx.Arg( 0 )` | `homer`, or null when there isn't one |
| `ctx.Rest( 1 )` | everything from the second word on |
| `ctx.Int( 1 )` | a number, or null. `$1,500` works too |
| `ctx.Target( 0 )` | the player they mean, or null. It has told them why |
| `ctx.Ok( text )`, `ctx.Fail( text )` | your answer |

Text that players typed goes through `RpChat.Clean( text, 80 )` before you show it to others: that takes out line breaks and invisible characters, and cuts it off.

## A button on every player

With `PlayerButton`, everybody who may use the command gets a button on each player's card on the **Players** page, and a line in the menu on their name in the chat. It runs the command with that player as the first word.

```csharp title="highfive/highfive.csx"
using System;
using Sandbox;
using DorkRP;

public static class HighFive
{
	[Command( "highfive", Help = "Give somebody a high five.", Usage = "<player>", Category = "High five", Cooldown = 3, PlayerButton = "High five", Icon = "pan_tool" )]
	public static void Give( CommandContext ctx )
	{
		var target = ctx.Target( 0 );
		if ( target.IsValid() ) RpChat.Act( ctx.Player, $"gives {target.RpName} a high five" );
	}
}
```

## From a menu

A page can run a command for whoever sits at the computer: `Commands.Run( "highfive homer" )`, without the slash. That saves you writing an `[Rpc.Host]` method when there's a command for it already.
