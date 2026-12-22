---
icon: lucide/puzzle
description: The class every addon starts with, and how the game finds your content and commands.
---

# Addons, content and commands

The class every addon starts with, and how the game finds your content and commands.

## RpAddon

*class* based on <code>Component</code>, <code>IRpEvents</code>, <code>IRpRules</code>

What a server owner's addon is made of. Write a class based on this in a .csx script and the game makes one of it on every peer (only on the host, from a .server.csx), for as long as the addon is on: A [Property] becomes a setting on the Addons page. It's a component, so OnStart, OnUpdate and OnDestroy work too. Everything from IRpEvents and IRpRules below runs on the host only.

**You can override**

| | |
|---|---|
| <code>void OnSettings()</code> | Any peer. The settings were filled in, or the owner changed one. |
| <code>void OnStopping()</code> | Host only. The addon is being turned off or removed, and its scripts go a moment later. Take away what it put in the world and in people's hands: once its classes are gone, nobody can. It's disabled right after this, so OnUpdate won't run again. Not called when it's only loaded again. |
| <code>void OnPlayerJoined(RpPlayer player)</code> |  |
| <code>void OnPlayerLeaving(RpPlayer player)</code> | Just before OnPlayerLeft: the last moment they can still die or be arrested, so nobody escapes that by leaving. |
| <code>void OnPlayerLeft(RpPlayer player)</code> |  |
| <code>void OnPlayerSpawned(RpPlayer player)</code> |  |
| <code>void OnPlayerDied(RpPlayer victim, RpPlayer attacker, DamageInfo damage)</code> |  |
| <code>void OnPlayerDamage(RpPlayer victim, RpPlayer attacker, DamageInfo damage)</code> | Change damage.Damage to change it, or set it to 0 to block it. |
| <code>void OnJobChanged(RpPlayer player, JobDef oldJob, JobDef newJob)</code> |  |
| <code>void OnArrested(RpPlayer player, RpPlayer officer)</code> |  |
| <code>void OnReleased(RpPlayer player)</code> |  |
| <code>void OnConfiscated(RpPlayer player, RpPlayer officer, string weaponId)</code> | An officer searched them and took this off them. |
| <code>void OnWanted(RpPlayer player, RpPlayer officer, string reason)</code> |  |
| <code>void OnUnwanted(RpPlayer player)</code> |  |
| <code>void OnLog(string category, string text)</code> | Everything that goes in the server's log: money, kill, admin, door, job, buy, chat, join. |
| <code>string CanRunCommand(RpPlayer player, string command, string text)</code> |  |
| <code>string CanChat(RpPlayer player, string channel, string text)</code> | channel is the command: say, w, y, me, ooc, looc, pm, g, advert, radio. |
| <code>string CanBuy(RpPlayer player, BuyDef item)</code> |  |
| <code>bool TakesDelivery(RpPlayer player, BuyDef item)</code> | Something was just paid for. Return true to hand it over yourself, later or somewhere else, instead of in front of the buyer. |
| <code>string CanTakeJob(RpPlayer player, JobDef job)</code> |  |
| <code>string CanBuyProperty(RpPlayer player, RpDoor door)</code> |  |
| <code>string CanOpenDoor(RpPlayer player, RpDoor door)</code> |  |
| <code>string CanArrest(RpPlayer officer, RpPlayer target)</code> | Putting handcuffs on somebody, and arresting them. |
| <code>bool Survives(RpPlayer victim, RpPlayer attacker, DamageInfo damage, float beyond)</code> | Damage is about to kill someone, after armour. Return true when you've dealt with it, so they don't die of this: they have the health you gave them. beyond is how much more it did than they had left. |
| <code>int ChangePay(RpPlayer player, int amount)</code> |  |
| <code>Transform? PickSpawn(RpPlayer player)</code> |  |

**Methods**

| | |
|---|---|
| <code>static T Find&lt;T&gt;()</code> | Any peer. The running instance of this addon on this peer, or null. Faster than scanning the whole scene. |


## IRpEvents

*interface* based on <code>ISceneEvent&lt;IRpEvents&gt;</code>

Gameplay events, raised on the host only. Implement on any component or GameObjectSystem; raise with IRpEvents.Post( x =&gt; x.OnSomething( ... ) ) .

**To fill in**

