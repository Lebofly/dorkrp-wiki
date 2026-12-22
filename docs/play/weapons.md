---
icon: material/pistol
description: Every gun, tool and gadget you can carry, with prices, numbers and how to use them.
---

# Weapons and tools

Guns, ammo, armour, and the other things you hold in your hands. The numbers are the defaults, and server owners can change many of them. The full list is in the [weapons reference](../reference/weapons.md).

## Guns

| Gun | Damage | Clip | Shots a second | Reload | Ammo | Price |
|---|---|---|---|---|---|---|
| USP Pistol | 14 | 15 | 7.7 | 1.7 s | Pistol | $160 |
| M1911 | 26 | 7 | 4.5 | 1.8 s | Pistol | $215 |
| MP5 (automatic) | 14 | 30 | 11.8 | 2.1 s | SMG | $260 |
| Spaghelli M4 shotgun | 8 pellets of 9 | 7 | 1.7 | 0.55 s a shell | Shotgun | $210 |
| M4A1 (automatic) | 20 | 30 | 10.5 | 2.2 s | Rifle | $290 |
| M700 sniper rifle | 90 | 5 | 0.7 | 2.8 s | Rifle | $440 |

Anyone can buy the two pistols in the shop. The other guns are sold only to an Arms Trader, who sells them on.

A head shot does double damage. Arms and legs take three quarters. Running and jumping spread your shots, and crouching tightens them.

| Control | Does |
|---|---|
| ++left-button++ | Fire |
| ++right-button++ | Aim. You walk at about half speed. The M700 has a scope |
| ++r++ | Reload |
| ++g++ | Drop what you're holding |

These are the default keys, and you can change them.

## Ammo

Ammo belongs to you, not the gun. Both pistols share it, and so do the M4A1 and M700.

| Ammo | Rounds in a box | Price | Most you can carry |
|---|---|---|---|
| Pistol | 24 | $30 | 150 |
| SMG | 30 | $60 | 240 |
| Shotgun | 8 | $50 | 48 |
| Rifle | 30 | $80 | 240 |

A gun bought from the shop comes with a full clip and no spare rounds. The [Ammo by the box](skills.md) skill makes ammo cheaper.

## Armour

Armour takes 60% of each hit until it runs out. A **Kevlar vest** gives 50. Only an Arms Trader can order one (list price $250), and sets what customers pay. Press ++e++ on a vest to wear it. Officers and the captain spawn with 50. You lose armour when you're arrested.

## Buying, selling and dropping

Press ++g++ or type `/drop` to drop the weapon in your hand, rounds and all. Press ++e++ to pick one up. You can't drop your hands, fists, keys, phone, pocket or anything your job gave you. When you die you lose what you were carrying.

To sell a gun, drop it, look at it and type `/price <amount>`. The buyer presses ++e++. See [Shops](../build/shops.md).

An Arms Trader can also:

- Buy a **shipment**, a crate of ten of one gun. Press ++e++ to take one out.
- Set `/price` on a gun lab, which builds a USP Pistol for each customer. Each one costs at least $110.
- Use `/splitshipment` to split a crate, or `/makeshipment` to pack a dropped weapon back into one.

| Shipment of ten | Price |
|---|---|
| USP Pistol | $1,500 |
| M1911 | $2,000 |
| MP5 | $2,200 |
| Spaghelli M4 | $1,750 |
| M4A1 | $2,450 |
| M700 | $3,750 |

## Gun licences

Carrying a gun without a licence is against the founding laws, and a police search takes it. Ask for a licence with `/requestlicense`. See [Mayor](mayor.md).

## Batons, fists and police tools

| Tool | Who has it | What it does |
|---|---|---|
| Arrest baton | Police | Jails whoever you hit |
| Release baton | Police, crew boss | Frees an arrested player |
| Stun baton | Police, security guard | Left shoves, right shoves and does 10 damage |
| Handcuffs | Police | See [Police](police.md) |
| Battering ram | Police | Forces doors and vehicles, with a reason |
| Search kit | Police | Finds and takes illegal weapons |
| Fists | Everyone | 8 damage a punch, either mouse button |

With an arrest or release baton in hand, ++right-button++ switches to the other one.

## Medkit

Medics carry one. Hold ++left-button++ to heal somebody in front of you, 5 health at a time. ++right-button++ heals you, 2 at a time. The [First aid](skills.md) skill adds to both. A medkit can't help somebody who's [downed](../activities/downed.md).

## Lockpick and keypad cracker

These break into things. See [Crime](crime.md).

## Hands and pocket

Everyone has both.

**Hands** lift loose things up to 100 kg. Hold ++left-button++ to carry, turn the mouse wheel to move it nearer or further, and hold ++right-button++ to turn it.

**Pocket** holds 10 things. ++left-button++ puts away what you're looking at. ++right-button++ or ++r++ opens it, and ++shift+right-button++ takes out the last thing. `/pocket` works too. You drop everything in it when you die or are arrested.

The physgun is for building. See [Build](../build/index.md).

## Gadgets

Each is good for one use.

**Smoke bomb** ($200, up to 3). ++left-button++ throws it, ++right-button++ drops it at your feet. The cloud lasts about 20 seconds and blocks sight, not bullets. You can have 2 going at once.

**Grappling hook** ($500, up to 2). ++left-button++ fires it at a wall, roof or frozen prop up to 900 units away, and pulls you there. Press ++left-button++ again or ++space++ to let go. It won't hold on doors, windows or people. A shot that finds nothing costs nothing. A heavy load shortens the rope and slows you. It's illegal. On servers with a [black market](../activities/black-market.md) the dealer sells it, and otherwise a crew boss or Arms Trader can buy it.

The **phone bomb** is on the [Crime](crime.md) page.
