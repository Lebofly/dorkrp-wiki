---
icon: material/briefcase
description: Every job in DorkRP, how to do each well, and how votes, limits, switching and demotion work.
---

# Jobs

Your job decides your wage, what you carry, what you can buy and which commands you can use. Press ++m++ to choose one.

Numbers here are the defaults. Server owners can change jobs, add their own and lock some behind a staff rank. The full list is in the [job reference](../reference/jobs.md).

## Picking a job

The jobs menu shows each job's pay, how many places are left, whether it needs a vote and whether it comes with a gun licence. You can search, filter and show only the jobs you can take now.

You can also type `/job <job>`. There's a wait of 10 seconds between job changes, and you can't change while arrested, cuffed or downed. When you change, you get the new job's gear. Machines and vehicles that your new job can't buy are removed.

## Citizens

| Job | Pay | Places | What it's for |
| --- | --- | --- | --- |
| Resident | $45 | Any | The starting job |
| Medic | $45 | 3 | Healing with a medkit |
| Street Chef | $45 | 2 | Buying and selling food, running a microwave |
| Security Guard | $54 | 3 | Guarding for hire, with a stun baton |
| Arms Trader | $45 | 2 | Selling guns, shipments, vests and a gun lab |
| Drifter | $0 | 5 | Begging |
| Card Dealer | $45 | 2 | Selling [cards](cards.md) |
| Fisher | $35 | 4 | [Fishing](../activities/fishing.md) |
| Miner | $35 | 6 | [Mining](../activities/mining.md) |
| Vault Fitter | $55 | 2 | Fitting [safes and vaults](../activities/vaults.md) |

**Medic.** ++left-button++ heals the person in front of you and ++right-button++ heals yourself. Charge a fee if you like. With the [Being downed](../activities/downed.md) add-on, only medics can get people back up by default, and the city pays for it.

**Street Chef.** Put a microwave in a shop and sell hot meals, or sell food at your own price. See [food and selling](money.md#selling-food).

**Security Guard.** Agree a wage with a client before you start. You can stun people but only the police arrest them.

**Arms Trader.** Buy in shipments and sell for more. See [weapons](weapons.md) and [shops](../build/shops.md).

**Drifter.** `/beg` puts up a sign, with your own words if you add them. Moving away takes it down. Others give you money with `/spare`.

**Card Dealer.** You buy booster packs for less than the card seller asks, loose or by the box. Sell them by hand, from a box on a counter or from a vending machine. This needs cards switched on.

**Fisher.** You start with a rod, have better luck and get a better price at the fish market.

**Miner.** You get a pickaxe and find rich spots easier to hit. Anyone else can mine after buying a pickaxe.

**Vault Fitter.** You measure up and place safes and vault doors for people. Charge what you like and keep the difference.

## City

| Job | Pay | Places | Vote | What it's for |
| --- | --- | --- | --- | --- |
| Officer | $65 | 4 | Yes | Enforcing the law |
| Police Captain | $75 | 1 | No | Leading the police. Be an Officer first |
| Mayor | $85 | 1 | Yes | Running the city |
| Banker | $54 | 1 | Yes | Running the bank and setting interest with `/rate` |

**Officer.** You carry a pistol, batons, handcuffs, a battering ram and a search kit, with 50 armour and a gun licence. See [police](police.md).

**Police Captain.** Police gear with a heavier pistol. You set warrants, the jail position and the city agenda, and can broadcast when there's no mayor.

**Mayor.** You write laws and run the city. If you die, your term ends and you become a Resident. See [mayor](mayor.md).

**Banker.** See [the bank](bank.md).

## Underworld

| Job | Pay | Places | What it's for |
| --- | --- | --- | --- |
| Crew Member | $45 | 3 | Crime, with a lockpick |
| Crew Boss | $60 | 1 | Leading the crew, buying a drug lab |
| Contract Killer | $45 | 2 | Being paid to take people out |
| Black Market Dealer | $45 | 2 | Selling illegal goods |
| Grower | $40 | 4 | [Growing weed](../activities/weed.md) |

**Crew.** The boss sets the crew agenda. See [crime](crime.md).

**Contract Killer.** Set your fee with `/hitprice`. A customer uses `/requesthit`. You're paid when it's done, and get nothing if you die or are caught first.

**Black Market Dealer.** Show customers your sample case, order their goods, collect them from a drop and meet in a quiet place. You set the prices. The case is illegal to carry. See [black market](../activities/black-market.md).

**Grower.** You start with a watering can and a free growing kit. A big grow can be smelled by the police.

Fisher, Miner, Vault Fitter, Black Market Dealer and Grower come from add-ons, so a server might not have them.

## Votes

For a job that needs a vote, `/vote <job>` asks everyone else. Answer with ++y++ or ++n++. The vote runs for 20 seconds and passes with more yes than no. You wait 80 seconds before starting another. If you're alone on the server, there's no vote.

## Limits and custom titles

A full job says "is full" until someone leaves it. Some jobs need a staff rank.

`/jobtitle <title>` gives your job your own title, such as "Baker" for a Street Chef. It's 3 to 25 characters, can't be the name of another real job, and clears when you change job. `/job <title>` does the same when the words aren't a job's name. Servers can turn this off.

## Switching places

`/switchjob <player>` asks someone close to you to swap jobs. They have 30 seconds to accept. Place limits and votes don't apply, but other requirements do, such as having been an Officer.

## Demotion

`/demote <player> <reason>` starts a vote to remove someone from their job. At least one other person has to be able to vote, and neither you nor the target votes. If it passes, the target becomes a Resident and can't take that job again for 2 minutes.

Officers and the captain are demoted together, so losing one bans you from both. Leaving the job while the vote runs doesn't get you out of it. Residents and Drifters can't be demoted.

!!! note "Being away"
    If you're idle for 10 minutes, you lose your job. Type `/afk` before you step away to keep it. You're marked away after 5 minutes and aren't paid while away.

## Groups

| Group | Members | They share |
| --- | --- | --- |
| Police | Officer, Police Captain | Group chat is off. Demoted together |
| City staff | Officer, Police Captain, Mayor | Group chat, agenda, group doors |
| Crew | Crew Member, Crew Boss | Group chat and agenda |

The police also have their own [group doors](property.md#group-doors). Group chat is `/g`. See [chat](chat.md).
