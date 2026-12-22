---
icon: lucide/briefcase
description: Register jobs, shop items, groups and weapons with Content methods, and change the ones the game has.
---

# Jobs, items and shop

Everything players can become or buy is registered in a **content method**: a public static method with `[Content]` and no parameters. The game runs it on every computer when it starts, when an addon is turned on or reloaded, and when the owner changes something in Server setup.

```csharp title="bakery/content.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

public static class BakeryContent
{
	public const string Job = "bakery_baker";

	[Content]
	public static void Register()
	{
		Registry.Add( new JobDef
		{
			Id = Job,
			Name = "Baker",
			Category = "Citizens",
			Description = "Bake bread and sell it while it's warm.",
			Color = Color.Parse( "#c98a45" ) ?? Color.White,
			Salary = 40,
			Max = 2,
			Outfit = "cook",
			SortOrder = 92,
		} );

		Registry.Add( new BuyDef
		{
			Id = "bakery_loaf",
			Name = "Loaf of bread",
			Description = "Still warm.",
			Category = "Bakery",
			Price = 12,
			Max = 5,
			Icon = "bakery_dining",
			Jobs = new string[] { Job },
			Create = player => BakeryLoaf.Make(),
		} );

		// What the shop shows. Without a picture it's the icon.
		Pictures.Add( "bakery_loaf", "facepunch.can_small" );
	}
}

public sealed class BakeryLoaf : RpEntity
{
	public override string UsePrompt => "Eat it";
	public override string UseIcon => "bakery_dining";

	public static BakeryLoaf Make() => RpEntity.Build<BakeryLoaf>( Model.Load( "models/dev/box.vmdl" ), "Loaf of bread", Color.Parse( "#c98a45" ) ?? Color.White, 0.2f, 1 );

	protected override void OnUse( RpPlayer player )
	{
		player.Hunger = MathF.Min( 100, player.Hunger + 25 );
		GameObject.Destroy();
	}
}
```

!!! warning "Ids are for ever"
    An id ends up in players' saves and in what owners changed. Start it with the name of your addon, and never rename it. Registering an id that already exists **replaces** that job or item.

## Jobs

| `JobDef` | Default | |
|---|---|---|
| `Id`, `Name` | | needed |
| `Description`, `Category` | `""`, `"Citizens"` | what the job list says, and the heading it's under |
| `Color` | white | of their name and their line in the job list |
| `Salary` | 45 | for each payday |
| `Max` | 0 | 0 is no limit. Below 1 is a part of the players: `0.1f` is one in ten. Otherwise a number |
| `NeedsVote` | no | people vote before somebody gets it |
| `HasLicense` | no | comes with a gun licence |
| `CanDemote` | yes | players can start a vote to demote them |
| `RequiresJob` | none | id of the job they need to have first |
| `Flags` | none | powers, see below |
| `Weapons` | none | ids of what they spawn with, on top of the usual |
| `Outfit` | their own clothes | `officer`, `captain`, `suit`, `doctor`, `cook`, `guard`, `trader`, `ragged`, `crew`, `boss`, `biker`, `salesman`, `worker`, `soldier` or `carddealer` |
| `MaxHealth`, `Armor`, `Size` | 100, 0, 1 | |
| `SortOrder` | 100 | lower is higher in the list |

### Powers

A job can do special things because of its **flags**, not because of its id. That's why an owner can make a second kind of officer, and why your code should ask `player.IsPolice` and not whether the job is called `police`.

| `JobFlags.` | Lets them |
|---|---|
| `Police` | arrest, name wanted people, ask for warrants, open government doors |
| `Mayor` | set laws, lockdowns, licences and the lottery |
| `Chief` | set jail cells, and act for the mayor when there isn't one |
| `Medic` | spawn with a medkit, and buy what medics buy |
| `Cook` | buy what cooks buy |
| `Dealer` | buy what arms traders buy |
| `Hitman` | accept contracts |
| `Gang`, `GangLeader` | be in a gang, and set its agenda |
| `Banker` | set the interest the bank pays |
| `Homeless` | what the homeless job has |

Put more together with a line between them: `Flags = JobFlags.Police | JobFlags.Medic`.

## Shop items

