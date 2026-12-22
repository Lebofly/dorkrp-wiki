---
icon: lucide/box
description: Make things that stand in the city, that people can use, own, break and carry in their pocket.
---

# Entities

`RpEntity` is the base of everything people can own or use in the world: a printer, a stand, a crate, a cash machine. You make a class based on it, say what the use key does, and the game takes care of physics, ownership, pockets, damage and the network.

```csharp title="tipjar/tipjar.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class TipJar : RpEntity
{
	const int Most = 50;

	// Only the server changes this. Everybody sees the new value.
	[Sync( SyncFlags.FromHost )] public int Inside { get; set; }

	// Runs for whoever is looking at it.
	public override string UsePrompt => IsMine() ? (Inside > 0 ? "Empty it" : null) : "Leave a tip";
	public override string UseIcon => "savings";
	public override string UseDetail => $"{RpConfig.Money( Inside )} in it";

	bool IsMine() => RpPlayer.Local.IsValid() && RpPlayer.Local.SteamId == OwnerSteamId;

	[Content]
	public static void Register()
	{
		Registry.Add( new BuyDef
		{
			Id = "tipjar", Name = "Tip jar", Category = "Other", Price = 40, Max = 1, Icon = "savings",
			Description = "People can leave you money. Anybody can break it.",
			Create = player => TipJar.Make(),
		} );
	}

	public static TipJar Make() => RpEntity.Build<TipJar>( Model.Load( "models/citizen_props/sodacan01.vmdl" ), "Tip jar", Color.White, 2, 2 );

	// Server. Somebody close enough pressed use.
	protected override void OnUse( RpPlayer player )
	{
		if ( player.SteamId == OwnerSteamId )
		{
			if ( Inside == 0 ) return;
			player.AddMoney( Inside, "the tip jar" );
			Inside = 0;
			return;
		}
		if ( !player.TryPay( Most, "a tip" ) )
		{
			Notify.Error( player, $"A tip is {RpConfig.Money( Most )}." );
			return;
		}
		Inside += Most;
		EconomyFx.Sound( EconomyFx.Coins, WorldPosition );
	}

	// Server. Its health ran out. The object goes right after this.
	protected override void OnBroken( RpPlayer attacker )
	{
		EconomyFx.Sound( EconomyFx.Smash, WorldPosition );
		if ( attacker.IsValid() ) attacker.AddMoney( Inside, "a broken tip jar" );
	}
}

public sealed class TipJarAddon : RpAddon
{
	public override void OnStopping()
	{
		foreach ( var jar in Game.ActiveScene.GetAllComponents<TipJar>().ToArray() ) jar.GameObject.Destroy();
	}
}
```

## What you can override

| | Default | |
|---|---|---|
| `OnUse( player )` | | server. Somebody used it |
| `OnBroken( attacker )` | | server. Its health ran out. `attacker` can be null |
| `UsePrompt` | none | what the use key says. Null is no prompt, and then it can't be used |
| `UseIcon`, `UseDetail` | | the icon, and the small line under it |
| `CanPocket` | true | it fits in a pocket |
| `CanBreak` | true | it takes damage |
| `RemoveOnJobChange` | false | it goes when its owner takes a job that can't buy it |

`UsePrompt` and `UseDetail` run on the computer of whoever is looking, so they can say something else to the owner. They only know what that computer knows: `[Sync]` values, your settings, and `PlayerData.Mine`.

## Making one

| | |
|---|---|
| `RpEntity.Build<T>( model, title, tint, scale, mass )` | an object with a model and physics |
| `Spawn( position, rotation, owner )` | puts it in the world. Only then do players see it |
| `SpawnInFrontOf( player )` | the same, on the ground in front of somebody |

Leave the spawning out in the `Create` of a shop item: the shop does it. A mass of 0 is worked out from the model.

For something without physics, such as a stall, make the object yourself and add your component: `new GameObject( true, "Stall" ).AddComponent<MyStall>()`. Then set its `Title` and call `Spawn`.

## What it knows

