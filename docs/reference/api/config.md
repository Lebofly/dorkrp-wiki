---
icon: lucide/settings
description: Reading what the owner set.
---

# Server settings in code

Reading what the owner set.

## RpConfig

*class (static)*

Server tunables. Static properties so an admin can change them at runtime with /set (see the admin module). Only the host's values matter unless marked otherwise.

**Values**

| | |
|---|---|
| <code>int StartingMoney</code> | Starting money Normally <code>500</code>. |
| <code>int NormalSalary</code> | Basic pay Normally <code>45</code>. |
| <code>float PayDelay</code> | Time between paydays Normally <code>160</code>. |
| <code>int DeathFee</code> | Cost of dying Normally <code>30</code>. |
| <code>bool DropMoneyOnDeath</code> | Drop the wallet on death Normally <code>false</code>. |
| <code>float MoneyRemoveTime</code> | Cash on the ground lasts Normally <code>600</code>. |
| <code>int MaxMoneyPiles</code> | Money piles per player Normally <code>20</code>. |
| <code>int MaxCheques</code> | Cheques per player Normally <code>5</code>. |
| <code>bool WalletTax</code> | Tax wallets Normally <code>false</code>. |
| <code>float WalletTaxTime</code> | Time between taxes Normally <code>600</code>. |
| <code>float WalletTaxMin</code> | Lowest tax rate Normally <code>1</code>. |
| <code>float WalletTaxMax</code> | Highest tax rate Normally <code>5</code>. |
| <code>float BankRate</code> | Percent paid on what's in an account, while nobody is the banker. See Rate. Normally <code>1</code>. |
| <code>float BankRateMax</code> | The most a banker can set. Never above MaxRate. Normally <code>6</code>. |
| <code>float BankInterestMinutes</code> | Time between interest payments Normally <code>15</code>. |
| <code>int BankInterestLimit</code> | The most one payment of interest can be. 0 for no limit. Normally <code>1000</code>. |
| <code>bool StockTrading</code> | Players can buy shares and bet on falls on their phone. They can always sell what they have. Normally <code>true</code>. |
| <code>float StockFee</code> | Percent of each trade, for buying and for selling. Normally <code>0.5f</code>. |
| <code>int StockLimit</code> | The most one player can have paid for the shares and bets they hold. 0 for no limit. Normally <code>50000</code>. |
| <code>float StockRushHours</code> | Hours between two rushes, on average: a share goes up many times over and then crashes. 0 for never, and never more than one an hour. Normally <code>6</code>. |
| <code>bool Skills</code> | Players can buy skills, and the ones they have work. They keep what they own while this is off. Normally <code>true</code>. |
| <code>int SkillPrices</code> | Percent of what skills normally cost. Normally <code>100</code>. |
| <code>bool Cards</code> | Players can buy, open, trade and hand in cards. Off still lets them look at what they have. Normally <code>true</code>. |
| <code>int CardPackPrice</code> | Price of a pack Normally <code>350</code>. |
| <code>float CardFreeHours</code> | Hours between the packs everyone gets for nothing at the card seller. 0 for none. Normally <code>24</code>. |
| <code>float CardLegendChance</code> | Percent of packs with a legend as the last card, and with a citywide one. The rest have a district one. See CardOdds. Normally <code>2</code>. |
| <code>float CardCitywideChance</code> | Packs with a Citywide card Normally <code>8</code>. |
| <code>float CardFoilChance</code> | Percent, for each card by itself. Normally <code>2</code>. |
| <code>int CardTradeInPercent</code> | Percent of what extras normally bring in, see CardValues. 0 for not taking any. Normally <code>100</code>. |
| <code>int CardDealerPercent</code> | What a card dealer pays for a pack, in percent of its price at the card seller. See CardDealer for the least it can be. Normally <code>80</code>. |
| <code>int PrintAmount</code> | Money per print Normally <code>250</code>. |
| <code>float PrintTimeMin</code> | Shortest time between prints Normally <code>100</code>. |
| <code>float PrintTimeMax</code> | Longest time between prints Normally <code>350</code>. |
| <code>bool PrinterOverheat</code> | Printers can catch fire Normally <code>true</code>. |
| <code>int PrinterOverheatChance</code> | Odds of a fire Normally <code>22</code>. |
| <code>int PrinterReward</code> | Police reward Normally <code>950</code>. |
| <code>int DoorCost</code> | Price of a door Normally <code>30</code>. |
| <code>int MaxDoors</code> | Doors per player Normally <code>20</code>. |
| <code>bool PropertyTax</code> | Tax property Normally <code>false</code>. |
| <code>bool DoorWarrants</code> | Police need a warrant Normally <code>true</code>. |
| <code>bool VehicleOwning</code> | Vehicles can be owned Normally <code>true</code>. |
| <code>int MaxVehicles</code> | Vehicles per player Normally <code>5</code>. |
| <code>bool VehicleAutoLock</code> | A vehicle is locked when it's bought. Normally <code>false</code>. |
| <code>bool PropertyTaxVehicles</code> | Tax vehicles Normally <code>false</code>. |
| <code>float ChangeJobTime</code> | Wait between job changes Normally <code>10</code>. |
| <code>float DemoteTime</code> | Ban after a demotion Normally <code>120</code>. |
| <code>bool RespawnOnJobChange</code> | Respawn on a job change Normally <code>false</code>. |
| <code>bool JobOutfits</code> | Jobs have outfits Normally <code>true</code>. |
| <code>bool AllowRpNames</code> | Players choose their name Normally <code>true</code>. |
| <code>bool AllowCustomJobTitles</code> | Players write their own job title Normally <code>true</code>. |
| <code>bool AdminBypassJobLimits</code> | Staff can take a full job Normally <code>true</code>. |
| <code>bool RemoveClassItems</code> | Remove job items on a change Normally <code>true</code>. |
| <code>float JailTime</code> | Jail time Normally <code>120</code>. |
| <code>float WantedTime</code> | Wanted lasts Normally <code>120</code>. |
| <code>float WarrantTime</code> | Warrant lasts Normally <code>30</code>. |
| <code>float LockdownDelay</code> | Wait between lockdowns Normally <code>120</code>. |
| <code>float CuffTime</code> | Seconds to put handcuffs on. Half of it when they don't resist, and to take them off. Normally <code>1.5f</code>. |
| <code>float CuffedTime</code> | Seconds until handcuffs come off by themselves. 0 for never. Normally <code>180</code>. |
| <code>bool NeedWantedForArrest</code> | Only wanted people can be arrested Normally <code>false</code>. |
| <code>bool PoliceCanArrestPolice</code> | Police can arrest police Normally <code>true</code>. |
| <code>bool TeleportToJail</code> | Arrested people go straight to a cell Normally <code>true</code>. |
| <code>bool TeleportFromJail</code> | Released people leave the jail Normally <code>true</code>. |
| <code>bool RespawnInJail</code> | Dying doesn't end a sentence Normally <code>true</code>. |
| <code>bool AllowSuicide</code> | Players can kill themselves Normally <code>true</code>. |
| <code>bool WantedSuicide</code> | Wanted players can too Normally <code>false</code>. |
| <code>bool RamUnfreezes</code> | The battering ram knocks frozen props loose. Normally <code>true</code>. |
| <code>bool RamNeedsWarrant</code> | Only with a warrant for whoever owns the prop. Normally <code>true</code>. |
| <code>bool RamBreaksWelds</code> | And breaks its welds. Normally <code>false</code>. |
| <code>float RespawnTime</code> | Time to respawn Normally <code>5</code>. |
| <code>float SpawnProtection</code> | Spawn protection Normally <code>5</code>. |
| <code>float WalkSpeed</code> | Walking speed Normally <code>160</code>. |
| <code>float RunSpeed</code> | Running speed Normally <code>240</code>. |
| <code>float PoliceRunSpeed</code> | Police running speed Normally <code>255</code>. |
| <code>float ArrestedSpeed</code> | Arrested walking speed Normally <code>120</code>. |
| <code>float CuffedSpeed</code> | Walking speed in handcuffs Normally <code>90</code>. |
| <code>float LeadSpeed</code> | An officer walking someone along in handcuffs, and whoever they're walking. Normally <code>130</code>. |
| <code>float StartingHealth</code> | Health Normally <code>100</code>. |
| <code>bool FallDamage</code> | Falling hurts Normally <code>true</code>. |
| <code>bool DropWeaponOnDeath</code> | Drop the held weapon on death Normally <code>false</code>. |
| <code>float LiftMass</code> | The most a player can lift with their hands, in kilograms. 0 turns lifting off. Normally <code>100</code>. |
| <code>int PocketItems</code> | Things in a pocket Normally <code>10</code>. |
| <code>bool DropPocketOnDeath</code> | Empty the pocket on death Normally <code>true</code>. |
| <code>bool SpeakerMusic</code> | Players can play stations and YouTube on speakers, for everyone near them. Normally <code>true</code>. |
| <code>bool SpeakerVoice</code> | Players can talk through speakers with a phone link. Normally <code>true</code>. |
| <code>bool OwnStations</code> | Stations they added themselves as well, not only the server's. Normally <code>true</code>. |
| <code>bool Hunger</code> | Players get hungry Normally <code>true</code>. |
| <code>float HungerPerMinute</code> | Hunger lost each minute Normally <code>2</code>. |
| <code>float StarveDamage</code> | Damage while starving Normally <code>3</code>. |
| <code>int MaxFoods</code> | Bought food per player Normally <code>2</code>. |
| <code>float AfkDelay</code> | Away after Normally <code>300</code>. |
| <code>float AfkDemoteTime</code> | Lose the job after Normally <code>600</code>. |
| <code>float TalkDistance</code> | Talking carries Normally <code>250</code>. |
| <code>float WhisperDistance</code> | A whisper carries Normally <code>90</code>. |
| <code>float YellDistance</code> | A yell carries Normally <code>550</code>. |
| <code>float VoiceDistance</code> | Voice carries Normally <code>550</code>. |
| <code>bool Ooc</code> | Server-wide chat Normally <code>true</code>. |
| <code>int MinHitPrice</code> | Lowest price Normally <code>200</code>. |
| <code>int MaxHitPrice</code> | Highest price Normally <code>50000</code>. |
| <code>float MinHitDistance</code> | How close to order one Normally <code>150</code>. |
| <code>float HitTargetCooldown</code> | Target is left alone for Normally <code>120</code>. |
| <code>float HitCustomerCooldown</code> | Customer waits Normally <code>240</code>. |
| <code>int MinLottery</code> | Cheapest ticket Normally <code>30</code>. |
| <code>int MaxLottery</code> | Dearest ticket Normally <code>250</code>. |
| <code>bool Phones</code> | Everyone carries a phone. Normally <code>true</code>. |
| <code>int MaxCallSize</code> | People in one phone call. A party can always call all of itself. Normally <code>6</code>. |
| <code>int MaxPartySize</code> | People in a party Normally <code>8</code>. |
| <code>int MaxBombs</code> | How many of one player's can be stuck somewhere at once. 0 turns them off. Normally <code>2</code>. |
| <code>float BombDamage</code> | To whoever it's on, or right next to it. Less further away. Normally <code>180</code>. |
| <code>float BombRadius</code> | In units. Normally <code>260</code>. |
| <code>bool SmokeBombs</code> | Smoke bombs can be bought and thrown. Normally <code>true</code>. |
| <code>float SmokeTime</code> | Seconds before the smoke has cleared. Normally <code>20</code>. |
| <code>float SmokeRadius</code> | In units, with nothing in its way. Normally <code>190</code>. |
| <code>int MaxSmokes</code> | How many of one player's can be in the air or smoking at once. Normally <code>2</code>. |
| <code>bool GrapplingHooks</code> | Grappling hooks can be bought and fired. Normally <code>true</code>. |
| <code>float GrappleRange</code> | The length of the rope, in units. Less with a heavy load. Normally <code>900</code>. |
| <code>bool ShowListeners</code> | While someone talks or types, show them who is close enough to hear. Normally <code>true</code>. |
| <code>bool ChatSounds</code> | Some words in chat make a sound. Normally <code>true</code>. |
| <code>int MaxProps</code> | Normally <code>40</code>. |
| <code>int PropCost</code> | Price of a prop Normally <code>0</code>. |
| <code>int MaxLetters</code> | Letters per player Normally <code>10</code>. |
| <code>int MaxLawBoards</code> | Law boards Normally <code>2</code>. |
| <code>int MaxAdvertBoards</code> | Advert boards per player Normally <code>3</code>. |
| <code>float EntitySpamTime</code> | Wait between purchases Normally <code>2</code>. |
| <code>float EntityRemoveDelay</code> | Keep a leaver's things for Normally <code>60</code>. |
| <code>bool WeatherChanges</code> | It changes by itself. /weather sets it by hand either way. Normally <code>true</code>. |
| <code>float WeatherDelay</code> | Average seconds before it may change. Normally <code>720</code>. |
| <code>int RainChance</code> | Out of 100, each time it may change. What's left over is sunshine. Normally <code>28</code>. |
| <code>int StormChance</code> | Chance of a storm Normally <code>10</code>. |
| <code>int SnowChance</code> | Chance of snow Normally <code>6</code>. |
| <code>float QuakeDelay</code> | Average seconds between tremors while earthquakes are on. Normally <code>120</code>. |
| <code>bool QuakeUnfreezes</code> | A strong tremor knocks frozen props loose. Normally <code>false</code>. |
| <code>float MeteorDelay</code> | Average seconds between falling rocks while meteors are on. Normally <code>3</code>. |
| <code>float MeteorDamage</code> | To someone right where a rock lands. Less further away. Normally <code>60</code>. |
| <code>bool MeteorFire</code> | Meteors set things alight where they land. Normally <code>true</code>. |
| <code>bool FireSpreads</code> | Burning things can set light to flammable things near them. Normally <code>true</code>. |
| <code>float FireSpreadRadius</code> | In units. Normally <code>90</code>. |
| <code>int MaxFires</code> | Fire stops spreading while this many things are burning. Normally <code>12</code>. |
| <code>string Language</code> | A language code such as "de". Used for players whose own language has no translation. Empty for English. Normally <code>""</code>. |
| <code>bool ForceLanguage</code> | Everyone sees Language, whatever their game is set to. Normally <code>false</code>. |

**Methods**

| | |
|---|---|
| <code>string Money(int amount)</code> | "$1,250" - how money is always shown. |
