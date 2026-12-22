---
icon: lucide/bug
description: Read the messages on the Addons page, and find out why something doesn't happen.
---

# Fixing problems

## Where to look

1. **The Addons page.** Under your addon is what's wrong, as file, line, column and problem: `stand.csx(12,9): There's no Notfy. Did you mean Notify?` Fix the first one first, because the others often come from it.
2. **The console**, or the window of a dedicated server. Everything on the page is there too, with more detail.
3. **Your own words.** `Log.Info( $"cups: {Cups}" );` writes to the console of the computer it runs on. That's also the quickest way to find out **which** computer that is.

## It doesn't start

| It says | It means |
|---|---|
| **Not running**, with a list under it | there's a mistake in a script. Nothing of the addon runs until it's fixed |
| **The version from before is still running** | your last change has a mistake in it. Fix it and save |
| **There's no X. Did you mean Y?** | a name is spelled wrong, or the script it's in isn't there |
| **Is there another class with that name?** | two classes have the same name, in this addon or in another one that's running |
| something about syntax that's fine in your editor | see [Script limits](limits.md) |

## It runs, but

| What happens | Why |
|---|---|
| **It says "with problems"** | something went wrong while it ran: in a rule, in `[Content]`, or on a page. The page says in which class, the console says more |
| **Nothing happens, and there's no error** | most names that don't exist are found when it loads, but not all. Some mistakes only show when that line runs. Try every button, command and prompt once, and look at the console |
| **It works for you but not for others** | you host, so your computer is also the server. Something only happens on one side: see [How addons work](how-it-works.md#the-same-code-runs-on-many-computers) |
| **`OnStart` didn't run** | it doesn't on a reload. Turn the addon off and on |
| **Something in the world still does the old thing** | it keeps what its old script made. Remove it and make a new one |
| **"The script closure is no longer current"** | a `() => ...` from before a reload was used. See [Script limits](limits.md#after-a-reload) |
| **A job or item is missing** | look for an error in your `[Content]` method. When it fails halfway, the rest of it isn't there |
| **Somebody who joined late sees nothing** | you sent it once, before they had your scripts. Use `[Sync]`, `PlayerData` or `SharedData` |
| **What somebody earned is gone after a restart** | you changed it and didn't call `Changed` |
| **Money doesn't change** | `AddMoney` ran on a player's computer. Do it on the server |
| **Your command does something else** | the game has one with that name, and it goes first. The console says "is defined twice" |
| **A model is a plain box** | it's still downloading, or the name is wrong. The console says "There's no model ... on sbox.game" |

## Saving a script does nothing

- Is **Reload when I save a script** on?
- Are you editing the script in the `addons` folder **of the server**, and not a copy somewhere else?
- Is there a mistake in it? Then the version from before keeps running.
- Give it a few seconds. The game looks at the folder a little more than once a second, and waits until a file has stopped changing.

## Test like a player

You host, you're a superadmin, and you were there before the addon started. None of that is true for your players. Before you call it done:

- [ ] Try it with a second player who isn't the host and isn't staff.
- [ ] Let them join **after** you started using it.
- [ ] Press **Reload** in the middle of something.
- [ ] Turn it off in the middle of something, and on again.
- [ ] Restart the server, and see what's still there.
- [ ] Die, get arrested and leave the server, each in the middle of something.
- [ ] Try it with no money, with a full inventory, and with handcuffs on.

## Slow

If the game stutters while your addon is on:

- Look at your `OnUpdate` methods. Let a `TimeUntil` hold back what doesn't have to happen every frame.
- `GetAllComponents` and `RpPlayer.All` with a lot of `Where` and `OrderBy` add up when every one of your things does it every frame. Do it once for all of them.
- A light with shadows is drawn six times over. Turn `Shadows` off for small ones.
- Leave out what nobody can see: compare `Scene.Camera.WorldPosition` with where your thing is, and do nothing when it's far away.
- Don't change a `[Sync]` value every frame.