| | |
|---|---|
| <code>void OnPlayerJoined(RpPlayer player)</code> |  |
| <code>void OnPlayerLeaving(RpPlayer player)</code> | Just before OnPlayerLeft: the last moment they can still die or be arrested, so nobody escapes that by leaving. |
| <code>void OnPlayerLeft(RpPlayer player)</code> |  |
| <code>void OnPlayerSpawned(RpPlayer player)</code> |  |
| <code>void OnPlayerDied(RpPlayer victim, RpPlayer attacker, DamageInfo damage)</code> |  |
| <code>void OnPlayerDamage(RpPlayer victim, RpPlayer attacker, DamageInfo damage)</code> | Set damage.Damage to 0 to block it. |
| <code>void OnJobChanged(RpPlayer player, JobDef oldJob, JobDef newJob)</code> |  |
| <code>void OnArrested(RpPlayer player, RpPlayer officer)</code> |  |
| <code>void OnReleased(RpPlayer player)</code> |  |
| <code>void OnConfiscated(RpPlayer player, RpPlayer officer, string weaponId)</code> | An officer searched them and took this off them. What came with it is up to whoever made it. |
| <code>void OnWanted(RpPlayer player, RpPlayer officer, string reason)</code> |  |
| <code>void OnUnwanted(RpPlayer player)</code> |  |
| <code>void OnCutOff()</code> | The server is about to be cut off, so nothing is disposed. Save now what's only saved then. Everyone has already "left". |
| <code>void OnLog(string category, string text)</code> | Anything worth an admin's attention. category is a short word: money, kill, admin, door, job, buy, chat. |


## IRpRules

*interface*

Questions the host asks before something happens, so a module or an addon can forbid or change it. Implement on any component or GameObjectSystem. A Can method returns the reason why not, which the player is told, or null to allow it.

**To fill in**

| | |
|---|---|
| <code>string CanRunCommand(RpPlayer player, string command, string text)</code> | Any chat command, talking included: that's "say". command is its first name. |
| <code>string CanChat(RpPlayer player, string channel, string text)</code> | Something said in chat. channel is the command: say, w, y, me, ooc, looc, pm, g, advert, radio. |
| <code>string CanBuy(RpPlayer player, BuyDef item)</code> |  |
| <code>bool TakesDelivery(RpPlayer player, BuyDef item)</code> | Something was just paid for in the shop. Return true when you see to it that they get it, some other way than in front of their feet. From then on it's up to you to give them the thing or their money back. |
| <code>string CanTakeJob(RpPlayer player, JobDef job)</code> |  |
| <code>string CanBuyProperty(RpPlayer player, RpDoor door)</code> |  |
| <code>string CanOpenDoor(RpPlayer player, RpDoor door)</code> | Opening an unlocked door by using it. Not a lockpick or a ram. |
| <code>string CanArrest(RpPlayer officer, RpPlayer target)</code> | Taking somebody in: putting handcuffs on them, and arresting them. |
| <code>bool Survives(RpPlayer victim, RpPlayer attacker, DamageInfo damage, float beyond)</code> | Damage is about to kill someone, and armour has already taken its share. beyond is how much more it did than they had left. Return true when you've dealt with it: they don't die of this, and have the health you gave them. Not asked for Kill, which always kills. |
| <code>int ChangePay(RpPlayer player, int amount)</code> | The wage about to be paid. Return what it should be. |
| <code>Transform? PickSpawn(RpPlayer player)</code> | Where someone should spawn, or null to leave it. |


## ContentAttribute

*class* based on <code>Attribute</code>

Marks a static parameterless method that registers content. Runs on every peer at startup and after hotload.

**Values**

| | |
|---|---|
| <code>int Order</code> |  |


## Registry

*class (static)*

All registered jobs and purchasables. Built from every [Content] method, on demand.

**Values**

| | |
|---|---|
| <code>IReadOnlyCollection&lt;JobDef&gt; Jobs { get; }</code> |  |
| <code>IReadOnlyCollection&lt;BuyDef&gt; Items { get; }</code> |  |
| <code>IReadOnlyCollection&lt;LeaderboardDef&gt; Boards { get; }</code> | Leaderboards that addons added. The game's own are in All too. |
| <code>IReadOnlyCollection&lt;FlairDef&gt; Flairs { get; }</code> | Signs by players' names. Ask Of who has which. |
| <code>IEnumerable&lt;GroupDef&gt; Groups { get; }</code> | In list order. |
| <code>IEnumerable&lt;RankDef&gt; Ranks { get; }</code> | Least trusted first. |
| <code>int Version { get; }</code> | Goes up on every rebuild. Include it in a panel's BuildHash to refresh when jobs or items change. |

**Methods**

| | |
|---|---|
| <code>FlairDef Flair(string id)</code> |  |
| <code>GroupDef Group(string id)</code> |  |
| <code>RankDef Rank(string id)</code> |  |
| <code>RankDef Rank(Rank level)</code> | The built in rank for a level. |
| <code>IEnumerable&lt;GroupDef&gt; GroupsOf(JobDef job)</code> |  |
| <code>JobDef Job(string id)</code> |  |
| <code>BuyDef Item(string id)</code> |  |
| <code>JobDef FindJob(string text)</code> | Find by id, then by exact name, then by partial name. |
| <code>BuyDef FindItem(string text, BuyKind? kind = null)</code> |  |
| <code>void Add(JobDef job)</code> |  |
| <code>void Add(BuyDef item)</code> |  |
| <code>void Add(GroupDef group)</code> |  |
| <code>void Add(RankDef rank)</code> |  |
| <code>void Add(LeaderboardDef board)</code> | Send scores in with Report. Every leaderboard in the world lists it, and whoever is first gets a flair. |
| <code>void Add(FlairDef flair)</code> |  |
| <code>void RemoveJob(string id)</code> | For OnBuilt handlers only. The fallback job can't be removed. |
| <code>void RemoveItem(string id)</code> |  |
| <code>void RemoveGroup(string id)</code> |  |
| <code>void RemoveRank(string id)</code> | The four built in ranks stay. |
| <code>void Reload()</code> | Forget everything; it's rebuilt, with the owner's changes, the next time anyone asks. |

