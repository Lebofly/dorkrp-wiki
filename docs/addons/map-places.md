---
icon: lucide/map-pin
description: Remember where things stand on each map, let owners place them with a command or a tool, and give them a pin.
---

# Places on the map

A fish market has to stand somewhere, and every server can run another map. So an addon that puts things in the city needs three parts: something that remembers the places for each map, something that puts the things there, and a way for the owner to say where.

## With a command

`MapData` keeps something apart for every map, so your things don't float in the air when the owner chooses another one.

```csharp title="plants/plants.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class PlantsPlace
{
	public Vector3 Position { get; set; }
	public float Yaw { get; set; }
}

public sealed class PlantsAddon : RpAddon
{
	// Call the folder "places".
	public MapData<List<PlantsPlace>> Places { get; private set; } = new MapData<List<PlantsPlace>>( "plants/places" );

	public static PlantsAddon Get() => RpAddon.Find<PlantsAddon>();

	protected override void OnStart()
	{
		// On every computer, so that the model is there by the time it's needed.
		CloudModels.Get( PlantsPlant.Package );
		if ( !Networking.IsHost ) return;
		foreach ( var place in Places.Value ) Spawn( place );
	}

	public override void OnStopping()
	{
		foreach ( var plant in PlantsPlant.All() ) plant.GameObject.Destroy();
	}

	static void Spawn( PlantsPlace place ) => PlantsPlant.Make().Spawn( place.Position, Rotation.FromYaw( place.Yaw ) );

	// Server. "from" goes and "to" comes, and it's saved. Either can be null, so undoing it is the same the other way round.
	public void Change( PlantsPlace from, PlantsPlace to )
	{
		if ( from != null )
		{
			Places.Value.RemoveAll( x => x.Position.Distance( from.Position ) < 1 );
			foreach ( var plant in PlantsPlant.All() )
				if ( plant.WorldPosition.Distance( from.Position ) < 5 ) plant.GameObject.Destroy();
		}
		if ( to != null )
		{
			Places.Value.Add( to );
			Spawn( to );
		}
		Places.Changed();
	}

	public PlantsPlace Of( PlantsPlant plant ) => Places.Value.FirstOrDefault( x => x.Position.Distance( plant.WorldPosition ) < 5 );

	[Command( "plant", Help = "Put a plant where you're looking.", Category = "Plants", Needs = "superadmin" )]
	public static void Add( CommandContext ctx )
	{
		var look = ctx.Player.Look( 900 );
		if ( Get() == null || !look.Hit || look.Normal.z < 0.9f )
		{
			ctx.Fail( "Look at the ground where it should go." );
			return;
		}
		Get().Change( null, new PlantsPlace { Position = look.HitPosition, Yaw = ctx.Player.AimRay.Forward.EulerAngles.yaw } );
		ctx.Ok( "It's there, also after a restart." );
	}

	[Command( "plantremove", Help = "Take away the plant you're looking at.", Category = "Plants", Needs = "superadmin" )]
	public static void Remove( CommandContext ctx )
	{
		var plant = ctx.Player.LookAt<PlantsPlant>( 900 );
		if ( Get() == null || !plant.IsValid() )
		{
			ctx.Fail( "Look at a plant." );
			return;
		}
		Get().Change( Get().Of( plant ), null );
		ctx.Ok( "Gone." );
	}
}

public sealed class PlantsPlant : RpEntity
{
	public const string Package = "facepunch.can_small";

	public override bool CanPocket => false;
	public override bool CanBreak => false;

	public static List<PlantsPlant> All() => Game.ActiveScene.GetAllComponents<PlantsPlant>().Where( x => !x.GameObject.IsDestroyed ).ToList();

	public static PlantsPlant Make() => RpEntity.Build<PlantsPlant>( CloudModels.OrBox( Package ), "Plant", Color.White, 1, 500 );
}
```

`Places.Value` is another list after the map changes. `Places.Map` is the name of the map that's being played.

## Places that come with your addon

If you know a good spot on a map, put it in when nothing was ever saved there. `IsNew` tells you that. Do it where you read the places, and don't save it: then a server that never changed anything also gets the places you add in an update.

```csharp
List<PlantsPlace> All()
{
	if ( Places.IsNew && Places.Value.Count == 0 && Places.Map == "thieves.rpdowntown3t" )
		Places.Value.Add( new PlantsPlace { Position = new Vector3( -5250, 7450, -17 ) } );
	return Places.Value;
}
```

A list that an owner made empty isn't new, so their choice stays. `All()` in `fishing/places.csx` does it like this.

If your addon does nothing on a map without places, say so to somebody who can fix it:

