---
icon: material/gavel
description: How to get elected mayor and run the city with laws, licences, lockdowns and lotteries.
---

# Mayor

The mayor runs the city. You write the laws, sign warrants, grant gun licences, lock the city down and run lotteries. Only one player can be mayor. The numbers and keys here are the defaults. Server owners can change the numbers, and you can change your keys.

## Getting elected

1. Type `/votemayor`, or pick Mayor in the job menu (++m++).
2. Everyone else gets 20 seconds to vote.
3. You win if more people say yes than no. A tie loses.

If you're the only player on the server, you get the job without a vote. You have to wait 80 seconds before starting another vote. The mayor is paid $85 each payday.

## Laws

A new city starts with four founding laws:

1. Violence is only legal in self-defence.
2. Keep out of homes and shops you weren't invited into.
3. Carrying a gun in public needs a licence.
4. Printing money and making drugs are crimes.

A server owner can replace these with their own. The game doesn't enforce laws by itself. The [police](police.md) and the players do.

| Command | What it does |
|---|---|
| `/addlaw <text>` | Adds a law, up to 90 characters |
| `/removelaw <number>` | Removes a law you added. Founding laws stay |
| `/resetlaws` | Goes back to the founding laws |
| `/placelaws` | Puts a board showing the laws in front of you |

The city can have 12 laws. You can also edit them on the **Laws** tab of the menu (++tab++).

You can have 2 law boards up. Press ++e++ on one to take it down. Some boards belong to the city and are always there. Laws stay when the mayor changes, but the boards you put up are removed when you leave office.

## Gun licences

A licence lets somebody carry a gun without the police taking it. Police officers and the captain get one with their job. The mayor doesn't.

- `/givelicense` while looking at somebody next to you, or `/givelicense <player>`.
- `/revokelicense <player>` takes one away, from anywhere.
- Players ask with `/requestlicense`, standing near whoever signs. You have 20 seconds to answer.

Who signs depends on who's working:

1. The mayor.
2. The police captain, if there's no mayor at their keyboard.
3. Any officer, if there's no mayor or captain.

A licence you were given is lost if you're arrested, change job or leave the server. Anyone can also start a vote to take one away with `/demotelicense <player> <reason>`.

## Lockdown

`/lockdown <reason>` sounds a siren across the city and tells everyone to get indoors. The reason is optional. Nothing forces people inside. It's up to the police to deal with anyone who stays out.

`/unlockdown` ends it. You then wait 120 seconds before starting another.

## Warrants

When an officer asks for a search warrant, you're asked to sign it. See [Police](police.md).

## Lottery

`/lottery <ticket price>` asks everyone else whether they want a ticket. The price is between $30 and $250. One ticket holder wins the whole pot.

At least two people have to buy a ticket, or everyone gets their money back. You can run one every 120 seconds, and you can't enter your own. More on [Money](money.md).

## Broadcast and agenda

`/broadcast <text>` shows your message to everyone in chat and across the screen.

`/agenda <text>` and `/addagenda <text>` set the City agenda, the to-do list that you and the police see.

## When there's no mayor

The police captain stands in.

| Power | Captain without a mayor |
|---|---|
| Laws and law boards | Yes |
| Lockdown | Yes |
| Broadcast | Yes |
| Signing warrants and licences | Yes |
| Lottery | No, only the mayor can |

## Losing the job

**If you die, you're out.** You go back to being a Resident and the whole city is told. Your law boards come down, and a lockdown you started ends. Your laws stay. This happens however you die. See [Downed](../activities/downed.md) for what happens before death on servers that use it.

## Demotion

Anyone can try to vote somebody out of their job with `/demote <player> <reason>`. It works on every job except Resident and Drifter.

- Everyone except the two of you votes for 20 seconds. A third player has to be online.
- If the vote passes, the target becomes a Resident and can't take that job again for 120 seconds.
- A demoted officer or captain is kept out of both police jobs.
- Changing job or leaving during the vote doesn't get you out of it.
