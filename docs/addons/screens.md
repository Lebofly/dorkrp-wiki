---
icon: lucide/layout-dashboard
description: Make menu pages, windows and HUD boxes from code, in the looks of the game, with UiPart.
---

# Pages, windows and HUD

Scripts can't use Razor, the way s&box games normally make their screens. Instead the game has ready-made ones: you say in code what should be on them, and they look like the rest of DorkRP.

Make a class based on one of these, give it the attribute, and write `Build`:

| Base | Attribute | What it is |
|---|---|---|
| `MenuPage` | `[MenuTab( "Title", "icon", Order = 60, Group = "City" )]` | a page in the TAB menu |
| `PageSection` | `[PageSection( "Players" )]` | something extra at the bottom of a page that's there already, by its title |
| `MenuWindow` | `[HudPanel( Order = 105 )]` | a window in the middle, with the mouse free |
| `HudBox` | `[HudPanel]` | a small box on the screen while playing |
| `PhonePage` | `[PhoneApp( "id", "Title" )]` | [an app on the phone](phone-apps.md) |

## How `Build` works

`Build` says what should be there **now**, as if nothing was there yet. It runs a few times a second while somebody looks at it, and only what's different is changed on the screen.

So there's nothing to keep up to date: read what you need and put it on the page. Two things don't belong in it:

- **Don't change anything**, such as a counter. You don't know how often it runs.
- **Don't call the server.** That goes in what a button does.

`Redraw()` runs it right away, for when you can't wait half a second.

## A page in the TAB menu

```csharp title="gym/gym.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

public sealed class GymSave
{
	public int Lifts { get; set; }
}

public sealed class GymAddon : RpAddon
{
	public PlayerData<GymSave> Saves { get; private set; } = new PlayerData<GymSave>( "gym/players" );

	public static GymAddon Get() => RpAddon.Find<GymAddon>();
}

[MenuTab( "Gym", "fitness_center", Order = 61, Group = "City" )]
public sealed class GymPage : MenuPage
{
	// Tabs along the top. Leave this out for none.
	protected override string[] Tabs => new string[] { "Lift", "Who's here" };

	protected override void Build( UiPart page )
	{
		var gym = GymAddon.Get();
		if ( gym == null ) return;
		if ( Tab == "Lift" ) BuildLift( page, gym );
		else BuildPeople( page );
	}

	void BuildLift( UiPart page, GymAddon gym )
	{
		var mine = gym.Saves.Mine;
		page.Title( "Your arms" );
		page.Bar( Math.Clamp( mine.Lifts / 100f, 0, 1 ), $"{mine.Lifts} of 100" );
		var kilos = page.Number( "Kilos", 20, 5, 100, 5 );
		page.Button( $"Lift {kilos} kg", () => GymNet.Lift( kilos ), "fitness_center" ).Main().Off( mine.Lifts >= 100 );
		page.Note( "You have to be standing up for this." );
	}

	void BuildPeople( UiPart page )
	{
		var onlyPolice = page.Toggle( "Only the police" );
		var people = RpPlayer.All.Where( x => !onlyPolice || x.IsPolice ).ToArray();
		if ( people.Length == 0 ) page.Empty( "Nobody." );
		foreach ( var player in people )
		{
			var line = page.Line( player.RpName, player.JobName, $"avatar:{player.SteamId}" );
			if ( player.IsWanted ) line.Tag( "Wanted" ).Color( Color.Red );
		}
	}
}

public static class GymNet
{
	[Rpc.Host]
	public static void Lift( int kilos )
	{
		var player = RpPlayer.For( Rpc.Caller );
		var gym = GymAddon.Get();
		if ( !player.IsValid() || gym == null || kilos < 5 || kilos > 100 || !RpChat.Ready( player, "gym.lift", 1 ) ) return;
		gym.Saves.Of( player ).Lifts++;
		gym.Saves.Changed( player );
	}
}
```