```csharp
public override void OnPlayerJoined( RpPlayer player )
{
	if ( player.Rank == Rank.Superadmin && Places.Value.Count == 0 )
		Notify.To( player, "Plants doesn't know this map. Look at the ground and type /plant.", NotifyKind.Info, 15 );
}
```

## With a tool

A `SetupTool` is much nicer than a command: owners see what they're about to place, can move and undo it, and find a list of everything on the **Map** page. It shows up by itself, in the toolgun's **Setup** list and in Server setup.

```csharp title="plants/tool.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class PlantsTool : SetupTool
{
	// Every [Property] is a setting next to the tool. They come along to the server.
	[Property, Title( "Turn, degrees" ), Range( -180, 180 ), Step( 15 )] public float Turn { get; set; }

	public override string Id => "plants_plant";
	public override string Name => "Plant";
	public override string Icon => "potted_plant";
	public override string Thing => "plant";
	public override string Description => "A plant that stays on this map. Aim at level ground.";

	// What a plant is called between here and the server. The id of its object is the same on every computer.
	static string KeyOf( PlantsPlant plant ) => plant.GameObject.Id.ToString();
	static PlantsPlant Find( string target ) => PlantsPlant.All().FirstOrDefault( x => KeyOf( x ) == target );

	// On a superadmin's own computer -------------------------------------------------------------

	// What the Map page lists.
	public override IEnumerable<SetupMark> Marks => PlantsPlant.All()
		.Select( x => new SetupMark { Target = KeyOf( x ), Name = "Plant", Position = x.WorldPosition, Yaw = x.WorldRotation.Yaw() } ).ToList();

	// Which one they're aiming at, or null.
	protected override string TargetAt( Ray ray, ToolPoint aim )
	{
		if ( !aim.Hit ) return null;
		var plant = PlantsPlant.All().FirstOrDefault( x => x.WorldPosition.Distance( aim.WorldPosition ) < 20 );
		return plant == null ? null : KeyOf( plant );
	}

	// They picked one up to change it: take over its settings. False when it's gone.
	protected override bool Load( string target )
	{
		Turn = 0;
		return Find( target ) != null;
	}

	// Every frame: show what a click would do.
	protected override void Draw( ToolGun gun, SetupPlace place, string target )
	{
		if ( place.IsFloor ) LayoutOverlay.Label( place.Point + Vector3.Up * 12, "Plant", LayoutOverlay.Good );
	}

	// On the server --------------------------------------------------------------------------------
	//
	// The game has checked that they're a superadmin. Null when it's done, otherwise why not.

	protected override string Do( RpPlayer player, SetupAction action, SetupPlace place, string target )
	{
		var addon = PlantsAddon.Get();
		if ( addon == null ) return "The Plants addon is off.";
		var plant = action == SetupAction.Place ? null : Find( target );
		var old = plant == null ? null : addon.Of( plant );
		if ( action != SetupAction.Place && old == null ) return "That's gone.";

		PlantsPlace made = null;
		if ( action == SetupAction.Keep ) made = new PlantsPlace { Position = old.Position, Yaw = old.Yaw + Turn };
		else if ( action != SetupAction.Remove )
		{
			if ( !place.IsFloor ) return "Aim at the ground.";
			made = new PlantsPlace { Position = place.Point, Yaw = place.Yaw + 180 + Turn };
		}
		addon.Change( old, made );
		// Tells them, writes it in the log, and remembers how to undo it.
		Done( player, made == null ? "Removed a plant" : old == null ? "Placed a plant" : "Moved a plant", () => { PlantsAddon.Get()?.Change( made, old ); } );
		return null;
	}
}
```

| `SetupAction` | The owner |
|---|---|
| `Place` | puts down a new one |
| `Move` | puts an existing one somewhere else, with these settings |
| `Keep` | leaves it where it is, with these settings |
| `Remove` | takes it away |

- `Draw`, `TargetAt`, `Load` and `Marks` run on the owner's computer. `Do` runs on the server.
- Know things by an id, not by their position: positions are rounded a little on their way to players.
- For a see-through preview of the real thing, look at `Preview` in `fishing/stall.csx`. It uses a `TemporaryEffect` to clean up after itself.
- Test it with a second player who's a superadmin and isn't the host. That's when mistakes with ids show up.

## A pin in the Map app

Add `IMapPlace` to the class of the thing, and it's on everybody's phone:

```csharp title="kiosk/kiosk.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class KioskStand : RpEntity, IMapPlace
{
	public string MapName => "Kiosk";
	public string MapIcon => "storefront";
	public string MapColor => "#3f9a5a";
}
```

Things with the same name close together share one pin. A `MapName` of null is no pin, so you can take it away when there's nothing to find. With `public bool IsMapLandmark => true;` it shows right away, and otherwise once somebody zooms in.
