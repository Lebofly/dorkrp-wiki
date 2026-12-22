---
icon: lucide/settings-2
description: Every setting of a DorkRP server, with what it normally is.
---

# Server settings

All 144 settings of the game itself. Change them in the game: ++tab++, **Server setup**, **Settings**. Nothing changes until you press **Save**, and most work at once after that. See [Server setup](../server/setup.md).

The name in `code` is what the setting is called in saved profiles, and in addons, as `RpConfig.Name`. A distance in units is in s&box units: 39 of them are a metre.

How many props and other things people can build is on the **Limits** page, and not in this list.

## Money

| Setting | Normally | |
|---|---|---|
| **Starting money**<br><code>StartingMoney</code> | $500 | What a new player begins with. |
| **Basic pay**<br><code>NormalSalary</code> | $45 | For anyone whose job doesn't set its own. |
| **Time between paydays**<br><code>PayDelay</code> | 160 seconds |  |
| **Cost of dying**<br><code>DeathFee</code> | $30 | Taken from the wallet on death. |
| **Drop the wallet on death**<br><code>DropMoneyOnDeath</code> | Off | Cash lands on the floor for anyone to take. |
| **Cash on the ground lasts**<br><code>MoneyRemoveTime</code> | 600 seconds | Dropped money and cheques are cleared after this. |
| **Money piles per player**<br><code>MaxMoneyPiles</code> | 20 | The oldest goes when there's one too many. |
| **Cheques per player**<br><code>MaxCheques</code> | 5 |  |
| **Tax wallets**<br><code>WalletTax</code> | Off | Takes a share of everyone's cash now and then. |
| **Time between taxes**<br><code>WalletTaxTime</code> | 600 seconds |  |
| **Lowest tax rate**<br><code>WalletTaxMin</code> | 1% | What someone with little cash pays. |
| **Highest tax rate**<br><code>WalletTaxMax</code> | 5% | What someone rich pays. |

## Bank

| Setting | Normally | |
|---|---|---|
| **Interest**<br><code>BankRate</code> | 1% | Paid on what's in an account. A banker sets their own while they have the job. |
| **Highest interest**<br><code>BankRateMax</code> | 6% | As far as a banker can go. Never more than 6%. |
| **Time between interest payments**<br><code>BankInterestMinutes</code> | 15 minutes | Only people who are here and not away are paid. |
| **Most interest at once**<br><code>BankInterestLimit</code> | $1,000 | However much someone has in the bank. 0 for no limit. |

## Stocks

| Setting | Normally | |
|---|---|---|
| **Players can buy shares**<br><code>StockTrading</code> | On | With Stocks on their phone, from the bank, and bet on prices dropping. Off still lets them sell what they have. |
| **Fee on each trade**<br><code>StockFee</code> | 0.5% | For buying and for selling. |
| **Most money in shares**<br><code>StockLimit</code> | $50,000 | What one player can put in altogether, bets included. 0 for no limit. |
| **Time between rushes**<br><code>StockRushHours</code> | 6 hours | On average. 0 for never. |

## Skills

| Setting | Normally | |
|---|---|---|
| **Players can learn skills**<br><code>Skills</code> | On | Small perks they pay for once and keep, in the Tab menu. Off stops them working, but nobody loses what they have. |
| **Price of skills**<br><code>SkillPrices</code> | 100% | Of what they normally cost. 200 makes them twice as dear, and 0 free. |

## Cards

| Setting | Normally | |
|---|---|---|
| **Players can collect cards**<br><code>Cards</code> | On | They buy packs from the card seller with money from the game. Off stops buying, opening and trading, but nobody loses what they have. |
| **Price of a pack**<br><code>CardPackPrice</code> | $350 | Five cards. What extras are worth goes along with it. |
| **Time between free packs**<br><code>CardFreeHours</code> | 24 hours | Everyone can get one for nothing at the card seller, and then has to wait this long for the next. 0 for no free packs. |
| **Packs with an Urban Legend**<br><code>CardLegendChance</code> | 2% | As their last card. Players see these odds before they buy. |
| **Packs with a Citywide card**<br><code>CardCitywideChance</code> | 8% | The packs that are left over have a District card. |
| **Chance of a foil card**<br><code>CardFoilChance</code> | 2% | For each card by itself. |
| **Pay for extras**<br><code>CardTradeInPercent</code> | 100% | Of what they normally bring in: from 2% of the price of a pack up to 60% for a foil Urban Legend. 0 stops the seller taking cards. |
| **What card dealers pay for a pack**<br><code>CardDealerPercent</code> | 80% | Of its price at the card seller. They sell it for what they like. It never goes below what the best pack brings in as extras, which is 80% unless you lowered the pay for extras. |

