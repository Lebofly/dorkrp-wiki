---
icon: material/target
description: How to play darts, the three games, throwing and playing for money.
---

# Darts

Dartboards you can play on alone for your best score, or against somebody, for fun or for money. All numbers here are the defaults, which a server owner can change.

![A dartboard in one of the city's bars](../images/darts.jpg){ loading=lazy }

## Start a game

On Rp Downtown there's a board in the Crooked Tap and one near where you arrive.

1. Press ++e++ on a board.
2. Choose **On your own** or **Against somebody**.
3. Choose the game, how to finish and, against somebody, how many legs win the match (1, 2 or 3).
4. Against somebody, choose **Friendly** or a stake, then put up the match. Somebody else presses ++e++ on the board to take it.

A match stays up for 120 seconds. You pay nothing until somebody takes it, but you have to stay near the board. Who throws first is drawn, and you take turns starting each leg.

## The games

| Game | How you win a leg |
| --- | --- |
| 301 | Score down from 301 to exactly 0 |
| 501 | Score down from 501 to exactly 0 |
| Around the clock | Hit 1 to 20 in order, then the bull |

In 301 and 501 you choose whether to finish **on a double** (the thin outer ring, or the middle of the bull) or **on anything**. Going past 0 is a bust: nothing from that turn counts. With a double finish, being left on 1, or reaching 0 without a double, is a bust too.

## Throwing

Each turn is three darts and you have 35 seconds for them.

1. Stand at the line on the floor and look at the board. Your view moves in.
2. Move the mouse to move your hand. It's never quite still.
3. Hold ++left-button++ to draw your arm back.
4. Let go in the marked part of the meter. Too early and the dart drops low, too late and it flies high.

Hold ++shift++ or ++right-button++ to hold your breath. It steadies your hand for up to 4 seconds and takes about 6 to come back. Running out makes your hand shakier for a while, and so does moving while you aim. Keys can be changed in the game's settings.

A short tap doesn't throw. Look well away from the board, or take something out, to stop aiming.

## Money

| Setting | Default |
| --- | --- |
| Lowest stake | $10 |
| Highest stake | $5,000 |

Both players pay when the match is taken, and the winner gets both stakes. A rematch needs both of you to agree, and both pay again.

You lose the match, and your stake, if you:

- give up or leave the server
- die, or are arrested by somebody other than your opponent
- walk more than about 15 feet from the line (you're warned first)
- are downed or in handcuffs and not back within 20 seconds
- let three turns in a row pass without throwing a dart

Some endings work the other way:

| What happens | Result |
| --- | --- |
| Your opponent hurt you in the last minute and you can't go on | Your opponent loses (leaving the server still loses) |
| Your opponent arrests you | Nobody wins, both get their stake back |
| Both players leave, or the server stops | Both get their stake back |
| The board is taken down or darts are switched off | Both get their stake back |

## Tips

- A perfect aim and release still strays a little, so the treble 20 isn't a sure thing. A big single beats a narrow miss next to it.
- Save your breath for the dart that matters, such as the finishing double.
- On your own, the board keeps your fewest darts for each game. The **Your records** tab also shows your wins, your best turn and more.

## For server owners

`thieves.rpdowntown3t` has two boards already. On other maps a superadmin hangs them.

- Use the **Dartboard** tool: ++tab++, Server setup, Map, or the toolgun's Setup list. It places, moves and removes boards. Aim at a wall with about 8 feet of free space in front of it.
- `/dartsreset` calls off the match at the board near you and returns both stakes. It's for admins.

Wagers, stake limits and times are in [Addon settings](../reference/addon-settings.md).
