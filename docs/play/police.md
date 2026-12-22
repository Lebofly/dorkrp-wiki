---
icon: material/police-badge
description: How to work as an officer or police captain, from naming a suspect to jailing them.
---

# Police

Officers and the police captain enforce the city's laws. You name suspects, search them, break into property with a reason, and lock people up. The numbers here are the defaults, and server owners can change them.

## Joining the force

| | Officer | Police captain |
|---|---|---|
| How to get it | Win a vote (`/votepolice`) | Be an officer first, then take the job |
| Places | 4 | 1 |
| Pay per payday | $65 | $75 |
| Gun | [USP Pistol](weapons.md) | [M1911](weapons.md) |
| Armour | 50 | 50 |
| Gun licence | Comes with the job | Comes with the job |

Both carry an arrest baton, a release baton, a stun baton, handcuffs, a battering ram and a search kit. You also run a little faster than civilians. See [Jobs](jobs.md) for how job votes and changes work.

The keys on this page are the defaults. You can change them.

## Catching somebody

1. Mark the suspect as wanted, so everyone knows who you're after.
2. Get close. Cuff them, or stun them if they won't stand still.
3. Hit them with the arrest baton. They go straight to a jail cell.

By default an officer can arrest anyone, wanted or not, including other police. The server can require a wanted level first. Nobody can be arrested or cuffed for 5 seconds after they spawn.

## Wanted

`/wanted <player> <reason>` tells the whole city who you're after and why. The suspect gets a "Wanted" label over their head. It lasts 120 seconds, and ends early if they're arrested or you call it off with `/unwanted <player>`.

You can also do this in the menu (++tab++), on the **Laws** tab under **Wanted and warrants**.

## Warrants

A search warrant lets you break into somebody's property. Ask with `/warrant <player> <reason>`.

- The mayor signs it. If there's no mayor at their keyboard, the captain does.
- It's granted at once if you're the mayor, if you're the one who'd sign, or if there's nobody to sign.
- Whoever signs has 40 seconds to answer.
- A warrant lasts only **30 seconds**, so be at the door before you ask.

`/unwarrant <player>` cancels one. The city, including the suspect, sees every warrant as it's granted.

## The battering ram

Point the ram at what you want open and press ++left-button++. A wanted person counts the same as one with a warrant.

| Target | What you need |
|---|---|
| Unlocked door | Nothing |
| Locked door somebody owns | A warrant for an owner or co-owner, or one of them wanted |
| Locked door belonging to a job | A warrant or wanted level on somebody who can use it |
| Locked or occupied vehicle | A warrant or wanted level on the owner or somebody inside |
| Fading door (a prop that opens) | A warrant or wanted level on its owner |
| Frozen prop | A warrant or wanted level on its owner. The ram knocks it loose |
| Property nobody owns | Nothing |

A rammed door swings open and can't be locked again for 5 seconds. A rammed vehicle throws out everyone inside. See [Property](property.md) for doors and ownership.

## Searching and confiscating

With the search kit:

- ++left-button++ lists the illegal things somebody is carrying as weapons.
- ++right-button++ takes them. It takes 5 to 8 seconds, so keep looking at them and stay still.
- ++r++ gives back what was taken. You can't return it once they've died or left.

A search finds:

- Guns, unless the person has a [gun licence](mayor.md) or the gun comes with their job
- Lockpicks, unless their job came with one
- Keypad crackers, phone bombs and unfired grappling hooks
- Other illegal items that server addons add

It doesn't look in their pocket, and it doesn't take money, ammo or smoke bombs.

You can also confiscate a vending machine or a shop till's machine: point the search kit at it and press ++right-button++. It takes 5 seconds and the machine is destroyed.

## Stun baton

| Button | What it does |
|---|---|
| ++left-button++ | Shoves somebody back and whites out their screen. No damage |
| ++right-button++ | A shorter shove with 10 damage. Also hits objects |

Either one knocks somebody out of a vehicle.

## Handcuffs

Press ++left-button++ on somebody to cuff them and ++right-button++ to take the cuffs off. It takes 1.5 seconds, or half that if they have their hands up, are kneeling or are asleep. If they get out of reach, or you move, it fails. You can only have your cuffs on one person at a time.

A cuffed person walks slowly and can't use weapons or tools, open doors, stay in a vehicle, buy things or change job. Cuffs aren't an arrest. They come off by themselves after 180 seconds.

**Leading somebody.** Press ++e++ or ++left-button++ on a cuffed person to take them by the shoulder, then walk them where you want. Do the same again to let go. You lose your grip if the two of you are pulled apart. Cuffs don't time out while you have hold of them.

## Jail

The arrest baton sends a suspect to a cell for 120 seconds. When the time is up they're freed and sent back to a spawn point.

Under arrest, a player:

- Loses their weapons, armour and spare ammo
- Drops what was in their pocket where they were caught
- Loses a gun licence that didn't come with their job
- Loses their wanted level, because they've been caught
- Misses payday, and can't buy things, change job or open doors
- Comes back to a cell if they die
- Still has to finish the sentence if they leave and come back

The release baton lets somebody out early.

The captain can set the cells. `/jailpos` makes the spot you're standing on the only cell, and `/addjailpos` adds another. Without any cell, nobody can be arrested.

## Emergency calls

Anyone can send `/911 <message>` (or `/cr`), or use the Emergency app on their [phone](phone.md). Every officer sees it in chat and gets a phone alert. Alarms on some property call you the same way.

## Agendas

The mayor and the captain write the **City agenda**, which all police and the mayor can read. Use `/agenda <text>` to replace it, `/addagenda <text>` to add a line, or the **Laws** tab.

## Rewards

Destroy somebody else's [money printer](money.md) and you're paid for it.

| Printer | Reward |
|---|---|
| Money printer | $950 |
| Office money printer | $2,375 |
| Industrial money printer | $4,750 |

!!! warning "Stand back"

    A printer explodes when you destroy it.

## If you're the suspect

- You see a sign on your screen while you're wanted. You can't use `/suicide` or change your name until it's over.
- Keep moving and stay out of reach. Cuffs and batons only work up close.
- Under arrest you lose your weapons, so leave the good ones somewhere safe first.
- A crew boss can free you with a release baton.
- [Skills](skills.md) can shorten sentences and get you out of cuffs sooner.

Police can also be voted out of the job. See [Mayor](mayor.md).
