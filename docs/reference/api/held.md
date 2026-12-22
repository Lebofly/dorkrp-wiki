---
icon: lucide/hand
description: Weapons and tools in somebody's hands.
---

# Things to hold

Weapons and tools in somebody's hands.

## RpWeapon

*class* based on <code>BaseCombatWeapon</code>

Base of every DorkRP weapon and tool. Adds what the engine's weapon leaves to prefabs: first person and world models put together from code on each peer, and checks for requests arriving at the host.

**You can override**

| | |
|---|---|
| <code>protected void OnBlocked()</code> | On the owner, each frame the weapon can't be used: a menu is open, or the holder is restrained. |
| <code>protected bool BuildViewModel(GameObject root)</code> | Fill in the first person model. Return false for none. |
| <code>protected bool BuildWorldModel(GameObject root)</code> | Fill in the model in the holder's hand. Return false for none. |
| <code>protected Vector3 ViewOffset { get; }</code> | Extra offset of the first person model: forward, left, up. |
| <code>protected Angles ViewTilt { get; }</code> |  |
| <code>protected float Steadiness { get; }</code> | 0 to 1. How much steadier than usual it's held, so that sights stay on what they point at. |

**Values**

| | |
|---|---|
| <code>RpPlayer Player { get; }</code> | Who is carrying this, or null. |

**Methods**

| | |
|---|---|
| <code>static bool CanAct(RpPlayer player)</code> | Alive, awake and not restrained. |
| <code>protected bool FromHolder(out RpPlayer player)</code> | Host only, inside an RPC: it was sent by the player holding this, and they're able to use it. |
| <code>protected void PlayForAll(string sound, Vector3? at = null, float pitch = 1, float volume = 1)</code> | Host only. Everyone hears a sound at the holder, or at a position. A lower volume doesn't carry as far either. |


## HeldTool

*class* based on <code>RpWeapon</code>

Anything carried that isn't a gun. The owner asks with an RPC; the host checks and does it.

**You can override**

| | |
|---|---|
| <code>protected ToolLook Look { get; }</code> | Null when there's nothing to see. |

**Values**

| | |
|---|---|
| <code>protected float SinceSwing { get; }</code> | On the owner: how long ago it was last swung. |

**Methods**

| | |
|---|---|
| <code>static T Build&lt;T&gt;(string name, float delay = 0.5, bool automatic = false, string sound = null, Action&lt;T&gt; setup = null)</code> | Host only. A tool ready for Give. |
| <code>protected RpPlayer PlayerInFront(float reach)</code> | On the owner: the player in front. |
| <code>static protected bool InReach(RpPlayer me, RpPlayer target, float reach, float facing = 0.35)</code> | Host only. Close enough, in front, and nothing in between. Allows for both having moved a little since. |
| <code>protected void Swing()</code> | On the owner: swing it, and let everyone else see. |
| <code>static Transform ViewTransform(CameraComponent camera)</code> | The final view used by FirstPersonArm. Addon scripts can't read CameraView.Transform directly. |
| <code>static ToolModel BuildView(GameObject root, ToolLook look)</code> |  |
| <code>static protected ModelRenderer Part(GameObject root, string name, string model, Vector3 position = default(Vector3))</code> | One of our own models as a part of a tool, from build/economy. |


## TimedTool

*class* based on <code>HeldTool</code>

A tool that takes a while. The host runs the clock, and stops when the holder walks off, looks away, puts it down, is hurt too badly or gets arrested.

**You can override**

| | |
|---|---|
| <code>protected bool CanContinue(RpPlayer player)</code> | Host only. Still in reach, still being looked at, still worth doing. Checked several times a second. |
| <code>protected void OnFinished(RpPlayer player)</code> | Host only. The time is up. |
| <code>protected void OnTick(RpPlayer player)</code> | Host only. About once a second, for noise. |
| <code>protected string CancelText { get; }</code> |  |

**Values**