## Money printers

| Setting | Normally | |
|---|---|---|
| **Money per print**<br><code>PrintAmount</code> | $250 | What a basic printer makes each time. An office one makes 2.5 times this, an industrial one 3.5 times. |
| **Shortest time between prints**<br><code>PrintTimeMin</code> | 100 seconds |  |
| **Longest time between prints**<br><code>PrintTimeMax</code> | 350 seconds |  |
| **Printers can catch fire**<br><code>PrinterOverheat</code> | On |  |
| **Odds of a fire**<br><code>PrinterOverheatChance</code> | 22 | One in this many prints. |
| **Police reward**<br><code>PrinterReward</code> | $950 | For an officer who destroys a basic printer. More for better ones, the same way. |

## Property

| Setting | Normally | |
|---|---|---|
| **Price of a door**<br><code>DoorCost</code> | $30 | A property costs this for each of its doors, unless the door has its own price. |
| **Doors per player**<br><code>MaxDoors</code> | 20 |  |
| **Tax property**<br><code>PropertyTax</code> | Off | Owners pay for their doors each payday. |
| **Police need a warrant**<br><code>DoorWarrants</code> | On | Off lets them force any door. |

## Vehicles

| Setting | Normally | |
|---|---|---|
| **Vehicles can be owned**<br><code>VehicleOwning</code> | On | Off leaves every vehicle open to anyone. |
| **Vehicles per player**<br><code>MaxVehicles</code> | 5 |  |
| **Lock on buying**<br><code>VehicleAutoLock</code> | Off | A vehicle is locked as soon as someone buys it. |
| **Tax vehicles**<br><code>PropertyTaxVehicles</code> | Off | Owners pay for them along with their doors. Needs property tax. |

## Jobs

| Setting | Normally | |
|---|---|---|
| **Wait between job changes**<br><code>ChangeJobTime</code> | 10 seconds |  |
| **Ban after a demotion**<br><code>DemoteTime</code> | 120 seconds | How long before they can take that job again. |
| **Respawn on a job change**<br><code>RespawnOnJobChange</code> | Off | Off changes their clothes and kit where they stand. |
| **Jobs have outfits**<br><code>JobOutfits</code> | On | Off lets everyone wear their own clothes, prisoners too. |
| **Players choose their name**<br><code>AllowRpNames</code> | On |  |
| **Players write their own job title**<br><code>AllowCustomJobTitles</code> | On |  |
| **Staff can take a full job**<br><code>AdminBypassJobLimits</code> | On |  |
| **Remove job items on a change**<br><code>RemoveClassItems</code> | On | Things only their old job could buy disappear. |

## Police

| Setting | Normally | |
|---|---|---|
| **Jail time**<br><code>JailTime</code> | 120 seconds |  |
| **Wanted lasts**<br><code>WantedTime</code> | 120 seconds |  |
| **Warrant lasts**<br><code>WarrantTime</code> | 30 seconds |  |
| **Wait between lockdowns**<br><code>LockdownDelay</code> | 120 seconds |  |
| **Time to handcuff someone**<br><code>CuffTime</code> | 1.5 seconds | Half as long when they have their hands up or are kneeling. |
| **Handcuffs come off after**<br><code>CuffedTime</code> | 180 seconds | 0 leaves them on until an officer takes them off. |
| **Only wanted people can be arrested**<br><code>NeedWantedForArrest</code> | Off |  |
| **Police can arrest police**<br><code>PoliceCanArrestPolice</code> | On |  |
| **Arrested people go straight to a cell**<br><code>TeleportToJail</code> | On | Off leaves the walk to the officer. |
| **Released people leave the jail**<br><code>TeleportFromJail</code> | On | Off lets them out where they stand. |
| **Dying doesn't end a sentence**<br><code>RespawnInJail</code> | On |  |
| **The ram loosens props**<br><code>RamUnfreezes</code> | On | Knocks frozen props free. |
| **Only with a warrant**<br><code>RamNeedsWarrant</code> | On | The ram only loosens props of people with a warrant out. |
| **The ram breaks welds**<br><code>RamBreaksWelds</code> | Off | As well as loosening the prop. |

