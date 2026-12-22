---
icon: lucide/blocks
description: Use the game's police, votes, emergency calls and locks from your own addon.
---

# Joining in with the game

Your addon is more fun when the rest of the city has something to do with it. These are the parts of the game you can call. Everything here runs on the server, unless it says otherwise.

## The police

| | |
|---|---|
| `Police.SetWanted( target, officer, "reason" )` | name somebody a suspect. With `null` for the officer it always goes ahead |
| `Police.ClearWanted( target )` | |
| `Police.Arrest( target, officer )` | arrest somebody, by the rules. Tells the officer why not |
| `Police.ForceArrest( target, null, seconds )` | without the rules. 0 seconds is the server's own time |
| `Police.Release( target )` | let them out |
| `Police.HasWarrant( target )`, `Police.GiveWarrant( target, officer, reason )` | works on any computer, and gives one |

A crime of your own usually goes like this: somebody does it, there's a chance that it's noticed, and the police hear where.

```csharp title="atmprank/atmprank.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class AtmPrank : RpAddon
{
	[Property, Title( "Chance that somebody notices" ), Description( "Out of 100." ), Range( 0, 100 )]
	public int Noticed { get; set; } = 40;

	public static AtmPrank Get() => RpAddon.Find<AtmPrank>();

	[Command( "graffiti", Help = "Write something on the wall you're looking at.", Category = "Graffiti", Cooldown = 30, Alive = true, Free = true )]
	public static void Spray( CommandContext ctx )
	{
		var addon = Get();
		var look = ctx.Player.Look( 100 );
		if ( addon == null || !look.Hit || MathF.Abs( look.Normal.z ) > 0.5f )
		{
			ctx.Fail( "Stand in front of a wall." );
			return;
		}
		RpChat.Act( ctx.Player, "sprays something rude on the wall" );
		if ( Random.Shared.Int( 1, 100 ) > addon.Noticed ) return;

		// Every officer gets it in the chat and on their phone, with the place.
		Emergency.Alarm( "Graffiti", "Somebody is painting a wall.", look.HitPosition );
		Police.SetWanted( ctx.Player, null, "graffiti" );
	}
}
```

## Calls for help

| | |
|---|---|
| `Emergency.Alarm( "Bank", "The alarm is ringing", position )` | tells every officer in the chat and on their phone, with the place |
| `Emergency.Send( from, Emergency.MedicCall, "text" )` | a call from a player, to the medics. `PoliceCall` goes to the police |
| `Emergency.OnDuty( Emergency.MedicCall )` | how many could come. Works on any computer |
| `Emergency.Request( service, text )` | on a player's computer: they call themselves |

Ask `OnDuty` before you make something depend on a medic or an officer, and have an answer for when there's nobody.

## Votes and questions

`Votes.Start` asks everybody it's true for, and calls you once with the result. `Votes.Ask` asks one player. They see the same cards as for the game's own votes.

```csharp title="partyvote/partyvote.csx"
using System;
using Sandbox;
using DorkRP;

public static class PartyVote
{
	[Command( "partyvote", Help = "Ask the city for a party. Everybody pays a little if they want one.", Category = "Party", Cooldown = 300 )]
	public static void Ask( CommandContext ctx )
	{
		var name = ctx.Player.RpName;
		Votes.Start( "A party?", $"{name} wants a party in the park.", 20, x => true, ( yes, no ) => Count( yes, no ) );
	}

	static void Count( int yes, int no )
	{
		if ( yes > no ) Notify.BannerAll( "Party!", "Everybody to the park." );
		else Notify.All( "No party today." );
	}

	[Command( "coinflip", Help = "Ask somebody to flip a coin for $100.", Usage = "<player>", Category = "Party", Cooldown = 10, Free = true )]
	public static void Flip( CommandContext ctx )
	{
		var me = ctx.Player;
		var other = ctx.Target( 0 );
		if ( !other.IsValid() || other == me ) return;
		// No answer, and leaving, count as no.
		Votes.Ask( other, "Flip a coin?", $"{me.RpName} wants to flip a coin for $100.", 15, yes => Settle( me, other, yes ) );
	}

	static void Settle( RpPlayer me, RpPlayer other, bool yes )
	{
		// Fifteen seconds is a long time: check everything again.
		if ( !me.IsValid() || !other.IsValid() ) return;
		if ( !yes )
		{
			Notify.To( me, $"{other.RpName} doesn't want to." );
			return;
		}
		if ( !me.CanAfford( 100 ) || !other.CanAfford( 100 ) )
		{
			Notify.To( me, "One of you can't afford it." );
			return;
		}
		var winner = Random.Shared.Int( 0, 1 ) == 0 ? me : other;
		var loser = winner == me ? other : me;
		if ( !loser.TryPay( 100, "a coin flip" ) ) return;
		winner.AddMoney( 100, "a coin flip" );
		Notify.To( winner, "You won the flip.", NotifyKind.Money );
		Notify.To( loser, "You lost the flip." );
	}
}
```

