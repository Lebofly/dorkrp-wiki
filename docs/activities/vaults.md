---
icon: material/safe
description: Keep cash and guns in a safe, fit vault doors and crack other people's locks.
---

# Safes and vault doors

A safe keeps your cash and guns, and a vault door guards your doorway. The Vault Fitter sells and places them, and thieves crack them. All numbers here are the ones the game has by default.

## What you can get

| Item | Price | Cash | Guns | Most per player |
| --- | --- | --- | --- | --- |
| Home safe | $800 | $25,000 | 4 | 1 |
| Large safe | $3,500 | $150,000 | 12 | 1 |
| Vault door | $4,000 | | | 2 |

Buy safes from a Vault Fitter. When nobody does that job, the shop sells them. Vault doors only come from a fitter. A fitter may ask up to 2.5 times the price.

## Using a safe

1. Press ++e++ on your safe to open it.
2. On the **Inside** tab, put cash and guns in or take them out. Loose ammo goes in with its gun. Things that come with your job stay with you.
3. On the **Lock and guests** tab, let people in by name (up to 8), or set a combination of three numbers from 0 to 99 and tell them.

Three wrong guesses at a combination stop the dial for 30 seconds, and the owner gets a warning.

What's inside stays yours when you die, leave or restart. 5 minutes after you leave, your safe goes into storage with everything in it. Press ++tab++, open **Safes** and bring it back for free. It takes a minute after storing before you can.

An empty safe can be sold back for half price, or sold to another player with `/price`. Empty it first. A safe can't be picked up or broken, but a car can shove it.

## Vault doors

A vault door goes into a doorway of a property somebody owns. You and your co-owners can open it, and up to 8 guests you add on the Safes page. It shuts by itself after 12 seconds. There's a red handle on the inside, so nobody can be locked in.

It can't go out in the open, on stairs, in a shared hallway or on a shutter. If the property is sold, the old door comes back and you get half the price of the vault door. You can also take it out on the Safes page for the same.

## The Vault Fitter

| Vault Fitter | |
| --- | --- |
| Category | Citizens |
| Salary | :material-cash: $55 |
| Places | 2 |
| Starts with | Tape measure |

1. Take out the tape measure. It shows the item in green where it fits, red where it doesn't.
2. Press ++right-button++ to switch between home safe, large safe and vault door. Press ++r++ to turn a safe.
3. Press ++left-button++, pick a customer nearby and set a price.
4. The customer has 30 seconds to say yes. You keep what they pay over your cost.

A safe needs a level floor, room around it and can't block a door. A vault door needs a doorway your customer owns. You can fit your own things at cost. You can change the keys in the settings; these are the default ones.

## Cracking a lock

The cracking kit is illegal. It costs $1,800 from a [Black Market Dealer](black-market.md), or from the Crew Boss or Arms Trader on servers without one.

Point it at a safe or vault door from close up and press ++left-button++. A lock has wheels, and each has a right number. On both sides of it you hear a click.

1. Drag the dial slowly, or use the mouse wheel for one number at a time, or ++a++ and ++d++. Turn fast and you hear nothing.
2. Every click is marked on the paper strip. Go round again: real clicks come back in the same place, stray noises don't.
3. Set the dial in the middle of the two clicks.
4. Hold ++right-button++ or ++space++ to lean on the handle. Then the next wheel turns the other way.

| Lock | Wheels | Extra |
| --- | --- | --- |
| Home safe | 3 | |
| Large safe | 3 | Less room for error |
| Vault door | 4 | A faint pair of clicks that lies |
| [Bank vault](heist.md) | 5 | A lying pair, and least room |

Your hands shake more with time, mistakes and people around. Hold ++shift++ to hold your breath for a few seconds. Four slips and a second lock drops for 90 seconds, with an alarm. Getting hurt, walking off or pressing ++esc++ ends your try.

A cracked safe stands open to anyone for 45 seconds, and so does a vault door.

!!! tip "Cracking calmly"
    Work when nobody's around, go round twice before you lean, and save your breath for the last few numbers.

## What the police and owners can do

- The owner gets a message when somebody starts on their lock, and again when it opens.
- Police with a warrant for the owner open a safe or vault door by pressing ++e++ and waiting 6 seconds. They can't take money. They can take guns from a safe if the owner has no gun licence.
- Lockpicks, rams and keypad crackers don't work on either.

See [police](../play/police.md) and [property](../play/property.md).

## For server owners

There's nothing to place on any map. `/vaultremove` lets a superadmin take out the vault door they're looking at, and pays the owner back in full. Safe sizes, storage times, cracking difficulty, police time, the fitter's markup and whether safes are sold in the shop too are on the Addons page. Prices are in Server setup. See [addon settings](../reference/addon-settings.md).
