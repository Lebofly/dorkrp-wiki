---
icon: lucide/user
description: Everything about a player.
---

# Players

Everything about a player.

## RpPlayer

*class* based on <code>Component</code>, <code>IDamageable</code>, <code>IEvents</code>, <code>IPressable</code>

One per connection, for the whole session: dying hides the body, it doesn't destroy the object. Everything synced here is written by the host only. Client input goes through commands or host RPCs.

**Values**

| | |
|---|---|
| <code>string ShownCard</code> | Key of the card they're holding up for whoever stands in front of them, or empty. See CardShowing. Normally <code>""</code>. |
| <code>PlayerController Controller</code> |  |
| <code>RpInventory Inventory</code> |  |
| <code>ulong SteamId</code> |  |
| <code>bool IsFirstVisit { get; }</code> |  |
| <code>string RpName</code> | Normally <code>"Someone"</code>. |
| <code>Rank Rank</code> | What their rank counts as. Set by Ranks, with RankId. Prefer Allows to comparing this. |
| <code>string RankId</code> | Which RankDef they have. Normally <code>"user"</code>. |
| <code>int Money { get; }</code> |  |
| <code>int Bank { get; }</code> | In their account. Move it with the Bank class, which is DorkRP.Bank in here. |
| <code>int Salary</code> |  |
| <code>TimeUntil Payday</code> | Time until the next wage. |
| <code>string JobId</code> | Normally <code>"citizen"</code>. |
| <code>string JobTitle</code> | Custom title from /job, or empty. Normally <code>""</code>. |
| <code>bool HasLicense</code> |  |
| <code>float Health</code> | Normally <code>100</code>. |
| <code>float MaxHealth</code> | Normally <code>100</code>. |
| <code>float Armor</code> |  |
| <code>float Hunger</code> | 100 is full, 0 is starving. Normally <code>100</code>. |
| <code>bool IsAlive { get; }</code> |  |
| <code>TimeUntil RespawnIn { get; }</code> |  |
| <code>bool IsArrested</code> |  |
| <code>TimeUntil JailRelease</code> |  |
| <code>bool IsCuffed</code> | In handcuffs: able to walk and talk, and nothing that takes hands. Set by Cuffs. |
| <code>TimeUntil CuffRelease</code> | When the cuffs come off by themselves. |
| <code>RpPlayer LedBy</code> | The officer walking them along by the shoulder, or null. Set by Leading. |
| <code>bool IsWanted</code> |  |
| <code>string WantedReason</code> | Normally <code>""</code>. |
| <code>TimeUntil WantedUntil</code> | While wanted, a zero deadline means the search lasts until called off. |
| <code>bool IsAfk</code> |  |
| <code>bool IsAsleep</code> |  |
| <code>bool IsFrozen</code> |  |
| <code>bool IsDowned</code> | Badly hurt and on the ground, but not dead: can talk, and nothing that takes hands or legs. IsAlive is still true. Set by the Downed addon. |
| <code>float Burden</code> | How much what they carry slows them down: 0 not at all, 0.5 half as fast. Set by whatever they carry, and back to 0 when they put it down. |
| <code>bool IsGod</code> |  |
| <code>bool IsCloaked</code> |  |
| <code>bool IsNoclip</code> |  |
| <code>bool IsMuted</code> |  |
| <code>bool IsGagged</code> |  |
| <code>bool IsTyping</code> | The owner is typing. Written by the owner, for the chat bubble. |
| <code>Dictionary&lt;string, object&gt; Temp { get; }</code> | Host only scratch space for modules: cooldowns, pending votes. Not synced, not saved. |
| <code>static RpPlayer Local { get; }</code> |  |
| <code>static IEnumerable&lt;RpPlayer&gt; All { get; }</code> |  |
| <code>Connection Connection { get; }</code> |  |
| <code>JobDef Job { get; }</code> |  |
| <code>string JobName { get; }</code> |  |
| <code>bool IsPolice { get; }</code> |  |
| <code>bool IsMayor { get; }</code> |  |
| <code>bool IsGovernment { get; }</code> |  |
| <code>bool IsAdmin { get; }</code> |  |
| <code>RankDef RankInfo { get; }</code> | Their rank, or the built in one for their level when the owner has since removed it. |
| <code>Ray AimRay { get; }</code> | Where the player is looking, for host side traces. |
| <code>string SkillText</code> | Their skills, as JSON. Read it with LevelOf, change it with Buy. Normally <code>""</code>. |
| <code>string FlairText</code> | Ids of the flair they were given, separated by spaces. Read it with Of, change it with Give. Normally <code>""</code>. |
| <code>string StockText</code> | Their shares and bets, as JSON. Read it with Stock, change it with StockMarket. Normally <code>""</code>. |

