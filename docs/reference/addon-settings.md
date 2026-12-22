---
icon: lucide/sliders-horizontal
description: Every setting of the addons that come with DorkRP.
---

# Addon settings

What you can change about each addon that comes with the game: ++tab++, **Server setup**, **Addons**, and press the addon. See [Addons](../server/addons.md).

## Bank heist

[How it plays](../activities/heist.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Players needed** | 4 | 1 to 64 | Nobody can start on the vault with fewer players than this on the server. |
| **Officers needed** | 1 | 0 to 16 | How many police officers have to be on duty. |
| **Minutes between robberies** | 45 | 0 to 600 | After the vault was opened. |
| **Minutes after a failed try** | 10 | 0 to 600 | When the vault stayed shut. |
| **Money in the vault at first** | 5,000 | 0 to 1,000,000 | The bank's insured money. It never comes out of players' accounts. |
| **Money added every minute** | 120 | 0 to 100,000 | While nobody robs it. |
| **Most money in the vault** | 30,000 | 0 to 5,000,000 |  |
| **Bags** | 6 | 1 to 10 | The money is split over this many. |
| **Bags one person can carry** | 2 | 1 to 2 |  |
| **Minutes of drilling** | 3 | 0.1 to 30 | Without the time it's jammed. |
| **Seconds until the drill jams** | 40 | 0 to 600 | About every this many seconds somebody has to free it. 0 for never. |
| **Seconds before the alarm, when cracked** | 45 | 0 to 600 | Somebody who opens the vault without a drill gets this long before the alarm goes. |
| **Noises before the alarm** | 2 | 1 to 20 | Mistakes a cracker can make before the alarm hears them. |
| **Minutes the vault stays open** | 4 | 0.5 to 60 |  |
| **Minutes to get rid of a bag** | 15 | 1 to 120 | After this the dye in the bags goes off, and the money that's left is the bank's again. |
| **How much a bag slows you down** | 35 | 0 to 80 | Percent. A second bag adds half of that. |
| **The launderer's cut** | 30 | 0 to 95 | Percent he keeps. |
| **Seconds to launder a bag** | 45 | 1 to 600 |  |
| **Reward for a bag** | 12 | 0 to 100 | Percent of what's in it, for an officer, a guard or the banker who brings it back. |
| **Reward for stopping a robbery** | 800 | 0 to 100,000 | Shared by the officers, guards and bankers who are at the bank. For taking the drill off, or for shutting the vault: then as much of it as there's still money inside. |
| **The banker's share** | 0.4 | 0 to 5 | Percent of what's in the vault, on top of every wage, as long as nobody's robbing it. So a full vault is worth guarding. |

## Being downed

[How it plays](../activities/downed.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Seconds to bleed out** | 90 | 10 to 600 |  |
| **Seconds to bleed out without a medic** | 45 | 5 to 600 | When there's no medic who could come. One who's away from their computer doesn't count. |
| **Seconds to stop the bleeding** | 12 | 1 to 60 | Of holding the use key on somebody. Medics need half of it. |
| **Seconds to get somebody up** | 6 | 1 to 60 | With a medkit. Anyone who isn't a medic needs twice as long. |
| **Only medics get people up** | On |  | Off: anyone with a medkit can. |
| **Health after a medic** | 35 | 1 to 100 |  |
| **Seconds to come round alone** | 120 | 0 to 900 | Once the bleeding has stopped, they get up by themselves after this long. 0 is never. |
| **Health after coming round alone** | 15 | 1 to 100 |  |
| **Pay for a medic** | 150 | 0 to 5,000 | From the city, for getting somebody on their feet. |
| **Minutes before the same patient pays again** | 10 | 0 to 120 | Whoever the medic is. It keeps friends from taking turns. |
| **Health on the ground** | 40 | 1 to 200 | How much more it takes to finish somebody off. |
| **Walking speed while dragging** | 62 | 20 to 200 |  |
| **Bullets put people down** | On |  | Off: they kill at once. The same for the kinds below. |
| **Blows put people down** | On |  |  |
| **Falls put people down** | On |  |  |
| **Explosions put people down** | On |  |  |
| **Fire puts people down** | On |  |  |
| **Anything else puts people down** | On |  | Starving, lightning and such. |
| **Damage that kills at once** | 60 | 0 to 500 | This much more than they had left: a big explosion up close, or a fall from very high. 0 is never. |
| **Headshot that kills at once** | 60 | 0 to 500 | From a gun that does at least this much to a head, like a rifle with a scope. 0 is never. |

## Black market

[How it plays](../activities/black-market.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Seconds until a delivery** | 45 | 5 to 600 | From ordering something until it's at the drop. |
| **Minutes to fetch it** | 10 | 1 to 60 | After that the goods go back, and the dealer gets their money back. |
| **Things in a case** | 12 | 1 to 60 | How much a dealer can have at once, with what's on its way. |
| **Usual profit, percent** | 40 | 0 to 400 | What goods are priced at to start with, on top of what they cost. Dealers can ask anything they like. |
| **Pay for seizing goods** | 30 | 0 to 100 | The percentage of their price the police get, and of the money in the case. 0 pays nothing. |
| **Seconds to seize** | 3 | 0.5 to 30 | How long an officer needs for a case or a drop. |
| **Seizing makes the dealer wanted** | On |  |  |
| **Seconds before an unattended case can be robbed** | 15 | 0 to 120 |  |

## Casino

[How it plays](../activities/casino.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Slot machines are on** | On |  |  |
| **Slots: lowest bet** | 10 | 1 to 1,000,000 |  |
| **Slots: highest bet** | 500 | 1 to 1,000,000 | The best prize is 250 times this. |
| **Slots: what the house keeps** | 5 | 2 to 25 | Percent of every bet, in the long run. A lower number means all the prizes come up more often. |
| **Bank Job machines are on** | On |  |  |
| **Bank Job: lowest bet** | 10 | 1 to 1,000,000 |  |
| **Bank Job: highest bet** | 250 | 1 to 1,000,000 | The most one spin can bring is 500 times this. |
| **Bank Job: what the house keeps** | 5 | 2 to 25 | Percent of every bet, in the long run. |
| **Dragon Alley machines are on** | On |  |  |
| **Dragon Alley: lowest bet** | 10 | 1 to 1,000,000 |  |
| **Dragon Alley: highest bet** | 250 | 1 to 1,000,000 | The most one spin can bring is 500 times this. |
| **Dragon Alley: what the house keeps** | 5 | 2 to 25 | Percent of every bet, in the long run. |
| **Big wins in the chat: over this much money** | 2,000 | 0 to 1,000,000 | Everybody on the server reads who won more than this in one spin, when the machine is done showing it. 0 is never. |
| **Blackjack tables are open** | On |  |  |
| **Blackjack: lowest bet** | 50 | 1 to 1,000,000 |  |
| **Blackjack: highest bet** | 2,500 | 1 to 1,000,000 | The house keeps about 0.7 percent from somebody who always plays the best way, and a few percent from most people. |
| **Blackjack: dealer draws on a soft 17** | On |  | That's 17 with an ace that counts for 11. Good for the house: without it, it keeps about 0.2 percent less. |
| **Blackjack pays 6 to 5** | Off |  | Instead of 3 to 2. The house keeps about 1.3 percent more. |
| **Blackjack: seconds to bet** | 12 | 3 to 60 | From the first bet until the cards come. It's shorter when everybody at the table has bet. |
| **Blackjack: seconds to decide** | 15 | 5 to 60 | After that they stand. |
| **Roulette tables are open** | On |  |  |
| **Roulette: lowest bet** | 10 | 1 to 1,000,000 | On one place. The house keeps 2.7 percent of every bet in the long run, whatever it's on. |
| **Roulette: highest bet** | 1,000 | 1 to 1,000,000 | On one place. A single number pays 35 times this. |
| **Roulette: most on one spin** | 5,000 | 1 to 10,000,000 | All the bets of one player together. |
| **Roulette: seconds to bet** | 25 | 5 to 120 | From the first bet until the wheel turns. It's shorter when everybody who bet says they're ready. |
| **Seconds to keep a place** | 60 | 15 to 600 | Somebody who sits at a machine or a blackjack table and doesn't bet loses their place after this. At roulette only when the table is full. |
| **Croupiers behind the tables** | On |  |  |
| **Greeter behind the desk** | On |  | Says hello to whoever comes in. |
| **Greeter: daily money** | 100 | 0 to 1,000,000 | What everybody can get there to play with. It's new money, and nobody has to play with it. 0 for none. |
| **Greeter: hours until the next** | 24 | 1 to 168 | From when they got it last. |
| **Sounds of the hall** | On |  | The murmur of the casino for whoever's inside, and machines nobody plays on that call out now and then. |
| **How loud those are** | 70 | 0 to 100 | Percent. |
| **The casino can't be bought** | On |  | Nobody can buy the property with the name below. |
| **Name of that property** | Northgate Casino |  |  |

## Darts

[How it plays](../activities/darts.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Players can play for money** | On |  |  |
| **Lowest stake** | 10 | 1 to 1,000,000 | What each player puts in at least. Playing for nothing is always possible. |
| **Highest stake** | 5,000 | 1 to 1,000,000 | What each player puts in at most. The winner gets both stakes. |
| **Seconds for a turn** | 35 | 10 to 120 | Three darts have to be thrown in this time. Whatever is left of the turn after that is lost. |
| **Seconds a challenge stays up** | 120 | 15 to 600 | After this, a match that nobody took is taken down. |
| **Seconds to come back** | 20 | 5 to 120 | Somebody who goes down or is cuffed in a match loses it after this. Walking away loses it straight away. |

## Fishing

[How it plays](../activities/fishing.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Seconds until a bite** | 14 | 3 to 60 | On average, without bait. |
| **Fish prices** | 1 | 0 to 5 | 1 is normal, 2 pays double. |
| **Extra for fishers** | 20 | 0 to 200 | How many percent more the market pays someone with the fisher job. |
| **Extra for a clean catch** | 10 | 0 to 100 | How many percent more a fish is worth when the line never nearly snapped and never went slack. |
| **Only fishers can fish** | Off |  |  |
| **Room in the bag** | 12 | 1 to 50 | How many fish someone can carry before they have to sell. |
| **Tell everyone about legendary fish** | On |  |  |

## Go-karts

[How it plays](../activities/karts.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Price to enter** | 50 | 0 to 100,000 | Everybody in the race puts in this much, and the winner takes all of it. The first to sign up can change it. |
| **Highest price to enter** | 1,000 | 0 to 100,000 | The most the first to sign up can make a race cost. |
| **Laps** | 3 | 1 to 20 |  |
| **Most laps** | 10 | 1 to 20 | The most the first to sign up can choose. |
| **Drivers needed** | 2 | 1 to 8 | A race doesn't start with fewer than this. The first to sign up can change it. |
| **Seconds to join** | 60 | 5 to 180 | From when there are enough drivers until the karts go to the grid. Everybody is told in chat when it begins. |
| **Longest race, in minutes** | 6 | 1 to 30 | If nobody has finished by then, everybody gets their money back. |

## ID cards

[How it plays](../activities/id-card.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Issued by** | *empty* |  | Printed along the top of the card. Empty for the name of the server. |
| **Seconds until it asks again** | 30 | 0 to 600 | For somebody new who puts the card away without filling it in. 0 waits until they join again. |

## Mining

[How it plays](../activities/mining.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Ore and order prices** | 1 | 0.1 to 5 |  |
| **Seconds for a new vein** | 24 | 5 to 180 |  |
| **Pieces per vein** | 3 | 1 to 12 |  |
| **Starting bag size** | 8 | 4 to 40 |  |
| **Seconds per piece at drill level 1** | 90 | 30 to 600 | Levels 2 and 3 run at 1.5x and 2x speed. A full hopper stops production, even offline. |

## Pool

[How it plays](../activities/pool.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Allow wagers** | On |  | Let players put money on a game. Both pay the same, and the winner gets all of it. |
| **Smallest stake** | 10 | 1 to 1,000,000 |  |
| **Largest stake** | 10,000 | 1 to 10,000,000 |  |
| **Seconds for a shot** | 45 | 10 to 300 |  |
| **Seconds a challenge stays open** | 120 | 15 to 900 |  |
| **Aiming line** | 1 | 0 to 3 | How far it shows where the balls go. 0 is off, 1 is normal. |

## Vaults and safes

[How it plays](../activities/vaults.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Cash in a home safe** | 25,000 | 0 to 1,000,000 | The most it holds. |
| **Guns in a home safe** | 4 | 0 to 40 |  |
| **Cash in a large safe** | 150,000 | 0 to 10,000,000 |  |
| **Guns in a large safe** | 12 | 0 to 40 |  |
| **Minutes a safe stays** | 5 | 0 to 120 | How long it's still there for others to crack after its owner leaves. Then it goes into storage, with everything in it. |
| **Seconds before it's back** | 60 | 0 to 600 | How long a safe has to be in storage before its owner can have it brought back. So nobody makes it vanish from under a thief. |
| **Warn the owner** | On |  | The owner gets a message when somebody starts on their lock, and again when it's open. |
| **Getting through a lock** | 1 | 0.4 to 3 | How close to the right number a thief has to be. 1 is normal, 2 is twice as forgiving. |
| **Mistakes before it locks up** | 4 | 1 to 10 | How often a thief can be wrong before a second lock drops in place. |
| **Seconds it stays locked up** | 90 | 0 to 900 | After that many mistakes nobody can try that lock for a while. |
| **Seconds a cracked lock stays open** | 45 | 10 to 300 |  |
| **Seconds for the police** | 6 | 1 to 60 | An officer with a warrant for the owner opens a safe or a vault door in this time. |
| **Police can take guns** | On |  | From a safe they opened with a warrant, if its owner has no gun licence. |
| **Vault door shuts after** | 12 | 3 to 120 | Seconds. It waits for anyone standing in it. |
| **Most the fitter can ask** | 250 | 100 to 1,000 | A percentage of what the thing costs them. 250 is two and a half times the price. |
| **Money back** | 50 | 0 to 100 | The percentage of its price for an empty safe that's sold back, and for a vault door when its property is sold. |
| **Sell safes in the shop too** | Off |  | Also while a fitter is working. Without this, everyone buys from the fitter when there is one. |

## Weed growing

[How it plays](../activities/weed.md)

| Setting | Normally | Range | |
|---|---|---|---|
| **Minutes to grow** | 6 | 0.5 to 60 | For a middling kind with good light. Slow kinds take almost twice as long. |
| **Minutes between waterings** | 4 | 0.5 to 30 | How long a full pot takes to dry out. |
| **Seconds to dry** | 90 | 5 to 900 | How long weed hangs on the rack before it can be bagged. |
| **Weed prices** | 1 | 0 to 5 | 1 is normal, 2 pays double. |
| **Room to carry** | 40 | 4 to 200 | How many bunches, bags and rolls someone can have on them. |
| **Minutes before the buyer moves on** | 10 | 1 to 60 |  |
| **Plants before it smells** | 3 | 0 to 30 | From this many flowering plants close together, people can smell them through the walls. 0 turns smell off. |
| **Pay for seizing weed** | 30 | 0 to 100 | The percentage of its price the police get. 0 pays nothing. |
| **Seizing makes the grower wanted** | On |  |  |
| **Drop weed when you die** | On |  | Whoever gets there first can have it. |
