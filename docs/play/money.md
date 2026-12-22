---
icon: material/cash
description: Wages, money printers, labs, selling, cheques, the lottery, taxes and the ways to earn in DorkRP.
---

# Money

You need money for doors, gear, food and machines. You earn it from your job, from other players and from risky schemes.

Numbers here are the defaults. Server owners can change them.

![Money printers](../images/printers.jpg){ loading=lazy }

## Wages

Payday comes every 160 seconds and pays your [job's](jobs.md) wage. You miss it while you're arrested or away. A job that pays nothing pays nothing.

Money you carry is your wallet. The [bank](bank.md) keeps money for you and pays interest.

## Money printers

A printer makes a pile of cash beside it every so often. It's against the law, so keep it somewhere locked.

| Printer | Price | You can own | Prints each time | Health | Police reward for destroying it |
| --- | --- | --- | --- | --- | --- |
| Money Printer | $1,000 | 2 | $250 | 100 | $950 |
| Office Money Printer | $3,500 | 2 | $625 | 140 | $2,375 |
| Industrial Money Printer | $9,000 | 1 | $875 | 180 | $4,750 |

Printing takes a random time, from under two minutes to about six, so roughly four minutes on average. Buy them in the shop with ++n++.

- A cash pile left on the floor disappears after 10 minutes. Collect it.
- A printer can overheat after printing, or once when it's badly damaged. It smokes for about 12 seconds. Press ++e++ on it to cool it. Anyone can.
- If nobody cools it, it catches fire, burns people close by and then explodes. Once it's on fire it's too late.
- Anyone can carry off a printer with their hands.
- A police officer who destroys someone else's printer gets the reward above.

The Cool machines [skill](skills.md) helps with overheating. In a "No printers" [zone](world.md#zones) you can't buy one, and any printer there is removed with half its price back.

## Labs and microwaves

Press ++e++ on a machine to make something. The owner pays the cost of making it. Anyone else pays the price the owner set, and the owner keeps the difference. The machine only works while its owner is around.

| Machine | Who can buy | Price | Makes | Cost to make | Starting price |
| --- | --- | --- | --- | --- | --- |
| Microwave | Street Chef | $400 | Hot meal: 100 food and 5 health | $20 | $35 |
| Gun Lab | Arms Trader | $500 | A pistol | $110 | $160 |
| Drug Lab | Crew, Crew Boss | $400 | Haze | $25 | $100 |

Set your price with `/price <amount>` while looking at the machine. You can't set it below the cost. Only the owner can run a drug lab, and each jar is then sold at its price. A customer can have two uneaten hot meals from a microwave at once.

Haze gives extra health that drains away over 45 seconds, cuts damage from other players by 30% and makes things look strange.

## Selling

### Put a price on your things

Look at something you own and type `/price <amount>`. Others press ++e++ to buy it, and it becomes theirs. `/price 0` takes it off sale. A new price has to stand for 2 seconds before anyone can pay it. You can't sell cash, cheques, tip jars or most wiring parts. For unattended shops, see [shops](../build/shops.md).

Arms Traders can sell guns and crates this way. See [weapons](weapons.md).

### Selling food

The Street Chef buys food from the shop at list price, puts a higher `/price` on it and sells it to hungry people. The food list is on [life in the city](world.md#food).

### Tip jar

A tip jar is free and you can have two. People press ++e++ to tip $10, or look at it and type `/tip <amount>`. The money goes straight to you, and the jar shows the total and the last five givers. Buy it under Machines in the shop.

## Passing money around

| Command | Does |
| --- | --- |
| `/give <amount>` | Hands money to the person you're looking at |
| `/dropmoney <amount>` | Drops a cash pile anyone can take |
| `/cheque <player> <amount>` | Writes a cheque only that player can cash |
| `/spare <amount>` | Gives to a begging Drifter nearby, $5 if you give no amount |

Dropped piles merge together and disappear after 10 minutes. You can have five cheques open at once. You can tear up your own to get the money back, and one nobody cashes in 10 minutes returns to you.

## Lottery

The Mayor starts one with `/lottery <price>`, from $30 to $250 a ticket. Everyone else who can afford it is asked to join with ++y++ or ++n++. It needs at least two entrants, otherwise everyone is refunded. The winner takes the whole pot. There's a 2 minute wait between lotteries.

## Taxes and losses

Both taxes are off by default.

- **Property tax:** $10 for each door every payday. Servers can include vehicles. If you can't pay, your property is sold.
- **Wallet tax:** every 10 minutes, 1% to 5% of cash above $1,000. The highest rate applies from $5,000.

Dying doesn't cost you money by default. Servers can switch on dropping your cash, or a death fee.

!!! warning "Leaving the server"
    Your doors are released as soon as you leave. Your other built and bought things are removed after about a minute unless you come back. Cash piles and cheques stay.

## Lawful and unlawful ways to earn

| Lawful | Against the law |
| --- | --- |
| Your wage | [Money printers](#money-printers) |
| Selling food, guns or cards | Selling Haze and [weed](../activities/weed.md) |
| Healing and reviving | [Robbing the bank](../activities/heist.md) |
| Guarding for a fee | [Black market](../activities/black-market.md) trade |
| [Fishing](../activities/fishing.md) and [mining](../activities/mining.md) | Breaking into homes and [crime](crime.md) |
| [Shares](stocks.md), [bank interest](bank.md) and the [casino](../activities/casino.md) | Contract killing |

The founding laws say printing money and making drugs are crimes. The [mayor](mayor.md) can add laws, so check the Laws page.