| | |
|---|---|
| `Owner`, `OwnerSteamId` | `Owner` is null while they're not on the server |
| `Title`, `Price`, `Health` | |
| `TimeSinceSpawned` | |
| `RpEntity.OwnedBy<T>( player )` | everything of a kind somebody owns, also what's in their pocket. Check `Active` to leave that out |
| `Game.ActiveScene.GetAllComponents<T>()` | every one in the world |

## Building its looks

`OnStart` runs on every computer, so that's the place to put a model together from parts. Call `base.OnStart()` first. Parts that every computer makes for itself mustn't go over the network, so give them these flags:

```csharp title="lamppost/lamppost.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class LampPost : RpEntity
{
	public override bool CanPocket => false;

	[Sync( SyncFlags.FromHost )] public bool IsOn { get; set; } = true;

	public override string UsePrompt => IsOn ? "Turn it off" : "Turn it on";

	PointLight _light;

	protected override void OnStart()
	{
		base.OnStart();
		Part( "Post", new Vector3( 0, 0, 50 ), new Vector3( 4, 4, 100 ), Color.Gray );
		Part( "Lamp", new Vector3( 0, 0, 104 ), new Vector3( 12, 12, 8 ), Color.White );

		var bulb = new GameObject( GameObject, true, "Light" );
		bulb.Flags |= GameObjectFlags.NotNetworked | GameObjectFlags.NotSaved;
		bulb.LocalPosition = new Vector3( 0, 0, 98 );
		_light = bulb.AddComponent<PointLight>();
		_light.LightColor = new Color( 1, 0.8f, 0.55f ) * 2;
		_light.Radius = 300;
		// A light with shadows is drawn six times over.
		_light.Shadows = false;
	}

	void Part( string name, Vector3 middle, Vector3 size, Color color )
	{
		var part = new GameObject( GameObject, true, name );
		part.Flags |= GameObjectFlags.NotNetworked | GameObjectFlags.NotSaved;
		part.LocalPosition = middle;
		// This box is 50 inches wide.
		part.LocalScale = size / 50;
		var looks = part.AddComponent<ModelRenderer>();
		looks.Model = Model.Load( "models/dev/box.vmdl" );
		looks.Tint = color;
		// Solid on every computer, so that people don't walk through it.
		part.AddComponent<BoxCollider>().Scale = Vector3.One * 50;
	}

	protected override void OnUpdate()
	{
		if ( _light.IsValid() && _light.Enabled != IsOn ) _light.Enabled = IsOn;
	}

	protected override void OnUse( RpPlayer player ) => IsOn = !IsOn;

	[Command( "lamppost", Help = "Put a lamp post where you're looking.", Category = "Lamp post", Needs = "superadmin" )]
	public static void Place( CommandContext ctx )
	{
		var look = ctx.Player.Look( 900 );
		if ( !look.Hit ) return;
		new GameObject( true, "Lamp post" ).AddComponent<LampPost>().Spawn( look.HitPosition, Rotation.Identity );
	}
}
```

One inch is one unit. X is forward, Y is to the left and Z is up.

!!! tip "Things that were there before a reload"
    An object that's already standing keeps what its old script made, and `OnStart` doesn't run again for it. While you're working on its looks, remove it and make a new one. In `OnUpdate`, check that parts are there with `IsValid()` before you use them.

## Doing something over time

Let the server count with a `TimeUntil`, and only change a `[Sync]` value when it's really different:

```csharp
TimeUntil _next;

protected override void OnUpdate()
{
	if ( !Networking.IsHost || _next > 0 ) return;
	_next = 5;
	if ( Cups < 20 ) Cups++;
}
```

With many of the same thing, don't let each one search the scene every frame. Do that once in your `RpAddon` and hand out the answer: `WeedAir` in the weed addon is an example.

## See also

- [Networking](networking.md) for `[Sync]` and asking the server for things.
- [Models, sounds and pictures](looks.md) to replace that box.
- [Places on the map](map-places.md) to keep things where an owner put them.
