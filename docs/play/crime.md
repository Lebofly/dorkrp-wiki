---
icon: material/lock-open
description: Breaking in, running a crew, contract killing, phone bombs and staying out of jail.
---

# Crime

There's money in breaking the law, as long as the [police](police.md) don't catch you. This page covers the tools and the jobs built for it. The numbers and keys are the defaults. Server owners can change the numbers, and you can change your keys.

## What's illegal

The city's founding [laws](mayor.md) say violence is only for self-defence, you keep out of places you weren't invited into, carrying a gun needs a licence, and printing money and making drugs are crimes. The mayor can add more. Check the law boards.

The police can also take these from you with a search:

| Item | When it's legal to carry |
|---|---|
| Guns | With a gun licence, or when your job gives you the gun |
| Lockpick | When your job gives you one |
| Keypad cracker | Never |
| Phone bomb | Never |
| Grappling hook | Never |

See [Weapons](weapons.md) for how searches and licences affect what you carry.

## Lockpicks

Crew members, crew bosses and contract killers start with a lockpick.

1. Stand close to a locked door, vehicle or fading door (a prop that opens).
2. Press ++left-button++.
3. Keep looking at it and stay still for 10 to 25 seconds.

Picking a lock clicks loud enough to give you away. A picked door can't be locked again for 5 seconds. A picked fading door stays open for 8 seconds.

## Keypad crackers

A cracker opens a keypad. Point it at one up close, press ++left-button++, and wait 12 to 20 seconds while it tries codes. The keypad opens for 8 seconds. It beeps as it works.

No job starts with one. On servers running the [black market](../activities/black-market.md), a dealer sells them.

!!! tip "Skills help both ways"

    [Skills](skills.md) can make you faster and quieter. The owner's Good locks skill makes their locks and keypads slower to break.

## Raids

A raid is getting into somebody's base for what's inside.

- Open the way with a lockpick or cracker. A [phone bomb](#phone-bombs) on a door blows it open.
- [Money printers](money.md) drop their cash beside them, and drug labs cook something worth taking.
- [Smoke bombs](weapons.md) cover the way out.
- Police raid too, with a warrant and a battering ram.

For bigger targets, see [Heists](../activities/heist.md) and [Vaults](../activities/vaults.md).

## The crew

| | Crew member | Crew boss |
|---|---|---|
| Places | 3 | 1 |
| Pay per payday | $45 | $60 |
| Tools | Lockpick | Lockpick, release baton |

Neither job needs a vote. Both can buy a drug lab. The boss writes the **Crew agenda** with `/agenda` and `/addagenda`, so everyone knows the plan. The release baton gets an arrested friend out of jail: stand by them and press ++left-button++.

See [Jobs](jobs.md) and [Chat](chat.md) for talking to each other.

## Contracts

### Hiring a killer

1. Stand next to a contract killer, look at them and press ++e++.
2. Pick who you want dead and send the offer. `/requesthit <target>` does the same.
3. The killer has 20 seconds to accept. You pay only if they do.

If the contract fails, you get your money back, even if you've left the server since. You can buy one contract every 240 seconds, and a target can't be hit again for 120 seconds after a finished job.

The contract is complete only if the killer kills the target. It fails if:

- The target dies some other way, or leaves
- The killer dies, is arrested, quits the job, leaves or backs out

If the killer is arrested, the police are told who hired them.

### Taking contracts

Become a **Contract Killer** (2 places, $45 a payday, comes with a lockpick).

- Set your fee with `/hitprice <amount>`, from $200 to $50,000. It starts at $200.
- Accept or turn down each offer. You can do one job at a time.
- Your target's name is in the menu (++tab++), under **Contracts** in your own column on the right.
- You're paid when the target dies by your hand.
- `/cancelhit` backs out and refunds the client.

When you finish a job, the city hears that the target was killed for money, but not by whom.

## Phone bombs

A phone bomb is an explosive with a phone taped to it. It costs $750, and you can have 2 stuck around the city at once. On servers with a black market, only the dealer sells them.

1. Hold the bomb and press ++right-button++ to pair it with your [phone](phone.md). Note its number.
2. Press ++left-button++ to stick it to a wall, floor, door, prop, vehicle or person.
3. Get clear and call the number. It rings for 3 seconds, then explodes.

Hanging up while it rings calls it off. Whatever it's stuck to takes the full blast of 180 damage, and people nearby take less. It forces open a door and wrecks a vehicle.

**Defending against one.** Press ++e++ on a bomb to pull it off, or shoot it, before it rings. If you hear ringing, run. The owner's buddies and party members can pair with it too.

## Staying out of jail

- A search finds what you carry, so only carry what you need. Ask for a licence if you want a gun.
- Don't let officers get close. Cuffs and batons have short reach.
- Cuffs take a moment to go on. Move away while they try.
- A wanted level lasts 120 seconds. Lie low until it's gone.
- Officers need a warrant or a wanted level to force your locked doors. Lock them.
- Good behaviour and Slippery wrists, in [Skills](skills.md), cut your sentence and your time in cuffs.

What happens in jail is on the [Police](police.md) page.