| | |
|---|---|
| <code>bool IsWorking { get; }</code> |  |
| <code>string WorkLabel { get; }</code> | Normally <code>""</code>. |
| <code>float WorkTime { get; }</code> |  |
| <code>TimeUntil WorkEnds { get; }</code> |  |
| <code>float WorkFraction { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>protected bool Begin(RpPlayer player, string label, float seconds)</code> | Host only. |
| <code>protected void Stop(string why = null)</code> | Host only. |


## ToolProgress

*record*

How far along the local player is with a lockpick, cracker or search. if ( ToolProgress.Local is { Active: true } p )

**Values**

| | |
|---|---|
| <code>bool Active { get; }</code> |  |
| <code>string Label { get; }</code> |  |
| <code>float Fraction { get; }</code> |  |
| <code>static ToolProgress Local { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>ToolProgress(bool Active, string Label, float Fraction)</code> | How far along the local player is with a lockpick, cracker or search. if ( ToolProgress.Local is { Active: true } p ) |
| <code>static ToolProgress Of(RpPlayer player)</code> | The same for anyone: it's synced to everybody. |


## ToolModel

*class* based on <code>BaseWeaponModel</code>

The model of a tool: plays the swing.

**Values**

| | |
|---|---|
| <code>TimeSince SinceSwing { get; }</code> | Normally <code>10</code>. |


## ToolLook

*record*

How a tool without its own animated model is shown.

**Values**

| | |
|---|---|
| <code>Func&lt;Model&gt; Model { get; }</code> | One model. For something made of several parts, set Build as well or instead. |
| <code>Action&lt;GameObject&gt; Build { get; }</code> | Adds the parts to an object. |
| <code>Action&lt;GameObject&gt; BuildView { get; }</code> | The same for the first person model, when that has other parts. |
| <code>Color Tint { get; }</code> | Normally <code>Color.White</code>. |
| <code>float Scale { get; }</code> | Normally <code>1</code>. |
| <code>bool Arms { get; }</code> | Swung by a pair of arms, rather than held in front of the camera. |
| <code>Vector3 ViewPosition { get; }</code> | Forward, left and up from the eyes. With Arms, from the grip. |
| <code>Angles ViewAngles { get; }</code> |  |
| <code>Vector3 HandPosition { get; }</code> | From the right hand. |
| <code>Angles HandAngles { get; }</code> |  |
| <code>string HoldType { get; }</code> | Normally <code>"item"</code>. |
| <code>Vector3? Handle { get; }</code> | The middle of its handle, when it's carried by that with the arm down. Replaces where it is in the hand. |
| <code>bool TwoHanded { get; }</code> |  |
| <code>HandGrip[] Grips { get; }</code> | The hands that hold it, in its own space. They replace where it is in the hand. Normally <code>[]</code>. |
| <code>HandGrip[] BodyGrips { get; }</code> | The same for the body others see, when its arms come from somewhere else. Null for Grips. |
| <code>Transform? Carried { get; }</code> | Where it's carried, from between the feet of somebody standing, and the arms reach for it. Null to have it follow the right hand. |
| <code>bool HeldFlat { get; }</code> | Held like a phone, with its front along X to the holder. |
| <code>Vector3 FlatOffset { get; }</code> | With HeldFlat: how far the hand is from where it would be on a phone. |


## HandGrip

*record*

A hand round part of a tool: where the wrist is in the tool's own space, and how far the fingers are closed.

**Values**

| | |
|---|---|
| <code>bool Right { get; }</code> |  |
| <code>Transform Wrist { get; }</code> |  |
| <code>float Curl { get; }</code> |  |
| <code>IReadOnlyDictionary&lt;string, Angles&gt; FingerTurns { get; }</code> | For a grip with individual fingers, the turns from each bone's rest pose, as on the phone and cards. |

**Methods**

| | |
|---|---|
| <code>HandGrip(bool Right, Transform Wrist, float Curl)</code> | A hand round part of a tool: where the wrist is in the tool's own space, and how far the fingers are closed. |
| <code>static HandGrip Round(bool right, Vector3 middle, Vector3 fingers, Vector3 thumb, float curl = 0.8)</code> | Round a handle: its middle, which way the fingers go from the wrist, and which way along it the thumb is. |
| <code>void Close(SkinnedModelRenderer body, HeldBones bones)</code> | Close the fingers of the body others see. |


## RpGun

*class* based on <code>RpWeapon</code>

Every firearm. Firing, reloading and hits are the engine's; GunSpec has the numbers.

**Values**

| | |
|---|---|
| <code>string SpecId</code> |  |
| <code>GunSpec Spec { get; }</code> |  |
| <code>bool IsAiming { get; }</code> | Secondary is held and the sights are up. Only known to the holder. |
| <code>bool IsScoped { get; }</code> | Looking down the scope. Only known to the holder. |
| <code>const float AimWalk</code> | How fast the holder walks while aiming, next to normal. <code>0.55</code> |

**Methods**

| | |
|---|---|
| <code>static RpGun Build(GunSpec spec)</code> | Host only. A gun ready for Give. |


## GunSpec

*record*

Everything that makes one gun different from another.

**Values**

| | |
|---|---|
| <code>string Id { get; }</code> |  |
| <code>string Name { get; }</code> |  |
| <code>int Slot { get; }</code> | Normally <code>3</code>. |
| <code>int SlotOrder { get; }</code> |  |
| <code>string Icon { get; }</code> | Normally <code>"gps&#95;fixed"</code>. |
| <code>string Ammo { get; }</code> | Shop id of the ammo it takes. |
| <code>float Damage { get; }</code> | Normally <code>12</code>. |
| <code>int Pellets { get; }</code> | Normally <code>1</code>. |
| <code>float Range { get; }</code> | Normally <code>6000</code>. |
| <code>float Force { get; }</code> | Normally <code>2500</code>. |
| <code>float Spread { get; }</code> | Degrees, standing still. Normally <code>0.4f</code>. |
| <code>float SpreadGrowth { get; }</code> | Degrees added right after a shot, shrinking over SpreadRecovery seconds. Normally <code>1.5f</code>. |
| <code>float SpreadRecovery { get; }</code> | Normally <code>0.3f</code>. |
| <code>float Recoil { get; }</code> | Degrees the view kicks up per shot. Normally <code>0.6f</code>. |
| <code>int Clip { get; }</code> | Normally <code>30</code>. |
| <code>float Delay { get; }</code> | Normally <code>0.1f</code>. |
| <code>bool Automatic { get; }</code> |  |
| <code>float Deploy { get; }</code> | Normally <code>0.5f</code>. |
| <code>float Reload { get; }</code> | Normally <code>2</code>. |
| <code>float ReloadClip { get; }</code> | Length of the reload animation, to fit it to Reload. Normally <code>2</code>. |
| <code>bool ShellByShell { get; }</code> | Loaded one round at a time. |
| <code>float ScopeFov { get; }</code> | Field of view down the scope. 0 for no scope. |
| <code>float AimSpread { get; }</code> | How much of its spread is left while aiming. Normally <code>0.25f</code>. |
| <code>float AimZoom { get; }</code> | How much of the view is left while aiming, for guns without a scope. Normally <code>0.8f</code>. |
| <code>Vector3 AimOffset { get; }</code> | Moves the first person model while aiming, where the animation doesn't quite line the sights up: forward, left, up. |
| <code>bool Bolt { get; }</code> | Worked by hand after each shot. |
| <code>Func&lt;Model&gt; ViewModel { get; }</code> |  |
| <code>Func&lt;Model&gt; WorldModel { get; }</code> |  |
| <code>string HoldType { get; }</code> | Normally <code>"rifle"</code>. |
| <code>Vector3 HandPosition { get; }</code> |  |
| <code>Rotation HandRotation { get; }</code> | Normally <code>Rotation.Identity</code>. |
| <code>Func&lt;SoundEvent&gt; Sound { get; }</code> |  |
| <code>string MagOut { get; }</code> | Normally <code>WeaponSounds.RifleMagOut</code>. |
| <code>string MagIn { get; }</code> | Normally <code>WeaponSounds.RifleMagIn</code>. |
| <code>static IReadOnlyDictionary&lt;string, GunSpec&gt; All { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static GunSpec Get(string id)</code> |  |


## WeaponFactory

*class (static)*

Moves weapons between inventories and the world.

**Methods**

| | |
|---|---|
| <code>DroppedWeapon Create(string weaponId, int clip = -1, int reserve = 0)</code> | Host only. A weapon for the world. Call Spawn or SpawnInFrontOf next. Null for an unknown id. |
| <code>bool Give(RpPlayer player, string weaponId, int clip = -1, int reserve = 0)</code> | Host only. Give a weapon with a set number of rounds: clip in it (-1 for full) and reserve loose ones. Without this, a gun given to somebody with no ammo brings two magazines. |
| <code>bool CanDrop(RpPlayer player, string weaponId, out string why)</code> | Job weapons can't be dropped, or every respawn would put another one on the street. |
| <code>DroppedWeapon Drop(RpPlayer player, BaseInventoryItem item, out string why)</code> | Host only. Drop a carried weapon in front of the player, with its rounds. |
| <code>void DropCommand(CommandContext ctx)</code> |  |


## DroppedWeapon

*class* based on <code>RpEntity</code>

A weapon lying in the world: bought, made or dropped. Use it to pick it up, with the rounds it had.

**Values**

| | |
|---|---|
| <code>string WeaponId</code> |  |
| <code>int Clip</code> | Rounds in the magazine. -1 for a full one. Normally <code>-1</code>. |
| <code>int Reserve</code> | Loose rounds that come with it. |


## Ammunition

*class (static)*

Ammo is carried by the player, not the gun. Each shop id is one pool, described by an .ammo asset.

**Values**

| | |
|---|---|
| <code>IEnumerable&lt;string&gt; Ids { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>BaseAmmoResource TypeOf(string ammoItemId)</code> |  |
| <code>bool Give(RpPlayer player, string ammoItemId, int amount)</code> | Host only. Add rounds to what a player carries. False, and they're told why, when they can't take any. |
| <code>int Count(RpPlayer player, string ammoItemId)</code> | Rounds a player carries outside their guns. |
| <code>void Clear(RpPlayer player)</code> | Host only. Take away every loose round. |


## Baton

*class* based on <code>HeldTool</code>

The three police batons. Same swing, different result.

**Values**

| | |
|---|---|
| <code>BatonKind Kind</code> |  |

**Methods**

| | |
|---|---|
| <code>static ToolLook LookOf(BatonKind kind)</code> |  |
| <code>static Model WorldShape()</code> |  |


## BatonKind

*enum*

Values: <code>Arrest</code>, <code>Release</code>, <code>Stun</code>