| `BuyDef` | Default | |
|---|---|---|
| `Id`, `Name`, `Price` | | needed |
| `Description`, `Category`, `Icon` | `""`, `"Other"`, `"shopping_bag"` | the icon is the name of a [Material icon](https://fonts.google.com/icons) |
| `Kind` | `BuyKind.Entity` | or `Weapon`, `Shipment`, `Ammo`, `Food`, `Vehicle` |
| `Create` | | makes the thing, on the server. Don't spawn it: the shop does that, and makes it theirs |
| `Weapon` | | the weapon's id, for `Weapon` and `Shipment` |
| `Amount` | 1 | how many in a shipment, rounds in a box of ammo, or hunger that food takes away |
| `Max` | 0 | how many one player can own at once. 0 is no limit |
| `Jobs`, `Powers` | everybody | ids of jobs, or `JobFlags`, that can buy it |
| `SortOrder` | 100 | |

For something to hold, let `Create` make the weapon: `Create = player => WeaponFactory.Create( "bakery_rolling_pin" )`. That puts it under equipment. With `Kind = BuyKind.Weapon` it's listed between the guns.

## Groups

Jobs in a group share doors, a chat with `/g`, and an agenda if you want one.

```csharp title="bakery/groups.csx"
using System;
using Sandbox;
using DorkRP;

public static class BakeryGroups
{
	[Content]
	public static void Register()
	{
		Registry.Add( new GroupDef
		{
			Id = "bakery",
			Name = "The bakery",
			Color = Color.Parse( "#c98a45" ) ?? Color.White,
			Jobs = new string[] { BakeryContent.Job, "cook" },
			Agenda = true,
			AgendaTitle = "Today's bread",
			Leaders = new string[] { BakeryContent.Job },
		} );
	}
}
```

Owners can then give doors on the map to this group. In your own code, ask `player.InGroup( "bakery" )`.

## Change what's already there

Take one of the game's own jobs or items, change it with `with`, and add it again. Everything is back to normal when your addon goes.

```csharp title="cheaperlife/cheaperlife.csx"
using System;
using Sandbox;
using DorkRP;

public static class CheaperLife
{
	[Content( Order = 50 )]
	public static void Register()
	{
		var medic = Registry.Job( "medic" );
		if ( medic != null ) Registry.Add( medic with { Salary = 90 } );
	}
}
```

What an owner sets by hand in Server setup still goes over this.

## Work together with another addon

Content methods run in the order of `[Content( Order = ... )]`, lowest first. The addons that come with the game register their jobs before 50, and look for each other's at 50. So use an order of 50 or more when you need something of another addon, and have an answer for when it's off.

```csharp title="crates/crates.csx"
using System;
using Sandbox;
using DorkRP;

public static class CratesContent
{
	[Content( Order = 50 )]
	public static void Register()
	{
		// Null when the Black market addon is off. Then the crate is for everybody.
		var hasDealer = Registry.Job( "blackmarket" ) != null;
		Registry.Add( new BuyDef
		{
			Id = "crates_mystery", Name = "Mystery crate", Category = hasDealer ? "Black market" : "Other", Price = 500,
			Jobs = hasDealer ? new string[] { "blackmarket" } : new string[0],
			Create = player => RpEntity.Build<CratesCrate>( Model.Load( "models/citizen_props/crate01.vmdl" ), "Mystery crate", Color.White, 0.6f, 30 ),
		} );
	}
}

public sealed class CratesCrate : RpEntity
{
	public override string UsePrompt => "Open it";

	protected override void OnUse( RpPlayer player )
	{
		player.AddMoney( Random.Shared.Int( 1, 900 ), "a mystery crate" );
		GameObject.Destroy();
	}
}
```

## Finding things

| | |
|---|---|
| `Registry.Job( id )`, `Registry.Item( id )`, `Registry.Group( id )` | one of them, or null |
| `Registry.FindJob( text )`, `Registry.FindItem( text )` | by id, then by name, then by a part of the name. For what somebody typed |
| `Registry.Jobs`, `Registry.Items` | all of them |

The ids of everything in the game are in the [jobs](../reference/jobs.md), [items](../reference/items.md) and [weapons](../reference/weapons.md) lists.
