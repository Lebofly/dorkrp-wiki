---
icon: lucide/sliders-horizontal
description: Give server owners options for your addon with the Property attribute.
---

# Settings

A public `[Property]` in your `RpAddon` class is a setting. It shows up under your addon in ++tab++, **Server setup**, **Addons**, and a change counts right away, without a reload.

```csharp title="settingsdemo/settingsdemo.csx"
using System;
using Sandbox;
using DorkRP;

public enum SettingsDemoMood { Quiet, Normal, Wild }

public sealed class SettingsDemo : RpAddon
{
	[Property, Title( "Open for business" )]
	public bool IsOpen { get; set; } = true;

	[Property, Title( "Price" ), Description( "What one ticket costs." ), Range( 1, 5000 )]
	public int Price { get; set; } = 100;

	[Property, Title( "Speed" ), Description( "1 is normal, 2 is twice as fast." ), Range( 0.1f, 5 )]
	public float Speed { get; set; } = 1;

	[Property, Title( "Name on the sign" )]
	public string Sign { get; set; } = "Tickets";

	[Property, Title( "Colour of the sign" )]
	public Color SignColor { get; set; } = Color.White;

	[Property, Title( "Mood" )]
	public SettingsDemoMood Mood { get; set; } = SettingsDemoMood.Normal;

	public static SettingsDemo Get() => RpAddon.Find<SettingsDemo>();

	// Every computer: the settings were filled in, or the owner changed one.
	public override void OnSettings()
	{
		Price = Math.Max( 1, Price );
	}
}
```

## The rules

- It has to be a **public** property with `get` and `set`, in the `RpAddon` class itself. A setting in another class isn't found.
- It can be a `bool`, `int`, `float`, `string`, `Color` or an `enum`.
- The value you give it in the script is the default. Owners can always go back to that.
- `[Title]` is the name, `[Description]` the small text under it, and `[Range( least, most )]` its limits.

!!! warning "Renaming loses what owners chose"
    A setting is kept by the name of its class and its property. Rename either one, and every server goes back to the default. Change the `[Title]` as often as you like: that's only what people read.

## Using them

Read a setting at the moment you need it:

```csharp
var price = SettingsDemo.Get()?.Price ?? 100;
```

Don't copy it into something else when the addon starts, and don't read it in a `[Content]` method. That can run before your addon class exists, and it doesn't run again when a setting changes. If something has to happen when an owner changes one, do that in `OnSettings`.

Every player's computer gets the settings too, so a prompt or a page can show the price. The settings of a class in a `.server.csx` stay on the server.

## Good settings

- **Say what the number means.** "Seconds until a bite" beats "Bite time", and "1 is normal, 2 pays double" beats "Multiplier".
- **Don't repeat what the game already has.** Owners can change salaries, limits, shop prices, and who can buy what under **Jobs** and **Shop** in Server setup.
- **Choose defaults that work.** Most owners never open the page.
- **Leave secrets empty.** For a web address with a key in it, make a setting in a `.server.csx` with `""` as its default.

To see what others offer, look at the [settings of the bundled addons](../reference/addon-settings.md).
