---
icon: lucide/briefcase
description: What you can add to the game's lists.
---

# Jobs, shop and ranks

What you can add to the game's lists.

## JobDef

*record*

A job a player can hold. Register with Add from a [Content] method.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>string Description { get; }</code> | Normally <code>""</code>. |
| <code>string Category { get; }</code> | Normally <code>"Citizens"</code>. |
| <code>Color Color { get; }</code> | Normally <code>Color.White</code>. |
| <code>int Salary { get; }</code> | Normally <code>45</code>. |
| <code>float Max { get; }</code> | 0 = unlimited. Below 1 = fraction of the server. Otherwise an absolute limit. |
| <code>bool NeedsVote { get; }</code> |  |
| <code>bool HasLicense { get; }</code> |  |
| <code>bool CanDemote { get; }</code> | Normally <code>true</code>. |
| <code>Rank MinRank { get; }</code> | Normally <code>Rank.User</code>. |
| <code>JobFlags Flags { get; }</code> |  |
| <code>string[] Weapons { get; }</code> | Weapon class ids given on spawn, on top of the defaults. Normally <code>[]</code>. |
| <code>string Outfit { get; }</code> | Id from Outfits, or empty for the player's own clothes. Normally <code>""</code>. |
| <code>string RequiresJob { get; }</code> | Job id that must be held before switching to this one, or null. |
| <code>float MaxHealth { get; }</code> | Normally <code>100</code>. |
| <code>float Armor { get; }</code> |  |
| <code>float Size { get; }</code> | How big they are. 1 is normal. Normally <code>1</code>. |
| <code>int SortOrder { get; }</code> | Normally <code>100</code>. |
| <code>bool IsGovernment { get; }</code> | Police, chief or mayor. |

**Methods**

| | |
|---|---|
| <code>bool Is(JobFlags flag)</code> |  |


## JobFlags

*enum*

| Value | |
|---|---|
| <code>None</code> |  |
| <code>Police</code> | Law enforcement: arrest, warrants, wanted, government doors. |
| <code>Mayor</code> | Runs the city: laws, lockdown, licences, lottery. |
| <code>Chief</code> | Police command: sets jail cells, acts for the mayor when there isn't one. |
| <code>Medic</code> | Spawns with a medkit, and can buy what medics buy. |
| <code>Cook</code> | Can buy what cooks buy. |
| <code>Hitman</code> | Accepts contracts on other players. |
| <code>Dealer</code> | Can buy what arms traders buy: shipments, long guns and gun labs. |
| <code>GangLeader</code> | Leads a gang: sets its agenda. |
| <code>Gang</code> |  |
| <code>Homeless</code> |  |
| <code>Banker</code> | Sets the interest the bank pays. |

## BuyDef

*record*

Anything that can be bought from the menu or with /buy commands.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>string Description { get; }</code> | Normally <code>""</code>. |
| <code>string Category { get; }</code> | Normally <code>"Other"</code>. |
| <code>BuyKind Kind { get; }</code> | Normally <code>BuyKind.Entity</code>. |
| <code>int Price { get; }</code> |  |
| <code>int Max { get; }</code> | Max owned at once per player. 0 = unlimited. |
| <code>string[] Jobs { get; }</code> | Job ids that may buy this. Empty = everyone. Normally <code>[]</code>. |
| <code>JobFlags Powers { get; }</code> | Jobs with any of these powers may buy it too. Everyone may when this and Jobs are both empty. |
| <code>string Weapon { get; }</code> | Weapon class id, for Weapon and Shipment. |
| <code>int Amount { get; }</code> | Items inside a shipment, or rounds for Ammo, or hunger restored for Food. Normally <code>1</code>. |
| <code>int SortOrder { get; }</code> | Normally <code>100</code>. |
| <code>string Icon { get; }</code> | Normally <code>"shopping&#95;bag"</code>. |
| <code>Func&lt;RpPlayer, RpEntity&gt; Create { get; }</code> | Host only. Builds the thing in the world (not network spawned yet) and returns its RpEntity. Purchasing sets the owner, positions it and network spawns it. Null for kinds the weapon/ammo system handles. |
| <code>Func&lt;Model&gt; PreviewModel { get; }</code> | Optional display model for the shop. Never construct the purchasable entity on a client. |

