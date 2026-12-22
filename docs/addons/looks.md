---
icon: lucide/palette
description: Use models from the game and from sbox.game, play sounds, show pictures, and make effects.
---

# Models, sounds and pictures

A script addon is text only, so it can't bring files along. It can use everything the game has, everything s&box has, and any public model on [sbox.game](https://sbox.game).

## Models

| Where it comes from | How |
|---|---|
| the game or s&box | `Model.Load( "models/dev/box.vmdl" )` |
| sbox.game | `CloudModels.Get( "facepunch.can_small" )` |
| sbox.game, with a plain box until it's there | `CloudModels.OrBox( "facepunch.can_small" )` |

The name of a model on sbox.game is in its address: `sbox.game/facepunch/can_small` is `facepunch.can_small`.

Cloud models have to download first, and `Get` is null until then. So ask for yours in `OnStart` of your addon, which runs on every computer:

```csharp title="cans/cans.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class CansAddon : RpAddon
{
	public const string Package = "facepunch.can_small";

	protected override void OnStart() => CloudModels.Get( Package );

	public override void OnStopping()
	{
		foreach ( var can in Game.ActiveScene.GetAllComponents<CansCan>().ToArray() ) can.GameObject.Destroy();
	}
}

public sealed class CansCan : RpEntity
{
	public override string UsePrompt => "Kick it";

	protected override void OnUse( RpPlayer player )
	{
		var body = GetComponent<Rigidbody>();
		if ( body.IsValid() ) body.Velocity += player.AimRay.Forward * 300 + Vector3.Up * 100;
	}

	[Command( "can", Help = "Put a can in front of you.", Category = "Cans", Cooldown = 5, Needs = "admin" )]
	public static void Make( CommandContext ctx )
	{
		RpEntity.Build<CansCan>( CloudModels.OrBox( CansAddon.Package ), "Can", Color.White, 1, 2 ).SpawnInFrontOf( ctx.Player );
	}
}
```

To hang a model on something that's already there, use `CloudModels.Show( GameObject, package, position, angles, length )`. It appears as soon as it has downloaded. With a length, the model is made that many inches long, whatever size its maker gave it. It only shows on the computer that calls it, so call it in `OnStart` of your entity.

!!! tip "One of everything"
    The fish stall in `fishing/stall.csx` is put together from about twenty small models that way, with boxes for the wood, text for the signs, and a light. It costs the server nothing, because every player's computer builds its own.

## Sounds

| | |
|---|---|
| `EconomyFx.Sound( path, position, volume, pitch )` | server: everybody nearby hears it |
| `EconomyFx.LocalSound( path, position, volume, pitch )` | only on this computer |
| `PlayForAll( path, position, pitch, volume )` | server, in a held item |

These are always there:

| In | Names |
|---|---|
| `EconomyFx` | `Coins`, `Clunk`, `Rustle`, `Ding`, `Smash` |
| `WeaponSounds` | `Beep`, `Deny`, `Zap`, `Swing`, `Flesh`, `Wood`, `Metal`, `Dry`, `Deploy`, `Shell`, and the shots `Pistol`, `Revolver`, `Smg`, `Rifle` |

Any `.sound` file of the game or s&box works by its path. Change the pitch a little each time, and the same sound doesn't get tiring: `Game.Random.Float( 0.95f, 1.05f )`.

## Effects

These only show on the computer that calls them, except for the last one.

| | |
|---|---|
| `EconomyFx.LocalSparks( position )` | a short burst of sparks |
| `EconomyFx.LocalSmoke( target, offset )` | smoke that rises from something. Destroy what it gives back to stop it |
| `EconomyFx.LocalSteam( target, offset )` | the same, for something small and hot |
| `EconomyFx.LocalFire( target )` | flames, for looks |
| `EconomyFx.Explode( position, radius, damage )` | server: a real blast that hurts people and breaks things |

To show an effect to everybody, start it from an `[Rpc.Broadcast( NetFlags.HostOnly )]` method, or let every computer decide from a `[Sync]` value. The second is better for something that lasts, because it's right for people who join late too.

## Pictures and icons

| | |
|---|---|
| An icon | the name of a [Material icon](https://fonts.google.com/icons), such as `"local_drink"` |
| A picture of something on sbox.game | `"thumb:facepunch.can_small"` |
| Somebody's own picture | `$"avatar:{player.SteamId}"` |
| A picture for your item in the shop | `Pictures.Add( "your_item", "facepunch.can_small" )` in a `[Content]` method, with `using DorkRP.UI;` |

## Words in the world

Add a `TextRenderer` to an object of its own:

```csharp
var sign = new GameObject( GameObject, true, "Sign" );
sign.Flags |= GameObjectFlags.NotNetworked | GameObjectFlags.NotSaved;
sign.LocalPosition = new Vector3( 10, 0, 60 );
sign.LocalRotation = Rotation.FromYaw( 180 );
var words = sign.AddComponent<TextRenderer>();
words.Text = "FRESH BREAD";
words.FontFamily = "DorkRP Sign";
words.FontSize = 64;
words.Scale = 0.1f;
words.Color = Color.White;
```

`DorkRP Sign` is the font of the game's own shop signs.

## Your own files

For your own models, sounds or textures you need an **addon project** in the s&box editor, with DorkRP as its parent game. The classes and everything else in this guide are the same, and your scripts can load your files by their path. See [Publishing](publishing.md#an-addon-with-its-own-files).

Only use what you may use. A model on sbox.game that everybody can load is fine to show in your addon. Files you took from another game aren't.