| `[MenuTab]` | |
|---|---|
| title, icon | the icon is a [Material icon](https://fonts.google.com/icons) |
| `Order` | the lowest is at the top. The game's own go up in tens |
| `Group` | the heading it's under |
| `Group = "Activities"` with `About = "Catch and sell fish"` | for something to do: it gets a tile on the Activities page instead of a line in the list |

Override `WhyNot` to say in a few words why the page can't be used right now.

## What you can put on it

### Words and pictures

| `page.` | |
|---|---|
| `Title( text )`, `Text( text )`, `Big( text )`, `Note( text )` | `Note` is small and grey |
| `Empty( text )` | in the middle, for when there's nothing to show |
| `Fact( "12", "cups sold" )` | a number with what it is |
| `Tag( "Wanted" )` | a word in a small block |
| `Icon( "star" )` | |
| `Picture( source, size )` | `"thumb:facepunch.can_small"` is something on sbox.game, `$"avatar:{steamId}"` is somebody's own picture |
| `Bar( 0.4f, "40%" )` | how far something is, from 0 to 1 |

### Room for other things

| `page.` | |
|---|---|
| `Row()`, `Column()` | next to each other, under each other: `var row = page.Row(); row.Text( "Hello" );` |
| `Grid()` | next to each other, going on to the next row when it's full. For facts and cards |
| `Card()` | a block |
| `Line( name, detail, icon )` | one line of a list. What you put in it goes on the right. The icon can be a picture too |
| `Space()` | pushes the rest of a row to the other side |

### Things to press and fill in

| `page.` | Gives |
|---|---|
| `Button( text, () => ..., icon )` | |
| `SureButton( text, () => ... )` | asks for a second press |
| `Toggle( text )` | true while it's on |
| `Choose( new string[] { "Day", "Week" } )` | the one that's chosen |
| `Number( text, start, least, most, step )` | the number |
| `Field( "name", "hint" )` | what's typed in it. `SetField( "name", "" )` empties it |
| `PickPlayer( "name" )` | the player they picked, or null |

The game remembers what somebody chose or typed between two runs of `Build`. You only read it.

### Finishing touches

Everything that isn't something to fill in gives back what it made, so you can go on:

```csharp
page.Button( "Sell", () => MyNet.Sell() ).Main().Off( count == 0 ).Tip( "All of it" );
```

| | |
|---|---|
| `Main()`, `Good()`, `Bad()` | the button to press, green, red |
| `Off( when )` | grey, and it can't be pressed |
| `Tip( text )` | said when the mouse is on it |
| `OnPress( () => ... )` | for what isn't a button, such as a card |
| `Color( c )`, `Background( c )` | |
| `Small()`, `Center()`, `Grow()`, `Width( 80 )`, `Height( 80 )` | sizes are in pixels of a screen that's 1080 high |
| `Class( "name" )` | a class of your own stylesheet |

## A box on the screen

```csharp title="gym/hud.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

[HudPanel( Order = 41 )]
public sealed class GymBox : HudBox
{
	// Asked all the time, so keep it short.
	protected override bool IsShown => RpPlayer.Local.IsWanted;
	protected override HudPlace Place => HudPlace.TopRight;

	protected override void Build( UiPart box )
	{
		box.Text( "You're wanted" ).Color( Color.Red );
		box.Note( RpPlayer.Local.WantedReason );
	}
}
```

`Place` is `HudPlace.Right`, `TopRight`, `Left` or `Bottom`. The box makes way when a big menu opens.

## A window

`MenuWindow` frees the mouse, closes on ++escape++, and makes sure only one is open. This one shows everybody a message from the staff.

```csharp title="notice/notice.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

[HudPanel( Order = 105 )]
public sealed class NoticeWindow : MenuWindow
{
	string _text = "";

	protected override string Title => "A message from the staff";

	protected override void Build( UiPart window )
	{
		window.Text( _text );
		window.Button( "Got it", () => Close() ).Main();
	}

	// On a player's own computer.
	public static void Show( string text )
	{
		var window = MenuWindow.Show<NoticeWindow>();
		if ( window == null ) return;
		window._text = text;
		window.Redraw();
	}
}

public static class NoticeNet
{
	// On the server, which tells everybody's game to open the window.
	[Command( "notice", Help = "Show everybody a message in a window.", Usage = "<text>", Category = "Notice", Needs = "admin" )]
	public static void Notice( CommandContext ctx )
	{
		if ( ctx.Text.Length == 0 )
		{
			ctx.Fail( "Say what it should say." );
			return;
		}
		ShowRpc( RpChat.Clean( ctx.Text ) );
	}

	[Rpc.Broadcast( NetFlags.HostOnly )]
	static void ShowRpc( string text )
	{
		NoticeWindow.Show( text );
	}
}
```

To open a window when somebody uses a thing of yours, send the RPC to them alone:

```csharp
protected override void OnUse( RpPlayer player )
{
	using ( Rpc.FilterInclude( player.Connection ) ) OpenRpc();
}

[Rpc.Broadcast( NetFlags.HostOnly )]
void OpenRpc()
{
	MenuWindow.Show<MyWindow>();
}
```

## Add to a page that's there

A `PageSection` goes at the bottom of an existing page, by the title of that page. There's a tip jar at the bottom of the Jobs page in [Recipes](recipes.md#a-tip-jar-for-the-whole-server).

## Your own looks

Put a stylesheet in the constructor, and use its classes with `Class( "name" )`:

```csharp title="gym/styled.csx"
using System;
using Sandbox;
using DorkRP;
using DorkRP.UI;

[MenuTab( "Gym rules", "gavel", Order = 62, Group = "City" )]
public sealed class GymRules : MenuPage
{
	public GymRules()
	{
		StyleSheet.Parse( Styles );
	}

	protected override void Build( UiPart page )
	{
		page.Title( "House rules" );
		page.Card().Class( "gym-rule" ).Text( "Put the weights back." );
		page.Card().Class( "gym-rule" ).Text( "No shouting." );
	}

	const string Styles = @"
@import ""/UI/Theme.scss"";
.gym-rule {
	border-left: 4px solid $paint-yellow;
	padding: 12px;
	margin-bottom: 8px;
	background-color: $well;
}
";
}
```

Start with that `@import`, and you can use the game's colours by name: `$blue`, `$text`, `$well`, `$hud-bg`, `$paint-yellow`. Owners can give their server a [theme](../server/theme.md), and then your screens follow it. For something you draw yourself there's `UiTheme.Get( UiTheme.Accent )`, also with `Menu`, `Text`, `Hud`, `HudText` and `Mark`.

## A panel by hand

For something that moves all the time, make a `Panel` with `[HudPanel]`. Put its parts together in the constructor and change them in `Tick`:

```csharp title="speedo/speedo.csx"
using System;
using Sandbox;
using Sandbox.UI;
using DorkRP;
using DorkRP.UI;

[HudPanel( Order = 42 )]
public sealed class SpeedoPanel : Panel
{
	readonly Label _speed;

	public SpeedoPanel()
	{
		// "hud-part" makes way when a big menu opens.
		AddClass( "speedo hud-part" );
		StyleSheet.Parse( Styles );
		_speed = AddChild( new Label { Classes = "speed" } );
	}

	public override void Tick()
	{
		var me = RpPlayer.Local;
		var isOn = me.IsValid() && me.IsAlive;
		SetClass( "on", isOn );
		if ( isOn ) _speed.Text = $"{me.Controller.Velocity.Length / 17.6f:n0} mph";
	}

	const string Styles = @"
.speedo {
	position: absolute;
	left: 50%;
	bottom: 120px;
	opacity: 0;
	color: white;
	font-size: 24px;
	&.on { opacity: 1; }
}
";
}
```

- Set `Tokenize = false` on a `Label` with anything people typed. Otherwise a text that starts with `#` is looked up as a translation.
- `Tick` runs every frame. Only set what changed.
- The biggest example is `fishing/hud.csx`.

**Want to replace the game's HUD?** Make your own this way, and have the owner hide the game's under **Server setup**, **Theme**.