## Something to crack

The cracking kit from the [Vaults](../activities/vaults.md) addon opens anything that's an `ICrackable`. Add that to your entity, and thieves can work on it without you writing a mini-game. Your addon needs nothing from the other one: without the kit, nobody can crack it.

```csharp title="strongbox/strongbox.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class Strongbox : RpEntity, ICrackable
{
	[Sync( SyncFlags.FromHost )] public int Inside { get; set; }

	public override bool CanBreak => false;
	public override string UsePrompt => RpPlayer.Local.IsValid() && RpPlayer.Local.SteamId == OwnerSteamId ? "Put $100 in" : null;
	public override string UseDetail => $"{RpConfig.Money( Inside )} in it";

	// Every computer: whose it is, and how hard. 1 is a small home safe, 3 a vault door, 5 the bank.
	public RpPlayer CrackOwner => Owner;
	public int CrackLevel => 1;
	public string WhyNotCrack( RpPlayer by ) => Inside == 0 ? "It's empty." : null;

	// Server. The kit has checked the distance and that they may.
	public void OnCrackStarted( RpPlayer by ) { }
	public void OnCrackFailed( RpPlayer by )
	{
		var owner = Owner;
		if ( owner.IsValid() ) Notify.To( owner, "Your strongbox made a noise.", NotifyKind.Warning );
	}
	public void OnCracked( RpPlayer by )
	{
		by.AddMoney( Inside, "a cracked strongbox" );
		Inside = 0;
	}

	protected override void OnUse( RpPlayer player )
	{
		if ( player.SteamId == OwnerSteamId && player.TryPay( 100, "into a strongbox" ) ) Inside += 100;
	}

	[Content]
	public static void Register()
	{
		Registry.Add( new BuyDef
		{
			Id = "strongbox", Name = "Strongbox", Category = "Other", Price = 400, Max = 1, Icon = "lock",
			Create = player => RpEntity.Build<Strongbox>( Model.Load( "models/dev/box.vmdl" ), "Strongbox", Color.Gray, 0.4f, 200 ),
		} );
	}
}

public sealed class StrongboxAddon : RpAddon
{
	public override void OnStopping()
	{
		foreach ( var box in Game.ActiveScene.GetAllComponents<Strongbox>().ToArray() )
		{
			// It's their money. Give it back.
			var owner = box.Owner;
			if ( owner.IsValid() && box.Inside > 0 ) owner.AddMoney( box.Inside, "back from a strongbox" );
			box.GameObject.Destroy();
		}
	}
}
```

## Doors

`player.LookAt<RpDoor>()` gives the door somebody looks at.

| | |
|---|---|
| `door.Owner`, `door.IsOwner( player )`, `door.CanUse( player )` | whose it is, and who has a key |
| `door.Label`, `door.PropertyName` | |
| `door.IsLocked`, `door.SetLocked( true )` | |
| `door.ForceOpen( player )` | the way a lockpick does. It can't be locked again for a few seconds |
| `door.SetOwner( player )`, `door.Release()` | the whole property, for free |

## Settings of the server

`RpConfig` has what the owner set: `RpConfig.TalkDistance`, `RpConfig.Hunger`, `RpConfig.JailTime` and [many more](../reference/api/index.md). Use them, so that your addon fits the server it's on. Only the server's values count.

## The bank

Players' accounts are in `Bank`, and money that lands there with `player.AddBank` is safe from dying and being robbed. `Bank.Rate` is the interest, and `Bank.HasBanker` says whether somebody has the job.