## Players

| Setting | Normally | |
|---|---|---|
| **Time to respawn**<br><code>RespawnTime</code> | 5 seconds |  |
| **Spawn protection**<br><code>SpawnProtection</code> | 5 seconds |  |
| **Walking speed**<br><code>WalkSpeed</code> | 160 units a second |  |
| **Running speed**<br><code>RunSpeed</code> | 240 units a second |  |
| **Police running speed**<br><code>PoliceRunSpeed</code> | 255 units a second |  |
| **Arrested walking speed**<br><code>ArrestedSpeed</code> | 120 units a second |  |
| **Walking speed in handcuffs**<br><code>CuffedSpeed</code> | 90 units a second |  |
| **Walking speed when led by an officer**<br><code>LeadSpeed</code> | 130 units a second | For both of them. |
| **Health**<br><code>StartingHealth</code> | 100 | For jobs that don't set their own. |
| **Players can play music on speakers**<br><code>SpeakerMusic</code> | On | Radio and YouTube, for everyone near the speaker. |
| **Players can talk through speakers**<br><code>SpeakerVoice</code> | On | With their phone and a phone link. Being gagged still counts. |
| **Players can play stations they added**<br><code>OwnStations</code> | On | On speakers. Off leaves them the server's list. Everyone near the speaker connects to the address they entered. |
| **Players can kill themselves**<br><code>AllowSuicide</code> | On | With /suicide. |
| **Wanted players can too**<br><code>WantedSuicide</code> | Off |  |
| **Falling hurts**<br><code>FallDamage</code> | On |  |
| **Players can hurt each other**<br><code>PlayerDamage</code> | On |  |
| **Nobody can be hurt**<br><code>GodForAll</code> | Off | For events and building. |
| **Anyone can fly**<br><code>NoclipForAll</code> | Off | Off leaves it to staff. |
| **Drop the held weapon on death**<br><code>DropWeaponOnDeath</code> | Off |  |
| **Most they can lift by hand**<br><code>LiftMass</code> | 100 kg | 0 turns lifting off. |
| **Things in a pocket**<br><code>PocketItems</code> | 10 |  |
| **Empty the pocket on death**<br><code>DropPocketOnDeath</code> | On | Also on arrest. |

## Hunger

| Setting | Normally | |
|---|---|---|
| **Players get hungry**<br><code>Hunger</code> | On |  |
| **Hunger lost each minute**<br><code>HungerPerMinute</code> | 2% | Out of 100. |
| **Damage while starving**<br><code>StarveDamage</code> | 3 |  |
| **Bought food per player**<br><code>MaxFoods</code> | 2 | How many can lie around at once. |

## Away players

| Setting | Normally | |
|---|---|---|
| **Away after**<br><code>AfkDelay</code> | 300 seconds |  |
| **Lose the job after**<br><code>AfkDemoteTime</code> | 600 seconds |  |

## Chat and voice

| Setting | Normally | |
|---|---|---|
| **Talking carries**<br><code>TalkDistance</code> | 250 units |  |
| **A whisper carries**<br><code>WhisperDistance</code> | 90 units |  |
| **A yell carries**<br><code>YellDistance</code> | 550 units |  |
| **Voice carries**<br><code>VoiceDistance</code> | 550 units |  |
| **Server-wide chat**<br><code>Ooc</code> | On | Players can talk to the whole server out of character. |
| **Show who can hear you**<br><code>ShowListeners</code> | On | While you talk or type. |
| **Chat sounds**<br><code>ChatSounds</code> | On | Some words in chat make a sound. |

## Phones

| Setting | Normally | |
|---|---|---|
| **Everyone carries a phone**<br><code>Phones</code> | On | Off takes them out of the game. |
| **People in one call**<br><code>MaxCallSize</code> | 6 | A party can always call all of itself. |
| **People in a party**<br><code>MaxPartySize</code> | 8 | From 2 to 32. |
| **Phone bombs out per player**<br><code>MaxBombs</code> | 2 | 0 turns them off. |
| **Damage of a phone bomb**<br><code>BombDamage</code> | 180 | To whoever it's on. Less further away. |
| **Reach of a phone bomb**<br><code>BombRadius</code> | 260 units |  |

