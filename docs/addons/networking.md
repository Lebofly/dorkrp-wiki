---
icon: lucide/network
description: Share values with Sync, ask the server with Rpc.Host, tell players with Rpc.Broadcast, and keep people from cheating.
---

# Networking

The server decides, and players' computers show and ask. There are three ways to get something from one to the other.

| You want | Use |
|---|---|
| everybody to always know a value | `[Sync( SyncFlags.FromHost )]` on an entity, or [`SharedData` and `PlayerData`](saving.md) |
| a player's computer to ask the server for something | `[Rpc.Host]` |
| the server to make something happen on players' computers | `[Rpc.Broadcast( NetFlags.HostOnly )]` |

## Values everybody sees

```csharp
[Sync( SyncFlags.FromHost )] public int Cups { get; set; }
[Sync( SyncFlags.FromHost )] public string SignText { get; set; } = "";
[Sync( SyncFlags.FromHost )] public RpPlayer Winner { get; set; }
```

- It works on an `RpEntity`, a `HeldTool` or a component on something the server spawned. It doesn't work in an `RpAddon`: that isn't on the network. Use `SharedData` there.
- **Always write `SyncFlags.FromHost`** for things the server decides. Without it, whoever owns the object on the network decides.
- People who join late get the value it has then.
- Only the server sets it. Setting it elsewhere changes nothing for anybody else.
- To do something when it changes, remember the last value and compare in `OnUpdate`.
- Give a `[Sync] float` a float: `Heat = 0f`, not `Heat = 0`. A whole number can go wrong while it runs.
- `[Sync]` doesn't work in a class that other scripts of yours inherit from. Put it in the last class, or in a component of its own.

Setting the same value again costs nothing, but a value that changes every frame costs something for every player. For a clock, sync the moment it ends and let every computer count for itself:

```csharp
[Sync( SyncFlags.FromHost )] public TimeUntil RoundEnds { get; set; }
```

## Ask the server

A method with `[Rpc.Host]` runs on the server, whoever calls it.

```csharp title="wallet/wallet.csx"
using System;
using Sandbox;
using DorkRP;

public static class WalletNet
{
	[Rpc.Host]
	public static void Donate( ulong toId, int amount )
	{
		// Who called? Never let them tell you.
		var player = RpPlayer.For( Rpc.Caller );
		var to = RpPlayer.BySteamId( toId );
		if ( !player.IsValid() || !to.IsValid() || to == player ) return;
		// Does it make sense?
		if ( amount < 1 || amount > 10000 ) return;
		// Are they able to?
		if ( !RpWeapon.CanAct( player ) || player.WorldPosition.Distance( to.WorldPosition ) > 200 ) return;
		// Not too often.
		if ( !RpChat.Ready( player, "wallet.donate", 1 ) ) return;
		// Only now.
		if ( !player.TryPay( amount, $"a gift for {to.RpName}" ) ) return;
		to.AddMoney( amount, $"a gift from {player.RpName}" );
	}
}
```

!!! danger "Anybody can call it, at any time, with anything"
    A player with a changed game can call your method a thousand times a second, with a negative amount, for a door on the other side of the map. The button being grey doesn't stop them. So every `[Rpc.Host]` method finds out who it was, and checks everything again.

Five questions for each one:

1. **Who?** `RpPlayer.For( Rpc.Caller )`, or `FromHolder( out var player )` in a held item. Never a player they send along as themselves.
2. **Does it make sense?** Numbers within limits, texts through `RpChat.Clean( text, 80 )`, ids that exist, lists that aren't endless.
3. **Can they?** Alive, not in handcuffs, close enough, the right job, their own thing.
4. **How often?** `RpChat.Ready( player, "key", seconds )`.
5. **Can they pay?** `TryPay`, and look at what it says.

`OnUse` of an entity and `[Command]` methods have some of this done for you. The game has checked the distance and that they're able to. Money and numbers are still up to you.

## Tell players

A method with `[Rpc.Broadcast]` runs on every computer. With `NetFlags.HostOnly`, only the server can call it. Don't leave that out, or any player could show everybody anything.

```csharp
[Rpc.Broadcast( NetFlags.HostOnly )]
void CheerRpc( string name )
{
	EconomyFx.LocalSound( EconomyFx.Ding, WorldPosition );
}
```

For one player, or a few, put a filter around the call:

```csharp
using ( Rpc.FilterInclude( player.Connection ) ) CheerRpc( player.RpName );
```

- It's for **moments**: a sound, a flash, a window that opens. For what stays true, use `[Sync]`.
- Somebody who joins later never gets it. Neither does somebody who's still loading your scripts.
- It runs on the server too, right there when you call it.

## What can go along

Numbers, `bool`, `string`, `Vector3`, `Rotation`, `Color`, enums, `RpPlayer`, `GameObject` and components, and arrays of those. For more than a few values, make a class and send it as text with `Json.Serialize`, or keep it in `PlayerData`.

## Test it with two

When you host, your computer is also the server, and everything seems to work. The mistakes on this page only show up for the second player. Ask a friend, or start a second copy of the game and join yourself.
