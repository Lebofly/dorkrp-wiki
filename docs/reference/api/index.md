---
icon: lucide/braces
description: The classes of DorkRP that an addon can use, with everything in them.
---

# Addon API

The 199 classes an addon uses most, taken from the game's own code. To learn how to use them, read [Making addons](../../addons/index.md) first: this is for looking something up.

| Page | |
|---|---|
| [Addons, content and commands](addons.md) | The class every addon starts with, and how the game finds your content and commands. |
| [Saved data and leaderboards](data.md) | Saving things and showing them to players. |
| [Players](players.md) | Everything about a player. |
| [Messages, votes and logs](messages.md) | Telling players something, asking them something, and writing it down. |
| [Jobs, shop and ranks](jobs.md) | What you can add to the game's lists. |
| [Things in the world](entities.md) | What you can put in the world, and what's in it already. |
| [Things to hold](held.md) | Weapons and tools in somebody's hands. |
| [Police, city and doors](city.md) | The parts of the city that work together. |
| [The map and placing things](map.md) | Places that belong to a map, and tools for owners. |
| [Pages, windows and HUD](screens.md) | Making screens in code. |
| [The phone](phone.md) | Apps and calls. |
| [Looks and sound](looks.md) | Models, colours, light and sound. |
| [Building and wiring](wiring.md) | Tools for the toolgun, and parts that can be wired. |
| [Vehicles](vehicles.md) | Making something to drive. |
| [Server settings in code](config.md) | Reading what the owner set. |

## How to read it