## Gadgets

| Setting | Normally | |
|---|---|---|
| **Smoke bombs**<br><code>SmokeBombs</code> | On | They can be bought and thrown. |
| **Smoke clears after**<br><code>SmokeTime</code> | 20 seconds |  |
| **Size of a smoke cloud**<br><code>SmokeRadius</code> | 190 units | From the middle to the edge, in the open. |
| **Smoke bombs out per player**<br><code>MaxSmokes</code> | 2 | In the air or still smoking. 0 turns them off. |
| **Grappling hooks**<br><code>GrapplingHooks</code> | On | They can be bought and fired. |
| **Reach of a grappling hook**<br><code>GrappleRange</code> | 900 units | Shorter for someone with a heavy load. |

## Server

| Setting | Normally | |
|---|---|---|
| **Restart on the same map**<br><code>KeepMap</code> | On | Comes back to the map last picked with /map. |
| **Restart for updates**<br><code>AutoUpdate</code> | On | When there's a new version on the Workshop. Without it nobody new can join until you restart. Dedicated servers only. |
| **Warning before an update**<br><code>UpdateWarning</code> | 120 seconds | An empty server doesn't wait. |
| **Server language**<br><code>Language</code> | *empty* | A code such as de or fr. For players whose own language has no translation. Empty is English. |
| **Everyone sees that language**<br><code>ForceLanguage</code> | Off | Whatever their game is set to. |

## Contracts

| Setting | Normally | |
|---|---|---|
| **Lowest price**<br><code>MinHitPrice</code> | $200 |  |
| **Highest price**<br><code>MaxHitPrice</code> | $50,000 |  |
| **How close to order one**<br><code>MinHitDistance</code> | 150 units |  |
| **Target is left alone for**<br><code>HitTargetCooldown</code> | 120 seconds | After a contract on them ends. |
| **Customer waits**<br><code>HitCustomerCooldown</code> | 240 seconds | Before ordering another. |

## Lottery

| Setting | Normally | |
|---|---|---|
| **Cheapest ticket**<br><code>MinLottery</code> | $30 |  |
| **Dearest ticket**<br><code>MaxLottery</code> | $250 |  |

## Weather

| Setting | Normally | |
|---|---|---|
| **Weather changes by itself**<br><code>WeatherChanges</code> | On | /weather sets it by hand, whether this is on or not. |
| **Time between changes**<br><code>WeatherDelay</code> | 720 seconds | On average. |
| **Chance of light rain**<br><code>RainChance</code> | 28% | Each time it may change. What's left over is sunshine. |
| **Chance of a storm**<br><code>StormChance</code> | 10% | Only to look at. /enablestorm has lightning that hurts. |
| **Chance of snow**<br><code>SnowChance</code> | 6% |  |

## Disasters and fire

| Setting | Normally | |
|---|---|---|
| **Time between tremors**<br><code>QuakeDelay</code> | 120 seconds | On average, while earthquakes are on. /enableearthquake turns them on. |
| **Strong tremors loosen props**<br><code>QuakeUnfreezes</code> | Off | Frozen ones too. |
| **Time between meteors**<br><code>MeteorDelay</code> | 3 seconds | On average, while meteors are on. /enablemeteors turns them on. |
| **Damage of a direct hit**<br><code>MeteorDamage</code> | 60 | Less further away. |
| **Meteors start fires**<br><code>MeteorFire</code> | On |  |
| **Fire spreads**<br><code>FireSpreads</code> | On | Burning things can set light to what's near them. |
| **How far fire spreads**<br><code>FireSpreadRadius</code> | 90 units |  |
| **Fires at once**<br><code>MaxFires</code> | 12 | Fire stops spreading at this many. |

## Building and objects

| Setting | Normally | |
|---|---|---|
| **Price of a prop**<br><code>PropCost</code> | $0 | 0 makes props free. |
| **Letters per player**<br><code>MaxLetters</code> | 10 |  |
| **Law boards**<br><code>MaxLawBoards</code> | 2 | How many the mayor can put up. |
| **Advert boards per player**<br><code>MaxAdvertBoards</code> | 3 |  |
| **Wait between purchases**<br><code>EntitySpamTime</code> | 2 seconds |  |
| **Keep a leaver's things for**<br><code>EntityRemoveDelay</code> | 60 seconds | So a dropped connection doesn't cost them everything. |
