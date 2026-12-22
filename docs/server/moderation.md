---
icon: material/gavel
description: The admin menu, player actions, reports, bans, spectating, logs and building rules.
---

# Moderation

Staff keep order with the admin menu and chat commands. This page shows what they can do. Ranks are explained in [Staff](staff.md).

## The admin menu

Press ++k++, or open the menu with ++tab++ and pick **Admin**. You only see the pages your rank allows.

| Page | What it's for |
|---|---|
| Players | Everyone online, with actions on each |
| Map | Where players are, recent deaths and who kills most |
| Reports | Messages from players |
| Glimpse | Posts and comments from the phone's photo app |
| Bans | Who's banned, and banning someone who left |
| Log | What happened lately |
| Server | City actions, kept items, map, restart and console |
| Ranks | Who holds each rank |

## Player actions

Most commands take a player's name. `me` or `^` is you, `@` is the player you're looking at, and `*` is everyone (needs the power to act on everyone).

| Moderator commands | What they do |
|---|---|
| `/kick <player> [reason]` | Removes them from the server |
| `/mute`, `/gag` | Stops their text chat, or their voice |
| `/freeze` | Holds them still |
| `/adminjail <player> [time]`, `/unjail` | Puts them in a cage |
| `/jailtp` | Jails them where you're looking |
| `/slay`, `/slap`, `/ignite`, `/ragdoll` | Punishes them |
| `/strip <player> [weapon]` | Takes weapons |
| `/goto`, `/bring`, `/return`, `/tp` | Moves you or them |
| `/spectate [player]` | Watches them |
| `/cloak`, `/noclip` | Hides you, or lets you fly |
| `/admintell`, `/message` | Sends them a message |
| `/cleanup <player, left or all>` | Removes their props |
| `/freezeprops` | Freezes every loose prop |

Admins also get `/ban`, `/unban`, `/god`, `/hp`, `/armor`, `/giveweapon`, `/giveammo`, `/setjob`, `/arrest`, `/unarrest`, `/announce` and `/weather`. See [Commands](../reference/commands.md) for all of them.

### Times

Write a time as `30s`, `10m`, `2h`, `1d`, or with `w` for weeks and `y` for years. You can combine them.

- A plain number is seconds, except for `/ban` where it's minutes.
- For a ban, `0`, `perm` or `forever` means no end.
- Mute, gag, freeze and jail without a time work as a switch. Run the command again to undo it.

!!! note "Punishments and restarts"
    Mutes, gags, freezes and admin jail are forgotten when the server restarts. Bans are saved.

## Reports

A player starts a message with `@` to reach staff: `@someone is breaking my door`. Staff get a notice.

| Button | What it does |
|---|---|
| **Take it** | Shows others you're on it |
| Answer box | Sends your reply to their chat |
| **Close** | Ends it. It can be opened again. |

Beside each report you can act on the player who sent it, or on someone else. The last 100 closed reports are kept.

## Bans

```
/ban <player or SteamID> <time> [reason]
```

The banned player sees the reason and the time left. You can ban someone who isn't online by their SteamID64. You can't ban the host, or someone with higher immunity. Lift a ban on the **Bans** page or with `/unban`.

## Spectating

`/spectate` with no name lets you fly around. With a name, you watch that player. You can also press the eye button on the Players page.

| Key | What it does |
|---|---|
| ++left-button++ / ++right-button++ | Next or previous player |
| ++r++ | Switch between their eyes and a camera behind them |
| ++space++ | Free camera. Then ++space++ rises and ++ctrl++ sinks. |
| ++shift++ / ++alt++ | Fly faster or slower |
| ++e++ | Stop |

## The log

The **Log** page shows the latest events, and you can filter and search. Each day is also written to a text file in the `logs` folder. See [Files and backups](files.md). Private messages show in the log.

## Glimpse

On the **Glimpse** page, staff with the power can remove posts and comments, and mute the poster. Admins can remove everything a player posted with `/glimpseclear <player or SteamID>`.

## Prop protection

Players can only touch their own things. Staff with the right power can touch everyone's.

| Command | What it does |
|---|---|
| `/buddy [player]` | Lets a friend use your things |
| `/unbuddy` | Takes that back |
| `/shareprop <player or all>` | Shares the prop you're looking at |
| `/restricttool <player> <tool, physgun or all>` | Stops a player using a tool (moderator) |
| `/allowtool <player> <tool, physgun or all>` | Gives it back |

Arrested and jailed players can't touch props.

## Build rules

Superadmins set these in **Server setup > Build rules**.

| Tab | What you set |
|---|---|
| Tools | Each tool on, off (greyed out with a reason) or hidden, and for which ranks or jobs |
| Spawning | Who may spawn props, other models, entities, weapons, vehicles, NPCs and duplications |
| Props | Blocked models. Or switch on **Only props on this list** and name the allowed ones. |
| Limits | How much each rank may have out |
| Protection and staff | Protection options, and the rank that skips the rules (admin by default) |

By default, players can spawn props from the built-in list. The other spawn types are for admins, except other online models, which are hidden. Trees, gib pieces, first-person weapon models and citizen models are blocked.

To block the prop you're looking at, use `/blockprop`. It removes every copy. `/unblockprop <model>` allows it again.
