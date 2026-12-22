---
icon: lucide/car
description: Making something to drive.
---

# Vehicles

Making something to drive.

## VehicleDef

*record*

A vehicle people can buy. Register one with Add from a [Content] method, on every peer: That is all it takes: the shop, keys, ownership, limits, tax, lockpick and ram work on it from then on. Positions are in units from the vehicle's origin, which is on the ground in the middle: x forward, y left, z up.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>string Description { get; }</code> | Normally <code>""</code>. |
| <code>int Price { get; }</code> |  |
| <code>int Max { get; }</code> | Most of this one per player. 0 for no limit besides MaxVehicles. Normally <code>1</code>. |
| <code>string[] Jobs { get; }</code> | Job ids that may buy it. Empty for everyone. Normally <code>[]</code>. |
| <code>JobFlags Powers { get; }</code> | Jobs with any of these powers may buy it too. Only counts when Jobs isn't empty. |
| <code>string Group { get; }</code> | A GroupDef whose members all have a key to it, on top of whoever bought it. "police" for a patrol car. Normally <code>""</code>. |
| <code>string Icon { get; }</code> | Normally <code>"directions&#95;car"</code>. |
| <code>int SortOrder { get; }</code> | Normally <code>100</code>. |
| <code>string Model { get; }</code> | A model with its own collision. |
| <code>string Prefab { get; }</code> | A prefab, when one model isn't enough. Renderers and colliders only: the rest is added here. |
| <code>Action&lt;GameObject&gt; Build { get; }</code> | Adds renderers and colliders to an object. |
| <code>Vector3 BodyOffset { get; }</code> | Where the model or prefab goes, if its origin isn't on the ground in the middle. |
| <code>Color Tint { get; }</code> | Normally <code>Color.White</code>. |
| <code>BBox? Bounds { get; }</code> | The space it takes up, for finding somewhere to put it. Null to go by the model. |
| <code>SeatDef[] Seats { get; }</code> | The first one drives. |
| <code>WheelDef[] Wheels { get; }</code> | In pairs, left then right. |
| <code>float Mass { get; }</code> | Kilograms. Normally <code>1100</code>. |
| <code>float Horsepower { get; }</code> | Normally <code>110</code>. |
| <code>float TopSpeed { get; }</code> | Miles per hour. Normally <code>45</code>. |
| <code>float ReverseSpeed { get; }</code> | Normally <code>12</code>. |
| <code>float SteerAngle { get; }</code> | Degrees the front wheels turn when it's slow. They turn less the faster it goes. Normally <code>34</code>. |
| <code>float Grip { get; }</code> | 1 is an ordinary road tyre. More than about 1.4 tips tall vehicles over in corners. Normally <code>1.1f</code>. |
| <code>float MaxDriveAccel { get; }</code> | Most acceleration as a fraction of gravity. Higher values pull away harder and spin tyres on launch. Normally <code>0.55f</code>. |
| <code>float SteerRate { get; }</code> | Degrees a second the front wheels turn in. They straighten faster than this. Normally <code>100</code>. |
| <code>float HighSpeedSteer { get; }</code> | How far the front wheels may turn at speed relative to Grip. Above 1 lets you throw it into corners. Normally <code>0.75f</code>. |
| <code>float RearGripScale { get; }</code> | Rear axle grip relative to Grip. Below 1 makes it livelier into corners. Normally <code>1</code>. |
| <code>bool ArcadeDrift { get; }</code> | Space + gas kicks the tail out into a controlled power-slide that charges a mini-turbo boost on exit. |
| <code>float DriftRearGrip { get; }</code> | Rear lateral grip multiplier while drifting. Normally <code>0.46f</code>. |
| <code>float DriftBoost { get; }</code> | Extra top-speed fraction on a full drift mini-turbo release. Normally <code>0.18f</code>. |
| <code>bool Burnout { get; }</code> | W+S or low-speed W+Space holds the nose and spins the rear tyres (steer to do donuts). |
| <code>bool TyreSmoke { get; }</code> | Tyre smoke, dark rubber skidmarks and drift sparks. |
| <code>Vector3? Exhaust { get; }</code> | Local exhaust tip position for backfire puffs, or null for none. |
| <code>float Suspension { get; }</code> | Units the wheels travel from fully up to fully down. Normally <code>8</code>. |
| <code>Vector3? MassCenter { get; }</code> | The balance point. Null for low down between the wheels, which keeps it on them. |
| <code>float Health { get; }</code> | Damage it takes before it's gone. Normally <code>800</code>. |
| <code>string IdleSound { get; }</code> | Looping low-RPM idle sound, crossfaded into EngineSound as revs climb. Empty for none. Normally <code>""</code>. |
| <code>string EngineSound { get; }</code> | A looping sound, played higher the faster it goes. Empty for none. Normally <code>""</code>. |
| <code>string SkidSound { get; }</code> | Looping tyre screech played while drifting, skidding or burning out. Empty for none. Normally <code>""</code>. |
| <code>string BackfireSound { get; }</code> | One-shot exhaust pop on drift-boost release or hard lift-off. Empty for none. Normally <code>""</code>. |
| <code>string BumpSound { get; }</code> | One-shot impact sound when bumping walls or other vehicles. Empty for none. Normally <code>""</code>. |
| <code>BBox Space { get; }</code> |  |


