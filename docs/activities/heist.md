---
icon: material/bank
description: Break into the bank's vault, carry out the bags and get the money cleaned.
---

# Bank heist

A crew opens the bank's vault, carries the bags out and hands them to a launderer, somebody who turns stolen money into money you can spend. The money belongs to the bank and is insured, so nobody's account loses anything. All numbers here are the ones the game has by default.

## Before you can start

- At least 4 players in the city and 1 police officer on duty.
- Police, government, Security Guards and Bankers can't rob the bank.
- You need a way in: a vault drill, or a cracking kit (see [vaults](vaults.md)).

The vault drill costs $1500 and is illegal. It's good for one vault, and you can carry 2. The [Black Market Dealer](black-market.md) sells it. On a server without that addon, the Crew Boss and Arms Trader do.

Your crew is whoever starts plus the people on their phone call. Others join by helping. Type `/heist` to see what's in the vault and whether it can be robbed.

## The robbery

1. With the drill out, press ++left-button++ on the vault door, or press ++e++. The alarm rings at once.
2. Drilling takes 3 minutes. The drill jams now and then: press ++e++ to free it and stay put while you do.
3. The vault door takes a few seconds to open and stays open for 4 minutes.
4. Pick up bags with ++e++. There are 6, and you can carry 2. Each one slows you down by 35%.
5. Get to the launderer. A banner tells your crew where they are.
6. Hand over bags with ++e++. Each takes 45 seconds to wash.

You can change the keys in the settings. ++g++ or `/drop` drops a bag. You also drop bags if you die, go down, get cuffed or arrested, fall asleep, change job or leave. Anyone who isn't protecting the bank can pick them up.

### The quiet way

A cracking kit can open the vault instead. It's the hardest lock in the city, with five wheels. After 2 noisy mistakes the alarm rings. If you get it open quietly, the alarm follows 45 seconds later.

## Money

| | |
| --- | --- |
| Vault starts with | $5,000 |
| Grows by | $120 a minute |
| Most it holds | $30,000 |
| Each bag | A sixth of what's in the vault |
| Launderer keeps | 30% |

You get your share even if you've left the launderer while they work. Only money that gets washed comes out of the vault, and it never drops below $5,000. After the vault has been opened it's 45 minutes before the next try. After a failed try with an alarm it's 10.

!!! warning "Don't wait"
    The dye packs go off 15 minutes after the vault opens, and unwashed money is lost. It's also lost if your whole crew is gone after the vault is shut.

## Stopping them

Protectors are police, Security Guards and Bankers.

- **Take the drill off** the door. It takes 5 seconds and ends the robbery. Protectors within about 40 m share $800.
- **Shut the vault** from outside, unless a robber is inside and able to act, or the doorway is blocked. The reward is $800 times the share of bags still inside. A robber can get out from inside.
- **Bring bags back.** Press ++e++ on a dropped bag that's been outside the vault to get 12% of it.
- **Search the launderer** (4 seconds) to get 12% of the money still unwashed. They move somewhere else.

The launderer won't count money while police are within about 11 m. When the alarm rings, anyone carrying a bag becomes wanted. Later, anyone a protector sees carrying a bag or drilling does too. A Banker also earns a little extra on their wage, a share of what's in the vault.

!!! tip "For robbers"
    Decide who carries before you start. Two bags make you very slow, so have somebody watch the way out and somebody watch the launderer for police.

## For server owners

Superadmins place things with the toolgun's **Setup** list:

| Tool | What it places |
| --- | --- |
| Bank vault | The vault, one per map. It can bring its own strongroom, or go in a doorway with a small room behind it |
| Launderer | A place the launderer may stand. Add several, away from the bank |
| Vault table, Vault shelves, Vault deposit boxes | Furniture for the room |

| Command | What it does |
| --- | --- |
| `/heistready` | Lets the bank be robbed again now |
| `/heistpot <amount>` | Sets what's in the vault |

Rp Downtown comes with its bank and launderer spots. On other maps, place a vault and at least one launderer. Player and officer minimums, times, amounts and shares are on the Addons page. See [addon settings](../reference/addon-settings.md).
