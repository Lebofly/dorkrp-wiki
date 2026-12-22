---
icon: lucide/citrus
description: Build a complete addon in six steps, with a job, a stand people buy from, saved records, a leaderboard, a HUD box and a menu page.
---

# Tutorial: a lemonade stand

Sellers buy a stand, put it on a busy corner and fill it up. People pay for a cup, it helps against hunger, and the seller gets the money. By the end you'll have used nearly everything an addon can do.

Each step adds one script and works by itself, so you can stop and play with it after any of them. Turn on **Reload when I save a script** on the Addons page first, see [Quick start](quick-start.md).

Make the folder `addons/lemonade/` in the server's data folder. All the files go in there.

## Step 1: a job and some settings

Start with the class that holds the addon together.

```csharp title="lemonade/lemonade.csx"
using System;
using Sandbox;
using DorkRP;

// The game makes one of these on every computer, for as long as the addon is on.
public sealed class Lemonade : RpAddon
{
	// Every [Property] is a setting on the Addons page. A change counts right away.
	[Property, Title( "Price of a cup" ), Range( 1, 500 )]
	public int CupPrice { get; set; } = 15;

	[Property, Title( "Cups in a full stand" ), Range( 1, 100 )]
	public int MostCups { get; set; } = 20;

	[Property, Title( "Cost of filling it up" ), Description( "For every cup that's missing." ), Range( 0, 500 )]
	public int FillPrice { get; set; } = 5;

	// The one that's running, or null when the addon is off.
	public static Lemonade Get() => RpAddon.Find<Lemonade>();

	// Server. The addon is being turned off: take back everything it brought.
	public override void OnStopping()
	{
		foreach ( var player in RpPlayer.All.ToArray() )
			if ( player.JobId == LemonadeContent.Job ) JobSystem.Force( player, JobSystem.DefaultJob );
	}
}
```

Then the job.

```csharp title="lemonade/content.csx"
using System;
using Sandbox;
using DorkRP;

public static class LemonadeContent
{
	public const string Job = "lemonade_seller";

	public static readonly Color Yellow = Color.Parse( "#e0c030" ) ?? Color.White;

	[Content]
	public static void Register()
	{
		Registry.Add( new JobDef
		{
			Id = Job,
			Name = "Lemonade Seller",
			Category = "Citizens",
			SortOrder = 95,
			Color = Yellow,
			Salary = 35,
			Max = 3,
			Description = "Buy a stand, find a busy corner and keep it filled.",
		} );
	}
}
```

Press **Reload** on the Addons page. The addon appears in the list with three settings, and **Lemonade Seller** is in the job list.

- `Get()` is how the rest of your scripts reach the addon. Always allow for it being null.
- Owners can already change salaries and shop prices in **Server setup**, so don't make settings for those.
- Don't read your settings inside `Register`. It can run before your addon class exists, and it doesn't run again when a setting changes.

## Step 2: something in the world

The stand is an [`RpEntity`](entities.md), the base of everything people can own or use in the city.