## SeatDef

*record*

Where someone sits. The position is where the feet of a standing person would be, on the floor of the vehicle.

**Values**

| | |
|---|---|
| <code>Vector3 Position { get; }</code> |  |
| <code>float Yaw { get; }</code> | Which way it faces. 0 is forward. |
| <code>Vector3 Eyes { get; }</code> | From Position to the eyes. Normally <code>new( -11, 0, 43 )</code>. |
| <code>float Height { get; }</code> | Raises or lowers the sitting pose, -1 to 1. |
| <code>Vector3? Exit { get; }</code> | Where they get out, if not at the nearest side. |

**Methods**

| | |
|---|---|
| <code>SeatDef(Vector3 Position)</code> | Where someone sits. The position is where the feet of a standing person would be, on the floor of the vehicle. |


## WheelDef

*record*

A wheel. The position is its middle when the vehicle stands still.

**Values**

| | |
|---|---|
| <code>Vector3 Position { get; }</code> |  |
| <code>float Radius { get; }</code> |  |
| <code>float Width { get; }</code> | Normally <code>8</code>. |
| <code>bool Steers { get; }</code> |  |
| <code>bool Drives { get; }</code> | Normally <code>true</code>. |
| <code>string Model { get; }</code> | Null when the wheels are part of the body, or for Build. |
| <code>Action&lt;GameObject&gt; Build { get; }</code> | Adds renderers to an object that steers and rolls. Its y axis is the axle. |

**Methods**

| | |
|---|---|
| <code>WheelDef(Vector3 Position, float Radius)</code> | A wheel. The position is its middle when the vehicle stands still. |
| <code>static WheelDef[] Four(float front, float rear, float side, float radius, float width = 8, string model = null, Action&lt;GameObject&gt; build = null)</code> | Two axles, with the front one steering. |


## VehicleDrive

*class* based on <code>Component</code>, <code>ICollisionListener</code>, <code>ICameraModifier</code>

Moves an RpVehicle: springs, tyres, engine, brakes, steering, arcade RWD drifting and burnouts. The host does the physics from what the driver holds down, and everyone else sees and hears the result. The numbers come from the VehicleDef.

**Values**

| | |
|---|---|
| <code>float Steer { get; }</code> | Degrees the front wheels are turned, left is positive. |
| <code>float Speed { get; }</code> | Units per second, backwards is negative. |
| <code>float Rpm { get; }</code> | 0 at idle, 1 at top revs, up to 1.25 on boost or burnout redline. |
| <code>float Throttle { get; }</code> | 0 to 1 throttle load. |
| <code>float Slip { get; }</code> | 0 to 1 rear tyre sliding or burnout intensity, for smoke, skidmarks and tyre screech. |
| <code>float RearWheelSpeed { get; }</code> | Visual rolling speed of driven wheels in units per second (locks on handbrake, spins fast on burnouts/drifts). |
| <code>float DriftCharge { get; }</code> | 0 to 1 drift mini-turbo charge (0.45+ tier 1, 0.95+ tier 2). |
| <code>float DriftAngle { get; }</code> | Signed drift slip angle in degrees, positive when drifting left (rear swung right). |
| <code>bool IsDrifting { get; }</code> |  |
| <code>bool IsBurningOut { get; }</code> |  |
| <code>bool IsBoosting { get; }</code> |  |
| <code>int BoostCount { get; }</code> | Goes up on every drift-boost launch or high-RPM exhaust pop. |
| <code>bool IsHeld</code> | Host only. Locked on the starting grid: steering, revving and grid burnouts still work. |
| <code>float Mph { get; }</code> |  |


## Vehicles

*class (static)*

Every kind of vehicle, what players own of them, and putting new ones in the world.

**Methods**

| | |
|---|---|
| <code>VehicleDef Get(string id)</code> |  |
| <code>void Add(VehicleDef def, bool inShop = true)</code> | From a [Content] method only. Without inShop nobody can buy one, but Build works. |
| <code>string WhyNot(RpPlayer player)</code> | Host only. Why a player can't have another vehicle, or null. |
| <code>IEnumerable&lt;RpVehicle&gt; OwnedBy(RpPlayer player)</code> |  |
| <code>int CountTaxed(RpPlayer player)</code> | How many of a player's vehicles count for property tax. |
| <code>int SellAll(RpPlayer player)</code> | Host only. Sell all of a player's vehicles and pay them for it. Returns how many. |
| <code>RpVehicle Build(VehicleDef def, RpPlayer buyer = null)</code> | Host only. Puts one together, ready for Spawn. With a buyer, it moves to open ground near them when it doesn't fit where it's spawned. |
| <code>bool FindSpot(RpPlayer player, BBox space, GameObject ignore, out Transform spot)</code> | Host only. Open, fairly level ground near a player that a vehicle fits on. |
| <code>bool Fits(Scene scene, BBox space, Transform at, GameObject ignore)</code> | Nothing and nobody in the way. The bottom of the box is left out, so a slope or a kerb is fine. |


