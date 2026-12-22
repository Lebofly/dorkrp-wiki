---
icon: lucide/cable
description: Tools for the toolgun, and parts that can be wired.
---

# Building and wiring

Tools for the toolgun, and parts that can be wired.

## IWired

*interface*

An RpEntity wires can be joined to. The ports have to be the same on every peer; everything else happens on the host. Send values out with Set and Pulse.

**To fill in**

| | |
|---|---|
| <code>IReadOnlyList&lt;WirePort&gt; WireInputs { get; }</code> |  |
| <code>IReadOnlyList&lt;WirePort&gt; WireOutputs { get; }</code> |  |
| <code>void OnWire(string input, WireValue value, WireValue before)</code> | Host only. An input changed. It goes back to 0 when its wire is taken away, and is told once when a wire is put on. |


## WirePort

*record*

A place on a thing where a wire can end. Help is a few words on what it's for.

**Values**

| | |
|---|---|
| <code>string Name { get; }</code> |  |
| <code>string Help { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>WirePort(string Name, string Help)</code> | A place on a thing where a wire can end. Help is a few words on what it's for. |


## WireValue

*record*

What travels along a wire: a number, or some text. On and off are 1 and 0.

**Values**

| | |
|---|---|
| <code>const int MaxText</code> | <code>128</code> |
| <code>bool IsText { get; }</code> |  |
| <code>bool IsOn { get; }</code> | Anything but 0 and empty text. |
| <code>double Number { get; }</code> | Text that reads as a number counts as one, other text is 0. |
| <code>string Text { get; }</code> |  |
| <code>int Whole { get; }</code> | The number as a whole one that fits an int. |

**Methods**

| | |
|---|---|
| <code>WireValue(double number)</code> |  |
| <code>WireValue(string text)</code> |  |
| <code>static WireValue Parse(string text)</code> | "12" is the number 12, "Burgers" is text. |


## Wire

*class* based on <code>Component</code>

Joins an output of one thing to an input of another. Its own network object, like a BuildLink: the host hands the values over, every peer draws it. Goes away with either end.

**Values**

| | |
|---|---|
| <code>const float MaxLength</code> | The longest it can be when it's made. <code>800</code> |
| <code>ulong OwnerSteamId</code> |  |
| <code>GameObject Source</code> |  |
| <code>string Output</code> | Normally <code>""</code>. |
| <code>Vector3 PointA</code> | Local to Source. |
| <code>GameObject Target</code> |  |
| <code>string Input</code> | Normally <code>""</code>. |
| <code>Vector3 PointB</code> | Local to Target. |
| <code>Color Color</code> |  |
| <code>float Width</code> | 0 hides it, except from people holding the wire tool. |
| <code>RpEntity From { get; }</code> |  |
| <code>RpEntity To { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static Wire Create(RpPlayer owner, RpEntity from, string output, Vector3 a, RpEntity to, string input, Vector3 b, Color color, float width)</code> | Host only. Takes the place of whatever was wired to that input. |
| <code>void Remove()</code> | Host only. |


## WireSystem

*class* based on <code>GameObjectSystem&lt;WireSystem&gt;</code>

Runs everybody's wiring, on the host. A change to an output is queued and handed to the inputs it's wired to, so wires that run in a circle go round a few times a tick instead of for ever.

**Values**

| | |
|---|---|
| <code>const float PulseTime</code> | <code>0.12</code> |
| <code>static ulong Cause { get; }</code> | Host only. SteamId of whoever set off what is happening now: they paid, pressed a button or walked past a sensor. 0 when nobody did. It travels along with the values. |

**Methods**

| | |
|---|---|
| <code>WireSystem(Scene scene)</code> |  |
| <code>static void Set(RpEntity entity, string output, WireValue value)</code> | Host only. Change an output. Nothing happens when it already was that. |
| <code>static void Pulse(RpEntity entity, string output, float seconds = 0.12)</code> | Host only. On for a moment. |
| <code>static void By(ulong steamId, Action what)</code> | Host only. Do something on behalf of a player, for Cause. |
| <code>static WireValue Input(RpEntity entity, string input)</code> | Host only. What an input is getting. 0 without a wire. |
| <code>static WireValue Output(RpEntity entity, string output)</code> | Host only. |
| <code>static bool IsWired(RpEntity entity, string input)</code> | Host only. |
| <code>static Wire WireTo(RpEntity entity, string input)</code> | Host only. The wire that ends at an input, or null. |
| <code>static IEnumerable&lt;Wire&gt; WiresFrom(RpEntity entity, string output = null)</code> | Host only. The wires that leave an output, or all of them. |
| <code>static IEnumerable&lt;RpEntity&gt; Downstream(RpEntity entity, string output)</code> | Host only. Everything an output can set off, through however many other parts. |


## WiredExtensions

*class (static)*

**Methods**

| | |
|---|---|
| <code>bool HasPorts(RpEntity entity)</code> | Has anywhere to put a wire right now. A prop only does while it's a fading door. |
| <code>bool Has(IReadOnlyList&lt;WirePort&gt; ports, string name)</code> |  |


## WirePart

*class* based on <code>BuildEntity</code>, <code>IWired</code>

A part made for wiring. Its back is at zero and it faces along x, like a Keypad. One that stands on the floor has its bottom at zero height instead.

**You can override**

| | |
|---|---|
| <code>IReadOnlyList&lt;WirePort&gt; WireInputs { get; }</code> |  |
| <code>IReadOnlyList&lt;WirePort&gt; WireOutputs { get; }</code> |  |
| <code>void OnWire(string input, WireValue value, WireValue before)</code> |  |

**Values**

| | |
|---|---|
| <code>static protected Color Case</code> |  |
| <code>static protected Color Dark</code> |  |
| <code>static protected Color Metal</code> |  |

**Methods**

| | |
|---|---|
| <code>protected WireValue In(string input)</code> |  |
| <code>protected bool IsWired(string input)</code> |  |
| <code>protected void Set(string output, WireValue value)</code> |  |
| <code>protected void Pulse(string output)</code> |  |
| <code>static Color Tinted(Color color)</code> | A colour as it was picked. A model's tint is taken as it is, without the curve screens have, and comes out pale. |
| <code>protected T Child&lt;T&gt;(string name)</code> | A child made by the host, found by name on every peer. |
| <code>static protected void Fit(TextRenderer words, string text, Color color, float width, float height)</code> | Write something as large as fits in a space, in units. |


## WireChip

*class* based on <code>WirePart</code>

Small plates that do the thinking. What each one does comes from its Kind.

**You can override**

| | |
|---|---|
| <code>protected string Label { get; }</code> | What it says on the plate. |

**Values**

| | |
|---|---|
| <code>static BBox Shape { get; }</code> |  |
| <code>string Kind</code> | The id of what it does. Ports go by it, so every peer needs it. Normally <code>""</code>. |

**Methods**

| | |
|---|---|
| <code>static T Make&lt;T&gt;(string title, string text, Color color)</code> | Host only. A plate with a word on it. |


## IWireFeed

*interface*

Something with a picture for screens and phones. Worked out the same on every peer.

**To fill in**

| | |
|---|---|
| <code>bool HasPicture { get; }</code> | There's something to see right now. |
| <code>Transform Eye { get; }</code> | Where the picture is taken from. |
| <code>float Wide { get; }</code> | In degrees, from left to right. |


## BuildEntity

*class* based on <code>RpEntity</code>

Something the toolgun places that does a job: a wheel, a light, a keypad. Not for pockets or bullets.

**You can override**

| | |
|---|---|
| <code>string LimitName { get; }</code> | Which limit in the build rules it counts towards. |
| <code>protected void OnHostTick()</code> |  |

**Methods**

| | |
|---|---|
| <code>void MountTo(GameObject target)</code> | Host only. Weld it to a built thing, or fix it in place when there's nothing to weld to. |
| <code>protected void DependOn(GameObject target)</code> | Host only. For joints other than a weld: go away when the target does. |
| <code>static protected T Shell&lt;T&gt;(string title, BBox shape, float mass = 5)</code> | Host only. An empty, solid box to fill with Boxes. Not network spawned yet. |
| <code>static protected ModelRenderer Box(GameObject parent, string name, Vector3 position, Vector3 size, Color color)</code> | A plain coloured box on a part, for looks only. |
| <code>static protected ModelRenderer Look(GameObject parent, string name, string model, Vector3 position = default(Vector3), float roll = 0, Vector3? scale = null)</code> | One of the models in build/wiring, for looks only. Its README says where each one rests. |
| <code>static protected TextRenderer Words(GameObject parent, string name, Vector3 position, float scale, string text = "")</code> | Writing on a part, facing along x. |
| <code>static protected T BuildPart&lt;T&gt;(Model model, string title, float mass, Color? tint = null, float scale = 1)</code> | Host only. Like Build, with props' protections and a fixed mass. |


## BuildKind

*enum*

What a spawn path makes. Each has its own switch and rank in BuildRules.

Values: <code>Prop</code>, <code>Cloud</code>, <code>Entity</code>, <code>Weapon</code>, <code>Vehicle</code>, <code>Npc</code>, <code>Duplicator</code>, <code>Tool</code>

## DrivenEntity

*class* based on <code>BuildEntity</code>, <code>IWired</code>

A part its owner drives with keys: wheels, thrusters, hoverballs. Keys are read on the owner's machine.

**Values**

| | |
|---|---|
| <code>string ForwardKey</code> | Normally <code>""</code>. |
| <code>string BackKey</code> | Normally <code>""</code>. |
| <code>string LeftKey</code> | Normally <code>""</code>. |
| <code>string RightKey</code> | Normally <code>""</code>. |
| <code>protected float Drive { get; }</code> | Host only. -1 to 1. |
| <code>protected float Steer { get; }</code> | Host only. -1 to 1. |


## LightPart

*class* based on <code>WirePart</code>

Something that gives light, as wires tell it to. It does nothing by itself: movement, colour changes and flashes all come in as values, from a WaveChip or anything else.

**You can override**

| | |
|---|---|
| <code>void Refresh()</code> | Host only. Call after changing its settings. |

**Values**

| | |
|---|---|
| <code>static protected WirePort OnPort</code> |  |
| <code>static protected WirePort ColourPort</code> |  |
| <code>static protected WirePort SecondPort</code> |  |
| <code>static protected WirePort BrightPort</code> |  |
| <code>bool IsOn { get; }</code> | Normally <code>true</code>. |
| <code>Color Colour { get; }</code> | Normally <code>Color.White</code>. |
| <code>Color Second { get; }</code> | Normally <code>Color.White</code>. |
| <code>float Brightness { get; }</code> | 0 to 1. Normally <code>1</code>. |
| <code>Color OwnColour</code> | Normally <code>Color.White</code>. |
| <code>Color OwnSecond</code> | Normally <code>Color.White</code>. |
| <code>float OwnBrightness</code> | Normally <code>100</code>. |
| <code>protected Color Lit { get; }</code> | The colours as they show now, on their way to the ones it has. |
| <code>protected Color LitSecond { get; }</code> |  |
| <code>static protected bool Calm { get; }</code> | Our player has flashing lights turned off on their phone, so everything changes slowly. |

**Methods**

| | |
|---|---|
| <code>protected float Number(string input, float own, float least, float most)</code> | Host only. What's wired to an input, or its own setting. |
| <code>protected float Power()</code> | How bright it is now. Values come in some thirteen times a second, so it goes from one to the next. Call once a frame. |
| <code>protected bool IsNear(float within)</code> | Near enough to the camera to be worth drawing. |
| <code>protected float InSight(Vector3 a, Vector3 b)</code> | 0 to 1: whether we can see any of these places. Its real light has no shadows, to keep it cheap, and would come through walls and floors. So it's out for whoever can't see where it shines. Only the map and doors stand in the way, not windows. |
| <code>protected BBox RoomRound(Vector3 from)</code> | How far the walls are each way from a place, so light in the air stays on this side of them. |
| <code>static protected Vector3 Linear(Color color)</code> | A colour as a shader takes it. |
| <code>protected ModelRenderer Effect(string name, Model model, string material)</code> | Something only this machine sees. |
| <code>static protected T Lamp&lt;T&gt;(GameObject parent, Vector3 position)</code> | A real light only this machine has, without shadows. |
| <code>static protected void Glow(ModelRenderer halo, Color colour, float power, Vector2 size, float reach)</code> | A glow of a colour, reach units round a thing this big. |


## Station

*class*

A build with its wiring, ready to be put down again. Kept as a file on its owner's own computer, so the host trusts none of it.

**Values**

| | |
|---|---|
| <code>const int MaxPieces</code> | <code>100</code> |
| <code>const int MaxWires</code> | <code>200</code> |
| <code>const int MaxJoins</code> | <code>100</code> |
| <code>const int MaxText</code> | <code>200000</code> |
| <code>const int MaxName</code> | <code>32</code> |
| <code>const float MaxReach</code> | How far from the clicked piece anything can be. <code>600</code> |
| <code>string Name</code> | Normally <code>""</code>. |
| <code>bool OnWall</code> | It hung on a wall. Otherwise it stood on the floor. |
| <code>float Depth</code> | How far below the clicked piece its lowest point is. |
| <code>List&lt;Piece&gt; Pieces</code> |  |
| <code>List&lt;WireLine&gt; Wires</code> |  |
| <code>List&lt;Join&gt; Joins</code> |  |
| <code>List&lt;Lock&gt; Locks</code> |  |
| <code>string Summary { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static Station Parse(string text)</code> | Null when the text isn't a station, or is too much of one. |


## Stations

*class (static)*

Reads a built station on the host, and builds one from a file. The files are on the player's own computer.

**Values**

| | |
|---|---|
| <code>int Revision { get; }</code> | Goes up when the list changes. |
| <code>IReadOnlyList&lt;(Station Station, bool Shipped)&gt; All { get; }</code> | The local player's stations by name, then the ones that come with the game. |

**Methods**

| | |
|---|---|
| <code>Station Read(RpPlayer player, RpEntity first, out string reason)</code> | Host only. Everything that hangs together with this: joined, wired, stuck on, or opened by a keypad. Only the player's own. |
| <code>Transform? Place(Station station, ToolPoint at, float yaw)</code> | Where its clicked piece would go for a click on this surface. Null when it doesn't fit there. |
| <code>bool Build(ToolUse use, string name)</code> | Host only. Check it and start building. It takes a moment, as models may have to be fetched. |
| <code>Station Get(string name)</code> |  |
| <code>void Delete(string name)</code> |  |


## ToolMode

*class*

One mode of the toolgun. Properties marked [Property] are its settings. The client keeps one of each with the player's settings; for every use the host makes a fresh one, fills in the settings it was sent, clamped, and calls Run. A new subclass shows up in the menu and the build rules by itself.

**You can override**

| | |
|---|---|
| <code>string Id { get; }</code> | Short and lower case: it's the name in /buildrule. |
| <code>string Name { get; }</code> |  |
| <code>string Icon { get; }</code> |  |
| <code>string Group { get; }</code> |  |
| <code>string Description { get; }</code> |  |
| <code>Rank DefaultRank { get; }</code> | Who may use it until an owner says otherwise. |
| <code>string Hint(ToolButton button)</code> | What each button does, for the panel on screen. Null for nothing. |
| <code>string SecondHint { get; }</code> | What to do for the second point, for the panel on screen. |
| <code>int Points(ToolButton button)</code> | How many points the button needs. With two, the next primary click gives the second. |
| <code>bool AllowsWorld(ToolButton button, int index)</code> | May this point be on the map, rather than something built? |
| <code>bool WorksOn(RpEntity entity)</code> | What it may be used on. Printers, shipments and the like aren't built, so nothing here may join, hold or change them. |
| <code>bool UsesGrid { get; }</code> | Show the grid on surfaces and let the player snap to it. |
| <code>bool Run(ToolUse use)</code> | Host only. Do it, and say why with Fail when it can't be done. |
| <code>bool RunLocally(ToolButton button, ToolPoint point)</code> | On the player's machine before asking the host. True when that's all there is to do, such as picking a colour. |
| <code>void DrawPreview(ToolGun gun, ToolPoint? first, ToolPoint aim)</code> | On the player's machine every frame: draw what a click would make. |
| <code>int MaxText { get; }</code> | The most letters a text setting takes. |
| <code>protected int MaxSettings { get; }</code> | The most letters all the settings together take, as text. |

**Values**

| | |
|---|---|
| <code>static IReadOnlyList&lt;ToolMode&gt; All { get; }</code> | One of each, sorted for the menu, holding the local player's settings. |
| <code>IEnumerable&lt;PropertyDescription&gt; Settings { get; }</code> |  |
| <code>IReadOnlyDictionary&lt;string, string&gt; Presets { get; }</code> | The local player's saved settings for this tool, by name. |

**Methods**

| | |
|---|---|
| <code>static ToolMode Find(string id)</code> |  |
| <code>static ToolMode Fresh(string id, string settings)</code> | Host only. A new one with a client's settings, each of them made safe. |
| <code>string WriteSettings()</code> | Settings as text, for the host, presets and the cookie. |
| <code>void ReadSettings(string text)</code> | Take settings from text. Anything missing, unknown or out of range falls back or is clamped. |
| <code>void Change(PropertyDescription setting, object value)</code> | Change one setting from the menu and remember it. |
| <code>void SaveSettings()</code> |  |
| <code>void SavePreset(string name)</code> |  |
| <code>void DeletePreset(string name)</code> |  |
| <code>void UsePreset(string name)</code> |  |
| <code>void ResetSettings()</code> | Back to how the tool comes. |


## ToolUse

*class*

One use of a tool, on the host, after ToolGun has checked the player, the rules and both points.

**Values**

| | |
|---|---|
| <code>RpPlayer Player { get; }</code> |  |
| <code>ToolButton Button { get; }</code> |  |
| <code>ToolPoint A { get; }</code> |  |
| <code>ToolPoint B { get; }</code> |  |
| <code>string Reason { get; }</code> | Why it didn't work, for the player. Set it with Fail. |

**Methods**

| | |
|---|---|
| <code>bool Fail(string reason)</code> |  |
| <code>bool HasRoom(string limit, int adding = 1)</code> |  |
| <code>bool Made(string name, string icon, params GameObject[] objects)</code> | Put it in the player's undo list. |
| <code>bool Link(ToolMode mode, LinkSettings settings, Func&lt;ToolPoint, ToolPoint, (Transform A, Transform B)&gt; frames)</code> | Join the two clicked things, swapping them when the map was clicked first. |
| <code>bool Unlink(params LinkKind[] kinds)</code> | Remove links of some kinds from the clicked thing. |


## ToolPoint

*record*

A clicked point: on a built thing, or on the map when Object is null.

**Values**

| | |
|---|---|
| <code>bool Hit</code> |  |
| <code>GameObject Object</code> |  |
| <code>Vector3 Position</code> | Local to the object, or in the world when there's none. |
| <code>Vector3 Normal</code> |  |
| <code>bool IsWorld { get; }</code> |  |
| <code>bool IsUsable { get; }</code> |  |
| <code>Vector3 WorldPosition { get; }</code> |  |
| <code>Vector3 WorldNormal { get; }</code> |  |
| <code>Transform WorldFrame { get; }</code> | Facing out of the surface. |
| <code>RpEntity Entity { get; }</code> |  |
| <code>RpProp Prop { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>static ToolPoint At(GameObject go, Vector3 position, Vector3 normal)</code> |  |


## WirePartTool

*class* based on <code>PlaceTool</code>, <code>IStationTool</code>

Puts a wiring part on a surface, or changes the settings of one that's already there.

**You can override**

| | |
|---|---|
| <code>protected BBox Shape { get; }</code> |  |
| <code>protected bool Stands { get; }</code> | On a floor or a table it stands up and faces the player, instead of lying on its back. |
| <code>protected T Create()</code> | Host only. Not spawned yet. |
| <code>protected void Apply(T part, ToolUse use)</code> | Host only. Give it the settings. It's spawned by now. |
| <code>protected bool Check(ToolUse use)</code> | Host only. Check the settings first, saying why not with Fail. |
| <code>protected void Take(T part)</code> | Host only. The other way round: take the settings from one that's there, for a saved station. |
| <code>protected bool IsKept { get; }</code> | Stations keep its things as this tool's. Off when another tool makes the same kind. |
| <code>protected string PartLimit { get; }</code> | Which limit its things count towards. The same as their LimitName. |

**Values**

| | |
|---|---|
| <code>const protected string InputGroup</code> | <code>Wire inputs</code> |
| <code>const protected string OutputGroup</code> | <code>Wire outputs</code> |
| <code>const protected string LogicGroup</code> | <code>Wire logic</code> |
| <code>const protected string LightGroup</code> | <code>Lights</code> |

**Methods**

| | |
|---|---|
| <code>protected Transform Where(ToolPoint at, float yaw)</code> |  |


## StationTool

*class* based on <code>ToolMode</code>

Saves a station with its wiring, and builds it again with one click.

**Values**

| | |
|---|---|
| <code>string Chosen</code> | Normally <code>""</code>. |
| <code>string SaveAs</code> | Normally <code>""</code>. |


## PlaceTool

*class* based on <code>ToolMode</code>

Tools that put a part on a surface.

**Methods**

| | |
|---|---|
| <code>static protected Rotation Upright(ToolPoint at, Rotation view)</code> | Standing up from the surface, turned towards the player. |
| <code>static protected bool Place(ToolUse use, ToolMode mode, BuildEntity part, Transform at)</code> |  |
| <code>static protected void Ghost(ToolGun gun, Model model, Transform at)</code> |  |


## LinkTool

*class* based on <code>ToolMode</code>

Tools that join two clicked points. Reload removes that kind of joint from something.

**You can override**

| | |
|---|---|
| <code>protected LinkKind Kind { get; }</code> |  |
| <code>protected bool Join(ToolUse use)</code> |  |


## KeySettingAttribute

*class* based on <code>Attribute</code>

A string setting that holds a key name.


## MaterialSettingAttribute

*class* based on <code>Attribute</code>

A string setting picked from BuildMaterials.


## HiddenSettingAttribute

*class* based on <code>Attribute</code>

Not for the menu: the tool fills it in itself, to tell the host.


## DigitsSettingAttribute

*class* based on <code>Attribute</code>

A string setting made of digits only.

**Values**

| | |
|---|---|
| <code>int Max { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>DigitsSettingAttribute(int max)</code> |  |


## BuildUndo

*class (static)*

What each player built, newest last. The host keeps it; players get a list of their own.

**Values**

| | |
|---|---|
| <code>IReadOnlyList&lt;UndoItem&gt; Mine { get; }</code> | The local player's list, newest first. Normally <code>[]</code>. |
| <code>int Revision { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>void Add(RpPlayer player, string name, string icon, params GameObject[] objects)</code> | Host only. |
| <code>bool Undo(RpPlayer player, int id = 0)</code> | Host only. Take back the newest thing, or a certain one from their own list. |


## BuildLimiter

*class (static)*

Host only. Stops one player doing the same thing too fast.

**Methods**

| | |
|---|---|
| <code>bool Hit(RpPlayer player, string what, float seconds)</code> | True when the last allowed call was less than seconds ago. |