```csharp title="lemonade/stand.csx"
using System;
using Sandbox;
using DorkRP;

public sealed class LemonadeStand : RpEntity
{
	public const string Item = "lemonade_stand";

	// Only the server can change this, and every player sees the new value.
	[Sync( SyncFlags.FromHost )] public int Cups { get; set; }

	// It goes when its owner takes another job.
	public override bool RemoveOnJobChange => true;

	// What the use key says. Runs for whoever is looking at it, so it can say something else to the owner.
	public override string UsePrompt => IsMine() ? "Fill it up" : Cups > 0 ? "Buy a cup" : "Sold out";
	public override string UseIcon => "local_drink";
	public override string UseDetail => $"{Cups} cups left, {RpConfig.Money( Lemonade.Get()?.CupPrice ?? 0 )} each";

	bool IsMine() => RpPlayer.Local.IsValid() && RpPlayer.Local.SteamId == OwnerSteamId;

	[Content]
	public static void Register()
	{
		Registry.Add( new BuyDef
		{
			Id = Item,
			Name = "Lemonade stand",
			Category = "Lemonade",
			Price = 150,
			Max = 1,
			Icon = "local_drink",
			Jobs = new string[] { LemonadeContent.Job },
			Description = "Use it yourself to fill it up. Other people use it to buy a cup.",
			Create = player => LemonadeStand.Make(),
		} );
	}

	// Server. The shop calls this, then puts it in front of the buyer and makes it theirs.
	public static LemonadeStand Make() => RpEntity.Build<LemonadeStand>( Model.Load( "models/dev/box.vmdl" ), "Lemonade stand", LemonadeContent.Yellow, 0.7f, 60 );

	// Server. Somebody close enough pressed use. The game has checked the distance, and that they're able to.
	protected override void OnUse( RpPlayer player )
	{
		var lemonade = Lemonade.Get();
		if ( lemonade == null ) return;
		if ( player.SteamId == OwnerSteamId ) Fill( player, lemonade );
		else Sell( player, lemonade );
	}

	void Fill( RpPlayer player, Lemonade lemonade )
	{
		var missing = lemonade.MostCups - Cups;
		if ( missing <= 0 )
		{
			Notify.To( player, "It's full." );
			return;
		}
		var cost = missing * lemonade.FillPrice;
		// TryPay takes the money, or does nothing and says false.
		if ( !player.TryPay( cost, "lemons" ) )
		{
			Notify.Error( player, $"Filling it up costs {RpConfig.Money( cost )}." );
			return;
		}
		Cups = lemonade.MostCups;
		Notify.To( player, $"Filled up for {RpConfig.Money( cost )}.", NotifyKind.Success );
	}

	void Sell( RpPlayer player, Lemonade lemonade )
	{
		if ( Cups <= 0 )
		{
			Notify.Error( player, "It's sold out." );
			return;
		}
		if ( !player.TryPay( lemonade.CupPrice, "lemonade" ) )
		{
			Notify.Error( player, "You can't afford a cup." );
			return;
		}
		Cups--;
		player.Hunger = MathF.Min( 100, player.Hunger + 10 );
		EconomyFx.Sound( EconomyFx.Coins, WorldPosition );
		Notify.To( player, "Sour, but good.", NotifyKind.Success );

		// The owner can have left in the meantime.
		var owner = Owner;
		if ( !owner.IsValid() ) return;
		owner.AddMoney( lemonade.CupPrice, "lemonade" );
	}
}
```

Without a clean-up, the stands would stay in the city after the addon is gone, and nothing could use them. So add this to the top of `OnStopping` in `lemonade.csx`:

```csharp
foreach ( var stand in Game.ActiveScene.GetAllComponents<LemonadeStand>().ToArray() ) stand.GameObject.Destroy();
```

**Try it.** Take the job, buy the stand from the shop and use it to fill it up. Selling needs a second player. Change **Price of a cup** on the Addons page and look at the stand again: the new price is there.

## Step 3: remember what they sold

This script keeps a record for each player, adds a command to read it, and puts the best sellers on a leaderboard.

```csharp title="lemonade/records.csx"
using System;
using Sandbox;
using DorkRP;

// What's saved for one player. It needs public properties with get and set.
public sealed class LemonadeSave
{
	public int Sold { get; set; }
	public int Earned { get; set; }
}

// An addon can have more than one of these. The game makes one of each.
public sealed class LemonadeRecords : RpAddon
{
	public const string Board = "lemonade";

	// It's saved, and everybody gets their own on their screen, also when they join late.
	public PlayerData<LemonadeSave> Saves { get; private set; } = new PlayerData<LemonadeSave>( "lemonade/players" );

	public static LemonadeRecords Get() => RpAddon.Find<LemonadeRecords>();

	[Content]
	public static void Register()
	{
		// A sign for the spawn hall. The owner puts it up on the Map page, between the props.
		Registry.Add( new LeaderboardDef( Board, "Most lemonade sold", "local_drink", LemonadeContent.Yellow, "Nobody has sold a cup yet" ) { Champion = "Lemon Lord" } );
	}

	// Server. Somebody bought a cup from this seller.
	public void Count( RpPlayer seller, int price )
	{
		// Look, change, and say so: Changed saves it and shows them.
		var save = Saves.Of( seller );
		save.Sold++;
		save.Earned += price;
		Saves.Changed( seller );
		Leaderboards.Report( Board, seller, save.Sold, $"{save.Sold} cups" );
	}

	// Runs on the server when somebody types /lemonade.
	[Command( "lemonade", Help = "How much lemonade you've sold.", Category = "Lemonade" )]
	public static void Sales( CommandContext ctx )
	{
		var save = Get()?.Saves.Of( ctx.Player );
		if ( save == null || save.Sold == 0 )
		{
			ctx.Fail( "You haven't sold any lemonade yet." );
			return;
		}
		ctx.Ok( $"Cups sold: {save.Sold}. Earned: {RpConfig.Money( save.Earned )}." );
	}
}
```

