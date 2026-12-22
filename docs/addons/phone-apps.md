---
icon: lucide/smartphone
description: Put your own app on everybody's phone.
---

# Phone apps

Everybody in the city carries a [phone](../play/phone.md), and an addon can put an app on it. It's made like any other [screen](screens.md): write `Build`, and use the same parts.

```csharp title="policefinder/app.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

// Top and Bottom are the colours of its icon.
[PhoneApp( "policefinder", "Police finder", Icon = "local_police", Top = "#3c7de0", Bottom = "#2a4fb0" )]
public sealed class PoliceFinderApp : PhonePage
{
	protected override void Build( UiPart page )
	{
		var me = RpPlayer.Local;
		if ( !me.IsValid() ) return;

		var police = RpPlayer.All.Where( x => x.IsPolice && x != me ).ToArray();
		page.Fact( $"{police.Length}", "police in the city" );
		if ( police.Length == 0 ) page.Empty( "You're on your own." );
		foreach ( var officer in police )
		{
			// A metre is about 39 inches.
			var away = me.WorldPosition.Distance( officer.WorldPosition ) / 39;
			page.Line( officer.RpName, officer.JobName, "local_police" ).Text( $"{away:n0} m" );
		}
		page.Title( "In trouble?" );
		var text = page.Field( "text", "What's going on?" );
		page.Button( "Call the police", () => Emergency.Request( Emergency.PoliceCall, text ), "call" ).Main().Off( text.Length == 0 );
	}
}
```

| `[PhoneApp]` | |
|---|---|
| id, title | the id is what the game knows it by. Start it with the name of your addon |
| `Icon` | a [Material icon](https://fonts.google.com/icons) |
| `Top`, `Bottom` | the two colours of the tile |
| `Ink` | the colour of the icon: `"white"` unless you change it. Use a dark one on a light tile |
| `Order` | its place on the home screen. 50 unless you change it |

Override `Title` to put something else at the top than the name of the app.

## Small screens

The phone is narrow, so give things room:

- One thing next to another is plenty. Use `Line` for lists, and put a button in it with `line.Button( "Wave", ... ).Small()`.
- Leave out the third number. `Fact` in a `Grid` fits two in a row.
- Show the most important thing first. People have the phone out while something else is going on.

## Tell people something

`Phone.Notify( "policefinder", "Title", "What happened" )` shows a notification on the phone of whoever sits at this computer. From the server, send an `[Rpc.Broadcast]` to that player and call it in there, the way `OpenRpc` does in [Pages, windows and HUD](screens.md#a-window).
