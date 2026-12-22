---
icon: lucide/hand
description: Make something people carry and use with their hands, with a look, two buttons and checks on the server.
---

# Held items

Anything somebody carries is a weapon to the game, whether it's a gun, a fishing rod or a tin whistle. For your own, make a class based on `HeldTool` and register it with `Weapons.Add`.

```csharp title="shaker/shaker.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class ShakerTool : HeldTool
{
	public const string Id = "shaker";

	// How it looks, in your own view and in the hand others see.
	protected override ToolLook Look => new ToolLook
	{
		Model = () => Model.Load( "models/citizen_props/sodacan01.vmdl" ),
		ViewPosition = new Vector3( 16, -7, -6 ),
		HandPosition = new Vector3( 3, 0, 0 ),
	};

	TimeSince _sincePlayed = 10;

	// Runs for the player holding it only, when they press the left button.
	public override void PrimaryAttack() => PlayRpc();

	[Rpc.Host]
	void PlayRpc()
	{
		// It really came from whoever holds this, and they're alive and not in handcuffs. Never leave this out.
		if ( !FromHolder( out var player ) || _sincePlayed < 0.4f ) return;
		_sincePlayed = 0;
		PlayForAll( WeaponSounds.Beep, player.AimRay.Position, 1.4f );
	}
}

public sealed class ShakerAddon : RpAddon
{
	[Content]
	public static void Register()
	{
		Weapons.Add( new WeaponDef
		{
			Id = ShakerTool.Id, Name = "Shaker", Slot = 5, SlotOrder = 90, Icon = "music_note",
			// What it looks like on the ground, at its full size.
			WorldModel = () => Model.Load( "models/citizen_props/sodacan01.vmdl" ),
			Create = () => HeldTool.Build<ShakerTool>( "Shaker", 0.5f ),
		} );
		Registry.Add( new BuyDef
		{
			Id = ShakerTool.Id, Name = "Shaker", Category = "Music", Price = 20, Icon = "music_note",
			Description = "A can with a few beans in it. Sorry, everybody.",
			Create = player => WeaponFactory.Create( ShakerTool.Id ),
		} );
	}

	public override void OnStopping()
	{
		foreach ( var player in RpPlayer.All.ToArray() ) player.Inventory.Take( ShakerTool.Id );
		foreach ( var dropped in Game.ActiveScene.GetAllComponents<DroppedWeapon>().ToArray() )
			if ( dropped.WeaponId == ShakerTool.Id ) dropped.GameObject.Destroy();
	}
}
```

The two halves of that class are the pattern for everything people hold: `PrimaryAttack` runs on the holder's own computer and only **asks**, and the `[Rpc.Host]` method checks and **does it**.

## Registering it

| `WeaponDef` | |
|---|---|
| `Id`, `Name`, `Icon` | |
| `Slot` | where it is in the inventory: 0 hands and tools, 1 melee, 2 pistols, 3 long guns, 4 heavy, 5 special |
| `SlotOrder` | its place within that slot |
| `CanDrop` | true unless you say otherwise |
| `Illegal` | the police can take it off somebody without a gun licence |
| `Create` | makes one, on the server: `() => HeldTool.Build<MyTool>( "Name", delay )`. `delay` is how many seconds between two uses, and with `automatic: true` it goes on while the button is down |
| `WorldModel` | what it looks like on the ground |

Give it to somebody with `player.Inventory.Give( id )`, and take it with `Take`. Put the id in the `Weapons` of a job, and everybody in that job starts with one.

## How it looks

| `ToolLook` | |
|---|---|
| `Model` | one model |
| `Build` | for something made of parts: `Build = go => ...` adds them to an object |
| `ViewPosition`, `ViewAngles` | in your own view: forward, left and up from the eyes |
| `HandPosition`, `HandAngles` | in the hand others see |
| `Scale`, `Tint` | |
| `Arms = true` | swung by a pair of arms, such as a bat, instead of floating in front of the camera |
| `TwoHanded`, `Grips` | which hands hold it, and where |
| `HoldType` | how the body stands. `"item"` unless you change it |

Getting something to sit well in a hand takes some trying. Turn on **Reload when I save a script**, hold it, and change the numbers.

## What the base gives you

| | |
|---|---|
| `PrimaryAttack()`, `SecondaryAttack()` | the holder's own computer. Override them |
| `FromHolder( out var player )` | server, in an `[Rpc.Host]` method: it came from the holder, and they can act |
| `PlayerInFront( reach )` | the holder's computer: who they're looking at |
| `HeldTool.InReach( me, target, reach )` | server: the target is close enough, in front, and nothing's in between |
| `Swing()` | the holder's computer: swing it, and let everybody see |
| `PlayForAll( sound, position, pitch, volume )` | server: everybody nearby hears it |
| `Player` | who has it |

## Something you use on somebody

The player's computer says who it's about. The server believes none of it, and looks again.

```csharp title="feather/feather.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class FeatherTool : HeldTool
{
	const float Reach = 80;

	protected override ToolLook Look => new ToolLook
	{
		Model = () => Model.Load( "models/dev/box.vmdl" ),
		Scale = 0.1f,
		ViewPosition = new Vector3( 18, -8, -6 ),
	};

	public override void PrimaryAttack()
	{
		Swing();
		var target = PlayerInFront( Reach );
		if ( target.IsValid() ) TickleRpc( target );
	}

	[Rpc.Host]
	void TickleRpc( RpPlayer target )
	{
		if ( !FromHolder( out var player ) || !target.IsValid() || target == player || !target.IsAlive ) return;
		if ( !HeldTool.InReach( player, target, Reach ) || !RpChat.Ready( player, "feather", 2 ) ) return;
		RpChat.Act( target, "can't stop laughing" );
	}
}

public sealed class FeatherAddon : RpAddon
{
	[Content]
	public static void Register()
	{
		Weapons.Add( new WeaponDef { Id = "feather", Name = "Feather", Slot = 5, SlotOrder = 91, Icon = "edit", Create = () => HeldTool.Build<FeatherTool>( "Feather", 0.6f ) } );
		Registry.Add( new BuyDef { Id = "feather", Name = "Feather", Category = "Other", Price = 5, Icon = "edit", Create = player => WeaponFactory.Create( "feather" ) } );
	}

	public override void OnStopping()
	{
		foreach ( var player in RpPlayer.All.ToArray() ) player.Inventory.Take( "feather" );
	}
}
```

## Guns

An addon can sell and give out every gun the game has, with `Kind = BuyKind.Weapon` and the gun's id:

```csharp title="cheapguns/cheapguns.csx"
using System;
using Sandbox;
using DorkRP;

public static class CheapGuns
{
	[Content]
	public static void Register()
	{
		Registry.Add( new BuyDef
		{
			Id = "cheapguns_pistol", Name = "Second-hand pistol", Category = "Pistols", Kind = BuyKind.Weapon, Weapon = "pistol", Price = 300,
			Description = "Don't ask where it's been.",
		} );
	}
}
```

The game's own guns share one list that addons can't add to. For a weapon of your own, make a `HeldTool` and let the server do the hit in its `[Rpc.Host]` method: a trace along `player.AimRay`, then `TakeDamage` on whoever it finds. Be strict there, since that method decides who gets hurt.

## Examples to read

| | |
|---|---|
| Hold a button to throw further, then keep a line tight | `fishing/rod.csx` |
| Hold a button to pour | `weed/can.csx` |
| A case that shows samples to the person in front of you | `blackmarket/case.csx` |
