---
icon: material/shield-account
description: Ranks, immunity and powers, how to give ranks and how to make your own.
---

# Staff

A rank decides what a player may do on your server. You can use the built-in ranks or make your own.

## The built-in ranks

| Rank | Immunity | What it's for |
|---|---|---|
| User | 0 | Everyone |
| Moderator | 25 | Keeping order: kicks, mutes, reports |
| Admin | 50 | Bans, ranks and most server tools |
| Superadmin | 100 | Everything, including Server setup |

If you host from your own game, you're always superadmin. On a dedicated server, set the first one in the console (see [Running a server](index.md)).

## Immunity

Immunity is a number that decides who can act on whom. You can use a staff action on someone if your immunity is the same as theirs or higher. You can always act on yourself, and the host can act on anyone. So two admins can act on each other.

## Give someone a rank

```
/setrank <player or SteamID> <rank>
```

You need admin or higher. You can only give a rank that's no higher than your own, in level and in immunity, and you can't change someone who outranks you. Admins can rank players who are offline by SteamID.

You can also use the **Ranks** page of the admin menu (++k++), which lists who holds each rank.

Someone who loses a staff rank loses god mode, cloak and noclip.

## Make your own rank

Open **Server setup > Ranks** and press **New rank**.

| Field | What it does |
|---|---|
| Name | Up to 24 characters |
| Colour | Shown by the player's name |
| Counts as | A level: User, Moderator, Admin or Superadmin. The rank starts with everything that level may do. |
| Immunity | 0 to 99. A new rank starts at 10. |
| Also allowed, Not allowed | Switch single powers on or off |

The built-in ranks can't be deleted. Superadmin can't be changed. If you delete a rank that people hold, they count as User until it's back or they get another.

## Powers

A power is one thing a rank may do. The search box on the Ranks page finds them.

| Power | Level it comes with |
|---|---|
| Open the admin page | Moderator |
| See the log, bans and player map | Moderator |
| Handle reports, read staff chat | Moderator |
| Noclip | Moderator |
| Touch everyone's props | Moderator |
| Remove things from Glimpse (the phone's photo app) | Moderator |
| Remove everyone's things | Admin |
| Carry players with the physgun | Admin |
| Skip job limits and votes | Admin |
| Act on everyone at once | Admin |
| OOC chat when it's off | Admin |
| Rank people who left | Admin |

Every chat command, job that needs a rank and item that needs a rank is in the list too.

!!! info "Some things stay with superadmin"
    Changing settings, running console commands, changing map, restarting and resetting everyone's money need superadmin level. You can't give them to a rank on their own.

## Staff chat and lists

| Command | What it does |
|---|---|
| `/staff` | Lists the staff who are online |
| `/a <text>` | Staff chat. A player who isn't staff sends it to staff. |

For every command and the rank it needs, see [Commands](../reference/commands.md). For what staff do day to day, see [Moderation](moderation.md).
