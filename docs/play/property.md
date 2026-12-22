---
icon: material/door
description: How to buy, lock, share and sell doors and property in DorkRP.
---

# Property

Buying a door gives you a home or shop that you can lock. It's where you keep machines, sell things and stay out of trouble.

Numbers here are the defaults. Server owners can change them.

## Buying

1. Look at a door with "For sale" on its sign.
2. Press ++b++, or type `/buydoor`.
3. Lock it with your keys.

The sign shows the price. Doors can have different prices, and one with no price of its own costs $30. Some doors are sold together as one property: you buy, name, share and sell them as one, but lock each door separately. You can own up to 20 doors.

A sign can also read "Owned by", a group's name or "Not for sale". You can't buy or sell while under arrest.

## Selling

Press ++b++ at your door and sell it, or type `/selldoor`. You get two thirds of what you paid. A door given to you for free refunds nothing.

`/unownalldoors` sells all your doors and vehicles at once. The "Sell everything" button in the menu asks you to click twice.

Your doors are released when you leave the server.

## Locks and keys

Hold your keys and look at a door:

- ++left-button++ locks it.
- ++right-button++ unlocks it.
- ++e++ opens or closes it. A locked door rattles.
- Without a key for it, clicking knocks.

`/lock` and `/unlock` do the same. The Doors menu can lock every door of the property that's near you. Locking an open door pulls it shut, though it won't close on someone. Garage shutters roll up.

Arrested and cuffed people can't open doors.

## Titles

`/title <name>` puts your own words on the sign, up to 40 characters. Only the owner can do this.

## Co-owners

The owner can give others a key:

- `/addowner <player>` or `/ao <player>`
- `/removeowner <player>` or `/ro <player>`
- The "Who else has a key" list in the Doors menu

Co-owners can lock and unlock but can't sell. To give a key back, type `/toggleown` at the door or choose "Give back your key".

## Group doors

Some doors belong to a group, such as the police or city staff. Everyone in the group has a key and nobody can buy them.

## When people force their way in

A lockpick opens a locked door, and the police have a battering ram. A forced door can't be locked again for 5 seconds. Police may need a warrant for your place. See [police](police.md) and [crime](crime.md).

## Keypads

A keypad is a wall panel you build that opens fading doors, which are props that vanish for a moment, when someone enters the right code. The code is up to 6 digits, and you as owner open it just by pressing ++e++.

After several wrong codes it stops answering for a while. A keypad cracker, which is illegal, can get past one. See [tools](../build/tools.md) and [wiring](../build/wiring.md).

## Vehicles

Vehicles use the same keys, owners and resale as doors. See [life in the city](world.md#vehicles).
