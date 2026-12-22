---
icon: lucide/users
description: Find players, move money, hand out items, change jobs and tell people things.
---

# Players and money

`RpPlayer` is a player. There's one for each person on the server, from when they join until they leave. Dying hides their body and keeps the object, so you can hold on to it.

## Finding them

| | |
|---|---|
| `RpPlayer.All` | everybody |
| `RpPlayer.Local` | whoever sits at this computer. Null on a dedicated server |
| `RpPlayer.For( Rpc.Caller )` | who called an `[Rpc.Host]` method |
| `RpPlayer.BySteamId( id )` | by SteamId |
| `RpPlayer.Find( text )` | everybody whose name fits what somebody typed |
| `RpPlayer.FromObject( gameObject )` | who an object, a weapon or a hit belongs to |

Check `player.IsValid()` when you kept one for a while: they can have left. To remember somebody for longer than that, keep their `SteamId`.

## Money

Players have cash on them (`Money`), and an account (`Bank`). All of this is on the server.

| | |
|---|---|
| `player.CanAfford( amount )` | works on their own computer too, to grey out a button |
| `player.TryPay( amount, "what for" )` | takes it and says true, or does nothing and says false |
| `player.AddMoney( amount, "what for" )` | gives cash |
| `player.AddBank( amount, "what for" )` | puts it in their account |
| `RpConfig.Money( 1250 )` | `$1,250`, the way the game writes it |

!!! warning "Use `TryPay` to take money"
    Don't check `CanAfford` and then add a negative amount. `TryPay` does both at once, so there's no gap in between. And always check an amount that came from a player: a negative price is a free cash machine.

The words you give end up in the server's log, so that staff can see where money came from.

## What they are

| | |
|---|---|
| `RpName`, `SteamId`, `Connection` | |
| `JobId`, `Job`, `JobName` | the job's id, its `JobDef`, and what it's called |
| `IsPolice`, `IsMayor`, `IsGovernment` | by the powers of their job |
| `InGroup( "police" )` | their job is in a group |
| `IsAlive`, `IsDowned`, `IsArrested`, `IsCuffed`, `IsWanted` | |
| `IsAfk`, `IsAsleep`, `IsFrozen`, `IsNoclip` | |
| `HasLicense` | a gun licence |
| `IsFirstVisit` | they've never been on this server before |

`RpWeapon.CanAct( player )` is the short way to ask whether they can do things with their hands: alive, awake, and not in handcuffs.

## What staff can do

Ask `player.Allows( "power", Rank.Admin )`. The rank is who has it normally, and what the owner gave or took away counts. Don't compare `player.Rank` yourself.

## Changing them

All on the server.

| | |
|---|---|
| `Health`, `MaxHealth`, `Armor`, `Hunger` | set them. Hunger is 100 when full |
| `Heal( amount )`, `Kill( attacker )` | |
| `Teleport( position, rotation )` | |
| `IsFrozen` | they can't move |
| `Burden` | how much what they carry slows them down: 0 is not at all, 0.5 is half as fast. Put it back to 0 yourself |
| `Inventory.Give( id )`, `Inventory.Take( id )` | something to hold |
| `Inventory.Has( id )`, `Inventory.ActiveId` | what they have, and what's in their hands |
| `JobSystem.Force( player, job )` | another job, without asking |
| `Temp` | a dictionary to remember something until they leave |

## What they look at

`player.Look( distance )` on the server gives the hit of a trace from their eyes, and `player.LookAt<RpDoor>()` gives the thing itself if it's one of those. `player.AimRay` is where they look from and to.

```csharp title="doorbell/doorbell.csx"
using System;
using Sandbox;
using DorkRP;

public static class Doorbell
{
	[Command( "ring", Help = "Ring the bell of the door you're looking at.", Category = "Doorbell", Cooldown = 5, Free = true, Alive = true )]
	public static void Ring( CommandContext ctx )
	{
		var door = ctx.Player.LookAt<RpDoor>();
		if ( !door.IsValid() )
		{
			ctx.Fail( "Look at a door." );
			return;
		}
		EconomyFx.Sound( EconomyFx.Ding, door.Center );
		var owner = door.Owner;
		if ( owner.IsValid() ) Notify.To( owner, $"{ctx.Player.RpName} is at the door of {door.Label}." );
		else ctx.Ok( "Nobody lives here." );
	}
}
```

## Telling them things

All on the server.

| | |
|---|---|
| `Notify.To( player, text, NotifyKind.Success, seconds )` | a message at the side. `Info`, `Success`, `Error`, `Warning`, `Money` or `Purchase` |
| `Notify.Error( player, text )` | the same, in red |
| `Notify.All( text )` | everybody |
| `Notify.Where( x => x.IsPolice, text )` | everybody it's true for |
| `Notify.BannerAll( title, text )` | big, in the middle. Keep it for things that matter to the whole city |
| `RpChat.Act( player, "plays a tune" )` | "* Homer plays a tune", for people nearby |
| `RpChat.Say( player, text )` | as if they said it |
| `RpLog.Write( "category", text )` | the server's log |

`RpChat.Ready( player, "myaddon.bell", 5 )` is a cooldown that explains itself: it's false when they did this less than five seconds ago, and tells them. Use it in every `[Rpc.Host]` method.
