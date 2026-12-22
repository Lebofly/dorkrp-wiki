---
icon: lucide/box
description: What you can put in the world, and what's in it already.
---

# Things in the world

What you can put in the world, and what's in it already.

## RpEntity

*class* based on <code>Component</code>, <code>IPressable</code>, <code>IDamageable</code>

Base for everything players own in the world: printers, labs, shipments, dropped money, props, signs. Owned by the host on the network; OwnerSteamId says who it belongs to in the game. Override OnUse (runs on the host) for the use key.

**You can override**

| | |
|---|---|
| <code>bool CanPocket { get; }</code> | Can go in a pocket. |
| <code>bool CanBreak { get; }</code> | Takes damage and breaks. |
| <code>bool RemoveOnJobChange { get; }</code> | Removed when its owner changes to a job that can't buy it. |
| <code>string UsePrompt { get; }</code> | Text for the use prompt, or null for no prompt. |
| <code>string UseIcon { get; }</code> |  |
| <code>string UseDetail { get; }</code> |  |
| <code>protected void OnUse(RpPlayer player)</code> | Host only. A player pressed use on this. |
| <code>protected void OnBroken(RpPlayer attacker)</code> | Host only. Health ran out. The object is destroyed afterwards. |
| <code>protected Rotation Lying { get; }</code> | How it's turned when it comes into the world in front of someone. |

**Values**

