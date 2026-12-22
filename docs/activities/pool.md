---
icon: material/billiards
description: How to play pool, the eight-ball rules, wagers and buying your own table.
---

# Pool

Pool tables where you can practise alone or play eight-ball against somebody, for fun or for money. All numbers here are the defaults, which a server owner can change.

![A pool table with the balls racked](../images/pool.jpg){ loading=lazy }

## Start a game

On Rp Downtown there's a table near where you arrive. Press ++e++ on a table, then:

- **Practise:** clear the table on your own in as few shots as you can.
- **Against somebody:** choose a stake, or none, and press **Find somebody to play**. Somebody else presses ++e++ on the table to take you on.

A challenge stays open for 120 seconds. Stay near the table.

## Take a shot

When it's your turn, press ++e++ on the table to step up to it. Keys can be changed in the game's settings.

| Key | What it does |
| --- | --- |
| Mouse | Aim |
| ++left-button++ | Hold, pull the mouse back and let go to shoot. Further back is harder |
| ++w++ ++a++ ++s++ ++d++ | Choose where the cue hits the white, for spin |
| ++r++ | Hit the middle of the white again |
| ++shift++ | Aim more slowly |
| ++space++ | Look from above, and back |
| ++right-button++ | With the cue drawn back, cancel. Otherwise open the menu |
| ++e++ | Step back from the table |

With **ball in hand** you put the white wherever you like before you shoot.

## Eight-ball rules

- The starting player is drawn. In a rematch, whoever lost breaks.
- After the break, whoever pots a ball first gets that kind: solids or stripes.
- Pot one of your own and you go on. Otherwise it's your opponent's turn.
- Once your seven are down, pot the 8 to win. Pot it too early, or with a foul, and you lose.
- If the 8 goes down on the break, it comes back onto the table.
- You don't have to call a pocket.

A foul gives your opponent ball in hand. It's a foul to:

- pot the white
- hit nothing
- hit the wrong ball first
- play a shot where no ball goes down and nothing reaches a cushion

You have 45 seconds for a shot (the break gets 10 more). Running out is a foul, and three times in a row loses the game.

In practice, potting the white costs an extra shot. The table frees itself after 4 minutes without a shot.

## Money

| Setting | Default |
| --- | --- |
| Smallest stake | $10 |
| Largest stake | $10,000 |

Both players pay when the game starts, and the winner gets all of it.

| What happens | Result |
| --- | --- |
| You give up, leave the server, die or are arrested | You lose your stake |
| You walk a long way from the table and don't come back within 20 seconds | You lose your stake (you're warned first) |
| Your opponent kills you or arrests you | Your opponent loses |
| Both of you are gone at the same moment | Both get their stake back |
| The server stops, pool is switched off or the table is taken away | Both get their stake back |

## Your own table

Buy a **Pool table** in the shop (++n++), under Fun, for $2,500. You can own one. After paying, look where it should go:

| Key | What it does |
| --- | --- |
| ++left-button++ | Put it down |
| ++r++ | Turn it |
| ++right-button++ | Cancel and get your money back |

It needs a level floor, room around it and a clear doorway. If you don't place it within 3 minutes, die or are arrested first, you get your money back.

Anybody can play on your table. Look at it and type `/poolmove` to move it, or `/poolsell` to sell it for half the price. Neither works while somebody's playing.

## Tips

- Hit the white low to draw it back, high to let it roll on. This helps you avoid potting it.
- Use the view from above to check long angles.
- Watch your stake when you step away. Finish the game before you wander off.

## For server owners

`thieves.rpdowntown3t` has one table already. On any map, a superadmin can add tables that stay there with the **Pool table** tool: ++tab++, Server setup, Map, or the toolgun's Setup list. Players can buy tables from the shop without that.

`/pool` (superadmin) lists what's happening on each table and how much money is being held. Wagers, stakes, times and the length of the aiming line are in [Addon settings](../reference/addon-settings.md). Change the table's price and limit with the rest of the shop, see [Jobs and shop](../server/jobs-and-shop.md).
