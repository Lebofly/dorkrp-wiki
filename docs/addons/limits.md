---
icon: lucide/ban
description: What normal C# can do and DorkRP scripts can't, and what to write instead.
---

# Script limits

Scripts are C# with limits, because servers run code from people they've never met. Your code editor doesn't know about these. The Addons page finds most of them when it loads your script, and says what to write instead.

## Classes

| Doesn't work | Instead |
|---|---|
| a `static` field that changes | keep it in your `RpAddon`. `const` and `static readonly` are fine |
| a static property | a static method: `public static MyAddon Get() => ...` |
| `{ get; } = ...` | `{ get; private set; } = ...` |
| `init`, `record Name( ... )` | a class with `{ get; set; }` |
| `abstract` and `partial` classes, an `interface` of your own | a normal class with `virtual` methods |
| a class of your own with a `<T>` | one class for each kind |
| `class Name( int x )` | a normal constructor inside the class |
| two classes with the same name, also in another addon | start every name with that of your addon |
| your classes in `namespace DorkRP` | no namespace |
| a `GameObjectSystem` | an `RpAddon`. A system only starts with the next map |

You can use the interfaces of the game, such as `IMapPlace`, `ICrackable`, `IWired` and `IAfterLoad`. You just can't make new ones.

## Inside a method

| Doesn't work | Instead |
|---|---|
| `[ "a", "b" ]` as a list | `new string[] { "a", "b" }` |
| `var (a, b) = ...`, giving back two things | two lines, or a small class for the two |
| `text[1..]`, `^1` | `text.Substring( 1 )`, `Skip` and `Take` |
| `yield return` | put them in a `List` and give that back |
| `something.OnEvent += ...` with a lambda | override a method. For clicks on a panel: `AddEventListener( "onclick", () => ... )` |
| an `event` of your own | call a method, or keep a `List<Action>` |
| `void Show() => thing?.Show();` with a `?.` | a normal body: `{ thing?.Show(); }` |
| `ToString()` on an enum of your own | a method with a `switch` that gives the text |
| `0` as a `ulong` | `0UL` |
| `a ? b : c` or `a?.B() ?? c`, when it says "Both conditional branches must produce values" | an `if` |
| `this` and `params` in front of a parameter | a normal static method, and an array |

## Attributes

They only take plain text, numbers, and true or false.

| Doesn't work | Instead |
|---|---|
| an enum, such as `MinRank = Rank.Admin` | `Needs = "admin"` |
| an array | up to three names: `[Command( "a", "b" )]` |

## Components and networking

| Doesn't work | Instead |
|---|---|
| `[Sync]` in a class that other scripts inherit from | put it in the last class, or in a component next to it |
| `GameObject.Clone( ... )` inside a component | `Sandbox.GameObject.Clone( ... )` |
| setting the `TimeUntil` of another object to a number | let that object do it |
| a whole number in a `[Sync] float` | write `0f`, or `(float)count` |
| `go.SolidBounds()` | `go.GetBounds()`, or `BoundsExtensions.SolidBounds( go )` |
| a static method of a base class by its name alone | with the class: `RpWeapon.CanAct( player )` |

## Waiting

| Doesn't work | Instead |
|---|---|
| `async void` | `async Task`, started with `_ = Name();` |
| `await` inside a `try` or a `foreach` | a `for` loop, and the `try` in another method |
| `GameTask` | a component has its own: `await Task.DelayRealtimeSeconds( 1 )` |
| another thread | nothing of a script runs on one |

An `async` method that's waiting when somebody presses **Reload** never goes on. For most things a `TimeUntil` in `OnUpdate` is simpler, and survives a reload.

## Screens

| Doesn't work | Instead |
|---|---|
| Razor | [the ready-made screens](screens.md), or a `Panel` in code |
| `InputFocus` | `Blur()` on the text field, to let go of it |

## After a reload

Every `() => ...` from before a reload stops working, with "The script closure is no longer current". The game makes all it knows of again: windows, pages, HUD, phone apps, shop items and weapons. An open window closes. If you keep an `Action` yourself, in a field of a component, make it again.

## Size

An addon can have 200 scripts and two million characters. One from the Workshop can be 64 MB, and has to download within 90 seconds.