Then tell it about each sale. Add this as the last line of `Sell` in `stand.csx`:

```csharp
LemonadeRecords.Get()?.Count( owner, lemonade.CupPrice );
```

`Changed` is the part people forget. Without it the number goes up until the server restarts, and is then gone.

## Step 4: a box on the screen

```csharp title="lemonade/hud.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

// A small box at the side while they play. Build says what's in it now, and runs a few times a second while it's there.
[HudPanel( Order = 40 )]
public sealed class LemonadeHud : HudBox
{
	static LemonadeStand Stand() => RpEntity.OwnedBy<LemonadeStand>( RpPlayer.Local ).FirstOrDefault( x => x.Active );

	protected override bool IsShown => RpPlayer.Local.JobId == LemonadeContent.Job && Stand().IsValid();

	protected override void Build( UiPart box )
	{
		var cups = Stand().Cups;
		var most = Lemonade.Get()?.MostCups ?? 1;
		box.Text( cups > 0 ? "Your stand" : "Your stand is empty" );
		box.Bar( cups / (float)most, $"{cups} cups left" );
	}
}
```

Notice that nothing sends the number of cups to this box. `Cups` has `[Sync]`, so every computer already knows it.

## Step 5: a page in the TAB menu

```csharp title="lemonade/menu.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

[MenuTab( "Lemonade", "local_drink", Order = 27, Group = "City" )]
public sealed class LemonadeTab : MenuPage
{
	protected override void Build( UiPart page )
	{
		var records = LemonadeRecords.Get();
		if ( records == null ) return;

		page.Title( "Your stand" );
		// Mine is what the server remembers about whoever sits at this computer.
		var mine = records.Saves.Mine;
		var facts = page.Grid();
		facts.Fact( $"{mine.Sold:n0}", "cups sold" );
		facts.Fact( RpConfig.Money( mine.Earned ), "earned" );

		page.Title( "Who's selling" );
		var sellers = RpPlayer.All.Where( x => x.JobId == LemonadeContent.Job ).ToArray();
		if ( sellers.Length == 0 ) page.Empty( "Nobody. Somebody could make a fortune." );
		foreach ( var seller in sellers )
		{
			var stand = RpEntity.OwnedBy<LemonadeStand>( seller ).FirstOrDefault( x => x.Active );
			page.Line( seller.RpName, stand.IsValid() ? $"{stand.Cups} cups left" : "No stand yet", "person" );
		}
	}
}
```

That's all there is to a page. It has the looks of the game without any styles of your own, and it stays up to date by itself. [Pages, windows and HUD](screens.md) lists everything you can put on one.

## Step 6: put it on the map

People can only buy lemonade if they can find it. In `stand.csx`, add `IMapPlace` to the class and three lines to its body, and every stand with something left gets a pin in the phone's Map app:

```csharp
public sealed class LemonadeStand : RpEntity, IMapPlace
{
	// A name of null is no pin.
	public string MapName => Cups > 0 ? "Lemonade" : null;
	public string MapIcon => "local_drink";
	public string MapColor => "#e0c030";
	// the rest stays the same
}
```

## Check it like a player would

- [ ] Turn the addon off while you have the job and a stand. Both should be gone.
- [ ] Turn it on again. Your sales should still be there.
- [ ] Have a second player join, buy a cup, and look at the map.
- [ ] Leave the server and let them buy one more. Nothing should break when the owner isn't there.
- [ ] Buy a cup with no money.

## Make it your own

- Let the stand cost more to fill when it rains.
- Give it a real model instead of a box: [Models, sounds and pictures](looks.md).
- Pay sellers a bonus for a hundred cups, and give them a [flair](leaderboards.md#flair).
- Say no to buying from the police: `if ( player.IsPolice ) ...` in `Sell`.

When you want to see the same pieces used for something much bigger, read the fishing addon: [Tour of the bundled addons](bundled.md).