**Events**

| | |
|---|---|
| <code>Action OnBuilt</code> | Raised on every peer after the built-in content is registered. The server setup module applies the owner's saved changes here with Add, RemoveJob and RemoveItem. |


## CommandAttribute

*class* based on <code>Attribute</code>

A chat command: [Command( "dropmoney", "moneydrop", Help = "...", Usage = "&lt;amount&gt;" )] static void DropMoney( CommandContext ctx ) . The method is static, runs on the host, and reports problems with Fail.

**Values**

| | |
|---|---|
| <code>string[] Names { get; }</code> |  |
| <code>string Help</code> | Normally <code>""</code>. |
| <code>string Usage</code> | Normally <code>""</code>. |
| <code>string Category</code> | Normally <code>"General"</code>. |
| <code>Rank MinRank</code> | Normally <code>Rank.User</code>. |
| <code>string Needs</code> | The same by name, as in "admin", for addon scripts: s&amp;box can't read one of our enums there. A name it doesn't know needs the highest. |
| <code>float Cooldown</code> | Seconds between uses by the same player. Normally <code>0.3f</code>. |
| <code>bool Alive</code> | Can't be used while dead. |
| <code>bool Free</code> | Can't be used while arrested or in handcuffs. |
| <code>string PlayerButton</code> | Text for a button on everybody in the Players page of the TAB menu and in the menu on their name in the chat, for who may use this. It runs the command with that player's SteamId. |
| <code>string Icon</code> | Material icon on that button. |

**Methods**

| | |
|---|---|
| <code>CommandAttribute(params string[] names)</code> |  |
| <code>CommandAttribute(string name)</code> |  |
| <code>CommandAttribute(string name, string second)</code> |  |
| <code>CommandAttribute(string name, string second, string third)</code> |  |


## CommandContext

*class*

**Values**

| | |
|---|---|
| <code>RpPlayer Player { get; }</code> |  |
| <code>string Name { get; }</code> | The command's first name, whichever was typed. Normally <code>""</code>. |
| <code>string Text { get; }</code> | Everything after the command name, trimmed. |
| <code>string[] Args { get; }</code> | Text split on spaces; "quoted parts" stay together. |

**Methods**

| | |
|---|---|
| <code>string Arg(int index)</code> |  |
| <code>string Rest(int index)</code> | Everything from argument index on. |
| <code>int? Int(int index)</code> |  |
| <code>RpPlayer Target(int index)</code> | Find the player named by an argument: a name, a SteamId, "me", or "@" for whoever the caller is looking at. Tells the caller and returns null when there isn't exactly one. |
| <code>void Fail(string text)</code> |  |
| <code>void Ok(string text)</code> |  |


## Commands

*class (static)*

**Values**

| | |
|---|---|
| <code>IReadOnlyDictionary&lt;string, CommandInfo&gt; All { get; }</code> | Every command, keyed by each of its names. The help menu lists these. |
| <code>IReadOnlyList&lt;CommandInfo&gt; ForPlayers { get; }</code> | The ones with a PlayerButton. |

**Methods**

| | |
|---|---|
| <code>void Reload()</code> |  |
| <code>void Run(string line)</code> | Run a command as the local player. line has no leading slash. Call from UI. |
| <code>void Say(string text)</code> | Local player says something in chat; a leading slash makes it a command, and @ a report to the staff. Call from UI. |
| <code>void Execute(RpPlayer player, string line)</code> | Host only. |


## RpRules

*class (static)*

Asks everyone who implements IRpRules. One that fails is logged and left out.

**Methods**

| | |
|---|---|
| <code>string Ask(Func&lt;IRpRules, string&gt; question)</code> | Host only. The first reason anyone gives, or null. |
| <code>int Pay(RpPlayer player, int amount)</code> | Host only. |
| <code>Transform? Spawn(RpPlayer player)</code> | Host only. |
| <code>bool TakesDelivery(RpPlayer player, BuyDef item)</code> | Host only. Whether anyone takes care of handing over what was just bought. |
| <code>bool Survives(RpPlayer victim, RpPlayer attacker, DamageInfo damage, float beyond)</code> | Host only. Whether anyone kept them alive. |


## IAfterLoad

*interface*

For a class that's kept in PlayerData{T}, SharedData{T} or MapData{T} and wants to tidy itself up after it was read, for instance because it's from an older version of the addon.

**To fill in**

| | |
|---|---|
| <code>void AfterLoad()</code> | Any peer. |
