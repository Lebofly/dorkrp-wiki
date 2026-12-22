---
icon: lucide/trophy
description: Keep a list of the best players, and give people a sign by their name.
---

# Leaderboards and flair

## Leaderboards

Register a board in a `[Content]` method and send in scores from the server. Every leaderboard sign in the world lists it by itself, and owners can put up one that shows only yours.

```csharp title="jumpcontest/jumpcontest.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class JumpContest : RpAddon
{
	const string Board = "jumpcontest";

	[Content]
	public static void Register()
	{
		// Id, title, icon, colour, and what it says while it's empty.
		Registry.Add( new LeaderboardDef( Board, "Highest jump", "north", Color.Parse( "#5aa9e6" ) ?? Color.White, "Nobody has jumped yet" ) { Champion = "Kangaroo" } );
	}

	[Command( "jumpcontest", Help = "See how high you are.", Category = "Jump contest", Cooldown = 5, Alive = true, Free = true )]
	public static void Measure( CommandContext ctx )
	{
		var player = ctx.Player;
		var ground = player.Scene.Trace.Ray( player.WorldPosition + Vector3.Up * 4, player.WorldPosition + Vector3.Down * 2000 ).IgnoreGameObjectHierarchy( player.GameObject ).Run();
		if ( !ground.Hit || player.IsNoclip ) return;
		var height = player.WorldPosition.z - ground.HitPosition.z;
		Leaderboards.Report( Board, player, height, $"{height:n0} inches" );
		ctx.Ok( $"You're {height:n0} inches up." );
	}
}
```

`Leaderboards.Report( id, player, score, "what people read", "what it was for" )` is all there is to it. Only somebody's **best** score counts, and the highest wins. So:

- **For a total**, such as cups sold, send in the new total every time.
- **For a time**, where less is better, send something that gets bigger as the time gets smaller: `3600 / seconds`.

Whoever is first has a flair by their name for as long as they are, with the board's icon and colour. `Champion` is what it says. Without it, it's "#1" and the title.

`Leaderboards.Top( id )` gives the list, for a page of your own.

## Flair

Flair is a small sign by a player's name: in the chat, over their head and on the player list.

```csharp title="supporters/supporters.csx"
using System;
using Sandbox;
using DorkRP;

public static class SupportersContent
{
	[Content]
	public static void Register()
	{
		// Given by somebody.
		Registry.Add( new FlairDef
		{
			Id = "supporter",
			Name = "Supporter",
			Icon = "favorite",
			Color = Color.Parse( "#7a3fd0" ) ?? Color.White,
			About = "Helps pay for the server.",
		} );

		// Earned: they have it while this is true.
		Registry.Add( new FlairDef
		{
			Id = "supporters_rich",
			Name = "Well off",
			Icon = "diamond",
			IconOnly = true,
			Color = Color.Parse( "#59c9d9" ) ?? Color.White,
			About = "Carries more than a hundred thousand in cash.",
			Has = player => player.Money > 100000,
		} );
	}
}
```

Give it to somebody for good with `Flairs.Give( player, "supporter" )` on the server, and take it back with `Flairs.Take`. Owners can do the same with `/giveflair` and `/takeflair`.

| `FlairDef` | |
|---|---|
| `Has` | who has earned it. Every computer asks this a few times a second, so only use what every player can see, and keep it short |
| `Short` | what it says in the chat, where there's less room |
| `IconOnly` | leaves out the name |
| `Shines` | light runs over it now and then. For the hard ones to get |
| `Places` | where it's shown |
| `SortOrder` | the lowest goes first. Only the first few of a player are shown |

A flair can also go on a single line of chat: `new ChatLine( "[Lottery]", "#f5c22e", "Homer won!", "#ffffff" ) { Flair = "supporter" }`.
