---
icon: lucide/rocket
description: Make a working job addon in five minutes, change it while the game runs, and set up your code editor.
---

# Quick start

You'll make a job, run it, and change it while people play. It takes about five minutes.

## Make your first addon

1. Host a game, or join your server as a superadmin.
2. Open ++tab++, then **Server setup**, then **Addons**, and scroll down to **Write your own**.
3. Choose **A job**, type `Busker` and press **Make it**. The game makes the folder `addons/busker/` in the server's data folder and runs it straight away.
4. Press **Reload when I save a script**, so that it has a tick. It stays on until you press it again.
5. Open `addons/busker/busker.csx` in a text editor. Change `Salary = 30` to `Salary = 300` and save.
6. Wait a few seconds and look at the job list. The busker earns $300, and nobody had to rejoin.

That's the whole loop: change the script, save, look. Without step 4, press **Reload** on the Addons page after each save.

!!! tip "Where's the data folder?"
    It's `data/flyinglizard/dorkrp` inside your s&box folder. In Steam, right-click s&box and choose **Manage**, then **Browse local files**. On a dedicated server it's inside the server's own folder, see [Files and backups](../server/files.md).

## Five things to start from

**Write your own** can make any of these. They're all short, and they all work right away.

| Start with | What you get |
|---|---|
| **A job** | a job, a command that only this job can use, and a setting for extra pay |
| **Something to buy** | a thing from the shop that people put down and use |
| **A page in this menu** | a page in the TAB menu with a button, a list, and a number that's saved for each player |
| **An app on the phone** | an app that lists the players and lets you wave at one |
| **A rule** | a welcome message, a reward for the police, and no guns for people who are wanted |

## What's in the file

This is what **A job** gives you for a busker.

```csharp title="busker/busker.csx"
using System;
using Sandbox;
using DorkRP;

// A job and a command. Every player gets a copy of this file: what only the server may know goes in a file that ends
// with .server.csx.
public static class BuskerContent
{
	// Ids end up in saves, so leave them as they are once people play with it.
	public const string Job = "busker"; // (1)!

	[Content] // (2)!
	public static void Register()
	{
		Registry.Add( new JobDef
		{
			Id = Job,
			Name = "Busker",
			Category = "Citizens",
			Description = "Say here what they do all day.",
			Color = Color.Parse( "#c45bb4" ) ?? Color.White,
			Salary = 30,
			Max = 2,
			SortOrder = 90,
		} );
	}

	// Runs on the server when somebody types /busker.
	[Command( "busker", Help = "Show the people around you what you do.", Category = "Busker", Cooldown = 10 )] // (3)!
	public static void Work( CommandContext ctx )
	{
		if ( ctx.Player.JobId != Job )
		{
			ctx.Fail( "Only a Busker can do that." );
			return;
		}
		RpChat.Act( ctx.Player, "gets to work" );
	}
}

// The game makes one of these for as long as the addon is on.
public sealed class BuskerAddon : RpAddon // (4)!
{
	// A [Property] is a setting on the Addons page.
	[Property, Title( "Extra pay" ), Description( "On top of their salary, every payday." ), Range( 0, 1000 )]
	public int Bonus { get; set; } = 10;

	public override int ChangePay( RpPlayer player, int amount )
	{
		return player.JobId == BuskerContent.Job ? amount + Bonus : amount;
	}

	// The addon is being turned off, and the job goes with it.
	public override void OnStopping()
	{
		foreach ( var player in RpPlayer.All.ToArray() )
			if ( player.JobId == BuskerContent.Job ) JobSystem.Force( player, JobSystem.DefaultJob );
	}
}
```

1.  The id is how the game remembers the job. It ends up in saves and in what owners changed, so pick one and keep it.
2.  The game looks for every `[Content]` method and runs it, on the server and on every player's computer. That's where jobs, items and weapons are registered.
3.  This makes `/busker`. `Cooldown` is how many seconds somebody has to wait before using it again.
4.  The addon class. It holds the settings, and the game asks it about rules such as wages.

Try these changes, one at a time, and look at what happens after each save:

- Change `Max = 2` to `Max = 0`, so that everybody can be one.
- Change `"gets to work"` to something a busker would do.
- Change **Extra pay** on the Addons page. That counts right away, without touching the script.
- Leave out a semicolon. The Addons page tells you the file and the line, and the last version that worked keeps running.

## Let your code editor help

Press **Set up code editor** on the Addons page, then open the `addons` folder in Visual Studio Code (with the C# Dev Kit extension), Rider or Visual Studio. Your editor then completes the names of the game, shows what they're for, and underlines mistakes while you type.

- You need the [.NET SDK](https://dotnet.microsoft.com/download) on that computer.
- Press the button again after an update of the game, so your editor knows what's new.
- If the server is on another computer, set this up in a game you host yourself and write your addon there.

??? question "It underlines types that exist, such as `Texture` or `Material`"
    Recent versions of s&box keep some types in two extra files. If your editor doesn't know them, open `addons/Addons.csproj` and add these two lines next to the other `<Reference>` lines:

    ```xml
    <Reference Include="$(SboxPath)/bin/managed/Sandbox.Graphics.dll" />
    <Reference Include="$(SboxPath)/bin/managed/Sandbox.UI.dll" />
    ```

    Pressing **Set up code editor** again can write the file anew, so you may have to add them once more.

!!! warning "The Addons page has the last word"
    Your editor knows normal C#, and scripts can do a little less than that. Something can look fine there and still not run. [Script limits](limits.md) lists the differences and what to write instead.

## Next

Read [How addons work](how-it-works.md) before you build something bigger. It explains which code runs on the server and which on a player's computer, and nearly every "why doesn't this work" comes down to that.
