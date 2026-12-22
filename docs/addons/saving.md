---
icon: lucide/save
description: Remember things about players, about the server and about each map, and get them to who needs to see them.
---

# Saving

There are three kinds of memory. Make one as a property of your `RpAddon`. Each saves itself, and gets to the right players by itself.

| | What it keeps | On the server | On a player's computer |
|---|---|---|---|
| `PlayerData<T>` | something about each player | `Of( player )`, `Of( steamId )`, then `Changed( player )` | `Mine`, `HasMine` |
| `SharedData<T>` | one thing for the whole server | `Value`, then `Changed()` | `Value`, `HasValue` |
| `MapData<T>` | something for each map | `Value`, then `Changed()`, also `IsNew` and `Map` | nothing |

```csharp title="wishes/wishes.csx"
using System;
using Sandbox;
using DorkRP;

// A class of your own, with public properties that have get and set.
public sealed class WishesSave
{
	public int Made { get; set; }
	public List<string> Last { get; set; } = new List<string>();
}

public sealed class WishesTotal
{
	public int Coins { get; set; }
	public string LastName { get; set; } = "";
}

public sealed class Wishes : RpAddon
{
	public PlayerData<WishesSave> Saves { get; private set; } = new PlayerData<WishesSave>( "wishes/players" );
	public SharedData<WishesTotal> Total { get; private set; } = new SharedData<WishesTotal>( "wishes/total" );

	public static Wishes Get() => RpAddon.Find<Wishes>();

	[Command( "wish", Help = "Throw a coin in the well and make a wish.", Usage = "<wish>", Category = "Wishes", Cooldown = 5 )]
	public static void Make( CommandContext ctx )
	{
		var wishes = Get();
		if ( wishes == null ) return;
		var wish = RpChat.Clean( ctx.Text, 100 );
		if ( wish.Length == 0 || !ctx.Player.TryPay( 1, "a wish" ) )
		{
			ctx.Fail( "A wish costs a dollar and a few words." );
			return;
		}

		// Look, change, say so.
		var save = wishes.Saves.Of( ctx.Player );
		save.Made++;
		save.Last.Add( wish );
		// Don't let it grow for ever.
		if ( save.Last.Count > 10 ) save.Last.RemoveAt( 0 );
		wishes.Saves.Changed( ctx.Player );

		wishes.Total.Value.Coins++;
		wishes.Total.Value.LastName = ctx.Player.RpName;
		wishes.Total.Changed();
		ctx.Ok( $"That's {wishes.Total.Value.Coins} coins in the well." );
	}
}
```

## The rules

- **Say `Changed` after every change.** That's what saves it, and what sends it to who's looking. Without it, everything seems fine until the server restarts.
- **Start the name with your addon:** `"wishes/players"`. Two addons with the same name would read each other's.
- `Of`, `Value` and `Mine` are never null. On a player's computer they're empty until the real one has arrived. `HasMine` and `HasValue` say whether it has.
- `Of( steamId )` also works for somebody who isn't on the server. Call `Changed( steamId )` right after.
- `Revision` goes up when something changed, for a panel you make by hand.
- What isn't a public property with `get` and `set` isn't saved.

!!! warning "Who can read it"
    A player can read **all** of their own `PlayerData`, and everybody can read `SharedData`, whether you show it or not. For what they shouldn't see, set `Saves.IsSecret = true;` in `OnStart`, or put the class in a `.server.csx`. Then nothing is sent, and `Mine` stays empty.

## When your class changes

New properties are fine: old saves get the default you gave them. Something you took away is left out the next time it's saved. If you have to turn old values into new ones, add `IAfterLoad`:

```csharp title="pets/pets.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class PetsSave : IAfterLoad
{
	// Up to version 1 there was only one.
	public string Name { get; set; } = "";
	public List<string> Names { get; set; } = new List<string>();

	public void AfterLoad()
	{
		if ( Name.Length > 0 && Names.Count == 0 ) Names.Add( Name );
		Name = "";
	}
}

public sealed class Pets : RpAddon
{
	public PlayerData<PetsSave> Saves { get; private set; } = new PlayerData<PetsSave>( "pets/players" );
}
```

## Something else to save

For any other file there's `GameData`, on the server:

| | |
|---|---|
| `Write( path, thing )` | save something |
| `ReadOrNull<T>( path )` | read it. Null when it isn't there or damaged |
| `Exists( path )`, `Delete( path )`, `Find( folder )` | |
| `OwnPath( path )` | a path for what belongs to this server alone, because several servers can share a database |

Everything on this page is a file in the server's data folder, or a document in the owner's [database](../server/database.md) if there is one. You don't have to do anything for that.

## For a while only

| How long | Where |
|---|---|
| until the player leaves | `player.Temp["myaddon.key"]`, on the server |
| until the addon or the server stops | a property in your `RpAddon` |
| for one thing in the world | a property of your `RpEntity` |

Things in the world aren't saved when the server restarts. For what an owner placed, use [`MapData`](map-places.md) and make them again when the addon starts.
