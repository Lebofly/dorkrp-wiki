---
icon: lucide/scale
description: React to what happens on the server, say no to things, and change what the game does.
---

# Events and rules

Your `RpAddon` class has methods the game calls when something happens, or when it wants to know whether something may happen. Override the ones you need. They all run **on the server only**.

```csharp title="cityrules/cityrules.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class CityRules : RpAddon
{
	[Property, Title( "Reward for a kill as police" ), Range( 0, 5000 )]
	public int Reward { get; set; } = 100;

	// Everybody in a vest takes a little less from everything.
	public override void OnPlayerDamage( RpPlayer victim, RpPlayer attacker, DamageInfo damage )
	{
		if ( victim.Armor > 0 ) damage.Damage *= 0.9f;
	}

	public override void OnPlayerDied( RpPlayer victim, RpPlayer attacker, DamageInfo damage )
	{
		// The attacker is null for a fall, and the victim themselves for their own grenade.
		if ( !attacker.IsValid() || attacker == victim || !attacker.IsPolice || !victim.IsWanted ) return;
		attacker.AddMoney( Reward, "stopped somebody who was wanted" );
		Notify.To( attacker, $"{RpConfig.Money( Reward )} for stopping {victim.RpName}.", NotifyKind.Money );
	}

	// A reason says no, and the player is told what it is. Null says yes.
	public override string CanBuy( RpPlayer player, BuyDef item )
	{
		return item.Kind == BuyKind.Weapon && player.IsWanted ? "Nobody sells weapons to somebody who's wanted." : null;
	}

	public override int ChangePay( RpPlayer player, int amount ) => player.IsArrested ? 0 : amount;
}
```

## Something happened

| Method | When |
|---|---|
| `OnPlayerJoined( player )` | somebody joined |
| `OnPlayerSpawned( player )` | they spawned, also after dying |
| `OnPlayerLeaving( player )` | just before they go. The last moment they can still die or be arrested |
| `OnPlayerLeft( player )` | they've left |
| `OnPlayerDamage( victim, attacker, damage )` | somebody is about to be hurt. Change `damage.Damage`, or set it to 0 to block it |
| `OnPlayerDied( victim, attacker, damage )` | somebody died. It runs before they lose what they're holding |
| `OnJobChanged( player, oldJob, newJob )` | they took another job |
| `OnArrested( player, officer )` | they went to jail |
| `OnReleased( player )` | they came out |
| `OnConfiscated( player, officer, weaponId )` | an officer searched them and took this |
| `OnWanted( player, officer, reason )` | the police want them |
| `OnUnwanted( player )` | they don't any more |
| `OnLog( category, text )` | a line went into the server's log, such as money, kill, admin, door, job, buy, chat or join |

`attacker` and `officer` can be null. So can `oldJob`.

`damage.Tags` says what hurt them: `bullet`, `buckshot`, `melee`, `explosion`, `burn`, `fire`, `fall`, and `head` for a hit to the head.

!!! note "Leaving"
    Use `OnPlayerLeaving` for what a player shouldn't escape by leaving, such as dropping a bag of stolen money. Use `OnPlayerLeft` to tidy up.

## May it happen?

These return a `string`. A reason means no, and the player is told. `null` means yes. With several addons, the first one that says no wins.

| Method | About |
|---|---|
| `CanBuy( player, item )` | buying something from the shop |
| `CanTakeJob( player, job )` | taking a job |
| `CanRunCommand( player, command, text )` | using a chat command |
| `CanChat( player, channel, text )` | saying something. `channel` is `say`, `w`, `y`, `me`, `ooc`, `looc`, `pm`, `g`, `advert` or `radio`. Messages on the phone don't come past here |
| `CanBuyProperty( player, door )` | buying a property |
| `CanOpenDoor( player, door )` | opening a door |
| `CanArrest( officer, target )` | arresting somebody, and putting handcuffs on them |

Keep these quick. Some are asked often, and players wait for the answer.

## Change what happens

| Method | What to return |
|---|---|
| `int ChangePay( player, amount )` | the new wage. When several addons change it, each gets the result of the one before |
| `Transform? PickSpawn( player )` | where they spawn, or null to leave it to the game |
| `bool Survives( victim, attacker, damage, beyond )` | true when you kept them alive. Damage is about to kill them, after armour. Give them health yourself. `beyond` is how much more it was than they had left |
| `bool TakesDelivery( player, item )` | true when you hand over what they just paid for yourself, later or somewhere else |

`Survives` is how [being downed](../activities/downed.md) works, and `TakesDelivery` is how [black market](../activities/black-market.md) orders end up at a drop.

```csharp title="secondchance/secondchance.csx"
using System;
using Sandbox;
using DorkRP;

// The first hit that would kill somebody in their life leaves them with a little health instead.
public sealed class SecondChance : RpAddon
{
	const string Key = "secondchance.used";

	public override void OnPlayerSpawned( RpPlayer player ) => player.Temp.Remove( Key );

	public override bool Survives( RpPlayer victim, RpPlayer attacker, DamageInfo damage, float beyond )
	{
		if ( victim.Temp.ContainsKey( Key ) || damage.Tags.Has( "explosion" ) ) return false;
		victim.Temp[Key] = true;
		victim.Health = 10;
		Notify.To( victim, "That was close.", NotifyKind.Warning );
		return true;
	}
}
```

## On every computer

These aren't events of the server. They're the life of the class itself.

| Method | Runs on | When |
|---|---|---|
| `OnSettings` | every computer | the settings were filled in, or one changed |
| `OnStart` | every computer | once, when the addon starts. Not after a reload |
| `OnUpdate` | every computer | every frame |
| `OnDestroy` | every computer | the addon is gone |
| `OnStopping` | server | the addon is being turned off, and its classes are still there |

`OnUpdate` runs up to hundreds of times a second. For something that happens now and then, let a timer hold it back:

```csharp title="payrise/payrise.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class PayRise : RpAddon
{
	[Property, Title( "Minutes between presents" ), Range( 1, 120 )]
	public int Minutes { get; set; } = 30;

	[Property, Title( "How much" ), Range( 1, 10000 )]
	public int Amount { get; set; } = 250;

	TimeUntil _next;

	protected override void OnStart() => _next = Minutes * 60f;

	protected override void OnUpdate()
	{
		if ( !Networking.IsHost || _next > 0 ) return;
		_next = Minutes * 60f;
		foreach ( var player in RpPlayer.All.ToArray() )
			if ( player.IsAlive && !player.IsAfk ) player.AddMoney( Amount, "a present from the city" );
		Notify.All( $"Everybody got {RpConfig.Money( Amount )}.", NotifyKind.Money );
	}
}
```

## Clean up in `OnStopping`

When an owner turns your addon off, its classes disappear. Whatever they made stays, and nothing can use or remove it any more. So take back:

- everything you spawned: `foreach ( var thing in Game.ActiveScene.GetAllComponents<MyThing>().ToArray() ) thing.GameObject.Destroy();`
- tools and weapons in people's hands: `player.Inventory.Take( "my_tool" )`
- your jobs: `JobSystem.Force( player, JobSystem.DefaultJob )`
- anything you changed about a player, such as `Burden` or `IsFrozen`

Add `.ToArray()` when you change something while you go through a list. What's saved can stay: people like finding their records when the addon comes back.
