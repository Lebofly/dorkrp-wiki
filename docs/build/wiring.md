---
icon: material/transit-connection-variant
description: Join buttons, sensors, lights and doors with wires, with three projects to build.
---

# Wiring

Wiring makes things react to each other: press a button and a door opens, cross a beam and an alarm sounds. This page explains how it works, then builds three small projects. Numbers are the defaults.

![A player wiring a club's lights and sound desk with the toolgun](../images/wiring.jpg){ loading=lazy }

## Words you need

| Word | Meaning |
| --- | --- |
| Part | A thing made for wiring, such as a button or a screen. Fading doors, keypads and some other things can be wired too |
| Port | A named place on a part where a wire ends |
| Output | A port that gives a value |
| Input | A port that takes a value |
| Wire | A link from one output to one input |

## What travels down a wire

A wire carries a **number** or some **text**.

- On and off are just 1 and 0. Anything other than 0 or empty text counts as on.
- Text that looks like a number, such as "12", counts as that number. Other text counts as 0.
- Text is up to 128 characters.
- A **pulse** is on for a moment, a fraction of a second, then off. A button press is a pulse.

One input takes one wire, and a new wire replaces the old one. One output can feed as many inputs as you like. Taking a wire away puts the input back to nothing.

## Connecting wires

1. Place your parts with their tools (hold ++q++, then **Tools**).
2. Pick the **Wire** tool.
3. Aim at the first part. Its ports are listed by the crosshair. Turn the mouse wheel to pick one.
4. Click.
5. Aim at the second part, pick a port and click again.

Either end can come first. After the first click, only ports that fit are offered.

To remove wires, aim at a part: ++right-button++ takes the wire off the picked port, and ++r++ takes every wire off that part.

A wire can be up to 800 units long. It disappears if either end is removed. You need to own both ends, or have been given [Tools permission](index.md) on them.

!!! tip "See what's going on"
    While you hold the Wire tool, the port list shows the current value of every port and which ones are wired. Use it to find out why something isn't working. Hidden wires (thickness 0) also show while you hold it.

## Working things out

Parts in the **Wire logic** group do the thinking. The simplest is **Logic**: it does one thing, such as and, or, not, compare or add. **Memory** remembers a value, **Timer** handles time.

A **Formula** part does several sums in one go. Its four inputs are `a`, `b`, `c` and `d`.

| You can write | For |
| --- | --- |
| `+ - * / %` and brackets | Sums. `%` is the remainder. Dividing by 0 gives 0 |
| `< > <= >= =` and `!=` | Comparing. `==` works like `=`, and text ignores capital letters |
| `&&`, `||`, `!` | And, or, not |
| `'text'` or `"text"` | Text. `+` joins text to anything |
| `if(x, yes, no)` | One value or the other |
| `min()`, `max()`, `round()`, `floor()`, `ceil()`, `abs()` | Number helpers |
| `has(a, b)` | On when text `a` contains `b` |

For example `if( a > 10, a * 0.9, a )` gives a tenth off anything over 10. A formula can be up to 200 characters. If it has a mistake, the tool tells you what's wrong and places nothing.

## Limits

Players can have 60 wiring parts and 120 wires, and moderators 80 and 160. Wires that go round in a circle are allowed, and are only run a limited number of times a moment.

## Project 1: a button that opens a door

1. Spawn a flat prop, such as a wall, and put it in a doorway.
2. With the **Fading door** tool, click the prop.
3. With the **Button** tool, click the wall beside it.
4. With the **Wire** tool, pick the button's output **Pressed** and click. Then pick the door's input **Open** and click.
5. Press ++e++ on the button.

The door fades for as long as its "Open for" setting says, 4 seconds unless you change it. For a door that stays open until you press again, tick the button's **Stays down until pressed again**.

??? question "Can I open a building's own door?"
    Yes, with a **Door control** part. Place it next to a door you have the key to, then wire **Pressed** to its **Open** input.

## Project 2: a doorbell

1. With the **Button** tool, put a button by your door. Set **Says** to "Ring".
2. With the **Speaker** tool, put a speaker inside. Set **Sound** to High bell.
3. Wire the button's **Pressed** to the speaker's **Play**.
4. To hear it on your phone too, place a **Phone link** and wire the button's **Pressed** to its **Notify**. Set what the notification says in the tool.

Your own phone link is on your phone already, so there's nothing to pair.

## Project 3: a laser alarm

1. With the **Laser** tool, click a wall so the beam crosses your doorway. Leave **Looks for** on People.
2. With the **Lamp** tool, put a red lamp nearby.
3. With the **Timer** tool, place a timer set to **Repeat**, every 1 second.
4. With the **Speaker** tool, place a speaker.
5. Add these three wires:

| From | To |
| --- | --- |
| Laser **Cut** | Lamp **Blink** |
| Laser **Cut** | Timer **Run** |
| Timer **Out** | Speaker **Play** |

While somebody is in the beam, the lamp blinks and the speaker sounds once a second. The beam sees you too. To switch it off from inside, wire a button that stays down to the laser's **Off**.

These last two come ready made as [saved stations](stations.md).

## Next

- [Wiring parts](parts.md) lists every port and setting.
- [Shops](shops.md) uses wiring to take money.
- [Media](media.md) covers cameras, music and lights.