**Methods**

| | |
|---|---|
| <code>bool CanBuy(RpPlayer player)</code> |  |
| <code>bool SoldTo(JobDef job)</code> |  |


## BuyKind

*enum*

Values: <code>Entity</code>, <code>Weapon</code>, <code>Shipment</code>, <code>Ammo</code>, <code>Food</code>, <code>Vehicle</code>

## WeaponDef

*record*

A carryable: gun, baton, keys, lockpick. Register with Add from a [Content] method.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>int Slot { get; }</code> | Inventory bucket, 0-5: hands and tools, melee, pistols, primaries, heavy, special. |
| <code>int SlotOrder { get; }</code> |  |
| <code>bool CanDrop { get; }</code> | Normally <code>true</code>. |
| <code>bool Illegal { get; }</code> | Police can confiscate it from someone without a gun licence. |
| <code>string Icon { get; }</code> | Normally <code>"pan&#95;tool"</code>. |
| <code>Func&lt;BaseInventoryItem&gt; Create { get; }</code> | Host only. Build the item's GameObject with its BaseInventoryItem on the root. Not network spawned. |
| <code>Func&lt;Model&gt; WorldModel { get; }</code> | Model for the dropped weapon and for shipments. |


## Weapons

*class (static)*

**Values**

| | |
|---|---|
| <code>IReadOnlyDictionary&lt;string, WeaponDef&gt; All { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>void Add(WeaponDef def)</code> |  |
| <code>WeaponDef Get(string id)</code> |  |


## GroupDef

*record*

Jobs that belong together. A group can own doors, share a chat, follow an agenda and be demoted as one. "police", "government" and "crew" are built in; owners change them and add their own.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>Color Color { get; }</code> | Normally <code>Color.White</code>. |
| <code>string[] Jobs { get; }</code> | Job ids in it. Normally <code>[]</code>. |
| <code>JobFlags Flags { get; }</code> | Jobs with any of these powers are in it too, so jobs an owner adds land in the right place. |
| <code>bool Doors { get; }</code> | Doors can be set to belong to it. Normally <code>true</code>. |
| <code>bool Chat { get; }</code> | Members talk to each other with /g. Normally <code>true</code>. |
| <code>bool Agenda { get; }</code> |  |
| <code>string AgendaTitle { get; }</code> | What the agenda is called on screen. Empty for "{Name} agenda". Normally <code>""</code>. |
| <code>string[] Leaders { get; }</code> | Who writes the agenda: these job ids, and jobs with any of these powers. Normally <code>[]</code>. |
| <code>JobFlags LeaderFlags { get; }</code> |  |
| <code>bool DemoteTogether { get; }</code> | Being demoted from one of its jobs keeps you out of all of them. |
| <code>int SortOrder { get; }</code> | Normally <code>100</code>. |
| <code>string AgendaName { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>bool Has(JobDef job)</code> |  |
| <code>bool IsLedBy(JobDef job)</code> |  |


## RankDef

*record*

A rank a player can have: the four built in ones, and whatever the owner adds. Ask Allows whether someone may do a thing rather than comparing ranks, so that what the owner granted or took away counts.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> | "user", "moderator", "admin" and "superadmin" are built in. |
| <code>string Name { get; }</code> |  |
| <code>Color Color { get; }</code> | Normally <code>Color.White</code>. |
| <code>Rank Level { get; }</code> | What it counts as wherever nothing more exact is said. Normally <code>Rank.User</code>. |
| <code>int Immunity { get; }</code> | 0 to 100. Nobody can act on someone with more than they have. |
| <code>string[] Grants { get; }</code> | Powers it has beyond its level: a command's first name ("kick"), or one of Powers. Normally <code>[]</code>. |
| <code>string[] Denies { get; }</code> | Powers its level has that it doesn't. Normally <code>[]</code>. |
| <code>int SortOrder { get; }</code> | Normally <code>100</code>. |

**Methods**

| | |
|---|---|
| <code>bool Allows(string power, Rank min)</code> |  |


## Rank

*enum*

How much a rank is trusted. Owners make their own ranks with RankDef; each one counts as one of these.

Values: <code>User</code>, <code>Moderator</code>, <code>Admin</code>, <code>Superadmin</code>

## Powers

*class (static)*

Powers that aren't commands.

**Values**

| | |
|---|---|
| <code>const string TouchProps</code> | Touch everyone's props with the physgun and tools. <code>touch&#95;props</code> |
| <code>const string RemoveAnything</code> | Remove things other players bought, and change the codes on their keypads. <code>remove&#95;anything</code> |
| <code>const string CarryPlayers</code> | Pick players up with the physgun. <code>carry&#95;players</code> |
| <code>const string AnyJob</code> | Take jobs that are full or need a vote. <code>any&#95;job</code> |
| <code>const string AdminMenu</code> | See the admin page. <code>admin&#95;menu</code> |
| <code>(string Id, string Name)[] All</code> |  |


## Shop

*class (static)*

Buying things from the menu or with /buy. Everything is checked here, on the host.

**Methods**

| | |
|---|---|
| <code>void Request(BuyDef item)</code> | Anyone can call this; the host does the buying. |
| <code>int CountOwned(RpPlayer player, BuyDef item)</code> | How many of an item a player has in the world, including in pockets. |
| <code>int PriceFor(RpPlayer player, BuyDef item)</code> | Any peer. What something costs this player. Everything that shows, checks, charges or refunds a price in the shop asks this. |
| <code>string WhyNot(RpPlayer player, BuyDef item, bool anyJob = false)</code> | Host only. Why a player can't buy something, or null when they can. anyJob skips the job list, for the city's own shop stands. Never set it from something a client sent. |
| <code>bool Buy(RpPlayer player, BuyDef item, bool anyJob = false)</code> | Host only. Check, charge and hand over. Tells the player when it doesn't work. See WhyNot for anyJob. |

**Events**

| | |
|---|---|
| <code>Func&lt;RpPlayer, BuyDef, string&gt; OnCheck</code> | Host only. Other modules can forbid a purchase: return the reason, or null to allow it. |


## SkillDef

*record*

One skill in the tree. What it does is wherever Value is asked for it.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> | What's saved, so never change one. Its picture is Assets/ui/skills/{id}.png. |
| <code>string Name { get; }</code> |  |
| <code>SkillBranch Branch { get; }</code> |  |
| <code>string About { get; }</code> | One sentence on what it's for. |
| <code>string Effect { get; }</code> | What a level does, with {0} for the number: "{0}% less time to pick a lock". |
| <code>int PerLevel { get; }</code> | How much each level adds to that number. |
| <code>int[] Prices { get; }</code> | What each level costs, each more than the one before. Their number is how many levels there are. |
| <code>string Needs { get; }</code> | The skill before this one, or null for the first of a branch. |
| <code>int NeedsLevel { get; }</code> | Normally <code>1</code>. |
| <code>float Column { get; }</code> | Place in its branch: 0 is left, 1 right, 0.5 the middle. |
| <code>int Row { get; }</code> | 0 is at the top. |
| <code>Func&lt;bool&gt; Works { get; }</code> | False when the server has turned off what it's about. Right on every peer. Null for always. |
| <code>int Levels { get; }</code> |  |
| <code>string Picture { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>string EffectAt(int level)</code> | What you have at a level, in words. |


## Skills

*class (static)*

Skills people buy once and keep, from SkillDefs. Whatever a skill changes asks Value. Anyone can look; only the host sells, in Buy.

**Methods**

| | |
|---|---|
| <code>int LevelOf(RpPlayer player, string id)</code> | Any peer. How many levels they have, 0 for none. |
| <code>int Value(RpPlayer player, string id)</code> | Any peer. What's in effect: level times PerLevel, 0 while skills are off or the skill doesn't work here. |
| <code>bool IsUsed(SkillDef skill)</code> | Any peer. Skills are on, and this server uses what this one is about. |
| <code>int? PriceOf(RpPlayer player, SkillDef skill)</code> | Any peer. What the next level costs on this server, or null when they have them all. |
| <code>bool IsMaster(RpPlayer player)</code> | Any peer. Every level of every skill this server uses is theirs. That makes them a Certified Dork (Flairs). |
| <code>bool HasNeeds(RpPlayer player, SkillDef skill)</code> | Any peer. They have what the skill needs first. |
| <code>(SkillDef Skill, int Level)? Missing(RpPlayer player, SkillDef skill)</code> | Any peer. What they need first and don't have, or null. A skill this server doesn't use can't be bought, so it doesn't stand in the way: what that one needs counts instead. |
| <code>SkillState StateOf(RpPlayer player, SkillDef skill)</code> | Any peer. About the next level. |
| <code>string WhyNot(RpPlayer player, SkillDef skill)</code> | Any peer. Why they can't buy the next level, or null. |
| <code>void Request(SkillDef skill, int level)</code> | Local player: ask for the next level. The level is what the button showed, so a double click buys one. |
| <code>bool Buy(RpPlayer player, SkillDef skill)</code> | Host only. Sell them the next level. Tells the player when it doesn't work. |
| <code>float More(RpPlayer player, string id, float amount)</code> | Any peer. An amount with a skill's percentage added. |
| <code>float Less(RpPlayer player, string id, float amount)</code> | Any peer. An amount with a skill's percentage taken off. |
| <code>float BreakInTime(RpPlayer thief, string skill, RpPlayer owner, float seconds)</code> | Host only. Seconds to break into something, by the skill of who does it and the locks of whose it is. |
| <code>float KeepTime(RpPlayer player)</code> | Host only. Seconds that what they own stays after they leave. |
| <code>float BreakInVolume(RpPlayer thief)</code> | Host only. How loud their lockpick or cracker is, 1 for as usual. |

**Events**

| | |
|---|---|
| <code>Action&lt;SkillDef, int&gt; OnLearned</code> | On the buyer's own machine, when the host has sold them a level. Skill and its new level. |


## Selling

*class (static)*

/price: put your own things up for sale. Using them then buys them.

**Values**

| | |
|---|---|
| <code>const int MaxPrice</code> | <code>1000000</code> |

**Methods**

| | |
|---|---|
| <code>bool IsForSale(RpEntity entity)</code> | The thing itself can be bought: it has a price, and isn't a machine that sells what it makes. |
| <code>string PromptFor(RpEntity entity, RpPlayer player)</code> | "Buy for $200", or null when using it should do the normal thing. The owner uses their own things as usual. |
| <code>bool TryBuyOnUse(RpPlayer player, RpEntity entity)</code> | Host only. Whether using this counted as trying to buy it. When false, carry on with the normal use. |
| <code>string WhyNotOwn(RpPlayer player, RpEntity entity)</code> | Host only. Why this can't become a player's, or null when it can. |
| <code>bool IsSettled(RpEntity entity)</code> | Host only. Whether the current price has stood long enough to be paid. |
| <code>void ChangePrice(RpEntity entity, int price)</code> | Host only. Change a price. Nobody can pay it until it has stood a moment. |
| <code>string NameOf(RpEntity entity)</code> |  |
| <code>void SetPrice(CommandContext ctx)</code> |  |
