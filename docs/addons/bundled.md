---
icon: lucide/binoculars
description: What each addon that comes with DorkRP shows you how to do, and which script to look in.
---

# Tour of the bundled addons

DorkRP comes with twelve addons, and they're made with nothing but what this guide describes. When you wonder how to do something, one of them probably does it already.

## Getting the scripts

The scripts of these addons are inside the game's own files. They aren't available as a separate download yet, so use this page to see what's possible, and to know where to look once you have them. Everything in the rest of this guide stands on its own.

If you do have a copy of one: put its folder in your server's `addons` folder, and yours runs in place of the one from the game. Delete your copy to go back.

## Fishing

*The example to learn from.* A rod, bait, a fish market, records and a page in the menu, in small scripts with a lot of comments. Start with `fishing.csx`.

| To see how to | Look in |
|---|---|
| make settings, say no to things, clean up | `fishing.csx` |
| add a job, a shop item, something to hold, a command | `content.csx` |
| let the server decide and a player's game only ask | `rod.csx` |
| put something in the city that people can use | `stall.csx`, `places.csx` |
| let a superadmin place something, with a preview of the real thing | `tool.csx`, `Preview` in `stall.csx` |
| save things and send them to players | `records.csx` |
| draw on the screen, and in the TAB menu | `hud.csx`, `menu.csx` |

[How it plays](../activities/fishing.md)

## Weed growing

*Things that change over time.* From seed to sale, with plants that need care, smell that spreads and a buyer who moves around. Start with `weed.csx`.

| To see how to | Look in |
|---|---|
| let things change over time on the server, and look smooth for players | `pot.csx`, `plant.csx` |
| give many things the same rules, such as "the police can take this" | `WeedThing` in `pot.csx` |
| carry a quality through every step | `WeedLot` in `records.csx`, `drying.csx` |
| say something once when it happens six times | `news.csx` |
| work something out now and then for everything at once | `WeedAir` in `law.csx` |
| hold down a button to do something | `can.csx` |
| have somebody to sell to, at prices that go up and down | `buyer.csx` |
| make a tool that places things, with undo and a list on the Map page | `WeedPlaceTool` in `places.csx` |
| build models out of boxes and balls, and make smoke | `WeedBuild` in `weed.csx` |

[How it plays](../activities/weed.md)

## Being downed

*Changing something the game already does.* A deadly wound puts you on the ground, until somebody helps. Start with `downed.csx`.

| To see how to | Look in |
|---|---|
| step in before somebody dies, and say no to an arrest | `Survives`, `CanArrest` in `downed.csx` |
| clean up when it's turned off in the middle of something | `OnStopping` in `downed.csx` |
| let somebody hold a key on somebody else, with the server checking it | `body.csx` |
| let a body fall, be pulled along and get up again | `ragdoll.csx` |
| put somebody's hands where they belong, for everyone who looks | `DownedHands` in `help.csx` |
| show a sign in the world to one job only | `DownedSign` in `hud.csx` |

[How it plays](../activities/downed.md)

## Bank heist

*A job with stages that a whole crew works on.* Start with `heist.csx`.

| To see how to | Look in |
|---|---|
| run something with stages and a clock | `HeistJob` in `job.csx` |
| make something other addons can open | `HeistVault` in `vault.csx`, with `ICrackable` |
| give somebody something to carry that everybody sees | `bags.csx` |
| have a thing take a while to use, and stop when somebody walks off | `HeistWork` in `build.csx` |
| tell a few players something nobody else should know | `net.csx` |
| place something big against a wall or in a doorway | `HeistVaultTool` in `places.csx` |

[How it plays](../activities/heist.md)

## Black market

*Selling from one player to another.* Start with `content.csx`, then `blackmarket.csx`.

| To see how to | Look in |
|---|---|
| let only one job buy something the game sells, and put it back when the addon goes off | `content.csx` |
| deliver what somebody bought yourself | `TakesDelivery` in `blackmarket.csx`, `Order` in `stock.csx` |
| keep track of goods and money so that nobody gets either for nothing | `BmLoad`, `BmBook` in `stock.csx` |
| sell from one player to another, with the server checking price and distance | `net.csx`, `stall.csx` |
| hold something with first-person hands, and set it down | `case.csx` |
| have synced values in a class that others build on | `BmWork` in `thing.csx` |

[How it plays](../activities/black-market.md)

## Vaults and safes

*Keeping things, and a mini-game.* Start with `vaults.csx`.

| To see how to | Look in |
|---|---|
| make a mini-game where the server knows the answer and a player's game doesn't | `VaultKit` in `kit.csx`, `crackhud.csx` |
| keep money and weapons that can't be lost or doubled | `VaultRecords` in `records.csx`, `VaultSafe` in `safe.csx` |
| show where something would go, and check it again on the server | `fitter.csx`, `fitting.csx` |
| sell something to another player who has to say yes | `Offer` and `Finish` in `fitting.csx` |
| bring the camera up close | `CloseUp` in `rig.csx` and `kit.csx` |

[How it plays](../activities/vaults.md)

## Go-karts

*A place that isn't on the map.* A warehouse with a kart track, far outside the town, with a door that takes people there. Start with `karts.csx`.

| To see how to | Look in |
|---|---|
| put up a place outside the map that nobody has to download | `Build` in `karts.csx`, `hall.csx` |
| take people there and back with a fade | `KartDoors` and `KartFade` in `doors.csx` |
| add a vehicle that isn't in the shop | `KartKinds` in `kart.csx` |
| hold money for people and never lose it | `KartMoney` in `race.csx` |
| follow who's where on a lap, without short cuts | `Follow` and `CountLap` in `run.csx` |
| play music in one place, and change it with what's going on | `KartMusic` in `music.csx` |
| make confetti and lights that every computer does by itself | `show.csx` |

[How it plays](../activities/karts.md)

## Darts and pool

*Matches between two players, for money.* Start with `darts.csx` or `pool.csx`.

| To see how to | Look in |
|---|---|
| keep the models, the rules and the screen on the same measurements | `darts/geo.csx` |
| write the rules so they can be tried without players | `DartsGame` in `darts/match.csx` |
| hold two stakes, pay them out once, and give them back after a crash | `DartsMoney` in `darts/records.csx`, `PoolStakes` in `pool/records.csx` |
| take over somebody's mouse for aiming, and give it back | `DartsAim` in `darts/aim.csx`, `PoolStance` in `pool/stance.csx` |
| let every computer work out the same movement, instead of sending it | `PoolBalls` in `pool/sim.csx` |
| let somebody choose where a bought thing goes | `PoolPlacing` in `pool/content.csx` |

How they play: [darts](../activities/darts.md), [pool](../activities/pool.md)

## Casino

*A lot of machines, and money that has to be right.* Start with `casino.csx`.

| To see how to | Look in |
|---|---|
| have rules that can be tried millions of times without a game | the `_rules.csx` files |
| hold many players' money and pay it once, even after a crash | `money.csx`, `wallets.csx` |
| keep a secret from players until it's time | `blackjack.csx`, `roulette.csx` |
| show the same spin on every computer without sending it | `Run` in `slots.csx` |
| have somebody who greets players and gives them something once a day | `greeter.csx` |
| have hundreds of things that cost nothing while nobody's near | `LookAround` in `casino.csx`, `thing.csx` |

[How it plays](../activities/casino.md)

## Mining and ID cards

Mining (`mining.csx`) has upgrades, orders and something that works while you're away. ID cards (`idcard.csx`) is the smallest of them all: one window that asks new players for their name, in two scripts.

How they play: [mining](../activities/mining.md), [ID cards](../activities/id-card.md)