## RpVehicle

*class* based on <code>RpEntity</code>, <code>IKeyed</code>

A vehicle in the world: who owns it, who has keys, and who is in it. VehicleDrive moves it. Made from a VehicleDef by Build.

**Values**

| | |
|---|---|
| <code>string DefId</code> | Normally <code>""</code>. |
| <code>string SignText { get; }</code> | The name its owner gave it, or "". Title is what kind of vehicle it is. Normally <code>""</code>. |
| <code>string OwnerName { get; }</code> | Normally <code>""</code>. |
| <code>NetList&lt;ulong&gt; CoOwners</code> |  |
| <code>string GroupId</code> | Normally <code>""</code>. |
| <code>bool Ownable</code> | Normally <code>true</code>. |
| <code>bool IsLocked { get; }</code> |  |
| <code>int Value</code> | What buying it costs, while nobody owns it. |
| <code>int Paid { get; }</code> | What was paid for it. 0 when it was given away. |
| <code>VehicleDef Def { get; }</code> |  |
| <code>TimeUntil Jammed { get; }</code> | Host only. Forced open: it can't be locked again until this runs out. |
| <code>RpPlayer PlaceFor</code> | Host only. Find it a place near this player if it doesn't fit where it spawns. |
| <code>IEnumerable&lt;VehicleSeat&gt; Seats { get; }</code> |  |
| <code>IEnumerable&lt;RpPlayer&gt; Occupants { get; }</code> |  |
| <code>bool IsOccupied { get; }</code> |  |
| <code>RpPlayer Driver { get; }</code> |  |
| <code>bool IsTippedOver { get; }</code> | On its side or its roof. |
| <code>string Label { get; }</code> |  |
| <code>Vector3 Center { get; }</code> |  |
| <code>float KeyReach { get; }</code> |  |
| <code>bool IsOwned { get; }</code> |  |
| <code>int Cost { get; }</code> |  |
| <code>int SellPrice { get; }</code> | Two thirds of what was paid, as with doors. |
| <code>string Status { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static RpVehicle Of(RpPlayer player)</code> | The vehicle a player is sitting in, or null. |
| <code>static bool IsSeated(RpPlayer player)</code> |  |
| <code>static bool Eject(RpPlayer player)</code> | Host only. Take a player out of whatever they're sitting in. Safe to call on anyone; true when they were in something. |
| <code>void EjectAll()</code> | Host only. |
| <code>bool MayEnter(RpPlayer player, out string why)</code> | Whether this player can get in, apart from there being a free seat. A lock doesn't stop those with a key. |
| <code>void LeaveRpc()</code> | The local player wants out. They always can, locked or not. |
| <code>bool IsOwner(RpPlayer player)</code> |  |
| <code>bool IsCoOwner(RpPlayer player)</code> |  |
| <code>bool CanUse(RpPlayer player)</code> |  |
| <code>bool Buy(RpPlayer player)</code> | Host only. Buy one that's standing around without an owner. New ones come from Buy. |
| <code>bool Sell(RpPlayer player)</code> |  |
| <code>bool Sell(RpPlayer player, bool quiet)</code> | Host only. The owner gets two thirds back. One from the shop goes back there, and any other is left for the next owner. quiet is for a sale the owner didn't ask for. |
| <code>void SetOwner(RpPlayer player)</code> |  |
| <code>void Release()</code> |  |
| <code>bool AddCoOwner(RpPlayer player)</code> |  |
| <code>bool RemoveCoOwner(ulong steamId)</code> |  |
| <code>void SetTitle(string title)</code> |  |
| <code>void SetGroup(string group)</code> |  |
| <code>void SetOwnable(bool ownable)</code> |  |
| <code>void SetLocked(bool locked)</code> |  |
| <code>void ForceOpen(RpPlayer by, bool violent = false)</code> |  |
| <code>void Knock()</code> |  |


## VehicleSeat

*class* based on <code>BaseChair</code>

A seat in an RpVehicle. The sitting itself is the engine's chair; who may sit, and where they get out, is decided here.

**Values**

| | |
|---|---|
| <code>int Index</code> | 0 drives. |
| <code>Vector3 UsualExit</code> | Where people get out when there's room, from the vehicle's origin. |
| <code>bool IsDriver { get; }</code> |  |
| <code>RpVehicle Vehicle { get; }</code> |  |
| <code>RpPlayer Player { get; }</code> |  |
| <code>bool IsFree { get; }</code> | Nobody is in it. On the host, nobody is about to be either. |

**Methods**

| | |
|---|---|
| <code>static VehicleSeat Of(RpPlayer player)</code> | The seat a player is in, or null. |
| <code>void Seat(RpPlayer player)</code> | Host only. Whoever calls this has checked that they may. |
| <code>bool PutOut()</code> | Host only. Stand whoever is in it somewhere they fit. |
