---
icon: lucide/map
description: Places that belong to a map, and tools for owners.
---

# The map and placing things

Places that belong to a map, and tools for owners.

## IMapPlace

*interface*

On something in the world that people look for: it gets a pin in the phone's Map app. Several with the same name close together share one, like the veins of a mine. Works on any component that every player has, so on networked things.

**To fill in**

| | |
|---|---|
| <code>string MapName { get; }</code> | What the pin says, or null for no pin. |
| <code>string MapIcon { get; }</code> | Name of a Material icon. |
| <code>string MapColor { get; }</code> | Colour of the pin. |
| <code>bool IsMapLandmark { get; }</code> | Shown right away. Otherwise only once somebody zooms in. |


## MapPlace

*record*

A pin on the map.

**Values**

| | |
|---|---|
| <code>string Name { get; }</code> |  |
| <code>string Icon { get; }</code> |  |
| <code>string Color { get; }</code> |  |
| <code>Vector3 Position { get; }</code> |  |
| <code>bool IsLandmark { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>MapPlace(string Name, string Icon, string Color, Vector3 Position, bool IsLandmark = true)</code> | A pin on the map. |


## CityMap

*class (static)*

The drawn picture of the town from above, and where things are on it. The picture comes from Tools/citymap/draw\_map.py , and is only of the map the game comes with: check HasPicture.

**Values**

| | |
|---|---|
| <code>const float West</code> | The part of the world that's in the picture. The same numbers as at the top of draw\_map.py. <code>-10100</code> |
| <code>const float East</code> | The part of the world that's in the picture. The same numbers as at the top of draw\_map.py. <code>2700</code> |
| <code>const float South</code> | The part of the world that's in the picture. The same numbers as at the top of draw\_map.py. <code>-4600</code> |
| <code>const float North</code> | The part of the world that's in the picture. The same numbers as at the top of draw\_map.py. <code>9800</code> |
| <code>const float Aspect</code> | Width of the picture for a height of 1. <code>0.8888889</code> |
| <code>const string Picture</code> | <code>ui/citymap/downtown.vtex</code> |
| <code>bool HasPicture { get; }</code> | There's a picture of the map that's being played. |

**Methods**

| | |
|---|---|
| <code>Vector2 At(Vector3 world)</code> | Where a position is in the picture: 0,0 is the top left corner and 1,1 the bottom right. North is up. |
| <code>Vector3 World(Vector2 at)</code> | The other way round, at height 0. |
| <code>bool Contains(Vector3 world)</code> | It's somewhere in the picture. The kart hall isn't: that's a place of its own, far away. |
| <code>float Turn(float yaw)</code> | How far a pin is to be turned for somebody looking that way, in degrees clockwise from up. |
| <code>List&lt;MapPlace&gt; Places()</code> | Everything with a pin right now: the buildings, cash machines, and whatever addons put in the world. It looks through the scene, so ask once in a while and keep the answer. |


## MapSpots

*class (static)*

Spawn points and jail cells. They're kept by the modules that use them, so chat commands and the tools change the same lists; this reads and writes those, and shares them so the tools can draw them.

**Values**

| | |
|---|---|
| <code>const string Everyone</code> | Under this id in the list of spawns: for every job without its own. <code>everyone</code> |
| <code>const string SyncPrefix</code> | <code>spots/</code> |
| <code>IReadOnlyDictionary&lt;string, MapSpot[]&gt; Spawns { get; }</code> | Spawn points on this map by job id, or Everyone. On every peer. Normally <code>new Dictionary&lt;string, MapSpot[]&gt;()</code>. |
| <code>IReadOnlyList&lt;MapSpot&gt; Cells { get; }</code> | Normally <code>[]</code>. |
| <code>int Revision { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>string JobName(string id)</code> |  |
| <code>string AddSpawn(string job, MapSpot spot)</code> |  |
| <code>bool RemoveSpawn(string job, Vector3 position)</code> |  |
| <code>string AddCell(MapSpot spot)</code> |  |
| <code>bool RemoveCell(Vector3 position)</code> |  |


## MapSpot

*record*

One place to stand: a spawn point or a cell.

**Values**

| | |
|---|---|
| <code>Vector3 Position { get; }</code> |  |
| <code>float Yaw { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>MapSpot(Vector3 Position, float Yaw)</code> | One place to stand: a spawn point or a cell. |


## SetupTool

*class* based on <code>ToolMode</code>

A tool that changes the map for good. One button places, one removes, one picks something up to change it. The same code works out what a click makes for the preview and on the host, which checks the rank again every time.

**You can override**

| | |
|---|---|
| <code>string Thing { get; }</code> | "door", for messages. |
| <code>protected string PlaceHint { get; }</code> |  |
| <code>IEnumerable&lt;SetupMark&gt; Marks { get; }</code> | What this tool keeps itself, such as an addon's places: the Map page lists it and the outlines show it. Anything in the layout, spawn points and cells are there already. Asked on superadmins' machines. |
| <code>protected string TargetAt(Ray ray, ToolPoint aim)</code> | What this tool could change or remove where the player aims, or null. |
| <code>protected bool Load(string target)</code> | Take over the settings of something that's there. False when it's gone. |
| <code>protected void Draw(ToolGun gun, SetupPlace place, string target)</code> | Draw what would be made here, and what's aimed at. |
| <code>protected string Do(RpPlayer player, SetupAction action, SetupPlace place, string target)</code> | Host only. Null when it's done, otherwise why not. |

**Values**

| | |
|---|---|
| <code>const string GroupName</code> | <code>Setup</code> |
| <code>string Editing { get; }</code> | What's being changed: an id this tool understands, or null. |

**Methods**

| | |
|---|---|
| <code>bool StartEditing(string target)</code> | Pick something up to change it. The player's own settings come back afterwards. |
| <code>void StopEditing()</code> |  |
| <code>static protected SetupPlace PlaceAt(ToolPoint point)</code> |  |
| <code>static protected void Say(string text)</code> |  |
| <code>protected void Ask(SetupAction action, SetupPlace place, string target)</code> |  |
| <code>void Remove(string target)</code> | Take something away from a menu, wherever it is. |
| <code>protected void Done(RpPlayer player, string text, Action revert)</code> | Host only. Say what was done and write it down, with a step back. |


## SetupPlace

*record*

Where an owner clicked, and from where.

**Values**

| | |
|---|---|
| <code>Vector3 Point</code> |  |
| <code>Vector3 Normal</code> |  |
| <code>Vector3 Eye</code> |  |
| <code>float Yaw</code> |  |
| <code>Vector3 Corner</code> |  |
| <code>bool IsFinite { get; }</code> |  |
| <code>bool IsFloor { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>SetupPlace(Vector3 Point, Vector3 Normal, Vector3 Eye, float Yaw, Vector3 Corner)</code> | Where an owner clicked, and from where. |


## SetupAction

*enum*

Place: a new one. Move: the target, with these settings, to another spot. Keep: these settings, same spot.

Values: <code>Place</code>, <code>Move</code>, <code>Keep</code>, <code>Remove</code>

## SetupMark

*class*

A place to stand that a tool keeps itself. Target is what the tool knows it by.

**Values**

| | |
|---|---|
| <code>string Target</code> |  |
| <code>string Name</code> |  |
| <code>Vector3 Position</code> |  |
| <code>float Yaw</code> |  |
| <code>BBox? Space</code> | For a thing rather than a place to stand: what it takes up, before it's moved and turned. |


## SpotTool

*class* based on <code>SetupTool</code>

A setup tool for places to stand, which other modules keep. See MapSpots.

**You can override**

| | |
|---|---|
| <code>protected string List</code> | The list it goes in: a job, or nothing for cells. |
| <code>protected IEnumerable&lt;(string List, MapSpot Spot)&gt; Spots { get; }</code> |  |
| <code>protected string Add(string list, MapSpot spot)</code> |  |
| <code>protected bool TakeOut(string list, Vector3 position)</code> |  |
| <code>protected string NameOf(string list)</code> |  |

**Values**

| | |
|---|---|
| <code>float Turn</code> |  |

**Methods**

| | |
|---|---|
| <code>static string TargetOf(string list, MapSpot spot)</code> |  |


## IToolChoices

*interface*

For a tool with text settings that are picked from a list rather than typed.

**To fill in**

| | |
|---|---|
| <code>IReadOnlyList&lt;(string Value, string Label)&gt; ChoicesFor(string setting)</code> | What can be picked for a setting, by property name, or null when it's free text. |


## Outline

*class (static)*

Sums with the outline of a window that isn't a rectangle: its corners in order, counter-clockwise, in inches across and up from the lower corner of the box round it.

**Values**

| | |
|---|---|
| <code>const int MostCorners</code> | <code>40</code> |

**Methods**

| | |
|---|---|
| <code>float Area(IReadOnlyList&lt;Vector2&gt; corners)</code> | Below zero when the corners go round the other way. |
| <code>bool Contains(IReadOnlyList&lt;Vector2&gt; corners, Vector2 at)</code> |  |
| <code>Vector2 Nearest(IReadOnlyList&lt;Vector2&gt; corners, Vector2 at)</code> | The nearest place on the line itself. |
| <code>IEnumerable&lt;(float From, float To)&gt; Stretches(IReadOnlyList&lt;Vector2&gt; corners, float at, bool upright)</code> | The stretches of an upright or level line that are inside. |
| <code>List&lt;Vector2&gt; Simplify(IEnumerable&lt;Vector2&gt; corners)</code> | Without the corners that hardly are any, and no more of them than MostCorners. |
| <code>List&lt;Vector2[]&gt; Parts(IReadOnlyList&lt;Vector2&gt; corners)</code> | Cut into parts without dents. Empty when the line crosses itself or there's nothing in it. |
| <code>Vector2[] Clip(Vector2[] part, Rect rect)</code> | What a part without dents has in common with a rectangle. Null when that's next to nothing. |


## MapLayout

*class (static)*

What owners put on the map, saved per map in setup/maps. Everyone has a copy; only the host changes it. The spawn points stay in SocialStore and the cells in JailCells, see MapSpots.

**Values**

| | |
|---|---|
| <code>const string SyncPrefix</code> | <code>layout/</code> |
| <code>const string MapKey</code> | <code>map</code> |
| <code>const int MaxItems</code> | <code>500</code> |
| <code>string Map { get; }</code> | The map this is for. Empty until it's loaded. Normally <code>""</code>. |
| <code>int Revision { get; }</code> | Goes up with every change, on every peer. |
| <code>IReadOnlyCollection&lt;LayoutItem&gt; All { get; }</code> |  |
| <code>string BackupKind { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>IEnumerable&lt;T&gt; Of&lt;T&gt;()</code> |  |
| <code>LayoutItem Find(string id)</code> |  |
| <code>string Put(LayoutItem item, string by)</code> | Host only. Add this, or put it in place of the one with the same id. Null when it went in, otherwise why not. |
| <code>bool Remove(string id, string by)</code> | Host only. |
| <code>MapBundle Take(string by, string note)</code> | Host only. Everything on this map as it is now. |
| <code>void Apply(MapBundle bundle)</code> | Host only. Use a whole layout in place of this one. |