| | |
|---|---|
| <code>ulong OwnerSteamId</code> |  |
| <code>string ItemId</code> | BuyDef id, when it was bought. |
| <code>string Title</code> | Normally <code>""</code>. |
| <code>float Health</code> | Normally <code>100</code>. |
| <code>int Price</code> | Sale price, 0 for not for sale. Set with /price. |
| <code>RpPlayer Owner { get; }</code> |  |
| <code>TimeSince TimeSinceSpawned { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static T Build&lt;T&gt;(Model model, string title, Color? tint = null, float scale = 1, float mass = 0)</code> | Host only. Makes a physics object with a model and an RpEntity. Not network spawned - call Spawn once it's set up. |
| <code>void Spawn(Vector3 position, Rotation rotation, RpPlayer owner = null)</code> | Host only. Put it in the world, owned by owner, and network it. |
| <code>void SpawnInFrontOf(RpPlayer player, float distance = 70)</code> | Host only. Put it on the ground in front of a player. |
| <code>static IEnumerable&lt;T&gt; OwnedBy&lt;T&gt;(RpPlayer player)</code> | Everything of a kind a player owns, including what's in pockets. Those are switched off: check Active to leave them out. |


## BoundsExtensions

*class (static)*

**Methods**

| | |
|---|---|
| <code>BBox SolidBounds(GameObject go)</code> | How much room a thing takes up. The engine's own answer counts what only this machine draws on it too, such as a light's beam, which can be as big as the room. |


## EconomyEntity

*class* based on <code>RpEntity</code>

Base for economy items. Handles "for sale" and makes sure one-off things are only used once.

**You can override**

| | |
|---|---|
| <code>protected string Prompt { get; }</code> | What using it does, when it isn't for sale. Null for no prompt. |
| <code>protected string PromptIcon { get; }</code> |  |
| <code>protected void Activate(RpPlayer player)</code> | Host only. A living, free player within reach pressed use, and it wasn't a purchase. |

**Values**

| | |
|---|---|
| <code>protected bool IsClaimed { get; }</code> | Already used up, sold off or merged: ignore it. |

**Methods**

| | |
|---|---|
| <code>protected bool Claim()</code> | Destroying an object waits for the end of the frame, so two presses in one frame would both count. True only for the first. |
| <code>void Discard()</code> | Host only. Sell nothing, break nothing: just take it out of the world. |


## Machine

*class* based on <code>EconomyEntity</code>

A machine that makes one thing at a time for money. The owner pays what it costs to make; anyone else pays the price set with /price, and the owner keeps the difference.

**You can override**

| | |
|---|---|
| <code>int BaseCost { get; }</code> |  |
| <code>string ProductName { get; }</code> |  |
| <code>protected float WorkSeconds { get; }</code> |  |
| <code>protected Vector3 Outlet { get; }</code> | Where finished things appear, local to the machine. |
| <code>int CostFor(RpPlayer player)</code> | What one costs this player. |
| <code>protected string WhyNot(RpPlayer player)</code> | Host only. Why this player can't have one, or null. |
| <code>protected RpEntity Make()</code> | Host only. Build the finished thing, not spawned yet. |
| <code>protected void WorkEffect()</code> | Runs on clients a couple of times a second while it works. |

**Values**

| | |
|---|---|
| <code>bool IsWorking { get; }</code> |  |


## MoneyPile

*class* based on <code>EconomyEntity</code>, <code>ICollisionListener</code>, <code>IKeepOnLeave</code>

Cash on the ground. Anyone can pick it up. Piles that touch join together.

**Values**

| | |
|---|---|
| <code>int Amount { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static MoneyPile Drop(Vector3 position, int amount, RpPlayer owner = null)</code> | Host only. Put cash in the world. It comes from nowhere: take it off the player first. Null if the amount isn't positive. |


## Cheque

*class* based on <code>EconomyEntity</code>, <code>IKeepOnLeave</code>

Money promised to one player. Only they can cash it. The writer can tear it up and get the money back.

**Values**

| | |
|---|---|
| <code>int Amount { get; }</code> |  |
| <code>ulong RecipientSteamId { get; }</code> |  |
| <code>string RecipientName { get; }</code> | Normally <code>""</code>. |
| <code>string WriterName { get; }</code> | Normally <code>""</code>. |

**Methods**

| | |
|---|---|
| <code>static Cheque Write(RpPlayer writer, RpPlayer recipient, int amount)</code> | Host only. Takes the money and puts the cheque in front of the writer. Null if they can't afford it. |


## Shipment

*class* based on <code>EconomyEntity</code>, <code>IStockCrate</code>

A crate of one kind of weapon. Each use takes one out; it's gone when it's empty.

**Values**

| | |
|---|---|
| <code>const int MaxCount</code> | The most a crate can hold. <code>50</code> |
| <code>string WeaponId { get; }</code> | Normally <code>""</code>. |
| <code>int Count { get; }</code> |  |
| <code>CrateKind Kind { get; }</code> | The kind of crate it is. |
| <code>WeaponDef Weapon { get; }</code> |  |
| <code>string ContentsName { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static Shipment Create(string weaponId, int count)</code> | Host only. Build one, not spawned yet. Null for an unknown weapon. |
| <code>static void Split(CommandContext ctx)</code> |  |
| <code>static void Make(CommandContext ctx)</code> |  |


## FoodItem

*class* based on <code>EconomyEntity</code>

Something to eat. Anyone can, unless it has a price on it.

**Values**

| | |
|---|---|
| <code>int Nutrition { get; }</code> | Hunger it takes away, out of 100. |
| <code>int Healing { get; }</code> | Health it gives back. |
| <code>bool IsMeal { get; }</code> | Came out of a microwave; those are limited by RpConfig.MaxFoods. |

**Methods**

| | |
|---|---|
| <code>static FoodItem Create(string name, Model model, int nutrition, int healing = 0, float scale = 1, bool isMeal = false)</code> | Host only. Build one, not spawned yet. |


## MoneyPrinter

*class* based on <code>EconomyEntity</code>

Prints cash on a timer. Now and then it overheats: it smokes first and can be cooled down by using it, then it burns, then it blows up. Police are paid for wrecking one that isn't theirs.

**Values**

| | |
|---|---|
| <code>bool IsPrinting { get; }</code> |  |
| <code>bool IsSmoking { get; }</code> | Overheating, and can still be saved. |
| <code>bool IsBurning { get; }</code> |  |
| <code>long TotalPrinted { get; }</code> |  |
| <code>int Tier { get; }</code> | 1 to 3. Better ones print more at once, take more damage, and earn the police more. Normally <code>1</code>. |
| <code>const int Tiers</code> | <code>3</code> |

**Methods**

| | |
|---|---|
| <code>static float Worth(int tier)</code> | How much more than a basic one it prints. |
| <code>static MoneyPrinter Create(int tier = 1)</code> | Host only. Build one, not spawned yet. |
| <code>void Overheat()</code> | Host only. Start smoking. Using it in time stops it. |
| <code>void CatchFire()</code> | Host only. Past saving: burns for a while, then explodes. |
| <code>void Extinguish()</code> | Host only. Put the fire out, for admins. |


## TipJar

*class* based on <code>EconomyEntity</code>

Takes tips for its owner and shows how much it has made and who gave.

**Values**

| | |
|---|---|
| <code>int Total { get; }</code> |  |
| <code>NetList&lt;string&gt; Donors { get; }</code> | Newest first: "Sam $50". |

**Methods**

| | |
|---|---|
| <code>static TipJar Create()</code> |  |
| <code>bool Tip(RpPlayer player, int amount)</code> | Host only. The money goes straight to the owner; the jar only keeps count. |
| <code>static void TipCommand(CommandContext ctx)</code> |  |


## IKeepOnLeave

*interface*

Stays in the world when its owner leaves.


## ISellsProduct

*interface*

Something that sells what it makes rather than itself. /price sets what customers pay each time.

**To fill in**

| | |
|---|---|
| <code>int BaseCost { get; }</code> | What one costs to make. The price can't go below this. |
| <code>string ProductName { get; }</code> |  |


## IStockCrate

*interface*

Holds a number of the same thing, and gives them out one by one. A stock box counts and sells what's in it.

**To fill in**

| | |
|---|---|
| <code>int Count { get; }</code> |  |
| <code>string ContentsName { get; }</code> |  |
| <code>Model ContentsModel { get; }</code> | What one looks like in a window. |
| <code>RpEntity TakeOne()</code> | Host only. One of them, not spawned yet, or null. The crate goes when that was the last. |


## ICrackable

*interface*

Something with a combination lock that a vault cracking kit (weapon id "vault\_kit") can open: a safe, a vault door, the bank's vault. The kit looks for this and nothing else, so addons can make new things to crack without knowing each other. Put it on a component on the object, or on a parent of what gets hit. A lockpick and a ram do nothing to it.

**To fill in**

| | |
|---|---|
| <code>RpPlayer CrackOwner { get; }</code> | Whose it is, or null for nobody's. |
| <code>int CrackLevel { get; }</code> | Any peer. How hard it is: 1 is a small home safe, 3 a vault door, 5 the bank. |
| <code>string WhyNotCrack(RpPlayer by)</code> | Any peer. Why this player can't work on it right now, or null when they can. |
| <code>void OnCrackStarted(RpPlayer by)</code> | Host only. Somebody has started on it. The place for an alarm. |
| <code>void OnCrackFailed(RpPlayer by)</code> | Host only. They made a mistake that makes noise, or gave up. |
| <code>void OnCracked(RpPlayer by)</code> | Host only. The kit is done: open up. Range and permission were already checked. |


## IForceable

*interface*

Something without a lock of its own that tools can break into: keypads, fading doors. Doors and vehicles are IKeyed instead. Put it on a component on the object (or a parent of what gets hit).

**To fill in**

| | |
|---|---|
| <code>RpPlayer ForceOwner { get; }</code> | Whose property this is. A battering ram needs a warrant or wanted level on them. Null for nobody's. |
| <code>bool CanForce(RpPlayer by, ForceMethod method)</code> | Any peer. Whether this kind of tool does anything here right now. |
| <code>void Force(RpPlayer by, ForceMethod method)</code> | Host only. The tool finished: open up. Timing, range and permission were already checked. |


## ForceMethod

*enum*

Values: <code>Lockpick</code>, <code>Ram</code>, <code>KeypadCracker</code>

## RpProp

*class* based on <code>RpEntity</code>, <code>IForceable</code>, <code>IWired</code>

A spawned prop. Nobody can break or pocket it; tools change how it looks and can make it a fading door.

**Values**

| | |
|---|---|
| <code>string ModelId</code> | The package ident or model path it was spawned with. Normally <code>""</code>. |
| <code>Color Tint</code> | Normally <code>Color.White</code>. |
| <code>string MaterialId</code> | An id from BuildMaterials, or empty for the model's own. Normally <code>""</code>. |
| <code>bool IsGhost { get; }</code> | See-through and lets players pass: it's being carried, or somebody is standing in it. |
| <code>bool IsFrozen { get; }</code> |  |
| <code>bool IsFadingDoor { get; }</code> |  |
| <code>bool IsFaded { get; }</code> | A fading door that is open right now. |
| <code>string FadeKey { get; }</code> | The key its owner can press to open it. Empty for none. Normally <code>""</code>. |
| <code>Rigidbody Body { get; }</code> |  |
| <code>ModelRenderer Renderer { get; }</code> |  |
| <code>int Holders</code> | Host only. How many physguns and hands are carrying it. |

**Methods**

| | |
|---|---|
| <code>void SetFrozen(bool frozen)</code> | Host only. Freeze or let go. An open fading door stays frozen, or it would fall out of the world. |
| <code>void UpdateGhost()</code> | Host only. It was just put somewhere or let go: ghost it until everybody is clear of it. |
| <code>void MoveTo(Transform at)</code> | Host only. Put it somewhere else at once, without sliding there on other people's screens. |
| <code>void SetScale(Vector3 scale)</code> | Host only. Change its size, keeping its mass and joints in step. The caller has checked the rules. |
| <code>void ApplyMass()</code> |  |
| <code>void MakeFadingDoor(float openTime, bool toggle, bool startsOpen, string key)</code> | Host only. |
| <code>void RemoveFadingDoor()</code> | Host only. |
| <code>void Trigger(float seconds = -1)</code> | Host only. A keypad or its key set it off. seconds below zero uses the door's own settings. |
| <code>void PressKey()</code> | The owner pressed the door's key. |


## Props

*class (static)*

Everything that puts a free thing in the world on a player's behalf. Host only. The menu, the toolgun and the duplicator all end up here, and here is where BuildRules is applied.

**Methods**

| | |
|---|---|
| <code>Task&lt;RpProp&gt; Spawn(RpPlayer player, string modelOrIdent, Transform? at = null)</code> | Host only. Spawn a prop where the player is looking, or at at. Tells the player why not. Null when it wasn't allowed or couldn't be loaded. |
| <code>RpProp Copy(RpPlayer player, RpProp source, Transform at, out string reason)</code> | Host only. Another of a prop that's already here, for tools that copy. Same checks, without the wait for the model. |
| <code>Transform PlaceOn(Model model, Vector3 scale, Vector3 point, Vector3 normal, Rotation rotation)</code> | A transform that rests the model's bounds on a surface, centred on the point. |
| <code>RpEntity SpawnItem(RpPlayer player, BuyDef item)</code> | Host only. Make an entity or vehicle from the shop list without paying. |
| <code>bool SpawnWeapon(RpPlayer player, string weaponId)</code> | Host only. |
| <code>int RemoveAll(RpPlayer player)</code> | Host only. Remove everything a player built. Bought things are left alone. |
| <code>int RemoveAll(ulong steamId)</code> | Host only. For someone who may have left. |
| <code>int RemoveAll()</code> | Host only. Remove everything anybody built. |
| <code>int FreezeAll()</code> | Host only. Freeze every prop on the map, for when the server is struggling. |


## PropDef

*record*

A model players can spawn from the props tab.

**Values**

| | |
|---|---|
| <code>string Ident { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>string Category { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>PropDef(string Ident, string Name, string Category)</code> | A model players can spawn from the props tab. |
