---
icon: lucide/cooking-pot
description: Short, complete scripts for common things, ready to copy into your addons folder.
---

# Recipes

Each of these is a whole addon. Make a folder in `addons/`, put the script in it, press **Reload**, and change it from there.

## Words nobody can say

The list stays on the server, because the name ends in `.server.csx`.

```csharp title="words/words.server.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class WordsAddon : RpAddon
{
	[Property, Title( "Words nobody can say" ), Description( "With commas between them." )]
	public string Words { get; set; } = "";

	public override string CanChat( RpPlayer player, string channel, string text )
	{
		foreach ( var word in Words.Split( ',' ) )
			if ( word.Trim().Length > 0 && text.Contains( word.Trim(), StringComparison.OrdinalIgnoreCase ) ) return "Not here.";
		return null;
	}
}
```

Don't put jobs, items, menus or things in the world in one of these: players need to have those too.

## A present for new players

```csharp title="newcomers/newcomers.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class Newcomers : RpAddon
{
	[Property, Title( "Money for new players" ), Range( 0, 100000 )]
	public int Money { get; set; } = 1000;

	public override void OnPlayerJoined( RpPlayer player )
	{
		if ( !player.IsFirstVisit || Money <= 0 ) return;
		player.AddMoney( Money, "a present for a new player" );
		Notify.To( player, $"Welcome! Here's {RpConfig.Money( Money )} to get you started.", NotifyKind.Money, 12 );
		Notify.All( $"{player.RpName} is new in town. Say hello." );
	}
}
```

## Night shift pay

Change a wage by something that's going on.

```csharp title="nightshift/nightshift.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class NightShift : RpAddon
{
	[Property, Title( "Extra for the police while people are wanted" ), Description( "In percent, for every wanted player." ), Range( 0, 100 )]
	public int Extra { get; set; } = 10;

	public override int ChangePay( RpPlayer player, int amount )
	{
		if ( !player.IsPolice ) return amount;
		var wanted = RpPlayer.All.Count( x => x.IsWanted );
		return amount + amount * Extra * wanted / 100;
	}
}
```

## A tip jar for the whole server

A section at the bottom of a page that's there already, with one number that everybody sees.

```csharp title="cityjar/cityjar.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

public sealed class CityJarSave
{
	public int Money { get; set; }
	public string Last { get; set; } = "";
}

public sealed class CityJar : RpAddon
{
	// One thing for the whole server, that everybody can see.
	public SharedData<CityJarSave> Jar { get; private set; } = new SharedData<CityJarSave>( "cityjar/jar" );

	public static CityJar Get() => RpAddon.Find<CityJar>();
}

// "Jobs" is the title of the page it goes on.
[PageSection( "Jobs" )]
public sealed class CityJarSection : PageSection
{
	protected override void Build( UiPart section )
	{
		var jar = CityJar.Get()?.Jar.Value;
		if ( jar == null ) return;
		section.Title( "Tip jar" );
		section.Fact( RpConfig.Money( jar.Money ), jar.Last.Length > 0 ? $"last one from {jar.Last}" : "nobody yet" );
		var amount = section.Number( "How much", 10, 5, 100, 5 );
		section.Button( $"Tip {RpConfig.Money( amount )}", () => CityJarNet.Tip( amount ), "savings" ).Main().Off( !RpPlayer.Local.CanAfford( amount ) );
	}
}

public static class CityJarNet
{
	[Rpc.Host]
	public static void Tip( int amount )
	{
		var player = RpPlayer.For( Rpc.Caller );
		var jar = CityJar.Get();
		if ( !player.IsValid() || jar == null || amount < 5 || amount > 100 || !RpChat.Ready( player, "cityjar.tip", 1 ) ) return;
		if ( !player.TryPay( amount, "the tip jar" ) ) return;
		jar.Jar.Value.Money += amount;
		jar.Jar.Value.Last = player.RpName;
		jar.Jar.Changed();
	}
}
```

## Something every few minutes

A fact of the day in the chat, from a list the owner writes.

```csharp title="facts/facts.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class FactsAddon : RpAddon
{
	[Property, Title( "What to say" ), Description( "With a | between them." )]
	public string Facts { get; set; } = "Press TAB for the menu.|Type /911 to call the police.";

	[Property, Title( "Minutes in between" ), Range( 1, 120 )]
	public int Minutes { get; set; } = 10;

	TimeUntil _next = 60;
	int _at;

	protected override void OnUpdate()
	{
		if ( !Networking.IsHost || _next > 0 ) return;
		_next = Minutes * 60f;
		var facts = Facts.Split( '|' ).Where( x => x.Trim().Length > 0 ).ToArray();
		if ( facts.Length == 0 ) return;
		_at = (_at + 1) % facts.Length;
		Notify.ChatAll( new ChatLine( "[Tip]", RpChat.Gold, facts[_at].Trim(), RpChat.White ) );
	}
}
```

## A bounty on whoever killed you

Remember something about a player until they leave, and do something with it later.

```csharp title="revenge/revenge.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class Revenge : RpAddon
{
	const string Key = "revenge.killer";

	[Property, Title( "Reward for getting even" ), Range( 0, 10000 )]
	public int Reward { get; set; } = 50;

	public override void OnPlayerDied( RpPlayer victim, RpPlayer attacker, DamageInfo damage )
	{
		if ( !attacker.IsValid() || attacker == victim ) return;
		// Was this the one who killed them last time?
		if ( attacker.Temp.TryGetValue( Key, out var killer ) && killer is ulong id && id == victim.SteamId )
		{
			attacker.Temp.Remove( Key );
			attacker.AddMoney( Reward, "revenge" );
			Notify.To( attacker, "You got even.", NotifyKind.Money );
			return;
		}
		victim.Temp[Key] = attacker.SteamId;
	}
}
```

## A room only some jobs can enter

```csharp title="staffonly/staffonly.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class StaffOnly : RpAddon
{
	[Property, Title( "Name of the property" ), Description( "Whoever isn't in the government can't open its doors." )]
	public string Building { get; set; } = "";

	public override string CanOpenDoor( RpPlayer player, RpDoor door )
	{
		if ( Building.Length == 0 || door.PropertyName != Building ) return null;
		return player.IsGovernment ? null : "City staff only.";
	}
}
```

## More, elsewhere in this guide

| | |
|---|---|
| Give somebody money, with every check | [Chat commands](commands.md) |
| A button on every player | [Chat commands](commands.md#a-button-on-every-player) |
| A thing with money in it that can be broken | [Entities](entities.md) |
| A lamp made of parts, with a switch | [Entities](entities.md#building-its-looks) |
| Something to hold that makes a noise | [Held items](held-items.md) |
| Survive one deadly hit | [Events and rules](events.md#change-what-happens) |
| A message from the staff in a window | [Pages, windows and HUD](screens.md#a-window) |
| Things an owner places on the map, with a tool | [Places on the map](map-places.md) |
| A vote, and a coin flip between two players | [Joining in with the game](game-systems.md#votes-and-questions) |
| A box that thieves can crack | [Joining in with the game](game-systems.md#something-to-crack) |