- **You can override** lists methods the game calls. Write `public override` or `protected override` in your own class.
- **static** is something of the class itself: `RpPlayer.All`. Without it you need an object: `player.Money`.
- `{ get; }` after a name means that you can read it and not change it.
- **peer** in a description is any computer in the game: the server and every player. **Host** is the server.
- **Host only** means that it does nothing, or something wrong, on a player's computer.
- What comes from s&box itself, such as `Component` and `GameObject`, is in [the s&box documentation](https://sbox.game/dev/doc).
- There's more in the game than this. Your code editor shows all of it, once you've [set it up](../../addons/quick-start.md).

!!! note
    The game is still being worked on, and names can change. When one does, the Addons page tells you which line of your script to fix.

## Every class by name

| Class | |
|---|---|
| [<code>Afk</code>](players.md#afk) | Away from keyboard |
| [<code>Ammunition</code>](held.md#ammunition) | Ammo is carried by the player, not the gun |
| [<code>Atm</code>](city.md#atm) | A cash machine in a wall, put on the map by the owner with its own tool |
| [<code>Bank</code>](city.md#bank) | Everyone's account, see Bank |
| [<code>BannerKind</code>](messages.md#bannerkind) |  |
| [<code>Baton</code>](held.md#baton) | The three police batons |
| [<code>BatonKind</code>](held.md#batonkind) |  |
| [<code>BoundsExtensions</code>](entities.md#boundsextensions) |  |
| [<code>BuildEntity</code>](wiring.md#buildentity) | Something the toolgun places that does a job: a wheel, a light, a keypad |
| [<code>BuildKind</code>](wiring.md#buildkind) | What a spawn path makes |
| [<code>BuildLimiter</code>](wiring.md#buildlimiter) | Host only |
| [<code>BuildUndo</code>](wiring.md#buildundo) | What each player built, newest last |
| [<code>BuyDef</code>](jobs.md#buydef) | Anything that can be bought from the menu or with /buy commands |
| [<code>BuyKind</code>](jobs.md#buykind) |  |
| [<code>ChatLine</code>](messages.md#chatline) | One chat line |
| [<code>Cheque</code>](entities.md#cheque) | Money promised to one player |
| [<code>City</code>](city.md#city) | Laws, law boards, lockdown and agendas |
| [<code>CityMap</code>](map.md#citymap) | The drawn picture of the town from above, and where things are on it |
| [<code>CityState</code>](city.md#citystate) | Shared city state, made by the host and readable on every client through State |
| [<code>CloseUp</code>](players.md#closeup) | Brings the player's own view to this object, looking along its X: to lean in over a lock or a screen |
| [<code>CloudModel</code>](looks.md#cloudmodel) | Shows a model from sbox.game once it's there |
| [<code>CloudModels</code>](looks.md#cloudmodels) | Models from sbox.game by their name, such as "facepunch.can\_small" |
| [<code>CommandAttribute</code>](addons.md#commandattribute) | A chat command: [Command( "dropmoney", "moneydrop", Help = "...", Usage = "&lt;amount&gt;" )] static void DropMoney( CommandContext ctx )  |
| [<code>CommandContext</code>](addons.md#commandcontext) |  |
| [<code>Commands</code>](addons.md#commands) |  |
| [<code>ContentAttribute</code>](addons.md#contentattribute) | Marks a static parameterless method that registers content |
| [<code>Contracts</code>](city.md#contracts) | Paid hits |
| [<code>Cuffs</code>](city.md#cuffs) | People in handcuffs |
| [<code>DigitsSettingAttribute</code>](wiring.md#digitssettingattribute) | A string setting made of digits only |
| [<code>DoorGroups</code>](city.md#doorgroups) | Doors and vehicles that belong to a group of jobs instead of an owner |
| [<code>Doors</code>](city.md#doors) | Finding doors, and whose they are |
| [<code>DoorSystem</code>](city.md#doorsystem) | Puts the doors in once the map is there, keeps what admins change about them, and takes back the property of people who leave |
| [<code>DrivenEntity</code>](wiring.md#drivenentity) | A part its owner drives with keys: wheels, thrusters, hoverballs |
| [<code>DroppedWeapon</code>](held.md#droppedweapon) | A weapon lying in the world: bought, made or dropped |
| [<code>EconomyEntity</code>](entities.md#economyentity) | Base for economy items |
| [<code>EconomyFx</code>](looks.md#economyfx) | Sparks, smoke, fire, bangs and noises |
| [<code>EconomyModels</code>](looks.md#economymodels) | Models for economy items, and a way to build the ones nobody has published out of boxes |
| [<code>Emergency</code>](messages.md#emergency) | Calls for the police or a doctor, by /911 or the phone |
| [<code>FlairDef</code>](data.md#flairdef) | A small sign next to a player's name that says something about them |
| [<code>Flairs</code>](data.md#flairs) | Who has which flair |
| [<code>FoodItem</code>](entities.md#fooditem) | Something to eat |
| [<code>ForceMethod</code>](entities.md#forcemethod) |  |
| [<code>GameMenu</code>](screens.md#gamemenu) | Tab returns to the last page, starting on Players |
| [<code>GroupDef</code>](jobs.md#groupdef) | Jobs that belong together |
| [<code>GunSpec</code>](held.md#gunspec) | Everything that makes one gun different from another |
| [<code>HandGrip</code>](held.md#handgrip) | A hand round part of a tool: where the wrist is in the tool's own space, and how far the fingers are closed |
| [<code>Hearing</code>](messages.md#hearing) | Who would hear what you're about to say |
| [<code>HearingMode</code>](messages.md#hearingmode) |  |
| [<code>HearingResult</code>](messages.md#hearingresult) | Show: False when there's nothing to say about it |
| [<code>HeldTool</code>](held.md#heldtool) | Anything carried that isn't a gun |
| [<code>HelpCall</code>](messages.md#helpcall) | A call for help, as those who can answer it see it |
| [<code>HiddenSettingAttribute</code>](wiring.md#hiddensettingattribute) | Not for the menu: the tool fills it in itself, to tell the host |
| [<code>HudBox</code>](screens.md#hudbox) | A small box on the screen while playing, that's made in code |
| [<code>HudHost</code>](screens.md#hudhost) | Root of all screen UI |
| [<code>HudMenu</code>](screens.md#hudmenu) | A menu that takes the mouse |
| [<code>HudPanelAttribute</code>](screens.md#hudpanelattribute) | Put on a Panel class to have the HUD create it for the local player |
| [<code>HudPlace</code>](screens.md#hudplace) | Where a HudBox goes |
| [<code>IAfterLoad</code>](addons.md#iafterload) | For a class that's kept in PlayerData{T}, SharedData{T} or MapData{T} and wants to tidy itself up after it was read, for instance because it's from an older version of the addon |
| [<code>ICrackable</code>](entities.md#icrackable) | Something with a combination lock that a vault cracking kit (weapon id "vault\_kit") can open: a safe, a vault door, the bank's vault |
| [<code>ICursorPanel</code>](screens.md#icursorpanel) | Implement on a HUD panel that needs the mouse (menus, votes) |
| [<code>IForceable</code>](entities.md#iforceable) | Something without a lock of its own that tools can break into: keypads, fading doors |
| [<code>IHudInput</code>](screens.md#ihudinput) | A HUD panel that reads input |
| [<code>IKeepOnLeave</code>](entities.md#ikeeponleave) | Stays in the world when its owner leaves |
| [<code>IMapPlace</code>](map.md#imapplace) | On something in the world that people look for: it gets a pin in the phone's Map app |
| [<code>IMenuTab</code>](screens.md#imenutab) |  |
| [<code>IRpEvents</code>](addons.md#irpevents) | Gameplay events, raised on the host only |
| [<code>IRpRules</code>](addons.md#irprules) | Questions the host asks before something happens, so a module or an addon can forbid or change it |
| [<code>ISellsProduct</code>](entities.md#isellsproduct) | Something that sells what it makes rather than itself |
| [<code>IStockCrate</code>](entities.md#istockcrate) | Holds a number of the same thing, and gives them out one by one |
| [<code>IToolChoices</code>](map.md#itoolchoices) | For a tool with text settings that are picked from a list rather than typed |
| [<code>IWired</code>](wiring.md#iwired) | An RpEntity wires can be joined to |
| [<code>IWireFeed</code>](wiring.md#iwirefeed) | Something with a picture for screens and phones |
| [<code>JailCells</code>](city.md#jailcells) | The current map's cells |
| [<code>JobDef</code>](jobs.md#jobdef) | A job a player can hold |
| [<code>JobFlags</code>](jobs.md#jobflags) |  |
| [<code>JobSystem</code>](city.md#jobsystem) | Changing jobs: limits, cooldowns, votes, demotions, swaps and job bans |
| [<code>KeySettingAttribute</code>](wiring.md#keysettingattribute) | A string setting that holds a key name |
| [<code>Lang</code>](messages.md#lang) | Translation, keyed by the English text, so the rest of the game writes plain English |
| [<code>LateModel</code>](looks.md#latemodel) | Cloud models can turn up a moment after play starts |
| [<code>LeaderboardDef</code>](data.md#leaderboarddef) | One list of the city's bests: its name and picture on a board, the colour of its light, and what it says while it's empty |
| [<code>LeaderboardLine</code>](data.md#leaderboardline) | Somebody's best on one board |
| [<code>Leaderboards</code>](data.md#leaderboards) | The best anybody did, with one line for each player, kept for good |
| [<code>Licenses</code>](city.md#licenses) | Gun licences |
| [<code>LightPart</code>](wiring.md#lightpart) | Something that gives light, as wires tell it to |
| [<code>LinkTool</code>](wiring.md#linktool) | Tools that join two clicked points |
| [<code>Lottery</code>](city.md#lottery) | The mayor runs a lottery: everyone is asked, those who say yes pay in, and one of them takes the pot |
| [<code>Machine</code>](entities.md#machine) | A machine that makes one thing at a time for money |
| [<code>MapData</code>](data.md#mapdata) | Something an addon remembers for each map, such as where its things stand |
| [<code>MapLayout</code>](map.md#maplayout) | What owners put on the map, saved per map in setup/maps |
| [<code>MapLights</code>](looks.md#maplights) | Puts right lighting mistakes in a map that cost time and can't be seen |
| [<code>MapPlace</code>](map.md#mapplace) | A pin on the map |
| [<code>MapSpot</code>](map.md#mapspot) | One place to stand: a spawn point or a cell |
| [<code>MapSpots</code>](map.md#mapspots) | Spawn points and jail cells |
| [<code>MaterialSettingAttribute</code>](wiring.md#materialsettingattribute) | A string setting picked from BuildMaterials |
| [<code>MenuPage</code>](screens.md#menupage) | A page of the TAB menu that's made in code |
| [<code>MenuTabAttribute</code>](screens.md#menutabattribute) | Put on a Panel class to add it to the Tab menu |
| [<code>MenuWindow</code>](screens.md#menuwindow) | A window in the middle of the screen that's made in code |
| [<code>ModelPaint</code>](looks.md#modelpaint) | Changes one material of a model, and leaves the others as they are |
| [<code>MoneyPile</code>](entities.md#moneypile) | Cash on the ground |
| [<code>MoneyPrinter</code>](entities.md#moneyprinter) | Prints cash on a timer |
| [<code>Names</code>](players.md#names) | Roleplay names |
| [<code>Notify</code>](messages.md#notify) | Host to client messages |
| [<code>NotifyKind</code>](messages.md#notifykind) |  |
| [<code>Outfit</code>](players.md#outfit) |  |
| [<code>Outfits</code>](players.md#outfits) | Named sets of clothes a job can come with |
| [<code>Outline</code>](map.md#outline) | Sums with the outline of a window that isn't a rectangle: its corners in order, counter-clockwise, in inches across and up from the lower corner of the box round it |
| [<code>OwnHand</code>](players.md#ownhand) | Where one of somebody's own hands goes: the point its palm touches, which way the palm faces, and how far the fingers are closed, 0 to 1 |
| [<code>PageSection</code>](screens.md#pagesection) | Something extra at the bottom of a page of the TAB menu that's already there |
| [<code>PageSectionAttribute</code>](screens.md#pagesectionattribute) | Put on a PageSection to have it at the bottom of a page of the TAB menu, with the title of that page: "Players", "Jobs", "Shop" |
| [<code>Phone</code>](phone.md#phone) | This player's phone: which app is open, notifications and badges |
| [<code>PhoneApp</code>](phone.md#phoneapp) | An app on the phone: a razor panel that fills the screen below the status bar |
| [<code>PhoneAppAttribute</code>](phone.md#phoneappattribute) | Put on a PhoneApp to have it on the phone |
| [<code>PhoneCalls</code>](phone.md#phonecalls) | Phone calls |
| [<code>PhoneMessages</code>](phone.md#phonemessages) | Text messages between phones |
| [<code>PhoneNote</code>](phone.md#phonenote) |  |
| [<code>PhonePage</code>](phone.md#phonepage) | An app on the phone that's made in code |
| [<code>PhoneParty</code>](phone.md#phoneparty) | Parties: a few people who stay together |
| [<code>PictureLoader</code>](screens.md#pictureloader) | Loads a big picture without the game standing still for it |
| [<code>Pictures</code>](screens.md#pictures) | Weapons and shop items use package thumbnails, model thumbnails or local portraits |
| [<code>PlaceTool</code>](wiring.md#placetool) | Tools that put a part on a surface |
| [<code>PlayerData</code>](data.md#playerdata) | Something an addon remembers about each player |
| [<code>PlayerEffect</code>](players.md#playereffect) | Things an admin did to a player that clients need to show or obey |
| [<code>Pockets</code>](players.md#pockets) | Things players have put away |
| [<code>Police</code>](city.md#police) | Arrests, wanted people and search warrants |
| [<code>Powers</code>](jobs.md#powers) | Powers that aren't commands |
| [<code>PropDef</code>](entities.md#propdef) | A model players can spawn from the props tab |
| [<code>Props</code>](entities.md#props) | Everything that puts a free thing in the world on a player's behalf |
| [<code>Rank</code>](jobs.md#rank) | How much a rank is trusted |
| [<code>RankDef</code>](jobs.md#rankdef) | A rank a player can have: the four built in ones, and whatever the owner adds |
| [<code>Registry</code>](addons.md#registry) | All registered jobs and purchasables |
| [<code>RpAddon</code>](addons.md#rpaddon) | What a server owner's addon is made of |
| [<code>RpChat</code>](messages.md#rpchat) | Host side chat delivery: who hears what, in which colours |
| [<code>RpConfig</code>](config.md#rpconfig) | Server tunables |
| [<code>RpDoor</code>](city.md#rpdoor) | A door in the world |
| [<code>RpEntity</code>](entities.md#rpentity) | Base for everything players own in the world: printers, labs, shipments, dropped money, props, signs |
| [<code>RpGun</code>](held.md#rpgun) | Every firearm |
| [<code>RpInventory</code>](players.md#rpinventory) |  |
| [<code>RpLog</code>](messages.md#rplog) |  |
| [<code>RpNoclip</code>](players.md#rpnoclip) | Flying through everything, while IsNoclip is on |
| [<code>RpOutfit</code>](players.md#rpoutfit) | Dresses a player for their job |
| [<code>RpPlayer</code>](players.md#rpplayer) | One per connection, for the whole session: dying hides the body, it doesn't destroy the object |
| [<code>RpProp</code>](entities.md#rpprop) | A spawned prop |
| [<code>RpRules</code>](addons.md#rprules) | Asks everyone who implements IRpRules |
| [<code>RpVehicle</code>](vehicles.md#rpvehicle) | A vehicle in the world: who owns it, who has keys, and who is in it |
| [<code>RpWeapon</code>](held.md#rpweapon) | Base of every DorkRP weapon and tool |
| [<code>SeatDef</code>](vehicles.md#seatdef) | Where someone sits |
| [<code>SelfView</code>](players.md#selfview) | When players see themselves from outside: asleep, badly hurt, in handcuffs, during a gesture, and when an addon asks for it (karts in a race) |
| [<code>Selling</code>](jobs.md#selling) | /price: put your own things up for sale |
| [<code>SetupAction</code>](map.md#setupaction) | Place: a new one |
| [<code>SetupMark</code>](map.md#setupmark) | A place to stand that a tool keeps itself |
| [<code>SetupPlace</code>](map.md#setupplace) | Where an owner clicked, and from where |
| [<code>SetupTool</code>](map.md#setuptool) | A tool that changes the map for good |
| [<code>Sfx</code>](looks.md#sfx) | The game's own recordings, in Assets/sounds |
| [<code>SharedData</code>](data.md#shareddata) | One thing an addon remembers for the whole server, such as records |
| [<code>Shipment</code>](entities.md#shipment) | A crate of one kind of weapon |
| [<code>Shop</code>](jobs.md#shop) | Buying things from the menu or with /buy |
| [<code>SkillDef</code>](jobs.md#skilldef) | One skill in the tree |
| [<code>Skills</code>](jobs.md#skills) | Skills people buy once and keep, from SkillDefs |
| [<code>Sleep</code>](players.md#sleep) | /sleep and /wake |
| [<code>SpotTool</code>](map.md#spottool) | A setup tool for places to stand, which other modules keep |
| [<code>Station</code>](wiring.md#station) | A build with its wiring, ready to be put down again |
| [<code>Stations</code>](wiring.md#stations) | Reads a built station on the host, and builds one from a file |
| [<code>StationTool</code>](wiring.md#stationtool) | Saves a station with its wiring, and builds it again with one click |
| [<code>TimedTool</code>](held.md#timedtool) | A tool that takes a while |
| [<code>TipJar</code>](entities.md#tipjar) | Takes tips for its owner and shows how much it has made and who gave |
| [<code>ToastMessage</code>](messages.md#toastmessage) |  |
| [<code>ToolLook</code>](held.md#toollook) | How a tool without its own animated model is shown |
| [<code>ToolMode</code>](wiring.md#toolmode) | One mode of the toolgun |
| [<code>ToolModel</code>](held.md#toolmodel) | The model of a tool: plays the swing |
| [<code>ToolPoint</code>](wiring.md#toolpoint) | A clicked point: on a built thing, or on the map when Object is null |
| [<code>ToolProgress</code>](held.md#toolprogress) | How far along the local player is with a lockpick, cracker or search |
| [<code>ToolUse</code>](wiring.md#tooluse) | One use of a tool, on the host, after ToolGun has checked the player, the rules and both points |
| [<code>Ui</code>](screens.md#ui) | Small helpers shared by the panels |
| [<code>UiPart</code>](screens.md#uipart) | Something on the screen that's easy to make from code, in the looks of the game |
| [<code>UiTheme</code>](screens.md#uitheme) | The owner's colours for the menus and the HUD, over the ones in Theme.scss |
| [<code>UiView</code>](screens.md#uiview) | Shows what a Build method says should be there |
| [<code>VehicleDef</code>](vehicles.md#vehicledef) | A vehicle people can buy |
| [<code>VehicleDrive</code>](vehicles.md#vehicledrive) | Moves an RpVehicle: springs, tyres, engine, brakes, steering, arcade RWD drifting and burnouts |
| [<code>Vehicles</code>](vehicles.md#vehicles) | Every kind of vehicle, what players own of them, and putting new ones in the world |
| [<code>VehicleSeat</code>](vehicles.md#vehicleseat) | A seat in an RpVehicle |
| [<code>VoteInfo</code>](messages.md#voteinfo) | A vote or question waiting for the local player |
| [<code>Votes</code>](messages.md#votes) | Ballots run by the host |
| [<code>WeaponDef</code>](jobs.md#weapondef) | A carryable: gun, baton, keys, lockpick |
| [<code>WeaponFactory</code>](held.md#weaponfactory) | Moves weapons between inventories and the world |
| [<code>Weapons</code>](jobs.md#weapons) |  |
| [<code>Weather</code>](city.md#weather) | What it's like outside |
| [<code>WeatherKind</code>](city.md#weatherkind) |  |
| [<code>WheelDef</code>](vehicles.md#wheeldef) | A wheel |
| [<code>Wire</code>](wiring.md#wire) | Joins an output of one thing to an input of another |
| [<code>WireChip</code>](wiring.md#wirechip) | Small plates that do the thinking |
| [<code>WiredExtensions</code>](wiring.md#wiredextensions) |  |
| [<code>WirePart</code>](wiring.md#wirepart) | A part made for wiring |
| [<code>WirePartTool</code>](wiring.md#wireparttool) | Puts a wiring part on a surface, or changes the settings of one that's already there |
| [<code>WirePort</code>](wiring.md#wireport) | A place on a thing where a wire can end |
| [<code>WireSystem</code>](wiring.md#wiresystem) | Runs everybody's wiring, on the host |
| [<code>WireValue</code>](wiring.md#wirevalue) | What travels along a wire: a number, or some text |
| [<code>WorldPanelCull</code>](looks.md#worldpanelcull) | Sleeps local-only WorldPanel faces that are behind the camera or too far to read |
| [<code>ZoneFlags</code>](city.md#zoneflags) |  |
| [<code>Zones</code>](city.md#zones) | Named areas of the map and what's not allowed in them |
