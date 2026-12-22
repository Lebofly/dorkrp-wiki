---
icon: lucide/landmark
description: The parts of the city that work together.
---

# Police, city and doors

The parts of the city that work together.

## Police

*class* based on <code>GameObjectSystem&lt;Police&gt;</code>, <code>IRpEvents</code>

Arrests, wanted people and search warrants. Everything here runs on the host unless it says otherwise.

**Values**

| | |
|---|---|
| <code>static JailCells Cells { get; }</code> | The jail's cells, host only. |

**Methods**

| | |
|---|---|
| <code>Police(Scene scene)</code> |  |
| <code>static bool JustSpawned(RpPlayer player)</code> | Host only. Still protected from being arrested or handcuffed. |
| <code>static bool CanArrest(RpPlayer officer, RpPlayer target, out string why)</code> | Whether this officer may arrest this player right now. |
| <code>static bool Arrest(RpPlayer target, RpPlayer officer)</code> | An officer arrests someone. Tells the officer why not, when not. With no officer it always goes ahead. Someone already under arrest is taken back to a cell without more time. |
| <code>static bool ForceArrest(RpPlayer target, RpPlayer by = null, float seconds = 0)</code> | Arrest with no rule checks. 0 seconds means RpConfig.JailTime; a set time also restarts a running sentence. |
| <code>static bool Release(RpPlayer target, RpPlayer officer = null)</code> | Let someone out early. An officer has to be nearby and be in government or carry a release baton; with no officer it always goes ahead. |
| <code>static bool SetWanted(RpPlayer target, RpPlayer officer, string reason)</code> | Name a suspect. With no officer it always goes ahead. |
| <code>static void ClearWanted(RpPlayer target)</code> |  |
| <code>static void ClearWanted(RpPlayer target, RpPlayer officer)</code> | officer is only named in the announcement. |
| <code>static bool HasWarrant(RpPlayer target)</code> | Whether this player's property may be searched. Works on any peer. |
| <code>static bool GiveWarrant(RpPlayer target, RpPlayer officer, string reason)</code> | Grant a warrant straight away. Officers go through RequestWarrant, which asks first. |
| <code>static void ClearWarrant(RpPlayer target)</code> |  |
| <code>static bool RequestWarrant(RpPlayer officer, RpPlayer target, string reason)</code> | An officer asks for a warrant. The mayor decides, or the captain if there's no mayor. It's automatic when neither is around, or when the officer is the one who'd decide. |


## Cuffs

*class* based on <code>GameObjectSystem&lt;Cuffs&gt;</code>, <code>IRpEvents</code>

People in handcuffs. They can walk, talk and nod, and nothing that takes hands: see CanAct and the checks next to every IsArrested. The cuffs come off when an officer takes them off, after CuffedTime, in a cell, on release and on death. Being cuffed isn't an arrest: there's no sentence.

**Methods**

| | |
|---|---|
| <code>Cuffs(Scene scene)</code> |  |
| <code>static string WhyNot(RpPlayer target)</code> | Host only. Null when this player can be put in handcuffs, otherwise why not. |
| <code>static bool PutOn(RpPlayer target, RpPlayer by = null, bool staff = false)</code> | Host only. Officers ask WhyNot first. Staff commands don't use an officer's cuffs. |
| <code>static bool TakeOff(RpPlayer target, RpPlayer by = null)</code> | Host only. Does nothing when they aren't in handcuffs. |
| <code>static bool HasLimit(RpPlayer player)</code> | Any peer. There's a moment they come off by themselves. |


## JailCells

*class*

The current map's cells. A list saved on this server wins, in jail/[map].json in GameData (or jail.json , from before they were kept per map), even when it's empty. Otherwise the stock map uses Assets/data/jail.json , and any other map has no cells until someone places them. All the files look the same.

**Values**

