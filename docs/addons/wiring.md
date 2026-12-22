---
icon: lucide/cable
description: Give your entities ports, so players can connect them with the wiring tool.
---

# Wiring

Players connect keypads, tills, lights and doors with the [wiring tool](../build/wiring.md). Add `IWired` to an entity of yours, and it joins in.

A port has a name and a few words on what it's for. What travels along a wire is a `WireValue`: a number or a text. On and off are 1 and 0.

```csharp title="dice/dice.csx"
using System;
using Sandbox;
using DorkRP;

// Rolls when it gets a signal, or when somebody uses it, and sends out what it rolled.
public sealed class WiredDice : RpEntity, IWired
{
	static readonly WirePort[] _inputs = new WirePort[]
	{
		new WirePort( "Roll", "Rolls when this goes on" ),
		new WirePort( "Sides", "How many sides. 6 without a wire" ),
	};
	static readonly WirePort[] _outputs = new WirePort[]
	{
		new WirePort( "Number", "What it rolled" ),
		new WirePort( "Rolled", "On for a moment after each roll" ),
	};

	// The same on every computer.
	public IReadOnlyList<WirePort> WireInputs => _inputs;
	public IReadOnlyList<WirePort> WireOutputs => _outputs;

	[Sync( SyncFlags.FromHost )] public int Last { get; set; }

	public override string UsePrompt => "Roll";
	public override string UseIcon => "casino";
	public override string UseDetail => Last > 0 ? $"It says {Last}" : "";

	// Server. One of its inputs changed.
	public void OnWire( string input, WireValue value, WireValue before )
	{
		// Only when it goes from off to on, not for as long as it stays on.
		if ( input == "Roll" && value.IsOn && !before.IsOn ) Roll();
	}

	protected override void OnUse( RpPlayer player ) => Roll();

	void Roll()
	{
		var sides = WireSystem.IsWired( this, "Sides" ) ? Math.Clamp( WireSystem.Input( this, "Sides" ).Whole, 2, 1000 ) : 6;
		Last = Random.Shared.Int( 1, sides );
		WireSystem.Set( this, "Number", new WireValue( (double)Last ) );
		WireSystem.Pulse( this, "Rolled" );
	}

	[Content]
	public static void Register()
	{
		Registry.Add( new BuyDef
		{
			Id = "wired_dice", Name = "Wired dice", Category = "Other", Price = 60, Max = 2, Icon = "casino",
			Create = player => RpEntity.Build<WiredDice>( Model.Load( "models/dev/box.vmdl" ), "Wired dice", Color.White, 0.2f, 5 ),
		} );
	}
}

public sealed class WiredDiceAddon : RpAddon
{
	public override void OnStopping()
	{
		foreach ( var dice in Game.ActiveScene.GetAllComponents<WiredDice>().ToArray() ) dice.GameObject.Destroy();
	}
}
```

!!! note "You'd be the first"
    None of the bundled addons has ports: the game's own wiring parts do. The code above fits the same interface those parts use, but test yours well, also after a reload.

## What there is

All on the server.

| | |
|---|---|
| `OnWire( input, value, before )` | an input changed. It goes back to 0 when its wire is taken away |
| `WireSystem.Input( this, "Name" )` | what an input is getting now. 0 without a wire |
| `WireSystem.IsWired( this, "Name" )` | there's a wire on it |
| `WireSystem.Set( this, "Name", value )` | change an output. Nothing happens when it already was that |
| `WireSystem.Pulse( this, "Name" )` | on for a moment |
| `WireSystem.Cause` | SteamId of whoever set off what's happening now, or 0. It travels along with the signal, so a till at the start of a long chain still knows who paid |
| `WireSystem.By( steamId, () => ... )` | do something on behalf of a player, for `Cause` |

| `WireValue` | |
|---|---|
| `new WireValue( 12.0 )`, `new WireValue( "Burgers" )` | make one |
| `IsOn` | anything but 0 and empty text |
| `Number`, `Whole`, `Text` | read it. Text that looks like a number counts as one |

## Good ports

- Name them after what they do, not how: `Open`, `Number`, `Paid`.
- An event is a pulse, a state stays on. `Paid` is a pulse, `Locked` is a state.
- Clamp every number that comes in. Players will connect anything to anything.
