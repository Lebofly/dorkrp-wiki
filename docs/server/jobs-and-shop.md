---
icon: material/briefcase
description: How to add and change jobs, groups, shop items, limits, laws and agendas.
---

# Jobs and the shop

You can change every job and shop item, and add your own, without any code. Everything here is in **Server setup** (++tab++), and takes effect when you press **Save**. See [Server setup](setup.md).

## How the lists work

The **Jobs**, **Groups**, **Shop** and **Ranks** pages share a layout: a list with a search box on the left, and the details on the right.

| Button | What it does |
|---|---|
| **New job** (or group, rank) | Adds one |
| **Copy** | Makes a copy of the one you picked |
| Arrows | Moves it up or down (not in the shop) |
| **Delete** | Removes one you added |
| **Reset** | Puts a built-in one back to how it was |
| **Switch off** | Hides a built-in one. Not for ranks or the starting job. |

## Jobs

See [Jobs](../reference/jobs.md) for the ones that come with the game.

### Basics

| Field | Range |
|---|---|
| Name | Up to 32 characters |
| Description | Up to 400 characters |
| Category | Up to 24 characters |
| Colour | Any |
| Pay each payday | $0 to $100,000 |

A payday comes every 160 seconds by default.

### Who can take it

| Field | What it does |
|---|---|
| Places | How many players can have the job at once. 0 means no limit. A number below 1 is a share of the players online: 0.2 is one in five. |
| Others vote on it | Players vote before someone gets it |
| Lowest rank | Keeps the job for a rank and up. You can list other ranks too. |
| Has to be this first | Another job you need before this one |
| Can be voted out | Players can vote to remove someone from it |

The starting job (Citizen) is always open, so it has none of these.

### What they get

| Field | What it does |
|---|---|
| Spawns with | Weapons on top of the starting kit, from the next spawn |
| Wears | An outfit, or the player's own clothes |
| Gun licence | Starts with one |
| Health | 1 to 1,000 |
| Armour | 0 to 500 |
| Size | 50% to 150% |

### What they can do

Tick the powers the job has.

| Power | What it gives |
|---|---|
| Police | Arrests, warrants and police doors |
| Police command | Places jail cells, and stands in for the mayor when there's none |
| Mayor | Laws, gun licences, lottery and lockdowns |
| Medic | Spawns with a medkit and can buy medic items |
| Cook | The cook's trade |
| Arms trader | Crates, long guns and gun labs |
| Takes contracts | Can be hired |
| Crew | Part of a crew |
| Crew leader | Writes the crew's agenda |
| Homeless | Can beg |
| Banker | Sets the bank's interest |

New pay applies at once. If you remove a job, anyone who has it goes back to the starting job when you save. You can have up to 300 jobs.

## Groups

A group ties jobs together, such as the police.

| Field | What it does |
|---|---|
| Name and colour | Up to 32 characters |
| Who is in it | Named jobs, or every job with a certain power |
| Can own doors | Set a door's group with the map door tool. Only members can open it. |
| Shares a chat | Members talk with `/g <text>` |
| Demoted together | Members are demoted as one |
| Has an agenda | A shared note on screen, written by the jobs you pick. The title is up to 32 characters. |

If you're in more than one group, name the group first: `/g police: meet at the bank`.

Switch a group off and its doors, chat and agenda stop working until it's back on.

## Shop

You can add weapons to the shop, one at a time or as a crate. Press **New weapon**, choose which, then pick the weapon. Only weapons that can be dropped are offered.

| New item | Usual price | Category | Amount |
|---|---|---|---|
| Single gun | $250 | Weapons | 1 |
| Crate | $2,000 | Shipments | 10 |

Every item, built-in or new, has these fields:

| Field | Range |
|---|---|
| Name | Up to 40 characters |
| Description | Up to 200 characters |
| Category | Up to 24 characters |
| Price | $0 to $10,000,000 |
| Most one player can own | 0 to 1,000. 0 means no limit. |
| How many you get | Crates (up to 50) and ammo only |
| Who can buy it | Named jobs or a power. Nothing picked means everyone. |
| Lowest rank | Keeps it for a rank and up |

Switch an item off and nobody can buy it. What's already out in the city stays.

You can also keep a weapon, item or job for staff or a higher rank from chat: `/restrict <id> <moderator, admin or superadmin>`, and `/unrestrict <id>`. Players without the rank lose the restricted item. See [Items](../reference/items.md) and [Weapons](../reference/weapons.md).

## Limits

The **Limits** page sets how many of each thing a player may have out, for each of Players, Moderator, Admin and Superadmin. -1 means no limit.

| Thing | Players | Moderator | Admin | Superadmin |
|---|---|---|---|---|
| Props | 40 | 60 | 150 | 300 |
| Joins between props | 40 | 60 | 150 | 300 |
| Lights | 4 | 6 | 15 | 30 |
| Keypads | 4 | 6 | 15 | 30 |
| Wheels | 4 | 6 | 12 | 24 |
| Thrusters | 4 | 6 | 12 | 24 |
| Hoverballs | 4 | 6 | 12 | 24 |
| Fading doors | 4 | 6 | 15 | 30 |
| Bought things | 5 | 10 | 40 | 80 |
| Wiring parts | 60 | 80 | 150 | 300 |
| Wires | 120 | 160 | 300 | 600 |
| Custom screens | 8 | 10 | 20 | 40 |

!!! note "Staff skip limits"
    Admins and superadmins skip build rules by default, limits included. Their columns only matter if you turn that off in [build rules](moderation.md).

One prop can also be limited. A door is about 100 units long and a player 72 tall.

| Prop limit | Usual value |
|---|---|
| Longest side | 200 units (0 means no limit) |
| Volume | 400 thousand cubic units (a fridge is about 110) |
| Weight | 1,000 kg |
| Smallest scale | 0.25 |
| Largest scale | 2.5 |
| Props start frozen | On |

## Laws and agendas

On **Laws and agendas**, add, change or remove the founding laws. You can write 10 of the city's 12, each up to 90 characters. The mayor can fill the rest and can't remove yours. Under **What agendas start as**, write what each group's agenda (up to 400 characters) says until someone changes it.