| | |
|---|---|
| <code>IReadOnlyList&lt;JailCell&gt; All { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>void Add(JailCell cell, bool replace)</code> | Add a cell, or make it the only one. |
| <code>void Set(IEnumerable&lt;JailCell&gt; cells)</code> | Replace every cell on this map and save. An empty list means no jail, not the map's own cells. |
| <code>void Reset()</code> | Forget saved cells and go back to the map's own. |
| <code>bool IsNear(Vector3 position, float distance)</code> |  |
| <code>Transform? Pick(RpPlayer player)</code> | A cell to put someone in, empty if possible. Null when there are none. |


## JobSystem

*class* based on <code>GameObjectSystem&lt;JobSystem&gt;</code>, <code>IRpEvents</code>

Changing jobs: limits, cooldowns, votes, demotions, swaps and job bans. All of it runs on the host. Jobs can be edited while the server runs, so anything that waits keeps the job's id and looks it up again.

**Values**

| | |
|---|---|
| <code>static JobDef DefaultJob { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>JobSystem(Scene scene)</code> |  |
| <code>static int CountIn(JobDef job)</code> |  |
| <code>static int LimitOf(JobDef job)</code> | Most people who can hold a job with this many players on. 0 = unlimited. Works on clients, for the job menu. |
| <code>static bool HasRank(RpPlayer player, JobDef job)</code> | Whether a player's rank is high enough for a job, or was granted "job.{id}". Works on any peer. |
| <code>static bool SkipsQueue(RpPlayer player)</code> | Staff who can take a job that's full, and without the vote. Works on any peer. |
| <code>static bool CanTake(RpPlayer player, JobDef job, out string why, bool ignoreLimit = false, bool ignoreCooldown = false)</code> | Host only. Whether a player may take a job right now, ignoring any vote it needs. |
| <code>static bool TrySwitch(RpPlayer player, JobDef job)</code> | Host only. A player asks for a job. Tells them why not, when not. True when they got it or a vote has started. |
| <code>static void Force(RpPlayer player, JobDef job)</code> | Host only. Give someone a job with no checks. |
| <code>static void Demote(RpPlayer player)</code> | Host only. Put someone back to the default job. See BanDemoted. |
| <code>static void Ban(ulong steamId, string jobId, float seconds = 0)</code> | Host only. Keep a player out of a job. 0 seconds = until the server restarts. |
| <code>static bool Unban(ulong steamId, string jobId)</code> | Host only. |
| <code>static float BanLeft(ulong steamId, string jobId)</code> | Host only. Seconds until a player may hold a job again. Infinity for a ban without an end. |
| <code>static bool StartDemotion(RpPlayer by, RpPlayer target, string reason)</code> | Host only. Start a vote to demote someone. |
| <code>static bool RequestSwap(RpPlayer from, RpPlayer to)</code> | Host only. Ask another player to swap jobs. Limits and votes don't apply, everything else does. |
| <code>static bool SetTitle(RpPlayer player, string title)</code> | Host only. Wear a custom job title. Empty goes back to the job's own name. |


## CityState

*class* based on <code>Component</code>

Shared city state, made by the host and readable on every client through State. Only the host writes to it, and only through City, Police and Contracts.

**Values**

| | |
|---|---|
| <code>static CityState Current { get; }</code> |  |
| <code>NetList&lt;string&gt; Laws</code> |  |
| <code>bool Lockdown</code> |  |
| <code>string LockdownReason</code> | Normally <code>""</code>. |
| <code>NetDictionary&lt;string, string&gt; Agendas</code> | By GroupDef id. Lines are separated with \n. |
| <code>NetDictionary&lt;ulong, string&gt; Warrants</code> | Reason by SteamId, for everyone whose property may be searched. |
| <code>NetDictionary&lt;ulong, int&gt; HitPrices</code> | What each contract killer charges, by SteamId. |
| <code>NetList&lt;ulong&gt; BusyHitmen</code> | SteamIds of contract killers who are on a job. Who the target is stays secret. |


## City

*class* based on <code>GameObjectSystem&lt;City&gt;</code>, <code>IRpEvents</code>

Laws, law boards, lockdown and agendas.

**Values**

| | |
|---|---|
| <code>const int MaxLaws</code> | <code>12</code> |
| <code>const int MaxLawLength</code> | <code>90</code> |
| <code>const int MaxAgendaLength</code> | <code>400</code> |
| <code>static string[] FoundingLaws</code> | The founding laws a new server starts with. |
| <code>static string[] DefaultLaws { get; }</code> | The founding laws in force: the server owner's, or the ones above. They come first in the list and the mayor can't remove them. |
| <code>static CityState State { get; }</code> | The synced state. Null for a moment while joining, so check it. |
| <code>static IReadOnlyList&lt;string&gt; Laws { get; }</code> | The current laws, on any peer. |
| <code>static bool Lockdown { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>City(Scene scene)</code> |  |
| <code>static bool CanGovern(RpPlayer player)</code> | Runs the city: the mayor, or the police captain while there's no mayor. Works on any peer. |
| <code>static bool AddLaw(RpPlayer by, string text)</code> | Host only. |
| <code>static bool RemoveLaw(RpPlayer by, int number)</code> | Host only. number counts from 1, as shown to players. |
| <code>static void ResetLaws()</code> | Host only. Back to the founding laws. |
| <code>static bool StartLockdown(RpPlayer by, string reason)</code> | Host only. |
| <code>static bool EndLockdown(RpPlayer by = null)</code> | Host only. by is only used for the log. |
| <code>static IReadOnlyList&lt;(GroupDef Group, string Text)&gt; AgendasOf(RpPlayer player)</code> | The agendas a player follows, in list order, with "" for one nobody has set. A job can be in several groups that have one. Works on any peer. |
| <code>static string AgendaText(GroupDef group)</code> | What a group's agenda says, or "". Works on any peer. |
| <code>static IReadOnlyList&lt;GroupDef&gt; AgendasLedBy(RpPlayer player)</code> | The groups whose agenda a player writes. Works on any peer. |
| <code>static bool CanSetAgenda(RpPlayer player, GroupDef group = null)</code> | Whether a player writes any agenda, or this group's. Works on any peer. |
| <code>static bool SetAgenda(RpPlayer by, GroupDef group, string text)</code> | Host only. Empty text clears it. |


## Licenses

*class (static)*

Gun licences. Who signs them: the mayor, then the captain, then any officer.

**Methods**

| | |
|---|---|
| <code>bool CanGrant(RpPlayer player)</code> | Whether this player signs licences at the moment. Works on any peer. |
| <code>void Set(RpPlayer player, bool licensed, RpPlayer by)</code> | Host only. |
| <code>void Request(RpPlayer player)</code> | Host only. Ask whoever signs licences, who has to be close by. |
| <code>void RequestCommand(CommandContext ctx)</code> |  |
| <code>void GiveCommand(CommandContext ctx)</code> |  |
| <code>void RevokeCommand(CommandContext ctx)</code> |  |
| <code>void VoteCommand(CommandContext ctx)</code> |  |
| <code>void SetCommand(CommandContext ctx)</code> |  |
| <code>void UnsetCommand(CommandContext ctx)</code> |  |


## Lottery

*class* based on <code>GameObjectSystem&lt;Lottery&gt;</code>

The mayor runs a lottery: everyone is asked, those who say yes pay in, and one of them takes the pot.

**Values**

| | |
|---|---|
| <code>static bool IsRunning { get; }</code> | Host only. |

**Methods**

| | |
|---|---|
| <code>Lottery(Scene scene)</code> |  |
| <code>static string Start(RpPlayer mayor, int stake)</code> | Host only. Ask everyone except the mayor. Returns why not, or null when it started. |
| <code>static void Command(CommandContext ctx)</code> |  |


## Contracts

*class* based on <code>GameObjectSystem&lt;Contracts&gt;</code>, <code>IRpEvents</code>

Paid hits. The client's money is held from the moment the contract killer accepts: it goes to them when the target dies by their hand, and back to the client if the contract fails.

**Values**

| | |
|---|---|
| <code>static RpPlayer LocalTarget { get; }</code> | The local player's target, or null. Only a contract killer on a job has one. |
| <code>static int LocalPrice { get; }</code> | The local player's fee for the job they're on, or 0. |

**Methods**

| | |
|---|---|
| <code>Contracts(Scene scene)</code> |  |
| <code>static bool IsHitman(RpPlayer player)</code> |  |
| <code>static int PriceOf(RpPlayer hitman)</code> | What a contract killer charges. Works on any peer. |
| <code>static bool IsBusy(RpPlayer hitman)</code> | Already on a job. Works on any peer. |
| <code>static bool IsOn(RpPlayer hitman, RpPlayer target)</code> | Host only. Being paid to kill this one, right now. |
| <code>static bool SetPrice(RpPlayer hitman, int price)</code> | Host only. |
| <code>static bool Request(RpPlayer client, RpPlayer hitman, RpPlayer target)</code> | Host only. A client asks a nearby contract killer to take a job at their current price. |
| <code>static bool Cancel(RpPlayer hitman)</code> | Host only. A contract killer backs out. |
| <code>static void PriceCommand(CommandContext ctx)</code> |  |
| <code>static void RequestCommand(CommandContext ctx)</code> |  |
| <code>static void CancelCommand(CommandContext ctx)</code> |  |


## Bank

*class (static)*

Everyone's account, see Bank. Death, arrest and taxes don't touch it. Cash goes in and out at an Atm; sending it to somebody else works anywhere. What's in it earns interest.

**Values**

| | |
|---|---|
| <code>const float MaxRate</code> | In percent. Nobody can set it higher, the owner included. <code>6</code> |
| <code>float Rate { get; }</code> | What the bank pays each time, in percent. Right on every peer. |
| <code>float Top { get; }</code> | As high as a banker can go on this server. |
| <code>float NextInterest { get; }</code> | Seconds until the next payment. |
| <code>IReadOnlyList&lt;BankEntry&gt; History { get; }</code> | The local player's own movements since they joined, newest first. |
| <code>int Revision { get; }</code> | Goes up with each new one, for a panel's BuildHash. |
| <code>bool HasBanker { get; }</code> | Somebody has the job. Right on every peer. |

**Methods**

| | |
|---|---|
| <code>bool IsBanker(RpPlayer player)</code> |  |
| <code>bool CanSetRate(RpPlayer player)</code> | The banker, or staff while there isn't one. Works on any peer. |
| <code>string Show(float rate)</code> | "1.5%" |
| <code>int InterestOn(int balance)</code> | What one payment on a balance would be now, after the owner's limit. |
| <code>string WhyNot(RpPlayer player)</code> | Why someone can't do anything with their account right now, or null. Works on any peer. |
| <code>string Deposit(RpPlayer player, int amount)</code> | Host only. Cash into the account, at an ATM. Null when it's done, otherwise why not. |
| <code>string Withdraw(RpPlayer player, int amount)</code> | Host only. Cash out of the account, at an ATM. Null when it's done, otherwise why not. |
| <code>string Transfer(RpPlayer from, RpPlayer to, int amount)</code> | Host only. From one account to another, wherever they are. Tells who gets it. Null when it's done, otherwise why not. |
| <code>string SetRate(RpPlayer by, float rate)</code> | Host only. The banker's own rate, or the owner's while there's no banker. Null when it's done, otherwise why not. |
| <code>void RequestDeposit(int amount)</code> | Local player: cash into the account, at an ATM. |
| <code>void RequestWithdraw(int amount)</code> | Local player: cash out of the account, at an ATM. |
| <code>void RequestTransfer(ulong toSteamId, int amount)</code> | Local player: send money from their account to somebody else's. Both hear about it. |
| <code>void BalanceCommand(CommandContext ctx)</code> |  |
| <code>void RateCommand(CommandContext ctx)</code> |  |


## Atm

*class* based on <code>RpEntity</code>

A cash machine in a wall, put on the map by the owner with its own tool. See Bank for what it does. Maps have no hole for it: the recess is made to show by its shader, see AtmLooks.

**Methods**

| | |
|---|---|
| <code>bool CanReach(RpPlayer player)</code> | Close enough to use it. Works on any peer. |
| <code>static Atm Near(RpPlayer player)</code> | Any ATM within reach of a player, or null. Works on any peer. |


## RpDoor

*class* based on <code>Component</code>, <code>IPressable</code>, <code>IKeyed</code>

A door in the world. The root sits on the floor in the middle of the doorway, facing through it (local X); every peer hangs one or two leaves in it, or a shutter, and moves them from the synced state. Doors with the same PropertyName are one property: bought, sold, named and shared together, locked one by one.

**Values**

| | |
|---|---|
| <code>const float SwingTime</code> | <code>0.55</code> |
| <code>const float SwingAngle</code> | <code>88</code> |
| <code>ulong OwnerSteamId</code> |  |
| <code>string OwnerName</code> | Normally <code>""</code>. |
| <code>NetList&lt;ulong&gt; CoOwners</code> |  |
| <code>string Title</code> | Normally <code>""</code>. |
| <code>string GroupId</code> | "" for anyone, or the GroupDef whose members have the keys. Normally <code>""</code>. |
| <code>bool Ownable</code> | Normally <code>true</code>. |
| <code>bool IsLocked { get; }</code> |  |
| <code>string PropertyName</code> | Normally <code>""</code>. |
| <code>int Price</code> | What this door adds to the price of its property. 0 for RpConfig.DoorCost. |
| <code>bool IsOpen { get; }</code> |  |
| <code>bool SwingBack { get; }</code> | Opens towards local -X, away from whoever is standing on the +X side. |
| <code>float Width</code> | Size of the opening. Set these before it's network spawned, they go out with the object. Normally <code>48</code>. |
| <code>float Height</code> | Normally <code>108</code>. |
| <code>bool Double</code> | Two leaves that part in the middle. Means nothing for a shutter. |
| <code>string ModelName</code> | One of Names. Normally <code>"wood&#95;b"</code>. |
| <code>bool IsMetal { get; }</code> |  |
| <code>bool IsShutter { get; }</code> | Rolls up instead of swinging. |
| <code>TimeUntil Jammed { get; }</code> | Host only. Forced open: it can't be locked again until this runs out. |
| <code>RpPlayer Owner { get; }</code> |  |
| <code>bool IsOwned { get; }</code> |  |
| <code>bool IsGroupDoor { get; }</code> |  |
| <code>bool IsForSale { get; }</code> | For sale right now. |
| <code>Vector3 Center { get; }</code> |  |
| <code>string Noun { get; }</code> |  |
| <code>float KeyReach { get; }</code> |  |
| <code>IEnumerable&lt;RpDoor&gt; Property { get; }</code> | Every door of this property, this one included. |
| <code>int Cost { get; }</code> | Price of the whole property. |
| <code>int Paid { get; }</code> | This door's share of what the owner paid. 0 when they were given it. |
| <code>int SellPrice { get; }</code> | What the owner gets back for the whole property: two thirds of what they paid, whatever it costs now. |
| <code>string Label { get; }</code> | Sign text: the title if it has one, otherwise the property and who has it. |
| <code>string Status { get; }</code> | One line on who has it, for prompts and menus. |
| <code>string PropertyLabel { get; }</code> | The property's own name, whatever the sign says. |

**Methods**

| | |
|---|---|
| <code>bool IsOwner(RpPlayer player)</code> | Bought it. People it's shared with are IsCoOwner. |
| <code>bool IsCoOwner(RpPlayer player)</code> |  |
| <code>bool CanUse(RpPlayer player)</code> | Has a key: owner, co-owner, or a member of the door's group. Anyone can walk through an unlocked door. |
| <code>bool Buy(RpPlayer player)</code> | Host only. Buy the whole property this door belongs to. Tells the player why not. |
| <code>bool Sell(RpPlayer player)</code> | Host only. The owner sells the whole property and gets two thirds back. |
| <code>void SetOwner(RpPlayer player)</code> | Host only. Hand the whole property to someone, free. Anyone it was shared with loses their key. |
| <code>void Release()</code> | Host only. Back on the market and unlocked, no refund. |
| <code>bool AddCoOwner(RpPlayer player)</code> | Host only. |
| <code>bool RemoveCoOwner(ulong steamId)</code> | Host only. |
| <code>void SetTitle(string title)</code> | Host only. Name the whole property. |
| <code>void SetGroup(string group)</code> | Host only. A group's id or "", for the whole property. Clears any owner. |
| <code>void SetOwnable(bool ownable)</code> | Host only. Whether the whole property can be bought. Clears any owner. |
| <code>void SetLocked(bool locked)</code> | Host only. Locking also pulls an open door shut. |
| <code>void ForceOpen(RpPlayer by, bool violent = false)</code> | Host only. Unlock and open, as a lockpick or battering ram does. It can't be locked again for a few seconds. |
| <code>void Open(RpPlayer by = null)</code> | Host only. Ignores the lock. |
| <code>bool Close()</code> | Host only. Won't close on somebody, and a shutter not on a vehicle either. A locked door keeps trying. |
| <code>void Toggle(RpPlayer player)</code> | Host only. Someone used it: open, shut, or rattle the lock. |
| <code>void Knock()</code> | Host only. Knock, for everyone nearby to hear. |


## Doors

*class (static)*

Finding doors, and whose they are. See Keyed for doors and vehicles together.

**Values**

| | |
|---|---|
| <code>const float Reach</code> | <code>130</code> |
| <code>IEnumerable&lt;RpDoor&gt; All { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>IEnumerable&lt;RpDoor&gt; OwnedBy(RpPlayer player)</code> | Every door this player bought. Doors shared with them aren't included. |
| <code>IEnumerable&lt;RpDoor&gt; SharedWith(RpPlayer player)</code> | Every door this player has a key to because it's shared with them. |
| <code>RpDoor LookedAt(RpPlayer player)</code> | The door in front of a player, or null. Works on the host for anyone and on a client for themselves. |
| <code>int SellAll(RpPlayer player)</code> | Host only. Sell every door a player owns and pay them for it. Returns the number of doors. |
| <code>void ReleaseAll(RpPlayer player)</code> | Host only. Put every door a player owns back on the market without paying them, and take back the keys they were lent. |


## DoorSystem

*class* based on <code>GameObjectSystem&lt;DoorSystem&gt;</code>, <code>IRpEvents</code>

Puts the doors in once the map is there, keeps what admins change about them, and takes back the property of people who leave. Works on the host only.

**Methods**

| | |
|---|---|
| <code>DoorSystem(Scene scene)</code> |  |
| <code>void Remember(RpDoor door)</code> | Host only. Keep a property's group, whether it's for sale, and its sign for the next time the server starts. |


## DoorGroups

*class (static)*

Doors and vehicles that belong to a group of jobs instead of an owner. An id that isn't a group any more, because the owner of the server removed it or took its doors away, keeps everyone out but the staff.

**Values**

| | |
|---|---|
| <code>IEnumerable&lt;GroupDef&gt; All { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>GroupDef Find(string id)</code> | Null when there's no such group, or it can't have doors. |
| <code>GroupDef Match(string text)</code> | By id or by name, as someone would type it. |
| <code>bool Has(string id, RpPlayer player)</code> | Has a key to what this group owns. |


## Zones

*class (static)*

Named areas of the map and what's not allowed in them. Anyone can ask; the host enforces.

**Values**

| | |
|---|---|
| <code>(ZoneFlags Flag, string Icon, string Text)[] Rules</code> | The rules of a zone, for signs and lists. |

**Methods**

| | |
|---|---|
| <code>IEnumerable&lt;LayoutZone&gt; AllAt(Vector3 position)</code> | Every zone around a point, smallest first. |
| <code>LayoutZone At(Vector3 position)</code> | The smallest zone around a point, or null. |
| <code>bool Has(Vector3 position, ZoneFlags flag)</code> | Whether a rule holds at a point. Zones can overlap: one that has it is enough. |
| <code>string WhyNotBuild(RpPlayer player)</code> | Why this player can't build where they stand, or null. Those who skip the build rules skip this too. |


## ZoneFlags

*enum*

| Value | |
|---|---|
| <code>None</code> |  |
| <code>NoBuilding</code> |  |
| <code>NoWeapons</code> | Weapons are put away. |
| <code>Safe</code> | Nobody can be hurt. |
| <code>NoPrinters</code> |  |

## Weather

*class* based on <code>GameObjectSystem&lt;Weather&gt;</code>

What it's like outside. The host picks, everyone sees the same. What it looks and sounds like is up to WeatherView, on each client.

**Values**

| | |
|---|---|
| <code>static WeatherKind Kind { get; }</code> | On any peer. |
| <code>static WeatherView View { get; }</code> | On this client: what it's like on screen right now, somewhere between two kinds. Null on a dedicated server. |

**Methods**

| | |
|---|---|
| <code>Weather(Scene scene)</code> |  |
| <code>static bool Reaches(Vector3 at)</code> | Whether a place is on the map, where there's weather. An addon can have a hall of its own far outside it, like the kart track: that has none. |
| <code>static void Set(WeatherKind kind, bool hold = true)</code> | Host only. Held, it stays like this until LetChange; otherwise only for a while. |
| <code>static void LetChange()</code> | Host only. Let it change by itself again. |


## WeatherKind

*enum*

| Value | |
|---|---|
| <code>Sunny</code> | The map as it was made. Costs nothing. |
| <code>LightRain</code> |  |
| <code>Storm</code> |  |
| <code>Snow</code> |  |
