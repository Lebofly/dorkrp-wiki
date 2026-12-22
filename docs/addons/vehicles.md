---
icon: lucide/car
description: Register a vehicle with seats, wheels and handling, and let people buy it.
---

# Vehicles

A vehicle is a `VehicleDef`, registered in a `[Content]` method. The game does the driving, the seats, keys and locks, and puts it in the shop. DorkRP itself sells no vehicles, so on most servers yours would be the first car in town.

```csharp title="boxcar/boxcar.csx"
using System;
using Sandbox;
using DorkRP;

public static class BoxCar
{
	public const string Id = "boxcar_blue";

	static readonly Color Paint = new Color( 0.28f, 0.42f, 0.6f );
	static readonly Color Dark = new Color( 0.07f, 0.07f, 0.08f );

	[Content]
	public static void Register()
	{
		Vehicles.Add( new VehicleDef
		{
			Id = Id,
			Name = "Box car",
			Description = "It has four wheels, and that's the best thing about it.",
			Price = 3000,
			Icon = "directions_car",
			// The room it takes up, from the ground in the middle.
			Bounds = new BBox( new Vector3( -88, -38, 0 ), new Vector3( 88, 38, 40 ) ),
			Build = body => BuildBody( body ),
			// The first seat drives.
			Seats = new SeatDef[]
			{
				new SeatDef( new Vector3( 12, 17, 13 ) ),
				new SeatDef( new Vector3( 12, -17, 13 ) ),
			},
			// Front axle, rear axle, how far to the side, and how big.
			Wheels = WheelDef.Four( 56, -56, 33, 14, build: wheel => BuildWheel( wheel ) ),
			Mass = 1100,
			Horsepower = 110,
			TopSpeed = 45,
		} );
	}

	static void BuildBody( GameObject body )
	{
		Box( body, new Vector3( 0, 0, 11 ), new Vector3( 168, 68, 4 ), Dark );
		Box( body, new Vector3( 62, 0, 24 ), new Vector3( 44, 54, 21 ), Paint );
		Box( body, new Vector3( -67, 0, 25 ), new Vector3( 34, 54, 23 ), Paint );
		Box( body, new Vector3( 0, 32, 23 ), new Vector3( 80, 4, 19 ), Paint );
		Box( body, new Vector3( 0, -32, 23 ), new Vector3( 80, 4, 19 ), Paint );
	}

	static void BuildWheel( GameObject wheel ) => Part( wheel, Vector3.Zero, new Vector3( 20, 8, 20 ), Dark );

	static void Box( GameObject parent, Vector3 middle, Vector3 size, Color color )
	{
		Part( parent, middle, size, color ).AddComponent<BoxCollider>().Scale = Vector3.One * 50;
	}

	static GameObject Part( GameObject parent, Vector3 middle, Vector3 size, Color color )
	{
		var part = new GameObject( parent, true, "Part" );
		part.LocalPosition = middle;
		// This box is 50 inches wide.
		part.LocalScale = size / 50;
		var looks = part.AddComponent<ModelRenderer>();
		looks.Model = Model.Load( "models/dev/box.vmdl" );
		looks.Tint = color;
		return part;
	}
}

public sealed class BoxCarAddon : RpAddon
{
	public override void OnStopping()
	{
		foreach ( var car in Game.ActiveScene.GetAllComponents<RpVehicle>().ToArray() )
		{
			if ( car.DefId != BoxCar.Id ) continue;
			car.EjectAll();
			car.GameObject.Destroy();
		}
	}
}
```

It needs at least one seat and four wheels. X is forward, and everything is measured from the ground in the middle.

## The body

Use one of these:

| | |
|---|---|
| `Model` | path of one model with its own collision |
| `Prefab` | path of a prefab with renderers and colliders. Needs an [addon with its own files](looks.md#your-own-files) |
| `Build` | a method that adds renderers and colliders to an object |

`BodyOffset` moves the body when its origin isn't on the ground in the middle.

## How it drives

| | Default | |
|---|---|---|
| `Mass`, `Horsepower` | 1100 kg, 110 | |
| `TopSpeed`, `ReverseSpeed` | 45, 12 | miles per hour |
| `Grip` | 1.1 | 1 is an ordinary road tyre. More than about 1.4 tips tall vehicles over in corners |
| `RearGripScale` | 1 | below 1 is livelier into corners |
| `SteerAngle`, `SteerRate` | 34, 100 | degrees, and degrees a second |
| `MaxDriveAccel` | 0.55 | how hard it pulls away |
| `Suspension` | 8 | how far the wheels travel, in inches |
| `MassCenter` | low, between the wheels | the balance point. Too high and it rolls over |
| `Health` | 800 | |
| `ArcadeDrift`, `Burnout`, `TyreSmoke` | off | what makes the go-karts fun |
| `IdleSound`, `EngineSound`, `SkidSound` | none | looping sounds |

## Who can have it

`Jobs`, `Powers` and `Max` work like in a [shop item](content.md#shop-items). `Group = "police"` gives everybody in that group a key, whoever bought it. Owners set how many vehicles a player can own, and can turn owning them off.

With `Vehicles.Add( def, false )` it isn't in the shop. Make one yourself then, on the server:

```csharp
var car = Vehicles.Build( Vehicles.Get( BoxCar.Id ) );
car.Spawn( position, rotation, owner );
```

## In your code

| | |
|---|---|
| `RpVehicle.Of( player )` | what somebody is sitting in, or null |
| `RpVehicle.Eject( player )` | server: get them out |
| `car.Driver`, `car.Occupants`, `car.IsOccupied` | |
| `car.SetLocked( true )`, `car.SetOwner( player )` | server |

The [go-karts](../activities/karts.md) are made this way: `karts/kart.csx` has the numbers of something quick, and `karts/race.csx` a whole race around it.