**Methods**

| | |
|---|---|
| <code>bool Allows(string power, Rank min)</code> | Whether their rank lets them do something: a command's first name, or one of Powers. min is the level that has it unless the owner says otherwise. Only the host's answer counts. |
| <code>bool InGroup(string id)</code> | Their job is in a group: "police", "government", "crew" or one the owner made. |
| <code>static RpPlayer For(Connection connection)</code> |  |
| <code>static RpPlayer BySteamId(ulong id)</code> |  |
| <code>static RpPlayer FromObject(GameObject go)</code> | The player a hit object, weapon or attacker belongs to. |
| <code>static RpPlayer[] Find(string text)</code> | By SteamId, exact name, or part of a name. |
| <code>SceneTraceResult Look(float distance = 130, float radius = 2)</code> | Host only. What the player is looking at within reach. |
| <code>T LookAt&lt;T&gt;(float distance = 130)</code> | Host only. The component the player is looking at, searching up the hierarchy. |
| <code>bool CanAfford(int amount)</code> |  |
| <code>void AddMoney(int amount, string reason = null)</code> | Host only. Add money (or remove it, when negative). Never goes below zero. |
| <code>bool TryPay(int amount, string reason = null)</code> | Host only. Pay if they can afford it. |
| <code>void SetMoney(int amount)</code> | Host only. For loading a save and admin commands. |
| <code>void AddBank(int amount, string reason = null)</code> | Host only. As AddMoney, for their account. |
| <code>void SetBank(int amount)</code> | Host only. For loading a save. |
| <code>void Respawn(Transform at)</code> | Host only. Spawn or respawn at a position with the job's health and weapons. |
| <code>void GiveLoadout()</code> | Host only. Strip everything and give the default and job weapons again. |
| <code>void Heal(float amount)</code> | Host only. Does nothing for somebody badly hurt on the ground: getting them up is more than that. |
| <code>void Teleport(Vector3 position, Rotation? rotation = null)</code> |  |
| <code>void TakeDamage(DamageInfo damage)</code> | Host only. |
| <code>void Kill(RpPlayer attacker = null)</code> | Host only. |
| <code>void Kill(RpPlayer attacker, string cause)</code> | Host only. As above, with a tag that says how: see Suicide. An overload, as addons that are already running use the other. |
| <code>StockLot Stock(string symbol, StockSide side = Shares)</code> | What they have in one company. Never null. |


## RpInventory

*class* based on <code>BaseInventoryComponent</code>

**Values**

