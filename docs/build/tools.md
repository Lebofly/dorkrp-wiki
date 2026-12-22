---
icon: material/tools
description: Every toolgun tool, what each button does and what you can set.
---

# Tools

The toolgun is a gun you build with: you pick a tool, aim and click. Everybody carries it. This page lists every building tool. Numbers are the defaults.

## Using the toolgun

1. Hold ++q++ and open the **Tools** tab to pick a tool.
2. Change its settings there. Settings are remembered per tool.
3. Take out the toolgun, aim and click.

The crosshair turns blue when the tool can be used on what you're aiming at, and red when it can't. Tools reach 1,000 units. For tools that need two clicks, the second point can be further from the first, and pressing a different button cancels the first one. Hold ++alt++ to snap to the grid's corners.

You can save up to 20 named presets of a tool's settings, and **Defaults** puts them back. Distances are in units. Keys can be changed.

Below, "Left" means ++left-button++, "Right" means ++right-button++, and ++r++ is reload. A dash means the button does nothing.

Most tools work only on props and things you built, and only on your own or ones you've been let into. See [prop protection](index.md). "Admin" marks tools that only admins have by default.

## Building

| Tool | Left | Right | ++r++ | Settings |
| --- | --- | --- | --- | --- |
| Remover | Remove it | Remove it and everything joined to it | - | - |
| Stacker | Stack copies outwards from the face you click | - | - | Count 1 to 10, Gap 0 to 64, Weld them together |
| Precision | Push it away from you | Pull it towards you | Turn it round the face | Distance 0.25 to 64, Turn 5 to 90 degrees |
| Duplicator (Admin) | Copy a prop and everything joined to it | Paste where you aim | - | - |
| Share | Share it | Stop sharing it | - | Share with, Physgun on, Tools on, Use on, Damage off |

- **Stacker** copies are frozen and count towards your prop limit and any prop price.
- **Precision** freezes the prop.
- **Duplicator** copies up to 60 props and their joints. Wheels, lights and keypads aren't copied. You can paste every 3 seconds.
- **Share** does the same as `/shareprop`, and covers whatever is joined to the thing.

## Looks

| Tool | Left | Right | ++r++ | Settings |
| --- | --- | --- | --- | --- |
| Colour | Paint it | Copy a prop's colour | Back to normal | Colour |
| Material | Apply it | Copy a prop's material | Back to normal | Material |
| Resize | Bigger | Smaller | Normal size | Step 1 to 50 percent |

Materials include woods, metals, concrete, brick, wallpaper, glossy plastic, floor tiles and plain white. Props can be between a quarter and two and a half times their normal size.

## Lights

| Tool | What it places | Settings |
| --- | --- | --- |
| Light | A lamp on anything, including the map. Press ++e++ to switch it | Colour, Range 50 to 600, Brightness 0.1 to 4 |
| Lamp | A small indicator lamp | Colour |
| Spotlight | A beam you can aim | Colour, brightness, turn, tilt, width, beams |
| Light strip | A tube of light | Two colours, brightness, pattern, length, up and down |
| Light panel | Lit tiles | Two colours, brightness, pattern, tiles wide and high, tile size |
| Neon sign | Glowing writing | Colour, brightness, text, size |
| Mirror ball | Dots of light round a room | Two colours, brightness, speed |
| Smoke machine | Puffs of smoke | Colour, amount |

For each one, ++left-button++ places it, or changes the settings of the one you aim at. Ports and settings are in [Wiring parts](parts.md).

## Joints

Joints tie two things together. Click the first thing, then the second. ++r++ removes every joint of that kind from a thing.

| Tool | Left | Right | Settings |
| --- | --- | --- | --- |
| Weld | Weld two things where they are | Snap one face onto the other, then weld | No give at all |
| No-collide | Let two things pass through each other | - | - |
| Rope | Tie them with a rope | - | Slack 0 to 500, Width, Rigid like a rod, Colour |
| Axis (Admin) | Hinge them on the face clicked first | - | Friction 0 to 10 |
| Ball joint (Admin) | Swing any way round the first point | - | Friction |
| Slider (Admin) | Slide along the line between the points | - | Friction, Width |

Weld and Rope can attach to the map. No-collide can't. With Weld's right button, the first thing must be a prop, which moves and is frozen.

## Moving parts

All three are admin only by default. Left places one on an unfrozen prop.

| Tool | What it does | Settings |
| --- | --- | --- |
| Wheel (Admin) | Drives and steers a contraption | Speed, Power, Reversed, keys for forward, back, steer left and steer right |
| Thruster (Admin) | Pushes into the surface it stands on | Power, Push key, Pull key |
| Hoverball (Admin) | Holds a height | Speed 0 to 5, Air resistance 0 to 10, Up key, Down key |

Keys are keyboard key names. The defaults use the number pad: 8 forward or push, 5 back, plus for up and minus for down.

## Doors

| Tool | Left | Right | Settings |
| --- | --- | --- | --- |
| Fading door | Turn a prop into a door that fades | Turn it back | Open for 2 to 60 seconds, Stay open until used again, Start open, Key to open it |
| Keypad | Place a keypad, or change the code on one | Click a keypad and a fading door to link or unlink them | Code (1 to 6 digits), Open for 2 to 60 seconds |

A **fading door** turns faint and lets people through while it's open, and is solid again when it closes. You open it with its key (number pad 0 by default) from up to 3,000 units, through a keypad, or with [wiring](wiring.md). It won't trap somebody standing in it: it stays see-through until they move.

A **keypad** opens up to 8 linked doors. You, as its owner, just press ++e++. Everyone else gets a code box. After 4 wrong codes it locks for 20 seconds. Police and criminals have ways to force doors and keypads: see [Crime](../play/crime.md).

The building's own doors aren't fading doors. To wire those, use the Door control part below.

## Selling

| Tool | Left | Right | Settings |
| --- | --- | --- | --- |
| Till | Place or change | - | Price 0 to 20,000, Sells |
| Stock box | Place or change | - | Size, Sign, Colour, Pay strangers, Only takes things called |
| Vending machine | Place or change | - | Size, Price, Sign, Colour |
| Payout | Place or change | - | Pays, Never more than |
| Saved stations | Build the chosen one | Save what you aim at | Name, list of stations |

See [Shops](shops.md) and [Saved stations](stations.md).

## Wiring

| Tool | Left | Right | ++r++ |
| --- | --- | --- | --- |
| Wire | Start a wire from the picked port, then click the other end | Take the wire off the picked port | Take every wire off it |
| Radio | Place or change | - | - |
| Phone link | Place or change | - | - |

The Wire tool has two settings: Colour, and Thickness from 0 to 2 (0 hides the wire). How to wire is on the [Wiring](wiring.md) page.

## Wiring parts

Each of these places a part, or changes the settings of one you aim at, with ++left-button++. Ports and settings are on [Wiring parts](parts.md).

| Group | Tools |
| --- | --- |
| Wire inputs | Button, Sensor, Laser, Dial, Microphone, ID reader, Camera |
| Wire logic | Value, Logic, Memory, Timer, Wave, Beat clock, List, Colour mixer, Fade, Sound levels, Formula |
| Wire outputs | Screen, Speaker, Door control, Custom screen |

The **Custom screen** tool uses all three buttons: ++left-button++ places your chosen design, ++right-button++ designs the screen you aim at, and ++r++ takes a copy of that screen's design. See [Custom screens](screens.md).

!!! info "Setup tools"
    Staff who set up the map have their own tools on a separate tab. They're covered in [Map setup](../server/map.md).