| | |
|---|---|
| <code>static string[] DefaultWeapons</code> | Everyone spawns with these. Normally <code>["hands", "fists", "keys", "pocket", "physgun"]</code>. |
| <code>string ActiveId { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static string IdOf(BaseInventoryItem item)</code> |  |
| <code>bool Has(string id)</code> |  |
| <code>BaseInventoryItem Give(string id)</code> | Host only. Give a weapon by id. Null if unknown, or already carried. |
| <code>bool Take(string id)</code> | Host only. |
| <code>void Clear()</code> | Host only. Remove everything carried. |


## RpOutfit

*class* based on <code>Component</code>

Dresses a player for their job. Every peer does this for every player: the clothes themselves aren't networked, only what the avatar is, which the host has checked against what its owner really has. How big the job makes them is worked out on every peer too.

**Values**

| | |
|---|---|
| <code>string Avatar { get; }</code> |  |
| <code>const float MinSize</code> | <code>0.5</code> |
| <code>const float MaxSize</code> | <code>1.5</code> |

**Methods**

| | |
|---|---|
| <code>void ReadAvatar(Connection owner)</code> | Host only. Read the avatar of whoever this is. Again on every spawn, as their inventory can arrive late. |
| <code>static Outfit For(RpPlayer player)</code> | What a player should be wearing right now, or null for their own clothes. |
| <code>static bool IsArmoured(RpPlayer player)</code> | Whether others can see armour on them. |
| <code>static float SizeOf(JobDef job)</code> | How big a job makes someone. 1 is normal. |


## Outfits

*class (static)*

Named sets of clothes a job can come with. The pieces are the engine's own.

**Values**

| | |
|---|---|
| <code>const string Own</code> |  |
| <code>const string Prisoner</code> | <code>prisoner</code> |
| <code>const string Vest</code> | The piece everyone wearing armour has on, over whatever else they wear. <code>vest/tactical&#95;vest/models/tactical&#95;vest</code> |
| <code>IReadOnlyList&lt;Outfit&gt; All</code> |  |

**Methods**

| | |
|---|---|
| <code>Outfit Find(string id)</code> |  |
| <code>ClothingContainer Combine(string avatar, Outfit outfit, int seed, bool armoured = false)</code> | An avatar in a set of clothes. The person stays the same: body, hair, face and jewellery are theirs. |
| <code>bool Strip(ClothingContainer worn, Outfit outfit)</code> | Take off every garment that isn't part of the outfit. True if there were any. |


## Outfit

*record*

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>string[] Pieces { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>Outfit(string Id, string Name, params string[] Pieces)</code> |  |


## Names

*class (static)*

Roleplay names. The economy module saves RpPlayer.RpName; this keeps them valid and unique.

**Values**

| | |
|---|---|
| <code>const int MinLength</code> | <code>3</code> |
| <code>const int MaxLength</code> | <code>30</code> |

**Methods**

| | |
|---|---|
| <code>string Problem(string name, ulong forSteamId)</code> | Null when the name is fine, otherwise what's wrong with it. Expects a tidied name. |
| <code>string Tidy(string name)</code> | Trim, and make runs of spaces one space. |
| <code>bool IsTaken(string name, ulong exceptSteamId)</code> | Used by someone else who's here, or picked by someone who isn't. |
| <code>void Set(RpPlayer player, string name)</code> | Host only. Change it and tell everyone. The name must have passed Problem. |


## Afk

*class (static)*

Away from keyboard. The owner's client pings the host while there's input; the host decides who's idle. Idle players keep their job until RpConfig.AfkDemoteTime; people who typed /afk aren't demoted.

**Methods**

| | |
|---|---|
| <code>void MarkActive(RpPlayer player)</code> | Host only. The player did something; clears AFK. |


## Sleep

*class (static)*

/sleep and /wake. The body lies down where the player stood and stays a normal target: it can be hit, searched and arrested, and any of those wake it.

**Methods**

| | |
|---|---|
| <code>string WhyNot(RpPlayer player)</code> | Host only. Null when they can, otherwise why not. |
| <code>void Start(RpPlayer player)</code> | Host only. |
| <code>void Wake(RpPlayer player, string reason = null)</code> | Host only. Does nothing when they're awake. |


## SelfView

*class (static)*

When players see themselves from outside: asleep, badly hurt, in handcuffs, during a gesture, and when an addon asks for it (karts in a race). The rest of the time it's first person only, so that nobody gets to look round corners. For the same reason the camera stays close during a gesture.

**Methods**

| | |
|---|---|
| <code>void Ask(Vector3 offset, bool throughVehicles = false)</code> | For addons, on the player's own machine: they see themselves from outside, from this far behind (x), right (y) and up (z). Ask every frame it's wanted; it stops by itself a moment after the asking does, so a reloaded or removed addon can't leave it on. throughVehicles: The camera isn't stopped by vehicles, so that it can go behind the one they're sitting in. |


## CloseUp

*class* based on <code>Component</code>, <code>ICameraModifier</code>

Brings the player's own view to this object, looking along its X: to lean in over a lock or a screen. Addons can't change the camera themselves, so this is how they do it. Make one on this computer only, move its object, and set the weight.

**Values**

| | |
|---|---|
| <code>float Weight</code> | 0 is the view the player already has, 1 is from here. |
| <code>float FieldOfView</code> | Normally <code>60</code>. |
| <code>bool KeepsLook</code> | Only moves the view: they keep looking where they want, and as wide as they had it. To bend down over something. |

**Methods**

| | |
|---|---|
| <code>void ClearSightTo(Vector3 target)</code> | Fade players between the composed camera and this point for this frame. |


## OwnHand

*record*

Where one of somebody's own hands goes: the point its palm touches, which way the palm faces, and how far the fingers are closed, 0 to 1. The fingers point where the forearm does, so the wrist only ever bends as far as the palm needs it to, and never more than Bend degrees: beyond that the palm turns along.

**Values**

| | |
|---|---|
| <code>Vector3 Palm { get; }</code> |  |
| <code>Vector3 Facing { get; }</code> |  |
| <code>float Curl { get; }</code> |  |
| <code>float Bend { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>OwnHand(Vector3 Palm, Vector3 Facing, float Curl = 0.15, float Bend = 70)</code> | Where one of somebody's own hands goes: the point its palm touches, which way the palm faces, and how far the fingers are closed, 0 to 1. The fingers point where the forearm does, so the wrist only ever bends as far as the palm needs it to, and never more than Bend degrees: beyond that the palm turns along. |


## RpNoclip

*class* based on <code>MoveMode</code>

Flying through everything, while IsNoclip is on. The owner flies, the others only see it.

**Values**

| | |
|---|---|
| <code>bool IsOn</code> |  |


## PlayerEffect

*enum*

Things an admin did to a player that clients need to show or obey.

| Value | |
|---|---|
| <code>None</code> |  |
| <code>Ragdoll</code> |  |
| <code>Kicked</code> | With Ragdoll: thrown as it starts. |
| <code>Dangling</code> | With Ragdoll: hung up by a foot. |
| <code>Jailed</code> |  |

## Pockets

*class (static)*

Things players have put away. The objects stay in the scene, switched off, so a half-used shipment comes back exactly as it went in. Only the host knows everybody's; each player is sent a list of their own.

**Values**

| | |
|---|---|
| <code>IReadOnlyList&lt;PocketItem&gt; Local { get; }</code> | On a client: what's in the local player's pocket, oldest first. Normally <code>[]</code>. |

**Methods**

| | |
|---|---|
| <code>void Open()</code> | On a client: show the pocket window. |
| <code>IReadOnlyList&lt;PocketItem&gt; ItemsOf(RpPlayer player)</code> | What a player has put away. The host can ask about anyone, a client only about themselves. |
| <code>int LimitOf(RpPlayer player)</code> | Any peer. How many things fit in somebody's pocket. None at all while the server has pockets at 0. |
| <code>bool Store(RpPlayer player, RpEntity entity)</code> | Host only. Put something away. Says why not, when not. |
| <code>bool Retrieve(RpPlayer player, Guid id)</code> | Host only. Take something out, in front of the player. |
| <code>void DropAll(RpPlayer player, Vector3 at)</code> | Host only. Empty the pocket onto the ground. |
| <code>void Destroy(RpPlayer player)</code> | Host only. Delete everything in the pocket. |
| <code>void Take(Guid id)</code> | On a client: ask to take something out. |
| <code>void PocketCommand(CommandContext ctx)</code> |  |

**Events**

| | |
|---|---|
| <code>Action OnChanged</code> | On a client: Local changed. |
